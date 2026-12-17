# UX/UI — evidencia disponible y límites

**Corte:** 2026-12-01 · **Rol:** revisión UX/UI, no rediseño. **Fuentes:** capturas reales de Unity Game View/PlayMode del 2026-11-26 y contratos/documentación vigentes consultados el 2026-12-01. La revisión original fue de escritorio; el Lead añadió más abajo capturas y resultados actuales de PlayMode. No se atribuyen a hoy interacciones que solo figuran en documentación.

> **Hallazgo de campo (01/12, Android físico, selector, prioridad P1):** el selector permite elegir y volver por toque, pero sus tarjetas y botón Volver no aparecen como elementos accionables/nominados en el árbol de Android. En una extracción de UI Automator de la pantalla visible se encontraron 7 nodos del paquete, 0 clicables, 0 con texto y 0 con descripción. Una segunda sesión reprodujo la misma ausencia en Permisos y Extras (7 nodos del paquete en cada caso, sin texto, descripción ni acciones). Esto falla el criterio de exposición semántica. Todavía falta observar el foco/anuncio real con TalkBack y medir objetivos en dp; no deducir la experiencia completa del lector a partir del árbol. [Registro del corte de campo](campo-android.md).

## Dictamen

Hay cobertura visual reciente y amplia de los principales estados de campaña: capturas completas de Game View para 15 pantallas/estados en diez tamaños (150 archivos) y cuatro pantallas cambiadas en otros cuatro tamaños (90 archivos), además de una secuencia de vitrina de insignias. Es evidencia visual de Editor/PlayMode, **no** evidencia de toques físicos ni de ejecución en teléfonos. No equivale a verificar todos los recorridos funcionales ni a certificar publicación.

La identidad visual del puesto barrial, murales/clubes, paleta cálida y botones ilustrados se mantiene reconocible y consistente en las capturas examinadas. En la vista de partido 3:4 se conserva mucha información simultánea (HUD, hasta siete objetivos, hasta 14 burbujas, fila de contadores, escena y seis cards de compra); los textos de las cards y objetivos se ven pequeños en relación con el lienzo. Es una **señal de riesgo de legibilidad/densidad**, no un defecto de interacción confirmado ni una medida de tamaño físico: captura de 768×1024 no da DPI ni escala del teléfono.

No asigno puntuaciones UX/UI/accesibilidad: no se hizo sesión con jugador nuevo, prueba de comprensión, medición de hit targets en dp ni observación con lector de pantalla. La accesibilidad y usabilidad táctil permanecen **NOT_RUN**.

## Cobertura documentada (no confundir evidencia previa con esta sesión)

| Flujo/pantalla | Evidencia reciente | Estado de revisión UX |
|---|---|---|
| Portada, barrio, ajustes | `Logs/Acceptance/FullGame-20261126/01-portada`, `02-barrio`, `03-ajustes` × 10 ratios | capturas de Game View existen; revisión nueva de cada archivo e interacción/legibilidad física NOT_RUN |
| Selector, ambas páginas | carpetas `04-selector-arriba`, `05-selector-abajo` × 10 ratios | capturas de Game View existen; revisión nueva, descubribilidad de niveles bloqueados y swipe real NOT_RUN |
| Mercado, dos pestañas | `06-mercado`, `07-mercado-pestana-2` × 10 ratios | capturas de Game View existen; revisión nueva, compra/feedback y lectura de precio NOT_RUN |
| Nivel listo / partido normal | `08-nivel-listo`, `09-nivel-jugando` × 10 ratios | capturas de Game View existen; revisión nueva, onboarding, decisiones y toque efectivo NOT_RUN |
| Derrota, Huracán, La Renga, Peregrinación, transición de victoria, resultado | `10-derrota-disturbio` a `15-resultado` × 10 ratios | capturas de Game View existen; revisión nueva y comprensión del resultado/continuación NOT_RUN |
| Perfil, edición/cierre, ranking, insignias, tickets/extras/contratación/mejoras/notificaciones | Capturas recientes de perfil/ranking/vitrina/niveles en `Logs/Acceptance/Resolutions-20261126`; vitrina arriba/medio/final en `Logs/Acceptance/Badges-20261126` | Capturas parciales documentadas; flujos completos/feedback NOT_RUN |
| Pausa/reanudación, sesión/errores de red, primera partida de usuario nuevo, accesibilidad, sonido | Sin evidencia directa revisada | NOT_RUN |

Las diez proporciones indicadas por el contrato visual son 720×1280, 1080×2160, 1080×2340, 1080×2400, 1220×2712, 1080×2520, 800×1280, 768×1024, 904×2316 y 1768×2208. El resultado de esa ronda consignó arreglos de composición para ajustes y HUD de Huracán. Se revisó directamente aquí una captura de ajustes 768×1024 y una captura del partido Racing 768×1024; no se reinterpretan las otras 148 imágenes como inspeccionadas de nuevo.

Revisión adicional del Lead (mismo corpus del 26/11): [La Renga](evidencia/historica-20261126-12-la-renga-720x1280.png) y [Peregrinación](evidencia/historica-20261126-13-peregrinacion-720x1280.png), ambos a 0:08 y 720×1280. Muestran HUD de dinero/tiempo y cuatro frente a seis tarjetas, con valla en C frente a horizontal. No demuestran colisiones, estado de reserva, legibilidad física ni si esos precios siguen vigentes.

## Capturas nuevas de PlayMode

Los [cuatro Game View a 390×844](evidencia/README.md) muestran diferencias claras de composición, fondos y número de cards a los 25 s, conservando la misma jerarquía general de reloj/saldo, juego y compra. Los textos de rol en el grid denso (Los Redondos/Luján) merecen medición física. En [la derrota de La Renga](evidencia/actual-play-la-renga-derrota.png) la causa y los pedidos completos son explícitos; “Volver a niveles” no equivale a reintento de un toque. No se midieron comprensión ni número de acciones en una sesión humana. Se inspeccionaron los cinco archivos actuales.

Se revisaron también tres pantallas actuales: [Mercado Chicago](evidencia/actual-play-chicago-falta-stock.jpg) combina objetivos, unidades faltantes, costo total y el mensaje de bloqueo; la cuenta tiene saldo sintético. [Ranking](evidencia/actual-ranking-playmode-720x1280.png) explica falta de conexión/sesión y ofrece reintento y retorno; solo se observó ese estado local. [Insignias](evidencia/actual-badges-playmode-720x1280.png) diferencia adquirido y pendiente con texto, arte y medidor. La prueba de navegación incluye además intro, Barrio y ajustes con capturas actuales disponibles; no midió primera experiencia sin ayuda.

## Hallazgos UX/UI

### UX-01 — Jerarquía de texto y densidad en el partido (candidato)
- **Categoría:** UX/UI · **Estado:** observación visual, requiere validación táctil/física.
- **Pantalla:** partido, Racing/Avellaneda, 768×1024 Game View.
- **Descripción:** los siete objetivos superiores, sus contadores y las dos filas de pedidos compiten por atención; en la parte inferior aparecen seis cards con etiquetas/costos pequeños. El flujo presenta muchas unidades informativas y acciones a la vez.
- **Reproducir:** abrir `Logs/Acceptance/FullGame-20261126/09-nivel-jugando/768x1024.png`.
- **Esperado:** prioridad inmediata discernible entre pedidos urgentes, progreso y acciones disponibles; texto auxiliar legible al tamaño físico de un móvil compatible.
- **Obtenido:** composición completa visible en el frame, con señales pequeñas/densas. No se midió comprensión ni legibilidad en dispositivo.
- **Evidencia:** [captura Game View/PlayMode](evidencia/historica-20261126-09-nivel-jugando-768x1024.png) (no dispositivo), 768×1024; no inferir dp desde píxeles.
- **Severidad / prioridad:** Baja provisional / media para investigación; no es bug demostrado.
- **Causa:** no determinada. **Propuesta:** test moderado de primera partida y lectura cronometrada en teléfono; si falla, priorizar por fases información contextual sin alterar economía/mecánicas. **Complejidad:** baja para evaluación, variable para cambios. **Regresión:** riesgo medio si se mueve/oculta HUD, objetivos o cards; no implementar en auditoría.

### UX-02 — Safe area, notch, redondeo y navegación Android sin certificar
- **Categoría:** adaptación móvil/accesibilidad · **Estado:** NOT_RUN en hardware.
- **Pantalla:** portada/HUD y pantallas de juego en dispositivos con recorte/barra inferior.
- **Descripción:** las rondas visuales citadas no verificaron recortes de cámara, esquinas físicas ni barra de navegación de tres botones; el documento de referencia deja estas pruebas expresamente pendientes.
- **Reproducir:** requiere dispositivo real o Device Simulator con insets, actualmente no ejecutado en esta revisión.
- **Esperado:** controles y texto esencial dentro del área segura, sin quedar bajo notch, bordes o navegación.
- **Obtenido:** no medido. **Evidencia:** límite consignado en `specs/visual-reference.md` (sección “Revisión de resoluciones — 2026-11-26”), sin captura de insets revisada aquí.
- **Severidad / prioridad:** sin severidad asignada hasta ejecutar; prioridad alta como gate de publicación móvil.
- **Causa:** cobertura física ausente, no defecto confirmado. **Propuesta:** capturar/repetir Home, selector, partido y resultados con insets reales en Android/iOS objetivo; medir hit targets en dp. **Complejidad:** baja-media. **Riesgo:** bajo para la prueba; cualquier cambio de layout debe reevaluar HUD/cola.

### UX-03 — Metas no alcanzadas de la vitrina con contraste visual bajo (candidato)
- **Categoría/pantalla:** accesibilidad visual, Insignias; **estado:** observación de captura, medición física y contraste cuantitativo NOT_RUN.
- **Reproducir:** abrir vitrina con valores sembrados de 499/500 y 2499/2500, capturar 720×1280. **Esperado:** metas faltantes legibles al mismo tiempo que el trofeo bloqueado se reconoce como inactivo.
- **Obtenido/evidencia:** [Game View actual](evidencia/actual-badges-playmode-720x1280.png); textos y pedestales pendientes se ven claros sobre fondo claro. La etiqueta de producto y el contador siguen visibles; no hay test de legibilidad de personas con baja visión ni medición de relación de contraste.
- **Causa probable:** tratamiento de atenuación de estado bloqueado aplicado también a texto informativo. **Severidad/prioridad:** baja provisional / P2. **Propuesta:** medir y, si se confirma, reforzar solo el texto manteniendo la atenuación del trofeo. **Complejidad:** baja · **regresión:** baja–media (jerarquía y diferencia de estados).

## Remediación y siguientes pruebas

1. No reabrir hallazgos históricos como vigentes sin comparar la captura más nueva: `docs/responsive-audit.md` (2026-10-09) está rotulado **HISTÓRICO**, cubre 11 niveles anteriores a Huracán/TD/Argentinos y contiene R01–R12 que no deben copiarse como bugs actuales. La ronda completa del 2026-11-26 declara varias correcciones posteriores.
2. Ejecutar una prueba moderada de primera experiencia: pedir a un jugador sin contexto que inicie, seleccione nivel, explique objetivo/estrellas, contrate/atienda y describa victoria/derrota; registrar dudas y errores, sin sugerir respuestas.
3. Validar en un dispositivo Android físico representativo (y, si está en el mercado objetivo, un recorte/gesto distinto): safe area, barra de navegación, lectura a distancia normal, targets en dp, orientación y toques en controles cercanos.
4. Completar revisión de tickets, extras, contratación/mejoras, pausa/reanudación, mensajes/notificaciones y feedback sonoro/visual con ejecución observada.

**No ejecutado en esta sección:** sesión humana de juego, test moderado, inspección de hardware, accesibilidad automatizada ni evaluación acústica. No se cambió código, arte, escenas, prefabs ni configuración productiva.
