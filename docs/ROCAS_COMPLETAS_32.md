# Recuperación de las dos rocas completas

Cada roca ocupa tres columnas y tres filas. La composición anterior de dos columnas había sobrescrito la pared derecha de la primera y parte de la segunda. Se restaura la referencia nativa completa y se conservan los dieciocho lugares originales de la paleta.

- Roca sobre pasto: 104/105/106, 112/113/114, 120/121/122.
- Roca sobre piedra: 107/108/109, 115/116/117, 123/124/125. Fondo de piedra opaco en el exterior, sin pasto, con ambas paredes y su base completas.

En Pallete/Layer1 están en columnas -1 a 1 y 2 a 4 respectivamente; filas -12 a -14. Se validan los 18 sprites desde las celdas reales de la paleta, comparando cada píxel de roca con la referencia de 96×96. También se comprueban la distribución del mapa y los 1825 identificadores originales. No se guarda la escena ni se modifican la laguna o el sendero.

Referencia: docs/design/environment32/rock-complete-reference.png. Evidencia: rocks-complete-palette.png, en la misma carpeta. Respaldo: docs/validation/complete-rocks-baseline.txt.

## Esquina interior de la segunda roca

Pallete1_116 conserva su función original de esquina interior. Su dibujo nativo se recupera del atlas generado, en lugar de copiar el centro Pallete1_113 de la roca sobre pasto. La comprobación registra 1024 píxeles modificados, todos dentro de ese único sprite; las demás piezas y la distribución del mapa se mantienen. Evidencia: docs/validation/rock-inside-corner-result.txt.

## Roca sobre arena

Se completa el conjunto 128/129/130, 136/137/138, 144/145/146. Las cinco piezas antiguas (128,129,130,138,146) reutilizan las paredes y la parte superior nativas; se conserva el centro interior 137 y se unifica la arena del fondo. La validación confirma que los 4248 píxeles modificados pertenecen exclusivamente a esas nueve celdas y que la distribución y los 1825 sprites originales mantienen sus identificadores y tamaño. Evidencia: docs/design/environment32/rock-sand-complete.png y docs/validation/rock-sand-result.txt.
