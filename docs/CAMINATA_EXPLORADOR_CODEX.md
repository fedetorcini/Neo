# Encargo para Codex: caminata del explorador de 32 px

Regenerar con **imagegen** los cuadros de caminata del explorador (`Assets/Visual32/Art/Explorer.png`), usando la caminata del jugador de 16 px (Red) como referencia de movimiento. No tocar los cuadros de reposo ni de acción.

## Qué está mal hoy

- De frente y de espalda, los cuadros generados en la revisión 1 fundían las dos piernas en un solo pie. Se reemplazaron por cuadros derivados de la pose de reposo: el pie se ve entero, pero los brazos no se mueven.
- De costado siguen los cuadros generados originales: las piernas se separan poco y tampoco hay balanceo de brazos.
- Red, en cambio, adelanta claramente el brazo opuesto al pie que avanza, sube el cuerpo en cada paso y nunca pierde partes de los pies.

## Referencias

En `docs/design/referencias/caminata-explorador/`:

- `red-movimiento.png`: los cuatro cuadros de Red por dirección (reposo, paso A, reposo, paso B), ampliados ×8. **Solo referencia de movimiento**: no copiar el personaje ni incorporar ese dibujo al catálogo.
- `explorador-identidad.png`: el explorador actual de frente, espalda y costado, ampliado ×8.
- `explorador-reposo-nativo.png`: las mismas poses a tamaño nativo (32 × 48).

## Prompt

```
Create walk-cycle frames for this EXACT original explorer character (identity reference attached): olive green cap with short visor, cream short-sleeve shirt, brown backpack and straps, dark navy pants, brown boots, big chunky chibi head, simple face with 2 black eye pixels. Keep the same palette, single-pixel black contour, flat colors, no antialiasing, no gradients, and the same proportions and size as the reference: a 42-pixel-tall visible figure inside a 32x48 logical frame.

Follow the MOTION of the attached 16px walk reference (do not copy that character): 4 poses per direction — 1 stand, 2 step A, 3 stand, 4 step B.
- Stand: identical to the reference idle pose, arms relaxed at the sides.
- Step A / Step B: the body and head rise 2-3 pixels; one leg steps forward with its boot COMPLETE and planted on the same foot baseline; the other boot lifts behind and is still drawn COMPLETE (never cut, never merged with the other boot). The arm OPPOSITE to the forward leg swings clearly forward and the other arm swings back. Step B mirrors step A (the other leg and the other arm).
- Both boots, both legs and both hands must stay fully visible and separate in every pose.

Exactly 4 columns by 3 rows, 12 poses, each pose separated by generous fully transparent space, transparent background, no grid, no labels, no shadows.
Row 1 FRONT (facing down), row 2 BACK (facing up), row 3 LEFT SIDE (facing left; on the side view the legs open into a clear inverted V on steps, like the reference).
Every figure has the SAME foot baseline and the same head size; only the 2-3 pixel rise on steps changes the height.
```

## Integración

1. Empaquetar las 12 poses en la cuadrícula de importación (cuadros de 32 × 48, 1 píxel de margen horizontal y 2 vertical, como en la revisión 1):

   ```powershell
   ./tools/Art/PackCharacterSheet.ps1 -Source <generado.png> -Destination Temp/ExplorerWalk.png -FrameWidth 32 -FrameHeight 48 -Columns 4 -Rows 3 -HorizontalPadding 1 -VerticalPadding 2
   ```

2. Copiar cada fila de `Temp/ExplorerWalk.png` (128 × 48) sobre las **columnas 3 a 6** de `Explorer.png` (x de 64 a 191) en la fila correspondiente. Conservar las columnas 1–2 y 7–10, los identificadores de los sprites (`Explorer.png.meta` no cambia) y los fragmentos `sRGB`/`gAMA` del PNG.
3. En Unity: **Neo → Visual 32 → Reconstruir caminata del explorador**. Reimporta la hoja y rehace solo los tres clips de caminata a `NeoVisual32Reference.ExplorerWalkFps` (6 FPS, el ritmo de Red).
4. **Neo → Visual 32 → Validar recursos de referencia** debe terminar con `passed: true`.
5. Probar en Play en `Assets/Scenes/Visual32BosqueDelCauce.unity` (Bosque del Cauce con los personajes de 32 px).

## Criterios de aceptación

- Ningún pie, mano o pierna cortado o fundido con el otro en las 12 poses, a tamaño nativo.
- El brazo opuesto al pie que avanza se distingue en los pasos de frente, espalda y costado.
- La pose "stand" mide lo mismo que el reposo actual: 42 píxeles visibles, pies en la misma fila. Si el empaquetador escala distinto (porque calcula la escala con la pose más alta), ajustar `-VerticalPadding` hasta que coincida.
- Margen transparente de al menos 1 píxel en todos los bordes del cuadro (lo exige el validador).
- Revisión en juego a la escala real (640 × 480, 32 PPU), no solo ampliada.
