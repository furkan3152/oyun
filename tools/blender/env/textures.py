"""Merryfield texture library. Downloads CC0 sources (ambientCG / Poly Haven), normalises them and writes
<set>_a.jpg (sRGB albedo) <set>_n.jpg (OpenGL normal) <set>_m.png (R metallic, G AO, B height, A smoothness)
to game/Assets/Art/Textures, plus self-made patterns, posters and screens.  python textures.py [set ...]"""
import io, os, sys, json, math, random, zipfile, requests
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..'))
OUT = os.path.join(ROOT, 'game/Assets/Art/Textures'); os.makedirs(OUT, exist_ok=True)
CACHE = os.environ.get('ENV_CACHE', '/tmp/claude-0/s/282951432626/scratchpad/env') + '/dl'; os.makedirs(CACHE, exist_ok=True)
S = 1024
# set: (source, tint?, metallic override, mean albedo for tintables)
SETS = dict(
 terrazzo=('acg:Terrazzo011', 0), terrazzotint=('acg:Terrazzo005', .82), plaster=('acg:Plaster001', .86), ceiltile=('acg:OfficeCeiling001', 0),
 tilesmall=('acg:Tiles133A', .84), tilegrime=('acg:Tiles133C', 0), tile=('acg:Tiles107', .86), parquet=('acg:WoodFloor051', 0),
 planks=('acg:WoodFloor043', 0), oldplanks=('acg:Planks037A', 0), veneer=('acg:Wood094', .7), concrete=('acg:Concrete034', .72), concretefloor=('acg:Concrete036', 0),
 brick=('acg:Bricks105', .7), stone=('acg:Bricks108A', 0), adobe=('acg:PaintedPlaster017', .85), terracotta=('ph:terracotta_floor_tiles', 0),
 brushed=('acg:Metal009', .8), corrugated=('acg:CorrugatedSteel005', .75), rust=('acg:Rust009', 0), diamond=('acg:DiamondPlate008C', .6),
 velvet=('acg:Fabric022', .75), leather=('acg:Leather037', .8), carpet=('acg:Carpet012', .75), travertine=('acg:Travertine009', 0),
 marbleblk=('acg:Marble016', 0), osb=('acg:Chipboard004', 0), cardboard=('acg:Cardboard004', 0), soil=('acg:Ground048', 0),
 foam=('acg:AcousticFoam001', .4), lino=('ph:old_linoleum_flooring_01', 0), rubber=('acg:Rubber004', .6),
)
def _get(url, name):
    p = os.path.join(CACHE, name)
    if not os.path.exists(p):
        r = requests.get(url, timeout=300); r.raise_for_status(); open(p, 'wb').write(r.content)
    return p
def fetch(src):
    kind, i = src.split(':'); m = {}
    if kind == 'acg':
        z = zipfile.ZipFile(_get(f'https://ambientcg.com/get?file={i}_1K-JPG.zip', i + '.zip'))
        for n in z.namelist():
            for k in ('Color', 'NormalGL', 'Roughness', 'Metalness', 'AmbientOcclusion', 'Displacement'):
                if n.endswith(f'_{k}.jpg'): m[k] = Image.open(io.BytesIO(z.read(n)))
    else:
        f = requests.get(f'https://api.polyhaven.com/files/{i}', timeout=60).json() if not os.path.exists(f'{CACHE}/{i}.json') else json.load(open(f'{CACHE}/{i}.json'))
        json.dump(f, open(f'{CACHE}/{i}.json', 'w'))
        for k, ph in (('Color', 'Diffuse'), ('NormalGL', 'nor_gl'), ('Roughness', 'Rough'), ('AmbientOcclusion', 'AO'), ('Displacement', 'Displacement')):
            if ph in f: m[k] = Image.open(_get(f[ph]['1k']['jpg']['url'], f'{i}_{ph}.jpg'))
    return m
def arr(im, mode): return np.asarray(im.convert(mode).resize((S, S), Image.LANCZOS), np.float32) / 255
def save(name, a, n=None, rough=None, metal=None, ao=None, h=None):
    Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{OUT}/{name}_a.jpg', quality=93)
    if n is not None: Image.fromarray((np.clip(n, 0, 1) * 255 + .5).astype(np.uint8)).save(f'{OUT}/{name}_n.jpg', quality=95, subsampling=0)
    if rough is not None:
        z = np.zeros(rough.shape, np.float32); o = np.ones(rough.shape, np.float32)
        m = np.stack([z if metal is None else metal, o if ao is None else ao, z + .5 if h is None else h, 1 - rough], -1)
        Image.fromarray((np.clip(m, 0, 1) * 255 + .5).astype(np.uint8), 'RGBA').save(f'{OUT}/{name}_m.png', optimize=True)
def h2n(h, k=2.):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * k; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * k
    n = np.stack([-dx, dy, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); return n * .5 + .5
def tilenoise(seed, octs=((4, 1), (8, .5), (16, .3), (32, .2)), s=S):
    r = np.random.default_rng(seed); o = np.zeros((s, s), np.float32)
    for f, w in octs:
        g = r.random((f, f), np.float32); g = np.pad(g, ((2, 3), (2, 3)), 'wrap')
        t = np.arange(s) / s * f + 2; i = t.astype(int); u = t - i; u = u * u * (3 - 2 * u)
        a = g[i][:, i]; b = g[i][:, i + 1]; c = g[i + 1][:, i]; d = g[i + 1][:, i + 1]
        o += w * ((a * (1 - u) + b * u) * (1 - u[:, None]) + (c * (1 - u) + d * u) * u[:, None])
    o -= o.min(); return o / o.max()
def make_set(name):
    src, tint = SETS[name]; m = fetch(src); a = arr(m['Color'], 'RGB')
    if tint:
        l = a @ np.array([.3, .59, .11], np.float32); l = l / l.mean(); c = .45 if name == 'terrazzotint' else .85 if name in ('foam', 'brick', 'veneer') else .55
        a = np.repeat((tint * (1 + (l - 1) * c))[..., None], 3, -1)
    if name == 'terrazzo': u = a.mean((0, 1)); a = u + (a - u) * .5
    ro = arr(m['Roughness'], 'L'); me = arr(m['Metalness'], 'L') if 'Metalness' in m else None
    ao = arr(m['AmbientOcclusion'], 'L') if 'AmbientOcclusion' in m else None; h = arr(m['Displacement'], 'L') if 'Displacement' in m else None
    save(name, a, arr(m['NormalGL'], 'RGB'), ro, me, ao, h)
# ---------- own patterns
SS = 2
class Tile:
    """supersampled tileable canvas; coordinates 0..1"""
    def __init__(s, bg): s.n = S * SS; s.im = Image.new('RGB', (s.n, s.n), bg); s.d = ImageDraw.Draw(s.im)
    def poly(s, pts, col):
        for ox in (-1, 0, 1):
            for oy in (-1, 0, 1): s.d.polygon([((x + ox) * s.n, (y + oy) * s.n) for x, y in pts], fill=col)
    def line(s, pts, w, col):
        for ox in (-1, 0, 1):
            for oy in (-1, 0, 1):
                q = [((x + ox) * s.n, (y + oy) * s.n) for x, y in pts]; r = w * s.n / 2
                s.d.line(q, fill=col, width=int(r * 2), joint='curve')
                for x, y in q: s.d.ellipse((x - r, y - r, x + r, y + r), fill=col)
    def circ(s, x, y, r, col, w=0):
        s.poly([(x + r * math.cos(t * math.pi / 48), y + r * math.sin(t * math.pi / 48)) for t in range(96)], col) if not w else \
        s.line([(x + r * math.cos(t * math.pi / 48), y + r * math.sin(t * math.pi / 48)) for t in range(97)], w, col)
    def out(s): return np.asarray(s.im.resize((S, S), Image.LANCZOS), np.float32) / 255
def star(x, y, r, k=5, q=.42, a0=0): return [(x + (r if i % 2 == 0 else r * q) * math.sin(a0 + i * math.pi / k), y - (r if i % 2 == 0 else r * q) * math.cos(a0 + i * math.pi / k)) for i in range(2 * k)]
def as_carpet(name, a, dirt=.12, seed=1):
    m = fetch(SETS['carpet'][0]); c = arr(m['Color'], 'L'); c = c / c.mean(); n = arr(m['NormalGL'], 'RGB')
    d = 1 - dirt * tilenoise(seed); save(name, a * (1 + (c[..., None] - 1) * .55) * d[..., None], n, np.full((S, S), .95, np.float32), None, arr(m['AmbientOcclusion'], 'L') if 'AmbientOcclusion' in m else None)
def carpet_cinema():
    t = Tile('#4a0f22'); G, R, T, C = '#d99a2b', '#8f1d33', '#1f5a63', '#f0cf86'
    for i in range(2):
        for j in range(2):
            x, y = .25 + .5 * i, .25 + .5 * j
            if (i + j) % 2 == 0:
                t.circ(x, y, .215, R); t.circ(x, y, .2, G, .012); t.circ(x, y, .165, G, .005); t.poly(star(x, y, .14, 8, .5), G); t.poly(star(x, y, .085, 8, .5), '#4a0f22'); t.circ(x, y, .03, C)
            else:
                for q in range(4):
                    a = q * math.pi / 2 + math.pi / 4; pts = [(x + (.03 + .017 * k) * math.cos(a + k * .33), y + (.03 + .017 * k) * math.sin(a + k * .33)) for k in range(11)]
                    t.line(pts, .017, T); t.line(pts, .006, C); t.circ(*pts[-1], .018, G)
    for i in range(2):
        for j in range(2): t.poly(star(.5 * i, .5 * j, .05, 4, .35), G); t.circ(.5 * i, .5 * j + .25, .014, C); t.circ(.5 * i + .25, .5 * j, .014, C)
    as_carpet('carpet_cinema', t.out(), .2, 3)
def carpet_arcade():
    t = Tile('#0c0a1e'); r = random.Random(11); P = ['#ff3f8e', '#21d0c6', '#ffd02e', '#7c4dff', '#ff7a2f', '#3aa0ff']
    pts = []
    for _ in range(4000):
        x, y = r.random(), r.random()
        if all(min(abs(x - a), 1 - abs(x - a)) ** 2 + min(abs(y - b), 1 - abs(y - b)) ** 2 > .148 ** 2 for a, b in pts): pts.append((x, y))
    for i in range(130): t.circ(r.random(), r.random(), r.choice((.002, .003, .0045)), r.choice(P + ['#ffffff']))
    for k, (x, y) in enumerate(pts):
        c, c2 = r.sample(P, 2); a = r.random() * 6.28; k %= 6
        if k == 0: t.circ(x, y, .05, c); t.circ(x + .013, y - .013, .034, c2); t.line([(x + .085 * math.cos(b / 10 * 6.283) * 1. , y + .026 * math.sin(b / 10 * 6.283) + .02 * math.cos(b / 10 * 6.283)) for b in range(11)], .007, c2)
        elif k == 1: t.line([(x + (i - 3) * .021 * math.cos(a) - (.022 if i % 2 else -.022) * math.sin(a), y + (i - 3) * .021 * math.sin(a) + (.022 if i % 2 else -.022) * math.cos(a)) for i in range(7)], .013, c)
        elif k == 2: p = [(x + .055 * math.sin(a + i * 2.094), y - .055 * math.cos(a + i * 2.094)) for i in range(3)]; t.poly(p, c); q = [(x + .02 * math.sin(a + i * 2.094), y - .02 * math.cos(a + i * 2.094)) for i in range(3)]; t.poly(q, '#0c0a1e')
        elif k == 3: t.poly(star(x, y, .055, 5, .45, a), c)
        elif k == 4: t.line([(x + (i - 10) * .0062 * math.cos(a) - .024 * math.sin(i * .63) * math.sin(a), y + (i - 10) * .0062 * math.sin(a) + .024 * math.sin(i * .63) * math.cos(a)) for i in range(21)], .012, c)
        else: t.circ(x, y, .045, c, .012); t.circ(x, y, .018, c2)
    as_carpet('carpet_arcade', t.out(), .1, 5)
def carpet_plain(): pass
def mats_play():
    """2x2 interlocking foam mats, 1 m each at 2 m tile"""
    t = Tile('#000'); C = ['#f4b41a', '#e8503a', '#2aa7a0', '#4a7bd8']; e = .012
    for i in range(2):
        for j in range(2):
            c = C[(i + 2 * j)]; t.poly([(i / 2 + e * .15, j / 2 + e * .15), (i / 2 + .5 - e * .15, j / 2 + e * .15), (i / 2 + .5 - e * .15, j / 2 + .5 - e * .15), (i / 2 + e * .15, j / 2 + .5 - e * .15)], c)
    for i in range(2):
        for j in range(2):
            c = C[(i + 2 * j)]
            for k in range(6):
                if k % 2: 
                    u = (k + .5) / 6 / 2
                    t.circ(i / 2 + u, j / 2, .02, c); t.circ(i / 2, j / 2 + u, .02, c)
    a = t.out(); n = tilenoise(4, ((64, 1), (128, .8), (256, .6))); g = a.sum(-1); edge = np.abs(np.roll(g, 2, 0) - np.roll(g, -2, 0)) + np.abs(np.roll(g, 2, 1) - np.roll(g, -2, 1)); edge = np.clip(edge * 2, 0, 1)
    h = .15 * n - edge * .6; save('mats_play', a * (1 - .45 * edge[..., None]) * (.93 + .1 * n[..., None]), h2n(h, 1.6), .55 + .15 * n)
def checker():
    """4x4 vinyl tiles, tinted light/dark by palette in shader is impossible: cream + coral/teal accents"""
    n = tilenoise(9, ((8, 1), (32, .8), (128, .6))); a = np.zeros((S, S, 3), np.float32); q = S // 4; h = np.ones((S, S), np.float32)
    for i in range(4):
        for j in range(4):
            c = (.93, .88, .76) if (i + j) % 2 == 0 else ((.80, .25, .20) if True else 0)
            v = 1 + (random.Random(i * 7 + j).random() - .5) * .07; a[j * q:(j + 1) * q, i * q:(i + 1) * q] = np.array(c) * v
    for k in range(4): h[k * q:k * q + 2] = 0; h[:, k * q:k * q + 2] = 0
    save('checker', a * (.9 + .12 * n[..., None]) * (.55 + .45 * h[..., None]), h2n(h * .5 + n * .06, 1.2), .28 + .3 * n + (1 - h) * .4)
    a2 = np.where((a[..., :1] < .85), a * 0 + np.array([.06, .06, .07]), a * .98); save('checker_bw', a2 * (.9 + .12 * n[..., None]) * (.55 + .45 * h[..., None]))
def smooth():
    """almost flat paint / plastic: micro scratches + smudges, tintable"""
    n = tilenoise(21, ((4, 1), (8, 1), (16, .7), (64, .4))); r = np.random.default_rng(3); im = Image.new('L', (S * 2, S * 2), 0); d = ImageDraw.Draw(im)
    for _ in range(420):
        x, y = r.random(2) * S * 2; a = r.random() * 6.28; l = r.random() ** 2 * 260 + 20
        for ox in (-S * 2, 0, S * 2):
            for oy in (-S * 2, 0, S * 2): d.line((x + ox, y + oy, x + ox + l * math.cos(a), y + oy + l * math.sin(a)), fill=int(60 + r.random() * 160), width=1)
    sc = np.asarray(im.resize((S, S), Image.LANCZOS), np.float32) / 255; a = np.repeat((.86 * (1 - .06 * n) * (1 - sc * .12))[..., None], 3, -1)
    save('smooth', a, h2n(n * .05 - sc * .12, 1.), .24 + .22 * n + sc * .4, None, None)
def wall_danny():
    a = np.ones((S, S, 3), np.float32) * np.array([.27, .36, .46]); n = tilenoise(30, ((8, 1), (64, .4), (256, .5))); save('wallpaint', np.repeat((.85 + .1 * (n - .5))[..., None], 3, -1), h2n(tilenoise(31, ((128, 1), (256, 1))) * .12, 1.2), .7 + .15 * n)
def wall_mom():
    t = Tile('#f3e3bf')
    for i in range(8): t.poly([(i / 8, 0), (i / 8 + 1 / 16, 0), (i / 8 + 1 / 16, 1), (i / 8, 1)], '#efd9a6')
    for i in range(4):
        for j in range(4):
            x, y = i / 4 + 1 / 32 + (.125 if j % 2 else 0), j / 4 + .1
            t.line([(x, y + .012), (x + .006, y + .05), (x - .002, y + .085)], .004, '#7d9a5a'); t.poly([(x + .002, y + .05), (x + .032, y + .03), (x + .012, y + .062)], '#7d9a5a'); t.poly([(x + .002, y + .066), (x - .028, y + .044), (x - .006, y + .078)], '#8aa866')
            for k in range(6): t.circ(x + .017 * math.cos(k * 1.047), y + .017 * math.sin(k * 1.047), .0105, '#e2862f')
            t.circ(x, y, .0095, '#c5521d')
    n = tilenoise(33, ((4, 1), (16, .5), (256, .6))); save('wallpaper_mom', t.out() * (.93 + .09 * n[..., None]), h2n(tilenoise(34, ((256, 1), (512, 1))) * .1), .75 + .1 * n)
OWN = dict(carpet_cinema=carpet_cinema, carpet_arcade=carpet_arcade, mats_play=mats_play, checker=checker, smooth=smooth, wallpaint=wall_danny, wallpaper_mom=wall_mom)
if __name__ == '__main__':
    names = sys.argv[1:] or list(SETS) + list(OWN)
    for n in names:
        (make_set(n) if n in SETS else OWN[n]()); print('ok', n, flush=True)
