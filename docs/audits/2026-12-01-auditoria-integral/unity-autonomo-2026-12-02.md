# Auditoría Unity autónoma — 2 de diciembre de 2026

**Corte:** ART · **Unity:** 6000.6.3f1 · **Checkout:** `1a15af4` · **Evidencia:** [resultados por tanda, aserciones y contadores](evidencia/unity-autonomo-2026-12-02.txt). El registro conserva las sondas intermedias que fallaron y sus repruebas: no sumarlas como si fueran casos únicos.

## 1. Avance tras Bonus Track — FAIL (bloqueo reproducido)

El criterio del producto es **sumar bonus**, no ganar un Tower Defense para seguir la campaña. En un guardado aislado con la próxima cancha bloqueada, se inició cada bonus por el flujo de campaña, se adjuntó su modo con el asset real, y se avanzó la simulación hasta su cierre natural. La liquidación guardó exactamente un registro v2 en la persistencia de QA, con pedidos completos y milisegundos iguales al resultado. Se volvió correctamente a niveles, pero la siguiente cancha seguía bloqueada y no se podía seleccionar.

| Transición | Marca v2 conservada en el recibo de QA | Acceso a la siguiente |
|---|---:|---|
| Camioneros → Vélez | 32 · 01:51.200 | FAIL |
| La Renga → Huracán | 57 · 01:18.770 | FAIL |
| Los Redondos → San Lorenzo | 72 · 02:02.140 | FAIL |

Sondas `01b-bonus-gate-retest` (resultado terminal preparado) y `08-real-gate` (rondas naturales de simulación; revisión independiente del XML). No equivale a comprobar un guardado en Firebase real. En el checkout actual, `StreetGame.ProcessRoundResult` desbloquea el sucesor dentro de `RoundPhase.Won`; `CanAdvanceAfterResult` también exige victoria en el flujo común. No se cambió la regla.

## 2. Partida normal — PASS focal

`11-normal-retest`: dos rondas de All Boys en PlayMode: entrada desde el selector, tablero de precios, inicio, derrota natural, retorno y reintento; segunda ronda con dotación financiada en el fixture, victoria natural, cobro base por puntero y retorno por la persiana. El reloj dejó de avanzar y reanudó durante una pausa controlada de Editor (`Time.timeScale`), no un botón de pausa del producto ni un paso a segundo plano. Smokes de inicio en All Boys y Racing: **2/2 PASS** antes de la reprueba.

La primera sonda llegaba a victoria pero apuntaba a COBRAR antes de que termine la transición y con un mapeo vertical de 960 en un control de altura completa. La reprueba esperó la transición, usó coordenadas de altura completa y dejó el resto del flujo de producción intacto.

## 3. Servicio TD — PASS focal

- La ronda auditada de La Renga mantuvo su patrón y comprobaciones de recibos y colisión. Los Redondos pasó cocineros/Mozos en torno a mesas, y Luján pasó frente/alcance en los dos barriles: **3/3 PlayMode**.
- Dominio: **65 PASS, 2 FAIL, 9 omitidas**. Los rojos eran expectativas de la ola anterior de Los Redondos (440 en vez de 560 y último índice 439). Reprueba adaptada al contrato actual en copia de QA: **14/14 PASS**, incluido el corte de entrada después del hincha 560. No se corrigieron los fixtures del checkout.
- Faltantes y cancelación aislada se cubrieron en fixtures; no se afirma que ningún trabajador pueda quedar ocioso en cualquier combinación de rutas, faltante, ventana de alcance y reserva.
- [Traza completa de Los Redondos](evidencia/unity-autonomo-traza-redondos.txt): 105 s simulados hasta el cierre, 62 servidos según el contador de la traza. Cada muestra incluye pedidos, reservas por especialidad y estados de trabajadores. El primer intento del diagnóstico falló al convertir la enumeración del diccionario; la reprueba usó su enumerador de entradas en el fixture, sin cambio de runtime.

## 4. Estrés y rendimiento — PASS de la carga acotada

- **16 rondas TD**: cuatro por nivel entre dos formatos, **81 min 36 s de simulación**. Todas llegaron a su resultado natural, con velocidad 9 (tope) y hasta 43 trabajadores; se comprobó que ningún ID de unidad se venda dos veces y que coincidan recibos y entregas. Hasta ocho contrataciones por rol en los niveles que lo permiten con caja de QA, no un supuesto máximo absoluto común.
- **7 partidas normales consecutivas** en PlayMode a velocidad real del motor (`Time.timeScale=1` durante los tramos medidos), 15 Parrilleros y mejora de velocidad 9; toques repetidos en los topes no los desbordaron. Las siete terminaron, cobraron y volvieron al selector. La tanda completa tardó **408,3 s**, incluyendo carga y transiciones.
- **Profiler del Editor batch, Metal:** P95 de intervalo del loop **13,50–13,78 ms**, del hilo principal **13,62–13,87 ms** y del contador GPU **4,87–4,95 ms** según la ronda. P95 de asignación GC **57.364–103.398 B/frame**. Memoria administrada muestral al cierre, de ~42 a ~48 MB: no demuestra fuga ni descarta degradación de más largo plazo. El P95 de cada llamada de simulación TD en Los Redondos fue **4,16–4,40 ms** (incluye reflexión de la sonda; no es un frame completo). No se extrapola a FPS, temperatura ni batería de Android.
- **Stock/recarga: FAIL sin causa aislada.** El fixture de Nueva Chicago pasó el bloqueo por faltantes, el rechazo sin saldo y la reposición; al iniciar tras reponer quedó en `Ready` en lugar de `Playing`, incluso con una espera de 10 s. Reproducir por puntero en Game View antes de atribuir el rojo al juego o al fixture. No se probó cierre inesperado durante esta tanda.

## 5. Regresión focal — cobertura mixta

- **PASS:** navegación de Perfil, Insignias y Ranking; comprobaciones de vitrinas y flujo entre pantallas; lógica de Plata/Oro y persistencia UID en fixture; Extras incompatible; pregones y franja de Los Redondos/Luján. Los caminos PlayMode de captura se omitieron donde `WaitForEndOfFrame` no está disponible; se volvieron a correr las aserciones funcionales compatibles, no una comparación visual.
- **BLOCKED:** aspecto real de las pantallas y tipografía del HUD. El fixture tipográfico falla antes de la lógica del juego en `new GUIStyle(EditorStyles.label)`, con y sin Metal, en batch. Falta Game View del editor interactivo para ese caso. Se conservan los conteos de la batería base (346 PASS, un fallo de entorno y una omitida) y las repruebas como evidencia separada.

## Alcance y próximo paso

20 tandas en secuencia; **22 min 13 s** acumulados en procesos Unity, sin intervención de juego. La copia se tomó de `1a15af4`; el commit posterior `d492d53` solo documenta el APK, sin delta de código. Los ajustes de instrumentación, caja y guardados se limitaron al proyecto aislado de QA. No se modificaron runtime, balance, configuración del checkout, cuenta, celular, APK ni producción.

Prioridad: decidir y corregir la ruta de progreso que actualmente exige ganar el bonus; volver a ejecutar las tres sondas. Separadamente, revisar el rojo de Nueva Chicago y repetir el control visual que requiere Game View.
