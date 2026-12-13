# Anuncios recompensados con Unity LevelPlay — MULTIPLICAR

**Fecha:** 2026-12-07. **Estado actual:** pausado en Player; simulación disponible en Unity Editor. **Paquete:** `com.unity.services.levelplay` 9.7.1 (estable, Unity 6.6).
Alcance: el botón **MULTIPLICAR** (Chulengo y cierre de Tower Defense) muestra un anuncio recompensado y recién con la recompensa aplica el multiplicador que ya existía. No cambia multiplicadores, niveles, diseño, economía ni otra mecánica.

## Pausa de publicación — 2026-12-11 (vigente)

La pausa original también ocultaba MULTIPLICAR. La interfaz vuelve a mostrarlo para todas las edades en la elección de premio de Chulengo y en el cierre de TD cuando hay tickets para multiplicar, aunque los anuncios reales estén apagados. Si no se puede iniciar un anuncio, tocarlo muestra «ANUNCIO NO DISPONIBLE»: no entrega extra ni bloquea COBRAR o los tickets base. No se ajustan importes ni se recortan cobros pendientes ya confirmados.

Los Player de la configuración actual (incluido Development) no crean proveedor ni llaman a LevelPlay desde el juego. Editor conserva el simulador para QA. El paquete nativo sigue como dependencia: comprobar manifiesto y ausencia de actividad del proveedor en dispositivo antes de distribuir. La configuración y el flujo reales históricos descritos abajo no son una instrucción para habilitarlos.

Para reabrir se requiere decidir privacidad/menores, verificar consentimiento y datos del SDK, y autorizar el cambio. Si la recompensa se hace autoritativa, acreditarla con confirmación autenticada del proveedor en backend, ligada al jugador y deduplicada por evento. No usar callback cliente como única evidencia.

### Público de todas las edades — 2026-12-13

El juego y el cobro base siguen disponibles para todos. La ruta preparada para anuncios reales en Android requiere **opt-in de build** (`HCYP_LEVELPLAY_ANDROID_FAMILY_REWARDED`, apagado por defecto) y un contexto de sesión explícito: elegibilidad adulta verificada con consentimiento afirmativo propio, o elegibilidad de menor verificada con autorización confirmada de su adulto responsable. Edad desconocida, sesión restringida o autorización ausente/negada: no se inicializa el SDK desde el juego ni se piden anuncios. No se infiere la edad de Google ni se conserva fecha de nacimiento ni se reutilizan preferencias viejas.

Se conserva el retiro de AD_ID/AdServices del manifiesto. La ruta de LevelPlay usa señales conservadoras para Familias en ambas ramas, transmite el opt-out de identificador y venta y marca Unity Ads como no conductual antes de inicializar. Comprueba la revisión de sesión antes de inicializar, cargar, mostrar o aceptar recompensas. La autorización del adulto responsable no se transmite como consentimiento GDPR positivo del menor. Un contexto habilitado precarga antes de que se toque MULTIPLICAR; revocarlo descarta de inmediato el proveedor del juego. El cierre, la expiración o el cambio de cuenta no conservan la autorización. Falta verificar en dispositivo el comportamiento interno del SDK tras revocación.

**Aún no habilitar el define ni publicar:** falta conectar el flujo neutral de edad, consentimiento y autorización del adulto responsable; verificar las redes y versiones de SDK certificadas, privacidad y formato recompensado apto para público mixto; y probar recompensa en Android. Esa preparación no equivale a que los anuncios reales ya estén activos.

Inventario local Android: núcleo de mediación `com.unity3d.ads-mediation:mediation-sdk:9.7.0`, adaptador Unity Ads `5.17.0` y dependencia de identificador `18.1.0`; el manifiesto sigue retirando el permiso correspondiente. Un adaptador local no demuestra qué redes se sirven en producción ni que todos los SDKs tengan condición para menores. Revisar el manifiesto y las dependencias resueltas del candidato, las redes del tablero y la política de [Familias de Play](https://support.google.com/googleplay/android-developer/answer/9893335) antes de habilitar. No se agregó una CMP ni se modificó el tablero.

## Configuración histórica (Android)

| Dato | Valor |
|---|---|
| App Key | `2a4dfa165` |
| Ad Unit ID | `wlx7gqwwfpko8qox` |
| Ad Unit Name | `MultiplicarMonedas` |
| Formato | Rewarded |
| Reward | `Multiplicador` × 1 (informativo: el juego no lo lee; el multiplicador es el existente) |

Los identificadores viven en `Assets/Scripts/Ads/AdsSettings.cs` (no son secretos).

## Cómo funcionaba el flujo anterior

Archivos en `Assets/Scripts/Ads/` (namespace `HayChoriYPaty.Ads`) y `Assets/Scripts/UI/StreetView.Ads.cs`:

- `AdsManager` — `MonoBehaviour` persistente (`DontDestroyOnLoad`, se crea solo antes de cargar la escena). Inicializa LevelPlay al arrancar el juego, precarga el anuncio y avanza el controlador cada frame. Silencia el audio mientras el anuncio está en pantalla.
- `AdsController` — máquina de estados independiente de la plataforma: una sola solicitud a la vez, callback de recompensa como máximo una vez, reintentos con backoff (init 5/15/30/60/120 s; carga 5/10/20/40/60 s), chequeo de conexión, timeout de 12 s si el anuncio no arranca y **ventana de gracia de 5 s** después de `OnAdClosed` por si `OnAdRewarded` llega tarde.
- `LevelPlayRewardedProvider` — API actual de LevelPlay (`LevelPlay.Init`, `LevelPlayRewardedAd`, `OnAdRewarded`…), no la vieja de IronSource.
- `SimulatedRewardedProvider` — anuncio falso para el Editor y los tests (premia, premia tras cerrar, cierra sin premio, falla al mostrar, sin relleno, falla al iniciar).
- `AdsPrivacy` — consentimiento / "no vender" / COPPA, enviados a LevelPlay **antes** de `Init`.

### Qué pasa al tocar MULTIPLICAR

1. Se pide el anuncio. Si no está listo (sin conexión, sin relleno, SDK sin iniciar) aparece un cartel breve y **no** pasa nada más: la persona sigue cobrando lo base (COBRAR / "N TICKETS").
2. Mientras hay un anuncio en curso el botón queda deshabilitado (no se duplican anuncios ni premios).
3. **Chulengo:** se guarda la posición de la aguja al tocar; con `OnAdRewarded` se llama a `TrySelectVictoryRewardMultiplierAtPosition` con esa posición. Sin premio el importe base no cambia.
4. **Tower Defense:** con `OnAdRewarded` se llama a `TryMultiplyCurrentTowerDefenseTickets` (sortea la figurita y acredita solo la diferencia, idempotente). Sin premio sigue la pantalla "Ready" con los tickets base.
5. Si el premio llega después del cierre, se aplica igual (siempre que la pantalla siga esperando la decisión). Un premio duplicado o tardío sin solicitud activa se ignora.

El juego se puede jugar normal sin anuncios: nada del flujo normal depende del SDK.

## Modos históricos (no vigentes en Android)

| Modo | Cuándo | Comportamiento |
|---|---|---|
| `Simulated` | Editor, o build de desarrollo fuera de Android | anuncio falso (~1,3 s) que premia |
| `AndroidTest` | Android, build de **desarrollo** | LevelPlay real + `is_test_suite=enable` + logs de adaptadores |
| `Production` | Android, build normal | LevelPlay real |
| `Disabled` | otras plataformas, build normal | MULTIPLICAR muestra "anuncio no disponible" |

### Integration Test Suite

En `AndroidTest` se activa el metadato `is_test_suite` y `AdsManager.LaunchIntegrationTestSuite()` abre la suite. Para que se abra sola tras iniciar el SDK en un build de desarrollo, agregar el define `HCYP_LEVELPLAY_TEST_SUITE` (Player Settings → Scripting Define Symbols) **solo** en esos builds.

## Privacidad del cliente anterior (referencia, no reutilizar sus valores)

- Por defecto es conservador: sin consentimiento GDPR (`false` hasta que alguien lo otorgue), "no vender" activado (CCPA), y COPPA según `AdsSettings.ChildDirectedApp`.
- `AdsSettings.ChildDirectedApp = false` es **provisorio**: la decisión de si el juego está dirigido a menores de 13 es legal/editorial y la tiene que tomar el responsable. Si es `true`, se marca COPPA en LevelPlay, `is_child_directed`, se excluye el Advertising ID y se exige usar solo redes certificadas para Familias.
- Falta un formulario de consentimiento (CMP, p. ej. Google UMP) que escriba `AdsPrivacy.Consent` / `DoNotSell`; el código ya lo lee antes de cada inicialización.

La ruta nueva de público mixto no consulta esas preferencias ni usa `ChildDirectedApp`: requiere un contexto de sesión conforme a la sección vigente.

## Meta Audience Network (preparado, inactivo)

LevelPlay la media sin código extra. Para activarla: instalar el adaptador de Meta desde **Ads Mediation → Network Manager**, correr el Android Resolver, cargar App ID y Placement ID de Meta en el dashboard de LevelPlay y poner `AdsSettings.MetaAudienceNetworkEnabled = true` (solo informa en logs). Revisar antes sus requisitos de privacidad/Familias.

## QA hecha

- 2026-12-13: tras conectar la precarga y revocación de sesión, `AdsControllerTests` **28/28** en la misma copia aislada con target Android. No se habilitó el define, no se guardaron cambios en los paneles y no se generó otra APK. La prueba real sigue pendiente.
- 2026-12-13: `AdsControllerTests` **27/27** en EditMode (Unity 6000.6.3f1, target Android, copia aislada), incluyendo matriz de elegibilidad familiar, reset de sesión y recompensa. Revisión estática independiente de render, toque y cobro base en ambas pantallas; no se hizo prueba visual de esta restauración ni APK/teléfono.

Validaciones históricas de la integración anterior:

- Compilación del proyecto sin errores.
- EditMode `AdsControllerTests` (12): premio una sola vez, premio tras el cierre, cierre sin premio, premio duplicado, segundo toque ignorado, fallo al mostrar, sin relleno, reintento con backoff, sin conexión, fallo de inicialización, callback que lanza excepción.
- PlayMode adaptados con anuncio simulado instantáneo: Chulengo por puntero (`StreetPointerTests`) y cierre TD con figuritas (`TowerDefensePlacementViewTests`).
- No probado: anuncios reales en dispositivo (requiere los pasos externos de abajo).

## Referencia: pasos externos de la integración anterior

Para la reapertura no usar esta lista como aprobación de redes, formato o privacidad. Aplican primero los requisitos vigentes de público de todas las edades de arriba.

1. **Network Manager:** *Ads Mediation → Network Manager* → instalar los adaptadores de las redes elegidas (Unity Ads / ironSource como base; Meta más adelante) y correr *Assets → External Dependency Manager → Android Resolver → Resolve*. Revisar que no choque con el EDM de Firebase ni con `Assets/Plugins/Android/mainTemplate.gradle`.
2. **Dashboard LevelPlay:** confirmar la app Android, el ad unit `MultiplicarMonedas` (rewarded, ID `wlx7gqwwfpko8qox`), activar las redes y registrar dispositivos de prueba.
3. **Permiso AD_ID / `ACCESS_NETWORK_STATE`:** revisar *Ads Mediation → LevelPlay Mediation Settings → Declare AD_ID permission* y la declaración en Play Console.
4. **Legal:** decidir `ChildDirectedApp`, agregar el formulario de consentimiento, política de privacidad y la sección *Seguridad de los datos* / *Familias* en Play Console.
5. **Prueba en dispositivo:** build de desarrollo Android (con `HCYP_LEVELPLAY_TEST_SUITE`) para validar con la Integration Test Suite; después un build normal. El APK solo se genera si se pide.
