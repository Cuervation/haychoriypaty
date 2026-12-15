# Hay Chori y Paty — auditoría de preparación comercial

**Corte:** 1 de diciembre de 2026 · **Dictamen: NO-GO para publicar hoy.**
**Baseline:** checkout activo `/Users/celestino/HayChoriYPaty`, rama `docs/post-cleanup-state`, HEAD `8953abe472d01c9e5794fcc1bc19a3418a768236`; último cambio de gameplay en `f38d115`. Unity `6000.6.3f1`, target Android, editor macOS Intel. El archivo de reglas Firebase ya tenía cambios locales ajenos: la comparación se hizo por separado con los bytes de HEAD y los bytes locales, no con producción.

> **Seguimiento del mismo día:** [fase Android y campaña con jugadores](campo-android.md). Las reglas remotas activas ya se compararon en solo lectura; el resultado original de emulador se conserva. El Motorola ya confirmó cierres online/offline, sincronización tras reiniciar y una ronda normal real; se detectó falta de semántica en el selector. La validación integral sigue pendiente.

> **Seguimiento Unity del 02/12:** [correcciones focales](unity-correcciones-2026-12-02.md) · [recuperación local tras cierre real: 4/4 PASS](unity-recuperacion-proceso-2026-12-02.md). [Estabilidad prolongada y revisión visual](unity-estabilidad-2026-12-02.md): soak bloqueado por el banco, 4/4 visuales focales. No cierra los gates de Android ni de sincronización real.

## 1. Resumen ejecutivo

El principal bloqueo confirmado está **al guardar el resultado**, no en el balance: con las reglas de HEAD, el emulador Firestore rechazó **8 de 8** finales válidos sintéticos (victoria y derrota de cada uno de los cuatro Tower Defense). El snapshot previo se aceptó y el log apunta al **límite de 1000 expresiones**. La corrección que ya existía en el árbol local aceptó **8 de 8** casos equivalentes, tres controles positivos de preparación/variantes y el reintento tras controles negativos; también rechazó los doce casos negativos de esa segunda serie. **No se comprobó qué reglas están activas**, no se modificó Firebase y no se certificaron login, ranking ni reenvío de cola desde Android.

La prueba REST aisló además un problema distinto: dos consultas de posición (v1/v2) fallan en el emulador con clave implícita en el cursor; al agregar la clave explícita obtienen el conteo correcto. El Top se leyó bien. No se atribuye ese fallo al SDK/servidor real sin medición.

El XML de **EditMode** finalmente confirmó **462 PASS / 2 FAIL / 5 omitidas, de 469**; la suite completó en 763,2 s. En 150 escenarios de simulación de nueve canchas normales, dos políticas y varias semillas verificaron compras, juego y liquidación/reintento a nivel de dominio. San Lorenzo, River y Boca no ganaron bajo esas dos políticas y fixtures; es una señal para investigar, no prueba de imposibilidad o bug.

Un segundo recorrido, con la escena serializada real como fuente de balance, completó **45 simulaciones de dominio en orden de campaña** (tres políticas por posición, una semilla). Hubo 12 victorias en 33 ensayos normales y ninguna en 12 TD bajo estas políticas. Camioneros llegó a 107/120 clientes servidos y retirados; es un riesgo de progresión que merece una prueba humana prioritaria, no evidencia de un nivel imposible.

**PlayMode:** 11 PASS y 4 FAIL de 15 (5/3 y 6/1 en dos tandas). Los cuatro TD arrancaron y entregaron productos en **36 combinaciones** de nivel/resolución (4×9), La Renga mostró el motivo de derrota y Luján respetó pausa. Se ejercitaron portada→Barrio→destinos, bloqueo por stock de Chicago, cobro base de victoria con fixture, Huracán normal y servicio TD de Redondos/Luján. Tres tests no alcanzaron la interacción esperada (All Boys/Racing y guardado rechazado de Camioneros); otro falló por conteos históricos de La Renga. Se conservan como fallos de escenario/fixture, no como defectos táctiles confirmados.

La revisión de UX/UI, diseño y riesgos de rendimiento es más amplia que la cobertura jugada. No sustituye recorrer el juego desde cero, probar varias estrategias por nivel ni medir el APK en teléfonos. La identidad del puesto y de las canchas es un activo a preservar. La carga informativa del HUD en Racing y la introducción de la cocina activa antes de volver a cocina pasiva merecen comprobarse con personas nuevas, no rediseñarse por presunción.

## 2. Estado general y método

- **Lead Auditor:** baseline, Unity, ejecución independiente del emulador, preservación de datos, matriz y priorización.
- **Senior UX/UI móvil:** [pantallas, evidencia y accesibilidad](ux-ui.md).
- **Senior QA Unity:** [integridad, flujos transaccionales, sesión, ranking y recuperación](qa-integridad.md).
- **Senior Game Designer:** [15 posiciones, cuatro Tower Defense, estrategias e instrumentación](game-design.md).
- **Unity Performance Engineer:** [riesgos técnicos, perfiles históricos y protocolo](performance.md).

Las fuentes no tienen la misma fuerza: **ensayo actual** (resultado y artefacto de esta auditoría), **antecedente** (fecha y entorno identificados), **lectura estática** (hipótesis/contrato), **pendiente**. Solo un escenario ejecutado, con expectativa y resultado comprobado, puede pasar. Una derrota normal del jugador no es un fallo de QA; ganar con saldo/stock de fixture tampoco demuestra balance comercial.

Ver [matriz de pruebas, pantallas, niveles y puntuación](matriz.md) y [registro de evidencia](evidencia/README.md). Se mantuvo un único dueño del Editor. No se generó ni instaló APK; no se hizo deploy, commit ni push. No se editó código productivo, arte, escena, mecánica, economía, configuraciones ni los cambios ajenos de Firebase.

## 3. Hallazgos y backlog

| Orden | ID | Hallazgo / trabajo siguiente | Certeza y alcance | Complejidad · regresión |
|---:|---|---|---|---|
| 1 | QA-INT-01 / 03 | Validar reglas del candidato exacto y las activas antes de publicar; luego demostrar que la cola recupera el resultado sin duplicarlo. | **P0 crítico**: FAIL actual en reglas HEAD emuladas; PASS local emulado; producción y teléfono sin verificar. | Media · alta: match/recibo/estado, autorización y economía. |
| 2 | RUN-01 / UQA-01–05 | Separar las tandas largas de EditMode del smoke de PlayMode; obtener XML y estado final antes de reintentar. | **P1 de auditoría**, no defecto de jugador: Test Runner/transport dejó de reportar durante la tanda; se recuperó el XML final. | Baja–media · baja, herramientas solamente. |
| 3 | GD-01 / GD-RUN-01 | Jugar Camioneros como primer gate obligatorio y contrastar dotación, producción, velocidad y ventana de entrega; verificar cada TD individualmente y el salto de Argentinos/Racing y canchas tardías. | **P1** señal reproducida en 3 políticas (mejor 107/120); no declarar imposible ni ajustar números sin separar estrategia y causa. | Media · alta si se toca progresión/servicio. |
| 4 | QA-INT-02 / 04 | Probar idempotencia, cierre abrupto, pérdida de red, cambio de cuenta y feedback accionable con perfiles de QA. | **P1** expectativa de aceptación; implementación inspeccionada, no garantía. | Media–alta · alta por corrupción/doble crédito. |
| 5 | UX-02 | Confirmar safe area, navegación de tres botones y targets táctiles en hardware; revisar accesibilidad de las tareas principales. | **P1** gate móvil sin evidencia física. | Baja de prueba · media de cambios de UI. |
| 6 | PERF-C01–C05 / PERF-01/02 | Capturar CPU/GPU/GC/frame pacing y ocupación/rutas bajo carga en Android bajo, medio y alto; optimizar únicamente cuellos medidos. | **P1** para obtener métricas; riesgos de fuente no equivalen a regresiones. | Media · alta si se altera planificación/producción. |
| 7 | UX-01 / UX-03 / GD-02 | Comprobar primera partida, legibilidad de HUD y comprensión de cocina activa/pasiva; ensayar cues con la misma identidad. | **P2** observación visual e hipótesis de aprendizaje. | Baja para evaluar · media sobre flujos. |
| 8 | QA-INT-05 | Verificar la posición de ranking fuera del Top con SDK real para ambos tableros. | **P2** FAIL acotado al cursor REST emulado; Top emulado correcto. | Media · media: índices, orden y empates. |
| 9 | GD-03/04/05 | Aclarar incentivos de Huracán y separar notas históricas de tabla vigente; renovar harness para campaña actual. | **P2** para documentación/cobertura; sin cambios en el juego durante auditoría. | Baja–media · baja si es documentación. |

### RUN-01 — La tanda de auditoría dejó al Editor sin respuesta de herramientas

- **Categoría / alcance:** entorno QA, Unity Editor; no adjudicar como freeze de la aplicación Android.
- **Reproducción:** Editor abierto con el proyecto confirmado. Ejecutar la selección extensa de EditMode que incluye `StreetCompletePlayerStrategyTests`; consultar estado de job y ejecutar el smoke de PlayMode solo cuando Unity reporte disponibilidad.
- **Esperado:** el Test Runner informa inicio/progreso y entrega un XML nuevo; PlayMode comienza como job separado.
- **Observado:** MCP devolvió timeout de inicio con 0 resultados, aunque el log local alcanzó `RunStarted`; la solicitud posterior de PlayMode perdió la sesión al esperar respuesta. La UI nativa no respondió a una lectura y el proceso seguía activo. La muestra del hilo principal indica trabajo Mono, clonación de arreglos y GC, no permite identificar el test exacto ni demostrar deadlock. El Editor se recuperó sin reinicio y el XML final explica la espera: `StreetCompletePlayerStrategyTests` tomó 749,2 de 763,2 s. La tanda pesada figura como conocida desde el [informe de noviembre](../2026-11-15-fase-e-partir-streetview.md).
- **Evidencia:** [registro de Unity](evidencia/unity-sesion.txt), sin inferir PASS/FAIL de un escenario a partir de un timeout de transporte.
- **Severidad/prioridad:** media de infraestructura / P1 para cerrar auditoría. **Causa probable:** larga ocupación del hilo principal durante EditMode más pérdida de ping de MCP. **Complejidad:** baja–media. **Propuesta:** separar pruebas de 1–10 escenarios y ejecutar el grupo de simulación larga aislado; conservar XML/test runner y no arriesgar otro intento mientras siga activo. **Riesgo de regresión:** bajo si se cambia únicamente el plan de pruebas.

### UQA-01 — Test de posición de espera de Mozos, Luján

- **Categoría / pantalla:** regresión de fixture EditMode; Peregrinación–Luján, espera/posición del Mozo. **Estado:** FAIL del test; **no confirma fallo de gameplay**.
- **Reproducir:** `PeregrinacionGameModeTests.LujanMozosWaitWithinTwentyFivePercentOfTheFenceToTablesMidpoint`, aislado. Esperado: la prueba observa coordenada del puesto y compara la banda de espera. Obtenido: `Missing public member PostPosition` antes de completar esa comparación.
- **Causa confirmada de la aserción:** `Get<T>` busca miembro público (`PeregrinacionGameModeTests.cs:639–645`), `PostPosition` es campo interno (`TowerDefenseGameMode.cs:148`). [XML resumido](evidencia/unity-editmode-resumen.txt).
- **Severidad/prioridad:** media de cobertura / P2. Corregir solo el acceso del fixture y repetir; comprobar también el gesto/visual en PlayMode. **Complejidad:** baja · **regresión:** baja para el fixture, no modificar runtime sin nuevo fallo.

### UQA-02 — El fixture de capacidad teórica no gana Racing

- **Categoría / pantalla:** balance/QA EditMode, Racing. **Estado:** FAIL del fixture, coincidente con antecedente del checkpoint. No es una derrota observada por jugador.
- **Reproducir:** `RacingBalanceAuditGameplayTests.TestedThirteenWorkerCapacityTeamWinsOnlyInExplicitTheoreticalFixture` con su semilla y equipo prefijados. Esperado: victoria de la capacidad teórica; obtenido: `won=false` en la aserción de victoria con equipo de 13 y nivel de mejora de velocidad 9.
- **Evidencia:** [resumen, cuotas/unidades y stack](evidencia/unity-editmode-resumen.txt). **Causa probable pendiente:** desalineación del fixture con balance real o cuello de producción/servicio; la prueba no separa ambas.
- **Severidad/prioridad:** media del fixture / P1 para verificar capacidad y estrategia legal, sin inferir bloqueo de Racing. Instrumentar cola, productos faltantes y tiempos antes de retocar aserciones o dificultad. **Complejidad:** media · **regresión:** alta si se tocan economía/rutas.

### UQA-03 — El fixture no alcanza el rechazo de inicio desde el selector de Camioneros

- **Categoría/nivel:** QA PlayMode, selector → Camioneros → fallo inducido. **Estado:** FAIL del escenario automatizado a 540×960, primera resolución; no se alcanzó la aserción del cartel ni el reintento.
- **Reproducir:** ejecutar `AuditSelectorAndSaleViewTests.CamionerosShowsRejectedAttemptSaveOnSelectorAndRetriesByTouch`. Preparar fixture, armar rechazo de guardado, tocar tarjeta vía seam, esperar transición. **Esperado:** un rechazo y retorno recuperable. **Obtenido:** contador 0 en lugar de 1 (`:324`). [Log](evidencia/unity-playmode-1.txt).
- **Causa:** indeterminada; primero aislar despacho, temporización y el exacto punto de persistencia. Otros tests sí abrieron Camioneros y entregaron, lo que acota la falla observada.
- **Severidad/prioridad:** media de cobertura / P1. **Propuesta:** retest aislado de la ruta con traza hit target→selector→start→persist y fallo controlado, después confirmar cartel/reintento por toque. **Complejidad:** media · **riesgo:** bajo en fixture, alto si se modifica liquidación.

### UQA-04 — Los smokes de All Boys y Racing se detienen en tutorial/selección

- **Categoría/niveles:** QA PlayMode, camino Barrio→selector→partida de All Boys y Racing. **Estado:** dos FAIL de fixture a 720×1280; no confirmados por usuario real.
- **Reproducir:** `StreetAutonomousCampaignUiTests.OperationalSmoke_AllBoys_InMemoryWithoutWinRequirement` y `OperationalSmoke_Racing_InMemoryWithoutWinRequirement`. **Esperado:** seleccionar ID y abrir tutorial de All Boys / preparación de Racing; **obtenido:** tutorial falso en All Boys (`:202`); al elegir Racing se mantuvo ID0 (`:199`). [Log](evidencia/unity-playmode-1.txt).
- **Causa probable:** seam/fixture de onboarding, scroll o temporización; no confirmada. **Severidad/prioridad:** alta si se reproduce con persona nueva, por ahora media de cobertura / P1. **Propuesta:** ver modo/estado de tutorial, hitbox y primera sesión fresca; reproducir fuera del ajuste de ingresos del fixture. **Complejidad:** media · **regresión:** media (navegación/tutoría).

### GD-RUN-01 — Dos políticas de dominio no ganaron ninguna sesión tardía muestreada

- **Categoría / niveles:** señal de balance en San Lorenzo, River y Boca; Racing tiene baja eficacia en ese mismo muestreo. **Estado:** PASS de invariantes del fixture; eficacia de esas políticas observada, **NOT_RUN** para balance con jugadores/release.
- **Reproducción:** aislar `StreetCompletePlayerStrategyTests`; leer CSV por ID; entradas con presupuesto exacto de reposición, 0–80 % de stock de arrastre, cinco semillas, cadencia 1/2/4 ticks; sin partida humana ni campaña encadenada.
- **Esperado por test:** terminar (ganar o perder), liquidar/reintentar de forma consistente; obtuvo esos invariantes. Señal de diseño: **0/16** finales ganados en cada uno de los tres niveles; Racing **2/17** al primer intento y **3/17** luego de posible reintento.
- **Evidencia:** [150 observaciones](evidencia/unity-editmode-estrategias.csv). **Causa:** no determinada; el equipo, los tickets, el orden de compras, las rutas y la estrategia pueden explicar resultados distintos. **Severidad/prioridad:** hipótesis alta por posible muro tardío / P1 de investigación. Comparar políticas específicas de cuello, tickets legales y sesiones sin cuentas cebadas. **Complejidad:** media–alta · **regresión:** alta si se modifica balance.

### UQA-05 — La Renga llega al mismo tipo de desenlace, pero cambian los conteos del golden

- **Categoría/nivel:** fixture PlayMode de balance/geometría, La Renga. **Estado:** FAIL para igualdad al golden, no para las aserciones de fase o colisión del mismo test.
- **Reproducir:** `LaRengaKitchenDepthViewTests.LaRengaRealWaveKeepsTheAuditedOutcomeAndDeliveryCount`, misma política prefijada, 540×960 y 610×1356. **Esperado del test:** derrota y 223/873 clientes servidos y retirados/unidades entregadas en la primera, 220/867 en la segunda. **Obtenido:** derrota y **255/758** y **253/756**. El test llegó al comparador final tras 55.950 y 56.160 comprobaciones de solape de pies con muebles sin aserción previa; son muestras, no prueba de ausencia de colisión en cualquier frame.
- **Evidencia:** [PlayMode, tanda 2](evidencia/unity-playmode-2.txt), `LaRengaKitchenDepthViewTests.cs:1418–1462`. **Causa probable:** golden fechado el 28/11 anterior a la rampa revisada del 30/11; confirmar semilla/config exactos antes de actualizarlo. Las dos proporciones no implican mismo recorrido.
- **Severidad/prioridad:** media de cobertura / P2. **Propuesta:** separar invariante de colisión/terminal de un benchmark con huellas y tolerancias; no ajustar dificultad por un único conteo. **Complejidad:** baja–media · **regresión:** baja en prueba, alta si se altera ruta o balance.

## 4. Plan de implementación y verificación

1. **A — Reglas, cuenta y recuperación.** Baseline y archivo candidato con huella; emulador focal + suite de ranking/índices. Con autorización separada, contrastar reglas activas y probar con cuenta de QA en Android: victoria, derrota, offline/reconexión y reenvío idempotente. No publicar mientras un resultado válido pueda quedar trabado.
2. **B — Juego y campaña integrados.** PlayMode focal de portada, selector, mercado, inicio/pausa/reanudación, victoria/derrota y recuperación, seguido de juego real en orden. Al menos tres políticas legales con varias semillas por posición, conservando historial de gastos, nivel, resolución y resultado. En TD, registrar pedido pendiente, ventana, inventario, rol, ruta, reservas, entrega y causa de abandono. Priorizar Camioneros por ser una barrera temprana obligatoria; no forzar victoria desde un fixture.
3. **C — UX, accesibilidad y rendimiento.** Primera partida sin instrucciones, entrevistas cortas, hit targets en dp, modos de navegación y contraste; capturas completas reales. Repetir arranque, juego normal, oleada TD avanzada, overlay/pausa y 20 min sostenidos en tres gamas. Comparar P50/P95/P99, picos, GC, memoria, estabilidad/temperatura y batería conforme al protocolo.
4. **D — Gate de release.** Repetir escenarios P0/P1 afectados con la misma versión/hashes, piloto representativo y matriz con evidencia vinculada. Un solo P0 o un gate obligatorio bloqueado impide recomendar publicación.

## 5. Preparación para publicación

**No publicar todavía.** La evidencia justifica el orden de trabajo (sincronización → campaña/estabilidad → pantalla/dispositivos), no un porcentaje global. El arreglo preexistente de reglas pasó la prueba aislada, pero la [fase de campo](campo-android.md) confirmó qué reglas estaban activas y el reenvío visible en Android para derrotas TD, incluso tras reiniciar. Victoria TD en el cliente, cuenta nueva, campaña, accesibilidad y rendimiento sostenido siguen siendo gates separados.

