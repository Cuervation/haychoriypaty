# Evolución de estrategias

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de River son históricos y de su fecha/configuración; usar la tabla maestra para valores efectivos y no presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


- `MozoFirst_v0` (A01; congelada para B–E): Mozo primero, luego un Parrillero adicional, Premium, Cocacolero, Fernetero y speed target9. Metas: 2/1/1/1/1 en roles P/C/Premium/Fernet/Mozo; cubre todas las especialidades temprano y agrega cocina/servicio. A01: 332 unidades, 50 órdenes completas, derrota con déficit amplio.
- `CookFirst_v1` (A02): producción antes del servicio como contraste. Dos Parrilleros pagos + Premium dejaron $10 sin Mozo; cero entregas/órdenes. Descartada.
- `ServiceHeavy_v2` (A03): 3 Mozos totales con prioridades de servicio, 2 Parrilleros, Premium/Coca/Fernet; speed6. A03: 322 unidades, 42 órdenes completas, derrota y $683 restante. No superar a A01 en esa semilla distinta.
- `DeliveryFocus_v1` (A04): meta 4 Mozos, límite speed4; Mozo #4 costaba $540 y se intentó adelantar evitando los dos speed tiers finales. En seed 7717, sin embargo, la inversión inicial en dos Mozos y Parrillero dejó $25, no se contrató cobertura de especialidades, se completó solo 1 pedido. No usar como B–E.

**Estrategia congelada para B–E:** exactamente `MozoFirst_v0`, los mismos objetivos y orden de prioridad, con seeds pareados 1337/407/2026/7717. Las configuraciones económicas C/D/E cambian solo la condición descrita; nunca se alterará el plan durante las partidas.

- `LegacySpeed3ThenRoster_v1` (N–T): comienza cobertura base, sube velocidad a3, escala plantilla equilibrada `[5,3,3,2,5]`, y luego speed8. En T se mantiene sin cambio durante325s y $800: cuatro derrotas, media1.096 entregas; el seed7717 aún superó el pareado R04 por81 y redujo déficit por54. Según D68 continúa el mismo T en seed6060 antes de evaluar otro factor.
