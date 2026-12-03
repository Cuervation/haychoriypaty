# Plan: separar la pantalla de juego en bloques

Fecha: 2026-12-02. Estado: **fases 1, 2 y 3 hechas** (fase 1 en `3b05adf`; fases 1 y 2 sin cambio visual, con capturas antes/después comparadas). Fase 3 con las decisiones confirmadas el 2026-12-03: mínimo de calle de dos filas con globos, calle → mural (mínimo 88) → calle bajo su mínimo, banderines enteros o ninguno, Argentinos con banderines. Contrato en `specs/visual-reference.md`.

## Antes de empezar

- Seguir `AGENTS.md`. Sin commit, push, APK ni instalación sin pedido explícito.
- Hay trabajo **sin commitear** del 2026-12-02 que no se debe pisar ni revertir:
  - Vereda en Vélez (ID2) y Racing (ID5), y mural nuevo de Chicago (ID1): `StreetSceneLayout.cs`, `ClubVisualTheme.cs`, `StreetView.Backdrop.cs`, `StreetView.cs`, `StreetArtTests.cs`, `specs/visual-reference.md`, `street-background-chicago-v2.png` y su `.meta`.
  - Conviene que el usuario decida commitearlo antes de este plan, para no mezclar cambios.
- Otros cambios locales (`PC_RPAsset.asset`, `ProjectSettings.asset`, auditorías, DLL) no se commitean. Puede haber otra sesión trabajando en `docs/audits/`.

## Objetivo

Que cada parte de la pantalla sea un bloque con alto propio, y que al cambiar la resolución se adapte en un orden definido en vez de salir de superposiciones.

```text
HUD               barra de monedas y tiempo (los contadores se dibujan sobre el mural)
ZONA DE JUEGO     mural / vereda / calle / mostrador / cocina
PIE               nombre y barrio / botones / banderines
```

## Cómo está hoy

| Tema | Dónde | Hecho |
|---|---|---|
| Proyección del fondo | `Core/StreetSceneLayout.cs` (`BackgroundBounds`, `SourceY`) | Imagen 940×1673 escalada con `max(540/940, alto/1673)` y centrada |
| Calle, mostrador y piso | `UI/StreetView.Backdrop.cs`, `DrawBackdropLayers` | Una sola imagen: `street-background-open-street-v4` |
| Mostrador | `CounterSource = Rect(0, 548, 940, 108)` | `CounterTop(alto)` lo usan hinchada, HUD, disturbios y cocina |
| Mural | `ThemedMuralBand` / `ActiveMuralBand` | Capa aparte |
| Vereda | `FarSidewalkBounds` (24 unidades) | Franja aparte en Vélez, Independiente, Argentinos, Racing, Chicago, Huracán. Ferro y Los Redondos usan la suya (25 px). El resto no se revisó |
| Fin de la cocina | `Core/StreetKitchenLayout.cs` | 665 (tradicional) o 735 (cocineros activos) sobre 960 |
| Pie | `UI/StreetView.cs`, `BuildResponsiveFooterLayoutCore` | Hasta 3 botones: 1 fila; 4 o más: 2 filas |
| Banderines | misma función | Solo IDs 0–4 y Huracán (11). Se achican o desaparecen si no hay lugar |
| Tower Defense | `TowerDefense/TowerDefenseResponsiveLayout.cs` | Disposición propia |

### Problema medido (calculado con las fórmulas, no en pantalla)

Alto de la calle en Chicago, en unidades lógicas (ancho 540):

| Pantalla | Alto lógico | Calle |
|---|---|---|
| 20:9 | 1200 | 182 (15 %) |
| 16:9 | 960 | 133 (14 %) |
| 16:10 | 864 | 85 (10 %) |
| 4:3 | 720 | 13 (2 %) |

Por debajo de 16:9, el fondo se escala por ancho y se recorta arriba y abajo, mientras la cocina se escala por `alto/960`. Dejan de coincidir: en 4:3 el mostrador queda en 194 en vez de 236.

## Decisiones que hay que confirmar con el usuario antes de la fase 3

1. Alto mínimo de la calle (propuesta: el que haga falta para dos filas de hinchada con sus globos; medirlo en la fase 1).
2. Orden de reducción (propuesta: calle hasta su mínimo, después mural, nunca mostrador ni botones).
3. Mínimo del mural sin cortar contenido importante (el cartel de Racing, ver `CoverKeepingRow`).
4. Argentinos (ID12, «Nivel 4» en el selector) no muestra banderines por tener ID mayor que 5: ¿es intencional?

## Fases

### Fase 1 — Un solo lugar para los bloques, sin cambio visual

- Crear en `StreetSceneLayout` una función pura que reciba alto lógico, tipo de cocina y nivel, y devuelva los rectángulos: HUD, mural, vereda, calle, mostrador, cocina y pie.
- Reproducir exactamente los valores actuales.
- Hacer que el fondo, el mural y la vereda lean de ahí.

**Aceptación (obligatoria):**
- Pruebas EditMode nuevas que comparen los rectángulos con los valores actuales en 360×800, 390×844, 610×1356, 1080×1920, 800×1280, 768×1024 y 600×600.
- `StreetArtTests` y demás pruebas de layout sin cambios en sus resultados.
- Capturas antes y después iguales en un nivel tradicional y uno de cocineros activos.

### Fase 2 — Calle y mostrador como partes separadas

- Dibujar el fondo en tres recortes de la misma imagen: calle (estirable), mostrador (proporción fija) y piso de cocina. Sin imágenes nuevas.
- Mantener `CounterTop` como única fuente para hinchada, recorte, disturbios y cocina.
- Revisar también el parche lateral de cocineros activos (`BakedSideTableSource`, `CleanCounterSideSource`) y el Mercado (`sceneryOnly`).

**Aceptación (obligatoria):**
- Sin líneas de corte visibles entre los tres recortes en las resoluciones de la fase 1.
- Con las alturas actuales, la imagen se ve igual que antes.
- Hinchada, trabajadores, estaciones y toques en su lugar.

### Fase 3 — Reglas de adaptación

- Aplicar las decisiones confirmadas: mínimo de calle y orden de reducción.
- Resolver el desfase por debajo de 16:9 para que mostrador y cocina usen la misma escala.

**Aceptación (obligatoria):**
- En todas las resoluciones: calle ≥ mínimo, mostrador entero, botones completos y tocables, mural sin cortar su contenido protegido.
- En 20:9 no cambia nada respecto de hoy.
- Revisión en Game View de los 11 niveles normales; en el teléfono solo si el usuario autoriza APK.

## Fuera de alcance

Tower Defense (disposición propia), economía, tiempos, objetivos, arte nuevo y reubicar los contadores de productos (en tablet tapan el mural: es una mejora aparte).

## Validación y entrega

- Actualizar `specs/visual-reference.md` con el contrato de bloques.
- Por cada fase informar: archivos modificados, pruebas aprobadas, fallidas y no ejecutadas.
- Hacer una fase por vez y pedir el visto bueno antes de la siguiente.
- Al 2026-12-02 había 11 pruebas PlayMode que ya fallaban antes de los cambios de ese día: tomar una línea base antes de empezar.
