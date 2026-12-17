# Restauración del estado de juego

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de Boca son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


## Estado de esta etapa
- No se modificaron scripts, escena, balance, precios, tiempos, guardados, stock ni Firebase para Boca.
- No se aplicó ninguna variante ni se inició PlayMode.
- No hubo cambios que revertir por este laboratorio.
- No se hizo `git reset`, `git clean`, APK, instalación, commit o push.

## Comprobación pendiente
Al completar el laboratorio comparar los hashes y el estado Git con `ESTADO_ORIGINAL.json`, ignorando sólo los artefactos de esta carpeta de auditoría. Verificar especialmente `StreetSimulation.cs`, `Main.unity`, configuración de Boca y los diez niveles restantes. No declarar restauración completada hasta efectuar esa comparación tras la última partida.
