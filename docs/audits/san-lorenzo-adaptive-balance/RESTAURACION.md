# Restauración — verificación posterior al laboratorio

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


> **Registro histórico del cierre del laboratorio, anterior a la adopción autorizada de J (2026-10-28).** Los hashes y 270s de abajo prueban la restauración de aquel ensayo; la configuración vigente posterior (345s y dos normales gratuitos) está en [ADOPCION_J.md](ADOPCION_J.md). No se reescribe la evidencia original.

**Estado: PASS; no se alteró ningún archivo de balance oficial.** El experimento se ejecutó en `/private/tmp/hcyp-san-lorenzo-adaptive-20261028`, con datos guardados dentro de `SaveData` en memoria, balance temporal del clon y firebase deshabilitado. No se editó el checkout activo, escena, assets ni persistencia real.

## Hashes capturados antes y comprobados al cierre

| Archivo | SHA-256 inicio | SHA-256 final | Verificación |
|---|---|---|---|
| `Assets/Scripts/Core/StreetSimulation.cs` | `b62084f1f18bd0e61c430bb855eb5a32efdfcaeafab70f06d1c5c41b1860b029` | `b62084f1f18bd0e61c430bb855eb5a32efdfcaeafab70f06d1c5c41b1860b029` | PASS |
| `Assets/Scripts/Core/StreetGame.cs` | `3cff8cd655a96a07fe6619a7ea14b4aad6276f57fb9cb6ae9685f6479fa25227` | `3cff8cd655a96a07fe6619a7ea14b4aad6276f57fb9cb6ae9685f6479fa25227` | PASS |
| `Assets/Scenes/Main.unity` | `9dd59ff78336027dfbb3196711de8809533d8210594af800db450d939771d4c8` | `9dd59ff78336027dfbb3196711de8809533d8210594af800db450d939771d4c8` | PASS |
| `Assets/Tests/PlayMode/StreetAutonomousCampaignUiTests.cs` | `7bf88c8bd641bfa17f81953f8de77bc22a634a70a30d870a9d4ddd3dc040256d` | `7bf88c8bd641bfa17f81953f8de77bc22a634a70a30d870a9d4ddd3dc040256d` | PASS |
| `specs/features/street-automation.md` | `66cd187b5cdd8dd3a140c12540a5ba9df4f56b75a096be9bd290cefb3554a7a1` | `66cd187b5cdd8dd3a140c12540a5ba9df4f56b75a096be9bd290cefb3554a7a1` | PASS |

## Configuración y estado

- `Assets/Scenes/Main.unity`: hash igual al original; incluye `levelDurations[6]=270`; las variantes de 285–345 s solo se cambiaron en memoria del clon y nunca fueron guardadas a escena.
- `StreetBalance.CreateOfficialLevelBalances()` y la curva de contratos/costos/precios: archivo/hash igual al original. Los resultados no tocaron save, Firebase, PlayerPrefs, ingredientes persistentes ni resultado de partida real.
- Los dos archivos temporales que el arnés modificó (`StreetSimulation.cs` con hook QA, `StreetAutonomousCampaignUiTests.cs` con harness/escenarios) fueron repuestos en el clon desde el checkout vigente después de copiar snapshots de evidencia. Sus hashes en el clon coinciden con los archivos fuente oficiales.
- Otros diez niveles: no recibieron ediciones. El código de simulación, escena y contrato permanecen byte a byte iguales a la captura original; por ello no hay modificación de balance que propague a otros niveles. No se ejecutó la suite de juego para cada nivel porque el experimento no modificó lógica oficial.
- Checkout activo tenía modificaciones locales ajenas al laboratorio antes de empezar; no se limpiaron ni se sobrescribieron. La comparación es de hashes dirigidos, no de Git status limpio.
- Los archivos completos JSON, decisiones, NUnit XML, y snapshots de harness que prueban el protocolo están conservados bajo `runs/`; no se eliminó evidencia.

## Límites de restauración

No se generó APK, instaló en dispositivo, hizo commit ni push. El test runner de Unity escribió su `TestResults.xml` estándar en Application Support como side effect; la partida misma usó persistencia en memoria y no abrió Firebase.
