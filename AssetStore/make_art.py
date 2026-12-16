import sys, math
from PIL import Image, ImageDraw, ImageFont
F = "C:/Windows/Fonts/segoeuib.ttf"; FR = "C:/Windows/Fonts/segoeui.ttf"
def font(s, b=True): return ImageFont.truetype(F if b else FR, s)
def gradient(w, h, a, b):
    im = Image.new("RGB", (w, h)); px = im.load()
    for y in range(h):
        for x in range(w):
            t = (x / w * 0.5 + y / h * 0.5)
            px[x, y] = tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
    return im
def glyph_tween(d, box, col):
    x0, y0, x1, y1 = box; r0 = max(5, int((x1 - x0) / 14)); x0 += r0; x1 -= r0; y0 += r0; y1 -= r0; w = x1 - x0; h = y1 - y0
    pts = []
    for i in range(61):
        t = i / 60; e = t * t * (3 - 2 * t)
        pts.append((x0 + w * t, y1 - h * e))
    d.line(pts, fill=col, width=max(3, int(w / 22)), joint="curve")
    r = max(5, int(w / 14))
    for p in (pts[0], pts[-1]): d.ellipse((p[0]-r, p[1]-r, p[0]+r, p[1]+r), fill=col)
def glyph_di(d, box, col):
    x0, y0, x1, y1 = box; cx = (x0 + x1) / 2; w = x1 - x0; h = y1 - y0
    r = max(6, int(w / 11)); lw = max(3, int(w / 28))
    top = (cx, y0 + r); kids = [(x0 + r, y1 - r), (cx, y1 - r), (x1 - r, y1 - r)]
    for k in kids: d.line((top, k), fill=col, width=lw)
    for p in [top] + kids: d.ellipse((p[0]-r, p[1]-r, p[0]+r, p[1]+r), fill=col)
def make(name, title, sub, glyph, c1, c2, out):
    S = {"icon": (160, 160), "card": (420, 280), "cover": (1950, 1300)}
    for kind, (W, H) in S.items():
        K = 4 if kind != "cover" else 2
        w, h = W * K, H * K
        im = gradient(w, h, c1, c2); d = ImageDraw.Draw(im)
        if kind == "icon":
            glyph(d, (28 * K, 36 * K, 132 * K, 124 * K), (255, 255, 255))
            f = font(22 * K); tw = d.textlength("RD", font=f); d.text(((w - tw) / 2, 122 * K), "RD", font=f, fill=(255, 255, 255))
        else:
            gw = int(h * 0.42); gx = int(w * 0.07); gy = int(h * 0.29)
            glyph(d, (gx, gy, gx + gw, gy + int(gw * 0.78)), (255, 255, 255))
            tx = gx + gw + int(w * 0.05)
            d.text((tx, int(h * 0.30)), title, font=font(int(h * 0.15)), fill=(255, 255, 255))
            fs = int(h * 0.062)
            while d.textlength(sub, font=font(fs, False)) > w - tx - int(w * 0.09): fs -= 1
            d.text((tx, int(h * 0.52)), sub, font=font(fs, False), fill=(235, 240, 255))
            d.text((tx, int(h * 0.66)), "FREE  ·  Unity 6+  ·  Source code", font=font(int(h * 0.05), False), fill=(210, 220, 255))
        im.resize((W, H), Image.LANCZOS).save(f"{out}/{name}_{kind}.png")
import os
base = "C:/_DiskE/Projects/Unity"
for proj, title, sub, g, c1, c2 in [
    ("RD.Tween", "RD Tween", "Lightweight tween & animation library", glyph_tween, (24, 62, 140), (96, 52, 190)),
]:
    out = f"{base}/{proj}/AssetStore/Media"; os.makedirs(out, exist_ok=True); make(proj, title, sub, g, c1, c2, out)
