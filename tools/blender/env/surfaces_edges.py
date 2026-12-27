"""Surfaces of the edges of the mall: the parking level, the roof, the lot outside and the sky over it. Computed, own work, nothing is downloaded
(the slab starts from the set `concretefloor`, CC0, see docs/tech/credits-env.md).
python surfaces_edges.py [parkfloor parkbay gravel asphalt nightsky]     same channels as surfaces.py
parkbay is an atlas: 4 x 2 bays of 2.5 x 5 m on 10 m, each with its own drips; zones/edges.py deals them out."""
import math, os, sys, random
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
from scipy.spatial import cKDTree
import textures as TX, surfaces as SF
from surfaces import S, hexl, noise, gn, cut, norm01, mix, blur, slope, save, strokes, cells
def cracks(seed, n, length, width, s=S):
    """shrinkage cracks: they run, kink and fork, and never close to a ring"""
    r = random.Random(seed); im = Image.new('L', (s, s), 0); d = ImageDraw.Draw(im)
    def go(x, y, a, L, w, depth):
        P = [(x, y)]; a0 = a
        while L > 0:
            q = r.uniform(5, 20); a += r.gauss(0, .30) - (a - a0) * .10; x += q * math.cos(a); y += q * math.sin(a); L -= q; P.append((x, y))
            if depth < 2 and r.random() < .028: go(x, y, a + r.choice((-1, 1)) * r.uniform(.5, 1.2), L * r.uniform(.3, .8), max(1, w - 1), depth + 1)
        for ox in (-s, 0, s):
            for oy in (-s, 0, s):
                if max(p[0] for p in P) + ox < 0 or min(p[0] for p in P) + ox > s or max(p[1] for p in P) + oy < 0 or min(p[1] for p in P) + oy > s: continue
                d.line([(p[0] + ox, p[1] + oy) for p in P], fill=255, width=w, joint='curve')
    for _ in range(n): go(r.random() * s, r.random() * s, r.random() * 6.283, length * r.uniform(.4, 1.3), width, 0)
    return np.asarray(im, np.float32) / 255
def slab(seed):
    """trowelled car park slab on 10 m: colour, height, roughness"""
    src = np.asarray(Image.open(f'{TX.OUT}/concretefloor_a.jpg').convert('L').resize((S // 2, S // 2)), np.float32) / 255; src = np.tile(src, (2, 2)); src = np.roll(src, seed * 311, (0, 1)); src = src - blur(src, 40)
    big = gn(seed, 210); mid = gn(seed + 1, 46); fine = gn(seed + 2, 5); wear = np.clip(.5 + .22 * big + .10 * mid, 0, 1)
    a = np.repeat((.415 + .055 * (wear - .5) + .012 * mid + .010 * fine + src * .5)[..., None], 3, -1) * np.array([1.04, 1.0, .925]); rough = .60 - .16 * wear + .05 * fine
    sp = (cells(seed + 3, 9)[1] > 3.7) * cut(gn(seed + 4, 3.), 1.1, .4); a = mix(a, a * .72, sp * .5)
    # hair cracks, a few filled with tar
    hair = blur(cracks(seed + 5, 7, 900, 1), .6) * 1.5; tar = np.clip(blur(cracks(seed + 6, 2, 1300, 11), 2.2) * 1.5 + .12 * gn(seed + 7, 5) - .15, 0, 1) if seed != 341 else np.zeros((S, S), np.float32); hair = np.clip(hair, 0, 1)
    a = mix(a, hexl('#2c2823'), hair * .62); a = mix(a, hexl('#1c1a15'), tar * .84); rough = rough - .28 * tar + .2 * hair
    h = fine * .5 + mid * 1.5 + src * 9 - hair * 3 + tar * 1.6; return a, h, rough
def lay(a, rough, m, col, k, r, kr):
    return mix(a, hexl(col), m * k), rough + (r - rough) * m * kr
def parkfloor():
    a, h, rough = slab(301); y, x = np.mgrid[0:S, 0:S].astype(np.float32); px = S / 10
    for q in (0, S // 2):      # sawn joints every 5 m, broken edges, dirt in them
        for d in (np.abs((x - q + S / 2) % S - S / 2), np.abs((y - q + S / 2) % S - S / 2)): j = np.clip(2.2 - d + .5 * gn(311, 7), 0, 1); a = mix(a, hexl('#1f1c18'), j * .85); h = h - j * 5; halo = np.exp(-(d / 14) ** 2) * (.4 + .3 * gn(312, 20)); a = mix(a, a * .74, np.clip(halo, 0, 1) * .6)
    r = random.Random(5); im = Image.new('L', (S, S), 0); D = ImageDraw.Draw(im)      # tyres turning: pairs of long bows
    for i in range(9):
        cx, cy, R0, a0 = r.random() * S, r.random() * S, r.uniform(3.2, 7.5) * px, r.uniform(0, 360); ln = r.uniform(24, 70); v = int(r.uniform(40, 150))
        for q in (0, 1.52 * px):
            R = R0 + q
            for ox in (-S, 0, S):
                for oy in (-S, 0, S): D.arc((cx - R + ox, cy - R + oy, cx + R + ox, cy + R + oy), a0, a0 + ln, fill=v, width=int(.17 * px))
    t = blur(np.asarray(im, np.float32) / 255, 3) * np.clip(.7 + .35 * gn(313, 12), 0, 1); a, rough = lay(a, rough, t, '#191714', .62, .38, .6)
    oil = np.zeros((S, S), np.float32)
    for i in range(26): cx, cy, q = r.random() * S, r.random() * S, r.uniform(.03, .16) * px * (1 if i % 5 else 2.4); d = np.hypot((x - cx + S / 2) % S - S / 2, (y - cy + S / 2) % S - S / 2); oil = np.maximum(oil, np.clip(1.25 - d / q + .22 * gn(320, 9), 0, 1) * r.uniform(.4, 1))
    a, rough = lay(a, rough, blur(oil, 2.), '#15120e', .78, .24, .8); damp = cut(gn(330, 260) + .16 * gn(331, 34), 1.15, .35); a = mix(a, a * np.array([.62, .60, .58]), damp * .8); rough = rough - .30 * damp
    save('parkfloor', a, slope(np.zeros_like(x), np.zeros_like(x), h.astype(np.float32), .30), np.clip(rough, .12, .95), None, norm01(h))
def parkbay():
    a, h, rough = slab(341); y, x = np.mgrid[0:S, 0:S].astype(np.float32); w, l = S // 4, S // 2; px = S / 10; r = random.Random(12); n1, n2, n3 = gn(350, 3.2), gn(351, 14), gn(352, 40)
    for j in range(2):
        for i in range(4):
            ys, xs = slice(j * l, j * l + l), slice(i * w, i * w + w); u, v = (x[ys, xs] - i * w) / w, (y[ys, xs] - j * l) / l; A_, R_ = a[ys, xs], rough[ys, xs]; N1, N2, N3 = n1[ys, xs], n2[ys, xs], n3[ys, xs]; use = r.uniform(.45, 1.)
            # two tyre lanes, dark and closed by rubber, ending at the stop
            tr = sum(np.exp(-((u - c) / .052) ** 2) for c in (.5 - .3 + r.uniform(-.02, .02), .5 + .3 + r.uniform(-.02, .02))) * np.clip((v - .09) * 9, 0, 1) * (.75 + .2 * N3); A_, R_ = lay(A_, R_, np.clip(tr, 0, 1), '#2a2722', .40 * use, .36, .55)
            # what thirty years of engines left under the bonnet: v = 0 is the wall side
            m = np.zeros_like(u)
            for k in range(r.randint(3, 7)): cx, cy, q = r.gauss(.5, .07), r.uniform(.16, .36), r.uniform(.02, .085); d = np.hypot((u - cx), (v - cy) * 2); m = np.maximum(m, np.clip((1.05 - d / q) * 1.6 + .12 * N2 + .06 * N1, 0, 1) * r.uniform(.5, 1))
            if i + j * 4 in (2, 5): d = np.hypot((u - .5) * .9, (v - .34) * 1.6); m = np.maximum(m, np.clip((.21 - d) * 9 + .16 * N2 + .26 * N3 + .07 * N1, 0, 1))      # the one that never came back for its oil pan
            A_, R_ = lay(A_, R_, m, '#14110d', .80, .20, .85); rim = np.clip(1 - np.abs(m - .22) * 6, 0, 1); A_ = mix(A_, A_ * np.array([.72, .66, .56]), rim * .5)
            # lines: two coats, the older one a hand beside the new one, eaten where wheels cross
            for q, col, s_, off in ((0, '#b9ae90', 1, .0), (0, '#c9c0a6', 0, .008)):
                for side in (0, 1):
                    d = np.abs(u - side + (off * (1 if side else -1) if s_ == 0 else (.018 if side else -.018))) * 2.5; ln = np.clip((.052 - d) * 120, 0, 1) * (v < .965); eat = cut(N1 * .5 + N2 * .75 + .7 * np.clip((v - .72) * 4, 0, 1) + (.55 if s_ else 0), .62, .35); A_, R_ = lay(A_, R_, ln * (1 - eat), col, .80, .46, .7)
            a[ys, xs], rough[ys, xs] = A_, R_
    save('parkbay', a, slope(np.zeros_like(x), np.zeros_like(x), h.astype(np.float32), .30), np.clip(rough, .10, .95), None, norm01(h))
def stones(seed, spacing, s=S):
    i, d, n = cells(seed, spacing); r = np.random.default_rng(seed + 1); return i, d, r, n
def gravel():
    """river pebbles in bitumen, 2 m: warm grey, a few pale, a few red, moss where water stands"""
    i, d, r, n = stones(361, 24); hs = np.clip(d / 9, 0, 1) ** .55; t = r.random(n).astype(np.float32); k = r.normal(0, 1, (2, n)).astype(np.float32); pal = np.array([hexl(c) for c in ('#77706a', '#8b8378', '#5f5a55', '#a09889', '#6d5f55', '#7c6a5c')]); a = pal[(t * 5.99).astype(int)][i] * (.86 + .28 * r.random(n).astype(np.float32)[i][..., None]) * (.84 + .16 * hs[..., None])
    a = mix(np.broadcast_to(hexl('#24211e'), a.shape), a, np.clip(d / 2.6, 0, 1)); a = a * (1 + .05 * gn(364, 1.6)[..., None]); mo = cut(gn(365, 90) + .3 * gn(366, 14), 1.05, .5); a = mix(a, hexl('#3d3f2c'), mo * .38 * (1 - .5 * hs)); di = np.clip(.5 + .3 * gn(367, 120), 0, 1); a = a * (.86 + .2 * di[..., None])
    save('gravel', a, slope(k[0][i] * .10, k[1][i] * .10, (hs * 11).astype(np.float32), .42), np.clip(.86 - .22 * hs - .1 * mo, .3, .95), np.clip(.35 + .65 * hs, 0, 1), hs)
def asphalt():
    """rolled asphalt after rain, 4 m: small stone, sealed cracks, wet in the low places"""
    i, d, r, n = stones(371, 9); b = r.random(n).astype(np.float32)[i]; hs = np.clip(d / 3.4, 0, 1); lum = .125 + .075 * b * hs + .012 * gn(374, 60); pale = (b > .93) * hs; a = np.repeat((lum + .13 * pale)[..., None], 3, -1) * np.array([1.0, .985, .95]); low = np.clip(.5 + .28 * gn(375, 230) + .12 * gn(376, 50), 0, 1); wet = cut(low, .56, .22)
    tar = np.clip(blur(cracks(377, 6, 1500, 15), 3) * 1.5 - .1 + .10 * gn(378, 6), 0, 1); a = mix(a, hexl('#0f0e0d'), tar * .8); a = a * (1 - .34 * wet[..., None]); rough = .80 - .10 * hs - .52 * wet * (1 - .35 * hs) - .22 * tar; patch = cut(gn(380, 200), 1.35, .02); a = mix(a, a * 1.35, patch * .4)
    save('asphalt', a, slope(np.zeros_like(hs), np.zeros_like(hs), (hs * 3.6 * (1 - .75 * wet) * (1 - .8 * tar)).astype(np.float32), .42), np.clip(rough, .12, .95), None, hs)
def nightsky():
    """panorama 2:1, u = azimuth (0 = east, .25 = south, .5 = west, .75 = north), v up from the horizon to the zenith on the upper half only.
    Low cloud with the moon behind it; a town somewhere in the south-west; before dawn the east is a shade less black"""
    W, H = 2048, 1024; u, v = np.meshgrid((np.arange(W) + .5) / W, 1 - (np.arange(H) + .5) / H); el = np.radians(v * 90.); az = u * 2 * math.pi; r = np.random.default_rng(9); se, ce = np.sin(el), np.cos(el); K = 1 / (se + .10)
    def sheet(seed, f, sx=1., sy=1.):      # a flat layer of cloud seen from below: it runs together at the horizon and has no streaks at the zenith
        n = gn(seed, 60) + .55 * gn(seed + 1, 26) + .32 * gn(seed + 2, 12) + .18 * gn(seed + 3, 5); X = np.cos(az) * ce * K * f * sx * S; Y = np.sin(az) * ce * K * f * sy * S; o = nd.map_coordinates(n, [Y % S, X % S], order=1, mode='grid-wrap'); return o / 1.2
    far = np.clip(se / .16, 0, 1); c = cut(sheet(400, .085, 1., .55) * (.35 + .65 * far), -.35, 1.5); c2 = cut(sheet(410, .16, .8, 1.) * (.35 + .65 * far), -.1, 1.7)
    d = np.degrees(np.arccos(np.clip(se * math.sin(math.radians(52)) + ce * math.cos(math.radians(52)) * np.cos(az - .62 * 2 * math.pi), -1, 1))); halo = np.exp(-(d / 9) ** 2) * .55 + np.exp(-(d / 26) ** 2) * .5
    # light, not colour: everything here is grey, a breath colder where the moon is, a breath warmer over the town
    lum = .010 + .012 * c * (1 - .5 * c2) + halo * (.012 + .060 * c * (1 - .62 * c2)); a = lum[..., None] * np.array([.97, 1., 1.05])
    g = lambda q, w, h, k: k * np.exp(-(((u - q + .5) % 1 - .5) / w) ** 2) * np.exp(-np.degrees(el) / h); a = a + (g(.40, .11, 6.5, .055) + g(.13, .07, 3.6, .024) + g(.40, .3, 16, .010))[..., None] * np.array([1.12, 1., .84]) * (.5 + .8 * c[..., None]) + g(0., .2, 8., .013)[..., None] * np.array([.96, 1., 1.05])
    st = np.where(r.random((H, W)) > .99955, r.uniform(.1, .5, (H, W)), 0) * np.clip(1 - c * 1.8 - c2, 0, 1) * np.clip((np.degrees(el) - 8) / 20, 0, 1); a = a + nd.gaussian_filter(st, .5)[..., None] * 1.1
    a = np.clip(a * 4, 0, 1) ** (1 / 2.2); a = a + r.normal(0, .004, (H, W, 1)); Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{TX.OUT}/nightsky_a.jpg', quality=95, subsampling=0)      # stored four times as bright as it is: the material takes that back
def glassroof():
    """the glass roof seen from outside at night, lit from below: four bays side by side, one slope high (v = 0 at the gutter). Wired glass, soot that runs down from every bar, leaves in the gutter, soft pools where the lamps of the hall hang"""
    W, H = 2048, 1024; u, v = np.meshgrid((np.arange(W) + .5) / W, 1 - (np.arange(H) + .5) / H); r = np.random.default_rng(31); G = lambda sx, sy, k: (lambda n: (n - n.mean()) / n.std())(nd.gaussian_filter(np.random.default_rng(k).normal(0, 1, (H, W)), (sy, sx), mode='wrap'))
    x = u * 8.; y = v * 5.5; lum = .34 + sum(a * np.exp(-(((x - cx + 4) % 8 - 4) / wx) ** 2 - ((y - cy) / wy) ** 2) for a, cx, cy, wx, wy in ((.62, 1.1, 1.5, 1.1, 1.0), (.5, 4.9, 1.9, 1.3, 1.2), (.3, 6.7, 4.1, .9, .9), (.24, 3.0, 4.4, .8, .8)))
    half = (v * 2) % 1; run = np.clip(G(5, 150, 32) * .5 + G(14, 220, 33) * .5, -.6, 2.2); soot = .16 + .13 * run + .10 * G(60, 60, 34) + .30 * np.exp(-half / .07) + .16 * np.exp(-(1 - half) / .05)
    bx = (x % (2 / 3.)); bx = np.minimum(bx, 2 / 3. - bx); soot = soot + .26 * np.exp(-bx / .035); sp = nd.gaussian_filter((r.random((H, W)) > .9992) * 1., 1.6); soot = soot + sp / sp.max() * .5
    lum = lum * (1 - np.clip(soot, 0, .92)); wire = np.minimum(np.abs((x / .05 + y / .05) % 1 - .5), np.abs((x / .05 - y / .05) % 1 - .5)); lum = lum * (1 - .10 * np.exp(-(wire / .09) ** 2))
    leaf = np.zeros((H, W), np.float32); Y, X = np.mgrid[:H, :W]
    for _ in range(150):
        b = r.random() < .5; cx, cy = r.uniform(0, W), H * (1 - (.5 if b else 0)) - abs(r.normal(0, 20)) - 6; a, l, w = r.uniform(0, 3.14), r.uniform(7, 15), r.uniform(3, 6); i0, i1, j0, j1 = max(0, int(cy - 18)), min(H, int(cy + 18)), max(0, int(cx - 18)), min(W, int(cx + 18)); p, q = X[i0:i1, j0:j1] - cx, Y[i0:i1, j0:j1] - cy
        leaf[i0:i1, j0:j1] = np.maximum(leaf[i0:i1, j0:j1], np.clip(1.6 - 1.6 * ((p * np.cos(a) + q * np.sin(a)) ** 2 / l ** 2 + (q * np.cos(a) - p * np.sin(a)) ** 2 / w ** 2), 0, 1))
    lum = lum * (1 - .93 * leaf); t = np.clip(soot, 0, 1)[..., None]; a = np.clip(lum, 0, 1)[..., None] * ((1 - t) * np.array([1., .90, .70]) + t * np.array([1., .80, .52]))
    Image.fromarray((np.clip(a, 0, 1) ** (1 / 2.2) * 255 + .5).astype(np.uint8)).save(f'{TX.OUT}/glassroof_a.jpg', quality=92, subsampling=0)
if __name__ == '__main__':
    for n in sys.argv[1:] or ('parkfloor', 'parkbay', 'gravel', 'asphalt', 'nightsky', 'glassroof'): globals()[n](); print(n, flush=True)
