from lib.arch import *
from lib import mats
from .concourse import WARM, lift_block
from .shops import track, bignum
from .upper import service_walls
Z = {}
def zone(f): Z[f.__name__] = f; return f
COOL = '#e2f0dc'
def corridor(z, lamps, dado='mat_block_stone', casing='mat_metalpaint_grey', stripes=()):
    """each corridor has the colour of its side of the house, as the plan on the wall says"""
    z.floor('mat_concrete_floor', list(stripes)); z.walls([(0, 4.2, 'mat_brick_paint'), (0, 1.2, dado), (1.2, 1.24, 'mat_metalpaint_yellow')], casing=casing); z.skirting('mat_concrete_dark', .1, .012); z.ceil('mat_ceil_concrete')
    for l in lamps: z.tube_lamp(l[0], l[1], 1.3, z.y + 3.3, l[3] if len(l) > 3 else 58, l[2], drop=.45, broken=len(l) > 4, color=COOL)
mats.mat('mat_concrete_tyre', 'concretefloor', '#b1a999', 3., 0, .8, 1.); mats.mat('mat_concrete_oil', 'concretefloor', '#867d70', 3., 0, 1.2, .8)
def stain(cx, cz, r, seed, sx=1., sz=1.):
    q = random.Random(seed); a = [q.uniform(0, 6.28) for _ in range(4)]
    return Polygon([(cx + sx * r * k * math.cos(t), cz + sz * r * k * math.sin(t)) for t in np.linspace(0, 2 * math.pi, 44, endpoint=False) for k in [1 + .13 * math.sin(2 * t + a[0]) + .1 * math.sin(3 * t + a[1]) + .06 * math.sin(7 * t + a[2]) + .04 * math.sin(11 * t + a[3])]])
def slab(z, seed, oil=(), drains=(), gone=(), tracks=(), bay=(6., 6.), patch=()):
    """what thirty years leave on a cast floor: sealed joints in bays, floor drains, oil under what leaked, tyre marks, the footprint and the cut bolts of a machine that was sold. Goes under the painted lanes"""
    q = random.Random(seed); x0, z0, x1, z1 = z.i; S = []; y = z.y
    for x, zz, w, d in patch: S += [(sbox(x - w / 2, zz - d / 2, x + w / 2, zz + d / 2), 'mat_concrete')]
    for pts in tracks:
        pts = np.array(pts, float)
        for _ in range(4): pts = np.concatenate([pts[:1], np.stack([.75 * pts[:-1] + .25 * pts[1:], .25 * pts[:-1] + .75 * pts[1:]], 1).reshape(-1, 2), pts[-1:]])      # a truck does not turn on the spot
        l = LineString(pts); [S.append((l.parallel_offset(.42, sd).buffer(.06, cap_style=2).difference(unary_union([stain(*l.interpolate(q.uniform(0, l.length)).coords[0], .7, q.random()) for _ in range(max(2, int(l.length / 2.4)))])), 'mat_concrete_tyre')) for sd in ('left', 'right')]
    for i, (x, zz, r) in enumerate(oil): S += [(stain(x, zz, r, seed + i, q.uniform(.8, 1.3), q.uniform(.7, 1.1)), 'mat_concrete_tyre'), (stain(x + r * .1, zz, r * .5, seed + 40 + i), 'mat_concrete_oil')]
    for x, zz, w, d in gone:
        g = sbox(x - w / 2, zz - d / 2, x + w / 2, zz + d / 2); S += [(g.buffer(.05, join_style=2), 'mat_concrete_dark'), (g, 'mat_concrete')]
        for a in (-1, 1):
            for b in (-1, 1): z.cyl(x + a * (w / 2 - .09), y, zz + b * (d / 2 - .09), .016, .035, 'mat_rust', 8)
    lines = [sbox(v - .007, z0, v + .007, z1) for v in np.arange(math.ceil(x0 / bay[0]) * bay[0], x1 - .3, bay[0])] + [sbox(x0, v - .007, x1, v + .007) for v in np.arange(math.ceil(z0 / bay[1]) * bay[1], z1 - .3, bay[1])]
    S += [(unary_union(lines), 'mat_rubber')]
    for x, zz in drains:
        S += [(sbox(x - .24, zz - .24, x + .24, zz + .24), 'mat_concrete_dark'), (sbox(x - .17, zz - .17, x + .17, zz + .17), 'mat_plastic_black')]
        [z.box(x - .165, y + .001, zz - .15 + k * .05, x + .165, y + .008, zz - .125 + k * .05, 'mat_steel', b=0, w=.5) for k in range(7)]
    return S
def pipes(z, a, b, ax, wall, y=3.55):
    """bundle along a corridor; wall = coordinate of the bundle axis, sg = direction into the room"""
    c, sg = wall; Y = z.y + y; P = (lambda t, o: (t, Y, c + sg * o)) if ax == 'x' else (lambda t, o: (c + sg * o, Y, t))
    for o, dy, r, m in ((.16, .22, .075, 'mat_metalpaint_red'), (.36, .22, .05, 'mat_metalpaint_grey'), (.16, .0, .045, 'mat_rust'), (.33, .0, .06, 'mat_metalpaint_green')): p, q = A(P(a, o)), A(P(b, o)); p[1] += dy; q[1] += dy; z.tube([p, q], r, m, 10); [z.tube([p + (q - p) * t - unit(q - p) * .03, p + (q - p) * t + unit(q - p) * .03], r * 1.2, 'mat_darkmetal', 10, w=.4) for t in np.linspace(.05, .95, max(2, int(abs(b - a) / 2.2)))]
    n = max(2, int(abs(b - a) / 2.4))
    for i in range(n):
        t = a + (b - a) * (i + .5) / n; p, q = A(P(t, 0)), A(P(t, .48)); z.box(*(np.minimum(p, q) - (.02, .11, .02)), *(np.maximum(p, q) + (.02, -.07, .02)), 'mat_darkmetal', b=.004, w=.5)
@zone
def svc_west(z):
    corridor(z, [(-28, 0, 'x'), (-22, 0, 'x', 58, 1), (-16, 0, 'x')], 'mat_block_slate', stripes=[(sbox(-31, -.06, -11, .06), 'mat_metalpaint_blue')]); pipes(z, -30.9, -11, 'x', (-1.88, 1)); z.duct(-30.8, 1.3, -11, 1.3, z.y + 3.45, .7, .5)
    with z.at(z.on('n', -16)): t, w = font.text('STORAGE', .34, .2); z.flat(affinity.translate(t, 0, 1.65), '+z', .004, 'mat_metalpaint_black')
    with z.at(z.on('s', -16.5)): t, w = font.text('RECORDS', .34, .2); z.flat(affinity.translate(t, 0, 1.65), '+z', .004, 'mat_metalpaint_black')
    z.emer_lamp('s', -24, 2.6, 16); z.exit_sign(-30.7, z.y + 2.7, 0, 90, both=False); z.vent('s', -27, .3)
@zone
def svc_n(z):
    corridor(z, [(-6, -9, 'x'), (4.5, -9, 'x')], 'mat_block_oxblood', stripes=[(sbox(-9, -9.06, 9, -8.94), 'mat_metalpaint_yellow')]); pipes(z, -10.9, 10.9, 'x', (-7.12, -1)); z.duct(-10.8, -10.3, 10.8, -10.3, z.y + 3.45, .7, .5)
    with z.at(z.on('n', 0)):
        z.extrude(rrect(-1.5, 2.95, 1.5, 3.4, .06), 0, .08, 'mat_plastic_black', bevel=.012)
        with z.at(T(0, 3.05, .08)): z.letters('ON AIR', .26, 'emi_sign_red', 'mat_plastic_black', .02, weight=.22)
    with z.at(z.on('n', -5.5)): t, w = font.text('STUDIO B', .4, .2); z.flat(affinity.translate(t, 0, 1.6), '+z', .004, 'mat_metalpaint_oxblood')
    z.emer_lamp('n', 5.5, 2.7, 16); z.emer_lamp('s', -5, 2.6, 16)
@zone
def svc_s(z):
    corridor(z, [(-6, 9, 'x', 58), (5.5, 9, 'x', 58)], 'mat_block_bottle', stripes=[(sbox(-9, 8.94, 9, 9.06), 'mat_metalpaint_yellow'), (sbox(-1.7, 10.2, 1.7, 11), 'mat_metalpaint_yellow')]); pipes(z, -10.9, 10.9, 'x', (10.88, -1), 3.5)
    with z.at(z.on('s', -5)): t, w = font.text('LOADING', .4, .2); z.flat(affinity.translate(t, 0, 1.6), '+z', .004, 'mat_metalpaint_black')
    with z.at(z.on('n', 3)): z.extrude(rrect(-1.05, 1.35, 1.05, 2.05, .03), 0, .03, 'mat_wood_walnut', bevel=.008); t, w = font.outline('SITE OF THE ORIGINAL', .1, 'sansb'); t2, w = font.outline('Merryfield Mission, 1871', .14, 'serif'); z.flat(affinity.translate(t, 0, 1.8), '+z', .0305, 'mat_plastic_cream'); z.flat(affinity.translate(t2, 0, 1.54), '+z', .0305, 'mat_plastic_yellow')
    z.emer_lamp('n', -3.5, 2.7, 16); z.emer_lamp('s', 8, 2.6, 16); z.vent('s', 6, .3)
@zone
def svc_w(z): corridor(z, [(-9, -3.6, 'z'), (-9, 3.6, 'z', 58, 1)], stripes=[(sbox(-9.06, -9, -8.94, 9), 'mat_metalpaint_yellow')]); pipes(z, -6.9, 6.9, 'z', (-7.12, -1)); z.emer_lamp('e', 0, 2.6, 16); z.exit_sign(-9, z.y + 3.1, -5.5, 0, hang=1.1, arrow=-1)
@zone
def svc_e(z): corridor(z, [(9, -4, 'z', 58, 1), (9, 3.6, 'z')], stripes=[(sbox(8.94, -9, 9.06, 9), 'mat_metalpaint_yellow')]); pipes(z, -6.9, 6.9, 'z', (7.12, 1)); z.emer_lamp('w', 0, 2.6, 16); z.vent('e', -4.5, .3)
@zone
def svc_lift(z):
    corridor(z, [(14, 0, 'x')], 'mat_block_ochre', stripes=[(sbox(14.8, -1.6, 17, 1.6), 'mat_metalpaint_yellow'), (sbox(14.95, -1.45, 17, 1.45), 'mat_concrete_floor')]); lift_block(z, 'b'); 
    for sd, tx in (('n', 'POWER'), ('s', 'BOILER')):
        with z.at(z.on(sd, 12.1)): t, w = font.text(tx, .26, .2); z.flat(affinity.translate(t, 0, 1.7), '+z', .004, 'mat_metalpaint_black')
    z.emer_lamp('n', 16.2, 2.7, 16)
def concrete_columns(z, pts, r=.28, mat='mat_concrete', foot='mat_metalpaint_yellow', fh=1.2):
    """foot: the paint round the foot; every room of the basement has its own"""
    for x, zz in pts: z.box(x - r, z.y, zz - r, x + r, z.top, zz + r, mat, b=.03); (z.box(x - r - .008, z.y, zz - r - .008, x + r + .008, z.y + fh, zz + r + .008, foot, b=.03, skip='+y') if foot else None); z.box(x - r - .25, z.top - .25, zz - r - .25, x + r + .25, z.top, zz + r + .25, mat, b=.02, skip='+y'); z.col(x - r, z.y, zz - r, x + r, z.top, zz + r)
def beams(z, xs, mat='mat_ceil_concrete', d=.35, w=.3):
    for x in xs: z.box(x - w / 2, z.top - d, z.i[1], x + w / 2, z.top, z.i[3], mat, b=.015, skip='+y')
def conveyor(z):
    """overhead rail with hooks: an oval through the whole store. The hooks still hang, some with a strap"""
    x0, z0, x1, z1 = -26.9, -20.6, -13.7, -3.9; p = rrect(x0, z0, x1, z1, 1.5, 8); Y = z.y + 3.02; c = np.asarray(p.exterior.coords)[:-1]; z.sweep([tuple(q) for q in c], Y, [(-.03, 0), (.03, 0), (.03, .012), (.006, .012), (.006, .09), (.03, .09), (.03, .1), (-.03, .1), (-.03, .09), (-.006, .09), (-.006, .012), (-.03, .012), (-.03, 0)], 'mat_metalpaint_ochre', closed=True, w=.5)
    ln = p.exterior; n = int(ln.length / .62); r = random.Random(60)
    for i in range(n):
        q = ln.interpolate(i * ln.length / n); d = r.uniform(.2, .26); z.tube([(q.x, Y, q.y), (q.x, Y - d, q.y)], .005, 'mat_steel', 5, w=.3)
        with z.at(T(q.x, Y - d - .045, q.y), RY(r.uniform(-60, 60))): z.tube([(.045 * math.cos(a), .045 * math.sin(a), 0) for a in np.linspace(math.pi / 2, -math.pi * .95, 9)], .006, 'mat_steel', 5, w=.3)
        if r.random() < .16: z.box(q.x - .012, Y - d - .55, q.y - .003, q.x + .012, Y - d - .08, q.y + .003, 'mat_vinyl_black', b=0, w=.4)
        if i % 6 == 0: z.tube([(q.x, Y + .1, q.y), (q.x, z.top, q.y)], .012, 'mat_darkmetal', 6, w=.4)
@zone
def mannequin_storage(z):
    y = z.y; z.floor('mat_concrete_floor', slab(z, 11, oil=((-24.6, -9.0, .6), (-15.2, -14.2, .5)), drains=((-23.4, -15.6), (-16.4, -6.4)), gone=((-26.2, -19.4, 1.8, 1.8),), tracks=([(-19.6, -2.4), (-22.6, -9), (-24.2, -17), (-23.4, -22.4)],), patch=((-14.0, -20.0, 2.4, 1.2),)) + [(sbox(-21.4, -23, -18.6, -2), 'mat_epoxy_red')]); z.walls([(0, 4.2, 'mat_brick_dark'), (0, 1.2, 'mat_wall_grime')], casing='mat_metalpaint_grey'); z.ceil('mat_planks_old'); [z.box(x - .05, z.top - .22, z.i[1], x + .05, z.top, z.i[3], 'mat_wood_smoked', b=.006, skip='+y') for x in np.arange(-30.4, -11.2, .8)]; beams(z, (-27, -23, -19, -15), 'mat_wood_smoked', .42, .24); concrete_columns(z, [(-24, -16), (-16.6, -16), (-24, -7), (-16.6, -7)], foot='mat_metalpaint_oxblood', fh=.35); conveyor(z)
    # numbered pigeonholes for the mannequins, west + north: numbers run 1..; one painted out
    num = 1; W = 'mat_osb'; F = 'mat_wood_oak'
    for sd, a, b in (('w', -22.9, -4.0),) + ((('n', -29.9, -28.0), ('n', -26.0, -11.4)) if BIG else (('n', -29.9, -11.4),)):      # the larger plan has a door behind the pigeonholes
        n = round((b - a) / 1.05); st = (b - a) / n
        with z.at(z.on(sd, (a + b) / 2)):
            w = (b - a) / 2; z.box(-w - .03, 2.45, 0, w + .03, 2.52, .85, F, b=.01); z.box(-w - .03, 0, 0, w + .03, .1, .85, F, b=.01); z.flat(sbox(-w, .1, w, 2.45), '+z', .02, W)
            for i in range(n + 1): z.box(-w + i * st - .025, .1, 0, -w + i * st + .025, 2.45, .82, F, b=.008)
            z.box(-w - .03, 2.52, .78, w + .03, 2.8, .82, F, b=.008); order = range(n)
            for i in order:
                q = -w + (i + .5) * st
                z.extrude(rrect(q - .19, 2.56, q + .19, 2.76, .02), .82, .83, 'mat_plastic_cream'); t, _ = font.text(str(num), .12, .2); z.flat(affinity.translate(t, q, 2.6), '+z', .8315, 'mat_plastic_black', w=.6); num += 1
        e = z.on(sd, (a + b) / 2); p0, p1 = (e @ A([-w, 0, 0, 1]))[:3], (e @ A([w, 2.5, .82, 1]))[:3]; z.col(*p0, *p1)
    for i, (x, zz) in enumerate(((-25.6, -19.6), (-20, -19.6), (-14, -19.6), (-25.6, -11.6), (-20, -11.6), (-14, -11.6), (-20, -4.8))): z.dome_lamp(x, y + 2.95, zz, .28, 75 if i not in (2, 3) else 0, 'mat_metalpaint_green', .97, lit=i not in (2, 3))
    z.duct(-11.9, -23.4, -11.9, -3, y + 3.3, .7, .5); pipes(z, -30.8, -12.4, 'x', (-2.12, -1), 3.3)
    with z.at(z.on('e', -10)): t, w = font.text('STOCK: 60', .5, .2); z.flat(affinity.translate(t, 0, 1.75), '+z', .004, 'mat_wall_white')
    z.emer_lamp('s', -17, 2.7, 20); z.emer_lamp('e', -21.5, 2.6, 18); z.exit_sign(-20, y + 3.02, -2.3, 180, both=False); z.exit_sign(-11.3, y + 2.66, -18, -90, both=False)
@zone
def archive(z):
    y = z.y; z.floor('mat_vct_stone', [(sbox(-21, 2, -19, 24), 'mat_vct_olive'), (sbox(-17.4, 18.2, -11, 24), 'mat_carpet_taupe')]); z.walls([(0, 4.2, 'mat_block_stone'), (0, 1.2, 'mat_block_olive'), (1.2, 1.24, 'mat_wood_smoked')], casing='mat_metalpaint_grey'); z.skirting('mat_rubber', .1, .012); z.ceil('mat_ceil_concrete'); beams(z, (-27, -23, -19, -15)); concrete_columns(z, [(-25, 9), (-16.6, 9), (-25, 16), (-16.6, 16)], mat='mat_wall_stone', foot='mat_metalpaint_bottle')
    for i, (x, zz) in enumerate(((-28, 5.5), (-20.6, 5.5), (-13.6, 5.5), (-28, 12.5), (-20.6, 12.5), (-13.6, 12.5), (-28, 20), (-20.6, 20))): z.tube_lamp(x, zz, 1.3, y + 3.45, 62, 'z', drop=.6, broken=i in (2, 3), color=COOL)
    for i, (x, zz) in enumerate(((-25, 5.5), (-25, 12.5), (-17, 5.5), (-17, 12.5))):      # letters over the aisles, on chains
        for q in (-.32, .32): z.tube([(x + q, y + 3.0, zz), (x + q, z.top, zz)], .004, 'mat_steel', 4, w=.3)
        z.box(x - .42, y + 2.5, zz - .012, x + .42, y + 3.0, zz + .012, 'mat_enamel_cream', b=.004); t, w = font.text('ABCD'[i], .36, .24); [z.flat(affinity.translate(t, x if sg > 0 else -x, y + 2.57) if sg > 0 else affinity.scale(affinity.translate(t, x, y + 2.57), -1, 1, origin=(x, 0)), '+z' if sg > 0 else '-z', zz + sg * .0125, 'mat_metalpaint_oxblood') for sg in (1, -1)]
    z.dome_lamp(-14, y + 2.4, 21, .3, 70, 'mat_metalpaint_green', 1.5); pipes(z, 2.2, 23.8, 'z', (-30.88, 1), 3.2); z.duct(-12.2, 2.3, -12.2, 17, y + 3.3, .7, .5)
    for sd, v, tx, c in (('w', 12, '1991 - 1997', 'navy'), ('s', -24.5, 'LOST & FOUND', 'teal'), ('n', -26, 'ONE COPY ONLY', 'red')):
        with z.at(z.on(sd, v)): t, w = font.text(tx, .42, .2); z.flat(affinity.translate(t, 0, 1.75), '+z', .004, 'mat_metalpaint_' + dict(navy='black', teal='bottle', red='oxblood')[c])
    z.emer_lamp('n', -17, 2.7, 20); z.emer_lamp('e', 12.5, 2.6, 18); z.exit_sign(-20, y + 2.62, 2.18, 0, both=False); z.exit_sign(-11.18, y + 2.66, 18, -90, both=False); z.vent('w', 20, .3)
@zone
def studio_1996(z):
    y = z.y; fx = 4.6; zs = -21.4; col = ('mat_velvet_gold', 'mat_velvet_teal')
    z.floor('mat_concrete_dark', [(sbox(-8.6, -20.9, 8.6, -15.9), 'mat_stage_black'), (sbox(-8.6, -20.9, 8.6, -15.9).difference(sbox(-8.45, -20.75, 8.45, -16.05)), 'mat_plastic_yellow'), (sbox(-1.6, -15.9, 1.6, -11), 'mat_carpet_red'), (sbox(-fx, -24, fx, zs), 'mat_checker_bw')]); z.walls([(0, 4.2, 'mat_wall_black')], casing='mat_metalpaint_grey', sides=dict(n=[(0, 4.2, 'mat_brick_paint')])); z.ceil('mat_ceil_black')
    # acoustic foam panels
    for sd, vs in (('e', (-16, -14.5)), ('w', (-14.8, -13.2, -20.6)), ('s', (-8.5, -5.8, 4.2, 6.9))):
        for v in vs:
            with z.at(z.on(sd, v)): z.box(-.72, 1.0, 0, .72, 3.0, .07, 'mat_foam', b=.02)
    # --- the shop-window set
    with z.at(T(0, y, zs)):
        out = sbox(-6.6, 0, 6.6, 3.7); win = rrect(-3.6, .42, 3.6, 2.95, .12)
        z.extrude(out.difference(win), -.12, 0, 'mat_wall_setmustard', 'mat_osb', bevel=.01, back=True); z.extrude(win.buffer(.12, join_style=2).difference(win), 0, .09, 'mat_wood_white', bevel=.02); z.box(-3.85, .3, 0, 3.85, .42, .26, 'mat_wood_white', b=.02)
        z.extrude(sbox(-6.6, 0, 6.6, .3), 0, .03, 'mat_brick_red'); 
        for x in (-6.35, 6.35): z.box(x - .22, 0, 0, x + .22, 3.7, .16, 'mat_wood_white', b=.02); z.sphere(x, 3.82, .08, .14, 'mat_brass', 16, 8)
        for x in (-5.0, 5.0): z.extrude(rrect(x - .75, .62, x + .75, 2.85, .06), 0, .05, 'mat_wood_teal', bevel=.015); z.extrude(rrect(x - .55, .82, x + .55, 2.65, .04), .05, .075, 'mat_wood_white', bevel=.012); z.smile(.0001, 'mat_brass') if False else None
        # awning
        n = 16
        for i in range(n):
            u, v = -4.2 + 8.4 * i / n, -4.2 + 8.4 * (i + 1) / n; m = 'mat_plastic_cream' if i % 2 else 'mat_plastic_red'
            for q in ([(u, 3.18, .02), (u, 2.92, .62), (v, 2.92, .62)], [(u, 3.18, .02), (v, 2.92, .62), (v, 3.18, .02)]): z.add([q], m); z.add([q[::-1]], m)
            z.flat(Polygon([(u, 2.92), (v, 2.92)] + arcpts((u + v) / 2, 2.86, 8.4 / n / 2, 0, -180, 6)), '+z', .62, m); z.flat(Polygon([(u, 2.92), (v, 2.92)] + arcpts((u + v) / 2, 2.86, 8.4 / n / 2, 0, -180, 6)), '-z', .617, m)
        # title board with chase bulbs
        z.extrude(rrect(-4.0, 3.2, 4.0, 4.05, .14), 0, .14, 'mat_plastic_navy', bevel=.03)
        with z.at(T(0, 3.42, .14)): z.letters('THE LIVING WINDOW', .42, 'emi_sign_yellow', 'mat_plastic_white', .07, weight=.23)
        for i in range(29): [z.sphere(-3.86 + i * 7.72 / 28, yy, .15, .024, 'emi_bulb', 8, 5, w=.15) for yy in (3.28, 3.97)]
        # inside: wallpaper box, valance curtains
        z.flat(sbox(-fx, 0, fx, 3.7), '+z', -2.45, 'mat_wall_setcoral'); z.quad((-fx, 0, -.12), (-fx, 0, -2.45), (-fx, 3.7, -2.45), (-fx, 3.7, -.12), 'mat_wall_setcoral'); z.quad((fx, 0, -2.45), (fx, 0, -.12), (fx, 3.7, -.12), (fx, 3.7, -2.45), 'mat_wall_setcoral')
        for i in range(9): z.flat(sbox(-fx + i * 1.03, 0, -fx + i * 1.03 + .5, 3.7), '+z', -2.445, 'mat_wall_peach')
        z.extrude(circle(0, 1.9, 1.15, 48), -2.44, -2.38, 'mat_plastic_yellow', bevel=.02); [z.extrude(Polygon([(1.28 * math.cos(a - .07), 1.9 + 1.28 * math.sin(a - .07)), (1.62 * math.cos(a), 1.9 + 1.62 * math.sin(a)), (1.28 * math.cos(a + .07), 1.9 + 1.28 * math.sin(a + .07))]), -2.44, -2.4, 'mat_plastic_yellow') for a in [i * math.pi / 9 for i in range(18)]]
        z.curtain(-3.62, -2.6, .1, 3.0, 'mat_velvet_gold', 6, .06, -.32, two=True); z.curtain(2.6, 3.62, .1, 3.0, 'mat_velvet_gold', 6, .06, -.32, two=True)
        z.box(-fx, 3.62, -2.45, fx, 3.7, -.1, 'mat_osb', b=.01)
        z.flat(sbox(-1.6, -2.2, 1.6, -1.5), '-y', 3.6, 'emi_panel_warm', w=.2); z.light('area', (0, 3.55, -1.3), '#ffd08a', 210, 'main', (5.5, 1.2), (0, -1, -.12), fixture=True)
        # timber braces on the back sides
        for x in (-6.0, 6.0): z.tube([(x, 2.9, -.14), (x, .05, -1.5)], .03, 'mat_wood_oak', 4); z.box(x - .05, 0, -1.6, x + .05, .06, -.14, 'mat_wood_oak', b=.006)
    z.col(-6.6, y, zs - .12, -3.6, y + 3.7, zs); z.col(3.6, y, zs - .12, 6.6, y + 3.7, zs); z.col(-3.6, y, zs - .12, 3.6, y + .42, zs + .1); z.col(-fx - .06, y, -24, -fx, y + 3.7, zs); z.col(fx, y, -24, fx + .06, y + 3.7, zs)
    # --- audience risers either side of the aisle
    for a, b in ((-10.4, -6.0), (6.0, 8.2)):
        for i in range(3):
            z0 = -15.0 + i * 1.05; h = .22 * (i + 1) - .1; z.box(a, y, z0, b, y + h, -11.6, 'mat_carpet_red', b=.015, skip='-y'); z.box(a, y + h - .03, z0 - .012, b, y + h + .004, z0 + .02, 'mat_brass', b=.004, w=.5); z.col(a, y, z0, b, y + h, -11.6); n = int((b - a - .6) / .56)
            for k in range(n):
                x = a + .3 + (b - a - .6) * (k + .5) / n; m = 'mat_vinyl_mustard' if (k + i) % 7 else 'mat_vinyl_teal'
                z.box(x - .23, y + h + .4, z0 + .42, x + .23, y + h + .48, z0 + .86, m, b=.035, seg=1); z.box(x - .23, y + h + .5, z0 + .84, x + .23, y + h + .92, z0 + .91, m, b=.03, seg=1); z.box(x - .03, y + h, z0 + .6, x + .03, y + h + .42, z0 + .68, 'mat_darkmetal', b=0, skip='+y-y', w=.4)
        z.tube([(a, y + .5, -15.06), (a, y + 1.1, -15.06), (b, y + 1.1, -15.06), (b, y + .5, -15.06)], .02, 'mat_darkmetal', 8) if False else None
    # --- lighting grid + lamps
    for zz in (-19.6, -17.4, -15.2): z.tube([(-10.6, y + 3.8, zz), (10.6, y + 3.8, zz)], .03, 'mat_darkmetal', 8)
    for x in (-8, 0, 8): z.tube([(x, y + 3.86, -20.8), (x, y + 3.86, -11.8)], .03, 'mat_darkmetal', 8)
    def fresnel(x, zz, tgt, power, col_='#ffc37a', on=True, ang=46):
        p = A([x, y + 3.45, zz]); d = unit(A(tgt, float) - p); z.tube([(x, y + 3.8, zz), (x, y + 3.62, zz)], .014, 'mat_darkmetal', 6, w=.4)
        with z.at(frame(p, (1, 0, 0), -d)):
            z.lathe([(.02, .2), (.1, .19), (.12, .15), (.12, -.08), (.135, -.1), (.135, -.14), (.115, -.14), (.115, -.1)][::-1], 'mat_metalpaint_black', 18, w=.6); z.flat(circle(0, 0, .115, 18), '-y', -.105, 'emi_tungsten' if on else 'mat_plastic_grey', w=.1)
            for k in range(4):
                with z.at(RY(k * 90), T(0, -.14, .13), RX(-28)): z.box(-.11, -.17, -.004, .11, 0, .004, 'mat_metalpaint_black', b=0, w=.4)
        if on: z.light('spot', tuple(p + d * .16), col_, power, 'main', (.1,), tuple(d), angle=ang, blend=.45, fixture=True)
    fresnel(-3.2, -19.6, (0, y + 1.1, -22.8), 430, '#ffc873'); fresnel(3.2, -19.6, (0, y + 1.1, -22.8), 430, '#ffc873'); fresnel(0, -17.4, (0, y + .2, -20), 300); fresnel(-6.2, -17.4, (-4, y, -19), 190); fresnel(6.2, -17.4, (4, y, -19), 190); fresnel(-7.4, -15.2, (-6, y, -12.6), 90, ang=80); fresnel(5, -15.2, (5, y, -12.6), 90, ang=80); fresnel(8.6, -19.6, (0, 0, 0), 0, on=False); fresnel(-8.6, -19.6, (0, 0, 0), 0, on=False)
    z.light('area', (0, y + 3.7, -18.4), '#ffd6a0', 620, 'main', (13, 3), (0, -1, -.45)); z.light('area', (0, y + 3.7, -13.6), '#ffc98c', 170, 'main', (17, 2), (0, -1, .1))
    # signs over the audience
    for sd, v, tx, c in (('s', -5.6, 'APPLAUSE', 'red'), ('s', 5.2, 'SMILE', 'yellow')):
        with z.at(z.on(sd, v)):
            z.extrude(rrect(-1.15, 3.2, 1.15, 3.8, .06), 0, .18, 'mat_plastic_black', bevel=.02)
            with z.at(T(0, 3.33, .18)): z.letters(tx, .32, 'emi_sign_' + c, 'mat_plastic_black', .015, weight=.2)
    with z.at(z.on('w', -17.6)) if False else z.at(z.on('e', -20.6)): t, w = font.text('QUIET PLEASE', .3, .2); z.flat(affinity.translate(t, 0, 1.8), '+z', .004, 'mat_wall_white')
    z.emer_lamp('w', -12.2, 2.7, 20); z.emer_lamp('e', -13.8, 2.7, 20); z.exit_sign(0, y + 3.02, -11.18, 180, both=False); z.exit_sign(10.82, y + 2.66, -18, -90, both=False); z.exit_sign(-10.82, y + 2.66, -18, 90, both=False)
@zone
def generator(z):
    y = z.y; hz = lambda a, b, c, d: [(sbox(a, b, c, d), 'mat_metalpaint_yellow'), (sbox(a + .1, b + .1, c - .1, d - .1), 'mat_concrete_floor')]
    trench = sbox(21.95, -6.36, 23.05, -5.64) if BIG else None      # under the grate of the plan: a cable trench one arm deep
    if trench:
        a, b, c, d = trench.bounds; z.flat(trench, '+y', y - .75, 'mat_concrete_dark'); z.flat(sbox(a, y - .75, c, y), '+z', b, 'mat_concrete'); z.flat(sbox(a, y - .75, c, y), '-z', d, 'mat_concrete'); z.flat(sbox(b, y - .75, d, y), '+x', a, 'mat_concrete'); z.flat(sbox(b, y - .75, d, y), '-x', c, 'mat_concrete')
        for i in range(4): z.tube([(a, y - .68, b + .12 + i * .13), (c, y - .68, b + .1 + i * .15)], .028, 'mat_rubber', 6, w=.5)
        z.box(29.95, y + 1.18, -16.62, 30.8, z.top, -15.78, 'mat_duct', b=.01, skip='+y-y'); [z.box(29.91, y + h_, -16.66, 30.84, y + h_ + .05, -15.74, 'mat_duct', b=.004, w=.5) for h_ in (1.18, 2.5, 3.6)]      # the duct over the mouth on the east wall
    z.floor('mat_concrete_floor', slab(z, 7, oil=((18.7, -8.9, .7), (24.9, -12.6, .55), (13.4, -15.6, .8), (28.0, -19.6, .6)), drains=((15.6, -12.4), (25.6, -17.2)), gone=((13.6, -19.6, 2.6, 1.5),), tracks=([(14.1, -2.6), (14.4, -9), (16.4, -18), (15, -22)],), patch=((26.4, -9.0, 2.2, 1.2),)) + hz(17.6, -16.4, 24.4, -9.6) + hz(28.6, -15, 31, -11) + [(sbox(13.2, -8.4, 14.8, -2), 'mat_epoxy_green'), (sbox(13.2, -8.4, 28.5, -7), 'mat_epoxy_green'), (sbox(22.1, -9.6, 22.9, -2.12), 'mat_diamond')], minus=trench); z.walls([(0, 4.2, 'mat_brick_paint'), (0, 1.2, 'mat_block_slate'), (2.6, 4.2, 'mat_wool')], casing='mat_metalpaint_grey', sides={}); z.ceil('mat_wool'); beams(z, (15, 19, 23, 27)); concrete_columns(z, [(16, -18.4), (26.4, -18.4), (16, -6.2), (26.4, -5.4)], foot='mat_metalpaint_yellow', fh=.9)
    # exhaust + ducts
    z.duct(11.7, -22.9, 30.6, -22.9, y + 3.1, .9, .6); z.duct(29.4, -22.4, 29.4, -3, y + 3.2, .7, .5); z.pipe([(21, y + 2.6, -13), (21, y + 3.55, -13), (21, y + 3.55, -23.8)], .19, 'mat_rust', 1.6, sides=14); z.pipe([(12, y, -8), (12, y + 3.5, -8), (12, y + 3.5, -23.6)], .08, 'mat_metalpaint_red', 1.8); z.pipe([(12.3, y, -8), (12.3, y + 3.2, -8), (12.3, y + 3.2, -23.6)], .05, 'mat_metalpaint_yellow', 1.8)
    # cable tray to the panel
    for s in (-.2, .2): z.box(20, y + 3.02, -11 + s - .01, 30.8, y + 3.1, -11 + s + .01, 'mat_metalpaint_grey', b=0, w=.5)
    for i in range(14): z.box(20.3 + i * .8, y + 3.02, -11.2, 20.34 + i * .8, y + 3.04, -10.8, 'mat_metalpaint_grey', b=0, w=.4)
    for i in range(5): z.tube([(20, y + 3.07, -11.14 + i * .07), (30.7, y + 3.07, -11.14 + i * .07), (30.8, y + 2.2, -11.6 - i * .3)], .018, 'mat_rubber' if i % 2 else 'mat_plastic_red', 6, w=.5)
    with z.at(z.on('n', 21)):   # louvred intake
        z.extrude(sbox(-2, 1.4, 2, 3.0).difference(sbox(-1.9, 1.5, 1.9, 2.9)), 0, .08, 'mat_metalpaint_grey', bevel=.01); z.flat(sbox(-1.9, 1.5, 1.9, 2.9), '+z', .004, 'mat_plastic_black', w=.4)
        for i in range(10):
            with z.at(T(0, 1.57 + i * .14, .03), RX(-38)): z.box(-1.9, -.004, -.05, 1.9, .004, .05, 'mat_metalpaint_grey', b=0, w=.5)
    with z.at(z.on('w', -13)): t, w = font.text('DANGER', .5, .24); z.flat(rrect(-1.6, 1.55, 1.6, 2.35, .06), '+z', .003, 'mat_plastic_yellow'); z.flat(affinity.translate(t, 0, 1.7), '+z', .0045, 'mat_plastic_black')
    for i, (x, zz) in enumerate(((14, -5), (21, -5.6), (28, -7.5), (14, -14), (21, -9), (28, -14), (14, -21), (21, -19.5), (28, -21))): z.dome_lamp(x, y + 2.95, zz, .3, 90, 'mat_metalpaint_grey', .95, lit=i not in (3, 8))
    z.emer_lamp('s', 18, 2.7, 22); z.emer_lamp('w', -20.6, 2.7, 20); z.emer_lamp('e', -8, 2.7, 18); z.exit_sign(14, y + 2.62, -2.18, 180, both=False); z.exit_sign(11.18, y + 2.66, -18, 90, both=False)
@zone
def boiler(z):
    y = z.y; z.floor('mat_concrete_wet', slab(z, 9, oil=((17.2, 7.2, .5), (16.9, 19.8, .7)), drains=((16.6, 13.0), (27.2, 10.6), (14.2, 17.4)), gone=((27.4, 17.2, 1.6, 2.4),), patch=((13.6, 21.6, 1.8, 1.4),)) + [(sbox(13, 2, 15, 13.7), 'mat_epoxy_red'), (sbox(11, 12.3, 29, 13.7), 'mat_epoxy_red'), (sbox(17.4, 8.6, 25.2, 12.2), 'mat_diamond'), (sbox(17.4, 13.8, 25.2, 18.0), 'mat_diamond')]); z.walls([(0, 4.2, 'mat_brick_boiler'), (0, 1.0, 'mat_wall_grime')], casing='mat_metalpaint_grey'); z.ceil('mat_ceil_concrete'); beams(z, (15, 19, 23, 27)); concrete_columns(z, [(16.4, 9), (26, 9), (16.4, 17.2), (26, 17.2)], mat='mat_brick_dark', foot=None)
    # two horizontal boilers on brick cradles
    for zz, zt in ((7.0, 0), (19.6, 1)):
        x0, x1, r = 18.2, 24.2, 1.05; c = y + 1.55
        with z.at(frame((x0, c, zz), (0, 0, 1), (1, 0, 0))): z.lathe([(.01, -.16), (.6, -.13), (.92, -.03), (r, .1), (r, 5.9), (.92, 6.03), (.6, 6.13), (.01, 6.16)], 'mat_metalpaint_green' if zt else 'mat_metalpaint_blue', 40, crease=30); [z.lathe([(r, h), (r + .03, h + .01), (r + .03, h + .09), (r, h + .1)], 'mat_darkmetal', 40, w=.6) for h in (.6, 2.9, 5.2)]
        for x in (19.2, 23.0): z.box(x - .3, y, zz - .95, x + .3, y + .85, zz + .95, 'mat_brick_dark', b=.02)
        z.col(x0, y, zz - r, x1, y + 2.6, zz + r)
        with z.at(T(x0 - .1, c, zz), RY(-90)): z.extrude(circle(0, -.2, .38, 28), 0, .1, 'mat_darkmetal', bevel=.02); z.extrude(circle(0, -.2, .14, 20), .1, .11, 'emi_sign_orange' if not zt else 'mat_plastic_black', wface=.4); z.extrude(circle(.0, .55, .13, 20), 0, .07, 'mat_brass', bevel=.01); z.flat(circle(0, .55, .11, 18), '+z', .071, 'mat_plastic_cream', w=.5); z.box(-.006, .5, .072, .006, .64, .075, 'mat_plastic_red', b=0, w=.3)
        if not zt: z.light('spot', (x0 - .3, c - .2, zz), '#ff7a22', 45, 'main', (.12,), (-1, -.25, 0), angle=130, fixture=True)
        z.pipe([(20.4, c + r - .1, zz), (20.4, y + 3.5, zz), (20.4, y + 3.5, 13), (30.6, y + 3.5, 13)], .13, 'mat_rust', 1.6, sides=12); z.pipe([(22.6, c + r - .1, zz), (22.6, y + 3.2, zz), (22.6, y + 3.2, 14.2), (11.4, y + 3.2, 14.2)], .1, 'mat_metalpaint_red', 1.8)
    # runs down to the three valves
    va, vb, vc = z.an('boiler_valve_a'), z.an('boiler_valve_b'), z.an('boiler_valve_c')
    z.pipe([(30.6, y + 3.5, 13), (30.6, y + 3.5, va[2]), (30.6, y + .1, va[2])], .1, 'mat_rust', 1.6, sides=12); z.pipe([(11.45, y + 3.2, 14.2), (11.45, y + 3.2, vb[2]), (11.45, y + .1, vb[2])], .1, 'mat_metalpaint_red', 1.6); z.pipe([(30.55, y + 3.0, 13), (30.55, y + 3.0, 23.5), (vc[0], y + 3.0, 23.5), (vc[0], y + .1, 23.5)], .1, 'mat_metalpaint_green', 1.6)
    for x in (12.2, 12.5, 12.8): z.pipe([(x, y, 23.7), (x, y + 3.75, 23.7), (30, y + 3.75, 23.7 - (x - 12.2))], .04, 'mat_rust', 2)
    z.flat(ellipse(21, 13, 1.3, .8, 28), '+y', y + .004, 'mat_plastic_black', w=.7) if False else None
    with z.at(z.on('n', 21.5)): t, w = font.text('KEEP IT WARM', .5, .2); z.flat(affinity.translate(t, 0, 1.8), '+z', .004, 'mat_wall_white')
    for i, (x, zz) in enumerate(((14, 5), (21, 10.4), (28, 6), (14, 13), (28.4, 13), (14, 20), (21, 16), (28, 20.5))): z.dome_lamp(x, y + 2.95, zz, .3, 85, 'mat_metalpaint_grey', .95, color='#ffcf96', lit=i not in (4, 5))
    z.emer_lamp('n', 17, 2.7, 22); z.emer_lamp('w', 9, 2.7, 18); z.emer_lamp('s', 22, 2.7, 18); z.exit_sign(14, y + 2.62, 2.18, 0, both=False); z.exit_sign(11.18, y + 2.66, 18, 90, both=False)
def crane(z):
    """I-beam along the bay with a chain hoist, the hook at head height"""
    y = z.y + 3.28; x = -2.4
    for a, b, c, d in ((-.1, .1, 0, .02), (-.1, .1, .2, .22), (-.012, .012, .02, .2)): z.box(x + a, y + c, 11.5, x + b, y + d, 23.4, 'mat_metalpaint_yellow', b=.002)
    for zz in (12.2, 17.4, 22.6): z.box(x - .03, y + .22, zz - .03, x + .03, z.top - .3, zz + .03, 'mat_metalpaint_grey', b=.004)
    z.box(x - .16, y - .3, 16.0, x + .16, y - .02, 16.5, 'mat_metalpaint_oxblood', b=.03); z.tube([(x, y - .3, 16.25), (x, y - 1.05, 16.25)], .012, 'mat_steel', 6)
    with z.at(T(x, y - 1.14, 16.25)): z.tube([(.07 * math.cos(a), .07 * math.sin(a), 0) for a in np.linspace(math.pi / 2, -math.pi * .95, 12)], .016, 'mat_steel', 8)
    z.tube([(x + .13, y - .25, 16.35), (x + .15, y - 1.6, 16.37), (x + .17, y - 1.7, 16.37), (x + .19, y - 1.6, 16.37), (x + .15, y - .25, 16.4)], .006, 'mat_steel', 5)
@zone
def loading(z):
    y = z.y; z.floor('mat_concrete_floor', slab(z, 5, oil=((2.6, 18.6, .7), (-7.4, 14.8, .6), (7.6, 20.6, .5)), drains=((-3.4, 16.4), (4.6, 13.2)), tracks=([(2.3, 23.2), (2.2, 19.6), (.2, 15.5), (0, 11.4)], [(2.3, 23.2), (1.2, 19), (-4.5, 17.8), (-10.6, 18)], [(2.4, 22.6), (4.4, 18.6), (10.6, 18)]), patch=((-6.2, 20.4, 1.6, 2.0),)) + [(sbox(-4.4, 20.4, 4.4, 24), 'mat_metalpaint_yellow')] + [(affinity.skew(sbox(-4.6 + i * .8, 20.5, -4.2 + i * .8, 21.0), 45, 0, origin=(0, 20.5)).intersection(sbox(-4.4, 20.4, 4.4, 21.1)), 'mat_plastic_black') for i in range(13)] + [(sbox(-4.4, 21.1, 4.4, 24), 'mat_concrete_floor')]); z.walls([(0, 4.2, 'mat_brick_paint'), (0, 1.2, 'mat_block_ochre'), (1.2, 1.24, 'mat_metalpaint_black')], casing='mat_metalpaint_grey'); z.ceil('mat_ceil_concrete'); beams(z, (-7, -2.4, 2.4, 7)); crane(z)
    with z.at(z.on('s', 0)):   # sealed dock doors
        for q in (-2.3, 2.3) if not BIG else (2.3,):      # seen from inside x runs the other way: this one is the welded door, the other is a real one in the larger plan
            for s in (-1, 1): z.box(q + s * 1.65 - .1, 0, 0, q + s * 1.65 + .1, 3.2, .16, 'mat_metalpaint_yellow', b=.02)
            z.box(q - 1.75, 3.1, 0, q + 1.75, 3.5, .3, 'mat_metalpaint_grey', b=.03)
            for i in range(26): z.box(q - 1.56, i * .12, 0, q + 1.56, i * .12 + .112, .05, 'mat_corrugated' if False else 'mat_metalpaint_cream', b=.02, skip='-z+x-x', w=.7)
            t, w = font.text('1' if q > 0 else '2', .7, .22); z.flat(affinity.translate(t, q, 1.6), '+z', .056, 'mat_plastic_navy', w=.6); z.box(q - 1.2, .2, .05, q + 1.2, .6, .22, 'mat_rubber', b=.05, seg=2)
    if 'front_hoist_b' in L.get('fronts', {}):
        from .upper import hoist; hoist(z, L['fronts']['front_hoist_b'], False, 'mat_metalpaint_grey')
    concrete_columns(z, [(-6.4, 16), (6.4, 16)], foot='mat_metalpaint_black'); [z.box(x - .292, z.y + h, 16 - .292, x + .292, z.y + h + .2, 16.292, 'mat_metalpaint_yellow', b=.03, skip='-y+y') for x in (-6.4, 6.4) for h in (.2, .6, 1.0)]
    for i, (x, zz) in enumerate(((-6.6, 13.4), (0, 14.5), (6.6, 13.4), (-6.6, 19.5), (0, 19.2), (6.6, 19.5))): z.dome_lamp(x, y + 3.0, zz, .32, 92, 'mat_metalpaint_yellow', .9, lit=i != 3)
    z.duct(-10.4, 11.4, -10.4, 23.7, y + 3.3, .7, .5); pipes(z, 11.4, 23.6, 'z', (10.88, -1), 3.4); z.emer_lamp('n', 5, 2.7, 20); z.emer_lamp('w', 21, 2.6, 16); z.exit_sign(0, y + 3.05, 11.2, 0, both=False)
    with z.at(z.on('e', 14)): t, w = font.text('ALL SALES FINAL', .34, .2); z.flat(affinity.translate(t, 0, 1.75), '+z', .004, 'mat_wall_white')
@zone
def chapel(z):
    y = z.y; H = z.h; x0, z0, x1, z1 = z.i; hole = sbox(-4, -3, 4, 3); r = random.Random(12)
    z.floor('mat_terracotta', [(sbox(-1.0, -4.2, 1.0, 7), 'mat_stone'), (sbox(-7, -7, 7, -4.2), 'mat_stone')]); z.walls([(0, 4.9, 'mat_adobe'), (0, .95, 'mat_stone')], casing='mat_planks_old', frames=False)
    # ceiling: old beams, stone ring, then brass well under the glass
    z.flat(z.reg.difference(sbox(-4.15, -3.15, 4.15, 3.15)), '-y', y + 4.55, 'mat_planks_old'); 
    for sg in (-1, 1): z.flat(sbox(-4.15, y + 4.55, 4.15, -.1), '-z' if sg > 0 else '+z', sg * 3.15, 'mat_darkmetal'); z.flat(sbox(-3.15, y + 4.55, 3.15, -.1), '-x' if sg > 0 else '+x', sg * 4.15, 'mat_darkmetal')
    f = sbox(-4.15, -3.15, 4.15, 3.15).difference(hole); z.flat(f, '-y', -.12, 'mat_brass')
    for x in (-5.9, 5.9): z.box(x - .13, y + 4.25, z0, x + .13, y + 4.56, z1, 'mat_wood_walnut', b=.03)
    for zz in (-6, -4.7, -3.45, 3.45, 4.7, 6): z.box(x0, y + 4.3, zz - .12, x1, y + 4.56, zz + .12, 'mat_wood_walnut', b=.03)
    for x in (-4.45, 4.45): z.box(x - .12, y + 4.3, -3.4, x + .12, y + 4.56, 3.4, 'mat_wood_walnut', b=.03)
    # steel posts the mall added to carry the glass
    for x in (-4.45, 4.45):
        for zz in (-3.45, 3.45): z.box(x - .07, y, zz - .07, x + .07, y + 4.3, zz + .07, 'mat_metalpaint_grey', b=.01); z.box(x - .16, y, zz - .16, x + .16, y + .02, zz + .16, 'mat_metalpaint_grey', b=.004); z.col(x - .1, y, zz - .1, x + .1, y + 4.3, zz + .1)
    # wall arches + buttresses (thick, slightly uneven)
    for sd, vs in (('w', (-4.4, 0, 4.4)), ('e', (-4.4, 0, 4.4)), ('n', (-4.2, 4.2)), ('s', (-4.2, 4.2))):
        for v in vs:
            with z.at(z.on(sd, v)):
                ar = unary_union([sbox(-1.0, .95, 1.0, 2.5), ellipse(0, 2.5, 1.0, .95, 36)]); z.extrude(ar.buffer(.2, quad_segs=4).difference(ar).intersection(sbox(-3, .95, 3, 9)), 0, .1, 'mat_stone', bevel=.03); z.box(-1.25, .86, 0, 1.25, .97, .2, 'mat_stone', b=.03)
        for v in ({'w': (-2.2, 2.2), 'e': (-2.2, 2.2), 'n': (-1.9, 1.9), 's': (-1.9, 1.9)}[sd]):
            with z.at(z.on(sd, v)): z.box(-.3, 0, 0, .3, 2.9, .34, 'mat_adobe', b=.07, seg=2); z.box(-.36, 0, 0, .36, .5, .42, 'mat_stone', b=.05); 
    # small deep windows filled with earth, coloured glass left in one
    with z.at(z.on('w', 0)):
        g = unary_union([sbox(-.32, 1.3, .32, 2.3), ellipse(0, 2.3, .32, .32, 24)]); z.extrude(g.buffer(.09).difference(g), 0, .13, 'mat_planks_old', bevel=.02)
        for i, (a, b, c) in enumerate(((1.3, 1.62, 'teal'), (1.64, 1.96, 'yellow'), (1.98, 2.3, 'red'))): z.flat(sbox(-.31, a, -.01, b), '+z', .03, 'mat_plastic_' + c); z.flat(sbox(.01, a, .31, b), '+z', .03, 'mat_plastic_' + ('yellow', 'red', 'teal')[i])
        z.flat(g.intersection(sbox(-1, 2.32, 1, 3)), '+z', .03, 'mat_plastic_blue')
    # altar step + stone altar against the north wall (cross prop stands at chapel_cross), offset so chapel_n stays clear
    for x, w_, h in ((-3.4, 2.2, .5), (3.4, 2.2, .5)): z.box(x - w_ / 2, y, z0, x + w_ / 2, y + h, z0 + .55, 'mat_stone', b=.05, seg=2); z.col(x - w_ / 2, y, z0, x + w_ / 2, y + h, z0 + .55)
    # fallen stones along the walls
    for i in range(26):
        sd = r.choice('we'); v = r.uniform(-6.4, 6.4); s = r.uniform(.08, .2); x = (x0 + .45 + r.random() * .3) if sd == 'w' else (x1 - .45 - r.random() * .3)
        with z.at(T(x, y + s * .35, v), RY(r.random() * 360), RZ(r.uniform(-12, 12))): z.box(-s, -s * .5, -s * .7, s, s * .5, s * .7, 'mat_stone', b=s * .25, seg=2, w=.6)
    # exhibit uplights, warm: this is what shoppers see through the glass floor
    for x, zz, d in ((-4.9, -5.4, (-.3, 1, -.6)), (4.9, -5.4, (.3, 1, -.6)), (-6.2, 1.3, (-.5, 1, -.1)), (6.2, 1.3, (.5, 1, -.1)), (-5.0, 5.6, (-.2, 1, .6)), (5.0, 5.6, (.2, 1, .6))):
        z.cyl(x, y, zz, .09, .1, 'mat_metalpaint_black', 16); z.flat(circle(x, zz, .07, 14), '+y', y + .102, 'emi_bulb', w=.1); z.light('spot', (x, y + .13, zz), '#ffbe78', 95, 'main', (.07,), d, angle=100, blend=.8, fixture=True)
    z.light('area', (0, y + 4.4, -4.6), '#ffd09a', 40, 'main', (3, .1), (0, -1, -.2), fixture=True)
    # the candles that burn there: their glow on vault and stone, small pools; the flames themselves are lamps of the game
    for cx, cy, cz, w in ((-2.4, -4.02, -5.35, 3.4), (0, -3.5, -3.7, 2.4), (3.4, -4.05, -6.2, 2.2), (-4.0, -4.05, -6.25, 2.0), (6.3, -4.2, -5.5, 1.2)): z.light('point', (cx, cy + .06, cz), '#ff9a3c', w, 'emer', (.03,))
    z.emer_lamp('s', 3.2, 3.1, 7, 90) if False else None
