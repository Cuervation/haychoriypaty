# San Lorenzo — bitácora de decisiones del experimento

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


## Decisión A1 — iniciar aprendizaje con BalancedRoleFirst
- Fecha: 2026-10-28 (UTC; timestamp exacto en el JSON del run).
- Partidas previas: ninguna.
- Configuración: balance vigente; 270 s, $250, cuotas oficiales intactas, 1 Parrillero + 1 Mozo iniciales; seed 1337.
- Observación: es la primera partida; no hay datos experimentales aún.
- Hipótesis previa: la estrategia equilibrada que refuerza Mozo, luego cocina y especialistas, puede evitar que una línea esté desatendida y revelar el primer cuello de botella sin alterar el balance.
- Alternativas consideradas: priorizar cocina, servicio, o velocidad.
- Motivo: usar la política más balanceada como punto inicial; no se presupone que sea ganadora.
- Cambio experimental: ninguno; solo seleccionar estrategia de compra BalancedRoleFirst.
- Predicción: producir trazas comparables cada 30 s para los siete productos, stock preparado, estados de trabajadores y efectivo; si pierde, usar el déficit y estados intermedios para definir A2.
- Criterio de utilidad: no se declara estrategia útil a partir de A1 sola; se contrasta con A2–A4 y luego se congela una política antes de B–E.
- Resultado: pendiente, escrito antes del inicio.
- Conclusión/próximo paso: analizar JSON de A1 y decidir A2 explícitamente antes de iniciarla.

## A1 — resultado observado y decisión A2
- Resultado real: derrota al agotar 270 s, seed 1337, estrategia BalancedRoleFirst.
- Entregas/objetivos (IDs 0–6): `164/230, 135/175, 100/110, 83/95, 149/205, 86/90, 101/115`; faltantes `[66,40,10,12,56,4,14]`. Caja final `$1100`; nivel velocidad 9; parrilleros 4, Premium 3, cocacoleros 3, ferneteros 2, mozos 4.
- Acciones compradas: refuerzo de Mozo, Parrillero, Premium, Cocacolero y Fernetero; Speed 1–3; luego 3 Mozos, 2 Parrilleros, 2 Cocacoleros, 1 Fernetero, 1 Premium; Speed 4–9.
- Telemetría final: pedidos no atendidos `[31,23,11,7,20,2,6]`; acumulación cocida en mesa (P0 45, P1 46, P3 19, P4 12, P6 12) y cuatro trabajadores inactivos de rol sin asignar. Mozo acumuló 233 s idle; Fernetero 315 s; Cocacolero 200 s. El déficit mayor fue Chori (66) y luego Coca (56); como hubo comida cocida acumulada y Mozo inactivo durante gran parte del partido, no concluir todavía que toda la falta de servicio se deba a cocina.
- Hipótesis/decisión siguiente: A2 usa la estrategia pre-registrada FoodFirst (3 Parrilleros, 2 Premium, 2 Mozos, 1 Cocacolero, 1 Fernetero objetivo inicial, luego expansión y velocidad). Motivo: probar si más capacidad inicial de producción reduce el faltante de Chori; los datos de A1 también justifican observar si la distribución de roles y el cuello de entrega vuelven a dejar stock cocido sin servir.
- Alternativa descartada para A2: repetir BalancedRoleFirst, que no permitiría separar el efecto de política; no se alteran balance, stock, reglas ni el tiempo real de la ronda.
- Predicción/criterio: comparar entregas a 270 s, stock en mesa, pedidos y segundos idle por rol; no se afirma que FoodFirst vaya a ganar. Próximo paso: ejecutar A2 por UI real a `Time.timeScale=1`.

## Decisión A2 — iniciar aprendizaje con FoodFirst
- Preinscripción: ejecutar A2 con el orden de prioridad FoodFirst, sin alterar el balance; seed 407.
- Hipótesis: el faltante de Chori observado en A1 puede reducirse con más parrilleros y premium antes de ampliar especialistas.
- Alternativa considerada: ServiceFirst; se reserva para A3 para comparar pedidos/entrega bajo más Mozo y bebida.
- Cambio experimental: política de contrataciones solamente; sin cambios a los parámetros de juego.
- Estado: decisión registrada antes del inicio; resultado pendiente.

## A2 — resultado observado y decisión A3
- Resultado real: derrota al agotar 270 s, seed 407, estrategia FoodFirst.
- Entregas/objetivos: `147/230, 149/175, 94/110, 83/95, 156/205, 86/90, 111/115`; faltantes `[83,26,16,12,49,4,4]`. Caja final `$1130`; velocidad 9; Parrilleros/Premium/Cocacoleros/Ferneteros/Mozos finales `[4,3,3,2,4]`; 131 clientes atendidos y 125 pedidos completados.
- Compras iniciales priorizaron 3 Parrilleros, 2 Premium y 2 Mozos, más bebidas/especialistas y expansión. Cocinero/a y Parrillero normal acumularon 83.7 s ociosos; Mozo 157.5 s; Coca 164.5 s; Fernetero 277.2 s. Al final había stock cocido de mesa (P0 29, P1 42, P2 15, P3 24, etc.) y pedidos pendientes `[34,30,22,15,32,10,6]`.
- Lectura: FoodFirst no corrigió el faltante de Chori (subió de 66 a 83 unidades faltantes) y la disponibilidad de comida preparada junto con Mozo idle apunta a una limitación de servicio/flujo de pedidos, no solo capacidad de cocina. Es observación de 2 partidas, aún no causa confirmada.
- Decisión siguiente: A3 usará la estrategia ServiceFirst pre-registrada (2 Mozos, 2 Cocacoleros, 2 Ferneteros, 2 Parrilleros, 1 Premium objetivo inicial; luego expansión/velocidad), seed 2026, para contrastar si priorizar la entrega y roles de bebida mejora el throughput.
- Alternativa descartada para A3: repetir FoodFirst, porque ya mostró que más cocina no solucionó el déficit; se reserva SpeedFirst para A4.
- Cambio experimental: prioridad de contrataciones solamente; parámetros del juego intactos. Estado A3: preinscrito; resultado pendiente.

## Decisión A3 — iniciar aprendizaje con ServiceFirst
- Preinscripción antes del inicio: ServiceFirst, baseline intacto, seed 2026.
- Hipótesis: adelantar Mozos y especialistas de bebidas puede reducir acumulación cocida y elevar pedidos completados, aunque la ociosidad vista en A2 podría contradecirla.
- Criterios: registrar producción acumulada frente a entregas, idle Mozo, cola y déficit final; no atribuir causalidad con una sola ronda.

## A3 — resultado observado y decisión A4
- Resultado real: derrota al agotar 270 s, seed 2026, estrategia ServiceFirst.
- Entregas/objetivos: `123/230, 134/175, 88/110, 87/95, 104/205, 80/90, 92/115`; faltantes `[107,41,22,8,101,10,23]`. Caja `$458`; velocidad 9; trabajadores finales `[4,3,3,2,4]`; 116 clientes atendidos, 111 pedidos completados.
- Señales: al final esperaban pedidos `[17,25,6,7,25,0,9]`, con stock cocido en mesa (P0 46, P1 45, P2 8, P3 8, P4 12, P5 10, P6 12) y 3 porciones de P1 más varias porciones ya transportadas. Idle-seconds por rol `[76.3,355.0,0.1,370.2,224.0]` (IDs de rol en el reporte). Al priorizar servicio no mejoró la entrega: 708 unidades totales, menor que A1 (818) y A2 (826). Los datos sugieren capacidad no aprovechada/flujo de asignación, pero no permiten atribuir la causa a un sistema específico.
- Decisión A4: usar SpeedFirst pre-registrada (tres upgrades legales primero, después contrataciones y expansión), seed 7717. A1–A3 fueron derrotas; A4 contrasta si la velocidad inicial compensa, antes de congelar la estrategia de B–E.
- Alternativa descartada para A4: repetir ServiceFirst, ya que obtuvo el menor throughput entre las tres sin cambiar economía.
- Cambio de diseño del experimento: solo política de compra; balance del juego y ritmo 1x inalterados.

## Decisión A4 — iniciar aprendizaje con SpeedFirst
- Preinscripción: baseline vigente, seed 7717, priorizar Speed hasta nivel 3 antes de roles.
- Hipótesis: adelantar velocidad puede elevar movimiento/producción en la fase inicial y mostrar si el límite de throughput es sensible al ritmo.
- Criterios: comparar unidades por producto y los estados de cocina/entrega, no solo resultado ganar/perder. Estado: pendiente.

## A4 — resultado observado y estrategia congelada para B–E
- Resultado real: derrota al agotar 270 s, seed 7717, estrategia SpeedFirst.
- Entregas/objetivos: `[3,7,0,0,0,0,0] / [230,175,110,95,205,90,115]`; faltantes `[227,168,110,95,205,90,115]`. Caja final `$15`, velocidad nivel 3, trabajadores `[2,0,0,0,1]` (Parrillero/Mozo iniciales más un Parrillero pagado); 4 clientes atendidos, 0 pedidos completados. Cocina terminó con 48 Choris y 48 Patys cocidos en mesa; Mozo y Parrilleros pasaron ~253–254 s inactivos. No se contrataron especialistas por falta de caja tras comprar los tres upgrades iniciales y el pedido inicial bloqueó la generación de ventas. Es una falla de esta política con esta semilla, no prueba de que todas las partidas tengan softlock.
- Comparación de aprendizaje: A1 BalancedRoleFirst logró la mayor cobertura del peor producto: mínimo 71.3% (Chori), vs FoodFirst 63.9%, ServiceFirst 50.7%, SpeedFirst 0%. FoodFirst tuvo +8 unidades totales frente a A1, pero dejó un déficit proporcional de Chori mayor. Como se gana solo al completar cada objetivo, para B–E se congela **BalancedRoleFirst**, que minimizó el peor déficit proporcional, sin afirmar que ya sea ganadora.
- Decisión B–E: conservar exactamente la misma estrategia congelada y cuatro semillas `[1337,407,2026,7717]`; cambiar solamente el factor registrado de cada fase. No se optimiza entre las cuatro condiciones.
- Fase A completa: 0/4 victorias. Próximo: B1 baseline seed 1337.

## Fase B — resultados (baseline, BalancedRoleFirst; cuatro semillas fijas)
Las cuatro pruebas PlayMode pasaron; las cuatro partidas terminaron en derrota al segundo 270. A la hora de registrar cada ronda, ambas condiciones del ensayo (no gana mientras falte alguna cuota) se mantuvieron intactas.

| intento / semilla | entregas P0–P6 | faltantes P0–P6 | suma entregada / 1020 | clientes atendidos / pedidos | caja restante | trabajadores finales P/Pr/C/F/M | speed |
|---|---|---|---:|---:|---:|---|---:|
| B1 / 1337 | 169,136,98,82,151,87,96 | 61,39,12,13,54,3,19 | 819 | 138 / 133 | $1085 | 4/3/3/2/4 | 9 |
| B2 / 407 | 128,137,86,84,142,79,106 | 102,38,24,11,63,11,9 | 762 | 121 / 118 | $718 | 4/3/3/2/4 | 9 |
| B3 / 2026 | 153,160,94,94,144,81,101 | 77,15,16,1,61,9,14 | 827 | 140 / 136 | $1157 | 4/3/3/2/4 | 9 |
| B4 / 7717 | 147,126,98,82,143,83,97 | 83,49,12,13,62,7,18 | 776 | 126 / 121 | $844 | 4/3/3/2/4 | 9 |

Media: 796 unidades entregadas; media por producto `[149.3,139.8,94,85.8,145,82.5,100]`. 0/4 victorias. Las cuatro trazas muestran faltantes principalmente de Chori (promedio 80.8; cobertura media 64.9%) y Coca (promedio 60; cobertura 70.7%). Había comida cocida de P0/P1 y solicitudes todavía en cola al final; el promedio de idle-seconds por rol (IDs `[Parrillero,Cocacolero,Premium,Fernetero,Mozo]`) fue `[65.4,240.7,0.1,310.3,234.0]`. Esto respalda un cuello de botella de entrega/flujo de asignación para pedidos de comida, más que falta global de cocción; Fernetero estuvo sobredimensionado frente a su cuota. Las diferencias por semilla también son sustanciales.

- Conclusión: la estrategia congelada no gana con balance baseline y se conserva para respetar la comparación de factores; no seleccionar “la mejor semilla” ni reajustar B luego de ver resultados.
- Próximo: C1–C4; añadir únicamente 1 Parrillero inicial gratuito, mismas cuatro semillas/estrategia y todo lo demás intacto.

## Fase C — resultados (baseline + 1 Parrillero normal gratuito)
Los cuatro tests terminaron y pasaron sus aserciones; 0/4 victorias. El único factor distinto fue el Parrillero extra inicial; cada ronda inició con `[2 Parrilleros,1 Mozo]`, $250, 270 s, y la primera contratación pagada normal siguió en $45 (el Mozo pagado, $55).

| intento / semilla | entregas P0–P6 | faltantes P0–P6 | unidades entregadas | clientes / pedidos | caja restante | P/Pr/C/F/M | speed |
|---|---|---|---:|---:|---:|---|---:|
| C1 / 1337 | 187,146,105,82,163,87,101 | 43,29,5,13,42,3,14 | 871 | 146 / 142 | $1615 | 4/3/3/2/4 | 9 |
| C2 / 407 | 152,144,90,86,156,87,109 | 78,31,20,9,49,3,6 | 824 | 131 / 126 | $1349 | 4/3/3/2/4 | 9 |
| C3 / 2026 | 184,163,96,100,166,90,109 | 46,12,14,0,39,0,6 | 908 | 153 / 148 | $1918 | 4/3/3/2/4 | 9 |
| C4 / 7717 | 163,141,95,83,156,89,109 | 67,34,15,12,49,1,6 | 836 | 132 / 128 | $1427 | 4/3/3/2/4 | 9 |

Media 859.8 unidades, +63.8 (+8.0%) contra la media B de 796; sigue habiendo derrotas. C3 fue el mejor intento, pero faltaron 112 unidades netas (en los objetivos individuales faltaban `[46,12,14,0,39,0,6]`, con Vacío excedido por 5). El Parrillero adicional mejora el throughput de manera preliminar, no elimina colas: al final de las cuatro rondas siguieron pedidos y producto preparado en mesa; los idle-seconds medios por rol quedaron en `[93.0,265.4,0.1,316.2,208.5]`. Causalidad limitada a este fixture/estrategia/semillas.

Próximo paso D: comparar solo $350 iniciales (incremento de $100), sin cambiar equipo, precios, cuotas, duración ni política.

## Fase D — resultados (+$100 de apertura, total $350)
Los cuatro tests PlayMode pasaron; 0/4 victorias. Equipo de apertura original `[1 Parrillero,1 Mozo]`; sin otras modificaciones.

| intento / semilla | entregas P0–P6 | faltantes P0–P6 | suma / 1020 | clientes / pedidos | caja restante | P/Pr/C/F/M | speed |
|---|---|---|---:|---:|---:|---|---:|
| D1 / 1337 | 183,145,102,86,162,88,104 | 47,30,8,9,43,2,11 | 870 | 146 / 142 | $1511 | 4/3/3/2/4 | 9 |
| D2 / 407 | 145,145,87,86,155,86,102 | 85,30,23,9,50,4,13 | 806 | 128 / 121 | $1098 | 4/3/3/2/4 | 9 |
| D3 / 2026 | 181,159,93,98,166,88,110 | 49,16,17,0,39,2,5 | 895 | 151 / 146 | $1687 | 4/3/3/2/4 | 9 |
| D4 / 7717 | 162,140,96,82,160,87,105 | 68,35,14,13,45,3,10 | 832 | 132 / 127 | $1258 | 4/3/3/2/4 | 9 |

Media: 850.8 unidades (+54.8, +6.9% vs B), pero 0/4 victorias. En las mismas semillas C promedió 859.8 (+9 unidades vs D); el aumento de caja no supera el extra Parrillero. Todas las rondas terminaron con $1098–$1687 y el mismo equipo contratado (speed 9), así que caja no parece ser la limitación principal. Stock de P0/P1 cocido en mesa y pedidos de comida pendientes persistieron, mientras se acumularon alrededor de 180–273 Mozo-idle-seconds; las trazas apuntan a capacidad de entrega/flujo de asignación como el cuello más probable, no a cocción global, aunque no aíslan por sí solas el subsistema causal.

Próximo: E, descuento experimental de 25% solo para el primer hire pagado de cada rol (round-up a múltiplos de $5), starters excluidos; sin cambiar roles, precios, targets, duración, speed ni estrategia.

## Fase E — resultados (25% menos en primera contratación pagada por rol)
Los cuatro tests pasaron; 0/4 victorias. Se verificó en las acciones que starters gratis no gastan el descuento y que solo el primer hire pagado de cada rol lo recibe: Parrillero `$45→$35`, Premium `$55→$45`, Coca `$45→$35`, Fernetero `$50→$40`, Mozo `$55→$45`; el valor base se restauró después de cada clic y las curvas de tier siguientes siguieron con costos originales.

| intento / semilla | entregas P0–P6 | faltantes P0–P6 | suma / 1020 | clientes / pedidos | caja restante | P/Pr/C/F/M | speed |
|---|---|---|---:|---:|---:|---|---:|
| E1 / 1337 | 176,137,98,85,155,86,97 | 54,38,12,10,50,4,18 | 834 | 140 / 137 | $1226 | 4/3/3/2/4 | 9 |
| E2 / 407 | 147,146,91,87,159,85,109 | 83,29,19,8,46,5,6 | 824 | 130 / 125 | $1172 | 4/3/3/2/4 | 9 |
| E3 / 2026 | 184,160,99,98,169,90,111 | 46,15,11,0,36,0,4 | 911 | 155 / 149 | $1763 | 4/3/3/2/4 | 9 |
| E4 / 7717 | 155,132,96,84,155,87,96 | 75,43,14,11,50,3,19 | 805 | 129 / 122 | $1069 | 4/3/3/2/4 | 9 |

Media 843.5 unidades, +47.5 vs B (+6.0%), debajo de C en 16.3; 0/4 victorias. E3 fue el mejor total (911) y aun así faltaron Chori 46, Paty 15, Bondiola 11, Coca 36 y cerveza 4. En todas sobraron más de $1000, por lo que el descuento ayudó a comprar antes pero no eliminó la brecha de servicio. Al final continuaron stock cocido P0/P1 y pedidos pendientes; idle-seconds medios `[44.8,242.0,0.1,314.1,206.2]`. La diferencia respecto de B puede reflejar tanto descuentos como semilla/ejecución; misma semilla emparejada sí subió entre +15 y +84 unidades.

## Decisión adaptativa 021 — combinar el mejor factor con el incremento mínimo de tiempo
- Evidencia base: no hubo victoria en las 20; C fue el mejor factor individual (859.8 media vs 796 baseline, +63.8). Su mejor seed (2026) entregó `[184,163,96,100,166,90,109]`: gaps individuales `[46,12,14,0,39,0,6]` y exceso de Vacío 5. En sus últimos 30 s, las entregas crecieron `[50,25,7,11,51,10,13]` mientras se mantuvieron colas y stock preparado en mesas.
- Problema observado: incluso C3 terminó con 117 unidades de metas incumplidas; P0/P1 quedaron en mesa y las colas, con Mozo idle acumulado. +$100 y descuentos dejaron grandes saldos al final, así que más capital no es primera opción. La intervención individual que más ayudó fue el Parrillero adicional.
- Hipótesis: una extensión mínima de 15 s combinada con ese Parrillero podría cerrar una parte significativa de la brecha; aún puede no bastar porque el déficit remanente incluye 46 Choris, 14 Bondiolas y 39 Coca.
- Alternativa: saltar a +30/+45 s o añadir Mozo. Se elige primero +15 s porque es el menor incremento permitido y C fue el mejor factor; el diagnóstico por cliente/slot y propietario de pedido se agregará como telemetría pasiva para evitar atribuir el límite solo a contadores.
- Cambio temporal solo en clon QA: 2 Parrilleros normales gratis + 1 Mozo, $250, mismas cuotas/precios/costos y estrategia BalancedRoleFirst, duración 285 s. Semilla emparejada 2026 para comparar con C3. No cambia el juego definitivo.
- Predicción: no se presupone victoria; registrar si las cuotas faltantes avanzan durante los 15 s extra. Si pierde, usar su telemetría para decidir entre +30 s u otro cuello de botella.

## Adaptativa F1 — resultado y decisión 022
- Resultado real: derrota a los 285 s (semilla emparejada 2026), con 2 Parrilleros normales gratuitos, 1 Mozo gratuito, $250. Entregas `[204,174,112,100,185,90,125]`; faltantes `[26,1,0,0,20,0,0]`; suma 990/1020. 169 clientes atendidos, 161 pedidos completados, saldo `$2440`, speed 9 y equipo final `[4,3,3,2,4]`.
- El tramo 270→285 entregó `[20,11,12,5,17,0,8]`, y la partida ganó 82 unidades frente a C3 (mismo seed/config de plantilla a 270 s). A 285 había solicitudes por producto `[16,11,24,13,19,7,19]`; quedaban P0=39, P1=48, P4=12 cocidos en mesa y P4/P0/P1 en tránsito. Los cuatro Mozos estaban ocupados en rutas/recogida; 2 Cocacoleros estaban en estación/ruta. La caja no fue limitante. Esto hace más probable que la brecha restante sea de capacidad/tiempo de entrega que falta de capital o cocina.
- Hipótesis: 15 s adicionales podrían cubrir el remanente de 47, porque el último intervalo dio 37 unidades combinadas de los tres productos aún incompletos (P0+P1+P4), y el déficit actual es `[26,1,20]`. La tasa no es constante; no se presume victoria.
- Alternativa considerada: agregar otro Mozo gratuito, cambiaría la plantilla y confundiría el efecto del tiempo. Se reserva si una extensión a 300 s no resuelve el remanente.
- Decisión: probar la siguiente extensión discreta, total 300 s (+30 contra original), mantener exactamente la plantilla C (2 Parrilleros + 1 Mozo), $250, estrategia BalancedRoleFirst, costos y cuotas. Seed 2026 para continuación emparejada.
- Predicción/criterio: victoria si se entregan las siete cuotas; si pierde, evaluar si los últimos pedidos de P0/P4 siguen bloqueados y entonces probar el Mozo inicial adicional como alternativa separada.

## Adaptativa G1 — resultado y decisión 023
- Resultado real: derrota a 300 s, seed 2026, mismo experimento C/F: 2 Parrilleros normales gratis + 1 Mozo, $250, estrategia BalancedRoleFirst. Entregas `[215,180,126,114,200,90,134]`; faltantes `[15,0,0,0,5,0,0]`; 1059/1020 unidades en suma, 178 clientes, 166 pedidos, caja `$2971`, velocidad 9 y trabajadores finales `[4,3,3,2,4]`.
- El tramo 285→300 sumó `[11,6,14,14,15,0,9]`; faltaron solo 15 Choris y 5 Coca. En la observación final aún había 19 solicitudes de Chori y 17 de Coca, trabajadores Coca con Pickup/Idle y Mozos en rutas a estación/mostrador. La caja permaneció ampliamente positiva.
- Hipótesis: otros 15 s con la plantilla constante pueden completar esas dos cuotas; no se presupone victoria y la productividad del intervalo puede variar.
- Decisión para intento 23: probar 315 s totales con la misma semilla 2026, 2 Parrilleros + 1 Mozo inicial, $250, metas/precios/costos originales y estrategia congelada. Únicamente se añade tiempo como siguiente extensión; no tocar reglas oficiales. Si pierde, observar productos incompletos y decidir si extender a 330 o variar capacidad de entrega.
- Nota de ejecución: la primera carga de H no inició partido, porque la aserción del arnés QA aún esperaba 270 s. Se corrigió la expectativa del fixture para H=315 s y no se cuenta ese intento fallido de preparación en la matriz de partidas.

## Adaptativa H1 — resultado y decisión 024
- Resultado real: derrota a 315 s, seed 2026, misma plantilla y estrategia que F/G. Entregas `[226,211,127,136,214,90,149]`; faltaron únicamente 4 Choris. Hubo 196 clientes y 181 pedidos completados; saldo `$3630`, speed 9, equipo `[4,3,3,2,4]`.
- El intervalo 300→315 sumó `[11,31,1,22,14,0,15]`: se completaron todas las cuotas salvo Chori; la cola aún tenía 10 solicitudes de Chori, 15 Paty, 12 Bondiola y sobrante general de platos cocidos. Parrilleros/moz@s seguían en trabajo activo; el déficit residual fue pequeño pero no cero. Los especialistas de Fernet estuvieron mayormente ociosos. La caja no limita.
- Decisión para intento 24: probar 330 s con el mismo equipo, semilla 2026, $250, economía oficial y BalancedRoleFirst. La meta de 3 victorias aún no empieza: estas son pruebas de ajuste de configuración; solo cuenta consecutividad entre semillas diferentes una vez que una configuración gane.

## Adaptativa I1 — resultado y comienzo de serie 025
- Resultado real: victoria en 329.172 s (0.828 s antes del límite de 330), seed 2026, $250 iniciales, 2 Parrilleros normales + 1 Mozo gratis, nivel con duración de QA 330 s, cuotas/costos/precios intactos, estrategia BalancedRoleFirst. Entregas `[230,222,137,134,216,90,147]`; todas las metas se cumplieron. 204 clientes y 187 pedidos; saldo `$3777`, equipo final `[4,3,3,2,4]`, speed 9.
- La victoria es auténtica bajo el fixture/estrategia del laboratorio, pero el margen fue menor a 1 s y por eso no demuestra una experiencia holgada. La configuración es la más pequeña probada hasta ahora que gana; +15 s más es alternativa para dar margen, pero cambiarla ahora reiniciaría la serie.
- Decisión antes de iniciar serie: congelar exactamente la configuración I y BalancedRoleFirst para probar transferibilidad, sin ayudas adicionales; primera victoria es el partido 2026, próximo seed distinto 1337. Predicción de utilidad: la condición solo cuenta si completa todas las cuotas; si 1337 pierde, la racha vuelve a cero y se evaluará un margen temporal superior antes de repetir una serie. No descartar derrotas.

## Adaptativa I2 — resultado y decisión 026
- Resultado real: segunda victoria consecutiva con el mismo balance QA y BalancedRoleFirst, seed 1337; tiempo 317.352 s, margen 12.648 s de 330. Entregas `[230,181,137,121,209,90,143]`, todos los objetivos cumplidos; 186 clientes, 174 pedidos, saldo `$3353`, equipo final `[4,3,3,2,4]`, speed 9.
- Observación: la misma política completa en un seed distinto con más margen que I1; todavía hubo pedidos en espera al terminar porque el cierre de partida ocurre al completar metas, lo que es normal y no cambia la victoria. No es evidencia estadística suficiente de facilidad universal.
- Decisión antes del siguiente: mantener I sin ningún cambio, probar tercer seed distinto 407 y terminar la serie solo si gana. Alternativas consideradas: sumar tiempo ahora (invalidaría la racha y obligaría a reiniciar); no hacerlo, porque ya se observó una victoria con margen de 12.65 s y el criterio es tres victorias consecutivas, manteniendo esta configuración frozen.

## Serie I — derrota en intento 026; decisión adaptativa 027
- Resultado: con la configuración I congelada, seed 407 terminó en derrota a 330 s: entregas `[219,194,138,120,203,90,136]`, déficits `[11,0,0,0,2,0,0]`; 170 clientes/153 pedidos, `$3282` restantes, equipo `[4,3,3,2,4]`, speed 9. La racha de I se reinicia a 0 pese a las victorias anteriores de seeds 2026 y 1337; no se borran ni se presentan como consecutivas.
- Diagnóstico observado: a los 300 s se llevaban `[179,175,114,105,182,90,122]`; de 300→330 se entregó `[40,19,24,15,21,0,14]`. La cola de pedidos siguió activa y Chori/Coca fueron los únicos faltantes; saldo final alto descarta falta de caja. Reforzar dinero no corresponde; el tiempo/throughput sigue siendo la brecha pequeña.
- Alternativas consideradas: otro trabajador (cambiaría plantilla y reiniciaría otra vez la configuración), más caja (sin evidencia de necesidad) o +15 s. Se elige +15 s como cambio único y mínimo que permitiría probar cobertura de las 13 Choris y 2 Cocas restantes; la tasa del último tramo no es garantía.
- Decisión: abrir variante J aislada con 2 Parrilleros normales + 1 Mozo gratis, $250, 345 s, mismas metas/costos/precios y BalancedRoleFirst; comprobar primero seed 407 emparejado. Resultado esperado: completar Chori/Coca; útil si el partido gana y luego una serie nueva gana en tres seeds diferentes. Si gana, la serie J empieza desde ese primer win; si no, se revisará asignación/capacidad y se decidirá antes de una nueva prueba.

## Adaptativa J1 — resultado e inicio de serie J, decisión 028
- Resultado real: victoria a 336.720 s (8.280 s antes de agotarse 345), seed emparejada 407. Configuración: 2 Parrilleros normales + 1 Mozo gratis, $250, duración QA 345 s, las siete cuotas, precios/costos intactos, BalancedRoleFirst. Entregas `[230,199,143,126,210,90,140]`; 176 clientes/156 pedidos, saldo `$3547`, equipo final `[4,3,3,2,4]`, velocidad 9.
- Frente a I con seed 407 a 330 s, la variante J añadió 17 s de juego real y permitió entregar 11 Choris + 7 Cocas adicionales; el último plato objetivo se completó en 336.72 s. El margen sigue por debajo de 15 s, por lo que el robustez objetivo aún no está demostrado.
- Decisión: congelar J (345 s QA + 1 Parrillero gratuito + estrategia BalancedRoleFirst) para la serie nueva; contar esta victoria como primera de la serie, luego usar seeds diferentes 1337 y 2026. Predicción: ambos fueron wins con 330 en sus pruebas emparejadas I, de modo que +15 s debe mantenerlas; no se garantiza ni se cambiará la configuración durante la serie. Si falla cualquiera, racha vuelve a cero.

## Serie J — victoria 2/3, decisión 029
- Resultado real: seed 1337 gana con la configuración J, en 318.984 s; margen 26.016 s de 345. Entregas `[230,182,140,126,206,90,150]`, no faltantes; 188 clientes/175 pedidos; `$3482` restantes; equipo `[4,3,3,2,4]`, velocidad 9.
- La serie J lleva 2 victorias de 2 seeds (407, 1337), y ambas son partidas reales con nivel activo, tiempo normal, cuota exacta y compras por UI. El resultado emparejado I para 1337 fue también victoria, coherente con la predicción. No cambiar nada.
- Decisión: ejecutar seed 2026 como tercer partido; misma configuración exacta y BalancedRoleFirst. Resultado útil si completa todos los objetivos; una derrota anula la racha y exige decidir otra vez.

## Serie J — resultado 3/3 y cierre 030
- Resultado final: seed 2026 gana con la variante J en 331.015 s (margen 13.985 s); entregas `[230,226,151,147,230,90,164]`, faltantes `[0,0,0,0,0,0,0]`, 216 clientes/198 pedidos, saldo `$4282`, equipo final `[4,3,3,2,4]`, speed 9.
- La serie consecutiva queda completa con J-27/407 en 336.720 s, J-28/1337 en 318.984 s, J-29/2026 en 331.015 s; márgenes 8.280/26.016/13.985 s. Todos los partidos usaron exactamente 2 Parrilleros normales + 1 Mozo gratis al inicio, $250, 345 s de QA, metas/costos/precios originales, BalancedRoleFirst y Time.timeScale=1. Ninguna derrota ocurrió dentro de esta serie.
- Decisión final: cerrar por condición de éxito (3 victorias consecutivas) tras 29 partidos completos, por debajo del máximo 200. No hacer más ajustes a J ni tocar oficialmente el balance. Restauración de arnés/documentación obligatoria; recomendar la variante solo como candidata a playtest humano, no como implementación automática. La causalidad entre Parrillero adicional y tiempo no se ha aislado.
