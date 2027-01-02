#!/usr/bin/env python3
"""Textures of the second wave (Bellamy's Home, East Wing, Level P): CC0 fabrics from Poly Haven, painted surfaces and prints drawn here.
usage: w2_home_tex.py [all|fetch|paint|prints|emi] [cache_dir] [--portrait group.png]   -> Textures/T_w2_*, w2_home_uv.json, own section in docs/tech/credits-props.md"""
import os, sys, io, json, math, random, urllib.request
import numpy as np
from PIL import Image, ImageFilter, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
ROOT = os.path.join(HERE, '..', '..', '..'); OUT = os.path.join(ROOT, 'game/Assets/Art/Props/Textures'); UVF = os.path.join(HERE, 'w2_home_uv.json')
from pdraw import Cv, hx, age
# name: (Poly Haven asset, tint = grey-scale albedo multiplied by the material colour | keep, size, used for)
SRC = dict(cord=('ribbed_corduroy', 'tint', 512, 'sofas and armchairs'), tweed=('wool_boucle', 'keep', 512, 'tweed armchair, throws'), linen=('rough_linen', 'tint', 512, 'bed linen, curtains, tablecloths'),
           gingham=('gingham_check', 'keep', 512, 'bunk beds, tent'), velour=('velour_velvet', 'tint', 512, 'car seats, valances'))
def get(url, f):
    if not os.path.exists(f): open(f, 'wb').write(urllib.request.urlopen(urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'}), timeout=120).read())
    return Image.open(f)
def save_ms(name, smooth, metal=None, size=512):
    s = np.clip(smooth, 0, 1); m = np.zeros_like(s) if metal is None else np.clip(metal, 0, 1); a = (np.dstack([m, m, m, s]) * 255).astype(np.uint8); Image.fromarray(a, 'RGBA').resize((size, size), Image.LANCZOS).save(f'{OUT}/T_w2_{name}_MS.png', optimize=True)
def save_n(name, h, k, q=92):
    """height in metres-ish * k -> OpenGL normal map (Y up)"""
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * k; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * k; n = np.dstack([-dx, dy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).round().astype(np.uint8)).save(f'{OUT}/T_w2_{name}_N.jpg', quality=q)
def save_a(name, rgb, q=90): Image.fromarray((np.clip(rgb, 0, 1) * 255).round().astype(np.uint8)).save(f'{OUT}/T_w2_{name}_A.jpg', quality=q)
def fetch(cache):
    os.makedirs(cache, exist_ok=True)
    for n, (a, mode, sz, _) in SRC.items():
        man = json.load(open(f'{cache}/{a}.json')) if os.path.exists(f'{cache}/{a}.json') else json.load(urllib.request.urlopen(urllib.request.Request(f'https://api.polyhaven.com/files/{a}', headers={'User-Agent': 'Mozilla/5.0'}), timeout=60)); json.dump(man, open(f'{cache}/{a}.json', 'w'))
        def im(*keys):
            for k in man:
                if k.lower() in keys and '1k' in man[k] and 'jpg' in man[k]['1k']: return get(man[k]['1k']['jpg']['url'], f'{cache}/{a}_{k}.jpg').convert('RGB').resize((sz, sz), Image.LANCZOS)
        cols = [k for k in man if k.lower().startswith(('diffuse', 'col'))]; A = np.asarray(im(cols[0].lower()), np.float32) / 255; ao = im('ao')
        if ao is not None: A = A * (.45 + .55 * np.asarray(ao, np.float32) / 255)
        if mode == 'tint': g = A @ np.array([.3, .59, .11], np.float32); g = np.clip(.93 + (g / np.percentile(g, 85) * .93 - .93) * 1., 0, 1); A = np.repeat(g[..., None], 3, 2)
        elif n == 'tweed': m = A.mean((0, 1)); A = np.clip(m + (A - m) * .75, 0, 1) * 1.15
        save_a(n, A); im('nor_gl').save(f'{OUT}/T_w2_{n}_N.jpg', quality=92); r = im('rough'); save_ms(n, 1 - np.asarray(r, np.float32)[..., 0] / 255 if r is not None else np.full((sz, sz), .15)); print(n, a, cols[0], flush=True)
# ------------------------------------------------------------------ painted surfaces
def tile_noise(n, size, seed, oct=4, per=.5):
    """periodic value noise 0..1"""
    r = np.random.default_rng(seed); out = np.zeros((size, size), np.float32); amp = 1; tot = 0
    for o in range(oct):
        g = r.random((n, n)).astype(np.float32); x = np.arange(size) / size * n; i = x.astype(int); f = x - i; f = f * f * (3 - 2 * f); a, b = g[i][:, i], g[i][:, (i + 1) % n]; c, d = g[(i + 1) % n][:, i], g[(i + 1) % n][:, (i + 1) % n]; fx, fy = f[None, :], f[:, None]
        out += amp * ((a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy); tot += amp; amp *= per; n *= 2
    out /= tot; lo, hi = np.percentile(out, (1, 99)); return np.clip((out - lo) / (hi - lo), 0, 1)
def blur(a, r):
    """periodic gaussian"""
    n = int(r * 3) + 1; k = np.exp(-.5 * (np.arange(-n, n + 1) / r) ** 2); k /= k.sum()
    for ax in (0, 1): a = sum(w * np.roll(a, i, ax) for w, i in zip(k, range(-n, n + 1)))
    return a.astype(np.float32)
def rgbf(h): return np.array(hx(h)[:3], np.float32) / 255
def lerp(a, b, t): return a * (1 - t[..., None]) + b * t[..., None]
def paint_sheet(name='sheet', base='D9D3C6', dirt='9C8F78', seed=3, folds=(5, 6), S=1024, crease=1.0):
    """one whole dust sheet, 0..1: fold lines from thirty years in a cupboard, dust on top, tea-coloured water rings"""
    y, x = np.mgrid[0:S, 0:S].astype(np.float32) / S; h = tile_noise(5, S, seed, 5) * .5; w = tile_noise(9, S, seed + 1, 3) * .010; col = np.ones((S, S, 3), np.float32) * rgbf(base); sh = np.zeros((S, S), np.float32)
    for ax, n in ((x, folds[0]), (y, folds[1])):
        for i in range(1, n): d = (ax - i / n + w - .005) * S; s = 1 if (i % 2) else -1; k = np.exp(-(d / 5) ** 2) * (.55 + .45 * tile_noise(12, S, seed + 7 * i + n, 2)); h += s * k * .55 * crease; sh += np.exp(-(d / 2.2) ** 2) * .5
    q = tile_noise(4, S, seed + 20, 6, .6); col = lerp(col, rgbf(dirt), np.clip((q - .52) * 1.1, 0, .30)); col *= (1 - sh * .10)[..., None]; r = random.Random(seed)
    for _ in range(5):   # water rings
        cx, cy, R = r.random(), r.random(), r.uniform(.03, .10); d = np.hypot(x - cx, y - cy) * (1 + (tile_noise(7, S, seed + 40, 3) - .5) * .5); ring = np.exp(-((d - R) / .004) ** 2) * .30 + (d < R) * .07; col = lerp(col, rgbf('8A6B45'), np.clip(ring, 0, 1) * r.uniform(.4, 1))
    e = np.minimum(np.minimum(x, 1 - x), np.minimum(y, 1 - y)); hem = np.exp(-((e - .012) / .0018) ** 2); h -= hem * .5; col *= (1 - hem * .22)[..., None]; col += (np.random.default_rng(seed).random((S, S, 1)).astype(np.float32) - .5) * .035
    save_a(name, col); save_n(name, blur(h, 1.0), 9 if name == 'sheet' else 7); save_ms(name, .10 + .06 * q if name == 'sheet' else .42 + .2 * q)
def paint_quilt():
    S = 512; y, x = np.mgrid[0:S, 0:S].astype(np.float32) / S; n = 4; u = (x + y) * n; v = (x - y) * n; a = np.abs(np.sin(np.pi * u)); b = np.abs(np.sin(np.pi * v)); puff = (np.minimum(a, 1) * np.minimum(b, 1)) ** .42; h = puff * 9 + tile_noise(16, S, 5, 3) * 1.6 * (1 - puff); st = np.clip(1 - np.minimum(a, b) * 14, 0, 1)
    save_a('quilt', np.repeat((.96 - .20 * st - .05 * (1 - puff) + (tile_noise(40, S, 6, 2) - .5) * .05)[..., None], 3, 2)); save_n('quilt', blur(h, 1.6), .34); save_ms('quilt', .10 + .08 * puff)
def paint_floral():
    """a faded chintz: roses and leaves, brushed, wallpaper of somebody's grandmother"""
    S = 1024; c = Cv(S, S, 'D9CDB4', 1); r = random.Random(11)
    def wrap(fn, x, y):
        for dx in (-S, 0, S):
            for dy in (-S, 0, S):
                if -150 < x + dx < S + 150 and -150 < y + dy < S + 150: fn(x + dx, y + dy)
    def leaf(x, y, a, L, col):
        p = [(x + math.cos(a) * L * t - math.sin(a) * L * .23 * math.sin(math.pi * t) * s, y + math.sin(a) * L * t + math.cos(a) * L * .23 * math.sin(math.pi * t) * s) for s, ts in ((1, range(0, 11)), (-1, range(10, -1, -1))) for t in (k / 10 for k in ts)]; c.poly(p, col); c.line([(x, y), (x + math.cos(a) * L * .9, y + math.sin(a) * L * .9)], '8C9070', 2)
    def rose(x, y, R, seed, pal):
        q = random.Random(seed); [leaf(x + math.cos(a) * R * .6, y + math.sin(a) * R * .6, a + q.uniform(-.4, .4), R * q.uniform(.9, 1.35), q.choice(('7C8662', '6B7855', '949B78'))) for a in (q.random() * 6.3 for _ in range(5))]
        for k, n in ((1.0, 7), (.78, 6), (.56, 5), (.34, 4)):
            for i in range(n):
                a = 6.283 * i / n + k * 5 + q.random() * .3; px, py = x + math.cos(a) * R * k * .52, y + math.sin(a) * R * k * .52; t = 1 - k; rr = R * (.52 * k + .06); c.ell(px, py, rr * 1.06, rr, pal[0]); c.ell(px - math.cos(a) * rr * .10, py - math.sin(a) * rr * .10, rr * .92, rr * .86, pal[1] if k > .5 else pal[2]); c.ell(px + math.cos(a) * rr * .30, py + math.sin(a) * rr * .30, rr * .55, rr * .45, pal[3])
        c.ell(x, y, R * .16, R * .14, pal[0]); c.ell(x + 2, y + 1, R * .09, R * .08, pal[2])
    P1 = ('8E4A4C', 'B9777A', 'A25F62', 'D3A09C'); P2 = ('A8825E', 'D8B48C', 'C39A70', 'E9D3B0'); pts = [(170, 190, 92, P1), (560, 120, 66, P2), (850, 330, 96, P1), (420, 470, 78, P2), (690, 640, 88, P1), (160, 680, 74, P2), (420, 850, 94, P1), (900, 850, 70, P2), (60, 960, 46, P1), (330, 280, 40, P1), (990, 80, 48, P2), (560, 960, 38, P2), (640, 330, 36, P2)]
    for i in range(46): x, y, a = r.random() * S, r.random() * S, r.random() * 6.3; L = r.uniform(30, 62); col = r.choice(('A3A686', '8D9470', 'B4B294')); wrap(lambda X, Y: leaf(X, Y, a, L, col), x, y)
    for i in range(70): x, y = r.random() * S, r.random() * S; q = r.choice(('B98A80', 'A9AC8C', 'C7A982')); wrap(lambda X, Y: [c.ell(X + math.cos(k * 1.257) * 6, Y + math.sin(k * 1.257) * 6, 5, 5, q) for k in range(5)], x, y)
    for i, (x, y, R, pal) in enumerate(pts): wrap(lambda X, Y: rose(X, Y, R, i, pal), x, y)
    a = np.asarray(c.done().convert('RGB'), np.float32) / 255; n = tile_noise(8, S, 2, 6, .65); a = a * (.90 + .16 * n[..., None]); weave = (np.indices((S, S)).sum(0) % 4 < 2) * .03; a = np.clip(a * .97 + .02 + weave[..., None] - .015, 0, 1); m = np.array([.78, .72, .61]); a = a * .60 + m * .40 * (.35 + .65 * a.mean(2, keepdims=True) / .72)
    A = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.6)); A.save(f'{OUT}/T_w2_floral_A.jpg', quality=88)
def paint_blocks():
    """concrete blocks 40 x 20 cm, 3.2 m a tile; two coats of grey-green paint, roller texture, runs, mortar that shows through"""
    S = 1024; y, x = np.mgrid[0:S, 0:S].astype(np.float32) / S; nx, ny = 8, 16; row = np.floor(y * ny); u = (x * nx + .5 * (row % 2)) % nx; v = y * ny - row; fx = u - np.floor(u); wob = (tile_noise(24, S, 4, 3) - .5) * .03; ex = np.minimum(fx, 1 - fx) * .4 + wob * .4; ey = np.minimum(v, 1 - v) * .2 + wob * .2; e = np.minimum(ex, ey); j = np.clip(1 - e / .0075, 0, 1)
    rid = (np.floor(u) * 31 + row * 17).astype(int); rr = np.random.default_rng(8).random(4096).astype(np.float32)[rid % 4096]; pore = tile_noise(160, S, 5, 2); big = tile_noise(3, S, 6, 6, .6); h = -j * 7 + pore * 1.6 + tile_noise(40, S, 7, 3) * 1.2 + rr * 1.0
    col = np.ones((S, S, 3), np.float32) * rgbf('A9AA9C'); col *= (.93 + .09 * rr + .08 * (big - .5))[..., None]; under = np.clip((pore - .80) * 5, 0, 1) * np.clip((big - .35) * 3, 0, 1); col = lerp(col, rgbf('77736A'), under * .7); col = lerp(col, rgbf('66635A'), j * .42)
    run = np.zeros((S, S), np.float32); g = np.random.default_rng(3)
    for _ in range(16): cx, y0, L, w = g.random(), g.random(), g.uniform(.05, .28), g.uniform(.0012, .0035); d = np.abs((x - cx + .5) % 1 - .5); t = ((y - y0) % 1) / L; run = np.maximum(run, np.exp(-(d / w) ** 2) * (t < 1) * (1 - t))
    col = lerp(col, rgbf('6E5F49'), run * .45); save_a('blocks', col); save_n('blocks', blur(h, .7), .50); save_ms('blocks', .26 + .14 * big - j * .15 - under * .1)
def paint_mosaic():
    S = 512; n = 20; y, x = np.mgrid[0:S, 0:S].astype(np.float32) / S; i, k = np.floor(x * n), np.floor(y * n); fx, fy = x * n - i, y * n - k; e = np.minimum(np.minimum(fx, 1 - fx), np.minimum(fy, 1 - fy)); g = np.clip(1 - (e - .035) / .05, 0, 1); id_ = (i * 53 + k * 97).astype(int); R = np.random.default_rng(2); q = R.random(4096)[id_ % 2207].astype(np.float32); q2 = R.random(4096)[id_ % 1871].astype(np.float32)
    P = np.array([rgbf(c) for c in ('4E8482', '5F9490', '3F706F', '76A39B', '8FB0A5', '47797E')]); col = P[(q * 5.99).astype(int)] * (.90 + .16 * q2)[..., None]; cloud = tile_noise(4, S, 9, 5, .6); lime = np.clip((cloud - .30) * .45, .04, .26); col = lerp(col, rgbf('CFC8B4'), lime * (.55 + .45 * tile_noise(30, S, 10, 3))); col = lerp(col, rgbf('8B8474'), g * .9)
    tilt = ((fx - .5) * (q - .5) + (fy - .5) * (q2 - .5)); h = -g * 4 + tilt * 3; save_a('mosaic', col); save_n('mosaic', blur(h, .5), .55); save_ms('mosaic', (.82 - lime * .75) * (1 - g) + .15 * g)
def paint_backdrop():
    """painted muslin: a park in October, out of focus, as every portrait studio had it"""
    W, H = 1024, 896; r = np.random.default_rng(5); y, x = np.mgrid[0:H, 0:W].astype(np.float32); y /= H; x /= W; a = lerp(np.ones((H, W, 3), np.float32) * rgbf('C9B98F'), rgbf('8A6F4B'), np.clip((y - .1) * 1.05, 0, 1)); im = Image.fromarray((a * 255).astype(np.uint8)); cols = ['B8752F', 'C98F3C', '9A4F27', '7E3B22', 'D2A650', '8B7A3C', '6B5A30', 'A8632B', 'DDB766']
    for layer, (n, s0, s1, bl) in enumerate(((160, 60, 120, 26), (260, 30, 66, 16), (420, 12, 30, 10), (420, 6, 14, 8))):
        L = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(L)
        for t in range((3, 4, 3, 0)[layer]): px = (r.random() if layer else (t + .5) / 3 + r.uniform(-.1, .1)) * W; w = (34, 22, 12, 6)[layer] * r.uniform(.7, 1.3); d.polygon([(px - w, H), (px + w, H), (px + w * .45 + r.uniform(-30, 30), 0), (px - w * .45 + r.uniform(-30, 30), 0)], fill=(*[int(c * 255) for c in rgbf('4C3826')], 190))
        for _ in range(n):
            cx, cy = r.random() * W, (r.beta(1.6, 2.2) if layer < 3 else r.random() ** .5) * H * (.98 if layer < 3 else 1); s = r.uniform(s0, s1); c = rgbf(cols[r.integers(len(cols))]); d.ellipse([cx - s, cy - s * .75, cx + s, cy + s * .75], fill=(*[int(v * 255) for v in c], int(r.uniform(110, 210))))
        im.paste(L.convert('RGB'), (0, 0), L.split()[3]); im = im.filter(ImageFilter.GaussianBlur(bl))
    a = np.asarray(im, np.float32) / 255; n = np.asarray(Image.fromarray((tile_noise(3, 1024, 4, 7, .65) * 255).astype(np.uint8)).resize((W, H)), np.float32) / 255; vig = 1 - .55 * np.clip(np.hypot((x - .5) * 1.1, (y - .42) * 1.0) - .18, 0, 1); a = a * (.80 + .30 * n[..., None]) * vig[..., None]; a = (a * .68 + a.mean(2, keepdims=True) * .32) * .92
    a += (r.random((H, W, 1)).astype(np.float32) - .5) * .03; Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((1024, 1024), Image.LANCZOS).save(f'{OUT}/T_w2_backdrop_A.jpg', quality=88)
def paint():
    paint_sheet(); paint_sheet('tarp', '5E6B62', '8D8A78', 21, (7, 6), crease=1.3); paint_quilt(); paint_floral(); paint_blocks(); paint_mosaic(); paint_backdrop(); print('painted', flush=True)
# ------------------------------------------------------------------ prints
WINE, CRM, INK, RED, GOLD = '5E1A2B', 'F1E8D6', '2A2620', 'B3261E', 'A07A35'
ROOMS = ['Master bedroom', 'Double bedroom', 'Dressing room', 'Bathroom', 'Kitchen with island', 'Bunk room', 'Corner sofa', 'Dining room', 'Study', "Grandma's parlour", "Children's room", 'Loft bed', 'Garden', "Teenager's room", 'Guest room', 'Nursery', 'Home cinema', 'Utility room', 'Hall with coats', 'Your room here']
TOTAL = [1249, 899, 1099, 1449, 2190, 649, 1299, 1580, 729, 840, 455, 519, 899, 312, 588, 476, 1890, 965, 379, 0]
TAGS = [('MERIDEN', 'double bed, oak', 399, 249), ('HARTLEY', 'corner sofa', 899, 499), ('WREN', 'armchair', 329, 149), ('ALDER', 'wardrobe, 4 doors', 449, 219), ('COVE', 'bath, enamel', 389, 229), ('PIP', 'loft bed, pine', 279, 139), ('SUNDAY', 'dining table', 549, 299), ('27 INCH', 'television', 349, 99), ('BRAMBLE', 'garden shed', 460, 240), ('MOTHWING', 'cot', 189, 89), ('SPIN 900', 'washer', 429, 279), ('NOOK', 'bookcase', 119, 49), ('PIP', 'bunk bed, pine', 299, 149), ('FERN', 'garden table', 99, 39), ('ELM', 'kitchen island', 890, 490), ('ICE 20', 'chest freezer', 329, 179), ('POLAR', 'fridge', 499, 289), ('LOW', 'television bench', 159, 69), ('HILDA', 'iron bed', 259, 129), ('RAIN', 'shower, complete', 689, 399)]
def logo(c, x, y, s, col=WINE, sub=True):
    c.txt(x, y, "Bellamy's", s, col, 'serifit'); sub and c.txt(x, y + s * .62, 'H O M E', s * .24, col, 'bold')
def crowd_noise(im, amt=.35, seed=1): return age(im, amt, seed, folds=False)
def atlas_prints(portrait):
    R = {}
    def add(n, c, a=.35, folds=False): R[n] = age(c.done(), a, len(R) + 3, folds=folds) if a else c.done().convert('RGBA')
    for i, (n, d, p0, p1) in enumerate(TAGS):
        c = Cv(120, 196, 'F4EEDF'); c.ell(60, 14, 6, 6, '6A6050'); c.ell(60, 14, 3, 3, '2A2620'); logo(c, 60, 40, 23); c.line([(14, 62), (106, 62)], WINE, 1); c.txt(60, 76, n, 15, INK, 'bold', fit=104); c.txt(60, 92, d, 11, INK, 'reg', fit=104); c.txt(60, 114, f'${p0}', 19, '7A7466', 'med'); c.line([(36, 118), (86, 110)], RED, 2.2); c.rect(8, 128, 104, 56, RED, 3); c.txt(60, 137, 'LAST DAYS', 10, 'FFFFFF', 'bold', sp=1); c.txt(60, 163, f'${p1}', 36, 'FFFFFF', 'black', fit=98); add(f'w2_tag_{i+1}', c, .3)
    for i, (n, t) in enumerate(zip(ROOMS, TOTAL)):
        c = Cv(230, 320, CRM); c.rect(0, 0, 230, 66, WINE); logo(c, 115, 24, 34, 'F1E8D6'); c.txt(115, 142, str(i + 1), 128, WINE, 'serif'); c.txt(115, 222, n.upper(), 21, INK, 'bold', fit=205); c.line([(30, 240), (200, 240)], GOLD, 1.5)
        if i < 19: c.txt(115, 257, 'the whole room, as you see it', 13, INK, 'serifr', fit=200); c.txt(115, 288, f'${t:,}', 38, RED, 'black')
        else: c.txt(115, 262, 'tell us what you need,', 14, INK, 'serifr'); c.txt(115, 282, 'we will build it by Sunday', 14, INK, 'serifr')
        add(f'w2_room_{i+1}', c, .4); q = R[f'w2_room_{i+1}']; R[f'w2_room_{i+1}'] = q.resize((200, 278), Image.LANCZOS)
    # plan of the floor (hanging board): true positions of the twenty rooms
    rect = [(-19.7, -52, -14, -46.5), (-19.7, -46.5, -14, -41), (-12, -46.5, -5, -41), (-12, -52, -5, -46.5), (-31, -46.5, -25.3, -41), (-25.3, -52, -19.7, -46.5), (-31, -33, -24, -27), (-31, -39, -24, -33), (-25.3, -46.5, -19.7, -41), (-12, -39, -5, -33), (-5, -46.5, 0, -41), (0, -46.5, 5, -41), (-31, -52, -25.3, -46.5), (-19, -39, -14, -33), (-5, -52, 0, -46.5), (5, -46.5, 9, -41), (0, -52, 9, -46.5), (-12, -33, -5, -27), (-19, -33, -14, -27), (-5, -39, 9, -36)]
    c = Cv(620, 512, CRM); c.rect(0, 0, 620, 70, WINE); logo(c, 116, 26, 36, 'F1E8D6'); c.txt(400, 36, 'Twenty rooms. Come in, sit down.', 21, 'F1E8D6', 'serifit', fit=370); k = 14.2
    for i, (x0, z0, x1, z1) in enumerate(rect): c.rect(26 + (x0 + 31) * k, 92 + (z0 + 52) * k, (x1 - x0) * k, (z1 - z0) * k, 'E3D6BC' if i != 19 else CRM, 0, '6A6050', 1.4); c.txt(26 + ((x0 + x1) / 2 + 31) * k, 92 + ((z0 + z1) / 2 + 52) * k, str(i + 1), 24, WINE, 'serif')
    c.txt(26 + 9.5 * k, 300, 'stairs', 15, INK, 'serifit'); c.txt(26 + 9.5 * k, 320, 'down', 15, INK, 'serifit'); c.txt(310, 480, 'PLEASE DO NOT SLEEP IN THE BEDS', 19, INK, 'bold', sp=1); add('w2_floorplan', c, .45, True)
    c = Cv(900, 170, 'E9E2D0'); c.txt(450, 82, 'YOUR ROOM HERE!', 104, WINE, 'black', fit=860); add('w2_yourroom', c, .6)
    # appliances
    c = Cv(420, 84, 'E7E5DE'); c.txt(10, 22, 'Lindqvist', 20, '4A4A48', 'serifit', 'lm'); c.txt(10, 50, 'SPIN 900', 12, '4A4A48', 'bold', 'lm'); [c.txt(330 + 58 * math.cos(math.radians(a)), 42 - 34 * math.sin(math.radians(a)), t, 9, '4A4A48', 'med') for a, t in ((150, '40'), (110, '60'), (70, '95'), (30, 'WOOL'), (-20, 'SPIN'), (200, 'OFF'))]; [c.rect(126 + i * 38, 50, 26, 5, '9A9890', 2) for i in range(4)]; [c.txt(139 + i * 38, 64, t, 8, '4A4A48', 'med') for i, t in enumerate(('START', 'RINSE', 'HALF', 'DOOR'))]; add('w2_washer', c, .15)
    c = Cv(150, 190, 'E3C53A'); c.rect(6, 6, 138, 178, None, 0, INK, 2); c.txt(75, 26, 'ENERGY USE', 17, INK, 'black', fit=130); c.txt(75, 78, '412', 52, INK, 'black'); c.txt(75, 110, 'kWh a year', 14, INK, 'bold'); c.rect(20, 132, 110, 8, INK); c.poly([(70, 128), (82, 128), (76, 140)], RED); c.txt(75, 160, 'less than most', 12, INK, 'med'); add('w2_energy', c, .3)
    c = Cv(150, 190, 'F2EDE0'); c.poly([(20, 96), (75, 44), (130, 96)], 'B4453C'); c.rect(30, 96, 90, 64, 'E6D7A8'); c.rect(64, 118, 24, 42, '6B7B94'); c.ell(120, 32, 13, 13, 'E7B93C'); [c.line([(12 + i * 12, 164), (9 + i * 12, 178)], '6D8B57', 3) for i in range(12)]; c.txt(75, 180, 'for mom', 15, '46608A', 'hand'); add('w2_drawing', c, .5)
    c = Cv(460, 270, '30404F'); c.grad('D98E5A', '3F4E66'); c.ell(230, 150, 30, 30, 'F3D9A0'); c.rect(0, 160, 460, 110, '36475A'); [c.line([(230 - 60 - i * 6, 168 + i * 9), (230 + 60 + i * 6, 168 + i * 9)], 'C99A72', 2) for i in range(9)]; c.poly([(0, 160), (70, 128), (150, 160)], '2A3440'); c.rect(0, 226, 460, 44, 'F1E8D6'); c.txt(230, 248, 'DISPLAY MODEL. THERE IS NOTHING INSIDE.', 17, INK, 'bold', fit=430); add('w2_tvdummy', c, .5)
    c = Cv(420, 300, 'BC976B'); c.txt(210, 44, "Bellamy's Home", 40, INK, 'serifit'); c.txt(210, 96, 'MERIDEN  bed 160', 30, INK, 'black', fit=390); c.txt(210, 132, 'box 2 of 3 · oak · 41 kg', 19, INK, 'bold'); [(c.rect(40 + i * 92, 168, 72, 72, None, 4, INK, 4)) for i in range(4)]; c.poly([(76, 180), (92, 206), (60, 206)], INK); c.rect(70, 206, 12, 24, INK); c.ell(168, 196, 12, 16, INK); c.line([(168, 210), (168, 230)], INK, 5); c.line([(152, 230), (184, 230)], INK, 5); c.line([(236, 184), (286, 228)], INK, 6); c.line([(286, 184), (236, 228)], INK, 6); c.txt(352, 204, '2 x', 28, INK, 'black'); c.txt(210, 272, 'lift with somebody', 18, INK, 'med'); add('w2_carton', c, .25)
    c = Cv(200, 150, 'EEF0EE'); c.txt(100, 34, 'Nightfold', 32, '3D5878', 'serifit'); c.txt(100, 66, 'POCKET SPRUNG · 160 x 200', 11, INK, 'bold'); c.txt(100, 92, 'Ten years guaranteed.', 14, INK, 'serifr'); c.txt(100, 112, 'Turn it in spring and in fall.', 12, INK, 'serifr'); c.rect(12, 128, 176, 12, '3D5878'); add('w2_mattress', c, .3)
    # salon
    c = Cv(230, 330, 'F0E6D8'); c.txt(115, 42, 'Shear Delight', 34, '7B3B4B', 'serifit', fit=205); c.line([(30, 66), (200, 66)], '7B3B4B', 1.5)
    for i, (t, p) in enumerate((('Wash & cut', 18), ('Cut & blow dry', 24), ('Set & dryer', 22), ('Perm', 45), ('Colour', 38), ('Children', 9), ('Fringe, while you wait', 4))): c.txt(20, 92 + i * 28, t, 16, INK, 'serifr', 'lm'); c.txt(210, 92 + i * 28, f'${p}', 16, INK, 'serif', 'rm')
    c.txt(115, 304, 'we remember how you like it', 14, '7B3B4B', 'serifit', fit=200); add('w2_salon_prices', c, .5)
    for k, (bg, hair, sk) in enumerate((('C9A79A', '3A2419', 'C99C7E'), ('A9B0A4', 'B4814A', 'D9B193'), ('B8A8B0', '1F1A1A', '8D6148'))):   # style photographs, soft focus, faces turned away
        c = Cv(230, 330, bg); c.grad(bg, '5A4A48'); sx = 1 if k != 1 else -1; X = lambda v: 115 + sx * v; c.smooth_poly([(X(-70), 330), (X(-52), 262), (X(-16), 236), (X(-14), 200), (X(26), 196), (X(30), 238), (X(70), 262), (X(90), 330)], sk); c.smooth_poly([(X(-44), 120), (X(-10), 84), (X(40), 96), (X(62), 138), (X(66), 160), (X(58), 168), (X(58), 184), (X(44), 208), (X(6), 212), (X(-30), 190)], sk)
        c.smooth_poly({0: [(X(44), 92), (X(10), 56), (X(-46), 62), (X(-84), 112), (X(-90), 186), (X(-66), 236), (X(-28), 228), (X(-8), 190), (X(-2), 146), (X(30), 124)], 1: [(X(50), 104), (X(30), 60), (X(-30), 52), (X(-78), 90), (X(-96), 160), (X(-84), 232), (X(-90), 296), (X(-40), 286), (X(-22), 220), (X(-4), 150), (X(26), 130)], 2: [(X(48), 98), (X(20), 66), (X(-40), 64), (X(-72), 104), (X(-70), 158), (X(-46), 186), (X(-20), 176), (X(-10), 140), (X(24), 118)]}[k], hair)
        im = c.done().filter(ImageFilter.GaussianBlur(2.4)); d = ImageDraw.Draw(im); rr = random.Random(k)
        for i in range(90): t = i / 90; x0 = X(-20 - 60 * t + rr.uniform(-4, 4)); d.line([(X(30 - 40 * t), 70 + 20 * t), (x0, 100 + 40 * t), (X(-70 + 40 * t * rr.random()), 190 + 30 * rr.random())], fill=(*[int(v * 255 * rr.uniform(.8, 1.35)) if v * 1.35 < 1 else 255 for v in rgbf(hair)], 60), width=1)
        R[f'w2_style_{k+1}'] = age(im.filter(ImageFilter.GaussianBlur(.8)), .75, 40 + k, folds=False, fade='A9C0C8')
    c = Cv(230, 230, 'EFEAE0'); c.txt(115, 18, 'COLOUR CHART', 14, INK, 'bold', sp=1); H = ['17120F', '2E1C14', '4A2A1A', '6B3B20', '8A5228', 'A86E35', 'C48F4C', 'DDB878', 'E9D3A6', '7A2B1E', '963A24', 'B4572E', '4B1A28', '6E2438', '3C3440', '8E8A86']; [(c.rect(18 + (i % 4) * 50, 38 + (i // 4) * 46, 44, 32, h, 4), c.txt(40 + (i % 4) * 50, 76 + (i // 4) * 46, f'{i // 4 + 1}.{i % 4}', 9, INK)) for i, h in enumerate(H)]; add('w2_haircolours', c, .45)
    for i, (t, a, b) in enumerate((('GLOSS', '7B3B4B', 'EADFD0'), ('SET', '3F6B68', 'EADFD0'), ('PERM', 'C79A45', '3A2C1C'), ('RINSE', 'D8CDB8', '7B3B4B'))): c = Cv(72, 104, a); c.txt(36, 34, t, 21, b, 'serif', fit=62); c.txt(36, 58, 'no. ' + str(3 + i * 4), 12, b, 'serifit'); c.rect(8, 80, 56, 2, b); c.txt(36, 92, '500 ml', 9, b); add(f'w2_bottle_{i+1}', c, .3)
    # appointment book: seven names every Friday since 1996, and an eighth line
    c = Cv(620, 440, 'EFE7D2'); c.rect(306, 0, 8, 440, 'D8CCB0'); NM = ['Curtis Boyd', 'Yolanda Pruitt', 'Greg Stahl', 'Missy Tran', 'Arnie Fitch', 'Dawn Weller', 'Nell Sayer']
    for pg, (x0, dt) in enumerate(((18, 'Friday 19'), (330, 'Friday 26'))):
        c.txt(x0 + 6, 28, dt, 22, WINE, 'serifit', 'lm'); c.line([(x0, 48), (x0 + 270, 48)], WINE, 1.5)
        for i in range(9):
            Y = 78 + i * 38; c.line([(x0, Y + 14), (x0 + 270, Y + 14)], 'B9C3C8', 1); c.txt(x0 + 4, Y, f'{9 + i}.00', 12, '8A8272', 'reg', 'lm'); rr = random.Random(i + pg * 9)
            if i < 7: c.txt(x0 + 58, Y + rr.uniform(-1, 1), NM[i], 21, '2B2F56', 'hand', 'lm')
            elif i == 7: c.txt(x0 + 58, Y, 'De', 21, '2B2F56', 'hand', 'lm')
        if pg == 1: c.line([(x0 + 54, 78 + 7 * 38 + 3), (x0 + 88, 78 + 7 * 38 - 3)], '2B2F56', 2); c.txt(x0 + 104, 78 + 7 * 38, 'Danny', 21, '6B1A1A', 'hand', 'lm')
    add('w2_book', c, .5)
    # portrait studio
    c = Cv(260, 340, '3B4A52'); c.txt(130, 48, 'Say Cheese', 44, 'F1E8D6', 'serifit', fit=230); c.txt(130, 82, 'PORTRAITS', 15, 'D9B36A', 'bold', sp=5); [(c.txt(24, 126 + i * 32, t, 17, 'F1E8D6', 'serifr', 'lm'), c.txt(236, 126 + i * 32, p, 17, 'D9B36A', 'serif', 'rm')) for i, (t, p) in enumerate((('Passport, 4', '$6'), ('Sitting, one', '$15'), ('Couple', '$22'), ('Family up to 8', '$35'), ('Each year again', '-10%')))]; c.txt(130, 304, 'Same time next year?', 20, 'F1E8D6', 'serifit'); add('w2_portrait_prices', c, .45)
    # pets
    for i, (n, s) in enumerate((('BISCUIT', 'spaniel, 11 weeks'), ('ADA & GUS', 'only together'), ('OLIVE', 'found a home 08/19'), ('no name yet', ''))): c = Cv(190, 84, ['F0E3B8', 'D5E2DC', 'EBD3CB', 'E8E4DA'][i]); c.txt(95, 32, n, 27, INK, 'serif', fit=170); c.txt(95, 62, s, 14, INK, 'serifit', fit=170); add(f'w2_kennel_{i+1}', c, .6)
    c = Cv(300, 96, '3E6C70'); c.txt(150, 34, 'PLEASE DO NOT KNOCK', 21, 'F1E8D6', 'bold', fit=280); c.txt(150, 68, 'they think somebody is coming', 18, 'F1E8D6', 'serifit', fit=280); add('w2_tank', c, .5)
    for i, (a, b, t, s) in enumerate((('8E3B2E', 'EBC46A', 'GOOD BOY', 'beef & barley 12 kg'), ('3C5F72', 'E7E0CE', 'PURRFECT', 'white fish 8 kg'), ('70803F', 'F0E3B8', 'BUNNY MIX', 'hay & carrot 5 kg'))): c = Cv(190, 270, a); c.rect(0, 0, 190, 26, b); c.txt(95, 74, t.replace(' ', '\n'), 40, b, 'black', fit=170); c.ell(95, 176, 46, 46, b); c.ell(95, 184, 20, 16, a); [c.ell(95 + q * 15, 158 - (abs(q) < 2) * 8, 8, 10, a) for q in (-1.9, -.7, .7, 1.9)]; c.txt(95, 248, s, 15, b, 'bold', fit=170); add(f'w2_petfood_{i+1}', c, .4)
    # travel agency: every one of them goes one way
    D = [('LISBON', 'C98A4B', '3E6E86', 'E8D5A8'), ('OSLO', '4F6B7A', 'C7D3D6', '2F4350'), ('CAIRO', 'C79A55', '7A4A2C', 'EAD6A4'), ('KYOTO', '9A4A44', 'E3CFC0', '4A3A3A'), ('HAVANA', '3F8580', 'E6B25A', 'F1E8D6'), ('REYKJAVIK', '6C7F8E', 'E4E6E2', '3A4A55'), ('NAPLES', 'B65C3C', '4D7D93', 'F0DDB4'), ('LIMA', '7E8A55', 'D9B470', '4A5230'), ('CORK', '4E7A58', 'BCCDB0', 'F1E8D6'), ('THE SEA', '3B5F78', 'D8DDD6', '1F3446')]
    def scene(c, i, x, y, w, h):
        n, a, b, k = D[i]; r = random.Random(i); c.rect(x, y, w, h, b); c.ell(x + w * r.uniform(.25, .75), y + h * .28, w * .11, w * .11, k)
        if i % 3 == 0: c.poly([(x, y + h), (x, y + h * .62)] + [(x + w * t / 8, y + h * (.62 - .16 * ((t * 7 + i) % 3) / 2)) for t in range(9)] + [(x + w, y + h)], a); [c.rect(x + w * (.06 + t * .15), y + h * .74, w * .05, h * .08, k) for t in range(6)]
        elif i % 3 == 1: c.poly([(x, y + h), (x + w * .28, y + h * .38), (x + w * .5, y + h * .72), (x + w * .72, y + h * .46), (x + w, y + h)], a); c.poly([(x + w * .2, y + h * .54), (x + w * .28, y + h * .38), (x + w * .37, y + h * .54)], k)
        else: c.rect(x, y + h * .62, w, h * .38, a); [c.line([(x + w * .1 * t, y + h * (.70 + .08 * (t % 3))), (x + w * .1 * t + w * .18, y + h * (.70 + .08 * (t % 3)))], b, 2) for t in range(8)]; c.poly([(x + w * .4, y + h * .60), (x + w * .66, y + h * .60), (x + w * .6, y + h * .68), (x + w * .45, y + h * .68)], k); c.poly([(x + w * .53, y + h * .30), (x + w * .53, y + h * .58), (x + w * .66, y + h * .58)], 'F1E8D6')
    for i in range(10):
        c = Cv(98, 210, 'F1E8D6'); scene(c, i, 0, 42, 98, 124); c.txt(49, 22, D[i][0], 20, INK, 'black', fit=88); c.txt(49, 182, 'one way', 19, RED, 'serifit'); c.txt(49, 200, f'from ${59 + (i * 37) % 190}', 10, INK, 'med'); add(f'w2_broch_{i+1}', c, .45)
    c = Cv(480, 80, 'F1E8D6'); c.txt(240, 40, 'One Way Travel', 54, '3E6C70', 'serifit', fit=440); add('w2_oneway', c, .4)
    # hoarding
    c = Cv(1000, 660, '5D7F86'); c.grad('8FA9A6', '3F6570'); c.rect(0, 470, 1000, 190, 'E9DFC8'); r = random.Random(3); c.poly([(90, 470), (90, 250), (330, 190), (560, 190), (560, 470)], 'C9BEA6'); c.poly([(560, 470), (560, 150), (900, 210), (900, 470)], 'DAD0B8'); [c.rect(120 + i * 70, 300, 44, 170, '6F8E93') for i in range(6)]; [c.rect(590 + i * 76, 280, 52, 190, '86A3A6') for i in range(4)]; c.rect(420, 330, 200, 140, 'F1E8D6'); c.txt(520, 350, 'EAST WING', 24, '3F6570', 'black')
    for i in range(16): x = 60 + r.random() * 880; h = r.uniform(44, 60); c.ell(x, 480 - h, 6, 7, '4A4A44'); c.poly([(x - 8, 480 - h + 8), (x + 8, 480 - h + 8), (x + 6, 484), (x - 6, 484)], r.choice(('7B3B4B', '3E4E58', 'A07A35', '5C6B4A')))
    for i in (0, 1, 2, 4, 5, 6): x = 40 + i * 155; c.rect(x - 4, 380, 8, 100, '5B4A36'); c.ell(x, 366, 34, 40, '6E8A5C'); c.ell(x - 14, 350, 20, 22, '86A06F')
    c.txt(500, 546, 'SEE YOU IN SPRING 2020!', 74, '7B3B4B', 'black', fit=900); c.txt(500, 610, 'We are making the East Wing beautiful for you. Thank you for your patience.', 24, INK, 'serifr', fit=900); c.txt(190, 74, 'Merryfield', 56, 'F1E8D6', 'serifit'); add('w2_hoarding', c, .8, True); R['w2_hoarding'] = R['w2_hoarding'].resize((860, 568), Image.LANCZOS)
    # Level P
    c = Cv(330, 640, '34566A'); c.rect(14, 14, 302, 74, 'F1E8D6', 6); c.txt(165, 38, 'PAY HERE', 34, '34566A', 'black'); c.txt(165, 68, 'before you go back to your car', 15, '34566A', 'med', fit=280); [(c.ell(38, 330 + i * 44, 14, 14, 'F1E8D6'), c.txt(38, 330 + i * 44, str(i + 1), 18, '34566A', 'black'), c.txt(64, 330 + i * 44, t, 17, 'F1E8D6', 'med', 'lm', fit=250)) for i, t in enumerate(('Put your ticket in', 'Read what you owe', 'Pay in coins or bills', 'Take your ticket with you'))]; c.txt(165, 520, 'LOST TICKET: FULL TIME IS CHARGED', 15, 'E7B93C', 'bold', fit=300); c.txt(165, 548, 'first hour free · $1 an hour · $8 a day', 14, 'F1E8D6', 'med', fit=300); c.txt(165, 606, 'P', 60, 'F1E8D6', 'black'); add('w2_pay', c, .4)
    c = Cv(130, 240, 'F2ECDC'); c.txt(65, 24, 'MERRYFIELD', 15, INK, 'type', fit=116); c.txt(65, 44, 'LEVEL P', 16, INK, 'type'); c.txt(65, 88, '14 JUN', 30, INK, 'type'); c.txt(65, 116, '1996', 30, INK, 'type'); c.txt(65, 150, '16:52', 24, INK, 'type'); [c.rect(16 + i * 5 + (i * 7 % 3), 172, 1.5 + (i * 5 % 3), 34, INK) for i in range(19)]; c.txt(65, 224, 'DO NOT LOSE', 13, INK, 'type'); add('w2_ticket', c, .4)
    c = Cv(256, 124, 'E9E4D2'); c.rect(4, 4, 248, 116, None, 12, '2F4B66', 4); c.txt(128, 72, 'SYR 614', 66, '2F4B66', 'bold', fit=220, sp=2); c.txt(128, 22, 'Merryfield County', 15, '2F4B66', 'med'); c.txt(214, 108, '96', 14, RED, 'bold'); add('w2_plate', c, .3)
    c = Cv(420, 110, '141414'); [(c.ell(x, 58, 44, 44, '1D1D1D', 'B9B4A4', 1.5), [c.line([(x + 40 * math.cos(math.radians(a)), 58 + 40 * math.sin(math.radians(a))), (x + 33 * math.cos(math.radians(a)), 58 + 33 * math.sin(math.radians(a)))], 'D9D4C4', 1.6) for a in range(150, 391, 24)]) for x in (150, 270)]; c.line([(150, 58), (118, 76)], 'D0532A', 2.5); c.line([(270, 58), (238, 76)], 'D0532A', 2.5); [(c.ell(x, 58, 22, 22, '1D1D1D', 'B9B4A4', 1), c.line([(x, 58), (x - 12, 68)], 'D0532A', 2)) for x in (60, 360)]; c.rect(130, 72, 40, 11, '26231C'); c.txt(150, 78, '061402', 9, 'D9D4C4', 'mono'); add('w2_dash', c, 0)
    c = Cv(620, 74, 'D8A72C'); c.txt(310, 37, 'MAX. HEIGHT  6 FT 6', 44, INK, 'black', fit=560); add('w2_height', c, .7)
    c = Cv(330, 420, 'E7E0CE'); c.rect(0, 0, 330, 84, '34566A'); c.txt(165, 42, 'LEVEL P', 52, 'F1E8D6', 'black'); [(c.txt(26, 122 + i * 40, t, 21, INK, 'med', 'lm'), c.txt(304, 122 + i * 40, p, 21, INK, 'black', 'rm')) for i, (t, p) in enumerate((('First hour', 'free'), ('Each hour', '$1'), ('Whole day', '$8'), ('Lost ticket', 'full time')))]; c.line([(26, 288), (304, 288)], INK, 1.5); c.txt(165, 326, 'The attendant is happy to help.', 18, INK, 'serifr', fit=290); c.txt(165, 382, 'CLOSED SINCE 08/2019', 22, RED, 'bold', rot=3); add('w2_rates', c, .6)
    c = Cv(420, 128, '34566A'); c.txt(210, 50, 'ATTENDANT', 46, 'F1E8D6', 'black', fit=380); c.txt(210, 98, 'back in 5 minutes', 26, 'E7B93C', 'serifit'); add('w2_attendant', c, .55)
    c = Cv(600, 180, 'A9AA9C'); c.txt(300, 92, 'E X I T', 150, '8F9489', 'black', fit=560); add('w2_exitghost', c, .8)
    c = Cv(150, 104, '20262C'); c.txt(75, 34, 'Lanark', 28, 'C9C6BC', 'serifit'); c.txt(75, 72, 'Estate 2.3', 20, 'C9C6BC', 'med'); add('w2_carbadge', c, 0)
    c = Cv(150, 130, 'EFE6D0'); c.rect(6, 6, 138, 118, None, 0, WINE, 2); c.txt(75, 32, 'Dust sheet', 22, INK, 'serifit'); c.txt(75, 58, 'EW 1-8', 24, WINE, 'black'); c.txt(75, 92, 'please put back\nafter cleaning', 13, INK, 'serifr'); add('w2_sheetlabel', c, .5)
    for n, k in dict(w2_hoarding=.9, w2_pay=.82, w2_rates=.8, w2_floorplan=.9, w2_yourroom=.9, w2_exitghost=.6, w2_carton=.85).items(): R[n] = R[n].resize((int(R[n].width * k), int(R[n].height * k)), Image.LANCZOS)
    for k in (1, .97, .94, .91, .88, .85, .82):
        try: pack({n: t if k == 1 else t.resize((int(t.width * k), int(t.height * k)), Image.LANCZOS) for n, t in R.items()}, (2048, 2048), 'T_w2_prints', 'prints'); print('scale', k); break
        except AssertionError: pass
    if portrait: portraits(portrait)
def portraits(src):
    """thirty prints of the same seven, 1996 to 2025. 8 x 4 cells of 200 x 140; the thirty-first is empty"""
    g = Image.open(src).convert('RGB'); W, H = g.size; k = 200 / 140; w = min(W, int(H * k)); g = g.crop(((W - w) // 2, 0, (W - w) // 2 + w, int(w / k))).resize((400, 280), Image.LANCZOS); im = Image.new('RGB', (1600, 560 + 0), (30, 28, 26)); im = Image.new('RGB', (1600, 560)); uv = {}
    im = Image.new('RGB', (1600, 1120 // 2)); A = np.asarray(g, np.float32) / 255
    for i in range(30):
        t = i / 29; r = np.random.default_rng(i); a = A.copy(); a = (a - .5) * (.80 + .22 * t) + .5 + .02; fade = np.array([1.09, 1.0, .80], np.float32); a = a * (fade * (1 - t) + np.array([.98, 1.0, 1.02], np.float32) * t); a += (1 - t) * np.array([.05, .03, .015], np.float32); a = a * (1 - .10 * r.random()) ; dx, dy = int(r.integers(-6, 7)), int(r.integers(-3, 4)); p = Image.fromarray((np.clip(np.roll(a, (dy, dx), (0, 1)), 0, 1) * 255).astype(np.uint8)).crop((8, 6, 392, 274)).resize((200, 140), Image.LANCZOS)
        d = ImageDraw.Draw(p); from pdraw import FONTS; from PIL import ImageFont; d.text((194, 137), str(1996 + i), font=ImageFont.truetype(FONTS['serifit'], 13), fill=(238, 214, 160), anchor='rb'); c, rr = i % 8, i // 8; im.paste(p, (c * 200, rr * 140)); uv[f'w2_port_{i+1}'] = [c * 200 / 1600 + .0006, 1 - (rr + 1) * 140 / 560 + .0018, (c + 1) * 200 / 1600 - .0006, 1 - rr * 140 / 560 - .0018, 200 / 140]
    im.save(f'{OUT}/T_w2_portraits.jpg', quality=91); u = json.load(open(UVF)); u['prints'].update(uv); json.dump(u, open(UVF, 'w'), indent=0); print('portraits', im.size)
def atlas_emi():
    R = {}
    c = Cv(300, 150, '101C14', 3); c.rect(4, 4, 292, 142, '16281B', 6); c.txt(16, 26, 'LOST TICKET', 24, 'A6F0A0', 'mono', 'lm'); c.txt(16, 58, 'AMOUNT DUE', 24, 'A6F0A0', 'mono', 'lm'); c.txt(284, 106, '$87,656.00', 44, 'C6FFBE', 'mono', 'rm', fit=268); R['w2_due'] = c.done()
    c = Cv(300, 150, '101C14', 3); c.rect(4, 4, 292, 142, '16281B', 6); c.txt(150, 58, 'PLEASE INSERT', 26, 'A6F0A0', 'mono'); c.txt(150, 96, 'YOUR TICKET', 26, 'A6F0A0', 'mono'); R['w2_insert'] = c.done()
    c = Cv(300, 60, '1B0E08'); c.txt(150, 31, '88.4 MHz', 34, 'FFB24A', 'mono'); R['w2_radio'] = c.done()
    c = Cv(420, 200, '2B4F66'); c.grad('8FC3C4', '1F4A57'); r = random.Random(5); [c.line([(x := r.random() * 420, 0), (x + r.uniform(-40, 40), 200)], 'A9D6D0', r.uniform(1, 9)) for _ in range(16)]; im = c.done().filter(ImageFilter.GaussianBlur(9)); R['w2_tankback'] = im
    pack(R, (1024, 512), 'T_w2_emi', 'emi')
def pack(d, size, name, key):
    items = sorted(d.items(), key=lambda kv: (-max(kv[1].size), -min(kv[1].size), kv[0])); W, H = size; im = Image.new('RGBA', size, (120, 116, 108, 255)); uv = {}; p = 4; free = [(0, 0, W, H)]
    for n, t in items:   # maximal rectangles, best short side
        w, h = t.width + 2 * p, t.height + 2 * p; best = min((f for f in free if f[2] >= w and f[3] >= h), key=lambda f: (min(f[2] - w, f[3] - h), f[1], f[0]), default=None); assert best, f'atlas {name} full at {n}'
        x, y = best[:2]; new = []
        for fx, fy, fw, fh in free:
            if x >= fx + fw or x + w <= fx or y >= fy + fh or y + h <= fy: new.append((fx, fy, fw, fh)); continue
            new += [q for q in ((fx, fy, x - fx, fh), (x + w, fy, fx + fw - x - w, fh), (fx, fy, fw, y - fy), (fx, y + h, fw, fy + fh - y - h)) if q[2] > 12 and q[3] > 12]
        free = [f for i, f in enumerate(new) if not any((g != f or j < i) and g[0] <= f[0] and g[1] <= f[1] and g[0] + g[2] >= f[0] + f[2] and g[1] + g[3] >= f[1] + f[3] for j, g in enumerate(new))]
        a = np.pad(np.asarray(t.convert('RGBA')), ((p, p), (p, p), (0, 0)), 'edge'); im.paste(Image.fromarray(a), (x, y)); uv[n] = [round(v, 6) for v in ((x + p + .5) / W, 1 - (y + p + t.height - .5) / H, (x + p + t.width - .5) / W, 1 - (y + p + .5) / H, t.width / t.height)]
    im.convert('RGB').save(f'{OUT}/{name}.png', optimize=True); u = json.load(open(UVF)) if os.path.exists(UVF) else {}; u[key] = uv; json.dump(u, open(UVF, 'w'), indent=0); print(name, len(d))
def credits():
    f = os.path.join(ROOT, 'docs/tech/credits-props.md'); s = open(f).read() if os.path.exists(f) else ''; a, b = '<!-- w2_home begin -->', '<!-- w2_home end -->'
    t = '\n'.join([a, "## Second wave: Bellamy's Home, East Wing, Level P", '', '| Asset | URL | Licence | Used for |', '|---|---|---|---|'] + [f'| {i[0]} (1K, Poly Haven) | https://polyhaven.com/a/{i[0]} | CC0 1.0 | `T_w2_{n}_*` ({i[3]}) |' for n, i in SRC.items()] + ['', 'Drawn by `tools/blender/props/w2_home_tex.py`, no source: `T_w2_sheet_*`, `T_w2_tarp_*`, `T_w2_quilt_*`, `T_w2_floral_A`, `T_w2_blocks_*`, `T_w2_mosaic_*`, `T_w2_backdrop_A`, `T_w2_prints`, `T_w2_emi`; by `w2_home_small_tex.py`: `T_w2_things`, `T_w2_board_A` (the cardboard of the first wave, see `T_cardboard_*`, with its colour taken back). `T_w2_portraits` is a picture taken with Blender of the contestants of `tools/blender/chars_mannequins` (their own sources: `credits-mannequins.md`).', b])
    s = s[:s.index(a)] + t + s[s.index(b) + len(b):] if a in s else s.rstrip('\n') + '\n\n' + t + '\n'; open(f, 'w').write(s)
if __name__ == '__main__':
    a = sys.argv[1:]; por = a.pop(a.index('--portrait') + 1) if '--portrait' in a else None; a = [x for x in a if x != '--portrait']; what = a[0] if a else 'all'; cache = a[1] if len(a) > 1 else os.path.expanduser('~/.cache/ow_props'); os.makedirs(OUT, exist_ok=True)
    if what in ('all', 'fetch'): fetch(cache); credits()
    if what in ('all', 'paint'): paint()
    if what in ('all', 'prints'): atlas_prints(por)
    if what in ('all', 'emi'): atlas_emi()
