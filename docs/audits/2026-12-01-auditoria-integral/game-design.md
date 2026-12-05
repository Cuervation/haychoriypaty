# Auditoría de Game Design — 2026-12-01

> **Campo en un perfil avanzado:** All Boys llegó a 200/200 en el tercer intento sin inyectar recursos. Camioneros, con tres trabajadores por rol comprados con moneda de ronda, llegó a 44/120 y perdió a 2:14. Son partidas aisladas; no cierran la campaña encadenada, ganabilidad de los TD ni la prueba con jugadores nuevos. [Seguimiento Android](campo-android.md).

## Alcance y calidad de evidencia

Perfil: Senior Game Designer, gestión/estrategia/Tower Defense. Inspección independiente de contratos, configuración y caminos de decisión del dominio en `/Users/celestino/HayChoriYPaty`. Esta entrega **no es una sesión humana de juego** ni certifica ganabilidad. El Lead es el único operador del Editor; los resultados ejecutados, si existen, pertenecen a su matriz. No se modificaron código, balance, assets, escenas ni saves.

Criterios obligatorios para cerrar diseño: (G1) varias partidas completas por cada posición con decisiones económicamente legales; (G2) jugador nuevo comprende objetivos y roles sin explicación externa; (G3) cada especialidad tiene uso comprobable; (G4) cualquier derrota por ocio se explica mediante una traza; (G5) campaña fresca llega a la última posición sin inyectar stock, tickets, monedas ni accesos; (G6) recompensa y repetición se verifican con persistencia real. La revisión de diseño inicial es estática. El barrido de dominio añadido por el Lead es evidencia parcial de G1; no cierra los seis criterios ni una campaña humana.

## Configuración corroborada (inspección, no pruebas de escenarios)

`Assets/Scripts/Core/StreetSimulation.cs:290–292` fija orden `[0,1,9,2,12,3,13,11,4,5,10,6,7,8,14]`. Huracán es tradicional, no bonus. Argentinos introduce cocina activa en posición 5, antes del regreso a pasiva en Ferro; el criterio técnico «desde Racing» compara IDs y excluye Huracán, **no equivale a una progresión uniforme por posición**.

| Posición / ID | Nivel | Tipo | Foco de aprendizaje y estrategia a contrastar | Juego actual / puntuación individual 0–100 |
|---|---|---|---|---|
| 1 / 0 | All Boys | Pasivo, 1 producto | contratación temprana frente a velocidad; reconocer cuota y reloj | NOT_RUN / no evaluable |
| 2 / 1 | Chicago | Pasivo, 2 productos | incorporar Cocacolero frente a sobredimensionar Parrilleros | NOT_RUN / no evaluable |
| 3 / 9 | Camioneros | TD pasivo | ambos roles temprano, luego seis trabajadores vs velocidad primero | NOT_RUN / no evaluable |
| 4 / 2 | Vélez | Pasivo, 3 productos | entender el Paty y producción inagotable excepcional | NOT_RUN / no evaluable |
| 5 / 12 | Argentinos | Activo, 7 productos | mezcla mínima de roles + Mozos frente a sólo cocina o sólo entrega | NOT_RUN / no evaluable |
| 6 / 3 | Ferro | Pasivo, 5 productos | transferir lo aprendido sin aplicar por error la necesidad de Mozo | NOT_RUN / no evaluable |
| 7 / 13 | La Renga | TD pasivo, 5 productos | cubrir Premium/bebidas vs más Parrilleros; reclutamiento repartido | NOT_RUN / no evaluable |
| 8 / 11 | Huracán | Pasivo, 6 productos | Premium entrega Bondiola/Vacío; comparar cuotas, no cartas del bonus retirado | NOT_RUN / no evaluable |
| 9 / 4 | Independiente | Pasivo, 7 productos | Fernetero temprano vs velocidad o más roles ya cubiertos | NOT_RUN / no evaluable |
| 10 / 5 | Racing | Activo, 7 productos | producción/entrega equilibradas vs speed-first; presión por cuota individual | NOT_RUN / no evaluable |
| 11 / 10 | Los Redondos | TD activo, 7 productos | Mozos, Cocacolero y Fernetero vs sobredimensionar cocineros | NOT_RUN / no evaluable |
| 12 / 6 | San Lorenzo | Activo | comprobar mezcla por demanda real y recuperación de cuello de botella | NOT_RUN / no evaluable |
| 13 / 7 | River | Activo | apertura de caja grande, mezcla equilibrada vs gasto temprano en speed | NOT_RUN / no evaluable |
| 14 / 8 | Boca | Activo | mismos contrastes con menor margen y cuotas mayores | NOT_RUN / no evaluable |
| 15 / 14 | Peregrinación | TD activo horizontal | colocación próxima a pickup/intercepción frente a ubicación intuitiva | NOT_RUN / no evaluable |

Los focos son **preguntas de investigación**, no predicciones de victoria ni recomendaciones de cambio de precios. La duración tradicional descrita es 120–340 s por intento; no es tiempo de sesión observado ni mide diversión. Cantidades y economía detalladas permanecen en la tabla maestra, sin crear una nueva tabla contractual.

## Los cuatro TD: revisión individual

Fuentes: `Assets/Resources/TowerDefense/*.asset`, `TowerDefenseLevelConfig.cs:183`, `TowerDefenseGameMode.cs:817–843,903–912,1297` y `TowerDefenseGameMode.Peregrinacion.cs:1102–1205,1410–1535`. Sin deadline; ganar exige completar y retirar todos, una fuga incompleta pierde. Verificar eso ejecutando, no basta la descripción.

| Nivel | Configuración actual inspeccionada | Riesgo / prueba obligatoria |
|---|---|---|
| Camioneros | 120, caja 20, ningún trabajador; máximo 3/rol; Chori/Coca; valla C; rampa ×1,20→2,30, hasta 5 u por línea | Caja inicial sólo alcanza un primer rol: comprobar llegada de segunda especialidad, capitalización legal y máximo equipo. El histórico del 26/11 documenta derrotas incluso con recursos ilimitados y decisión de conservar exigencia; no demuestra imposibilidad de la revisión de reservas del30/11. No corregir dificultad automáticamente. |
| La Renga | 440, caja 40, 1 Parrillero; sin tope por rol; cinco productos; valla C; ×1→2,68; máximo 3 productos/3u | Premium y Coca/cerveza deben incorporarse a tiempo; registrar cuello de entrega o producción y el efecto de muchos trabajadores en la C. Partidas de120 hinchas de noviembre no certifican440 ni tabla del30/11. |
| Los Redondos | 440, caja 40, 1 Parrillero+1 Premium+1 Mozo; siete productos; C invertida, cocina activa; ×1→2,68; máximo 3 productos/3u; primer Fernetero120 | Separar falta de stock específico y falta de bebidas/Fernet. Probar dos Mozos con varios pedidos del mismo sándwich y especialidades concurrentes sobre un cliente. Las reservas de una especialidad no deben bloquear las otras. |
| Peregrinación | 440, caja 1200, 1 Parrillero+1 Mozo; siete estaciones preinstaladas; sin tope/rol; ruta horizontal; ×1,10→2,30 | Ubicación legal puede ser mala sin ser bug. Comparar pickups/ETA por rol, corredor estrecho y contratación consecutiva; medir si prioridad por rol produce espera comprensible o frustración. No intentar comprar mesas: no forma parte del modo actual. |

### Demanda analítica, NO throughput medido

Para La Renga/Redondos la última fase tiene3u por producto. Puesto que `ThirdProductChanceOfAllOrders` usa la misma tirada, productos esperados = `1+P(al menos2)+P(3)`. Inicial =1,2u/cliente. La Renga final =3×(1+1+0,70)=8,1u/cliente; Redondos final =9. El crecimiento de unidades por cliente es ×6,75/×7,5 mientras se reduce el tiempo de recorrido al crecer la velocidad ×2,68. **No son FPS, tasa observada, duración de partida ni prueba de imposibilidad**; hay que medir llegadas, simultaneidad, reservas y recursos disponibles. Cambiar speed de cliente, volumen y variedad simultáneamente dificulta al jugador diagnosticar qué compra necesita. Es una hipótesis de carga cognitiva, no una falla confirmada.

### Cómo explicar a un trabajador aparentemente desocupado

Intencional según fuente: cocineros de cocina activa no entregan sándwiches; Mozo no entrega bebidas. Una reserva por rol/cliente impide repartir las unidades de la misma especialidad entre dos empleados, pero permite especialidades distintas. Prioridad por avance; Los Redondos retiene por producto (`IsCShapedLevel && Kitchen.ActiveCooks`), restantes TD por rol. Falta de unidad libre, unidad reservada por otro, ETA imposible antes de salida, station ausente, animación/cooldown/retorno o ruta bloqueada no son equivalentes.

Traza mínima por intervalo y evento: tiempo simulado, id/posición/progreso/salida/ETA del cliente; líneas pendientes; dueño de cada reserva; trabajador/rol/estado/pendingFan/pendingProduct/ServiceStage; ruta actual y fallo de path; stock listo/reservado/transportado por producto; cooldown y tiempo desde última acción; caja/compra posible. Registrar razón concreta de descarte. Reproducción: dos clientes ordenados con mismo rol y productos distintos, stock sólo del segundo; repetir en Redondos y Luján. Esperado contractual: Redondos puede servir el producto disponible sin bloquearlo por el otro; Luján conserva prioridad por rol si primero es alcanzable. Una pérdida causada por esta política puede ser **problema de diseño** aunque implementación respete contrato. Ocio con unidad libre coincidente, pedido elegible alcanzable, rol libre y ruta válida durante >3s es disparador diagnóstico, no regla universal de fallo para todos los estados.

## Hallazgos y riesgos trazables

### GD-01 — Riesgo de bloqueo obligatorio temprano por balance TD
- Categoría/pantalla: Game Design / posición3 Camioneros, continuación a Vélez.
- Estado: observación de dificultad reforzada por el barrido de dominio; la ganabilidad con jugadores queda **NOT_RUN**, no error confirmado de implementación.
- Descripción: la progresión obliga superar un TD con fuga única y tope3/rol. El contrato registra que la política de máximo equipo perdió79/120 con la rampa vigente en noviembre; el usuario mantuvo esa dificultad. La revisión de reservas30/11 no revalidó olas completas.
- Reproducir: perfil QA aislado con stock/progreso legítimos; iniciar tras Chicago; 3 estrategias, semillas pareadas; completar ola sin editar caja/velocidad; control diagnóstico separado con máximo equipo, nunca confundirlo con política legal.
- Esperado: ruta ganable comprobada para avanzar, y derrota explicable por decisiones. Obtenido en el barrido añadido: mejor 107/120 clientes servidos y retirados bajo tres órdenes fijos. Ganabilidad humana no medida; no es una búsqueda exhaustiva.
- Evidencia: `specs/features/tower-defense.md`, entrada «Camioneros: pedidos más grandes y de4 y5 unidades»; asset Camioneros líneas52–62; `StreetSimulation.cs:292`.
- Severidad: alta potencial; prioridad P1 de validación antes de release. Causa: dificultad intencional + certificación de balance pendiente, no bug confirmado.
- Propuesta: medir varias políticas, determinar umbral comercial y negociar modificación sólo con autorización. ComplejidadM para validar, desconocida para rebalancear; riesgo regresión alto en progresión/economía.

### GD-02 — Hipótesis: salto de modelo mental en Argentinos y regreso a pasiva
- Categoría/pantalla: aprendizaje; posiciones4–6 y después Racing.
- Estado: **NOT_RUN** como problema de usuario; regla estática corroborada.
- Reproducir: jugador nuevo llega desde Vélez a Argentinos y luego Ferro, sin explicación; pedir que describa productor/entregador y contratar libremente, sin coaching.
- Esperado: entiende quién cocina y entrega y por qué un trabajador parece quieto. Obtenido: no hay observación humana actual en esta auditoría.
- Evidencia: `StreetSimulation.cs:290,438`; contratos Argentinos y active-cooks-mozos. No se deduce de «desde Racing» que Argentinos sea pasivo.
- Severidad media potencial/P1 investigación. Causa probable: siete productos y separación cocina/entrega se introducen juntos y luego revierten; no defecto técnico demostrado.
- Propuesta: contextualizar rol y objetivo usando pizarra/arte existente, sin cambiar economía; medir comprensión antes de diseñar. ComplejidadM; riesgo bajo presentación, medio si se altera tutorial/navegación.

### GD-03 — Excepción Huracán en incentivo de Liga
- Categoría/pantalla: recompensa, Huracán/Ranking.
- Estado: **NOT_RUN** de comprensión/resultado; exclusión explícita confirmada estáticamente.
- Reproducir: comparar explicación previa y recibo de primera victoria Huracán con Ferro e Independiente; volver al Ranking y repetir.
- Esperado: el jugador puede anticipar qué suma su victoria sin requerir documentación externa. Obtenido: código excluyeID11; claridad real no observada.
- Evidencia: `StreetLeague.cs:37–42`, contrato Huracán encabezado «Liga». Es restricción intencional por tope remoto, no fallo automático.
- Severidad baja potencial/P2. Causa confirmada de exclusión: contrato compatibilidad Firestore14 canchas. Propuesta: explicar excepción o rediseñar coherentemente sólo con autorización de backend/contrato. ComplejidadS texto, L cambio de reglas; riesgo bajo/alto respectivamente.

### GD-04 — Instrumentación heredada no certifica la campaña actual
- Categoría: calidad de auditoría/balance, todos los niveles.
- Estado: **NOT_RUN** de escenarios; limitación confirmada por inspección.
- Reproducir (lectura): revisar `GameplayBalanceAudit.cs:15,141–153` y `tools/BalanceAudit/report.py:5,32`; ambos fijan cobertura11 y salida octubre.
- Esperado:15 posiciones despachadas a su modalidad, IDs estables y hash de configuración. Obtenido estático: loops11 y simulación tradicional histórica; no ejecutado para evitar escribir evidencia en ruta vieja o generar claims falsos.
- Evidencia: referencias anteriores. Severidad media/P1 para auditoría, no bug del juego. Causa: herramienta pre-campaña actual.
- Propuesta: diagnóstico independiente fechado que despacheStreetSimulation/TowerDefenseGameMode; reaprovechar políticas sin editar harness productivo. ComplejidadM; regresión baja si independiente, alto riesgo de conclusiones falsas si reutilizado ciegamente.

### GD-05 — Contradicciones en fuente documental de balance
- Categoría: documentación/diseño, tabla maestra.
- Estado: **NOT_RUN** de gameplay; contradicción confirmada por lectura.
- Reproducir: comparar filas vigentes con párrafos «Efectos especiales» y «ID9/ID10legacy». Esperado: sólo reglas actuales o historia rotulada. Obtenido: se afirma Huracán120s/cartas, TD60/500monedas/contratar60 sin identificar claramente su reemplazo, frente a filas/contratos/assets vigentes.
- Evidencia: `docs/BALANCE_ACTUAL_NIVELES.md` secciones citadas; contratos actuales Huracán/TD y assets inspeccionados.
- Severidad media/P2. Causa: acumulación histórica en documento maestro. Propuesta: separar historia/supersesión en futura corrección documental, no cambiar gameplay a valores antiguos. ComplejidadS; regresión baja técnica, alta confusión si queda vigente. Este subinforme no modifica la tabla ajena.

## Rejugabilidad, economía y motivación — preguntas verificables

`StreetLeague` entrega100 por primera victoria y5 por repetición hasta9 extras: incentivo acotado, no una medida de retención. Huracán excluido. Mercado paga por cada victoria real, deduplicada por intento; la ayuda de primera progresión no es crédito. Los tickets canjean empleados en niveles compatibles, por lo que comparar una partida con empleados de ticket frente a otra sin ellos exige etiquetar el tratamiento. `StreetGame.cs:315` restringe el grant temporal de 30 tickets a **fuera Editor Y Debug.isDebugBuild**: no atribuirlo a un APK no-Development sin evidencia; sí sesga pruebas Development y puede persistir como saldo previo.

Hipótesis positivas, no notas observadas: clubes/barrios, siete productos argentinos y puesto callejero aportan continuidad temática; diferencias pasivo/activo/TD pueden crear variedad estratégica. Preservar esos elementos, mural, hinchadas y lenguaje local en propuestas. Hipótesis negativas a medir: retorno de esfuerzo en TD largo con una fuga fatal, lectura de los motivos de ocio, siete cuotas finales que hacen poco útil contratar especialidad ya saturada, replay por saldo/tickets más que por dominio divertido. No usar términos de adicción clínica ni afirmar diversión sin participantes.

## Protocolo mínimo de partidas y puntuaciones

Por nivel: tres políticas legales (staff-first, speed-first, equilibrada/adaptativa), al menos3 semillas pareadas como exploración inicial; ampliar a 20 por política finalista antes de certificar balance estadístico. Separar novato humano y experto humano de bots, sin usar el bot óptimo como dificultad de onboarding. Mantener moneda inicial real y compras posibles; una política de capacidad con moneda ilimitada se etiqueta diagnóstico teórico. Capturar inicio/medio/fin, decisiones y resultado; conservar hash de assets/código/escena y aislamiento/restauración de saves. Hacer campaña fresca real en orden, no sólo partidas desbloqueadas aisladas.

Métricas: victoria/derrota y causa, cuota por producto, tiempo/margen, primera contratación, ingresos/gastos/recompensa, entregas/producción/stock ocioso, idle elegible por rol, clientes simultáneos/fugas, acción equivocada y recuperación, comprensión sin coaching, fatiga/ganas de repetir auto-reportadas. Reportar tamaño muestral y rango, no un porcentaje sin denominador.

Puntuaciones solicitadas de jugabilidad/diversión/rejugabilidad/progresión/balance económico: **NOT_RUN / no evaluables**, no 0 ni 100 para penalizar o aprobar lo que no se jugó. Los pesos de evaluación están centralizados en la [rúbrica maestra](matriz.md#rúbrica-0100-propuesta). Diversión y repetición requieren sesiones humanas y preguntas estandarizadas; sin muestra no hay nota defendible. Confiabilidad y cobertura deben acompañar cada puntuación, aunque luego se solicite un promedio.

## Resultado añadido por el Lead: tres políticas en cada posición

Fuente: [45 ensayos Unity de dominio](evidencia/unity-dominio-campana.csv); metodología y límites en el [registro](evidencia/README.md). No son partidas humanas. Cero victorias TD bajo estas tres políticas simples, una semilla y 540×960 lógico, sin duplicar un ID positivo de unidad entregada:

| Nivel | Mejor ensayo por clientes servidos y retirados | Lectura / próxima medición |
|---|---|---|
| Camioneros | Roles primero: 107/120, 676 unidades, 241,16 s, 6 workers, nivel de mejora 9 | La rama que compró velocidad primero no llegó a contratar y no atendió. Roles primero casi completa; buscar qué producto y zona quedaron pendientes en el escape y testear política de especialista/compra temprana. |
| La Renga | Roles primero: 255/440, 753 unidades, 238,61 s, 16 workers, nivel de mejora 9; velocidad primero 254/440 | Ya usa equipo amplio y máximas mejoras; investigar picos de pedidos, capacidad por producto, intercepciones y ventanas antes de asumir lentitud global. |
| Los Redondos | Ambas políticas con compras: 31/440, 41 unidades, 51,60 s, 9 workers, nivel de mejora 1 | Fallo mucho más temprano con estos órdenes fijos. Auditar rol que consume primero el presupuesto y orden mixto pasado por reserva/cola; no extrapolar al diseño jugado. |
| Peregrinación | Velocidad primero: 21/440, 21 unidades, 51,50 s, 5 workers, nivel de mejora 5 | En ese fixture la política de roles duró 20,10 s; cambió el orden de compra y no se aisló solo velocidad. Investigar primer pedido escapado respecto a Mozo, stock accesible, distancia y barriles. |

Como control adicional, [PlayMode 2](evidencia/unity-playmode-2.txt) aprobó la prueba de Redondos a 610×1356: con equipo y presupuesto de QA, el cocinero no superó 3 s quieto con un sándwich cocido, ni ≥2 Mozos superaron 3 s de ocio con el pedido servible definido por el test. No demuestra ausencia de ocio en otros equipos o recorridos.

La coexistencia muestreada no prueba un defecto en trabajadores ociosos: con 16 workers puede haber alguno quieto y un pedido pendiente durante casi toda la muestra de La Renga. Para atribuirlo a un bug de asignación hay que seguir **ese** trabajador, stock, reserva por rol, ventana, geometría y un candidato elegible en el mismo tick.

En normales, seis canchas ganaron con las dos políticas de compra; Argentinos, Racing, San Lorenzo, River y Boca no ganaron en este barrido. Racing sí tiene 3/17 últimas victorias en otro fixture de semillas [CSV](evidencia/unity-editmode-estrategias.csv): confirma sensibilidad a políticas y condiciones, no un bloqueo universal. Mercado, tickets y progreso real pueden cambiar la estrategia disponible.

## Prioridad de cierre

1. P1: resolver acceso de diagnóstico y perfiles aislados; ejecutar Camioneros, Argentinos y cuatro TD completos con última reserva/rampas, sin rebalancear.
2. P1: completar campaña fresca y contraste de políticas; investigar cada derrota con trazas antes de atribuirla a mal juego o a bug.
3. P2: observar onboarding, recompensas, repetición y utilidad por rol con humanos; después proponer intervenciones mínimas preservando identidad.
4. P2: separar historia de reglas actuales en documentos; actualizar herramienta independiente, no reutilizar resultados de octubre como actuales.

## Key Learnings:

1. El harness de balance de octubre cubre11 IDs y no certifica15 posiciones ni cuatro TD actuales.
2. Argentinos usa cocina activa antes de Ferro pasivo; «desde Racing» es un criterio por ID, no por posición.
3. La exclusión de Huracán en Liga y la prioridad de reservas por rol son reglas intencionales, no fallas automáticas.
4. El grant temporal de 30 tickets sólo se activa fuera del Editor y en DebugBuild según la fuente actual.
