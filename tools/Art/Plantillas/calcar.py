"""Draws a Neo creature over an overworld template: same skeleton, poses and proportions, new creature.

A design names a template (an id from catalogo_*.png), gives each template colour a role
(outline, fur, shade, collar, tail tip...) and paints each role in its own palette. Region rules
let one template colour become two parts (cream is the collar from the front but the tail tip
from behind). Marks add pixels the template does not have, like Albor's forehead sign.

The result is Neo's 10 x 3 sheet (Frente, Espalda, Costado; 32x32):
    0 idle, 1 breath, 2-5 walk, 6 breath, 7 lunge, 8 lunge + aura, 9 idle + aura.

    python tools/Art/Plantillas/calcar.py Albor            # writes the sheet into the project
    python tools/Art/Plantillas/calcar.py Albor --preview out.png
"""
import argparse
import os
from pathlib import Path

from PIL import Image, ImageDraw
from creature_designs import DESIGNS as CREATURE_DESIGNS

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
CUTS = os.path.join(ROOT, 'docs', 'design', 'referencias', 'overworlds', 'cortes')
SHEETS = os.path.join(ROOT, 'Assets', '_Project', 'Art', 'Characters', 'Creatures')
N = 32
# Neo row -> template direction (Neo mirrors Costado for facing right).
ROWS = [('abajo', (0, 64), (0, 96)), ('arriba', (0, 0), (0, 32)), ('izquierda', (32, 0), (32, 32))]
LUNGE = {'abajo': (0, 1), 'arriba': (0, -1), 'izquierda': (-2, 0)}
FEET_ROW = 30

# Eevee (K-08-14): template colour -> role.
EEVEE = {
    (0, 0, 0): 'borde', (64, 48, 24): 'linea', (192, 144, 80): 'pelo', (168, 128, 64): 'pelo_medio',
    (128, 96, 48): 'sombra', (224, 208, 168): 'crema', (184, 160, 96): 'crema_sombra',
    (120, 96, 64): 'crema_linea', (96, 64, 56): 'mejilla', (232, 232, 248): 'brillo',
}


def tail_tip(direction, x, y, cream_top):
    """Cream is the collar from the front. From behind the tail covers the back and its tip is the
    top of the cream; from the side the tail is the rear half."""
    return (direction == 'arriba' and y <= cream_top + 1) or (direction == 'izquierda' and x >= 20)


def ear(direction, x, y, top):
    """Ear columns: both sides of the head from the front and back, the rear of the head in profile."""
    side = x >= 15 if direction == 'izquierda' else abs(x - 15.5) > 3
    return y <= top + 2 and side


def face(direction, x, y, top):
    """Eyes: the dark lines between the ears and the muzzle."""
    return direction != 'arriba' and top + 6 <= y <= top + 8 and (direction == 'abajo' or x <= 14)


DESIGNS = {
    'Albor': {
        'template': 'K-08-14',
        'roles': EEVEE,
        'palette': {
            'borde': (58, 53, 80), 'linea': (104, 96, 132), 'pelo': (244, 241, 234), 'pelo_medio': (224, 220, 232),
            'sombra': (198, 192, 212), 'crema': (255, 255, 255), 'crema_sombra': (232, 230, 240),
            'crema_linea': (198, 192, 212), 'mejilla': (242, 184, 168), 'ojo': (70, 46, 34), 'brillo': (255, 255, 255),
            'cola': (255, 215, 106), 'cola_sombra': (232, 184, 74), 'cola_linea': (190, 140, 60),
            'punta_oreja': (232, 184, 74), 'oreja': (242, 184, 168), 'marca': (58, 53, 80),
        },
        'aura': [(255, 233, 160), (255, 255, 255)],
        'mark': [(15, 17), (16, 17)],
    },
    'Umbor': {
        'template': 'K-08-14',
        'roles': EEVEE,
        'palette': {
            'borde': (14, 11, 20), 'linea': (20, 16, 28), 'pelo': (46, 42, 58), 'pelo_medio': (38, 34, 50),
            'sombra': (28, 25, 36), 'crema': (76, 70, 96), 'crema_sombra': (62, 56, 80),
            'crema_linea': (46, 42, 58), 'mejilla': (122, 34, 50), 'ojo': (176, 32, 44), 'brillo': (224, 49, 59),
            'cola': (138, 130, 158), 'cola_sombra': (110, 102, 132), 'cola_linea': (90, 79, 112),
            'punta_oreja': (176, 32, 44), 'oreja': (122, 34, 50), 'marca': (244, 241, 234),
        },
        'aura': [(90, 79, 112), (224, 49, 59)],
        'mark': [(15, 17), (16, 17)],
    },
}
DESIGNS.update(CREATURE_DESIGNS)
# Farolín's previous art was restored at the author's request. Batch rebuilds
# must leave that approved sheet alone.
RESTORED = {'Farolin'}


def frame(sheet, corner):
    x, y = corner
    img = sheet.crop((x, y, x + N, y + N))
    # The supplied rips contain isolated annotation marks (a cyan tick, a full
    # divider and a purple tick). None of our selected skeletons has detached
    # anatomy: retain its connected body, never the surrounding sheet marks.
    pending = {(x,y) for y in range(N) for x in range(N) if img.getpixel((x,y))[3]}
    groups = []
    while pending:
        first = pending.pop(); group = {first}; queue = [first]
        while queue:
            x,y = queue.pop()
            for dx in (-1,0,1):
                for dy in (-1,0,1):
                    point = (x+dx,y+dy)
                    if point in pending:
                        pending.remove(point); group.add(point); queue.append(point)
        groups.append(group)
    body = max(groups, key=len)
    for group in groups:
        if group is not body:
            for point in group:
                img.putpixel(point,(0,0,0,0))
    return img


def paint(img, direction, design, top):
    pal, roles = design['palette'], design['roles']
    out = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    cream = [y for y in range(N) for x in range(N) if roles.get(img.getpixel((x, y))[:3], '').startswith('crema')]
    cream_top = min(cream, default=N)
    for y in range(N):
        for x in range(N):
            p = img.getpixel((x, y))
            if not p[3]:
                continue
            role = roles.get(p[:3])
            if role is None:
                raise ValueError(f'colour {p[:3]} at {x},{y} has no role in {design["template"]}')
            if design['roles'] is EEVEE and role.startswith('crema') and tail_tip(direction, x, y, cream_top):
                role = {'crema': 'cola', 'crema_sombra': 'cola_sombra', 'crema_linea': 'cola_linea'}[role]
            elif design['roles'] is EEVEE and role == 'linea' and y <= top + 1 and ear(direction, x, y, top):
                role = 'punta_oreja'
            elif design['roles'] is EEVEE and role in ('pelo_medio', 'sombra') and ear(direction, x, y, top):
                role = 'oreja'
            elif design['roles'] is EEVEE and role == 'linea' and face(direction, x, y, top):
                role = 'ojo'
            out.putpixel((x, y), pal[role] + (255,))
    return details(out, direction, design)


def details(img, direction, design):
    """Small anatomical edits at native resolution, following each pose's bounds.

    Preserve the template's body/limbs. Distinctive leaves, stone fists, gills,
    cheek sparks and river manes are drawn on that skeleton in each direction.
    """
    feature = design.get('feature')
    if not feature:
        return img
    pal = design['palette']; draw = ImageDraw.Draw(img)
    x0, y0, x1, y1 = img.getbbox(); cx = (x0 + x1 - 1) // 2
    color = lambda key: pal[key] + (255,)
    # Paint only existing opaque clusters for markings that should not change anatomy.
    def inside(points, role):
        for x, y in points:
            if 0 < x < 31 and 0 < y < 31 and img.getpixel((x, y))[3]:
                img.putpixel((x, y), color(role))
    if feature in ('sprout', 'branches', 'canopy'):
        if feature == 'sprout':
            # Split the original single leaf into a paired sprout.
            draw.line([(cx, y0 + 5), (cx - 4, y0 + 2)], fill=color('leaf'), width=2)
            draw.line([(cx - 4, y0 + 2), (cx - 2, y0 + 2)], fill=color('light'))
        elif feature == 'branches':
            draw.line([(cx - 3, y0 + 5), (cx - 5, y0 + 2), (cx - 5, y0 + 1)], fill=color('deep'))
            draw.line([(cx + 2, y0 + 4), (cx + 4, y0 + 1)], fill=color('deep'))
            inside([(cx, y0 + 7), (cx + 1, y0 + 7)], 'light')
        else:
            inside([(cx - 4, y0 + 4), (cx - 3, y0 + 4), (cx + 2, y0 + 3)], 'light')
    elif feature in ('fists', 'moss'):
        for y in range(y0 + (y1-y0)//2, y1 - 3):
            for x in range(x0, x1):
                if abs(x-cx) >= (x1-x0)//3:
                    inside([(x,y)], 'stone' if feature == 'fists' else 'clay')
        if feature == 'moss':
            for x in range(x0+2,x1-2):
                inside([(x,y0+5),(x,y0+6)], 'moss')
    elif feature == 'droplet':
        if direction != 'arriba':
            inside([(cx-2,y0+6),(cx-2,y0+7)], 'shine')
    elif feature == 'gills':
        cy=y0+(y1-y0)//2
        for side in (-1,1):
            x=cx+side*((x1-x0)//2-1)
            draw.line([(x,cy-3),(x+side,cy-4)],fill=color('gill'))
            draw.line([(x,cy),(x+side,cy+1)],fill=color('gill'))
    elif feature in ('flame','mane'):
        # Gold flame clusters at the rear instead of a uniform recoloring.
        for y in range(y0+2,y1-2):
            for x in range(x0,x1):
                rear = x >= cx+3 if direction == 'izquierda' else (y < y0+7 if direction == 'arriba' else abs(x-cx)>4)
                if rear and img.getpixel((x,y))[:3] not in (pal['borde'],pal['deep']):
                    inside([(x,y)], 'flame')
    elif feature == 'crest':
        inside([(cx,y0+1),(cx,y0+2),(cx+1,y0+2)],'cream')
    elif feature in ('cheeks','zigzag'):
        role='cheek' if feature=='cheeks' else 'cream'
        if direction != 'arriba':
            for side in (-1,1):
                inside([(cx+side*3,y0+8),(cx+side*4,y0+8)],role)
        if feature=='zigzag':
            inside([(cx-3,y0+3),(cx-2,y0+4),(cx+3,y0+3),(cx+2,y0+4)],role)
    elif feature == 'bib' and direction != 'arriba':
        inside([(x,y) for y in range(y0+4,y0+10) for x in range(cx-3,cx+3)
                if img.getpixel((x,y))[:3] not in (pal['borde'],pal['deep'])],'shine')
    elif feature == 'lantern':
        inside([(cx,y0+3),(cx-1,y0+4),(cx,y0+4)],'eye')
    elif feature == 'willow':
        # Leaves follow the existing flowing mane in every facing.
        for y in range(y0+4,y1-4):
            for x in range(x0+2,x1-2):
                if img.getpixel((x,y)) == color('mane') and (x+y)%5==0:
                    img.putpixel((x,y),color('cream'))
    return img


def px(img, x, y):
    return img.getpixel((x, y)) if 0 <= x < N and 0 <= y < N else (0, 0, 0, 0)


def moved(img, dx, dy):
    out = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    for y in range(N):
        for x in range(N):
            out.putpixel((x, y), px(img, x - dx, y - dy))
    return out


def squash(img, row):
    out = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    for y in range(N):
        for x in range(N):
            out.putpixel((x, y), px(img, x, y - 1) if y <= row else px(img, x, y))
    return out


def aura(img, colors):
    body = {(x, y) for y in range(N) for x in range(N) if img.getpixel((x, y))[3]}
    out = img.copy()
    for y in range(1, N-1):
        for x in range(1, N-1):
            if (x, y) in body or (x + y) % 3 != 2:
                continue
            d = min((max(abs(x - a), abs(y - b)) for a, b in body), default=99)
            if d == 1 or (d == 2 and x % 2 == 0):
                out.putpixel((x, y), (colors[1] if (x * 7 + y) % 5 == 0 else colors[0]) + (255,))
    return out


def build(name):
    design = DESIGNS[name]
    template = Image.open(os.path.join(CUTS, design['template'] + '.png')).convert('RGBA')
    # One vertical offset for the whole sheet keeps the walk bob; feet land on Neo's row 30.
    bottom = max(frame(template, c).getbbox()[3] for _, a, b in ROWS for c in (a, b))
    dy = FEET_ROW + 1 - bottom
    sheet = Image.new('RGBA', (N * 10, N * 3), (0, 0, 0, 0))
    for r, (direction, a, b) in enumerate(ROWS):
        f0, f1 = (moved(frame(template, c), 0, dy) for c in (a, b))
        top = f0.getbbox()[1]
        f0, f1 = paint(f0, direction, design, top), paint(f1, direction, design, f1.getbbox()[1])
        if direction == 'abajo':
            for x, y in design['mark']:
                f0.putpixel((x, y + dy), design['palette']['marca'] + (255,))
                f1.putpixel((x, y + dy), design['palette']['marca'] + (255,))
        # Front and back step with the other leg by mirroring the second frame, as the games do.
        f2 = f1.transpose(Image.FLIP_LEFT_RIGHT) if direction != 'izquierda' else f1
        box = f0.getbbox()
        breath = squash(f0, box[1] + (box[3] - box[1]) * 2 // 3)
        # Keep the complete silhouette inside its own cell, including broad wings.
        dx, ddy = LUNGE[direction]
        left, upper, right, lower = f0.getbbox()
        dx = max(1-left, min(dx, N-1-right))
        ddy = max(1-upper, min(ddy, N-1-lower))
        lunge = moved(f0, dx, ddy)
        frames = [f0, breath, f1, f0, f2, f0, breath, lunge, aura(lunge, design['aura']), aura(f0, design['aura'])]
        for c, f in enumerate(frames):
            sheet.paste(f, (c * N, r * N))
    return sheet


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('name', choices=sorted(DESIGNS) + ['all'])
    parser.add_argument('--preview', help='write here instead of the project sheet')
    args = parser.parse_args()
    if args.name in RESTORED:
        parser.error('Farolin conserva su diseño anterior aprobado; no se regenera con esta plantilla.')
    names = sorted(set(DESIGNS) - RESTORED) if args.name == 'all' else [args.name]
    for name in names:
        sheet = build(name)
        path = (str(Path(args.preview) / (name+'.png')) if args.name == 'all' else args.preview) if args.preview else os.path.join(SHEETS,name+'.png')
        Path(path).parent.mkdir(parents=True,exist_ok=True)
        sheet.save(path)
        print(name, '->', path)


if __name__ == '__main__':
    main()
