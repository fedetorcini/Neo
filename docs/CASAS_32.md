# Casas de 32 × 32

Están en la paleta existente **05 Objetos**, por encima de los puentes:

| Casa | Selección en la paleta | Tamaño |
| --- | --- | --- |
| Tejas rojas, revocada y entramada | X=0..2, Y=4..7 | 3 × 4 casillas, PNG 96 × 128 |
| Cabaña del anciano, madera y piedra | X=6..10, Y=4..8 | 5 × 5 casillas, PNG 160 × 160 |

Seleccionar el rectángulo completo de cada casa en Tile Palette para pintarla de una vez. Cada casilla es un sprite de **32 × 32 píxeles, 32 PPU**, con pivote central y transformación identidad. El Grid de la paleta conserva su celda de 1 × 1 y sus 45 entradas anteriores; se agregaron 37 piezas de vivienda.

La casa roja reutiliza los 12 Tiles originales `Pallete1_8..10`, `16..18`, `24..26` y `32..34`, conservando sus GUID. Estos Tiles ahora apuntan al arte nuevo: las viviendas pintadas con ellos se actualizan sin cambiar sus casillas. No se modificó el atlas compartido `Pallete1.png`, los comercios ni el gimnasio. La cabaña tiene 25 Tiles nuevos en `Assets/_Project/Tiles/Objects/Houses32`.

## Arte y colocación

- `Assets/_Project/Art/Environment/Buildings32/CasaTejas.png`
- `Assets/_Project/Art/Environment/Buildings32/CabanaAnciano.png`

Ambas imágenes tienen transparencia real, filtro Point, sin mipmaps ni compresión. Se normalizaron a la resolución nativa solicitada con muestreo nearest, sin repintar con código. El corte lo realiza el Sprite Editor Data Provider de Unity con comprobación de capacidades e identificadores estables.

Estas piezas son arte estático: no crean una puerta interactiva ni un interior. Pintar la base y el techo en las capas visuales correspondientes del mapa; la parte que deba tapar al personaje va en Foreground. Añadir la huella que bloquee el paso en **Colliders**, dejando el acceso al porche según el diseño de la entrada. Los Tiles de arte no generan física.

## Validación y recuperación

Se comprobaron en Unity 45 condiciones: dimensiones, 37 recortes, PPU, escala, referencias, ausencia de física en el arte, transformaciones y estructura de paleta. La imagen `validation/houses32/palette-houses.png` es un render de las piezas reales de la paleta ensambladas, no de los PNG originales.

Las casillas, referencias y transformaciones de las Tilemaps vivas se compararon antes y después: sin cambios durante la importación. No se guardó la escena del mapa. Los originales de la paleta, de los 12 Tiles actualizados y sus metas están en `Backups/Houses32-20261029`. Las imágenes originales generadas y la ficha de normalización están en `ArtSources/Houses32-20261029`.

## Generación

Herramienta: **ImageGen integrado**, fondo transparente. Referencias de estilo: el árbol aprobado `Assets/_Project/Art/Visual32/Tree.png` y la vivienda de la esquina superior izquierda del atlas original `Assets/_Project/Art/Environment/Shared/Pallete1.png`.

Prompt de casa roja: Production Unity top-down handheld JRPG sprite. Redesign the original small red-roof dwelling as one complete cottage, logical footprint 96×128, 3 columns by 4 rows of 32×32. Warm muted terracotta tiles, cap ridge, aged timber grain, cream plaster, stone foundation, centered wooden door and cool blue windows. Restrained moss, upper-left light, finely shaded hard pixel clusters matching the forest tree reference. Straight frontal top-down perspective without sideways rotation. Full silhouette on genuine transparency; no scenery, text, labels, grid or multiple variants.

Prompt de cabaña: One charming modest elderly forest-dweller's cabin in a secluded wooded cove. Logical 160×160 footprint, 5×5 tiles of 32×32. Dark olive mossy wooden shingles, warm weathered timber walls, irregular stone foundation, chimney on the left roof slope, brass lantern, centered wooden door, two amber windows, small porch and steps. Restrained ivy, upper-left light, crisp pixel clusters matching approved forest art, frontal handheld JRPG top-down perspective. Genuine transparency; no ground, scenery, characters, text, grid or other buildings.
