"""Flat decals (own drawings) rendered with PIL, sampled by the texture baker."""
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import map_coordinates
FONT = '/usr/share/fonts/opentype/inter/Inter-Black.otf'; FONTB = '/usr/share/fonts/opentype/inter/Inter-Bold.otf'
def _im(n=512): return Image.new('RGBA', (n, n), (0, 0, 0, 0))
def font(sz, f=FONT):
    try: return ImageFont.truetype(f, sz)
    except OSError: return ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', sz)
def text(d, xy, t, sz, col, f=FONT): d.text(xy, t, font=font(sz, f), fill=col, anchor='mm')
CREAM = (246, 238, 222, 255)
def camera():
    im = _im(); d = ImageDraw.Draw(im)
    d.rounded_rectangle((70, 150, 442, 404), 54, fill=CREAM); d.rounded_rectangle((176, 104, 336, 190), 26, fill=CREAM)
    d.ellipse((166, 186, 346, 366), fill=(196, 38, 43, 255)); d.ellipse((190, 210, 322, 342), fill=CREAM); d.ellipse((216, 236, 296, 316), fill=(196, 38, 43, 255)); d.ellipse((226, 246, 252, 272), fill=CREAM)
    d.ellipse((376, 184, 408, 216), fill=(196, 38, 43, 255)); return im
def play():
    im = _im(); d = ImageDraw.Draw(im); d.ellipse((40, 40, 472, 472), fill=(224, 138, 52, 255)); d.ellipse((66, 66, 446, 446), outline=CREAM, width=12)
    d.polygon([(200, 160), (200, 352), (360, 256)], fill=CREAM); return im
def seven():
    im = _im(); d = ImageDraw.Draw(im); text(d, (256, 262), '7', 470, (176, 28, 34, 255)); return im
def sash():
    im = Image.new('RGBA', (2048, 256), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    text(d, (1024, 132), 'THE  LIVING  WINDOW   1996', 118, (176, 28, 34, 255)); return im
def moon():
    im = _im(); d = ImageDraw.Draw(im); d.ellipse((96, 60, 416, 380), fill=(120, 226, 214, 255)); d.ellipse((186, 30, 470, 314), fill=(0, 0, 0, 0)); text(d, (256, 440), 'AFTER DARK', 74, (120, 226, 214, 255)); return im
def star():
    im = _im(); d = ImageDraw.Draw(im); import math
    P = [(256 + (220 if i % 2 == 0 else 96) * math.sin(i * math.pi / 5), 262 - (220 if i % 2 == 0 else 96) * math.cos(i * math.pi / 5)) for i in range(10)]; d.polygon(P, fill=(255, 255, 255, 255)); return im
def badge():
    im = _im(); d = ImageDraw.Draw(im); d.rounded_rectangle((60, 130, 452, 382), 30, fill=(245, 245, 245, 255)); d.rectangle((60, 130, 452, 200), fill=(52, 104, 160, 255)); d.ellipse((90, 230, 180, 330), fill=(200, 150, 120, 255)); d.rectangle((210, 240, 420, 262), fill=(60, 60, 70, 255)); d.rectangle((210, 290, 370, 308), fill=(140, 140, 150, 255)); return im
_c = {}
def load(n):
    if n not in _c:
        a = np.asarray(globals()[n]().transpose(Image.FLIP_TOP_BOTTOM), np.float32) / 255; _c[n] = a
    return _c[n]
def sample(a, u, v):
    "returns alpha, rgb (outside 0..1 -> alpha 0). v up."
    h, w = a.shape[:2]; X = [v * h - .5, u * w - .5]; ch = [map_coordinates(a[..., i], X, order=1, mode='constant', cval=0) for i in range(4)]
    al = ch[3]; rgb = np.stack(ch[:3], 1) / np.maximum(al, 1e-3)[:, None]; return al, np.clip(rgb, 0, 1)
