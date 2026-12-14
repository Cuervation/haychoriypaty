# Ingreso en iPhone con Apple y Google — contrato

Fecha: 2026-12-12. **Estado: contrato aprobado en su alcance (Apple y Google en iOS); nada de esto está implementado ni probado.** Extiende [firebase-player.md](firebase-player.md), que sigue rigiendo el gate, la sesión, el guardado, la sincronización y el aislamiento por UID. Acá solo está lo que cambia.

## Alcance

- Pedido del usuario: en iPhone se puede ingresar con **Apple** o con **Google**.
- Android conserva Google como único ingreso. No se agrega Apple en Android ni se exige Service ID.
- Fuera de alcance: vincular o fusionar cuentas, anuncios en iOS, publicación en App Store, economía y gameplay.

## Punto de partida (verificado en el código, 2026-12-12)

- Hay app iOS de Firebase configurada (`iosAppId`, `iosApiKey`, `iosClientId`, `Assets/GoogleService-Info.plist`), puente `Assets/Plugins/iOS/GoogleSignInBridge.mm` y `Assets/Editor/FirebaseIOSBuildGuard.cs`. Los archivos iOS están sin commitear.
- `FirebasePlayerSession` solo acepta `google.com` (`IsGoogleUser`) y `firebase/firestore.rules` exige `sign_in_provider == 'google.com'`.
- No existe borrado de cuenta. Las reglas niegan borrar `state/current`, `operations` y `matches`.
- `Firebase.Auth.dll` del proyecto no muestra ningún método para revocar tokens.
- Hay Xcode 26.6 e iOS Build Support; `appleDeveloperTeamID` está vacío y no se encontró CocoaPods en el PATH.
- **Sin evidencia** de build Xcode ni de ingreso con Google en un iPhone real. La [auditoría iOS del 2026-10-22](firebase-player.md#auditoría-ios--2026-10-22) es anterior al puente y a la configuración actuales.

## Requisitos previos (los hace el usuario)

1. Apple Developer Program pago y Team ID.
2. Capacidad «Sign in with Apple» en el App ID `com.haychoriypaty.game`.
3. Consola Firebase: activar el proveedor Apple y cargar Team ID, Key ID y clave `.p8` (necesarios para revocar). La clave nunca entra al repositorio ni al chat.
4. iPhone real y una cuenta de Apple de prueba.

## Identidad

- Sesión válida: usuario no anónimo con `google.com` en cualquier plataforma, o con `apple.com` en iOS. Un único criterio reemplaza a `IsGoogleUser`.
- La clave del jugador sigue siendo el UID; nunca el correo.
- Apple y Google **no se unen desde el juego**. Con correos distintos u ocultos son dos partidas. Con el mismo correo, Firebase puede unirlas en un UID o rechazar el ingreso, según la configuración de cuentas del proyecto: revisarla en la consola antes de implementar y probar ese caso. Un rechazo muestra un mensaje que pide entrar con el método usado antes, sin crear ni pisar progreso.
- Quien empieza con Apple en iPhone no puede recuperar esa partida en Android. Es una limitación conocida de este alcance.

## Ingreso con Apple

- Puente nativo propio en `Assets/Plugins/iOS/` con `AuthenticationServices`; sin plugin ni dependencia nueva.
- Nonce aleatorio por intento: su SHA-256 va a Apple y el valor original a Firebase (`OAuthProvider.GetCredential("apple.com", …)`).
- El postproceso iOS agrega la capacidad/entitlement. Token, nonce, código y correo no se registran ni se guardan.
- El nombre y el correo pueden faltar o ser de reenvío (`privaterelay.appleid.com`). El juego no depende de ellos.
- Cancelar vuelve al ingreso sin error. Sin red, timeout y fallo se comportan como hoy con Google.

## Pantallas

- Boletería en iOS: botón de Apple según las guías de Apple, con el mismo tamaño y jerarquía que el de Google. Es una excepción a `DrawStandardButton`, como el botón de Google.
- Los textos nombran el método en curso («ABRIENDO APPLE…», «APPLE ESTÁ TARDANDO»). Los que hoy dicen «Google» sin un método en curso pasan a ser neutros («Tu cuenta»).
- Perfil, vinculación y conflicto muestran el correo si existe; si no, «Cuenta Apple».

## Borrar la cuenta

- Acción «ELIMINAR CUENTA» en MI PERFIL, con confirmación que avisa que se borra el progreso y no se puede deshacer. Solo con conexión.
- Exige volver a ingresar antes de borrar. Orden: datos remotos → revocación de Apple (si la cuenta lo usa) → usuario de Firebase Auth → datos locales de ese UID, incluidos sus respaldos y el progreso legacy asociado.
- Un fallo parcial no muestra éxito y se puede reintentar sin error. No toca datos de otros UID.
- Datos remotos: `players/{uid}/state/current`, `operations`, `matches` y las filas propias históricas de `leaderboard` y `levelLeaderboards`.
- Reglas: permitir **solo borrar** lo propio, con ingreso reciente. Los rankings siguen cerrados para leer y escribir.
- Revocación: con el SDK nativo de Firebase desde el puente iOS, usando la misma app de Firebase que crea Unity (**a comprobar**); alternativa, la API REST de Identity Toolkit.
- Apple exige el borrado en iOS. Google Play también pide borrado de cuenta: activarlo en Android queda **pendiente de decisión**.

## Reglas de Firestore

`owner(uid)` acepta `google.com` y `apple.com`. Publicarlas requiere autorización específica y repetir las pruebas de `tools/firebase/rules-tests.mjs` en el emulador. No se cambian colecciones, índices ni forma de los documentos.

## Decisión pendiente

- **Jugar sin cuenta.** Hoy el ingreso es obligatorio. Apple puede rechazarlo (regla 5.1.1(v)) si la cuenta casi solo sirve para guardar el progreso. Este contrato no lo cambia: hasta que el usuario decida, se mantiene el ingreso obligatorio y el riesgo queda abierto.

## Etapas y aceptación

Todos los criterios son obligatorios para dar por terminada su etapa. Estado actual: **NOT_RUN**.

**A. Google en iPhone (antes de sumar Apple)**
- [ ] A1. Unity genera el proyecto Xcode y la app firmada se instala en un iPhone.
- [ ] A2. Ingreso con Google → UID de Firebase, guardado remoto y local, y recuperación al reabrir.

**B. Apple**
- [ ] B1. Primer ingreso y reingreso con Apple en iPhone, con el mismo UID y progreso.
- [ ] B2. Funciona con correo oculto y sin nombre.
- [ ] B3. Cancelar, sin red y timeout se resuelven sin trabar la pantalla.
- [ ] B4. Cambiar entre una cuenta Apple y una Google no mezcla progreso.
- [ ] B5. Caso «mismo correo» probado y documentado.
- [ ] B6. Reglas en emulador: Apple y Google acceden a lo propio; anónimo y ajeno, denegado.
- [ ] B7. Android sin botón de Apple y con el ingreso de Google sin cambios; pruebas EditMode de sesión en verde.

**C. Borrado de cuenta**
- [ ] C1. Borrar con cada método deja sin datos remotos, locales ni usuario de Auth.
- [ ] C2. Tras borrar con Apple, el permiso desaparece en Ajustes del iPhone.
- [ ] C3. Corte a mitad del borrado: no informa éxito y el reintento termina.
- [ ] C4. Reglas en emulador: no se puede borrar lo ajeno ni sin ingreso reciente; rankings cerrados.

## Referencias

- [Reglas de revisión de Apple](https://developer.apple.com/app-store/review/guidelines/) (4.8 y 5.1.1(v))
- [Firebase para Unity con Apple](https://firebase.google.com/docs/auth/unity/apple)
- [TN3194: borrado de cuentas y revocación](https://developer.apple.com/documentation/technotes/tn3194-handling-account-deletions-and-revoking-tokens-for-sign-in-with-apple)
