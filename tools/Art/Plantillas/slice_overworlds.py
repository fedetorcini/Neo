"""Cuts Dragoon's overworld sheets (Kanto, Johto, Sinnoh) into per-creature templates.

Each sheet is a grid of cells separated by 1px lines; a cell holds one creature as 32x32 frames:
left column = up (rows 0-1) and down (rows 2-3), right column = left (rows 0-1) and right (rows 2-3),
two walk frames per direction. The big legendaries use 64x64 frames instead.
Output, per creature: a transparent 64x128 (or 128x128) strip and an entry in catalog.json.
A numbered contact sheet per region makes it easy to point at a template by its id.

    python tools/Art/Plantillas/slice_overworlds.py
"""
import json
import os
from collections import Counter

from PIL import Image, ImageDraw

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
REF = os.path.join(ROOT, 'docs', 'design', 'referencias', 'overworlds')
OUT = os.path.join(REF, 'cortes')
SHEETS = {'K': 'kanto.png', 'J': 'johto.png', 'S': 'sinnoh.png'}
# Top-left corner of the two walk frames of each direction inside a 64x128 cell.
DIRECTIONS = {'arriba': [(0, 0), (0, 32)], 'abajo': [(0, 64), (0, 96)],
              'izquierda': [(32, 0), (32, 32)], 'derecha': [(32, 64), (32, 96)]}


def grid_lines(img, axis):
    """1px lines contrast with both neighbours on almost every pixel across the sheet."""
    w, h = img.size
    px = img.load()
    n, m = (w, h) if axis == 'x' else (h, w)
    span = int(m * .6)
    found = []
    for k in range(1, n - 1):
        hits = 0
        for t in range(span):
            p = px[k, t] if axis == 'x' else px[t, k]
            a = px[k - 1, t] if axis == 'x' else px[t, k - 1]
            b = px[k + 1, t] if axis == 'x' else px[t, k + 1]
            hits += p != a and p != b
        if hits > span * .85:
            found.append(k)
    # Bounds, plus a line the scan missed where a gap is two cells wide (cells are 64 x 128 + 1px line).
    pitch = 65 if axis == 'x' else 129
    bounds = [-1] + found + [n]
    full = [bounds[0]]
    for b in bounds[1:]:
        while b - full[-1] > pitch * 1.5:
            full.append(full[-1] + pitch)
        full.append(b)
    return full


def background(cell):
    w, h = cell.size
    edge = [cell.getpixel((x, 0)) for x in range(w)] + [cell.getpixel((x, h - 1)) for x in range(w)]
    edge += [cell.getpixel((0, y)) for y in range(h)] + [cell.getpixel((w - 1, y)) for y in range(h)]
    return Counter(edge).most_common(1)[0][0]


def transparent(cell, bg):
    out = cell.convert('RGBA')
    px = out.load()
    for y in range(out.height):
        for x in range(out.width):
            if px[x, y][:3] == bg:
                px[x, y] = (0, 0, 0, 0)
    return out


def layout(sprite):
    """4 rows of 32 when the two walk frames of each row match (same pose, legs apart);
    a 64px creature has unrelated left and right halves, so it is 2 rows of 64."""
    def mask(box):
        part = sprite.crop(box)
        return {(x, y) for y in range(part.height) for x in range(part.width) if part.getpixel((x, y))[3]}
    overlap = []
    for r in range(4):
        a, b = mask((0, r * 32, 32, r * 32 + 32)), mask((32, r * 32, 64, r * 32 + 32))
        if a or b:
            # Walk frames bob a pixel or two, so compare with a small offset.
            overlap.append(max(len(a & {(x + dx, y + dy) for x, y in b}) / max(1, len(a | b))
                               for dx in (-2, -1, 0, 1, 2) for dy in (-2, -1, 0, 1, 2)))
    return 4 if overlap and sum(overlap) / len(overlap) > .45 else 2


def main():
    os.makedirs(OUT, exist_ok=True)
    catalog = []
    for tag, file in SHEETS.items():
        sheet = Image.open(os.path.join(REF, file)).convert('RGB')
        xs, ys = grid_lines(sheet, 'x'), grid_lines(sheet, 'y')
        board_cells = []
        for r in range(len(ys) - 1):
            for c in range(len(xs) - 1):
                x0, x1, y0, y1 = xs[c] + 1, xs[c + 1], ys[r] + 1, ys[r + 1]
                if x1 - x0 < 60 or y1 - y0 < 120:
                    continue
                # Only the inside of the cell: some cells are 63px wide and would pick up the line.
                inner = sheet.crop((x0, y0, min(x1, x0 + 64), min(y1, y0 + 128)))
                cell = Image.new('RGB', (64, 128), background(inner))
                cell.paste(inner, (0, 0))
                sprite = transparent(cell, background(inner))
                box = sprite.getbbox()
                if box is None:
                    continue
                rows = layout(sprite)
                ident = f'{tag}-{r:02d}-{c:02d}'
                sprite.save(os.path.join(OUT, ident + '.png'))
                frame = (32, 32) if rows == 4 else (32, 64)
                catalog.append({'id': ident, 'region': tag, 'row': r, 'col': c, 'frame': frame,
                                'directions': DIRECTIONS if rows == 4 else None, 'bbox': box})
                board_cells.append((ident, sprite))
        contact(tag, board_cells)
    with open(os.path.join(OUT, 'catalog.json'), 'w', encoding='utf-8') as f:
        json.dump(catalog, f, indent=1)
    print(len(catalog), 'plantillas')


def contact(tag, cells, per_row=12, scale=2):
    """Front-facing (down) idle frame of every creature with its id under it."""
    tile_w, tile_h = 32 * scale + 8, 32 * scale + 18
    rows = (len(cells) + per_row - 1) // per_row
    board = Image.new('RGBA', (per_row * tile_w, rows * tile_h), (96, 140, 96, 255))
    draw = ImageDraw.Draw(board)
    for i, (ident, sprite) in enumerate(cells):
        x, y = i % per_row * tile_w, i // per_row * tile_h
        frame = sprite.crop((0, 64, 32, 96)) if layout(sprite) == 4 else sprite.crop((0, 0, 32, 64)).resize((32, 32), Image.NEAREST)
        board.alpha_composite(frame.resize((32 * scale, 32 * scale), Image.NEAREST), (x + 4, y + 2))
        draw.text((x + 4, y + 32 * scale + 3), ident, fill=(255, 255, 255, 255))
    board.save(os.path.join(REF, f'catalogo_{tag}.png'))


if __name__ == '__main__':
    main()
