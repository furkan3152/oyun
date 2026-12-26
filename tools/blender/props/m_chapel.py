"""The buried chapel."""
from lib import *
STEEL = 'mat_pal_metal'
@prop('pew')
def _(p):
    """2.0 m oak pew with bible rack on the back"""
    W = 2.0; m = 'mat_wood_dark'; p.box(0, -.04, .42, W - .08, .42, .045, m, r=.014, seg=3)
    with p.at(0, .17, .46, rx=-9): p.box(0, 0, 0, W - .08, .035, .50, m, r=.012, seg=3); p.box(0, -.004, .48, W - .04, .065, .05, m, r=.02, seg=3)
    for s in (-1, 1): p.prism(s * (W / 2 - .035), 0, 0, [(-.27, 0), (-.27, .06), (-.23, .10), (-.23, .40), (-.27, .50), (-.24, .60), (-.12, .63), (.10, .66), (.20, 1.02), (.27, 1.04), (.31, 1.0), (.29, .10), (.31, .06), (.31, 0)], .06, m, r=.012, axis='x')
    p.box(0, .06, .12, W - .12, .03, .28, m, r=.004); p.box(0, .275, .62, 1.5, .012, .16, m, r=.004); [p.box(-.5 + i * .5, .262, .66, .14, .025, .19, 'mat_pal_matte', c, r=.004) for i, c in enumerate(('burgundy', 'navy', 'burgundy'))]; p.col(0, 0, 0, W, .58, .9)
@prop('pew_broken')
def _(p):
    m = 'mat_wood_dark'; end = [(-.27, 0), (-.27, .06), (-.23, .10), (-.23, .40), (-.27, .50), (-.24, .60), (-.12, .63), (.10, .66), (.20, 1.02), (.27, 1.04), (.31, 1.0), (.29, .10), (.31, .06), (.31, 0)]
    p.prism(-.93, 0, 0, end, .06, m, r=.012, axis='x')
    with p.at(-.93, -.02, .44, ry=13.2): p.box(.93, -.04, -.025, 1.86, .42, .045, m, r=.014, seg=3)   # seat, one end on the floor
    with p.at(.02, .34, .0, rx=-64, rz=-7): p.box(0, 0, 0, 1.84, .035, .48, m, r=.012, seg=3)      # back leans on nothing any more
    with p.at(1.12, -.35, .03, ry=90, rz=205): p.prism(0, 0, 0, end, .06, m, r=.012, axis='x')
    [p.box(x, y, 0, .22, .03, .02, 'mat_wood_raw', r=.002) for x, y in ((.4, -.5), (-.2, -.42))]; p.col(0, 0, 0, 1.9, .7, .6)
@prop('altar')
def _(p):
    p.box(0, 0, 0, 1.9, .85, .12, 'mat_marble', r=.02, seg=3); p.box(0, 0, .12, 1.6, .62, .78, 'mat_marble', r=.02, seg=3); p.box(0, 0, .90, 1.8, .76, .09, 'mat_marble', r=.022, seg=3)
    for x in (-.52, 0, .52): p.box(x, -.315, .24, .40, .02, .54, 'mat_marble', r=.012)
    p.box(0, -.33, .40, .05, .02, .26, STEEL, 'brass', r=.005); p.box(0, -.33, .53, .17, .02, .05, STEEL, 'brass', r=.005)
    N = 40; p.grid(lambda u, v: ((u - .5) * .74, -.39 - .003 * v, .995 - .52 * (v - .16) / .84 - (.02 * abs(sin(u * 8 * pi)) if v > .99 else 0)) if v > .16 else ((u - .5) * .74, .39 - .78 * v / .16, .996), N, 8, 'mat_fabric_cream', metres=(.74, 1.3), flip=True); p.grid(lambda u, v: ((u - .5) * .74, .391 + .002 * v, .995 - .3 * v), 8, 3, 'mat_fabric_cream', metres=(.74, .3), flip=False)
    p.col(0, 0, 0, 1.9, .85, 1.0)
@prop('cross', wall=True)
def _(p):
    """plain wooden cross, 2.3 m, with a warm glow strip behind (emi_halo)"""
    m = 'mat_wood_mid'; p.box(0, 0, 0, .17, .11, 2.3, m, r=.018, seg=3); p.box(0, 0, 1.50, 1.25, .108, .17, m, r=.018, seg=3); p.cyl(0, -.05, 1.585, .03, .014, STEEL, 'gunmetal', seg=6, axis='y'); [p.cyl(x, -.05, z, .011, .010, STEEL, 'gunmetal', seg=8, axis='y') for x, z in ((-.05, 1.54), (.05, 1.63))]
    with p.part('emi_halo'): p.box(0, .062, .06, .05, .012, 2.18, 'emi_warm', r=0, seg=1); p.box(0, .062, 1.56, 1.12, .012, .05, 'emi_warm', r=0, seg=1)
def cand(p, x, y, z, r, h, lit=True, col='ivory', part=None):
    f = lambda a, i: 1 + .05 * sin(3 * a + i * 2 + x * 40) if i else 1
    p.lathe(x, y, z, [(0, 0), (r * 1.25, 0), (r * 1.18, .006), (r * 1.02, .014), (r, h * .5), (r * 1.02, h - .008), (r * .92, h + .004), (r * .62, h - .012), (0, h - .015)], 'mat_pal_plastic', col, 14, fn=f); [p.tube([(x + r * cos(a), y + r * sin(a), z + h), (x + r * 1.10 * cos(a), y + r * 1.10 * sin(a), z + h * k), (x + r * 1.06 * cos(a), y + r * 1.06 * sin(a), z + h * (k - .1))], [.004, .006, .008], 'mat_pal_plastic', col, 5) for a, k in ((x * 50, .55), (x * 50 + 2.4, .72))]; p.bar((x, y, z + h - .015), (x + .002, y, z + h + .012), .0016, 'mat_pal_matte', 'black', 5)
    def fl(): p.lathe(x, y, z + h + .006, [(0, 0), (.0055, .006), (.0075, .014), (.0055, .028), (.002, .042), (0, .048)], 'emi_candle', seg=10)
    if lit and part:
        with p.part(part, (x, y, z + h + .006)): fl()
    elif lit: fl()
@prop('candle')
def _(p):
    """fat pillar candle on a brass saucer; part emi_flame (hide when out, light goes to its pivot)"""
    p.lathe(0, 0, 0, [(0, 0), (.05, 0), (.075, .012), (.078, .02), (.072, .018), (.045, .008), (0, .008)], STEEL, 'brass', 24); p.torus(.088, 0, .014, .016, .003, STEEL, 'brass', 12, 5, axis='y'); cand(p, 0, 0, .008, .033, .15, part='emi_flame')
@prop('candle_n')
def _(p):
    """like candle, with a small N scratched into the wax"""
    REG['candle'][0](p); [p.bar(a, b, .0011, 'mat_pal_matte', 'sand', 4) for a, b in (((-.008, -.0332, .06), (-.008, -.0332, .086)), ((-.008, -.0332, .086), (.008, -.0332, .06)), ((.008, -.0332, .06), (.008, -.0332, .086)))]
@prop('candle_tall')
def _(p): p.lathe(0, 0, 0, [(0, 0), (.08, 0), (.085, .012), (.05, .025), (.018, .05), (.016, .12), (.026, .14), (.016, .16), (.015, .30), (.04, .33), (.042, .34), (0, .34)], STEEL, 'brass', 22); cand(p, 0, 0, .34, .014, .26, part='emi_flame')
@prop('candles_cluster')
def _(p):
    R = random.Random(8)
    for i, (x, y, h) in enumerate(((0, 0, .20), (.09, .03, .13), (-.08, .05, .16), (.03, -.09, .08), (-.07, -.06, .06), (.13, -.07, .10), (-.15, -.01, .09))): cand(p, x, y, 0, .024 + .005 * (i % 3), h, lit=False)
@prop('candle_stand')
def _(p):
    """votive rack: three steps of dead candles"""
    for i in range(3): p.box(0, -.16 + i * .16, .60 + i * .12, .95, .15, .015, STEEL, 'black', r=.004)
    for s in (-1, 1): p.bar((s * .45, -.2, 0), (s * .45, -.2, .6), .012, STEEL, 'black'); p.bar((s * .45, .2, 0), (s * .45, .2, .84), .012, STEEL, 'black'); p.bar((s * .45, -.2, .60), (s * .45, .2, .84), .010, STEEL, 'black')
    for r_ in range(3):
        for c in range(7): x, y, z = -.39 + c * .13, -.16 + r_ * .16, .615 + r_ * .12; p.lathe(x, y, z, [(0, 0), (.026, 0), (.032, .06), (.029, .06), (.024, .006), (0, .006)], 'mat_pal_gloss' if (c + r_) % 3 else 'mat_pal_gloss', ['wine', 'navy', 'amber'][(c * 2 + r_) % 3], 12); p.lathe(x, y, z + .006, [(.022, 0), (.022, .012 + .02 * ((c * 5 + r_) % 3) / 2), (0, .014 + .02 * ((c * 5 + r_) % 3) / 2)], 'mat_pal_matte', 'ivory', 10)
    p.box(0, -.26, .42, .30, .10, .14, STEEL, 'black', r=.008); p.box(0, -.26, .56, .10, .012, .002, 'mat_pal_matte', 'grey', r=0); p.col(0, 0, 0, .95, .5, .9)
def angel(p, covered):
    """stone angel on a plinth, 2.3 m. covered = hands over the eyes; otherwise hands lowered, palms open, and polished glass lenses where the eyes should be"""
    S = 'mat_angel_stone'
    p.box(0, 0, 0, .92, .82, .10, S, r=.015); p.box(0, 0, .10, .78, .68, .34, S, r=.012); p.box(0, 0, .44, .88, .78, .08, S, r=.02, seg=3)
    with p.at(0, 0, .52):
        # robe with folds
        def robe(a, i): z = Z[i]; k = max(0, 1 - z / 1.05); return 1 + (.085 * sin(11 * a + .7 * sin(3 * a)) + .035 * sin(19 * a + 2)) * k ** .7 + (.028 * sin(13 * a + 2.2 * z) if 1.0 < z < 1.3 else 0)
        prof = [(0, 0), (.33, 0), (.335, .03), (.30, .14), (.265, .34), (.235, .56), (.205, .76), (.160, .92), (.140, 1.00), (.150, 1.03), (.160, 1.10), (.174, 1.18), (.186, 1.25), (.176, 1.31), (.120, 1.365), (.066, 1.40), (.050, 1.43), (.050, 1.49), (0, 1.50)]; Z = [z for _, z in prof]
        p.lathe(0, 0, 0, prof, S, seg=66, sq=.78, fn=robe); p.tube([(.146 * cos(t), .146 * .78 * sin(t), 1.0) for t in [k * 2 * pi / 24 for k in range(24)]], .014, S, seg=6, closed=True)
        for s in (-1, 1): p.tube(cr([(s * .03, -.125, .99), (s * .05, -.17, .85), (s * .04, -.18, .72)], 4), [.016] * 8 + [.022], S, seg=6)
        # head, hair, hood
        hd = 6 if covered else -4
        with p.at(0, -.01, 1.46, rx=hd):
            p.meta([(0, .0, .125, .088, .84, 1.0, 1.12), (0, -.022, .070, .060, .84, .98, 1.0), (0, -.050, .038, .030, .95, .8, .8), (.034, -.050, .092, .030, 1, .6, .9), (-.034, -.050, .092, .030, 1, .6, .9)], S, res=.018, tris=900)
            p.tube([(0, -.078, .150), (0, -.090, .125), (0, -.104, .102), (0, -.090, .090)], [.006, .008, .012, .007], S, seg=8); p.tube([(-.020, -.080, .067), (-.008, -.088, .070), (0, -.088, .067), (.008, -.088, .070), (.020, -.080, .067)], [.003, .006, .005, .006, .003], S, seg=6); p.tube([(-.013, -.083, .058), (0, -.089, .055), (.013, -.083, .058)], [.003, .007, .003], S, seg=6)
            for s in (-1, 1): p.tube([(s * .016, -.076, .148), (s * .036, -.074, .153), (s * .056, -.056, .146)], [.004, .007, .004], S, seg=6)
            # hair parted in the middle, then a veil that falls on the shoulders
            for s in (-1, 1): p.tube(cr([(0, -.062, .205), (s * .040, -.062, .185), (s * .070, -.036, .135), (s * .078, -.020, .075), (s * .072, -.018, .01)], 4), [.012, .017, .020, .022, .023, .023, .023, .022, .022, .021, .020, .019, .018, .016, .014, .010, .006], S, seg=8)
            def veil(u, v, k=0): a = rad(-128 + 256 * u); t = v; r = (.108 + .016 * sin(8 * a) * t + .105 * t ** 2.4) * (sin(min(1, t * 2.6 + .02) * pi / 2)) ** .75 - k; z = .245 - .055 * min(1, t * 2.6) ** 2 - .385 * max(0, t - .22) - .02 * t; return (sin(a) * r * .95, cos(a) * r * 1.06 + .006, z - k * (t < .3))
            p.grid(veil, 40, 14, S, metres=(.7, .5)); p.grid(lambda u, v: veil(u, v, .010), 40, 14, S, metres=(.7, .5), flip=True); [p.tube([veil(u, .12 + .88 * j / 10, .005) for j in range(11)], .0075, S, seg=6) for u in (0, 1)]
        with p.at(0, -.01, 1.46, rx=hd):
            if not covered:
                for s in (-1, 1): p.torus(s * .034, -.074, .122, .020, .0045, STEEL, 'gunmetal', 20, 6, axis='y'); p.lathe(s * .034, -.074, .122, [(.019, 0), (.011, .006), (0, .008)], 'mat_pal_gloss', 'black', 16, axis='y'); p.ball(s * .034 + .006, -.082, .129, .0032, 'mat_pal_gloss', 'white', seg=6, rings=4)
        # arms
        for s in (-1, 1):
            if covered: P = [(s * .15, .0, 1.29), (s * .205, -.045, 1.16), (s * .19, -.17, 1.08), (s * .125, -.215, 1.28), (s * .046, -.158, 1.495)]
            else: P = [(s * .15, .0, 1.29), (s * .23, -.01, 1.14), (s * .245, -.06, .96), (s * .27, -.17, .86), (s * .285, -.26, .84)]
            Q = cr(P, 5); n = len(Q); p.ball(Q[0].x * .92, Q[0].y, Q[0].z - .015, .078, S, sc=(.95, .95, 1.05), seg=16, rings=10); p.tube(Q, [.066 - .034 * i / (n - 1) for i in range(n)], S, seg=14)
            sl = Q[7:15] if covered else Q[7:16]; p.tube(sl, [.064 + .003 * sin(i * 1.7) + .0042 * i for i in range(len(sl))], S, seg=16); p.tube(cr([(sl[-1].x * 1.02, sl[-1].y + .01, sl[-1].z - .03), (sl[-1].x * 1.05, sl[-1].y + .03, sl[-1].z - .20), (sl[-3].x * 1.05, sl[-3].y + .05, sl[-3].z - .34)], 4), [.055, .06, .06, .055, .05, .04, .03, .02, .01], S, seg=8)
            h = Q[-1]
            if covered:
                with p.at(h.x, h.y + .004, h.z + .012, rx=-8, ry=-s * 9): p.ball(0, .004, .040, .043, S, sc=(1.0, .46, 1.25), seg=16, rings=10); [p.tube([((k - 1.5) * .0195, .002, .066), ((k - 1.5) * .0205, .006, .106), ((k - 1.5) * .0195, .020, .146 - .009 * abs(k - 1.4)), ((k - 1.5) * .0190, .024, .152 - .009 * abs(k - 1.4))], [.0112, .0108, .0085, .003], S, seg=8) for k in range(4)]; p.tube([(-s * .032, .0, .022), (-s * .050, .004, .055), (-s * .050, .012, .085)], [.012, .0105, .005], S, seg=8)
            else:
                with p.at(h.x, h.y - .03, h.z, rx=-8, rz=s * 10): p.ball(0, -.02, 0, .042, S, sc=(1, 1.15, .42), seg=12, rings=8); [p.tube([((k - 1.5) * .020, -.05, .0), ((k - 1.5) * .023, -.095, .006), ((k - 1.5) * .024, -.135 + .008 * abs(k - 1.4), .022)], [.0105, .010, .006], S, seg=7) for k in range(4)]; p.tube([(-s * .035, -.01, 0), (-s * .062, -.045, .010), (-s * .066, -.072, .020)], [.011, .010, .006], S, seg=7)
        # wings: three rows of feathers
        for s in (-1, 1):
            p.tube(cr([(s * .07, .13, 1.20), (s * .20, .19, 1.42), (s * .36, .22, 1.56), (s * .47, .22, 1.50)], 6), [.045, .045, .044, .043, .042, .041, .04, .038, .036, .034, .032, .030, .028, .026, .024, .022, .02, .018, .014], S, seg=9)
            for row, (n, L, w, off) in enumerate(((9, .92, .052, 0), (8, .58, .050, -.022), (7, .30, .046, -.042))):
                for i in range(n):
                    t = (i + .5) / n; b = cr([(s * .07, .13, 1.20), (s * .20, .19, 1.42), (s * .36, .22, 1.56), (s * .47, .22, 1.50)], 12)[int(t * 36)]; a = 6 + 26 * t; l = L * (.62 + .38 * sin(pi * min(1, .25 + t * .75)))
                    with p.at(b.x, b.y - .0 + off, b.z, ry=-s * a * .9, rx=3): p.lathe(0, 0, -l, [(0, 0), (w * .55, .02), (w * .95, l * .16), (w, l * .5), (w * .75, l * .95), (0, l)], S, seg=8, sq=.20)
    p.col(0, 0, 0, .92, .82, .52); p.col(0, .05, .52, .9, .6, 1.75)
prop('angel', ao_dist=.35)(lambda p: angel(p, True)); prop('angel_open', ao_dist=.35)(lambda p: angel(p, False))
def rock(p, x, y, z, r, m='mat_rock', seed=0, sc=(1, 1, .7)):
    R = random.Random(seed * 77 + 5); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1); pl = [(Vector((R.uniform(-1, 1), R.uniform(-1, 1), R.uniform(-1, 1))).normalized(), R.uniform(.55, .85)) for _ in range(9)]
    for v in bm.verts:
        for n, d in pl:
            k = v.co.dot(n)
            if k > d: v.co -= n * (k - d)
        v.co = Vector((v.co.x * r * sc[0], v.co.y * r * sc[1], v.co.z * r * sc[2]))
    zmin = min(v.co.z for v in bm.verts)
    for v in bm.verts: v.co += Vector((x, y, z - zmin))
    p.bm(bm, m)
def rub(p, n, W, D, H, seed):
    """rocks are dropped one after the other on the heap below, so nothing floats"""
    R = random.Random(seed); E = []
    def top(x, y): return max([0] + [z + h * math.sqrt(max(0, 1 - ((x - a) / rx) ** 2 - ((y - b) / ry) ** 2)) for a, b, rx, ry, z, h in E if ((x - a) / rx) ** 2 + ((y - b) / ry) ** 2 < 1])
    for i in range(n):
        core = i < 3; q = (.22 * i if core else math.sqrt(R.random())); a = R.random() * 6.283; r = H * (.62 - .1 * i) if core else R.uniform(.10, .22) * (1.15 - .5 * q); x, y = q * cos(a) * W / 2, q * sin(a) * D / 2; sc = (1.35, 1.1, .8); z = 0 if core else max(0, top(x, y) - r * .30)
        if z + r > H * 1.15: continue
        rock(p, x, y, z, r, ['mat_rock', 'mat_concrete_block', 'mat_concrete_block'][i % 3], seed * 50 + i, sc); E.append((x, y, r * sc[0] * .85, r * sc[1] * .85, z, r * sc[2] * 1.5))
@prop('rubble_a')
def _(p):
    rub(p, 26, 2.2, 1.4, .75, 1); p.col(0, 0, 0, 1.6, 1.0, .75)
    [p.bar(a, b, .012, 'mat_rust_metal', seg=6) for a, b in (((-.3, 0, .4), (.2, -.5, .95)), ((.4, .1, .3), (.9, .4, .72)))]
@prop('rubble_b')
def _(p):
    rub(p, 13, 1.4, 1.0, .30, 2)
    with p.at(.2, .0, .25, rx=20, ry=-14, rz=30): p.box(0, 0, 0, .9, .5, .10, 'mat_concrete_block', r=.012)
@prop('rubble_small')
def _(p):
    R = random.Random(5)
    for i in range(17): a = R.random() * 6.28; q = .7 * math.sqrt(R.random()); rock(p, q * cos(a), q * sin(a), 0, R.uniform(.02, .07), ['mat_rock', 'mat_concrete_block'][i % 2], 300 + i)
@prop('beam_fallen')
def _(p):
    with p.at(0, 0, .27, ry=-11, rz=6): p.box(0, 0, 0, 2.8, .20, .22, 'mat_wood_dark', r=.015); p.box(-1.38, 0, .03, .08, .15, .14, 'mat_wood_raw', r=.03)
    rock(p, 1.05, .10, 0, .30, seed=91, sc=(1.1, 1, 1.1)); rock(p, .7, -.12, 0, .19, 'mat_concrete_block', 92); p.col(0, 0, 0, 2.7, .3, .6)
@prop('hymn_book')
def _(p): p.box(0, 0, 0, .13, .19, .005, 'mat_pal_matte', 'burgundy', r=.001); p.box(.002, 0, .005, .124, .182, .022, 'mat_pal_matte', 'cream', r=.001); p.box(0, 0, .027, .13, .19, .005, 'mat_pal_matte', 'burgundy', r=.001); p.box(-.063, 0, 0, .006, .19, .032, 'mat_pal_matte', 'burgundy', r=.002); p.box(0, .02, .0322, .014, .07, .0006, 'mat_pal_metal', 'gold', r=0); p.box(0, .034, .0322, .042, .014, .0006, 'mat_pal_metal', 'gold', r=0)
@prop('hymn_books')
def _(p):
    for x, y, z, a in ((0, 0, 0, 10), (.01, .005, .032, -14), (.22, .04, 0, 70)):
        with p.at(x, y, z, rz=a): REG['hymn_book'][0](p)
@prop('lectern')
def _(p):
    p.box(0, 0, 0, .52, .44, .06, 'mat_wood_dark', r=.014); p.box(0, .02, .06, .16, .14, .95, 'mat_wood_dark', r=.02)
    with p.at(0, .0, 1.02, rx=24): p.box(0, 0, 0, .56, .42, .035, 'mat_wood_dark', r=.012); p.box(0, -.20, .035, .52, .02, .03, 'mat_wood_dark', r=.006); [p.box(s * .105, .0, .036, .20, .28, .022, 'mat_pal_matte', 'cream', r=.006) for s in (-1, 1)]; [p.quad(s * .105, 0, .0585, .17, .24, 'newspaper', 'mat_print_paper', 'z') for s in (-1, 1)]
@prop('coins_scatter')
def _(p):
    R = random.Random(3)
    for i in range(34): a = R.random() * 6.28; q = .55 * R.random() ** .7; p.cyl(q * cos(a), q * sin(a), .0004 * i, .0115, .0018, 'mat_pal_metal', R.choice(('copper', 'steel', 'brass')), seg=9, bev=0)
@prop('fur_tuft')
def _(p):
    """tuft of yellow fur with candle wax on it"""
    R = random.Random(9)
    for i in range(46): a = R.random() * 6.28; q = .02 * R.random(); l = R.uniform(.03, .07); p.tube([(q * cos(a), q * sin(a), .002), (q * cos(a) + l * .6 * cos(a), q * sin(a) + l * .6 * sin(a), l * .5), (q * cos(a) + l * cos(a + .4), q * sin(a) + l * sin(a + .4), l * .35)], [.0022, .0016, .0005], 'mat_plush_yellow', seg=3)
    p.ball(.01, -.005, .012, .017, 'mat_pal_plastic', 'ivory', sc=(1.2, 1, .5), seg=10); p.ball(-.015, .01, .02, .010, 'mat_pal_plastic', 'ivory', sc=(1, 1, .7), seg=8)
@prop('flowers_vase')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.05, 0), (.075, .06), (.07, .14), (.035, .20), (.045, .24), (.038, .24), (.028, .20), (0, .19)], 'mat_pal_gloss', 'white', 22); R = random.Random(2)
    for i in range(8):
        a = i * .8; x, y, h = .10 * cos(a) * R.uniform(.5, 1), .10 * sin(a) * R.uniform(.5, 1), .24 + R.uniform(.10, .2); p.tube(cr([(0, 0, .18), (x * .4, y * .4, .26), (x, y, h)], 3), .003, 'mat_pal_matte', 'olive', 5); [p.ball(x + .018 * cos(k * 1.05), y + .018 * sin(k * 1.05), h, .015, 'mat_pal_matte', 'cream', sc=(1, 1, .45), seg=7, rings=4) for k in range(6)]; p.ball(x, y, h + .004, .012, 'mat_pal_matte', 'mustard', seg=8, rings=5)
