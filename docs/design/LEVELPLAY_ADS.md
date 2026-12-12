# Anuncios recompensados con Unity LevelPlay — MULTIPLICAR

**Fecha:** 2026-12-07. **Estado actual:** pausado en Player; simulación disponible en Unity Editor. **Paquete:** `com.unity.services.levelplay` 9.7.1 (estable, Unity 6.6).
Alcance: el botón **MULTIPLICAR** (Chulengo y cierre de Tower Defense) muestra un anuncio recompensado y recién con la recompensa aplica el multiplicador que ya existía. No cambia multiplicadores, niveles, diseño, economía ni otra mecánica.

## Pausa de publicación — 2026-12-11 (vigente)

Los Player (incluido Development) no crean proveedor ni llaman a LevelPlay desde el juego y no muestran MULTIPLICAR. COBRAR (Chulengo) y los tickets base (TD) siguen disponibles sin anuncio; no se ajustan importes ni se recortan cobros pendientes ya confirmados. Editor conserva el simulador para QA. El paquete nativo sigue como dependencia: comprobar manifiesto y ausencia de actividad del proveedor en dispositivo antes de distribuir. La configuración y el flujo reales descritos abajo son antecedentes, no una instrucción para habilitarlos.

Para reabrir se requiere decidir privacidad/menores, verificar consentimiento y datos del SDK, y autorizar el cambio. Si la recompensa se hace autoritativa, acreditarla con confirmación autenticada del proveedor en backend, ligada al jugador y deduplicada por evento. No usar callback cliente como única evidencia.

## Configuración histórica (Android)

| Dato | Valor |
|---|---|
| App Key | `2a4dfa165` |
| Ad Unit ID | `wlx7gqwwfpko8qox` |
| Ad Unit Name | `MultiplicarMonedas` |
| Formato | Rewarded |
| Reward | `Multiplicador` × 1 (informativo: el juego no lo lee; el multiplicador es el existente) |

Los identificadores viven en `Assets/Scripts/Ads/AdsSettings.cs` (no son secretos).

## Cómo funciona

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

## Modos

| Modo | Cuándo | Comportamiento |
|---|---|---|
| `Simulated` | Editor, o build de desarrollo fuera de Android | anuncio falso (~1,3 s) que premia |
| `AndroidTest` | Android, build de **desarrollo** | LevelPlay real + `is_test_suite=enable` + logs de adaptadores |
| `Production` | Android, build normal | LevelPlay real |
| `Disabled` | otras plataformas, build normal | MULTIPLICAR muestra "anuncio no disponible" |

### Integration Test Suite

En `AndroidTest` se activa el metadato `is_test_suite` y `AdsManager.LaunchIntegrationTestSuite()` abre la suite. Para que se abra sola tras iniciar el SDK en un build de desarrollo, agregar el define `HCYP_LEVELPLAY_TEST_SUITE` (Player Settings → Scripting Define Symbols) **solo** en esos builds.

## Privacidad, consentimiento y COPPA

- Por defecto es conservador: sin consentimiento GDPR (`false` hasta que alguien lo otorgue), "no vender" activado (CCPA), y COPPA según `AdsSettings.ChildDirectedApp`.
- `AdsSettings.ChildDirectedApp = false` es **provisorio**: la decisión de si el juego está dirigido a menores de 13 es legal/editorial y la tiene que tomar el responsable. Si es `true`, se marca COPPA en LevelPlay, `is_child_directed`, se excluye el Advertising ID y se exige usar solo redes certificadas para Familias.
- Falta un formulario de consentimiento (CMP, p. ej. Google UMP) que escriba `AdsPrivacy.Consent` / `DoNotSell`; el código ya lo lee antes de cada inicialización.

## Meta Audience Network (preparado, inactivo)

LevelPlay la media sin código extra. Para activarla: instalar el adaptador de Meta desde **Ads Mediation → Network Manager**, correr el Android Resolver, cargar App ID y Placement ID de Meta en el dashboard de LevelPlay y poner `AdsSettings.MetaAudienceNetworkEnabled = true` (solo informa en logs). Revisar antes sus requisitos de privacidad/Familias.

## QA hecha

- Compilación del proyecto sin errores.
- EditMode `AdsControllerTests` (12): premio una sola vez, premio tras el cierre, cierre sin premio, premio duplicado, segundo toque ignorado, fallo al mostrar, sin relleno, reintento con backoff, sin conexión, fallo de inicialización, callback que lanza excepción.
- PlayMode adaptados con anuncio simulado instantáneo: Chulengo por puntero (`StreetPointerTests`) y cierre TD con figuritas (`TowerDefensePlacementViewTests`).
- No probado: anuncios reales en dispositivo (requiere los pasos externos de abajo).

## Pasos externos pendientes (no se pueden hacer desde el código)

1. **Network Manager:** *Ads Mediation → Network Manager* → instalar los adaptadores de las redes elegidas (Unity Ads / ironSource como base; Meta más adelante) y correr *Assets → External Dependency Manager → Android Resolver → Resolve*. Revisar que no choque con el EDM de Firebase ni con `Assets/Plugins/Android/mainTemplate.gradle`.
2. **Dashboard LevelPlay:** confirmar la app Android, el ad unit `MultiplicarMonedas` (rewarded, ID `wlx7gqwwfpko8qox`), activar las redes y registrar dispositivos de prueba.
3. **Permiso AD_ID / `ACCESS_NETWORK_STATE`:** revisar *Ads Mediation → LevelPlay Mediation Settings → Declare AD_ID permission* y la declaración en Play Console.
4. **Legal:** decidir `ChildDirectedApp`, agregar el formulario de consentimiento, política de privacidad y la sección *Seguridad de los datos* / *Familias* en Play Console.
5. **Prueba en dispositivo:** build de desarrollo Android (con `HCYP_LEVELPLAY_TEST_SUITE`) para validar con la Integration Test Suite; después un build normal. El APK solo se genera si se pide.
