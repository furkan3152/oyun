from lib.arch import *
from .concourse import ribbon, WARM
Z = {}
def zone(f): Z[f.__name__] = f; return f
def soffit(z, d, y, mat, face, trim='mat_brass', lamp=2.2, power=26, skip='', glow=None, color=WARM):
    """dropped perimeter ceiling d deep at height y (rel floor) with downlights, returns inner polygon"""
    r = z.reg; x0, z0, x1, z1 = r.bounds; a, b, c, e = (0 if q in skip else d for q in 'wnes'); inn = sbox(x0 + a, z0 + b, x1 - c, z1 - e); ring = r.difference(inn); z.flat(ring, '-y', z.y + y, mat)
    P = []
    for s_, p, q, pl, k in (('n', x0 + a, x1 - c, '+z', z0 + b), ('s', x0 + a, x1 - c, '-z', z1 - e), ('w', z0 + b, z1 - e, '+x', x0 + a), ('e', z0 + b, z1 - e, '-x', x1 - c)):
        if s_ in skip: continue
        z.flat(sbox(p, z.y + y, q, z.top), pl, k, face); L_ = q - p; n = max(1, int(L_ / lamp))
        with z.at(*( (T(0, z.y + y, k), RY(0 if s_ == 'n' else 180)) if s_ in 'ns' else (T(k, z.y + y, 0), RY(90 if s_ == 'w' else -90)))):
            u = lambda v: {'n': v, 's': -v, 'w': -v, 'e': v}[s_]; u0, u1 = sorted((u(p), u(q))); z.box(u0, -.03, -.03, u1, .05, .025, trim, b=.01, w=.6)
        for i in range(n):
            t = p + L_ * (i + .5) / n; X, Zz = (t, k - (d / 2 if s_ == 'n' else -d / 2)) if s_ in 'ns' else (k - (d / 2 if s_ == 'w' else -d / 2), t)
            if r.contains(Point(X, Zz)): z.down(X, Zz, z.y + y, power=power, r=.09, fixture=i % 2 == 0, color=color)
        if glow: z.light('area', {'n': ((p + q) / 2, z.y + y + .12, k + .06), 's': ((p + q) / 2, z.y + y + .12, k - .06), 'w': (k + .06, z.y + y + .12, (p + q) / 2), 'e': (k - .06, z.y + y + .12, (p + q) / 2)}[s_], glow[0], glow[1] * L_, 'main', (L_ * .97, .06) if s_ in 'ns' else (.06, L_ * .97), (0, 1, 0)); 
    return inn
def track(z, x0, x1, zz, y, n, power, tgt, mat='mat_plastic_black', color='#ffd49a', angle=52):
    """track heads aimed at tgt offset (dx,dy,dz)"""
    z.box(x0, y - .03, zz - .02, x1, y, zz + .02, mat, b=.004)
    for i in range(n):
        x = x0 + (x1 - x0) * (i + .5) / n; d = unit(A(tgt, float)); p = A([x, y - .14, zz])
        z.tube([(x, y, zz), tuple(p)], .012, mat, 6, w=.4)
        up = unit(np.cross(d, (1, 0, 0)))
        with z.at(frame(p, (1, 0, 0), -d)): z.lathe([(.02, .09), (.045, .07), (.055, .03), (.06, -.07), (.052, -.07), (.048, -.05)][::-1], mat, 14, w=.5); z.flat(circle(0, 0, .048, 14), '-y', -.05, 'emi_bulb', w=.1)
        z.light('spot', tuple(p + d * .09), color, power, 'main', (.045,), tuple(d), angle=angle, blend=.6, fixture=i % 2 == 0)
@zone
def bellamys(z):
    carpet = 'mat_carpet_taupe'; path = unary_union([sbox(-22, -24, -18, -12), sbox(-31, -19.2, -9, -16.8), ellipse(-20, -18, 4.2, 2.9, 56)]); med = ellipse(-20, -18, 2.6, 1.7, 48); wnd = sbox(-31, -13.9, -9, -11).difference(sbox(-22.6, -14, -17.4, -11))
    z.floor(carpet, [(path.buffer(.09, join_style=1), 'mat_brass'), (path, 'mat_travertine'), (med.buffer(.06), 'mat_brass'), (med, 'mat_marble_black'), (ellipse(-20, -18, 1.8, 1.05, 44), 'mat_travertine'), (wnd.buffer(.05), 'mat_brass'), (wnd, 'mat_parquet_dark')])
    z.walls([(0, 4.4, 'mat_wall_mauve'), (0, .95, 'mat_wood_cherry')], sides=dict(s=[(0, 4.4, 'mat_wall_cream')]), casing='mat_wood_cherry'); z.skirting('mat_wood_walnut', .16); z.rail('mat_brass', .95, [(0, 0), (.03, .005), (.035, .03), (.03, .055), (0, .06)])
    inn = soffit(z, 2.4, 3.35, 'mat_ceil_white', 'mat_wall_mauve', skip='s', glow=('#ffd2a0', 5)); z.flat(z.reg.intersection(inn).difference(ellipse(-19.5, -17.6, 5.2, 2.7, 48)), '-y', 4.4, 'mat_ceil_white')
    oval = ellipse(-19.5, -17.6, 5.2, 2.7, 48); big = ellipse(-19.5, -17.6, 5.5, 3.0, 48); rg = lambda p: np.asarray(p.exterior.coords)[:-1].tolist(); z.sweep(rg(shapely.geometry.polygon.orient(oval, 1.)), 4.4, [(0, .08), (0, 0)][::-1], 'mat_brass', closed=True); z.flat(big.difference(oval), '+y', 4.48, 'mat_ceil_white', w=.5); z.sweep(rg(shapely.geometry.polygon.orient(big, 1.)), 4.4, [(0, .08), (0, .38)], 'mat_ceil_white', closed=True); z.flat(big, '-y', 4.78, 'mat_wall_peach'); z.flat(big.buffer(-.06).difference(big.buffer(-.14)), '+y', 4.5, 'emi_cove', w=.1)
    for sx in (-1, 1):
        for sz in (-1, 1): z.light('area', (-19.5 + sx * 2.4, 4.52, -17.6 + sz * 2.62), '#ffcf94', 70, 'main', (4.2, .06), (0, 1, -.3 * sz)); 
    for a in range(6): b = a * math.pi / 3; z.globe(-19.5 + 1.0 * math.cos(b), 3.55, -17.6 + 1.0 * math.sin(b), .13, 26, stem=.0); z.tube([(-19.5, 3.75, -17.6), (-19.5 + .55 * math.cos(b), 3.55, -17.6 + .55 * math.sin(b)), (-19.5 + 1.0 * math.cos(b), 3.74, -17.6 + 1.0 * math.sin(b))], .014, 'mat_brass', 7)
    z.tube([(-19.5, 3.55, -17.6), (-19.5, 4.78, -17.6)], .025, 'mat_brass', 10); z.sphere(-19.5, 3.6, -17.6, .11, 'mat_brass', 16, 8)
    with z.at(z.on('n', -16)):   # back wall: arched niches + sign
        for i in range(4):
            x = -5.6 + i * 3.6; ar = unary_union([sbox(x - 1.2, .2, x + 1.2, 2.1), ellipse(x, 2.1, 1.2, .95, 40)])
            if not z.free('n', x - 16.8, x - 15.2):      # the larger plan: this niche is the way through to Bellamy's Home
                ar = ar.union(sbox(x - 1.2, 0, x + 1.2, 1)); z.extrude(ar.buffer(.13).difference(ar).intersection(sbox(-20, 0, 20, 9)), 0, .11, 'mat_wood_walnut', bevel=.02); z.extrude(sbox(x - 1.31, 2.0, x + 1.31, 3.02).difference(ar), 0, .035, 'mat_wall_mauve'); continue
            z.extrude(ar.buffer(.13).difference(ar).intersection(sbox(-20, .16, 20, 9)), 0, .09, 'mat_wall_cream', bevel=.02); z.flat(ar, '+z', .006, 'mat_wall_plum'); z.light('area', (x, 2.85, .12), '#ffcf94', 22, 'main', (1.6, .05), (0, -1, -.1), fixture=i % 2 == 0); z.box(x - .8, 2.86, 0, x + .8, 2.9, .1, 'mat_brass', b=.008)
        with z.at(T(5.0, 3.52, 2.42)): pass
    with z.at(T(-16, 3.52, -21.46)): z.letters("Bellamy's", .5, 'emi_sign_white', 'mat_brass', .08, font_='serif', bevel=.01)
    with z.at(T(-28.6, 3.6, -21.46)) if False else z.at(T(-23.86, 2.62, -21), RY(90)): z.extrude(rrect(-1.0, 0, 1.0, .42, .08), 0, .05, 'mat_wood_cherry', bevel=.012); z.lathe([(0, 0)], 'mat_brass') if False else None
    with z.at(T(-23.81, 2.72, -21), RY(90)): z.letters('Fitting Rooms', .2, 'emi_sign_white', 'mat_brass', .02, font_='serif')
    track(z, -30, -23, -14.1, 3.9, 4, 110, (0, -1, .42)); track(z, -17, -10, -14.1, 3.9, 4, 110, (0, -1, .42))
    for x0, x1 in ((-30.8, -22.9), (-17.1, -9.2)): z.box(x0, 3.42, -13.98, x1, 4.4, -13.84, 'mat_wall_plum', b=.01)
    for x, zz in ((-22.9, -14.0), (-17.1, -14.0)): z.box(x - .16, 0, zz - .16, x + .16, 4.4, zz + .16, 'mat_wood_cherry', b=.03, seg=2)
    with z.at(z.on('n', -23.6) if False else T(0, 0, 0)): pass
    z.emer_lamp('e', -14.8, 2.6); z.exit_sign(-20, 3.05, -13.7, 180, hang=1.23, arrow=None); z.cctv(-12, -15, 4.4)
@zone
def fitting(z):
    z.floor('mat_carpet_taupe', [(sbox(-31, -21.6, -23, -20.2), 'mat_travertine')]); z.walls([(0, 4.4, 'mat_wall_peach'), (0, .95, 'mat_wood_cherry')], casing='mat_wood_cherry'); z.skirting('mat_wood_walnut', .16); z.flat(z.reg, '-y', z.y + 3.0, 'mat_ceil_white')
    # three cubicles along the north wall: x -30.88..-24.12, depth to z=-22.1
    xs = [-30.88, -28.7, -26.5, -24.12]; f = -22.1
    for i, x in enumerate(xs[1:3]): z.box(x - .04, 0, -23.9, x + .04, 2.3, f + .02, 'mat_wood_cherry', b=.012)
    z.box(-30.9, 2.2, f - .05, -24.1, 2.42, f + .05, 'mat_wood_cherry', b=.015); z.tube([(-30.88, 2.12, f), (-24.12, 2.12, f)], .016, 'mat_brass', 8)
    for i, (a, b) in enumerate(zip(xs[:-1], xs[1:])):
        z.box(a + .02 if i == 0 else a - .04, 0, f - .06, a + .14, 2.3, f + .06, 'mat_wood_cherry', b=.012); w = .5 if i != 1 else 1.9
        with z.at(T(0, 0, f)): z.curtain(a + .12, a + .12 + w, .06, 2.1, 'mat_velvet_red', folds=5 if i != 1 else 12, amp=.05, two=True)
        m = (a + b) / 2; z.extrude(sbox(m - .42, .35, m + .42, 2.05).difference(sbox(m - .38, .39, m + .38, 2.01)), 0, 0, 'mat_brass') if False else None
        with z.at(T(m, 0, -23.88)): z.extrude(sbox(-.45, .35, .45, 2.05).difference(sbox(-.39, .41, .39, 1.99)), 0, .04, 'mat_brass', bevel=.008); z.flat(sbox(-.39, .41, .39, 1.99), '+z', .01, 'mat_chrome')
        z.box(a + .1, .44, -23.86, a + .5, .5, -22.9, 'mat_vinyl_red', b=.02, seg=2); z.down(m, -22.95, 3.0, 26, r=.08)
        with z.at(T(m, 2.31, f + .05)): z.extrude(circle(0, 0, .09, 20), 0, .02, 'mat_brass', bevel=.005); 
        with z.at(T(m, 2.25, f + .07)): z.letters(str(i + 1), .11, 'mat_plastic_black', None, .006, weight=.18)
    for x in (-29.6, -27.4, -25.2): z.down(x, -19.4, 3.0, 24, r=.08)
    z.emer_lamp('s', -30, 2.4, 14)
@zone
def toy_kingdom(z):
    y = z.y; C = ['mat_enamel_oxblood', 'mat_enamel_ochre', 'mat_enamel_bottle', 'mat_enamel_slate', 'mat_enamel_rust']
    road = LineString([(1, -11.5), (1, -14.5), (-1.5, -16.6), (-4.2, -17.4), (-6, -19)]).buffer(1.15, quad_segs=10).union(LineString([(1, -14), (3.5, -17), (7, -18.6), (8.6, -20.4)]).buffer(1.0, quad_segs=10)).union(circle(1, -18.2, 2.3, 48)); wnd = sbox(-9, -13.7, 11, -11).difference(sbox(-1.6, -14, 3.6, -11))
    dash = [(circle(1, -18.2, 1.5, 48), 'mat_terrazzo_oxblood'), (star(1, -18.2, 1.25), 'mat_terrazzo_ochre')]
    z.floor('mat_checker', [(road.buffer(.1), 'mat_terrazzo_charcoal'), (road, 'mat_terrazzo_cream')] + dash + [(wnd, 'mat_carpet_green')])
    z.walls([(0, 4.4, 'mat_wall_dusk'), (0, .8, 'mat_enamel_oxblood')], sides=dict(s=[(0, 4.4, 'mat_wall_stone')]), casing='mat_enamel_ochre'); z.skirting('mat_wood_smoked', .14); z.rail('mat_enamel_ochre', .78, [(0, 0), (.04, 0), (.05, .03), (.04, .06), (0, .06)])
    # crenellated castle parapet all round at 3.3
    x0, z0, x1, z1 = z.i
    for sd, a, b, k in (('n', x0, x1, 0), ('w', z0, z1, 1), ('e', z0, z1, 2)):
        with z.at(z.on(sd, (a + b) / 2)):
            w = (b - a) / 2; n = int(2 * w / .9); st = 2 * w / n; pts = [(-w, 3.15)]
            for i in range(n): u = -w + i * st; pts += [(u, 3.75), (u + st * .5, 3.75), (u + st * .5, 3.5), (u + st, 3.5)]
            pts += [(w, 3.15)]; z.extrude(Polygon(pts), 0, .45, 'mat_wall_stone', 'mat_wall_stone', bevel=.03, wside=.6); z.box(-w, 3.08, 0, w, 3.16, .49, 'mat_enamel_oxblood', b=.02)
    # clouds
    R = random.Random(6)
    for sd, a, b in (('n', -8, 10), ('w', -22, -14), ('e', -20, -14)):
        with z.at(z.on(sd, (a + b) / 2)):
            w = (b - a) / 2
            for i in range(int(w * 1.1)): cx, cy = -w + 1 + i * 1.85 + R.random() * .5, R.uniform(1.7, 2.6); z.extrude(unary_union([ellipse(cx + d * .32, cy + q, r_ * 1.2, r_, 20) for d, q, r_ in ((-1, 0, .2), (0, .08, .3), (1, 0, .22), (.4, -.02, .22), (-.5, 0, .22))]), 0, .05, 'mat_enamel_cream', bevel=.02)
    with z.at(z.on('n', 1)):   # rainbow + king sign; smaller and to the left where the larger plan has its rear door
        k, q = (1, 0) if z.free('n', -1.7, 3.7) else (.62, -1.2)
        for i, c in enumerate(C[::-1]): r0 = (1.5 + i * .24) * k; z.extrude(Polygon(arcpts(q, .8, r0 + .22 * k, 0, 180, 40) + arcpts(q, .8, r0, 180, 0, 40)), 0, .07 + .02 * i, c, bevel=.02)
        with z.at(T(0, 3.2, .47)): z.letters('PLAY LIKE ROYALTY', .24, 'emi_sign_yellow', 'mat_plastic_white', .07, weight=.24, jump=.032)   # below the notches of the parapet
    # corner towers
    for x, zz in ((-8.58, -23.6), (10.58, -23.6)):
        with z.at(T(x, 0, zz)):
            z.lathe([(.82, 0), (.82, 3.3), (.95, 3.4), (.95, 3.75)], 'mat_wall_stone', 28); z.lathe([(.9, 3.75), (.05, 4.38)], 'mat_enamel_oxblood', 28)
            for a in range(5): b = a * 2 * math.pi / 5; z.box(-.12, 1.6, .78, .12, 2.1, .84, 'mat_plastic_navy', b=.02) if a == 0 else None
        z.col(x - .82, 0, zz - .82, x + .82, 4.4, zz + .82, 'cyl')
    # ceiling: white with coloured floating discs that hold lamps
    z.ceil('mat_ceil_tile', shapes=z.stains(3)); z.services(None, [circle(x, zz, r) for x, zz, r in ((-5, -15.8, 1.0), (1, -18.2, 1.7), (6.8, -16, 1.1), (-5.5, -20.6, 1.15), (6.4, -20.8, 1.25), (1, -14.4, .8))] + [sbox(-9, -14.3, 11, -12), circle(-8.58, -23.6, 1), circle(10.58, -23.6, 1), sbox(-9, -24, 11, -23)], step=3.6, air=6)
    for i, (x, zz, r) in enumerate(((-5, -15.8, 1.0), (1, -18.2, 1.7), (6.8, -16, 1.1), (-5.5, -20.6, 1.15), (6.4, -20.8, 1.25), (1, -14.4, .8))):
        c = C[i % 5]
        with z.at(T(x, 3.98, zz)): z.lathe([(r - .06, .0), (r, .03), (r, .1), (r - .05, .14), (.01, .14)], c, 40, crease=50); z.flat(circle(0, 0, r - .06, 40).difference(circle(0, 0, r * .72, 40)), '-y', 0, c); z.flat(circle(0, 0, r * .72, 40), '-y', .004, 'emi_panel_warm', w=.15)
        for a in range(3): b = a * 2.09; z.tube([(x + r * .7 * math.cos(b), 4.1, zz + r * .7 * math.sin(b)), (x + r * .7 * math.cos(b), 4.4, zz + r * .7 * math.sin(b))], .01, 'mat_steel', 6, w=.4)
        z.light('disk', (x, 3.94, zz), '#ffe6c2', 105 * r * r + 40, 'main', (r * 1.4,), fixture=True)
    # bunting
    for (a, b) in (((-8.6, -14), (1, -17)), ((1, -17), (10.6, -14)), ((-8.6, -20), (1, -17)), ((1, -17), (10.6, -20))):
        n = 13; P = [(a[0] + (b[0] - a[0]) * t / n, 3.75 - .45 * math.sin(math.pi * t / n), a[1] + (b[1] - a[1]) * t / n) for t in range(n + 1)]; z.tube(P, .006, 'mat_plastic_white', 5, w=.3)
        for i in range(n): p, q = A(P[i]), A(P[i + 1]); m = (p + q) / 2 + (0, -.26, 0); p2, q2 = p + (q - p) * .08, q - (q - p) * .08; z.add([[p2, m, q2], [q2, m, p2]], C[i % 5], w=.6)
    track(z, -8, -2, -13.9, 4.0, 3, 80, (0, -1, .35), 'mat_plastic_white'); track(z, 4, 10, -13.9, 4.0, 3, 80, (0, -1, .35), 'mat_plastic_white')
    z.emer_lamp('w', -15, 2.6); z.emer_lamp('e', -18.6, 2.6); z.cctv(4, -14.5); z.exit_sign(1, 3.0, -12.6, 180, hang=1.28)
    with z.at(z.on('n', 1)): pass
@zone
def volthouse(z):
    x0, z0, x1, z1 = z.i; g = []
    for i in range(1, 10): g.append((sbox(11 + i * 2 - .02, -24, 11 + i * 2 + .02, -12), 'mat_steel'))
    for i in range(1, 6): g.append((sbox(11, -24 + i * 2 - .02, 31, -24 + i * 2 + .02), 'mat_steel'))
    bolt = affinity.translate(affinity.scale(Polygon([(.3, -1.0), (-.6, .15), (0, .15), (-.35, 1.1), (.75, -.25), (.15, -.25), (.6, -1.0)]), 1.7, 1.7, origin=(0, 0)), 21, -16.4)
    z.floor('mat_tile_dark', g + [(circle(21, -16.4, 2.6, 56), 'mat_terrazzo_bottle'), (circle(21, -16.4, 2.6, 56).difference(circle(21, -16.4, 2.5, 56)), 'mat_steel'), (bolt, 'mat_terrazzo_ochre')])
    z.walls([(0, 4.4, 'mat_wall_navy'), (0, 1.0, 'mat_wall_black')], sides=dict(s=[(0, 4.4, 'mat_wall_navy')]), casing='mat_metalpaint_grey'); z.skirting('mat_steel', .12)
    z.ceil('mat_ceil_black')
    for x in range(12, 31, 3): z.tube([(x, 4.12, -23.9), (x, 4.12, -12.1)], .035, 'mat_darkmetal', 8, caps=False)
    for zz in (-22.6, -19.5, -16.4, -13.6): z.tube([(11.1, 4.2, zz), (30.9, 4.2, zz)], .035, 'mat_darkmetal', 8, caps=False)
    for zz in (-20.6, -17.6, -14.9):
        for x in (14, 18.5, 23.5, 28): z.troffer(x, zz, 1.5, .22, 3.95, 78, 'emi_tube_cool', '#dcecff', 'mat_plastic_black'); [z.tube([(x + s * .6, 3.95, zz), (x + s * .6, 4.4, zz)], .006, 'mat_darkmetal', 5, w=.3) for s in (-1, 1)]
    with z.at(z.on('n', 21)):   # TV wall frame: recess grid for the props' sets
        z.extrude(rrect(-5.4, .3, 5.4, 3.7, .25).difference(rrect(-5.0, .55, 5.0, 3.45, .12)), 0, .5, 'mat_plastic_black', bevel=.04); z.flat(rrect(-5.0, .55, 5.0, 3.45, .12), '+z', .01, 'mat_wall_black')
        z.neonpath(np.asarray(rrect(-5.58, .14, 5.58, 3.86, .35).exterior.coords)[:-1].tolist(), 'emi_sign_teal', .018, .12, closed=True)
        with z.at(T(0, 3.93, .1)): z.neon('PLUGGED IN SINCE 1991', .24, 'emi_sign_teal', gap=.34, r=.01) if False else z.letters('THE WALL', .28, 'emi_sign_teal', 'mat_chrome', .06, weight=.2, slant=.18)
    for sd, a, txt, c in (('w', -17.6, 'AUDIO', 'pink'), ('e', -17.2, 'VIDEO', 'blue')):
        with z.at(z.on(sd, a)):
            z.extrude(rrect(-4.2, 2.72, 4.2, 3.5, .1), 0, .1, 'mat_plastic_black', bevel=.02)
            with z.at(T(0, 2.9, .1)): z.letters(txt, .42, 'emi_sign_' + c, 'mat_chrome', .08, weight=.22, slant=.18, gap=.5)
            for i in range(3): z.neonpath([(-4.2, 2.3 - i * .11), (3.45 if sd == 'w' else 4.2, 2.3 - i * .11)], 'emi_sign_' + (c if i != 1 else 'teal'), .012, .06)
            z.box(-4.4, .9, 0, 3.45 if sd == 'w' else 4.4, .94, .4, 'mat_steel', b=.01); z.box(-4.4, 1.5, 0, 4.4, 1.54, .35, 'mat_steel', b=.01) if False else None
    track(z, 12, 18, -13.9, 4.0, 3, 80, (0, -1, .35), color='#cfe2ff'); track(z, 24, 30, -13.9, 4.0, 3, 80, (0, -1, .35), color='#cfe2ff')
    z.emer_lamp('e', -13.2, 2.75); z.emer_lamp('w', -13.2, 2.6); z.cctv(15, -13.6); z.cctv(27, -21); z.exit_sign(21, 3.0, -12.6, 180, hang=1.28)
@zone
def coffee(z):
    x0, z0, x1, z1 = z.i; z.floor('mat_planks', [(sbox(-31, 17.9, -17, 20), 'mat_mosaic_white'), (sbox(-31, 17.8, -17, 17.9), 'mat_mosaic_teal')])
    z.walls([(0, 4.4, 'mat_wall_cream'), (0, 1.15, 'mat_wood_walnut')], sides=dict(s=[(0, 4.4, 'mat_wall_tealdk'), (0, 2.5, 'mat_mosaic_white'), (1.4, 1.6, 'mat_mosaic_teal')], e=[(0, 4.4, 'mat_brick_red')], n=[(0, 4.4, 'mat_wall_cream')]), casing='mat_wood_walnut'); z.skirting('mat_wood_walnut', .14); z.ceil('mat_wall_tealdk')
    for x in np.arange(-29.8, -17.5, 2.3): z.box(x - .1, 4.12, z0, x + .1, 4.4, z1, 'mat_wood_walnut', b=.02, skip='+y')
    with z.at(z.on('s', -24)):
        z.extrude(rrect(-4.4, 2.62, 4.4, 3.72, .06), 0, .08, 'mat_wood_walnut', bevel=.015); z.extrude(rrect(-4.3, 2.72, 1.2, 3.62, .04), .08, .09, 'mat_plastic_charcoal')
        for i, (a, b) in enumerate((('House coffee', '0.95'), ('Bigger house', '1.25'), ('Cappuccino', '1.95'), ('Hot cocoa', '1.50'), ('Muffin, today', '1.25'), ('Muffin, not today', '0.60'))):
            t, w = font.outline(a, .1, 'sansb'); q, w2 = font.outline(b, .1, 'sansb'); X = -2.9 + (i // 3) * 2.75; Y = 3.36 - (i % 3) * .25; z.flat(affinity.translate(t, X - 1.2 + w / 2, Y), '+z', .0915, 'mat_plastic_cream', w=.5); z.flat(affinity.translate(q, X + 1.1 - w2 / 2, Y), '+z', .0915, 'mat_plastic_yellow', w=.5)
        with z.at(T(2.8, 2.95, .08)): z.letters('BEAN', .3, 'emi_sign_orange', 'mat_brass', .06, weight=.24); 
        for yy in (1.75, 2.15): z.box(-4.3, yy, 0, 4.3, yy + .04, .26, 'mat_wood_oak', b=.01)
        for q in (-4.2, -1.4, 1.4, 4.2): 
            for yy in (1.75, 2.15): z.tube([(q, yy - .16, .01), (q, yy - .16 + .15, .2)], .01, 'mat_brass', 6, w=.5)
        z.light('area', (0, 2.6, .2), '#ffcf94', 60, 'main', (8, .06), (0, -1, 0), fixture=True)
    # bar soffit + pendants
    z.box(-30.88, 3.3, 16.9, -20.2, 3.42, 17.5, 'mat_wood_walnut', b=.02)
    for x in (-29.5, -27.5, -25.5, -23.5, -21.5): z.dome_lamp(x, 2.35, 17.1, .22, 42, 'mat_metalpaint_red', .95 - .22)
    for x, zz in ((-28, 14.3), (-24, 14.3), (-20, 14.6)): z.dome_lamp(x, 2.7, zz, .34, 80, 'mat_metalpaint_green', 1.25)
    with z.at(z.on('e', 16)): 
        z.neonpath(arcpts(0, 2.35, .5, 200, 340, 16), 'emi_sign_orange', .02, .08); z.neonpath([(-.42, 2.55), (-.42, 2.2)] + arcpts(0, 2.2, .42, 180, 360, 14) + [(.42, 2.55), (-.42, 2.55)], 'emi_sign_white', .014, .06); z.neonpath(arcpts(.5, 2.35, .16, 80, -90, 10), 'emi_sign_white', .014, .06)
        for q in (-.16, .0, .16): z.neonpath([(q + .03 * math.sin(t), 2.68 + t * .045) for t in range(8)], 'emi_sign_white', .01, .06)
    z.emer_lamp('w', 14, 2.7); z.cctv(-18, 13); 
@zone
def entrance(z):
    G = 'mat_terrazzo_'; S = [(sbox(-7, 12, 7, 24).difference(sbox(-6.4, 12, 6.4, 23.4)), G + 'bottle'), (sbox(-6.28, 12, 6.28, 23.28).difference(sbox(-6.16, 12, 6.16, 23.16)), G + 'charcoal')]
    S += [(circle(0, 17.4, 3.9, 64), G + 'charcoal'), (circle(0, 17.4, 3.75, 64), G + 'oxblood'), (circle(0, 17.4, 3.1, 64), 'mat_terrazzo_cream')]
    for i in range(16): a = i * math.pi / 8; r = 2.9 if i % 2 == 0 else 1.9; b = .19; S.append((Polygon([(0, 17.4), (.75 * math.cos(a - b), 17.4 + .75 * math.sin(a - b)), (r * math.cos(a), 17.4 + r * math.sin(a)), (.75 * math.cos(a + b), 17.4 + .75 * math.sin(a + b))]), G + ('bottle' if i % 2 == 0 else 'ochre')))
    S += [(circle(0, 17.4, .55, 40), G + 'charcoal'), (sbox(-3.66, 21.34, 3.66, 23.66), 'mat_brass'), (sbox(-3.6, 21.4, 3.6, 23.6), 'mat_carpet_grey')]
    z.floor('mat_terrazzo_cream', z.worn([[(0, 12), (0, 24)]], hi=1.5, lo=3.6) + S); z.walls([(0, 4.4, 'mat_wall_stone'), (0, 1.2, 'mat_glaze_oxblood'), (1.2, 1.3, 'mat_glaze_bottle')], casing='mat_brass', reveal='mat_steel'); z.skirting('mat_travertine', .16); z.rail('mat_brass', 1.3, [(.012, 0), (.016, .012), (.012, .024), (0, .026)])
    z.services(4.4, [sbox(-4.7, 13.5, 4.7, 21.3), sbox(-7, 23.2, 7, 24)], step=3.2, air=6.5, talk=6, smoke=8)
    c = rrect(-4.2, 14, 4.2, 20.8, 1.2, 8); z.cove(-4.2, 14, 4.2, 20.8, 4.4, 210, r=1.2); z.ceil('mat_ceil_white', [c], shapes=[(c.buffer(.3), 'mat_wall_smoke')])
    for x, zz in ((-5.6, 14), (5.6, 14), (-5.6, 21), (5.6, 21), (-2, 22.6), (2, 22.6)): z.down(x, zz, power=66, angle=82)
    for sd, i in (('w', 7), ('e', 0)):
        with z.at(z.on(sd, 16)): z.poster(0, 1.15, 1.1, 1.65, i, 'mat_brass', lit=True); 
    with z.at(z.on('w', 19.4)): z.poster(0, 1.15, 1.1, 1.65, 6, 'mat_brass', lit=True)
    z.camsign('e', 13, 1.2) if False else None
    with z.at(z.on('s', 0)):   # above the doors, facing in
        with z.at(T(0, 3.5, .03)): z.letters('COME BACK SOON!', .42, 'emi_sign_white', 'mat_brass', .08, weight=.22)
        for a, b in ((-2.5, 2.5), (2.6, 6.6), (-6.6, -2.6)):
            n = 3 if a != -2.5 else 0
            for i in range(n): p = a + (b - a) * i / 2; z.box(p - .035, .2, -.14, p + .035, 3.0, .05, 'mat_steel', b=.01)
        z.box(-6.7, 2.98, -.14, 6.7, 3.08, .07, 'mat_steel', b=.015)
    z.exit_sign(0, 3.28, 23.8, 180, both=False); z.emer_lamp('w', 22.5, 3.0); z.emer_lamp('e', 14, 3.0); z.cctv(4.8, 22.8)
    for x in (-5.6, 5.6): z.planter(x, 22.7, .5, .5, 'mat_glaze_oxblood', 31 + int(x), kind=1)
@zone
def exterior(z):
    """what you see through the front doors: canopy, kerb, parking lot. origin = layout"""
    z.y = 0; z.st = 'G'; g = sbox(-40, 24.12, 40, 62); S = [(sbox(-40, 24, 40, 28.6), 'mat_concrete')]
    for i in range(-12, 13): S.append((sbox(i * 2.8 - .06, 36, i * 2.8 + .06, 41.4), 'mat_plastic_white')); S.append((sbox(i * 2.8 - .06, 46, i * 2.8 + .06, 51.4), 'mat_plastic_white'))
    z.partition(g, S, 'mat_asphalt', '+y', -.02); z.box(-40, -.1, 28.55, 40, .02, 28.75, 'mat_concrete', b=.02)
    wall = sbox(-32, -.1, 32, 6.6).difference(unary_union([sbox(-2.5, -1, 2.5, 3), sbox(-6.6, .2, -2.6, 3), sbox(2.6, .2, 6.6, 3)])); z.flat(wall, '+z', 24.12, 'mat_brick_paint'); z.flat(sbox(-32, 3.9, 32, 4.7), '+z', 24.14, 'mat_wall_oxblood')
    z.box(-7.4, 3.5, 24.1, 7.4, 4.0, 28.2, 'mat_enamel_bottle', b=.05)
    for x in (-6.8, 6.8): z.column(x, 27.6, .3, -.02, 3.5, 'mat_glaze_oxblood', th=1.6, glow=False)
    with z.at(T(0, 4.0, 28.1)): z.box(-5.2, 0, -.1, 5.2, .1, .1, 'mat_steel', b=.01)
    with z.at(T(0, 4.12, 28.05)): z.letters('MERRYFIELD MALL', .85, 'emi_sign_yellow', 'mat_plastic_white', .18, weight=.24)
    for x in (-5, -2.5, 0, 2.5, 5): z.down(x, 26.2, 3.5, 45)
    for x in (-19, 0, 19):
        z.tube([(x, 0, 43.7), (x, 7, 43.7)], .09, 'mat_steel', 10); z.box(x - .9, 6.95, 43.55, x + .9, 7.1, 43.85, 'mat_steel', b=.03); z.box(x - .3, 0, 43.4, x + .3, .7, 44.0, 'mat_metalpaint_yellow', b=.05)
        for s in (-1, 1): z.flat(sbox(x + s * .6 - .2, 43.58, x + s * .6 + .2, 43.82), '-y', 6.945, 'emi_em_lamp', w=.2)
        z.light('spot', (x, 6.9, 43.7), '#dfe8ff', 420, 'emer', (.25,), angle=140, blend=.6)
@zone
def restrooms(z):
    if 'wc_g_men' in L['rooms']: from .toilets import lobby; return lobby(z)      # the larger plan: a lobby with rooms of their own behind it
    x0, z0, x1, z1 = z.i; z.floor('mat_tile_grime', [(z.reg.difference(z.reg.buffer(-.16, join_style=2)), 'mat_glaze_black')]); z.walls([(0, 4.4, 'mat_wall_stone'), (0, 2.2, 'mat_tile_white'), (0, .3, 'mat_glaze_oxblood'), (1.5, 1.65, 'mat_glaze_oxblood')], casing='mat_steel'); z.flat(z.reg, '-y', z.y + 3.2, 'mat_ceil_tile')
    # stalls along the west side, doors face east. z 13.6..19.88
    P = 'mat_enamel_slate'; xs = 9.1; zs = [14.36, 15.74, 17.12, 18.5 - .0, 19.88]; zs = [13.0, 14.7, 16.3, 17.8, 19.88]
    for i, zz in enumerate(zs[:-1]): z.box(x0, .16, zz - .02, xs, 2.05, zz + .02, P, b=.008); z.tube([(xs - .06, 0, zz), (xs - .06, .16, zz)], .018, 'mat_chrome', 8, w=.5)
    for i, (a, b) in enumerate(zip(zs[:-1], zs[1:])):
        z.box(xs - .02, .16, a, xs + .02, 2.05, a + .36, P, b=.008); z.box(xs - .02, .16, b - .3, xs + .02, 2.05, b, P, b=.008); w = b - a - .66; ang = (6, 0, 14, 62)[i]
        with z.at(T(xs, 0, a + .36), RY(-ang)): z.box(-.016, .2, .01, .016, 2.0, w - .01, P, b=.008); z.box(.016, 1.05, w - .12, .035, 1.11, w - .05, 'mat_chrome', b=.006)
    z.box(xs - .03, 2.05, zs[0], xs + .03, 2.1, z1, 'mat_steel', b=.008)
    # vanity along the east wall
    z.box(x1 - .62, .72, 14.2, x1, .86, 18.4, 'mat_travertine', b=.02, seg=2); z.box(x1 - .56, .4, 14.25, x1 - .52, .72, 18.35, 'mat_wood_smoked', b=.006)
    for zz in (15, 16.3, 17.6):
        with z.at(T(x1 - .32, .865, zz)): z.lathe([(.21, .0), (.225, .012), (.215, .02), (.19, .012), (.17, -.04), (.1, -.09), (.01, -.1)], 'mat_plastic_white', 24, crease=60)
        z.tube([(x1 - .06, .86, zz), (x1 - .06, 1.06, zz), (x1 - .1, 1.1, zz), (x1 - .18, 1.1, zz), (x1 - .2, 1.06, zz)], .014, 'mat_chrome', 8)
    with z.at(z.on('e', 16.3)):
        z.extrude(rrect(-2.1, 1.1, 2.1, 2.35, .06).difference(rrect(-2.03, 1.17, 2.03, 2.28, .04)), 0, .04, 'mat_chrome', bevel=.008); z.flat(rrect(-2.03, 1.17, 2.03, 2.28, .04), '+z', .012, 'mat_chrome'); z.extra['mirror'] = dict(rect_z=[14.27, 18.33], y=[1.17, 2.28], x=round(x1 - .013, 3), normal=[-1, 0, 0])
        z.box(-1.6, 2.5, 0, 1.6, 2.6, .12, 'mat_plastic_white', b=.02); z.flat(sbox(-1.5, .03, 1.5, .1), '-y', 2.498, 'emi_tube_cool', w=.2)
    z.light('area', (x1 - .07, 2.48, 16.3), '#eaf3ea', 60, 'main', (.08, 3), (-.35, -1, 0), fixture=True); z.col(x1 - .62, 0, 14.2, x1, .86, 18.4)
    for zz in zs[:-1]: z.col(x0, 0, zz - .03, xs, 2.05, zz + .03)
    for i, (x, zz) in enumerate(((12.4, 14.6), (12.4, 17.6), (8.2, 16.4))): z.tube_lamp(x, zz, 1.3, 3.2, 62, 'z')
    z.emer_lamp('s', 13, 2.5, 14); z.vent('s', 11, 2.55)
def brickwell(h=4.4): return [(0, h, 'mat_brick_paint'), (0, 1.2, 'mat_block_oxblood'), (1.2, 1.24, 'mat_metalpaint_yellow')]
def flight(z, x0, x1, za, zb, ya, yb, n=28, rail=(1, 1)):
    """stairs along z from ya(za) to yb(zb)"""
    run = (zb - za) / n; ri = (yb - ya) / n; up = yb > ya
    for i in range(n):
        a = za + i * run; h = ya + (i + 1) * ri if up else ya + i * ri; h2 = h
        z.box(x0, h - .17, a, x1, h, a + run + .02, 'mat_concrete', b=.012); z.box(x0 + .02, h - .003, a + (.0 if up else run - .05), x1 - .02, h + .003, a + (.05 if up else run), 'mat_metalpaint_yellow', b=0, skip='-y', w=.4)
    s = unit(A([zb - za, yb - ya])); 
    lo = Polygon([(za, ya - .17), (zb, yb - .17), (zb, yb - .42), (za, ya - .42)]); 
    for x in (x0, x1): z.flat(Polygon([(za, ya - .5), (zb, yb - .5), (zb, yb + (.0 if up else -ri)), (za, ya + (ri if up else 0))]), '-x' if x == x0 else '+x', x, 'mat_concrete')
    z.quad((x0, ya - .2, za), (x0, yb - .2, zb), (x1, yb - .2, zb), (x1, ya - .2, za), 'mat_ceil_concrete') if False else z.add([[(x1, ya - .5, za), (x1, yb - .5, zb), (x0, yb - .5, zb)], [(x1, ya - .5, za), (x0, yb - .5, zb), (x0, ya - .5, za)]][::1], 'mat_ceil_concrete', chart=True); z.add([[(x0, yb - .5, zb), (x1, yb - .5, zb), (x1, ya - .5, za)], [(x0, ya - .5, za), (x0, yb - .5, zb), (x1, ya - .5, za)]], 'mat_ceil_concrete', chart=True)
    for k, x in enumerate((x0 + .07, x1 - .07)):
        if not rail[k]: continue
        z.tube([(x, ya + .95, za), (x, yb + .95, zb)], .025, 'mat_metalpaint_yellow', 10); z.tube([(x, ya + .5, za), (x, yb + .5, zb)], .014, 'mat_metalpaint_grey', 8, w=.6)
        for i in range(0, n + 1, 4): t = i / n; z.tube([(x, ya + (yb - ya) * t, za + (zb - za) * t), (x, ya + (yb - ya) * t + .95, za + (zb - za) * t)], .016, 'mat_metalpaint_grey', 8, w=.6)
def guard(z, path, y):
    for a, b in zip(path[:-1], path[1:]):
        z.tube([(a[0], y + 1, a[1]), (b[0], y + 1, b[1])], .025, 'mat_metalpaint_yellow', 10); z.tube([(a[0], y + .5, a[1]), (b[0], y + .5, b[1])], .014, 'mat_metalpaint_grey', 8); n = max(1, int(math.dist(a, b) / 1.1))
        for i in range(n + 1): t = i / n; z.tube([(a[0] + (b[0] - a[0]) * t, y, a[1] + (b[1] - a[1]) * t), (a[0] + (b[0] - a[0]) * t, y + 1, a[1] + (b[1] - a[1]) * t)], .018, 'mat_metalpaint_grey', 8, w=.6)
def bignum(z, side, v, txt, y=1.7, h=1.0, col='mat_metalpaint_oxblood'):
    with z.at(z.on(side, v), T(0, y, 0)): p, w = font.text(txt, h, .24); z.flat(p, '+z', .004, col)
@zone
def stairs_g(z):
    hole = sbox(-36, -2, -33.5, 7); z.floor('mat_concrete_floor', [(sbox(-36, -2.35, -33.4, -2.0), 'mat_metalpaint_yellow')], minus=hole); z.walls(brickwell(5.0), casing='mat_metalpaint_green'); z.flat(z.reg.intersection(sbox(-40, 7, -30, 20)), '-y', 4.4, 'mat_ceil_concrete'); z.flat(sbox(-35.88, 4.4, -31.12, 5), '-z', 7, 'mat_concrete')
    for a, b, pl, k in ((-36, -33.5, '+z', -2), (-36, -33.5, '-z', 7)): z.flat(sbox(a, -.8, b, 0), pl, k, 'mat_concrete')
    z.flat(sbox(-2, -.8, 7, 0), '-x', -33.5, 'mat_concrete')
    flight(z, -33.5, -31.14, -2, 7, 0, 5, rail=(1, 0)); guard(z, [(-33.42, 7.1), (-35.8, 7.1)], 0); guard(z, [(-33.56, -1.9), (-33.56, 6.9)], 0) if False else None
    bignum(z, 'n', -34, '1'); z.tube_lamp(-34.4, -5, 1.3, 4.0, 60, 'z', drop=.0) if False else None
    with z.at(z.on('n', -32.2), T(0, 2.9, 0)): z.box(-.5, 0, 0, .5, .12, .12, 'mat_metalpaint_grey', b=.02); z.flat(sbox(-.46, .02, .46, .1), '+z', .1215, 'emi_tube_cool', w=.2)
    z.light('area', (-32.2, 2.95, -7.7), '#e4f3e6', 55, 'main', (1, .1), (0, -.4, 1), fixture=True)
    for zz in (1.5, 8.4):
        with z.at(z.on('w', zz), T(0, 2.9, 0)): z.box(-.5, 0, 0, .5, .12, .12, 'mat_metalpaint_grey', b=.02); z.flat(sbox(-.46, .02, .46, .1), '+z', .1215, 'emi_tube_cool', w=.2)
        z.light('area', (-35.72, 2.95, zz), '#e4f3e6', 60, 'main', (.1, 1), (1, -.4, 0), fixture=True)
    z.pipe([(-35.7, 0, 9.7), (-35.7, 5, 9.7)], .06, 'mat_metalpaint_red', 1.4); z.emer_lamp('n', -35.2, 2.75, 18); z.emer_lamp('w', 4.5, 3.4, 18)
    with z.at(z.on('e', -5)): z.exit_sign(0, 2.7, .05, 0, both=False)
@zone
def stairs_f(z):
    land = sbox(-36, 7, -31, 10); z.floor('mat_concrete_floor', [(sbox(-36, 7, -33.4, 7.3), 'mat_metalpaint_yellow')], minus=sbox(-37, -9, -30, 7)); z.walls(brickwell(4.4), casing='mat_metalpaint_green'); z.ceil('mat_ceil_concrete')
    guard(z, [(-33.5, 7.12), (-35.8, 7.12)], 5); bignum(z, 's', -33.6, '2')
    for zz in (-4, 2): 
        with z.at(z.on('w', zz), T(0, 2.6, 0)): z.box(-.5, 0, 0, .5, .12, .12, 'mat_metalpaint_grey', b=.02); z.flat(sbox(-.46, .02, .46, .1), '+z', .1215, 'emi_tube_cool', w=.2)
        z.light('area', (-35.72, 7.65, zz), '#e4f3e6', 60, 'main', (.1, 1), (1, -.4, 0), fixture=True)
    z.tube_lamp(-33.6, 8.6, 1.3, 9.4, 55, 'x'); z.pipe([(-35.7, 5, 9.7), (-35.7, 9.4, 9.7)], .06, 'mat_metalpaint_red', 1.4); z.emer_lamp('s', -35, 2.75, 18); z.vent('n', -33, 3.3)
    with z.at(z.on('e', 8.5)): z.exit_sign(0, 2.75, .05, 0, both=False)
@zone
def stairs_b(z):
    y = -5.; hole = sbox(-36, -2, -33.5, 7); z.floor('mat_concrete_floor'); z.walls(brickwell(4.2), casing='mat_metalpaint_green'); z.ceil('mat_ceil_concrete', [hole]); z.flat(sbox(-2, -.8, 7, 0), '+x', -35.88, 'mat_brick_paint')
    flight(z, -35.88, -33.5, -2, 7, 0, -5, rail=(0, 1)); bignum(z, 's', -33.2, 'B')
    z.flat(Polygon([(-2, -5), (7, -5), (-2, -.5)]), '+x', -33.52, 'mat_wall_servlow') if False else None
    for x, zz in ((-32.2, -5), (-32.2, 2), (-32.2, 8.2)): z.tube_lamp(x, zz, 1.3, z.top, 52, 'z')
    z.pipe([(-35.7, -5, 9.7), (-35.7, -.8, 9.7)], .06, 'mat_metalpaint_red', 1.4); z.pipe([(-31.4, -1.1, -7.8), (-31.4, -1.1, 9.8)], .08, 'mat_metalpaint_green', 1.6); z.pipe([(-31.62, -1.05, -7.8), (-31.62, -1.05, 9.8)], .05, 'mat_metalpaint_grey', 1.6)
    z.emer_lamp('e', 4, 2.7, 18); z.emer_lamp('n', -33, 2.7, 16)
    with z.at(z.on('w', 8.6)): z.exit_sign(0, 2.5, .05, 0, both=False)
