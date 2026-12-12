import runpy
import unittest
from pathlib import Path

CHECK = runpy.run_path(str(Path(__file__).with_name("check-android-release.py")))
MANIFEST = (
    '<manifest xmlns:android="http://schemas.android.com/apk/res/android" '
    'package="com.haychoriypaty.game" android:versionCode="86">{}'
    '<application android:allowBackup="false" android:fullBackupContent="@xml/old_rules" '
    'android:dataExtractionRules="@xml/new_rules" {} /></manifest>'
)
PIN = "a" * 64
SIGNATURE = "Signer #1 certificate DN: CN=Distribution\nSigner #1 certificate SHA-256 digest: " + PIN + "\n"


class ReleaseCheck(unittest.TestCase):
    def test_expected_signature_and_manifest(self):
        self.assertEqual(CHECK["check_signature"](SIGNATURE, PIN), [])
        self.assertEqual(CHECK["check_manifest"](MANIFEST.format("", ""), 85), [])

    def test_debug_signature_fails_even_with_matching_pin(self):
        debug = SIGNATURE.replace("CN=Distribution", "CN=Android Debug")
        self.assertIn("certificado Android Debug", CHECK["check_signature"](debug, PIN))

    def test_unknown_or_additional_signer_fails(self):
        self.assertTrue(CHECK["check_signature"](SIGNATURE, "b" * 64))
        extra = SIGNATURE + SIGNATURE.replace("#1", "#2")
        self.assertTrue(CHECK["check_signature"](extra, PIN))

    def test_duplicate_version_and_missing_backup_rules_fail(self):
        xml = MANIFEST.format("", "")
        self.assertTrue(CHECK["check_manifest"](xml, 86))
        for attr in ("android:fullBackupContent", "android:dataExtractionRules", "android:allowBackup"):
            self.assertTrue(CHECK["check_manifest"](xml.replace(attr, "other"), 85))

    def test_debuggable_cleartext_and_advertising_permissions_fail(self):
        for attr in ("android:debuggable", "android:testOnly", "android:usesCleartextTraffic"):
            self.assertTrue(CHECK["check_manifest"](MANIFEST.format("", f'{attr}="true"'), 85))
        permission = '<uses-permission-sdk-23 android:name="com.google.android.gms.permission.AD_ID"/>'
        self.assertTrue(CHECK["check_manifest"](MANIFEST.format(permission, ""), 85))


if __name__ == "__main__":
    unittest.main()
