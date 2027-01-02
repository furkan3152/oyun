"""Third wave, his room and his mother's coat. Pieces of the room are built in the axes of the set (yaw 0), so that one position places each of them."""
from w3_small import *
WD, IN_ = 'mat_w2h_lacq_cream', 'mat_w2h_offwhite'
MATS.update({'mat_w3_coat': T('fleece', '9A7B57', smooth=.05, tile=5.0, ns=.8, two=True), 'mat_w3_lining': M('6A4A34', smooth=.52, normal='T_w2_linen_N.jpg', ns=.2, tile=4.0, two=True, detail=.3), 'mat_w3_suit': M('1A1A1F', smooth=.20, normal='T_w2_linen_N.jpg', ns=.35, tile=6.0, detail=.4), 'mat_w3_film': M('D5DDE2', smooth=.95, alpha=.07, detail=.2)})
# ================================================================== her coat
@prop('coat_mom', recenter=False, ao_dist=.16)
def _(p):
    """her winter coat round his shoulders, empty sleeves outside. Origin = bone UpperChest of the played figure, front = his front; hangs on that bone with the rotation of the body"""
    C, cy = 'mat_w3_coat', -.062; O = [(0, .118, .125, .214), (.05, .150, .142, .208), (.13, .215, .172, .184), (.20, .276, .192, .138), (.27, .318, .204, .064), (.34, .338, .210, -.02), (.60, .378, .240, -.26), (1, .410, .280, -.66)]
    def prof(v):
        for a, b in zip(O, O[1:]):
            if v <= b[0]: t = (v - a[0]) / (b[0] - a[0]); t = t * t * (3 - 2 * t) * .4 + t * .6; return [a[i] + (b[i] - a[i]) * t for i in (1, 2, 3)]
        return O[-1][1:]
    def start(u, v):
        g = 14 + 9 * min(1, v * 2); q = rad(-90 + g + (360 - 2 * g) * u); a, b, z = prof(v); w = 1 + (.085 * sin(13 * q + 1.0) + .040 * sin(23 * q)) * max(0, v - .20); return (a * w * cos(q), cy + b * w * sin(q) + .006, z)
    def body(t):
        loft(t, [(.17, .150, -.70, 2.2), (.205, .180, -.52, 2.4), (.205, .178, -.30, 2.4), (.212, .180, -.10, 2.4), (.220, .178, .04, 2.4), (.205, .150, .11, 2.3), (.14, .125, .165, 2.1), (.10, .100, .205, 2.)], MT, 'grey', n=26, cy=cy); t.tube([(0, cy, .16), (0, cy - .006, .26)], [.088, .070], MT, 'grey', 14); t.tube([(-.215, cy - .004, .082), (-.12, cy, .122), (0, cy, .140), (.12, cy, .122), (.215, cy - .004, .082)], [.077, .080, .082, .080, .077], MT, 'grey', 14)
        for s in (-1, 1): t.tube([(s * .208, cy - .006, .082), (s * .240, cy - .008, -.05), (s * .262, cy - .012, -.16), (s * .290, cy - .020, -.30), (s * .305, cy - .026, -.46), (s * .310, cy - .02, -.60)], [.078, .074, .072, .066, .060, .058], MT, 'grey', 14); t.tube([(s * .240, cy - .010, -.05), (s * .262, cy - .050, -.22), (s * .275, cy - .110, -.38), (s * .270, cy - .155, -.56)], [.072, .070, .062, .062], MT, 'grey', 12)
    bm = drape(p, 0, 0, 0, 1.9, .86, C, nu=74, nv=34, tris=4600, frames=46, start=start, col_extra=body, ground=False, pin=lambda u, v: 1. if v < .02 else (.35 if v < .06 else 0), stiff=14, bend=.8, mass=.5, thick=.007, hem=0, fric=30, sm=1, ret=True); bm.normal_update(); ul = bm.loops.layers.uv.verify(); bm.verts.index_update()
    uv = [tuple(v.link_loops[0][ul].uv) if v.link_loops else (0, 0) for v in bm.verts]; vs = [v.co.copy() for v in bm.verts]; no = [v.normal.copy() for v in bm.verts]; fs = [[v.index for v in f.verts] for f in bm.faces]; ed = [(e.link_loops[0].vert.index, e.link_loops[0].link_loop_next.vert.index) for e in bm.edges if e.is_boundary]; bm.free()
    p.add(vs, fs, C, uv=uv); T_ = .0055; inn = [v - n * T_ for v, n in zip(vs, no)]; p.add(inn, [f[::-1] for f in fs], 'mat_w3_lining', uv=uv)
    for a, b in ed: p.add([vs[a], vs[b], inn[b], inn[a]], [[1, 0, 3, 2]], C, uv=[uv[a], uv[b], uv[b], uv[a]])
    tr = BVHTree.FromPolygons(vs, fs)
    def on(x, z, out=.0): h = tr.ray_cast(V(x, -1.2, z), V(0, 1, 0)); return (h[0] + V(0, -out, 0), h[1]) if h[0] else (V(x, cy - .2, z), V(0, -1, 0))
    # collar: stands at the neck, falls outwards, points in front
    def collar(u, v):
        q = rad(-90 + 15 + 330 * u); f = abs(2 * u - 1) ** 5; k = [(.116, .208), (.113, .234), (.119, .250), (.134, .247), (.154, .224), (.170 + .020 * f, .194 - .028 * f)]; i = min(len(k) - 2, int(v * (len(k) - 1))); t = v * (len(k) - 1) - i; r = k[i][0] * (1 - t) + k[i + 1][0] * t; z = k[i][1] * (1 - t) + k[i + 1][1] * t; return (r * 1.03 * cos(q), cy + r * .98 * sin(q) - .010 * f + .004, z + .012 * sin(q) * (1 if sin(q) > 0 else .4) + .0016 * nz((q * 2, v, 0), 1))
    p.grid(collar, 34, 10, C, metres=(.62, .11), flip=True); p.grid(lambda u, v: V(*collar(u, v)) + V(0, 0, -.004) + V(cos(rad(-75 + 330 * u)), sin(rad(-75 + 330 * u)), 0) * -.003, 34, 10, C, metres=(.62, .11)); p.tube([collar(i / 34, 1) for i in range(35)], .0026, C, None, 5)
    # empty sleeves: they start in the shoulder seam and hang outside, flat, a little to the front
    for s in (-1, 1):
        pts = [(.262, .000, .124), (.318, .000, .096), (.352, -.002, .036), (.374, -.006, -.045), (.392, -.014, -.160), (.402, -.028, -.280), (.404, -.046, -.400), (.402, -.054, -.470)]; R = cr([(s * x, cy + y, z) for x, y, z in pts], 4); n = len(R); seg = 14; W = [.046, .074, .086, .088, .084, .079, .074, .073]; vs2, uv2 = [], []; w_ = lambda i: (lambda t: W[int(t)] * (1 - t % 1) + W[min(7, int(t) + 1)] * (t % 1))(i / (n - 1) * 7)
        for i, c in enumerate(R):
            d = (R[min(n - 1, i + 1)] - R[max(0, i - 1)]).normalized(); fx = V(0, 1, 0); fx = (fx - d * fx.dot(d)).normalized(); fy = d.cross(fx) * s; fy = fy if fy.x * s > 0 else -fy
            for j in range(seg + 1): q = 2 * pi * j / seg; wr = 1 + .10 * nz((i * .55, cos(q) * 1.5 + 3 * s, sin(q) * 1.5), 1); vs2.append(c + fx * w_(i) * cos(q) * wr + fy * w_(i) * (.24 + .07 * nz((i * .4, 0, s), 1)) * sin(q) * wr); uv2.append((j / seg * .42 * 5, i / n * .62 * 5))
        need = [0.] * n       # below the shoulder the sleeve lies on the skirt of the coat, it does not sink into it
        for j, v in enumerate(vs2):
            if v.z < .02:
                h = tr.ray_cast(V(s * 1.2, v.y, v.z), V(-s, 0, 0))
                if h[0]: k_ = j // (seg + 1); need[k_] = max(need[k_], (s * h[0].x + .005 - s * v.x) * min(1, (.02 - v.z) / .12))
        need = [max(need[max(0, i - 2):i + 3]) for i in range(n)]; need = [sum(need[max(0, i - 2):i + 3]) / len(need[max(0, i - 2):i + 3]) for i in range(n)]; print('  sleeve moved out by at most %.0f mm' % (max(need) * 1000))
        for j, v in enumerate(vs2): v.x += s * need[j // (seg + 1)]
        R = [c + V(s * need[i], 0, 0) for i, c in enumerate(R)]
        f2 = [[i * (seg + 1) + j, i * (seg + 1) + j + 1, (i + 1) * (seg + 1) + j + 1, (i + 1) * (seg + 1) + j] for i in range(n - 1) for j in range(seg)]; a, b, c_ = (vs2[k] for k in f2[(n // 2) * seg][:3]); out = (b - a).cross(c_ - a).dot((a - R[n // 2])); f2 = f2 if out > 0 else [f[::-1] for f in f2]; p.add(vs2, f2, C, uv=uv2); L = vs2[-(seg + 1):]; ce = sum(L[:-1], V(0, 0, 0)) / seg
        p.tube(L[:-1], .0042, C, None, 5, closed=True); I_ = [L]
        for k_ in range(1, 6): K_ = vs2[(n - k_) * (seg + 1):(n - k_ + 1) * (seg + 1)] if k_ > 1 else L; ck = sum(K_[:-1], V(0, 0, 0)) / seg; I_.append([v * .74 + ck * .26 for v in K_])      # the lining runs up inside, ring by ring
        for A_, B_ in zip(I_, I_[1:]): p.add(A_ + B_, [[j, j + 1, seg + 2 + j, seg + 1 + j] if (out > 0) != (1 > 0) else [j + 1, j, seg + 1 + j, seg + 2 + j] for j in range(seg)], 'mat_w3_lining')
        p.add(I_[-1] + [ck], [[j, j + 1, seg + 1] for j in range(seg)], 'mat_w2h_dark')
        k = R[n - 5]; p.tube([V(*v) for v in vs2[(n - 5) * (seg + 1):(n - 5) * (seg + 1) + seg]], .0052, C, None, 5, closed=True, sx=2.2, up=(0, 0, 1)); p.cyl(k.x + s * .0215, k.y - .010, k.z, .0105, .004, GL, 'soil', seg=12, axis='x', bev=.001)
    # pockets and buttons lie on the cloth that fell
    for s in (-1, 1):
        A = [on(s * (.165 + .032 * i), -.340 - .004 * i, .003) for i in range(5)]; B = [on(s * (.165 + .032 * i), -.396 - .004 * i, .0055) for i in range(5)]; vv = [a[0] for a in A] + [b[0] for b in B]; ff = [[i, i + 1, 6 + i, 5 + i] for i in range(4)]; p.add(vv, ff if s < 0 else [f[::-1] for f in ff], C, uv=[(v.x * 5, v.z * 5) for v in vv]); p.tube([a[0] for a in A], .0022, C, None, 4); p.tube([B[0][0], *[b[0] for b in B], ], .0030, C, None, 4)
    fe = sorted([v for v in vs if v.x > .01 and v.y < cy - .02 and v.x < .20], key=lambda v: v.z)
    for z in (-.06, -.18, -.30, -.46):
        row = [v for v in fe if abs(v.z - z) < .03]
        if row: m = min(row, key=lambda v: v.x); h, n = on(m.x + .026, z, .002); q = V(0, 0, 1).rotation_difference(n if n.y < 0 else -n).to_euler(); 
        with p.at(*h, rx=math.degrees(q.x), ry=math.degrees(q.y), rz=math.degrees(q.z)): p.lathe(0, 0, 0, [(.0135, 0), (.0142, .0016), (.0128, .0036), (.0100, .0030), (0, .0028)], GL, 'soil', 16); [p.cyl(sx * .0028, sy * .0028, .0026, .0010, .0006, 'mat_w2h_dark', seg=5, bev=0) for sx in (-1, 1) for sy in (-1, 1)]
    p.extra.update(hold='bone UpperChest, offset 0, rotation of the body', made_for='arms hanging down; with both arms raised to the front the elbows come through')
# ================================================================== closet of the bedroom: leaf, frame, the one hanger
CW, CH_, CD = .770, 2.060, .236   # opening, height, depth behind the leaf
def suit(p, x, y, z, rz):
    """black suit, white shirt, from the front at -y; z = rail"""
    S = 'mat_w3_suit'
    with p.at(x, y, z, rz=rz):
        loft(p, [(.212, .040, -.790, 2.6), (.206, .042, -.62, 2.6), (.186, .044, -.44, 2.5), (.194, .047, -.28, 2.4), (.212, .046, -.17, 2.4), (.206, .040, -.125, 2.3), (.160, .034, -.095, 2.2), (.100, .033, -.070, 2.1), (.062, .034, -.050, 2.0)], S, n=30, e=2.4, caps=(True, True))
        for s in (-1, 1):
            p.tube(cr([(s * .186, .002, -.128), (s * .216, .0, -.170), (s * .226, -.004, -.30), (s * .227, -.012, -.46), (s * .221, -.022, -.62), (s * .219, -.026, -.700)], 3), [.036, .044] + [.046 - .0009 * i for i in range(14)], S, None, 10, sx=.70, up=(1, 0, 0)); p.tube([(s * .219, -.026, -.698), (s * .2185, -.0262, -.712)], .029, 'mat_w2h_linen_white', None, 10, sx=.7, up=(1, 0, 0))
            p.prism(0, -.0530, 0, [(s * a, b) for a, b in ((.046, -.050), (.072, -.062), (.094, -.120), (.078, -.128), (.088, -.146), (.022, -.375), (.003, -.392))][::s], .006, S, None, r=.0016, seg=1); p.prism(0, -.0555, 0, [(s * a, b) for a, b in ((.004, -.066), (.030, -.048), (.040, -.090), (.016, -.104))][::s], .005, 'mat_w2h_linen_white', None, r=.0012, seg=1); bx(p, s * .120, -.0455, -.50, .115, .006, .034, S, r=.0015)
        p.prism(0, -.0475, 0, [(-.050, -.055), (.050, -.055), (.060, -.12), (.006, -.375), (-.006, -.375), (-.060, -.12)], .004, 'mat_w2h_linen_white', None, r=0); p.prism(0, -.0505, 0, [(-.008, -.080), (.008, -.080), (.0105, -.100), (.017, -.30), (0, -.345), (-.017, -.30), (-.0105, -.100)], .004, 'mat_w3_suit', None, r=.001, seg=1); [p.cyl(.004, -.0505, zz, .0075, .003, GL, 'black', seg=10, axis='y', bev=.0008) for zz in (-.42, -.51)]
        hanger(p, 0, 0, 0)
        film = [(.276, .074, -.965, 2.6), (.272, .070, -.80, 2.8), (.270, .068, -.55, 2.8), (.268, .068, -.30, 2.7), (.254, .066, -.17, 2.5), (.206, .062, -.105, 2.3), (.112, .058, -.062, 2.1), (.030, .026, -.034, 2.0), (.016, .014, -.022, 2.0)]; N = 32
        rows = [[(a * c * (1 + .035 * nz((c * 3, h * 7, s_ * 3), 1)), b * d * (1 + .28 * nz((c * 4, h * 5, d * 2), 1)), h) for (c, d), s_ in zip(ring(1, 1, N, e), [i for i in range(N)])] for a, b, h, e in film]; vs = [q for r in rows for q in r]; p.add(vs, [[i * N + j, i * N + (j + 1) % N, (i + 1) * N + (j + 1) % N, (i + 1) * N + j] for i in range(len(rows) - 1) for j in range(N)], 'mat_w3_film')
        with p.at(.012, -.062, -.030, rx=4, ry=7): p.quad(0, 0, -.045, .042, .042 / R_('w3_cleaner'), 'w3_cleaner', TP, '-y'); p.quad(0, .0004, -.045, .042, .042 / R_('w3_cleaner'), None, 'mat_w2h_offwhite', 'y'); p.tube([(0, 0, -.010), (0, .010, .012), (-.008, .02, .022)], .0005, STEEL, 'steel', 3)
def wire(p, w=.205, h=.115):
    """hanger of the cleaner: one piece of wire. Origin = where the hook rests on the rail"""
    P_ = cr([(-.010, 0, -.022), (-.0165, 0, -.010), (-.012, 0, .0035), (0, 0, .0085), (.0125, 0, .003), (.0125, 0, -.010), (.002, 0, -.026), (0, 0, -.045)], 4); r = .00135; p.tube(P_, r, STEEL, 'steel', 6); p.tube([(0, 0, -.045), (-.016, 0, -.052), (-w + .010, 0, -.045 - h * .82), (-w, 0, -.045 - h * .93), (-w + .012, 0, -.045 - h), (w - .012, 0, -.045 - h), (w, 0, -.045 - h * .93), (w - .010, 0, -.045 - h * .82), (.016, 0, -.052), (0, 0, -.045)], r, STEEL, 'steel', 6); p.tube([(.0014 * cos(i * 1.6), .0014 * sin(i * 1.6), -.038 - i * .0016) for i in range(12)], .0011, STEEL, 'steel', 4)
@prop('bedroom_closet', recenter=False)
def _(p):
    """the door of the closet alone: slats, painted too often. Rotation 0 = shut, positive yaw = open into the room; stands 7 degrees open, because it never quite shuts. Origin = hinge on the floor, leaf runs along -z, front to -x"""
    w = CW - .008; h = CH_ - .030
    with p.at(0, .004, 0, rz=90):
        leaf(p, None, w / 2, 0, .014, w, h, WD, hinge=-1, t=.026, style='slat2', n=44, fr=.066, hw='knob', hz=.98)
        for z in (.24, 1.02, 1.80): p.cyl(.0005, -.0035, z - .036, .0052, .072, STEEL, 'brass', seg=10, bev=.001); bx(p, .013, -.0008, z - .034, .022, .0016, .068, WD, r=.0004)
        p.box(w - .010, .026, 1.02, .016, .006, .030, STEEL, 'brass', r=.001, seg=1)
    p.extra.update(shut=0, rest_yaw=7, slats_seen_from='the chair; light falls through')
@prop('bedroom_closet_frame', recenter=False)
def _(p):
    """what stands round that door: casing, shallow closet against the east wall, rail, the black suit in the cleaner's plastic, two empty wire hangers. Same place and rotation as the leaf. The near half (z .0 to -.34 from the hinge) stays empty: that is where one can stand"""
    D, H = CD, CH_
    with p.at(0, 0, 0, rz=90):   # now x runs along the wall away from the hinge, front = -y, the wall at y = D
        [p.box(x, .012 - .0, 0, .034, .024, H + .034, WD, r=.004, seg=2, grain=2) for x in (-.017, CW + .017)]; [p.box(x, -.012, 0, .062, .018, H + .0005, WD, r=.005, seg=2, grain=2) for x in (-.033, CW + .033)]; p.box(CW / 2, -.012, H, CW + .128, .018, .062, WD, r=.006, seg=2, grain=0); p.box(CW / 2, .012, H, CW, .024, .034, WD, r=.004, seg=1, grain=0)
        [bx(p, x, .024 + (D - .024) / 2, 0, .016, D - .024, H + .034, IN_, r=.001, grain=2) for x in (-.012, CW + .012)]; bx(p, CW / 2, .024 + (D - .024) / 2, H + .014, CW + .04, D - .024, .020, WD, r=.001, grain=0); bx(p, CW / 2, D - .006, 0, CW + .02, .010, H + .02, IN_, r=0, grain=2); bx(p, CW / 2, D / 2 + .012, 0, CW, D - .024, .012, 'mat_w2h_pine', r=0, grain=0)
        [bx(p, s, .036, .012, .012, .016, H - .02, WD, r=.001) for s in (.006, CW - .006)]; bx(p, CW / 2, .036, H - .014, CW, .016, .014, WD, r=.001)
        zr = 1.735; yr = .128; bx(p, CW / 2, D / 2 + .016, zr + .085, CW - .004, D - .050, .016, WD, r=.002, grain=0); p.cyl(0, yr, zr - .0085, .0085, CW, STEEL, 'steel', seg=10, axis='x', bev=0); [p.lathe(x, yr, zr - .0085, [(.018, 0), (.018, .003), (.012, .005)], STEEL, 'steel', 12, axis='x') for x in (.001,)]
        with p.at(.505, .132, zr, rz=5, sc=.925): suit(p, 0, 0, 0, 0)
        p.box(CW / 2, D / 2 - .012, H + .060, CW + .150, D + .032, .020, WD, r=.005, seg=2, grain=0)
        for x, a in ((.305, 24), (.235, 31)):
            with p.at(x, yr, zr, rz=a, ry=2 if x > .3 else -1.5): wire(p, .150 if x < .3 else .165, .105)
        # above: what a mother keeps; below: his boots of another size
        for i, (c, ww) in enumerate((('mat_w2h_quilt_blue', .44), ('mat_w2h_linen_oat', .41), ('mat_w2h_linen_sage', .40))): p.box(.50, .125, zr + .101 + i * .046, ww, .165, .045, c, r=.018, seg=2)
        p.box(.175, .128, zr + .101, .24, .16, .125, 'mat_w2h_carton', r=.003, seg=1)
        for s in (0, 1):
            with p.at(.60 + s * .095, .135, .012, rz=4 - 9 * s): loft(p, [(.034, .072, 0, 2.6, 0, -.018), (.036, .075, .012, 2.6, 0, -.018), (.034, .070, .030, 2.5, 0, -.016), (.032, .056, .050, 2.3, 0, -.004), (.031, .040, .075, 2.1, 0, .012), (.033, .038, .13, 2, 0, .014), (.036, .040, .165, 2, 0, .014)], GL, 'mustard', n=18, caps=(True, False)); p.torus(0, .014, .165, .0375, .0032, GL, 'mustard', seg=18, sub=5); p.cyl(0, .014, .150, .034, .001, 'mat_w2h_dark', seg=14, bev=0)
    p.col(-D / 2, -.02, 0, D, .05, H + .03); p.col(-D / 2, CW + .02, 0, D, .05, H + .03); p.col(-D / 2, CW / 2, H, D, CW, .05); p.col(-D + .01, CW / 2, 0, .02, CW, H)
@prop('bedroom_hanger', recenter=False)
def _(p):
    """the wire hanger that moves once. Origin on the rail; swings about z when it hangs with yaw 0 to 40 on a rail along z"""
    wire(p, .165, .105)
# ================================================================== nine boxes, shut since April
def carton9(p, x, y, z, rz, label, seed, W=.50, D=.381, H=.341):
    r = random.Random(seed)
    with p.at(x, y, z, rz=rz):
        p.box(0, 0, 0, W, D, H - .003, 'mat_w2h_carton', r=.004, seg=1); [bx(p, 0, s * (D / 4 + .0006), H - .0035, W - .002, D / 2 - .0020, .0035, 'mat_w2h_carton', r=.0010) for s in (-1, 1)]
        if label: p.quad(0, -D / 2 - .0005, H / 2 - .0015, W - .009, H - .011, label, TH, '-y', crop=(.010, .014, .990, .986))
        w = .050; o = r.uniform(-.004, .004); p.quad(0, o, H + .0006, W + .0014, w, None, 'mat_w3_boxtape', 'z', sub=(6, 1)); [p.quad(s * (W / 2 + .0007), o, H - .036 - .006 * r.random(), .050 if 0 else w, .073, None, 'mat_w3_boxtape', 'x' if s > 0 else '-x') for s in (-1, 1)]
        if r.random() < .5: p.quad(0, o + .010 * r.uniform(-1, 1), H + .0011, W * .55, w, None, 'mat_w3_boxtape', 'z')
        [bx(p, s * (W / 2 + .0004), 0, H * .60, .0012, .088, .030, 'mat_w2h_dark', r=.0004) for s in (-1, 1)]
MATS['mat_w3_boxtape'] = M('B58F58', smooth=.82, alpha=.62, detail=.6)
@prop('bedroom_boxes', recenter=False)
def _(p):
    """nine moving boxes along the wall, taped shut since April, his block letters. One origin for all of them, at the writing: place at (1.72, .72, 3.40) of the set with yaw 0"""
    L = ['w3_box_books', 'w3_box_kitchen2', 'w3_box_cables', 'w3_box_misc', 'w3_box_kitchen', 'w3_box_weddings', None, 'w3_box_bath', 'w3_box_winter']; O = V(1.72, .72, 3.40)
    for i in range(9):
        c, up = i // 3, i % 3; q = V(-.2 + c * .53 + up * .015, up * .342, 3.5 - (i * 7 % 5) * .006) if c < 2 else V(1.880, up * .342, 3.475 - up * .006); yaw = (180 if c < 2 else -90) + (i * 37 % 7 - 3) * .8; d = q - O; carton9(p, -d.x, -d.z, d.y, -yaw, L[i], i, W=.50 if c < 2 else .44); p.col(-d.x, -d.z, d.y, .5 if c < 2 else .381, .381 if c < 2 else .44, .341)   # the third stack fits between the door and the closet
    d = V(.42, 1.0265, 3.44) - O   # the cup that has stood there since then
    with p.at(-d.x, -d.z, d.y): p.lathe(0, 0, 0, [(0, .003), (.028, .003), (.030, 0), (.038, .004), (.041, .020), (.0415, .088), (.0405, .0915), (.0385, .090), (.037, .070), (.036, .010)], GL, 'ivory', 22); p.cyl(0, 0, .030, .0365, .001, 'mat_liquid', seg=18, bev=0); p.tube(cr([(.040, 0, .074), (.058, 0, .078), (.068, 0, .058), (.060, 0, .032), (.041, 0, .024)], 3), .0046, GL, 'ivory', 7, sx=1.5, up=(0, 1, 0))
@prop('bedroom_shoebox')
def _(p):
    """a shoebox of small video tapes, his mother's round hand on the lid and on the front: DANNY, MARCH '97 - and nothing after the dash. The lid sits askew"""
    W, D, H = .322, .188, .112; B = 'mat_w3_shoe'; t = .002
    for s in (-1, 1): bx(p, 0, s * (D / 2 - t / 2), 0, W, t, H, B, r=.0005); bx(p, s * (W / 2 - t / 2), 0, 0, t, D - 2 * t, H, B, r=.0005)
    bx(p, 0, 0, .0005, W - .004, D - .004, .002, B, r=0); p.quad(-W / 2 - .0006, 0, H / 2 - .002, .148, .080, 'w3_shoeend', TH, '-x'); r = random.Random(3)
    for i in range(15):   # 8 mm tapes on edge in two rows, spines up
        a, b = i % 8, i // 8; x = -.120 + a * .0345 + r.uniform(-.002, .002); y = -.045 + b * .090; k = r.uniform(-6, 6) if a in (3, 6) else 0
        with p.at(x, y, .003, ry=k): bx(p, 0, 0, 0, .0165, .078, .092 + .003 * (i % 3), PL, ('ivory', 'charcoal', 'ivory')[i % 3], r=.0012); p.quad(0, 0, .0925 + .003 * (i % 3), .0135, .074, None, 'mat_w2h_offwhite', 'z') if i % 4 == 3 else None
        if i % 4 != 3:
            with p.at(x, y, .003 + .0927 + .003 * (i % 3), rz=90, ry=0): p.quad(0, 0, 0, .074, .0145, f'w3_tapelabel_{i % 4 + 1}', TP, 'z')
    with p.at(.056, .001, H - .015, ry=2.6, rz=-1.0):
        lw, ld, lh = W + .008, D + .014, .026; bx(p, 0, 0, lh - .002, lw, ld, .002, B, r=.0006); [bx(p, 0, s * (ld / 2 - t / 2), 0, lw, t, lh - .001, B, r=.0005) for s in (-1, 1)]; [bx(p, s * (lw / 2 - t / 2), 0, 0, t, ld - 2 * t, lh - .001, B, r=.0005) for s in (-1, 1)]; p.quad(0, 0, lh + .0005, lw - .004, ld - .004, 'w3_shoelid', TH, 'z')
    with p.at(.012, -D / 2 - .0008, .045, ry=1.5): p.quad(0, 0, 0, .172, .049, 'w3_shoelid', TH, '-y', crop=(.168, .030, .840, .318))
MATS['mat_w3_shoe'] = M('30455A', smooth=.24, normal='T_cardboard_N.jpg', ns=.12, tile=2.0, detail=.7)
@prop('bedroom_cards')
def _(p):
    """the pack of cards from the shelf: opened, three cards slid out, the seven of hearts uppermost. Lies flat"""
    w, h, t = .0665, .0925, .0190; b = 'mat_w3_cardbox'
    with p.at(.012, .010, 0, rz=-7):
        bx(p, 0, 0, 0, w, h, t, b, r=.0009); p.quad(0, 0, t + .0004, w - .0012, h - .0012, 'w3_card_box', TG, 'z'); p.quad(0, -h / 2 - .0003, t / 2, w - .004, t - .004, None, 'mat_w3_cardedge', '-y')
        with p.at(0, -h / 2 + .0005, t, rx=-24): bx(p, 0, -.0095, -.0003, w - .003, .019, .0006, b, r=0); 
        with p.at(0, -h / 2 + .0002, .0012, rx=0): [bx(p, s * (w / 2 - .0006), -.0065, .001, .0006, .013, t - .003, b, r=0) for s in (-1, 1)]
    for i, (n, x, y, z, a, tilt) in enumerate((('w3_card_3c', -.018, -.071, .0004, 11, 0), ('w3_card_9d', .006, -.078, .0014, -6, 0), ('w3_card_7h', -.012, -.088, .0025, 4, 0))):
        with p.at(x, y, z, rz=a, rx=tilt):
            f = lambda u, v: ((u - .5) * .063, (v - .5) * .088, .0010 * (2 * u - 1) ** 2 + .0003); p.grid(f, 4, 2, TG, region=n); p.grid(lambda u, v: V(*f(1 - u, v)) - V(0, 0, .0003), 4, 2, TG, region='w3_card_back')
MATS.update({'mat_w3_cardbox': M('6E1D2C', smooth=.55, detail=.5), 'mat_w3_cardedge': M('E6DFCB', smooth=.15, normal='T_w2_cord_N.jpg', ns=.4, tile=30.0, detail=.2)})
# ================================================================== a lamp over a table
@prop('lamp_pendant', ao_dist=.12)
def _(p):
    """the table lamps of Bellamy's Home, hung up: the same shade with a brass cap. The flex up to the pipes belongs to the room and starts at the top of the nipple"""
    p.lathe(0, 0, 0, [(.170, 0), (.166, .035), (.140, .12), (.095, .20), (.052, .235), (.050, .235), (.092, .196), (.136, .116), (.162, .033), (.166, 0)], 'mat_fabric_cream', seg=28)
    p.torus(0, 0, .002, .168, .0045, STEEL, 'brass', 28, 6); p.lathe(0, 0, .228, [(0, .16), (.012, .16), (.014, .06), (.030, .045), (.056, .012), (.056, 0), (0, 0)], STEEL, 'brass', 22); p.cyl(0, 0, .37, .006, .07, 'mat_pal_matte', 'black', seg=8); p.cyl(0, 0, .15, .020, .08, STEEL, 'brass', seg=14)
    with p.part('emi_lamp'): p.ball(0, 0, .115, .040, 'emi_warm', seg=14)
