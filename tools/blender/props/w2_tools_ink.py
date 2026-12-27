"""Original 2D art of the second wave: a pen that writes (own letter skeletons, no font file), papers, plates, labels.
make(name) -> PIL image. Region names of the paper atlas start with 'w2_'. `python w2_tools_ink.py [cache]` draws the paper atlas T_w2_papers_A.jpg and w2_tools_uv.json; `... sheet out.png name...` a look at single pieces."""
import os, sys, json, math, random
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from pdraw import Cv, hx, age
# ------------------------------------------------------------------ letter skeletons: x-height 1, ascender 1.95, descender -.85; 'x,y x,y | x,y ...' strokes, last number = width
G = {}
def _g(src):
    for l in src.strip().splitlines():
        k, w, body = l.split(None, 2); G[k] = (float(w), [[tuple(float(q) for q in p.split(',')) for p in s.split()] for s in body.split('|')])
_g("""
a .95 .84,.86 .52,1.0 .12,.72 .10,.26 .36,.0 .68,.18 .86,.80 | .88,.98 .84,.40 .88,.06 1.02,.04
b .92 .14,1.92 .10,.90 .12,.08 | .12,.66 .44,.98 .80,.76 .80,.26 .46,-.02 .13,.14
c .82 .76,.80 .50,1.0 .16,.76 .08,.34 .34,.0 .74,.16
d .96 .82,.80 .50,.98 .14,.74 .10,.26 .36,.0 .70,.20 .84,.70 | .90,1.95 .84,.90 .86,.10 1.0,.04
e .84 .12,.50 .46,.56 .74,.70 .56,1.0 .22,.86 .08,.40 .34,.0 .76,.18
f .66 .72,1.74 .50,1.94 .32,1.62 .28,.80 .24,-.02 | .04,.94 .32,.98 .62,1.0
g .92 .80,.84 .48,1.0 .12,.74 .14,.30 .42,.10 .74,.34 .84,.82 | .86,.96 .84,.10 .66,-.66 .32,-.82 .06,-.56
h .94 .14,1.94 .12,1.0 .10,.0 | .12,.60 .42,.96 .72,.86 .76,.40 .80,.02
i .36 .16,.96 .14,.40 .18,.02 | .19,1.38 .22,1.42
j .42 .30,.96 .28,.0 .16,-.66 -.10,-.76 | .33,1.38 .36,1.43
k .84 .14,1.94 .11,.90 .10,.0 | .68,.96 .36,.62 .14,.46 | .30,.58 .54,.24 .80,.0
l .38 .16,1.95 .13,.90 .18,.08 .32,.02
m 1.42 .10,.96 .12,.40 .10,.0 | .12,.62 .36,.98 .60,.84 .62,.30 .62,.0 | .63,.62 .90,.98 1.18,.84 1.20,.36 1.26,.0
n .92 .10,.96 .12,.40 .10,.0 | .12,.60 .42,.98 .72,.84 .74,.36 .80,.0
o .90 .52,1.0 .16,.82 .08,.40 .34,.0 .72,.16 .82,.60 .60,.96 .42,.98
p .92 .13,.96 .11,.0 .09,-.84 | .12,.66 .44,.99 .80,.74 .78,.26 .46,.0 .13,.18
q .92 .80,.86 .48,1.0 .12,.74 .10,.28 .38,.0 .72,.24 .84,.82 | .87,.97 .85,.0 .86,-.80 1.0,-.62
r .66 .10,.96 .13,.50 .10,.0 | .12,.56 .34,.92 .64,.92
s .74 .68,.84 .42,1.0 .14,.80 .32,.56 .62,.38 .56,.06 .28,.0 .04,.14
t .62 .30,1.56 .26,.60 .32,.08 .58,.08 | .02,1.02 .30,1.04 .60,1.06
u .94 .12,.96 .10,.38 .30,.0 .62,.14 .78,.60 | .82,.96 .80,.40 .84,.06 .98,.04
v .82 .06,.96 .22,.50 .38,.02 .56,.52 .78,.98
w 1.24 .06,.96 .20,.40 .34,.02 .50,.46 .60,.80 .72,.40 .84,.02 1.02,.50 1.16,.98
x .82 .08,.96 .40,.50 .76,.0 | .74,.98 .40,.48 .04,.0
y .86 .08,.96 .22,.46 .46,.24 | .80,.98 .56,.28 .32,-.50 .04,-.80
z .84 .08,.92 .40,.96 .74,.92 .40,.46 .06,.04 .42,.06 .80,.06
A 1.12 .06,.0 .30,.90 .54,1.88 | .54,1.88 .78,.90 1.02,.0 | .22,.66 .54,.70 .88,.68
B 1.02 .14,1.84 .12,.90 .12,.02 | .10,1.84 .52,1.88 .80,1.50 .62,1.08 .18,.98 | .20,.98 .70,.94 .90,.48 .60,.04 .10,.02
C 1.06 .92,1.56 .62,1.88 .22,1.56 .08,.90 .22,.24 .56,-.02 .94,.28
D 1.14 .16,1.84 .13,.90 .13,.02 | .06,1.84 .58,1.80 .96,1.30 .98,.60 .66,.10 .08,.02
E .98 .84,1.84 .48,1.86 .14,1.82 .12,.90 .13,.04 .50,.02 .88,.06 | .14,.98 .44,1.0 .72,1.0
F .94 .88,1.86 .50,1.86 .14,1.82 .12,.90 .10,.0 | .14,1.0 .42,1.0 .70,1.02
G 1.16 .94,1.58 .62,1.88 .22,1.56 .08,.86 .26,.18 .62,-.02 .94,.24 .98,.78 | .60,.80 .84,.80 1.10,.80
H 1.14 .14,1.86 .13,.90 .10,.0 | .98,1.88 .96,.90 .98,.0 | .13,.94 .54,.98 .96,.98
I .60 .30,1.84 .29,.90 .28,.04 | .06,1.84 .30,1.86 .54,1.86 | .04,.02 .28,.04 .54,.04
J .84 .66,1.86 .64,.80 .56,.16 .30,-.02 .06,.24 | .38,1.86 .66,1.86 .92,1.88
K 1.06 .14,1.86 .12,.90 .11,.0 | .92,1.86 .50,1.20 .14,.84 | .34,1.02 .62,.50 .98,.0
L .90 .14,1.88 .12,.90 .13,.06 .46,.02 .84,.06
M 1.38 .10,.0 .14,.90 .20,1.86 | .20,1.86 .42,1.10 .66,.40 | .66,.40 .92,1.14 1.14,1.88 | 1.14,1.88 1.20,.90 1.24,.0
N 1.16 .13,.0 .13,.90 .14,1.84 | .14,1.84 .56,.90 .96,.04 | .96,.04 .98,.90 .98,1.88
O 1.18 .58,1.88 .20,1.56 .08,.90 .24,.20 .60,-.02 .96,.34 1.04,1.02 .84,1.66 .50,1.88
P .98 .14,1.84 .12,.90 .11,.0 | .08,1.84 .60,1.86 .88,1.44 .66,.94 .14,.86
Q 1.20 .58,1.88 .20,1.56 .08,.90 .24,.20 .60,-.02 .96,.34 1.04,1.02 .84,1.66 .50,1.88 | .66,.46 .88,.16 1.14,-.12
R 1.06 .14,1.84 .12,.90 .11,.0 | .08,1.84 .58,1.88 .84,1.48 .62,1.02 .14,.92 | .44,.94 .70,.50 .98,.0
S .98 .84,1.60 .52,1.88 .16,1.58 .30,1.10 .72,.78 .84,.36 .50,-.02 .08,.26
T 1.04 .54,1.84 .52,.90 .50,.0 | .04,1.84 .52,1.86 1.00,1.88
U 1.12 .13,1.86 .11,.80 .28,.10 .58,-.02 .88,.20 .98,.90 1.0,1.88
V 1.06 .06,1.86 .30,.90 .52,.02 | .52,.02 .76,.94 1.02,1.88
W 1.48 .06,1.86 .22,.90 .38,.04 | .38,.04 .58,.80 .74,1.40 | .74,1.40 .90,.76 1.08,.04 | 1.08,.04 1.26,.96 1.42,1.88
X 1.04 .10,1.86 .52,.92 .96,.0 | .94,1.88 .50,.92 .06,.0
Y 1.02 .06,1.86 .28,1.36 .52,.98 | .98,1.88 .70,1.30 .50,.90 .46,.0
Z 1.04 .10,1.82 .52,1.86 .94,1.82 .52,.96 .08,.06 .52,.02 .98,.06
0 .98 .50,1.80 .18,1.50 .10,.88 .22,.20 .50,.0 .82,.30 .88,.94 .74,1.56 .46,1.80
1 .60 .10,1.44 .26,1.62 .38,1.82 | .38,1.82 .36,.90 .36,.0
2 .94 .12,1.42 .40,1.82 .78,1.50 .64,.90 .32,.40 .08,.04 | .08,.04 .46,.06 .88,.04
3 .92 .14,1.62 .46,1.82 .76,1.46 .60,1.04 .34,.96 | .34,.96 .70,.90 .82,.44 .50,-.02 .08,.20
4 .98 .62,1.82 .36,1.20 .08,.62 | .08,.62 .50,.62 .92,.64 | .70,1.10 .68,.50 .68,.0
5 .92 .24,1.80 .20,1.40 .18,1.06 .50,1.14 .80,.80 .74,.26 .42,-.02 .08,.18 | .24,1.80 .52,1.80 .82,1.84
6 .92 .74,1.72 .40,1.50 .14,.90 .14,.34 .42,.0 .76,.24 .74,.70 .46,.92 .16,.64
7 .92 .08,1.78 .46,1.80 .86,1.80 .60,1.02 .34,.0
8 .92 .78,1.52 .48,1.82 .18,1.50 .40,1.06 .74,.66 .76,.22 .44,-.02 .12,.28 .26,.80 .64,1.16 .80,1.50
9 .92 .78,1.44 .48,1.82 .16,1.46 .24,1.02 .54,.94 .80,1.30 | .80,1.46 .76,.80 .60,.0
. .34 .13,.03 .17,.05
, .34 .18,.08 .16,-.08 .06,-.26
: .36 .16,.78 .20,.80 | .15,.12 .19,.14
; .36 .16,.78 .20,.80 | .18,.10 .16,-.08 .06,-.26
! .42 .22,1.86 .20,1.20 .18,.52 | .17,.03 .20,.06
? .80 .10,1.48 .38,1.86 .70,1.54 .52,1.06 .36,.82 .35,.48 | .34,.03 .37,.06
' .26 .16,1.92 .15,1.72 .12,1.52
" .46 .14,1.92 .13,1.72 .11,1.54 | .34,1.93 .33,1.73 .31,1.55
- .72 .10,.66 .36,.68 .62,.70
/ .66 .04,-.10 .32,.90 .60,1.94
( .46 .40,1.96 .16,1.30 .12,.60 .34,-.16
) .46 .08,1.96 .32,1.30 .34,.60 .10,-.16
& 1.06 .92,.06 .50,.80 .28,1.40 .46,1.78 .66,1.50 .40,1.0 .10,.52 .26,.04 .60,.12 .88,.72
$ .96 .80,1.50 .48,1.76 .16,1.46 .40,1.02 .76,.72 .74,.28 .44,.06 .10,.28 | .48,2.02 .46,.90 .44,-.18
+ .84 .40,1.10 .40,.70 .40,.30 | .08,.70 .40,.70 .74,.72
= .84 .10,.90 .42,.92 .74,.92 | .10,.52 .42,.54 .74,.54
# 1.06 .36,1.70 .30,.90 .22,.06 | .74,1.74 .68,.90 .60,.08 | .10,1.18 .50,1.20 .96,1.22 | .04,.60 .44,.62 .90,.64
@ 1.24 .84,1.14 .56,1.30 .36,.96 .50,.58 .80,.80 .88,1.20 .90,.70 1.10,.80 1.12,1.30 .70,1.74 .22,1.40 .10,.76 .34,.18 .90,.12
% 1.10 .94,1.80 .54,.90 .12,.0 | .30,1.76 .12,1.52 .28,1.24 .46,1.50 .32,1.76 | .82,.54 .64,.30 .80,.02 .98,.28 .84,.54
* .60 .30,1.80 .30,1.48 .30,1.20 | .06,1.62 .30,1.50 .54,1.38 | .08,1.36 .30,1.50 .54,1.64
""")
def curve(P, n=7):
    P = [np.array(p, float) for p in P]; m = len(P); out = []
    if m == 2: return [P[0] + (P[1] - P[0]) * t for t in np.linspace(0, 1, 4)]
    for i in range(m - 1):
        a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(m - 1, i + 2)]
        for k in range(n): t = k / n; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return out + [P[-1]]
class Hand:
    """one person's writing. size = x-height in px, slant, wide, loose = how much letters differ, join = likelihood that lower case letters hang together, press, tool: ball | pencil | felt | marker"""
    def __init__(s, seed=1, size=16, slant=.10, wide=1., loose=.06, join=.0, w=2.2, col='1E2A4E', tool='ball', caps=False, drift=.02, sp=.16, word=.62, rough=0.): s.r = random.Random(seed); s.__dict__.update(size=size, slant=slant, wide=wide, loose=loose, join=join, w=w, col=col, tool=tool, caps=caps, drift=drift, sp=sp, word=word, rough=rough); s.habit = {k: [[(s.r.gauss(0, loose * .8), s.r.gauss(0, loose * .8)) for _ in st] for st in v[1]] for k, v in G.items()}
    def width(s, t): return sum((s.word if ch == ' ' else G[ch][0] * s.wide * (1 if not (s.caps and ch.islower()) else 1) + s.sp) for ch in (t.upper() if s.caps else t)) * s.size
    def line(s, L, x, y, t, k=1.):
        """L: Layer; x, y = start of the base line (px). returns the end x"""
        r = s.r; z = s.size * k; t = t.upper() if s.caps else t; dy = 0; last = None; tilt = r.gauss(0, s.drift * .4)
        for ch in t:
            if ch == ' ': x += s.word * z * r.uniform(.85, 1.2); last = None; dy = .6 * dy + r.gauss(0, s.drift) * z; continue
            if ch not in G: ch = '-' if ch in '–—' else '.' if ch in '·•…' else "'" if ch in '’‘' else '"' if ch in '“”' else '?'
            gw, st = G[ch]; q = z * (1 + r.gauss(0, s.loose * .5)); dy = .7 * dy + r.gauss(0, s.drift) * z; sl = s.slant + r.gauss(0, s.loose * .4); y0 = y + dy + tilt * x; first = True
            for si, S in enumerate(st):
                pts = [(px + hx_ + r.gauss(0, s.loose * .5), py + hy_ + r.gauss(0, s.loose * .5)) for (px, py), (hx_, hy_) in zip(S, s.habit[ch][si])]; W = [(x + (px * s.wide + py * sl) * q, y0 - py * q) for px, py in pts]
                if first and last and ch.islower() and r.random() < s.join: L.stroke([last, ((last[0] + W[0][0]) / 2, (last[1] + W[0][1]) / 2 + .10 * z), W[0]], s.w * k * .7, s)
                L.stroke(curve(W), s.w * k * r.uniform(.92, 1.08), s); first = False
            e = curve(W)[-1]; last = tuple(e) if ch.islower() and ch not in 'gjqyxts' else None; x += (gw * s.wide + s.sp * r.uniform(.7, 1.3)) * q
        return x
    def text(s, L, x, y, t, lh=1.0, k=1., indent=0):
        for i, l in enumerate(t.split('\n')): s.line(L, x + indent * i + s.r.gauss(0, s.size * .12), y, l, k); y += lh
        return y
    def para(s, L, x, y, t, w, lh):
        for p in t.split('\n'):
            cur = ''
            for word in p.split(' '):
                if cur and s.width(cur + ' ' + word) > w: s.line(L, x + s.r.gauss(0, s.size * .15), y, cur); y += lh; cur = word
                else: cur = cur + ' ' + word if cur else word
            s.line(L, x + s.r.gauss(0, s.size * .15), y, cur); y += lh
        return y
class Layer:
    """ink on a sheet: density is collected, then laid over the paper the way the tool does it"""
    def __init__(s, w, h, S=3): s.S = S; s.im = Image.new('L', (w * S, h * S), 0); s.d = ImageDraw.Draw(s.im); s.w, s.h = w, h; s.blob = []
    def stroke(s, P, w, hand):
        r = hand.r; S = s.S; n = len(P); ph = r.random() * 6; t = hand.tool
        for i in range(n - 1):
            u = i / max(1, n - 2); pr = 1.0 if t == 'marker' else (.78 + .30 * math.sin(math.pi * min(1, u * 1.15 + .12)) + .07 * math.sin(ph + i * .9)); q = w * pr * S; a, b = P[i], P[i + 1]; v = int(255 * min(1, (.80 if t == 'pencil' else .90) * (.80 + .25 * pr))); s.d.line([(a[0] * S, a[1] * S), (b[0] * S, b[1] * S)], fill=v, width=max(1, int(round(q)))); e = q / 2; s.d.ellipse((b[0] * S - e, b[1] * S - e, b[0] * S + e, b[1] * S + e), fill=v)
        a = P[0]; e = w * S * (.62 if t == 'ball' else .5); s.d.ellipse((a[0] * S - e, a[1] * S - e, a[0] * S + e, a[1] * S + e), fill=255 if t != 'pencil' else 200)
    def cross(s, x0, y0, x1, y1, w, hand, n=1):
        for i in range(n): r = hand.r; k = r.gauss(0, 3); s.stroke(curve([(x0 + r.gauss(0, 3), y0 + r.gauss(0, 2)), ((x0 + x1) / 2, (y0 + y1) / 2 + k), (x1 + r.gauss(0, 4), y1 + r.gauss(0, 2))]), w, hand)
    def lay(s, im, col, tool='ball', seed=0):
        a = np.asarray(s.im.resize((s.w, s.h), Image.LANCZOS), np.float32) / 255; B = np.asarray(im.convert('RGB'), np.float32) / 255; r = np.random.default_rng(seed); g = r.random((s.h, s.w)).astype(np.float32); g2 = np.asarray(Image.fromarray((r.random((s.h // 3 + 1, s.w // 3 + 1)) * 255).astype(np.uint8)).resize((s.w, s.h), Image.BICUBIC), np.float32) / 255
        if tool == 'pencil': a = np.clip(a * (1.25 - 1.0 * (g * .5 + g2 * .5)) * 1.25, 0, 1) * .88
        elif tool == 'ball': a = a * (.80 + .22 * g2)
        elif tool == 'marker': a = np.clip(a * 1.05, 0, 1) * (.90 + .08 * g2)
        else: a = a * (.86 + .14 * g2)
        c = np.array(hx(col)[:3], np.float32) / 255; return Image.fromarray((np.clip(B * (1 - a[..., None]) + c * a[..., None] * (1 if tool != 'pencil' else 1), 0, 1) * 255).astype(np.uint8))
# ------------------------------------------------------------------ papers
def cloud(w, h, n, seed): r = np.random.default_rng(seed); return np.asarray(Image.fromarray((r.random((max(2, int(n * h / max(w, h)) + 2), max(2, int(n * w / max(w, h)) + 2))) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32) / 255
def paper(w, h, col='EFE8D6', seed=1, rule=None, margin=None, grid=None, head=0, rc='9DB4C8'):
    c = Cv(w, h, col, 1)
    if rule:
        y = head or rule * 2
        while y < h - rule * .5: c.line([(0, y), (w, y)], rc, 1); y += rule
    if grid: [c.line([(x, 0), (x, h)], rc, 1) for x in range(0, w, grid)]; [c.line([(0, y), (w, y)], rc, 1) for y in range(0, h, grid)]
    if margin: c.line([(margin, 0), (margin, h)], 'C98B86', 1.5)
    a = np.asarray(c.im.convert('RGB'), np.float32) / 255; r = np.random.default_rng(seed); a *= (1 + .05 * (cloud(w, h, 5, seed) - .5) + .035 * (cloud(w, h, 40, seed + 1) - .5) + .03 * (r.random((h, w)) - .5))[..., None]; return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))
def used(im, amt=.5, seed=1, folds=(), stain=None, yellow='D9C08A', edge=True, thumb=None):
    """a sheet that somebody kept: yellow edge, folds where it was folded, a cup, a thumb"""
    w, h = im.size; a = np.asarray(im.convert('RGB'), np.float32) / 255; yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); n1, n2 = cloud(w, h, 7, seed + 3), cloud(w, h, 30, seed + 4); Y = np.array(hx(yellow)[:3], np.float32) / 255
    if edge: e = np.minimum(np.minimum(xx, w - xx), np.minimum(yy, h - yy)) / (min(w, h) * .14) + n1 * .9; m = np.clip(1.15 - e, 0, 1) * amt * .8; a = a * (1 - m[..., None]) + a * Y * m[..., None]
    a *= 1 - (amt * .10 * n1 * n2)[..., None]
    for ax, f in folds:
        d = (yy - f * h if ax == 'h' else xx - f * w) + (n2 - .5) * 1.5; L = np.clip(1 - np.abs(d) / 1.3, 0, 1) * (.35 + .9 * n1); D = np.clip(1 - np.abs(d - 2.2) / 4.5, 0, 1); a = a * (1 - D[..., None] * .16) + (np.array([.96, .94, .88], np.float32) - a) * (L * .50)[..., None]
    for x, y, r_, k in stain or []: q = np.hypot(xx - x * w, yy - y * h) / w + (n2 - .5) * .010; m = np.clip(1 - np.abs(q - r_) / .007, 0, 1) * (.45 + .8 * n1) + np.clip((r_ - q) / r_, 0, 1) ** .3 * (q < r_) * .16; a = a * (1 - (m * k)[..., None] * (1 - np.array([.62, .45, .28], np.float32)))
    for x, y, r_, k in thumb or []: q = np.hypot((xx - x * w) / 1., (yy - y * h) / 1.35) / w; m = np.clip(1.1 - q / r_, 0, 1) * (.4 + n2) * k; a = a * (1 - m[..., None] * np.array([.30, .34, .40], np.float32))
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))
def write(im, jobs, col='1E2A4E', tool='ball', seed=0):
    L = Layer(*im.size); [j(L) for j in jobs]; return L.lay(im, col, tool, seed)
REGS = {}   # name -> function
def art(name):
    def d(f): REGS[name] = f; return f
    return d
_cache = {}
def make(name):
    if name not in _cache: _cache[name] = REGS[name]().convert('RGB')
    return _cache[name]
walt = lambda size=17, seed=3, **k: Hand(seed, size, **{**dict(slant=.05, wide=1.02, loose=.055, w=size * .17, col='26262A', tool='pencil', caps=True, drift=.03, sp=.20, word=.62), **k})
gary = lambda size=15, seed=8, **k: Hand(seed, size, **{**dict(slant=.22, wide=1.08, loose=.075, join=.55, w=size * .135, col='22305E', tool='ball', drift=.035, sp=.14, word=.66), **k})
neat = lambda size=14, seed=21, **k: Hand(seed, size, **{**dict(slant=.14, wide=.96, loose=.028, join=.72, w=size * .115, col='23233A', tool='ball', drift=.012, sp=.10, word=.60), **k})     # the one who copies: every letter nearly the same each time
quick = lambda size=13, seed=31, **k: Hand(seed, size, **{**dict(slant=.30, wide=.92, loose=.12, join=.8, w=size * .13, col='2A2A32', tool='ball', drift=.05, sp=.08, word=.55), **k})
# ================================================================== the papers of the night
BLUE, BLK, RED_ = '22305E', '26262A', '9A2B26'
def typed(im, items, col='2A2A2C'):
    """items: (x, y, text, size, font, anchor)"""
    c = Cv(*im.size, 'FFFFFF', 2); [c.txt(x, y, t, z, col, f, a) for x, y, t, z, f, a in items]; m = 1 - np.asarray(c.done().convert('L'), np.float32) / 255; w, h = im.size; m = m * (.80 + .30 * cloud(w, h, 60, 5)); B = np.asarray(im.convert('RGB'), np.float32) / 255; k = np.array(hx(col)[:3], np.float32) / 255; return Image.fromarray((np.clip(B * (1 - m[..., None]) + k * m[..., None], 0, 1) * 255).astype(np.uint8))
def pencil_plan(L, h):
    """Walt's own plan of the ground floor: he draws what matters to him"""
    s = lambda *P, w=2.: L.stroke(curve([(x, y) for x, y in P], 6) if len(P) > 2 else curve(P), w, h)
    def box(x, y, w, d, k=2.): s((x, y), (x + w, y + 1), w=k); s((x + w, y - 2), (x + w - 1, y + d), w=k); s((x + w + 2, y + d), (x, y + d + 1), w=k); s((x, y + d + 2), (x + 1, y - 1), w=k)
    box(500, 96, 470, 330, 2.6)
    for x in (650, 806): s((x, 96), (x + 2, 205), w=2.2)
    s((500, 206), (620, 208), w=2.2); s((690, 206), (774, 207), w=2.2); s((846, 205), (970, 207), w=2.2)
    s((640, 426), (642, 368), w=2.2); s((742, 426), (740, 366), w=2.2)
    for i in range(3): s((725 + 46 * math.cos(a) for a in ()), w=1) if False else L.stroke(curve([(720 + (34 + i * 9) * math.cos(a), 288 + (15 + i * 4) * math.sin(a)) for a in np.linspace(.2 * i, 6.6 + .2 * i, 14)], 4), 1.4, h)
    box(900, 330, 44, 40)
    for q in range(4): s((520 + q * 15, 330), (520 + q * 15, 388), w=1.4)
    for (x, y, t) in ((545, 160, 'A'), (936, 128, 'B?'), (662, 318, '')):
        if t: L.stroke(curve([(x + 21 * math.cos(a), y + 21 * math.sin(a)) for a in np.linspace(.4, 6.9, 12)], 4), 2.6, h)
@art('w2_map_front')
def _():
    w, h = 1024, 704; im = paper(w, h, 'E9E0C6', 2, grid=22, rc='C9D2CC'); a, b = walt(15, 3, tool='pencil'), walt(13, 4)
    def j(L):
        a.line(L, 44, 74, 'BREAKERS', 1.75); L.cross(42, 86, 262, 84, 2.6, a, 2); y = 132
        for t in ("A: BELLAMY'S", 'B: ARCADE', 'C: CINEMA BOOTH'): a.line(L, 62, y, t, 1.12); y += 41
        b.para(L, 46, 262, "IN THAT ORDER, SHE'S PICKY. BATTERY DOES LIGHTS AND SOCKETS. ANYTHING WITH A MOTOR WANTS THE BIG ENGINE DOWNSTAIRS, AND SHE WANTS ALL THREE SWITCHED IN.", 402, 33); b.para(L, 46, 536, 'FRONT ONE SLIPS BY HAND THESE DAYS. USE THE MOTOR.', 392, 35); a.line(L, 236, 652, '-WALT, MAINT.', .95); pencil_plan(L, b); b.line(L, 706, 398, 'DESK', .8); b.line(L, 720, 470, 'FRONT', .95); b.line(L, 516, 240, 'WEST STAIRS', .62); b.line(L, 826, 172, 'VOLT', .8); b.line(L, 694, 160, 'TOYS', .8); L.cross(695, 432, 695, 478, 2.4, b); L.cross(695, 432, 684, 446, 2.2, b); L.cross(695, 432, 706, 446, 2.2, b); b.line(L, 520, 520, 'ENGINE IS UNDER HERE', .8); L.cross(560, 500, 556, 330, 1.8, b); L.cross(556, 330, 548, 346, 1.8, b); L.cross(556, 330, 566, 345, 1.8, b); b.line(L, 800, 560, 'NOT YOUR FAULT.', .7)
    im = write(im, [j], BLK, 'pencil', 1); return used(im, .75, 4, (('v', .5), ('h', .5), ('v', .25), ('v', .75)), [(.86, .80, .075, .8)], thumb=[(.06, .93, .05, .5), (.95, .45, .045, .4)])
@art('w2_map_back')
def _():
    w, h = 1024, 704; im = paper(w, h, 'E6DDC3', 12); b = walt(13, 4)
    def j(L):
        for i in range(8):
            x, y = 118 + i * 112, 420 - 60 * math.sin(math.pi * (i + .5) / 8); q = 1.9 if i < 7 else 2.6
            for dy, ww in ((0, 38), (34, 36)): L.stroke(curve([(x + ww * math.cos(t), y + dy + 11 * math.sin(t)) for t in (np.linspace(0, 6.5, 12) if dy == 0 else np.linspace(-.1, 3.25, 7))], 5), q, b)
            L.stroke(curve([(x - 38, y), (x - 37, y + 18), (x - 36, y + 34)]), q, b); L.stroke(curve([(x + 38, y), (x + 37, y + 18), (x + 36, y + 34)]), q, b)
            if i < 7:   # a figure in five lines, the way a maintenance man draws one
                L.stroke(curve([(x + 10 * math.cos(t), y - 128 + 13 * math.sin(t)) for t in np.linspace(-1.4, 5.1, 10)], 4), 1.8, b); L.stroke(curve([(x - 1, y - 114), (x + 1, y - 82), (x - 2, y - 52)]), 1.9, b); L.stroke(curve([(x, y - 106), (x - 15, y - 84), (x - 12 + (i * 7) % 5, y - 62)]), 1.7, b); L.stroke(curve([(x, y - 106), (x + 15, y - 86 - (24 if i == 6 else 0)), (x + 16, y - 62 - (72 if i == 6 else 0))]), 1.7, b); L.stroke(curve([(x - 2, y - 52), (x - 9, y - 26), (x - 9, y - 2)]), 1.8, b); L.stroke(curve([(x - 2, y - 52), (x + 8, y - 26), (x + 9, y - 1)]), 1.8, b); b.line(L, x - 6, y + 82, str(i + 1), .9)
            else: b.line(L, x - 6, y + 84, '8', 1.0); L.stroke(curve([(x + 21 * math.cos(t), y + 73 + 19 * math.sin(t)) for t in np.linspace(.4, 13.0, 26)], 4), 1.9, b)
    im = write(im, [j], '3A3A3E', 'pencil', 3); return used(im, .8, 9, (('v', .5), ('h', .5), ('v', .25), ('v', .75)), thumb=[(.5, .97, .05, .5), (.86, .74, .03, .7)])
def note(name, w, h, col, build, tool='ball', ink=BLUE, folds=(('h', .5),), amt=.5, seed=1, **k):
    REGS[name] = lambda: used(write(paper(w, h, col, seed, **{q: v for q, v in k.items() if q in ('rule', 'margin', 'grid', 'head', 'rc')}), [build], ink, tool, seed), amt, seed + 5, folds, k.get('stain'), thumb=k.get('thumb'))
note('w2_note_reel', 512, 360, 'EFE6C4', lambda L: (quick(17, 5, slant=.12, loose=.09, join=.4).para(L, 40, 96, "If the reel runs out, just let it. Nobody's ever in here past nine.", 420, 56), None), rule=None, amt=.6, seed=21, folds=(('v', .52),), stain=[(.80, .78, .11, .7)])
def _stock(L):
    a = walt(19, 3); a.line(L, 46, 96, 'STOCK COUNT:', 1.35); L.cross(44, 110, 304, 107, 2.6, a); y = 190
    for t, n in (('COUNT', '60'), ('RECOUNT', '60'), ('RECOUNT', '61'), ('RECOUNT', '60')): a.line(L, 70, y, t, 1.); a.line(L, 330, y, n, 1.25 if n == '61' else 1.05); y += 66
    L.stroke(curve([(362 + 46 * math.cos(t), 312 + 30 * math.sin(t)) for t in np.linspace(.3, 12.6, 30)], 4), 2.6, a); [L.cross(86 + i * 15 + (i // 5) * 14, 470, 82 + i * 15 + (i // 5) * 14, 512, 2.6, a) for i in range(24) if i % 5 != 4]; [L.cross(76 + g * 89, 508, 140 + g * 89, 474, 2.6, a) for g in range(5)]; a.line(L, 96, 640, "I'M GOING HOME.", 1.25)
note('w2_note_stock', 512, 704, 'F0E3A2', _stock, 'pencil', BLK, rule=33, head=60, amt=.6, seed=31, thumb=[(.92, .93, .06, .9), (.08, .5, .05, .5)])
@art('w2_note_rules')
def _():
    w, h = 512, 704; im = paper(w, h, 'EFEBDD', 41); im = typed(im, [(256, 74, 'THE LIVING WINDOW', 38, 'serif', 'mm'), (256, 116, 'OFFICIAL RULES', 24, 'serif', 'mm'), (60, 210, "1.  Don't move.", 25, 'type', 'lm'), (60, 270, '2.  Smile.', 25, 'type', 'lm'), (60, 330, '3.  If you need to stop,', 25, 'type', 'lm'), (60, 362, '    raise your hand.', 25, 'type', 'lm'), (256, 640, 'Merryfield Mall · Display Department · June 1996', 14, 'type', 'mm')]); q = Hand(77, 17, slant=.34, wide=1.12, loose=.07, join=.9, w=3.4, col=RED_, tool='felt')
    im = write(im, [lambda L: (L.cross(48, 332, 440, 326, 4.4, q, 2), L.cross(92, 364, 372, 358, 4.4, q, 2), q.line(L, 70, 446, 'looks bad on camera', .98), L.cross(72, 464, 420, 454, 2.6, q))], RED_, 'felt', 2); return used(im, .55, 44, (('h', .33), ('h', .66)), [(.18, .82, .10, .6)])
@art('w2_note_contest')
def _():
    w, h = 512, 704; im = paper(w, h, 'F1ECDC', 51, rule=60, head=208, rc='8D8A80'); im = typed(im, [(256, 56, 'CONTESTANTS', 40, 'serif', 'mm'), (256, 98, 'Please print your name  -  one line each', 16, 'serifr', 'mm'), (30, 142, 'NO.', 15, 'med', 'lm'), (92, 142, 'NAME', 15, 'med', 'lm')] + [(44, 208 + i * 60 - 20, str(i + 1), 24, 'serif', 'mm') for i in range(8)])
    H = [('Curtis', Hand(1, 19, .02, 1.1, .05, 0, 3.4, tool='ball')), ('Yolanda', Hand(2, 17, .24, 1.05, .05, .9, 2.4, tool='ball')), ('Greg', Hand(3, 21, -.08, 1.15, .10, 0, 3.2)), ('Missy', Hand(4, 17, .0, 1.25, .04, .3, 2.6)), ('Arnie', Hand(5, 15, .30, .9, .09, .6, 2.2)), ('Dawn', Hand(6, 19, .12, 1.0, .06, .2, 2.8)), ('Nell', Hand(7, 17, .10, 1.05, .04, .5, 2.3))]
    im = write(im, [lambda L: [hh.line(L, 100, 208 + i * 60 - 9, n, 1.22) for i, (n, hh) in enumerate(H)], lambda L: Hand(8, 18, .12, 1.05, .05, .4, 2.6).line(L, 100, 208 + 7 * 60 - 9, 'De', 1.3)], BLUE, 'ball', 4)
    a = np.asarray(im, np.float32).copy(); return used(Image.fromarray(a.astype(np.uint8)), .6, 55, (('h', .5),), thumb=[(.93, .90, .06, .8)])
note('w2_note_rowa', 512, 520, 'F2EEE0', lambda L: (lambda a: (a.line(L, 34, 70, 'STUDIO AUDIENCE, ROW A.', .90), L.cross(34, 82, 424, 80, 2.4, a), a.text(L, 62, 146, 'R. Kowalski\nDeb (from Shoes!)\nTina M.\nBig Walt\nMarcy G.\nCoach Phil', 58, 1.2), [L.cross(34, 136 + i * 58, 48, 124 + i * 58, 2.2, a) for i in range(6)]))(Hand(61, 17, .08, 1.12, .05, .15, 2.5)), rule=58, head=92, amt=.5, seed=61)
note('w2_note_lens', 512, 420, 'E8E2CF', lambda L: (lambda a: (a.para(L, 40, 84, "Performer says the lenses fog up after twenty minutes and he can't see out.", 430, 48), a.para(L, 40, 254, "Told him it's a smile, not a window.", 430, 48)))(Hand(71, 16, .32, 1.05, .07, .85, 2.1)), amt=.6, seed=71, folds=(('v', .5),), stain=[(.12, .86, .12, .5)])
@art('w2_note_staff')
def _():
    im = paper(512, 704, 'F0EBDA', 81); y = 170; rows = ['ENTERTAINMENT ........ 2', 'FRONT DESK ........... 3', 'MAINTENANCE .......... 2', 'SECURITY ............. 2', 'HOLIDAY TEMPS ........ 5']; im = typed(im, [(256, 66, 'STAFF 1997', 38, 'serif', 'mm'), (256, 104, 'Merryfield Mall, Guest Relations', 15, 'serifr', 'mm')] + [(56, y + i * 44, r, 20, 'type', 'lm') for i, r in enumerate(rows)] + [(56, 420, 'MASCOT: position', 24, 'type', 'lm'), (56, 452, 'eliminated.', 24, 'type', 'lm'), (56, 520, 'The costume remains', 18, 'type', 'lm'), (56, 544, 'property of the mall.', 18, 'type', 'lm')]); q = gary(16, 8)
    im = write(im, [lambda L: L.stroke(curve([(190 + 178 * math.cos(t), 436 + 46 * math.sin(t)) for t in np.linspace(.2, 6.9, 18)], 4), 2.6, q)], BLUE, 'ball', 5); return used(im, .55, 85, (('h', .33), ('h', .66)), [(.80, .22, .115, .9)])
@art('w2_note_regret')
def _(): im = paper(512, 640, 'F3EFE3', 91); T = ['We regret the event of the 14th.', '', 'Audience response made it', 'difficult for staff to determine', 'when the performance had ended.']; im = typed(im, [(56, 70, 'MERRYFIELD MALL', 24, 'serif', 'lm'), (56, 98, 'Guest Relations · June 17, 1996', 15, 'serifr', 'lm')] + [(56, 210 + i * 40, t, 21, 'type', 'lm') for i, t in enumerate(T) if t] + [(56, 500, '- Merryfield Guest Relations', 18, 'type', 'lm')]); return used(im, .5, 95, (('h', .33), ('h', .66)))
note('w2_note_dale', 512, 640, 'F4EDB4', lambda L: (lambda a: (a.line(L, 44, 84, 'Dale,', 1.2), a.para(L, 44, 156, 'if you want the cameras, they run on the demo wall at VoltHouse. Stay out of my chair.', 420, 60), a.line(L, 270, 500, 'Gary', 1.5), L.cross(262, 520, 392, 512, 2.0, a)))(gary(18, 8)), rule=60, head=98, amt=.45, seed=101, folds=())
def _log(L):
    a = gary(15, 8, col=BLUE); y = 110
    for d, t in (('6/11', 'All quiet. Kid asleep in the photo booth, called his dad.'), ('6/12', 'Lamp by the fountain again. Told Walt.'), ('6/12', 'Fish fed. Not by me.'), ('6/13', 'Phones cut off today. Nights still forward to the house.'), ('6/13', 'Fish fed. Not by me.'), ('6/14', 'Last round tonight. Said good night to everybody.')): a.line(L, 34, y, d, .95); y = a.para(L, 112, y, t, 366, 44); y += 8
note('w2_logbook', 512, 704, 'EFE9D3', _log, rule=44, head=66, margin=100, amt=.55, seed=111, folds=(), stain=[(.70, .90, .12, .8)], thumb=[(.94, .94, .06, .8)])
@art('w2_phonebill')
def _(): im = paper(512, 704, 'F1F0EA', 121); r = random.Random(4); L = [(40, 60, 'TRI-COUNTY TELEPHONE', 24, 'bold', 'lm'), (40, 92, 'MERRYFIELD MALL, SECURITY OFFICE', 13, 'med', 'lm'), (40, 116, 'STATEMENT, JUNE', 13, 'med', 'lm'), (40, 160, 'OUTGOING CALLS', 15, 'bold', 'lm')]; L += [(40, 190 + i * 25, f'06/{4 + i:02d}   {r.randint(7, 22):02d}:{r.randint(0, 59):02d}   555-01{r.randint(10, 99)}   {r.randint(1, 14):02d} min', 15, 'type', 'lm') for i in range(10)] + [(40, 446, 'OUTGOING SERVICE ENDED 06/13', 16, 'type', 'lm'), (40, 500, 'NIGHT FORWARDING', 15, 'bold', 'lm'), (40, 528, 'after hours to 555-0142', 15, 'type', 'lm'), (40, 552, 'active until 06/30', 15, 'type', 'lm'), (40, 640, 'AMOUNT DUE   $ 41.60', 18, 'type', 'lm')]; return used(typed(im, L), .4, 125, (('h', .33), ('h', .66)))
@art('w2_consign')
def _():
    w, h = 640, 832; im = paper(w, h, 'EFE7C9', 131); c = Cv(w, h, 'FFFFFF', 2); [c.rect(28, y, w - 56, hh, None, 0, '3A3A3A', 1.6) for y, hh in ((120, 90), (210, 90), (300, 210), (510, 110), (620, 150))]; c.line([(320, 120), (320, 300)], '3A3A3A', 1.6); im = Image.fromarray((np.asarray(im, np.float32) * np.asarray(c.done().convert('RGB'), np.float32) / 255).astype(np.uint8))
    im = typed(im, [(320, 56, 'CONSIGNMENT NOTE', 36, 'bold', 'mm'), (320, 92, 'Not negotiable. Three copies.', 13, 'med', 'mm'), (38, 134, 'SENDER', 11, 'med', 'lm'), (330, 134, 'CONSIGNEE', 11, 'med', 'lm'), (38, 224, 'GOODS', 11, 'med', 'lm'), (330, 224, 'PIECES', 11, 'med', 'lm'), (38, 314, 'SPECIAL INSTRUCTIONS', 11, 'med', 'lm'), (38, 524, 'COLLECTION', 11, 'med', 'lm'), (38, 634, 'RECEIVED BY', 11, 'med', 'lm'), (44, 166, "BELLAMY'S FIXTURES", 21, 'type', 'lm'), (44, 256, 'WINDOW GROUP', 25, 'type', 'lm'), (336, 256, '8 PCS.', 25, 'type', 'lm'), (44, 376, 'COMPLETE SET ONLY.', 42, 'type', 'lm'), (44, 566, '15 JUNE   0900', 32, 'type', 'lm')]); a = neat(17, 21)
    im = write(im, [lambda L: (L.cross(44, 402, 470, 400, 3.0, a, 2), a.line(L, 44, 462, 'Please do not stack.', 1.1), [L.cross(456 + i * 20, 246, 452 + i * 20, 268, 2.6, a) for i in range(4)], L.cross(446, 266, 526, 248, 2.6, a), [L.cross(548 + i * 20, 246, 544 + i * 20, 268, 2.6, a) for i in range(3)])], BLUE, 'ball', 6); return used(im, .45, 135, (('h', .5),), thumb=[(.95, .95, .05, .7)])
def _book(spread=True):
    """the appointment book in the salon: the same seven every Friday, copied, and a line that was copied from a signature nobody could finish"""
    w, h = 1024, 704; im = paper(w, h, 'EFE6D0', 141, rule=40, head=120, rc='B5C0BE'); im = typed(im, [(256, 52, 'FRIDAY', 26, 'serif', 'mm'), (256, 80, 'June 7', 15, 'serifr', 'mm'), (768, 52, 'FRIDAY', 26, 'serif', 'mm'), (768, 80, 'June 14', 15, 'serifr', 'mm')]); a = neat(16, 21); N = ('Curtis', 'Yolanda', 'Greg', 'Missy', 'Arnie', 'Dawn', 'Nell'); c = Hand(8, 16, .12, 1.05, .012, .4, 2.3, drift=.004)
    def j(L):
        for x in (70, 582):
            for i, n in enumerate(N): a.line(L, x, 194 + i * 40, f'{9 + i // 2}:{"30" if i % 2 else "00"}', .85); a.line(L, x + 104, 194 + i * 40, n, 1.12); L.cross(x + 330, 186 + i * 40, x + 340, 194 + i * 40, 2., a); L.cross(x + 340, 194 + i * 40, x + 358, 172 + i * 40, 2., a)
            c.line(L, x + 104, 194 + 7 * 40, 'De', 1.15)
        L.cross(678, 466, 740, 462, 2.6, a, 3); a.line(L, 760, 474, 'Danny', 1.25); L.cross(756, 486, 858, 482, 2.0, a)
    im = write(im, [j], '2B2B4A', 'ball', 7); A = np.asarray(im, np.float32) / 255; xx = np.abs(np.arange(w) - w / 2) / w; A *= (1 - .42 * np.exp(-xx * 60) - .10 * np.exp(-xx * 12))[None, :, None]; return used(Image.fromarray((A * 255).astype(np.uint8)), .5, 145, (), thumb=[(.985, .93, .035, 1.), (.985, .85, .03, .7)])
REGS['w2_book'] = _book
@art('w2_ticket')
def _(): im = paper(256, 400, 'EFD9C4', 151); im = typed(im, [(128, 40, 'LEVEL P', 34, 'black', 'mm'), (128, 74, 'MERRYFIELD MALL', 14, 'bold', 'mm'), (128, 146, '14 JUN 1996', 30, 'type', 'mm'), (128, 184, '09:12', 34, 'type', 'mm'), (128, 250, "DON'T LOSE", 24, 'black', 'mm'), (128, 278, 'YOUR TICKET!', 24, 'black', 'mm'), (128, 340, '| ||| || |||| | ||| ||', 26, 'mono', 'mm'), (128, 374, 'NO. 004471', 14, 'type', 'mm')], '3A2A2A'); return used(im, .7, 155, (('h', .47),), yellow='D8A878')
@art('w2_firestair')
def _(): im = paper(512, 704, 'F3F1EA', 161); return used(typed(im, [(256, 110, 'FIRE STAIR', 54, 'black', 'mm'), (256, 170, 'CLOSED FOR', 46, 'black', 'mm'), (256, 226, 'HANDOVER.', 46, 'black', 'mm'), (256, 350, 'USE MAIN', 46, 'black', 'mm'), (256, 406, 'ENTRANCE.', 46, 'black', 'mm'), (256, 600, 'Halvorsen Site Services', 24, 'med', 'mm')]), .3, 165, ())
@art('w2_sensor')
def _():
    im = paper(560, 400, 'F4F0E2', 171); a = walt(25, 3, tool='marker', w=5.4, loose=.05); return used(write(im, [lambda L: (a.line(L, 60, 150, 'LIGHTS ARE ON', 1.25), a.line(L, 112, 250, 'A SENSOR', 1.45), L.cross(110, 272, 410, 266, 5, a))], '1E2433', 'marker', 9), .4, 175, (), thumb=[(.5, .98, .05, .4)])
@art('w2_noforce')
def _():
    im = paper(560, 360, 'EFE2B0', 181); a = walt(28, 3, tool='marker', w=6.4, loose=.06); return used(write(im, [lambda L: (a.line(L, 84, 158, "DON'T", 1.35), a.line(L, 84, 270, 'FORCE IT', 1.35))], '7C1F1C', 'marker', 9), .6, 185, ())
@art('w2_dock')
def _():
    im = paper(640, 320, 'D9C79A', 191); a = walt(28, 3, tool='marker', w=6.2, loose=.05); return used(write(im, [lambda L: (a.line(L, 62, 142, "DIESEL'S ON", 1.28), a.line(L, 62, 250, 'THE DOCK', 1.28), a.line(L, 510, 286, '-W.', .9))], '1C1C20', 'marker', 9), .7, 195, (), thumb=[(.93, .88, .05, .9), (.12, .93, .05, .7)])
@art('w2_starter')
def _():
    im = paper(512, 512, 'EDE6D2', 201); a = walt(18, 3); b = walt(16, 5)
    return used(write(im, [lambda L: (a.line(L, 40, 92, '1. FUEL.', 1.25), a.line(L, 40, 172, '2. PRESSURE TO GREEN.', 1.0), a.line(L, 40, 252, '3. HOLD STARTER', 1.08), a.line(L, 84, 312, '6 SECONDS.', 1.08), L.cross(84, 326, 300, 322, 2.8, a, 2), b.line(L, 40, 420, 'IT WILL FEEL LONGER. -W.', .98))], BLK, 'pencil', 9), .8, 205, (), stain=[(.80, .22, .10, .9)], thumb=[(.9, .8, .07, 1.), (.1, .95, .06, .9), (.62, .55, .05, .7)])
@art('w2_clean')
def _():
    """cleaned-at sheet: four people, their times, the rushes and the gaps"""
    w, h = 512, 704; im = paper(w, h, 'F4F2EA', 211); c = Cv(w, h, 'FFFFFF', 2); [c.line([(24, 148 + i * 33), (488, 148 + i * 33)], '6A6A6A', 1.2) for i in range(17)]; [c.line([(x, 148), (x, 148 + 16 * 33)], '6A6A6A', 1.2) for x in (24, 150, 300, 488)]; im = Image.fromarray((np.asarray(im, np.float32) * np.asarray(c.done().convert('RGB'), np.float32) / 255).astype(np.uint8)); im = typed(im, [(256, 52, 'THIS ROOM WAS CLEANED AT', 27, 'bold', 'mm'), (256, 88, 'Every hour, on the hour. Report faults to Maintenance.', 14, 'med', 'mm'), (36, 132, 'DATE', 13, 'bold', 'lm'), (162, 132, 'TIME', 13, 'bold', 'lm'), (312, 132, 'INITIALS', 13, 'bold', 'lm')]); r = random.Random(7); P = [('M.O.', Hand(91, 13, .20, 1., .08, .5, 1.9)), ('T.', Hand(92, 12, -.05, 1.2, .08, 0, 2.3)), ('Bea', Hand(93, 12, .12, 1.05, .05, .8, 1.8))]; J = []; hh, mm = 8, 4
    for i in range(14):
        who, hd = P[0 if i < 5 else 1 if i < 9 else 2]; d = '6/14'; t = f'{(hh - 1) % 12 + 1}:{mm:02d}'; y = 148 + i * 33 + 25; J.append(lambda L, hd=hd, t=t, who=who, y=y, i=i, d=d: (hd.line(L, 40, y, d if i in (0, 5, 9) else '"', .95), hd.line(L, 166, y, t, .95), hd.line(L, 322, y, who, 1.05))); mm += r.choice((58, 60, 63, 71, 55, 45)) if i != 8 else 40
        while mm >= 60: mm -= 60; hh += 1
        hh = min(hh, 23)
    return used(write(im, J, BLUE, 'ball', 3), .35, 215, (), thumb=[(.95, .97, .05, .5)])
@art('w2_rota')
def _():
    w, h = 704, 512; im = paper(w, h, 'F2EFE4', 221); c = Cv(w, h, 'FFFFFF', 2); [c.line([(20, 90 + i * 44), (684, 90 + i * 44)], '555555', 1.3) for i in range(10)]; [c.line([(x, 90), (x, 486)], '555555', 1.3) for x in [20, 168] + [168 + 74 * k for k in range(1, 7)] + [684]]; im = Image.fromarray((np.asarray(im, np.float32) * np.asarray(c.done().convert('RGB'), np.float32) / 255).astype(np.uint8)); im = typed(im, [(26, 48, 'ROTA', 40, 'black', 'lm'), (680, 50, 'WEEK 24, THE LAST ONE', 20, 'bold', 'rm')] + [(205 + i * 74, 112, d, 18, 'bold', 'mm') for i, d in enumerate(('MON', 'TUE', 'WED', 'THU', 'FRI', 'SAT', 'SUN'))]); a = Hand(95, 13, .1, 1.05, .06, .3, 2.); r = random.Random(3)
    def j(L):
        for i, n in enumerate(('Gary', 'Walt', 'Linda', 'Kim', 'Deb', 'Randy', 'Bea', 'Dale')):
            y = 90 + 44 * (i + 2) - 14; a.line(L, 30, y, n, 1.05)
            for k in range(7):
                if k == 6: continue
                a.line(L, 178 + k * 74, y, r.choice(('10-6', '12-9', '1-9', 'off', '-')) if n not in ('Gary', 'Dale') else ('nite' if n == 'Gary' else '-'), .85)
        L.cross(612, 140, 676, 480, 3.4, a); L.cross(676, 140, 612, 480, 3.4, a)
    return used(write(im, [j], BLUE, 'ball', 3), .4, 225, (('v', .5),), [(.30, .84, .07, .7)])
@art('w2_paperback')
def _(): return used(paper(256, 352, 'E9E2CE', 231), .45, 235, (('h', .5),))
# ------------------------------------------------------------------ labels, plates and wrappers (go into the painted tiles)
def plate(name, w, h, bg, fg, items, border=None, S=2):
    def f():
        c = Cv(w, h, bg, S)
        if border: c.rect(6, 6, w - 12, h - 12, None, 10, fg, border)
        [c.txt(x, y, t, z, k[0] if k else fg, fo, a) for x, y, t, z, fo, a, *k in items]; return c.done()
    REGS[name] = f
def handlabel(name, w, h, bg, hand, items, ink, tool='marker', tape=False):
    def f():
        im = paper(w, h, bg, len(name))
        if tape: a = np.asarray(im, np.float32) / 255; a *= (1 + .06 * np.sin(np.arange(h) * .9)[:, None, None] * cloud(w, h, 50, 3)[..., None]); im = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))
        return write(im, [lambda L: [hand.line(L, x, y, t, k) for x, y, t, k in items]], ink, tool, 5)
    REGS[name] = f
handlabel('w2l_college', 640, 110, 'E4D6AE', walt(24, 13, tool='marker', w=5.6, loose=.07, wide=.98), [(28, 82, "CLAIRE'S COLLEGE", 1.30)], '1D1D24', tape=True)
handlabel('w2l_nottoy', 640, 110, 'E9E4D6', gary(28, 8, caps=True, tool='marker', w=5.2, slant=.10, join=0), [(28, 82, 'NOT A TOY. (GARY.)', 1.06)], '1B2440', tape=True)
handlabel('w2l_borrowed', 640, 120, 'E2D3A6', walt(26, 3, tool='marker', w=5.8), [(30, 90, 'BORROWED 2/11, W.', 1.12)], '1D1D24', tape=True)
handlabel('w2l_desk', 640, 110, 'E4D6AE', walt(26, 3, tool='marker', w=5.4), [(40, 82, 'BACK TO INFO DESK', 1.15)], '1D1D24', tape=True)
handlabel('w2l_sayer', 256, 160, 'EADFC4', neat(30, 21, w=4.4), [(30, 104, 'SAYER', 1.35)], '2B2B4A', 'ball')
handlabel('w2l_reel', 512, 128, 'E8E0CC', quick(22, 5, slant=.14, w=2.9, join=.3, loose=.055, wide=1.12, drift=.03, word=.7), [(24, 56, 'reel 5 of 5', 1.12), (24, 108, 'runs dark at the end', .92)], '22305E', 'ball')
plate('w2l_wind', 640, 420, 'D8C27E', '1A1712', [(320, 74, 'HAND WINDING', 62, 'black', 'mm'), (320, 190, '140 TURNS', 104, 'black', 'mm'), (320, 300, 'HANDLE AT INFO DESK', 44, 'black', 'mm'), (320, 370, 'DISCONNECT MOTOR FIRST', 26, 'bold', 'mm')], 5)
def dial(name, marks, unit, red=None, w=512, col='9E2A22'):
    def f():
        c = Cv(w, w, 'ECE4CE', 2); m = w / 2; [c.txt(m + math.sin(a) * w * .34, m - math.cos(a) * w * .34, str(t), w * .075, '26221C', 'bold') for t, a in marks]; A = [a for _, a in marks]; a0, a1 = min(A), max(A); n = 56
        if red: c.d.arc(c._b((w * .06, w * .06, w * .94, w * .94)), math.degrees(red[0]) - 90, math.degrees(red[1]) - 90, fill=hx(col), width=int(w * .05))
        for i in range(n + 1): a = a0 + (a1 - a0) * i / n; k = .055 if i % 4 else .095; c.line([(m + math.sin(a) * w * .465, m - math.cos(a) * w * .465), (m + math.sin(a) * w * (.465 - k), m - math.cos(a) * w * (.465 - k))], '26221C', 4 if i % 4 == 0 else 2)
        c.txt(m, w * .70, unit, w * .062, '26221C', 'bold'); return age(c.done(), .35, 3, False)
    REGS[name] = f
dial('w2l_dial140', [(t, math.radians(-140 + 2 * t)) for t in (0, 20, 40, 60, 80, 100, 120, 140)], 'TURNS')
dial('w2l_fuel', [('E', math.radians(-60)), ('1/2', 0), ('F', math.radians(60))], 'DIESEL', (math.radians(-60), math.radians(-42)))
dial('w2l_press8', [(t, math.radians(-120 + t * 30)) for t in range(0, 9, 2)], 'BAR', (math.radians(30), math.radians(90)), col='2F7A4C')
plate('w2l_up', 220, 72, '2B2D30', 'E8E2D0', [(110, 36, 'UP', 48, 'black', 'mm')])
plate('w2l_down', 220, 72, '2B2D30', 'E8E2D0', [(110, 36, 'DOWN', 46, 'black', 'mm')])
plate('w2l_updown2', 420, 128, '26282B', 'E8E2D0', [(210, 40, 'GRILLE', 46, 'black', 'mm'), (210, 94, 'UP / DOWN', 36, 'bold', 'mm')])
plate('w2l_secdown', 420, 128, 'D9D2BE', '26221C', [(210, 64, 'DOWN: SECURITY', 42, 'black', 'mm')], 4)
plate('w2l_danger', 420, 300, 'D9A72A', '17140E', [(210, 70, 'DANGER', 84, 'black', 'mm'), (210, 160, 'MOVING SHUTTER', 40, 'black', 'mm'), (210, 230, 'KEEP CLEAR', 56, 'black', 'mm')], 6)
for i, t in enumerate(('WEST', 'EAST', 'UPPER', 'BELOW')): plate(f'w2l_sec{i + 1}', 256, 96, '26282B', 'E8E2D0', [(128, 48, t, 56, 'black', 'mm')])
plate('w2l_sections', 1024, 128, '26282B', 'E8E2D0', [(40, 64, 'SECTION LIGHTING', 60, 'black', 'lm'), (984, 64, 'MAX. TWO AT A TIME', 34, 'bold', 'rm')])
plate('w2l_fusehere', 420, 128, 'D9D2BE', '26221C', [(210, 64, 'CONSOLE FUSE 6 A', 40, 'black', 'mm')], 4)
plate('w2l_gate', 512, 96, '26282B', 'E8E2D0', [(256, 48, 'FRONT SHUTTER', 52, 'black', 'mm')])
for i, t in enumerate(("A  BELLAMY'S", 'B  ARCADE', 'C  CINEMA')): plate(f'w2l_circ{i + 1}', 420, 96, '26282B', 'E8E2D0', [(24, 48, t, 46, 'black', 'lm')])
plate('w2l_start', 256, 96, '26282B', 'E8E2D0', [(128, 48, 'START', 54, 'black', 'mm')])
plate('w2l_fusecard', 640, 420, 'E7DFC8', '1F2A4A', [(320, 60, 'SIX', 84, 'black', 'mm'), (320, 128, 'CARTRIDGE FUSES', 40, 'black', 'mm'), (320, 392, '6 A   250 V   SLOW', 24, 'bold', 'mm', 'A33024')], 5)
plate('w2l_radio', 256, 128, '1B1C1E', 'D9D6CC', [(128, 44, 'CH 3', 48, 'black', 'mm'), (128, 98, 'STAFF ONLY', 26, 'bold', 'mm')])
plate('w2l_torch', 256, 96, 'C9B53A', '1A1712', [(128, 48, 'HEAVY DUTY', 34, 'black', 'mm')])
plate('w2l_diesel', 512, 256, 'E2C22E', '17140E', [(256, 96, 'DIESEL', 118, 'black', 'mm'), (256, 200, '10 LITRES', 48, 'black', 'mm')], 6)
plate('w2l_plaster', 256, 512, 'E9E3D2', '9A2B26', [(128, 90, '1', 90, 'black', 'mm'), (128, 190, 'ADHESIVE', 38, 'black', 'mm'), (128, 232, 'DRESSING', 38, 'black', 'mm'), (128, 330, 'STERILE', 30, 'bold', 'mm'), (128, 366, 'unless opened', 20, 'med', 'mm'), (128, 470, 'PULL', 26, 'bold', 'mm')])
def _cross(): c = Cv(256, 256, 'F1EDE2', 2); c.rect(98, 36, 60, 184, '2F6B4A', 4); c.rect(36, 98, 184, 60, '2F6B4A', 4); return c.done()
REGS['w2l_cross'] = _cross
plate('w2l_firstaid', 640, 160, 'F1EDE2', '2F6B4A', [(320, 80, 'FIRST AID', 104, 'black', 'mm')])
plate('w2l_yellows', 640, 220, 'E9DFC4', '3A2D1C', [(320, 52, 'MASCOT, REPAIR KIT', 48, 'serif', 'mm'), (320, 112, 'one costume, seven shades', 30, 'serifit', 'mm'), (320, 176, 'DISPLAY DEPT. 1996', 28, 'bold', 'mm')], 4)
def _tape(cm=True):
    """1 m of a tailor's tape, 20 mm wide: numbers every centimetre, ends at the bottom"""
    w, h = 64, 3200; c = Cv(w, h, 'E3C658', 1); [c.line([(0, y * 3.2), (64 * (.30 if y % 10 else .46 if y % 100 else 1), y * 3.2)], '221C14', 1.6 if y % 10 else 2.2) for y in range(0, 1000, 5) if y % 10 == 0 or True]; [c.txt(45, y * 32 + 16, str(y + 1), 21, '9E2A22' if (y + 1) % 10 == 0 else '221C14', 'black') for y in range(100)]; return c.done()
REGS['w2l_tape'] = _tape
def _st8():
    c = Cv(512, 512, 'F2ECDC', 2); c.ell(256, 256, 250, 250, 'F2ECDC'); c.ell(256, 256, 236, 236, None, 'A33024', 14); c.txt(256, 262, '8', 380, '1C2B57', 'serif'); return age(c.done(), .25, 8, False)
REGS['w2l_eight'] = _st8
plate('w2l_flush', 256, 96, 'E8E4DA', '303030', [(128, 48, 'PUSH', 48, 'bold', 'mm')])
plate('w2l_dryer', 420, 256, 'C9CCD0', '2A3038', [(210, 60, 'WARM AIR', 54, 'black', 'mm'), (210, 126, 'PUSH BUTTON', 34, 'bold', 'mm'), (210, 176, 'RUB HANDS', 34, 'bold', 'mm'), (210, 224, 'STOPS BY ITSELF', 26, 'bold', 'mm')])
def _occ():
    c = Cv(256, 256, 'E9E6DC', 2); c.d.pieslice(c._b((0, 0, 256, 256)), 180, 360, fill=hx('2F7A4C')); c.d.pieslice(c._b((0, 0, 256, 256)), 0, 180, fill=hx('A82A22')); return c.done()
REGS['w2l_occ'] = _occ
def _wcsign(kind):
    def f():
        c = Cv(384, 384, '1F3F44', 2); W = 'EFE9D8'
        def person(x, k, skirt):
            c.ell(x, 78, 26 * k, 26 * k, W)
            if skirt: c.poly([(x - 20, 112), (x + 20, 112), (x + 62, 250), (x - 62, 250)], W)
            else: c.rect(x - 40, 112, 80, 128, W, 18)
            c.rect(x - 32, 238, 26, 100, W, 10); c.rect(x + 6, 238, 26, 100, W, 10)
        if kind == 'm': person(192, 1.2, False)
        if kind == 'w': person(192, 1.2, True)
        if kind == 'a': c.ell(170, 78, 26, 26, W); c.line([(172, 110), (180, 210), (262, 214), (296, 300)], W, 26); c.d.arc(c._b((92, 170, 272, 350)), 20, 285, fill=hx(W), width=36); c.line([(176, 150), (244, 154)], W, 20)
        c.rect(10, 10, 364, 364, None, 24, W, 5); return c.done()
    return f
for k in 'mwa': REGS[f'w2l_wc_{k}'] = _wcsign(k)
plate('w2l_soap', 256, 128, 'DAD7CE', '303840', [(128, 44, 'SOAP', 54, 'black', 'mm'), (128, 98, 'PRESS', 30, 'bold', 'mm')])
plate('w2l_baby', 640, 200, 'E6E0D2', '3A5A66', [(320, 70, 'BABY CHANGE', 72, 'black', 'mm'), (320, 146, 'Fasten the strap. Never leave a child alone.', 24, 'bold', 'mm')])
for n in range(1, 9):
    def _st(n=n):
        c = Cv(512, 512, 'B98E56', 1); c.txt(256, 250, str(n), 430, '2A2018', 'black'); a = np.asarray(c.done().convert('RGB'), np.float32) / 255; k = .5 * cloud(512, 512, 46, 60 + n) + .5 * cloud(512, 512, 150, 80 + n); m = (np.abs(a - np.array([.725, .557, .337])).sum(2) > .25) & (k > .30); bg = np.array(hx('B08A5A')[:3], np.float32) / 255; o = np.ones((512, 512, 3), np.float32) * bg * (1 + .10 * (cloud(512, 512, 5, 4) - .5))[..., None]; o[m] = np.array([.16, .13, .10]) * (1 + .5 * k[m][:, None]); o[250:262, :, :][:, :, :] = np.where(m[250:262, :, None], np.array(bg), o[250:262]); return Image.fromarray((np.clip(o, 0, 1) * 255).astype(np.uint8))
    REGS[f'w2l_st{n}'] = _st
plate('w2l_group', 640, 200, 'E5DCC2', '221E18', [(320, 60, "BELLAMY'S FIXTURES", 46, 'black', 'mm'), (320, 130, 'WINDOW GROUP', 64, 'black', 'mm')], 4)
plate('w2l_load', 420, 128, 'D9D2BE', '9A2B26', [(210, 64, 'MAX. 500 KG', 56, 'black', 'mm')], 4)
plate('w2l_wash', 512, 256, 'C9CCD0', '20262C', [(256, 64, 'LOAD 18 KG', 56, 'black', 'mm'), (256, 140, 'DO NOT OPEN', 44, 'black', 'mm'), (256, 196, 'WHILE DRUM TURNS', 36, 'bold', 'mm')])
plate('w2l_timer', 256, 256, 'E2DDD0', '2A2A2A', [(128, 60, 'LIGHT', 54, 'black', 'mm'), (128, 206, '40 SEC.', 44, 'bold', 'mm')])
plate('w2l_punch', 512, 160, '26282B', 'E8E2D0', [(256, 56, 'TIME RECORDER', 48, 'black', 'mm'), (256, 118, 'ONE CARD, ONE PERSON', 28, 'bold', 'mm')])
def _card():
    im = paper(200, 420, 'EBDFB6', 9); r = random.Random(2); im = typed(im, [(100, 26, 'TIME CARD', 22, 'black', 'mm')] + [(20, 80 + i * 24, f'{r.randint(7, 10):02d}:{r.randint(0, 59):02d}   {r.randint(16, 21):02d}:{r.randint(0, 59):02d}', 17, 'type', 'lm') for i in range(12)], '3A2F4A'); return im
REGS['w2l_card'] = _card
def _film():
    c = Cv(640, 176, '3A2418', 2); [c.rect(6 + i * 23, y, 13, 11, 'B9A78A', 3) for i in range(28) for y in (8, 157)]; [c.rect(8 + i * 106, 30, 98, 116, '1E120C', 4) for i in range(6)]; r = random.Random(4)
    for i in range(6): x = 8 + i * 106; c.rect(x + 6, 36, 86, 60, '4A2E1C', 3); c.ell(x + 49 + i * 1.5, 100, 17, 21, '2A1810'); c.rect(x + 28 + i * 1.5, 118, 42, 28, '2A1810', 8)
    return c.done()
REGS['w2l_film'] = _film
plate('w2l_timer1', 256, 247, 'DCD6C4', '2A2A2A', [(128, 70, 'LIGHT', 66, 'black', 'mm'), (128, 150, 'PRESS', 44, 'bold', 'mm'), (128, 205, 'AND HOLD ON', 26, 'bold', 'mm')])
plate('w2l_timer2', 256, 60, 'DCD6C4', '9A2B26', [(128, 30, '40 SECONDS', 38, 'black', 'mm')])
plate('w2l_inout', 420, 46, 'D9D2BE', '26221C', [(210, 23, 'IN            OUT', 30, 'black', 'mm')])
def _clk():
    c = Cv(512, 512, 'ECE4CE', 2); [c.txt(256 + 186 * math.sin(math.radians(30 * i)), 256 - 186 * math.cos(math.radians(30 * i)), str(i), 46, '26221C', 'bold') for i in range(1, 13)]
    for i in range(60): a = math.radians(6 * i); k = 26 if i % 5 == 0 else 12; c.line([(256 + 244 * math.sin(a), 256 - 244 * math.cos(a)), (256 + (244 - k) * math.sin(a), 256 - (244 - k) * math.cos(a))], '26221C', 6 if i % 5 == 0 else 2)
    return age(c.done(), .35, 5, False)
REGS['w2l_clock'] = _clk
def _ct():
    im = paper(400, 150, 'E6D9AC', 8); im = typed(im, [(200, 30, 'TIME CARD', 26, 'black', 'mm'), (26, 76, 'NAME', 15, 'med', 'lm'), (26, 126, '06/14    OUT  21:04', 20, 'type', 'lm')], '3A2F4A'); return im
REGS['w2l_cardtop'] = _ct
REGS['w2l_milk'] = lambda: used(write(paper(420, 294, 'F0E9A8', 9), [lambda L: (gary(21, 8).line(L, 30, 92, 'Whoever finishes', 1.0), gary(21, 9).line(L, 30, 156, 'the milk buys', 1.0), gary(21, 10).line(L, 30, 220, 'the milk.  G.', 1.0))], BLUE, 'ball', 3), .4, 12)
handlabel('w2l_laundry', 640, 188, 'A79A78', walt(40, 3, tool='marker', w=8.5, loose=.05), [(30, 132, 'DISPLAY LAUNDRY', .74)], '2A2620')
def _pop():
    c = Cv(512, 160, 'EDE3CB', 2); [c.poly([(i * 64 + 6, 0), (i * 64 + 32, 0), (i * 64 + 32, 160), (i * 64 + 6, 160)], '8E2A2E') for i in range(8)]; [(c.ell(x, 80, 74, 46, 'EDE3CB'), c.ell(x, 80, 68, 41, None, '8E2A2E', 4), c.txt(x, 70, 'POPCORN', 22, '8E2A2E', 'black'), c.txt(x, 97, 'fresh', 18, '3A2A22', 'serifit')) for x in (128, 384)]; return age(c.done(), .3, 4, False)
for _i, (_n, _t, _x) in enumerate((('glass', 'GLASS', 40), ('tile', 'TILE', 92), ('bleach', 'BLEACH', 20), ('floor', 'FLOOR', 44))): handlabel('w2l_bot_' + _n, 340, 150, 'D8CBA0', walt(60 + _i, 3, tool='marker', w=8.5, loose=.05), [(_x, 106, _t, .62)], '1E1C1A')   # decanted: masking tape and marker
REGS['w2l_popcorn'] = _pop
for _i, _n in enumerate(('Curtis', 'Yolanda', 'Greg', 'Missy', 'Arnie', 'Dawn', 'Nell')): handlabel(f'w2l_tag{_i + 1}', 256, 256, 'E9DFC4', neat(30, 21, w=4.4), [(34, 128, str(_i + 1), 1.55), (24, 212, _n, .98 if len(_n) < 7 else .84)], '2B2B4A', 'ball')
# ================================================================== atlas of the loose papers
def atlas(cache=None):
    from make_prints import pack, OUT
    d = {k: make(k).convert('RGBA') for k in REGS if k.startswith('w2_')}
    for f in (.96, .92, .88, .84, .80):
        try: uv = pack({k: v.resize((int(v.width * f), int(v.height * f)), Image.LANCZOS) for k, v in d.items()}, (4096, 2048), 'w2tmp'); print('scale', f); break
        except AssertionError as e: print(f, repr(e)[:80])
    im = Image.open(f'{OUT}/w2tmp.png'); im.save(f'{OUT}/T_w2_papers_A.jpg', quality=93, subsampling=0); os.remove(f'{OUT}/w2tmp.png'); json.dump(uv, open(os.path.join(HERE, 'w2_tools_uv.json'), 'w'), indent=0); print('papers', im.size, len(uv))
if __name__ == '__main__':
    a = sys.argv[1:]
    if a and a[0] == 'sheet':
        ims = [make(n) for n in a[2:]]; W = 1900; x = y = rowh = 0; pos = []
        for i in ims:
            if x + i.width > W: x = 0; y += rowh + 12; rowh = 0
            pos.append((x, y)); x += i.width + 12; rowh = max(rowh, i.height)
        s = Image.new('RGB', (W, y + rowh), (60, 60, 64)); [s.paste(i, p) for i, p in zip(ims, pos)]; s.save(a[1])
    else: atlas()
