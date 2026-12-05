# QA funcional — integridad, sesión y persistencia

**Alcance de esta sección:** revisión focalizada de Mercado/liquidación, ledger/outbox, autenticación Firebase, conflictos offline y publicación de ranking. **No es** una certificación funcional del juego completo. Checkout: `/Users/celestino/HayChoriYPaty`; Unity objetivo declarada por proyecto `6000.6.3f1`.

## Método y límites

- Contraste estático actual: `Assets/Scripts/Cloud/FirebasePlayerSession.cs`, `PlayerLocalRepository.cs`, `FirestorePlayerRepository.cs`, `Assets/Scripts/Core/StreetGame.cs`, `firebase/firestore.rules`, contrato `specs/features/firebase-player.md` y `specs/features/market-fridge.md`.
- El Lead ejecutó el **emulador aislado** para commits y consultas de ranking sintéticos. **NOT_RUN** en cliente Android: partidas, transacción contra backend vivo, reconexión/crash, dos dispositivos, login/logout y consulta de ranking real. No se usaron credenciales ni se hizo deploy.
- Por tanto, los mecanismos descritos a continuación son evidencia de implementación, no pruebas de aceptación actuales. Que exista una prueba histórica con un nombre dado tampoco demuestra que su escenario pasó hoy.

## Hallazgos

### QA-INT-01 — Denegación documentada al liquidar derrota Tower Defense v2

- **Estado del ensayo del Lead:** FAIL con reglas exactas de HEAD (8 rechazos); PASS con el arreglo local preexistente (8 aceptaciones homólogas); retest contra reglas activas y teléfono **BLOCKED**. Ver evidencia [HEAD](evidencia/firestore-head.txt), [local](evidencia/firestore-local.txt) y [motivo](evidencia/firestore-head-motivo.txt).
- **Categoría / pantalla:** QA, sesión/Firebase; resultado de partida / panel CUENTA. Afecta Camioneros ID9, Los Redondos ID10, La Renga ID13 y Peregrinación ID14, en victoria y derrota según la evidencia registrada.
- **Observado:** el contrato documenta el Motorola con APK `0.2.83/code85`: `stage=firestore-commit`, `FirestoreException`, `PermissionDenied` después de una derrota Tower Defense. El log del Motorola acredita una escritura rechazada. En esta auditoría Firestore Emulator 1.19.8 también devolvió 403 por máximo de 1000 expresiones para victoria y derrota sintéticas de cada TD con HEAD; el archivo local preexistente aceptó esos ocho casos. No fue inferencia a partir del código de error. Ver `specs/features/firebase-player.md:297-305`.
- **Causa reportada:** evaluación de reglas Firestore superaba el límite de expresiones para matches TD con ranking v2; el cambio local difiere la comprobación de las listas a la regla del recibo atómico. El archivo actual `firebase/firestore.rules:99-139` muestra la nueva ubicación de la validación. El mismo contrato dice explícitamente que el arreglo local está **pendiente de desplegar** (`:303`) y que la validación de emulador no incluyó deploy ni dispositivo (`:305`). La publicación de reglas/índices v2 del 30-Nov (`:292`) precede y no prueba la publicación de este cambio. **No se verificó el estado de reglas de producción el 1-Dic**: no afirmar que producción esté arreglada ni que siga rota a partir solo de la copia local.
- **Resultado esperado:** una operación terminal válida (resultado, estado, recibo y, si corresponde, match) se acepta una sola vez en su transacción atómica; no pierde el progreso local ni deja al usuario sin salida.
- **Riesgo / severidad:** **Crítico / P0 de publicación si el usuario sigue en build/reglas afectados**: falla sincronización de resultados, no basta un dry-run para detectar límites de expresiones por escritura real. Prioridad P0; alcance de producción actual sin confirmar.
- **Reproducción segura pendiente:** Rules Emulator aislado con las reglas **exactas que se vayan a publicar**, usando registro anonimizado/sintético autorizado de derrota/victoria TD ranking v2 y matriz negativa de listas; después de autorización específica, comparar la huella/lectura de reglas desplegadas y reintentar en dispositivo manteniendo el mismo outbox. Nunca reenviar el match de QA a la cuenta real de jugador.
- **Complejidad / regresión:** media; mover predicados entre reglas cambia el costo de evaluación y el punto de lectura `getAfter`. Riesgo alto si se reduce la validación o se rompe el vínculo match/recibo/estado; verificar orden atómico y rechazos malformados.

### QA-INT-02 — Arquitectura durable/idempotente implementada; garantías no certificadas en runtime

- **Estado:** NOT_RUN para crash/red real; se documenta únicamente la estructura del código.
- **Categoría / pantallas:** persistencia de cuenta, compra de Mercado, liquidación, historial/ranking.
- **Evidencia:** `PlayerLocalRepository.Commit` valida el snapshot, agrega operación UUID a un envelope con snapshot/outbox, y hace flush + reemplazo antes de retornar éxito (`Assets/Scripts/Cloud/PlayerLocalRepository.cs:91-111`). El ACK retira únicamente la cabeza de cola (`:115-123`). `FirestorePlayerRepository.CommitAsync` utiliza transacción: reconoce recibo idéntico, compara revisión y crea state+receipt+match conjuntamente (`Assets/Scripts/Cloud/FirestorePlayerRepository.cs:34-91`). `FirebasePlayerSession.SyncPending` procesa en orden, hasta ocho operaciones, registra ACK solo al volver el commit y distingue conflicto, error permanente y transitorio con backoff (`FirebasePlayerSession.cs:263-303`). El contrato define CAS, UUID estable y no-fusión de ramas offline en `specs/features/firebase-player.md` (secciones “Outbox” y “Restricción segura para dos celulares offline”).
- **Resultado esperado:** compra/debitación/equipamiento, liquidación y recibo se recuperan sin doble crédito/débito tras timeout o relanzamiento; ramas offline divergentes se aíslan, no se suman.
- **Límite objetivo:** inspección estática confirma estructura implementada, **no** durabilidad real de filesystem en abrupto cierre, retry de cliente Firebase, resultado de callback tardío, atomicidad visible en Android, carga de batería/datos, ni resolución UX de conflicto. Los tests unitarios locales/mock no sustituyen estas pruebas.
- **Prioridad:** P1 aceptación de la versión comercial tras desbloquear P0; complejidad media/alta; regresión alta sobre ingresos, inventario y recuperación.
- **Plan mínimo:** harness hermético con repositorio temporal (sin copiar datos reales), inyectar fallo antes/después de flush/reemplazo, timeout tras commit remoto y relanzamiento con mismo UUID; verificar una sola revisión/receipt y conservar backup. Dos perfiles/dispositivos de QA aislados, desconectar/reconectar y demostrar conflicto explícito con ambas copias preservadas.

### QA-INT-03 — Diferencia local de reglas debe resolverse frente al entorno productivo

- **Estado:** BLOCKED para aceptación del Firebase activo; la comparación local es directa, la inspección remota del estado actual está fuera de este encargo.
- **Categoría:** backend, progreso terminal en la nube.
- **Hecho:** `git status` ya mostraba `firebase/firestore.rules` y `specs/features/firebase-player.md` modificados antes de esta revisión; no son archivos de mi propiedad y no los alteré. El diff local mueve verificaciones de `salesByProduct`, `hiresByRole`, `stockConsumed` de `validMatch` a `linkedMatch`. La anotación fechada en el contrato explica el incidente y marca su corrección como no desplegada. No se debe inferir el contenido que está desplegado, su procedencia o su compatibilidad con APK instalada a partir del working tree.
- **Resultado esperado:** el cliente de publicación usa reglas e índices verificados después de cada cambio a reglas; la matriz de resultados permite commit de los esquemas actualmente soportados y rechaza claves extra/tipos inválidos sin exceder las restricciones del evaluador.
- **Riesgo/prioridad:** P0 si la denegación documentada afecta la release actual; antes de decidir publicación, obtener evidencia de lectura de reglas e índice remotos más transacción de aceptación en emulador. Complejidad baja-media para comparar; regresión alta para seguridad y sync.

### QA-INT-04 — Error terminal bloquea jugabilidad deliberadamente para no continuar con datos inseguros

- **Estado:** NOT_RUN para reejecución visual/interactiva; política descrita por código.
- **Hallazgo / matiz:** al error permanente de sincronización, `HandlePermanentSyncFailure` vuelve al hub, abre CUENTA y muestra mensaje genérico conservando el progreso (`FirebasePlayerSession.cs:305-312`). La liquidación ocurre una sola vez y se detiene si el intento sigue activo o la persistencia no confirma (`StreetGame.cs:432-444`). `SuspendPlayer` bloquea los comandos y puede retener la simulación en memoria si guardar falla (`StreetGame.cs:1162-1175`). Esto es un fail-closed de seguridad de economía, pero puede parecer bloqueo sin remedio al jugador cuando el error persistente (como PermissionDenied histórico) no es transitorio.
- **Esperado:** comunicación accionable (reintentar sesión/sync, conservar estado) sin permitir jugar una rama ya rechazada, y sin afirmar sincronización hasta confirmación.
- **Prioridad:** P1 de UX/soporte, subordinada a resolver el rechazo raíz. No se etiqueta como bug extra: el bloqueo es la consecuencia prevista de la política del contrato; verificar mensajes y recuperación de la ruta una vez corregida la causa.

### QA-INT-05 — El cursor de posición propia falla en dos tableros del emulador

- **Estado:** FAIL reproducido en REST sobre Firestore Emulator 1.19.8; cliente Unity/Android y backend real **NOT_RUN**. Top y proveedor simulado de la prueba sí se comportaron como se esperaba.
- **Categoría / pantalla:** Ranking por cancha v1–v2; posición del jugador cuando no se encuentra en el Top (`FirestoreLevelLeaderboardRepository.cs:73–102`).
- **Reproducir:** correr el [fixture local](diagnostico-firestore.py), sección de ranking. Sembrar dos marcas empatadas en tiempo en `v1-0` y también en cantidad en `v2-9`; consultar Top y después agregación anterior a la segunda fila con valor de clave de documento y sin `orderBy __name__` explícito.
- **Esperado:** Top estable por marca y registro, consulta de conteo devuelve una fila previa ⇒ posición 2. **Obtenido:** Top HTTP 200 en orden esperado; agregación HTTP 400 `Cursor has too many values` en ambos. Con `__name__` explícito, HTTP 200 y conteo 1 en ambos. [Log](evidencia/firestore-local.txt).
- **Causa confirmada en el fixture:** el evaluador no cuenta la clave de documento implícita como columna del cursor. **En Unity solo hipótesis:** `EndBefore(own).Count` usa la segunda rama cuando el usuario no está en el Top y captura `FirestoreException`; no se observó el wire exacto del SDK ni producción. Posible impacto: nota propia visible sin posición, no pérdida de marca.
- **Severidad/prioridad:** media acotada al resultado reproducido / P2. **Solución propuesta:** verificar con SDK y fuera del Top; si reproduce, comparar desempate por clave explícito y su índice, preservando orden, privacidad y fallback. **Complejidad:** media. **Riesgo:** medio por paginación, empate o índice en v1/v2.

## Matriz focal de integridad

| Escenario | Estado en esta auditoría | Evidencia/alcance |
|---|---|---|
| Compra de Mercado con saldo/stock insuficiente, ID duplicado | NOT_RUN aquí | El contrato `market-fridge.md:52` documenta rechazo atómico y débito cash-only; repetir test focalizado vigente, incluyendo toque rápido real. |
| Liquidación de derrota/victoria TD con ranking v2 | FAIL en HEAD local emulado / PASS para el archivo local corregido / BLOCKED para reglas activas | QA-INT-01; no prueba UI o producción. |
| Ganar/cobrar Chulengo repetido; reintento después de save fallido | NOT_RUN | `StreetGame.cs:432-474` y flujo de cobro diferido. Test debe validar exactamente una acreditación y ninguna navegación antes del ACK. |
| Reinicio abrupto entre commit remoto y ACK local; reintento mismo UUID | NOT_RUN | Atomicidad declarada en repository; requiere fallo inyectado y reboot/recarga del harness, no un test de resultado normal. |
| Offline en perfil UID previamente reconocido; recuperación | NOT_RUN | Código permite offline solo si ya existe snapshot local del UID (`FirebasePlayerSession.cs:157-164`); comprobar cómo vuelve a Ready y cómo muestra pendiente. |
| Dos revisiones offline divergentes / cambio Google de cuenta | NOT_RUN | Se inspeccionó conflicto explícito por revisión y `SuspendPlayer`; ningún test multi-dispositivo realizado. |
| Ranking global y por cancha sincronizado desde snapshot confirmado | NOT_RUN | La prueba REST hizo dos Top/cursores sintéticos; no recorrió publicación desde snapshot ni UI de ranking real; ver QA-INT-05. |
| Logout en ronda y callback async tardío | NOT_RUN | En código hay comprobación de generación/UID en varios awaits, pero no se ejercitó la carrera real. |

## Secuencia QA recomendada antes de publicación

1. En emulator aislado, ejecutar conjunto focal de Rules (registro de derrota/victoria v2 de los cuatro TD, partido normal, límites/tipos y campos no permitidos) bajo reglas que se pretenden publicar; conservar XML/log y versión/huella de reglas. No utilizar datos personales ni subir fixtures de QA a producción.
2. Ejecutar EditMode focal de `PlayerLocalRepositoryTests`, `FirebasePlayerSessionDiagnosticTests`, `StreetMarketTests`, `StreetMarketIntegrationTests`, `StreetTicketsTests`, `StreetLevelRankingTests`, `StreetVictoryPayoutTests` y cobertura de `StreetBonusTrackTests`; inspeccionar los resultados individuales, incluidos skips/Explicit.
3. Probar en clon/dispositivo QA sin cuenta real: compra/contratación, desconexión, commit terminal, kill/relaunch en cada frontera de durabilidad, online retry idempotente, cambio de cuenta, conflicto de revisiones y logout. Capturar UI, log redactado y before/after de revision/outbox del fixture sintético.
4. Tras un despliegue aprobado por separado, verificar reglas activas e índices con lectura solamente y después hacer prueba real únicamente con identidad/cuenta de QA expresamente designada y datos semilla desechables, preservando los saves personales existentes. Una transacción real exitosa, login/offline y un flujo completo de ida/vuelta siguen siendo evidencia distinta del dry-run.

**Conclusión de este perfil:** la ruta local de snapshot/outbox y la intención fail-closed son coherentes con el contrato en inspección estática. Hay un **FAIL histórico de sync terminal TD** documentado, una corrección local que debe confrontarse con reglas desplegadas y no hay retest activo. No certifico Firebase real, ranking, recovery tras crash ni monetización de resultados como PASS.
