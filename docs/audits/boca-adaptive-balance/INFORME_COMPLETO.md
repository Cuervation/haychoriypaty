# Laboratorio adaptativo de balance — Boca Juniors

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de Boca son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


**Estado:** INCOMPLETO / BLOQUEADO antes de iniciar partidas reales.  
**Inicio:** 2026-10-29. **Checkout:** `/Users/celestino/HayChoriYPaty`, `codex/street-automation`, Unity 6000.6.3f1.  
**Regla de evidencia:** no se registran resultados de partido, simulaciones ni inferencias de cocina/entrega como hechos.

## Alcance e integridad

Se abrió este expediente en una carpeta nueva, sin tocar balance, escena ni scripts de gameplay. Antes de crearla se guardaron HEAD, rama, estado Git completo y hashes de archivos relevantes en [ESTADO_ORIGINAL.json](ESTADO_ORIGINAL.json). El checkout ya tenía cambios locales ajenos; el snapshot los conserva como punto de partida. La verificación de restauración al cierre está pendiente.

## Balance estático de Boca (LevelIndex 8)

Confirmado por lectura del código activo y revisión independiente de solo lectura:

| Producto ID | Chori 0 | Paty 1 | Bondiola 2 | Vacío 3 | Coca 4 | Fernet 5 | Cerveza 6 | Total |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Cuota | 275 | 195 | 120 | 110 | 225 | 100 | 125 | 1150 |

Duración 300 s; caja $250; un Parrillero normal inicial; cero Mozos y Premium gratuitos; velocidad ×1.00. Costos base de primera contratación: Parrillero $55, Cocacolero $55, Premium $70, Fernetero $65, Mozo $65; multiplicador de velocidad ×13.50. `Main.unity` serializa 300 s para Boca pero no serializa `levelBalances`; el `levelGoals` legacy de 161 no representa sus objetivos efectivos. Fuentes: `StreetSimulation.cs` y `Main.unity`; ver hashes en el snapshot.

## Referencia histórica

La auditoría del 2026-10-21 registró 0/25 victorias. Su mejor partida completa (intento 23) entregó [196,174,110,105,187,97,125] contra [275,195,120,110,225,100,125], faltando 156 productos en total; terminó con $659 y velocidad comprada seis veces. Es una referencia histórica, no una medición de esta configuración de inicio y no demuestra si los faltantes de Chori/Coca fueron por producción o entrega. La tabla antigua sólo registra stock final, no traza toda la cadena.

## Estado Unity y pruebas

**NOT_RUN:** no se inició ninguna de las 20 partidas ni una suite. El Editor reportado por Unity MCP estaba en `Main.unity`, en Edit Mode y sin compilación activa en la última lectura, pero esa lectura ya venía marcada obsoleta. Con telemetría habilitada, los pings quedaron encolados sin respuesta; `editor_state`/`read_console` devolvieron “ping not answered”, y la última consulta de ventanas informó “plugin session … disconnected while awaiting command_result”. El log local del proyecto (mtime 01:53 -03) registra repetidos errores de recepción, cierre de conexión y keep-alive de WebSocket MCPForUnity. Diagnóstico independiente de solo lectura: la evidencia apunta a cierre abrupto del peer/canal MCP, pero no distingue si se originó en host, servicio o transporte; no hay evidencia de un fallo de gameplay ni del proyecto.

Se hicieron tres intentos acotados de recuperación de telemetría, cada uno seguido por lectura de estado. El paso seguro disponible es que el host reconecte la sesión MCP existente. No se reinició ni cerró Unity; no se lanzó un segundo Editor ni batchmode porque no se pudo verificar que la instancia existente estuviera cerrada. No se usó una simulación para sustituir PlayMode. La evidencia completa de conexión está en `runs/README.md`.

## Protocolo pendiente

El laboratorio debe reanudarse con Unity respondiendo antes de preregistrar A1. Después completar A–E exactamente con la tarea adjunta, guardar cada intento antes de pasar al siguiente, y sólo luego iniciar variantes adaptativas. No concluir cuello de botella ni recomendar cambios hasta tener telemetría real. Limite 200 partidas; detener tras 3 victorias consecutivas reales con la misma configuración/estrategia y semillas predeclaradas, o documentar NO CONVERGIÓ.

## Resultados actuales

0 partidas iniciadas; 0 victorias; 0 derrotas; ninguna variante ejecutada; cuello de botella no determinado. No se modificó gameplay oficial, no se generó APK, no se instaló ni se hizo commit/push.
