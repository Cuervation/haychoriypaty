# Guía del barrio — tutoriales de primera partida (2026-12-10)

Pedido del usuario (2026-12-10): rediseñar los tutoriales con el arte del barrio (eligió el diseño **B** entre cuatro maquetas) y agregar guía en cada nivel que trae algo nuevo. Este contrato **reemplaza** el aspecto (globo crema 320×140, CTA azul, SALTAR) y los textos de las secciones de tutoriales de [street-automation.md](street-automation.md) (Floresta, niveles 2–6) y el tutorial de Camioneros de [tower-defense.md](tower-defense.md). Se mantienen: el gate Mercado/stock, la fase Ready sin reloj, el bloqueo de los controles de fondo, que el último paso o «Saltar» inicien la ronda y que la marca de completado se guarde solo después del inicio. El modo temporal de pruebas de abajo reemplaza el override de Floresta.

## Aspecto
- El Parrillero (`street-parrillero-icon`) habla desde un globo blanco de historieta con contorno negro. El rabillo y el globo son **una sola silueta** (unión suave de distancias con signo): sin costura, sin hueco y con el mismo contorno. El rabillo nace del borde recto inferior del globo y su punta termina apenas sobre el pelo, inclinada hacia la cara.
- Título en Luckiest Guy rojo (#DC2626), inclinado −2°, en mayúsculas; cuerpo en Google Sans negrita gris oscuro (hasta tres líneas; si no entran, baja de tamaño hasta 18 u). El ícono del producto va en un círculo crema con contorno cuando el paso habla de un producto o de las monedas.
- Botones dentro del globo, abajo a la derecha: «Saltar» como texto gris y el botón naranja de `DrawStandardButton` con **SIGUIENTE** en los pasos intermedios y **¡DALE!** en el último.
- Flecha amarilla curva con contorno negro desde el globo hasta el elemento nuevo; la punta sigue la tangente final y queda 5 u antes del aro.
- El resto de la pantalla física (HUD e insets incluidos) se oscurece; el elemento queda iluminado con un aro amarillo de 4 u. Oscurecido 50 % percibido; como el proyecto mezcla en espacio lineal, se dibuja con el alfa equivalente (`GuideShade`).
- Disposición (`ComputeGuideLayout`, en el lienzo renderizado de 540 de ancho): si el objetivo está en la mitad superior, el globo cuelga debajo y el Parrillero se para abajo a la izquierda; si está abajo, el Parrillero se para justo encima del footer, del lado opuesto a la tarjeta, y el globo encima de él. Ni globo ni Parrillero tapan el objetivo; todo entra en el lienzo desde 600 de alto.

## Textos (sin premios ni montos que se ganan; «el Paty», masculino)
`{meta}` es la meta del nivel para ese producto; `{tope}` el máximo de Parrilleros Premium.

| Posición / ID | Paso | Título | Cuerpo | Señala |
|---|---|---|---|---|
| 1 / 0 All Boys | 1 | ¡ARRANCAMOS! | Tu objetivo: entregar {meta} choris. Acá ves cuánto llevás. | Cuota de Chori |
| | 2 | ¡LAS MONEDAS! | Acá juntás las monedas para contratar y mejorar. | Monedas |
| | 3 | ¡SUMÁ PARRILLEROS! | Más Parrilleros cocinan más choris. Contratalos en esta tarjeta. | Tarjeta Parrillero |
| | 4 | ¡MÁS RÁPIDO! | En esta tarjeta mejorás la velocidad de los trabajadores. | Tarjeta Velocidad |
| 2 / 1 Nueva Chicago | 1 | ¡LLEGÓ LA COCA! | En Nueva Chicago la Coca tiene su propia meta: {meta}. | Cuota de Coca |
| | 2 | ¡EL COCACOLERO! | Él entrega la Coca. Contratalo en esta tarjeta apenas empieces. | Tarjeta Cocacolero |
| 3 / 9 Camioneros (TD) | 1 | ¡A DEFENDER EL PUESTO! | Los hinchas avanzan por la valla: atendelos antes de que lleguen a la salida. Sumá Parrilleros en esta tarjeta. | Tarjeta Parrillero |
| | 2 | ¡QUE NO FALTE LA COCA! | El Cocacolero entrega la Coca. Sumalo en esta tarjeta. | Tarjeta Cocacolero |
| 4 / 2 Vélez | 1 | ¡CHE, LLEGÓ EL PATY! | En Vélez también vendés Patys. Meta: {meta}. | Cuota de Paty |
| 5 / 12 Argentinos | 1 | ¡LLEGÓ LA CERVEZA! | La cerveza la entrega el Cocacolero. Meta: {meta}. | Cuota de cerveza |
| 6 / 3 Ferro | 1 | ¡LLEGÓ LA BONDIOLA! | La entrega el Parrillero Premium. Contratalo en esta tarjeta. Meta: {meta}. | Tarjeta Premium |
| 7 / 13 La Renga (TD) | 1 | ¡LA RENGA PIDE MÁS! | Acá los hinchas piden cinco productos. La Bondiola la entrega el Parrillero Premium. | Tarjeta Premium |
| 8 / 11 Huracán | 1 | ¡LLEGÓ EL VACÍO! | También lo entrega el Parrillero Premium. Meta: {meta}. | Tarjeta Premium |
| 9 / 4 Independiente | 1 | ¡LLEGÓ EL FERNET! | Lo entrega el Fernetero. Contratalo en esta tarjeta. Meta: {meta}. | Tarjeta Fernetero |
| 10 / 5 Racing | 1 | ¡COCINA ACTIVA! | En Racing los Parrilleros cocinan cada sándwich y lo dejan en la mesa. | Tarjeta Parrillero |
| | 2 | ¡LLEGA EL MOZO! | Lleva cada sándwich al hincha. Si el pedido tarda, se enoja; cuando lo recibe, se calma. | Tarjeta Mozo |
| 11 / 10 Los Redondos (TD) | 1 | ¡COCINA ACTIVA! | Los Parrilleros cocinan y los Mozos llevan cada pedido. Sumá Mozos en esta tarjeta. | Tarjeta Mozo |
| 14 / 14 Luján (TD) | 1 | ¡LLEGAN LOS PEREGRINOS! | Los puestos ya están armados. Sumá gente en estas tarjetas y atendé a todos los peregrinos. | Tarjeta Parrillero |
| 15 / 8 Boca | 1 | ¡OJO, EN BOCA! | Acá podés tener hasta {tope} Parrilleros Premium. | Tarjeta Premium |

San Lorenzo (pos. 12) y River (pos. 13) no traen nada nuevo: sin guía. La cerveza se explica en Argentinos (antes estaba en Ferro) y el Vacío en Huracán (antes en Independiente), porque ahí aparecen por primera vez en el orden actual.

## Comportamiento
- **Modo temporal de pruebas (2026-12-11):** con `RepeatTutorialsForTesting = true` en `StreetView.Tutorials.cs`, los 13 niveles con guía la muestran al iniciar cada partida elegible, tanto en el Editor como en un build generado con esta versión. No se leen, borran ni escriben marcas de completado en este modo. No se agregan guías a niveles que no las tienen ni se omite el requisito de stock/permisos. «Saltar» y «¡DALE!» mantienen su efecto de siempre. Cambiar el valor a `false` recupera el modo de una vez por nivel, incluidas las marcas ya existentes, sin migrar ni borrar datos.
- Niveles tradicionales: con stock y permisos suficientes, JUGAR PARTIDO (o el botón Ready; All Boys también desde el selector) muestra primero la pizarra de precios con su cuenta regresiva intacta. Al cerrarse la pizarra, la guía elegible se muestra en Ready sin gastar tiempo de partido; durante la guía se ven las tarjetas del footer aunque el nivel tenga más de tres. «¡DALE!» o «Saltar» inician el partido sin repetir la pizarra. Si no hay guía, el partido empieza al terminar la pizarra. Marcas: las existentes de Floresta (v2) y niveles 2–6 (v1), más `HayChoriYPaty.ArgentinosGuide.Completed.v1`, `HayChoriYPaty.HuracanGuide.Completed.v1` y `HayChoriYPaty.BocaGuide.Completed.v1`.
- Tower Defense: al empezar una corrida que muestra la guía, con la partida en pausa (ningún hincha entra); las tarjetas se dibujan normales y sin el cartel «PARTIDA EN PAUSA». El último paso o «Saltar» reanudan la misma corrida. Marcas: Camioneros `HayChoriYPaty.TowerDefense.Camioneros.Tutorial.Completed.v3` (sube de v2 porque la guía anterior no se mostraba en la cocina de un toque) y `HayChoriYPaty.TowerDefense.{LaRenga,LosRedondos,Lujan}.Guide.Completed.v1`.

## Validación
- Orden pizarra → guía (2026-12-11): compilación de runtime y pruebas correcta; verificación aislada del flujo de las nueve guías tradicionales con «¡DALE!» y «Saltar», sin guía, con falta de stock y con guardado rechazado. Las pruebas PlayMode del selector, la pantalla Ready y Mercado quedaron actualizadas; ejecución en Unity pendiente.
- Modo temporal (2026-12-11): 4 pruebas PlayMode aprobadas en All Boys y Camioneros (reaparición con marca existente, marcas intactas y reanudación; también se preserva el camino de una sola vez). Auditoría estática de las 13 guías y sus entradas. No se probó una APK.
- PlayMode `StreetPointerTests.FirstMatchTutorialBubblesStayCompactAndAttachToTargetsAcrossPortraitRatios` (geometría en lienzos de 600 a 1200 de alto) y `FirstMatchTutorialBubblePointerIsOneContinuousSurfaceWithBody` (rabillo sin hueco ni costura, contorno, flecha amarilla continua).
- `TowerDefensePlacementViewTests.CamionerosTutorial*` (pausa, botones, reanudación y marca).
- `VisualQaAuditTests.G_BarrioGuidesOnCoreSizes`: captura cada paso de cada guía a 720×1280, 1080×2400, 768×1024 y 600×600 (`Logs/VisualQA/<fecha>/G-guides`).

## Repetición de guías — 2026-12-11

En Player las guías respetan y guardan su marcador de primera vez. La repetición forzada quedó como opt-in de pruebas solo en Unity Editor, apagado por defecto. No se borran marcadores existentes.
