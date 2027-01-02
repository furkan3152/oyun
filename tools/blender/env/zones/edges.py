"""The edges of the building: what lies under it, over it and behind its doors.
car_park park_lobby svc_b_e trailer | cat_ring cat_home plant | roof night_view | first_aid mgmt meter_room
Nobody decorated these rooms. Each one shows what the mall is made of, and each keeps one thing that no customer was meant to see."""
from lib.arch import *
from lib import mats
from .home import safety, wfr, paint, stencil, line, plate, fittings, outlet, switch
from .shops import flight
from .basement import pipes, COOL
Z = {}
def zone(f): Z[f.__name__] = f; return f
mat = mats.mat
mat('mat_slab', 'parkfloor', '#ffffff', 10., 0, .92, 1.); mat('mat_slab_way', 'parkfloor', '#b9c7b0', 10., 0, 1.1, 1.); mat('mat_slab_bay', 'parkbay', '#ffffff', 1., 0, 1., 1.); mat('mat_slab_line', 'paint', '#c6bb9b', 3., 0, .8, 1., nset='parkfloor', mset='parkfloor')
mat('mat_gravel', 'gravel', '#ffffff', 2., 0, 1., 1.); mat('mat_asphalt_wet', 'asphalt', '#ffffff', 4., 0, 1., 1.); mat('mat_block_grey', 'block', '#8c897f', 2.4, 0, 1., 1.); mat('mat_block_grey_b', 'block', '#7b786e', 2.4, 0, 1.25, 1.); mat('mat_block_grey_c', 'block', '#9b978b', 2.4, 0, .8, 1.)
mat('mat_roadline', 'paint', '#cfc5a8', 3., 0, .8, 1.); mat('mat_roadline_old', 'paint', '#8d8671', 3., 0, .8, 1.); mat('mat_bitumen', 'rubber', '#33312e', 1.5, 0, .55, 1.); mat('mat_wool_pink', 'carpet', '#a8936a', .9, 0, .1, 1.4); mat('mat_board_back', 'paint_ceil', '#a8a08e', 2., 0, .3, .8, nset='paint')
def onround(z, x, zz, r, yaw, p, y, mat, d=.0035):
    """paint laid round a column: the middle of the polygon p looks towards yaw (0 = north, 90 = west)"""
    n = A([-math.sin(math.radians(yaw)), 0, -math.cos(math.radians(yaw))]); u = A([n[2], 0, -n[0]]); x0, y0, x1, y1 = p.bounds; k = max(1, math.ceil((x1 - x0) / .04)); q = [tri2d(p.intersection(sbox(x0 + (x1 - x0) * i / k, y0 - 1, x0 + (x1 - x0) * (i + 1) / k, y1 + 1))) for i in range(k)]
    t = np.concatenate([a for a in q if len(a)]); a = t[..., :1] / r; no = n * np.cos(a) + u * np.sin(a); z.add(no * (r + d) + A([x, y, zz]) + A([0, 1, 0]) * t[..., 1:2], mat, no, uv=t, uv2=t, w=.7)
def segs(z, what, mat, ids=(), t=.12, col=True, cap=None):
    """the thin walls of the plan that stand inside a room"""
    for w in L['walls']:
        if w['storey'] != z.st or not (w.get('what') == what or w.get('of') in ids): continue
        h = w.get('t', t) / 2; a = (w['a'], w['c'] - h, w['b'], w['c'] + h) if w['axis'] == 'x' else (w['c'] - h, w['a'], w['c'] + h, w['b']); yield a, w['y0'], w['y1']
def arrow(x, zz, ln=2.6, w=.34, head=.95, dz=1):
    """a painted arrow on the road, tip towards +z (dz 1) or -z"""
    p = Polygon([(-w / 2, 0), (w / 2, 0), (w / 2, ln - 1.1), (head / 2, ln - 1.1), (0, ln), (-head / 2, ln - 1.1), (-w / 2, ln - 1.1)]); return affinity.translate(affinity.scale(p, 1, dz, origin=(0, 0)), x, zz)
def floortext(txt, h, x, zz, yaw=0, weight=.2, stretch=1.7):
    """letters on the road, drawn long; yaw 0: read by somebody who looks north"""
    t, w = font.text(txt, h, weight); return affinity.translate(affinity.rotate(affinity.scale(t, 1, -stretch, origin=(0, 0)), -yaw, origin=(0, 0)), x, zz)
def grate(z, x0, z0, x1, z1, y, mat='mat_darkmetal', gap=.055):
    """slotted channel in the floor"""
    z.flat(sbox(x0, z0, x1, z1), '+y', y + .001, 'mat_plastic_black', w=.3); lx = x1 - x0 > z1 - z0; a, b = (x0, x1) if lx else (z0, z1); n = int((b - a) / gap)
    with z.lm(.35):
        for i in range(n): p = a + (b - a) * (i + .5) / n; (z.box(p - .012, y - .004, z0, p + .012, y + .006, z1, mat, b=0, skip='-y') if lx else z.box(x0, y - .004, p - .012, x1, y + .006, p + .012, mat, b=0, skip='-y'))
        for c in ((z0, z1) if lx else (x0, x1)): (z.box(x0, y - .004, c - .02, x1, y + .007, c + .02, mat, b=0, skip='-y') if lx else z.box(c - .02, y - .004, z0, c + .02, y + .007, z1, mat, b=0, skip='-y'))
def coat(z, x, y, mat, ln=1.02, w=.36, seed=0):
    """a coat on a hook, in a wall frame: shoulders narrow, hem wide, one sleeve before the other"""
    r = random.Random(seed); n, m = 22, 9; V = []; ph = r.random() * 6
    for j in range(m + 1):
        f = j / m; b = w * (.16 + .84 * min(1, (f * 5.2) ** .55)) * (.82 + .24 * f); dp = .035 + .07 * min(1, f * 3.4) + .02 * f
        V.append([(x + b / 2 * math.sin(a) + r.uniform(-.004, .004), y - f * ln - (.05 * abs(math.sin(a)) if j < 3 else 0), .055 + dp * math.cos(a) * (.62 if math.cos(a) < 0 else 1) + .014 * f * math.sin(a * 6 + ph)) for a in (2 * math.pi * i / n for i in range(n + 1))])
    V = A(V); N = unit(np.cross(np.gradient(V, axis=1), np.gradient(V, axis=0))); N = N if (N[4, 0] @ A([0, 0, 1])) > 0 else -N; U = np.stack(np.meshgrid(np.linspace(0, w * 2.4, n + 1), np.linspace(0, ln, m + 1)), -1); f = lambda G: np.concatenate([np.stack([G[1:, :-1], G[1:, 1:], G[:-1, 1:]], 2).reshape(-1, 3, G.shape[-1]), np.stack([G[1:, :-1], G[:-1, 1:], G[:-1, :-1]], 2).reshape(-1, 3, G.shape[-1])])
    q, k, u = f(V), f(N), f(U); fl = (np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]) * k.sum(1)).sum(1) < 0; q[fl], k[fl], u[fl] = q[fl][:, ::-1], k[fl][:, ::-1], u[fl][:, ::-1]; z.add(q, mat, k, uv=u, uv2=u)
    for s in (-1, 1): z.tube([(x + s * w * .36, y - .10, .075), (x + s * w * .47, y - .36, .10 + .02 * s), (x + s * w * .45, y - .62 - .03 * s, .135)], .048, mat, 9, w=.6)
# =================================================================== under the mall
@zone
def car_park(z):
    """Forty bays, shut in 2019. The ramp was the way out: it ends at a wall of grey block, painted over, and the bar still hangs before it at the height a car could have.
    North rows have green feet, south rows oxblood ones; the painted path runs from the lobby to the stairs, so that nobody can be lost here. Nobody counted on somebody else walking."""
    y, top = z.y, z.top; x0, z0, x1, z1 = z.i; CO = [(c['pos'][0], c['pos'][2]) for c in L['columns'] if c['storey'] == 'B' and 37 < c['pos'][0] < 81 and abs(c['pos'][2]) < 20]
    shaft = sbox(76.48, -12.72, 79.92, -2.08); way = LineString([(37.1, 0), (72.4, 0), (75.5, -3.1), (75.5, -11.75), (76.6, -11.75)]).buffer(.95, join_style=1, cap_style=2); booth = sbox(38.94, 14.24, 41.76, 16.96)
    # floor: the slab, forty bays from an atlas, the path
    bays = [(sbox(*b['rect']), b) for b in L['bays']]; bu = unary_union([b[0] for b in bays]).buffer(.001)
    ln = unary_union([way.boundary.buffer(.05).difference(sbox(30, -1.2, 37.3, 1.2)), arrow(44, 10.6), arrow(47.2, 11.9, dz=-1), arrow(41, -7.4, dz=-1), arrow(73.2, 9.0, dz=-1), floortext('EXIT', .95, 44, 8.6, 180), floortext('IN', .95, 47.2, 13.9, 0)])
    hatch = unary_union([LineString([(45.05 + q, 13.4), (45.05 + q + 1.2, 14.6)]).buffer(.05) for q in np.arange(-1.6, 1.2, .36)] + [LineString([(37.3 + q, 7.4), (37.3 + q + 2.2, 9.6)]).buffer(.055) for q in np.arange(-2, 3, .5)]).intersection(unary_union([sbox(44.6, 13.4, 45.95, 14.6), sbox(37.2, 7.4, 39.6, 9.6)]))
    z.floor('mat_slab', [(way, 'mat_slab_way'), (ln.union(hatch), 'mat_slab_line')], minus=bu.union(shaft))
    for i, (p, b) in enumerate(bays):
        a = b['rect']; k = (i * 5 + 3) % 8; c, r = k % 4, k // 2 % 2; s = a[3] <= -14.9 or 1 < a[1] < 2      # s: the stop is on the side of the smaller z
        z.flat(p, '+y', y, 'mat_slab_bay', uv=(c / 4, 1 - r / 2, (c + 1) / 4, .5 - r / 2) if s else (c / 4, .5 - r / 2, (c + 1) / 4, 1 - r / 2)); cx = (a[0] + a[2]) / 2; zs = a[1] + .62 if s else a[3] - .62
        if not b['wide'] and i not in (11, 24): 
            with z.at(T(cx, y, zs), RY((i * 37 % 7 - 3) * (.4 if i % 9 else 3))), z.lm(.6): z.extrude_x([(-.08, 0), (-.055, .115), (.055, .115), (.08, 0)], -.9, .9, 'mat_concrete'); [z.cyl(q, .112, 0, .018, .012, 'mat_rust', 8) for q in (-.6, .6)]
        if b['wide']:      # the two wide ones by the lobby
            t = unary_union([circle(cx - .05, -17.9, .14, 16), LineString([(cx - .05, -17.72), (cx - .02, -17.1), (cx + .42, -17.1), (cx + .62, -16.6)]).buffer(.07), LineString([(cx - .04, -17.42), (cx + .36, -17.42)]).buffer(.06), LineString([(cx + .42 * math.cos(q), -16.98 + .42 * math.sin(q)) for q in np.linspace(-2.6, 2.2, 16)]).buffer(.055)]); z.flat(t, '+y', y + .003, 'mat_slab_line', w=.6)
        n = str(i + 1)
        if abs(a[1]) > 14 or abs(a[3]) > 19:
            sd = 'n' if s else 's'
            if not (sd == 's' and 42 < cx < 49): stencil(z, sd, cx, n, .30, 1.52, 'mat_metalpaint_black')
        else: z.flat(floortext(n, .34, cx, a[1] + 4.55 if s else a[3] - 4.4, 0 if s else 180, stretch=1.3), '+y', y + .003, 'mat_slab_line', w=.6)
    for d in ((39.4, 0, 42.6), (55.4, 10.6, 58.6), (55.4, -10.6, 58.6), (71.4, 10.6, 74.6), (71.4, -10.6, 74.6)): grate(z, d[0], d[1] - .11, d[2], d[1] + .11, y)
    # walls
    ramp = sbox(42.5, y - .01, 48.5, y + 3); B = lambda d: [(0, 4.2, 'mat_brick_paint'), (0, 1.25, d), (1.25, 1.31, 'mat_metalpaint_cream')]
    z.walls(B('mat_block_stone'), sides=dict(n=B('mat_block_bottle'), s=B('mat_block_oxblood')), casing='mat_metalpaint_grey', holes={'s': [ramp]}); z.skirting('mat_concrete_dark', .1, .012)
    # the way out. Three men, three days, three tins of grey
    zr = 20.02; cuts = [(sbox(42.5, y, 45.1, y + 1.62), 'mat_block_grey_b'), (sbox(44.3, y + 1.35, 46.75, y + 3), 'mat_block_grey_c'), (sbox(42.5, y + 2.3, 43.7, y + 3), 'mat_block_grey_b'), (sbox(47.7, y + 1.9, 48.5, y + 3), 'mat_block_grey_b')]; wk = sbox(46.95, y, 47.95, y + 2.08)
    z.partition(ramp.intersection(sbox(0, y, 99, 99)).difference(wk), cuts, 'mat_block_grey', '-z', zr); [z.flat(sbox(z1, y, zr, y + 3), pl, k, 'mat_concrete') for pl, k in (('+x', 42.5), ('-x', 48.5))]; z.flat(sbox(42.5, z1, 48.5, zr), '-y', y + 3, 'mat_concrete'); z.flat(sbox(42.5, z1, 48.5, zr), '+y', y, 'mat_slab')
    z.box(42.1, y + 3, z1 - .1, 48.9, y + 3.42, z1 + .02, 'mat_concrete', b=.02)
    for a, b in ((42.5, 42.62), (48.38, 48.5)): z.box(a, y, z1 - .03, b, y + 3, zr, 'mat_metalpaint_ochre', b=.01); [z.box(a - .002, y + .1 + q * .5, z1 - .034, b + .002, y + .35 + q * .5, zr - .02, 'mat_metalpaint_black', b=0) for q in range(6)]
    with z.at(wfr('s', zr, y, 47.45)):      # the wicket they left themselves, and welded
        z.extrude(sbox(-.5, 0, .5, 2.08).difference(sbox(-.44, .02, .44, 2.02)), 0, .05, 'mat_metalpaint_grey', bevel=.006); z.extrude(sbox(-.435, .025, .435, 2.015), 0, .03, 'mat_metalpaint_grey', bevel=.004); [z.box(-.45, q, .028, -.40, q + .13, .045, 'mat_darkmetal', b=.004) for q in (.25, .95, 1.65)]
        [z.sphere(.44 + .004 * (i % 2), .12 + i * .118, .034, .016 + .004 * (i % 3), 'mat_rust', 7, 5, w=.3) for i in range(17)]; z.extrude(rrect(.22, .92, .36, 1.14, .01), .03, .036, 'mat_steel', bevel=.002); line(z, 'HSS 7/7', .15, 1.42, 'mat_metalpaint_black', d=.0315); line(z, 'NO WAY THROUGH', .055, 1.3, 'mat_metalpaint_black', d=.0315)
    with z.at(wfr('s', z1 - .1, y, 45.5)): z.extrude(rrect(-1.05, 3.48, 1.05, 3.98, .03), -.14, .06, 'mat_enamel_smoke', bevel=.01); t, w = font.text('EXIT', .3, .2); z.extrude(affinity.translate(t, 0, 3.58), .06, .07, 'mat_plastic_cream')
    P, Q = A([42.95, y + 2.13, 18.5]), A([48.05, y + 2.07, 18.62]); z.tube([P, Q], .075, 'mat_metalpaint_ochre', 14); u = unit(Q - P)      # the bar: whatever passed under it could pass everywhere
    for i in range(9): c = P + (Q - P) * (i + .5) / 9; z.tube([c - u * .14, c + u * .14], .0765, 'mat_metalpaint_black', 14, w=.5)
    for c in (P + u * .3, Q - u * .3): [z.tube([(c[0], c[1] + .07 + i * .055, c[2]), (c[0], c[1] + .13 + i * .055, c[2])], .009 if i % 2 else .013, 'mat_steel', 5, w=.3) for i in range(int((top - c[1] - .1) / .055))]
    with z.at(T(45.5, y + 2.1, 18.48)), z.at(RY(180), RZ(-.7)): z.extrude(rrect(-1.15, -.42, 1.15, -.09, .02), -.01, .01, 'mat_enamel_cream', bevel=.003, back=True); line(z, 'HEADROOM 2.1', .2, -.35, 'mat_metalpaint_black', d=.0105)
    # stairs up to the East Wing
    dr = sbox(-12.27, y - .01, -11.23, y + 2.12); f = lambda a, b: sbox(a, y, b, top); lo = [(1.25, 1.31, 'mat_metalpaint_cream'), (0, 1.25, 'mat_block_bottle')]
    for a, b, pl, k, h in ((-12.72, -2.08, '-x', 76.48, dr), (-12.72, -2.08, '+x', 79.92, None), (76.48, 79.92, '-z', -12.72, None), (76.48, 79.92, '+z', -2.08, None)): r = f(a, b); z.partition(r.difference(h) if h else r, [(sbox(a, y + p, b, y + q), m) for p, q, m in lo], 'mat_brick_paint', pl, k)
    for a, b, pl, k, h in ((-12.48, -2.32, '+x', 76.72, dr), (-12.48, -2.32, '-x', 79.68, None), (76.72, 79.68, '+z', -12.48, None), (76.72, 79.68, '-z', -2.32, None)): r = sbox(a, y, b, 0); z.partition(r.difference(h) if h else r, [(sbox(a, y, b, y + 1.25), 'mat_block_oxblood')], 'mat_brick_paint', pl, k)
    z.flat(sbox(76.72, -12.48, 79.68, -2.32), '+y', y + .001, 'mat_concrete_floor'); z.flat(sbox(76.72, -12.48, 79.68, -10.9), '-y', -.3, 'mat_ceil_concrete'); z.flat(sbox(76.72, -.3, 79.68, 0), '+z', -10.9, 'mat_concrete'); flight(z, 76.74, 79.66, -10.9, -2.4, y, 0, 30)
    for a, b in ((-12.36, -12.27), (-11.23, -11.14)): z.box(76.46, y, a, 76.74, y + 2.21, b, 'mat_metalpaint_grey', b=.006)
    z.box(76.46, y + 2.12, -12.27, 76.74, y + 2.21, -11.23, 'mat_metalpaint_grey', b=.006); z.dome_lamp(78.2, -.62, -11.7, .13, 26, 'mat_metalpaint_grey', .18, COOL)
    with z.at(T(76.48, y, -8.6), RY(90)): t, w = font.text('STAIRS', .62, .2); paint(z, affinity.translate(t, 0, 1.75), 'mat_metalpaint_bottle'); paint(z, affinity.translate(affinity.rotate(arrow(0, 0, 1.5, .2, .62), 90, origin=(0, 0)), .75, 1.5), 'mat_metalpaint_bottle')
    z.col(76.48, y, -12.72, 76.72, top, -12.27); z.col(76.48, y, -11.23, 76.72, top, -2.08); z.col(79.68, y, -12.72, 79.92, top, -2.08); z.col(76.48, y, -12.72, 79.92, top, -12.48); z.col(76.48, y, -2.32, 79.92, top, -2.08)
    # columns: painted feet that cars have bitten, a letter for the row, a figure for the axis
    for x, zz in CO:
        n = zz < 0; ft = 'mat_enamel_bottle' if n else 'mat_enamel_oxblood'; tag = 'ABCD'[[-15, -6, 6, 15].index(round(zz))] + str(int((x - 45) / 8) + 1)
        with z.at(T(x, y, zz)):
            z.lathe([(.3, 0), (.3, 1.25)], ft, 28); z.lathe([(.302, 1.25), (.302, 1.31)], 'mat_metalpaint_cream', 28, w=.4); z.lathe([(.3, 1.31), (.3, 3.32), (.31, 3.4), (.36, 3.56), (.43, 3.68), (.43, 3.74)], 'mat_concrete', 28, crease=30)
            with z.lm(.5): [z.tube([(.31 * math.cos(q), .38, .31 * math.sin(q)), (.31 * math.cos(q), .98, .31 * math.sin(q))], .028, 'mat_rubber', 7) for q in np.arange(4) * math.pi / 2 + .785]
        t, w = font.text(tag, .42, .2)
        for yw in (90, -90): onround(z, x, zz, .3, yw, affinity.translate(t, 0, 0), y + 1.55, 'mat_metalpaint_bottle' if n else 'mat_metalpaint_oxblood')
        z.col(x - .3, y, zz - .3, x + .3, top, zz + .3)
    # ceiling: slab on two ways of beams, smoke of thirty winters in the fields
    z.ceil('mat_ceil_concrete', [sbox(76.6, -12.6, 79.8, -2.2)]); C = 'mat_ceil_concrete'
    for zg in (-15, -6, 6, 15): [z.box(a, top - .48, zg - .24, b, top, zg + .24, C, b=.02, skip='+y') for a, b in ([(x0, 76.48), (79.92, x1)] if zg == -6 else [(x0, x1)])]
    for xb in (45, 53, 61, 69, 77): [z.box(xb - .18, top - .38, a, xb + .18, top, b, C, b=.02, skip='+y') for a, b in ([(z0, -12.72), (-2.08, z1)] if xb == 77 else [(z0, z1)])]
    for xb in (41, 49, 57, 65, 73): [z.box(xb + q - .07, top - .17, z0, xb + q + .07, top, z1, C, b=.012, skip='+y') for q in (-2.67, 2.67)]
    for i, (x, _, zz) in enumerate(fittings('car_park')):      # twin tube on a tray; every bay group has its own relay and a small eye
        z.tube_lamp(x, zz, 1.5, top, 150, 'x', drop=.15, color=COOL); z.trunking([(x + .8, top - .03, zz), (x + 2.6, top - .03, zz)], .06, .05, 'mat_enamel_smoke'); z.box(x + 2.35, top - .34, zz - .1, x + 2.6, top - .16, zz + .1, 'mat_enamel_smoke', b=.008); z.sphere(x + 2.47, top - .36, zz, .035, 'mat_plastic_cream', 10, 6, w=.3)
    # pipes, ducts, sprinklers
    red = 'mat_metalpaint_oxblood'; z.pipe([(37.2, top - .62, -8.3), (76.3, top - .62, -8.3)], .065, red, 3.9, sides=12); z.pipe([(38.1, top - .62, -8.3), (38.1, y + .3, -8.3)], .065, red, 2); z.valve((38.1, y + 1.15, -8.3), 'x', .13, 'mat_metalpaint_red')
    for x in (43, 51, 59, 67, 75.2):
        a, b = (z0 + .3, z1 - .3); z.pipe([(x, top - .55, a), (x, top - .55, b)], .026, red, 5.)
        for zz in np.arange(a + 1.6, b, 3.65): z.sprinkler(x, zz, top - .57)
    z.duct(38.6, -13.3, 74.4, -13.3, top - 1.02, .85, .42, joint=2.4); z.box(38.15, top - 1.02, -13.75, 39.0, top, -12.88, 'mat_duct', b=.01)
    for x in (44.6, 52, 60, 68): z.box(x, top - 1.04, -13.58, x + .9, top - 1.018, -13.02, 'mat_enamel_smoke', b=.004); [z.box(x + .05, top - 1.052, -13.54 + q * .09, x + .85, top - 1.04, -13.5 + q * .09, 'mat_plastic_black', b=0, skip='+y') for q in range(6)]
    for x, zz in ((45.44, -6), (61.44, 6), (69.44, 15), (53.44, -15)): z.pipe([(x, top - .1, zz), (x, y + .02, zz)], .055, 'mat_metalpaint_black', 1.6, sides=10); z.cyl(x, y, zz, .09, .05, 'mat_concrete', 14)
    z.trunking([(37.18, top - .75, 9.8), (37.18, top - .75, 19.6)], .1, .06, 'mat_enamel_smoke'); z.box(37.12, y + 1.1, 10.2, 37.34, y + 2.1, 11.1, 'mat_metalpaint_grey', b=.012); z.trunking([(37.18, y + 2.1, 10.65), (37.18, top - .75, 10.65)], .07, .05, 'mat_enamel_smoke')
    with z.at(z.on('w', 10.65)): z.flat(Polygon([(0, 1.86), (.075, 1.73), (-.075, 1.73)]), '+z', .222, 'mat_metalpaint_ochre', w=.3); line(z, 'BAY LIGHTING  12 s', .045, 1.62, 'mat_plastic_cream', d=.2225)
    # the big fan that has not turned since: its blades stand in the light of the last lamp
    with z.at(z.on('e', 2.6), T(0, 2.45, 0)):
        z.extrude(rrect(-1.05, -1.05, 1.05, 1.05, .03).difference(circle(0, 0, .92, 40)), 0, .22, 'mat_metalpaint_grey', bevel=.012); z.flat(circle(0, 0, .92, 40), '+z', .004, 'mat_plastic_black'); z.sphere(0, 0, .12, .16, 'mat_darkmetal', 18, 10)
        for k in range(6):
            with z.at(RZ(k * 60 + 11), T(.5, 0, .11), RX(28)): z.box(-.36, -.15, -.006, .39, .15, .006, 'mat_rust', b=.003)
        [z.tube([(-.95 * math.sin(q), -.95 * math.cos(q), .23), (.95 * math.sin(q), .95 * math.cos(q), .23)], .009, 'mat_steel', 5, w=.4) for q in np.arange(4) * math.pi / 4]; [z.tube([(R * math.cos(q), R * math.sin(q), .235) for q in np.arange(32) * math.pi / 16], .006, 'mat_steel', 5, closed=True, w=.4) for R in (.3, .5, .7, .9)]
    # rail for bumpers along the walls
    for sd, a, b in (('n', 38, 75), ('s', 53, 73)):
        k = z0 if sd == 'n' else z1; q = 1 if sd == 'n' else -1; z.box(a, y + .42, k + q * .05, b, y + .62, k + q * .1, 'mat_rust', b=.012); [z.box(p - .04, y + .38, k, p + .04, y + .66, k + q * .055, 'mat_darkmetal', b=.004) for p in np.arange(a + .4, b, 2.5)]
    # the front of the lobby: the only wall anybody ever cleaned
    with z.at(z.on('w', 0)):
        z.extrude(sbox(-4.4, 2.85, 4.4, 3.5), 0, .05, 'mat_enamel_bottle', bevel=.01); t, w = font.text('MALL', .36, .2); z.extrude(affinity.translate(t, 0, 3.0), .05, .065, 'mat_plastic_cream')
        for s in (-1, 1): paint(z, affinity.translate(font.text('B', 1.35, .22)[0], s * 4.95, 1.72), 'mat_metalpaint_bottle')
    # attendant's booth: the one place down here where a man sat with his back to a wall
    for a, ya, yb in segs(z, 'booth', '', ('w_booth_n', 'w_booth_e')):
        z.box(a[0], ya, a[1], a[2], yb, a[3], 'mat_enamel_cream' if ya > y + .5 else 'mat_enamel_stone', b=.004, skip='-y'); z.col(a[0], ya, a[1], a[2], yb, a[3])
        if ya < y + .1: e = .008; z.box(a[0] - e, y, a[1] - e, a[2] + e, y + .95, a[3] + e, 'mat_enamel_oxblood', b=.004, skip='-y'); z.box(a[0] - .014, y + .95, a[1] - .014, a[2] + .014, y + .99, a[3] + .014, 'mat_steel', b=.004)
    z.box(38.72, y + 2.6, 14.02, 41.98, y + 2.74, 17.18, 'mat_enamel_smoke', b=.02); z.flat(sbox(39.06, 14.36, 41.64, 16.84), '-y', y + 2.598, 'mat_ceil_white'); z.flat(sbox(38.94, 14.24, 41.76, 16.96), '+y', y + .004, 'mat_lino')
    for a in ((39.3, 14.24, 41.4, 14.36), (41.64, 14.6, 41.76, 16.6)):      # frames, a sill to lean on, the hole for the money
        lx = a[2] - a[0] > 1; n = 2; mid = (a[0] + a[2]) / 2 if lx else (a[1] + a[3]) / 2
        for q in ((a[0], mid, a[2]) if lx else (a[1], mid, a[3])): (z.box(q - .025, y + 1, a[1] - .01, q + .025, y + 2.1, a[3] + .01, 'mat_steel', b=.004) if lx else z.box(a[0] - .01, y + 1, q - .025, a[2] + .01, y + 2.1, q + .025, 'mat_steel', b=.004))
        z.box(a[0] - (.0 if lx else .02), y + .98, a[1] - (.2 if lx else 0), a[2] + (.0 if lx else .2), y + 1.02, a[3] + .02, 'mat_steel', b=.006)
    with z.at(T(41.76, y, 15.6), RY(-90)): z.extrude(rrect(-1.1, 2.18, 1.1, 2.52, .02), .24, .27, 'mat_enamel_bottle', bevel=.004); line(z, 'PAY HERE', .17, 2.26, 'mat_plastic_cream', d=.271)
    with z.at(wfr('s', 16.84, y, 40.35)):
        z.box(-1.22, 1.72, 0, 1.22, 1.82, .022, 'mat_wood_walnut', b=.004)
        for i in range(8):
            u = -1.05 + i * .3; z.tube([(u, 1.79, .02), (u, 1.78, .085), (u, 1.815, .1)], .008, 'mat_brass', 7, w=.4); z.tube([(u, 1.745, .02), (u, 1.735, .06), (u, 1.76, .072)], .007, 'mat_brass', 7, w=.4)
            if i != 7: coat(z, u, 1.76, ('mat_cloth_grey', 'mat_cloth_black', 'mat_cloth_plaid', 'mat_vinyl_oxblood', 'mat_cloth_navy', 'mat_cloth_cream', 'mat_carpet_taupe')[i], (1.05, .92, .84, .74, 1.1, .96, .62)[i], (.37, .36, .35, .34, .37, .34, .26)[i], i)
            z.extrude(rrect(u - .035, 1.862, u + .035, 1.91, .004), 0, .004, 'mat_brass')
    z.dome_lamp(40.7, y + 2.2, 15.7, .15, 1.1, 'mat_enamel_bottle', .24, '#ffc98a', layer='emer', angle=150); z.box(39.07, y + 1.05, 14.37, 39.3, y + 1.5, 14.42, 'mat_plastic_black', b=.004)
    # a round mirror at the corner nobody can see round
    with z.at(T(80.7, y + 2.75, -14.6), RY(128), RX(90)): z.lathe([(.001, .13), (.12, .12), (.22, .095), (.31, .05), (.36, .01)], 'mat_chrome', 28, crease=80); z.lathe([(.36, 0), (.39, .015), (.4, -.02), (.3, -.06), (.001, -.07)], 'mat_enamel_oxblood', 28)
    z.tube([(80.88, y + 2.75, -14.75), (80.72, y + 2.75, -14.62)], .02, 'mat_darkmetal', 7); safety(z)
@zone
def park_lobby(z):
    """Between the lift corridor and the cars. In 1992 somebody was paid to paint a letter as high as a door and three stripes that run round the room, over the ceiling and out to the cars, so that people would remember.
    The stripes still end at the glass, and behind the glass it is dark"""
    y = z.y; x0, z0, x1, z1 = z.i; ST = (('mat_wall_oxblood', .0), ('mat_wall_ochre', .22), ('mat_wall_bottle', .44)); mat_ = sbox(34.9, -1.3, x1, 1.3)
    z.floor('mat_vct_olive', [(LineString([(31, 0), (37, 0)]).buffer(.85), 'mat_vct_stone')], minus=mat_.buffer(.0)); z.partition(mat_, [(mat_.buffer(-.04), 'mat_rubber')], 'mat_steel', '+y', y); [z.box(34.94, y - .004, -1.26 + i * .063, 36.86, y + .006, -1.24 + i * .063, 'mat_carpet_grey', b=0, skip='-y', w=.4) for i in range(41)]
    W = [(0, 3., 'mat_wall_stone'), (0, .9, 'mat_glaze_bone')]; h0 = 1.15
    z.walls(W + [(h0 + q, h0 + q + .18, m) for m, q in ST], sides=dict(w=W), casing='mat_steel', reveal='mat_steel'); z.skirting('mat_rubber', .1, .012); z.rail('mat_steel', .9, [(0, 0), (.012, .004), (.012, .024), (0, .028)])
    # the letter, on the wall one leaves towards; the stripes climb out of its back
    with z.at(z.on('w', -2.45)): paint(z, affinity.translate(font.text('B', 1.72, .27)[0], 0, 1.05), 'mat_wall_oxblood', .005)
    with z.at(z.on('n', 33.6)): line(z, 'REMEMBER YOUR LEVEL', .15, 2.02, 'mat_wall_oxblood')
    lamps = fittings('park_lobby'); s_ = []
    for m, q in ST: s_.append((sbox(31, -1.02 + q * 1.0 + .3, 37, -.84 + q * 1.0 + .3), m))
    z.ceil('mat_ceil_tile', shapes=z.stains(3), reg=z.reg.difference(sbox(31, -1.2, 37, .6))); z.partition(z.reg.intersection(sbox(31, -1.2, 37, .6)), s_, 'mat_wall_stone', '-y', z.top - .0); [z.box(x0, z.top - .02, c - .012, x1, z.top + .0, c + .012, 'mat_steel', b=.002) for c in (-1.2, .6)]
    for x, _, zz in lamps: z.troffer(x, zz + (1.05 if abs(zz) < .5 else 0), 1.2, .6, z.top, 60, louver=True)
    with z.at(z.on('e', 0)): z.extrude(rrect(-1.3, 2.5, 1.3, 2.9, .03), 0, .05, 'mat_enamel_bottle', bevel=.008); line(z, 'TO YOUR CAR', .19, 2.61, 'mat_plastic_cream', d=.051)
    for s in (-1, 1): z.box(x1 - .16, y + .02, min(s * 1.25, s * 3.4), x1 - .02, y + .1, max(s * 1.25, s * 3.4), 'mat_steel', b=.006); z.tube([(x1 - .05, y + .92, s * 1.22), (x1 - .05, y + .92, s * 3.4)], .018, 'mat_steel', 8)
    with z.at(z.on('s', 32.0)): outlet(z, .4)
    z.vent('n', 31.7, 2.35, .7, .4); z.vent('s', 35.2, 2.35, .7, .4); z.services(avoid=[sbox(x - .65, zz - .4, x + .65, zz + .4) for x, _, zz in lamps] + [sbox(31.8, .6, 36.2, 1.5), sbox(31, -1.3, 37, .7)], air=30, talk=30); safety(z)
@zone
def svc_b_e(z):
    """The leg of the cellar corridor that serves the cars. Goods came this way with barrows, so there are timber rails at the height of a barrow and a curtain of plastic strips against the fumes.
    The strips have gone yellow and thick: one sees that somebody stands behind them, not who"""
    y = z.y; x0, z0, x1, z1 = z.i; path = sbox(20.5, -1.05, 30.9, 1.05)
    z.floor('mat_concrete_floor', [(sbox(x0, -1.12, x1, -1.04), 'mat_metalpaint_ochre'), (sbox(x0, 1.04, x1, 1.12), 'mat_metalpaint_ochre'), (sbox(x0, -1.3, 21.3, 1.3), 'mat_diamond')]); z.walls([(0, 4.2, 'mat_brick_paint'), (0, 1.25, 'mat_block_bottle'), (1.25, 1.29, 'mat_metalpaint_cream')], casing='mat_metalpaint_grey'); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete')
    for x in (22, 25.5, 29): z.box(x - .14, z.top - .3, z0, x + .14, z.top, z1, 'mat_ceil_concrete', b=.012, skip='+y')
    for x, _, zz in fittings('svc_b_e'): z.tube_lamp(x, zz, 1.3, z.top, 74, 'x', drop=.55, color=COOL)
    pipes(z, x0, x1, 'x', (z0, 1), 3.1); z.duct(x0, 1.42, x1, 1.42, y + 3.1, .62, .44)
    for sd, k, q in (('n', z0, 1), ('s', z1, -1)):      # oak rails, splintered where the lift door is
        for h in (.32, .84): z.box(x0 + .02, y + h, k, x1 - .02, y + h + .16, k + q * .045, 'mat_planks_old', b=.01)
        for x in np.arange(21, 31, 1.4): [z.sphere(x, y + h + .08, k + q * .046, .014, 'mat_darkmetal', 7, 4, w=.2) for h in (.32, .84)]
    xs = 26.35; z.tube([(xs, y + 2.62, z0), (xs, y + 2.62, z1)], .022, 'mat_steel', 10); z.box(xs - .03, y + 2.6, z0, xs + .03, y + 3.08, z1, 'mat_enamel_smoke', b=.006); r = random.Random(4)
    for i in range(15):
        a = z0 + .03 + i * .2495; b = a + .205
        if i in (7, 8): continue      # two are gone, a man wide
        tw = r.uniform(-.045, .045); ln = y + (.05 + r.uniform(0, .05) if i not in (2, 11) else r.uniform(.8, 1.1)); lean = {6: .16, 9: -.12}.get(i, 0); mm = 'mat_strip_pvc' if i % 4 else 'mat_strip_pvc_b'
        pts = [(xs + lean * (1 - t) ** 2, ln + (y + 2.62 - ln) * t, tw * (1 - t)) for t in np.linspace(0, 1, 7)]
        for p, q in zip(pts[:-1], pts[1:]): z.quad((p[0] - p[2], p[1], a), (p[0] + p[2], p[1], b), (q[0] + q[2], q[1], b), (q[0] - q[2], q[1], a), mm, two=True, w=.5)
        z.box(xs - .008, y + 2.56, a + .02, xs + .008, y + 2.6, b - .02, 'mat_steel', b=.002, w=.4)
    stencil(z, 's', 23.4, 'CARS', .34, 1.66); stencil(z, 'n', 29.6, 'LIFT', .34, 1.66)
    with z.at(z.on('s', 23.4)): paint(z, affinity.translate(affinity.rotate(arrow(0, 0, .9, .12, .36), 90, origin=(0, 0)), -.86, 1.83), 'mat_metalpaint_black')
    for x in np.arange(21.6, 30.6, 3.2): z.sprinkler(x, .4, z.top)
    z.vent('s', 28.6, .3); safety(z)
mat('mat_strip_pvc', 'smooth', '#cbc193', 1., 0, .85, .4); mats.M['mat_strip_pvc']['alpha'] = .55; mat('mat_strip_pvc_b', 'smooth', '#b3a673', 1., 0, .7, .4); mats.M['mat_strip_pvc_b']['alpha'] = .7
@zone
def trailer(z):
    """A road trailer against the dock, thirteen metres, and it never left. Eight crates came down from Bellamy's windows; seven are strapped, the eighth stands open at the far end with its foam cut to a person who carries a bag.
    The walls are plywood with a scar at the height of the fork, the roof lets a little grey through"""
    y = z.y; x0, z0, x1, z1 = z.i; h = z.h
    z.floor('mat_planks_old', [(sbox(x0, zz, x1, zz + .05), 'mat_darkmetal') for zz in np.arange(24.9, 36.8, 1.22)] + [(sbox(x0, 24, x1, 24.62), 'mat_diamond')]); z.walls([(0, h, 'mat_ply_old'), (0, .3, 'mat_corrugated'), (1.42, 1.54, 'mat_steel'), (.86, .95, 'mat_planks_old')], casing='mat_metalpaint_grey', frames=False)
    for sd, k, q in (('w', x0, 1), ('e', x1, -1)):
        for zz in np.arange(24.62, 36.9, .61): z.box(k, y + .3, zz - .022, k + q * .024, y + h, zz + .022, 'mat_steel', b=.004, w=.6)
        for i in range(48): zz = 24.75 + i * .25; z.flat(rrect(zz - .03, y + 1.455, zz + .03, y + 1.505, .012), '+x' if q > 0 else '-x', k + q * .002, 'mat_plastic_black', w=.2)
        z.box(k, y, 24.75, k + q * .05, y + .3, z1, 'mat_corrugated', b=.01)
    z.ceil('mat_corrugated', shapes=[(sbox(x0 + .3, a, x1 - .3, a + 2.2), 'mat_grp') for a in (27.4, 32.2)])
    for zz in np.arange(24.62, 37, .61): z.box(x0, z.top - .05, zz - .018, x1, z.top, zz + .018, 'mat_steel', b=.004, skip='+y', w=.6)
    for a in (27.4, 32.2): z.light('area', (2.3, z.top - .02, a + 1.1), '#c9ccd0', 3.2, 'emer', (1.7, 2.1), spread=150)      # night through the glass-fibre sheets
    for _, _, zz in fittings('trailer'): z.box(2.14, z.top - .1, zz - .3, 2.46, z.top - .02, zz + .3, 'mat_plastic_cream', b=.02); z.flat(rrect(2.17, zz - .27, 2.43, zz + .27, .03), '-y', z.top - .102, 'emi_panel_warm', w=.3); z.light('area', (2.3, z.top - .12, zz), '#ffe6c6', 26, 'main', (.24, .5), fixture=True)
    # rubber seal of the dock and the lip of the leveller
    for a, b in (((x0, y, 24.12), (x0 + .15, y + h, 24.42)), ((x1 - .15, y, 24.12), (x1, y + h, 24.42))): z.box(*a, *b, 'mat_rubber', b=.05)
    z.box(x0, z.top - .2, 24.12, x1, z.top, 24.4, 'mat_rubber', b=.05); [z.flat(sbox(k0, y + .3 + i * .42, k0 + .1, y + .52 + i * .42), '+z', 24.421, 'mat_metalpaint_ochre', w=.4) for k0 in (x0 + .03, x1 - .13) for i in range(5)]
    # straps round the seven, two to each, a ratchet at the height of a hand
    for i, zz in enumerate((25.8, 26.93, 28.07, 29.2, 30.33, 31.47, 32.6)):
        for hh in (.72, 1.5): z.tube([(x0 + .02, y + hh, zz - .5), (2.12, y + hh, zz - .46), (2.14, y + hh, zz + .46), (x0 + .02, y + hh, zz + .5)], .014, 'mat_metalpaint_ochre', 6, w=.5) if i not in (4,) or hh < 1 else z.tube([(x0 + .02, y + hh, zz - .5), (x0 + .06, y + hh - .5, zz - .47), (x0 + .1, y + .33, zz - .4), (x0 + .35, y + .02, zz - .44)], .014, 'mat_metalpaint_ochre', 6, w=.5)
        z.box(2.13, y + .68, zz - .1, 2.18, y + .76, zz + .1, 'mat_steel', b=.006)
    with z.at(z.on('e', 25.35)):      # the paper everybody signs and nobody reads
        z.box(-.17, 1.18, 0, .17, 1.66, .012, 'mat_osb', b=.003); z.box(-.05, 1.62, .012, .05, 1.66, .03, 'mat_steel', b=.004); z.flat(sbox(-.14, 1.21, .14, 1.62), '+z', .014, 'mat_paper')
        for i, (t, k) in enumerate((("BELLAMY'S FIXTURES", .02), ('WINDOW GROUP, 8 PCS.', .017), ('COMPLETE SET ONLY.', .017), ('COLLECTION 15 JUNE 0900', .017))): line(z, t, k, 1.55 - i * .045, 'mat_plastic_black', d=.0145)
        [z.flat(sbox(-.12, 1.36 - i * .022, .12 - .03 * (i % 3), 1.363 - i * .022), '+z', .0145, 'mat_metalpaint_grey', w=.2) for i in range(5)]; z.flat(LineString([(-.1, 1.235), (-.06, 1.25), (-.05, 1.23), (-.02, 1.255), (0, 1.235), (.06, 1.245)]).buffer(.0025), '+z', .0145, 'mat_metalpaint_blue', w=.2)
    with z.at(z.on('s', 2.3)): [z.box(-1.1 + i * .44, 0, 0, -1.06 + i * .44, h, .03, 'mat_steel', b=.004) for i in range(6)]
    with z.at(z.on('e', 34.4)): line(z, '8', .5, 1.75, 'mat_metalpaint_black', d=.026)
    for i in range(9): r = random.Random(i); z.flat(circle(r.uniform(x0 + .3, x1 - .3), r.uniform(25, 36), r.uniform(.05, .22), 10), '+y', y + .002, 'mat_bitumen', w=.3)
    safety(z)
mat('mat_ply_old', 'veneer', '#b08f66', 1.5, 0, .6, .8, nset='oak', mset='oak'); mat('mat_grp', 'paint_ceil', '#b9b8a4', 2., 0, .8, .8, nset='paint')
# =================================================================== over the ceilings
mats.emi('emi_leak', '#ffdcae', 3.2, 'main', light=False); mats.emi('emi_leak_low', '#ffd9a6', .35, 'emer', light=False)
def walks(z):
    """gratings of the plan that lie in this room, cut so that none lies on another: [(x0, z0, x1, z1)]"""
    out, had = [], Polygon()
    for w in L['walkways']:
        p = sbox(*w['rect']).intersection(sbox(*z.rect)).difference(had)
        if p.area > .2: out += [q.bounds for q in polys(p) if q.area > .2]; had = had.union(p.buffer(.001))
    return out
def strips(z, bars, mat, w=.35, ends=False):
    """many long thin bars as three charts instead of five each: bars = [(axis, along0, along1, across, half width, bottom, top)]"""
    F = {'t': [], 'l': [], 'r': []}; R0 = 0.; used = []
    for ax, a, b, c, h, y0, y1 in bars:
        P = (lambda t, o, y: (t, y, c + o)) if ax == 'x' else (lambda t, o, y: (c - o, y, t)); H = y1 - y0 + .006; v0 = R0; R0 += H; k = c
        while any(k - h < d + .004 and k + h > c_ - .004 and a < b_ and b > a_ for a_, b_, c_, d in used): k += .012      # a bar above another one gets its own strip
        used.append((a, b, k - h, k + h))
        F['t'].append(([P(a, h, y1), P(b, h, y1), P(b, -h, y1), P(a, -h, y1)], [(a, -k - h), (b, -k - h), (b, -k + h), (a, -k + h)] if ax == 'x' else [(a, k - h), (b, k - h), (b, k + h), (a, k + h)], (0, 1, 0)))
        F['l'].append(([P(a, h, y0), P(b, h, y0), P(b, h, y1), P(a, h, y1)], [(a, v0), (b, v0), (b, v0 + y1 - y0), (a, v0 + y1 - y0)], P(0, 1, 0))); F['r'].append(([P(b, -h, y0), P(a, -h, y0), P(a, -h, y1), P(b, -h, y1)], [(b, v0), (a, v0), (a, v0 + y1 - y0), (b, v0 + y1 - y0)], P(0, -1, 0)))
    for k, q in F.items():
        t, u, n = [], [], []
        for p, uv, no in q:
            p = A(p, float); no = {'t': A([0., 1, 0])}.get(k); no = unit(np.cross(p[1] - p[0], p[2] - p[0])) if no is None else no; p_, uv_ = (p, A(uv, float)); g = np.cross(p_[1] - p_[0], p_[2] - p_[0])
            if g @ no < 0: p_, uv_ = p_[::-1], uv_[::-1]
            t += [p_[[0, 1, 2]], p_[[0, 2, 3]]]; u += [uv_[[0, 1, 2]], uv_[[0, 2, 3]]]; n += [A([no] * 3)] * 2
        z.add(A(t), mat, A(n), uv=A(u), uv2=A(u), chart=False, w=w)
def grating(z, a):
    """welded steel grating: flat bars along the walk, rods across, channels under both edges. One sees through it between the shoes"""
    x0, z0, x1, z1 = a; y = z.y; lx = x1 - x0 >= z1 - z0; u0, u1, v0, v1 = (x0, x1, z0, z1) if lx else (z0, z1, x0, x1); B = lambda p, q, ya, yb, r, s, m, b=0, w=.35, **k: z.box(*((p, ya, r, q, yb, s) if lx else (r, ya, p, s, yb, q)), m, b=b, w=w, **k)
    n = max(3, round((v1 - v0) / .041)); ax, ox = ('x', 'z') if lx else ('z', 'x'); strips(z, [(ax, u0, u1, v0 + (v1 - v0) * (i + .5) / n, .003, y - .032, y) for i in range(n)], 'mat_steel_worn')
    m = max(2, round((u1 - u0) / .2)); strips(z, [(ox, v0, v1, u0 + (u1 - u0) * (i + .5) / m, .004, y - .008, y - .001) for i in range(m)], 'mat_steel_worn')
    for v, s in ((v0, 1), (v1, -1)): B(u0, u1, y - .17, y + .012, min(v, v + s * .012), max(v, v + s * .012), 'mat_metalpaint_grey', .003, .6); B(u0, u1, y - .17, y - .158, min(v, v + s * .06), max(v, v + s * .06), 'mat_metalpaint_grey', 0, .4)
    k = max(1, round((u1 - u0) / 1.8)); [B(u0 + (u1 - u0) * i / k - .025, u0 + (u1 - u0) * i / k + .025, y - .10, y - .035, v0, v1, 'mat_metalpaint_grey', .003, .4) for i in range(k + 1)]
def handrail(z, ws, gaps=(), hang=None, step=1.5):
    """galvanised rail round the outside of all gratings, open at the gaps; hang = height of the steel from which the walk hangs"""
    y = z.y; e = unary_union([sbox(*w).buffer(.004, join_style=2) for w in ws]).buffer(-.03, join_style=2); no = unary_union([sbox(*z.rect).boundary.buffer(.35)] + [sbox(*g) for g in gaps]); G = 'mat_steel_worn'
    for r in [q for p in polys(e) for q in [p.exterior] + list(p.interiors)]:
        c = list(r.coords)
        for a, b in zip(c[:-1], c[1:]):
            f = LineString([a, b]).difference(no)
            for g in (f.geoms if hasattr(f, 'geoms') else [f]):
                if g.length < .3: continue
                p, q = A(g.coords[0]), A(g.coords[-1]); n = max(1, round(g.length / step)); [z.tube([(p[0], y + h, p[1]), (q[0], y + h, q[1])], rr, G, 8, w=.6) for h, rr in ((1.08, .021), (.56, .014))]; lo, hi = np.minimum(p, q) - .004, np.maximum(p, q) + .004; z.box(lo[0], y + .012, lo[1], hi[0], y + .11, hi[1], 'mat_metalpaint_grey', b=0, w=.4)
                for i in range(n + 1): t = p + (q - p) * i / n; z.tube([(t[0], y - .12, t[1]), (t[0], y + 1.08, t[1])], .018, G, 7, w=.5); (z.tube([(t[0], y + 1.08, t[1]), (t[0], hang, t[1])], .007, G, 5, w=.3) if hang and i % 2 == 0 else None)
def joists(z, reg, ax, step, top, d=.34, zig=.55, off=.5):
    """open web steel joists under the roof deck"""
    x0, z0, x1, z1 = reg.bounds; a, b = (x0, x1) if ax == 'x' else (z0, z1); r = np.arange((z0 if ax == 'x' else x0) + off, (z1 if ax == 'x' else x1) - .1, step); P = (lambda t, c, y: (t, y, c)) if ax == 'x' else (lambda t, c, y: (c, y, t)); M = 'mat_joist'; U = []
    for c in r:
        f = (LineString([(a, c), (b, c)]) if ax == 'x' else LineString([(c, a), (c, b)])).intersection(reg)
        for g in (f.geoms if hasattr(f, 'geoms') else [f]):
            if g.length < .8: continue
            i = 0 if ax == 'x' else 1; p, q = sorted((g.coords[0][i], g.coords[-1][i])); U.append((ax, p, q, c, .045, top - .04, top)); U.append((ax, p, q, c, .04, top - d, top - d + .035)); z.flat(sbox(p, c - .04, q, c + .04) if ax == 'x' else sbox(c - .04, p, c + .04, q), '-y', top - d, M, w=.4); n = max(2, round((q - p) / zig)); pts = [P(p + (q - p) * k / n, c, top - .03 if k % 2 else top - d + .025) for k in range(n + 1)]; [z.tube([u, v], .011, M, 4, caps=False, w=.3) for u, v in zip(pts[:-1], pts[1:])]
    strips(z, U, M, .4)
def cage(z, x, y, zz, power=26, top=None, layer='main'):
    """bulkhead lamp in a wire cage under a steel box"""
    top = top or z.top
    with z.at(T(x, y, zz)), z.lm(.5):
        z.cyl(0, .02, 0, .07, .07, 'mat_metalpaint_grey', 14, bot=True); z.lathe([(.001, -.13), (.03, -.125), (.052, -.09), (.056, -.03), (.05, .02)], 'emi_bulb', 14, w=.2); z.tube([(0, .09, 0), (0, top - y, 0)], .011, 'mat_steel', 6)
        for q in np.arange(6) * math.pi / 3: z.tube([(.074 * math.cos(q), .02, .074 * math.sin(q)), (.08 * math.cos(q), -.09, .08 * math.sin(q)), (.02 * math.cos(q), -.16, .02 * math.sin(q))], .0035, 'mat_steel', 4, w=.2)
    z.light('point', (x, y - .24, zz), '#ffd09a', power, layer, (.05,), fixture=True)      # under the glass, else the glass keeps it
def tilebacks(z, reg, y, holes=(), seed=1, wool=26, keep=()):
    """the back of a suspended ceiling: boards, tees, hanger wires, rolls of wool that a man in a hurry threw where they fell. holes = panels that are out: (x, z, w, d, strength)"""
    ho = unary_union([sbox(h[0] - h[2] / 2, h[1] - h[3] / 2, h[0] + h[2] / 2, h[1] + h[3] / 2) for h in holes]) if holes else Polygon(); r = random.Random(seed); x0, z0, x1, z1 = reg.bounds; q = reg.difference(ho); kp = unary_union([sbox(*k).buffer(.25) for k in keep]) if keep else Polygon()
    st = unary_union([sbox(i * .6, j * .6, i * .6 + .6 * r.choice((1, 1, 2)), j * .6 + .6) for i, j in ((r.randrange(int(x0 / .6), int(x1 / .6)), r.randrange(int(z0 / .6), int(z1 / .6))) for _ in range(int(reg.area / 11)))]); z.partition(q.buffer(0), [(st, 'mat_ceil_stain_back')], 'mat_board_back', '+y', y, .8)
    for ax, a, b, c0, c1, st, h in (('x', x0, x1, z0, z1, 1.2, .045), ('z', z0, z1, x0, x1, 1.2, .035)):
        T_ = []
        for c in np.arange(math.ceil(c0 / st) * st, c1, st):
            f = (LineString([(a, c), (b, c)]) if ax == 'x' else LineString([(c, a), (c, b)])).intersection(q); k = 0 if ax == 'x' else 1
            T_ += [(ax, *sorted((g.coords[0][k], g.coords[-1][k])), c, .007, y, y + h) for g in (f.geoms if hasattr(f, 'geoms') else [f]) if not g.is_empty and g.length > .3]
        strips(z, T_, 'mat_steel_worn')
    for h in holes:      # the light of the room below stands in the hole
        x, zz, w, d, p = h
        for a, b, pl, k in ((zz - d / 2, zz + d / 2, '+x', x - w / 2), (zz - d / 2, zz + d / 2, '-x', x + w / 2), (x - w / 2, x + w / 2, '+z', zz - d / 2), (x - w / 2, x + w / 2, '-z', zz + d / 2)): z.flat(sbox(a, y - .12, b, y + .02), pl, k, 'mat_board_back', w=.6)
        z.light('area', (x, y - .1, zz), '#ffdfb4', p * 16, 'main', (w * .9, d * .9), d=(0, 1, 0), spread=150); z.light('area', (x, y - .1, zz), '#ffd9a8', p * .5, 'emer', (w * .9, d * .9), d=(0, 1, 0), spread=150)
        z.box(x + w / 2 + .05, y + .02, zz - d / 2 + .1, x + w / 2 + .07 + w, y + .045, zz + d / 2 + .1, 'mat_board_back', b=.004) if not kp.intersects(Point(x + w, zz)) else None      # the panel, laid beside it
    n = 0
    while n < wool:
        x, zz = r.uniform(x0 + .7, x1 - .7), r.uniform(z0 + .7, z1 - .7); n += 1
        if not reg.buffer(-.6).contains(Point(x, zz)) or kp.intersects(Point(x, zz)) or ho.distance(Point(x, zz)) < 1.2: continue
        with z.at(T(x, y + .05, zz), RY(r.choice((0, 90)) + r.uniform(-7, 7))): z.box(-1.1 * r.uniform(.6, 1), 0, -.29, 1.1, .13 + .05 * r.random(), .29, 'mat_wool_pink', b=.06, seg=2)
def cans(z, pts, y, r=.13, p=5.):
    """backs of downlights: a warm ring burns round each of them where the hole was cut too wide"""
    for x, zz in pts:
        with z.at(T(x, y, zz)), z.lm(.5): z.lathe([(r, .0), (r, .2), (r * .75, .26), (.001, .26)], 'mat_steel_worn', 14, crease=40); z.tube([(0, .26, 0), (.1, .34, .05), (.42, .1, .2), (.7, .03, .3)], .009, 'mat_plastic_black', 5, w=.3); z.flat(circle(0, 0, r + .022, 18).difference(circle(0, 0, r + .002, 18)), '+y', .003, 'emi_leak', w=.2)
        z.light('disk', (x, y + .005, zz), '#ffdcae', p, 'main', (.34,), d=(0, 1, 0))
def tape(z, p, yaw, txt, w=.3):
    """a strip of masking tape with a word in felt pen, wound round the rail"""
    with z.at(T(*p), RY(yaw)): z.box(-w / 2, -.024, -.024, w / 2, .024, .024, 'mat_tape', b=.008, w=.7); line(z, txt, .026, -.013, 'mat_plastic_black', f='sans', d=.0245)
mat('mat_steel_worn', 'steelwork', '#9a9a96', 1., .85, .8, .8, nset='brasswork', mset='brasswork'); mat('mat_joist', 'laminate', '#5b4a40', 1.2, .1, .7, 1.); mat('mat_tape', 'smooth', '#cdbd92', 1., 0, .5, .4); mat('mat_ceil_stain_back', 'paint_ceil', '#8f7f66', 2., 0, .3, .8, nset='paint'); mat('mat_deck', 'corrugated', '#6d6b66', 1.5, .5, .7, 1.); mat('mat_wired', 'smooth', '#c9c39a', 1., 0, 1.1, .3); mats.M['mat_wired']['alpha'] = .35
mat('mat_foil', 'smooth', '#b9b3a4', 1., .6, .8, .6)
def studwall(z, sd, k, a, b, y0, y1, win=(), seed=0):
    """the back of a wall nobody finished: studs, foil batts between them, one inspection pane of wired glass here and there. sd = the side it stands on, seen from here"""
    with z.at(wfr(sd, k, 0, 0)):
        s = 1 if sd in 'ne' else -1; lo, hi = sorted((s * a, s * b)); R = sbox(lo, y0, hi, y1); W = [sbox(s * c - .55, y0 + 1.42, s * c + .55, y0 + 1.86) for c in win]; u = unary_union(W) if W else Polygon(); z.flat(R.difference(u), '+z', 0, 'mat_foil', w=.9); r = random.Random(seed); n = round((hi - lo) / .6)
        for i in range(n + 1): x = lo + (hi - lo) * i / n; (z.box(x - .02, y0, 0, x + .02, y1, .09, 'mat_joist', b=.003, w=.5) if not u.buffer(-.02).intersects(LineString([(x, y0), (x, y1)])) else [z.box(x - .02, p, 0, x + .02, q, .09, 'mat_joist', b=.003, w=.5) for p, q in ((y0, y0 + 1.42), (y0 + 1.86, y1))])
        for v in (y0, y1 - .04): z.box(lo, v, 0, hi, v + .04, .1, 'mat_joist', b=.003, w=.5)
        for i in range(n):      # wool pressed between the studs, sagging where the wire broke
            x = lo + (hi - lo) * (i + .5) / n; f = sbox(x - .27, y0 + .06, x + .27, y1 - .06).difference(u.buffer(.03))
            if r.random() < .8: [z.extrude(q.buffer(-.01), 0, .055 + .03 * r.random(), 'mat_wool_pink', bevel=.02) for q in polys(f) if q.area > .1]
        for w in W: x0, v0, x1, v1 = w.bounds; z.extrude(w.buffer(.05, join_style=2).difference(w), 0, .1, 'mat_metalpaint_grey', bevel=.006); z.flat(w, '+z', .03, 'mat_wired', w=.4); [z.box(q - .002, v0, .028, q + .002, v1, .034, 'mat_darkmetal', b=0, w=.2) for q in np.arange(x0 + .05, x1, .1)]
@zone
def cat_ring(z):
    """Over the ceiling of the hall, round the walls of the glass roof. Everything a customer sees as light is a warm leak here, seen from behind. Somebody took out one panel beside each chair and wrote on the rail what one sees from it"""
    y = z.y; well = sbox(-9.12, -5.12, 9.12, 5.12); z.reg = z.reg.difference(well); ws = walks(z); yc = 9.5
    chairs = [(6.4, 6.72, .56, 1.15, 5.), (0., -8.7, .6, .6, 2.6), (11.95, -8.0, .6, .6, 3.6), (13.35, 9.5, .6, .6, 3.2)]; fl = [(-13.4, -9.3), (0, -9.2), (13.4, -9.3), (-11.8, -3), (-11.8, 3), (12.35, -3), (12.35, 3), (-5, -9.1), (5, -9.1), (-9, 9), (-3, 9), (2, 9), (9.2, 9), (-13, 9), (-12.9, 0)]
    tilebacks(z, z.reg.buffer(.12), yc, chairs, 3, 44, ws); cans(z, fl, yc); [grating(z, w) for w in ws]
    handrail(z, ws, [(13.3, -.8, 14.4, .8), (-.75, -10.4, .75, -6.9), (11.2, 12.6, 12.8, 14.8)] + [(5.6, 7.2, 7.2, 7.6), (11.2, -7.2, 11.6, -6.1), (12.5, 10.3, 12.9, 11.7)], 12.05)
    z.walls([(0, z.h, 'mat_block_grey')], casing='mat_metalpaint_grey'); 
    for e in z.edges: z.flat(sbox(e['lo'], yc, e['hi'], y), e['plane'], e['k'], 'mat_block_grey', w=.6)
    for sd, k, a, b, w in (('s', -5.12, -9.12, 9.12, (-6.6, -2.2, 2.2, 6.6)), ('n', 5.12, -9.12, 9.12, (-6.6, -2.2, 2.2, 6.6)), ('e', -9.12, -5.12, 5.12, (-1.7, 1.7)), ('w', 9.12, -5.12, 5.12, (-1.7, 1.7))):
        studwall(z, sd, k, a, b, yc, z.top, w, ord(sd)); d = {'s': (0, .12, -1), 'n': (0, .12, 1), 'e': (-1, .12, 0), 'w': (1, .12, 0)}[sd]      # the glass roof glows behind the panes
        for c in w: z.light('area', (c, yc + 1.64, k + d[2] * .05) if sd in 'ns' else (k + d[0] * .05, yc + 1.64, c), '#ffdcb0', 60, 'main', (1., .4), d=d, u=(1, 0, 0) if sd in 'ns' else (0, 0, 1), spread=130); z.light('area', (c, yc + 1.64, k + d[2] * .05) if sd in 'ns' else (k + d[0] * .05, yc + 1.64, c), '#d9cdb4', 1.2, 'emer', (1., .4), d=d, u=(1, 0, 0) if sd in 'ns' else (0, 0, 1), spread=130)
    z.ceil('mat_deck'); joists(z, z.reg, 'z', 1.55, z.top)
    [z.box(a, z.top - .3, c - .07, b, z.top - .04, c + .07, 'mat_joist', b=.01) for a, b, c in ((-13.9, 13.9, -7.9), (-13.9, 13.9, 5.6))]
    for _, p in enumerate(L['lights']['main_cat_ring']['fittings'] + L['lights'].get('night_cat_ring', {}).get('fittings', [])): cage(z, p[0], p[1], p[2], 34)
    # air: a trunk round the outside with soft hoses that go down to the ceiling of the hall
    z.duct(-12.9, -9.2, -12.9, 14.2, yc + .1, .8, .62); z.duct(-12.4, 9.6, 10.4, 9.6, yc + .1, .8, .62); z.duct(-12.4, 13.2, 10.2, 13.2, yc + .15, .6, .45)
    for x, zz, tx, tz in ((-12.9, -4.6, -11.0, -8.9), (-6, 9.6, -6.2, 12), (0, 9.6, 1.2, 11.7), (6, 9.6, 6.3, 11.6), (-12.9, 6.4, -10.8, 8.6)):
        p = [A([x, yc + .72, zz]), A([x + (tx - x) * .3, yc + .98, zz + (tz - zz) * .3]), A([x + (tx - x) * .75, yc + .6, zz + (tz - zz) * .75]), A([tx, yc + .02, tz])]; c = [(1 - t) ** 3 * p[0] + 3 * t * (1 - t) ** 2 * p[1] + 3 * t * t * (1 - t) * p[2] + t ** 3 * p[3] for t in np.linspace(0, 1, 13)]; z.tube(c, .13, 'mat_foil', 12); [z.tube([c[i] * .52 + c[i + 1] * .48, c[i] * .48 + c[i + 1] * .52], .137, 'mat_foil', 12, w=.3) for i in range(12)]
    [z.pipe([(-13.7, h, q), (-1.25 + d, h, q), (-1.25 + d, h2, q), (1.25 - d, h2, q), (1.25 - d, h, q), (13.6, h, q)], rr, m, 3.) for h, h2, q, rr, m, d in ((11.3, 12.27, -9.7, .045, 'mat_metalpaint_oxblood', 0), (11.05, 12.18, -9.75, .03, 'mat_metalpaint_grey', .14))]      # up and over the way to the shops; z.trunking([(13.8, 11.7, -9.6), (13.8, 11.7, -.9)], .1, .06, 'mat_metalpaint_grey')
    # the hatch over the exit corridor, its ladder folded on it
    x, zz = 12, 13.5; z.box(x - .5, y + .012, zz - .75, x + .5, y + .05, zz + .75, 'mat_metalpaint_ochre', b=.01); z.box(x - .42, y + .05, zz - .67, x + .42, y + .062, zz + .67, 'mat_diamond', b=.003); z.tube([(x - .1, y + .06, zz - .5), (x - .1, y + .11, zz - .5), (x + .1, y + .11, zz - .5), (x + .1, y + .06, zz - .5)], .009, 'mat_steel', 7)
    for k in range(2): [z.box(x + s * .22 - .016, y + .075 + k * .05, zz - .42, x + s * .22 + .016, y + .115 + k * .05, zz + .62, 'mat_steel', b=.004) for s in (-1, 1)]; [z.tube([(x - .22, y + .095 + k * .05, zz - .34 + i * .25), (x + .22, y + .095 + k * .05, zz - .34 + i * .25)], .012, 'mat_steel', 6, w=.4) for i in range(4)]
    for p, yw, t in (((6.4, y + 1.08, 6.03), 180, 'FOUNTAIN'), ((11.37, y + 1.08, -6.62), 90, 'CAMP'), ((12.67, y + 1.08, 9.6), -90, 'W C'), ((-1.6, y + 1.08, -7.37), 0, 'STREET')): tape(z, p, yw, t, .26)
    for i in range(23): z.box(-.0 + 13.862, y + 1.28 + (i // 5 % 3) * .1, 8.2 + (i % 5) * .022 + (i // 15) * .16, 13.872, y + 1.35 + (i // 5 % 3) * .1, 8.206 + (i % 5) * .022 + (i // 15) * .16, 'mat_plastic_cream', b=0, w=.2)
    z.col(-9.2, y - .5, -5.2, 9.2, z.top, 5.2); safety(z)
@zone
def cat_home(z):
    """The walkway over Bellamy's Home. The store never had a ceiling: from here its eight rooms lie open like boxes, with the lamps on inside them, and every place where he hid has a chair above it"""
    y = z.y; H_ = [h['rect'] for h in L['holes'] if h['storey'] == 'C' and h['kind'] == 'open_ceiling']; op = unary_union([sbox(*h) for h in H_]).buffer(.01).buffer(-.01); ws = walks(z); yc = 9.5; low = z.reg.buffer(.12).difference(op.buffer(.1, join_style=2))
    tilebacks(z, low, yc, [(1.9, -20.4, .6, .6, 2.2), (-2.2, -13.2, .6, .6, 2.2)], 5, 52, ws); cans(z, [(-3, -12), (3.2, -12), (-6, -12), (6, -12), (-2.6, -25.5), (3, -25.5), (6, -30), (2.4, -31), (-2.6, -33.4), (4, -17), (-4, -17), (-8, -17), (-12, -14), (-16, -20), (-22, -20), (-24, -14)], yc)
    [grating(z, w) for w in ws]; handrail(z, ws, [(-.8, -10.9, .8, -9.5), (-14.6, -34.6, -13.4, -33.8)], 11.95); z.walls([(0, z.h, 'mat_block_grey')], casing='mat_metalpaint_grey')
    for e in z.edges:      # below the walk: block again, black where the store looks up
        f = sbox(e['lo'], 9.4, e['hi'], y); z.flat(f, e['plane'], e['k'], 'mat_ceil_black', w=.5)
    for p in polys(op):      # the edge of the open store: a black steel angle, and cloth that hangs behind it
        c = list(shapely.geometry.polygon.orient(p.intersection(sbox(*z.i)), 1.).exterior.coords)
        for a, b in zip(c[:-1], c[1:]):
            if abs(a[0] - b[0]) < 1e-6 and min(abs(a[0] - z.i[0]), abs(a[0] - z.i[2])) < .05 or abs(a[1] - b[1]) < 1e-6 and min(abs(a[1] - z.i[1]), abs(a[1] - z.i[3])) < .05: continue
            lo, hi = np.minimum(a, b), np.maximum(a, b); z.box(lo[0] - .05, 9.38, lo[1] - .05, hi[0] + .05, yc + .16, hi[1] + .05, 'mat_metalpaint_black', b=.01)
    z.ceil('mat_deck'); joists(z, z.reg, 'x', 2.05, z.top, .42, .8, off=.12)
    for x in (-21, -11, -1): z.box(x - .09, z.top - .5, z.i[1], x + .09, z.top - .02, z.i[3], 'mat_joist', b=.012); 
    for k in ('main_cat_home', 'night_cat_home'):
        for p in L['lights'].get(k, {}).get('fittings', []): cage(z, p[0], p[1], p[2], 90)
    # the lamps of the sets below throw their light up between the walls
    for x, zz, p in ((-18.4, -49, 5.5), (-11, -44, 6.5), (-27.6, -44.5, 5), (-20.2, -44, 6), (-8.4, -33.4, 5), (-16.6, -32.6, 5), (-27.4, -34, 4.5), (0, -43, 5.5), (6, -48, 4.5)): z.light('area', (x, 7.3, zz), '#ffd3a0', p * 30, 'main', (2.2, 2.2), d=(0, 1, 0), spread=120); z.light('area', (x, 7.3, zz), '#ffc792', p * .8, 'emer', (2.2, 2.2), d=(0, 1, 0), spread=120)
    # what a shop of 1992 hung from its roof: pipes with lamps on them, ducts, black
    for zz in (-49.6, -45.6, -36.6, -31.4): z.tube([(-30.7, 9.62, zz), (-5.3 if zz > -36 else 8.6, 9.62, zz)], .024, 'mat_metalpaint_black', 7); [z.tube([(x, 9.62, zz), (x, z.top - .4, zz)], .006, 'mat_steel_worn', 4, w=.3) for x in np.arange(-29, -6 if zz > -36 else 8, 3.4)]
    z.duct(-30.2, -47.6, 8.4, -47.6, 9.55, .9, .62, 'mat_metalpaint_black', 2.4); z.duct(-24.6, -30.4, -24.6, -11, yc + .1, .8, .6); z.duct(-24.2, -14.5, -1.4, -14.5, yc + .1, .8, .6); z.pipe([(2.2, 11.4, -10.4), (2.2, 11.4, -51.6)], .05, 'mat_metalpaint_oxblood', 3.2); z.pipe([(-3.4, 11.5, -10.4), (-3.4, 11.5, -27)], .035, 'mat_metalpaint_grey', 3.2)
    x, zz = -7, -29; z.box(x - .5, y + .012, zz - .62, x + .5, y + .05, zz + .66, 'mat_metalpaint_ochre', b=.01); z.box(x - .42, y + .05, zz - .54, x + .42, y + .062, zz + .58, 'mat_diamond', b=.003)
    for k in range(2): [z.box(x + s * .22 - .016, y + .075 + k * .05, zz - .5, x + s * .22 + .016, y + .115 + k * .05, zz + .5, 'mat_steel', b=.004) for s in (-1, 1)]; [z.tube([(x - .22, y + .095 + k * .05, zz - .4 + i * .25), (x + .22, y + .095 + k * .05, zz - .4 + i * .25)], .012, 'mat_steel', 6, w=.4) for i in range(4)]
    for p, yw, t in (((-13.33, y + 1.08, -35.2), -90, 'BELL'), ((-.67, y + 1.08, -38.2), 90, 'BEDS'), ((-6.33, y + 1.08, -33.4), -90, 'STAIRS')): tape(z, p, yw, t, .26)
    safety(z)
def pad(z, x0, z0, x1, z1): z.box(x0, z.y, z0, x1, z.y + .1, z1, 'mat_concrete', b=.012, skip='-y'); z.box(x0 - .004, z.y + .02, z0 - .004, x1 + .004, z.y + .085, z1 + .004, 'mat_metalpaint_ochre', b=0, skip='-y+y', w=.5)
@zone
def plant(z):
    """The motor room of the lift: the only room up here with a floor. The ropes go down through two slots in the slab, and when somebody calls the lift from below they begin to run"""
    y = z.y; x0, z0, x1, z1 = z.i; z.reg = z.reg.difference(sbox(17, -2, 20, 2)); way = LineString([(14, 0), (15.6, 0), (15.6, 3.3), (24, 3.3), (24, 5)]).buffer(.55, join_style=2)
    z.floor('mat_epoxy_grey', [(way.difference(way.buffer(-.06, join_style=2)), 'mat_metalpaint_ochre'), (sbox(21.4, -4.4, 23.4, -2.4), 'mat_bitumen')]); z.walls([(0, z.h, 'mat_brick_paint'), (0, 1.1, 'mat_block_slate'), (1.1, 1.14, 'mat_metalpaint_cream')], casing='mat_metalpaint_grey'); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete', [sbox(23.55, 4.55, 24.45, 5.45)])
    for zz in (-5.4, -2.6, 2.6, 5.9): z.box(x0, z.top - .22, zz - .1, x1, z.top, zz + .1, 'mat_joist', b=.01, skip='+y'); z.box(x0, z.top - .235, zz - .16, x1, z.top - .215, zz + .16, 'mat_joist', b=.004)
    for k in ('main_plant', 'night_plant'):
        for p in L['lights'].get(k, {}).get('fittings', []): z.tube_lamp(p[0], p[2], 1.3, z.top, 60, 'z' if p[2] == 0 else 'x', drop=.3, color=COOL)
    # the head of the shaft
    dr = sbox(-.8, 0, .8, 2.1)
    with z.at(T(17, y, 0), RY(-90)):
        z.flat(sbox(-2, 0, 2, z.h).difference(dr), '+z', 0, 'mat_metalpaint_grey'); [z.box(s * .8, 0, -.25, s * .92, 2.2, .05, 'mat_steel', b=.01) for s in (-1, 1)]; z.box(-.92, 2.1, -.25, .92, 2.2, .05, 'mat_steel', b=.01); z.box(1.12, 1.0, 0, 1.3, 1.34, .03, 'mat_steel', b=.01); z.flat(circle(1.21, 1.2, .034, 14), '+z', .031, 'emi_sign_orange', w=.2)
        line(z, 'M', .42, 1.5, 'mat_metalpaint_black', x=-1.5); [z.box(-2 + q * .98, 0, .0, -1.96 + q * .98, z.h, .012, 'mat_darkmetal', b=.003, w=.4) for q in range(5) if q not in (2,)]
    for pl, k, a, b in (('+z', 2, 17, 20), ('-z', -2, 17, 20), ('+x', 20, -2, 2)): z.partition(sbox(a, y, b, z.top), [(sbox(a, y, b, y + 1.1), 'mat_block_slate')], 'mat_brick_paint', pl, k)
    W = 'mat_wood_walnut'; a, b, cw = 17.24, 19.2, 1.0; ch = y + 2.28; z.flat(sbox(a, -cw, b, cw), '+y', y + .004, 'mat_vct_olive', w=.5); z.flat(sbox(a, -cw, b, cw), '-y', ch, 'mat_ceil_white', w=.5); z.flat(sbox(-cw, y, cw, ch), '-x', b, W, w=.5); [z.flat(sbox(a, y, b, ch), '+z' if s < 0 else '-z', s * cw, W, w=.5) for s in (-1, 1)]
    [z.flat(sbox(min(s * .8, s * cw), y, max(s * .8, s * cw), ch), '+x', a, 'mat_steel', w=.4) for s in (-1, 1)]; z.tube([(b - .05, y + .95, -.8), (b - .05, y + .95, .8)], .02, 'mat_brass', 8); z.flat(sbox(17.9, -.5, 18.6, .5), '-y', ch - .004, 'emi_panel_warm', w=.2); z.light('area', (18.25, ch - .03, 0), '#ffdcaa', 7, 'main', (.6, .9), fixture=True)
    z.col(17, y, -2, 20, z.top, -.8); z.col(17, y, .8, 20, z.top, 2); z.col(19.2, y, -2, 20, z.top, 2)
    # beam with a trolley over the machine; pads; ropes
    pad(z, 21.3, -4.25, 23.1, -2.55); pad(z, 20.0, -7.86, 22.35, -7.2); pad(z, 25.7, -6.5, 27.9, -2.7); pad(z, 25.7, 2.9, 27.9, 6.7); pad(z, 15.1, 4.6, 18.9, 6.6)
    z.box(20.2, z.top - .34, -3.5, 26, z.top - .22, -3.3, 'mat_metalpaint_ochre', b=.01); z.box(20.2, z.top - .36, -3.56, 26, z.top - .34, -3.24, 'mat_metalpaint_ochre', b=.004); z.box(23.9, z.top - .46, -3.52, 24.15, z.top - .3, -3.28, 'mat_metalpaint_oxblood', b=.02)
    for i in range(16): z.tube([(24.02, z.top - .46 - i * .06, -3.4), (24.02, z.top - .515 - i * .06, -3.4)], .009 if i % 2 else .013, 'mat_steel', 5, w=.3)
    for q in range(5): z.tube([(20.02, y + 1.02, -1.0 + q * .05 - .6), (21.6, y + .72, -3.3 + q * .05)], .008, 'mat_steel_worn', 5)
    z.box(20.0, y + .84, -1.75, 20.12, y + 1.16, -1.2, 'mat_plastic_black', b=.01)
    # air: from every handler up into the deck
    for x, zz in ((26.8, -4.6), (26.8, 4.8)): z.box(x - .45, y + 2.0, zz - .5, x + .45, z.top, zz + .5, 'mat_duct', b=.01); z.box(x - .5, y + 1.98, zz - .55, x + .5, y + 2.05, zz + .55, 'mat_steel', b=.006)
    z.box(16.4, y + 2.0, 5.2, 17.6, z.top, 6.0, 'mat_duct', b=.01); z.pipe([(28.6, y + .5, -7.6), (28.6, y + .5, 7.6)], .06, 'mat_metalpaint_bottle', 1.9); z.pipe([(28.6, y + .72, -7.6), (28.6, y + .72, 7.6)], .06, 'mat_metalpaint_oxblood', 1.9); [z.valve((28.5, y + .61, zz), 'x', .1) for zz in (-1.2, 1.4)]
    z.trunking([(20.6, y + 2.2, z0 + .06), (28.7, y + 2.2, z0 + .06)], .14, .08, 'mat_metalpaint_grey'); [z.trunking([(x, y + 2.05, z0 + .08), (x, y + 2.2, z0 + .08)], .1, .06, 'mat_metalpaint_grey') for x in (20.6, 21.7)]
    # water for the coils: a vessel on saddles, two pumps, one of them in pieces
    zc = -5.25; xt = 16.05; L_ = [(.001, -1.62), (.3, -1.58), (.48, -1.46), (.55, -1.28), (.55, 1.28), (.48, 1.46), (.3, 1.58), (.001, 1.62)]
    with z.at(T(xt, y + 1.0, zc), RX(90)): z.lathe(L_, 'mat_metalpaint_bottle', 32, crease=30); [z.lathe([(.555, q - .03), (.565, q - .03), (.565, q + .03), (.555, q + .03)], 'mat_steel_worn', 32, w=.5) for q in (-.9, 0, .9)]
    for q in (-.95, .95): z.box(xt - .5, y, zc + q - .07, xt + .5, y + .62, zc + q + .07, 'mat_metalpaint_grey', b=.012)
    z.pipe([(xt, y + 1.5, zc - .9), (xt, z.top - .3, zc - .9), (28.6, z.top - .3, zc - .9)], .055, 'mat_metalpaint_bottle', 2.4, sides=12); z.pipe([(xt, y + 1.5, zc + .9), (xt, z.top - .3, zc + .9), (24.9, z.top - .3, zc + .9)], .055, 'mat_metalpaint_oxblood', 2.4, sides=12)
    pad(z, 14.9, -3.2, 16.3, -2.1); [z.valve((xt, y + 1.75, zc + q), 'x', .11) for q in (-.9, .9)]
    for i, x in enumerate((15.25, 15.95)):      # pumps
        with z.at(T(x, y + .34, -2.65), RX(90)): z.lathe([(.001, -.42), (.12, -.4), (.14, -.34), (.14, .08), (.17, .1), (.17, .14), (.08, .16), (.08, .22), (.15, .24), (.19, .3), (.15, .4), (.001, .42)], 'mat_metalpaint_grey' if i else 'mat_metalpaint_oxblood', 20, crease=25); [z.box(-.147, -.32 + k * .05, -.012, .147, -.3 + k * .05, .012, 'mat_darkmetal', b=0, w=.2) for k in range(7)]
        z.box(x - .16, y + .1, -3.0, x + .16, y + .2, -2.3, 'mat_darkmetal', b=.01)
    z.col(xt - .56, y, -6.9, xt + .56, y + 1.6, -3.6); z.col(14.9, y, -3.2, 16.3, y + .55, -2.1)
    # mesh round the machine, with the gap where the gate was
    fx0, fz0, fx1, fz1 = 20.75, -4.75, 23.75, -1.95; F = [((fx0, fz0), (fx1, fz0)), ((fx1, fz0), (fx1, fz1)), ((fx0, fz1), (21.9, fz1)), ((22.9, fz1), (fx1, fz1))]; G = 'mat_metalpaint_ochre'
    for (a, b), (c, d) in F:
        for h in (.12, 1.42): z.tube([(a, y + h, b), (c, y + h, d)], .016, G, 7, w=.6)
        for q in (0, 1): z.tube([(a + (c - a) * q, y, b + (d - b) * q), (a + (c - a) * q, y + 1.42, b + (d - b) * q)], .02, G, 7, w=.6)
        n = round(math.dist((a, b), (c, d)) / .075); [z.tube([(a + (c - a) * i / n, y + .12, b + (d - b) * i / n), (a + (c - a) * i / n, y + 1.42, b + (d - b) * i / n)], .0028, 'mat_steel_worn', 3, caps=False, w=.15) for i in range(1, n)]; [z.tube([(a, y + .12 + 1.3 * k / 17, b), (c, y + .12 + 1.3 * k / 17, d)], .0028, 'mat_steel_worn', 3, caps=False, w=.15) for k in range(1, 17)]
        z.col(min(a, c) - .03, y, min(b, d) - .03, max(a, c) + .03, y + 1.42, max(b, d) + .03)
    # rope left over from the last change, coils of it, a drum
    for (x, zz, R) in ((18.6, -7.1, .34), (19.3, -6.95, .26)): [z.tube([((R - .02 * (k % 2)) * math.cos(q) + x, y + .03 + k * .028, (R - .02 * (k % 2)) * math.sin(q) + zz) for q in np.arange(20) * math.pi / 10], .013, 'mat_steel_worn', 5, closed=True, w=.4) for k in range(5)]
    # the way up: a coaming, a lid with a line of night round it
    for a_, b_, c_, d_ in ((23.5, 4.5, 23.56, 5.5), (24.44, 4.5, 24.5, 5.5), (23.56, 4.5, 24.44, 4.56), (23.56, 5.44, 24.44, 5.5)): z.box(a_, z.top - .02, b_, c_, 13.36, d_, 'mat_metalpaint_ochre', b=.004)
    z.flat(sbox(23.6, 4.6, 24.4, 5.4), '-y', 13.34, 'mat_metalpaint_grey', w=.6); z.box(23.62, 13.24, 4.98, 24.38, 13.28, 5.02, 'mat_steel', b=.006); z.flat(sbox(23.56, 4.56, 24.44, 5.44).difference(sbox(23.6, 4.6, 24.4, 5.4)), '-y', 13.35, 'emi_night_gap', w=.3); z.light('area', (24, 13.3, 5), '#c6cad0', 9, 'emer', (.7, .7), spread=100)
    with z.at(z.on('n', 24.4)): z.extrude(rrect(-.62, 1.0, .62, 1.85, .01), 0, .02, 'mat_osb', bevel=.004); [z.flat(sbox(u, v, u + .19, v + .26), '+z', .0215 + i * .0003, 'mat_paper' if i % 3 else 'mat_paper_yellow', w=.5) for i, (u, v) in enumerate(((-.55, 1.5), (-.32, 1.52), (-.55, 1.12), (-.08, 1.49), (.2, 1.5), (-.3, 1.1)))]; line(z, 'LIFT 1  M', .06, 1.72, 'mat_plastic_black', x=.35, d=.0215)
    with z.at(z.on('n', 18.4)): plate(z, 'LIFT MOTOR ROOM  NO ADMITTANCE', y=1.62, h=.07)
    z.vent('e', 0, 1.4, .9, .6); safety(z)
mats.emi('emi_night_gap', '#aeb3ba', .6, 'emer', light=False); mat('mat_epoxy_grey', 'concretefloor', '#8f8b80', 3., 0, 1., .8)
# =================================================================== under the sky
mats.emi('emi_nightsky', '#ffffff', .25, 'emer', set='nightsky', light=False); mats.M['emi_nightsky']['etex'] = 'nightsky'; [(mats.emi('emi_glassroof' + k, '#ffffff', e, 'emer', set='glassroof', light=False), mats.M['emi_glassroof' + k].update(etex='glassroof')) for k, e in (('', .34), ('_dim', .1))]; mats.emi('emi_sodium', '#ffb765', 9., 'main', light=False); mats.emi('emi_window_far', '#e8b878', .5, 'own', light=False)
mat('mat_silhouette', 'smooth', '#0b0b0b', 1., 0, .1, .1); mat('mat_puddle', 'gravel', '#86857f', 2., 0, 1.3, .07, mset='smooth'); mat('mat_puddle_lot', 'asphalt', '#8c8b86', 4., 0, 1.3, .06, mset='smooth'); mat('mat_zinc', 'laminate', '#8e8f8a', 1.2, .4, .85, 1.); mat('mat_paver', 'concretefloor', '#8a857a', 3., 0, .5, 1.)
mat('mat_paver_wet', 'concretefloor', '#54514b', 3., 0, 1.25, .7); mat('mat_paver_dry', 'concretefloor', '#6b675e', 3., 0, .6, 1.); mat('mat_joint_wet', 'asphalt', '#1d1c1a', 2., 0, .9, .5); mat('mat_puddle_paver', 'concretefloor', '#3a3834', 3., 0, 1.5, .05, mset='smooth'); mat('mat_tar_seam', 'asphalt', '#121211', 2., 0, 1.3, .3)
def puddle(r, x, zz, s):
    """water in a hollow: one closed soft outline, wider than deep"""
    ph = [r.uniform(0, 6.28) for _ in range(4)]; n = 48; R = lambda a: s * (1 + .20 * math.sin(2 * a + ph[0]) + .11 * math.sin(3 * a + ph[1]) + .06 * math.sin(5 * a + ph[2]) + .03 * math.sin(8 * a + ph[3])); return Polygon([(x + 1.3 * R(a) * math.cos(a), zz + R(a) * math.sin(a)) for a in (2 * math.pi * i / n for i in range(n))])
def sky(z, box, y, L_, hexc='#c9ccd1'):
    """what a covered night sky gives: a wide soft light without a direction. L_ = its brightness"""
    x0, z0, x1, z1 = box; z.light('area', ((x0 + x1) / 2, y, (z0 + z1) / 2), hexc, L_ * math.pi * (x1 - x0) * (z1 - z0), 'emer', (x1 - x0, z1 - z0))
@zone
def roof(z):
    """Gravel, a low wall, the sky. The only place in the building with air in it. The glass roof lies in its own pit and glows from below; a path of slabs leads from the hatch to it and on to the edge, where four bolts are left of the ladder"""
    y = z.y; x0, z0, x1, z1 = z.i; well = sbox(-9, -5, 9, 5); hat = sbox(23.5, 4.5, 24.5, 5.5); z.reg = z.reg.difference(well); r = random.Random(7)
    ways = [((23.2, 5.0), (10.2, 5.95)), ((10.2, 5.95), (10.2, -6.0)), ((14.0, 6.0), (14.0, 14.4)), ((23.2, 4.0), (28.0, -.4)), ((24.8, 5.4), (33.2, 12.6))]; slabs = []
    for a, b in ways:
        a, b = A(a), A(b); d = unit(b - a); n = int(np.linalg.norm(b - a) / .66)
        for i in range(n + 1): c = a + d * i * .66 + r.uniform(-.04, .04); slabs.append((c, math.degrees(math.atan2(-d[1], d[0])) + r.uniform(-4, 4)))
    pud = [puddle(r, x, zz, s) for x, zz, s in ((-11.6, 12.4, 1.0), (31.4, 12.4, 1.2), (31, -9.4, 1.5), (-11.4, -9.4, 1.1), (12.8, 9.4, .7), (20.6, -3.8, 1.3), (3.4, 9.8, 1.6), (-3, -8.8, 1.1), (17.2, 2.2, .8))]
    z.floor('mat_gravel', [(p, 'mat_puddle') for p in pud], minus=hat); 
    for c, w in slabs:
        with z.at(T(c[0], y, c[1]), RY(w)): z.box(-.3, -.01, -.3, .3, .032 + r.uniform(0, .012), .3, 'mat_paver', b=.008, skip='-y')
    # the low wall: block, felt turned up against it, zinc on top
    z.walls([(0, 1.1, 'mat_block_stone')], frames=False); 
    for e in z.edges: a, b = (e['lo'], e['hi']); ins = {'n': 1, 's': -1, 'w': 1, 'e': -1}[e['side']]; k = e['k']; out = k - ins * .24; q = lambda u0, ya, v0, u1, yb, v1, m, **kw: z.box(*((u0, ya, v0, u1, yb, v1) if e['ax'] == 'x' else (v0, ya, u0, v1, yb, u1)), m, **kw); q(a, y, k, b, y + .32, k + ins * .02, 'mat_bitumen', b=.006); q(a - .3, y + 1.1, min(out - ins * .05, k + ins * .06), b + .3, y + 1.14, max(out - ins * .05, k + ins * .06), 'mat_zinc', b=.012); [q(u - .012, y + 1.138, min(out - ins * .055, k + ins * .065), u + .012, y + 1.152, max(out - ins * .055, k + ins * .065), 'mat_zinc', b=.003, w=.5) for u in np.arange(a + 1, b, 2.)]; z.flat(sbox(a - .24, y - 1.2, b + .24, y + 1.1), {'n': '-z', 's': '+z', 'w': '-x', 'e': '+x'}[e['side']], out, 'mat_block_stone', w=.3)
    # the pit of the glass roof
    for pl, k, a, b in (('+z', -5, -9, 9), ('-z', 5, -9, 9), ('+x', -9, -5, 5), ('-x', 9, -5, 5)): z.flat(sbox(a, 10.45, b, y + .3), pl, k, 'mat_zinc')
    for a in ((-9.16, -5.16, 9.16, -5.0), (-9.16, 5.0, 9.16, 5.16), (-9.16, -5, -9, 5), (9, -5, 9.16, 5)): z.box(a[0], y, a[1], a[2], y + .3, a[3], 'mat_bitumen', b=.02, skip='-y'); z.box(a[0] - .04, y + .3, a[1] - .04, a[2] + .04, y + .34, a[3] + .04, 'mat_zinc', b=.01)
    yb, ry = 10.56, 12.86; n = 9
    for s in (-1, 1):
        for i in range(n):
            a, b = -9 + 2 * i + .05, -9 + 2 * i + 1.95
            for c in (.63, 1.27): z.tube([(a + c - .05, yb + .02, s * 5), (a + c - .05, ry + .02, 0)], .014, 'mat_zinc', 5, w=.4)
            for f0, f1 in ((0, .5), (.5, 1)): dim = (i * 7 + int(f0 * 2) * 3 + s * 2) % 5 == 0; z.quad((a, yb + (ry - yb) * f0, s * 5 * (1 - f0)), (b, yb + (ry - yb) * f0, s * 5 * (1 - f0)), (b, yb + (ry - yb) * f1, s * 5 * (1 - f1)), (a, yb + (ry - yb) * f1, s * 5 * (1 - f1)), 'mat_board_back' if (i, f0, s) in ((2, .5, 1), (6, 0, -1)) else 'emi_glassroof_dim' if dim else 'emi_glassroof', uv=[((i * 3 + s) % 4 / 4 + .006, f0), ((i * 3 + s) % 4 / 4 + .244, f0), ((i * 3 + s) % 4 / 4 + .244, f1), ((i * 3 + s) % 4 / 4 + .006, f1)])      # some panes were painted over, two are boarded
        for i in range(n + 1): x = -9 + 2 * i; z.tube([(x, yb + .03, s * 5), (x, ry + .03, 0)], .04, 'mat_zinc', 6, w=.6)
        z.tube([(-9, (yb + ry) / 2 + .03, s * 2.5), (9, (yb + ry) / 2 + .03, s * 2.5)], .035, 'mat_zinc', 6, w=.6)
    z.box(-9, ry - .02, -.16, 9, ry + .07, .16, 'mat_zinc', b=.02); [z.add([[(x, yb, -5), (x, yb, 5), (x, ry, 0)][::s]], 'mat_zinc', chart=True) for x, s in ((-8.99, 1), (8.99, -1))]
    rail = [(-9.5, -5.5), (9.5, -5.5), (9.5, 5.5), (-9.5, 5.5), (-9.5, -5.5)]; G = 'mat_steel_worn'      # rail round the pit
    for a, b in zip(rail[:-1], rail[1:]): a, b = A(a), A(b); n_ = round(np.linalg.norm(b - a) / 1.9); [z.tube([(a[0], y + h, a[1]), (b[0], y + h, b[1])], .021 if h > .8 else .015, G, 8) for h in (1.05, .6)]; [z.tube([(p[0], y, p[1]), (p[0], y + 1.05, p[1])], .02, G, 7, w=.6) for p in (a + (b - a) * i / n_ for i in range(n_))]
    z.col(-9.5, y, -5.5, 9.5, y + 1.05, 5.5)
    z.light('area', (0, 12.95, 0), '#e9e2c2', 110, 'emer', (15, 7), d=(0, 1, 0), spread=170)
    # hatch: upstand under the lid of the prop
    for a in ((23.42, 4.42, 24.58, 4.5), (23.42, 5.5, 24.58, 5.58), (23.42, 4.5, 23.5, 5.5), (24.5, 4.5, 24.58, 5.5)): z.box(a[0], y, a[1], a[2], y + .3, a[3], 'mat_bitumen', b=.012, skip='-y')
    # pipes on blocks, a trunk between the machines, one conductor with its clips
    for p, rr, m in (([(28, y + .22, -7.4), (28, y + .22, -10.6), (12.8, y + .22, -10.6), (12.8, y + .22, -9.6)], .06, 'mat_zinc'), ([(26.6, y + .2, -2.4), (22.4, y + .2, -2.4), (22.4, y + .2, 3.4)], .045, 'mat_metalpaint_ochre'), ([(28.4, y + .32, -1.7), (28.4, y + .32, 3.4), (25, y + .32, 3.4)], .05, 'mat_bitumen')):
        z.pipe(p, rr, m, 2.2, sides=10); [z.cbox(*(A(a) + (A(b) - A(a)) * (i + .5) / max(1, round(math.dist(a, b) / 2)) - A([0, a[1] - y - .07, 0])), .34, .14, .22, 'mat_concrete', b=.012) for a, b in zip(p[:-1], p[1:]) for i in range(max(1, round(math.dist(a, b) / 2)))]
    z.tube([(x0 + .05, y + 1.17, z1 + .1), (x1 - .1, y + 1.17, z1 + .1)], .006, 'mat_brass', 5, w=.4); [z.tube([(x, y + 1.17, z1 + .1), (x, y + 1.75, z1 + .1)], .008, 'mat_brass', 5, w=.4) for x in (-13.6, 4, 21, 33.7)]
    for x, zz in ((-12, 13), (32, 13), (32, -10), (-12, -10)): [z.tube([(x + .15 * math.cos(q), y, zz + .15 * math.sin(q)), (x + .12 * math.cos(q), y + .12, zz + .12 * math.sin(q)), (x, y + .17, zz)], .007, 'mat_darkmetal', 5, w=.3) for q in np.arange(8) * math.pi / 4]
    # four bolts and the pale marks of two feet: the ladder that is not there
    with z.at(z.on('e', 12)):
        for s in (-1, 1): z.flat(rrect(s * .28 - .06, .5, s * .28 + .06, .95, .01), '+z', .003, 'mat_block_grey_c', w=.6); [z.tube([(s * .28, v, 0), (s * .28, v, .045)], .011, 'mat_rust', 7, w=.4) for v in (.58, .86)]
        for s in (-1, 1): z.box(s * .28 - .05, 1.142, -.3, s * .28 + .05, 1.147, .05, 'mat_rust', b=.001)
    # the seat: two bricks and a board against the machine, a tin full of ends
    z.box(10.1, y + .3, 4.6 + 1.45, 11.2, y + .335, 4.95 + 1.45, 'mat_planks_old', b=.006); [z.box(x, y, 6.12, x + .2, y + .3, 6.32, 'mat_block_grey', b=.008) for x in (10.2, 10.9)]
    sky(z, (-30, -28, 50, 31), y + 11, .19)
def tree(z, r, x, zz, h, face='-z'):
    """a bare tree against the sky, flat: nobody will ever walk round it"""
    P = []
    def go(a, b, ang, ln, w, d):
        c = (a + ln * math.sin(ang), b + ln * math.cos(ang)); P.append(LineString([(a, b), c]).buffer(w, cap_style=1, resolution=2))
        if d > 0: [go(*c, ang + s * r.uniform(.22, .62), ln * r.uniform(.62, .84), w * .62, d - 1) for s in ((-1, 1) if r.random() < .8 else (-1, .1, 1))]
    go(x, 0, r.uniform(-.06, .06), h * .28, h * .018, 6); z.flat(unary_union(P).simplify(.02), face, zz, 'mat_silhouette', w=.05)
@zone
def night_view(z):
    """What lies round the mall at night: the lot, wet, with one sodium lamp that still burns; a road on which nobody comes; wires, bare trees, four lit windows a long way off. The sky behind it, with the light of a town that is somewhere else, belongs to the game (shader OneWatching/Sky). In front of the doors the paving, wet, with its joints; on the lower roof the back of the big sign.
    No lightmap: lamps die and the morning comes while one looks at it.
    Stands over the flat lot of `exterior` and is seen through the front doors and from the roof"""
    z.y = 0; z.st = 'G'; r = random.Random(3); lot = sbox(-62, 28.78, 62, 64)
    P = [puddle(r, x, zz, s) for x, zz, s in ((5.8, 34.5, 1.7), (-2.6, 38, 2.4), (1.6, 44.6, 1.5), (11, 41, 1.9), (-11, 34, 1.4), (-16, 46, 2.6), (22, 37, 2.2), (-28, 39, 2.0), (30, 50, 2.6), (3, 55, 2.8), (-6, 60, 1.6))]; ln = []
    for i in range(-15, 16): ln += [sbox(i * 2.8 - .06, 34.6, i * 2.8 + .06, 40), sbox(i * 2.8 - .06, 46, i * 2.8 + .06, 56.4)]
    ln += [sbox(-42.1, 51.14, 42.1, 51.26)]; old = [affinity.translate(q, .55, .3) for q in ln[::3]]
    # thirty-four years of tyres: the paint has gone where they turn, and what broke was closed with tar
    def crumbs(n, box, a, b): return unary_union([puddle(r, r.uniform(box[0], box[2]), r.uniform(box[1], box[3]), r.uniform(a, b)) for _ in range(n)])
    def crack(x, zz, n, step, turn): 
        q = [(x, zz)]; g = turn
        for _ in range(n): g += r.uniform(-.5, .5); q.append((q[-1][0] + step * math.cos(g), q[-1][1] + step * math.sin(g)))
        return LineString(q).buffer(r.uniform(.022, .045), cap_style=1, resolution=2)
    gone = unary_union([crumbs(150, (-43, 34.4, 43, 40.2), .08, .42), crumbs(170, (-43, 45.8, 43, 56.6), .08, .42)]); ln = [q.difference(gone) for q in ln]; old = [q.difference(gone) for q in old]
    tar = [crack(r.uniform(-30, 30), r.uniform(29.5, 58), r.randint(5, 14), .9, r.choice((0, 1.57, .6))) for _ in range(26)] + [sbox(-62, 42.9, 62, 42.98), sbox(-9.03, 28.78, -8.95, 64), sbox(13.0, 28.78, 13.08, 64)]
    patch = [sbox(-3.9, 30.1, -.7, 32.6), sbox(6.6, 35.4, 9.1, 39.9), sbox(-15.4, 36.2, -12.6, 38.0)]
    z.partition(lot, [(unary_union(patch), 'mat_joint_wet'), (unary_union(old), 'mat_roadline_old'), (unary_union(ln), 'mat_roadline_old'), (unary_union(tar), 'mat_tar_seam'), (sbox(-40, 28.84, 40, 28.95).difference(crumbs(70, (-40, 28.8, 40, 29.0), .05, .3)), 'mat_roadline_old')] + [(p, 'mat_puddle_lot') for p in P], 'mat_asphalt_wet', '+y', 0.)
    # the paving before the doors: slabs of a metre and a half, every second row moved by half; dry under the canopy except where people came in
    pave = sbox(-40, 24.13, 81, 28.78); J_ = [sbox(-40, q - .009, 81, q + .009) for q in (25.1, 26.6, 28.1)]
    for k, (a, b) in enumerate(((24.13, 25.1), (25.1, 26.6), (26.6, 28.1), (28.1, 28.78))): J_ += [sbox(x - .008, a, x + .008, b) for x in np.arange(-39.4 + .75 * (k % 2), 81, 1.5)]
    dry = sbox(-7.3, 24.13, 7.3, 28.0).difference(unary_union([crumbs(46, (-7.6, 27.5, 7.6, 28.2), .1, .36), crumbs(9, (-7.5, 24.2, -6.7, 28), .15, .4), crumbs(9, (6.7, 24.2, 7.5, 28), .15, .4)] + [crumbs(7, (-.9 + .1 * k, 24.2 + .55 * k, .7 + .05 * k, 25.0 + .55 * k), .07, .2) for k in range(7)]))
    drip = unary_union([puddle(r, x, 28.2 + r.uniform(-.04, .05), q) for x, q in ((-5.9, .3), (-4.1, .22), (-2.3, .42), (-.2, .2), (1.5, .48), (3.9, .26), (6.3, .36))]); wide = [puddle(r, x, zz, q) for x, zz, q in ((-10.2, 26.4, .9), (10.9, 25.7, .7), (17.4, 27.0, 1.1), (-18.3, 25.6, .8), (-26, 27, 1.0), (29, 26, .9))]
    z.partition(pave, [(dry, 'mat_paver_dry'), (unary_union(J_), 'mat_joint_wet'), (drip, 'mat_puddle_paver')] + [(p, 'mat_puddle_paver') for p in wide], 'mat_paver_wet', '+y', 0.)
    # the back of the big sign: backs of tin letters on a frame that leans on the lower roof. From the lot it says the name, from here it is a fence of holes
    with z.at(T(-2.4, 14.5, 23.3)):
        t, w = font.text('MERRYFIELD', 2.5, .2); t = affinity.translate(t, 0, 0); z.extrude(t, -.16, .0, 'mat_metalpaint_grey', back=True)
        for yy in (.35, 2.1): z.box(-w / 2 - .5, yy - .05, -.3, w / 2 + .5, yy + .05, -.18, 'mat_rust', b=0, w=.3)
        n_ = 9
        for k in range(n_):
            x = -w / 2 - .3 + (w + .6) * k / (n_ - 1); z.box(x - .05, -4.9, -.42, x + .05, 2.5, -.3, 'mat_rust', b=0, w=.3); z.tube([(x, 2.0, -.36), (x, -4.88, -3.6)], .035, 'mat_rust', 6, w=.3); z.tube([(x, -.9, -.36), (x, -4.88, -1.9)], .028, 'mat_rust', 6, w=.3)
            if k: z.tube([(x, -.6, -.36), (x - (w + .6) / (n_ - 1), -4.6, -.36)], .02, 'mat_rust', 5, w=.2)
        z.box(-w / 2 - .5, -.55, -.95, w / 2 + .5, -.5, -.35, 'mat_rust', b=0, w=.3)
    far = sbox(-170, -150, 170, 170).difference(unary_union([lot, sbox(-40, -52, 81, 28.78)])); road = sbox(-170, 68, 170, 76); z.partition(far, [(sbox(-170, 64, 170, 68), 'mat_soil_dark'), (road, 'mat_asphalt_wet'), (unary_union([sbox(-168 + i * 9, 71.9, -165 + i * 9, 72.08) for i in range(38)]), 'mat_roadline_old')], 'mat_soil_dark', '+y', -.012, .07)
    for a in ((-62, 63.8, -9, 64.05), (-2, 63.8, 62, 64.05)): z.box(a[0], 0, a[1], a[2], .15, a[3], 'mat_concrete', b=.02, w=.4)
    for i, x in enumerate((-22.4, 11.2, 33.6)):      # islands with what was planted in 1992
        z.box(x - 1.2, 0, 41.2, x + 1.2, .16, 44.8, 'mat_concrete', b=.05, w=.5); z.box(x - 1.05, .1, 41.35, x + 1.05, .19, 44.65, 'mat_soil', b=.02, w=.4)
        for k in range(9): a = r.uniform(0, 6.28); z.tube([(x + .1 * k - .4, .15, 43 + r.uniform(-1, 1)), (x + .1 * k - .4 + .25 * math.cos(a), .55, 43 + r.uniform(-.9, .9)), (x + .1 * k - .4 + .45 * math.cos(a), .8 + .3 * r.random(), 43 + r.uniform(-1, 1))], .008, 'mat_silhouette', 4, w=.2)
    # lamps: the one that burns, and its dead sisters
    for x, zz, on in ((4.7, 31.6, 1), (-22.4, 43, 0), (33.6, 43, 0), (11.2, 43, 0), (-44, 58, 0), (44, 58, 0)):
        H_ = 5.6 if on else 8.4; dx = -.5 if on else 0; z.cyl(x, 0, zz, .24, .62, 'mat_concrete', 16); z.tube([(x, .6, zz), (x, H_ - .5, zz)], .075, 'mat_metalpaint_grey', 10); z.tube([(x, H_ - .5, zz), (x + dx * .3, H_ - .16, zz - .1), (x + dx, H_ - .1, zz - .6 if on else zz - .9)], .045, 'mat_metalpaint_grey', 8)
        hx, hz = x + dx, (zz - .6 if on else zz - .9); z.box(hx - .17, H_ - .2, hz - .42, hx + .17, H_ - .04, hz + .22, 'mat_metalpaint_grey', b=.04); z.flat(rrect(hx - .13, hz - .36, hx + .13, hz + .06, .03), '-y', H_ - .203, 'emi_sodium' if on else 'mat_plastic_cream', w=.2)
    # the sign by the road: names out of fashion, then empty boards
    x, zz = -19.5, 61.4; [z.box(x + s * 2.1 - .16, 0, zz - .16, x + s * 2.1 + .16, 10.2, zz + .16, 'mat_metalpaint_grey', b=.02, w=.5) for s in (-1, 1)]; z.box(x - 2.7, 7.6, zz - .3, x + 2.7, 10.4, zz + .3, 'mat_enamel_oxblood', b=.05, w=.5)
    with z.at(T(x, 0, zz - .3), RY(180)): t, w = font.text('MERRYFIELD', .58, .2); z.extrude(affinity.translate(t, 0, 9.3), 0, .06, 'mat_plastic_cream'); t, w = font.text('MALL', .95, .2); z.extrude(affinity.translate(t, 0, 7.95), 0, .06, 'mat_plastic_cream')
    for i in range(4): z.box(x - 1.9, 3.1 + i * 1.1, zz - .16, x + 1.9, 4.05 + i * 1.1, zz + .16, 'mat_enamel_cream' if i != 2 else 'mat_metalpaint_black', b=.02, w=.4)
    # poles, wires, trees, houses
    pl = [(-150 + i * 34, 78.6) for i in range(10)]
    for i, (x, zz) in enumerate(pl): z.tube([(x, 0, zz), (x + .1, 9.4, zz)], .13, 'mat_silhouette', 6, w=.05); z.box(x - .06, 8.6, zz - 1.1, x + .16, 8.75, zz + 1.1, 'mat_silhouette', b=0, w=.05)
    for (a, za), (b, zb) in zip(pl[:-1], pl[1:]):
        for o in (-1, 0, 1): z.tube([(a + (b - a) * t, 8.8 - 1.5 * 4 * t * (1 - t) * .5, za + o) for t in np.linspace(0, 1, 9)], .022, 'mat_silhouette', 3, caps=False, w=.05)
    for i in range(24): tree(z, r, -150 + i * 13 + r.uniform(-4, 4), 90 + r.uniform(-4, 18), r.uniform(7, 12))
    for i in range(12): x = -140 + i * 25 + r.uniform(-5, 5); tree(z, r, x, -82 - r.uniform(0, 18), r.uniform(8, 13), '+z')
    for i, (x, w, h, lit) in enumerate(((-96, 9, 3.4, 0), (-74, 11, 3.2, 0), (-31, 9, 3.6, 1), (17, 12, 3.2, 1), (52, 10, 3.4, 0), (83, 11, 3.6, 0), (112, 9, 3.2, 0))):
        zz = 98 + (i * 7 % 5) * 2; z.flat(Polygon([(x - w / 2, 0), (x + w / 2, 0), (x + w / 2, h), (x + w / 2 + .5, h - .1), (x + w * .1, h + 2.6), (x - w * .1, h + 2.6), (x - w / 2 - .5, h - .1), (x - w / 2, h)]), '-z', zz, 'mat_silhouette', w=.05)
        if lit: [z.flat(sbox(x + q, 1.1, x + q + .9, 2.2), '-z', zz - .05, 'emi_window_far', w=.05) for q in (-2.2, -1.1)]; z.flat(sbox(x - 1.35, 1.1, x - 1.05, 2.2), '-z', zz - .07, 'mat_silhouette', w=.05)
    # the building itself, as the roof sees it: lower roofs, their walls towards the lot
    M = 'mat_gravel'
    def block(x0, z0, x1, z1, y0, y1, sides='nswe', par=.5):
        z.flat(sbox(x0, z0, x1, z1), '+y', y1 - par, M, w=.12); [z.flat(sbox(*(q)), pl, k, 'mat_brick_paint', w=.12) for s, pl, k, q in (('n', '-z', z0, (x0, y0, x1, y1)), ('s', '+z', z1, (x0, y0, x1, y1)), ('w', '-x', x0, (z0, y0, z1, y1)), ('e', '+x', x1, (z0, y0, z1, y1))) if s in sides]
        for a in ((x0, z0, x1, z0 + .3), (x0, z1 - .3, x1, z1), (x0, z0, x0 + .3, z1), (x1 - .3, z0, x1, z1)): z.box(a[0], y1 - par, a[1], a[2], y1, a[3], 'mat_zinc', b=0, skip='-y', w=.12)
    block(-31, -52.2, 9.2, -12.3, 0, 12.9); block(-36.2, -12.2, -14.3, 23.98, 6.7, 10.1); block(-14.2, 15.2, 34, 23.98, 6.7, 10.1, 'swe'); block(9.3, -27.2, 34, -12.3, 0, 10.1, 'nwe'); block(34.3, -27.2, 81, 14, 0, 5.6)
    for x, zz, w, d, h in ((-26, -40, 3, 2, 1.7), (-14, -22, 2.4, 1.6, 1.3), (-2, -34, 3, 2, 1.7), (46, -12, 4, 2.2, 1.5), (62, 4, 3, 2, 1.5), (-26, 4, 3, 2.2, 1.5), (24, 19, 2, 1.4, 1.2)):
        y_ = 12.4 if zz < -13 and x < 9 else 5.1 if x > 34 else 9.6; z.box(x - w / 2, y_, zz - d / 2, x + w / 2, y_ + h, zz + d / 2, 'mat_zinc', b=.03, skip='-y', w=.2); z.cyl(x - w * .2, y_ + h, zz, d * .3, .2, 'mat_darkmetal', 12, w=.2)
mat('mat_soil_dark', 'soil', '#4d4a40', 2.4, 0, .5, 1.)
# =================================================================== behind the shut doors
@zone
def first_aid(z):
    """Two beds, a lamp on an arm, a curtain that is drawn round the second bed and has been since the last man lay there. A cupboard with a green cross, one row of it empty. Beside it the shelf of what people lost"""
    y = z.y; x0, z0, x1, z1 = z.i
    z.floor('mat_vct_stone', [(z.reg.difference(z.reg.buffer(-.3, join_style=2)), 'mat_vct_olive'), (LineString([(27.2, 15), (27.2, 17.2), (25.0, 18.6), (25.0, 21.6)]).buffer(.45), 'mat_lino_hosp_worn')]); z.walls([(0, 4.4, 'mat_wall_bone'), (0, 1.5, 'mat_glaze_bone'), (1.42, 1.5, 'mat_glaze_bottle'), (0, .2, 'mat_glaze_bottle')], casing='mat_enamel_cream'); z.rail('mat_enamel_cream', 1.5, [(0, 0), (.016, .004), (.016, .02), (0, .028)])
    hc = 3.3; lamps = fittings('first_aid'); z.ceil('mat_ceil_tile', y=y + hc, shapes=z.stains(4)); z.crown('mat_wall_bone', .06)
    for x, _, zz in lamps: z.troffer(x, zz, .6, 1.2, y + hc, 62)
    z.services(y + hc, [sbox(x - .4, zz - .7, x + .4, zz + .7) for x, _, zz in lamps], air=30, talk=30, air_a=.5)
    # rail and curtain round the second bed; the first one is tied back
    yr = y + 2.25; bed = lambda zc: [(x0, zc - .72), (24.3, zc - .72), (24.62, zc - .5), (24.62, zc + .5), (24.3, zc + .72), (x0, zc + .72)]
    for zc in (21.3, 18.6):
        z.tube([(x, yr, zz) for x, zz in bed(zc)], .012, 'mat_chrome', 8); [z.tube([(x, yr, zz), (x, y + hc, zz)], .006, 'mat_chrome', 5, w=.4) for x, zz in ((24.3, zc - .72), (24.3, zc + .72), (23.2, zc - .72), (23.2, zc + .72))]
    C = 'mat_cloth_cream_dull'
    with z.at(T(24.62, 0, 21.3), RY(90)): z.curtain(-.5, .5, y + .32, yr - .02, C, 9, .035, two=True)
    with z.at(T(0, 0, 21.3 - .72)): z.curtain(x0 + .35, 24.3, y + .32, yr - .02, C, 16, .035, two=True)
    with z.at(T(0, 0, 21.3 + .72)): z.curtain(x0 + .9, 24.3, y + .32, yr - .02, C, 14, .035, two=True)
    with z.at(T(0, 0, 18.6 + .72)): z.curtain(x0 + .04, x0 + .42, y + .32, yr - .02, C, 7, .045, two=True); z.tube([(x0 + .02, y + 1.15, .06), (x0 + .44, y + 1.12, .07)], .012, 'mat_cloth_cream', 6, w=.4)
    with z.at(T(0, 0, 18.6 - .72)): z.curtain(x0 + .04, x0 + .40, y + .32, yr - .02, C, 7, .045, two=True)
    # examination lamp: a dish on a jointed arm, turned to the wall
    p = [(22.12, y + 2.0, 19.94), (22.75, y + 2.36, 19.6), (23.4, y + 2.06, 19.1)]; z.box(22.12, y + 1.8, 19.84, 22.2, y + 2.2, 20.04, 'mat_enamel_cream', b=.01); [z.tube([a, b], .018, 'mat_enamel_cream', 8) for a, b in zip(p[:-1], p[1:])]; [z.sphere(*q, .035, 'mat_chrome', 12, 8, w=.5) for q in p[1:]]
    with z.at(T(*p[2]), RZ(28), RX(16), T(0, -.12, 0)): z.lathe([(.001, .1), (.09, .1), (.2, .04), (.235, -.03), (.24, -.035)], 'mat_enamel_cream', 26, crease=40); [z.lathe([(.23, -.03), (.19, .03), (.08, .08), (.001, .085)], 'mat_chrome', 26, flip=q) for q in (True, False)]; z.sphere(0, .0, 0, .035, 'mat_plastic_white', 12, 7, w=.3)
    # cupboard with glass doors: three rows full, one empty, and dust round the place of the box
    with z.at(z.on('e', 17.4)):
        z.extrude(sbox(-.55, 1.0, .55, 2.05).difference(sbox(-.5, 1.05, .5, 2.0)), 0, .24, 'mat_enamel_cream', bevel=.008); z.flat(sbox(-.5, 1.05, .5, 2.0), '+z', .01, 'mat_enamel_stone'); [z.box(-.5, v, .01, .5, v + .012, .2, 'mat_enamel_stone', b=.002) for v in (1.28, 1.52, 1.76)]; rr = random.Random(2)
        for v in (1.062, 1.532, 1.772):
            u = -.46
            while u < .4: w = rr.uniform(.05, .12); h = rr.uniform(.08, .17); z.box(u, v, .05, u + w, v + h, .15, rr.choice(('mat_plastic_cream', 'mat_enamel_ochre', 'mat_cardboard', 'mat_enamel_bottle', 'mat_plastic_brown')), b=.004, w=.5) if rr.random() < .7 else z.cyl(u + w / 2, v, .1, w / 2, h, rr.choice(('mat_plastic_brown', 'mat_enamel_cream')), 10, w=.5); u += w + rr.uniform(.01, .07)
        z.box(-.005, 1.04, .225, .005, 2.01, .245, 'mat_enamel_cream', b=.002)
        with z.at(T(0, 2.32, 0)): z.extrude(rrect(-.2, -.2, .2, .2, .02), 0, .02, 'mat_enamel_cream', bevel=.004); z.flat(unary_union([sbox(-.045, -.14, .045, .14), sbox(-.14, -.045, .14, .045)]), '+z', .0205, 'mat_enamel_bottle')
    # sink: glazed back, mirror, towel box. Eye chart
    with z.at(z.on('n', 24.6)):
        z.extrude(rrect(-.24, 1.36, .24, 1.98, .01), 0, .012, 'mat_chrome', bevel=.003); z.extra['mirror'] = dict(rect_x=[24.36, 24.84], y=[1.36, 1.98], z=round(z0 + .013, 3), normal=[0, 0, 1]); z.box(.42, 1.2, 0, .7, 1.56, .12, 'mat_enamel_cream', b=.01); z.box(.48, 1.17, .02, .64, 1.21, .1, 'mat_paper', b=0)
    with z.at(z.on('e', 22.9)):
        z.extrude(rrect(-.2, 1.2, .2, 1.98, .006), 0, .012, 'mat_plastic_cream', bevel=.003); v = 1.84
        for h, t in ((.11, 'E'), (.072, 'F P'), (.052, 'T O Z'), (.036, 'L P E D'), (.024, 'P E C F D'), (.016, 'E D F C Z P')): line(z, t, h, v - h, 'mat_plastic_black', d=.0125); v -= h + .038
    with z.at(z.on('s', 26.4)): outlet(z, 0); outlet(z, .1); plate(z, 'LOST PROPERTY  ASK SECURITY', y=2.0, h=.055)
    with z.at(z.on('n', 26.2)): switch(z, .28)
    for zz in (18.2, 20.9): 
        with z.at(z.on('w', zz)): z.box(-.5, .95, 0, .5, 1.08, .05, 'mat_enamel_cream', b=.01); outlet(z, -.3, .985); outlet(z, -.18, .985); z.flat(circle(.25, 1.015, .022, 12), '+z', .0505, 'mat_enamel_bottle', w=.3)
    z.vent('s', 23.2, 2.6, .6, .3); safety(z, y + hc)
mat('mat_lino_hosp_worn', 'vct_plain', '#c4b795', 2.4, 0, 1.25, .8, nset='vct', mset='vct'); mat('mat_cloth_cream_dull', 'smooth', '#d3c7aa', .8, 0, .1, 1., nset='velvet')
@zone
def mgmt(z):
    """Centre Management, moved out in March. The carpet remembers the desks; the sockets hang from the wall; the plate of the door lies on the sill inside"""
    y = z.y; x0, z0, x1, z1 = z.i; D = [sbox(16.2, 17.2, 17.8, 18.0), sbox(16.2, 19.6, 17.8, 20.4), sbox(19.6, 20.8, 21.4, 21.7), sbox(20.9, 16.2, 21.86, 19.2)]
    z.floor('mat_carpet_taupe', [(d, 'mat_carpet_grey') for d in D]); z.walls([(0, 3., 'mat_wall_stone')] + [(0, .1, 'mat_wall_smoke')], casing='mat_wood_smoked'); z.skirting('mat_wood_smoked', .1, .014); z.ceil('mat_ceil_tile', y=y + 3., shapes=z.stains(4))
    with z.at(z.on('n', 19.3)): z.extrude(sbox(-.59, 0, .59, 2.19).difference(sbox(-.5, -1, .5, 2.1)), 0, .03, 'mat_wood_smoked', bevel=.006); z.extrude(sbox(-.5, .008, .5, 2.1), 0, .014, 'mat_wood_walnut', bevel=.003); z.flat(sbox(-.36, 1.05, .36, 1.94), '+z', .016, 'mat_cardboard'); [z.flat(sbox(a, b, a + .3, b + .04), '+z', .0165, 'mat_tape', w=.4) for a, b in ((-.4, 1.9), (.1, 1.9), (-.4, 1.04), (.1, 1.04))]
    with z.at(z.on('e', 18)): [z.flat(rrect(a, b, a + w, b + h, .004), '+z', .003, 'mat_wall_bone', w=.6) for a, b, w, h in ((-1.6, 1.3, .8, .56), (-.4, 1.2, .5, .7), (.6, 1.35, .9, .6))]; [z.sphere(a, b, .006, .006, 'mat_steel', 6, 4, w=.2) for a, b in ((-1.2, 1.9), (-.15, 1.94), (1.05, 1.99))]
    for sd, v in (('w', 17.6), ('w', 20), ('s', 20.4)):
        with z.at(z.on(sd, v)): outlet(z, 0); outlet(z, .09); z.tube([(.25, .36, .004), (.27, .3, .05), (.3, .12, .09), (.42, .02, .16), (.6, .012, .3)], .004, 'mat_plastic_cream', 5, w=.3)
    z.box(15.3, y, 23.2, 15.9, y + .34, 23.7, 'mat_cardboard', b=.006); z.tube([(18.5, y + 3., 20), (18.52, y + 2.1, 20.02), (18.46, y + 1.7, 20)], .005, 'mat_plastic_black', 5, w=.3); z.flat(rrect(21.2, 23.3, 21.6, 23.4, .003), '+y', y + .012, 'mat_brass', w=.5)
    z.troffer(17.4, 18.3, 1.2, .6, y + 3., 40); [z.flat(sbox(a - .59, b - .29, a + .59, b + .29), '-y', y + 2.997, 'mat_darkmetal') for a, b in ((20.1, 21.3),)]      # one fitting left, one hole where they took the other
    z.services(y + 3., [sbox(16.6, 17.8, 18.2, 18.8), sbox(19.3, 20.8, 20.9, 21.8), sbox(18.2, 19.7, 18.8, 20.3)], air=30, talk=30); safety(z, y + 3.)
@zone
def meter_room(z):
    """Belongs to the power company, not to the mall. Forty-eight meters behind glass, one for every shop there ever was: forty-seven stand still"""
    y = z.y; x0, z0, x1, z1 = z.i; z.floor('mat_concrete_floor', [(sbox(25.4, -32.4, 30.6, -31.4), 'mat_rubber')]); z.walls([(0, z.h, 'mat_brick_paint'), (0, 1.2, 'mat_block_slate')], casing='mat_metalpaint_grey'); z.ceil('mat_ceil_concrete')
    with z.at(z.on('n', 28)):
        z.extrude(rrect(-2.6, .55, 2.6, 2.75, .02), 0, .06, 'mat_metalpaint_grey', bevel=.01)
        for i in range(12):
            for j in range(4):
                u, v = -2.36 + i * .41, .66 + j * .52; on = (i, j) == (8, 2); z.extrude(rrect(u, v, u + .3, v + .42, .02), .06, .15, 'mat_enamel_smoke', bevel=.008, wside=.4); z.extrude(rrect(u + .03, v + .15, u + .27, v + .39, .05), .15, .175, 'mat_plastic_cream', bevel=.006, wside=.4); [z.flat(circle(u + .06 + q * .06, v + .32, .022, 10), '+z', .1755, 'mat_plastic_black', w=.2) for q in range(4)]; z.flat(sbox(u + .06, v + .2, u + .24, v + .222), '+z', .1755, 'mat_steel' if not on else 'mat_metalpaint_oxblood', w=.3); line(z, str(i + 1 + j * 12), .035, v + .06, 'mat_plastic_cream', x=u + .15, d=.151)
        z.box(-2.6, 2.86, 0, 2.6, 3.06, .2, 'mat_metalpaint_grey', b=.01); [z.tube([(-2.2 + q * .82, 2.75, .05), (-2.2 + q * .82, 2.86, .05)], .03, 'mat_darkmetal', 8, w=.4) for q in range(6)]
    for i, zz in enumerate((-31.9, -30.9, -29.9)): z.box(x0, y, zz - .48, x0 + .6, y + 2.1, zz + .48, 'mat_metalpaint_bottle', b=.014); z.box(x0 + .6, y + 1.0, zz + .36, x0 + .63, y + 1.18, zz + .4, 'mat_steel', b=.004); z.col(x0, y, zz - .5, x0 + .62, y + 2.1, zz + .5); [z.flat(circle(zz - .2 + q * .2, y + 1.7, .025, 10), '+x', x0 + .602, 'mat_enamel_ochre' if q else 'mat_enamel_bottle', w=.2) for q in range(3)]
    with z.at(z.on('s', 28)): z.extrude(sbox(-.59, 0, .59, 2.19).difference(sbox(-.5, -1, .5, 2.1)), 0, .04, 'mat_metalpaint_grey', bevel=.006); z.extrude(sbox(-.5, .01, .5, 2.1), 0, .02, 'mat_metalpaint_grey', bevel=.003); z.box(.28, 1.0, .02, .44, 1.05, .08, 'mat_steel', b=.01)
    with z.at(wfr('n', -27 + .121, y, 28)):      # the same leaf from the corridor: no handle on this side
        z.extrude(sbox(-.59, 0, .59, 2.19).difference(sbox(-.5, -1, .5, 2.1)), 0, .034, 'mat_metalpaint_grey', bevel=.006); z.extrude(sbox(-.5, .01, .5, 2.1), 0, .016, 'mat_metalpaint_slate_', bevel=.003); z.flat(circle(.4, 1.02, .022, 12), '+z', .0165, 'mat_plastic_black', w=.3); z.extrude(rrect(-.2, 1.36, .2, 1.68, .01), .016, .02, 'mat_enamel_ochre', bevel=.002); line(z, 'DANGER', .066, 1.57, 'mat_plastic_black', d=.0205); line(z, '400 V', .13, 1.4, 'mat_plastic_black', d=.0205)
        [z.box(-.42, .12 + q * .035, .016, .42, .132 + q * .035, .026, 'mat_metalpaint_grey', b=0, w=.3) for q in range(9)]
    for x, _, zz in fittings('meter_room') or [(28, 0, -29.4)]: z.tube_lamp(x, zz, 1.3, z.top, 66, 'x', drop=.7, color=COOL)
    z.trunking([(x0 + .3, y + 2.96, -31.9), (x0 + .3, y + 2.96, -27.4)], .3, .1, 'mat_metalpaint_grey'); safety(z)
mat('mat_metalpaint_slate_', 'laminate', '#596067', 1.2, .15, .95, 1.)
