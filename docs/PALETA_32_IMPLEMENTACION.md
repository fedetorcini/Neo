# Paleta del bosque: reemplazo de arte a 32 píxeles

## Alcance final

Se siguió la corrección del autor: **solo los 45 tiles utilizados de `Assets/Pallete` y sus texturas compartidas**. No se aplicaron los borradores de agua. Río, cascadas, orillas, flores animadas, sus assets y sus generadores permanecen sin cambios.

El inventario inicial completo comprende 65 tiles y 23 texturas. El reemplazo final afecta seis imágenes: `Pallete1.png`, `treeForeground.png`, `RockExtras.png`, `EscaleraHorizontalPerspectiva.png`, `Hanging bridge.png` y `safari zzone part 1.png`, junto con sus importadores. Algunas imágenes viven fuera de Pallete porque los tiles de esa carpeta las referencian.

Los árboles se componen con el dibujo Visual32 existente de 64×96 y el suelo con su muestra nativa de pasto de 32×32. Las demás piezas seleccionadas utilizan el redibujado generado con **imagegen integrado**, conservando sus posiciones en el atlas. Las piezas ajenas al alcance dentro de las hojas compartidas solo se ampliaron técnicamente al doble para conservar su apariencia y correspondencia.

El puente recibió un redibujado independiente de su columna de tres piezas para evitar contaminación entre celdas del atlas intermedio. Se eliminó el azul de agua que estaba horneado en esa imagen del puente: ahora su transparencia permite ver el río existente, cuyo arte permanece intacto. [Vista del puente revisado](design/environment32/bridge.png).

## Integridad

- Los mismos assets Tile continúan en la paleta y en las mismas celdas. No se repintó ni se reconstruyó el Grid.
- Los recortes seleccionados pasan de 16×16 a 32×32 y sus importadores de 16 a 32 PPU, conservando el tamaño físico.
- Se mantuvieron GUID, fileID, nombres, pivotes normalizados y dimensiones en el mundo. Bordes y contornos se escalaron con la imagen mediante el Sprite Editor de Unity.
- Filtrado Point, sin mipmaps ni compresión con pérdida. Las hojas conservan todos sus subassets, incluidos los que no aparecen en el bosque.
- Se conservaron la densidad de referencia, el encuadre y el zoom de cámara. El único ajuste de presentación cambia `UpscaleRenderTexture` a `PixelSnapping`: así se renderiza a resolución completa y no se reduce el arte nuevo a 16 píxeles por celda. Es compatible con los recursos de agua y personajes que conservan su densidad original. No se cambió `NeoVisualStandard` ni la importación de personajes.
- La comprobación de distribución incluye referencias de tiles, posiciones, matrices, colores, capas y estados de colisión. La comprobación de referencias cubre 1.825 sprites de las texturas inventariadas.

## Evidencia

- [Antes](design/environment32/before.png) y [después](design/environment32/after.png), capturados en Unity con el mismo encuadre.
- `validation/environment32-inventory.json`: inventario original, recortes e identificadores y ubicación del respaldo.
- `validation/environment32-scope.json`: comparación por hash de archivos originales y actuales; identifica expresamente que río y orillas no cambiaron.
- `validation/environment32-identities.txt`: resultado de la validación de referencias y tamaño físico.
- `validation/environment32-gameplay.json`: 32 comprobaciones del capítulo aprobadas con la paleta nueva.
- `validation/environment32-build.json`: resultado de la build Windows, disponible en `Builds/ForestChapter/Neo.exe`.

El respaldo completo está fuera de Assets, en `Backups/Environment32-20261026-144228`. Incluye imágenes originales, `.meta`, assets dependientes y escena.

Resultado final: las 32 comprobaciones del capítulo se repitieron con el puente corregido y el modo de render final y pasaron. La build Windows terminó con 0 errores y 499 advertencias registradas por Unity; entre ellas hay advertencias de kernels `ConvGeneric`. No se declara una compilación sin advertencias. La valoración manual del estilo y el recorrido completo con teclado y mouse siguen siendo una revisión diferente de estas comprobaciones de integración.

## Herramientas y recuperación

`NeoEnvironment32Audit` inventaría y valida sin reconstruir el mapa. `NeoEnvironment32Art` realiza el empaquetado mecánico del arte y limita la aplicación a los sprites de Pallete. La correspondencia final de los 45 tiles, incluyendo árbol, suelo y puente, está en `design/environment32/asset-map.json`. `palette-layout.json` conserva las posiciones del atlas intermedio.

`tools/Environment32/ImportPalette.cs` es un snippet independiente para `unity command script eval_file`, con comprobaciones obligatorias de capacidad del Sprite Editor. No crea ni elimina identificadores.

Para restaurar las imágenes originales con sus recortes y PPU mediante esa herramienta, ejecutar en Edit con `NeoEnvironment32.Restore=true` y `NeoEnvironment32.Pilot=false` en SessionState. Para volver a aplicar el arte preparado, usar `Restore=false`. El modo `Pilot=true` limita la operación a Pallete1 y treeForeground. La validación se ejecuta al terminar cada importación.

## Prompt de producción y referencias

Se utilizó el modo integrado de imagegen, sin CLI de generación ni API externa adicional. Entrada: `source-terrain.png` como atlas objetivo, `Assets/Visual32/Art/Terrain.png` y `Tree.png` como referencias de estilo. Resultado conservado: `design/environment32/generated-terrain.png`. El empaquetado aplica únicamente las posiciones autorizadas por el alcance final.

Prompt utilizado:

> Precise game sprite atlas REDRAW, not a new scene. Image1 is the EDIT TARGET: a fixed 16-column by 8-row atlas, 128 slots; first 98 slots occupied and remaining blank. Images2 and3 are STYLE references only: the approved more detailed 32-pixel forest pixel art. Redraw ONLY occupied tiles of image1 at native logical32x32 pixels per cell (total logical512x256, may display enlarged to1024x512). EXACT same 16x8 grid geometry with no gutters, no added margins. Preserve EVERY original cell's semantic meaning, edge orientation, silhouette, occupancy, and transparency. Keep cliff tops vs vertical cliff faces vs floor separate exactly where they are; do not extend cliffs into empty cells or turn floor tiles into rocks. Warm earthy faceted rock with carefully shaded cracks, muted olive meadow grass, pale ochre paths, readable grey stairs, bridge boards; color and shape language matching reference2. Add real finer hand drawn pixel clusters and material detail, not blur or simple enlarged blocks. Light upper left, limited harmonious palette, crisp one-pixel details at32px, NO antialiasing, NO gradients or grids or labels. Neighbor-edge patterns must still join. Empty slots must remain genuinely transparent. Do NOT insert trees, flowers, new architecture, objects, or extra detail that crosses cell boundaries. Maintain image1 exact rectangular aspect 2:1 and exact layout. Export transparent PNG.

Prompt adicional del puente, con `source-bridge.png` como objetivo y Tree como referencia de estilo. Resultado: `generated-bridge.png`.

> Precision edit of image1, a SINGLE repeating VERTICAL COLUMN of a top-down wooden bridge game tileset. Keep EXACT image1 proportions 1:3, exact wood occupied area, same vertical deck planks and top/bottom rope rails, no changes of camera or perspective. Redraw as richly shaded crisp32px pixel art, logical32x96 pixels total, one32px wide column with three stacked32x32 cells. Warm brown wood with restrained grain, muted ochre highlight upper-left, dark brown plank seams, detailed rope ties. Must repeat seamlessly to the left and right so several columns form a horizontal bridge. Preserve top rail at roughly20% of column height and bottom rail near85%, same foot baseline. CRITICAL: REMOVE all black and blue background areas, including the navy blue strip along the bottom and blue triangles between ropes: replace ALL of them with REAL alpha transparency, so the unchanged river can show through. Do not draw any water, blue paint, ground, sky, opaque background or new rail posts. No extra margins, no labels, no gridlines, no antialiasing or blur. Image2 is style reference only. This is a game sprite strip, not an illustration of a whole bridge.
