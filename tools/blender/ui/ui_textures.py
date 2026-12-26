"""Draws the flat textures of the interface (no Blender needed). usage: python3 ui_textures.py"""
import os, numpy as np
from PIL import Image, ImageDraw, ImageFilter
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/UI'); R = np.random.default_rng(1996)
def fbm(w, h, base=4, octs=5, k=.55, seed=0):
    g = np.random.default_rng(seed); a = np.zeros((h, w)); amp = 1; tot = 0
    for o in range(octs):
        n = base * 2 ** o; s = Image.fromarray((g.random((max(2, int(n * h / w)) + 1, n + 1)) * 255).astype('uint8')).resize((w, h), Image.BICUBIC); a += np.asarray(s) / 255 * amp; tot += amp; amp *= k
    return a / tot
def save(n, rgb, a=None, blur=0):
    rgb = np.clip(rgb, 0, 255).astype('uint8'); im = Image.fromarray(rgb if a is None else np.dstack([rgb, np.clip(a, 0, 255).astype('uint8')]), 'RGB' if a is None else 'RGBA'); im.save(os.path.join(OUT, n + '.png'), optimize=True)
def flat(h, w, c): return np.ones((h, w, 3)) * np.array(c)

def noise():
    v = R.normal(0, 1, (256, 256)); c = R.normal(0, 1, (256, 256, 3)); r = np.roll(v, 1, 1) * .5 + v; rgb = np.where(r[..., None] > 0, 255, 0) + c * 60; save('ui_sensor_noise', rgb, np.abs(r) * 95)
def scan():
    a = np.zeros((8, 8)); a[2:4] = 120; a[6:8] = 120; a[1] = a[5] = 50; save('ui_scanlines', np.zeros((8, 8, 3)), a)
def smudge():
    w, h = 820, 1744; a = np.zeros((h, w)); y, x = np.mgrid[0:h, 0:w]
    for cx, cy, r, ang in [(600, 1230, 74, .4), (390, 1330, 66, .1), (640, 760, 70, .5), (250, 1480, 62, -.2), (560, 420, 60, .7)]:
        dx, dy = (x - cx) * np.cos(ang) + (y - cy) * np.sin(ang), -(x - cx) * np.sin(ang) + (y - cy) * np.cos(ang); d = np.hypot(dx / r, dy / (r * 1.35)); ridge = .5 + .5 * np.sin(np.hypot(dx, (dy + r * .5) * .8) * 1.15 + fbm(w, h, 5, 2, seed=cx) * 8); a += np.clip(1 - d, 0, 1) ** .6 * (ridge * .75 + .25) * 30
    sw = fbm(w, h, 3, 4, seed=5); band = np.exp(-((x * .55 + y * .3 - 620) / 95) ** 2); a += band * np.clip(sw * 2 - .75, 0, 1) * 34; a *= .5 + fbm(w, h, 9, 3, seed=8); save('ui_phone_smudge', flat(h, w, (236, 240, 244)), a)
def paper():
    w = h = 1024; f = fbm(w, h, 60, 4, .8, 3); s = fbm(w, h, 3, 4, seed=4); g = R.normal(0, 1, (h, w)); y, x = np.mgrid[0:h, 0:w]; dark = np.clip((f - .47) * 60 + (s - .4) * 46, 0, 60) + np.abs(g) * 5
    for c, ax, k in [(.5, y / h, 1), (.335, x / w, .8), (.668, x / w, .8)]: d = (ax - c) * w; dark += np.exp(-(d / 1.6) ** 2) * 34 * k + np.exp(-np.abs(d) / 16) * 12 * (d > 0) * k; 
    e = np.minimum(np.minimum(x, w - x), np.minimum(y, h - y)); dark += np.clip(1 - e / 70, 0, 1) ** 2 * 60 * (.5 + s)
    r = np.hypot((x - 780), (y - 850) * 1.02); ring = np.exp(-((r - 118) / 5) ** 2) * np.clip(s * 3 - 1.05, 0, 1) + np.exp(-((r - 106) / 10) ** 2) * .3; dark += ring * 72
    save('ui_paper', flat(h, w, (92, 66, 34)), np.clip(dark, 0, 170))
def tear():
    w, h = 940, 236; g = np.random.default_rng(12); n = np.cumsum(g.normal(0, 1, w)); n = (n - np.linspace(n[0], n[-1], w)); line = np.linspace(214, 30, w) + n * 1.1 + g.normal(0, 1.4, w); y = np.arange(h)[:, None]; d = y - line[None]; edge = 9 + 6 * np.interp(np.arange(w), np.arange(0, w, 12), g.random(len(range(0, w, 12))))
    rgb = np.where((d < edge)[..., None], (250, 246, 236), (13, 11, 9)); a = np.clip(d * 200, 0, 255); save('ui_paper_tear', rgb, a)
def bezel():
    n = 1024; o = 225; ss = 2; m = Image.new('L', (n * ss, n * ss), 255); ImageDraw.Draw(m).rounded_rectangle((o * ss, o * ss, (n - o) * ss, (n - o) * ss), 24 * ss, fill=0); m = np.asarray(m.resize((n, n), Image.LANCZOS)).astype(float)
    y, x = np.mgrid[0:n, 0:n]; dx, dy = np.maximum(o - x, x - (n - o)), np.maximum(o - y, y - (n - o)); d = np.maximum(dx, dy); v = 22 + 8 * (fbm(n, n, 80, 2, seed=2) - .5); lip = np.clip(1 - np.abs(d - 9) / 9, 0, 1); top = (y < o) & (dy >= dx); bot = (y > n - o) & (dy >= dx); v = v + lip * np.where(top, 2, np.where(bot, 46, 22)) + np.clip(d - 60, 0, 200) * .05; v = np.where(d < 4, 6, v)
    save('ui_crt_bezel', np.dstack([v * 1.04, v, v * .93]), m)
def reflection():
    w, h = 560, 1020; im = Image.new('L', (w, h), 0); d = ImageDraw.Draw(im); d.ellipse((168, 80, 392, 424), fill=255); d.rectangle((258, 400, 302, 470), fill=255); d.polygon([(258, 452), (302, 452), (424, 528), (452, 1020), (108, 1020), (136, 528)], fill=255)
    m = np.asarray(im.filter(ImageFilter.GaussianBlur(17))) / 255.; y, x = np.mgrid[0:h, 0:w]; rim = np.clip(m * (1 - m) * 4, 0, 1); a = m * 34 + rim * 26; a *= np.clip((h - y) / 420, 0, 1); rgb = flat(h, w, (150, 166, 190)) * (.35 + rim[..., None] * .65)
    for ex in (233, 327):
        r = np.hypot(x - ex, y - 262); g = np.exp(-(r / 5.5) ** 2) + np.exp(-r / 16) * .4; g = np.clip(g, 0, 1); rgb = rgb * (1 - g[..., None]) + np.array((255, 40, 28)) * g[..., None]; a = np.maximum(a, g * 235)
    save('ui_reflection', rgb, a)
def normal():
    """The Normal album: a bed sheet, a lamp behind it, a boy doing magic for a camera on a shelf."""
    w, h = 960, 720; Y, X = np.mgrid[0:h, 0:w]
    for i in range(1, 5):
        g = np.random.default_rng(40 + i); f = fbm(w, h, 14, 2, seed=i)[:1].repeat(h, 0); folds = np.sin(X * .035 + np.sin(X * .011 + i) * 3 + (Y / h) * .6) * .5 + .5; lx, ly = 520 + i * 8, 330; lamp = np.exp(-(np.hypot((X - lx) / 1.15, Y - ly) / 235) ** 2); lum = .1 + lamp * .95 * (.74 + .26 * folds) + folds * .05
        sh = Image.new('L', (w, h), 0); d = ImageDraw.Draw(sh); cx, up = 500, 0
        def limb(*p, t=34): d.line(p, fill=255, width=t, joint='curve'); [d.ellipse((a - t / 2, b - t / 2, a + t / 2, b + t / 2), fill=255) for a, b in p]
        lean = [0, -14, 10, 26][i - 1]; hx = cx + lean; d.ellipse((hx - 52, 262, hx + 52, 384), fill=255); [d.polygon([(hx - 48 + k * 19, 286), (hx - 36 + k * 19 + g.integers(-7, 8), 246 + g.integers(-6, 6)), (hx - 24 + k * 19, 290)], fill=255) for k in range(5)]
        d.rectangle((hx - 17, 374, hx + 17, 412), fill=255); d.polygon([(hx - 74, 412), (hx + 74, 412), (hx + 92, 720), (hx - 92, 720)], fill=255); d.polygon([(hx - 70, 408), (hx - 170, 720), (hx + 170, 720), (hx + 70, 408)], fill=235)  # a towel as a cape
        if i == 1: limb((hx - 66, 430), (hx - 140, 490), (hx - 168, 424)); limb((hx + 66, 430), (hx + 136, 486), (hx + 178, 416)); d.line((hx + 178, 416, hx + 246, 340), fill=255, width=9)
        if i == 2: limb((hx - 66, 430), (hx - 128, 372), (hx - 118, 282)); limb((hx + 66, 430), (hx + 120, 366), (hx + 96, 270)); d.polygon([(hx - 62, 262), (hx + 62, 262), (hx + 50, 164), (hx - 50, 164)], fill=255); d.rectangle((hx - 92, 252, hx + 92, 266), fill=255)
        if i == 3: limb((hx - 66, 430), (hx - 146, 476), (hx - 208, 448)); limb((hx + 66, 430), (hx + 146, 440), (hx + 214, 400)); [d.polygon([(hx - 200 + k * 58, 440 - np.sin(k / 7 * 3.14) * 150), (hx - 176 + k * 58, 426 - np.sin(k / 7 * 3.14) * 150), (hx - 160 + k * 58, 462 - np.sin(k / 7 * 3.14) * 150), (hx - 184 + k * 58, 474 - np.sin(k / 7 * 3.14) * 150)], fill=255) for k in range(8)]
        if i == 4: limb((hx - 66, 430), (hx - 130, 498), (hx - 98, 560)); limb((hx + 66, 430), (hx + 160, 420), (hx + 238, 360), t=36)
        s = np.asarray(sh.filter(ImageFilter.GaussianBlur([7, 7, 8, 13][i - 1]))) / 255.; lum = lum * (1 - s * .86)
        if i == 4: lum = lum * (1 - np.clip((X - 690) / 170, 0, 1) * .85); hand = np.exp(-(((X - 900) / 150) ** 2 + ((Y - 520) / 260) ** 2) * 1.6); lum *= 1 - hand  # someone reaches for the camera
        rail = (Y < 46); lum = np.where(rail, .05 + f * .03, lum); lum *= np.where(np.abs(X - 40 - f * 30) < 26, .4, 1)
        rgb = np.dstack([lum ** .85 * 255, lum ** 1.15 * 206, lum ** 1.6 * 146]); rgb = rgb * .93 + np.array((16, 13, 22)); im = np.asarray(Image.fromarray(np.clip(rgb, 0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.4))).astype(float); im = im.copy()
        im[..., 0] = np.roll(im[..., 0], 4, 1); im[..., 2] = np.roll(im[..., 2], -3, 1); im += np.repeat(g.normal(0, 1, (h, w // 3, 1)), 3, 1)[:, :w] * 7 + g.normal(0, 4, (h, w, 1)); im[::2] *= .95
        for _ in range(3): yy = int(g.integers(500, 715)); im[yy:yy + 2, int(g.integers(0, 500)):][:, :int(g.integers(80, 400))] += 70
        Image.fromarray(np.clip(im, 0, 255).astype('uint8')).save(os.path.join(OUT, f'ui_gallery_normal_{i}.jpg'), quality=90)
if __name__ == '__main__':
    for fn in (noise, scan, smudge, paper, tear, bezel, reflection, normal): fn()
