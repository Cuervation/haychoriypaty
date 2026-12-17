# AUDITORÍA INTEGRAL DE RESPONSIVE — HAY CHORI Y PATY

> **HISTÓRICO — NO ES LA FUENTE VIGENTE.** Corte visual 2026-10-09 (11 niveles del alcance de entonces); precede a Huracán, Tower Defense de campaña y Argentinos Juniors. Las capturas no cubren la campaña vigente completa ni dispositivos físicos. Ver [índice SDD](../specs/README.md).


**Fecha:** 9 de octubre de 2026. **Solo análisis:** no se implementó ninguna corrección.  
**Checkout real conectado a Unity:** `/Users/celestino/HayChoriYPaty`. Unity 6000.6.3f1, Main, Android, orientación portrait.  
**Estado:** auditoría visual y técnica ejecutada en Editor. No equivale a certificación de teléfonos físicos ni a un playthrough de progresión.

## A. Resumen ejecutivo

- **12/12 resoluciones solicitadas** capturadas, más 1440×3088 y 1200×2640 del Device Simulator: **14 tamaños únicos**.
- **11/11 niveles** inspeccionados individualmente en 360×800,1080×1920 y 1536×2048. Victoria/derrota de los 11 a 360×800.
- **151 capturas completas de Game View** y **3 de Device Simulator**; originales sin anotaciones. Siete estados principales en cada resolución; portada previa, selector bloqueado, Velocidad máxima, ingreso de clientes, servicio con avance real y comienzo de trifulca ampliados en dos ratios.
- **12 hallazgos:** 0 críticos, 6 altos, 6 medios, 0 bajos. “Alta” significa prioridad de corrección, no una falla de economía.
- **72 probes de geometría de entrada**, sin disparar compras/navegación. No suites globales.
- Problemas compartidos: transformaciones verticales distintas, tamaños fijos sin reflow, HUD fuera de Safe Area, doble dibujo decorativo e importación que altera aspecto de murales.
- La mezcla de banderines tiene **dos orígenes diferentes**: decoración root retenida y doble composición full-screen/área segura. El crema de Boca es parte del tema; no se clasificó como error por su color.
- La banda sobre el mural se reprodujo, pero **no fue universalmente blanca**: Vélez la muestra azul, Chicago/Independiente usan sus tonos. La causa comprobada es fit inferior y banda de altura distinta del mural, agravada por dimensiones importadas.
- El juego/escenas/configuraciones/SDD permanecieron sin cambios respecto al inicio. Se preservaron los 11 archivos ya modificados y la auditoría antigua.

### Prioridades principales

1. R04/R05/R06: componer tablet sin cortar compras, selector ni pedidos.
2. R07/R08: unificar dibujo/entrada y respetar recortes físicos.
3. R03 antes de R02: resolver proporciones importadas antes de reajustar murales.
4. R01/R09/R10/R11/R12: capas decorativas, márgenes, lectura y resultado.

## B. Método y validez de la evidencia

Captura **asíncrona ScreenCapture del Game View enfocado**, con perfil fijo temporal. Cada PNG de la matriz se verificó por sus dimensiones IHDR; no es una imagen de cámara aislada ni una simulación dibujada externamente. Se reutilizó temporalmente un perfil custom ya existente, sin guardar GameViewSizes; su 1080×1920 e índice 19 se restauraron.

Los escenarios son **fixtures temporales de la simulación/renderizador reales**, no partidas guardadas: se deshabilitó Update de StreetGame para evitar persistencia; se instanciaron simulaciones de cada nivel, se financiaron contrataciones por la API real y se avanzó StreetSimulation.Step. La cola se llenó con clientes reales y pedidos combinados 1–4; posiciones Waiting se colocaron por fixture para poder comparar la misma escena. Juego principal: 15 empleados/21 clientes. El estado de servicio avanzó 12s. Victoria/derrota se prepararon expresamente para auditar la presentación; **no se afirma que esas victorias se hayan obtenido jugando**. No se alteró código, balance ni catálogo.

Las anotaciones son copias de las capturas; sus recuadros no cambian el original. Añaden una cabecera informativa fuera de la imagen original. Comparativas reducen tamaño uniformemente y muestran la resolución de origen; inspeccionar originales para tipografía/píxeles.

[Manifest Game View](responsive-audit-images/capture-manifest.csv) · [Manifest vertical](responsive-audit-images/vertical-manifest.csv) · [Probes input](responsive-audit-images/hitbox-probes.csv) · [Importación mural](responsive-audit-images/mural-imports.csv) · [Hallazgos CSV](responsive-audit-images/findings.csv)

## C. Matriz de compatibilidad

**C = encuadre visual correcto para ese estado; P = problema detectado; NV = no verificable.** C no certifica el toque real, gameplay, densidad ni ausencia de todos los problemas heredados. Selector incluye ambas páginas. La matriz principal usa área segura completa, sin notch: los perfiles de dispositivo están separados abajo.

| Resolución | Menú | Selector | Ready | Juego/compras/HUD | Victoria | Derrota | Evidencias originales |
|---|---|---|---|---|---|---|---|
|320x568|C visual|P:miniaturas R02/R03|P:R01,R02,R11|P:R01,R10,R11|P:R11|P:R12|[menu](responsive-audit-images/320x568/00-menu.png) · [selector-page1](responsive-audit-images/320x568/01-selector-page1.png) · [selector-page2](responsive-audit-images/320x568/02-selector-page2.png) · [ready](responsive-audit-images/320x568/03-ready.png) · [playing](responsive-audit-images/320x568/04-playing.png) · [victory](responsive-audit-images/320x568/05-victory.png) · [defeat](responsive-audit-images/320x568/06-defeat.png)|
|360x640|C visual|P:miniaturas R02/R03|P:R01,R02,R11|P:R01,R10,R11|P:R11|P:R12|[menu](responsive-audit-images/360x640/00-menu.png) · [selector-page1](responsive-audit-images/360x640/01-selector-page1.png) · [selector-page2](responsive-audit-images/360x640/02-selector-page2.png) · [ready](responsive-audit-images/360x640/03-ready.png) · [playing](responsive-audit-images/360x640/04-playing.png) · [victory](responsive-audit-images/360x640/05-victory.png) · [defeat](responsive-audit-images/360x640/06-defeat.png)|
|360x800|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07,R11|P:R01,R10,R11|P:R11|P:R12,R07|[menu](responsive-audit-images/360x800/00-menu.png) · [selector-page1](responsive-audit-images/360x800/01-selector-page1.png) · [selector-page2](responsive-audit-images/360x800/02-selector-page2.png) · [ready](responsive-audit-images/360x800/03-ready.png) · [playing](responsive-audit-images/360x800/04-playing.png) · [victory](responsive-audit-images/360x800/05-victory.png) · [defeat](responsive-audit-images/360x800/06-defeat.png)|
|393x852|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/393x852/00-menu.png) · [selector-page1](responsive-audit-images/393x852/01-selector-page1.png) · [selector-page2](responsive-audit-images/393x852/02-selector-page2.png) · [ready](responsive-audit-images/393x852/03-ready.png) · [playing](responsive-audit-images/393x852/04-playing.png) · [victory](responsive-audit-images/393x852/05-victory.png) · [defeat](responsive-audit-images/393x852/06-defeat.png)|
|412x915|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/412x915/00-menu.png) · [selector-page1](responsive-audit-images/412x915/01-selector-page1.png) · [selector-page2](responsive-audit-images/412x915/02-selector-page2.png) · [ready](responsive-audit-images/412x915/03-ready.png) · [playing](responsive-audit-images/412x915/04-playing.png) · [victory](responsive-audit-images/412x915/05-victory.png) · [defeat](responsive-audit-images/412x915/06-defeat.png)|
|720x1600|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/720x1600/00-menu.png) · [selector-page1](responsive-audit-images/720x1600/01-selector-page1.png) · [selector-page2](responsive-audit-images/720x1600/02-selector-page2.png) · [ready](responsive-audit-images/720x1600/03-ready.png) · [playing](responsive-audit-images/720x1600/04-playing.png) · [victory](responsive-audit-images/720x1600/05-victory.png) · [defeat](responsive-audit-images/720x1600/06-defeat.png)|
|1080x1920|C visual|P:miniaturas R02/R03|P:R01,R02|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12|[menu](responsive-audit-images/1080x1920/00-menu.png) · [selector-page1](responsive-audit-images/1080x1920/01-selector-page1.png) · [selector-page2](responsive-audit-images/1080x1920/02-selector-page2.png) · [ready](responsive-audit-images/1080x1920/03-ready.png) · [playing](responsive-audit-images/1080x1920/04-playing.png) · [victory](responsive-audit-images/1080x1920/05-victory.png) · [defeat](responsive-audit-images/1080x1920/06-defeat.png)|
|1080x2400|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/1080x2400/00-menu.png) · [selector-page1](responsive-audit-images/1080x2400/01-selector-page1.png) · [selector-page2](responsive-audit-images/1080x2400/02-selector-page2.png) · [ready](responsive-audit-images/1080x2400/03-ready.png) · [playing](responsive-audit-images/1080x2400/04-playing.png) · [victory](responsive-audit-images/1080x2400/05-victory.png) · [defeat](responsive-audit-images/1080x2400/06-defeat.png)|
|1170x2532|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/1170x2532/00-menu.png) · [selector-page1](responsive-audit-images/1170x2532/01-selector-page1.png) · [selector-page2](responsive-audit-images/1170x2532/02-selector-page2.png) · [ready](responsive-audit-images/1170x2532/03-ready.png) · [playing](responsive-audit-images/1170x2532/04-playing.png) · [victory](responsive-audit-images/1170x2532/05-victory.png) · [defeat](responsive-audit-images/1170x2532/06-defeat.png)|
|1290x2796|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/1290x2796/00-menu.png) · [selector-page1](responsive-audit-images/1290x2796/01-selector-page1.png) · [selector-page2](responsive-audit-images/1290x2796/02-selector-page2.png) · [ready](responsive-audit-images/1290x2796/03-ready.png) · [playing](responsive-audit-images/1290x2796/04-playing.png) · [victory](responsive-audit-images/1290x2796/05-victory.png) · [defeat](responsive-audit-images/1290x2796/06-defeat.png)|
|1440x3200|P:R07|P:R07; miniaturas R02/R03|P:R01,R02,R07|P:R01,R10|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/1440x3200/00-menu.png) · [selector-page1](responsive-audit-images/1440x3200/01-selector-page1.png) · [selector-page2](responsive-audit-images/1440x3200/02-selector-page2.png) · [ready](responsive-audit-images/1440x3200/03-ready.png) · [playing](responsive-audit-images/1440x3200/04-playing.png) · [victory](responsive-audit-images/1440x3200/05-victory.png) · [defeat](responsive-audit-images/1440x3200/06-defeat.png)|
|1536x2048|P:R07|P:R05,R07|P:R01,R02,R07|P:R01,R10,R04,R06|C encuadre; sin certificar legibilidad física|P:R12,R07|[menu](responsive-audit-images/1536x2048/00-menu.png) · [selector-page1](responsive-audit-images/1536x2048/01-selector-page1.png) · [selector-page2](responsive-audit-images/1536x2048/02-selector-page2.png) · [ready](responsive-audit-images/1536x2048/03-ready.png) · [playing](responsive-audit-images/1536x2048/04-playing.png) · [victory](responsive-audit-images/1536x2048/05-victory.png) · [defeat](responsive-audit-images/1536x2048/06-defeat.png)|

### Dispositivos, insets y límites

| Perfil real disponible en Simulator | Render | SafeArea (x,y,w,h, origen inferior) | Resultado |
|---|---|---|---|
| iOS Notch Device |1170×2532|(0,102,1170,2289), inset superior 141|P:R08/R09. Captura real, sin máscara física de notch.|
| Punch Hole Center |1440×3088|(0,0,1440,2999), superior 89; cutout(685,2999,70,89)|P:R08. El recorte cruza el contador superior.|
| Wide Pill Cutout |1200×2640|(0,0,1200,2499), superior 141; cutout(0,2499,392,141)|P:R08/R09. Perfil genérico con recorte a la izquierda; **no certifica Dynamic Island de iPhone**.|

Todos reportaron fullScreen=true. Se leyeron navigationBarHeight y cornerRadius de los perfiles, pero no se ejecutó una captura con barra Android activa ni se verificó máscara de esquinas. **NV:** Android navigation visible, Dynamic Island exacta, notch físico y densidad/tamaño de toque reales. No se probó landscape: el proyecto es portrait y deshabilita autorrotación landscape.

**Limitación específica de Device Simulator:** las capturas mostraron IMGUI pero no la capa nativa de cocina/trabajadores. No se contabilizó esa ausencia como defecto del juego ni se usó para evaluar estaciones. Su composición completa sí está en las 151 capturas de Game View. La evaluación de SafeArea/HUD/decoración utiliza las capas presentes y los datos efectivos del perfil.

![Comparativa de perfiles reales del Device Simulator](responsive-audit-images/comparisons/devices.png)

## D. Cobertura de pantallas, estados y niveles

| Pantalla/estado | Ejecución/evidencia | Observación |
|---|---|---|
| Portada antes de logo |07-cover en 360×800 y 1536×2048|Full-bleed; recorte lateral deliberado, sin deformar portada.|
| Menú con logo/Jugar/Salir |00-menu en 12 resoluciones|Encuadre generalmente correcto; tablet compacta distancias yR07 afecta entrada custom.|
| Selector/desbloqueos |Páginas1/2 en 12;08-locked-selector en 2|Todos los 11 nombres/slots; locks preparados en memoria, no se guardó progreso.|
| Ready |03-ready en 12|Los catálogos grandes ocultan compras explícitamente; gran zona baja vacía es consecuencia del diseño actual, no falta de render.|
| Juego/contratación/Velocidad |04-playing en 12;11 niveles×3res|Incluye dinero, equipo, precios, cuotas y21 pedidos.|
| Velocidad máxima |09-speed-max en 2|La API real compró9 mejoras; etiqueta ×1,90/MÁX presente. No es prueba de balance económico.|
| Ingreso de clientes |10-entering en 2|Posiciones Entering reales tras 0,35s de Step.|
| Servicio/progreso parcial |11-service en 2|15 trabajadores;12s de Step, counters y posiciones reales.|
| Victoria/finalización |05-victory en 12 y11 niveles a 360×800|Popup adaptado; resumen densoR11; preparado por fixture.|
| GameOver/trifulca |06-defeat en 12 y11 niveles a 360×800;12-riot-start en 2|R12; se contrastaron inicio y destrucción avanzada, no video continuo.|
| Otras ventanas |Inspección de OnGUI/DispatchAction/ReadyPanel/ResultPanel|No se halló una pantalla independiente de contratación, precios o mejora: son controles de gameplay. No se inventaron pantallas.|

Los 15 empleados aparecen con asignaciones reales. Se observa densidad/superposición transitoria en el carril; **no se diagnosticó solapamiento permanente ni bloqueo de movimiento a partir de una imagen congelada**. Esta auditoría no es un test de concurrencia ni rendimiento.

![Estados especiales reales: portada, locks, máximo, ingreso, servicio y trifulca](responsive-audit-images/comparisons/dynamic-and-special.png)

### Los11 escenarios

| Nivel | Catálogo / estaciones visibles |360×800|1080×1920|1536×2048|Victoria / derrota 360×800|
|---|---|---|---|---|---|
|1. All Boys|1 producto; tabla/parrilla normal|[captura](responsive-audit-images/360x800/level-01.png)|[captura](responsive-audit-images/1080x1920/level-01.png)|[captura](responsive-audit-images/1536x2048/level-01.png)|[victoria](responsive-audit-images/360x800/level-01-victory.png) / [derrota](responsive-audit-images/360x800/level-01-defeat.png)|
|2. Nueva Chicago|2; normal+Coca|[captura](responsive-audit-images/360x800/level-02.png)|[captura](responsive-audit-images/1080x1920/level-02.png)|[captura](responsive-audit-images/1536x2048/level-02.png)|[victoria](responsive-audit-images/360x800/level-02-victory.png) / [derrota](responsive-audit-images/360x800/level-02-defeat.png)|
|3. Vélez|3; normal+Coca|[captura](responsive-audit-images/360x800/level-03.png)|[captura](responsive-audit-images/1080x1920/level-03.png)|[captura](responsive-audit-images/1536x2048/level-03.png)|[victoria](responsive-audit-images/360x800/level-03-victory.png) / [derrota](responsive-audit-images/360x800/level-03-defeat.png)|
|4. Ferro|5; normal+premium+Coca+cerveza|[captura](responsive-audit-images/360x800/level-04.png)|[captura](responsive-audit-images/1080x1920/level-04.png)|[captura](responsive-audit-images/1536x2048/level-04.png)|[victoria](responsive-audit-images/360x800/level-04-victory.png) / [derrota](responsive-audit-images/360x800/level-04-defeat.png)|
|5. Independiente|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-05.png)|[captura](responsive-audit-images/1080x1920/level-05.png)|[captura](responsive-audit-images/1536x2048/level-05.png)|[victoria](responsive-audit-images/360x800/level-05-victory.png) / [derrota](responsive-audit-images/360x800/level-05-defeat.png)|
|6. Racing|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-06.png)|[captura](responsive-audit-images/1080x1920/level-06.png)|[captura](responsive-audit-images/1536x2048/level-06.png)|[victoria](responsive-audit-images/360x800/level-06-victory.png) / [derrota](responsive-audit-images/360x800/level-06-defeat.png)|
|7. San Lorenzo|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-07.png)|[captura](responsive-audit-images/1080x1920/level-07.png)|[captura](responsive-audit-images/1536x2048/level-07.png)|[victoria](responsive-audit-images/360x800/level-07-victory.png) / [derrota](responsive-audit-images/360x800/level-07-defeat.png)|
|8. River|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-08.png)|[captura](responsive-audit-images/1080x1920/level-08.png)|[captura](responsive-audit-images/1536x2048/level-08.png)|[victoria](responsive-audit-images/360x800/level-08-victory.png) / [derrota](responsive-audit-images/360x800/level-08-defeat.png)|
|9. Boca|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-09.png)|[captura](responsive-audit-images/1080x1920/level-09.png)|[captura](responsive-audit-images/1536x2048/level-09.png)|[victoria](responsive-audit-images/360x800/level-09-victory.png) / [derrota](responsive-audit-images/360x800/level-09-defeat.png)|
|10. Sindicato de Camioneros|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-10.png)|[captura](responsive-audit-images/1080x1920/level-10.png)|[captura](responsive-audit-images/1536x2048/level-10.png)|[victoria](responsive-audit-images/360x800/level-10-victory.png) / [derrota](responsive-audit-images/360x800/level-10-defeat.png)|
|11. Los Redondos|7; normal+premium+Fernet+Coca+cerveza|[captura](responsive-audit-images/360x800/level-11.png)|[captura](responsive-audit-images/1080x1920/level-11.png)|[captura](responsive-audit-images/1536x2048/level-11.png)|[victoria](responsive-audit-images/360x800/level-11-victory.png) / [derrota](responsive-audit-images/360x800/level-11-defeat.png)|

Cada escenario conserva su propio mural y fans. Camioneros reutiliza explícitamente la familia de hinchas Ferro; no se consideró por sí solo una asignación accidental. Boca configura azul/amarillo/crema; San Lorenzo azul/rojo/crema; Redondos gris oscuro/rojo/dorado. El artwork de victoria contiene banderas monocromáticas compartidas: se identificó como arte de UI reutilizado, no como un nivel equivocado.

![Once niveles a20:9](responsive-audit-images/comparisons/levels-360x800.png)

![Once niveles en tablet4:3](responsive-audit-images/comparisons/levels-1536x2048.png)

## E. Catálogo detallado de hallazgos

Las causas siguientes distinguen hechos medidos de hipótesis pendientes. Ninguna recomendación fue implementada.

### R01 — Decoración de Floresta retenida detrás de los banderines del club

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** 2–11; juego/Ready/selector; todas las resoluciones.
- **Observado:** Se observan triángulos claros/oscuros junto a los azules/amarillos de Boca. Hay decoración horneada en el fondo raíz y una fila procedural transparente superpuesta. No es un selector de club fallando. Boca además tiene acento crema explícito: esos tres banderines crema de su fila procedural de veinte son correctos según el tema actual.
- **Esperado:** Una única composición decorativa coherente con el club, sin restos involuntarios de otra fila.
- **Responsable:** StreetView.OnEnable (291), DrawBackdropLayers (895–909), DrawClubPennants (940–961); ClubPennantRenderer.CreateTexture (333–365) y ClubVisualTheme.GetPennantColor (310–316).
- **Causa raíz / certeza:** El fondo street-background-open-street-v4 se reutiliza siempre; el overlay no borra sus píxeles porque su lienzo RGBA inicial es transparente. Se confirmó el origen mediante PNG raíz y orden de dibujo.
- **Solución propuesta:** Separar la decoración fija del fondo o enmascarar solo su franja antes de dibujar una única fila del tema. No eliminar el crema de Boca por suponer que es un error.
- **Riesgo de regresión:** Medio: borrar indiscriminadamente puede dañar el fondo o alterar All Boys. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/360x800/level-09.png).

![R01 copia anotada de evidencia real](responsive-audit-images/annotated/R01.png)

### R02 — Bandas superiores/laterales sin mural; no un hueco blanco genérico

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** 2–5 en teléfonos altos; también 6–11 al comprimirse la banda en tablet; gameplay/Ready/selector de fondo.
- **Observado:** Vélez deja unos 36 px de azul plano entre el HUD y el mural a 360×800. Ferro ocupa menos ancho cuando su mural se ajusta a la altura disponible. En los perfiles con safe area se amplía además el desajuste entre la barra física y la composición segura. No se reprodujo una franja universal blanca: su color depende del tema y el fondo.
- **Esperado:** Mural continuo bajo el HUD, con cobertura/adaptación deliberada y sin deformar figuras.
- **Responsable:** StreetView.DrawThemedMural (912–937), DrawRaw (2398–2402), DrawGameplayScreenFill (864–878).
- **Causa raíz / certeza:** La banda comienza en y68; en niveles 2–5 mide118×v. DrawRaw ajusta por el menor factor y alinea abajo. La textura Vélez importada tiene altura natural 93,15 a ancho 540; con v 1,25, el hueco es147,5−93,15=54,35 unidades, equivalentes a 36,23px. Los niveles 6–11 limitan la altura por el mostrador y pueden exponer laterales. R03 agrava la diferencia.
- **Solución propuesta:** Definir una sola banda desde el borde seguro del HUD hasta la calle; elegir cover/crop con un anclaje validado por club o extensión decorativa, sin estirar retratos. Corregir primero importación y después medir el layout.
- **Riesgo de regresión:** Medio: un cover indiscriminado puede cortar rostros, escudos o inscripciones. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/360x800/level-03.png).

![R02 copia anotada de evidencia real](responsive-audit-images/annotated/R02.png)

### R03 — La proporción importada de siete murales difiere del PNG

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** Niveles3,4,5,7,9,10,11; todas las resoluciones; juego y miniaturas.
- **Observado:** El editor utiliza texturas con aspecto diferente del archivo fuente. Vélez 2116×743→2048×512; Ferro 1898×829→2048×1024; Independiente 2054×766→2048×512; San Lorenzo/Boca 887×1774→2048×2048; Camioneros/Redondos 941×1672→2048×2048. No es solo recorte: la relación horizontal/vertical cambia antes de calcular la banda.
- **Esperado:** Importación que preserve el aspecto original y layout calculado sobre una textura no deformada.
- **Responsable:** Assets/Art/Street/Resources/street-mural-{velez,ferro,independiente}-master-v1.png.meta y street-background-{sanlorenzo,boca,camioneros,losredondos}-v1.png.meta, nPOTScale línea43; StreetView.DrawThemedMural (923–929).
- **Causa raíz / certeza:** Dimensiones confirmadas con PIL, GetSourceTextureWidthAndHeight y Resources.Load. Los siete importers reportan NPOT ToNearest. La discrepancia de textura y su efecto sobre fit están confirmados; aislar cuánto aporta cada override/caché de importación requiere una reimportación controlada que NO se hizo en esta auditoría.
- **Solución propuesta:** Revisar NPOT/overrides del grupo, preservar aspecto y reimportar controladamente en una tarea de corrección; validar todos los crops normalizados sin cambiar los PNG originales.
- **Riesgo de regresión:** Medio: corregir la proporción altera altura, recorte y composición; debe revisarse junto con R02. **Complejidad:** Bajo–medio.
- **Original completo:** [abrir captura](responsive-audit-images/360x800/level-07.png).

![R03 copia anotada de evidencia real](responsive-audit-images/annotated/R03.png)

### R04 — Botones de contratación solapados y cortados en tablet

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** 1536×2048; Ferro y niveles5–11; juego, contratación y Velocidad.
- **Observado:** Con cinco acciones, la fila inferior pierde su borde/precio inferior y se pisa con la superior. Con cuatro acciones también hay intersección. Son controles reales del juego, no una pantalla ilustrativa.
- **Esperado:** Todas las compras visibles, separadas, dentro del viewport y accesibles.
- **Responsable:** StreetView.CatalogUpgradeCardBounds (129–137), Upgrade (2150–2200), LayoutRect (397).
- **Causa raíz / certeza:** En tablet v 0,75 se reduce la separación vertical pero se conservan alturas. Cinco acciones: paso 108×0,75=81 frente a altura 100, intersección19 unidades; última tarjeta acaba en736 cuando el canvas mide 720, recorte16 unidades (45,5px). Cuatro acciones: intersección17 unidades.
- **Solución propuesta:** Distribuir el bloque de compras por altura disponible con un layout común; recalcular filas/alturas o reservar su espacio antes de la cocina, manteniendo una única geometría para dibujo y toque.
- **Riesgo de regresión:** Alto: puede desplazar estaciones/HUD o cambiar áreas de toque si se ajusta aislado. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/1536x2048/04-playing.png).

![R04 copia anotada de evidencia real](responsive-audit-images/annotated/R04.png)

### R05 — Selector: tarjetas y navegación se superponen en 4:3

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** 1536×2048; páginas1/2 y los 11 niveles.
- **Observado:** Las filas se pisan y la navegación inferior invade la última tarjeta; imagen, caption y etiquetas se comprimen de forma diferente. En las demás resoluciones también existen miniaturas con grandes franjas marrones, especialmente Vélez/Independiente/San Lorenzo: son fit de imágenes muy anchas, agravados porR03.
- **Esperado:** Tarjetas autónomas con contenido legible y paginación fuera de sus bounds.
- **Responsable:** StreetView.LevelSelectCardBounds (1242–1248), DrawLevelSelectCard (1251–1292), DrawLevelSelectArtwork (1294–1326).
- **Causa raíz / certeza:** Altura150 fija y paso 174×v: tablet tiene paso130,5 e intersección19,5 unidades. Offsets de arte/caption se escalan por Y pero sus alturas no; la paginación comienza en666×v. Las miniaturas usan DrawRaw fit/bottom y no un crop específico de tarjeta.
- **Solución propuesta:** Reflow de filas/columnas según altura, composición local uniforme de cada tarjeta y thumbnails con crop propio reutilizable, no excepciones por resolución.
- **Riesgo de regresión:** Medio: regresiones en etiquetas largas, locks y selección de la última cancha. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/1536x2048/01-selector-page1.png).

![R05 copia anotada de evidencia real](responsive-audit-images/annotated/R05.png)

### R06 — La cola completa pierde pedidos detrás del HUD y entre filas

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** 1536×2048; los 11 niveles con cola llena, especialmente pedidos combinados.
- **Observado:** La primera fila trasera queda debajo de la barra superior y las burbujas de filas contiguas se superponen. Se probó un estado real de renderer con 21 clientes y pedidos combinados de1–4 unidades.
- **Esperado:** Cada pedido pendiente y su cantidad visible sin invadir el HUD ni otro pedido.
- **Responsable:** StreetView.DrawWaitingCrowd/DrawCustomer (1470–1597), OrderBubbleLayoutBounds (1616–1619); StreetSceneLayout.CustomerOffset (37–41); StreetSimulation.QueueRowSpacing (280).
- **Causa raíz / certeza:** El mostrador se obtiene por cover del fondo, mientras la fila usa offsets y separación56×v. Las burbujas conservan altura; con dos líneas miden74 unidades frente a paso42 en tablet. No se reserva una zona superior para las tres filas y el HUD físico.
- **Solución propuesta:** Reservar bandas para HUD/cola/mostrador y adaptar la presentación de las burbujas o la separación visual de filas. Conservar cantidad de clientes, pedidos y lógica.
- **Riesgo de regresión:** Alto: mover solo clientes o solo burbujas puede desalinear barras, recepción y clipping del mostrador. **Complejidad:** Medio–alto.
- **Original completo:** [abrir captura](responsive-audit-images/1536x2048/04-playing.png).

![R06 copia anotada de evidencia real](responsive-audit-images/annotated/R06.png)

### R07 — Dos sistemas de entrada con hitboxes verticales distintos

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** Teléfonos altos y tablet; menú, selector, Ready y derrota.
- **Observado:** 72 probes de solo lectura confirman la discrepancia. En360×800 un punto10% debajo del botón visual sigue devolviendo su acción. En tablet un punto al90% de la altura visible de Jugar devuelve0. No se dispararon acciones ni se guardó progreso.
- **Esperado:** Mismo rectángulo final para representación e interacción.
- **Responsable:** StreetView.ScreenToLayoutPoint (389–395), LayoutRect (397), HitAction (413–438), CatalogUpgradeTouchBounds (139–143), DrawStandardButton (1375–1399).
- **Causa raíz / certeza:** VisualY=[y×v,y×v+h]; HitAction usa[y×v,(y+h)×v]. InversaY divide también la altura que el dibujo conserva. Upgrade/victoria compensan; varias otras ramas no. GUI.Button usa el rect visual correcto, por lo que el fallo táctil final depende de qué ruta de eventos se utilice; eso no se probó en hardware.
- **Solución propuesta:** Centralizar conversión y bounds finales; probar extremos y zonas entre controles para touch/mouse sin tocar progresión. Evitar arreglar solo centros de botón.
- **Riesgo de regresión:** Alto: cambios de coordenadas pueden romper controles hoy correctos o generar doble activación. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/360x800/00-menu.png).

![R07 copia anotada de evidencia real](responsive-audit-images/annotated/R07.png)

### R08 — El HUD ignora la Safe Area de notch/punch-hole

- **Gravedad:** ALTA. **Pantallas/niveles/resoluciones:** Perfiles Simulator1170×2532,1440×3088,1200×2640; juego/HUD de todos los niveles.
- **Observado:** La barra sigue en el borde físicoY0, aunque el área segura del perfil comienza por debajo. Punch-hole center declara x685..755,y superior0..89; ese rectángulo intersecta el primer contador de cuotas. iOS reserva141px arriba. La captura no incorpora la silueta física de hardware: el rectángulo anotado proviene del perfil del simulador.
- **Esperado:** Fondos full-bleed y datos importantes dentro del área segura, sin perder capacidad de cuotas.
- **Responsable:** StreetView.DrawCounters (1003–1032), CutoutHudGap (línea95 aprox.), OnGUI (526–532); ProjectSettings.asset androidRenderOutsideSafeArea.
- **Causa raíz / certeza:** DrawCounters reemplaza la matriz segura por escala de pantalla completa y fuerza layoutVerticalScale1. La constante y textura variante de cutout existen, pero esta ruta dibuja hudBarTexture sin consumirlas. Se confirmó la geometría con SafeArea efectiva de Device Simulator.
- **Solución propuesta:** Derivar un rect de HUD seguro compartido y dibujar decoración de barra aparte; validar siete cuotas y reloj en los recortes, manteniendo el fondo hasta el borde.
- **Riesgo de regresión:** Alto: desplazar HUD altera el inicio útil del mural y el espacio de la cola; debe corregirse como sistema. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/devices/android-punch-center-playing.png).

![R08 copia anotada de evidencia real](responsive-audit-images/annotated/R08.png)

### R09 — Dos pasadas full-screen/safe-area duplican decoración

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** Device Simulator con insets; especialmente iOS1170×2532; juego/Ready.
- **Observado:** Aparecen dos cuerdas/filas de banderines al pie cuando existe inset inferior. El mural también se dibuja con dos composiciones verticales, amplificando la banda de color superior.
- **Esperado:** Una sola composición de mural y banderines, aunque el suelo/decoración cubra los insets.
- **Responsable:** StreetView.OnGUI (531–554), DrawGameplayScreenFill (864–878), DrawBackdropLayers (895–909), DrawClubPennants (954–961).
- **Causa raíz / certeza:** Primero dibuja todas las capas usando pantalla física; luego vuelve a dibujarlas con viewport seguro. Los overlays transparentes de distinta altura/origen no se borran entre sí. En iOS el viewport deja102px debajo y141 arriba; las posiciones de ambas filas difieren.
- **Solución propuesta:** Separar fondo full-bleed de elementos de escena que deben componerse una sola vez; no ejecutar el mismo stack completo en dos matrices.
- **Riesgo de regresión:** Medio: puede descubrir áreas sin pintar si se elimina una pasada sin sustituir la cobertura de insets. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/devices/ios-notch-playing.png).

![R09 copia anotada de evidencia real](responsive-audit-images/annotated/R09.png)

### R10 — Separaciones de cocina cambian con el aspecto

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** Todas las relaciones fuera de16:9; los 11 niveles.
- **Observado:** Las mesas/parrillas se acercan mucho en tablet y se separan en teléfonos altos. La geometría convertida de sus bounds se intersecta; no se afirma que toda la intersección esté ocupada por píxeles opacos del sprite.
- **Esperado:** Dimensiones no deformadas, separación aprobada y relación estable con el frame inferior.
- **Responsable:** StreetKitchenRenderer.SetStationTransform (564–568), SetItemTransform (571–576); StreetKitchenLayout (9–18); StreetSceneLayout.BackgroundBounds/SourceY (15–31).
- **Causa raíz / certeza:** La estación escala solo su topY y mantiene tamaño. Gap=(TableHeight+4)×v−TableHeight, TableHeight69,6316. Da4 a 16:9,22,41 en 20:9 y−14,41 en4:3 (intersección41px a 1536). El borde del fondo usa cover/centrado, un criterio distinto. El margen nominal de5 no demuestra5 píxeles de separación visible en todos los dispositivos.
- **Solución propuesta:** Anclar la fila desde el frame final, calculando hacia arriba con alturas reales y gaps constantes; usar la misma transformación para props, comida, trabajadores y rutas visuales.
- **Riesgo de regresión:** Alto para implementación: mover únicamente sprites desacopla pickups, manos y obstáculos. **Complejidad:** Medio–alto.
- **Original completo:** [abrir captura](responsive-audit-images/1536x2048/level-09.png).

![R10 copia anotada de evidencia real](responsive-audit-images/annotated/R10.png)

### R11 — Texto denso y controles secundarios demasiado pequeños

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** 320×568,360×640,360×800; HUD, victoria7productos, selector y CANCHAS de Ready.
- **Observado:** El resumen de siete objetivos aparece en dos líneas diminutas junto al icono de chori del arte. Quotas y etiquetas secundarias pierden lectura en pequeños viewports. CANCHAS mide35 unidades de altura:20,7px a320 de ancho; su caption es aún menor.
- **Esperado:** Resumen legible sin competir con ilustración y controles secundarios accesibles.
- **Responsable:** StreetView.FitVictoryFont (2251–2262), FormatQuotaSummary/ResultPanel (2280–2341), ReadyLevelSelector (164), DrawQuotaChip (1039–1064), DrawLevelSelectCard.
- **Causa raíz / certeza:** Escala general por ancho 540. FitVictoryFont puede llegar al mínimo 10, equivalente a5,9px en320. HUD usa tamaños pequeños dentro de cuatro columnas y dos filas. No hay un piso de área táctil dependiente del tamaño/densidad de dispositivo.
- **Solución propuesta:** Reorganizar resumen en filas/iconos legibles y separar el icono baked del texto. Establecer mínimo de legibilidad y área de interacción para controles secundarios, evitando aumentar todo el HUD a la vez.
- **Riesgo de regresión:** Medio: un aumento aislado de fonts puede desbordar cuotas, nombres largos o popup. DPI/tamaño físico y pruebas de dedo quedan pendientes; los px de captura no son dp. **Complejidad:** Medio.
- **Original completo:** [abrir captura](responsive-audit-images/360x800/level-11-victory.png).

![R11 copia anotada de evidencia real](responsive-audit-images/annotated/R11.png)

### R12 — El panel de derrota se superpone a los contadores

- **Gravedad:** MEDIA. **Pantallas/niveles/resoluciones:** Las 12 resoluciones y los 11 niveles; GameOver/trifulca.
- **Observado:** El fondo oscuro y “No completaste todas las metas” pisan la zona baja de la barra y sus cuotas, especialmente en tablet. El mensaje se ve, pero la combinación de dos capas de información queda desalineada.
- **Esperado:** Resultado de derrota separado del HUD, o HUD reemplazado/ocultado deliberadamente.
- **Responsable:** StreetView.OnGUI (547–550), DrawRiotResult (834–843), DrawCounters (1003–1032).
- **Causa raíz / certeza:** Dibuja el HUD físico de68 unidades y luego el panel desde 44×v y texto desde 48×v. A v0,75, el panel empieza33 y el texto36; a v 1,25 empiezan55/60, todavía dentro del HUD68. No es un bug de sprite ni de club.
- **Solución propuesta:** Posicionar el resultado debajo del HUD seguro o definir una pantalla de resultado que reemplace la barra; mantener intactos la trifulca y el botón de retorno.
- **Riesgo de regresión:** Bajo–medio: principalmente presentación, con cuidado de mantener el touch de VOLVER. **Complejidad:** Bajo.
- **Original completo:** [abrir captura](responsive-audit-images/1536x2048/06-defeat.png).

![R12 copia anotada de evidencia real](responsive-audit-images/annotated/R12.png)

### Fuentes locales principales

- [StreetView](../Assets/Scripts/UI/StreetView.cs) — IMGUI, fondos, HUD, menús, resultados y entrada.
- [ClubVisualTheme](../Assets/Scripts/UI/ClubVisualTheme.cs) — colores/recursos de cada club, fans y textura de banderines.
- [StreetSceneLayout](../Assets/Scripts/Core/StreetSceneLayout.cs) — cover del fondo y mostrador.
- [StreetKitchenLayout](../Assets/Scripts/Core/StreetKitchenLayout.cs) y [StreetKitchenRenderer](../Assets/Scripts/UI/StreetKitchenRenderer.cs) — estaciones y proyección.
- [Main](../Assets/Scenes/Main.unity) y [PlayerSettings](../ProjectSettings/ProjectSettings.asset) — orientación/cámaras. PrototypeView y GameController están deshabilitados.
- [Spec cocina](../specs/features/modular-kitchen.md) — intención de márgenes4/5; no se actualizó.

**No hay CanvasScaler, RectTransform, LayoutGroup ni anchors uGUI en la ruta activa StreetView.** Las correcciones deben atender a IMGUI y sus conversiones, no a un Canvas inexistente. La cámara principal ortográfica no organiza este HUD; cocina/empleados usan cámaras ortográficas a RenderTextures transparentes. Su altura lógica y aspecto se recalculan, con ancho de target 1080; aumentar resolución física no aumenta automáticamente ese detalle nativo. No se midió rendimiento Android ni se atribuyó blur solo a ese factor.

## F. Causas compartidas y comparaciones

1. **Tres espacios diferentes:** pantalla física para HUD/fill; viewport seguro para UI; canvas lógico 540×altura para cocina. No consumen una única definición de bandas.
2. **Anchor-onlyY:** conservar tamaños y reducir posiciones no es un reflow. Explica compras, selector, margen de estaciones y burbujas en tablets.
3. **Entrada con inversa distinta del dibujo:** R07 no se arregla moviendo botones; requiere bounds finales comunes.
4. **Stack decorativo dibujado dos veces:** full-screen+safe más la decoración horneada producen mezcla/duplicación.
5. **Asset import y layout dependientes:** no basta calcular con PNG. Las dimensiones realmente consumidas por Unity son parte de la causa.

![Mismo juego: pequeño,20:9,FullHD largo y tablet](responsive-audit-images/comparisons/main-side-by-side.png)

![Mismo Vélez: fit y vacío cambian por aspecto](responsive-audit-images/comparisons/mural-side-by-side.png)

Comparativas completas de las 12 resoluciones: [menú](responsive-audit-images/comparisons/matrix-00-menu.png), [selector1](responsive-audit-images/comparisons/matrix-01-selector-page1.png), [selector2](responsive-audit-images/comparisons/matrix-02-selector-page2.png), [Ready](responsive-audit-images/comparisons/matrix-03-ready.png), [juego](responsive-audit-images/comparisons/matrix-04-playing.png), [victoria](responsive-audit-images/comparisons/matrix-05-victory.png), [derrota](responsive-audit-images/comparisons/matrix-06-defeat.png).

### Espacios intencionales / no clasificados como errores

- Franja crema inferior: zona de administración de la composición original; no es una banda blanca de letterboxing.
- Calle/floor libre: necesaria para cola/movimiento. En Ready se ve mayor al ocultar compras de catálogos grandes.
- Portada ScaleAndCrop: recorta laterales para llenar pantalla; el logo independiente conserva aspecto. No equivale a soporte landscape.
- Popup de victoria tapa gameplay intencionalmente; su centrado/escala no se consideró roto.
- Uniformidad de tamaños de estaciones/actores entre clubes es correcta en un mismo viewport; el problema es el margen/aspecto, no el catálogo.
- El informe no propone modificar cantidades, productos, frecuencia de clientes, objetivos ni economía para resolver espacio.

## G. Plan recomendado — no implementado

| Prioridad | Hallazgos | Propuesta y archivos | Riesgo | Esfuerzo |
|---|---|---|---|---|
|1|R04,R05,R06|Layout común por bandas/altura disponible en StreetView y StreetSceneLayout; reflow de compras y selector, reserva de cola/HUD.|Alto|Medio–alto|
|1|R07,R08|Bounds finales y conversión de entrada única; HUD safe separado de decoración. StreetView.|Alto|Medio|
|2|R03|Revisar import settings/overrides y confirmar aspecto en los siete recursos. Sus.meta; no rehacer imágenes primero.|Medio|Bajo–medio|
|2|R02|Recalcular banda de mural a partir de HUD/cola, con política de crop/cover por tipo de composición. StreetView/ClubVisualTheme.|Medio|Medio|
|3|R01,R09|Fondo full-bleed sin volver a dibujar overlays; separar/máscara de banderines raíz. StreetView/ClubPennantRenderer.|Medio|Medio|
|3|R10|Ancla única del bloque de cocina desde frame final; mantener item/worker/proyección coherentes. Layout/Renderer/Projection.|Alto|Medio–alto|
|4|R11|Reflow de resumen, mínimos de lectura y controles secundarios; HUD/selector/resultados.|Medio|Medio|
|4|R12|Resultado de derrota separado del HUD seguro. StreetView.DrawRiotResult.|Bajo–medio|Bajo|

La corrección debería empezar por una geometría centralizada con bandas y rects finales, **no por ifs para cada resolución**. No se recomienda un refactor general: solo funciones de composición/entrada implicadas. Después de cada bloque: repetir únicamente escenarios afectados, luego una comprobación breve en16:9,20:9,4:3 y perfiles con insets.

## H. Resultado esperado

- HUD, objetivos y dinero visibles sin quedar bajo cutouts.
- Mural hasta la banda superior útil sin figuras estiradas ni vacío accidental.
- Una fila decorativa del club, sin superposición root/safe ni asumir que crema es incorrecto.
-21 pedidos legibles y controles de compra completos en todas las relaciones soportadas.
- Mismas posiciones finales para render y hitbox.
- Cocina proporcional con márgenes controlados y retiro/entrega visual coherente.
- Victoria/derrota y selector legibles sin alterar progresión.

## I. Cobertura y limitaciones

**Ejecutado:**12 perfiles solicitados,11 niveles×3 ratios, extremos de UI, states especiales en 2ratios,3perfiles Simulator,72probes de entrada y dimensiones reales de murales.

**Solo inspección de código/configuración:** orden de capas, asociaciones de temas, ruta IMGUI/no Canvas, import settings, orientación, geometría del pipeline y responsabilidades de cada método.

**No verificable/no ejecutado:** teléfono físico; APK; navegación Android visible; Dynamic Island exacta; máscara de notch/esquinas en screenshot; compatibilidad iOSplayer; dp/tamaño físico de toque; gameplay natural de once victorias; persistencia de desbloqueos como prueba funcional; latencia/FPS/memoriaAndroid. No se instalaron paquetes. Device Simulator estaba disponible como módulo integrado aunque no figuraba como paquete en manifest.

Los estados se capturaron después de avanzar simulación; no se produjo un video ni se evaluó continuidad de toda animación. La ausencia nativa en Simulator se documenta como limitación del capturador, no se convierte en fallo de gameplay.

## J. Evidencia de integridad

**Rama:** `codex/street-automation`. **HEAD inicial/final:** `cf4ec2ca634642627f4a2bdff6344d358d9f6489`.

Estado inicial:

```text
## codex/street-automation...origin/codex/street-automation
 M Assets/Scripts/Core/StreetKitchenLayout.cs
 M Assets/Scripts/Core/StreetSimulation.cs
 M Assets/Scripts/UI/StreetView.cs
 M Assets/Scripts/UI/StreetWorkerAnimation.cs
 M Assets/Scripts/UI/StreetWorkerProjection.cs
 M Assets/Tests/EditMode/StreetArtTests.cs
 M Assets/Tests/EditMode/StreetSimulationTests.cs
 M Assets/Tests/EditMode/StreetWorkerAnimationTests.cs
 M Assets/Tests/PlayMode/StreetWorkerProjectionTests.cs
 M specs/features/modular-kitchen.md
 M specs/features/worker-animation.md
?? auditoria-visual-resoluciones-2026-10-09/
```

Estado final:

```text
## codex/street-automation...origin/codex/street-automation
 M Assets/Scripts/Core/StreetKitchenLayout.cs
 M Assets/Scripts/Core/StreetSimulation.cs
 M Assets/Scripts/UI/StreetView.cs
 M Assets/Scripts/UI/StreetWorkerAnimation.cs
 M Assets/Scripts/UI/StreetWorkerProjection.cs
 M Assets/Tests/EditMode/StreetArtTests.cs
 M Assets/Tests/EditMode/StreetSimulationTests.cs
 M Assets/Tests/EditMode/StreetWorkerAnimationTests.cs
 M Assets/Tests/PlayMode/StreetWorkerProjectionTests.cs
 M specs/features/modular-kitchen.md
 M specs/features/worker-animation.md
?? auditoria-visual-resoluciones-2026-10-09/
?? docs/
```

El SHA256 del diff tracked inicial/final es idéntico: `40e7c1bb2b4a109560234d45fdeaaadbfd445535a0617711f2cb0d10ae541191`. **Resultado: True.** Los archivos de juego modificados ya estaban así al comenzar; no se descartaron ni reescribieron.

Únicas escrituras nuevas del checkout: `docs/responsive-audit.md` y `docs/responsive-audit-images/`. La carpeta `auditoria-visual-resoluciones-2026-10-09/` era preexistente y se preservó. No se guardaron escenas, no se cambió SDD, no hubo commit/push/APK. Editor terminó fuera de Play, Main sin dirty. PlayerPrefs del progreso permaneció idéntico; perfil custom volvió a1080×1920/índice 19.

[Git inicial](responsive-audit-images/git-initial.json) · [Git final](responsive-audit-images/git-final.json) · [Restauración Editor](responsive-audit-images/editor-integrity.json)

## Key Learnings:

1. Las dimensiones importadas, no solo el PNG fuente, determinan el fit real del mural.
2. Escalar anclasY sin alturas necesita reflow y una inversa de input consistente.
3. SafeArea y decoración full-bleed deben compartir límites sin duplicar el stack de overlays.
