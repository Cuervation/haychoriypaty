#!/usr/bin/env python3
"""Hay Chori y Paty — coherencia documentación <-> código (solo lectura, sin Unity).

Uso:  python3 -I tools/docs/check-doc-consistency.py
Salida: PASS / WARN / FAIL por control; código 1 si hay algún FAIL. No modifica nada.

Controles:
  1. La tabla vigente (docs/BALANCE_ACTUAL_NIVELES.md) coincide con el código y con la escena:
     duración, catálogo y metas de cada nivel tradicional (FAIL si difiere).
  2. Reglas puntuales: porcentaje de permisos y precios de empleados de la CGT (FAIL/WARN).
  3. Cifras viejas conocidas en specs/ fuera de secciones marcadas como históricas (WARN).
  4. Secciones «(vigente)» repetidas para el mismo tema de layout en un contrato (WARN).
Mantenimiento: la lista STALE (control 3) se completa a mano cuando cambia una regla.
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
BALANCE = ROOT / "docs/BALANCE_ACTUAL_NIVELES.md"
SIM = ROOT / "Assets/Scripts/Core/StreetSimulation.cs"
MARKET = ROOT / "Assets/Scripts/Core/StreetMarket.cs"
TDMODE = ROOT / "Assets/Scripts/TowerDefense/TowerDefenseGameMode.cs"
SCENE = ROOT / "Assets/Scenes/Main.unity"
SPECS = ROOT / "specs"
TD_IDS = {9, 10, 13, 14}
HISTORICAL_FILES = {"status.md", "decisions.md", "android-prototype.md"}  # historiales/bitácoras de pruebas: no son reglas vigentes

results = {"PASS": 0, "WARN": 0, "FAIL": 0}


def report(kind, msg):
    results[kind] += 1
    print(f"{kind:<5} {msg}")


def read(path):
    return path.read_text(encoding="utf-8")


# ---------- 1. tabla vs código vs escena ----------
def table_rows():
    rows = {}
    for line in read(BALANCE).splitlines():
        cells = [c.strip() for c in line.split("|")]
        if len(cells) < 9 or not cells[1].isdigit() or not cells[2].isdigit():
            continue
        level_id = int(cells[2])
        m_time = re.match(r"(\d+) s", cells[5])
        m_cat = re.match(r"[\d,]+", cells[6])
        goals = {int(p): int(q) for p, q in re.findall(r"(\d)=(\d+)", cells[7])}
        if level_id in TD_IDS or not m_time or not m_cat or not goals:
            continue
        rows[level_id] = {
            "name": cells[3], "time": int(m_time.group(1)),
            "catalog": {int(x) for x in m_cat.group(0).split(",") if x},
            "goals": goals,
        }
    return rows


def code_levels():
    text = read(SIM)
    durations = re.search(r"levelDurations = \{([^}]*)\}", text).group(1)
    durations = [int(float(x.strip().rstrip("f"))) for x in durations.split(",") if x.strip()]
    ids = re.search(r"string\[\] levelProductIds = \{([^}]*)\}", text).group(1)
    ids = [{int(n) for n in s.split(",")} for s in re.findall(r'"([\d,]+)"', ids)]
    body = text[text.index("CreateOfficialLevelBalances()"):]
    goals = re.findall(r"new StreetLevelBalance\(new\[\] \{([\d,]+)\}", body)
    goals = [[int(x) for x in g.split(",")] for g in goals]
    return durations, ids, goals


def scene_levels():
    text = read(SCENE)
    ids_block = re.search(r"levelProductIds:\n((?:    - .*\n)+)", text).group(1)
    ids = [{int(n) for n in line.strip()[2:].split(",")} for line in ids_block.splitlines()]
    dur_block = re.search(r"levelDurations:\n((?:    - .*\n)+)", text).group(1)
    durations = [int(float(line.strip()[2:])) for line in dur_block.splitlines()]
    return durations, ids


def check_levels():
    rows = table_rows()
    c_dur, c_ids, c_goals = code_levels()
    s_dur, s_ids = scene_levels()
    if not rows:
        report("FAIL", "no pude leer ninguna fila tradicional de BALANCE_ACTUAL_NIVELES.md")
        return
    for level_id, row in sorted(rows.items()):
        label = f"ID{level_id} {row['name']}"
        problems = []
        if c_dur[level_id] != row["time"]:
            problems.append(f"duración código {c_dur[level_id]} s vs tabla {row['time']} s")
        if s_dur[level_id] != row["time"]:
            problems.append(f"duración escena {s_dur[level_id]} s vs tabla {row['time']} s")
        if c_ids[level_id] != row["catalog"]:
            problems.append(f"catálogo código {sorted(c_ids[level_id])} vs tabla {sorted(row['catalog'])}")
        if s_ids[level_id] != row["catalog"]:
            problems.append(f"catálogo escena {sorted(s_ids[level_id])} vs tabla {sorted(row['catalog'])}")
        code_goals = {i: g for i, g in enumerate(c_goals[level_id]) if g > 0}
        if code_goals != row["goals"]:
            problems.append(f"metas código {code_goals} vs tabla {row['goals']}")
        if problems:
            report("FAIL", f"{label}: " + "; ".join(problems))
        else:
            report("PASS", f"{label}: duración, catálogo (código y escena) y metas coinciden con la tabla")


# ---------- 2. reglas puntuales ----------
def check_rules():
    percent = re.search(r"PermitSharePercent\s*=\s*(\d+)", read(MARKET))
    fridge = read(SPECS / "features/market-fridge.md")
    plan_d = fridge[fridge.index("## Economía Plan D"):]
    doc = re.search(r"Permisos \| Total = \*\*(\d+) %\*\*", plan_d)
    if not percent or not doc:
        report("WARN", "permisos: no pude leer el porcentaje del código o de market-fridge.md (Plan D)")
    elif percent.group(1) != doc.group(1):
        report("FAIL", f"permisos: código {percent.group(1)} % vs market-fridge.md Plan D {doc.group(1)} %")
    else:
        report("PASS", f"permisos: {percent.group(1)} % en código y en market-fridge.md (Plan D)")

    td = read(TDMODE)
    fn = re.search(r"CamionerosHireCost\(int purchasesAlreadyMade\) =>\s*(.*?);", td, re.S)
    prices = [int(x) for x in re.findall(r"\? (\d+) :", fn.group(1))] + \
             [int(x) for x in re.findall(r": (\d+)$", fn.group(1).strip())] if fn else []
    balance = read(BALANCE)
    if prices != [20, 150, 300, 450] and fn:
        report("WARN", f"CGT: no pude interpretar los precios de empleados del código ({prices})")
    elif fn:
        text = "$" + " / $".join(str(p) for p in prices)
        status = "PASS" if text in balance else "FAIL"
        report(status, f"CGT: empleados {text} {'en código y tabla' if status == 'PASS' else 'en código pero NO en la tabla'}")
    else:
        report("WARN", "CGT: no encontré CamionerosHireCost en TowerDefenseGameMode.cs")
    speed = re.search(r"CamionerosSpeedCost\(int purchasesAlreadyMade\) =>\s*(.*?);", td, re.S)
    if speed and "* 100" in speed.group(1) and ">= 9 ? 0" in speed.group(1) and "<= 0 ? 5" in speed.group(1):
        text = "$5 / $100 / $200 / $300 / $400 / $500 / $600 / $700 / $800"
        report("PASS" if text in balance else "FAIL", f"CGT: velocidad {text} {'coincide con la tabla' if text in balance else 'NO está en la tabla'}")
    else:
        report("WARN", "CGT: la fórmula de velocidad cambió de forma; revisar a mano contra la tabla")


# ---------- 3. cifras viejas conocidas ----------
HIST_WORDS = re.compile(r"hist[oó]ric|antes|reemplaz|supers|obsolet|previ|anterior|replaced|formerly|was |old |solía|ya no|quitó|removed", re.I)
HIST_HEADING = re.compile(r"hist[oó]ric|reemplazad|supersed|superad", re.I)
STALE = [
    (r"Nueva Chicago[^\n]{0,60}\b10 ?%", "Nueva Chicago ya paga el 25 % común (2026-12-09)"),
    (r"(CGT|Camioneros)[^\n]{0,200}(20 ?/ ?50 ?/ ?100 ?/ ?180|20, ?50, ?100, ?180)", "CGT cuesta $20/$150/$300/$450 (2026-12-09)"),
    (r"(CGT|Camioneros)[^\n]{0,200}5 ?/ ?10 ?/ ?15 ?/ ?20 ?/ ?30 ?/ ?45 ?/ ?65 ?/ ?90 ?/ ?125", "la velocidad de la CGT es $5, $100…$800 (2026-12-09)"),
    (r"V[ée]lez[^\n]{0,80}(inagotable|inexhaustible|unlimited|ilimitad)", "Vélez ya no tiene sándwiches inagotables (2026-12-09)"),
    (r"Fernet[^\n]{0,60}nunca se exige", "el Fernet vuelve a exigir sus ingredientes (2026-12-09)"),
    (r"Argentinos[^\n]{0,160}\b(580|669|315 s)\b", "Argentinos: 195 s, metas 190/130/150/150 = 620 (2026-12-09)"),
    (r"Argentinos[^\n]{0,160}Bondiola 90", "Argentinos ya no vende Bondiola (2026-12-09)"),
]


def check_stale():
    found = 0
    for path in sorted(SPECS.rglob("*.md")):
        rel = path.relative_to(ROOT)
        if "history" in path.parts or path.name in HISTORICAL_FILES:
            continue
        in_historical = False
        for number, line in enumerate(read(path).splitlines(), 1):
            if line.startswith("#"):
                in_historical = bool(HIST_HEADING.search(line))
                continue
            if in_historical or HIST_WORDS.search(line):
                continue
            for pattern, why in STALE:
                if re.search(pattern, line):
                    found += 1
                    report("WARN", f"{rel}:{number}: posible cifra vieja — {why}")
    if not found:
        report("PASS", "ninguna cifra vieja conocida fuera de secciones históricas")


# ---------- 4. «(vigente)» repetido ----------
ENTITIES = ["Camioneros", "CGT", "Los Redondos", "La Renga", "Peregrinación", "Huracán", "Argentinos"]
LAYOUT_WORDS = re.compile(r"valla|tramos|recorrido|cocina y el footer", re.I)


def check_vigente():
    flagged = 0
    for path in sorted((SPECS / "features").glob("*.md")):
        groups = {}
        for number, line in enumerate(read(path).splitlines(), 1):
            if not line.startswith("#") or "(vigente" not in line or not LAYOUT_WORDS.search(line):
                continue
            present = [(line.index(e), e) for e in ENTITIES if e in line]
            if present:  # el tema del título es la entidad que aparece primero
                groups.setdefault(min(present)[1], []).append(number)
        for entity, lines in groups.items():
            if len(lines) > 1:
                flagged += 1
                report("WARN", f"{path.relative_to(ROOT)}: {len(lines)} secciones «(vigente)» de layout para {entity} (líneas {lines})")
    if not flagged:
        report("PASS", "sin secciones «(vigente)» de layout repetidas para el mismo nivel")


def main():
    for step in (check_levels, check_rules, check_stale, check_vigente):
        try:
            step()
        except Exception as error:  # un formato cambiado no debe tumbar el resto
            report("WARN", f"{step.__name__}: no pude ejecutarse ({type(error).__name__}: {error})")
    print(f"Resultado: {results['FAIL']} FAIL, {results['WARN']} WARN, {results['PASS']} PASS")
    return 1 if results["FAIL"] else 0


if __name__ == "__main__":
    sys.exit(main())
