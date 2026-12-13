# RuleTiles con el arte de la paleta nueva

Se actualizan las salidas gráficas de **PathTile, Mountain y EscaleraMontana**, conservando sus assets, identificadores, condiciones de vecinos, prioridades, giros y colliders. Río, estanques y orillas quedan fuera de esta actualización.

El problema era que estos RuleTiles combinaban sprites de la paleta renovada con las hojas auxiliares antiguas de 16 píxeles. Se preparan sus variantes a 32 píxeles utilizando el arte ya disponible y se conservan los mismos identificadores: las referencias existentes pasan a resolver la versión nueva sin sustituir ni repintar tiles.

Las hojas adicionales son PathNarrow, PathExtras, MountainNarrow y MountainStairs. También se actualizan las variantes correspondientes dentro de Pallete1. El camino utiliza los materiales de tierra y pasto de la referencia Visual32 con las máscaras originales de cada pieza, para unir sus fondos sin franjas entre celdas.

## Validación

`NeoTerrainRule32Validation` registra las 256 configuraciones de ocho vecinos de cada uno de los tres assets, utilizando Tilemaps de previsualización que se cierran al terminar. Compara el sprite seleccionado, su transformación y su tipo de collider antes y después y verifica que todas las salidas sean de 32 píxeles a 32 PPU.

Los informes completos están en `docs/validation/ruletile32-before.json` y `ruletile32-after.json`. El respaldo específico de esta modificación está indicado en `ruletile32-backup.json`.

Se conserva el estado pendiente de la escena del autor; no se guarda ni se reconstruye el mapa como parte de esta operación.

## Repetir la preparación

Para incluir estas variantes al preparar e importar el arte, activar `NeoEnvironment32.IncludeTerrainRules=true`, mantener `NeoEnvironment32.Pilot=false` y `NeoEnvironment32.Restore=false`, ejecutar `NeoEnvironment32Art.Stage()` y después `tools/Environment32/ImportPalette.cs` mediante Unity CLI/Sprite Editor.

El empaquetado conserva el contenido de las regiones ya migradas que no forman parte de la selección actual. La validación del mapa utiliza la referencia de distribución capturada al comenzar esta operación, porque la escena puede contener trabajo posterior al inventario inicial de la paleta.
