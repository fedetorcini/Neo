"""Genera el kit de UI estilo Game Boy Advance de Neo.

Todo el arte es original y se dibuja píxel a píxel: una fuente bitmap
proporcional, marcos 9-slice inspirados en FireRed/LeafGreen, cursores,
íconos y la trama de fondo de los menús. La salida va a
Assets/_Project/Resources/NeoUI para que DemoBootstrap la cargue en runtime.

Uso: python tools/Art/generate_gba_ui.py
"""
import json
import os
import shutil

from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "_Project", "Resources", "NeoUI")
HEART = os.path.join(ROOT, "Assets", "_Project", "Art", "UI", "HealthBar", "Heart.png")


def hexc(value, alpha=255):
    value = value.lstrip("#")
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (alpha,)


CLEAR = (0, 0, 0, 0)

# ---------------------------------------------------------------- fuente
# Cada glifo son filas de la altura de mayúscula (7). Las minúsculas dejan
# vacías las dos primeras filas; los descendentes agregan hasta dos filas.
GLYPHS = {
    "A": [".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
    "B": ["####.", "#...#", "#...#", "####.", "#...#", "#...#", "####."],
    "C": [".###.", "#...#", "#....", "#....", "#....", "#...#", ".###."],
    "D": ["####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####."],
    "E": ["#####", "#....", "#....", "####.", "#....", "#....", "#####"],
    "F": ["#####", "#....", "#....", "####.", "#....", "#....", "#...."],
    "G": [".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".####"],
    "H": ["#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#"],
    "I": ["###", ".#.", ".#.", ".#.", ".#.", ".#.", "###"],
    "J": ["..###", "...#.", "...#.", "...#.", "#..#.", "#..#.", ".##.."],
    "K": ["#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#"],
    "L": ["#....", "#....", "#....", "#....", "#....", "#....", "#####"],
    "M": ["#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#"],
    "N": ["#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#"],
    "O": [".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
    "P": ["####.", "#...#", "#...#", "####.", "#....", "#....", "#...."],
    "Q": [".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#"],
    "R": ["####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#"],
    "S": [".###.", "#...#", "#....", ".###.", "....#", "#...#", ".###."],
    "T": ["#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.."],
    "U": ["#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###."],
    "V": ["#...#", "#...#", "#...#", "#...#", ".#.#.", ".#.#.", "..#.."],
    "W": ["#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#"],
    "X": ["#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#"],
    "Y": ["#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.."],
    "Z": ["#####", "....#", "...#.", "..#..", ".#...", "#....", "#####"],
    "a": [".....", ".....", ".###.", "....#", ".####", "#...#", ".####"],
    "b": ["#....", "#....", "####.", "#...#", "#...#", "#...#", "####."],
    "c": ["....", "....", ".###", "#...", "#...", "#...", ".###"],
    "d": ["....#", "....#", ".####", "#...#", "#...#", "#...#", ".####"],
    "e": [".....", ".....", ".###.", "#...#", "#####", "#....", ".###."],
    "f": ["..##", ".#..", "####", ".#..", ".#..", ".#..", ".#.."],
    "g": [".....", ".....", ".####", "#...#", "#...#", "#...#", ".####", "....#", ".###."],
    "h": ["#....", "#....", "####.", "#...#", "#...#", "#...#", "#...#"],
    "i": ["#", ".", "#", "#", "#", "#", "#"],
    "j": ["..#", "...", "..#", "..#", "..#", "..#", "..#", "#.#", ".#."],
    "k": ["#...", "#...", "#..#", "#.#.", "##..", "#.#.", "#..#"],
    "l": ["#.", "#.", "#.", "#.", "#.", "#.", ".#"],
    "m": [".....", ".....", "##.#.", "#.#.#", "#.#.#", "#.#.#", "#.#.#"],
    "n": [".....", ".....", "####.", "#...#", "#...#", "#...#", "#...#"],
    "o": [".....", ".....", ".###.", "#...#", "#...#", "#...#", ".###."],
    "p": [".....", ".....", "####.", "#...#", "#...#", "#...#", "####.", "#....", "#...."],
    "q": [".....", ".....", ".####", "#...#", "#...#", "#...#", ".####", "....#", "....#"],
    "r": ["....", "....", "#.##", "##..", "#...", "#...", "#..."],
    "s": ["....", "....", ".###", "#...", ".##.", "...#", "###."],
    "t": [".#.", ".#.", "###", ".#.", ".#.", ".#.", "..#"],
    "u": [".....", ".....", "#...#", "#...#", "#...#", "#..##", ".##.#"],
    "v": [".....", ".....", "#...#", "#...#", ".#.#.", ".#.#.", "..#.."],
    "w": [".....", ".....", "#...#", "#...#", "#.#.#", "#.#.#", ".#.#."],
    "x": [".....", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
    "y": [".....", ".....", "#...#", "#...#", "#...#", "#...#", ".####", "....#", ".###."],
    "z": [".....", ".....", "#####", "...#.", "..#..", ".#...", "#####"],
    "0": [".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###."],
    "1": ["..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###."],
    "2": [".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####"],
    "3": [".###.", "#...#", "....#", "..##.", "....#", "#...#", ".###."],
    "4": ["...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#."],
    "5": ["#####", "#....", "####.", "....#", "....#", "#...#", ".###."],
    "6": [".###.", "#....", "#....", "####.", "#...#", "#...#", ".###."],
    "7": ["#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..."],
    "8": [".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###."],
    "9": [".###.", "#...#", "#...#", ".####", "....#", "....#", ".###."],
    ".": [".", ".", ".", ".", ".", ".", "#"],
    ",": ["..", "..", "..", "..", "..", "..", ".#", "#."],
    ":": [".", ".", "#", ".", ".", ".", "#"],
    ";": ["..", "..", ".#", "..", "..", "..", ".#", "#."],
    "!": ["#", "#", "#", "#", "#", ".", "#"],
    "¡": ["#", ".", "#", "#", "#", "#", "#"],
    "?": [".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.."],
    "¿": ["..#..", ".....", "..#..", ".#...", "#....", "#...#", ".###."],
    "'": ["#", "#", ".", ".", ".", ".", "."],
    '"': ["#.#", "#.#", "...", "...", "...", "...", "..."],
    "-": ["....", "....", "....", "####", "....", "....", "...."],
    "_": ["....", "....", "....", "....", "....", "....", "....", "####"],
    "(": [".#", "#.", "#.", "#.", "#.", "#.", ".#"],
    ")": ["#.", ".#", ".#", ".#", ".#", ".#", "#."],
    "/": ["....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...."],
    "%": ["##..#", "##.#.", "...#.", "..#..", ".#...", ".#.##", "#..##"],
    "+": [".....", "..#..", "..#..", "#####", "..#..", "..#..", "....."],
    "=": ["....", "....", "####", "....", "####", "....", "...."],
    "<": ["...", "..#", ".#.", "#..", ".#.", "..#", "..."],
    ">": ["...", "#..", ".#.", "..#", ".#.", "#..", "..."],
    "*": [".....", "#.#.#", ".###.", "#####", ".###.", "#.#.#", "....."],
    "×": [".....", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
    "·": [".", ".", ".", "#", ".", ".", "."],
    "…": [".....", ".....", ".....", ".....", ".....", ".....", "#.#.#"],
    "—": ["......", "......", "......", "######", "......", "......", "......"],
    "–": [".....", ".....", ".....", "#####", ".....", ".....", "....."],
    "«": ["......", "......", "..#..#", ".#..#.", "#..#..", ".#..#.", "..#..#"],
    "»": ["......", "......", "#..#..", ".#..#.", "..#..#", ".#..#.", "#..#.."],
    "♥": [".....", ".#.#.", "#####", "#####", ".###.", "..#..", "....."],
    "▶": ["#...", "##..", "###.", "####", "###.", "##..", "#..."],
    "▼": [".......", ".......", "#######", ".#####.", "..###..", "...#...", "......."],
}

# Acentos: filas por encima de la letra base. Las mayúsculas usan las dos
# filas reservadas sobre la altura de mayúscula; las minúsculas, la fila -1 y 0.
ACUTE = ["...#.", "..#.."]
TILDE = [".##.#", "#.##."]
DIAER = [".#.#.", "....."]
ACCENTED = {
    "Á": ("A", ACUTE), "É": ("E", ACUTE), "Í": ("I", [".#.", "#.."]), "Ó": ("O", ACUTE),
    "Ú": ("U", ACUTE), "Ñ": ("N", TILDE), "Ü": ("U", DIAER),
    "á": ("a", ACUTE), "é": ("e", ACUTE), "í": ("i", [".#", "#."]), "ó": ("o", ACUTE),
    "ú": ("u", ACUTE), "ñ": ("n", TILDE), "ü": ("u", DIAER),
}

CAP = 7          # altura de mayúscula
ABOVE = 2        # filas para acentos de mayúsculas
BELOW = 2        # descendentes
CELL_H = ABOVE + CAP + BELOW
SPACE_ADVANCE = 3
LETTER_SPACING = 1


def glyph_cells(char):
    """Devuelve el glifo como lista de filas de CELL_H de alto."""
    if char in ACCENTED:
        base, accent = ACCENTED[char]
        rows = list(GLYPHS[base])
        if base == "i":
            # La í reemplaza el punto por el acento y gana una columna para la tilde.
            rows = [".." if i == 0 else "#." for i in range(len(rows))]
        width = len(rows[0])
        accent = [a[:width].ljust(width, ".") if len(a) >= width else a.center(width, ".") for a in accent]
        cell = ["." * width] * ABOVE + rows + ["." * width] * BELOW
        cell = cell[:CELL_H]
        # Mayúsculas: el acento ocupa las dos filas reservadas.
        # Minúsculas: la altura x empieza dos filas más abajo, así que el
        # acento baja una fila y queda una de aire antes de la letra.
        top = 0 if base.isupper() else 1
        for i, line in enumerate(accent):
            cell[top + i] = "".join("#" if a == "#" or b == "#" else "." for a, b in zip(cell[top + i], line))
        return cell
    rows = GLYPHS[char]
    width = len(rows[0])
    cell = ["." * width] * ABOVE + list(rows)
    while len(cell) < CELL_H:
        cell.append("." * width)
    return cell[:CELL_H]


def build_font():
    chars = list(GLYPHS.keys()) + list(ACCENTED.keys())
    padding = 1
    columns = 16
    cell_w = 8 + padding
    cell_h = CELL_H + padding
    rows_needed = (len(chars) + columns - 1) // columns
    atlas_w = 256
    atlas_h = 1
    while atlas_h < rows_needed * cell_h + padding:
        atlas_h *= 2
    atlas = Image.new("RGBA", (atlas_w, atlas_h), CLEAR)
    meta = []
    for index, char in enumerate(chars):
        cell = glyph_cells(char)
        width = len(cell[0])
        ox = padding + (index % columns) * (cell_w + 6)
        oy = padding + (index // columns) * cell_h
        for y, line in enumerate(cell):
            for x, value in enumerate(line):
                if value == "#":
                    atlas.putpixel((ox + x, oy + y), (255, 255, 255, 255))
        meta.append({
            "c": ord(char),
            "x": ox,
            "y": atlas_h - oy - CELL_H,  # origen abajo-izquierda, como Unity
            "w": width,
            "advance": width + LETTER_SPACING,
        })
    meta.append({"c": ord(" "), "x": 0, "y": 0, "w": 0, "advance": SPACE_ADVANCE})
    atlas.save(os.path.join(OUT, "NeoPixelFont.png"))
    info = {
        "cellHeight": CELL_H,
        "descent": BELOW,
        "lineHeight": CELL_H + 2,
        "atlasWidth": atlas_w,
        "atlasHeight": atlas_h,
        "glyphs": meta,
    }
    with open(os.path.join(OUT, "NeoPixelFont.json"), "w", encoding="utf-8") as stream:
        json.dump(info, stream, indent=1)


# --------------------------------------------------------------- marcos
def framed(size, layers, fill, shadow=None, round_corners=True):
    """Marco redondeado: capas de afuera hacia adentro y relleno."""
    w, h = size
    image = Image.new("RGBA", (w, h), fill)
    for inset, color in enumerate(layers):
        for y in range(h):
            for x in range(w):
                d = min(x, y, w - 1 - x, h - 1 - y)
                if d == inset:
                    image.putpixel((x, y), color)
    if shadow is not None:
        inner = len(layers)
        for x in range(inner, w - inner):
            image.putpixel((x, h - 1 - inner), shadow)
        for y in range(inner, h - inner):
            image.putpixel((w - 1 - inner, y), shadow)
    if round_corners:
        for cx, cy, sx, sy in ((0, 0, 1, 1), (w - 1, 0, -1, 1), (0, h - 1, 1, -1), (w - 1, h - 1, -1, -1)):
            for dx, dy in ((0, 0), (1, 0), (0, 1)):
                image.putpixel((cx + sx * dx, cy + sy * dy), CLEAR)
            image.putpixel((cx + sx, cy + sy), layers[0])
            if len(layers) > 1:
                image.putpixel((cx + sx * 2, cy + sy), layers[0])
                image.putpixel((cx + sx, cy + sy * 2), layers[0])
                image.putpixel((cx + sx * 2, cy + sy * 2), layers[1])
    return image


def sprite_from(rows, palette):
    h = len(rows)
    w = len(rows[0])
    image = Image.new("RGBA", (w, h), CLEAR)
    for y, line in enumerate(rows):
        for x, key in enumerate(line):
            if key in palette:
                image.putpixel((x, y), palette[key])
    return image


def build_frames():
    # Caja de diálogo: blanco con doble filete azul lavanda (guiño al Textbox de Dungeons).
    framed((16, 16), [hexc("383850"), hexc("6870c8"), hexc("b8c0f0")], hexc("f8f8f8"),
           shadow=hexc("e0e0e8")).save(os.path.join(OUT, "FrameDialogue.png"))
    # Menú: filete verde hoja (FireRed/LeafGreen).
    framed((16, 16), [hexc("284030"), hexc("48a058"), hexc("a8d8a0")], hexc("f8f8f0"),
           shadow=hexc("e0e8d8")).save(os.path.join(OUT, "FrameMenu.png"))
    # Placa de estado (como la caja de PS de los combates de GBA).
    framed((16, 16), [hexc("404048"), hexc("f8f8e0")], hexc("f8f8e0"),
           shadow=hexc("d0c8a0")).save(os.path.join(OUT, "FrameStatus.png"))
    # Cartel oscuro semitransparente para avisos sobre el mapa.
    framed((16, 16), [hexc("101820"), hexc("587080")], hexc("203038", 232)).save(os.path.join(OUT, "FrameDark.png"))
    # Tecla: chapita para "E", "ESC", "WASD".
    framed((10, 10), [hexc("303038"), hexc("707880")], hexc("505860"),
           shadow=hexc("383c44")).save(os.path.join(OUT, "Key.png"))
    # Barra: borde oscuro, interior vacío y relleno con brillo superior para teñir.
    framed((8, 7), [hexc("404048"), hexc("586068")], hexc("586068"), round_corners=False).save(os.path.join(OUT, "BarFrame.png"))
    fill = Image.new("RGBA", (1, 3), (255, 255, 255, 255))
    fill.putpixel((0, 1), (208, 208, 208, 255))
    fill.putpixel((0, 2), (208, 208, 208, 255))
    fill.save(os.path.join(OUT, "BarFill.png"))


def build_icons():
    ink = {"#": hexc("404048"), "s": hexc("c8c8c0")}
    sprite_from([
        "#.....",
        "##s...",
        "###s..",
        "####s.",
        "###s..",
        "##s...",
        "#s....",
    ], ink).save(os.path.join(OUT, "Cursor.png"))
    sprite_from([
        "#######",
        "#rrrrr#",
        ".#rrr#.",
        "..#r#..",
        "...#...",
    ], {"#": hexc("802020"), "r": hexc("e83838")}).save(os.path.join(OUT, "NextArrow.png"))
    sprite_from([
        "...#####",
        "..#yyyy#",
        "..#yyy#.",
        ".#yyy#..",
        "#yyyyy##",
        "##yyyyy#",
        "..#yyy#.",
        ".#yy#...",
        "#yy#....",
        "##......",
    ], {"#": hexc("6a4a10"), "y": hexc("f8d030")}).save(os.path.join(OUT, "Energy.png"))
    # Poké Ball: captura y contador de la HUD (idea del Pokeball Counter de Dungeons).
    sprite_from([
        "....####....",
        "..##rrrr##..",
        ".#rrrrhhrr#.",
        ".#rrrrrhrr#.",
        "#rrrrrrrrrr#",
        "####kkkk####",
        "#ww#kwwk#ww#",
        "#www#kk#www#",
        ".#wwwwwwwgw#",
        ".#wwwwwwgg#.",
        "..##gggg##..",
        "....####....",
    ], {"#": hexc("303038"), "r": hexc("e04038"), "h": hexc("f8a0a0"), "k": hexc("303038"),
        "w": hexc("f8f8f8"), "g": hexc("c0c0c8")}).save(os.path.join(OUT, "Ball.png"))
    if os.path.exists(HEART):
        shutil.copyfile(HEART, os.path.join(OUT, "Heart.png"))
    # Hoja: ícono de objetivo, en verde bosque.
    sprite_from([
        "....###.",
        "..##ggg#",
        ".#gglgg#",
        "#gglgg#.",
        "#glgg#..",
        "#lgg#...",
        ".##.....",
        "#.......",
    ],{"#": hexc("284030"), "g": hexc("58b060"), "l": hexc("a8e098")}).save(os.path.join(OUT, "Leaf.png"))


def build_pattern():
    """Trama diagonal para el fondo de menús (estilo pantallas de opciones GBA)."""
    a = hexc("2c5a44")
    b = hexc("326a4e")
    c = hexc("3c7a58")
    image = Image.new("RGBA", (16, 16), a)
    for y in range(16):
        for x in range(16):
            band = (x + y) % 16
            if band < 4:
                image.putpixel((x, y), b)
            elif band == 4:
                image.putpixel((x, y), c)
    image.save(os.path.join(OUT, "Pattern.png"))


def normalize_rows():
    for rows in GLYPHS.values():
        width = max(len(r) for r in rows)
        for i, r in enumerate(rows):
            rows[i] = r.ljust(width, ".")


def main():
    os.makedirs(OUT, exist_ok=True)
    normalize_rows()
    build_font()
    build_frames()
    build_icons()
    build_pattern()
    print("Kit GBA generado en", OUT)


if __name__ == "__main__":
    main()
