"""Provisional 10 x 3 sheets for the creatures whose sheet in Assets/Visual32/Art is still empty.
Each frame is the one-pose drawing from Criaturas32.py, scaled by the largest whole factor that fits the
canvas, with a small bob, hop and squash so idle, walk and action read in game. Every row uses the front pose.
Sheets that already have any painted pixel are never touched.
usage: python tools/Art/CriaturasProvisorias.py"""
import os, sys
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(__file__))
from Criaturas32 import Mon, brotito, ramolo, robledon, gotin, caudalon, chispin, fogaral, pluvi, cumbreal

def centellux():
    m = Mon()
    m.P([(24, 25), (30, 18), (28, 23), (31, 22), (26, 30)], '#ffe57f')
    m.E(10, 30, 3, 1, '#e0a800').E(22, 30, 3, 1, '#e0a800')
    m.E(16, 25, 8, 5, '#ffd54f').E(16, 27, 4, 2, '#fff3c4', ol=False)
    m.P([(13, 13), (8, 12), (11, 11), (6, 9), (12, 10), (10, 10), (15, 11)], '#ffca28')
    m.P([(19, 13), (24, 12), (21, 11), (26, 9), (20, 10), (22, 10), (17, 11)], '#ffca28')
    m.E(16, 16, 7, 5, '#ffd54f').E(16, 19, 3, 1, '#fff3c4', ol=False)
    m.eye(12, 14).eye(18, 14).E(10, 18, 1, 1, '#ff7043', ol=False, shading=False).E(22, 18, 1, 1, '#ff7043', ol=False, shading=False)
    m.px([(15, 18), (16, 18)], '#5a2e2e')
    return m.finish()

def montarazo():
    m = Mon()
    m.R(8, 25, 13, 30, '#616161').R(19, 25, 24, 30, '#616161')
    m.E(5, 20, 4, 7, '#8d8d8d').E(27, 20, 4, 7, '#8d8d8d')
    m.E(5, 27, 4, 3, '#795548').E(27, 27, 4, 3, '#795548')
    m.E(16, 19, 10, 9, '#9e9e9e').E(16, 21, 6, 5, '#bdbdbd', ol=False)
    m.E(7, 12, 5, 3, '#689f38').E(25, 12, 5, 3, '#689f38')
    m.px([(4, 11), (8, 10), (24, 10), (27, 11)], '#9ccc65')
    m.E(16, 9, 6, 5, '#8d8d8d').R(11, 6, 21, 7, '#5d5d5d', shading=False)
    m.eye(12, 8, 2).eye(18, 8, 2).px([(14, 12), (15, 12), (16, 12), (17, 12)], '#3e2723')
    return m.finish()

def sauceano():
    m = Mon()
    m.E(26, 26, 5, 3, '#2e7d9a')
    for s in (1, -1):
        c = 16 - s * 7
        m.P([(c, 8), (c - s * 5, 23), (c - s * 2, 21), (c - s * 3, 27), (c + s * 1, 18)], '#7cb342')
    m.R(9, 27, 12, 30, '#2e7d9a').R(20, 27, 23, 30, '#2e7d9a')
    m.E(16, 23, 9, 7, '#3fa7c8').E(16, 25, 5, 4, '#d8f3ff', ol=False)
    m.P([(12, 8), (10, 1), (14, 6)], '#e0d6b0').P([(20, 8), (22, 1), (18, 6)], '#e0d6b0')
    m.E(16, 7, 7, 2, '#8bc34a')
    m.E(16, 13, 7, 6, '#4fc3e0').E(16, 17, 4, 2, '#7fd6ec', ol=False)
    m.eye(12, 11).eye(18, 11).px([(15, 17), (17, 17)], '#1d4e73')
    return m.finish()

DRAWINGS = {
    'Brotito': brotito, 'Ramolo': ramolo, 'Robledon': robledon, 'Gotin': gotin, 'Caudalon': caudalon,
    'Chispin': chispin, 'Fogaral': fogaral, 'Pluvi': pluvi, 'Cumbreal': cumbreal,
    'Centellux': centellux, 'Montarazo': montarazo, 'Sauceano': sauceano,
}
COLUMNS, ROWS = 10, 3
# (hop in art pixels, squash rows) per column: idle 0-1, walk 2-5, action 6-9
POSES = [(0, 0), (0, 1), (0, 0), (1, 0), (0, 0), (1, 0), (0, 1), (2, 0), (1, 0), (0, 0)]

def crop(img):
    return img.crop(img.getchannel('A').getbbox())

def squash(art, rows):
    """Drop rows at mid-height so the creature crouches with its feet in place."""
    a = np.array(art)
    for _ in range(rows):
        mid = a.shape[0] * 2 // 5
        a = np.vstack([np.zeros((1, a.shape[1], 4), a.dtype), a[:mid], a[mid + 1:]])
    return Image.fromarray(a)

def frame(art, cw, ch, scale, hop, rows):
    pose = squash(art, rows) if rows else art
    pose = pose.resize((pose.width * scale, pose.height * scale), Image.NEAREST)
    headroom = ch - pose.height
    lift = min(hop * scale, headroom)
    out = Image.new('RGBA', (cw, ch))
    out.alpha_composite(pose, ((cw - pose.width) // 2, ch - pose.height - lift))
    return out

def build(path, draw):
    sheet = Image.open(path).convert('RGBA')
    if sheet.getchannel('A').getbbox():
        return 'ya tiene arte, no se toca'
    cw, ch = sheet.width // COLUMNS, sheet.height // ROWS
    art = crop(draw())
    scale = max(1, min(cw // art.width, ch // art.height))
    out = Image.new('RGBA', sheet.size)
    for r in range(ROWS):
        for c, (hop, rows) in enumerate(POSES):
            out.alpha_composite(frame(art, cw, ch, scale, hop, rows), (c * cw, r * ch))
    out.save(path)
    return f'{cw}x{ch}, dibujo {art.width}x{art.height} x{scale}'

if __name__ == '__main__':
    art = os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', '_Project', 'Art', 'Visual32')
    for name, draw in DRAWINGS.items():
        print(name, build(os.path.normpath(os.path.join(art, name + '.png')), draw))
