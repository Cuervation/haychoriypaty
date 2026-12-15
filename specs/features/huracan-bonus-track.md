# Huracán / Parque Patricios

> **Nota de nombre (2026-12-09):** el archivo conserva el nombre «bonus-track» por historia (renombrarlo rompería enlaces). Huracán es un **nivel normal** desde el 2026-11-27; lo que describe el modo Bonus Track más abajo es histórico.

## Nivel normal desde el 2026-11-27 (vigente; reemplaza el Bonus Track)

Pedido del usuario: "el nivel de Huracán debe ser un nivel normal, con la dificultad entre el nivel anterior y el que le sigue". Huracán (ID 11, posición 8 del selector, entre La Renga y Independiente) se juega como cualquier nivel tradicional: cuotas por producto, reloj, monedas, stock de Mercado, contrataciones, mejoras de velocidad, victoria con Chulengo y derrota con disturbio. Ganarlo desbloquea Independiente.

- **Valores (a mitad de camino entre Ferro, el nivel normal anterior, e Independiente, el siguiente):** 225 s (210 / 240); menú de Ferro más vacío, elegido por el usuario: chori, paty, bondiola, vacío, coca y cerveza (el vacío lo hace el Parrillero Premium, así que no agrega rol; el Fernetero sigue apareciendo en Independiente); cuotas 188/128/65/60/158/78 = 677, unas 180,5 por minuto (Ferro 171,4; Independiente 190,0); 10 monedas al empezar (0 / 20); 1 Parrillero inicial; contrataciones 30/30/40 (Parrillero, Cocacolero, Premium); costo de velocidad ×3,875 (×3,25 / ×4,50); demanda ×1,425 (×1,35 / ×1,50). Cocina pasiva como Ferro e Independiente: `StreetSimulation.IsRacingOrLaterLevel` reúne las reglas "desde Racing" (cocina activa, Mozos, trabajadores por tickets, banderín) y deja afuera a Huracán.
- `StreetSimulation.IsBonusTrack` devuelve siempre `false`: las cartas, ¡Aguante!, estrellas, puntos y tickets del bonus quedan inactivos (código y estado de guardado conservados, sin uso). Huracán entra al Mercado desde el selector y compra stock como cualquier nivel; el Mercado ya no lo saltea.
- **Liga:** sigue sin sumar Puntos de Liga ni canchas ganadas, para respetar el tope de 14 canchas de las reglas de Firestore; cambiarlo exige publicar reglas nuevas.
- Pruebas del bonus: seis de `StreetBonusTrackTests` (cartas, estrellas, tickets, puntos) y dos PlayMode de navegación con estrellas quedan ignoradas con motivo; las de migración y orden de campaña de esa clase siguen activas. Evidencia (2026-11-27): EditMode completo PASS salvo la falla previa de Racing; PlayMode `HuracanPlaysAsANormalQuotaLevel` PASS (Mercado → partida con 6 cuotas = 677, 225 s, cocina pasiva; captura `Logs/Acceptance/QA-LaRenga-Depth/frames/huracan-nivel-normal.jpg`) y `StreetPointerTests`/`StreetHubViewTests` 78/79 (falla previa `RiotReturn…`). **Balance NO medido**; en el celular: NOT_RUN.

### Reposición de las mesas — 2026-11-29

Huracán usa la reposición automática de Independiente: empieza con las mesas Normal y Premium abastecidas (24 sándwiches reales de cada producto con el balance actual), y el Parrillero inicial mantiene ambas parrillas abasteciendo sus mesas desde el comienzo. El Parrillero Premium sigue siendo necesario para entregar bondiola y vacío, no para reponer la mesa. No se agregan empleados ni se cambia el stock del Mercado: cada sándwich usa una receta real y la reposición depende de que haya ingredientes.

**Validación focalizada:** Unity EditMode PASS 4/4 y PlayMode PASS 1/1 con Mercado real en la escena Main y sin Premium contratado. Game View 610×1356 a los 20 segundos, ambas mesas abastecidas: `Logs/Acceptance/QA-LaRenga-Depth/frames/huracan-mesas-repuestas.jpg`. Partida completa y dispositivo: NOT_RUN.

### Mural más alto con vereda — 2026-12-01 (reemplazado el 2026-12-12)

Durante el partido normal de Huracán (ID11), el mural se desplaza 24 unidades lógicas hacia arriba, sin escalar ni cambiar su imagen. La vereda de baldosas y cordón comparte recorte con Los Redondos (TD) y ocupa la franja liberada: su borde inferior queda donde terminaba el mural. El Mercado, HUD, mostrador, calle, cola y cocina no cambian de posición.

**Validación:** medidas estáticas del reemplazo de franja a 540×960, 610×1356, 768×1024 y 600×600 y compilación C# de runtime y EditMode: **PASS**. Ejecución de `HuracanReplacesItsFormerMuralFootWithTheSharedSidewalk` y revisión Game View: **BLOCKED**, sin acceso al Editor abierto.

### Nuevo mural «Grande se nace» — 2026-12-12

El PNG aportado `street-mural-huracan-master-v2.png` (1774×887) se usa para el mural de partida, su tarjeta en el selector y el fondo del Mercado de Huracán (ID11). En partida se arma como los demás niveles normales: mural entero desde el borde superior (a todo el ancho en teléfonos; en tablets centrado entre las paredes a la cal) y la vereda común debajo. A pedido del usuario, esto **reemplaza** el encuadre elevado, que lo dejaba muy chico. Se conserva el recurso anterior y no cambian el mostrador, la cocina ni las reglas del nivel.

## Historial: Bonus Track (hasta el 2026-11-26)

Lo que sigue describe el modo anterior y ya no está activo.

## Identidad y progresión

- ID persistente nuevo: `11`. La campaña visible se resuelve aparte con `CampaignOrder = [0,1,9,2,12,3,11,10,4,5,6,7,8]`; hay 13 posiciones visibles (12 clubes + Huracán bonus) y Huracán ocupa la séptima sin cambiar IDs, precios ni tickets de los clubes preexistentes.
- Tras ganar Ferro (ID3) se habilita Huracán. Una estrella o más en Huracán habilita Los Redondos (ID10); Huracán se puede repetir. Histórico: perfiles SaveData v4 migran a v5 con flags para conservar accesos previos a Racing y habilitar Huracán cuando el viejo progreso ya había llegado a Racing; la migración posterior de Argentinos elevó el esquema a SaveData v6; la campaña reordenada usa v7 con desbloqueos por ID. El frontier estable `unlockedLevel` sigue acotado a 0–10.
- Las ampliaciones históricas de arrays preservaron el prefijo de IDs; actualmente `winsByLevel`, `lossesByLevel`, métricas y watermarks abarcan 13 IDs (0–12), sin desplazar ninguno.
- Huracán usa paleta bordó/blanco; su mural es el `v2` descrito arriba (el `street-mural-huracan-master-v1`, 1898×829, quedó archivado en `Assets/Archive/Street` el 2026-12-15). El escudo oficial usa la imagen aportada por el usuario (`street-huracan-crest-v1`) y se muestra solo en las superficies comunes asociadas al ID11; su fondo claro exterior se elimina al cargarlo, preservando el arte interior. No se usan las fotos de referencia directamente ni se reemplaza arte de otros clubes. La hinchada usa seis looks de camiseta de las referencias del usuario (blanca con vivos rojos, bordó, roja a rayas finas, blanca con mangas rojas, blanca con franja roja central y roja lisa), repetidos en doce identidades; las prendas forman parte de sprites completos originales y no se superponen en runtime. El atlas normal empareja festejo/caminata y el de derrota mantiene los colores/estilos Huracán. Su pie de juego incluye el rótulo estándar “Huracán / Parque Patricios” y, como excepción a los niveles regulares desde Racing, banderines bordó/crema adaptados al espacio libre del pie. Mientras una elección está pendiente, las tres cartas de mejora (o las cartas de rol de Refuerzo) aparecen dentro del pie azul, debajo del rótulo y arriba de los banderines. Cada carta completa es el área táctil; no hay popup/modal ni botón secundario “ELEGIR”. La simulación sigue pausada hasta completar la elección, incluido el paso de rol de Refuerzo.

## Reglas implementadas

- Ronda de 120 s efectivos; cinco selecciones detenidas en 20/40/60/80/100 s. La tercera se presenta como Super Bonus. Mientras hay una carta (o la elección de rol de Refuerzo), `StreetSimulation.Step` no avanza.
- Equipo inicial de fuente: 2 Parrilleros, 1 Cocacolero y 1 Mozo; sin Premium/Fernetero. Productos `{0,1,4}` (Chori, Paty y Coca), sin objetivos ni monedas. El modo no enlaza stock de Mercado, por lo que cocina usa su comportamiento ilimitado; los demás niveles conservan su stock normal.
- Cartas normales: Parrilla a Fondo (+30% producción alimento, hasta 3 stacks); Otro Parrillero (límite de la geometría de cook stations); Coca Express (+35%, hasta 3); Otro Cocacolero (hasta 3 del rol); Mozo Relámpago (+40% movimiento, hasta 3); Otro Mozo (hasta 3). El Super Bonus filtra entre Todos a Fondo (+25% global/15 s), Entrega Dorada (10 unidades entregadas a 200 puntos), Manos Rápidas (−30% recogida por stack, hasta 2) y Refuerzo de Emergencia (elige un rol válido). Se excluyen cartas sin efecto aplicable.
- ¡Aguante! carga con diez entregas válidas; activación manual, +25% temporal a producción/movimiento durante 8 s y una carga como máximo.
- En la pantalla final de Huracán se ofrecen los mismos dos destinos/resultados estándar: `NIVELES` y `SIGUIENTE PARTIDO` (o `ÚLTIMO NIVEL` deshabilitado si no puede avanzar). No existe acción `REINTENTAR`; el acceso a niveles permite repetir Huracán. Un resultado Chulengo guardado por un club previo no debe reemplazar ni interceptar el panel/las acciones Bonus.
- **Regresión QA-01 (2026-11-19):** tras `NIVELES`, ganado o perdido, el selector vuelve a aceptar sus controles aunque Huracán siga siendo el nivel seleccionado en estado Ready. Debe permitir abrir otra cancha disponible, volver al barrio y repetir Huracán. La ronda y su resultado conservan las acciones propias del bonus.
  Unity 6000.6.3f1: PlayMode PASS 2/2 (resultado con estrella → Chicago; cero estrellas → barrio → repetir Huracán). XML en `Logs/Acceptance/QA-Fixes-20261119/QA-01-playmode.xml`. Dispositivo no probado.
- Multiplicadores se aplican en cada ciclo/ruta/recogida; no mutan velocidades persistentes. Límites: tres stacks de velocidades individuales, dos stacks de Manos Rápidas, máximo de cook stations para Parrilleros y máximo de tres Cocacoleros/Mozos.
- Una entrega física válida suma 100 puntos (200 con Entrega Dorada); cerrar un pedido suma 150 una sola vez. Sin ingresos ni monedas persistentes. A 120 s el modo termina; las estrellas se determinan por puntos. Los valores 3000/6500/10000 son **provisionales y no están aprobados**.
- Con ≥1 estrella: un ticket normal por intento; el primer 3★ añade un ticket una sola vez por perfil. Deduplicación por `attemptId`; abandono no acredita premios. Récord/perfil y ficha de intento se serializan junto con estadísticas.

## Integración técnica

- Dominio en `StreetBonusTrackState`; ciclo, trabajadores, rutas y handoffs siguen en `StreetSimulation`; lifecycle/progresión/persistencia en `StreetGame`; controles/HUD en `StreetView` y `StreetView.BonusTrack`; tema/mural en `ClubVisualTheme`.
- `ClubVisualTheme` asigna los atlas Huracán dedicados para espera/caminata y derrota; el layout traduce el orden de poses fuente a la convención runtime sin tocar los atlas ni el tamaño de los hinchas.
- El contrato vigente suma Argentinos Juniors como ID12: las estadísticas y watermarks de Mercado usan 13 slots; `PlayerLocalRepository` acepta SaveData v6 y Firestore admite resultados hasta nivel 12. `unlockedLevel` normal permanece limitado a 10; flags específicos representan accesos de Huracán/Argentinos. Huracán no consume stock de Mercado, así que el match terminal conserva el inventario del snapshot. El repositorio Firestore vuelve a proyectar `stockRemaining` desde ese snapshot al serializar el documento, incluidos outboxes antiguos que ya tenían el campo en cero.
- Pruebas EditMode añadidas usan reflexión desde el assembly de tests para preservar el límite actual entre assemblies.

## Evidencia y aceptación

| Criterio | Estado | Evidencia / límite |
|---|---|---|
| Camisetas de hinchas Huracán en espera, caminata y derrota | PASS (Unity EditMode 1/1) | `HuracanThemeUsesItsSixShirtWardrobeForCheeringWalkingAndDefeat` comprobó que el tema carga los dos atlas 1536×1024 con transparencia, 12 variantes y mapeo de poses correcto; la captura Game View de ronda y el dispositivo siguen NOT_RUN. |
| Escudo oficial suministrado aparece para Huracán ID11, con fondo exterior claro recortado y sin cambiar ID12 de Argentinos | NOT_RUN | Recurso `street-huracan-crest-v1` añadido al manifiesto de escudos; `StreetArtTests` cubre carga, recorte y ajuste. Falta reimportar y ejecutar EditMode/Game View en Unity. |
| Orden estable y migración v4 | PASS estático | Fuente `StreetSimulation`/`StreetGame`; cobertura nueva `CampaignOrderInsertsHuracanWithoutShiftingStableLevelIds` y `LegacyV4RacingProgressAlsoUnlocksHuracanWithoutMovingTheFrontier`. Falta ejecutar Unity. |
| Temporización, pausa y roster | PASS estático | Integración en fuente y test `BonusStartsWithFreeTeamAndPausesAtFiveExactChoiceDeadlines`. Falta ejecución. |
| Puntuación por handoff, Aguante, tickets/idempotencia | PASS estático | Guards/efectos en fuente y casos EditMode relevantes. Falta ejecución. |
| Stock Mercado del match y recuperación de outbox antiguo | PASS (Unity EditMode 1/1) | `BonusMatchAndStaleOutboxUseTheCommittedSnapshotInventory` verifica que el match local registra el stock sin consumir y que la proyección Firestore reemplaza el vector cero de una operación antigua por `snapshot.market.stockUnits`. |
| Compilación de runtime/tests | PASS compilación del Editor; suite general pendiente | Unity Editor 6000.6.3f1 reimportó/recompiló tras el ajuste del pie; consola sin errores y con seis warnings preexistentes. Una corrida previa de `StreetArtTests` completó 301 casos con cuatro expectativas antiguas de 11 niveles/crestas; se alinearon las aserciones de catálogo/caption con Huracán y se omitió la entrada sin escudo, pero no se repitieron. El test focalizado de los botones, ejecutado ahora, queda registrado debajo. |
| Cartas de elección directas dentro del pie azul | PASS geometría/hitbox (Unity EditMode 2/2) | `BonusChoiceCardsSitBelowHuracanCaptionAbovePennantsAndHitTheirWholeCard` y `EmergencyRoleChoicesAlsoUseDirectFooterCardsAndMatchingHitActions` pasaron en Unity 6000.6.3f1: comprueban tamaño completo de carta, orden bajo el rótulo/antes de banderines y acción correspondiente para mejora y rol. |
| Acciones del resultado Huracán: `NIVELES` y `SIGUIENTE PARTIDO`, sin `REINTENTAR` | NOT_RUN | Corregido en fuente: un recibo Chulengo previo ya no captura el resultado bonus; se reutilizan los IDs/labels comunes y se elimina el botón Retry. Agregada regresión PlayMode `HuracanResultUsesNivelesAndSiguientePartidoDespiteStaleChulengoReceipt`; Unity Test Runner no inició la prueba dentro del timeout de 120 s, así que falta ejecución real. Consola sin errores C# tras el ajuste. |
| Pausa y selección única sin cambios | PASS (Unity EditMode 1/1) | `BonusStartsWithFreeTeamAndPausesAtFiveExactChoiceDeadlines` confirma que el tiempo efectivo queda detenido y la elección reanuda la ronda. |
| Umbrales y 20 corridas por estrategia | NOT_RUN | No se ejecutó simulación real; estrellas siguen provisionales. No hay cifras observadas de entregas ni estrategias. |
| Escena, resoluciones y Game View | NOT_RUN | La compilación y las pruebas geométricas pasaron; todavía falta captura real de Game View/Play y revisión visual en otras safe areas/dispositivo. |
| APK Android Development — Main-only, IL2CPP/ARM64 | PASS (generación/paquete) | Corrección de stock incluida en `0.2.82/code84`, job `build-61d1546dbc`; ZIP/alineación/firma v2/paquete/ABI/metadata verificados en `android-prototype.md`. No valida ejecución de la ronda ni aceptación Firestore. |
| Firebase sesión/sync en dispositivo | PASS parcial | En APK `0.2.82/code84` instalada como actualización, CUENTA mostró Google vinculado; el selector mostró Huracán disponible; Insignias mostró `SINCRONIZADO CON FIREBASE`, y el logcat filtrado no tuvo errores `[FirebasePlayerSession]`. Captura física `/private/tmp/hcyp-0.2.82-insignias-sync.png`. Esto confirma el estado de sesión/outbox al abrir, no una transacción terminal Huracán. |
| Android gameplay / match terminal Huracán / retorno y replay | NOT_RUN | No se inició una ronda para preservar el progreso real; aún falta observar en el teléfono la finalización Huracán, el commit del match y volver a entrar. No declarar aceptación end-to-end hasta esa prueba. |

No marcar esta feature como aceptación completa mientras queden criterios obligatorios pendientes en `INFORME_BONUS_TRACK_HURACAN.md`.
