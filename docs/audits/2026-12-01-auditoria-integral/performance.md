# Auditoría de rendimiento — evidencia y estado

**Corte:** 2026-12-01. **Alcance:** inspección estática focalizada de las rutas de simulación/render y revisión de mediciones históricas fechadas. No se modificó código, assets ni configuración de producción. **No es un benchmark completo:** señales estáticas e históricas, lectura puntual del Editor y muestra física del proceso en un solo Motorola; no hay perfil por subsistema de este build.

> **Seguimiento del 01/12 en Motorola:** en la partida normal ganada de All Boys, el proceso marcó **135–155% de un núcleo lógico**, mediana **148%** (11 intervalos de ~5 s), con PSS **1.098.065→1.113.815 kB**. En Camioneros se observó una instantánea de **893.806 kB PSS**. [Datos de All Boys](evidencia/android-motorola-all-boys-live.txt) · [datos de Camioneros](evidencia/android-motorola-camioneros-live.txt). No comparar estas muestras puntuales de memoria como prueba de regresión: son escenarios, tiempos de carga y estados distintos.
>
> **Luján físico, segunda sesión:** durante la ronda activa de 3:19 a 4:08 (mismo PID), ocho intervalos de ~5 s dieron **158–180 % de un núcleo lógico**, mediana **165,5 %**. PSS **1.145.466→1.145.286 kB**, estado térmico **0** y batería de **35,9→36,4 °C** con USB alimentando. No comparar con All Boys como regresión: distinta carga. [Registro](evidencia/android-motorola-segunda-sesion.txt).
>
> **FPS y batería quedan sin medición atribuible.** La traza FrameTimeline de 35 s no identificó la superficie del juego; `--latency` no devolvió timestamps válidos y `--timestats` no mostró su capa. Android requiere identificar la capa para calcular esta métrica ([guía Android](https://developer.android.com/games/optimize/vitals/slow-session#how-to-measure-fps-and-detect-slow-frames)); [Perfetto advierte sobre SurfaceView](https://perfetto.dev/docs/data-sources/frametimeline). El Motorola estaba alimentado por USB; no se probó autonomía, ni baja/alta gama ni estabilidad térmica a largo plazo.

## Estado verificable

| Área | Estado | Evidencia disponible / brecha |
|---|---|---|
| Rutas de CPU y posibles allocations | Inspección estática | `StreetSimulation.Step/StepSlice`, `StreetKitchenProduction`, `StreetView.OnGUI`, `StreetKitchenRenderer.LateUpdate`; véase candidatos. El coste no se infiere solo de conteos de código. |
| FPS, frame times y perfil de CPU por hilo/GPU | **NOT_RUN** | No hubo una captura atribuible a la superficie Unity ni un perfil por subsistema. Hay una lectura del Editor y una muestra CPU del proceso en el Motorola. |
| Memoria en el build actual | **PASS** PSS puntual / **NOT_RUN** VRAM/GC | Dos instantáneas de PSS en All Boys; no separan Unity managed/native/graphics. En Editor hay un contador puntual de targets, no memoria representativa. |
| Escala máxima de campaña / estrés actual | **NOT_RUN** | Las rondas previas y tests no equivalen a carga en Android física del commit vigente. |
| Representatividad por gama y batería | **NOT_RUN** | Se muestreó un Motorola, no tres gamas ni autonomía sin USB. |
| Draw calls / Frame Debugger actual | **NOT_RUN** | La cifra histórica de Frame Debugger pertenece al hub del 15/11, antes del checkpoint actual. |

## Lectura puntual actual, no benchmark

Durante la tanda PlayMode (Editor macOS con Test Runner, tamaño exacto y fase no trazados por el contador), una consulta reportó CPU frame **1112,04 ms** (hilo principal **1094,44 ms**) y GPU **10,76 ms**. La instantánea separada de estadísticas reportó **60 render textures / 358.673.068 bytes** y 0 draws/texturas usadas, por lo que no identifica un frame visible representativo. Setup/fixtures/Game View pueden dominar. No promediar ni convertir a FPS del producto; no usar para afirmar coste Android, RAM, GC, batería o rendimiento sostenido. La captura controlada sigue NOT_RUN.

## Antecedente instrumental (no atribuir al estado actual sin repetir)

`docs/audits/2026-11-14-optimization-baseline.md` registra muestras de Editor del 14–15/11. Tras Fases B/E en Editor, reposo: ~17,5 KB GC/frame y ~6,5 ms CPU frame; una prueba de 120 frames de Nivel 1 (~28 clientes) atribuyó ~49 KB/frame a la partida, de los cuales ~33 KB/870 allocs fueron `StreetView`/IMGUI, ~2,7 KB al renderer y ~16 KB de piso del Editor. El propio reporte advierte que el piso (~16 KB) es overhead/editor, las llamadas IMGUI/Layout/Repaint explican gran parte del remanente y no se midió Tower Defense o Android en esa sesión. No convertir esos números en garantía, umbral ni métrica del build presente.

`docs/audits/2026-11-15-fase-d-android.md` registra un Motorola Edge 60 Fusion / Android 16, un APK Release ARM64/IL2CPP y mediciones en el **build/estado de esa fecha**: ASTC 6×6 redujo APK 345→219 MB (−37 %), memoria gráfica 614→428 MB (−30 %) y PSS 1,00→0,80 GB (−20 %); 30 FPS fijos según esa sesión. Con ASTC, hub quieto CPU fue ~40 % de un núcleo tras apagar posprocesado innecesario; en partida Nivel 1 CPU total ~137 % de un núcleo y PSS ~1,03 GB. Se desglosaron ~12,4 ms/frame en `OnGUI`, ~4,2 ms en hinchas/pedidos, ~3,2 ms en tarjetas, ~1,7 ms en HUD, ~2,1 ms preparando cocina y ~1 ms de renderer. Se aplicó después una caché de `GUIStyle.CalcSize`, pero **no se repitió la medición de esa mejora en el teléfono**. No hubo métricas fiables de FPS/jank mediante `gfxinfo`/`SurfaceFlinger` en ese entorno. No se jugó el Tower Defense en el teléfono. Estas cifras no describen necesariamente el APK/código vigente.

## Inspección estática — candidatos, no defectos confirmados

1. **PERF-C01 · P1 para instrumentar — frame caliente con IMGUI.** `Assets/Scripts/UI/StreetView.cs`, `OnGUI` → `DrawGameGui`, itera pantallas y dibuja cocina, HUD, feedback, crowd y upgrades. Antecedente 15/11 atribuyó ~33 KB/frame restante a llamadas IMGUI duplicadas en Layout y Repaint, no a asignaciones materiales propias; cambiar el camino de render/input tendría riesgo de regresión y no se recomienda sin perfil actual y verificación de Android. La muestra anterior encontró 0 búsquedas globales/LINQ en rutas calientes, buena señal estática pero no evidencia de costo cero.
2. **PERF-C02 · P2 — actualizar objetos visibles cada frame.** `Assets/Scripts/UI/StreetKitchenRenderer.cs`, `LateUpdate` llama `SyncFood()` y `UpdateAmbientEffects()` cuando está listo; `Assets/Scripts/UI/StreetWorkerProjection.cs`, `Sync()` actualiza proyecciones y elimina stale IDs. Puede ser carga CPU dependiente del máximo de clientes/unidades/empleados; no se midió su escalado actual. Repeticiones lineales como `FindWorker`, `StreetSimulation.Kitchen.Find`, y escaneos de `units` aparecen en estas relaciones; optimizar índices solo si un profiler o test de stress lo atribuye.
3. **PERF-C03 · P2 — allocations/eventos en caminos de reconstrucción.** `StreetSimulation.cs` construye listas de productos elegibles en selección (`Pick`/reposición) y roles (`Get...`); `StreetKitchenProduction.CompactTableSlots` asigna una lista nueva y ordena unidades cuando recompacta la mesa; no se ha establecido que se ejecute cada frame. Separar de las iteraciones sostenidas antes de etiquetar GC caliente.
4. **PERF-C04 · P2 — rutas geométricas.** `StreetSimulation.SetWorkerRoute` llama `StreetKitchenLayout.FindShortestSafeRoute`; la geometría arma/reutiliza obstáculos/vértices y el cálculo busca rutas con pruebas de segmentos. Las llamadas ocurren con cambios de destino, no se prueba que corran por frame; medir conteo/duración en picos de reasignación y en los cuatro Tower Defense, evitando confundir el coste de instrumentar con inactividad de workers.
5. **PERF-C05 · P3 — configuración gráfica observada.** `ProjectSettings/QualitySettings.asset` selecciona Mobile para Android, MSAA 0 y VSync 0; `Assets/Settings/Mobile_RPAsset.asset` tiene render scale 0.8. Son valores de serialización, no mediciones. El renderer de cocina utiliza cámaras/RenderTextures transparentes (`StreetKitchenRenderer`) y la pantalla dibuja capas renderizadas más IMGUI; el costo GPU y memoria de targets debe observarse en ejecución y en la escala nativa.

No se confirma un problema de performance actual con esta inspección. El candidato más sólido a vigilar es coste de CPU/GC IMGUI en partida y el pico de memoria gráfica/texturas; el dato del teléfono tiene antigüedad y configuración distinta a la sesión presente.

| ID · ámbito | Reproducción / evidencia esperada | Resultado actual | Propuesta si se confirma · complejidad · regresión |
|---|---|---|---|
| PERF-C01 · HUD normal y TD cargado | Perfilar IMGUI Layout/Repaint en partida estable y con pedidos máximos; P95/P99 dentro de SLA. | NOT_RUN actual; histórico atribuye CPU/GC a IMGUI, sin severidad de defecto actual. | Reducir recomputación confirmada sin modificar input; media-alta · alta. |
| PERF-C02 · proyección normal/TD | Subir dotación/crowd por escalones; medir coste de Sync/LateUpdate y buscar escaneo no lineal. | NOT_RUN; hipótesis por escaneos y ciclos descritos. | Indexar consultas o actualizar solo objetos sucios; media · media–alta. |
| PERF-C03 · recolección y eventos de stock | Registrar GC de 60 s con reposición/mesa llena y stack atribuible; separar target, test y Editor. | NOT_RUN; listas temporales verificadas en fuente, frecuencia y coste sin medir. | Reutilizar buffers solo si es dominante; baja–media · media. |
| PERF-C04 · navegación de cocina y TD | Saturar asignaciones, reflow y reservas; medir frecuencia/P95 de rutas y tiempo por entrega. | NOT_RUN; fuente muestra búsqueda por segmentos, no colas medidas. | Reutilizar geometría/soluciones válidas sin permitir atravesar obstáculos; alta · alta. |
| PERF-C05 · gráficos/transiciones | Comparar FPS/VRAM/batches con escena/cámaras y targets reales, en cada hardware objetivo. | NOT_RUN; Mobile RP/render scale observados por serialización. | Reducir targets/arte hot solo con atribución y comparación visual; media · media. |

La prioridad arriba es de medición, no severidad de un problema no demostrado.

## Plan de medición reproducible (siguiente fase)

Sin modificar el save real: aislar usuario/instalación QA autorizada o usar fixture hermética; no borrar progreso compartido. Generar build **Development/IL2CPP ARM64 con Autoconnect Profiler** para diagnóstico (no confundirlo con Release); comparar un build Release del mismo commit/configuración para energía/frametime final. Registrar hash del commit, identificador de build, GPU/SoC/RAM, resolución/DPI/refresco, versión Android, calidad, orientación, temperatura, batería inicial y si el Editor/Profiler está conectado. Repetir al menos 3 pasadas de 60 s por caso después de 30 s de estabilización, misma pantalla/seed/roster:

- Hub quieto / animación ambiente (control).
- Campaña normal: All Boys inicial y un nivel de cocina activa avanzado, clientes simultáneos, todos los trabajadores contratables y máxima velocidad legal.
- TD de Camioneros, La Renga, Los Redondos y Peregrinación, por separado, con oleada más densa de sus fixtures/balance actuales.
- Mercado/selector y carga/transición de escena si son una carga perceptible.

Medir en Android físico: Unity Profiler CPU Usage (Timeline: `PlayerLoop`, `StreetView.OnGUI` por Layout/Repaint, `StreetSimulation.Step`, `StreetKitchenRenderer.LateUpdate`), GPU/Frame Timing, `GC Allocated In Frame`, memoria managed/native/graphics, cantidad/bytes de texturas, draw calls/batches/SetPass y tiempo de carga; Perfetto/Android Studio para frametime/jank, hilo UI/render y energía/temperatura. Capturar Unity Profiler counters/snapshot y Frame Debugger en muestras seleccionadas; desactivar profiler y repetir Release para comparativo final. Medir con resolución nativa; registrar 30/60 Hz y sin forzar refresh ajeno al producto.

Matriz objetivo representativa (no sustitutiva de dispositivos del público objetivo): baja gama Android con 3–4 GB RAM y GPU integrada de entrada; media con 6–8 GB; alta con 8+ GB/SoC actual. Usar al menos un teléfono real por banda; no simular el “low end” bajando la calidad del Editor.

**Umbrales propuestos para aceptación futura, no resultado:** en target nominal 30 FPS, P95 CPU y GPU ≤25 ms, P99 ≤33,3 ms, menos de 1 % de frames >50 ms durante segmento estable de 60 s, sin GC spike sostenido >1 MB/min tras warm-up ni crecimiento monótono de memoria >5 % en 10 ciclos/replays; el nivel bajo debe mantener P95 ≤33,3 ms y ausencia de OOM/ANR/thermal throttling. Acordar/validar estos SLAs con el dueño del producto antes de usarlos como criterio de release; informar además energía por minuto en sesión de 10 min como dato medido, no proxy de CPU.

## Registro de pruebas (esta sección)

| Prueba | Estado | Evidencia |
|---|---|---|
| Medir el coste de rutas activas de simulación/render/recursos | NOT_RUN | Se hizo inspección estática de `StreetGame.Update`, `StreetSimulation`, `StreetView.OnGUI`, `StreetKitchenRenderer`, `StreetWorkerProjection`, `StreetKitchenProduction` y configuración gráfica vigente; hallazgos descritos arriba. |
| Repetir baseline/Android histórico y comparar | NOT_RUN | Se hizo lectura de `docs/audits/2026-11-14-optimization-baseline.md` y `docs/audits/2026-11-15-fase-d-android.md`; fecha/configuración se conservan explícitamente. |
| Profiler dinámico en editor del build vigente | NOT_RUN | Lectura puntual, no perfil longitudinal en escenario controlado. |
| Estrés TD sostenido con render, equipo/demanda en el límite y métricas | NOT_RUN | El Lead ejecutó dominio y PlayMode focal; no perfiló el peor caso sostenido. |
| Medición Android física de 3 gamas, batería y temperatura | NOT_RUN | No se ejecutó en esta auditoría; antecedente disponible solo de Motorola Edge 60 Fusion (2026-11-15). |
