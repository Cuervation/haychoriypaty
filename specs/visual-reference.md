# Visual reference and art direction

> Reading priority: original reference/video analysis below is provenance, not permission to restore old UI/gameplay. Active geometry is [modular kitchen](features/modular-kitchen.md), with Racing+ and original-scene restoration in [active-cooks-mozos](features/active-cooks-mozos.md). Latest dated visual refinements override earlier local presentations; preserve existing artwork, Fernet row, street and the approved button family.

## Excepciones para pantallas con poco alto — 2026-11-20
En partida tradicional, cuando las cuotas del HUD no dejan sitio para los pedidos, se agrupan en una fila; si hace falta, se usan la cara del mostrador y la misma franja para saldo y reloj. No se desplaza a la fila de clientes ni a la cocina. El espacio superior contempla también a quien avanza dentro de la segunda fila visible. En Chulengo cuadrado, el cartel ocupa parte del espacio libre bajo el HUD para que el rótulo del premio quede completo y no lo tape el arte de las monedas. El escudo del pie tradicional se separa de las tarjetas sólo cuando su silueta las invade. Se conserva la composición habitual desde 320×568 y en los formatos 16:9 y más altos probados; no cambian importes ni zonas de toque del pie.

## Moneda de venta sin tapar pedidos — 2026-11-21
En las partidas tradicionales, el efecto de una venta conserva la moneda, su importe y la subida con fade, pero su trayectoria se limita al lado de la cocina respecto del límite proyectado de los pedidos. En formatos cortos queda también debajo de la cara del mostrador, porque esa franja puede contener el HUD compacto. No se mueven los globos, la cocina, las cuotas ni los controles; tampoco se modifica la venta. PlayMode focalizado y Game View real: All Boys a 540×960 y 600×600; Vélez a 610×1356 (`Logs/Acceptance/QA-Selector-And-Sale/`). Dispositivo físico: `NOT_RUN`.

**Ajuste 2026-11-29:** la moneda y el importe de venta empiezan un cuarto más arriba respecto de la trayectoria anterior: la subida es un 25 % más corta (54,45 px a 540×960), con el mismo punto final, duración de 2,2 s y margen respecto de pedidos y HUD. Solo se aplica a partidas tradicionales. PlayMode focalizado: PASS en 540×960, 610×1356 y 600×600; capturas `*-pedidos-y-moneda-recorrido25.png` en `Logs/Acceptance/QA-Selector-And-Sale/frames/`.

**Ajuste de distancia — 2026-11-29:** la moneda y el importe arrancaron un 20 % del recorrido anterior más arriba: la subida pasó de 54,45 a 43,56 px a 540×960 (60 % del recorrido original). En esa revisión no se movió el punto final y se conservaron los 2,2 s y el fade. PlayMode **PASS** en 540×960, 610×1356 y 600×600; capturas de Game View `*-pedidos-y-moneda-recorrido60.png` en `Logs/Acceptance/QA-Selector-And-Sale/frames/`.

**Moneda sobre los pedidos, alineada con la entrega — 2026-11-29:** en niveles normales, el centro de cada moneda tiene exactamente la X del servicio durante todo el vuelo; no se corre hacia el centro aunque tenga cuotas encima. Mantiene su subida vertical, 2,2 s y fade. Si hace falta, se acomoda sólo la altura para dejar libre el HUD en esa columna; los pedidos que avanzan se dibujan delante. Cuando no hay lugar para todo el vuelo encima de la fila, conserva la ubicación del lado del mostrador sin cambiar X. A la derecha del todo, sólo el importe cambia de lado. PlayMode **PASS 2/2**: X de ventas reales e independiente del HUD en cinco columnas de Huracán, 540×960 All Boys, 610×1356 Huracán y fallback cuadrado 600×600 All Boys; prioridad del pregón preservada. Capturas de Game View `*-moneda-x-de-entrega.png` en `Logs/Acceptance/QA-Selector-And-Sale/frames/`.

**Orden de capas — 2026-11-29:** en los niveles normales, los globos de pregón de trabajadores se dibujan por delante de la moneda y el importe de venta si se superponen. Los globos mantienen sus posiciones, frases y duración. Tower Defense no dibuja ese efecto de venta. PlayMode **PASS 2/2**: solapamiento por píxeles (All Boys 540×960) y ciclo de pregón en All Boys/Boca; Game View `campaign-pregon-delante-de-moneda.jpg` en `Logs/Acceptance/QA-LaRenga-Depth/frames/`.

## Source of truth

The supplied 30-second Food Fever video is the primary audiovisual reference for this milestone, with the user's detailed prompt specifying dynamics not visible in sampled frames. The user's attached gameplay screenshot, stored at [../Assets/Art/Reference/gameplay-layout-reference.png](../Assets/Art/Reference/gameplay-layout-reference.png), is the retained scene composition/style reference. Consult it before designing or changing any screen, character, object, sprite, or animation. Use it for its casual 2D cartoon language and readable vertical layout only; never reproduce its exact characters, illustrations, interface artwork, or assets.

### Ferro public ground / opposite sidewalk reference — 2026-10-31

The follow-up request allows **one** very thin Ferro sidewalk with a curb directly below the mural. Reuse a narrow wall-foot/tile/curb slice from Ferro's existing background and cap its rendered height at **25 screen pixels**, independently of display width. Do not draw the former broad 104-unit sidewalk/curb/road crop or introduce a second curb/texture transition farther down; the shared street remains continuous below this single far-side strip. Preserve mural, queue, counter, workers and gameplay geometry. Los Redondos' separate sidewalk treatment is independent and unchanged.

![Primary gameplay style and layout reference](../Assets/Art/Reference/gameplay-layout-reference.png)

## Audiovisual evidence and composition

The supplied MP4 is VP9, 1080×1920, 60 fps and 29.9667 seconds. The parent decoded all 1,798 samples: unique frame indices 0–1797 with none missing and 1,785 distinct frame hashes. The first browser seek/canvas capture incorrectly repeated the initial frame; it was a capture defect, not a static video. Visual review used a contact sheet at one-second intervals 0–29 plus full frames at 8 and 20 seconds; decoding every frame is not a claim that each was visually inspected separately.

| Time | Verified visual observation |
|---|---|
| 0–3.5 s | White price panel, blue header, Burger Price slider and green Start. Displayed prices include $0 initially, $52 around 1 s, $35 around 2 s and $5 around 3 s; these do not establish the slider's maximum. |
| ~3.60–3.817 s | Price panel closes with an animated transition. |
| 4–7 s | Customers enter and group: roughly twelve moving customers at 5 s, seven front-row 999 orders at 6 s, then 21 visible orders in seven columns/three rows at 7 s. |
| ~4–8 s | One chef starts on the right, walks down-left toward the product station (~6.6 s), then toward the left counter (~7.5 s). At 8 s the first order reads 998 with a $5 coin indicator; Speed is available, Cook still unavailable. |
| 10–29 s | First counter reads 996 at 10 s, 987 at 20 s and 978 at 29 s. Both upgrade buttons are available by 10 s; prices remain $5/$15. Chef walking/carrying is visible, including burger carrying during later frames. |

Only one chef appears; no purchase, finished customer departure, mixed-product order or level transition was demonstrated. Do not infer a complete physical round trip for every decrement from the roughly once-per-second counter changes: the user explicitly requests handoff-gated decrements/revenue, coordinated extra workers, the seven products and progression as extensions. Prices/demand correlation is requested, not experimentally established by this clip.

Normalize the observed 1080×1920 composition to a 540×960 logical safe-area canvas: signs occupy left/right top bands; customer feet approximately y310/240/170 in three rows; horizontal counter top y314/bottom y384; handoff worker feet around y400; worker floor y400–585; station pickup y578 with worker feet capped near y585; large management controls y675–855. The video shows signs at normalized y.01–.14, bubbles/crowd y.066–.325, counter y.325–.40, worker floor y.40–.60, stations y.59–.65 and stage foot near y.715. Speed spans x.16–.47 and Cook x.53–.84, y.695–.89. Preserve this functional hierarchy and scale without copying illustrations. Camera is fixed, frontal and slightly elevated, showing ground/object tops: not pure top-down, isometric or 3D. On tall portrait displays, extend the visible street vertically through the safe area while preserving one uniform scale for sprites and matching touch coordinates; do not leave solid letterbox bands or crop interaction controls.

## Startup splash refinement — 2026-10-26

Use the clean full-screen Floresta cover (`street-cover-user-v5`) and animate the separate existing circular logo (`street-logo`), not the older cover with an integrated wordmark. The logo appears with a centered elastic pop (overshoots briefly and settles at its original size), then receives two diagonal white shine sweeps. At 540×960 logical resolution, preserve the reviewed composition: logo centered around (270,450), status line at y=851 with 14px bold white Google Sans and dark outline, and a bottom-center 95×28 cyan capsule at y=882 with white rim, dark shadow, and moving diagonal highlights. Show three phrases in sequence, all with the same 14px style: “PRENDIENDO LAS BRASAS...” from 0 to 1.35 seconds, “LA HINCHADA ESTÁ LLEGANDO...” from 1.35 to 2.7 seconds, then “¡QUE EMPIECE LA FIESTA EN EL BARRIO!” until the four-second splash ends. The fill follows the existing four-second unscaled splash timer and is a presentation cue, not a report of asynchronous asset-load completion. Preserve the existing four-second duration, hub navigation and input gating.

**Validación 2026-10-26:** la secuencia corregida de tres frases pasa la comprobación estática del método real en 0, 1.349, 1.35, 2.699, 2.7 y 3.999 s; en esa revisión usaban el estilo compartido de 19px y se conservan los 4 s. En el intento anterior, el retest Unity EditMode estuvo **BLOCKED** por errores CS0136 ajenos al splash en `StreetView.LevelSelectorPresentation.cs` (variables width/height, líneas 210/215); no se modificó ese trabajo. La prueba EditMode de la versión anterior de dos frases había pasado, pero no valida este cambio. En aquel momento la captura Game View nueva quedó pendiente: el intento headless midió 321 px frente a los 1080 requeridos. La previa Unity a 540×960 contenía solo dos frases y no demuestra la secuencia corregida de tres; no presentarla como captura nueva ni de dispositivo.

**Tipografía posterior (2026-10-26):** reducir un 25% respecto de 19 unidades; `GUIStyle.fontSize` es entero, por eso se redondea 14.25 a 14 (26.3% menor). Las tres frases conservan un estilo común y los mismos tiempos. **Validación:** EditMode `StartupCoverAndTitleLogoAreReadyForAndroidSplash` **PASS (1/1)** en copia aislada del checkout activo; Full Game View 540×960 **PASS visual acotado** desde copia aislada de previsualización con el mismo texto, tiempos y tratamiento: las tres frases se ven centradas, sin recorte ni solapamiento con la barra. Capturas y GIF: `/private/tmp/hcyp-three-phrases-14px-20261026/captures/`. No es captura del checkout activo ni prueba de APK/teléfono.

## Required direction

- 100% 2D mobile cartoon: small expressive supporters with oversized heads, rounded shapes, vivid colors, clean dark contours, consistent proportions and fluid simple animation.
- On startup, hold the fully visible supplied Floresta cover for at least 4 seconds, then reveal the separate Hay Chori y Paty logo with a brief warm light flash and hold it fully visible for at least 4 more seconds. Only then show glossy blue Jugar/Salir buttons with white dark-outlined comic lettering, inspired by the supplied blue NEXT reference (original geometry, not copied pixels). Keep the cover/logo/menu until a choice; Jugar starts gameplay directly, Salir exits.
- Fixed portrait camera. No overhead stall signs/roof or upper stadium. Preserve the mural wall and original artwork, while allowing its existing matching neighborhood scenery to continue upward behind the HUD; keep a broad unobstructed customer street behind a counter-only stall. Keep dense standing supporters above a horizontal separating counter; show order bubbles only for visual queue rows 0–1 (nearest the counter), while every row retains its characters, with no patience bars or countdowns. Moving workers stay in the open lower playfield, product stations below and large hire/upgrade controls at bottom; retain automatic side condiments. Replace the cream footer beneath the cook floor with a dark illustrated wooden zócalo matching the existing stall wood; keep existing pennants intact above it and adapt the wood crop without distorting its grain across safe-area ratios.
- Floresta public sidewalk, across from All Boys: preserve the recognizable real mural’s painted composition, footballer rows, windows, neighborhood buildings, justice portraits/inscription and corner AB oval/shield/memorial motifs. The latest mural-top requirement supersedes the former top-edge crop: continue matching existing neighborhood pixels only above the original mural, behind the HUD; do not move, crop, repaint or deform the original mural, and add no upper stadium facade or floodlights. Render as hand-drawn game art, not pasted photo texture; exclude photo watermarks, @handles and advertising. Do not imply indoor stadium service; other gameplay-art references are still style-only.
- In level 1, supporters rotate through nine original black/white/gray/cream All Boys-inspired outfits as complete, integrated body sprites: separate 3×3 atlases provide front-facing cheer and matching side-walk poses, and a 6×3 paired-pose timeout atlas preserves those same nine outfits during both angry riot poses. In level 2, use eight original green/black/off-white Nueva Chicago supporter outfits integrated into their full-body front, matching profile-walk and paired angry/stick-swing timeout sprites. The same customer ID must select the same outfit in the regular crowd and the trifulca. Apply this rule to every future team: team-specific riot sprites keep each fan’s normal integrated outfit; never use a separate mismatched riot wardrobe or layer garment PNGs over bodies. Blue, pink and brightly colored goalkeeper candidates stay out of the crowd. Preserve distinct identities and animation. These are original cartoon interpretations, not exact retail-kit reproductions.
- Grill must read as an Argentine iron street parrilla with embers, chorizo and bread, not an industrial kitchen. Condiments are an automatic stop; there is no seating.

## Do not

Use photorealism, 3D characters, generic indoor-restaurant styling, seated diners, unapproved menu items, or literal copies of the reference's protected visual assets.

## Retained legacy assets and new milestone

Historical prototype assets: `Assets/Art/Placeholder/Resources/floresta-background-v2.png` is an empty original cartoon Floresta sidewalk/stadium-perimeter backdrop; `floresta-atlas-v2.png` supplies distinct black-and-white supporters, Argentine iron parrilla/embers/chorizos, cooler, condiment table, chori/Coca icons and a red-apron vendor. The atlas has seven vendor poses: idle, two walk, two cook and two serve frames. Simple 7 fps frame animation and view-only movement respond to actual round work/deliveries; hired sellers have separate working positions. Live customers, order icons and patience bars replace the old baked crowd, with up to twelve visible orders in two rows.

The atlas generator did not produce an exact geometric grid: PrototypeView uses reviewed individual pixel bounds at authored 1402×1122, not equal cells or imported texture dimensions. Import with NPOT resize/mipmaps off, alpha transparency and uncompressed max2048. Keep all art **provisional and swappable**, not a final-art or device-performance claim. Earlier plate/seller/atlas files and their metas are preserved but no longer consumed by the active view.

Editor screenshots reviewed at 540×960 (9:16), with player reference settings 1080×1920. For the historical0.1.0 prototype, Android safe-area fitting and native touch buttons were reviewed on the API36 emulator at1080×2400 (see features/android-prototype.md); physical hardware/other cutouts, sound, animation polish and final balancing remain later checks. Use async MCP screenshots (`include_image=false`) and inspect the resulting file: the v10 inline capture path can fall back to camera-only imagery (omitting IMGUI) and leave Play paused.

The new milestone requires original commercial-style backdrop, characters, all seven catalog products/stations, order/UI/coin effects and directional movement/carry/pickup/handoff states. Generated files and cropped bounds must be documented only after they actually exist and are reviewed/imported. No final-art, animation or performance completion claim follows from a generation request. Keep art swappable and preserve existing files/metas. See [street automation acceptance](features/street-automation.md).

Historical generation prompts/method: see `Assets/Art/Placeholder/GenerationPrompts.md`.

### Full-sequence count measurement

All 1798 frames were decoded without missing indices; source is 60 fps / 29.9667s (not exactly 1800 encoded frames). After crowd settlement, a binary digit-template comparison checked every frame in the first customer counter, using visually verified templates and five stable frames per change. The displayed order decreases from999 to977 by the last frame:22 unit decrements, approximately1.02s between changes. Approximate animation-onset events:7.95s→998,8.95→997,9.983→996,11.017→995,20.217→986,28.383→978,29.383→977. These are image measurements, not access to Food Fever internal logic. The worker visibly carries a burger away from the counter later while the count keeps changing; do not invent a new full station roundtrip for each observed decrement. The requested game must nevertheless gate each unit/revenue by its real handoff.

Private analysis evidence (ignored, not gameplay art or GitHub content): `Logs/ReferenceAnalysis/{status.json,metrics.jsonl,index.json,quantity-analysis.json,contact-00.png,contact-10.png,contact-20.png,transitions.png}`. Decoder used installed browser WebCodecs VP9 and a temporary loopback server; no packages installed or video sent externally.

## Historical Street art — imported and reviewed before the open-street update

Historical `Assets/Art/Street/Resources/street-background-v2.png` (940×1672) places the All Boys perimeter, original stall signage, counter and Argentine sidewalk in the measured functional bands. `street-characters.png` (1254×1254 RGBA) contains16 original worker/fan poses; `street-items.png` (1402×1122 RGBA) contains the seven products, parrilla/cooler/condiments and management/coin/order sprites. StreetView uses individually reviewed16/20 pixel rectangles, not assumed grid cells. NPOT resizing/mipmaps off; uncompressed max2048 and Android RGBA32 overrides.

Actual reviewed Game-view evidence: ignored `Logs/Acceptance/street-layout-final.png`. Generated method/prompts: `Assets/Art/Street/GenerationPrompts.md`. Directional frame walking and state-driven pickup/carry/handoff, moving/receiving fans and sale effects are active, but additional frame polish/audio and distinct four later-club illustrations remain pending. Original background v1 and all existing metas are retained.

## Historical first Floresta opposite-wall mural interpretation — 2026-10-04

User-supplied All Boys mural photo is a location/composition reference, not a source to trace. The historical versioned `Assets/Art/Street/Resources/street-background-mural-v3.png` replaces only the previously blank far stadium wall with original monochrome cartoon supporter art, retaining the composed stall, road/sidewalk, foreground play area, controls-safe area, and all other scene elements. Existing `street-background-v2.png` and its `.meta` remain untouched. New import settings match the old background (NPOT resize/mips off; Android texture override retained). See `Assets/Art/Street/GenerationPrompts.md`. Imported and reviewed in Main's Play-mode Game View at the start menu; screenshot: ignored `Logs/Acceptance/Mural/floresta-mural-menu.png`.

## Parrillero appearance — 2026-10-03

User photo is appearance reference, not graphic style: very overweight adult, dark wavy hair/light stubble, fuller cheeks and double chin, matched face/body skin hue, bare shoulders/arms/back (no shirt), dirty white bib apron with grease/charcoal stains. Visible role is **Parrillero**, not Cocinero. Original cartoon likeness, no copied photo/logo/tattoo. Preserve existing fans, 2D composition and seven products.

New transparent16-pose atlas and hire portrait: Assets/Art/Street/Resources/street-parrillero{,-icon}.png. Reviewed independent bounds in Assets/Art/Street/parrillero-poses.json; exact built-in prompts in ParrilleroGenerationPrompts.md. Real MCP import16namedSprite, original dimensions/alpha/AndroidRGBA32 and foot pivots verified;3/3art and1/1affected pointer checks passed. Actual editor Game-view capture reviewed in Logs/Acceptance/Parrillero/parrillero-final.png: profile walk and matching portrait/Parrillero label. Native visual check pending; no device-performance claim.

Diagonal walking extends this same identity through a separately versioned transparent4×2atlas: four quarter-view directions, while the original sixteen-pose sheet and its GUID stay unchanged. (2026-12-14, on request: the cook coming back diagonally looked like he was skating) Both strides of each direction are drawn with the same foot forward, so the free-hand diagonal walk goes stride → feet together under the hips → stride → feet together, for parrillero, premium and mozo. The in-between sheet `street-parrillero-diagonal-passing-v1.png` keeps the source layout and is derived from the same art (no AI) by `tools/art/make_cook_diagonal_passing.swift`. Drinks servers already had their own in-between step; carrying poses are unchanged. Bounds/import settings and gait selection are tracked in the [street-automation feature spec](features/street-automation.md); in-engine visual confirmation remains pending.

Face references: user supplied four photos and explicitly selected the drawn adult-face variant; retain its eyes/nose/toothy smile while making cheeks/jaw fuller and matching face/neck skin palette to body. Do not revert to giant-eyed alternate or photographic head. Selected sheet1315x1197 and portrait1315x1196; previous character files and GUIDs retained.

## Large street parrilla — 2026-10-04

User supplied two real crowded sidewalk-grill photographs as ambience/object-scale references, not graphic style or copied assets. Replace tiny individual BBQ presentation with one original long black-iron parrilla, dense rows of visible chorizos, charcoal/embers and pan francés rolls (not hamburger buns). Do not show a duplicate floating choripán badge over the grate. Preserve casual2D cartoon, frontal slightly elevated view, existing supporters/Parrillero/UI/safe-area and seven-product limit. In Floresta the parrilla spans nearly the full station row; when drinks unlock, keep one shared hot-food grill plus the original separate drink stations. The grill-only change initially kept pickup anchors/automatic handoff, recipes, coins and pacing unchanged; the later serving-table requirement below reroutes only choripán pickup.

- [x] Original transparent large-grill sprite imported with consistent style/alpha.
- [x] Actual Game-view grill visibly proportionate, no HUD/button/path obstruction; affected art/input and pending first-level rules verified.
- [x] New APK built/verified only; explicitly no phone connection/install/launch this turn.

Integrated original2172x724RGBA Resources/street-parrilla-large.png with NPOT/mipmaps off, uncompressed4096/AndroidRGBA32. Real9art checks passed in41-case targetedEditMode job;11pointer checks passed. Actual1080x1920Game-view captures reviewed for Ready/FlorestaPlaying/seven-products: loaded full-width grill, clear HUD/buttons and drink stations, unchanged worker anchors; exact editor progress restored after stoppingPlay. Evidence ignored under Logs/Acceptance/LargeGrill/. Exact prompt retained in Assets/Art/Street/GenerationPrompts.md.

*(Histórico: desde el 2026-12-15 `street-parrilla-large-v2.png` está en `Assets/Archive/Street`; la cocina modular dibuja su propia parrilla.)* Current pan-francés art is the versioned `street-parrilla-large-v2.png` (same2172x724 canvas and Android importer settings); the original asset/GUID remains preserved. The four round buns were replaced by four long French rolls, and the first-product floating badge above the grill was removed. Later product badges/name labels remain only where they do not overlap the serving table added below.

APK0.2.3/code5 succeeded363.11s,0errors/3warnings; signature/package/ABI verified. Not installed or run natively by explicit user request; physical visual/FPS validation remains pending.

## Parrillero serving table — 2026-10-04

Place an original worn wooden trestle/caballetes table beside the foreground edge of the parrilla. The tabletop is laden with ready-to-serve Argentine choripanes in pan francés, not loose sausages or hamburgers; add restrained scuffs, grease marks and crumbs to make the work surface look used. Keep the game's warm, strongly outlined 2D cartoon treatment and transparent sprite background. In the current 540-wide layout it sits low on the left, visually adjoining/overlapping only the near edge of the grill; do not cover the drink stations or the lower upgrade buttons. The Parrillero's chori pickup point is at the table's right edge so he visibly steps over to fetch sandwiches; the existing other product-station positions remain unchanged. Do not change the grill recipe, delivered-unit accounting, queue, or prices.

The original sprite, prompt, SHA-256 and fresh Unity importer metadata are recorded in `Assets/Art/Street/GenerationPrompts.md` and `Assets/Art/Street/Resources/street-serving-table-v1.png.meta`.

- [x] Resource is drawn beside the grill and product-zero worker path targets the serving table.
- [ ] Unity import/Game-view composition, small-screen readability and path clearance reviewed.

**Validation:** No Unity or test execution; the user asked not to test until requested. No APK.

## Selected startup artwork — 2026-10-04

The user selected the supplied portrait cover and transparent title logo, retained unchanged as `Assets/Art/Street/Resources/street-cover.png` and `street-logo.png` with new preserved metas. Follow the explicit requested cover→logo/light-flash sequence; the latest WhatsApp clip itself was not visually inspected, so do not claim frame-matched reproduction. The original reference direction still governs gameplay art.

Real 1080×1920 Game-view captures reviewed: ignored `Logs/Acceptance/Intro/{cover,logo-flash,ready}.png`. The separate representative `wardrobe-floresta.png` records the previous 15-look rotation; the user later rejected its bright supporter colors. The current nine-look monochrome selection has not had a new Game-view review or test. Native/device appearance remains unverified until requested installation.


### Blue startup menu — source update, validation deferred (2026-10-04)

StreetView authors the cyan→blue capsule/edge/gloss/shadow as one runtime texture, released on disable; cover/logo remain unchanged. Menu uses bundled Luckiest Guy Regular (Astigmatic/Brian J. Bonislawsky), white uppercase JUGAR/SALIR and an eight-direction dark outline. Official source: https://github.com/google/fonts/tree/main/apache/luckiestguy; Apache 2.0 license retained beside Resources/Menu/LuckiestGuy-Regular.ttf. New flow/visuals have not been tested or reviewed in Play/device; no new APK by explicit user instruction.


### Floresta price-popup removal — source update (2026-10-04)

Level 1 must never show a price popup, including the old read-only $5 card. Ready keeps only a blue JUGAR action and unlocked-level navigation over the existing scene; startup Jugar still starts directly. Later-level price panels remain unchanged. Visual/runtime checks deferred by user.


### Visible FIFO advance — source update (2026-10-04)

When a supporter departs, existing supporters directly behind advance along their same column before a new arrival takes the last place. Reuse original walking poses; preserve clothing/customer identity and visible order bubbles while advancing. Draw depth uses actual feet positions during movement rather than future row targets. Never animate a newcomer jumping ahead or a rear customer receiving service past the front. No new art/layout; Play/device visual review deferred.


## Open crowd street and counter-only stall — 2026-10-04

Current source selects `Assets/Art/Street/Resources/street-background-open-street-v4.png` (940×1673, opaque). Built-in ImageGen edited the existing original v3 backdrop: mural reaches the top edge with no upper stadium/sky/floodlights; roof, HAY CHORI Y PATY header, hanging chalkboards and tall support poles removed. The expanded empty street behind the counter now spans roughly image y180–548 for the three customer rows; counter top/front retain approximately y548–655, equivalent to logical y314–376. Foreground worker sidewalk, right automatic-condiment bench and lower blank HUD band remain in their established bands.

StreetView removes the two obsolete upper sign-product overlays; individual order/product bubbles remain. No customer/worker/station/GUI input anchors changed. Previous backdrop files/GUIDs retained. New meta inherits NPOT/mips off, max2048 and AndroidRGBA32 from v3, with fresh asset/Sprite GUIDs and full940×1673 bounds. Exact built-in prompt/provenance retained in `Assets/Art/Street/GenerationPrompts.md`.

New image visually reviewed as a static asset only, not a Game-view capture. No tests, Play, APK, device or Unity import/compilation confirmation by the standing user instruction.


## Waiting crowd motion — source update (2026-10-04)

Use the existing four original cheering fan identities, not a cycle through different people. Add small breathing/stretch, foot-pivot sway/weight shift and intermittent double bounces with customer-specific phases/rhythms. Keep amplitudes modest in the dense queue; transform the Floresta garment with the body and restore the view matrix before drawing fixed order/quantity indicators. Existing walk/advance/receive/exit states remain distinct. Animation follows simulation time without changing customer anchors, FIFO or deliveries. No new raster art; actual Game/device readability and motion review deferred (no tests/Play/APK).


## Presentation logo as app icon — source update (2026-10-04)

User selected the existing transparent Hay Chori y Paty intro logo as application icon too. Keep its original pixels/lettering and intro unchanged. Unity default/Android legacy-round slots reuse the texture; adaptive Android branding uses a build-only native XML inset over a matching cream background, with no repainting or new raster art. Full-badge fit/readability in actual launcher masks remains pending; no tests/Play/APK or device update.


## Gold-only currency and historical top-corner HUD (superseded layout) — source update (2026-10-04)

Original transparent `Resources/street-coin-gold-v2.png` depicts choripán and paty/burger embossed on one coin. Latest user clarification requires100%gold tones only: food/ribbons are gold relief, without red/green/blue/white enamel or flag accents. Colored generation draft was not integrated. Preserve the2D cartoon silhouette, alpha and original assets/metas. Use it for the upper-left coin balance and actual delivery-income effect.

Upper-right shows choripán plus actual sales/1000in Floresta (100/1000example); later levels retain their actual goal/generic progress marker. Slim sprite-backed blue/cream32px panels fit logicaly4–36, above rear-row bubbles beginningy38; coin silhouette fitsy3–37. Existing safe-area transform, crowd/stall and button anchors stay; countdown remains lower. Static art/source review only: actual small-size readability/alignment/import not yet verified; no tests/Play/APK.


## Full-screen startup and consistent Parrillero — 2026-10-04

Latest user request supersedes preserving the original cover character: no top/bottom letterbox bands during presentation/menu. Full-screen decorative background center-crops proportionally to physical dimensions, while logo/hero/Jugar/Salir retain safe-area placement and input alignment. Reuse the exact game`street-parrillero-icon.png` portrait (not redraw/generate another face), with its wavy dark hair, distinctive broad nose/eyes/toothy grin, light stubble, very heavy bare arms, dirty white apron and grill tattoo. The original logo and4+4second timing remain; gameplay layout is untouched. Generate only a versioned background without the old foreground man, consistent cartoon street-stall/night-stadium ambience and food counter, no baked text/logo/UI. Previous cover/portrait/logo assets/metas preserved.

Implementation reviewed in actual1080×1920and1200×2670Game-view menus: full-screen scene behind the literal unchanged portrait, no old hero, original title/menu. Original selected assets/metas untouched;17art/13pointer checks passed. Screen captures remain ignored`Logs/Acceptance/IntroFullScreen`; no new mobile build by explicit project-only user choice.


## Unified upper status bar — source update (2026-10-04)

User's attached compact glossy cartoon HUD is style/layout inspiration only; do not copy its art. Current HUD uses an original amber/brown rounded continuous frame with recessed capsules: gold-only game coin/balance left, clock/countdown center, choripán and actual Delivered/Goal in green right (generic progress marker in later levels). Use bundled Luckiest Guy white numbers with dark outline, no wrapping, and fit each value to both its slot width and height. Time is simulation-derived remaining time rounded up as m:ss, clamped at zero; remove the old lower Tiempo label.

The decorative bar runs edge-to-edge across the physical screen width; its outer rim has no horizontal inset. On tall cutout phones, keep the centered camera channel clear, then use the entire lower blue clock capsule for the m:ss countdown (logical x202–326, y35–67) instead of a narrow right-hand text slot. Other live counters avoid the camera channel while the bar background remains continuous behind it. Give the right sales capsule extra room; the paired product icons identify Level-2 counters. Keep interactive anchors and the street layout unchanged. Runtime texture is generated once per enable and released on disable; no copied/reference artwork, new asset imports or packages. First-level goal remains200/120seconds.

- [x] Source renders all three live indicators in the new top bar and removes lower timer.
- [ ] Unity compilation and Game-view/device review confirm readability, alignment and no rear-order/cutout overlap.

**Validation:** Targeted static geometry/countdown/source review only; Unity readiness ping unanswered. Added focused HUD geometry, countdown and texture-lifecycle fixtures, not executed. No APK.


## Recognizable real mural and stadium-corner layer — 2026-10-04

Latest user asks a substantially closer cartoon interpretation of the supplied real street mural, adding optional corner imagery. Use the actual horizontal black/white painted-wall composition: rows of players/history figures, barred windows, grouped standing team, neighborhood architectural outlines, three justice portraits/outstretched figure and FLORESTA POR JUSTICIA. Add the blue/white AB oval with small pitch, C.A.ALL BOYS shield/circular monograms on a left wall return and secondary black/white sneaker memorial on right. No social watermarks, ad banner, phone number, upper building/sky/roof or baked gameplay objects.

New original Resources/street-mural-real-v5.png is940×1673RGB, preserved byte-for-byte with fresh inherited meta. ImageGen's full plate shifted lower scenery in both drafts, so StreetView consumes only its wall source rect(0,0,940,234), stretched into logical(0,0,540,106) over the retained v4 base. The overlay extends through the full original v4 mural band so that the old mural does not reappear as a second strip underneath. Everything belowy106 keeps exact original v4 road/counter/foreground/cream panel pixels and all existing live-character/HUD/input anchors. No raster cropping/resampling/export; this is a native renderer layer. Text will be small at gameplay scale and partially occluded by live fans; actual small-size readability remains pending.

A later report found the wall still looked cut/restarted. The current Level-1 renderer takes source(0,0,940,280), including the full lower wall edge/coping rather than ending at234px, and lays it as one continuous strip through logical(0,0,540,118). It fully covers the former v4 wall band; the existing street/counter/foreground and gameplay anchors below remain untouched. Verify the perceived seam visually in Game view/device when the user authorizes testing.

- [x] Recognizable mural/corner art generated, visually reviewed and integrated as wall-only layer with original lower background retained.
- [ ] Unity import/compilation, focused asset/layer fixtures and actual dense-crowd/safe-area visual review pass.

**Validation:** Static PNG dimensions/RGB/hash/metas/reference/crop bounds and source/diff checks only. UnityMCP loopback transport unavailable; no editor/player/tests/device validation or APK.


## Cartoon location caption and All Boys crest — 2026-10-04

Replace bottom default-font location label with centered uppercase bundled Luckiest Guy lettering, white fill and dark outline, no wrapping and fit-to-width for longer later-location names. In Floresta only, display unmodified existing club-hosted All Boys shield at left as one centered icon+caption group. Preserve shield silhouette/aspect/black-white colors and exact lettering; do not generate an invented crest. Later locations get same font with no All Boys mark. User explicitly requests this identifiable badge; record third-party provenance without claiming license/endorsement.

Playing footer logical(45,886,450,38); Ready footer(43,884,454,26), below team stats and above level-navigation buttons startingy912. Badge is decorative and has no touch action. Preserve intro/logo/app icon, upgrade controls, HUD/mural and simulation. Exact source/hash retained in Art/Street/GenerationPrompts.md.

- [x] Font/outline and original club shield wired for both Floresta Ready/Playing; later captions have no incorrect shield.
- [ ] Unity import/compilation, focused art/layout fixtures and actual phone-scale/bunting/readability review pass.

**Validation:** PNG/hash/meta/layout/source/static diff only. UnityMCP transport unavailable; no tests/Play/device or APK.


## Current visual validation — 0.2.6/code8 (2026-10-04)

All current Street art/HUD/mural/footer fixture cases passed within82/82EditMode;15/15PlayMode validates affected lifecycle/input/viewport paths. Two actual1220×2712Motorola gameplay screenshots reviewed: readable unified top coin/time/sales200bar clear of rear bubbles, recognizable wall/corner motifs partially occluded as intended by live fans, same wide road/counter, French rolls/no floating grill badge, readable comic Floresta label and original crest clear of team stats. At this validation checkpoint, upgrade cards/shoe were pending selection; the user has since selected the Parrilla Criolla treatment below. Native presentation/Salir/launcher mask and performance are not checked by these gameplay captures; earlier full-screen editor menu evidence remains separate. Latest test/build/install evidence and limits infeatures/android-prototype.md and ignoredLogs/Acceptance/Current.


## Full-screen gameplay viewport — source update (2026-10-04)

The follow-up to the already-full-screen intro/menu now removes the solid bands during Playing/Ready gameplay as well. Fill the complete safe portrait viewport by deriving logical height from its aspect and extending the street vertically; keep sprites, lettering and touch targets uniformly scaled, without clipping gameplay controls. The backdrop fills the expanded portrait and may crop only outer scenery at narrower ratios. HUD remains at the top; cards/footer/navigation track the lower edge. Do not interpret previous0.2.6 phone captures as validation of this refinement. Focused33art/layout EditMode and17pointer PlayMode cases passed; no new APK/native visual review yet.


## Parrilla Criolla upgrade cards — 2026-10-04

The user selected the wood-and-forged-iron **Parrilla Criolla** card option from the supplied concept board. Use one original reusable blank plaque for both upgrade controls: warm wood, dark riveted iron frame, dark/gold round medallion well on the left, broad brass price plate on the lower right. Keep title/price/coin/live details out of the artwork. For **Velocidad**, draw three forward/right chevrons in the medallion instead of the rejected shoe and show the current multiplier alongside the next `+10%` in a compact live status row beneath the title. For **Parrillero**, reuse the existing matched Parrillero portrait and show the current team size in the same row. Remove the redundant standalone team/speed footer. Preserve dynamic gameplay costs and gold coin; reserve enough room for four digits (up to $2800), and keep `MAX` at caps. This is a presentation/layout change only; do not alter cost tables, purchase rules, economy or touch actions. Both cards have independent full-card buttons and remain clear of the grill.

Source assets/hashes/import settings/prompts are recorded in `Assets/Art/Street/GenerationPrompts.md`. Cards occupy logical `(28,710,234,120)` and `(278,710,234,120)`; price text is fitted to its plaque, while all text remains live GUI content.

- [x] User selected wood/iron card style; forward speed chevrons replace the shoe; helper portrait and coin stay consistent with existing art.
- [x] Four-digit price fitting and nonoverlapping card/touch bounds have focused fixtures.
- [ ] Focused Unity import/GUI layout and pointer checks pass; inspect actual screen-size readability when an editor Game view is available.

**Validation:** Pending focused editor tests. No APK build or phone install is part of this source update.


## Full-body cover Parrillero and matched skin tone — 2026-10-04 refinement

Latest user request supersedes showing the literal waist-up hire portrait as the visible cover hero. Use the new versioned transparent head-to-shoes cover-only Parrillero, guided by the portrait face and actual gameplay body/style/palette. Match the base hue across face, ears, neck, arms and hands; do not leave a lighter/pinker face tint. Keep his selected smile, wavy dark hair, large build, stained white apron, tattoo, shorts and both shoes. The existing portrait and gameplay sprite atlas are unchanged. Position the full-body art in a dedicated left-hand slot beside the original title logo so the figure is not occluded by the badge; combined group remains centered. Preserve the existing no-hero stadium/stall image, full-screen crop, title identity and timing, blue JUGAR/SALIR controls and hit areas.

- [x] Full-body cutout generated and stored at Resources/street-cover-parrillero-full-v1.png with transparent alpha and fresh Unity meta.
- [x] Generated portrait visually checked: face/arm median colors align, and all extremities are inside the canvas.
- [ ] Unity resource import and portrait/tall-screen menu view are reviewed.

**Validation:** No Unity import, test, Play/device view or APK in this source update.


## Edge-to-edge gameplay and clear Floresta pickup lane — 2026-10-04

Latest physical screenshot supersedes the prior safe-viewport-only fill: the camera clear color must not show as a gray upper strip. Draw scenery over the whole physical display before the safe-area gameplay layer. The read-only coin/time/sales HUD is separately anchored to physical y0, while Jugar/Salir/upgrades/level selection retain the existing shared safe-area draw/hit transform. On a tall portrait with a top inset, use a compact alternate capsule layout around a transparent central camera clearance (logicalx232–302), rather than drawing the countdown under the centered hole. No new art/texture imports: both bar variants are generated once and destroyed on disable. Native other-cutout/readability review remains pending.

For the single-product Floresta view, the loaded serving table occupies(16,540,196,98), wholly LEFT of the smaller original grill(242,550,282,94), with a30-unit horizontal gap. Product0 pickup is(205,585); each incoming and returning worker passes(205,510) in the clear lane above the grill before continuing. Do not use the grill as a walkable floor or fake pickup/earning timers. Existing later multi-product layouts/pickup points remain unchanged. Keep all original art/metas, selected Parrilla Criolla cards and unchanged price/goal/time settings.

Move queue front feet to324 and use56-unit row spacing (middle268/back212); rear bubble tops are80, exposing more of the90-high mural. Identities/FIFO/quantities and handoff accounting remain authoritative; patience expiry is disabled. Movement distances do change with these physical anchors; prior98.9s/94.45s balance observations are historical, not verification of this new route.

- [x] Source full-display scenery, edge HUD, camera gap, compact/lowered crowd and side-by-side table/grill/waypoint route implemented.
- [ ] Actual portrait device confirms no gray strip, readable camera-clear HUD, customer/counter alignment and no grill-crossing gait.

Validation: regression fixture source updated/added but not executed per user instruction. No tests or APK/install. Compilation status is recorded in specs/status.md.


## Selected integrated grill presentation — 2026-10-04 latest refinement

The user's newly selected illustrated night-grill image supersedes the earlier separate full-body cover cutout composition. Use its scene as one opaque full-bleed background, editing face/head/neck to the established game Parrillero identity (hair, almond eyes, eyebrows, broad nose, full cheeks, toothy smile, light stubble), with coherent warm skin across face/neck/body and natural neck/shoulder anatomy. Do not draw a second cutout character. Retain old artwork/metas, unchanged gameplay portrait/atlases and original logo; center the logo/flash over this integrated scene. Full physical-screen ScaleAndCrop fills every edge without stretching; tall devices may crop scene sides. Keep safe-area JUGAR/SALIR and unscaled4+4second holds.

- [x] Selected scene edited, visually inspected, and integrated as Resources/street-cover-grill-parrillero-v3.png with fresh meta.
- [x] Duplicate foreground hero removed; original title/flash centered, timing and input unchanged.
- [ ] Actual native portrait presentation/menu framing reviewed after a requested build.

No tests, Play/device review or APK requested/run for this refinement. Source/provenance and compilation status are recorded separately.


## Face/body rendering continuity correction — 2026-10-04

User rejected the v3 cover because the face's cartoon rendering clashed with the body's richly textured semi-realistic comic painting. v3 remains preserved but is no longer the selected runtime cover. Latest resource v4 keeps the user's selected scene and recognizable game Parrillero facial identity, while matching the target body's detail level, texture, line/edge treatment, shading and golden grill-light. Face, ears, neck, chest, arms and hands must read as one continuous character, without sprite/vector head edges. Full physical-screen center crop, no duplicate hero; existing logo/timing/safe menu remain.

- [x] v4 corrected integrated scene generated and visually inspected; StreetView uses v4.
- [ ] Native menu screenshot acceptance remains pending; user's judgment of the correction remains pending.

No tests/APK/device review run.


## Active-game deadline riot and stall destruction — 2026-10-04

When the actual StreetSimulation enters `RoundPhase.Lost` at time expiry below goal, switch the active Main/StreetView to `street-riot-defeat-v1`: full-screen Floresta scene with an unmistakably furious shouting crowd, raised wooden sticks and a visibly splintered/damaged stand. Preserve non-graphic comedic mobile-game treatment and All Boys setting. It is not enough to show a generic timeout/results card or calm cheering fans. Keep final counters legible and provide a clear result action. Animate the stopped scene with unscaled-time screen rumble and flying splinters; do not alter gameplay or progression.

- [x] Imported a dedicated versioned riot scene and connected it to active StreetView's Lost branch; scene illustrates rage, sticks and broken counter.
- [x] Added unscaled visual rumble/debris motion and retained result stats/retry behavior.
- [x] Focused timeout→riot→replay PlayMode test passes 1/1.
- [ ] Actual Game-view/device scene readability/framing review.

The existing legacy `PrototypeView` cartoon vignette is unrelated and remains preserved; prior prototype rendering did not appear in Main.

Validation: the focused PlayMode test verifies timeout→Lost, new resource load, active riot state, moving debris at two unscaled timestamps and replay→Ready. It passed 1/1 under Unity6000.6.3f1; no screenshot/device review or APK.



## Live timeout riot sequence — 2026-10-05

The previous full-screen `street-riot-defeat-v1` plate alone did not meet the user's clarified request. On timeout below goal, first keep the real frozen waiting queue over the intact active street background; stagger their reaction from nervous shaking/anger cues into visibly furious versions of those supporters. Floresta uses the transparent 6-column × 3-row `street-allboys-riot-fans-v1` atlas, pairing each of the same nine integrated outfits from the ordinary crowd with raised-stick and non-contact swing frames. Level 2 keeps its own full-body Chicago riot atlas. Both alternate two frames per person at 6 fps using `Time.unscaledTime`; no garment overlay is used. The result overlay says “No llegaste a entregar todos los pedidos.”, places pulsing **GAME OVER** directly below, retains the final sales counters, and offers one **VOLVER** action to the unlocked level selector.

- [x] Frozen waiting customers transition into animated furious/stick-swing poses; source is keyed to unscaled Lost-state time.
- [x] A separate people-free wrecked-stall plate makes the breaking phase visible while actual waiting fans continue animating in front.
- [x] A broad, outlined dust cloud with comic impact flashes expands over the queue as the gameplay scene becomes a trifulca, then fades to expose the continuing riot; HUD/results remain above the effect.
- [ ] Unity import/compile and actual Game-view/device review confirm face/pose alignment, staging, legibility and final break timing.

**Validation:** Source/assets/spec review only. User's standing no-test instruction remains in effect; no tests, Unity run, APK or device work was performed for this update.

## Hinchas de Nueva Chicago: los ocho visibles (2026-12-14, a pedido)

Las planillas de Chicago tienen 8 hinchas en 9 celdas (festejo y caminata, 3×3) y el juego las leía por filas de abajo hacia arriba: una variante caía en la celda vacía (globo de pedido sin hincha), otra no aparecía nunca y algunos cambiaban de persona en los disturbios. Ahora Chicago lee las filas de arriba hacia abajo en las tres planillas. `ClubFanContractTests` exige que ninguna variante de ningún club apunte a una celda vacía.

## Nueva Chicago level mural, bottle and barrel — 2026-10-04

Level 2 uses the full-portrait original cartoon scene `street-background-chicago-v1.png` (940×1673 RGB) based on the supplied Mataderos mural/corner references. The wall has a Chicago black/green/cream treatment with stars, an arch labelled MATADEROS and a C.A.N.CH. shield; the same street/counter/lower blank control band is kept in its established full-screen layout. The separately generated transparent `street-new-chicago-crest-v1.png` is shown beside the Nueva Chicago footer label, while All Boys art remains selected only for Floresta.

The 600 ml Coca bottle (`street-coca-bottle-v1.png`) replaces the old cup artwork at catalog/save ID4. One blue ice barrel containing bottles (`street-beverage-barrel-v1.png`, archivado en `Assets/Archive/Street` el 2026-12-15: la cocina modular usa `blue-barrel`) sits to the left of the centered L2 grill. Chicago now permanently places the barrel left, parrilla centered and finished-chori table right, at a common y=686 baseline with 56-pixel visible gaps; original sprite proportions are retained. Level-2 automatic demand remains chori-only, bottled-Coca-only, or both, and the bottle uses its full-height sprite rather than the former cup icon. The shared order model and two-line bubble window described below serve every level; normal order generation is unchanged. User visual review on an actual Game View/phone remains separate from resource/import and layout tests.

### Definitive Chicago kitchen arrangement — 2026-10-06

The fixed order is **Coca barrel → centered grill → finished-chori table**, with the same ground baseline (y686), equal visible 56px gaps, and original art proportions uniformly scaled to 72% to make room for side access. Coca is picked up beside the barrel's right edge at (155,648); food beside the table's left edge at (395,665). The empty upper lane approaches (155,510)/(395,510), used in both directions, keep workers clear of the props. Reuse authored walking/reach poses, mirror the food pickup toward the right and Coca pickup toward the left. The view has a Chicago-specific corrected Coke atlas crop table; the previous shared crop and right-hand barrel rectangle remain intact for other locations.

Reviewed live 1080×1920 Game View screenshots in `Logs/Acceptance/ChicagoLayout-20261006/`: `chicago-playing-final.png` shows table Pickup and bottled-Coca carry; `chicago-coca-pickup-final.png` shows left-barrel reach and food return; `chicago-walking-right-final-1.png` shows direction-correct travel to the table; `chicago-handoff-final.png` shows actual Handoff. Initial tests only checked foot anchors and missed a shoe overlapping the grill; the final layout/clearance regression also checks rendered worker dimensions. Final focused tests passed 16/16 and 2,828 column/product route samples were clear. Native phone appearance remains unverified.

## Nueva Chicago counter clearance and outfit fit — 2026-10-05

Chicago workers now idle and hand off at logical y=485, on the player-side floor below the counter front (bottom y=384), and retain that boundary through the station route. This avoids drawing a 98-pixel parrillero sprite through the counter as it previously did at y=400. This earlier entry also recorded fitted garment overlays; that apparel renderer has since been replaced with complete character/outfit sprites. The counter-clearance geometry remains current.

## Nueva Chicago integrated supporter outfits — 2026-10-05

Level 2 now uses eight complete, original green/black/off-white fan sprites for the front-facing queue and matching side-walking poses. Outfit selection remains deterministic by customer ID. Timeout rioters have their own Chicago-colored full-body stick-raised/swing poses, so no clothing overlay appears in the angry animation either. The older transparent garment sheet remains preserved as historical source material but is no longer loaded at runtime. Reviewed the 1080×1920 live Game-view capture at `Logs/Acceptance/ChicagoOutfits-20261005/chicago-eight-outfits-playing.png`; the queue shows complete integrated kits and a side-walking outfit. Focused Unity EditMode atlas/import/selection validation passed 1/1.

## Counter-occluded queue and taller status bar — 2026-10-05

The latest request supersedes the visible full-body front-row presentation: in every location, the supporters must look immediately behind the counter, with their legs concealed by it. Keep the integrated team apparel and waiting/advancing animation, shift the full queue/badges consistently in the view, and clip at the active backdrop's top counter edge rather than placing feet on the wood. Match background crop geometry for All Boys/generic and Chicago; do not move simulation paths or change throughput. Keep initial riot supporters in those same positions until the counter breaks.

Double the physical-top HUD from 34 to 68 logical pixels high, still edge-to-edge. Use larger proportionate icons and fitted comic numbers. The centered camera channel only reserves the upper half: show time below it on cutout phones. Place Chicago's two product goals on separate readable rows within the same green capsule. No new raster art is needed. Unity and actual device readability/occlusion are unverified; tests deferred by the user.

## Selected wood-and-iron victory popup — 2026-10-05

The user selected the football-medallion, black/white flags, warm wooden planks/riveted dark iron, worn cream parchment and glossy green Salir composition. Use original transparent Resources/street-victory-popup-wood-v1.png with blank header/three value rows/button; draw Luckiest Guy comic lettering live: gold outlined ¡TURNO COMPLETADO!, dark-brown captions, gold variable values and cream SALIR. Keep all decoration contained, dim the underlying full-screen game, preserve uniform aspect on tall phones, and match button hit geometry to the visible green control. Sales, gross round coins earned and padded remaining mm:ss are real data, not the reference's example 200/200,745,00:21. Chicago shows both product goals. Actual Unity/phone appearance is pending; user deferred tests/APK.


## Global customer-order speech card — source update (2026-10-06)

Replace the separate one-product/two-product bubble layouts with a single bounded speech-card window at each waiting/advancing supporter. Retain the game's light bubble, dark outline and lower tail from Items[11], using nine-slice atlas drawing with fixed corner sizes rather than scaling a whole bubble. Size the background from its visible content: 25-unit rows, 8-unit vertical padding, an 8-unit tail and a 14-unit footer only when pending types are hidden. A single row is 49 units high, two rows 74, and two rows plus a centered “•••” footer 88; show the dots only while pending types are hidden, never their quantity. Quantities measure the width within a 62–70-unit seven-column envelope. Preserve 26×23 icons, the existing 18-point fitted quantity text and icon/quantity gap. Keep at most two pending product types visible; requests with three, four or five pending types retain the existing summary window and share the same content-sized footer frame. Anchor the tail baseline and horizontal center to the same customer position; on tall portraits transform that baseline once, then draw interior offsets unscaled. Compute bounds before drawing each frame; keep all icon/count/footer rectangles inside them and never draw zero quantities. The source order may retain five lines, but crowd spacing and automatic demand are unchanged.

## Level 3: Vélez / Liniers

The third selector card and gameplay backdrop use the user's three attached exterior wall/mural references: the street-facing V/S shield on a roller door, blue neighborhood wall/signage, white-blue-green-red mural stripes, “Bienvenidos a mi barrio,” wave marks and 1940 reference. Keep the stand outside on the public sidewalk, with crowd/bubbles readable in front and an unobstructed street below. The authored portrait backdrop is original 2D art composed from those cues rather than a flat photo or inside-stadium scene.

Supporter clothing uses varied original integrated full-body poses in Vélez colors, with prominent blue V/chevron shirts as the main recognizer, alongside blue/white alternate tops, jackets, training looks, scarves and caps. Customer ID selects matching front, walking/leaving and paired riot poses so clothing never changes between states. The timeout crowd uses the matching Vélez wardrobe, not a generic or layered shirt overlay.

The food station is a single transparent wide parrilla, with chorizos on one side and patties on the other, separated clearly. Coca stays at the existing separate blue barrel; its worker keeps the red apron and the Parrillero remains visually distinct.

### Official Vélez apparel research (2026-10-06)

The supporter kit is an original cartoon interpretation, not a traced retail replica. Its key visual cue is the white shirt with blue chest chevron/V from Vélez's 2026 home presentation; the official 2026 away range adds navy and royal-blue details, while the official store's broader assortment informs the casual training/jacket variation. Sources: [Vélez official 2026 Home/Away presentation](https://velez.com.ar/futbol/notas/2026/01/21/185133_velez-y-macron-temporada-2026), [official 2026 third-kit story](https://velez.com.ar/club/notas/2026/03/13/200455_historia-e-identidad-asi-es-la-nueva-camiseta), [Tienda Vélez official apparel catalogue](https://tiendavelez.com.ar/indumentaria-velez/).


## Clock digits fill the blue HUD capsule — source update (2026-10-06)

The user found the remaining-time label too small. Give its digital text nearly the full available width and height of the center capsule, use a larger timer-specific preferred type size, and shift/shrink the analog clock face slightly left to clear the text. On centered-camera devices, use the full lower 124×32 timer band at logical x202–326/y35–67, below the camera gap and inside the top bar. Keep the displayed m:ss, capsule art, HUD height, simulation timer and all other counter values unchanged.

- [x] Source expands the standard/cutout timer text bounds and sizes the digital clock independently from coin/sales labels.
- [x] Cutout timer uses the full lower 124×32 capsule band at x202/y35 beneath the reserved camera channel.
- [x] Unity 6000.6.3f1 compiled; 13/13 focused EditMode HUD/clock cases passed. A real 1080×1920 Game View capture at 0:40 was reviewed: `Logs/Acceptance/Clock-20261006/clock-level1-playing-1080x1920.png`. The live simulation was stepped to 80 seconds for the capture; the editor save was restored afterward.
- [x] Ten runtime font-metric checks fit 2:00, 1:59, 0:40, 0:00 and 3:00 inside both timer rectangles.
- [ ] Native cutout-phone visual review remains unverified; the screenshot shows the standard layout, not the cutout variant.

## Ferro and Independiente original art — 2026-10-06

Use original green/white Ferro and red/white Independiente cartoon identities with twelve full-body outfits per club in the active atlases. The same deterministic customer variant is used in front, walking and angry/swinging poses, never as a clothing overlay. Differentiate their backgrounds: Ferro’s Caballito/Ricardo Etcheverri perimeter; Independiente’s red stadium perimeter in Avellaneda. The aligned four-bay grill, ready sandwich table, beer-can barrel and 1-liter Fernet prep trestle follow the established Argentine street-stall cartoon treatment. Official apparel sources informed categories and palettes; the current art is not an exact product replica or a verified per-item mapping (see `specs/status.md`). No source photo is embedded.

### Ferro gameplay — vereda de enfrente — 2026-10-31

LevelIndex3 now adds a separate scenery-only band immediately above the shared counter, using the existing Ferro background’s wall-foot, tiled-sidewalk and curb crop. It is drawn behind the waiting crowd, fits the 540-unit root width, and ends at the same `StreetSceneLayout.CounterTop`; it does not move the queue, counter, workers, stations or routes. Use runtime-import texture dimensions when mapping the crop because Unity’s imported texture can differ from the source PNG dimensions.

**Acceptance:** focused EditMode crop/geometry cases at canvas heights 960, 1200 and 1360 **3/3 PASS**. Full Game View review **BLOCKED**: the Level 4 PlayMode capture test stopped with a Test Runner `NullReferenceException` and `ExitPlayModeTask` instant-step error before producing a fresh screenshot. Do not treat older Ferro captures or the earlier concept preview as visual verification of this implementation.

### Los Redondos gameplay — vereda de enfrente — 2026-10-31

LevelIndex10 originally received a broad scenery-only far-sidewalk band, reusing the original `street-background-losredondos-v1` tiled-pavement/curb crop (source rows 680–860) above the shared counter. That 104-unit treatment is historical and is replaced by the later user-requested Ferro match below.

**Original acceptance:** `LosRedondosOppositeSidewalkUsesOriginalTileAndCurbCropWithoutMovingSharedCounter` passed **3/3 EditMode** at canvas heights 960, 1200 and 1360. A fresh full Game View capture was **NOT_RUN**; this evidence does not certify the later treatment.

### Los Redondos mural sidewalk matches Ferro — 2026-11-01

Replace the broad LevelIndex10 band with the same single scenery-only strip used for Ferro: attach directly below the returned mural bounds and cap it at **25 rendered screen pixels** at any width. Reuse Los Redondos' own original tile-and-one-curb crop (runtime-import-scaled rows 680–810), stretch that crop into the thin strip instead of aspect-cover-cropping away its vertical detail, and do not include the roadway or retain a second/broad band at the counter. Draw behind the crowd. Preserve the mural, shared counter, queue, workers, stations and gameplay geometry.

**Acceptance:** `LosRedondosMuralSidewalkMatchesFerroAsOneCappedStripAtTheMuralEdge` covers 540/1080/2160 screen widths and verifies the shared 25-pixel cap, mural-edge attachment, and one 680–810 original tile/curb crop. Static source/formula inspection **PASS**. Unity EditMode execution **BLOCKED**: job `e65627cbbd4840e6856f25cdcd68f25a` failed to initialize before tests began. Fresh Unity Play Mode **Game View PASS**, LevelIndex10 / Ready state at 1012×1800; capture was displayed inline and its temporary PNG removed. PlayerPrefs JSON and the original serialized level selection were restored exactly afterward. This is Editor Game View evidence, not an Android-device test.

### Independiente — vereda debajo del mural — 2026-12-01

Sólo en el partido de Independiente (ID4), la misma franja de 24 unidades lógicas de Los Redondos (TD) y Argentinos queda pegada al borde inferior del mural. Se comparte el recorte del fondo base, sin agregar imágenes. La vereda va detrás de la hinchada; sólo en pantallas con poco alto se acorta el encuadre del mural lo necesario para no cubrir el mostrador. No cambia el Mercado, la posición de la hinchada, el mostrador ni la cocina.

**Validación:** medidas estáticas a 540×960, 610×1356, 768×1024 y 600×600 y compilación C# del runtime y EditMode: **PASS**. Ejecución de `IndependienteFarSidewalkKeepsTheSharedCounterClear` y captura nueva de Game View: **BLOCKED**, sin acceso al Editor abierto.

## Independent specialty upgrade row — 2026-10-06
Reuse original wood/iron card, chevrons, Parrillero portrait and red-apron Cocacolero atlas. Specialist levels with drinks render three156×120cards at x24/192/360, y710 with12pixel gaps; Floresta keeps original two234×120cards. Titles span the compact card top, portrait/chevrons sit left, role count or multiplier/+10% above the brass price plaque on the right. Internal offsets retain uniform scale while each card anchors responsively; touch bounds match artwork height after inverse Y transform. No new assets. Live1220×2712 captures reviewed in ignored Logs/Acceptance/IndependentHUD-20261006; 2800 and MAX fit independently. This is editor evidence, not a physical-phone run.

## Nueva Chicago parrilla capacity refresh — 2026-10-06

*(Histórico: archivado en `Assets/Archive/Street` el 2026-12-15; Chicago usa la parrilla de la cocina modular.)* Use `street-parrilla-large-v4.png` for Chicago: one original, transparent iron parrilla, a little longer horizontally (+10% at its current centered station footprint), exactly four distinct rows of chorizos, and three small individual bread rolls approximately the length/thickness of one chorizo. Keep the established barrel-left / grill-center / finished-chori-table-right row, its common bottom line and side clearances. Do not make the rolls oversized baguettes or enlarge the grill out of proportion. The four-row sprite is 2170×725 RGBA with actual alpha; uncompressed, mipmaps/NPOT resize off and Android RGBA32.

## Definitive ordinary button standard — 2026-10-06

The current cover JUGAR/SALIR buttons are the exact visual source of truth: original glossy cyan-to-blue capsule, navy rim/shadow, upper gloss, bundled Luckiest Guy, white centered lettering with navy outline. Use the shared StreetView renderer; do not redraw or duplicate button assets. Original cover normal button regions were compared pixel-for-pixel before/after (zero differences). Preserve its pressed scale/tint; there is no distinct custom hover/selected animation or sound to introduce. Disabled ordinary buttons remain recognizably blue but muted, with existing lock art when applicable.

This supersedes **only** the earlier green ordinary GAME OVER VOLVER and victory SALIR presentation. Their action and bounds stay intact; victory wood/iron/parchment/football decoration remains. Ready numbered navigation buttons also reuse this source. The explicitly selected Parrilla Criolla upgrade cards and image/mural level tiles remain special controls, not alternate generic button styles. New ordinary buttons must reuse the standard unless a design exception is explicit. The required Google access button is an explicit exception: white face, subtle gray border/shadow, multicolor G, and black Luckiest Guy menu lettering; it keeps the JUGAR capsule bounds/interaction rather than the blue fill.

## Permanent Floresta-reference workstation proportions — 2026-10-06

Take the current running Level1 draw geometry, not screenshots or stale scene dimensions, as reference: standard grill282×94 and table196×98 logical pixels. StreetWorkstationLayout is their reusable source of truth. Retain grill variant aspect ratios inside the common frame, and reuse the actual Floresta table sprite in every club so its silhouette/legs do not change. Source art and every existing meta remain intact. Barrel height80 is proportional to the98pixel worker; preserve Coca2:3 and beer1134:1387 source proportions, never stretch either. Secondary Fernet94×66 remains a separate prep prop, not a replacement/resized food table.

Prefer the staggered table-left, grill-lower/right, drinks-upper/right composition with a clear worker-width corridor; do not force all furniture into one row or shrink main props. The final grill feet remain above the lower panel. All foods are fetched from the standard ready table. Preserve reachable side poses and visible walks to the relocated drink stations; hand-to-prop local offset remains fixed on taller portraits. This entry supersedes earlier station positions/scales only, not team/background art, customer presentation or gameplay.

## Kitchen reference update —2026-10-07

For furniture/food and row composition the latest [modular kitchen reference](../Assets/Art/Reference/modular-kitchen-layout-reference-20261007.jpg) and [approved feature](features/modular-kitchen.md) supersede former kitchen size/placement rules. Keep existing club scenery, crowd, workers and HUD. Reference guides independent original sprites, never a baked gameplay background.


## Shared responsive gameplay regions — 2026-10-10

The common IMGUI screen is divided into a physical-edge read-only HUD, a safe-area central playfield and a safe-area lower footer. The root backdrop contains the only counter; crowd clipping and service presentation project that baked edge into the safe viewport instead of painting a second counter strip. The HUD fills physical y=0 and uses the platform-reported top cutout to clear/reflow quota chips; gameplay input remains inside the safe-area viewport. The lower footer begins just after the shared kitchen-field bottom: keep the club name/neighborhood caption at its top, then vertically center the catalog-derived upgrade-card and optional Ready button block in the remaining safe space as far as the available height allows. Club pennants mask the root plate's baked row and render aspect-preserved only in the leftover footer band; when no safe space remains they are omitted as decoration. Keep the controls clear of the playfield, pennants, safe-area edges and each other.

- [x] Added EditMode geometry fixtures for the five requested portrait/tablet sizes, safe-area insets, seven quota slots and all eleven catalog profiles. Execution and Unity editor/Game-view comparison remain pending if the editor bridge is unavailable.


## Mural header continuation — 2026-10-11

The shared renderer fills the header behind a themed mural with an aspect-preserved upper strip from that level’s existing full backdrop; if the backdrop is the mural texture itself, it may use only source pixels immediately preceding the visible crop. Draw this independent layer before the unchanged mural band and HUD, with its lower edge touching the mural start; never edit or reposition source artwork. Where no matching continuation exists, retain the already-rendered root scenery rather than stretching art. River Plate uses a generated standalone skyline strip because its mural begins at the texture top; the original mural asset remains unchanged.

**Validation limit:** source/geometry review only. Unity MCP and a live editor/Game View capture were unavailable, so the updated appearance has not been visually verified in Unity.


## 2026-10-12 — Fill the HUD cutout and bottom footer edge

Keep the camera/notch channel reserved for HUD layout, but fill it with the same generated amber bar background so a crop of the mural is not visible above the header. Keep footer controls inside the safe area; extend only decorative club pennants through the otherwise unused bottom inset and anchor their row flush to the physical screen edge. Preserve pennant aspect ratio. Focused HUD-alpha/footer geometry tests passed 7/7 in isolated Unity6000.6.3f1; a live Game View capture was not available.

### 2026-10-15 — Retratos y velocidad centrados en los óvalos

Por pedido explícito, cada personaje y las flechas de velocidad se ajustan al interior del óvalo original de su card, con centro común y escala uniforme; ningún extremo sale del marco. La misma geometría sirve a las cards234×120/104 y156×120/100. En cards compactas, ×1,00/+10% sube a y29–56 con fuente12, separado del precio en y60; textos de equipo, precios, diseño y hit areas se conservan. Sin cambios de assets/escenario/mecánica.

Validado en Unity6000.6.3f1:13/13 EditMode (`a1e42a77f4bd4ef68e7b9de92940d20a`), incluyendo cuatro tamaños y conservación de proporciones/centro/límite elíptico/separación del precio. Se corrigió un fixture heredado que suponía cocineros iniciando junto al mostrador: ahora lee sus posiciones reales de la restauración anterior, sin alterar runtime. Capturas nativas1080×1920 de River y Floresta revisadas en `Logs/Acceptance/ButtonOvals-20261015/`; progreso original restaurado, Main limpio/Play detenido. Sin APK ni prueba Android física.


## Auditoría de emblemas de nivel y autorización — 2026-10-18

La vista usa una única tabla ordenada por `StreetSimulation.LevelDisplayNames` para el pie y el encabezado del Mercado. Se conservan sin cambios los recursos existentes de All Boys (`street-allboys-crest`), Nueva Chicago (`street-new-chicago-crest-v1`), Vélez Sarsfield (`street-velez-crest-v1`) y Racing Club (`street-racing-crest-v1`). Ferro, Independiente, San Lorenzo, River, Boca, Camioneros y Los Redondos usan las imágenes específicas provistas por el usuario para esos niveles; cada integración se limita a su emblema/nivel solicitado y no afirma una licencia general o autorización comercial. No se descargó ni inventó arte. El fallback de iniciales del Mercado sigue disponible para futuros slots vacíos.

| Nivel | Estado visual | Fuente revisada / condición de uso |
|---|---|---|
| 1 — All Boys | Existente; preservado | Recurso existente; sin reemplazo. |
| 2 — Nueva Chicago | Existente; preservado | Recurso existente; sin reemplazo. |
| 3 — Vélez Sarsfield | Existente; preservado | Recurso existente; sin reemplazo. |
| 4 — Ferro Carril Oeste | Integrado con imagen provista por el usuario | El usuario adjuntó street-ferro-crest-v1.png y pidió incorporarlo. Esto registra solo la solicitud específica; no afirma autorización general del club ni licencia comercial. |
| 5 — Independiente | Integrado con imagen provista por el usuario | El usuario adjuntó `street-independiente-crest-v1.png` y pidió incorporarlo. Esto registra solo la solicitud específica; no afirma autorización general del club ni licencia comercial. |
| 6 — Racing Club | Integrado con imagen provista por el usuario | Recurso `street-racing-crest-v1`; el fondo claro conectado al borde se recorta en tiempo de ejecución, preservando detalles blancos encerrados. La fuente/mark sigue siendo de alcance puntual, no licencia general. |
| 7 — San Lorenzo de Almagro | Integrado con imagen provista por el usuario | Recurso `street-san-lorenzo-crest-v1`, agregado por pedido del usuario al nivel 7. No afirma licencia general. |
| 8 — River Plate | Integrado con imagen provista por el usuario | Recurso `street-river-crest-v1`, agregado por pedido del usuario al nivel 8. No afirma licencia general ni autorización del club. |
| 9 — Boca Juniors | Integrado con imagen provista por el usuario | Recurso `street-boca-crest-v1`, agregado por pedido del usuario al nivel 9. No afirma licencia general. |
| 10 — Sindicato de Camioneros | Integrado con imagen provista por el usuario | Recurso `street-camioneros-crest-v1`; el fondo claro se recorta conectado al borde en tiempo de ejecución. Integración específica del nivel 10; no afirma licencia general. |
| 11 — Los Redondos | Integrado con imagen provista por el usuario | Recurso `street-los-redondos-crest-v1`; el exterior claro se recorta conectado al borde y el arte interior se conserva. Integración específica del nivel 11; no afirma licencia general. |

Una licencia de descarga, dominio público alegado para un logotipo simple o licencia de una reproducción concreta no se toma como autorización general de marca/uso comercial. Las integraciones de imágenes provistas por el usuario se limitan estrictamente al escudo y nivel solicitado; no habilitan otros usos ni se presentan como autorización del club.

**Validación focalizada anterior:** `LevelCrestManifestMatchesAllLevelsAndOnlyLoadsVerifiedExistingCrests` comprobó seis entradas activas y slots pendientes. La actualización del 2026-10-25 incorpora cinco PNG de usuario a los índices 6–10 y reemplaza esa expectativa por cobertura de las 11 entradas; pruebas de importación, EditMode y captura visual quedan por ejecutar para esta actualización.


### Integración de emblemas restantes y ajuste del tutorial — 2026-10-25

El usuario pidió incorporar al juego las cinco imágenes que había compartido: San Lorenzo, River, Boca, Camioneros y Los Redondos (niveles 7–11). Se agregaron byte por byte desde los adjuntos, con `.meta` propios y lookup común de emblemas. Los dos PNG RGB con fondo blanco (Camioneros y Los Redondos) usan recorte de fondo claro conectado al borde en runtime; no se altera la fuente ni el detalle blanco cerrado. La nota conserva que estas son integraciones puntuales provistas por el usuario, no licencias generales.

En la misma actualización, el tutorial de Floresta ahora muestra `SIGUIENTE` también en el cuarto paso, como en la referencia; al tocarlo inicia la ronda. Se versionó la marca local de finalización a v2 para que quienes habían completado la versión anterior puedan ver una vez el tutorial corregido. La captura del tutorial no se incorpora como textura: sirve de referencia de UI.

**Oscurecimiento del fondo — 2026-10-25:** el nuevo boceto pide una capa negra al 50% sobre toda la pantalla física detrás del tutorial; HUD e insets también se atenúan, mientras globo, `SIGUIENTE` y `SALTAR` permanecen nítidos encima. La implementación usa el dimmer físico de `DrawIntroScreen` antes de dibujar el callout. Unity aislado compiló runtime y PlayMode assemblies; el Test Runner cerró sin XML de resultados (**BLOCKED**). Captura fresca de Game View: **NOT_RUN**.

Pruebas EditMode/PlayMode, importación real de Unity y captura visual de esta actualización: NOT_RUN hasta la validación focalizada.

## Recibo de liquidación en resultados — 2026-10-19

El recibo debe reservar la columna izquierda para las ilustraciones de monedas/reloj. Las etiquetas de liquidación se alinean en la columna derecha; bono y reposición usan filas separadas para que el texto no cruce las ilustraciones ni se envuelva sobre ellas. Mantener visibles y completos ventas, 50%, bono por sobrante, reposición, ventas reconocidas, ingreso y saldo.

**Causa observada:** `DrawMarketReceipt` usaba el ancho entero del recibo y un único renglón para bono más reposición, aunque el popup contiene arte de monedas/reloj en la mitad izquierda. Game View real 1080×1920 lo mostró superpuesto en victorias de Camioneros y Los Redondos. Separar las filas, limitar el texto a la columna derecha y ajustar el tamaño si una cifra excepcionalmente larga no entra; no altera economía.

**Validación:** Unity `6000.6.3f1`, PlayMode `Level11_LosRedondos_MoreCooks_NativeGameTimeControl_Attempt05` Passed; victoria real en UI a `Time.timeScale=1`, capturas nuevas en `Logs/Acceptance/AutonomousCampaign-20261019/L11-A-attempt05-*.png`. Se revisó `L11-A-attempt05-result.png`: el texto queda a la derecha de monedas/reloj y conserva las seis cifras legibles.

## Barrio animado — botones azul glossy con medallón — 2026-10-24

La primera referencia define el acabado de las tarjetas: marco/sombra azul marino grueso, cara azul intensa con brillo cian superior, medallón circular con doble aro, ilustración recortada a la izquierda, título y estado a la derecha, y cápsula celeste de precio/moneda abajo a la derecha. La tercera referencia define el orden de los bloques y el lugar del nombre/equipo arriba de las tarjetas, dentro de su bloque azul. No volver a usar óvalos para retratos.

Conservar los tamaños authored de tarjetas (234×120/104 y 156×120/100 lógicos), sus hitboxes, gutters, cantidades por fila, nombre/barrio, HUD, parrilla, cocina y área de juego. Solo se rediseña la skin y la disposición interna del contenido de cada tarjeta. En niveles con seis acciones, se mantiene la grilla de tres columnas por dos filas. En los niveles 1–5, conservar la banda de banderines solo en el espacio realmente libre, sin invadir el juego ni las tarjetas y sin pintar un falso banderín detrás de controles. Desde Racing (nivel regular 6) no se reservan banderines, con una excepción solicitada para el Bonus Track Huracán: usar sus colores bordó/crema en el espacio libre y mostrar también su rótulo de equipo/barrio en el pie, igual que en los demás niveles. No desplazar ni cubrir el juego o controles.

En el Bonus Track Huracán, las elecciones de mejora reemplazan temporalmente las tarjetas habituales del pie: se muestran como tres cartas tocables dentro del bloque azul, debajo del nombre/barrio y antes de los banderines. La carta entera es el botón, sin popup de selección ni botón separado “ELEGIR”. El paso de Refuerzo mantiene la misma presentación para las cartas de rol; pausa y reglas de elección no cambian.

**Validación:** 19/19 pruebas EditMode focalizadas pasaron (tarjeta, responsive footer, inset, capacidad de precio y medallones); captura PlayMode de Game View 1/1 pasó con seis capturas de niveles5/6 en 575×1280, 1080×1920 y 1080×2400. Se revisaron las tres escalas. La banda de banderines se adapta al espacio seguro disponible; en nivel6 a 1080×1920 no queda franja no solapada y se omite. No se hizo APK ni revisión física. Evidencia: `/private/tmp/hcyp-barrio-azul-0.2.66-code68/button-style-gameview-captures-final/`.

### Borde blanco de contratación habilitada — 2026-10-26

Cuando la partida está en `Playing` y la simulación permite pagar un rol, la tarjeta de ese rol recibe dos filetes blancos redondeados por fuera de la tarjeta azul para señalizar que puede contratarse. La condición no incluye Velocidad; tampoco resalta roles sin saldo, en fases que no permiten comprar o en `MAX`. No se oscurece ni sustituye la tarjeta, ni se mueven su precio, contenido, hitbox, costo o transacción. La sobreimpresión es transparente en el centro y se conserva aparte de la textura de tarjeta.

**Validación:** EditMode de anillos compactos/estándar 2/2 PASS. PlayMode interactivo 1/1 PASS: a 1080×1920 comparó saldo 19/20 para tarjetas de costo 20; la versión financiable muestra el doble contorno en tarjetas de contratación, mientras Velocidad conserva su aspecto. Capturas inspeccionadas en `Logs/Acceptance/HireWhiteBorder-20261026/`. Sin APK ni verificación en teléfono físico.


## Primer partido — ayuda compacta de globos — 2026-10-24

La guía de Floresta se integra a la escena Ready con globos crema de contorno marrón y cola triangular, texto marrón en caja oración, CTA azul glossy reutilizado y SALTAR pequeño sobre un respaldo claro. **El cuerpo y el pico deben ser una única silueta continua**, con el mismo contorno y relleno, sin espacio, pieza superpuesta visible ni línea de unión entre ambos. La regla anterior de “no oscurecer el juego” queda supersedida por el storyboard del 2026-10-25: un velo negro al 50% cubre toda la pantalla física detrás de la guía, incluido HUD e insets; globo y controles de tutorial se dibujan nítidos encima. No añadir líder punteado, marco de objetivo o encabezado tipo modal. Mantener la caja en 320×140 y el botón primario en 200×58 unidades lógicas; fijar cada globo al objetivo y escalar los offsets locales por `layoutVerticalScale` para conservar los gaps cuando cambia la altura útil. Orden: contador de Chori, icono exacto de moneda, Parrillero, velocidad. La versión inicial del 2026-10-24 terminaba en **JUGAR** (dato histórico); la referencia posterior del 2026-10-25 la reemplaza: los cuatro CTAs dicen **SIGUIENTE** y el cuarto inicia la partida.

**Validación histórica v1:** capturas reales de Game View revisadas para los cuatro pasos en 540×960 y 575×1280; prueba geométrica cubrió además 1080×1920, 1080×2400 y 1220×2712. PlayMode focalizado 4/4. No fue verificación en dispositivo físico ni de safe area/cutout.

**Unión del pico — 2026-10-25 (v1):** el cuerpo y la cola se rasterizan como una sola superficie crema con contorno compartido. La cobertura PlayMode anterior verificó continuidad y el flujo SIGUIENTE/JUGAR/SALTAR de v1; esas pruebas y capturas no validan el rótulo v2 ni la repetición.

**Corrección de referencia — 2026-10-25 (v2):** los cuatro CTAs ahora dicen SIGUIENTE; el toque en el cuarto inicia el partido, SALTAR lo inicia de inmediato y la clave local v2 vuelve a ofrecer la guía a quienes ya completaron la v1. La compilación/importación del código y recursos se completó en el clon Unity aislado; dos invocaciones CLI del Test Runner compilaron las asambleas pero cerraron sin emitir XML de resultados. Pruebas EditMode/PlayMode: BLOCKED; captura actual de Game View: NOT_RUN; sin verificación física.

**Cierre de revisión visual — 2026-10-26:** capturas full Game View reales de los cuatro pasos a 1080×1920 confirman el velo, el texto dentro de cada cuerpo crema, las colas hacia el objetivo, CTA y SALTAR. Se corrigió la inversión vertical del raster de `Texture2D`; PlayMode de continuidad/cuerpo del globo **2/2 PASS** y la interacción de guía quedó compilada al capturar. Esto supersede BLOCKED/NOT_RUN solo para esta resolución/código; sin validación física ni de otros ratios. Evidencia: `/private/tmp/hcyp-visual-preflight-20261026/captures/tutorial-step-{1,2,3,4}.png`.



## Contadores de metas translúcidos — 2026-10-25

Mantener monedas y tiempo en la banda superior actual, pero sacar de ella todos los contadores por producto. Dibujar estos chips como overlay inmediatamente debajo del HUD, sobre el mural/escena, usando los íconos existentes y el formato `entregados/meta`, sin una bandeja ancha inferior ni una barra de progreso añadida. Productos sólidos (IDs 0–3) se apilan desde arriba a la izquierda; líquidos (IDs 4–6) desde arriba a la derecha. Respetar el orden de catálogo dentro de cada grupo, no mover la escena ni los controles.

El relleno y el borde usan **65% de opacidad**; iconos y números permanecen nítidos y opacos. En la referencia lógica 540×960, cada tarjeta ocupa aproximadamente 105×37.44 unidades (210×74.88 píxeles a 1080 de ancho), un aumento del 25% en ancho y alto respecto de los chips compactos anteriores; mantiene tamaño uniforme entre niveles y espacio suficiente para el mayor contador `entregados/meta`. Para dejar libres las dos filas de globos, distribuir IDs sólidos 0–3 en un grupo compacto de dos columnas anclado arriba a la izquierda, y los líquidos 4–6 en otro grupo de dos columnas anclado arriba a la derecha. Dentro de cada grupo, conservar el orden del catálogo leyendo de izquierda a derecha y luego de arriba abajo; todos los chips deben quedar por debajo del HUD y no tapar ni ser tapados por los globos. Conservar márgenes laterales y respuesta a cutouts; escalar uniformemente con el ancho de pantalla y mantener las filas visibles en portrait. La verificación visual/device sigue siendo independiente de pruebas geométricas.


## Continuidad de marca, mural, contadores y Chulengo — 2026-10-25

- **Tarjetas de especialistas:** Cocacolero y Fernetero muestran el mismo retrato del atlas matched de Chicago en todos los niveles. Esto unifica solo el arte de las tarjetas; la apariencia de los trabajadores en la escena sigue determinada por el nivel.

- **Racing (nivel 6):** por pedido explícito se muestra en el footer y selector el escudo entregado por el usuario. Su PNG original conserva el fondo ajedrezado; el renderer elimina únicamente las regiones claras conectadas al borde y conserva las franjas blancas interiores. Esto sustituye el estado visual pendiente de Racing del relevamiento anterior, sin afirmar una licencia general de marca ni habilitar emblemas de otros niveles.
- **Ferro (nivel 4):** por pedido explícito se muestra en footer/selector el escudo PNG que aportó el usuario, conservando su transparencia y arte sin redibujarlo. La solicitud se limita a este recurso y no afirma licencia o autorización general del club.
- **Independiente (nivel 5):** por pedido explícito se muestra en footer/selector el escudo PNG que aportó el usuario, conservando su transparencia y arte sin redibujarlo. La solicitud se limita a este recurso y no afirma licencia o autorización general del club.
- **Trifulca:** mantener visible el mural/cabecera del mismo nivel que durante el juego. La placa de puesto destruido puede aportar el área inferior, pero no reemplazar la identidad mural de la locación.
- **Contadores:** monedas, reloj y cuotas de producto usan el mismo tamaño tipográfico, manteniendo el mayor tamaño anterior (35 lógicos); solo se unifican las fuentes/tamaños, no la geometría ni el formato de cada contador.
- **Escudos de nivel (2026-10-26, tamaño visual uniforme):** por pedido del usuario se iguala el **alto visible del cuerpo**, no una caja contenedora: 32 unidades lógicas en el pie, 34 por escala de tarjeta en el selector y 76 en Mercado. Se conservan proporciones y márgenes alfa recortados; el ancho se deriva de la silueta y se reserva antes de ubicar el título para evitar solapamientos (también en Mercado). La estrella exterior de Vélez se conserva por encima del cuerpo y no participa del alto de referencia; métrica del PNG provisto: cuerpo 1076 px / contorno completo 1208 px. Los demás emblemas completos son su cuerpo de referencia. Los PNG, GUID e importadores no cambian; UV y métrica se cachean al cargar, sin lecturas de píxeles por frame. Igual alto visible no fuerza un ancho idéntico ni deforma los escudos.
- **San Lorenzo (2026-10-26):** el recurso existente se reemplazó byte por byte por el PNG RGBA/paleta de 1500×1500 `san-lorenzo-logo-footylogos.png` adjunto por el usuario, conservando GUID y ruta. La petición se limita a este escudo/nivel, sin afirmar licencia general.
- **Chulengo:** la aguja roja arranca con una base tres veces más ancha que antes y se afina progresivamente hasta conservar el ancho previo en la punta; no escalar uniformemente la punta.
- **Chulengo — monedas al frenar la aguja (2026-12-03, a pedido):** al tocar MULTIPLICAR, la aguja se frena y de su punta salen monedas que vuelan en arco hasta el importe (`StreetView.ChulengoCoins`). Son 7 con ×1,5, 9 con ×2,5, 10 con ×3 y 12 con ×4; salen cada 0,07 s y cada una tarda 0,55 s. Cada moneda que llega suena con el sonido existente de las monedas de la calle (`Audio/coin-appear-classic`) y suma un tramo al importe, que sube del premio base al multiplicado y termina con un rebote corto (en total, menos de 1,6 s). Es solo presentación: el resultado ya está fijado y guardado antes de que salgan las monedas, y el cobro no cambia. COBRAR durante la animación la corta y cobra normal (con el mismo sonido de cobro de antes). Si el juego se reabre con el resultado ya fijado, la animación no se repite.
- **Chulengo — resultado sin rótulos (2026-12-03, a pedido, «menos es más»):** con el multiplicador ya fijado y el cobro pendiente, el importe multiplicado queda solo: no hay texto arriba del importe (antes «RESULTADO FIJO: ×N») ni nota abajo de la rueda (antes «RESULTADO GUARDADO · NO SE VUELVE A MULTIPLICAR»). El resultado sigue fijo y guardado igual que antes. Se conservan «PREMIO DEL TURNO» antes de elegir y los textos del cobro fallido sin multiplicar («COBRO PENDIENTE» / «EL COBRO SE REINTENTA SIN PERDER EL PREMIO»).
- **Chulengo — aguja congelada hasta el resultado (2026-12-07/08, a pedido):** al tocar MULTIPLICAR la aguja queda congelada en la posición del toque, sin sonido de tictac y con MULTIPLICAR deshabilitado: espera 0,5 s (`StreetView.ChulengoAdHoldSeconds`, con COBRAR también bloqueado), arranca el anuncio recompensado y sigue quieta durante el anuncio y hasta que llega el premio (se fija el resultado con esa misma posición). Si el anuncio termina sin premio, la aguja vuelve a moverse y los botones se reactivan. Solo presentación: no cambia economía ni probabilidades.
- **San Lorenzo — mural completo, sin recortes (2026-12-08, a pedido):** el mural del nivel 7 es la imagen suministrada por el usuario (mural «PATÓN» con la copa y «A SAN LORENZO HAY QUE DEFENDERLO…», firma «Grupo Artístico de Boedo · Octubre ’22», escudo CASLA; 1774×887, `Assets/Art/Street/Resources/street-mural-sanlorenzo-master-v1.png`). Se dibuja **siempre entero**, a todo el ancho (540×270 unidades) desde el borde superior de la pantalla, sin recorte ni escenario agregado (sin cielo ni árboles): el HUD y los contadores de cuota van por encima del mural y los clientes se paran delante de la pared. La vereda/cordón que iba bajo la banda queda debajo del mural. Se activa con `ClubVisualTheme.MuralFitWhole` (solo San Lorenzo); lo aplican el mismo fondo de la partida, la pizarra de precios y el fondo de disturbios. La tarjeta del selector mantiene su recorte propio (proporción casi igual a la de la imagen). El fondo `street-background-sanlorenzo-v1` se conserva para el mercado. Sin cambios de economía ni de jugabilidad.
- **San Lorenzo: el mural se achica en tablets (2026-12-09, a pedido; auditoría visual VQA-01):**
  - **Problema:** en lienzos bajos, por debajo de 16:9, los 270 de alto del mural tapaban el mostrador. En 4:3 lo pasaban por 50 unidades.
  - **Regla nueva:** el mural sigue **entero y sin deformar**. Si a su tamaño natural no deja sobre el mostrador el mismo margen que en 16:9 (escalado al lienzo), se achica en forma proporcional (`StreetSceneLayout.FitWholeMuralHeight`). Queda centrado, a 187 × 374 en 4:3 y a unos 237 × 474 en 1200×1920.
  - **Costados:** los cubre el propio fondo de barrio `street-background-sanlorenzo-v1` a todo el ancho de la banda, recortado para que su pared termine en la misma base que el mural (`MuralSideFillSource`, pie de pared en la fila 515 de 1774). En el costado derecho de 4:3 se ve un pedazo de la pancarta «…DEFENDERLO» de ese fondo.
  - **Sin cambios:** los teléfonos de 16:9 en adelante, comprobado con un diff de capturas a 7 resoluciones; el mostrador, la calle de hinchas, la economía y la jugabilidad.

## Mercado Barrio Animado azul — 2026-10-25

La referencia de Barrio Animado es la guía de composición del Mercado, adaptada a la marca azul/celeste del juego: paneles con marco azul marino y filete cian brillante, tarjetas azul hielo para metas e ingredientes, texto azul oscuro, club/escudo intactos, saldo y costo destacados en dorado y CTA glossy azul compartido. Los controles y arte original de ingredientes conservan su lectura y proporciones. Esto reemplaza únicamente la antigua skin madera/crema del Mercado; no incorpora las pestañas de la maqueta ni altera la pantalla única Mercado/stock, su geometría, input, economía, scroll o gate de stock.

La implementación fuente ya usa este acabado en encabezado, identidad de club, objetivos, filas, saldo, sección de otros ingredientes, resumen fijo y progreso. Corrección del 2026-10-26: paneles y filas pulsables usan esquinas redondeadas antialias (radio de hasta 16 unidades), borde navy/cian, brillo suave y sombra; no rectángulos de esquinas duras. Las superficies se cachean por tamaño/color y se liberan al desactivar la vista. JUGAR PARTIDO usa DrawStandardButton azul compartido, igual que los controles de compra existentes. Bounds, hitboxes, scroll, precios y compras no cambian. La aprobación estética del usuario sigue abierta.

## Selector de canchas en una sola página — 2026-10-26

El selector reúne los once niveles en una única grilla vertical de dos columnas con desplazamiento táctil y rueda del mouse; desaparecen la paginación, el contador de páginas y los botones ATRÁS/MÁS. VOLVER permanece fijo debajo de la lista y MERCADO se conserva accesible junto al encabezado. El orden, los bloqueos, la selección/desbloqueo y los murales/escudos de cada cancha conservan sus datos y arte originales.

Cada tarjeta usa marco crema redondeado, texto azul marino alineado a la izquierda y una franja angosta con el color principal del club. Las ilustraciones y escudos provienen de los assets originales; los murales bloqueados reciben una tenue veladura gris azulada para aproximarse a la maqueta, además de etiqueta/candado y panel de texto desaturado. La grilla conserva las proporciones de sus tarjetas en pantallas altas, con VOLVER fijo y acceso MERCADO. No cambiar la mecánica, las metas ni la progresión.

**Validación full Game View — 2026-10-26:** captura PlayMode real a 1080×1920, con niveles 1–3 disponibles y el resto bloqueados. `selector-top.png` y `selector-bottom.png` muestran las once tarjetas, escudos/murales originales, captions crema con acento de club y el pie VOLVER sin que la lista lo invada; el nivel 11 se alcanza al final del scroll (478 unidades lógicas). EditMode geométrico y PlayMode de selección/arrastre: **3/3 PASS**. Otras relaciones de aspecto, safe areas y teléfono físico: **NOT_RUN**. Evidencia: `/private/tmp/hcyp-visual-preflight-20261026/captures/`.

**Iteración de fidelidad — 2026-10-26:** full Game View en copia aislada a 1080×1920 y 1080×2400, inicio y final del scroll, con cinco niveles disponibles simulados. Swipe y selección con apertura de Mercado: PASS, sin escrituras de progreso. EditMode filtro Selector: 15/15 PASS (incluye pruebas ajenas al selector de niveles); PlayMode filtro Scroll: 3/3 PASS. Teléfono físico y otras safe areas: NOT_RUN. Evidencia: `/private/tmp/hcyp-selector-fidelity-20261026/`.

**Corrección de scroll táctil Android — 2026-10-27:** `Update` dejaba el puntero táctil nativo fuera del selector y solo lo procesaba durante la transición de victoria; por eso el arrastre funcionaba en PlayMode/desktop pero no en la lista real del teléfono. Se agregó una ruta de arrastre móvil mientras el selector está abierto, conservando los taps nativos IMGUI y suprimiendo el tap accidental de una tarjeta al terminar un swipe. Cuatro pruebas PlayMode focalizadas pasaron, incluida una que recorre hasta Los Redondos y verifica que el gesto no selecciona tarjetas ni inicia ronda. APK/dispositivo físico: NOT_RUN.

### Identificación de los Bonus Track Tower Defense — 2026-11-30

En el selector de 15 tarjetas, Camioneros, La Renga, Los Redondos y Peregrinación a Luján muestran «BONUS TRACK» en mayúsculas y sin número, tanto disponibles como bloqueados. Los Bonus Track no consumen número: los 11 niveles normales muestran «NIVEL N» en secuencia, con Vélez como nivel 3, Huracán como nivel 6 y Boca como nivel 11. Mercado y Ranking por cancha reutilizan el mismo rótulo. El cierre y la apertura de la persiana de entrada de los cuatro Bonus Track usan verde militar tanto desde el selector como desde JUGAR PARTIDO en Mercado. Las transiciones normales y el cobro de Chulengo conservan la persiana azul; no cambian posiciones, IDs, desbloqueos, gameplay ni el timing de la animación.

**Validación inicial de la persiana:** **PASS** compilación con Roslyn de Unity, 15/15 destinos de paleta, 7/7 puntos del movimiento (ejecutados fuera del Editor) y conexión estática de ambas rutas de entrada. **BLOCKED** captura de Game View: el Editor no tenía sesión de Unity MCP. **NOT_RUN** dispositivo físico.

**Validación de la numeración sin Bonus Track:** **PASS** compilación Roslyn para Editor/Android y prueba gestionada `CampaignCaptionsNumberOnlyNormalLevelsWithoutMovingAnyCard` fuera de Unity: orden de los 15 IDs, todos los rótulos y aviso de extras desde Racing nivel 8. **NOT_RUN** captura Game View y PlayMode.

### Tarjetas bloqueadas del selector con persiana — 2026-12-09

Un nivel bloqueado no muestra su club: ni escudo, ni nombre, ni mural. La ventana del mural se tapa con la persiana cerrada, **opaca**, con la misma textura y el mismo tinte que la transición de nivel: azul para los 11 niveles normales y verde militar para los 4 Bonus Track (`LockedShutterTint`, que reutiliza `BonusTrackShutterTint`). Se dibuja la parte alta del panel, sin el borde remachado. Encima va el candado grande centrado; abajo queda solo «NIVEL N» o «BONUS TRACK» y la barra gris. No hay rótulo «???» ni etiquetas DISPONIBLE/BLOQUEADO. Las tarjetas disponibles no cambian. Reemplaza el velo oscuro al 95 % del 2026-12-09, que dejaba leer el mural.

**Validación:** **PASS** EditMode (323 pruebas del selector y arte, incluida `LockedSelectorCardsDoNotRevealTheirClub`) y captura PlayMode a 720×1280 con niveles 1 y 2 abiertos. **NOT_RUN** teléfono físico.

## Señales pulsables del hub — 2026-11-02

El cartel Mercado se fija al muro del almacén por encima de su toldo, sin vaivén. Insignias se compone como un banderín de tela azul sujeto al cercado de venta; mantiene el recorte original del rótulo centrado y legible. JUGAR conserva su arte original pegado en perspectiva al mostrador. Los tres puntos de acceso reciben destellos dorados pulsantes como llamada a la acción. La revisión actual deja visible el comprador que forma parte del master junto a JUGAR; no ocultarlo con una placa o parche que dañe la continuidad de la ilustración.

La primera presentación revisada en Unity Game View (Play Mode) está guardada en `Logs/Acceptance/HubSignage-20261102/final-unity-gameview-1080x1920.png`. Es evidencia solo de esa resolución y no certifica Android ni otras safe areas.

**Reemplazo por referencia integral — 2026-11-02:** el usuario aportó una ilustración completa vertical 841×1870 con los tres letreros integrados. Esa imagen ahora es el fondo exacto (PNG byte a byte, GUID existente preservado); se descartan las placas/cutouts anteriores y el renderer que podía tapar Mercado e Insignias. Los nueve efectos runtime son glints pequeños anclados sobre destellos ya pintados, no animación/deriva del letrero. La referencia ya no muestra al comprador junto a JUGAR. Falta revisar un Game View actualizado: el test automatizado se bloqueó antes de iniciar y la captura 1080×1920 mencionada arriba pertenece al diseño anterior; no usarla para aceptar esta revisión. Ver el delta vigente en [home-hub](features/home-hub.md#integración-literal-de-la-referencia-completa--reemplazo-visual-2026-11-02).

## Insignias como vitrina de trofeos — 2026-11-26

Pedido del usuario: las insignias "algo así" como una referencia de estantes de trofeos de un juego móvil (trofeos de color los conseguidos, siluetas pálidas los que faltan, una leyenda arriba de cada uno), **con el estilo del juego** y arte nuevo si hace falta. Se mantienen las mismas 21 insignias (7 productos × vender 500, 2.500 y 5.000), sus datos y el botón VOLVER AL BARRIO; cambia solo la presentación:

- Marco de madera con título dorado entre estrellas y chip de la regla, como el Ranking. Debajo, una fila dorada con el conteo **N / 21 INSIGNIAS CONSEGUIDAS** y su barra; luego el estado de sincronización.
- **Una vitrina por producto** (pared crema con zócalo y luz arriba, marco de madera oscura): placa azul con el ícono y el nombre del producto, total vendido a la derecha, tres trofeos sobre un **estante de madera** y, debajo de cada uno, **¡CONSEGUIDA!** (verde) o el progreso `vendidas / meta` en una barra del color del metal.
- **Trofeos (arte procedural nuevo, `StreetView.BadgesArt.cs`):** la estatuilla es el propio ícono del producto (`street-items`, botella de Coca) "fundido" en **bronce (500), plata (2.500) u oro (5.000)**: mapa de luminancia a una rampa metálica, reflejo diagonal y contorno oscuro; va sobre un **pedestal** de nogal, pizarra o azul marino con molduras del metal y una **placa** con la meta. El oro lleva un resplandor de rayos detrás; los conseguidos tienen 1, 2 o 3 destellos de estrella. Los que faltan son la **silueta de yeso pálida** del mismo trofeo con su pedestal. Las texturas se generan una vez a 2x (el muestreo del ícono se hace en `Update`, fuera de `OnGUI`) y se cachean; no se agregan assets.
- **Perfil y Ranking «Persiana metálica» (2026-12-15, reemplaza la «Chapa de madera»):** panel con las tablillas de `street-reward-shutter-v1` repetidas y marco azul, carteles azul marino con borde dorado, fichas crema con remaches plateados, solapas y flechas cápsula, monedas de podio y barra verde de progreso, procedurales (`StreetView.Persiana.cs`); Luckiest Guy y el mail en Google Sans ([home-hub](features/home-hub.md), [firebase-player](features/firebase-player.md)).
- **Insignia nueva (2026-12-15):** la misma estatuilla, pedestal, destellos y cartel crema se reutilizan para festejarla sobre la persiana de COBRAR ([market-fridge](features/market-fridge.md)).
- La lista **se desplaza** con el dedo (Android), arrastrando o con la rueda (Editor), con barra de scroll; los toques del botón no se disparan al terminar un arrastre.

Evidencia: capturas PlayMode (prueba explícita `BadgesVitrinaCapture`) a 575×1280 arriba, a la mitad y al final del scroll y a 1080×1920 en `Logs/Acceptance/Badges-20261126/`; `StreetHubViewTests` comprueba que la vitrina queda sobre el botón y que el scroll llega a la última. En el celular: NOT_RUN.

## Revisión de resoluciones — 2026-11-26

A pedido ("analizá que no tenga ningún problema visual en ninguna de las resoluciones") se capturaron las pantallas cambiadas en la sesión (barrio con tarjeta de perfil, perfil normal / editando / confirmar cierre, vitrina de insignias arriba y al final, ranking, Los Redondos con un pedido de 4 productos y Camioneros con uno de 5 y 4 unidades) en **720×1280 (16:9), 1080×2400 (20:9), 1220×2712 (Motorola) y 768×1024 (3:4)**, con la prueba explícita PlayMode `ChangedScreensAcrossResolutionsCapture` (`Logs/Acceptance/Resolutions-20261126/`). Problemas encontrados y corregidos:

- **Textos que se ponían pálidos bajo el puntero:** `MarketText` solo fijaba el color normal; donde el puntero quedaba encima (el mouse en el Editor, el dedo en el celular) IMGUI usaba el color *hover* del estilo copiado, blanco. Ahora fija también el *hover* con el mismo color. Afectaba a todas las pantallas que usan `MarketText` (se vio en "VENDIDAS" de la vitrina, los puntos del ranking y la leyenda del próximo objetivo).
- **Perfil en 3:4:** la fila del mail se montaba sobre la segunda fila de recuadros. Los recuadros ahora toman el alto disponible entre la tarjeta y la cuenta de Google (60 a 100 px; la fila «Tu próximo objetivo» se quitó el 2026-12-15, a pedido). **Opción A (2026-12-15, a pedido):** donde sobra lugar, «Canchas ganadas» es un recuadro ancho y grande con barra de avance, debajo van tres (jugadas, ganadas, insignias) y dos (vendidos, clientes), hasta 124 px de alto por unidad y centrados en el espacio libre; en pantallas bajas sigue la grilla anterior de 3 × 2. Los números de los recuadros usan un dorado más anaranjado (`ProfileNumberFill`) con contorno 35 % más grueso, porque el dorado del Ranking sobre crema daba 1,05–1,28:1.

Sin problemas en el resto (las bandas laterales oscuras de los Tower Defense en 3:4 son su encuadre compacto de siempre). En el celular: NOT_RUN.

**Matriz para publicar (misma prueba, ampliada el mismo día a pedido):** 720×1280 (16:9), 1080×2160 (18:9), 1080×2340 (19,5:9), 1080×2400 (20:9), 1220×2712 (Motorola), 1080×2520 (21:9), 800×1280 (16:10), 768×1024 (3:4), 904×2316 (plegable cerrado, ≈23:9) y 1768×2208 (plegable abierto, casi cuadrado; lienzo lógico de ~674 px de alto). Las 90 capturas se revisaron en hojas de contacto por resolución. Único problema nuevo: en el plegable abierto el perfil seguía sin entrar; la tarjeta celeste ahora mide 124 a 170 px según el alto (`ProfileCardHeight`) y su contenido escala con ella. En 1080×2340 la tarjeta del barrio se corre a la derecha del área táctil del engranaje (más grande que su dibujo) para que los dos toques no se pisen: es intencional.

- **Orientación en pantallas grandes con Android 16 (targetSdk 36):** Android ignora `screenOrientation`/`resizeableActivity` en pantallas de ancho mínimo ≥ 600 dp, salvo en juegos declarados con `android:appCategory="game"`. El manifiesto de la APK declara `appCategory` = 0 (`CATEGORY_GAME`, de `PlayerSettings` *Is Game* / categoría) y orientación vertical, así que tablets y plegables abiertos siguen en vertical.
- **No cubierto por las capturas:** recortes de pantalla (cámara en la pantalla, bordes redondeados) y la barra de navegación de 3 botones; el área segura solo se prueba en un celular real o en el *Device Simulator*.

**Revisión de todo el juego (mismo día, a pedido, antes de publicar):** prueba explícita `EveryScreenAcrossTheResolutionMatrixCapture` (`Logs/Acceptance/FullGame-20261126/`, una carpeta por pantalla) con las 10 proporciones de la matriz: portada, barrio, ajustes, selector arriba y abajo, mercado (dos pestañas), nivel normal listo y jugando (Racing), derrota con disturbio, Huracán, La Renga, Peregrinación, transición de victoria y resultado con Chulengo (150 capturas, más las 90 de las pantallas de la sesión). Problemas encontrados y corregidos:

- **Ajustes del barrio:** el panel azul tomaba su posición y su tamaño de lugares distintos (fondo y marco estirados al alto de la pantalla, botones sin estirar), así que en tablets y plegables aparecía una franja azul extra debajo del marco y los botones quedaban fuera de lugar. Ahora se dibuja a su tamaño original, centrado en vertical, y los toques usan las mismas posiciones (`HubSettingsMusicButtonCanvasBounds` / `HubSettingsBackButtonCanvasBounds`).
- **HUD de Huracán:** las barras de progreso de la próxima mejora y de la próxima estrella se dibujaban con otra escala vertical que los textos: en el plegable abierto la primera tachaba "PUNTOS" y "MEJORAS" y la segunda caía sobre otra cosa. Ahora usan las coordenadas del HUD (`HudFill`), y la línea "PRÓXIMA ESTRELLA" tiene una franja oscura detrás para leerse sobre los globos de pedido.

Sin problemas en el resto. Las bandas oscuras a los costados de los Tower Defense en tablets y en el plegable abierto son su encuadre compacto de siempre. Pendiente para publicar: recortes de cámara, bordes redondeados y barra de 3 botones (celular real o Device Simulator).

### Vélez — vereda debajo del mural — 2026-12-02

A pedido del usuario, el partido de Vélez (ID2) suma la misma franja de 24 unidades lógicas que Independiente, Argentinos y Los Redondos (TD): recorte del fondo base, pegada al borde inferior del mural y detrás de la hinchada. El mural no cambia; sólo en pantallas con poco alto se acorta su encuadre lo necesario para no cubrir el mostrador. No cambia colas, mostrador, estaciones ni recorridos.

### Vélez — nuevo mural de Villa Luro — 2026-12-12

Vélez (ID2) usa el PNG aportado `street-mural-velez-master-v2.png` (1774×887) en la partida y en la tarjeta del selector. En partida se ajusta entero y proporcional con la regla de Ferro y Boca. Se conserva la franja de vereda, el fondo de barrio y el arte anterior.

### Racing — vereda debajo del mural — 2026-12-02

A pedido del usuario, el partido de Racing (ID5) suma la misma franja de 24 unidades lógicas que Vélez. Con cocineros activos el mural conserva su banda sin cambios: ya deja libre el espacio de la franja antes del mostrador.

### Nueva Chicago — mural sin reja y vereda — 2026-12-02

A pedido del usuario, Chicago (ID1) usa `street-background-chicago-v2.png`: el v1 con la franja superior (filas 0–240) reemplazada por la adaptación en caricatura del mural real (frase «Únicamente Chicago», estrellas, escudo C.A.N.CH., Diego, cartel Mataderos y Messi), sin reja ni árboles, con los costados completados con las franjas verdes y negras. La imagen fuente la entregó el usuario. El v1 se conserva. Suma la misma franja de vereda de 24 unidades que Vélez y Racing, y la card del selector recorta `Rect(230, 20, 480, 220)` para mostrar la composición completa. La frase y las estrellas van corridas a la izquierda, al hueco entre los dos contadores, y el mural ocupa las filas 72–277 para que detrás de la barra superior queden solo franjas.


### River — vereda de Los Redondos — 2026-12-03

A pedido del usuario («que River tenga la vereda que tienen Los Redondos, sin modificar el tamaño del mural»), River (ID7) usa la misma franja fina de Los Redondos: el recorte original de baldosas y cordón de `street-background-losredondos-v1` (filas 680–810), pegado al borde inferior del mural y limitado a 25 píxeles de pantalla (`FarSidewalkKind.MuralFootStrip`). La franja no reserva lugar, así que el mural conserva su tamaño y su recorte. Tampoco cambian la hinchada, el mostrador ni la cocina; solo la calle empieza debajo de la franja. No se agregan imágenes.

### Vereda común en todos los niveles normales — 2026-12-03

A pedido del usuario («que en esta resolución tengan todos 54 px y después se adapte según las resoluciones como hoy tienen las de 54 px»), **todos los niveles normales** usan la vereda compartida de Chicago, Vélez, Argentinos, Independiente y Racing (`FarSidewalkKind.SharedFarSidewalk`): 24 unidades lógicas pegadas al borde inferior del mural, con el mismo recorte de baldosa y cordón del fondo base. En un teléfono de 1220 px de ancho mide 54 px, y escala con el ancho de la pantalla como las demás. Se suman All Boys (ID0), San Lorenzo (ID6) y Boca (ID8), que no tenían vereda. Ferro (ID3) y River (ID7) dejan la franja fina de 25 px y pasan a esta vereda; esto **reemplaza** la sección «River — vereda de Los Redondos» y la vereda fina de Ferro de 2026-10-31.

La vereda reserva lugar como en Chicago: primero cede la calle hasta su mínimo y después el mural (orden de reducción de la fase 3); el mostrador, la cocina y los botones no se mueven. Huracán tuvo una variante que subía el mural; desde el 2026-12-12 se arma como los demás. Los Tower Defense dibujan su propia vereda de 24 unidades y no cambian. Medición en el Motorola Edge 60 Fusion antes del cambio (2026-12-03): las veredas compartidas coincidían al píxel con Unity a 1220×2712 (54 px).

### River — nuevo mural de Núñez — 2026-12-12

River (ID7) usa el PNG aportado `street-mural-river-master-v2.png` (1774×887) en partida, en la tarjeta del selector y como fondo del Mercado. En partida se muestra entero y proporcional; si la pantalla es corta, la extensión de pared original cubre los costados. Se conserva la vereda común y el arte anterior.

### All Boys — una sola vereda — 2026-12-05

Pedido del usuario: en All Boys se veían dos veredas. El mural fijo (`street-mural-real-v5`, recorte 940×280) trae una vereda pintada debajo de la pared (filas 231–261) y, desde el 2026-12-03, debajo va además la vereda común. Cuando hay vereda común, el mural fijo se dibuja solo hasta el pie de la pared (`StreetView.MuralWallSource`, 940×231) y su franja no supera la altura natural de ese recorte a lo ancho (≈132,7 unidades), para no recortar el escudo de los costados ni estirar el arte. En pantallas altas la franja del mural baja unas 15 unidades y la calle gana ese espacio; la vereda común sigue pegada al pie de la pared. No cambian el mostrador, la cocina, los botones, los demás niveles ni la pantalla de derrota (sin vereda común, conserva el recorte completo).

- [x] PASS EditMode `StreetScreenBlocksTests` + `StreetArtTests` **342/342**, incluido el nuevo `AllBoysShowsOnlyTheSharedSidewalkUnderAnUncroppedWall` (1220×2712, 1080×1920, 768×1024).
- [x] PASS PlayMode `AuditSelectorAndSaleViewTests.AllBoysGameplayShowsASingleSidewalkUnderTheMural` 1/1; captura Game View 610×1356 revisada: `Logs/Acceptance/QA-Selector-And-Sale/frames/610x1356-allboys-una-vereda.png` (una vereda, escudo entero). **NOT_RUN:** teléfono.

### All Boys — mural completo de Floresta — 2026-12-12

All Boys (ID0) usa el PNG aportado `street-mural-allboys-master-v1.png` (1774×887) en partida y en la tarjeta del selector. En partida y derrota se dibuja entero y proporcional, con el mismo ajuste para pantallas cortas que Ferro y Boca. En partida conserva una sola vereda, la franja común. La regla del recorte fijo del 2026-12-05 queda como antecedente del mural viejo; el recurso anterior sigue disponible para el fondo general del selector y el Mercado.

### Racing — el cartel no se corta en pantallas cortas — 2026-12-02

En 16:9 y tablets la banda del mural es más baja que el arte. El recorte vertical de Racing sigue centrado salvo que corte el cartel «La cuna del aliento»; en ese caso se ancla a su borde inferior y recorta arriba (`StreetSceneLayout.CoverKeepingRow`).

### Racing — mural completo de Avellaneda — 2026-12-12

Racing (ID5) usa la imagen aportada `street-mural-racing-master-v1.png` (1774×887) tanto en la partida como en la miniatura del selector. En partida se muestra completa y proporcional, con el mismo ajuste para pantallas cortas que Ferro y Boca. Esto reemplaza el recorte que se usaba para que no se cortara el cartel del mural anterior. El fondo de barrio `street-background-racing-v1` se conserva.

### Bloques de la pantalla de juego — fase 1 — 2026-12-02

`StreetSceneLayout.GameplayBlocks` es la única fuente de los bloques de la partida, de arriba abajo: HUD, mural, vereda, calle, mostrador, cocina y pie (más el rectángulo del fondo). Trabaja en el lienzo lógico de pantalla completa que usa el fondo (ancho 540); los botones del pie siguen ubicándose en el área segura con `BuildResponsiveFooterLayoutCore`. La calle es lo que queda entre la vereda (o el mural) y el mostrador. `FarSidewalkKindForLevel` define la vereda de cada nivel (desde 2026-12-03, compartida en todos los niveles normales; los Tower Defense dibujan la suya; la variante de Huracán que subía el mural se quitó el 2026-12-12). El fondo, el mural y la vereda se dibujan desde esos rectángulos; los valores no cambiaron (`StreetScreenBlocksTests`). Plan completo y fases siguientes: `docs/PLAN_BLOQUES_PANTALLA.md`.

### Bloques de la pantalla de juego — fase 2 — 2026-12-03

El fondo base (`street-background-open-street-v4`) se dibuja en tres recortes de la misma imagen: calle (filas 0–548, estirable), mostrador (`CounterSource`, filas 548–656, proporción fija) y piso de cocina (filas 656–1673). Sus destinos son `BackdropStreet`, `BackdropCounter` (= `CounterBounds`, así que `CounterTop` sigue siendo la única fuente) y `BackdropKitchen`; `BackdropRowToCanvas` y `SplitBackdropRows` llevan cualquier fila de la imagen a la pantalla por esos tres tramos. El parche lateral de cocineros activos y el piso de la pizarra de precios usan el mismo mapeo. Cada recorte dibuja la imagen completa con su propia escala y se recorta a sus filas con un solapamiento de 2 px: dibujar sub-rectángulos dejaba una línea en la unión (IMGUI suaviza los bordes) y corría el mostrador 1 px (cada quad se alinea a la grilla por separado). Con las alturas actuales no hay cambio visible: capturas de partido en 12 resoluciones dentro del ruido entre corridas y pizarra de precios idéntica byte a byte.

### Bloques de la pantalla de juego — fase 3 — 2026-12-03

Reglas de adaptación confirmadas por el usuario (`docs/PLAN_BLOQUES_PANTALLA.md`):

- **Mostrador entero y a la escala de la cocina.** Desde 16:9 el mostrador queda donde lo pone el fondo, sin cambios. Por debajo de 16:9 el fondo se escala por ancho y dejaba el mostrador alto respecto de la cocina (que escala con el alto); ahora su borde inferior baja proporcional al alto (`CounterFrontBottom = 376,3 × alto/960`) y conserva su alto completo (`CounterHeight`). La calle del fondo se estira hasta él y el piso de cocina se ajusta debajo (tramos de la fase 2).
- **Mínimo de la calle:** `StreetMinimumHeight(vs) = 44 + 48·vs + min(88, 56·vs)`, el espacio de la primera fila de hinchada y la segunda con su globo de pedido (el mismo tope que `TopProjectedOrderBubbleY` para la segunda fila).
- **Orden de reducción** (`StreetSceneLayout.MuralBand`): primero la calle cede hasta su mínimo; después el mural, hasta 88 unidades (`MuralMinimumHeight`, deja entero el cartel de Racing); si aún no alcanza, la calle queda por debajo de su mínimo (decisión «cede la calle»). Nunca el mostrador ni los botones. Murales fijos y de cocineros activos siguen la misma regla; la vereda compartida se reserva también con cocineros activos. Desde 2026-12-03 ningún nivel normal usa la franja fina.
- **Banderines:** se muestran a su alto completo sólo si entran junto con los botones; si no, no se muestran (nunca achicados). Argentinos (ID12, «Nivel 4») los muestra como los niveles 1–5.
- **20:9 no cambia**, salvo Huracán, cuyo mural alto (≈236) baja a lo que deja la calle mínima (hasta el 2026-12-12; hoy se arma como los demás).

## Atlas de hinchas: importación sin reescalado — 2026-12-08

Los atlas de hinchas de Ferro (`street-ferro-fans-front-v2`, `street-ferro-fans-walk-v2`), San Lorenzo y Boca estaban importados con `nPOTScale: 1` y mipmaps, así que Unity los cargaba como 2048×1024 / 1024×1024. Las celdas pasaban a ser rectangulares y `DrawRaw` (ajuste por proporción, anclado a los pies) los dibujaba al ~77 % de alto: en la primera fila sólo asomaban cabeza y puños, unos 17 px más abajo y borrosos. Se pusieron `nPOTScale: 0` y `enableMipMap: 0` (como los otros 8 niveles tradicionales) sin cambiar ningún dibujo ni código: la primera fila de esos tres niveles queda como la de Racing. Cualquier atlas de hinchas nuevo debe importarse con escalado NPOT en «None» y sin mipmaps, para conservar celdas cuadradas. Pendiente sin tocar (fuera del pedido): CGT y Los Redondos (Tower Defense) tienen la misma configuración.

## Hinchas enteros dentro de su celda — 2026-12-10, a pedido (auditoría visual VQA-12)

- **Regla:** cada dibujo de una plancha de hinchas (de frente, caminando, de a pares y de pelea) entra entero en la celda que le asigna `FanAtlasLayout`, con al menos 1 px transparente arriba y abajo. Ninguna celda muestra pelo ni suelas de un dibujo vecino.
- **Por qué:** el juego recorta con una grilla de celdas iguales. En All Boys, la última fila del arte arrancaba unos 20 px antes de su celda y los hinchas salían con la cabeza cortada.
- **Cómo se mantiene:** `swift tools/art/fit_fan_cells.swift <columnas> <filas> <plancha.png> [poses…]` informa sin modificar; con `--apply` mueve los dibujos que se pasan, sin redibujarlos ni escalarlos. Las poses de una misma animación se pasan juntas para moverlas igual. Una plancha nueva o regenerada tiene que dar «OK».
- **Peleas:** al mover dibujos de una plancha normal se recalculan las tablas `RiotMetrics` del club en `ClubVisualTheme.cs` con la medición de `ClubFanContractTests`; si no, el hincha de pelea no coincide en altura y suelas con el normal.
- **Sin cambios:** grilla, tamaños de dibujo en pantalla, importación, GUID y lógica. Los dibujos más altos que su celda conservan la cabeza y pierden unos px de suela.

## Banderitas del cartel NIVEL por club — 2026-12-09
Las dos banderas del cartel de victoria (`StreetView.Victory.cs`, `TryGetClubFlagScheme`) siguen el patrón real de cada camiseta: franjas exteriores + franja central. All Boys blanco-negro-blanco; Nueva Chicago verde-negro-verde; Vélez blanco-azul-blanco; Ferro verde-blanco-verde; Independiente rojo-blanco-rojo; Racing mitad blanco arriba y mitad celeste abajo; San Lorenzo azul-rojo-azul; River blanco-rojo-blanco; Boca azul-amarillo-azul; Huracán rojo-blanco-rojo; Argentinos rojo-blanco-rojo. Los demás clubes conservan el mapeo genérico primario/secundario. Solo cambia el teñido de la tela; el resto del arte queda idéntico. Validación: 9/9 pruebas EditMode focalizadas (`StreetArtTests`, banderas) pasaron; PlayMode no ejecutado.

## Montos e insignias con un solo formato — 2026-12-09, a pedido (auditoría visual VQA-06 y VQA-08)

- **Montos:** todos los montos que se ven en pantalla usan el mismo formato, con punto de miles como en Argentina.
  - Lugares: monedas del HUD (niveles normales y Tower Defense), precios de las tarjetas de mejora, pizarra de precios, «+N» de cada venta, saldo y costos del Mercado, permisos, Chulengo y Cobrar.
  - Monedas sin centavos (`9.542.305`, `17.970`). Pesos siempre con centavos (`$10.000.000,00`, `$2.982,50`, `$1.040,00`).
  - El Chulengo antes omitía `,00` y los permisos mostraban `$1040` sin centavos; ahora usan el mismo formato que el Mercado.
  - Un único formateador en `StreetView.Market.cs`: `FormatCoins`, `FormatMarketMoney` y `GroupThousands`, que arma los puntos a mano para no depender de la cultura del teléfono. Todos los textos ya se ajustan a su ancho.
  - Sin cambios: valores, economía, entradas y pantallas de tickets. Los contadores que no son montos (perfil, ranking, insignias) ya usaban punto de miles.
- **Insignias:** el perfil cuenta las mismas **23** insignias que la vitrina (21 de ventas más 2 de campaña), con el mismo conteo de conseguidas (`EarnedBadgeCount`). Antes decía `0/21`.
- [x] **Verificado:**
  - `StreetArtTests.EveryAmountUsesOneThousandsFormat`, 8 casos; 580/580 en EditMode, entre UI, Mercado, Chulengo, Victoria y estadísticas.
  - Capturas del perfil, la vitrina y el Mercado a 720×1280.
  - No se probó en un dispositivo.

## Botones estándar rectangulares con brillo por rol — 2026-12-10

**Reemplaza** la cápsula azul de «Definitive ordinary button standard — 2026-10-06» y los colores lima/amarillo de Chulengo y del cierre de Tower Defense. Sigue siendo el renderer único `StreetView.DrawStandardButton` con la tipografía Luckiest Guy; no hay assets nuevos: las texturas (512×164, 3-slice) se generan en `CreateMenuButton(palette, nombre)`.

- **Forma:** rectángulo de esquinas chicas, borde grueso oscuro, degradé vertical, franja de brillo en la mitad superior, línea de luz en el borde y labio oscuro abajo. El texto es blanco con contorno del color del borde.
- **Color por rol:** naranja = avanzar (JUGAR, SIGUIENTE, SIGUIENTE PARTIDO, ¡AGUANTE!, ENTRAR AL RANKING, REINTENTAR, vincular/usar nube); amarillo = cobrar (COBRAR, MULTIPLICAR, tickets de Tower Defense, CANJEAR); verde = comprar (COMPRAR, COMPRAR FALTANTES, permisos); rojo = CERRAR SESIÓN; azul = navegación y todo lo demás (VOLVER, NIVELES, CANCHAS, pestañas, −/+/+10, música, CAMBIAR CUENTA); blanco = Google.
- **Apagado:** todo botón no interactivo se dibuja con la textura gris (`buttonGray`), sea cual sea su rol; reemplaza el tinte azul y el gris derivado de ELEGÍ UNA FIGURITA.
- **Sin cambios:** tarjetas de mejoras, selector mural y popups con arte propio; acciones, límites y textos de los botones.
- **Pendiente:** no se agregaron flechas (‹ ›) ni íconos nuevos (ticket); solo conservan los existentes (cámara de video). La captura dentro del juego no se verificó; se revisaron las siete texturas generadas.

## Mercado con cabecera compacta en pantallas bajas — 2026-12-10, a pedido (auditoría visual VQA-07)
- **Regla:** cuando la cabecera completa no deja lugar para una tarjeta de ingrediente abierta (por ejemplo, tablet 4:3 de 768×1024, 720 de alto lógico), el Mercado compacta su cabecera en vez de achicar toda la pantalla.
  - El escudo, el rótulo del nivel y el nombre del club pasan a la fila de BARRIO y MERCADO; el barrio y el título «OBJETIVOS DEL PARTIDO» no se muestran.
  - Los objetivos pasan a una sola fila de fichas: ícono y meta (y el nombre del producto si entra). En Tower Defense, una sola tarjeta más baja con el mismo texto.
  - Así entran a ancho completo la tarjeta abierta y la siguiente cerrada, sin franja vacía.
- **Sin cambios:** los teléfonos y las tablets altas, donde la cabecera completa ya entra (`MarketCompactHeader` falso); compras, precios, pestañas, pie, scroll y botones. Si aun compacta la pantalla no entra (600×600), se sigue achicando como antes.
- **Pruebas:** `StreetArtTests.MarketCompactsItsHeaderOnlyOnShortCanvases`; `MarketCompactViewTests` (768×1024 a ancho completo con dos tarjetas; teléfonos sin compactar).

## Chulengo: botones apilados dentro del pergamino — 2026-12-10, a pedido (auditoría visual VQA-11)
- **Regla:** mientras el premio está pendiente, MULTIPLICAR y COBRAR van uno arriba del otro dentro del pergamino, debajo del medidor, donde antes el papel quedaba vacío hasta elegir. MULTIPLICAR arriba, COBRAR abajo; cada uno ocupa el 62 % del ancho del cartel, centrado (el ancho del viejo botón del cartel), sin llegar a los bordes del papel.
- COBRAR usa el mismo lugar antes y después de elegir: el COBRAR final quedó en esa posición, debajo de «PREMIO FINAL» y del aviso del ticket.
- Ya no se reserva la fila de botones debajo del cartel: el cartel crece en ese lugar en pantallas bajas (tablet 4:3, 600×720) y queda centrado igual en las altas.
- **Sin cambios:** medidor, aguja, multiplicadores, premio, anuncio, colores de los botones (`DrawStandardButton`) y el bloqueo de NIVELES mientras el cobro está pendiente. Reemplaza la fila horizontal «25 px debajo del cartel» de [market-fridge](features/market-fridge.md).
- **Pruebas:** `StreetArtTests.ChulengoPendingButtonsStackInsideTheParchmentUnderTheGauge` y `ChulengoFinalCollectStaysInsideThePopupBelowTheFinalPrizeLines`.

## Textos del tutorial con color fijo bajo el puntero — 2026-12-10 (auditoría visual P-01)
- Los estilos del titular, el cuerpo y SALTAR del tutorial usan el mismo color en normal, hover, active y focused. Antes heredaban del título un hover blanco, así que donde quedaba el puntero o el dedo el titular se volvía casi invisible sobre el globo crema (visto en Independiente a 768×1024). Mismo criterio que las etiquetas del Mercado (2026-11-26). Sin cambios de texto, tamaño ni posición.

## Guía del barrio — 2026-12-10 (reemplaza el globo crema de los tutoriales)
- El Parrillero habla desde un globo blanco de historieta con contorno negro, título Luckiest Guy rojo inclinado, flecha amarilla curva con contorno negro hasta el elemento nuevo, foco con aro amarillo y el resto oscurecido; CTA naranja de `DrawStandardButton` (SIGUIENTE / ¡DALE!) y «Saltar» en texto. Reemplaza el globo crema 320×140, el CTA azul y SALTAR de las secciones de 2026-10-25 y P-01 (los colores de texto siguen fijos bajo el puntero). Detalle, textos y niveles: [tutoriales-barrio.md](features/tutoriales-barrio.md).

### Niveles normales — pared a la cal a los costados del mural — 2026-12-12

Pedido del usuario (iPad): cuando el mural se achica y no ocupa todo el ancho, los costados se completan con pared. Entre las muestras (pintadas, revoque, verde liso, cemento y seis ladrillos) eligió el **ladrillo blanqueado a la cal**, probó en Chicago y pidió ponerlo en **todos los niveles normales** (los 11 con `ClubVisualTheme.MuralFitWhole`). El mural sigue entero, centrado y sin deformar. A cada lado va `street-mural-side-lime-{left,right}-v1` (887×887), a la escala del mural y recortada desde su borde exterior. Aparece cuando la franja es más baja que el mural a todo el ancho (tablets). Huracán dejó su franja elevada, que lo mostraba muy chico también en teléfonos, y se arma como los demás. **Reemplaza** el relleno con el fondo de barrio de San Lorenzo (2026-12-09) y River (2026-12-12); se quitaron `MuralSideFillSource` y su prueba. Los Tower Defense no cambian. Arte original generado por `tools/art/mural-side-lime-wall.swift`. Aspecto en el iPad físico: `NOT_RUN`.

### Murales vigentes en la app — 2026-12-13

Las miniaturas, el Mercado, la pizarra y la partida deben usar el mural actual de cada nivel normal de `ClubVisualTheme`; el encabezado del selector usaba el All Boys nuevo (reemplazado el 2026-12-14: ver «Mural de cabecera del selector»). La tanda pendiente de la APK anterior abarca All Boys, Vélez, Ferro, Racing, River, Boca y Huracán. Los fondos anteriores se conservan como insumos de vereda, calle y ambientación, no como mural principal. Las otras canchas conservan su arte vigente; no se reemplazan los murales de Tower Defense.

### Revisión a resolución de iPad (1640×2360) — 2026-12-13

Correcciones pedidas tras revisar el juego a esa resolución en el editor. Las tres primeras valen en toda pantalla; las del pie y las filas rigen solo en pantallas más bajas que 16:9 (lienzo lógico menor a 960).

- **Carteles del Barrio:** la animación agranda solo la silueta de cada cartel (contorno definido en píxeles del arte maestro, borde suavizado), no un rectángulo con pared y reja que se veía como un recuadro.
- **Piso de los puestos en Tower Defense:** vereda y piso se dibujan de una sola vez desde el piso embaldosado del fondo; reemplaza los dos recortes que dejaban una costura.
- **Globos de pedido:** los nueve cortes se alinean a píxeles enteros, sin líneas finas entre filas.
- **Engranaje y reloj de cocción:** bordes suavizados (ícono de 128 px con muestreo 4×4; 48 puntos redondos).
- **Filas de atrás (bajo 16:9):** suben hasta 22 unidades para que los globos de la fila delantera no tapen las caras. Los contadores de objetivos y la altura mínima de calle no cambian.
- **Nombre del nivel (bajo 16:9):** el panel azul del pie empieza apenas arriba del nombre y el escudo se achica para no pisar las tarjetas. Vale también para Tower Defense.
- **Detalles:** «Objetivos del partido» lleva una placa azul en el Mercado. La franja negra de las banderas de Chicago se mantiene: es la de la camiseta.
- **Sin cambios:** los dos hinchas del borde inferior del Barrio son parte del arte único de fondo y quedan cortados en iPad. La «O» más baja de la tipografía (Mozo, Permisos) es propia de la fuente.
- **Pendiente:** iPad físico (zona segura, barra inferior y texturas comprimidas) `NOT_RUN`.

## Mural de cabecera del selector — 2026-12-14, a pedido

La cabecera del selector, titulado «LA RUTA DEL CHORI» (antes «ELEGÍ TU CANCHA»), muestra el mural de la cancha desbloqueada más avanzada según `CampaignOrder`, Bonus Track incluidos (`StreetView.SelectorHeaderLevelId`). Un perfil nuevo ve All Boys. Se dibuja entero, centrado en la banda de 161 unidades y con las paredes laterales existentes. No cambian las tarjetas, el orden ni los desbloqueos.

## Importación de texturas y peso de la APK — 2026-12-15, a pedido

Todo lo que está en una carpeta `Resources` entra en la APK, se use o no. Unity no puede comprimir (ASTC ni ETC2) una textura con mipmaps y tamaño que no sea potencia de 2: la guarda en RGBA32 crudo (8 MB a 2048 px). La APK del 2026-12-09 llevaba unas 30 así (~95 MB de 212 MB). Reglas vigentes:

- Arte que se ve a tamaño casi natural (fondos, murales, hinchadas, hojas de personajes): sin mipmaps, NPOT «None», ASTC 6x6 en Android. Así quedaron los fondos de Boca, San Lorenzo y Los Redondos y las hojas `street-worker-direction-extension-v1`, `street-worker-direction-extension-passing-v1` y `street-parrillero-cooking-arms-v1`.
- Arte de la cocina modular que se achica mucho (comida, parrillas, mesas, barriles, bebidas, humo, calor): conserva los mipmaps contra el chispeo y en Android tiene tope de 1024 px ([modular-kitchen](features/modular-kitchen.md)).
- Los sprites de la cocina modular son assets `Sprite` sueltos: su recorte (`rect`) y `pixelsPerUnit` están en píxeles de la textura que ya viene achicada a 1024 px. `StreetKitchenPrefabBuilder` los reescala al generarlos; si se cambia el tope de tamaño hay que volver a correr «Build Reusable Prefabs». Sin eso las mesas, los barriles y el hielo se ven cortados o vacíos (pasó en la APK 0.2.83, 2026-12-15).
- Escudos grandes que se dibujan chicos (La Renga y Peregrinación, 1254 px) conservan RGBA32 sin pérdida pero con tope de 512 px en Android; `street-cocacolero-barrel-reach-v1` pasa a ASTC 6x6 como su hoja hermana `street-cocacolero-v1` (2026-12-15).
- El barrio por capas (`StreetHubEnvironment`, sin dibujarse desde el 2026-11-02) y los personajes animados pausados (`StreetHubCharacters`) se archivaron en `Assets/Archive/Street` con su código intacto ([home-hub](features/home-hub.md)). Los respaldos `street-characters` y `street-riot-fans-v1` se conservan: solo se ven si falta el atlas de un club, y son seguros baratos (~0,7 MB).
- El ícono adaptativo usa una copia de 512 px del logo generada al compilar ([android-prototype](features/android-prototype.md)).
- `StreetArtTests.MipmappedNonPowerOfTwoResourcesShipAtMost1024OnAndroid` impide que vuelva una textura así a tamaño completo.
- El arte que el juego ya no dibuja se mueve a `Assets/Archive/Street` (fuera de `Resources`, con su GUID). El 2026-12-15 se archivaron `street-parrilla-large-v2`, `street-parrilla-large-v4`, `street-parrilla-velez-v1`, `street-grill-four-zones-v1`, `street-beverage-barrel-v1` (dibujos de la cocina IMGUI anterior) y los murales reemplazados `street-mural-huracan-master-v1`, `street-mural-river-master-v1` y `street-mural-velez-master-v1`.
