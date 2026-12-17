"""Plan D (propuesta 2026-12-06): TD solo tickets, niveles normales solo monedas.
Modelo, no partida real. Ejecutar desde la raíz: python3 -I tools/BalanceAudit/economia/plan_d.py tools/BalanceAudit/economia
"""
import sys, statistics as st
sys.path.insert(0, sys.argv[1] if len(sys.argv) > 1 else '.')
from planes import Plan, campaign, per_level, LEVELS, ORDER

W = [1, 1, 1.5, 2, 1.5, 1, 1]  # Chulengo vigente, sigue solo para monedas en niveles normales

def plan(first=.50, replay=.35, permits=.25, leftover=1.0, td_share=0.0):
    return Plan("D", sales_share=first, leftover_mult=leftover, td_sales_share=td_share,
                td_leftover_mult=0.0 if td_share == 0 else 1.0, wheel=W,
                permit_pct=lambda l: .10 if l == 1 else permits, replay_mode=replay,
                loss_restore=False, loss_pays=False, unlock_bonus=False, td_permits=False,
                permit_free=(0,), t_first=0, t_replay=0, t_td=0, initial=1000)

def tickets_td(sobre=((1, .4), (1.5, .4), (2, .2)), secs_per_ticket=150):
    ev = sum(v * p for v, p in sobre)
    rows = []
    for lid in ORDER:
        if LEVELS[lid][1] != "TD": continue
        secs = LEVELS[lid][2]
        rows.append((LEVELS[lid][0], secs, secs // secs_per_ticket, round(secs / secs_per_ticket * ev, 1)))
    return ev, rows

if __name__ == "__main__":
    for name, p in [("C vigente (TD 30 %)", plan(.35, .25, .35, td_share=.30)),
                    ("C con TD sin monedas", plan(.35, .25, .35)),
                    ("D: 50 % / 35 % / permisos 25 %", plan())]:
        print("==", name)
        for k, v in campaign(p, n=4000).items():
            print("  ", k, "trabados", v["trabados_pct"], "rep", v["repeticiones_forzadas_med"], "/", v["repeticiones_forzadas_p90"],
                  "min", v["minutos_campana_med"], "boca", v["saldo_final_en_entradas_boca"], "saldo", v["saldo_final_med"])
    print("\npos|nivel|tipo|ventas|stock|permisos|entrada|cobro base|con ruleta|neto 1a|costo derrota|repeticion")
    for r in per_level(plan()):
        print("{pos}|{nivel}|{tipo}|{ventas}|{stock}|{permisos}|{entrada}|{cobro_base}|{cobro_ruleta}|{neto_1a}|{derrota}|{repeticion}".format(**r))
    ev, rows = tickets_td()
    print("\nSobre EV", ev)
    for r in rows: print(r)
