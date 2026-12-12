"""Modelo económico de Hay Chori y Paty (no es partida real; reproduce reglas del código al 2026-12-05).

Reglas actuales modeladas (StreetMarket.SettleAttempt, StreetGame, StreetChulengo):
- Cobro de victoria = 50% ventas brutas + 2 x caja sobrante del nivel; la ruleta multiplica todo.
- Derrota: stock restaurado, cobra 50% de ventas por encima del récord del nivel, permisos consumidos.
- Repetición de nivel ganado: sin stock, sin permisos, cobro completo.
- Bono de primer desbloqueo: completa el saldo hasta el costo de stock del siguiente nivel.
- Coca/cerveza/Fernet no se consumen (barriles); Vélez: sándwiches inagotables; All Boys: 200 chori/pan gratis.
- Tickets: 1 por victoria (incluidas repeticiones), 3 = 1 trabajador extra (Racing+ tradicional).
"""
import random, statistics as st, json, sys

PRICE = [5, 5, 10, 12, 5, 12, 7]                 # venta por producto
PACK = [1.5, 1.0, 1.5, 1.0, 4.0, 5.0, 2.5, 3.5, 4.0, 2.0]  # $ por unidad de ingrediente
RECIPE = [[0, 1], [2, 3], [4, 1], [5, 1], [6], [8, 9], [7]]
CONSUMED = {0, 1, 2, 3}                           # sólo sándwiches gastan stock

# id, nombre, tipo, segundos, metas[7], caja, hire bases P/C/Pr/F/M, factor speed
LEVELS = {
 0: ("All Boys", "N", 120, [200,0,0,0,0,0,0], 0, [15,0,0,0,0], 1.0),
 1: ("Nueva Chicago", "N", 150, [200,0,0,0,200,0,0], 10, [20,20,0,0,0], 1.5),
 9: ("Camioneros", "TD", 300, None, 20, [20,20,0,0,0], 1.0),
 2: ("Vélez", "N", 180, [180,120,0,0,150,0,0], 0, [25,25,0,0,0], 2.25),
 12: ("Argentinos", "N", 315, [118,105,85,80,115,76,90], 500, [70,70,90,80,80], 21.0),
 3: ("Ferro", "N", 210, [185,125,60,0,155,0,75], 0, [30,30,35,0,0], 3.25),
 13: ("La Renga", "TD", 480, None, 40, [30,30,35,0,0], 3.25),
 11: ("Huracán", "N", 225, [188,128,65,60,158,0,78], 10, [30,30,40,0,0], 3.875),
 4: ("Independiente", "N", 240, [190,130,70,65,160,65,80], 20, [35,35,45,40,0], 4.5),
 5: ("Racing", "N", 260, [210,145,80,75,175,75,90], 250, [40,40,50,200,50], 6.0),
 10: ("Los Redondos", "TD", 480, None, 40, [40,40,50,120,50], 6.0),
 6: ("San Lorenzo", "N", 300, [230,175,110,95,205,90,115], 250, [45,45,55,50,55], 8.0),
 7: ("River", "N", 340, [250,180,110,95,210,90,115], 800, [50,50,65,55,60], 10.5),
 14: ("Peregrinación", "TD", 480, None, 100, [55,55,70,65,65], 13.5),
 8: ("Boca", "N", 315, [275,195,120,110,225,100,125], 800, [55,55,70,65,65], 13.5),
}
ORDER = [0, 1, 9, 2, 12, 3, 13, 11, 4, 5, 10, 6, 7, 14, 8]
# Ventas brutas estimadas de un TD ganado (extrapoladas de ensayos Unity 2026-12-02: Camioneros 3380/107
# hinchas, La Renga 4849/255, Redondos 302/31, Luján 111/21). Confianza baja.
TD_GROSS = {9: 3800, 13: 8400, 10: 9700, 14: 2300}
EXTRAS_ELIGIBLE = {12, 5, 6, 7, 8}  # tradicional Racing+ (Argentinos sólo si Racing ya está abierto)

def quota_gross(lid):
    g = LEVELS[lid][3]
    return sum(q * PRICE[p] for p, q in enumerate(g)) if g else TD_GROSS[lid]

def required_units(lid):
    req = [0] * 10
    g = LEVELS[lid][3]
    if not g: return req
    for p, q in enumerate(g):
        if q == 0 or p == 5 or (lid == 2 and p < 4): continue
        for i in RECIPE[p]: req[i] += q
    if lid == 0:  # piso gratuito de All Boys
        req[0] = max(0, req[0] - 200); req[1] = max(0, req[1] - 200)
    return req

def hire_cost(base, n):  # n-ésima contratación pagada (1-based)
    f = {1: 1, 2: 2.5, 3: 5}.get(n, n * (n + 1) / 2 - 1)
    import math
    return math.ceil(base * f / 5) * 5

def team_cost(lid, paid_hires, speed_levels):
    """Costo dentro del nivel repartiendo contrataciones pagadas en round-robin entre roles habilitados."""
    import math
    bases = [b for b in LEVELS[lid][5] if b > 0]
    cnt = [0] * len(bases); c = 0
    for k in range(paid_hires):
        r = k % len(bases); cnt[r] += 1; c += hire_cost(bases[r], cnt[r])
    sp = [5, 10, 15, 20, 30, 45, 65, 90, 125]
    c += sum(math.ceil(s * LEVELS[lid][6] / 5) * 5 for s in sp[:speed_levels])
    return c

# ---------------------------------------------------------------- reglas parametrizables
CURRENT = dict(
    name="Actual", sales_share=0.5, leftover_mult=2.0,
    wheel=[1.5, 2.5, 3, 4, 3, 2.5, 1.5], pack_mult=1.0,
    permits=lambda lid, g: 1000,               # habilitación + contribución
    td_permits=True, replay_free=True, replay_share=1.0,
    loss_restores_stock=True, loss_pays_sales=True, unlock_bonus=True,
    tickets_first=1, tickets_replay=1, tickets_td=1, redeem=3, caja=None,
)

def entry_cost(rules, lid, stock):
    """Costo de entrada (compra de stock + permisos) y nuevo stock tras comprar."""
    if LEVELS[lid][1] == "TD":
        return (rules["permits"](lid, quota_gross(lid)) if rules["td_permits"] else 0), stock
    req = required_units(lid); buy = 0.0; new = stock[:]
    for i in range(10):
        miss = max(0, req[i] - stock[i])
        buy += miss * PACK[i] * rules["pack_mult"]; new[i] += miss
    return buy + rules["permits"](lid, quota_gross(lid)), new

def consume(lid, stock):
    g = LEVELS[lid][3]; new = stock[:]
    if not g: return new
    for p, q in enumerate(g):
        if p in CONSUMED and not (lid == 2):
            for i in RECIPE[p]: new[i] = max(0, new[i] - q)
    return new

def payout_base(rules, lid, leftover_frac, extra=1.05):
    g = quota_gross(lid) * (extra if LEVELS[lid][1] == "N" else 1.0)
    caja = LEVELS[lid][4] if rules["caja"] is None else rules["caja"].get(lid, LEVELS[lid][4])
    left = leftover_frac * (g + caja)
    return rules["sales_share"] * g + rules["leftover_mult"] * left, g

PROFILES = {
    # p_win por posición (1..15) interpolado lineal de inicio a fin; fracción de caja que sobra; ruleta
    "Casual":  dict(p0=.75, p1=.35, left=.10, wheel="azar", replays_per_win=0.3),
    "Normal":  dict(p0=.90, p1=.50, left=.25, wheel="azar", replays_per_win=0.5),
    "Experto": dict(p0=.97, p1=.75, left=.40, wheel="max", replays_per_win=0.2),
}

def wheel_value(rules, mode, rng):
    w = rules["wheel"]
    if mode == "max": return max(w)
    if mode == "cobrar": return 1.0
    return rng.choice(w)

def simulate(rules, prof, rng, verbose=False):
    P = PROFILES[prof]; wallet = 0.0; stock = [0] * 10; tickets = 0; minutes = 0.0
    log = []; losses = 0; replays = 0; stuck_events = 0; best = {}
    won = set()
    for pos, lid in enumerate(ORDER):
        p = P["p0"] + (P["p1"] - P["p0"]) * pos / (len(ORDER) - 1)
        if LEVELS[lid][1] == "TD": p = min(.95, p + .05)
        attempts = 0
        while True:
            cost, stock_after = entry_cost(rules, lid, stock)
            # sin plata: repetir el nivel ganado más rentable hasta poder pagar
            guard = 0
            while wallet < cost and won and guard < 200:
                best_lid = max(won, key=lambda l: replay_value(rules, l, P) / LEVELS[l][2])
                wallet += replay_value(rules, best_lid, P, rng) - replay_cost(rules, best_lid)
                minutes += LEVELS[best_lid][2] / 60 + .5; replays += 1; guard += 1
                tickets += rules["tickets_replay"] if LEVELS[best_lid][1] == "N" else 0
                stuck_events += 1
            if wallet < cost: return dict(stuck=True, pos=pos, lid=lid)
            wallet -= cost; stock = stock_after; attempts += 1
            minutes += LEVELS[lid][2] / 60 + 1.0
            if rng.random() < p:
                base, g = payout_base(rules, lid, P["left"])
                m = wheel_value(rules, P["wheel"], rng)
                wallet += base * m
                stock = consume(lid, stock)
                tickets += rules["tickets_td"] if LEVELS[lid][1] == "TD" else rules["tickets_first"]
                won.add(lid); best[lid] = g
                prev_wallet = wallet
                if rules["unlock_bonus"] and pos + 1 < len(ORDER):
                    nxt = ORDER[pos + 1]
                    need = entry_cost(dict(rules, permits=lambda a, b: 0, td_permits=False), nxt, stock)[0]
                    if wallet < need: wallet = need
                log.append((LEVELS[lid][0], attempts, round(wallet), tickets))
                break
            else:
                losses += 1
                g_lost = quota_gross(lid) * rng.uniform(.4, .9)
                if rules["loss_restores_stock"]: stock = stock  # restaurado
                else: stock = consume_partial(lid, stock, g_lost / max(1, quota_gross(lid)))
                if rules["loss_pays_sales"]:
                    gain = max(0, .5 * g_lost - .5 * best.get(lid, 0)); wallet += gain; best[lid] = max(best.get(lid, 0), g_lost)
                if not rules["loss_restores_stock"]:
                    pass
        # repeticiones voluntarias (por tickets o gusto)
        if rng.random() < P["replays_per_win"] and won:
            l = rng.choice(sorted(won))
            wallet += replay_value(rules, l, P, rng) - replay_cost(rules, l); replays += 1
            minutes += LEVELS[l][2] / 60 + .5
            tickets += rules["tickets_replay"] if LEVELS[l][1] == "N" else 0
    return dict(stuck=False, wallet=wallet, tickets=tickets, minutes=minutes, losses=losses,
                replays=replays, forced=stuck_events, log=log)

def consume_partial(lid, stock, frac):
    g = LEVELS[lid][3]; new = stock[:]
    if not g or lid == 2: return new
    for p, q in enumerate(g):
        if p in CONSUMED:
            for i in RECIPE[p]: new[i] = max(0, new[i] - int(q * frac))
    return new

def replay_cost(rules, lid):
    if rules["replay_free"]: return 0.0
    if LEVELS[lid][1] == "TD": return 0.0
    req = required_units(lid)
    stock_part = sum(req[i] * PACK[i] * rules["pack_mult"] for i in range(10) if i in (0, 1, 2, 3, 4, 5))
    return stock_part + rules["permits"](lid, quota_gross(lid))

def replay_value(rules, lid, P, rng=None):
    base, _ = payout_base(rules, lid, P["left"])
    share = 1.0 if LEVELS[lid][1] == "TD" else rules["replay_share"]
    m = (sum(rules["wheel"]) / len(rules["wheel"])) if P["wheel"] == "azar" else max(rules["wheel"])
    return base * m * share

def table(rules):
    rows = []
    stock = [0] * 10
    for pos, lid in enumerate(ORDER):
        name, kind = LEVELS[lid][0], LEVELS[lid][1]
        cost, stock2 = entry_cost(rules, lid, stock)
        permits = rules["permits"](lid, quota_gross(lid)) if (kind == "N" or rules["td_permits"]) else 0
        rowp = {}
        for prof, P in PROFILES.items():
            base, g = payout_base(rules, lid, P["left"])
            mE = sum(rules["wheel"]) / len(rules["wheel"]); mM = max(rules["wheel"])
            rowp[prof] = dict(base=base, ev=base * mE, mx=base * mM)
        loss = permits + (0 if rules["loss_restores_stock"] else (cost - permits) * .65) \
               - (.5 * quota_gross(lid) * .65 if rules["loss_pays_sales"] else 0)
        rows.append(dict(pos=pos + 1, lid=lid, name=name, kind=kind, secs=LEVELS[lid][2],
                         gross=quota_gross(lid), stock=cost - permits, permits=permits, entry=cost,
                         normal_base=rowp["Normal"]["base"], normal_ev=rowp["Normal"]["ev"],
                         exp_max=rowp["Experto"]["mx"], casual_ev=rowp["Casual"]["ev"],
                         net_normal=rowp["Normal"]["ev"] - cost, loss=loss,
                         replay_normal=replay_value(rules, lid, PROFILES["Normal"]) - replay_cost(rules, lid)))
        stock = consume(lid, stock2)
    return rows

def campaign_stats(rules, n=4000, seed=7):
    out = {}
    for prof in PROFILES:
        rng = random.Random(seed); res = [simulate(rules, prof, rng) for _ in range(n)]
        ok = [r for r in res if not r["stuck"]]
        out[prof] = dict(
            stuck_pct=100 * (1 - len(ok) / n),
            wallet_med=st.median([r["wallet"] for r in ok]) if ok else 0,
            tickets_med=st.median([r["tickets"] for r in ok]) if ok else 0,
            minutes_med=st.median([r["minutes"] for r in ok]) if ok else 0,
            losses_med=st.median([r["losses"] for r in ok]) if ok else 0,
            forced_med=st.median([r["forced"] for r in ok]) if ok else 0,
            forced_p90=sorted(r["forced"] for r in ok)[int(.9 * len(ok))] if ok else 0,
        )
    return out
