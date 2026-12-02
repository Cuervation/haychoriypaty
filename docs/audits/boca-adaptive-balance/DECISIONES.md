# Decisiones del laboratorio Boca

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de Boca son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


## BOC-D00 — Capturar el estado efectivo antes del laboratorio
- **Momento:** 2026-10-29, antes de cualquier partida.
- **Evidencia:** LevelIndex 8 lee cuotas [275,195,120,110,225,100,125], 300 s, $250, un Parrillero, sin Mozo/Premium, ×1.00; Main no serializa levelBalances y mantiene 300 s en la ranura Boca.
- **Problema:** evitar basar el experimento en el objetivo legacy 161 o en documentación anterior.
- **Hipótesis:** snapshot de fuente/escena y Git permite comparar y restaurar sin pisar trabajo local.
- **Alternativas:** asumir los valores del pedido sin verificar; modificar Main para serializarlos.
- **Elección:** solo snapshot y lectura; no cambiar gameplay ni serialización.
- **Predicción:** configuración Boca efectiva coincide con solicitud.
- **Resultado:** PASS estático, NOT_RUN runtime.
- **Limitaciones:** el Editor no estuvo disponible para inspección runtime.
- **Siguiente:** preregistrar A1 antes de iniciar cuando el Editor esté operativo.

## BOC-D01 — No reportar partidas sin Unity PlayMode
- **Evidencia:** tres pings MCP no obtuvieron respuesta útil; el estado quedó obsoleto y luego la sesión del plugin se desconectó. Lectura independiente del log confirma cierres abruptos del peer/canal WebSocket y fallos keep-alive, sin prueba de error de gameplay.
- **Problema:** ninguna forma válida de verificar pedidos, cocina, entrega y ventas reales.
- **Hipótesis:** iniciar/reintentar tests ahora puede dejar un resultado ambiguo o duplicar un editor.
- **Alternativas:** fabricar resultados con un simulador, ejecutar otro Unity sin comprobar el proceso existente, reiniciar/cerrar el Editor.
- **Elección:** no iniciar partidas ni un segundo proceso; preservar los datos y documentar bloqueo.
- **Resultado esperado:** no inventar ni afectar guardados/otros experimentos.
- **Resultado real:** 0 juegos iniciados; no hubo cambios de gameplay.
- **Siguiente:** que el host reconecte la sesión Unity MCP existente de forma segura antes de seguir.
