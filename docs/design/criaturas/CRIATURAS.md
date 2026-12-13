# Criaturas de 32 × 32

Quince criaturas originales en estilo de monstruo de bolsillo: una línea de tres evoluciones, cuatro de dos y cuatro criaturas sin evolución. No repiten los conceptos que ya existen en el proyecto (Lumin, Brispa, Pedrugo, Granugo, Farolin, Junquin y Caucel).

![Catálogo](catalogo.png)

Los sprites están en `sprites/`, uno por criatura, a 32 × 32 con fondo transparente. Se generan con `python tools/Art/Criaturas32.py`: cada criatura está escrita como formas simples, y el script agrega el contorno, la luz arriba a la izquierda y la sombra abajo a la derecha. Para retocar una, se edita su función en ese archivo y se vuelve a ejecutar. Son una sola pose frontal: todavía no tienen caminata, acciones ni las tres direcciones del catálogo de 32 px.

## Línea de tres evoluciones

| # | Nombre | Tipo | Idea | Evoluciona |
|---|---|---|---|---|
| 1 | Brotito | Planta | Bulbo con dos hojas que brota en los claros húmedos. | Nivel 16 |
| 2 | Ramolo | Planta | Le crece una corona de ramas; corre entre los arbustos. | Nivel 34 |
| 3 | Robledón | Planta / Tierra | Guardián lento con una copa de árbol en el lomo; da sombra al bosque. | — |

## Líneas de dos evoluciones

| # | Nombre | Tipo | Idea | Evoluciona |
|---|---|---|---|---|
| 4 | Gotín | Agua | Gota viva que salta de las hojas al río. | Nivel 22 |
| 5 | Caudalón | Agua | Ajolote grande de branquias rosadas que vive en el cauce. | — |
| 6 | Chispín | Fuego | Zorrito con la cola encendida; se esconde en los troncos secos. | Nivel 24 |
| 7 | Fogaral | Fuego | Zorro de melena en llamas; marca su territorio con brasas. | — |
| 8 | Musguito | Tierra | Topo con un gorro de musgo; cava junto a las raíces. | Nivel 20 |
| 9 | Topiedra | Tierra / Roca | Topo con casco de piedra y garras de pico. | — |
| 10 | Pluvi | Volador | Pichón redondo que anuncia la lluvia. | Nivel 25 |
| 11 | Cumbreal | Volador | Ave de cresta dorada que vigila desde las peñas. | — |

## Sin evolución

| # | Nombre | Tipo | Idea |
|---|---|---|---|
| 12 | Hongolo | Veneno | Hongo tímido; suelta esporas si lo pisan. |
| 13 | Nubecín | Hada | Ovejita de nube con cuernos dorados. |
| 14 | Escarabol | Bicho / Acero | Escarabajo de caparazón metálico y cuerno en horquilla. |
| 15 | Animito | Fantasma | Llamita azul que flota sobre las tumbas del bosque. |

Los niveles de evolución son una propuesta inicial y se pueden ajustar al balance del juego.
