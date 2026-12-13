# Drakonia — HGSS kimono version

The author chose the green-headband female trainer as the new visual reference.
Her blonde hair, ambitious/competitive personality, dark green clothing and
silver accents remain Drakonia's established identity.

Source: `../Templates/HGSS-Trainers-Overworld.png`, supplied by the author and
preserved in full, including original credits. Selected block: (864,768), 96×128.
The screenshot supplied with the kimono request identifies this specific trainer.

## Pixel editing

Twelve original poses, native pixel size. Hair shape, headband, face, shading
positions and body silhouettes follow the selected reference. Hair is recolored
blonde; the headband and clothing use deep green. Costume details are drawn at
the original pixel scale: covered sleeves, crossed collar, silver obi and a small
back knot. Face/head pixels outside the palette change remain untouched.
The transparent footprint matches the cleaned source. No scaling, filtering or
per-frame head reconstruction is used.

The flat lavender catalogue background and the blue separator scanline below
the block are excluded. One constant integer translation per facing aligns the
native drawing with the existing sprite cell: front/back/right (5,-3), left (3,-3).
No opaque pixels are clipped. Source pose mapping, row-major: `8,5,11,2,0,10,6,3,9,4,1,7,5`.

## Integration

- Sheet: `Assets/_Project/Art/Characters/Drakonia/Drakonia.png`, 416×32, 16 PPU.
- All thirteen sprite IDs, names, 32×32 cell rectangles and pivots retained.
- Existing nine clips/controller: `Assets/_Project/Animations/Visual32/Drakonia/`.
- Existing visual prefab: `Assets/_Project/Prefabs/Characters/Drakonia.prefab`.
- Walking: standing, step, standing, other step at 6 FPS.
- Horizontal gameplay uses the left poses and existing mirroring.
- Slot 12 is front idle; this source has no dedicated action/expression poses.
- No scene, collider, mission, dialogue or AI changes.

Rebuild: `tools/Art/Characters/create_drakonia.py`.
Validate: `tools/Art/Characters/validate_drakonia_hgss.cs`.
Initial authoring helper `import_drakonia.cs` refuses to overwrite an existing
prefab and is not needed for texture-only changes.

Evidence: `docs/validation/drakonia/pixel-validation.json`,
`hgss-unity-validation.txt`, `Drakonia-kimono-walk.gif`.
Previous HGSS design: `Backups/DrakoniaKimono-20261028-183842/`.
Earlier FRLG design and old hair validation are historical.
