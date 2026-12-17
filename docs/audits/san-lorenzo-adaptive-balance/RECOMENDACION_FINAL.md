# Recomendación final — no aplicar balance automáticamente

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


> **Adoption authorized 2026-10-28:** the user explicitly requested implementing configuration J. The recommendation below is the preserved historical lab conclusion, not a continuing prohibition. See [ADOPCION_J.md](ADOPCION_J.md) for the scoped implementation and new validation; the historical match data remain unchanged.

## Resultado experimental

La matriz inicial produjo 0/20 victorias. El mejor factor individual fue 1 Parrillero normal inicial adicional (C: +8.0% de entregas promedio frente a baseline), pero no fue suficiente en 270 s. Más capital (+$100) y descuento de primera contratación no superaron al Parrillero en las métricas principales y todas las fases finalizaron derrotadas. Durante adaptación, con ese Parrillero extra, 285/300/315 s aún no bastaron para seed 2026; 330 s permitió dos victorias y luego falló seed 407 por 11 Choris y 2 Cocas. A 345 s se consiguieron tres victorias consecutivas en seeds 407, 1337 y 2026.

## Configuración mínima demostrada ganadora repetidamente en este protocolo

- LevelIndex 6, 345 segundos **en el fixture experimental** (75 s adicionales sobre los 270 oficiales).
- Dos Parrilleros normales iniciales, de los cuales uno es el starter adicional gratuito.
- Un Mozo inicial gratuito.
- $250, velocidad ×1.00 y resto del roster sin gratuitos.
- Todas las cuotas/precios/costos oficiales intactos.
- Estrategia BalancedRoleFirst, decisiones de compra al menos cada 5 s.

Resultados de la racha: 3/3, tiempos 336.720/318.984/331.015 s y márgenes 8.280/26.016/13.985 s. Promedio de margen 16.094 s. No se afirma que esa configuración sea mínimamente necesaria: no se ejecutó ablation de 345 s con starter normal, ni un ensayo de tiempo-extra sin Parrillero. El experimento combinó el mejor factor individual de C con tiempo incremental. Esto impide atribuir causalidad por separado.

## Recomendación

1. **No cambiar ahora el balance oficial** (se preservó intacto y el usuario pidió recomendación con evidencia, no implementación permanente).
2. Si se autoriza una sola prueba de gameplay posterior, probar como candidato provisional exactamente el paquete 2 Parrilleros + 1 Mozo, $250, 345 s, con las metas vigentes. Limitarlo a San Lorenzo.
3. Antes de adoptar, hacer ablation separada y, sobre todo, playtest humano para responder si 75 s adicionales son aceptables o si el empleado extra solo bastaría con menos tiempo. La política automatizada, que contrata 16 empleados totales entre cinco roles y compra velocidad hasta ×1.90, no representa necesariamente una experiencia humana casual.
4. Investigar el flujo de pedidos/recogida: la cola mantiene pedidos Chori/Coca, quedan productos cocidos en mesas y los Mozos pasan tiempo en rutas. No ajustar precios ni dar dinero para disimular ese cuello.

## Respuestas a las preguntas de balance

- **Estrategia más efectiva en las rondas originales:** BalancedRoleFirst según mejor cobertura del peor objetivo en A; no ganó en la fase original.
- **Producto que más frenó:** Chori, luego Coca; Paty también tuvo faltantes, pero menor promedio.
- **¿Alcanza jugar mejor?:** no con las cuatro políticas de aprendizaje ensayadas en 270 s; no equivale a demostrar imposibilidad para humanos.
- **¿Qué aporta el Parrillero extra?:** +63.75 unidades promedio en las mismas cuatro semillas respecto de B, pero 0/4 triunfos por sí solo.
- **¿Sirven $100 extra o descuento?:** no mejoran tanto como C; saldos altos señalan que la caja no es el cuello principal.
- **¿El Mozo inicial alcanza?:** un Mozo starter permitió arrancar; las partidas finales contrataron más Mozos. El flujo de entrega sigue siendo candidato a cuello de botella, no aislado causalmente.
- **¿Variante demasiado fácil?:** ninguna evidencia de que sea trivial. La serie final ganó con margen entre 8.3–26.0 s, no instantáneamente; falta test humano.

## Alcance / limitación

Las 29 partidas son evidencia de automatización por UI en PlayMode aislado, stock controlado, seed/demanda y política definida. No equivalen a campaña desde cero, no prueban sincronización Firebase y no certifican diversión. Sin APK, instalación, commit ni push. Ver `INFORME_COMPLETO.md` y datos crudos bajo `runs/`.
