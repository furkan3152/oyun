"""Level P: a car park under the mall where one car has stood since 14 June 1996. Washed, waxed, on flat tyres, facing a ramp that is a wall."""
from w2_home_kit import *
MATS['mat_w2h_carpaint'] = M('1F3A31', .25, .90, detail=.18); MATS['mat_w2h_carwood'] = T('wood_dark', 'C9A27C', smooth=.62, tile=1.1); MATS['mat_w2h_rubber'] = M('1B1B1C', smooth=.28, detail=.8); MATS['mat_w2h_chrome'] = M('C9CDD0', 1.0, .88, detail=.4); MATS['mat_w2h_carglass'] = M('3A4744', smooth=.96, alpha=.34, detail=.15); MATS['mat_w2h_lens_red'] = M('7E1512', smooth=.9, detail=.2); MATS['mat_w2h_lens_amber'] = M('C06A1E', smooth=.9, detail=.2); MATS['mat_w2h_lens_clear'] = M('D9DEDF', .4, .93, detail=.2); MATS['mat_w2h_dark'] = M('141414', smooth=.12, detail=.3); MATS['mat_w2h_carpet'] = T('fleece', '4A4640', smooth=.04, tile=2.5)
CP, CR, RB, DK, CG = 'mat_w2h_carpaint', 'mat_w2h_chrome', 'mat_w2h_rubber', 'mat_w2h_dark', 'mat_w2h_carglass'
def lerpt(T_, x):
    for (a, b), (c, d) in zip(T_, T_[1:]):
        if x <= c: return b + (d - b) * max(0, (x - a)) / (c - a)
    return T_[-1][1]
HZ = [(.20, .800), (.30, .842), (.42, .860), (.60, .867), (.76, .858), (.86, .838), (.94, .802)]
def plan(y): return 1 - .225 * max(0, (-1.72 - y) / .60) ** 2.4 - .10 * max(0, (y - 1.62) / .68) ** 2.4
def ztop(y): return .94 - .175 * max(0, (-1.05 - y) / 1.25) ** 1.5
def hw(y, z): zt = ztop(y); zz = z if z < .5 else .5 + (z - .5) * .44 / (zt - .5); return lerpt(HZ, zz) * plan(y)
AX = (-1.42, 1.34); RA, ZC = .372, .300
def arch(y):
    for a in AX:
        if abs(y - a) < RA: return ZC + math.sqrt(RA * RA - (y - a) ** 2)
    return 0
def mir(p, fn):
    """calls fn for the car's left and right side; fn(s) uses s * x"""
    for s in (-1, 1): fn(s)
def strip(p, A, B, mat, col=None, flip=False, **k):
    """quads between two polylines of equal length"""
    n = len(A); f = [[i, i + 1, n + i + 1, n + i] for i in range(n - 1)]; p.add(list(A) + list(B), [q[::-1] for q in f] if flip else f, mat, col, **k)
def both(p, A, B, mat, col=None, out=1, **k):
    """strip on the car's +x side whose normal has to look outwards (out=1) and its mirror image"""
    a, b, c = Vector(A[0]), Vector(A[1]), Vector(B[0]); q = (b - a).cross(c - a); 
    if q.length < 1e-9: a, b, c = Vector(A[-2]), Vector(A[-1]), Vector(B[-1]); q = (b - a).cross(c - b)
    fl = (q.x < 0) == (out > 0); strip(p, A, B, mat, col, fl, **k); m = lambda L: [(-x, y, z) for x, y, z in L]; strip(p, m(A), m(B), mat, col, not fl, **k)
def seat(p, x, y, z, m, w=.50, back=.56, rake=-16):
    puff(p, x, y, z, w, .50, .16, m, r=.05, crown=.012, n=2, seed=x, arc=1); 
    with p.at(x, y + .22, z + .13, rx=rake): puff(p, 0, 0, 0, w - .02, .13, back, m, r=.05, crown=.0, n=2, bulge=.01, arc=1); (p.box(0, .0, back + .035, .24, .08, .15, m, r=.03, seg=1), [p.bar((s * .06, 0, back - .01), (s * .06, 0, back + .06), .006, STEEL, 'steel', 4) for s in (-1, 1)]) if w < .6 else None
def wheel(p, x, y, s, z=.243):
    """flat tyre: the rim nearly on the ground, the rubber folded out beneath it"""
    R, w = .315, .098; seg = 22
    def add(prof, m, c, sg, **k):
        P_ = p.parts.setdefault(p.cur, dict(v=[], f=[], m=[], uv=[], s=[])); n0 = len(P_['v']); p.lathe(x, y, z, prof if s > 0 else [(r, -h) for r, h in prof][::-1], m, c, sg, axis='x', **k)
        if m != RB: return
        for v in P_['v'][n0:]:
            d = v.z   # height over the floor
            if d < .125: t = (.125 - d) / .197; out = (v.x - x) * s > .02; r = math.hypot(v.y - y, d - z); t = t * t * (3 - 2 * t); v.x += s * .040 * math.sin(pi * min(1, t * .9)) * min(1, max(0, (r - .20) / .06)) if out else -s * .012 * t; v.y += (v.y - y) * .10 * t; v.z = .003 + (d + .072) * .122 / .197 if d < .125 else d
    add([(.262, -w), (.302, -w + .015), (R, -w + .04), (R, w - .04), (.302, w - .015), (.278, w + .004), (.232, w + .002), (.20, w - .012)], RB, None, seg); add([(.206, w - .03), (.204, w + .003), (.188, w + .003), (.170, w - .012), (.060, w - .018), (.050, w - .004), (0, w)], CR, None, seg)
    for i in range(8):
        a = i * pi / 4
        with p.at(x + s * (w - .0145), y + .115 * cos(a), z + .115 * sin(a), rx=math.degrees(a) - 90): bx(p, 0, 0, -.026, .004, .034, .052, DK, r=0)
@prop('wagon', recenter=False)
def _(p):
    """the wagon that never left. Bottle green with wood on the flanks, washed and waxed every Friday, four flat tyres. Ticket 14 JUN 1996 behind the windscreen; on the passenger seat a blouse and shorts, folded, a pair of sandals on top, the belt fastened over them.
    Parts: `boot` = tailgate, hinge at the roof (open: rotate about local x); `lamp_head`, `lamp_tail` = lamps, dead until the key is used, then give them `emi_white` and `emi_red`. Hollow boot 1.25 m deep behind the seats, 20 cm of air under the floor. Front = Unity +Z"""
    # ---- body side
    st = sorted({round(v, 4) for v in [-2.30, -2.22, -2.08, -1.94, -1.81, -.98, -.55, .20, .85, .955, 1.725, 1.95, 2.12, 2.21, 2.28] + [a + RA * cos(rad(t)) * .9999 for a in AX for t in range(0, 181, 20)]}); ZS = [.20, .32, .46, .62, .80, .88, .92]
    def sec(y):
        zt, ar = ztop(y), arch(y); q = []
        for z in ZS: z = z if z < .5 else .5 + (z - .5) * (zt - .5) / .44; z = max(z, ar); q.append((hw(y, z), (1 if y > 0 else -1) * min(abs(y), 2.295 - .100 * max(0, (.5 - z) / .285) ** 1.6), z))
        return q
    S = [sec(y) for y in st]
    for a, b in zip(S, S[1:]):
        keep = [i for i in range(len(ZS) - 1) if max(a[i + 1][2] - a[i][2], b[i + 1][2] - b[i][2]) > 1e-4]
        if keep: both(p, a[keep[0]:], b[keep[0]:], CP)
    # shoulder, bonnet
    hood = [y for y in st if y <= -.98]; top = lambda y: [(hw(y, .92 if y > -1.05 else ztop(y) - .02) * k, y, ztop(y) - .02 + dz) for k, dz in ((1, 0), (.985, .014), (.955, .023), (.90, .027), (.60, .040), (.30, .047), (0, .049))]
    H_ = [top(y) for y in hood]
    for a, b in zip(H_, H_[1:]): f = lambda L: [(-x, y, z) for x, y, z in L]; strip(p, a, b, CP, flip=True); strip(p, f(a), f(b), CP, flip=False)
    cab = [y for y in st if y >= -.98]; both(p, [(hw(y, .92), y, .92) for y in cab], [(.800 * plan(y), y, .952) for y in cab], CP); both(p, [(.800 * plan(y), y, .952) for y in cab], [(.745 * plan(y), y, .955) for y in cab], CP, None)
    for s in (-1, 1):
        for a in AX:   # arches: lip and dark well
            q = [(a + RA * cos(rad(t)), ZC + RA * sin(rad(t))) for t in range(-14, 195, 19)]; lip = [(s * (hw(y, z) + .003), y, z) for y, z in q]; p.tube(lip, .0095, CP, None, 4, caps=False); inn = [(s * (hw(y, z) - .24), y, z) for y, z in q]; strip(p, lip, inn, DK, flip=s < 0); p.add(inn + [(s * .60, a, ZC)], [[i, i + 1, len(inn)] if s > 0 else [i + 1, i, len(inn)] for i in range(len(inn) - 1)], DK)
    # ---- front: mask, lamps, grille, bumper
    zt = ztop(-2.30) - .02; fy = lambda x, z: -2.30 - .050 * (1 - min(1, abs(x) / hw(-2.30, z)) ** 2) ** .5 * 1.0; p.grid(lambda u, v: ((2 * u - 1) * hw(-2.30, .50 + (zt - .50) * v), fy((2 * u - 1) * hw(-2.30, .50 + (zt - .50) * v), .6), .50 + (zt - .50) * v), 12, 2, CP)
    N_ = 12; nose = [(hw(-2.30, .92 if 0 else zt) * (2 * i / N_ - 1), i) for i in range(N_ + 1)]; hz = lambda x: lerpt([(0, .049), (.30, .047), (.60, .040), (.90, .027), (.955, .023), (.985, .014), (1, 0)], min(1, abs(x) / hw(-2.30, zt))); strip(p, [(x, fy(x, .6), zt) for x, _ in nose], [(x, -2.30 - .25 * (-2.30 - fy(x, .6)) * -1 * 0, zt + hz(x)) for x, _ in nose], CP, flip=False)
    p.grid(lambda u, v: ((2 * u - 1) * .60, fy((2 * u - 1) * .60, .6) - .004, .575 + .155 * v), 10, 1, DK); [p.tube([((2 * i / 4 - 1) * .335, fy((2 * i / 4 - 1) * .335, .6) - .012, z) for i in range(5)], .0056, CR, None, 4, caps=False) for z in (.596, .619, .642, .665, .688, .711)]; p.tube([(x, fy(x, .6) - .010, z) for x, z in ((-.345, .575), (0, .572), (.345, .575), (.345, .735), (0, .739), (-.345, .735))], .010, CR, None, 6, closed=True); p.box(0, fy(0, .6) - .024, .632, .070, .010, .045, CR, r=.004, seg=1)
    with p.part('lamp_head', pivot=(0, -2.3, .65)): [p.grid(lambda u, v: (s * (.375 + .205 * u), fy(.375 + .205 * u, .6) - .014, .590 + .125 * v), 4, 2, 'mat_w2h_reflector', flip=s < 0) for s in (-1, 1)]
    for s in (-1, 1): p.grid(lambda u, v: (s * (.365 + .225 * u), fy(.365 + .225 * u, .6) - .022 - .006 * sin(pi * u), .582 + .140 * v), 4, 2, 'mat_w2h_headglass', flip=s < 0); p.tube([(s * x, fy(x, .6) - .018, z) for x, z in ((.362, .580), (.592, .580), (.592, .724), (.362, .724))], .0065, CR, None, 4, closed=True); p.tube([(s * .478, fy(.478, .6) - .024, z) for z in (.584, .652, .720)], .0045, DK, None, 4, caps=False); p.grid(lambda u, v: (s * (.600 + (hw(-2.30, .65) + .004 - .600) * u / .4 if u < .41 else hw(-2.30 + .13 * (u - .4) / .6, .65) + .005), (fy(.60 + .08 * u / .4, .6) - .012 * (1 - u / .4) - .004 if u < .41 else -2.300 + .13 * (u - .4) / .6), .585 + .135 * v), 5, 1, 'mat_w2h_lens_amber', flip=s < 0)
    def bumper(e, zb):
        cur = cr([(-.878, 1.93, 0), (-.862, 2.12, 0), (-.80, 2.27, 0), (-.62, 2.345, 0), (0, 2.375, 0), (.62, 2.345, 0), (.80, 2.27, 0), (.862, 2.12, 0), (.878, 1.93, 0)], 2); pr = [(-.06, 0), (.005, .0), (.030, .02), (.034, .07), (.028, .14), (-.06, .170)]; rows = []
        for o, h in pr:
            row = []
            for i, c in enumerate(cur): t = (cur[min(len(cur) - 1, i + 1)] - cur[max(0, i - 1)]).normalized(); n = Vector((-t.y, t.x, 0)) * (1 if e > 0 else 1); row.append((c.x + n.x * o, e * (c.y + n.y * o), zb + h))
            rows.append(row)
        for a, b in zip(rows, rows[1:]): strip(p, a, b, RB if e < 0 else RB, flip=e > 0)
        mid = [(x, y, zb + .083) for x, y, z in rows[3]]; p.tube([(x * 1.002, y + e * .004, z) for x, y, z in mid], .009, CR, None, 4)
    bumper(-1, .335); bumper(1, .335)
    for e, yy, z1 in ((-1, 2.29, .50), (1, 2.27, .52)):   # valances under the bumpers, tucked in towards the floor
        p.grid(lambda u, v: ((2 * u - 1) * hw(e * yy, .22 + (z1 - .22) * v) * (.965 + .035 * v), e * (yy - .10 * (1 - v) ** 1.6 + .020 * (1 - (2 * u - 1) ** 2)), .215 + (z1 - .215) * v), 8, 3, CP if e < 0 else CP, flip=e > 0)
        strip(p, [((2 * i / 6 - 1) * .76, e * (yy - .105 + .02 * (1 - (2 * i / 6 - 1) ** 2)), .215) for i in range(7)], [((2 * i / 6 - 1) * .74, e * (yy - .45), .235) for i in range(7)], DK, flip=e < 0)
    q = 'w2_plate'; p.quad(0, -2.421, .435, .30, .30 / PRN[q][4], q, 'mat_w2h_prints_gloss', '-y')
    # ---- greenhouse
    G = lambda yb, yt, v: Vector(((.790 + (.628 - .790) * v ** 1.05) * (1 - .05 * max(0, (yb - 1.5) / .8) ** 2), yb + (yt - yb) * v, .945 + (1.392 - .945) * v)); cols = [(-1.07, -.46, CP), (-.955, -.385, CG), (-.075, -.055, DK), (.045, .035, CG), (.865, .850, CP), (.945, .915, CG), (1.86, 1.72, CP), (2.245, 1.985, None)]; V5 = (0, .06, .5, .93, 1)
    for (a, c, m), (b, d, _) in zip(cols, cols[1:]):
        for k in range(4):
            mm = CP if (k in (0, 3) or m == CP) else m
            if m == CG and k in (1, 2): continue
            both(p, [G(a, c, V5[k]), G(b, d, V5[k])], [G(a, c, V5[k + 1]), G(b, d, V5[k + 1])], mm)
            i_ = Vector((.016, 0, 0)); both(p, [G(a, c, V5[k]) - i_, G(b, d, V5[k]) - i_], [G(a, c, V5[k + 1]) - i_, G(b, d, V5[k + 1]) - i_], 'mat_w2h_offblack', out=-1)
        if m == CG:
            o = Vector((.010, 0, 0)); both(p, [G(a, c, .06) - o, G((a + b) / 2, (c + d) / 2, .06) - o * .6, G(b, d, .06) - o], [G(a, c, .93) - o, G((a + b) / 2, (c + d) / 2, .93) - o * .6, G(b, d, .93) - o], CG)
            for s in (-1, 1): p.tube([Vector((v.x * s, v.y, v.z)) for v in (G(a + .012, c + .012, .075), G(b - .012, d - .012, .075), G(b - .012, d - .012, .915), G(a + .012, c + .012, .915))], .008, RB, None, 3, closed=True)
    tg = lambda s, v: Vector((s * (.655 + (.585 - .655) * v), 2.262 + (1.990 - 2.268) * v, .962 + .430 * v))   # edge of the tailgate opening
    for s in (-1, 1): e_ = [Vector((G(2.245, 1.985, v).x * s, G(2.245, 1.985, v).y, G(2.245, 1.985, v).z)) for v in (0, .5, 1)]; t_ = [tg(s, v) for v in (0, .5, 1)]; strip(p, e_, t_, CP, flip=s < 0); strip(p, t_, [q + Vector((0, -.07, -.01)) for q in t_], DK, flip=s < 0)
    yf, yr = -.46, 1.985; rz = lambda u, v: 1.392 + .034 * (1 - abs(2 * u - 1) ** 2.4) * (.55 + .45 * sin(pi * min(1, max(0, v * .9 + .05)))); p.grid(lambda u, v: ((2 * u - 1) * .628 * (1 - .012 * v), yf + (yr - yf) * v - .055 * (1 - (2 * u - 1) ** 2) * (1 - v) ** 4 + .035 * (1 - (2 * u - 1) ** 2) * v ** 6, rz(u, v)), 10, 6, CP)
    rf = lambda u, v: ((2 * u - 1) * .628 * (1 - .012 * v), yf + (yr - yf) * v - .055 * (1 - (2 * u - 1) ** 2) * (1 - v) ** 4 + .035 * (1 - (2 * u - 1) ** 2) * v ** 6, rz(u, v))
    strip(p, [(x, y - .012 - .02 * (1 - (x / .63) ** 2), z - .030) for x, y, z in (rf(i / 10, 0) for i in range(11))], [rf(i / 10, 0) for i in range(11)], CP); strip(p, [rf(i / 10, 1) for i in range(11)], [(x, y - .02, z - .034) for x, y, z in (rf(i / 10, 1) for i in range(11))], CP)
    p.grid(lambda u, v: ((2 * u - 1) * .61, yf + .02 + (yr - yf - .04) * v, 1.375), 2, 2, 'mat_w2h_offwhite', flip=True)
    ws = lambda u, v: ((2 * u - 1) * (.772 + (.612 - .772) * v), -1.045 + (-.452 + 1.045) * v - (.115 - .055 * v) * (1 - (2 * u - 1) ** 2), .958 + (1.404 - .958) * v); p.grid(ws, 8, 3, CG); p.tube([ws(u, v) for u, v in [(i / 6, 0) for i in range(7)] + [(1, .5)] + [(1 - i / 6, 1) for i in range(7)] + [(0, .5)]], .010, RB, None, 4, closed=True)
    strip(p, [((2 * i / 8 - 1) * .80, -1.10, .950 + .025 * (1 - (2 * i / 8 - 1) ** 2)) for i in range(9)], [ws(i / 8, 0) for i in range(9)], DK, flip=True)
    for s, x in ((1, -.10), (1, .46)): p.tube([(x, -1.13, .972), (x + .02, -1.09, .992), (x - .50, -1.015 - .03, 1.02)], .0055, DK, None, 4)
    for s in (-1, 1):   # roof rails, mirrors, handles, gaps, trims
        p.tube([(s * .53, -.02, 1.424), (s * .53, .02, 1.462), (s * .53, 1.76, 1.462), (s * .53, 1.80, 1.424)], .013, CR, None, 6); [bx(p, s * .53, y, 1.41, .026, .05, .05, DK, r=0) for y in (.62, 1.22)]
        p.tube([(s * .775, -.90, .975), (s * .850, -.885, .990)], .018, DK, None, 5); p.box(s * .885, -.875, .965, .13, .055, .095, CP, r=.020, seg=1); p.quad(s * .885, -.8465, 1.012, .108, .075, None, 'mat_w2h_mirror', 'y')
        L = lambda y, za, zb, n=5, dy=lambda z: 0: [(s * (hw(y + dy(z), z) + .0008), y + dy(z), z) for z in (za + (zb - za) * i / (n - 1) for i in range(n))]
        [p.tube(L(y, za, .925), .0038, DK, None, 3, caps=False) for y, za in ((-.985, .235), (-.015, .235))]; p.tube(L(.90, .62, .925) if 0 else [(s * (hw(y, z) + .0008), y, z) for y, z in ((.865, .235), (.875, .36), (.905, .50), (.945, .60), (.93, .72), (.905, .925))], .0038, DK, None, 3, caps=False)
        yy = [-.98 + i * .3185 for i in range(7)]; p.tube([(s * (hw(y, .245) + .001), y, .245) for y in yy], .0038, DK, None, 3, caps=False)
        [p.box(s * (hw(y, .845) + .006), y, .832, .016, .13, .026, CR, r=.006, seg=1) for y in (-.13, .74)]; p.lathe(s * (hw(1.96, .845) - .002), 1.96, .845, [(.060, 0), (.058, .004), (0, .005)][::-1] if 0 else [(.050, 0), (.048, .005), (0, .006)], CP, None, 16, axis='x') if s > 0 else None
        Y = [y for y in st if -1.02 <= y <= 2.28]; W0 = lambda y: max(.40, arch(y) + .035); wa = [(s * (hw(y, W0(y)) + .0028), y, W0(y)) for y in Y]; wm = [(s * (hw(y, (W0(y) + .79) / 2) + .0028), y, (W0(y) + .79) / 2) for y in Y]; wb = [(s * (hw(y, .79) + .0028), y, .79) for y in Y]; uv_ = lambda A, B: [(q[1] * 1.2, q[2] * 1.2) for q in A + B]
        for A, B in ((wa, wm), (wm, wb)): strip(p, A, B, 'mat_w2h_carwood', flip=s < 0, uv=[(q[1] * 1.2, q[2] * 1.2) for q in list(A) + list(B)])
        [p.tube([(s * (hw(y, z(y)) + .004), y, z(y)) for y in Y], .0075, CR, None, 3, caps=False) for z in (W0, lambda y: .79)]
    # ---- rear: strips with lamps, tailgate
    ry = 2.28; for_ = lambda a, b, z0, z1, m, o=0, f=False: [p.grid(lambda u, v: (s * (a + (b - a) * u) * 1, ry + .035 * (1 - ((a + (b - a) * u) / .80) ** 2) ** .5 * (1 if a < .7 else .9) + o - .10 * max(0, ((a + (b - a) * u) - .70) / .1) ** 2 * .3, z0 + (z1 - z0) * v), 3, 1, m, flip=s > 0) for s in (-1, 1)]
    for_(.652, hw(2.28, .7), .50, .955, CP); for_(.670, hw(2.28, .7) - .006, .56, .80, 'mat_w2h_lens_red', .010); for_(.670, hw(2.28, .7) - .006, .80, .885, 'mat_w2h_lens_amber', .010); for_(.672, .735, .69, .75, 'mat_w2h_lens_clear', .013)
    with p.part('lamp_tail', pivot=(0, 2.3, .65)): [p.grid(lambda u, v: (s * (.690 + .07 * u), ry + .0365, .59 + .07 * v), 1, 1, 'mat_w2h_lens_red', flip=s > 0) for s in (-1, 1)]
    [strip(p, [(s * .652, ry + .02, .50), (s * .652, ry + .02, .955)], [(s * .640, ry - .06, .50), (s * .640, ry - .06, .955)], DK, flip=s < 0) for s in (-1, 1)]
    hinge = (0, 1.975, 1.398)
    with p.part('boot', pivot=hinge):
        gy = lambda x: ry + .033 * max(0, 1 - (x / .80) ** 2) ** .5
        p.grid(lambda u, v: ((2 * u - 1) * .645, gy((2 * u - 1) * .645) + .006 * sin(pi * v), .505 + .455 * v), 8, 3, CP, flip=True); g0, g1 = .962, 1.392; rg = lambda u, v, o=0: ((2 * u - 1) * (.655 + (.585 - .655) * v), gy((2 * u - 1) * .645) - .006 + o + (1.995 - ry - .018) * v, g0 + (g1 - g0) * v)
        pr = [0, .085, .915, 1]; pv = [0, .10, .88, 1]
        for i in range(3):
            for j in range(3): p.grid(lambda u, v: rg(pr[i] + (pr[i + 1] - pr[i]) * u, pv[j] + (pv[j + 1] - pv[j]) * v, 0 if (i, j) != (1, 1) else -.006), 1 if i != 1 else 5, 1, CG if (i, j) == (1, 1) else CP, flip=True)
        p.tube([rg(u, v) for u, v in ((.09, .105), (.5, .105), (.91, .105), (.91, .875), (.5, .875), (.09, .875))], .007, RB, None, 4, closed=True); p.grid(lambda u, v: ((2 * u - 1) * .62, ry - .030, .515 + .43 * v), 2, 2, 'mat_w2h_offblack'); p.grid(lambda u, v: Vector(rg(.02 + .96 * u, v)) + Vector((0, -.035, 0)), 1, 1, 'mat_w2h_offblack') if 0 else [bx(p, s * .60, ry - .16, 1.16, .05, .02, .02, DK, r=0) for s in ()]
        for s in (-1, 1): strip(p, [rg((1 + s) / 2, v) for v in (0, 1)], [Vector(rg((1 + s) / 2, v)) + Vector((-s * .015, -.035, 0)) for v in (0, 1)], 'mat_w2h_offblack', flip=s < 0)
        p.quad(0, gy(0) + .0125, .700, .30, .30 / PRN['w2_plate'][4], 'w2_plate', 'mat_w2h_prints_gloss', 'y'); p.box(0, gy(0) + .010, .795, .44, .026, .030, CR, r=.008, seg=1); p.cyl(0, gy(0) + .004, .845, .013, .010, CR, seg=10, axis='-y', bev=0); p.quad(-.47, gy(.47) + .0095, .885, .15, .10, 'w2_carbadge', 'mat_w2h_prints_gloss', 'y', crop=(.05, .1, .95, .95)); p.tube([(-.20, ry - .03 + .02, 1.02), (-.21, ry + .012, 1.05), (.16, ry - .03, 1.12)], .005, DK, None, 5)
        [p.tube([(s * .645, gy(.645) + .002, z) for z in (.51, .73, .955)], .0032, DK, None, 4) for s in (-1, 1)]
    p.grid(lambda u, v: ((2 * u - 1) * .66, ry - .02 + .04 * v, .50), 2, 1, CP)
    # ---- inside
    vel = 'mat_w2h_velour_brown'; cpt = 'mat_w2h_carpet'; bx(p, 0, -.05, .240, 1.46, 2.10, .03, cpt, r=0); p.box(0, 1.58, .47, 1.30, 1.36, .025, cpt, r=.004, seg=1); bx(p, 0, .905, .26, 1.36, .02, .22, cpt, r=0)
    for s in (-1, 1): p.quad(s * .728, -.03, .60, 2.0, .66, None, vel, '-x' if s > 0 else 'x'); p.grid(lambda u, v: (s * .640, .89 + 1.38 * u, .485 + .46 * v), 1, 1, cpt, metres=(1.38, .46), flip=s > 0); bx(p, s * .69, 1.58, .925, .11, 1.36, .018, 'mat_w2h_offblack', r=.004); p.box(s * .705, -.35, .66, .06, .42, .05, vel, r=.02, seg=1); bx(p, s * .67, -.05, .24, .04, 2.0, .14, DK, r=0)
    p.grid(lambda u, v: ((2 * u - 1) * .735, lerpt([(0, -1.06), (.35, -.90), (.55, -.72), (.75, -.66), (1, -.70)], v), lerpt([(0, .945), (.35, .955), (.55, .925), (.75, .84), (1, .55)], v)), 6, 8, 'mat_w2h_offblack'); p.quad(.36 * -1 * -1, -.672, .865, .001, .001, None, DK) if 0 else None
    DX = .36   # driver sits on the left = Blender +x (car faces -y)
    with p.at(DX, -.676, .845, rx=-14): p.quad(0, 0, .015, .34, .34 / PRN['w2_dash'][4], 'w2_dash', 'mat_w2h_prints_gloss', 'y'); p.box(0, -.03, .055, .38, .13, .02, 'mat_w2h_offblack', r=.008, seg=1)
    p.box(0, -.665, .66, .24, .05, .17, DK, r=.01, seg=1); p.box(0, -.638, .775, .17, .006, .045, PL, 'charcoal', r=.002, seg=1); [p.cyl(q * .105, -.640, .797, .011, .012, PL, 'grey', seg=8, axis='-y', bev=0) for q in (-1, 1)]; [bx(p, -.06 + i * .024, -.6345, .765, .016, .003, .008, PL, 'grey', r=0) for i in range(6)]
    with p.at(DX, -.50, .86, rx=62): p.torus(0, 0, 0, .185, .014, DK, None, 20, 5); p.cyl(0, 0, -.035, .055, .04, DK, seg=10, bev=0); [p.box(q * .095, 0, -.012, .15, .035, .012, DK, r=.004, seg=1) for q in (-1, 1)]; p.cyl(0, 0, -.20, .028, .18, DK, seg=6, bev=0)
    p.quad(-.10, -.905, .966, .070, .070 / PRN['w2_ticket'][4], 'w2_ticket', 'mat_w2h_paper', 'z')
    p.box(0, -.22, .27, .20, .62, .20, DK, r=.02, seg=1); p.tube([(0, -.42, .46), (0, -.44, .60)], .008, STEEL, 'steel', 6); p.ball(0, -.44, .615, .024, DK, seg=8, rings=5); p.tube([(.06, -.16, .48), (.06, -.30, .52)], .013, DK, None, 7)
    [seat(p, q * DX, -.28, .36, vel) for q in (-1, 1)]; puff(p, 0, .53, .36, 1.30, .50, .15, vel, r=.05, crown=.012, n=3, arc=1)
    with p.at(0, .78, .48, rx=-14): puff(p, 0, 0, 0, 1.30, .13, .50, vel, r=.05, crown=0, n=3, bulge=.008, arc=1)
    # her things: blouse and shorts folded, sandals on top, the belt fastened over them
    px = -DX; z = .53; p.box(px, -.33, z, .30, .26, .035, 'mat_denim', r=.013, seg=2); p.box(px + .004, -.325, z + .036, .28, .23, .030, 'mat_w2h_linen_mustard', r=.012, seg=2); p.prism(px, -.42, z + .064, [(-.05, 0), (.05, 0), (.0, .004)], .05, 'mat_w2h_linen_white', r=0) if 0 else None
    for q in (-1, 1):
        with p.at(px + q * .048, -.33, z + .068, rz=q * -3): p.prism(0, 0, 0, [(-.028, -.10), (.028, -.10), (.034, .02), (.036, .075), (.018, .115), (-.018, .115), (-.034, .075), (-.026, .02)], .014, 'mat_leather_tan', r=.003, seg=1, axis='z'); p.tube(cr([(-.034, .055, .012), (-.018, .05, .042), (.018, .05, .042), (.036, .055, .012)], 3), .006, 'mat_leather_tan', None, 5, sx=1.6); p.tube(cr([(-.026, -.045, .012), (0, -.04, .040), (.026, -.045, .012)], 3), .0045, 'mat_leather_tan', None, 5)
    belt = lambda P_: p.tube(cr(P_, 3), .0022, 'mat_w2h_belt', None, 4, sx=10, up=(0, 1, .4)); belt([(px - .29, -.02, 1.05), (px - .16, -.13, .90), (px + .02, -.25, .70), (px + .17, -.28, .545), (px + .235, -.24, .47)]); belt([(px - .25, -.16, .47), (px - .16, -.30, .60), (px, -.335, .645), (px + .15, -.29, .60), (px + .235, -.24, .47)]); p.box(px + .235, -.235, .45, .03, .045, .075, DK, r=.006, seg=1); p.box(px + .235, -.235, .522, .018, .028, .004, GL, 'darkred', r=0, seg=1)
    belt([(DX + .30, -.0, 1.12), (DX + .315, -.02, .85), (DX + .305, -.05, .55), (DX + .30, -.05, .34)])
    # boot: a blanket, folded, and the bag with a costume
    [p.box(-.22, 1.42, .495 + i * .042, .52 - .02 * i, .40 - .012 * i, .046, 'mat_w2h_tweed', r=.016, seg=1) for i in range(3)]; BG = lambda u, v: Vector((.25 + (u - .5) * .56 * (1 - .50 * max(0, (v - .80) / .20) ** 1.7) + .012 * nz((v * 5, 0, 1), 1), 1.02 + 1.06 * v, .496 + .125 * max(0, 1 - abs(2 * u - 1) ** 3.2) ** .7 * (max(0, 1 - abs(2 * v - 1.0) ** 7)) ** .6 * (1 + .30 * nz((u * 2.2, v * 3.4, 3), 1.3)) + .008 * nz((u * 7, v * 9, 0), 1.2))); p.grid(BG, 9, 14, 'mat_w2h_garment', metres=(.56, 1.06)); p.tube([BG(.5, .03 + .93 * i / 10) + Vector((0, 0, .003)) for i in range(11)], .0032, STEEL, 'brass', 3, sx=2.4, up=(0, 0, 1)); bx(p, *(BG(.5, .90) + Vector((0, -.012, .003))), .010, .030, .003, STEEL, 'brass', r=0); p.tube(cr([(.17, 2.10, .56), (.165, 2.17, .56), (.18, 2.205, .56), (.205, 2.20, .56), (.205, 2.18, .56)], 2), .0028, STEEL, 'steel', 4)
    # ---- underside
    p.quad(0, -.05, .236, 1.50, 2.15, None, DK, '-z'); p.quad(0, 1.66, .30, 1.0, 1.25, None, DK, '-z'); p.quad(0, -1.70, .27, 1.10, 1.15, None, DK, '-z'); p.tube(cr([(.18, -1.3, .22), (.20, -.4, .205), (.20, .5, .205), (.34, 1.1, .22), (.50, 1.7, .23), (.52, 2.36, .24)], 2), .024, 'mat_w2h_exhaust', None, 5); p.cyl(.20, -.1, .195, .062, .50, 'mat_w2h_exhaust', seg=8, axis='-y', sq=.62, bev=0) ; [p.tube([(-.70, a, .268), (.70, a, .268)], .030, DK, None, 5) for a in AX]
    p.tube([(-.70, -1.02, .955), (-.71, -.98, 1.62 - .16)], .0022, STEEL, 'steel', 4)
    for P_ in p.parts.values():
        for v in P_['v']: v.z -= .022   # she sits down on her rims
    for k_, q_ in p.pivots.items():
        if q_ is not None: q_.z -= .022
    [wheel(p, s * .742, a, s) for a in AX for s in (-1, 1)]
    p.extra.update(boot_opens='rotate `boot` about its local x by about 85 degrees, away from the car', off_until_key=dict(lamp_head='emi_white', lamp_tail='emi_red'))
    p.col(0, -1.70, .22, 1.66, 1.30, .72); p.col(0, -.05, .22, 1.70, 2.0, .30); [p.col(s * .77, .60, .22, .14, 3.3, .72) for s in (-1, 1)]; p.col(0, .72, 1.37, 1.30, 2.5, .08); p.col(0, .85, .30, 1.4, .16, .68); p.col(0, 1.60, .22, 1.4, 1.4, .27); [p.col(sx * .74, a, 0, .2, .56, .5) for sx in (-1, 1) for a in AX]; p.col(0, -.62, .5, 1.5, .5, .45); [p.col(s * .70, 1.6, .92, .12, 1.3, .46) for s in (-1, 1)]
MATS['mat_w2h_garment'] = M('2B2F3E', smooth=.42, normal='T_w2_linen_N.jpg', ns=.5, tile=3., detail=.5); MATS['mat_w2h_reflector'] = M('D8DADB', .9, .93, normal='T_paintworn_N.jpg' if 0 else None, detail=.25); MATS['mat_w2h_offblack'] = M('26262A', smooth=.32, detail=.7); MATS['mat_w2h_belt'] = M('2C2B2E', smooth=.35, normal='T_w2_linen_N.jpg', ns=.4, tile=6., two=True, detail=.2); MATS['mat_w2h_headglass'] = M('DCE4E6', smooth=.96, alpha=.30, detail=.3)
# ================================================================== machines, barriers
@prop('pay_machine')
def _(p):
    """pay station that still counts: LOST TICKET, AMOUNT DUE $87,656.00 on `screen_1`. Steel front polished by nobody but one hand, round the coin slot"""
    W, D, H = .78, .50, 1.72; p.box(0, .02, 0, W - .06, D - .06, .09, MT, 'charcoal', r=.004, seg=1); p.box(0, .02, .09, W, D, H - .13, 'mat_paint_worn_blue', r=.030, seg=3); p.box(0, .0, H - .05, W + .03, D + .07, .05, PL, 'navy', r=.016, seg=2); y = -D / 2 + .02
    h = .60 / PRN['w2_pay'][4]; z0 = .43; p.box(0, y - .004, z0 - .02, .64, .02, h + .04, 'mat_steel', r=.006, seg=1); p.quad(0, y - .0146, z0 + h / 2, .60, h, 'w2_pay', 'mat_w2h_prints'); zz = z0 + h * (1 - 178 / 640)
    p.box(0, y - .022, zz - .125, .47, .03, .25, PL, 'black', r=.012, seg=2); [bx(p, 0, y - .035, zz + q * .118 - .003, .43, .006, .006, PL, 'charcoal', r=0) for q in (-1, 1)]
    with p.part('screen_1', pivot=(0, y - .038, zz)): p.quad(0, y - .0378, zz, .40, .20, 'w2_due', 'emi_w2h')
    zs = zz - .195; p.box(-.18, y - .020, zs - .03, .15, .022, .06, 'mat_steel', r=.005, seg=1); bx(p, -.18, y - .0315, zs - .003, .105, .003, .007, MT, 'black', r=0); p.box(.0, y - .020, zs - .03, .13, .022, .06, 'mat_steel', r=.005, seg=1); bx(p, .0, y - .0315, zs + .002, .080, .003, .005, MT, 'black', r=0); p.lathe(.17, y - .010, zs, [(.030, 0), (.029, .018), (.024, .022), (0, .021)], 'mat_steel', seg=20, axis='y'); bx(p, .17, y - .033, zs - .013, .004, .003, .026, MT, 'black', r=0); p.cyl(.235, y - .012, zs, .013, .014, STEEL, 'copper', seg=12, axis='y')
    with p.part('emi_led', pivot=(-.18, y - .032, zs + .02)): p.box(-.18, y - .031, zs + .014, .09, .003, .005, 'emi_green', r=0, seg=1)
    p.box(0, y - .018, .26, .34, .036, .13, 'mat_steel', r=.010, seg=2); bx(p, 0, y - .037, .28, .28, .004, .085, MT, 'black', r=0); p.grid(lambda u, v: ((u - .5) * .27, y - .040 + .028 * v, .282 + .06 * v * v), 4, 4, 'mat_steel')
    p.cyl(W / 2 - .06, y - .010, 1.40, .012, .012, STEEL, 'steel', seg=12, axis='y'); p.quad(-W / 2 - .0008, .02, 1.15, .24, .24 / PRN['w2_rates'][4], 'w2_rates', 'mat_w2h_prints', '-x'); [bx(p, x, y - .0005, .10, .05, .003, .14, MT, 'mustard', r=0) for x in (-.33, .33)]; p.box(0, -.28, H - .035, .30, .02, .02, PL, 'lightgrey', r=.004, seg=1)
    p.tube(cr([(.30, .24, .20), (.33, .30, .12), (.30, .33, .03), (.20, .33, .012)], 4), .012, MT, 'black', 6) if 0 else None; p.extra['screens'] = ['screen_1']; p.col(0, 0, 0, W, D + .04, H)
@prop('barrier_post', recenter=False)
def _(p):
    """barrier with its boom (part `boom`, turns about the local z axis at the housing; closed = 0). The boom leaves towards Unity +x, 2.85 m; its rubber lip has been replaced"""
    p.box(0, 0, 0, .34, .34, .02, 'mat_steel_dark', r=.003, seg=1); p.box(0, 0, .02, .30, .29, .93, 'mat_w2h_beamY', r=.022, seg=2); p.box(0, 0, .95, .32, .31, .045, PL, 'charcoal', r=.016, seg=2); [bx(p, 0, -.1455, .10 + i * .11, .24, .003, .05, MT, 'charcoal', r=0) for i in range(3)]; bx(p, 0, .1455, .20, .22, .004, .60, 'mat_w2h_beamY', r=.002); p.cyl(.07, .1475, .50, .010, .008, STEEL, 'steel', seg=10, axis='-y'); [p.cyl(sx * .14, sy * .14, .02, .011, .012, STEEL, 'steel', seg=6) for sx in (-1, 1) for sy in (-1, 1)]
    p.box(0, 0, .995, .06, .06, .02, PL, 'black', r=.004, seg=1); p.lathe(0, 0, 1.012, [(0, 0), (.032, 0), (.034, .04), (.026, .07), (0, .078)], 'mat_w2h_lens_amber', seg=14)
    with p.part('boom', pivot=(0, -.19, .86)):
        p.cyl(0, -.145, .86, .060, .05, 'mat_steel', seg=20, axis='y'); p.box(-.02, -.205, .815, .26, .035, .09, 'mat_steel_dark', r=.008, seg=1); n = 9; L = 2.72
        for i in range(n): p.box(-.12 - (i + .5) * L / n, -.205, .823, L / n, .032, .074, MT, 'bone' if i % 2 == 0 else 'darkred', r=.0, seg=1)
        p.box(-.12 - L / 2, -.205, .808, L - .02, .018, .016, RB, r=.004, seg=1); p.box(-.12 - L - .01, -.205, .82, .02, .036, .08, PL, 'black', r=.006, seg=1); p.box(.14, -.205, .80, .12, .06, .12, 'mat_steel_dark', r=.008, seg=1); p.lathe(-1.45, -.222, .86, [(.085, 0), (.085, .004), (0, .005)], MT, 'darkred', 20, axis='y'); bx(p, -1.45, -.2275, .848, .12, .002, .024, MT, 'ivory', r=0)
    p.extra['boom_length'] = 2.85; p.col(0, 0, 0, .34, .34, 1.0)
@prop('wheel_stop')
def _(p):
    """concrete stop, its yellow rubbed off in the middle by thirty years of bumpers"""
    pr = [(-.075, 0), (.075, 0), (.070, .055), (.045, .098), (-.045, .098), (-.070, .055)]; p.prism(0, 0, 0, pr, 1.80, 'mat_w2h_concrete', r=.005, seg=1, axis='x', grain=0); q = [(a * 1.012, b * 1.012 + .0004) for a, b in pr]
    for x, w in ((-.80, .16), (-.52, .10), (.50, .13), (.79, .18)): p.prism(x, 0, 0, q, w, MT, 'mustard', r=0, seg=1, axis='x')
    [p.lathe(s * .66, 0, .0985, [(0, 0), (.020, 0), (.018, .006), (0, .008)], 'mat_rust_metal', seg=10) for s in (-1, 1)]; p.col(0, 0, 0, 1.8, .15, .1)
@prop('bollard')
def _(p):
    """steel bollard with a dent at bumper height and a little bottle green in it"""
    R = .070
    def dent(a, z): return 1 - .22 * math.exp(-((z - .46) / .07) ** 2) * math.exp(-((a + pi / 2 - .4) / .55) ** 2)
    Z = [0, .10, .22, .34, .39, .43, .46, .49, .53, .58, .70, .80, .90, .955, .985, 1.0]; rr = [R] * 12 + [R, R * .96, R * .72, 0]; p.lathe(0, 0, 0, [(.10, 0), (.10, .012), (R + .012, .020), (R, .022)], 'mat_steel_dark', seg=20)
    seg = 20; col = lambda z: None
    for j in range(len(Z) - 1):
        a_, b_ = Z[j], Z[j + 1]; m, c = ('mat_w2h_beamY', None) if int((a_ + .02) / .20) % 2 == 0 else ('mat_w2h_offblack', None); g = lambda i, z, r: (r * dent((2 * pi * i / seg + pi) % (2 * pi) - pi, z) * cos(2 * pi * i / seg), r * dent((2 * pi * i / seg + pi) % (2 * pi) - pi, z) * sin(2 * pi * i / seg), z); p.add([g(i, a_, rr[j]) for i in range(seg)] + [g(i, b_, rr[j + 1]) for i in range(seg)], [[i, (i + 1) % seg, seg + (i + 1) % seg, seg + i] for i in range(seg)], m)
    p.grid(lambda u, v: (lambda a, z: ((R * dent(a, z) + .0012) * cos(a), (R * dent(a, z) + .0012) * sin(a), z))(-pi / 2 + .4 + (u - .5) * (.75 + .2 * sin(v * 9)), .445 + .035 * v + .008 * sin(u * 11)), 8, 3, CP); p.col(0, 0, 0, .16, .16, 1.0)
MATS['mat_w2h_beamY'] = T('paintworn', 'BBA057', smooth=.34, tile=.8)
def cone(q, x, y, z, s=1.0, body=True):
    q.box(x, y, z, .36 * s, .36 * s, .025, RB if body else MT, None if body else 'black', r=.006, seg=1); q.lathe(x, y, z + .02, [(.135 * s, 0), (.035 * s, .62 * s), (.028 * s, .66 * s), (0, .66 * s)], PL, 'orange', 16)
@prop('cones_tarp')
def _(p):
    """trestles and stacked cones under a tarpaulin, roped, bricks on two corners: hiding place in the hollow between the trestles. The tarp is clean on top. Somebody shakes it out"""
    ST = [(-.42, -.90, 6), (.34, -.93, 7), (-.36, .92, 7), (.42, .86, 5)]
    def frame(q):
        for y in (-.50, .46):
            q.box(0, y, .86, 1.10, .09, .05, 'mat_wood_raw', None, r=.004, seg=1); [q.tube([(sx * .46, y + k * .12, 0), (sx * .46, y + k * .02, .86)], .020, 'mat_wood_raw', None, 5) for sx in (-1, 1) for k in (-1, 1)]
        [q.box(x, -.02, .91, .20, 1.22, .025, 'mat_wood_raw', None, r=.003, seg=1) for x in (-.40, -.08, .38)]
        for x, y, n in ST:
            for i in range(n): cone(q, x + .010 * (i % 2), y - .008 * (i % 3), i * .085, .98)
    def solid(q):   # what the cloth feels: smooth, a little larger
        q.box(0, -.02, .02, 1.16, 1.26, .925, RB, None, r=.03, seg=1)
        for x, y, n in ST: q.box(x, y, 0, .43, .43, (n - 1) * .085 + .05, RB, None, r=.02, seg=1), q.lathe(x, y, 0, [(.16, 0), (.155, (n - 1) * .085 + .04), (.075, (n - 1) * .085 + .62), (.05, (n - 1) * .085 + .675), (0, (n - 1) * .085 + .685)], RB, None, 12)
    drape(p, .0, .0, 1.36, 2.70, 3.72, 'mat_w2h_tarp', 54, 74, 3000, 80, uv='1', stiff=16, bend=2.5, thick=.014, hem=0, sm=2, mass=.5, only=('none',), col_extra=solid); frame(p)
    for (x, y, a) in ((-.78, -1.20, 20), (.78, 1.18, -34), (-.86, .30, 80)): p.box(x, y, .012, .21, .10, .065, 'mat_w2h_brick', r=.004, seg=1)
    P = p.parts[p.name]; T_ = [P['v'][i] for f, m in zip(P['f'], P['m']) if m == 'mat_w2h_tarp' for i in f]
    for y0 in (-.42, .44):   # ropes across, lying on the cloth
        nr = lambda f: [v for v in T_ if abs(v.y - y0) < .07 and f(v)]; up = [(x, y0, max((v.z for v in nr(lambda v: abs(v.x - x) < .06)), default=.9) + .010) for x in (-.5 + i / 8 for i in range(9))]
        sd = lambda s: [(s * (max((v.x * s for v in nr(lambda v: abs(v.z - z) < .06 and v.x * s > .4)), default=.62) + .010), y0, z) for z in (.80, .66, .50, .34, .20)]; p.tube(sd(-1)[::-1] + up + sd(1), .0065, 'mat_w2h_linen_oat', None, 5)
    p.extra['cones'] = 'two loose ones belong beside it: traffic_cone'; p.col(0, 0, .88, 1.2, 1.3, .12); [p.col(0, s * 1.0, 0, 1.2, .42, 1.1) for s in (-1, 1)]; [p.col(s * .52, 0, 0, .12, 1.3, .88) for s in (-1, 1)]
MATS['mat_w2h_brick'] = T('concrete', 'A4604A', smooth=.15, tile=1.5)
@prop('park_booth', recenter=False)
def _(p):
    """attendant's booth, hollow: walls 12 cm, doorway 1.1 m in the west wall (Unity -x) near the south end, windows north and east from 1.0 to 2.1 m, one can duck below them. Radio (part `screen_1` = dial), ticket rolls, key board with one empty hook, calendar. Table and stool come from the layout"""
    X, Y, H, t = 1.41, 1.36, 2.60, .12; m = 'mat_w2h_boothwall'; L1 = lambda x0, x1, y0, y1, z0, z1, mat=m, col=None, r=.004: bx(p, (x0 + x1) / 2, (y0 + y1) / 2, z0, x1 - x0, y1 - y0, z1 - z0, mat, col, r=r)
    def Lx(x0, x1, y0, y1, z0, z1, mat=m):   # damp has lifted the paint of the lower metre, above it is only old
        if mat != m: return L1(x0, x1, y0, y1, z0, z1, mat)
        if z0 < 1: L1(x0, x1, y0, y1, z0, min(1.0, z1), m)
        if z1 > 1: L1(x0, x1, y0, y1, max(1.0, z0), z1, 'mat_w2h_boothpaint')
    # Blender: x = -Unity x, y = -Unity z. West wall = Blender +x, east = -x, north = -y, south = +y
    wn0, wn1 = -1.05, 1.05; we0, we1 = -1.0, 1.0; d0, d1 = -.05, 1.05
    Lx(-X, X, -Y, -Y + t, 0, 1.0); Lx(-X, X, -Y, -Y + t, 2.1, H - .10); Lx(-X, wn0, -Y, -Y + t, 1.0, 2.1); Lx(wn1, X, -Y, -Y + t, 1.0, 2.1); Lx(-X, X, Y - t, Y, 0, H - .10)
    Lx(-X, -X + t, -Y + t, Y - t, 0, 1.0); Lx(-X, -X + t, -Y + t, Y - t, 2.1, H - .10); Lx(-X, -X + t, -Y + t, we0, 1.0, 2.1); Lx(-X, -X + t, we1, Y - t, 1.0, 2.1); Lx(X - t, X, -Y + t, d0, 0, H - .10); Lx(X - t, X, d1, Y - t, 0, H - .10); Lx(X - t, X, d0, d1, 2.08, H - .10)
    p.box(0, 0, H - .10, 2 * X + .10, 2 * Y + .10, .10, 'mat_w2h_offwhite', r=.012, seg=1); bx(p, 0, 0, 0, 2 * X - 2 * t, 2 * Y - 2 * t, .012, MT, 'charcoal', r=0); bx(p, 0, 0, H - .112, 2 * X - .24, 2 * Y - .24, .010, 'mat_w2h_offwhite', r=0)
    [bx(p, 0, s * (Y + .002), .0, 2 * X + .006, .012, .13, MT, 'charcoal', r=.002) for s in (-1, 1)]; bx(p, -X - .002, 0, 0, .012, 2 * Y, .13, MT, 'charcoal', r=.002)
    # kerb in yellow and black where cars pass (east side) and at the front
    for i in range(9): bx(p, -X - .085, -Y + .15 + i * .3025, 0, .15, .3025, .14, 'mat_w2h_beamY' if i % 2 else 'mat_w2h_offblack', r=.006)
    fr = 'mat_steel_dark'; gl = 'mat_pane'
    def window(axis, c, a0, a1, z0, z1, n):
        q = lambda a, z, w, h, d=.05, mm=fr, r=.003: (bx(p, a, c, z, w, d, h, mm, r=r) if axis == 'x' else bx(p, c, a, z, d, w, h, mm, r=r)); [q(a0 + (a1 - a0) * i / n, z0, .045, z1 - z0) for i in range(n + 1)]; q((a0 + a1) / 2, z0 - .01, a1 - a0 + .05, .045, .07); q((a0 + a1) / 2, z1 - .035, a1 - a0 + .05, .045); [q(a0 + (a1 - a0) * (i + .5) / n, z0 + .03, (a1 - a0) / n - .04, z1 - z0 - .06, .005, gl, 0) for i in range(n)]
    window('x', -Y + t / 2, wn0, wn1, 1.0, 2.1, 3); window('y', -X + t / 2, we0, we1, 1.0, 2.1, 3)
    bx(p, -X + t + .11, .0, .955, .24, 2.02, .03, 'mat_w2h_oak', r=.004); [p.prism(-X + t + .10, y, .80, [(-.10, .155), (.10, .155), (-.10, 0)], .025, fr, r=0, seg=1) for y in (-.8, 0, .8)]
    [Lx(X - t - .012, X + .012, d - .025, d + .025, 0, 2.10, fr) for d in (d0, d1)]; Lx(X - t - .012, X + .012, d0, d1, 2.06, 2.11, fr)
    # radio on the shelf, playing to nobody
    with p.at(-X + t + .115, -.55, .986, rz=90 + 14):
        p.box(0, 0, 0, .27, .085, .155, PL, 'charcoal', r=.012, seg=2); p.lathe(-.075, -.043, .07, [(.052, 0), (.050, .004), (0, .003)], MT, 'black', 20, axis='y'); [bx(p, -.075, -.0475, .032 + i * .012, .09, .002, .004, STEEL, 'grey', r=0) for i in range(7)]; [p.cyl(.03 + i * .05, -.043, .035, .013, .014, PL, 'grey', seg=12, axis='y') for i in range(3)]; p.tube([(.11, .02, .15), (.17, .03, .42)], .0022, STEEL, 'steel', 4); p.tube([(-.10, 0, .15), (-.09, 0, .185), (.09, 0, .185), (.10, 0, .15)], .006, PL, 'black', 6)
        with p.part('screen_1', pivot=(.06, -.0435, .105)): p.quad(.055, -.0436, .108, .125, .025, 'w2_radio', 'emi_w2h')
    for i, (y, z, a) in enumerate(((.05, .986, 0), (.13, .986, 0), (.09, 1.022, 0))): p.lathe(-X + t + .12, y, z, [(.012, 0), (.040, 0), (.040, .034), (.012, .034)], MT, 'cream', 18); p.lathe(-X + t + .12, y, z, [(.012, .034), (.012, 0)], MT, 'soil', 12)
    p.quad(-X + t + .12, .30, .9875, .06, .11, 'w2_ticket', 'mat_w2h_paper', 'z'); p.lathe(-X + t + .10, .52, .986, [(0, .003), (.036, 0), (.040, .09), (.037, .09), (.034, .006), (0, .006)], GL, 'bone', 16); [p.bar((-X + t + .10 + .012 * k, .52, .99), (-X + t + .10 + .03 * k, .52 + .01 * k, 1.13), .0035, PL, c, 6) for k, c in ((-1, 'navy'), (0, 'darkred'), (1, 'charcoal'))]
    # south wall: board with hooks, rates, calendar, heater
    yb = Y - t; p.box(-.62, yb - .010, 1.42, .56, .02, .42, 'mat_w2h_oak', r=.004, seg=1)
    for i in range(12):
        x, z = -.84 + (i % 6) * .088, 1.72 - (i // 6) * .19; p.tube([(x, yb - .02, z), (x, yb - .035, z - .002), (x, yb - .038, z + .012)], .0022, STEEL, 'brass', 4); 
        if i != 4: p.torus(x, yb - .034, z - .012, .011, .0016, STEEL, 'steel', 10, 4, axis='y'); bx(p, x, yb - .033, z - .062, .009, .002, .040, STEEL, ('steel', 'brass')[i % 2], r=0); (p.cyl(x + .008, yb - .034, z - .055, .013, .003, PL, ('darkred', 'navy', 'bone')[i % 3], seg=10, axis='y') if i % 2 else None)
    card(p, 'w2_rates', .10, yb - .003, 1.58, .30); bx(p, .62, yb - .003, 1.36, .30, .004, .40, MT, 'cream', r=0); [bx(p, .62 - .115 + (i % 7) * .038, yb - .0056, 1.60 - (i // 7) * .042, .028, .001, .030, MT, 'stone' if i < 30 else 'ivory', r=0) for i in range(31)]; bx(p, .62, yb - .0056, 1.67, .26, .001, .07, MT, 'burgundy', r=0)
    p.box(.55, yb - .07, .16, .62, .10, .40, 'mat_w2h_white', r=.010, seg=2); [bx(p, .29 + i * .052, yb - .121, .20, .022, .004, .32, MT, 'charcoal', r=0) for i in range(11)]; p.quad(X + .0008 - .0, -.62, 1.62, .46, .46 / PRN['w2_attendant'][4], 'w2_attendant', 'mat_w2h_prints', 'x'); p.quad(-.98 + 1.8, -Y - .0008, .60, .001, .001, None, MT) if 0 else None
    p.box(0, .0, H - .165, 1.20, .16, .055, 'mat_w2h_white', r=.010, seg=1)
    with p.part('emi_lamp', pivot=(0, 0, H - .17)): p.cyl(-.55, 0, H - .185, .016, 1.10, 'emi_warm', seg=10, axis='x', bev=0)
    p.quad(0, -Y - .0009, 2.29, .80, .80 / PRN['w2_height'][4], 'w2_height', 'mat_w2h_prints') if 0 else p.box(0, -Y - .012, 2.20, .62, .02, .20, PL, 'navy', r=.004, seg=1); p.quad(0, -Y - .0232, 2.30, .56, .56 / PRN['w2_attendant'][4], 'w2_attendant', 'mat_w2h_prints')
    w = lambda x0, x1, y0, y1, z0, z1: p.col((x0 + x1) / 2, (y0 + y1) / 2, z0, x1 - x0, y1 - y0, z1 - z0)
    w(-X, X, -Y, -Y + t, 0, H); w(-X, X, Y - t, Y, 0, H); w(-X, -X + t, -Y, Y, 0, H); w(X - t, X, -Y, d0, 0, H); w(X - t, X, d1, Y, 0, H); w(X - t, X, d0, d1, 2.08, H); w(-X, X, -Y, Y, H - .10, H)
    p.extra.update(place='(40.35, -5, 15.6) yaw 0', doorway='Unity x +1.41 side is east; doorway in the west wall, Unity z -1.05..+.05, 1.1 m wide', screens=['screen_1'])
MATS['mat_w2h_boothpaint'] = M('8C988D', smooth=.40, normal='T_w2_backdrop_N.jpg' if os.path.exists(os.path.join(TEX, 'T_w2_backdrop_N.jpg')) else None, ns=.5, tile=.6, detail=.9); MATS['mat_w2h_boothwall'] = T('paintworn', '9AA79C', smooth=.36, tile=.42)
@prop('ramp_wall', wall=True, recenter=False)
def _(p):
    """the way out, walled up: concrete blocks between the old ramp cheeks, painted over in the grey of the hall. The letters of EXIT are still under the paint, the height sign still hangs, the kerbs and the lane arrow run into the wall"""
    W, H = 6.2, 3.2; y = 0; b = 'mat_w2h_blocks'; c = 'mat_w2h_concrete'; WU = lambda x, z: ((x / 5.5 + .5) * 5.5 * MATS[b]['tiling'], z * MATS[b]['tiling'])
    p.grid(lambda u, v: ((u - .5) * 5.5, .02, H * v), 6, 4, b, metres=(5.5, H))
    for s in (-1, 1): p.box(s * (W / 2 - .18), 0, 0, .36, .30, H, c, r=.012, seg=1, grain=2); [bx(p, s * (W / 2 - .18), -.153, .30 + i * .20, .37, .006, .20, 'mat_w2h_beamY' if i % 2 else 'mat_w2h_offblack', r=0) for i in range(6)]; p.box(s * (W / 2 - .30), -.30, 0, .26, .62, .15, c, r=.02, seg=1, grain=1); [bx(p, s * (W / 2 - .30), -.61 + i * .155 + .078, .150, .262, .155, .003, 'mat_w2h_beamY' if i % 2 else 'mat_w2h_offblack', r=0) for i in range(4)]
    p.box(0, 0, H - .28, W - .7, .26, .28, c, r=.012, seg=1, grain=0); None
    st = lambda pts, m='mat_w2h_blocks_old', o=0: p.add([(x, .0178 - o, z) for x, z in pts], [list(range(len(pts)))], m, uv=[WU(x, z) for x, z in pts])   # old paint, same blocks: E X I T and the arrow, under one coat of grey
    q = lambda x, z, w, h: st([(x, z), (x + w, z), (x + w, z + h), (x, z + h)]); zb, hh, t_ = 1.36, .86, .17
    q(-1.62, zb, t_, hh); [q(-1.62 + t_, z, .38, t_) for z in (zb, zb + (hh - t_) / 2, zb + hh - t_)]
    st([(-.86, zb), (-.66, zb), (-.24, zb + hh), (-.44, zb + hh)]); st([(-.44, zb), (-.24, zb), (-.66, zb + hh), (-.86, zb + hh)], o=.0008); q(-.02, zb, t_, hh); q(.52, zb, t_, hh); q(.34, zb + hh - t_, .18, t_); q(.69, zb + hh - t_, .18, t_)
    q(1.20, zb + .34, .50, .18); st([(1.70, zb + .12), (2.12, zb + .43), (1.70, zb + .74)])
    with p.at(-.35, -.20, H - .56, ry=2.6): p.box(0, 0, 0, 2.5, .05, .30, STEEL, 'grey', r=.006, seg=1); p.quad(0, -.026, .15, 2.46, 2.46 / PRN['w2_height'][4], 'w2_height', 'mat_w2h_prints')
    [p.tube([(-.35 + s * 1.1, -.20, H - .27 + s * -.05), (-.35 + s * 1.1, -.20, H - .02)], .005, STEEL, 'grey', 5) for s in (-1, 1)]; p.tube([(-2.70, -.19, .12), (-2.70, -.19, H - .3)], .035, 'mat_rust_metal', None, 10); [p.box(-2.70, -.17, z, .10, .05, .03, 'mat_steel_dark', r=.004, seg=1) for z in (.5, 1.6, 2.6)]
    r = random.Random(4); [p.box(r.uniform(-2.4, 2.4), -.02 - r.uniform(0, .05), 0, r.uniform(.03, .10), r.uniform(.02, .06), r.uniform(.01, .03), c, r=.003, seg=1) for _ in range(12)]
    p.grid(lambda u, v: ((u - .5) * 5.4, -.005 - .06 * (1 - v) ** 2 * (1 + .5 * nz((u * 14, 0, 0), 1)), .055 * v ** 1.6 + .003), 40, 3, c, metres=(5.4, .1)); p.extra['place'] = '(45.5, -5, 20) yaw 0 or 180, front towards the hall'; p.col(0, .05, 0, W, .30, H)
MATS['mat_w2h_blocks_old'] = dict(MATS['mat_w2h_blocks'], baseColor='C0B493'); MATS['mat_w2h_concrete'] = T('concrete', '8F8D86', smooth=.25, tile=.55)
