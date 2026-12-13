# Corrección de paleta y laguna

## Arena y roca

Se actualizan 51 sprites de Pallete1 que conservaban la arena original, incluyendo variantes de la paleta que todavía no estaban pintadas en el mapa. Se completan además las 11 variantes de PathExtras y PathNarrow con el mismo material nativo de 32 píxeles y las máscaras de borde originales.

Las dos rocas son conjuntos completos de 3×3 piezas. La primera usa 104/105/106, 112/113/114 y 120/121/122. La segunda usa 107/108/109, 115/116/117 y 123/124/125. Ambas conservan sus paredes izquierda y derecha; la segunda usa suelo de piedra opaco en el fondo exterior, sin pasto. Se mantienen los assets y sus referencias.

## Laguna

Pond.asset mantiene su GUID y su clase RuleTile. Sus ocho reglas estáticas se sustituyen por 47 estados de conexión con ocho fotogramas sincronizados a 4 FPS. Las condiciones de los diagonales solo se exigen cuando ambos vecinos cardinales existen. Los sprites se dibujan en orientación fija para evitar ondas giradas y uniones reflejadas.

La geometría se compone con las máscaras de orilla existentes y la curva exterior original de Pallete1_200. La región azul exterior de esa curva se distingue del agua interior mediante el borde de tierra. El agua y el pasto proceden de Terrain.png. Los fotogramas se guardan en Pond32Frames.asset; el horneado conserva sus identificadores al repetirse.

## Comprobaciones

- Las 256 combinaciones de vecinos producen el estado de orilla esperado, ocho fotogramas, matriz identidad y sprites de 32 píxeles a 32 PPU.
- Los ocho fotogramas de agua abierta son distintos. Terrain tiene animationFrameRate=1 y las reglas una velocidad fija de 4.
- Comparando temporalmente con las reglas anteriores, la distribución y los 1825 identificadores y tamaños físicos originales se mantienen. Las matrices visuales del Pond cambian deliberadamente para eliminar los giros de las ondas.
- Se revisan las imágenes de la laguna, la paleta de arena y las dos rocas. No se realiza una prueba completa de gameplay ni una build Windows en esta corrección.
- No se guardó la escena; sus cambios pendientes siguen pendientes. El respaldo está indicado en docs/validation/palette-pond-repair-baseline.txt.

Herramienta de preparación: Assets/Editor/NeoPalettePondRepair.cs. Evidencias en docs/design/environment32: pond-repaired-final.png, pond-animation-atlas.png, palette-sand-after.png y boulder-grass-and-overlay.png.
