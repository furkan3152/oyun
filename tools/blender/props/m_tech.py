"""VoltHouse and gadgets: vacuums, TV wall, CRT, VCR, cameras, phones."""
from lib import *
from m_toys import lens
def screen(p, n, x, y, z, w, h, reg, bulge=0, face='-y'):
    """screen as its own mesh object emi_screen_<n> (material emi_screen), so video/RT can be swapped at runtime. UVs of the mesh cover the atlas region; UV1 is metres."""
    with p.part(f'screen_{n}', (x, y, z)):
        if bulge: u0, v0, u1, v1 = EMI[reg][:4]; vs, uv = [], []; N = 6; [(vs.append((x + (i / N - .5) * w, y - bulge * (1 - (2 * i / N - 1) ** 2 * .6 - (2 * j / N - 1) ** 2 * .4), z + (j / N - .5) * h)), uv.append((u0 + (u1 - u0) * i / N, v0 + (v1 - v0) * j / N))) for j in range(N + 1) for i in range(N + 1)]; p.add(vs, [[j * (N + 1) + i, j * (N + 1) + i + 1, (j + 1) * (N + 1) + i + 1, (j + 1) * (N + 1) + i] for j in range(N) for i in range(N)], 'emi_screen', uv=uv)
        else: p.quad(x, y, z, w, h, reg, 'emi_screen', face)
@prop('vacuum')
def _(p):
    p.lathe(0, 0, .012, [(0, 0), (.15, 0), (.165, .01), (.17, .03), (.17, .05), (.163, .062), (.15, .066), (0, .068)], 'mat_pal_gloss', 'white', 36); p.lathe(0, 0, .078, [(.148, 0), (.149, .004), (.12, .006), (0, .006)], 'mat_pal_gloss', 'charcoal', 36); p.lathe(0, .03, .083, [(0, 0), (.045, 0), (.045, .018), (.04, .024), (0, .024)], 'mat_pal_plastic', 'charcoal', 20); p.torus(0, .03, .096, .045, .003, 'mat_pal_metal', 'teal', 20, 6)
    p.lathe(0, 0, .018, [(.168, 0), (.178, .004), (.18, .02), (.178, .036), (.168, .04)], 'mat_pal_matte', 'charcoal', 24, a0=180, a1=360)
    with p.part('emi_face', (0, -.10, .086)): [p.ball(sx * .028, -.105, .0845, .011, 'emi_blue', sc=(1, 1.3, .25), seg=10, rings=5) for sx in (-1, 1)]; p.tube([(.02 * sin(rad(a)), -.076 - .012 * cos(rad(a)), .085) for a in range(-70, 71, 20)][::1], .002, 'emi_blue', seg=5) if 0 else None
    for sx in (-1, 1): p.cyl(sx * .13 - .012, .01, .032, .032, .024, 'mat_pal_matte', 'black', seg=16, axis='x'); [p.bar((sx * .10, -.12, .012), (sx * .10 + sx * .07 * cos(a), -.12 - .07 * sin(a), .006), .0025, 'mat_pal_plastic', 'orange', 4) for a in (0, 1.05, 2.1, 3.14, 4.2, 5.2)]
    p.box(.0, .13, .078, .05, .02, .004, 'mat_pal_gloss', 'red', r=.004)
@prop('vacuum_dock')
def _(p):
    p.box(0, -.09, 0, .22, .16, .012, 'mat_pal_plastic', 'charcoal', r=.006); p.box(0, .03, 0, .19, .08, .13, 'mat_pal_gloss', 'white', r=.022, seg=3); p.box(0, -.012, .04, .11, .006, .05, 'mat_pal_plastic', 'charcoal', r=.003); [p.box(sx * .03, -.017, .03, .02, .01, .006, 'mat_pal_metal', 'brass', r=.002) for sx in (-1, 1)]
    with p.part('emi_led', (0, -.0, .115)): p.cyl(0, -.007, .105, .006, .004, 'emi_green', seg=10, axis='y')
def tv(p, n, x, y, z, w, reg, th=.05):
    h = w * .5625; p.box(x, y, z, w, th, h, 'mat_pal_gloss', 'black', r=.008); screen(p, n, x, y - th / 2 - .0008, z + h / 2, w - .035, h - .035, reg); p.box(x, y - th / 2 - .001, z + .004, .05, .002, .006, 'mat_pal_metal', 'steel', r=0)
@prop('tv_wall', wall=True, ao_dist=.4)
def _(p):
    """THE WALL of VoltHouse: 4 x 3 televisions = objects screen_1..12 (row by row from the top left as the viewer sees it), speaker towers left and right. Hangs in the 10 x 2.9 m frame of the zone, bottom at .55"""
    W, H = 9.90, 2.84; p.box(0, .14, 0, W, .06, H, 'mat_pal_matte', 'navy', r=.01); regs = ['tv_cartoon', 'tv_sale', 'tv_sea', 'bars', 'tv_sea', 'tv_cartoon', 'static', 'tv_sale', 'tv_sale', 'tv_sea', 'tv_cartoon', 'tv_sea']; n = 0
    for r in range(3):
        for c in range(4): x = (c - 1.5) * 1.70; z = H - .935 - r * .945; tv(p, n + 1, x, .02, z, 1.61, regs[n]); p.box(x, .09, z + .25, .5, .06, .4, 'mat_pal_metal', 'gunmetal', r=.004); n += 1
    for s in (-1, 1):
        for x in (s * 3.85, s * 4.55):
            p.box(x, .0, .10, .54, .26, 2.62, 'mat_wood_dark', r=.02); p.box(x, -.135, .16, .48, .012, 2.5, 'mat_pal_matte', 'black', r=.004)
            for z, rr in ((.50, .19), (.95, .19), (1.36, .11), (1.62, .06), (1.86, .11), (2.28, .19)):
                p.torus(x, -.142, z, rr, .014, 'mat_pal_metal', 'steel', 28, 6, axis='y'); p.lathe(x, -.14, z, [(rr * .95, .006), (rr * .5, -.03), (rr * .32, -.035), (rr * .3, -.02), (0, -.004)], 'mat_pal_matte', 'charcoal', 24, axis='y')
        with p.part('emi_strip'): p.box(s * 3.46, .06, .06, .03, .02, H - .12, 'emi_blue', r=.004, seg=1)
    [p.quad((c - 1.5) * 1.70 + .66, -.0095, .02 + .06, .08, .11, 'pricetag') for c in range(4)]
@prop('tv_flat')
def _(p):
    p.box(0, .03, 0, .46, .24, .012, 'mat_pal_gloss', 'charcoal', r=.005); p.box(0, .06, .01, .09, .03, .12, 'mat_pal_gloss', 'charcoal', r=.008); tv(p, 1, 0, .02, .09, 1.1, 'tv_sale'); p.box(0, .06, .2, .5, .05, .34, 'mat_pal_plastic', 'charcoal', r=.015)
@prop('crt_tv')
def _(p):
    W, H = .62, .50; p.box(0, -.06, .02, W, .16, H, 'mat_pal_plastic', 'charcoal', r=.025, seg=3); 
    with p.at(0, .02, .02 + H / 2, rx=-90): p.box(0, 0, 0, W - .04, H - .04, .33, 'mat_pal_plastic', 'charcoal', r=.03, taper=(.62, .62), seg=2)
    p.prism(-.055, -.142, .27, [(a * .235, b * .185) for a, b in ((-1, -.86), (-.9, -1), (.9, -1), (1, -.86), (1, .86), (.9, 1), (-.9, 1), (-1, .86))], .012, 'mat_pal_gloss', 'black', r=.004); screen(p, 1, -.055, -.1492, .27, .40, .31, 'static', .016)
    p.box(.245, -.138, .05, .10, .012, .43, 'mat_pal_plastic', 'gunmetal', r=.004); [p.cyl(.245, -.142, z, .024, .016, 'mat_pal_plastic', 'lightgrey', seg=16, axis='y') for z in (.42, .355)]; [p.box(.245, -.146, .28 - i * .012, .07, .004, .004, 'mat_pal_matte', 'black', r=0) for i in range(10)]; p.cyl(.245, -.142, .1, .009, .006, 'mat_pal_gloss', 'red', seg=10, axis='y')
    [p.box(sx * .22, sy * .1 - .02, 0, .05, .05, .025, 'mat_pal_matte', 'black', r=.004) for sx in (-1, 1) for sy in (-1, 1)]; [p.bar((0, .05, .52), (sx * .22, .1, .86), .0035, 'mat_pal_metal', 'steel', 6) for sx in (-1, 1)]; p.ball(0, .05, .52, .035, 'mat_pal_plastic', 'charcoal', sc=(1, 1, .5), seg=12, rings=6)
def vhs(p, reg, sleeve=None):
    p.box(0, 0, 0, .187, .103, .025, 'mat_pal_matte', 'black', r=.003); p.box(0, .046, .003, .15, .012, .019, 'mat_pal_plastic', 'charcoal', r=.002)
    for sx in (-1, 1): p.cyl(sx * .042, .006, .0245, .018, .0012, 'mat_pal_plastic', 'gunmetal', seg=16, bev=0); p.cyl(sx * .042, .006, .025, .008, .0012, 'mat_pal_plastic', 'white', seg=6, bev=0)
    p.quad(0, -.0205, .0256, .14, .046, reg, face='z', crop=(0, .1, 1, .8)); p.quad(0, -.0522, .0125, .15, .018, reg, crop=(0, .1, 1, .5))
for i in range(1, 8): prop(f'vhs_tape_{i}')(lambda p, i=i: vhs(p, f'vhs_{i}'))
for i in range(1, 5): prop(f'vhs_misc_{i}')(lambda p, i=i: vhs(p, f'vhsg_{i}'))
@prop('vcr')
def _(p):
    p.box(0, 0, .012, .43, .32, .095, 'mat_pal_plastic', 'stone', r=.006); p.quad(0, -.1605, .0595, .415, .086, 'vcr_panel'); p.box(-.105, -.162, .073, .19, .004, .026, 'mat_pal_matte', 'black', r=.002); [p.box(sx * .17, sy * .12, 0, .03, .03, .014, 'mat_pal_matte', 'black', r=.003) for sx in (-1, 1) for sy in (-1, 1)]; [p.box(0, -.02 + i * .025, .1065, .34, .01, .002, 'mat_pal_matte', 'charcoal', r=0) for i in range(6)]
    with p.part('emi_led', (.07, -.162, .06)): p.box(.022, -.1615, .049, .10, .001, .028, 'emi_green', r=0) if 0 else p.cyl(-.077, -.162, .068, .003, .002, 'emi_red', seg=8, axis='y', bev=0)
@prop('camcorder')
def _(p):
    """Danny's camera: chunky consumer camcorder, lens towards the front (-Y / Unity +Z), flip-out screen on its left"""
    p.box(0, .01, .022, .062, .125, .072, 'mat_pal_plastic', 'charcoal', r=.014, seg=3); p.box(0, .03, .09, .045, .10, .016, 'mat_pal_plastic', 'gunmetal', r=.006); p.cyl(0, -.048, .06, .031, .05, 'mat_pal_plastic', 'charcoal', r2=.034, seg=24, axis='y'); p.torus(0, -.096, .06, .032, .0032, 'mat_pal_metal', 'steel', 24, 6, axis='y')
    with p.at(0, -.09, .06): lens(p, .03, 20, red=False)
    with p.part('emi_rec', (.018, -.056, .088)): p.ball(.02, -.054, .088, .004, 'emi_red', seg=8, rings=5)
    p.tube(cr([(-.034, -.035, .07), (-.052, 0, .066), (-.050, .045, .06), (-.034, .072, .058)], 4), .009, 'mat_leather_black', seg=7, sx=.35); p.cyl(0, .072, .075, .016, .03, 'mat_pal_plastic', 'charcoal', seg=14, axis='-y'); p.box(0, .078, .025, .046, .022, .042, 'mat_pal_plastic', 'gunmetal', r=.004)
    with p.part('flip', (.032, -.028, .06)):
        with p.at(.032, -.028, .032, rz=-100): p.box(-.042, 0, 0, .082, .010, .056, 'mat_pal_plastic', 'charcoal', r=.004)
    with p.part('screen_1', (.032, -.028, .06)):
        with p.at(.032, -.028, .032, rz=-100): p.quad(-.042, .0055, .028, .070, .044, 'cam_1', 'emi_screen', face='y')
    p.box(0, .01, .105, .012, .04, .006, 'mat_pal_metal', 'steel', r=.002); p.box(0, .01, 0, .03, .03, .024, 'mat_pal_matte', 'black', r=.003); p.box(-.0318, .02, .05, .002, .03, .012, 'mat_pal_plastic', 'red', r=0)
@prop('tripod')
def _(p):
    p.cyl(0, 0, .82, .03, .07, 'mat_pal_plastic', 'charcoal', seg=14); p.bar((0, 0, .5), (0, 0, 1.22), .013, 'mat_pal_metal', 'gunmetal'); p.box(0, 0, 1.22, .06, .08, .03, 'mat_pal_plastic', 'charcoal', r=.006); p.bar((0, .02, 1.23), (.04, .24, 1.14), .008, 'mat_pal_matte', 'black')
    for a in (90, 210, 330): c, s = cos(rad(a)), sin(rad(a)); p.bar((c * .025, s * .025, .86), (c * .24, s * .24, .40), .014, 'mat_pal_metal', 'gunmetal'); p.bar((c * .23, s * .23, .42), (c * .43, s * .43, .02), .010, 'mat_pal_metal', 'steel'); p.ball(c * .435, s * .435, .014, .018, 'mat_pal_matte', 'black', seg=8, rings=6); p.bar((0, 0, .55), (c * .185, s * .185, .52), .006, 'mat_pal_metal', 'gunmetal')
def phone(p, reg='phone', col='charcoal'):
    p.box(0, 0, 0, .076, .16, .009, 'mat_pal_gloss', col, r=.0042, seg=2); p.box(0, 0, .0072, .072, .156, .002, 'mat_pal_gloss', 'black', r=.0008, seg=1)
    with p.part('screen_1', (0, 0, .0095)): p.quad(0, 0, .0096, .067, .146, reg, 'emi_screen', face='z')
    p.box(.018, .05, -.0018, .026, .04, .003, 'mat_pal_gloss', 'black', r=.001); [p.cyl(.018, y, -.0026, .008, .002, 'mat_pal_gloss', 'navy', seg=12, bev=0) for y in (.041, .06)]
@prop('smartphone')
def _(p):
    phone(p, col='red')
def laptop(p, reg, col='gunmetal'):
    p.box(0, 0, 0, .35, .24, .017, 'mat_pal_metal', col, r=.006); p.quad(0, .025, .0174, .30, .115, 'keys_dark', face='z'); p.box(0, -.08, .0165, .10, .06, .001, 'mat_pal_plastic', 'charcoal', r=0)
    with p.part('lid', (0, .118, .016)):
        with p.at(0, .118, .016, rx=-17): p.box(0, 0, 0, .35, .008, .235, 'mat_pal_metal', col, r=.0035); p.box(0, -.0038, .006, .342, .002, .224, 'mat_pal_gloss', 'black', r=0)
    with p.part('screen_1', (0, .118, .016)):
        with p.at(0, .118, .016, rx=-17): p.quad(0, -.0052, .119, .322, .201, reg, 'emi_screen')
@prop('laptop')
def _(p):
    laptop(p, 'laptop')
    with p.at(0, .118, .016, rx=-17): p.quad(.06, .0045, .1, .1, .075, 'danny_sticker', face='y')
@prop('laptop_store')
def _(p): laptop(p, 'tv_sale', 'steel')
@prop('webcam')
def _(p):
    p.box(0, 0, .03, .09, .03, .03, 'mat_pal_gloss', 'charcoal', r=.013, seg=3)
    with p.at(0, -.012, .045): lens(p, .0125, 14, red=False)
    with p.part('emi_rec', (.03, -.0155, .045)): p.cyl(.032, -.0145, .045, .003, .0015, 'emi_red', seg=8, axis='y', bev=0)
    p.box(0, .004, .012, .05, .03, .02, 'mat_pal_plastic', 'charcoal', r=.004); p.box(0, .02, 0, .05, .06, .014, 'mat_pal_matte', 'charcoal', r=.004)
@prop('ring_light')
def _(p):
    p.torus(0, 0, 1.55, .19, .022, 'mat_pal_plastic', 'white', 32, 8, axis='y')
    with p.part('emi_ring', (0, 0, 1.55)): p.torus(0, -.012, 1.55, .19, .017, 'emi_white', None, 32, 8, axis='y')
    p.bar((0, .01, .72), (0, .01, 1.36), .010, 'mat_pal_metal', 'gunmetal'); p.bar((0, .01, .3), (0, .01, .74), .014, 'mat_pal_metal', 'charcoal'); p.cyl(0, .01, .70, .022, .06, 'mat_pal_plastic', 'black', seg=12); p.box(0, -.015, 1.50, .05, .01, .1, 'mat_pal_matte', 'black', r=.004); p.bar((0, .01, 1.36), (0, .0, 1.5), .006, 'mat_pal_metal', 'steel')
    for a in (90, 210, 330): p.bar((0, .01, .46), (.30 * cos(rad(a)), .01 + .30 * sin(rad(a)), .012), .009, 'mat_pal_metal', 'charcoal'); p.ball(.30 * cos(rad(a)), .01 + .30 * sin(rad(a)), .012, .013, 'mat_pal_matte', 'black', seg=8, rings=6)
@prop('table_tech')
def _(p):
    p.box(0, 0, .84, 1.8, .8, .06, 'mat_wood_light', r=.02, seg=3); [p.box(sx * .8, 0, 0, .08, .7, .84, 'mat_pal_plastic', 'white', r=.02) for sx in (-1, 1)]; p.box(0, 0, .3, 1.52, .5, .03, 'mat_pal_plastic', 'white', r=.008)
    for i in range(4):
        x = -.62 + i * .41
        with p.at(x, -.2, .90): p.box(0, 0, 0, .07, .07, .02, 'mat_pal_plastic', 'charcoal', r=.006); p.bar((0, .01, .02), (0, .01, .07), .006, 'mat_pal_metal', 'steel')
        with p.at(x, -.2, .955, rx=62): p.box(0, 0, 0, .076, .16, .009, 'mat_pal_gloss', ['red', 'sky', 'charcoal', 'gold'][i], r=.004); p.box(0, 0, .007, .072, .155, .0025, 'mat_pal_gloss', 'black', r=.0008, seg=1)
        with p.part('emi_screens'):
            with p.at(x, -.2, .955, rx=62): p.quad(0, 0, .0101, .066, .145, 'phone', 'emi_screen', face='z')
        p.quad(x + .09, -.402 + .0, .875, .04, .05, 'pricetag'); p.tube(cr([(x, -.16, .96), (x + .04, -.05, .905), (x, .02, .905)], 4), .003, 'mat_pal_matte', 'white', 5)
    for i, c in enumerate(('red', 'white', 'black')):
        x = -.5 + i * .5
        with p.at(x, .2, .90): p.cyl(0, 0, 0, .06, .012, 'mat_pal_plastic', 'charcoal', seg=16); p.bar((0, 0, .01), (0, 0, .24), .008, 'mat_pal_metal', 'steel'); p.torus(0, 0, .15, .085, .010, 'mat_pal_plastic', c, 20, 7, axis='y', a0=0, a1=180); [p.cyl(sx * .088 - .018 * (sx > 0), 0, .135, .036, .03, 'mat_pal_plastic', c, seg=14, axis='x') if 0 else p.ball(sx * .08, 0, .14, .036, 'mat_leather_black' if c == 'black' else 'mat_pal_matte', c if c != 'black' else None, sc=(.55, 1, 1.15), seg=12, rings=7) for sx in (-1, 1)]
    r = random.Random(3); [p.box(-.6 + i * .22, r.uniform(-.05, .05), .33, .18, .3, r.uniform(.08, .2), 'mat_pal_plastic', r.choice(['white', 'navy', 'orange', 'charcoal', 'sky']), r=.004, seg=1) for i in range(6)]
@prop('shelf_tech')
def _(p):
    W, H, D = 1.6, 1.95, .42; r = random.Random(4); p.box(0, 0, 0, W, D, .1, 'mat_pal_plastic', 'charcoal', r=.006); p.box(0, D / 2 - .015, .1, W, .02, H - .1, 'mat_pal_plastic', 'navy', r=.004); [p.box(sx * (W / 2 - .012), 0, 0, .03, D, H, 'mat_pal_plastic', 'charcoal', r=.008) for sx in (-1, 1)]; p.box(0, -.01, H, W, D - .02, .06, 'mat_pal_plastic', 'yellow', r=.01)
    for k, z in enumerate((.1, .55, 1.0, 1.45)):
        if k: p.box(0, 0, z - .025, W - .05, D - .03, .025, 'mat_pal_plastic', 'gunmetal', r=.004); p.box(0, -D / 2 + .012, z - .03, W - .05, .008, .035, 'mat_pal_plastic', 'yellow', r=.002)
        x = -W / 2 + .06
        while x < W / 2 - .15:
            t = r.randint(0, 3); w = [.3, .16, .2, .24][t]
            if x + w > W / 2 - .04: break
            c = x + w / 2
            if t == 0: p.box(c, 0, z, w, .22, .2, 'mat_pal_plastic', 'charcoal', r=.012); [p.cyl(c + s * .075, -.11, z + .1, .062, .012, 'mat_pal_matte', 'black', seg=16, axis='y') for s in (-1, 1)]; [p.cyl(c + s * .075, -.12, z + .1, .025, .008, 'mat_pal_metal', 'steel', seg=12, axis='y') for s in (-1, 1)]
            elif t == 1: h = r.uniform(.16, .3); q = r.choice(['orange', 'white', 'sky', 'magenta', 'teal']); p.box(c, 0, z, w, .2, h, 'mat_pal_plastic', q, r=.003, seg=1); p.box(c, -.101, z + h * .3, w * .7, .003, h * .4, 'mat_pal_plastic', 'charcoal', r=.001, seg=1); p.box(c, -.102, z + h * .75, w * .7, .003, h * .1, 'mat_pal_plastic', 'yellow', r=0)
            elif t == 2: p.lathe(c, 0, z, [(0, 0), (.07, 0), (.075, .01), (.075, .2), (.06, .22), (0, .222)], 'mat_fabric_grey', seg=16); p.torus(c, 0, z + .21, .062, .006, 'mat_pal_gloss', 'teal', 16, 6)
            else: [p.box(c, 0, z + i * .085, w, .26, .08, 'mat_pal_plastic', ['white', 'navy', 'red'][(i + k) % 3], r=.003, seg=1) for i in range(r.randint(2, 4))]
            x += w + .03
@prop('tv_box')
def _(p):
    p.box(0, 0, 0, 1.2, .18, .75, 'mat_carton', r=.004); p.quad(0, -.0905, .38, 1.0, .583, 'sale_70') if 0 else p.box(0, -.0905, .16, .95, .002, .5, 'mat_pal_matte', 'navy', r=0); p.quad(0, -.0925, .52, .8, .15, 'sign_volt'); p.box(0, 0, .748, 1.2, .06, .004, 'mat_pal_gloss', 'sand', r=0)
@prop('speaker_tower')
def _(p):
    p.box(0, 0, .02, .24, .3, 1.0, 'mat_wood_dark', r=.012); p.box(0, -.151, .04, .21, .008, .96, 'mat_pal_matte', 'black', r=.004); [(p.cyl(0, -.155, z, r, .012, 'mat_pal_matte', 'charcoal', seg=24, axis='y'), p.torus(0, -.166, z, r * .92, .007, 'mat_pal_matte', 'black', 24, 6, axis='y'), p.ball(0, -.158, z, r * .4, 'mat_pal_metal', 'steel', sc=(1, .4, 1), seg=14, rings=7)) for z, r in ((.26, .085), (.50, .085), (.76, .05))]; p.box(0, 0, 0, .27, .33, .025, 'mat_pal_matte', 'black', r=.004)
@prop('power_strip')
def _(p):
    p.box(0, 0, 0, .3, .055, .035, 'mat_pal_plastic', 'white', r=.008); [p.cyl(-.1 + i * .05, 0, .034, .016, .002, 'mat_pal_matte', 'charcoal', seg=12, bev=0) for i in range(5)]; p.tube(cr([(.15, 0, .015), (.25, .06, .008), (.3, .2, .008), (.18, .28, .008), (.32, .36, .008)], 5), .005, 'mat_pal_matte', 'white', 6)
@prop('remote')
def _(p): p.box(0, 0, 0, .045, .17, .018, 'mat_pal_plastic', 'charcoal', r=.006); [p.box(-.013 + (i % 3) * .013, -.05 + (i // 3) * .018, .0175, .009, .01, .003, 'mat_pal_matte', 'lightgrey', r=.001, seg=1) for i in range(15)]; p.cyl(0, .062, .0175, .006, .003, 'mat_pal_gloss', 'red', seg=10, bev=0)
