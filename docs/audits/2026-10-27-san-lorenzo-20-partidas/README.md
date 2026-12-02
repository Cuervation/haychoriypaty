# San Lorenzo — 20 partidas y recomendación de balance

> **HISTÓRICO — NO ES LA FUENTE VIGENTE.** Informe bloqueado del 2026-10-27; la configuración estática anotada era San Lorenzo 270 s y fue reemplazada por 300 s. No representa pruebas completadas ni balance actual. Ver [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


**Estado: BLOQUEADO antes de la primera partida.** No se inició ni se completó ninguna partida de las 20 solicitadas. No se generaron resultados, ganadores, faltantes ni recomendaciones basadas en juego; no deben interpretarse como 0/20 derrotas.

## Configuración efectiva verificada estáticamente

`StreetBalance.CreateOfficialLevelBalances()` en `Assets/Scripts/Core/StreetSimulation.cs` define para LevelIndex 6:

| Parámetro | Valor efectivo |
|---|---:|
| Cuotas por ID 0–6 | `[230,175,110,95,205,90,115]` |
| Total informativo | 1.020 |
| Duración | 270 s |
| Caja de la ronda | $250 |
| Plantilla inicial | 1 Parrillero normal + 1 Mozo gratuitos |
| Velocidad | ×1.00 |
| Primer Parrillero pagado | $45 |
| Primer Mozo pagado | $55 |

`Assets/Scenes/Main.unity` serializa `levelDurations` (incluye 270 s en el índice 6) y `levelGoals` agregado legado, pero no serializa `levelBalances`; por eso las metas por producto, caja y costos actuales provienen de los defaults de código. El agregado legacy no reemplaza esas cuotas.

`StreetSimulation.StartRound()` llama `ResetTeamAndSpeed()`, que reconstruye el roster al comenzar cada intento. La rama de San Lorenzo agrega un Mozo inicial, y `HireCostForRole` conserva el primer escalón pagado de Mozo en $55.

## Intento de ejecución y bloqueo

Se preparó una copia aislada del checkout en `/private/tmp/hcyp-san-lorenzo-lab-20261027`; no se modificaron código, balance, saves ni Firebase del checkout activo. La CLI de Unity informó `STATUS_NO_INSTANCES` (no hay Editor conectado con Pipeline) y se intentó ejecutar un smoke test PlayMode batch en la copia temporal.

Unity terminó antes de generar un XML de resultados: el Editor falló al abrir el canal/mutex de Unity Licensing Client (`Global\\Unity.Licensing.Client.Pipe.Unity-LicenseClient-celestino-6000.6.3`); el Package Manager también reportó `listen EPERM` en `/tmp/Unity-Upm-49117.sock`. El proceso salió con código 1 antes de ejecutar/reportar el test. No existe `smoke.xml` ni traza de juego. Una repetición no produjo reporte y se interrumpió; no se inventa como una prueba fallida del juego.

La copia temporal contiene un arnés de prueba/QA en preparación, pero no está compilado ni validado. Se diseñó para un save en memoria desbloqueado solo dentro del clon y un inventario controlado, con acciones normales de UI, compras normales y `Time.timeScale = 1`; eso no se presentó como resultado real.

## Estado de las 20 partidas

| Fase | Partidas previstas | Estado | Datos |
|---|---:|---|---|
| A — aprendizaje | 1–4 | NOT_RUN | Sin resultado de juego |
| B — referencia | 5–8 | NOT_RUN | Semillas 1337, 407, 2026, 7717 no ejecutadas |
| C — Parrillero gratuito adicional | 9–12 | NOT_RUN | No evaluado |
| D — $100 iniciales adicionales | 13–16 | NOT_RUN | No evaluado |
| E — 25% sobre primera contratación pagada por especialidad | 17–20 | NOT_RUN | No evaluado |

No hay tabla de partidas, tasa de victoria, cumplimiento, margen, curva de dinero, cuello de botella ni comparación válida. La propuesta provisional es **no cambiar el balance**: los datos de esta sesión no permiten preferir ninguna variante. No significa recomendar mantenerlo tras una medición completa.

## Próximo paso

Resolver la disponibilidad del servicio local de Unity Licensing Client y la creación del socket IPC del Package Manager para el proceso batch, o habilitar una sesión de Editor de Unity utilizable; después repetir primero un smoke de una partida real a velocidad ×1 y continuar las 20 solo si el loop completo funciona. No actualizar Unity CLI: la propia CLI indicó una actualización disponible que requiere aprobación.

## Evidencia

- Logs de intento: `/private/tmp/hcyp-san-lorenzo-lab-20261027/smoke.log`
- Copia aislada: `/private/tmp/hcyp-san-lorenzo-lab-20261027`
- Checkout activo no modificado por esta sesión; sin APK, instalación, commit ni push.
