#!/usr/bin/env python3
"""Visual QA analyzer for the captures written by VisualQaAuditTests (Logs/VisualQA/<date>/<suite>/).

Standard library only. Reads each json/<key>.json report and flags *suspects* (never confirmed defects):
  - magenta pixels (missing material/texture)
  - uniform bands touching an edge (letterbox, empty area, background not covering the screen)
  - SpriteRenderers with no sprite, or partly outside the screen (characters and props reported apart)
  - pairs of large character-like sprites that overlap heavily on the same sorting layer
  - order bubbles that overlap each other or leave the logical canvas
  - harness notes such as "did not start" (from harness-errors.txt)
Every suspect must be confirmed by looking at the capture: overlaps can be natural occlusion.

Usage:
  python3 -I tools/qa/visual_qa_analyze.py Logs/VisualQA/20261209            # all suites of a day
  python3 -I tools/qa/visual_qa_analyze.py Logs/VisualQA/20261209 --md out.md # also write Markdown
"""
import argparse
import csv
import json
import os
import re
import sys
from collections import Counter, defaultdict

CHARACTER_HINT = re.compile(r"(fan|hincha|worker|trabajador|customer|cliente|parriller|cocacoler|fernet|mozo|peregrin|guard|seguridad|crew)", re.I)
PROP_HINT = re.compile(r"(Kitchen Props|Carried Items|/Food_|Drink_)")  # food and stations named after a product
BAND_RATIO = 0.04       # a uniform band wider than 4 % of the side is suspicious
OVERLAP_RATIO = 0.55    # share of the smaller sprite covered by the other
MIN_SPRITE_PX = 0.0004  # ignore tiny sprites (share of the screen area)


def overlap(a, b):
    ix = max(0.0, min(a["x"] + a["w"], b["x"] + b["w"]) - max(a["x"], b["x"]))
    iy = max(0.0, min(a["y"] + a["h"], b["y"] + b["h"]) - max(a["y"], b["y"]))
    small = min(a["w"] * a["h"], b["w"] * b["h"])
    return (ix * iy / small) if small > 0 else 0.0


def char_root(path):
    parts = path.split("/")
    for i, part in enumerate(parts):
        if CHARACTER_HINT.search(part):
            return "/".join(parts[:i + 1])
    return path.rsplit("/", 1)[0]


def analyse_report(rep):
    findings = []
    w, h = rep["width"], rep["height"]
    if rep.get("magenta", 0) > 0.0005:
        findings.append(("magenta", f"{rep['magenta']*100:.2f}% de píxeles magenta (material/textura faltante)"))
    for side, value, total in (("top", rep["bandTop"], h), ("bottom", rep["bandBottom"], h),
                               ("left", rep["bandLeft"], w), ("right", rep["bandRight"], w)):
        if value > BAND_RATIO * total:
            findings.append(("band-" + side, f"franja uniforme {side} de {value}px ({value/total*100:.1f}%)"))
    # World sprites only matter while the world is on screen; menus are opaque IMGUI drawn over the
    # (still active) kitchen props, so bounds there say nothing about what the player sees.
    in_world = rep.get("screen", "").startswith(("level", "td-", "density", "route")) and rep.get("state") not in ("first-frame",)
    sprites = rep.get("sprites", []) if in_world else []
    # Partly-offscreen sprites are grouped per capture: characters (fans, workers) cut by the edge are what the
    # player notices; kitchen props past the edge of tall screens are expected and reported only as a count.
    cut = {"char": [], "prop": []}
    for s in sprites:
        if s.get("sprite") in (None, ""):
            findings.append(("missing-sprite", f"SpriteRenderer sin sprite: {s['path']}"))
        elif not s.get("rt") and 0.02 < s.get("offscreen", 0) < 0.999 and s["w"] * s["h"] > MIN_SPRITE_PX * w * h:
            is_char = CHARACTER_HINT.search(s["path"] + " " + (s["sprite"] or "")) and not PROP_HINT.search(s["path"])
            kind = "char" if is_char else "prop"
            cut[kind].append(s)
    for kind, items in cut.items():
        if items:
            roots = sorted({char_root(s["path"]) for s in items}) if kind == "char" else []
            worst = max(items, key=lambda s: s["offscreen"])
            label = f"{len(roots)} personajes" if kind == "char" else f"{len(items)} sprites de utilería"
            findings.append(("offscreen-" + kind, f"{label} parcialmente fuera de pantalla; peor: {worst['path']} "
                             f"({worst['sprite']}) {worst['offscreen']*100:.0f}%"))
    # Render-texture sprites (Tower Defense route camera) are compared only with sprites of the same camera.
    chars = [s for s in sprites if s.get("sprite") and s["w"] * s["h"] > MIN_SPRITE_PX * w * h
             and CHARACTER_HINT.search(s["path"] + " " + (s["sprite"] or ""))]
    pairs = 0
    examples = []
    for i in range(len(chars)):
        for j in range(i + 1, len(chars)):
            a, b = chars[i], chars[j]
            if a["layer"] != b["layer"] or a.get("camera") != b.get("camera"):
                continue
            # Same character = same top-level object under the scene root (body parts, shadows, carried items).
            if char_root(a["path"]) == char_root(b["path"]):
                continue
            # Skip parts of the same character (shared parent path).
            if a["path"].rsplit("/", 1)[0] == b["path"].rsplit("/", 1)[0]:
                continue
            r = overlap(a, b)
            if r > OVERLAP_RATIO:
                pairs += 1
                if len(examples) < 4:
                    examples.append(f"{a['path']}×{b['path']} {r*100:.0f}%")
    if pairs:
        findings.append(("char-overlap", f"{pairs} pares de personajes superpuestos >{OVERLAP_RATIO*100:.0f}% — " + "; ".join(examples)))
    if rep.get("bubbleOverlaps"):
        findings.append(("bubble-overlap", f"{rep['bubbleOverlaps']} pares de globos de pedido superpuestos >15%"))
    if rep.get("bubblesClipped"):
        findings.append(("bubble-clipped", f"{rep['bubblesClipped']} globos fuera del lienzo lógico"))
    return findings


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("root")
    ap.add_argument("--md")
    args = ap.parse_args()
    reports = []
    errors = []
    for dirpath, _, files in os.walk(args.root):
        for name in files:
            path = os.path.join(dirpath, name)
            if name.endswith(".json") and os.path.basename(dirpath) == "json":
                with open(path, encoding="utf-8") as fh:
                    rep = json.load(fh)
                rep["_suite"] = os.path.basename(os.path.dirname(dirpath))
                reports.append(rep)
            elif name == "harness-errors.txt":
                with open(path, encoding="utf-8") as fh:
                    errors += [os.path.basename(dirpath) + ": " + line.strip() for line in fh if line.strip()]
    reports.sort(key=lambda r: (r["_suite"], r["key"]))
    by_kind = Counter()
    by_res = defaultdict(int)
    rows = []
    for rep in reports:
        for kind, text in analyse_report(rep):
            by_kind[kind] += 1
            by_res[rep["res"]] += 1
            rows.append((rep["_suite"], rep["key"], kind, text, rep.get("note", "")))
    out = []
    out.append(f"# Visual QA — análisis automático de {args.root}\n")
    out.append(f"Capturas: **{len(reports)}** · sospechas: **{len(rows)}** · errores del harness: **{len(errors)}**\n")
    out.append("Sospechas por tipo: " + ", ".join(f"{k}={v}" for k, v in sorted(by_kind.items())) + "\n")
    out.append("Capturas por suite: " + ", ".join(f"{k}={v}" for k, v in sorted(Counter(r['_suite'] for r in reports).items())) + "\n")
    out.append("Capturas por resolución: " + ", ".join(f"{k}={v}" for k, v in sorted(Counter(r['res'] for r in reports).items())) + "\n")
    if errors:
        out.append("\n## Errores del harness\n")
        out += [f"- {e}" for e in errors]
    out.append("\n## Sospechas (confirmar mirando la captura)\n")
    out.append("| suite | captura | tipo | detalle | nota |\n|---|---|---|---|---|")
    for suite, key, kind, text, note in rows:
        out.append(f"| {suite} | {key} | {kind} | {text.replace('|', '/')} | {note.strip().replace('|', '/')} |")
    text = "\n".join(out) + "\n"
    if args.md:
        with open(args.md, "w", encoding="utf-8") as fh:
            fh.write(text)
    sys.stdout.write(text if len(text) < 20000 else text[:20000] + "\n… (truncado; ver --md)\n")


if __name__ == "__main__":
    main()
