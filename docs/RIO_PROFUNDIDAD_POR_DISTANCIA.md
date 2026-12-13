# Profundidad del río por distancia a la orilla

Este criterio reemplaza la mezcla del agua con el terreno de abajo. El río utiliza únicamente su máscara de tiles de agua: no consulta texturas, colores ni Tilemaps de suelo para dibujar sus bandas.

Se reutiliza la misma convención de distancia y los mismos tipos de cuadrantes de `NeoShoreTile`, el sistema de las lagunas:

| Banda | Posición | Brillo |
|---|---|---|
| 0 | Agua pegada al borde, incluidas diagonales | 100% |
| 1 | Un tile más hacia adentro | 78% |
| 2 | Centro con dos o más tiles hasta la orilla | 56% |

Un río de dos tiles de ancho se mantiene claro. Con cuatro tiles aparece la segunda banda. En sectores más anchos aparece el centro profundo. Las uniones entre bandas usan esquinas interiores y exteriores, en vez de superponer pasto, tierra o arena dentro del agua.

La altura N0–N3 ya no oscurece el agua. Solo conserva la desaceleración anterior de la corriente: 3.5, 5.5, 8 y 10 FPS respectivamente. Todas las bandas de un mismo tramo comparten esa fase. La espuma se compone sobre agua opaca; el suelo no se mezcla a través de ella. Las pequeñas transparencias del contorno sirven únicamente para recortar la silueta de la orilla.

## Uso

Los tiles existentes reciben el cambio mediante su configuración compartida. No hay que repintar el bosque, elegir un suelo para el río ni modificar colisiones.

- [Configuración](../Assets/_Project/Tiles/Water/Waterfalls32/OrillasYReposo.asset): `depthBrightness` controla borde/segunda banda/centro; `bandTransitionWidth` controla el ancho de las uniones. Las referencias antiguas a suelos permanecen ocultas por compatibilidad y no se usan para renderizar.
- **Neo > Cascadas 32 > Profundidad por distancia a la orilla** guarda la configuración y crea la muestra si todavía no existe, sin sobrescribirla.
- [Muestra](../Assets/_Project/Scenes/Reference/Rio32_ProfundidadPorDistancia.unity): cauces de 2, 4 y 8 tiles. La fila superior usa N3 y la inferior N0, con idéntico tono a igual distancia del borde. Se conserva un entrante en el cauce ancho.
- [Captura](validation/river-depth-bands/frame-00.png).

## Comprobaciones

[Validación](validation/river-depth-bands/validation.txt): 222 celdas coinciden con las bandas calculadas por la clase de las lagunas; cambiar todo el suelo de la muestra no altera ningún píxel de sus sprites de agua. Los 111 pares N0/N3 tienen el mismo dibujo a igual distancia. Se comprobaron las tres luminosidades y la opacidad de la espuma.

La regresión de cascadas conserva sus doce formas, ocho giros automáticos y secuencias completas. Los bloqueos siguen en `Colliders`. El prototipo anterior y sus recursos se conservan; el código de mezcla con el suelo se retiró del renderizador.

Respaldo de la configuración y del cálculo anterior: `Backups/RiverDepthBands-20261027`.
