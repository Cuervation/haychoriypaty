# Evidencia cruda de partidas

No hay JSON/XML/CSV de partidas porque el laboratorio no inició ninguna. Cero partidas iniciadas; este archivo no representa una victoria/derrota. Unity MCP registró una respuesta stale (19,745 ms); pings encolados sin respuesta; fallas “ping not answered”; después la sesión del plugin se desconectó al consultar ventanas. Logs/Editor.log (mtime 2026-10-29 01:53:23 -03) registra errores repetidos de WebSocket MCPForUnity: receive-loop/connection closed/keep-alive failed y cierre remoto sin handshake.

Diagnóstico independiente de solo lectura: causa probable es cierre abrupto del peer/canal MCP. Los datos no permiten atribuirlo con certeza al host, al servicio o a un cierre manual, y no muestran un fallo de gameplay. Siguiente paso seguro: que el host reconecte la sesión MCP existente; no se debe abrir un segundo endpoint ni reiniciar Unity. No se consultaron secretos, no se tocó configuración ni guardados, no se ejecutó una simulación sustituta.
