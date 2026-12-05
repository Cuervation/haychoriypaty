# Evidencia: origen y alcance

**Seguimiento de campo:** [reglas Firestore activas](firestore-activo-campo.txt) y [preflight de Android](android-preflight-campo.txt) y [APK instalado confirmado en Motorola](android-motorola-campo.txt). Alcance: [resultados del seguimiento](../campo-android.md).

| Archivo | Tipo | Qué acredita |
|---|---|---|
| [Camioneros en el Motorola](android-motorola-camioneros-live.txt), [contratación](motorola-camioneros-contrato.png), [derrota online](motorola-camioneros-derrota-online.png), [derrota offline](motorola-camioneros-derrota-offline.png) | Capturas físicas Android 1220×2712, reporte sanitizado | Repeticiones TD online y offline→reconexión en el cliente real. Incluye [cierre con reinicio offline](motorola-camioneros-derrota-reinicio.png) y [derrota 44/120](motorola-camioneros-derrota-44.png) con los dos roles. No acredita login nuevo ni inspección de backend. |
| [All Boys en el Motorola](android-motorola-all-boys-live.txt) + capturas de [120/200](motorola-all-boys-derrota.png), [191/200](motorola-all-boys-derrota-191.png) y [victoria](motorola-all-boys-victoria.png) | Android físico, captura de [mejoras](motorola-all-boys-muestra-cpu.png) y `top` | Tres intentos normales, victoria con cobro base y muestra por proceso; sin FPS atribuibles. |
| [Ranking real desde el Motorola](android-motorola-ranking-live.txt) | Observación online redaccionada | General, marcas normal/TD, estado vacío, marca local offline y reintento tras reconectar; no prueba posición propia fuera del Top. |
| [firestore-head.txt](firestore-head.txt), [motivo](firestore-head-motivo.txt) | Ensayo nuevo · Firestore Emulator 1.19.8 · proyecto demo loopback | El baseline `8953abe` rechazó los ocho resultados v2. Aceptó los ocho snapshots iniciales. No es una consulta de producción. |
| [firestore-local.txt](firestore-local.txt) | Ensayo nuevo · mismo emulador, proceso/DB nuevos | El archivo local preexistente aceptó los ocho finales y el reintento; los controles negativos definidos se rechazaron. Incluye Top/cursores de ranking sintéticos; no prueba Google real, ranking productivo, Unity ni dispositivo. |
| [unity-editmode-resumen.txt](unity-editmode-resumen.txt), [estrategias CSV](unity-editmode-estrategias.csv) | XML nuevo de Unity Test Runner, resumen y extracción de 150 casos | 462 PASS, 2 FAIL y 5 omitidas. El CSV son pruebas aisladas de dominio por ID, no una sesión de dispositivo. |
| [unity-dominio-campana.csv](unity-dominio-campana.csv), [marca final](unity-dominio-campana.csv.estado.txt) | Unity Editor, dominio ejecutado con diagnóstico independiente | 45 intentos terminados, tres políticas × 15 posiciones en orden; no es PlayMode, PlayerPrefs, Firebase ni un perfil encadenado. |
| [unity-playmode-2.txt](unity-playmode-2.txt) | XML nuevo | 6 PASS, 1 FAIL de 7. Incluye ventana de ocio probada en Redondos, conteos de La Renga, Huracán, stock, hub y cobro base. |
| [unity-playmode-1.txt](unity-playmode-1.txt) | XML nuevo, asserts y 36 líneas de subescenario | 5 PASS, 3 FAIL de 8. La tabla del subescenario TD no son 36 tests adicionales. |
| [Camioneros](actual-play-390x844-p03-id9-play.jpg), [La Renga](actual-play-390x844-p07-id13-play.jpg), [Los Redondos](actual-play-390x844-p11-id10-play.jpg), [Luján](actual-play-390x844-p15-id14-play.jpg) | Unity PlayMode Game View nuevo, 390×844, 0:25 simulado | Estado a 25 s con plantilla de QA; no teléfono ni victoria/partida completa. Originales en `Logs/Acceptance/QA-Responsive-2/protected`. |
| [Derrota La Renga](actual-play-la-renga-derrota.png) | Unity PlayMode Game View nuevo, 540×960 | Motivo de derrota, 23/440 pedidos y 0:37 del fixture. Original en `Logs/Acceptance/TowerDefenseReadyStations20261106/Level13`. |
| [Intro](actual-intro-finale-playmode-720x1280.png), [Barrio](actual-hub-playmode-720x1280.png), [Ajustes](actual-hub-settings-720x1280.png), [Insignias](actual-badges-playmode-720x1280.png), [Ranking](actual-ranking-playmode-720x1280.png) | Game View de fixture actual, 720×1280 | Caso de navegación del Barrio. Insignias sembradas; ranking no es lectura de una cuenta Google real. |
| [Stock Chicago](actual-play-chicago-falta-stock.jpg), [Huracán](actual-play-huracan-mesas-repuestas.jpg) | Game View de PlayMode actual | Feedback del bloqueo y estado posterior a 20 s del Huracán normal. No evaluaciones de teléfono. |
| [unity-sesion.txt](unity-sesion.txt) | Registro nuevo de MCP, interfaz y log de Unity | Entorno, intentos y límites. Incluye únicamente extractos de diagnóstico pertinentes. |
| [Ajustes 768×1024](historica-20261126-03-ajustes-768x1024.png), [Racing 768×1024](historica-20261126-09-nivel-jugando-768x1024.png) | Game View histórico del 26/11, ejemplos revisados directamente por UX | Composición de esos frames, no tamaño táctil o aceptación de la versión de hoy. |
| [La Renga 720×1280](historica-20261126-12-la-renga-720x1280.png), [Peregrinación 720×1280](historica-20261126-13-peregrinacion-720x1280.png) | Game View histórico del 26/11, ejemplos del corpus del proyecto | Contexto visual para futuros ensayos; no acredita balance, ausencia de colisión o navegación. |

Las cuatro capturas son bytes de `Logs/Acceptance/FullGame-20261126/<pantalla>/<resolución>.png` en el checkout activo. No corresponden a la edición de reglas ni a una sesión Android; no se modificó el material visual productivo.

## Replicar Firestore

Tomar la versión exacta del archivo objetivo. Para HEAD registrar SHA-256 `d203b716f854fc3d03dc3cccb091cc9bb82897e9e196b29380aeaca25c728c27`; para el arreglo local de este corte, `c84e5c541efe1007608c92acacc2f4be6772412285b04dbb10a70f33e7e185cd`. Usar Firestore Emulator 1.19.8 en dos procesos sucesivos, sin importar datos. Invocación del emulador: `java -Duser.language=en -Duser.country=US -jar <JAR> --host 127.0.0.1 --port <PUERTO> --rules <COPIA> --single_project_mode true --project_id demo-hcyp-release-audit`. Una vez listo: `python3 -I diagnostico-firestore.py <PUERTO> head` o `local` según la copia. El estado esperado del producto es aceptar los finales; el script en modo `head` espera un 403 para detectar si la reproducción del defecto histórico se conserva. Un `fixture_exit=0` en ese modo **no** convierte el defecto en PASS de producto.

La copia local preexistente del archivo descargado después del despliegue del 30/11 (`active-after.rules`) tiene el mismo SHA-256 que HEAD. Es verificación documental de aquel momento, no consulta nueva de reglas activas.

No usar credenciales, snapshots reales, Firebase de producción ni procesos de emulador ajenos.


## Replicar dominio Unity

Con el Editor correcto en EditMode sin Test Runner activo, compilar [diagnostico-campana.cs.txt](../diagnostico-campana.cs.txt) como el cuerpo estático de un método que retorna `object`. En este entorno, el CodeDOM del conector no admitió funciones locales de C#; se usó Roslyn de Unity (referencias `-r:` del response file Editor de Assembly-CSharp más `Library/ScriptAssemblies/Assembly-CSharp.dll`) y se cargó la DLL temporal **fuera de Assets** mediante el seam de ejecución del Editor. No se guardó ninguna escena. Solo escribe CSV/estado en `evidencia/` (renombrar evidencia previa antes de repetir). El callback ejecuta un escenario por update; esperar `COMPLETE` antes de otras pruebas. Una semilla por defecto serializada; la simulación normal usa stock inicial suficiente como fixture, no crea perfil ni valida capacidad de reunir ese saldo o stock en campaña.

Políticas: `baseline`, sin compras en ronda; `roles-first`, probar compra de un rol por segundo simulado (orden fijo), mejorar si no hay compra; `speed-first`, probar mejora primero, luego un rol en otro orden. Usan APIs legales de dominio, no inyectan dinero en ronda, no equivalen a decisiones humanas ni a estrategia optimizada por pedido. En TD usa geometría responsive del código a 540×960 sin insets. Los segundos son **del juego**, no tiempos CPU/GPU. En TD, `atendidos` es `ServedFans` (servidos y retirados); no `OrdersCompleted` (puede incluir clientes aún retirándose). `velocidad` es nivel de mejora, no multiplicador. `muestras_ocio_con_pendiente_TD` es la coexistencia de pendientes y al menos un trabajador quieto sin producto/animación en muestreos cercanos a 1 s; no asegura que ese trabajador fuera elegible, tuviera stock accesible o estuviera realmente libre según el estado interno.

**Reprueba focal 2026-12-01:** [seis fallos Unity reproducidos](unity-retest-focal.txt), de forma individual sin alterar los tests.

**Continuación:** [replay, revisión e aislamiento REST](firestore-cas-aislamiento.txt). Para reproducir sobre el mismo emulador local y reglas candidatas: `python3 -I diagnostico-firestore.py PUERTO local-cas`. No prueba el cliente.

**Segunda sesión Android:** [cobro sin red, Mercado y Ajustes](android-motorola-segunda-sesion.txt) · [pantalla de victoria base](motorola-all-boys-cobro-sin-red-previo.png).
