# Bordes orgánicos del sendero y la laguna

Se añaden pequeñas irregularidades y entradas de pasto en una franja de hasta dos píxeles alrededor de los contornos existentes. El grano se agrupa en pequeñas manchas, se mantiene fijo en todos los fotogramas y respeta las uniones entre celdas. Las esquinas y conexiones siguen utilizando los 47 estados existentes.

En la laguna, el borde de tierra utiliza tonos marrones y oliva más suaves en lugar de una línea oscura uniforme. El patrón interior de agua, sus fases y sus ocho fotogramas se conservan. La textura interior del sendero también se conserva.

La preparación se comparte mediante NeoOrganicTileEdges, utilizada por NeoPathRuleCleanup y NeoPalettePondRepair. Se conserva la identidad de los 423 sprites existentes. No se repinta ni se guarda la escena.

Validación: 256 configuraciones para cada tile, 128 conexiones con escaleras, y 65536 muestras de borde compartido por cada familia. La comparación contra el respaldo registra 31543 cambios, todos limitados al contorno y su orilla, y verifica 325640 píxeles interiores/de fondo idénticos en los sprites y fotogramas. El ancho máximo verificado incluye el píxel del reborde de tierra. Se mantienen las referencias y la configuración de colisiones.

Evidencia: docs/design/environment32/path-pond-organic-edges.png. Informes: docs/validation/organic-edges-interiors.txt, path-cleanup-result.txt y pond-shore-seams.txt. Respaldo: docs/validation/organic-edges-backup.txt.
