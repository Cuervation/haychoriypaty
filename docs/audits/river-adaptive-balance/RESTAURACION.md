# Restauración

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de River son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


**PENDIENTE de verificación final:** el laboratorio continúa y el clon aislado conserva los controles de QA temporales. No se aplicó ninguna variante de River al checkout oficial.

Al reanudar el 28/10 se contrastaron contra el snapshot los hashes de `StreetSimulation.cs`, `StreetGame.cs`, `Assets/Scenes/Main.unity` y `StreetAutonomousCampaignUiTests.cs`: los cuatro coincidieron. Esto no constituye una verificación total de todos los archivos o del estado final; quedan pendientes la restauración del clon, comparación completa y estado Git final. El checkout tiene cambios locales preexistentes, incluidas reparaciones de tests ajenas a las variantes de River, que deben preservarse.

El harness usa un perfil simulado en memoria, comprueba ausencia de instancia Firebase y mantiene deshabilitado PlayerPrefs para el experimento. Esto documenta el aislamiento del harness, no certifica por sí solo el estado de todas las cuentas externas.
