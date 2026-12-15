# Auditoría Unity: estabilidad prolongada y seguimiento visual — 2026-12-02 ART

Seguimiento de la [recuperación por cierre real](unity-recuperacion-proceso-2026-12-02.md), que sigue **PASS 4/4**. Esta tanda usa **Unity 6000.6.3f1**, checkout `d492d53` con cambios locales, Game View **720×1280** con Metal para estabilidad y cuenta ficticia con persistencia en memoria.

## Estabilidad prolongada: BLOCKED por el límite de la prueba

- **All Boys: PASS focal.** Dos intentos del banco llegaron a victoria, cobro por puntero y retorno al selector tras corregir el momento del toque de COBRAR. En el último intento: **15 parrilleros, velocidad 9, 200 unidades, 43,8 s medidos**. Los contadores de esa única ronda de calentamiento (2.753 muestras) dieron P95 **25,93 ms** de intervalo del loop, **25,95 ms** de hilo principal, **14,99 ms** del contador GPU y **116.649 B/frame** de GC. No son métricas Android ni prueban tendencia.
- **Los Redondos: arranque y actividad PASS; final en este banco BLOCKED.** Con cámara ortográfica y la contratación del modo cocina, entraron **51 trabajadores**, velocidad **5**. En `Playing` a **200,709 s** de simulación se leyeron **400 entregas y 159 pedidos completos**. El propio test dejó de esperar a los **220 s** y falló porque la fase todavía era `Playing`. No observamos un cuelgue: la lectura muestra actividad antes del corte y no prueba el comportamiento posterior.
- **20 min mixtos, degradación y memoria sostenida: BLOCKED.** La ronda TD no cerró antes de la espera impuesta por el banco y no se alcanzó la fase medida después del calentamiento. La muestra de memoria al volver de All Boys pertenece al Editor completo y no permite inferir una fuga. La [tanda previa](unity-autonomo-2026-12-02.md#4-estrés-y-rendimiento--pass-de-la-carga-acotada) queda como cobertura independiente, no acumulable.

**Para repetir:** distinguir falta de avance de una ronda larga. Vigilar fase/pedidos/entregas durante la ronda, y usar un límite de seguridad TD de al menos **420 s**: las tandas anteriores por ticks llegaron a **356–361 s** en Los Redondos con otra dotación. Registrar métricas parciales por ventanas antes de esperar el final. Mantener calentamiento y 20 min posteriores, sin mezclar normal/TD en un único percentil.

[Trazas, tiempos e incidentes del banco](evidencia/unity-estabilidad-2026-12-02.txt). No se tocó el gameplay, el guardado, una cuenta real o el teléfono.

## Regresión visual focal: PASS 4/4

Unity Test Runner: **4 PASS, 0 FAIL, 0 omitidas**. Capturas nuevas del **Game View interactivo**, revisadas en los dos formatos indicados; el caso normal usa una proyección aislada, no una captura de toda la pantalla.

| Caso | Evidencia |
| --- | --- |
| Pregón de Cocacolero y Mozo en Los Redondos y Luján, a 575×1280. | Sale **«¡Hay coca y birra!»** cuando el Cocacolero termina y vuelve al puesto; no habla durante el servicio ni repite indefinidamente en reposo. [Los Redondos](evidencia/seguimiento-visual-2026-12-02/crew-chants-level-10-chori-paty.jpg) · [Luján](evidencia/seguimiento-visual-2026-12-02/crew-chants-level-14-chori-paty.jpg). |
| Espera de personal de servicio en Los Redondos, a 610×1356. | Cocacolero, Mozo y Fernetero esperan en sus ubicaciones de la franja, de cara a la valla superior. [Captura](evidencia/seguimiento-visual-2026-12-02/los-redondos-personal-espera-valla-610x1356.jpg). |
| Retiro en ambos barriles de Luján, a 575×1280. | Entra de frente, mantiene los pies plantados mientras baja el torso y no toma el producto hasta terminar el gesto. El test comprueba que carga la unidad real del producto pedido. [Coca](evidencia/seguimiento-visual-2026-12-02/lujan-retiro-frontal-CocaBarrel.jpg) · [Birra](evidencia/seguimiento-visual-2026-12-02/lujan-retiro-frontal-BeerBarrel.jpg). |
| Referencia de partida normal, proyección de cocina. | También pasa retiro frontal con apoyo fijo en ambos barriles. Es una comparación de comportamiento, no una igualdad cuadro por cuadro entre escenas. |

Prueba PlayMode `fa16f709e6264828bb2e5567e3d32b85`. No reemplaza los demás estados, resoluciones ni Android.
