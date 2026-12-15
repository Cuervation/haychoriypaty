# Current state — Hay Chori y Paty

**Corte:** 2026-12-09, rama `docs/post-cleanup-state`. Último commit de producto publicado `3f9483c` (economía igual para todos los niveles, menú de Argentinos y precios de la CGT; ver «Cambios del 2026-12-09»). Una APK `0.2.83/code85` generada desde ese commit se instaló en el celular ZY22MBNWRB el 2026-12-09 21:46 (sin abrir el juego ni smoke). El registro de APK más detallado, anterior (corte 2026-11-30, commit `f38d115`; APK no-Development `0.2.83/code85` verificada sin instalar en el Motorola): `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-f38d115-td-specialists-20261130.apk`, SHA-256 `b0b23bca73171b40a3019c47385e4deb2780c010193896c06ed917ef795296ab`. No se abrió el juego ni se hizo smoke en dispositivo (ver [android-prototype](features/android-prototype.md)). Resumen corto para retomar; las reglas están en `AGENTS.md`, el detalle en cada contrato y la [tabla de balance](../docs/BALANCE_ACTUAL_NIVELES.md). Índice: [README](README.md). Snapshot anterior: [history/current-state-snapshot-through-20261113.md](history/current-state-snapshot-through-20261113.md).

## Para retomar (Codex u otro agente)

- Unity `6000.6.3f1` (ver `ProjectSettings/ProjectVersion.txt`), proyecto Unity en la raíz del repo, escena `Assets/Scenes/Main.unity`, UI IMGUI (`StreetView` en partials). Comprobación rápida: `bash tools/git/check-repo.sh --staged`; pruebas Unity proporcionales (skill `targeted-testing`).
- Leer solo el contrato de la tarea (tabla del README). `status.md`/`decisions.md`/`history/` son historial.
- **Seguridad (2026-12-11/12):** reglas de cierre de los rankings publicadas y verificadas en Firestore; cliente con estado de pausa solo local, sin modificar el progreso privado; anuncios pausados en todo Player, premios base intactos, atajos de QA retirados/acotados al Editor. El guard de Android no-Development requiere AAB, Unity parcheado y firma explícita. Los APK de QA anteriores no se deben distribuir. Ver [Firebase](features/firebase-player.md#suspensión-preventiva-del-ranking) y [Android](features/android-prototype.md).
- Pruebas que ya fallaban y no se tocaron: EditMode `RacingBalanceAuditGameplayTests.TestedThirteenWorkerCapacityTeamWinsOnlyInExplicitTheoreticalFixture`; PlayMode `StreetPointerTests.RiotReturnOpensLevelSelectorWithoutStartingAutomaticallyAndDiscardsCoins`. Las capturas manuales del Cocacolero agachándose (`*CocacoleroCrouchFrames`) fallan también. Las pruebas `[Explicit]` son capturas/diagnósticos, no regresiones.

## Campaña (15 posiciones; posición ≠ ID)

`CampaignOrder` = `{0,1,9,2,12,3,13,11,4,5,10,6,7,14,8}`: All Boys, Chicago, **CGT - Plaza de Mayo (TD; ID9, antes «Camioneros»)**, Vélez, Argentinos, Ferro, **La Renga (TD)**, **Huracán**, Independiente, Racing, **Los Redondos (TD)**, San Lorenzo, River, **Peregrinación (TD)**, Boca.

- **Desde el 2026-12-03, a pedido, Peregrinación a Luján es la anteúltima y Boca cierra la campaña.** River abre Luján y Luján abre Boca; si se termina Luján aunque se pierda, también abre Boca, como los demás TD. Al cargar un perfil que ya tenía Boca abierto, también se abre Luján, así no queda un hueco cerrado. La primera victoria de Boca dispara la cinemática [«El Último Choripán»](features/ultimo-choripan.md).
- Atajo de QA de Los Redondos retirado (2026-12-11); el único disparador del final vuelve a ser el cobro de la primera victoria de Boca.

- **Huracán ID11 es un nivel normal desde el 2026-11-27** (antes Bonus Track): dificultad entre Ferro e Independiente, menú de Ferro + vacío, cocina pasiva; el código del bonus quedó inactivo (`IsBonusTrack == false`). No suma Puntos de Liga (tope de 14 canchas de las reglas de Firestore). [Contrato](features/huracan-bonus-track.md).
- Reglas "desde Racing" (cocina activa, Mozos, trabajadores por tickets) en `StreetSimulation.IsRacingOrLaterLevel` (ID ≥ 5 salvo Huracán y Argentinos).
- **Velocidad unificada (2026-12-14, a pedido):** en las 15 posiciones cada mejora de velocidad suma +6 % a todos los roles (máximo ×1,54); antes los Parrilleros +6 % y el resto +10 % (×1,90), y Argentinos +10 % para todos. Precios sin cambio; balance no recertificado. [Tabla](../docs/BALANCE_ACTUAL_NIVELES.md).
- Tower Defense ([contrato](features/tower-defense.md)): Camioneros mantiene la rampa ×1,20 + 0,10 por tramo y hasta 5 unidades; La Renga y Los Redondos mantienen 440 hinchas y velocidades de ×1,00 a ×2,68; se actualizaron por separado las tablas de pedidos de [La Renga](features/la-renga.md#rampa-de-hinchas-de-la-renga--2026-11-30) y [Los Redondos](features/tower-defense.md#rampa-de-hinchas-de-los-redondos--2026-11-30) (sin APK nueva); Peregrinación tiene una [rampa propia de 440 peregrinos](features/peregrinacion-lujan.md#rampa-de-hinchas-vigente--2026-11-29), de ×1,10 a ×2,30 (sin APK nueva). Balance sin certificar.

- **Anuncios recompensados (integración histórica, pausada en Player el 2026-12-11):** MULTIPLICAR (Chulengo y cierre de Tower Defense) muestra un anuncio de Unity LevelPlay y aplica el multiplicador existente solo con `OnAdRewarded`; sin premio queda el importe base. Diseño, privacidad/COPPA y pasos externos pendientes (adaptadores en Network Manager, dashboard, consentimiento, prueba en dispositivo): [LEVELPLAY_ADS.md](../docs/design/LEVELPLAY_ADS.md).

- **Ranking comunitario (2026-12-12, a pedido):** el cliente local retoma el ranking general, por nivel y la edición de apodo con el flujo anterior, sin validación competitiva de marcas en servidor. Ver [contrato](features/firebase-player.md#reapertura-del-ranking-comunitario-anterior-2026-12-12).

## Cambios del 2026-12-09 (a pedido; commit `3f9483c`)

- **Todos los niveles funcionan igual:** se quitó la excepción de Vélez (sándwiches inagotables sin stock). Todo producto con receta exige su stock de Mercado antes de arrancar; el Fernet vuelve a exigir sus ingredientes (8 + 9, mismo costo que un Vacío); Nueva Chicago paga el 25 % común de permisos ($250 + $250). Coca, cerveza y el servicio del Fernet siguen sin consumir stock. Detalle: [market-fridge.md](features/market-fridge.md), [modular-kitchen.md](features/modular-kitchen.md).
- **Argentinos (ID12):** 195 s, catálogo `0,1,4,6` (Chori, Paty, Coca, Cerveza), metas 190/130/150/150 (620), velocidad ×3,00; sin Bondiola, Vacío ni Fernet. **Cocina pasiva** (como Vélez más la cerveza; a pedido): ya no usa cocineros activos, ni Mozo, ni trabajadores por tickets (`IsRacingOrLaterLevel` excluye ahora a ID12, igual que a Huracán); plantel inicial **solo 1 Parrillero y caja inicial $10 (2026-12-10, a pedido; antes 1 P + 1 C y $500)**. Tabla: [BALANCE_ACTUAL_NIVELES.md](../docs/BALANCE_ACTUAL_NIVELES.md).
- **Metas de Ferro (2026-12-14, a pedido):** Paty 150 (antes 125), Bondiola 90 (antes 60) y cerveza 120 (antes 75); Chori 185 y Coca 155 sin cambios; total 700, reloj 195 s. Los permisos derivados pasan de $865 a $1.050.
- **Relojes tradicionales (2026-12-12, a pedido):** All Boys 110 s, Chicago 135 s, Vélez 170 s, Ferro 195 s, Huracán 210 s; Argentinos queda 180 s. Resto de los niveles tradicionales sin cambio. Fuente: [tabla maestra](../docs/BALANCE_ACTUAL_NIVELES.md).
- **CGT (ID9):** Parrillero y Cocacolero $20 / $150 / $300 / $450 (máximo 4 por rol); mejora de velocidad $5 y $100 a $800 (nueve compras, MAX ×1,54 desde la unificación a +6 % del 2026-12-14). [tower-defense.md](features/tower-defense.md).
- **Stock:** al terminar un intento de un nivel normal (ganado, perdido o abandonado) se descarta **todo** el stock comprado; la repetición de un nivel ya ganado no pide ni descuenta stock. Cerrar o matar la app a mitad de partida sigue devolviendo el stock. [market-fridge.md](features/market-fridge.md).
- Huracán ID11 es un nivel normal; el contrato `huracan-bonus-track.md` conserva su nombre por historia.
- Verificación: EditMode en batch 1.653 de 1.654 (la que falla, `HudQuotaCountersShareOneFitFontSizeAcrossAllValues`, solo falla sin gráficos). PlayMode no corrido. Balance y costos nuevos no certificados con partidas completas.

## Funciones recientes (2026-11-25 a 27)

- Ranking de hinchada: 20 filas de demostración históricas y marcas preservadas; reglas de acceso público cerradas en producción (relectura exacta, 2026-12-12); pantalla de pausa implementada localmente. [firebase-player](features/firebase-player.md).
- Perfil del hincha en el barrio (estadísticas, mail y cerrar sesión; edición del apodo público pausada) y vitrina de insignias con trofeos. [home-hub](features/home-hub.md), [visual-reference](visual-reference.md).
- La partida en curso recupera el tiempo pasado en segundo plano (hasta 1 h). [product](product.md).
- Revisión visual de todas las pantallas en 10 proporciones (16:9 a plegables) con arreglos; sin probar: recortes de cámara y barra de 3 botones. [visual-reference](visual-reference.md).
- Limpieza de assets y código sin uso (2026-11-27). [informe](../docs/reports/AUDITORIA_ASSETS_Y_LIMPIEZA.md).

- **Economía Plan C (2026-12-05), elegida por el usuario:** cobro 35 % / 25 % en repeticiones / 30 % en TD + 1 × sobrante, Chulengo hasta ×2, permisos proporcionales (All Boys y TD gratis), derrota y abandono sin devolver stock, sin reposición al desbloquear, ticket solo en la primera victoria normal, perfil nuevo con $1.000. [market-fridge](features/market-fridge.md#economía-plan-c-ascenso-exigente--2026-12-05-vigente), [análisis](../docs/design/ECONOMIA_TRES_PLANES_2026-12-05.md).
- **Economía Plan D (2026-12-06), pedida por el usuario; supersede de Plan C el cobro, los permisos y los tickets:** niveles normales 50 % / 35 % en repeticiones + 1 × sobrante, sin ticket; TD sin monedas y con 1 ticket cada 2:30 de juego activo (sobrante guardado, figurita ×1/×2/×3 al 70/20/10 %, desde 2026-12-07) y cierre propio en una sola pantalla, sin pantalla de derrota; permisos 25 % (Chicago 10 %, All Boys y TD gratis). [market-fridge](features/market-fridge.md#economía-plan-d-td-dan-tickets-y-niveles-normales-dan-monedas--2026-12-06-vigente), [propuesta](../docs/design/ECONOMIA_PLAN_D_2026-12-06.md).
- **Sin especialista / partido trabado (2026-12-05):** el cliente plantado al frente sin ninguna línea atendible se va a los 5 s; si no puede entrar plata ni alcanza para el rol que falta, la ronda termina como derrota normal a los 3 s con el motivo en pantalla. [street-automation](features/street-automation.md#2026-12-05--clientes-sin-especialista-y-partido-trabado-vigente).

## Pendiente / no verificado
- Planes C y D: cifras de un modelo, sin partidas con personas ni prueba en el celular; falta medir cuánto dura de verdad cada TD (de eso dependen los tickets) y cuántos extras se juntan.

- Huracán como nivel normal (2026-11-27): verificado con EditMode completo y PlayMode `HuracanPlaysAsANormalQuotaLevel`; falta una partida entera (victoria con Chulengo y derrota) y probarlo en el celular.
- Balance de Camioneros, Los Redondos y Huracán sin medir; nada se jugó entero en el celular.
- Voces del puestero: borradores con voces de macOS fuera del proyecto (`Logs/Acceptance/PuesteroVoces-20261126/`), no aptas para publicar.
- Disco local: ~29 GB de APKs viejas y capturas en `Builds/` y `Logs/` (no versionados).
