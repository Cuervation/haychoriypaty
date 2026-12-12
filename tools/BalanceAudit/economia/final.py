import sys, json; sys.path.insert(0, sys.argv[1])
from planes import *
CT = dict(td_permits=False, t_td=0, permit_free=(0,))
FA = Plan("A · Mostrador justo", sales_share=.40, leftover_mult=1.0, td_sales_share=.25, td_leftover_mult=1.0, wheel=[1,1,1.5,2,1.5,1,1], permit_pct=.30, replay_mode="bonus_only", loss_restore=False, loss_pays=False, unlock_bonus=True, **CT)
FB = Plan("B · Riesgo y recompensa", sales_share=.35, leftover_mult=1.5, td_sales_share=.25, td_leftover_mult=1.0, wheel=[1,1.5,1.5,2.5,1.5,1.5,1], permit_pct=.50, replay_entry=True, replay_mode="full", loss_restore=False, loss_pays=False, unlock_bonus=False, **CT)
FC = Plan("C · Ascenso exigente", sales_share=.35, leftover_mult=1.0, td_sales_share=.30, td_leftover_mult=1.0, wheel=[1,1,1.5,2,1.5,1,1], permit_pct=lambda l: .10 if l==1 else .35, replay_mode=.25, loss_restore=False, loss_pays=False, unlock_bonus=False, t_replay=0, **CT)
out = {}
for plan in [ACTUAL, FA, FB, FC]:
    rows = per_level(plan); camp = campaign(plan, n=4000)
    # curva de saldo mediana (perfil Normal)
    rng = random.Random(5); curves = [run(plan, "Normal", rng) for _ in range(2000)]
    curves = [c["curve"] for c in curves if not c["stuck"]]
    med = [round(st.median([c[i] for c in curves])) for i in range(15)]
    N = [r for r in rows if r["tipo"] == "N" and r["entrada"] > 0]
    out[plan.name] = dict(rows=rows, camp=camp, curve=med, wheel_ev=round(wheel_ev(plan.wheel), 3), wheel=plan.wheel,
        neto_entrada=round(st.median([r["neto_1a"]/r["entrada"] for r in N]), 2),
        derrota_entrada=round(st.median([r["derrota"]/r["entrada"] for r in N]), 2),
        min_rec=round(st.median([r["min_recuperar"] for r in N if r["min_recuperar"]] or [0]), 1),
        habilidad=round(st.median([r["habilidad_pct"] for r in N])))
json.dump(out, open("final.json", "w"), ensure_ascii=False, indent=1)
for k, o in out.items():
    print("\n==", k, "ruleta EV", o["wheel_ev"], "neto/ent", o["neto_entrada"], "der/ent", o["derrota_entrada"], "rec", o["min_rec"], "hab%", o["habilidad"])
    print("curva Normal", o["curve"])
    for p, c in o["camp"].items(): print(" ", p, c)
    for r in o["rows"]: print("  {pos:>2} {nivel:<14}{tipo:<3} V{ventas:>6} st{stock:>5} pe{permisos:>5} E{entrada:>6} cobro{cobro_base:>6}/{cobro_ruleta:>6} neto{neto_1a:>7} der{derrota:>6} rep{repeticion:>6} rec{min_recuperar}".format(**r))
