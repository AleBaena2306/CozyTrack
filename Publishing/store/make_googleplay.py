"""Genera el icono y los gráficos de Google Play de Cozy Track a partir de renders/car_*.png.
Uso: python make_googleplay.py   (salida en googleplay/ y en Assets/CozyTrack/Art/AppIcon)"""
import os
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageEnhance

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
OUT = os.path.join(HERE, "googleplay"); os.makedirs(OUT, exist_ok=True)
ICON_DIR = os.path.join(ROOT, "Assets", "CozyTrack", "Art", "AppIcon"); os.makedirs(ICON_DIR, exist_ok=True)
FONT = os.path.join(ROOT, "Assets", "CozyTrack", "Resources", "Fonts", "Fredoka-Bold.ttf")
H = lambda s: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))
INK, CREAM, SUN, CORAL, BLUE, KRAFT = H("#2B2340"), H("#FFF4E0"), H("#FFCF3D"), H("#FF6B4A"), H("#2F7DD1"), H("#E7C391")


def car(name, sat=1.25):
    im = Image.open(os.path.join(HERE, "renders", f"car_{name}.png")).convert("RGBA")
    im = im.crop(im.getbbox())
    rgb = ImageEnhance.Color(im.convert("RGB")).enhance(sat)
    rgb = ImageEnhance.Contrast(rgb).enhance(1.08)
    rgb.putalpha(im.split()[3]); return rgb


def fit(im, w, h):
    s = min(w / im.width, h / im.height)
    return im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)


def paste_shadow(base, im, x, y, off=(0, 18), blur=18, alpha=90):
    sh = Image.new("RGBA", im.size, INK + (0,)); a = im.split()[3].point(lambda v: v * alpha // 255)
    sh.putalpha(a); sh = sh.filter(ImageFilter.GaussianBlur(blur))
    base.alpha_composite(sh, (x + off[0], y + off[1])); base.alpha_composite(im, (x, y))


def checker(w, h, cell, a=INK, b=CREAM):
    im = Image.new("RGBA", (w, h), b + (255,)); d = ImageDraw.Draw(im)
    for i in range(0, w // cell + 1):
        for j in range(0, h // cell + 1):
            if (i + j) % 2 == 0: d.rectangle([i * cell, j * cell, i * cell + cell - 1, j * cell + cell - 1], fill=a + (255,))
    return im


def icon_bg(S=1024):
    bg = Image.new("RGBA", (S, S), SUN + (255,))
    # rayos suaves desde el centro
    rays = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(rays)
    import math
    c = S / 2
    for k in range(16):
        a0, a1 = k * 2 * math.pi / 16, (k + 0.5) * 2 * math.pi / 16
        d.polygon([(c, c), (c + 2 * S * math.cos(a0), c + 2 * S * math.sin(a0)), (c + 2 * S * math.cos(a1), c + 2 * S * math.sin(a1))], fill=(255, 226, 120, 120))
    bg.alpha_composite(rays)
    # franja de cuadros inclinada abajo
    band = checker(S * 2, int(S * 0.40), int(S * 0.08)).rotate(-8, expand=True, resample=Image.BICUBIC)
    bg.alpha_composite(band, (-S // 2, int(S * 0.70)))
    return bg


def icon_fg(S=1024, safe=0.62):
    fg = Image.new("RGBA", (S, S), (0, 0, 0, 0)); c = fit(car("Dart"), int(S * safe), int(S * safe))
    paste_shadow(fg, c, (S - c.width) // 2, (S - c.height) // 2 + int(S * 0.02), off=(0, int(S * 0.03)), blur=int(S * 0.02))
    return fg


def main():
    S = 1024
    bg, fg = icon_bg(S), icon_fg(S, 0.58)
    full = bg.copy(); full.alpha_composite(icon_fg(S, 0.80))
    full.convert("RGB").save(os.path.join(ICON_DIR, "AppIcon.png"))
    bg.convert("RGB").save(os.path.join(ICON_DIR, "AppIcon-Background.png"))
    fg.save(os.path.join(ICON_DIR, "AppIcon-Foreground.png"))
    full.convert("RGB").resize((512, 512), Image.LANCZOS).save(os.path.join(OUT, "icon-512.png"))

    # gráfico destacado 1024x500
    W, Hh = 1024, 500
    fgx = Image.new("RGBA", (W, Hh), KRAFT + (255,)); d = ImageDraw.Draw(fgx)
    for x in range(0, W, 18): d.line([(x, 0), (x, Hh)], fill=(222, 184, 132, 255), width=3)
    d.rectangle([0, 0, W, 300], fill=BLUE + (255,))
    fgx.alpha_composite(checker(W, 48, 24), (0, 300))
    font = ImageFont.truetype(FONT, 112)
    for i, (txt, y) in enumerate([("Cozy", 36), ("Track", 140)]):
        x = 58
        for dx in range(-8, 9, 2):
            for dy in range(-8, 9, 2):
                if dx * dx + dy * dy <= 64: d.text((x + dx, y + dy + 6), txt, font=font, fill=INK)
        d.text((x, y), txt, font=font, fill=SUN if i == 0 else CREAM)
    x = 985
    for n, h in [("Rhino", 175), ("Gecko", 150), ("Hopper", 160), ("Dart", 150)]:
        c = fit(car(n), 260, h); x -= c.width - 40
        paste_shadow(fgx, c, x, 450 - c.height, off=(0, 12), blur=10)
    fgx.convert("RGB").save(os.path.join(OUT, "feature-graphic-1024x500.png"))
    # capturas: pon las del móvil en screenshots_raw/. Google Play admite como mucho 2:1, así que
    # las pantallas más altas se completan a los lados con la propia captura desenfocada (sin recortar nada).
    raw = os.path.join(HERE, "screenshots_raw")
    if os.path.isdir(raw):
        for f in os.listdir(OUT):
            if f.startswith("screenshot-"): os.remove(os.path.join(OUT, f))
        n = 0
        for f in sorted(os.listdir(raw)):
            if not f.lower().endswith((".png", ".jpg", ".jpeg")): continue
            im = Image.open(os.path.join(raw, f)).convert("RGB"); w, h = im.size
            if h > 2 * w:
                bw = (h + 1) // 2
                bg = im.resize((bw, h)).filter(ImageFilter.GaussianBlur(40))
                bg.paste(im, ((bw - w) // 2, 0)); im = bg
            elif w * 16 < h * 9 or w * 16 > h * 9 + 16:
                pass
            n += 1
            tw = 1080; th = round(im.height * tw / im.width)
            im.resize((tw, th), Image.LANCZOS).save(os.path.join(OUT, f"screenshot-{n}.png"))
    print("ok")


if __name__ == "__main__":
    main()
