# Auditoría integral de QA visual — 2026-12-09

**Commit auditado:** `553a108` (rama `docs/post-cleanup-state`) con cambios locales ajenos sin commit (ProjectSettings, LevelPlay, docs de la auditoría del 2026-12-01). **Versión:** `0.2.83` (versionCode 85). **Editor:** Unity 6000.6.3f1, macOS, escena `Main`, Game View con resolución fija.
**Alcance:** solo auditoría y testing. No se tocó lógica, niveles, balance, mecánicas, interfaces ni murales. El save real del jugador se comparó antes y después de cada suite (idéntico).

## 1. Resumen ejecutivo

- **No hay defectos P0 ni P1 confirmados.** No hay texturas faltantes (0 % de magenta en 559 capturas), sprites sin asignar, pantallas en negro ni errores del harness. Todas las pantallas recorridas se dibujan completas en las 9 resoluciones.
- **Defectos confirmados: 12** (6 P2 o UX/P2 y 6 P3 o UX/P3; VQA-12 se agregó el 2026-12-10 por un reporte del usuario) y **6 potenciales** sin reproducir o sin confirmar la intención.
- Lo más importante para corregir antes de publicar:
  1. **VQA-02** (nuevo desde `f8252b8`, hoy): en Argentinos aparece la tarjeta **Fernetero** con «MAX», aunque el nivel ya no vende Fernet.
  2. **VQA-01:** en San Lorenzo, en tablet 4:3, el mural tapa el mostrador.
  3. **VQA-03:** en Camioneros, el carril derecho de hinchas queda cortado por el borde de la pantalla y sus globos tapan la cabeza del hincha siguiente.
  4. **VQA-04:** como no hay tope de contratación, la cocina se vuelve ilegible desde unos 10 trabajadores por rol.
- Hay **causas raíz compartidas**:
  - Las reglas de layout dependen de la proporción de pantalla y solo se probaron a 9:16 o 9:20 (VQA-01, 03, 07, 09, 10).
  - Falta un formateador único de dinero (VQA-08).
  - Las listas de roles y tarjetas están fijas por modalidad y no se derivan del catálogo (VQA-02).
- **Evaluación general:** apto visualmente para teléfonos 9:16–9:20 tras corregir VQA-02 y VQA-03. En tablets queda pendiente un pase de layout (VQA-01, 07, 09 y 10). Safe area, notch y dispositivo físico **no se verificaron** (ver §4).

## 2. Cifras de pruebas

| Concepto | Total | PASS | FAIL | BLOCKED | NOT_RUN |
|---|---:|---:|---:|---:|---:|
| Suites PlayMode del harness (`VisualQaAuditTests` A, B, C y D) | 4 | 4 | 0 | 0 | 0 |
| Capturas analizadas (corrida válida) | 559 | — | — | — | — |
| Chequeos automáticos por captura (magenta, sprite faltante, error del harness) | 559 | 559 | 0 | 0 | 0 |
| Sospechas automáticas revisadas a ojo | 303 | — | — | — | — |
| Filas de cobertura (tablas §3 y §4) | 29 | 14 | 6 (con defecto) | 2 | 4 (+1 parcial, 2 N/A) |

- Cada suite PlayMode cuenta como PASS si recorrió todo sin excepciones, sin errores del harness y con el save real intacto. Que pase **no** significa que no haya defectos visuales: esos se juzgan mirando las capturas.
- Se descartaron dos corridas previas de la suite C por contaminación del propio harness: el tutorial seguía activo y la cinemática final quedaba superpuesta. Están en `Logs/VisualQA/20261209-superseded/` y no cuentan.
- Las 303 sospechas automáticas se desglosan así:
  - **145 de utilería fuera de pantalla.** En pantallas altas la cocina normal sigue activa debajo de menús y TD; son falsos positivos documentados.
  - **132 superposiciones de personajes.** Los trabajadores TD en espera y la escalera de densidad respaldan VQA-04 y VQA-05; el resto es oclusión natural, como mesa y trabajador.
  - **26 franjas laterales.** Corresponden al viewport compacto de los TD en tablet (VQA-10).

## 3. Cobertura

**Resoluciones (9):** 720×1280, 1080×1920, 1080×2160, 1080×2340, 1080×2400, 1170×2532, 1440×3200, tablet 768×1024 (4:3) y tablet 1200×1920 (10:16). Los estados de partida se probaron en las tres resoluciones núcleo: 720×1280, 1080×2400 y 768×1024.

**Pantallas:**

| Pantalla | Cómo se probó | Resultado |
|---|---|---|
| Portada / intro | 9 resoluciones (suite D) | PASS |
| Hub | 9 resoluciones | PASS |
| Ajustes (popup del hub) | 9 resoluciones | PASS |
| Perfil | 9 resoluciones | FAIL (VQA-06 y VQA-09) |
| Insignias (arriba y abajo) | 9 resoluciones | FAIL (VQA-06); potencial P-02 |
| Ranking (sin conexión) | 9 resoluciones | PASS |
| Selector (arriba, abajo, parcialmente bloqueado) | 9 resoluciones | PASS |
| Mercado del hub y de nivel (Ingredientes, Permisos, Extras) | 9 resoluciones | FAIL (VQA-07 y VQA-08) |
| Pizarrón de precios | 3 núcleo | PASS |
| Tutoriales 1–6 (All Boys, Chicago, Vélez, Ferro, Independiente, Racing) | 3 núcleo | PASS; potencial P-01 |
| Partida normal, multitud y plantel completo | 11 niveles × 9 resoluciones | FAIL (VQA-01, VQA-02, VQA-04) |
| Tower Defense: inicio, plantel completo y recorrido a 10/30/60/100 s | 4 TD × 9 resoluciones (recorridos en 2) | FAIL (VQA-03, VQA-05, VQA-10) |
| Últimos segundos | Chicago y Racing × 3 | PASS |
| Falta de stock | Chicago × 3 | PASS |
| Transición de victoria («¡Partido ganado!») | Chicago y Racing × 3 | PASS |
| Chulengo (cobrar/multiplicar) | Chicago y Racing × 3 | FAIL (VQA-08 y VQA-11) |
| Derrota (trifulca) | Chicago y Racing × 3 | PASS |
| Pausa TD (interna) | 4 TD × 3 | PASS |
| Cierre de jornada TD (tickets, multiplicar) | 4 TD × 3 | PASS |
| Cinemática «El Último Choripán» (0,8, 3 y 6 s) | 3 núcleo | PASS (el texto entra con fundido; a los 3 s es legible) |

**Niveles:** las 15 posiciones del selector en las 9 resoluciones (suite B). Cada recorrido TD (Camioneros/CGT, La Renga, Los Redondos y Luján) se probó por separado (suite D).

**Personajes:** se cubrieron Parrillero, Premium, Cocacolero, Fernetero, Mozo e hinchas con densidad de 3, 6, 10 y 15 trabajadores por rol en 7 niveles (IDs 0, 1, 12, 3, 5, 7 y 8) y 2 resoluciones.

**Productos y globos:** los 7 productos aparecen en los globos (Racing, San Lorenzo, River y Boca). El harness calcula el solapamiento y el recorte de globos: 0 solapamientos de más del 15 % y 0 globos fuera del lienzo en niveles normales.

## 4. Casos de la consigna sin cobertura completa

| Caso | Estado | Motivo |
|---|---|---|
| Safe area, notch y barra de navegación | BLOCKED | El juego lee `Screen.safeArea` y el Game View no simula notch. Requiere Device Simulator o teléfono. |
| Dispositivo físico | NOT_RUN | Sin pedido de APK o instalación. |
| FPS y rendimiento con carga máxima | NOT_RUN | Fuera del harness visual. Ver la potencial P-05. |
| Interrupción de la app (segundo plano) | NOT_RUN | La partida recupera el tiempo en segundo plano (diseño); no se automatizó. |
| Regreso de un anuncio recompensado real | BLOCKED | LevelPlay no sirve anuncios en el Editor. Sí se capturó el botón MULTIPLICAR. |
| Popups de confirmación, repetición de nivel y compras consecutivas | NOT_RUN | Las compras quedaron cubiertas solo indirectamente (contratación masiva). |
| Semillas deterministas | Parcial | El harness fija los tiempos y el estado, pero la simulación no expone una semilla. Las capturas son reproducibles en composición, no píxel a píxel. |
| Regresión contra una versión anterior | NOT_APPLICABLE | No existía línea base; esta corrida es la primera (ver §8). |
| Pausa del jugador | NOT_APPLICABLE | No hay botón de pausa por diseño. Solo existe la pausa interna del TD, que sí se probó. |

## 5. Defectos confirmados

Las capturas están en [`evidencia/`](evidencia/): `*-original-*` es la captura tal cual y `*-marcada-*` tiene el recuadro rojo.

### VQA-01 · P2 · San Lorenzo (pos. 12, ID 6) · tablet 768×1024
- **Pasos:** jugar San Lorenzo en 4:3.
- **Actual:** el mural ocupa la franja del mostrador; el Mozo queda parado sobre el mural y no hay barra entre hinchas y cocina.
- **Esperado:** el mostrador visible, como a 720×1280 ([referencia](evidencia/VQA-01-referencia-720x1280-level-p12-id6-crowd.jpg)).
- **Evidencia:** [original](evidencia/VQA-01-original-768x1024-level-p12-id6-crowd.jpg) · [marcada](evidencia/VQA-01-marcada-768x1024-level-p12-id6-crowd.jpg)
- **Componente:** `StreetView.Backdrop.cs` (`MuralFitWhole`, líneas 166 y 247; introducido en `d99c7ab`).
- **Causa raíz:** el ajuste «mural siempre entero» escala por ancho. En 4:3 la altura resultante invade el mostrador.
- **Propuesta:** limitar la altura del mural al borde superior del mostrador en proporciones anchas (recortar o centrar). No rediseñar el mural.
- **Verificación:** captura real en las suites B y D.
- **Estado: CORREGIDO (2026-12-09, sin commit), con la opción que elegiste.** El mural se achica entero y proporcional solo cuando no entra, y los costados los cubre el fondo de barrio de San Lorenzo. Después: [768×1024](evidencia/VQA-01-despues-768x1024-level-p12-id6-crowd.jpg) · [1200×1920](evidencia/VQA-01-despues-1200x1920-level-p12-id6-crowd.jpg).
  - **Pruebas:** las regresiones `StreetScreenBlocksTests.SanLorenzoWholeMuralShrinksOnTabletsAndNeverReachesTheCounter` y `MuralSideFillEndsAtTheNeighborhoodWallFoot` pasan, igual que el resto del fixture: 385/385 junto con Art y KitchenPresentation.
  - **Diff de capturas:** solo cambiaron las dos tablets. Las 7 resoluciones de teléfono dan diferencia menor a 0,2, es decir, iguales.
  - **Contrato:** [visual-reference.md](../../../specs/visual-reference.md).

### VQA-02 · P2 · Argentinos Juniors (pos. 5, ID 12) · todas las resoluciones
- **Actual:** el pie muestra la tarjeta **FERNETERO «EQUIPO 0 · MAX»** desactivada, aunque desde `f8252b8` (hoy) el catálogo es 0, 1, 2 y 4, sin Fernet. Los niveles normales sin Fernet, como Vélez, ocultan la tarjeta.
- **Esperado:** el pie de 5 tarjetas, sin Fernetero.
- **Evidencia:** [original](evidencia/VQA-02-original-720x1280-level-p05-id12-crowd.jpg) · [marcada](evidencia/VQA-02-marcada-720x1280-level-p05-id12-crowd.jpg)
- **Componente:** `StreetView.cs:148-170` (`CatalogUpgradeActions`). Con cocina activa agrega siempre las 6 tarjetas sin consultar `sim.HasRole`. `MaxWorkersForRole` devuelve 0, de ahí el «MAX».
- **Causa raíz:** se suponía que toda cocina activa vende los 7 productos. Argentinos rompió ese supuesto al recortar su catálogo.
- **Propuesta:** filtrar también la rama activa por `HasRole` y agregar una regresión EditMode del pie de Argentinos. Ajustar `CatalogUpgradeCardBounds` para 5 tarjetas con cocina activa.
- **Estado: CORREGIDO (2026-12-09, sin commit).** La rama activa ahora filtra por catálogo y usa el layout de 5 tarjetas que ya existía. La regresión es `StreetSpecialtyPresentationTests.CatalogHudHasOnlyApplicableCardsWithoutOverlap(12,5)`. La verificación visual está en [después](evidencia/VQA-02-despues-720x1280-level-p05-id12-crowd.jpg) y el contrato en [street-automation.md](../../../specs/features/street-automation.md).

### VQA-03 · P2 · Camioneros / CGT (pos. 3, ID 9) · todas; peor en 20:9
- **Actual:** al llegar al tramo vertical derecho (desde unos 100 s), los hinchas caminan pegados al borde, con el cuerpo y los globos cortados. La separación vertical es menor que la altura del globo, así que cada globo tapa la cabeza del hincha siguiente. A 1080×2400 el corte es mayor.
- **Evidencia:**
  - [original](evidencia/VQA-03-original-1080x2400-route-p03-id9-t100s.jpg) · [marcada](evidencia/VQA-03-marcada-1080x2400-route-p03-id9-t100s.jpg)
  - [referencia a 720×1280](evidencia/VQA-03-referencia-720x1280-route-p03-id9-t100s.jpg)
- **Componente:** geometría del recorrido en C de Camioneros (valla en C, `StreetView.TowerDefense.cs`) y globo de pedido del TD.
- **Causa raíz:** el carril exterior se ubica a una distancia fija del borde lógico y no se adapta al ancho visible. La separación de 70 px lógicos no contempla la altura del globo en el tramo vertical.
- **Propuesta:** correr el carril hacia adentro o mostrar el globo hacia el lado interior en el tramo vertical. Es solo visual: no cambia velocidades ni cantidades.
- **Estado: CORTE CORREGIDO (2026-12-09). Los globos sobre las cabezas se dejan así, por decisión del usuario.**
  - **Qué se hizo, a pedido:** la valla quedó donde estaba y el carril que baja se acercó a ella 15 unidades (`CShapedRightLaneShift` pasó de 31 a 16). Los hinchas caminan pegados a la valla, sin pisarla, y el cuerpo y el globo entran enteros en la pantalla.
  - **Alcance:** vale para Camioneros, La Renga y Los Redondos (en este, espejado).
  - **Costo:** el recorrido quedó unas 30 unidades más corto, cerca de un 2 %.
  - **Después:** [La Renga 1080×2400](evidencia/VQA-03-despues-1080x2400-route-p07-id13-t100s.jpg) · [Camioneros 1440×3200](evidencia/VQA-03-despues-1440x3200-route-p03-id9-t100s.jpg).
  - **Pruebas:** las 9 resoluciones (suite E del harness). EditMode de Tower Defense: 151 pasan, 10 ya estaban ignoradas y 0 fallan.
  - **Sin observar:** el tramo que baja de Los Redondos no se vio con hinchas en las capturas, porque a los 100 s todavía no llegan; la geometría es la misma, espejada.
  - **Globos sobre las cabezas: se deja así (decisión del usuario, 2026-12-10).** En la fila apretada del tramo que baja, el globo de cada hincha tapa la cabeza del de arriba; el usuario no lo considera un error.

### VQA-04 · P2 · Niveles normales con cocina activa · todas
- **Actual:** con 6 trabajadores por rol se forman bloques; con 10–15 la cocina queda ilegible (cuerpos apilados, mesas y parrillas tapadas). Es alcanzable porque no hay tope de contratación (`decisions.md`; salvo Boca Premium = 3 y Camioneros = 4).
- **Evidencia:** [original](evidencia/VQA-04-original-720x1280-density-p13-id7-staff15.jpg) · [marcada](evidencia/VQA-04-marcada-720x1280-density-p13-id7-staff15.jpg). La escalera completa está en `Logs/VisualQA/20261209/D-density/*density*`.
- **Componente:** proyección de trabajadores (`StreetKitchenRenderer`, proyección de ociosos en `StreetSimulation`).
- **Causa raíz:** la decisión de no tener tope solo evitaba la superposición **permanente** de ociosos; no hay límite de densidad visual.
- **Propuesta:** es una decisión de producto (no se cambia la mecánica sin pedido). Opciones solo visuales: agrupar los excedentes como «+N» o escalar a partir de N. Se documenta como riesgo.

### VQA-05 · P3 · Tower Defense · trabajadores en espera
- **Actual:** en Camioneros con plantel completo (4 + 4), los trabajadores ociosos se amontonan arriba a la izquierda con superposiciones del 60–100 %. El analizador marcó superposición de personajes en 78 capturas de la suite B, sobre todo TD y niveles con cocina activa con plantel completo. Parte es oclusión natural; la de los ociosos del TD no lo es.
- **Evidencia:** [original](evidencia/VQA-05-original-1080x2400-level-p03-id9-fullstaff.jpg) · [marcada](evidencia/VQA-05-marcada-1080x2400-level-p03-id9-fullstaff.jpg)
- **Propuesta:** repartir las posiciones de espera, como ya se hace en la cocina normal.

### VQA-06 · P3 · Perfil e Insignias
- **Actual:** el perfil dice **0/21** insignias y la vitrina **0/23**.
- **Evidencia:** [perfil](evidencia/VQA-06a-marcada-720x1280-profile-open.jpg) · [vitrina](evidencia/VQA-06b-marcada-720x1280-badges-top.jpg)
- **Componentes:**
  - `StreetView.Profile.cs:213` usa `StreetSalesBadges.BadgeCount` (21).
  - `StreetView.Badges.cs:39` usa `TotalBadgeCount` = 21 + 2 de campaña.
- **Propuesta:** usar el mismo total en los dos lugares.
- **Estado: CORREGIDO (2026-12-09, sin commit).** El perfil usa el mismo total (23) y el mismo conteo que la vitrina.
  - Después: [perfil](evidencia/VQA-06-despues-720x1280-profile-open.jpg).

### VQA-07 · UX/P2 · Mercado · tablet 768×1024
- **Actual:** la lista de Ingredientes muestra **una sola tarjeta** y queda una franja vacía debajo; el jugador tiene que desplazarse para cada ingrediente.
- **Evidencia:** [original](evidencia/VQA-07-original-768x1024-market-hub-tab0.jpg) · [marcada](evidencia/VQA-07-marcada-768x1024-market-hub-tab0.jpg)
- **Componente:** `StreetView.Market.cs`. La cabecera de objetivos ocupa altura fija y el área de lista recibe el resto.
- **Propuesta:** en proporciones anchas, compactar la cabecera o usar 2 columnas de objetivos.
- **Causa medida:** a 720 de alto lógico, lo que va arriba de la lista ocupa 457 y el pie 184; como no entraba una tarjeta abierta (168), todo el Mercado se achicaba al 84 % y reservaba 46 vacíos para desplazar.
- **Estado: CORREGIDO (2026-12-10, sin commit), cabecera compacta elegida por el usuario.** Sólo en pantallas donde la cabecera completa no deja lugar a una tarjeta abierta:
  - el club pasa a la fila de BARRIO y MERCADO;
  - los objetivos pasan a una fila de fichas;
  - la tablet 4:3 queda a ancho completo y muestra la tarjeta abierta y la siguiente.
  - Teléfonos y tablets altas sin cambios. Contrato: `specs/visual-reference.md`.
  - Verificación: EditMode `MarketCompactsItsHeaderOnlyOnShortCanvases` PASS; PlayMode `MarketCompactViewTests` 4/4 PASS (incluye los 9 tamaños de teléfono protegidos, sin compactar).
  - Después: [antes y después](evidencia/VQA-07-antes-despues-768x1024-market.jpg) · [768×1024 Boca](evidencia/VQA-07-despues-768x1024-market-p15-id8-ingredientes.jpg)

### VQA-08 · UX/P3 · Formato de dinero inconsistente
- **Actual:**
  - Sin separador de miles: el HUD (`9542305`), el saldo del Mercado (`$10000000,00`) y el costo para completar (`$2982,50`).
  - Con separador: Chulengo y Cobrar (`$9.542.597,50`) y las insignias (`2.500`).
- **Evidencia:** [Chulengo y HUD](evidencia/VQA-08-marcada-720x1280-victory-p02-id1-chulengo.jpg) · [Mercado](evidencia/VQA-07-marcada-768x1024-market-hub-tab0.jpg)
- **Componentes:** `StreetView.Hud.cs:81` y `:266` (`sim.Coins.ToString()`), `FormatMarketMoney` en `StreetView.Market.cs` y `BadgeNumber` («N0» es-AR) en `StreetView.Badges.cs:42`.
- **Propuesta:** un único formateador es-AR. Hay que revisar que entre en el HUD a 720 px (con 9.542.305 sigue entrando).
- **Estado: CORREGIDO (2026-12-09, sin commit).** Todos los montos usan un único formateador.
  - Monedas con punto de miles, sin centavos. Pesos con punto de miles y siempre con centavos.
  - Cambian el HUD, las tarjetas de mejora, la pizarra, el «+N» de cada venta, el Mercado, los permisos, el Chulengo y Cobrar.
  - Después: [Mercado](evidencia/VQA-08-despues-720x1280-market-level-p12-id6-ingredients.jpg).

### VQA-09 · UX/P3 · Perfil · pantallas altas (19,5:9 en adelante)
- **Actual:** quedan dos huecos grandes sin contenido entre las tarjetas, el objetivo y la cuenta de Google.
- **Evidencia:** [marcada 1440×3200](evidencia/VQA-09-marcada-1440x3200-profile-open.jpg)
- **Propuesta:** anclar los bloques arriba o repartir el espacio de forma proporcional.

### VQA-10 · UX/P3 · Tower Defense · tablets
- **Actual:** el viewport compacto del TD deja franjas laterales uniformes del 12,5 % a 768×1024 y del 5 % a 1200×1920. Pasa en CGT, La Renga, Los Redondos y Luján, durante el juego y en la pausa.
- **Evidencia:** [marcada](evidencia/VQA-10-marcada-768x1024-td-pause-p03-id9-paused.jpg)
- **Propuesta:** extender el fondo (vereda o calle) a los costados. No cambia la geometría jugable.
- **Estado: CORREGIDO (2026-12-09, sin commit), como en los niveles normales, a pedido.**
  - **Qué se hizo:** los cuatro Tower Defense usan todo el ancho en tablet. El mural cede primero, el recorrido y la cocina suben, y las tarjetas del pie se achican con la altura.
  - **Efecto:** en la valla en C el recorrido queda cerca de un 5 % más corto en 4:3 y un 2 % en 1200×1920. Los teléfonos no cambian.
  - **Contrato:** [tower-defense.md](../../../specs/features/tower-defense.md).
  - **Después:** [768×1024](evidencia/VQA-10-despues-768x1024-level-tower-defense.jpg).

### VQA-11 · UX/P3 · Chulengo
- **Actual:** la mitad inferior del pergamino (debajo del medidor) queda vacía en todas las resoluciones.
- **Evidencia:** [marcada](evidencia/VQA-08-marcada-720x1280-victory-p02-id1-chulengo.jpg) (recuadro «Pergamino vacío»)
- **Propuesta:** subir los botones dentro del pergamino o reducir su altura. Es visual; no toca el multiplicador.
- **Estado: CORREGIDO (2026-12-10, sin commit), botones apilados adentro, a pedido del usuario.**
  - MULTIPLICAR arriba y COBRAR abajo, dentro del pergamino y debajo del medidor. COBRAR no se mueve al elegir: el COBRAR final usa el mismo lugar.
  - Se liberó la fila reservada debajo del cartel, que crece en pantallas bajas. Contrato: `specs/visual-reference.md`.
  - Con el cartel más grande, «PREMIO DEL TURNO» pasa a su variante compacta con tamaño preferido menor de 14 (antes 12), para que entre a 600×600.
  - Verificación: EditMode `StreetArtTests` 315/315; PlayMode `VisualQaAuditTests.C_RoundStatesOnCoreSizes`, `CompactVisualCollisionTests` (2) y `StreetPointerTests.VictoryPopupTouchBoundsReturnToSelectorAndBlockBackgroundUpgrades`, todas PASS. El estado posterior a elegir (COBRAR final) no se vio en pantalla; sólo su geometría está probada.
  - Después: [antes y después 720×1280](evidencia/VQA-11-antes-despues-720x1280-chulengo.jpg) · [768×1024](evidencia/VQA-11-despues-768x1024-victory-p02-id1-chulengo.jpg) · [600×600](evidencia/VQA-11-despues-600x600-p15-id8-chulengo.jpg)

### VQA-12 · P2 · Hinchas de casi todos los clubes · todas las resoluciones
- **Actual:** algunos hinchas salen con la parte de arriba de la cabeza cortada en línea recta. Lo reportó el usuario en All Boys el 2026-12-10, en un hincha de la fila de atrás sin globo; la auditoría no lo detectó.
- **Causa raíz:** el juego recorta cada hincha de su plancha con una grilla de celdas iguales (`FanAtlasLayout.SourceRect`), pero en el arte varios dibujos se pasan del borde de su celda. Lo que sobra se corta, y la celda de al lado muestra ese pedazo (pelo o suelas) en su borde.
  - All Boys, plancha de frente: los tres hinchas de la última fila perdían de 20 a 25 px de pelo o gorra (celdas de 418 px).
  - Mismo defecto, más leve: Chicago, Vélez, Ferro, CGT, Independiente, Los Redondos, Racing, San Lorenzo, River, Boca, Huracán y Argentinos, de frente, caminando y en la pelea. La Renga, Luján y las peleas de Independiente, Los Redondos y los clubes con planchas de a pares ya estaban bien.
- **Estado: CORREGIDO (2026-12-10, sin commit), a pedido («Sí, todos»).**
  - **Qué se hizo:** la herramienta [`tools/art/fit_fan_cells.swift`](../../../tools/art/fit_fan_cells.swift) bajó o subió cada dibujo, tal cual, hasta que entra en su celda con 1 px de margen. No redibuja ni escala, y conserva GUID e importación. En las poses que se alternan al caminar, todas las planchas de una misma animación se movieron igual para que el hincha no salte.
  - **Alcance:** 36 planchas. Los dibujos más altos que su celda (algunos de Chicago, Vélez, Ferro, CGT, Independiente, Los Redondos y los de a pares) conservan la cabeza entera y pierden unos px de suela, que ya hoy quedaban cortados en el juego.
  - **Contrato:** [visual-reference.md](../../../specs/visual-reference.md), «Hinchas enteros dentro de su celda».
  - **Antes y después (lo que recorta el juego):** [All Boys, última fila](evidencia/VQA-12-antes-despues-allboys-celdas.jpg) · [en el juego, All Boys y Vélez a 1440×3200](evidencia/VQA-12-antes-despues-1440x3200-allboys-velez.jpg).
  - **Peleas:** las tablas `RiotMetrics4/5/6/7/8/10` de `ClubVisualTheme.cs`, que igualan altura y suelas del hincha de pelea con el normal, se recalcularon con el arte nuevo usando la misma medición de `ClubFanContractTests`. Con el arte anterior, ese cálculo reproduce las tablas viejas.
  - **Verificado:** todas las planchas dan «OK» con la herramienta. Se repitieron las capturas de los 15 niveles en 9 resoluciones: las cabezas salen enteras y desaparecieron las suelas sueltas sobre las cabezas en Chicago y Vélez. Las pruebas EditMode de hinchas dieron 62 aprobadas y 6 fallidas antes de recalcular las tablas. Después no se pudieron repetir en Unity porque MCP no reconectó; la compilación pasó sin errores y las seis tablas se comprobaron fuera de Unity con la misma medición.

## 6. Potenciales (sin confirmar)

| ID | Dónde | Observación | Por qué no se confirma |
|---|---|---|---|
| P-01 | Tutorial de Independiente, tablet 768×1024 | El titular «El Vacío lo entrega…» se ve casi invisible ([marcada](evidencia/VQA-11-marcada-768x1024-tutorial-p09-id4-step0.jpg) vs [1080×2400](evidencia/VQA-11-referencia-1080x2400-tutorial-p09-id4-step0.jpg)). | Una sola captura. Puede ser un fotograma de fundido o la reconstrucción del atlas de la fuente al cambiar de tamaño. Hay que repetirlo. **CONFIRMADO Y CORREGIDO (2026-12-10, sin commit):** los estilos del tutorial heredaban del título un color blanco para «hover»; donde quedaba el puntero (o el dedo), el titular se pintaba blanco sobre el globo crema. Ahora hover/active/focused usan el color normal (`StreetView.Styles`). Prueba `StreetPointerTests.TutorialTextKeepsItsColourUnderThePointer` PASS. [Antes y después](evidencia/P-01-antes-despues-768x1024-tutorial-independiente.jpg). |
| P-02 | Insignias | Se muestra el texto «Progreso local de prueba» cuando no hay sesión de Firebase (`StreetView.Badges.cs:75`). | No se sabe si es intencional en la versión pública sin conexión. |
| P-03 | Camioneros | Aparece un punto naranja suelto cerca de la valla derecha, en la misma posición en varias capturas ([marcada](evidencia/VQA-05-marcada-1080x2400-level-p03-id9-fullstaff.jpg), «Punto suelto»). | Puede ser un indicador del recorrido; no se identificó el objeto. **IDENTIFICADO, NO ES DEFECTO (2026-12-10):** es la flecha de sentido del recorrido (`TowerDefenseModularFenceGenerator.BuildDirectionSigns`, sprite `fence-direction-arrow-v1`), que en la valla en C va sobre el carril derecho apuntando hacia abajo. [Ampliada](evidencia/P-03-flecha-recorrido-camioneros-zoom.png). Sin cambios. |
| P-04 | Tower Defense | Si falla el guardado, el TD queda «en pausa» con un mensaje (`StreetView.Peregrinacion.cs:135`); no se vio un control para reanudar. | Solo se leyó en el código; no se forzó la falla. |
| P-05 | Tower Defense y menús | La utilería de la cocina normal sigue activa debajo de TD y menús (145 sospechas «offscreen-prop»). | No se ve; es un posible costo de rendimiento no medido. |
| P-06 | Niveles normales con cocina activa | El canto del Mozo puede tapar un globo de pedido. | Se observó durante la revisión, pero no se conservó una captura identificable. |
| P-07 | Peleas de Independiente, Racing, San Lorenzo, River, Boca y Los Redondos | La medición de `ClubFanContractTests` (y la de las tablas `RiotMetrics`) lee cada celda espejada verticalmente: para un hincha de la fila de arriba mide el de la fila de abajo. En el juego, cada variante usaría la escala y las suelas medidas en otra. | Se vio al recalcular las tablas (VQA-12); no se comprobó en pantalla al empezar una pelea. |

## 7. Problemas recurrentes y plan priorizado

1. **Antes de publicar:**
   - VQA-02 (regresión de hoy; arreglo chico con test).
   - VQA-03 (legibilidad del TD en teléfonos 20:9, que son la mayoría del mercado).
2. **Pase de tablets:** VQA-01, VQA-07 y VQA-10. Comparten causa: el layout se pensó a 9:16. Conviene decidir si las tablets son soportadas o si se fija un encuadre con márgenes decorativos.
3. **Coherencia de UI:** VQA-06, VQA-08, VQA-09 y VQA-11 son cambios chicos y de bajo riesgo.
4. **Producto:** VQA-04 y VQA-05 (densidad sin tope) requieren decidir si se agrupa visualmente.
5. **Verificaciones pendientes:**
   - Safe area y notch con Device Simulator o un teléfono.
   - ~~Repetir P-01.~~ Hecho: confirmado y corregido.
   - Anuncio real en el teléfono.
   - FPS con 15 trabajadores por rol.

## 8. Automatización y prevención de regresiones

- **Harness:** `Assets/Tests/PlayMode/VisualQaAuditTests.cs`
  - Es `[Explicit]` y de categoría `VisualQA`: no corre con la suite normal.
  - Guarda y restaura el save real, las claves de tutorial, `timeScale` y `runInBackground`, y falla si el save cambió.
  - Suites: `A_ScreensAtEverySize`, `B_EveryLevelCrowdAndFullStaff`, `C_RoundStatesOnCoreSizes` y `D_DensityLadderRoutesAndCover`. Cada una tarda entre 3 y 15 minutos.
  - **Salida:** `Logs/VisualQA/<yyyyMMdd>/<suite>/`, que no se versiona. Por cada captura escribe un JPG y `json/<captura>.json` con métricas de píxeles, SpriteRenderers en pantalla y globos. Además genera `captures.csv` y `harness-errors.txt`.
- **Analizador:** `python3 -I tools/qa/visual_qa_analyze.py Logs/VisualQA/<fecha> --md salida.md`
  - Usa solo la biblioteca estándar.
  - Marca sospechas, nunca defectos: magenta, franjas, sprites faltantes, personajes y utilería fuera de pantalla, superposición de personajes y solapamiento o recorte de globos.
  - **Limitaciones:**
    - Los sprites que se dibujan a render texture (recorrido TD) quedan fuera del chequeo de borde, por eso no detectó VQA-03.
    - Tarda unos 80 s con 560 capturas.
  - Salida de esta corrida: [analisis-automatico.md](analisis-automatico.md).
- **Hojas, diffs y marcas:** `swiftc -O tools/qa/contact_sheet.swift -o /tmp/cs` (AppKit, sin dependencias).
  - `cs sheet <dir> <out.jpg> [filtro]`: hoja de contactos.
  - `cs diff <base> <actual> <out>`: diferencia media y mapa de calor por captura con el mismo nombre.
  - `cs mark <in> <out> "x,y,w,h,texto"`: captura marcada.
- **Línea base:** esta corrida (`Logs/VisualQA/20261209/`) sirve como base. Para una versión nueva:
  1. Correr las 4 suites.
  2. Correr `cs diff Logs/VisualQA/20261209/B-levels Logs/VisualQA/<nueva>/B-levels /tmp/diff`.
  3. Revisar las capturas con diferencia mayor que el umbral.
- **Recomendado:**
  - Agregar regresiones EditMode puntuales a medida que se corrija cada VQA; por ejemplo, el pie de Argentinos sin Fernetero.
  - Correr la suite B antes de cada APK que cambie un nivel o un layout.
