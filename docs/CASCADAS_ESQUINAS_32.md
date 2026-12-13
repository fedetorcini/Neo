> Guía histórica. La edición actual y la paleta simplificada están documentadas en [AGUA_SIMPLIFICADA.md](AGUA_SIMPLIFICADA.md). Las escenas de muestra de esta guía están archivadas fuera de Assets.

# Agua unificada y esquinas de cascada

Se eligió el agua celeste de trazos grandes del río del bosque. Las piezas de agua de 32 px y las transiciones de cascada ahora usan ese mismo material; se retiró el patrón de pequeñas líneas entrecruzadas de esas piezas. No se repintaron celdas del bosque.

La cascada rocosa reutiliza el material del frente de las montañas actuales. Se eliminaron las franjas de otra roca que cortaban sus extremos y se mantiene la orientación de la iluminación en los laterales. Piedra y contorno permanecen fijos; solo se mueve el agua.

## Qué pintar

En **04 Agua y orillas** se añadieron tres grupos a la derecha:

| Grupo | Columnas de la paleta | Piezas |
|---|---|---|
| Exteriores | 30 y 32 | ExteriorNW, ExteriorNE, ExteriorSW, ExteriorSE |
| Interiores | 36 y 38 | InteriorNW, InteriorNE, InteriorSW, InteriorSE |
| Diagonales | 42 y 44 | DiagonalNW, DiagonalNE, DiagonalSW, DiagonalSE |

Cada grupo tiene las orientaciones norte en la fila 3 y las sur en la fila 0. Los nombres completos empiezan por **CascadaRocosa_**. Mantener las piezas en su orientación; no rotar una caída frontal para simular una esquina, porque también giraría su iluminación y corriente.

**Exterior** forma un saliente convexo y conecta dos caras de la caída. **Interior** forma el entrante cóncavo. **Diagonal** da un tramo inclinado de 45 grados. Las etiquetas SE/SW/NE/NW indican hacia qué cuadrante sale el agua, usando norte = arriba del mapa.

`CascadaRocosa_Auto` detecta giros con dos vecinos de cascada adyacentes. Cuando encuentra agua de ambos niveles en las diagonales, distingue el entrante del saliente. Si faltan esos datos o la composición tiene varias alturas ambiguas, elegir la pieza explícita que corresponda. Los tramos diagonales se pintan explícitamente; no se infieren de una línea vertical.

Pintar en el Tilemap del río. Mantener los bloqueos en `Colliders`. La roca completa de 3×3 con arroyos y las otras variantes de cascada siguen disponibles.

## Muestra y validación

- [Escena de esquinas](../Assets/_Project/Scenes/Reference/Cascadas32_Esquinas.unity): fila superior, exteriores; fila media, interiores; fila inferior, diagonales. Incluye uniones con caras rectas.
- [Galería animada](validation/waterfall-corners/esquinas.gif) y [detalle exterior/interior](validation/waterfall-corners/detalle.gif).
- [Comprobaciones](validation/waterfall-corners/validation.txt): doce formas distintas, 16 fotogramas por forma, ocho giros automáticos, ausencia de sprites vacíos y de colisión visual; 900 píxeles de comparación coinciden con el material elegido del río.
- [Prueba de Play](validation/waterfall-corners/playmode.txt): once ciclos, 16 fotogramas observados y caché de las piezas estable en 1 MiB RGBA. No incluye otras texturas, objetos Sprite ni copias CPU.

Los valores anteriores de orientación y las claves de las tres caídas originales se conservan. Las formas nuevas usan bits antes libres de la clave y comparten las secuencias entre celdas equivalentes. El perfil rocosa activa las esquinas automáticas; los perfiles anteriores siguen siendo compatibles.

Respaldo de las hojas, metadatos, perfil y paleta previos a este ajuste: `Backups/WaterfallCorners-20261027`. El cambio de apariencia se propaga por referencias a los tiles ya pintados, conservando su distribución y las colisiones.
