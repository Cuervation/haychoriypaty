# Android — 2026-12-15: APK Development de `63b3df7` (Perfil y Ranking con estilo «Persiana metálica») (**BUILD/ARTEFACTO/INSTALACIÓN PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-2cc6645a04`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 595 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-63b3df7-persiana-20261215.apk`, **153114997 bytes**, SHA-256 `662ed2b2e629bab273d8ec82954c6220aeeac0e5f2468becbff779cfed4683be`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Reemplaza en Perfil y en las dos pestañas del Ranking la «Chapa de madera» por la persiana azul con fichas crema (opción 6 de las maquetas). No es una release de Play Store. **Instalación PASS (a pedido):** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`), sin borrar datos; `versionName=0.2.83`, `lastUpdateTime=2026-12-15 17:49:37`. **Arranque PASS:** el proceso abrió y siguió vivo a los 6 s. **NOT_RUN:** recorrer a mano Perfil y Ranking en el celular.

# Android — 2026-12-15: APK Development de `417829a` (Ranking por nivel con estilo chapa de madera) (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-75f87342f6`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 584 s, 0 errores / 11 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-417829a-ranking-nivel-20261215.apk`, **153117137 bytes**, SHA-256 `57a8ad2e3bc6a138406fb503e33e88d9b889c9ea25af5d68b63eb2c013b9622f`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Suma a la APK de `329ef1b` la pestaña POR NIVEL del Ranking con tablones, monedas y barra de bronce. No es una release de Play Store. **Instalación en el celular: NOT_RUN** (pedida, pero adb no detectó el Motorola conectado al terminar el build).

# Android — 2026-12-16: APK Development de `1cb4894` (CGT con 400 hinchas, pedidos de hasta 12 unidades y sin tope de trabajadores) (**BUILD/ARTEFACTO PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-1f31d92d2b`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 847 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-1cb4894-cgt400-20261216.apk`, **153883035 bytes**, SHA-256 `26dbbab32291d67d6127ba1a351dc298108cc2a85124c811d279c7fe59faa547`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Suma la CGT nueva y la fila propia del Ranking en verde (`a090b7e`). No es una release de Play Store. **Instalación PASS (a pedido):** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`) sin borrar datos (`firstInstallTime` 2026-10-03 sin cambios; `lastUpdateTime=2026-12-17 00:13:04`). **NOT_RUN:** abrir y probar la app en el celular (el cable se desconectó justo después de instalar); ganar la CGT con el equipo máximo; batería EditMode/PlayMode completa. Las reglas de Firestore con tope 400 se desplegaron el 2026-12-17 (a pedido), después de la APK.

# Android — 2026-12-16: APK Development sobre `91dfa7c` + fila propia del Ranking en verde (commit `a090b7e`) (**BUILD/ARTEFACTO PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-8c4be0f0cb`, Android Development, `arm64-v8a`, compilación incremental: **Succeeded en 96 s, 0 errores / 7 advertencias**. Incluye el cambio de la fila propia del Ranking, que quedó en el commit `a090b7e` justo sobre `91dfa7c` (la APK se armó antes de commitear). APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-91dfa7c-ranking-20261216.apk`, **174066385 bytes** (mayor que la anterior por relleno del empaquetado incremental; el contenido pesa lo mismo), SHA-256 `acacfb0e2dbdca1018fddabbda913aa8b99c76493e4cc42c96ff860cca72a027`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma, `zipalign`, `RankingScreenStatesCapture` (capturas en Unity) y EditMode `StreetLevelRankingTests` + `StreetLeagueTests` 46/46. No es una release de Play Store. **NOT_RUN:** instalación y prueba en el celular (no estaba conectado).

# Android — 2026-12-16: APK Development de `ba861b8` (ajustes de Tower Defense, barrio, insignia y voz de inicio) (**BUILD/ARTEFACTO PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-132e1cf190`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 762 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-ba861b8-ajustes-20261216.apk`, **153883043 bytes**, SHA-256 `ea3753027d6336e05a75ccde9ea77a851f989e5367131fad85523904f8136124`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Suma: hincha enojado al irse sin comer, globo de pedido que entra con el hincha, botellas de Fernet en Los Redondos, sin tope de Parrilleros Premium en Boca, voz de inicio nueva, puntos del perfil en amarillo claro y festejo de insignia acomodado con el título en café. No es una release de Play Store. **Instalación y arranque PASS (a pedido):** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`) sin borrar datos (`firstInstallTime` 2026-10-03 sin cambios; `lastUpdateTime=2026-12-16 22:30:38`); la app abrió, siguió viva y mostró el barrio con los puntos en amarillo claro; en `logcat`, solo el aviso habitual de `AssetPackManager`. **NOT_RUN:** recorrer a mano los cambios en el celular; batería EditMode completa (no arrancó: Unity ocupado por la simulación de otra sesión; antes pasaron las suites de cada cambio) y PlayMode completa.

# Android — 2026-12-15: APK Development de `329ef1b` (festejo de insignia nueva al cobrar y Perfil/Ranking «Chapa de madera») (**BUILD/ARTEFACTO/INSTALACIÓN PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-ddf2b9a071`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 785 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-329ef1b-chapa-20261215.apk`, **153117013 bytes**, SHA-256 `57e5ccd4e5d5f5bbafc4302f07b943ae7ba2282645dfcd84307237b73a241720`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Suma el festejo «¡CHORIS DE PLATA!» sobre la persiana de COBRAR, Perfil y Ranking con la chapa de las mejoras y los cambios ya subidos de `4a895d8` (Cocacolero y Fernetero gritan). No es una release de Play Store. **Instalación PASS (a pedido):** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`), sin borrar datos; `versionName=0.2.83`, `versionCode=85`, `lastUpdateTime=2026-12-15 16:22:52`. **Arranque PASS:** el proceso abrió y siguió vivo a los 10 s; en `logcat`, solo el aviso habitual de Unity por `AssetPackManager` (APK suelta). **NOT_RUN:** recorrer a mano el festejo de insignia, Perfil (EDITAR) y Ranking con datos reales en el celular.

# Android — 2026-12-15: APK Development de `dc2df48` (sprites de la cocina modular reescalados: mesas, barriles y hielo visibles) (**BUILD/ARTEFACTO/INSTALACIÓN PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-39a858e7bc`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 549 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-dc2df48-cocina-20261215.apk`, **153103891 bytes**, SHA-256 `7e2a9b12cafdf07d97af74056b2d73a4d1d5565cce78ccad82167aeda19619b7`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. Corrige la APK `f5a7b4b`, donde mesas, barriles e hielo se veían cortados porque el recorte de los sprites no seguía el tope de 1024 px de las texturas. No es una release de Play Store. Instalada el 2026-12-15 en el Motorola Edge 60 Fusion con `adb install -r` sobre la anterior (**Success**; `firstInstallTime` 2026-10-03 sin cambios, progreso conservado). Arranque: la app abre y muestra la pantalla de carga. Partida en un Tower Defense: NOT_RUN.

# Android — 2026-12-15: APK Development de `f5a7b4b` (premio con tiempo, tarjeta de velocidad, despedida de TD y APK más liviana) (**BUILD/ARTEFACTO/INSTALACIÓN PASS**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-77746d0551`, Android Development, `arm64-v8a`, **compilación limpia** (`clean_build`): **Succeeded en 698 s, 0 errores / 11 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-premio-20261215.apk`, **153111131 bytes** (antes 300880079), SHA-256 `01f2c26b52063fd6c76b01622efea566dd93f1b723364037c109e6c0dc8bb72f`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`), firma Android Debug y `zipalign`. No es una release de Play Store.

La compilación incremental deja huecos dentro del archivo: la primera APK de este mismo commit pesó 300879224 bytes con 153 MB de contenido. Para medir o entregar el peso real hay que compilar limpio.

**Instalación:** `adb install -r` en el Motorola Edge 60 Fusion, **Success**, con los datos conservados. No se abrió ni se probó en el teléfono.

**Pruebas:** EditMode completa 1708: 1679 aprobadas, 24 salteadas y 5 fallas (cuatro previas: tres medidas de mural a 610×1356 y la prueba de reglas de la Liga; y una nueva por el premio: `FreshLevelOneVictoryMustFundLevelTwoMinimumRestock`, donde la primera victoria deja $1454 y armar Nueva Chicago pide $1500; queda a decisión). PlayMode de Ayuda, campaña y colocación en Tower Defense, 140: 88 aprobadas, 51 salteadas y 1 falla previa en una captura (`LosRedondosCocacoleroCrouchFrames`).

# Android — 2026-12-15: APK Development de `494c4db` (velocidad +10 %/+6 %, hinchas de Chicago, caminata en diagonal) (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-35c264f757`, Android Development, `arm64-v8a`: **Succeeded en 398 s, 0 errores / 11 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-hinchas-20261215.apk`, **300880079 bytes**, SHA-256 `b4d9f08e6b649618b5434ff577512bb7e527f00b72cc8c217d4a5c845db2a8d5`. **PASS:** `aapt` (`com.haychoriypaty.game`, `0.2.83`/code `85`, min API 26, target API 36), firma Android Debug y `zipalign`. No es una release de Play Store.

**Pruebas:** EditMode completa 1706: 1678 aprobadas, 24 salteadas y 4 fallas previas (tres medidas de mural a 610×1356 y la prueba de reglas de la Liga). PlayMode de La Renga, proyección de trabajadores, Ayuda y colocación en Tower Defense, 164: 116 aprobadas, 44 salteadas y 4 fallas en capturas o trazas marcadas como explícitas, fuera de la suite normal y sin investigar. No se instaló ni se probó en un teléfono.

# Android — 2026-12-14: APK Development de `2432ae0` (Ayuda agrupada, Barrio sin engranaje, metas nuevas de Ferro) (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-ac875368c3`, Android Development, `arm64-v8a`: **Succeeded en 466 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-barrio-20261214.apk`, **300885727 bytes**, SHA-256 `5eb32f4f417ae8bc9af047a220639ae7bc6acd5986e6c321f1bbe311fbac9340`. `com.haychoriypaty.game` 0.2.83 / código 85, API 26–36, firma **Android Debug**: solo para pruebas, no distribuir. Compilada con los ajustes locales sin commit de `ProjectSettings` y `PC_RPAsset`. No instalada ni probada en un celular.

Pruebas previas: EditMode completo 1704 casos, 1674 PASS, 24 omitidos, 6 FAIL; uno era una prueba que todavía pedía el ícono del engranaje (corregida y repetida: 5/5 PASS) y los otros cinco ya fallaban antes (tres medidas de mural, una auditoría de Racing y la prueba de reglas de ranking).

# Android — 2026-12-14: APK Development de `e890002` (Ayuda del Barrio, mesas llenas, despedida en Tower Defense, permisos juntos) (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-7667c5e556`, Android Development, `arm64-v8a`: **Succeeded en 487 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-ayuda-20261214.apk`, **300879514 bytes**, SHA-256 `83d628fee57ce8f72bc23c3249a88be3a3fbb00aeea13988b4de3c02d77bec05`. `com.haychoriypaty.game` 0.2.83 / código 85, target API 36, firma **Android Debug**: solo para pruebas, no distribuir. Compilada con los ajustes locales sin commit de `ProjectSettings` y `PC_RPAsset`. No instalada ni probada en un celular.

# Android — 2026-12-14: APK Development de `979c4e5` (CGT 240 hinchas, liga por estrellas, caminata y ropa de los bebidas) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; ARRANQUE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-f7a079bdb1`, Android Development, `arm64-v8a`: **Succeeded en 573 s, 0 errores / 7 advertencias**. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-cgt240-20261214.apk`, **300858042 bytes**, SHA-256 `efdf97c70017dc5718b8684cb9368dca25954a6c0a8964d70c26931111716fdc`. `com.haychoriypaty.game` 0.2.83 / código 85, API 26–36, firma **Android Debug**: solo para pruebas, no distribuir. Compilada con los ajustes locales sin commit de `ProjectSettings` y `PC_RPAsset`. Instalada el 2026-12-14 en el Motorola Edge 60 Fusion con `adb install -r` sobre la anterior (**Success**; `firstInstallTime` 2026-10-03 sin cambios, progreso conservado). Arranque y partida: NOT_RUN.

# Android — 2026-12-12: preflight de beta cerrada (sin build)

El Motorola queda para después, a pedido. El objetivo de esta etapa es preparar un **AAB sin anuncios ni rankings activos**, no publicarlo ni probar con el progreso de un jugador.

| Control | Estado y evidencia |
|---|---|
| Destino | **PASS local:** `com.haychoriypaty.game` corresponde al proyecto Firebase `haychoriypaty`; reglas activas respaldadas en Git por `81f3128`. Target API 36 en el proyecto. |
| Unity | **PASS en copia aislada:** Unity Hub instaló `6000.6.8f1` (parche de 6.6) en paralelo, con Android Build Support, API 36, NDK r27c y OpenJDK. La importación y EditMode pasaron en la copia con Android activo. El checkout principal y su Editor `6000.6.3f1` quedaron intactos. [Versión parcheada](https://unity.com/releases/editor/whats-new/6000.6.8f1). |
| Fuente del candidato | **PASS en Git:** `66663ff` incluye el cliente con ranking pausado, anuncios apagados en Player y guard Android. Para el futuro empaquetado crear una copia limpia desde fuente aprobada; no reutilizar la copia instrumentada de QA ni basarse solo en `81f3128` (reglas Firestore). |
| Firma y código | **BLOCKED:** código local 85 y firma personalizada no configurada. No reservar un código definitivo hasta contrastar el mayor de todos los canales en Play Console. Verificar si ya existe clave de carga, sin pedir contraseñas por chat ni rotar claves. La firma de la app distribuida por Play es distinta de la de carga si se usan claves separadas; registrar la huella correcta para Google Sign-In solo con autorización. [Play App Signing](https://developer.android.com/studio/publish/app-signing). |
| Compatibilidad nativa | **PASS en APK histórico** `HayChoriYPaty-9e10537-20261211.apk`: ZIP alineado a 16 KB y 11/11 bibliotecas ELF arm64 con segmentos de carga compatibles. **NOT_RUN** para el AAB candidato y APK generado por Play; repetir ambas comprobaciones. [Android: páginas de 16 KB](https://developer.android.com/guide/practices/page-sizes). |
| Artefacto y Play | **NOT_RUN:** generar y validar AAB tras autorización y firma; verificar paquete, versión y manifiesto, y reclutar solo personas de prueba para el canal cerrado. Confirmar inicio de sesión y guardado en una instalación de Play cuando se retome la prueba de campo. No publicar a producción ni tocar Firebase en esta fase por defecto. |

**Validación focal del parche (2026-12-12):** copia temporal de `81f3128` más 19 cambios locales de seguridad y tests, sin ajustes ajenos. Unity `6000.6.8f1`, Android activo, importación/compilación **PASS** y **84/84 EditMode**: guard de escena (3), anuncios (12), ranking (20), diagnósticos Firebase (7) y tickets (42). El XML y log de esta corrida están en `/private/tmp/hcyp-unity-668-validation.f7mK72/`. PlayMode no se ejecutó en esa corrida (ver seguimiento abajo). **NOT_RUN:** AAB firmado, Play Console y Motorola. No se cambió el `ProjectVersion.txt` del checkout principal.

**Seguimiento PlayMode (Editor): 3/3 PASS**, con seis capturas PNG reales de Game View a 540 × 960 en `/private/tmp/hcyp-security-playmode.ouNLko/images/` y resultado en `playmode.xml` dentro del mismo directorio de evidencia. Unity `6000.6.8f1` en una copia temporal instrumentada: los recorridos de seguridad coinciden con la fuente de `66663ff`, con progreso ficticio, inicialización Firebase suprimida y política de anuncios del Player aplicada en Editor. Se comprobó ranking pausado con progreso local y retorno al Barrio, cobro base de Chulengo y vuelta al selector, y cierre de Tower Defense con dos tickets acreditados una vez y regreso a niveles. No aparece **MULTIPLICAR** en los cobros. **NOT_RUN:** ejecución nativa en Android, AAB, firma, Play Console y Motorola.

# Android — 2026-12-11: controles previos a publicar (local, sin APK nueva)

- Las APK de prueba del 11-dic con certificado **Android Debug** no son artefactos de distribución. El nuevo guard de Android no-Development exige Editor en una línea con los parches de eMudhra/Brotli reconocidos por el proyecto, AAB y almacén de firma personalizado explícito. No sustituye la comprobación del certificado que usa Play para el APK final. Development solo para QA autorizado, nunca distribuirlo como release.
- La configuración generada deshabilita el backup del sistema y declara exclusiones de backup/transferencia para la app. Se conserva la recuperación por Firebase; el progreso pendiente que nunca se sincronizó no se promete al reinstalar. No se migran ni borran archivos existentes. La configuración desactiva tráfico claro y elimina permisos publicitarios propios del modo sin anuncios; confirmar el manifiesto **final** porque el artefacto combina manifiestos de terceros.
- Validar el APK distribuido por el canal de Play con `python3 tools/security/check-android-release.py APK --play-cert-sha256 HUELLA --previous-version-code CODIGO`. Usar la huella de **firma de aplicación** de Play, no la de carga, e incrementar `versionCode`. Adjuntar commit, hash, manifiesto, canal y versión. Confirmar además Google Sign-In, restauración segura y que no haya SDK publicitario activo ni menús QA en el artefacto/celular. El verificador estático no garantiza lo anterior.
- Paquete del SDK publicitario retenido; el juego no inicializa su proveedor fuera del Editor. Pendientes autorización para usar un Unity parcheado y configurar Play/Firebase, revisión de artefacto nuevo e instalación autorizada. **APK/AAB nuevos y pruebas de dispositivo: NOT_RUN.**

# Android — 2026-12-11: APK de `66a91ce` (Argentinos $50/$50, Boletería y tutoriales de prueba)

- **Build PASS:** copia aislada, Unity 6000.6.3f1, escena Main, Android no Development, IL2CPP ARM64, `com.haychoriypaty.game`, 0.2.83/código 85. Incluye los cambios de producto publicados: Boletería, cancelación Google, texto del tutorial y repetición temporal de guías, además de la normalización de precios de ID12. No empaqueta configuraciones locales ni artefactos de auditoría.
- **APK verificada:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-66a91ce-argentinos50-verificada-20261211.apk`, 219.506.984 bytes, SHA-256 `7ff4566767c7c3bb529193a2b53ae942712dca3d8e35eb46005bd3b4f8911893`. `zipalign -c -P 16 4` y firma **PASS**; mismo certificado que la APK anterior.
- **Balance empaquetado PASS:** Unity validó ambas rutas de serialización y el arranque de Main. La escena `assets/bin/Data/level0` dentro de la APK firmada tiene $50/$50 en ID12. Ningún otro campo de la fila ni las otras 14 filas difieren de la APK anterior. Se confirmó por metadata la presencia de Boletería, el interruptor de tutoriales y el texto nuevo. Otra APK de nombre similar (`66a91ce-cuenta-precios-argentinos`) todavía empaqueta $70/$70 y no es este artefacto.
- **Instalación BLOCKED:** se perdió la conexión USB del Motorola antes de actualizar. No se ejecutó instalación ni se tocaron datos. **NOT_RUN** arranque y partida en el teléfono.

# Android — 2026-12-05: APK de `b337ba0` (economía Plan C, partido trabado, parrilleros en espera, All Boys con una vereda y relojito de cocción en Los Redondos y Luján) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; ARRANQUE PASS; PARTIDA EN DISPOSITIVO NOT_RUN**)

**Build:** a pedido del usuario. Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`, mediante `BuildAndroid.Build` en batch sobre una copia limpia de `b337ba0` (`Assets`, `Packages`, `ProjectSettings`; solo se cambió la ruta de salida). `Library` clonada de la build anterior sin `Library/Bee/Android/Prj`. No incluye los cambios locales de `ProjectSettings.asset` ni `PC_RPAsset.asset`. **Build Finished, Result: Success.**

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-b337ba0-relojtd-planc-20261205.apk`, **216.840.938 bytes**, SHA-256 `863d1b667648a3c069553e66c6ac6611570c720fcd85609db70aede003c321e3`. `zipalign -c -p 4` OK; firma v2 con el certificado SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`; `com.haychoriypaty.game` 0.2.83/código 85, target API 36, `arm64-v8a`, sin `debuggable`.

**Pruebas previas:** EditMode completo en batch sobre la copia: 1585 casos, 1557 PASS, 4 FAIL, 24 omitidas. Tres fallas son preexistentes (`LujanStartsWithAllSevenStations…`, `RacingCapacitySeed501…`, `BothDefenseConfigsShareGameplay…`); `HudQuotaCountersShareOneFitFontSize…` lanza `NullReferenceException` solo sin ventana del Editor (ni la prueba ni su código cambiaron) y no se pudo repetir en el Editor abierto. PlayMode focalizado del reloj 5/5 PASS; PlayMode completo NOT_RUN.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`); `lastUpdateTime=2026-12-05 22:26:47`, conserva `firstInstallTime=2026-10-03 18:49:24` (sin borrar datos) y el SHA-256 del `base.apk` instalado coincide con el archivo local. **Arranque PASS:** abrió y llegó al hub con el progreso intacto (1.905 puntos, 14/14 canchas); sin excepciones de Unity ni caídas en `logcat`. **NOT_RUN:** jugar una ronda en el teléfono. ⚠️ Sigue incluyendo el atajo temporal de Los Redondos que muestra la cinemática final.

# Android — 2026-12-05: APK de `d392ea4` + cambios locales sin commitear (economía Plan C; clientes sin especialista y partido trabado) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; ARRANQUE PASS; PARTIDA EN DISPOSITIVO NOT_RUN**)

**Build:** a pedido del usuario. Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`, mediante `BuildAndroid.Build` en batch sobre una copia limpia: `git archive` de `d392ea4` (`Assets`, `Packages`, `ProjectSettings`) más los 22 archivos de `Assets/Scripts` y `Assets/Tests` modificados por el Plan C y la regla de partido trabado (sin commitear). Quedan afuera los cambios locales de `ProjectSettings.asset`, `PC_RPAsset.asset` y `Build Profiles.meta`. `Library` clonada de la copia de `1636026` con `Library/Bee/Android/Prj` borrada; solo se cambió la ruta de salida. **Build Finished, Result: Success.**

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-d392ea4-planc-trabado-20261205.apk`, **216.841.154 bytes**, SHA-256 `e04cfcbe24dfc160fefce52e6aab7ab7ebdbf6ac2180ed0d50a21477b6a02384`. `zipalign -c -p 4` OK; firma v2 con el certificado SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`; `com.haychoriypaty.game` 0.2.83/código 85, target API 36, `arm64-v8a`.

**Pruebas previas:** EditMode completo en el editor del checkout: 1553 PASS, 3 FAIL, 24 omitidas. Las 3 fallas (`LujanStartsWithAllSevenStations…`, `RacingCapacitySeed501…`, `BothDefenseConfigsShareGameplay…`) son preexistentes, con los mismos valores. Incluye los 16 casos nuevos de `StreetUnstaffedOrderTests`. PlayMode NOT_RUN.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`); `lastUpdateTime=2026-12-05 17:21:17`, conserva `firstInstallTime=2026-10-03 18:49:24` (sin borrar datos) y el SHA-256 del `base.apk` instalado coincide con el archivo local. **Arranque PASS:** abrió y llegó al hub con el progreso intacto (1.905 puntos, 14/14 canchas); en `logcat` solo aparece el aviso habitual por `AssetPackManager` ausente. **NOT_RUN:** jugar una ronda en el teléfono para ver el cliente que se va, el parpadeo del globo, la derrota por partido trabado y la economía Plan C. Sigue incluyendo el atajo temporal de Los Redondos para ver la cinemática.

# Android — 2026-12-04: APK de `1636026` (música del barrio «Dale dale San Lorenzo», bandoneón y cuaderno de la cinemática, `Resources` sin archivos sin uso) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`, mediante `BuildAndroid.Build` en batch sobre una exportación limpia de `1636026` (`git archive` de `Assets`, `Packages` y `ProjectSettings`; solo se cambió la ruta de salida). **Build Finished, Result: Success.** No incluye los cambios locales sin commitear (`ProjectSettings.asset`, `PC_RPAsset.asset`).

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-1636026-dale-dale-20261204.apk`, **216.837.302 bytes** (la de `f73b80f` pesaba 227.284.768), SHA-256 `3f515c05cc58d7d41b299a98d04361537b0af7273b3bde8638418a4b734c18c4`. `zipalign -c -p 4` OK; firma v2 con el certificado SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`; `com.haychoriypaty.game` 0.2.83/código 85, target API 36, `arm64-v8a`.

**Contenido de la APK (pedido del usuario: que no entre ningún archivo sin uso):** todo lo que está en una carpeta `Resources` entra a la APK aunque no se cargue. Se cruzaron los 274 archivos de `Resources` con el código de juego (nombres literales y nombres armados, como los estados de la carne) y con las referencias por GUID: 16 no se usaban y se movieron con su `.meta` (mismos GUID) a `Assets/Archive/` y `Assets/Art/Notices/` (commit `1636026`). Queda a propósito `LICENSE-LuckiestGuy.txt` junto a la fuente (Apache 2.0). `StreamingAssets/google-services-desktop.json` (1,3 KB) lo regenera el SDK de Firebase. `SampleScene.unity` figura en la lista de escenas del editor, pero el build solo empaqueta `Main.unity`.

**Restos de builds anteriores:** el build con la `Library` clonada de otra exportación mantenía en `Library/Bee/Android/Prj` los datos viejos, que se empaquetaban aunque el asset ya no existiera: la APK de `f73b80f` traía 16 archivos de assets borrados (por ejemplo, las imágenes de la fiesta) y el primer intento de esta APK, los 16 movidos. Se borró esa carpeta en la copia temporal de build y se recompiló. Verificación por GUID de los 262 archivos de datos de la APK final: ninguno de los movidos ni de los borrados; dos fuera de `Resources` son el shader y el material de sprites de URP, y otros dos (3,6 KB) los genera en cada build `com.unity.test-framework.performance`, que llega como dependencia transitiva y no lo usa ninguna prueba (sacarlo implica cambiar dependencias: NOT_RUN, sin autorización). **Para próximos builds con `Library` clonada: borrar antes `Library/Bee/Android/Prj` de la copia.**

**Pruebas:** EditMode completo en copia aislada: 1516 PASS, 8 FAIL, 24 omitidas. Dos fallas eran de la copia (le faltaban `firebase/` y `ConceptArt/`; con esas carpetas, PASS). Las otras 6 (`SecurityGuardAtlas…`, `LujanStartsWithAllSevenStations…`, `RacingCapacitySeed501…`, `HudQuotaCountersShareOneFitFontSize…`, `FirstUnlockRestockReward…`, `BothDefenseConfigsShareGameplay…`) fallan igual en `5168b59`, antes de estos cambios: preexistentes, no tocadas.

**Instalación PASS:** a pedido del usuario, `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`); `lastUpdateTime=2026-12-04 20:29:30`, conserva `firstInstallTime=2026-10-03 18:49:24` (sin borrar datos) y el SHA-256 del `base.apk` instalado coincide con el archivo local. **Smoke NOT_RUN:** el teléfono se desconectó de `adb` justo después de instalar, antes de abrir el juego. Sigue incluyendo el atajo temporal de Los Redondos para ver la cinemática.

# Android — 2026-12-04: APK de `f73b80f` («El Último Choripán» con el guion «La última brasa») (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; ARRANQUE PASS; CINEMÁTICA EN DISPOSITIVO NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre una exportación limpia del commit `f73b80f` (`git archive` de `Assets`, `Packages` y `ProjectSettings`, con `Library` clonada de la copia aislada de `8207e7f`; solo se cambió la ruta de salida). No incluye los cambios locales sin commitear (`ProjectSettings.asset`, `PC_RPAsset.asset`).

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-f73b80f-ultima-brasa-20261204.apk`, **227.284.768 bytes**, SHA-256 `19f900c46f45cea9d6651b2fcc415713f448e979b1859ab55c063644f6781851`.
- `zipalign -c -P 16 4` OK; firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), target API 36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene `DrawFinaleCaja`, `DrawFinalePhotos`, `PlayFinaleCue` y `StartUltimoChoripanTestHook`.
- ⚠️ **Build de prueba:** sigue incluyendo el atajo temporal: terminar Los Redondos, ganando o perdiendo, muestra la cinemática final. No debe salir a producción así; ver [ultimo-choripan.md](ultimo-choripan.md).

**Validación previa:** compila sin errores; EditMode `UltimoChoripanTests` 11/11 PASS y PlayMode `UltimoChoripanViewTests` 4/4 PASS (copia del proyecto con editor gráfico); video de 59 s revisado por el usuario.

**Instalación PASS:** a pedido del usuario, `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma 0.2.83/código 85, `lastUpdateTime=2026-12-04 17:20:28` y conserva `firstInstallTime=2026-10-03 18:49:24` (actualización en sitio, sin borrar datos). El SHA-256 del `base.apk` instalado coincide con el archivo local.

**Arranque PASS:** el juego abrió, pasó la carga y llegó al hub con el progreso intacto (1.905 puntos, 14/14 canchas), sin excepciones en `logcat` salvo el aviso habitual de Unity por `AssetPackManager` ausente. **NOT_RUN:** reproducir la cinemática en el teléfono (atajo de Los Redondos o victoria de Boca) y escuchar su audio.

# Android — 2026-12-04: APK de `8207e7f` («El Último Choripán», Boca como último nivel y atajo temporal de Los Redondos) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre una exportación limpia del commit publicado `8207e7f` (`git archive` de `Assets`, `Packages` y `ProjectSettings`, con `Library` clonada de una copia aislada anterior; solo se cambió la ruta de salida). No incluye los cambios locales sin commitear (`ProjectSettings.asset`, `PC_RPAsset.asset`).

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-8207e7f-ultimo-choripan-20261204.apk`, **221.201.451 bytes**, SHA-256 `d2f7b0b48b585865b467a06e8accf10b86dbaa2d8eb8a43d3f26d2ab5027be6a`.
- `zipalign -c -P 16 4` OK; firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), target API 36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene `ShouldPlayUltimoChoripan`, `DrawUltimoChoripan` y `StartUltimoChoripanTestHook`.
- ⚠️ **Build de prueba:** incluye el atajo temporal: terminar Los Redondos, ganando o perdiendo, muestra la cinemática final. No debe salir a producción así; ver [ultimo-choripan.md](ultimo-choripan.md).

**Validación previa en Unity:** EditMode completo con 1544 de 1548 PASS (las 4 fallas no dependen del orden de campaña); EditMode y PlayMode de la cinemática PASS, y video revisado.

**Instalación PASS (a pedido, 2026-12-04):** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`).
- Package Manager: 0.2.83/85, `lastUpdateTime=2026-12-04 08:07:39`.
- `firstInstallTime=2026-10-03 18:49:24` se conserva: datos no borrados.
- El `base.apk` instalado tiene el mismo SHA-256.

**Smoke NOT_RUN:** no se abrió el juego.

# Android — 2026-12-03: APK de `28bb223` (monedas del Chulengo + resultado sin rótulos) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre la exportación limpia del commit `28bb223` (`git archive`; solo se cambió la ruta de salida). El código es el de `43ca6e7`: [monedas al frenar la aguja y resultado sin rótulos](../visual-reference.md). No incluye los cambios locales sin commitear (`ProjectSettings.asset`, `PC_RPAsset.asset`).

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-28bb223-chulengo-monedas-20261203.apk`, **217.016.523 bytes**, SHA-256 `6a5f02d4f99b36b890a6a0053619280a4c712c8c497b08e427218e2f9649c213`.
- `zipalign -c -P 16 4` OK y firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), API 26/36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene `StartChulengoCoinBurst` y `DrawChulengoCoinBurst`.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`).
- Package Manager: 0.2.83/85, `lastUpdateTime=2026-12-03 20:08:54`.
- `firstInstallTime=2026-10-03 18:49:24` se conserva: datos no borrados.
- El `base.apk` instalado tiene el mismo SHA-256.

Validación previa en Unity: EditMode del Chulengo, cobro y victoria 57/57 PASS; capturas PlayMode de la animación y del resultado fijado sin rótulos.

**Smoke NOT_RUN:** no se abrió el juego.

# Android — 2026-12-03: APK de `c7e3e9b` (apoyo del sándwich frente a su producto + vereda de Los Redondos en River) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre la exportación limpia del commit `c7e3e9b` (`git archive`; solo se cambió la ruta de salida). No incluye los cambios locales sin commitear (`ProjectSettings.asset`, `PC_RPAsset.asset`).

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-c7e3e9b-apoyo-producto-vereda-river-20261203.apk`, **217.010.539 bytes**, SHA-256 `763345b0c35e6cf1cb57fcbd515dc2230e0232baff96666418714e426917dcfc`.
- `zipalign -c -P 16 4` OK y firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), API 26/36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene `ProductDepositPosition`, `TryProductHandoffPosition` y `MuralFootSidewalkTexture`.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`).
- Package Manager: 0.2.83/85, `lastUpdateTime=2026-12-03 18:55:32`.
- `firstInstallTime=2026-10-03 18:49:24` se conserva: datos no borrados.
- El `base.apk` instalado tiene el mismo SHA-256.

La APK anterior de este día (`…-618a74e-apoyo-por-producto-…`) nunca se instaló; esta la reemplaza.

**Smoke NOT_RUN:** no se abrió el juego.

# Android — 2026-12-03: APK de `618a74e` + cada sándwich apoyado frente a su producto (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre la misma exportación aislada de `618a74e`. Tiene los archivos de la APK anterior y además `StreetSimulation.cs`, con el [apoyo por producto](worker-animation.md). No se incluyeron los cambios locales de `ProjectSettings.asset` ni de `PC_RPAsset.asset`.

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-618a74e-apoyo-por-producto-20261203.apk`, **217.009.131 bytes**, SHA-256 `2edfbe8a689214013afb13f00a6b7663862862b805c9bc8abbe5eb35f3d3081d`.
- `zipalign -c -P 16 4` OK y firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), API 26/36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene `ProductDepositPosition`, `CookDepositPosition`, `IsCookDepositTaken` y `TryProductHandoffPosition`.

**Instalación NOT_RUN:** al terminar el build, `adb devices` no listaba el Motorola (`ZY22MBNWRB`).

**Smoke NOT_RUN.**

# Android — 2026-12-03: APK de `618a74e` + apoyo del sándwich mirando a la mesa en todos los niveles y entrega en una sola fila (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

**Build:** Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch, sobre la exportación aislada de `618a74e`. A esa exportación se le sumaron los archivos del cambio:
- `StreetWorkerProjection.cs`
- `StreetKitchenLayout.cs`
- `TowerDefenseGameMode.Peregrinacion.cs`
- `TowerDefenseWorldPresentation.cs`
- `TowerDefenseWorldPresentation.CampaignCrew.cs`
- `StreetSimulationTests.cs`

No se incluyeron los cambios locales de `ProjectSettings.asset` ni de `PC_RPAsset.asset`.

**APK local:** `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-618a74e-apoyo-mesa-todos-20261203.apk`, **217.007.091 bytes**, SHA-256 `31de126ef7392a66c7ed2a8f3eb4417af6506cf125a48e03e38587300740a809`.
- `zipalign -c -P 16 4` OK y firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`).
- 0.2.83/código 85 (sin cambio de versión), API 26/36, `arm64-v8a`, sin `debuggable`.
- La metadata IL2CPP contiene los símbolos nuevos.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`), reemplazando la APK del apoyo en Racing.
- Package Manager: 0.2.83/85, `lastUpdateTime=2026-12-03 16:42:02`.
- `firstInstallTime=2026-10-03 18:49:24` se conserva: datos no borrados.
- El `base.apk` instalado tiene el mismo SHA-256.

**Smoke NOT_RUN:** no se abrió el juego.

# Android — 2026-12-03: APK de `618a74e` + apoyo del sándwich mirando a la mesa en Racing (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch sobre la misma exportación aislada de `618a74e`, a la que solo se agregaron los dos archivos sin commitear de la [prueba de Racing](worker-animation.md#apoyo-del-sándwich-mirando-a-la-mesa--racing-prueba--2026-12-03): `Assets/Scripts/UI/StreetWorkerProjection.cs` y su prueba EditMode. No incluye los otros cambios locales del checkout (`ProjectSettings.asset`, que quitaba los íconos de Android, ni `PC_RPAsset.asset`).

APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-618a74e-racing-apoyo-mesa-20261203.apk`, **217.005.471 bytes**, SHA-256 `5a38cefb3d5a65fd7d370b41a2f2d2f7930f349e9375b3881f40b5a889c57032`. ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`), paquete `com.haychoriypaty.game`, versión 0.2.83/código 85 (sin cambio de versión), min API 26/target API 36, `arm64-v8a`, sin `debuggable`. La metadata IL2CPP contiene `IsTableFacingDeposit` y `UsesTableFacingDeposit`.

**Instalación PASS:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`), reemplazando la APK de bloques de pantalla. Package Manager confirma 0.2.83/código 85, `lastUpdateTime=2026-12-03 11:53:31` y conserva `firstInstallTime=2026-10-03 18:49:24` (sin desinstalar ni borrar datos). El SHA-256 del `base.apk` instalado coincide con el archivo local. El juego no se abrió en el teléfono: smoke y revisión visual en el dispositivo **NOT_RUN**.

# Android — 2026-12-03: APK del commit `618a74e` (bloques de pantalla, fase 3) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch sobre una exportación aislada de `618a74e` (`git archive` de `Assets`, `Packages` y `ProjectSettings`); la única adaptación fue la ruta de salida del método del Editor en la copia. No incluye los cambios locales sin commitear del checkout (entre ellos `ProjectSettings.asset`, que quitaba los íconos de Android).

APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-618a74e-bloques-pantalla-20261203.apk`, **217.006.155 bytes**, SHA-256 `72101c5237bf6439e5c86e43b25ad8b115632fa98387a34a8445a8fc7f8223a0`. ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`, el mismo de siempre), paquete `com.haychoriypaty.game`, versión 0.2.83/código 85, min API 26/target API 36, `arm64-v8a`, sin `debuggable`.

**Instalación PASS:** tras reconectar el USB, `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma 0.2.83/código 85, `lastUpdateTime=2026-12-03 08:49:22` y conserva `firstInstallTime=2026-10-03 18:49:24` (actualización en sitio; sin desinstalar ni borrar datos). El SHA-256 del `base.apk` instalado coincide con el archivo local. El juego no se abrió en el teléfono: smoke y pruebas en el dispositivo **NOT_RUN**.

# Android — 2026-12-02: APK del commit `9afd705` (campaña e insignias) (**BUILD/ARTEFACTO/INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`. **Build Finished, Result: Success** mediante `BuildAndroid.Build` en batch sobre una exportación aislada de `9afd705` (el commit posterior de auditoría no cambia los archivos del juego). Se verificaron 968 archivos de `Assets`, `Packages` y `ProjectSettings` tras la build; la única adaptación fue la ruta de salida del método del Editor en la copia. Log local: `Logs/AndroidBuild-9afd705-20261201.log`.

APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-9afd705-campana.apk`, **216.396.133 bytes**, SHA-256 `df582d45bbe3864e03df1aadffb8ff40beaf10c4cc1a12420706c77f3f1a63b0`. ZIP íntegro, alineación de 16 KiB, firma v2 con el certificado Android Debug ya usado, paquete `com.haychoriypaty.game`, versión 0.2.83/código 85, min API 26/target API 36, `arm64-v8a`, sin `debuggable`.

**Instalación:** `adb install -r` devolvió `Success` en el Motorola Edge 60 Fusion el 2026-12-02 a las 00:49. Se conservó `firstInstallTime` y se verificó que el SHA-256 de `base.apk` coincide con el artefacto local. No se desinstaló, no se borraron datos y no se abrió el juego; smoke, Firebase real y pruebas de juego no se ejecutaron en esta entrega.

# Android — 2026-11-30: APK del commit `f38d115` (servicio simultáneo por especialidad en Tower Defense) (**BUILD/ARTEFACTO PASS; DEVICE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `Assets/Scenes/Main.unity`; build por el método existente `BuildAndroid.Build` en Batchmode porque Unity MCP no recuperó sesión tras reiniciar el Editor. **Build Finished, Result: Success, 384,3 s** desde el commit publicado `f38d115`; no hubo cambios rastreados durante la build. El `BuildReport` no imprimió conteos de warnings/errores en esta ruta. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-f38d115-td-specialists-20261130.apk`, **218.836.953 bytes**, SHA-256 `b0b23bca73171b40a3019c47385e4deb2780c010193896c06ed917ef795296ab`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma APK v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`), paquete `com.haychoriypaty.game`, versión `0.2.83`/código `85`, min API 26/target API 36, `arm64-v8a`, sin `debuggable`. No se instaló ni abrió en el dispositivo. Las pruebas registradas en [tower-defense.md](tower-defense.md#atención-simultánea-por-especialidad) son del trabajo previo; no se repitieron esta sesión: EditMode **14/14 PASS**, PlayMode **6 PASS** y dos geometrías históricas ignoradas. Validación del Editor por MCP **BLOCKED** durante esta sesión; smoke físico **NOT_RUN**.

# Android — 2026-11-30: APK del commit `017fcf5` (ranking por cancha y Bonus Track) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

# Android — 2026-11-30: APK del commit `46e0588` (ranking TD por clientes y tiempo) (**BUILD/ARTEFACTO PASS; DEVICE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, escena `Assets/Scenes/Main.unity`, job `build-f50336b2df`: **Build Succeeded en 423,0 s, 0 errores / 7 advertencias** desde el commit publicado `46e0588`. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-46e0588-td-ranking-20261130.apk`, **218.828.977 bytes**, SHA-256 `207fd657ff3433113d20d6791a5161de3eb120be02e2b0f5f3dbd65887f801d0`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`), paquete `com.haychoriypaty.game`, versión `0.2.83`/código `85`, min API 26/target API 36, `arm64-v8a`, sin `debuggable`. El artefacto no se instaló en el teléfono ni se abrió.

**Pruebas focalizadas:** EditMode `StreetLevelRankingTests`, `StreetTicketsTests` y `LosRedondosRightLayoutTests`: **64 PASS / 73 ejecutadas / 9 ignoradas / 0 FAIL**. PlayMode `LosRedondosServingCrewWaitsFacingTheUpperFence`: **1/1 PASS**. La suite PlayMode `StreetMarketViewTests` tuvo **17 PASS / 1 FAIL** en `BuyingAllMissingIngredientsIsOneAtomicSaveAndDoesNotChargeAgain` (esperaba segunda escritura; obtuvo una), ajena a los cambios de texto del mercado de este commit y no corregida aquí. Firebase emulador/operación cliente v2, smoke de dispositivo e instalación: **NOT_RUN**. No se volvió a desplegar Firebase en esta tarea.

# Android — 2026-11-30: APK del commit `017fcf5` (ranking por cancha y Bonus Track) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-670f70af64`: **Build Succeeded en 710,3 s, 0 errores, 7 advertencias** desde `017fcf5`, sin cambios rastreados al terminar. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-017fcf5-ranking-canchas-20261130.apk`, **218.826.205 bytes**, SHA-256 `7742cc1cde258dc05f4ba672c868781d7d0095601ac2964509f8a2aa8b108722`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity y ranking online no repetidos en esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-30 16:53:08`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-30: APK del commit `8d1ee30` (Tower Defense y segundo Fernetero) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-dec201ab75`: **Build Succeeded en 355,5 s, 0 errores, 7 advertencias** desde `8d1ee30`, sin cambios rastreados al terminar. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-8d1ee30-fernet-tower-defense-20261130.apk`, **218.800.445 bytes**, SHA-256 `2902afb66a4f33845516d8e43b6008c7a53699d8487cbbac9c87b3e33d1cf249`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity no repetidas en esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-30 12:29:25`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-30: APK basada en `37643ca` (Tower Defense y contador; árbol cambió durante build) (**BUILD/ARTEFACTO PASS; CONTENIDO EXACTO NO CERTIFICADO; INSTALACIÓN NOT_RUN; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-5f8c487489`: **Build Succeeded en 558,3 s** según `Logs/Editor.log`; MCP se desconectó durante la compilación. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-37643ca-tower-defense-20261130.apk`, **218.802.785 bytes**, SHA-256 `10374eacd03667d18fa5252f0207ff93be8edaee3b3aa757528ba32797d0b158`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. **Contenido exacto no certificado:** `TowerDefenseGameMode.Peregrinacion.cs` y pruebas fueron modificados por otra actividad durante la build; no se puede asegurar si el cambio de código quedó incluido. No instalada ni probada en teléfono.

# Android — 2026-11-30: APK del commit `7b158dd` (permisos y repetición) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, escena única `Assets/Scenes/Main.unity`: **Build Succeeded en 596,1 s, 0 errores, 7 advertencias**. Snapshot del commit publicado `7b158dd`, sin los cambios pendientes del checkout. Se verificaron los hashes de los 962 archivos originales de la exportación después del build.

APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-7b158dd-permisos-repeticion-20261130.apk`, **216.350.949 bytes**, SHA-256 `95163da0c3157c472b27c048f15e29d559f3bb2739e12bd90492ed258ae6394a`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado que `e184429`); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`.

**Instalación PASS:** `adb install -r` devolvió `Success` en Motorola Edge 60 Fusion, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85; `firstInstallTime=2026-10-03 18:49:24` se conservó y `lastUpdateTime=2026-11-30 10:31:49`. El SHA-256 de `base.apk` coincide con el de la APK local. No se abrió el juego.

# Android — 2026-11-29: APK del commit `e184429` (Luján, Huracán y monedas) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-05de2caac1`: **Build Succeeded en 459,6 s, 0 errores, 7 advertencias** desde `e184429`. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-e184429-lujan-huracan-monedas-20261129.apk`, **218.802.349 bytes**, SHA-256 `d89e78674d39cf6139d45c94fd7a0d4f69e4137ff2989a48636082f8e70df85d`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity no repetidas en esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-30 00:10:10`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-29: APK del commit `0f81782` (campaña, pregones y Chulengo) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-7652f847f2`: **Build Succeeded en 406,5 s, 0 errores, 7 advertencias** desde `0f81782`. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-0f81782-campana-chulengo-20261129.apk`, **218.777.041 bytes**, SHA-256 `f8d964a89e79b6cb63f8b5b0b45f6d87ce7b422303c9555c4cd9f50fc7d2efad`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity no repetidas en esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-29 22:47:29`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-29: APK del commit `103fe46` (pizarra, Mercado y Chulengo) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-6e7b47861e`: **Build Succeeded en 287,0 s, 0 errores, 7 advertencias** desde `103fe46`. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-103fe46-mercado-chulengo-20261129.apk`, **218.545.428 bytes**, SHA-256 `c77f67bdc6c265c43dcdbb40608993fd4cce2694c2260f21b1331e853c2aa4a3`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity no repetidas en esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-29 17:18:02`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-29: APK del commit `4907422` (sonido del contador) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, build incremental `build-301ea2c547`: **Build Succeeded en 24,8 s, 0 errores, 1 advertencia** desde `4907422`. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-4907422-contador-sonido-20261129.apk`, **218.536.315 bytes**, SHA-256 `285a450686c88ebfa904535c0c9794aa7682784df904ae909e93f373b599977d` (idéntica a la compilación previa del mismo contenido Unity).

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug; paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-29 15:17:54`. SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-28: APK con sonido del contador (árbol local sobre `6617183`) (**BUILD/ARTEFACTO PASS; INSTALACIÓN NOT_RUN; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-c8479efa65`: **Build Succeeded en 267,2 s, 0 errores, 7 advertencias**, sobre `6617183` más cambios locales sin commit del sonido del contador. APK: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-6617183-contador-sonido-20261128.apk`, **218.536.315 bytes**, SHA-256 `285a450686c88ebfa904535c0c9794aa7682784df904ae909e93f373b599977d`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado que la APK anterior); paquete `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. No instalada ni probada en teléfono; sonido sin escuchar en dispositivo.

# Android — 2026-11-28: APK del commit `6617183` (pizarra de precios) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, Android no-Development, IL2CPP/ARM64, `build-4a9f260511`: **Build Succeeded en 416,8 s** según `Logs/Editor.log`. MCP se desconectó durante la compilación; la finalización se confirmó en el log y el artefacto. APK local: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-6617183-pizarra-precios-20261128.apk`, **218.530.443 bytes**, SHA-256 `446bca108cf7142bea17bdb850d01d04742f0b1bf0eeb25e075df89877995a50`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (mismo certificado que la APK previa), `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`. Pruebas Unity no repetidas durante esta entrega.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-28 17:42:45`. SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió ni probó el juego en el teléfono.

# Android — 2026-11-28: APK del commit `2d63a2d` (ajustes de campaña, objetivos de producto y presentación de trabajadores) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `build-53503812e4`): **Build Succeeded en 443,9 s, 0 errores, 11 advertencias** del commit local `2d63a2d`. APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-2d63a2d-campaign-tuning-20261128.apk`, **217.989.861 bytes**, SHA-256 `a30a9fe6e71edb9418ada200dd8080c27d38a3f61c52a1fb2834827c6e756af7`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 Android Debug (SHA-1 `bf9858166f755aac91a33da7409032b1daf1fc61`), `aapt`: `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, no `debuggable`; contiene `libil2cpp.so`. EditMode/PlayMode no ejecutados en esta tarea.

**Instalación PASS:** `adb install -r` en Motorola Edge 60 Fusion: `Success`, sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-28 15:45:28`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió el juego en el teléfono.

# Android — 2026-11-28: APK del commit `4da798a` (pregones de campaña y regreso a la parrilla de Los Redondos) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, compilación incremental, `build-38b91c7738`): **Build Succeeded en 434,1 s, 0 errores, 7 advertencias**, del commit local `4da798a`, sin cambios rastreados durante la compilación. APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-4da798a-pregones-campana-redondos-20261128.apk`, **218.013.114 bytes**, SHA-256 `ce9c041ece292ecf95aad075ece95d373a48cdd76b874cef7e831c29ca76ac58`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 con el mismo certificado Android Debug que la APK anterior, `aapt`: `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, sin `debuggable`; contiene `libil2cpp.so`. Unity EditMode **20/20** (pregones tradicional y TD) y PlayMode **2/2** (Floresta/Boca y Los Redondos/Luján) con captura Game View de Boca. La prueba PlayMode anterior del retorno de los dos parrilleros es **PASS 1/1**.

**Instalación PASS:** `adb install -r` en el Motorola Edge 60 Fusion: `Success`. Reemplazó `60b8789` sin desinstalar ni borrar datos. Package Manager confirma 0.2.83/código 85, `firstInstallTime=2026-10-03 18:49:24` conservado y `lastUpdateTime=2026-11-28 11:13:15`. El SHA-256 del `base.apk` instalado coincide con la APK local. No se abrió el juego en el teléfono.

# Android — 2026-11-27: APK del commit `60b8789` (audio de entrega compartido, diálogos y miradas de trabajadores TD, señal del Mozo y valla de Los Redondos) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-5d283bd00c`): **Build Succeeded en 804,6 s, 0 errores, 9 advertencias** desde `60b8789` (sin cambios rastreados; publicado en `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-60b8789-audio-mozos-valla-20261127.apk`, **218.010.438 bytes**, SHA-256 `b8dcc225107f6e79486607111b86e1b3edf8fdabf59be8befe7ba556bdb25864`.

**Artefacto PASS:** ZIP íntegro, `zipalign -c -P 16 4`, firma v2 verificada con el mismo certificado Android Debug que la APK anterior, `aapt`: `com.haychoriypaty.game`, 0.2.83/código 85, API 26/36, `arm64-v8a`, sin `debuggable`; contiene `libil2cpp.so`. **Pruebas focalizadas:** EditMode 11/11 (audio, frases y valla), PlayMode 3/3 (diálogos y el Mozo); la prueba independiente de la valla pasó 1/1 en PlayMode y dejó captura real 575×1280. Instalada a pedido con `adb install -r` en el Motorola Edge 60 Fusion: **Success**, 0.2.83/código 85. El SHA-256 del `base.apk` instalado coincide con el archivo local, `firstInstallTime=2026-10-03 18:49:24` se conservó y `lastUpdateTime=2026-11-27 15:36:58`. Reemplaza a `3857bdb`, sin borrar datos ni abrir el juego en el teléfono.

# Android — 2026-11-27: APK del commit `3857bdb` (Huracán nivel normal, limpieza de assets y código sin uso) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-b342f59ba2`): **Build Succeeded en 551,0 s, 0 errores, 12 warnings**, sobre el árbol sin cambios rastreados del commit `3857bdb` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-3857bdb-huracan-normal-cleanup-20261127.apk`, **217.547.004 bytes** (2,5 MB menos que la anterior por la limpieza), SHA-256 `300aeb1e0dc8a005befe6f7875362a0cf61080567df7b766d22c95b8f9358ae4`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-27 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-27 10:20:47 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `a4127c2`. No se abrió el juego en el celu. Sin probar en dispositivo: Huracán como nivel normal.

# Android — 2026-11-27: APK del commit `a4127c2` (rampa de Los Redondos ×1,10 + 0,10 con pedidos de 5 unidades y 4 productos, parrillero trabado y mozos quietos corregidos, cocineros pegados a la parrilla, arreglos de la revisión de resoluciones) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-de9946a17d`): **Build Succeeded en 676,1 s, 0 errores, 5 warnings**, sobre el árbol sin cambios rastreados del commit `a4127c2` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-a4127c2-redondos-ramp-resolutions-20261127.apk`, **220.076.663 bytes**, SHA-256 `33ba33e0f2009ab117c0f53db3e557976bedef7a854cd7070aeb0351ec320be0`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-27 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-27 00:49:50 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `5e3de02`. No se abrió el juego en el celu. Sin probar en dispositivo: la rampa y los pedidos grandes de Los Redondos, los arreglos de cocineros y mozos, y los ajustes visuales.

# Android — 2026-11-26: APK del commit `5e3de02` (tarjeta de perfil en el barrio y ficha con apodo editable, estadísticas, mail y cerrar sesión) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-c6f6280a5a`): **Build Succeeded en 570,3 s, 0 errores, 6 warnings**, sobre el árbol sin cambios rastreados del commit `5e3de02` (sin subir a `origin`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-5e3de02-hub-profile-20261126.apk`, **220.071.327 bytes**, SHA-256 `e87b12c746b5707e1023b848070ef8a5fb53cb801853164710d9d044427e2cb3`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-26 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-26 16:59:19 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `f39b876`. No se abrió el juego en el celu. Sin probar en dispositivo: la tarjeta del barrio, la ficha del perfil, el teclado nativo del apodo, guardar un apodo real y cerrar sesión.

# Android — 2026-11-26: APK del commit `f39b876` (insignias como vitrina de trofeos de bronce, plata y oro) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-245a8bb611`): **Build Succeeded en 616,2 s, 0 errores, 6 warnings**, sobre el árbol sin cambios rastreados del commit `f39b876` (sin subir a `origin`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-f39b876-badges-vitrina-20261126.apk`, **220.031.515 bytes**, SHA-256 `8ff6ea7f1b7c61c7c1f391390d42d6c2e5b2bfa8d96c7621bf5f87374b0dcdf9`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-26 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-26 15:33:22 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `7e3bc2e`. No se abrió el juego en el celu. Sin probar en dispositivo: la vitrina de insignias, su scroll táctil y el arte de los trofeos.

# Android — 2026-11-26: APK del commit `7e3bc2e` (ranking precargado al arrancar, Camioneros con pedidos de 4 y 5 unidades y velocidad ×1,20 + 0,10, Fernetero de Los Redondos a 120 y Premium con su ropa, tiempo en segundo plano recuperado) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-5255dafbf3`): **Build Succeeded en 564,1 s, 0 errores, 5 warnings**, sobre el árbol sin cambios rastreados del commit `7e3bc2e` (sin subir a `origin`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-7e3bc2e-ranking-prefetch-camioneros-background-20261126.apk`, **220.045.411 bytes**, SHA-256 `4a3a2cdc2da1ebf2c3f9aff33c7a6e62042f03471bc8c24c445780d4e5fc54cd`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-26 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-26 14:12:18 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `3b9e5d3`. No se abrió el juego en el celu. Sin probar en dispositivo: precarga del ranking, recuperación del tiempo en segundo plano, pedidos de 4 y 5 unidades, Premium cocinando y precio del Fernetero.

# Android — 2026-11-26: APK del commit `3b9e5d3` (ranking rediseñado con 20 hinchas de relleno en el servidor, hinchas que mueven las piernas en todos los Tower Defense, parrilleros de Los Redondos junto a sus parrillas, Camioneros +25 % de velocidad y MAX al tope de 3 por rol, Boca 315 s, "¡Hay Bondio!" centrado) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-6a7a4a4fac`): **Build Succeeded en 630,3 s, 0 errores, 8 warnings**, sobre el árbol sin cambios rastreados del commit `3b9e5d3` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-3b9e5d3-ranking-td-legs-boca315-20261126.apk`, **220.026.323 bytes**, SHA-256 `69996f40ecb9282841a60b7ff349a1c2f6b9740ff030fb4b424cb6df272ee8fc`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-26 a pedido con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto), `lastUpdateTime` 2026-11-26 09:48:31 y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `03cdd74`. No se abrió el juego en el celu. Sin probar en dispositivo: ranking nuevo contra Firestore real con el relleno, caminata de los hinchas, Camioneros con la velocidad nueva y el MAX; el balance de Boca 315 s y Camioneros +25 % no se midió.

# Android — 2026-11-25: APK del commit `03cdd74` (cocina de Los Redondos contra el margen derecho con los barriles a la izquierda, parrilleros que caminan hasta la mesa, hinchas de Los Redondos +50 %) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-3b64e61cc6`): **Build Succeeded en 608,1 s, 0 errores, 10 warnings**, sobre el árbol sin cambios rastreados del commit `03cdd74` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-03cdd74-redondos-kitchen-fans-20261125.apk`, **219.713.573 bytes**, SHA-256 `98363d9741393c5dbdc3e3a0a6a4efa7aa2c540741e0aa9ec731d24d8eac8421`. Verificado con build-tools 36.0.0 y el JDK de Unity: `unzip -t` sin errores, `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (esquema v2; certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, minSdk 26, targetSdk 36, `arm64-v8a`. Instalada el 2026-11-25 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `c8670c8`. No se abrió el juego en el celu. Sin probar en dispositivo: orden de la cocina de Los Redondos, caminata y pausa de los parrilleros (ciclo 2,65 s), velocidad nueva de los hinchas y el balance de Redondos, que no se midió.

# Android — 2026-11-25: APK del commit `c8670c8` (parrillas llenas y simétricas, cocina de Los Redondos en el orden de La Renga, Cocacolero sin corte en la cintura, ranking) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-446c7de08c`): **Build Succeeded en 538,6 s, 0 errores, 6 warnings**, sobre el árbol sin cambios rastreados del commit `c8670c8` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-c8670c8-grills-ranking-20261125.apk`, **219.687.585 bytes**, SHA-256 `af5b962766779a59f38946ee9890fab55506ea8e1251b5437e26a61304ff3418`. Verificado con build-tools 36.0.0 y el JDK de Unity: `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, `arm64-v8a`. Instalada el 2026-11-25 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local; reemplaza a la de `c476cd1`. No se abrió el juego en el celu. Sin probar en dispositivo: ranking contra Firestore real, teclado del apodo, orden de la cocina de Los Redondos y balance de Redondos con la capacidad de parrilla nueva.

# Android — 2026-11-25: APK del commit `c476cd1` (ranking de la hinchada, Los Redondos con mesas/parrillas/barriles de La Renga, Fernetero arreglado) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-c01fa3e167`): **Build Succeeded en 608,5 s, 0 errores, 6 warnings**, sobre el árbol sin cambios rastreados del commit `c476cd1` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-c476cd1-ranking-redondos-20261125.apk`, **219.686.565 bytes**, SHA-256 `5b3a9bdfc1483a0a3e12b7ab522aed5a5787947ae515e4232db03c49c5e7c665`. Verificado con build-tools 36.0.0: `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (certificado debug, mismo SHA-1 `bf98…1fc61` que las APK anteriores, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, `arm64-v8a`. Instalada el 2026-11-25 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local. No se abrió el juego en el celu. El ranking solo se probó con datos de ejemplo; la primera lectura/escritura real de Firestore y el teclado del apodo siguen sin probar.

# Android — 2026-11-25: APK del commit `f28bec1` (Los Redondos con la cocina activa de Racing, tirón del final del nivel corregido, Camioneros con 20 monedas y velocidad desde ×1,16) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-ffa1004275`): **Build Succeeded en 523 s, 0 errores, 5 warnings**, sobre el árbol limpio del commit `f28bec1` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-f28bec1-redondos-racing-20261125.apk`, **219.677.857 bytes**, SHA-256 `2561e8dbd99036e8e4c5046ca6752f15af389bd37b6e9253fa18b612194dc641`. Verificado con build-tools 36.0.0: `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (certificado debug, mismo SHA-1 `bf98…1fc61`, actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, `arm64-v8a`. Instalada el 2026-11-25 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local. No se abrió el juego en el celu. Aviso: Los Redondos con la cocina de Racing funciona pero **no está equilibrado** (ver tower-defense.md).

# Android — 2026-11-24: APK del commit `cf5ac1f` (Los Redondos en la C invertida, La Renga 240 hinchas, Camioneros con 50 monedas, arreglos de trabajador trabado, sin botón CUENTA ni cartel PEDIDOS) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-e1065ba7af`): **Build Succeeded en 479 s, 0 errores, 5 warnings**, sobre el árbol limpio del commit `cf5ac1f` (subido a `origin/docs/post-cleanup-state`). APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-cf5ac1f-redondos-c-invertida-20261124.apk`, **219.623.189 bytes**, SHA-256 `296922d2364a322fc4f057f35b7ee7ff68362a9e443225fdd15c560556571d17`. Verificado con build-tools 36.0.0: `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (certificado debug, mismo SHA-1 `bf98…1fc61` que la APK instalada, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, `arm64-v8a`. Instalada el 2026-11-24 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local. No se abrió el juego en el celu: la inversión del mundo, los sonidos y el botón CUENTA retirado sin ver en dispositivo.

# Android — 2026-11-24: APK del árbol sin commit sobre `64210ef` (La Renga con 40 monedas y sin Cocacolero, "ba-dum-tss" en San Lorenzo, botón CUENTA retirado) (**BUILD/ARTEFACTO PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline desde el Editor activo (`manage_build`, Android no-Development, IL2CPP/ARM64, `clean_build`, `build-1c1bfd8bfe`): **Build Succeeded en 504 s, 0 errores, 5 warnings**. APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-64210ef-wip-renga40-sin-cuenta-20261124.apk`, **219.627.317 bytes**, SHA-256 `1193f020586fe2e979a7bc01c49f1c8c0bdc0945de6e3d1acf1becc77a810976`. Verificado con build-tools 36.0.0: `zipalign -c -P 16 4` PASS, `apksigner verify` PASS (certificado debug Android, mismo SHA-1 `bf98…1fc61` que la APK anterior, por lo que actualiza encima), `aapt`: `com.haychoriypaty.game`, versionName 0.2.83 / versionCode 85, `arm64-v8a`. Se construyó con cambios locales sin commit (La Renga `startingCoins 40` y `startingWorkersByRole [1,0,0,0,0]`; `order-complete-ba-dum-tss.wav` en San Lorenzo; `FirebasePlayerSession.OnGUI` sin el botón CUENTA), por eso el nombre dice `wip` sobre `64210ef`. Instalada el 2026-11-24 con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`): Success, versionName 0.2.83 / código 85, `firstInstallTime` 2026-10-03 conservado (progreso intacto) y SHA-256 del `base.apk` del dispositivo idéntico al del archivo local. No se abrió el juego: audio y botón sin ver en dispositivo.

# Android — 2026-11-24: APK del commit `64210ef` (Camioneros con rampa de doce tramos, La Renga con economía de Ferro, diálogos del equipo, moneda de San Lorenzo, Boca 310 s) (**BUILD/ARTEFACT PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)
Unity 6000.6.3f1 BuildPipeline por MCP, job `build-ea8cc7d815`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64, escenas `Main` y `SampleScene`: **Succeeded en 639,1 s, 0 errores / 5 advertencias**. Se compiló **después de publicar `64210ef` en `origin/docs/post-cleanup-state`** (`9d34f40..64210ef`), sin cambios locales en `ProjectSettings` (0.2.83 / código 85). Incluye además de lo descrito en la entrada anterior: rampa de Camioneros de doce tramos (×1,00..×1,66), frases «¡Hay Bondio!» y «¡Hay coca y birra!» al acomodarse el equipo, y el intercambio de sonidos de San Lorenzo (pop al entregar, moneda al completar el pedido).
APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-64210ef-camioneros-ramp-20261123.apk`, **219.617.316 bytes**, SHA-256 `217af2c1faafeb27cf56b5d49d4444b2e97fc96097b14f9603140d1f0e920872`. **PASS:** ZIP íntegro, `zipalign -c 4`, `apksigner` (APK Signature Scheme v2) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API 26 / target API 36, ABI `arm64-v8a`, sin `debuggable`. Instalación en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r` a pedido del usuario: **PASS**; `firstInstallTime=2026-10-03 18:49:24` preservado, `lastUpdateTime=2026-11-24 00:35:35` y el SHA-256 del `base.apk` instalado coincide con el archivo local. No se limpiaron datos ni progreso. **NOT_RUN:** apertura/smoke y audio en el dispositivo.

# Android — 2026-11-23 (3): APK con Camioneros en C con rampa y precios de Nueva Chicago, espera y diálogo del equipo, moneda de San Lorenzo y Boca a 310 s (**BUILD/ARTEFACT PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)
Unity 6000.6.3f1 BuildPipeline por MCP, job `build-b5b015b41f`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64, escenas `Main` y `SampleScene`: **Succeeded en 535,1 s, 0 errores / 5 advertencias**. Se compiló sobre `9d34f40` **con cambios locales sin commit**: La Renga con 110 monedas y precios de Ferro (también la mejora de velocidad), Camioneros en C con la rampa de La Renga y precios de Nueva Chicago (20/20, mismo crecimiento), espera del equipo entre la valla y las mesas con globo «¡Hay chori y Paty!», ruido de moneda en San Lorenzo (el pop pasa a completar el pedido) y Boca a 310 s; sin cambios en `ProjectSettings` (0.2.83 / código 85).
APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-9d34f40wip-camioneros-renga-20261123.apk`, **219.644.580 bytes**, SHA-256 `198f5f22b5403ece91deb9fc0990c549d95ef59dfb8aafb2ade61452b5a8dbba`. **PASS:** ZIP íntegro, `zipalign -c 4`, `apksigner` (APK Signature Scheme v2, con el OpenJDK que trae Unity) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API 26 / target API 36, ABI `arm64-v8a`. Instalación en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r` a pedido del usuario: **PASS**; `firstInstallTime=2026-10-03 18:49:24` preservado, `lastUpdateTime=2026-11-23 23:02:46` y el SHA-256 del `base.apk` instalado coincide con el archivo local. No se limpiaron datos ni progreso. **NOT_RUN:** apertura/smoke en el dispositivo, audio de la moneda y partidas de La Renga, Camioneros y San Lorenzo en el teléfono.

# Android — 2026-11-23 (2): APK de La Renga con 200 hinchas, 4 guardias y entrega como en los niveles normales (**BUILD/ARTEFACT PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)
Unity 6000.6.3f1 BuildPipeline por MCP, job `build-ce234136e9`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64: **Succeeded en 482,1 s, 0 errores / 5 advertencias**. Se compiló sobre `9d34f40` **con cambios locales sin commit** (La Renga: 200 hinchas y rampa hasta ×1,72, cuatro guardias en la vereda, sin sprite de entrega volando); sin cambios en `ProjectSettings` (0.2.83 / código 85).
APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-9d34f40wip-200hinchas-guardias-entrega-20261123.apk`, **219.625.963 bytes**, SHA-256 `6a1dca6607eb3f9ba5a49ef7bff3c04bd82de47a8ae2e5b6dc99054a0e1849ac`. **PASS:** ZIP íntegro, `zipalign -c 4`, `apksigner` (APK Signature Scheme v2) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API 26 / target API 36, ABI `arm64-v8a`. Instalación en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r` (el primer intento falló porque `adb` no veía el dispositivo; tras reconectarlo): **PASS**; `firstInstallTime=2026-10-03 18:49:24` preservado, `lastUpdateTime=2026-11-23 17:21:28` y el SHA-256 del `base.apk` instalado coincide con el archivo local. No se limpiaron datos ni progreso. **NOT_RUN:** apertura/humo en el teléfono; balance de La Renga sin certificar con personas.

# Android — 2026-11-23: APK de La Renga con rampa de dificultad, guardia y valla (**BUILD/ARTEFACT PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)
Unity 6000.6.3f1 BuildPipeline por MCP, job `build-47f19ea7af`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64, escenas `Main` y `SampleScene`: **Succeeded en 533,1 s, 0 errores / 6 advertencias**. Se compiló sobre `9d34f40` **con cambios locales sin commit** (rampa de dificultad y sin tope de trabajadores en La Renga, separación de entrada 70 px, valla derecha invertida, guardia de seguridad, globos de entrada y sin cartel de pedidos); sin cambios en `ProjectSettings` (0.2.83 / código 85).
APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-9d34f40wip-guardia-ramp-20261123.apk`, **219.610.335 bytes**, SHA-256 `cf0a5842605b43876d6fb4f9546f5ad8931d55b33a1eddcc69070770dfda72c1`. **PASS:** ZIP íntegro, `zipalign -c 4`, `apksigner` (APK Signature Scheme v2) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API 26 / target API 36, ABI `arm64-v8a`. Instalación en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r`: **PASS**; `firstInstallTime=2026-10-03 18:49:24` preservado, `lastUpdateTime=2026-11-23 14:25:44` y el SHA-256 del `base.apk` instalado coincide con el archivo local. No se limpiaron datos ni progreso. **NOT_RUN:** apertura/humo en el teléfono y partidas de La Renga con la rampa; balance sin barrer.

# Android — 2026-11-23: cuadrilla de campaña en Defense, APK del commit `7c30b2a` (**BUILD/ARTEFACT PASS; INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline por MCP, job `build-6f88b2c58f`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`: **Succeeded en 464,7 s, 0 errores / 5 advertencias**. Se compiló después de publicar `7c30b2a` en `origin/docs/post-cleanup-state`, sin cambios locales en `ProjectSettings`; el log no contiene `uncompiled code changes`. Console sin errores.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-7c30b2a-campaign-crew-20261123.apk`, **219.548.353 bytes**, SHA-256 `d675f650a6a58e4328e35ec81909219473432aa18254faec9e2e99a0205029f2`. **PASS:** ZIP íntegro, `zipalign -c 4`, `apksigner` (APK Signature Scheme v2) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`, sin `debuggable`. Firma Android Debug; no es firma Play Store.

Instalación en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r`: **PASS**; `firstInstallTime=2026-10-03 18:49:24` preservado, `lastUpdateTime=2026-11-23 12:36:10`, y el SHA-256 del `base.apk` instalado coincide con el archivo local. No se limpiaron datos ni progreso. **NOT_RUN:** apertura/smoke en el dispositivo y partidas de La Renga, Camioneros y Los Redondos en el teléfono.

## Android — 2026-11-13: humo Chulengo, APK del commit `dab10dd` (**BUILD/ARTEFACT PASS; DEVICE NOT_RUN**)

Unity 6000.6.3f1, Build Profiles → Android; `Development Build` desactivado, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`. El Editor reportó **Succeeded en 509 s**; Console al terminar: **0 errores / 5 warnings** (diagnóstico que recomienda símbolos y cuatro advertencias existentes `UAC0009` por `DEVELOPMENT_BUILD`). No apareció la advertencia `uncompiled code changes`. Se creó un perfil Android temporal para usar Build Profiles; se eliminó al acabar. `ProjectSettings.asset`, `GvhProjectSettings.xml` y `EditorBuildSettings.asset` conservaron sus hashes del inicio de la compilación.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-dab10dd-chulengo-smoke-20261113.apk`, **509.979.897 bytes**, SHA-256 `ac9c19ca821a33c5e95a9110b97f465bed75c5e270e1e7f5f671fffc62bf6ce3`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK Scheme v2 y `aapt` metadata (`com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`). No contiene `android:debuggable`; los metadatos Android desactivan la colección Firebase Analytics y Google Analytics Ad-ID. Firma Android Debug; no es una firma Play Store. **NOT_RUN:** instalación, smoke en dispositivo y aceptación integral.

# Android — 2026-11-13: Chulengo reward actions, APK del commit `893ca9c` (**BUILD/ARTEFACT PASS; DEVICE NOT_RUN**)

Unity 6000.6.3f1 BuildPipeline job `build-8e0f4a7522`, `clean_build` + `detailed_report`; Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`. `Logs/Editor.log` registra el cierre `Build succeeded` y `PlayerBuildInfo` finalizado en 720,0 s (MCP reportó 723,5 s). El sondeo MCP del estado final agotó tiempo de espera al cerrar la fase nativa, así que no se recuperó el recuento estructurado de errores/advertencias; el log del Editor confirma el éxito. Unity quedó en `Main`, sin popup. Para este build, las preferencias locales de `ProjectSettings/GvhProjectSettings.xml` y `ProjectSettings/ProjectSettings.asset` se respaldaron y restauraron byte por byte.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-893ca9c-chulengo-20261113.apk`, **389.201.456 bytes**, SHA-256 `4e53e7866f8095da7fa11fcfbcec2fdd6968318d2133033a51eade5a02a95230`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 verificada con `apksigner` y metadata por `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`. El manifiesto desactiva Firebase Analytics y Ad-ID; no contiene `android:debuggable`. Certificado Android Debug; no es una firma de distribución/Play Store.

**Regresiones focalizadas:** EditMode `ChulengoPendingButtonsSharePopupWidthOnOneRow25PixelsBelowIt` + `ChulengoVictoryReferenceHeadlineAndTicketFitThePopup`: **PASS 6/6** entre 700/960/1200 de alto (job `faa730a3ae2c444bb19d92843e377dc8`). PlayMode `VictoryPopupTouchBoundsReturnToSelectorAndBlockBackgroundUpgrades`: **PASS 1/1** en el `TestResults.xml` final; la captura de Game View 320×568 verifica el botón COBRAR lima y MULTIPLICAR amarillo en una fila (`/var/folders/bf/q6_2cmvn6ls9pc5h5g7thj8r0000gn/T/hay-chori-chulengo-pending-320x568.png`). Hubo una primera ejecución fallida de esa regresión y un job de prueba obsoleto; tras refrescar/reiniciar Unity, la ejecución final aprobó. La escena de PlayMode aislada reporta el warning esperado de AudioListener ausente. Sin instalación en dispositivo, smoke Android ni validación integral.

# Android — 2026-11-12: APK limpia del commit 15b3fc7 (**BUILD E INSTALACIÓN PASS; SMOKE NOT_RUN**)

Unity 6000.6.3f1, BuildPipeline job `build-075c08b5ee`, `clean_build` + informe detallado; Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`: **Succeeded**, 600,59 s, **0 errores / 7 advertencias**. El build se pidió luego de publicar el commit `15b3fc7`; el log no reporta `uncompiled code changes`. Las advertencias no bloquearon la compilación; incluyen cuatro usos existentes/deprecados de `DEVELOPMENT_BUILD`, el aviso opcional sobre Debug Symbols y avisos de clang. Unity no mostró popup al final. El canal MCP se desconectó durante la fase nativa larga, pero `Logs/Editor.log` registró el éxito y el estado del job volvió a `succeeded`.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-15b3fc7-clean-validated-20261112.apk`, **389.199.428 bytes**, SHA-256 `52280a922df66872642c2a211987193279c742ab629c24d57d2dc1b5c04e9ef5`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, `apksigner verify` (APK Signature Scheme v2), `aapt` package/version/min API/target API/ABI; `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`. Manifiesto: Firebase Analytics explícitamente desactivado y Ad-ID desactivado; no incluye flag `debuggable` (no-Development). Firma Android Debug, no es firma de distribución/Play Store. Para compilar con la configuración versionada del commit, `ProjectSettings/GvhProjectSettings.xml` y `ProjectSettings/ProjectSettings.asset` locales se sustituyeron temporalmente por sus versiones committed y luego se restauraron byte por byte.

**Instalación física (2026-11-12): `PASS`** — ADB detectó el Motorola Edge 60 Fusion (`ZY22MBNWRB`); `adb install -r` terminó `Success`. Package Manager confirma `0.2.83/code85`, `lastUpdateTime=2026-11-12 20:25:55` y conserva `firstInstallTime=2026-10-03 18:49:24`; actualización in-place, sin desinstalar ni borrar datos. SHA-256 del `base.apk` instalado coincide exactamente con el artefacto local (`52280a922df66872642c2a211987193279c742ab629c24d57d2dc1b5c04e9ef5`). La app no se abrió; smoke de arranque, gameplay y Firebase **NOT_RUN**.

# Android — 2026-11-12: build limpio del commit 1137205 (**BUILD E INSTALACIÓN PASS; SMOKE LIMITADO; HISTÓRICO**)

Unity 6000.6.3f1, BuildPipeline `build-3f21874818`, opción `clean_build`; Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`: **Succeeded**, 568,34 s, **0 errores / 7 advertencias**. El log de esta build no contiene `You are building a player, but you have uncompiled code changes`; el BuildPipeline recompiló los objetos nativos Android desde cero. Entre las advertencias están cuatro usos existentes/deprecados de `DEVELOPMENT_BUILD` en `Assets/Scripts/UI/StreetView.cs`, advertencias de clang y el diagnóstico opcional que requiere Debug Symbols para simbolizar crash reports. No bloquearon el build.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-1137205-clean-validated-20261112.apk`, **389.191.968 bytes**, SHA-256 `c6e5a27f0a4d24dff22850628764779cd8ba9cff0f6385ac9c1b685b2f3f443e`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma Android Debug verificada por `apksigner` (v2), metadata `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`. No es firma de distribución.

**Instalación física: `PASS`** — tras la reconexión confirmada por el usuario, `adb install -r` terminó `Success` en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager informa `0.2.83`/code`85`, `lastUpdateTime=2026-11-12 12:01:56` y el mismo `firstInstallTime=2026-10-03 18:49:24`; la actualización en sitio conservó la instalación existente.

**Smoke físico de arranque: `PASS` acotado** — se abrió `UnityPlayerGameActivity` sin tocar controles ni iniciar una partida; 12 s después el proceso seguía activo, estaba en foreground y no apareció `FATAL EXCEPTION`, señal fatal ni excepción Unity en las últimas 3.000 líneas de logcat. Captura física 1220×2712: `/private/tmp/hcyp-post-install-smoke-20261112.png`, pantalla principal visible. Firebase inicializó; no se probaron autenticación, Firestore, reintento de sync, gameplay ni niveles TD en el teléfono. No se limpió ni borró ningún dato. La prueba no equivale a aceptación integral.

**Regresiones Unity relacionadas:** EditMode job `4310f5246a184c9db5ec29e500e0b3e9` **5/5 PASS** (identidad/configuración de Peregrinación y formación/orden de contratación Camioneros); PlayMode job `902fc502557740cda748d7868b94c102` **2/2 PASS** (fondo Moreno en Unity Game View y trabajadores alineados en las dos áreas Camioneros). Capturas y limitaciones quedan en los contratos Tower Defense y Peregrinación. Esto no valida campaña completa ni servicios Firebase en teléfono.

# Android — 2026-11-12: build inicial posterior al commit 8720fbc (**HISTÓRICO; NO ENTREGABLE**)

El commit `8720fbc` ya está en `origin/codex/street-automation`. Unity 6000.6.3f1 BuildPipeline job `build-ddc1844182` reportó **Succeeded**, Android no-Development, escenas `Main.unity` + `SampleScene.unity`, 712,15 s, 0 errores / 9 advertencias. Sin embargo, Console incluyó `You are building a player, but you have uncompiled code changes`; por eso el APK `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-commit-pending-20261112.apk` (389.191.896 bytes, SHA-256 `e9ad5d1f02be28603e44b391cc49058dea5e384b51fb96c6ddf7345734356ccd`) **no se considera una entrega válida del commit ni se recomienda usarla para probar estos cambios**.

**Instalación física a pedido del usuario, 2026-11-12:** `adb install -r` terminó **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, versión `0.2.83`/código `85`, `lastUpdateTime=2026-11-12 10:42:32` y `firstInstallTime=2026-10-03 18:49:24`; `-r` preservó la instalación/datos previos. No se abrió la app ni se hizo QA. Esta instalación no corrige la advertencia de código no compilado ni valida el commit `8720fbc`.

Se pidió refresh/import y compilación: Unity quedó con `external_changes_dirty=false`, terminó una recarga de ensamblados y `Logs/Editor.log` registró `Reloading assemblies after finishing script compilation` sin errores de C# visibles. El intento posterior de compilar una APK nueva se bloqueó porque el plugin Unity MCP se desconectó esperando `command_result`; después `editor_state`/`read_console` volvieron a `ping not answered`. La lista de ventanas seguía mostrando Editor/Game/Scene/Console, y el log de Unity mostró cierre inesperado del WebSocket MCP pero licencia resuelta. La inspección de la interfaz nativa agotó el tiempo de espera; no se confirma si había un popup del sistema. No se reinició/cerró el Editor ni se lanzó una instancia duplicada. **APK válida posterior al refresh: NOT_RUN; build completo y QA Android quedan pendientes de recuperar el canal Unity MCP.**

# Android — 2026-11-11: reglas Firestore publicadas; retest post-deploy (**INCOMPLETO**)

Con autorización explícita del usuario se publicaron en Firebase Console, proyecto `haychoriypaty`, base `(default)`, las reglas de `firebase/firestore.rules` a las **00:52 ART**. El historial de Console muestra la versión nueva `Hoy • 12:52 a. m.` sobre la del 2 de noviembre; el código publicado permite `equipmentSpendCents` opcional entero no negativo y matches hasta ID14. La revisión visual confirmó que se conservaron propietario Google/UID, escrituras create-only y deny-default. No hay cambios pendientes en el editor.

**Primer intento post-deploy — BLOCKED por desconexión:** ADB detectó inicialmente el Motorola Edge 60 Fusion (`ZY22MBNWRB`), con `0.2.83/code85` instalada. El dispositivo estaba en Notification Shade/Clock, no en la app; al intentar iniciarla, ADB perdió el transporte. En ese intento no se llegó a CUENTA ni a REINTENTAR.

**Retest tras reconexión USB — INCOMPLETO:** el dispositivo volvió a estar visible y se abrió `com.haychoriypaty.game` (`0.2.83/code85`, `firstInstallTime=2026-10-03 18:49:24`). La app retomó una partida de Peregrinación ya activa y durante la observación llegó a GAME OVER; no se inició otra ronda. No se alcanzó CUENTA ni se confirmó un toque de REINTENTAR. El extractor de logcat que solo conserva los campos permitidos de `FirebasePlayerSession` no encontró diagnósticos en las últimas 5.000 líneas, así que el commit/sync post-deploy continúa **NOT_RUN**. Un intento de navegación cambió brevemente el primer plano a otra app; se devolvió Android a Inicio y se reabrió el juego, ahora en GAME OVER. No se tocó acción de pago, no se cambió cuenta, no se desinstaló ni limpió la app y no se inspeccionó el outbox. Al cierre, `adb devices -l` volvió a estar vacío. APK adicional **NOT_RUN**; no se puede afirmar que la sincronización esté corregida hasta un reintento real.

# Android — 2026-11-11 PRE-DEPLOY: reintento físico Firestore, APK 0.2.83/code85 (**FAIL**)

Tras la reconexión USB confirmada por el usuario, ADB detectó el Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, `0.2.83`/code`85`, `firstInstallTime=2026-10-03 18:49:24`; `UnityPlayerGameActivity` estaba en foreground. Sin reinstalar ni cambiar de cuenta, se pulsó REINTENTAR en CUENTA.

**FAIL — reintento de sync:** una captura en vivo filtrada al diagnóstico sanitizado registró inmediatamente `stage=firestore-commit exceptionType=FirestoreException firestoreErrorCode=PermissionDenied`. Tras esperar, el panel permaneció bloqueado con “No pudimos sincronizar con seguridad. Tus datos locales están protegidos.”; no se observó crash. Captura física completa 1220×2712: `/private/tmp/hcyp-android-after-firestore-retry-final.png`. No se inició una partida ni se modificaron datos. Una comparación posterior, solo lectura, confirmó que las reglas productivas de ese momento no contenían `equipmentSpendCents` y limitaban `level` a 11, mientras el DTO actual serializaba ese campo y los niveles nuevos son ID13/14; ver [diagnóstico Firebase](firebase-player.md). Esto rechazaría una transacción que incluyera un match de la build actual, aunque no se inspeccionó el outbox privado para atribuir el intento concreto. En el momento de esa captura no se publicaron reglas; la publicación posterior y el retest bloqueado están documentados arriba.

# Android — 2026-11-10: retest físico de Firebase, APK 0.2.83/code85 (**FAIL**)

La APK `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-reward-shutter-20261110.apk` se instaló con `adb install -r` en el Motorola Edge 60 Fusion (`ZY22MBNWRB`); Package Manager confirma `com.haychoriypaty.game`, `0.2.83`/code`85`, `lastUpdateTime=2026-11-10 23:36:36` y `firstInstallTime=2026-10-03 18:49:24` preservado. No se desinstaló ni borraron datos.

**FAIL — smoke físico de sync:** la captura de pantalla completa (1220×2712, `/private/tmp/hcyp-android-current.png`) mostró CUENTA con “No pudimos sincronizar con seguridad. Tus datos locales están protegidos.” El logcat filtrado al diagnóstico sanitizado produjo `[FirebasePlayerSession] stage=firestore-commit exceptionType=FirestoreException firestoreErrorCode=PermissionDenied`. La app estaba en foreground y el proceso seguía activo, sin evidencia de crash. El gate de código solo llama `SyncPending` para una sesión autenticada como Google; por eso el fallo apunta a la autorización de una escritura de Firestore, no al compilado de Unity ni a un fallo inicial de OAuth.

**Causa probable, no confirmada:** el último despliegue de reglas documentado es 2026-11-02. La fuente versionada fue ampliada después, en `2c1e6db`, para admitir `equipmentSpendCents` y niveles hasta ID14. Si esas reglas nuevas no están desplegadas, `matchShape`/`validMatch` pueden rechazar operaciones de esta build. La regla activa de producción no se consultó en esta sesión (Firebase CLI y sesión administrativa temporal no están disponibles); no se desplegaron reglas. No se abrió una partida ni se borraron/modificaron datos. No hay evidencia concluyente de que un toque de reintento llegara a la app cuando el teléfono pasó a la pantalla de bloqueo; reintento manual **NOT_RUN**. Gameplay completo **NOT_RUN**. Ver [diagnóstico Firebase](firebase-player.md).

# Android — 2026-11-10: shutter de premio y árbol de campaña, 0.2.83/code85

Unity 6000.6.3f1 BuildPipeline por MCP; Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`: **Succeeded** en 555.0365 s, 0 errores / 5 advertencias (job `build-ecdcbe4e1a`). El build compiló el árbol Unity completo presente en ese momento. No se ejecutaron en esta pasada las suites específicas completas de Tower Defense, La Renga o Peregrinación.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-reward-shutter-20261110.apk`, **510,462,569 bytes**, SHA-256 `cb19c1e418d1652ae8522b89a71b211e1f5a1580bbc06c0765db39fed98f832b`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 (`apksigner verify` con el OpenJDK incluido en Unity) y metadata `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36. Firma Android Debug; no es release firmada para Play Store.

En Unity, `StreetRewardShutterTests` pasó **9/9 EditMode** y `StreetSceneBuildGuardTests` **3/3 EditMode**; la compilación/postbuild no mostró errores. No se instaló ni lanzó esta APK. La validación focalizada no certifica la campaña completa ni reemplaza las pruebas pendientes de cada nivel. Se compiló desde el working tree de ese momento; algunas preferencias locales del Editor quedaron fuera de Git, por lo que la configuración exacta de ese APK no se reconstruye desde el commit únicamente.

# Android — 2026-11-10: tutorial de Camioneros Tower Defense, APK 0.2.83/code85

Unity 6000.6.3f1 BuildPipeline mediante el Editor MCP del checkout activo: Android Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`: **Succeeded** (job `build-8c1333e2d3`, 341.88 s, 0 errores / 7 advertencias). El tutorial de Camioneros ya había pasado sus dos pruebas PlayMode focalizadas en Unity (job `d0d3fe53eec84a80af806f5dd0177601`); el build no reemplaza pruebas de gameplay.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-camioneros-tutorial-20261110.apk`, **422,576,832 bytes**, SHA-256 `d6829dbb9452ffb0e3241a1303fe20799ba0cda70336ec03bb77a57ff674e2ee`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK Scheme v2 y metadata `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`. Manifiesto Development/debuggable; Analytics y Ad-ID explícitamente desactivados por el build guard. Firma Android Debug, no es release Play Store.

**Instalación física PASS** el 2026-11-10: `adb install -r` devolvió `Success` en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, `versionName=0.2.83`/`versionCode=85`, `lastUpdateTime=2026-11-10 11:09:19` y `firstInstallTime=2026-10-03 18:49:24` preservado. Actualización in-place; no se desinstaló ni borraron datos. La app no se lanzó; smoke de gameplay en teléfono **NOT_RUN**. El build usó la configuración de desarrollo existente; build exitoso y tests focalizados no certifican el modo Tower Defense completo.

# Android — 2026-11-09: entrada progresiva de hinchas de Camioneros, APK 0.2.83/code85

Unity 6000.6.3f1 BuildPipeline en una copia aislada del working tree capturado desde `HEAD 64d638c`; Android Development IL2CPP/ARM64 y solo `Assets/Scenes/Main.unity`: **Succeeded en 528.27 s, 0 errores / 5 advertencias**. Se incluyeron las fuentes y sprites de producto del working tree, pero no builds, escenas temporales, capturas ni archivos de auditoría. `ProjectSettings.asset` y `GvhProjectSettings.xml` se restauraron desde HEAD en la copia para excluir preferencias locales (`runInBackground` y cookie/opt-in local de Firebase Analytics); el checkout activo y Unity interactivo no se modificaron durante el build.

La primera compilación aislada encontró `CS0103` en `TowerDefenseScreenLayoutTests.cs`: la prueba refería directamente una constante del runtime desde un asmdef sin referencia a `Assembly-CSharp`. Se corrigió esa referencia en la prueba mediante reflexión, acorde al patrón de ese asmdef, y se repitió la compilación. La compilación incluye el assembly de pruebas, pero **no ejecuta casos**: EditMode/PlayMode y captura Game View de la entrada progresiva continúan `BLOCKED`/`NOT_RUN` por la sesión Unity MCP no disponible. El build no valida visualmente el comportamiento.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-camioneros-progressive-entry-20261109.apk`, **407,587,676 bytes**, SHA-256 `662794a27635ff94a425ddbf6dbb07c2a8070256243b8869f3b75ff829264f77`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 y `aapt` metadata: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`; Android Debug signer, no es release Play Store.

**No instalada ni lanzada.** El teléfono conserva la instalación previa; no se hizo smoke físico. El build es una APK de desarrollo y no equivale a aceptación de gameplay.

# Android — 2026-11-09: APK del working tree actual, 0.2.83/code85

Unity 6000.6.3f1 BuildPipeline mediante Unity MCP, Android Development IL2CPP/ARM64, con `Assets/Scenes/Main.unity` explícita (Build Settings también tenía SampleScene habilitada): **Succeeded en 293.00 s, 0 errores / 5 advertencias**. Job `build-f39f21e5a0`.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-current-tree-20261109.apk`, **422,576,550 bytes**, SHA-256 `666563490c97797795e10383d9b70748c27da2b12cd64f06f70731dba588a0e1`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK Scheme v2 y metadata con `aapt`: paquete `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`; `android:debuggable=true`, Analytics y Ad-ID desactivados. Firmada Android Debug; no es release Play Store.

**Instalación física:** `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, `0.2.83`/`85`, `lastUpdateTime=2026-11-09 14:17:01` y `firstInstallTime=2026-10-03 18:49:24` preservado. Actualización in-place: no se desinstaló ni borró datos. La app no se lanzó; smoke de gameplay en teléfono **NOT_RUN**. La instalación no agrega pruebas de gameplay a la compilación.

---

# Android — 2026-11-07: vallado Tower Defense al ras de ambos bordes, APK 0.2.83/code85

Unity 6000.6.3f1 compiló una copia aislada de **HEAD `64d638c` + el working tree existente** (solo `Assets/Scenes/Main.unity`; Development IL2CPP/ARM64): **Succeeded en 562.17 s, 0 errores / 5 advertencias**. Tras el cierre autorizado del Editor que mantenía el lock, Unity MCP no tenía una sesión disponible; la copia excluyó cachés, logs, builds y escenas temporales de tests. Se restauraron `ProjectSettings.asset` y `GvhProjectSettings.xml` desde HEAD para excluir preferencias locales (`runInBackground` y opt-in de Firebase Analytics), sin alterar el checkout. La primera compilación limpia encontró `CS0103` en un test de layout: el asmdef no referencia `Assembly-CSharp`; se corrigió el test para obtener `FanFrameWidthLogical` mediante el `layoutType` reflejado ya existente y se repitió el build exitosamente.

APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-current-tree-fence-right-edge-20261107.apk`, **405,358,446 bytes**, SHA-256 `7092675d60f449b30c672028d091d7ec96e8d16af0918f9a8a3da50ac2546965`. **PASS:** ZIP íntegro, `zipalign -c 4`, APK Signature Scheme v2, `aapt` package/version/API/ABI. `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, `arm64-v8a`; manifiesto Development/debuggable, Analytics y Ad-ID desactivados; metadata IL2CPP incluye `FitVisualRailToHorizontalBounds`. Firma Android Debug, no Play Store.

**EditMode/PlayMode tests, instalación y smoke de gameplay NOT_RUN.** La compilación verifica que los assemblies compilan y que BuildPipeline pasó, pero no equivale a ejecutar las pruebas ni validar gameplay en teléfono. La APK Development aplica el grant temporal QA de `+30` tickets; retirar antes de una distribución release. No se instaló ni se subió a Git.

---

# Android — 2026-11-07: cooldown de trabajadores Tower Defense, APK 0.2.83/code85

Unity 6000.6.3f1 compiló el checkout activo mediante el Editor, Android Development IL2CPP/ARM64, con solo `Assets/Scenes/Main.unity`: **Succeeded en 280.93 s, 0 errores/6 advertencias**. Build job `build-6e94ed7aa5`. La compilación contiene el cooldown funcional individual de 0,62 s por entrega y el espaciado de Parrilleros del mismo área.

APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-td-worker-delivery-fixes-20261107.apk`, **422,576,268 bytes**, SHA-256 `947ab246d00fc5cb26ba28f7bbcbd908d987f011e036823c130977dc699b70c3`. **PASS:** ZIP válido, `zipalign -c 4`, firma APK Scheme v2, manifiesto y `aapt` paquete/versión/API/ABI. `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, `arm64-v8a`; manifest Development/debuggable, Firebase Analytics y Ad-ID desactivados. Los metadatos IL2CPP contienen `DeliveryCooldownSeconds`, `DeliveryIntervalSeconds` y `ZoneWorkerPosition`. Firma Android Debug, no Play Store.

**Instalación física:** `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, `versionName=0.2.83`/`versionCode=85`, `lastUpdateTime=2026-11-07 19:59:37` y conserva `firstInstallTime=2026-10-03 18:49:24`. Actualización in-place; no se desinstaló ni se borraron datos/caché/progreso. Esta APK precede al ajuste de entrada de hinchas del contrato Tower Defense. La app no se lanzó; gameplay smoke en dispositivo **NOT_RUN**. Es una APK Development con el grant temporal QA de `+30` tickets; retirar antes de cualquier distribución release.

---

## Android — 2026-11-07: APK generada e instalada antes del arreglo de workers, 0.2.83/code85

Unity 6000.6.3f1 compiló el checkout activo mediante el Editor Unity, Android Development IL2CPP/ARM64, con `Assets/Scenes/Main.unity` especificada explícitamente: **Succeeded en 367.65 s, 0 errores / 5 advertencias**. Build job `build-05a1f4ea18`. La compilación incluye el estado vigente de Tower Defense (60 hinchas, `fanSpeed=0.1575` en Camioneros/Los Redondos). Build Settings también tenía `SampleScene.unity` habilitada, por eso no se incluyó en esta APK.

APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-latest-20261107.apk`, **422,576,268 bytes**, SHA-256 `a616852324dd76cb3f53aca02ac72ac4e09858b457795a46e55821f37728394b`. **PASS:** ZIP íntegro, `zipalign -c 4`, APK Signature Scheme v2, `aapt` package/version/API/ABI. Paquete `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`. Manifest Development/debuggable; Firebase Analytics y colección Ad-ID desactivados. Firma Android Debug; no es una release firmada para Play Store. Se instaló con `adb install -r`: **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `lastUpdateTime=2026-11-07 16:51:42` y conserva `firstInstallTime=2026-10-03 18:49:24`; actualización in-place sin desinstalar ni borrar datos/caché. El SHA-256 del `base.apk` extraído del teléfono coincide byte a byte con el artefacto local. La app no se lanzó; gameplay smoke y EditMode/PlayMode **NOT_RUN**. Esta build Development conserva el grant temporal QA de `+30` tickets; retirar antes de cualquier distribución release.

---

# Android — 2026-11-07: instalación de APK previa (30 hinchas) en Motorola

Se instaló `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-current-tree-retry-20261106-224909.apk` con `adb install -r`: **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `com.haychoriypaty.game`, `versionName=0.2.83`/`versionCode=85`, `lastUpdateTime=2026-11-07 11:13:34`; se conserva `firstInstallTime=2026-10-03 18:49:24`. Actualización in-place, sin desinstalar ni borrar datos/caché. La app quedó cerrada/no lanzada; smoke de gameplay **NOT_RUN**. APK Development firmada Android Debug, no Play Store.

---

# Android — 2026-11-06: APK del working tree actual, 0.2.83/code85 (reintento)

Unity 6000.6.3f1 compiló una copia aislada de **HEAD `64d638c` + el working tree capturado el 2026-11-06**, Android Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`: **Succeeded en 426.26 s, 0 errores / 5 advertencias**. La primera ejecución sandboxed no pudo escribir la base SQLite del Licensing Client; la compilación pasó con acceso al servicio de licencia ya instalado. No se editó manualmente configuración/licencia global. La copia excluyó `Assets/InitTestScene*.unity`, restauró `ProjectSettings.asset` y `GvhProjectSettings.xml` desde HEAD para excluir preferencias locales (incluida la activación local de Analytics) y conservó los inputs Firebase. Unity no escribió en el checkout principal durante el build.

Paquete `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-current-tree-retry-20261106-224909.apk`, **404,854,928 bytes**, SHA-256 `3797793cbe7b0f01abce65212a0b316b0403e3dd76b137c327ef29fbf5cc6c93`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 y `aapt` package/version/API/ABI. Manifest Development/debuggable; Firebase Analytics desactivado y recolección de Ad-ID deshabilitada. Firma Android Debug; no es una release firmada para Play Store. Pruebas EditMode/PlayMode, smoke de gameplay y **instalación en dispositivo NOT_RUN**.

---

# Android — 2026-11-06: hinchas de Tower Defense −30%, 0.2.83/code85

Se redujo solo `TowerDefenseLevelConfig.FanSpeed` del nivel Camioneros de `0.45` a `0.315`. Unity 6000.6.3f1 compiló una copia aislada del working tree (Android Development, IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`): **Succeeded en 553.99 s, 0 errores / 5 advertencias**. La copia evitó el Unity Editor cerrado/locked checkout; excluyó `Library`, `Builds`, `Logs`, preferencias y artefactos temporales; `ProjectSettings.asset` y `GvhProjectSettings.xml` se restauraron desde HEAD para no incluir preferencias locales ajenas. Inputs Firebase del proyecto se conservaron. El checkout principal no se abrió ni recibió escrituras desde Unity durante la compilación.

Paquete `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`. APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-camioneros-fan-speed-20261106.apk`, **404,171,102 bytes**, SHA-256 `f1e635dc9f9c2de064b441b0864d9d85b6e019dd46a226cbb701fb3f146a326f`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2, `aapt` package/version/API/ABI, manifest Development/debuggable, Analytics desactivado (`firebase_analytics_collection_deactivated=true`) y colección Ad-ID deshabilitada. Firma Android Debug; no es release firmada para Play Store. **Instalada** el 2026-11-06 con `adb install -r` (Success) en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `0.2.83/code85`, `lastUpdateTime=2026-11-06 16:46:45` y conserva `firstInstallTime=2026-10-03 18:49:24`. Actualización in-place: no se desinstaló ni borró datos/caché. App no lanzada; smoke físico/gameplay **NOT_RUN**. Esta compilación previa conserva el presupuesto de 10 hinchas y no incluye el cambio a 30.

Validación de cambio: EditMode `CamionerosFansMoveAtSeventyPercentOfTheirPreviousConfiguredSpeed` 1/1 PASS y PlayMode `AutomaticMixedTenFanWaveCanWinWithCoinHiresAndNormalMovement` 1/1 PASS (36/36 unidades, 10/10 hinchas, cero fugas). Detalle contractual en [Tower Defense](tower-defense.md). La PlayMode se ejecutó en una copia aislada con renderizado habilitado; el primer intento `-nographics` se cerró antes de completar por fallo nativo de URP/RenderTexture.

---

# Android — 2026-11-06: APK generada desde HEAD `64d638c`, 0.2.83/code85

APK Development IL2CPP/ARM64, escena única `Assets/Scenes/Main.unity`, Unity 6000.6.3f1, generada en copia aislada de HEAD `64d638cc2910a1fd445a1e02843ef54aae988db7`. BuildPipeline **Succeeded en 59.10 s, 0 errores / 1 advertencia** (Diagnostics Data recomienda habilitar Debug Symbols). Se excluyeron preferencias/configuración local ajena; se conservaron los inputs Android de Firebase necesarios para compilar. Paquete `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-64d638c-20261106.apk`, **404,165,610 bytes**, SHA-256 `d24fd3d5fc6cfa94ca36be44d96a398a60fe09e558f3c3076d069cd7169160b0`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2, package/version/API/ABI; manifest Development/debuggable, Analytics desactivado y recolección de Ad-ID deshabilitada. Firma Android Debug; no es release firmada para Play Store. **Instalada** con `adb install -r` (Success) en Motorola Edge 60 Fusion (`ZY22MBNWRB`); Package Manager confirma `0.2.83/code85`, `lastUpdateTime=2026-11-06 13:28:03` y `firstInstallTime=2026-10-03 18:49:24` conservado. Actualización in-place: no se desinstaló ni se borraron datos/caché. **No lanzada**; EditMode/PlayMode y gameplay smoke **NOT_RUN**.

---

# Android — 2026-11-06: APK del working tree actual, 0.2.83/code85

APK Development IL2CPP/ARM64, escena única `Assets/Scenes/Main.unity`, Unity 6000.6.3f1. BuildPipeline en copia aislada del checkout vigente (**HEAD `5b178de` + working tree capturado el 2026-11-06**) terminó **Succeeded en 7:52.38, 0 errores / 5 advertencias**. Se excluyeron las escenas temporales sin seguimiento `Assets/InitTestScene*.unity`; en esa copia se restauraron `runInBackground` y `GvhProjectSettings.xml` desde HEAD para no incluir preferencias locales ajenas (incluida la activación local de Analytics). No se alteró el checkout para compilar. Paquete `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`.

> **Alcance de este historial:** cada sección fechada solo acredita ese artefacto y sus comprobaciones puntuales; no certifica el estado actual de la campaña ni el gameplay de un APK que no fue lanzado. Para reglas actuales, consultar [current-state](../current-state.md) y [balance maestro](../../docs/BALANCE_ACTUAL_NIVELES.md).

APK `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-current-tree-20261106.apk`: **408,286,436 bytes**, SHA-256 `6de2b51a31d2d327ff2382c28efd5a9e52d7f3f9388da7ccc89ad78806d4a485`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 y package/version/API/ABI. Manifiesto Development/debuggable; Firebase Analytics desactivado (`firebase_analytics_collection_deactivated=true`) y recolección de Google ad ID desactivada. Firma Android Debug; no es una release firmada para Play Store. **Instalación física:** `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`); Package Manager confirma `versionCode=85`/`versionName=0.2.83`, `lastUpdateTime=2026-11-06 09:43:17` y conserva `firstInstallTime=2026-10-03 18:49:24`. Actualización en sitio, sin desinstalar ni borrar datos/caché. La app no se abrió; pruebas EditMode/PlayMode y gameplay smoke **NOT_RUN**.

---

# Android — 2026-11-04: Tower Defense campaign instalada, 0.2.83/code85

APK Development IL2CPP/ARM64, escena única `Assets/Scenes/Main.unity`, Unity 6000.6.3f1. BuildPipeline en copia aislada completó **Succeeded, 447.86 s, 0 errores/8 advertencias**. Package `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`.

Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-campaign-tower-defense-20261103.apk`: **399,342,426 bytes**, SHA-256 `d3bd9044d476a3c7bf6e1406602f5b50b3026ae91fb5a0630adddd7f3a681ddb`. **PASS:** ZIP íntegro, `zipalign -c 4`, APK Signature Scheme v2 (Android Debug; no Play Store release), package/version/API/ABI.

**Instalación física:** `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `versionCode=85`/`versionName=0.2.83`, `lastUpdateTime=2026-11-04 09:44:01` y preserva `firstInstallTime=2026-10-03 18:49:24`. Actualización en sitio: no se desinstaló ni se borraron datos/caché. La app no se abrió; gameplay smoke test **NOT_RUN**.

---

# Android — 2026-11-02: Huracán footer choices 0.2.83/code85

APK Development IL2CPP/ARM64 generada desde el checkout activo con Unity 6000.6.3f1; se pasó explícitamente solo `Assets/Scenes/Main.unity`. Build job `build-c8a4c00ec2`: **Succeeded, 356.46 s, 0 errores/6 advertencias**. Package `com.haychoriypaty.game`, versionName `0.2.83`, versionCode `85`, min API26/target API36, ABI `arm64-v8a`.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-huracan-footer-choices-20261102.apk`, **401,166,756 bytes**, SHA-256 `94fe411e897ef6ff7f8d32c67ebf77d1e548996ce8c2928dc11be5133704fa30`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2, `aapt` package/version/API/ABI y metadata IL2CPP con `DrawBonusChoiceCards`/`BonusChoiceBounds`; manifest `debuggable=true`, Firebase Analytics desactivado y Ad-ID collection deshabilitada. Firma Android Debug; no Play Store. La prueba focalizada de la implementación previa pasó **3/3 EditMode** y BuildPipeline terminó sin errores.

**Instalación física:** `adb install -r` devolvió **Success** en el Motorola Edge 60 Fusion conectado. Package Manager confirma `versionCode=85`/`versionName=0.2.83`, `lastUpdateTime=2026-11-02 16:16:45` y `firstInstallTime=2026-10-03 18:49:24` preservado. Actualización en sitio, sin desinstalar ni limpiar cache/datos. La app no se lanzó; gameplay/smoke test **NOT_RUN**. El build Development conserva el bono QA temporal de +30 tickets; retirarlo antes de distribuir una release.

---

# Android — 2026-11-02: instalación y smoke test de sync Huracán 0.2.82/code84

APK Development IL2CPP/ARM64 desde Unity 6000.6.3f1 y checkout activo; escena explícita `Assets/Scenes/Main.unity`. Build job `build-61d1546dbc`: **Succeeded, 325.329937 s, 0 errores/8 advertencias**. Package `com.haychoriypaty.game`, versionName `0.2.82`, versionCode `84`, min API26/target API36, ABI `arm64-v8a`.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.82-code84-huracan-stock-sync-20261102.apk`: **499,658,953 bytes**, SHA-256 `25a5872312a4379fee2cc0e665daa80fc124f87d3a2f5478a3cf3a0125ae7456`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 (certificado Android Debug; no Play Store release), `aapt` package/version/API/ABI, `debuggable=true`, Firebase Analytics/ad-ID desactivados en el manifest, metadata IL2CPP contiene `BindMatchInventoryToSnapshot` y `stockRemaining`. El certificado SHA-256 de firma coincide con el APK `0.2.81/code83`, por lo que conserva la identidad de actualización en sitio.

La corrección añade stock no consumido a `BuildBonusMatchRecord` y, para matches de outbox antiguos, proyecta el campo Firestore desde el snapshot inmutable antes de la transacción. `BonusMatchAndStaleOutboxUseTheCommittedSnapshotInventory` pasó **1/1 EditMode**.

**Instalación y smoke físico:** tras la reconexión USB confirmada por el usuario, `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`). Package Manager confirma `versionCode=84`/`versionName=0.2.82`, `lastUpdateTime=2026-11-02 14:18:25` y preserva `firstInstallTime=2026-10-03 18:49:24` (actualización en sitio; sin desinstalar ni borrar cache/datos/cuenta). Main quedó en foreground; CUENTA mostró la sesión de Google vinculada; JUGAR abrió el selector con **Huracán — DISPONIBLE**. Insignias mostró `SINCRONIZADO CON FIREBASE`, coherente con `ProgressSyncStatus` (no sincronizando, sin operaciones locales pendientes y con revisión confirmada). Logcat filtrado por `[FirebasePlayerSession]` no mostró errores tras la actualización. Evidencia física: `/private/tmp/hcyp-0.2.82-insignias-sync.png` (1220×2712).

**Límite:** no se inició una partida Huracán; no se valida aún en dispositivo el commit terminal de esa ronda ni la entrada/repetición después de completarla. No afirmar aceptación end-to-end del nivel. Conserva el bono temporal Development de +30 tickets, retirar antes de distribuir release.

# Entrega Android — 2026-11-02: Firestore error handling, APK Development 0.2.81/code83

Se añadió diagnóstico `FirestoreException.ErrorCode` sin mensaje/PII y la clasificación de `Unavailable`, `DeadlineExceeded`, `Cancelled` y `Aborted` como errores transitorios sujetos al backoff existente. Los errores permanentes continúan suspendiendo la ronda de forma segura. `FirebasePlayerSessionDiagnosticTests`: **7/7 EditMode PASS**; Unity compiló scripts sin errores.

Build job `build-a3a378a5c8`: **Succeeded, 318.86 s, 0 errores/6 advertencias**. Unity 6000.6.3f1, Development Android IL2CPP/ARM64, solo `Assets/Scenes/Main.unity`; paquete `com.haychoriypaty.game`, `0.2.81`/code`83`, min API26/target36. APK `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-firestore-error-handling-20261102.apk`, **411,943,539 bytes**, SHA-256 `7b2e945cd1570b27fd166fbcf89a4e3356072514d1be71b923b24abc3da23290`. **PASS:** ZIP, `zipalign -c -v 4`, APK Signature Scheme v2 (Android Debug; no Play Store release signing), `aapt` package/version/API, Development manifest, Analytics/Ad-ID opt-outs; IL2CPP metadata contiene `firestoreErrorCode`, `firestore-commit`, `PermissionDenied` y `Unavailable`. Instalada mediante `adb install -r` en Motorola Edge 60 Fusion (`ZY22MBNWRB`): **Success**; Package Manager confirmó `versionCode=83`/`versionName=0.2.81`, `lastUpdateTime=2026-11-02 12:36:51` y `firstInstallTime=2026-10-03 18:49:24` preservado. La SHA-256 del `base.apk` extraído del teléfono coincide exactamente con la del artefacto local. Actualización en sitio, sin limpiar datos. Prueba física 2026-11-02: la `UnityPlayerGameActivity` abrió y permaneció en primer plano sin crash, pero la captura 1220×2712 muestra CUENTA con “No pudimos sincronizar con seguridad. Tus datos locales están protegidos.” Logcat sanitizado: `stage=firestore-commit exceptionType=FirestoreException firestoreErrorCode=PermissionDenied`. Se tocó REINTENTAR una vez y el bloqueo siguió. La sesión de juego continúa inaccesible; no se cambió la cuenta ni se modificaron/desplegaron reglas Firebase. Evidencia: `/private/tmp/hcyp-device-smoke-final.png`. La APK conserva el bono Development temporal de +30 tickets, retirar antes de cualquier release.

---

# Entrega Android — 2026-11-02: recuperación visual ante rechazo de sync Huracán 0.2.81/code83

APK Development IL2CPP/ARM64 generada desde el Editor activo Unity 6000.6.3f1 del checkout vigente, con escena única `Assets/Scenes/Main.unity`. Build job `build-eb9b0c8adb`: **Succeeded, 321.24 s, 0 errores / 5 advertencias**. Player Settings `0.2.81`/`83`, paquete `com.haychoriypaty.game`, min API26/target API36.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-huracan-sync-recovery-20261102.apk`, **411,944,851 bytes**, SHA-256 `b8aa85a5fcfd84c9c4e3c4bf04a5b499df0657518a677f41ef399de459a094dd`. **PASS:** ZIP íntegro, `zipalign -c 4`, APK Signature Scheme v2 (`apksigner verify` con OpenJDK de Unity), package/version/code/min API/target API/ABI `arm64-v8a`, manifest `debuggable=true` y Analytics/Ad-ID desactivados; metadata IL2CPP contiene `HandlePermanentSyncFailure` y `FormatFailureDiagnostic`. Firma Android Debug; no es release firmado para Play Store.

Incluye el retorno al hub y apertura de CUENTA al fallar permanentemente la sincronización de Huracán; regresión PlayMode focalizada `PermanentFirebaseSyncFailureReturnsToHubAndOpensAccountPanel` **1/1 PASS** antes de la build. Esto evita la pantalla vacía, pero no confirma ni corrige la causa raíz del rechazo de Firebase. Al finalizar el build aún no estaba instalada; ver la instalación posterior. No hubo prueba Android de login/sync real. Se mantiene el bono temporal Development de +30 tickets, retirar antes de cualquier release. No hubo Git push.

**Instalación — 2026-11-02:** `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`); Package Manager confirmó `com.haychoriypaty.game`, `versionCode=83`/`versionName=0.2.81`, `lastUpdateTime=2026-11-02 10:18:15` y conservó `firstInstallTime=2026-10-03 18:49:24`. Actualización en sitio, sin desinstalar ni limpiar datos. La app no se inició; login/sync Firebase y gameplay Android **NOT_RUN**.

---

# Entrega Android — 2026-11-01: diagnósticos Firebase 0.2.81/code83

APK Android Development IL2CPP/ARM64 generada desde el Editor activo Unity 6000.6.3f1, checkout vigente y escena explícita `Assets/Scenes/Main.unity`. Build job `build-36183a850e`: **Succeeded, 499.87 s, 0 errores / 5 advertencias**. Player Settings: `0.2.81`/code`83`, paquete `com.haychoriypaty.game`, min API26/target API36.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-firebase-diagnostics-20261101.apk`, **411,944,550 bytes**, SHA-256 `62031842be80e03d7b6c9e5317a9a4223cd9f351b82ac6a533d06f698c476791`. **PASS:** ZIP íntegro, `zipalign -c 4`, firma APK Signature Scheme v2 (Android Debug), `aapt` package/version/code/min API/target API/ABI (`arm64-v8a`), manifest Development (`debuggable=true`) e IL2CPP metadata con `FormatFailureDiagnostic`, `firebaseErrorCode`, `firestore-read` y `firestore-commit`. El test EditMode de privacidad del diagnóstico pasó **1/1** antes de la build.

Incluye el estado completo del checkout al momento de compilar, no únicamente la instrumentación Firebase. Esta APK expone etapa/tipo/código Firebase de los errores sin escribir mensajes, UID, correo, tokens ni progreso; **no demuestra que la causa raíz de login/sync esté corregida**, que sigue pendiente de reproducir y leer logcat con este build. Instalada como actualización en el Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r`: **Success**, `versionCode=83`/`versionName=0.2.81`, `lastUpdateTime=2026-11-01 23:55:26`; `firstInstallTime=2026-10-03 18:49:24` se conservó. No se desinstaló ni se borraron datos. La app no se inició; login/sync real y gameplay Android **NOT_RUN**. Conserva el bono temporal Development de +30 tickets; retirarlo antes de cualquier release. No hubo Git push.

---

# Entrega Android — 2026-11-01: Huracán Bonus Track 0.2.81/code83

APK Android Development IL2CPP/ARM64, compilada desde el Editor Unity 6000.6.3f1 activo del checkout vigente, con la escena Assets/Scenes/Main.unity explícita. Build job build-e2f77bf4d8: Succeeded, 357.18 s, 0 errores / 5 advertencias. Player Settings: versionName 0.2.81, versionCode 83; paquete com.haychoriypaty.game, min API26/target API36.

Artefacto ignorado por Git: Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-huracan-20261101.apk, 411,941,423 bytes, SHA-256 f3b4b1d2b3f46834b9c6423beb6cbe978c63db4e843780ec5eeb06695128899b. PASS: ZIP íntegro, zipalign -c 4, APK Signature Scheme v2 (apksigner verify), aapt package/version/code/min API/target API, arm64-v8a libraries, manifest debuggable=true y metadata IL2CPP con StreetBonusTrackState, StreetBonusTrackProfile y HuracanBonusLevelId. El manifiesto desactiva Firebase Analytics y la colección Ad-ID, aunque quedan permisos AD-ID procedentes de dependencias. Firma Android Debug; no es release firmado para Play Store.

No se instaló ni inició. Pruebas Unity de gameplay, Game View en dispositivo, Firebase real y simulaciones de balance NOT_RUN; los umbrales Bonus siguen provisionales. Esta build Development conserva el bono temporal QA de +30 tickets; retirarlo antes de cualquier release. APK no versionada; el commit contiene solo el alcance Huracán, no el artefacto.

---

# Instalación Android — 2026-11-01: Ferro veredita 0.2.81/code83

Se instaló la APK recién generada mediante `adb install -r` en Motorola Edge 60 Fusion (`ZY22MBNWRB`), el 2026-11-01 a las 13:28 (-03); resultado **Success**. Package Manager confirma `com.haychoriypaty.game`, `versionCode=83`, min API26/target API36 y `lastUpdateTime=2026-11-01 13:28:29`; `firstInstallTime=2026-10-03 18:49:24` se conservó. Actualización en sitio: no se desinstaló, no se borraron datos y la app no se abrió. Esto reemplaza la APK previa de igual versionCode; gameplay/performance y revisión visual en teléfono **NOT_RUN**.

---

# Entrega Android — 2026-11-01: APK Development Ferro veredita 0.2.81/code83

Generada desde el checkout activo con Unity 6000.6.3f1, Android Development IL2CPP/ARM64 y escena explícita `Assets/Scenes/Main.unity` (aunque `SampleScene` siga habilitada en Player Settings). Build job `build-92597ffcc8`: **Succeeded, 101.010826 s, 0 errores/6 advertencias**. Player Settings `0.2.81`/code`83`, paquete `com.haychoriypaty.game`, min API26/target API36.

Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-ferro-sidewalk-20261101.apk`, **396,691,742 bytes**, SHA-256 `eb44006cc155541d0a3fb1f995865692d4ceb97c1e62fff153168fdb5bd63358`. **PASS:** ZIP íntegro, `zipalign -c 4`, firma APK Signature Scheme v2 (`apksigner verify`), metadatos `aapt` para paquete/versión/código/min API/target API/`arm64-v8a`, flags de Analytics y Ad-ID desactivados, manifest `debuggable=true` y metadata IL2CPP con `FerroMuralSidewalkBounds`, `FerroMuralSidewalkMaxScreenPixels` y `FerroMuralSidewalkSource`. Android Debug firmado; no es firma de Play Store.

Incluye el cambio local de veredita de Ferro. Al terminar el build aún no estaba instalada; la instalación posterior en el Motorola está documentada arriba. El juego no se abrió; Android gameplay/performance y visual de vereda en dispositivo **NOT_RUN**. El EditMode focalizado original quedó **BLOCKED** por transición de Play Mode; dos repeticiones posteriores con el Editor idle (filtro por nombre base y luego por nombre calificado) seleccionaron **0 tests**, así que no acreditan PASS (**NOT_RUN**). No se detuvo ni reinició Unity. Se conserva el bono Development temporal de +30 tickets, retirar antes de distribuir un release. No hubo Git push.

---

# Entrega Android — 2026-10-31: APK Development 0.2.81/code83

# Entrega Android — 2026-11-11: APK 0.2.83/code85

Build aislado con Unity 6000.6.3f1, IL2CPP/ARM64, escenas `Main` y `SampleScene`, Firebase local y `BuildOptions.None`. BuildPipeline: **Succeeded**, 0 errores, 5 warnings, 668,8 s. No se cambió ni se usó como destino el Editor/proyecto activo.

- APK ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-fa38cfc-20261111.apk`, 386.743.960 bytes. Package `com.haychoriypaty.game`, versión `0.2.83`/código `85`, min API 26, target API 36, `arm64-v8a`.
- ZIP íntegro, `zipalign -c -v 4` PASS, firma APK v2 PASS. Firmante Android Debug local; no es firma de distribución Play Store. SHA-256 `998c7fb041a43454ce02a70fe559a571dc03e844d54951278a413935f7e887fe`.
- `TowerDefenseGameModeTests`: 28/29. El único fallo constata que el desplazamiento visual a la izquierda de la mesa del área 1 queda anulado por el clamp de seguridad en el límite izquierdo del área; no se relajó el límite para evitar sacar la mesa de su zona. Queda como validación pendiente/decisión visual, no como error del build.
- El popup visible era el reporte de macOS “Unity.Licensing.Client se cerró inesperadamente”. La licencia se recuperó y los clientes Editor completaron handshakes; el BuildPipeline funcionó. El popup no se puede cerrar desde esta sesión porque macOS deniega el envío de eventos/automatización; la acción segura para cerrarlo sin cerrar Unity es pulsar **Ignorar**. No se cambió privacidad ni configuración global.
- No se instaló en teléfono ni se hizo QA visual/performance del APK. No se hizo commit ni push; el APK queda como artefacto local ignorado por Git.

Se generó desde el checkout activo con Unity 6000.6.3f1, Android IL2CPP/ARM64 y escena única `Assets/Scenes/Main.unity`. Build job `build-64f4c1ff3e`: **Succeeded, 342.412726 s, 0 errores/8 advertencias**. Player Settings `0.2.81`/code`83`, package `com.haychoriypaty.game`, min API26/target API36/ABI arm64-v8a.

Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-current-local-updates-20261031.apk`, **396,691,742 bytes**, SHA-256 `b1a57cf18a76c0e37511d48ac73b0e6d1371a704ffea962259d9a6f059ff0232`. Validaciones: ZIP íntegro, `zipalign -c 4`, `apksigner verify` (v2), `aapt` package/version/API/ABI y flags de Analytics/Ad-ID; IL2CPP metadata contiene `DrawHubLayeredEnvironment`. Android Debug firmado, no es firma Play Store.

Incluye las modificaciones locales construidas en esta compilación, entre ellas refuerzo ambiental×3, capas ambientales, veredas Ferro/Los Redondos, corrección de espera de parrilleros, 380 s de Camioneros y apertura de Los Redondos alineada con Camioneros. Pruebas de workers: 5/5 EditMode + 1/1 PlayMode PASS; la captura de cocina es proyección aislada, no Game View completa. APK instalada con `adb install -r` en Motorola Edge 60 Fusion (`ZY22MBNWRB`) el 2026-10-31 a las 19:33 (-03); Package Manager confirma `versionCode=83`, `versionName=0.2.81`, y `firstInstallTime=2026-10-03 18:49:24` preservado. No se desinstaló, borraron datos ni inició el juego. Android gameplay/performance y visual de veredas en dispositivo **NOT_RUN**. El bono temporal Development +30 tickets permanece; retirar antes de distribuir un release. Git push no solicitado.

---

# Entrega Android — 2026-10-31: APK Development 0.2.81/code83

Se generó desde el checkout activo con Unity 6000.6.3f1, Android IL2CPP/ARM64 y escena única `Assets/Scenes/Main.unity`. Build job `build-64f4c1ff3e`: **Succeeded, 342.412726 s, 0 errores/8 advertencias**. Player Settings `0.2.81`/code`83`, package `com.haychoriypaty.game`, min API26/target API36/ABI arm64-v8a.

Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.81-code83-current-local-updates-20261031.apk`, **396,691,742 bytes**, SHA-256 `b1a57cf18a76c0e37511d48ac73b0e6d1371a704ffea962259d9a6f059ff0232`. Validaciones: ZIP íntegro, `zipalign -c 4`, `apksigner verify` (v2), `aapt` package/version/API/ABI y flags de Analytics/Ad-ID; IL2CPP metadata contiene `DrawHubLayeredEnvironment`. Android Debug firmado, no es firma Play Store.

Incluye las modificaciones locales construidas en esta compilación, entre ellas refuerzo ambiental×3, capas ambientales, veredas Ferro/Los Redondos, corrección de espera de parrilleros, 380 s de Camioneros y apertura de Los Redondos alineada con Camioneros. Pruebas de workers: 5/5 EditMode + 1/1 PlayMode PASS; la captura de cocina es proyección aislada, no Game View completa. APK instalada con `adb install -r` en Motorola Edge 60 Fusion (`ZY22MBNWRB`) el 2026-10-31 a las 19:33 (-03); Package Manager confirma `versionCode=83`, `versionName=0.2.81`, y `firstInstallTime=2026-10-03 18:49:24` preservado. No se desinstaló, borraron datos ni inició el juego. Android gameplay/performance y visual de veredas en dispositivo **NOT_RUN**. El bono temporal Development +30 tickets permanece; retirar antes de distribuir un release. Git push no solicitado.

---

# Entrega Android — 2026-10-31: Independiente inicia con $20, 0.2.80/code82 instalado

Se actualizó el APK Development IL2CPP/ARM64 desde Unity 6000.6.3f1, escena única `Assets/Scenes/Main.unity`, para incluir el saldo inicial de **$20** de Independiente (LevelIndex4). Build job `build-7ea0800315`: **Succeeded, 95.84 s, 0 errores/5 advertencias**; Player Settings se mantienen en `0.2.80`/code`82`, package `com.haychoriypaty.game`, min API26,target36,ARM64.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.80-code82-independiente-20-20261031.apk`, **837,495,495 bytes**, SHA-256 `79afc92b53963871d1dc90fb6c8e0518db980cf89fa4b81dd15cfabc48e5c5c7`. **PASS** `aapt` package/version/code, `zipalign -c -v 4`, and installation as an in-place update. Direct `apksigner verify` **NOT_RUN** because no Java runtime is available to the shell; Package Manager accepted the update from code81, confirming compatible signing identity.

Installed with `adb install -r` on Motorola Edge 60 Fusion (`ZY22MBNWRB`) at **2026-10-31 01:22:56**. PackageManager confirms versionCode82/versionName0.2.80 and preserves `firstInstallTime=2026-10-03 18:49:24`; no uninstall/data clear. The app was **not launched**; Android gameplay smoke test **NOT_RUN**. This Development APK retains the temporary +30 ticket QA bonus; remove it before release distribution. Git was not requested.

Focused Unity EditMode regression `AdjustedOpeningBalanceAppliesOnSelectionAdvanceStartAndRetry(4,20)` passed **1/1**. A broader seven-test selection included stale unrelated expectations (San Lorenzo duration/market stock and retry-fixture assumptions); these were not changed as part of this balance request.

---

# Entrega Android — 2026-10-30: ambiente por capas, roster Los Redondos, 0.2.80/code82

APK Development IL2CPP/ARM64 generada desde Unity6000.6.3f1 en el checkout activo, escena única explícita `Assets/Scenes/Main.unity`. Player Settings avanzaron a versionName `0.2.80`, AndroidBundleVersionCode `82` para permitir actualizar el0.2.79 anterior sin eliminar datos; package `com.haychoriypaty.game`, min API26,target36,ARM64. Build job `build-bf7cdbf1ed`: **Succeeded,393.844899s,0 errores/6advertencias**.

Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.80-code82-layered-environment-20261030.apk`, **396,681,910 bytes**, SHA-256 `9c7e4d01ead82d04f6f6915b866a1df14b9fdf8b6e119f695ea9bbf248527b4a`. **PASS** ZIP íntegro, `zipalign -c -v 4`, firma APK Signature Scheme v2, Package/Name/Code/ABI verificados. IL2CPP metadata contiene `DrawHubLayeredEnvironment`, `CreateBirdSilhouette` y `Los Redondos / Tandil`. `aapt` confirma Analytics Firebase desactivado (`firebase_analytics_collection_deactivated=true`) y colección Ad-ID deshabilitada (`google_analytics_adid_collection_enabled=false`); permission AD_ID permanece en merged manifest por dependencia. Android Debug firmado (no Play Store release). Development APK mantiene bono temporal +30 tickets, retirar antes de distribución release.

Incluye las capas ambientales validadas independientemente con capturas full Game View1920/2400 y las demás modificaciones locales presentes al construir, entre ellas partida inicial de Los Redondos. Unity:7/7EditMode+1/1PlayMode focalizados PASS para el hub; sin añadir APK/device checks. **APK no instalada**, no se lanzó juego ni se borraron datos; Android gameplay/rendimiento NOT_RUN. Sin Git push.

---

# Entrega Android — 2026-10-30: corrección visual del ticket Chulengo, 0.2.79/code81

APK Development IL2CPP/ARM64 generada desde el Editor activo Unity 6000.6.3f1 del checkout vigente, con `Assets/Scenes/Main.unity` como única escena explícita. Build job `build-1523f7f8fa`: **Succeeded en 322,13 s; 0 errores / 6 advertencias**. Se conservaron Player Settings en **0.2.79/code81** (`runInBackground: 1` sigue siendo una preferencia local ajena).

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.79-code81-ticket-corrected-20261030.apk`, **391.562.922 bytes**, SHA-256 `a71fbf7fef51b4e473d073dd7e68e5c33d348442ba30622cde1fc3a5449ea31c`. Package `com.haychoriypaty.game`, versionName `0.2.79`, versionCode `81`, min API 26/target 36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK Signature Scheme v2 y metadata; `global-metadata.dat` contiene `DrawChulengoTicketBadge`, `CreateChulengoTicketTexture` y el rótulo `+1 TICKET`. Firebase Analytics y Google ad-ID siguen desactivados en el manifiesto. Firma Android Debug; no es una versión firmada para Play Store.

Validación visual previa del mismo código: EditMode **4/4 PASS** y PlayMode **1/1 PASS**, con captura full Game View 1080×1920 revisada. La APK Development conserva el bono temporal de **+30 tickets** para pruebas, fuera del Editor; retirarlo antes de preparar una distribución release. **Instalación posterior solicitada:** Motorola Edge 60 Fusion (`ZY22MBNWRB`), `adb install -r` **Success** el 2026-10-30 a las 17:36:35. PackageManager confirma 0.2.79/code81 y conserva `firstInstallTime=2026-10-03 18:49:24`; no se desinstaló ni se borraron datos. La app no se abrió; QA de gameplay/visual Android **NOT_RUN**. Sin commit ni push.

---

# Entrega Android — 2026-10-30: Camioneros y últimos cambios, 0.2.79/code81

APK Development IL2CPP/ARM64 compilada desde el Editor Unity 6000.6.3f1 del checkout activo, con `Assets/Scenes/Main.unity` como única escena explícita. Build job `build-0238554307`: **Succeeded en 325,93 s; 0 errores / 5 advertencias**. Player Settings avanzaron de 0.2.78/code80 a **0.2.79/code81**; se preservó la preferencia local ajena `runInBackground: 1`.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.79-code81-camioneros-20261030.apk`, **391.562.650 bytes**, SHA-256 `d91ddf34a9ea37dc553d9705a04d7e5b655aa42e92d7f642aead48d4c4ec328d`. Package `com.haychoriypaty.game`, versionName `0.2.79`, versionCode `81`, min API 26/target 36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, APK Signature Scheme v2 y metadata de paquete/versión/ABI; `global-metadata.dat` contiene marcadores de Camioneros, ambientación del barrio y canje de tickets. El manifiesto conserva Firebase Analytics desactivado y la recolección de Google ad-ID deshabilitada. Firma Android Debug; no es firma para Play Store.

Los cambios de Camioneros (360 s y Parrillero normal + Mozo + Cocacolero gratis) tenían **4/4** comprobaciones Unity focalizadas PASS antes de esta compilación. La APK incluye el estado actual del checkout. **Instalada como actualización** en el Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r` el 2026-10-30 a las 15:11:19; PackageManager confirma versionCode81/versionName0.2.79 y `firstInstallTime=2026-10-03 18:49:24`, sin desinstalar ni limpiar datos. No se abrió la app ni se hizo smoke test/gameplay; Firebase real y validación funcional Android **NOT_RUN**. No hubo commit/push.

---

# Entrega Android — 2026-10-30: refuerzo de animaciones ambientales, 0.2.78/code80

APK nueva Development IL2CPP/ARM64, `Assets/Scenes/Main.unity` solamente, Unity 6000.6.3f1 desde el Editor activo. Build job `build-092b508973`: **Succeeded, 301,66 s, 0 errores / 6 advertencias**. Player Settings avanzan a `0.2.78/code80`, preservando el cambio local ajeno `runInBackground: 1`.

Artefacto ignorado por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.78-code80-hub-ambient-20261030.apk`, **391.562.418 bytes**, SHA-256 `efe84a44b4c4209fc620e508ea823e7aab4191ef3c498cd5cda97867bd7534d0`. Package `com.haychoriypaty.game`, min API 26/target 36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 y metadata version/package/ABI; `global-metadata.dat` incluye `DrawHubAmbientEffects`, `HubAmbientOverlay`, `DrawLeaves`, `DrawSmoke` y `DrawEmbers`. Certificado Android Debug, no es firma para Play Store.

Validación Unity: anclas/hotspots **1/1 EditMode PASS**; captura de efectos **1/1 PlayMode PASS** y permanencia estática de personajes **1/1 PlayMode PASS**. Capturas full Game View inicial/ciclo y personajes estáticos, 1080×1920, revisadas en `/var/folders/bf/q6_2cmvn6ls9pc5h5g7thj8r0000gn/T/hcyp-street-hub-view-tests/`. **No instalada**; no hubo comprobación Android física/rendimiento, ni commit/push.

---

# Entrega Android — 2026-10-30: visibilidad de animaciones del barrio, 0.2.77/code79

APK Development IL2CPP/ARM64, escena `Assets/Scenes/Main.unity`, Unity 6000.6.3f1; build job `build-852709f291` desde Editor activo con working tree corregido. BuildPipeline **Succeeded en 66,26 s; 0 errores / 5 advertencias**. Player Settings siguen en `0.2.77/code79`; no se subió `versionCode`.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.77-code79-hub-visible-20261030.apk`: **425.727.167 bytes**, SHA-256 `615dad2c275ddf6ccee792db7d811155c1f6dd0b8fa91a199911ebd8cf90cbda`. Package `com.haychoriypaty.game`, versionName `0.2.77`, versionCode `79`, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 y metadata package/version/ABI; metadata IL2CPP incluye el renderer de personajes y su raíz de recursos. Debug-signed, no Play Store.

Unity 6000.6.3f1: `DefaultGesturesBecomeVisibleDuringAShortHubVisit` **1/1 EditMode PASS**; `NeighborhoodCharactersAnimateDuringAShortHubVisit` **1/1 PlayMode PASS** con captura inicial y al cumplir 6,5 s, y `SellerWaveCutoutRendersAndRestoresInTheFullHubGameView` **1/1 PlayMode PASS**. Capturas revisadas a 1080×1920 en `Path.GetTempPath()/hcyp-street-hub-view-tests/`. Un re-run de los ocho tests de comportamiento terminó con desconexión del plugin y sin conteos (`unknown`); no se cuenta como validado.

Instalación de este APK **NOT_RUN**: después del build, `adb devices -l` no encontró `ZY22MBNWRB` y `adb install -r` devolvió `device not found`. La build anterior quedó instalada como actualización a las 12:03 y sus datos no se limpiaron; no se ha instalado esta corrección ni hecho QA Android. Sin commit/push.

---

# Entrega Android — 2026-10-30: señal de espera del Mozo, 0.2.77/code79

APK Development IL2CPP/ARM64, escena `Assets/Scenes/Main.unity`, Unity 6000.6.3f1. Compilada desde el Editor activo en `/Users/celestino/HayChoriYPaty`, branch `codex/street-automation`, HEAD `688af0b` más el working tree cargado. BuildPipeline **Succeeded en 330,33 s; 0 errores / 6 advertencias**. Se usó una ruta de salida nueva; Player Settings quedaron en `0.2.77/code79`.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.77-code79-mozo-angry-20261030.apk`: **425.727.167 bytes**, SHA-256 `e47483383828e5326f182d595f7e7717c3e1fe06a5048427070bd5a6e42b8a36`. Package `com.haychoriypaty.game`, versionName `0.2.77`, versionCode `79`, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 y metadatos de paquete/versión/ABI. Los metadatos IL2CPP incluyen `MozoEmptySandwichAngryCue`, `Worker_Mozo_EmptySandwich_AngryCue` y `Worker_Mozo_EmptySandwich_AngryCue_Sprite`. Firma Android Debug, no Play Store.

La repetición de `MozoShowsAngryCueAtTheWaitPostOnlyWhenNoSandwichIsReady` no produjo resultado: Unity MCP se desconectó mientras aguardaba `command_result`; para esta build se registra **NOT_RUN**. La prueba focalizada previa sigue documentada PASS 1/1 el 2026-10-29 en el contrato de Mozos. **Instalación posterior PASS** el 2026-10-30 a las 12:03 en Motorola Edge 60 Fusion (`ZY22MBNWRB`) mediante `adb install -r`: PackageManager confirma 0.2.77/code79, conserva `firstInstallTime=2026-10-03 18:49:24` y actualiza `lastUpdateTime=2026-10-30 12:03:04`; no se borraron datos. No se abrió el juego ni se hizo QA visual/gameplay físico. El APK fue construido desde HEAD `688af0b`, que ya incluye `DrawHubCharacterAnimations` y los assets de barrio; su metadata IL2CPP contiene `DrawHubCharacterAnimations` y `StreetHubCharacters/`. No hubo commit/push. Tras el reporte del usuario, el código local se ajustó para reducir las pausas y aumentar el movimiento; esa corrección aún no fue probada ni incluida en otra APK.

---

# Entrega Android — 2026-10-29: River y Boca configuración U, 0.2.77/code79

APK Development IL2CPP/ARM64, escena `Assets/Scenes/Main.unity`, Unity 6000.6.3f1. BuildPipeline **Succeeded en 486,84 s; 0 errores / 5 advertencias**. Se compiló un snapshot aislado del working tree activo (base `9db076a`), con `ProjectSettings.asset` y `GvhProjectSettings.xml` restaurados desde HEAD para excluir `runInBackground` y Analytics locales; se excluyeron las escenas temporales `Assets/InitTestScene*.unity`. El Editor interactivo quedó abierto en el checkout activo, pero Unity MCP no detectó sesión; por eso se usó el snapshot en batch. **Tests: NOT_RUN.** Instalación **PASS** en Motorola Edge 60 Fusion (`ZY22MBNWRB`) con `adb install -r`; PackageManager confirma 0.2.77/code79 y `firstInstallTime` conservado (`2026-10-03 18:49:24`), sin borrar datos. No se lanzó la app; gameplay smoke **NOT_RUN**.

APK `Builds/Android/HayChoriYPaty-0.2.77-code79-river-boca-U.apk`: **388.421.132 bytes**, SHA-256 `09eb33faf6a35bc5a271efc8503569b2ec13715c8917deb464bfaa194cf2d7e3`. Package `com.haychoriypaty.game`, versionName `0.2.77`, versionCode `79`, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 y metadata package/version/ABI. Firebase Analytics desactivado en el snapshot; firma Android Debug, no Play Store. Provenance junto al APK; ambos ignorados por Git. Sin cambios de código ni commit en esta entrega.

---

# Entrega Android — 2026-10-28: configuración J de San Lorenzo, 0.2.77/code79

APK Development IL2CPP/ARM64 generada con Unity 6000.6.3f1 desde el checkout activo, escena Main únicamente, con la configuración J de San Lorenzo ya adoptada (345s, dos Parrilleros normales y un Mozo inicial gratuito, $250, sin Premium). BuildPipeline: **Succeeded en 391,42 s; 0 errores / 6 advertencias**. No se ejecutó la suite en esta compilación; la validación focalizada de la adopción J ya había pasado 122/122 EditMode y revisión independiente 6/6.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.77-code79-sanlorenzo-J.apk`: **388.432.468 bytes**, SHA-256 `aeea071fcbc676e00e9770a7f269b149ffcf40d00cb5617d7162c220a3823c38`. Package `com.haychoriypaty.game`, versionName `0.2.77`, versionCode `79`, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP, `zipalign -c -v 4`, APK Signature Scheme v2 y metadata verificados; Analytics desactivado y ad-ID collection deshabilitada en el manifiesto. Firma Android Debug, no Play Store. Instalada como actualización en Motorola Edge 60 Fusion (ZY22MBNWRB) con adb install -r el 2026-10-28. PackageManager conserva firstInstallTime 2026-10-03 18:49:24; no se desinstaló ni borraron datos. No se abrió ni se hizo gameplay smoke. Sin commit/push.

---

# Entrega Android — 2026-10-27: APK del working tree actual 0.2.77/code79

Se generó una Development Android APK Main-only con Unity 6000.6.3f1, IL2CPP/ARM64, desde una copia aislada del working tree actual de codex/street-automation (commit base cde6c8930b545f3b6b96c7cbe13f4bf58a09b422, incluyendo los cambios locales de código y assets presentes al iniciar la compilación). La copia dejó fuera Library, builds/logs anteriores, capturas, recovery y escenas temporales de pruebas; ProjectSettings.asset y GvhProjectSettings.xml se restauraron desde HEAD para no incluir las preferencias locales (runInBackground y Firebase Analytics). No se modificó el checkout activo ni el APK anterior.

Unity BuildPipeline: **Succeeded en 1023,92 s; 0 errores / 6 advertencias**. Las advertencias son de análisis del código actual (UAC0005, CS0162 y cuatro UAC0009); una advertencia obsoleta del helper temporal del build no forma parte del BuildReport. La suite no se ejecutó en esta compilación; las pruebas focalizadas del agarre Coca/cerveza habían pasado previamente 2/2 EditMode y 1/1 PlayMode. Esta entrega no repitió esas pruebas.

APK Builds/Android/HayChoriYPaty-0.2.77-code79-current-tree.apk: **388.406.228 bytes**, SHA-256 **81f92dba6e78b10142f1d97856cee7625786c881627ab0a99084439b2551dc00**. Paquete com.haychoriypaty.game, versionName 0.2.77, versionCode 79, min API26/target36, ABI arm64-v8a. **PASS:** ZIP íntegro, zipalign -c -v 4, firma APK v2 y metadatos de paquete/versión/ABI; Firebase Analytics y recolección del Google ad-ID están desactivadas en el manifiesto. Firma Android Debug, no válida para Play Store. El APK anterior HayChoriYPaty-0.2.77-Firebase.apk no se reemplazó. **Instalación en dispositivo PASS:** instalada como actualización en Motorola Edge 60 Fusion mediante adb install -r; firstInstallTime se conservó (2026-10-03 18:49:24) y no se borraron datos. No se abrió ni se hizo prueba de gameplay en esta instalación; no hubo commit ni push. El APK y su provenance/logs están en Builds/Android/ (ignorado por Git).

---

# Entrega Android — 2026-10-27: balance San Lorenzo 0.2.77/code79

APK Development IL2CPP/ARM64, escena `Assets/Scenes/Main.unity`, construida desde el commit limpio `18d97b6` en una copia aislada; el Editor del checkout original permaneció abierto e intacto, y los cambios locales ajenos (incluido `runInBackground: 1`) no se incluyeron. Unity 6000.6.3f1 BuildPipeline: **Succeeded, 0 errores / 5 advertencias** (18m 1.9s de BuildReport). El primer `Unity build --execute-method FirebaseAndroidBuildLauncher.Queue` solo dejó el estado `scheduled` y no produjo APK aunque el CLI devolvió éxito; se verificó la ausencia del archivo y se completó con una entrada temporal sincrónica que esperó el BuildPipeline real. La entrada temporal no forma parte del repositorio.

APK `/Users/celestino/HayChoriYPaty/Builds/Android/HayChoriYPaty-0.2.77-Firebase.apk`: **387.369.019 bytes**, SHA-256 `5a27b7225b3a185bd5ddcdbc8dedc42a330e76577f326b2af19a71c05efa1321`. Package `com.haychoriypaty.game`, `versionName=0.2.77`, `versionCode=79`, min API26/target36, ABI `arm64-v8a`. `aapt` metadata, ZIP integrity, `zipalign -c -v 4`, APK Signature Scheme v2 y metadatos Android de Firebase Analytics/ad-ID verificados. Firma Android Debug; no es release firmado para Play Store. El APK y su recibo provenance están en `Builds/Android/` (ignorado por Git, no versionados). **No se instaló ni se probó en dispositivo.** La suite automatizada y las cinco partidas reales de San Lorenzo no se ejecutaron en esta compilación; las pruebas enfocadas previas fueron 14/14 EditMode, pero las cinco partidas PlayMode siguen BLOCKED/NOT_RUN por falta de checkpoint auténtico que desbloquee el nivel.

---

# Entrega Android — 2026-10-27: alineación de portada 0.2.76/code78

Se corrigió el espacio de coordenadas de la portada: el camino temprano de `StreetView.OnGUI` dibujaba la presentación antes de aplicar el mismo viewport lógico/safe-area del hub, por lo que logo, frases y barra podían quedar fuera de su posición en pantallas altas. Ahora la portada usa el viewport de UI compartido y dibuja el fondo en coordenadas de pantalla. Evidencia visual previa en Game View real 1080×1920: `intro-settled-playmode-1080x1920.png` y `intro-finale-playmode-1080x1920.png` dentro de `/private/tmp/hcyp-splash-fixed-20261027/captures/`.

**Pruebas PlayMode focalizadas:** `StartupPresentationAndHubRenderBeforeFirebaseActivatesThePlayer` PASS (1/1); `AutomaticIntroThenHubPointerDestinationsAndBack` PASS (1/1). No se ejecutó la suite Unity completa.

**APK:** Unity `6000.6.3f1`, escena `Assets/Scenes/Main.unity`, Development IL2CPP/ARM64, BuildPipeline **Succeeded**, 0 errores / 5 advertencias. `/private/tmp/hcyp-splash-fix-0.2.76-code78/HayChoriYPaty-0.2.76-code78.apk`, 387.369.899 bytes; package `com.haychoriypaty.game`, `versionName=0.2.76`, `versionCode=78`, min API26/target36, ABI `arm64-v8a`. ZIP íntegro, `zipalign -c -v 4` y firma APK v2 verificados; SHA-256 `1802d95ae1a792b7aa2f60d22ca092d9d4090832e27bc892c247eb339b819953`. Firma Android Debug, no Play Store. Esta build usó el valor local preexistente `runInBackground: 1`; se preservó fuera del commit y el artefacto no se instaló en AVD ni teléfono en esta entrega. El smoke AVD documentado abajo corresponde exclusivamente a 0.2.75/code77.

---

# Entrega Android — 2026-10-27: acceso desde el hub y gate de inicio 0.2.75/code77

Se retiró la portada Firebase duplicada sin desactivar Firebase: la presentación con logo, tres frases y barra compacta precede al hub mientras se resuelve el perfil. CUENTA se abre desde el avatar/engranaje del hub y JUGAR ofrece ese panel si el perfil aún no está listo; el login completado retorna al hub y requiere pulsar JUGAR para entrar al selector. El juego sigue bloqueado hasta una sesión válida. El tutorial del primer nivel conserva sus cuatro pasos, y los otros niveles siguen su flujo de selector/Mercado/preparación.

**Pruebas Unity focalizadas (PlayMode, con inicialización Firebase de prueba aislada):** `StartupPresentationAutoTransitionsToHubThenJugarStartsFirstLevel` PASS; `JugarRequiresAccountThenReturnsToHubBeforeOpeningSelector` PASS; `EveryUnlockedLevelStartsAfterStockPreparation` PASS (inicio real del round gate en los 11 niveles con stock preparado); `EveryLevelLoadStartRetryAndSelectionUseFreshAttemptBaseline` PASS (niveles 1–5); `NewLevelWinsPersistUnlocksAndFinalLevelHasNoNextEntry` PASS (niveles 6–11 y avance tras cobrar Chulengo); `EveryLevelReadyHasNoPriceTargetAndJugarStartsRound` PASS; `FirstLevelTutorialExplainsHudAndStartsOnFinalSiguiente` PASS. Se corrigió el fixture de progresión: antes reflejaba un `Load()` inexistente y trataba de abandonar una victoria sin cobrar Chulengo; solo se actualizó el test, no las mecánicas. La prueba específica de render previo a Firebase no se ejecutó en batchmode porque requiere GameView con resolución y éste no existe en batchmode; la inspección AVD sí cubrió las pantallas visibles.

**AVD Pixel 7a/API36, 1080×2400:** APK instalada como actualización con `adb install -r`; no se borraron datos y no se tocó teléfono físico. Inspección visual real: aparece la portada (logo, frase y barra compacta), luego el hub sin portada Firebase; al pulsar JUGAR se ve CUENTA con “Iniciá sesión con Google para jugar y guardar tu progreso”, Google y VOLVER; el avatar/engranaje también abre CUENTA. Carga completa de recursos registrada en **99,03 s** desde que comenzó el loader. No se inició sesión OAuth ni una partida real en el AVD, de modo que eso sigue sin validar. Logcat sin crash/ANR ni excepciones Unity observadas; el log de `AssetPackManager` ausente es un warning de integración y no impidió el render.

APK Development IL2CPP/ARM64 Main-only `/private/tmp/hcyp-startup-auth-20261027/HayChoriYPaty-0.2.75-code77.apk`: BuildPipeline **Succeeded**, 0 errores / 11 advertencias; ZIP íntegro, package `com.haychoriypaty.game`, `versionName=0.2.75`, `versionCode=77`, `zipalign` y firma Android verificados. Tamaño **387.369.399 bytes**; SHA-256 `448e363c57f8ac682980c7e12e27ad5da5578acadf5227ecbe0548ec795c536c`. Firma Android Debug; no es una build para Play Store. Capturas y recibos locales en `/private/tmp/hcyp-startup-auth-20261027/`. Sin commit/push ni instalación en el teléfono.

---

# Entrega Android — 2026-10-26: corrección de arranque oscuro 0.2.74/code76

Se corrigió el inicio que dejaba la pantalla gris/negra. La evidencia del 0.2.73 mostraba la actividad Unity viva, sin crash/ANR del juego, mientras la carga síncrona del catálogo de arte detenía el primer contenido visible. En `StreetView.OnEnable` se cargaban sincrónicamente alrededor de 65 texturas/sprites, se generaban variantes y texturas de interfaz antes de presentar la pantalla. El aviso de Firebase `AssetPackManager` (`ClassNotFoundException`) aparece también en el nuevo arranque pero es no fatal: Unity continúa.

`StreetView` ahora cede el primer frame y solicita los recursos mediante `Resources.LoadAsync`, prioriza la portada/logo y muestra el inicio/login con progreso mientras completa el resto del catálogo y genera las variantes a lo largo de frames. No se modificaron autenticación, partida guardada, economía ni contenido del juego. Player Settings activo: **0.2.74/code76**; se conserva el cambio local preexistente `runInBackground: 1`.

**Validación:** prueba focalizada `StreetPointerTests.IntroUsesSelectedIntegratedCoverWithoutDuplicateParrillero` **1/1 PASS**; `git diff --check` PASS. La suite amplia `StreetPointerTests` dio **36 PASS / 7 FAIL / 4 skipped**; no se considera suite aprobada: entre los fallos hay tests que consultan campos/constantes inexistentes en el runtime actual y un `WaitForEndOfFrame` no soportado por batchmode, junto a fixtures con expectativas viejas. XML/logs en `/private/tmp/hcyp-blank-startup-fix-20261026/`.

APK Development IL2CPP/ARM64 `/private/tmp/hcyp-blank-startup-fix-20261026/HayChoriYPaty-0.2.74-code76.apk`, Unity 6000.6.3f1; BuildPipeline **Succeeded**, 0 errores. Paquete `com.haychoriypaty.game`, min API26/target36. ZIP, metadata, `zipalign` y firma Android v2 verificados; firma de debug, no de Play Store. Tamaño 387.288.144 bytes; SHA-256 `c8a853b2c8710d160d52d0549ddd4d37fbad7ce08b45c230abe64b1eb0f1d398`.

**Smoke Android:** instalado con `adb install -r` en AVD Pixel 7a/API36 y luego en el Motorola Edge 60 Fusion (`ZY22MBNWRB`), sin desinstalar ni borrar datos. En el Motorola, PackageManager reporta `versionCode=76`, la actividad Unity queda al frente y el proceso sigue vivo; captura real 1220×2712 muestra el hub, no una pantalla oscura. En logcat: portada lista 1,10 s y catálogo completo 7,00 s desde el inicio del loader; no hubo `FATAL EXCEPTION` ni ANR del juego en los últimos 3000 mensajes revisados. Evidencia física: `/private/tmp/hcyp-motorola-0.2.74-launch.png` (fecha 2026-10-03 18:49:24 en `firstInstallTime` tras la actualización). En AVD, portada/login visible alrededor de 40 s y recursos completos alrededor de 101 s; captura a ~12 s oscura antes del primer cuadro Unity completo. No se probó una nueva autenticación ni partida/interacciones en el teléfono. La verificación visual de arranque en Motorola **PASS**; no equivale a QA completa de juego/safe-area. No commit/push.

---

# Entrega Android — 2026-10-26: ensayo Mozo gratis en Racing 0.2.73/code75

APK de Development IL2CPP/ARM64 generada con Unity **6000.6.3f1**, escena `Assets/Scenes/Main.unity` solamente, desde el commit de la prueba Racing más los campos de versión 0.2.73/code75. El Player Settings activo ya refleja esa versión; las preferencias locales `runInBackground`/Firebase/Gvh no forman parte del commit ni se cambiaron para el build. BuildPipeline: **Succeeded, 21,70 s (caché caliente), 0 errores / 1 advertencia**.

APK `/private/tmp/hcyp-release-0.2.73-code75/HayChoriYPaty-0.2.73-code75.apk`: **387.440.180 bytes**, SHA-256 `233361b184ef1b8b2ad5eebc6029b3188664be8a0ef553c0f87ff6ec42c7b28b2`. Paquete `com.haychoriypaty.game`, versión **0.2.73/code75**, min API26/target36, `arm64-v8a`. **PASS:** metadata (`aapt`), ZIP, `zipalign -c -v 4`, firma APK v2 y flags de Firebase Analytics/ad-ID desactivados. Android Debug signer `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`; no es firma Play Store. APK y evidencias fuera de Git.

**Regresiones Unity:** `ActiveCookGateStartsAtSixthLevelAndDoesNotChangeEarlierMode`, `RacingFreeMozoKeepsFirstPaidCostAndResetsToOneOnEveryAttempt`, `RacingStartingMozoDeliversARealSandwichWithoutBeingHired`: **3/3 EditMode PASS**. `RacingFirstPaidMozoCardReceivesOneMouseClickAndChargesOnce`: **1/1 PlayMode PASS**. XML/logs en `/private/tmp/hcyp-release-0.2.73-code75/`.

**Smoke Android (AVD Pixel 7a / API36, no teléfono físico conectado):** `adb install -r` **PASS**, actualizó la instalación 0.2.1/code3 y mantuvo su `firstInstallTime` del 2026-10-03; no se limpiaron datos. `UnityPlayerGameActivity` quedó en primer plano, proceso vivo tras más de dos minutos y sin `FATAL EXCEPTION`, señal fatal ni ANR del proceso del juego. **La presentación visual NO pasó:** las capturas de arranque en frío y relanzamiento quedaron en una pantalla uniforme oscura, sin portada ni interfaz. Hubo ANR de System UI/GMS durante el arranque frío del emulador antes de iniciar el juego; no se registró ANR del juego. Por eso el inicio visible queda **FAIL en este AVD / NOT_VERIFIED en dispositivo físico**; no afirmar que la APK ya abre correctamente en el teléfono. Capturas y logcat: `/private/tmp/hcyp-release-0.2.73-code75/{first-launch.png,warm-launch.png,first-launch-logcat.txt,second-launch-logcat.txt,app-full-logcat.txt}`. No se cambió ninguna lógica de juego para perseguir este resultado.

---

# Entrega Android — 2026-10-26: splash con tres frases y corrección Coca 0.2.72/code74

APK generada desde el código intencional vigente del checkout (base `2f9a7fa` más los cambios seleccionados), en copia Unity aislada, con **Unity 6000.6.3f1**, escena `Assets/Scenes/Main.unity` únicamente, Android **Development IL2CPP/ARM64**. Incluye el nuevo arranque con logo/brillos, barra compacta y tres frases; la corrección lineal del baseline Coca se aplica solo dentro de los últimos/primeros 48 puntos de ruta. Se excluyeron Tests, auditorías, capturas/recovery, preferencias locales Firebase/Gvh, `TimeManager`/`runInBackground` y churn de formato `.meta`. Player Settings del checkout: **0.2.72/code74**.

BuildPipeline: **Succeeded, 511,04 s, 0 errores / 1 advertencia** (clang `-Wunused-command-line-argument`). APK `/private/tmp/hcyp-release-0.2.72-code74/HayChoriYPaty-0.2.72-code74.apk`, **387.366.977 bytes**, SHA-256 `e8d190663ccf6c3164fb04701767fe11ad60d25547f58b7c0a7dabee0954a103`. Paquete `com.haychoriypaty.game`, versión **0.2.72/code74**, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma APK v2 verificada y metadata; Firebase Analytics y recolección de Google ad-ID están desactivadas en el manifiesto. Firma Android Debug (no Play Store); **no instalada**. APK/logs/reportes fuera de Git en `/private/tmp/hcyp-release-0.2.72-code74/`.

**Pruebas focalizadas:** splash EditMode `StartupCoverAndTitleLogoAreReadyForAndroidSplash` **1/1 PASS**; offset Coca EditMode `CocaBarrelBaselineOffsetIsLinearAcrossTheFinalAndFirstFortyEightUnits` **1/1 PASS**. `ChicagoCocacoleroPickupIsFrontalAndGroundedAtBarrel` quedó **BLOCKED**: al intentar la integración PlayMode, Unity `-nographics` terminó con SIGSEGV en URP/Null Device (exit139); no es un resultado PASS. Transición en vivo, captura Game View actualizada, QA físico y suite completa: **NOT_RUN/BLOCKED** según corresponda. Evidencia y logs: `/private/tmp/hcyp-release-0.2.72-code74/`; contrato: [worker animation](worker-animation.md).

---

# Entrega Android — 2026-10-26: selector de niveles y tutorial v2 0.2.71/code73

APK generada desde el working tree vigente en una copia Unity aislada, con `Assets/Scenes/Main.unity` únicamente, Unity **6000.6.3f1**, Android **Development IL2CPP/ARM64**. El build incorpora los cambios intencionales de runtime/arte del checkout, incluidos el selector/tutoría revisados visualmente; excluye preferencias de Firebase/Gvh, `TimeManager`/`runInBackground`, tests, auditorías, capturas, recovery y metadatos `.meta` de formato solamente. Los Player Settings del checkout avanzan a **0.2.71/code73**; se preserva el `runInBackground: 1` local sin publicarlo.

BuildPipeline: **Succeeded, 577,82 s, 0 errores / 4 advertencias** (dos avisos de clang `-Wunused-command-line-argument`). APK `/private/tmp/hcyp-release-0.2.71-code73/HayChoriYPaty-0.2.71-code73.apk`, **385.633.166 bytes**, SHA-256 `b751dabc3ec5f9b0e6abbc4a58bcb85bb59f73a6b7a36fc9bab3cd882d4f20ad`. Paquete `com.haychoriypaty.game`, versión **0.2.71/code73**, min API26/target36, ABI `arm64-v8a`. **PASS:** integridad ZIP, `zipalign -c -v 4`, firma APK v2 y metadata; Analytics y ad-ID desactivados en el manifiesto. Firma Android Debug (no Play Store); **no instalada**. APK/logs/reportes fuera de Git en `/private/tmp/hcyp-release-0.2.71-code73/`.

Validación visual y pruebas focalizadas, con alcance y límites, en [status](../status.md). Capturas full Game View y XML de Test Runner en `/private/tmp/hcyp-visual-preflight-20261026/`. Suite completa, QA físico y otros aspectos: **NOT_RUN**.

---

# Entrega Android — 2026-10-26: borde de contratación 0.2.70/code72

APK generada desde `dee9fd1` más el código/arte local vigente en una copia aislada con Unity **6000.6.3f1**, solo `Assets/Scenes/Main.unity`, Android **Development IL2CPP/ARM64**. Incluye el doble borde blanco de las tarjetas contratables. El proyecto de build conservó la configuración Android; se excluyeron preferencias locales de Firebase/Gvh, `TimeManager`/`runInBackground`, pruebas, auditorías, capturas, recovery y seis `.meta` con cambios solo de formato. La versión del Player Settings activo se actualizó a **0.2.70/code72**. BuildPipeline: **Succeeded, 37,87 s, 0 errores / 1 advertencia** (reutilizó la caché IL2CPP caliente).

APK `/private/tmp/hcyp-release-0.2.70-code72/HayChoriYPaty-0.2.70-code72.apk`: **387.401.677 bytes**, SHA-256 `79665a768733dba6f31647f8de1f3051ef0b35f3216152d15e04fe4809c023c1`. Paquete `com.haychoriypaty.game`, versión **0.2.70/code72**, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c 4`, firma APK v2 Android Debug verificada (no Play Store), metadata/ABI y Firebase Analytics/ad-ID desactivados. No instalada. Build log y JSON: `/private/tmp/hcyp-release-0.2.70-code72/`.

Regresiones focalizadas ya ejecutadas sobre el mismo código: textura EditMode **2/2**; captura interactiva PlayMode **1/1** y contratación/precios/tope **1/1**. Suite Unity completa y QA físico: **NOT_RUN**.

---

# Entrega Android — 2026-10-25: Mercado azul, escudos y ajustes locales 0.2.69/code71

Generada desde el commit base `dee9fd1` más los cambios de código/arte de juego que estaban locales, en proyecto aislado con Unity **6000.6.3f1** y escena **Assets/Scenes/Main.unity** solamente, Android **Development IL2CPP/ARM64**. Incluye el código/arte de juego presente en el checkout al momento del pedido (incluido el mercado azul, sándwiches ilimitados de Vélez y los siete escudos nuevos); se excluyeron preferencias locales de Editor/Firebase/TimeManager, archivos de auditoría/recovery/capturas/escenas de tests, y metadatos de importación con solo churn de formato. Se reparó el `.meta` del escudo de Ferro preservando su GUID antes de importar/build. BuildPipeline: **Succeeded, 274,77 s, 0 errores / 1 advertencia** (Unity Diagnostics Data recomienda habilitar Debug Symbols).

APK `/private/tmp/hcyp-release-0.2.69-code71/HayChoriYPaty-0.2.69-code71.apk`: **387,086,695 bytes**, SHA-256 `b40fe612c1bdb09c271a3aace0e6ba2614f8481b39d76765c48cdaa0cd85b6f3`. Paquete `com.haychoriypaty.game`, versión **0.2.69/code71**, min API26/target36, ABI `arm64-v8a`. **PASS:** metadata, ZIP íntegro, `zipalign -c -v 4`, firma APK v2 verificada (Android Debug; no Play Store), Firebase Analytics desactivado y Google Analytics ad-ID desactivado. La APK queda fuera de Git y **no fue instalada**.

**Pruebas focalizadas:** Vélez (sándwiches no se consumen, no hay gate de sus ingredientes, solo Vélez obtiene suministro ilimitado) pasó **3/3**; manifiesto/recursos de escudos **1/1**; recortes de escudos opacos **2/2**; tamaño de escudo igual al de All Boys **3/3**; estilo de retratos de especialistas **1/1**; velo oscuro del tutorial en PlayMode **1/1**. Un filtro más amplio de Vélez terminó **13/14**: la única falla es un test de importación antiguo que espera `RGBA32` y recibe `ETC2_RGBA8` para Android; no corresponde a los tres casos de suministro/gating aprobados. Suite completa, captura full-screen/Game View y QA en dispositivo: **NOT_RUN**.

---

# Entrega Android — 2026-10-25: refinamientos de calle 0.2.68/code70

Fuente runtime/arte commit `10d11eb` (`Implement street presentation refinements`), Unity **6000.6.3f1**, copia aislada; escena **Assets/Scenes/Main.unity** solamente, Android **Development IL2CPP/ARM64**. BuildPipeline **Succeeded, 515,998 s, 0 errores / 1 advertencia** (clang `-Wunused-command-line-argument`). Quedaron fuera preferencias locales de Firebase/Editor, auditorías, capturas, recovery y cambios ajenos.

APK `/private/tmp/hcyp-release-0.2.68-code70/HayChoriYPaty-0.2.68-code70.apk`: **386.020.957 bytes**, SHA-256 `7ab33d9bf544996191c56bd9190a7737c9e5687c5c427361a0cc3a04e30f0ddd`. Paquete `com.haychoriypaty.game`, versión **0.2.68/code70**, min API26/target36, ABI `arm64-v8a`. **PASS:** metadata, integridad ZIP, `zipalign -c -v 4`, firma v2 verificada con Android Debug; no es firma Play Store. El manifiesto conserva `firebase_analytics_collection_deactivated=true` y `google_analytics_adid_collection_enabled=false`. APK fuera de Git; no instalada.

Pruebas focalizadas EditMode en el proyecto aislado: balance de apertura (4 casos, incluido Nivel 2 con 10 monedas), aguja Chulengo (1), recorte/escudo Racing (1), HUD/contadores (1), footer responsive (12): **19/19 PASS**. El fixture Ready se corrigió para medir las tarjetas de su propio layout con el selector. El PlayMode de proyección de trabajadores no terminó: Unity batch `-nographics` salió con código139 durante el render URP de cámara; **NOT_RUN**, no equivale a un fallo funcional ni a un resultado aprobado. Suite completa, captura full-screen del mural y QA físico: **NOT_RUN**.

---

# Entrega Android — 2026-10-25: Nivel 2/3 Cocacolero centrado 0.2.67/code69

APK generada desde una copia aislada del checkout vigente con Unity **6000.6.3f1**, escena **Assets/Scenes/Main.unity** solamente, Android **Development IL2CPP/ARM64**. BuildPipeline: **Succeeded, 549,63 s, 0 errores / 1 advertencia** (clang `-Wunused-command-line-argument`). Incluye los cambios pendientes de runtime/escena/documentación seleccionados para esta entrega; se excluyeron preferencias locales de `ProjectSettings`, metadatos Unity con solo churn de formato y artefactos locales de tests/auditoría/recovery.

APK: `/private/tmp/hcyp-release-0.2.67-code69/HayChoriYPaty-0.2.67-code69.apk`, **384.474.837 bytes**, SHA-256 `486fd390fbb999e701ee64ba1d337bdaa1717177afbbd0f13662008747713bc7`. Paquete `com.haychoriypaty.game`, versión **0.2.67/code69**, min API26/target36, ABI `arm64-v8a`. **PASS:** ZIP íntegro, `zipalign -c -v 4`, firma v2 verificada (Android Debug; no Play Store). Instalación posterior (2026-10-25): `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirma 0.2.67/code69 y `firstInstallTime=2026-10-03 18:49:24` sin cambios. No se desinstaló ni se borraron datos; la app no se lanzó y no hubo QA visual en el teléfono. Tests focalizados antes del build: Cocacolero centrado en niveles2/3 y lanes laterales preservadas en nivel4 **3/3 PASS**; entrega de sandwich desde capas superiores **1/1 PASS**. No equivale a suite Unity completa ni QA visual en dispositivo.

---

# Entrega Android — 2026-10-24: Barrio animado responsive 0.2.66/code68

Se generó la APK solicitada desde una copia aislada del checkout vigente con Unity **6000.6.3f1**, escena **Main solamente**, Android **Development IL2CPP/ARM64**: **Succeeded, 525,22s, 0 errores / 1 warning** (clang `-Wunused-command-line-argument`). Se incluyeron los cambios de runtime, escena y arte que ya estaban pendientes en ese checkout; no se incluyeron `Library`, logs/capturas/recovery/auditorías auxiliares ni las preferencias locales de Firebase Analytics, `runInBackground` y `Time.timeScale`. El `FirebaseAndroidBuildGuard` valida los bindings de scripts/escena antes de completar el build.

APK `/private/tmp/hcyp-barrio-azul-0.2.66-code68/HayChoriYPaty-0.2.66-code68-barrio-animado.apk`, **384.469.137 bytes**, SHA-256 `82d3ef55af80cc095bb35f1be934d8c351cd4cc3dc9604c7540a9ffb731e1307`. Paquete `com.haychoriypaty.game`, versión **0.2.66/code68**, min API26/target36, `arm64-v8a`. **PASS:** metadatos, integridad ZIP, `zipalign -c -v 4`, firma APK v2 y flags Analytics/ad-ID desactivados. Firmada con Android Debug (no Play Store). Instalación: `adb install -r` devolvió **Success** en Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirma versión0.2.66/code68 y `firstInstallTime=2026-10-03 18:49:24` sin cambios. No se lanzó la app ni se limpiaron datos. APK y recibos fuera de Git en `/private/tmp/hcyp-barrio-azul-0.2.66-code68/`.

Validación responsive: EditMode **12/12** tamaños del manifiesto, atravesando niveles1–11 y geometría de juego/Ready/selector; textura footer **1/1**, bottom inset/pennants **1/1**. Unity Game View interactivo (PlayMode, no batch) **1/1**: capturas de pantalla completa reales inspeccionadas en 12 tamaños para Floresta, Independiente y Racing (36 capturas), sin solapamientos ni recortes del footer/banderines. Contact sheets y manifiesto están en `/private/tmp/hcyp-barrio-azul-0.2.66-code68/`. La instalación física se realizó con `adb install -r` sin borrar/desinstalar; PackageManager se verificó, pero no se abrió ni hizo QA visual en teléfono. Sin commit ni push.

---

# Entrega Android — 2026-10-23: insignias 0.2.65/code67

Incluye21insignias de ventas500/2500/5000 para los7productos, con contadores y flags obtenidos persistidos en el snapshotFirebase porUID. Fuente197c3a3,67archivos runtime/escena comparados sin diferencias; trabajo local ajeno excluido/preservado. Se reutiliza evidencia sin cambios:32/32EditMode+1/1PlayMode y captura real1080×1920 con datosQA, ya revisados independientemente. Firebase remoto real: **NOT_RUN**, no confundir transporte snapshot probado localmente con roundtrip autenticado real.

Unity6000.6.3f1, Main-only Development IL2CPP/ARM64, copia aislada con ruta constante para preservar bindings. **Build Succeeded,447,19s,0errores/1warning**. APK `/private/tmp/HayChoriYPaty-0.2.65-code67-insignias.apk`, **354.357.269bytes**, SHA-256 `98ca84f89eeb6e12635c6ad034234e907309642f7b3f9d1172c232e9b11170b0`. Paquete `com.haychoriypaty.game`, min26/target36. ZIP,zipalign,firmaAPKv2 AndroidDebug existente,metadatos,Analytics/ad-IDoff y parser directo de Main **PASS** (StreetGame/View/KitchenRenderer activos y resueltos). Revisión independiente PASS. No es firma releasePlayStore y **no se instaló**; la0.2.64/code66 instalada se conserva. APK/logs fuera de Git, recibos en `/private/tmp/hcyp-sales-badges-0.2.65-code67/`.

---

# Entrega Android — 2026-10-23: hub 0.2.64/code66

Portada automática con barra compacta, hub de partido, Insignias legibles y nivel6 de260s. Fuente runtime/escena del commit7d44f62(65archivos comparados sin diferencias), sin incluir trabajo ajeno de gameplay. Unity6000.6.3f1, copia aislada, Main-only Development IL2CPP/ARM64. **Build Succeeded,257,59s,0errores/1warning**. Pruebas enfocadas finales **20/20EditMode +10/10PlayMode** y capturas reales1080×1920 revisadas independientemente. La corrida amplia previa no está verde:173/184, con una expectativa de import corregida y10fallas ajenas de rutas/plantilla/balance; no se alteró el balance para hacerlas pasar.

APK `/private/tmp/HayChoriYPaty-0.2.64-code66-hub.apk`, **370.871.429bytes**, SHA-256 `0e5b6ad72fa135e6f06d0e74e43c9f6f71c0027d0a9ad27d471596fe7a591fe3`; package `com.haychoriypaty.game`, min26/target36. ZIP,zipalign,firmaAPKv2(debug signer existente),flags Analytics/ad-ID off y parser directo de bindings de Main: **PASS** (StreetGame/StreetView/renderer activos y resueltos). Instalación y GoogleAuth online: **NOT_RUN**. No contiene una clasificación global real. Evidencia en `/private/tmp/hcyp-hub-0.2.64/final/`; ver [home-hub.md](home-hub.md). APK fuera de Git. El usuario autorizó explícitamente el remoto de origin; no se desactivaron controles de seguridad.

---

# Android scene-binding regression — 2026-10-23 (0.2.63/code65 repair)

**Do not reinstall 0.2.61/code63 or 0.2.62/code64.** Their compiled `level0` is byte-identical and contains invalid MonoScript bindings for the five controller components, including active `StreetGame`, `StreetView` and `StreetKitchenRenderer`. The 0.2.62 build logged five missing-script warnings; a successful BuildReport was not sufficient acceptance. This explains the generic login buttons and provides a post-authentication activation failure path; real Google OAuth failure is **not** established without device evidence.

Root cause reproduced in the isolated build copy: `Library/Bee/.../Assembly-CSharp.UnityAdditionalFile.txt` retained the previous snapshot's absolute path. Compiled C# types existed but `MonoScript.GetClass()` was null. Targeted script reimport alone did not help. Regenerating **only the isolated copy's** `Bee`, `ScriptAssemblies`, `ScriptMapper` and `PlayerDataCache` recovered all five classes and scene components without changing any source GUID, scene, account or save. Do not reuse these compiler/player caches across project paths; preserve the live Editor and unrelated local work.

`FirebaseAndroidBuildGuard` now fails Android builds if required script classes do not resolve, if Main contains unresolved components, or if Main does not contain exactly one active game/view/kitchen renderer. Three unique focused EditMode checks passed (two initially, one after fixing its unsaved-scene fixture using a preview scene). No full suite or real-device login/visual claim. Repair APK: `/private/tmp/HayChoriYPaty-0.2.63-code65-login-repair.apk`, **0.2.63/code65**, 345,503,205 bytes, SHA-256 `fc7b3109deffc36f5c6a49261d37e51cc57169462efe3ae7bfa5ae4bc6490958`. Build succeeded in 506.16s, 0 errors/1 BuildReport warning (Diagnostics Data debug symbols); native compiler also emits unused-argument notices. Zero missing-script warnings. Direct APK parsing and independent review confirm Main's three active runtime components have valid class/namespace/assembly, with StreetGame's complete 1,532-byte data and level0=5,056 bytes. Package metadata, ZIP alignment and the unchanged Android Debug signer are verified. Installed with `adb install --no-streaming -r` on Motorola Edge60Fusion ZY22MBNWRB; PackageManager confirms0.2.63/code65 and original firstInstallTime unchanged. Physical full-screen1220×2712 capture `/private/tmp/hcyp-login-repair-device-awake.png` shows session recovery past the auth gate to Racing Mercado with styled buttons. This verifies recovered Google-session entry, not a new-account picker login or online cloud sync (device log reports DNS lookup warnings). No logout/uninstall/data clearing performed.

---

# Current Android delivery — 2026-10-23 (0.2.62/code64, Chulengo + handoff updates)

Generated from an isolated copy with Unity 6000.6.3f1; Main-only Development IL2CPP/ARM64. `BuildPipeline` **Succeeded in 89.67 s; 0 errors / 6 warnings**. The final build includes the current Chulengo parchment extension that covers the legacy green CTA edge. Package `com.haychoriypaty.game`, version **0.2.62/code64**, min API26/target36, ARM64.

APK `/private/tmp/HayChoriYPaty-0.2.62-code64.apk`: **345,505,605 bytes (329.50 MiB)**, SHA-256 `74b9700a5693cf5e228e534adbdf5443842b614eb45f402b1a3b0493bc9271e8`. `aapt` metadata, ZIP integrity, `zipalign -c -v 4`, APK Signature Scheme v2, Firebase Analytics deactivation, and Google Analytics ad-ID disabled were verified. Signer: Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused validation before packaging: **40 EditMode + 4 PlayMode** cases for Chulengo, handoff/Mozo and sandwich-table compaction, plus **12/12 Chulengo EditMode** regressions in the isolated copy. The final parchment-extent adjustment was compiled in the APK build; those tests were not rerun for this packaging pass. No physical-device install/QA was done. Chulengo resemblance ≥95% remains **uncertified**; no complete screenshot comparison was claimed. Development/debug-signed, not Play Store release-signed. The APK remains in `/private/tmp` and is not committed to Git. Build log/report: `/private/tmp/hcyp-apk-release-0.2.62-code64-20261023/`.

---

# Current Android delivery — 2026-10-23 (0.2.61/code63, Chulengo club-colored pennants)

Generated in a copy-on-write isolated project with Unity 6000.6.3f1; build scene `Assets/Scenes/Main.unity` only, Development IL2CPP/ARM64. `BuildPipeline` result **Succeeded, 0 errors / 1 warning, 448.59 s** (Unity Diagnostics Data recommends debug symbols). The APK includes the current Chulengo flag recoloring and popup/layout edits plus the current gameplay checkout; local Editor run-in-background/time-scale and Firebase Analytics settings, generated test scenes, screenshots/recovery data, and balance-audit helpers were omitted from the staging copy. Android metadata: package `com.haychoriypaty.game`, **0.2.61/code63**, min API26/target36, ARM64.

APK `/private/tmp/HayChoriYPaty-0.2.61-code63.apk`: **345,506,161 bytes (329.50 MiB)**, SHA-256 `31e2f830b814dfd7399d8ba821bd4e3be81035a17632b311af9abbc859b938ec`. `aapt` metadata, ZIP integrity, `zipalign -c -v 4`, APK v2 signature, and Firebase Analytics-deactivated / Google Analytics ad-ID-disabled manifest flags passed. Signer: existing Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused Chulengo EditMode checks in the isolated copy: **12/12 passed** after correcting the test's reflection unboxing from boxed `Color` to `Color32`. No full Game View/reference-image similarity review or physical-device QA was run; the requested 95% visual match is **not certified**. Development/debug-signed (not Play Store release-signed), not installed. Build log and test results: `/private/tmp/hcyp-apk-release-0.2.61-code63-20261023/`.

---

# Current Android delivery — 2026-10-22 (0.2.60/code62, Chulengo + Racing $200 Fernetero + table-slot fixes)

Built from an isolated copy with Unity 6000.6.3f1; Main-only Development IL2CPP/ARM64. The live Unity Editor was left untouched. Build **succeeded in 601.17 s; 0 errors / 2 warnings**. Racing Fernetero's first hire is $200; later hires retain the $500/$1,000/$1,800/$2,800 progression. This build includes the revised Chulengo layout, exact customer-column final handoffs, and active-sandwich table-cell release/compaction/reflow.

APK `/private/tmp/HayChoriYPaty-0.2.60-code62.apk`: **345,499,705 bytes (329.49 MiB)**, package `com.haychoriypaty.game`, version **0.2.60/code62**, min API26/target36, ARM64. SHA-256 `5f866d282f501d3a4cb14a1dbfd3e9a3a9e351145d7556a12abc765d7ce756fb`. `aapt` package/version metadata, ZIP integrity, `zipalign -c -v 4`, APK Signature Scheme v2 verification, and the manifest's Firebase Analytics-off / Google Analytics ad-ID-off metadata all passed; signer is the established Android Debug certificate `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused Unity 6000.6.3f1 validation in the isolated copy: **35/35 EditMode + 19/19 PlayMode**. Tests cover table compaction/claims/return, customer-column handoffs and the affected Chulengo, Racing-cost and renderer behavior. No full suite, live Game View/reference similarity score, or physical-device QA was performed; the requested ≥90% Chulengo visual match is still unverified. Development/debug-signed, not Play Store release-signed; not installed. The APK remains a local `/private/tmp` artifact and is not a Git blob. Build log: `/private/tmp/hcyp-apk-release-0.2.60-code62-20261022/build.log`.

---

# Previous Android delivery — 2026-10-21 (0.2.59/code61, Chulengo + Racing Fernetero)

Includes the current Chulengo victory-reward/multiplier UI and Racing Fernetero starting price of $300. Built through the already-open Unity 6000.6.3f1 Editor, Main-only Development IL2CPP/ARM64; the live Editor was left open. Build **succeeded in 408.29 s; 0 errors / 2 warnings** (Diagnostics Data recommends debug symbols; Unity also reported uncompiled post-processing/import changes). Firebase analytics collection is explicitly deactivated in the APK manifest and Google Analytics ad-ID collection is disabled. The local Editor runInBackground/time-scale values were restored afterward.

APK `/private/tmp/HayChoriYPaty-0.2.59-code61.apk`: **344,988,019 bytes (329.01 MiB)**, package `com.haychoriypaty.game`, version **0.2.59/code61**, min API26/target36, ARM64. SHA-256 `391a607817f7a97fa9c20bb6b2bd211c43ee576dbb0b5128787513bd57a83755`. `aapt` metadata, ZIP integrity, `zipalign -c -v 4`, and APK Signature Scheme v2 verification passed; signer is the established Android Debug certificate `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused EditMode validation passed **8/8**: seven Chulengo regressions and Racing Fernetero starting-price/curve. No PlayMode/Game View or physical-device QA was run; APK was not installed. The APK remains a local `/private/tmp` artifact and was not committed.

---

# Previous Android delivery — 2026-10-21 (0.2.58/code60, Chulengo + Racing Premium)

Includes the new post-victory Chulengo claim/multiplier and one free Premium Parrillero on each fresh Racing attempt. Built with Unity 6000.6.3f1 in a warm isolated copy: baseline source commit `70ce8b0` plus the current runtime overlay (`StreetGame.cs`, `StreetMarket.cs`, `StreetSimulation.cs`, `StreetView.cs`, and new `StreetChulengo.cs` + meta), with Android version/name set to0.2.58/code60. The local Firebase Analytics cookie/setting, Editor runInBackground/time-scale values, temporary scenes, screenshots, recovery data, audit tooling and Editor-only tests were excluded. The source overlay is now tracked on `codex/street-automation`; the APK itself remains a local ignored artifact, not a Git blob.

Unity Main-only Development IL2CPP/ARM64 build: **Succeeded in 524.18s; 0 errors / 1 BuildReport warning**. APK **344,979,035 bytes (328.99 MiB)**, package `com.haychoriypaty.game`, version **0.2.58/code60**, min API26/target36, ARM64. SHA-256 `e695784e59eb3de0945616e93249fa79e866efd3fbeacb51dc827a5aebeeb9e9`. `aapt`, ZIP integrity, `zipalign -c -v 4`, and APK Signature Scheme v2 verification passed; signer is the established Android Debug certificate `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

The verified artifact is `/private/tmp/HayChoriYPaty-0.2.58-code60.apk`; full build log: `/private/tmp/hcyp-release-0.2.57-code59-20261020/build-0.2.58.log`. Focused pre-package validation: Chulengo **37/37** unique checks and Racing starter **2/2**. The broader `StreetActiveCooksTests` run had **78/82 passed, 4 failed** in other existing assertions; that suite is not claimed green. Unity compilation/build succeeded. Motorola Edge 60 Fusion install via `adb install -r` returned **Success**; PackageManager verified code60/min26/target36. App was not launched after installation; no device gameplay test. Development/debug-signed, not Play Store release-signed.

---

# Current Android delivery — 2026-10-20 (0.2.57/code59, Mozo LIFO + lossless legacy-art exclusion)

This APK includes the Mozo pickup rule: for active-cook levels, a newly assigned Mozo claims the most recently deposited available sandwich of the requested product. Existing claims remain stable en route; legacy levels and beverages keep FIFO. Source commit: `70ce8b0` (delivery documentation follows in a docs-only commit).

Unity 6000.6.3f1 isolated Development IL2CPP/ARM64 build: **Succeeded in 85.22 s; 0 errors / 1 BuildReport warning**. APK **344,965,727 bytes (328.98 MiB)**, package `com.haychoriypaty.game`, version **0.2.57/code59**, min API26/target36, ARM64. SHA-256 `c406c8bce490fc34430970782e854f3766e25063d08153a7a9c110c7742eadf6`. `aapt` metadata, `unzip -t`, `zipalign -c -v 4`, and APK Signature Scheme v2 verification passed; signer is the established Android Debug certificate `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.57-code59-mozo-lifo-lossless.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.57.apk` and `Builds/Android/HayChoriYPatY-street.apk` are byte-identical. Compared with 0.2.55/code57, the APK is **10,271,000 bytes / 2.89% smaller**. Four unused archived legacy-texture entries are absent; the other **140 mapped Texture2D payloads are byte-identical** and all archived source/meta hashes are unchanged.

The focused Mozo LIFO EditMode job passed **14/14** before packaging (`0272fc59af224c089f88aa616041f48d`); it was not rerun in this packaging turn. The Android build itself compiled successfully. No PlayMode/Game View run, phone installation, or on-device test was performed. The Unity MCP project-info endpoint identified the correct 6000.6.3f1 project, but its editor-state query timed out; the build therefore used a warm, isolated snapshot via Unity CLI without restarting or modifying the live Editor.

Build log `Logs/Acceptance/AndroidBuild-20261020/build-0.2.57.log`; source/verification summary `source-0.2.57.json`. Firebase Analytics, runInBackground, TimeManager preferences, temporary scenes, and audit tools were excluded from the build/commit. Development/debug-signed, not Play Store release-signed.

---

# Previous Android delivery — 2026-10-20 (0.2.56/code58, lossless legacy-art exclusion)

> Esta versión previa no incluía el retiro LIFO del Mozo; el cambio se incorpora en la APK 0.2.57 de arriba.

**Lossless-only policy:** archive four superseded table PNG/meta sources under `Assets/Art/Editor/LegacyKitchen`, preserving original bytes/GUIDs. Keep the prototype resources and all live texture import/compression/mip settings unchanged. Remove only two unused StreetView loads/fields and the uncalled old table draw method; preserve the editor table-builder baseline via its updated archive path. No gameplay, dependency or Firebase changes.

Unity6000.6.3f1 isolated Development IL2CPP/ARM64 build: **Succeeded, 40.48s, 0 errors / 1 BuildReport warning** in the final verification. APK **344,964,983 bytes (328.98 MiB)**, versus355,236,727: **10,271,744 bytes / 2.89% smaller**. Package `com.haychoriypaty.game`, min26/target36,0.2.56/code58. SHA-256 `d7fb4859a44cb7175513e566d5e3fa6d933ebf7622968033ea7347fe3c20a81d`. Metadata,ZIP integrity,alignment and Debug signature verified. Archive `Builds/Android/Archive/HayChoriYPatY-0.2.56-code58-lossless-cleanup.apk`; aliases `HayChoriYPatY-0.2.56.apk` and `HayChoriYPatY-street.apk` (at that delivery).

**Actual artifact equality:** all140retained mapped Texture2D objects are byte-identical to0.2.55; four archived entries absent. All182other PNGs/metas unchanged. Native renderer table/Fernet region1080px wide,rows0–1199 has zero changed color bytes; full frames differ because grill smoke is animated. This is renderer/projection evidence, not complete-match or device performance certification.

Focused Editor6/6 and native renderer PlayMode1/1 passed; separate staging-cleanup matrix/no-op tests recorded in `Audits/LosslessApk-20261020-0256/INFORME.md`. Independent static review checked archive integrity, prefab dependencies and removal-only runtime changes.

The first build incorrectly retained orphan Gradle asset files; the second excluded them but retained10.4MB ZIP holes. Neither was released. Added Editor-only `AndroidLegacyArtStagingCleanup` prebuild hook: delete only known archived-GUID copies in generated Gradle staging and reset only incremental APK packaging caches/outputs when needed. Final warm-cache regression seeded old copies in the isolated staging, then verified hook execution and actual APK reduction. Native caches/source files untouched.

Build log `Logs/Acceptance/AndroidBuild-20261020/build-0.2.56.log`; exact overlay/source and asset hashes in `source-0.2.56.json` beside it. Local Firebase Analytics, runInBackground and TimeManager preferences excluded from build and preserved in the live checkout. No push/install. No phone cold-start/FPS benchmark; do not claim identical wall-time or a globally certified performance pass. The earlier150–200MBtarget required format/resolution tradeoffs and is not claimed with pixel-identical restrictions.
---

# Previous Android delivery — 2026-10-20 (0.2.55/code57, supported stacks and reachable pickups)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built in an isolated snapshot of base `251d236` plus the three current runtime corrections (StreetKitchenLayout, StreetKitchenRenderer, StreetWorkerProjection) and version fields: **Succeeded in 778.39 s; 0 errors / 1 BuildReport warning**. Build log also contains the temporary helper's obsolete API notice and clang unused-argument notices. Local preferences, Firebase Analytics settings, TimeManager, temporary scenes, audit tooling and editor tests were excluded. No push or installation performed.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.55-code57-stack-pickup-fix.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.55.apk` and `Builds/Android/HayChoriYPatY-street.apk`: **355,236,727 bytes (338.78 MiB)**; SHA-256 `f3c0b11bb20dae11ca7ed7ea684e4a0fcf8f81556954ce0a740991ebbb6a8a0f`. Package `com.haychoriypaty.game`, **0.2.55/code57**, min API26/target36, ARM64. `aapt`, `unzip -t`, `zipalign -c 4`, and `apksigner verify --print-certs` passed. Development/debug-signed with unchanged certificate; not Play Store release signing. No physical-device test claimed.

Source overlay hashes and exclusions: `Logs/Acceptance/AndroidBuild-20261020/source-0.2.55.json`; full log `build-0.2.55.log` alongside it. BuildReport total output bytes includes symbols/other build artifacts; the APK size above is measured directly.

Focused validation: final EditMode **7/7 passed** (job `a31295694f4d4039876b74007ba81f40`), native renderer capture **1/1 passed**. Final PlayMode **2/2 passed** (job `98c27dbd63854ef7994653dfa37c9665`): carried-food depth regression and full real255s Racing match. Sales continued after150s; matchLost, not a victory/balance certification. Captures and limitations are recorded in the focused correction entry in `modular-kitchen.md`.

---

# Previous Android delivery — 2026-10-20 (0.2.54/code56, capped sandwich piles)

Source commits `e13f1d0` (feature) and `b5485bb` (Android version) were pushed to `origin/codex/street-automation`. Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built in an isolated snapshot of `b5485bb`: **Succeeded in 473.83 s; 0 errors / 1 warning**. Only the ignored `Library` cache was reused; the live Editor/scene, local Firebase Analytics, `runInBackground`, time-scale, temporary scenes, screenshots and recovery files were excluded.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.54-code56-sandwich-piles.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.54.apk` and `Builds/Android/HayChoriYPatY-street.apk`: **355,235,135 bytes**, SHA-256 `fd87ffa72e0038f7a0d56894c2efd9387d9eebbfa3591b8623bb5ff3cb8e04cb` (all hard-linked, byte-identical). Package `com.haychoriypaty.game`, version **0.2.54/code56**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c -v 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused validation for this release passed **7/7 EditMode + 1/1 PlayMode** (per-product 48-unit reservations/stop-resume, supported/randomized pile layout and renderer capture). Unity MCP initially failed to initialize a combined test job; refresh/retry succeeded and the focused runs passed. Development/debug-signed, not Play Store release-signed. No phone install or on-device gameplay QA. Build log: `/private/tmp/hcyp-release-0.2.54-code56-20261020/build.log`.

---

# Previous Android delivery — 2026-10-20 (0.2.53/code55, patience removal + folding-table presentation)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built from pushed source commit `4e8af36`: **Succeeded in 284.34 s; 0 errors / 1 warning** (temporary build helper uses the obsolete `PlayerSettings.SetScriptingBackend(BuildTargetGroup, ...)` overload). Built in an isolated project snapshot via Unity batch mode; only the ignored `Library` cache was reused, and the live Editor/scene were not touched. Local Firebase Analytics, `runInBackground`, time-scale, temporary scenes, screenshots and recovery files were excluded.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.53-code55-customer-waiting-and-folding-tables.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.53.apk` and `Builds/Android/HayChoriYPatY-street.apk`: **355,234,955 bytes**, SHA-256 `9c4ff8d133a2f48fe05eab73c2424d8926236f035bb1988ab022d645d7fd1f65` (all hard-linked, byte-identical). Package `com.haychoriypaty.game`, version **0.2.53/code55**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c -v 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused implementation validation passed before packaging: patience/queue EditMode **6/6**; table presentation EditMode **8/8**, PlayMode **12/12**. These were not rerun during packaging. Development/debug-signed, not Play Store release-signed. No device install or on-device gameplay QA. Build log: `Logs/Acceptance/AndroidBuild-20261020/build-0.2.53.log`.

---

# Previous Android delivery — 2026-10-20 (0.2.52/code54, continuous active cooking + kitchen visuals)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built from clean isolated commit `b431f90`: **Succeeded in 415.01 s; 0 errors / 1 warning** (clang++ `-x c++` after the last input file has no effect). Used the installed Unity editor in batch mode; the live checkout/editor was not opened or modified. The user-authorized commit includes continuous active cooking for sandwiches 0–3 independent of quotas/Market ingredients, the caballete food-table presentation, and cooking-ring placement/color changes. Local Firebase Analytics, `runInBackground`, time-scale, temporary scenes, screenshots and recovery files were excluded from the build/commit.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.52-code54-active-cooks-tables-ring.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.52.apk` and `Builds/Android/HayChoriYPatY-street.apk`: **351,354,696 bytes**, SHA-256 `6927007f11678787d695981e76e66b23ad5144d839749d4ef8073a847b2f241e` (all hard-linked, byte-identical). Package `com.haychoriypaty.game`, version **0.2.52/code54**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Focused gameplay/presentation validation from the implementation run passed **5/5 EditMode + 1/1 Racing strategy**; not rerun during packaging. Development/debug-signed, not Play Store release-signed. No device installation or gameplay-on-phone QA was requested or performed. Build log: `Logs/Acceptance/AndroidBuild-20261020/build-0.2.52.log`.

---

# Previous Android delivery — 2026-10-20 (0.2.51/code53, active cooks, tables and cooking ring)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from an isolated snapshot of the then-staged `codex/street-automation` source: **Succeeded in 531.43 s; 0 errors / 4 warnings**. The sandboxed attempt could not open Unity Package Manager's local IPC socket; retrying outside the restricted socket sandbox succeeded without touching the active editor or scene. This predecessor artifact is superseded by 0.2.52/code54, which was built from pushed commit `b431f90`.

Archive `Builds/Android/Archive/HayChoriYPatY-0.2.51-code53-active-cooks-tables-ring.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPatY-0.2.51.apk` and `Builds/Android/HayChoriYPatY-street.apk`: **345,921,182 bytes**, SHA-256 `03c716afc5b4db4eb427f31f923b1537d95bb0f4ea6f3e2cab260cf8efd57183` (hard-linked, byte-identical). Package `com.haychoriypaty.game`, version **0.2.51/code53**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Development/debug-signed, not Play Store release-signed. The ring placement had passed 3/3 focused EditMode and 1/1 PlayMode capture tests before that packaging run; no tests were rerun for packaging. No device installation or gameplay-on-phone QA.

---

# Previous Android delivery — 2026-10-19 (0.2.50/code52, kitchen visuals and worker movement)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from pushed commit `df00c91`: **Succeeded; 0 errors / 1 warning** (Unity Diagnostics Data recommends enabling SymbolTable/Full debug symbols). Built through Unity CLI in the isolated cached project because MCP editor-state ping did not answer; the live project was not restarted or modified. Local Firebase Analytics cookie/setting, `runInBackground`, `TimeManager` scale, temporary scenes, screenshots and recovery files were excluded from Git and the clean build.

Archive `Builds/Android/Archive/HayChoriYPaty-0.2.50-code52-kitchen-visuals.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPaty-0.2.50.apk` and `Builds/Android/HayChoriYPaty-street.apk`: **347,626,599 bytes**, SHA-256 `a93608239dd515cd107f52246c8fdfb0660831f7c3c55bdcf19e0a42e55d3f11` (all copies byte-identical). Package `com.haychoriypaty.game`, version **0.2.50/code52**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Development/debug-signed, not Play Store release-signed. Focused visual/layout EditMode 4/4 and PlayMode 11/11 had passed before packaging; no tests were rerun during the build. No device install or post-build gameplay QA. Build log: `Logs/Acceptance/AndroidBuild-20261019/build-0.2.50.log`.

---

# Current Android delivery — 2026-10-19 (0.2.49/code51, grill contact and presentation)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from an isolated copy of commit `2c17fb9`: **Succeeded; 0 errors / 1 warning** (clang `-x c++` after the last input file has no effect). The live checkout/editor was not used for batch mode. The APK contains the pushed source at `codex/street-automation`; local Firebase Analytics, run-in-background and time-scale preferences were excluded by building the clean committed tree.

Archive `Builds/Android/Archive/HayChoriYPaty-0.2.49-code51-grill-contact.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPaty-0.2.49.apk` and `Builds/Android/HayChoriYPaty-street.apk`: **346,733,372 bytes**, SHA-256 `9bc5f44d0933edc268e17c8bf6f1cb62a6a49a19222ae9cceb126b6acf6e46ea`. Package `com.haychoriypaty.game`, version **0.2.49/code51**, min API26/target36, `arm64-v8a`. `aapt` metadata, `unzip -t`, `zipalign -c 4`, and APK Signature Scheme v2 verification passed; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

The APK is Development/debug-signed, not Play Store release-signed. No Unity tests were rerun during packaging; prior focused validations are recorded below. No full Game View review, phone install or on-device QA was performed. Build log: `Logs/Acceptance/AndroidBuild-20261019/build.log`.

---

# Previous Android delivery — 2026-10-18 (0.2.48/code50, direct employee movement)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from an isolated project copy: **Succeeded in 446.11 s; 0 errors / 1 warning** (clang++ unused command-line argument). Unity MCP at 127.0.0.1:8080/mcp was unavailable; inspection found the live Editor on the correct checkout holding its lock, so it was not restarted or used for batch mode. The build ran in an isolated copy. It includes the current worker route/spacing changes and Android-only ETC2 overrides; the user's local Analytics preference was excluded from the build.

APK archive Builds/Android/Archive/HayChoriYPaty-0.2.48-code50-direct-worker-movement.apk; versioned and rolling aliases Builds/Android/HayChoriYPaty-0.2.48.apk and Builds/Android/HayChoriYPaty-street.apk: **348,924,731 bytes**, SHA-256 e06e52d1fb3b433d33ad08834633bd5b02ef82e7e955de8c2f4fff91b3000e29. Package com.haychoriypaty.game, version0.2.48/code50, min API26/target36, arm64-v8a. aapt, unzip -t, zipalign -c -v 4, and apksigner v2 verification passed; signer is the established Android Debug certificate d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e.

Focused direct-movement tests passed 10/10 in the preceding implementation turn; the full StreetActiveCooksTests fixture was 52/54 with the same two safe-wait-point cases already failing before this change. Tests were not rerun for packaging. Development/debug-signed, not Play Store release-signed. No Game View/PlayMode/device visual review or phone installation was performed.

---

# Previous Android delivery — 2026-10-18 (0.2.47/code49, ETC2 texture compression)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build in an isolated copy: **Succeeded in 37.41 s; 0 errors / 1 warning**. The Unity MCP endpoint at `127.0.0.1:8080` was unavailable and the recorded Editor PID was not running; batch mode recovered the build without restarting an Editor or touching the phone. The automatic-compression experiment saved only 1.8%; the final importers use Android-only `ETC2_RGBA8` on all 141 PNGs in `Resources` (87 previously pinned to RGBA32 plus 54 automatic/unset). Source art, other platforms, and gameplay are unchanged. BuildReport Texture2D payload fell from 809.7 to 688.1 MiB.

The Unity-generated APK had a 41.8 MB gap before its ZIP central directory. Rewriting it through `zipalign` and signing it with the established debug key removed the gap and retained a valid aligned APK. Archive `Builds/Android/Archive/HayChoriYPaty-0.2.47-code49-texture-optimized.apk`; versioned `Builds/Android/HayChoriYPaty-0.2.47.apk` and rolling alias `Builds/Android/HayChoriYPaty-street.apk`: **347,748,382 bytes**, SHA-256 `7e63f27a388b01747c27af89264722c812a653612d9a2288d190f6bc0d563303`. This is **74,522,681 bytes (17.65%) smaller** than 0.2.46 (422,271,063 bytes). Package `com.haychoriypaty.game`, version0.2.47/code49, min API26/target36, `arm64-v8a`. `aapt` verified package/version, ZIP integrity passed, `zipalign -c -v 4` passed, and `apksigner` verified APK Signature Scheme v2 with Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Development/debug-signed, not Play Store release-signed. No gameplay tests, Game View screenshot, or phone install/visual review was performed.

---

# Previous Android delivery — 2026-10-18 (0.2.46/code48, two-row tables and worker fixes)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from an isolated checkout after the Unity MCP editor ping stopped responding: **Succeeded in 405.47s; 0 errors / 1 warning** (clang `-Wunused-command-line-argument`). Focused EditMode regressions: **17/17** across two-row sandwich layout, worker access/wait spacing, four-post rotation and mixed-product delivery. No PlayMode, Game View or device test was run.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.46-code48-current-updates.apk`; versioned and rolling aliases `Builds/Android/HayChoriYPaty-0.2.46.apk` and `Builds/Android/HayChoriYPaty-street.apk`: **422,271,063 bytes**, SHA-256 `f8acf6162a017f863e886d8cfd7300d6f7a49cca823a7f928ad4e282ea0e5e16` (all copies byte-identical). Package `com.haychoriypaty.game`, version0.2.46/code48, min API26/target36, `arm64-v8a`. `aapt` metadata, ZIP integrity and APK Signature Scheme v2 verified; Android Debug signer SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Development/debug-signed, not Play Store release-signed. Generated locally; not installed on a phone.

---

# Previous Android delivery — 2026-10-18 (0.2.45/code47, current changes)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build through the existing editor (build-4383fb3aa1): **Succeeded in 383.53s; 0 errors / 1 warning**. Focused current regressions: EditMode **9/9** (two-row order bubbles and responsive footer) and PlayMode **2/2** (Google sign-in navigation). Package com.haychoriypaty.game, min API26/target36, arm64-v8a. APK archive integrity passed; APK Signature Scheme v2 verified with the established Android Debug certificate SHA-256 d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e.

Archive APK Builds/Android/Archive/HayChoriYPaty-0.2.45-code47-current-updates.apk; versioned and rolling aliases Builds/Android/HayChoriYPaty-0.2.45.apk and Builds/Android/HayChoriYPaty-street.apk: **487,958,557 bytes**, SHA-256 19c6ea2fc929c1b4724fe920d2304d7be8d259a1bf5148744001b62e7298e003 (aliases hard-linked to the archive). Development/debug-signed, not Play Store release-signed. Not installed/launched; no device login test. New official club crests beyond the existing levels 1–3 were **not** added because game-use rights remain unverified.

---

# Previous Android delivery — 2026-10-17 (0.2.44/code46, Google sign-in button)

Unity6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build through the existing editor: **Succeeded in288.21s;0 errors/2 warnings**. Warnings: Diagnostics Data recommends SymbolTable/Full crash symbols; generic “uncompiled code changes” post-processing/import notice. APK IL2CPP metadata includes `JUGAR CON GOOGLE` and `google-g`; Firebase App/Auth/Firestore native libraries are present. `StreetMarketViewTests` PlayMode passed **9/9**; no device Google-login validation.

APK `Builds/Android/HayChoriYPaty-0.2.44-Firebase.apk`: **420,716,301 bytes**, SHA-256 `dcadb2f7171665c62ec521f6cbf0a543573c62bcdf6bf1495d132a90e49244dc`. Package `com.haychoriypaty.game`, version0.2.44/code46, min API26/target36, `arm64-v8a`. ZIP integrity and APK Signature Scheme v2 verified with established Android Debug SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Development/debug signed, not Play Store release signed. Installed on Motorola Edge 60 Fusion (ZY22MBNWRB) via adb install -r; PackageManager confirms versionName 0.2.44/code46. Existing app data was preserved; the game was not launched and Google sign-in was not tested on-device.

---

# Previous Android delivery — 2026-10-16 (0.2.42/code44, 2 s active cooking)

Unity6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build from an isolated copy of the active checkout: **Succeeded, 0 errors/1 warning**. The Unity MCP endpoint was unavailable, so the installed Editor's CLI built the isolated clone. The sole warning is the existing obsolete `PlayerSettings.SetScriptingBackend(BuildTargetGroup, ...)` call in `Assets/Editor/AutomationAndroidBuild.cs`; gameplay scripts compile. PlayerSettings advanced from0.2.41/code43 to0.2.42/code44. Includes the active Parrillero/Premium cooking duration of **2 / WorkRate seconds**; focused `StreetActiveCooksTests` passed **19/19 EditMode** on this source.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.42-code44-active-cook-2s.apk`; versioned copy `Builds/Android/HayChoriYPaty-0.2.42.apk`; rolling copy `Builds/Android/HayChoriYPaty-street.apk`. Each is **410,348,871 bytes**, SHA-256 `66bd2dc4a13bb571a8bab86f25c3794d93545bb7f7f5c1f703ffb1e58a1eb3bf`. `aapt` confirmed package `com.haychoriypaty.game`, version0.2.42/code44, min API26/target36 and `arm64-v8a`; `unzip -t` passed; bundled OpenJDK `apksigner` verified APK Signature Scheme v2 with Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. All three APK copies are byte-identical.

**Installation follow-up — 2026-10-16:** On Motorola Edge60Fusion (`ZY22MBNWRB`), `adb install -r` succeeded; PackageManager confirms versionCode44/versionName0.2.42. This updated the existing app without uninstalling or clearing data. The game was not launched, so there is no post-install gameplay/visual QA.

Development/debug-signed, not Play Store release-signed. PlayMode and live Unity Game View/visual review were not performed.

---

# Previous Android delivery — 2026-10-16 (0.2.40/code42, Mercado every-victory payout)

Unity6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build through the restored existing Unity/MCP editor: **Succeeded in284.55s; 0 errors/1 warning**. Build job `build-38c7ba9d9d`. Package `com.haychoriypaty.game`, version0.2.40/code42, min API26/target36, `arm64-v8a`.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.40-code42-every-victory-market.apk`; versioned copy `Builds/Android/HayChoriYPaty-0.2.40.apk`; rolling copy `Builds/Android/HayChoriYPaty-street.apk`. Each is **477,523,029 bytes**, SHA-256 `18f6366ba50e33cbbcc2d02f85e48e27bc3bbd18a80f39b31e7dbb9996e8a7ff`; the three copies compare byte-for-byte. `aapt` confirmed package/version/API and `arm64-v8a`; `unzip -t` found no archive errors; Unity-bundled OpenJDK `apksigner` verified APK Signature Scheme v2 with the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Includes full payout on every real victory, per-attempt deduplication, and exact one-time recovery of a valid legacy victory receipt. Targeted EditMode regressions passed **19/19 market +5/5 lifecycle +8/8 payout**; two Level11 audits using the phone's already-unlocked progress also passed separately, but fresh-campaign balance10 remains unresolved. APK is Development/debug-signed, not Play Store release signed. **Generated only; not installed or launched.** The phone save was not written/cleared; no post-build device QA.

---

# Latest Android delivery — 2026-10-15 (0.2.39/code41, restored street + worker layout)

**Installation follow-up:** user subsequently requested the phone update. Motorola Edge60Fusion (`ZY22MBNWRB`), `adb install -r`: Success; PackageManager confirmed versionName0.2.39/versionCode41. No uninstall/data clear, launch or post-install gameplay/visual/performance check. The packaging paragraph below records the earlier build-only state.

Pushed source commit `f077324` (`codex/street-automation`). Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 Android build (`build-2a50e40720`): **Succeeded in 516.95s; 0 errors / 2 warnings** (Unity build result reported warning count only). Focused EditMode job for `StreetActiveCooksTests` and `StreetSpecialtyPresentationTests` failed to initialize within timeout before any tests ran; no new test pass is claimed. `git diff --cached --check` passed before source commit.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.39-code41-street-restored-workers.apk` (also `Builds/Android/HayChoriYPaty-0.2.39.apk` and rolling `Builds/Android/HayChoriYPaty-street.apk`): 455MB; SHA-256 `e9cf00f55f77fb37645ba22109e7243bbd5fda78160acc0573124344143cd770`. `aapt` confirms package `com.haychoriypaty.game`, version0.2.39/code41, min API26/target36; APK contains `arm64-v8a`. `unzip -t` found no archive errors and `apksigner` verified APK Signature Scheme v2, Android Debug signer SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. All three copies are byte-identical. Development/debug-signed, not Play Store release signing. APK was not installed on a device.

---

# Latest Android delivery — 2026-10-15 (0.2.38/code40, Level 1 Mercado cleanup)

Unity 6000.6.3f1 batch build from the scoped Git commit, Main-only Development IL2CPP/ARM64: **Succeeded in 445.27s; 0 errors / 1 warning** (clang unused-argument warning). The focused PlayMode Mercado view regression passed **1/1**; it verifies the Level 1 optional group has no content height or pointer hit target, while later levels retain the expandable products. `git diff --check` passed. Unity MCP's editor ping did not answer, so no Game View screenshot or device visual review was available.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.38-code40-level1-market-cleanup.apk`; aliases `Builds/Android/HayChoriYPaty-0.2.38.apk` and `Builds/Android/HayChoriYPaty-street.apk`: **410,269,173 bytes**; SHA-256 `5d98c61ea3374f5135965ddeb53279d975a2e3ddd1c7ec14eaa377a2aa613741`. Package `com.haychoriypaty.game`, version0.2.38/code40, min API26/target36, `arm64-v8a`. `aapt` metadata, ZIP integrity and APK Signature Scheme v2 verified; signer is the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. All three paths are byte-identical. Development/debug-signed; not Play Store release signing. APK was not installed on a phone.

---

# Latest Android delivery — 2026-10-14 (0.2.35/code37, legacy Mercado reward repair)

Unity 6000.6.3f1 batch build from `Assets/Scenes/Main.unity`: **Succeeded in 275.3s; 0 errors / 1 warning** (Main-only Development IL2CPP/ARM64). Focused Unity validation: Market EditMode **22/22** and cash-only PlayMode stock-gate regression **1/1** passed before packaging.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.35-code37-market-migration.apk`; rolling copy `Builds/Android/HayChoriYPaty-street.apk`: **410,265,717 bytes**; SHA-256 `4d407239dede83d421a75cfc0f2e90586bb98bc4877685f42378d690bfa95b21`. Package `com.haychoriypaty.game`, version0.2.35/code37, min API26/target36, `arm64-v8a`. `aapt` metadata, ZIP integrity, and APK Signature Scheme v2 verified; Android Debug signer SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. The two APK paths are byte-identical. Development/debug-signed; not Play Store release signing. Phone install was not performed because ADB returned no connected device.

---

# Latest Android delivery — 2026-10-14 (0.2.34/code36, Level 1 stock floor)

Unity 6000.6.3f1 batch build from `Assets/Scenes/Main.unity`: **Succeeded in 288.55s** (Main-only Development IL2CPP/ARM64). Focused stock validation: EditMode **19/19** and PlayMode **1/1** passed before packaging.

Archive APK `Builds/Android/Archive/HayChoriYPaty-0.2.34-code36-level1-stock.apk`; rolling copy `Builds/Android/HayChoriYPaty-street.apk`: **410,263,293 bytes**; SHA-256 `bcd7da753a551fdab9b2220faf01e92b6fc17197f1bae52d88fe25315e814cc2`. Package `com.haychoriypaty.game`, version0.2.34/code36, min API26/target36, `arm64-v8a`. `aapt` metadata, APK archive integrity and APK Signature Scheme v2 verified; Android Debug signer SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Archive and rolling artifact are byte-identical. Development/debug-signed, not Play Store release signing. No phone install or device gameplay validation was performed.

---

# Latest Android delivery — 2026-10-14 (0.2.33/code35, unified Mercado + Level 1 stock kit)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built through Unity MCP job `build-f915a3143b`: **Succeeded in 27.68s; 0 errors / 3 warnings** (incremental build). The build included the unified Mercado UI, bread icon crop, and fresh-save Level 1 kit calculation. Unity test suite was not verified in this delivery: MCP returned zero tests for filtered calls and timed out on the assembly run.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.33-code35-level1-kit.apk`: **477,637,589 bytes**; SHA-256 `333f891ba1b18da0d13a5f383fb6b5e3bcd3a2448ef3985f8f6f63a67e2bcef9`. Package `com.haychoriypaty.game`, version0.2.33/code35, min API26/target36, `arm64-v8a`. `aapt` confirmed package/version, `unzip -t` passed, APK Signature Scheme v2 verified with established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned and rolling aliases: `Builds/Android/HayChoriYPaty-0.2.33.apk`, `Builds/Android/HayChoriYPaty-street.apk`.

Development/debug-signed; not Play Store release signing. No phone installation or gameplay validation performed.

---

# Previous Android delivery — 2026-10-13 (0.2.32/code34, Mercado visual redesign)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built through Unity MCP job `build-5b5b4bbe2f`: **Succeeded in 447.26s; 0 errors / 4 warnings**. Warnings: Diagnostics Data recommends Full debug symbols; generic uncompiled-code notice; obsolete PVRTC compression of Unity splash logo and uncompressed fallback. The updated Mercado source was compiled and tested before packaging; APK IL2CPP metadata contains the new card/wood-panel/others renderers. BuildReport output size 2,078.84 MB is not the APK download size.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.32-code34-market-visual-redesign.apk`: **477,642,081 bytes**; SHA-256 `2b862092559416463af13940775e014aba2ff1f080be8c547067f17ea6e831b2`. Package `com.haychoriypaty.game`, version0.2.32/code34, min API26/target36, `arm64-v8a`. `aapt` metadata, ZIP integrity, source/copy hashes and APK Signature Scheme v2 verified with established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned and rolling aliases: `Builds/Android/HayChoriYPaty-0.2.32.apk`, `Builds/Android/HayChoriYPaty-street.apk`.

**Validation:** Identical Mercado source passed focused PlayMode checks 9/9 before packaging; real Game View captures reviewed at 540×960, 540×1170 and 540×1200, including levels2/4/10, purchase/unused states and unchanged Heladera. Evidence: `Logs/Acceptance/MarketVisualRedesign-20261013/`, test job `3bd96811f4fe44cba75d56ef01f63585`. `git diff --check` passed. No full-suite rerun, Git publication, phone installation or physical-device review in this packaging task. Development/debug-signed; not Play Store release signing. Official crest resource coverage remains levels1–3 only; later Mercado clubs use palette/initials fallback tiles, not fabricated crests.

---

# Previous Android delivery — 2026-10-13 (0.2.31/code33, Mercado cash-only and objective cards)

Unity 6000.6.3f1 Development IL2CPP/ARM64 APK built from `Assets/Scenes/Main.unity`: **Succeeded; 0 errors / 2 warnings**. Unity MCP was unavailable, so the build used a temporary batch-mode editor entry point (removed after build).

APK `Builds/Android/Archive/HayChoriYPaty-0.2.31-code33-market-cashonly-objective-cards.apk`: **410,257,353 bytes**; SHA-256 `f2c443c23878c515d063be7d5235a7022c49ea2c2cb8249bfab3c1b878b8a165`. Package `com.haychoriypaty.game`, version0.2.31/code33, min API26/target36, `arm64-v8a`. `aapt` metadata and ZIP integrity passed; APK Signature Scheme v2 verified with the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned and rolling aliases: `Builds/Android/HayChoriYPaty-0.2.31.apk`, `Builds/Android/HayChoriYPaty-street.apk`.

**Validation:** Focused Mercado PlayMode checks passed 3/3 (objective card layout, explicit cash-only purchase, and stock gate) across logical frames 540×960, 540×1170 and 540×1200; `git diff --check` passed. Unity MCP was unavailable, so no Game View screenshot or manual visual review was captured. Development/debug-signed; not Play Store release signing.

---

# Previous Android delivery — 2026-10-13 (0.2.30/code32, Mercado and Heladera)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built through Unity MCP: **Succeeded in 449.24s; 0 errors / 2 warnings**. Warnings were the generic uncompiled-code notice and Diagnostics Data's recommendation to use Full debug symbols. Relevant C# assemblies had been compiled after their source edits, and the APK IL2CPP metadata contains the Market/Heladera identifiers. BuildReport output size was 2,068.77 MB (not APK download size).

APK `Builds/Android/Archive/HayChoriYPaty-0.2.30-code32-market-fridge.apk`: **477,497,857 bytes**; SHA-256 `b46a6b851c3d615465304a13553ba9332cf53ac60dbc1bf697d39cb97d8a370d`. Package `com.haychoriypaty.game`, version0.2.30/code32, min API26/target36, `arm64-v8a`. `aapt dump badging` confirms package/version/SDK; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies APK Signature Scheme v2 with the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned alias: `Builds/Android/HayChoriYPaty-0.2.30.apk`; rolling alias: `Builds/Android/HayChoriYPaty-street.apk`.

**Validation:** Focused EditMode Market/kitchen/specialty tests passed 30/30; HUD texture/popup geometry passed 4/4 (including 700, 960 and 1200 logical-pixel frames); PlayMode Market view/pointer/navigation passed 39/39; `git diff --check` passed. No phone install or device gameplay review was performed. Development/debug-signed; not Play Store release signing.

---

# Previous Android delivery — 2026-10-13 (0.2.29/code31, Fernet tabletop stock)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK built through Unity MCP: **Succeeded in 28.10s; 0 errors / 1 warning**. BuildReport total output size was 2,068.29 MB (not APK download size).

APK `Builds/Android/Archive/HayChoriYPaty-0.2.29-code31-fernet-tabletop.apk`: **477,470,333 bytes**; SHA-256 `d88b4914ec77a73b2a612d6a75bac0107c555a9f75f31ad7ad69eb60b20c3ea9`. Package `com.haychoriypaty.game`, version0.2.29/code31, min API26/target36, `arm64-v8a`. Unity `aapt dump badging` confirms package/version/SDK/ABI; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies APK Signature Scheme v2 with the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned alias: `Builds/Android/HayChoriYPaty-0.2.29.apk`; rolling alias: `Builds/Android/HayChoriYPaty-street.apk`.

**Validation:** Focused `FernetPresentationUses800CcCupAndBottlesBesideFinishedDrinks` EditMode regression passed 1/1 before packaging; Unity MCP Game View capture reviewed at 2160×3840 (`Logs/Acceptance/FernetTabletop-20261013/level6-after-two-stock-rows-2.png`). No device install or phone-side gameplay review was performed. Development/debug-signed; not Play Store release signing.

---

# Previous Android delivery — 2026-10-12 (0.2.27/code29, installed for device review)

Unity 6000.6.3f1 Main-only Development IL2CPP/ARM64 APK build from an isolated copy: **Succeeded, 0 build errors / 1 warning** (Diagnostics Data recommends Full debug symbols). APK `Builds/Android/Archive/HayChoriYPaty-0.2.27-code29-responsive-ui.apk`: **410,226,097 bytes**; SHA-256 `707c66a4db6b7cb7ed96828c07ea0922f5435b7f84354087a5ca6ac25200b9f6`. Package `com.haychoriypaty.game`, version0.2.27/code29, min API26/target36, `arm64-v8a`. `aapt dump badging`, ZIP integrity and APK Signature Scheme v2 verified; Android Debug certificate SHA-256 remains `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Installed with `adb install -r` on Motorola Edge 60 Fusion (`ZY22MBNWRB`): **Success**; PackageManager confirms versionName0.2.27/versionCode29 and original firstInstallTime remains 2026-10-03 18:49:24 (no uninstall/data clear). APK was installed at the user's request despite broad test failures; no game launch or native visual review followed. Full EditMode:391/403 pass,12 fail; full PlayMode:44/50 pass,6 fail. Focused current HUD/footer tests (7 across five resolutions and eleven levels) and Fernet bottle shelf test passed. Unity Game View review remains unavailable. This is Development/debug-signed, not Play Store release signing. No commit or push was made.

Versioned APK: `Builds/Android/HayChoriYPaty-0.2.27.apk`; rolling alias: `Builds/Android/HayChoriYPaty-street.apk`.

---

# Previous Android delivery — 2026-10-12 (0.2.26/code28, restored product sizes)

Unity 6000.6.3f1 Main-only Android Development IL2CPP/ARM64 build in an isolated project copy: **Succeeded, 0 errors / 1 clang warning**.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.26-code28-product-size-rollback.apk`: **410,224,713 bytes**. SHA-256 `97093346de768d4dd3a2d5c33190194eb90e36f8d17c941369f7aa69e2ae197a`. Package `com.haychoriypaty.game`, version0.2.26/code28, min API26/target36, `arm64-v8a`. ZIP alignment and APK Signature Scheme v2 verified with the established Android Debug certificate.

Focused Unity tests passed 13/13 across EditMode and PlayMode: 800 cc Fernet cup/shelf content, grill meat bounds across all eleven levels, all ten restored service-size cases, and shelf size/aspect/separation. `adb install -r` returned **Success** on Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirms versionName0.2.26/versionCode28. No live Unity Game View screenshot or device visual review was captured. This is a Development/debug-signed APK, not a Play Store release.

---

# Previous Android delivery — 2026-10-12 (0.2.24/code26, responsive gameplay HUD)

Unity 6000.6.3f1 Main-only Android Development IL2CPP/ARM64 build `build-85da0aba77`: **Succeeded in 37.46s; 0 errors, 1 warning**. BuildReport total output size was 2,059.62 MB (not APK file size).

APK `Builds/Android/Archive/HayChoriYPaty-0.2.24-code26-responsive-header.apk`: **474,896,975 bytes**. SHA-256 `2502f389d90766c5755ed281804093e83caef806f3c549b332de113566ceec64`. Package `com.haychoriypaty.game`, version0.2.24/code26, min API26/target36, `arm64-v8a`. `aapt dump badging` confirms metadata; `unzip -t` reports no archive errors; Unity-bundled JDK + `apksigner` verifies APK Signature Scheme v2 with the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. The focused Unity EditMode HUD/layout checks passed 9/9. This is a Development/debug-signed APK, not a Play Store release. No phone install or Unity Game View/device visual review was performed.

---

## Previous Android delivery — 2026-10-12 (0.2.23/code25, order-delivery soft pop)

Unity 6000.6.3f1 Main-only Android Development IL2CPP/ARM64 build `build-814afe9a12`, run from the active Editor through Unity MCP: **Succeeded in 332.55s; BuildReport reported 0 errors and 1 warning**. BuildReport total output size was 2,059.7 MB and is not the APK file size. Build scene override was `Assets/Scenes/Main.unity`; PlayerSettings remained IL2CPP/ARM64.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.23-code25-order-pop.apk`: **474,897,283 bytes**. SHA-256 `6344d4277aa13f0f3f4529583f4838517580bed0b6ba8e548f320f6ba7a79651`. Package `com.haychoriypaty.game`, version0.2.23/code25, min API26/target36, `arm64-v8a`. `aapt dump badging` confirms metadata; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies APK Signature Scheme v2 using the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Root aliases `Builds/Android/HayChoriYPaty-0.2.23.apk` and `Builds/Android/HayChoriYPaty-street.apk` are hardlinks to the same verified artifact.

**Installed:** `adb install -r` returned **Success** on Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirms versionCode25/versionName0.2.23. Replacement install only: no uninstall or data-clear command was used. The app was not launched and no native visual/playback review was performed; the whole-order soft-pop runtime behavior remains unverified, and tests were not rerun for this packaging request. This is a local Development/debug-signed APK, not a Play Store release. No source code was committed or pushed.


---

## Previous Android delivery — 2026-10-10 (0.2.22/code24, Coca/beer barrel scale)

This historical 0.2.22 artifact predates source version 0.2.23/code25 and does not include subsequent changes. The latest verified APK is documented above.

Unity 6000.6.3f1 Main-only Android Development IL2CPP/ARM64 build from the current local `codex/street-automation` tree, including the +35% on-barrel Coca/beer sprite display size and the wider barrels: **Succeeded**, 0 build errors / 1 warning. Built in an isolated project copy so the user's open Unity editor was not disturbed. BuildReport total size is 1,698,854,456 bytes and is not the APK file size.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.22-code24-barrel-drinks.apk`: **506,529,693 bytes**. SHA-256 `ac7b078c4f5fd74511ac00d318812bc29c678986ae70f102c78962337256cd81`. Package `com.haychoriypaty.game`, version0.2.22/code24, min API26/target36, `arm64-v8a`. `aapt dump badging` confirms package/version/SDK metadata; `unzip -t` reports no archive errors; Unity-bundled `apksigner` verifies APK Signature Scheme v2 using the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned aliases `Builds/Android/HayChoriYPaty-0.2.22.apk` and `Builds/Android/HayChoriYPaty-street.apk` point to the same verified artifact.

The focused `FullCatalogBarrelDrinksRenderAsTossedIndividualObjects` PlayMode test passed 1/1 in an isolated Unity project copy. No phone installation, current Game View capture, or on-device visual review was performed. This is a local Development/debug-signed APK, not a Play Store release. Source/version changes remain local and were not committed or pushed.

---

## Previous Android delivery — 2026-10-10 (0.2.21/code23, victory popup fix)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 APK build from responsive commit 18e697a plus the victory-popup source fix: Succeeded; 0 build errors. The build ran in an isolated project copy because the authoritative checkout is already open in Unity. Unity emitted non-blocking diagnostics from the temporary build helper (SetScriptingBackend deprecation), clang++ and licensing-token refresh; none prevented the successful build.

APK Builds/Android/Archive/HayChoriYPaty-0.2.21-code23-victory-popup.apk: 402,286,236 bytes. SHA-256 b3ced92c175ff47ff23b3767e37d8a4cfac3886c06232ed9a6bc7623be128ace. Package com.haychoriypaty.game, version0.2.21/code23, min API26/target36, arm64-v8a. aapt dump badging confirms package/version/SDK metadata, unzip -t reports no archive errors, and Unity-bundled OpenJDK + apksigner verifies APK Signature Scheme v2 with the established Android Debug certificate SHA-256 d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e. Versioned and rolling aliases at Builds/Android/HayChoriYPaty-0.2.21.apk and Builds/Android/HayChoriYPaty-street.apk match byte-for-byte.

The source prevents upgrade-card drawing in terminal phases so the Won result popup can render. Focused Unity 6000.6.3f1 EditMode validation in an isolated copy of commit cec7d36 passed 21/21 cases: 6 upgrade-draw guard cases, 5 responsive footer resolutions covering all 11 level catalogs, and 10 victory popup frame/text/time cases. Full EditMode/PlayMode suites and visual/Game View/device verification remain unrun; no phone install or native visual review was performed. This is a local Development/debug-signed APK, not a Play Store release.

---

## Previous Android delivery — 2026-10-10 (0.2.20/code22, responsive gameplay regions)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build: **Succeeded in 524.75s; BuildReport: 0 errors, 2 warnings**. Package `com.haychoriypaty.game`, version0.2.20/code22, min API26/target36, `arm64-v8a`.

APK `/tmp/HayChoriYPaty-0.2.20-code22-responsive-regions.apk`: **402,287,116 bytes**. SHA-256 `b810f2f0aceedcabc89bda92d5c8d2c19497841c118f677423a62583887feee4`. `aapt dump badging` confirms package/version/min/target; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies APK Signature Scheme v2 and the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. This is Development/debug signed, not a Play Store release. No phone installation or physical-device review was performed. Unity build and tests ran in an isolated copy because another Unity instance already had the primary checkout open.

Focused `StreetArtTests` executed 145 cases: **144 passed, 1 unrelated existing quota-label assertion failed** (`VACÍO` expected, current abbreviated product label is `VAC`). All **11 new responsive geometry cases** passed across the five requested resolutions, including the eleven level catalogs, single-counter projection, and safe top-cutout.

---

## Previous Android delivery — 2026-10-09 (0.2.20/code22, responsive corrections)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-8d0c922186`: **Succeeded in 460.65s; BuildReport: 0 errors, 1 warning**. Package `com.haychoriypaty.game`, version0.2.20/code22, min API26/target36, `arm64-v8a`.

APK `/tmp/HayChoriYPaty-0.2.20-code22-responsive.apk`: **618,752,341 bytes**. SHA-256 `6609a746936d7795e25185aaa8d617acc3a1bcbbdfc96dc29bf88c1201f5b069`. `aapt dump badging` confirms package/version/min/target; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies Signature Scheme v2 and the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. No phone installation or physical-device review was requested/performed. This is Development/debug signed, not a Play Store release.

Focused Unity EditMode `StreetArtTests` report at `TestResults.xml` records 8/8 passing: safe-area HUD, tablet selector/upgrade bounds, seven NPOT mural imports, pennant masking, and queue bubble geometry at v=.75/1/1.25/1.42. The MCP job tracker timed out after Unity had written the successful 8/8 result; report XML is the validation source. Archive size is file size; BuildReport total-size field includes other outputs.

---

## Previous Android delivery — 2026-10-08 (0.2.20/code22, larger sandwiches)

Unity 6000.6.3f1 Main-only Android Development IL2CPP/ARM64 build `build-f0bd2b66cd`: **Succeeded in73s; BuildReport: 0 errors, 1 warning**. Package `com.haychoriypaty.game`, version0.2.20/code22, min API26/target36, `arm64-v8a`.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.20-code22-sandwich-scale.apk`: **618,489,985 bytes**. SHA-256 `3f948c1f1235023b3c4d9a2264fe23d63680f4a879b6eb5fe87d518bde956024`. `aapt dump badging` confirms package/version/API/architecture; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies Signature Scheme v2 and established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned alias and rolling APK match the archive byte-for-byte.

Includes the renderer-only increase of four sandwich families to1.5× on tables /1.25× carried, with artwork aspect preserved and drinks unchanged. Focused `StreetKitchenRendererTests` PlayMode class passed12/12 before build. **Not installed:** Motorola Edge60 Fusion `ZY22MBNWRB` was not present in `adb devices`; replacement installation remains pending reconnection. No uninstall/data clear/launch occurred. This is Development/debug signing, not a Play Store production release.

---

## Previous Android delivery — 2026-10-08 (0.2.19/code21, perspective grill fit)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-4524fd8d93`: **Succeeded in409.62s; BuildReport: 0 errors, 1 warning**. Package `com.haychoriypaty.game`, version0.2.19/code21, min API26/target36, `arm64-v8a`.

APK `Builds/Android/Archive/HayChoriYPaty-0.2.19-code21-grill-fit.apk`: **492,872,066 bytes**. SHA-256 `078b09aa340f8ca7bcd36f4c21c185a2bdcdacd6f095d58b265d346b2b39e9fe`. `aapt dump badging` confirms package/version/API/architecture; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` verifies Signature Scheme v2 and established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Versioned alias and rolling APK match the archive; previous archives preserved. BuildReport's total-size figure includes other build outputs and is not the APK file size.

Includes pushed perspective-grill correction commit `9648dfbafba65ee536f5b105cca2fe3e442f291e`; PlayerSettings records0.2.19/code21. Prior focused tests/Game Views for these corrections are documented in `modular-kitchen.md`; no tests were rerun for this packaging-only request. No device installation, launch or on-device validation was requested or performed. Main was clean and Play stopped before building; post-build editor-state read timed out, so no later editor-state confirmation is claimed. This is Development/debug signing, not a Play Store production release.

---

# Current Android delivery — 2026-10-08 (0.2.18/code20, station layout)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-ff697f0c18`: **Succeeded in28.71s; BuildReport: 0 errors, 1 warning** (`1 URP assets included in build`). Package `com.haychoriypaty.game`, version0.2.18/code20, min API26/target36, `arm64-v8a`.

APK `/tmp/HayChoriYPaty-0.2.18-code20.apk`: **492,866,782 bytes**. SHA-256 `00835bd2f3c050cc3b168650a6d9b5c6440bb30d497fa210c7f1d9b2682f5ed4`. `aapt dump badging` confirms package/version/min/target; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` confirms APK Signature Scheme v2 and established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`.

Built from station-layout commit `1718aedb619b95bb1151feb4cb880aed6c170b95`; `ProjectSettings/ProjectSettings.asset` records 0.2.18/code20. Previously documented Unity visual and EditMode validations remain the source validation; no tests were rerun for this packaging-only request. Installed on Motorola Edge 60 Fusion `ZY22MBNWRB` using `adb install -r` (**Success**); PackageManager verified versionCode20/versionName0.2.18. No uninstall or data clear occurred. The app was not launched and no on-device visual check was performed. This is a local Development/debug-signed APK, not a Play Store production-signed release.

---

## Previous Android delivery — 2026-10-07 (0.2.16/code18, four specialties)

Unity 6000.6.3f1 Main-only Development Android IL2CPP ARM64 build `build-c291df4c16`: **Succeeded in424.81s; BuildReport: 0 errors, 1 warning**. The sole build warning is URP reporting1 asset included. Console additionally logs a Diagnostics Data debug-symbol configuration advisory at Error log level; it did not produce a build error. Package `com.haychoriypaty.game`, version0.2.16/code18, min API26/target36, `arm64-v8a`.

Fresh archive `Builds/Android/Archive/HayChoriYPaty-0.2.16-code18-four-specialties.apk`: **439,337,048 bytes**. SHA-256 `df2944e2975c5c96e03e0c133df78550028f686991c675910aac0c22fe46ed1c`. `aapt dump badging` verifies package/version/min/target; `unzip -t` reports no archive errors; Unity-bundled OpenJDK + `apksigner` confirms APK Signature Scheme v2 and the established Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Root alias `Builds/Android/HayChoriYPaty-0.2.16.apk` and rolling `Builds/Android/HayChoriYPaty-street.apk` match the archive byte-for-byte. Earlier archive deliveries were preserved.

Built from the already-pushed four-specialty commit `cc456c87c04e5dc29749bf2537dcbf5f71767f11`; final full EditMode310/310 and PlayMode35/35 and Game View QA were run immediately before packaging, no project code changed during this build. The project version remains0.2.16/code18; no installer/device operation was requested or performed. This is local Development/debug signing, not a Play Store production-signed release.

---

## Previous Android delivery — 2026-10-06 (0.2.15/code17, Chicago grill)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-b25ab47045`: **Succeeded in 264.65s**, 0 errors / 1 warning. APK package `com.haychoriypaty.game`, version0.2.15/code17, min API26 / target36, `arm64-v8a`.

Versioned APK `Builds/Android/Archive/HayChoriYPaty-0.2.15-code17-chicago-grill.apk`: **243,108,702 bytes**. SHA-256 `8ff5f1d1aeabab3a222e4e7d078ce94eb93f10121b1604d06f6a793a2c31d3c3`. `aapt` confirms package/version; `apksigner` verifies APK Signature Scheme v2. Rolling APK `Builds/Android/HayChoriYPaty-street.apk` matches byte-for-byte.

**Installed:** `adb install -r` returned **Success** on Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirms versionCode17/versionName0.2.15 and firstInstallTime 2026-10-03. No uninstall or data clear. The targeted Chicago grill EditMode checks had already passed **2/2** with a reviewed Game View capture before this packaging request; tests were not rerun for the build. No native on-device visual review was done.

---

## Previous Android delivery — 2026-10-06 (0.2.14/code16, Levels 4–5)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-714fa2d0bb`: **Succeeded in 284.30s**, 0 errors / 1 warning. The APK contains `com.haychoriypaty.game`, version0.2.14/code16, min API26 / target36, `arm64-v8a`.

Versioned APK `Builds/Android/Archive/HayChoriYPaty-0.2.14-code16-levels4-5.apk`: **297,881,149 bytes**. SHA-256 `de81a45d374f8db6545bca6e52ddc9f4fa1947615288e4e1777d0a578eaace1d`. `aapt` confirms package/version; `apksigner` verifies APK Signature Scheme v2 with the existing Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Rolling APK `Builds/Android/HayChoriYPaty-street.apk` matches byte-for-byte. The focused Levels 4–5 EditMode suite previously passed **8/8**, zero failures/skips; it was not rerun during this APK-only request. No phone installation was requested or performed.

---

# Current Android delivery — 2026-10-06 (0.2.13/code15, victory popup)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-f93d61fec0`: **Succeeded in 263.61s**, 0 errors / 1 warning (Diagnostics Data recommends enabling debug symbols for detailed crash reports). The complete Street test assemblies passed: **139/139 EditMode + 23/23 PlayMode**, 0 failures/skips. Two test/source compilation issues found in the first validation attempt were fixed before these passing runs.

Versioned APK `Builds/Android/Archive/HayChoriYPaty-0.2.13-code15-victory-popup.apk`: **190,308,172 bytes**, package `com.haychoriypaty.game`, version0.2.13/code15, min API26 / target36, `arm64-v8a`. SHA-256 `f0b963338611ad7cd12fadc1a282dee81bac59294ed2d70520541893e4aa9680`. APK v2 signature verified; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. Rolling APK `Builds/Android/HayChoriYPaty-street.apk` matches byte-for-byte.

**Installed:** `adb install -r` returned **Success** on Motorola Edge 60 Fusion (`ZY22MBNWRB`); PackageManager confirms versionCode15/versionName0.2.13. Replacement install only; no uninstall or data clear. The app was not launched, and the popup was not manually reviewed in a native Game-view/device screenshot.

---

# Current Android delivery — 2026-10-05 (0.2.12/code14, trifulca smoke)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-059ad48e84`: **Succeeded in 273.46s**, 0 errors / 2 warnings. The user requested the APK and phone installation; no tests or in-game gameplay review were requested or run.

Versioned APK `Builds/Android/Archive/HayChoriYPaty-0.2.12-code14-trifulca-smoke.apk`: **186,968,662 bytes**, package `com.haychoriypaty.game`, version0.2.12/code14, min API26 / target36, `arm64-v8a`. SHA-256 `524b63abbfb4ea413ab597282b798f743221329c2f2667c224884662de5da926`. APK v2 signature verified; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. The rolling APK `Builds/Android/HayChoriYPaty-street.apk` matches byte-for-byte.

**Installed:** `adb install -r` onto the connected Motorola Edge 60 Fusion (`ZY22MBNWRB`) returned successfully. PackageManager reports versionCode14/versionName0.2.12. Replacement install only; no uninstall or data clear. App was not launched, and no visual/device gameplay check was performed.

---

# Current Android delivery — 2026-10-05 (0.2.11/code13, upgrade status ribbon)

Unity 6000.6.3f1 Main-only Development Android IL2CPP/ARM64 build `build-2dccbdc803`: **Succeeded in 19.38s**, 0 errors / 1 warning. Tests were not run per the user's standing instruction.

Versioned APK `Builds/Android/Archive/HayChoriYPaty-0.2.11-code13-upgrade-option1.apk`: **181,258,740 bytes**, package `com.haychoriypaty.game`, version0.2.11/code13, min API26 / target36, `arm64-v8a`. SHA-256 `7ff670d8c5999a4c980fd263433c57289a6468c09aeea1928da9aec5ffe4fbab`. APK V2 signature verified; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. No phone installation was requested or performed; the previous rolling APK remains unchanged.

## Previous Android delivery — 2026-10-05 (0.2.10/code12, Floresta mural and apparel)

Current Unity source built as a Main-only Development Android IL2CPP/ARM64 APK with Unity 6000.6.3f1. Build report: **Succeeded in 246.68s**; the build log also contains a non-blocking Licensing access-token update diagnostic and the Diagnostics Data debug-symbol recommendation. The requested game tests were not run.

APK `Builds/Android/HayChoriYPaty-street.apk`; versioned archive `Builds/Android/Archive/HayChoriYPaty-0.2.10-code12-mural-wardrobe.apk`; **212,807,089 bytes**, package `com.haychoriypaty.game`, version0.2.10/code12, min API26 / target36, `arm64-v8a`. SHA-256 `639e11908265ff2b228afc2a40621f69a6b2d000f5dd1993f4aa5bb8244eb8a4`. APK V2 signature verified; Android Debug certificate SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`. `aapt` confirms package/version metadata; archive matches rolling APK byte-for-byte.

**Installed:** after the user reconnected the Motorola Edge 60 Fusion (serial `ZY22MBNWRB`), `adb install -r` returned **Success**. PackageManager confirms versionCode12/versionName0.2.10 on the phone. No tests were run; the app was not launched and data was not cleared or uninstalled.

## Previous Android delivery — 2026-10-05 (0.2.9/code11, Level 2 fix)

The complete Unity Editor test suite for the shipped source passed on Unity 6000.6.3f1 immediately before this version-only build: **116/116 EditMode + 21/21 PlayMode**, 0 failures/skips. Development Android IL2CPP/ARM64 build **Succeeded in 240.64s**, 0 errors / 1 warning (Diagnostics Data recommends debug symbols for detailed crash stack traces). Main scene only; min API26 / target36; `arm64-v8a`.

APK **0.2.9/code11**, **171,936,606 bytes (~164 MiB)**, package `com.haychoriypaty.game`. V2 signature verified with the existing local Android Debug certificate (SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`). APK SHA-256 `be171c5d141d7de2fd4af2dab0bd8654d67b5c629c14ae3e299d525a9bdf08fb`.

Versioned archive: `Builds/Android/Archive/HayChoriYPaty-0.2.9-code11-level2.apk`; rolling APK: `Builds/Android/HayChoriYPaty-street.apk`. Installed on the connected Motorola Edge 60 Fusion using `adb install -r`; PackageManager confirms version 0.2.9/code11. PlayerPrefs matched byte-for-byte before/after and firstInstallTime was preserved; no uninstall or data clear. The app was not launched for native gameplay/visual review. Build log, signature/package verification, and preference comparison are in ignored `Logs/Acceptance/Level2Delivery-20261005/`.

## Previous Android delivery — 2026-10-05 (0.2.8/code10, full suite)

The complete Unity Editor test suite passed on Unity 6000.6.3f1: **115/115 EditMode + 21/21 PlayMode**, 0 failures/skips. Development Android IL2CPP/ARM64 build **Succeeded**, 0 errors / 1 warning (Diagnostics Data recommends debug symbols for detailed crash stack traces). APK **0.2.8/code10**, **168,244,348 bytes**, package `com.haychoriypaty.game`, min API26 / target36, `arm64-v8a`. V2 signature verified with the existing local Android Debug certificate (SHA-256 `d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`). APK SHA-256 `6600a5dc54d5c9f917ce2d33d8f2ee999f613ba87cebcd8ef02f44ea8371b240`.

Versioned archive: `Builds/Android/Archive/HayChoriYPaty-0.2.8-code10-fullsuite.apk`; APK was not installed in that delivery. Evidence is in ignored `Logs/Acceptance/FullSuite-20261005/`.

---

## Previous Android delivery — 2026-10-04 (0.2.7/code9, timeout riot)

Current Main source (including the timeout-riot presentation) built with Unity 6000.6.3f1 as Development Android IL2CPP ARM64: **Succeeded**,255.41s,0errors/1 Clang warning (`'-x c++' after last input file has no effect`). APK archive `Builds/Android/Archive/HayChoriYPaty-0.2.7-code9-deadline-riot.apk`,157,471,790bytes; rolling artifact `Builds/Android/HayChoriYPaty-street.apk`; package `com.haychoriypaty.game`, version0.2.7/code9, minAPI26/target36, `arm64-v8a`. V2 signature verified; SHA-256 `0c9708a210939c256414ea3c059e64659f73de767482dcfbbe2101c2ffb25ded`; local Android Debug certificate unchanged (`d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`).

Installed on the authorized Motorola Edge60 Fusion (`ZY22MBNWRB`) using `adb install -r`: **Success**, PackageManager reports0.2.7/code9. PlayerPrefs XML matched byte-for-byte before/after; no uninstall or data clear. GameActivity launch succeeded and the app process remained live; at final inspection Android showed Rappi resumed over the game, so it was not forced back to the foreground. The focused deadline→riot→replay PlayMode test had passed1/1 before this delivery; no tests were rerun during the build/install, and no native gameplay/visual acceptance review was performed. Evidence (build log, APK metadata/signature and preference snapshots) is in ignored `Logs/Acceptance/DeadlineRiot20261004/`.

---

# Android delivery — current Street and historical prototype


## Current combined validation and phone delivery — 2026-10-04 (0.2.6/code8)

Latest user authorized tests, APK and phone installation. Installed Unity 6000.6.3f1 was closed (no running editor/MCP); used the exact installed editor in sequential batch runs, without new packages or a second editor. Current Street **82/82 EditMode + 15/15 PlayMode passed**,0failed/0skipped. Scope includes200-handoff victory/180s deadline, FIFO/reservations, round-local coins and first-level reset, exact progressive prices/caps/MAX, mouse/touch dispatch/start/replay/load, intro timing/asset/viewport guards, current art/HUD/mural/footer imports and layout. Not an unrelated legacy full-suite run or mobile performance certification.

Initial batch pointer runs failed due to unfocused simulated input; swapping transient InputSettings also destroyed the previous instance. Final fixture only saves/restores backgroundBehavior and editorInputBehaviorInPlayMode enum values on the existing settings (IgnoreFocus/AllDeviceInputAlwaysGoesToGameView during tests). No runtime input code or persistent input settings changed. Failed attempts remain in ignored evidence; final15/15 is the successful rerun.

Main-only development Android IL2CPP/ARM64 build **Succeeded340.915261s,0errors/1warning** (Diagnostics Data debug-symbol recommendation). APK **0.2.6/code8**,150547329bytes,min26/target36,packagecom.haychoriypaty.game; V2signature/same debug certificate and original packaged adaptive-logo PNG bytes verified. SHA256`e2cc6576dfbe07e126c8c4f8493ae79640e33b878fd0c3cbd4cef2a825bbe6d5`. Archive`Builds/Android/Archive/HayChoriYPaty-0.2.6-code8.apk`; rolling`Builds/Android/HayChoriYPaty-street.apk` updated after verification; previous archives preserved. Temporary editor build helper/meta removed after saving ignored evidence.

Authorized Motorola Edge60Fusion (API36/1220×2712) replacement install returned **Success**; PackageManager confirms0.2.6/code8. Dedicated playerprefs XML byte-identical before/after install, firstInstallTime preserved; no uninstall/data clear. Own GameActivity cold launch **Statusok/733ms**. Reviewed two native gameplay captures during user play: unified gold-coin/m:ss/sales HUD goal200, recognizable mural/corner behind crowd, pan francés and no floating grill badge, current Parrillero and comic Floresta caption/original crest. The captures show different worker poses and a subsequent fresh first-level round withteam1/×1.00 and initial25/200costs; these are observations, not controlled native tap/reset/accounting tests. User was actively playing/retrying, so no forced restart/quit for additional review. Native gameplay letterboxing remains intentional; full-screen change applies to presentation only.

Own-PID log snapshot contains no matchedFATAL EXCEPTION/NullReferenceException/MissingReferenceException/IndexOutOfRangeException/AndroidJavaException; this is bounded evidence, not an all-session zero-error guarantee. Native intro timing/Salir/launcher masks, device FPS/thermal and broader cutouts remain unverified. Unselected upgrade-card/speed-icon proposals remain unintegrated (existing shoe/card still visible). Evidence stays ignored in`Logs/Acceptance/Current/`: final editmode.xml/playmode.xml, build.json/log, signature/badging, install/package/launch, preferences snapshots and phone-runtime.txt. Both phone-menu.png and phone-result.png actually contain gameplay, not menu/result acceptance. No Git commit/push in this turn.


## Presentation-logo app icon — source update (2026-10-04)

Use the same selected `Assets/Art/Street/Resources/street-logo.png` as the application icon, without redrawing its text/art or modifying the presentation asset/meta. Assign its texture to the Unity default icon and all Android single-layer legacy/round slots. *(2026-12-15, a pedido: la copia del launcher ya no es byte a byte; `StreetAppIcon.LauncherLogoPng` la reduce a 512 px de ancho por promedio de área, sin redibujar ni tocar `street-logo.png`, porque el insignia ocupa ~260 px del lienzo adaptativo de 432 px y la copia completa pesaba 1,7 MB en la APK.)* On future Android generation, the Editor-only StreetAppIcon callback copies the exact source PNG to launcher drawable-nodpi and supplies a cream background plus an XML-inset adaptive foreground (20% horizontal/20.92% vertical), preserving the full badge/aspect for varied launcher masks. No new package or raster derivative; source PNG stays authoritative.

- [x] Default/Android single-layer icon references and adaptive build-source composition implemented.
- [ ] Next authorized build/install confirms the logo replaces the Unity icon, stays readable/unclipped under launcher masks and keeps presentation unchanged.

**Validation:** Source review only. No tests, Play, APK/export generation or device changes by standing user instruction. Unity MCP state ping did not respond; import/compilation and callback execution remain unverified. Installed0.2.4 retains its previous icon until a future authorized update; historical build results below do not validate this source change.


## Historical Street0.2.5 — combined tested APK (2026-10-04)

- Latest user authorized tests/build/phone update. Existing Unity 6000.6.3f1/Android/Main: relevant EditMode52completed/succeeded/no reported failures; PlayMode12/12passed,0failed/0skipped. Regression scope and jobs are in[street automation](street-automation.md#combined-validation--2026-10-04-current-accumulated-implementation). Actual menu,21-fan crowd, paired idle animation frames and seven-product Ready/Playing captures reviewed in ignored`Logs/Acceptance/Combined`; exact editor progress restored and Play stopped.
- Build`build-47e1c59fff`: **Succeeded**,277.796s,**0errors/3warnings**. Main-only Android development/IL2CPP ARM64. Warnings: Diagnostics Data recommends fuller debug symbols; obsolete Unity splash PVRTC plus uncompressed-logo fallback. These are recorded, not hidden errors or zero-warning claims. No package/toolchain install or second editor.
- APK`Builds/Android/HayChoriYPaty-street.apk`, archive`Builds/Android/Archive/HayChoriYPaty-0.2.5-code7.apk`: **114,272,726bytes (108.98MiB)**, package`com.haychoriypaty.game`,0.2.5/code7,minAPI26/targetAPI36,`arm64-v8a`,GameActivity. BuildReport998.76MiB includes separate debug outputs, not download size.
- SHA256:`99d78efd142a624e612259737664ab013a0667e41d8319a62e6733b3d296403c`. V2signature verified; same local Android Debug certificate as0.2.4 (SHA256`d2fc25710ab22385b7c6979159c0ef647e91672aa9f6a8672916e52df2e28b5e`), suitable for non-destructive`install -r`; not Play Store release signing.
- StreetAppIcon callback executed: generated adaptive icon/foreground/cream background XML are present, manifest application icon references`@mipmap/app_icon`, packaged`res/drawable-nodpi-v4/hay_chori_paty_logo.png` exactly matches original presentation PNG bytes/SHA`bdce6ed77abbcfca57bcb9676e887b70044da4c7d38626d0d726a586733fd247`. Actual phone-launcher mask rendering still pending.
- User reconnected Motorola Edge60Fusion`ZY22MBNWRB` and requested installation. Serial-targeted`adb install -r` returned **Success**; PackageManager confirms **0.2.5/code7**. Dedicated Unity playerprefs XML byte-identical before/after update, firstInstallTime2026-10-03 18:49:24 retained: no wipe/uninstall. GameActivity cold launch **Statusok**,777ms,PID15213 alive immediately after launch. Evidence in ignored`Logs/Acceptance/Combined/{summary.json,phone-prefs-before-install.xml,phone-prefs-after-install.xml}`. USB disconnected again before post-launch runtime log query; waiting query cancelled, no healthy-log/screenshot/native-touch/Salir/launcher-mask/performance claim. App installation and launch are complete; remaining functional/device review is separate.

## Historical Street0.2.4 — selected cover/logo intro (2026-10-04)

- Supplied cover/logo assets, 4.1-second unscaled reveal with one warm flash, native/desktop action gating until Ready; includes the earlier mural, 15 fan-clothing overlays and v1→v2 opening staff/speed migration. No new game mechanics, packages or scene changes.
- Focused art EditMode 11/11 passed; affected real-editor pointer PlayMode 12/12 passed (job `adfc5a956d4f48548c73f34aa2caec0d`). Earlier batch pointer failures are recorded in [status](../status.md), not counted as passing checks. Actual 1080×1920 Game-view intro and representative wardrobe captures reviewed; editor progress restored exactly and Main remains clean/stopped.
- Existing-editor MCP build `build-1970fbd5d5` succeeded 364.73s (actual BuildReport 364.70s), 0 errors / 3 warnings: diagnostic-symbol recommendation and two Unity-splash PVRTC/fallback notices. Main only; preserved Main/SampleScene Build Settings entries. No simultaneous editor.
- Rolling local artifact `Builds/Android/HayChoriYPaty-street.apk`: **106,121,029 bytes (101.20 MiB)**, package `com.haychoriypaty.game`, version **0.2.4/code6**, minimum API26 / target36, ARM64 IL2CPP, V2 signature verified. Debug/local build, not Play Store release signing. Historical hashes below do not describe this replaced file.
- SHA256: `50e7c191f7818bd6dae8c44e20c4007723d48057500a30c45266fb4508ed7d75`.
- Unity was safely restarted under user authorization; live MCP state/project/scene/hierarchy/console queries now work. Editor left open on clean Main, Play stopped.
- User-requested physical Motorola Edge60Fusion delivery: serial-targeted `adb install -r` returned **Success**; installed **0.2.4/code6** verified by PackageManager. GameActivity cold launch **Status ok**, 769ms; app process remained alive. No uninstall/data clear, rebuild or emulator. Foreground changed to another app before screen capture, so new native appearance/touch/performance remain unverified.

## Historical Street0.2.2 — Parrillero poses (2026-10-04)

- Original16-pose atlas and selected fuller-face/skin-matched portrait, visible Parrillero name.3/3focused art EditMode checks and1/1hire/speed PlayMode regression passed. No save/gameplay schema change.
- Real existing-editor MCP build build-69c0e0ea94 succeeded210.41s,0errors/3warnings (diagnostic-symbol recommendation and two Unity-splashPVRTC/fallback notices). APK67,471,601bytes (64.35MiB), package com.haychoriypaty.game0.2.2/code4,min26/target36/ARM64,V2signature verified. SHA256121d1b815a5dbc6976eeeb9256ce9c37f6167a1b2a5f75c766946bb7903fca0b.
- Rolling artifact Builds/Android/HayChoriYPaty-street.apk now contains this build; historical hashes below describe earlier files. Phone install/visual verification pending: authorized Motorola briefly reappeared then USB/adb absent; one existingADB restart did not restore it. No new components/data wipe.

## Historical Street0.2.1 — three-minute trial

`Builds/Android/HayChoriYPaty-street.apk` is a rolling local artifact: historical0.2.1/code3 built/installed; native past-goal continuation verified, complete deadline check pending. Historical hashes/results below describe0.2.0, not the current file after replacement. No package/toolchain/input change; install-r preserves the versioned save.

- Build `build-a71ad1b4b7`:Succeeded75.02s,0errors/4warnings (diagnostic symbols, uncompiled postprocessing notice and two splashPVRTC/fallback notices). APK70,044,678bytes (66.80MiB),min26/target36/ARM64,V2 signature verified. SHA256 `2ac35039d858cd4b0aa4b454eaa2737789e2c10840141f54e22c50e6056df477`.
- Real native install-rSuccess/launchStatusok; Ready preserved672coins/7staff/rate3.25. One Start tap, no purchases:60units/$972 (=672+60×5) with172s remaining and no result panel, proving goal24 no longer finishes Floresta early. Evidence ignored `Logs/Acceptance/ThreeMinuteTrial/`. Full deadline/result/save check pending; emulator is functional QA, not phone performance. Endpoint probe stillPlaying958sales/56s left: slow emulator wall time does not equal simulated time; no native deadline victory claimed.
- User then chose the connected physical Motorola Edge60Fusion. USB-target install-rSuccess and GameActivity launchStatusok/cold819ms; installed0.2.1/code3 verified. USB disconnected before foreground/screenshot query, so physical visual/touch/performance checks remain unverified. No data wipe; emulator no longer running.

## Historical Street0.2.0 — verified APK/emulator

Current gameplay authority: [street automation](street-automation.md). Same existing toolchain/AVD/input ownership as below; no dependencies or second Unity installed/launched.

- Build MCP final `build-9d977619d5` succeeded105.11s (first build `build-f16e1134d4`433.10s), **0 errors/52 warnings**. Forty-eight repeated SDK remote manifest/source-list connection warnings plus four diagnostic/postprocessing/splashPVRTC notices. Existing localSDK was sufficient; no downloads/install workaround. Actual reflected BuildReport and Unity LogEntries counts agree0errors/52warnings; MCPv10 read_console mislabels warnings as errors with this editor, so use actual counts/report before diagnosis.
- APK `Builds/Android/HayChoriYPaty-street.apk`: **84,269,076 bytes (80.37MiB)**, version0.2.0/code2, `com.haychoriypaty.game`, min26/target36, ARM64, V2 signature verified; debug/local build, not release signing. SHA256 `c1254fecc2ae01d1d32fbf03811c740547395fab2c52a25f4fc3fc6db78b4725`.
- Existing emulator-5554 install-r returned Success and GameActivity launch Statusok. Native Android drag reached0 and60, tap restored5, Start initiated the actual new game. Live crowd21 has999-unit orders and shows one-unit decrements; workers carry original chori sprite.
- Exactly one Speed5 tap and one Cook15 tap gave17sales/$65/team2/rate1.25/nextcosts10 and30:17×5−20=65. Actual round then won **24 units/$100**,24×5−20=100. No duplicate charges.
- Street editor validation16EditMode/9PlayMode is recorded in [status](../status.md); it is distinct from these real native Android interactions. Evidence stays ignored `Logs/Acceptance/StreetAndroid/`.
- Native Next unlockedNuevaChicago/3products/goal40. SeparatePaty11/Chori5 saved on pause; forced own-app restart restored100coins/2staff/speed1/unlocked1. Price tabs initially coveredHUD; moved to panel under title and9/9 regression passed; final APK rebuilt/installed; native product selection and visible/unobstructed HUD confirmed.
- Process log0 FATAL EXCEPTION/NullReference/MissingReference/IndexOutOfRange; optionalAssetPackManager/EGL/URP warnings exist, not a zero-error log.
- Physical phone absent in current adb inventory; earlier installation below was the old0.1.0 APK, not this update. Physical touch/FPS/thermal/other cutouts still unverified. Later-club scenery, audio and final polish pending.

## Historical0.1.0 scope
Deliver the existing two-product portrait prototype as a locally installable Android APK and run it in the existing visible emulator. Preserve gameplay, 2D cartoon reference, package dependencies, scene/meta identities and seven-product boundary. No Play Store publication or release signing.

## Implementation
- Unity 6000.6.3f1, bundled SDK/JDK/NDK, IL2CPP ARM64, minimum API26, application `com.haychoriypaty.game`.
- Build Main only via existing Unity MCP editor; do not launch a second editor or overwrite the preserved SampleScene build entry.
- Exactly one action owner per platform: native GameActivity IMGUI on Android player (no PollPointer), Input System bridge in Input-System-only desktop/editor (GUI render-only).
- Fit the 540×960 view within Screen.safeArea; share that transform with primary-touch hit testing, preserve portrait letterboxing.
- Reuse Asadito_Pixel_7a_API_36 (Google APIs x86_64 + libndk ARM64 translation), visible SwiftShader. No duplicated AVD, data wipe or install of new SDK components.

## Acceptance
- [x] Android build succeeds; APK signature, package, ABI and minimum SDK verified.
- [x] Safe-area geometry tests and affected pointer tests pass.
- [x] Existing emulator boots visibly; package installs and launches without fatal Unity/runtime errors.
- [x] Real emulator taps start a turn, buy staff/speed with earned coins, complete a turn and replay.
- [x] Reviewed emulator screenshots show reference-consistent portrait UI; buttons remain unobstructed.
- [x] Emulator remains running with game visible; report evidence and limits.

## Limits
Emulator ARM translation/software rendering is functional QA, not physical-phone touch, thermal/FPS certification or Unity-supported-device certification. Final art/audio/balancing and Play Store delivery remain separate.

## Evidence — 2026-10-03
- AndroidViewport EditMode **4/4 passed**, job `059678e9abc54279826b75b0d50813c8`; reference portrait, asymmetric cutout/navigation, side insets, invalid/zero dimensions.
- Affected FlorestaPointer PlayMode **3/3 passed**, job `04791fa77ba84246ba490660a24d7414`; actual queued mouse/touch start/hire/upgrade/replay and outside/drag rejection. These editor checks are not emulator/device inputs.

- First emulator run exposed duplicate speed purchase: served9/coins100 reflected two $24 charges after one upgrade tap plus hire. A bridge-only Android attempt did not start with the same adb tap. Use the already verified native GameActivity IMGUI path as sole Android owner; desktop/editor retains the bridge. Regression and final rebuilt APK validation completed below.

### Final delivery
- Final build `build-e95274f9a4`: **Succeeded**, 41.97 seconds, 0 errors / 4 warnings. APK **69,595,590 bytes (66.37 MiB)**; BuildReport769.82MiB includes separate debug outputs, not download size.
- APK V2 signature verified; package `com.haychoriypaty.game`, version0.1.0/code1, minAPI26/targetAPI36, `arm64-v8a`, GameActivity. Debug/local prototype, not Play Store release signing.
- SHA256: `94ae293c617e4dbcbbd3afef81b05383f3d99e6c111803e1f3cd5be567028fbc`.
- Final affected pointer suite **4/4 passed**, job `f82f79af68344b51b834d784a8d75c21`, including duplicate-GUI notification regression in editor; earlier geometry **4/4 passed**. Eight distinct targeted editor cases, not Android player tests.
- Reused visible AVD `Asadito_Pixel_7a_API_36`, adb `emulator-5554`, 1080×2400, API36, `libndk_translation.so`, SwiftShader. Real install-r/am-start succeeded. No new SDK packages/AVD or user-data wipe.
- Native adb taps started/replayed rounds, hired one seller and bought exactly one speed level. Final purchase screenshot: served4 / coins34 =16+4×18−30−24, two sellers. Final result: **12 delivered,0 departed,178 coins** =16+12×18−30−24. This confirms no duplicate charge.
- Inspected portrait UI/letterboxing on native1080×2400: top/cutout and bottom controls remain unobstructed. Screenshots/log evidence retained only in ignored `Logs/Acceptance/Android/{ready,purchases,victory}.png` and `runtime-logcat.txt`.
- Unity remains stopped on clean Main, Android active; preserved Main/SampleScene entries. Emulator left running with the game in the foreground on its Ready screen, without a timer running until the user starts.

### Observed limitations, not hidden passes
- Final build warnings: diagnostic symbol recommendation, editor uncompiled-postprocessing notice, obsolete PVRTC Unity splash logo and uncompressed splash fallback. The generated player IL2CPP code contains the current native-only Android input path; actual APK interactions verified it. No postprocessor code changed in this task.
- Final gameplay process log:0 `FATAL EXCEPTION` and0 observed NullReference/MissingReference/IndexOutOfRange exceptions. **Not a zero-error log**: one engine `AssetPackManager` ClassNotFound diagnostic (standalone APK uses bundled resources),4 emulator EGL capability/fallback errors, URP unsupported-cookie/postprocess notices. These did not prevent the recorded rounds. No Play Asset Delivery dependency added merely to suppress an optional-engine diagnostic.
- Cold boot initially showed a System UI ANR; Wait let startup finish. SwiftShader/ARM translation is slow and simulation can lag wall time; do not infer phone FPS from this AVD. Physical phone touch, other cutouts, pause/resume stress and thermal/FPS remain unverified.
- Installed Unity reflection marks X86_64 no longer supported; use ARM64 translation, not a forced obsolete ABI ([Unity removal notice](https://discussions.unity.com/t/platform-support-update-upcoming-magic-leap-x86-64-build-target-removal-in-unity-6-5/1706286)). Unity does not certify Android emulators as supported player platforms ([system requirements](https://docs.unity.com/en-us/engine/6000.5/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements)).

### Reproduce historical0.1.0 narrowly
Use the existing connected MCP editor: `manage_build` build/android, scenes `["Assets/Scenes/Main.unity"]`, development true, output `Builds/Android/HayChoriYPaty-prototype.apk`; poll its job. Do not start another Unity. For the already-installed bundled SDK, run the existing AVD visibly with `-gpu swiftshader_indirect -no-snapshot-load`; prefer a persistent exec/PTY session (a detached nohup launch did not survive this tool session). Then adb install-r and start `com.haychoriypaty.game/com.unity3d.player.UnityPlayerGameActivity`. Reuse an already-online emulator; never wipe it. Full suite is unnecessary for view/config-only changes.

### Physical phone installation — 2026-10-03
- User requested installation on the connected Motorola Edge60Fusion: adb reported AndroidAPI36 / arm64-v8a; explicit USB-target install-r returned Success and GameActivity launch Statusok (cold647ms). Existing data preserved; no uninstall or device settings changed.
- Phone disconnected before the subsequent process/foreground/screenshot query, so no physical-screen review, touch round or FPS validation claimed. Emulator evidence above remains distinct.

## Large parrilla and first-level economy — 2026-10-04 (build only)

User explicitly requests APK but no phone connection/install/launch. Main first level now fixed$5/no price slider, speed+10base percentage points for fixed$5, helperfixed$25 and1–4orders with completion/exit/replacement;180s preserved. Original broad shared iron-grill sprite with many chorizos/embers/bread; earlier native screenshots/results remain historical, not validation of this version.

- Real MCP build`build-4df2bd9cd6`:Succeeded363.106656s,0errors/3warnings; actualBuildReport agrees. Warnings only: diagnostics need symbols, obsolete Unity-splashPVRTC and uncompressed splash fallback.
- Ignored APK`Builds/Android/HayChoriYPaty-street.apk`:0.2.3/code5,57,681,379bytes; signatureV2 verified, packagecom.haychoriypaty.game,ARM64IL2CPP,min26,target36; SHA256`af50ac8961483c875191fa5ad4540484454ddf8037bb3e1e5e3ad2fcd471db90`.
- Targeted41/41EditMode (32simulation+9art) and11/11PlayMode passed; real1080x1920editor Ready/Playing/seven-product screenshots reviewed. Exact editor progress restored,Play stopped.
- No adb calls/emulator/phone install/launch performed. New native visual/performance certification not claimed. Existing generated performance-test outputs/folder meta ignored, all authored art/metas retained.


## Gameplay viewport follow-up — not yet built/installed (2026-10-04)

Latest source removes solid gameplay fit-letterboxes using a tall aspect-responsive logical canvas; targeted StreetArt33/33 and StreetPointer17/17 passed. Existing Motorola0.2.6/code8 predates this change. No Android export or installation performed for this follow-up; do not equate earlier gameplay screenshot with full-screen acceptance. Native layout/touch review remains pending; an install will interrupt any unsaved active round.

## Contadores translúcidos — 2026-10-25 (0.2.67/code69)

APK Android Development, Main-only IL2CPP/ARM64, Unity 6000.6.3f1. BuildPipeline succeeded, 0 errores/1 advertencia; package `com.haychoriypaty.game`, min API26/target36. ZIP íntegro, firma v2 verificada (Android Debug; no es release Play Store). APK: `/private/tmp/HayChoriYPaty-0.2.67-code69-translucent-counters.apk`, 384.540.991 bytes, SHA-256 `7db6d2c5560ce92c42df2d69b9f24f9af8e9fa19a988ebd0b98e760593c9375f`.

La fixture StreetArt terminó 213/230: todas las pruebas del nuevo HUD pasaron (11 niveles de catálogo, 5 formatos portrait y opacidad); las 17 fallas restantes son checks de importación de arte que esperan RGBA32 mientras la plataforma Android usa ETC2_RGBA8. No hubo captura de Game View física ni instalación en teléfono. La APK se compiló desde una copia aislada del working tree vigente, que contiene además otros cambios locales todavía no publicados; el commit acotado de esta entrega registra solo los contadores.

# Entrega Android — animación de personajes del barrio, 0.2.77/code79 (2026-10-30)

Unity 6000.6.3f1 BuildPipeline completó una APK Development, Main-only, IL2CPP/ARM64 desde el Editor activo en 425,9 s. Artefacto `Builds/Android/Archive/HayChoriYPaty-0.2.77-code79-hub-characters.apk`: 425.727.167 bytes, SHA-256 `70b1dcf743619122d579fab656ba957655eb0cc5cc1a179b424b3797ef6167b1`. Package `com.haychoriypaty.game`, versionName `0.2.77`, versionCode `79`, min API 26 / target API 36. ZIP íntegro, `zipalign -c -v 4` PASS, APK Signature Scheme v2 PASS; certificado Android Debug (no es release para Play Store). Manifiesto conserva desactivadas la colección de Firebase Analytics y la recolección de Analytics Ad-ID. No se instaló ni se hizo QA físico/performance. El APK se guarda fuera del control de versiones y no reemplaza entregas anteriores.

# Entrega Android — 2026-10-31: APK Development 0.2.81/code83
# Android — 2026-11-13: Luján/Boca kitchen parity, APK del commit `a947af1` (**BUILD Y ARTEFACTO PASS; GAMEPLAY INTEGRAL PENDIENTE**)

Unity 6000.6.3f1 BuildPipeline, Android no-Development, IL2CPP/ARM64, escenas `Assets/Scenes/Main.unity` y `Assets/Scenes/SampleScene.unity`. La primera pasada limpia (`build-16e34b38fc`, 760 s) se descartó porque Unity informó código sin compilar; después se pidió refresh/recompilación de scripts y se hizo la build final incremental `build-0293bf8887`: **Succeeded**, 14,43 s, **0 errores / 1 warning**. El log de la build final no contiene una nueva advertencia `uncompiled code changes`. Unity Console conserva el diagnóstico no bloqueante de Debug Symbols para Diagnostics Data (“requires Debug Symbols ... SymbolTable or Full”) y el warning de un asset URP; el build completó. La ventana quedó en `Main`, sin popup. Las preferencias locales de `GvhProjectSettings.xml`/`ProjectSettings.asset` se reemplazaron temporalmente por `HEAD` y se restauraron byte por byte tras el build.

APK local ignorada por Git: `Builds/Android/Archive/HayChoriYPaty-0.2.83-code85-a947af1-lujan-20261113.apk`, **389.224.888 bytes**, SHA-256 `897fff25aca961285380e64410b782fb7c0f3ba8c2e3ec606bbb576800e03bbe`. **PASS:** integridad ZIP, `zipalign -c -v 4`, `apksigner verify` (APK Signature Scheme v2) y `aapt`: `com.haychoriypaty.game`, `0.2.83`/code`85`, min API26/target API36, ABI `arm64-v8a`; metadata manifiesto desactiva Firebase Analytics y la colección Ad-ID. No tiene `debuggable` (no-Development). Firma Android Debug; no es release de distribución/Play Store.

**Pruebas Unity focalizadas PASS:** EditMode `LujanStartsWithAllSevenStationsAndRejectsEquipmentPurchases` y `BocaPricingAndStarterRosterAreOptInAndKeepLujanIdentity` (1/1 cada una); PlayMode `PeregrinacionBocaWorkerGridWithoutCategoryTabsCaptureAtPortrait` + `PeregrinacionStationsStartInstalledAndCannotBuyOrPlace` (2/2), incluyendo los 45 vasos Fernet sobre la mesa y delante del display. Pruebas de campaña completa, ganabilidad natural y humo en Android no se ejecutaron; el contrato sigue indicando PL7 `FAIL` y PL5/PL9 integral pendientes. APK no instalada ni lanzada.

# Android — 2026-11-12: APK limpia del commit 15b3fc7 (**BUILD E INSTALACIÓN PASS; SMOKE NOT_RUN**)
