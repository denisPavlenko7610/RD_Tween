# Screenshot-style images in the same visual language as the cover (gradient, white glyph, title, tagline).
import os, math
from PIL import Image, ImageDraw
_src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "make_art.py"), encoding="utf8").read()
exec(_src[:_src.index("import os")])  # reuse gradient(), font(), glyph_tween()
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "Media")
C1, C2 = (24, 62, 140), (96, 52, 190)
W, H = 1920, 1080

def easings(d, box, col):  # ease-in, smoothstep, ease-out between the same endpoints
    x0, y0, x1, y1 = box; w = x1 - x0; h = y1 - y0; lw = max(8, int(w / 28)); r = lw
    for f in (lambda t: t ** 3, lambda t: t * t * (3 - 2 * t), lambda t: 1 - (1 - t) ** 3):
        d.line([(x0 + w * i / 60, y1 - h * f(i / 60)) for i in range(61)], fill=col, width=lw, joint="curve")
    for p in ((x0, y1), (x1, y0)): d.ellipse((p[0] - r * 1.6, p[1] - r * 1.6, p[0] + r * 1.6, p[1] + r * 1.6), fill=col)

def sequence(d, box, col):  # staggered timeline bars
    x0, y0, x1, y1 = box; w = x1 - x0; h = y1 - y0; bh = h * .17
    for i, (a, b) in enumerate(((0, .55), (.25, .8), (.5, 1.0))):
        y = y0 + h * .08 + i * h * .32
        d.rounded_rectangle((x0 + w * a, y, x0 + w * b, y + bh), 28, fill=col)

def shake(d, box, col):  # damped oscillation (punch / shake)
    x0, y0, x1, y1 = box; w = x1 - x0; h = y1 - y0; lw = max(8, int(w / 28))
    pts = [(x0 + w * i / 160, (y0 + y1) / 2 - h * .42 * math.exp(-3.2 * i / 160) * math.sin(i / 160 * 16)) for i in range(161)]
    d.line(pts, fill=col, width=lw, joint="curve")

def awaiting(d, box, col):  # await: play button in a rounded frame
    x0, y0, x1, y1 = box; w = x1 - x0; h = y1 - y0
    d.rounded_rectangle(box, 60, outline=col, width=max(10, int(w / 18)))
    d.polygon([(x0 + w * .38, y0 + h * .28), (x0 + w * .38, y0 + h * .72), (x0 + w * .74, y0 + h * .5)], fill=col)

SHOTS = [
    ("1", glyph_tween, "RD Tween", "Lightweight tween library", "Values  ·  Transforms  ·  UI  ·  Full source"),
    ("2", easings, "Easings", "29 easing functions", "Float  ·  Vector  ·  Color  ·  Quaternion  ·  Relative values"),
    ("3", sequence, "Sequences", "Compose delays, jumps and tweens", "Punch  ·  Shake  ·  Timelines  ·  Safe kill on destroy"),
    ("4", awaiting, "Await ready", "await tween, cancel anywhere", "Awaitable  ·  Independent managers  ·  124 + 30 tests"),
]
K = 2
for n, glyph, title, sub, tags in SHOTS:
    w, h = W * K, H * K
    im = gradient(w, h, C1, C2); d = ImageDraw.Draw(im)
    gw = int(h * .46); gx = int(w * .07); gy = int((h - gw) / 2)
    glyph(d, (gx, gy, gx + gw, gy + gw), (255, 255, 255))
    tx = gx + gw + int(w * .06); maxw = w - tx - int(w * .06)
    fs = int(h * .13)
    while d.textlength(title, font=font(fs)) > maxw: fs -= 2
    d.text((tx, int(h * .32)), title, font=font(fs), fill=(255, 255, 255))
    fs = int(h * .062)
    while d.textlength(sub, font=font(fs, False)) > maxw: fs -= 2
    d.text((tx, int(h * .50)), sub, font=font(fs, False), fill=(235, 240, 255))
    fs = int(h * .045)
    while d.textlength(tags, font=font(fs, False)) > maxw: fs -= 2
    d.text((tx, int(h * .64)), tags, font=font(fs, False), fill=(210, 220, 255))
    im.resize((W, H), Image.LANCZOS).save(f"{OUT}/RD.Tween_screenshot_{n}.png")
