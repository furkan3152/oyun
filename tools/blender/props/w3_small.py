"""Third wave, small things: what the last chapters and the endings take into a hand. Things that hang on a hand bone have their origin at the wrist: +z along the fingers, right palm at -x, left palm at +x, thumb at -y (see docs/tech/integration-notes.md)."""
from w2_home_kit import *
from w2_home_small import chain
UV3 = json.load(open(os.path.join(HERE, 'w3_uv.json')))['w3']; PRN.update(UV3)
MATS.update({'mat_w3_things': M(tex='T_w3_things.png', smooth=.20, detail=.4), 'mat_w3_gloss': M(tex='T_w3_things.png', smooth=.74, detail=.35), 'mat_w3_paper': M(tex='T_w3_things.png', smooth=.08, detail=0),
 'mat_w3_gauze': M('F1ECE0', smooth=.06, tex='T_w3_gauze_A.jpg', normal='T_w3_gauze_N.jpg', ns=.9, tile=12.0, two=True, detail=.3), 'mat_w3_forged': M('6E6A66', .75, .42, None, 'T_rust_N.jpg', .55, 3.0, detail=1.0), 'mat_w3_redpaint': M('A3231F', .1, .62, None, 'T_rust_N.jpg', .25, 2.0, detail=.9)})
TH, TG, TP, FO, OB = 'mat_w3_things', 'mat_w3_gloss', 'mat_w3_paper', 'mat_w3_forged', 'mat_w2h_offblack'
def R_(n): return PRN[n][4]
# ================================================================== first aid
@prop('gauze')
def _(p):
    """a roll of gauze from the first aid box, begun: a hand's length of it lies unrolled in front"""
    L, T_ = .072, 6.4; P_ = []
    for i in range(int(T_ * 26) + 1): t = i / 26; a = t * 2 * pi; r = .0055 + .0033 * t + .0006 * nz((t * 1.7, 0, 0), 1); P_.append((r * sin(a), .0266 - r * cos(a) * .97))
    y0, z0 = P_[-1]; k = -1 if y0 < 0 else 1; tail = [(-.018, .0035), (-.030, .0012), (-.045, .0034), (-.060, .0010), (-.078, .0016), (-.096, .0042), (-.108, .0014), (-.122, .0010)]
    i0 = min(range(len(P_) - 26, len(P_)), key=lambda i: P_[i][1]); P_ = P_[:i0 + 1] + tail; n = len(P_) - 1; S_ = [0]; [S_.append(S_[-1] + math.hypot(b[0] - a[0], b[1] - a[1])) for a, b in zip(P_, P_[1:])]; tl = lambda i: max(0, i - i0) / 8
    f = lambda u, v: (lambda i, k: ((v - .5) * (L + .0016 * nz((k * .8, 0, 0), 1, 2)) + .010 * tl(i) ** 2 + .0016 * nz((k * .23, v * 2, 0), 1), P_[i][0] + .004 * tl(i) * (v - .5), P_[i][1] + (.0012 + .0016 * tl(i)) * abs(nz((k * .5, v * 3.1, 0), 1)) + .0002))(round(u * n), min(round(u * n), i0) * 15 / 26 + max(0, round(u * n) - i0))
    p.grid(f, n, 6, 'mat_w3_gauze', metres=(S_[-1], L))
    for i in range(9): x = L * (.02 + .12 * i) - L / 2 + .010; e = f(1, .02 + .12 * i); p.tube([e, (e[0] + .0012 * (-1) ** i, e[1] - .004 - .003 * ((i * 7) % 5) / 5, .0008)], .00022, 'mat_w3_gauze', None, 3)
@prop('pen')
def _(p):
    """ball pen of the house, clicked open; lies on its clip"""
    r = .0047; p.grid(lambda u, v: (.030 - .078 * v + .0, r * sin(2 * pi * u), r + r * cos(2 * pi * u)), 14, 1, 'mat_pal_plastic', 'ivory'); w = .072
    p.grid(lambda u, v: (.027 - w * u if 0 else -.045 + w * u, (r + .00006) * -sin(rad(-52 + 104 * v)) * -1 * -1, r + (r + .00006) * cos(rad(-52 + 104 * v))), 1, 6, TG, region='w3_pen', flip=True)
    p.lathe(-.048, 0, r, [(r, 0), (r * 1.01, .001), (r * .97, .004), (r * .80, .012), (.0021, .0215), (.0013, .0225)][::-1] if 0 else [(r, 0), (r * 1.03, .0008), (r * 1.0, .004), (r * .82, .012), (.0022, .0205)], PL, 'teal', 14, axis='x') if 0 else None
    with p.at(-.048, 0, r, ry=-90): p.lathe(0, 0, 0, [(r, 0), (r * 1.04, .0008), (r * 1.0, .004), (r * .80, .013), (.0023, .021)], PL, 'teal', 14); p.lathe(0, 0, .021, [(.0021, 0), (.0011, .0040), (.00055, .0050), (0, .0054)], STEEL, 'brass', 8)
    with p.at(.030, 0, r, ry=90): p.lathe(0, 0, 0, [(r, 0), (r * 1.05, .0006), (r * 1.05, .017), (r * .9, .0195), (.0030, .0200)], PL, 'teal', 14); p.cyl(0, 0, .0195, .0026, .0075, PL, 'ivory', seg=10, bev=.0008)
    with p.at(0, 0, r, rx=62): p.box(.0275, 0, r + .0008, .038, .0036, .0012, PL, 'teal', r=.0005, seg=1); p.box(.0440, 0, r - .0006, .005, .0036, .0024, PL, 'teal', r=.0004, seg=1); p.ball(.0100, 0, r + .0004, .0013, PL, 'teal', seg=6, rings=4)
# ================================================================== the shutter panel: rolled up, tied, laid down
@prop('wire_coil')
def _(p):
    """what somebody has drawn out of the panel: motor wire rolled up neatly and tied in two places with yellow thread, ends stripped"""
    r = p.rnd; W = 'mat_pal_plastic'
    for k, (col, loops, dz) in enumerate((('darkred', 6, 0), ('black', 7, .004), ('copper', 6, .008))):
        P_ = []; N = 26; ph = k * 2.1
        for i in range(loops * N + 1): t = i / N; a = t * 2 * pi + ph; lay = int(t) % 3; tie = max(abs(cos(a - rad(20))), 0) ** 10; R = .082 + ((int(t) * 5 + k * 3) % 7 - 3) * .0024 * (1 - .75 * tie) + .0022 * nz((t * 2.3, k, 0), 1); z = .0045 + dz * .8 + lay * .0030 * (1 - .4 * tie) + .0016 * nz((t * 3.1, k, 5), 1); P_.append((R * cos(a) * 1.02, R * sin(a) * .97, max(.0022, z)))
        a = loops * 2 * pi + ph; e = Vector(P_[-1]); d = Vector((-sin(a), cos(a), 0)); out = Vector((cos(a), sin(a), 0)); P_ += [e + d * .018 + out * .006, e + d * .040 + out * .018 + V(0, 0, .006), e + d * .058 + out * .036 + V(0, 0, .003 + .004 * k)]
        p.tube(P_, .0019, W if col != 'copper' else GL, col, 5); q = Vector(P_[-1]); g = (q - Vector(P_[-2])).normalized(); p.tube([q, q + g * .010 + V(0, 0, .001), q + g * .017 + V(.002, 0, .0)], .0009, STEEL, 'copper', 5)
        s0 = Vector(P_[0]); d0 = (s0 - Vector(P_[1])).normalized(); p.tube([s0, s0 + d0 * .02 - s0.normalized() * .010 + V(0, 0, .004), s0 + d0 * .034 - s0.normalized() * .024 + V(0, 0, .010)], .0019, W if col != 'copper' else GL, col, 5); q = s0 + d0 * .034 - s0.normalized() * .024 + V(0, 0, .010); p.torus(*(q + (d0 - s0.normalized() * .6) * .005), .0032, .0011, STEEL, 'steel', seg=8, sub=4)
    for a in (20, 200):   # thread: seven turns side by side, a small careful bow
        c = Vector((.0825 * cos(rad(a)) * 1.02, .0825 * sin(rad(a)) * .97, .0098)); o = Vector((cos(rad(a)), sin(rad(a)), 0)); t = Vector((-sin(rad(a)), cos(rad(a)), 0)); Q = [c + t * (-.0045 + .0090 * i / 70) + o * .0122 * cos(i / 10 * 2 * pi) + V(0, 0, .0092 * sin(i / 10 * 2 * pi)) for i in range(71)]; Q = [V(v.x, v.y, max(.0008, v.z)) for v in Q]; p.tube(Q, .00075, MT, 'yellow', 4)
        K = c + V(0, 0, .0102); p.ball(*K, .0019, MT, 'yellow', seg=6, rings=4)
        for s in (-1, 1): p.tube(cr([K, K + t * s * .009 + o * .004 + V(0, 0, .004), K + t * s * .017 + o * .001 + V(0, 0, .0005), K + t * s * .010 - o * .003 + V(0, 0, .0005), K], 4), .0007, MT, 'yellow', 4); p.tube(cr([K, K + t * s * .006 - o * .008 + V(0, 0, -.001), K + t * s * .010 - o * .018 + V(0, 0, -.007)], 4), .0007, MT, 'yellow', 4)
# ================================================================== the door from outside
@prop('jack_handle', recenter=False)
def _(p):
    """the iron from her boot: wheel socket at one end, flattened at the other. In the right fist: runs along the thumb side"""
    with p.at(-.043, 0, .096):
        r = .0088; P_ = cr([(0, .085, 0), (0, .02, 0), (0, -.12, 0), (0, -.235, 0), (0, -.262, .004), (0, -.283, .018), (0, -.296, .040), (0, -.300, .055)], 5); p.tube(P_, r, FO, None, 12)
        with p.at(0, -.300, .052): p.lathe(0, 0, 0, [(0, -.004), (.0125, -.004), (.0145, 0), (.0145, .030), (.0135, .032), (.0112, .032), (.0108, .012), (0, .012)], FO, None, 12); p.lathe(0, 0, .0125, [(.0111, 0), (.0095, .0195)][::-1], 'mat_w2h_dark', None, 6)
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); [setattr(v, 'co', V(v.co.x * (.0165 if v.co.y < 0 else .024), .082 + (v.co.y + .5) * .060, v.co.z * (.0165 if v.co.y < 0 else .0032) + (0 if v.co.y < 0 else -.005))) for v in bm.verts]; bmesh.ops.bevel(bm, geom=bm.edges[:], offset=.0014, segments=2, affect='EDGES'); p.bm(bm, FO)
        p.tube([(0, y, 0) for y in (-.03, .055)], r + .0007, 'mat_w3_redpaint', None, 12, caps=False); [p.torus(0, y, 0, r - .0002, .0011, FO, None, seg=12, sub=4, axis='y') for y in (-.032, .057)]
    p.extra.update(hold='RightHand bone, offset 0, rotation of the bone: grip in the fist, .40 m of iron on the thumb side', grip=[.043, .096, 0])
@prop('door_handle_torn', recenter=False)
def _(p):
    """the long brass pull of the main doors, bent by three blows, both feet torn out of the glass"""
    B = 'mat_pal_metal'; x, y = .035, -.012; z0, z1 = -.085, .695; bend = lambda t: .034 * math.exp(-((t - .40) / .16) ** 2)
    P_ = [(x + bend(t) * .9, y + bend(t) * .30, z0 + (z1 - z0) * t) for t in [i / 22 for i in range(23)]]; p.tube([(x, y + .052, z0 - .020), (x, y + .030, z0 - .022), (x, y + .008, z0 - .014)] + P_ + [(x, y + .008, z1 + .014), (x + .004, y + .030, z1 + .024), (x + .010, y + .046, z1 + .028)], .0165, B, 'brass', 12)
    for k, (zz, xx, yy, tilt) in enumerate(((z0 - .020, x, y + .054, 0), (z1 + .028, x + .011, y + .048, 16))):
        with p.at(xx, yy, zz, rx=-tilt, ry=tilt * .4):
            p.lathe(0, 0, 0, [(0, 0), (.0285, 0), (.030, .002), (.030, .005), (.0265, .008), (.0165, .009)][::-1] if 0 else [(.0165, -.004), (.0265, -.003), (.030, 0), (.030, .0032), (.0285, .005), (0, .005)], B, 'brass', 20, axis='-y')
            p.lathe(0, .005, 0, [(.0235, 0), (.0235, .0035), (0, .0035)], 'mat_w2h_rubber', None, 16, axis='-y'); b = 1 if k else -1
            p.tube(cr([(0, .006, 0), (0, .020, .001 * b), (.002, .031, .006 * b), (.004, .038, .013 * b)], 3), .0050, STEEL, 'steel', 8); [p.torus(0, .010 + i * .0032, 0, .0050, .0009, STEEL, 'steel', seg=8, sub=4, axis='y') for i in range(4)]
            for i in range(5):   # glass that stayed under the foot
                a = i * 1.35 + k; w = .012 + .006 * ((i * 3) % 4) / 3; c = V(.024 * cos(a), .0062, .024 * sin(a)); o = V(cos(a), 0, sin(a)); t = V(-sin(a), 0, cos(a)); A = [c - t * w * .6, c + t * w * .5, c + o * w * 1.25 + t * w * (.35 - .2 * (i % 3))]; q = V(0, .006, 0); p.add(A + [v + q for v in A], [[0, 1, 2], [5, 4, 3], [0, 3, 4, 1], [1, 4, 5, 2], [2, 5, 3, 0]], 'mat_w2h_carglass', smooth=False)
    for t in (.30, .39, .47): v = P_[round(t * 22)]; p.box(v[0] + .0150, v[1], v[2] - .006, .005, .018, .012, 'mat_w3_forged', r=.002, seg=1)
    p.extra.update(hold='LeftHand bone, offset 0, rotation of the bone: she holds it by one end, .7 m of brass hang out of the hand', lies='Euler(90, any, 0), origin 3 cm over the ground')
@prop('bolt_cutter')
def _(p):
    """two arms of tube, forged jaws. Parts `arm_l`, `arm_r` turn about y (up) at the bolt: +-14 degrees = jaws open"""
    piv = (0, -.205, .016)
    for s, n in ((-1, 'arm_r'), (1, 'arm_l')):
        with p.part(n, pivot=piv):
            z = .016; P_ = cr([(s * .020, -.135, z), (s * .030, -.10, z), (s * .050, -.02, z), (s * .058, .10, z), (s * .052, .27, z), (s * .050, .37, z)], 4); p.tube(P_, .0122, 'mat_w3_redpaint', None, 12)
            G = P_[-9:]; p.tube(G, [.0158] * len(G), RB_, None, 12); [p.torus(*(Vector(q)), .0155, .0017, RB_, None, seg=12, sub=4, axis='y') for q in G[1:-1]]; p.ball(*G[-1], .0158, RB_, None, seg=12, rings=6, sc=(1, .5, 1))
            p.prism(0, 0, z - .008, [(s * a, b) for a, b in ((.003, -.128), (.032, -.110), (.038, -.150), (.034, -.185), (.012, -.196), (-.004, -.180), (.002, -.150))][::s], .016, FO, None, r=.0025, seg=2, axis='z')
            k = -s; p.prism(0, 0, z - .0065 + .0, [(k * a, b) for a, b in ((-.006, -.192), (.018, -.186), (.028, -.205), (.030, -.235), (.022, -.262), (.0012, -.276), (.0008, -.236), (-.010, -.222))][::-s], .013, FO, None, r=.0022, seg=2, axis='z'); p.prism(0, 0, z - .004, [(k * .0008, -.238), (k * .007, -.240), (k * .007, -.272), (k * .0012, -.275)][::-s], .008, STEEL, 'steel', r=.0008, seg=1, axis='z')
            p.cyl(s * .026, -.150, z - .0125, .0072, .025, STEEL, 'steel', seg=6, bev=.001)
    for sx in (0,): p.cyl(0, -.205, .0022, .0105, .0276, STEEL, 'steel', seg=6, bev=.0015); p.cyl(0, -.205, .0010, .0060, .030, STEEL, 'steel', seg=10, bev=.001)
    for zz in (.0040, .0250): p.box(0, -.205, zz, .046, .036, .0032, FO, r=.0014, seg=1)
    p.extra.update(hold='both hands at the grips, .57 m from the edge of the jaws; the edge looks to the front (+z)')
RB_ = 'mat_w2h_rubber'
@prop('tape_roll', recenter=False)
def _(p):
    """packing tape round Zoe's wrist: origin in the middle of the hole, axis = y (up) = along the forearm when it hangs on the bone of the hand or the forearm"""
    h = .024; p.lathe(0, 0, 0, [(.0385, -h), (.0385, h)][::-1], TH, None, 40, uv=None) if 0 else p.grid(lambda u, v: (.0385 * cos(-2 * pi * u), .0385 * sin(-2 * pi * u), -h + 2 * h * v), 36, 1, TH, region='w3_tapecore')
    p.lathe(0, 0, 0, [(.0385, -h), (.0415, -h), (.0415, -h + .0003)], 'mat_w2h_carton', None, 36); p.lathe(0, 0, 0, [(.0415, h - .0003), (.0415, h), (.0385, h)], 'mat_w2h_carton', None, 36)
    fr = [(.0415, -h + .0008), (.0525, -h + .0004), (.0530, -h + .0012), (.0530, h - .0012), (.0525, h - .0004), (.0415, h - .0008)]; p.lathe(0, 0, 0, fr, 'mat_w3_tape', None, 40)
    P_ = [(.0533 * cos(a), .0533 * sin(a)) for a in (rad(-20 + 6 * i) for i in range(5))]; P_ += [(.0520, .0095), (.0528, .0165), (.0560, .0235), (.0562, .0275), (.0538, .0262), (.0535, .0225)]; f = lambda u, v: (*P_[round(u * (len(P_) - 1))], (-h + .001 + (2 * h - .002) * v) * (1 + .02 * u)); p.grid(f, len(P_) - 1, 2, 'mat_w3_tape', metres=(.05, .048)); p.grid(lambda u, v: V(*f(u, v)) - V(.0004, 0, 0), len(P_) - 1, 2, 'mat_w3_tape', metres=(.05, .048), flip=True)
    p.extra.update(hold='bone of the hand or the forearm, offset 0, rotation of the bone: a bracelet, hole 7.7 cm')
MATS['mat_w3_tape'] = M('A98F68', smooth=.88, detail=.45)
@prop('missing_sheet', recenter=False, ao=False)
def _(p):
    """the sheet of the last night, 235 x 332 mm, origin in the middle, print to the front. Part `tape`: four strips, hide it until it sticks"""
    W, H_ = .235, .332; o = lambda u, v: -.0006 - .006 * (max(0, u + (1 - v) - 1.55) ** 1.6 + .7 * max(0, (1 - u) + v - 1.6) ** 1.6) * 1.0 + .0009 * nz((u * 2, v * 3, 0), 1.3); p.grid(lambda u, v: ((u - .5) * W, o(u, v), (v - .5) * H_), 10, 12, TP, region='w3_missing'); p.grid(lambda u, v: ((.5 - u) * W, o(1 - u, v) + .0003, (v - .5) * H_), 10, 12, TP, region='w3_missing_back')
    with p.part('tape', pivot=(0, 0, 0)):
        for sx, sz, a in ((-1, 1, 41), (1, 1, -47), (-1, -1, -44), (1, -1, 48)):
            with p.at(sx * W * .478, -.0022, sz * H_ * .485, ry=a): p.grid(lambda u, v: ((u - .5) * .078, .0014 * abs(2 * u - 1) ** 2, (v - .5) * .036), 6, 1, 'mat_w3_tapeclear', metres=(.07, .036)); p.grid(lambda u, v: ((.5 - u) * .078, .0014 * abs(2 * u - 1) ** 2 + .0002, (v - .5) * .036), 6, 1, 'mat_w3_tapeclear', metres=(.07, .036))
MATS['mat_w3_tapeclear'] = M('D9C598', smooth=.88, alpha=.42, detail=.4)
# ================================================================== thirty-two years on a desk
@prop('kettle')
def _(p):
    """the electric kettle of the security office, chrome gone dull, still warm. Part `lid`"""
    CH = 'mat_w3_dullchrome'; p.lathe(0, 0, 0, [(0, .004), (.060, .004), (.064, 0), (.071, 0), (.073, .004), (.073, .020), (.069, .024)], PL, 'black', 28); body = [(.069, .024), (.0755, .030), (.0785, .050), (.0770, .085), (.0705, .118), (.0600, .142), (.0520, .150), (.0505, .1535), (.0475, .1535), (.0470, .148)]; p.lathe(0, 0, 0, body, CH, None, 32)
    with p.part('lid', pivot=(0, 0, .150)): p.lathe(0, 0, .1500, [(.0466, 0), (.0466, .0035), (.0440, .0060), (.030, .0115), (.012, .0140), (0, .0142)], CH, None, 28); p.lathe(0, 0, .1635, [(.0050, 0), (.0050, .006), (.0125, .010), (.0140, .016), (.0110, .021), (0, .0225)], PL, 'black', 16)
    sp = cr([(0, -.062, .088), (0, -.086, .098), (0, -.104, .118), (0, -.118, .139)], 4); p.tube(sp, [.0190 - .0100 * (i / (len(sp) - 1)) ** .7 for i in range(len(sp))], CH, None, 14, caps=False); e = Vector(sp[-1]); d = (e - Vector(sp[-2])).normalized(); n = d.cross(V(1, 0, 0)); p.tube([e, e + d * .0010], [.0093, .0098], CH, None, 14, caps=False); p.lathe(*(e - d * .006), [(.0088, 0), (0, .0001)][::-1], 'mat_w2h_dark', None, 12) if 0 else None
    p.tube([e - d * .004, e - d * .0035], [.0090, .0090], 'mat_w2h_dark', None, 14)
    hd = cr([(0, .050, .1455), (0, .074, .1700), (0, .100, .1720), (0, .117, .150), (0, .116, .110), (0, .104, .072), (0, .086, .052), (0, .074, .048)], 4); p.tube(hd, [.0085 + .0030 * sin(pi * min(1, i / (len(hd) - 1) * 1.05)) for i in range(len(hd))], PL, 'black', 10, sx=1.35, up=(0, 0, 1)); [p.cyl(0, y, z, .0105, .008, CH, None, seg=12, axis='-y', bev=.002) for y, z in ((.071, .048),)]
    p.box(0, .073, .008, .040, .026, .022, PL, 'black', r=.005, seg=2); p.box(0, .0872, .014, .014, .004, .008, GL, 'darkred', r=.001, seg=1)
    C_ = cr([(.012, .083, .016), (.030, .104, .009), (.075, .118, .0035), (.118, .080, .0032), (.124, .010, .0032), (.110, -.050, .0034), (.128, -.075, .0034), (.142, -.048, .0034), (.134, .030, .0100), (.128, .070, .0100), (.136, .118, .0036)], 5); p.tube(C_, .0032, 'mat_w2h_rubber', None, 7); q = Vector(C_[-1])
    with p.at(q.x, q.y + .012, 0, rz=8): p.box(0, 0, .0004, .024, .030, .016, 'mat_w2h_rubber', r=.004, seg=2); [bx(p, s * .0063, .023, .0052, .0016, .018, .0066, STEEL, 'brass', r=.0004) for s in (-1, 1)]
MATS['mat_w3_dullchrome'] = M('B9BABA', 1.0, .74, detail=1.0)
@prop('glasses')
def _(p):
    """reading glasses, one arm mended with tape. Parts `temple_l`, `temple_r` fold inwards about y (up)"""
    F_ = 'mat_w3_tortoise'; se = lambda q, e: math.copysign(abs(q) ** e, q); L = lambda s, k=1.0: [(s * (.0335 + .0232 * se(cos(a), .62) * (1 + .05 * sin(a)) * k), 0, .0190 + .0163 * se(sin(a), .70) * k) for a in [2 * pi * i / 32 for i in range(32)]]; tilt = lambda P_: [(x, -.0480 - .0045 * (abs(x) / .058) ** 0 + .0035 * (abs(x) / .058) ** 2 * 1.0 + (z - .02) * -.10, z) for x, _, z in P_]
    for s in (-1, 1):
        rim = tilt(L(s)); p.tube(rim, .0017, F_, None, 6, closed=True, sx=1.0); lens = tilt(L(s, .955)); c = Vector((s * .0335, -.0505, .0190)); N_ = len(lens); f = [[i, (i + 1) % N_, N_] for i in range(N_)]; p.add([*lens, tuple(c)], f if s < 0 else f, 'mat_pane'); p.add([V(*v) + V(0, .0009, 0) for v in lens] + [c + V(0, .0009, 0)], [q[::-1] for q in f], 'mat_pane')
        p.tube(cr([(s * .0565, -.0455, .0265), (s * .0625, -.0450, .0275), (s * .0668, -.0425, .0275)], 2), .0023, F_, None, 6); p.tube(cr([(s * .0140, -.0485, .0150), (s * .0105, -.0445, .0120), (s * .0095, -.0425, .0085)], 2), [.0009] * 5, STEEL, 'brass', 5); p.ball(s * .0092, -.0420, .0078, .0036, 'mat_plastic_clear', None, sc=(.5, .7, 1.2), seg=8, rings=5)
        with p.part('temple_l' if s > 0 else 'temple_r', pivot=(s * .0668, -.0415, .0275)):
            T = cr([(s * .0668, -.0420, .0275), (s * .0680, -.010, .0272), (s * .0675, .035, .0262), (s * .0655, .068, .0235), (s * .0635, .086, .0130), (s * .0622, .098, .0030)], 4); p.tube(T, [.0017 + .0009 * i / len(T) for i in range(len(T))], F_, None, 6, sx=.62, up=(0, 0, 1)); p.box(s * .0668, -.0400, .0252, .0030, .0050, .0046, STEEL, 'brass', r=.0005, seg=1)
            if s < 0: [p.tube([T[i], T[i + 1]], .0036 + .0003 * (i % 2), 'mat_w2h_offwhite', None, 8, sx=.72, up=(0, 0, 1)) for i in (1, 2)]
    p.tube(cr([(-.0125, -.0498, .0245), (-.0060, -.0520, .0275), (0, -.0526, .0282), (.0060, -.0520, .0275), (.0125, -.0498, .0245)], 3), .0019, F_, None, 7)
MATS['mat_w3_tortoise'] = M('4A2A16', smooth=.88, normal=None, detail=.7)
@prop('umbrella')
def _(p):
    """a man's umbrella, rolled and buttoned, lying; the handle to the front (+z)"""
    CL = 'mat_w3_umbrella'; L0, L1 = -.255, .395; n = 96; seg = 48
    with p.at(0, 0, .0265):
        prof = lambda t: lerpt_([(0, .0085), (.03, .0150), (.12, .0215), (.35, .0250), (.62, .0235), (.85, .0165), (.95, .0100), (1, .0060)], t)
        def f(u, v): a = 2 * pi * u; q = prof(v); w = a * 8 + v * 9.5; k = .84 + .22 * (abs(((w / (2 * pi)) % 1) - .5) * 2) ** .8 + .03 * nz((cos(a) * 2, v * 9, sin(a) * 2), 1); b = 1 - .20 * math.exp(-((v - .30) / .022) ** 2); return (q * k * b * cos(a), L0 + (L1 - L0) * v, max(-.0262, q * k * b * sin(a)))
        p.grid(f, seg, 22, CL, metres=(.16, .65), closed_u=True, flip=False)
        yb = L0 + (L1 - L0) * .30; p.tube([(.0212 * cos(a), yb, max(-.0255, .0212 * sin(a))) for a in [2 * pi * i / 20 for i in range(20)]], .0012, CL, None, 6, closed=True, sx=6.5, up=(1, 0, 0)); p.cyl(.013, yb, .0175, .0052, .0022, STEEL, 'steel', seg=12, bev=.0006)
        for i in range(8): a = i * pi / 4 + .2; q = V(.0135 * cos(a), L0 - .003, max(-.021, .0135 * sin(a))); p.tube([q + V(0, .012, 0), q], .0016, STEEL, 'steel', 6)
        p.bar((0, L0 + .01, 0), (0, L0 - .060, 0), .0058, STEEL, 'steel', 10); p.lathe(0, L0 - .058, 0, [(.0072, 0), (.0085, .003), (.0085, .010), (.0110, .013), (.0110, .018)][::-1] if 0 else [(.0100, 0), (.0105, .002), (.0105, .012), (.0088, .015), (.0088, .020)], STEEL, 'brass', 14, axis='y')
        H_ = cr([(0, L0 - .072, 0), (0, L0 - .120, .0), (0, L0 - .158, .001), (.012, L0 - .188, .002), (.040, L0 - .204, .002), (.068, L0 - .190, .001), (.080, L0 - .160, -.002), (.081, L0 - .138, -.004)], 5); p.tube(H_, [.0098 + .0012 * sin(pi * i / len(H_)) for i in range(len(H_))], 'mat_w2h_walnut', None, 12); p.ball(*H_[-1], .0100, 'mat_w2h_walnut', seg=12, rings=6, sc=(1, .5, 1))
        p.bar((0, L1 - .01, 0), (0, L1 + .055, 0), .0042, STEEL, 'steel', 8); p.lathe(0, L1 + .030, 0, [(.0042, 0), (.0056, .002), (.0050, .034), (.0030, .038), (0, .0385)], STEEL, 'brass', 10, axis='-y')
def lerpt_(T_, x):
    for (a, b), (c, d) in zip(T_, T_[1:]):
        if x <= c: k = max(0, (x - a)) / (c - a); return b + (d - b) * k * k * (3 - 2 * k)
    return T_[-1][1]
MATS['mat_w3_umbrella'] = M('1C1D22', smooth=.34, normal='T_w2_linen_N.jpg', ns=.35, tile=5.0, two=True, detail=.6)
@prop('glove')
def _(p):
    """one white cotton glove, the kind a showman wears, lying as it was dropped; three lines stitched on the back, the button open"""
    J = json.load(open(os.path.join(HERE, 'w2_tools_hand.json'))); vs = [V(-v[0], v[1], v[2]) for v in J['v']]; me = bpy.data.meshes.new('h'); me.from_pydata([tuple(v) for v in vs], [], J['f']); bm = bmesh.new(); bm.from_mesh(me); bpy.data.meshes.remove(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, .004, 0), plane_no=(0, 1, 0), clear_inner=True); bm.normal_update()
    for v in bm.verts: v.co += v.normal * .0019
    for _i in range(2): bmesh.ops.smooth_vert(bm, verts=bm.verts, factor=.4, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    ed = [e for e in bm.edges if e.is_boundary]; loop = sorted({v for e in ed for v in e.verts}, key=lambda v: math.atan2(v.co.z - sum(q.co.z for e in ed for q in e.verts) / (2 * len(ed)), v.co.x)); rim = [v.co.copy() for v in loop]; c = sum(rim, V(0, 0, 0)) / len(rim)
    zc = lambda y: -.020 if y < .10 else -.020 - (y - .10) * .10
    def lay(q):   # the hand has gone out of it: it sinks, the fingers come to the table
        k = q.y; e = max(0, k - .085); z = (q.z - zc(k)) * (.66 - 1.2 * max(0, .05 - k) * 0) ; z += .0022 * nz((q.x * 60, q.y * 60, 0), 1) + .0018 * nz((q.x * 140, q.y * 90, 3), 1); return V(q.x + .10 * e * e * 8 * .3, k, z)
    for v in bm.verts: v.co = lay(v.co)
    pts = [v.co.copy() for v in bm.verts]; low = []
    for q in pts: low.append(min(w.z for w in pts if (w.x - q.x) ** 2 + (w.y - q.y) ** 2 < .0085 ** 2))
    for v, l in zip(bm.verts, low): h = (v.co.z - l) * (.92 - .25 * min(1, max(0, v.co.y - .09) / .04)); v.co.z = .0004 + h
    for _i in range(2): bmesh.ops.smooth_vert(bm, verts=[v for v in bm.verts if v.co.z > .003], factor=.35, use_axis_z=True)
    CT = 'mat_w3_cotton'; N_ = 36; q0 = [V(*(lay(c + V(.036 * cos(a) * 1.0, 0, .0245 * sin(a))))) for a in [2 * pi * i / N_ for i in range(N_)]]
    rr = sorted([v.co.copy() for v in loop], key=lambda v: math.atan2(v.z - .012, v.x - c.x)); p.bm(bm, CT)
    def cuff(u, v):
        a = 2 * pi * u; x = c.x + (.0335 + .012 * v) * cos(a); z = .0135 + (.0165 - .006 * v) * sin(a) + .0022 * nz((cos(a) * 2, v * 2, sin(a) * 2), 1.2) * v; y = .010 - .058 * v
        if v == 0: d = V(cos(a), 0, sin(a)); best = max(rr, key=lambda w: (w.x - c.x) * d.x / .034 + (w.z - .0135) * d.z / .017); return (best.x, best.y + .002, best.z)
        return (x, y, max(.0010 + .0004 * (v > .9), z))
    p.grid(cuff, N_, 6, CT, metres=(.22, .06), closed_u=True); p.tube([cuff(i / N_, 1) for i in range(N_)], .0011, CT, None, 5, closed=True); p.grid(lambda u, v: V(*cuff(u, 1 - v * .9)) * 1.0 + V((c.x - cuff(u, 1 - v * .9)[0]) * .05, 0, -.0012 if sin(2 * pi * u) > 0 else .0009), N_, 3, CT, metres=(.22, .06), closed_u=True)
    bv = BVHTree.FromPolygons([v for v in p.parts[p.cur]['v']], [f for f in p.parts[p.cur]['f']]); j = {k: V(-v[0], v[1], v[2]) for k, v in J['j'].items()}
    for k in ('2-1', '3-1', '4-1'):
        b = j[k]; P_ = []
        for i in range(9): t = i / 8; x = b.x * (.55 + .45 * t) + c.x * .45 * (1 - t); y = .034 + (b.y - .012 - .034) * t; h = bv.ray_cast(V(x, y, .2), V(0, 0, -1)); P_.append(h[0] + V(0, 0, .0004) if h[0] else None)
        P_ = [q for q in P_ if q is not None]; p.tube(P_, .00095, CT, None, 5) if len(P_) > 3 else None
    h = bv.ray_cast(V(c.x + .004, -.030, .2), V(0, 0, -1)); p.ball(*(h[0] + V(0, 0, .0008)), .0042, GL, 'ivory', sc=(1, 1, .45), seg=12, rings=5) if h[0] else None
    p.extra['side'] = 'right hand, back up'
MATS['mat_w3_cotton'] = M('E8E3D7', smooth=.10, normal='T_w2_linen_N.jpg', ns=.55, tile=7.0, two=True, detail=.9)
@prop('desk_phone')
def _(p):
    """push-button desk set of the security office. Parts: `handset` (lift it by y), `emi_led` = the lamp of the night forwarding. Names under the window; the card with Gary's number goes there as well"""
    BC, W, D = 'cream', .205, .228; bd = 'mat_w3_beige'
    side = [(-D / 2, .006), (D / 2, .006), (D / 2, .060), (D / 2 - .012, .072), (D / 2 - .070, .070), (-D / 2 + .010, .026), (-D / 2, .018)]; p.prism(0, 0, 0, side, W, bd, None, r=.0055, seg=2, axis='x'); [p.cyl(sx * .08, sy * .09, 0, .008, .007, 'mat_w2h_rubber', seg=10, bev=.001) for sx in (-1, 1) for sy in (-1, 1)]
    a = math.degrees(math.atan2(.070 - .026, (D / 2 - .070) + D / 2 - .010)); org = (0, -D / 2 + .010, .026)
    with p.at(*org, rx=a):   # the sloping face: x across, y up the slope
        X = .046; [p.box(X + (i % 3 - 1) * .0205, .062 - (i // 3) * .0165, .0005, .0165, .0128, .0062, bd, r=.0016, seg=1) for i in range(12)]; u = lambda i, k: (i + k) / 3
        [p.quad(X + (i % 3 - 1) * .0205, .062 - (i // 3) * .0165, .00685, .0145, .0109, 'w3_phonekeys', TG, 'z', crop=((i % 3 + .02) / 3, 1 - (i // 3 + .98) / 4, (i % 3 + .98) / 3, 1 - (i // 3 + .02) / 4)) for i in range(12)]
        p.box(X, .0375, -.0020, .070, .074, .0026, PL, 'charcoal', r=.002, seg=1); p.box(X + .004, .1115, -.0005, .078, .043, .0022, PL, 'charcoal', r=.002, seg=1); p.quad(X + .004, .1115, .00185, .072, .0415, 'w3_phonecard', TH, 'z'); p.quad(X + .004, .1115, .0030, .073, .0412, None, 'mat_pane', 'z')
        for i in range(5): p.box(.0935, .068 - i * .0145, .0004, .0125, .0105, .0038, PL, 'lightgrey', r=.0012, seg=1); p.quad(.0935, .068 - i * .0145, .0043, .0112, .0088, 'w3_phonelines', TG, 'z', crop=(.05, 1 - (i * 43 + 41) / 220, .95, 1 - (i * 43 + 6) / 220))
        with p.part('emi_led', pivot=(.0935, .090, .003)): p.box(.0935, .0895, .0005, .009, .0045, .0034, 'emi_red', r=.001, seg=1)
        for y in (.004, .124): p.box(-.052, y + .012, -.004, .054, .036, .010, bd, r=.005, seg=2)   # cradle
        for y in (.010, .142): [p.box(-.052 + s * .025, y + .004, .002, .006, .022, .013, bd, r=.0025, seg=1) for s in (-1, 1)]
        p.box(-.052, .134, .004, .010, .010, .007, PL, 'white', r=.002, seg=1)
        with p.part('handset', pivot=(-.052, .076, .022)):
            H_ = cr([(-.052, -.014, .013), (-.052, .002, .025), (-.052, .035, .034), (-.052, .076, .036), (-.052, .117, .034), (-.052, .150, .025), (-.052, .166, .013)], 4); p.tube(H_, [.0155 + .004 * abs(2 * i / (len(H_) - 1) - 1) ** 2 for i in range(len(H_))], bd, None, 14, sx=1.42, up=(0, 0, 1))
            for y, r in ((.006, .0245), (.146, .0245)): p.lathe(-.052, y, .0055, [(0, .0022), (r * .74, .0010), (r * .86, 0), (r, .002), (r * 1.02, .010), (r * .92, .020), (r * .6, .026), (0, .027)], bd, None, 22); [p.cyl(-.052 + .009 * cos(q), y + .009 * sin(q), .0050, .0014, .002, 'mat_w2h_dark', seg=6, bev=0) for q in [i * pi / 3 for i in range(6)]]
    # coiled cord from the lower end of the handset round the left side, line cord at the back
    c0 = Matrix.Translation(org) @ rot(a) @ V(-.052, -.020, .012); C_ = cr([c0, c0 + V(-.010, -.016, -.010), (-.085, -.150, .0085), (-.128, -.128, .0078), (-.150, -.070, .0078), (-.146, -.010, .0078), (-.128, .040, .0085), (-.108, .055, .014), (-.100, .056, .018)], 26); S_ = []; L = 0; T0 = None
    for i, v in enumerate(C_):
        d = (C_[min(len(C_) - 1, i + 1)] - C_[max(0, i - 1)]).normalized(); L += (v - C_[i - 1]).length if i else 0; n = V(0, 0, 1); b = d.cross(n).normalized(); n = b.cross(d); k = min(1, i / 14, (len(C_) - 1 - i) / 10); q = i * 2 * pi / 6.0; S_.append(v + (b * cos(q) + n * sin(q)) * .0056 * max(.0, k))
    p.tube(S_, .00155, bd, None, 4); p.tube(cr([(.05, D / 2 - .003, .014), (.052, D / 2 + .020, .006), (.066, D / 2 + .040, .0024), (.100, D / 2 + .052, .0022)], 4), .0021, bd, None, 5)
MATS['mat_w3_beige'] = M('CFC5AE', smooth=.52, detail=.9)
