"""Drakonia: native HGSS pixels, with costume/hair palette edits only."""
from pathlib import Path
from hashlib import sha256
import json
from PIL import Image

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / 'ArtSources/Characters/Templates/HGSS-Trainers-Overworld.png'
OUT = ROOT / 'Assets/_Project/Art/Characters/Drakonia'
EVIDENCE = ROOT / 'docs/validation/drakonia'
BACKGROUND = (184, 168, 192)
PALETTE = {
    (208, 184, 48): (248, 224, 152), # blonde highlight
    (152, 136, 24): (216, 184, 104), # blonde main
    (104, 96, 8): (144, 112, 48),    # blonde shade
    (48, 80, 0): (24, 48, 32),      # fabric/headband outline
    (56, 128, 0): (32, 72, 48),     # deep green kimono
    (72, 168, 56): (56, 104, 72),    # green fabric
    (128, 192, 88): (96, 144, 96),   # fabric highlights
    (176, 176, 184): (208, 216, 216), # silver collar
    (80, 88, 136): (48, 64, 56),    # dark accents
}

# Keep existing sprite names/IDs and clip roles. The HGSS block has twelve
# poses in an irregular 3x4 arrangement. Slot 12 holds front idle because this
# template has no raised-arms expression; no old-style artwork is retained.
POSE_MAP = [8, 5, 11, 2, 0, 10, 6, 3, 9, 4, 1, 7, 5]


def kimono(image, clean, slot):
    """Redraw costume only: crossed lapel, covered sleeves and a narrow obi."""
    greens = {(48, 80, 0), (56, 128, 0), (72, 168, 56), (128, 192, 88)}
    skins = {(248, 208, 184), (216, 152, 112), (120, 64, 64)}
    fabric, shade, silver, trim = (56, 104, 72, 255), (32, 72, 48, 255), (208, 216, 216, 255), (144, 168, 152, 255)
    front = slot <= 2 or slot == 12
    back = 3 <= slot <= 5
    if front:
        collar = min(y for y in range(20, 25) for x in range(32)
                     if clean.getpixel((x, y))[:3] == (176, 176, 184))
        # Existing neck/face/hands remain; sleeves cover the upper arms.
        for y in range(collar, collar + 2):
            for x in range(2, 19):
                if (x <= 6 or x >= 14) and clean.getpixel((x, y))[:3] in skins:
                    image.putpixel((x, y), fabric if y == collar else shade)
        for x, y in [(8, collar), (9, collar + 1), (10, collar + 2),
                     (12, collar), (11, collar + 1)]:
            if image.getpixel((x, y))[3]:
                image.putpixel((x, y), silver)
        waist = collar + 3
    elif back:
        shoulder = min(y for y in range(20, 25) for x in range(32)
                       if clean.getpixel((x, y))[:3] in greens)
        for y in range(shoulder + 2, shoulder + 4):
            for x in range(2, 19):
                if (x <= 5 or x >= 15) and clean.getpixel((x, y))[:3] in skins:
                    image.putpixel((x, y), fabric if y == shoulder + 2 else shade)
        waist = shoulder + 4
    else:
        collar = min(y for y in range(20, 25) for x in range(32)
                     if clean.getpixel((x, y))[:3] == (176, 176, 184))
        for y in range(collar + 1, collar + 3):
            for x in range(32):
                if clean.getpixel((x, y))[:3] in skins:
                    image.putpixel((x, y), fabric if y == collar + 1 else shade)
        waist = collar + 4
    for x in range(32):
        if clean.getpixel((x, waist))[:3] in greens:
            image.putpixel((x, waist), silver)
    # Small tied obi on the back; never paint over the native hair silhouette.
    if back:
        for x in range(9, 12):
            for y in (waist - 1, waist):
                if clean.getpixel((x, y))[:3] in greens:
                    image.putpixel((x, y), silver if x == 10 else trim)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    source = Image.open(SOURCE).convert('RGBA')
    sheet = Image.new('RGBA', (416, 32))
    original = Image.new('RGBA', (416, 32))
    bounds = []
    for i, pose in enumerate(POSE_MAP):
        x, y = 864 + pose % 3 * 32, 768 + pose // 3 * 32
        tile = source.crop((x, y, x + 32, y + 32))
        clean = Image.new('RGBA', tile.size)
        edited = Image.new('RGBA', tile.size)
        for py in range(32):
            for px in range(32):
                p = tile.getpixel((px, py))
                # The catalogue's next block starts on the last scanline of
                # the final row. Remove that flat blue background separator.
                if not p[3] or p[:3] == BACKGROUND or (py == 31 and p[:3] == (80, 88, 136)):
                    continue
                clean.putpixel((px, py), p)
                edited.putpixel((px, py), (*PALETTE.get(p[:3], p[:3]), p[3]))
        assert clean.getchannel('A').tobytes() == edited.getchannel('A').tobytes()
        for a, b in zip(clean.getdata(), edited.getdata()):
            if a[:3] not in PALETTE:
                assert a == b
        unchanged_head = edited.crop((0, 0, 32, 20)).tobytes()
        kimono(edited, clean, i)
        assert unchanged_head == edited.crop((0, 0, 32, 20)).tobytes()
        assert clean.getchannel('A').tobytes() == edited.getchannel('A').tobytes()
        # One integer translation per facing aligns the native source's uneven
        # margins with the existing prefab. Never stretch or normalize each pose.
        dx = 3 if 6 <= i <= 8 else 5
        placed = Image.new('RGBA', (32, 32))
        placed_original = Image.new('RGBA', (32, 32))
        placed.alpha_composite(edited, (dx, -3))
        placed_original.alpha_composite(clean, (dx, -3))
        assert sum(p[3] > 0 for p in placed.getdata()) == sum(p[3] > 0 for p in edited.getdata())
        original.alpha_composite(placed_original, (i * 32, 0))
        sheet.alpha_composite(placed, (i * 32, 0))
        bounds.append(placed.getbbox())
    assert sheet.getchannel('A').tobytes() == original.getchannel('A').tobytes()
    sheet.save(OUT / 'Drakonia.png')
    original.save(EVIDENCE / 'template-extracted.png')
    sheet.resize((2496, 192), Image.Resampling.NEAREST).save(EVIDENCE / 'Drakonia-preview.png')
    comparison = Image.new('RGBA', (2496, 384), (40, 45, 43, 255))
    comparison.alpha_composite(original.resize((2496, 192), Image.Resampling.NEAREST), (0, 0))
    comparison.alpha_composite(sheet.resize((2496, 192), Image.Resampling.NEAREST), (0, 192))
    comparison.save(EVIDENCE / 'template-y-drakonia.png')
    frames = []
    for step in range(4):
        canvas = Image.new('RGBA', (128, 32), (40, 45, 43, 255))
        for col, ids in enumerate([[1, 0, 1, 2], [4, 3, 4, 5], [7, 6, 7, 8], [10, 9, 10, 11]]):
            i = ids[step]
            canvas.alpha_composite(sheet.crop((i * 32, 0, i * 32 + 32, 32)), (col * 32, 0))
        frames.append(canvas.resize((768, 192), Image.Resampling.NEAREST).convert('RGB'))
    for name in ['Drakonia-kimono-walk.gif', 'Drakonia-HGSS-walk.gif', 'Drakonia-walk.gif']:
        frames[0].save(EVIDENCE / name, save_all=True, append_images=frames[1:],
                       duration=[167, 167, 166, 167], loop=0, disposal=2)
    report = {
        'source': str(SOURCE.relative_to(ROOT)),
        'source_sha256': sha256(SOURCE.read_bytes()).hexdigest(),
        'source_block': [864, 768, 96, 128], 'source_pose_map': POSE_MAP,
        'cell_size': [32, 32], 'sheet_size': [416, 32],
        'native_pixel_size': True, 'resampling': 'none',
        'integer_alignment': {'front_back': [5, -3], 'left': [3, -3], 'right': [5, -3]},
        'alpha_and_silhouettes_preserved': True,
        'head_pixels_preserved_after_palette_edit': True, 'frames': 13,
        'costume_edits': 'wrap collar, covered sleeves, silver obi and back knot; alpha unchanged',
        'unique_source_poses': 12,
        'action_front': 'front idle; source has no separate expression',
        'bounds': bounds,
    }
    (EVIDENCE / 'pixel-validation.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print('PASS: 12 native HGSS poses, 13 compatible slots; reference hair unchanged after recolor; kimono details; alpha unchanged.')


if __name__ == '__main__':
    main()
