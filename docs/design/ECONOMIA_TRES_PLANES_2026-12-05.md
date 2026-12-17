# Economía, premios y tickets: diagnóstico y tres planes (2026-12-05)

**Estado: el usuario eligió el Plan C el 2026-12-05 y quedó implementado; la regla vigente está en [market-fridge.md](../../specs/features/market-fridge.md#economía-plan-c-ascenso-exigente--2026-12-05-vigente).** Este documento conserva el análisis. Todas las cifras salen de un **modelo** que reproduce las reglas actuales del código ([tools/BalanceAudit/economia/](../../tools/BalanceAudit/economia/)), no de partidas humanas. El modelo se validó contra un ensayo real: All Boys, 5 contrataciones y 9 mejoras, $1.000 vendidos, da un cobro de **$740**, igual al saldo medido en `unity-editmode-estrategias.csv`.

Pedido: que monedas y tickets hagan el juego atrapante, **sin agregar ni sacar funciones**. Las monedas compran mercadería, habilitación y contribución; perder tiene que doler; los tickets compran trabajadores extra; los TD solo dan monedas, sin costos ni extras.

---

## 1. Cómo funciona hoy (código al 2026-12-05)

| Pieza | Regla actual | Dónde |
|---|---|---|
| Plata dentro del nivel | Cada nivel abre con su caja fija (`startingCoins`) y la venta de cada pedido suma monedas. Contrataciones y velocidad se pagan con esas monedas. No se usa la billetera del Mercado. | `StreetBalance.CreateOfficialLevelBalances` |
| Cobro de victoria | **50 % de las ventas brutas + 2 × la caja sobrante**. La ruleta del Chulengo lo multiplica todo. | `StreetMarket.SettleAttempt` |
| Ruleta | ×1,5 / ×2,5 / ×3 / ×4 / ×3 / ×2,5 / ×1,5. Si no se gira, se cobra ×1. **No hay riesgo.** Promedio al azar ×2,57. La aguja tarda 0,7 s por barrida, así que el sector ×4 dura 0,1 s y se puede apuntar. | `StreetChulengo` |
| Mercadería | Cada ingrediente cuesta la mitad del precio de venta del producto. Solo los sándwiches gastan stock: Coca, cerveza y Fernet son barriles inagotables, y los sándwiches de Vélez también. All Boys tiene 200 chori y pan gratis. | `StreetMarket`, `market-fridge.md` |
| Habilitación + contribución | $500 + $500, iguales en todos los niveles. Se exigen en la primera vez de cada nivel, **TD incluidos**. Se gastan al empezar. | `StreetMarketPreparationCatalog.ItemPriceCents` |
| Repetir un nivel ganado | No pide stock ni permisos y **cobra completo**. | `IsReplayingCompletedLevel` |
| Derrota | Devuelve el stock, cobra el 50 % de las ventas que superen el récord del nivel y pierde los permisos. | `SettleAttempt` → `RestoreSnapshot` |
| Red de seguridad | Al desbloquear un nivel, completa el saldo hasta el costo de su mercadería. No cubre los permisos. | `GrantFirstUnlockStockBonus` |
| Tickets | 1 por victoria, incluidas repeticiones y TD. 3 tickets = 1 trabajador extra, solo en tradicionales desde Racing. Si se pierde, el extra canjeado se pierde. Las builds Development dan +30 tickets al iniciar. | `StreetGame`, `market-fridge.md` |

## 2. Diagnóstico medido (estado actual)

1. **Inflación descontrolada.** Un jugador normal termina la campaña con **≈ $252.000, o sea 57 entradas de Boca**. Desde el nivel 3 la plata ya no importa. La causa principal es la ruleta, que en promedio multiplica todo por 2,57 y nunca resta.
2. **Perder da plata.** En **11 de 15 niveles**, una primera derrota que venda ~60 % de la cuota deja *más* saldo que antes. El 50 % de lo vendido supera los $1.000 de permisos, y además se devuelve el stock. Ejemplo: perder Racing deja +$914.
3. **Los permisos castigan al revés.** Los $1.000 fijos equivalen al **95 % de lo que se vende en All Boys** y solo al **12 % de Boca**. Pesan sobre el principiante y no sobre el veterano.
4. **Posible bloqueo permanente en All Boys** (lectura de código, **no probado en Unity ni en el celular**). El jugador nuevo recibe $1.000 una sola vez (`EnsureInitialRequiredPermitsCredit`). Si pierde el primer intento, gasta los permisos, cobra poco y no tiene ningún nivel ganado para repetir. Según el modelo, eso afecta a **3 % (experto), 10 % (normal) y 24 % (casual)** de los jugadores nuevos. **Es un bug, se elija el plan que se elija.** **Corregido el 2026-12-05:** antes de la primera victoria, el saldo se completa hasta el costo de los permisos impagos (ver [market-fridge.md](../../specs/features/market-fridge.md)); EditMode `LosingTheFirstAllBoysAttemptNeverLocksTheProfile`.
5. **Repetir es gratis y paga todo.** Rinde $1.000–$4.000 por minuto. Ahorrar dentro del nivel no tiene sentido.
6. **Los tickets sobran y se pueden farmear.** Se llega a Racing con 10–13 tickets (3–4 extras), y repetir All Boys tres veces (≈ 7,5 min) da un extra para Boca.
7. **Los TD contradicen la regla pedida**: cobran $1.000 de permisos y dan ticket.
8. **La mercadería pesa menos de lo que parece.** Las bebidas se compran una sola vez y quedan para siempre, así que el único gasto que se repite son los sándwiches.
9. **La red de seguridad del desbloqueo** elimina el riesgo de progresar. Con la inflación actual casi nunca se activa, pero en cualquier plan más ajustado decide quién avanza.

## 3. Qué significa «atrapante» en números (metas)

Sin sumar funciones, el enganche sale de cuatro tensiones que ya existen: **la billetera justa** (llegar con lo justo al próximo nivel), **el ahorro dentro del nivel** (cada moneda sin gastar vale doble o más al cobrar), **la ruleta** (premio variable) y **el miedo a perder** (perder cuesta, pero se recupera rápido).

| Meta | Valor buscado |
|---|---|
| Neto de la primera victoria (jugador normal) | +15 % a +50 % de la entrada de ese nivel |
| Costo de perder | 60–90 % de la entrada |
| Recuperar una derrota | 1 a 3 repeticiones (≤ 6 min) |
| Jugadores trabados sin salida | 0 % |
| Repeticiones obligadas, casual | mediana ≤ 8, p90 ≤ 15 |
| Saldo al final, normal | 1 a 6 entradas de Boca |
| Parte del premio que depende de ahorrar | ≥ 35 % |
| Tickets al llegar a Racing | 6–11 (2–3 extras) |

## 4. Reglas comunes a los tres planes

- **TD: solo monedas.** Sin habilitación ni contribución ni tickets. Cobran con su propio coeficiente sobre las ventas, porque un TD vende entre 2 y 4 veces más que un nivel normal. Funcionan como **«día de cobro»**: cada TD financia el tramo siguiente.
- **All Boys sin permisos.** Es el tutorial, y así se elimina el bloqueo del punto 4.
- **Permisos proporcionales a las ventas del nivel**, mitad habilitación y mitad contribución.
- **Perder cuesta.** Se pierden los permisos y la mercadería ya cocinada; la derrota no paga ventas. Los tickets canjeados ya se pierden hoy y eso se mantiene.
- **La ruleta sigue sin riesgo** (decisión del usuario del 2026-11-29), pero más baja. Solo admite pasos de ×0,5, porque el código guarda numeradores sobre 2.
- No se tocan precios de venta, recetas, cuotas, tiempos ni costos de contratación dentro del nivel.

## 5. Los tres planes

Perfiles simulados (4.000 campañas cada uno, del 1 al 15 en orden):

| Perfil | Chance de ganar al primer intento (inicio → fin) | Caja sobrante al ganar | Ruleta |
|---|---|---|---|
| Casual | 75 % → 35 % | 10 % | al azar |
| Normal | 90 % → 50 % | 25 % | al azar |
| Experto | 97 % → 75 % | 40 % | siempre el máximo |

En las tablas, «premio con ruleta» es el del jugador normal con la ruleta promedio. «Costo de perder» = permisos + 62 % de la mercadería.

### Plan A · Mostrador justo (el cambio más chico)

**Idea:** se mantiene todo lo conocido y se ajustan números. Queda la red de seguridad del desbloqueo. Repetir sirve para recuperar plata y para ganar tickets, pero **solo paga el bono de caja sobrante**, no las ventas, que ya se cobraron con el récord.

| Perilla | Hoy | Plan A |
|---|---|---|
| Cobro de victoria | 50 % ventas + 2 × sobrante | **40 % ventas + 1 × sobrante** |
| Ruleta | 1,5 / 2,5 / 3 / 4 / 3 / 2,5 / 1,5 (prom. 2,57) | **1 / 1 / 1,5 / 2 / 1,5 / 1 / 1 (prom. 1,29)** |
| Permisos | $1.000 fijos | **30 % de las ventas esperadas** (All Boys $0) |
| Repetición | gratis, cobra todo | gratis, **cobra solo el bono de caja** (se reutiliza la regla de récord) |
| Derrota | devuelve stock, cobra ventas | **pierde lo cocinado y los permisos; no cobra** |
| Red de seguridad | sí | sí |
| TD | $1.000 permisos, 1 ticket, 50 % ventas | **sin costos, sin ticket, 25 % ventas + 1 × sobrante** |
| Tickets | 1 por victoria, 3 = extra | igual (excepto TD) |

| Pos. | Nivel | Ventas esperadas | Mercadería | Habilitación | Contribución | Entrada total | Premio base | Premio con ruleta (prom.) | Neto 1.ª victoria | Costo de perder | Repetición ganada |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | All Boys | 1.050 | 0 | 0 | 0 | 0 | 682 | 878 | 878 | 0 | 338 |
| 2 | Nueva Chicago | 2.100 | 1.000 | 300 | 300 | 1.600 | 1.368 | 1.758 | 158 | 910 | 678 |
| 3 | Camioneros (TD) | 3.800 | 0 | 0 | 0 | 0 | 1.905 | 2.449 | 2.449 | 0 | 2.449 |
| 4 | Vélez | 2.362 | 0 | 340 | 335 | 675 | 1.536 | 1.974 | 1.299 | 675 | 759 |
| 5 | Argentinos | 5.294 | 1.778 | 760 | 755 | 3.292 | 3.566 | 4.585 | 1.293 | 2.422 | 1.862 |
| 6 | Ferro | 3.622 | 1.075 | 520 | 515 | 2.110 | 2.355 | 3.027 | 917 | 1.702 | 1.164 |
| 7 | La Renga (TD) | 8.400 | 0 | 0 | 0 | 0 | 4.210 | 5.413 | 5.413 | 0 | 5.413 |
| 8 | Huracán | 4.500 | 1.475 | 645 | 645 | 2.765 | 2.928 | 3.764 | 999 | 2.204 | 1.450 |
| 9 | Independiente | 5.481 | 1.540 | 785 | 785 | 3.110 | 3.568 | 4.587 | 1.477 | 2.525 | 1.768 |
| 10 | Racing | 6.174 | 1.738 | 885 | 880 | 3.502 | 4.076 | 5.240 | 1.738 | 2.842 | 2.065 |
| 11 | Los Redondos (TD) | 9.700 | 0 | 0 | 0 | 0 | 4.860 | 6.249 | 6.249 | 0 | 6.249 |
| 12 | San Lorenzo | 7.534 | 2.232 | 1.080 | 1.075 | 4.388 | 4.959 | 6.376 | 1.989 | 3.477 | 2.502 |
| 13 | River | 7.691 | 2.208 | 1.100 | 1.100 | 4.408 | 5.199 | 6.685 | 2.277 | 3.561 | 2.729 |
| 14 | Peregrinación (TD) | 2.300 | 0 | 0 | 0 | 0 | 1.175 | 1.511 | 1.511 | 0 | 1.511 |
| 15 | Boca | 8.474 | 2.508 | 1.215 | 1.210 | 4.932 | 5.708 | 7.339 | 2.406 | 3.935 | 2.981 |

| Perfil | Trabados | Saldo final (mediana) | En entradas de Boca | Tickets al llegar a Racing | Tickets al final | Extras posibles | Derrotas | Repeticiones obligadas (mediana / p90) | Minutos de campaña |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Casual | 0 % | $9.421 | 1,6 | 10 | 16 | 5 | 12 | 6 / 15 | 224 |
| Normal | 0 % | $30.651 | 5,2 | 11 | 17 | 5 | 6 | 0 / 2 | 162 |
| Experto | 0 % | $95.422 | 16,3 | 8 | 13 | 4 | 2 | 0 / 0 | 115 |

**Pros:** el cambio más chico y el más fácil de explicar. Nadie queda trabado. Repetir premia el ahorro.
**Contras:** el más dependiente de que los TD paguen lo estimado. El neto de Chicago queda muy justo ($158). La red de seguridad sigue quitando riesgo al avanzar. Los tickets siguen sobrando.

### Plan B · Riesgo y recompensa (cada partido es una apuesta)

**Idea:** **todo intento cuesta, también las repeticiones** (se vuelve a la regla anterior al 2026-11-30). Se quita la red de seguridad. A cambio, el cobro es mayor, la ruleta tiene un ×2,5 en el centro y ahorrar dentro del nivel paga 1,5 veces.

| Perilla | Hoy | Plan B |
|---|---|---|
| Cobro de victoria | 50 % + 2 × sobrante | **35 % ventas + 1,5 × sobrante** |
| Ruleta | prom. 2,57 | **1 / 1,5 / 1,5 / 2,5 / 1,5 / 1,5 / 1 (prom. 1,50)** |
| Permisos | $1.000 fijos | **50 % de las ventas esperadas** (All Boys $0) |
| Repetición | gratis | **paga mercadería y permisos**, cobra completo |
| Derrota | devuelve stock | pierde lo cocinado y los permisos; no cobra |
| Red de seguridad | sí | **no** |
| TD | ver hoy | sin costos ni ticket, 25 % ventas + 1 × sobrante |
| Tickets | 1 por victoria | igual (excepto TD) |

| Pos. | Nivel | Ventas esperadas | Mercadería | Habilitación | Contribución | Entrada total | Premio base | Premio con ruleta (prom.) | Neto 1.ª victoria | Costo de perder | Repetición ganada |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | All Boys | 1.050 | 0 | 0 | 0 | 0 | 761 | 1.142 | 1.142 | 0 | 1.142 |
| 2 | Nueva Chicago | 2.100 | 1.000 | 500 | 500 | 2.000 | 1.526 | 2.289 | 289 | 1.310 | 789 |
| 3 | Camioneros (TD) | 3.800 | 0 | 0 | 0 | 0 | 1.905 | 2.858 | 2.858 | 0 | 2.858 |
| 4 | Vélez | 2.362 | 0 | 565 | 560 | 1.125 | 1.713 | 2.569 | 1.444 | 1.125 | 1.444 |
| 5 | Argentinos | 5.294 | 1.778 | 1.265 | 1.260 | 4.302 | 4.026 | 6.039 | 1.736 | 3.432 | 2.051 |
| 6 | Ferro | 3.622 | 1.075 | 865 | 860 | 2.800 | 2.626 | 3.939 | 1.139 | 2.392 | 1.139 |
| 7 | La Renga (TD) | 8.400 | 0 | 0 | 0 | 0 | 4.210 | 6.315 | 6.315 | 0 | 6.315 |
| 8 | Huracán | 4.500 | 1.475 | 1.075 | 1.070 | 3.620 | 3.266 | 4.900 | 1.280 | 3.060 | 1.280 |
| 9 | Independiente | 5.481 | 1.540 | 1.305 | 1.305 | 4.150 | 3.981 | 5.972 | 1.822 | 3.565 | 1.822 |
| 10 | Racing | 6.174 | 1.738 | 1.470 | 1.470 | 4.678 | 4.570 | 6.855 | 2.177 | 4.017 | 2.177 |
| 11 | Los Redondos (TD) | 9.700 | 0 | 0 | 0 | 0 | 4.860 | 7.290 | 7.290 | 0 | 7.290 |
| 12 | San Lorenzo | 7.534 | 2.232 | 1.795 | 1.795 | 5.822 | 5.556 | 8.334 | 2.511 | 4.912 | 2.611 |
| 13 | River | 7.691 | 2.208 | 1.835 | 1.830 | 5.872 | 5.876 | 8.814 | 2.942 | 5.026 | 2.954 |
| 14 | Peregrinación (TD) | 2.300 | 0 | 0 | 0 | 0 | 1.175 | 1.762 | 1.762 | 0 | 1.762 |
| 15 | Boca | 8.474 | 2.508 | 2.020 | 2.015 | 6.542 | 6.443 | 9.665 | 3.122 | 5.545 | 3.195 |

| Perfil | Trabados | Saldo final (mediana) | En entradas de Boca | Tickets al llegar a Racing | Tickets al final | Extras posibles | Derrotas | Repeticiones obligadas (mediana / p90) | Minutos de campaña |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Casual | 0 % | $10.069 | 1,3 | 10 | 16 | 5 | 12 | 8 / 15 | 240 |
| Normal | 0 % | $35.553 | 4,8 | 11 | 17 | 5 | 6 | 0 / 2 | 163 |
| Experto | 0 % | $142.822 | 19,1 | 8 | 13 | 4 | 2 | 0 / 0 | 115 |

**Pros:** la mayor tensión por partido. Es donde más pesa ahorrar (52 % del premio) y la ruleta tiene más emoción. Farmear tickets cuesta plata en todos los niveles menos All Boys.
**Contras:** **el plan más frágil.** Si los TD venden la mitad de lo estimado, el casual necesita 42 repeticiones (p90: 81). Las entradas de los niveles tardíos son altas (Boca $6.542). Además revierte una decisión reciente (repeticiones sin costo, 2026-11-30).

### Plan C · Ascenso exigente (los tickets son un trofeo) — **recomendado**

**Idea:** la billetera más ajustada al subir. Repetir **es gratis** y paga **el 25 % de las ventas más el bono de caja**: recupera, pero no infla. Los TD son el gran día de cobro. Los **tickets solo salen de primeras victorias de niveles normales**: 11 en toda la campaña, sin farmeo. Chicago es barato para que el segundo nivel no frustre.

| Perilla | Hoy | Plan C |
|---|---|---|
| Cobro de victoria | 50 % + 2 × sobrante | **35 % ventas + 1 × sobrante** |
| Ruleta | prom. 2,57 | **1 / 1 / 1,5 / 2 / 1,5 / 1 / 1 (prom. 1,29)** |
| Permisos | $1.000 fijos | **35 % de las ventas esperadas**; Chicago 10 %; All Boys $0 |
| Repetición | gratis, cobra todo | gratis, **25 % de las ventas + bono de caja** |
| Derrota | devuelve stock | pierde lo cocinado y los permisos; no cobra |
| Red de seguridad | sí | **no** (la reemplaza repetir) |
| TD | ver hoy | sin costos ni ticket, **30 % ventas** + 1 × sobrante |
| Tickets | 1 por victoria (y repeticiones) | **1 por primera victoria normal**; 3 = extra |

| Pos. | Nivel | Ventas esperadas | Mercadería | Habilitación | Contribución | Entrada total | Premio base | Premio con ruleta (prom.) | Neto 1.ª victoria | Costo de perder | Repetición ganada |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | All Boys | 1.050 | 0 | 0 | 0 | 0 | 630 | 810 | 810 | 0 | 456 |
| 2 | Nueva Chicago | 2.100 | 1.000 | 100 | 100 | 1.200 | 1.262 | 1.623 | 423 | 510 | 914 |
| 3 | Camioneros (TD) | 3.800 | 0 | 0 | 0 | 0 | 2.095 | 2.694 | 2.694 | 0 | 2.694 |
| 4 | Vélez | 2.362 | 0 | 395 | 395 | 790 | 1.418 | 1.823 | 1.033 | 790 | 1.025 |
| 5 | Argentinos | 5.294 | 1.778 | 885 | 880 | 3.542 | 3.301 | 4.245 | 702 | 2.672 | 2.458 |
| 6 | Ferro | 3.622 | 1.075 | 605 | 605 | 2.285 | 2.174 | 2.794 | 510 | 1.876 | 1.572 |
| 7 | La Renga (TD) | 8.400 | 0 | 0 | 0 | 0 | 4.630 | 5.953 | 5.953 | 0 | 5.953 |
| 8 | Huracán | 4.500 | 1.475 | 755 | 750 | 2.980 | 2.703 | 3.475 | 495 | 2.420 | 1.956 |
| 9 | Independiente | 5.481 | 1.540 | 915 | 915 | 3.370 | 3.294 | 4.235 | 865 | 2.785 | 2.385 |
| 10 | Racing | 6.174 | 1.738 | 1.030 | 1.030 | 3.798 | 3.767 | 4.843 | 1.046 | 3.137 | 2.759 |
| 11 | Los Redondos (TD) | 9.700 | 0 | 0 | 0 | 0 | 5.345 | 6.872 | 6.872 | 0 | 6.872 |
| 12 | San Lorenzo | 7.534 | 2.232 | 1.260 | 1.255 | 4.748 | 4.583 | 5.892 | 1.145 | 3.837 | 3.349 |
| 13 | River | 7.691 | 2.208 | 1.285 | 1.280 | 4.772 | 4.815 | 6.190 | 1.418 | 3.926 | 3.595 |
| 14 | Peregrinación (TD) | 2.300 | 0 | 0 | 0 | 0 | 1.290 | 1.659 | 1.659 | 0 | 1.659 |
| 15 | Boca | 8.474 | 2.508 | 1.415 | 1.410 | 5.332 | 5.284 | 6.794 | 1.461 | 4.335 | 3.934 |

| Perfil | Trabados | Saldo final (mediana) | En entradas de Boca | Tickets al llegar a Racing | Tickets al final | Extras posibles | Derrotas | Repeticiones obligadas (mediana / p90) | Minutos de campaña |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Casual | 0 % | $9.029 | 1,4 | 7 | 11 | 3 | 12 | 5 / 11 | 223 |
| Normal | 0 % | $28.103 | 4,5 | 7 | 11 | 3 | 6 | 0 / 1 | 163 |
| Experto | 0 % | $91.386 | 14,6 | 7 | 11 | 3 | 2 | 0 / 0 | 115 |

**Pros:** **el más robusto** (ver sensibilidad). Es el que menos repeticiones obliga al casual y el que menos infla. Cada ticket vale: llegan 7 a Racing (2 extras) y 3 más en el tramo final. El neto ajustado (+27 % de la entrada) mantiene la sensación de «llego justo».
**Contras:** no se pueden ganar tickets repitiendo, así que quien quiera farmear no encuentra cómo. Los netos ajustados en Ferro y Huracán (≈ $500) pueden sentirse mezquinos si la ruleta sale ×1.

## 6. Comparación y sensibilidad

| Métrica (jugador normal salvo aclaración) | Hoy | A | B | C |
|---|---:|---:|---:|---:|
| Ruleta: promedio / máximo | 2,57 / 4 | 1,29 / 2 | 1,50 / 2,5 | 1,29 / 2 |
| Neto 1.ª victoria / entrada (mediana) | 4,56 | 0,46 | 0,44 | **0,27** |
| Costo de perder / entrada | −0,23 (gana) | 0,80 | 0,85 | 0,82 |
| Minutos de repetición para recuperar una derrota | ≈ 0 | 4,6 | 5,1 | 4,2 |
| Parte del premio que depende de ahorrar | 50 % | 39 % | 52 % | 42 % |
| Trabados (casual / normal) | 24 % / 10 % | 0 / 0 | 0 / 0 | 0 / 0 |
| Saldo final en entradas de Boca | 57 | 5,2 | 4,8 | **4,5** |
| Repeticiones obligadas casual (mediana / p90) | 0 / 1 | 6 / 15 | 8 / 15 | **5 / 11** |
| Tickets al llegar a Racing | 13 | 11 | 11 | 7 |
| Minutos de repetición por extra (farmeo) | ≈ 7,5 | ≈ 7,5 | ≈ 7,5 (All Boys no tiene costo) | no se puede |

Sensibilidad: repeticiones obligadas del casual (mediana / p90). Normal: saldo final en entradas de Boca.

| Escenario | A casual | B casual | C casual | A / B / C normal |
|---|---:|---:|---:|---:|
| Base | 6 / 15 | 8 / 15 | 5 / 11 | 5,2 / 4,7 / 4,4 |
| TD venden la mitad | 13,5 / 27 | **42 / 81** | 17 / 31 | 3,5 / 3,3 / 2,8 |
| TD venden 1,5 veces | 3 / 13 | 5 / 10 | 3 / 7 | 7,0 / 6,4 / 6,3 |
| Ganar 10 puntos menos | 11 / 25 | 13 / 23 | 9 / 17 | 4,2 / 3,6 / 3,5 |
| Ahorrar la mitad | 9 / 26 | 11 / 20 | 7 / 14 | 2,6 / 1,9 / 2,2 |

**Límite común:** sin sumideros nuevos, el experto siempre acumula (14–19 entradas de Boca). La tensión económica queda para casual y normal. Para el experto, el atractivo es la Liga, los rankings por nivel y las insignias, que ya existen.

## 7. Recomendación

**Plan C**, con una salvedad: si al medir con personas los netos de Ferro y Huracán se sienten mezquinos, subir los permisos de C solo hasta el 30 %. El bloqueo de All Boys ya quedó corregido (2026-12-05) con la regla actual; los tres planes lo resuelven además con All Boys sin permisos.

## 8. Qué medir en partidas reales (con datos que ya se guardan)

| KPI | Fuente actual | Meta |
|---|---|---|
| Ganar al primer intento por nivel | `winsByLevel` / `lossesByLevel`, `attemptsStarted` | 60–90 % temprano, 35–60 % tarde |
| Intentos por primera victoria | `StreetMatchRecord` por nivel | ≤ 2,5 |
| Abandonos | `abandons` | < 10 % de los intentos |
| Caja sobrante / (ventas + caja) | `leftoverCents`, `grossSalesCents`, `initialCoinsCents` | 15–40 % al ganar |
| Gasto en contratación y velocidad | `hireSpendCents`, `speedSpendCents` | comparar por perfil |
| Multiplicador de ruleta | `rewardCents` / (`halfSalesRewardCents` + `leftoverBonusCents`) | promedio ≈ el del plan |
| Saldo al empezar cada nivel | `totalBalanceCents` del recibo anterior | 1,0–1,6 entradas |
| Repeticiones entre niveles nuevos | partidas de niveles ya ganados | casual ≤ 8 |
| Tickets ganados, gastados y extras usados | `tickets.totalEarned/Spent`, `hiresByRole`, `WonWithoutTicketExtras` | 2–3 extras usados al llegar a Boca |
| Gasto en permisos | **no se registra hoy** (se deduce del saldo) | — |

Protocolo: el de la auditoría ([game-design.md](../audits/2026-12-01-auditoria-integral/game-design.md#protocolo-mínimo-de-partidas-y-puntuaciones)), con perfil nuevo sin los +30 tickets de QA (usar una build no-Development).

## 9. Qué se tocaría si se aprueba (Plan C implementado el 2026-12-05)

| Cambio | Tipo |
|---|---|
| Coeficientes de cobro (`gross/2`, `Coins × 200`) | número |
| Numeradores de la ruleta | número |
| Permisos por nivel en lugar de `ItemPriceCents` fijo | regla chica (de constante a cálculo por nivel) |
| TD sin permisos, sin ticket y con coeficiente propio | regla chica (condición por tipo de nivel) |
| Derrota sin `RestoreSnapshot` ni cobro de ventas | regla chica (dos líneas) |
| Repetición (A: solo bono; C: 25 % de ventas; B: vuelve a pedir costos) | regla chica |
| Red de seguridad del desbloqueo (B y C la apagan) | una llamada |
| Ticket solo en primera victoria normal (C) | condición en `EnsureVictoryTicketAwarded` |

Cualquier cambio exige actualizar [market-fridge.md](../../specs/features/market-fridge.md) y la [tabla de balance](../BALANCE_ACTUAL_NIVELES.md), y migrar saldos ya inflados (hay que decidir si se respetan o se recortan).

## 10. Límites del modelo

- Las ventas de los TD salen de ensayos que **no ganaron** (Camioneros 107/120, La Renga 255/440, Redondos 31/440, Luján 21/440), extrapoladas a 440. **Confianza baja**, sobre todo Redondos y Luján.
- Las chances de ganar de cada perfil son **supuestos**: no hay partidas humanas de la campaña completa.
- Se supone que se vende la cuota más un 5 % y que se compra exactamente lo que falta. No se modelan compras de sobra ni la fuga de stock en derrotas parciales.
- Racing, San Lorenzo, River y Boca **no ganaron** en el barrido de bots: si en la práctica no se pueden ganar, ninguna economía lo arregla.

### Cómo repetir las cuentas

```bash
python3 -I tools/BalanceAudit/economia/final.py "$PWD/tools/BalanceAudit/economia"
```

```bash
python3 -I tools/BalanceAudit/economia/sens.py "$PWD/tools/BalanceAudit/economia"
```

Los planes se definen al principio de `final.py`; las reglas y perfiles, en `planes.py`; los datos de los niveles, en `economia.py`. `final.py` deja un `final.json` en la carpeta actual.
