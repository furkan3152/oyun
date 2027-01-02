"""Second wave, small things the chapters put into the world: what the camper lies on and drinks, marks on the floor, the chain of the main doors, the bell, cards, first aid, the yogurt.
Front = -y. Prints: w2_home_small_tex.py"""
from w2_home_kit import *
TH, THG = 'mat_w2h_things', 'mat_w2h_things_gloss'
MATS['mat_w2h_nylon'] = M('33483C', smooth=.46, normal='T_w2_linen_N.jpg', ns=.35, tile=2.5, two=True, detail=.6); MATS['mat_w2h_flannel'] = T('plaid', '86968F', smooth=.1, tile=1.6, two=True)
MATS['mat_w2h_floortape'] = M('A8904E', smooth=.30, normal='T_cardboard_N.jpg', ns=.25, tile=3.0, detail=1.0); MATS['mat_w2h_chain'] = M('8B8D8C', 1.0, .52, normal='T_rust_N.jpg', ns=.35, tile=4.0, detail=1.0); MATS['mat_w2h_pulp'] = M('CFC7B4', smooth=.08, normal='T_w2_linen_N.jpg', ns=.6, tile=5.0, two=True, detail=.2)
NY, FL = 'mat_w2h_nylon', 'mat_w2h_flannel'

@prop('sleeping_bag', recenter=False)
def _(p):
    """sleeping bag 2.0 x .74 m, head end at the front (-y): green nylon, plaid inside. One corner is folded back, the way hotels do it"""
    W, L = .74, 2.0; hw_ = W / 2; r = .022
    def base(x, y, k=1): e = (max(0, 1 - (abs(x) / hw_) ** 6) * max(0, 1 - (abs(y) / (L / 2)) ** 14)) ** .5; q = .22 + .78 * abs(cos(pi * (y + 1) / .20 + .25 * nz((x * 2, y, k), 1.5))) ** .55; return e * q * (1 + .45 * nz((x * 2.5, y * 2.5, k), 1.6)), e
    N, K = 14, 40; X = lambda u: -hw_ + W * u; Y = lambda v: -L / 2 + L * v
    p.grid(lambda u, v: (X(u), Y(v), .012 + .040 * base(X(u), Y(v))[0]), N, K, FL, metres=(W, L)); p.grid(lambda u, v: (X(u), Y(v), .012 - .010 * base(X(u), Y(v))[1]), N, 10, NY, metres=(W, L), flip=True)
    a, b = Vector((-.02, -L / 2 - .001)), Vector((hw_ + .001, -.42)); d = (b - a).normalized(); n = Vector((d.y, -d.x))   # fold line; n points to the corner that is turned back
    def top(x, y, o):
        """middle layer of the upper half, o = offset along its normal"""
        s = (Vector((x, y)) - a).dot(n); h, e = base(x, y, 5); z0 = .036 + .042 * e * (.55 + .45 * cos(pi * x / W)) + .010 * nz((x * 3, y * 2, 9), 1.4); t = .004 + .036 * h; o *= t if o > 0 else .45 * t
        if s <= 0: return (x, y, z0 + o)
        q = Vector((x, y)) - n * s; rr = r + .006
        if s < pi * rr: th = s / rr; c = q + n * (rr + o) * sin(th); return (c.x, c.y, z0 + rr - rr * cos(th) + o * cos(th))
        c = q - n * (s - pi * rr); return (c.x, c.y, z0 + 2 * rr - o * 1.0 - .010 * min(1, (s - pi * rr) / .25))
    for o, m, f in ((1, NY, False), (-1, FL, True)): p.grid(lambda u, v: top(X(u), Y(v), o), 22, 80, m, metres=(W, L), flip=f)
    for f in (lambda t: (X(0) , Y(t)), lambda t: (X(1), Y(t)), lambda t: (X(t), Y(1)), lambda t: (X(t), Y(0))):   # bound edge of the upper half
        p.grid(lambda u, v: Vector(top(*f(u), 1)).lerp(Vector(top(*f(u), -1)), v), 80, 1, 'mat_w2h_garment2')
        p.tube([Vector(top(*f(i / 60), 0)) for i in range(61)], .0040, 'mat_w2h_garment2', None, 5)
    p.tube([(-hw_ - .004, Y(t), .026) for t in (i / 12 for i in range(13))], .0024, STEEL, 'grey', 4); p.tube([(hw_ + .004, Y(.30 + .70 * t), .026) for t in (i / 10 for i in range(11))], .0024, STEEL, 'grey', 4)
    p.extra['head_end'] = 'front (-y in the model, +z in the game)'; p.col(0, 0, 0, W, L, .09)
MATS['mat_w2h_garment2'] = M('1F2D27', smooth=.35, two=True, detail=.4)
@prop('sleeping_bag_rolled', recenter=False)
def _(p):
    """the same bag rolled up and strapped: 62 cm wide, rests on its belly, the plaid shows in the turns of the ends"""
    R, L = .135, .60; n = 72; turns = 3.4; sp = [((.018 + (R - .018) * (i / n) ** .72), 2 * pi * turns * i / n + 1.1) for i in range(n + 1)]; sq = .93; pt = lambda r_, a: (r_ * cos(a), (r_ * sin(a) + R) * sq)
    for s in (-1, 1):
        for i in range(n):
            (r0, a0), (r1, a1) = sp[i], sp[i + 1]; w = .012 if i < n - 8 else .008; q = [pt(r0 - w, a0), pt(r0 + w, a0), pt(r1 + w, a1), pt(r1 - w, a1)]; x = s * (L / 2 + .012 * (1 - r0 / R) - .004 * sin(a0 * 3))
            mid0, mid1 = pt(r0, a0), pt(r1, a1); A = [(x, *q[0]), (x + s * .006, *mid0), (x + s * .006, *mid1), (x, *q[3])]; B = [(x + s * .006, *mid0), (x, *q[1]), (x, *q[2]), (x + s * .006, *mid1)]; f = [(0, 1, 2, 3)] if s < 0 else [(3, 2, 1, 0)]; p.add(A, f, FL, uv=[(v[1] * 3, v[2] * 3) for v in A]); p.add(B, f, NY, uv=[(v[1] * 3, v[2] * 3) for v in B])
    prof = lambda u: 1 - .30 * abs(2 * u - 1) ** 18 - sum(.11 * math.exp(-((u - c) / .035) ** 2) for c in (.27, .73))
    p.grid(lambda u, v: ((u - .5) * L, *(lambda k, a: (R * k * cos(a) * 1.02, R * sq * (1 + k * sin(a))))(prof(u) * (1 + .035 * nz((u * 5, cos(v * 2 * pi) * 2, sin(v * 2 * pi) * 2), 1.4)), 2 * pi * v)), 26, 30, NY, metres=(L, .86), flip=True)
    for c in (.27, .73):
        x = (c - .5) * L; k = .905; p.grid(lambda u, v: (x + (u - .5) * .026, R * k * 1.02 * cos(2 * pi * v), R * sq * (1 + k * sin(2 * pi * v))), 1, 30, 'mat_w2h_garment2', flip=True)
        with p.at(x, -R * k * 1.02 - .002, R * sq * 1.05): p.box(0, 0, -.018, .040, .008, .036, PL, 'black', r=.003, seg=1); bx(p, 0, -.0048, -.010, .024, .002, .020, PL, 'charcoal', r=0)
        p.tube(cr([(x, -R * k - .004, R * .9), (x + .004, -R * k - .012, R * .55), (x - .004, -R * k + .01, R * .2)], 4), .010, 'mat_w2h_garment2', None, 4, sx=.14)
    p.col(0, 0, 0, L, 2 * R, 2 * R * sq)

@prop('water_bottle')
def _(p):
    """half litre of spring water, two thirds left"""
    pr = [(0, .006), (.012, .004), (.022, 0), (.0290, .002), (.0318, .010), (.0318, .040), (.0305, .043), (.0318, .046), (.0318, .118), (.0305, .121), (.0318, .124), (.0318, .138), (.028, .158), (.018, .180), (.0135, .190), (.0135, .197)]
    p.lathe(0, 0, 0, pr, 'mat_plastic_clear', seg=22); p.lathe(0, 0, 0, [(0, .009), (.022, .004), (.0298, .011), (.0303, .040), (.0292, .043), (.0303, .046), (.0303, .1295), (0, .1300)], 'mat_w2h_water', seg=20); p.grid(lambda u, v: (.0323 * sin(2 * pi * (u - .5)), -.0323 * cos(2 * pi * (u - .5)), .049 + .067 * v), 22, 1, THG, region='w2c_water'); p.grid(lambda u, v: (.0320 * sin(2 * pi * (u - .5)), -.0320 * cos(2 * pi * (u - .5)), .049 + .067 * v), 22, 1, MT, 'bone', flip=True)
    p.lathe(0, 0, .192, [(.0160, 0), (.0160, .003), (.0148, .004), (.0148, .015), (.0138, .017), (0, .017)], PL, 'bone', 20); [bx(p, .0148 * cos(q), .0148 * sin(q), .197, .0016, .0016, .011, PL, 'bone', r=0) for q in (2 * pi * i / 14 for i in range(14))]
MATS['mat_w2h_water'] = M('C9DADA', smooth=.96, alpha=.22, detail=0)

@prop('tape_square', ao=False)
def _(p):
    """square of 5 cm cloth tape on the floor, 1.10 m outside; one end has come up, the corners overlap"""
    A, w = 1.10, .05; r = random.Random(4)
    def strip(x, y, rz, L, k, lift):
        with p.at(x, y, 0, rz=rz):
            f = lambda u, v: (-L / 2 + L * u, (v - .5) * w + .0016 * nz((u * 6, k, 0), 1.4) + (.0010 * nz((u * 50, v, k), 1) if u in (0, 1) else 0), .0009 + .0005 * k + .0010 * max(0, nz((u * 9, v * 2, k), 1.6)) + lift * max(0, (u - .955) / .045) ** 1.7); p.grid(f, 40, 2, 'mat_w2h_floortape', metres=(L, w))
            for s in (0, 1): p.grid(lambda u, v: Vector(f(u, s)) * (1 - v) + Vector((f(u, s)[0], f(u, s)[1] * 1.004, max(0, f(u, s)[2] - .0012))) * v, 40, 1, 'mat_w2h_floortape', metres=(L, .002), flip=s == 0)
            if lift: p.grid(lambda u, v: Vector(f(.95 + .05 * u, v)) - Vector((0, 0, .0006)), 4, 2, MT, 'bone', flip=True)
    h = (A - w) / 2; strip(0, -h, .15, A, 0, 0); strip(h, 0, 90.2, A - .006, 1, .016); strip(0, h, 180, A, 0, 0); strip(-h, 0, 270 - .15, A - .004, 1, 0); p.extra['flat'] = True

def chain(p, path, lk=.036, wr=.0036, mat='mat_w2h_chain', col=None, roll0=0):
    """links along a polyline (dense points); every second one stands on edge"""
    P = [Vector(q) for q in path]; L = [0]; [L.append(L[-1] + (b - a).length) for a, b in zip(P, P[1:])]; st = lk - 2 * wr * 1.05; n = int(L[-1] / st)
    def at(s): i = next((i for i in range(len(P) - 1) if L[i + 1] >= s), len(P) - 2); return P[i].lerp(P[i + 1], (s - L[i]) / max(1e-9, L[i + 1] - L[i]))
    for j in range(n):
        a, b = at(j * st), at(min(L[-1], (j + 1) * st)); d = (b - a).normalized(); c = (a + b) / 2; up = Vector((0, 1, 0)) if abs(d.y) < .8 else Vector((1, 0, 0)); e = d.cross(up).normalized(); g = e.cross(d); q = rad(roll0 + 90 * (j % 2) + 9 * nz((j * .7, 0, 0), 1)); e = e * cos(q) + g * sin(q); hl, hw_ = lk / 2 - wr, .0085
        pts = [c + d * (hl - hw_) * sx + (d * cos(t) + e * sin(t)) * hw_ for sx, t in [(1, rad(a_)) for a_ in (90, 45, 0, -45, -90)] + [(-1, rad(a_)) for a_ in (-90, -135, 180, 135, 90)]]; p.tube(pts, wr, mat, col, 5, closed=True)
    return n
def padlock(p, x, y, z, rx=0, ry=0, rz=0, open_=True):
    """hangs from its shackle at (x,y,z)"""
    with p.at(x, y, z, rx=rx, ry=ry, rz=rz):
        p.box(0, 0, -.075, .046, .020, .040, STEEL, 'brass', r=.004, seg=2); bx(p, 0, -.0105, -.062, .010, .0012, .014, MT, 'black', r=.001); lift = .012 if open_ else 0; S = [(-.014, 0, -.040), (-.014, 0, -.016 + lift), (-.010, 0, -.004 + lift), (0, 0, .001 + lift), (.010, 0, -.004 + lift), (.014, 0, -.016 + lift), (.014, 0, -.027 + lift if open_ else -.040)]
        if open_: S = [(sx + .014, 0, sz) for sx, _, sz in S]; S = [((-.014 + sx * .55), -.675 * sx, sz) for sx, _, sz in S]
        p.tube(cr(S, 3), .0035, STEEL, 'steel', 7)
@prop('door_chain', recenter=False, wall=True)
def _(p):
    """chain laid once round the outer pull handle of the main doors, both ends hanging, its padlock open in the last link. The handle is at the origin, front = away from the door"""
    R = .026; L = [(-.030, -.030, -.42), (-.030, -.032, -.25), (-.030, -.034, -.08)] + [(-R * 1.15 * cos(rad(a)), -R * 1.15 * sin(rad(a)), -.01 + .016 * a / 360) for a in range(60, -300, -30)] + [(.020, -.034, -.05), (.026, -.036, -.20), (.024, -.034, -.36), (.030, -.032, -.56)]
    chain(p, cr(L, 5)); padlock(p, .030, -.032, -.565, rz=14); p.extra['pivot'] = 'middle of the handle; hangs .64 m down'
@prop('door_chain_shut', recenter=False, wall=True)
def _(p):
    """the same chain drawn twice through both pull handles (24 cm apart) and locked. Origin in the middle between the handles"""
    g = .12; R = .026; P = []
    for k in range(2): P += [(g + R * 1.2 * cos(rad(a)), R * 1.2 * sin(rad(a)), .02 - .03 * k + .004 * a / 90) for a in (-90, -45, 0, 45, 90)] + [(.04, .018, -.004 - .03 * k), (-.04, .018, -.006 - .03 * k)] + [(-g + R * 1.2 * cos(rad(a)), R * 1.2 * sin(rad(a)), .01 - .03 * k) for a in (90, 135, 180, 225, 270)] + [(-.03, -.036 - .012 * k, -.022 - .034 * k), (.03, -.036 - .012 * k, -.024 - .034 * k)]
    chain(p, cr(P, 4)[:-3]); L = [(-.02, -.052, -.05), (-.026, -.056, -.12), (-.022, -.054, -.22)]; chain(p, cr(L, 5)); padlock(p, .015, -.056, -.052, open_=False, rz=-8); p.extra['pivot'] = 'middle between the handles'

@prop('desk_bell', recenter=False)
def _(p):
    """counter bell with its little card (part `card`); the button (part `button`) goes down 4 mm"""
    p.lathe(0, 0, 0, [(0, 0), (.041, 0), (.043, .003), (.043, .008), (.038, .013), (.012, .016), (0, .016)], GL, 'black', 30); p.cyl(0, 0, .014, .006, .040, STEEL, 'grey', seg=10); p.lathe(0, 0, .019, [(.0375, 0), (.0385, .001), (.0380, .009), (.0335, .021), (.024, .030), (.012, .0345), (.006, .0352), (.0055, .034), (.011, .033), (.023, .0285), (.032, .0195), (.0362, .009), (.0368, .001), (.0375, 0)], STEEL, 'steel', 32)
    with p.part('button', pivot=(0, 0, .054)): p.lathe(0, 0, .053, [(0, 0), (.0038, 0), (.0038, .007), (.0075, .009), (.0085, .012), (.006, .0155), (0, .0165)], STEEL, 'brass', 16)
    with p.part('card', pivot=(-.13, .01, 0)), p.at(-.135, .015, 0, rz=-12): h = .16 * 120 / 190; [p.grid(lambda u, v: ((u - .5) * .16, s * (.026 * (1 - v)), h * v), 1, 1, TH if s < 0 else MT, None if s < 0 else 'cream', region='w2c_bell' if s < 0 else None, flip=s > 0) for s in (-1, 1)]; [p.grid(lambda u, v: ((u - .5) * .16, s * (.0252 * (1 - v)), h * v - .0004), 1, 1, MT, 'cream', flip=s < 0) for s in (-1, 1)]
    p.extra['button'] = 'moves down .004'

@prop('card_occupied', wall=True)
def _(p):
    """hand-lettered card on a loop of string"""
    w = .18; h = w * 150 / 230; p.grid(lambda u, v: ((u - .5) * w, -.0012 - .004 * sin(pi * u) * (1 - .5 * v), h * v), 8, 3, TH, region='w2c_occupied'); p.grid(lambda u, v: ((u - .5) * w, .0006 - .004 * sin(pi * u) * (1 - .5 * v), h * v), 8, 3, MT, 'cream', flip=True)
    p.tube(cr([(-w * .42, -.0010, h - .010), (-w * .30, .002, h + .035), (-.004, .003, h + .088), (0, .003, h + .094), (.004, .003, h + .088), (w * .30, .002, h + .035), (w * .42, -.0010, h - .010)], 4), .0011, MT, 'ivory', 5); [p.torus(s * w * .42, -.0022, h - .010, .0042, .0010, STEEL, 'brass', 10, 4, axis='y') for s in (-1, 1)]

@prop('towel_folded')
def _(p):
    """paper towel, folded once more than the machine folds it"""
    w, d = .24, .115
    for k in range(4):
        z = .0008 + .0030 * k; g = lambda u, v: ((u - .5) * w * (1 - .006 * k), (v - .5) * d * (1 - .01 * k) + .002 * nz((u * 3, k, 0), 1), z + .0024 * (v if k % 2 == 0 else 1 - v) + .0018 * nz((u * 4, v * 3, k), 1.3) + (.010 * max(0, u - .82) ** 1.2 * 3 * (1 if k == 3 else .3))); p.grid(g, 14, 6, 'mat_w2h_pulp', metres=(w, d)); p.grid(lambda u, v: Vector(g(u, v)) - Vector((0, 0, .0007)), 14, 6, 'mat_w2h_pulp', metres=(w, d), flip=True)
        s = 1 if k % 2 == 0 else 0; (p.grid(lambda u, v: Vector(g(u, s)) + Vector((0, (1 if s else -1) * .0016 * sin(pi * v), .0030 * v)), 14, 3, 'mat_w2h_pulp', metres=(w, .01), flip=s == 0) if k < 3 else None)

@prop('pull_station_bagged', wall=True)
def _(p):
    """fire alarm pull station under a clear bag, tied at the neck, with the notice of the site service taped on it"""
    y0 = .0; p.box(0, y0 - .021, .045, .082, .042, .120, 'mat_w2h_firebox', r=.006, seg=2); p.quad(0, y0 - .0426, .105, .074, .074 * 170 / 130, 'w2c_pull', THG); p.box(0, y0 - .050, .100, .062, .016, .014, GL, 'cream', r=.004, seg=2); [p.box(s * .026, y0 - .046, .092, .008, .012, .022, GL, 'cream', r=.002, seg=1) for s in (-1, 1)]; p.box(0, -.002, .04, .098, .004, .130, STEEL, 'grey', r=.002, seg=1)
    def bag(u, v):
        a = 2 * pi * u; t = v; k = 1 - max(0, (t - .72) / .28) ** 1.6 * .93; b = min(1, (t / .10) ** .5) if t < .10 else 1; w = .074 * k * (.55 + .45 * b); d = .046 * k * (.4 + .6 * b); e = 3.2; cx = math.copysign(abs(cos(a)) ** (2 / e), cos(a)); sy = math.copysign(abs(sin(a)) ** (2 / e), sin(a)); q = 1 + .13 * nz((cx * 2.2, sy * 2.2, t * 5), 1.5) + .05 * sin(a * 9) * max(0, t - .6); return (cx * w * q, min(-.0015, -.040 + sy * d * q), .010 + .205 * t)
    p.grid(bag, 40, 16, 'mat_w2h_bag', closed_u=True); p.grid(lambda u, v: (lambda a, r_: (r_ * cos(a) * (1 + .3 * sin(5 * a)), -.040 + r_ * .7 * sin(a), .213 + .036 * v))(2 * pi * u, .006 + .024 * v ** .7), 26, 3, 'mat_w2h_bag', closed_u=True); p.torus(0, -.040, .213, .0072, .0018, PL, 'black', 14, 5); bx(p, .010, -.050, .211, .018, .003, .003, PL, 'black', r=0)
    h = .088 * 160 / 240
    with p.at(.004, -.0945, .036, rx=2, rz=0, ry=-2.5): p.grid(lambda u, v: ((u - .5) * .088, -.002 * sin(pi * u), v * h), 6, 2, TH, region='w2c_oos'); p.grid(lambda u, v: ((u - .5) * .088, .0004 - .002 * sin(pi * u), v * h), 6, 2, MT, 'cream', flip=True); [bx(p, s * .040, -.0014, h - .006, .026, .0006, .012, 'mat_plastic_clear', r=0) for s in (-1, 1)]
MATS['mat_w2h_firebox'] = M('7A2B28', smooth=.62, detail=.7); MATS['mat_w2h_bag'] = M('E6EAE8', smooth=.86, alpha=.26, normal='T_w2_linen_N.jpg', ns=.15, two=True, detail=.4)

@prop('sticker_star', ao=False)
def _(p):
    """gold star the size of a thumb, foil; lies flat, one point towards the front"""
    n = 5; O = [((.034 if i % 2 == 0 else .0148) * sin(pi * i / n), -(.034 if i % 2 == 0 else .0148) * cos(pi * i / n)) for i in range(2 * n)]
    p.add([(x, y, .0005) for x, y in O] + [(0, 0, .0019)], [(i, (i + 1) % 10, 10) for i in range(10)], 'mat_w2h_foil', smooth=False); p.add([(x, y, 0) for x, y in O] + [(x, y, .0005) for x, y in O], [(i, (i + 1) % 10, 10 + (i + 1) % 10, 10 + i) for i in range(10)], 'mat_w2h_foil', smooth=False); p.add([(x, y, 0) for x, y in O] + [(0, 0, 0)], [((i + 1) % 10, i, 10) for i in range(10)], MT, 'cream')
MATS['mat_w2h_foil'] = M('BD9647', 1.0, .74, normal='T_w2_linen_N.jpg', ns=.2, tile=6.0, detail=.7)
@prop('safety_pin', recenter=False, wall=True)
def _(p):
    """closed safety pin, 72 mm; length along x, origin in the middle"""
    r = .00085; q = [(.0335, 0, .0052), (.012, 0, .0074), (-.014, 0, .0072), (-.0290, 0, .0040)]; coil = [(-.0320 + .0036 * cos(rad(a)), .0009 * (a - 60) / 360, .0002 + .0040 * sin(rad(a))) for a in range(60, 660, 40)]; b = [(-.0280, .0016, -.0040), (-.010, .0008, -.0062), (.012, .0002, -.0060), (.0325, 0, -.0044)]
    p.tube(cr(q + coil + b, 3), r, STEEL, 'steel', 6); hd = [(.0290, -.0074), (.0345, -.0070), (.0362, -.002), (.0362, .004), (.0340, .0080), (.0285, .0078), (.0275, .0060), (.0320, .0046), (.0325, 0), (.0318, -.0040), (.0282, -.0056)]
    p.prism(0, 0, 0, hd, .0040, STEEL, 'steel', r=.0005, seg=1)

def cup_y(p, eaten):
    PR = [(0, .004), (.026, .004), (.029, 0), (.0325, .002), (.0335, .006), (.0415, .088), (.0415, .090), (.0455, .0905), (.0458, .092), (.0452, .0935), (.0405, .0935), (.0395, .090), (.0318, .008), (0, .008)]
    p.lathe(0, 0, 0, PR, PL, 'ivory', 32); p.grid(lambda u, v: (lambda r_: (r_ * sin(2 * pi * (u - .5)), -r_ * cos(2 * pi * (u - .5)), .012 + .068 * v))(.0338 + .00025 + (.0415 - .0335) * (.006 + .068 * v) / .082), 36, 1, THG, region='w2c_yogurt')
    with p.at(0, 0, 0, rz=24): p.grid(lambda u, v: (lambda a, r_: (r_ * sin(a), -r_ * cos(a), .034 + .026 * v + .003 * u))((u - .5) * 1.62, .0338 + .0009 + (.0415 - .0335) * (.028 + .026 * v) / .082), 14, 1, TH, region='w2c_gary')
    if not eaten:
        with p.part('lid', pivot=(0, .046, .0935)): p.lathe(0, 0, .0935, [(0, 0), (.044, 0), (.0468, .0004), (.0470, .0008), (.044, .0011), (.040, .0012), (.036, .0022), (0, .0018)], STEEL, 'lightgrey', 32, fn=lambda a, i: 1 + (.006 * sin(a * 23) if i in (2, 3) else 0)); p.grid(lambda u, v: ((u - .5) * (.022 - .008 * v), -.0455 - .012 * v, .0940 - .003 * v * v), 4, 3, STEEL, 'lightgrey', flip=True); p.grid(lambda u, v: ((u - .5) * (.022 - .008 * v), -.0455 - .012 * v, .0936 - .003 * v * v), 4, 3, STEEL, 'lightgrey')
    else:
        p.lathe(0, 0, .024, [(.0340, .012), (.033, .004), (.026, .001), (.012, .0035), (0, .002)][::-1], GL, 'peach', 24, fn=lambda a, i: 1 + .03 * sin(3 * a)); S = [(.004, 0, .026), (.016, .004, .060), (.030, .008, .098), (.046, .012, .140)]
        with p.part('spoon', pivot=(.03, .008, .095)): p.tube(cr(S, 4), .0032, STEEL, 'steel', 6, sx=.5); p.ball(.002, 0, .026, .012, STEEL, 'steel', sc=(.9, .4, 1.4), seg=10, rings=6)
prop('yogurt')(lambda p: cup_y(p, False)); prop('yogurt_eaten')(lambda p: cup_y(p, True))
