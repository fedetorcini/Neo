# Neo · Taller de personajes

Las 36 fichas de `cast.js` se ordenan por capítulo, de a cuatro. El identificador 1 corresponde a Álex y el 36 a Amaro. `personajes.png` y `retratos.png` muestran el elenco de izquierda a derecha y de arriba abajo.

## Cómo dibujar un reemplazo

1. Abrí `plantilla.png` como guía en una capa aparte. Cada lámina mide 1400 × 144 píxeles y tiene 35 columnas y 3 filas. Cada cuadro mide 40 × 48 píxeles.
2. Usá la fila superior para el frente, la segunda para la espalda y la última para el perfil izquierdo. Para mirar a la derecha, reflejá el perfil horizontalmente en el juego.
3. La cruz amarilla marca el apoyo en (20, 46) dentro de cada cuadro, con el origen en la esquina superior izquierda. El punto rojo marca el centro. Las barras superiores indican el avance dentro del ciclo.
4. Ocultá la guía y exportá un PNG RGBA a tamaño real con el nombre del personaje, por ejemplo `01.png`. Usá vecino más próximo para mantener los píxeles nítidos al escalar.
5. Dibujá los cuatro retratos en una única fila de 256 × 64 píxeles. Cada busto ocupa 64 × 64. El orden es neutral, alegría, tristeza y enojo. Exportá como `01-face.png` para Álex, y de la misma manera para los demás.

| Columnas desde cero | Ciclo | Cuadros | Color de guía |
| --- | --- | ---: | --- |
| 0–3 | idle · reposo | 4 | Turquesa |
| 4–7 | walk · caminata | 4 | Azul |
| 8–13 | run · carrera | 6 | Rojo |
| 14–17 | interact · interacción | 4 | Ámbar |
| 18–23 | action · acción con objeto | 6 | Violeta |
| 24–27 | sleep · sueño | 4 | Plata |
| 28–31 | hit · reacción | 4 | Rosa |
| 32–34 | blink · parpadeo | 3 | Verde |

## Cómo editar el dibujo desde el código

El generador `taller.cjs` usa Node.js sin paquetes externos. En la tabla `elenco` podés cambiar los textos y rasgos. La lista de colores está en `pal`. Las funciones `portrait`, `head`, `item` y `sprite` controlan los retratos, las cabezas, los objetos y el movimiento de los cuerpos.

Ejecutá `node taller.cjs` desde esta carpeta para regenerar los PNG y el catálogo. **Guardá una copia de los retoques que hayas hecho directamente en los PNG** porque el generador sobrescribe los archivos de salida.

Con `node taller.cjs --prueba` se verifican las siluetas, la variedad de los fotogramas dentro de cada ciclo y la unicidad de los retratos y las láminas de los personajes. También se generan dos vistas ampliadas de control, `_muestra.png` y `_gestos.png`.
