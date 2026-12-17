# Estrategias del laboratorio San Lorenzo

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


## Condiciones comunes

- PlayMode Unity 6000.6.3f1, `Time.timeScale=1`, LevelIndex 6, UI visible Hub → Selector → Mercado → Jugar.
- Una decisión económica cada 5 s de juego real. Compras solo cuando el control de mejora estaba visible y accesible, y cuando la UI mostraba fondos suficientes. No se inyectó caja ni se adelantó reloj.
- Seed aplicada a la configuración de demanda antes de seleccionar; cada partida nueva limpia el roster/speed del intento mediante el juego normal.
- Mercado: `RequiredUnits()` calculado para la ronda y caja Mercado $0. La misma condición de stock para todas las rondas. No se acreditó dinero desde el mercado.
- SaveData con desbloqueo Nivel 7 existió solo en memoria del clon. Firebase deshabilitado antes de cargar escena. La persistencia del juego fue una función delegate in-memory. Sin tocar perfiles/saves reales.
- Eventos de cada decisión económica y snapshots cada 30 s se guardan en JSON; la traza tiene cola, inventario por ubicación, worker states, routes y segundos ociosos.

## Políticas probadas en fase A

### BalancedRoleFirst
Orden inicial: Mozo → Parrillero normal → Premium → Cocacolero → Fernetero, hasta dotaciones planificadas 2/2/1/1/1 (sobre el roster inicial), seguido de las tres primeras mejoras legales de velocidad, expansión balanceada y velocidad restante hasta nivel 9 cuando el dinero disponible lo permite. El algoritmo reevalúa affordability; nunca compra por debajo del saldo.

### FoodFirst
Prioridad inicial: Parrillero → Premium → Mozo → Cocacolero → Fernetero; dotaciones iniciales 3/2/2/1/1, luego velocidad/expansión.

### ServiceFirst
Prioridad inicial: Mozo → Cocacolero → Fernetero → Parrillero → Premium; objetivos 2/2/2/2/1, luego velocidad/expansión.

### SpeedFirst
Compra primero hasta tres mejoras de velocidad que pueda pagar; después Mozo → Parrillero → Premium → Cocacolero → Fernetero y expansión. En seed 7717 el gasto dejó solo $15 y no llegaron contrataciones especializadas a tiempo.

### Aprendizaje y congelamiento
A1 BalancedRoleFirst entregó `[164,135,100,83,149,86,101]`, con faltantes `[66,40,10,12,56,4,14]`, y su peor porcentaje de meta fue 71.3% (Chori). A2 sumó ocho unidades adicionales pero dejó Chori al 63.9% de objetivo. A3 y A4 tuvieron peor cobertura mínima. Así se escogió BalancedRoleFirst, según mínimo cumplimiento, antes de iniciar las referencias B–E. No fue entrenamiento automatizado de IA; es una heurística de orden registrada.

## Política congelada de B–E y adaptive

Se mantuvo BalancedRoleFirst, con la misma secuencia de preferencias y ritmo de una compra cada 5s; las categorías gratis no consumen escalones pagados. B–E usan cuatro seeds fijos `[1337,407,2026,7717]`. Desde F se mantuvieron seed 2026 emparejado durante el ajuste temporal; al validar la configuración final J se requirieron seeds distintos `[407,1337,2026]`.

## Adecuación a un jugador humano

La UI y economía fueron reales, pero una automatización aplica con consistencia la prioridad predefinida y un clic cada 5s; se acerca a acciones pausadas y deliberadas, pero puede ser más disciplinada que una persona. La automatización contrata un roster final de `[4 Parrilleros,3 Premium,3 Cocacoleros,2 Ferneteros,4 Mozos]` y nueve mejoras de velocidad; es un patrón intensivo y no demuestra que una persona promedio lo descubra/ejecute en partida. Hace falta playtest humano antes de balance definitivo.
