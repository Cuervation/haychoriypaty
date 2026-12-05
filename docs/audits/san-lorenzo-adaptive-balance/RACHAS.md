# Rachas — San Lorenzo

> **HISTÓRICO — NO ES BALANCE VIGENTE.** Los análisis y ensayos de San Lorenzo son históricos y de su fecha/configuración; la duración/roster vigentes se indican en la tabla maestra. No presentar estrategia simulada como prueba humana. Consultar [tabla maestra](../../BALANCE_ACTUAL_NIVELES.md).


Una racha solo cuenta partidos completos, con la misma variante exacta y BalancedRoleFirst, semillas distintas. Cualquier derrota reinicia; ningún resultado se borró.

| Serie | intentos/semillas | resultados | margen vs tiempo configurado | Conteo máximo |
|---|---|---|---|---:|
| Variante I (330 s, +1 Parrillero) | 24 / 2026; 25 / 1337; 26 / 407 | Won; Won; **Lost** | 0.828 s; 12.648 s; pérdida al 330 s | 2, luego reinicio a 0 |
| Variante J (345 s, +1 Parrillero) | 27 / 407; 28 / 1337; 29 / 2026 | Won; Won; Won | 8.280 s; 26.016 s; 13.985 s | **3 consecutivas** |

Semilla/duración de victoria real de J: 407 = 336.720 s; 1337 = 318.984 s; 2026 = 331.015 s. No se cambió la configuración entre estas tres partidas. Los tres márgenes superan 8 s; el promedio es 16.094 s, pero no todas alcanzan el objetivo ideal de 15 s.

Las derrotas adaptativas F/G/H dejaron respectivamente faltantes `[26,1,0,0,20,0,0]`, `[15,0,0,0,5,0,0]`, `[4,0,0,0,0,0,0]`. I-26 perdió por `[11,0,0,0,2,0,0]`. Estas derrotas fueron registradas en la secuencia y no se eliminaron. Las dos victorias I (2026/1337) no cuentan como una racha de tres porque I-26 fue derrota. La serie J empieza de nuevo con J-27.

**Total:** 29 partidas completas auténticas (20 en matriz A–E y 9 adaptativas), más una ronda A1 parcial de preparación interrumpida a 21 s, no contada como partida completa. Una falla del arnés H antes del inicio no generó partida. Menos del máximo de seguridad de 200 rondas.
