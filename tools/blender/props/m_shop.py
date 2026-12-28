"""Clothing store and generic shop furniture."""
from lib import *
FAB = ['red', 'navy', 'cream', 'mustard', 'teal', 'pink', 'black', 'green', 'white', 'lilac', 'orange', 'grey']
def garment(p, x, y, z, mat, w=.42, l=.72, th=.07, seed=0, dress=False, rz=0, sleeve=True):
    """hanging garment, z = top of the hanger; plane is local x"""
    r = random.Random(seed * 7 + 1); ph = r.random() * 6; n = 14
    def f(u, v):
        a = 2 * pi * u; t = 1 - v; hw = w / 2 * (.30 + .70 * min(1, t * 6) ** .6) if t < .17 else w / 2 * (1 - .13 * sin(min(1, (t - .17) / .5) * pi) + (.55 if dress else .08) * max(0, t - .4) ** 1.3)
        d = th / 2 * (.5 + .5 * min(1, t * 5)) * (1 + .3 * t); wob = (.35 + .65 * t) * .016 * sin(5 * a + ph) * min(1, t * 3); return ((hw + wob) * cos(a), (d + wob * 1.6) * sin(a), -.05 - t * l + (.012 * sin(3 * a + ph) if v == 0 else 0))
    with p.at(x, y, z, rz=rz):
        p.grid(f, n, 7, mat, metres=(w * 2.2, l), closed_u=True)
        if sleeve and not dress:
            for sx in (-1, 1): p.tube([(sx * w * .40, 0, -.115), (sx * (w * .5 + .035), .0, -.24), (sx * (w * .5 + .045), -.012, -.46)], [.052, .05, .042], mat, seg=7, sx=.6)
        p.tube([(-w * .42, 0, -.085), (-.04, 0, -.03), (0, 0, -.018), (.04, 0, -.03), (w * .42, 0, -.085)], .006, 'mat_wood_mid', seg=5); p.torus(0, 0, .012, .016, .0025, 'mat_pal_metal', 'steel', seg=8, sub=5, axis='y', a0=-90, a1=180)
def mats_cloth(r, i=None): return r.choice([f'mat_fabric_{c}' for c in FAB] + ['mat_denim', 'mat_plaid', 'mat_knit_orange', 'mat_knit_cream', 'mat_knit_blue', 'mat_knit_green'])
def folded(p, x, y, z, w, d, n, r, mats=None, h=.035):
    for i in range(n):
        m = mats[i % len(mats)] if mats else mats_cloth(r); j = r.uniform(-.008, .008); hh = h * r.uniform(.85, 1.15)
        with p.at(x + j, y + r.uniform(-.008, .008), z, rz=r.uniform(-2.5, 2.5)):
            p.box(0, 0, 0, w, d, hh * .97, m, r=hh * .42, seg=2); p.tube([(-w * .47, -d / 2 + .004, hh * .5), (w * .47, -d / 2 + .004, hh * .5)], hh * .28, m, seg=6)
        z += hh * .93
    return z
def tag(p, x, y, z, rz=0):
    with p.at(x, y, z, rz=rz): p.quad(0, 0, 0, .05, .075, 'pricetag', 'mat_print_paper'); p.quad(0, .001, 0, .05, .075, 'pricetag', 'mat_print_paper', face='y')
@prop('rack_rail')
def _(p):
    for sx in (-1, 1):
        p.tube(cr([(sx * .72, -.24, .06), (sx * .72, -.22, .1), (sx * .72, 0, .14), (sx * .72, .22, .1), (sx * .72, .24, .06)], 4), .016, 'mat_pal_metal', 'steel'); p.bar((sx * .72, 0, .13), (sx * .72, 0, 1.52), .016, 'mat_pal_metal', 'steel')
        for sy in (-.24, .24): p.lathe(sx * .72 + 0, sy, 0, [(0, 0), (.03, 0), (.034, .012), (.034, .045), (.03, .057), (0, .057)], 'mat_pal_matte', 'charcoal', 12)
        p.ball(sx * .72, 0, 1.53, .026, 'mat_pal_plastic', 'red')
    p.bar((-.76, 0, 1.5), (.76, 0, 1.5), .015, 'mat_pal_metal', 'steel'); p.bar((-.72, 0, .32), (.72, 0, .32), .012, 'mat_pal_metal', 'steel')
    r = random.Random(4); x = -.62; i = 0
    while x < .64: garment(p, x, 0, 1.485, mats_cloth(r), w=r.uniform(.40, .48), l=r.uniform(.62, .85), seed=i, rz=90 + r.uniform(-9, 9), dress=i % 5 == 3); x += r.uniform(.075, .12); i += 1
    tag(p, .3, -.27, 1.1)
@prop('rack_round')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.30, 0), (.31, .012), (.29, .03), (.05, .05), (.03, .08), (.028, 1.36), (0, 1.36)], 'mat_pal_metal', 'steel', 24); p.torus(0, 0, 1.32, .42, .015, 'mat_pal_metal', 'steel', 32, 8)
    for a in range(4): p.bar((0, 0, 1.32), (.42 * cos(a * pi / 2), .42 * sin(a * pi / 2), 1.32), .012, 'mat_pal_metal', 'steel')
    r = random.Random(9); n = 17; base = ['mat_fabric_mustard', 'mat_fabric_red', 'mat_knit_cream', 'mat_fabric_teal']
    for i in range(n): a = 360 * i / n; garment(p, .42 * cos(rad(a)), .42 * sin(rad(a)), 1.305, base[i * 4 // n], w=.42, l=.66, seed=i, rz=a + r.uniform(-8, 8))
    with p.at(0, 0, 1.36): p.bar((0, 0, 0), (0, 0, .16), .008, 'mat_pal_metal', 'steel'); p.box(0, 0, .15, .36, .02, .21, 'mat_pal_plastic', 'white', r=.006); p.quad(0, -.0115, .255, .345, .198, 'sale_70'); p.quad(0, .0115, .255, .345, .198, 'sale_70', face='y')
@prop('table_clothes')
def _(p):
    p.box(0, 0, .74, 1.5, .85, .05, 'mat_wood_light', r=.012); p.box(0, 0, .22, 1.36, .72, .03, 'mat_wood_light', r=.008); p.box(0, 0, .69, 1.36, .72, .05, 'mat_wood_painted', r=.006)
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * .66, sy * .34, 0, .06, .06, .74, 'mat_wood_light', r=.008)
    r = random.Random(3)
    for i in range(4):
        for j in range(2):
            if (i, j) == (2, 0): continue
            c = r.choice(FAB); folded(p, -.55 + i * .365, -.21 + j * .41, .79, .29, .34, r.randint(3, 7), r, [f'mat_fabric_{c}', f'mat_fabric_{r.choice(FAB)}'] if i % 2 else None)
    with p.at(.18, -.2, .79, rz=17): p.box(0, 0, 0, .3, .36, .03, 'mat_fabric_red', r=.012); p.tube(cr([(.1, .1, .02), (.22, .05, .028), (.24, -.12, .02), (.16, -.2, .02)], 5), .03, 'mat_fabric_red', seg=6, sx=.5)
    for i in range(5): folded(p, -.52 + i * .26, 0, .25, .23, .32, r.randint(3, 6), r)
    with p.at(.05, .02, .79): p.bar((0, 0, 0), (0, 0, .3), .006, 'mat_pal_metal', 'steel'); p.cyl(0, 0, 0, .05, .01, 'mat_pal_metal', 'steel'); p.box(0, 0, .28, .30, .014, .18, 'mat_pal_plastic', 'white', r=.004); p.quad(0, -.008, .37, .285, .166, 'sale_all'); p.quad(0, .008, .37, .285, .166, 'sale_all', face='y')
@prop('shelf_clothes')
def _(p):
    W, H, D = 1.8, 2.15, .42; p.box(0, D / 2 - .012, .05, W - .02, .02, H - .06, 'mat_wood_painted', r=.002)
    for x in (-W / 2 + .02, 0, W / 2 - .02): p.box(x, 0, 0, .035, D, H, 'mat_wood_light', r=.006)
    r = random.Random(8)
    for k in range(6):
        z = .08 + k * .4; p.box(0, 0, z, W, D - .01, .03, 'mat_wood_light', r=.006)
        if k < 5:
            for s in (-1, 1):
                x0 = s * W / 4
                if k == 4: [folded(p, x0 - .26 + i * .26, -.02, z + .03, .22, .3, 2 + (i + k) % 3, r) for i in range(3)]
                elif (k + s) % 4 == 0: [p.box(x0 - .2 + i * .24, 0, z + .03, .2, .3, .12, 'mat_carton', r=.006) for i in range(2)]; [p.box(x0 - .2 + i * .24, 0, z + .15, .205, .305, .035, 'mat_pal_matte', ['red', 'cream'][i], r=.004) for i in range(2)]
                else: [folded(p, x0 - .27 + i * .27, -.02, z + .03, .235, .32, r.randint(3, 8), r, None if r.random() < .4 else [f'mat_fabric_{r.choice(FAB)}'] * 2) for i in range(3)]
    p.box(0, -.01, H - .02, W + .04, D + .03, .05, 'mat_wood_light', r=.012)
@prop('shoe_shelf')
def _(p):
    r = random.Random(5)
    for x in (-.6, .6): p.box(x, 0, 0, .03, .34, 1.25, 'mat_wood_painted', r=.006)
    def shoe(x, y, z, c, s, heel=False):
        with p.at(x, y, z, rx=-14 if not heel else -14):
            p.prism(0, 0, 0, [(-.13, 0), (-.13, .02), (.12, .02), (.13, .008), (.1, 0)] , .075, 'mat_pal_matte', 'white', r=0, axis='x'); pts = [(-.125, .02), (-.13, .055), (-.09, .075), (-.02, .075), (.02, .12), (.09, .13), (.118, .10), (.12, .02)]; p.prism(0, 0, 0, pts, .07, 'mat_pal_matte' if s % 2 else 'mat_pal_gloss', c, r=.014, seg=1, axis='x'); p.box(0, -.03, .082, .034, .05, .012, 'mat_pal_matte', 'white', r=0)
    for k in range(4):
        with p.at(0, 0, .12 + k * .3, rx=14): p.box(0, 0, 0, 1.18, .33, .02, 'mat_wood_light', r=.004); p.box(0, -.16, .015, 1.18, .012, .025, 'mat_pal_metal', 'steel', r=.003)
        for i in range(5):
            c = ['red', 'black', 'white', 'tan', 'navy', 'mustard', 'pink', 'burgundy'][(i * 3 + k) % 8]
            for q in (-.045, .045): shoe(-.47 + i * .235 + q, .0, .148 + k * .3, c, i + k)
    p.box(0, .15, .02, 1.17, .015, 1.22, 'mat_wood_painted', r=.002)
@prop('folded_stack')
def _(p): folded(p, 0, 0, 0, .3, .34, 6, random.Random(12))
@prop('clothes_heap')
def _(p):
    r = random.Random(2); cs = ['mat_fabric_red', 'mat_denim', 'mat_fabric_mustard', 'mat_plaid', 'mat_fabric_teal', 'mat_knit_cream', 'mat_fabric_lilac', 'mat_fabric_black', 'mat_fabric_pink']
    for i in range(9):
        a = i * 2.4; q = .05 + .27 * ((9 - i) / 9) ** 1; ph = r.random() * 6; R = r.uniform(.2, .27); top = .05 + .028 * i; k = r.choice((3, 4, 5))
        def f(u, v, R=R, ph=ph, top=top, k=k):
            t = 2 * pi * u; rr = R * (.08 + .92 * v) * (1 + .20 * v * sin(k * t + ph) + .1 * v * sin(2 * t - ph)); fold = (.022 * sin(5 * t + ph + v * 4) + .015 * sin(9 * t - ph)) * sin(pi * min(1, v * 1.1)); return (rr * cos(t), rr * .8 * sin(t), max(.003, top * (1 - v ** 2.6) + fold + .008))
        with p.at(q * cos(a), q * sin(a), 0, rz=r.random() * 360): p.grid(f, 26, 7, cs[i], metres=(1.2, .3), closed_u=True, flip=True)
@prop('counter_shop')
def _(p):
    W = 2.1; p.box(0, .04, 0, W - .06, .56, .09, 'mat_pal_matte', 'charcoal', r=.004); p.box(0, .0, .09, W, .62, .84, 'mat_wood_painted', r=.02); p.box(0, 0, .93, W + .06, .7, .05, 'mat_wood_mid', r=.016, seg=3)
    for i in range(5): p.box(-.82 + i * .41, -.312, .16, .36, .02, .7, 'mat_wood_light', r=.008)
    p.box(0, -.325, .84, W, .02, .035, 'mat_pal_metal', 'brass', r=.005); p.box(0, -.325, .1, W, .02, .035, 'mat_pal_metal', 'brass', r=.005)
    p.box(-.75, .08, .98, .26, .2, .015, 'mat_pal_plastic', 'charcoal', r=.004); [p.box(-.8 + i * .05, .08, .99 + i * .001, .16, .22, .003, 'mat_pal_matte', 'white', r=.001) for i in range(3)]
    p.cyl(-.45, .12, .98, .04, .1, 'mat_pal_plastic', 'red', seg=14); [p.bar((-.45 + .02 * cos(i * 2), .12 + .02 * sin(i * 2), 1.0), (-.45 + .04 * cos(i * 2), .12 + .04 * sin(i * 2), 1.17), .004, 'mat_pal_plastic', ['blue', 'yellow', 'black'][i], seg=6) for i in range(3)]
@prop('register')
def _(p):
    p.box(0, 0, 0, .42, .44, .11, 'mat_pal_plastic', 'charcoal', r=.012); p.box(0, -.222, .025, .36, .012, .065, 'mat_pal_plastic', 'gunmetal', r=.004); p.cyl(0, -.228, .058, .012, .008, 'mat_pal_metal', 'steel', seg=12, axis='y')
    p.prism(0, 0, .11, [(-.19, 0), (-.19, .05), (.05, .15), (.19, .15), (.19, 0)], .38, 'mat_pal_plastic', 'sand', r=.014, axis='x')
    with p.at(0, -.075, .2155, rx=22.6): p.quad(0, -.0, .001, .3, .2, 'register_keys', face='z')
    p.box(-.12, .1, .26, .09, .1, .05, 'mat_pal_plastic', 'charcoal', r=.008); p.box(-.12, .09, .3, .06, .002, .09, 'mat_pal_matte', 'white', r=.0005)
    p.bar((.1, .11, .25), (.1, .11, .36), .014, 'mat_pal_plastic', 'charcoal'); 
    with p.at(.1, .1, .35, rx=-8): p.box(0, 0, 0, .2, .05, .085, 'mat_pal_plastic', 'charcoal', r=.01); p.quad(0, -.0255, .043, .175, .06, 'register', 'emi_prints')
def pedestal(p, n):
    p.box(0, 0, 0, .96, .8, .07, 'mat_wood_dark', r=.012); p.box(0, 0, .07, .88, .72, .22, 'mat_wood_painted', r=.01); p.box(0, 0, .285, .96, .8, .055, 'mat_wood_dark', r=.018, seg=3); p.box(0, 0, .335, .86, .70, .015, 'mat_velvet_seat', r=.006)
    p.box(0, -.366, .095, .19, .018, .165, 'mat_pal_metal', 'brass', r=.006); p.quad(0, -.3758, .178, .145, .145, f'num_{n}'); p.screws([(sx * .085, -.375, z) for sx in (-1, 1) for z in (.104, .25)], .005, col='gold')
    for sx in (-1, 1): p.box(sx * .28, -.363, .12, .24, .01, .11, 'mat_wood_light', r=.005)
for i in range(1, 9): prop(f'pedestal_{i}')(lambda p, i=i: pedestal(p, i))
@prop('plinth_pose')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.44, 0), (.45, .01), (.45, .05), (.43, .06), (.43, .13), (.45, .14), (.45, .165), (.435, .18), (0, .18)], 'mat_wood_painted', seg=36); p.lathe(0, 0, .18, [(0, 0), (.40, 0), (.4, .008), (.39, .012), (0, .012)], 'mat_velvet_seat', seg=36); p.torus(0, 0, .095, .432, .008, 'mat_pal_metal', 'brass', 36, 6)
@prop('mirror_stand')
def _(p):
    p.box(0, .072, .06, .62, .04, 1.72, 'mat_wood_mid', r=.014, seg=3); p.box(0, .062, .105, .542, .026, 1.632, 'mat_pal_metal', 'lightgrey', r=.004)
    with p.part('mirror', pivot=(0, .0482, .921)): p.quad(0, .0482, .921, .530, 1.620, None, 'mat_w2h_mirror')   # flat, upright, looks to the front: the game makes this part a live mirror
    for sx in (-1, 1): p.bar((sx * .33, -.16, .02), (sx * .33, .24, .02), .02, 'mat_wood_mid'); p.bar((sx * .33, .04, .02), (sx * .33, .072, 1.0), .018, 'mat_wood_mid'); p.ball(sx * .33, .072, 1.0, .03, 'mat_pal_metal', 'brass')
    p.extra['mirror'] = True
@prop('ottoman')
def _(p):
    p.lathe(0, 0, .1, [(0, 0), (.30, 0), (.33, .03), (.335, .16), (.33, .27), (.29, .315), (.15, .33), (0, .332)], 'mat_leather_teal', seg=28); p.ball(0, 0, .43, .018, 'mat_pal_metal', 'brass', sc=(1, 1, .5)); p.torus(0, 0, .13, .334, .008, 'mat_pal_metal', 'brass', 28, 6)
    for a in range(4): p.cyl(.24 * cos(a * pi / 2 + .78), .24 * sin(a * pi / 2 + .78), 0, .022, .11, 'mat_wood_dark', r2=.03, seg=12)
@prop('dress_form')
def _(p):
    p.meta([(0, 0, 1.36, .13, 1.45, .85, 1), (0, 0, 1.22, .13, 1.15, .9, 1), (0, .0, 1.08, .11, 1.0, .85, 1), (0, .01, .95, .15, 1.1, .95, .9), (-.05, -.05, 1.26, .08), (.05, -.05, 1.26, .08)], 'mat_fabric_cream', res=.035, tris=900); p.cyl(0, 0, 1.44, .05, .06, 'mat_fabric_cream', seg=16); p.ball(0, 0, 1.52, .035, 'mat_wood_dark')
    p.bar((0, 0, .08), (0, 0, .92), .016, 'mat_wood_dark'); [p.tube(cr([(0, 0, .16), (.12 * cos(a), .12 * sin(a), .12), (.24 * cos(a), .24 * sin(a), .02)], 4), .014, 'mat_wood_dark') for a in (0.5, 2.6, 4.7)]
    p.tube(cr([(-.1, -.115, 1.33), (-.03, -.135, 1.2), (-.04, -.13, 1.02), (.03, -.13, .95)], 4), .004, 'mat_pal_matte', 'yellow', seg=5)
@prop('shopping_bag')
def _(p):
    p.box(0, 0, 0, .3, .13, .36, 'mat_pal_matte', 'burgundy', r=.004, taper=(1.03, .9)); p.quad(0, -.068, .17, .24, .06, 'sign_bellamys')
    for sy in (-.045, .045): p.tube(cr([(-.07, sy, .355), (-.06, sy, .44), (0, sy, .475), (.06, sy, .44), (.07, sy, .355)], 4), .004, 'mat_pal_matte', 'cream', seg=6)
def sale_stand(p, reg):
    p.lathe(0, 0, 0, [(0, 0), (.17, 0), (.175, .01), (.16, .022), (.02, .03), (.012, .05), (.012, 1.1), (0, 1.1)], 'mat_pal_metal', 'steel', 20); p.box(0, 0, 1.08, .62, .03, .37, 'mat_pal_plastic', 'white', r=.01); p.quad(0, -.0165, 1.265, .59, .344, reg); p.quad(0, .0165, 1.265, .59, .344, reg, face='y')
prop('sign_sale_a')(lambda p: sale_stand(p, 'sale_70')); prop('sign_sale_b')(lambda p: sale_stand(p, 'sale_close')); prop('sign_sale_c')(lambda p: sale_stand(p, 'sale_all'))
@prop('banner_last_day')
def _(p):
    p.bar((-1.0, 0, 1.32), (1.0, 0, 1.32), .018, 'mat_pal_metal', 'steel'); [p.bar((x, 0, 1.32), (x, 0, 2.0), .003, 'mat_pal_metal', 'steel', seg=5) for x in (-.9, .9)]
    for f, k in ((1, 0), (-1, .008)): p.grid(lambda u, v: ((u - .5) * 1.92 * f, .012 * sin(u * 9) * (1 - v) + k, .08 + 1.24 * v), 16, 6, 'mat_prints', region='sale_last')
    p.bar((-.98, .004, .08), (.98, .004, .08), .014, 'mat_pal_metal', 'steel')
def wall_sign(p, reg, w, h, col): p.box(0, 0, 0, w, .06, h, 'mat_pal_plastic', col, r=.016, seg=3); p.quad(0, -.0305, h / 2, w - .05, h - .05, reg, 'mat_prints_gloss')
prop('sign_bellamys', wall=True)(lambda p: wall_sign(p, 'sign_bellamys', 2.2, .57, 'burgundy')); prop('sign_toys', wall=True)(lambda p: wall_sign(p, 'sign_toys', 2.6, .51, 'yellow')); prop('sign_volt', wall=True)(lambda p: wall_sign(p, 'sign_volt', 2.6, .51, 'yellow'))
