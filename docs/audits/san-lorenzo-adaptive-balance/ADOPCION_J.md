# Adopción de configuración J — San Lorenzo

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


Fecha: 2026-10-28. Autorización explícita del usuario: implementar la configuración J del laboratorio. River sigue pausado. No se genera APK ni se publica Git.

## Cambio efectivo

Solo **LevelIndex 6**: **345 s (5:45), dos Parrilleros normales gratuitos y un Mozo gratuito**; $250, velocidad ×1.00 y sin Premium gratuito. Cuotas por ID 0–6 conservadas: `[230,175,110,95,205,90,115]` (total 1.020). Primeros costos pagados normales: $45/$115/$225; Mozos: $55/$140/$275. El conteo de normales gratuitos se comparte entre inicialización y cálculo de contratación, sin banderas QA ni cambios al guardado. Contrataciones, recursos y mejoras siguen sujetos a las reglas normales.

- Runtime: `Assets/Scripts/Core/StreetSimulation.cs` (defaults, fallback, starters y exclusión de tiers pagados) y `Assets/Scenes/Main.unity` (únicamente la duración serializada de índice 6).
- Tests: `StreetActiveCooksTests.cs` y `StreetSimulationTests.cs`; los cambios locales anteriores de ambos archivos se preservaron.
- Contratos/checkpoint: `specs/features/street-automation.md`, `specs/features/active-cooks-mozos.md`, `specs/current-state.md`. Recomendación/restauración del laboratorio original llevan nota histórica de adopción posterior.

## Criterios obligatorios y validación

**PASS — Unity 6000.6.3f1 EditMode: 122/122 aprobadas, 0 fallidas, 0 omitidas**, 4,388 s de duración reportada de tests. Se ejecutó en el editor existente del checkout vigente, no en el clon River. Job: `ca4c59a591c348b4856c6ea1044cc094`. [Resultado crudo con los 122 nombres y estados](runs/adoption-J-20261028-editmode.json): 99 casos de `StreetActiveCooksTests` + 23 casos focalizados de `StreetSimulationTests`; no fue la suite completa del proyecto.

| Criterio | Estado | Evidencia directa |
|---|---|---|
| J en defaults, fallback y Main: 345s/2 normales/1 Mozo/$250/×1/sin Premium, cuotas intactas | PASS | `MainSceneUsesSanLorenzoConfigurationJAndMatchingMarketMinimumStock`, `OfficialPerProductGoalsAndDurationsMatchAllElevenLevels`, fallback legacy, casos J |
| Starters no avanzan tiers normales/Mozo; gating real | PASS | `SanLorenzoConfigurationJKeepsPaidParrilleroCurveAndResetsEveryAttempt`, `SanLorenzoFreeMozoKeepsFirstPaidCostAndResetsToOneOnEveryAttempt`: $45/$115/$225 y $55/$140/$275; compra rechazada sin fondos |
| Reinicios/selección restauran roster exacto, sin acumulación ni velocidad comprada | PASS | Tres ciclos `StartRound`, selección Racing→San Lorenzo, pruebas de reset Racing/San Lorenzo |
| Otros diez niveles conservan metas/tiempos/caja/roles/costos/precios | PASS | Tests de los once niveles, gates y roster, precios oficiales y nueve mejoras de velocidad; diff contra baseline: filas de balance intactas y duración solo índice 6 |
| Ambos normales producen y Mozo entrega unidades reales sin contratación inicial | PASS | `SanLorenzoConfigurationJBothInitialParrillerosCookRealUnits` (IDs reales distintos, sin ventas ficticias), `FreeStartingMozoDeliversARealSandwichWithoutBeingHired(6)` (handoff real/$5) y entregas mixtas |
| Scope y trabajo ajeno preservados | PASS | Revisión independiente de diff y resultado; 35 archivos tracked con cambios preexistentes ajenos permanecieron byte a byte iguales. Sin ediciones UI/Market/stock/Firebase/guardado/River |

**Revisión independiente:** seis criterios PASS, sin defectos. Revisó fuente, baseline anterior al cambio y JSON crudo de Unity, no solo el resumen de implementación. `git diff --check` focalizado sin errores. Se conservaron backups dirigidos y hashes en el directorio temporal de adopción; no se revirtió trabajo previo.

### Entorno Unity

El editor existente respondió consultas directas; la escena previa era sin guardar en disco (sin nombre) pero limpia, y el test Main abrió/cerró su copia aditiva. Tras solicitar refresh/compilación, una consulta `editor/state` falló con `ping not answered`; `read_console` respondió y el job focalizado terminó correctamente, sin reinicios ni cambios globales. Se observaron advertencias UAC0009/UAC0005 en archivos ajenos al cambio, no bloqueantes; no se modificaron para este pedido.

## Evidencia histórica, no nuevas partidas

J obtuvo **3/3 victorias consecutivas** en Unity PlayMode ×1: seeds 407/1337/2026, tiempos 336.720/318.984/331.015 s; márgenes 8.280/26.016/13.985 s. Fuente: `runs/telemetry/J-27-*`, `J-28-*`, `J-29-*` y el informe del laboratorio original. BalancedRoleFirst fue automatización de prueba; **no se agrega al juego**. La muestra no prueba diversión humana ni aísla el efecto del tiempo respecto del segundo normal.

No se ejecutaron nuevas partidas completas ni se certificaron campaña desde cero, Firebase, Game View o dispositivo en esta adopción localizada. Los checks de producción/entrega anteriores son pruebas de dominio EditMode, no partidas de balance reales. No APK, instalación, commit ni push.


## Ajuste posterior de duración — 2026-10-28

A pedido del usuario, la duración vigente de San Lorenzo (LevelIndex 6) se redujo de 345 s a **300 s (5:00)**. Es un cambio exclusivo de tiempo: mantiene los dos Parrilleros normales y un Mozo gratuitos, $250, velocidad ×1.00, cuotas y economía de J. Los 345 s documentados arriba corresponden a la adopción original y a sus resultados históricos; no se reinterpretan como evidencia de la variante de 300 s.
