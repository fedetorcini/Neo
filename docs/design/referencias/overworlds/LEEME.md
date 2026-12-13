# Plantillas de overworld para criaturas

**Excepción vigente — Farolín:** el 28 de octubre de 2026 el autor pidió volver
a su diseño anterior. Se restauraron su PNG, importación de doce poses y las
transformaciones visuales anteriores de Haunter y Partner. `calcar.py all` y el
importador por lotes lo excluyen para no pisar esta decisión. Los otros veinte
diseños mantienen las reglas nuevas. La validación de la restauración está en
`docs/validation/creature-tracing/farolin-restored.json` (24 clips, 108 claves).
El informe de reconstrucción de 21 hojas de abajo describe la primera entrega,
anterior a esta excepción.

Las criaturas de Neo se dibujan **calcando el esqueleto** de un overworld de HGSS/Platino: se toma una plantilla con poses, proporciones y animación que funcionan, y se pinta encima una criatura distinta.

Las hojas son rips de Dragoon (TSR). Solo sirven de referencia y viven fuera de `Assets/`, así que nunca entran en el build.

## Archivos

| Archivo | Qué es |
| --- | --- |
| `kanto.png`, `johto.png`, `sinnoh.png` | Hojas originales. |
| `catalogo_K.png`, `catalogo_J.png`, `catalogo_S.png` | Cada criatura de frente, con su id debajo (`K-08-14` = Kanto, fila 8, columna 14). |
| `cortes/<id>.png` | Una celda recortada con fondo transparente. |
| `cortes/catalog.json` | Ids, posición y dirección de cada cuadro. |

Cada celda mide 64 × 128 y tiene cuadros de 32 × 32:

| | Columna izquierda | Columna derecha |
| --- | --- | --- |
| Filas 0–1 | arriba (espalda), paso 1 y 2 | izquierda, paso 1 y 2 |
| Filas 2–3 | abajo (frente), paso 1 y 2 | derecha, paso 1 y 2 |

Los legendarios grandes usan cuadros de 64 × 64 (`directions: null` en el catálogo).

## Cómo calcar una criatura

1. Buscar en `catalogo_*.png` una plantilla con el cuerpo que se quiere: cuadrúpedo, bípedo, volador, etc.
2. En `tools/Art/Plantillas/creature_designs.py`, agregar un diseño en `DESIGNS` (Albor y Umbor conservan sus reglas específicas en `calcar.py`) con estos datos:
   - `template`: el id de la plantilla.
   - `roles`: qué parte es cada color de la plantilla (borde, línea, pelo, sombra, crema...).
   - `palette`: el color nuevo de cada parte.
   - `aura` y `mark`: los dos colores del aura y los píxeles de la marca de la frente.
3. Si un mismo color de la plantilla tiene que convertirse en dos partes, agregar una regla de región. Por ejemplo, en Eevee el crema es el cuello de frente pero la cola de espalda y de costado.
4. Ver una vista previa sin tocar el proyecto:
   `python tools/Art/Plantillas/calcar.py Albor --preview salida.png`
5. Generar la hoja en `Assets/_Project/Art/Characters/Creatures/<Nombre>.png`:
   `python tools/Art/Plantillas/calcar.py Albor`

La hoja sale en el formato de Neo: 10 × 3 cuadros de 32 px, con las filas Frente, Espalda y Costado. Las columnas son:

| Columnas | Cuadro |
| --- | --- |
| 0 | quieto |
| 1 y 6 | respiración |
| 2–5 | caminata |
| 7 | embestida |
| 8–9 | aura |

Los pies quedan en la fila 30.

## Catálogo reconstruido — 28 de octubre de 2026

Las **21 hojas existentes** están reconstruidas con este método. Las ideas del
catálogo de 150 que todavía no tienen hoja no forman parte de esta reconstrucción.
Cada hoja fuente contiene 30 cuadros de 32 × 32, sin resampling del cuerpo.
Se conserva el esqueleto y la alternancia de pasos de la plantilla; las paletas
anatómicas y pequeños dibujos de hojas, puños, branquias, fuego y marcas definen
las especies de Neo. Se filtran las anotaciones aisladas de los rips antes de
dibujar: la marca celeste de Pikachu, el separador de Dratini y la marca de Suicune.

| Criatura | Plantilla |
| --- | --- |
| Albor, Umbor | K-08-14 |
| Brispa | K-01-00 |
| Brotito | J-00-00 |
| Ramolo | J-00-01 |
| Robledón | S-00-02 |
| Pedrugo | K-04-07 |
| Granugo | K-04-08 |
| Montarazo | K-04-09 |
| Gotín | J-03-00 |
| Caudalón | J-04-01 |
| Chispín | K-02-08 |
| Fogaral | K-02-09 |
| Pluvi | S-00-09 |
| Cumbreal | S-01-00 |
| Lumin | K-01-10 |
| Centellux | S-04-04 |
| Junquin | K-03-10 |
| Caucel | K-09-13 |
| Farolín | K-06-05 |
| Sauceano | J-11-10 |

Regenerar todas: `python tools/Art/Plantillas/calcar.py all`.
Para revisar antes de reemplazar, usar `all --preview Temp/CreatureRebuild/sheets`.
`review_creatures.py` comprueba los 630 cuadros y produce catálogo estático,
caminata y acción en `docs/validation/creature-tracing/`.

La migración de importación está en `snapshot_creatures.cs`,
`import_creatures.cs` y `validate_creatures.cs`, ejecutables por Unity Pipeline
con `script eval_file`. Orden inicial: snapshot, generar previews en esa carpeta,
importar, validar. La instantánea y el respaldo previo permiten verificar los
GUID/fileID y el apoyo de los prefabs. Para retoques posteriores de los mismos
cuadros basta regenerar las imágenes; no hace falta reconstruir los controladores.

Todas las texturas usan 32 PPU, Point, sin compresión ni mipmaps. Se conservaron
576 identidades de sprite y 198 clips con sus 854 claves. Caucel, Farolín y
Junquin conservan sus doce nombres de sprite históricos: sus rectángulos apuntan
a las columnas 0, 2, 4 y 7 de cada fila de la nueva hoja de treinta cuadros.
Los otros dieciocho importan los treinta cuadros completos. Esta compatibilidad
evita cambiar los clips históricos o sus tiempos.

Los 23 objetos visuales de los prefabs afectados usan escala 3, preservando su
altura de apoyo anterior. No se cambiaron ocupación, colisiones, especies,
escenas, clips, controladores ni el estado de Play. Los overrides de escala o
posición guardados en instancias de escenas no se sobrescriben; pueden prevalecer
sobre los valores del prefab. La prueba de animación se hace en una escena de
preview independiente y no reemplaza una revisión del recorrido en juego.

Las herramientas históricas `NeoCreatureArt.Import` y el reimportador de
`NeoCreatureTemplates` todavía describen los lienzos anteriores: no utilizarlas
para volver a cortar estas hojas. Para esta familia se usa la migración indicada
arriba, que conserva los identificadores y las correspondencias de poses.

## Tamaño

Las plantillas miden unos 16 px de alto. En el juego, el `Render` de la criatura usa escala 3, así que ocupa unos 48 px de pantalla.

## Volver a cortar

Si llegan hojas nuevas, copiarlas acá, sumarlas en `SHEETS` dentro de `tools/Art/Plantillas/slice_overworlds.py` y correr:

`python tools/Art/Plantillas/slice_overworlds.py`
