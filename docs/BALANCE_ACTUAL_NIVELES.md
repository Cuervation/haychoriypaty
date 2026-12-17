# Balance vigente de campaña — fuente maestra

**Corte técnico:** 2026-12-12 · **Checkout:** `/Users/celestino/HayChoriYPaty` · **Unity:** `6000.6.3f1`.

Esta es la **única tabla actual de niveles**. El selector contiene **15 posiciones visibles: 11 niveles normales (Huracán incluido desde 2026-11-27) y 4 Tower Defense**. No confundir posición visible con ID estable. Hay 11 modos tradicionales (Huracán ID11 lo es desde 2026-11-27; antes era el Bonus Track); Camioneros ID9, Los Redondos ID10, La Renga ID13 y Peregrinación ID14 son Tower Defense. Los contratos de [Street automation](../specs/features/street-automation.md), [Tower Defense](../specs/features/tower-defense.md), [Huracán](../specs/features/huracan-bonus-track.md), [Argentinos Juniors](../specs/features/argentinos-juniors.md) y [Mercado](../specs/features/market-fridge.md) describen mecánicas y evidencia; no mantienen copias alternativas de esta tabla.

## Fuentes y prioridad

1. Runtime C# efectivo: `StreetSimulation.CampaignOrder`, `LevelNames`/`LevelDisplayNames`, `StreetBalance.CreateOfficialLevelBalances()`, `StreetBonusTrackState`, `TowerDefenseLevelConfig`/`TowerDefenseGameMode` y progresión de `StreetGame`.
2. `Assets/Scenes/Main.unity` serializa 15 catálogos, 15 duraciones y campos globales; **no serializa `levelBalances`**. Las metas, caja, precios de contratación y multiplicadores efectivos para niveles tradicionales provienen de los defaults de código.
3. `Main` conserva `levelGoals` agregados legacy y un catálogo/duración heredados de Camioneros ID9. En campaña ID9/ID10/ID13/ID14 esas columnas no controlan los pedidos ni victoria: el runtime TD solo permite Chori/Coca y no usa cuotas ni deadline. No borrar ni “corregir” esos campos de compatibilidad basándose en esta tabla.
4. Los siete precios oficiales de venta se seleccionan por ID de producto y no por el precio guardado del jugador. El producto Fernet conserva una discrepancia de etiqueta/volumen entre runtime y referencia visual; consultar [product.md](../specs/product.md), no deducir ni cambiar receta/arte desde esta tabla.

## Tabla maestra

Los IDs de producto son estables: **0** Chori, **1** Paty, **2** Bondiola, **3** Vacío, **4** Coca, **5** Fernet, **6** cerveza. Metas en formato `ID=cantidad`; el total es informativo y la victoria tradicional exige cada meta habilitada.

| Pos. | ID | Club / ubicación | Modalidad | Tiempo de nivel | Catálogo efectivo | Metas / condición terminal | Caja | Plantel inicial gratis | Primer hire pagado P/C/Pr/F/M ($) | Factor speed* | Meta/min** |
|---:|---:|---|---|---:|---|---|---:|---|---|---:|---:|
| 1 | 0 | All Boys / Floresta | Tradicional | 110 s | 0 | 0=200 (200) | 0 | 1 P | 15/—/—/—/— | ×1,00 | 109,09 |
| 2 | 1 | Nueva Chicago / Mataderos | Tradicional | 135 s | 0,4 | 0=200; 4=200 (400) | 10 | 1 P | 20/20/—/—/— | ×1,50 | 177,78 |
| 3 | 9 | CGT - Plaza de Mayo | TD en valla en C como La Renga (2026-11-23, a pedido; antes valla horizontal), cocina y footer de Nueva Chicago a su tamaño exacto (escala 1), estaciones preinstaladas | Sin deadline | 0,4 | 400 hinchas finitos (2026-12-16, a pedido; antes 240 desde el 2026-12-14 y, antes de eso, 120); completar y retirar todos para ganar; pierde si uno con pedido pendiente llega a salida | 20 (2026-11-24, a pedido; antes 50 y, antes de eso, 500) | Ninguno | Parrillero y Cocacolero **$20 / $150 / $300 / $450 / $650 / $850 / $1150 / $1400** por compra y **+$500** por cada una desde la novena (1900, 2400…) (2026-12-16, a pedido; antes solo los cuatro primeros, máximo 4 por rol, y antes 20, 50, 100, 180 de Nueva Chicago); **sin tope por rol** | **RAMPA VIGENTE desde 2026-12-16 (a pedido): veinte tramos de 20 hinchas, velocidad ×1,20 a ×3,70 y pedidos de hasta 12 unidades por producto; tabla completa en [tower-defense.md](features/tower-defense.md#cgt-id9-400-hinchas-tabla-agresiva-sin-tope-y-precios-nuevos--2026-12-16-vigente); lo que sigue es el historial anterior de doce tramos** — fanSpeed 0.096875 (2026-11-26, a pedido: +25 % a la velocidad inicial y, con ella, a todos los tramos; antes 0.0775 y, antes del 2026-11-18, 0.20475); rampa de dificultad creciente (2026-11-24, a pedido: la tabla "E" de La Renga; antes ×1,00 a ×1,66): doce tramos de 20 hinchas (2026-12-14, a pedido; antes de 10, sobre 120) con velocidad ×1,20 a ×2,30 (+0,10 por tramo; 2026-11-26, a pedido; antes ×1,16 a ×2,04 con +0,08 y, antes del 2026-11-24, ×1,00 a ×1,88), cantidad 2/3/4/5 unidades por producto (2026-11-26, a pedido: más 2 y 3 unidades y más pedidos con los dos productos desde el tramo 2, y 4 y 5 unidades según la dificultad; antes solo hasta 3, con 0/100 desde el hincha 70) 0/0/0/0, 45/15/0/0, 45/35/5/0, 35/45/15/0, 25/50/20/5, 15/50/25/10, 10/45/30/15, 5/40/35/20, 0/35/40/25, 0/25/45/30, 0/15/45/40 y 0/0/50/50, y 2º producto 20, 60, 70, 75, 80, 85, 90, 95 y 100 % desde el hincha 160 (tabla en el contrato); **con el cupo anterior de 3 por rol el equipo máximo perdía con esta rampa (2026-11-26)**: 6 contrataciones con mejoras de velocidad y monedas ilimitadas atienden 87/120 (79/120 con la velocidad ×1,20 + 0,10) (con la rampa anterior la misma prueba gana; la anterior a esa ganaba 120/120 con 331 entregas con 6 contrataciones y mejoras de velocidad); mejora de velocidad propia **$5 / $100 / $200 / $400 / $600 / $800 / $1000 / $1200 / $1400** y MAX ×1,90 (2026-12-16, a pedido; antes $5 y $100 a $800 de a $100 desde el 2026-12-09 y, antes, la curva de All Boys 5…125 desde el 2026-12-01); sin los demás cambios de La Renga del 2026-11-23 (200 hinchas, 0 monedas, precios de Ferro, guardias); en la C con 6 contrataciones una partida automática gana 120/120 con 140 entregas (una sola partida, sin barrido); balance NO certificado | N/A |
| 4 | 2 | Vélez / Liniers | Tradicional | 170 s | 0,1,4 | 0=180; 1=120; 4=150 (450) | 0 | 1 P | 25/25/—/—/— | ×2,25 | 158,82 |
| 5 | 12 | Argentinos Juniors / La Paternal | Tradicional, **cocina pasiva** como Vélez más la cerveza (2026-12-11: 15 s menos, cuotas ajustadas y la velocidad por mejora de ese día quedó reemplazada el 2026-12-14: hoy Parrillero +6 y Cocacolero +10, como en todos) | 180 s | 0,1,4,6 | 0=190; 1=140; 4=160; 6=155 (645) | 10 | 1 P + 1 C | 50/50/—/—/— (sin Premium, Fernet ni Mozo) | $15 inicial, luego curva de contratación | 215,00 |
| 6 | 3 | Ferro / Caballito | Tradicional | 195 s | 0,1,2,4,6 | 0=185; 1=150; 2=90; 4=155; 6=120 (700) | 0 | 1 P | 30/30/35/—/— | ×3,25 | 215,38 |
| 7 | 13 | La Renga / Autódromo Bs. As. | Tower Defense: valla en C, cocina pasiva y footer de Ferro | Sin deadline | 0,1,2,4,6 | 520 hinchas (2026-12-07, a pedido; antes 440); completar y retirar todos; pierde si uno llega a la salida con pedido pendiente | 40 | 1 P | 30/30/35/—/— **+10 % y otro +10 %** desde la 2.ª compra de cada rol (la 1.ª conserva el precio de Ferro), cada paso redondeado hacia arriba a múltiplo de 5 (2026-12-06; Parrillero/Cocacolero 30, 95, 185, 330, 515, 730…; Premium 35, 110, 215, 385, 595, 850…; crecimiento de Ferro; **mejora de velocidad** de Ferro (20, 35, 50, 65, 100, 150, 215, 295, 410) con el mismo +10 % y otro +10 % desde la 2.ª compra: 20, 45, 65, 85, 125, 185, 265, 360, 505, 2026-12-06) | `fanSpeed` 0.1875, separación de 70 px lógicos; [rampa de La Renga, 2026-12-07](../specs/features/la-renga.md#rampa-de-hinchas-de-la-renga--2026-12-07-vigente-supersede-la-de-2026-11-30): 26 tramos de 20, ×1,00 a ×3,00, máximo 3 productos y pedidos de hasta 5 unidades por producto. Sin tope por rol. Balance no certificado. | N/A |
| 8 | 11 | Huracán / Parque Patricios | Tradicional (2026-11-27, a pedido: antes Bonus Track; dificultad entre Ferro e Independiente) | 210 s | 0,1,2,3,4,6 (el menú de Ferro más vacío) | 0=188; 1=128; 2=65; 3=60; 4=158; 6=78 (677) | 10 | 1 P | 30/30/40/—/— | ×3,875 | 193,43 |
| 9 | 4 | Independiente / Avellaneda | Tradicional | 240 s | 0,1,2,3,4,6,5 | 0=190; 1=150; 2=105; 3=100; 4=160; 5=75; 6=100 (880) | 20 | 1 P | 35/35/45/40/— | ×4,50 | 220,00 |
| 10 | 5 | Racing Club / Avellaneda | Tradicional, cocina activa | 260 s | 0,1,2,3,4,6,5 | 0=210; 1=145; 2=80; 3=75; 4=175; 5=75; 6=90 (850) | 250 | 1 P + 1 Pr + 1 M | 40/40/50/200/50 | ×6,00 | 196,15 |
| 11 | 10 | Los Redondos / Tandil | TD en la C invertida, con la cocina activa de Racing (7 estaciones, Parrilleros cocinan y Mozos entregan; 2026-11-25, a pedido), estaciones preinstaladas | Sin deadline | 0,1,2,3,4,5,6 (los 7 de Racing; antes 0,1,2,4,6) | 440 hinchas; completar y retirar todos; pierde si uno llega a la salida con pedido pendiente | 40 (2026-11-24); equipo inicial 1 P + 1 Pr + 1 M (como Racing) | Ninguno (sin tope de trabajadores por rol) | como Racing (nivel 5): P 40, C 40, Pr 50, M 50 y su crecimiento por compra; **F 120** propio (2026-11-26, a pedido; antes 200 como Racing) con el mismo crecimiento: 120, 300, 600, 1.080, 1.680…; **+30 % (redondeado hacia arriba a múltiplo de 5) desde el 2.º trabajador de cada rol, el inicial incluido** (2026-12-06, a pedido; Parrillero 55, 130, 260, 470…; Cocacolero 40, 130…; Premium y Mozo 65, 65, 165, 325…; Fernetero 120, 390, 780, 1405…); mejora de velocidad de Racing **+30 %** (2026-12-06; 40, 80, 120, 160, 235, 355, 510, 705, 975) | `fanSpeed` 0.1535625, separación de 70 px lógicos; [rampa de Los Redondos, 2026-11-30](../specs/features/tower-defense.md#rampa-de-hinchas-de-los-redondos--2026-11-30): 22 tramos de 20, ×1,00 a ×2,68, máximo 3 productos y 3 unidades por producto. Balance no certificado. | N/A |
| 12 | 6 | San Lorenzo / Boedo | Tradicional, cocina activa | 295 s | 0,1,2,3,4,6,5 | 0=230; 1=210; 2=120; 3=130; 4=205; 5=110; 6=140 (1145) | 250 | 2 P + 1 M | 45/45/55/50/55 | ×8,00 | 232,88 |
| 13 | 7 | River Plate / Núñez | Tradicional, cocina activa | 340 s | 0,1,2,3,4,6,5 | 0=250; 1=180; 2=110; 3=95; 4=210; 5=90; 6=115 (1050) | 800 | 1 P | 50/50/65/55/60 | ×10,50 | 185,29 |
| 14 | 14 | Peregrinación a Luján / Moreno | TD horizontal, estaciones preinstaladas (no comprables) | Sin deadline | 0,1,2,3,4,6,5 | 440 peregrinos; atender y retirar todos; fuga incompleta produce derrota | 100 | 1 P + 1 M; una estación física de cada uno de los siete tipos | 55/55/70/65/65 (base ID8 Boca) | fanSpeed base 0.102375 × rampa de ×1,10 a ×2,30 (22 tramos de 20); entrada continua: separación 58 px, intervalo 0,1 s; speed UI +6% (2026-12-14; antes +10%), primer costo70 | N/A |
| 15 | 8 | Boca Juniors / La Boca | Tradicional, cocina activa | 315 s (2026-11-26, a pedido: +5 s; antes 310 s, y 340 s hasta el 2026-11-23) | 0,1,2,3,4,6,5 | 0=275; 1=195; 2=120; 3=110; 4=225; 5=100; 6=125 (1150) | 800 | 1 P + 1 M; máximo **3 Parrilleros Premium** (2026-12-08, a pedido) | 55/55/70/65/65 | ×13,50 | 219,05 |

**Abreviaturas:** P = Parrillero; C = Cocacolero; Pr = Parrillero Premium; F = Fernetero; M = Mozo; `—` = rol no disponible en esa modalidad/catálogo, no un hire gratuito. En Tower Defense serpenteante (Los Redondos, La Renga) P/C se contratan al elegir área, con máximo de tres de cada tipo en cada una de las dos áreas compartidas; en Camioneros y Peregrinación la contratación es de un toque en el puesto del rol; Camioneros tiene un máximo de cuatro por rol y Luján sigue sin tope (desde el 2026-11-30). Huracán obtiene empleados por sus cartas.

- **Orden persistido distinto de la presentación:** `CampaignOrder = [0,1,9,2,12,3,13,11,4,5,10,6,7,14,8]` (desde 2026-12-03; antes `…,7,8,14`). Ferro habilita La Renga, que habilita Huracán; ganar Huracán habilita Independiente (desde 2026-11-27; antes bastaba una estrella del bonus); Racing habilita Los Redondos; River habilita Peregrinación y Peregrinación habilita Boca (último nivel desde 2026-12-03, a pedido). SaveData v9 conserva desbloqueos explícitos por ID y migra los accesos anteriores; `unlockedLevel` queda como dato legacy.
- **Efectos especiales:** Huracán dura 120 s efectivos, pausa en cinco decisiones en 20/40/60/80/100 s (la tercera es Super Bonus), puntúa entregas/cierres y termina por reloj; los umbrales 3000/6500/10000 son provisionales. Tower Defense no tiene reloj/cuotas/tickets de contratación; IDs9/10/13 comienzan sin trabajadores y conservan sus reglas de producto/ola, mientras ID14 empieza con1 P +1 M, usa los siete productos y atiende60 peregrinos. ID9 atiende120 hinchas; ID10/13 atienden60 al desaparecer cada hincha. Ver contrato de cada modo para derrota, tickets y evidencia.
- **ID9/ID10 legacy:** `StreetBalance` y Main conservan datos tradicionales de compatibilidad por ID; para ID9 figuran380 s y factor ×17; para ID10 los valores tradicionales históricos incluyen315 s y factor ×21. Ninguno de esos objetivos/reloj/productos/starter define el runtime TD. Los tres TD serpenteantes abren con$500 y contratan P/C desde$60. No exponen control de mejora de velocidad. ID14 conserva su velocidad de ruta `.035`, pero expone speed +6% por compra (2026-12-14; antes +10%) con precios del source balance Boca ID8: factor13.50, primer costo70; la progresión común de hires/speed afecta precios de compra, no la ola. La compra/settlement y persistencia continúan usando el intento de campaña común.

## Propuesta de reloj vigente (2026-12-12, a pedido)

Se acortan cinco niveles, sin tocar objetivos ni economía. All Boys 110 s (1:50), Nueva Chicago 135 s (2:15), Vélez 170 s (2:50), Ferro 195 s (3:15) y Huracán 210 s (3:30). Argentinos queda en 180 s; Independiente 240, Racing 260, San Lorenzo 295, River 340 y Boca 315 s sin cambios. Los cuatro modos Tower Defense no usan deadline.

## Economía compartida (modos tradicionales salvo excepción indicada)

### Venta, contratación y speed

| ID | Producto | Precio oficial de venta |
|---:|---|---:|
| 0 | Chori | $5 |
| 1 | Paty | $5 |
| 2 | Bondiola | $10 |
| 3 | Vacío | $12 |
| 4 | Coca | $5 |
| 5 | Fernet | $12 |
| 6 | Cerveza en lata | $7 |

Cada rol habilitado tiene su propia curva de contratación. El primer trabajador gratuito no consume tier pagado; las contrataciones por tickets, donde estén habilitadas, tampoco avanzan esa curva. Pagos posteriores multiplican la base de la fila: tiers 1, 2 y 3 usan ×1, ×2,5 y ×5; desde el cuarto hire el factor es `n(n+1)/2 − 1`, redondeado hacia arriba al múltiplo de $5. Contratar es ilimitado para los modos tradicionales mientras se pueda pagar. Boca (ID 8) tuvo un máximo de 3 Parrilleros Premium entre el 2026-12-08 y el 2026-12-16; se sacó a pedido. `maxStaff`/caps serializados son legacy; Tower Defense tiene su propio máximo por tipo y área.

**Velocidad por puesto (2026-12-14, a pedido):** en las 15 posiciones (11 normales y 4 Tower Defense), cada mejora de velocidad suma **+6 %** a la **cocción** de los parrilleros (Parrillero y Premium; `StreetBalance.CookSpeedIncrease`) y **+10 %** a todo lo demás, para todos los roles (`StreetBalance.speedIncrease`): preparación de bebidas, caminata, agarre y entrega, también la de los parrilleros (2026-12-15, a pedido; antes sus traslados iban al 6 %). Se empieza en ×1,00 y las nueve mejoras llegan a ×1,54 (cocción) y ×1,90 (resto). La card de velocidad muestra siempre el multiplicador y el paso `+10%` de los trabajadores, nunca la velocidad de cocción, también en una cancha donde solo se contratan cocineros (All Boys). Sin excepción en Argentinos. Reemplaza el paso único de +6 % que estuvo unas horas ese mismo día. Los precios de las mejoras no cambian. Salvo Argentinos, los costos base `$5/$10/$15/$20/$30/$45/$65/$90/$125` se multiplican por el factor de la fila y se redondean hacia arriba a $5. Argentinos aplica ×3,00 solo para obtener la primera compra de $15 y usa la curva de contratación a partir de esa base:

| Factor | Costos de las 9 mejoras ($) |
|---:|---|
| ×1,00 | 5 / 10 / 15 / 20 / 30 / 45 / 65 / 90 / 125 |
| ×1,50 | 10 / 15 / 25 / 30 / 45 / 70 / 100 / 135 / 190 |
| ×2,25 | 15 / 25 / 35 / 45 / 70 / 105 / 150 / 205 / 285 |
| ×3,25 | 20 / 35 / 50 / 65 / 100 / 150 / 215 / 295 / 410 |
| ×4,50 | 25 / 45 / 70 / 90 / 135 / 205 / 295 / 405 / 565 |
| ×6,00 | 30 / 60 / 90 / 120 / 180 / 270 / 390 / 540 / 750 |
| ×8,00 | 40 / 80 / 120 / 160 / 240 / 360 / 520 / 720 / 1000 |
| ×10,50 | 55 / 105 / 160 / 210 / 315 / 475 / 685 / 945 / 1315 |
| ×13,50 | 70 / 135 / 205 / 270 / 405 / 610 / 880 / 1215 / 1690 |
| Argentinos: base $15 y curva de contratación | 15 / 40 / 75 / 135 / 210 / 300 / 405 / 525 / 660 |

La cocina activa de Parrillero/Premium aplica CookWorkRate +6% por nivel de speed solo a la cocción; sus traslados, agarre y entrega, y todos los demás roles, +10%. Detalles de producción física y excepciones de stock están en [active-cooks-mozos](../specs/features/active-cooks-mozos.md) y [market-fridge](../specs/features/market-fridge.md).

### Mercado, liquidación y alcance de la evidencia

El saldo/stock de Mercado persiste; compras requieren efectivo, sin crédito. Inicio de partida, balance de apertura, hires/speed y progreso de partida son por intento; resultados y liquidación se enlazan al mismo intento persistente. La política exacta de stock, reservas, pagos de victoria, tickets e idempotencia pertenece a [market-fridge.md](../specs/features/market-fridge.md), no duplicada aquí. Huracán usa scoring/tickets propios; TD comparte el settlement de campaña pero su cocina de Chori/Coca no activa el gate de cuotas/ingredientes tradicional.

**Premio de la victoria (2026-12-15, a pedido):** 30 % de las ventas (primera vez o repetida) + caja sobrante + segundos sobrantes × $2 × número de la cancha; la derrota no cobra y los Tower Defense no dan monedas. Reemplaza el 50 % / 35 % del Plan D. Regla en [market-fridge.md](../specs/features/market-fridge.md#premio-de-la-victoria-ventas-caja-y-tiempo--2026-12-15-vigente).

**Economía Plan D (2026-12-06), resumen; la regla completa está en [market-fridge.md](../specs/features/market-fridge.md#economía-plan-d-td-dan-tickets-y-niveles-normales-dan-monedas--2026-12-06-vigente):** los niveles normales dan solo monedas: primera victoria 50 % de ventas + 1 × sobrante, repetición 35 % + 1 × sobrante, Chulengo ×1/×1/×1,5/×2/×1,5/×1/×1, sin ticket. Los TD dan solo tickets: ninguna moneda, 1 ticket cada 2:30 de juego activo (gane o no; el sobrante se guarda), multiplicado por un sobre de figuritas ×1/×1,5/×2 (40/40/20 %). Derrota sin cobro y sin devolver stock; perfil nuevo con $1.000. Permisos (habilitación + contribución) = 25 % de las ventas de la cuota redondeado a $5 (Chicago 10 %):

| Pos. | Nivel | Permisos |
|---:|---|---:|
| 1 | All Boys | $0 |
| 2 | Nueva Chicago | $500 (2026-12-09; antes $200 con el 10 %) |
| 3 / 7 / 11 / 14 | TD | $0 |
| 4 | Vélez | $565 |
| 5 | Argentinos | $885 (2026-12-11; $445 habilitación + $440 contribución) |
| 6 | Ferro | $1.050 (2026-12-14, por las metas nuevas; antes $865) |
| 8 | Huracán | $1.075 |
| 9 | Independiente | $1.590 |
| 10 | Racing | $1.470 |
| 12 | San Lorenzo | $2.075 (rebalanceo del 2026-12-07; antes $1.795) |
| 13 | River | $1.835 |
| 15 | Boca | $2.020 |

**La tabla describe configuración efectiva, no demuestra ganabilidad.** Objetivo/min = suma de cuotas tradicionales ÷ duración ×60; no es throughput observado ni garantía de victoria. River/Boca usan apertura U adoptada sin prueba humana actualizada; Chicago/Redondos mantienen metas altas no certificadas como imposibles o ganables.

## Estado de validación por modo (al corte)

- **Peregrinación ID14:** fila de balance **provisional, NO certificada ganable**; abre con 100 monedas, 1 P + 1 M y una estación física de cada uno de los siete tipos, sin compras/placement de equipamiento durante la partida. Curva de precios Boca ID8 (hire base55/55/70/65/65 en orden P/C/Pr/F/M; speed first70), `fanSpeed .102375` base, con [rampa exclusiva de 440 peregrinos](../specs/features/peregrinacion-lujan.md#rampa-de-hinchas-vigente--2026-11-29); sin tope por rol (se mantienen costos progresivos). Footer Boca-like 3×2 ya tuvo captura; las capturas anteriores de cards de equipo comprables son obsoletas para el nuevo panel `INSTALADO`. Ganabilidad con la nueva rampa requiere validación. [Contrato](../specs/features/peregrinacion-lujan.md), [informe](reports/PEREGRINACION_IMPLEMENTACION_2026-11-10.md).

- **La Renga ID13:** implementación y compilación estática de cuatro assemblies; pruebas Unity y capturas reales pendientes por MCP bloqueado. No aceptación completa. [Contrato](../specs/features/la-renga.md) e [informe](reports/LA_RENGA_IMPLEMENTACION_2026-11-10.md).

- **Tower Defense:** la revisión anterior de diez hinchas registra 67 EditMode y 4 PlayMode aprobados. La revisión posterior de mesas/servicio registra 36 EditMode únicos `PASS`, 9 PlayMode únicos `PASS` y 1 `FAIL`: entrega A/B/C, recursos y Game View 540×960 aprobados, pero la política probada en ola natural terminó 35/36 unidades y un escape. No declarar aceptación/victoria natural completa. Detalle y evidencia en el contrato TD. Suite global, APK y dispositivo: `NOT_RUN`.
- **Argentinos Juniors:** balance y progresión ID12 cubiertos en integración inicial 33/33 EditMode; pruebas de camisetas v2/escudo, Firestore, captura Game View del nivel y Android aún `NOT_RUN`/`BLOCKED` según criterio. No equivale a aceptación visual o end-to-end.
- **Huracán:** modo Bonus Track implementado; la tabla conserva sus reglas de fuente, pero aceptación completa de partida/umbrales visuales/dispositivo continúa pendiente. Ver matriz del contrato.
- No hay evidencia de playthrough humano de una campaña fresca completa con la configuración actual.
