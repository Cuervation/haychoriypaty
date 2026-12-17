#!/usr/bin/env python3
"""Arma el informe de la simulación de 100 jugadores a partir de intentos.csv y jugadores.csv."""
import csv, html, os, statistics as st, sys
from collections import defaultdict

HERE = os.path.dirname(os.path.abspath(__file__))


def rows(name):
    with open(os.path.join(HERE, name), encoding="utf-8-sig") as f:
        return list(csv.DictReader(f, delimiter=";"))


A, P = rows("intentos.csv"), rows("jugadores.csv")
NUM = ("posicion intento_global intento_en_cancha reaccion_s saldo_antes gasto_permisos gasto_ingredientes ventas caja_sobrante "
       "segundos_jugados segundos_que_sobraron reloj_de_la_cancha premio_30pct_ventas premio_caja premio_tiempo ruleta premio_total "
       "saldo_final avance_pct velocidad_nivel parrilleros_contratados premium_contratados cocacoleros_contratados "
       "ferneteros_contratados mozos_contratados clientes_atendidos clientes_del_nivel tickets").split()
for r in A:
    for k in NUM:
        r[k] = float(r[k]) if r.get(k, "") != "" else None
    r["gano"] = r["resultado"] == "ganó"
    r["real"] = r["repeticion_para_juntar"] == "no"   # intento "de progreso" (no es repetir para juntar plata o tickets)


def med(v):
    v = [x for x in v if x is not None]
    return st.median(v) if v else None


def avg(v):
    v = [x for x in v if x is not None]
    return sum(v) / len(v) if v else None


def pct(v, q):
    v = sorted(x for x in v if x is not None)
    if not v:
        return None
    k = (len(v) - 1) * q
    lo, hi = int(k), min(int(k) + 1, len(v) - 1)
    return v[lo] + (v[hi] - v[lo]) * (k - lo)


def f(x, d=0):
    if x is None:
        return "–"
    return f"{x:,.{d}f}".replace(",", "X").replace(".", ",").replace("X", ".")


def money(x):
    return "–" if x is None else "$" + f(x)


N = len(P)
levels = {}
for r in A:
    levels.setdefault(int(r["posicion"]), r["cancha"])
order = sorted(levels)

# ---------------------------------------------------------------- por jugador y cancha
first = defaultdict(dict)      # jugador -> posicion -> lista de intentos de progreso
for r in A:
    if r["real"]:
        first[r["jugador"]].setdefault(int(r["posicion"]), []).append(r)

funnel = []
for pos in order:
    llegaron = [j for j, d in first.items() if pos in d]
    ganaron = [j for j in llegaron if any(x["gano"] for x in first[j][pos])]
    intentos_hasta = []
    for j in ganaron:
        n = 0
        for x in first[j][pos]:
            n += 1
            if x["gano"]:
                break
        intentos_hasta.append(n)
    td = first[llegaron[0]][pos][0]["tipo"] == "Tower Defense" if llegaron else False
    todos = [x for j in llegaron for x in first[j][pos]]
    wins = [x for x in todos if x["gano"]]
    funnel.append(dict(pos=pos, name=levels[pos], td=td, llegaron=len(llegaron), ganaron=len(ganaron),
                       intentos=len(todos), wins=len(wins), med_hasta=med(intentos_hasta), p90_hasta=pct(intentos_hasta, .9),
                       primera=sum(1 for j in ganaron if first[j][pos][0]["gano"]), todos=todos, winsrows=wins))

OUT = defaultdict(int)
for p in P:
    OUT[p["resultado"].split(" en ")[0].split(" (")[0].replace("eliminado", "eliminado en Boca (20 intentos sin pasarlo)")] += 1

# ---------------------------------------------------------------- HTML
CSS = """body{font-family:-apple-system,Segoe UI,Roboto,sans-serif;margin:0;background:#f4f1ea;color:#222}
main{max-width:1180px;margin:0 auto;padding:24px 18px 60px}h1{margin:.2em 0}h2{margin-top:2em;border-bottom:3px solid #d8b24a;padding-bottom:4px}
.kpis{display:flex;flex-wrap:wrap;gap:12px}.kpi{background:#fff;border-radius:10px;padding:12px 16px;min-width:150px;box-shadow:0 1px 3px #0002}
.kpi b{display:block;font-size:26px}.kpi span{font-size:12px;color:#666}table{border-collapse:collapse;width:100%;background:#fff;font-size:13px;margin:10px 0}
th,td{padding:6px 8px;border-bottom:1px solid #e6e1d4;text-align:right}th{background:#2d4f3a;color:#fff;position:sticky;top:0}
td:first-child,th:first-child,td.l,th.l{text-align:left}tr.td td{background:#eef3fb}.bar{background:#e6e1d4;border-radius:4px;height:14px;position:relative;min-width:90px}
.bar i{display:block;height:100%;border-radius:4px;background:#3b8a5a}.bad i{background:#c0504d}.note{background:#fff8e1;border-left:4px solid #d8b24a;padding:8px 12px;margin:12px 0;font-size:14px}
.wrap{overflow-x:auto}small{color:#666}"""


def bar(v, tot, bad=False):
    w = 0 if not tot else 100 * v / tot
    return f'<div class="bar{" bad" if bad else ""}"><i style="width:{w:.0f}%"></i></div>'


def table(head, body, cls=None):
    h = "".join(f'<th class="{"l" if i == 0 else ""}">{html.escape(c)}</th>' for i, c in enumerate(head))
    b = ""
    for i, r in enumerate(body):
        c = f' class="{cls[i]}"' if cls and cls[i] else ""
        b += f"<tr{c}>" + "".join(f"<td>{x}</td>" for x in r) + "</tr>"
    return f'<div class="wrap"><table><thead><tr>{h}</tr></thead><tbody>{b}</tbody></table></div>'


campeones = [p for p in P if p["resultado"] == "campeón"]
horas = [float(p["horas_de_juego"]) for p in P]
saldo_fin = [float(p["saldo_final"]) for p in P]
boca = [f for f in funnel if f["pos"] == 15]
body = []
body.append(f"<h1>Simulación de {N} jugadores nuevos — campaña completa</h1>")
body.append("<p>Cada jugador arranca de cero, juega las 15 canchas del selector en orden con las reglas reales del juego (mercado, permisos, premio, "
            "ruleta, tickets, Tower Defense) y va aprendiendo: reacciona más rápido, recuerda qué faltó en cada cancha, cambia de estilo después de perder y "
            "termina armando un plan propio que ajusta con cada intento. En Boca tiene 20 intentos; si no lo pasa, la partida se da por terminada.</p>")
body.append('<div class="kpis">' + "".join(f'<div class="kpi"><b>{a}</b><span>{b}</span></div>' for a, b in [
    (N, "jugadores simulados"), (f"{len(campeones)}", "pasaron Boca (campeones)"),
    (f"{len(boca[0]['todos']) if boca else 0}", "intentos en Boca"),
    (f(len(A)), "partidas jugadas en total"), (f(med(horas), 1) + " h", "juego mediano por jugador (tiempo del juego)"),
    (money(med(saldo_fin)), "saldo final mediano")]) + "</div>")

def lvl(pos):
    return next((x for x in funnel if x["pos"] == pos), None)


l1 = [r for r in A if int(r["posicion"]) == 1]
l1_first = [r["saldo_final"] for r in l1 if r["intento_global"] == 1]
l1_rep = {r["jugador"] for r in l1 if not r["real"]}
farm = [r for r in A if r["repeticion_para_juntar"] == "plata"]
sl, bo = lvl(12), lvl(15)
bavance = [r["avance_pct"] for r in bo["todos"]] if bo else []
td = {x["pos"]: x for x in funnel if x["td"]}
body.append("<h2>Conclusiones</h2>")
body.append(
    "<ul>"
    f"<li><b>Nadie llegó a pasar Boca.</b> {bo['llegaron'] if bo else 0} de {N} jugadores llegaron a Boca; entre todos hicieron {bo['intentos'] if bo else 0} intentos y ganaron {bo['wins'] if bo else 0}. "
    f"La mediana de avance en Boca es {f(med(bavance), 0)} %, y {sum(1 for v in bavance if v >= 99)} intentos quedaron en 99 % o más: se pierde por muy poco, "
    "pero ninguno cerró.</li>"
    f"<li><b>San Lorenzo es el muro.</b> {sl['llegaron']} jugadores lo jugaron, solo {sl['ganaron']} lo ganaron ({100 * sl['ganaron'] / sl['llegaron']:.0f} %) y solo {sl['wins']} de {f(sl['intentos'])} partidas fueron victoria "
    f"({100 * sl['wins'] / sl['intentos']:.1f} %). Los que lo ganaron lo hicieron con 7-8 parrilleros, 5-6 premium, 5-7 cocacoleros y 6 mozos, y casi sin segundos de sobra. "
    f"{sum(1 for p in P if p['resultado'].endswith('San Lorenzo / Boedo'))} jugadores quedaron trabados ahí (abandono o sin plata).</li>"
    f"<li><b>De Floresta a Nueva Chicago falta plata.</b> Con la receta del bot, después de la primera victoria en Floresta el saldo mediano es {money(med(l1_first))} "
    f"(mín. {money(min(l1_first))}, máx. {money(max(l1_first))}); Nueva Chicago pide unos $1.500 de stock y permisos. {len(l1_rep)} de {N} jugadores tuvieron que repetir Floresta para juntar plata antes de poder seguir.</li>"
    f"<li><b>Mucho tiempo de campaña es repetir niveles para juntar plata:</b> {f(len(farm))} de las {f(len(A))} partidas ({100 * len(farm) / len(A):.0f} %) fueron repeticiones de niveles ya ganados.</li>"
    "<li><b>Premio:</b> 30 % de las ventas + caja sobrante + tiempo sobrante; la ruleta suma en promedio un 25 %. "
    "En la <i>primera</i> victoria de cada cancha (desde Nueva Chicago) el premio es menor que lo que costó el stock y los permisos, así que el saldo baja; la plata se recupera repitiendo canchas ya ganadas, que no piden stock. Por eso la mitad de las partidas son repeticiones.</li>"
    "<li><b>Tower Defense:</b> CGT se gana ~74 % de las veces. Los otros tres no los gana ningún bot (La Renga llega a ~43 %; Los Redondos y Peregrinación, casi nada), pero terminarlos abre el nivel siguiente igual. "
    "Ojo: acá el bot juega mal los TD (los abandona rápido), así que sus números son un piso, no una medida de lo que haría una persona.</li>"
    "</ul>"
    '<div class="note"><b>Límites de la simulación.</b> Son bots que aprenden con reglas propias (tiempo de reacción que baja, memoria de faltantes, plan que se ajusta por prueba y error), '
    "no personas: no mejoran su estrategia con la creatividad de un jugador humano, no usan trucos de ruteo ni de orden de pedidos que alguien descubre jugando. "
    "Sirven para ver <i>dónde se traba la economía y la dificultad</i>, no para predecir cuántas personas pasarán Boca. Cada partida se juega con el motor real del juego, sin tocar Firebase ni el progreso guardado.</div>")

body.append("<h2>1. Cómo terminó cada jugador</h2>")
rowsO = []
for k, v in sorted(OUT.items(), key=lambda kv: -kv[1]):
    rowsO.append([html.escape(k), v, f"{100 * v / N:.0f} %", bar(v, N, k != "campeón")])
body.append(table(["Resultado", "Jugadores", "%", ""], rowsO))
stuck = defaultdict(int)
for p in P:
    if p["resultado"] != "campeón":
        nm = p["resultado"].split(" en ")[-1].split(" (")[0]
        stuck["Boca Juniors / La Boca" if nm.startswith("Boca") else nm] += 1
if stuck:
    body.append("<p><b>Dónde se quedaron:</b> " + ", ".join(f"{html.escape(k)} ({v})" for k, v in sorted(stuck.items(), key=lambda kv: -kv[1])) + ".</p>")

body.append("<h2>2. Embudo por cancha (solo intentos de progreso)</h2>"
            "<p><small>«Llegaron» = jugaron esa cancha al menos una vez. Los Tower Defense (azul) no frenan: terminar la partida, aunque se pierda, abre la siguiente.</small></p>")
rowsF, clsF = [], []
for x in funnel:
    rate = 100 * x["wins"] / x["intentos"] if x["intentos"] else 0
    rowsF.append([f'{x["pos"]}. {html.escape(x["name"])}', x["llegaron"], x["ganaron"],
                  f'{100 * x["ganaron"] / x["llegaron"]:.0f} %' if x["llegaron"] else "–", f'{rate:.0f} %', f(x["intentos"]),
                  f(x["primera"]), f(x["med_hasta"], 1), f(x["p90_hasta"], 0), bar(x["ganaron"], max(1, x["llegaron"]))])
    clsF.append("td" if x["td"] else "")
body.append(table(["Cancha", "Llegaron", "La ganaron", "% que la ganó", "% de partidas ganadas", "Partidas", "Ganó al 1.º", "Intentos hasta ganar (mediana)", "(p90)", ""], rowsF, clsF))

body.append("<h2>3. Tiempo y objetivos (partidas normales ganadas)</h2>"
            "<p><small>Segundos del reloj del juego. «Sobró» = lo que quedaba en el reloj al ganar; es lo que paga el premio por tiempo.</small></p>")
rowsT = []
for x in funnel:
    if x["td"]:
        continue
    w = x["winsrows"]
    lost = [r for r in x["todos"] if not r["gano"]]
    rowsT.append([f'{x["pos"]}. {html.escape(x["name"])}', f(med([r["reloj_de_la_cancha"] for r in x["todos"]]), 0), f(med([r["segundos_jugados"] for r in w]), 0),
                  f(med([r["segundos_que_sobraron"] for r in w]), 0), f(pct([r["segundos_que_sobraron"] for r in w], .1), 0),
                  f(med([r["avance_pct"] for r in lost]), 0) + " %" if lost else "–",
                  f(avg([r["velocidad_nivel"] for r in w]), 1), f(avg([r["parrilleros_contratados"] for r in w]), 1),
                  f(avg([r["premium_contratados"] for r in w]), 1), f(avg([r["cocacoleros_contratados"] for r in w]), 1),
                  f(avg([r["ferneteros_contratados"] for r in w]), 1), f(avg([r["mozos_contratados"] for r in w]), 1)])
body.append(table(["Cancha", "Reloj", "Segundos jugados al ganar", "Sobró (mediana)", "Sobró (peor 10 %)", "Avance al perder", "Velocidad (0–9)",
                   "Parrilleros", "Premium", "Cocacoleros", "Ferneteros", "Mozos"], rowsT))

body.append("<h2>4. Plata: con cuánto termina cada cancha</h2>"
            "<p><small>Partidas normales ganadas. Premio = 30 % de las ventas + caja sobrante + tiempo sobrante × $2 × número de cancha; la ruleta multiplica el total. "
            "«Stock + permisos» es lo que se gasta antes de jugar la primera vez. «Saldo al empezar» es la plata antes de esa compra; «Saldo al terminar», después de cobrar el premio.</small></p>")
rowsM = []
for x in funnel:
    if x["td"]:
        continue
    w = x["winsrows"]
    if not w:
        rowsM.append([f'{x["pos"]}. {html.escape(x["name"])}'] + ["–"] * 11)
        continue
    inv = [(r["gasto_permisos"] or 0) + (r["gasto_ingredientes"] or 0) for r in w if r["real"]]
    rowsM.append([f'{x["pos"]}. {html.escape(x["name"])}', money(med(inv)) if inv else "–", money(med([r["ventas"] for r in w])), money(med([r["caja_sobrante"] for r in w])),
                  money(med([r["premio_30pct_ventas"] for r in w])), money(med([r["premio_tiempo"] for r in w])), f(avg([r["ruleta"] for r in w]), 2) + "×",
                  money(med([r["premio_total"] for r in w])), money(med([r["saldo_antes"] for r in w])), money(med([r["saldo_final"] for r in w])),
                  money(pct([r["saldo_final"] for r in w], .1)), money(pct([r["saldo_final"] for r in w], .9))])
body.append(table(["Cancha", "Stock + permisos", "Ventas", "Caja sobrante", "30 % de ventas", "Premio por tiempo", "Ruleta (prom.)", "Premio total", "Saldo al empezar", "Saldo al terminar (mediana)", "peor 10 %", "mejor 10 %"], rowsM))

body.append("<h2>5. Boca (20 intentos)</h2>")
if boca and boca[0]["llegaron"]:
    b = boca[0]
    bj = [j for j in first if 15 in first[j]]
    rowsB = []
    for j in bj:
        xs = first[j][15]
        win = next((i + 1 for i, x in enumerate(xs) if x["gano"]), None)
        rowsB.append([f"Jugador {j}", len(xs), f(win) if win else "no lo pasó", f(max(x["avance_pct"] for x in xs), 0) + " %", money(xs[-1]["saldo_final"])])
    body.append(f"<p>Llegaron {len(bj)} jugadores; {b['ganaron']} lo pasaron. Intentos en Boca: {b['intentos']}.</p>")
    body.append(table(["Jugador", "Intentos", "Lo ganó en el intento", "Mejor avance", "Saldo al terminar"], rowsB))
else:
    body.append("<p>Ningún jugador llegó a Boca todavía.</p>")

body.append("<h2>6. Los 100 jugadores</h2>")
rowsP = [[f'Jugador {p["jugador"]}', html.escape(p["estilo_inicial"]), html.escape(p["estilo_final"]), p["reaccion_inicial_s"].replace(".", ","),
          p["reaccion_final_s"].replace(".", ","), html.escape(p["resultado"]), p["canchas_ganadas"], p["intentos"], p["repeticiones_por_plata"],
          p["partidas_de_tickets"], money(float(p["saldo_final"])), p["tickets_finales"], p["horas_de_juego"].replace(".", ",")] for p in P]
body.append(table(["Jugador", "Estilo inicial", "Estilo final", "Reacción inicial (s)", "Reacción final (s)", "Resultado", "Canchas ganadas", "Partidas", "Repeticiones por plata",
                   "Partidas de tickets", "Saldo final", "Tickets", "Horas de juego"], rowsP))

doc = f"<!doctype html><meta charset=utf-8><title>Simulación de {N} jugadores</title><style>{CSS}</style><main>{''.join(body)}</main>"
open(os.path.join(HERE, "informe.html"), "w", encoding="utf-8").write(doc)

# resumen por cancha en CSV
with open(os.path.join(HERE, "resumen_por_cancha.csv"), "w", encoding="utf-8-sig", newline="") as fh:
    w = csv.writer(fh, delimiter=";")
    w.writerow(["posicion", "cancha", "tipo", "jugadores_que_llegaron", "jugadores_que_la_ganaron", "partidas", "partidas_ganadas", "gano_al_primer_intento",
                "intentos_hasta_ganar_mediana", "segundos_jugados_al_ganar_mediana", "segundos_que_sobraron_mediana", "ventas_mediana", "premio_total_mediana",
                "saldo_al_terminar_mediana"])
    for x in funnel:
        wr = x["winsrows"]
        w.writerow([x["pos"], x["name"], "Tower Defense" if x["td"] else "normal", x["llegaron"], x["ganaron"], x["intentos"], x["wins"], x["primera"],
                    x["med_hasta"], med([r["segundos_jugados"] for r in wr]), med([r["segundos_que_sobraron"] for r in wr]),
                    med([r["ventas"] for r in wr]), med([r["premio_total"] for r in wr]), med([r["saldo_final"] for r in wr])])
print("ok", N, "jugadores,", len(A), "partidas")
