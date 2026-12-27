"""The East Wing: opened with the mall, let go of in 2019, sealed behind a plywood wall that promises a spring. Nobody broke anything here. It stood still for seven years under a leaking
skylight: posters gave up their colours, leaves came in, one man swept. What is clean is used. Rooms: ew_street, ew_court (one space), ew_salon, ew_portrait, ew_pets, ew_travel, ew_end,
ew_rear, ew_link and the fronts of three units that nobody enters (ew_vacant, ew_keys, ew_bank). Walls, lamps, signs, hydrants and buttons come from the plan."""
from lib.arch import *
from lib import mats
from .home import safety, corr, portal, line, stencil, paint, shell, ghost, outlet, switch, fittings, plate, wfr
from .concourse import front
Z = {}
def zone(f): Z[f.__name__] = f; return f
WARM = '#ffcd94'; TUBE = '#efeede'
_m = mats.mat; G = 'mat_terrazzo_'
_m('mat_posters_old', 'postersold', '#ffffff', 1., 0, .7, .3, nset='smooth', mset='smooth')
_m('mat_leaf_dead', 'smooth', '#6e5334', 1., 0, .3, .5); _m('mat_leaf_dead_dark', 'smooth', '#4a3828', 1., 0, .3, .5); _m('mat_bark', 'oldplanks', '#a3937f', 1.1, 0, .5, 1.3)
_m('mat_damp', 'paint_ceil', '#d3c2a1', 3., 0, .5, .8, nset='paint'); _m('mat_damp_rim', 'paint_ceil', '#a78a60', 3., 0, .5, .8, nset='paint'); _m('mat_lime', 'paint', '#d8d6c6', 2., 0, .3, 1.2); _m('mat_dirt', 'soil', '#7d6f5f', 1.2, 0, .3, 1.)
_m(G + 'tide', 'terra_cream', '#9d8c70', mats.M[G + 'cream']['tile'], 0, .55, 1., **{k: v for k, v in mats.M[G + 'cream'].items() if k in ('nset', 'mset')}); _m('mat_kraft', 'paint', '#c6b492', 1.7, 0, .35, .6); _m('mat_kraft_dark', 'paint', '#b3a07c', 1.7, 0, .35, .6); _m('mat_tape', 'smooth', '#c9bb94', 1., 0, .9, .3); _m('mat_tarp', 'cardboard', '#4d5148', 2., 0, .5, 1.)
[_m('mat_carpet_track' + str(i), 'carpet', c, 1.5, 0, .3, 1.) for i, c in enumerate(('#595f62', '#5f6261', '#67655f'))]; _m('mat_wall_tea', 'paint', '#a89a7c', 3., 0, .9, 1.); _m('mat_wood_map', 'oak', '#8c7a66', 1.5, 0, 1., 1.); _m('mat_planks_studio', 'oldplanks', '#8a7f72', 2., 0, .6, .8); _m('mat_checker_dust', mats.M['mat_checker_bw']['set'], '#b8ad99', mats.M['mat_checker_bw']['tile'], 0, .45, 1., **{k: v for k, v in mats.M['mat_checker_bw'].items() if k in ('nset', 'mset')}); _m('mat_wall_powder', 'paint', '#b39c89', 3., 0, .9, 1.); _m('mat_velvet_oxblood', 'velvet', '#6b2a28', 1., 0, .4, 1.); _m('mat_sheet_steel', 'steelwork', '#8d8f8c', 1.6, 1., .7, 1.); _m('mat_keys', 'steelwork', '#b9b5a8', .5, 1., .9, .6); _m('mat_sheers', 'velvet', '#cfc3aa', .8, 0, .2, 1.)
OLD = 'mat_posters_old'; BONE, SMOKED, OAK = 'mat_wall_bone', 'mat_wood_smoked', 'mat_wood_oak'
# =================================================================== small vocabulary of the wing
def pic(z, x, y, w, h, i, fr='mat_darkmetal', d=.03, border=.03, curl=False):
    """a sheet of the bleached atlas (0-7 portrait, 8-11 wide) in a wall frame"""
    if fr: z.extrude(sbox(x - w / 2 - border, y - border, x + w / 2 + border, y + h + border).difference(sbox(x - w / 2, y, x + w / 2, y + h)), 0, d, fr, bevel=.006, wside=.5)
    if i < 8: u0, v0, u1, v1 = (i % 4) / 4, 1 - (i // 4 + 1) * .375, (i % 4 + 1) / 4, 1 - (i // 4) * .375
    else: j = i - 8; u0, v0, u1, v1 = (j % 2) / 2, .25 - (j // 2 + 1) * .125, (j % 2 + 1) / 2, .25 - (j // 2) * .125
    e = .002; q = d * .3 if fr else .004; k = .16 if curl else 0      # the lower corner has let go of the wall
    P = [(x - w / 2, y, q), (x + w / 2, y + k * .4, q + k), (x + w / 2, y + h, q), (x - w / 2, y + h, q)]; UV = [(u0 + e, v0 + e), (u1 - e, v0 + e), (u1 - e, v1 - e), (u0 + e, v1 - e)]
    if not k: z.add([[P[0], P[1], P[2]], [P[0], P[2], P[3]]], OLD, uv=[[UV[0], UV[1], UV[2]], [UV[0], UV[2], UV[3]]], chart=True); return
    m = (x + w / 2, y + h * .42, q); t = v0 + (v1 - v0) * .42; z.add([[P[0], P[1], m], [P[0], m, P[2]], [P[0], P[2], P[3]]], OLD, uv=[[UV[0], UV[1], (u1 - e, t)], [UV[0], (u1 - e, t), UV[2]], [UV[0], UV[2], UV[3]]], chart=True)
    z.add([[P[1], P[0], m]], 'mat_paper', chart=True)
def lightbox(z, x, y, w, h, i):
    """poster case of the mall: smoked wood, brass lip, the tubes behind it have been dead since 2019"""
    z.extrude(sbox(x - w / 2 - .11, y - .11, x + w / 2 + .11, y + h + .11).difference(sbox(x - w / 2 - .02, y - .02, x + w / 2 + .02, y + h + .02)), 0, .1, SMOKED, bevel=.012, wside=.6); pic(z, x, y, w, h, i, 'mat_brass', .06, .022)
def blob(cx, cz, r, seed=0, n=54, k=.22, sx=1., sz=1.):
    R = random.Random(seed); a = [R.uniform(0, 6.28) for _ in range(4)]; return Polygon([(cx + sx * r * q * math.cos(t), cz + sz * r * q * math.sin(t)) for t in np.linspace(0, 2 * math.pi, n, endpoint=False) for q in [1 + k * (.5 * math.sin(2 * t + a[0]) + .35 * math.sin(3 * t + a[1]) + .3 * math.sin(5 * t + a[2]) + .2 * math.sin(9 * t + a[3]))]])
def damp(cx, cz, r, seed=0, **k):
    """water that came more than once: rims of rust round a pale middle"""
    a, b, c = blob(cx, cz, r, seed, **k), blob(cx, cz, r * .955, seed, **k), blob(cx + r * .1, cz, r * .6, seed + 1, **k); return [(a, 'mat_damp_rim'), (b, 'mat_damp'), (c, 'mat_damp_rim'), (c.buffer(-r * .025), 'mat_damp')]
def tide(cx, cz, r, seed=0, **k):
    """the same water on a stone floor: shapes that go under the pattern, and rings of lime that go over it"""
    B = [blob(cx, cz, r * q, seed + i // 2, **k) for i, q in enumerate((1., .93, .7, .45))]; return [(B[0], G + 'tide'), (B[2], G + 'cream_lo')], [(b.difference(b.buffer(-w)), 'mat_lime') for b, w in zip(B, (.016, .007, .012, .009))]
def leaves(z, n, spot, y, seed=0, s=(.035, .075), mat=('mat_leaf_dead', 'mat_leaf_dead_dark', 'mat_leaf_dead'), down=False):
    """dead leaves: spot(R) -> x, z"""
    R = random.Random(seed)
    for i in range(n):
        x, q = spot(R); a = R.uniform(0, 6.28); l = R.uniform(*s); w = l * R.uniform(.38, .62); c, s_ = math.cos(a), math.sin(a); f = lambda u, v, h: (x + u * c - v * s_, y + h, q + u * s_ + v * c); h = 0 if down else R.uniform(.002, .008)
        P = [f(-l, 0, .001), f(-.4 * l, w, h), f(.35 * l, w * .8, h), f(l, 0, .002), f(.35 * l, -w * .8, h * .6), f(-.4 * l, -w, h * .6)]; t = [[P[0], P[1], P[5]], [P[1], P[2], P[5]], [P[2], P[4], P[5]], [P[2], P[3], P[4]]]; z.add([k[::-1] for k in t] if down else t, mat[i % len(mat)], w=.12)
def pendant(z, x, q, y=3.5, top=4.4, power=60, angle=128, lit=True):
    """1992: a bell of smoked glass, brass below and above"""
    with z.at(T(x, y, q)), z.lm(.6):
        z.lathe([(.225, 0), (.228, .012), (.22, .05), (.19, .15), (.13, .25), (.07, .3), (.045, .32)], 'mat_enamel_smoke', 24, crease=40); z.lathe([(.05, .31), (.12, .24), (.18, .145), (.208, .05), (.214, .003)], 'mat_ceil_white', 20, crease=60)
        z.lathe([(.214, 0), (.222, -.012), (.234, -.006), (.234, .014), (.226, .018)], 'mat_brass', 24, crease=60); z.lathe([(.05, .315), (.055, .33), (.05, .37), (.02, .385), (.012, .4)], 'mat_brass', 16, crease=40)
        z.sphere(0, .13, 0, .055, 'emi_bulb' if lit else 'mat_plastic_white', 14, 8, w=.2); z.tube([(0, .185, 0), (0, .31, 0)], .02, 'mat_brass', 8, w=.3); z.tube([(0, .38, 0), (0, top - y, 0)], .009, 'mat_brass', 7, w=.6)
        z.lathe([(.012, top - y - .05), (.05, top - y - .035), (.06, top - y - .01), (.06, top - y)], 'mat_brass', 16, crease=40)
    if lit: z.light('spot', (x, y - .01, q), WARM, power, 'main', (.09,), angle=angle, blend=.95, fixture=True)
def papered(z, name, x0, x1, y0, y1, k, plane='s', kinds=('mat_kraft', 'mat_kraft_dark', 'mat_kraft'), step=.92, seed=0, hole=None, low=None):
    """a shop window papered from inside: strips of wrapping paper, lapped, taped, seen from both sides. An object of its own (the engine may let it glow when a lamp burns behind it)"""
    R = random.Random(seed or name); n = max(2, round((x1 - x0) / step)); s = (x1 - x0) / n
    with z.obj(name, ((x0 + x1) / 2, 0, k)):
        ox = (x0 + x1) / 2
        for i in range(n):
            a, b = x0 + i * s - .03 - ox, x0 + (i + 1) * s + .03 - ox; e = .003 + .003 * (i % 2); bot = (low or y0) + R.uniform(-.0, .02); t = R.uniform(-.012, .012); p = Polygon([(a + t, bot)] + [(a + t + (b - a) * u, bot + (R.uniform(0, .03) if low else 0)) for u in (.25, .5, .75)] + [(b + t, bot), (b - t, y1 + .01), (a - t, y1 + .01)]).intersection(sbox(x0 - ox, y0 - .02, x1 - ox, y1 + .02))
            if hole: p = p.difference(affinity.translate(hole, -ox, 0))
            m = kinds[i % len(kinds)]
            if m == OLD:
                for g in polys(p): 
                    u = lambda q, r: ((q - a) / (b - a) * .245 + .25 * (i % 4 // 1 % 2), .127 + ((r - y0) / .92 % 1.) * .12); t3 = tri2d(g); t3 = np.asarray(t3)
                    P = np.stack([t3[..., 0], t3[..., 1], np.full(t3.shape[:2], -e)], -1)
                    for F, fl in ((P, 0), (P[:, ::-1], 1)): z.add(F, 'mat_paper', chart=True)
            else: z.flat(p, '+z', -e, m); z.flat(p, '-z', -e - .0008, m)
            for q in (y1 - .12, (y0 + y1) / 2 + .1, y0 + .16):
                if not hole or not affinity.translate(hole, -ox, 0).buffer(.08).contains(Point(b, q)): z.flat(sbox(b - .075, q, b + .055, q + .045), '-z', -e - .003, 'mat_tape', w=.3)
def col(z, *a): z.col(*a)
def cord(z, pts, r=.0065, mat='mat_metalpaint_ochre'): z.tube(pts, r, mat, 5, w=.3)
# =================================================================== the street and its skylight
SX0, SX1, SZ = 37., 69., 1.7
def ridge(z):
    """a spine of glass thirty-two metres long. Roofers laid tarpaulin over the two ends in the first winter; the middle was meant to follow"""
    y0, yb, yr = z.top, z.top + .62, z.top + 1.62; r = random.Random(7); w = 'mat_wall_cream'; n = 32
    for zz, pl in ((-SZ, '+z'), (SZ, '-z')):      # well: cream boards, a rust line where the gutter leaks
        S = [(blob(SX0 + 32 * r.random(), yb - .02, r.uniform(.25, .8), i, sz=.7), 'mat_damp') for i in range(9)] + [(sbox(SX0 - 1, yb - .05, SX1 + 1, yb + .1), 'mat_damp_rim')]
        z.partition(sbox(SX0, y0, SX1, yb), S, w, pl, zz)
    for x, pl in ((SX0, '+x'), (SX1, '-x')): z.flat(Polygon([(-SZ, y0), (SZ, y0), (SZ, yb), (0, yr), (-SZ, yb)]), pl, x, w)
    ring = [(SX0, -SZ), (SX0, SZ), (SX1, SZ), (SX1, -SZ)]
    for a, b, m in ((.0, .05, 'mat_brass'),):
        for (p, q) in zip(ring, ring[1:] + ring[:1]):
            z.box(min(p[0], q[0]) - .05, y0 - .035, min(p[1], q[1]) - .05, max(p[0], q[0]) + .05, y0 + .02, max(p[1], q[1]) + .05, m, b=.01, w=.6)
    M = 'mat_metalpaint_cream'; sl = math.atan2(yr - yb, SZ); L_ = math.hypot(SZ, yr - yb)
    for i in range(n + 1):      # rafters, every fourth one a tie beam as well
        x = SX0 + (SX1 - SX0) * i / n; k = i % 4 == 0
        for sg in (-1, 1):
            with z.at(T(x, yb, sg * SZ), RY(0 if sg > 0 else 180), RX(math.degrees(sl))): z.box(-.035 if k else -.022, -.07 if k else -.05, -L_, .035 if k else .022, .012, 0, M, b=.004, skip='+z-z', w=.5)
        if k: z.box(x - .03, yb - .08, -SZ, x + .03, yb, SZ, M, b=.006, skip='+z-z', w=.6); z.tube([(x, yb, 0), (x, yr - .05, 0)], .016, M, 6, w=.5)
    z.box(SX0, yr - .1, -.045, SX1, yr + .02, .045, M, b=.008, w=.6)
    for sg in (-1, 1):
        z.box(SX0, yb - .02, sg * SZ - .05, SX1, yb + .05, sg * SZ + .05, M, b=.006, w=.6)
        with z.at(T(0, yb + (yr - yb) / 2, sg * SZ / 2), RX(math.degrees(sl) * sg)): z.box(SX0, -.03, -.02, SX1, .012, .02, M, b=.003, w=.4)
    at = lambda x, t, sg, h=0: (x, yb + (yr - yb) * t + h, sg * SZ * (1 - t))
    for i in range(n):
        a, b = SX0 + i + .03, SX0 + i + .97; m = SX0 + i + .5
        for sg in (-1, 1):
            gone = i == 15 and sg > 0      # the pane that let the leaves in
            tarp = m < 46.6 - (sg > 0) * 1.2 or m > 60 + (sg > 0) * 1.6
            if tarp: z.quad(*([at(a - .1, -.02, sg, .03), at(b + .1, -.02, sg, .03), at(b + .1, 1, sg, .03), at(a - .1, 1, sg, .03)][::-sg]), 'mat_tarp', two=True, w=.35)
            elif not gone: z.sky_glass.append((at(a, 0, sg), at(b, 0, sg), at(b, 1, sg), at(a, 1, sg)))
            if tarp: continue
            if gone:
                P = [(0, 0), (1, 0), (1, .16), (.7, .08), (.52, .2), (.3, .06), (.1, .3), (0, .26)]; z.add([[at(a + (b - a) * p[0], p[1], sg) for p in t] for t in ([P[0], P[1], P[2]], [P[0], P[2], P[3]], [P[0], P[3], P[5]], [P[3], P[4], P[5]], [P[0], P[5], P[7]], [P[5], P[6], P[7]])], 'mat_enamel_stone', chart=True, w=.3); continue
            # dirt slid down the glass and lies against the lower bar, with what the trees sent
            xs = np.linspace(a, b, 9); top = [.05 + .1 * r.random() + (.1 if r.random() < .25 else 0) for _ in xs]
            for u in range(8): z.quad(at(xs[u], 0, sg, .012), at(xs[u + 1], 0, sg, .012), at(xs[u + 1], top[u + 1], sg, .012), at(xs[u], top[u], sg, .012), 'mat_dirt', two=True, w=.2)
            for _ in range(9 + 10 * (r.random() < .4)):
                t = min(.93, r.random() ** 2 * 1.05 + .03); u = r.uniform(a + .06, b - .06); q = A(at(u, t, sg, .016)); e = r.uniform(0, 6.28); l = r.uniform(.04, .085); d1 = A([1., 0, 0]); d2 = unit(A(at(u, t + .1, sg)) - A(at(u, t, sg))); f = lambda c, s: tuple(q + d1 * c + d2 * s)
                z.quad(f(l * math.cos(e), l * math.sin(e)), f(-l * .45 * math.sin(e), l * .45 * math.cos(e)), f(-l * math.cos(e), -l * math.sin(e)), f(l * .45 * math.sin(e), -l * .45 * math.cos(e)), 'mat_leaf_dead_dark', two=True, w=.1)
def site_wall(z):
    """the back of the promise: plywood that nobody was meant to see, studs, shores, the site door in raw pine"""
    d = L['doors']['d_ew_site']; H = 3.6; hole = sbox(-.56, -1, .56, 2.16)
    with z.at(z.on('w', 0)):
        n = 7; w = 7.76 / n; r = random.Random(3)
        for i in range(n):
            a = -3.88 + i * w
            for y0, y1 in ((.02, 2.44), (2.445, H)): p = sbox(a + .003, y0, a + w - .003, y1).difference(hole); z.extrude(p, 0, .018 + r.uniform(0, .003), 'mat_osb', bevel=.0015, wside=.4)
        S = [(-3.86 + i * w + (0 if 0 < i < n else 0)) for i in range(n + 1)]
        for x in S:
            x = min(max(x, -3.84), 3.84); y1 = H
            if abs(x) < .6: continue
            z.box(x - .022, .045, .02, x + .022, y1 - .045, .11, OAK, b=.003, w=.6)
        for x in (-.6, .6): z.box(x - .045, 0, .02, x + .045, H - .045, .11, OAK, b=.003, w=.6)
        z.box(-.6, 2.17, .02, .6, 2.26, .11, OAK, b=.003, w=.6)
        for y, a, b in ((0, -3.86, -.62), (0, .62, 3.86), (1.2, -3.86, -.64), (1.2, .64, 3.86), (2.42, -3.86, 3.86), (H - .045, -3.86, 3.86)): z.box(a, y, .024, b, y + .045, .106, OAK, b=.003, w=.5)
        for x in (-2.5, 2.95):      # shores against the wind that never came
            z.tube([(x, 2.44, .11), (x, .06, 1.25)], .038, OAK, 4, w=.6); z.box(x - .11, 0, 1.02, x + .11, .05, 1.42, OAK, b=.004); z.tube([(x, 1.22, .11), (x, .62, .97)], .026, OAK, 4, w=.4)
        for x, y, t, h, m in ((-1.75, 1.72, 'KEEP SHUT', .13, 'mat_metalpaint_black'), (-1.75, 1.54, 'DUST', .1, 'mat_metalpaint_black'), (1.95, 2.72, '4 x 8  E WING', .09, 'mat_metalpaint_oxblood')): line(z, t, h, y, m, x, d=.0225)
        for k in range(4): z.flat(sbox(1.5 + k * .05, 1.52, 1.506 + k * .05, 1.68), '+z', .0224, 'mat_metalpaint_black', w=.2)      # somebody counted here, twice
        z.flat(affinity.rotate(sbox(1.47, 1.595, 1.69, 1.601), 24), '+z', .0225, 'mat_metalpaint_black', w=.2)
        for x in (.0,): z.box(-.62, 2.3, .11, .62, 2.335, .16, OAK, b=.003, w=.5)
    x0 = z.i[0]
    for zz in (2.5, -2.95): col(z, x0, 0, zz - .1, x0 + 1.42, 2.4, zz + .1)
    # where the old opening ends above the boards the mall still shows its face
    with z.at(z.on('w', 0)): z.box(-3.88, H, 0, 3.88, H + .1, .13, 'mat_brass', b=.012); line(z, 'MAIN MALL', .3, H + .27, 'mat_brass', 0, 'serif', d=.03); z.extrude(font.outline('MAIN MALL', .3, 'serif', .02)[0] if False else sbox(-2.2, H + .2, -1.5, H + .22), 0, .02, 'mat_brass'); z.extrude(sbox(1.5, H + .2, 2.2, H + .22), 0, .02, 'mat_brass')
    # the lamp of the site: a halogen flood on a stand, cable to the door
    x, y, q = 33.2, 2.2, 2.9
    with z.at(T(x, 0, q)):
        for a in (20, 140, 260): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); z.tube([(0, .72, 0), (c * .5, .015, s * .5)], .014, 'mat_metalpaint_ochre', 7, w=.5); z.tube([(0, .34, 0), (c * .27, .335, s * .27)], .008, 'mat_steel', 5, w=.3)
        z.tube([(0, .3, 0), (0, 1.3, 0)], .02, 'mat_metalpaint_ochre', 9, w=.5); z.tube([(0, 1.25, 0), (0, y - .16, 0)], .014, 'mat_steel', 8, w=.5); z.cyl(0, 1.24, 0, .03, .07, 'mat_metalpaint_black', 10, w=.3)
        with z.at(T(0, y, 0), RY(90), RX(18)):
            z.box(-.15, -.11, -.09, .15, .11, .05, 'mat_metalpaint_ochre', b=.015); z.extrude(sbox(-.17, -.13, .17, .13).difference(sbox(-.135, -.095, .135, .095)), .05, .075, 'mat_metalpaint_black', bevel=.004); z.flat(sbox(-.135, -.095, .135, .095), '+z', .052, 'mat_ceil_white', w=.2); z.tube([(-.1, 0, .06), (.1, 0, .06)], .008, 'mat_plastic_white', 6, w=.2)
            [z.box(k - .003, -.095, .068, k + .003, .095, .074, 'mat_steel', b=0, w=.2) for k in (-.09, -.03, .03, .09)]; z.tube([(-.17, 0, -.02), (-.17, -.18, -.02), (.17, -.18, -.02), (.17, 0, -.02)], .008, 'mat_steel', 6, w=.3); [z.box(k - .004, .11, -.08, k + .004, .135, .04, 'mat_metalpaint_ochre', b=0, w=.2) for k in np.linspace(-.12, .12, 7)]
        cord(z, [(0, y - .2, -.02), (.02, 1.2, -.03), (.03, .4, -.05), (.1, .02, -.1), (-.3, .008, -.5), (-1.2, .008, -1.1), (-1.9, .008, -1.6), (-2.02, .008, -1.7)])
    col(z, x - .3, 0, q - .3, x + .3, y + .2, q + .3)
def bird(z, p, yaw, bank=0, pitch=0, s=1., mat='mat_brass'):
    with z.at(T(*p), RY(yaw), RX(pitch), RZ(bank), SC(s)), z.lm(.5):
        for k in (-1, 1): z.quad((0, .012, .17), (k * .03, 0, .02), (k * .012, .0, -.15), (0, .02, -.12), mat, two=True); z.quad((k * .02, .005, .08), (k * .19, .075, .085), (k * .17, .07, -.02), (k * .02, .005, -.05), mat, two=True); z.quad((k * .19, .075, .085), (k * .37, .05, -.06), (k * .33, .052, -.09), (k * .17, .07, -.02), mat, two=True); z.quad((0, .004, -.12), (k * .012, 0, -.13), (k * .06, .004, -.27), (k * .025, .004, -.22), mat, two=True)
def tree(z, x, q, y0, h, seed=5, room=None):
    """a fig that was promised light"""
    R = random.Random(seed); n = [0]
    def grow(p, d, r, ln, k):
        pts = [tuple(p)]; e = A(d, float)
        for i in range(3): e = unit(e + A([R.uniform(-.22, .22), R.uniform(-.02, .16), R.uniform(-.22, .22)])); p = A(p) + e * ln / 3; pts.append(tuple(p))
        if p[1] > y0 + h or room and not room.contains(Point(p[0], p[2])): return
        z.tube(pts, r, 'mat_bark', 8 if r > .03 else 5 if r > .01 else 4, w=.6 if r > .02 else .3); n[0] += 1
        if k == 0 or r < .004: return
        for i in range(3 if k > 3 else 2 if R.random() < .75 else 3): a = R.uniform(0, 6.28); f = unit(e * R.uniform(.75, 1.15) + A([math.cos(a), R.uniform(-.1, .35), math.sin(a)]) * .72); grow(p, f, r * R.uniform(.55, .7), ln * R.uniform(.62, .84), k - 1)
    z.lathe([(.12, 0), (.085, .1), (.07, .3)], 'mat_bark', 10) if False else None
    with z.lm(.8): z.tube([(x, y0 - .05, q), (x + .02, y0 + .5, q - .02), (x - .02, y0 + 1.05, q + .02)], .062, 'mat_bark', 10)
    for a in (.4, 2.3, 4.4): grow((x - .02, y0 + 1.02, q + .02), (math.cos(a) * .5, 1, math.sin(a) * .5), .036, .85, 5)
def shutter_grille(z, w, h, y0, bow=0.):
    """rolling grille: rods and links, rusted into its rails"""
    n = int((h - y0) / .062)
    for i in range(n):
        y = y0 + i * .062; r = .0045; m = 'mat_rust' if i < 9 or i % 7 == 3 else 'mat_sheet_steel'
        z.tube([(-w / 2, y, 0), (0, y - bow * (1 - i / n) ** 2, .0), (w / 2, y, 0)], r, m, 4, w=.3, caps=False)
        if i == n - 1: continue
        for k in range(int(w / .19)): x = -w / 2 + .1 + k * .19 + (.095 if i % 2 else 0); (z.quad((x - .006, y - .006, .006), (x + .006, y - .006, .006), (x + .006, y + .068, .006), (x - .006, y + .068, .006), m, two=True, w=.15) if x < w / 2 - .03 else None)
    z.box(-w / 2 + .01, y0 - .07, -.025, w / 2 - .01, y0 - .005, .025, 'mat_rust', b=.005)
    for s in (-1, 1): z.box(s * w / 2 - .035, 0, -.05, s * w / 2 + .035, h, .045, 'mat_rust', b=.004, w=.7)
def key(R):
    """outline of one key hanging from its eye at 0,0"""
    b = R.choice((circle(0, -.013, .0135, 10), rrect(-.014, -.027, .014, .0, .006, 2), Polygon([(-.015, -.004), (0, 0.003), (.015, -.004), (.012, -.026), (-.012, -.026)]))); l = R.uniform(.026, .04); s = Polygon([(-.0045, -.024), (.0045, -.024), (.0045, -.024 - l * .4), (.0065, -.024 - l * .55), (.003, -.024 - l * .7), (.006, -.024 - l * .85), (0, -.024 - l), (-.0045, -.024 - l * .92)]); return unary_union([b, s])
def keywall(z, x0, x1, y0, y1, seed, dx=.075, dy=.1, z0=.012):
    R = random.Random(seed); K = [key(R) for _ in range(9)]
    for j in range(int((y1 - y0) / dy)):
        for i in range(int((x1 - x0) / dx)):
            if R.random() < .09: continue      # empty hooks
            x, y = x0 + (i + .5) * dx, y1 - (j + .3) * dy; k = K[(i * 5 + j * 3 + R.randint(0, 1)) % 9]; z.flat(affinity.translate(affinity.rotate(k, R.gauss(0, 7), origin=(0, 0)), x, y), '+z', z0 + R.uniform(.002, .01), 'mat_brass' if (i + j * 2) % 5 < 2 else ('mat_keys' if (i * j) % 7 else 'mat_rust'), w=.12)
        z.box(x0, y1 - (j + .3) * dy - .002, .0, x1, y1 - (j + .3) * dy + .002, z0, 'mat_steel', b=0, skip='-x+x-z', w=.2)
@zone
def ew_street(z):
    X0, Z0, X1, Z1 = z.i; R = random.Random(19)
    # ---- floor: what he sweeps shines, the rest has lain under seven years
    ways = [[(31, 0), (34, .2), (36.2, -1.2), (37, -4)], [(34, .2), (42, .4), (48.6, 5.2)], [(42, .4), (54, .3), (66, -.2), (75, 0)], [(48, -1.4), (48, -4)]]
    U, O = [sum(q, []) for q in zip(tide(53.0, 1.05, 1.3, 4, sx=1.25), tide(47.2, -2.2, .75, 9), tide(58.3, 1.9, .6, 11))]; F = z.worn(ways, .75, 1.9, 1.2) + U
    F += [(z.reg.difference(sbox(31.62, -3.38, 74.38, 3.38)).difference(sbox(47.2, 0, 60.8, 9)), G + 'bottle'), (sbox(31.74, -3.5, 74.26, 3.5).difference(sbox(31.8, -3.32, 74.2, 3.32)).difference(sbox(47.2, 0, 60.8, 9)), G + 'charcoal'), (sbox(47.12, 3.3, 60.88, 3.9), G + 'oxblood')]
    for x, _, q in fittings('ew_street'):      # a rug of stone under every lamp
        s = lambda r: Polygon([(x - r * 1.35, 0), (x, -r), (x + r * 1.35, 0), (x, r)]); F += [(s(1.95), G + 'charcoal'), (s(1.88), G + 'oxblood'), (s(1.25), G + 'charcoal'), (s(1.2), G + 'ochre'), (s(.62), G + 'bottle')]
    F += O
    z.floor(G + 'cream', F)
    # ---- walls: every shop keeps the colour of its front
    N = [(31, 43, 'mat_glaze_oxblood', 'mat_wall_bone'), (43, 53, 'mat_glaze_bottle', 'mat_wall_smoke'), (53, 65, 'mat_glaze_honey', 'mat_wall_bone'), (65, 75, 'mat_glaze_slate', 'mat_wall_stone')]
    def side(sd):
        if sd == 'n': return 'mat_wall_bone', [(sbox(a, 0, b, 2.98), t) for a, b, t, w in N] + [(sbox(a, 2.98, b, 4.4), w) for a, b, t, w in N]
        if sd == 's': return 'mat_wall_bone', [(sbox(31, 0, 47.2, 1.1), 'mat_glaze_oxblood'), (sbox(31, 1.1, 47.2, 1.2), 'mat_glaze_bottle'), (sbox(31, 1.2, 47.2, 2.9), 'mat_glaze_cream'), (sbox(60.8, 0, 75, 4.4), 'mat_travertine')]
        return 'mat_wall_cream', [(sbox(-60, 0, 60, 1.1), 'mat_glaze_bottle'), (sbox(-60, 1.1, 60, 1.2), 'mat_glaze_oxblood'), (sbox(-60, 1.2, 60, 2.9), 'mat_glaze_cream')]
    KEYW, KEYS = sbox(39.7, .95, 41.15, 2.55), sbox(41.5, .0, 44.5, 2.6)
    shell(z, side, 'mat_brass', holes=dict(s=[KEYW, sbox(41.5, -1, 44.5, 2.6)]))
    # ---- ceiling
    C = []
    for x, q, r, s in ((36.4, -1.9, .8, 1), (45.1, 2.2, 1.1, 2), (53.2, 2.5, 1.35, 3), (58.6, -2.5, .9, 5), (66.2, 2.3, .8, 6), (70.6, -.6, 1.0, 8)): C += damp(x, q, r, s)
    hole = sbox(SX0, -SZ, SX1, SZ); z.ceil('mat_ceil_white', [hole], shapes=C, w=.6)
    with z.lm(.5): ridge(z); z.crown('mat_ceil_white', .16)
    for q in (-2.55, 2.55):      # two raised lines run the length of the street, with the slots of the air between them
        z.box(X0, z.top - .03, q - .05, X1, z.top + .01, q + .05, 'mat_brass', b=.006, w=.3) if q < 0 else (z.box(X0, z.top - .03, q - .05, X1, z.top + .01, q + .05, 'mat_brass', b=.006, w=.3))
        for x in (39, 49.5, 56.5, 63, 72): z.slot(x - .9, q * 1.28 - .06, x + .9, q * 1.28 + .06)
    for x in np.arange(33.5, 75, 3.6): z.sprinkler(x, -2.15 if int(x) % 2 else 2.15)
    for x, y, q in fittings('ew_street'): pendant(z, x, q, y, z.top + (.55 if SX0 < x < SX1 else 0), 240)
    for x, _, q in fittings('ew_street'):
        if SX0 < x < SX1: z.box(x - .03, z.top + .55, -SZ, x + .03, z.top + .62, SZ, 'mat_metalpaint_cream', b=.006, skip='+z-z', w=.6)
    # a plaster patch came down where the pane is missing: lath, wire, dust
    # ---- fronts of the four shops
    with z.lm(.62): front(z, 'n', 31.2, 42.95, 'mat_enamel_rust', bulk='mat_glaze_oxblood', lamps=False); front(z, 'n', 43.05, 52.95, 'mat_enamel_bottle', bulk='mat_glaze_bottle', lamps=False); front(z, 'n', 53.05, 64.95, 'mat_enamel_ochre', bulk='mat_glaze_honey', lamps=False); front(z, 'n', 65.05, 74.8, 'mat_enamel_slate', bulk='mat_glaze_slate', lamps=False)
    with z.at(z.on('n', 37.05), T(0, 3.52, 0)):
        z.letters('Shear Delight', .44, 'mat_brass', 'mat_brass', d=.05, z=.175, font_='serif', bevel=.006)
        for s in (-1, 1):      # a pair of combs
            with z.at(T(s * 3.6, .22, .175)): z.extrude(unary_union([rrect(-.62, .06, .62, .15, .03)] + [sbox(-.6 + k * .048, -.13, -.576 + k * .048, .07) for k in range(26) if k not in (7, 8, 19)]), 0, .025, 'mat_brass', bevel=.004, wside=.3)
    with z.at(z.on('n', 48), T(0, 3.56, 0)):
        z.letters('SAY CHEESE', .42, 'mat_enamel_cream', 'mat_brass', d=.06, z=.175, font_='sansb', bevel=.006, track=.06)
        for s in (-1, 1):
            with z.at(T(s * 3.3, .2, .175)): z.extrude(circle(0, 0, .27, 30).difference(circle(0, 0, .235, 30)), 0, .04, 'mat_brass', bevel=.005); [z.flat(Polygon([(.235 * math.cos(a), .235 * math.sin(a)), (.235 * math.cos(a + 1.02), .235 * math.sin(a + 1.02)), (.085 * math.cos(a + 1.5), .085 * math.sin(a + 1.5))]), '+z', .006 + .003 * k, 'mat_enamel_cream' if k % 2 else 'mat_enamel_stone', w=.3) for k in range(6) for a in [k * math.pi / 3]]
    with z.at(z.on('n', 59), T(0, 3.54, 0)):      # the W fell off in the third winter; its shadow stayed on the board
        full, w = font.outline('Paws and Claws', .42, 'serif', .02); gs = sorted(full.geoms, key=lambda g: g.bounds[0]); g = [k for k in gs if k.bounds[0] > full.bounds[2] * .52 and k.bounds[2] - k.bounds[0] > .36] ; lost = g[-1] if g else gs[2]
        z.extrude(unary_union([k for k in gs if k is not lost]), .175, .225, 'mat_enamel_oxblood', 'mat_brass', bevel=.006, wside=.5); z.flat(lost.buffer(.006), '+z', .1712, 'mat_enamel_cream')
        for s in (-1, 1):
            with z.at(T(s * 4.1, .2, .175)): z.extrude(unary_union([ellipse(0, -.07, .13, .1, 20)] + [ellipse(.155 * math.cos(a), .155 * math.sin(a) - .02, .042, .058, 12) for a in (.45, 1.2, 1.94, 2.7)]), 0, .035, 'mat_enamel_oxblood', bevel=.006, wside=.4)
    with z.at(z.on('n', 70), T(0, 3.56, 0)):
        z.letters('ONE WAY TRAVEL', .38, 'mat_brass', 'mat_brass', d=.05, z=.175, font_='sansb', bevel=.006, track=.05)
        z.extrude(Polygon([(-4.15, .1), (-3.2, .1), (-3.2, -.02), (-2.85, .19), (-3.2, .4), (-3.2, .28), (-4.15, .28)]), .175, .21, 'mat_brass', bevel=.006, wside=.4)
    # ---- a unit to let
    with z.at(z.on('s', 34.5)):
        for s in (-1, 1): z.box(s * 3.22 - .2, 0, 0, s * 3.22 + .2, .2, .26, 'mat_travertine', b=.012); z.box(s * 3.22 - .17, .2, 0, s * 3.22 + .17, 4.3, .2, 'mat_glaze_cream', b=.015); z.box(s * 3.22 - .19, 3.2, 0, s * 3.22 + .19, 3.27, .23, 'mat_brass', b=.01)
        n = 5; w = 6.04 / n
        for i in range(n): p = sbox(-3.02 + i * w + .004, .03, -3.02 + (i + 1) * w - .004, 3.2); z.extrude(p, .02, .042 + R.uniform(0, .006), 'mat_osb' if i == 3 else 'mat_wall_slate', OAK, bevel=.002); [z.extrude(circle(-3.02 + i * w + (.05 if k else w - .05), y, .008, 6), .045, .052, 'mat_steel', wface=.2) for k in (0, 1) for y in (.2, 1.2, 2.2, 3.05)]
        band = sbox(-3, 1.5, 3, 2.5).difference(sbox(-3.02 + 3 * w, 0, -3.02 + 4 * w, 9)); t = affinity.translate(font.outline('SPACE TO LET', .56, 'sansb', .02)[0], 0, 1.72); z.flat(t.intersection(band), '+z', .0495, 'mat_wall_cream', w=.6); z.flat(affinity.translate(font.outline('6 500 sq ft  Ask at the desk', .13, 'serif', .02)[0], 0, 1.36).intersection(sbox(-3, 0, -3.02 + 3 * w, 9)), '+z', .0495, 'mat_wall_cream', w=.5)
        z.extrude(rrect(-3.0, 3.34, 3.0, 4.16, .1), 0, .12, 'mat_enamel_stone', bevel=.015); g = affinity.translate(font.outline('Carousel Shoes', .4, 'serif', .02)[0], 0, 3.55); z.flat(g, '+z', .1212, 'mat_wall_cream')      # the name came down, its outline stayed clean
        [z.sphere(x, 3.75 + .16 * (k % 2), .122, .009, 'mat_rust', 6, 4, w=.1) for k, x in enumerate(np.linspace(-1.9, 1.9, 14))]
        with z.at(T(1.62, .84, .055), RZ(-3)): pic(z, 0, 0, .9, .225, 11, None)
    # ---- KEY BAR
    with z.at(z.on('s', 42.4)):      # local x runs west
        u = lambda x: 42.4 - x
        z.extrude(rrect(-3.1, 3.02, 3.1, 4.14, .12), 0, .15, 'mat_enamel_oxblood', bevel=.018); z.box(-3.14, 2.95, 0, 3.14, 3.03, .19, 'mat_brass', b=.012); z.letters('KEY BAR', .5, 'mat_brass', 'mat_brass', d=.05, z=.152, font_='sansb', bevel=.008, track=.06) if False else None
        t, w = font.outline('KEY BAR', .46, 'sansb', .08); z.extrude(affinity.translate(t, 1.35, 3.36), .152, .2, 'mat_brass', bevel=.006, wside=.5)
        k = unary_union([circle(-2.45, 3.58, .36, 34).difference(circle(-2.45, 3.58, .21, 28)), sbox(-2.12, 3.51, -.35, 3.65), sbox(-.62, 3.3, -.46, 3.55), sbox(-.95, 3.36, -.8, 3.55), sbox(-1.2, 3.42, -1.1, 3.55)]); z.extrude(k, .152, .215, 'mat_brass', bevel=.012, wside=.5)
        for a, b in ((u(41.15), u(39.7)),):      # show window beside the shutter
            z.extrude(sbox(a - .07, .88, b + .07, 2.62).difference(sbox(a, .95, b, 2.55)), 0, .05, 'mat_brass', bevel=.006); z.box(a - .1, .84, 0, b + .1, .9, .12, 'mat_brass', b=.01)
            with z.at(T(0, 0, -.34)): z.partition(sbox(a, .95, b, 2.55), [], 'mat_velvet_teal', '+z', 0)
            for x, pl in ((a, '+x'), (b, '-x')): z.flat(sbox(-.34, .95, 0, 2.55) if True else None, pl, x, 'mat_wall_cream', w=.5)
            z.flat(sbox(a, -.34, b, 0), '+y', .95, 'mat_velvet_teal', w=.6); z.flat(sbox(a, -.34, b, 0), '-y', 2.55, 'mat_wall_cream', w=.4)
            with z.at(T(0, 0, -.33)): keywall(z, a + .06, b - .06, 1.06, 2.32, 7); line(z, 'EVERY LOCK IN MERRYFIELD', .055, 2.41, 'mat_brass', (a + b) / 2)
        with z.at(T(u(43), 0, -.12)): shutter_grille(z, 3.0, 2.6, .36, .05); z.box(-1.6, 2.6, -.2, 1.6, 2.94, .1, 'mat_metalpaint_grey', b=.015)
        with z.at(T(u(43) - .7, 1.2, -.1)): z.extrude(sbox(-.24, 0, .24, .3), 0, .003, 'mat_paper', wface=.8); line(z, 'BACK IN', .06, .19, 'mat_metalpaint_black', d=.004); line(z, '5 MIN', .1, .05, 'mat_metalpaint_oxblood', d=.004)
        for x in (u(39.3), u(44.95)): z.box(x - .16, 0, 0, x + .16, 2.95, .13, 'mat_glaze_oxblood', b=.012); z.box(x - .18, 0, 0, x + .18, .2, .17, 'mat_travertine', b=.01)
    # ---- the bank: a small temple with the name taken down
    with z.at(z.on('s', 68)), z.lm(.7):
        S = 'mat_travertine'; B = 'mat_brass'
        z.box(-6.75, 0, 0, 6.75, .34, .16, 'mat_marble_black', b=.012, w=.7)
        for x in (-6.3, -2.3, 2.3, 6.3): z.box(x - .3, .34, 0, x + .3, .5, .3, S, b=.012); z.box(x - .24, .5, 0, x + .24, 3.2, .2, S, b=.02); [z.box(x - .16 + k * .08 - .018, .75, .2, x - .16 + k * .08 + .018, 3.0, .212, S, b=.004, w=.3) for k in range(5)]; z.box(x - .3, 3.2, 0, x + .3, 3.34, .3, S, b=.015)
        z.box(-6.75, 3.34, 0, 6.75, 3.98, .24, S, b=.02); z.box(-6.86, 3.98, 0, 6.86, 4.1, .38, S, b=.03); [z.box(x - .05, 3.9, .24, x + .05, 3.98, .34, S, b=.006, w=.3) for x in np.arange(-6.6, 6.61, .22)]
        g, w = font.outline('HALDEN SAVINGS', .4, 'serif', .1); g = affinity.translate(g, 0, 3.47); z.flat(g, '+z', .2412, 'mat_wall_bone'); [z.sphere(x, y, .242, .007, 'mat_rust', 6, 4, w=.1) for x in np.linspace(w / -2 + .1, w / 2 - .1, 26) for y in (3.53, 3.8) if g.contains(Point(x, y))]
        # doors: bronze, chained
        z.extrude(sbox(-1.42, .0, 1.42, 3.18).difference(sbox(-1.2, -1, 1.2, 2.96)), 0, .1, 'mat_marble_black', bevel=.012); z.flat(sbox(-1.2, .34, 1.2, 2.96), '+z', .004, 'mat_enamel_brown')
        for s in (-1, 1):
            z.extrude(sbox(min(s * .01, s * 1.19), .02, max(s * .01, s * 1.19), 2.94), .16 if False else .02, .06, 'mat_enamel_brown', bevel=.006)
            for y0, y1 in ((.24, .95), (1.12, 1.95), (2.1, 2.78)): q = sbox(min(s * .16, s * 1.04), y0, max(s * .16, s * 1.04), y1); z.extrude(q.difference(q.buffer(-.045, join_style=2)), .06, .075, B, bevel=.006, wside=.4); z.extrude(q.buffer(-.09, join_style=2), .06, .07, 'mat_enamel_brown', bevel=.008, wside=.4)
            z.tube([(s * .085, .9, .06), (s * .085, .93, .13), (s * .085, 1.52, .13), (s * .085, 1.55, .06)], .016, B, 10)
        z.tube([(.1 * math.cos(t), 1.18 + .045 * math.sin(t) + .015 * math.sin(3 * t), .135 + .035 * math.sin(t)) for t in np.linspace(0, 6.28, 25)][:-1], .012, 'mat_steel', 6, closed=True); z.box(-.035, 1.02, .15, .035, 1.11, .185, B, b=.008); z.tube([(-.02, 1.11, .168), (-.02, 1.15, .168), (.02, 1.15, .168), (.02, 1.11, .168)], .006, 'mat_steel', 6)
        # two blind windows, and between them and the door the night safe with a plate welded over it
        for s in (-1, 1):
            q = sbox(s * 4.3 - 1.25, 1.0, s * 4.3 + 1.25, 2.9); z.extrude(q.buffer(.14, join_style=2).difference(q), 0, .09, S, bevel=.014); z.flat(q, '+z', .006, 'mat_wall_smoke'); z.box(s * 4.3 - 1.45, .88, 0, s * 4.3 + 1.45, .98, .2, S, b=.014)
            [z.box(x - .014, 1.0, .03, x + .014, 2.9, .058, 'mat_enamel_brown', b=.003, w=.3) for x in np.arange(s * 4.3 - 1.1, s * 4.3 + 1.2, .157)]; [z.box(s * 4.3 - 1.25, y - .02, .024, s * 4.3 + 1.25, y + .02, .064, 'mat_enamel_brown', b=.003, w=.3) for y in (1.2, 1.95, 2.7)]
        with z.at(T(-4.3, 1.5, .066)): pic(z, 0, 0, 1.4, .35, 10, 'mat_brass', .02, .02)
        with z.at(T(1.86, 0, .0)):      # night safe
            z.extrude(rrect(-.22, .92, .22, 1.62, .03), 0, .07, 'mat_steel', bevel=.01); z.extrude(sbox(-.17, 1.02, .17, 1.4), .07, .082, 'mat_rust', bevel=.002); z.tube([(-.17, 1.02, .08), (.17, 1.02, .08), (.17, 1.4, .08), (-.17, 1.4, .08)], .008, 'mat_steel', 6, closed=True, w=.3); line(z, 'NIGHT SAFE', .045, 1.49, 'mat_metalpaint_black', d=.071)
        with z.at(T(-1.86, 1.75, 0)):      # a clock whose hands were taken along
            z.extrude(circle(0, 0, .3, 36), 0, .06, B, bevel=.015); z.flat(circle(0, 0, .262, 36), '+z', .061, 'mat_wall_bone'); [z.flat(affinity.rotate(sbox(-.006 if k % 3 else -.011, .19, .006 if k % 3 else .011, .24), k * 30, origin=(0, 0)), '+z', .0615, 'mat_metalpaint_black', w=.2) for k in range(12)]; z.extrude(circle(0, 0, .014, 10), .061, .075, B, wface=.2); z.flat(circle(0, -.09, .05, 14), '+z', .0613, 'mat_wall_stone', w=.2)
    # ---- the beam of the court and the wall at the east end
    z.box(47.12, 3.92, 3.86, 60.88, 4.42, 4.12, 'mat_wall_cream', b=.012, skip='-x+x'); z.box(47.12, 3.89, 3.83, 60.88, 3.95, 4.15, 'mat_brass', b=.01, skip='-x+x', w=.6)
    with z.at(T(54, 4.03, 3.858), RY(180)): z.letters('Fountain Court', .27, 'mat_brass', 'mat_brass', d=.035, font_='serif', bevel=.004)
    with z.at(z.on('e', 0)):
        z.extrude(rrect(-1.95, 2.95, 1.95, 3.95, .1), 0, .1, 'mat_enamel_bottle', bevel=.015); line(z, 'EAST ENTRANCE', .26, 3.5, 'mat_enamel_cream', 0, d=.102); line(z, 'PARKING  LEVEL P', .17, 3.14, 'mat_enamel_cream', .16, d=.102); z.extrude(Polygon([(-1.52, 3.33), (-1.3, 3.33), (-1.3, 3.24), (-1.22, 3.24), (-1.41, 3.1), (-1.6, 3.24), (-1.52, 3.24)]), .1, .104, 'mat_enamel_cream')
        for v in (-3.05, 2.35): 
            with z.at(T(0, 0, 0)): lightbox(z, v, 1.0, .78, 1.17, 3 if v < 0 else 7) if v < 0 else None
    z.skirting('mat_terrazzo_charcoal', .16, .025); z.rail('mat_brass', 1.1, [(0, 0), (.012, .004), (.012, .02), (0, .024)]) if False else None
    for x in (47.12, 60.88): z.guard(x, 4.0 - WT, 1 if x < 50 else -1, -1) if False else None
    with z.lm(.7): site_wall(z)
    safety(z)
    # ---- what came in through the pane, and the letter that fell
    leaves(z, 330, lambda r: (53.1 + r.gauss(0, 1.5), .95 + r.gauss(0, .75)), .003, 1); leaves(z, 130, lambda r: (r.uniform(46, 62), 3.75 - abs(r.gauss(0, .16)) if r.random() < .3 else -3.72 + abs(r.gauss(0, .14))), .003, 2); leaves(z, 60, lambda r: (r.uniform(33, 74), r.choice((-1, 1)) * r.uniform(2.6, 3.7)), .003, 3)
    with z.at(T(60.9, 0, -3.3), RY(24), RX(-78)): full, w = font.outline('w', .42, 'serif'); z.extrude(affinity.translate(full, 0, .02), 0, .05, 'mat_enamel_oxblood', 'mat_brass', bevel=.006, back=True)
    # ---- one yellow line of cable: from the site door along the wall to the only shop with a lamp
    pts = [(31.16, .02, .75), (31.5, .008, 1.1), (32.1, .008, .3), (32.6, .008, -1.6), (33.6, .008, -2.9), (35.0, .008, -3.45), (36.0, .008, -3.62), (36.35, .008, -3.75), (36.42, .008, -4.02), (36.45, .008, -4.2)]; cord(z, pts, .008); z.box(31.9, .0, -.25, 32.5, .012, .42, 'mat_rubber', b=.004)
@zone
def ew_court(z):
    X0, Z0, X1, Z1 = z.i; cx, cz = 54.6, 10.3; R = random.Random(8); y1 = z.top
    ways = [[(48.6, 4), (48.6, 12.6), (51.2, 12.8), (51.2, 5.2), (49, 4.6)]]
    U, O = [sum(q, []) for q in zip(tide(57.5, 7.6, .8, 21), tide(49.6, 5.6, .6, 23))]; F = z.worn(ways, .8, 1.7, 1.2) + U + [(circle(cx, cz, 3.62, 64).difference(circle(cx, cz, 3.5, 64)), G + 'charcoal'), (circle(cx, cz, 3.5, 64), G + 'bottle'), (circle(cx, cz, 2.95, 64), G + 'charcoal'), (circle(cx, cz, 2.88, 64), G + 'ochre'), (circle(cx, cz, 2.5, 48), G + 'charcoal')]
    for k in range(16): a = k * math.pi / 8; F += [(Polygon([(cx + 3.62 * math.cos(a - .05), cz + 3.62 * math.sin(a - .05)), (cx + 4.6 * math.cos(a), cz + 4.6 * math.sin(a)), (cx + 3.62 * math.cos(a + .05), cz + 3.62 * math.sin(a + .05))]).intersection(z.reg), G + 'oxblood')]
    F += O + [(circle(cx, cz, 2.05, 40), 'mat_mosaic_teal' if 'mat_mosaic_teal' in mats.M else 'mat_glaze_bottle')] + [(blob(cx, cz, 1.72, 5, k=.06), 'mat_lime'), (blob(cx, cz, 1.62, 5, k=.06), 'mat_glaze_bottle'), (blob(cx + .2, cz + .25, .95, 6, k=.2), 'mat_lime'), (blob(cx + .2, cz + .25, .9, 6, k=.2), 'mat_dirt')]
    z.floor(G + 'cream', F)
    def side(sd):
        b = [(sbox(-99, 0, 99, 1.1), 'mat_glaze_bottle'), (sbox(-99, 1.1, 99, 1.2), 'mat_glaze_oxblood'), (sbox(-99, 1.2, 99, 2.9), 'mat_glaze_cream')]
        if sd == 's':      # the water wall behind the fountain, dry, with the beard the water left
            b += [(sbox(51.7, 0, 57.5, 3.5), 'mat_glaze_bottle')]; r = random.Random(5)
            for i in range(30): x = r.uniform(51.8, 57.3); w = r.uniform(.03, .16); h = r.uniform(.3, 3.2); b.append((Polygon([(x - w, 3.44), (x + w, 3.44), (x + w * .5, 3.44 - h), (x, 3.38 - h * 1.03), (x - w * .6, 3.44 - h)]).intersection(sbox(51.72, .3, 57.48, 3.5)), 'mat_lime'))
            b.append((blob(54.2, .22, .8, 3, sx=3.2, sz=.35).intersection(sbox(51.72, .0, 57.48, .6)), 'mat_lime'))
        return 'mat_wall_cream', b
    shell(z, side, 'mat_brass'); z.skirting('mat_terrazzo_charcoal', .16, .025); z.crown('mat_ceil_white', .16)
    # ---- ceiling: a drum over the fountain with a small eye of glass
    r0 = 3.0; hole = circle(cx, cz, r0, 48); C = damp(49.4, 11.9, 1.0, 31) + damp(58.9, 5.7, .8, 33); z.ceil('mat_ceil_white', [hole], shapes=C)
    with z.at(T(cx, 0, cz)):
        z.lathe([(r0 - .06, y1 - .02), (r0 - .06, y1 - .05), (r0 + .1, y1 - .05), (r0 + .12, y1)], 'mat_brass', 48, crease=30); z.lathe([(r0, y1 - .02), (r0, y1 + .95)], 'mat_wall_oxblood', 48, flip=True); z.lathe([(r0, y1 + .95), (r0 - .14, y1 + .97), (r0 - .16, y1 + 1.0), (r0 - .16, y1 + 1.12)], 'mat_ceil_white', 48, flip=True, crease=30)
        z.lathe([(r0 - .16, y1 + 1.12), (2.0, y1 + 1.5), (.95, y1 + 1.72)], 'mat_wall_cream', 48, flip=True, crease=60); z.lathe([(.95, y1 + 1.72), (.9, y1 + 1.7), (.86, y1 + 1.74), (.86, y1 + 1.9)], 'mat_brass', 32, flip=True, crease=30)
        for k in range(12): a = k * 30; 
        for k in range(12):
            with z.at(RY(k * 30)): z.tube([(r0 - .17, y1 + 1.11, 0), (2.0, y1 + 1.485, 0), (.95, y1 + 1.7, 0)], .022, 'mat_brass', 6, w=.4)
        for k in range(3): 
            with z.at(RY(k * 60)): z.box(-.86, y1 + 1.8, -.015, .86, y1 + 1.84, .015, 'mat_metalpaint_cream', b=.003, w=.3)
    z.sky_glass.append(tuple((cx + a * .78, y1 + 1.88, cz + b * .78) for a, b in ((-1, -1), (-1, 1), (1, 1), (1, -1))))
    leaves(z, 34, lambda r: (cx + r.uniform(-.6, .6), cz + r.uniform(-.6, .6)), y1 + 1.87, 77, down=True)
    # ---- forty brass birds on wires, on their way out through the eye since 1992
    n = 40
    for i in range(n):
        t = i / (n - 1); a = 2 * math.pi * (.12 + 1.9 * t); r = 2.35 - 1.75 * t ** 1.3 + R.uniform(-.14, .14); y = 2.55 + 3.05 * t ** .9 + R.uniform(-.1, .1); x, q = cx + r * math.cos(a), cz + r * math.sin(a); fallen = i in (3, 9, 16)
        ty = y1 + 1.12 + (r0 - .16 - r) * .29 if r > .95 else y1 + 1.8
        if fallen: z.tube([(x, ty, q), (x + .02, y + .9, q), (x + .1, y + .62, q + .05), (x + .06, y + .48, q)], .0025, 'mat_steel', 3, w=.1); continue
        z.tube([(x, ty, q), (x, y + .01, q)], .0022, 'mat_steel', 3, w=.1, caps=False); bird(z, (x, y, q), -math.degrees(a) + 0 + R.uniform(-9, 9), 18 + R.uniform(-6, 6), -12, R.uniform(.95, 1.2), 'mat_brass' if i % 3 else 'mat_enamel_brown')
    for x, q, yw, b in ((cx - .9, cz + .8, 30, 160), (cx + 1.15, cz - .4, 200, 20), (cx + 3.1, cz + 1.9, 100, 172)): bird(z, (x, .05, q), yw, b, 4, 1.1)
    # ---- water wall trough, frame, letters
    with z.at(z.on('s', cx)):
        z.box(-2.95, 3.44, 0, 2.95, 3.72, .34, 'mat_brass', b=.02); z.box(-2.9, 3.5, .34, 2.9, 3.52, .37, 'mat_brass', b=.003, w=.4)
        for s in (-1, 1): z.box(s * 3.08 - .19, 0, 0, s * 3.08 + .19, 3.86, .3, 'mat_glaze_oxblood', b=.015); z.box(s * 3.08 - .21, 3.86, 0, s * 3.08 + .21, 3.95, .33, 'mat_brass', b=.012); z.box(s * 3.08 - .21, 0, 0, s * 3.08 + .21, .2, .34, 'mat_travertine', b=.012)
        z.box(-2.9, 0, 0, 2.9, .3, .42, 'mat_travertine', b=.02); z.box(-2.76, .3, .1, 2.76, .302, .34, 'mat_lime', b=0, skip='-y')
        line(z, 'MAKE A WISH', .2, 4.02, 'mat_brass', 0, 'serif', d=.02) if False else None
    for s in (-1, 1): z.col(cx + s * 3.08 - .21, 0, Z1 - .34, cx + s * 3.08 + .21, 4, Z1)
    z.col(cx - 2.9, 0, Z1 - .42, cx + 2.9, .3, Z1)
    leaves(z, 60, lambda r: (cx + r.uniform(-2.7, 2.7), Z1 - r.uniform(.12, .32)), .303, 41); leaves(z, 170, lambda r: (cx + r.gauss(.2, .75), cz + r.gauss(.2, .75)), .004, 42)
    for i in range(110):      # wishes that nobody collected
        a, r = R.uniform(0, 6.28), 1.9 * math.sqrt(R.random()); x, q = cx + r * math.cos(a), cz + r * math.sin(a); z.extrude(circle(0, 0, .0, 3), 0, .001, 'mat_brass') if False else None
        with z.at(T(x, .003, q), RX(-90)): z.flat(circle(0, 0, R.uniform(.009, .0125), 7), '+z', .002 * R.random(), ('mat_brass', 'mat_steel', 'mat_rust')[i % 3], w=.1)
    # ---- posters of 2019 in their cases
    with z.at(z.on('w', 7.0)): lightbox(z, 0, .95, .92, 1.38, 6)
    with z.at(z.on('w', 11.2)): lightbox(z, 0, .95, .92, 1.38, 2)
    with z.at(z.on('e', 7.2)): lightbox(z, 0, .95, .92, 1.38, 5)
    with z.at(z.on('e', 11.6)): lightbox(z, 0, .95, .92, 1.38, 0)
    # ---- the tree
    tx, tz = 59.35, 8.95
    with z.at(T(tx, 0, tz)):
        z.lathe([(.72, 0), (.72, .06), (.68, .08), (.68, .38), (.74, .4), (.78, .43), (.76, .47), (.56, .47), (.54, .45), (.54, .36)], 'mat_travertine', 32, crease=35); z.lathe([(.682, .12), (.69, .13), (.69, .32), (.682, .33)], 'mat_glaze_oxblood', 32, crease=60, w=.7); z.flat(circle(0, 0, .55, 24), '+y', .37, 'mat_soil')
    z.col(tx - .74, 0, tz - .74, tx + .74, .47, tz + .74, 'cyl'); tree(z, tx, tz, .37, 3.75, 12, z.reg.buffer(-.12)); leaves(z, 55, lambda r: (tx + r.gauss(0, .2), tz + r.gauss(0, .2)), .374, 51); leaves(z, 150, lambda r: (tx + r.gauss(-.2, .8), tz + r.gauss(0, .85)), .003, 52)
    for x, q in ((51.6, 4.2), (57.6, 4.2)): z.column(x, q, .3, tile_='mat_glaze_bottle', line='mat_glaze_oxblood', glow=False, seg=28)
    for x, y, q in fittings('ew_court'): pendant(z, x, q, y, z.top if math.dist((x, q), (cx, cz)) > r0 else z.top + 1.05, 240)
    z.services(avoid=[hole.buffer(.3)], step=4.2, air=8, smoke=12, talk=14); safety(z)
# =================================================================== three units nobody enters: only what a torch finds through a grille is there
def _dark(z, floor='mat_concrete_floor', wall='mat_wall_grime'): z.floor(floor); z.walls([(0, z.h, wall)], casing='mat_metalpaint_grey', skip='n'); z.ceil('mat_ceil_concrete')
@zone
def ew_vacant(z): _dark(z)
@zone
def ew_bank(z): _dark(z)
@zone
def ew_keys(z):
    """behind the grille: a bar of four stools, and the wall of keys. Nobody ever cut one he could not have kept"""
    X0, Z0, X1, Z1 = z.i; back = 6.9; r = sbox(X0, Z0, X1, back); z.partition(r, [(blob(43.4, 5.0, .7, 4), 'mat_damp')], 'mat_checker', '+y', 0); z.flat(r, '-y', 3.2, 'mat_ceil_white')
    for x, pl in ((X0, '+x'), (X1, '-x')): z.flat(sbox(Z0, 0, back, 3.2), pl, x, 'mat_wall_oxblood')
    z.flat(sbox(X0, 0, X1, 3.2), '-z', back, 'mat_wall_smoke'); z.flat(sbox(X0, 0, X1, 3.2).difference(sbox(41.5, -1, 44.5, 2.6)).difference(sbox(39.7, .95, 41.15, 2.55)), '+z', Z0, 'mat_wall_smoke', w=.4)
    for x, pl in ((41.5, '+x'), (44.5, '-x')): z.flat(sbox(3.88, 0, Z0, 2.6), pl, x, 'mat_metalpaint_grey', w=.6)
    z.flat(sbox(41.5, 3.88, 44.5, Z0), '-y', 2.6, 'mat_metalpaint_grey', w=.4); z.flat(sbox(41.5, 3.88, 44.5, Z0), '+y', 0., 'mat_travertine', w=.6)
    with z.at(T(43, 0, back - .01), RY(180)):
        z.box(-2.3, .95, 0, 2.3, 2.95, .025, SMOKED, b=.008); 
        with z.at(T(0, 0, .024)): keywall(z, -2.2, 2.2, 1.05, 2.8, 3, .085, .11)
    z.box(41.2, 0, 5.75, 45.6, .92, 6.15, 'mat_wood_walnut', b=.01); z.box(41.1, .92, 5.65, 45.7, .97, 6.25, 'mat_brass', b=.012)
    for x in (42.0, 43.0, 44.1): z.cyl(x, 0, 5.15, .19, .02, 'mat_steel', 18); z.tube([(x, .02, 5.15), (x, .68, 5.15)], .022, 'mat_chrome', 10); z.lathe([(.001, .78), (.15, .77), (.175, .75), (.175, .7), (.15, .68), (.02, .68)], 'mat_vinyl_oxblood' if 'mat_vinyl_oxblood' in mats.M else 'mat_enamel_oxblood', 20) if False else z.cyl(x, .68, 5.15, .175, .08, 'mat_enamel_oxblood', 20, b=.02)
    z.box(44.6, .97, 5.8, 45.05, 1.27, 6.1, 'mat_metalpaint_bottle', b=.02); z.cyl(44.75, 1.27, 5.95, .05, .06, 'mat_steel', 12); z.box(42.0, .97, 5.85, 42.34, 1.02, 6.08, 'mat_rubber', b=.006)
    z.reg = sbox(41.6, 4.13, 44.4, 5.0)      # nobody stands in here: tests look from the grille
# =================================================================== Shear Delight: somebody lives here and is tidy
TORN = affinity.translate(unary_union([Polygon([(-.05, -.07), (.03, -.08), (.09, -.01), (.05, .07), (-.02, .09), (-.075, .03)]), Polygon([(-.02, -.06), (.02, -.3), (.05, -.05)])]), 35.15, 1.52)
def mirror_arch(z, w=1.04, y0=.82, h=1.62, bulbs=True, lit=True):
    """dressing mirror of 1992: an arch of brass and nineteen bulbs"""
    r = w / 2; A_ = Polygon([(-r, y0), (r, y0)] + [(r * math.cos(t), y0 + h - r + r * math.sin(t)) for t in np.linspace(0, math.pi, 21)]); o = A_.buffer(.14); z.extrude(o.difference(A_), 0, .06, 'mat_enamel_cream', bevel=.012, wside=.5); z.extrude(A_.buffer(.012).difference(A_.buffer(-.012)), .0, .066, 'mat_brass', bevel=.004, wside=.3); z.flat(A_, '+z', .012, 'mat_chrome')
    if bulbs:
        for i in range(19):
            t = i / 18; k = t * (2 * (h - r - .08) + math.pi * r); v = h - r - .08; x, y = (-r, y0 + .08 + k) if k < v else (r, y0 + .08 + (2 * v + math.pi * r - k)) if k > v + math.pi * r else (-r * math.cos((k - v) / r), y0 + h - r + r * math.sin((k - v) / r)); q = 1 + .07 / math.hypot(x, max(y - (y0 + h - r), 0)) if y > y0 + h - r else 1; x, y = (x * q, y0 + h - r + (y - y0 - h + r) * q) if q > 1 else (x + math.copysign(.07, x), y)
            z.lathe([(.022, 0), (.022, .012)], 'mat_brass', 10) if False else None; z.sphere(x, y, .082, .026, 'emi_bulb' if lit and i % 6 != 4 else 'mat_plastic_white', 10, 6, w=.15); z.extrude(circle(x, y, .02, 10), .06, .066, 'mat_brass', wface=.2)
@zone
def ew_salon(z):
    X0, Z0, X1, Z1 = z.i; R = random.Random(2); y = z.y
    # ---- floor: a chequer of cream and oxblood, bright where he walks: door, chair, stove, bed
    ways = [LineString(p).buffer(w, join_style=1) for p, w in (([(37, -4), (37.2, -7.5), (36.4, -11), (33.2, -13.2)], .75), ([(37.1, -7.5), (41, -9.6), (41.4, -12.6)], .6), ([(37, -11), (39, -13), (39, -16)], .6))]
    W_ = unary_union(ways + [sbox(31.12, -15.88, 34.6, -11.2)]); F = [(W_.buffer(.55), 'mat_checker_bw'), (sbox(31.12, -7.0 - 2.9, 34.75, -5.9), 'mat_vct_stone'), (sbox(35.0, -13.4, 38.2, -11.75), 'mat_tile_small' if 'mat_tile_small' in mats.M else 'mat_vct_olive')]
    z.floor('mat_checker_dust', F)
    D = 'mat_glaze_oxblood'
    def side(sd): return 'mat_wall_powder', [(sbox(-99, 0, 99, .98), D), (sbox(-99, .98, 99, 1.08), 'mat_glaze_bone'), (sbox(-99, 2.62, 99, 4.4), 'mat_wall_bone')] + ([(sbox(31, 0, 35.4, 2.62), 'mat_wall_bone')] if sd == 'n' else []) + ([(sbox(-10.95, 1.08, -5.0, 2.62), 'mat_wall_smoke')] if sd == 'e' else [])
    shell(z, side, 'mat_brass'); z.skirting('mat_terrazzo_charcoal', .12, .02); z.rail('mat_brass', 2.62, [(0, 0), (.03, .008), (.03, .035), (0, .05)], 2.62)
    # ---- ceiling: a ring of plaster at 3.3 with the sinks of light the plan asks for, a raised field in the middle
    d = 3.0; inn = sbox(X0 + 3.1, Z0 + 3.2, X1 - 3.1, Z1 - 3.4); ys = 3.3; ring = z.reg.difference(inn); S = damp(32.6, -10.6, .9, 61) + damp(41.7, -5.2, .6, 63)
    z.partition(ring, S, 'mat_ceil_white', '-y', ys); a, b, c, e = inn.bounds
    for p, q, pl, k in ((a, c, '+z', b), (a, c, '-z', e)): z.flat(sbox(p, ys, q, z.top), pl, k, 'mat_wall_oxblood')
    for p, q, pl, k in ((b, e, '+x', a), (b, e, '-x', c)): z.flat(sbox(p, ys, q, z.top), pl, k, 'mat_wall_oxblood')
    for p in ((a - .03, b - .03, c + .03, b + .03), (a - .03, e - .03, c + .03, e + .03), (a - .03, b, a + .03, e), (c - .03, b, c + .03, e)): z.box(p[0], ys - .03, p[1], p[2], ys + .05, p[3], 'mat_brass', b=.01, w=.5)
    z.partition(inn, [(inn.buffer(-.35, join_style=2), 'mat_wall_powder'), (inn.buffer(-.39, join_style=2), 'mat_ceil_white')], 'mat_ceil_white', '-y', z.top)
    for x, _, q in fittings('ew_salon'):
        if inn.contains(Point(x, q)): continue
        z.down(x, q, ys, 130, WARM, .1, 'mat_brass', 88)
    # the lustre in the middle: three tiers of dead dressing-room bulbs on brass hoops
    with z.at(T((a + c) / 2, 0, (b + e) / 2)):
        z.tube([(0, 3.05, 0), (0, z.top, 0)], .014, 'mat_brass', 8); z.lathe([(.07, z.top - .05), (.09, z.top - .01), (.09, z.top)], 'mat_brass', 18)
        for r, h in ((.78, 3.12), (.52, 3.34), (.28, 3.54)):
            z.tube([(r * math.cos(t), h, r * math.sin(t)) for t in np.linspace(0, 2 * math.pi, 40, endpoint=False)], .016, 'mat_brass', 7, closed=True, w=.4); n = int(r * 24)
            for k in range(n): t = 2 * math.pi * k / n; z.sphere(r * math.cos(t), h - .045, r * math.sin(t), .03, 'emi_bulb' if (k * 7 + n) % 5 else 'mat_plastic_white', 9, 6, w=.12)
            for k in range(3): t = 2 * math.pi * k / 3; z.tube([(r * math.cos(t), h, r * math.sin(t)), (0, h + .26, 0)], .006, 'mat_brass', 5, w=.3)
        z.light('point', (0, 3.02, 0), WARM, 130, 'main', (.55,), fixture=True)
    # ---- mirrors on the east wall behind the three stations
    for v in (-6.6, -10.0, -12.0):
        with z.at(z.on('e', v)): mirror_arch(z, .98 if v == -12.0 else 1.04, .86, 1.62, True, v != -12.0)
    # ---- over the dryers: the sign of the shop in brass, two and a half metres of scissors
    with z.at(z.on('w', -8.0), T(0, 2.02, .02), RZ(-7)):
        for s in (-1, 1):
            with z.at(SC(1.0)): 
                g = unary_union([Polygon([(-.02, .045 * s), (.5, .13 * s), (1.32, .235 * s), (1.36, .225 * s), (.5, .035 * s), (-.02, -.045 * s)]), LineString([(0, 0), (-.42, -.09 * s), (-.62, -.17 * s)]).buffer(.036), ellipse(-.86, -.235 * s, .25, .145, 30).difference(ellipse(-.86, -.235 * s, .19, .09, 26))]); z.extrude(g, .0 if s > 0 else .022, .022 if s > 0 else .044, 'mat_brass', bevel=.006, wside=.5)
        z.extrude(circle(0, 0, .042, 16), .04, .06, 'mat_steel', bevel=.006); [z.tube([(x, q, -.02), (x, q, .01)], .012, 'mat_steel', 6, w=.2) for x, q in ((.9, .1), (.9, -.1), (-.7, .16), (-.7, -.16))]
    with z.at(z.on('n', 37.3)): [ghost(z, w, h, q, x, 'mat_wall_bone') for x, q, w, h in ((-.1, 1.5, .5, .7), (-.9, 1.42, .42, .6))]
    with z.at(z.on('n', 34.55)): lightbox(z, 0, 1.2, .7, 1.05, 6) if False else None
    with z.at(z.on('w', -5.0)): pic(z, -.0, 1.3, .62, .93, 6, 'mat_brass')
    # ---- what makes it a home: a line with a sheet round the bed, hooks with one coat hanger each
    yc = 2.28; z.tube([(31.14, yc, -13.05), (34.5, yc, -13.05), (34.68, yc, -13.2), (34.68, yc, Z0)], .012, 'mat_steel', 8, w=.5)
    for p in ((34.6, -13.1),): z.tube([(p[0], yc, p[1]), (p[0], ys, p[1])], .006, 'mat_steel', 5, w=.3)
    with z.at(T(0, 0, -13.05)): z.curtain(31.2, 32.2, .06, yc, 'mat_sheers', 9, .045, 0, two=True)
    with z.at(T(34.68, 0, 0), RY(90)): z.curtain(13.5, 14.35, .06, yc, 'mat_sheers', 8, .045, 0, two=True)
    with z.at(z.on('n', 34.2)): z.box(-.5, 1.7, 0, .3, 1.8, .02, SMOKED, b=.004); [z.tube([(x, 1.76, .02), (x, 1.75, .07), (x, 1.79, .085)], .006, 'mat_brass', 6, w=.3) for x in (-.4, -.2, 0., .2)]
    with z.at(z.on('w', -12.2)): z.box(-.62, 1.42, 0, .62, 1.445, .2, SMOKED, b=.004); [z.box(x - .012, 1.3, 0, x + .012, 1.42, .16, 'mat_brass', b=.003, w=.4) for x in (-.5, .5)]; [z.lathe([(.0, .0)], 'mat_brass') if False else z.cyl(x, 1.445, .1, r, h, m, 12, b=.006, w=.4) for x, r, h, m in ((-.45, .05, .13, 'mat_enamel_cream'), (-.3, .05, .13, 'mat_enamel_cream'), (-.12, .045, .1, 'mat_enamel_bottle'), (.12, .05, .15, 'mat_enamel_cream'), (.34, .04, .09, 'mat_enamel_oxblood'))]
    # ---- backwash wall: a tiled splash with a shelf of bottles in one row, labels to the front
    with z.at(z.on('n', 36.55)):
        z.box(-1.35, 1.1, 0, 1.4, 1.125, .16, 'mat_brass', b=.004) if False else None
    # ---- the nook where colours were mixed: two thin walls, a curtain of beads
    t = .06; Wm = 'mat_wall_powder'
    def nook(x0, z0, x1, z1): z.box(x0, 0, z0, x1, 2.4, z1, Wm, b=.004, skip='-y'); z.box(x0 - .012, 0, z0 - .012, x1 + .012, .12, z1 + .012, 'mat_terrazzo_charcoal', b=.003, skip='-y'); z.box(x0 - .01, 2.4, z0 - .01, x1 + .01, 2.44, z1 + .01, 'mat_brass', b=.005)
    nook(40.2 - t, Z0, 40.2 + t, -13.4 + t); nook(40.2 + t, -13.4 - t, 40.8, -13.4 + t); nook(41.8, -13.4 - t, X1, -13.4 + t)
    z.tube([(40.8, 2.2, -13.4), (41.8, 2.2, -13.4)], .013, 'mat_brass', 8, w=.4)
    for i in range(27):
        x = 40.84 + i * .0355; k = (x - 41.3) * (.0 if i % 4 else .05); L0 = .1 + .06 * R.random() if i not in (11, 12) else .9; P = [(x + k * u + .004 * math.sin(i + u * 9), 2.19 - (2.19 - L0) * u, -13.4 + .012 * math.sin(i * 2.1 + u * 4)) for u in np.linspace(0, 1, 5)]; z.tube(P, .0062, ('mat_wood_walnut', 'mat_enamel_oxblood', 'mat_brass', 'mat_wood_walnut')[i % 4], 5, w=.25)
        for u in (.2, .45, .7, .95): p = P[0]; q = [np.interp(u, np.linspace(0, 1, 5), [w[j] for w in P]) for j in range(3)]; z.sphere(*q, .0125, 'mat_enamel_oxblood' if (i + int(u * 10)) % 2 else 'mat_brass', 7, 4, w=.12)
    with z.at(z.on('n', 41.6)):
        z.box(-1.3, .84, 0, .0, .88, .5, 'mat_enamel_stone', b=.006); [z.box(a_, 0, .02, a_ + .03, .84, .48, 'mat_enamel_stone', b=.003, w=.5) for a_ in (-1.3, -.66, -.03)]; z.box(-1.0, .88, .1, -.55, .885, .42, 'mat_steel', b=0); z.flat(sbox(-.97, -.39, -.58, -.13), '+y', .8856, 'mat_darkmetal', w=.4); z.tube([(-.78, .88, .06), (-.78, 1.1, .06), (-.78, 1.14, .1), (-.78, 1.1, .17)], .011, 'mat_chrome', 8)
        for j in range(4): 
            z.box(-1.3, 1.3 + j * .27, 0, .0, 1.318 + j * .27, .12, 'mat_enamel_cream', b=.003, w=.5)
            for i in range(22):
                if R.random() < .16: continue
                x = -1.25 + i * .056; z.box(x, 1.318 + j * .27, .03, x + .04, 1.318 + j * .27 + .15, .075, ('mat_enamel_cream', 'mat_enamel_oxblood', 'mat_enamel_brown', 'mat_enamel_ochre', 'mat_enamel_smoke')[(i // 4 + j) % 5], b=.003, w=.25)
    # ---- paper on the windows: the left one has let go in one place at the height of an eye
    papered(z, 'ew_paper_salon_l', 32.03, 35.57, .4, 2.84, -4.05, hole=TORN); papered(z, 'ew_paper_salon_r', 38.43, 42.17, .4, 2.84, -4.05)
    # window seats behind the paper
    # ---- the cable comes in under the door and ends in a tidy coil at the table
    cord(z, [(36.45, .008, -4.2), (36.5, .008, -5.4), (36.2, .008, -7.5), (36.05, .008, -9.2), (36.3, .008, -10.2), (36.55, .008, -10.55)], .008); z.tube([(36.5 + (.13 + .012 * (k // 14)) * math.cos(k * .45), .009 + .0009 * k, -10.95 + (.13 + .012 * (k // 14)) * math.sin(k * .45)) for k in range(56)], .007, 'mat_metalpaint_ochre', 5, w=.2)
    with z.at(z.on('e', -13.1)): outlet(z, 0, 1.2); 
    with z.at(z.on('n', 38.2)): switch(z, 0)
    z.services(ys, avoid=[inn.buffer(.2)] + [Point(x, q).buffer(.25) for x, _, q in fittings('ew_salon')], step=3.9, air=6, smoke=10, talk=12); safety(z, ys)
# =================================================================== Say Cheese
@zone
def ew_portrait(z):
    X0, Z0, X1, Z1 = z.i; R = random.Random(4); zs = -9.0      # front: counter and samples. behind the arch: the studio
    marks = [(49.4 + .52 * (i % 4 - 1.5) + (.0 if i < 4 else .0), -11.35 - .62 * (i // 4)) for i in range(8)]
    F = [(sbox(X0, Z0, X1, zs), 'mat_planks_studio'), (sbox(47.35, -14.6, 51.45, -10.4).buffer(.0), 'mat_wall_smoke' if False else 'mat_rubber'), (sbox(46.9, -8.4, 49.1, -4.3), 'mat_carpet_oxblood' if 'mat_carpet_oxblood' in mats.M else 'mat_carpet_taupe')]
    for i, (x, q) in enumerate(marks):      # eight pairs of feet in white tape, numbered. The eighth is newer
        m = 'mat_paper' if i == 7 else 'mat_tape'
        for s in (-1, 1): F.append((unary_union([ellipse(x + s * .075, q - .03, .042, .07, 16), ellipse(x + s * .07, q + .075, .032, .042, 12)]), m))
        F.append((affinity.scale(font.text(str(i + 1), .1, .2)[0], 1, -1, origin=(0, 0)).buffer(0), m)) if False else None
    z.floor('mat_vct_stone', F)
    for i, (x, q) in enumerate(marks):
        with z.at(T(x, .0015, q + .2), RX(-90)): t, w = font.text(str(i + 1), .085, .22); z.flat(t, '+z', 0, 'mat_paper' if i == 7 else 'mat_tape', w=.4)
    def side(sd):
        k = (lambda a, b: sbox(a, 0, b, 4.4))
        base = [(sbox(-99, 0, 99, .95), 'mat_wood_walnut' if False else 'mat_glaze_bottle'), (sbox(-99, .95, 99, 1.03), 'mat_glaze_bone')]
        dark = [(k(-17, zs), 'mat_wall_smoke'), (sbox(-17, 0, zs, .3), 'mat_ceil_black')] if sd in 'we' else [(k(40, 60), 'mat_wall_smoke'), (sbox(40, 0, 60, .3), 'mat_ceil_black')] if sd == 'n' else []
        return 'mat_wall_olive', base + dark
    shell(z, side, 'mat_brass'); z.skirting('mat_wood_black', .12, .018)
    z.partition(z.reg.intersection(sbox(X0, zs, X1, Z1)), damp(51.3, -6.2, .7, 71), 'mat_ceil_white', '-y', 3.5); z.flat(z.reg.intersection(sbox(X0, Z0, X1, zs)), '-y', z.top, 'mat_ceil_black')
    # ---- the proscenium between shop and studio: walnut, and a velvet curtain somebody drew aside and tied
    z.flat(sbox(X0, 3.5, X1, z.top), '-z', zs, 'mat_ceil_black') if False else z.flat(sbox(X0, 3.1, X1, z.top), '-z', zs - .06, 'mat_ceil_black')
    z.box(X0, 3.0, zs - .06, X1, 3.52, zs + .06, 'mat_wood_walnut', b=.012, skip='-x+x'); z.box(X0, 2.97, zs - .08, X1, 3.03, zs + .08, 'mat_brass', b=.01, skip='-x+x')
    for x0, x1 in ((X0, 43.62), (52.38, X1)): z.box(x0, 0, zs - .08, x1, 3.0, zs + .08, 'mat_wood_walnut', b=.012); z.box(x0, 0, zs - .1, x1, .2, zs + .1, 'mat_wood_black', b=.01); z.col(x0, 0, zs - .08, x1, 3, zs + .08)
    z.tube([(43.6, 2.9, zs - .12), (52.4, 2.9, zs - .12)], .018, 'mat_brass', 9, w=.5)
    with z.at(T(0, 0, zs - .12)): z.curtain(43.7, 44.7, .05, 2.9, 'mat_velvet_oxblood', 9, .055, 0, two=True); z.curtain(51.1, 52.3, .05, 2.9, 'mat_velvet_oxblood', 11, .055, 0, two=True)
    with z.at(T(48, 3.14, zs + .062)): line(z, 'LOOK AT ME', .2, 0, 'mat_brass', 0, 'serif', d=.004)
    # ---- grid of pipe over the studio, clamps, two dead heads
    for q in (-14.6, -12.4, -10.2): z.tube([(X0, 3.75, q), (X1, 3.75, q)], .024, 'mat_metalpaint_black', 8, w=.5)
    for x in (44.6, 48, 51.4): z.tube([(x, 3.8, Z0), (x, 3.8, zs - .1)], .024, 'mat_metalpaint_black', 8, w=.5); [z.tube([(x, 3.8, q), (x, z.top, q)], .008, 'mat_steel', 5, w=.3) for q in (-14.6, -10.2)]
    for x, _, q in fittings('ew_portrait'):
        if q < zs:
            z.tube([(x, 3.75 if q < zs else 3.5, q), (x, 3.52, q)], .014, 'mat_metalpaint_black', 6, w=.4)
            with z.at(T(x, 3.42, q), RX(16)): z.lathe([(.03, .16), (.08, .14), (.09, .1), (.09, -.08), (.105, -.1), (.098, -.1), (.082, -.075)][::-1], 'mat_metalpaint_black', 18, crease=40, w=.6); z.flat(circle(0, 0, .082, 18), '-y', -.07, 'emi_bulb', w=.1); [z.quad((k * .1, -.1, -.08), (k * .1, -.1, .08), (k * .17, -.22, .09), (k * .17, -.22, -.09), 'mat_metalpaint_black', two=True, w=.3) for k in (-1, 1)]
            z.light('spot', (x, 3.32, q), WARM, 160, 'main', (.07,), (0, -1, .25), angle=70, blend=.7, fixture=True)
        else: z.down(x, q, 3.5, 100, WARM, .1, 'mat_brass', 84)
    # ---- the big thing: nine sample portraits hung on wire in the street half, bleached until only the eyes were left
    for x, q, h, yw, i in ((44.75, -5.0, 1.0, 180, 4), (45.95, -5.05, .92, 180, 5), (50.1, -5.0, .98, 180, 5), (51.4, -5.05, 1.05, 180, 4)):
        with z.at(T(x, h, q), RY(yw)):
            for f in (0, 180):
                with z.at(RY(f), T(0, 0, .008)): pic(z, 0, 0, .98, 1.47, i, None)
            z.box(-.51, -.02, -.01, .51, 0, .01, 'mat_brass', b=.002, w=.4); z.box(-.51, 1.47, -.01, .51, 1.49, .01, 'mat_brass', b=.002, w=.4); [z.tube([(k, 1.48, 0), (k, 3.5 - h, 0)], .002, 'mat_steel', 3, w=.1) for k in (-.4, .4)]
    # and one of them on the back wall, two metres high, eyes at the height of eyes
    with z.at(z.on('e', -7.1)):
        for i in range(3):
            for j in range(2): (ghost if (i, j) != (2, 0) else lambda *a: None)(z, .34, .46, 1.3 + j * .62, -1.35 + i * .52 - (.6 if False else 0), 'mat_wall_bone')
    # rolls of painted sky on brackets along the east wall
    for k, (yy, m) in enumerate(((2.2, 'mat_cloth_cream'), (1.9, 'mat_cloth_grey'), (1.6, 'mat_velvet_teal'), (1.3, 'mat_wall_dusk' if 'mat_wall_dusk' in mats.M else 'mat_cloth_grey'))): z.tube([(X1 - .16, yy, -15.6 + k * .06), (X1 - .16, yy, -13.75 + k * .1)], .062, m, 14, w=.6); z.tube([(X1 - .16, yy, -15.75), (X1 - .16, yy, -13.5)], .022, 'mat_cardboard', 8, w=.3)
    for q in (-15.3, -14.0): z.box(X1 - .05, 1.2, q - .02, X1, 2.3, q + .02, 'mat_steel', b=.003, w=.4); [z.box(X1 - .24, yy - .085, q - .015, X1 - .02, yy - .065, q + .015, 'mat_steel', b=.002, w=.3) for yy in (2.2, 1.9, 1.6, 1.3)]
    with z.at(z.on('w', -14.4)): line(z, 'CHIN DOWN', .13, 2.0, BONE, 0); line(z, 'EYES HERE', .13, 1.78, BONE, 0); z.flat(circle(0, 1.6, .03, 16), '+z', .004, 'mat_enamel_oxblood')
    for x0, x1, nm in ((43.83, 46.57, 'l'), (49.43, 52.17, 'r')): papered(z, 'ew_paper_portrait_' + nm, x0, x1, .4, .98, -4.05, kinds=('mat_kraft_dark', 'mat_kraft'))
    with z.at(z.on('n', 47.2)): switch(z, 0); outlet(z, .4)
    z.trunking([(X0 + .02, .4, -15.5), (X0 + .02, .4, -9.3)], .05, .04, 'mat_metalpaint_black')
    leaves(z, 25, lambda r: (r.uniform(47.3, 49), -4.3 - abs(r.gauss(0, .5))), .003, 5)
    z.services(3.5, reg=z.reg.intersection(sbox(X0, zs + .2, X1, Z1)), avoid=[Point(x, q).buffer(.25) for x, _, q in fittings('ew_portrait')], step=3.4, air=4.5, smoke=8, talk=12); safety(z, 3.5)
# =================================================================== Paws and Claws
@zone
def ew_pets(z):
    X0, Z0, X1, Z1 = z.i; R = random.Random(6)
    paw = lambda x, q, a, s=1.: affinity.rotate(unary_union([ellipse(x, q + .035 * s, .06 * s, .048 * s, 14)] + [ellipse(x + .072 * s * math.cos(t), q - .072 * s * math.sin(t) + .02 * s, .02 * s, .029 * s, 9) for t in (.45, 1.2, 1.94, 2.7)]), a, origin=(x, q))
    F = [(sbox(X0, Z0, X1, Z1).difference(sbox(X0, Z0, X1, Z1).buffer(-.35, join_style=2)), 'mat_vct_olive'), (sbox(62.2, -16, 65, -10.9), 'mat_tile_drain' if 'mat_tile_drain' in mats.M else 'mat_vct_olive')]
    P = [(59.0 + .12 * (-1) ** i, -4.6 - i * .42) for i in range(9)] + [(59.3 + .36 * i, -8.35 + .13 * (-1) ** i - .1 * i) for i in range(6)]
    for i, (x, q) in enumerate(P): F.append((paw(x, q, 0 if i < 9 else -78, 1.35), 'mat_wall_oxblood'))
    F += [(p, m) for p, m in tide(56.2, -14.9, .9, 81)[1]]
    z.floor('mat_vct_stone', F)
    def side(sd): return 'mat_wall_bone', [(sbox(-99, 0, 99, 1.3), 'mat_glaze_honey'), (sbox(-99, 1.3, 99, 1.4), 'mat_glaze_oxblood'), (sbox(-99, 3.0, 99, 4.4), 'mat_wall_ochre')]
    shell(z, side, 'mat_brass'); z.skirting('mat_terrazzo_charcoal', .14, .02)
    lost = sbox(56.4, -15.6, 57.6, -14.4); z.ceil('mat_ceil_tile', [lost], shapes=z.stains(7) + [(circle(55.7, -15.0, .5, 24), 'mat_ceil_stain')])
    # two tiles came down in the wet corner: slab, hanger, a pipe with its patch
    z.flat(lost.buffer(.35, join_style=2), '-y', z.top + .5, 'mat_ceil_concrete'); a, b, c, e = lost.bounds
    for p, q, pl, k in ((a, c, '+z', b), (a, c, '-z', e)): z.flat(sbox(p, z.top, q, z.top + .5), pl, k, 'mat_ceil_black', w=.4)
    for p, q, pl, k in ((b, e, '+x', a), (b, e, '-x', c)): z.flat(sbox(p, z.top, q, z.top + .5), pl, k, 'mat_ceil_black', w=.4)
    z.tube([(a, z.top + .22, -15.1), (c, z.top + .22, -15.1)], .045, 'mat_rust', 9, w=.5); z.tube([(57.0, z.top + .22, -15.1), (57.14, z.top + .22, -15.1)], .054, 'mat_cloth_cream', 9, w=.3); z.box(57.0 - .012, z.top - .005, b, 57.0 + .012, z.top + .03, e, 'mat_enamel_stone', b=.002, w=.3)
    for x, q, yw in ((56.6, -14.7, 20), (57.35, -14.95, -38), (57.2, -14.2, 71)):      # what fell broke once and was never moved
        with z.at(T(x, .0, q), RY(yw)): g = Polygon([(-.28, -.25), (.2, -.29), (.29, .02), (.06, .27), (-.21, .2)]); z.flat(g, '+y', .016, 'mat_ceil_tile'); z.sweep([(p[0], p[1]) for p in list(g.exterior.coords)[:-1]], 0, [(0, .016), (0, 0)], 'mat_paper', closed=True, w=.3)
    for x, _, q in fittings('ew_pets'): z.tube_lamp(x, q, 1.5, z.top, 130, 'x', .5, (x, q) in ((55.0, -14.0),), TUBE)
    # ---- the big thing: a wall of fifteen aquaria behind the till, every one with the line its water left
    t0, t1 = -9.35, -4.75; n = 5; w = (t1 - t0) / n; dp = .46
    with z.at(z.on('w', (t0 + t1) / 2)):
        W = (t1 - t0) / 2; z.box(-W, 0, 0, W, .52, dp + .02, 'mat_wood_walnut', b=.01); z.box(-W, 2.42, 0, W, 2.72, dp + .04, 'mat_wood_walnut', b=.012); t, _w = font.outline('COLD WATER   WARM WATER   SALT', .11, 'sansb', .06); z.flat(affinity.translate(t, 0, 2.51), '+z', dp + .041, 'mat_brass')
        for j, yy in enumerate((.52, 1.155, 1.79)):
            z.box(-W, yy, 0, W, yy + .035, dp, 'mat_wood_black', b=.004); 
            for i in range(n):
                xa, xb = -W + i * w + .03, -W + (i + 1) * w - .03; ya, yb = yy + .045, yy + .6; k = (i * 3 + j * 5) % 7; lv = (.62, .3, .78, .12, .5, .7, .22)[k]
                z.flat(sbox(xa, ya, xb, yb), '+z', .02, 'mat_wall_smoke' if k % 3 else 'mat_wall_bottle', w=.8); z.flat(Polygon([(xa, ya)] + [(xa + (xb - xa) * u, ya + .55 * lv + .012 * math.sin(u * 19 + i)) for u in np.linspace(0, 1, 9)] + [(xb, ya)]), '+z', .022, 'mat_wall_olive', w=.6); z.flat(LineString([(xa + (xb - xa) * u, ya + .55 * lv + .012 * math.sin(u * 19 + i)) for u in np.linspace(0, 1, 9)]).buffer(.009, cap_style=2).intersection(sbox(xa, ya, xb, yb)), '+z', .024, 'mat_lime', w=.4)
                for x, pl in ((xa, '+x'), (xb, '-x')): z.flat(sbox(-dp + .01, ya, -.02, yb), pl, x, 'mat_wall_smoke', w=.4)
                z.flat(sbox(xa, -dp + .02, xb, -.02), '+y', ya + .03, 'mat_dirt' if k % 2 else 'mat_lime', w=.5)
                for x in (xa, xb): z.box(x - .012, ya - .01, dp - .03, x + .012, yb, dp, 'mat_plastic_black', b=.002, w=.3)
                z.box(xa, yb - .04, .03, xb, yb, dp, 'mat_plastic_black', b=.004, w=.4); z.box(xa, ya - .01, dp - .015, xb, ya + .03, dp, 'mat_plastic_black', b=.002, w=.3)
                if k == 2: z.box(xa + .3, ya + .03, .15, xa + .5, ya + .16, .3, 'mat_wall_stone', b=.02, w=.3); z.box(xa + .36, ya + .16, .19, xa + .44, ya + .26, .27, 'mat_wall_stone', b=.01, w=.3)      # a castle
                if k == 5: z.tube([(xb - .06, yb + .02, .1), (xb - .06, ya + .1, .1)], .01, 'mat_lime', 6, w=.2)
                with z.at(T(xa + .12, yb + .012 - .05, dp + .001)): z.flat(sbox(-.07, 0, .07, .04), '+z', 0, 'mat_paper', w=.4)
    z.col(X0, 0, t0, X0 + dp + .04, 2.75, t1)
    # ---- three cages on chains by the window, doors open
    for x, q, h, r in ((61.0, -5.2, 2.0, .23), (62.3, -5.5, 2.3, .2), (63.4, -5.1, 1.92, .26)):
        with z.at(T(x, h, q)):
            z.lathe([(r + .015, 0), (r + .02, .03), (r, .04), (0.01, .035)], 'mat_brass', 20, crease=40); z.flat(circle(0, 0, r + .01, 18), '-y', 0, 'mat_brass', w=.4); H = r * 1.9
            for k in range(18):
                a = k * math.pi / 9; 
                if k in (3, 4) and h < 2.2: continue
                z.tube([(r * math.cos(a), .04, r * math.sin(a)), (r * math.cos(a), H, r * math.sin(a)), (r * .72 * math.cos(a), H + r * .55, r * .72 * math.sin(a)), (0, H + r * .8, 0)], .0028, 'mat_brass', 4, w=.15)
            for yy in (H * .5, H): z.tube([(r * math.cos(t), yy, r * math.sin(t)) for t in np.linspace(0, 2 * math.pi, 22, endpoint=False)], .004, 'mat_brass', 4, closed=True, w=.15)
            z.tube([(-r, H * .42, 0), (r, H * .42, 0)], .006, OAK, 5, w=.2); z.tube([(0, H + r * .8, 0), (0, z.top - h, 0)], .004, 'mat_steel', 4, w=.2)
    # ---- price rail over the runs, the drain, hooks with leads
    with z.at(z.on('e', -8.4)): plate(z, 'PLEASE DO NOT WAKE THEM', None, 2.0, 'mat_enamel_oxblood', 'mat_enamel_cream', .11); z.box(-1.6, 1.62, 0, 1.6, 1.7, .025, SMOKED, b=.004); [z.tube([(x, 1.65, .03), (x, 1.64, .06)] , .006, 'mat_brass', 5, w=.2) for x in np.arange(-1.4, 1.5, .28)]; [z.tube([(x + .012 * math.sin(k * 5), 1.64 - k * .1, .055 + .008 * (k % 2)) for k in range(7)] + [(x + .05, 1.0, .055), (x + .06, 1.3, .058)], .006, m, 5, w=.3) for x, m in ((-.84, 'mat_enamel_oxblood'), (-.28, 'mat_wood_walnut'), (.56, 'mat_enamel_bottle'))]
    with z.at(T(0, .002, 0)): z.box(62.95, -.002, -15.3, 63.1, .004, -11.4, 'mat_steel', b=.001); [z.box(62.96, .002, q, 63.09, .006, q + .02, 'mat_plastic_black', b=0, w=.2) for q in np.arange(-15.2, -11.45, .06)]
    with z.at(z.on('n', 62.4)): lightbox(z, 0, 1.55, .8, 1.2, 7)
    with z.at(z.on('n', 58.1)): z.camsign('n', 0) if False else None; line(z, 'THEY KNOW WHEN YOU ARE SAD', .13, 2.4, 'mat_wall_oxblood', 0, 'serif')
    papered(z, 'ew_paper_pets_l', 53.83, 57.57, .4, 2.84, -4.05, kinds=('mat_kraft_dark', 'mat_kraft'), low=1.75); papered(z, 'ew_paper_pets_r', 60.43, 64.17, .4, 2.84, -4.05, kinds=('mat_kraft', 'mat_kraft_dark'), low=2.2)
    leaves(z, 30, lambda r: (r.uniform(58.4, 59.9), -4.3 - abs(r.gauss(0, .6))), .003, 6); z.services(avoid=[lost.buffer(.3)] + [sbox(x - .85, q - .15, x + .85, q + .15) for x, _, q in fittings('ew_pets')], step=3.6, air=5.4, talk=9); safety(z)
# =================================================================== One Way Travel
LAND = dict(na=[(-168, 66), (-156, 71), (-125, 70), (-95, 72), (-82, 73), (-64, 60), (-56, 52), (-66, 44), (-76, 35), (-81, 25), (-84, 30), (-90, 29), (-97, 26), (-97, 19), (-91, 18), (-87, 21), (-88, 16), (-83, 9), (-78, 8), (-86, 13), (-95, 16), (-105, 20), (-112, 29), (-117, 33), (-124, 42), (-125, 49), (-135, 58), (-150, 60), (-165, 55)], hb=None, gr=[(-55, 60), (-42, 60), (-22, 70), (-18, 80), (-40, 83), (-68, 78), (-54, 69)],
    sa=[(-78, 8), (-62, 10), (-50, 1), (-35, -6), (-39, -15), (-48, -26), (-57, -36), (-65, -42), (-69, -52), (-74, -52), (-72, -36), (-70, -18), (-81, -5)], af=[(-6, 35), (10, 37), (20, 32), (32, 31), (43, 12), (51, 11), (41, -3), (40, -15), (33, -27), (20, -35), (13, -20), (9, -1), (8, 5), (-8, 5), (-17, 14), (-16, 24)],
    ea=[(-9, 37), (-9, 43), (-1, 45), (2, 51), (8, 54), (11, 57), (5, 60), (14, 67), (26, 71), (42, 67), (60, 69), (75, 73), (105, 78), (140, 73), (170, 69), (179, 66), (162, 59), (155, 51), (142, 58), (135, 45), (128, 38), (121, 31), (114, 22), (107, 12), (104, 2), (99, 9), (95, 17), (88, 22), (80, 13), (76, 9), (72, 21), (60, 25), (56, 25), (58, 20), (45, 13), (35, 29), (36, 36), (27, 37), (24, 38), (18, 40), (12, 38), (13, 44), (4, 43), (-1, 37)],
    au=[(114, -22), (122, -18), (131, -12), (137, -15), (142, -11), (146, -19), (153, -27), (150, -37), (140, -38), (131, -32), (116, -35)], uk=[(-5, 50), (1, 51), (-2, 56), (-5, 58), (-5, 54)], jp=[(131, 32), (140, 36), (142, 44), (139, 39)], md=[(44, -25), (50, -16), (47, -25)], id_=[(96, 5), (105, -6), (102, -3)], bo=[(110, 1), (117, 6), (116, -3)], ng=[(132, -2), (146, -7), (138, -8)], nz=[(167, -46), (175, -38), (174, -42)])
@zone
def ew_travel(z):
    X0, Z0, X1, Z1 = z.i; R = random.Random(9)
    fade = [(sbox(65.8 + i * 2.9, -6.6, 68.5 + i * 2.8, -4.12), 'mat_carpet_oat' if 'mat_carpet_oat' in mats.M else 'mat_carpet_taupe') for i in (0, 2)]
    W_ = LineString([(70, -4), (70, -7.9), (71.3, -8.5), (71.3, -13), (72, -16)]); F = [(affinity.translate(W_.buffer(r_, join_style=1), .04 * i_, 0), f'mat_carpet_track{i_}') for i_, r_ in enumerate((.72, .52, .3))] + [(blob(x_, -7.95, .42, k_, sx=1.2), 'mat_carpet_track1') for k_, x_ in enumerate((67.4, 70., 72.6))] + [(blob(66.9, -13.2, 1.15, 91), 'mat_carpet_track2'), (blob(66.9, -13.2, 1.08, 91), 'mat_carpet_char')]
    z.floor('mat_carpet_slate' if 'mat_carpet_slate' in mats.M else 'mat_carpet_grey', F)
    def side(sd): return 'mat_wall_tea', [(sbox(-99, 0, 99, 1.0), 'mat_wood_walnut'), (sbox(-99, 3.3, 99, 4.4), 'mat_wall_bottle')] + ([(sbox(65, 1.0, 71.35, 3.3), 'mat_wall_slate')] if sd == 'n' else []) + ([(g_.intersection(sbox(-99, 1.0, 99, 3.3)), m_) for g_, m_ in damp(-13.2, 3.1, .95, 5, sx=.8, sz=1.1)] if sd == 'w' else [])
    shell(z, side, 'mat_brass'); z.skirting('mat_wood_smoked', .12, .02); z.rail('mat_brass', 1.0, [(0, 0), (.022, .006), (.022, .03), (0, .04)], .95); z.rail(SMOKED, 3.3, [(0, 0), (.05, .01), (.05, .06), (0, .08)], 3.3)
    lost = sbox(66.0, -13.8, 67.2, -12.6); z.ceil('mat_ceil_tile', [lost], shapes=z.stains(8, 3)); a, b, c, e = lost.bounds; z.flat(lost.buffer(.3, join_style=2), '-y', z.top + .45, 'mat_ceil_concrete')
    for p, q, pl, k in ((a, c, '+z', b), (a, c, '-z', e)): z.flat(sbox(p, z.top, q, z.top + .45), pl, k, 'mat_ceil_black', w=.4)
    for p, q, pl, k in ((b, e, '+x', a), (b, e, '-x', c)): z.flat(sbox(p, z.top, q, z.top + .45), pl, k, 'mat_ceil_black', w=.4)
    z.box((a + c) / 2 - .012, z.top - .004, b, (a + c) / 2 + .012, z.top + .03, e, 'mat_enamel_stone', b=.002, w=.3); z.box(a, z.top - .004, (b + e) / 2 - .012, c, z.top + .03, (b + e) / 2 + .012, 'mat_enamel_stone', b=.002, w=.3)
    with z.at(T(66.62, z.top - .02, -13.18), RZ(-64)): z.box(.0, -.014, -.28, .56, 0, .28, 'mat_ceil_tile', b=0, w=.6)      # one tile hangs by its corner
    for x, q, yw in ((66.5, -13.5, 12), (67.0, -12.9, -50)):
        with z.at(T(x, 0, q), RY(yw)): g = Polygon([(-.29, -.22), (.1, -.29), (.28, -.05), (.12, .25), (-.25, .24)]); z.flat(g, '+y', .016, 'mat_ceil_tile'); z.sweep(list(g.exterior.coords)[:-1], 0, [(0, .016), (0, 0)], 'mat_paper', closed=True, w=.3)
    for i, (x, _, q) in enumerate(fittings('ew_travel')): z.troffer(x, q, 1.2, .6, z.top, 150, 'emi_panel_warm' if i != 0 else 'mat_plastic_white', WARM, 'mat_enamel_stone', True)
    # ---- the big thing: the world, five and a half metres of it. Every thread starts in the same place, none comes back
    W = 5.6; k = W / 360; kx, ky = k, k * 1.14; ox, oy = 68.32, 1.13
    with z.at(z.on('n', ox)):
        px = lambda lo, la: (lo * kx, .88 + la * ky); z.extrude(sbox(-W / 2 - .13, .03 + .98, W / 2 + .13, 3.27).difference(sbox(-W / 2 - .05, 1.09, W / 2 + .05, 3.19)), 0, .05, SMOKED, bevel=.01)
        Y = lambda la: 1.95 + la * ky * .98 - .16; q = lambda lo, la: (lo * kx, Y(la))
        for la in (-40, -20, 0, 20, 40, 60): z.flat(sbox(-W / 2 - .04, Y(la) - .002, W / 2 + .04, Y(la) + .002), '+z', .004, 'mat_brass', w=.15)
        for lo in range(-160, 170, 20): z.flat(sbox(lo * kx - .002, 1.1, lo * kx + .002, 3.18), '+z', .0042, 'mat_brass', w=.15)
        for n_, p in LAND.items():
            if p: g = Polygon([q(*v) for v in p]).buffer(0).buffer(.012, join_style=1).buffer(-.006); z.extrude(g.simplify(.002), .004, .028, 'mat_wood_map' if n_ not in ('gr',) else 'mat_enamel_cream', 'mat_wood_walnut', bevel=.004, wside=.4)
        h = q(-88, 41); T_ = [(-9, 39), (139, 35), (151, -33), (18, -34), (-43, -22), (31, 30), (77, 28), (-18, 65), (174, -41), (103, 1), (37, 55), (-70, -33), (-157, 21), (47, -20)]
        for i, v in enumerate(T_):
            e_ = q(*v); m_ = ((h[0] + e_[0]) / 2, (h[1] + e_[1]) / 2 - .05 - .03 * (i % 3)); z.tube([(*h, .06), (*m_, .065 + .004 * i), (*e_, .05)], .0022, 'mat_enamel_oxblood', 4, w=.15, caps=False); z.sphere(*e_, .052, .011, 'mat_brass', 8, 5, w=.1); z.tube([(*e_, .028), (*e_, .05)], .003, 'mat_steel', 4, w=.1)
        z.extrude(circle(*h, .034, 16), .028, .066, 'mat_enamel_oxblood', bevel=.006); 
        with z.at(T(h[0], h[1] + .06, .0285)): line(z, 'YOU ARE HERE', .042, 0, 'mat_metalpaint_black', d=.001)
        for i, (nm, hh, mm) in enumerate((('HERE', 10, 9), ('LISBON', 3, 9), ('CAIRO', 5, 40), ('TOKYO', 12, 9), ('AUCKLAND', 4, 21))):
            with z.at(T(-2.4 + i * 1.2, 3.78, 0)):
                z.extrude(circle(0, 0, .21, 30), 0, .045, 'mat_brass', bevel=.012, wside=.5); z.flat(circle(0, 0, .182, 28), '+z', .046, BONE, w=.6); [z.flat(affinity.rotate(sbox(-.004, .14, .004, .17), k_ * 30, origin=(0, 0)), '+z', .0465, 'mat_metalpaint_black', w=.15) for k_ in range(12)]
                for ln, wd, an in ((.1, .009, -(hh % 12 + mm / 60) * 30), (.15, .006, -mm * 6)): z.flat(affinity.rotate(sbox(-wd, -.02, wd, ln), an, origin=(0, 0)), '+z', .048, 'mat_metalpaint_black', w=.2)
                line(z, nm, .075, -.36, 'mat_brass', 0, d=.006)
    # ---- posters: everywhere, and always the same two words
    for i, v in enumerate((-5.3, -11.2, -14.9)):
        with z.at(z.on('w', v)): pic(z, 0, 1.18, 1.0, 1.5, i, 'mat_brass', curl=False) if v != -14.9 else pic(z, 0, 1.12, 1.0, 1.5, 3, None, curl=True)
    for i, v in enumerate((-10.2, -14.4)):
        with z.at(z.on('e', v)): pic(z, 0, 1.18, 1.0, 1.5, (3, 1)[i], 'mat_brass')
    with z.at(z.on('n', 73.9)): pic(z, 0, 1.2, .86, 1.29, 2, None, curl=True)
    with z.at(z.on('e', -6.2)): t, w = font.outline('SOMEWHERE', .24, 'sansb', .05); z.extrude(affinity.translate(t, 0, 2.4), 0, .02, 'mat_brass', bevel=.004, wside=.4); t, w = font.outline('ELSE', .24, 'sansb', .05); z.extrude(affinity.translate(t, -.63, 2.05), 0, .02, 'mat_brass', bevel=.004, wside=.4)
    # an aeroplane on wires in the shop window half
    with z.at(T(70.1, 3.0, -6.4), RY(-62), RZ(-11), RX(-7)):
        z.lathe([(.0, -.02)], 'mat_enamel_cream') if False else None
        with z.at(RX(90)): z.lathe([(.006, -.86), (.06, -.7), (.1, -.4), (.105, .35), (.085, .55), (.03, .72), (.004, .75)], 'mat_enamel_cream', 16, crease=50); z.lathe([(.1055, -.35), (.107, -.35), (.107, .4), (.1055, .4)], 'mat_enamel_oxblood', 16, a0=70, a1=110) if False else None
        for s in (-1, 1):
            for up in (0, 1): p = [(s * .08, -.03 + up * .018, .16), (s * 1.02, .05 + up * .012, -.24), (s * 1.02, .05 + up * .012, -.36), (s * .08, -.03 + up * .018, -.2)]; z.quad(*(p if (s > 0) == bool(up) else p[::-1]), 'mat_enamel_cream')
            p = [(s * .02, .03, -.6), (s * .4, .06, -.76), (s * .4, .06, -.84), (s * .02, .03, -.82)]; z.quad(*p, 'mat_enamel_oxblood', two=True); z.lathe([(.001, 0)], 'mat_steel') if False else None
            with z.at(T(s * .42, -.05, .02), RX(90)): z.lathe([(.02, -.12), (.045, -.08), (.045, .1), (.036, .13), (.03, .12)], 'mat_steel', 12, w=.5)
        z.quad((0, .06, -.56), (0, .38, -.8), (0, .38, -.9), (0, .04, -.84), 'mat_enamel_oxblood', two=True); [z.tube([(s * .5, .01, -.06), (s * .3, 1.4, -.02)], .0022, 'mat_steel', 3, w=.1) for s in (-1, 1)]
    papered(z, 'ew_paper_travel_l', 65.83, 68.57, .4, 2.84, -4.05); papered(z, 'ew_paper_travel_r', 71.43, 74.17, .4, 2.84, -4.05)
    with z.at(z.on('n', 71.2)): switch(z, .1) if False else None
    z.services(avoid=[lost.buffer(.3), Polygon([(69, -7.6), (71.2, -7.6), (71.2, -5.4), (69, -5.4)])] + [sbox(x - .7, q - .4, x + .7, q + .4) for x, _, q in fittings('ew_travel')], step=3.5, air=5, talk=9); safety(z)
# =================================================================== the east end: the way out that was closed first
@zone
def ew_end(z):
    X0, Z0, X1, Z1 = z.i; h = next(o['rect'] for o in L['holes'] if o['storey'] == 'G' and o['rect'][0] == 77); hx0, hz0, hx1, hz1 = h; hole = sbox(*h); y = z.y; R = random.Random(31); st = L['sealed_exits']['east_entrance']; ez, ew = st['pos'][2], st['w'] / 2
    ways = [[(75, 0), (76.2, -1.2), (78.2, -1.5)], [(76, -1.2), (76, -15), (76.1, -16)]]; F = z.worn(ways, .8, 1.7, 1.2)
    F += [(z.reg.difference(z.reg.buffer(-.5, join_style=2)), G + 'bottle'), (z.reg.buffer(-.5, join_style=2).difference(z.reg.buffer(-.56, join_style=2)), G + 'charcoal'), (sbox(78.7, ez - ew, 80.88, ez + ew), G + 'charcoal'), (sbox(78.78, ez - ew + .08, 80.88, ez + ew - .08), 'mat_rubber'), (sbox(hx0 - .3, hz0 - .3, hx1 + .3, hz1 + .3), G + 'charcoal'), (sbox(hx0 - .22, hz0 - .22, hx1 + .22, hz1), G + 'oxblood')] + [(sbox(hx0, hz1 + k * .12, hx1, hz1 + .06 + k * .12), 'mat_rubber') for k in range(4)]
    F += tide(77.0, 7.2, .8, 14)[1]; z.floor(G + 'cream', F, minus=hole)
    def side(sd):
        b = [(sbox(-99, 0, 99, 1.1), 'mat_glaze_bottle'), (sbox(-99, 1.1, 99, 1.2), 'mat_glaze_oxblood'), (sbox(-99, 1.2, 99, 2.9), 'mat_glaze_cream')]
        if sd == 'e': b += [(sbox(ez - ew - .5, 0, ez + ew + .5, 4.4), 'mat_travertine')]
        return 'mat_wall_cream', b
    shell(z, side, 'mat_brass'); z.skirting('mat_terrazzo_charcoal', .16, .025)
    z.ceil('mat_ceil_white', shapes=[(sbox(75.7, -15.4, 80.3, 11.4).difference(sbox(75.82, -15.28, 80.18, 11.28)), 'mat_wall_oxblood')] + damp(79.6, 8.9, .9, 101) + damp(76.4, -9.3, .8, 103)); z.crown('mat_ceil_white', .18)
    for x, yy, q in fittings('ew_end'): pendant(z, x, q, yy, z.top, 240)
    # ---- the entrance: three sheets of steel on angle iron where seventeen metres of revolving light used to be
    with z.at(z.on('e', ez)):
        w = ew; H = st['h']; z.box(-w - .42, 0, 0, -w - .02, H + .38, .3, 'mat_travertine', b=.02); z.box(w + .02, 0, 0, w + .42, H + .38, .3, 'mat_travertine', b=.02); z.box(-w - .5, H + .38, 0, w + .5, H + .62, .36, 'mat_travertine', b=.025); z.box(-w - .02, H + .02, 0, w + .02, H + .38, .22, 'mat_enamel_oxblood', b=.012); line(z, 'THANK YOU  DRIVE HOME SAFELY', .19, H + .11, 'mat_brass', 0, 'serif', d=.222)
        n = 4; s = 2 * w / n
        for i in range(n):
            a, b = -w + i * s + .006, -w + (i + 1) * s - .006; yb = H if i != 2 else H - .03; z.extrude(sbox(a, .015, b, yb), .1, .112 + .003 * (i % 2), 'mat_sheet_steel', bevel=.0015)
            for yy in (.2, .9, 1.6, 2.3, H - .14): [z.extrude(circle(x, yy, .016, 6), .115, .128, 'mat_rust' if yy < .5 else 'mat_steel', wface=.2) for x in (a + .06, b - .06)]
            for yy in (.55, 1.95): z.box(a - .01, yy - .035, .115, b + .01, yy + .035, .122, 'mat_steel', b=.002, w=.4)
        z.flat(Polygon([(-w, .02), (w, .02), (w, .2), (1.4, .32), (.6, .17), (-.4, .4), (-1.2, .2), (-w, .34)]), '+z', .1165, 'mat_rust')
        t, tw = font.text('HSS 6/7', .3, .2); z.flat(affinity.translate(t, -.9, 1.35), '+z', .1166, 'mat_metalpaint_black'); line(z, 'NO EXIT', .15, 1.1, 'mat_metalpaint_black', -.9, d=.1166); line(z, 'USE MAIN MALL', .085, .95, 'mat_metalpaint_black', -.9, d=.1166)
        for s_ in (-1, 1): z.tube([(s_ * (w - .1), 1.0, .3), (s_ * (w - .1), 1.0, .14)], .02, 'mat_brass', 8, w=.3) if False else None
        # a push bar of the old doors still sticks out between two sheets
        z.tube([(.16, 1.03, .17), (1.0, 1.03, .17)], .019, 'mat_brass', 10); [z.tube([(x, 1.03, .11), (x, 1.03, .17)], .014, 'mat_brass', 8, w=.4) for x in (.24, .92)]
    z.col(X1 - .13, 0, ez - ew, X1, st['h'], ez + ew); z.col(X1 - .3, 0, ez - ew - .42, X1, 3.4, ez - ew); z.col(X1 - .3, 0, ez + ew, X1, 3.4, ez + ew + .42)
    leaves(z, 160, lambda r: (80.7 - abs(r.gauss(0, .35)), ez + r.uniform(-ew, ew)), .003, 32); leaves(z, 60, lambda r: (r.uniform(75.4, 80), 11.7 - abs(r.gauss(0, .3))), .003, 33)
    # ---- the well: edge of the slab, kerb, brass rail on three sides, chain across nothing
    for p, q, pl, k in ((hx0, hx1, '+z', hz0), (hx0, hx1, '-z', hz1)): z.partition(sbox(p, -.8, q, 0), [(sbox(p, -.14, q, 0), G + 'charcoal')], 'mat_wall_cream', pl, k) if pl == '+z' else None
    for p, q, pl, k in ((hz0, hz1, '+x', hx0), (hz0, hz1, '-x', hx1)): z.partition(sbox(p, -.8, q, 0), [(sbox(p, -.14, q, 0), G + 'charcoal')], 'mat_wall_cream', pl, k)
    e = .11; rl = [(hx0 - e, hz1 + .02), (hx0 - e, hz0 - e), (hx1 + e, hz0 - e), (hx1 + e, hz1 + .02)]; z.railing(rl, 0, gap=1.35, glass=z.rail_glass)
    for (a, b), (c, d) in zip(rl[:-1], rl[1:]): z.box(min(a, c) - .07, 0, min(b, d) - .07, max(a, c) + .07, .09, max(b, d) + .07, 'mat_travertine', b=.012, w=.6); z.col(min(a, c) - .05, 0, min(b, d) - .05, max(a, c) + .05, 1.12, max(b, d) + .05)
    for x in (hx0 - e, hx1 + e):      # newel posts with a globe that has gone dark
        with z.at(T(x, 0, hz1 + .06)): z.box(-.1, 0, -.1, .1, 1.18, .1, 'mat_glaze_oxblood', b=.012); z.box(-.12, 1.18, -.12, .12, 1.22, .12, 'mat_brass', b=.01); z.box(-.12, 0, -.12, .12, .14, .12, 'mat_terrazzo_charcoal', b=.008); z.lathe([(.04, 1.22), (.05, 1.25), (.05, 1.3), (.03, 1.32)], 'mat_brass', 14); z.sphere(0, 1.42, 0, .11, 'mat_enamel_smoke', 18, 10)
        z.col(x - .1, 0, hz1 - .04, x + .1, 1.5, hz1 + .16)
    # ---- the hook at the stairs, and the sentence that everybody who parked here could say by heart
    with z.at(z.on('w', -2.5)):
        z.extrude(rrect(-.42, 1.18, .42, 1.98, .02), 0, .03, SMOKED, bevel=.008); z.flat(rrect(-.38, 1.22, .38, 1.94, .01), '+z', .031, 'mat_enamel_bottle'); [line(z, t, .043, 1.84 - i * .075, 'mat_enamel_cream', 0, d=.0315) for i, t in enumerate(('WHOEVER LEAVES', 'WITHOUT THE KEY', 'GETS IT FROM THE HOOK', 'AT THE STAIRS'))]
        for i in range(5): x = -.28 + i * .14; z.extrude(circle(x, 1.45, .014, 10), .031, .036, 'mat_brass', wface=.3); z.tube([(x, 1.45, .034), (x, 1.435, .07), (x, 1.46, .085)], .0045, 'mat_brass', 6, w=.3); z.flat(sbox(x - .045, 1.27, x + .045, 1.3), '+z', .0315, 'mat_paper', w=.4)
        z.flat(affinity.translate(font.outline('SAYER', .017, 'sansb')[0], .14, 1.2765), '+z', .0319, 'mat_metalpaint_black', w=.6)
    with z.at(z.on('w', 6.2)): lightbox(z, 0, .95, .92, 1.38, 1)
    with z.at(z.on('w', 9.6)): lightbox(z, 0, .95, .92, 1.38, 0)
    with z.at(z.on('n', 79.2)): lightbox(z, 0, .95, .92, 1.38, 5)
    with z.at(z.on('s', 78)): z.extrude(rrect(-1.9, 2.95, 1.9, 3.75, .1), 0, .08, 'mat_enamel_bottle', bevel=.014); line(z, 'EAST WING', .3, 3.2, 'mat_enamel_cream', 0, 'serif', d=.082); pic(z, -.0, 1.2, 1.6, .4, 11, 'mat_brass')
    with z.at(T(hx0 + 1.2, 2.72, hz1 - .2)): z.extrude(rrect(-1.05, 0, 1.05, .42, .06), -.05, .05, 'mat_enamel_bottle', bevel=.01, back=True); line(z, 'P', .28, .07, 'mat_enamel_cream', -.78, d=.052); line(z, 'PARKING', .19, .12, 'mat_enamel_cream', .1, d=.052); z.extrude(Polygon([(.76, .32), (.88, .32), (.88, .2), (.96, .2), (.82, .07), (.68, .2), (.76, .2)]), .05, .054, 'mat_enamel_cream'); [z.tube([(x, .42, 0), (x, z.top - 2.72, 0)], .01, 'mat_brass', 6, w=.4) for x in (-.8, .8)]
    z.services(step=4.2, air=8, talk=11, smoke=11, avoid=[Point(x, q).buffer(.4) for x, _, q in fittings('ew_end')], off=(1.1, 0)); safety(z)
# =================================================================== behind the shops
@zone
def ew_rear(z):
    """fifty metres of painted block. Every shop put its own colour on the lower half, the dates of the last deliveries are still on the wall"""
    X0, Z0, X1, Z1 = z.i; B = 'mat_block_'; corr(z, [(31, 43, B + 'oxblood'), (43, 53, B + 'bottle' if B + 'bottle' in mats.M else B + 'olive'), (53, 65, B + 'ochre'), (65, 75, B + 'slate'), (75, 81, B + 'stone')], None, [('s', 37.4, 'SHEAR DELIGHT'), ('s', 46.9, 'SAY CHEESE'), ('s', 58.0, 'PAWS + CLAWS'), ('s', 70.0, 'ONE WAY'), ('s', 77.8, 'EAST END')], 60, (2, 6, 7), 'n')
    portal(z, 49.0, (('s', 1), ('n', 1))); portal(z, 64.6, (('s', -1),))
    # the roof drain that gave up: a channel hung under it, the wall below green, a tide on the floor
    with z.at(z.on('n', 58.9)):
        r = random.Random(3)
        for i in range(9): x = r.gauss(0, .5); z.flat(Polygon([(x - .07, 3.1), (x + .07, 3.1), (x + .03, .4 + r.random()), (x - .02, .2 + r.random() * .6)]), '+z', .003 + .0004 * i, 'mat_lime' if i % 3 else 'mat_damp_rim', w=.5)
    for g, m in tide(58.9, -18.2, .85, 7)[1]: z.flat(g.intersection(z.reg.buffer(-.02)), '+y', .004, m, w=.4)
    # dates in chalk by the doors, the last one is always the same week
    for x, L_ in ((40.6, ('2/12', '2/19', '2/26')), (61.6, ('2/14', '2/21', '2/28')), (73.6, ('2/19', '2/26'))):
        with z.at(z.on('s', x)): [line(z, t, .07, 1.75 - i * .11, 'mat_wall_stone', 0) for i, t in enumerate(L_)]; z.flat(sbox(-.13, 1.36, .13, 1.366), '+z', .004, 'mat_wall_stone', w=.4)
    with z.at(z.on('w', -17.5)): line(z, 'MALL', .22, 2.6, 'mat_metalpaint_black', 0) if z.free('w', -18, -17, 2.3, 3) else None
    safety(z)
@zone
def ew_link(z):
    """the seam between the old building and the new one: two floors that do not quite meet"""
    X0, Z0, X1, Z1 = z.i; j = -22.9; r = random.Random(1)
    z.floor('mat_concrete_floor', [(sbox(X0, j, X1, Z1), 'mat_concrete'), (blob(33.2, -21.0, .7, 3), 'mat_concrete_wet'), (sbox(X0, j - .06, X1, j + .06), 'mat_steel')])
    def side(sd): return 'mat_brick_paint', [(sbox(-99, 0, 99, 1.2), 'mat_block_stone'), (sbox(-99, 1.2, 99, 1.25), 'mat_metalpaint_ochre')] + ([(sbox(j, 0, 99, 1.2), 'mat_block_oxblood')] if sd in 'we' else [(sbox(-99, 0, 99, 1.2), 'mat_block_oxblood')] if sd == 's' else [])
    shell(z, side, 'mat_metalpaint_grey'); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete')
    z.rail('mat_wood_black', .42, [(0, 0), (.035, .01), (.042, .03), (.042, .11), (.035, .13), (0, .14)], .0)
    for sd, x in (('w', X0), ('e', X1)): z.box(x - .004 if sd == 'w' else x - .02, 0, j - .07, x + .02 if sd == 'w' else x + .004, z.top, j + .07, 'mat_steel', b=.003)
    z.box(X0, z.top - .02, j - .07, X1, z.top + .004, j + .07, 'mat_steel', b=.003)
    for q in (-25.2, -20.6): z.box(X0, z.top - .4, q - .15, X1, z.top + .01, q + .15, 'mat_ceil_concrete', b=.02, skip='-x+x')
    for o, dy, r_, m in ((.17, .5, .057, 'mat_metalpaint_red'), (.19, .27, .04, 'mat_metalpaint_grey'), (.36, .1, .045, 'mat_metalpaint_bottle')):      # the bundle turns the corner here, every pipe with a loop over the joint
        x = X1 - o; y0 = 3.28 + dy; z.pipe([(x, y0, Z0), (x, y0, j - .35), (x, y0 - .22, j - .35), (x, y0 - .22, j + .35), (x, y0, j + .35), (x, y0, Z1)], r_, m, sides=9, w=.6)
    for q in np.arange(-26.4, -19.2, 1.7): z.box(X1 - .5, 3.24, q - .02, X1, 3.28, q + .02, 'mat_darkmetal', b=0, w=.4)
    z.duct(X0 + .36, Z0, X0 + .36, Z1, 3.42, .5, .34, joint=1.5)
    for x, y, q in fittings('ew_link'): z.tube_lamp(x, q, 1.3, z.top, 60, 'z', .5, False, TUBE); z.trunking([(x, z.top - .02, Z0), (x, z.top - .02, Z1)], .05, .035, 'mat_metalpaint_grey')
    q = L['sealed_exits']['yard_door']
    from .home import sealed
    sealed(z, 'e', q['pos'][2], q['w'], q['h'], 'HSS 4/7')
    with z.at(z.on('w', -24.0)): line(z, 'EAST WING', .24, 2.1, 'mat_metalpaint_black', 0); z.flat(Polygon([(-.95, 1.84), (-.95, 1.98), (.55, 1.98), (.55, 2.05), (.85, 1.91), (.55, 1.77), (.55, 1.84)]), '+z', .004, 'mat_metalpaint_black') if False else None
    with z.at(z.on('w', -20.4)): line(z, '1992', .16, 1.6, 'mat_metalpaint_grey', 0)
    safety(z)
