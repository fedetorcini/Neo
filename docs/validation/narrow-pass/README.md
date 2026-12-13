# Rescate en el estrecho — 29 de octubre de 2026

Se conserva la causa de la escena: la criatura perseguidora golpea el suelo, provoca el terremoto y deja a Draconia atrapada. El encuentro se trasladó al estrecho del mapa existente. Caen dos árboles al norte y dos piedras desde el lateral montañoso. La criatura prestada desplaza las piedras; los árboles permanecen como barrera.

## Evidencia

- `topology.txt`: comprobación discreta de encierro y salida tras despejar piedras.
- `editmode.json`: reglas y referencias verificadas por `NeoForestStoryValidation`.
- `runtime.txt`: 34 comprobaciones en Play, incluyendo preparación visible del ataque, caída de árboles y piedras, ocupación, capacidades, empujes, guardado parcial, Continuar y seguimiento por el paso liberado.
- `layout.png`: composición del derrumbe con las coberturas antiguas de las copas retiradas. Es una previsualización del estado bloqueado, no una captura de una partida.
- `trapped.png` y `rescued.png`: capturas en Play anteriores al retiro final de ocho coberturas visuales de copas. La física y la solución no cambiaron por ese ajuste visual.
- `console-final.json`: observación posterior a las correcciones.

La interacción del controlador con la piedra se comprobó invocando el mismo despacho que utiliza E. El intento de prueba con teclado nativo se interrumpió por entradas concurrentes del autor; no se presenta como una prueba terminada con teclado físico.

Se comprobó que el archivo real de partida conservó su hash. El guardado de pruebas se aisló mediante `NEO_DEMO_SAVE_PATH` en `Temp/narrow-pass-save.json` y después se restauró la configuración anterior. Unity quedó fuera de Play.

## Límites

No se generó un ejecutable ni se añadieron sonidos o animaciones de ataque definitivas: el golpe usa una preparación visual breve y el derrumbe usa los sprites existentes. La interfaz de objetivo recibió una corrección posterior de prioridad para mostrar el rescate antes del ejercicio opcional del tronco; se verificó compilación de ese ajuste.

La consola también registró `IndexOutOfRangeException` en `NeoRiverTile.GetTileData` y el error de conexión del actualizador de A*. Ninguno de esos archivos se modificó en esta tarea. No se investigó aquí el origen del error del río.

Respaldo previo a los cambios: `Backups/NarrowPass-20261029/Before.unity`, que incluye la distribución espacial del autor.
