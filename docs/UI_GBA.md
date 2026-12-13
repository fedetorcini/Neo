# UI estilo Game Boy Advance

La interfaz del juego (splash, menú, HUD, diálogos, pausa, opciones, controles, derrota y final) usa un kit propio inspirado en FireRed/LeafGreen. Toma ideas de dos fuentes de la casa:

- **Neo original** (`SampleScene` de 2022): el corazón de la barra de vida (`Art/UI/HealthBar/Heart.png`) vuelve como ícono de PS.
- **Dungeons Pokémon Adventure**: caja de texto blanca con filete lavanda (`Textbox.png`), caja de nombre separada del mensaje, texto que se escribe letra por letra y los marcos de menú de GBA.

Todo el arte es nuevo y dibujado píxel a píxel; no se copió el sheet ripeado de FireRed.

## Piezas

| Archivo | Qué hace |
| --- | --- |
| `tools/Art/generate_gba_ui.py` | Dibuja la fuente bitmap (con tildes, ñ, ¿¡), los marcos 9-slice, cursor ▶, flecha ▼, íconos y la trama de fondo. Sale a `Assets/_Project/Resources/NeoUI`. |
| `Editor/Authoring/NeoGbaUiAuthoring.cs` | Importa esa carpeta como pixel art (Point, sin compresión, bordes 9-slice) y arma `NeoPixelFont.fontsettings` desde el PNG + JSON. Menú **Neo → UI → Reconstruir fuente pixel GBA**. |
| `Scripts/UI/NeoGbaUi.cs` | Helpers runtime: `Frame`, `Label`, `Icon`, `Bar`, paleta de colores. |
| `Scripts/UI/NeoGbaChoice.cs` | Opción de menú con cursor ▶ (teclado, mando y mouse mueven el mismo cursor). |
| `Scripts/UI/NeoGbaMotion.cs` | Rebote de la flecha ▼ y parpadeo de "PULSA UNA TECLA", en tiempo sin escalar. |
| `Scripts/Core/DemoBootstrap.cs` | Arma cada pantalla con esos helpers. |

## Pantallas

| Pantalla | Cuándo aparece |
| --- | --- |
| Splash, menú, opciones, controles, confirmación, derrota, final | Flujo general de `DemoBootstrap`. |
| HUD | En juego: placa del equipo, objetivo, tira de controles y avisos. |
| Contador de Poké Balls | Bajo la placa del equipo mientras tengas una (idea del *Pokeball Counter* de Dungeons). |
| Caja de combate | Bajo el objetivo cuando un Pokémon salvaje o jefe está en combate a menos de 8 casillas. Con 25 % de PS o menos, el salvaje muestra «¡ATRÁPALO CON E!». |
| Diálogo | Caja de 3 líneas con placa de nombre, texto letra por letra y ▼. |
| Pausa | Menú Start a la derecha, con el mapa visible. |
| Equipo | Desde Pausa → EQUIPO. Una tarjeta por miembro con retrato, habilidad, PS y energía; elegir una tarjeta pasa el control a ese miembro. |
| Captura | Al capturar: la Poké Ball cae, se sacude tres veces y aparece la tarjeta «NUEVO COMPAÑERO» antes del diálogo del capítulo. |

## La regla del píxel

El canvas usa 1920×1080 de referencia y **1 píxel de arte = 6 unidades** (`NeoGbaUi.Px`). 1080 / 6 = 180 filas virtuales, así que en 720p, 1080p y 1440p cada píxel del arte cae en un número entero de píxeles de pantalla y nada se ve borroso. Los textos largos (objetivo, avisos, ayudas) usan medio tamaño (`SmallPx = 3`).

- Marcos: `Image.Type.Sliced` con `pixelsPerUnitMultiplier = 1/6`.
- Fuente: Unity escala las fuentes custom por `Text.fontSize / font.fontSize`; con `fontSize` 11 en el asset, `Label` usa `11 × Px`.
- Barras: se achican de a un píxel de arte, como en GBA, y la vida pasa de verde a amarillo (≤ 50 %) y rojo (≤ 20 %).

## Cambiar el arte

1. Editar `tools/Art/generate_gba_ui.py` (los glifos son filas de `#` y `.`).
2. `python tools/Art/generate_gba_ui.py`
3. En Unity: **Neo → UI → Reconstruir fuente pixel GBA** (solo si cambió la fuente).
