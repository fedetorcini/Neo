# Cuaderno de criaturas del Cauce

La [lámina general](catalogo.png) sigue el orden de [IDEAS_150](../../docs/design/criaturas/IDEAS_150.md), de izquierda a derecha en filas de diez. Se ajustó la escala para comparar siluetas. El tamaño en píxeles se conserva en las hojas originales.

## Edición

Usá Node 24. Desde esta carpeta ejecutá `node build.cjs` para regenerar los PNG, la lámina y `creatures.js`. Luego ejecutá `node check.cjs` para verificar la entrega en disco. El generador sobrescribe los PNG. Guardá una copia de los retoques manuales antes de volver a ejecutarlo.

- `catalogue.cjs` lee las 150 entradas del documento de diseño, suma las notas de campo y define los clips. Los números identifican las especies en todo el proyecto.
- `species.cjs` contiene las anatomías, agrupadas por número y por parentesco. Se dibuja del fondo al frente. Cada diseño usa coordenadas locales de −15 a 15 en horizontal, de 0 a 30 en vertical.
- `ink.cjs` contiene las rampas de color, los pinceles, la iluminación y las fases de movimiento. Dibuja directamente sobre la cuadrícula de píxeles.
- `build.cjs` compone las hojas de juego en `sheets` y las referencias de dibujo en `guides`. Los identificadores llevan tres cifras, por ejemplo [039](sheets/039.png) y [su guía](guides/039.png).

## Lectura de una hoja

Cada casilla mide 32 × 32 px. En las especies XS la zona útil mide 24 × 24. El catálogo guarda el ancho y el alto de cada cuadro en `w` y `h`.

Cada una de las 150 especies tiene tres filas de 22 cuadros, con frente, espalda y perfil izquierdo en ese orden. Para el perfil derecho reflejá la tercera fila en horizontal. La tabla y el JSON cuentan desde cero. El visor cuenta desde uno y muestra el orden de reproducción, incluidas las repeticiones.

| Columnas desde cero | Movimiento |
| --- | --- |
| 0–1 | Reposo |
| 2–5 | Caminata |
| 6–9 | Acción |
| 10–13 | Carrera |
| 14–16 | Interacción con vuelta por 15 |
| 17–18 | Sueño |
| 19–20 | Impacto |
| 21 | Ojos cerrados entre dos cuadros de reposo |

Superponé la guía en otra capa para dibujar. El azul marca el frente, el verde la espalda y el naranja el perfil. Las divisiones claras indican casillas, la línea coral indica el apoyo y el punto amarillo señala el centro. Las marcas doradas superiores indican el inicio de cada ciclo. La primera fila incluye una silueta tenue de referencia en esas columnas. Ocultá la guía antes de exportar el arte.

La prueba compara las dimensiones de cada PNG con su ficha, valida el límite XS, comprueba que haya píxeles visibles y distingue las tres vistas de reposo. También verifica que los ocho ciclos usen las 22 columnas y tengan movimiento en cada fila.
