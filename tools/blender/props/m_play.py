"""Arcade, playhouse and cinema."""
from lib import *
from m_toys import peeky, lens, animal_lo
from m_tech import screen
RB = ['red', 'yellow', 'sky', 'green', 'pink', 'orange', 'blue', 'purple']
def side_panels(p, pts, w, mat='mat_pal_plastic', col='black', th=.03, trim='yellow'):
    for s in (-1, 1): p.prism(s * (w / 2 - th / 2), 0, 0, pts, th, mat, col, r=.008, axis='x'); 
    n = len(pts)
    for s in (-1, 1): p.tube([(s * w / 2, y, z) for y, z in pts], .009, 'mat_pal_gloss', trim, 6, closed=True)   # t-moulding
def art(p, w, pts, reg):
    """side print clipped to the cabinet outline"""
    ys = [q[0] for q in pts]; zs = [q[1] for q in pts]; u0, v0, u1, v1 = PRN[reg][:4]; f = lambda y, z: ((y - min(ys)) / (max(ys) - min(ys)), (z - min(zs)) / (max(zs) - min(zs)))
    c = [sum(ys) / len(ys), sum(zs) / len(zs)]; cc = lambda y, z, s: (s * (w / 2 + .0012), c[0] + (y - c[0]) * .955, c[1] + (z - c[1]) * .975)
    for s in (-1, 1):
        vs = [cc(y, z, s) for y, z in pts]; uv = []
        for y, z in pts: a, b = f(y, z); a = a if s > 0 else 1 - a; uv.append((u0 + (u1 - u0) * a, v0 + (v1 - v0) * b))
        import bmesh as _b; bm = _b.new(); F = bm.faces.new([bm.verts.new((v[1], v[2], 0)) for v in vs]); _b.ops.triangulate(bm, faces=[F]); bm.verts.index_update(); fs = [[v.index for v in q.verts] for q in bm.faces]; bm.free()
        g = []
        for q in fs: n = (V(*vs[q[1]]) - V(*vs[q[0]])).cross(V(*vs[q[2]]) - V(*vs[q[0]])); g.append(q if n.x * s > 0 else q[::-1])
        p.add(vs, g, 'mat_prints_gloss', uv=uv)
def controls(p, y, z, w, rx=12, col=('red', 'yellow')):
    with p.at(0, y, z, rx=rx):
        p.box(0, 0, 0, w, .26, .03, 'mat_pal_plastic', 'black', r=.008); p.quad(0, 0, .0312, w - .03, .23, 'arc_panel', 'mat_prints_gloss', 'z')
        for sx in (-1, 1):
            p.cyl(sx * w * .32, 0, .03, .022, .01, 'mat_pal_metal', 'steel', seg=16); p.bar((sx * w * .32, 0, .03), (sx * w * .32 + .008, .006, .10), .006, 'mat_pal_metal', 'steel'); p.ball(sx * w * .32 + .009, .007, .112, .021, 'mat_pal_gloss', col[0 if sx < 0 else 1], seg=14)
            for i in range(3): p.cyl(sx * w * .13 + (i - 1) * .046, .02 - (i % 2) * .035, .03, .017, .012, 'mat_pal_gloss', ['yellow', 'white', 'sky'][i], seg=14)
def coin_door(p, y, z):
    p.box(0, y, z, .30, .02, .36, 'mat_pal_metal', 'gunmetal', r=.008)
    for s in (-1, 1): p.box(s * .07, y - .012, z + .2, .08, .012, .10, 'mat_pal_plastic', 'black', r=.004); p.box(s * .07, y - .02, z + .235, .05, .006, .035, 'emi_red', r=.003); p.box(s * .07, y - .013, z + .06, .07, .01, .07, 'mat_pal_metal', 'steel', r=.004)
@prop('arcade_1')
def _(p):
    w = .72; pts = [(-.36, .06), (-.36, .88), (-.44, .98), (-.44, 1.06), (-.20, 1.16), (-.10, 1.62), (-.32, 1.74), (-.34, 1.96), (.36, 1.96), (.40, .06)]; side_panels(p, pts, w, col='navy', trim='yellow'); art(p, w, pts, 'arc_side_1')
    p.box(0, .02, 0, w - .06, .70, .10, 'mat_pal_matte', 'black', r=.004); p.box(0, .37, .06, w - .05, .03, 1.88, 'mat_pal_plastic', 'black', r=.004); p.box(0, -.335, .08, w - .06, .03, .82, 'mat_pal_plastic', 'navy', r=.006); coin_door(p, -.355, .34); controls(p, -.33, .985, w - .06)
    with p.at(0, -.13, 1.40, rx=-12): p.box(0, .02, -.28, w - .06, .03, .56, 'mat_pal_plastic', 'black', r=.006); screen(p, 1, 0, .002, 0, .54, .50, 'arc_screen_1', bulge=.012); [p.box(q[0], -.01, q[1] - q[3] / 2, q[2], .03, q[3], 'mat_pal_gloss', 'charcoal', r=.008) for q in ((0, .28, .62, .05), (0, -.28, .62, .05), (-.30, 0, .05, .6), (.30, 0, .05, .6))]
    p.box(0, -.31, 1.74, w - .06, .03, .22, 'mat_pal_plastic', 'black', r=.006); p.box(0, .02, 1.945, w - .06, .7, .02, 'mat_pal_plastic', 'black', r=.004); p.box(0, -.2, 1.70, w - .06, .24, .03, 'mat_pal_plastic', 'black', r=.004)
    with p.part('emi_marquee'): p.quad(0, -.3265, 1.85, w - .08, .19, 'marquee_1', 'emi_prints')
@prop('arcade_2')
def _(p):
    w = .76; pts = [(-.38, .05), (-.30, .80), (-.46, .96), (-.44, 1.06), (-.16, 1.18), (-.06, 1.68), (-.26, 1.80), (-.24, 1.98), (-.10, 2.08), (.30, 2.06), (.40, 1.8), (.40, .05)]; side_panels(p, pts, w, col='darkteal', trim='pink'); art(p, w, pts, 'arc_side_2')
    p.box(0, .02, 0, w - .06, .72, .09, 'mat_pal_matte', 'black', r=.004); p.box(0, .38, .06, w - .05, .03, 1.76, 'mat_pal_plastic', 'black', r=.004)
    with p.at(0, -.325, .08, rx=-6): p.box(0, 0, 0, w - .06, .03, .74, 'mat_pal_plastic', 'darkteal', r=.006); coin_door(p, -.018, .28)
    controls(p, -.33, .985, w - .06, 14, ('sky', 'pink'))
    with p.at(0, -.09, 1.43, rx=-11.5): p.box(0, .02, -.29, w - .06, .03, .58, 'mat_pal_plastic', 'black', r=.006); screen(p, 1, 0, .002, 0, .56, .50, 'arc_screen_2', bulge=.012); p.torus(0, -.004, 0, .001, .001, 'mat_pal_gloss', 'charcoal', 4, 3); [p.box(q[0], -.01, q[1] - q[3] / 2, q[2], .03, q[3], 'mat_pal_gloss', 'charcoal', r=.01) for q in ((0, .285, .66, .06), (0, -.285, .66, .06), (-.31, 0, .05, .6), (.31, 0, .05, .6))]
    p.box(0, -.12, 1.76, w - .06, .26, .03, 'mat_pal_plastic', 'black', r=.004); p.box(0, .1, 2.04, w - .06, .40, .025, 'mat_pal_plastic', 'black', r=.004); p.box(0, -.235, 1.79, w - .06, .03, .20, 'mat_pal_plastic', 'black', r=.006)
    with p.part('emi_marquee'): p.quad(0, -.2515, 1.89, w - .08, .19, 'marquee_2', 'emi_prints')
    for s in (-1, 1): p.tube(cr([(s * w / 2, -.24, 1.80), (s * (w / 2 + .012), -.27, 1.9), (s * w / 2, -.10, 2.09), (s * w / 2, .3, 2.07)], 5), .012, 'emi_pink', seg=6)
@prop('arcade_3')
def _(p):
    """sit-down racer"""
    w = .80; pts = [(.02, .05), (.02, .62), (-.10, .78), (-.08, .92), (.16, .98), (.24, 1.50), (.06, 1.60), (.08, 1.86), (.74, 1.86), (.78, .05)]
    with p.at(0, .25, 0):
        side_panels(p, pts, w, col='darkred', trim='yellow'); art(p, w, pts, 'arc_side_3'); p.box(0, .40, 0, w - .06, .68, .08, 'mat_pal_matte', 'black', r=.004); p.box(0, .75, .06, w - .05, .03, 1.78, 'mat_pal_plastic', 'black', r=.004); p.box(0, .05, .06, w - .06, .03, .56, 'mat_pal_plastic', 'darkred', r=.006); p.box(0, .02, .74, w - .06, .24, .05, 'mat_pal_plastic', 'black', r=.012)
        with p.at(0, .21, 1.24, rx=-9): p.box(0, .02, -.27, w - .06, .03, .54, 'mat_pal_plastic', 'black', r=.006); screen(p, 1, 0, .002, 0, .60, .46, 'arc_screen_3', bulge=.012); [p.box(q[0], -.01, q[1] - q[3] / 2, q[2], .03, q[3], 'mat_pal_gloss', 'charcoal', r=.01) for q in ((0, .26, .7, .05), (0, -.26, .7, .05), (-.335, 0, .05, .54), (.335, 0, .05, .54))]
        p.box(0, .06, 1.61, w - .06, .03, .24, 'mat_pal_plastic', 'black', r=.006); p.box(0, .4, 1.84, w - .06, .66, .02, 'mat_pal_plastic', 'black', r=.004); p.box(0, .14, 1.58, w - .06, .18, .03, 'mat_pal_plastic', 'black', r=.004)
        with p.part('emi_marquee'): p.quad(0, .0435, 1.73, w - .08, .2, 'marquee_3', 'emi_prints')
        with p.part('wheel', (0, -.10, .86)):
            with p.at(0, -.13, .86, rx=62): p.torus(0, 0, 0, .15, .017, 'mat_leather_black', None, 28, 8); p.cyl(0, 0, -.012, .045, .03, 'mat_pal_gloss', 'yellow', seg=16); [p.bar((.04 * cos(rad(a)), .04 * sin(rad(a)), 0), (.14 * cos(rad(a)), .14 * sin(rad(a)), 0), .010, 'mat_pal_metal', 'steel') for a in (-90, 30, 150)]
        p.bar((0, .02, .80), (0, -.12, .855), .02, 'mat_pal_plastic', 'black'); p.bar((.26, 0, .78), (.27, -.05, .92), .008, 'mat_pal_metal', 'steel'); p.ball(.27, -.052, .93, .022, 'mat_pal_gloss', 'red', seg=12)
        for sx in (-.10, .06): p.box(sx, -.02, .10, .08, .03, .14, 'mat_pal_metal', 'steel', r=.006)
    p.box(0, -.32, 0, .56, 1.0, .10, 'mat_pal_plastic', 'black', r=.02); p.box(0, -.40, .10, .36, .34, .14, 'mat_pal_plastic', 'charcoal', r=.02)
    p.box(0, -.42, .24, .50, .48, .12, 'mat_leather_red', r=.05, seg=3)
    with p.at(0, -.66, .32, rx=14): p.box(0, 0, 0, .50, .12, .62, 'mat_leather_red', r=.05, seg=3); p.box(0, .03, .62, .28, .09, .20, 'mat_leather_black', r=.04, seg=3); [p.box(s * .16, .063, .05, .06, .01, .5, 'mat_leather_black', r=.004) for s in (-1, 1)]
    for s in (-1, 1): p.box(s * .245, -.42, .22, .09, .42, .2, 'mat_leather_black', r=.04, seg=3)
@prop('claw_machine')
def _(p):
    W, D, H = .92, .86, 1.96; p.box(0, 0, 0, W, D, .10, 'mat_pal_matte', 'black', r=.01); p.box(0, 0, .10, W, D, .66, 'mat_pal_gloss', 'magenta', r=.03, seg=3); p.box(0, 0, .74, W + .02, D + .02, .05, 'mat_pal_gloss', 'yellow', r=.015)
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (W / 2 - .03), sy * (D / 2 - .03), .78, .06, .06, .90, 'mat_pal_gloss', 'yellow', r=.012)
    p.box(0, 0, 1.66, W + .02, D + .02, .30, 'mat_pal_gloss', 'magenta', r=.03, seg=3); p.quad(0, .38, 1.2, W - .1, .86, 'toybox_1', 'mat_prints', '-y') if 0 else p.box(0, D / 2 - .04, .78, W - .1, .015, .9, 'mat_pal_plastic', 'lilac', r=.002)
    with p.part('emi_sign'): p.quad(0, -D / 2 - .0115, 1.81, W - .10, .20, 'claw_sign', 'emi_prints')
    with p.part('emi_lamp'): p.box(0, 0, 1.65, W - .2, .10, .012, 'emi_white', r=.004); [p.box(s * (W / 2 - .065), -D / 2 + .06, .8, .012, .012, .84, 'emi_pink', r=.003) for s in (-1, 1)]
    with p.part('glass'): p.box(0, -D / 2 + .03, .79, W - .12, .006, .87, 'mat_glass', r=0); [p.box(s * (W / 2 - .03), 0, .79, .006, D - .12, .87, 'mat_glass', r=0) for s in (-1, 1)]
    # chute + prizes
    p.box(-.27, -.22, .78, .26, .26, .16, 'mat_plastic_clear', r=.004); R = p.rnd
    for i in range(17):
        x, y = R.uniform(-.34, .34), R.uniform(-.16, .32); 
        if x < -.08 and y < -.02: x = abs(x)
        with p.at(x, y, .80 + R.random() * .10, R.uniform(-35, 35), R.uniform(-35, 35), R.uniform(0, 360), .92): animal_lo(p, ['bear', 'bunny', 'elephant'][i % 3], ['blue', 'pink', 'green', 'purple', 'brown', 'white'][i % 6], 'cream', .21)
    with p.at(.14, -.18, .93, rx=-20, rz=12): peeky(p, .20, det=0, sit=True)
    with p.part('claw', (.04, .06, 1.64)):
        p.bar((.04, .06, 1.64), (.04, .06, 1.40), .010, 'mat_pal_metal', 'steel'); p.cyl(.04, .06, 1.34, .045, .07, 'mat_pal_metal', 'steel', seg=18)
        for a in (90, 210, 330): c, s = cos(rad(a)), sin(rad(a)); p.tube(cr([(.04 + .035 * c, .06 + .035 * s, 1.35), (.04 + .10 * c, .06 + .10 * s, 1.31), (.04 + .11 * c, .06 + .11 * s, 1.24), (.04 + .055 * c, .06 + .055 * s, 1.19)], 4), .009, 'mat_pal_metal', 'steel', 6)
    p.bar((-W / 2 + .06, .06, 1.64), (W / 2 - .06, .06, 1.64), .012, 'mat_pal_metal', 'gunmetal'); 
    with p.at(0, -D / 2 - .07, .70, rx=16): p.box(0, 0, 0, .62, .20, .05, 'mat_pal_gloss', 'yellow', r=.015); p.bar((-.12, 0, .05), (-.115, .005, .14), .008, 'mat_pal_metal', 'steel'); p.ball(-.115, .005, .155, .026, 'mat_pal_gloss', 'red', seg=14); p.cyl(.10, 0, .05, .032, .016, 'emi_red', seg=18); p.box(.24, 0, .05, .06, .02, .03, 'mat_pal_metal', 'steel', r=.004)
    p.box(-.22, -D / 2 - .006, .22, .30, .02, .26, 'mat_pal_plastic', 'black', r=.01); p.box(-.22, -D / 2 - .02, .24, .25, .01, .2, 'mat_plastic_clear', r=.006); p.box(.22, -D / 2 - .006, .24, .16, .02, .24, 'mat_pal_metal', 'steel', r=.008); [p.ball(-.36 + i * .12, -D / 2 - .012, 1.71, .012, 'emi_yellow', seg=8, rings=5) for i in range(7)]
@prop('dance_machine')
def _(p):
    p.box(0, -.45, 0, 1.70, 1.15, .16, 'mat_pal_plastic', 'black', r=.02); p.box(0, -.45, .16, 1.66, 1.11, .012, 'mat_pal_metal', 'gunmetal', r=.004)
    with p.part('emi_pads'):
        for s in (-1, 1): p.quad(s * .42, -.45, .1738, .78, .78, 'dance_pad', 'emi_prints' if 0 else 'mat_prints_gloss', 'z')
    for s in (-1, 1):
        for i in range(3): p.box(s * .42 + (i - 1) * .27, -.45, .1745, .006, .8, .004, 'mat_pal_metal', 'steel', r=0); p.box(s * .42, -.45 + (i - 1) * .27, .1745, .8, .006, .004, 'mat_pal_metal', 'steel', r=0)
        p.tube(cr([(s * .42 - .33, .05, .16), (s * .42 - .33, .06, .95), (s * .42 - .22, .06, 1.08), (s * .42 + .22, .06, 1.08), (s * .42 + .33, .06, .95), (s * .42 + .33, .05, .16)], 5), .026, 'mat_pal_gloss', 'red' if s < 0 else 'blue', 10)
        p.box(s * .74, .34, .1, .28, .44, 1.78, 'mat_pal_gloss', 'magenta', r=.03, seg=3); [p.cyl(s * .74, .118, z, .10, .02, 'mat_pal_matte', 'black', seg=20, axis='y') for z in (.42, 1.02)]; [p.torus(s * .74, .108, z, .105, .010, 'emi_pink' if z < .8 else 'emi_blue', None, 22, 6, axis='y') for z in (.42, 1.02)]
        p.box(s * .74, .11, 1.25, .16, .02, .5, 'emi_yellow', r=.006)
    p.box(0, .38, .1, 1.22, .40, .92, 'mat_pal_plastic', 'purple', r=.02); p.box(0, .20, 1.0, 1.22, .28, .06, 'mat_pal_plastic', 'black', r=.012); [p.cyl(s * .3 + d * .08, .16, 1.06, .028, .02, 'emi_yellow' if d else 'emi_red', seg=14) for s in (-1, 1) for d in (-1, 0, 1)]
    p.box(0, .40, 1.05, 1.22, .34, .92, 'mat_pal_plastic', 'black', r=.02); screen(p, 1, 0, .228, 1.48, 1.0, .75, 'dance_screen', bulge=.01)
    p.box(0, .30, 1.94, 1.78, .50, .34, 'mat_pal_gloss', 'magenta', r=.04, seg=3)
    with p.part('emi_marquee'): p.quad(0, .0485, 2.11, 1.2, .29, 'dance_marquee', 'emi_prints'); [p.ball(s * .72, .05, 2.11, .055, 'emi_yellow', sc=(1, .5, 1), seg=14, rings=8) for s in (-1, 1)]
    p.col(0, -.45, 0, 1.7, 1.15, .17); p.col(0, .35, .1, 1.78, .5, 2.2)
@prop('change_machine')
def _(p):
    p.box(0, 0, 0, .56, .44, 1.50, 'mat_pal_gloss', 'blue', r=.03, seg=3); p.box(0, -.22, .85, .44, .02, .5, 'mat_pal_metal', 'steel', r=.01); p.box(-.1, -.235, 1.12, .14, .02, .06, 'mat_pal_plastic', 'black', r=.006); p.box(-.1, -.247, 1.14, .1, .006, .012, 'emi_green', r=.002); p.box(.1, -.232, 1.10, .10, .01, .14, 'mat_pal_plastic', 'yellow', r=.004); p.box(0, -.22, .5, .3, .06, .16, 'mat_pal_plastic', 'black', r=.02); [p.cyl(-.07 + i * .035, -.255, .53 + (i % 2) * .008, .013, .003, 'mat_pal_metal', 'brass', seg=10, bev=0) for i in range(5)]
    with p.part('emi_sign'): p.box(0, -.205, 1.36, .46, .02, .10, 'emi_yellow', r=.01)
@prop('stool')
def _(p): p.cyl(0, 0, 0, .19, .03, 'mat_pal_metal', 'steel', bev=.012, seg=28); p.cyl(0, 0, .03, .03, .62, 'mat_pal_metal', 'steel'); p.torus(0, 0, .25, .15, .011, 'mat_pal_metal', 'steel', 28, 7); [p.bar((0, 0, .25), (.15 * cos(rad(a)), .15 * sin(rad(a)), .25), .008, 'mat_pal_metal', 'steel') for a in (0, 120, 240)]; p.lathe(0, 0, .64, [(0, 0), (.16, 0), (.185, .02), (.19, .05), (.17, .085), (.1, .1), (0, .1)], 'mat_leather_red', seg=28); p.torus(0, 0, .665, .186, .010, 'mat_pal_metal', 'steel', 28, 6)
@prop('hockey_table')
def _(p):
    p.box(0, 0, .55, 2.1, 1.12, .22, 'mat_pal_gloss', 'blue', r=.05, seg=3); p.box(0, 0, .765, 1.98, 1.0, .012, 'mat_pal_gloss', 'white', r=.004); p.torus(0, 0, .779, .16, .006, 'mat_pal_gloss', 'red', 28, 4); p.box(0, 0, .778, .012, .96, .003, 'mat_pal_gloss', 'red', r=0)
    for s in (-1, 1): p.box(0, s * .52, .76, 2.0, .05, .06, 'mat_pal_gloss', 'yellow', r=.018); p.box(s * 1.01, 0, .76, .05, 1.0, .06, 'mat_pal_gloss', 'yellow', r=.018); p.box(s * 1.012, 0, .77, .056, .32, .03, 'mat_pal_matte', 'black', r=.004); [p.box(s * .82, t * .38, 0, .16, .14, .56, 'mat_pal_plastic', 'navy', r=.03) for t in (-1, 1)]; p.lathe(s * .6, .1 * s, .778, [(0, 0), (.05, 0), (.055, .015), (.05, .03), (.02, .035), (.02, .075), (.012, .085), (0, .086)], 'mat_pal_gloss', 'red' if s > 0 else 'green', 18)
    p.cyl(.2, -.2, .778, .035, .008, 'mat_pal_gloss', 'orange', seg=18, bev=.002)
# ---------------------------------------------------------------- playhouse
def _balls(p, w, d, r, z, n=7, seedcol=RB, und=.05):
    R = p.rnd; dx = 2 * r * .98; dy = dx * .866; ny = int(d / dy); k = 0
    for j in range(ny):
        for i in range(int(w / dx)):
            x = -w / 2 + r + i * dx + (j % 2) * r; y = -d / 2 + r + j * dy
            if x > w / 2 - r * .6: continue
            h = z + und * (sin(x * 1.7 + y) + cos(y * 2.1 - x * .6)) + R.uniform(-.02, .02); a = R.random() * 6.28; vs = [(x, y, h + r)]
            for lat in (.62, 0): vs += [(x + r * math.sqrt(1 - lat * lat) * cos(a + t * 2 * pi / n), y + r * math.sqrt(1 - lat * lat) * sin(a + t * 2 * pi / n), h + r * lat) for t in range(n)]
            fs = [[0, 1 + t, 1 + (t + 1) % n] for t in range(n)] + [[1 + t, 1 + n + t, 1 + n + (t + 1) % n, 1 + (t + 1) % n] for t in range(n)]; p.add(vs, fs, 'mat_pal_plastic', R.choice(seedcol[:7])); k += 1
@prop('ballpit', ao_dist=.14)
def _(p):
    """fills the soft-block pool of the playhouse zone (6.8 x 5.6 m inside); surface .30-.42 m high"""
    p.box(0, 0, 0, 6.78, 5.58, .26, 'mat_pal_matte', 'navy', r=0); _balls(p, 6.78, 5.58, .078, .285, 6)
@prop('ballpit_small')
def _(p):
    p.lathe(0, 0, 0, [(1.0, 0), (1.15, 0), (1.2, .05), (1.2, .40), (1.15, .46), (1.05, .46), (1.0, .40), (1.0, 0)], 'mat_pal_plastic', 'yellow', 40); R = p.rnd
    for i in range(330): a = i * 2.39996; q = .93 * math.sqrt(i / 330); p.ball(q * cos(a), q * sin(a), .30 + R.uniform(-.02, .03), .065, 'mat_pal_plastic', R.choice(RB[:7]), seg=6, rings=3, z0=-.1)
@prop('ball_single')
def _(p): p.ball(0, 0, .04, .04, 'mat_pal_plastic', 'red', seg=14, rings=8)
@prop('balls_loose', ao_dist=.1)
def _(p):
    R = p.rnd
    for i in range(16): r = .04; a = R.random() * 6.28; q = .15 + R.random() * .7; p.ball(q * cos(a), q * sin(a) * .7, r, r, 'mat_pal_plastic', RB[i % 7], seg=10, rings=6)
@prop('slide')
def _(p):
    """tower with stairs at the back, wavy slide to the front"""
    for sx in (-1, 1):
        for y in (.25, 1.15): p.cyl(sx * .5, y, 0, .055, 2.55, 'mat_pal_gloss', 'yellow', seg=16, bev=.02); p.ball(sx * .5, y, 2.60, .085, 'mat_pal_gloss', 'red', seg=14)
        p.box(sx * .5, .70, 1.40, .05, .84, .62, 'mat_pal_plastic', 'sky', r=.02); p.cyl(sx * .5 - .032, .70, 1.72, .17, .064, 'mat_pal_plastic', 'orange', seg=22, axis='x')
    p.box(0, .70, 1.28, 1.0, .95, .08, 'mat_pal_plastic', 'red', r=.02)
    for i in range(6): p.box(0, 1.28 + (5 - i) * .16, .02 + i * .215, .74, .2, .05, 'mat_pal_plastic', 'teal', r=.018)
    for sx in (-1, 1): p.tube([(sx * .39, 2.14, .02), (sx * .39, 1.22, 1.24)], .035, 'mat_pal_gloss', 'yellow', 8); p.tube(cr([(sx * .42, 2.18, .55), (sx * .42, 1.9, .95), (sx * .42, 1.20, 1.85)], 4), .02, 'mat_pal_gloss', 'red', 8); p.bar((sx * .42, 2.18, 0), (sx * .42, 2.18, .56), .02, 'mat_pal_gloss', 'red')
    # roof
    p.prism(0, .70, 2.30, [(-.68, 0), (0, .55), (.68, 0), (.60, 0), (0, .47), (-.60, 0)], 1.2, 'mat_pal_plastic', 'purple', r=.012, axis='y')
    P = lambda t: (-1.0 * (0 if t < 0 else 1) * 0, .24 - 2.0 * t, 1.36 - 1.18 * t - .09 * sin(t * 2.6 * pi) * (1 - t * .5) if t < .88 else 1.36 - 1.18 * .88 - .09 * sin(.88 * 2.6 * pi) * .56 - (t - .88) * .25)
    N = 26; sec = [(-.40, .20), (-.38, .24), (-.34, .22), (-.30, .06), (-.18, .0), (.18, 0), (.30, .06), (.34, .22), (.38, .24), (.40, .20), (.36, -.02), (.2, -.05), (-.2, -.05), (-.36, -.02)]
    p.grid(lambda u, v: (sec[round(u * 14) % 14][0], P(v)[1], P(v)[2] + sec[round(u * 14) % 14][1]), 14, N, 'mat_pal_gloss', 'red', closed_u=True, flip=True)
    p.box(0, -1.78, .0, .9, .7, .06, 'mat_leather_teal', r=.03); p.col(0, 1.2, 0, 1.1, 2.05, 1.36); p.col(0, -.45, 0, .84, 1.4, .8); p.col(0, -1.45, 0, .84, .6, .3); p.col(-.5, .7, 1.36, .1, 1, 1.2); p.col(.5, .7, 1.36, .1, 1, 1.2)
@prop('play_tunnel')
def _(p):
    for i in range(7): p.torus(-1.35 + i * .45, 0, .52, .46, .06, 'mat_pal_plastic', RB[i % 6], 28, 10, axis='x')
    p.lathe(-1.35, 0, .52, [(.46, 0), (.46, 2.7)], 'mat_pal_plastic', 'sky', 28, axis='x'); p.lathe(-1.35, 0, .52, [(.44, 2.7), (.44, 0)], 'mat_pal_plastic', 'blue', 28, axis='x'); [p.box(s * .95, 0, 0, .16, .8, .10, 'mat_pal_plastic', 'navy', r=.03) for s in (-1, 1)]
    p.col(0, 0, 0, 2.8, .98, 1.04)
@prop('stage_play')
def _(p):
    """low playhouse stage, 4.6 x 1.7, .28 high with a step and footlights"""
    p.box(0, .1, 0, 4.6, 1.5, .25, 'mat_pal_plastic', 'red', r=.03); p.box(0, .1, .25, 4.64, 1.54, .035, 'mat_wood_light', r=.01); p.box(0, -.80, 0, 1.5, .32, .14, 'mat_pal_plastic', 'yellow', r=.02)
    for i in range(11):
        x = -2.05 + i * .41
        if abs(x) > .8: p.prism(x, -.655, .125, [(.09 * sin(a) * (1 if k % 2 == 0 else .45), .09 * cos(a) * (1 if k % 2 == 0 else .45)) for k in range(10) for a in [k * pi / 5]], .014, 'mat_pal_gloss', 'yellow', r=.003); 
        p.lathe(x, -.58, .285, [(.0, 0), (.045, 0), (.05, .02), (.04, .05), (0, .05)], 'mat_pal_gloss', 'navy', 12); 
    with p.part('emi_lights'): [p.ball(-2.05 + i * .41, -.55, .315, .028, 'emi_warm', seg=8, rings=6) for i in range(11)]
    p.col(0, .1, 0, 4.64, 1.54, .285); p.col(0, -.8, 0, 1.5, .32, .14)
@prop('party_table')
def _(p):
    p.box(0, 0, .50, 1.7, .72, .035, 'mat_pal_plastic', 'yellow', r=.015); p.legs4(1.45, .52, .50, .022, 'mat_pal_metal', 'steel', splay=.03); p.grid(lambda u, v: ((u - .5) * 1.5, (v - .5) * .56, .537 + .002 * sin(u * 30)), 10, 4, 'mat_paper', region='tray_paper', closed_u=False)
    for i, (x, y) in enumerate(((-.6, -.2), (0, -.22), (.6, -.2), (-.6, .2), (.55, .22))): p.lathe(x, y, .54, [(0, 0), (.07, 0), (.10, .012), (.098, .016), (.07, .006), (0, .006)], 'mat_pal_plastic', RB[i], 18); p.lathe(x + .15, y, .54, [(0, 0), (.026, 0), (.034, .08), (.03, .08), (.024, .01), (0, .01)], 'mat_pal_matte', 'white', 12)
    p.lathe(0, .06, .54, [(0, 0), (.16, 0), (.16, .02), (0, .02)], 'mat_pal_plastic', 'white', 26); p.lathe(0, .06, .56, [(0, 0), (.14, 0), (.142, .10), (.13, .115), (0, .115)], 'mat_pal_matte', 'pink', 26); [p.ball(.12 * cos(a * .628), .06 + .12 * sin(a * .628), .675, .02, 'mat_pal_matte', 'white', seg=8, rings=5) for a in range(10)]
    for i in range(7): a = i * .898; p.cyl(.065 * cos(a), .06 + .065 * sin(a), .675, .005, .06, 'mat_pal_matte', RB[i], seg=6, bev=0)
    [p.lathe(x, y, .54, [(.055, 0), (0, .16)], 'mat_pal_gloss', c, 14) for x, y, c in ((-.3, .22, 'sky'), (.3, -.25, 'magenta'))]
@prop('chair_kid')
def _(p):
    c = 'red'; p.box(0, 0, .28, .32, .30, .025, 'mat_pal_plastic', c, r=.012, seg=3); 
    with p.at(0, .15, .30, rx=-8): p.box(0, 0, 0, .32, .022, .26, 'mat_pal_plastic', c, r=.011, seg=3); p.box(0, -.005, .10, .14, .025, .05, 'mat_pal_plastic', 'darkred', r=.01)
    p.legs4(.24, .22, .285, .013, 'mat_pal_metal', 'steel', splay=.035)
@prop('foam_blocks')
def _(p):
    for x, y, z, w, d, h, c, rz in ((-.4, 0, 0, .6, .6, .35, 'red', 8), (.3, .1, 0, .7, .4, .35, 'sky', -12), (-.1, .05, .35, .5, .4, .3, 'yellow', 20), (.75, -.35, 0, .35, .35, .35, 'green', 40)):
        with p.at(x, y, z, rz=rz): p.box(0, 0, 0, w, d, h, 'mat_pal_matte', c, r=.035, seg=3)
    p.cyl(-.65, -.55, .15, .15, .6, 'mat_pal_matte', 'purple', bev=.03, axis='x', seg=22)
@prop('rug_play')
def _(p): p.box(0, 0, 0, 2.4, 2.4, .012, 'mat_pal_matte', 'blue', r=.005); p.quad(0, 0, .0126, 2.36, 2.36, 'rug_play', 'mat_prints', 'z')
# ---------------------------------------------------------------- cinema
def cseat(p, x, up=True):
    with p.at(x, 0, 0):
        with p.at(0, .10, .34, rx=-14): p.box(0, 0, 0, .50, .12, .66, 'mat_drape_red', r=.05, seg=3); p.box(0, .055, -.02, .50, .03, .66, 'mat_pal_plastic', 'black', r=.02); p.box(0, -.062, .10, .30, .012, .4, 'mat_drape_red', r=.005)
        with p.part(f'seat_{p._n}', (x, .08, .42)): p._n += 1
        with p.at(0, .06, .42, rx=-76 if up else 0): p.box(0, -.24, -.05, .47, .46, .13, 'mat_drape_red', r=.05, seg=3); p.box(0, -.24, -.065, .44, .42, .03, 'mat_pal_plastic', 'black', r=.01)
def cseats(p, n, down=()):
    p._n = 1; w = .60; X = [(-(n - 1) / 2 + i) * w for i in range(n)]
    for i, x in enumerate(X): cseat_(p, x, i + 1, i not in down)
    for i in range(n + 1): x = X[0] - w / 2 + i * w; p.box(x, -.02, 0, .05, .36, .03, 'mat_pal_metal', 'gunmetal', r=.006); p.box(x, .02, .03, .045, .12, .50, 'mat_pal_plastic', 'black', r=.01); p.box(x, -.08, .53, .09, .46, .05, 'mat_wood_dark', r=.018, seg=3); p.torus(x, -.27, .575, .035, .008, 'mat_pal_plastic', 'black', 16, 6)
def cseat_(p, x, k, up):
    with p.at(x, .10, .34, rx=-14): p.box(0, 0, 0, .52, .11, .68, 'mat_drape_red', r=.05, seg=3); p.box(0, .055, -.02, .50, .03, .66, 'mat_pal_plastic', 'black', r=.02); p.box(0, -.058, .10, .32, .02, .42, 'mat_drape_red', r=.009)
    with p.part(f'seat_{k}', (x, .06, .42)):
        with p.at(x, .06, .42, rx=-74 if up else 0): p.box(0, -.23, -.05, .49, .46, .12, 'mat_drape_red', r=.05, seg=3); p.box(0, -.23, -.062, .44, .40, .03, 'mat_pal_plastic', 'black', r=.01)
    p.box(x, .20, .86, .05, .012, .03, 'mat_pal_metal', 'brass', r=.003)
@prop('cinema_seats')
def _(p): cseats(p, 4)
@prop('cinema_seat_down')
def _(p): cseats(p, 1, (0,))
@prop('projector')
def _(p):
    """35 mm projector on a pedestal, lens to the front; parts reel_top / reel_bottom spin round local X"""
    p.box(0, .05, 0, .60, .80, .08, 'mat_pal_metal', 'gunmetal', r=.015); p.box(0, .1, .08, .34, .44, .70, 'mat_paint_worn_green', r=.02); p.box(0, .08, .78, .46, .86, .06, 'mat_pal_metal', 'gunmetal', r=.012); p.box(.05, .26, .84, .34, .46, .46, 'mat_paint_worn_green', r=.04, seg=3); [p.box(.05, .10 + i * .06, 1.30, .22, .03, .015, 'mat_pal_plastic', 'black', r=.004) for i in range(6)]; p.cyl(.05, .30, 1.31, .07, .16, 'mat_pal_metal', 'steel', seg=18)
    p.box(.05, -.13, .86, .20, .34, .36, 'mat_pal_metal', 'gunmetal', r=.02); p.cyl(.05, -.30, 1.04, .055, .16, 'mat_pal_metal', 'steel', seg=22, axis='y'); p.cyl(.05, -.45, 1.04, .066, .05, 'mat_pal_plastic', 'black', seg=22, axis='y')
    with p.part('emi_lens'): p.lathe(.05, -.495, 1.04, [(0, 0), (.05, 0), (.03, .012), (0, .016)], 'emi_warm', seg=18, axis='y')
    for n, y, z, r in (('reel_top', .0, 1.72, .26), ('reel_bottom', .18, .46, .26)):
        x0 = -.20
        with p.part(n, (x0, y, z)):
            for dx in (-.022, .022):
                p.torus(x0 + dx, y, z, r, .008, 'mat_pal_metal', 'steel', 32, 6, axis='x'); p.torus(x0 + dx, y, z, .05, .010, 'mat_pal_metal', 'steel', 16, 6, axis='x'); [p.bar((x0 + dx, y + .05 * cos(a), z + .05 * sin(a)), (x0 + dx, y + r * cos(a), z + r * sin(a)), .009, 'mat_pal_metal', 'steel', 6) for a in [k * pi / 2.5 for k in range(5)]]
            p.cyl(x0 - .016, y, z, r * (.82 if n == 'reel_top' else .5), .032, 'mat_pal_gloss', 'black', seg=30, axis='x', bev=.002)
        p.bar((x0 + .02, y, z), (0, y, z), .014, 'mat_pal_metal', 'steel'); p.bar((-.02, y + .02, z), (.0, .06, 1.2 if n == 'reel_top' else .7), .02, 'mat_pal_metal', 'gunmetal')
    p.tube(cr([(-.20, -.21, 1.72), (-.19, -.24, 1.40), (-.12, -.20, 1.16), (-.10, -.22, 1.04), (-.12, -.16, .92), (-.19, -.02, .70), (-.20, .05, .52)], 5), .012, 'mat_pal_gloss', 'black', 4, sx=.15); [p.cyl(-.13, y, z, .022, .05, 'mat_pal_metal', 'steel', seg=12, axis='x') for y, z in ((-.17, 1.18), (-.19, 1.04), (-.14, .92))]
    p.box(.24, .26, 1.0, .02, .24, .16, 'mat_pal_metal', 'steel', r=.004); [p.cyl(.25, .20 + i * .06, 1.08, .014, .015, 'mat_pal_gloss', c, seg=10, axis='x') for i, c in enumerate(('red', 'green', 'white'))]
    with p.part('emi_led'): p.ball(.262, .32, 1.03, .008, 'emi_red', seg=8, rings=5)
@prop('film_reel')
def _(p):
    p.cyl(0, 0, 0, .19, .035, 'mat_pal_metal', 'steel', seg=32, bev=.008); p.torus(0, 0, .036, .17, .006, 'mat_pal_metal', 'gunmetal', 28, 5); p.box(0, 0, .036, .12, .05, .001, 'mat_pal_matte', 'cream', r=0)
@prop('film_reels_stack')
def _(p):
    for i in range(5):
        with p.at(p.rnd.uniform(-.02, .02), p.rnd.uniform(-.02, .02), i * .038): p.cyl(0, 0, 0, .19, .035, 'mat_pal_metal', ['steel', 'gunmetal', 'steel', 'rust', 'steel'][i], seg=30, bev=.008); p.box(.0, -.189, .010, .10, .004, .016, 'mat_pal_matte', 'cream', r=0)
    with p.at(.02, .03, .20, rx=8, rz=20): p.torus(0, 0, 0, .18, .006, 'mat_pal_metal', 'steel', 28, 5); p.torus(0, 0, .02, .18, .006, 'mat_pal_metal', 'steel', 28, 5); p.cyl(0, 0, .002, .13, .016, 'mat_pal_gloss', 'black', seg=28, bev=0); [p.box(.09 * cos(a), .09 * sin(a), .018, .03, .03, .003, 'mat_pal_metal', 'steel', r=0) for a in (0, 1.57, 3.14, 4.71)]
def kernels(p, x, y, z, w, d, n, r=.016):
    R = p.rnd
    for i in range(n): p.ball(x + R.uniform(-w / 2, w / 2), y + R.uniform(-d / 2, d / 2), z + R.uniform(0, r * 2.4), r * R.uniform(.8, 1.2), 'mat_pal_matte', R.choice(('ivory', 'ivory', 'cheese')), sc=(1, 1, .8), seg=6, rings=4)
@prop('popcorn_machine')
def _(p):
    """old street-cart style popper; part emi_lamp"""
    p.box(0, 0, .30, .86, .56, .46, 'mat_pal_gloss', 'red', r=.03, seg=3); p.quad(0, -.2815, .53, .80, .38, 'popcorn_stripes', 'mat_prints_gloss'); p.box(0, 0, .75, .92, .62, .035, 'mat_pal_gloss', 'yellow', r=.012)
    for s in (-1, 1):
        p.torus(s * .47, .10, .32, .30, .018, 'mat_pal_gloss', 'yellow', 32, 8, axis='x'); p.cyl(s * .47 - .03, .10, .32, .045, .06, 'mat_pal_metal', 'brass', seg=14, axis='x'); [p.bar((s * .47, .10, .32), (s * .47, .10 + .29 * cos(a), .32 + .29 * sin(a)), .009, 'mat_pal_gloss', 'red', 6) for a in [k * pi / 5 for k in range(10)]]
        p.bar((s * .30, -.22, 0), (s * .30, -.22, .30), .022, 'mat_pal_metal', 'gunmetal'); [p.box(s * .40, t * .25, .785, .035, .035, .86, 'mat_pal_metal', 'brass', r=.008) for t in (-1, 1)]
    p.box(0, 0, 1.64, .92, .62, .06, 'mat_pal_gloss', 'yellow', r=.015); p.box(0, 0, 1.70, .86, .56, .16, 'mat_pal_gloss', 'red', r=.05, seg=3); p.box(0, 0, 1.86, .50, .34, .07, 'mat_pal_gloss', 'red', r=.03); p.ball(0, 0, 1.95, .035, 'mat_pal_metal', 'brass')
    with p.part('emi_sign'): p.quad(0, -.2815, 1.78, .60, .13, 'popcorn_sign', 'emi_prints')
    with p.part('glass'): p.box(0, -.25, .79, .78, .005, .85, 'mat_glass', r=0); [p.box(s * .40, 0, .79, .005, .47, .85, 'mat_glass', r=0) for s in (-1, 1)]
    p.box(0, .25, .79, .78, .012, .85, 'mat_pal_metal', 'steel', r=.002)
    p.lathe(.08, .02, 1.28, [(0, 0), (.10, 0), (.13, .03), (.135, .16), (.13, .16), (.12, .03), (0, .015)], 'mat_pal_metal', 'steel', 24); p.box(.08, .02, 1.44, .27, .1, .015, 'mat_pal_metal', 'steel', r=.004); p.bar((.08, .02, 1.45), (.08, .02, 1.64), .012, 'mat_pal_metal', 'steel'); p.bar((.2, .02, 1.36), (.37, .02, 1.36), .010, 'mat_pal_metal', 'steel')
    p.meta([(-.18, .05, .82, .20, 1.3, 1.1, .55), (.15, .02, .80, .22, 1.4, 1.1, .55), (.0, .1, .86, .16, 1.2, 1, .7)], 'mat_pal_matte', 'ivory', res=.05, tris=260); kernels(p, 0, .02, .86, .66, .40, 70, .018)
    with p.part('emi_lamp'): p.box(0, 0, 1.625, .5, .06, .015, 'emi_warm', r=.004)
    p.col(0, 0, 0, .98, .66, 1.98)
@prop('popcorn_bucket')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.058, 0), (.08, .17), (.076, .17), (.055, .01), (0, .01)], 'mat_pal_matte', 'white', 20)
    for i in range(10): a = i * pi / 5; p.grid(lambda u, v, a=a: ((.0588 + .022 * v) * cos(a + u * .314), (.0588 + .022 * v) * sin(a + u * .314), .002 + v * .166), 2, 1, 'mat_pal_matte', 'red')
    R = p.rnd
    for i in range(26): a = i * 2.4; q = .07 * math.sqrt(i / 26); p.ball(q * cos(a), q * sin(a), .175 + .03 * (1 - q / .07) + R.uniform(-.004, .006), .015, 'mat_pal_matte', R.choice(('ivory', 'ivory', 'cheese')), seg=7, rings=4)
@prop('popcorn_spill', ao_dist=.06)
def _(p):
    with p.at(0, 0, .072, rx=0, ry=90, rz=20): p.lathe(0, 0, 0, [(0, 0), (.058, 0), (.08, .17), (.076, .17), (.055, .01), (0, .01)], 'mat_pal_matte', 'red', 18)
    R = p.rnd
    for i in range(46): q = .16 + abs(R.gauss(0, .16)); a = R.uniform(-.9, 1.2); p.ball(q * cos(a), q * sin(a), .011, .013, 'mat_pal_matte', R.choice(('ivory', 'ivory', 'cheese')), seg=6, rings=4)
@prop('counter_concession')
def _(p):
    W = 3.2; p.box(0, .03, 0, W - .08, .62, .1, 'mat_pal_matte', 'black', r=.004); p.box(0, 0, .1, W, .70, .84, 'mat_pal_gloss', 'burgundy', r=.03, seg=3); p.box(0, 0, .94, W + .08, .80, .05, 'mat_marble', r=.018, seg=3); [p.box(0, -.355, z, W - .04, .012, .02, 'mat_pal_metal', 'brass', r=.004) for z in (.18, .88)]
    p.box(-.7, -.33, .24, 1.5, .05, .58, 'mat_pal_plastic', 'black', r=.01); p.box(-.7, -.362, .27, 1.42, .006, .52, 'mat_glass', r=0)
    with p.part('emi_case'): p.box(-.7, -.33, .80, 1.4, .03, .012, 'emi_warm', r=.002)
    for r_ in range(3):
        for i in range(9): p.box(-1.32 + i * .155, -.353, .29 + r_ * .17, .12, .01, .11, 'mat_pal_gloss', RB[(i + r_ * 3) % 8], r=.003)
    for i in range(5): p.cyl(.35 + i * .28, -.36, .52, .10, .02, 'mat_pal_gloss', ['yellow', 'red'][i % 2], seg=24, axis='y'); p.cyl(.35 + i * .28, -.372, .52, .05, .015, 'mat_pal_gloss', ['red', 'yellow'][i % 2], seg=18, axis='y')
    for i in range(4): p.lathe(1.15 + (i % 2) * .16, .1 + (i // 2) * .16, .99, [(0, 0), (.055, 0), (.075, .15), (.07, .15), (.05, .01), (0, .01)], 'mat_pal_matte', 'red' if i % 2 else 'white', 14)
    [p.lathe(-1.3 + i * .09, .18, .99, [(0, 0), (.03, 0), (.04, .02 + .1 * (i % 2)), (.035, .1), (0, .1)], 'mat_pal_matte', 'white', 10) for i in range(4)]
@prop('ticket_booth')
def _(p):
    W, D = 1.6, 1.1; p.box(0, 0, 0, W, D, .08, 'mat_pal_matte', 'black', r=.005); p.box(0, -D / 2 + .06, .08, W, .12, .92, 'mat_pal_gloss', 'burgundy', r=.02); [p.box(s * (W / 2 - .05), .02, .08, .10, D - .06, .92, 'mat_pal_gloss', 'burgundy', r=.02) for s in (-1, 1)]; p.box(0, -D / 2 + .08, 1.0, W + .06, .30, .04, 'mat_wood_dark', r=.014)
    for sx in (-1, 1): [p.cyl(sx * (W / 2 - .05), sy * (D / 2 - .06), 1.0, .035, 1.18, 'mat_pal_metal', 'brass', seg=14) for sy in (-1, 1)]
    p.box(0, 0, 2.16, W + .16, D + .14, .10, 'mat_pal_gloss', 'red', r=.03, seg=3); p.box(0, 0, 2.26, W, D, .16, 'mat_pal_gloss', 'burgundy', r=.06, seg=3)
    with p.part('emi_bulbs'):
        for i in range(12): p.ball(-W / 2 + i * W / 11, -D / 2 - .072, 2.21, .02, 'emi_warm', seg=8, rings=5)
    with p.part('glass'): p.box(0, -D / 2 + .06, 1.04, W - .14, .008, 1.12, 'mat_glass', r=0)
    p.cyl(0, -D / 2 + .05, 1.42, .09, .02, 'mat_pal_metal', 'brass', seg=22, axis='y'); [p.cyl(.035 * cos(a), -D / 2 + .028, 1.42 + .035 * sin(a), .008, .004, 'mat_pal_matte', 'black', seg=8, axis='y', bev=0) for a in [k * pi / 3 for k in range(6)]]; p.lathe(.3, -.36, 1.04, [(0, 0), (.05, 0), (.05, .05), (0, .05)], 'mat_pal_matte', 'yellow', 20); p.box(-.35, -.3, 1.04, .22, .16, .12, 'mat_pal_plastic', 'charcoal', r=.02)
    p.col(0, -D / 2 + .06, 0, W, .3, 2.3); p.col(-W / 2 + .05, 0, 0, .1, D, 1); p.col(W / 2 - .05, 0, 0, .1, D, 1)
@prop('lightbox_nowshowing', wall=True)
def _(p):
    p.box(0, 0, 0, 1.9, .14, .44, 'mat_pal_metal', 'brass', r=.03, seg=3)
    with p.part('emi_sign'): p.quad(0, -.0712, .22, 1.8, .34, 'nowshowing', 'emi_prints')
