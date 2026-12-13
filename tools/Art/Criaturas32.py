"""15 original 32x32 creatures for Neo, built from shapes with selective outline and 3-tone shading.
usage: python tools/Art/Criaturas32.py   -> docs/design/criaturas/{sprites/*.png, catalogo.png}"""
import sys, colorsys
import numpy as np
from PIL import Image, ImageDraw

N = 32
def hx(h): h = h.lstrip('#'); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))
def shade(c, f, hue=0.0):
    h, l, s = colorsys.rgb_to_hls(*[v / 255 for v in c])
    l = max(0, min(1, l * f if f < 1 else l + (1 - l) * (f - 1)))
    h = (h + hue) % 1
    return tuple(int(round(v * 255)) for v in colorsys.hls_to_rgb(h, l, min(1, s * (1.1 if f < 1 else .9))))

def sh(a, dy, dx, fill=False):
    """Shift without wrap-around (np.roll would leak outlines across the frame edges)."""
    out = np.full_like(a, fill)
    ys, yd = (slice(0, N - dy), slice(dy, N)) if dy >= 0 else (slice(-dy, N), slice(0, N + dy))
    xs, xd = (slice(0, N - dx), slice(dx, N)) if dx >= 0 else (slice(-dx, N), slice(0, N + dx))
    out[yd, xd] = a[ys, xs]
    return out

class Mon:
    def __init__(self):
        self.img = np.zeros((N, N, 4), np.uint8)
        self.part = np.full((N, N), -1, int)
        self.parts = []
    def _mask(self, draw):
        m = Image.new('L', (N, N), 0); draw(ImageDraw.Draw(m)); return np.array(m) > 127
    def add(self, mask, col, ol=True, shading=True):
        base = hx(col) if isinstance(col, str) else col
        light, dark = shade(base, 1.35, -.01), shade(base, .68, .03)
        rgb = np.zeros((N, N, 3), np.uint8); rgb[:] = base
        if shading:
            dark_px = mask & ~sh(mask, -2, -2)
            light_px = mask & ~sh(mask, 1, 1)
            rgb[dark_px] = dark; rgb[light_px & ~dark_px] = light
        idx = len(self.parts); self.parts.append((mask, base, ol))
        self.img[mask, :3] = rgb[mask]; self.img[mask, 3] = 255; self.part[mask] = idx
        return self
    def E(self, cx, cy, rx, ry, col, **k): return self.add(self._mask(lambda d: d.ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=255)), col, **k)
    def P(self, pts, col, **k): return self.add(self._mask(lambda d: d.polygon(pts, fill=255)), col, **k)
    def R(self, x0, y0, x1, y1, col, **k): return self.add(self._mask(lambda d: d.rectangle((x0, y0, x1, y1), fill=255)), col, **k)
    def px(self, pts, col):
        for x, y in pts: self.img[y, x] = (*hx(col), 255)
        return self
    def eye(self, x, y, h=3, look=0, col='#1b1420'):
        for dy in range(h):
            for dx in range(2): self.img[y + dy, x + dx] = (*hx(col), 255)
        self.img[y, x + (1 if look >= 0 else 0)] = (255, 255, 255, 255)
        return self
    def finish(self):
        a = self.img[..., 3] > 0
        out = self.img.copy()
        # selective inner lines: edge of a part drawn over another part, darker version of the top part
        for i, (mask, base, ol) in enumerate(self.parts):
            if not ol: continue
            top = self.part == i
            edge = np.zeros_like(top)
            for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nb = sh(self.part, dy, dx, -1)
                edge |= top & (nb != i) & (nb >= 0) & (nb < i)
            out[edge, :3] = shade(base, .45, .04)
        # outer outline
        ring = np.zeros_like(a)
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ring |= sh(a, dy, dx)
        ring &= ~a
        out[ring] = (34, 24, 40, 255)
        return Image.fromarray(out)

def brotito():
    m = Mon()
    m.E(11, 28, 3, 2, '#4e8f3a').E(21, 28, 3, 2, '#4e8f3a')
    m.E(16, 21, 9, 7, '#7cc35a').E(16, 25, 5, 2, '#efe6b4', ol=False)
    m.R(15, 10, 16, 14, '#3f7a2f', shading=False)
    m.P([(15, 11), (8, 6), (6, 9), (12, 13)], '#5fb347').P([(16, 11), (23, 6), (25, 9), (19, 13)], '#5fb347')
    m.eye(12, 18).eye(18, 18).px([(15, 23), (16, 23)], '#5a2e2e')
    return m.finish()

def ramolo():
    m = Mon()
    m.R(9, 25, 11, 30, '#3f7a2f').R(20, 25, 22, 30, '#3f7a2f')
    m.E(16, 23, 10, 6, '#6aa84f').E(16, 25, 5, 2, '#efe6b4', ol=False)
    m.P([(10, 13), (4, 9), (7, 16)], '#5d9c45').P([(22, 13), (28, 9), (25, 16)], '#5d9c45')
    m.E(16, 15, 7, 6, '#7cc35a').E(16, 18, 3, 2, '#efe6b4', ol=False)
    m.P([(9, 10), (11, 3), (14, 8), (16, 2), (18, 8), (21, 3), (23, 10)], '#3e8e41')
    m.eye(12, 13).eye(18, 13).px([(16, 18)], '#5a2e2e')
    return m.finish()

def robledon():
    m = Mon()
    m.R(7, 26, 12, 30, '#5d4037').R(20, 26, 25, 30, '#5d4037')
    m.E(5, 24, 3, 4, '#6d4c41').E(27, 24, 3, 4, '#6d4c41')
    m.E(16, 21, 11, 9, '#7b5a45')
    m.E(16, 7, 14, 6, '#2e7d32').E(8, 5, 5, 3, '#43a047').E(22, 4, 5, 3, '#43a047').E(16, 9, 4, 2, '#388e3c', ol=False)
    m.E(16, 19, 6, 4, '#b08b6e').E(11, 26, 2, 1, '#5d4037', ol=False, shading=False).E(21, 24, 1, 1, '#5d4037', ol=False, shading=False)
    m.eye(12, 17).eye(18, 17).px([(11, 16), (12, 15), (19, 15), (20, 16)], '#2b1d18').px([(14, 21), (15, 22), (16, 22), (17, 22), (18, 21)], '#3a241c')
    return m.finish()

def gotin():
    m = Mon()
    m.E(7, 23, 2, 3, '#29a3e0').E(25, 23, 2, 3, '#29a3e0')
    m.P([(16, 6), (9, 16), (23, 16)], '#4fc3f7').E(16, 21, 8, 7, '#4fc3f7')
    m.E(16, 24, 5, 3, '#c8efff', ol=False)
    m.px([(13, 13), (13, 14), (14, 12)], '#e6f9ff')
    m.eye(12, 18, 4).eye(18, 18, 4).px([(15, 24), (16, 24)], '#1d4e73')
    return m.finish()

def caudalon():
    m = Mon()
    m.E(27, 25, 4, 2, '#3f8fc0').E(8, 28, 3, 2, '#3f8fc0').E(24, 28, 3, 2, '#3f8fc0')
    m.E(16, 23, 11, 6, '#4fa3d1').E(16, 25, 6, 3, '#cdeffd', ol=False)
    for s in (1, -1):
        c = 16 + s * 8
        m.P([(c, 9), (c + s * 6, 6), (c + s * 2, 12)], '#ff8fb1')
        m.P([(c, 12), (c + s * 6, 12), (c + s * 2, 15)], '#ff8fb1')
        m.P([(c, 15), (c + s * 6, 18), (c + s * 1, 17)], '#ff8fb1')
    m.E(16, 13, 9, 6, '#5bb8e8')
    m.eye(11, 11).eye(19, 11).px([(14, 16), (15, 17), (16, 17), (17, 16)], '#1d4e73')
    return m.finish()

def chispin():
    m = Mon()
    m.P([(20, 25), (27, 16), (26, 21), (30, 18), (27, 28)], '#ffd54f').P([(22, 25), (27, 20), (26, 26)], '#ff7043', ol=False)
    m.R(10, 26, 12, 29, '#d9662a').R(17, 26, 19, 29, '#d9662a')
    m.E(15, 23, 6, 5, '#ff8a3d').E(15, 25, 3, 2, '#fff3e0', ol=False)
    m.P([(9, 13), (9, 5), (14, 10)], '#ff8a3d').P([(21, 13), (21, 5), (16, 10)], '#ff8a3d')
    m.P([(10, 11), (10, 7), (12, 10)], '#ffe0b2', ol=False).P([(20, 11), (20, 7), (18, 10)], '#ffe0b2', ol=False)
    m.E(15, 15, 7, 6, '#ff9a4d').E(15, 18, 3, 2, '#fff3e0', ol=False)
    m.eye(11, 13).eye(17, 13).px([(15, 17)], '#3b1a12')
    return m.finish()

def fogaral():
    m = Mon()
    m.P([(22, 22), (29, 9), (28, 16), (30, 14), (29, 25), (24, 27)], '#ffca28').P([(24, 23), (28, 15), (27, 24)], '#ff7043', ol=False)
    m.R(8, 25, 10, 30, '#c25a12').R(18, 25, 20, 30, '#c25a12')
    m.E(15, 22, 10, 6, '#ef6c00').E(14, 25, 5, 2, '#fff3e0', ol=False)
    m.P([(7, 19), (6, 13), (9, 16), (10, 12), (13, 16), (15, 12), (17, 16), (20, 12), (21, 16), (23, 13), (22, 19), (15, 22)], '#ffca28')
    m.P([(8, 11), (8, 2), (13, 8)], '#f57c00').P([(20, 11), (21, 2), (16, 8)], '#f57c00')
    m.E(14, 12, 7, 5, '#f57c00').P([(11, 13), (14, 18), (17, 13)], '#fff3e0', ol=False)
    m.px([(10, 10), (11, 11), (12, 11), (16, 11), (17, 11), (18, 10)], '#1b1420').px([(11, 11), (17, 11)], '#ffffff').px([(14, 15)], '#3b1a12')
    return m.finish()

def musguito():
    m = Mon()
    m.E(9, 27, 3, 2, '#e0d6c8').E(23, 27, 3, 2, '#e0d6c8')
    m.E(16, 21, 9, 8, '#8d6e63').E(16, 24, 5, 3, '#c9a993', ol=False)
    m.E(16, 14, 8, 4, '#7cb342').px([(11, 11), (14, 10), (19, 10), (21, 12)], '#aed581')
    m.px([(15, 21), (16, 21), (17, 21), (16, 22)], '#e57399')
    m.px([(12, 18), (13, 18), (19, 18), (20, 18)], '#1b1420')
    return m.finish()

def topiedra():
    m = Mon()
    m.P([(1, 28), (4, 19), (9, 22), (11, 28)], '#cfd8dc').P([(30, 28), (27, 19), (22, 22), (20, 28)], '#cfd8dc')
    m.E(16, 22, 11, 8, '#6d4c41').E(16, 25, 6, 3, '#a1887f', ol=False)
    m.P([(5, 16), (8, 7), (16, 3), (24, 7), (27, 16), (16, 13)], '#9e9e9e')
    m.P([(8, 9), (16, 4), (14, 11)], '#bdbdbd', ol=False).P([(16, 4), (24, 8), (18, 11)], '#757575', ol=False)
    m.px([(15, 20), (16, 20), (17, 20), (16, 21)], '#e57399')
    m.px([(11, 17), (12, 17), (12, 18), (20, 17), (21, 17), (20, 18)], '#1b1420')
    return m.finish()

def pluvi():
    m = Mon()
    m.R(13, 27, 13, 29, '#ffb300', shading=False).R(18, 27, 18, 29, '#ffb300', shading=False)
    m.E(8, 21, 3, 5, '#64b5f6').E(24, 21, 3, 5, '#64b5f6')
    m.E(16, 19, 8, 8, '#90caf9').E(16, 23, 5, 4, '#e3f2fd', ol=False)
    m.P([(15, 11), (13, 5), (17, 10), (19, 6), (18, 12)], '#64b5f6')
    m.eye(12, 16).eye(18, 16).P([(15, 20), (17, 20), (16, 22)], '#ffb300')
    return m.finish()

def cumbreal():
    m = Mon()
    m.P([(13, 13), (1, 7), (2, 13), (0, 17), (4, 19), (3, 23), (12, 21)], '#3f6fb5')
    m.P([(19, 13), (31, 7), (30, 13), (31, 17), (27, 19), (28, 23), (20, 21)], '#3f6fb5')
    m.P([(12, 27), (13, 30), (14, 27)], '#ffb300').P([(18, 27), (19, 30), (20, 27)], '#ffb300')
    m.E(16, 19, 6, 9, '#5c8fd6').E(16, 22, 3, 5, '#e8f1fb', ol=False)
    m.P([(13, 6), (12, 1), (15, 4), (16, 0), (17, 4), (20, 1), (19, 6)], '#ffca28')
    m.E(16, 10, 5, 5, '#5c8fd6').E(16, 11, 3, 2, '#ffffff', ol=False)
    m.px([(12, 8), (13, 9), (14, 9), (18, 9), (19, 9), (20, 8)], '#1b1420').px([(13, 9), (19, 9)], '#fff7c2')
    m.P([(15, 12), (17, 12), (16, 15)], '#ffb300')
    return m.finish()

def hongolo():
    m = Mon()
    m.E(12, 29, 3, 1, '#e8d5bd').E(20, 29, 3, 1, '#e8d5bd')
    m.E(16, 23, 6, 6, '#f5e6d3')
    m.E(16, 13, 13, 7, '#ab47bc').R(4, 15, 28, 16, '#ab47bc', ol=False)
    m.E(9, 10, 2, 1, '#f3e5f5', ol=False, shading=False).E(17, 8, 2, 1, '#f3e5f5', ol=False, shading=False).E(23, 12, 2, 1, '#f3e5f5', ol=False, shading=False).E(13, 14, 1, 1, '#f3e5f5', ol=False, shading=False)
    m.eye(13, 21).eye(18, 21).px([(15, 25), (16, 25), (17, 25)], '#5a2e5e')
    return m.finish()

def nubecin():
    m = Mon()
    m.R(11, 26, 12, 29, '#4a3b6b').R(19, 26, 20, 29, '#4a3b6b')
    for cx, cy, r in ((9, 19, 5), (23, 19, 5), (12, 13, 5), (20, 13, 5), (16, 22, 8)):
        m.E(cx, cy, r, r - 1, '#f4f2ff')
    m.E(16, 18, 5, 4, '#7e57c2')
    m.E(9, 13, 2, 2, '#ffd54f').E(23, 13, 2, 2, '#ffd54f')
    m.eye(13, 17, 2).eye(17, 17, 2).px([(15, 20), (16, 20)], '#f8bbd0')
    return m.finish()

def escarabol():
    m = Mon()
    for y in (19, 23, 27):
        m.R(4, y, 6, y, '#263238', shading=False).R(25, y, 27, y, '#263238', shading=False)
    m.E(16, 20, 10, 9, '#455a64').R(15, 13, 16, 29, '#2e3d44', ol=False, shading=False)
    m.P([(15, 11), (14, 5), (12, 2), (15, 3), (16, 1), (18, 4), (17, 11)], '#90a4ae')
    m.E(16, 12, 6, 3, '#263238')
    m.px([(12, 11), (13, 11), (19, 11), (20, 11)], '#ffeb3b').px([(12, 12), (20, 12)], '#f9a825')
    return m.finish()

def animito():
    m = Mon()
    m.P([(10, 22), (8, 30), (13, 25), (16, 31), (19, 25), (24, 30), (22, 22)], '#b3a6e8')
    m.E(16, 16, 9, 9, '#cfc6f5')
    m.P([(16, 2), (13, 8), (16, 7), (19, 8)], '#7fd8ff').E(16, 7, 2, 2, '#e1f7ff', ol=False)
    m.E(16, 18, 5, 3, '#8f7fd1', ol=False)
    m.eye(12, 14, 3).eye(18, 14, 3).px([(15, 19), (16, 20), (17, 19)], '#3d2f6b')
    m.E(6, 18, 2, 3, '#cfc6f5').E(26, 18, 2, 3, '#cfc6f5')
    return m.finish()

ROSTER = [
    ('Brotito', 'Planta', brotito), ('Ramolo', 'Planta', ramolo), ('Robledón', 'Planta / Tierra', robledon),
    ('Gotín', 'Agua', gotin), ('Caudalón', 'Agua', caudalon),
    ('Chispín', 'Fuego', chispin), ('Fogaral', 'Fuego', fogaral),
    ('Musguito', 'Tierra', musguito), ('Topiedra', 'Tierra / Roca', topiedra),
    ('Pluvi', 'Volador', pluvi), ('Cumbreal', 'Volador', cumbreal),
    ('Hongolo', 'Veneno', hongolo), ('Nubecín', 'Hada', nubecin), ('Escarabol', 'Bicho / Acero', escarabol), ('Animito', 'Fantasma', animito),
]

LINES = [  # evolution lines, in roster order
    ('Planta · triple evolución', [0, 1, 2]), ('Agua', [3, 4]), ('Fuego', [5, 6]), ('Tierra', [7, 8]), ('Volador', [9, 10]),
    ('Sin evolución', [11, 12, 13, 14]),
]

def catalog(sprites, path, sc=5):
    from PIL import ImageFont
    font = ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', 15)
    small = ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', 13)
    cell = N * sc
    rows = [LINES[0:1], LINES[1:3], LINES[3:5], LINES[5:6]]
    width = 40 + 4 * (cell + 60)
    height = 20 + len(rows) * (cell + 80)
    img = Image.new('RGBA', (width, height), (214, 230, 208, 255)); d = ImageDraw.Draw(img)
    y = 20
    for row in rows:
        x = 20
        for title, members in row:
            d.text((x, y), title, fill=(30, 50, 30, 255), font=font)
            for j, i in enumerate(members):
                name, kind, s = sprites[i]
                px = x + j * (cell + 40)
                img.alpha_composite(s.resize((cell, cell), Image.NEAREST), (px, y + 22))
                d.text((px, y + 26 + cell), f'{i + 1}. {name}', fill=(20, 20, 20, 255), font=font)
                d.text((px, y + 44 + cell), kind, fill=(70, 70, 70, 255), font=small)
                if j < len(members) - 1 and not title.startswith('Sin '):
                    ax = px + cell + 6; ay = y + 22 + cell // 2
                    d.polygon([(ax, ay - 8), (ax + 24, ay), (ax, ay + 8)], fill=(60, 90, 60, 255))
            x += len(members) * (cell + 40) + 40
        y += cell + 80
    img.save(path)

if __name__ == '__main__':
    import os
    root = os.path.join(os.path.dirname(__file__), '..', '..', 'docs', 'design', 'criaturas')
    os.makedirs(os.path.join(root, 'sprites'), exist_ok=True)
    sprites = [(n, t, f()) for n, t, f in ROSTER]
    import unicodedata
    ascii_name = lambda n: unicodedata.normalize('NFKD', n).encode('ascii', 'ignore').decode()  # file names stay ASCII
    for n, _, s in sprites: s.save(os.path.join(root, 'sprites', ascii_name(n) + '.png'))
    catalog(sprites, os.path.join(root, 'catalogo.png'))
    print(len(sprites), 'criaturas ->', os.path.normpath(root))
