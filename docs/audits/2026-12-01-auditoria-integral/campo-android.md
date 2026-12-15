# Seguimiento de campo — Android físico y campaña con jugadores

**Corte:** 2026-12-01, ART · **Dictamen:** todavía no recomendar publicación. Este seguimiento no cambia código, reglas ni configuración persistente. Los intentos legítimos actualizan el progreso visible de la sesión que el operador delegó. El [informe inicial](README.md) conserva los resultados de su fecha: la verificación de reglas de abajo es nueva.

## Seguimiento 18:27 ART — Los Redondos como Bonus Track

**Criterio vigente:** por aclaración del usuario, los TD están para sumar bonus. Las menciones anteriores a «victoria TD pendiente» no son un requisito de aceptación: importa que el cierre puntúe correctamente, que un resultado peor no reemplace la mejor marca y que no se exija ganar un bonus para seguir la campaña.

| ID | Criterio | Estado | Evidencia |
|---|---|---|---|
| CAMPO-08A | Final natural de Los Redondos y conservación de la mejor marca tras una ronda inferior. | PASS | [Ronda 32/560 a 1:17](evidencia/motorola-redondos-bonus-32-560.jpg); el ranking mantuvo 333 / 05:43.030. |
| CAMPO-08B | Misma marca después de cerrar y reabrir el juego. | PASS | [Registro físico](evidencia/android-motorola-redondos-bonus.txt): proceso distinto y marca intacta en el Top y en la fila propia; una sola cuenta y un Motorola, sin reinstalar. |
| CAMPO-08C | Volver a niveles tras el bonus sin perder acceso al siguiente nivel antes disponible. | PASS | Volvió al selector y San Lorenzo seguía disponible. |
| CAMPO-08D | Pasar por el bonus sin ganar cuando el nivel siguiente aún está bloqueado. | NOT_RUN | La cuenta del Motorola ya tenía disponible San Lorenzo; sigue sin verificarse físicamente con sucesora bloqueada. [La auditoría de Unity del 2/12](unity-autonomo-2026-12-02.md#1-avance-tras-bonus-track--fail-bloqueo-reproducido) sí reprodujo el bloqueo de progreso en tres guardados aislados. |

APK de esta tanda: **0.2.83/85**, SHA-256 **d9632db3…**, coincide con `Builds/HayChoriYPaty.apk`; no es la APK `f38d115` de las pruebas anteriores. No se consultaron recibos del servidor.

## Resultados de este corte

| ID | Criterio | Estado | Evidencia |
|---|---|---|---|
| CAMPO-01 | Verificar que las reglas activas son exactamente las que aceptaron los ocho finales TD v2 en el emulador. | PASS | [Lectura remota de solo lectura y hashes](evidencia/firestore-activo-campo.txt) · [resultados originales del emulador](evidencia/firestore-local.txt). No se desplegó nada ni se consultaron datos de jugadores. |
| CAMPO-02 | Verificar integridad, firma e identidad del APK candidato local f38d115. | PASS | [ZIP, hash, firma y versión](evidencia/android-preflight-campo.txt). El artefacto verificado no acredita firma final de publicación; el instalado se comprobó aparte en CAMPO-03A. |
| CAMPO-03A | Android físico detectado e identidad del APK instalado verificada. | PASS | [Motorola, build y hash verificados por ADB](evidencia/android-motorola-campo.txt), APK idéntico al candidato f38d115. Supera el preflight anterior de 0 dispositivos. |
| CAMPO-03B | Cuenta de QA lista y juego abierto en el Barrio. | BLOCKED | La sesión existente estaba activa y sincronizada; el operador delegó usarla para las pruebas focales. Sigue sin identificarse una cuenta nueva dedicada a QA. No hacer logout ni probar aislamiento en ese perfil. |
| CAMPO-04A | Cierre y sincronización visible de una derrota Tower Defense v2 online en el cliente real. | PASS | [Camioneros: derrota 1/120 a 0:49, retorno sincronizado, +3 ventas de Chori](evidencia/android-motorola-camioneros-live.txt). Repetición en la sesión existente; sin leer backend de jugadores. |
| CAMPO-04B | Cerrar Tower Defense offline y comprobar sincronización al reconectar, sin doble contabilización visible. | PASS | [Camioneros offline](evidencia/android-motorola-camioneros-live.txt): derrota a 0:49, 3/120; Insignias pasó de «Sin conexión · progreso pendiente» a «Sincronizado con Firebase». +20 ventas de Chori sin duplicación visible posterior. Red original restaurada. |
| CAMPO-04C | Autenticación nueva, logout, aislamiento de cuentas y recuperación de un incidente previo. | NOT_RUN | Se operó la sesión ya abierta, sin cambiar identidad. Aislamiento y reproducción de incidencia previa requieren perfiles de QA designados. |
| CAMPO-04D | Cerrar TD offline, detener el proceso con progreso pendiente, reabrir sin red y reconciliar al volver la conexión. | PASS | [Camioneros, reinicio y reconexión](evidencia/android-motorola-camioneros-live.txt): proceso nuevo, «Sincronizado con Firebase» y +20 Chori sin pérdida o duplicación visible. No equivale a contar recibos del backend. |
| CAMPO-04E | Iniciar, usar mejoras y regresar al selector tras fin de una partida normal en Android. | PASS | All Boys: [120/200](evidencia/motorola-all-boys-derrota.png), [191/200](evidencia/motorola-all-boys-derrota-191.png) y [victoria 200/200 a 0:33](evidencia/motorola-all-boys-victoria.png) en tres intentos legales. Toque en cobro base y regreso al selector. El [registro](evidencia/android-motorola-all-boys-live.txt) distingue pantalla visible de conciliación backend. |
| CAMPO-04F | Abrir el ranking real general y por cancha, mostrar marca propia y estado vacío. | PASS | [Lectura física online](evidencia/android-motorola-ranking-live.txt): Top general, All Boys 01:27.759, Chicago sin marca y Camioneros pasó de 3 / 00:49.960 a 44 / 02:14.740 después de la partida siguiente. La sesión estaba dentro del Top; no prueba cursor fuera del Top. |
| CAMPO-04G | Ejercitar ambos roles TD con economía legítima y documentar la causa visible al terminar. | PASS | Camioneros: [tres Parrilleros + tres Cocacoleros](evidencia/motorola-camioneros-equipos-completos.png), [derrota 44/120 a 2:14](evidencia/motorola-camioneros-derrota-44.png). No se certifica victoria ni se atribuye la causa interna del escape. |
| CAMPO-04H | Reabrir ranking de Camioneros sin red, conservar la marca local y recuperar el Top mediante Reintentar. | PASS | [Ranking online/offline](evidencia/android-motorola-ranking-live.txt): sin red se conservó 44 / 02:14.740; el Top no estuvo disponible. Tras restaurar la red, el botón Reintentar volvió a cargarlo. No se comprobó refresco automático más allá de la espera observada. |
| CAMPO-04I | Cobrar victoria normal sin red y reconciliar el progreso visible al volver. | PASS | [All Boys, segunda sesión](evidencia/android-motorola-segunda-sesion.txt): 200/200, 0:34, cobro base de $1.410 pulsado sin red, +200 Chori sin duplicación visible. No verifica el instante exacto de fin de ronda ni recibo/saldo en servidor. |
| CAMPO-04J | Visitar Ingredientes, Permisos, Extras y probar el control de música del Barrio. | PASS | [Segunda sesión](evidencia/android-motorola-segunda-sesion.txt): replay sin stock obligatorio, permisos cubiertos, tickets legibles y bloqueo de canje sin preparar Racing. El estado de música conservó el cambio al reabrir Ajustes y se restituyó. Sin compras/canje ni prueba acústica. |
| CAMPO-04K | Mantener una partida TD al ir a segundo plano y volver. | PASS | Luján: [antes](evidencia/motorola-lujan-antes-segundo-plano.png) y [después](evidencia/motorola-lujan-regreso-segundo-plano.png), mismo proceso, reloj 2:43→2:53 y dotación conservada. Final [179/440 a 4:45](evidencia/motorola-lujan-derrota-179.png) frente a 3/440 de la primera ronda. No acredita pausa dentro del juego ni victoria. |
| CAMPO-04L | Abrir y terminar una oleada física de Los Redondos con al menos una contratación real. | PASS | [Derrota](evidencia/motorola-redondos-derrota-24.png) 24/440 a 0:54, Cocacolero contratado con caja de ronda. PASS del escenario, no de victoria/balance. |
| CAMPO-04M | Abrir y documentar el final de La Renga en una partida propia. | PASS | [Derrota](evidencia/motorola-la-renga-derrota-136.png) a 2:32 con 136/440; se usaron tres roles con caja de ronda. Con los casos anteriores, ya hay un cierre físico observado para los cuatro TD, todos derrotas. |
| CAMPO-05 | Campaña encadenada 15/15 con jugadores, sin fixtures ni ayudas; documentar gates que no atraviesen. | BLOCKED | Dispositivo disponible; falta sesión autorizada con participantes y una cuenta de QA. Simulaciones del informe inicial no cuentan. |
| CAMPO-06A | Exposición semántica de controles del selector a servicios Android. | FAIL | UI Automator: 7 nodos del paquete, solo contenedores y SurfaceView, 0 controles clicables, 0 textos y 0 descripciones. Los controles visuales sí respondieron por toque. La misma ausencia de controles se observó en Permisos y Extras. |
| CAMPO-06B | TalkBack real, tamaño de objetivos en dp, insets, texto ampliado y otros modos de navegación. | NOT_RUN | El árbol no equivale a operar con TalkBack; no se cambiaron ajustes del dispositivo. |
| CAMPO-07A | Muestras físicas de CPU del proceso, PSS y estado térmico durante una partida normal y una oleada TD. | PASS | [All Boys en el Motorola](evidencia/android-motorola-all-boys-live.txt): 11 intervalos en ~55 s, mediana 148% de un núcleo lógico; PSS 1.098.065→1.113.815 kB. Teléfono conectado por USB, estado térmico 2 al inicio/final. [Segunda muestra, Luján TD](evidencia/android-motorola-segunda-sesion.txt): mediana 165,5% de un núcleo (8 intervalos), PSS 1.145.466→1.145.286 kB, térmico 0. |
| CAMPO-07B | FPS/jank atribuible al juego, perfil por hilo/GPU/GC, batería y tres gamas. | NOT_RUN | La traza Perfetto de 35 s no identificó la superficie de Unity y SurfaceFlinger no dio muestras atribuibles. Las mediciones parciales no reemplazan el [perfil sostenido](performance.md). |

**Cambio clave:** SHA-256 activo `c84e5c541efe1007608c92acacc2f4be6772412285b04dbb10a70f33e7e185cd` coincide exactamente con el archivo local que pasó el emulador, no con HEAD. Esto cierra la pregunta sobre qué versión está activa **en el momento de la lectura**. No demuestra cuándo cambió, ni si un outbox ya trabado se recupera. En el Motorola pasaron una derrota online, otra offline con reconexión y una tercera offline con reinicio del proceso antes de reconectar (CAMPO-04A/B/D). No se contaron recibos del servidor ni se probó una victoria TD en la APK. No provocar fallos en una cuenta personal ni borrar progreso como solución.

### Brechas antes de recomendar publicación

- **Campaña 15/15:** partida nueva sin accesos inyectados, con jugadores y registro de comprensión, bloqueos, victorias y reintentos. Priorizar Camioneros y la victoria física de los TD; no confundir simulación y partida real.
- **Cuenta y sincronización:** alta/login, logout, cambio y aislamiento con perfiles de QA; posición fuera del Top, otra instalación y reconciliación autorizada para comprobar recibos y conflictos. Pendiente certificar el final completo de victoria sin red (el cobro offline ya se reprodujo) y un caso genuino de recuperación de un pendiente anterior.
- **Accesibilidad:** reproducir la falta de controles semánticos con TalkBack y medir objetivos/insets y texto ampliado. No es suficiente que se puedan pulsar con la vista.
- **Rendimiento:** traza que identifique la superficie Unity bajo carga, perfil por subsistema, comparativa en tres gamas y autonomía sin USB. Sin notas comerciales globales.
- **QA:** cuatro pruebas con fallos de montaje/sincronización se corrigieron y volvieron a pasar ([4/4 en Unity](evidencia/unity-retest-cuatro-corregidos.txt)). Después pasaron los [dos casos restantes](evidencia/unity-retest-racing-la-renga.txt): Racing conserva la derrota de capacidad sin alterar cuotas y La Renga valida los cobros de su guion actual. Sigue pendiente el balance con jugadores.

En ambos bloques se restauró la configuración de red inicial; el segundo incluyó una victoria normal y cierres físicos de Luján, Los Redondos y La Renga.

## Continuación sin dispositivo conectado

ADB respondió sin dispositivos. Se avanzó con un [ensayo adicional de recibos e aislamiento](evidencia/firestore-cas-aislamiento.txt) en Firestore Emulator 1.19.8 y reglas locales `c84e5c54…`. El primer cierre quedó intacto ante reenvío del mismo commit, una rama con la misma revisión y reutilización del recibo. Ninguna de las operaciones rechazadas dejó documentos parciales. Un segundo UID no pudo leer el estado, el recibo ni el match del primero, y una operación con la nueva revisión sí avanzó. **PASS en emulador solamente:** quedan el SDK, un ACK interrumpido en el cliente, Google real y el conflicto de dos teléfonos.

### Preparación para una sola orden de cierre

| Preparar antes de empezar | Qué se puede ejecutar luego sin pedir permiso caso por caso |
|---|---|
| Motorola y, si están disponibles, otros Android que cubran gama baja/media/alta. ADB autorizado y una ventana en que se puedan desbloquear. | Preflight, smoke físico, recorridos, perfil sostenido CPU/GPU/frames/GC y estrés. Autonomía sin USB. Si falta una gama, se mide la disponible y se declara el hueco. |
| Dos cuentas Google de QA, una sin progreso, y acceso a dos dispositivos para el conflicto offline. La persona introduce el acceso; no se comparten contraseñas. | Login, logout, cambio y aislamiento, victorias/derrotas online y offline, recuperación y ranking fuera del Top. Si se requiere comparar recibos reales, solo lectura autorizada de datos QA; si no, limitar a lo visible en cliente. |
| Jugadores nuevos y alguien con experiencia. Cada onboarding necesita progreso inicial independiente. | Guiar el protocolo sin darles estrategia, registrar evidencia y hacer seguimiento de las 15 posiciones. Correr diagnósticos en paralelo para reservas, rutas y ociosidad, sin sustituir a los participantes. |
| Permiso acotado en equipos QA para cortes de red, cierre de la app, TalkBack y ajustes temporales; autorización específica si se necesita instalar el build de diagnóstico. | Accesibilidad física, recuperación y mediciones. Restaurar ajustes; nunca borrar saves, tocar cuentas personales ni desplegar. |

Con esos insumos se reutilizan todos los PASS comparables, se diagnostican los seis fallos sin corregir producto en esta etapa y se termina la matriz con PASS/FAIL/BLOCKED/NOT_RUN y notas solo donde haya evidencia. No tener un caso histórico de progreso pendiente preservado no impide ejecutar el resto; se lo marca no probado.

## Reprueba focal de Unity y diagnóstico

Se repitieron individualmente los seis casos que fallaron en el corte inicial: **2/2 EditMode y 4/4 PlayMode volvieron a fallar** ([XML resumido](evidencia/unity-retest-focal.txt)). El [triaje actualizado](evidencia/unity-triaje-seis-casos.md) cruza aserciones, código vigente, controles anteriores y dos sondas ejecutadas fuera del Editor. No se cambiaron pruebas ni código de juego.

- **Luján:** reflexión incorrecta para `PostPosition`; el rojo no mide la geometría de espera.
- **All Boys y Racing (smokes):** ambos leen el destino antes de sincronizarse con la persiana. Queda ejecutar los smokes con la espera correcta; el de inicio también necesita esperar la pizarra antes de verificar `Playing`.
- **Camioneros:** el test no prepara permisos de ID9 ni antecedente de victoria; la ruta vigente abre Permisos, no intenta guardar el inicio que la prueba quiere rechazar.
- **Racing (capacidad):** se reprodujo la derrota 173/175 de Coca con semilla 501. Otro caso aislado ganó: es riesgo de balance de esa trayectoria, no imposibilidad del nivel.
- **La Renga:** ambas derrotas y ausencia de solape en los chequeos se mantienen; cambiaron los conteos respecto del patrón del 28/11 previo a la atención concurrente. No actualizar el patrón sin verificar invariantes y aceptar el cambio.

**Seguimiento:** [4/4 PASS de montaje](evidencia/unity-retest-cuatro-corregidos.txt) y [2/2 PASS de Racing y La Renga](evidencia/unity-retest-racing-la-renga.txt) en tandas focales separadas. Los casos ya distinguen una derrota válida de un test fallido. No se agregan notas ni se certifican el balance o la publicación.

## Secuencia de ejecución al conectar el teléfono

1. Confirmar un dispositivo ADB estado `device`, modelo, Android, densidad, viewport, navegación y refresco. Verificar paquete y SHA-256 de la APK instalada: dos APK del proyecto comparten versión `0.2.83`/código `85`; si no coincide, etiquetar con su hash real, sin instalar otra automáticamente.
2. La persona abre e inicia sesión en Android con cuenta destinada a QA; no compartir credenciales ni registrar el selector de cuentas. Solo usar perfiles autorizados para intentos que vayan a sincronizarse. Separar una cuenta nueva para la campaña de una cuenta que posea un resultado pendiente, **si existe** y se autoriza probarlo. No reutilizar ni restablecer progreso personal.
3. **Cuenta online y reinicio:** comprobar transición a cuenta activa, salir por la interfaz y volver con el mismo usuario. Comparar progreso y saldo visibles antes/después. Probar otro perfil de QA si está disponible y comprobar que no herede el primero. No grabar correo, UID, tokens ni datos personales.
4. **Cierre offline → reconexión:** con sesión QA ya abierta y guardado inicial confirmado, la persona corta la conexión del dispositivo y termina un intento normal. Registrar estado pendiente, resultado y saldo; reabrir la aplicación si está dentro de la sesión acordada. Restablecer conexión; esperar un estado explícito sincronizado y verificar que resultado/saldo persisten sin duplicarse tras otra reapertura. Repetir con un TD (primero Camioneros); anotar victoria, derrota, abandono y si la posición en ranking cambia como se esperaba. Si no se puede comprobar exactamente una escritura desde evidencia autorizada, limitar la conclusión a lo observado en UI. Un login inicial sin red es otro caso y no prueba el outbox.
5. **Outbox anterior:** si hay un caso QA documentado que quedó pendiente antes de la corrección, abrir la misma cuenta y observar recuperación natural; no forzar reenvíos, no duplicar un intento ni limpiar caché/datos. Si no hay caso preservado, registrar NOT_RUN para recuperación de incidentes históricos aunque el caso offline nuevo pase.

### Campaña de jugadores

Registrar un seudónimo por participante, si era su primera sesión y si recibió ayuda. Empezar con perfil QA nuevo, sin instrucciones de estrategia. Pedir que explique objetivo y qué hace el primer trabajador después de intentarlo. Después, jugar la campaña sin créditos, accesos ni tickets inyectados. Registrar todos los intentos, compras determinantes, tiempo, resultado, avance y verbalización de qué cambiaría; si un bloqueo impide el siguiente nivel, registrar ese nivel como no alcanzado y no contarlo como prueba. Priorizar nuevas sesiones para Camioneros (posición 3) y Argentinos (posición 5), pero conservar seguimiento de las 15 posiciones. Una llegada 15/15 demuestra factibilidad para esa persona/build, no ganabilidad universal.

### Accesibilidad

Primera pasada normal y luego con los modos que la persona acepte probar: gestos/tres botones, recorte físico, tamaño de texto ampliado y TalkBack. Tareas mínimas: llegar a selector, explicar cuota/oleada, encontrar el precio, contratar el rol pedido y volver desde una derrota. Registrar tamaño táctil **en dp** (no confundir los píxeles del arte con el área que realmente acepta toque), legibilidad, foco, nombre anunciado y alternativa a color/sonido. Tomar como objetivo de diseño de Android **48×48 dp** para áreas táctiles; verificar si un control útil se puede alcanzar con TalkBack y completar la tarea sin ayuda. No inferir compatibilidad por ver texto en pantalla. [Accesibilidad móvil, Android Developers](https://developer.android.com/design/ui/mobile/guides/foundations/accessibility).

### Rendimiento

Empezar por un dispositivo y dejar explícito el modelo; usar el [protocolo de rendimiento](performance.md) para ampliar a tres gamas. Por muestra: anotar build/hash, estado de carga/térmico, si estaba enchufado, modo de navegación, tamaño/refresco y escenario. Medir primero Barrio y un TD, luego ampliar. Usar PSS por proceso con `dumpsys meminfo com.haychoriypaty.game` antes y después, sin muestrear dumpsys en medio de una ventana de frame pacing si puede perturbarla. Para frames buscar una traza que identifique realmente la superficie del juego y sus presentaciones; si FrameTimeline solo muestra UI del sistema o no observa el SurfaceView, marcar métricas de juego NOT_RUN, no calcular FPS con esos eventos ni con `gfxinfo` sin atribución. Medir batería sostenida sin USB cargando ni inferir energía desde CPU. No asumir que una APK no-Development entrega contadores Unity internos (CPU/GPU/GC). [Dumpsys, Android Developers](https://developer.android.com/tools/dumpsys) · [FrameTimeline, Perfetto](https://perfetto.dev/docs/data-sources/frametimeline).

## Registro

Usar [plantilla CSV](campo-registro.csv) como lista de casos inicial, duplicando filas por intento y participante. Estado de expediente distinto al resultado del jugador: una derrota reproducible y comprensible puede satisfacer un criterio de QA; no equivale a aprobar la ganabilidad o la diversión. Guardar solo datos autorizados y capturas redaccionales en el expediente; los logs brutos o con identificadores, fuera del repositorio. Mantener la [rúbrica de puntuación](matriz.md#rúbrica-0100-propuesta); no asignar nota comercial con el preflight.
