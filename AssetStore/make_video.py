# YouTube-ready trailer: title card + the raw showcase recording (Media/RD.Tween_showcase.mp4, 8 s per tab) with
# captions + end card. Output: Media/RD.Tween_trailer.mp4 (1080p60, H.264, silent).
# Usage: python make_video.py   (needs ffmpeg on PATH; record the raw video first, see Listing.md)
import os, subprocess, tempfile
from PIL import Image, ImageDraw
_here = os.path.dirname(os.path.abspath(__file__))
_src = open(os.path.join(_here, "make_art.py"), encoding="utf8").read()
exec(_src[:_src.index("import os")])  # gradient(), font(), glyph_tween()
MEDIA = os.path.join(_here, "Media")
RAW = os.path.join(MEDIA, "RD.Tween_showcase.mp4")
OUT = os.path.join(MEDIA, "RD.Tween_trailer.mp4")
C1, C2 = (24, 62, 140), (96, 52, 190)
W, H = 1920, 1080
TAB = 8.0
CAPTIONS = [
    "31 easing curves - every one a real tween",
    "Game UI motion from a few sequences",
    "Move, rotate, scale, jump, punch, shake",
    "Sequences with full playback control",
    "async / await with safe cancellation",
    "10,000 tweens in one scene",
]


def centered(d, y, text, f, fill):
    d.text(((W - d.textlength(text, font=f)) / 2, y), text, font=f, fill=fill)


def intro(path):
    im = gradient(W, H, C1, C2); d = ImageDraw.Draw(im)
    glyph_tween(d, (W // 2 - 110, 190, W // 2 + 110, 360), (255, 255, 255))
    centered(d, 400, "RD Tween", font(150), (255, 255, 255))
    centered(d, 590, "Tweens, sequences and async/await for Unity 6", font(52, False), (232, 238, 255))
    centered(d, 720, "FREE  ·  Full C# source  ·  Built-in, URP and HDRP", font(40, False), (210, 220, 255))
    im.save(path)


def outro(path):
    im = gradient(W, H, C1, C2); d = ImageDraw.Draw(im)
    centered(d, 330, "RD Tween", font(130), (255, 255, 255))
    centered(d, 500, "Free on the Unity Asset Store", font(60, False), (232, 238, 255))
    centered(d, 620, "31 easings  ·  sequences  ·  async/await  ·  full source", font(40, False), (210, 220, 255))
    im.save(path)


def esc(text):
    return text.replace(":", "\\:").replace("'", "")


def main():
    tmp = tempfile.mkdtemp()
    a, b = os.path.join(tmp, "intro.png"), os.path.join(tmp, "outro.png")
    intro(a); outro(b)
    fnt = "C\\:/Windows/Fonts/segoeuib.ttf"
    draw = []
    for i, text in enumerate(CAPTIONS):
        t0, t1 = i * TAB + 0.6, (i + 1) * TAB - 0.4
        draw.append(
            f"drawtext=fontfile='{fnt}':text='{esc(text)}':fontsize=34:fontcolor=white:box=1:boxcolor=0x0b1020@0.82:"
            f"boxborderw=22:x=w-text_w-60:y=48:enable='between(t,{t0},{t1})'")
    cap = ",".join(draw)
    fade_in = "fade=t=in:st=0:d=0.5"
    total_main = TAB * len(CAPTIONS)
    graph = (
        f"[0:v]scale={W}:{H},fps=60,format=yuv420p,fade=t=out:st=2.5:d=0.5[v0];"
        f"[1:v]scale={W}:{H},fps=60,format=yuv420p,{cap},fade=t=out:st={total_main - 0.5}:d=0.5,{fade_in}[v1];"
        f"[2:v]scale={W}:{H},fps=60,format=yuv420p,fade=t=in:st=0:d=0.5,fade=t=out:st=3.5:d=0.5[v2];"
        "[v0][v1][v2]concat=n=3:v=1:a=0[v]")
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error",
                    "-loop", "1", "-t", "3", "-i", a, "-i", RAW, "-loop", "1", "-t", "4", "-i", b,
                    "-filter_complex", graph, "-map", "[v]", "-c:v", "libx264", "-preset", "slow", "-crf", "17",
                    "-pix_fmt", "yuv420p", "-movflags", "+faststart", OUT], check=True)
    print(OUT)


if __name__ == "__main__":
    main()
