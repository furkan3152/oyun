from lib.arch import *
from .concourse import WARM, front
from .shops import soffit, track, brickwell
from lib import mats
mats.mat('mat_vct_trod', 'vct_plain', '#a89a7c', 2.4, 0, .8, 1., nset='vct')      # where one man has walked for twenty years
def line(z, txt, h, y, mat, x=0, f='sansb', d=.004): t, w = font.outline(txt, h, f, .02); z.flat(affinity.translate(t, x, y), '+z', d, mat, w=.4); return w
Z = {}
def zone(f): Z[f.__name__] = f; return f
def sconce(z, side, v, y=2.1, mat='mat_brass', power=26, color='#ffbf73'):
    with z.at(z.on(side, v), T(0, y, 0)):
        z.lathe([(.02, -.16), (.1, -.1), (.15, .02), (.16, .1), (.14, .1), (.02, .06)], mat, 16, a0=0, a1=180); z.flat(Polygon([(.14 * math.cos(math.pi * i / 10), .14 * math.sin(math.pi * i / 10)) for i in range(11)]), '+y', .085, 'emi_bulb', w=.1); z.light('area', (0, .13, .08), color, power, 'main', (.18, .1), (0, 1, .25), fixture=False); z.light('area', (0, -.2, .1), color, power * .35, 'main', (.1, .06), (0, -1, .2), fixture=True)
@zone
def cinema_foyer(z):
    z.floor('mat_carpet_cinema', [(sbox(-23.2, -12.6, -16.8, -11.8), 'mat_brass'), (sbox(-23.2, -12.5, -16.8, -11.8), 'mat_travertine')]); z.walls([(0, 4.4, 'mat_wall_burgundy'), (0, 1.0, 'mat_wood_walnut')], casing='mat_brass', reveal='mat_wood_walnut'); z.skirting('mat_wood_walnut', .16); z.rail('mat_brass', 1.0, [(0, 0), (.03, .005), (.035, .03), (.03, .055), (0, .06)]); z.crown('mat_brass', .12)
    c = rrect(-28.6, -15, -11.4, -13, .9, 8); z.cove(-28.6, -15, -11.4, -13, 9.4, 260, r=.9, mat='mat_wall_navy', color='#ffb866'); z.ceil('mat_wall_plum', [c], shapes=[(c.buffer(.2), 'mat_brass')]); z.services(avoid=[c, sbox(-24, -12.8, -16, -12)], step=3.4, air=5.5, talk=7, smoke=7)
    R = random.Random(4)
    for i in range(70): x, zz = R.uniform(-28.4, -11.6), R.uniform(-14.8, -13.2); z.flat(circle(x, zz, R.choice((.012, .018, .028)), 6), '-y', 9.4 + .355, 'emi_bulb', w=.1)
    for x in (-30, -24, -20.5, -17, -10.2): sconce(z, 'n', x)
    for x, n in ((-27, '1'), (-14, '2')):
        with z.at(z.on('n', x)): z.extrude(rrect(-1.15, 2.62, 1.15, 3.3, .1), 0, .1, 'mat_enamel_oxblood', bevel=.02); [z.sphere(-1.05 + i * .21, yy, .105, .02, 'emi_bulb', 8, 5, w=.15) for i in range(11) for yy in (2.68, 3.24)]
        with z.at(z.on('n', x), T(0, 2.8, .1)): z.letters('SCREEN ' + n, .28, 'emi_sign_yellow', 'mat_plastic_white', .05, weight=.22)
    for x, i in ((-22.3, 3), (-18.6, 6), (-11.2, 4)):
        with z.at(z.on('n', x)): z.poster(0, 1.15, .95, 1.42, i, 'mat_brass', lit=True)
    with z.at(z.on('w', -14)): z.letters('', .1, 'mat_brass') if False else None; 
    with z.at(z.on('w', -14), T(0, 2.9, 0)): z.letters('POPCORN', .36, 'emi_sign_orange', 'mat_brass', .07, weight=.24, gap=.32)
    with z.at(z.on('e', -14), T(0, 2.9, 0)): z.letters('TICKETS', .36, 'emi_sign_yellow', 'mat_brass', .07, weight=.24, gap=.32)
    for x in (-29.5, -10.5): z.down(x, -14, power=34)
    z.emer_lamp('e', -12.9, 2.5, 14); z.exit_sign(-20, 3.35, -12.3, 0, both=False, hang=.95)
@zone
def cinema(z):
    x0, z0, x1, z1 = z.i; z.floor('mat_carpet_cinema', [(sbox(-30.9, -21.6, -29.2, -18.4), 'mat_stage_black')]); W = [(0, 4.4, 'mat_wall_plum'), (0, 1.0, 'mat_wall_black')]; z.walls(W, casing='mat_wood_walnut'); z.skirting('mat_wood_walnut', .16); z.ceil('mat_ceil_black')
    # screen on the west wall with masking and curtains
    with z.at(z.on('w', -20)):
        z.extrude(rrect(-3.3, .75, 3.3, 3.85, .02).difference(rrect(-3.05, .95, 3.05, 3.65, .01)), 0, .12, 'mat_plastic_black', bevel=.02); z.flat(rrect(-3.05, .95, 3.05, 3.65, .01), '+z', .05, 'emi_screen_cinema', w=.4)
        for s in (-1, 1): z.curtain(s * 3.85, s * 3.1, .05, 4.1, 'mat_velvet_red', 6, .09, .26, two=True)
        z.curtain(-3.85, 3.85, 3.72, 4.38, 'mat_velvet_red', 26, .06, .3); z.box(-3.9, 4.28, .15, 3.9, 4.4, .42, 'mat_wood_walnut', b=.02)
        z.light('area', (0, 2.3, .2), '#cfdcf2', 95, 'main', (5.8, 2.5), (0, 0, 1), fixture=True)
    # acoustic panels + sconces
    for sd in 'ns':
        for i, x in enumerate(np.arange(-27.6, -10.5, 2.6)):
            if not z.free(sd, x - .95, x + .95): continue
            with z.at(z.on(sd, x)): z.extrude(rrect(-.95, 1.15, .95, 3.5, .08), 0, .09, 'mat_velvet_plum' if i % 2 else 'mat_velvet_teal', bevel=.025)
        for x in ((-26.3, -21.1, -15.9) if sd == 'n' else (-21.1, -18.5, -11.1)): sconce(z, sd, x, 2.3, power=12)
    # aisle lights
    for x in np.arange(-28, -10, 1.6):
        for zz in (-23.5, -16.5): z.box(x - .06, z.y, zz - .03, x + .06, z.y + .05, zz + .03, 'mat_brass', b=.01, w=.5); z.flat(sbox(x - .045, z.y + .01, x + .045, z.y + .035), '+z' if zz < -20 else '-z', zz + (.031 if zz < -20 else -.031), 'emi_bulb', w=.2)
    for zz in (-23.4, -16.6): z.light('area', (-19, z.y + .06, zz), '#ffb866', 9, 'main', (17, .05), (0, .2, 1 if zz < -20 else -1))
    # projection window on the east wall
    with z.at(z.on('e', -20)): z.extrude(sbox(-.6, 2.7, .6, 3.3).difference(sbox(-.5, 2.8, .5, 3.2)), 0, .05, 'mat_metalpaint_black', bevel=.01); z.flat(sbox(-.5, 2.8, .5, 3.2), '+z', .01, 'emi_panel_warm', w=.3)
    for i in range(4): z.box(x0 + 2 + i * 4.8, 4.18 + z.y, z0, x0 + 2.25 + i * 4.8, 4.4 + z.y, z1, 'mat_plastic_black', b=.02, skip='+y')
    z.exit_sign(-14, z.y + 2.75, z1 - .06, 180, both=False); z.exit_sign(-27, z.y + 2.75, z1 - .06, 180, both=False); z.emer_lamp('e', -17, 2.7, 10)
@zone
def playhouse(z):
    y = z.y; C = ['mat_enamel_ochre', 'mat_enamel_bottle', 'mat_enamel_oxblood', 'mat_enamel_slate', 'mat_enamel_rust']; pit = sbox(2.6, -22.6, 9.4, -17.0)
    z.floor('mat_playmat', [(circle(1, -12, 2.6, 48), 'mat_carpet_teal'), (circle(1, -12, 2.6, 48).difference(circle(1, -12, 2.45, 48)), 'mat_enamel_ochre')])
    z.walls([(0, 4.4, 'mat_wall_dusk'), (0, 1.0, 'mat_vinyl_bottle')], sides=dict(n=[(0, 4.4, 'mat_wall_straw'), (0, 1.0, 'mat_vinyl_oxblood')], s=[(0, 4.4, 'mat_wall_stone')]), casing='mat_enamel_oxblood'); z.rail('mat_enamel_ochre', .94, [(0, 0), (.06, 0), (.08, .04), (.06, .08), (0, .08)]); z.skirting('mat_enamel_ochre', .1, .04)
    # padded wall seams
    for sd, a, b in (('w', -24, -12), ('e', -24, -12), ('n', -9, 11)):
        with z.at(z.on(sd, (a + b) / 2)):
            w = (b - a) / 2
            for i in range(1, int(2 * w)):
                v = (a + b) / 2 + (-w + i) * (1 if sd in 'ne' else -1)
                if z.free(sd, v - .02, v + .02): z.box(-w + i - .012, .1, 0, -w + i + .012, .94, .012, 'mat_plastic_black', b=.004, w=.3)
    with z.at(z.on('w', -17)):   # hill + sun relief
        for i, (cx, r, c) in enumerate(((-2.4, 2.6, 'bottle'), (1.6, 3.0, 'stone'), (4, 1.9, 'bottle'))): z.extrude(circle(cx, .3, r * .62, 48).intersection(sbox(-4.6, 1.02, 4.05, 4)), 0, .05 + .03 * i, 'mat_enamel_' + c, bevel=.02)
        z.extrude(circle(-.4, 3.0, .55, 40), 0, .06, 'mat_enamel_ochre', bevel=.03)
    # peeky style stage arch on the north wall (1,-22.6): curtain + marquee
    A0 = 2.4 if z.free('n', -1.72, 3.72) else 1.85      # narrower where the rear door of the larger plan stands beside it
    with z.at(z.on('n', 1 if A0 > 2 else .8)):
        ar = unary_union([sbox(-A0, 0, A0, 2.4), ellipse(0, 2.4, A0, 1.35, 56)]); z.extrude(ar.buffer(.32).intersection(sbox(-9, 0, 9, 9)).difference(ar), 0, .4, 'mat_enamel_oxblood', bevel=.05)
        pts = [q for q in np.asarray(ar.buffer(.16).exterior.coords)[:-1] if q[1] > .3]; ln = LineString([q for q in np.asarray(ar.buffer(.16).intersection(sbox(-9, .4, 9, 9)).exterior.coords) if q[1] > .41]); 
        for i in range(25): q = ln.interpolate(i / 24, normalized=True); z.sphere(q.x, q.y, .41, .045, 'emi_bulb', 10, 6, w=.15)
        z.curtain(-A0, 1.5 - A0, .02, 3.7, 'mat_velvet_blue', 7, .08, .16); z.curtain(A0 - 1.5, A0, .02, 3.7, 'mat_velvet_blue', 7, .08, .16); z.curtain(-A0, A0, .02, 3.75, 'mat_velvet_plum', 13, .05, .06); z.light('spot', (0, 3.4, 2.2), WARM, 160, 'main', (.1,), (0, -.6, -1), angle=70, fixture=True)
        for s in (-1, 1): z.extrude(star(s * 3.6, 3.0, .4), 0, .08, 'emi_sign_yellow', 'mat_plastic_white', bevel=.02, wface=.3)
    # ball pit walls: soft blocks
    x0, z0, x1, z1 = pit.bounds; 
    for a, b, c, d in ((x0 - .3, z0 - .3, x1 + .3, z0), (x0 - .3, z1, x1 + .3, z1 + .3), (x0 - .3, z0, x0, z1), (x1, z0, x1 + .3, z1)):
        lx, lz = c - a, d - b; n = max(1, round(max(lx, lz) / 1.1))
        for i in range(n):
            if b == z1 and i in (2, 3): continue   # way in, south side
            q = (a + lx * i / n, b, a + lx * (i + 1) / n, d) if lx > lz else (a, b + lz * i / n, c, b + lz * (i + 1) / n); z.box(q[0] + .006, y, q[1] + .006, q[2] - .006, y + .62, q[3] - .006, C[i % 5], b=.06, seg=3); z.col(q[0], y, q[1], q[2], y + .62, q[3])
    for x, zz in ((x0 - .15, z0 - .15), (x1 + .15, z0 - .15), (x0 - .15, z1 + .15), (x1 + .15, z1 + .15)): z.cyl(x, y, zz, .2, 2.7, 'mat_vinyl_mustard', 20, b=.03); z.sphere(x, y + 2.78, zz, .24, 'mat_enamel_oxblood', 18, 10)
    net = lambda p, q: [z.tube([(p[0] + (q[0] - p[0]) * t, y + 2.62 - .15 * math.sin(math.pi * t), p[1] + (q[1] - p[1]) * t) for t in np.linspace(0, 1, 9)], .035, 'mat_enamel_ochre', 8, w=.6)]
    net((x0, z0 - .15), (x1, z0 - .15)); net((x0 - .15, z0), (x0 - .15, z1)); net((x1 + .15, z0), (x1 + .15, z1)); net((x0, z1 + .15), (x1, z1 + .15))
    # ceiling: white with big colour rings and lamps
    z.ceil('mat_ceil_white', shapes=[(circle(-4.5, -17.5, 3.0, 56), 'mat_wall_bottle'), (circle(-4.5, -17.5, 2.2, 48), 'mat_wall_stone'), (circle(6, -19.8, 3.0, 56), 'mat_wall_rust'), (circle(6, -19.8, 2.2, 48), 'mat_wall_stone'), (circle(3.6, -14.4, 1.6, 48), 'mat_wall_ochre')]); z.services(avoid=[circle(x, zz, .5) for x, zz in ((-4.5, -17.5), (6, -19.8), (3.6, -14.4), (-6, -13.9), (-1, -20.6))] + [sbox(-9, -24, 11, -22.6)], step=3.6, air=7)
    for i, (x, zz) in enumerate(((-4.5, -17.5), (6, -19.8), (3.6, -14.4), (-6, -13.9), (-1, -20.6))): z.globe(x, y + 3.55, zz, .3, 150, '#ffdca8', .45, 'mat_enamel_' + ('oxblood', 'bottle', 'ochre', 'slate', 'rust')[i])
    # tunnel portal (play_tunnel) : big soft ring set
    ax, _, az = z.an('play_tunnel')
    for i in range(5):
        with z.at(T(ax - 1.2 + i * .62, y + .62, az - .2), RY(90)): z.tube([(.62 * math.cos(t * math.pi / 14), .62 * math.sin(t * math.pi / 14), 0) for t in range(28)], .085, C[i], 10, closed=True, w=.7)
    with z.at(T(ax - 1.3, y + .62, az - .2), RY(90)): z.lathe([(.6, 0), (.6, .01)], C[0], 8) if False else None
    z.emer_lamp('w', -13, 2.6); z.emer_lamp('e', -15.6, 2.6); z.cctv(-2, -14); z.exit_sign(1, y + 3.05, -12.5, 180, hang=1.23)
    with z.at(z.on('e', -14)): pass
@zone
def arcade(z):
    y = z.y; z.floor('mat_carpet_arcade', [(sbox(18.4, -12.5, 23.6, -11.8), 'mat_steel'), (rrect(15.4, -22.6, 18.6, -19.4, .2), 'mat_plastic_black')]); z.walls([(0, 4.4, 'mat_wall_purple'), (0, 1.0, 'mat_wall_black')], sides=dict(n=[(0, 4.4, 'mat_wall_navy'), (0, 1.0, 'mat_wall_black')]), casing='mat_metalpaint_black'); z.skirting('mat_plastic_black', .14); z.ceil('mat_ceil_black')
    # neon coves + planets
    for h, c in ((1.04, 'pink'), (3.6, 'teal')):
        for sd, a, b in (('n', 11.3, 30.7), ('w', -23.7, -12.4), ('e', -23.7, -12.4)):
            with z.at(z.on(sd, (a + b) / 2)): w = (b - a) / 2; z.box(-w, h - .05, 0, w, h - .02, .07, 'mat_plastic_black', b=.005, w=.4); z.tube([(-w, h, .05), (w, h, .05)], .016, 'emi_sign_' + c, 8, w=.25)
    with z.at(z.on('n', 21)):
        z.extrude(circle(-5, 2.45, .85, 48), 0, .1, 'mat_plastic_orange', bevel=.04); z.neonpath([(-5 + 1.5 * math.cos(t * math.pi / 20) * .97 - .25 * math.sin(t * math.pi / 20), 2.45 + .22 * math.sin(t * math.pi / 20) + .4 * math.cos(t * math.pi / 20), .2) for t in range(40)], 'emi_sign_yellow', .022, closed=True)
        with z.at(T(1.0, 2.3, 0)): z.neon('INSERT COIN', .52, 'emi_sign_pink', .08, .017, gap=.34); z.neonpath([(-2.7, -.2), (2.7, -.2)], 'emi_sign_teal', .014, .08)
        for i, (x, yy, r, c) in enumerate(((6.6, 2.8, .5, 'teal'), (7.7, 2.0, .24, 'pink'), (-7.6, 1.9, .3, 'yellow'), (-8.2, 3.1, .2, 'white'))): z.extrude(circle(x, yy, r, 32), 0, .07, 'mat_plastic_' + c, bevel=.03); z.neonpath([(x + (r + .07) * math.cos(t * math.pi / 14), yy + (r + .07) * math.sin(t * math.pi / 14)) for t in range(28)], 'emi_sign_' + ('teal', 'pink', 'yellow', 'white')[i], .012, .06, closed=True)
        z.light('area', (0, 2.4, .4), '#ff5fb0', 70, 'main', (6, .5), (0, -.3, 1), fixture=True)
    R = random.Random(8)
    for i in range(160): z.flat(circle(R.uniform(11.4, 30.6), R.uniform(-23.6, -12.4), R.choice((.012, .02, .03)), 6), '-y', y + 4.395, 'emi_sign_' + R.choice(('white', 'white', 'teal', 'pink')), w=.05)
    # ceiling light ring frames
    for x, zz, c, c2 in ((16, -17, 'teal', '#2de8d8'), (21, -17.2, 'pink', '#ff5fa8'), (26, -17, 'purple', '#a066ff')):
        with z.at(T(x, y + 3.75, zz)): 
            rr = [(1.35 * math.cos(t * math.pi / 24), 1.35 * math.sin(t * math.pi / 24)) for t in range(48)]; z.sweep(rr, 0, [(0, 0), (.1, 0), (.1, .1), (0, .1), (0, 0)], 'mat_plastic_black', closed=True, w=.4); z.tube([(a * .955, .05, b * .955) for a, b in rr], .02, 'emi_sign_' + c, 8, closed=True, w=.2)
            for a in range(4): b = a * math.pi / 2; z.tube([(1.3 * math.cos(b), .1, 1.3 * math.sin(b)), (1.3 * math.cos(b), .65, 1.3 * math.sin(b))], .008, 'mat_darkmetal', 5, w=.3)
        z.light('disk', (x, y + 3.7, zz), c2, 130, 'main', (2.4,), fixture=True)
    for x, zz in ((13.4, -14.2), (28.8, -14.2), (13.2, -21.6), (28.6, -21)): z.down(x, zz, power=60, color='#ffc78a')
    # railing wall counter by the door
    z.emer_lamp('w', -14.5, 2.6); z.emer_lamp('e', -18, 2.7); z.cctv(26, -13.6); z.exit_sign(21, y + 3.05, -12.5, 180, hang=1.23)
@zone
def food_court(z):
    y = z.y; x0, z0, x1, z1 = z.i; S = []; r = random.Random(3); P = ['teal', 'coral', 'mustard', 'mauve']
    for i in range(6): S.append((sbox(-31 + i * 4.67, 12, -31 + i * 4.67 + 2.33, 20.6), 'mat_checker'))
    S = [(rrect(-28.5, 13.2, -5.5, 19.4, 1.4, 8).buffer(.2), 'mat_terrazzo_charcoal'), (rrect(-28.5, 13.2, -5.5, 19.4, 1.4, 8), 'mat_checker'), (sbox(-31, 21.7, -3, 21.85), 'mat_terrazzo_charcoal'), (sbox(-31, 21.85, -3, 24), 'mat_tile_white')]
    z.floor('mat_terrazzo_cream', S); FC = [(0, 4.4, 'mat_wall_stone'), (0, 1.2, 'mat_glaze_bottle'), (1.2, 1.3, 'mat_glaze_oxblood')]; z.walls(FC, sides=dict(s=[(0, 4.4, 'mat_glaze_bone')]), casing='mat_wood_smoked'); z.skirting('mat_travertine', .14)
    c = rrect(-27.4, 13.6, -6.6, 18.8, 1.4, 8); z.cove(-27.4, 13.6, -6.6, 18.8, y + 4.4, 420, r=1.4); z.ceil('mat_ceil_white', [c], shapes=[(c.buffer(.35), 'mat_wall_smoke')]); z.services(avoid=[c.buffer(.3), sbox(-31, 20.9, -3, 24)], step=3.6, air=7.4)
    with z.at(z.on('w', 16)):   # the clock over the tables, stopped with the mall
        z.extrude(circle(0, 2.7, .6, 40), 0, .05, 'mat_brass', bevel=.015); z.flat(circle(0, 2.7, .54, 40), '+z', .052, 'mat_enamel_cream')
        for i in range(12): z.flat(affinity.translate(affinity.rotate(sbox(-.014, .41, .014, .5), -30 * i, origin=(0, 0)), 0, 2.7), '+z', .054, 'mat_plastic_black', w=.4)
        for a, l, w in ((-62, .3, .022), (18, .42, .014)): z.extrude(affinity.translate(affinity.rotate(rrect(-w, -.07, w, l, .01), -a, origin=(0, 0)), 0, 2.7), .056, .064, 'mat_plastic_black')
    with z.at(z.on('e', 16)):
        with z.at(T(0, 2.3, 0)): z.letters('EAT. SMILE. REPEAT.', .36, 'emi_sign_orange', 'mat_brass', .07, weight=.24)
    # four stalls: counters at z=21.85..21.45, dividers, canopies with menu boards
    st = [(-25.9, -20.1, 'teal', 'LUCKY NOODLE', 9, 'teal'), (-19.9, -14.1, 'coral', 'BIG SMILE BURGERS', 8, 'red'), (-13.9, -8.1, 'purple', 'SLICE OF LIFE', 10, 'orange'), (-7.9, -3.3, 'pink', 'DAIRY GOOD', 11, 'pink')]; cm = dict(coral='mat_glaze_oxblood', teal='mat_glaze_bottle', purple='mat_glaze_slate', pink='mat_glaze_honey'); pm = dict(coral='mat_enamel_oxblood', teal='mat_enamel_bottle', purple='mat_enamel_slate', pink='mat_enamel_rust')
    for a, b, k, nm, cell, sg in st:
        m = (a + b) / 2; w = b - a
        z.box(a + .1, y, 21.92, b - .1, y + .98, 22.36, cm[k], b=.02); z.box(a + .02, y + .98, 21.85, b - .02, y + 1.04, 22.42, 'mat_steel', b=.02); z.col(a, y, 21.85, b, y + 1.04, 22.42)
        z.box(a, y + 3.0, 21.8, b, y + 4.1, 22.1, pm[k], b=.05, seg=2); z.box(a - .02, y + 2.94, 21.76, b + .02, y + 3.0, 22.12, 'mat_steel', b=.01)
        with z.at(T(m, y + 3.32, 21.8), RY(180)): z.letters(nm, .44 if len(nm) < 15 else .38, 'emi_sign_' + ('white' if k != 'pink' else 'yellow'), 'mat_plastic_white', .1, weight=.25)
        # awning strips
        n = 10
        for i in range(n):
            u = a + w * i / n; uu = a + w * (i + 1) / n; z.add([[(u, y + 3.0, 21.8), (uu, y + 2.62, 21.2), (u, y + 2.62, 21.2)], [(u, y + 3.0, 21.8), (uu, y + 3.0, 21.8), (uu, y + 2.62, 21.2)]], 'mat_enamel_cream' if i % 2 else pm[k]); z.add([[(u, y + 3.0, 21.8), (u, y + 2.62, 21.2), (uu, y + 2.62, 21.2)], [(u, y + 3.0, 21.8), (uu, y + 2.62, 21.2), (uu, y + 3.0, 21.8)]], 'mat_enamel_cream' if i % 2 else pm[k])
            z.flat(Polygon([(u, y + 2.62), (uu, y + 2.62)] + arcpts((u + uu) / 2, y + 2.56, w / n / 2, 0, -180, 6)), '-z', 21.2, 'mat_enamel_cream' if i % 2 else pm[k]); z.flat(Polygon([(u, y + 2.62), (uu, y + 2.62)] + arcpts((u + uu) / 2, y + 2.56, w / n / 2, 0, -180, 6)), '+z', 21.203, 'mat_enamel_cream' if i % 2 else pm[k])
        q = .55 if k == 'purple' and 'front_hoist_f' in L.get('fronts', {}) else 0      # the larger plan has a goods hoist in this kitchen
        with z.at(z.on('s', m)): z.poster(q, 2.05, min(4.4, w - .5) - q, (min(4.4, w - .5) - q) / 4, cell, 'mat_metalpaint_black', .05, lit=True); z.box(-w / 2 + .3 + (1.45 if q else 0), 1.5, 0, w / 2 - .3, 1.54, .3, 'mat_steel', b=.008)
        z.light('area', (m, y + 2.9, 22.5), WARM, 95, 'main', (w * .8, .3), fixture=True); 
    for x in (-26.0, -20.0, -14.0, -8.0): z.box(x - .1, y, 21.85, x + .1, y + 4.4, z1, 'mat_glaze_bone', b=.01, skip='+y'); z.col(x - .1, y, 21.85, x + .1, y + 4.4, z1)
    # kitchen pass on the left: half wall with a steel shelf, way in along the west wall
    z.box(-28.9, y, 21.92, -26.1, y + 1.1, 22.1, 'mat_tile_white', b=.02); z.box(-28.95, y + 1.1, 21.8, -26.1, y + 1.15, 22.25, 'mat_steel', b=.012); z.box(-30.88, y + 3.0, 21.85, -26.1, y + 4.4, 22.05, 'mat_tile_white', b=.02, skip='+y'); z.box(-30.88, y + 2.96, 21.82, -26.1, y + 3.0, 22.08, 'mat_steel', b=.008); z.col(-28.9, y, 21.85, -26.1, y + 1.15, 22.25)
    with z.at(T(-28.5, y + 3.35, 21.85), RY(180)): t, w_ = font.text('KITCHEN', .4, .2); z.flat(affinity.translate(t, 0, 0), '+z', .004, 'mat_plastic_teal')
    z.box(-29.0, y + 1.9, 23.4, -26.2, y + 1.94, 23.86, 'mat_steel', b=.008); z.box(-28.6, y + 2.5, 23.0, -26.4, y + 3.1, 23.86, 'mat_steel', b=.03); z.tube_lamp(-28.4, 22.9, 1.3, y + 4.4, 62, 'x', drop=1.1)
    for x, zz in ((-25, 15.2), (-20, 17.4), (-14, 15.2), (-9, 17.4)): z.dome_lamp(x, y + 2.75, zz, .4, 90, 'mat_metalpaint_red' if x in (-25, -14) else 'mat_metalpaint_green', 1.25)
    for x in (-30, -26, -21, -16, -11, -4): z.down(x, 12.9 if x != -4 else 21.6, power=34)
    for x, zz in ((-30.2, 13), (-3.8, 13), (-3.8, 19.6)): z.planter(x, zz, .5, .5, 'mat_glaze_oxblood', int(-x), kind=1)
    if 'front_hoist_f' in L.get('fronts', {}): hoist(z, L['fronts']['front_hoist_f'], True)
    z.emer_lamp('w', 13.4, 2.8); z.emer_lamp('e', 17, 2.8); z.cctv(-17, 19.8); z.exit_sign(-6, y + 4.02, 14, 90, hang=.12, arrow=1)
@zone
def security(z):
    """the room that watches: the alarm board of the mall over the second desk, the key cabinet, everything wired to the wall of screens"""
    y = z.y; x0, z0, x1, z1 = z.i; h = 2.95; r = random.Random(1992)
    way = unary_union([LineString([(2, 12), (2.1, 14.6), (.6, 16.8), (-.7, 16.9)]).buffer(.52, join_style=1), LineString([(2.1, 14.2), (4.7, 13.6)]).buffer(.42), LineString([(.6, 16.8), (3.0, 17.2), (3.0, 19.0)]).buffer(.36)]).simplify(.02)
    z.floor('mat_vct_stone', [(z.reg.difference(z.reg.buffer(-.3, join_style=2)), 'mat_vct_olive'), (way, 'mat_vct_trod'), (rrect(-1.5, 16.35, .9, 17.75, .06), 'mat_rubber')] + [(sbox(a, b, a + .6, b + .6), 'mat_concrete_floor') for a, b in ((5.1, 18.3), (-1.2, 13.2))])
    z.walls([(0, 4.4, 'mat_wall_police'), (0, 1.1, 'mat_wall_slate'), (1.1, 1.14, 'mat_wall_black')], casing='mat_metalpaint_grey'); z.skirting('mat_rubber', .1, .012); T3 = ((-.6, 14.8), (4.0, 14.8), (1.2, 17.8)); z.flat(z.reg, '-y', y + h, 'mat_ceil_tile')
    for x, zz in T3: z.troffer(x, zz, 1.2, .6, y + h, 70, 'emi_tube_cool', '#e9f1ff', louver=True)
    z.services(y + h, [sbox(x - .6, q - .3, x + .6, q + .3) for x, q in T3] + [sbox(-1.7, 19.2, 6.9, 19.9)], step=2.9, air=4.8, talk=99, smoke=6)
    with z.at(z.on('s', 1)):   # monitor wall frame
        z.extrude(rrect(-2.6, .85, 2.6, 2.75, .08), 0, .14, 'mat_metalpaint_grey', bevel=.02); [z.box(-2.5, .95 + i * .6, .14, 2.5, .97 + i * .6, .3, 'mat_steel', b=.005) for i in range(1)]
        for i in range(9): z.tube([(-2.4 + i * .6, 2.75, .05), (-2.4 + i * .6 + .05 * math.sin(i), 2.95, .05)], .014, 'mat_rubber', 6, w=.4)
        for q in (-2.2, -1.1, 0, 1.1, 2.2): z.box(q - .5, .16, 0, q + .5, .8, .035, 'mat_metalpaint_grey', b=.006); [z.box(q - .36, .3 + k * .05, .035, q + .36, .322 + k * .05, .044, 'mat_metalpaint_black', b=0, w=.3) for k in range(6)]; [z.extrude(circle(q + a * .44, b, .012, 8), .035, .04, 'mat_steel') for a in (-1, 1) for b in (.22, .74)]
        z.light('area', (0, 1.8, .55), '#a9c8ff', 26, 'main', (4.4, 1.4), (0, -.1, 1), fixture=True)
    # cable ladder from the screens to the riser in the corner
    for q in (19.42, 19.72): z.box(-1.7, y + 2.8, q - .012, x1, y + 2.86, q + .012, 'mat_steel', b=.003)
    for k in range(29): z.box(-1.62 + k * .3, y + 2.805, 19.43, -1.6 + k * .3, y + 2.825, 19.71, 'mat_steel', b=0, w=.4)
    for k in range(6): z.tube([(-1.6 + .5 * k, y + 2.838 + .003 * (k % 2), 19.47 + k * .042), (2.6, y + 2.84, 19.475 + k * .041), (6.4, y + 2.838, 19.47 + k * .042), (6.72, y + 2.80, 19.48 + k * .042), (6.80, y + 2.3, 19.5 + k * .042), (6.82, y + .1, 19.5 + k * .042)], .013, ('mat_rubber', 'mat_metalpaint_grey', 'mat_plastic_black')[k % 3], 6, w=.4)
    for q in (.5, 1.4, 2.3): z.box(x1 - .09, y + q, 19.44, x1, y + q + .04, 19.76, 'mat_steel', b=.004)
    z.trunking([(x1 - .02, y + 1.24, 19.4), (x1 - .02, y + 1.24, 12.2)], .09, .05); z.trunking([(x1 - .1, y + 1.24, z0 + .02), (2.78, y + 1.24, z0 + .02)], .09, .05)
    # ---- the big thing: the alarm board. Two floors of the mall in enamel, a lens for every room. One room was taped over in 1996
    with z.at(z.on('n', 4.9)):
        z.extrude(rrect(-1.95, 1.34, 1.72, 2.72, .03), 0, .09, 'mat_metalpaint_grey', bevel=.014); z.flat(rrect(-1.89, 1.4, 1.66, 2.66, .02), '+z', .0915, 'mat_enamel_cream'); k = .0252
        for st, ox, cap in (('G', -1.03, 'GROUND FLOOR'), ('F', .74, 'UPPER FLOOR')):
            for n, q in L['rooms'].items():
                a, b, c, e = q['rect']
                if q['storey'] != st or q.get('inside') or a < -34 or c > 34 or b < -25 or e > 25: continue
                g = sbox(ox + a * k, 2.02 - e * k, ox + c * k, 2.02 - b * k).buffer(-.004, join_style=2); m = 'mat_enamel_stone' if n.startswith('concourse') else 'mat_enamel_oxblood' if (c - a) * (e - b) > 100 else 'mat_enamel_bottle'
                if g.is_empty: continue
                z.extrude(g, .091, .096, m, bevel=.0012, wside=.5); v = g.representative_point(); z.extrude(circle(v.x, v.y, .009, 10), .096, .104, 'mat_brass', bevel=.002, wside=.4)
            line(z, cap, .036, 2.606, 'mat_wall_black', ox, d=.093)
        line(z, 'INTRUDER ALARM  ZONES 1 TO 48', .036, 1.44, 'mat_wall_black', -1.03, d=.093)
        z.extrude(affinity.rotate(sbox(.98, 1.44, 1.24, 1.485), 4), .096, .0975, 'mat_plastic_cream'); z.extrude(affinity.rotate(sbox(.98, 1.475, 1.24, 1.52), -3), .096, .0985, 'mat_plastic_cream')
        [z.extrude(circle(a, b, .013, 10), .0915, .1, 'mat_steel') for a in (-1.86, 1.63) for b in (1.43, 2.63)]
        for i in range(8): z.box(-1.86 + i * .07, 1.2, .0, -1.82 + i * .07, 1.32, .035, 'mat_metalpaint_grey', b=.003, w=.5)
    # ---- the key cabinet, left open: every key has its hook, four hooks are bare
    with z.at(z.on('w', 17.3)):
        z.extrude(sbox(-.42, 1.16, .42, 2.12).difference(sbox(-.395, 1.185, .395, 2.095)), 0, .13, 'mat_metalpaint_grey', bevel=.005); z.flat(sbox(-.395, 1.185, .395, 2.095), '+z', .006, 'mat_enamel_bottle')
        for j in range(6):
            z.box(-.37, 2.03 - j * .145, .006, .37, 2.045 - j * .145, .012, 'mat_plastic_cream', b=0, w=.4)
            for i in range(8):
                u, v = -.33 + i * .094, 2.015 - j * .145; z.tube([(u, v, .006), (u, v - .004, .03), (u, v + .008, .036)], .0025, 'mat_brass', 5, w=.3)
                if (i, j) in ((2, 1), (6, 2), (3, 4), (7, 5)): continue
                a = r.uniform(-7, 7); z.extrude(affinity.rotate(rrect(u - .015, v - .052, u + .015, v - .006, .006), a, origin=(u, v)), .026, .03, ('mat_enamel_oxblood', 'mat_enamel_cream', 'mat_enamel_ochre')[j % 3], wside=.4); z.extrude(affinity.rotate(unary_union([circle(u, v - .062, .012, 10), sbox(u - .003, v - .105, u + .003, v - .07)]), a * 1.4, origin=(u, v)), .027, .0295, 'mat_steel', wside=.4)
        with z.at(T(-.42, 0, .13), RY(-108)): z.extrude(sbox(-.84, 1.16, 0, 2.12), -.018, 0, 'mat_metalpaint_grey', bevel=.004); z.extrude(circle(-.78, 1.64, .02, 12), 0, .02, 'mat_steel')
    with z.at(z.on('e', 16)): z.poster(1.75, 1.42, .72, 1.08, 1, 'mat_metalpaint_black')
    z.emer_lamp('w', 15.6, 2.4, 14); z.vent('n', -1.6, 2.4); z.exit_sign(2, y + 2.72, 12.18, 0, both=False)
def hoist(z, f, up, skin='mat_enamel_stone'):
    """goods hoist of the kitchens: a steel housing against the south wall with a two-leaf hatch; `up`: it stands half open, somewhere below a lamp burns"""
    x, _, zf = f['pos']; y = z.y; w = f['w'] / 2; zb = z.i[3]; a, b = .82, .82 + f['h'] * .8; H = 2.36
    with z.at(T(x, y, zf), RY(180)):
        z.extrude(sbox(-w - .14, 0, w + .14, H).difference(sbox(-w + .1, a, w - .1, b)), -.03, 0, skin, bevel=.004)
        z.extrude(sbox(-w + .02, a - .08, w - .02, b + .08).difference(sbox(-w + .1, a, w - .1, b)), 0, .03, 'mat_steel', bevel=.004); z.box(-w, a - .06, 0, w, a - .02, .16, 'mat_steel', b=.006)
        q = b - .28 if up else (a + b) / 2
        for y0, y1 in ((q, b), (a, (a + b) / 2)) if not up else ((q, b),): z.box(-w + .1, y0 + .004, -.075, w - .1, y1, -.045, 'mat_steel', b=.004); z.tube([(-.14, (y0 + .07 if y0 > a else y1 - .07), -.045), (-.14, (y0 + .07 if y0 > a else y1 - .07), -.01), (.14, (y0 + .07 if y0 > a else y1 - .07), -.01), (.14, (y0 + .07 if y0 > a else y1 - .07), -.045)], .009, 'mat_steel', 6)
        z.box(w - .06, b + .18, 0, w + .08, b + .42, .03, 'mat_enamel_slate', b=.004); z.extrude(circle(w + .01, b + .35, .022, 12), .03, .042, 'mat_enamel_oxblood'); z.extrude(circle(w + .01, b + .26, .022, 12), .03, .042, 'mat_enamel_bottle')
        t, tw = font.outline('GOODS ONLY  50 KG', .07, 'sansb'); z.flat(affinity.translate(t, -.12, b + .24), '+z', .0012, 'mat_metalpaint_oxblood')
    z.flat(sbox(zf + .03, y, zb, y + H), '-x', x - w - .14, skin); z.flat(sbox(zf + .03, y, zb, y + H), '+x', x + w + .14, skin); z.flat(sbox(x - w - .14, zf - .0, x + w + .14, zb), '+y', y + H, skin); z.col(x - w - .14, y, zf, x + w + .14, y + H, zb)
    if up:
        d = -3.2; r = sbox(x - w + .04, zf + .09, x + w - .04, zb - .02)      # the shaft, seen from inside only
        for pl, k, p in (('+x', x - w + .04, sbox(zf + .09, y + d, zb - .02, y + b)), ('-x', x + w - .04, sbox(zf + .09, y + d, zb - .02, y + b)), ('-z', zb - .02, sbox(x - w + .04, y + d, x + w - .04, y + b)), ('+z', zf + .09, sbox(x - w + .04, y + d, x + w - .04, y + a))): z.flat(p, pl, k, 'mat_concrete_dark', w=.6)
        z.flat(r, '-y', y + b, 'mat_concrete_dark', w=.4); z.flat(r, '+y', y + d, 'mat_concrete_dark', w=.4)
        for q in (-.12, .12): z.tube([(x + q, y + b, zb - .3), (x + q, y + d, zb - .3)], .007, 'mat_steel', 5, w=.3)
        z.light('point', (x + .2, y + d + .5, zf + .4), '#ffb062', 2.2, 'emer', (.05,))
    else: z.flat(sbox(x - w + .1, y + a, x + w - .1, y + b), '-z', zf + .08, 'mat_plastic_black', w=.3)
def service_walls(): return [(0, 4.4, 'mat_brick_paint'), (0, 1.2, 'mat_block_bottle'), (1.2, 1.24, 'mat_metalpaint_yellow')]
@zone
def exit_corridor(z):
    y = z.y; z.floor('mat_epoxy_green', [(sbox(7, 13.35, 28, 13.65), 'mat_metalpaint_green')]); z.walls(service_walls(), casing='mat_metalpaint_grey'); z.skirting('mat_rubber', .1, .012); z.ceil('mat_ceil_concrete')
    z.duct(7.2, 14.3, 27.9, 14.3, y + 3.55, .6, .45); z.pipe([(7.2, y + 3.9, 12.5), (27.8, y + 3.9, 12.5)], .06, 'mat_metalpaint_red', 2.2); z.pipe([(7.2, y + 3.75, 12.75), (27.8, y + 3.75, 12.75)], .035, 'mat_metalpaint_grey', 2.2)
    for i, x in enumerate((10, 15.5, 21, 26)): z.tube_lamp(x, 13.4, 1.3, y + 3.9, 58, 'x', drop=.5)
    f = L.get('fronts', {}).get('front_mgmt')      # the larger plan: the shut door of the management, brown paper inside its pane
    if f:
        with z.at(z.on('s', f['pos'][0])):
            w = f['w'] / 2; h = f['h']; z.extrude(sbox(-w - .09, 0, w + .09, h + .09).difference(sbox(-w, -1, w, h)), 0, .03, 'mat_wood_smoked', bevel=.006); z.extrude(sbox(-w, .008, w, h).difference(sbox(-w + .2, 1.1, w - .2, h - .22)), 0, .012, 'mat_wood_walnut', bevel=.003); z.flat(sbox(-w + .2, 1.1, w - .2, h - .22), '+z', .002, 'mat_cardboard')
            for a in (-.17, .17): [z.extrude(circle(a, q, .006, 8), .012, .0135, 'mat_plastic_black') for q in (.86, .98)]
            z.flat(rrect(-.19, .84, .19, 1.0, .005), '+z', .0125, 'mat_wood_oak'); z.sphere(-w + .09, 1.02, .05, .03, 'mat_brass', 14, 8); z.cyl(-w + .09, 1.02, .012, .012, .03, 'mat_brass', 8) if False else None
    with z.at(z.on('s', 14.6 if f else 18)):
        t, w = font.text('EXIT', .7, .24); z.flat(affinity.translate(t, 0, 1.55), '+z', .004, 'mat_plastic_green'); z.flat(Polygon([(-1.3, 1.9), (-1.75, 1.9), (-1.75, 2.1), (-2.2, 1.78), (-1.75, 1.46), (-1.75, 1.66), (-1.3, 1.66)]).buffer(.02), '+z', .004, 'mat_plastic_green')
    z.exit_sign(17.5, y + 3.0, 13.5, 90, hang=1.0, arrow=None); z.exit_sign(27.8, y + 2.72, 13.5, -90, both=False); z.emer_lamp('s', 11, 2.7, 16); z.emer_lamp('s', 24, 2.7, 16); z.strip([(7.2, 12.25), (27.8, 12.25)]); z.strip([(7.2, 14.75), (27.8, 14.75)])
    if 'ladder_exit' in L.get('ladders', {}):      # the hatch the ladder comes out of
        x, _, zz = L['links']['ladder_exit']['b']['pos']; z.box(x - .75, z.top - .05, zz - .42, x + .75, z.top, zz + .42, 'mat_metalpaint_grey', b=.006, skip='+y'); z.box(x - .68, z.top - .064, zz - .35, x + .68, z.top - .05, zz + .35, 'mat_metalpaint_yellow', b=.004, skip='+y'); z.tube([(x - .6, z.top - .06, zz), (x - .6, z.top - .34, zz)], .006, 'mat_steel', 5)
@zone
def exit_lobby(z):
    y = z.y; z.floor('mat_epoxy_green', [(sbox(28, 13.35, 32.9, 13.65), 'mat_metalpaint_green'), (sbox(32.6, 13.65, 32.9, 17), 'mat_metalpaint_green'), (sbox(32.7, 15.9, 34, 18.1), 'mat_metalpaint_yellow')]); z.walls(service_walls(), sides=dict(e=service_walls()), casing='mat_metalpaint_green'); z.skirting('mat_rubber', .1, .012); z.ceil('mat_ceil_concrete')
    z.tube_lamp(31, 15, 1.3, y + 4.4, 60, 'x', drop=.8); z.tube_lamp(31, 18, 1.3, y + 4.4, 55, 'x', drop=.8)
    with z.at(z.on('e', 17)):
        z.exit_sign(0, 2.72, .06, 0, both=False); t, w = font.outline('ALARM WILL SOUND', .11, 'sans', .03); z.flat(rrect(-1.0, 3.0, 1.0, 3.26, .03), '+z', .003, 'mat_plastic_yellow'); z.flat(affinity.translate(t, 0, 3.075), '+z', .0045, 'mat_plastic_black')
    with z.at(z.on('s', 31)): t, w = font.text('NO RE-ENTRY', .34, .22); z.flat(affinity.translate(t, 0, 1.7), '+z', .004, 'mat_plastic_red')
    z.pipe([(33.6, y, 19.6), (33.6, y + 4.4, 19.6)], .06, 'mat_metalpaint_red', 1.4); z.pipe([(28.4, y + 3.9, 12.5), (33.6, y + 3.9, 12.5), (33.6, y + 3.9, 19.6)], .06, 'mat_metalpaint_red', 2); z.duct(29, 14.3, 29, 19.7, y + 3.6, .5, .4); z.emer_lamp('s', 29.6, 2.7, 18); z.vent('w', 18.4, .3, .7, .4); z.strip([(28.2, 14.75), (31.6, 14.75), (31.6, 17.9)])
def _closed(z):
    """sealed units: never entered, a bare shell so that every room has a model"""
    z.floor('mat_concrete_floor'); z.walls([(0, z.h, 'mat_wall_grime')]); z.ceil('mat_ceil_concrete')
@zone
def closed_shop_a(z): _closed(z)
@zone
def closed_shop_b(z): _closed(z)
