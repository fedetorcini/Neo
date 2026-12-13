# Arena y estanque a 32 px

Se unifica la arena de PathTile y las piezas estáticas Pallete1_224, 280, 288, 289 y 292 con el material del redibujado detallado. Se utiliza el interior de la muestra para evitar arrastrar bordes verdes a todas las celdas. Se conserva la máscara de cada pieza, los IDs y el tamaño físico.

El estanque se incluye explícitamente mediante `NeoEnvironment32.IncludePond`. Se actualizan Pallete1_200, 201, 202, 209 y 216 y las nueve piezas PondExtras a 32 px / 32 PPU. Se reutilizan el agua y el pasto de las referencias Visual32, conservando sus máscaras originales. El río no se modifica.

Pond tenía seis referencias vacías en la lista de siete sprites de su regla de franja. Se reparan con PondExtras_3 a _8, conservando los vecinos, giros, prioridades, collider y modo de salida de la regla.

Validación: 1024 casos (256 por PathTile, Mountain, EscaleraMontana y Pond), con selección de sprite, matriz y collider sin cambios; todas las salidas son de 32 px / 32 PPU. Los 1825 sprites del inventario conservan GUID, ID local y tamaño físico. Informes: sand-pond-before.json y sand-pond-after.json. El respaldo se indica en sand-pond-baseline.txt. Las capturas muestran la arena y el estanque dentro de la escena.

La escena del autor estaba pendiente de guardar y permanece así; no se guarda ni se repinta. Se restaura la posición de la cámara después de las capturas. No se genera una nueva build por este cambio de presentación.

Para repetir la importación, activar IncludeTerrainRules e IncludePond, desactivar Pilot y Restore; capturar el hash actual de distribución en ExpectedLayout, ejecutar Stage y después tools/Environment32/ImportPalette.cs. Desactivar las opciones de alcance al terminar.
