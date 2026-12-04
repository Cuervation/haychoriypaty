# El Último Choripán — cinemática final

**Contrato nuevo — 2026-12-03, a pedido del usuario.** El usuario eligió, entre cinco propuestas, la idea «El barrio te espera»: una fiesta sorpresa en el Barrio. Pidió que se llame **«El Último Choripán»** y que, cuando termina, al «FIN» se le agregue un **«?»**, como diciendo que puede haber niveles nuevos. Es solo presentación: no cambia la economía, los premios, los desbloqueos, el guardado ni el resultado.

## Cuándo se ve

- Aparece la **primera vez que se gana el último nivel de la campaña**: **Boca Juniors / La Boca** (ID estable 8, posición 15). Desde el 2026-12-03 el usuario pidió que Peregrinación a Luján (ID14) sea la anteúltima y que el final sea en Boca; antes se disparaba con Luján. La condición es pura y se puede probar: `StreetView.ShouldPlayUltimoChoripan(levelId, statistics)` es verdadera si `levelId` es el de la última posición de `CampaignOrder` (hoy 8) y `statistics.winsByLevel[8] == 1` **después** de cobrar el premio.
- Momento exacto: el jugador cobra el premio del Chulengo, como en cualquier nivel. Cuando la persiana termina de cerrarse se hace el cobro de siempre y `ReturnToLevels()`. Si la condición se cumple, en lugar del selector, la persiana se abre sobre la cinemática. Al terminar, el jugador queda en el **Barrio**, de día y normal.
- No se guarda nada nuevo. Una segunda victoria en Boca ya tiene `winsByLevel[8] == 2`, así que no la repite. Si la app se cierra durante la cinemática, esta se pierde: es aceptable y está documentado.
- Una victoria restaurada al abrir la app que se cobra por ese mismo camino también la dispara, porque es la misma primera victoria.

## Guion (≈ 58 s; los tiempos son `FinaleShot` en código)

| # | Tiempo | Plano | Contenido |
|---|---|---|---|
| 1 | 0–7 s | **Vuelta al barrio** | El Barrio **de noche**, apagado y vacío; acercamiento lento al puesto JUGAR. El puestero entra de espaldas desde abajo, caminando con el delantal al hombro. Textos: «Después de la Bombonera…» → «…de vuelta en el barrio» (antes «Después de la peregrinación…»). |
| 2 | 7–10 s | **¿Y acá qué pasó?** | El puestero se frena frente al puesto apagado. Una lamparita parpadea. Texto: «¿Y acá qué pasó?». |
| 3 | 10–11 s | **¡SORPRESA!** | Destello blanco y se encienden todas las luces. Cartel «¡SORPRESA!» con rebote. Explota el confeti, arranca la música del Barrio y el puestero levanta los brazos sorprendido. |
| 4 | 11–20 s | **La fiesta** | El Barrio de fiesta, de noche: guirnaldas, estadio iluminado y fuegos artificiales. Abajo, la hinchada mezclada de todos los clubes salta; los cinco roles (Parrillero, Premium, Mozo, Cocacolero, Fernetero) festejan. |
| 5 | 20–30 s | **El Último Choripán** | Primer plano: el equipo le alcanza al puestero el último choripán (20–25 s); él le da el mordisco con los ojos cerrados (25–30 s). Cartel de título «EL ÚLTIMO CHORIPÁN». |
| 6 | 30–42 s | **El recorrido** | Sobre la fiesta oscurecida cuelga una soga con **15 fotos**, una por posición de la campaña, que caen de a una cada 0,5 s. Son las mismas tarjetas del selector, con el escudo de cada club. Debajo van los números del jugador: canchas ganadas, choris vendidos (`deliveredByProduct[0]`), hinchas atendidos (`customersAttended`) y partidos ganados (`wins`). |
| 7 | 42–50 s | **Festejo final** | Plano general de la fiesta con los fuegos en su punto máximo, sin texto (el usuario pidió sacar «¡GRACIAS POR JUGAR!» el 2026-12-03). |
| 8 | 50–55 s | **Persiana** | Baja despacio la persiana del puesto (el arte `street-reward-shutter-v1`) con «FIN» pintado. |
| 9 | 55 s → | **FIN?** | Un instante después aparece **«?»** al lado de «FIN», con un rebote y el sonido `order-complete-bubble`. A los 1,5 s se lee «TOCÁ PARA VOLVER AL BARRIO»; un toque termina la cinemática. |

- **SALTAR** (con `StreetView.DrawStandardButton`, arriba a la derecha) aparece a partir de 1,5 s. Saltar lleva a los 52,5 s, con la persiana ya bajando (plano 8), y sigue sola hasta «FIN» y el «?», así que el «?» nunca se pierde. El toque final es la única forma de salir.
- La cinemática se dibuja a pantalla completa en píxeles físicos, como la persiana. Usa la fuente Luckiest Guy (`menuFont`) para los carteles y Google Sans para los textos chicos, con texto en vivo y nunca dibujado dentro del arte. Mientras está activa no se procesa ningún otro control y no suena la música del Barrio hasta el plano 3.
- Música: la del Barrio, que ya existe, desde el plano 3, respetando el ajuste de música del jugador. Efectos: los que ya existen (persiana, burbuja y monedas para los fuegos). No se agrega audio nuevo en este corte.

## Arte: nuevo con alternativa provisoria

Las imágenes nuevas van en `Assets/Art/Street/Resources/Finale/` y se generan con el ImageGen de Codex, el mismo método que el resto del arte (sin API paga). El código **funciona sin ellas**: si falta un archivo, usa la alternativa existente indicada abajo. Así la cinemática se puede probar ya y mejora sola cuando llega cada imagen, sin tocar código.

| Archivo (`Resources/Finale/…`) | Uso | Alternativa provisoria |
|---|---|---|
| `finale-barrio-night-v1.png` | Planos 1–2 | `street-hub-stadium-v1` oscurecido con tinte azul noche |
| `finale-barrio-party-v1.png` | Planos 3, 4, 6 y 7 | `street-hub-stadium-v1` con tinte cálido de noche + guirnaldas por código |
| `finale-puestero-walk-back-v1.png` (hoja 4×1) | Plano 1 | Sin personaje caminando |
| `finale-puestero-surprised-v1.png` (hoja 2×1) | Planos 2–4 y 7 | Planos 3–4 y 7: el retrato `street-parrillero-icon` sube desde abajo y rebota; plano 2 sin personaje |
| `finale-crowd-mixed-v1.png` | Plano 4 (franja inferior que salta) | Sin hinchada en primer plano |
| `finale-workers-cheer-v1.png` (hoja 5×1) | Planos 4 y 7 | Sin trabajadores en primer plano |
| `finale-ultimo-choripan-receive-v1.png` | Plano 5a | Portada (`IntroBackdropResource`) con acercamiento lento |
| `finale-ultimo-choripan-bite-v1.png` | Plano 5b | La misma imagen de 5a, con más acercamiento |

El confeti, los fuegos, las guirnaldas y las lamparitas se hacen por código. Las fotos del recorrido son las tarjetas del selector. La persiana es la de siempre.

### Reglas comunes de generación

Estilo de dibujo animado casual 2D para celular, con contornos oscuros limpios, sombreado cel y formas redondeadas, igual que `street-hub-stadium-v1` y `street-parrillero-icon`. El **puestero** es exactamente el personaje de `street-parrillero-icon.png`/portada: rulos castaños, cara redonda y sonriente, delantal blanco manchado, sin remera. Pasar ese archivo como referencia de identidad en cada imagen donde aparece. Nunca hornear texto, logos, UI ni marcas de agua. No dibujar mesas para sentarse (puesto callejero, gente de pie). Los productos son solo los del catálogo (choripán en pan). Importador como el resto: Sprite, NPOT none, sin mipmaps, sin compresión por defecto, ASTC 6x6 en Android (igual que `street-hub-stadium-v1`), Clamp/Bilinear y tamaño máximo 4096 solo para las hojas de más de 2048 px de ancho. Registrar en `Assets/Art/Street/GenerationPrompts.md` el prompt, el tamaño y el SHA-256.

### Prompts

1. **`finale-barrio-night-v1.png`** — *precise-object-edit* de `street-hub-stadium-v1.png` (841×1870, opaca). «Same exact composition, camera, buildings, stall, market, gate, stadium and street of the reference, but at NIGHT after closing time: deep blue moonlit sky with a few stars, stadium floodlights OFF, shop shutters and the JUGAR stall closed and dark, market lights off, one single warm street lamp near the stall barely lit. Completely EMPTY: no people, no police, no seller, no fans, no clothes on the blanket. Quiet, slightly melancholic but cozy. No text on signs, no logos added, no UI.»
2. **`finale-barrio-party-v1.png`** — *precise-object-edit* de la misma imagen (841×1870, opaca). «Same exact composition at NIGHT during a huge surprise street party for the stall owner: stadium floodlights ON, warm string lights / bulb garlands zig-zagging across the whole street, colorful paper bunting in many football-club colors (no crests or real logos), confetti on the pavement, every window lit, the JUGAR stall glowing warm with smoke from the grill. Keep the lower third of the street EMPTY of people (characters are layered later). No text, no UI, no seated tables.»
3. **`finale-puestero-walk-back-v1.png`** — 4 cuadros en una fila (≈2048×640, transparente). «The puestero seen from BEHIND walking away from camera up the street, tired, apron strap over one shoulder, a rolled bag in one hand; 4-frame walk cycle (contact, passing, contact, passing), same scale, feet on a common baseline, transparent gutters.»
4. **`finale-puestero-surprised-v1.png`** — 2 cuadros (≈1280×768, transparente). «Puestero full body, front three-quarter: (1) stopped, scratching his head, puzzled; (2) arms thrown up, mouth wide open laughing, totally surprised. Same scale/baseline.»
5. **`finale-crowd-mixed-v1.png`** — franja (≈2048×700, transparente). «A dense back-to-front row of cheering Argentine football supporters seen from behind/three-quarter, arms up, jumping, scarves and flags, wearing shirts with plain stripes and colors of many different clubs mixed together (black-white, blue-gold, red, light-blue-white, red-white, green-white, blue-red, etc.) — NO real crests, sponsors or numbers. Bottom edge cut flat; top edge silhouettes of raised hands.»
6. **`finale-workers-cheer-v1.png`** — 5 cuadros en una fila (≈2560×640, transparente). «The game's five stall workers celebrating, one per cell, same scale/baseline: Parrillero (white stained apron), Parrillero Premium (blue apron), Mozo (green apron), Cocacolero (red shirt, holding a 600 ml cola bottle up), Fernetero (dark shirt, holding a large fernet cup up). Jumping/fists up, big smiles.» Usar como referencia los retratos de las cards de contratación.
7. **`finale-ultimo-choripan-receive-v1.png`** — lámina vertical (1024×1536, opaca). «Close-up, night party light with bokeh bulb garlands and a lit stadium behind: the puestero, sweaty and moved, receives with both hands ONE perfect choripán on a napkin, handed to him from the left and right by his team's hands (white, blue and green apron sleeves). He looks at it like a trophy. Warm, emotional, funny.»
8. **`finale-ultimo-choripan-bite-v1.png`** — lámina vertical (1024×1536, opaca); misma escena y encuadre que la 7. «He takes a huge bite, eyes closed in bliss, chimichurri on his cheek, team hands patting his shoulders, confetti falling.»

## Criterios de aceptación

Obligatorios:
- **C1** `ShouldPlayUltimoChoripan` es verdadera solo con ID8 (Boca, última posición) y `winsByLevel[8] == 1`. Es falsa con 0 o 2 o más victorias, con otros IDs y con estadísticas nulas o cortas.
- **C2** Al cobrar la primera victoria de Boca, la persiana se abre sobre la cinemática y no sobre el selector. El cobro, el saldo, los desbloqueos y las estadísticas quedan idénticos a los de un cobro sin cinemática.
- **C3** Al tocar después de «FIN?», la cinemática termina y el Barrio queda activo (`hubActive`, sin selector, Mercado ni otra pantalla).
- **C4** «SALTAR» lleva al cierre (persiana a los 52,5 s) y el «?» igual aparece. Antes del plano 9 un toque fuera de «SALTAR» no termina la cinemática.
- **C5** Si falta cualquiera de las imágenes nuevas, la cinemática se dibuja completa con la alternativa provisoria, sin excepciones en la consola.
- **C6** Compila en Editor y en Android, y no hay errores nuevos en la Console.

Opcionales:
- **C7** Revisión visual en Game View de los planos 1, 3, 5, 6 y 9 a 1080×1920 y en una proporción alta (por ejemplo 1080×2400).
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

## ⚠️ Atajo temporal de prueba — 2026-12-04 (SACAR ANTES DE PRODUCCIÓN)

Pedido del usuario: «Cuando terminen Los Redondos de la forma que sea, perdiendo o ganando, que muestre la cinemática. Esto no va a quedar así, es solo para testearlo; antes de salir a prod lo sacamos.»

- Mientras `UltimoChoripanLosRedondosTestHook` (en `StreetView.UltimoChoripan.cs`) valga `true`, al salir del resultado de **Los Redondos (ID10)** se reproduce «El Último Choripán», sin importar si se ganó o se perdió y aunque no sea la primera vez. Las salidas que lo disparan son el cobro con la persiana, «NIVELES», «SIGUIENTE PARTIDO» y «VOLVER A NIVELES». Salir a mitad de la partida no lo dispara.
- No cambia el cobro, los desbloqueos, las estadísticas ni el guardado: la cinemática empieza después de que la salida de siempre ya terminó bien.
- **Para sacarlo:** borrar el campo `UltimoChoripanLosRedondosTestHook`, el método `StartUltimoChoripanTestHook` y sus 4 llamadas (marcadas `TEMPORARY`, en `StreetView.RewardShutter.cs` y `StreetView.Input.cs`), y después esta sección y la línea de `current-state.md`.
