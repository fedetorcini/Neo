"""Re-costume Red in place, without changing any sprite geometry or alpha."""
from pathlib import Path
from hashlib import sha256
import json
import re
import uuid
from PIL import Image

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / 'Assets/_Project/Art/Characters/Characters/Red_idle.png'
TARGET = SOURCE.with_name('Explorer_Red_idle.png')
EVIDENCE = ROOT / 'docs/validation/explorer-red'

# Only costume palette entries change. Skin, hair, outlines and shadows stay exact.
PALETTE = {
    (248, 176, 32): (184, 176, 112),  # cap: sunlit khaki
    (184, 112, 32): (112, 104, 56),   # cap: shaded olive
    (192, 56, 56): (80, 112, 64),     # red outerwear: forest green
    (240, 104, 72): (144, 160, 96),   # outerwear highlights
    (184, 176, 208): (168, 128, 80),  # pack/clothing: leather tan
    (152, 144, 176): (120, 88, 56),   # leather midtone
    (144, 136, 168): (96, 72, 48),    # leather shade
    (232, 232, 248): (224, 216, 184), # cream undershirt/pack highlight
}


def main():
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    original_hash = sha256(SOURCE.read_bytes()).hexdigest()
    source = Image.open(SOURCE).convert('RGBA')
    target = source.copy()
    changed = 0
    for y in range(source.height):
        for x in range(source.width):
            r, g, b, a = source.getpixel((x, y))
            replacement = PALETTE.get((r, g, b))
            if a == 255 and replacement:
                target.putpixel((x, y), (*replacement, a))
                changed += 1
    target.save(TARGET)
    meta = SOURCE.with_suffix('.png.meta').read_text(encoding='utf-8-sig')
    target_meta = TARGET.with_suffix('.png.meta')
    existing = target_meta.read_text() if target_meta.exists() else ''
    match = re.search(r'^guid: (\w+)$', existing, re.M)
    guid = match.group(1) if match else uuid.uuid4().hex
    meta = re.sub(r'^guid: \w+$', f'guid: {guid}', meta, flags=re.M)
    meta = meta.replace('Red_idle_', 'Explorer_Red_idle_')
    target_meta.write_text(meta, encoding='utf-8')

    assert source.size == target.size == (352, 64)
    assert source.getchannel('A').tobytes() == target.getchannel('A').tobytes()
    original_meta = SOURCE.with_suffix('.png.meta').read_text(encoding='utf-8-sig')
    rect_pattern = r'      rect:\n(?:.*\n){5}'
    assert re.findall(rect_pattern, original_meta) == re.findall(rect_pattern, meta)
    assert len(re.findall(r'      name: Explorer_Red_idle_\d+', meta)) == 20
    for original, edited in zip(source.getdata(), target.getdata()):
        if original[:3] not in PALETTE or original[3] != 255:
            assert original == edited
    assert sha256(SOURCE.read_bytes()).hexdigest() == original_hash

    target.resize((2112, 384), Image.Resampling.NEAREST).save(EVIDENCE / 'Explorer_Red_idle-preview.png')
    comparison = Image.new('RGBA', (2112, 768), (40, 45, 43, 255))
    comparison.alpha_composite(source.resize((2112, 384), Image.Resampling.NEAREST), (0, 0))
    comparison.alpha_composite(target.resize((2112, 384), Image.Resampling.NEAREST), (0, 384))
    comparison.save(EVIDENCE / 'original-y-explorador.png')
    report = {
        'source': str(SOURCE.relative_to(ROOT)),
        'target': str(TARGET.relative_to(ROOT)),
        'source_sha256': original_hash,
        'dimensions': list(target.size),
        'sprite_rectangles_preserved': 20,
        'alpha_byte_identical': True,
        'non_costume_pixels_byte_identical': True,
        'changed_costume_pixels': changed,
        'palette': {str(k): v for k, v in PALETTE.items()},
        'method': 'Direct palette pixel edit, authorized by user; original untouched.',
    }
    (EVIDENCE / 'validation.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
