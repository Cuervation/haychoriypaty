import sys; sys.path.insert(0, sys.argv[1])
import economia, planes
exec(open(sys.argv[1]+'/final.py').read().split('out = {}')[0])
base_td = dict(economia.TD_GROSS); base_prof = {k: dict(v) for k, v in planes.PROFILES.items()}
def go(label):
    for plan in [FA, FB, FC]:
        c = campaign(plan, n=1500)
        print(f"{label:<22}{plan.name[:1]} Cas trab{c['Casual']['trabados_pct']:>4} forz{c['Casual']['repeticiones_forzadas_med']:>4}/{c['Casual']['repeticiones_forzadas_p90']:<3} min{c['Casual']['minutos_campana_med']:>4} | Nor finalB{c['Normal']['saldo_final_en_entradas_boca']:>5} forz{c['Normal']['repeticiones_forzadas_p90']:>3}")
go("base")
for f in (.5, 1.5):
    for k in base_td: economia.TD_GROSS[k] = base_td[k] * f
    go(f"TD ventas x{f}")
economia.TD_GROSS.update(base_td)
for k, v in planes.PROFILES.items(): v["p0"] = base_prof[k]["p0"] - .10; v["p1"] = base_prof[k]["p1"] - .10
go("victoria -10pp")
for k, v in planes.PROFILES.items(): v.update(base_prof[k]); v["left"] = base_prof[k]["left"] * .5
go("sobrante a la mitad")
