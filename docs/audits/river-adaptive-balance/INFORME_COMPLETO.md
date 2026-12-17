# Laboratorio adaptativo de balance — River

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de River son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


**Estado al 29/10/2026 (Unity UTC 29/10):** 85 partidas reales completas, 6 victorias acumuladas (T08,U07,U09,V02,V03,V04); U=2/12 y V=3/4 con tres victorias V consecutivas (V02–V04). D90/V02 parcial permanece excluido; V02 completo se reinició desde cero. Unity `6000.6.3f1`, `Time.timeScale=1`. Sin cambios en parámetros oficiales, guardados/Firebase ni Unity Editor principal. El primer filtro técnico de V03 ejecutó0 tests y no inició partida; el reintento PlayMode completó1/1.

## Estado original verificado
River (LevelIndex 7): objetivos por ID `[250,180,110,95,210,90,115]`, total 1050, 295s, $250, 1 Parrillero, sin otros roles, velocidad ×1.00, primer coste pagado P/C/Premium/Fernet/Mozo = `$50/$50/$65/$55/$60`, multiplicador de mejoras 10.50. `Main.unity` serializa duraciones pero no sobreescribe `levelBalances`; los valores por defecto de `StreetBalance` son efectivos. Evidencia y SHA-256 en `ESTADO_ORIGINAL.json`.

## Entorno experimental
Clone aislado del working tree actual en `/private/tmp/hcyp-river-adaptive-20261028/project`; acceso QA a River solo en memoria. Unity PlayMode por interfaz real de Level Select/Mercado y `StreetView` para contrataciones; cada juego terminó por reglas normales; la duración fue295s salvo L/R a310s y T a325s. Firebase y PlayerPrefs deshabilitados. Mercado con saldo $0 e inventario exactamente `RequiredUnits(River)` por intento, igual en cada partida; el stock del round sí se consume por los sistemas normales. El clon contiene banderas temporales para probar variantes C/E, no presentes en el checkout oficial.

## Las 20 partidas iniciales
| ID | Fase | Semilla | Resultado | Entregas Chori/Paty/Bondiola/Vacío/Coca/Fernet/Cerveza | Faltantes en el mismo orden | Caja final | Órdenes completas |
|---|---|---:|---|---|---|---:|---:|
| A01-seed1337 | Aprendizaje progresivo | 1337 | Lost / 295s | 68;47;45;23;58;34;57 | 182;133;65;72;152;56;58 | $363 | 50 |
| A02-seed407 | Aprendizaje progresivo | 407 | Lost / 295s | 0;0;0;0;0;0;0 | 250;180;110;95;210;90;115 | $10 | 0 |
| A03-seed2026 | Aprendizaje progresivo | 2026 | Lost / 295s | 50;54;41;40;53;44;40 | 200;126;69;55;157;46;75 | $683 | 42 |
| A04-seed7717 | Aprendizaje progresivo | 7717 | Lost / 295s | 3;4;0;0;0;0;0 | 247;176;110;95;210;90;115 | $25 | 1 |
| B01-seed1337 | Referencia | 1337 | Lost / 295s | 68;47;45;23;58;34;57 | 182;133;65;72;152;56;58 | $363 | 50 |
| B02-seed407 | Referencia | 407 | Lost / 295s | 47;36;34;39;44;49;46 | 203;144;76;56;166;41;69 | $318 | 47 |
| B03-seed2026 | Referencia | 2026 | Lost / 295s | 49;51;41;46;59;56;51 | 201;129;69;49;151;34;64 | $751 | 45 |
| B04-seed7717 | Referencia | 7717 | Lost / 295s | 48;37;46;44;40;32;48 | 202;143;64;51;170;58;67 | $298 | 41 |
| C01-seed1337 | Mozo gratis | 1337 | Lost / 295s | 68;49;48;24;58;42;57 | 182;131;62;71;152;48;58 | $571 | 53 |
| C02-seed407 | Mozo gratis | 407 | Lost / 295s | 47;41;36;40;47;49;55 | 203;139;74;55;163;41;60 | $513 | 51 |
| C03-seed2026 | Mozo gratis | 2026 | Lost / 295s | 49;51;41;47;59;56;52 | 201;129;69;48;151;34;63 | $830 | 46 |
| C04-seed7717 | Mozo gratis | 7717 | Lost / 295s | 52;39;49;48;43;34;50 | 198;141;61;47;167;56;65 | $519 | 43 |
| D01-seed1337 | $400 iniciales | 1337 | Lost / 295s | 66;56;48;22;61;39;56 | 184;124;62;73;149;51;59 | $634 | 54 |
| D02-seed407 | $400 iniciales | 407 | Lost / 295s | 48;38;34;40;47;49;47 | 202;142;76;55;163;41;68 | $517 | 49 |
| D03-seed2026 | $400 iniciales | 2026 | Lost / 295s | 49;52;41;47;58;52;53 | 201;128;69;48;152;38;62 | $879 | 46 |
| D04-seed7717 | $400 iniciales | 7717 | Lost / 295s | 52;39;48;47;41;34;50 | 198;141;62;48;169;56;65 | $577 | 43 |
| E01-seed1337 | Parrillero extra gratis | 1337 | Lost / 295s | 64;50;48;25;57;35;54 | 186;130;62;70;153;55;61 | $448 | 53 |
| E02-seed407 | Parrillero extra gratis | 407 | Lost / 295s | 47;41;36;40;47;49;54 | 203;139;74;55;163;41;61 | $496 | 51 |
| E03-seed2026 | Parrillero extra gratis | 2026 | Lost / 295s | 49;53;41;47;60;54;49 | 201;127;69;48;150;36;66 | $790 | 46 |
| E04-seed7717 | Parrillero extra gratis | 7717 | Lost / 295s | 52;39;49;48;43;34;50 | 198;141;61;47;167;56;65 | $509 | 43 |

### Resumen por condición
| Fase | Configuración | Victorias | Entregas promedio | Órdenes totales | Caja final promedio | Diferencia pareada vs B |
|---|---|---:|---:|---:|---:|---:|
| A | $250, equipo oficial; cuatro estrategias distintas | 0/4 | 165.25 | 93 | $270.25 | — |
| B | $250 y equipo oficial; MozoFirst_v0 | 0/4 | 318.75 | 183 | $432.50 | — |
| C | 1 Mozo gratis; lo demás igual | 0/4 | 332.75 | 193 | $608.25 | +14.00 / partida |
| D | $400 iniciales; lo demás igual | 0/4 | 328.50 | 192 | $651.75 | +9.75 / partida |
| E | 1 Parrillero normal gratis extra; lo demás igual | 0/4 | 328.75 | 193 | $560.75 | +10.00 / partida |

B, referencia: 0/4 victorias, 318.75 unidades de promedio. C: 0/4, 332.75 (+14/partida; +56 agregadas, +4.4%), los cuatro seeds mejoraron (+14,+20,+2,+20). D: 0/4, 328.50 (+9.75 promedio; +39 agregadas), diferencias pareadas (+16,+8,−1,+16). E: 0/4, 328.75 (+10 promedio; +40 agregadas), diferencias (+1,+19,0,+20). Todas las variantes conservaron faltantes grandes en los siete productos y final similar de speed7 y equipo, sin victorias. Los resultados se comparan pareadamente por semilla; no atribuir por separado el efecto al worker/caja sin más evidencia.

### Diagnóstico provisional del cuello de botella
En el grupo B, la media de inactividad acumulada fue aprox. normal 134s, Coca 121s, Premium 0.1s, Fernetero 212s y Mozo 20s (por run; la métrica suma trabajadores del rol). Al final, en las cuatro referencias se acumularon alrededor de 47–48 Chori y Paty cocidos en mesas, Fernet 34–45, mientras las órdenes pendientes fueron 40–44. Premium prácticamente no estuvo ocioso y Bondiola/Vacío en mesa fueron bajos (0–13/0–7 en B). Esto apunta a **dos límites simultáneos**: servicio (Mozo ocupado y órdenes sin cerrar con comida apilada) y cocción Premium (ocupación plena y poca reserva). Los trabajadores normal/Coca/Fernetero tuvieron mucha inactividad; no se justifica regalar otro normal/Cocacolero/Fernetero antes de probar la hipótesis Premium. No es prueba causal ni descarta limitaciones de cola/demanda.

### Decisiones e interpretación
El registro cronológico completo está en `DECISIONES.md`; `ESTRATEGIAS.md` documenta políticas. A02 y A04 fueron bloqueos legales por cobertura/economía, no resultados falsificados. A01/B01 seed1337 fueron idénticos, verificando repetibilidad. El matched comparison B03/A03 seed2026 favoreció MozoFirst (353/45 órdenes vs 322/42 con tres Mozos) pero también cambió velocidad y secuencia, por lo que no aisla la causalidad.

## Próxima etapa progresiva (decisión D22)
Probar un Premium inicial gratuito como único cambio respecto de la referencia B, usando la misma política `MozoFirst_v0`, $250 y 295s; primero una partida piloto, después replicar con seeds pareadas si el piloto no cae en bloqueo. Hipótesis previa: Premium tuvo inactividad media ~0.1s y stocks de Bondiola/Vacío bajos, por lo que aumentar capacidad de esos productos podría subir entregas; alternativa de más Mozo se deja para después porque el Mozo ya estuvo ocupado en la mayor parte del round y la variante C solo dio +4.4%. El free Premium no debe consumir el primer escalón pagado de $65. No cambiar dinero/tiempo simultáneamente.

## Racha y estado
Racha actual: cero. Ninguna de las veinte iniciales venció. B–E terminaron todos en derrota. El experimento prosigue bajo el máximo total de 200; todavía no hay recomendación oficial ni restauración final que declarar.

## Artefactos
`DECISIONES.md`, `PARTIDAS.csv`, `VARIANTES.csv`, `ESTRATEGIAS.md`, `RACHAS.md`, `ESTADO_ORIGINAL.json`, `RESTAURACION.md` y `runs/` (JSON completo, CSV de observaciones/compras, logs Unity y XML de resultados).


## Avance provisional al cierre de P04 — 28/10/2026
- 52 partidas reales completas, 0 victorias; P01–P04 ($600, 295 s, política N) entregaron 931, 746, 978 y 839; media 873,5.
- La comparación de las cuatro semillas con O ($450) dio +119, +77, +109 y +153 entregas; son mejoras del escenario emparejado, no evidencia de que la ayuda garantice ganar.
- Mejor intento P03: 978 entregas, 72 unidades de faltante agregado; P04: 839 entregas, 211 faltantes y 58 líneas pendientes. Ambas son derrotas.
- El experimento continúa; aún no hay racha de tres victorias ni recomendación final. Datos completos en PARTIDAS.csv, VARIANTES.csv, DECISIONES.md y runs/. El proyecto oficial no se modifica para estas variantes.


## Avance provisional al cierre de Q01 — 28/10/2026
- **53 partidas completas, 0 victorias.** Mejor intento: Q01 (seed 1337, $800), 984 entregas, 90 unidades de faltantes por cuota. Superar la cuota en algunos productos explica que 1.050 − 984 = 66 no sea igual a 90.
- Q01 superó en +53 entregas a P01 ($600, misma semilla y política), pero perdió con 46 Choris, 7 Patys y 37 Cocas pendientes. Quedaron 35 Choris y 45 Patys cocinados en mesa y 38 líneas de pedidos pendientes.
- Q02 está preregistrada con el mismo escenario y seed 407 para contrastar con P02; su resultado todavía no está incorporado. No hay evidencia de consistencia ganadora ni recomendación final.
- El XML «Passed» certifica que la prueba completó el escenario, no que se haya ganado la partida. La validación independiente comprobó que P04 y sus CSV concuerdan; no incluye inspección audiovisual completa.


## Avance provisional al cierre de Q02 — 28/10/2026
- 54 partidas completas, 0 victorias. Q02 (seed407, $800) terminó en derrota con 910 entregas y 144 faltantes; mismo seed con $600 produjo 746 (+164).
- Q01/Q02 dieron 984 y 910 entregas; +53/+164 sobre las pruebas pareadas de $600. Hay stock de Chori y Paty y pedidos pendientes al cierre, por lo que no se puede atribuir el resultado únicamente a falta de caja.
- Q03 está preregistrada con el mismo escenario y seed2026; aún no constituye victoria ni recomendación final.


## Avance provisional al cierre de Q03 — 28/10/2026
- **55 partidas completas; 0 victorias.** Q03 se repitió desde cero tras una ejecución incompleta interrumpida al pedir el usuario que se frenara; el intento parcial está preservado por separado y no cuenta.
- Q03 (seed2026, $800) entregó `[222,181,120,106,189,90,123]` = 1.031; faltaron 28 Choris y 21 Cocas. Terminó a los 295 s con 146 pedidos, 52 líneas pendientes, plantilla completa y velocidad8.
- La fase Q (Q01–Q03) promedia 975 entregas y sigue 0/3 victorias; comparación pareada con $600: +53, +164 y +53. Q04/seed7717 permanece preregistrada sin otros cambios.


## Avance provisional al cierre de Q04 — 28/10/2026
- **56 partidas completas, 0 victorias.** El intento parcial de Q03 interrumpido no se cuenta; la repetición completa fue Q03-seed2026.
- Cierre Q ($800, 295s, política N): cuatro derrotas, entregas `[984,910,1031,898]` (media 955,75), 0/4 wins. Pareadas con P ($600): mejoras de 53, 164, 53 y 59; no alcanzó tres victorias consecutivas.
- Q04 terminó con 898 entregas, 152 faltantes por producto, 58 líneas de pedido pendientes y stock cocido remanente; finalizó con equipo 5/3/3/2/5, speed8 y $404.
- Siguiente piloto preregistrado R01: únicamente +15 s a 310s respecto de Q, seed1337, mantener $800 y política N; umbral de replicación documentado en D59.


## Avance provisional al cierre de R01 — 28/10/2026
- **57 partidas completas, 0 victorias.** R01 (seed1337, $800/310s) perdió con 1.058 entregas. Se superó el objetivo agregado en ocho, pero faltaron por cuota 19 Choris, 8 Patys y 13 Cocas; los excedentes de otros productos no compensan esos faltantes.
- Frente a Q01, +74 entregas y +12 pedidos; queda cola (43 líneas) y suficiente caja ($1.543). El piloto cumple el umbral preregistrado de replicación y R02 está fijada con seed407 sin cambiar la configuración.


## Avance provisional tras R02 — 28/10/2026
- **58 partidas completas; 0 victorias.** R02 auténtica derrota en 310s, con 993 entregas, 83 faltantes por cuotas y 26 excedentes. Los productos que no alcanzaron cuota fueron Chori (-50), Paty (-19) y Coca (-14); se cerró con 50 líneas pendientes y comida preparada en mesa.
- Pareado R02/Q02 (seed407): +83 entregas y +13 pedidos, déficit por cuotas 144→83. La mejora no significa que la condición sea ganadora. Fase R en curso: 0/2; promedio 1.025,5 entregas; R03 seed2026 está preregistrada.


## Avance provisional tras R03 — 28/10/2026
- **59 partidas completas; 0 victorias.** R03 entregó 1.104 totales, pero perdió porque Chori quedó15 por debajo y Coca8; los excedentes de Paty/Bondiola/Vacío/Cerveza no compensan esas cuotas. Al cierre había46 líneas pendientes y stock cocido de Chori/Paty/Coca.
- Pareado R03/Q03: +73 entregas, +7 pedidos y reducción de faltantes49→23. Fase R: 0/3; media1.051,67 entregas. Esta media supera el objetivo agregado, pero ninguno de los resultados equivale a victoria si falta producto por cuota. R04 seed7717 preregistrada para cerrar el bloque sin cambiar factores.


## Cierre de fase R — 28/10/2026
- **60 partidas completas; 0 victorias.** Cuatro semillas bajo $800/310s perdieron. Entregas por semilla `[1058,993,1104,971]`, promedio1.031,5; mejoras pareadas ante Q/$800/295s de `+74,+83,+73,+73` (promedio+75,75), pero no se completó ninguna cuota en todas las partidas. El total agregado promedio excede 1.050 en81,5 unidades, lo que ilustra que las cuotas se evalúan por producto.
- R04 aún perdió con Chori−43, Paty−21, Coca−27; 48 pedidos pendientes y comida cocida en mesa, con $898 finales. R mostró mejora consistente con +15s, pero no victoria. Siguiente piloto T01 preregistrado: cambiar solo duración a325s, seed1337, conservar $800, equipo, N y economía.


### Incidente de runner T01 (no contabilizado)
La primera ejecución de T01 se abortó tras 85,9 s por una aserción de saldo demasiado estricta: se observó una diferencia de $12 entre lecturas pre/post de un clic que abarcó varios frames. Es compatible con ingresos de una entrega real durante ese intervalo, pero el registro parcial no prueba su origen exacto. Se conserva JSON parcial, XML Failed y log; no constituye match terminado ni resultado del juego. El harness QA ahora concilia compras con `CoinsEarned` real del intervalo y T01 se repetirá desde cero con el mismo preregistro, sin editar producción.


## Avance provisional tras T02 — 28/10/2026
- **62 partidas reales completas; 0 victorias.** T02 (seed407, $800/325s) perdió por cuotas Chori−33 y Paty−11, con1.073 entregas; frente a R02/310s obtuvo+80 entregas/+12 pedidos y bajó faltantes83→44. T promedia1.095,5 unidades en dos semillas, 0/2.
- En T02 quedaron51 líneas pendientes y 47 Choris/46 Patys cocidos en mesa; caja final$1.672, speed8 y roster5/3/3/2/5. Esto orienta a investigar conversión/servicio al cierre, pero no identifica causa única.
- **Calidad de telemetría:** el JSON T02 contiene un texto fijo obsoleto `eventLog[1].duration=295`, aunque `openingSeconds=325`, `elapsedGameSeconds=325`, `remainingSeconds=0`, `timeScale=1` y PARTIDAS.csv registran325s. Se deja la discrepancia explícita; no afecta el tiempo simulado acreditado por campos numéricos. El harness aislado ahora emite duración dinámica para T03+.
- T03/seed2026 queda preregistrada en D67, sin cambiar T ($800/325s, mismo roster, metas, stock, precios y política). Los intentos T02-run1 y run2 fueron fallas técnicas de Unity, no partidas; se documentan y el run3 las resolvió al reintentar sin `-quit`.

### Fallas del runner T02 — registro y resolución (28/10/2026)
1. T02-run1: licencia/UPM falló con `listen EPERM: operation not permitted /tmp/Unity-Upm-1086.sock`, exit1, antes de NUnit; sin XML/JSON/gameplay. Conservado en `runs/T02-run1-runner-blocked-unity.log`.
2. T02-run2: Unity inició/compiló tests pero salió antes del Test Framework; no XML/JSON/gameplay aun con exit0. Se observó `-quit` junto con `-runTests`. Es la causa más probable, no demostrada aisladamente; log en `runs/T02-run2-premature-quit-unity.log`.
3. La revisión independiente encontró que Unity MCP apunta al checkout activo y estaba stale, no al clon aislado. Se evitó validar contra el proyecto incorrecto y no se abrió un segundo Editor.
4. T02-run3 se ejecutó con aprobación de escalado, el mismo fixture y sin `-quit`; Test Framework inició y terminó, NUnit1/1 `Passed`, JSON final completa325s. Los dos intentos previos quedan excluidos del total.

## Avance provisional tras T03 y T04 — 28/10/2026
- **64 partidas reales completas; 0 victorias.** T tuvo cuatro derrotas: entregas `[1118,1073,1141,1052]`, media1.096,0; órdenes `[169,176,155,146]`, media161,5; faltantes totales `[17,44,19,37]`, media29,25. Racha0. T04 cumplió continuidad por su delta pareado: +81 unidades/+8 pedidos y déficit91→37 frente a R04. Mantener T a $800/325s; próximo seed T05=6060 preregistrado en D69.
- T04 completó cuotas de Paty/Bondiola/Vacío/Fernet/Cerveza y quedó corto en Chori24/Coca13; cerró con 43 líneas pendientes, mesa con17 Choris/12 Cocas preparados, speed8, equipo5/3/3/2/5 y $1.422. Es evidencia de que sobran recursos de compra y existe comida disponible al corte, pero no aísla si el límite es mezcla de pedidos, cocina por producto o conversión temporal.
- **Falla Unity T04-run1 — no cuenta como partida:** exit1 antes de Test Framework por excepción de mutex del Licensing Client y UPM `listen EPERM` creando el socket local `/tmp/Unity-Upm-3590.sock`; sin XML/JSON. La salida mostró `attempt to write a readonly database` dos veces, sin contexto suficiente para identificar la DB. No se atribuye la caída a esos mensajes. Agente explorador revisó los logs y confirmó el diagnóstico limitado.
- **Resolución:** mismo caso repetido en clon aislado con permiso aprobado para socket/cache local y sin `-quit`; test PlayMode XML1/1 Passed, JSON final y partido simulado completo a×1. No se tocó código del juego, licencia, trust ni configuración global. El mensaje de token Licensing fue no fatal: entitlement y Test Framework se resolvieron. Otro agente verificó independientemente las métricas y que T04 alcanza el umbral de continuidad de D68.
- **Discrepancia de metadata registrada:** el campo `decisionBeforeMatch` de T04 y el source exacto del fixture dicen “cerrar T” ante cualquier derrota, pero D68 publicado condiciona el cierre a no alcanzar el umbral. T04 sí lo alcanzó; D68 es la regla que rige. Se conserva fuente y JSON del test como se ejecutó y se corrige el texto antes de T05.
- T02/T04 fallidos de runner están excluidos de 64 partidos. Se mantienen todos los valores oficiales fuera del clon QA y el test es por UI/entregas reales. El objetivo sigue siendo tres victorias consecutivas con la misma configuración, con tope total200.


## Avance provisional tras T05 — 28/10/2026
- **65 partidas reales completas; 0 victorias.** T05 (seed6060, $800/325s) perdió con1.136 entregas, pero mejoró en40 el promedio T previo, completó171 pedidos y redujo el déficit medio a13; satisface el umbral D69 para continuar exactamente la misma condición. T06/seed7070 quedó preregistrada en D70.
- Los faltantes son Chori10 y Coca3; los otros cinco productos alcanzaron o superaron cuota. Quedaron43 líneas pendientes, 47 Choris y45 Patys preparados, equipo5/3/3/2/5, speed8 y $2.153. La existencia de stock cocido, cola y caja sobrante es compatible con un cuello en mezcla/demanda o conversión/servicio, pero no identifica causalidad única.
- **Estado Unity:** T05 PlayMode XML1/1 Passed y JSON completo a×1. No hubo una falla del runner. La advertencia anterior de “archivos ausentes” fue error de búsqueda por ruta; se corrigió y se registró en D70.


## Avance provisional tras T06 — 28/10/2026
- **66 partidas reales completas, 0 victorias.** Fase T acumula seis derrotas y ningún avance de racha. T06/seed7070 registró1.108 entregas y180 pedidos; perdió únicamente por5 Choris faltantes. Cumple el criterio D70 para repetir la misma configuración.
- En T06 quedaron49 líneas pendientes y stock cocido de Chori, Paty y otros productos; caja$1.776, equipo5/3/3/2/5 y velocidad8. Es compatible con conversión/cierre de cola y cuotas específicas; no basta para atribuir una causa única.
- Unity completó test PlayMode: XML1/1 Passed, JSON completo a×1, sin error fatal del runner. La advertencia del token Licensing fue no bloqueante. T07/seed8080 preregistrada en D71.


## Avance provisional tras T07 — 28/10/2026
- **67 partidas reales completas, 0 victorias.** T07/seed8080 perdió únicamente por la cuota individual de Chori (21 faltantes), pese a1163 entregas y177 pedidos. La fase T queda0/7, promedio1113 entregas, 167,71 pedidos y déficit22,29.
- Quedaron41 líneas pendientes y47 Choris/46 Patys cocidos, equipo5/3/3/2/5, speed8, caja$2.310. Es compatible con límite de mezcla/conversión al cierre, no prueba un único cuello.
- Runner terminó XML1/1 y JSON final a×1; sin bloqueo. T08/seed9090 preregistrada en D72 con condición sin cambios.


## Avance provisional tras T08 — 28/10/2026
- **68 partidas completas; 1 victoria.** T08 (seed9090) es la primera victoria de la fase T: cumplió las siete cuotas `[250,186,130,130,221,90,127]` y terminó con1,387s restantes. T completa1/8 victorias; comienza racha1/3 bajo la configuración sin cambios.
- La victoria se mantiene válida aunque quedaron63 líneas pendientes: todas las cuotas objetivo ya se habían alcanzado antes de cierre. Caja final$2.024, equipo5/3/3/2/5, speed8.
- T09/seed10101 queda preregistrada para confirmar racha2 con la misma condición. Unity completó XML1/1 y JSON final a×1, sin bloqueo del runner.


## Avance provisional tras T09 — 28/10/2026
- **69 partidas reales completas; 1 victoria acumulada.** T09/seed10101 perdió por Chori12 y rompió la racha iniciada por T08; racha actual0. T09 tuvo37 Choris cocidos,44 líneas pendientes y$1.976 al cierre, con cinco Mozos y speed8. La falta no parece de caja ni de producción disponible, aunque la interpretación del cuello sigue siendo hipótesis.
- D74 preregistra U01 para aislar solo duración340s (15s más que T) con semilla10101 emparejada a T09. Staff, política, caja, mercado y objetivos quedan iguales. Un extra Parrillero se descarta por comida cocida remanente; la atención seguirá en cola y servicio.
- Unity finalizó T09 con XML1/1 y JSON completo a×1, sin bloqueo técnico.


## Avance provisional tras U01 — 28/10/2026
- **70 partidas completas;1 victoria total.** T08 fue la única victoria; T09 cortó la racha. U01/seed10101 a340s perdió porChori7, pero frente a T09/325s en la misma seed produjo+55 entregas,+7 pedidos y redujo faltantes12→7.
- Equipo, dinero, stock, política y objetivos permanecieron sin cambios; únicamente el tiempo pasó de325 a340s. Se conserva como efecto preliminar de un pareo, no causalidad general ni solución consistente. Quedaron43 líneas pendientes y46 Choris preparados; caja final$2.330.
- U02/seed1337 está preregistrada para replicar contra T01 bajo idéntica semilla con el único cambio de tiempo. La racha actual es0. Unity terminó sin fallos fatales.


## Avance provisional tras U02 — 28/10/2026
- **71 partidas reales completas;1 victoria total, racha actual0.** U02/seed1337 a340s perdió por1 Chori, pero pareado con T01 a325s mejoró+71 entregas/+9 pedidos y redujo déficit17→1. Finalizó con47 Choris cocidos,50 líneas, $2.511 y equipo5/3/3/2/5, speed8.
- La repetición favorece continuar U antes de abrir otro factor, aunque todavía no hay una sola victoria en U; la observación de Chori listo al cierre no identifica de forma aislada si el cuello es Mozo/cola o el tiempo. U03/seed407 queda preregistrada.
- Unity test completó XML1/1 y JSON final a×1; no se repitieron bloqueos técnicos.


## Avance provisional tras U03 — 29/10/2026
- **72 partidas reales completas;1 victoria acumulada; racha0.** U03/seed407 a340s perdió porChori5. Pareado contra T02/325s logró+85 entregas,+6 pedidos y déficit44→5. La condición de340s mejora en tres seeds, pero U lleva0/3 victorias.
- Termina con46 Choris/48 Patys cocidos,55 líneas pendientes y$2.263; cinco Mozos, speed8. El stock cocido y la baja pero no nula ociosidad de Mozos son compatibles con un cuello en conversión/cola; falta completar cuota específica. No añadir Parrilleros.
- U04/seed2026 quedó preregistrada para evaluar consistencia de340s. Unity terminó con XML1/1 y JSON completa a×1.


## Avance provisional tras U04 — 29/10/2026
- **73 partidas completas;1 victoria acumulada; racha0.** U04 perdió por Chori11 y Coca4. Frente a T03/seed2026, a340s produjo+24 entregas/+7 pedidos y redujo faltantes19→15. Cumplió el umbral de replicación por pedidos, pero todavía no produjo victoria.
- U fase completa4/4 derrotas; media1.173 entregas,173,5 pedidos, déficit total medio7.0. En U04 quedaron48 Choris preparados y41 líneas pendientes, con$2.401, roster5/3/3/2/5, speed8. Sugiere conversión de cola o distribución de pedidos, pero no explica por sí solo el déficit doble de Chori/Coca.
- U05/seed7717 queda preregistrada en D78. Juego oficial intacto; Unity completó prueba sin bloqueo fatal.


## Avance provisional tras U05 — 28/10/2026 (Argentina; Unity timestamp UTC 29/10)
- **74 partidas reales completas;1 victoria total (T08); racha actual0.** U05 fue `Lost` por Chori3. Contra T04 con la misma seed, a340s entregó+107 unidades/+21 pedidos y redujo el déficit37→3; califica para réplica según D78, no para contar como victoria.
- U fase 0/5; media1170,2 entregas y172,2 pedidos, déficit medio6,2. En U05 quedaron35 Choris cocidos y46 líneas pendientes, caja$2175, equipo5/3/3/2/5 y speed8. La hipótesis de asignación/servicio queda abierta, no probada.
- U06/seed6060 se preregistra en D79. Unity batchmode completó el PlayMode; la instancia Unity MCP del checkout activo sigue sin responder a ping y no se reinició. No hubo cambio del juego oficial.


## Avance provisional tras U06 — 28/10/2026 (Argentina; Unity timestamp UTC 29/10)
- **75 partidas reales completas;1 victoria total (T08); racha0.** U06 perdió por Chori1 tras340s. El par T05/U06 mejora+51 entregas/+8 pedidos y déficit13→1; satisface el umbral de continuación preregistrado, pero no es victoria.
- U fase 0/6; media1173,0 entregas,173,33 pedidos y déficit5,33. U06 dejó47 Choris cocidos,48 líneas pendientes,5 Mozos,speed8 y$2528; la causa del residuo no queda demostrada.
- U07/seed7070 queda preregistrada en D80. Runner batchmode terminó XML 1/1 y JSON completo; el puente MCP del editor oficial permanece BLOCKED por no devolver `pong`. El checkout y los parámetros oficiales siguen intactos.


## Avance provisional tras U07 — 28/10/2026 (Argentina; Unity timestamp UTC 29/10)
- **76 partidas reales completas;2 victorias acumuladas (T08 y U07); racha vigente U=1/3.** U07 ganó por cuotas completas a330,048s, con9,952s restantes; no modificar U antes de las siguientes seeds.
- U fase 1/7; promedio1171,86 entregas y175 pedidos, déficit medio4,57. El promedio incluye derrotas previas; una victoria real no altera esos resultados.
- U08/seed8080 queda preregistrada en D81; el juego oficial permanece intacto.


## Avance provisional tras U08 — 28/10/2026 (Argentina; Unity timestamp UTC 29/10)
- **77 partidas reales completas;2 victorias totales (T08,U07); racha consecutiva U=0.** U08 perdió por Chori15 a los340s; el primer U win U07 no se replicó.
- U fase 1/8; promedio1178,88 entregas,176,25 pedidos y déficit5,88. U08 superó su par T07 en+65 entregas/+8 pedidos y bajó el déficit21→15, pero la condición todavía no produce victorias repetibles.
- U09/9090 preregistrada frente al T08 ganador en325s; la config se mantiene intacta hasta conocer ese pareado. XML PlayMode 1/1 Passed, JSON confirma resultado del juego `Lost` y ×1.


## Avance provisional tras U09 — 28/10/2026 (Argentina; Unity timestamp UTC 29/10)
- **78 partidas reales completas;3 victorias totales (T08,U07,U09); racha U actual1/3.** U09 ganó todas las cuotas en332,197s con7,803s restantes. U08 había perdido, así que no es continuación de la racha de U07; U09 inicia una nueva.
- U fase 2/9; promedio1179,11 entregas,174,89 pedidos, déficit medio5,22. U10/seed11111 queda preregistrada en D83. Mantener mismos parámetros.


## Avance provisional tras U10 — 28/10/2026
- **79 partidas reales completas;3 victorias históricas (T08,U07,U09); fase U=2/10, racha vigente0/3.** U10/11111 perdió, aunque el runner pasó. Juego:1140 entregas,173 pedidos, déficit10 (Chori2/Coca8),45 líneas pendientes y caja final$2231.
- La telemetría de cierre registra comida preparada sobrante y pedidos pendientes; no establece una causa única. No se modifica la condición U. U11 seed12121 está preregistrada en D84 con$800/340s, equipo y política idénticos.


## Avance provisional tras U12 — 28/10/2026 (Unity timestamp UTC 29/10)
- **80 partidas reales completas;3 victorias históricas; fase U=2/11; racha U=0/3.** U12/13131 a340s perdió: `[235,181,143,106,206,90,140]`, faltantes Chori15 y Coca4;159 pedidos/177 clientes,40 líneas pendientes, $1782 final. XML1/1 Passed y JSON completo confirman match ejecutado; juego Lost.
- Termina con44 Choris y36 Vacíos cocidos en mesa, más48 Patys; roster5/3/3/2/5,speed8. Esto apunta a problemas concurrentes de demanda por producto/flujo, pero no demuestra causa única. U fase media1168,45 entregas,173,27 pedidos y6,91 faltantes.
- Intento Unity sandbox inicial bloqueado por EPERM al socket UPM (sin partida). Reintento idéntico escalado completó; los dos logs se archivan, sin tocar editor oficial/configuración global. No alterar balance; definir y preregistrar una sola hipótesis antes del próximo intento.


## Avance y pausa — U12, V01, U13 y V02 — 28/10/2026 (Unity UTC 29/10)
- **80→82 partidas completas;3 victorias históricas.** U12/13131 a340s `Lost`, faltantes Chori15/Coca4,1101 entregas,159 pedidos,40 líneas pendientes y caja$1782. V01/13131 a355s también `Lost`, faltó Chori2;1180 entregas,169 pedidos,41 líneas, caja$2419. Par pareado: +15s aportó+79 entregas y+10 pedidos y redujo faltantes19→2; aún no ganó.
- **U13/14141** a340s `Lost`: entregas `[229,178,144,129,212,90,161]`, faltantes Chori21/Paty2,174 pedidos/195 clientes,47 líneas pendientes, roster5/3/3/2/5,speed8,$2200. El backlog cocido fue `[47,47,1,14,12,0,12]`; déficit múltiple y stock preparado no prueban causa única.
- **V02/14141 detenido:** partida real iniciada a355s y×1, JSON parcial hasta149,990s;18 compras legales, entregas parciales `[41,54,26,36,36,36,39]`. El usuario pidió pausar; se envió Ctrl-C solo al batchmode QA (exit130) y se confirmó que no quedó proceso Unity apuntando al clon. Sin `completedUtc`, resultado ni XML; no es victoria/derrota ni se incluye entre82 partidas. No reanudar ese snapshot.
- U fase suma12 completas y2 victorias; media1166,33 entregas,173,33 pedidos y faltantes medios8,25. V suma1 completa/0 victorias. Sin adopción de balance; el par seed14141 sigue incompleto. Al retomar, iniciar un V02 nuevo desde cero o registrar un diseño distinto.


## Reanudación del laboratorio — V02, V03 — 29/10/2026
- **V02 nuevo desde cero** (`V02-seed14141-retry01`) completó el par D89 con U13. Ganó a332,737s, margen11,644s; entregas `[250,180,143,132,218,90,160]` (1173 unidades, sin faltantes),178 pedidos,198 clientes,45 líneas pendientes, roster5/3/3/2/5, speed8 y caja final`$2364`. Ganó tras tener +30 unidades/+4 pedidos frente a U13 a340s, que perdió faltando Chori21/Paty2; U13/V02 pareados cambian solo duración340→355s. El parcial detenido a149,990s sigue separado y excluido.
- **V03/seed16161** fue semilla fresca, preregistrada en D92; duración355s, caja inicial`$800`, apertura `[1,0,0,0,0]`, `Time.timeScale=1`, la misma estrategia y balance congelados. Ganó a332,737s, margen22,263s; entregas `[255,190,144,129,210,90,150]` (1168 unidades, sin faltantes),171 pedidos,196 clientes,41 líneas pendientes, equipo final5/3/3/2/5, speed8, caja final`$2303`. Se cumplió cada cuota; quedó reserva cocida, incluido46 Choris,47 Patys y14 Vacíos. La cola restante no impidió la victoria. Frente a V02, el mayor excedente de V03 no implica mejora comparativa ni una causa única.
- **Comparación V:** V01 perdió con déficit2; V02 y V03 ganaron consecutivamente. Condición V completa3 intentos,2 victorias; media1173,67 entregas y172,67 pedidos; caja final media`$2362`. Pares con U: V01/U12 en13131 +79 entregas,+10 pedidos (ambas derrotas; déficit19→2); V02/U13 en14141 +30 entregas,+4 pedidos (U13 Lost,V02 Won; déficit23→0). V03 es seed fresca sin U pareada, así que no se atribuye su victoria solo al tiempo. Racha V=2/3, aún no alcanza tres victorias consecutivas; no adoptar parámetros.
- **Incidente del runner V03, contabilización:** la primera ejecución con filtro totalmente cualificado produjo XML Passed con `total=0`, sin JSON/gameplay; se detectó en el log y se corrigió usando el nombre simple de test (forma que usa el harness previamente exitoso). El segundo intento produjo XML Passed1/1 y JSON Won íntegro. La ejecución0 no cuenta como partida ni test aprobado útil. Ambas invocaciones y logs se conservan. No se modificó Unity Editor oficial ni código/balance productivo.
- Tras añadir el U12 omitido en el CSV histórico y V02/V03: **84 partidas reales completas,5 victorias**; U sigue2/12, V2/3. D93 preregistra la siguiente repetición V04 en seed17171 con condición idéntica.

## V04 completado — 29/10/2026
- **V04/seed17171** preregistrada en D93: `Won` a336,883s, margen18,117s. Objetivos `[250,180,110,95,210,90,115]`; entregas `[250,205,145,135,220,90,169]` (1214 unidades; faltantes todos0),191 pedidos,213 clientes,44 líneas pendientes. Apertura`$800`, cierre`$2618` (ingresos`$8708` menos compras`$6890`), equipo final `[5,3,3,2,5]`, speed8, tiempo×1.00. Stock de mercado consumido y equipo aparecen en el JSON; todos los eventos por UI/saldo real. XML de PlayMode Passed1/1; el juego ganó según cuotas.
- **Resultado V:** V01 derrota; V02–V04 tres victorias consecutivas. 4 intentos,3 victorias; V mean1183,75 unidades/177,25 pedidos/$2426 de saldo final. Cumple objetivo experimental≥3 victorias de5 antes de completar5; dos de las tres victorias tuvieron margen≥15s, la primera11,644s. Los pares U/V disponibles ganan +79 y+30 entregas respectivamente, pero V03/V04 no tienen U pareado: inferencia causal limitada.
- **Balance:** evidencia favorable para probar355s; todavía es evidencia del clon, no un cambio aplicado. Recomendación actual: conservarlo como candidata y solicitar decisión antes de tocar el nivel oficial. Mantener auditable la partida completa y los parámetros sin modificación.
