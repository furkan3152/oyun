"""Bellamy's Home: twenty rooms of a shop that sells rooms, and everything behind that scenery.
Upstairs: home_floor, home_beds (one hall, open above), home_stock. Ground: home_stairs, toys_stock, staff_room, svc_g_n. Upper corridor: svc_f_n. Below: workshop with laundry, costume_store, svc_b_n.
The walls of the sets, the areas, lamps, signs and hydrants all come from the plan; this file only says what they are made of."""
from lib.arch import *
from lib import mats
from .basement import beams, concrete_columns
Z = {}
def zone(f): Z[f.__name__] = f; return f
for k_, c_ in dict(oat='#a3937a', oxblood='#6b3a31', moss='#59614a', slate='#555c60', char='#47433f', rose='#80625a', worn='#a08871').items(): mats.mat('mat_carpet_' + k_, 'carpet', c_, 1.5, 0, .3, 1.)
mats.mat('mat_wood_fume', 'oak', '#d3ab82', 1.5, 0, 1., 1.); mats.mat('mat_turf', 'carpet', '#5a6639', .9, 0, .25, 1.3); mats.mat('mat_wall_rosepaper', 'paint', '#94705f', 3., 0, .9, 1.); mats.mat('mat_trim', 'laminate', '#d9cfb8', 1.2, 0, 1., 1.); mats.mat('mat_wall_primer', 'paint', '#a79f8f', 3., 0, .5, 1.); mats.mat('mat_hessian', 'velvet', '#8d7d60', .7, 0, .2, 1.)
mats.emi('emi_window_set', '#ffe0b0', 1.5, light=False)
WARM = '#ffdcae'; TUBE = '#efeede'; TT = .06      # half a set wall
BONE, OAK, SMOKED, BLACK = 'mat_wall_bone', 'mat_wood_oak', 'mat_wood_smoked', 'mat_ceil_black'
# =================================================================== what every room needs
SIDE = dict(n=(0, 0, 1), s=(0, 0, -1), w=(1, 0, 0), e=(-1, 0, 0))
def wfr(sd, k, y, u):
    """wall frame without a zone edge: x to the viewer's right, y up from the floor, z into the room"""
    n = SIDE[sd]; o = A([0, y, k], float) if sd in 'ns' else A([k, y, 0], float); return frame(o, np.cross((0, 1, 0), n), (0, 1, 0)) @ T(u if sd in 'ne' else -u, 0, 0)
def paint(z, p, mat, d=.004): z.flat(p, '+z', d, mat, w=.6)
def stencil(z, sd, v, txt, h=.3, y=1.62, mat='mat_metalpaint_black', idx=0):
    with z.at(z.on(sd, v, idx)): t, w = font.text(txt, h, .2); paint(z, affinity.translate(t, 0, y), mat)
def line(z, txt, h, y, mat, x=0, f='sansb', d=.004): t, w = font.outline(txt, h, f, .02); z.flat(affinity.translate(t, x, y), '+z', d, mat, w=.4); return w
def plate(z, txt, w=None, y=2.24, mat='mat_enamel_brown', ink='mat_plastic_cream', h=.09):
    t, tw = font.outline(txt, h, 'sansb', .04); w = w or tw + .16; z.extrude(rrect(-w / 2, y, w / 2, y + h * 2.1, .02), 0, .012, mat, bevel=.003); z.flat(affinity.translate(t, 0, y + h * .55), '+z', .0125, ink, w=.4)
def shell(z, fn, casing='mat_metalpaint_grey', H=None, holes={}, mat=None):
    """walls whose bands change along the wall: fn(side) -> (base, [(poly in wall coordinates, height above the floor), mat)])"""
    H = H or z.h
    for e in z.edges:
        base, sh = fn(e['side']); reg = sbox(e['lo'], z.y, e['hi'], z.y + H)
        for o in e['ops']: reg = reg.difference(sbox(o['a'], o['y0'] - (.01 if o['door'] else 0), o['b'], o['y1']))
        for h in holes.get(e['side'], []): reg = reg.difference(h)
        z.partition(reg, [(affinity.translate(p, 0, z.y), m) for p, m in sh], base, e['plane'], e['k'])
        for o in e['ops']:
            if z.own(o): z.reveal(o, casing)
            if o['door'] and o['b'] - o['a'] < 3: z.casing(e, o, casing)
def inlay(z, region, shapes, base, plane, off, w=1.):
    """partition() for floors with many small pieces: lines and points that a cut leaves are thrown away"""
    P = lambda g: unary_union([q for q in polys(shapely.set_precision(g, 1e-4)) if q.area > 1e-5]); left = P(region); z.nchart += 1; cid = z.nchart; out = []
    for p, m in reversed(shapes): out.append((P(p.intersection(left)), m)); left = P(left.difference(p))
    for q, m in out + [(left, base)]:
        k = len(z.c); (z.flat(q, plane, off, m, w=w) if not q.is_empty else None)
        for j in range(k, len(z.c)): z.c[j][:] = cid
    z.nchart += 1
def mine(z, p, st, d=.13):
    return st == z.st and z.reg.buffer(d).contains(Point(p[0], p[2]))
def safety(z, top=None):
    """signs, call points, hydrants, plans, buttons, cameras and loudspeakers where the plan has them"""
    top = top or z.top; S = L['safety']; fr = lambda e: (T(*e['pos']), RY(e['yaw'] - 180))
    for e in S['exit_signs']:
        if not mine(z, e['pos'], e['storey'], .01): continue
        x, y, zz = e['pos']; hang = e['kind'] == 'hanging'; z.exit_sign(x, y, zz, e['yaw'] - 180, hang=max(.0, top - y - .11) if hang else 0, arrow={'left': -1, 'right': 1}.get(e['arrow']), both=hang)
    for e in S['call_points']:
        if mine(z, e['pos'], e['storey']):
            with z.at(*fr(e)): z.box(-.055, -.055, -.01, .055, .055, .035, 'mat_metalpaint_red', b=.006); z.flat(rrect(-.032, -.03, .032, .03, .004), '+z', .0355, 'mat_plastic_cream'); z.flat(sbox(-.03, .038, .03, .046), '+z', .0355, 'mat_plastic_cream')
    for e in S['hose_reels']:
        if not mine(z, e['pos'], e['storey']): continue
        with z.at(*fr(e), T(0, .15, 0)), z.lm(.6):      # reel with rubber hose in an open steel frame
            z.extrude(rrect(-.36, -.36, .36, .36, .03), 0, .02, 'mat_metalpaint_red', bevel=.004); z.tube([(0, 0, .02), (0, 0, .2)], .035, 'mat_steel', 10)
            with z.at(RX(90)):
                z.lathe([(.05, .05), (.3, .05), (.31, .06), (.3, .07), (.05, .07)], 'mat_metalpaint_red', 24, crease=30); z.lathe([(.05, .17), (.3, .17), (.31, .18), (.3, .19), (.05, .19)], 'mat_metalpaint_red', 24, crease=30); z.lathe([(.255 + .013 * (i % 2), .072 + i * .0135) for i in range(8)], 'mat_rubber', 24, crease=80)
            z.tube([(.26, 0, .12), (.27, -.3, .13), (.24, -.52, .1), (.2, -.62, .06)], .013, 'mat_rubber', 8); z.tube([(.2, -.62, .06), (.17, -.74, .05)], .012, 'mat_brass', 8); z.tube([(-.3, -.36, .03), (-.3, -.75, .03)], .016, 'mat_metalpaint_red', 8); z.valve((-.3, -.62, .02), 'z', .055)
    for e in S['evac_plans']:
        if mine(z, e['pos'], e['storey']):
            with z.at(*fr(e), T(0, -.02, -.02)): z.poster(0, 0, .30, .43, 0, 'mat_steel', .02, border=.018)
    for s in L['switches'].values() if isinstance(L['switches'], dict) else L['switches']:
        for e in s.get('at', []):
            if s.get('kind') == 'button' and mine(z, e['pos'], e['storey']):
                with z.at(*fr(e), T(0, 0, -.02)):
                    z.extrude(rrect(-.06, -.085, .06, .085, .01), 0, .008, 'mat_steel', bevel=.002); z.sphere(0, .01, .008, .028, 'mat_plastic_cream', 14, 8); line(z, 'LIGHT', .016, -.062, 'mat_plastic_black', d=.0085)
                    z.flat(rrect(-.13, -.17, .13, .15, .07, 8).difference(rrect(-.06, -.085, .06, .085, .01)), '+z', .0235, 'mat_wall_grime', w=.3) if z.rid == 'nothing' else None
    for e in L['cameras']:
        if isinstance(e, dict) and e.get('room') == z.rid:
            x, y, zz = e['pos']; z.cctv(x, zz, y); (z.tube([(x, y, zz), (x, top, zz)], .012, 'mat_darkmetal', 6, w=.4) if top - y > .1 else None)
    for e in L['speakers']:
        if e['room'] == z.rid:
            if top == z.top and z.rid not in ('home_floor', 'home_beds'): z.speaker(e['pos'][0], e['pos'][2], z.top)
            else:
                with z.at(T(e['pos'][0], z.y + 4.02, e['pos'][2])), z.lm(.5): z.lathe([(.125, 0), (.13, .015), (.13, .2), (.11, .23), (.0, .24)], 'mat_darkmetal', 18, crease=40); z.flat(circle(0, 0, .12, 18), '-y', .004, 'mat_plastic_black'); z.tube([(0, .24, 0), (0, .34, 0)], .006, 'mat_steel', 5)
def fittings(k): return [(p[0], p[1], p[2]) for a in ('main_', 'night_') for p in L['lights'].get(a + k, {}).get('fittings', [])]
def outlet(z, x, y=.32, mat='mat_plastic_cream'): z.extrude(rrect(x - .036, y, x + .036, y + .115, .006), 0, .006, mat, bevel=.002, wface=.5); [z.flat(rrect(x - .014, y + q, x + .014, y + q + .03, .008), '+z', .0065, 'mat_plastic_black', w=.2) for q in (.018, .066)]
def switch(z, x, y=1.12, mat='mat_plastic_cream'): z.extrude(rrect(x - .036, y, x + .036, y + .115, .006), 0, .006, mat, bevel=.002, wface=.5); z.box(x - .006, y + .045, .006, x + .006, y + .068, .016, mat, b=.002)
# =================================================================== Bellamy's Home: finishes of the sets
H = 2.4
def seg(a, b, mat): return (a, b, mat)
AISLE = dict(b=[(0, H, BONE), (2.16, 2.24, 'mat_wall_oxblood')], sk=(SMOKED, .13), jamb='mat_trim')
FIN = {
 1: dict(b=[(0, H, 'mat_wall_stone')], n=[(0, H, 'mat_wall_oxblood')], sk=(SMOKED, .14), pic=(2.12, SMOKED), floor='mat_carpet_oat', jamb=SMOKED),
 2: dict(b=[(0, H, 'mat_wall_cream')], n=[(0, H, 'mat_wall_bottle')], sk=('mat_trim', .14), pic=(2.14, 'mat_trim'), floor='mat_carpet_moss'),
 3: dict(b=[(0, H, 'mat_wood_walnut')], groove=(.61, 'mat_wood_black'), sk=('mat_wood_black', .1), pic=(2.3, 'mat_brass'), floor='mat_carpet_taupe', jamb='mat_wood_walnut'),
 4: dict(b=[(0, H, 'mat_wall_dusk'), (0, 1.5, 'mat_glaze_bone'), (1.5, 1.6, 'mat_glaze_bottle')], sk=('mat_glaze_bottle', .1), pic=(1.6, 'mat_glaze_bone'), floor='mat_checker_bw'),
 5: dict(b=[(0, H, 'mat_wall_straw')], w=[(0, H, 'mat_wall_straw'), (.86, 1.5, 'mat_glaze_oxblood')], sk=('mat_trim', .11), floor='mat_checker'),
 6: dict(b=[(0, H, 'mat_wall_dusk'), (0, 1.15, 'mat_wall_slate')], sk=('mat_trim', .12), dado=(1.15, 'mat_trim'), floor='mat_carpet_slate'),
 7: dict(b=[(0, H, 'mat_wall_ochre')], w=[(0, H, 'mat_wood_walnut')], s=[(0, H, 'mat_wood_walnut')], groove=(.3, 'mat_wood_black', 'ws'), sk=(SMOKED, .1), floor='mat_carpet_oxblood', jamb=SMOKED),
 8: dict(b=[(0, H, 'mat_wall_bottle'), (0, .92, SMOKED)], stripe=('mat_wall_olive', .24, .12, .92, 2.2), panel=(.92, SMOKED), sk=(SMOKED, .15), dado=(.92, SMOKED), pic=(2.2, SMOKED), floor='mat_carpet_taupe', jamb=SMOKED),
 9: dict(b=[(0, H, 'mat_wall_bottle'), (0, 1.02, SMOKED)], panel=(1.02, SMOKED), sk=(SMOKED, .15), dado=(1.02, SMOKED), floor='mat_carpet_char', jamb=SMOKED),
 10: dict(b=[(0, H, BONE)], stripe=('mat_wall_rosepaper', .3, .15, .0, 2.08), sk=(SMOKED, .16), pic=(2.08, SMOKED), floor='mat_carpet_rose', jamb=SMOKED),
 11: dict(b=[(0, H, 'mat_wall_straw')], hills=1, sk=('mat_trim', .11), floor='mat_carpet_moss'),
 12: dict(b=[(0, H, 'mat_wall_dusk')], sweepband=1, sk=('mat_trim', .1), floor='mat_carpet_slate'),
 13: dict(b=[(0, H, BONE)], lap=1, sk=('mat_trim', .12), floor='mat_turf'),
 14: dict(b=[(0, H, 'mat_wall_smoke')], sk=('mat_trim', .12), floor='mat_carpet_grey'),
 15: dict(b=[(0, H, 'mat_wall_stone')], stripe=('mat_wall_ochre', 1.1, .32, 0, H), sk=('mat_trim', .14), floor='mat_carpet_oat'),
 16: dict(b=[(0, H, BONE), (0, .95, 'mat_wall_rosepaper')], stars=1, sk=('mat_trim', .12), dado=(.95, 'mat_trim'), floor='mat_carpet_rose'),
 17: dict(b=[(0, H, 'mat_wall_oxblood')], n=[(0, H, 'mat_velvet_black')], sk=('mat_wood_black', .12), floor='mat_carpet_char', jamb='mat_wood_black'),
 18: dict(b=[(0, H, 'mat_wall_service'), (0, 1.25, 'mat_glaze_bone')], sk=('mat_glaze_slate', .1), pic=(1.25, 'mat_glaze_bottle'), floor='mat_vct_stone'),
 19: dict(b=[(0, H, 'mat_wall_stone'), (0, 1.55, 'mat_wall_bottle')], bead=(1.55, .12), sk=('mat_wall_bottle', .16), dado=(1.55, 'mat_wall_bottle'), floor='mat_carpet_taupe'),
 20: dict(b=[(0, H, 'mat_wall_primer')], floor='mat_carpet_taupe'),
 'aisle': AISLE, 'cross_aisle': AISLE, 'landing': AISLE}
NAME = {1: 'MASTER BEDROOM', 2: 'DOUBLE ROOM', 3: 'DRESSING ROOM', 4: 'BATHROOM', 5: 'KITCHEN', 6: 'BUNK ROOM', 7: 'THE DEN', 8: 'DINING ROOM', 9: 'STUDY', 10: "GRANDMA'S PARLOR", 11: 'KIDS', 12: 'LOFT', 13: 'GARDEN', 14: 'TEEN ROOM', 15: 'GUEST ROOM', 16: 'NURSERY', 17: 'HOME CINEMA', 18: 'UTILITY', 19: 'FRONT HALL', 20: 'YOUR ROOM'}
AREA = {(int(k[5:]) if k[5:].isdigit() else k[5:]): sbox(*v['rect']) for k, v in L.get('areas', {}).items() if k.startswith('home_')}
def setwalls():
    """walls of the sets as (polygon, axis, line, lo, hi, y0, y1)"""
    out = []
    for w in L['walls']:
        if w.get('what') != 'set' and w.get('of') != 'd_closet_14': continue
        t = w['t'] / 2; out.append((sbox(w['a'], w['c'] - t, w['b'], w['c'] + t) if w['axis'] == 'x' else sbox(w['c'] - t, w['a'], w['c'] + t, w['b']), w['axis'], w['c'], w['a'], w['b'], w['y0'], w['y1']))
    P = [q[0] for q in out if q[5] < 5.5]; res = []
    for i, q in enumerate(out):      # where two sets meet at a corner each of them runs on to the far face of the other
        p, ax, c, a, b, y0, y1 = q; lo, hi = a, b
        for v, s_ in ((a, -1), (b, 1)):
            if y0 < 5.5 and any(g.distance(Point(v, c) if ax == 'x' else Point(c, v)) < .02 for j, g in enumerate(P) if g is not p): lo, hi = (v - TT, hi) if s_ < 0 else (lo, v + TT)
        res.append((sbox(lo, c - TT, hi, c + TT) if ax == 'x' else sbox(c - TT, lo, c + TT, hi), ax, c, lo, hi, y0, y1, a, b))
    return res
HALL = sbox(-31 + WT, -52 + WT, -5 - WT, -27 - WT).union(sbox(-5 - 2 * WT, -52 + WT, 9 - WT, -36 - WT))
def spans(line_, axis):
    """which area lies along a line: [(lo, hi, area or None)]"""
    out = []; i = 0 if axis == 'x' else 1; rest = line_
    for k, p in AREA.items():
        g = rest.intersection(p)      # each piece of a face belongs to one area only: two faces in one plane shade each other
        for q in getattr(g, 'geoms', [g]):
            if q.length > .03: b = q.bounds; out.append((b[i], b[i + 2], k))
        rest = rest.difference(p)
    for q in getattr(rest, 'geoms', [rest]):
        if q.length > .03: b = q.bounds; out.append((b[i], b[i + 2], None))
    out = sorted(out, key=lambda q: q[0]); i = 0
    while len(out) > 1 and i < len(out):      # a sliver at a corner goes with the face beside it
        if out[i][1] - out[i][0] < .15: j = i - 1 if i and abs(out[i - 1][1] - out[i][0]) < .01 else i + 1; (out.__setitem__(j, (min(out[i][0], out[j][0]), max(out[i][1], out[j][1]), out[j][2])), out.pop(i)) if j < len(out) and max(out[i][0], out[j][0]) - min(out[i][1], out[j][1]) < .01 else None
        i += 1
    return out
def cutruns(a, b, cuts, y):
    iv = [(a, b)]
    for p, q, t in cuts:
        if t > y: iv = [s for u, v in iv for s in ((u, min(v, p)), (max(u, q), v)) if s[1] - s[0] > .03]
    return iv
def wallface(z, F, sd, a, b, top=H, cuts=(), seed=0):
    """one face of a set in its wall frame, from a to b (frame coordinates). cuts = doors (a, b, height)"""
    reg = sbox(a, 0, b, top)
    for p, q, t in cuts: reg = reg.difference(sbox(p, -.01, q, t))
    bs = F.get(sd, F['b']); sh = [(sbox(a, y0, b, y1), m) for y0, y1, m in bs]; plain = sd in F
    if top > H: z.flat(sbox(a, H, b, top), '+z', 0., BLACK, w=.4); reg = reg.intersection(sbox(a, 0, b, H))
    if 'stripe' in F and not plain: m, per, w, y0, y1 = F['stripe']; k = math.ceil(a / per); sh += [(sbox(i * per, y0, i * per + w, y1), m) for i in range(k - 1, int(b / per) + 1)]
    if 'hills' in F:
        X = np.linspace(a - .1, b + .1, 40); f = lambda k, o, h: Polygon([(x, h + .16 * math.sin(x * k + o) + .07 * math.sin(x * k * 2.3 + o)) for x in X] + [(b + .1, 0), (a - .1, 0)]); sh += [(f(1.1, seed, 1.15), 'mat_wall_olive'), (f(1.7, seed * 2.1, .72), 'mat_wall_bottle')]
    if 'sweepband' in F and sd in 'we':      # a stripe of 1992 that climbs round the room
        for i, m in enumerate(('mat_wall_rust', 'mat_wall_ochre', BONE)): sh.append((Polygon([(a, .5 + i * .2), (a + .9, .5 + i * .2), (a + 2.2, 1.55 + i * .2), (b, 1.55 + i * .2), (b, 1.75 + i * .2), (a + 2.1, 1.75 + i * .2), (a + .8, .7 + i * .2), (a, .7 + i * .2)]), m))
    if 'stars' in F:
        r = random.Random(f'{a}{seed}'); n = int((b - a) / .42)
        sh += [(star(a + (i + .5) * (b - a) / n, 1.2 + .34 * j + (.17 if i % 2 else 0), .035 if (i + j) % 3 else .055, 5, .45, r.uniform(-.2, .2)), 'mat_wall_ochre') for i in range(n) for j in range(3) if r.random() < .9]
    z.partition(reg, sh, bs[0][2], '+z', 0.)
    if 'groove' in F and (len(F['groove']) < 3 or sd in F['groove'][2]):
        per = F['groove'][0]; n = max(1, round((b - a) / per))
        for i in range(1, n): x = a + (b - a) * i / n; (None if any(p - .02 < x < q + .02 for p, q, t in cuts) else z.flat(sbox(x - .006, .1, x + .006, H - .03), '+z', .0015, F['groove'][1], w=.3))
    if 'bead' in F:
        h, per = F['bead']; n = max(1, round((b - a) / per))
        for i in range(1, n): x = a + (b - a) * i / n; (None if any(p - .02 < x < q + .02 for p, q, t in cuts) else z.box(x - .007, .16, -.004, x + .007, h, .007, 'mat_wall_bottle', b=.003, skip='-y+y-z', w=.4))
    if 'panel' in F and b - a > .5:
        h, m = F['panel']; n = max(1, round((b - a) / .72)); w = (b - a) / n
        for i in range(n):
            x0, x1 = a + i * w + .09, a + (i + 1) * w - .09
            if any(p - .1 < x1 and q + .1 > x0 for p, q, t in cuts): continue
            z.extrude(sbox(x0, .25, x1, h - .1).difference(sbox(x0 + .045, .295, x1 - .045, h - .145)), 0, .014, m, bevel=.008, wside=.5)
    if 'lap' in F:
        for i in range(1, 16):
            for p, q in cutruns(a, b, cuts, i * .15): z.add(*[[[(p, i * .15, .016), (q, i * .15, .016), (q, i * .15 + .15, .003)], [(p, i * .15, .016), (q, i * .15 + .15, .003), (p, i * .15 + .15, .003)], [(p, i * .15, .0), (q, i * .15, .016), (p, i * .15, .016)], [(p, i * .15, .0), (q, i * .15, .0), (q, i * .15, .016)]]], BONE, w=.8)
    pr = lambda h, d: [(d, 0), (d, h * .82), (d * .55, h * .93), (d * .4, h), (0, h)]
    def run(y, prof, m):
        for p, q in cutruns(a, b, cuts, y + .001): z.sweep([(p, 0), (q, 0)], y, prof, m, w=.7)
    if 'sk' in F: run(0, pr(F['sk'][1], .018), F['sk'][0])
    if 'dado' in F: run(F['dado'][0] - .035, [(0, 0), (.012, .004), (.026, .03), (.03, .045), (.026, .058), (0, .06)], F['dado'][1])
    if 'pic' in F: run(F['pic'][0] - .02, [(0, 0), (.012, .008), (.018, .028), (.01, .04), (0, .045)], F['pic'][1])
    if top > H: run(H - .05, [(0, 0), (.03, 0), (.034, .01), (.034, .045), (.03, .052), (0, .052)], F.get('jamb', 'mat_trim'))
def rawback(z, a, b):
    """the side nobody is meant to see: chipboard, studs, a brace, the number in crayon"""
    z.flat(sbox(a, 0, b, H), '+z', 0., 'mat_osb'); n = max(1, round((b - a) / .61)); z.bays = getattr(z, 'bays', []) + [(z.xp((a + (b - a) * (i + .5) / n, 0, 0)), (b - a) / n) for i in range(n)]
    for i in range(n + 1): x = min(max(a + (b - a) * i / n, a + .025), b - .025); z.box(x - .022, 0, 0, x + .022, H, .068, OAK, b=.003, w=.6)
    for y in (0, 1.18, H - .045):
        for i in range(n): p, q = a + (b - a) * i / n + .022, a + (b - a) * (i + 1) / n - .022; z.box(p, y, 0, q, y + .045, .066, OAK, b=0, skip='-z', w=.5)
def hall(z, tgt, own):
    """floor, outer walls and sets of one half of the hall"""
    zf = z.y; walls = setwalls(); U = unary_union([w[0] for w in walls if w[5] < 5.5]); hole = [sbox(*h['rect']) for h in L['holes'] if h['storey'] == 'F' and h['kind'] == 'stairs']
    shapes = [(AREA[k], FIN[k]['floor']) for k in AREA if isinstance(k, int)]
    x0, z0, x1, z1 = AREA['aisle'].bounds; shapes += [(sbox(x0, z0 + .16, x1, z0 + .30), 'mat_carpet_oxblood'), (sbox(x0, z1 - .30, x1, z1 - .16), 'mat_carpet_oxblood')]; c0, d0, c1, d1 = AREA['cross_aisle'].bounds
    shapes += [(sbox(q, a_, q + .14, b_), 'mat_carpet_oxblood') for q in (c0 + .16, c1 - .30) for a_, b_ in ((d0, z0 + .16), (z1 - .16, d1))]
    shapes += FLOOR_EXTRA(own); inlay(z, z.reg.difference(unary_union(hole + [U.buffer(-.012)])), shapes, 'mat_carpet_taupe', '+y', zf)
    # outer walls: the set stops at 2.4 m, above it the hall is painted black
    for e in z.edges:
        sd = e['side']; n = SIDE[sd]; k = e['k']; off = .3; ln = LineString([(e['lo'], k + n[2] * off), (e['hi'], k + n[2] * off)]) if e['ax'] == 'x' else LineString([(k + n[0] * off, e['lo']), (k + n[0] * off, e['hi'])])
        for lo, hi, ar in spans(ln.difference(U), e['ax']):
            F = FIN.get(ar, AISLE); a, b = (lo, hi) if sd in 'ne' else (-hi, -lo); cuts = [((o['a'], o['b']) if sd in 'ne' else (-o['b'], -o['a'])) + (o['y1'] - zf,) for o in e['ops'] if o['b'] > lo and o['a'] < hi]
            with z.at(wfr(sd, k, zf, 0)):
                if ar is None: z.flat(sbox(a, 0, b, z.h), '+z', 0, BLACK, w=.5)
                else: wallface(z, F, sd, a, b, z.h, cuts, seed=sum(map(ord, str(ar) + sd)) % 7)
        for o in e['ops']:
            if z.own(o): z.reveal(o, 'mat_metalpaint_cream')
            z.casing(e, o, 'mat_metalpaint_cream')
    # behind the short pieces of set wall that stand at the outer wall nothing is missing: the faces above are cut to the set itself
    cap = []; ends = []; heads = []
    for w in walls:
        p, ax, c, lo, hi, y0, y1, a0, b0 = w
        if (p.centroid.x > -4.9) != (own == 'beds'): continue
        rest = unary_union([q[0] for q in walls if q is not w and q[5] < 5.5]); cap.append(p)
        if y0 > 5.5: heads.append((ax, c, lo, hi, y0 - zf)); continue
        for s_ in (-1, 1):
            f = c + s_ * TT; probe = f + s_ * .008; ln = LineString([(lo, probe), (hi, probe)]) if ax == 'x' else LineString([(probe, lo), (probe, hi)]); ln = ln.intersection(HALL).difference(rest); far = s_ * .22; sd = {('x', 1): 'n', ('x', -1): 's', ('z', 1): 'w', ('z', -1): 'e'}[(ax, s_)]
            for g in getattr(ln, 'geoms', [ln]):
                if g.length < .03: continue
                for a, b, ar in spans(affinity.translate(g, *((0, far) if ax == 'x' else (far, 0))), ax):
                    u, v = (a, b) if sd in 'ne' else (-b, -a)
                    with z.at(wfr(sd, f, zf, 0)):
                        if ar is None: rawback(z, u, v)
                        else: wallface(z, FIN[ar], sd, u, v, H, (), seed=sum(map(ord, str(ar) + sd)) % 7)
        for v, s_ in ((a0, -1), (b0, 1)):
            q = Point(v, c) if ax == 'x' else Point(c, v)
            if HALL.buffer(-.02).contains(q) and rest.distance(q) > .08: ends.append((ax, c, v, s_))
    # end boards, and lintels over the openings that are as wide as a door
    for ax, c, v, s_ in ends:
        a, b = sorted((v - s_ * .075, v + s_ * .016)); d = TT + .017; m = 'mat_trim'
        for s2 in (-1, 1):
            q = Point(v - s_ * .1, c + s2 * .3) if ax == 'x' else Point(c + s2 * .3, v - s_ * .1); ar = next((k for k, g in AREA.items() if g.contains(q)), None); m = FIN.get(ar, AISLE).get('jamb', m)
        (z.box(a, zf, c - d, b, zf + H, c + d, m, b=.005, skip='-y+y') if ax == 'x' else z.box(c - d, zf, a, c + d, zf + H, b, m, b=.005, skip='-y+y'))
    for ax, c, v, s_ in ends:
        if s_ < 0: continue
        nx = [q for q in ends if q[0] == ax and q[1] == c and q[3] < 0 and .3 < q[2] - v < 1.45]
        if nx and not any(h_[0] == ax and h_[1] == c and h_[2] < v + .5 and h_[3] > v for h_ in heads): heads.append((ax, c, v + .016, min(q[2] for q in nx) - .016, 2.1))
    for ax, c, a, b, y0 in heads:
        m = (a + b) / 2; g = sbox(a, c - TT, b, c + TT) if ax == 'x' else sbox(c - TT, a, c + TT, b); cap.append(g); x0, z0, x1, z1 = g.bounds; z.box(x0, zf + y0, z0, x1, zf + H - .036, z1, BONE, b=0, skip='+y'); d = TT + .017
        z.box(*((a - .075, zf + y0 - .012, c - d, b + .075, zf + y0 + .06, c + d) if ax == 'x' else (c - d, zf + y0 - .012, a - .075, c + d, zf + y0 + .06, b + .075)), 'mat_trim', b=.005)
        for s_ in (-1, 1):
            far = Point(m, c - s_ * .5) if ax == 'x' else Point(c - s_ * .5, m); ar = next((k for k, g in AREA.items() if isinstance(k, int) and g.contains(far)), None); sd = {('x', 1): 'n', ('x', -1): 's', ('z', 1): 'w', ('z', -1): 'e'}[(ax, s_)]
            if ar:
                with z.at(wfr(sd, c + s_ * TT, zf, m)): z.extrude(circle(0, 2.262, .085, 20), 0, .012, 'mat_enamel_oxblood', bevel=.003); t, w_ = font.outline(str(ar), .075, 'serif'); z.flat(affinity.translate(t, 0, 2.224), '+z', .0125, 'mat_plastic_cream', w=.4)
    top = unary_union([q.buffer(.0005) for q in cap]).intersection(HALL.buffer(.01))
    with z.at(T(0, zf + H, 0), RX(90)): z.extrude(affinity.scale(top.buffer(.012, join_style=2), 1, 1, origin=(0, 0)), 0, .036, OAK, back=True, wface=.2, wside=.6)
    # thresholds of brass where a room opens to the aisle
    for ax, c, v, s_ in ends:
        if s_ > 0:
            nx = [q for q in ends if q[0] == ax and q[1] == c and q[3] < 0 and q[2] > v]
            if nx: e_ = min(q[2] for q in nx); (z.box(v, zf, c - .02, e_, zf + .005, c + .02, 'mat_brass', b=.002, skip='-y', w=.3) if ax == 'x' else z.box(c - .02, zf, v, c + .02, zf + .005, e_, 'mat_brass', b=.002, skip='-y', w=.3))
    return top
def rail(z, path, y, h=1.08, k=.1):
    """balustrade with two posts at every corner, a hand apart, as they are built. One post in another would shade itself black"""
    for i, (a, b) in enumerate(zip(path[:-1], path[1:])):
        a, b = A(a, float), A(b, float); q = a + unit(b - a) * (k if i else 0); z.railing([tuple(q), tuple(b)], y, h, glass=z.rail_glass)
        if i: [z.tube([(a[0], y + u, a[1]), (q[0], y + u, q[1])], r_, 'mat_brass', n, w=.5) for u, r_, n in ((h, .034, 14), (h - .1, .011, 6), (.1, .011, 6))]; z.sphere(a[0], y + h, a[1], .036, 'mat_brass', 14, 8, w=.5)
def noeyes(z): z.reg = z.reg.difference(unary_union([w[0] for w in setwalls()]).buffer(.05))      # last step: nobody stands inside a set wall, so the test for faces seen from behind must not look from there
def FLOOR_EXTRA(own):
    """what stood here and is sold: the carpet kept its colour under it. Only straight edges, as furniture leaves them"""
    if own == 'beds': r = [(sbox(6.1, -38.6, 8.0, -37.5), 'mat_carpet_worn'), (sbox(1.6, -50.9, 2.6, -49.4), 'mat_carpet_char')]
    else:
        r = [(sbox(-26.6, -30.6, -25.0, -29.4), 'mat_carpet_red'), (sbox(-15.6, -29.6, -14.6, -28.3), 'mat_carpet_worn'), (sbox(-9.0, -43.0, -7.4, -42.2), 'mat_carpet_worn')]
        r += [(ellipse(x, zz, .3, .24, 14), 'mat_concrete') for x, zz in ((-28.1, -46.95), (-28.25, -48.9), (-28.6, -49.5), (-29.0, -49.95))]      # stepping stones to the shed
        r += [(sbox(-31, -52, -25.3, -51.55), 'mat_soil')]
    return r
def rig(z, own, tgt, xs):
    """what a hall without a ceiling shows: three girders, a grid of black pipe, track under it. Every head is aimed at something that was for sale"""
    x0, z0, x1, z1 = z.reg.bounds; Y = z.y + 4.25
    for x in xs: z.box(x - .06, z.top - .32, z0, x + .06, z.top - .30, z1, 'mat_metalpaint_black', b=0, w=.4); z.box(x - .008, z.top - .30, z0, x + .008, z.top - .02, z1, 'mat_metalpaint_black', b=0, skip='-y+y', w=.4); z.box(x - .06, z.top - .02, z0, x + .06, z.top, z1, 'mat_metalpaint_black', b=0, w=.4)
    F = fittings(z.rid); hd = {i: [] for i in range(len(F))}
    for t in tgt:
        i = min(range(len(F)), key=lambda i: math.hypot(F[i][0] - t[0], F[i][2] - t[2]) + .35 * len(hd[i])); hd[i].append(t)
    for zz in sorted({round(f[2], 2) for f in F}): z.tube([(x0, Y + .07, zz), (x1, Y + .07, zz)], .024, 'mat_metalpaint_black', 8, w=.35)
    for i, (x, y, zz) in enumerate(F):
        z.light('spot', (x, Y - .25, zz), WARM, 330, 'main', (.12,), (0, -1, 0), angle=150, blend=1.)      # what the white walls and the glare of the heads give back
        n = max(2, len(hd[i])); ln = .5 * n; z.box(x - ln / 2 - .1, Y - .02, zz - .018, x + ln / 2 + .1, Y + .012, zz + .018, 'mat_plastic_black', b=.004, w=.4)
        for q in (-ln / 2, ln / 2): z.box(x + q - .012, Y, zz - .03, x + q + .012, Y + .1, zz + .03, 'mat_darkmetal', b=0, w=.3)
        for j in range(n):
            t = hd[i][j] if j < len(hd[i]) else (x + (j - .5) * .4, z.y, zz + .3, 0); px = x - ln / 2 + ln * (j + .5) / n; p = A([px, Y - .17, zz]); d = unit(A(t[:3], float) - p); z.tube([(px, Y - .02, zz), tuple(p)], .011, 'mat_plastic_black', 6, w=.3)
            u = unit(np.cross(d, (.02, 0, 1.))); 
            with z.at(frame(p, u, -d)): z.lathe([(.0, .1), (.035, .095), (.052, .06), (.058, -.09), (.05, -.09), (.046, -.05)][::-1], 'mat_plastic_black', 14, w=.4); z.flat(circle(0, 0, .047, 12), '-y', -.05, 'emi_bulb' if t[3] else 'mat_plastic_white', w=.1)
            if t[3]: z.light('spot', tuple(p + d * .1), WARM if len(t) < 6 else t[5], t[3], 'main', (.05,), tuple(d), angle=t[4] + 16 if len(t) > 4 else 78, blend=.85, fixture=j == 0, fi=60)
    # sprinklers on red branch pipes, under the grid
    g = L['safety']['sprinklers'].get(z.rid, dict(columns=6, rows=5)); nx, nz = g['columns'], g['rows']; nx, nz = max(nx, nz) if own != 'beds' else min(nx, nz), min(nx, nz) if own != 'beds' else max(nx, nz)
    for j in range(nz):
        zz = z0 + (z1 - z0) * (j + .5) / nz; z.tube([(x0, z.y + 4.17, zz), (x1, z.y + 4.17, zz)], .017, 'mat_metalpaint_oxblood', 6, w=.3); [(z.tube([(q, z.y + 4.155, zz), (q, z.y + 4.1, zz)], .011, 'mat_chrome', 5, w=.3), z.flat(circle(q, zz, .02, 7), '-y', z.y + 4.088, 'mat_brass', w=.3), z.flat(circle(q, zz, .02, 7), '+y', z.y + 4.089, 'mat_brass', w=.3)) for q in [x0 + (x1 - x0) * (i + .5) / nx for i in range(nx)]]
    z.tube([(x0 + .12, z.y + 4.17, z0), (x0 + .12, z.y + 4.17, z1)], .03, 'mat_metalpaint_oxblood', 8, w=.3)
# =================================================================== things on the walls of the sets
def rw(z, n, sd, u):
    """frame on the inner face of a wall of area n at layout coordinate u"""
    x0, z0, x1, z1 = AREA[n].bounds; k = dict(n=z0, s=z1, w=x0, e=x1)[sd]; o = (sd in 'we' and k in (-31, 9)) or (sd in 'ns' and k in (-52, -27)) or (sd == 'e' and k == -5 and u > -36) or (sd == 's' and k == -36); h = WT if o else TT
    return wfr(sd, k + (h if sd in 'nw' else -h), z.y, u)
def picture(z, w, h, y, kind=0, fr=SMOKED, x=0):
    """framed print that came with the room: nobody's hills, nobody's boat"""
    with z.at(T(x, y, 0)):
        o = sbox(-w / 2, 0, w / 2, h); i = o.buffer(-.035, join_style=2); a, b, c, d = i.bounds; z.extrude(o.difference(i), 0, .024, fr, bevel=.008, wside=.4); m = i.buffer(-min(w, h) * .12, join_style=2); a, b, c, d = m.bounds; W, Q = c - a, d - b
        hill = lambda y0, k, s_: Polygon([(a + W * t, b + Q * (y0 + .09 * math.sin(k * t + s_))) for t in np.linspace(0, 1, 14)] + [(c, b), (a, b)])
        P = {0: ('mat_wall_straw', [(circle(a + W * .7, b + Q * .72, Q * .11, 18), 'mat_wall_rust'), (hill(.55, 5, 1), 'mat_wall_olive'), (hill(.34, 7, 3), 'mat_wall_bottle')]), 1: ('mat_wall_dusk', [(sbox(a, b, c, b + Q * .34), 'mat_wall_slate'), (Polygon([(a + W * .3, b + Q * .36), (a + W * .7, b + Q * .36), (a + W * .62, b + Q * .27), (a + W * .37, b + Q * .27)]), 'mat_wall_oxblood'), (Polygon([(a + W * .49, b + Q * .4), (a + W * .49, b + Q * .85), (a + W * .7, b + Q * .4)]), BONE)]),
             2: (BONE, [(ellipse(a + W * .5, b + Q * .24, W * .17, Q * .16, 18), 'mat_wall_slate')] + [(ellipse(a + W * (.5 + .2 * math.sin(k * 1.25)), b + Q * (.66 + .13 * math.cos(k * 1.25)), W * .11, Q * .09, 12), 'mat_wall_rust' if k % 2 else 'mat_wall_ochre') for k in range(5)] + [(sbox(a + W * .49, b + Q * .38, a + W * .51, b + Q * .6), 'mat_wall_bottle')]),
             3: ('mat_wall_oxblood', [(sbox(a, b, a + W * .5, b + Q * .62), 'mat_wall_ochre'), (circle(a + W * .55, b + Q * .62, W * .26, 20), BONE), (Polygon([(a + W * .2, b), (a + W, b + Q * .5), (c, b)]), 'mat_wall_slate')]), 4: ('mat_paper', [])}[kind % 5]
        z.partition(i, [(m, P[0])] + [(g.intersection(m), mt) for g, mt in P[1]], 'mat_paper', '+z', .006, w=.6)
def ghost(z, w, h, y, x=0, mat='mat_wall_cream'):
    """clean rectangle where a picture hung until this morning, the nail is still there"""
    z.flat(sbox(x - w / 2, y, x + w / 2, y + h), '+z', .0014, mat, w=.4); z.tube([(x, y + h - .06, 0), (x, y + h - .055, .025)], .003, 'mat_steel', 5, w=.2)
def window(z, w, h, y=.95, cur=None, lit=16, blind=.0, fr='mat_trim'):
    """a window onto a sheet of white plastic with a tube behind it. By day it is always four in the afternoon there"""
    with z.at(T(0, y, 0)):
        o = sbox(-w / 2, 0, w / 2, h); i = o.buffer(-.055, join_style=2); z.extrude(sbox(-w / 2 - .06, -.02, w / 2 + .06, h + .08).difference(o), 0, .022, fr, bevel=.005, wside=.5); z.extrude(o.difference(i), 0, .05, fr, bevel=.005, wside=.5); z.flat(i, '+z', .008, 'emi_window_set', w=.2); a, b, c, d = i.bounds
        z.box(-.018, b, .01, .018, d, .042, fr, b=.003, skip='-z', w=.4); z.box(a, (b + d) / 2 - .018, .01, c, (b + d) / 2 + .018, .042, fr, b=.003, skip='-z', w=.4); z.box(-w / 2 - .11, -.055, 0, w / 2 + .11, -.02, .11, fr, b=.008)
        if blind:
            n = int((d - b) * blind / .028)
            for k in range(n): z.quad((a, d - k * .028, .052), (c, d - k * .028, .052), (c, d - k * .028 - .014, .07), (a, d - k * .028 - .014, .07), 'mat_plastic_cream', two=True, w=.25)
        if lit: z.light('area', (0, h * .5 * (1 - blind), .14), '#ffe3bd', lit, 'main', (w * .8, h * .8 * (1 - blind * .8)), (0, -.25, 1))
        if cur:
            Y1 = h + .17; z.tube([(-w / 2 - .22, Y1, .11), (w / 2 + .22, Y1, .11)], .011, 'mat_brass', 8, w=.4); [z.sphere(q * (w / 2 + .23), Y1, .11, .022, 'mat_brass', 10, 6, w=.3) for q in (-1, 1)]
            for s_ in (-1, 1): z.curtain(min(s_ * (w / 2 + .18), s_ * (w / 2 - .2)), max(s_ * (w / 2 + .18), s_ * (w / 2 - .2)), -y + .06 if h > 1.1 else -.25, Y1 + .02, cur, 5, .03, .11, two=True)
def doorfake(z, mat='mat_enamel_oxblood', x=0):
    """a front door screwed to a wall"""
    with z.at(T(x, 0, 0)):
        z.extrude(sbox(-.56, 0, .56, 2.16).difference(sbox(-.45, -1, .45, 2.05)), 0, .035, 'mat_trim', bevel=.006, wside=.5); z.extrude(sbox(-.448, .006, .448, 2.046), 0, .02, mat, bevel=.003)
        for a, b, c, d in ((-.34, .2, -.05, .88), (.05, .2, .34, .88), (-.34, 1.02, -.05, 1.52), (.05, 1.02, .34, 1.52)): z.extrude(sbox(a, b, c, d).difference(sbox(a, b, c, d).buffer(-.03, join_style=2)), .02, .03, mat, bevel=.007, wside=.4)
        f = Polygon([(-.34, 1.62)] + [(.34 * math.cos(t), 1.62 + .34 * math.sin(t)) for t in np.linspace(0, math.pi, 13)]); z.flat(f, '+z', .0205, 'mat_plastic_black', w=.3)
        for t in (45, 90, 135): z.tube([(0, 1.62, .022), (.34 * math.cos(math.radians(t)), 1.62 + .34 * math.sin(math.radians(t)), .022)], .008, mat, 5, w=.3)
        z.extrude(rrect(-.13, .94, .13, .99, .01), .02, .028, 'mat_brass', bevel=.003); z.sphere(.38, 1.0, .055, .03, 'mat_brass', 14, 8); z.tube([(.38, 1.0, .02), (.38, 1.0, .05)], .012, 'mat_brass', 8); z.extrude(circle(0, 1.56, .05, 16).difference(circle(0, 1.56, .034, 16)), .02, .034, 'mat_brass', bevel=.003)
        t, w = font.outline('19', .09, 'serif'); z.flat(affinity.translate(t, 0, 1.3), '+z', .0215, 'mat_brass')
def pegs(z, a, b, y=1.62, n=6, mat='mat_wall_bottle'):
    z.box(a, y - .05, 0, b, y + .05, .02, mat, b=.004)
    for i in range(n): x = a + (b - a) * (i + .5) / n; z.tube([(x, y, .02), (x, y + .012, .1)], .011, OAK, 8, w=.4); z.sphere(x, y + .013, .1, .018, OAK, 10, 6, w=.4)
def shelf(z, a, b, y, d=.22, mat=OAK, br=True):
    z.box(a, y, 0, b, y + .025, d, mat, b=.004)
    if br: [z.box(x - .012, y - .14, 0, x + .012, y, .02, 'mat_darkmetal', b=0, w=.4) for x in (a + .15, b - .15)]; [z.tube([(x, y - .13, .015), (x, y - .005, d * .85)], .008, 'mat_darkmetal', 5, w=.3) for x in (a + .15, b - .15)]
def cabinet(z, a, b, y0, y1, d=.33, n=2, mat='mat_trim', knob='mat_brass'):
    """hung kitchen cupboards"""
    z.box(a, y0, 0, b, y1, d, mat, b=.004); w = (b - a) / n
    for i in range(n):
        p = sbox(a + i * w + .006, y0 + .006, a + (i + 1) * w - .006, y1 - .006); z.extrude(p, d, d + .018, mat, bevel=.004, wside=.4); q = p.buffer(-.06, join_style=2); z.extrude(q.buffer(.012, join_style=2).difference(q), d + .018, d + .024, mat, bevel=.004, wside=.3); z.sphere(a + (i + (.86 if i % 2 == 0 else .14)) * w, y0 + .09, d + .03, .014, knob, 10, 6, w=.3)
def label(z, n, x=0):
    """number and name of a room on the wall of the aisle"""
    t, w = font.outline(str(n), .46, 'serif'); z.flat(affinity.translate(t, x, 1.36), '+z', .003, 'mat_wall_oxblood', w=.5); line(z, NAME[n], .058, 1.22, 'mat_wall_oxblood', x, d=.003)
def pricecard(z, x, y, big, small):
    z.extrude(rrect(x - .11, y, x + .11, y + .15, .008), .0, .004, 'mat_paper'); line(z, big, .055, y + .06, 'mat_wall_oxblood', x, d=.0045); line(z, small, .017, y + .025, 'mat_plastic_black', x, d=.0045)
# =================================================================== the hall
@zone
def home_floor(z):
    y = z.y; hall(z, None, 'floor'); P = 430
    rig(z, 'floor', [(-17.2, y + .7, -50.2, 1.3 * P), (-15.2, y + 1.2, -51.6, .5 * P, 40), (-17.2, y + .5, -44.6, 1.2 * P), (-19.3, y + 1.3, -42.6, .6 * P, 44), (-5.7, y + 1.4, -44.3, 1.1 * P), (-10.8, y + 1.2, -45.4, .6 * P, 46), (-9.1, y + .6, -51.2, 1.1 * P), (-6.3, y + 1.4, -51.5, .7 * P, 40), (-10.2, y + 1.3, -47.0, .6 * P, 44),
        (-28.1, y + .9, -44.0, 1.2 * P), (-30.7, y + 1.2, -43.4, .8 * P, 50), (-22.5, y + 1.0, -50.7, 1.1 * P), (-28.5, y + .5, -30.3, 1.1 * P), (-29.8, y + 1.0, -32.7, .5 * P, 40), (-27.5, y + .75, -36, 1.4 * P, 50), (-20.4, y + .9, -44.7, .9 * P), (-24.4, y + .8, -42.4, .5 * P, 44), (-7.3, y + .7, -37.2, .9 * P), (-9.8, y + .7, -33.8, .8 * P), (-11.6, y + 1.2, -34.8, .4 * P, 40),
        (-29.8, y + 1.2, -50.9, .9 * P), (-27.2, y + .7, -48.0, .9 * P), (-17.3, y + .8, -38.3, 1.2 * P, 50), (-14.9, y + .5, -37.4, .9 * P, 50), (-10.9, y + .7, -28.0, .9 * P), (-11.5, y + .9, -31.9, .6 * P, 44), (-16.5, y + 1.0, -27.7, .8 * P), (-18.8, y + 1.2, -30.9, .6 * P, 46),
        (-29.4, y, -40, .7 * P, 62), (-25.2, y + 1.3, -41.1, .5 * P, 46), (-18.6, y + 1.3, -41.1, .5 * P, 46), (-16.5, y + 1.3, -39, .5 * P, 46), (-12.1, y + 1.3, -32, .4 * P, 46), (-14, y + 1.3, -48, .4 * P, 46), (-10.7, y + 1.3, -41, .4 * P, 46), (-21.6, y + .9, -38.0, 1.1 * P, 56), (-13, y, -44.2, .7 * P, 62), (-13, y, -30, .8 * P, 60), (-13.1, y + 3., -39.9, .9 * P, 60), (-21.5, y + .2, -34.6, .8 * P, 60)], (-26.7, -18.35, -8.3))
    for n, ar, sd, u in ((5, 'aisle', 'n', -25.86), (9, 'aisle', 'n', -24.5), (2, 'aisle', 'n', -18.75), (3, 'aisle', 'n', -10.7), (8, 'aisle', 's', -30.2), (14, 'aisle', 's', -16.5), (10, 'aisle', 's', -10.6), (1, 'cross_aisle', 'w', -47.9), (19, 'cross_aisle', 'w', -32.7), (4, 'cross_aisle', 'e', -47.6), (18, 'cross_aisle', 'e', -31.8)):
        with z.at(rw(z, ar, sd, u)): label(z, n)
    # 1 the big bedroom: panels and two pictures over the bed; one is sold
    with z.at(rw(z, 1, 'n', -17.2)):
        for i in range(4): x = -1.65 + i * 1.1; z.extrude(sbox(x - .48, .3, x + .48, 1.98).difference(sbox(x - .43, .35, x + .43, 1.93)), 0, .016, 'mat_wall_oxblood', bevel=.007, wside=.5)
        picture(z, .5, .62, 1.22, 0, 'mat_brass', -.32); ghost(z, .5, .62, 1.22, .32, 'mat_wall_rust')
    with z.at(rw(z, 1, 'w', -47.62)): window(z, 1.15, 1.1, .85, 'mat_cloth_cream', 14)
    with z.at(rw(z, 1, 's', -16.6)): pricecard(z, 0, 1.5, '$ 899', 'BED, 2 STANDS, 1 LAMP')
    # 2
    with z.at(rw(z, 2, 'n', -17.3)): picture(z, 1.1, .5, 1.35, 1, 'mat_trim')
    with z.at(rw(z, 2, 'e', -43.6)): window(z, 1.0, 1.05, .9, None, 12, .55); outlet(z, .9)
    # 3 wardrobe room: brass rail, open shelves without anything in them
    with z.at(rw(z, 3, 's', -6.45)): [shelf(z, -.85, .85, h_, .3, 'mat_wood_walnut') for h_ in (.5, .95, 1.4, 1.85)]; z.box(-.9, .1, 0, -.86, 2.05, .3, 'mat_wood_walnut', b=.004); z.box(.86, .1, 0, .9, 2.05, .3, 'mat_wood_walnut', b=.004)
    with z.at(rw(z, 3, 'w', -45.0)): z.tube([(-.4, 1.7, .22), (.4, 1.7, .22)], .014, 'mat_brass', 8); [z.tube([(q, 1.7, 0), (q, 1.7, .22)], .01, 'mat_brass', 6) for q in (-.36, .36)]
    # 4 a bathroom that was never connected
    with z.at(rw(z, 4, 'n', -9.2)):
        z.tube([(0, .75, .0), (0, .75, .14), (0, .68, .16)], .014, 'mat_chrome', 8); [z.valve((q, .78, .0), 'z', .035, 'mat_chrome') for q in (-.12, .12)]; z.tube([(-1.0, 2.05, .8), (1.0, 2.05, .8)], .012, 'mat_chrome', 8); z.curtain(-.98, -.55, .5, 2.05, 'mat_cloth_white', 6, .035, .8, two=True)
        [z.tube([(q, 2.05, 0), (q, 2.05, .8)], .009, 'mat_chrome', 6) for q in (-.98, .98)]
    with z.at(rw(z, 4, 'e', -47.55)): window(z, .7, .7, 1.62 - .1, None, 10); z.tube([(-.95, 1.05, .07), (-.45, 1.05, .07)], .01, 'mat_chrome', 6); [z.tube([(q, 1.05, 0), (q, 1.05, .07)], .008, 'mat_chrome', 6) for q in (-.93, -.47)]; z.curtain(-.88, -.55, .55, 1.06, 'mat_cloth_mustard', 3, .012, .07, two=True)
    with z.at(rw(z, 4, 's', -7.2)): pricecard(z, 0, 1.75, 'FLOOR', 'MODEL. NOT CONNECTED')
    z.flat(circle(-8.8, -48.8, .07, 16), '+y', y + .002, 'mat_steel', w=.3); [z.flat(sbox(-8.85, -48.84 + k * .02, -8.75, -48.832 + k * .02), '+y', y + .003, 'mat_plastic_black', w=.2) for k in range(5)]
    # 5 kitchen: hung cupboards, a hood, one door of a cupboard gone
    with z.at(rw(z, 5, 'w', -43.65)): cabinet(z, -1.85, -.05, 1.52, 2.2, .33, 3); cabinet(z, .55, 1.8, 1.52, 2.2, .33, 2); shelf(z, -.05, .55, 1.52, .3, 'mat_trim', False); shelf(z, -.05, .55, 1.86, .3, 'mat_trim', False)
    with z.at(rw(z, 5, 'w', -46.05)): z.box(-.3, 1.62, 0, .3, 1.74, .48, 'mat_enamel_cream', b=.012); z.box(-.15, 1.74, 0, .15, 2.36, .26, 'mat_enamel_cream', b=.01); z.flat(sbox(-.26, .04, .26, .44), '-y', 1.619, 'mat_darkmetal', w=.4)
    with z.at(rw(z, 5, 'e', -44.6)): window(z, 1.1, .95, 1.05, 'mat_cloth_mustard', 14); switch(z, -1.1)
    # 6
    with z.at(rw(z, 6, 'n', -22.5)): picture(z, .42, .42, 1.45, 3, 'mat_trim'); [z.flat(star(q, 1.55 + .22 * math.sin(q * 5), .05, 5, .45), '+z', .0014, BONE, w=.4) for q in np.arange(-2.4, 2.5, .37) if abs(q) > .4]
    with z.at(rw(z, 6, 'w', -48.05)): pegs(z, -.4, .4, 1.3, 4, 'mat_trim'); outlet(z, -.7)
    with z.at(rw(z, 6, 'e', -47.9)): line(z, 'SLEEPS FOUR.', .11, 1.62, BONE); line(z, 'KNOWS ALL FOUR.', .05, 1.5, BONE)
    # 7 the den, thirty years behind the others
    with z.at(rw(z, 7, 'w', -28.6)): picture(z, .75, .55, 1.3, 3, 'mat_brass'); ghost(z, .5, .4, 1.36, 1.0, 'mat_wood_cherry')
    with z.at(rw(z, 7, 's', -28.9)): window(z, 1.7, 1.15, .8, 'mat_cloth_mustard', 20, .35, SMOKED)
    with z.at(rw(z, 7, 'e', -30.4)): shelf(z, -.7, .7, 1.45, .2, 'mat_wood_walnut'); picture(z, .3, .36, 1.475, 2, 'mat_brass', -.3); outlet(z, 1.6)
    # 8
    with z.at(rw(z, 8, 'w', -36)): picture(z, .9, .62, 1.32, 1, 'mat_brass')
    with z.at(rw(z, 8, 's', -29.6)): picture(z, .38, .5, 1.3, 2, 'mat_brass')
    with z.at(rw(z, 8, 'e', -34.4)): ghost(z, .7, .55, 1.3, 0, 'mat_wall_sage'); switch(z, -.9)
    # 9
    with z.at(rw(z, 9, 'w', -44.65)): window(z, .95, 1.05, 1.1, 'mat_cloth_red', 12, .0, SMOKED)
    with z.at(rw(z, 9, 'e', -43.4)): picture(z, .46, .56, 1.4, 0, 'mat_brass'); outlet(z, -.5)
    # 10 the only room of the twenty that had a visitor every week
    with z.at(rw(z, 10, 'e', -37.6)): window(z, 1.05, 1.1, .82, 'mat_cloth_cream', 20)
    with z.at(rw(z, 10, 'w', -37.95)): [picture(z, w_, h_, y_, k_, 'mat_brass', x_) for w_, h_, y_, k_, x_ in ((.24, .3, 1.5, 0, -.3), (.2, .26, 1.18, 4, -.28), (.26, .2, 1.56, 1, .05), (.2, .26, 1.24, 4, .04), (.22, .28, 1.44, 4, .33))]
    with z.at(rw(z, 10, 's', -9.8)): picture(z, .8, .6, 1.32, 2, SMOKED); z.tube([(-.3, 1.92, .012), (0, 2.09, .012), (.3, 1.92, .012)], .003, 'mat_brass', 4, w=.2)
    # 13 outside, inside: a painted evening, a trellis, a hedge of plastic
    for sd, u0, u1 in (('n', -30.86, -25.38), ('w', -51.86, -46.58)):
        with z.at(rw(z, 13, sd, (u0 + u1) / 2)):
            h_ = (u1 - u0) / 2; X = np.linspace(-h_, h_, 46); f = lambda a_, k, o, c: Polygon([(x, c + a_ * (math.sin(x * k + o) + .5 * abs(math.sin(x * k * 2.7 + o)) + .3 * abs(math.sin(x * k * 6.1)))) for x in X] + [(h_, 0), (-h_, 0)])
            z.partition(sbox(-h_, 0, h_, H - .05), [(sbox(-h_, 1.3, h_, 1.72), 'mat_wall_peach'), (sbox(-h_, 0, h_, 1.3), 'mat_wall_straw'), (f(.09, 1.9, 1, 1.12), 'mat_wall_dusk'), (f(.14, 1.3, 4, .74), 'mat_wall_bottle'), (sbox(-h_, 0, h_, .3), 'mat_wall_olive')], 'mat_wall_dusk', '+z', .02, w=1.)
            z.box(-h_, H - .06, 0, h_, H - .02, .05, 'mat_trim', b=.004)
            if sd == 'w':
                for d_ in np.arange(-1.5, 3.2, .3): 
                    for s_ in (-1, 1): g = LineString([(d_ - 1.7 if s_ > 0 else d_, .25), (d_ if s_ > 0 else d_ - 1.7, 1.95)]).buffer(.016, cap_style=2).intersection(sbox(-1.5, .25, 1.5, 1.95)); (z.extrude(g, .05 + .012 * (s_ > 0), .062 + .012 * (s_ > 0), 'mat_trim', wside=.4) if not g.is_empty else None)
                z.extrude(sbox(-1.54, .2, 1.54, 2.0).difference(sbox(-1.48, .26, 1.48, 1.94)), .04, .085, 'mat_trim', bevel=.006, wside=.5)
    with z.at(rw(z, 13, 'e', -48.0)): window(z, .6, .8, 1.15, None, 9, .3); z.dome_lamp(.62, 1.95, .16, .1, 0, 'mat_metalpaint_bottle', .0, lit=False)
    # 14 his room before he came back to it. The wall is bare, that is the point; the board over the bed says so
    with z.at(rw(z, 14, 'n', -15.0)): z.extrude(rrect(-.62, 1.78, .86, 2.16, .02), 0, .03, 'mat_enamel_cream', bevel=.006); line(z, 'TEEN ROOM,', .115, 1.985, 'mat_wall_oxblood', .12, 'serif', .0305); line(z, 'COMPLETE', .115, 1.835, 'mat_wall_oxblood', .12, 'serif', .0305)
    with z.at(rw(z, 14, 'n', -17.3)): pricecard(z, .45, 1.32, '$ 99', 'DESK, LAMP INCLUDED'); outlet(z, -.9)
    with z.at(rw(z, 14, 's', -17.9)): switch(z, 0)
    # 18 utility: a sink, a row of hooks, the ladder folds over your head
    with z.at(rw(z, 18, 's', -7.2)): z.box(-.45, .55, 0, .45, .86, .5, 'mat_enamel_cream', b=.03); z.flat(sbox(-.38, .06, .38, .44), '+y', .862, 'mat_darkmetal', w=.4); z.tube([(0, 1.12, 0), (0, 1.12, .2), (0, 1.05, .22)], .012, 'mat_chrome', 8); [z.box(q - .03, 0, .03, q + .03, .56, .09, 'mat_metalpaint_grey', b=.005) for q in (-.38, .38)]; z.tube([(0, .55, .22), (0, .3, .22), (0, .3, 0)], .02, 'mat_plastic_cream', 8)
    z.col(-7.65, y, -27.62, -6.75, y + .88, -27.1)
    with z.at(rw(z, 18, 'e', -29.4)): pegs(z, -.6, .6, 1.6, 5, 'mat_trim'); outlet(z, -.95, 1.35)
    with z.at(rw(z, 18, 'n', -9.6)): [z.pipe([(q, 0, .05), (q, 1.9, .05), (q + .5, 1.9, .05)], .012, 'mat_metalpaint_cream', .6) for q in (-.4, -.34)]
    # 19 a hall with a front door that opens onto the wall
    with z.at(rw(z, 19, 'w', -32.2)): doorfake(z)
    with z.at(rw(z, 19, 'n', -18.35)): picture(z, .3, .4, 1.68, 2, 'mat_trim')
    with z.at(rw(z, 19, 's', -17.9)): pegs(z, -.75, .5, 1.72, 6)
    with z.at(rw(z, 19, 'e', -28.0)): switch(z, 0, 1.62)
    # the head of the stairs: brass rail round the well, the backs of rooms 7, 14 and 19 behind half a curtain
    x0, z0, x1, z1 = next(h_['rect'] for h_ in L['holes'] if h_['storey'] == 'F' and h_['rect'][0] == -23.4); e_ = .06
    rail(z, [(-23.88, z0 - .02), (x0 - e_, z0 - .02), (x0 - e_, z1 + e_), (x1 + e_, z1 + e_), (x1 + e_, z0 - .02), (-19.1, z0 - .02)], y)
    for a_, b_, c_, d_ in ((-23.9, z0 - .05, x0, z0 + .02), (x0 - .1, z0, x0, z1 + .1), (x0 - .1, z1, x1 + .1, z1 + .1), (x1, z0, x1 + .1, z1 + .1), (x1, z0 - .05, -19.08, z0 + .02)): z.col(a_, y, b_, c_, y + 1.08, d_)
    for sd, u, c0, c1 in (('w', -30.7, -3.4, -.4), ('e', -30.6, -3.3, .2)):
        with z.at(wfr(sd, -24 + TT if sd == 'w' else -19 - TT, y, u)):
            z.tube([(-3.45, 2.3, .13), (3.45, 2.3, .13)], .016, 'mat_metalpaint_black', 8, w=.5); [z.tube([(q, 2.3, .0), (q, 2.3, .13)], .01, 'mat_metalpaint_black', 6, w=.4) for q in (-3.4, -1.1, 1.2, 3.4)]
            z.curtain(c0, c1, .05, 2.31, 'mat_hessian', 13, .035, .13)
            [z.tube([(3.2 - k * .11, 2.3 + .02 * math.cos(t), .13 + .02 * math.sin(t)) for t in np.linspace(0, 6, 8)], .003, 'mat_brass', 4, w=.2) for k in range(6)]
            for q, t_, h_ in ((1.75, '7' if sd == 'w' else '19', .3), (2.6, 'BACK', .13)):      # between two studs
                xw = -24 if sd == 'w' else -19; at = u - q if sd == 'w' else u + q; c = min((b[0][2] for b in z.bays if abs(b[0][0] - xw) < .1), key=lambda v: abs(v - at)); t, w = font.text(t_, h_, .22); z.flat(affinity.translate(t, u - c if sd == 'w' else c - u, 1.45), '+z', .002, 'mat_metalpaint_black', w=.4)
    with z.at(wfr('s', -27 - WT, y, -21.5)): line(z, 'GROUND FLOOR', .22, 1.75, BONE, 0, 'serif'); paint(z, Polygon([(-.16, 1.5), (.16, 1.5), (0, 1.26)]), BONE); line(z, 'COATS  SUITS  THE WAY OUT', .06, 1.1, BONE)
    # the closet that goes somewhere: on this side it is only a plain staff door in the wall
    for d_, sd in (('d_closet_14', 'e'),):
        q = L['doors'][d_]['pos'][2]
        with z.at(wfr(sd, -19 - TT, y, q)): z.extrude(sbox(-.58, 0, .58, 2.18).difference(sbox(-.5, -1, .5, 2.1)), 0, .018, BONE, bevel=.004, wside=.5); line(z, 'STAFF', .045, 1.55, 'mat_wall_oxblood', -.85)
    # the end of the aisle: what the family of the set was never told. A curtain of the shop hangs before a door that is no door any more
    q = L['sealed_exits']['home_fire_stair']; sealed(z, 'w', q['pos'][2], q['w'], q['h'], 'HSS 2/7')
    with z.at(z.on('w', q['pos'][2])):
        z.tube([(-1.12, 2.36, .13), (1.12, 2.36, .13)], .016, 'mat_brass', 8, w=.5); [z.tube([(e, 2.36, 0), (e, 2.36, .13)], .01, 'mat_brass', 6, w=.4) for e in (-1.08, 1.08)]
        z.curtain(-1.08, -.18, .04, 2.37, 'mat_hessian', 8, .035, .13); z.curtain(.86, 1.08, .04, 2.37, 'mat_hessian', 3, .035, .13)
        z.box(-.95, 2.44, 0, .95, 2.6, .02, 'mat_wood_smoked', b=.004); line(z, 'THANK YOU FOR VISITING OUR HOME', .062, 2.49, BONE, 0, 'serif', d=.0205)
    sign_house(z, -13.0, y + 2.78, -40.0)
    # over the dining table and the island the shades hang on flex from the grid
    for p in L['props']:
        if p['type'] in ('lamp_table', 'lamp_pendant') and p['pos'][1] - y > 1.5 and mine(z, p['pos'], 'F'): x, yy, zz = p['pos']; z.tube([(x, yy + p['size'][1] - .02, zz), (x, y + 4.2, zz)], .005, 'mat_plastic_black', 5, w=.2); z.cyl(x, y + 4.17, zz, .05, .04, 'mat_brass', 12, b=.005)
    z.duct(-30.6, -51.3, -30.6, -27.3, y + 3.55, .5, .4, 'mat_darkmetal'); safety(z, y + 4.32)
    for x, zz in ((-28, -40), (-20.6, -40), (-13, -50), (-13, -35), (-9, -40)): z.detector(x, zz, y + 4.15); z.tube([(x, y + 4.15, zz), (x, z.top, zz)], .006, 'mat_darkmetal', 5, w=.3)
    noeyes(z)
def sign_house(z, x, y, zz, w=2.5, e=.62, r=1.55):
    """the sign over the crossing: a house of four gables, without a roof and without a floor, like everything here"""
    g = Polygon([(-w / 2, 0), (w / 2, 0), (w / 2, e), (0, r), (-w / 2, e)]); win = [sbox(q - .13, .98 - .13, q + .13, .98 + .13) for q in (0,)]
    for d in range(4):
        with z.at(T(x, y, zz), RY(90 * d), T(0, 0, w / 2)):
            p = g
            for q in win: p = p.difference(q)
            z.extrude(p, -.03, .0, 'mat_enamel_cream', bevel=.004, back=True); z.flat(win[0], '+z', -.02, 'emi_window_set', w=.2); z.box(-.008, .85, -.02, .008, 1.11, .004, 'mat_wood_smoked', b=0, w=.3); z.box(-.13, .972, -.02, .13, .988, .004, 'mat_wood_smoked', b=0, w=.3)
            for s_ in (-1, 1):      # barge boards
                a = A([s_ * (w / 2 + .1), e - .1]); b = A([0, r + .06]); n = unit(A([-(b - a)[1], (b - a)[0]])) * .05; z.extrude(Polygon([tuple(a - n), tuple(b - n * 1.0), tuple(b + n), tuple(a + n)]).buffer(0), -.05, .03, 'mat_enamel_oxblood', bevel=.005, back=True)
            t, tw = font.outline("Bellamy's Home", .2, 'serif'); z.flat(affinity.translate(t, 0, .43), '+z', .001, 'mat_wall_oxblood', w=.4)
            L_, R_ = {0: ((5, 8, 9, 14), (3, 10, 11, 12, 16, 20)), 2: ((3, 10, 11, 12, 16, 20), (5, 8, 9, 14)), 1: ((10, 18, 19), (1, 2, 4)), 3: ((1, 2, 4), (10, 18, 19))}[d]      # to the left, to the right of whoever reads it
            for s_, q in ((-1, L_), (1, R_)):
                line(z, '  '.join(map(str, q)), .085, .2, 'mat_wall_oxblood', s_ * .66, 'sansb', .001); z.flat(Polygon([(s_ * 1.2, .243), (s_ * 1.1, .3), (s_ * 1.1, .19)]), '+z', .001, 'mat_wall_oxblood', w=.3)
            line(z, 'TWENTY ROOMS. ONE FAMILY.', .045, .08, SMOKED, 0, d=.001)
    for a in (-1, 1):
        for b in (-1, 1): z.tube([(x + a * w / 2 * .98, y + .5, zz + b * w / 2 * .98), (x + a * w / 2 * .98, z.top, zz + b * w / 2 * .98)], .006, 'mat_steel', 5, w=.3)
    z.light('point', (x, y + .7, zz), '#ffcf96', 16, 'main', (.12,))
@zone
def home_beds(z):
    y = z.y; hall(z, None, 'beds'); P = 430
    rig(z, 'beds', [(-.8, y + .5, -45.0, 1.1 * P), (-4.0, y + .8, -45.2, .9 * P), (-3.5, y + .7, -42.9, .6 * P, 46), (.8, y + 1.6, -45.0, 1.1 * P), (.4, y + .8, -42.5, .8 * P, 50), (4.4, y + .8, -44.6, .5 * P, 46), (-2.2, y + .7, -50.3, 1.2 * P), (-4.1, y + 1.1, -46.9, .5 * P, 44), (8.1, y + .7, -45.3, 1.1 * P), (6.1, y + .7, -44.6, .6 * P, 48), (8.6, y + 1.1, -43.1, .5 * P, 42),
        (5.1, y + .7, -49.2, .8 * P), (8.4, y + 1.1, -47.5, .7 * P, 44), (-1.4, y, -37.5, 1.6 * P, 46), (3.4, y + .8, -37.0, .8 * P, 50), (7.2, y, -40, .8 * P, 60), (.6, y + 1.3, -41, .5 * P, 46), (5.5, y + 1.3, -41, .4 * P, 44), (-1.4, y + 1.5, -36.1, .8 * P, 60), (1.4, y, -40, .6 * P, 60)], (1.9, 6.5))
    for n, ar, sd, u in ((11, 'aisle', 'n', -4.35), (12, 'aisle', 'n', .66), (16, 'aisle', 'n', 5.52)):
        with z.at(rw(z, ar, sd, u)): label(z, n)
    # 11: pickets in front of painted hills
    with z.at(rw(z, 11, 'n', -2.5)):
        for q in list(np.arange(-2.2, -.7, .16)) + list(np.arange(.82, 2.3, .16)): z.extrude(Polygon([(q, .1), (q + .1, .1), (q + .1, .62), (q + .05, .7), (q, .62)]), .02, .034, 'mat_trim', wside=.4)
        [z.box(a_, h_, 0, b_, h_ + .05, .02, 'mat_trim', b=.003) for h_ in (.24, .5) for a_, b_ in ((-2.26, -.74), (.76, 2.36))]
    with z.at(rw(z, 11, 'w', -43.4)): window(z, .9, .85, 1.15, 'mat_cloth_red', 14)
    with z.at(rw(z, 11, 'e', -44.0)): [z.flat(circle(-.9 + k * .09, .7 + k * .12, .012, 8), '+z', .002, 'mat_wall_oxblood', w=.2) for k in range(0)]; z.box(-.05, .5, 0, .05, 2.0, .015, OAK, b=.004); [z.flat(sbox(-.05, .6 + .1 * k, -.05 + (.05 if k % 5 else .09), .604 + .1 * k), '+z', .0155, 'mat_plastic_black', w=.3) for k in range(14)]; line(z, '4 FT', .035, 1.22, 'mat_wall_oxblood', .13)
    # 12
    with z.at(rw(z, 12, 'e', -45.0)): window(z, 1.1, .9, 1.1, None, 14, .7)
    with z.at(rw(z, 12, 's', 1.0 - .1)): outlet(z, 0)
    # 15 the guest: a bed made for nobody in particular
    with z.at(rw(z, 15, 'n', -2.2)): picture(z, .7, .5, 1.35, 1, SMOKED); ghost(z, .34, .42, 1.38, -1.25, 'mat_wall_cream')
    with z.at(rw(z, 15, 'w', -47.75)): window(z, 1.1, 1.05, .9, 'mat_hessian', 14)
    with z.at(rw(z, 15, 's', -.94)): line(z, 'STAY AS LONG AS YOU LIKE.', .085, 1.62, 'mat_wall_oxblood', 0, 'serif')
    # 16
    with z.at(rw(z, 16, 'n', 8.26)): window(z, .72, .75, 1.25, 'mat_cloth_cream', 12)
    with z.at(rw(z, 16, 'e', -45.4)):      # half a moon of plywood, turned to the wall
        m = circle(0, 1.75, .3, 28).difference(circle(.13, 1.82, .27, 28)); z.extrude(max(polys(m), key=lambda q: q.area), .02, .04, 'mat_enamel_ochre', bevel=.006)
    with z.at(rw(z, 16, 's', 5.5)): switch(z, 0)
    # 17 the cinema of the house: velvet panels, a proscenium for a television
    for sd, us in (('e', (-50.6, -49.2)), ('w', (-50.9,)), ('s', (.75, 5.0))):
        for u in us:
            with z.at(rw(z, 17, sd, u)): z.extrude(sbox(-.6, .45, .6, 2.05).difference(sbox(-.55, .5, .55, 2.0)), 0, .03, 'mat_wood_black', bevel=.006, wside=.5); z.extrude(sbox(-.55, .5, .55, 2.0), .0, .02, 'mat_velvet_plum', bevel=.015)
    with z.at(rw(z, 17, 'n', 5.1)): 
        z.extrude(sbox(-2.2, 0, 2.2, 2.38).difference(sbox(-1.32, -1, 1.32, 1.95)), .0, .06, 'mat_wood_black', bevel=.01); [z.curtain(min(s_ * 1.3, s_ * 1.02), max(s_ * 1.3, s_ * 1.02), .05, 1.95, 'mat_velvet_red', 4, .03, .06) for s_ in (-1, 1)]; z.curtain(-1.32, 1.32, 1.72, 1.97, 'mat_velvet_red', 14, .025, .07); line(z, 'EVERYBODY IN BED? THEN PRESS PLAY.', .062, 2.12, 'mat_brass', 0, 'serif', .0605)
        for s_ in (-1, 1): z.extrude(Polygon([(s_ * 1.76 - .09, 1.35), (s_ * 1.76 + .09, 1.35), (s_ * 1.76 + .14, 1.68), (s_ * 1.76 - .14, 1.68)]), .06, .15, 'mat_enamel_cream', bevel=.02)
    # 20 the empty floor: a bare wall, primer, marks of the room that was here before
    with z.at(rw(z, 20, 's', -1.4)):
        z.flat(sbox(-3.2, 0, 2.9, .13), '+z', .0014, 'mat_wall_grime', w=.4); z.flat(sbox(-3.2, .13, -3.1, H - .06), '+z', .0014, BONE, w=.3); z.flat(sbox(2.9, .13, 3.0, H - .06), '+z', .0014, BONE, w=.3)
        t, w = font.outline('YOUR ROOM HERE!', .36, 'serif'); z.flat(affinity.translate(t, 0, 1.45), '+z', .003, 'mat_wall_oxblood', w=.6); line(z, 'BRING US YOUR MEASUREMENTS. WE REMEMBER THEM.', .06, 1.24, 'mat_wall_oxblood', 0)
        for x_ in (-2.4, -.8, .8, 2.3): z.box(x_ - .03, .3, 0, x_ + .03, .42, .012, 'mat_osb', b=.002); z.tube([(x_, .36, .012), (x_ + .06, .3, .05), (x_ + .02, .22, .08)], .006, 'mat_cloth_black', 5, w=.3)
    safety(z, y + 4.32)
    for x, zz in ((-1, -40), (5, -40), (4.5, -50.5)): z.detector(x, zz, y + 4.15); z.tube([(x, y + 4.15, zz), (x, z.top, zz)], .006, 'mat_darkmetal', 5, w=.3)
    noeyes(z)
# =================================================================== Bellamy's own stairs
@zone
def home_stairs(z):
    """a shop stair: oak, a runner held by brass rods, broad kerbs of smoked wood. Upstairs begins with a sentence on the wall"""
    q = L['ramps']; R = q['stair_home'] if isinstance(q, dict) else next(r for r in q if r.get('id') == 'stair_home'); x0, za, x1, zb = R['rect']; n = 28; run = (zb - za) / n; ri = 5. / n; hy = lambda zz: (zb - zz) / (zb - za) * 5.
    X0, Z0, X1, Z1 = z.i; z.floor('mat_parquet_dark', [(sbox(-22.9, -26.3, -20.3, -24.5), 'mat_carpet_oxblood'), (sbox(-22.9, -24.5, -20.3, -23), 'mat_carpet_oxblood')], minus=sbox(-25, -37, -18, zb)); K = .10      # kerb over the nosing line
    under = Polygon([(-37, -1), (zb, -1), (zb, 0), (za, 5), (-37, 5)])
    ob = lambda sd: ('mat_wall_oxblood', [(sbox(-60, 0, 60, .95), SMOKED), (sbox(-60, 3.0, 60, 4.4), BONE)]) if sd in 'ns' else (BONE, [(sbox(-60, 0, 60, .95), SMOKED)])
    slope = lambda k0, k1: Polygon([(zb, k0), (za, 5 + k0), (za, 5 + k1), (zb, k1)])
    def side(sd):
        if sd in 'ns': return ob(sd)
        return BONE, [(sbox(zb, 0, -20, 1.02), SMOKED), (slope(-1, 1.02), SMOKED), (sbox(zb, 1.02, -20, 1.08), 'mat_brass'), (slope(1.02, 1.08), 'mat_brass')]
    shell(z, side, 'mat_brass', holes=dict(w=[under], e=[under], n=[sbox(-30, -1, -10, 9)]))
    hole = next(sbox(*h['rect']) for h in L['holes'] if h['storey'] == 'F' and h['rect'][0] == -23.4); z.ceil(BONE, [hole, sbox(-25, -37, -18, za)])
    a, b, c, d = hole.bounds; KERB = Polygon([(zb + .05, 0), (zb + .05, .36), (za, 5.36), (za, 4.6), (zb - .65, 0)])
    for pl, k, u0, u1 in (('+x', a, b, d), ('-x', c, b, d)): z.flat(sbox(u0, 4.4, u1, 5.0).difference(KERB), pl, k, BONE); z.box(*((k - .03, 4.38, u0, k + .012, 4.46, u1) if pl == '+x' else (k - .012, 4.38, u0, k + .03, 4.46, u1)), 'mat_brass', b=.006)
    z.flat(sbox(a, 4.4, c, 5.0), '-z', d, BONE); z.box(a, 4.38, d - .012, c, 4.46, d + .03, 'mat_brass', b=.006)
    for i in range(n):      # treads with rounded nosing, runner over the middle, rod in the corner
        zz = zb - i * run; h = (i + 1) * ri
        for a_, b_ in ((x0, x0 + .565), (x1 - .565, x1)): z.box(a_, h - .04, zz - run - .004, b_, h, zz + .028, 'mat_wood_fume', b=.012, skip='-y'); z.flat(sbox(a_, h - ri, b_, h - .03), '+z', zz, 'mat_wood_fume'); z.flat(sbox(a_, zz - .002, b_, zz + .0165), '-y', h - .04, 'mat_wood_fume', w=.3)      # nothing under the runner: hidden faces would only darken the light map
       
        r0, r1 = x0 + .55, x1 - .55; z.box(r0, h, zz - run + .002, r1, h + .009, zz + .031, 'mat_carpet_oxblood', b=.004, skip='-y'); z.flat(sbox(r0, h - ri + .009, r1, h + .006), '+z', zz + .0298, 'mat_carpet_oxblood'); z.box(r0 + .05, h + .0095, zz - run + .002, r0 + .11, h + .0098, zz + .0312, 'mat_carpet_oat', b=0, skip='-y-z+x-x', w=.3); z.box(r1 - .11, h + .0095, zz - run + .002, r1 - .05, h + .0098, zz + .0312, 'mat_carpet_oat', b=0, skip='-y-z+x-x', w=.3)
        if i: z.tube([(r0 - .07, h - ri + .02, zz + .045), (r1 + .07, h - ri + .02, zz + .045)], .007, 'mat_brass', 6, w=.3); [z.sphere(q, h - ri + .02, zz + .045, .013, 'mat_brass', 8, 5, w=.2) for q in (r0 - .07, r1 + .07)]
    for s_, xi, xo in ((-1, x0, X0), (1, x1, X1)):      # kerb between the flight and the wall, with a newel at its foot
        lo, hi = sorted((xi, xo)); 
        with z.at(T(lo, 0, 0), RY(90)): pass
        z.flat(KERB, '+x' if s_ < 0 else '-x', xi + (.0 if s_ < 0 else -.0), SMOKED); z.quad((lo, .36, zb + .05), (hi, .36, zb + .05), (hi, 5.36, za), (lo, 5.36, za), SMOKED); z.flat(sbox(lo, 0, hi, .36), '+z', zb + .05, SMOKED)
        z.tube([(xi, .365, zb + .05), (xi, 5.365, za)], .016, 'mat_brass', 8, w=.5)
        rail = [(xi - s_ * -.09, .36 + .62, zb - .02), (xi + s_ * .09, 5.0 + .98, za)]; z.tube([(xi + s_ * .09, .36 + .66, zb + .12), (xi + s_ * .09, .36 + .66, zb), (xi + s_ * .09, 5.36 + .66, za)], .026, 'mat_brass', 12)
        for i in range(0, 9): t = (i + .35) / 9; y_ = .36 + 5 * t; z.tube([(xi + s_ * .09, y_, zb - 8 * t), (xi + s_ * .09, y_ + .66, zb - 8 * t)], .012, 'mat_brass', 8, w=.5)
        z.box(xi + (s_ * .0) - .06, 0, zb + .0, xi + .1 if s_ > 0 else xi + .06, 1.16, zb + .16, SMOKED, b=.015); z.sphere(xi + (.02 if s_ > 0 else 0), 1.23, zb + .08, .08, 'mat_brass', 18, 10, w=.5)
        z.col(lo, 0, zb - 1.0, hi, 4.4, zb + .16)
    for i in range(32): q = zb - i * .25; z.col(X0, 0, q - .25, X1, max(.04, hy(q) - .02), q)      # the flight is solid below the ramp of the plan
    z.col(X0, 0, Z0, X1, 4.38, za)
    # what the pictures along the stairs left when they were sold: seven frames went, three are still there
    for sd, xw in (('w', -24 + WT), ('e', -19 - WT)):
        for i, zz in enumerate((-27.6, -28.75, -29.9, -31.05)):
            v = zz; y_ = hy(zz) + 1.5
            if y_ > 3.75: continue
            with z.at(wfr(sd, xw, 0, v)): (picture(z, .5, .62, y_, i + (2 if sd == 'e' else 0), 'mat_brass') if (i + (sd == 'e')) % 3 == 0 else ghost(z, .5, .62, y_, 0, 'mat_wall_stone'))
    with z.at(z.on('e', -25.0)): line(z, "Bellamy's Home", .19, 2.35, 'mat_wall_oxblood', -.3, 'serif')
    with z.at(z.on('w', -25.1)): line(z, 'COME UP.', .26, 2.3, 'mat_wall_oxblood', 0, 'serif'); line(z, 'YOU LIVE HERE.', .1, 2.1, 'mat_wall_oxblood', 0, 'serif')
    for x, y_, zz in fittings('home_stairs'):
        if zz > zb - 1: z.down(x, zz, 4.4, 150, WARM, .1, 'mat_brass', 96)
        elif zz > d: z.down(x, zz, 4.4, 90, WARM, .1, 'mat_brass', 96)
        else:      # over the flight there is no ceiling until the roof of the hall: a brass bracket on the wall of the well
            s_ = -1 if x < (x0 + x1) / 2 else 1; xw = X0 if s_ < 0 else X1; y2 = min(4.05, hy(zz) + 2.35)
            if y2 < hy(zz) + 1.9: continue
            z.tube([(xw, y2, zz), (xw - s_ * .16, y2 + .02, zz), (xw - s_ * .2, y2 + .1, zz)], .012, 'mat_brass', 8); z.globe(xw - s_ * .2, y2 + .22, zz, .09, 46, WARM); 
            with z.at(T(xw, y2, zz), RZ(-90 * s_ * -1)): z.lathe([(.0, .02), (.05, .015), (.06, 0)], 'mat_brass', 16, w=.4)
    safety(z); z.reg = z.reg.difference(sbox(X0 - 1, za - 9, X1 + 1, zb + .2))      # nobody ever stands below the flight: no test looks from there
# =================================================================== rooms behind the shops
def stockroom(z, dado, floor='mat_concrete_floor', extra=(), upper='mat_brick_paint', h=1.2, line_='mat_metalpaint_ochre', ceil='mat_ceil_concrete', reg=None):
    z.floor(floor, list(extra)); z.walls([(0, z.h, upper), (0, h, dado), (h, h + .05, line_)], casing='mat_metalpaint_grey'); z.skirting('mat_rubber', .1, .012); z.ceil(ceil)
def battens(z, power=62, color=TUBE, drop=.32, along='x', dead=()):
    """tubes where the plan has them; dead ones hang there dark, as in every stock room"""
    for i, (x, y, zz) in enumerate(fittings(z.rid)): z.tube_lamp(x, zz, 1.3, z.top, power, along, drop, i in dead, color); z.trunking([(x - .7, z.top - .02, zz), (x + .7, z.top - .02, zz)], .04, .03, 'mat_metalpaint_grey')
def sprinkpipe(z, zz, x0, x1, y, heads, r=.028, ax='x'):
    P = (lambda t: (t, y, zz)) if ax == 'x' else (lambda t: (zz, y, t)); z.tube([P(x0), P(x1)], r, 'mat_metalpaint_red', 10, w=.6); n = max(2, int(abs(x1 - x0) / 2.6))
    for i in range(n): t = x0 + (x1 - x0) * (i + .5) / n; p = P(t); z.tube([(p[0], p[1] + r, p[2]), (p[0], z.top, p[2])], .006, 'mat_steel', 5, w=.3)
    for i in range(heads): p = P(x0 + (x1 - x0) * (i + .5) / heads); z.sprinkler(p[0], p[2], y - r * .6)
@zone
def home_stock(z):
    """where the rooms go when nobody wants them any more: the walls of other years lean here, paper outside"""
    y = z.y; ways = sbox(5.3, -36, 7.4, -27); stockroom(z, 'mat_block_stone', extra=[(sbox(5.2, -36, 5.28, -27), 'mat_metalpaint_yellow'), (sbox(7.12, -36, 7.2, -33.2), 'mat_metalpaint_yellow')])
    beams(z, (-1.5, 2.6, 5.4), d=.3); battens(z, 70, drop=.42, along='x', dead=(1,)); z.duct(-4.6, -35.0, 8.6, -35.0, y + 3.62, .55, .42); sprinkpipe(z, -30.6, -4.8, 8.8, y + 3.95, 4)
    # leaning sets: every one a wall of a room that stood upstairs once
    papers = [('mat_wall_ochre', None), ('mat_wall_rosepaper', BONE), ('mat_wall_bottle', None), (BONE, 'mat_wall_slate'), ('mat_wall_rust', 'mat_wall_straw'), ('mat_wall_oxblood', None), ('mat_wallpaper_mom', None)]
    with z.at(z.on('s', 7.55)):
        for i, (m, m2) in enumerate(papers):
            w = (2.5, 2.2, 2.4, 1.9, 2.3, 2.05, 1.5)[i]; h_ = (2.4, 2.4, 2.4, 2.4, 2.1, 2.4, 2.0)[i]; o = (0, .1, -.08, .22, .05, -.18, -.35)[i]; f = .16 + i * .085; an = 6 + i * 1.1
            with z.at(T(o, 0, f + .16), RX(-an)):
                z.box(-w / 2, 0, -.045, w / 2, h_, 0, OAK, b=.003, skip='+z', w=.4); r_ = sbox(-w / 2 + .004, .004, w / 2 - .004, h_ - .004); z.partition(r_, [(sbox(-w / 2 + k * .24, 0, -w / 2 + k * .24 + .12, h_), m2) for k in range(int(w / .24) + 1)] if m2 else [], m, '+z', .001)
                if i == 5: z.flat(sbox(-.5, .95, .5, 1.75), '+z', .002, 'mat_wall_rust'); line(z, 'ROOM 6, 1998', .07, .3, BONE, .4, d=.002)
                if i == 6: line(z, 'ROOM 11', .06, 1.72, 'mat_metalpaint_black', .2, d=.003)
                if i in (1, 3): z.extrude(sbox(-w / 2 + .3, 1.05, -w / 2 + 1.0, 1.9).difference(sbox(-w / 2 + .36, 1.11, -w / 2 + .94, 1.84)), 0, .03, 'mat_trim', bevel=.005)
        None
    b = z.xp((7.55, 0, 0)); z.col(6.25, y, -28.05, 8.85, y + 2.3, -27.12)
    with z.at(z.on('n', 5.0)): plate(z, 'TO THE HOUSES', y=2.3)
    stencil(z, 'e', -31.4, 'RETURNS', .34)
    with z.at(z.on('n', 7.95)): z.extrude(sbox(-.5, 1.1, .5, 1.95), 0, .02, 'mat_osb', bevel=.004); [z.flat(affinity.rotate(sbox(-.42 + (i % 4) * .215, 1.2 + (i // 4) * .35, -.42 + (i % 4) * .215 + .16, 1.2 + (i // 4) * .35 + .24), (i * 37 % 7) - 3), '+z', .0205, 'mat_paper' if i % 3 else 'mat_paper_yellow', w=.4) for i in range(8)]
    # hatch of the goods slide down to the toys
    x, zz = 4.3, -32.0; z.box(x - .86, y, zz - .86, x + .86, y + .006, zz + .86, 'mat_metalpaint_yellow', b=.002, skip='-y'); z.box(x - .76, y + .004, zz - .76, x + .76, y + .012, zz + .76, 'mat_diamond', b=.003, skip='-y'); z.box(x - .004, y + .012, zz - .75, x + .004, y + .0125, zz + .75, 'mat_plastic_black', b=0, skip='-y', w=.3); [z.tube([(x + q, y + .012, zz - .1), (x + q, y + .03, zz - .08), (x + q, y + .03, zz + .08), (x + q, y + .012, zz + .1)], .007, 'mat_steel', 6, w=.3) for q in (-.1, .1)]
    safety(z)
@zone
def toys_stock(z):
    """the slide: cartons came down it from the first floor for thirty years. It still ends in the dark up there"""
    stockroom(z, 'mat_block_ochre', 'mat_vct_olive', extra=[(circle(4.3, -32.0, 1.35, 32), 'mat_concrete_floor')]); battens(z, 78, drop=.4, along='x'); y = z.y
    cx, cz, r1, r0 = 4.3, -32.0, .78, .11; turns = 1.62; N = 58; top, bot = z.top + .05, .78; a0 = -90
    pt = lambda t, r, up=0.: (cx + r * math.cos(math.radians(a0 + 360 * turns * t)), y + top - (top - bot) * t + up, cz + r * math.sin(math.radians(a0 + 360 * turns * t)))
    tri = lambda f, g: [q for i in range(N) for q in ([f(i / N), g(i / N), g((i + 1) / N)], [f(i / N), g((i + 1) / N), f((i + 1) / N)])]
    def sheet(f, g, m, w=1.): t = A(tri(f, g)); z.add(t, m, w=w); z.add(t[:, ::-1], m, w=w * .6)
    sheet(lambda t: pt(t, r0, .05), lambda t: pt(t, r1, 0), 'mat_steel'); sheet(lambda t: pt(t, r1, 0), lambda t: pt(t, r1 + .03, .3), 'mat_metalpaint_bottle'); z.tube([pt(i / N, r1 + .03, .3) for i in range(N + 1)], .014, 'mat_steel', 7, w=.5)
    z.tube([(cx, y, cz), (cx, z.top, cz)], r0, 'mat_metalpaint_bottle', 18); z.box(cx - .2, y, cz - .2, cx + .2, y + .02, cz + .2, 'mat_steel', b=.004)
    for t in (.36, .62, .9): p, q = pt(t, r1 + .02, -.02), pt(t, r0, -.12); z.tube([p, q], .018, 'mat_metalpaint_bottle', 6, w=.4)
    e = A(pt(1, (r0 + r1) / 2, 0)); an = math.radians(a0 + 360 * turns); d = A([-math.sin(an), 0, math.cos(an)]); n = A([math.cos(an), 0, math.sin(an)])      # the table at the end
    c = e + d * .55; [z.tube([tuple(A([c[0], y, c[2]]) + n * s_ * .3 + d * q), tuple(A([c[0], y + .72, c[2]]) + n * s_ * .3 + d * q)], .018, 'mat_metalpaint_bottle', 8, w=.5) for s_ in (-1, 1) for q in (-.35, .45)]
    with z.at(frame((c[0], y + .72, c[2]), n, (0, 1, 0))): z.box(-.36, 0, -.55, .36, .03, .55, 'mat_steel', b=.006)
    for k in range(7): q = A([c[0], y + .765, c[2]]) + d * (-.48 + k * .16); z.tube([tuple(q - n * .33), tuple(q + n * .33)], .02, 'mat_steel', 9, w=.4)
    z.box(cx - .95, z.top - .12, cz - .95, cx + .95, z.top, cz + .95, 'mat_metalpaint_bottle', b=.01, skip='+y'); z.flat(circle(cx, cz, .8, 28), '-y', z.top - .121, 'mat_plastic_black', w=.4); z.col(cx - .82, y, cz - .82, cx + .82, z.top, cz + .82)
    with z.at(z.on('n', 5.3 - 2.6)): line(z, 'KEEP HANDS CLEAR', .085, 1.98, 'mat_metalpaint_oxblood', .1); line(z, 'WAIT FOR THE BELL', .05, 1.86, 'mat_metalpaint_oxblood', .1)
    with z.at(z.on('n', 5.45), T(0, 2.55, 0)): z.box(-.09, -.09, 0, .09, .09, .05, 'mat_metalpaint_grey', b=.01)
    with z.at(z.on('n', 5.45), T(0, 2.55, .05), RX(90)): z.lathe([(.0, .075), (.04, .07), (.075, .045), (.09, .01), (.088, 0)], 'mat_metalpaint_red', 20)
    sprinkpipe(z, -29.2, -.8, 8.8, 3.85, 3); z.pipe([(-.7, 0, -32.7), (-.7, 4.4, -32.7)], .055, 'mat_metalpaint_grey', 1.4); stencil(z, 's', 7.2, 'TOYS', .42, 1.7, 'mat_metalpaint_oxblood')
    z.vent('e', -28.6, 2.9, .7, .4); z.vent('w', -29.2, 2.9, .7, .4); safety(z)
@zone
def staff_room(z):
    """the clock that stamped everybody in and out. Ninety-six cards are in OUT. Eight are still in IN"""
    y = z.y; hc = 2.95; z.floor('mat_vct_stone', [(sbox(9, -33, 19, -32.4), 'mat_vct_olive'), (sbox(9, -27.6, 19, -27), 'mat_vct_olive'), (sbox(9, -33, 9.6, -27), 'mat_vct_olive'), (sbox(18.4, -33, 19, -27), 'mat_vct_olive')]); z.walls([(0, z.h, 'mat_wall_stone'), (0, 1.12, 'mat_wall_bottle'), (1.12, 1.16, 'mat_wall_oxblood')], casing='mat_metalpaint_bottle'); z.skirting('mat_rubber', .11, .014); z.ceil('mat_ceil_tile', y=y + hc, shapes=z.stains(3, 2))
    for i, (x, _, zz) in enumerate(fittings('staff_room')):
        g = lambda v: round((v - .3) / .6) * .6 + .3; z.troffer(g(x) + .3, g(zz), 1.2, .6, y + hc, 64, 'emi_panel_warm', '#fff0d2', 'mat_enamel_stone', True)
    z.services(y + hc, air=5.0)
    with z.at(z.on('s', 16.4)):      # time clock between two racks
        for s_, nm in ((-1, 'OUT'), (1, 'IN')):
            z.box(s_ * .78 - .42, .82, 0, s_ * .78 + .42, 2.02, .035, 'mat_metalpaint_bottle', b=.006); line(z, nm, .11, 2.08, 'mat_wall_oxblood', s_ * .78)
            r = random.Random(nm)
            for i in range(4):
                for j in range(12):
                    x = s_ * .78 - .3 + i * .2; h_ = .87 + j * .092; full = (s_ < 0) if not (i == 3 and j in (2, 7)) else False; full = full or (s_ > 0 and (i, j) in ((0, 11), (0, 10), (0, 9), (0, 8), (0, 7), (0, 6), (0, 5), (3, 1)))
                    z.box(x - .088, h_, .035, x + .088, h_ + .045, .062, 'mat_enamel_stone', b=0, skip='-z-y', w=.4)
                    if full: z.box(x - .078, h_ + .01, .042, x + .078, h_ + .085 + r.uniform(-.006, .012), .046, 'mat_paper_yellow' if (i, j) != (3, 1) else 'mat_paper', b=0, skip='-z-y', w=.4)
        z.box(-.19, 1.12, 0, .19, 1.62, .2, 'mat_enamel_brown', b=.02); z.extrude(circle(0, 1.46, .115, 28), .2, .212, 'mat_brass', bevel=.004); z.flat(circle(0, 1.46, .098, 28), '+z', .2125, 'mat_paper'); [z.flat(affinity.rotate(sbox(-.004, 1.46 + .076, .004, 1.46 + .092), 30 * k, origin=(0, 1.46)), '+z', .213, 'mat_plastic_black', w=.2) for k in range(12)]
        for ln, w_, an in ((.05, .006, -100), (.078, .004, 0)): z.flat(affinity.rotate(sbox(-w_, 1.46 - .01, w_, 1.46 + ln), an, origin=(0, 1.46)), '+z', .2135, 'mat_plastic_black', w=.2)
        z.box(-.09, 1.17, .2, .09, 1.26, .23, 'mat_steel', b=.006); z.flat(sbox(-.07, 1.21, .07, 1.217), '+z', .2305, 'mat_plastic_black', w=.2); z.trunking([(0, 1.62, .02), (0, hc, .02)], .03)
    with z.at(z.on('n', 13.4)): line(z, 'LAST ONE OUT', .22, 2.12, 'mat_wall_oxblood', .2, 'serif'); line(z, 'TURNS OFF THE LIGHT', .1, 1.93, 'mat_wall_oxblood', .2, 'serif')
    with z.at(z.on('w', -30.6)): z.flat(sbox(-1.35, 1.2, 1.35, 1.7), '+z', .003, 'mat_glaze_cream'); cabinet(z, -1.3, .1, 1.72, 2.32, .32, 3, 'mat_enamel_stone', 'mat_steel')
    with z.at(z.on('e', -29.0)): [z.extrude(affinity.rotate(sbox(-.13, 1.3 + k * .0, .13, 1.62), -2), 0, .004, 'mat_paper') for k in (0,)]; line(z, 'SMILE', .05, 1.5, 'mat_wall_oxblood', 0, d=.0045); line(z, 'IT IS THE LAST DAY', .018, 1.44, 'mat_plastic_black', 0, d=.0045)
    with z.at(z.on('n', 10.4)): z.extrude(rrect(-.42, 1.25, .42, 1.95, .01).difference(rrect(-.38, 1.29, .38, 1.91, .01)), 0, .02, 'mat_metalpaint_grey', bevel=.004); z.flat(sbox(-.38, 1.29, .38, 1.91), '+z', .004, 'mat_hessian'); [z.flat(affinity.rotate(sbox(-.33 + (i % 4) * .17, 1.35 + (i // 4) * .27, -.33 + (i % 4) * .17 + .13, 1.35 + (i // 4) * .27 + .19), (i * 53 % 9) - 4), '+z', .0055 + i * .0002, 'mat_paper', w=.4) for i in range(7)]
    z.vent('e', -32.0, 2.35, .7, .35); outl = [(12.9, 's'), (18.2, 's')]; [(z.stack.append(z.stack[-1] @ z.on(sd, x)), outlet(z, 0), z.stack.pop()) for x, sd in outl]
    with z.at(z.on('s', 13.3 - .15)): switch(z, .0, 1.35)
    safety(z, y + hc)
# =================================================================== corridors
def portal(z, x, leaves=(('s', 1),), w=2.12, h=2.32, skin='mat_metalpaint_grey', dado='mat_block_slate'):
    """a smoke stop: a slice of wall across the corridor. Its doors are hooked open, one leaf of most pairs has been gone for years"""
    x0, z0, x1, z1 = z.i; y = z.y; m = (z0 + z1) / 2; a, b = m - w / 2, m + w / 2; t = .1
    reg = sbox(z0, y, z1, z.top).difference(sbox(a, y - 1, b, y + h))
    for pl, k in (('+x', x + t), ('-x', x - t)): z.partition(reg, [(sbox(z0, y, z1, y + 1.2), dado), (sbox(z0, y + 1.2, z1, y + 1.25), 'mat_metalpaint_ochre')], 'mat_brick_paint', pl, k)
    for q, pl in ((a, '+z'), (b, '-z')): z.box(x - t - .015, y, q - .03 if pl == '+z' else q - .012, x + t + .015, y + h, q + .012 if pl == '+z' else q + .03, skin, b=.006, skip='-y+y')
    z.box(x - t - .015, y + h - .012, a - .03, x + t + .015, y + h + .05, b + .03, skin, b=.006)
    z.col(x - t, y, z0, x + t, z.top, a); z.col(x - t, y, b, x + t, z.top, z1); z.col(x - t, y + h, a, x + t, z.top, b)
    for sd, s_ in leaves:
        lw = w / 2 - .02; q = a - .03 if sd == 'n' else b + .03; zc = z0 + .11 if sd == 'n' else z1 - .11; xa, xb = sorted((x + s_ * (t + .03), x + s_ * (t + .03 + lw))); z.box(xa, y + .012, zc - .022, xb, y + h - .02, zc + .022, skin, b=.004); f = 1 if sd == 'n' else -1; xm = (xa + xb) / 2
        z.box(xm - .13, y + 1.25, zc + f * .0222, xm + .13, y + 1.85, zc + f * .024, 'mat_plastic_black', b=0, w=.3); z.box(xa + .05, y + .06, zc + f * .022, xb - .05, y + .36, zc + f * .0245, 'mat_steel', b=.001, w=.6)
        z.tube([(xa + .12, y + 1.02, zc + f * .075), (xb - .12, y + 1.02, zc + f * .075)], .016, 'mat_steel', 8, w=.5); [z.tube([(u, y + 1.02, zc + f * .02), (u, y + 1.02, zc + f * .075)], .012, 'mat_steel', 6, w=.4) for u in (xa + .16, xb - .16)]
        z.col(xa, y, min(zc - .022, zc + f * .08), xb, y + h, max(zc + .022, zc + f * .08))
def corr(z, bays, lampmat, names, power=60, dead=(), pipe='n', floorline='mat_metalpaint_ochre'):
    """service corridor along x. bays = (x0, x1, dado): each stretch wears the colour of the shop in front of it"""
    x0, z0, x1, z1 = z.i; y = z.y; h = z.h
    def side(sd):
        if sd in 'ns': return 'mat_brick_paint', [(sbox(a, 0, b, 1.2), m) for a, b, m in bays] + [(sbox(x0 - 1, 1.2, x1 + 1, 1.25), 'mat_metalpaint_ochre')] + [(sbox(b - .035, 0, b + .035, 2.6), 'mat_metalpaint_ochre') for a, b, m in bays[:-1]]
        return 'mat_brick_paint', [(sbox(-60, 0, 60, 1.2), bays[0 if sd == 'w' else -1][2]), (sbox(-60, 1.2, 60, 1.25), 'mat_metalpaint_ochre')]
    r = random.Random(z.rid); patch = []
    for i in range(int((x1 - x0) / 4.5)): x = x0 + r.uniform(0, x1 - x0); a = r.uniform(.4, 1.3); patch.append((sbox(x - a, z0 + r.uniform(.6, 1.2), x + a, z0 + r.uniform(1.4, 2.3)), 'mat_concrete_wet' if i % 3 else 'mat_concrete'))
    z.floor('mat_concrete_floor', patch + [(sbox(x0, z0 + 1.0, x1, z0 + 1.06), floorline)]); shell(z, side, 'mat_metalpaint_grey'); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete')
    z.rail('mat_wood_black', .42, [(0, 0), (.035, .01), (.042, .03), (.042, .11), (.035, .13), (0, .14)], .0)      # bumper of timber at the height of a trolley
    F = sorted(fittings(z.rid)); xs = [(a[0] + b[0]) / 2 for a, b in zip(F[:-1], F[1:])]
    for i, (x, _, zz) in enumerate(F): z.tube_lamp(x, zz, 1.3, z.top, power, 'x', .14, i in dead, TUBE)
    beams(z, xs[::2], d=.42, w=.32)
    # one bundle of pipe on brackets, one duct, both pass under the beams
    zp = z0 + .17 if pipe == 'n' else z1 - .17; s_ = 1 if pipe == 'n' else -1; y0 = y + 3.28; zd = z1 - .36 if pipe == 'n' else z0 + .36
    for o, dy, r_, m in ((0, .5, .057, 'mat_metalpaint_red'), (.02, .27, .04, 'mat_metalpaint_grey'), (.0, .1, .032, 'mat_rust'), (.19, .1, .045, 'mat_metalpaint_bottle')):
        z.tube([(x0, y0 + dy, zp + s_ * o), (x1, y0 + dy, zp + s_ * o)], r_, m, 9, w=.6)
    n = int((x1 - x0) / 2.6)
    for i in range(n): x = x0 + (x1 - x0) * (i + .5) / n; z.box(x - .02, y0 - .0, zp - s_ * .17, x + .02, y0 + .04, zp + s_ * .3, 'mat_darkmetal', b=0, w=.4); z.box(x - .02, y0, zp - s_ * .15, x + .02, y0 + .6, zp - s_ * .11, 'mat_darkmetal', b=0, w=.4)
    z.duct(x0, zd, x1, zd, y + 3.42, .5, .34, joint=1.5)
    for i in range(max(2, int((x1 - x0) / 9))): x = x0 + (x1 - x0) * (i + .6) / max(2, int((x1 - x0) / 9)); z.valve((x, y0 + .27, zp + s_ * .06), 'z', .075, 'mat_metalpaint_red')
    z.trunking([(x0, y + 2.95, z1 - .03 if pipe == 'n' else z0 + .03), (x1, y + 2.95, z1 - .03 if pipe == 'n' else z0 + .03)], .07, .05, 'mat_metalpaint_grey')
    for sd, x, txt in names:
        lit = any(e['kind'] == 'door' and mine(z, e['pos'], e['storey'], .01) and abs(e['pos'][0] - x) < .9 and (abs(e['pos'][2] - z1) < .3) == (sd == 's') for e in L['safety']['exit_signs'])
        with z.at(z.on(sd, x)): plate(z, txt, y=2.53 if lit else 2.27)
    safety(z)
    for d_, v in L['doors'].items():      # kick marks: a plate of steel on the wall beside every double door
        pass
def bump(z, sd, v, w=1.2): 
    with z.at(z.on(sd, v)): z.box(-w / 2, .12, 0, w / 2, .4, .004, 'mat_steel', b=.001)
@zone
def svc_g_n(z):
    """behind the shops of the ground floor. At the back door of Bellamy's stood the glass in which the staff looked at itself before it went on"""
    corr(z, [(-19, -7.05, 'mat_block_oxblood'), (-7.05, 12.7, 'mat_block_ochre'), (12.7, 31, 'mat_block_slate')], None, (('s', -12.6, "BELLAMY'S"), ('s', 2.4, 'TOY KINGDOM'), ('s', 27.7, 'VOLTHOUSE'), ('n', 4, 'TOYS, STOCK'), ('n', 14, 'STAFF')), 66, dead=(2, 5)); portal(z, -7.05, (('s', -1),), dado='mat_block_oxblood'); portal(z, 12.7, (('s', 1), ), dado='mat_block_slate'); portal(z, 25.2, (('s', -1), ('n', -1)), dado='mat_block_slate')
    with z.at(z.on('s', -10.6)):
        z.flat(sbox(-.42, .64, .42, 2.02), '+z', .002, 'mat_wall_cream'); [z.extrude(circle(a, b, .016, 10), 0, .012, 'mat_brass', bevel=.003) for a in (-.36, .36) for b in (.7, 1.96)]; line(z, 'LOOK AT YOURSELF.', .1, 2.24, 'mat_metalpaint_black', 0, 'serif'); line(z, 'THEY WILL.', .1, 2.09, 'mat_metalpaint_black', 0, 'serif')
        z.flat(Polygon([(-.42, .64), (-.2, .64), (-.29, .76), (-.42, .98)]), '+z', .004, 'mat_chrome')      # one corner of it stayed
    stencil(z, 'n', -4.0, 'REAR 1', .5, 1.62, 'mat_metalpaint_black'); stencil(z, 'n', 19.0, 'KEEP CLEAR', .32, 1.62, 'mat_metalpaint_black'); stencil(z, 's', 20.5, 'EXIT', .5, 1.6, 'mat_metalpaint_green')
    with z.at(z.on('s', 20.5)): paint(z, Polygon([(-1.05, 1.92), (-1.35, 1.92), (-1.35, 2.08), (-1.75, 1.84), (-1.35, 1.6), (-1.35, 1.76), (-1.05, 1.76)]), 'mat_metalpaint_green')
    with z.at(z.on('n', 7.6)): z.box(-.55, .95, 0, .55, 1.95, .16, 'mat_metalpaint_grey', b=.01); [z.box(-.53 + k * .36, .98, .16, -.2 + k * .36, 1.92, .17, 'mat_metalpaint_grey', b=.004) for k in range(3)]; z.trunking([(0, 1.95, .04), (0, 2.95, .04)], .08, .05, 'mat_metalpaint_grey')
@zone
def svc_f_n(z):
    """behind the cinema, the playhouse and the arcade. The letters for the sign over the foyer live here"""
    corr(z, [(-26, -7.6, 'mat_block_oxblood'), (-7.6, 9.6, 'mat_block_bottle'), (9.6, 31, 'mat_block_slate')], None, (('s', -14, 'STARLITE'), ('s', -2, 'PLAYHOUSE'), ('s', 27.6, 'GALAXY'), ('n', -13, "BELLAMY'S HOME"), ('n', 5, 'BEDS, STOCK')), 66, dead=(3, 7)); portal(z, -7.6, (('s', -1),), dado='mat_block_oxblood'); portal(z, 9.6, (('n', -1), ), dado='mat_block_bottle'); portal(z, 24.4, (('s', -1),), dado='mat_block_slate')
    with z.at(z.on('s', -19.2)):      # rack of black letters, four rows, one letter of each kind missing where the title of tonight took it
        z.box(-1.9, .92, 0, 1.9, 2.42, .03, 'mat_osb', b=.004)
        for j in range(4): z.box(-1.9, .94 + j * .37, .03, 1.9, .965 + j * .37, .12, OAK, b=.003); z.box(-1.9, .965 + j * .37, .105, 1.9, 1.0 + j * .37, .12, OAK, b=.003, w=.4)
        r = random.Random(1996); rows = ('AAAABBCCDDDEEEEEEFFGG', 'HHHIIIIJKKLLLMMNNNOOOO', 'PPQRRRRSSSSTTTTUUVW', 'WXYYZ1122334567899')
        for j, tx in enumerate(rows[::-1]):
            x = -1.84
            for c in tx:
                t, w = font.outline(c, .24, 'sans')
                if r.random() > .2: z.extrude(affinity.translate(affinity.rotate(t, r.uniform(-4, 3), origin=(0, 0)), x + w / 2, .972 + j * .37), .05, .058, 'mat_plastic_black', wside=.2, wface=.6)
                x += w + .035
                if x > 1.75: break
        line(z, 'PUT THEM BACK', .07, 2.5, 'mat_metalpaint_black', 0)
    stencil(z, 'n', -6.6, 'REAR 2', .5, 1.62, 'mat_metalpaint_black'); stencil(z, 'n', 20.0, 'KEEP CLEAR', .32, 1.62, 'mat_metalpaint_black'); stencil(z, 's', 12.5, 'QUIET', .4, 1.62, 'mat_metalpaint_oxblood')
    for d_ in ('rear_fire_stair',):      # the way out that was: a door frame with a sheet of steel over it
        q = L['sealed_exits'].get(d_) if isinstance(L['sealed_exits'], dict) else next((e for e in L['sealed_exits'] if e.get('id') == d_), None)
        if q: sealed(z, 'e', q['pos'][2], q.get('w', 1.6), q.get('h', 2.1), 'HSS 3/7')
def sealed(z, sd, v, w, h, txt):
    with z.at(z.on(sd, v)):
        z.extrude(sbox(-w / 2 - .1, 0, w / 2 + .1, h + .1).difference(sbox(-w / 2, -1, w / 2, h)), 0, .04, 'mat_metalpaint_green', bevel=.006); z.box(-w / 2 - .04, .03, .03, w / 2 + .04, h - .02, .046, 'mat_steel', b=.003); [z.sphere(a, b, .046, .013, 'mat_steel', 6, 4, w=.2) for a in (-w / 2, w / 2) for b in np.arange(.15, h - .1, .28)]
        [z.sphere(a, b, .046, .013, 'mat_steel', 6, 4, w=.2) for a in np.arange(-w / 2 + .25, w / 2 - .1, .28) for b in (.1, h - .09)]; t, tw = font.text(txt, .13, .2); z.flat(affinity.translate(t, .1, 1.5), '+z', .0465, 'mat_metalpaint_black', w=.4)
@zone
def svc_b_n(z):
    """the corridor behind the stage. Eight hooks at the height of children, beside the door with the red lamp"""
    y = z.y; corr(z, [(-31, -22, 'mat_block_slate'), (-22, -3.2, 'mat_block_oxblood'), (-3.2, 11, 'mat_block_bottle')], None, (('s', -27, 'FIGURES'), ('s', -9.35, 'STAGE'), ('n', -10, 'WORKSHOP'), ('n', -20, 'LAUNDRY'), ('n', 2, 'COSTUMES'), ('n', 9.5, 'COSTUMES')), 64, dead=(2,), floorline='mat_metalpaint_cream'); portal(z, -22, (('s', -1),), dado='mat_block_slate'); portal(z, -3.2, (('s', 1), ), dado='mat_block_bottle')
    with z.at(z.on('s', -9.35)):
        z.box(-.42, 2.62, 0, .42, 2.86, .13, 'mat_metalpaint_black', b=.012); z.flat(rrect(-.38, 2.655, .38, 2.825, .015), '+z', .1305, 'mat_vinyl_oxblood'); line(z, 'WE ARE ON', .1, 2.69, 'mat_plastic_cream', 0, 'sans', .131)
    with z.at(z.on('s', -6.6)):      # hooks
        z.box(-1.5, 1.02, 0, 1.5, 1.16, .025, OAK, b=.005); line(z, 'CAST', .16, 1.42, 'mat_metalpaint_black', -1.05)
        for i in range(8):
            x = -1.31 + i * .375; z.tube([(x, 1.1, .025), (x, 1.09, .075), (x, 1.12, .095)], .007, 'mat_brass' if i == 7 else 'mat_darkmetal', 7, w=.5); z.tube([(x, 1.07, .025), (x, 1.045, .055), (x, 1.06, .07)], .006, 'mat_brass' if i == 7 else 'mat_darkmetal', 7, w=.4)
            z.flat(rrect(x - .075, 1.2, x + .075, 1.255, .004), '+z', .0025, 'mat_paper_yellow' if i < 7 else 'mat_paper', w=.4); t, w = font.outline(str(i + 1), .035, 'sansb'); z.flat(affinity.translate(t, x - .055, 1.21), '+z', .003, 'mat_plastic_black', w=.3)
            if i < 7: z.flat(sbox(x - .03, 1.215, x + .055, 1.24), '+z', .003, 'mat_metalpaint_black' if i % 2 else 'mat_wall_grime', w=.3)
    stencil(z, 'n', -14.6, 'BACKSTAGE', .4, 1.62, 'mat_metalpaint_black'); stencil(z, 'n', -23.5, 'NO TALKING', .28, 1.66, 'mat_metalpaint_oxblood'); stencil(z, 's', 7.5, 'WAIT HERE', .3, 1.62, 'mat_metalpaint_black')
    with z.at(T(0, y + .0022, 0)): [z.flat(affinity.translate(affinity.rotate(sbox(-.09, -.022, .09, .022).union(sbox(-.022, -.09, .022, .09)), 0), x, zz), '+y', 0, 'mat_paper_yellow', w=.3) for x, zz in ((-8.2, -25.0), (-7.6, -25.3), (-7.0, -25.0), (-6.4, -25.3), (-5.8, -25.0), (-5.2, -25.3), (-4.6, -25.0))]
# =================================================================== below: his workshop, the laundry, the costumes
@zone
def workshop(z):
    """display workshop. Every tool has its outline on the wall, painted by somebody with patience. Three outlines are not tools"""
    y = z.y; xl = -17.6; n_, s_ = z.i[1], z.i[3]
    lau = sbox(-24, -36, xl, -26); drain = circle(-21.4, -31.2, 1.25, 28)
    def side(sd):
        if sd in 'ns': return 'mat_brick_paint', [(sbox(-30, 0, xl, 2.05), 'mat_glaze_bone'), (sbox(-30, 2.05, xl, 2.15), 'mat_glaze_bottle'), (sbox(xl, 0, 0, 1.2), 'mat_block_oxblood'), (sbox(xl, 1.2, 0, 1.25), 'mat_metalpaint_ochre')]
        return ('mat_brick_paint', [(sbox(-60, 0, 60, 2.05), 'mat_glaze_bone'), (sbox(-60, 2.05, 60, 2.15), 'mat_glaze_bottle')]) if sd == 'w' else ('mat_brick_paint', [(sbox(-60, 0, 60, 1.2), 'mat_block_oxblood'), (sbox(-60, 1.2, 60, 1.25), 'mat_metalpaint_ochre')])
    z.floor('mat_concrete_floor', [(lau, 'mat_epoxy_red'), (sbox(-23, -33.2, -20.9, -29.4), 'mat_concrete_wet'), (drain, 'mat_concrete_wet'), (circle(-21.4, -31.2, .11, 16), 'mat_steel'), (sbox(xl - .04, -36, xl + .04, -26), 'mat_metalpaint_ochre'), (sbox(-13.6, -34, -8.6, -33.2), 'mat_rubber'), (sbox(-11.0, -31.9, -10.4, -29.9), 'mat_concrete')] + [(affinity.rotate(sbox(x - a - .07, q - b - .07, x + a + .07, q + b + .07).difference(sbox(x - a, q - b, x + a, q + b)), an), m) for x, q, a, b, an, m in ((-7.6, -29.2, .55, .4, 8, 'mat_enamel_oxblood'), (-7.3, -29.5, .3, .62, -12, 'mat_enamel_cream'), (-14.6, -29.6, .7, .45, 4, 'mat_enamel_bottle'), (-16.4, -32.1, .4, .4, 31, 'mat_enamel_ochre'), (-12.2, -28.6, .24, .5, -5, 'mat_enamel_cream'))])      # edges of paint round boards that are long gone
    shell(z, side, 'mat_metalpaint_grey'); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete'); beams(z, (-17.6, -13.2, -8.9), d=.4, w=.32)
    for i, (x, _, zz) in enumerate(fittings('workshop')): z.tube_lamp(x, zz, 1.3, z.top, 60, 'x', .75 if x > xl else .4, i == 3, TUBE)
    for x in (-11.6,): z.dome_lamp(x, y + 2.3, -33.9, .2, 34, 'mat_metalpaint_bottle', 1.7, WARM, angle=120)      # the lamp over his bench
    # shadow board over the benches
    with z.at(z.on('n', -11.1)):
        W_ = 2.75; z.box(-W_, 1.72, 0, W_, 3.35, .03, 'mat_enamel_bottle', b=.005); z.extrude(sbox(-W_ - .05, 1.67, W_ + .05, 3.4).difference(sbox(-W_, 1.72, W_, 3.35)), 0, .045, OAK, bevel=.005)
        for i in range(int(2 * W_ / .3)): 
            for j in range(5): z.flat(circle(-W_ + .15 + i * .3, 1.85 + j * .32, .004, 6), '+z', .0303, 'mat_plastic_black', w=.1)
        cap = lambda *p, r=.02: LineString(p).buffer(r); u = unary_union
        saw = Polygon([(0, .02), (.44, .06), (.44, .12), (0, .17)]).union(rrect(-.13, .02, .02, .17, .03).difference(rrect(-.1, .055, -.03, .135, .02))); ham = u([cap((0, 0), (0, .3), r=.013), rrect(-.09, .28, .07, .33, .01)]); shears = u([cap((-.05, .02), (.03, .34), r=.014), cap((.05, .02), (-.03, .34), r=.014), circle(-.06, 0, .045, 14).difference(circle(-.06, 0, .026, 12)), circle(.06, 0, .045, 14).difference(circle(.06, 0, .026, 12))])
        plier = u([cap((-.03, 0), (-.012, .14), (.012, .24), r=.012), cap((.03, 0), (.012, .14), (-.012, .24), r=.012)]); driver = u([cap((0, 0), (0, .09), r=.018), cap((0, .09), (0, .26), r=.006)]); square_ = u([sbox(0, 0, .03, .32), sbox(0, 0, .22, .03)]); brush = u([cap((0, 0), (0, .16), r=.011), rrect(-.035, .16, .035, .27, .008)]); clamp = LineString([(0, 0), (0, .36), (.16, .36), (.16, .28)]).buffer(.014).union(LineString([(0, .06), (.16, .06), (.16, .2)]).buffer(.012))
        needle = cap((0, 0), (0, .3), r=.006).union(circle(0, .31, .014, 10).difference(circle(0, .312, .006, 8))); hand = u([rrect(-.045, 0, .045, .12, .02)] + [cap((q, .1), (q * 1.5, e_), r=.0105) for q, e_ in ((-.034, .2), (-.011, .225), (.012, .22), (.034, .19))] + [cap((.04, .04), (.085, .11), r=.012)]); face = ellipse(0, .16, .11, .15, 28)
        items = [(saw, -2.45, 2.95, 0), (saw, -1.75, 2.95, 0), (ham, -1.02, 2.9, 1), (ham, -.72, 2.9, 0), (shears, -.35, 2.88, 0), (shears, .0, 2.88, 1), (square_, .3, 2.9, 1), (clamp, .72, 2.88, 1), (clamp, 1.05, 2.88, 1), (clamp, 1.38, 2.88, 0), (face, 1.95, 2.86, 0), (face, 2.35, 2.86, 0)] + [(driver, -2.5 + k * .16, 2.42, k % 3 != 1) for k in range(7)] + [(plier, -1.2 + k * .2, 2.42, k != 2) for k in range(4)] + [(brush, -.25 + k * .15, 2.42, k % 2) for k in range(6)] + [(hand, .85, 2.44, 0), (hand, 1.12, 2.44, 0), (needle, 1.5, 2.4, 0), (needle, 1.62, 2.4, 1), (needle, 1.74, 2.4, 1), (face, 2.15, 2.36, 0)] + [(cap((0, 0), (0, .22), r=.014), -2.5 + k * .22, 1.95, k % 4 != 2) for k in range(12)] + [(circle(0, .1, .09 - .01 * k, 20).difference(circle(0, .1, .05 - .006 * k, 16)), .45 + k * .28, 1.92, k % 2) for k in range(5)]
        for g, x, h_, full in items:
            g = affinity.translate(g, x, h_ - 0.0); z.flat(g.buffer(.012).simplify(.002), '+z', .0306, 'mat_enamel_cream', w=.4)
            if full: z.extrude(g.simplify(.0015), .04, .055, 'mat_steel' if x * 7 % 2 < 1 else 'mat_darkmetal', bevel=.002, wside=.3, wface=.4); c = g.centroid; z.tube([(x, g.bounds[3] - .012, .03), (x, g.bounds[3] - .012, .066)], .003, 'mat_steel', 4, w=.2)
    # decorations of thirty-four seasons hang from a rail, cut out of board and painted on one side
    Y = y + 3.12; z.tube([(-16.9, Y, -29.5), (-5.6, Y, -29.5)], .018, 'mat_darkmetal', 8, w=.5); [z.tube([(x, Y, -29.5), (x, z.top, -29.5)], .006, 'mat_steel', 5, w=.3) for x in np.arange(-16.4, -5.6, 1.8)]
    tree = u([Polygon([(-.38 + k * .09, k * .27), (.38 - k * .09, k * .27), (0, .5 + k * .27)]) for k in range(3)] + [sbox(-.06, -.14, .06, .02)]); heart = u([circle(-.2, .5, .22, 20), circle(.2, .5, .22, 20), Polygon([(-.405, .42), (.405, .42), (0, -.05)])]); moon = max(polys(circle(0, .42, .42, 32).difference(circle(.2, .5, .36, 32))), key=lambda q: q.area); egg = ellipse(0, .4, .3, .4, 28); leaf = Polygon([(0, 0), (.3, .3), (.22, .62), (0, .85), (-.22, .62), (-.3, .3)]); flake = u([affinity.rotate(sbox(-.035, -.42, .035, .42), a, origin=(0, 0)) for a in (0, 60, 120)] + [affinity.rotate(LineString([(-.13, .33), (0, .22), (.13, .33)]).buffer(.026), a, origin=(0, 0)) for a in range(0, 360, 60)]); flake = affinity.translate(flake, 0, .42); num = font.outline('34', .8, 'serif')[0]
    r = random.Random(34)
    for i, (g, m, m2) in enumerate(((star(0, .42, .46, 5, .42), 'mat_enamel_ochre', None), (tree, 'mat_enamel_bottle', None), (heart, 'mat_enamel_oxblood', None), (moon, 'mat_enamel_stone', None), (flake, 'mat_enamel_slate', None), (egg, 'mat_enamel_cream', 'mat_enamel_rust'), (num, 'mat_enamel_oxblood', None), (leaf, 'mat_enamel_rust', None), (star(0, .42, .4, 5, .42), 'mat_enamel_cream', None))):
        x = -16.2 + i * 1.22; b = g.bounds[3]; d = r.uniform(.1, .32)
        with z.at(T(x, Y - d - b, -29.5), RY(r.uniform(-38, 38))):
            z.extrude(g, -.009, .009, m, 'mat_osb', bevel=0, back=True, wside=.7)
            if m2: [z.flat(sbox(-.4, q, .4, q + .06).intersection(g.buffer(-.012)), '+z', .0095, m2, w=.4) for q in (.2, .42, .62)]
        for q in (-.09, .09): z.tube([(x + q, Y - d - .08, -29.5), (x + q * .3, Y, -29.5)], .002, 'mat_steel', 4, w=.2)
    # laundry: steam pipe, vents of the machines, a sink, the line with nothing on it
    z.pipe([(-22.6, y + 1.36, -33.0), (-22.6, y + 2.75, -33.0), (-22.6, y + 2.75, -27.3)], .06, 'mat_enamel_stone', 1.2); z.pipe([(-22.75, y + 3.3, -34.8), (-22.75, y + 3.3, -27.2)], .045, 'mat_rust', 1.5); 
    for zz in (-30.2, -31.3, -32.4): z.pipe([(-22.62, y + 1.35, zz), (-22.62, y + 2.4, zz), (-22.62, y + 2.75, zz)], .035, 'mat_metalpaint_grey', .7); z.valve((-22.62, y + 1.75, zz), 'x', .06); z.tube([(-22.72, y + .5, zz + .42), (-22.72, y + .1, zz + .42), (-21.9, y + .03, zz + .3)], .028, 'mat_rubber', 8, w=.5)
    z.duct(-22.55, -34.6, -17.9, -34.6, y + 3.3, .5, .4); z.duct(-18.6, -34.6, -18.6, -27.4, y + 3.3, .45, .38)
    with z.at(z.on('n', -20.6)): z.box(-.48, .5, 0, .48, .88, .52, 'mat_enamel_stone', b=.03); z.flat(sbox(-.4, .06, .4, .46), '+y', .8805, 'mat_darkmetal', w=.4); [z.tube([(q, 1.15, 0), (q, 1.15, .18), (q, 1.09, .2)], .011, 'mat_brass', 8, w=.5) for q in (-.12, .12)]; [z.box(q - .03, 0, .06, q + .03, .52, .12, 'mat_metalpaint_grey', b=.005) for q in (-.4, .4)]; z.tube([(0, .52, .25), (0, .3, .25), (0, .3, 0)], .024, 'mat_steel', 8, w=.5); line(z, 'COLD WATER FIRST', .07, 1.45, 'mat_metalpaint_oxblood', 0)
    z.col(-21.1, y, -34.88, -20.1, y + .9, -34.36) if abs(z.i[1] + 34.88) < .01 else None
    [z.tube([(x, y + 2.35 - .05 * math.sin(math.pi * k / 8), -34.4 + (6.8) * k / 8) for k in range(9)], .0035, 'mat_paper', 5, w=.3) for x in (-19.7, -19.4)]
    [z.box(-19.7 - .008, y + 2.29 - .04 * math.sin(q), -33.4 + q * 1.1, -19.7 + .008, y + 2.37 - .04 * math.sin(q), -33.38 + q * 1.1, OAK, b=0, w=.2) for q in range(5)]
    # a small mirror at the height of somebody who sits, beside the sewing table
    with z.at(z.on('n', -14.55)): z.extrude(circle(0, 1.22, .13, 28).difference(circle(0, 1.22, .112, 28)), 0, .02, 'mat_brass', bevel=.005); z.flat(circle(0, 1.22, .113, 28), '+z', .006, 'mat_chrome', w=.4)
    with z.at(z.on('n', -15.9)): shelf(z, -.6, .6, 1.62, .16); [z.cyl(-.5 + i * .11, 1.645, .08, .028, .09, m, 10, b=.004, w=.4) for i, m in enumerate(('mat_wall_oxblood', 'mat_plastic_yellow', 'mat_plastic_yellow', BONE, 'mat_wall_bottle', 'mat_plastic_yellow', 'mat_metalpaint_black', 'mat_wall_slate', 'mat_plastic_yellow', 'mat_wall_rust'))]
    stencil(z, 's', -14.5, 'DISPLAY', .42, 1.62, 'mat_metalpaint_black'); stencil(z, 's', -7.4, 'MEASURE TWICE', .2, 1.7, 'mat_metalpaint_black')
    with z.at(z.on('s', -21.7)): line(z, 'LAUNDRY', .2, 2.3, 'mat_metalpaint_black', 0)
    sprinkpipe(z, -31.9, -17.2, -5.4, y + 3.5, 4); safety(z)
def bag(z, h=1.25, w=.56, m='mat_cloth_grey', full=True):
    """garment bag on a hanger, local frame: hook at the origin, hangs down"""
    z.tube([(0, 0, 0), (.012, .035, 0), (-.01, .05, 0), (-.028, .035, 0)], .003, 'mat_steel', 5, w=.2); z.tube([(0, 0, 0), (0, -.08, 0)], .003, 'mat_steel', 5, w=.2)
    if not full: z.tube([(-.21, -.15, 0), (0, -.075, 0), (.21, -.15, 0), (-.21, -.15, 0)], .0045, 'mat_steel' if w > .5 else OAK, 5, w=.3); return
    d = .11; O = Polygon([(-w / 2, -h), (w / 2, -h), (w / 2 - .01, -.2), (w / 2 - .06, -.14), (.05, -.07), (-.05, -.07), (-w / 2 + .06, -.14), (-w / 2 + .01, -.2)]); z.extrude(O, -d / 2, d / 2, m, bevel=.03, back=True, wface=.7, wside=.7)
    for q in (-.09, .13): z.quad((q, -h + .02, d / 2 + .001), (q + .012, -h + .02, d / 2 + .012), (q + .02, -.3, d / 2 + .012), (q + .008, -.3, d / 2 + .001), m, two=True, w=.3)
@zone
def costume_store(z):
    """two storeys of clothes on one wall and a ladder on wheels. The upper row hangs at the height where one looks for faces"""
    y = z.y; x0, n_, x1, s_ = z.i; z.floor('mat_vct_olive', [(sbox(-1, -27.9, 11, -27), 'mat_concrete_floor')]); z.walls([(0, z.h, 'mat_brick_paint'), (0, 1.2, 'mat_block_bottle'), (1.2, 1.25, 'mat_metalpaint_ochre')], casing='mat_metalpaint_bottle'); z.skirting('mat_rubber', .1, .012); z.ceil('mat_ceil_concrete'); beams(z, (3.1, 7.0), d=.38, w=.3)
    for i, (x, _, zz) in enumerate(fittings('costume_store')): z.dome_lamp(x, y + 3.2, zz, .24, 40 if i != 2 else 0, 'mat_metalpaint_bottle', z.top - y - 3.2 - .24, '#ffd9a2', angle=130, lit=i != 2)
    a, b = 2.2, 9.9; d = .62; zz = n_ + d / 2 + .03; Yb, Yt = y + 1.98, y + 3.75; BY = 8; w = (b - a) / BY
    for i in range(BY + 1): x = a + i * w; z.box(x - .025, y, n_, x + .025, y + 3.9, n_ + d, 'mat_metalpaint_cream', b=.005)
    for Y in (Yb, Yt): z.tube([(a, Y, zz), (b, Y, zz)], .016, 'mat_steel', 8)
    z.box(a, y + 2.08, n_, b, y + 2.11, n_ + d, 'mat_osb', b=.003); z.box(a, y + 3.9, n_, b, y + 3.93, n_ + d + .02, 'mat_osb', b=.003); z.tube([(a - .1, y + 2.62, n_ + d + .06), (b + .1, y + 2.62, n_ + d + .06)], .016, 'mat_brass', 8, w=.5); [z.tube([(a + i * w, y + 2.62, n_ + d), (a + i * w, y + 2.62, n_ + d + .06)], .01, 'mat_brass', 6, w=.3) for i in range(BY + 1)]
    r = random.Random(8)
    for i in range(BY):
        cx = a + (i + .5) * w
        with z.at(T(cx, y + 2.09, n_ + d)): z.extrude(rrect(-.1, .0, .1, .14, .01), -.003, .008, 'mat_enamel_cream', bevel=.002); t, _ = font.outline(str(i + 1), .085, 'serif'); z.flat(affinity.translate(t, 0, .028), '+z', .0085, 'mat_wall_oxblood', w=.3)
        m = 5 if i != 7 else 1
        for k in range(m):
            x = cx - w / 2 + .12 + (w - .24) * (k + .5) / m + r.uniform(-.03, .03)
            with z.at(T(x, Yt - .016, zz), RY(90 + r.uniform(-14, 14))): bag(z, r.uniform(1.05, 1.42), r.uniform(.46, .58), r.choice(('mat_cloth_grey', 'mat_hessian', 'mat_cloth_cream', 'mat_cloth_black', 'mat_vinyl_bottle', 'mat_cloth_cream')), i != 7)
        for k in range(3 if i not in (4, 5) else 2):      # below only hangers are left
            x = cx + (k - 1) * .24 + r.uniform(-.06, .06)
            with z.at(T(x, Yb - .016, zz), RY(90 + r.uniform(-25, 25))): bag(z, full=False)
    for i in range(BY + 1): z.col(a + i * w - .03, y, n_, a + i * w + .03, y + 3.9, n_ + d)
    lx = 3.7; f = lambda t: (y + .05 + 2.75 * t, n_ + d + .62 - .54 * t)      # ladder on the brass rail
    for q in (-.21, .21): z.tube([(lx + q, f(0)[0], f(0)[1]), (lx + q, f(1)[0], f(1)[1])], .02, OAK, 8); z.sphere(lx + q, y + .045, f(0)[1], .043, 'mat_rubber', 10, 6, w=.3); z.tube([(lx + q, y + 2.62, n_ + d + .06), (lx + q, y + 2.7, n_ + d + .1)], .014, 'mat_brass', 6, w=.4)
    for k in range(1, 9): h_, zq = f(k / 9.); z.box(lx - .21, h_ - .012, zq - .045, lx + .21, h_ + .012, zq + .045, OAK, b=.004, w=.6)
    for x in (a + 1.5 * w, a + 4.5 * w, a + 6.5 * w): z.tube([(x, y + 3.915, n_ + d), (x, y + 3.915, n_ + d + .3), (x, y + 3.86, n_ + d + .33)], .008, 'mat_darkmetal', 6, w=.4); z.dome_lamp(x, y + 3.74, n_ + d + .33, .1, 15, 'mat_metalpaint_bottle', 0, '#ffd9a2', angle=150)
    z.col(lx - .24, y, n_ + d, lx + .24, y + 2.7, n_ + d + .66)
    with z.at(z.on('s', 5.7)): line(z, 'EVERYTHING COMES BACK CLEAN', .16, 1.75, 'mat_metalpaint_black', 0, 'serif')
    with z.at(z.on('e', -33.6)):      # a dressing mirror frame without glass, bulbs round it, two of them left
        z.extrude(sbox(-.62, .95, .62, 2.0).difference(sbox(-.5, 1.07, .5, 1.88)), 0, .05, 'mat_enamel_cream', bevel=.008); z.flat(sbox(-.5, 1.07, .5, 1.88), '+z', .004, 'mat_osb')
        for i, (p, q) in enumerate([(s2 * .56, 1.13 + k * .14) for s2 in (-1, 1) for k in range(6)] + [(-.4 + k * .16, 1.94) for k in range(6)]): z.sphere(p, q, .075 if i in (3, 14) else .056, .03 if i in (3, 14) else .016, 'mat_plastic_cream' if i in (3, 14) else 'mat_brass', 12, 7, w=.3)
        shelf(z, -.62, .62, .84, .3)
    z.duct(-.4, -29.6, 10.7, -29.6, y + 3.45, .5, .36); sprinkpipe(z, -31.8, -.8, 10.8, y + 3.72, 4); z.vent('e', -29.0, 2.9, .7, .4); z.pipe([(10.7, y, -36.7), (10.7, y + 4.2, -36.7)], .055, 'mat_metalpaint_grey', 1.4); safety(z)
