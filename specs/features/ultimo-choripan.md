# El Último Choripán — cinemática final

**Contrato nuevo — 2026-12-03, a pedido del usuario; guion reemplazado el 2026-12-04 por «La última brasa» (ver abajo).** El usuario eligió, entre cinco propuestas, la idea «El barrio te espera»: una fiesta sorpresa en el Barrio. Pidió que se llame **«El Último Choripán»** y que, cuando termina, al «FIN» se le agregue un **«?»**, como diciendo que puede haber niveles nuevos. Es solo presentación: no cambia la economía, los premios, los desbloqueos, el guardado ni el resultado.

## Cuándo se ve

- Aparece la **primera vez que se gana el último nivel de la campaña**: **Boca Juniors / La Boca** (ID estable 8, posición 15). Desde el 2026-12-03 el usuario pidió que Peregrinación a Luján (ID14) sea la anteúltima y que el final sea en Boca; antes se disparaba con Luján. La condición es pura y se puede probar: `StreetView.ShouldPlayUltimoChoripan(levelId, statistics)` es verdadera si `levelId` es el de la última posición de `CampaignOrder` (hoy 8) y `statistics.winsByLevel[8] == 1` **después** de cobrar el premio.
- Momento exacto: el jugador cobra el premio del Chulengo, como en cualquier nivel. Cuando la persiana termina de cerrarse se hace el cobro de siempre y `ReturnToLevels()`. Si la condición se cumple, en lugar del selector, la persiana se abre sobre la cinemática. Al terminar, el jugador queda en el **Barrio**, de día y normal.
- No se guarda nada nuevo. Una segunda victoria en Boca ya tiene `winsByLevel[8] == 2`, así que no la repite. Si la app se cierra durante la cinemática, esta se pierde: es aceptable y está documentado.
- Una victoria restaurada al abrir la app que se cobra por ese mismo camino también la dispara, porque es la misma primera victoria.

## Guion «La última brasa» (≈ 58 s; los tiempos son constantes `Finale…At` en código)

**Cambio de tono — 2026-12-04, a pedido del usuario.** La fiesta sorpresa le pareció «muy de final feliz, muy película para chicos». Eligió la propuesta «La última brasa», melancólica y nocturna: el puestero cierra solo después del último partido. Se conservan el disparador, SALTAR (sacado el 2026-12-05), la persiana con «FIN?» y el atajo temporal de prueba. La fiesta (guion del 2026-12-03) queda solo como historia en `decisions.md`/git.

| # | Tiempo | Plano | Contenido |
|---|---|---|---|
| 1 | 0–6 s | **Pitazo final** | El estadio de La Boca de noche, visto desde la calle, sin escudos ni nombres. Torres de luz encendidas y acercamiento lento. Desde los 4 s las torres se apagan de a una con un «clac» y la imagen se oscurece en escalones. Texto: «La Boca. Último partido.». Sonido: la hinchada que se apaga hasta el silencio. |
| 2 | 6–14 s | **Se fue la gente** | La calle de chapas de colores de noche, con el puesto a la izquierda que todavía humea. Siluetas oscuras de hinchas (el arte `street-boca-fans-paired-v1` oscurecido) salen de cuadro; caen los últimos papelitos y cruza un barrendero con la escoba. Texto: «Se fue la gente.». Sonido: pasos, escoba y una bocina lejana. |
| 3 | 14–22 s | **Hacer la caja** | Primer plano de las manos contando billetes sobre el mostrador, con el cuaderno abierto. Los números se escriben a mano, renglón por renglón (0,5 s cada uno, uno cada 0,58 s desde 1,4 s): «15 canchas», después los siete productos que vende el puesto con su cantidad (choripanes, patys, bondiolas, vacíos, cocas, fernets, cervezas; también los que estén en 0), «18.640 clientes» y «61 victorias», con los números reales del jugador (canchas ganadas, `deliveredByProduct[0..6]`, `customersAttended`, `wins`). Los productos los pidió el usuario el 2026-12-04; antes solo figuraban los choripanes. Sonido: billetes y lapicera. |
| 4 | 22–30 s | **Queda uno** | Primer plano de la parrilla con UN solo chorizo sobre las brasas que laten y largan chispas. Desde los 26,5 s las manos lo ponen en el pan con chimichurri. Texto: «Queda uno.». Sonido: crepitar de brasas. |
| 5 | 30–40 s | **Las fotos** | El lado de adentro de la tapa de chapa del puesto (el arte de la persiana, oscurecido) con las 15 fotos pegadas con cinta: las tarjetas del selector, con su escudo. La cámara recorre despacio en orden de campaña y termina en Boca. Sin textos. Suena un **bandoneón solo**: la primera frase (10,9 s) de la versión en bandoneón de «Muchachos» que aportó el usuario (2026-12-04; antes, una frase de tango sintetizada, que a su vez reemplazó a la radio, que «parecía un robot»). |
| 6 | 40–48 s | **El cordón** | Plano general quieto: el puestero sentado en el cordón bajo un farol, el delantal al hombro, comiendo el último choripán. Calle vacía y el estadio apagado atrás. Mastica, sube el humo y el farol parpadea. Sin música, solo ambiente nocturno. |
| 7 | 48–52 s | **¿Queda uno?** | Primer plano de la cara cansada. Una voz fuera de cuadro pregunta «—¿Queda uno?» (subtítulo). Levanta la vista con media sonrisa y sopla la brasa, que revive. Sonido: soplido y brasa que vuelve. |
| 8 | 52–55 s | **Persiana** | Baja la persiana de siempre (`street-reward-shutter-v1`) con «FIN» pintado. Sonido: la persiana que ya existe. |
| 9 | 55 s → | **FIN?** | Chispas de la brasa saltan sobre la persiana y aparece el **«?»** al lado de «FIN», con un chisporroteo (en lugar de la burbuja). A los 57 s se lee «TOCÁ PARA VOLVER AL BARRIO»; un toque termina la cinemática. |

- **Sin salteo — 2026-12-05, a pedido del usuario** («lo tienen que ver completo sin saltear»): se sacó el botón «SALTAR». La historia avanza solo con los cuadros que se muestran (como máximo 0,15 s por cuadro), así que salir de la app y volver la retoma donde estaba. El toque después de los 57 s es la única forma de salir. Límite conocido: si se cierra la app a la mitad, la cinemática no vuelve a mostrarse (no hay campo nuevo en el guardado).
- La cinemática se dibuja a pantalla completa en píxeles físicos, como la persiana. Todos los textos (carteles, subtítulos, números del cuaderno, «FIN?» y «TOCÁ PARA VOLVER AL BARRIO») usan la letra del juego, Luckiest Guy (`menuFont`), por pedido del usuario del 2026-12-04; siempre son texto en vivo y nunca van dibujados dentro del arte. Las frases largas se achican hasta entrar. Mientras está activa no se procesa ningún otro control.
- **Música:** la del Barrio queda callada durante **toda** la cinemática y vuelve sola al terminar, en el Barrio, respetando el ajuste del jugador.
- **Sonido:** efectos sintetizados por código, originales y deterministas, con `tools/audio/generate_finale_sounds.py` (solo biblioteca estándar de Python, sin servicios pagos), en `Assets/Resources/Audio/finale-*.wav`, salvo `finale-bandoneon.wav`, que es audio aportado por el usuario y el script no escribe. Suenan por una fuente propia que se corta al terminar, respetando el ajuste de efectos. Además se reusa `reward-shutter-close` en el plano 8.

| Archivo (`Audio/…`) | Momento | Contenido |
|---|---|---|
| `finale-crowd-fade` | 0 s | Hinchada que se apaga hasta el silencio (≈ 5 s) |
| `finale-floodlight-clac` | 4,0 / 4,4 / 4,8 / 5,2 s | Golpe seco de contactor y zumbido que se corta |
| `finale-street-night` | 6 s | Pasos que se alejan, escoba y bocina lejana (≈ 8 s) |
| `finale-caja` | 14 s | Billetes que se cuentan y un trazo corto de lapicera en cada uno de los 10 renglones (≈ 8 s) |
| `finale-embers` | 22 s | Crepitar de brasas (≈ 8 s) |
| `finale-bandoneon` | 30 s | Primera de las cuatro frases (10,909 s, un cuarto exacto) de `Muchachos_Tango_Argentino_Bandoneon_20pct_Lento_LOOP.wav`, aportado por el usuario el 2026-12-04: estéreo 32 kHz sin remuestrear (`forceToMono: 0`, mismo GUID), fundido de entrada de 5 ms y de salida de 0,8 s; entra 0,9 s en el plano 6. Los derechos de la melodía son los mismos que los de la música del barrio: verificar licencia antes de publicar |
| `finale-night-ambience` | 40 s | Noche: viento suave, grillos y un perro lejos (≈ 8 s) |
| `finale-ember-blow` | 50,4 s | Soplido y brasa que revive (≈ 2 s) |
| `finale-spark` | 55,6 s | Chisporroteo del «?» |

## Arte: nuevo con alternativa provisoria

Las imágenes nuevas van en `Assets/Art/Street/Resources/Finale/` y se generan con el ImageGen de Codex (sin API paga). El código **funciona sin ellas**: si falta un archivo, usa la alternativa indicada. Las 8 imágenes de la fiesta del 2026-12-03 se borraron el 2026-12-04 a pedido del usuario (quedan en el historial de Git, commit `8207e7f`).

| Archivo (`Resources/Finale/…`) | Uso | Alternativa provisoria |
|---|---|---|
| `finale-boca-stadium-on-v1.png` | Plano 1 (luces prendidas) | `street-hub-stadium-v1` con tinte de noche |
| `finale-boca-stadium-off-v1.png` | Plano 1 (luces apagadas, por escalones) | La misma, más oscura |
| `finale-boca-street-night-v1.png` | Planos 2 y 6 | `street-background-boca-v1` con tinte de noche |
| `finale-barrendero-v1.png` (hoja 2×1) | Plano 2 | Sin barrendero |
| `finale-caja-hands-v1.png` | Plano 3 | Mostrador y hoja de cuaderno dibujados por código |
| `finale-parrilla-ultimo-v1.png` | Plano 4a | Fondo oscuro con brasas por código |
| `finale-parrilla-pan-v1.png` | Plano 4b (desde 26,5 s) | La imagen 4a con más acercamiento |
| `finale-puestero-cordon-v1.png` (hoja 2×1) | Plano 6 | Sin personaje (calle vacía) |
| `finale-puestero-face-tired-v1.png` | Plano 7a | Retrato `street-parrillero-icon` en penumbra |
| `finale-puestero-face-smile-v1.png` | Plano 7b (desde 49,6 s) | La imagen 7a |

Las brasas, chispas, humo, papelitos, el parpadeo del farol, las cintas de las fotos, los números del cuaderno y el oscurecido de las siluetas se hacen por código. La tapa del puesto es el arte de la persiana, las fotos son las tarjetas del selector y la persiana final es la de siempre.

### Reglas comunes de generación

Estilo de dibujo animado casual 2D para celular, con contornos oscuros limpios, sombreado cel y formas redondeadas, como `street-hub-stadium-v1` y `street-parrillero-icon`; ahora con **paleta nocturna y melancólica**: azules profundos, luz cálida de farol y de brasa, sin fiesta ni confeti. El **puestero** es exactamente el personaje de `street-parrillero-icon.png`/portada (rulos castaños, cara redonda, delantal blanco manchado, sin remera); pasarlo como referencia de identidad cada vez que aparece. Nunca hornear texto, números, logos, escudos reales, UI ni marcas de agua. Sin mesas para sentarse (puesto callejero). El único producto que se ve es el choripán. Importador como el resto: Sprite, NPOT none, sin mipmaps, ASTC 6x6 en Android, Clamp/Bilinear. Registrar en `Assets/Art/Street/GenerationPrompts.md` prompt, tamaño y SHA-256.

### Prompts

1. **`finale-boca-stadium-on-v1.png`** — vertical 1024×1536, opaca. Referencias: `street-hub-stadium-v1.png` (estilo) y `street-background-boca-v1.png` (barrio). «Night. A big old football stadium in La Boca seen from the street outside, low angle, filling the upper two thirds: tall stands painted in plain blue and yellow blocks (NO crest, NO letters, NO sponsor), four tall floodlight towers ON with bright white lamps, light haze above the stadium. Foreground: empty cobbled street and a sidewalk with a curb, a couple of colorful corrugated-metal houses at the edges, paper streamers on the ground. Nobody in the street. Deep blue sky, few stars.»
2. **`finale-boca-stadium-off-v1.png`** — *precise-object-edit* de la 1, mismo encuadre exacto. «Same exact image, but the four floodlight towers are now OFF (dark lamps, no haze), the stadium is a dark silhouette lit only by moonlight, the street darker; only one warm street lamp stays on. Nothing else changes.»
3. **`finale-boca-street-night-v1.png`** — vertical 1024×1536, opaca. Referencia `street-background-boca-v1.png`. «Night after a match in La Boca: an empty street lined with colorful corrugated-metal houses (conventillos) in muted night colors. On the LEFT third, a small street food stall (choripán grill cart with a metal lid, no seats, no tables) still giving off a thin column of smoke, its grill glowing faintly. On the RIGHT third, an old street lamp casting a warm cone of light onto the sidewalk. In the far background, at the end of the street, the dark silhouette of the stadium with its floodlights off. Foreground: the curb of the sidewalk running horizontally across the lower quarter, empty, with a few paper streamers and confetti on the asphalt. Melancholic, quiet, deep blue night. No people, no text, no logos.»
4. **`finale-barrendero-v1.png`** — hoja de 2 cuadros en una fila, ≈1280×768, transparente. «A tired night street sweeper (orange high-visibility vest over a dark jacket, cap) pushing a wide broom, seen from the side walking to the right; 2-frame sweep cycle (broom forward / broom back), same scale, feet on a common baseline, transparent gutters, night lighting.»
5. **`finale-caja-hands-v1.png`** — vertical 1024×1536, opaca. «Top-down close-up on the wooden counter of a street choripán stall at night, lit by a single warm bulb: the stall owner's hands (same skin tone as the reference character, white stained apron edge visible at the top) counting a small stack of generic banknotes (plain colors, no real currency designs, no numbers). In the LOWER HALF, an open spiral notebook with two EMPTY lined pages filling roughly the area from 15% to 85% of the width and 50% to 92% of the height, with a pencil beside it. A tin box with coins, a few napkins. No writing on the notebook, no text anywhere.»
6. **`finale-parrilla-ultimo-v1.png`** — vertical 1024×1536, opaca. «Dramatic close-up of a street grill (parrilla) at night: glowing orange embers under the iron grate, the grate almost empty, ONE single chorizo sausage in the center, juicy and browned, a few small sparks and a thin wisp of smoke. Dark surroundings, the embers are the main light. No people, no text.»
7. **`finale-parrilla-pan-v1.png`** — *precise-object-edit* de la 6. «Same grill and camera; now the stall owner's hands (from the reference) come in from the top holding an open bread roll and place that single chorizo into it, green chimichurri spooned on top. Embers still glowing. Nothing else changes.»
8. **`finale-puestero-cordon-v1.png`** — hoja de 2 cuadros, ≈2048×1024, transparente. «The puestero (exact character of the reference: brown curly hair, round face, white stained apron) sitting alone on a street curb, seen from the front three-quarter, the apron taken off and hung over one shoulder, tired; holding a choripán in bread with both hands. Frame 1: taking a bite. Frame 2: chewing, looking down the empty street, a calm tired face. Warm street-lamp light from above-right, night colors. Same scale/baseline, transparent background (no curb drawn).»
9. **`finale-puestero-face-tired-v1.png`** — vertical 1024×1536, opaca. «Cinematic close-up of the puestero's face (exact reference character) at night, lit from below by the orange glow of embers, tired eyes looking down, sweat and a smudge of soot on the cheek, a bit of smoke drifting. Dark blue background with soft bokeh of a street lamp. Emotional but not sad.»
10. **`finale-puestero-face-smile-v1.png`** — *precise-object-edit* de la 9. «Same framing and light; he lifts his eyes toward someone off-camera with a small, tired half smile, as if answering "yes, there is one more". Nothing else changes.»

## Criterios de aceptación

Obligatorios:
- **C1** `ShouldPlayUltimoChoripan` es verdadera solo con ID8 (Boca, última posición) y `winsByLevel[8] == 1`. Es falsa con 0 o 2 o más victorias, con otros IDs y con estadísticas nulas o cortas.
- **C2** Al cobrar la primera victoria de Boca, la persiana se abre sobre la cinemática y no sobre el selector. El cobro, el saldo, los desbloqueos y las estadísticas quedan idénticos a los de un cobro sin cinemática.
- **C3** Al tocar después de «FIN?», la cinemática termina y el Barrio queda activo (`hubActive`, sin selector, Mercado ni otra pantalla).
- **C4** No hay forma de saltear: no existe «SALTAR», ningún toque antes de los 57 s adelanta ni termina la cinemática, y un cuadro largo (o volver de segundo plano) no la hace avanzar más de 0,15 s.
- **C5** Si falta cualquiera de las imágenes nuevas, la cinemática se dibuja completa con la alternativa provisoria, sin excepciones en la consola.
- **C6** Compila en Editor y en Android, y no hay errores nuevos en la Console.
- **C9** La música del Barrio no suena en ningún momento de la cinemática y vuelve al terminar. Terminar corta los sonidos propios de la cinemática.
- **C10** El cuaderno del plano 3 muestra los diez números reales del jugador con formato `es-AR`: canchas, los siete productos del catálogo en su orden, clientes y victorias.

Opcionales:
- **C7** Revisión visual en Game View de los nueve planos a 720×1280 y en una proporción alta (por ejemplo 1080×2400).
- **C8** Prueba en el celular: NOT_RUN hasta que se pida una APK.

## Límites

- No se agregan productos, niveles, monedas, insignias ni campos al guardado. La insignia «Campeón del Barrio» y el botón «Ver la final» se propusieron pero **no están autorizados**. El «?» no promete ni habilita niveles nuevos.
- No se cambia el flujo de victoria de ningún otro nivel ni las victorias siguientes de Boca.

## Implementación y validación — 2026-12-03

- Código: `Assets/Scripts/UI/StreetView.UltimoChoripan.cs` (nuevo). Enganches mínimos: `StreetView.RewardShutter.cs` (la persiana del cobro abre sobre la cinemática), `StreetView.cs` (`Update`, `OnGUI`, la música del Barrio callada hasta el plano 3 y la liberación de recursos).
- Detalles técnicos que salieron en la revisión visual: (1) los fondos se dibujan con mezcla alfa activa, porque sin ella IMGUI ignora `GUI.color`, y los tintes se convierten a espacio lineal para que la noche se vea de noche; (2) el texto se dibuja solo en cinco tamaños de glifo precargados, escalados por matriz, con un estilo por color; (3) «FIN?» queda un poco por encima del centro, porque centrado exacto en la pantalla IMGUI lo dibujaba como bloques blancos; (4) «SALTAR» usa una marca propia de «activa», porque restar 52,5 s al inicio podía dar un tiempo negativo justo después de abrir la app.
- **C1 PASS**: EditMode `UltimoChoripanTests`, 4 métodos y 10 casos (32/32 junto con `StreetRewardShutterTests`).
- **C2 NOT_RUN**: el enganche en el cobro se revisó en el código, pero no se ejecutó una victoria real de Luján hasta el cobro. Que `game.Sim.LevelIndex` valga 14 en el cobro de un Tower Defense tampoco se comprobó en ejecución.
- **C3 PASS** y **C4 PASS**: PlayMode `SkipLeadsToFinQuestionAndOnlyTheFinalTapReturnsToTheBarrio`.
- **C5 PASS**: PlayMode `EveryShotDrawsWithProvisionalArtWithoutErrors` (13 momentos, sin logs inesperados), todavía sin ninguna imagen de `Finale/`.
- **C6 PASS** en Editor: compila sin errores nuevos y la Console queda limpia después de las pruebas. Compilación Android: NOT_RUN.
- **C7 PASS parcial**: `CaptureEveryShot` [Explicit] a 720×1280, revisada plano por plano (capturas ignoradas por Git en `Logs/Acceptance/UltimoChoripan/shots/`). No se probó otra proporción.
- **C8 NOT_RUN**: no se generó APK.
- La validación independiente que pide `AGENTS.md` para cambios complejos sigue pendiente.
- **Arte definitivo — 2026-12-03**: Codex generó los 8 PNG de `Finale/`; los prompts, tamaños y SHA-256 están en `GenerationPrompts.md`. Importados como Sprite, sin mipmaps, NPOT none, ASTC 6x6 en Android y tamaño máximo 4096 solo para las tres hojas anchas. Con ese arte, C3, C4 y C5 vuelven a dar PASS (PlayMode 3/3) y `CaptureEveryShot` se revisó de nuevo. Diferencias aceptadas: los fondos conservan el encuadre del Barrio, pero no coinciden píxel a píxel con él; en la hoja de caminata los cuadros 2 y 4 se parecen mucho.
- **Video de revisión**: `RecordVideoFrames` [Explicit] graba 59,5 s a 24 fps con 720×1280. Un script local de AVFoundation lo arma con los mismos sonidos del juego. El resultado, `Logs/Acceptance/UltimoChoripan/ultimo-choripan-cinematica.mp4`, queda ignorado por Git.
- **Final en Boca — 2026-12-03, a pedido**: el usuario pidió que Luján sea anteúltima y que el final sea en Boca. `CampaignOrder` ahora es `…,7,14,8`, el disparador toma la última posición y el texto del plano 1 dice «Después de la Bombonera…». El arte no cambió: nada era propio de Luján. Además, el usuario pidió sacar «¡GRACIAS POR JUGAR!», así que el plano 7 queda sin texto. C1 se actualizó a ID8. Las notas de C2 que hablan de Luján son históricas: Boca es tradicional, así que en su cobro `game.Sim.LevelIndex` vale 8 sin pasar por el runtime TD.

## Implementación y validación — 2026-12-04 («La última brasa»)

- Código: `StreetView.UltimoChoripan.cs` reescrito con los 9 planos nuevos; se conservan el disparador, SALTAR, la persiana con «FIN?», el sistema de texto y el atajo temporal. Los sonidos van por una fuente propia (`UltimoChoripanAudio`) con una tabla de momentos (`FinaleSoundCues`); un sonido solo arranca si se llega a tiempo, así que saltar o un cuadro largo nunca disparan una tanda atrasada. La música del Barrio queda callada durante toda la cinemática.
- Arte: Codex generó los 10 PNG de la tabla (prompts, tamaños y SHA-256 en `GenerationPrompts.md`). Importación como el resto (Sprite, sin mipmaps, NPOT none, ASTC 6x6 en Android). Las posiciones que el código usa dentro de cada lámina (renglones del cuaderno, farol, cordón y humo del puesto) están en constantes normalizadas junto al dibujo. Diferencias aceptadas: los pares para fundido conservan encuadre y tamaño pero no coinciden píxel a píxel; la hoja del cordón quedó de 1774×887. La calle se tiñe un poco más fría en código porque en el celular se leía como atardecer.
- Sonido: `tools/audio/generate_finale_sounds.py` generó los 9 `finale-*.wav` (mono, 44,1 kHz; importados como Vorbis).
- Bandoneón con «Muchachos» (2026-12-04, después del APK de `f73b80f`): `finale-bandoneon.wav` pasa a ser la primera frase del WAV de bandoneón del usuario (ver tabla de audio) y el bandoneón sintetizado sale del script, que ahora genera 8 clips. Importación PASS en la copia batch (mismo GUID, sin errores) y EditMode `UltimoChoripanTests` 11/11 PASS. Video de revisión rearmado con los mismos cuadros: `Logs/Acceptance/UltimoChoripan/ultima-brasa-cinematica-muchachos.mp4`. **NOT_RUN:** PlayMode (no cambió código), escucha humana y dispositivo.
- Cuaderno con los siete productos (2026-12-04): `finaleStats` pasa de 4 a 10 valores (canchas, `deliveredByProduct[0..6]`, clientes, victorias), renglones de 0,5 s cada 0,58 s y letra a `lineHeight * .72`; `finale-caja.wav` regenerado con 10 trazos (los otros 7 clips del script salen idénticos byte a byte). Compila; EditMode `UltimoChoripanTests` 11/11 PASS; PlayMode `UltimoChoripanViewTests` 4/4 PASS con captura `03b-caja-numeros` revisada (los 10 renglones entran y se leen a 720×1280). Video: `Logs/Acceptance/UltimoChoripan/ultima-brasa-cinematica-cuaderno.mp4`. **NOT_RUN:** otras relaciones de aspecto y dispositivo.
- Validación: compila sin errores (Editor, copia del proyecto en modo batch) y EditMode `UltimoChoripanTests` da 11/11 PASS (C1). PlayMode con editor gráfico sobre una copia del proyecto: `SkipLeadsToFinQuestionAndOnlyTheFinalTapReturnsToTheBarrio` PASS (C3, C4) y `EveryShotDrawsWithProvisionalArtWithoutErrors` PASS con el arte nuevo (C5 con arte; sin arte, solo revisado en código). `CaptureEveryShot` revisada a 720×1280 (C7 parcial: no se probó otra proporción). C9: la música del Barrio se calla con `UltimoChoripanMutesHubMusic`; revisado en código, sin escucha en el editor. C10: PASS en la captura del cuaderno con los números de ejemplo. C2, compilación Android y C8: NOT_RUN. El editor principal no se usó porque estaba trabado en «Hold on...» con la pantalla bloqueada.
- Validación del 2026-12-05 (sin salteo): en el Editor abierto, EditMode `UltimoChoripanTests` y PlayMode `NothingSkipsTheStoryAndOnlyTheFinalTapReturnsToTheBarrio` (reemplaza a la prueba de SALTAR) y `EveryShotDrawsWithProvisionalArtWithoutErrors` PASS. Salir de la app a la mitad en un celular: NOT_RUN.

## ⚠️ Atajo temporal de prueba — 2026-12-04 (SACAR ANTES DE PRODUCCIÓN)

Pedido del usuario: «Cuando terminen Los Redondos de la forma que sea, perdiendo o ganando, que muestre la cinemática. Esto no va a quedar así, es solo para testearlo; antes de salir a prod lo sacamos.»

- Mientras `UltimoChoripanLosRedondosTestHook` (en `StreetView.UltimoChoripan.cs`) valga `true`, al salir del resultado de **Los Redondos (ID10)** se reproduce «El Último Choripán», sin importar si se ganó o se perdió y aunque no sea la primera vez. Las salidas que lo disparan son el cobro con la persiana, «NIVELES», «SIGUIENTE PARTIDO» y «VOLVER A NIVELES». Salir a mitad de la partida no lo dispara.
- No cambia el cobro, los desbloqueos, las estadísticas ni el guardado: la cinemática empieza después de que la salida de siempre ya terminó bien.
- **Para sacarlo:** borrar el campo `UltimoChoripanLosRedondosTestHook`, el método `StartUltimoChoripanTestHook` y sus 4 llamadas (marcadas `TEMPORARY`, en `StreetView.RewardShutter.cs` y `StreetView.Input.cs`), y después esta sección y la línea de `current-state.md`.
