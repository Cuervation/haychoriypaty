# Corrección y continuación de la auditoría Unity — 2026-12-02 ART

Seguimiento del [informe de la corrida autónoma](unity-autonomo-2026-12-02.md). Ejecutado en el **Editor interactivo Unity 6000.6.3f1**, checkout `d492d53` con cambios locales. [Resultados por caso](evidencia/unity-focal-2026-12-02.txt).

| Alcance | Resultado y límite |
|---|---|
| Desbloqueo tras Bonus Track | **PASS 3/3**: Camioneros → Vélez, La Renga → Huracán y Los Redondos → San Lorenzo, desde guardado ficticio con sucesora cerrada, cierre natural sin ganar, un registro v2 conservado, acceso tras recargar y selección por el flujo de campaña. Camioneros cubre rechazo del primer guardado, reintento con el mismo recibo y ayuda de stock contabilizada una sola vez. **PASS** adicional para abandono: no abre la siguiente ni publica marca. No hay ticket, Chulengo ni victoria nueva por el cierre no ganado. |
| Rampa y total de Los Redondos | **PASS 16/16** de la tanda EditMode focal (incluye contraste con La Renga), en los fixtures del checkout. Se actualizaron tres pruebas desfasadas respecto de 560 hinchas / 28 tramos y no se tocó el asset. |
| Stock e inicio de Nueva Chicago | **PASS 1/1 PlayMode por puntero**. La primera visita después de reponer abre la guía de Cocacolero. El rojo anterior esperaba `Playing` sin pasar por esa guía (y la primera reprueba también detectó un nombre de captura sin sufijo de resolución). El test final tocó JUGAR, verificó la guía, tocó SALTAR y llegó a `Playing` después de la pizarra. No se cambió el juego para este caso. [Guía](evidencia/chicago-stock-repuesto-guia-320x568.png) · [Partida](evidencia/chicago-stock-repuesto-jugando-320x568.png). |
| HUD y navegación | **PASS** de ajuste tipográfico del HUD en EditMode interactivo (lo que fallaba en batch); **PASS 2/2 PlayMode** de navegación del Barrio e indicador de campaña en Ranking. Capturas revisadas a 720×1280: [Barrio](evidencia/unity-focal-hub-playmode-720x1280.png), [Insignias](evidencia/unity-focal-badges-playmode-720x1280.png) y [Ranking sin conexión](evidencia/unity-focal-qa03-ranking-boca-pending-720x1280.png). No equivalen a revisar todos los tamaños ni el ranking remoto. |

La actualización no reescribe derrotas históricas: un perfil bloqueado por una ronda anterior puede terminar el bonus de nuevo. La corrección no altera dificultad, generación de pedidos ni clasificación. No cambia el criterio separado de insignias Plata/Oro, que aún exige victorias según su contrato.

**Pendientes fuera de esta tanda focal:** cierre inesperado y estabilidad prolongada; revisión visual del resto de estados y tamaños; validar el cambio en Android y en Firebase real. No se construyó ni instaló un APK, no se publicó nada y no se hizo commit/push.
