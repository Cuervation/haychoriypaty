# Plan D: los TD dan tickets y los niveles normales dan monedas (2026-12-06)

**Actualización 2026-12-07 (a pedido, posterior): las figuritas pasan a ×2 (70 %) / ×3 (20 %) / ×4 (10 %) (promedio ×2,4; mismas probabilidades); COBRAR sigue acreditando ×1; el cierre ya no muestra el texto «x1 · x2 · x3» y la cámara de MULTIPLICAR queda a la altura de la palabra.**

**Estado: aprobada e implementada el 2026-12-06; el 2026-12-07 las figuritas pasaron a ×1 (70 %) / ×2 (20 %) / ×3 (10 %), con el mismo promedio ×1,4, y el cierre a una sola pantalla.** La regla vigente es la [Economía Plan D](../../specs/features/market-fridge.md#economía-plan-d-td-dan-tickets-y-niveles-normales-dan-monedas--2026-12-06-vigente); este documento queda como análisis. Diferencias con la propuesta: el multiplicador se sortea al guardar el resultado (la figurita elegida solo lo revela) y, como terminar un TD ya abría la cancha siguiente aunque no se atendiera a todos, el cierre muestra «SIGUIENTE: <cancha>» y permite seguir también sin haber ganado. Las cifras salen del mismo **modelo** que el [análisis de los tres planes](ECONOMIA_TRES_PLANES_2026-12-05.md), no de partidas con personas. Para repetir las cuentas:

```bash
python3 -I tools/BalanceAudit/economia/plan_d.py tools/BalanceAudit/economia
```

Pedido del usuario: que los TD den solo tickets, que los niveles normales den solo monedas, que el cierre de un TD tenga una animación moderna que no remarque la derrota, y un multiplicador de tickets (el Chulengo u otra cosa).

## 1. Por qué hay que rearmar las monedas

En Plan C los TD son el gran día de cobro: CGT, La Renga y Los Redondos dejan unos $2.700, $6.000 y $6.900 en la primera victoria. Si los TD dejan de pagar y no se toca nada más:

| Jugador | Repeticiones obligadas (mediana / peor 10 %) | Minutos de campaña | Saldo final en entradas de Boca |
|---|---|---|---|
| Casual | 5 / 11 → **25 / 42** | 223 → **301** | 1,4 → 1,0 |
| Normal | 0 / 1 → 3 / 9 | 163 → 177 | 4,5 → 1,8 |
| Experto | 0 / 0 → 0 / 0 | 115 → 115 | 14,6 → 8,5 |

Nadie queda trabado, pero el casual tiene que repetir unos 25 niveles. Por eso los niveles normales tienen que pagar más y pedir menos permisos.

## 2. Monedas: solo niveles normales

| Pieza | Plan C (vigente) | Plan D (propuesta) |
|---|---|---|
| Cobro de la primera victoria | 35 % de las ventas + 1 × sobrante | **50 %** de las ventas + 1 × sobrante |
| Cobro de una repetición ganada | 25 % + 1 × sobrante | **35 %** + 1 × sobrante |
| Permisos | 35 % de las ventas de la cuota (Chicago 10 %, All Boys $0) | **25 %** (Chicago 10 %, All Boys $0) |
| Chulengo de monedas | ×1 / ×1 / ×1,5 / ×2 / ×1,5 / ×1 / ×1 | Igual, solo en niveles normales |
| TD | 30 % de las ventas, gane o pierda (+ sobrante si gana) | **Ninguna moneda.** La caja interna del TD sigue sirviendo para contratar durante la partida, pero no pasa al Mercado |
| Derrota, abandono, perfil nuevo con $1.000 | Igual | Igual |

Resultado del modelo (4.000 campañas por perfil):

| Jugador | Plan C | Plan D |
|---|---|---|
| Casual: repeticiones obligadas (mediana / peor 10 %) | 5 / 11 | 7 / 16 |
| Casual: minutos de campaña | 223 | 219 |
| Normal: repeticiones obligadas | 0 / 1 | 0 / 2 |
| Normal: saldo final en entradas de Boca | 4,5 | 4,4 |
| Experto: saldo final en entradas de Boca | 14,6 | 14,0 |
| Trabados | 0 % | 0 % |

El casual repite un poco más que hoy, pero la campaña dura lo mismo porque ya no juega los TD por plata. La primera victoria deja más ganancia que en Plan C (0,84 de la entrada contra 0,27), porque ahora cada nivel normal tiene que pagar el siguiente sin la ayuda de un TD. Si se quiere un ascenso más ajustado, la palanca es subir los permisos al 30 %: el casual pasa a 9–11 repeticiones.

Por nivel, jugador normal (el «con ruleta» usa el promedio del Chulengo):

| Pos. | Nivel | Ventas esperadas | Mercadería | Permisos | Entrada | Cobro | Con ruleta | Ganancia de la 1.ª victoria | Costo de perder | Repetición ganada |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | All Boys | 1.050 | 0 | 0 | 0 | 788 | 1.013 | 1.013 | 0 | 574 |
| 2 | Nueva Chicago | 2.100 | 1.000 | 200 | 1.200 | 1.578 | 2.028 | 828 | 510 | 1.151 |
| 3 | CGT (TD) | — | 0 | 0 | 0 | tickets | — | — | 0 | tickets |
| 4 | Vélez | 2.362 | 0 | 565 | 565 | 1.772 | 2.278 | 1.713 | 565 | 1.291 |
| 5 | Argentinos | 5.294 | 1.778 | 1.265 | 3.042 | 4.096 | 5.266 | 2.223 | 2.172 | 3.054 |
| 6 | Ferro | 3.622 | 1.075 | 865 | 1.940 | 2.717 | 3.493 | 1.553 | 1.532 | 1.979 |
| 7 | La Renga (TD) | — | 0 | 0 | 0 | tickets | — | — | 0 | tickets |
| 8 | Huracán | 4.500 | 1.475 | 1.075 | 2.550 | 3.378 | 4.343 | 1.793 | 1.990 | 2.462 |
| 9 | Independiente | 5.481 | 1.540 | 1.305 | 2.845 | 4.116 | 5.292 | 2.447 | 2.260 | 3.001 |
| 10 | Racing | 6.174 | 1.738 | 1.470 | 3.208 | 4.693 | 6.034 | 2.826 | 2.547 | 3.454 |
| 11 | Los Redondos (TD) | — | 0 | 0 | 0 | tickets | — | — | 0 | tickets |
| 12 | San Lorenzo | 7.534 | 2.232 | 1.795 | 4.028 | 5.713 | 7.345 | 3.318 | 3.117 | 4.197 |
| 13 | River | 7.691 | 2.208 | 1.835 | 4.042 | 5.968 | 7.674 | 3.631 | 3.196 | 4.460 |
| 14 | Peregrinación (TD) | — | 0 | 0 | 0 | tickets | — | — | 0 | tickets |
| 15 | Boca | 8.474 | 2.508 | 2.020 | 4.528 | 6.555 | 8.428 | 3.901 | 3.530 | 4.887 |

Los permisos de la tabla son el total (habilitación + contribución), que se reparte por mitades como hoy.

## 3. Tickets: solo TD

- **1 ticket cada 2:30 de juego activo** en un TD, gane o no llegue. Cuenta el tiempo de partida corriendo; no cuentan la pausa, el tutorial, la pizarra de precios ni el cierre.
- **El tiempo que sobra se guarda en el perfil** para el próximo TD (por ejemplo, 7:48 da 3 tickets y deja 0:18 guardados).
- **Abandonar no suma nada**, como hoy.
- Los niveles normales ya no dan ticket, ni en la primera victoria. El cartel «+1 TICKET» del Chulengo desaparece.
- **3 tickets = 1 extra**, sin cambios. EXTRAS sigue habilitándose con Racing.
- Los tickets que cada jugador ya tiene se conservan. Los +30 de las builds Development no cambian.

Estimación con las duraciones del modelo (CGT 5 min, los otros tres 8 min; **confianza baja, hay que medirlas**):

| TD | Tickets base en la 1.ª partida completa | Con el sobre de figuritas (promedio ×1,4) |
|---|---:|---:|
| CGT | 2 | 2,8 |
| La Renga | 3 | 4,5 |
| Los Redondos | 3 | 4,5 |
| Peregrinación | 3 | 4,5 |
| **Total** | **11** | **≈ 16 (unos 5 extras)** |

Plan C daba 11 tickets (3 extras) en toda la campaña. Con Plan D se pueden juntar más repitiendo TD: en promedio un extra cada ~5,4 minutos de TD. Si resulta demasiado, hay dos palancas: canjear con 4 tickets o bajar el sobre a ×1 / ×1,5.

## 4. Multiplicador de tickets: el sobre de figuritas

> **Actualización 2026-12-07 (a pedido):** el cierre empieza con "N TICKETS" (cobra sin multiplicar) y "MULTIPLICAR", como el Chulengo. El resultado acredita los tickets base; la figurita se sortea y su diferencia se acredita solo si se toca MULTIPLICAR.

Propuesta: **un sobre de figuritas** en lugar de un segundo Chulengo. Así cada moneda tiene su ritual: el Chulengo para la plata de los niveles normales y el sobre para los tickets de los TD. Además es muy argentino, se entiende sin explicación y entra en una pantalla vertical.

- Al final de cada TD (gane o no) aparece un sobre. Se abre con un toque y aparecen tres figuritas boca abajo; el jugador elige una.
- Cada figurita sale al azar: **común ×1 (40 %), brillante ×1,5 (40 %), dorada ×2 (20 %)**. Promedio ×1,4. Nunca pierde: lo peor es ×1.
- Multiplica los tickets enteros de esa partida y redondea para arriba (3 × 1,5 = 5). El tiempo guardado no se multiplica.
- Las otras dos figuritas se apagan sin darse vuelta, para que no quede la sensación de «lo que me perdí».
- La elección se guarda como hoy el sector del Chulengo: deduplicada por `attemptId`, sin poder repetir el sorteo cerrando la app.

Alternativas descartadas: un segundo Chulengo (repite el mismo ritual en los dos modos) y un penal (atajar se siente como perder, justo lo que se quiere evitar).

## 5. Cierre del TD sin remarcar la derrota

Prototipo animado: [Cierre del TD: tickets y sobre de figuritas](https://claude.ai/artifact/PbsHbpGakdkXetNmpGu8Vo).

Un solo cierre para los dos resultados, de unos 6 a 8 segundos, que se puede saltar con un toque:

1. **Fin de la jornada.** La escena se oscurece y aparece el título «Fin de la jornada». Si ganó: caen papelitos celestes y blancos, dice «¡Atendiste a los 440 hinchas!» y muestra en amarillo «Se abrió Huracán». Si no llegó: sin rojo, sin «perdiste» ni «derrota»; dice «Atendiste a 312 de 440 hinchas». (Implementado: en los dos casos muestra «SIGUIENTE: <cancha>», porque terminar el TD ya la abre.)
2. **Reloj.** El tiempo jugado sube y un anillo se llena; cada vez que completa 2:30 salta un ticket a la fila.
3. **Sobre de figuritas** (sección 4).
4. **Resumen.** «+5 tickets», la cuenta («3 tickets × 1,5 de la figurita»), una barra con el tiempo guardado para el próximo ticket y dos botones: «Seguir» (o «Seguir a Huracán» si ganó) y «Jugar de nuevo».

En Unity se dibuja con la UI existente: botones con `StreetView.DrawStandardButton` y animaciones por tiempo, como el Chulengo. No hace falta arte nuevo salvo el sobre y las tres caras de figurita.

## 6. Qué cambió al implementarlo

- Contratos: [market-fridge.md](../../specs/features/market-fridge.md) (cobro, permisos, tickets), [tower-defense.md](../../specs/features/tower-defense.md) (cierre sin monedas, tickets por tiempo, sobre) y el resumen de [BALANCE_ACTUAL_NIVELES.md](../BALANCE_ACTUAL_NIVELES.md).
- Código: el cobro y los permisos de `StreetMarket`; el ticket de primera victoria y el cartel del Chulengo; el cierre de TD en `StreetGame`/`TowerDefenseGameMode` (sin cobro al Mercado, con tickets por tiempo activo); un campo nuevo en `StreetTicketData` para el tiempo guardado y la figurita elegida, con migración del guardado; la pantalla nueva de cierre.
- Pruebas focalizadas: cobro y permisos, tickets por tiempo (pausa excluida, sobrante guardado, sin duplicar al reintentar el guardado), sobre (elección persistida e idempotente) y la pantalla de cierre en Game View vertical.

## 7. Qué medir con partidas reales

- Cuánto dura de verdad cada TD, ganando y sin llegar. De eso depende cuántos tickets da.
- Cuántos extras tiene un jugador al llegar a Racing y a Boca.
- Si el casual siente pesadas las repeticiones de Argentinos y Huracán, que son los saltos de entrada más grandes.
