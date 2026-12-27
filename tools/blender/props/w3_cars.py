"""Third wave, what stands on the lot in the last hour: Gary's pickup and the small car his mother drives. Front = -y here = +z in the game, origin on the ground in the middle. Same way of building as the wagon of Level P."""
from w3_small import *
from w2_edges import lerpt, strip, seat, CR, DK, CG
from types import SimpleNamespace as NS
RB, OF = 'mat_w2h_rubber', 'mat_w2h_offblack'
MATS.update({'mat_w3_paint_navy': M('31465A', .18, .80, 'T_w3_dull_A.jpg' if 0 else None, None, detail=.75), 'mat_w3_paint_cream': M('CFC6AE', .05, .72, detail=.85), 'mat_w3_paint_mint': M('8FA5A0', .22, .84, detail=.55), 'mat_w3_roadfilm': M('5B5347', smooth=.16, normal='T_rust_N.jpg', ns=.3, tile=1.4, detail=1.0),
 'mat_w3_trim': M('2A2B2D', smooth=.30, normal='T_leather_N.jpg', ns=.35, tile=4.0, detail=.8), 'mat_w3_bedpaint': M('2B3640', .1, .42, normal='T_rust_N.jpg', ns=.8, tile=1.0, detail=1.0), 'mat_w3_seat_grey': F('velour', '66686C', 2.0, s=1.1), 'mat_w3_seat_blue': F('tweed', '7C8796', 2.4), 'mat_w3_lampwarm': M('E8E2D0', .6, .92, detail=.2)})
def side(p, s, A, B, mat, out=1, **k):
    """strip on one flank (s = +1 / -1); A, B are given for +x; out=1: its normal looks away from the car"""
    a, b, c = Vector(A[0]), Vector(A[1]), Vector(B[0]); q = (b - a).cross(c - a)
    if q.length < 1e-9: a, b, c = Vector(A[-2]), Vector(A[-1]), Vector(B[-1]); q = (b - a).cross(c - b)
    fl = (q.x < 0) == (out > 0); m = lambda L: [(s * x, y, z) for x, y, z in L]; strip(p, m(A), m(B), mat, None, fl if s > 0 else not fl, **k)
def skin(p, A, B, mat, out):
    """strip whose normal looks towards `out`, whatever the order of the points"""
    A, B = [Vector(v) for v in A], [Vector(v) for v in B]; k = len(A) // 2; q = Vector((0, 0, 0))
    for i in range(len(A) - 1): q += (A[i + 1] - A[i]).cross(B[i] - A[i]) + (A[i + 1] - B[i + 1]).cross(B[i] - B[i + 1]) * -1
    strip(p, A, B, mat, None, q.dot(Vector(out)) < 0)
def shell(c):
    """fills in what follows from half width by height, plan, top line and arches"""
    c.hw = lambda y, z: (lambda zz: lerpt(c.HZ, zz))(z if z < c.zm else c.zm + (z - c.zm) * (c.belt - c.zm) / (c.ztop(y) - c.zm)) * c.plan(y)
    def arch(y):
        for a in c.AX:
            if abs(y - a) < c.RA: return c.ZC + math.sqrt(c.RA ** 2 - (y - a) ** 2)
        return 0
    def sec(y):
        q = []
        for z in c.ZS: z = z if z < c.zm else c.zm + (z - c.zm) * (c.ztop(y) - c.zm) / (c.belt - c.zm); z = max(z, arch(y)); q.append((c.hw(y, z), (1 if y > 0 else -1) * min(abs(y), c.L - .006 - c.tuck * max(0, (c.zm - z) / (c.zm - c.ZS[0])) ** 1.6), z))
        return q
    c.arch, c.sec = arch, sec; return c
def flank(p, c, s, ys, mats, rows=None):
    S = [c.sec(y) for y in ys]; rg = rows or range(len(c.ZS) - 1)
    for a, b in zip(S, S[1:]):
        run = {}; 
        for i in rg:
            if max(a[i + 1][2] - a[i][2], b[i + 1][2] - b[i][2]) > 1e-4: run.setdefault(mats(i, (a[i][1] + b[i][1]) / 2), []).append(i)
        for m, ii in run.items():
            j = 0
            while j < len(ii):
                k = j
                while k + 1 < len(ii) and ii[k + 1] == ii[k] + 1: k += 1
                side(p, s, a[ii[j]:ii[k] + 2], b[ii[j]:ii[k] + 2], m); j = k + 1
def stations(c, extra, n=20): return sorted({round(v, 4) for v in extra + [a + c.RA * cos(rad(t)) * .9999 for a in c.AX for t in range(0, 181, n)]})
def arches(p, c, mat, deep=.24, lipr=.0095, n=19):
    for s in (-1, 1):
        for a in c.AX:
            q = [(a + c.RA * cos(rad(t)), c.ZC + c.RA * sin(rad(t))) for t in range(-14, 195, n)]; lip = [(s * (c.hw(y, z) + .003), y, z) for y, z in q]; p.tube(lip, lipr, mat, None, 5, caps=False); inn = [(s * (c.hw(y, z) - deep), y, z) for y, z in q]; strip(p, lip, inn, DK, flip=s < 0); p.add(inn + [(s * (c.hw(a, c.ZC) - deep), a, c.ZC)], [[i, i + 1, len(inn)] if s > 0 else [i + 1, i, len(inn)] for i in range(len(inn) - 1)], DK)
def tyre(p, x, y, s, R, w, rim, style, seg=30):
    """round tyre with shoulders and two grooves, standing on the ground, a trace of the load at the foot"""
    z = R - .006; P_ = p.parts.setdefault(p.cur, dict(v=[], f=[], m=[], uv=[], s=[])); n0 = len(P_['v'])
    def add(prof, m, c=None, sg=seg, **k): p.lathe(x, y, z, prof if s > 0 else [(r, -h) for r, h in prof][::-1], m, c, sg, axis='x', **k)
    g = .007; add([(rim, -w), (R - .030, -w - .004), (R - .008, -w + .012), (R, -w + .026), (R, -w * .36), (R - g, -w * .34), (R - g, -w * .26), (R, -w * .24), (R, w * .24), (R - g, w * .26), (R - g, w * .34), (R, w * .36), (R, w - .026), (R - .008, w - .012), (R - .030, w + .004), (rim + (R - rim) * .45, w + .007), (rim + .012, w + .002), (rim, w - .006)], RB)
    for v in P_['v'][n0:]:
        d = v.z
        if d < .05: t = (.05 - d) / .055; v.z = max(.0005, d * (1 - .25 * t) + .002); v.x += s * .010 * t * (1 if (v.x - x) * s > 0 else -1)
    if style == 'steel':   # white steel wheel with holes and a chrome cap
        W = 'mat_w3_paint_cream'; add([(rim + .002, w - .012), (rim - .004, w - .002), (rim - .012, w - .004), (rim - .020, w - .030), (rim - .040, w - .046), (rim * .66, w - .042), (rim * .52, w - .020), (rim * .42, w - .018), (0, w - .018)], W); add([(rim * .40, w - .018), (rim * .38, w + .004), (rim * .30, w + .020), (rim * .14, w + .027), (0, w + .028)], CR, None, 22); add([(rim - .008, -w + .02), (0, -w + .03)][::-1], DK, None, 16)
        for i in range(12):
            a = i * pi / 6; r = rim * .77
            with p.at(x + s * (w - .0425), y + r * cos(a), z + r * sin(a), rx=math.degrees(a)): p.ball(0, 0, 0, .016, DK, None, sc=(.12, .8, 1.25), seg=8, rings=5)
        for i in range(8): a = i * pi / 4 + .2; p.cyl(x + s * (w - .018) - (.012 if s < 0 else 0), y + rim * .47 * cos(a), z + rim * .47 * sin(a), .0085, .012, STEEL, 'steel', seg=6, axis='x', bev=.001)
    else:   # plastic cover with slots, one clip gone
        W = 'mat_w3_hub'; add([(rim + .004, w - .010), (rim + .002, w + .002), (rim - .012, w + .006), (rim * .80, w + .001), (rim * .50, w + .008), (rim * .22, w + .013), (rim * .20, w + .010), (0, w + .012)], W); add([(rim - .008, -w + .02), (0, -w + .03)][::-1], DK, None, 16)
        for i in range(9):
            a = i * 2 * pi / 9; r = rim * .72
            with p.at(x + s * (w + .0025), y + r * cos(a), z + r * sin(a), rx=math.degrees(a)): p.ball(0, 0, 0, .020, DK, None, sc=(.14, 1.45, .58), seg=8, rings=5)
def wheelT(p, x, y, s, R, w, rim, seg=32):
    """wheel that turns: tyre with blocks on the shoulders, painted steel wheel, half cap of chrome"""
    z = R - .006
    def add(prof, m, c=None, sg=seg): p.lathe(x, y, z, prof if s > 0 else [(r, -h) for r, h in prof][::-1], m, c, sg, axis='x')
    g = .010; add([(rim, -w), (R - .036, -w - .004), (R - .010, -w + .012), (R, -w + .028), (R, -w * .36), (R - g, -w * .34), (R - g, -w * .24), (R, -w * .22), (R, w * .22), (R - g, w * .24), (R - g, w * .34), (R, w * .36), (R, w - .028), (R - .010, w - .012), (R - .036, w + .004), (rim + (R - rim) * .45, w + .008), (rim + .012, w + .002), (rim, w - .006)], RB)
    for i in range(26):
        a = i * 2 * pi / 26
        for q in (-1, 1):
            with p.at(x + q * (w - .012), y + (R - .008) * cos(a + q * .06), z + (R - .008) * sin(a + q * .06), rx=math.degrees(a + q * .06)): bx(p, 0, .004, -.022, .030, .016, .044, RB, r=0)
    W = 'mat_w3_steelwheel'; add([(rim + .002, w - .012), (rim - .004, w - .002), (rim - .014, w - .004), (rim - .024, w - .040), (rim - .044, w - .062), (rim * .70, w - .056), (rim * .56, w - .026), (rim * .44, w - .024), (0, w - .024)], W); add([(rim * .42, w - .024), (rim * .41, w + .004), (rim * .34, w + .022), (rim * .16, w + .030), (0, w + .031)], CR, None, 22); add([(rim - .008, -w + .02), (0, -w + .03)][::-1], DK, None, 16)
    for i in range(8):
        a = i * pi / 4; r = rim * .785
        with p.at(x + s * (w - .0585), y + r * cos(a), z + r * sin(a), rx=math.degrees(a)): p.ball(0, 0, 0, .021, DK, None, sc=(.12, .75, 1.4), seg=8, rings=5)
        b = a + .3; p.cyl(x + s * (w - .024) - (.014 if s < 0 else 0), y + rim * .50 * cos(b), z + rim * .50 * sin(b), .010, .014, STEEL, 'steel', seg=6, axis='x', bev=.001)
MATS['mat_w3_hub'] = M('A9ABAD', .7, .60, detail=.9)
def sweep(p, cur, prof, e, zb, mats):
    """bumper: profile (outwards, up) along a plan curve; mats(i) for the band i"""
    cur = [Vector(q) for q in cur]; rows = []
    for o, h in prof:
        row = []
        for i, q in enumerate(cur): t = (cur[min(len(cur) - 1, i + 1)] - cur[max(0, i - 1)]).normalized(); n = Vector((-t.y, t.x, 0)); row.append((q.x + n.x * o, e * (q.y + n.y * o), zb + h))
        rows.append(row)
    for i, (a, b) in enumerate(zip(rows, rows[1:])): strip(p, a, b, mats(i), flip=e > 0)
    for k in (0, -1): f = [r[k] for r in rows]; p.add(f, [list(range(len(f))) if (k == 0) == (e < 0) else list(range(len(f)))[::-1]], mats(0))
    return rows
def curve_(W, Y, back=.40, nose=.05): return cr([(-W, Y - back, 0), (-W * .99, Y - back * .5, 0), (-W * .93, Y - back * .18, 0), (-W * .74, Y - .012, 0), (-W * .38, Y + nose * .75, 0), (0, Y + nose, 0), (W * .38, Y + nose * .75, 0), (W * .74, Y - .012, 0), (W * .93, Y - back * .18, 0), (W * .99, Y - back * .5, 0), (W, Y - back, 0)], 2)
def hug(c, e, y0, z, nose, o=.010):
    """plan of a bumper that lies on the flanks and rolls round the corner"""
    L = c.L; R = [(c.hw(e * y, z) + o, y, 0) for y in (y0, (y0 + L - .13) / 2, L - .13)]; k = c.hw(e * (L - .09), z); R += [(k - .012, L - .062, 0), (k - .060, L - .014, 0), (k * .74, L + nose * .45, 0), (k * .38, L + nose * .88, 0)]; return cr([(-x, y, z_) for x, y, z_ in R] + [(0, L + nose, 0)] + R[::-1], 2)
def pane(p, f, nu, nv, frame=.010, edge=6, fm=None):
    """glass from a surface function with its rubber round it"""
    p.grid(f, nu, nv, CG); L = [f(i / edge, 0) for i in range(edge)] + [f(1, i / 3) for i in range(3)] + [f(1 - i / edge, 1) for i in range(edge)] + [f(0, 1 - i / 3) for i in range(3)]; p.tube(L, frame, fm or RB, None, 5, closed=True)
def hood_(p, c, ys, k, mat):
    top = lambda y: [(c.hw(y, c.ztop(y) - .02) * a, y, c.ztop(y) - .02 + dz) for a, dz in k]; H_ = [top(y) for y in ys]
    for a, b in zip(H_, H_[1:]): f = lambda L: [(-x, y, z) for x, y, z in L]; strip(p, a, b, mat, flip=True); strip(p, f(a), f(b), mat)
    return top
def wiper(p, name, piv, tip, n):
    """rests at the foot of the glass; pivot = its axle. n = normal of the glass"""
    with p.part(name, pivot=piv):
        a, b = Vector(piv), Vector(tip); n = Vector(n).normalized(); d = (b - a).normalized(); m = a + (b - a) * .56; p.tube([a + n * .008, a + d * .05 + n * .022, m + n * .020], [.0065, .0055, .004], DK, None, 6); q = (b - a).length * .44; p.tube([m - d * q * .95 + n * .009, m + n * .012, m + d * q + n * .009], .0048, DK, None, 5); p.cyl(a.x, a.y, a.z - .006, .010, .022, DK, seg=10, bev=.002)
def steering(p, x, y, z, r=.185, rx=62, col=.21):
    "both cars have the wheel at the same place for whoever sits in them: .345 in front of the hips and .235 above, radius .182, so that one way of sitting (sit_drive) holds both"
    with p.at(x, y, z, rx=-rx): p.torus(0, 0, 0, r, .0135, DK, None, 26, 6); p.lathe(0, 0, -.035, [(0, 0), (.055, 0), (.062, .02), (.050, .042), (0, .046)], OF, None, 16); [p.box(q * r * .52, 0, -.012, r * .86, .034, .014, OF, r=.004, seg=1) for q in (-1, 1)]; p.box(0, r * .52, -.012, .034, r * .86, .014, OF, r=.004, seg=1); p.cyl(0, 0, -.03 - col, .030, col, OF, seg=8, bev=0)
# ================================================================== the small car
@prop('car_mom', recenter=False, weld='mat_w3_paint')
def _(p):
    """a small hatchback, twenty years old, kept: a dent in the wing, one hub cap that does not match, a rosary of parking stubs behind the glass, his baby shoe on the mirror. She has driven here in slippers.
    Parts: `door_l` driver's door, hinge in front (yaw +62 = open); `boot` tailgate, hinge at the roof; `wiper_l`, `wiper_r`; `lamp_head`, `lamp_tail` = lamps, dead material until they get `emi_white` / `emi_red`"""
    PT, TR = 'mat_w3_paint_mint', 'mat_w3_trim'; L = 1.86
    c = shell(NS(L=L, HZ=[(.20, .735), (.30, .782), (.42, .802), (.60, .810), (.76, .800), (.86, .780), (.905, .760)], plan=lambda y: 1 - .19 * max(0, (-1.30 - y) / .56) ** 2.3 - .11 * max(0, (y - 1.35) / .5) ** 2.3, ztop=lambda y: .905 - .185 * max(0, (-.86 - y) / 1.0) ** 1.6, belt=.905, zm=.50, ZS=[.20, .31, .42, .50, .62, .76, .85, .905], AX=(-1.21, 1.20), RA=.338, ZC=.285, tuck=.10))
    dy0, dy1 = -.80, .235; st = stations(c, [-L + .07, -1.70, -1.60, -.935, dy0, -.5, -.15, dy1, .60, .84, 1.56, 1.66, 1.76, 1.82, L]); lower = lambda i, y: TR if i < 2 else PT; Yd = [y for y in st if dy0 <= y <= dy1]; Yf = [y for y in st if y <= dy0]; Yr = [y for y in st if y >= dy1]
    for s in (-1, 1): flank(p, c, s, Yf, lower); flank(p, c, s, Yr, lower)
    flank(p, c, -1, Yd, lower)
    K = ((1, 0), (.985, .015), (.95, .026), (.88, .032), (.62, .044), (.30, .053), (0, .055)); hy = [y for y in st if y <= -.79]; hood_(p, c, hy, K, PT); cab = [y for y in st if y >= -.94]; arches(p, c, TR, .22, .011)
    sh = lambda y, k: (.745 * c.plan(y), y, .940) if k else (c.hw(y, .905), y, .905)
    for s in (-1, 1): ys = [y for y in cab if s < 0 or y >= dy1]; side(p, s, [sh(y, 0) for y in ys], [sh(y, 1) for y in ys], PT)
    # nose: the wing ends before the corner, the face rolls round it
    yn = -L + .07; zt = c.ztop(yn) - .02; h0 = c.hw(yn, zt); fw = lambda x, h: yn - .128 * max(0, 1 - min(1, abs(x) / h) ** 3.6) ** .5; fy = lambda x: fw(x, c.hw(yn, .62)); hz = lambda x: lerpt([(0, .055), (.30, .053), (.62, .044), (.88, .032), (.95, .026), (.985, .015), (1, 0)], min(1, abs(x) / h0)); T = [-1, -.998, -.985, -.955, -.90, -.80, -.62, -.40, -.20, 0]; T = T + [-t for t in T[:-1]][::-1]
    zz = (.44, .50, .56, .64, zt); [strip(p, [(t * c.hw(yn, a), fw(t * c.hw(yn, a), c.hw(yn, a)), a) for t in T], [(t * c.hw(yn, b), fw(t * c.hw(yn, b), c.hw(yn, b)), b) for t in T], PT) for a, b in zip(zz, zz[1:])]
    N_ = [[(t * h0, yn + (fw(t * h0, h0) - yn) * k, zt + hz(t * h0) * q) for t in T] for k, q in ((1, 0), (.985, .30), (.93, .62), (.80, .86), (.55, .97), (0, 1))]; [strip(p, a, b, PT) for a, b in zip(N_, N_[1:])]
    p.grid(lambda u, v: ((2 * u - 1) * .335, fy((2 * u - 1) * .335) - .005, .575 + .070 * v + .010 * (1 - (2 * u - 1) ** 2) * (2 * v - 1)), 10, 1, DK); [p.tube([(x, fy(x) - .010, z + .010 * (1 - (x / .335) ** 2) * k) for x in [-.33 + .066 * i for i in range(11)]], .0048, TR, None, 5) for z, k in ((.592, -.6), (.610, 0), (.628, .6))]; p.lathe(0, fy(0) - .012, .610, [(.034, 0), (.032, .006), (0, .008)], CR, None, 20, axis='-y') if 0 else p.lathe(0, fy(0) - .008, .610, [(.034, 0), (.032, .008), (0, .010)], CR, None, 20, axis='y')
    LX = (.375, .672); lamp = lambda s, o, a=0, b=1: (lambda u, v: (s * (LX[0] + (LX[1] - LX[0]) * u), fy(LX[0] + (LX[1] - LX[0]) * u) + 0 - o - .006 * sin(pi * u) * sin(pi * v), .552 + .012 * u + (.112 - .010 * u) * v))
    with p.part('lamp_head', pivot=(0, -L, .61)): [p.grid((lambda f: lambda u, v: f(.06 + .62 * u, .10 + .80 * v))(lamp(s, .002)), 5, 3, 'mat_w3_lampwarm', flip=s < 0) for s in (-1, 1)]
    for s in (-1, 1):
        g = lamp(s, .006); p.grid(lambda u, v: g(.72 * u, v), 6, 3, 'mat_w2h_headglass', flip=s < 0); p.grid(lambda u, v: g(.735 + .265 * u, v), 5, 3, 'mat_w2h_lens_amber', flip=s < 0); p.tube([V(*g(u, v)) + V(0, .004, 0) for u, v in [(i / 8, 0) for i in range(8)] + [(1, 0), (1, .5)] + [(1 - i / 8, 1) for i in range(8)] + [(0, 1), (0, .5)]], .0062, TR, None, 5, closed=True)
    pr = [(-.05, 0), (-.012, .0), (.022, .018), (.034, .050), (.036, .098), (.030, .108), (.030, .128), (.036, .138), (.030, .190), (.004, .216), (-.05, .220)]
    for e, yy, zb in ((-1, L - .012, .245), (1, L - .012, .262)): sweep(p, hug(c, e, 1.562, zb + .10, .044), pr, e, zb, lambda i: DK if i == 5 else TR)
    p.quad(0, -L - .0885, .300, .30, .30 / R_('w3_plate_mom'), 'w3_plate_mom', TG, '-y'); [p.cyl(s * .56, -L + .004, .300, .036, .020, 'mat_w2h_lens_clear', seg=14, axis='y', bev=.004) for s in (-1, 1)]
    for e in (-1, 1): p.grid(lambda u, v: ((2 * u - 1) * .70, e * (L - .03 - .16 * (1 - v) + .03 * (1 - (2 * u - 1) ** 2)), .185 + .075 * v), 8, 1, DK, flip=e > 0)
    # ---- greenhouse
    G = lambda yb, yt, v: Vector(((.745 + (.565 - .745) * v ** 1.08) * (1 - (1 - c.plan(yb)) * (1 - v) ** .7 * (yb > 0)), yb + (yt - yb) * v, .935 + (1.362 - .935) * v)); cols = [(-.93, -.36, PT), (-.80, -.275, CG), (.205, .175, OF), (.265, .230, CG), (1.045, .900, PT), (1.40, 1.108, PT), (1.70, 1.285, None)]; V5 = (0, .05, .5, .93, 1)
    for s in (-1, 1):
        for ci, ((a, cc, m), (b, d, _)) in enumerate(zip(cols, cols[1:])):
            ctx = p.part('door_l', pivot=(.765, dy0, .55)) if s > 0 and ci == 1 else None
            if ctx: ctx.__enter__()
            for k in range(4):
                mm = PT if (k in (0, 3) or m == PT) else m
                if m == CG and k in (1, 2): continue
                side(p, s, [G(a, cc, V5[k]), G(b, d, V5[k])], [G(a, cc, V5[k + 1]), G(b, d, V5[k + 1])], mm); i_ = Vector((.018, 0, 0)); side(p, s, [G(a, cc, V5[k]) - i_, G(b, d, V5[k]) - i_], [G(a, cc, V5[k + 1]) - i_, G(b, d, V5[k + 1]) - i_], OF, out=-1)
            if m == CG:
                o = Vector((.009, 0, 0)); mid = lambda v: G((a + b) / 2, (cc + d) / 2, v); side(p, s, [G(a, cc, .05) - o, mid(.05) - o * .5, G(b, d, .05) - o], [G(a, cc, .93) - o, mid(.93) - o * .5, G(b, d, .93) - o], CG); p.tube([Vector((v.x * s, v.y, v.z)) for v in (G(a + .012, cc + .012, .065), G(b - .012, d - .010, .065), G(b - .012, d - .010, .915), G(a + .012, cc + .012, .915))], .0075, RB, None, 4, closed=True)
            if ctx: ctx.__exit__()
    yf, yr = -.36, 1.285; rz = lambda u, v: 1.362 + .046 * (1 - abs(2 * u - 1) ** 2.4) * (.50 + .50 * sin(pi * min(1, max(0, v * .86 + .08)))); rf = lambda u, v: ((2 * u - 1) * .565 * (1 - .02 * v), yf + (yr - yf) * v - .055 * (1 - (2 * u - 1) ** 2) * (1 - v) ** 4 + .030 * (1 - (2 * u - 1) ** 2) * v ** 6, rz(u, v)); p.grid(rf, 12, 7, PT); strip(p, [(x, y - .012 - .02 * (1 - (x / .57) ** 2), z - .028) for x, y, z in (rf(i / 10, 0) for i in range(11))], [rf(i / 10, 0) for i in range(11)], PT); p.grid(lambda u, v: ((2 * u - 1) * .55, yf + .02 + (yr - yf - .04) * v, 1.348), 2, 2, 'mat_w2h_offwhite', flip=True)
    ws = lambda u, v: ((2 * u - 1) * (.722 + (.548 - .722) * v), -.905 + (-.352 + .905) * v - (.125 - .065 * v) * (1 - (2 * u - 1) ** 2), .938 + (1.376 - .938) * v); pane(p, ws, 9, 4); strip(p, [((2 * i / 10 - 1) * .755, -.965 - .075 * (1 - (2 * i / 10 - 1) ** 2), .935 + .026 * (1 - (2 * i / 10 - 1) ** 2)) for i in range(11)], [ws(i / 10, 0) for i in range(11)], DK, flip=True); n = (Vector(ws(.5, 1)) - Vector(ws(.5, 0))).cross(Vector((-1, 0, 0))).normalized(); n = n if n.y < 0 else -n
    for nme, a, b in (('wiper_l', (.50, .03), (.045, .055)), ('wiper_r', (.985 - .5, 0), (0, 0))) if 0 else ():
        pass
    q = Vector(ws(.86, .0)) + n * .012; wiper(p, 'wiper_l', q, Vector(ws(.40, .045)) + n * .010, n); q = Vector(ws(.42, .0)) + n * .012; wiper(p, 'wiper_r', q, Vector(ws(.075, .055)) + n * .010, n)
    # ---- details of both flanks
    def P2(s, y, z, o=.0012):
        "a point on the sheet metal as it is meshed (the plan between two stations is straight, and a line drawn on the ideal curve sinks into it)"
        b = max(1, min(len(st) - 1, next((i for i, v in enumerate(st) if v >= y), len(st) - 1))); y0, y1 = st[b - 1], st[b]; k = max(0, min(1, (y - y0) / (y1 - y0))); X = [lerpt([(q[2], q[0]) for q in dict((round(q[2], 5), q) for q in c.sec(yy)).values()], z) for yy in (y0, y1)]
        return (s * (X[0] + (X[1] - X[0]) * k + o), y, z)
    def fine(L, m=6): return [tuple(a + (b - a) * i / m for a, b in zip(u, v)) for u, v in zip(L, L[1:]) for i in range(m)] + [L[-1]]
    for s in (-1, 1):
        for y in (dy0, dy1):
            if s < 0: p.tube([P2(s, *q) for q in fine([(y, z) for z in (.245, .40, .55, .72, .895)])], .0036, DK, None, 4, caps=False)
        p.tube([P2(s, y, z) for y, z in ((.925, .885), (.915, .76), (.885, .66), (.850, .60), (.79, .52), (.76, .40), (.755, .245))], .0036, DK, None, 4, caps=False) if 0 else p.tube([P2(s, *q) for q in fine(((.990, .895), (.985, .78), (.94, .66), (.870, .575)))], .0036, DK, None, 4, caps=False)
        if s < 0: p.tube([P2(s, y, .243) for y in Yd], .0036, DK, None, 4, caps=False)
        p.tube([P2(s, y, .243) for y in Yr if y < .86], .0036, DK, None, 4, caps=False); p.box(s * (c.hw(.36, .80) + .005), .345, .795, .016, .125, .030, TR, r=.006, seg=1)
        for ys in ([y for y in st if -.86 <= y <= dy0 + .001] + ([] if s > 0 else [y for y in st if dy0 < y < dy1]), [y for y in st if dy1 <= y <= .845], [y for y in st if y >= 1.545]):
            if len(ys) > 1: side(p, s, [(c.hw(y, .535) + .004, y, .520) for y in ys], [(c.hw(y, .565) + .010, y, .545) for y in ys], TR); side(p, s, [(c.hw(y, .565) + .010, y, .545) for y in ys], [(c.hw(y, .565) + .004, y, .572) for y in ys], TR)
        p.tube([(s * .545 * 1.02, y, 1.372) for y in (-.33, .4, 1.22)], .007, RB, None, 4)
        with (p.part('door_l', pivot=(.765, dy0, .55)) if s > 0 else p.at()): p.tube([(s * .755, -.705, .955), (s * .815, -.700, .985)], .018, TR, None, 7); p.box(s * .862, -.692, .935, .150, .070, .105, TR, r=.024, seg=2); p.quad(s * .862, -.6555, .988, .122, .078, None, 'mat_w2h_mirror', 'y')
    p.lathe(-(c.hw(1.42, .80) - .002), 1.42, .80, [(0, -.006), (.056, -.005), (.059, 0)], PT, None, 18, axis='x')
    # dent in the left front wing (a shopping cart, some winter), scrape
    for i in range(3): p.tube([P2(1, -1.02 + .07 * j + .012 * i, .665 + .018 * i + .006 * j, .0012) for j in range(4)], .0016, 'mat_w3_roadfilm', None, 3)
    # ---- driver's door
    with p.part('door_l', pivot=(.765, dy0, .55)):
        flank(p, c, 1, Yd, lower); side(p, 1, [sh(y, 0) for y in Yd], [sh(y, 1) for y in Yd], PT); side(p, 1, [(c.hw(y, .535) + .004, y, .520) for y in Yd], [(c.hw(y, .565) + .010, y, .545) for y in Yd], TR); side(p, 1, [(c.hw(y, .565) + .010, y, .545) for y in Yd], [(c.hw(y, .565) + .004, y, .572) for y in Yd], TR); p.box(c.hw(.12, .80) + .005, .105, .795, .016, .125, .030, TR, r=.006, seg=1)
        I = lambda y, z: (c.hw(y, max(.25, z)) - .075, y, z); rows = [.225, .45, .70, .93]; [side(p, 1, [I(y, a) for y in Yd], [I(y, b) for y in Yd], 'mat_w3_seat_grey' if j == 1 else TR, out=-1) for j, (a, b) in enumerate(zip(rows, rows[1:]))]
        for y, d in ((dy0 + .002, -1), (dy1 - .002, 1)): A = [(c.hw(y, z), y, z) for z in (.225, .42, .60, .76, .90, .938)]; B = [(x - .075, yy, z) for x, yy, z in A]; strip(p, A, B, PT, flip=d < 0)
        strip(p, [(c.hw(y, .22), y, .225) for y in Yd], [(c.hw(y, .22) - .075, y, .225) for y in Yd], PT, flip=False); strip(p, [(.745 * c.plan(y), y, .940) for y in Yd], [(.745 * c.plan(y) - .075, y, .930) for y in Yd], OF, flip=True); p.box(c.hw(-.2, .6) - .105, -.18, .640, .060, .46, .048, TR, r=.018, seg=2); p.box(c.hw(-.2, .3) - .100, -.30, .27, .050, .52, .13, TR, r=.012, seg=1); p.tube([(.695, -.42, .60), (.672, -.42, .602), (.670, -.375, .590)], .0065, DK, None, 6); bx(p, .690, -.50, .765, .014, .075, .026, CR, r=.004)
        [bx(p, .745, dy0 - .006, z, .030, .040, .050, STEEL, 'steel', r=.002) for z in (.36, .74)]
    # opening behind that door
    for y, d in ((dy0 - .004, 1), (dy1 + .004, -1)): A = [(c.hw(y, z) - .004, y, z) for z in (.215, .42, .60, .76, .90, .938)]; strip(p, A, [(x - .10, yy, z) for x, yy, z in A], OF, flip=d < 0)
    p.box(.690, (dy0 + dy1) / 2, .195, .12, dy1 - dy0, .040, PT, r=.008, seg=1); p.box(-.690, (dy0 + dy1) / 2, .195, .12, dy1 - dy0, .040, OF, r=.006, seg=1)
    # ---- rear: strips with lamps, tailgate
    ry = L - .004; gy = lambda x: ry + .048 * max(0, 1 - (x / .80) ** 2) ** .5
    bx_ = lambda z, k=0: c.hw(L - .006, z) - k
    def ty(x, z): t = max(0, min(1, (abs(x) - .63) / (bx_(z) - .63))); return gy(x) + (L - .004 - gy(x)) * t ** 3 - .06 * max(0, z - .80) * 0
    def band(a, k, z0, z1, m, o=0, nu=6):
        for s in (-1, 1): p.grid(lambda u, v: (lambda z: (lambda x: (s * x, ty(x, z) + o * (1 - .6 * u ** 6), z))(a + (bx_(z, k) - a) * (1 - (1 - u) ** 1.5)))(z0 + (z1 - z0) * v), nu, 2, m, flip=s > 0)
    band(.560, 0, .44, .905, PT); band(.590, .008, .600, .760, 'mat_w2h_lens_red', .010); band(.590, .008, .760, .815, 'mat_w2h_lens_amber', .011); band(.590, .008, .815, .855, 'mat_w2h_lens_clear', .010)
    with p.part('lamp_tail', pivot=(0, L, .68)): band(.602, .045, .615, .745, 'mat_w2h_lens_red', .0125, 3)
    tz0, tz1, ty0, ty1 = .945, 1.372, ry - .018, 1.292; g_ = lambda s, v: Vector((s * (.590 + (.540 - .590) * v), ty0 + (ty1 - ty0) * v, tz0 + (tz1 - tz0) * v))
    for s in (-1, 1):   # the corner between side glass and tailgate, rolled
        VV = (0, .2, .5, .8, 1); e_ = [(lambda q: Vector((q.x * s, q.y, q.z)))(G(1.70, 1.285, v)) for v in VV]; t_ = [g_(s, v) for v in VV]; pv = e_
        for k in (.34, .68, 1): cu = [a.lerp(b, k) + Vector((s * .8, .6, 0)) * (.055 * (1 - v) + .010) * k * (1 - k) * 4 * .8 for a, b, v in zip(e_, t_, VV)]; skin(p, pv, cu, PT, (s, .7, .4)); pv = cu
        strip(p, t_, [v + Vector((0, -.08, -.02)) for v in t_], OF, flip=s < 0)
        lo = [Vector((s * c.hw(1.70, .905), 1.70, .905)), Vector((s * c.hw(1.80, .905), 1.80, .905)), Vector((s * (bx_(.905) - .004), L - .010, .905)), Vector((s * .64, ty(.64, .905), .905)), Vector((s * .56, ty(.56, .905), .905))]; hi = [e_[0]] + [e_[0].lerp(t_[0], k) + Vector((s * .8, .6, 0)) * .052 * k * (1 - k) * 4 for k in (.34, .68)] + [t_[0], t_[0] + Vector((-s * .03, .004, 0))]; skin(p, lo, hi, PT, (s * .3, .3, 1))
    with p.part('boot', pivot=(0, ty1 - .010, tz1 + .006)):
        p.grid(lambda u, v: ((2 * u - 1) * .552, gy((2 * u - 1) * .552) + .003 + .008 * sin(pi * v), .470 + .475 * v), 10, 4, PT, flip=True); rg = lambda u, v, o=0: (V((2 * u - 1) * (.585 + (.535 - .585) * v), 0, 0) + V(0, gy((2 * u - 1) * .55) + .003 + (ty1 - ry - .040) * v + o, .945 + (tz1 - .945) * v)); pr2, pv = [0, .075, .925, 1], [0, .10, .90, 1]
        for i in range(3):
            for j in range(3): p.grid(lambda u, v: rg(pr2[i] + (pr2[i + 1] - pr2[i]) * u, pv[j] + (pv[j + 1] - pv[j]) * v, -.006 if (i, j) == (1, 1) else 0), 8 if i == 1 else 1, 2 if j == 1 else 1, CG if (i, j) == (1, 1) else PT, flip=True)
        p.tube([rg(u, v) for u, v in ((.08, .105), (.3, .105), (.5, .105), (.7, .105), (.92, .105), (.92, .5), (.92, .895), (.7, .895), (.5, .895), (.3, .895), (.08, .895), (.08, .5))], .0075, RB, None, 5, closed=True); p.grid(lambda u, v: ((2 * u - 1) * .53, ry - .045, .485 + .45 * v), 2, 2, TR); [strip(p, [rg((1 + s) / 2, v) for v in (0, .5, 1)], [rg((1 + s) / 2, v) + V(-s * .012, -.04, -.004) for v in (0, .5, 1)], OF, flip=s < 0) for s in (-1, 1)]
        yy = gy(0) + .0125; p.quad(0, yy, .665, .30, .30 / R_('w3_plate_mom'), 'w3_plate_mom', TG, 'y'); p.box(0, yy - .004, .752, .40, .030, .030, TR, r=.008, seg=1); p.quad(-.375, gy(.375) + .0125, .845, .150, .150 / R_('w3_badge_mom'), 'w3_badge_mom', TG, 'y'); p.cyl(0, yy - .008, .815, .014, .010, CR, seg=12, axis='-y', bev=0); q = [rg(.5, .10) + V(0, .012, 0), rg(.5, .12) + V(0, .024, .004), rg(.28, .22) + V(0, .012, 0)]; p.tube(q, .0052, DK, None, 5); [p.tube([(s * .5535, gy(.553) + .002, z) for z in (.475, .70, .94)], .0034, DK, None, 4) for s in (-1, 1)]
    p.grid(lambda u, v: ((2 * u - 1) * .56, ry - .02 + .05 * v, .466), 2, 1, PT)
    # ---- inside
    vel = 'mat_w3_seat_grey'; bx(p, 0, .02, .215, 1.38, 1.86, .03, 'mat_w2h_carpet', r=0); p.box(0, 1.36, .455, 1.16, .80, .022, 'mat_w2h_carpet', r=.004, seg=1)
    for s in (-1, 1):
        if s < 0: p.quad(s * .705, -.28, .58, 1.02, .70, None, TR, 'x'); p.box(s * .690, -.18, .640, .060, .46, .048, TR, r=.018, seg=2)
        p.quad(s * .700, .72, .58, .98, .70, None, TR, '-x' if s > 0 else 'x'); p.box(s * .640, 1.38, .465, .10, .62, .46, TR, r=.02, seg=1)
    p.grid(lambda u, v: ((2 * u - 1) * .705, lerpt([(0, -.90), (.30, -.76), (.52, -.61), (.72, -.555), (1, -.60)], v), lerpt([(0, .925), (.30, .945), (.52, .915), (.72, .83), (1, .53)], v)), 8, 9, TR); DX = .335
    with p.at(DX, -.590, .850, rx=-16): p.quad(0, 0, .020, .30, .30 / R_('w3_dash_mom'), 'w3_dash_mom', TG, 'y'); p.box(0, -.035, .066, .35, .13, .022, TR, r=.009, seg=2)
    p.box(0, -.560, .60, .235, .050, .22, TR, r=.012, seg=1); p.quad(0, -.5335, .770, .150, .040, 'w3_radio', TG, 'y'); [p.cyl(q * .062, -.534, .700, .015, .012, OF, seg=12, axis='-y', bev=.002) for q in (-1, 0, 1)]; steering(p, DX, -.465, .835, .182, 62, .16)
    p.box(0, -.10, .245, .17, .60, .16, TR, r=.025, seg=1); p.tube([(0, -.30, .40), (0, -.315, .52)], .008, STEEL, 'steel', 6); p.ball(0, -.315, .535, .023, DK, seg=10, rings=6); p.tube([(.055, .02, .41), (.055, -.13, .47)], .012, DK, None, 7)
    [seat(p, q * DX, -.12, .34, vel, w=.47, back=.54) for q in (-1, 1)]; puff(p, 0, .62, .34, 1.18, .46, .15, vel, r=.05, crown=.012, n=3, arc=1)
    with p.at(0, .86, .46, rx=-16): puff(p, 0, 0, 0, 1.18, .12, .46, vel, r=.05, crown=0, n=3, bulge=.008, arc=1)
    # what lies about: her handbag, a folded blanket on the back seat, the thermos, a sticker of the garage, the little shoe
    p.box(-DX, -.16, .505, .28, .17, .19, 'mat_leather_tan', r=.045, seg=3); p.tube(cr([(-DX - .10, -.16, .66), (-DX - .07, -.15, .80), (-DX + .07, -.15, .80), (-DX + .10, -.16, .66)], 4), .0085, 'mat_leather_tan', None, 7); [p.box(.26, .60, .495 + i * .036, .42 - .02 * i, .33, .038, 'mat_plaid', r=.016, seg=2) for i in range(3)]
    p.lathe(0, -.445, .405, [(0, 0), (.034, 0), (.035, .02), (.035, .17), (.030, .185), (.030, .19), (.032, .192), (.032, .24), (0, .243)], GL, 'burgundy', 16); q = Vector(ws(.90, .84)); 
    with p.at(q.x - .012, q.y + .014, q.z, rx=50): p.quad(0, 0, 0, .062, .045, 'w3_oil', TG, 'y')
    m = Vector(ws(.5, .90)) + V(0, .055, -.005); p.box(m.x, m.y, m.z - .035, .20, .030, .058, OF, r=.012, seg=2); p.quad(m.x, m.y + .0155, m.z - .006, .18, .044, None, 'mat_w2h_mirror', 'y'); p.tube([m + V(0, -.012, .015), m + V(0, -.030, .045)], .008, OF, None, 6)
    p.tube([m + V(.03, .01, -.035), m + V(.031, .012, -.10)], .0010, MT, 'cream', 4)
    with p.at(m.x + .031, m.y + .012, m.z - .145, rz=35, rx=24): loft(p, [(.016, .036, 0, 2.4), (.018, .038, .008, 2.4), (.017, .034, .018, 2.3), (.014, .018, .030, 2, 0, .012), (.0145, .017, .040, 2, 0, .013)], 'mat_leather_tan', n=14, caps=(True, False))
    # ---- underneath
    p.quad(0, -.05, .200, 1.42, 1.75, None, DK, '-z'); p.quad(0, 1.45, .27, 1.05, .82, None, DK, '-z'); p.quad(0, -1.45, .245, 1.05, .80, None, DK, '-z'); p.tube(cr([(.16, -1.1, .20), (.18, -.2, .185), (.18, .7, .19), (.30, 1.3, .21), (.46, 1.72, .215), (.47, L + .035, .215)], 2), .021, 'mat_w2h_exhaust', None, 7); p.cyl(.38, 1.42, .205, .070, .34, 'mat_w2h_exhaust', seg=10, axis='x', sq=.7, bev=0) if 0 else p.box(.30, 1.52, .165, .46, .17, .11, 'mat_w2h_exhaust', r=.04, seg=2); [p.tube([(-.64, a, .27), (.64, a, .27)], .026, DK, None, 6) for a in c.AX]
    for i, a in enumerate(c.AX):
        for s in (-1, 1): tyre(p, s * .700, a, s, .287, .084, .182, 'cover' if (i, s) != (1, -1) else 'steel')
    nu = lambda v: [round(-v[0], 3), round(v[2], 3), round(-v[1], 3)]
    p.extra.update(door_l='yaw about its pivot, +62 = wide open', boot='rotate about local x, 78 degrees, away from the car', wiper_axis=nu(n), wiper_sweep=95, off_until_on=dict(lamp_head='emi_white', lamp_tail='emi_red'), lamps=[[-.50, .61, 1.93], [.50, .61, 1.93]], seats=[[-DX, .50, .12], [DX, .50, .12]])
    p.col(0, -1.36, .20, 1.56, 1.00, .66); p.col(0, .02, .18, 1.56, 1.8, .26); p.col(-.76, .4, .2, .10, 2.4, .74); p.col(.76, 1.04, .2, .10, 1.6, .74); p.col(0, .46, 1.34, 1.12, 1.66, .07); p.col(0, 1.76, .24, 1.5, .24, .70); p.col(0, -.60, .5, 1.4, .3, .44); p.col(0, .25, .34, 1.3, 1.2, .22)

# ================================================================== Gary's pickup
MATS.update({'mat_w3_diamond': M('9A9D9E', .85, .50, normal='T_w2_cord_N.jpg', ns=.8, tile=9.0, detail=.35), 'mat_w3_vinyl': M('3B3A3C', smooth=.42, normal='T_leather_N.jpg', ns=.6, tile=3.0, detail=.9), 'mat_w3_cone': M('D8511C', smooth=.35, detail=.8), 'mat_w3_steelwheel': M('D9D6CB', .1, .55, normal='T_rust_N.jpg', ns=.25, tile=1.5, detail=1.0)})
@prop('truck', recenter=False, weld='mat_w3_paint')
def _(p):
    """the caretaker's pickup of the mall: two colours, seventeen winters, magnetic sign on both doors, amber light on the roof with its cable through the window, bed full of what a man needs who repairs everything himself.
    Parts: `door_l` (yaw +60 = open), `tailgate` (hinge below), `wheel_fl/fr/rl/rr` (turn about local x), `beacon` (turns about y; dead until it gets `emi_amber`), `lamp_head`, `lamp_tail`"""
    NV, CM, RF = 'mat_w3_paint_navy', 'mat_w3_paint_cream', 'mat_w3_roadfilm'; L = 2.60; VI = 'mat_w3_vinyl'
    c = shell(NS(L=L, HZ=[(.40, .925), (.47, .955), (.60, .980), (.78, .988), (.95, .975), (1.02, .955), (1.07, .925)], plan=lambda y: 1 - .040 * max(0, (-1.7 - y) / .8) ** 2, ztop=lambda y: 1.07 - .075 * max(0, (-.95 - y) / 1.6) ** 1.5, belt=1.07, zm=.60, ZS=[.40, .47, .60, .615, .78, .925, .94, 1.02, 1.07], AX=(-1.66, 1.52), RA=.455, ZC=.40, tuck=.03))
    dy0, dy1, cb, b0 = -.84, .345, .60, .650; yn = -L + .055; st = stations(c, [yn, -2.35, -2.15, -1.15, dy0, -.45, -.05, dy1, .47, cb, b0, .85, 1.02, 2.05, 2.30, L], 18); col_ = lambda i, y: RF if i == 0 else CR if i in (2, 5) else CM if i in (3, 4) else NV; pick = lambda a, b: [y for y in st if a - 1e-6 <= y <= b + 1e-6]; Yd = pick(dy0, dy1)
    for s in (-1, 1): flank(p, c, s, pick(yn, dy0), col_); flank(p, c, s, pick(dy1, cb), col_); flank(p, c, s, pick(b0, L), col_)
    flank(p, c, -1, Yd, col_); arches(p, c, NV, .28, .012)
    K = ((1, 0), (.985, .012), (.95, .020), (.80, .024), (.62, .026), (.585, .044), (.30, .050), (0, .051)); hood_(p, c, pick(yn, -.80), K, NV)
    sh = lambda y, k: (.905, y, 1.110) if k else (c.hw(y, 1.07), y, c.ztop(y))
    for s in (-1, 1): ys = pick(-1.0, cb); ys = [y for y in ys if s < 0 or not dy0 < y < dy1]; [side(p, s, [sh(y, 0) for y in q], [sh(y, 1) for y in q], NV) for q in ([ys] if s < 0 else [[y for y in ys if y <= dy0], [y for y in ys if y >= dy1]]) if len(q) > 1]
    # ---- face: grille in one frame with the round lamps
    zt = c.ztop(yn) - .02 + .0; h0 = c.hw(yn, c.ztop(yn) - .02); zt = c.ztop(yn) - .02; fw = lambda x, h: yn - .060 * max(0, 1 - min(1, abs(x) / h) ** 9) ** .5; hz = lambda x: lerpt([(0, .051), (.30, .050), (.585, .044), (.62, .026), (.80, .024), (.95, .020), (.985, .012), (1, 0)], min(1, abs(x) / h0)); T = [-1, -.997, -.985, -.96, -.90, -.80, -.62, -.585, -.30, 0]; T = T + [-t for t in T[:-1]][::-1]
    zz = (.52, .60, .635, .955, zt)
    for i, (a, b) in enumerate(zip(zz, zz[1:])): strip(p, [(t * c.hw(yn, a), fw(t * c.hw(yn, a), c.hw(yn, a)), a) for t in T], [(t * c.hw(yn, b), fw(t * c.hw(yn, b), c.hw(yn, b)), b) for t in T], NV)
    N_ = [[(t * h0, yn + (fw(t * h0, h0) - yn) * k, zt + hz(t * h0) * q) for t in T] for k, q in ((1, 0), (.96, .45), (.80, .80), (.45, .97), (0, 1))]; [strip(p, a, b, NV) for a, b in zip(N_, N_[1:])]
    y0 = yn - .060; FR = [(-.875, .642), (.875, .642), (.875, .948), (-.875, .948)]; p.grid(lambda u, v: ((2 * u - 1) * .865, y0 - .006, .648 + .294 * v), 1, 1, DK); q = cr([(-.88, y0 - .012, .665), (-.88, y0 - .012, .93), (-.86, y0 - .012, .95), (.86, y0 - .012, .95), (.88, y0 - .012, .93), (.88, y0 - .012, .665), (.86, y0 - .012, .642), (-.86, y0 - .012, .642)], 1, closed=True) if 0 else [(-.878, y0 - .010, .655), (-.878, y0 - .010, .937), (-.866, y0 - .010, .950), (.866, y0 - .010, .950), (.878, y0 - .010, .937), (.878, y0 - .010, .655), (.866, y0 - .010, .642), (-.866, y0 - .010, .642)]; p.tube(q, .013, CR, None, 7, closed=True)
    for z in (.700, .748, .796, .844, .892): p.box(0, y0 - .012, z - .007, 1.14, .020, .014, CR if z in (.700, .796, .892) else STEEL, None if z in (.700, .796, .892) else 'steel', r=.003, seg=1)
    for i in range(-5, 6): p.box(i * .104, y0 - .011, .655, .012, .012, .283, STEEL, 'steel', r=.002, seg=1)
    p.quad(.40, y0 - .0235, .796, .150, .150 / R_('w3_badge_truck'), 'w3_badge_truck', TG, '-y')
    for s in (-1, 1):
        x = s * .722; p.box(x, y0 - .008, .652, .280, .012, .286, NV, r=.010, seg=2); p.lathe(x, y0 - .012, .815, [(.114, 0), (.112, .016), (.102, .022), (.096, .010), (.094, -.012)], CR, None, 26, axis='y'); p.lathe(x, y0 - .010, .815, [(.095, 0), (.082, .010), (.050, .017), (0, .020)], 'mat_w2h_headglass', None, 24, axis='y'); p.box(x, y0 - .012, .667, .210, .020, .042, 'mat_w2h_lens_amber', r=.008, seg=2)
    with p.part('lamp_head', pivot=(0, y0, .815)): [p.lathe(s * .722, y0 - .004, .815, [(.088, 0), (.060, .008), (0, .011)], 'mat_w3_lampwarm', None, 20, axis='y') for s in (-1, 1)]
    # ---- bumpers: plain steel, bent once
    pr = [(-.03, .0), (.010, .0), (.020, .012), (.022, .052), (.010, .066), (.010, .084), (.022, .098), (.024, .150), (.012, .166), (-.03, .168)]; cur = cr([(-.985, L - .16, 0), (-.980, L - .02, 0), (-.93, L + .055, 0), (-.70, L + .075, 0), (-.30, L + .080, 0), (.20, L + .080, 0), (.60, L + .068, 0), (.92, L + .050, 0), (.980, L - .02, 0), (.985, L - .16, 0)], 3); sweep(p, cur, pr, -1, .435, lambda i: CR); [p.box(s * .42, -L + .02, .47, .07, .14, .09, DK, r=.004, seg=1) for s in (-1, 1)]; p.quad(-.02, -L - .107, .520, .30, .30 / R_('w3_plate_truck'), 'w3_plate_truck', TG, '-y'); [p.cyl(s * .30, -L - .100, .44, .012, .16, 'mat_w3_forged', seg=8, bev=.002) for s in ()]
    p.box(0, L + .105, .430, 1.80, .19, .025, 'mat_w3_diamond', r=.004, seg=1); p.box(0, L + .195, .405, 1.80, .012, .150, STEEL, 'charcoal', r=.004, seg=1); [p.box(s * .58, L + .02, .44, .08, .22, .07, DK, r=.004, seg=1) for s in (-1, 1)]; p.quad(-.36, L + .2025, .480, .30, .30 / R_('w3_plate_truck'), 'w3_plate_truck', TG, 'y'); p.cyl(0, L + .120, .452, .012, .045, STEEL, 'steel', seg=10); p.ball(0, L + .120, .512, .025, STEEL, 'steel', seg=12, rings=8)
    # ---- cab
    G = lambda yb, yt, v: Vector((.905 + (.735 - .905) * v ** 1.05, yb + (yt - yb) * v, 1.105 + (1.695 - 1.105) * v)); cols = [(-.985, -.50, NV), (dy0 + .02, -.405, CG), (.300, .275, NV), (dy1, .325, NV), (cb, .555, None)]; V5 = (0, .05, .5, .93, 1); In = Vector((.022, 0, 0))
    for s in (-1, 1):
        for ci, ((a, cc, m), (b, d, _)) in enumerate(zip(cols, cols[1:])):
            dr = s > 0 and ci in (1, 2); ctx = p.part('door_l', pivot=(.930, dy0, .70)) if dr else p.at()
            with ctx:
                for k in range(4):
                    if m == CG and k in (1, 2): continue
                    side(p, s, [G(a, cc, V5[k]), G(b, d, V5[k])], [G(a, cc, V5[k + 1]), G(b, d, V5[k + 1])], NV); side(p, s, [G(a, cc, V5[k]) - In, G(b, d, V5[k]) - In], [G(a, cc, V5[k + 1]) - In, G(b, d, V5[k + 1]) - In], OF, out=-1)
                if m == CG:
                    o = Vector((.010, 0, 0)); mid = lambda v: G((a + b) / 2, (cc + d) / 2, v); side(p, s, [G(a, cc, .05) - o, mid(.05) - o * .5, G(b, d, .05) - o], [G(a, cc, .93) - o, mid(.93) - o * .5, G(b, d, .93) - o], CG); mr = lambda v: Vector((v.x * s, v.y, v.z)); p.tube([mr(v) for v in (G(a + .012, cc + .012, .06), G(b - .012, d - .010, .06), G(b - .012, d - .010, .92), G(a + .012, cc + .012, .92))], .0085, RB, None, 4, closed=True); p.tube([mr(G(a + .26, cc + .085, v)) for v in (.05, .93)], .0085, CR, None, 6)
        p.tube([(s * .748, y, 1.712) for y in (-.47, 0, .54)], .010, NV, None, 5); p.tube([(s * .9075, y, 1.108) for y in pick(-.80, cb)], .0060, CR, None, 4)
    yf, yr = -.50, .565; rf = lambda u, v: (lambda e: ((2 * u - 1) * .735, yf + (yr - yf) * v - .050 * (1 - (2 * u - 1) ** 2) * (1 - v) ** 4 + .02 * (1 - (2 * u - 1) ** 2) * v ** 6, 1.695 + .072 * (1 - abs(2 * u - 1) ** 3.2) * (.45 + .55 * sin(pi * min(1, .10 + .80 * v)))))(0); p.grid(rf, 14, 7, CM); strip(p, [(x, y - .010 - .014 * (1 - (x / .74) ** 2), z - .030) for x, y, z in (rf(i / 10, 0) for i in range(11))], [rf(i / 10, 0) for i in range(11)], CM); p.grid(lambda u, v: ((2 * u - 1) * .72, yf + .02 + (yr - yf - .04) * v, 1.682), 2, 2, 'mat_w2h_offwhite', flip=True)
    ws = lambda u, v: ((2 * u - 1) * (.880 + (.715 - .880) * v), -.955 + (-.490 + .955) * v - (.105 - .055 * v) * (1 - (2 * u - 1) ** 2), 1.110 + (1.700 - 1.110) * v); pane(p, ws, 9, 4, .012); strip(p, [((2 * i / 10 - 1) * .905, -1.02 - .070 * (1 - (2 * i / 10 - 1) ** 2), 1.092 + .024 * (1 - (2 * i / 10 - 1) ** 2)) for i in range(11)], [ws(i / 10, 0) for i in range(11)], DK, flip=True); n = (Vector(ws(.5, 1)) - Vector(ws(.5, 0))).cross(Vector((-1, 0, 0))).normalized(); n = n if n.y < 0 else -n
    q = Vector(ws(.80, 0)) + n * .012; wiper(p, 'wiper_l', q, Vector(ws(.52, .10)) + n * .010, n); q = Vector(ws(.34, 0)) + n * .012; wiper(p, 'wiper_r', q, Vector(ws(.08, .10)) + n * .010, n)
    # rear wall of the cab with its window
    B = lambda x, z: (x, cb - .045 * max(0, (z - 1.105) / .59), z); hx = lambda z: G(cb, .555, max(0, (z - 1.105) / .59)).x if z > 1.105 else c.hw(cb, max(z, .6)); X0 = .56
    for a, b in ((.46, 1.105), (1.105, 1.19), (1.56, 1.695)): p.grid(lambda u, v: B((2 * u - 1) * hx(a + (b - a) * v), a + (b - a) * v), 4, 2, NV, flip=True)
    for s in (-1, 1): p.grid(lambda u, v: (lambda z: B(s * (X0 + (hx(z) - X0) * u), z))(1.19 + .37 * v), 1, 2, NV, flip=s > 0)
    pane(p, lambda u, v: B((1 - 2 * u) * X0, 1.19 + .37 * v), 3, 2, .012); p.grid(lambda u, v: ((2 * u - 1) * .86, cb - .030, .50 + .66 * v), 1, 1, VI)
    # ---- details of the flanks
    P2 = lambda s, y, z, o=.0010: (s * (c.hw(y, z) + o), y, z)
    for s in (-1, 1):
        dr = lambda: p.part('door_l', pivot=(.930, dy0, .70)) if s > 0 else p.at()
        if s < 0: [p.tube([P2(s, y, z) for z in (.455, .60, .78, .95, 1.06)], .0042, DK, None, 4, caps=False) for y in (dy0, dy1)]; p.tube([P2(s, y, .452) for y in Yd], .0042, DK, None, 4, caps=False)
        with dr():
            xx = c.hw(-.15, .80) + .0022; p.quad(s * xx, -.20, .782, .42, .42 / R_('w3_doorsign'), 'w3_doorsign', TH, 'x' if s > 0 else '-x'); p.box(s * (c.hw(.24, .99) + .014), .235, .970, .026, .135, .030, CR, r=.008, seg=2); p.cyl(s * c.hw(.24, .93) - (.006 if s < 0 else 0), .270, .930, .012, .006, CR, seg=12, axis='x', bev=.001)
            a, b = Vector((s * .915, -.70, 1.13)), Vector((s * .925, -.66, .90)); m = Vector((s * 1.120, -.735, 1.250)); p.tube([a, a + V(s * .10, -.02, .10), m + V(0, .012, .115)], .0085, CR, None, 6); p.tube([b, b + V(s * .12, -.03, .06), m + V(0, .012, -.115)], .0085, CR, None, 6); p.box(m.x, m.y, m.z - .120, .165, .032, .240, CR, r=.012, seg=2); p.quad(m.x, m.y + .0168, m.z, .145, .218, None, 'mat_w2h_mirror', 'y')
        p.quad(s * (c.hw(-1.0, .78) + .0016), -1.05, .985, .17, .17 / R_('w3_badge_truck'), 'w3_badge_truck', TG, 'x' if s > 0 else '-x')
        for a in c.AX: p.box(s * .83, a + .47, .20, .26, .010, .30, RB, r=.002, seg=1)
        [p.tube([P2(s, .82 + .03 * i, .47 + .02 * j + .012 * i, .0016) for j in range(5)], .0022, 'mat_w3_roadfilm', None, 3) for i in range(3)]
    p.lathe(c.hw(.9, .80) + .001, .86, .85, [(.060, 0), (.058, .004), (.030, .006), (0, .006)], CM, None, 18, axis='x')
    # ---- driver's door, inner side; opening
    with p.part('door_l', pivot=(.930, dy0, .70)):
        flank(p, c, 1, Yd, col_, rows=range(1, 8)); side(p, 1, [sh(y, 0) for y in Yd], [sh(y, 1) for y in Yd], NV); I = lambda y, z: (c.hw(y, max(.47, z)) - .085, y, z); rows = [.465, .72, 1.00, 1.115]; [side(p, 1, [I(y, a) for y in Yd], [I(y, b) for y in Yd], CM if j == 1 else VI if j == 0 else NV, out=-1) for j, (a, b) in enumerate(zip(rows, rows[1:]))]
        for y, d in ((dy0 + .003, -1), (dy1 - .003, 1)): A = [(c.hw(y, min(z, 1.07)), y, z) for z in (.465, .60, .78, .95, 1.07, 1.108)]; strip(p, A, [(x - .085, yy, z) for x, yy, z in A], NV, flip=d < 0)
        strip(p, [(c.hw(y, .47), y, .465) for y in Yd], [(c.hw(y, .47) - .085, y, .465) for y in Yd], NV); strip(p, [(.905, y, 1.109) for y in Yd], [(.825, y, 1.104) for y in Yd], OF, flip=True); p.box(.862, -.16, .86, .055, .40, .050, VI, r=.018, seg=2); p.tube([(.880, -.40, .90), (.858, -.40, .902), (.856, -.34, .885)], .007, CR, None, 6); bx(p, .880, .10, .985, .016, .085, .022, CR, r=.004); [bx(p, .915, dy0 - .008, z, .034, .044, .060, STEEL, 'steel', r=.002) for z in (.58, .92)]
    for y, d in ((dy0 - .005, 1), (dy1 + .005, -1)): A = [(c.hw(y, min(z, 1.07)) - .004, y, z) for z in (.45, .60, .78, .95, 1.07, 1.108)]; strip(p, A, [(x - .11, yy, z) for x, yy, z in A], NV, flip=d < 0)
    [p.box(s * .880, (dy0 + dy1) / 2, .415, .13, dy1 - dy0, .045, NV if s > 0 else OF, r=.006, seg=1) for s in (-1, 1)]; side(p, 1, [P2(1, y, .40, 0) for y in Yd], [P2(1, y, .462, 0) for y in Yd], RF)
    # ---- bed: walls, rail, floor with ribs, wheel boxes, tailgate
    zb, xi, y1_ = .665, .835, L - .055
    for s in (-1, 1): strip(p, [(s * c.hw(y, 1.07), y, 1.07) for y in pick(b0, L)], [(s * xi, y, 1.074) for y in pick(b0, L)], NV, flip=s > 0) if 0 else p.box(s * (c.hw(1, 1.07) + xi) / 2, (b0 + L) / 2, 1.062, c.hw(1, 1.07) - xi + .016, L - b0, .022, NV, r=.007, seg=2, grain=1); p.quad(s * xi, (b0 + L) / 2, (zb + 1.065) / 2, L - b0, 1.065 - zb, None, 'mat_w3_bedpaint', '-x' if s > 0 else 'x'); p.box(s * .715, c.AX[1], zb, .24, .92, .205, 'mat_w3_bedpaint', r=.05, seg=2); [p.box(s * (xi - .006), b0 + .22 + i * .40, zb, .020, .055, .39, 'mat_w3_bedpaint', r=.004, seg=1) for i in range(5)]
    p.box(0, b0 + .022, .47, 1.84, .044, .612, NV, r=.008, seg=2); p.quad(0, (b0 + L) / 2, zb, 2 * xi, L - b0, None, 'mat_w3_bedpaint', 'z', sub=(4, 4)); [p.box(i * .150, (b0 + L) / 2, zb - .002, .070, L - b0 - .10, .011, 'mat_w3_bedpaint', r=.004, seg=1) for i in range(-5, 6)]; p.quad(0, (b0 + L) / 2, zb - .03, 2 * xi, L - b0, None, DK, '-z')
    with p.part('tailgate', pivot=(0, L - .03, .665)):
        p.box(0, L - .032, .660, 1.605, .050, .412, NV, r=.012, seg=2); p.box(0, L - .004, .745, 1.36, .008, .215, CM, r=.003, seg=1); [p.box(0, L - .003, z, 1.42, .010, .012, CR, r=.003, seg=1) for z in (.728, .964)]; p.box(0, L - .0015, 1.005, .16, .010, .034, DK, r=.004, seg=1); p.quad(.46, L + .0012, .850, .26, .26 / R_('w3_badge_truck'), 'w3_badge_truck', TG, 'y')
    for s in (-1, 1):
        x = s * .885; p.box(x, L - .020, .47, .175, .044, .605, NV, r=.010, seg=2); p.box(x, L + .004, .690, .125, .024, .300, CR, r=.008, seg=2); p.box(x, L + .014, .702, .104, .020, .150, 'mat_w2h_lens_red', r=.008, seg=2); p.box(x, L + .014, .856, .104, .020, .052, 'mat_w2h_lens_amber', r=.007, seg=2); p.box(x, L + .014, .912, .104, .020, .062, 'mat_w2h_lens_clear', r=.007, seg=2)
    p.box(0, L - .02, .47, 1.60, .040, .185, NV, r=.006, seg=1)
    with p.part('lamp_tail', pivot=(0, L, .78)): [p.box(s * .885, L + .0165, .712, .086, .020, .128, 'mat_w2h_lens_red', r=.007, seg=1) for s in (-1, 1)]
    # what he carries: the box across, cones, rope, salt, shovel, spare wheel
    p.box(0, b0 + .27, .800, 1.655, .42, .270, 'mat_w3_diamond', r=.010, seg=2, grain=0); p.box(0, b0 + .27, 1.068, 1.80, .46, .055, 'mat_w3_diamond', r=.012, seg=2, grain=0); [p.box(s * .52, b0 + .505, 1.015, .075, .016, .070, STEEL, 'steel', r=.004, seg=1) for s in (-1, 1)]; [p.box(s * .60, b0 + .27, .672, .30, .38, .13, DK, r=.004, seg=1) for s in (-1, 1)]
    for i in range(3): p.lathe(-.46, 1.36, zb + .008 + i * .055, [(.170, 0), (.170, .022), (.132, .030), (.090, .26), (.076, .335), (.052, .46), (.034, .53), (.030, .535)], 'mat_w3_cone', None, 20) if i < 2 else p.lathe(-.46, 1.36, zb + .008 + i * .055, [(.170, 0), (.170, .022), (.132, .030), (.0905, .26)], 'mat_w3_cone', None, 20)
    p.lathe(-.46, 1.36, zb + .118, [(.0915, .255), (.0775, .335)], 'mat_w2h_offwhite', None, 20); p.lathe(-.46, 1.36, zb + .118, [(.090, .26), (.076, .335), (.052, .46), (.034, .53), (.030, .535)], 'mat_w3_cone', None, 20)
    for i in range(4): p.torus(.40 + .008 * i, 2.18 - .006 * i, zb + .030 + i * .026, .185 - .006 * (i % 2), .0135, 'mat_w2h_jute' if 'mat_w2h_jute' in MATS else 'mat_w2h_garment', None if 'mat_w2h_jute' in MATS else 'sand', seg=28, sub=6)
    for i, (x, y, a) in enumerate(((.18, 1.46, 8), (.22, 1.50, -14))):
        with p.at(x, y, zb + .010 + i * .105, rz=a): puff(p, 0, 0, 0, .40, .60, .125, 'mat_w2h_offwhite', r=.045, crown=.015, n=3, arc=1)
    p.tube([(-.70, 2.42, zb + .035), (-.62, 1.40, zb + .245), (-.585, 1.02, zb + .43)], .0165, 'mat_w2h_pine', None, 8); p.grid(lambda u, v: (-.70 + (u - .5) * .30, 2.42 + .10 - .36 * v + .0, zb + .022 + .055 * (2 * u - 1) ** 2 + .05 * v), 6, 3, 'mat_w3_forged'); p.grid(lambda u, v: (-.70 + (.5 - u) * .30, 2.42 + .10 - .36 * v + .0, zb + .019 + .055 * (2 * u - 1) ** 2 + .05 * v), 6, 3, 'mat_w3_forged')
    # ---- amber light on the roof
    zc = 1.762; p.lathe(.26, -.08, zc, [(.078, 0), (.080, .010), (.070, .026), (.066, .034), (0, .034)], RB, None, 22); p.lathe(.26, -.08, zc + .034, [(.066, 0), (.066, .070), (.058, .096), (.036, .112), (0, .116)], 'mat_w2h_lens_amber', None, 22); p.tube(cr([(.33, -.08, zc + .012), (.46, -.02, zc - .012), (.62, .02, 1.752), (.735, .02, 1.715), (.757, .01, 1.690), (.760, .00, 1.640)], 3), .0042, DK, None, 5)
    with p.part('beacon', pivot=(.26, -.08, zc + .060)): p.cyl(.26, -.08, zc + .036, .012, .060, 'mat_w3_lampwarm', seg=10, bev=.004); p.grid(lambda u, v: (.26 + .040 * cos(rad(-70 + 140 * u)), -.08 + .040 * sin(rad(-70 + 140 * u)), zc + .036 + .062 * v), 7, 1, CR); p.grid(lambda u, v: (.26 + .042 * cos(rad(70 - 140 * u)), -.08 + .042 * sin(rad(70 - 140 * u)), zc + .036 + .062 * v), 7, 1, CR)
    # ---- inside: one bench, everything he needs on the dashboard
    bx(p, 0, -.15, .445, 1.74, 1.46, .030, 'mat_w2h_carpet', r=0); s = -1; p.quad(-.868, -.25, .80, 1.18, .66, None, CM, 'x'); p.box(-.840, -.16, .86, .055, .40, .050, VI, r=.018, seg=2)
    p.grid(lambda u, v: ((2 * u - 1) * .860, lerpt([(0, -.96), (.30, -.86), (.50, -.70), (.62, -.665), (.80, -.655), (1, -.72)], v), lerpt([(0, 1.095), (.30, 1.110), (.50, 1.095), (.62, 1.05), (.80, .93), (1, .70)], v)), 8, 9, NV); DX = .40; p.box(0, -.655, .955, 1.66, .018, .060, STEEL, 'steel', r=.004, seg=1)
    with p.at(DX, -.640, 1.005, rx=-8): p.quad(0, 0, .010, .36, .36 / R_('w3_dash_truck'), 'w3_dash_truck', TG, 'y'); p.box(0, -.045, .068, .40, .12, .020, VI, r=.008, seg=2)
    p.quad(0, -.6445, .985, .160, .044, 'w3_radio', TG, 'y'); [p.cyl(q * .055, -.648, .905, .014, .016, OF, seg=12, axis='-y', bev=.002) for q in (-1, 0, 1)]; steering(p, DX, -.245, 1.105, .182, 62, .46); p.tube([(DX - .03, -.50, .985), (DX - .20, -.46, 1.03)], .0065, CR, None, 6); p.ball(DX - .21, -.457, 1.033, .014, OF, seg=8, rings=5)
    puff(p, 0, .115, .575, 1.50, .52, .19, VI, r=.055, crown=.012, n=6, arc=1); p.box(0, .12, .475, 1.44, .46, .10, DK, r=.006, seg=1)
    with p.at(0, .40, .74, rx=-13): puff(p, 0, 0, 0, 1.50, .13, .52, VI, r=.05, crown=0, n=6, bulge=.008, arc=1)
    p.box(-.12, .10, .775, .24, .32, .012, 'mat_w2h_carton', r=.002, seg=1); p.quad(-.12, .10, .7885, .215, .28, 'w3_missing_back', TP, 'z'); p.lathe(-.52, .06, .770, [(0, 0), (.055, 0), (.058, .02), (.058, .235), (.048, .262), (.048, .272), (.052, .275), (.052, .335), (0, .338)], GL, 'forest', 18) if 0 else p.lathe(-.52, .06, .770, [(0, 0), (.055, 0), (.058, .02), (.058, .235), (.048, .262), (.048, .272), (.052, .275), (.052, .335), (0, .338)], 'mat_w3_paint_navy', None, 18)
    for x, h, k in ((-.30, .095, 'ivory'), (-.18, .110, 'cream')): p.lathe(x, -.800, 1.106, [(0, .002), (.026, 0), (.036, h), (.0375, h + .001), (.0365, h - .003), (.030, .02)], MT, k, 16)
    p.quad(-.55, -.800, 1.1115, .20, .13, 'w3_phonelines', TP, 'z'); m = Vector(ws(.5, .92)) + V(0, .060, 0); p.box(m.x, m.y, m.z - .035, .25, .030, .062, OF, r=.012, seg=2); p.quad(m.x, m.y + .0155, m.z - .004, .23, .048, None, 'mat_w2h_mirror', 'y'); p.tube([m + V(0, -.012, .015), m + V(0, -.034, .050)], .009, OF, None, 6)
    # ---- underneath
    [p.box(s * .42, .05, .36, .075, 4.9, .11, DK, r=.004, seg=1) for s in (-1, 1)]; p.quad(0, -.15, .438, 1.75, 1.5, None, DK, '-z'); p.quad(0, -1.70, .46, 1.40, 1.6, None, DK, '-z'); p.box(0, -1.45, .34, .52, .72, .16, DK, r=.05, seg=2); p.tube(cr([(.18, -1.1, .33), (.22, -.2, .30), (.60, .6, .30), (.62, 1.1, .34), (.66, 1.95, .36), (.80, 2.40, .34), (.86, L + .02, .33)], 2), .027, 'mat_w2h_exhaust', None, 7); p.cyl(-.0, -1.0, .345, .035, 2.5, DK, seg=8, axis='-y', bev=0) if 0 else p.tube([(0, -1.0, .36), (0, 1.40, .37)], .035, DK, None, 7); p.ball(0, 1.52, .37, .130, DK, None, sc=(1, 1, .95), seg=12, rings=8); [p.tube([(-.72, a, .370), (.72, a, .370)], .038, DK, None, 7) for a in c.AX]; [p.tube([(s * .60, .92, .42), (s * .60, 1.52, .325), (s * .60, 2.12, .43)], .020, DK, None, 5, sx=1.6) for s in (-1, 1)]
    for a, fr in zip(c.AX, 'fr'):
        for s, lr in ((1, 'l'), (-1, 'r')):
            with p.part(f'wheel_{fr}{lr}', pivot=(s * .815, a, .370)): wheelT(p, s * .815, a, s, .376, .118, .205)
    nu = lambda v: [round(-v[0], 3), round(v[2], 3), round(-v[1], 3)]
    p.extra.update(door_l='yaw about its pivot, +60 = open', tailgate='rotate about local x, -90 = down, level with the bed', wheels='rotate about local x; radius .37: 155 degrees per metre', beacon='turns about y, 2 per second', wiper_axis=nu(n), wiper_sweep=80, off_until_on=dict(lamp_head='emi_white', lamp_tail='emi_red', beacon='emi_amber'), lamps=[[-.722, .815, 2.66], [.722, .815, 2.66]], beacon_at=[-.26, 1.85, .08], seats=[[-DX, .77, -.10]])
    p.col(0, -1.72, .40, 1.94, 1.72, .72); p.col(0, -.16, .40, 1.90, 1.5, .10); p.col(-.90, -.12, .45, .10, 1.44, .65); p.col(.90, .47, .45, .10, .26, .65); p.col(0, .56, .45, 1.8, .08, 1.24); p.col(0, .03, 1.68, 1.48, 1.08, .09); p.col(0, 1.63, .45, 1.68, 1.94, .22); [p.col(s * .90, 1.63, .45, .15, 1.94, .63) for s in (-1, 1)]; p.col(0, L - .03, .66, 1.6, .06, .41); p.col(0, b0 + .27, .66, 1.68, .44, .46); p.col(0, L + .11, .40, 1.80, .19, .16); p.col(0, .13, .45, 1.5, .5, .32); p.col(0, -.80, .7, 1.7, .28, .40)
