#!/usr/bin/env python3
"""Verify an already-generated, Play-signed APK offline. Does not build or publish."""
import argparse
import hashlib
import re
import shutil
import subprocess
import sys
from pathlib import Path
from xml.etree import ElementTree as ET

ANDROID = "{http://schemas.android.com/apk/res/android}"
AD_PERMISSIONS = {
    "com.google.android.gms.permission.AD_ID",
    "android.permission.ACCESS_ADSERVICES_AD_ID",
    "android.permission.ACCESS_ADSERVICES_ATTRIBUTION",
    "android.permission.ACCESS_ADSERVICES_TOPICS",
}


def check_manifest(xml, previous_version):
    manifest = ET.fromstring(xml)
    errors = []
    if manifest.get("package") != "com.haychoriypaty.game":
        errors.append("application ID inesperado")
    version = manifest.get(ANDROID + "versionCode", "")
    if not version.isdecimal() or int(version) <= previous_version:
        errors.append("versionCode no supera al del lanzamiento anterior")
    app = manifest.find("application")
    if app is None:
        return errors + ["falta application en el manifiesto"]
    for flag in ("debuggable", "testOnly", "usesCleartextTraffic"):
        if app.get(ANDROID + flag, "false") != "false":
            errors.append(f"android:{flag} no está desactivado")
    if (app.get(ANDROID + "allowBackup") != "false" or
            not app.get(ANDROID + "fullBackupContent", "").startswith("@") or
            not app.get(ANDROID + "dataExtractionRules", "").startswith("@")):
        errors.append("falta política explícita de exclusión de backups/transferencias")
    for perm in manifest:
        if perm.tag.startswith("uses-permission") and perm.get(ANDROID + "name") in AD_PERMISSIONS:
            errors.append("permiso publicitario presente: " + perm.get(ANDROID + "name"))
    return errors


def check_signature(output, expected):
    actual = re.findall(r"^Signer #\d+ certificate SHA-256 digest: ([a-fA-F0-9]{64})\s*$", output, re.M)
    errors = []
    if [digest.lower() for digest in actual] != [expected]:
        errors.append("la firma no coincide con el certificado de distribución de Play indicado")
    if re.search(r"^Signer #\d+ certificate DN: .*\bCN=Android Debug(?:,|$)", output, re.M | re.I):
        errors.append("certificado Android Debug")
    return errors


def sdk_output(tool, arguments):
    command = shutil.which(tool)
    if not command:
        raise RuntimeError(f"No se encontró la herramienta SDK: {tool}")
    completed = subprocess.run([command, *arguments], capture_output=True, text=True, timeout=120)
    if completed.returncode:
        raise RuntimeError(f"falló {Path(tool).name} (código {completed.returncode})")
    return completed.stdout


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("apk", type=Path, help="APK final de Play, no el AAB ni su certificado de carga")
    parser.add_argument("--play-cert-sha256", required=True, help="huella del certificado de distribución en Play Console")
    parser.add_argument("--previous-version-code", required=True, type=int, help="0 para el primer lanzamiento")
    parser.add_argument("--apksigner", default="apksigner")
    parser.add_argument("--apkanalyzer", default="apkanalyzer")
    args = parser.parse_args()
    expected = args.play_cert_sha256.replace(":", "").strip().lower()
    if not re.fullmatch("[a-f0-9]{64}", expected) or args.previous_version_code < 0:
        parser.error("huella SHA-256 o versionCode anterior inválido")
    apk = args.apk.resolve()
    if not apk.is_file() or apk.suffix.lower() != ".apk":
        parser.error("indicar un APK existente")
    errors = []
    try:
        verified = sdk_output(args.apksigner, ["verify", "--verbose", "--print-certs", str(apk)])
        errors.extend(check_signature(verified, expected))
    except (RuntimeError, OSError, subprocess.TimeoutExpired) as exc:
        errors.append(str(exc))
    try:
        xml = sdk_output(args.apkanalyzer, ["manifest", "print", str(apk)])
        errors.extend(check_manifest(xml, args.previous_version_code))
    except (ET.ParseError, RuntimeError, OSError, subprocess.TimeoutExpired) as exc:
        errors.append(str(exc))
    if errors:
        for error in errors:
            print("FAIL:", error, file=sys.stderr)
        return 1
    digest = hashlib.sha256()
    with apk.open("rb") as content:
        for chunk in iter(lambda: content.read(1 << 20), b""):
            digest.update(chunk)
    print("PASS: firma y manifiesto del APK; SHA-256 " + digest.hexdigest())
    return 0


if __name__ == "__main__":
    sys.exit(main())
