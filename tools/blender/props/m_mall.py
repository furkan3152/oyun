"""Concourse, coffee corner, photo booth, info desk, rides, machines."""
from lib import *
from m_toys import peeky, lens
from m_tech import screen
@prop('espresso_machine')
def _(p):
    p.box(0, .02, .05, .72, .46, .10, 'mat_pal_metal', 'steel', r=.012); p.box(0, .12, .15, .72, .26, .26, 'mat_pal_gloss', 'red', r=.03, seg=3); p.box(0, .02, .39, .74, .46, .05, 'mat_pal_metal', 'steel', r=.012); p.box(0, .0, .15, .70, .04, .24, 'mat_pal_metal', 'steel', r=.008); [p.cyl(x, y, 0, .025, .05, 'mat_pal_matte', 'black', seg=12) for x in (-.3, .3) for y in (-.14, .18)]
    for i in range(12): p.box(-.33 + i * .06, -.10, .148, .012, .2, .004, 'mat_pal_metal', 'gunmetal', r=0)
    for sx in (-.18, .18):
        p.cyl(sx, -.07, .27, .038, .06, 'mat_pal_metal', 'steel', seg=16); p.cyl(sx, -.07, .245, .034, .028, 'mat_pal_metal', 'steel', seg=16); p.bar((sx, -.10, .26), (sx, -.25, .25), .012, 'mat_wood_dark'); p.bar((sx, -.07, .245), (sx, -.075, .22), .008, 'mat_pal_metal', 'steel'); p.lathe(sx, -.09, .155, [(0, 0), (.025, 0), (.036, .03), (.038, .055), (.034, .055), (.03, .02), (0, .015)], 'mat_pal_gloss', 'white', 14)
    [p.tube(cr([(sx * .33, -.03, .3), (sx * .33, -.12, .28), (sx * .34, -.14, .17)], 4), .006, 'mat_pal_metal', 'steel', 7) for sx in (-1, 1)]; p.cyl(0, -.024, .31, .032, .012, 'mat_pal_gloss', 'white', seg=20, axis='y'); [p.cyl(-.30 + i * .05, -.02, .36, .010, .01, 'mat_pal_gloss', ['green', 'white', 'white'][i % 3], seg=10, axis='y') for i in range(13) if abs(i - 6) > 1]
    for i in range(6): p.lathe(-.25 + i * .10, .0 + .07 * (i % 2), .44, [(0, 0), (.025, 0), (.038, .03), (.04, .06), (.036, .06), (0, .05)], 'mat_pal_gloss', 'white' if i % 3 else 'teal', 14); 
    p.bar((-.36, -.2, .47), (.36, -.2, .47), .006, 'mat_pal_metal', 'brass'); p.quad(0, -.0215 + .001, .22, .09, .09, 'coffee_logo')
@prop('counter_coffee')
def _(p):
    W = 3.6; p.box(0, .04, 0, W - .08, .66, .1, 'mat_pal_matte', 'charcoal', r=.005); p.box(0, 0, .1, W, .72, .82, 'mat_pal_plastic', 'darkteal', r=.02); p.box(0, 0, .92, W + .08, .82, .05, 'mat_wood_mid', r=.016, seg=3)
    for i in range(18): p.box(-W / 2 + .1 + i * .2, -.365, .14, .17, .018, .72, 'mat_wood_light', r=.007)
    p.box(1.0, 0, .97, 1.25, .62, .04, 'mat_pal_metal', 'steel', r=.008)   # pastry case
    for z in (1.01, 1.2): p.box(1.0, .02, z, 1.18, .5, .012, 'mat_pal_plastic', 'white', r=.003); 
    p.box(1.0, 0, 1.42, 1.25, .5, .03, 'mat_pal_metal', 'steel', r=.008); [p.box(1.0 + sx * .61, .02, 1.0, .015, .52, .43, 'mat_pane', r=0) for sx in (-1, 1)]; p.box(1.0, -.27, 1.01, 1.2, .008, .42, 'mat_pane', r=0)
    with p.part('emi_case'): p.box(1.0, -.2, 1.405, 1.1, .02, .012, 'emi_warm', r=0)
    for i in range(6): x = .5 + i * .2; p.lathe(x, -.05, 1.022, [(0, 0), (.03, 0), (.042, .035), (.05, .04), (.045, .06), (.02, .075), (0, .077)], 'mat_pal_matte', ['bread', 'brown', 'peach'][i % 3], 12); p.torus(x, -.02, 1.23, .035, .018, 'mat_pal_gloss', ['pink', 'brown', 'cream', 'sky'][i % 4], 14, 7)
    p.box(-1.55, .1, .97, .22, .2, .26, 'mat_pal_plastic', 'charcoal', r=.02); [p.lathe(-1.12, -.15 + i * .1, .97, [(0, 0), (.03, 0), (.042, .1), (.038, .1), (0, .02)], 'mat_pal_matte', 'white', 12) for i in range(3)]; p.quad(-1.55, -.001, 1.11, .12, .12, 'coffee_logo')
    p.lathe(-.2, -.22, .97, [(0, 0), (.05, 0), (.055, .01), (.055, .13), (.05, .14), (0, .14)], 'mat_plastic_clear', seg=14); [p.cyl(-.2 + .02 * cos(i), -.22 + .02 * sin(i), .98 + i * .008, .012, .003, 'mat_pal_metal', 'copper' if i % 2 else 'steel', seg=8, bev=0) for i in range(6)]
@prop('menu_board_coffee', wall=True)
def _(p):
    p.box(0, 0, 0, 1.6, .06, 1.22, 'mat_wood_mid', r=.014)
    with p.part('emi_panel'): p.quad(0, -.0315, .61, 1.5, 1.12, 'menu_coffee', 'emi_prints')
@prop('cafe_table')
def _(p): p.lathe(0, 0, .70, [(0, 0), (.33, 0), (.35, .012), (.35, .028), (.34, .035), (0, .035)], 'mat_marble', seg=32); p.torus(0, 0, .717, .35, .007, 'mat_pal_metal', 'brass', 32, 6); p.lathe(0, 0, 0, [(0, 0), (.22, 0), (.225, .012), (.1, .035), (.035, .07), (.028, .3), (.028, .62), (.06, .69), (.16, .70), (0, .70)], 'mat_pal_metal', 'gunmetal', 24)
@prop('cafe_chair')
def _(p):
    p.lathe(0, 0, .44, [(0, 0), (.19, 0), (.205, .012), (.2, .03), (.1, .036), (0, .034)], 'mat_leather_teal', seg=24); p.torus(0, 0, .435, .195, .012, 'mat_wood_dark', None, 24, 7)
    for a in (45, 135, 225, 315): p.tube(cr([(.16 * cos(rad(a)), .16 * sin(rad(a)), .44), (.19 * cos(rad(a)), .19 * sin(rad(a)), .2), (.23 * cos(rad(a)), .23 * sin(rad(a)), 0)], 3), .014, 'mat_wood_dark', seg=8)
    p.torus(0, 0, .2, .178, .008, 'mat_wood_dark', None, 24, 6); p.tube(cr([(-.185, .08, .44), (-.2, .15, .65), (-.14, .20, .84), (0, .215, .89), (.14, .20, .84), (.2, .15, .65), (.185, .08, .44)], 5), .0135, 'mat_wood_dark', seg=8); p.tube(cr([(-.1, .16, .44), (-.11, .185, .62), (0, .2, .76), (.11, .185, .62), (.1, .16, .44)], 5), .010, 'mat_wood_dark', seg=8)
@prop('bench')
def _(p):
    for i in range(5): p.box(0, -.2 + i * .1, .42, 1.8, .085, .035, 'mat_wood_mid', r=.010)
    for i in range(3):
        with p.at(0, .27 + i * .025, .52 + i * .115, rx=-12): p.box(0, 0, 0, 1.8, .03, .095, 'mat_wood_mid', r=.010)
    for sx in (-.68, .68): p.tube([(sx, -.24, 0), (sx, -.24, .36), (sx, -.2, .405), (sx, .18, .405), (sx, .24, .44), (sx, .335, .84)], .022, 'mat_pal_metal', 'gunmetal', 8); p.tube([(sx, .2, 0), (sx, .2, .40)], .022, 'mat_pal_metal', 'gunmetal', 8); p.tube(cr([(sx, -.23, .40), (sx, -.26, .56), (sx, -.16, .64), (sx, .1, .64), (sx, .28, .62)], 4), .018, 'mat_pal_metal', 'gunmetal', 8); [p.cyl(sx, y, 0, .035, .012, 'mat_pal_matte', 'black', seg=10) for y in (-.24, .2)]
def leaf(p, a, tilt, L, w, col, z=0, x=0, y=0, bend=.6, n=6):
    """arched leaf blade starting at x,y,z heading to angle a (deg)"""
    with p.at(x, y, z, rz=a):
        def f(u, v, s=1): t = v; r = L * (t * cos(rad(tilt)) + .12 * t * t); h = L * (t * sin(rad(tilt)) - bend * t * t * .75); q = (u - .5) * 2; ww = w * (sin(pi * min(1, .12 + t * .88)) ** .7) * (1 if t < .999 else .02); return (r, q * ww, h + abs(q) * ww * .35)
        p.grid(f, 2, n, 'mat_pal_leaf', col)
def pot(p, r, h, mat, col=None, soil=True, sq=None):
    p.lathe(0, 0, 0, [(0, 0), (r * .72, 0), (r * .76, .015), (r * .96, h * .9), (r * 1.02, h * .92), (r * 1.02, h), (r * .92, h), (r * .88, h * .9), (0, h * .9)], mat, col, 26)
    if soil: p.ball(0, 0, h * .88, r * .86, 'mat_pal_matte', 'soil', sc=(1, 1, .12), seg=16, rings=6)
@prop('planter_palm')
def _(p):
    pot(p, .34, .5, 'mat_pal_gloss', 'white'); r = random.Random(3); top = Vector((.05, .02, 1.75)); tr = cr([(0, 0, .42), (.03, 0, .9), (.02, .02, 1.35), tuple(top)], 5); p.tube(tr, [.055 - .018 * i / len(tr) + (.006 if i % 2 else 0) for i in range(len(tr))], 'mat_pal_matte', 'brown', 9)
    for i in range(15):
        a = i * 137.5; L = r.uniform(.75, 1.05); t = [62, 40, 18][i % 3]; rib = [Vector(top) + Vector((cos(rad(a)) * L * (s * cos(rad(t)) + .15 * s * s), sin(rad(a)) * L * (s * cos(rad(t)) + .15 * s * s), L * (s * sin(rad(t)) - .85 * s * s))) for s in (k / 7 for k in range(8))]; p.tube(rib, [.010, .009, .008, .007, .006, .005, .004, .003], 'mat_pal_plastic', 'olive', 5)
        for k in range(1, 8):
            d = (rib[k] - rib[k - 1]).normalized(); s = d.cross(V(0, 0, 1)).normalized(); ln = .24 * sin(pi * (k + .6) / 8.6) + .05
            for q in (-1, 1): b = rib[k]; e = b + s * q * ln + d * ln * .7 + V(0, 0, -ln * .35); w = d * .022; m = (b + e) / 2 + V(0, 0, .012); vs = [b - w * .5, b + w * .5, m + w, e, m - w]; up = (vs[1] - vs[0]).cross(vs[2] - vs[0]).normalized() * .002; c = ['leaf', 'green', 'darkgreen'][(i + k) % 3]; p.add(vs + [v - up for v in vs], [[0, 1, 2, 4], [2, 3, 4], [9, 7, 6, 5], [9, 8, 7]], 'mat_pal_plastic', c)
@prop('planter_fern')
def _(p):
    pot(p, .24, .34, 'mat_pal_plastic', 'terracotta'); r = random.Random(5)
    for i in range(30): leaf(p, i * 137.5, r.uniform(30, 80), r.uniform(.35, .6), r.uniform(.035, .05), ['leaf', 'green', 'lime', 'darkgreen'][i % 4], z=.3, bend=r.uniform(.6, 1.1), n=5)
@prop('planter_snake')
def _(p):
    pot(p, .2, .36, 'mat_pal_gloss', 'teal'); r = random.Random(6)
    for i in range(12): a = i * 137.5; q = .015 * i ** .8; leaf(p, a, r.uniform(80, 88), r.uniform(.4, .75), .035, ['darkgreen', 'leaf'][i % 2], z=.31, x=q * cos(rad(a)), y=q * sin(rad(a)), bend=.05, n=4)
@prop('planter_box')
def _(p):
    p.box(0, 0, 0, 1.9, .55, .06, 'mat_pal_matte', 'charcoal', r=.004); p.box(0, 0, .06, 2.0, .62, .46, 'mat_pal_plastic', 'cream', r=.035, seg=3); p.box(0, 0, .44, 2.04, .66, .08, 'mat_wood_mid', r=.02, seg=3); p.box(0, 0, .505, 1.86, .48, .02, 'mat_pal_matte', 'soil', r=.004); r = random.Random(7)
    for i in range(64): x = r.uniform(-.85, .85); y = r.uniform(-.17, .17); leaf(p, r.random() * 360, r.uniform(45, 85), r.uniform(.25, .5), r.uniform(.03, .055), r.choice(['leaf', 'green', 'darkgreen', 'lime']), z=.5, x=x, y=y, bend=r.uniform(.4, 1), n=4)
    for i in range(18): x = r.uniform(-.85, .85); y = r.uniform(-.2, .2); z = r.uniform(.72, .9); p.bar((x, y, .5), (x, y, z), .004, 'mat_pal_matte', 'green', 4); [p.ball(x + .028 * cos(k * 1.256), y + .028 * sin(k * 1.256), z, .02, 'mat_pal_plastic', 'yellow', sc=(1, 1, .45), seg=6, rings=4) for k in range(5)]; p.cyl(x, y, z - .005, .012, .03, 'mat_pal_plastic', 'orange', seg=7)
@prop('trash_bin')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.22, 0), (.23, .02), (.25, .72), (.24, .74), (0, .74)], 'mat_pal_plastic', 'darkteal', 28, fn=lambda a, i: 1 + (.008 * (1 if sin(14 * a) > 0 else -1) if i in (2, 3) else 0)); p.lathe(0, 0, .72, [(.26, 0), (.27, .01), (.27, .05), (.25, .06), (.25, .26), (.2, .33), (.1, .36), (0, .365)], 'mat_pal_plastic', 'yellow', 28)
    p.box(0, -.235, .82, .26, .05, .14, 'mat_pal_matte', 'black', r=.02); p.torus(0, 0, .745, .262, .008, 'mat_pal_metal', 'steel', 28, 6)
@prop('wet_floor_sign')
def _(p):
    for s in (-1, 1):
        with p.at(0, s * .01, .62, rx=s * 14): p.box(0, 0, -.6, .30, .012, .6, 'mat_pal_plastic', 'yellow', r=.006, taper=(.8, 1)); p.quad(0, s * .0066, -.30, .235, .50, 'wetfloor', face='y' if s > 0 else '-y')
    p.box(0, 0, .605, .2, .03, .025, 'mat_pal_plastic', 'yellow', r=.008)
@prop('kiosk_cart')
def _(p):
    W, D = 1.9, 1.0; p.box(0, 0, .28, W, D, .1, 'mat_wood_mid', r=.012); p.box(0, 0, .38, W - .1, D - .1, .48, 'mat_pal_plastic', 'red', r=.02); p.box(0, 0, .86, W + .06, D + .06, .05, 'mat_wood_mid', r=.014)
    for sx in (-1, 1): [p.bar((sx * (W / 2 - .05), sy * (D / 2 - .05), .9), (sx * (W / 2 - .05), sy * (D / 2 - .05), 2.0), .022, 'mat_wood_light') for sy in (-1, 1)]
    for sx in (-.62, .62):
        for sy in (-1, 1): y = sy * (D / 2 + .035); p.torus(sx, y, .28, .25, .022, 'mat_pal_plastic', 'yellow', 26, 8, axis='y'); p.cyl(sx, y + .03, .28, .045, .06, 'mat_pal_metal', 'brass', seg=14, axis='y'); [p.bar((sx, y, .28), (sx + .25 * cos(k * pi / 4), y, .28 + .25 * sin(k * pi / 4)), .010, 'mat_pal_plastic', 'yellow', 6) for k in range(8)]
    n = 10
    for i in range(n): x = -W / 2 - .1 + (i + .5) * (W + .2) / n; c = 'red' if i % 2 else 'white'; p.grid(lambda u, v, x=x: (x + (u - .5) * (W + .2) / n, -(D / 2 + .15) + v * (D + .3), 2.0 + .28 * sin(pi * v) + .0), 1, 10, 'mat_pal_matte', c, smooth=True); p.grid(lambda u, v, x=x: (x + (u - .5) * (W + .2) / n, -(D / 2 + .15) + v * (D + .3), 1.99 + .28 * sin(pi * v)), 1, 10, 'mat_pal_matte', c, flip=True); [p.prism(x, sy * (D / 2 + .15), 1.86, [(-.105, .14), (.105, .14), (.105, .05), (.05, .008), (0, 0), (-.05, .008), (-.105, .05)], .008, 'mat_pal_matte', c, r=0) for sy in (-1, 1)]
    r = random.Random(4); it = [('sunglasses', 0)]
    p.box(0, .1, .91, 1.5, .5, .12, 'mat_wood_light', r=.008); [p.box(-.6 + i * .3, -.02, 1.03, .24, .24, .02, 'mat_drape_black', r=.004) for i in range(5)]
    for i in range(5):
        x = -.6 + i * .3
        for k in range(3): c = r.choice(['red', 'sky', 'yellow', 'magenta', 'teal']); y = -.09 + k * .07; [p.torus(x + s * .032, y, 1.075, .022, .005, 'mat_pal_gloss', c, 12, 6, axis='y') for s in (-1, 1)]; p.bar((x - .01, y, 1.08), (x + .01, y, 1.08), .003, 'mat_pal_gloss', c, 5)
    for i in range(9): c = r.choice(['red', 'navy', 'mustard', 'green', 'pink']); x = -.8 + i * .2; p.lathe(x, 0, 1.55, [(.085, 0), (.09, .01), (.085, .05), (.05, .09), (0, .1)], 'mat_fabric_' + (c if c in ('red', 'navy', 'mustard', 'green', 'pink') else 'red'), seg=12); p.ball(x, -.10, 1.553, .07, 'mat_fabric_' + c, sc=(1, .9, .1), seg=10, rings=4)
    p.bar((-.9, 0, 1.55), (.9, 0, 1.55), .012, 'mat_wood_light'); p.box(0, -D / 2 - .052, .5, 1.0, .02, .26, 'mat_pal_plastic', 'cream', r=.01); p.quad(0, -D / 2 - .063, .63, .4, .233, 'sale_all')
@prop('photo_booth_full', recenter=True)
def _(p):
    """enterable: 2.2 w x 1.75 d x 2.15 h, entrance on the front (-Y) right half with a curtain (own mesh), seat + camera panel inside"""
    W, D, H, T = 2.2, 1.7, 2.12, .07; R = ('mat_pal_plastic', 'red'); C = ('mat_pal_plastic', 'cream')
    p.box(0, 0, 0, W, D, .06, 'mat_pal_matte', 'charcoal', r=.004); p.box(0, D / 2 - T / 2, .06, W, T, H - .06, *R, r=.02); [p.box(sx * (W / 2 - T / 2), 0, .06, T, D, H - .06, *R, r=.02) for sx in (-1, 1)]; p.box(0, 0, H - .02, W + .06, D + .06, .09, *C, r=.03, seg=3)
    x0 = -.05   # solid machine part on the viewer's left (x<x0), entrance to the right
    p.box((-W / 2 + x0) / 2, -D / 2 + T / 2, .06, W / 2 + x0, T, H - .08, *R, r=.02); p.box((x0 + W / 2) / 2, -D / 2 + T / 2, 1.92, W / 2 - x0, T, H - 1.94, *R, r=.015); p.box(-.62, .0, .06, .06, D - .1, H - .1, *C, r=.01)   # machine wall
    p.quad(-.60, -D / 2 - .0012, 1.18, .62, .93, 'booth_panel'); [p.box(-.60 + a, -D / 2 - .002, z, w, .02, h, 'mat_pal_metal', 'steel', r=.005) for a, z, w, h in ((0, 1.66, .7, .03), (0, .68, .7, .03), (-.34, .68, .03, 1.0), (.34, .68, .03, 1.0))]
    p.box(-.60, -D / 2 - .01, .30, .30, .03, .26, 'mat_pal_metal', 'steel', r=.01); p.box(-.60, -D / 2 - .022, .36, .20, .012, .13, 'mat_pal_matte', 'black', r=.004); p.box(-.60, -D / 2 - .035, .345, .22, .05, .02, 'mat_pal_metal', 'steel', r=.005); p.quad(-.555, -D / 2 - .031, .44, .05, .15, 'photo_strip')
    with p.part('emi_sign'):
        p.quad(0, -D / 2 - .062, H + .22, 1.52, .42, 'photos_sign', 'emi_prints')
    p.box(0, -D / 2 - .02, H + .0, 1.6, .08, .46, 'mat_pal_plastic', 'red', r=.03, seg=3)
    with p.part('emi_bulbs'): [p.ball(-W / 2 + .06 + i * (W - .12) / 11, -D / 2 - .035, H + .022, .022, 'emi_warm', seg=8, rings=5) for i in range(12) if abs(-W / 2 + .06 + i * (W - .12) / 11) > .82]
    p.bar((x0, -D / 2 + .035, 1.86), (W / 2 - T, -D / 2 + .035, 1.86), .014, 'mat_pal_metal', 'brass')
    with p.part('curtain', (W / 2 - T, -D / 2 + .035, 1.86)):
        w = W / 2 - T - x0; f = lambda u, v, o=0: (x0 + .02 + u * (w - .02), -D / 2 + .035 + (.030 + .012 * (1 - v)) * sin(u * 2 * pi * 8) + o, .42 + v * 1.43); p.grid(f, 48, 6, 'mat_drape_blue', metres=(2.0, 1.4)); p.grid(lambda u, v: f(u, v, .006), 48, 6, 'mat_drape_blue', metres=(2.0, 1.4), flip=True); [p.torus(x0 + .05 + i * (w - .08) / 8, -D / 2 + .035, 1.86, .022, .004, 'mat_pal_metal', 'brass', 10, 5, axis='x') for i in range(9)]
    p.lathe(.45, .32, .06, [(0, 0), (.14, 0), (.14, .02), (.04, .05), (.035, .38), (.17, .40), (.19, .41), (.195, .45), (.18, .475), (0, .48)], 'mat_pal_gloss', 'charcoal', 24); p.box(-.585, .28, 1.05, .02, .5, .62, 'mat_pal_gloss', 'black', r=.008)
    with p.part('screen_1', (-.572, .28, 1.36)): p.quad(-.573, .28, 1.30, .42, .32, 'booth_screen', 'emi_screen', face='x')
    with p.at(-.575, .28, 1.58, rz=90): lens(p, .035, 16, red=True)
    [p.cyl(-.585, .16 + i * .08, 1.10, .018, .02, 'mat_pal_gloss', ['green', 'yellow', 'red', 'white'][i], seg=12, axis='x') for i in range(4)]
    with p.part('emi_inner'): p.box(.25, 0, H - .05, 1.1, .8, .02, 'emi_warm', r=0, seg=1)
    p.box(W / 2 - T - .006, .1, .55, .008, 1.3, 1.2, 'mat_drape_red', r=0)
    for c in ((0, D / 2 - .035, 0, W, .07, H), (W / 2 - .035, 0, 0, .07, D, H), (-W / 2 + .24, 0, 0, .48, D, H), (-.58, -D / 2 + .035, 0, 1.06, .07, H), (0, 0, H - .05, W, D, .12)): p.col(*c)
    p.extra['niche'] = 'block island_w_g must be carved to this prop footprint'; p.extra['hide'] = 'hide_photo_booth'
@prop('info_desk')
def _(p):
    R = 1.5; a0, a1 = 200, 340; cy = 1.1
    def ring(r0, r1, z0, z1, mat, col=None, n=26, A0=a0, A1=a1, **k): p.lathe(0, cy, 0, [(r0, z0), (r1, z0), (r1, z1), (r0, z1), (r0, z0)], mat, col, n, a0=A0, a1=A1, **k); [p.add([(r0 * cos(rad(a)), cy + r0 * sin(rad(a)), z0), (r1 * cos(rad(a)), cy + r1 * sin(rad(a)), z0), (r1 * cos(rad(a)), cy + r1 * sin(rad(a)), z1), (r0 * cos(rad(a)), cy + r0 * sin(rad(a)), z1)], [[0, 1, 2, 3] if a == A0 else [3, 2, 1, 0]], mat, col) for a in (A0, A1)]
    ring(1.15, 1.42, 0, .1, 'mat_pal_matte', 'charcoal'); ring(1.12, 1.48, .1, 1.0, 'mat_pal_plastic', 'teal'); ring(1.02, 1.56, 1.0, 1.05, 'mat_wood_mid'); ring(.75, 1.2, .72, .76, 'mat_wood_light')
    for i in range(9): a = a0 + 8 + i * (a1 - a0 - 16) / 8; c, s = cos(rad(a)), sin(rad(a)); (p.tube)([(1.485 * c, cy + 1.485 * s, .16), (1.485 * c, cy + 1.485 * s, .94)], .022, 'mat_pal_metal', 'brass', 8)
    ring(1.48, 1.50, .92, .96, 'mat_pal_metal', 'brass'); ring(1.48, 1.50, .14, .18, 'mat_pal_metal', 'brass')
    [p.bar((sx * .55, .1, 1.05), (sx * .55, .1, 2.3), .025, 'mat_pal_metal', 'brass') for sx in (-1, 1)]; p.box(0, .1, 2.2, 1.5, .12, .52, 'mat_pal_plastic', 'teal', r=.03, seg=3)
    with p.part('emi_sign'): [p.quad(0, .1 + s * .0615, 2.46, .44, .44, 'info_sign', 'emi_prints', face='-y' if s < 0 else 'y') for s in (-1, 1)]
    p.box(.5, -.22, 1.05, .22, .16, .24, 'mat_plastic_clear', r=.004); [p.box(.44 + i * .06, -.22, 1.06, .05, .1, .2, 'mat_pal_matte', ['red', 'yellow', 'sky'][i], r=0) for i in range(3)]; p.lathe(-.5, -.24, 1.05, [(0, 0), (.05, 0), (.05, .01), (.045, .02), (.035, .045), (.01, .055), (.01, .065), (0, .068)], 'mat_pal_metal', 'brass', 18); p.box(.1, .28, .76, .4, .05, .3, 'mat_pal_plastic', 'sand', r=.012); p.box(.1, .1, .76, .36, .14, .02, 'mat_pal_plastic', 'sand', r=.005)
    for c in ((0, -.22, 0, 1.7, .55, 1.05), (-1.08, .28, 0, .75, .75, 1.05), (1.08, .28, 0, .75, .75, 1.05)): p.col(*c)
@prop('mall_map')
def _(p):
    p.box(0, 0, 0, 1.1, .5, .08, 'mat_pal_matte', 'charcoal', r=.02); [p.box(sx * .47, 0, .08, .06, .12, 2.0, 'mat_pal_metal', 'steel', r=.014) for sx in (-1, 1)]; p.box(0, 0, .55, .92, .14, 1.42, 'mat_pal_plastic', 'teal', r=.02)
    with p.at(0, 0, 0):
        for f in ('-y', 'y'): s = -1 if f == '-y' else 1; p.quad(0, s * .075, 1.27, .84, 1.26, 'map', 'mat_prints_gloss', face=f)
    p.box(0, 0, 2.0, 1.1, .2, .1, 'mat_pal_plastic', 'yellow', r=.03, seg=3)
    with p.part('emi_strip'): [p.box(0, s * .085, 1.985, .8, .02, .012, 'emi_warm', r=0) for s in (-1, 1)]
@prop('peeky_ride')
def _(p):
    """coin-op ride: seat inside Peeky's lap"""
    p.box(0, 0, 0, .95, 1.35, .30, 'mat_pal_plastic', 'red', r=.05, seg=3); [p.quad(sx * .4762, 0, .15, .50 * 1.6, .22, 'ride_side', face='x' if sx > 0 else '-x', crop=(0, .1, 1, .9)) for sx in (-1, 1)]; p.box(0, 0, .28, .85, 1.25, .04, 'mat_pal_matte', 'charcoal', r=.01); p.cyl(0, .12, .30, .14, .12, 'mat_pal_metal', 'steel', seg=18)
    with p.part('rocker', (0, .12, .36)):
        with p.at(0, .22, .40): peeky(p, 1.18, 1, sit=True)
        p.box(0, -.18, .56, .34, .34, .08, 'mat_leather_red', r=.03, seg=3); p.bar((-.26, -.40, .78), (.26, -.40, .78), .018, 'mat_pal_plastic', 'red'); p.bar((0, -.40, .5), (0, -.40, .78), .022, 'mat_pal_metal', 'steel'); [p.ball(sx * .27, -.40, .78, .032, 'mat_pal_gloss', 'yellow', seg=12, rings=8) for sx in (-1, 1)]
    p.box(.36, -.56, .3, .16, .16, .62, 'mat_pal_plastic', 'yellow', r=.02); p.box(.36, -.645, .62, .1, .014, .2, 'mat_pal_metal', 'steel', r=.005); p.box(.36, -.655, .74, .012, .006, .04, 'mat_pal_matte', 'black', r=0)
    with p.part('emi_btn'): p.cyl(.36, -.65, .66, .022, .012, 'emi_red', seg=14, axis='y')
@prop('peeky_statue_plinth')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (1.12, 0), (1.14, .02), (1.14, .12), (1.10, .15), (.98, .16), (.96, .19), (.96, .36), (1.0, .40), (1.02, .44), (1.0, .48), (0, .48)], 'mat_pal_plastic', 'cream', 40); p.torus(0, 0, .17, .985, .018, 'mat_pal_metal', 'brass', 40, 8); p.lathe(0, 0, .48, [(0, 0), (.92, 0), (.92, .012), (.9, .018), (0, .018)], 'mat_pal_plastic', 'red', 40)
    for i in range(12): a = i * pi / 6 + pi / 12; p.ball(.97 * cos(a), .97 * sin(a), .27, .045, 'mat_pal_gloss', 'yellow', sc=(1, 1, 1), seg=10, rings=6)
    p.box(0, -.975, .2, .56, .05, .15, 'mat_pal_metal', 'brass', r=.01); p.quad(0, -1.0015, .275, .38, .14, 'plaque_peeky'); [p.ball(sx * .27, -.1, .492, .2, 'mat_pal_metal', 'brass', sc=(.8, 1.25, .05), seg=20, rings=6) for sx in (-1, 1)]
@prop('peeky_statue')
def _(p):
    """the atrium statue: glossy painted fibreglass Peeky on the round plinth. 2.8 m"""
    REG['peeky_statue_plinth'][0](p); p.remap = {'mat_plush_yellow': ('mat_pal_gloss', 'mustard'), 'mat_plush_cream': ('mat_pal_gloss', 'cream'), 'mat_porcelain': ('mat_pal_gloss', 'white')}
    with p.at(0, 0, .60): peeky(p, 1.95, 1)
    p.remap = {}; p.col(0, 0, 0, 2.0, 2.0, .5); p.col(0, 0, .5, 1.1, 1.0, 2.2)
@prop('photo_booth')
def _(p):
    """fittings for the photo-booth alcove of the west kiosk (1.56 x 1.75 x 2.3 m opening): console on the viewer's right, bench at the back, half-drawn curtain (part "curtain"), screen_1, strip slot outside"""
    W, D = 1.50, 1.70
    p.box(.62, .10, 0, .24, 1.10, 2.02, 'mat_pal_gloss', 'cream', r=.02); p.box(.495, .10, 1.02, .02, .86, .86, 'mat_pal_plastic', 'black', r=.012)
    with p.at(.484, .16, 1.55, rz=-90): screen(p, 1, 0, 0, 0, .40, .30, 'booth_screen')
    with p.part('emi_lamps'):
        for y in (-.25, .45): p.box(.482, y, 1.08, .012, .07, .72, 'emi_white', r=.004)
    p.cyl(.488, .16, 1.80, .045, .03, 'mat_pal_gloss', 'charcoal', seg=20, axis='x'); p.lathe(.49, .16, 1.80, [(0, 0), (.05, 0), (.052, -.012), (.04, -.02), (.034, -.008), (0, -.006)], 'mat_pal_gloss', 'black', 20, axis='x')
    with p.part('emi_rec'): p.ball(.478, .28, 1.80, .009, 'emi_red', seg=8, rings=5)
    p.quad(.4985, .10, .62, .46, .69, 'booth_panel', 'mat_prints_gloss', '-x'); [p.cyl(.47, -.22 + i * .12, 1.0, .026, .03, 'mat_pal_gloss', c, seg=14, axis='x') for i, c in enumerate(('green', 'red', 'yellow'))]
    p.box(0 - .16, .70, .0, 1.12, .28, .40, 'mat_pal_gloss', 'burgundy', r=.02); p.box(-.16, .68, .40, 1.14, .34, .08, 'mat_leather_red', r=.03, seg=3)
    p.bar((-.75, -.80, 2.16), (.75, -.80, 2.16), .014, 'mat_pal_metal', 'steel')
    with p.part('curtain', (-.72, -.80, 2.16)):
        N = 44; f = lambda u, v: (-.72 + .66 * u, -.80 + .045 * sin(u * 9 * pi) * (.55 + .45 * (1 - v)), .30 + 1.84 * v + .012 * cos(u * 18 * pi) * (v > .99)); p.grid(f, N, 6, 'mat_drape_red', metres=(1.3, 1.85))
        for i in range(8): p.torus(-.70 + i * .088, -.80, 2.16, .024, .004, 'mat_pal_metal', 'steel', 10, 4, axis='x')
    # the cabinet the strips come out of. Whoever sits inside sees its back and its inner side: a kick plate, a service door on hinges with a lock, slots for the fan, screws, a worn notice
    p.box(.62, -.72, .10, .22, .24, 1.20, 'mat_pal_gloss', 'cream', r=.022, seg=3); p.box(.62, -.72, 0, .235, .25, .11, 'mat_pal_matte', 'charcoal', r=.008); p.box(.62, -.72, 1.295, .235, .255, .022, 'mat_pal_metal', 'steel', r=.007)
    p.box(.62, -.5975, .19, .176, .006, .80, 'mat_pal_plastic', 'sand', r=0); [p.cyl(.711, -.596, z, .008, .07, 'mat_pal_metal', 'steel', seg=10) for z in (.27, .84)]; p.cyl(.552, -.5965, .62, .013, .008, 'mat_pal_metal', 'steel', seg=14, axis='y'); p.box(.552, -.587, .612, .003, .002, .016, 'mat_pal_matte', 'black', r=0)
    [p.box(.62, -.5965, 1.05 + i * .026, .13, .006, .009, 'mat_pal_matte', 'black', r=0) for i in range(6)]; [p.ball(.62 + sx * .092, -.599, z, .0055, 'mat_pal_metal', 'steel', sc=(1, .5, 1), seg=6, rings=3) for sx in (-1, 1) for z in (.14, 1.27)]
    p.box(.5085, -.72, .30, .004, .15, .72, 'mat_pal_plastic', 'sand', r=0); [p.ball(.508, -.72 + sy * .063, z, .005, 'mat_pal_metal', 'steel', sc=(.5, 1, 1), seg=6, rings=3) for sy in (-1, 1) for z in (.33, .99)]
    p.box(.62, -.835, .92, .13, .02, .20, 'mat_pal_metal', 'steel', r=.01); p.box(.62, -.85, .94, .085, .012, .15, 'mat_pal_plastic', 'black', r=.008); p.quad(.62, -.8505 - .008, 1.02, .05, .15, 'photo_strip', 'mat_prints_gloss')
    p.col(.62, .1, 0, .26, 1.1, 2.02); p.col(.62, -.72, 0, .22, .26, 1.3); p.extra['fits'] = 'alcove of island_w_g, centre x=-22, z .75..2.5'
@prop('scooter')
def _(p):
    """Zoomies mall scooter: plush bear-dog body Danny rides. Parts: scooter (body), handlebar, wheel_fl/fr/bl/br. Seat top z = .80"""
    B, C = 'mat_plush_brown', 'mat_plush_cream'; p.box(0, .02, .16, .34, .95, .10, 'mat_pal_plastic', 'red', r=.035, seg=3); p.box(0, .02, .25, .28, .8, .06, 'mat_pal_plastic', 'charcoal', r=.02)
    p.meta([(0, .30, .56, .24, 1.0, 1.1, .95), (0, .02, .57, .23, .95, 1.1, .9), (0, -.24, .60, .22, .95, 1.0, 1.0)], B, res=.06, tris=900, smooth_it=3); p.ball(0, -.02, .47, .22, C, sc=(.82, 1.7, .9), seg=18, rings=10)
    for sx in (-1, 1):
        for y in (-.30, .34): p.tube(cr([(sx * .15, y, .52), (sx * .19, y, .36), (sx * .195, y - .02, .24)], 3), [.105, .10, .095, .09, .09, .092, .095], B, seg=12); p.ball(sx * .195, y - .05, .235, .10, C, sc=(.9, 1.2, .62), seg=12, rings=8)
    p.ball(0, .02, .77, .19, 'mat_leather_red', sc=(1.0, 1.35, .34), seg=22, rings=10); p.ball(0, .24, .79, .1, 'mat_leather_red', sc=(1.4, .5, .6), seg=14, rings=8)
    p.ball(0, -.50, .92, .24, B, sc=(1.02, .92, .92), seg=22, rings=14); p.ball(0, -.68, .85, .12, C, sc=(1.15, .85, .8), seg=16, rings=10); p.ball(0, -.775, .89, .036, 'mat_pal_gloss', 'black', sc=(1.3, .8, .9), seg=12, rings=8); p.tube([(.05 * cos(rad(a)), -.775 + .012 * abs(cos(rad(a))), .82 + .035 * sin(rad(a))) for a in range(200, 341, 20)], .006, 'mat_pal_matte', 'black', 6)
    for sx in (-1, 1): p.ball(sx * .10, -.685, .975, .034, 'mat_pal_gloss', 'black', sc=(1, .6, 1.15), seg=12, rings=8); p.ball(sx * .092, -.708, .988, .009, 'mat_pal_gloss', 'white', seg=6, rings=5); p.ball(sx * .19, -.44, 1.10, .085, B, sc=(1, .5, 1.05), seg=14, rings=8); p.ball(sx * .19, -.475, 1.095, .055, 'mat_plush_pink', sc=(1, .4, 1), seg=12, rings=6)
    p.ball(0, .54, .66, .085, C, seg=14, rings=9)
    with p.part('handlebar', (0, -.30, .80)): p.bar((0, -.30, .70), (0, -.22, 1.06), .017, 'mat_pal_metal', 'steel'); p.tube(cr([(-.27, -.13, 1.08), (-.2, -.2, 1.08), (0, -.22, 1.06), (.2, -.2, 1.08), (.27, -.13, 1.08)], 4), .014, 'mat_pal_metal', 'steel', 8); [p.bar((sx * .25, -.15, 1.08), (sx * .32, -.06, 1.08), .021, 'mat_pal_matte', 'red', 10) for sx in (-1, 1)]; p.ball(0, -.22, 1.09, .032, 'mat_pal_metal', 'brass', sc=(1, 1, .7), seg=14, rings=8)
    for n, sx, y in (('wheel_fl', -1, -.36), ('wheel_fr', 1, -.36), ('wheel_bl', -1, .36), ('wheel_br', 1, .36)):
        with p.part(n, (sx * .20, y, .09)): p.torus(sx * .20, y, .09, .064, .026, 'mat_pal_matte', 'black', 20, 8, axis='x'); p.cyl(sx * .20 - .02, y, .09, .05, .04, 'mat_pal_plastic', 'yellow', seg=16, axis='x')
    with p.part('emi_lights'): [p.ball(sx * .11, -.465, .215, .024, 'emi_warm', sc=(1, .5, 1), seg=10, rings=6) for sx in (-1, 1)]
    p.box(0, .51, .17, .2, .012, .07, 'mat_pal_plastic', 'white', r=.004); p.quad(0, .5175, .205, .18, .06, 'zoomies', face='y', crop=(0, .62, 1, .94))
@prop('scooter_stand')
def _(p): p.box(0, 0, 0, .7, .5, .06, 'mat_pal_plastic', 'yellow', r=.02); [p.bar((sx * .26, 0, .05), (sx * .26, 0, 1.1), .02, 'mat_pal_metal', 'steel') for sx in (-1, 1)]; p.box(0, 0, 1.02, .78, .05, .54, 'mat_pal_plastic', 'sky', r=.02, seg=3); [p.quad(0, s * .0256, 1.29, .73, .487, 'zoomies', face='-y' if s < 0 else 'y') for s in (-1, 1)]
@prop('vending_machine')
def _(p):
    W, D, H = .98, .82, 1.9; p.box(0, 0, .05, W, D, H - .05, 'mat_pal_plastic', 'navy', r=.025, seg=3); p.box(0, 0, 0, W - .06, D - .06, .06, 'mat_pal_matte', 'black', r=.004); p.box(-.12, -D / 2 - .002, .5, .68, .02, 1.28, 'mat_pal_metal', 'gunmetal', r=.008)
    with p.part('emi_front'): p.quad(-.12, -D / 2 - .0135, 1.14, .62, 1.22, 'vend_front', 'emi_prints')
    p.box(-.12, -D / 2 - .003, .18, .6, .02, .2, 'mat_pal_matte', 'black', r=.012); p.box(.36, -D / 2 - .002, .75, .2, .016, .8, 'mat_pal_plastic', 'charcoal', r=.008); p.quad(.36, -D / 2 - .0115, 1.05, .13, .17, 'keypad'); p.box(.36, -D / 2 - .012, 1.25, .12, .012, .05, 'mat_pal_metal', 'steel', r=.004); p.box(.36, -D / 2 - .012, .82, .08, .012, .06, 'mat_pal_metal', 'steel', r=.004)
    with p.part('emi_led'): p.quad(.36, -D / 2 - .0115, 1.42, .14, .05, 'register', 'emi_prints')
@prop('soda_machine')
def _(p):
    W, D, H = .92, .82, 1.9; p.box(0, 0, .05, W, D, H - .05, 'mat_pal_plastic', 'blue', r=.03, seg=3); p.box(0, 0, 0, W - .06, D - .06, .06, 'mat_pal_matte', 'black', r=.004)
    with p.part('emi_front'): p.quad(-.10, -D / 2 - .0015, 1.17, .62, 1.24, 'soda_front', 'emi_prints')
    p.box(-.10, -D / 2 - .003, .2, .5, .03, .22, 'mat_pal_matte', 'black', r=.015); [p.box(.34, -D / 2 - .008, 1.5 - i * .1, .12, .02, .07, 'mat_pal_gloss', ['red', 'sky', 'orange', 'lime', 'white'][i], r=.008) for i in range(5)]; p.box(.34, -D / 2 - .004, .72, .13, .014, .2, 'mat_pal_metal', 'steel', r=.005)
@prop('gumball_machine')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.17, 0), (.175, .015), (.05, .06), (.035, .1), (.035, .55), (.09, .6), (.15, .62), (.15, .82), (.13, .85), (0, .85)], 'mat_pal_gloss', 'red', 24); p.ball(0, 0, 1.0, .19, 'mat_pane', seg=20, rings=12); r = random.Random(2); [p.ball(.12 * math.sqrt(i / 34) * cos(i * 2.4), .12 * math.sqrt(i / 34) * sin(i * 2.4), .87 + (i % 4) * .035, .022, 'mat_pal_gloss', ['red', 'yellow', 'green', 'sky', 'pink', 'orange', 'white'][i % 7], seg=8, rings=5) for i in range(34)]; p.lathe(0, 0, 1.17, [(.07, 0), (.075, .01), (.05, .04), (.02, .05), (.02, .07), (0, .075)], 'mat_pal_gloss', 'red', 18); p.box(0, -.15, .67, .09, .02, .1, 'mat_pal_metal', 'steel', r=.006); p.cyl(0, -.158, .72, .022, .02, 'mat_pal_metal', 'steel', seg=12, axis='y')
@prop('payphone', wall=True)
def _(p):
    p.box(0, .02, 0, .62, .05, 1.0, 'mat_pal_metal', 'steel', r=.01); [p.box(sx * .3, -.16, 0, .025, .38, 1.0, 'mat_pal_plastic', 'teal', r=.02) for sx in (-1, 1)]; p.box(0, -.12, .96, .64, .32, .05, 'mat_pal_plastic', 'teal', r=.018); p.box(.06, -.07, .3, .24, .14, .48, 'mat_pal_plastic', 'black', r=.018, seg=3); p.quad(.09, -.1415, .57, .10, .13, 'keypad'); p.box(-.13, -.06, .44, .06, .06, .24, 'mat_pal_plastic', 'black', r=.02, seg=3); [p.cyl(-.13, -.07, z, .032, .05, 'mat_pal_plastic', 'black', seg=14, axis='y') for z in (.46, .66)]; p.tube(cr([(-.13, -.07, .43), (-.12, -.1, .25), (-.02, -.1, .16), (.06, -.08, .3)], 5), .008, 'mat_pal_metal', 'steel', 7); p.box(.06, -.145, .34, .1, .01, .05, 'mat_pal_metal', 'steel', r=.004)
@prop('stanchion')
def _(p): p.lathe(0, 0, 0, [(0, 0), (.16, 0), (.165, .012), (.13, .03), (.03, .045), (.022, .08), (.022, .86), (.034, .88), (.034, .92), (.022, .935), (.03, .955), (.026, .985), (0, .995)], 'mat_pal_metal', 'brass', 24)
@prop('stanchion_rope')
def _(p):
    for x in (-.75, .75):
        with p.at(x): REG['stanchion'][0](p)
    p.tube([(-.73 + 1.46 * i / 14, 0, .88 - .22 * (1 - (2 * i / 14 - 1) ** 2)) for i in range(15)], .019, 'mat_velvet_seat', seg=10); [p.cyl(sx * .70 - .02, 0, .86, .024, .04, 'mat_pal_metal', 'brass', seg=12, axis='x') for sx in (-1, 1)]
@prop('atm')
def _(p):
    p.box(0, .05, 0, .56, .5, 1.45, 'mat_pal_plastic', 'gunmetal', r=.03, seg=3); p.box(0, -.21, .86, .5, .16, .05, 'mat_pal_plastic', 'charcoal', r=.012); p.quad(0, -.2095, .912, .16, .1, 'keypad', face='z')
    with p.part('screen_1', (0, -.202, 1.14)): p.quad(0, -.2025, 1.14, .3, .2, 'cam_off', 'emi_screen')
    p.box(0, -.2, 1.02, .36, .012, .26, 'mat_pal_gloss', 'black', r=.006); p.box(0, -.2, 1.35, .5, .02, .2, 'mat_pal_plastic', 'green', r=.02); p.box(0, -.205, .70, .3, .02, .05, 'mat_pal_matte', 'black', r=.006)
@prop('escalator_sign')
def _(p): p.lathe(0, 0, 0, [(0, 0), (.15, 0), (.15, .015), (.02, .03), (.014, .05), (.014, .95), (0, .95)], 'mat_pal_metal', 'steel', 18); p.box(0, 0, .92, .34, .02, .24, 'mat_pal_plastic', 'yellow', r=.01); p.quad(0, -.0112, 1.04, .17, .22, 'wetfloor')
@prop('mannequin_cone')
def _(p): p.box(0, 0, 0, .34, .34, .03, 'mat_pal_plastic', 'charcoal', r=.012); p.lathe(0, 0, .03, [(0, 0), (.13, 0), (.10, .14)], 'mat_pal_plastic', 'orange', 20); p.lathe(0, 0, .17, [(.10, 0), (.075, .11)], 'mat_pal_plastic', 'white', 20); p.lathe(0, 0, .28, [(.075, 0), (.035, .19), (.03, .2), (0, .2)], 'mat_pal_plastic', 'orange', 20)
REG['traffic_cone'] = REG.pop('mannequin_cone')
