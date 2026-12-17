# Matriz de auditoría — ejecución y cobertura

**Estados:** PASS = aserción ejecutada conforme a expectativa; FAIL = ejecución confirmó contradicción; BLOCKED = impedimento concreto de entorno/dependencia; NOT_RUN = escenario no ejercitado; NOT_APPLICABLE = el criterio no corresponde a ese modo. El informe no suma evidencia histórica al total actual. Los estados de transacción no certifican etapas anteriores de gameplay.

> Esta matriz conserva el baseline de Unity. Resultados nuevos de Android físico y repruebas focales: [seguimiento de campo del 01/12](campo-android.md).

## Casos funcionales e integridad

| ID | Caso y criterio esperado | Estado | Evidencia y alcance |
|---|---|---|---|
| F-01a | Ronda normal por flujo completo: iniciar, pausar/reanudar y terminar. | NOT_RUN | No se completó un recorrido de PlayMode íntegro y natural. |
| F-01b | Pausa y retorno en fixture de Peregrinación; reloj no avanza pausado. | PASS | PlayMode: PeregrinacionOpeningStationsArePresentAndPauseStopsSimulation. |
| F-02 | Clientes y pedidos generados; entregas parciales/completas, una unidad real y un cargo por evento. | PASS | Dominio EditMode: loop de 150 y grupos de producción/TD; no equivalente a UI/Android. |
| F-03a | Producción, entrega y asignación en tests de dominio focales, incluidos TD. | PASS | 16 producción, 35 TD domain; ver fixtures exactos en XML resumido. |
| F-03b | Ociosidad con pedidos elegibles y cancelación/reasignación en oleadas completas. | NOT_RUN | No hay trazas de elegibilidad de partidas enteras; seguir [protocolo](game-design.md). |
| F-04a | Compra/coste, stock y rechazo por saldo en fixture. | PASS | 121 de matriz de reposición y los 150 ciclos de compra; no prueba toques, promociones ni UI. |
| F-04b | Chicago con stock insuficiente avisa y no arranca ni escribe. | PASS | PlayMode + Game View. Precios de menú de campaña en otro test; no se certificaron descuentos/doble toque en pantallas. |
| F-05a | Coste de contratación/velocidad y límites en dominio. | PASS | Fixtures TD, roles/tickets y 150 loops; no mide feedback ni escala Android. |
| F-05b | Feedback táctil/sonoro de contratación y mejoras. | NOT_RUN | No se validó flujo humano ni todas las tarjetas. |
| F-06a | Liquidación/replay, tickets y premios de victoria en EditMode. | PASS | Fixtures StreetTickets 28/28 y StreetVictoryPayout 8/8; 150 loops corroboran liquidación/idempotencia. |
| F-06b | Cobro base de victoria con fixture y vuelta al selector; navegación a insignias. | PASS | PlayMode, contenido/foco de vitrina con datos sembrados; no victoria natural interactiva ni todos los extras. |
| F-07 | Ranking real legible/cacheado y coherente, posición propia fuera del Top, sin exposición de datos privados. | NOT_RUN | El SDK Unity/Android y backend real no se ejecutaron; ver C-05 a C-07 para REST aislado. |
| F-08 | Selección y tutorial inicial en smokes de All Boys y Racing. | FAIL | UQA-04; limitado al fixture. Campaña encadenada no ejecutada. |
| F-09 | Google real: login, logout, cambio de cuenta, error transitorio, reintento. | BLOCKED | Android funcional sin dispositivo ADB (servidor existente devolvió 0), Google Credential Manager no disponible en Editor. |
| F-10 | Pérdida de conexión, cierre inesperado en fronteras de guardado, reabrir y reconciliar sin perder/doblar datos. | NOT_RUN | Hacen falta cuenta/entorno QA y un protocolo de fallos; la prueba REST no usa el outbox cliente. |
| UQA-01 | El fixture de banda de espera de Mozo inspecciona postura en Luján. | FAIL | Introspección de miembro no público; no prueba desvío de gameplay. |
| UQA-02 | El fixture teórico de Racing alcanza las cuotas. | FAIL | Equipo prefijado de 13, velocidad 9; sin victoria en fixture. |
| UQA-03 | Camioneros: rechazo inducido se muestra al tocar el selector y permite reintentar. | FAIL | Fallo antes de mostrar el error; fixture. |
| TD-01 | Cuatro TD abren y realizan entrega en nueve tamaños protegidos. | PASS | Ítem PlayMode con 36 subescenarios, no 36 pruebas separadas. |
| TD-02 | Redimensionar La Renga en curso conserva intento, fase y progreso. | PASS | PlayMode focal; no toda la matriz de recortes. |
| TD-04 | 12 ensayos TD de dominio alcanzan fase terminal, sin identificadores positivos de unidad repetidos. | PASS | 12 derrotas (esperadas como desenlace posible), todas con un escape; no valida victorias o reservas semánticas. |
| TD-03 | La Renga termina por cliente escapado; cartel explica derrota y conserva tiempo. | PASS | PlayMode focal con foto; no asegura el recorrido de victoria. |
| UQA-05 | La Renga conserva los conteos exactos del golden previo en dos proporciones. | FAIL | La derrota terminal y ausencia de solape en muestras se observaron; difieren conteos. |
| TD-05 | Los Redondos: cocinero no retiene sándwich >3 s y ≥2 Mozos no quedan ociosos >3 s con pedido servible bajo fixture. | PASS | PlayMode a 610×1356; presupuesto inyectado por test, no economía legal. |
| TD-06 | Luján con oleada natural entrega al menos dos unidades a 610×1356. | PASS | PlayMode en proporción de teléfono, no teléfono físico. |
| BN-01 | Huracán opera como nivel normal, seis productos, 225 s, cuota 677 y reposición pasiva. | PASS | PlayMode/progreso de fixture; dominio dos victorias de tres, no campaña humana. |
| C-01 | Reglas de HEAD: estado/recibo/match para ocho resultados terminales TD v2 válidos; todos deben aceptar. | FAIL | 8/8 HTTP 403 en emulador; los snapshots iniciales dieron 200. [Log](evidencia/firestore-head.txt). |
| C-02 | Mismos ocho casos con cambio local preexistente. | PASS | 8/8 HTTP 200. [Log](evidencia/firestore-local.txt). |
| C-03 | Archivo local: rechazar ranking inválido, identidad incorrecta o campos/valores malformados; reintento válido sin efectos parciales. | PASS | Doce controles rechazados en fase esperada, luego commit válido HTTP 200. No certifica durabilidad del cliente. |
| C-04 | Verificar archivo activo de producción, ranking y caso final en el teléfono. | BLOCKED | Sin dispositivo ni intervención autorizada sobre backend vivo. |
| C-05 | Ranking REST sintético: Top v1/TD v2 ordenado y no legible con proveedor simulado distinto de Google. | PASS | Dos Top HTTP 200/orden esperado, dos lecturas rechazadas HTTP 403. |
| C-06 | Ranking REST sintético: conteo ante cursor con clave implícita sin `orderBy __name__`. | FAIL | 2/2 HTTP 400 `Cursor has too many values` en emulador 1.19.8. No es el SDK real. |
| C-07 | Mismo conteo con clave de documento explícita en el orden. | PASS | 2/2 HTTP 200 y posición 2, solo forma de consulta sintética. |

## Pantallas y resoluciones

| Pantalla / flujo | Interacción actual (alcance por fila) | Observación útil y siguiente criterio |
|---|---|---|
| Portada / primer inicio | PASS intro de fixture | Transición automática sin consumir tiempo de ronda; primera sesión humana y login no probados. |
| Barrio | PASS navegación de fixture | Destinos selector, Mercado, ajustes, trofeos y ranking por seam; no descubribilidad con jugadores. |
| Selector de niveles | FAIL | Smokes automatizados UQA-03/04; otros fixtures abren los TD.  Antecedente de ambas páginas; comprobar posición vs. ID, bloqueo, foco y gesto de desplazamiento. |
| Mercado | PASS aviso y gate de stock | Prueba de Chicago, falta stock→mensaje, no intento ni write. Otras compras táctiles, descuentos y dos pestañas no certificados. |
| Stock/heladera | NOT_RUN | Probar unidades, faltantes, contabilidad e inventario tras derrota y replay. |
| Extras / Tickets | NOT_RUN | Medir propósito, coste, alcance por modo y confirmación inequívoca. |
| Ranking | PASS abre en fixture; NOT_RUN vivo | Captura de pantalla local; consultar cuenta, offline y posición fuera del Top con SDK real. |
| Insignias | PASS abre en fixture | Comprueba geometría de vitrina (tres alturas) y captura, no adquisición real de trofeos ni swipe físico. |
| Configuración / Perfil | PASS abrir/cerrar ajustes · NOT_RUN perfil completo | Game View actual de ajustes; no verificación de preferencia persistida/feedback acústico/logout. |
| Preparación / partidas normales y TD | PASS TD-01; NOT_RUN flujo normal completo | Partidas TD iniciales con capturas actuales; leer cuotas/oleada, reloj, pedido y posición sin ayuda. |
| Contratación y mejoras | NOT_RUN | Probar tamaño, rol, costo, bloqueo y efecto observado tras tocar. |
| Pausa / reanudación | PASS para pausa Luján | Ver F-01b; audio, normal y background no certificados. |
| Victoria y derrota | PASS derrota La Renga y cobro base en fixture; NOT_RUN victoria natural | TD-03 y capturas históricas para contexto; confirmar que entiende causas, liquidación, Chulengo y reintento. C-01/C-02 solo transacción. |
| Mensajes / notificaciones | PASS texto stock/derrota; NOT_RUN resto | Pendiente feedback acústico, cola de avisos y recuperación en error real. |
| Safe areas/táctil/lector de pantalla | BLOCKED | 0 Android conectado en esta sesión; capturas Game View no son medidas dp/servicios de accesibilidad. |

## Niveles en orden real de campaña

El puntaje individual queda **sin nota** sin prueba de jugador. El segundo ensayo simuló los 15 niveles en orden, pero aisló los intentos: no ganó/desbloqueó niveles en un mismo perfil. Los 150 casos de EditMode son otro muestreo: nueve normales y múltiples semillas. En los cuatro TD, las filas C-01/C-02 son paquetes sintéticos posterior al gameplay: no son victorias jugadas ni prueban el objetivo del nivel. Las cuotas y deadline tradicionales son **NOT_APPLICABLE** en los cuatro TD; se evalúan oleada, salida, ventanas y liquidación.

| Pos. | ID | Nivel | Campaña humana encadenada | Dominio 3 políticas · victorias o mejor TD | Fixture multisemilla: inicio / tras retry | Cierre backend v2 · HEAD/local | Nota 0–100 |
|---:|---:|---|---|---|---|---|---|
| 1 | 0 | All Boys | NOT_RUN | 2/3 W | 17/17 · 17/17 | NOT_APPLICABLE | — |
| 2 | 1 | Nueva Chicago | NOT_RUN | 2/3 W | 17/17 · 17/17 | NOT_APPLICABLE | — |
| 3 | 9 | Camioneros · TD | NOT_RUN | 0/3 W · mejor 107/120 servidos y retirados | — | FAIL / PASS | — |
| 4 | 2 | Vélez | NOT_RUN | 2/3 W | 17/17 · 17/17 | NOT_APPLICABLE | — |
| 5 | 12 | Argentinos Juniors | NOT_RUN | 0/3 W | — | NOT_APPLICABLE | — |
| 6 | 3 | Ferro | NOT_RUN | 2/3 W | 17/17 · 17/17 | NOT_APPLICABLE | — |
| 7 | 13 | La Renga · TD | NOT_RUN | 0/3 W · mejor 255/440 servidos y retirados | — | FAIL / PASS | — |
| 8 | 11 | Huracán | NOT_RUN | 2/3 W | — | NOT_APPLICABLE | — |
| 9 | 4 | Independiente | NOT_RUN | 2/3 W | 15/17 · 15/17 | NOT_APPLICABLE | — |
| 10 | 5 | Racing | NOT_RUN | 0/3 W | 2/17 · 3/17 | NOT_APPLICABLE | — |
| 11 | 10 | Los Redondos · TD | NOT_RUN | 0/3 W · mejor 31/440 servidos y retirados | — | FAIL / PASS | — |
| 12 | 6 | San Lorenzo | NOT_RUN | 0/3 W | 0/16 · 0/16 | NOT_APPLICABLE | — |
| 13 | 7 | River | NOT_RUN | 0/3 W | 0/16 · 0/16 | NOT_APPLICABLE | — |
| 14 | 8 | Boca | NOT_RUN | 0/3 W | 0/16 · 0/16 | NOT_APPLICABLE | — |
| 15 | 14 | Peregrinación a Luján · TD | NOT_RUN | 0/3 W · mejor 21/440 servidos y retirados | — | FAIL / PASS | — |

[Barrido 45 intentos de dominio](evidencia/unity-dominio-campana.csv) · [Datos de las 150 simulaciones](evidencia/unity-editmode-estrategias.csv) · [resultados de los 469 casos descubiertos](evidencia/unity-editmode-resumen.txt). Las variantes son fixture: no extrapolar tasa de victoria de usuarios.

## Estrés y rendimiento

| ID | Escenario | Estado | Criterio de aceptación / evidencia pendiente |
|---|---|---|---|
| ST-01a | Estrés de dominio por políticas legales que elevan dotación/velocidad. | PASS | Pico de 22 trabajadores normales, 16 TD, 21 clientes normales/17 TD y nivel de mejora de velocidad 9 en algunos casos; terminaron. No es prueba de máximo absoluto ni estabilidad gráfica. |
| ST-01b | Máxima dotación absoluta, concurrencia/ola densa sostenida, reservas y políticas que ganan. | NOT_RUN | No se certificó techo de cada nivel ni estabilidad en render/Android. |
| ST-02 | Stock agotado, pagos múltiples, contratar y tocar botones rápidamente. | NOT_RUN | Débitos y recepciones exactos, sin inventario negativo, feedback consistente. |
| ST-03 | Cambiar resolución durante ronda focal, conservando intento. | PASS | TD-02; pausas repetidas, scroll y soak siguen NOT_RUN. |
| ST-04 | Serie larga de partidas y cierre/reinicio; degradación o fuga. | NOT_RUN | Comparar memoria y frame pacing tras warm-up, al final y retorno a hub. |
| PERF-01 | Perfilar Editor de forma controlada: frame pacing, CPU/GPU, RAM, GC/allocs, batches/draws, texturas y rutas. | NOT_RUN | Una lectura puntual durante Test Runner aporta contexto, no benchmark de gameplay. |
| PERF-02 | Android físico gama baja/media/alta: rendimiento sostenido, batería/temperatura. | BLOCKED | 0 dispositivos ADB; no extrapolar desde macOS, captura o análisis estático. |

## Rúbrica 0–100 propuesta

Para cada dimensión, puntuar únicamente con evidencia suficiente: 0 = criterio esencial incumplido en todos sus checks; 50 = mitad de los puntos ponderados demostrados; 100 = todos los criterios demostrados. No convertir faltantes en 0 ni eliminar de denominador criterios críticos. Cobertura emulada reportada aparte; el dictamen NO-GO no requiere inventar una nota.

| Dimensión | Aspectos y peso | Nota en este corte |
|---|---|---|
| UX | 40 llegada a primera partida, 35 descubribilidad/feedback, 25 continuidad/recuperación | — sin sesión de jugador |
| UI | 40 jerarquía/lectura, 35 adaptabilidad, 25 consistencia temática | — captura parcial e histórica |
| Usabilidad | 45 eficiencia/éxito de tarea, 35 errores de toque, 20 reversibilidad/claridad | — sin medición de tareas |
| Accesibilidad | 35 tamaño/toque, 35 contraste/lectura semántica, 30 alternativas a color/sonido/movimiento | — sin aceptación física |
| Jugabilidad | 40 control/feedback, 35 justicia de fallos, 25 variedad de decisiones | — sin partidas representativas |
| Diversión | 40 respuesta de jugadores, 35 disfrute durante ronda, 25 frustración recuperable | — sin observaciones de jugador |
| Rejugabilidad | 45 diversidad de estrategias, 35 intención de repetir, 20 incentivos y variedad | — sin serie jugada |
| Progresión | 40 primera experiencia, 35 curva y gates, 25 recompensas y oportunidad de remontar | — sin recorrido de campaña |
| Balance económico | 40 acceso a preparación, 35 precios/contrata/mejora, 25 liquidación/replay | — sin serie de jugadores ni economía de extremo a extremo |
| Estabilidad | 40 cierres/partidas sin errores, 35 persistencia/recovery, 25 estrés/soak | — suficiente para observar un fallo de reglas, no para puntaje global |
| Rendimiento | 45 frame pacing bajo carga, 30 memoria/GC, 25 carga/térmico/batería | — sin perfil de producto Android |
| Calidad técnica | 40 invariantes y diagnósticos, 35 pruebas/regresión, 25 observabilidad/confiabilidad | — evidencia parcial |
| Preparación | 35 estabilidad/integridad, 30 campaña, 20 mobile perf, 15 UX/AC; P0 o gate crítico invalida release | — **NO-GO** |
| Cada nivel | 35 justicia/objetivo, 25 estrategia, 20 fluidez, 20 aprendizaje/replay; resultados y evidencia por nivel | — falta la serie requerida |

