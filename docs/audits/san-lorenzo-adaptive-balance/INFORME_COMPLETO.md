# San Lorenzo — 20 partidas y recomendación de balance

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


**Fecha:** 2026-10-28  
**Repo/rama:** `Cuervation/haychoriypaty`, checkout activo `/Users/celestino/HayChoriYPaty`, `codex/street-automation`  
**Unity:** 6000.6.3f1  
**Estado:** 20/20 rondas originales completas; etapa adaptativa completada en 9 partidas adicionales; objetivo logrado con una serie de 3 victorias consecutivas. **No se aplicó ningún cambio al balance oficial.**

## Resumen ejecutivo

- Se verificó el balance efectivo original: metas `[230,175,110,95,205,90,115]` (suma informativa 1020), 270 s, $250, 1 Parrillero + 1 Mozo gratuitos, velocidad ×1.00, primer Mozo pagado $55.
- La matriz predefinida A–E completó **20 partidos auténticos de PlayMode**, todos a `Time.timeScale=1`, con compras por controles de UI y semilla fija en las fases B–E. Hubo **0/20 victorias**. B–E finalizaron con grandes saldos; la falta de capital no explica el déficit.
- C (+1 Parrillero inicial) fue el mejor cambio individual de la matriz: promedio 859.8 entregas, +63.8 (+8.0%) vs referencia B; todavía 0/4 victorias. $100 extra y descuento inicial tuvieron promedios menores (D 850.8; E 843.5).
- Los faltantes recurrentes fueron **Chori y Coca**; quedaron solicitudes y comida preparada en mesa/traslado. Las trazas apuntan a throughput/tiempo de servicio como cuello de botella probable. No demuestran por sí solas que sea un bug específico de cocina o de ruta.
- Adaptativamente, la primera configuración ganadora (I: 2 Parrilleros iniciales, +60 s) ganó dos seeds y perdió el tercero a 330 s por 11 Choris y 2 Cocas. Se reinició la racha. Con J (+75 s, misma plantilla) se consiguió **3/3** en tres semillas distintas: 407, 1337, 2026. Tiempos 336.720, 318.984 y 331.015 s en un límite QA de 345 s; márgenes 8.280, 26.016 y 13.985 s.
- **Recomendación experimental, no cambio permanente:** si se decide probar una única variante real, el paquete mínimo demostrado ganador de forma repetida en esta búsqueda fue **1 Parrillero normal gratuito adicional + 75 segundos** (345 s total), dejando todos los demás parámetros intactos. La intervención no fue descompuesta en un ensayo de 345 s sin Parrillero extra, así que no se puede afirmar que ambos componentes sean necesarios ni atribuir causalidad a uno. Primero conviene probar con jugadores humanos; el automatismo no demuestra diversión ni facilidad humana.

## Configuración original verificada

| Parámetro | Valor al inicio |
|---|---:|
| Nivel | 7 visible / LevelIndex 6 (San Lorenzo / Boedo) |
| Cuotas ID 0–6 | `[230,175,110,95,205,90,115]` |
| Duración | 270 s |
| Caja inicial | $250 |
| Starter | 1 Parrillero normal + 1 Mozo; sin Premium, Cocacolero ni Fernetero |
| Velocidad | ×1.00 |
| Primer costo pagado Mozo | $55 |
| Precios de venta ID0–6 | `[5,5,10,12,5,12,7]` |
| Primera tarifa Parrillero | $45; curvas y upgrades restantes según runtime original |

La escena `Assets/Scenes/Main.unity` tiene el tiempo por nivel `[120,150,180,210,240,260,270,295,300,300,315]`; no serializa la matriz de balance por nivel. Las cuotas por producto y caja provienen de `StreetBalance.CreateOfficialLevelBalances()`. `ESTADO_ORIGINAL.json` conserva valores y hashes SHA-256 completos. La configuración para B–E fue confirmada antes de cada ronda.

## Método y límites

1. El acceso directo a San Lorenzo se habilitó solo en un clon temporal y con un `SaveData` en memoria, desbloqueo de LevelIndex6 para el selector y Firebase desligado. No se fabricó progreso/ventas ni se escribió PlayerPrefs/Firebase/guardado del usuario.
2. Se preparó el stock de ingredientes una única vez por fixture usando `StreetMarket.RequiredUnits()` y saldo Mercado $0, idéntico por ronda. No se dio dinero ni recursos en juego durante el partido. La entrada QA y stock fijado hacen que esto no sea una campaña nueva desde Nivel 1.
3. El reloj corrió a `Time.timeScale=1`. Se inició por el flujo visible Hub → selector → Mercado → Jugar. Contratos y mejoras se accionaron desde el control real de UI, con gate de fondos y cadencia de cinco segundos. No se invocaron APIs internas para ventas, servicio automático, dinero ni reloj.
4. Cada partida registró decisiones económicas, efectivo ganado/gastado, productos por ID, cola, cocina por estado/ubicación, trabajadores/estados, actividad ociosa, entregas a intervalos de 30 s. Ver JSON crudos y XML NUnit en `runs/`.
5. Una ronda parcial de preparación A1 (`A-01-seed1337-20261028T040644583Z.partial`) se interrumpió a 21 s y no fue contada; el A1 completo se repitió luego. Una primera invocación H falló una aserción del arnés (esperaba 270 s) antes de iniciar ronda; se corrigió en el clon y no se contó. Todas las 29 rondas completas terminaron con XML PlayMode `Passed`; `result=Lost` es el resultado de la partida, no un fallo de test.
6. Esta evidencia mide ejecución automatizada con control de UI, no una prueba con personas. El clic cada 5 s es una regla operativa del laboratorio; no se ha medido si un jugador humano sostendría esa política.

La auditoría previa [`2026-10-27-san-lorenzo-20-partidas`](../2026-10-27-san-lorenzo-20-partidas/README.md) quedó **bloqueada antes de jugar** por falta de acceso a la progresión de Racing. Eso no era 0/20 ni 0/25 derrotas. Este trabajo resolvió el acceso únicamente dentro del clon aislado, sin simular una campaña real.

## Fases originales A–E

**Semillas comunes B–E:** 1337, 407, 2026, 7717. B–E usaron la misma BalancedRoleFirst, sin reajustarla tras ver resultados.

| Fase | Modificación | W/partidas | Entregas promedio | Cumplimiento agregado | Faltante medio Chori | Faltante medio Coca | Dinero final promedio | Barras, entregas/1020 |
|---|---|---:|---:|---:|---:|---:|---:|---|
| A | 0/4 | 590.5/1020 (57.9%) | 120.8 | 102.8 | 676 | `████████████░░░░░░░░` |
| B | 0/4 | 796.0/1020 (78.0%) | 80.8 | 60.0 | 951 | `████████████████░░░░` |
| C | 0/4 | 859.8/1020 (84.3%) | 58.5 | 44.8 | 1577 | `█████████████████░░░` |
| D | 0/4 | 850.8/1020 (83.4%) | 62.2 | 44.2 | 1388 | `█████████████████░░░` |
| E | 0/4 | 843.5/1020 (82.7%) | 64.5 | 45.5 | 1308 | `█████████████████░░░` |

A corresponde a cuatro estrategias diferentes, no una condición única; B–E son la comparación fija. El cumplimiento agregado puede superar cuotas por sobreentrega de algunas variedades; ganar exige cada cuota por separado.

### Resultado por cada una de las 29 rondas completas

Vectores en orden Chori, Paty, Bondiola, Vacío, Coca, Fernet, Cerveza. `faltantes` = `max(meta − entrega,0)`; caja final en dólares. Tiempo es momento de victoria o tiempo agotado; margen solo para victorias.

| # | Fase | Seed | Resultado | Tiempo s | Margen s | Entregas | Faltantes | Caja final |
|---:|:---:|---:|:---:|---:|---:|---|---|---:|
| 01 | A | 1337 | Lost | 270.00 | — | [164,135,100,83,149,86,101] | [66,40,10,12,56,4,14] | $1.100 |
| 02 | A | 407 | Lost | 270.00 | — | [147,149,94,83,156,86,111] | [83,26,16,12,49,4,4] | $1.130 |
| 03 | A | 2026 | Lost | 270.00 | — | [123,134,88,87,104,80,92] | [107,41,22,8,101,10,23] | $458 |
| 04 | A | 7717 | Lost | 270.00 | — | [3,7,0,0,0,0,0] | [227,168,110,95,205,90,115] | $15 |
| 05 | B | 1337 | Lost | 270.00 | — | [169,136,98,82,151,87,96] | [61,39,12,13,54,3,19] | $1.085 |
| 06 | B | 407 | Lost | 270.00 | — | [128,137,86,84,142,79,106] | [102,38,24,11,63,11,9] | $718 |
| 07 | B | 2026 | Lost | 270.00 | — | [153,160,94,94,144,81,101] | [77,15,16,1,61,9,14] | $1.157 |
| 08 | B | 7717 | Lost | 270.00 | — | [147,126,98,82,143,83,97] | [83,49,12,13,62,7,18] | $844 |
| 09 | C | 1337 | Lost | 270.00 | — | [187,146,105,82,163,87,101] | [43,29,5,13,42,3,14] | $1.615 |
| 10 | C | 407 | Lost | 270.00 | — | [152,144,90,86,156,87,109] | [78,31,20,9,49,3,6] | $1.349 |
| 11 | C | 2026 | Lost | 270.00 | — | [184,163,96,100,166,90,109] | [46,12,14,0,39,0,6] | $1.918 |
| 12 | C | 7717 | Lost | 270.00 | — | [163,141,95,83,156,89,109] | [67,34,15,12,49,1,6] | $1.427 |
| 13 | D | 1337 | Lost | 270.00 | — | [183,145,102,86,162,88,104] | [47,30,8,9,43,2,11] | $1.511 |
| 14 | D | 407 | Lost | 270.00 | — | [145,145,87,86,155,86,102] | [85,30,23,9,50,4,13] | $1.098 |
| 15 | D | 2026 | Lost | 270.00 | — | [181,159,93,98,166,88,110] | [49,16,17,0,39,2,5] | $1.687 |
| 16 | D | 7717 | Lost | 270.00 | — | [162,140,96,82,160,87,105] | [68,35,14,13,45,3,10] | $1.258 |
| 17 | E | 1337 | Lost | 270.00 | — | [176,137,98,85,155,86,97] | [54,38,12,10,50,4,18] | $1.226 |
| 18 | E | 407 | Lost | 270.00 | — | [147,146,91,87,159,85,109] | [83,29,19,8,46,5,6] | $1.172 |
| 19 | E | 2026 | Lost | 270.00 | — | [184,160,99,98,169,90,111] | [46,15,11,0,36,0,4] | $1.763 |
| 20 | E | 7717 | Lost | 270.00 | — | [155,132,96,84,155,87,96] | [75,43,14,11,50,3,19] | $1.069 |
| 21 | F | 2026 | Lost | 285.00 | — | [204,174,112,100,185,90,125] | [26,1,0,0,20,0,0] | $2.440 |
| 22 | G | 2026 | Lost | 300.00 | — | [215,180,126,114,200,90,134] | [15,0,0,0,5,0,0] | $2.971 |
| 23 | H | 2026 | Lost | 315.00 | — | [226,211,127,136,214,90,149] | [4,0,0,0,0,0,0] | $3.630 |
| 24 | I | 2026 | Won | 329.17 | 0.83 | [230,222,137,134,216,90,147] | [0,0,0,0,0,0,0] | $3.777 |
| 25 | I | 1337 | Won | 317.35 | 12.65 | [230,181,137,121,209,90,143] | [0,0,0,0,0,0,0] | $3.353 |
| 26 | I | 407 | Lost | 330.00 | — | [219,194,138,120,203,90,136] | [11,0,0,0,2,0,0] | $3.282 |
| 27 | J | 407 | Won | 336.72 | 8.28 | [230,199,143,126,210,90,140] | [0,0,0,0,0,0,0] | $3.547 |
| 28 | J | 1337 | Won | 318.98 | 26.02 | [230,182,140,126,206,90,150] | [0,0,0,0,0,0,0] | $3.482 |
| 29 | J | 2026 | Won | 331.02 | 13.98 | [230,226,151,147,230,90,164] | [0,0,0,0,0,0,0] | $4.282 |

### Evolución adaptativa

| intento | variante | duración | seed | resultado | tiempo s | margen s | entregas | faltantes | caja final |
|---:|---|---:|---:|:---:|---:|---:|---|---|---:|
| 21 | F | 285 | 2026 | Lost | 285.00 | — | [204,174,112,100,185,90,125] | [26,1,0,0,20,0,0] | $2.440 |
| 22 | G | 300 | 2026 | Lost | 300.00 | — | [215,180,126,114,200,90,134] | [15,0,0,0,5,0,0] | $2.971 |
| 23 | H | 315 | 2026 | Lost | 315.00 | — | [226,211,127,136,214,90,149] | [4,0,0,0,0,0,0] | $3.630 |
| 24 | I | 330 | 2026 | Won | 329.17 | 0.83 | [230,222,137,134,216,90,147] | [0,0,0,0,0,0,0] | $3.777 |
| 25 | I | 330 | 1337 | Won | 317.35 | 12.65 | [230,181,137,121,209,90,143] | [0,0,0,0,0,0,0] | $3.353 |
| 26 | I | 330 | 407 | Lost | 330.00 | — | [219,194,138,120,203,90,136] | [11,0,0,0,2,0,0] | $3.282 |
| 27 | J | 345 | 407 | Won | 336.72 | 8.28 | [230,199,143,126,210,90,140] | [0,0,0,0,0,0,0] | $3.547 |
| 28 | J | 345 | 1337 | Won | 318.98 | 26.02 | [230,182,140,126,206,90,150] | [0,0,0,0,0,0,0] | $3.482 |
| 29 | J | 345 | 2026 | Won | 331.02 | 13.98 | [230,226,151,147,230,90,164] | [0,0,0,0,0,0,0] | $4.282 |

En F–J las metas, venta, costos de contratación, precios de ingredientes y reglas de juego permanecieron intactas. El starter Parrillero adicional se mantuvo para aislar la extensión progresiva de tiempo desde el mejor cambio individual de C. En I y J se mantuvieron caja $250 y estrategia, variando solo el límite temporal respecto de la configuración con starter extra. I y J son combinaciones comparativas, no ensayos factoriales de cada componente.

## Aprendizaje A y estrategia congelada

- A1 BalancedRoleFirst: faltó cobertura mínima 71.3% (Chori). Fue la mayor cobertura del producto peor abastecido entre las cuatro políticas.
- A2 FoodFirst: 826 unidades totales (+8 vs A1), pero cobertura mínima inferior (Chori 63.9%).
- A3 ServiceFirst: 708 unidades; Coca fue 50.7% y el peor producto.
- A4 SpeedFirst: al comprar primero tres upgrades consumió capital antes de contratar líneas de bebidas/alimentos; seed 7717 terminó con solo 4 clientes atendidos, 0 pedidos completos y productos cocidos en mesa. Es una falla de esa política/semilla, no evidencia de softlock general.
- Se congeló BalancedRoleFirst para B–E porque maximiza el peor porcentaje de cuota cubierto, no porque ya ganara.

Las reglas detalladas, orden de contratación, compras cada 5 s, estado y alternativas se encuentran en [`ESTRATEGIAS.md`](ESTRATEGIAS.md); decisiones fechadas y pre/post hipótesis en [`DECISIONES.md`](DECISIONES.md).

## Cuellos de botella observados

1. **Dinero no parece límite.** En B el saldo final medio fue $951; C–E promediaron $1.308–$1.577. Las seis rondas C–J perdidas terminaron con $2.440–$3.630 en la configuración adicional de Parrillero y tiempo ampliado. No demuestra que el capital inicial nunca importe, pero añadir efectivo no arregla el cuello dominante observado.
2. **Chori lidera faltantes y Coca aparece segunda.** En B el faltante medio fue 80.8 Choris y 60 Cocas; en C bajó a 58.5 y 44.8. D/E quedaron similares. En las derrotas G/H/I con seed 2026, las brechas se redujeron de `[15,5]` a `[4,0]` y luego se cerraron al extender tiempo.
3. **Producción/entrega en flujo, no una sola causa demostrada.** B–E muestran pedidos pendientes y alimentos cocidos P0/P1 sobre mesas; los registros también muestran trabajo de Mozos y rutas. En F1 a 285 s todos los Mozos estaban en estados de ruta/recogida y Coca seguía en tránsito. En I-26 a 330 s quedaban 11 Choris y 2 Cocas, con pedidos pendientes y `P0` cocido en mesa; cuatro Mozos finales ocupaban rutas/entrega. Señala saturación de servicio en el cierre y/o asignación/throughput. Es inferencia con confianza media-baja; no se aisló mediante animaciones/capturas o instrumentación causal del scheduler.
4. **Fernetero y cocina no parecen la única limitación.** Ferneteros acumulan mucho tiempo ocioso relativo y las metas de bebidas específicas ya se completan antes que Chori en algunas rondas. Cocción paralela adicional ayudó, pero no bastó por sí sola para llegar a las cuotas en 270 s.
5. No se cambiaron mecánicas, recetas, metas, trabajadores pagados dentro de un partido, velocidad, pedidos, entrega, ni tiempos oficiales. Para encontrar causalidad exacta de cuello técnico haría falta instrumentar o revisar scheduler de asignación por separado, fuera de este experimento de balance.

## Comparación con la auditoría previa y alcance

- El reporte del 27-octubre no contenía partidos terminados; documentó una barrera de desbloqueo/Unity y pidió un fixture aislado.
- Este laboratorio registra 20 rondas completas en A–E (4 A + 16 B–E) y 9 adaptativas; no valida una campaña real desde cero, acceso real al nivel, guardado, Firebase ni conducta de jugadores humanos.
- Las 29 pruebas fueron PlayMode reales en el clon QA y usaron las reglas de producción, movimiento, pedidos, cobro y entrega. NUnit reportó Passed para las 29 rondas. No se ejecutó una suite global del proyecto ni se probaron niveles 0–5 y 7–10 porque no se alteró su código/balance; su preservación se verifica por hashes del código/escena y configuración fuente exacta.

## Restauración y decisión

El checkout activo conservó sus cambios locales ajenos. Los hashes al finalizar coinciden byte por byte con los capturados antes del laboratorio para `StreetSimulation.cs`, `StreetGame.cs`, `Main.unity`, pruebas PlayMode base y el contrato de balance. El archivo `Main.unity` no fue escrito; la duración oficial permanece en 270 s. Las variantes del arnés se restauraron en el clon a los dos archivos vigentes del checkout y la telemetría se conserva por separado.

**No hay ajuste oficial aplicado.** Si el usuario aprueba experimentar en una versión del juego, la alternativa con más evidencia repetida es el paquete de J (un Parrillero normal gratis adicional + 75 s, metas intactas). No es una afirmación de mínimo causal: falta comparar tiempo extra sin ese starter. El resultado tampoco demuestra que jugadores humanos lo encuentren divertido/razonable. Las recomendaciones completas están en [`RECOMENDACION_FINAL.md`](RECOMENDACION_FINAL.md) y el cierre hash por hash en [`RESTAURACION.md`](RESTAURACION.md).
