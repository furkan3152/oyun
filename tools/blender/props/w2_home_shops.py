"""Second wave, pieces of the shops and the street: carton of the big television, island of boxed vacuums, train table, racing cabinet, charging post, street clock.
Front = -y. Prints: w2_home_small_tex.py. Parts that move are named; how they move stands in `extra`."""
from w2_home_kit import *
CB, TH, THG = 'mat_w2h_carton', 'mat_w2h_things', 'mat_w2h_things_gloss'
MATS['mat_w2h_vacbox'] = M('2C4135', smooth=.42, detail=.6); MATS['mat_w2h_cabinet'] = M('23252B', smooth=.34, normal='T_leather_N.jpg', ns=.35, tile=3.0, detail=.7); MATS['mat_w2h_castgreen'] = M('27423A', .15, .52, normal='T_w2_backdrop_N.jpg' if os.path.exists(os.path.join(TEX, 'T_w2_backdrop_N.jpg')) else None, ns=.4, tile=.8, detail=.9)
MATS['mat_w2h_moss'] = M('666B47', smooth=.12, normal='T_w2_linen_N.jpg', ns=1.0, tile=6.0, detail=.8); MATS['mat_w2h_fir'] = M('34493A', smooth=.12, normal='T_w2_linen_N.jpg', ns=1.0, tile=6.0, detail=.8); MATS['mat_w2h_blackout'] = F('velour', '5C2831', 2.0, True, 1.1); MATS['mat_w2h_gravel'] = T('concrete', '8C8272', smooth=.1, tile=2.0); MATS['mat_w2h_vinyl'] = T('leather', '5A2A31', smooth=.5, tile=2.0)

@prop('tv_carton', recenter=False)
def _(p):
    """carton of a big-screen set, open at the bottom, so it can be worn: whoever sits in it looks out of the hand hole at 80 cm. Flaps on top (parts `flap_front`, `flap_back`), foam in the corners, two cut straps"""
    W, D, H = 1.5, .85, 1.23; t = .010; e = .004; r = random.Random(3)
    def side(w, reg, n):
        o = soft([(-w / 2, 0), (w / 2, 0), (w / 2, H), (-w / 2, H)], .004, 1); panel(p, o, [slot(q, .80, .125, .046) for q in n], t, TH if reg else CB, CB, CB, reg, (-w / 2, 0, w / 2, H) if reg else None)
    for a, w, d, reg, n in ((0, W, D, 'w2c_front', (0,)), (180, W, D, 'w2c_front', (0,)), (90, D, W, 'w2c_side', (0,)), (-90, D, W, 'w2c_side', (0,))):
        with p.at(rz=a):
            with p.at(0, -d / 2, 0): side(w, reg, n)
    for sx in (-1, 1):
        for sy in (-1, 1):
            with p.at(sx * (W / 2 + .001), sy * (D / 2 + .001), 0): bx(p, -sx * .024, 0, .02, .052, .003, H - .05, MT, 'bone', r=0); bx(p, 0, -sy * .024, .02, .003, .052, H - .05, MT, 'bone', r=0)
        p.box(sx * (W / 2 - .075), 0, H - .20, .125, D - .03, .17, 'mat_w2h_foam', r=.012, seg=1); p.box(sx * (W / 2 - .055), .22, .012, .085, D * .42, .12, 'mat_w2h_foam', r=.012, seg=1)
    for x in (-.42, .47):   # straps, cut on top
        for s in (-1, 1): bx(p, x, s * (D / 2 + .002), .0, .014, .0016, H, PL, 'bone', r=0); p.tube(cr([(x, s * (D / 2 + .001), H - .01), (x + .01, s * (D / 2 - .01), H + .05), (x + .03 * s, s * (D / 2 - .07), H + .075), (x + .05 * s, s * (D / 2 - .16), H + .03)], 4), .007, PL, 'bone', 4, sx=.12)
    [bx(p, sx * (W / 2 - .20), 0, H - .006, .39, D - .03, .005, CB, r=0) for sx in (-1, 1)]
    for n, s, a in (('flap_front', -1, 7), ('flap_back', 1, 2.5)):
        with p.part(n, pivot=(0, s * D / 2, H)):
            with p.at(0, s * D / 2, H + .001, rx=a): bx(p, 0, -s * (D / 4 - .002), 0, W - .004, D / 2 - .006, e, CB, r=0); bx(p, 0, -s * (D / 2 - .030), e, .9 if s < 0 else 1.46, .046, .0008, 'mat_plastic_clear', r=0)
    p.extra.update(opens='flap_front, flap_back about x', eye_holes='hand holes 125 x 46 mm at .80 m in all four sides', open_bottom=True)
    [p.col(0, s * (D / 2 - .01), 0, W, .02, H) for s in (-1, 1)]; [p.col(s * (W / 2 - .01), 0, 0, .02, D, H) for s in (-1, 1)]; p.col(0, 0, H - .01, W, D, .02)

def vacbox(p, x, y, z, rz=0, up=None, lie=True, r=None):
    """box of the robot vacuum .42 x .42 x .14: lying (edges printed) or standing with its picture to the front"""
    s, t = .42, .14
    with p.at(x, y, z, rz=rz):
        if lie:
            p.box(0, 0, 0, s, s, t, 'mat_w2h_vacbox', r=.004, seg=1); [p.quad(0 if a in ('-y', 'y') else q * (s / 2 + .0006), q * (s / 2 + .0006) if a in ('-y', 'y') else 0, t / 2, s - .008, t - .006, 'w2c_vacside', THG, a) for a, q in (('-y', -1), ('y', 1), ('x', 1), ('-x', -1))]
            if up is not None:
                with p.at(rz=up): p.quad(0, 0, t + .0006, s - .008, s - .008, 'w2c_vac', THG, 'z')
        else: p.box(0, 0, 0, s, t, s, 'mat_w2h_vacbox', r=.004, seg=1); p.quad(0, -t / 2 - .0006, s / 2, s - .008, s - .008, 'w2c_vac', THG); p.quad(0, t / 2 + .0006, s / 2, s - .008, s - .008, 'w2c_vac', THG, 'y'); [p.quad(q * (s / 2 + .0006), 0, s / 2, t - .006, s - .008, 'w2c_vacside', THG, 'x' if q > 0 else '-x', crop=(.0, .0, .33, 1)) for q in (-1, 1)]
@prop('vac_island')
def _(p):
    """low island of boxed robot vacuums: three layers lying, a row of pictures on top, one box short; its place is taken by the one that was unpacked. Crouched behind it one is just covered"""
    r = random.Random(12); W, D = 1.96, 1.06; p.box(0, 0, .0, W - .10, D - .10, .07, MT, 'black', r=.004, seg=1); p.box(0, 0, .055, W, D, .045, 'mat_w2h_walnut', r=.006, seg=2, grain=0); z = .10
    for k in range(3):
        for i in range(4):
            for j in range(2): vacbox(p, (i - 1.5) * .455 + r.uniform(-.008, .008), (j - .5) * .455 + r.uniform(-.008, .008), z + k * .141, r.uniform(-1.6, 1.6), up=0 if k == 2 else None) if (k, i, j) != (2, 3, 0) else None
    z += .423
    for i in range(4):
        if i != 2: vacbox(p, (i - 1.5) * .448 - .01, -.10 if i < 3 else .12, z, r.uniform(-3, 3), lie=False)
        if i != 1: vacbox(p, (i - 1.5) * .448 + .012, .265, z, r.uniform(-3, 3) if i != 0 else 7, lie=False)
    with p.at(.215, -.18, z, rz=-14): p.lathe(0, 0, .006, [(0, 0), (.15, 0), (.165, .01), (.17, .03), (.17, .05), (.163, .062), (.15, .066), (0, .068)], GL, 'bone', 32); p.lathe(0, 0, .072, [(.148, 0), (.149, .004), (.12, .006), (0, .006)], GL, 'charcoal', 32); p.lathe(0, .03, .077, [(0, 0), (.045, 0), (.045, .018), (.04, .024), (0, .024)], PL, 'charcoal', 18); p.lathe(0, 0, .010, [(.168, 0), (.178, .004), (.18, .02), (.178, .036), (.168, .04)], MT, 'charcoal', 20, a0=180, a1=360)
    p.tube(cr([(.30, -.30, z + .012), (.40, -.36, z + .008), (.50, -.30, z + .006), (.56, -.40, z - .02), (.54, -.47, z - .12)], 5), .003, PL, 'black', 5)
    with p.at(-.66, -D / 2 + .035, .10, rx=-9): p.box(0, 0, 0, .345, .006, .240, 'mat_plastic_clear', r=.002, seg=1); p.quad(0, -.0036, .122, .334, .232, 'w2c_vacsign', TH)
    p.col(0, 0, 0, W, D, .52); p.col(0, .13, .52, W - .14, .56, .42)

@prop('train_table', recenter=False, ao_dist=.16)
def _(p):
    """table for trains, 62 cm to the rail head in the middle: two loops share one straight through the centre. Room for one lying underneath; the feed hangs loose on one leg. On the platform six little people wait, all facing the same way"""
    W, D, zt = 1.80, 1.15, .604; m = 'mat_w2h_beech'; r = random.Random(6)
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (W / 2 - .05), sy * (D / 2 - .05), 0, .072, .072, zt - .02, m, r=.008, seg=2, grain=2)
        p.box(sx * (W / 2 - .012), 0, zt - .105, .024, D - .02, .145, m, r=.007, seg=2, grain=1); bx(p, sx * (W / 2 - .05), 0, .10, .022, D - .17, .05, m, grain=1)
    [p.box(0, sy * (D / 2 - .012), zt - .105, W, .024, .145, m, r=.007, seg=2, grain=0) for sy in (-1, 1)]; bx(p, 0, .43, .10, W - .12, .022, .05, m, grain=0); bx(p, 0, 0, zt - .018, W - .04, D - .04, .016, m, r=0, grain=0); p.quad(0, 0, zt - .001, W - .048, D - .048, 'w2c_table', TH, 'z', sub=(24, 15))
    X, Y, R_ = .76, .44, .22; g = .033
    def arc(cx, cy, a0, a1, n=8): return [(cx + R_ * cos(rad(a0 + (a1 - a0) * i / n)), cy + R_ * sin(rad(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]
    def line(a, b, n): return [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(1, n)]
    outer = arc(X - R_, Y - R_, 0, 90) + line((X - R_, Y), (-X + R_, Y), 8) + arc(-X + R_, Y - R_, 90, 180) + line((-X, Y - R_), (-X, -Y + R_), 3) + arc(-X + R_, -Y + R_, 180, 270) + line((-X + R_, -Y), (X - R_, -Y), 8) + arc(X - R_, -Y + R_, 270, 360) + line((X, -Y + R_), (X, Y - R_), 3)
    mid = arc(-X + R_, -R_, 180, 90) + line((-X + R_, 0), (X - R_, 0), 8) + arc(X - R_, R_, 270, 360)
    def track(P, closed):
        n = len(P); T_ = []
        for i in range(n): a = Vector(P[(i - 1) % n] if closed or i else P[i]); b = Vector(P[(i + 1) % n] if closed or i < n - 1 else P[i]); d = (b - a).normalized(); T_.append(Vector((-d.y, d.x)))
        def rib(o0, o1, z, mt, c=None):
            vs = [(q[0] + t.x * o, q[1] + t.y * o, z) for q, t in zip(P, T_) for o in (o0, o1)]; k = n if closed else n - 1; p.add(vs, [(2 * i, 2 * ((i + 1) % n), 2 * ((i + 1) % n) + 1, 2 * i + 1) for i in range(k)], mt, c)
        rib(-.052, .052, zt + .0035, 'mat_w2h_gravel'); [p.tube([(q[0] + t.x * s * g, q[1] + t.y * s * g, zt + .0122) for q, t in zip(P, T_)], .0045, STEEL, 'steel', 4, closed=closed, sx=.55) for s in (-1, 1)]
        L = [0]; k = n if closed else n - 1
        for i in range(k): L.append(L[-1] + (Vector(P[(i + 1) % n]) - Vector(P[i])).length)
        m_ = int(L[-1] / .052)
        for j in range(m_):
            s = (j + .5) * L[-1] / m_; i = next(i for i in range(k) if L[i + 1] >= s); f = (s - L[i]) / (L[i + 1] - L[i]); q = Vector(P[i]).lerp(Vector(P[(i + 1) % n]), f); t = T_[i].lerp(T_[(i + 1) % n], f)
            with p.at(q.x, q.y, zt + .003, rz=math.degrees(math.atan2(t.y, t.x))): bx(p, 0, 0, 0, .092, .017, .006, 'mat_wood_dark', r=0, grain=0)
    track(outer, True); track(mid, False)
    for x, y in ((-.335, -.44), (.03, .44), (.03, .0), (-.335, .0)): [bx(p, x, y + q, zt + .004, .075, .026, .0095, 'mat_w2h_oak', r=.001, grain=0) for q in ((0, -.062, .062) if y else ())]
    def house(x, y, rz, w, d, h, c, roof, ch=True):
        with p.at(x, y, zt, rz=rz):
            p.box(0, 0, 0, w, d, h, MT, c, r=.003, seg=1); p.prism(0, 0, h, [(-d / 2 - .010, 0), (d / 2 + .010, 0), (0, d * .55)], w + .016, MT, roof, r=.002, seg=1, axis='x'); bx(p, w * .18, -d / 2 - .001, 0, .016, .003, .034, MT, 'soil', r=0); [bx(p, q, -d / 2 - .001, h * .5, .016, .003, .018, MT, 'black', r=0) for q in (-w * .28, 0)]; bx(p, w * .3, d * .12, h + d * .2, .014, .014, .05, MT, 'rust', r=0) if ch else None
    house(-.50, .20, 8, .12, .085, .075, 'cream', 'burgundy'); house(-.26, .24, -14, .10, .08, .06, 'stone', 'charcoal'); house(.22, .13, 4, .09, .075, .085, 'sand', 'brown'); house(.62, -.22, 92, .13, .08, .07, 'bone', 'darkgreen'); house(-.55, -.23, 0, .10, .10, .06, 'tan', 'charcoal', False)
    bx(p, .12, -.352, zt, .46, .070, .016, 'mat_w2h_gravel', r=.002); [p.bar((.12 + q, -.325, zt + .016), (.12 + q, -.325, zt + .085), .003, MT, 'charcoal', 5) for q in (-.15, 0, .15)]; p.prism(.12, -.335, zt + .083, [(-.045, 0), (.035, .012), (.035, .017), (-.045, .005)], .40, MT, 'burgundy', r=0, axis='x')   # platform
    for i, c in enumerate(('navy', 'olive', 'cream', 'burgundy', 'charcoal', 'tan')): x = -.05 + i * .062 + r.uniform(-.008, .008); p.lathe(x, -.374 + r.uniform(-.004, .004), zt + .016, [(0, 0), (.0085, 0), (.0095, .003), (.006, .024), (.0045, .027), (0, .028)], MT, c, 8); p.ball(x, -.374, zt + .049, .0068, MT, 'peach', seg=8, rings=6)
    for i in range(15):
        x, y = [(-.70, .50), (-.62, .30), (-.16, .10), (-.05, .30), (.10, .27), (.68, .26), (.70, .08), (.28, .28), (.42, -.12), (.25, -.17), (-.10, -.12), (-.20, -.30), (-.66, -.08), (.80, -.50), (-.82, -.49)][i]; h = r.uniform(.07, .13); p.cyl(x, y, zt, .004, h * .4, MT, 'brown', seg=5, bev=0)
        if i % 3: p.lathe(x, y, zt + h * .22, [(0, 0), (h * .30, .004), (h * .20, h * .30), (h * .24, h * .31), (h * .12, h * .60), (h * .15, h * .61), (0, h)], ('mat_w2h_fir', 'mat_w2h_moss')[i % 2], None, 8)
        else: p.ball(x, y, zt + h * .62, h * .30, 'mat_w2h_moss', None, sc=(1, 1, 1.15), seg=8, rings=6)
    with p.at(-.27, .44, zt):   # tunnel
        N = 9; q = lambda u, v: ((u - .5) * .30, -(.095 + .035 * nz((u * 4, v * 3, 0), 1.3)) * cos(pi * v), .115 * sin(pi * v) ** .75 * (1 + .16 * nz((u * 4, v * 3, 2), 1.4))); p.grid(q, 10, N, 'mat_w2h_moss'); p.grid(lambda u, v: Vector(q(u, v)) * .92, 10, N, MT, 'black', flip=True)
        for s in (-1, 1): arch = [(-.095, 0), (-.05, 0), (-.05, .055), (-.035, .078), (0, .086), (.035, .078), (.05, .055), (.05, 0), (.095, 0), (.088, .06), (.055, .10), (0, .116), (-.055, .10), (-.088, .06)]; p.prism(s * .15, 0, 0, arch, .012, MT, 'stone', r=0, axis='x')
    with p.at(.62, -D / 2 - .001, zt - .058): p.box(0, -.004, -.03, .11, .014, .060, PL, 'charcoal', r=.004, seg=1); p.cyl(-.022, -.011, 0, .014, .016, PL, 'black', seg=14, axis='-y'); bx(p, -.022, -.0285, .0, .003, .002, .012, MT, 'cream', r=0)
    with p.part('emi_led', pivot=(.652, -D / 2 - .012, zt - .058)): p.cyl(.652, -D / 2 - .011, zt - .058, .0035, .003, 'emi_warm', seg=8, axis='-y', bev=0)
    p.quad(-.02, -D / 2 - .0006, zt - .036, .26, .0728, 'w2c_turn', 'mat_w2h_things_gloss'); p.box(-.55, .30, zt - .115, .20, .13, .095, PL, 'charcoal', r=.008, seg=1)
    p.tube(cr([(-.55, .36, zt - .07), (-.70, .42, zt - .16), (-.80, .47, .32), (-.80, .48, .14), (-.78, .50, .012), (-.60, .54, .006)], 5), .0035, PL, 'black', 5) ; p.tube(cr([(-.45, .30, zt - .09), (-.1, .1, zt - .15), (.4, -.3, zt - .10), (.62, -.52, zt - .06)], 5), .0025, PL, 'brown', 4); [p.ball(x, y, zt - .020, .009, MT, c, sc=(1.2, 1, .5), seg=7, rings=5) for x, y, c in ((.30, -.10, 'lilac'), (.36, -.06, 'bone'))]
    p.extra.update(rail_top=.62, gauge=.066, track=dict(outer=[X, Y, R_], middle_y=0.0, note='rounded rectangle half sizes x, y and corner radius in metres; the middle straight runs along x from -.54 to .54 and swings into the front loop at the left, into the back loop at the right'), clear_below=.49)
    [p.col(sx * (W / 2 - .05), sy * (D / 2 - .05), 0, .08, .08, .5) for sx in (-1, 1) for sy in (-1, 1)]; p.col(0, 0, .495, W, D, .125)

@prop('sim_cabinet', recenter=False, ao_dist=.45)
def _(p):
    """sit-in racing cabinet, entered from behind over a low seat; part `curtain` closes it, a hand's breadth open at the right. Small window in each side at the height of the eyes. Lit: `emi_marquee`, `screen_1`, `emi_coin`"""
    W, D, H = 1.05, 1.75, 1.95; K = 'mat_w2h_cabinet'; t = .028; X = W / 2
    S = soft([(-.84, .07), (.86, .07), (.86, 1.46), (.64, H), (-.80, H), (-.86, H - .05), (-.86, 1.71), (-.60, 1.50), (-.56, .74), (-.84, .50)], [.03, .03, .10, .09, .03, .03, .03, .12, .14, .05], 5); win = slot(-.21, 1.17, .30, .11, 6)
    for s in (-1, 1):
        with p.at(s * X, 0, 0, rz=90 * s):   # local x runs along y on the right side, against it on the left
            q = [(u * s, v) for u, v in S]; h = [(u * s, v) for u, v in win]; panel(p, q, [h], t, TH, K, PL, 'w2c_simside', (-.875, .0, .875, H), ecol='charcoal')
        P = [(s * (X - t / 2), u, v) for u, v in S]; p.tube(P, .0075, PL, 'burgundy', 5, closed=True, sx=1.0); p.tube([(s * (X - t / 2), u, v) for u, v in win], .010, PL, 'black', 5, closed=True)
    I = W - 2 * t; bx(p, 0, .01, .055, I, 1.66, .045, K); bx(p, 0, .02, 0, W - .10, D - .24, .06, MT, 'black'); [p.cyl(sx * (X - .10), sy * .72, 0, .022, .06, STEEL, 'grey', seg=8) for sx in (-1, 1) for sy in (-1, 1)]; bx(p, 0, -.20, .100, I, 1.20, .004, MT, 'charcoal', r=0)
    bx(p, 0, -.05, H - .035, I, 1.46, .022, K); [bx(p, 0, -.42 + i * .09, H - .0115, .5, .02, .002, MT, 'black', r=0) for i in range(5)]
    with p.at(0, .855, .10): bx(p, 0, 0, 0, I, .02, 1.36, K)
    p.prism(0, 0, 0, [(.86, 1.44), (.845, 1.44), (.63, H - .02), (.645, H - .02)], I, K, r=0, axis='x'); bx(p, 0, -.836, .10, I, .02, .36, K); bx(p, 0, -.80, .44, I, .09, .022, MT, 'black', r=.006); [p.cyl(.30 - .6 * i, .866, .50, .05, .004, MT, 'black', seg=16, axis='y') for i in range(2)]
    # marquee over the entry
    p.box(0, -.795, H - .235, I, .11, .222, K, r=.006, seg=1); w, h = .93, .93 * 88 / 400
    with p.part('emi_marquee', pivot=(0, -.852, H - .125)): p.quad(0, -.8515, H - .124, w, h, 'w2e_marquee', 'emi_w2h')
    [bx(p, 0, -.853, H - .124 + s * (h / 2 + .004), w + .02, .008, .012, STEEL, 'grey', r=.002) for s in (-1, 1)]; [bx(p, s * (w / 2 + .006), -.853, H - .124 - h / 2 - .008, .012, .008, h + .016, STEEL, 'grey', r=.002) for s in (-1, 1)]
    # screen, dash
    bx(p, 0, .60, .10, I, .34, .62, K); p.prism(0, 0, 0, [(.42, .66), (.44, .76), (.62, .92), (.78, .92), (.78, .60), (.50, .60)], I, K, r=.006, seg=1, axis='x'); sw, sh = .62, .62 * 236 / 320
    with p.at(0, .60, .955, rx=-9):
        [p.box(s * (sw / 2 + (I - sw) / 4 + .004), .02, -.04, (I - sw) / 2 - .008, .09, sh + .16, K, r=.012, seg=1) for s in (-1, 1)]; bx(p, 0, .02, -.05, sw + .02, .09, .05, K); bx(p, 0, .02, sh, sw + .02, .09, .12, K); [bx(p, s * (sw / 2 + .004), .035, 0, .012, .06, sh, MT, 'black', r=0) for s in (-1, 1)]
        with p.part('screen_1', pivot=(0, .045, sh / 2)): p.grid(lambda u, v: ((u - .5) * sw, .046 - .016 * (1 - (2 * u - 1) ** 2) * (1 - .5 * (2 * v - 1) ** 2), v * sh), 8, 6, 'emi_w2h', region='w2e_sim')
        [p.cyl(q, -.024, sh + .055, .034, .006, MT, 'black', seg=14, axis='-y', bev=.001) for q in (-.33, .33)]
    with p.at(0, .505, .832, rx=-48.5): p.quad(0, -.012, .012, .42, .155, 'w2c_dash', THG)
    with p.at(0, .335, .795, rx=-32):   # wheel
        p.torus(0, 0, 0, .158, .0145, 'mat_leather_black', None, 30, 8, axis='y'); p.cyl(0, .012, 0, .036, .03, PL, 'charcoal', seg=18, axis='-y'); [p.bar((.03 * cos(rad(a)), 0, .03 * sin(rad(a))), (.150 * cos(rad(a)), 0, .150 * sin(rad(a))), .009, STEEL, 'grey', 6, sx=.45) for a in (0, 180, 270)]; p.bar((0, .02, 0), (0, .16, 0), .024, PL, 'black', 10); p.cyl(0, -.018, 0, .016, .004, GL, 'burgundy', seg=12, axis='-y', bev=.001)
    p.tube(cr([(.335, .20, .10), (.335, .20, .34), (.33, .19, .50), (.325, .17, .60)], 3), .011, STEEL, 'grey', 7); p.ball(.325, .168, .618, .027, GL, 'black', seg=12, rings=8); p.lathe(.335, .20, .10, [(.075, 0), (.06, .03), (.03, .11), (.016, .15)], 'mat_leather_black', None, 10)
    for x, h_ in ((-.09, .13), (.09, .17)):
        with p.at(x, .405, .15, rx=-28): bx(p, 0, 0, 0, .075, .014, h_, STEEL, 'grey', r=.003); [bx(p, 0, -.0085, .02 + i * .03, .066, .004, .010, MT, 'black', r=0) for i in range(4)]
    # coin door on the right of the dash block
    bx(p, .30, .4265, .30, .20, .008, .24, STEEL, 'grey', r=.003); [bx(p, .26 + i * .08, .4215, .42, .044, .006, .07, STEEL, 'steel', r=.002) for i in range(2)]; [bx(p, .26 + i * .08, .4180, .445, .004, .003, .028, MT, 'black', r=0) for i in range(2)]; bx(p, .30, .4215, .325, .10, .006, .05, MT, 'black', r=.002)
    with p.part('emi_coin', pivot=(.30, .419, .47)): [bx(p, .26 + i * .08, .4182, .478, .022, .003, .009, 'emi_warm', r=0) for i in range(2)]
    p.quad(-.28, .4295, .43, .22, .143, 'w2c_howto', TH)
    # seat on its rails; its back is low, one steps over it
    [bx(p, s * .15, -.20, .104, .03, .80, .03, STEEL, 'grey', r=.003) for s in (-1, 1)]; p.box(0, -.20, .134, .40, .44, .12, PL, 'charcoal', r=.02, seg=2)
    puff(p, 0, -.18, .25, .47, .47, .11, 'mat_w2h_vinyl', r=.045, crown=.012, n=5, dent=(0, .02, .022, .17), pipe=.004, seed=3); [puff(p, s * .235, -.17, .27, .085, .44, .16, 'mat_w2h_vinyl', r=.035, n=3, crown=.01, pipe=.0035, seed=s + 5) for s in (-1, 1)]
    with p.at(0, -.445, .30, rx=13): puff(p, 0, 0, 0, .50, .11, .52, 'mat_w2h_vinyl', r=.045, n=5, crown=.02, pipe=.004, seed=9, bulge=.012); p.box(0, -.062, .03, .44, .02, .44, PL, 'charcoal', r=.008, seg=1); [p.cyl(s * .15, .053, .43, .036, .006, MT, 'black', seg=16, axis='y', bev=.001) for s in (-1, 1)]; [p.cyl(s * .15 + .018 * cos(q), .0595, .43 + .018 * sin(q), .005, .001, STEEL, 'grey', seg=6, axis='y', bev=0) for s in (-1, 1) for q in (0, 1.57, 3.14, 4.71)]
    # curtain
    zc, yc = 1.700, -.735; p.bar((-X + t, yc, zc), (X - t, yc, zc), .009, STEEL, 'steel', 8); x0, w = -X + t + .012, .83; wv = lambda u, z: yc + (.017 + .012 * (1.7 - z)) * sin(u * 2 * pi * 8 + .9 * sin(u * 8)) + .016 * (1.7 - z) * nz((u * 4, z, 0), 1.2)
    with p.part('curtain', pivot=(x0, yc, zc)): p.grid(lambda u, v: (x0 + w * u + .012 * (1 - v) * sin(u * 5), wv(u, .30 + 1.375 * v), .30 + 1.375 * v), 64, 7, 'mat_w2h_blackout', metres=(1.5, 1.38)); p.grid(lambda u, v: (x0 + w * u + .012 * sin(u * 5), wv(u, .30 + .03 * v) - .002, .30 + .03 * v), 64, 1, MT, 'burgundy'); [p.torus(x0 + w * (i + .5) / 9, yc, zc - .006, .017, .002, STEEL, 'steel', 10, 4, axis='x') for i in range(9)]
    p.tube(cr([(-.36, .86, .16), (-.36, .92, .05), (-.40, .93, .012), (-.52, .90, .006)], 4), .005, PL, 'black', 5)
    p.extra.update(screens=['screen_1'], curtain_open='scale `curtain` along x to .22 at its pivot', slits='gap of 14 cm at the right of the curtain; windows .30 x .11 m at 1.17 m in both sides')
    [p.col(s * (X - t / 2), .0, 0, t, D - .02, H) for s in (-1, 1)]; p.col(0, .60, 0, W, .52, H); p.col(0, 0, H - .04, W, D, .04); p.col(0, -.20, 0, .50, .56, .40); p.col(0, -.46, .3, .50, .12, .50); p.col(0, -.835, 0, W, .03, .46)

@prop('charge_post')
def _(p):
    """post beside the bench where telephones are fed: four leads, one of them torn off. Its small lamp says whether the circuit is on"""
    p.lathe(0, 0, 0, [(0, 0), (.118, 0), (.120, .004), (.118, .010), (.070, .016), (0, .016)], 'mat_steel_dark', seg=28); [p.cyl(.095 * cos(q), .095 * sin(q), .012, .007, .006, STEEL, 'steel', seg=6) for q in (.78, 2.36, 3.93, 5.5)]
    p.box(0, 0, .012, .105, .075, .80, 'mat_w2h_castgreen', r=.014, seg=2); p.box(0, 0, .80, .150, .095, .335, 'mat_w2h_castgreen', r=.016, seg=2); [p.box(0, 0, z, .158, .103, .010, STEEL, 'brass', r=.003, seg=1) for z in (.796, 1.130)]; p.prism(0, 0, 1.139, [(-.045, 0), (.045, 0), (.030, .011), (-.030, .011)], .14, 'mat_w2h_castgreen', r=.003, axis='x')
    [p.quad(0, s * .0482, .972, .118, .272, 'w2c_charge', THG, '-y' if s < 0 else 'y') for s in (-1, 1)]; p.box(0, -.082, .735, .150, .095, .012, STEEL, 'grey', r=.004, seg=1); bx(p, 0, -.128, .742, .150, .006, .014, STEEL, 'grey', r=.002); r = random.Random(5)
    for i, x in enumerate((-.051, -.017, .017, .051)):
        p.cyl(x, -.0375, .70, .010, .006, PL, 'black', seg=10, axis='-y', bev=.001); q = [(.10, .52), (-.02, .44), (.03, .50), (0, .60)][i]
        if i == 3: p.tube(cr([(x, -.042, .70), (x + .004, -.062, .69), (x + .010, -.066, .655), (x + .006, -.060, .635)], 4), .0028, PL, 'black', 5); [p.bar((x + .006, -.060, .635), (x + .006 + d, -.061, .623), .0007, STEEL, c, 3) for d, c in ((-.004, 'copper'), (.0, 'copper'), (.004, 'steel'))]; continue
        P = cr([(x, -.042, .70), (x * 1.1, -.075, .69), (x * 1.3 + .01, -.088, q[1] + .10), (x * 1.5 + .02 * (i - 1), -.080, q[1]), (x * 1.9, -.070, q[1] + .05), (x * 1.7, -.066, q[1] + .13)], 5); p.tube(P, .0028, PL, ('bone', 'black', 'bone')[i], 5)
        with p.at(*P[-1], ry=12 * (i - 1)): p.box(0, 0, -.004, .012, .007, .026, PL, ('bone', 'black', 'bone')[i], r=.002, seg=1); bx(p, 0, 0, .022, .008, .0028, .008, STEEL, 'steel', r=0)
    with p.part('emi_led', pivot=(.056, -.049, 1.112)): p.cyl(.056, -.0478, 1.112, .0042, .003, 'emi_green', seg=10, axis='-y', bev=0)

@prop('street_clock', recenter=False, ao_dist=.35)
def _(p):
    """the clock of the ground street: four lit dials (parts `emi_dial_1..4`) in a bottle green case with brass, hung on a long tube (part `rod`) from the ridge of the glass roof. Hands `hand_hour_1..4`, `hand_minute_1..4` stand turned with their dial and spin about their own front axis"""
    p.__class__ = Turned; p.turn = {}; p.body = (.957, .957, 1.0); CG = 'mat_w2h_castgreen'; zc = .50; Rd = .315
    def oct_(a, c): return [(a - c, -a), (a, -a + c), (a, a - c), (a - c, a), (-a + c, a), (-a, a - c), (-a, -a + c), (-a + c, -a)]
    def tier(prof, mat, col=None):
        """stack of eight-sided rings (half width, cut corner, height), sharp steps"""
        for (a, c, z0), (b, d, z1) in zip(prof, prof[1:]): A, B = oct_(a, c), oct_(b, d); [p.add([(*A[i], z0), (*A[(i + 1) % 8], z0), (*B[(i + 1) % 8], z1), (*B[i], z1)], [(0, 1, 2, 3)], mat, col) for i in range(8)]
    tier([(.02, .008, .085), (.14, .05, .088), (.17, .06, .105), (.26, .09, .118), (.345, .11, .128), (.36, .115, .140), (.36, .115, .155), (.350, .11, .160), (.350, .11, .840), (.365, .115, .846), (.372, .118, .862)], CG); tier([(.372, .118, .862), (.455, .14, .872), (.475, .145, .880), (.475, .145, .898), (.455, .14, .904)], CG); tier([(.455, .14, .904), (.30, .09, .935), (.13, .045, .962), (.075, .03, .972), (.075, .03, .985), (0.02, .008, .990)], CG)
    tier([(.3625, .1155, .1385), (.3655, .1165, .1445), (.3655, .1165, .1505), (.3625, .1155, .1565)], STEEL, 'brass'); tier([(.4755, .1452, .884), (.4785, .146, .8865), (.4785, .146, .8915), (.4755, .1452, .894)], STEEL, 'brass')
    p.lathe(0, 0, 0, [(0, 0), (.016, .004), (.022, .016), (.016, .030), (.010, .036), (.016, .042), (.050, .060), (.068, .078), (.070, .090), (0, .092)], STEEL, 'brass', 20)
    for k, a in enumerate((0, 90, 180, 270)):
        with p.at(rz=a):
            Rg = [(Rd + .040, -.349), (Rd + .038, -.372), (Rd + .028, -.384), (Rd + .018, -.386), (Rd + .012, -.396), (Rd + .003, -.397), (Rd - .002, -.390), (Rd - .003, -.362)]; n = 48
            for j in range(len(Rg) - 1):
                (r0, y0), (r1, y1) = Rg[j], Rg[j + 1]; vs = [(r_ * cos(2 * pi * i / n), y_, zc + r_ * sin(2 * pi * i / n)) for r_, y_ in ((r0, y0), (r1, y1)) for i in range(n)]; p.add(vs, [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], STEEL if 3 <= j <= 5 else CG, 'brass' if 3 <= j <= 5 else None)
            u0, v0, u1, v1 = EMI['w2e_dial'][:4]
            with p.part(f'emi_dial_{k + 1}', pivot=(0, -.364, zc)): vs = [(0, -.364, zc)] + [(Rd * cos(2 * pi * i / n), -.364, zc + Rd * sin(2 * pi * i / n)) for i in range(n)]; p.add(vs, [(0, 1 + i, 1 + (i + 1) % n) for i in range(n)], 'emi_w2h_dial', uv=[(u0 + (u1 - u0) * (.5 + v[0] / Rd * .5), v0 + (v1 - v0) * (.5 + (v[2] - zc) / Rd * .5)) for v in vs])
            for nme, L, wd, y in ((f'hand_hour_{k + 1}', .190, .016, -.371), (f'hand_minute_{k + 1}', .272, .0105, -.377)):
                p.turn[nme] = a
                with p.part(nme, pivot=(0, y, zc)): p.prism(0, y, zc, [(-wd * .55, -.055), (wd * .55, -.055), (wd * .5, 0), (wd, L * .62), (wd * .30, L), (-wd * .30, L), (-wd, L * .62), (-wd * .5, 0)], .003, MT, 'black', r=0); p.cyl(0, y + .0015, zc, .017 if 'hour' in nme else .012, .005, MT, 'black', seg=12, axis='-y', bev=.001)
            p.add([(Rd * cos(2 * pi * i / 24), -.3885, zc + Rd * sin(2 * pi * i / 24)) for i in range(24)], [tuple(range(24))], 'mat_pane')
    top = 8.44
    with p.part('rod', pivot=(0, 0, .985)): p.cyl(0, 0, .975, .019, top - .975, 'mat_steel_dark', seg=10, bev=0); p.lathe(0, 0, .972, [(.048, 0), (.048, .010), (.030, .030), (.026, .085), (.020, .092)], STEEL, 'brass', 18); [p.cyl(0, 0, z, .025, .06, STEEL, 'grey', seg=10, bev=.003) for z in (3.40, 5.90)]; p.box(0, 0, top - .16, .07, .20, .09, 'mat_steel_dark', r=.008, seg=1); p.tube([(0, .095 * cos(rad(q)), top - .02 + .095 * sin(rad(q))) for q in range(-30, 211, 20)], .012, 'mat_steel_dark', None, 6)
    with p.part('rod'): p.tube(cr([(.024, .02, .985), (.026, .022, 1.6), (.024, .02, 4.2), (.026, .02, top - .12)], 3), .005, PL, 'black', 5)
    p.extra.update(hangs=True, rod_top=top, rod='part `rod` ends at the ridge beam of the glass roof (y = 12.72 for a clock standing at y = 4.3); switch it off where something else carries the clock', hands='hand_hour_N / hand_minute_N at 12:00, turn about their local front axis')
    p.col(0, 0, 0, .95, .95, 1.0)
