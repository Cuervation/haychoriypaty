# Rachas de victorias

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de River son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


A01–A04 terminaron en derrotas. Racha actual: 0 victorias. Máximo provisional de entregas: A01, 332; ninguna partida completó las cuotas. A02/A04 fueron bloqueos de estrategia por falta de un rol requerido/recursos; A03 completó 42 pedidos con 3 Mozos, pero faltaron 728 unidades. Se conservan todos los resultados.

- Al cierre P04: 52 partidas terminadas, 0 victorias y racha vigente de victorias = 0; ninguna configuración cumple el criterio.

- Al cierre Q01: 53 partidas completas, 0 victorias; racha de victorias = 0.

- Al cierre Q02: 54 partidas reales completas, 0 victorias; racha vigente = 0.

- Al cierre Q04: 56 partidas completas, 0 victorias; fase Q $800 = 0/4; racha vigente = 0. Q03/Q04 también tuvieron resultado Lost pese a XML Passed del test harness. La ejecución Q03 interrumpida está archivada como parcial y excluida.

- Al cierre R01: 57 partidas completas, 0 victorias; racha actual=0. R01 fue derrota; +15s es promisorio en una semilla, pero todavía no existe una racha bajo configuración R.

- Al cierre R02: 58 partidas completas, 0 victorias y racha actual=0. R01/R02 en la condición $800/310s perdieron; ambas mejoraron sus pares Q, pero aún no se cumple ninguna cuota de Chori/Paty/Coca en R02. R03 seed2026 preregistrada; sin cambio de parámetros entre runs.

- Al cierre R03: 59 partidas completas, 0 victorias y racha actual=0. R01/R02/R03 a $800/310s fueron derrotas; R03 superó el total agregado pero falló Chori y Coca. Queda preregistrada R04 seed7717, última réplica del bloque.

- Cierre fase R: 60 partidas completas; R01–R04 fueron derrotas (0/4), racha=0. El +15s mejoró las cuatro parejas Q en +73 a +83, pero la cuota individual continúa fallando; T01/325s queda preregistrada.

- Intento técnico T01 previo al reintento: aborto del harness a 85,9s por una diferencia de $12 en lecturas de saldo antes/después de clic; el posible ingreso durante el evento no quedó demostrado de forma concluyente; no es partida terminada, no se suma a los 60 resultados ni cambia la racha (0). Conservado bajo `runs/`; reintento desde cero con seed/config preregistrados.

- Tras el reintento T01 completo: 61 partidas completas, 0 victorias; racha=0. T01 perdió pese a solo17 faltantes; había stock de Chori/Coca y51 líneas pendientes. T02/seed407 está preregistrada. El primer T01 técnico abortado no cuenta.

- T02-run1 fue bloqueado antes de PlayMode durante inicialización Unity (UPM socket EPERM / IPC License Client); sin XML, sin JSON y sin partida. No altera el conteo: 61 completas, 0 victorias, racha 0. Log en `runs/T02-run1-runner-blocked-unity.log`; reintentar el mismo T02 con escalación autorizada, no con workarounds.
- T02-run2 tampoco fue partida: Unity compiló, pero el flag `-quit` hizo salir al editor antes del Test Runner; sin XML/JSON/gameplay aunque exit code=0. Ambos intentos técnicos no cambian el conteo de 61 ni racha 0; log preservado. Próximo reintento: sin `-quit`.

- Tras T02: **62 partidas completas, 0 victorias; racha=0.** T01/T02 perdieron; medias de entregas `[1118,1073]` =1.095,5. T02-run1 y run2 fueron fallas técnicas antes de juego, documentadas en D66/runs y no cuentan; T02-run3 fue el match real. T03/2026 preregistrada en D67 con la misma condición.

- Tras T03: **63 partidas completas, 0 victorias; racha=0.** T fase 0/3; entregas `[1118,1073,1141]`, media1.110,67. T03 perdió por Chori14/Coca5, aunque aumentó+37 vs pareado R03 y redujo déficit23→19. T04 seed7717 preregistrada, misma condición, sin cambios. Mensaje de actualización de token Licensing en Unity fue no bloqueante; XML/JSON confirmaron run completo.


- **Tras T04:** 64 partidas completas, 0 victorias; T=0/4 y racha0. T04 perdió por Chori24/Coca13, pero mejoró +81 entregas/+8 pedidos y déficit91→37 frente al R04 pareado, por lo que D68 ordena continuar con la misma T. T05/seed6060 queda preregistrada en D69.
- **T04-run1 fue solo fallo técnico Unity** (Licensing Mutex/UPM socket EPERM, exit1; sin test/JSON); el reintento con permiso aprobado terminó XML1/1 Passed y JSON completo. Ambos artefactos preservados; run1 no se cuenta ni como derrota. La discrepancia de `decisionBeforeMatch` respecto de D68 también queda señalada.

- **Tras T05:** 65 partidas completas, 0 victorias; fase T=0/5 y racha vigente=0. T05 perdió por Chori10/Coca3, aunque subió a1.136 entregas y171 pedidos, con déficit13; cumple criterio D69 para repetir la condición sin cambios. XML Passed = test ejecutado, no victoria. T06/seed7070 está preregistrada.

- **Tras T06:** 66 partidas completas, 0 victorias; fase T=0/6, racha=0. T06 perdió por Chori5, aunque acabó con1108 entregas y180 pedidos; cumple el umbral D70 para continuar idéntica configuración. XML Passed certifica test completo, no victoria. T07/seed8080 preregistrada.

- **Tras T07:** 67 partidas completas, 0 victorias; fase T=0/7, racha0. T07 perdió por Chori21; total1163 y177 pedidos no compensan el faltante de cuota. Cumplió umbral D71 para repetir T sin cambios. T08/seed9090 preregistrada.

- **Tras T08:** 68 partidas reales completas,1 victoria total. Primer triunfo en fase T, seed9090; las siete cuotas quedaron completas con1,387s de margen, racha vigente1/3. Había63 líneas pendientes, pero no altera que el objetivo fue satisfecho. T09/seed10101 preregistrada con T congelada.

- **Tras T09:** 69 partidas completas,1 victoria total; T08 inició racha1, T09 perdió por Chori12 y la racha volvió a0. T09 no tuvo falta de Chori preparada: quedaron37 cocidos,44 líneas, equipo5/3/3/2/5, caja$1.976. U01/340s queda preregistrada como factor único.

- **Tras U01:** 70 partidas completas,1 victoria acumulada (T08), racha vigente0. U01 perdió por Chori7; pareado con T09 ganó+55 entregas,+7 pedidos y recortó déficit12→7 al añadir15s, pero no se cuenta como victoria. U02/seed1337 preregistrada.

- **Tras U02:**71 completas,1 victoria total; racha actual0 (T09 rompió la única victoria T08). U01/U02 fueron derrotas; U02 quedó a1 Chori, pero no es victoria. U03/seed407 preregistrada sin cambios.

- **Tras U03:**72 partidas completas,1 victoria total (T08), racha vigente0. U01/U02/U03 a340s son3 derrotas; U03 faltóChori5. Aunque mejora sus tres pares por entregas, no hay una victoria U. U04/seed2026 preregistrada.

- **Tras U04:**73 partidas completas,1 victoria total,T08; racha actual0. U=0/4, todas derrotas; U04 falló Chori11 y Coca4 aunque quedó comida preparada. Cumplió D77 por+7 pedidos y menor shortfall. U05/7717 preregistrada.

- **Tras U05:**74 partidas completas,1 victoria acumulada (T08), racha0. U=0/5; U05/7717 perdió por Chori3, pero mejoró su par T04 en+107 entregas/+21 pedidos y redujo faltante37→3. U06/6060 preregistrada; no contar una derrota como victoria.

- **Tras U06:**75 partidas completas,1 victoria total (T08), racha0. U=0/6; U06/6060 perdió por Chori1, aunque supera T05 en+51 entregas/+8 pedidos y déficit13→1. U07/7070 preregistrada.

- **Tras U07:**76 partidas completas,2 victorias totales (T08,U07). Primera victoria U; racha bajo U=1/3. Ganó a330,048s con9,952s de margen y cubrió todas las cuotas. U08/8080 preregistrada con misma configuración.

- **Tras U08:**77 partidas completas,2 victorias totales (T08,U07); U=1/8, racha actual0. U07 ganó una vez, U08 perdió por Chori15 a pesar de+65 entregas frente a T07. U09/9090 preregistrada.

- **Tras U09:**78 partidas completas,3 victorias totales. T08 y U07/U09 fueron victorias, pero U08 separa los dos triunfos de U; racha U vigente1/3. U09 seed9090 ganó a332,197s con7,803s restantes. U10/11111 preregistrada.

- **Tras U10:**79 partidas completas,3 victorias totales. U=2/10 (U07 y U09); U08 y U10 interrumpen cualquier secuencia, racha actual0. U10/11111 perdió al final de340s por Chori2 y Coca8; 1140 entregas no compensan faltas por producto. U11/12121 preregistrada sin cambios.

- **Pausa U11:** no añade partida ni cambia racha. Tras U10:79 partidas completas, U=2/10, racha0. U11/12121 se interrumpió por solicitud del usuario tras snapshots hasta209,990s; sin resultado final/XML y excluida. Si se reanuda, registrar una semilla nueva antes del intento.

- **Tras U12:**80 partidas completas,3 victorias totales; fase U=2/11, racha vigente0. U12/13131 perdió por Chori15/Coca4 (1101 unidades,159 pedidos,40 líneas pendientes); U11/12121 sigue siendo una interrupción excluida. No se selecciona otra semilla ni cambio en este registro.
- **Incidente del runner U12:** el primer lanzamiento de Unity falló antes del juego (`EPERM` del socket UPM, readonly DB y mutex Licensing), sin XML/JSON; el reintento con permisos ampliados terminó el test XML1/1 + JSON del juego. No es una partida adicional.

- **Pausa explícita en V02:**82 partidas completas,3 victorias históricas; U=2/12 y V=0/1. U12 y U13 derrotas; V01 derrota por2 Choris tras +15s pareados vs U12. V02/seed14141, iniciado en355s, se detuvo a149,990s por solicitud; sin XML/resultado, excluido y parcial no reanudable.


- **Reanudación tras D90:** el V02 parcial detenido permanece excluido; V02-retry01 ganó en seed14141 con11,644s. V03/seed16161 también ganó con22,263s. Conteo total84 partidas/5 victorias (incluye el U12 real antes omitido en el CSV); U=2/12; V=2/3 y racha actual2/3. No afirmar adopción; V04/17171 preregistrada sin cambios.
- **Runner V03:** primer filtro fully-qualified ejecutó0 tests (XML `total=0`, no partida); se corrigió al test name exacto, XML Passed1/1 y JSON completo. El fallo técnico no suma ni altera racha.

- **Tras V04/seed17171:** 85 partidas completas,6 victorias totales; U2/12; V3/4. V01 perdió, luego V02/14141, V03/16161 y V04/17171 ganaron consecutivamente. V04 ganó a336,883s con18,117s restantes y todas las cuotas cubiertas. El objetivo de al menos3 victorias en5 quedó satisfecho ya en4 intentos; 2/3 wins con margen≥15s. No se adopta automáticamente el tiempo ni se altera el runtime.
- XML PlayMode de V04 Passed1/1; JSON `Won` confirma el resultado de la partida, no solo el harness. Ejecución batchmode en clon aislado; proyecto/editor oficial intactos.
