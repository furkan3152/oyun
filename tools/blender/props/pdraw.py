"""Small 2D toolkit (PIL) used by make_prints.py: supersampled canvas, fitted/outlined/rotated text, Peeky as vector art, print ageing."""
import math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops
import glob, os
def _f(*names):
    for n in names:
        for r in ('/usr/share/fonts', '/usr/local/share/fonts', os.path.expanduser('~/.fonts')):
            g = glob.glob(f'{r}/**/{n}', recursive=True)
            if g: return g[0]
    raise SystemExit(f'font {names} missing')
FONTS = dict(black=_f('InterDisplay-Black.otf'), blackit=_f('InterDisplay-BlackItalic.otf'), bold=_f('Inter-Bold.otf'), med=_f('Inter-Medium.otf'), reg=_f('Inter-Regular.otf'), serif=_f('Caladea-Bold.ttf'), serifr=_f('Caladea-Regular.ttf'),
             serifit=_f('Caladea-BoldItalic.ttf'), script=_f('FreeSerifBoldItalic.ttf'), mono=_f('JetBrainsMono-Bold.ttf'), hand=_f('Caladea-Italic.ttf'), type=_f('FreeMonoBold.ttf'))
def hx(c, a=255):
    if isinstance(c, tuple): return c if len(c) == 4 else c + (a,)
    c = c.lstrip('#'); return tuple(int(c[i:i+2], 16) for i in (0, 2, 4)) + (a,)
class Cv:
    def __init__(s, w, h, bg='FFFFFF', S=2): s.w, s.h, s.S = w, h, S; s.im = Image.new('RGBA', (w * S, h * S), hx(bg)); s.d = ImageDraw.Draw(s.im)
    def _b(s, b): return [v * s.S for v in b]
    def rect(s, x, y, w, h, c, r=0, ol=None, ow=0):
        s.d.rounded_rectangle(s._b((x, y, x + w, y + h)), r * s.S, fill=hx(c) if c else None, outline=hx(ol) if ol else None, width=int(ow * s.S))
    def ell(s, cx, cy, rx, ry, c, ol=None, ow=0): s.d.ellipse(s._b((cx - rx, cy - ry, cx + rx, cy + ry)), fill=hx(c) if c else None, outline=hx(ol) if ol else None, width=int(ow * s.S))
    def poly(s, pts, c): s.d.polygon([(x * s.S, y * s.S) for x, y in pts], fill=hx(c))
    def line(s, pts, c, w): s.d.line([(x * s.S, y * s.S) for x, y in pts], fill=hx(c), width=max(1, int(w * s.S)), joint='curve')
    def over(s, im, x=0, y=0): s.im.alpha_composite(im, (int(x * s.S), int(y * s.S))) if x >= 0 and y >= 0 else s.im.paste(im, (int(x * s.S), int(y * s.S)), im); s.d = ImageDraw.Draw(s.im)
    def grad(s, a, b, x=0, y=0, w=None, h=None):
        w = w or s.w; h = h or s.h; a, b = np.array(hx(a), float), np.array(hx(b), float); t = np.linspace(0, 1, int(h * s.S))[:, None]
        col = (a * (1 - t) + b * t).astype(np.uint8)[:, None, :].repeat(int(w * s.S), 1); s.im.paste(Image.fromarray(col, 'RGBA'), (int(x * s.S), int(y * s.S))); s.d = ImageDraw.Draw(s.im)
    def rays(s, cx, cy, n, c, R=4000, off=0):
        for i in range(n):
            a = 2 * math.pi * i / n + off; b = a + math.pi / n; s.poly([(cx, cy), (cx + R * math.cos(a), cy + R * math.sin(a)), (cx + R * math.cos(b), cy + R * math.sin(b))], c)
    def dots(s, x, y, w, h, step, r, c, fade=0):
        ny = int(h / step) + 1
        for j in range(ny):
            for i in range(int(w / step) + 1):
                rr = r * (1 - fade * j / ny) if fade >= 0 else r * (1 + fade * (1 - j / ny))
                if rr > .3: s.ell(x + i * step + (j % 2) * step / 2, y + j * step, rr, rr, c)
    def stripes(s, x, y, w, h, n, c, slant=0):
        L = Image.new('RGBA', (int(w * s.S), int(h * s.S)), (0, 0, 0, 0)); d = ImageDraw.Draw(L); k = w / n
        for i in range(-int(abs(slant) / k) - 2, n + int(abs(slant) / k) + 2, 2): d.polygon([(v * s.S, u * s.S) for v, u in ((i * k, 0), ((i + 1) * k, 0), ((i + 1) * k + slant, h), (i * k + slant, h))], fill=hx(c))
        s.over(L, x, y)
    def star(s, cx, cy, R, r, n, c, rot=0): s.poly([(cx + (R if i % 2 == 0 else r) * math.cos(math.pi * i / n + rot), cy + (R if i % 2 == 0 else r) * math.sin(math.pi * i / n + rot)) for i in range(2 * n)], c)
    def txt(s, x, y, t, size, c='000000', f='black', a='mm', ow=0, oc='000000', sh=None, shc='000000', rot=0, skew=0, fit=None, sp=0, lh=1.08):
        fo = ImageFont.truetype(FONTS[f], max(6, int(size * s.S)))
        lines = t.split('\n'); 
        def width(l): return fo.getlength(l) + sp * s.S * max(0, len(l) - 1)
        W = max(width(l) for l in lines)
        if fit and W > fit * s.S: size *= fit * s.S / W; return s.txt(x, y, t, size, c, f, a, ow, oc, sh, shc, rot, skew, None, sp, lh)
        asc, desc = fo.getmetrics(); LH = size * lh * s.S; pad = int((ow + 6) * s.S + (abs(sh[0]) + abs(sh[1])) * s.S if sh else (ow + 6) * s.S)
        H = LH * (len(lines) - 1) + fo.getbbox('Hg')[3]; L = Image.new('RGBA', (int(W + 2 * pad + abs(skew) * H), int(H + 2 * pad)), (0, 0, 0, 0)); d = ImageDraw.Draw(L)
        def put(ox, oy, col, sw, sc):
            for i, l in enumerate(lines):
                lx = pad + {'l': 0, 'm': (W - width(l)) / 2, 'r': W - width(l)}[a[0]] + ox; ly = pad + i * LH + oy
                if sp:
                    for ch in l: d.text((lx, ly), ch, font=fo, fill=col, stroke_width=sw, stroke_fill=sc); lx += fo.getlength(ch) + sp * s.S
                else: d.text((lx, ly), l, font=fo, fill=col, stroke_width=sw, stroke_fill=sc)
        if sh: put(sh[0] * s.S, sh[1] * s.S, hx(shc), int(ow * s.S), hx(shc))
        put(0, 0, hx(c), int(ow * s.S), hx(oc) if ow else None)
        if skew: L = L.transform(L.size, Image.AFFINE, (1, skew, -skew * L.height / 2, 0, 1, 0), Image.BICUBIC)
        if rot: L = L.rotate(rot, Image.BICUBIC, expand=True)
        ax = {'l': pad, 'm': L.width / 2, 'r': L.width - pad}[a[0]] if not rot else L.width / 2; ay = {'t': pad, 'm': L.height / 2, 'b': L.height - pad}[a[1]] if not rot else L.height / 2
        px, py = int(x * s.S - ax), int(y * s.S - ay); s.im.alpha_composite(L.crop((max(0, -px), max(0, -py), L.width, L.height)), (max(0, px), max(0, py))) if px < s.im.width and py < s.im.height else None
        s.d = ImageDraw.Draw(s.im); return W / s.S
    def para(s, x, y, t, size, w, c='222222', f='reg', lh=1.3, a='l'):
        fo = ImageFont.truetype(FONTS[f], int(size * s.S)); out = []
        for p in t.split('\n'):
            cur = ''
            for word in p.split(' '):
                if fo.getlength(cur + ' ' + word) > w * s.S and cur: out.append(cur); cur = word
                else: cur = (cur + ' ' + word) if cur else word
            out.append(cur)
        for l in out:
            lx = x if a == 'l' else x + (w - fo.getlength(l) / s.S) / 2; s.d.text((lx * s.S, y * s.S), l, font=fo, fill=hx(c)); y += size * lh
        return y
    def smooth_poly(s, pts, c, n=10):
        out = []; m = len(pts)
        for i in range(m):
            p0, p1, p2, p3 = pts[i - 1], pts[i], pts[(i + 1) % m], pts[(i + 2) % m]
            for k in range(n):
                t = k / n; out.append(tuple(.5 * (2 * p1[j] + (p2[j] - p0[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (3 * p1[j] - p0[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in (0, 1)))
        s.poly(out, c); return out
    def done(s): return s.im.resize((s.w, s.h), Image.LANCZOS)

def peeky(cv, cx, cy, k, body='EDB224', dark='B97D12', belly='FBE9C4', night=False, bust=False, wave=False, rec=True, teeth=False):
    """cx, cy = centre of the face, k = half face width. Peeky: gumdrop plush, lens eyes, stitched grin, long arms, porcelain hands."""
    P = lambda *a: [(cx + x * k, cy + y * k) for x, y in a]; rnd = random.Random(7)
    if not bust:
        for sx in (-1, 1):
            if wave and sx == 1: arm = [(1.0, .75), (1.9, .2), (2.25, -.9), (2.6, -.9), (2.35, .55), (1.2, 1.5)]; hand = (2.42, -1.12)
            else: arm = [(sx * .95, .7), (sx * 1.75, 1.6), (sx * 1.85, 3.3), (sx * 1.45, 3.35), (sx * 1.3, 2.0), (sx * .8, 1.6)]; hand = (sx * 1.65, 3.55)
            cv.smooth_poly(P(*arm), dark if sx < 0 else body); cv.ell(cx + hand[0] * k, cy + hand[1] * k, .27 * k, .3 * k, 'FFFDF8', 'B9AFA2', .03 * k)
            for q in (-.17, -.06, .06, .17): cv.rect(cx + (hand[0] + q - .05) * k, cy + (hand[1] + (.12 if not (wave and sx == 1) else -.52)) * k, .1 * k, .4 * k, 'FFFDF8', .05 * k, 'B9AFA2', .02 * k)
            cv.rect(cx + (sx * .5 - .38) * k, cy + 3.0 * k, .76 * k, .95 * k, dark, .3 * k); cv.ell(cx + sx * .52 * k, cy + 3.95 * k, .52 * k, .26 * k, body, dark, .04 * k)
    top = [(-1.02, .3), (-.98, -.55), (-.55, -1.15), (0, -1.3), (.55, -1.15), (.98, -.55), (1.02, .3)]
    bot = [(1.18, 1.4), (1.3, 2.6), (.95, 3.35), (0, 3.55), (-.95, 3.35), (-1.3, 2.6), (-1.18, 1.4)] if not bust else [(1.2, 1.4), (1.35, 3.6), (-1.35, 3.6), (-1.2, 1.4)]
    cv.smooth_poly([(cx + x * k * 1.035, cy + (y * 1.02) * k) for x, y in top + bot], dark); out = cv.smooth_poly(P(*top, *bot), body)
    for i in range(0, len(out), 2):  # fuzzy outline
        x, y = out[i]; dx, dy = x - cx, y - (cy + k); L = math.hypot(dx, dy) or 1; a = rnd.uniform(.03, .09) * k; cv.line([(x - dx / L * a, y - dy / L * a), (x + dx / L * a * .8, y + dy / L * a * .8 + .03 * k)], body, .035 * k)
    cv.smooth_poly(P((-.75, 1.75), (0, 1.35), (.75, 1.75), (.88, 2.6), (.6, 3.2), (0, 3.35), (-.6, 3.2), (-.88, 2.6)), belly)
    for i in range(3): cv.line([(cx + (-.05 + .1 * i) * k, cy - 1.28 * k), (cx + (-.2 + .2 * i) * k, cy - (1.62 - .07 * abs(i - 1)) * k)], dark, .07 * k)
    # mouth: a grin that is far too wide, laced with stitches
    n = 26; up = [(-.88 + 1.76 * i / n, .28 + .42 * max(0, math.sin(math.pi * i / n)) ** .8 * .75) for i in range(n + 1)]; lo = [(x, .28 + 1.0 * max(0, math.sin(math.pi * i / n)) ** .72) for i, (x, _) in enumerate(up)]
    if teeth: cv.poly(P(*up, *lo[::-1]), '3A0D10')
    else:
        up = [(x * 1.02, .22 + .62 * max(0, math.sin(math.pi * i / n)) ** .85) for i, (x, _) in enumerate(up)]; lo = up
        for i in range(2, n - 1, 3): cv.line(P((up[i][0] - .02, up[i][1] - .11), (up[i][0] + .02, up[i][1] + .11)), '6B2A12', .045 * k)
    for i in range(2, n - 1, 2) if teeth else ():
        x0, x1 = up[i][0] + .012, up[min(n, i + 2)][0] - .012; h = lo[i + 1][1] - up[i + 1][1]
        cv.poly(P((x0, up[i][1]), (x1, up[min(n, i + 2)][1]), (x1 - .015, up[i + 1][1] + h * .4), (x0 + .015, up[i + 1][1] + h * .4)), 'FFF8E8'); cv.poly(P((x0 + .015, lo[i + 1][1] - h * .38), (x1 - .015, lo[i + 1][1] - h * .38), (x1, lo[min(n, i + 2)][1]), (x0, lo[i][1])), 'F0E4CC')
    cv.line(P(*up), '6B2A12', .05 * k); cv.line(P(*lo), '6B2A12', .06 * k)
    for sx in (-1, 1):
        cv.line(P((sx * .8, .12), (sx * 1.0, .42)), '6B2A12', .05 * k); cv.line(P((sx * .97, .14), (sx * .82, .44)), '6B2A12', .05 * k)
        ex, ey = cx + sx * .43 * k, cy - .38 * k
        cv.ell(ex, ey, .42 * k, .42 * k, '8B8F98'); cv.ell(ex, ey, .385 * k, .385 * k, '23242A'); cv.ell(ex, ey, .3 * k, .3 * k, '3A3D48'); cv.ell(ex, ey, .235 * k, .235 * k, '0B0C12'); cv.ell(ex, ey, .16 * k, .16 * k, '1E2A4A')
        if rec: cv.ell(ex, ey, .075 * k, .075 * k, 'FF2B1E')
        cv.ell(ex - .12 * k, ey - .15 * k, .085 * k, .06 * k, 'FFFFFF'); cv.ell(ex + .13 * k, ey + .14 * k, .035 * k, .03 * k, 'AFC4E8')

def age(im, amt=.5, seed=1, folds=True, fade='E8D9B0'):
    """Print ageing: paper noise, sun fade, creases, edge wear."""
    r = np.random.default_rng(seed); w, h = im.size; a = np.asarray(im.convert('RGB'), np.float32) / 255
    def cloud(n):
        q = Image.fromarray((r.random((n, max(2, int(n * w / h)))) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC); return np.asarray(q, np.float32) / 255
    n1 = cloud(6) * .6 + cloud(24) * .4; f = np.array(hx(fade)[:3], np.float32) / 255
    a = a * (1 - .16 * amt) + f * .16 * amt; a = a * (1 - amt * .16 * n1[..., None]); a += (r.random((h, w, 1)).astype(np.float32) - .5) * .035 * (.4 + amt)
    yy, xx = np.mgrid[0:h, 0:w]; e = np.minimum(np.minimum(xx, w - xx), np.minimum(yy, h - yy)) / (w * .03) + n1 * .9 - .55 * amt; ed = np.clip(1 - e, 0, 1)[..., None] * amt
    a = a * (1 - ed * .7) + f * ed * .7
    if folds:
        for c, ax in ((h * (.5 + r.uniform(-.004, .004)), 0), (w * .5, 1), (h * .25, 0), (h * .75, 0))[:2 if amt < .6 else 4]:
            d = np.abs((yy if ax == 0 else xx) - c + (n1 - .5) * 3); L = np.clip(1 - d / 1.6, 0, 1) * (n1 * .8 + .2) * amt; a = a * (1 - L[..., None] * .5) + .92 * L[..., None] * .5
            sh = np.clip(1 - np.abs((yy if ax == 0 else xx) - c - 5) / 7, 0, 1) * .10 * amt; a *= 1 - sh[..., None]
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).convert('RGBA')
