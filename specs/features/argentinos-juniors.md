# Argentinos Juniors / La Paternal

## Objetivo

Agregar Argentinos Juniors como nivel normal de campaña, con las fotos aportadas por el usuario como referencia para el mural y el vestuario de hinchas, conservando la presentación, el loop y los sprites 2D del juego. Las camisetas deben representar los cinco estilos enviados: roja con dos líneas blancas paralelas, roja jaspeada, blanca con línea roja, roja con banda diagonal blanca y marfil con hombros/mangas rojos. Cada hincha conserva el mismo uniforme en sus poses normales y de trifulca; no añadir sponsors ni letras. El escudo del club se usa solo desde la imagen oficial aportada por el usuario, sin crear una versión independiente.

## Contrato de campaña y balance

> **Mural (2026-12-10, a pedido):** `street-mural-argentinos-master-v1.png` se reemplazó por el mural «GLORIA ETERNA / La Paternal» (1774×887, RGB; mismo GUID y ajustes de importación) y el nivel lo dibuja como San Lorenzo: **entero**, desde el borde superior (`muralFitWhole`), sin recortar, con el HUD por encima y los hinchas por delante; sin cielo ni fondo propio detrás. La tarjeta del selector y la escena del Mercado usan el mismo recurso. Verificado solo por tests; falta mirarlo en pantalla.

> **Balance vigente (2026-12-11, a pedido):** 180 s, catálogo `0,1,4,6` (Chori, Paty, Coca, Cerveza), metas 190/140/160/155, velocidad desde $15 con la curva de contratación, sin Bondiola, Vacío ni Fernet, **cocina pasiva** (a pedido: «como Vélez más la cerveza, sin que los parrileros cocinen»: sin cocineros activos, Mozo ni tickets de trabajadores; plantel inicial **1 Parrillero, 1 Cocacolero y caja $10**, según el ajuste del 2026-12-10). Cualquier meta, duración o catálogo distinto más abajo es histórico; la fuente es [BALANCE_ACTUAL_NIVELES.md](../../docs/BALANCE_ACTUAL_NIVELES.md).

> **Supersedido el 2026-12-14 (a pedido):** Argentinos ya no es excepción; como en todos los niveles, cada mejora suma **+6 %** a la cocción del Parrillero (máximo ×1,54) y **+10 %** a su caminata y entrega y a todo lo del Cocacolero (máximo ×1,90). Ver [la tabla de balance](../../docs/BALANCE_ACTUAL_NIVELES.md). Los precios de velocidad de abajo no cambian.
>
> **Velocidad uniforme (2026-12-11, histórico):** Parrillero y Cocacolero arrancan en ×1,00 y cada mejora suma 0,10 al multiplicador de preparación, caminata, retiro y entrega de su rol; máximo ×1,90. Antes los sándwiches subían 0,06 por paso. No cambia el plantel ni los factores de otros niveles. Las duraciones y cuotas legadas de Argentinos se normalizan al serializar o cargar Main.

> **Precio de velocidad (2026-12-11):** la primera mejora queda en $15 (base compartida $5 × 3). Las siguientes usan los mismos factores de las contrataciones, sobre $15 y redondeando hacia arriba a múltiplos de $5: $15 / $40 / $75 / $135 / $210 / $300 / $405 / $525 / $660. Costo, tope y efecto de los demás niveles no cambian.

> **Contratación en Android (2026-12-11):** la primera contratación paga de Parrillero y Cocacolero cuesta **$50** por rol; el plantel inicial conserva un Parrillero y un Cocacolero gratis. La escena antigua podía empaquetar $70/$70 aunque el código ya tuviera $50/$50. El balance corrige esa pareja legada del ID12 al serializar y cargar la escena, sin alterar otras filas ni la curva de contrataciones.

- ID estable **12**, posición visible **5**, entre Vélez y Ferro. Orden visible: `0,1,9,2,12,3,11,10,4,5,6,7,8`. No se renumera ningún ID.
- El selector existente lo lista como **Argentinos Juniors / La Paternal**, quinta tarjeta y inicialmente bloqueada.
- Su balance tradicional se originó en el antiguo Los Redondos. Desde 2026-11-19 se calibra solo su vector de metas para la quinta posición: siguen siendo siete cuotas obligatorias, con el mismo reloj, caja, equipo inicial, costos y cocina. Los valores vigentes están en [la tabla maestra](../../docs/BALANCE_ACTUAL_NIVELES.md); no duplicar aquí cifras de metas/caja/tiers. No copiar la modalidad Tower Defense de Camioneros ni el Bonus Track de Huracán.
- Ganar Vélez ID2 habilita ID12; ganar ID12 habilita Ferro ID3. SaveData v7 conserva desbloqueos por ID y migra los flags antiguos sin otorgar accesos nuevos por posición.
- Migración SaveData v5→v6 solo concede el flag si hay evidencia de una victoria ID10 en estadísticas o un match terminal pendiente; `unlockedLevel == 10` por sí solo solo acredita acceso a Los Redondos. Preservar prefijos existentes de estadísticas y watermarks de Mercado.
- Partidos/estadísticas de ID12 se guardan en su slot independiente. Firestore local permite resultado `level == 12` y rechaza `level > 12`; `unlockedLevel` remoto sigue limitado a10.
- Mural y hinchas tienen recursos dedicados; las camisetas de Huracán/Camioneros/otros clubes no deben reutilizarse como sprites de Argentinos. Los sprites de hinchas integran los cinco patrones de camiseta aportados, sin sponsors ni letras agregadas. No crear un escudo independiente.
- El escudo oficial aportado por el usuario se asigna a Argentinos ID12. Huracán ID11 también tiene su propio escudo oficial aportado por el usuario; cada recurso se enruta por ID y no se intercambian.

## Vereda bajo el mural — 2026-12-01

Durante el partido de Argentinos Juniors (ID12), una sola franja de **24 unidades lógicas** va pegada al borde inferior del mural y detrás de los hinchas. Comparte el recorte y el encuadre de la vereda actual del Tower Defense de Los Redondos (filas de referencia 150–180 del fondo base, escaladas a la textura importada). No se mueve el mural, la fila, el mostrador ni la calle; la pantalla del Mercado queda intacta.

**Validación:** comprobación estática del recorte y la separación del mostrador a 540×960, 610×1356 y 768×1024, y compilación C# de runtime y EditMode: **PASS**. Ejecución de `ArgentinosFarSidewalkCopiesTheTowerDefenseStripAndStaysAboveTheCounter` y revisión de una nueva captura Game View: **BLOCKED**, sin acceso al Editor abierto desde esta sesión.

## Aceptación

**Ajuste del 2026-12-11:** 20 casos EditMode aprobados: 180 s y cuotas actualizadas, migración del balance serializado, nueve mejoras de velocidad iguales para ambos roles en Argentinos, control de Vélez sin cambios y precios de permisos para la campaña. Verificación de APK y partida Android: **NOT_RUN**.

| Criterio | Evidencia | Estado |
|---|---|---|
| Orden de campaña, nombre/ID y siguiente nivel ID10→ID12; ID12 terminal | EditMode `StreetBonusTrackTests` y `StreetTicketsTests` | PASS — job `9f35be2dd95e4a2ba473fb19a6699a2e` |
| Copia original de configuración ID10 antes del cambio a Defense | EditMode `StreetSimulationTests` | PASS histórico — job `9f35be2dd95e4a2ba473fb19a6699a2e`; las metas actuales de ID12 lo sustituyen |
| Migración v5 preserva el frontier y solo desbloquea ID12 ante evidencia de victoria ID10 | EditMode `StreetBonusTrackTests` | PASS — job `9f35be2dd95e4a2ba473fb19a6699a2e` |
| Guardado de stats y watermarks de Mercado no colisiona con ID11; local repo acepta v6 | EditMode de estadísticas, Mercado, tickets y snapshots | PASS — job `9f35be2dd95e4a2ba473fb19a6699a2e` |
| Tema, mural y nuevos atlases v2 se cargan desde recursos propios; selector muestra la última tarjeta | EditMode de arte, tema, atlas y selector | BLOCKED — Unity importó las dos texturas, pero el bridge se desconectó antes de ejecutar el job EditMode |
| Los cinco patrones de camiseta aportados aparecen integrados en los hinchas y cada par de poses mantiene uniforme coherente entre normal y trifulca | Inspección visual directa de ambos atlases v2 | PASS — asset review; no equivale a captura Game View |
| El escudo oficial suministrado aparece en Argentinos sin asignarse a Huracán, y se recorta su fondo exterior blanco preservando detalles blancos internos | EditMode `StreetArtTests` (manifiesto, carga del recurso y cutout) | NOT_RUN — pendiente de reintentar Unity tras desconexión del bridge |
| Firestore local acepta ID12 y rechaza ID13 | suite local de reglas/emulador | NOT_RUN |
| Vista Unity del nivel y captura Game View actual | Unity Editor conectado; captura inspeccionada | BLOCKED — MCP perdió la sesión del Editor antes de obtener una captura |

**Validación Unity 2026-11-06 (integración original):** la compilación de scripts terminó sin errores (un warning UAC0005 no relacionado). El job EditMode `9f35be2dd95e4a2ba473fb19a6699a2e` terminó con **33/33 PASS**, 0 fallas y 0 omitidas. La compilación/test inicial había fallado antes de iniciar pruebas por una llave omitida en el test de manifiesto; la llave se corrigió antes de este job exitoso. La suite local Firestore y una captura Game View no se ejecutaron.

**Actualización de camisetas 2026-11-06:** se generaron atlases versionados v2 con cinco diseños basados en las fotos del usuario y asignación idéntica por identidad en poses de caminata/celebración y trifulca; ambos PNG miden 1536×1024, conservan canal alpha y Unity registró su importación en `Logs/Editor.log`. El primer `refresh_unity` agotó 60 s esperando readiness; un refresh posterior recuperó el Editor, pero `run_tests` terminó con `Unity plugin session ... disconnected while awaiting command_result`. Por eso compile/test de esta actualización y captura Game View siguen **BLOCKED/NOT_RUN**, no aprobados.

**Balance y progresión, 2026-11-19 (B-02):** en Main real con perfil nuevo sin saldo ni accesos inyectados, Argentinos ganó con las siete cuotas a 284,85 s y cobró una vez, habilitando Ferro; Ferro también ganó y habilitó Los Redondos. La corrida llegó a 12/15 antes de perder en San Lorenzo. Evidencia y capturas en `Logs/Acceptance/Argentinos-Balance-20261119/INFORME.md`. No certifica juego humano completo, otros tamaños ni Android.

La edición de `firebase/firestore.rules` no publica reglas en el proyecto remoto. No se declara aceptación Android ni APK hasta que se solicite y se ejecute por separado.
