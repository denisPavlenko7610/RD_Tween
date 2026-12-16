# Card (420x280) and cover (1950x1300) built from real showcase captures. Run after make_art.py, which keeps the icon.
import os
from PIL import Image, ImageDraw, ImageFilter
_here = os.path.dirname(os.path.abspath(__file__))
_src = open(os.path.join(_here, "make_art.py"), encoding="utf8").read()
exec(_src[:_src.index("import os")])  # gradient(), font(), glyph_tween()
CAP = os.path.join(_here, "Captures")
OUT = os.path.join(_here, "Media")
C1, C2 = (24, 62, 140), (96, 52, 190)


def window(path, w, crop=None):
    im = Image.open(path).convert("RGB")
    if crop:
        im = im.crop(crop)
    im = im.resize((w, int(w * im.size[1] / im.size[0])), Image.LANCZOS)
    mask = Image.new("L", im.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, im.size[0] - 1, im.size[1] - 1), max(8, w // 60), fill=255)
    out = Image.new("RGBA", im.size)
    out.paste(im, (0, 0), mask)
    return out


def place(canvas, win, x, y, shadow=True):
    if shadow:
        s = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
        r = max(8, win.size[0] // 60)
        ImageDraw.Draw(s).rounded_rectangle((x + 8, y + 18, x + win.size[0] + 8, y + win.size[1] + 18), r, fill=(0, 0, 0, 130))
        canvas.alpha_composite(s.filter(ImageFilter.GaussianBlur(max(6, win.size[0] // 50))))
    canvas.alpha_composite(win, (x, y))
    ImageDraw.Draw(canvas).rounded_rectangle((x, y, x + win.size[0], y + win.size[1]), max(8, win.size[0] // 60),
                                             outline=(255, 255, 255, 70), width=max(1, win.size[0] // 500))


def headline(c, x, y, h, sub_w):
    d = ImageDraw.Draw(c)
    d.text((x, y), "RD Tween", font=font(int(h * 0.13)), fill=(255, 255, 255))
    d.text((x + 4, y + int(h * 0.165)), "Tweens, sequences and", font=font(int(h * 0.052), False), fill=(232, 238, 255))
    d.text((x + 4, y + int(h * 0.235)), "async/await for Unity 6", font=font(int(h * 0.052), False), fill=(232, 238, 255))
    chips = ["31 eases", "Sequences", "Awaitable", "FREE"]
    cx, cy, fs = x + 4, y + int(h * 0.33), int(h * 0.028)
    layer = Image.new("RGBA", c.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    for chip in chips:
        free = chip == "FREE"
        tw = ld.textlength(chip, font=font(fs))
        pad = fs * 0.7
        ld.rounded_rectangle((cx, cy, cx + tw + pad * 2, cy + fs * 1.9), fs, fill=(66, 220, 160, 255) if free else (255, 255, 255, 46))
        ld.text((cx + pad, cy + fs * 0.35), chip, font=font(fs), fill=(12, 40, 30, 255) if free else (255, 255, 255, 255))
        cx += tw + pad * 2 + fs * 0.6
    c.alpha_composite(layer)


def cover():
    W, H = 1950, 1300
    c = gradient(W, H, C1, C2).convert("RGBA")
    headline(c, 110, 110, H, 900)
    place(c, window(f"{CAP}/tab6_2.png", 820), 1030, 90)
    place(c, window(f"{CAP}/tab4_1.png", 900), 110, 640)
    place(c, window(f"{CAP}/tab1_1.png", 960), 900, 600)
    c.convert("RGB").save(f"{OUT}/RD.Tween_cover.png")


def card():
    W, H, K = 420, 280, 3
    w, h = W * K, H * K
    c = gradient(w, h, C1, C2).convert("RGBA")
    d = ImageDraw.Draw(c)
    d.text((26 * K, 22 * K), "RD Tween", font=font(34 * K), fill=(255, 255, 255))
    d.text((28 * K, 64 * K), "Tweens · sequences · async", font=font(15 * K, False), fill=(232, 238, 255))
    d.rounded_rectangle((330 * K, 28 * K, 396 * K, 52 * K), 12 * K, fill=(66, 220, 160))
    d.text((341 * K, 30 * K), "FREE", font=font(15 * K), fill=(12, 40, 30))
    # The ease grid reads well even this small.
    place(c, window(f"{CAP}/tab1_1.png", 372 * K, crop=(330, 190, 1880, 1040)), 24 * K, 98 * K)
    c.resize((W, H), Image.LANCZOS).convert("RGB").save(f"{OUT}/RD.Tween_card.png")


if __name__ == "__main__":
    cover()
    card()
    print("card + cover")
