# Agua y cascadas: edición simplificada

La versión actual usa seis bases compartidas de **32×32** en `Assets/_Project/Art/Environment/Water/Bases32`. No hay que editar una tira con todos los estados de cada tile.

| Imagen | Qué cambia |
|---|---|
| `Agua.png` | Superficie del río, agua profunda y entrada de las cascadas |
| `AguaBaja.png` | Agua baja y lecho visible |
| `Cortina.png` | Caída de agua de la cascada común |
| `Espuma.png` | Espuma entrante, borde superior e impacto inferior |
| `Orilla.png` | Bordes de agua sin el perfil de profundidad |
| `Pared.png` | Extremos rocosos de la cascada común |

El recurso `Assets/_Project/Tiles/Water/Waterfalls32/MaterialesAgua.asset` conecta estas seis imágenes a ambos perfiles. Cada imagen usa 32 PPU, Point, Read/Write, sin mipmaps ni compresión. Guardar el PNG y volver a Unity actualiza los dos perfiles y la paleta automáticamente. También está disponible **Neo > Agua > Refrescar agua y cascadas**.

La cascada rocosa mantiene `Waterfalls32/CascadaRocosa32.png`: 16 fotogramas con piedra fija y agua animada. Las rocas completas conservan sus nueve piezas y `RocaCascada32.png`; no se debe eliminar una pieza porque el mapa solo use parte de esa roca. Estos conjuntos no usan el desplazamiento de la cortina común.

## Pintar

En **04 Agua y orillas**, la fila superior contiene agua por nivel. Debajo están las dos cascadas automáticas y los controles frontal/este/oeste para uniones ambiguas. Siguen los conjuntos completos de roca y los tiles decorativos.

Pintar agua y cascadas en el mismo Tilemap de río. Los niveles determinan la corriente; la profundidad visual depende de la distancia al borde. La geometría lateral se espeja horizontalmente, sin rotar el movimiento vertical del agua. Las colisiones se mantienen en `Colliders`.

Los tiles `Rio_N*` y `Agua_N*` ya pintados conservan sus GUID y niveles y ahora comparten el renderizado de 32 px. Se mantienen ambos nombres para no reemplazar celdas del mapa. No es necesario editar dos hojas para cambiar el agua.

## Recursos retirados

Se archivaron las doce variantes explícitas de esquinas/diagonales, cuatro tiles de agua baja sin uso y `Agua_N3`, junto con cinco escenas de muestra y sus herramientas antiguas. Las curvas automáticas siguen disponibles sin sprites adicionales. El compositor antiguo de 16 px fue retirado.

El catálogo de agua pasó de **61 a 44 tiles**. El total de sprites importados en la carpeta de arte de agua pasó de **1097 a 971**; ese total incluye orillas y decoraciones ajenas a esta limpieza. La hoja común de 128 sprites se sustituyó por seis bases. `RiverBanks32.png` se conserva porque también lo usa `TierraHumeda`.

Respaldo completo y recursos archivados: `Backups/WaterSimplification-20261029`. Incluye una copia del bosque en disco y otra con los cambios que estaban sin guardar. Los metadatos originales acompañan los recursos archivados. Las guías anteriores de cascadas describen el kit histórico y quedan reemplazadas por este documento.

## Comprobaciones repetibles

- `NeoWaterSimplificationValidation.Validate()` compara todas las celdas del bosque abierto con la instantánea previa, prueba uniones, espejados, animación y caché, y reabre el bosque guardado en una escena aislada.
- `BeginBaseEditTest()` y, tras la importación, `FinishBaseEditTest()` comprueban que editar la base compartida actualiza ambos perfiles. La segunda llamada restaura el PNG original incluso si falla la comprobación; si se interrumpe la prueba, el original queda en `docs/validation/water-simplification/water-base-test-original.png`.
- `NeoWaterPlayValidation.Start()` prueba más de diez ciclos reales en una escena temporal sin actores ni guardado del jugador, restaura la configuración de inicio de Play y elimina la escena al terminar.

Informes, inventario y lista de recursos retirados: `docs/validation/water-simplification/`.
