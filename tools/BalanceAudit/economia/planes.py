"""Comparación de planes económicos. Modelo, no partida real. Ejecutar: python3 -I planes.py"""
import math, random, statistics as st, sys, json
sys.path.insert(0, sys.argv[1] if len(sys.argv) > 1 else '.')
from economia import LEVELS, ORDER, PRICE, PACK, RECIPE, quota_gross, required_units, hire_cost

CONSUMED = {0, 1, 2, 3}
NORMAL_IDS = [l for l in ORDER if LEVELS[l][1] == "N"]

def wheel_ev(w): return sum(w) / len(w)

def consumed_cost(lid, pack_mult):
    """Costo de ingredientes que un nivel gana-y-gasta (sándwiches; bebidas son barril)."""
    g = LEVELS[lid][3]
    if not g or lid == 2: return 0.0
    c = 0.0
    for p, q in enumerate(g):
        if p in CONSUMED:
            for i in RECIPE[p]: c += q * PACK[i] * pack_mult
    if lid == 0: c = max(0.0, c - 200 * (PACK[0] + PACK[1]) * pack_mult)
    return c

def drinks_capital(lid, pack_mult):
    g = LEVELS[lid][3]
    if not g: return 0.0
    return g[4] * PACK[6] * pack_mult + g[6] * PACK[7] * pack_mult

class Plan:
    def __init__(self, name, **k):
        self.name = name
        d = dict(sales_share=.5, leftover_mult=2.0, td_sales_share=.5, td_leftover_mult=2.0,
                 wheel=[1.5, 2.5, 3, 4, 3, 2.5, 1.5], pack_mult=1.0, permit_pct=None, permit_flat=1000,
                 permit_free=(), td_permits=True, replay_entry=False, replay_mode="full",
                 loss_restore=True, loss_pays=True, unlock_bonus=True,
                 t_first=1, t_replay=1, t_td=1, redeem=3, initial=1000, allboys_permit_credit_once=True)
        d.update(k); self.__dict__.update(d)

    def permits(self, lid):
        if LEVELS[lid][1] == "TD" and not self.td_permits: return 0.0
        if lid in self.permit_free: return 0.0
        if self.permit_pct is None: return float(self.permit_flat)
        pct = self.permit_pct(lid) if callable(self.permit_pct) else self.permit_pct
        return 5 * math.ceil(quota_gross(lid) * pct / 5)

    def payout(self, lid, left_frac, extra=1.05):
        td = LEVELS[lid][1] == "TD"
        g = quota_gross(lid) * (1.0 if td else extra)
        caja = LEVELS[lid][4]
        left = left_frac * (g + caja)
        s, l = (self.td_sales_share, self.td_leftover_mult) if td else (self.sales_share, self.leftover_mult)
        return s * g, l * left, g

    def replay_gain(self, lid, left_frac, mult):
        sales, bonus, g = self.payout(lid, left_frac)
        td = LEVELS[lid][1] == "TD"
        if self.replay_mode == "full" or td: gain = (sales + bonus) * mult
        elif self.replay_mode == "bonus_only": gain = bonus * mult            # ventas ya cobradas en el récord
        else: gain = (sales * self.replay_mode + bonus) * mult                # fracción de ventas
        cost = 0.0
        if self.replay_entry and not td:
            cost = consumed_cost(lid, self.pack_mult) + self.permits(lid)
        return gain - cost

PROFILES = {
    "Casual":  dict(p0=.75, p1=.35, left=.10, wheel="azar", extra_replays=.3),
    "Normal":  dict(p0=.90, p1=.50, left=.25, wheel="azar", extra_replays=.5),
    "Experto": dict(p0=.97, p1=.75, left=.40, wheel="max", extra_replays=.2),
}

def mult(plan, mode, rng):
    return max(plan.wheel) if mode == "max" else rng.choice(plan.wheel)

def entry(plan, lid, stock):
    if LEVELS[lid][1] == "TD": return plan.permits(lid), stock
    req = required_units(lid); new = stock[:]; buy = 0.0
    for i in range(10):
        miss = max(0, req[i] - stock[i]); buy += miss * PACK[i] * plan.pack_mult; new[i] += miss
    return buy + plan.permits(lid), new

def consume(lid, stock, frac=1.0):
    g = LEVELS[lid][3]; new = stock[:]
    if not g or lid == 2: return new
    for p, q in enumerate(g):
        if p in CONSUMED:
            for i in RECIPE[p]: new[i] = max(0, new[i] - int(q * frac))
    return new

def run(plan, prof, rng):
    P = PROFILES[prof]; wallet = float(plan.initial); stock = [0] * 10
    stock = [max(a, b) for a, b in zip(stock, required_units(0))]
    tickets = 0; minutes = 0.0; losses = 0; forced = 0; voluntary = 0; won = []
    at_racing = None; wallet_curve = []; loss_costs = []; payouts = []
    for pos, lid in enumerate(ORDER):
        p = P["p0"] + (P["p1"] - P["p0"]) * pos / (len(ORDER) - 1)
        if LEVELS[lid][1] == "TD": p = min(.95, p + .05)
        if lid == 5: at_racing = tickets
        while True:
            cost, after = entry(plan, lid, stock)
            guard = 0
            while wallet < cost and won and guard < 400:
                best = max(won, key=lambda l: plan.replay_gain(l, P["left"], wheel_ev(plan.wheel)) / (LEVELS[l][2] + 30))
                gain = plan.replay_gain(best, P["left"], mult(plan, P["wheel"], rng))
                if gain <= 0: guard = 400; break
                wallet += gain; minutes += (LEVELS[best][2] + 30) / 60; forced += 1; guard += 1
                if LEVELS[best][1] == "N": tickets += plan.t_replay
            if wallet < cost:
                return dict(stuck=True, pos=pos + 1, name=LEVELS[lid][0])
            before = wallet
            wallet -= cost; stock = after; minutes += (LEVELS[lid][2] + 60) / 60
            if rng.random() < p:
                s, b, g = plan.payout(lid, P["left"]); m = mult(plan, P["wheel"], rng)
                wallet += (s + b) * m; payouts.append((s + b) * m)
                stock = consume(lid, stock)
                tickets += plan.t_td if LEVELS[lid][1] == "TD" else plan.t_first
                won.append(lid)
                if plan.unlock_bonus and pos + 1 < len(ORDER):
                    nxt = ORDER[pos + 1]
                    if LEVELS[nxt][1] == "N":
                        need = entry(Plan("x", permit_flat=0, pack_mult=plan.pack_mult), nxt, stock)[0]
                        wallet = max(wallet, need)
                break
            losses += 1
            frac = rng.uniform(.35, .9)
            if not plan.loss_restore: stock = consume(lid, stock, frac)
            gain = .5 * quota_gross(lid) * frac if plan.loss_pays else 0.0
            wallet += gain
            loss_costs.append(before - wallet)
        wallet_curve.append(wallet)
        if won and rng.random() < P["extra_replays"]:
            l = rng.choice(won); wallet += plan.replay_gain(l, P["left"], mult(plan, P["wheel"], rng))
            minutes += (LEVELS[l][2] + 30) / 60; voluntary += 1
            if LEVELS[l][1] == "N": tickets += plan.t_replay
    return dict(stuck=False, wallet=wallet, tickets=tickets, minutes=minutes, losses=losses, forced=forced,
                at_racing=at_racing, curve=wallet_curve, loss_costs=loss_costs, voluntary=voluntary)

def pct(v, q): v = sorted(v); return v[min(len(v) - 1, int(q * len(v)))] if v else 0

def campaign(plan, n=3000, seed=11):
    out = {}
    for prof in PROFILES:
        rng = random.Random(seed); res = [run(plan, prof, rng) for _ in range(n)]
        ok = [r for r in res if not r["stuck"]]; stuck = [r for r in res if r["stuck"]]
        where = {}
        for r in stuck: where[r["name"]] = where.get(r["name"], 0) + 1
        boca_entry = entry(plan, 8, [0] * 10)[0]
        out[prof] = dict(
            trabados_pct=round(100 * len(stuck) / n, 1), donde=where,
            saldo_final_med=round(st.median([r["wallet"] for r in ok])) if ok else None,
            saldo_final_en_entradas_boca=round(st.median([r["wallet"] for r in ok]) / boca_entry, 1) if ok else None,
            tickets_al_llegar_racing=st.median([r["at_racing"] for r in ok]) if ok else None,
            tickets_final=st.median([r["tickets"] for r in ok]) if ok else None,
            extras_posibles=int(st.median([r["tickets"] for r in ok]) // plan.redeem) if ok else None,
            minutos_campana_med=round(st.median([r["minutes"] for r in ok])) if ok else None,
            derrotas_med=st.median([r["losses"] for r in ok]) if ok else None,
            repeticiones_forzadas_med=st.median([r["forced"] for r in ok]) if ok else None,
            repeticiones_forzadas_p90=pct([r["forced"] for r in ok], .9) if ok else None,
            costo_derrota_med=round(st.median([c for r in ok for c in r["loss_costs"]])) if ok and any(r["loss_costs"] for r in ok) else None,
        )
    return out

def per_level(plan, prof="Normal"):
    P = PROFILES[prof]; rows = []; stock = [max(a, b) for a, b in zip([0]*10, required_units(0))]
    best_rate = 0.0
    evw = wheel_ev(plan.wheel)
    for pos, lid in enumerate(ORDER):
        cost, after = entry(plan, lid, stock)
        s, b, g = plan.payout(lid, P["left"])
        base = s + b; ev = base * evw
        perm = plan.permits(lid)
        loss = perm + (0 if plan.loss_restore else .62 * consumed_cost(lid, plan.pack_mult)) - (.5 * g * .62 if plan.loss_pays else 0)
        rep = plan.replay_gain(lid, P["left"], evw); rep_rate = rep / ((LEVELS[lid][2] + 30) / 60)
        rec_min = (loss / best_rate) if best_rate > 0 and loss > 0 else 0
        skill = b / base if base else 0
        rows.append(dict(pos=pos + 1, nivel=LEVELS[lid][0], tipo=LEVELS[lid][1], min=round(LEVELS[lid][2] / 60, 1),
                         ventas=round(g), stock=round(cost - perm), permisos=round(perm), entrada=round(cost),
                         cobro_base=round(base), cobro_ruleta=round(ev), neto_1a=round(ev - cost),
                         entrada_vs_cobro_prev=None, derrota=round(loss), min_recuperar=round(rec_min, 1),
                         repeticion=round(rep), por_min_rep=round(rep_rate), habilidad_pct=round(100 * skill)))
        best_rate = max(best_rate, rep_rate)
        stock = consume(lid, after)
    for i in range(1, len(rows)):
        rows[i]["entrada_vs_cobro_prev"] = round(rows[i]["entrada"] / max(1, rows[i - 1]["cobro_ruleta"]), 2)
    return rows

# ------------------------------------------------------------------------- planes
ACTUAL = Plan("Actual")
COMMON_TD = dict(td_permits=False, t_td=0, permit_free=(0,))

A = Plan("A · Mostrador justo",
         sales_share=.5, leftover_mult=1.0, td_sales_share=.25, td_leftover_mult=1.0,
         wheel=[1.0, 1.25, 1.5, 2.0, 1.5, 1.25, 1.0],
         permit_pct=.20, replay_entry=False, replay_mode="bonus_only",
         loss_restore=False, loss_pays=False, unlock_bonus=True,
         t_first=1, t_replay=1, redeem=3, **COMMON_TD)

B = Plan("B · Riesgo y recompensa",
         sales_share=.5, leftover_mult=2.0, td_sales_share=.30, td_leftover_mult=1.0,
         wheel=[1.0, 1.5, 2.0, 3.0, 2.0, 1.5, 1.0],
         permit_pct=.30, replay_entry=True, replay_mode="full",
         loss_restore=False, loss_pays=False, unlock_bonus=False,
         t_first=1, t_replay=1, redeem=3, **COMMON_TD)

C = Plan("C · Ascenso exigente",
         sales_share=.4, leftover_mult=1.5, td_sales_share=.35, td_leftover_mult=1.0,
         wheel=[1.0, 1.25, 1.5, 2.5, 1.5, 1.25, 1.0],
         permit_pct=lambda lid: .10 if lid == 1 else .40, replay_entry=False, replay_mode=.25,
         loss_restore=False, loss_pays=False, unlock_bonus=False,
         t_first=1, t_replay=0, redeem=3, **COMMON_TD)

PLANS = [ACTUAL, A, B, C]

if __name__ == "__main__":
    out = {}
    for plan in PLANS:
        out[plan.name] = dict(niveles=per_level(plan), campana=campaign(plan),
                              ruleta=dict(valores=plan.wheel, ev=round(wheel_ev(plan.wheel), 2), max=max(plan.wheel)))
    json.dump(out, open('resultados.json', 'w'), ensure_ascii=False, indent=1)
    for name, o in out.items():
        print("\n=====", name, "ruleta EV", o["ruleta"]["ev"])
        for r in o["niveles"]:
            print("{pos:>2} {nivel:<14}{tipo:<3} V{ventas:>6} E{entrada:>6} (st{stock:>5} pe{permisos:>5}) cobro{cobro_base:>6}/{cobro_ruleta:>6} neto{neto_1a:>7} der{derrota:>6} rec{min_recuperar:>5}m rep{repeticion:>6} {por_min_rep:>5}/min hab{habilidad_pct:>3}% E/prev {entrada_vs_cobro_prev}".format(**r))
        for prof, c in o["campana"].items(): print(prof, c)
