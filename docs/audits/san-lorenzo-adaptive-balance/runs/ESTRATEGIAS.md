# Estrategias pre-registradas y método de control

Cada match usa Unity PlayMode con Time.timeScale=1, partida completa y decisión económica cada 5 s de juego (una acción humana plausible; no se usan API de ventas/recursos/reloj). Contrataciones y upgrades se disparan por el control visible mediante Input System; se respetan sus gates de caja y estado. Stock de QA se fija antes de la ronda al mismo RequiredUnits por nivel, con caja del Mercado en $0. El acceso LevelIndex 6 existe solo en un SaveData en memoria del clon de prueba; no se escribe PlayerPrefs/Firebase ni progreso real.

Estrategias:
- BalancedRoleFirst: Mozo, Parrillero normal, Premium, Cocacolero, Fernetero; objetivos iniciales 2,2,1,1,1; luego velocidad hasta x1.30, expansión balanceada y upgrades hasta el tope.
- FoodFirst: Parrillero, Premium, Mozo, Cocacolero, Fernetero; objetivos iniciales 3,2,2,1,1; luego velocidad/expansión.
- ServiceFirst: Mozo, Cocacolero, Fernetero, Parrillero, Premium; objetivos iniciales 2,2,2,2,1; luego velocidad/expansión.
- SpeedFirst: primero tres mejoras legales de velocidad; después Mozo, Parrillero, Premium, Cocacolero y Fernetero, con expansión.

Cada 30 s se recoge telemetría, incluidos entregados y faltantes por ID, pedidos pendientes, stock de cocina por producto/estado/ubicación, trabajadores por rol/estado, idle worker-seconds y caja. El JSON parcial se escribe cada decisión y muestra para sobrevivir interrupciones.

Fases planeadas:
A: cuatro aprendizajes, sin cambiar balance; ajustar la estrategia solo entre partidas y explicar cada decisión.
B: cuatro referencias base con semillas 1337, 407, 2026, 7717.
C: mismas cuatro semillas y estrategia; +1 Parrillero normal gratis.
D: mismas cuatro semillas y estrategia; $350 de apertura.
E: mismas cuatro semillas y estrategia; 25% al primer hire pagado de cada rol, redondeo a múltiplos $5 y starters gratis excluidos.
El strategy de B–E se fija solo tras analizar A1–A4. La etapa adaptativa solo empieza después de las 20.

Esto es un ensayo aislado de partida, no una campaña nueva: la única condición de QA añadida es desbloqueo y stock inicial controlado; no implica que una partida real nueva tenga acceso a San Lorenzo o stock del Mercado.
