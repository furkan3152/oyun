"""Surfaces of a mall built in 1992 and used for thirty-four years. Everything here is computed, nothing is downloaded.
The game is lit by few lamps, so each set puts its work into roughness (mask alpha) and normal, not into colour:
a glazed tile leans a little against its neighbour, wax has a dull rim, brass carries fingers.
python surfaces.py [set ...] [--sheet]     writes <set>_a.jpg / _n.jpg / _m.png to game/Assets/Art/Textures, same channels as textures.py
Families share one normal and one mask: glaze_{cream,oxblood,bottle,bone}, terra_{cream,oxblood,bottle,char,ochre,rose}."""
import math, os, random, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy.spatial import cKDTree
from scipy import ndimage as nd
import textures as TX
S = 2048
def hexl(h): h = h.lstrip('#'); return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)], np.float32)
def noise(seed, octs=((4, 1), (8, .5), (16, .3), (32, .2)), s=S): return TX.tilenoise(seed, octs, s).astype(np.float32)
def gn(seed, sig, aspect=1., s=S):
    """isotropic band noise, mean 0, deviation 1: use it wherever a threshold cuts out a shape (value noise shows its grid there)"""
    q = max(1, int(sig // 6)); r = np.random.default_rng(seed).normal(size=(s // q, s // q)).astype(np.float32); a = nd.gaussian_filter(r, (sig / q, sig * aspect / q), mode='wrap')
    if q > 1: a = np.asarray(Image.fromarray(np.pad(a, 4, 'wrap')).resize(((s // q + 8) * q,) * 2, Image.BICUBIC))[4 * q:4 * q + s, 4 * q:4 * q + s]
    return (a - a.mean()) / a.std()
def cut(a, t, soft=.25): return np.clip((a - t) / soft, 0, 1)
def norm01(a): a = a - a.min(); return a / max(float(a.max()), 1e-6)
def mix(a, b, k): return a + (b - a) * (k[..., None] if np.ndim(k) == 2 and np.ndim(b) != 2 else k)
def blur(a, r): return nd.gaussian_filter(a, r, mode='wrap')
def slope(sx, sy, h=None, k=1.):
    """normal (OpenGL, Y up) from slopes per pixel plus an optional height in pixels"""
    if h is not None: sx = sx + (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * .5 * k; sy = sy + (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * .5 * k
    n = np.stack([-sx, sy, np.ones_like(sx)], -1).astype(np.float32); n /= np.linalg.norm(n, axis=-1, keepdims=True); return n * .5 + .5
def save(name, a=None, n=None, rough=None, ao=None, h=None):
    if a is not None: Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{TX.OUT}/{name}_a.jpg', quality=92)
    if n is not None: Image.fromarray((np.clip(n, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{TX.OUT}/{name}_n.jpg', quality=94, subsampling=0)
    if rough is not None:
        z = np.zeros(rough.shape, np.float32); m = np.stack([z, z + 1 if ao is None else ao, z + .5 if h is None else h, 1 - rough], -1)
        Image.fromarray((np.clip(m, 0, 1) * 255 + .5).astype(np.uint8), 'RGBA').save(f'{TX.OUT}/{name}_m.png', compress_level=6)
def strokes(seed, n, length, width=1, bend=0., s=S, lo=60, hi=220, ang=None):
    """thin tileable scratches; returns 0..1"""
    r = random.Random(seed); im = Image.new('L', (s, s), 0); d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y = r.random() * s, r.random() * s; a = r.random() * 6.283 if ang is None else r.gauss(ang, .12); L = length * (.15 + r.random() ** 2); b = bend * r.uniform(-1, 1); k = max(2, int(L / 24)); P = [(x, y)]
        for i in range(k): x += L / k * math.cos(a); y += L / k * math.sin(a); a += b / k; P.append((x, y))
        c = int(r.uniform(lo, hi)); w = width if isinstance(width, int) else r.choice(width)
        for ox in (-s, 0, s):
            for oy in (-s, 0, s):
                if max(p[0] for p in P) + ox < 0 or min(p[0] for p in P) + ox > s or max(p[1] for p in P) + oy < 0 or min(p[1] for p in P) + oy > s: continue
                d.line([(p[0] + ox, p[1] + oy) for p in P], fill=c, width=w)
    return np.asarray(im, np.float32) / 255
def cells(seed, spacing, jitter=.95, s=S):
    """tileable crushed-stone cells: index of the nearest seed, distance to the border in px"""
    r = np.random.default_rng(seed); k = int(round(s / spacing)); g = (np.stack(np.meshgrid(np.arange(k), np.arange(k)), -1).reshape(-1, 2) + .5 + (r.random((k * k, 2)) - .5) * jitter) * s / k; g %= s
    t = cKDTree(g, boxsize=s); y, x = np.mgrid[0:s, 0:s].astype(np.float32); d, i = t.query(np.stack([x.ravel(), y.ravel()], -1), k=2, workers=2); d = d.astype(np.float32); return i[:, 0].reshape(s, s), ((d[:, 1] - d[:, 0]) * .5).reshape(s, s), len(g)
def smudge(seed, n=60, s=S, size=(30, 120)):
    """soft round marks of hands and cloths, 0..1"""
    r = random.Random(seed); q = s // 4; im = Image.new('L', (q, q), 0); d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y = r.random() * q, r.random() * q; a = r.uniform(*size) / 4; b = a * r.uniform(.4, 1); c = int(r.uniform(50, 200))
        for ox in (-q, 0, q):
            for oy in (-q, 0, q): d.ellipse((x - a / 2 + ox, y - b / 2 + oy, x + a / 2 + ox, y + b / 2 + oy), fill=c)
    return blur(np.asarray(im.resize((s, s), Image.BICUBIC), np.float32) / 255, 9)
# ------------------------------------------------------------------ glazed wall tile, 10 cm, 16 x 16 on 1.6 m
GLAZE = dict(cream=('#cdbf9f', '#ab9670', '#dccfb1'), oxblood=('#4e2822', '#7a5441', '#40201b'), bottle=('#233a30', '#4c6152', '#192c25'), bone=('#d3cebf', '#b5ad98', '#dedacd'))
def glaze(kinds=None):
    N = 16; q = S // N; r = np.random.default_rng(1992); y, x = np.mgrid[0:S, 0:S]; ix, iy = x // q, y // q; u, v = (x % q + .5) / q, (y % q + .5) / q; g = 2.6 / q            # grout half width
    wob = (noise(1, ((32, 1), (64, .6))) - .5) * 1.2 / q; e = np.minimum(np.minimum(u, 1 - u), np.minimum(v, 1 - v)).astype(np.float32) + wob; face = np.clip((e - g) * q / 1.6, 0, 1)
    tone = r.normal(0, 1, (N, N)).astype(np.float32); new = np.zeros((N, N), bool); new[[3, 3, 4, 11, 12], [9, 10, 9, 2, 13]] = True; crack = {(6, 4): .3, (13, 11): 1.9}; chip = [(9, 7, 0, 0), (2, 1, 1, 1), (14, 5, 1, 0), (6, 12, 0, 1)]
    T, W = tone[iy, ix], new[iy, ix]; tx, ty = r.normal(0, .013, (2, N, N)); tx[new] *= 2.2; ty[new] *= 2.2
    pil = np.clip((e - g) / .10, 0, 1); h = (pil * (2 - pil)) * 3.4 + noise(2, ((24, 1), (48, .7), (96, .3))) * 1.5                                            # rounded shoulder, uneven glaze
    brk = np.zeros((S, S), np.float32)
    for (a, b), an in crack.items():
        m = (iy == a) & (ix == b); c, s_ = math.cos(an), math.sin(an); d = np.abs((u - .5) * c + (v - .45) * s_ + (noise(7, ((40, 1),)) - .5) * .12); brk[m] = np.maximum(brk[m], np.clip(1 - d[m] * q / 1.3, 0, 1))
    ch = np.zeros((S, S), np.float32); nn = noise(8, ((64, 1), (128, .6)))
    for a, b, cx, cy in chip: m = (iy == a) & (ix == b); d = np.hypot(u - cx, v - cy); ch[m] = np.maximum(ch[m], np.clip((.17 + (nn[m] - .5) * .14 - d[m]) * q / 2, 0, 1))
    dirt = noise(3, ((3, 1), (6, .8), (12, .5), (48, .4))); film = noise(4, ((2, 1), (5, .8), (11, .6), (40, .3))); drip = blur(np.random.default_rng(5).random((S, S)).astype(np.float32), (90, 2.2)); drip = norm01(drip)
    # broken craze lines in the old glaze
    ci, cd, _ = cells(6, 30); cz = np.clip(1 - cd / .8, 0, 1) * (np.random.default_rng(9).random((N, N))[iy, ix] > .45) * face
    sx, sy = tx[iy, ix].astype(np.float32) * face, ty[iy, ix].astype(np.float32) * face; h2 = h * np.where(face > 0, 1, .0) - brk * 1.6 - ch * 3.0
    ro_t = .13 + .16 * film + .05 * np.abs(T) + .10 * np.clip(drip - .5, 0, 1) - np.where(W, .05, 0); rough = np.where(face > .5, ro_t, .86) + ch * .7 + brk * .4 + cz * .10; rough = mix(np.full_like(rough, .88), rough, face)
    save('glaze', None, slope(sx, sy, h2, .42), rough, np.clip(.55 + .45 * np.clip((e - g * .3) * q / 7, 0, 1), 0, 1), norm01(h2))
    gr = mix(hexl('#6f6353'), hexl('#3a3129'), np.clip(dirt * 1.35 - .1, 0, 1)); gr = np.where(blur(W.astype(np.float32), 3)[..., None] > .12, hexl('#7a6e5e'), gr) * (.85 + .3 * nn[..., None])
    for k, (c, ed, dk) in GLAZE.items():
        if kinds and k not in kinds: continue
        c, ed, dk = hexl(c), hexl(ed), hexl(dk); rim = np.clip(1 - (e - g) / .085, 0, 1) ** 1.6; col = mix(np.broadcast_to(c, (S, S, 3)), dk, np.clip(.5 + T * .28 + (nn - .5) * .5, 0, 1) * .75); col = mix(col, ed, rim * (.75 if k in ('oxblood', 'bottle') else .32))
        col = np.where(W[..., None], col * (np.array([1.10, 1.07, 1.03]) if k in ('cream', 'bone') else np.array([1.22, 1.35, 1.3]) if k == 'oxblood' else np.array([1.5, 1.22, 1.32])), col)
        col = mix(col, col * np.array([.72, .64, .5]), np.clip(dirt * 1.5 - .72, 0, .55) * dict(cream=.7, bone=.34).get(k, .6)); col = mix(col, col * .8, np.clip(drip * 1.8 - 1.05, 0, .5)); col = mix(col, hexl('#4d4236'), cz * (.30 if k in ('cream', 'bone') else .10)); col = mix(col, hexl('#241d17'), brk * .85); col = mix(col, hexl('#b39a7c') * (.8 + .4 * nn[..., None]), ch)
        save('glaze_' + k, mix(gr, col, face))
# ------------------------------------------------------------------ terrazzo, panels of 1.2 m between zinc strips, 2.4 m
TERRA = dict(
 cream=('#c2b699', [('#ddd3bd', 5), ('#a98f6c', 3), ('#8a8072', 3), ('#cdb384', 2), ('#6e4034', .9), ('#453f37', .9)]),
 oxblood=('#4a2b25', [('#663c32', 4), ('#371e1a', 3), ('#a58c74', 1.2), ('#241d1a', 1.6), ('#c9bda4', .5)]),
 bottle=('#26372d', [('#3b5243', 4), ('#1a2921', 3), ('#8d9179', 1.1), ('#1a1d1a', 1.5), ('#c3bfa6', .5)]),
 char=('#35322e', [('#4c4842', 4), ('#24221f', 4), ('#8e8574', 1.6), ('#b9b09b', .8)]),
 ochre=('#97774a', [('#b39560', 4), ('#7a5c37', 3), ('#d2c3a0', 1.6), ('#4a3a2a', 1)]),
 rose=('#8d6d5e', [('#a98a78', 4), ('#6d5146', 3), ('#d0c2ab', 1.6), ('#3f3431', 1)]))
def terra(kinds=None):
    r = np.random.default_rng(34); big, bd, nb = cells(11, 13.5); sm, sd, ns = cells(12, 6.2); hb, hs = r.random(nb), r.random(ns); gap = 1.0 + noise(13, ((64, 1), (200, 1))) * 1.7
    B = np.clip((bd - gap) / .8, 0, 1) * (hb[big] < .62); M = np.clip((sd - gap * .42) / .7, 0, 1) * (hs[sm] < .58) * (1 - (blur((B > 0).astype(np.float32), 1.) > .35)); chipm = np.maximum(B, M)
    y, x = np.mgrid[0:S, 0:S]; p = S // 2; dx = np.minimum(x % p, p - x % p); dy = np.minimum(y % p, p - y % p); st = np.clip(3.1 - np.minimum(dx, dy) * 1., 0, 1).astype(np.float32); pan = np.array([[0, 1.], [.7, -.8]], np.float32)[y // p, x // p]
    big_n = noise(14, ((2, 1), (4, .8), (9, .6), (24, .3))); fine = noise(15, ((200, 1), (400, 1))); hz = noise(16, ((3, 1), (7, .8), (20, .5), (60, .4)))
    # rotary machine: families of faint arcs; heels: short dark rubber arcs; one old ring of a pot
    sw = np.zeros((S, S), np.float32); q = random.Random(5)
    for i in range(240):
        cx, cy, R = q.random() * S, q.random() * S, q.uniform(140, 215)
        im = Image.new('L', (int(2 * R + 8),) * 2, 0); a0 = q.random() * 360; ImageDraw.Draw(im).arc((4, 4, 2 * R + 4, 2 * R + 4), a0, a0 + q.uniform(40, 150), fill=int(q.uniform(70, 200)), width=1); a = np.asarray(im, np.float32) / 255; X = (np.arange(a.shape[1]) + int(cx)) % S; Y = (np.arange(a.shape[0]) + int(cy)) % S; sw[np.ix_(Y, X)] = np.maximum(sw[np.ix_(Y, X)], a)
    heel = blur(strokes(17, 46, 70, [3, 4, 5], 1.3), 1.1); hair = strokes(18, 420, 130, 1, .4); dull = np.clip(hz * 1.7 - .75, 0, 1)
    rough = .17 + .12 * (1 - chipm) + .20 * dull + .13 * sw + .16 * hair + .28 * heel + .05 * fine; rough = np.where(st > .5, .42 + .2 * hz, rough)
    hgt = chipm * .20 + big_n * 26 + noise(19, ((10, 1), (22, .7))) * 7 - hair * .3 - st * .5
    save('terra', None, slope(np.zeros_like(hz), np.zeros_like(hz), hgt, .30), rough, None, norm01(chipm))
    for k, (bg, ch) in TERRA.items():
        if kinds and k not in kinds: continue
        w = np.array([c[1] for c in ch], np.float32); w = np.cumsum(w / w.sum()); P = np.stack([hexl(c[0]) for c in ch]); r2 = np.random.default_rng(77); cb = P[np.searchsorted(w, r2.random(nb)).clip(0, len(P) - 1)] * r2.normal(1, .07, (nb, 1)); cs = P[np.searchsorted(w, r2.random(ns)).clip(0, len(P) - 1)] * r2.normal(1, .08, (ns, 1))
        base = hexl(bg) * (.93 + .14 * fine[..., None]); a = mix(base, cs[sm].astype(np.float32), M * .92); a = mix(a, cb[big].astype(np.float32), B * .95); a = a * (1 + .022 * pan[..., None]) * (1.03 - .10 * big_n[..., None])
        a = mix(a, a * np.array([.86, .78, .62]), dull * .55); a = mix(a, hexl('#1c1815'), heel * .5); a = mix(a, hexl('#8b8069') * (.75 + .4 * hz[..., None]), st * .9); save('terra_' + k, a)
# ------------------------------------------------------------------ painted plaster, rolled five times, 3 m; tint it
def paint():
    st = noise(21, ((180, 1), (330, 1), (512, .8))); st = norm01(blur(st, 1.1)); lap = norm01(blur(np.random.default_rng(22).random((S, S)).astype(np.float32), (420, 26))); cl = np.clip(.45 + .13 * gn(23, 260) + .07 * gn(123, 90) + .04 * gn(125, 25), 0, 1)
    pt = cut(gn(24, 70) + .12 * gn(124, 6), 1.55, .05); pe = np.clip(np.hypot(*np.gradient(blur(pt, 1.5))) * 6, 0, 1); ck = np.clip(1 - np.abs(gn(25, 58)) / np.maximum(np.hypot(*np.gradient(gn(25, 58))), 1e-4) / 1.15, 0, 1) * cut(gn(27, 95), 1.15, .5) * cut(gn(26, 9), -.3, .4); hit = strokes(28, 26, 26, [2, 3, 4], .6); hit = blur(hit, .7); sm = smudge(29, 46, size=(60, 260)); run = norm01(blur(np.random.default_rng(30).random((S, S)).astype(np.float32), (150, 3.5)))
    h = st * 1.5 * (1 - .75 * pt) + lap * 2.2 + cl * 14 + pt * 1.4 - ck * 1.1 - hit * 2.2; rough = .60 + .10 * st + .12 * (lap - .5) - .20 * sm + .12 * pt + .1 * cl + .2 * hit + .2 * ck
    a = .84 * (1 - .035 * st - .05 * (cl - .4) - .05 * (lap - .5)); a = a + .022 * pt - .05 * pe; a = a * (1 - .06 * np.clip(run * 1.8 - 1, 0, 1)) * (1 - .06 * sm); a3 = np.repeat(a[..., None], 3, -1); save('paint_ceil', np.clip(a3 * np.array([1, .985, .95]) * (1 - .05 * np.clip(cl * 1.4 - .45, 0, .8)[..., None]), 0, 1)); a3 = mix(a3, a3 * np.array([.95, .90, .80]), np.clip(.16 + .11 * gn(223, 230) + .05 * gn(224, 60), 0, .42)); a3 = mix(a3, hexl('#40382e'), ck * .42); a3 = mix(a3, hexl('#c9c2b4'), hit * .55)
    save('paint', a3, slope(np.zeros_like(st), np.zeros_like(st), h, .34), rough, np.clip(1 - ck * .5, 0, 1), st)
# ------------------------------------------------------------------ painted concrete block, 40 x 20 cm, 2.4 m; tint it
def block():
    nx, ny = 6, 12; y, x = np.mgrid[0:S, 0:S].astype(np.float32); bh, bw = S / ny, S / nx; iy = (y // bh).astype(int); off = (iy % 2) * .5; u = x / bw + off; ix = np.floor(u).astype(int) % nx; u = u % 1; v = (y / bh) % 1; r = np.random.default_rng(41)
    w = (noise(42, ((40, 1), (90, .7), (200, .5))) - .5); ex = np.minimum(u, 1 - u) * bw; ey = np.minimum(v, 1 - v) * bh; e = np.minimum(ex, ey) + w * 5; f = np.clip((e - 3.6) / 5., 0, 1); f = f * f * (3 - 2 * f)
    pore = cut(gn(43, 1.9), 2.05, .5) * (noise(44, ((6, 1), (14, .8))) * .9 + .25); gr = noise(45, ((150, 1), (300, .9))); tx, ty = r.normal(0, .010, (2, ny, nx)); sag = noise(46, ((3, 1), (8, .7), (20, .5)))
    chip = cut(gn(47, 11) + .5 * gn(147, 3.5) + .5 * (1 - f), 2.75, .12); T = r.normal(0, 1, (ny, nx)).astype(np.float32)[iy, ix]; sc = blur(strokes(48, 60, 300, [1, 2, 3], .15, ang=0.), .7); film = noise(49, ((2, 1), (6, .8), (18, .5)))
    h = f * 7.5 - pore * 3.6 * f + gr * 1.6 + sag * 9 - chip * 2.4 - sc * .8; rough = .36 + .22 * (1 - f) + .20 * film + .12 * gr + .32 * chip + .2 * pore - .10 * sc
    a = .82 * (1 + .025 * T) * (.97 + .05 * gr) * (.80 + .20 * f) * (1 - .38 * pore) * (1 - .12 * np.clip(film * 1.5 - .6, 0, 1)); a = np.repeat(a[..., None], 3, -1); a = mix(a, a * np.array([.9, .82, .68]), np.clip(sag * 1.5 - .6, 0, .7) * .42); a = mix(a, hexl('#8d8577') * (.75 + .5 * gr[..., None]), chip * .85); a = mix(a, hexl('#3b362f'), sc * .32)
    save('block', a, slope(tx[iy, ix].astype(np.float32), ty[iy, ix].astype(np.float32), h, .36), rough, np.clip(.5 + .5 * f, 0, 1) * (1 - .4 * pore), norm01(h))
# ------------------------------------------------------------------ mineral ceiling tile in a T grid, 60 cm, 8 x 8 = 4.8 m
def ceilgrid():
    N = 8; q = S // N; y, x = np.mgrid[0:S, 0:S]; ix, iy = x // q, y // q; u, v = x % q, y % q; d = np.minimum(np.minimum(u, q - 1 - u), np.minimum(v, q - 1 - v)); bar = d < 5; lip = (d >= 5) & (d < 8); r = np.random.default_rng(51); T = r.normal(0, 1, (N, N)).astype(np.float32); new = np.zeros((N, N), bool); new[[1, 5, 6], [6, 2, 5]] = True; up = (4, 7)
    fis = cut(gn(52, 1.7, 2.6), 1.75, .5) * .8; pin = np.clip((np.random.default_rng(53).random((S, S)).astype(np.float32) - .985) * 60, 0, 1); pin = np.clip(blur(pin, .7) * 2.4, 0, 1); fine = noise(54, ((250, 1), (500, 1))); st = np.zeros((S, S), np.float32); rg = np.zeros((S, S), np.float32); w = noise(55, ((8, 1), (20, .8), (50, .5)))
    for cy, cx, R in ((2.35, 2.6, .52), (2.6, 3.1, .3), (6.4, .55, .42), (4.5, 4.9, .22)):
        D = np.hypot((x / q - cx), (y / q - cy)) + (w - .5) * .42; st = np.maximum(st, np.clip((R - D) * 5, 0, 1)); rg = np.maximum(rg, np.exp(-((D - R) / .035) ** 2)); rg = np.maximum(rg, .6 * np.exp(-((D - R * .72) / .03) ** 2))
    W = new[iy, ix]; U = (iy == up[0]) & (ix == up[1]); face = ~bar & ~lip; a = .86 * (1 + .018 * T[iy, ix]) * (1 - .30 * fis - .34 * pin) * (.98 + .03 * fine); a = np.repeat(a[..., None], 3, -1) * np.array([1, .972, .905]); a = np.where(W[..., None], a * np.array([1.06, 1.09, 1.15]), a)
    clean = a.copy(); sf = (st * .55 + rg * .8) * face * ~W; a = mix(a, a * np.array([.70, .52, .32]), np.clip(sf, 0, 1)); rust = np.clip(noise(56, ((9, 1), (30, .8))) * 2 - 1.25, 0, 1); fin = lambda a, k: np.where(bar[..., None], mix(np.broadcast_to(hexl('#c9c3b2'), (S, S, 3)), hexl('#7d5a3b'), rust * k), np.where(lip[..., None], a * .42, a)); a = fin(a, .7); save('ceilstain', a); a = fin(clean, .25)
    h = np.where(bar, 7., np.where(lip, 0., 4.5)) - fis * 2.2 - pin * 1.6 + fine * .7 ; tx, ty = r.normal(0, .02, (2, N, N)); rough = np.where(bar, .48, .90); save('ceilgrid', a, slope(np.where(face, tx[iy, ix], 0).astype(np.float32), np.where(face, ty[iy, ix], 0).astype(np.float32), h.astype(np.float32), .34), rough, np.where(lip, .5, 1.), None)
# ------------------------------------------------------------------ vinyl floor tile 30 cm, 8 x 8 = 2.4 m, waxed, streaked
def vct():
    N = 8; q = S // N; y, x = np.mgrid[0:S, 0:S]; ix, iy = x // q, y // q; u, v = x % q, y % q; d = np.minimum(np.minimum(u, q - 1 - u), np.minimum(v, q - 1 - v)).astype(np.float32); r = np.random.default_rng(61); T = r.normal(0, 1, (N, N)).astype(np.float32)[iy, ix]
    s1 = norm01(blur(np.random.default_rng(62).random((S, S)).astype(np.float32), (2.2, 34))); s2 = norm01(blur(np.random.default_rng(63).random((S, S)).astype(np.float32), (34, 2.2))); odd = (ix + iy) % 2 == 0; streak = np.where((ix * 3 + iy) % 2 == 0, s1, s2); streak = np.clip((streak - .5) * 2.6 + .5, 0, 1)
    A_, B_ = hexl('#b3a78c'), hexl('#5e3a32'); col = np.where(odd[..., None], mix(np.broadcast_to(A_, (S, S, 3)), hexl('#8f7d61'), streak * .55), mix(np.broadcast_to(B_, (S, S, 3)), hexl('#83574a'), streak * .5)); rep = {(2, 5): '#a89f8c', (3, 5): '#74503f', (6, 1): '#523230'}
    for (a, b), c in rep.items(): m = (iy == a) & (ix == b); col[m] = (hexl(c) * (.9 + .2 * streak[m][:, None]))
    edge = np.clip(1.6 - d, 0, 1); hz = noise(64, ((2, 1), (5, .9), (13, .6), (40, .4))); heel = blur(strokes(65, 60, 90, [3, 4, 6], 1.1), 1.); hair = strokes(66, 500, 160, 1, .5); dull = np.clip(hz * 1.8 - .7, 0, 1); lift = np.zeros((N, N), np.float32); lift[4, 2] = 1
    col = col * (1 + .035 * T[..., None]) * (1.03 - .12 * hz[..., None]); col = mix(col, col * np.array([.80, .73, .6]), dull * .6); col = mix(col, hexl('#17130f'), np.clip(edge * .75 + heel * .55, 0, 1)); cn = np.clip(1 - np.hypot(np.minimum(u, q - 1 - u), np.minimum(v, q - 1 - v)) / 30 + (noise(67, ((60, 1),)) - .5) * .6, 0, 1) * ((ix * 5 + iy * 3) % 11 == 0); col = mix(col, hexl('#5f5546'), np.clip(cn * 2, 0, 1) * .8)
    tx, ty = r.normal(0, .010, (2, N, N)); h = -edge * 1.6 + hz * 14 - hair * .3 + lift[iy, ix] * np.clip(d / 40, 0, 1) * 5 - np.clip(cn * 2, 0, 1) * 1.6; rough = .26 + .30 * dull + .16 * hair + .25 * heel + .3 * edge + .05 * streak + np.clip(cn * 2, 0, 1) * .4
    save('vct', col, slope(tx[iy, ix].astype(np.float32), ty[iy, ix].astype(np.float32), h, .30), rough); g = col.mean(-1, keepdims=True); bw = np.where(odd[..., None], col * np.array([1.05, 1.06, 1.08]), g * np.array([.42, .42, .41])); save('vct_bw', bw)
    P_ = mix(np.broadcast_to(hexl('#e9e6df'), (S, S, 3)), hexl('#bdb8ad'), streak * .6); P_ = P_ * (1 + .05 * T[..., None]) * (1.03 - .12 * hz[..., None]); P_ = mix(P_, P_ * np.array([.80, .73, .6]), dull * .6); P_ = mix(P_, hexl('#17130f'), np.clip(edge * .75 + heel * .55, 0, 1)); save('vct_plain', mix(P_, hexl('#5f5546'), np.clip(cn * 2, 0, 1) * .8))
# ------------------------------------------------------------------ masks that turn existing grain into used metal and used wood
def brass():
    """brushed metal, lacquer worn off by hands: fingers, wipes, tarnish. albedo is a tint map for mat_brass, 1 m"""
    m = Image.open(f'{TX.OUT}/brushed_m.png'); a = np.asarray(m.resize((S, S), Image.LANCZOS), np.float32)[..., 3] / 255; a = norm01(a); br = norm01(blur(np.random.default_rng(71).random((S, S)).astype(np.float32), (.8, 60))); tar = noise(72, ((3, 1), (7, .9), (18, .7), (50, .4))); spot = cut(gn(73, 3.2) + .7 * gn(173, 40), 2.7, .3)
    fg = np.zeros((S, S), np.float32); q = random.Random(9)
    for _ in range(34):       # prints, four fingers side by side, ridges about 0.5 mm
        cx, cy, an = q.random() * S, q.random() * S, q.gauss(.2, .5)
        for k in range(q.choice((1, 2, 4))):
            ox, oy = cx + k * 44 * math.cos(an + 1.57), cy + k * 44 * math.sin(an + 1.57); X, Y = np.meshgrid(np.arange(-30, 31), np.arange(-44, 45)); xr = X * math.cos(an) + Y * math.sin(an); yr = -X * math.sin(an) + Y * math.cos(an); e = np.clip(1.15 - np.hypot(xr / 17, yr / 25), 0, 1); ri = .5 + .5 * np.sin(np.hypot(xr, yr * .7 + 9) * 2.0); b = np.clip(e * 3, 0, 1) * (.45 + .55 * ri) * q.uniform(.4, 1); I, J = (Y + int(oy)) % S, (X + int(ox)) % S; fg[I, J] = np.maximum(fg[I, J], b)
    wp = blur(strokes(74, 40, 420, [26, 40, 60], .8), 9); hair = strokes(75, 260, 220, 1, .2, ang=0.); rough = .30 + .10 * br + .10 * (1 - a) + .30 * np.clip(tar * 1.6 - .5, 0, 1) - .10 * wp + .20 * fg + .3 * spot + .12 * hair
    c = np.broadcast_to(hexl('#d9d2c4'), (S, S, 3)); c = mix(c, hexl('#9c8a68'), np.clip(tar * 1.7 - .55, 0, 1) * .75); c = mix(c, hexl('#6e6047'), spot * .6); c = c * (.92 + .12 * br[..., None]) * (1 - .10 * fg[..., None]); save('brasswork', c, slope(np.zeros_like(tar), np.zeros_like(tar), br * 1.1 + tar * 8 - hair * .4, .30), rough)
    c = mix(np.broadcast_to(hexl('#dededb'), (S, S, 3)), hexl('#b3b0a8'), np.clip(tar * 1.7 - .55, 0, 1) * .5); c = mix(c, hexl('#8b867b'), spot * .45); save('steelwork', c * (.92 + .12 * br[..., None]) * (1 - .10 * fg[..., None]))
def oak():
    """smoked oak veneer: grain of the CC0 set Wood094 (already in the project), open pores, lacquer worn at hand height. 1.5 m"""
    g = np.asarray(Image.open(f'{TX.OUT}/veneer_a.jpg').convert('L').resize((S, S), Image.LANCZOS), np.float32) / 255; g = np.clip((g - g.mean()) / g.std() * .16 + .5, 0, 1); po = norm01(blur(np.random.default_rng(81).random((S, S)).astype(np.float32), (.6, 11))); po = np.clip((po - .62) * 6, 0, 1); ray = norm01(blur(np.random.default_rng(82).random((S, S)).astype(np.float32), (3.2, 5))); ray = np.clip((ray - .66) * 5, 0, 1) * (noise(83, ((3, 1), (8, .8))) > .5)
    lac = noise(84, ((2, 1), (5, .9), (12, .6), (36, .4))); sc = strokes(85, 170, 200, 1, .3); hit = blur(strokes(86, 18, 30, [3, 5], .8), .8); pl = np.zeros((S, S), np.float32); y = np.arange(S);
    for k in range(4): pl[np.abs(y - k * S // 4) < 2] = 1
    tone = np.repeat(np.array([0, .05, -.04, .03], np.float32), S // 4)[:, None]; v = np.clip(g + tone, 0, 1); a = mix(np.broadcast_to(hexl('#7a5638'), (S, S, 3)), hexl('#4a3020'), 1 - v); a = a * (1 - .45 * po[..., None]) + ray[..., None] * .035; a = mix(a, a * np.array([1.22, 1.2, 1.15]), np.clip(lac * 1.6 - .75, 0, 1) * .6); a = mix(a, hexl('#a98f6b'), np.clip(sc * .35 + hit * .7, 0, 1)); a = a * (1 - .7 * pl[..., None])
    rough = .30 + .12 * (1 - v) + .28 * np.clip(lac * 1.7 - .6, 0, 1) + .25 * po + .2 * sc + .3 * hit + .3 * pl; h = -po * 1.1 + g * 1.6 + lac * 5 - sc * .3 - hit * 1.6 - pl * 2.4; save('oak', a, slope(np.zeros_like(g), np.zeros_like(g), h, .32), rough, 1 - .4 * pl)
def laminate():
    """shop furniture: coloured laminate, bleached, corners and edges knocked white. tint it. 1 m"""
    n = noise(91, ((3, 1), (7, .8), (20, .5))); sc = strokes(92, 260, 260, 1, .3); de = blur(strokes(93, 30, 60, [2, 4], .5), .8); sm = smudge(94, 40); d = noise(95, ((160, 1), (320, 1))); a = .82 * (1 - .10 * n) * (1 - .05 * sm); a = np.repeat(a[..., None], 3, -1); a = mix(a, np.array([.86, .83, .76]), np.clip(n * 1.5 - .6, 0, .5)); a = mix(a, hexl('#b9ac96'), np.clip(sc * .22 + de * .6, 0, 1)); rough = .38 + .22 * n + .15 * sc + .25 * de - .12 * sm + .05 * d; save('laminate', a, slope(np.zeros_like(n), np.zeros_like(n), n * 8 + d * .5 - sc * .3 - de * 1.4, .3), rough)
def playmat():
    """2 x 2 foam mats of 1 m, thirty years of socks: bleached, rubbed through on the ways, one replaced, seams black"""
    old = Image.open(f'{TX.OUT}/mats_play_a.jpg').resize((S, S), Image.LANCZOS); o = np.asarray(old, np.float32) / 255; key = [hexl(c) for c in ('#f4b41a', '#4a7bd8', '#e8503a', '#2aa7a0')]; new = [hexl(c) for c in ('#a48449', '#5b6875', '#7e4238', '#4f6b64')]
    D = np.stack([np.linalg.norm(o / np.maximum(o.max(-1, keepdims=True), .05) - k / k.max(), axis=-1) for k in key], -1); i = D.argmin(-1); lum = np.clip(o.max(-1) / .85, 0, 1); a = np.stack(new)[i]; n = noise(97, ((3, 1), (6, .9), (15, .6), (50, .4))); f = noise(98, ((180, 1), (360, .8))); rub = np.clip(n * 1.8 - .7, 0, 1); a = a * (.35 + .65 * lum[..., None]) * (.93 + .12 * f[..., None]); a = mix(a, np.array([.58, .54, .47]), rub * .42); hl = blur(strokes(99, 40, 60, [4, 7], .9), 2); a = mix(a, a * .55, hl * .6)
    seam = np.clip(1 - lum, 0, 1); h = f * 1.7 * (1 - .6 * rub) - blur(seam, 1.5) * 9 + n * 10 - hl * 2; rough = .62 - .16 * rub + .10 * f + .15 * hl; save('mats_play', a, slope(np.zeros_like(n), np.zeros_like(n), h, .34), rough, 1 - .5 * blur(seam, 2))
SETS = dict(glaze=glaze, terra=terra, paint=paint, block=block, ceilgrid=ceilgrid, vct=vct, brass=brass, oak=oak, laminate=laminate, playmat=playmat)
def sheet(path, names):
    """every set lit by one low lamp from the left, as the game will show it"""
    W = 512; im = Image.new('RGB', (W * 4, (W + 24) * -(-len(names) // 4)), '#101010'); d = ImageDraw.Draw(im)
    for i, (alb, nm, tint) in enumerate(names):
        a = np.asarray(Image.open(f'{TX.OUT}/{alb}_a.jpg').convert('RGB'), np.float32)[:1024, :1024] / 255 * hexl(tint); n = np.asarray(Image.open(f'{TX.OUT}/{nm}_n.jpg').convert('RGB'), np.float32)[:1024, :1024] / 127.5 - 1; m = np.asarray(Image.open(f'{TX.OUT}/{nm}_m.png'), np.float32)[:1024, :1024, 3] / 255; a = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
        h = a.shape[0]; y, x = np.mgrid[0:h, 0:h] / h; P = np.stack([x, 1 - y, 0 * x], -1); L = np.array([.15, 1.05, .45]) - P; r2 = (L ** 2).sum(-1, keepdims=True); L /= np.sqrt(r2); V = np.array([.5, -.6, 1.1]) - P; V /= np.linalg.norm(V, axis=-1, keepdims=True); H = L + V; H /= np.linalg.norm(H, axis=-1, keepdims=True); n /= np.linalg.norm(n, axis=-1, keepdims=True)
        nl = np.clip((n * L).sum(-1), 0, 1); nh = np.clip((n * H).sum(-1), 0, 1); al = np.maximum((1 - m) ** 2, .003); D = al ** 2 / (math.pi * (nh ** 2 * (al ** 2 - 1) + 1) ** 2); f = .04 + .5 * (1 - np.clip((V * H).sum(-1), 0, 1)) ** 5; c = (a / math.pi + (f * D * .25)[..., None]) * nl[..., None] / r2 * 2.6; c = c / (1 + c * .35); c = np.clip(c, 0, 1) ** (1 / 2.2)
        q = Image.fromarray((c * 255).astype(np.uint8)).resize((W, W), Image.LANCZOS); im.paste(q, (i % 4 * W, i // 4 * (W + 24))); d.text((i % 4 * W + 6, i // 4 * (W + 24) + W + 5), f'{alb} {tint}', fill='white')
    im.save(path)
if __name__ == '__main__':
    a = [x for x in sys.argv[1:] if not x.startswith('--')]
    if '--sheet' not in sys.argv or a:
        for n in a or list(SETS): SETS[n](); print('ok', n, flush=True)
