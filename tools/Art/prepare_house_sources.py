"""Normalize ImageGen outputs to the requested 32px tile canvas; retain originals."""
from pathlib import Path
from PIL import Image
import shutil
import json

root = Path(__file__).resolve().parents[2]
generated = Path('C:/Users/fedet/.codex/generated_images/01a18490-9667-70f3-be23-48bdf862ee27')
sources = root / 'ArtSources/Houses32-20261029'
dest = root / 'Assets/_Project/Art/Environment/Buildings32'
backup = root / 'Backups/Houses32-20261029'
for folder in (sources, dest, backup):
    folder.mkdir(parents=True, exist_ok=True)

manifest = []
for filename, name, size in [
    ('exec-9e640af3-b32b-485e-94a0-89f9e740dca8.png', 'CasaTejas', (96, 128)),
    ('exec-c2c747bd-81e7-4113-b082-a8083b38883b.png', 'CabanaAnciano', (160, 160)),
]:
    source = generated / filename
    shutil.copy2(source, sources / f'{name}-imagegen.png')
    image = Image.open(source).convert('RGBA')
    if image.getextrema()[3][0] != 0:
        raise RuntimeError('Expected real transparent background')
    # Only trim empty exterior space and normalize resolution; no repainting.
    bounds = image.getchannel('A').point(lambda a: 255 if a > 128 else 0).getbbox()
    cropped = image.crop(bounds)
    ratio = min(size[0] / cropped.width, size[1] / cropped.height)
    scaled = cropped.resize((round(cropped.width * ratio), round(cropped.height * ratio)), Image.Resampling.NEAREST)
    canvas = Image.new('RGBA', size, (0, 0, 0, 0))
    canvas.paste(scaled, ((size[0] - scaled.width) // 2, size[1] - scaled.height))
    canvas.save(dest / f'{name}.png')
    manifest.append({'name': name, 'source': str(source), 'nativeSize': size, 'tileSize': 32, 'sourceBounds': bounds})

old_paths = [Path('Assets/_Project/Palettes/05 Objetos.prefab')]
old_paths += [Path(f'Assets/_Project/Tiles/Library/Pallete1_{r*8+c}.asset') for r in range(1,5) for c in range(3)]
for path in old_paths:
    for file in (path, Path(str(path)+'.meta')):
        target = backup / file
        target.parent.mkdir(parents=True, exist_ok=True)
        if target.exists():
            continue
        shutil.copy2(root / file, target)
(sources / 'manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(manifest, ensure_ascii=False))
