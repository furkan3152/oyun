"""Toy Kingdom: plush, boxes, castle, wind-ups, shelves."""
from lib import *
def interp(tab, z):
    for (a, ra), (b, rb) in zip(tab, tab[1:]):
        if a <= z <= b: t = (z - a) / (b - a) if b > a else 0; return ra + (rb - ra) * t
    return tab[-1][1]
_pk = [(v.x, v.y) for v in cr([(0, .16, 0), (.03, .285, 0), (.10, .335, 0), (.25, .345, 0), (.42, .315, 0), (.55, .285, 0), (.66, .272, 0), (.78, .262, 0), (.88, .215, 0), (.95, .145, 0), (.99, .06, 0), (1.0, 0, 0)], 4)]
def lens(p, r, seg=18, red=True):
    """camera-lens eye looking along local -Y, centred at the origin"""
    p.lathe(0, .3 * r, 0, [(0, 0), (r * .98, 0), (r, r * .1), (r, r * .42), (r * .93, r * .52), (r * .84, r * .5), (r * .80, r * .40), (r * .62, r * .30), (r * .58, r * .34), (r * .52, r * .33), (r * .42, r * .22), (0, r * .22)], 'mat_pal_gloss', 'charcoal', seg, axis='y')
    p.torus(0, -.16 * r, 0, r * .955, r * .055, 'mat_pal_metal', 'steel', seg, 6, axis='y'); p.lathe(0, .1 * r, 0, [(0, .02 * r), (r * .4, 0), (r * .41, .02 * r), (r * .3, .14 * r), (r * .16, .2 * r), (0, .22 * r)], 'mat_pal_gloss', 'navy', seg, axis='y')
    if red: p.ball(0, -.12 * r, 0, r * .10, 'mat_pal_gloss', 'red', seg=8, rings=6)
def peeky(p, s=1.0, det=1, sit=False, plush='yellow', arms=True):
    """original mascot: gumdrop plush, cream belly, stitched grin, lens eyes, long arms with porcelain hands. s = body height in metres"""
    Y, C = f'mat_plush_{plush}', 'mat_plush_cream'; q = 'mat_pal_matte'; seg = 20 if det else 14
    with p.at(0, 0, .0 if sit else .10 * s, sc=s):
        S = lambda th, z, o=0: ((interp(_pk, z) + o) * sin(rad(th)), -(interp(_pk, z) + o) * cos(rad(th)), z)
        r = random.Random(1); p.lathe(0, 0, 0, [(0, 0)] + [(b, a) for a, b in _pk[:: 1 if det else 2]] + ([] if det else [(0, 1)]), Y, seg=seg + 8 if det else seg, fn=lambda a, i: 1 + .012 * sin(5 * a + i))
        p.grid(lambda u, v: (lambda a, k: S(k * 44 * cos(a), .30 + k * .23 * sin(a) * (1.0 if sin(a) > 0 else .98), .014 * (1 - k ** 6)))(2 * pi * u, v), 20 if det else 12, 4 if det else 2, C, metres=(.8, .2), closed_u=True, flip=True)
        m = [(-66 + 132 * i / 22) for i in range(23)]; mz = lambda t: .565 + .115 * (abs(t) / 66) ** 2.1
        p.tube([S(t, mz(t), .004) for t in m[:: 1 if det else 2]], .0105, q, 'brown', 6)
        for i in range(1, 22, 2 if det else 3): t = m[i]; p.bar(S(t - 1.2, mz(t) - .032, .006), S(t + 1.2, mz(t) + .032, .006), .0065, q, 'brown', 5)
        for sx in (-1, 1): [p.bar(S(sx * 66 - 4, mz(66) + a, .006), S(sx * 66 + 4, mz(66) - a, .006), .009, q, 'brown', 5) for a in (-.035, .035)]
        for sx in (-1, 1):
            with p.at(*S(sx * 24, .775, .022), rx=-3, rz=sx * 20): lens(p, .098, 18 if det else 12)
        for i, (a, l) in enumerate(((-28, .10), (0, .13), (26, .095))): p.tube(cr([(0, 0, .985), (.03 * sin(rad(a)), 0, 1.0 + l * .5), (l * sin(rad(a)) * 1.3, -.01, .99 + l)], 3), [.016, .015, .013, .011, .009, .007, .004][:7], Y, seg=6)
        for sx in (-1, 1):
            if arms:
                pts = [(sx * .24, .0, .52), (sx * .37, .0, .44), (sx * .425, -.02, .26), (sx * .42, -.05, .06), (sx * .40, -.07, -.02)] if not sit else [(sx * .24, 0, .52), (sx * .38, -.04, .40), (sx * .44, -.14, .2), (sx * .40, -.28, .07), (sx * .34, -.36, .045)]
                pp = cr(pts, 3 if det else 2); p.tube(pp, [.062 - .01 * i / len(pp) for i in range(len(pp))], Y, seg=9 if det else 7); e, d = pp[-1], (pp[-1] - pp[-2]).normalized(); h = e + d * .045; p.ball(*h, .055, 'mat_porcelain', sc=(.9, .7, 1.05) if not sit else (.9, 1.05, .6), seg=10, rings=6); p.torus(*e, .054, .010, 'mat_pal_matte', 'cream', 10, 5, axis='z' if not sit else 'y')
                for k in range(4 if det else 3): o = Vector(((k - 1.5) * .024, 0, 0)); p.bar(h + o + d * .03, h + o * 1.5 + d * .125 + Vector((0, -.01, 0)), .0115, 'mat_porcelain', seg=6)
            if sit: p.ball(sx * .19, -.36, .085, .11, Y, sc=(.8, .72, 1), seg=12, rings=8); p.tube([(sx * .16, -.12, .08), (sx * .19, -.33, .075)], .075, Y, seg=9); p.ball(sx * .19, -.435, .085, .07, C, sc=(.8, .2, 1), seg=10, rings=6)
            else: p.tube([(sx * .15, 0, .08), (sx * .155, 0, -.05)], .095, Y, seg=10); p.ball(sx * .16, -.05, -.055, .13, Y, sc=(.95, 1.3, .5), seg=12, rings=8, z0=-.7)
prop('peeky_doll')(lambda p: peeky(p, .24, 0, sit=True)); prop('peeky_doll_standing')(lambda p: peeky(p, .30, 1)); prop('peeky_plush_big')(lambda p: peeky(p, .85, 1, sit=True))
def animal(p, kind, col, belly='cream', s=.3):
    Y, C = f'mat_plush_{col}', f'mat_plush_{belly}'
    with p.at(sc=s):
        p.ball(0, 0, .34, .34, Y, sc=(1, .9, 1), seg=14, rings=9); p.ball(0, -.12, .32, .25, C, sc=(1, .85, 1.05), seg=12, rings=8); p.ball(0, -.03, .82, .29, Y, sc=(1.05, .95, .95), seg=14, rings=9)
        for sx in (-1, 1):
            p.ball(sx * .22, -.26, .1, .14, Y, sc=(.85, 1.3, .8), seg=10, rings=7); p.ball(sx * .22, -.42, .11, .085, C, sc=(1, .35, 1), seg=8, rings=6); p.tube(cr([(sx * .27, -.05, .5), (sx * .42, -.12, .36), (sx * .4, -.24, .24)], 3), [.09, .09, .09, .085, .085, .08, .08], Y, seg=8); p.ball(sx * .11, -.27, .87, .04, 'mat_pal_gloss', 'black', seg=8, rings=6)
            if kind == 'bunny': p.tube(cr([(sx * .12, 0, 1.0), (sx * .17, .02, 1.3), (sx * .28, .0, 1.46), (sx * .36, -.04, 1.3)], 3), [.07, .08, .09, .095, .09, .08, .075, .07, .06, .05], Y, seg=8, sx=.5)
            if kind == 'bear': p.ball(sx * .23, 0, 1.04, .1, Y, sc=(1, .6, 1), seg=10, rings=7); p.ball(sx * .23, -.045, 1.04, .06, C, sc=(1, .4, 1), seg=8, rings=6)
            if kind == 'elephant': p.ball(sx * .36, .02, .86, .2, Y, sc=(.9, .22, 1.1), seg=12, rings=7); p.ball(sx * .36, -.02, .86, .14, f'mat_plush_pink', sc=(.9, .2, 1.1), seg=10, rings=6)
        if kind == 'elephant': p.tube(cr([(0, -.26, .8), (0, -.42, .7), (0, -.46, .5), (0, -.56, .42)], 3), [.09, .085, .08, .075, .07, .065, .06, .055, .05, .05], Y, seg=9)
        else: p.ball(0, -.27, .77, .12, C, sc=(1.1, .8, .8), seg=10, rings=7); p.ball(0, -.37, .81, .035, 'mat_pal_gloss', 'brown', sc=(1.3, .8, 1), seg=8, rings=5)
prop('plush_bunny')(lambda p: animal(p, 'bunny', 'pink', 'white')); prop('plush_bear')(lambda p: animal(p, 'bear', 'brown')); prop('plush_elephant')(lambda p: animal(p, 'elephant', 'blue', 'white'))
@prop('plush_pile')
def _(p):
    r = random.Random(6); L = [('bunny', 'pink', 'white'), ('bear', 'brown', 'cream'), ('elephant', 'blue', 'white'), ('bear', 'purple', 'white'), ('bunny', 'green', 'cream'), ('elephant', 'grey', 'white'), ('bear', 'white', 'pink')]
    for i in range(11):
        a = i * 2.4; q = .12 * math.sqrt(i) if i < 8 else .08 * (i - 7); z = 0 if i < 8 and q > .14 else .17 + .05 * (i % 3)
        with p.at(q * 1.35 * cos(a), q * sin(a), z, rx=r.uniform(-35, 25), ry=r.uniform(-30, 30), rz=r.uniform(-50, 50)): k = L[i % len(L)]; animal_lo(p, *k, r.uniform(.24, .32))
    with p.at(.02, -.1, .33, rx=12, rz=-12): peeky(p, .23, 0, sit=True)
def animal_lo(p, kind, col, belly, s):
    Y, C = f'mat_plush_{col}', f'mat_plush_{belly}'
    with p.at(sc=s):
        p.ball(0, 0, .34, .34, Y, sc=(1, .9, 1), seg=10, rings=6); p.ball(0, -.12, .32, .25, C, sc=(1, .85, 1.05), seg=8, rings=5); p.ball(0, -.03, .82, .29, Y, seg=10, rings=6); p.ball(0, -.27, .77, .12, C, sc=(1.1, .8, .8), seg=8, rings=5); p.ball(0, -.37, .81, .035, 'mat_pal_gloss', 'brown', seg=6, rings=4)
        for sx in (-1, 1):
            p.ball(sx * .22, -.26, .1, .14, Y, sc=(.85, 1.3, .8), seg=8, rings=5); p.ball(sx * .36, -.1, .4, .12, Y, sc=(.8, .8, 1.5), seg=8, rings=5); p.ball(sx * .11, -.27, .87, .04, 'mat_pal_gloss', 'black', seg=6, rings=4)
            if kind == 'bunny': p.ball(sx * .16, .02, 1.25, .1, Y, sc=(.8, .45, 2.3), seg=8, rings=6)
            elif kind == 'bear': p.ball(sx * .23, 0, 1.04, .1, Y, sc=(1, .6, 1), seg=8, rings=5)
            else: p.ball(sx * .36, .02, .86, .2, Y, sc=(.9, .22, 1.1), seg=8, rings=5)
def toybox(p, i):
    c = ['yellow', 'blue', 'orange', 'pink', 'green', 'plum'][i - 1]; w, d, h = [(.24, .14, .315), (.24, .12, .315), (.34, .10, .24), (.22, .14, .30), (.26, .16, .30), (.2, .2, .26)][i - 1]
    p.box(0, 0, 0, w, d, h, 'mat_pal_plastic', c, r=.003, seg=1); p.quad(0, -d / 2 - .0006, h / 2, w - .006, h - .006, f'toybox_{i}', 'mat_prints_gloss')
    if i in (2, 5): p.quad(0, d / 2 + .0006, h / 2, w - .006, h - .006, f'toybox_{i}', 'mat_prints_gloss', face='y')
for i in range(1, 7): prop(f'toybox_{i}')(lambda p, i=i: toybox(p, i))
def echo(p, s=1.0, sit=False):
    """Little Echo, h = .34 m: yellow dress, daffodil brooch, auburn buns"""
    with p.at(sc=s):
        for sx in (-1, 1): p.tube([(sx * .025, 0, .0), (sx * .025, 0, .1)], .014, 'mat_pal_plastic', 'skin', 10); p.ball(sx * .025, -.008, .012, .02, 'mat_pal_gloss', 'red', sc=(.9, 1.5, .7), seg=10, rings=6); p.cyl(sx * .025, 0, .028, .0165, .02, 'mat_pal_matte', 'white', seg=10)
        p.lathe(0, 0, .07, [(.0, .01), (.074, 0), (.078, .006), (.068, .035), (.045, .075), (.032, .105), (.036, .125), (.03, .14), (.012, .148), (0, .148)], 'mat_fabric_mustard', seg=22, fn=lambda a, i: 1 + (.07 * sin(7 * a) if i in (1, 2, 3) else 0)); p.torus(0, 0, .176, .034, .006, 'mat_pal_matte', 'white', 16, 6); p.torus(0, 0, .217, .017, .007, 'mat_pal_matte', 'white', 14, 6)
        for sx in (-1, 1): p.ball(sx * .038, 0, .197, .017, 'mat_fabric_mustard', seg=10, rings=6); p.tube(cr([(sx * .04, 0, .195), (sx * .062, -.012, .165), (sx * .06, -.035, .14)], 3), .0095, 'mat_pal_plastic', 'skin', 8); p.ball(sx * .06, -.039, .136, .0125, 'mat_pal_plastic', 'skin', seg=8, rings=6)
        for k in range(6): a = k * pi / 3; p.ball(.012 * cos(a) - .018, -.034, .2 + .012 * sin(a), .0065, 'mat_pal_plastic', 'yellow', sc=(1, .4, 1), seg=6, rings=4)
        p.cyl(-.018, -.034, .2, .005, .007, 'mat_pal_plastic', 'orange', seg=8, axis='y'); p.cyl(0, -.029, .165, .009, .006, 'mat_pal_plastic', 'red', seg=12, axis='y')
        p.ball(0, 0, .272, .062, 'mat_pal_plastic', 'skin', sc=(1, .92, .96), seg=20, rings=12); p.ball(0, .006, .28, .066, 'mat_pal_plastic', 'terracotta', sc=(1.0, .95, .97), seg=20, rings=8, z0=.12); p.ball(0, .016, .268, .063, 'mat_pal_plastic', 'terracotta', sc=(1.02, .9, 1.0), seg=16, rings=10)
        for i in range(5): p.ball(-.034 + i * .017, -.045 + abs(i - 2) * .006, .309 - abs(i - 2) * .002, .014, 'mat_pal_plastic', 'terracotta', sc=(.8, .6, 1.3), seg=8, rings=6)
        for sx in (-1, 1):
            p.ball(sx * .066, .008, .30, .026, 'mat_pal_plastic', 'terracotta', seg=12, rings=8); p.torus(sx * .055, .006, .293, .013, .005, 'mat_pal_matte', 'red', 10, 5, axis='x')
            p.ball(sx * .024, -.051, .272, .0135, 'mat_pal_gloss', 'white', sc=(1, .5, 1.25), seg=12, rings=8); p.ball(sx * .024, -.0565, .271, .0088, 'mat_pal_gloss', 'blue', sc=(1, .4, 1.15), seg=10, rings=6); p.ball(sx * .024, -.0595, .271, .0045, 'mat_pal_gloss', 'black', sc=(1, .4, 1.1), seg=8, rings=5); p.ball(sx * .036, -.0475, .25, .0095, 'mat_pal_matte', 'pink', sc=(1, .35, .7), seg=8, rings=5)
        p.tube([(-.011, -.056, .243), (-.005, -.0575, .2395), (.005, -.0575, .2395), (.011, -.056, .243)], .0022, 'mat_pal_gloss', 'red', 6); p.ball(0, -.0585, .256, .0045, 'mat_pal_plastic', 'skin', seg=6, rings=4)
@prop('echo_doll')
def _(p):
    W, D, H = .26, .17, .42
    for x in (-W / 2, W / 2): p.box(x, 0, 0, .004, D, H, 'mat_pal_plastic', 'pink', r=.001, seg=1)
    p.box(0, 0, 0, W, D, .008, 'mat_pal_plastic', 'magenta', r=.001, seg=1); p.box(0, 0, H - .004, W, D, .006, 'mat_pal_plastic', 'magenta', r=.001, seg=1); p.box(0, D / 2, 0, W, .004, H, 'mat_pal_plastic', 'lilac', r=.001, seg=1)
    F = -D / 2; p.quad(0, F - .001, H * .885, W, H * .23, 'toybox_4', 'mat_prints_gloss', crop=(0, .68, 1, 1)); p.quad(0, F - .001, .035, W, .07, 'toybox_4', 'mat_prints_gloss', crop=(0, 0, 1, .19))
    for x in (-W / 2 + .012, W / 2 - .012): p.box(x, F, .06, .024, .003, H * .72, 'mat_pal_plastic', 'pink', r=.0005, seg=1)
    p.box(0, F + .002, .07, W - .05, .002, H * .70, 'mat_plastic_clear', r=0)
    with p.at(0, .012, .01): echo(p, 1.0)
    p.box(0, .05, .008, W - .02, .05, .012, 'mat_carton', r=.002)
prop('echo_doll_loose')(lambda p: echo(p, 1.0))
@prop('castle')
def _(p):
    """toy castle hideout, front = -Y with an arched doorway; hollow, player hides inside"""
    W, D, T = 2.7, 2.1, .12; pk, rd = ('mat_pal_plastic', 'pink'), ('mat_pal_plastic', 'magenta')
    arch = [(-W / 2 + .1, 0), (-W / 2 + .1, 1.5), (W / 2 - .1, 1.5), (W / 2 - .1, 0), (.42, 0), (.42, .85)] + [(.42 * cos(rad(a)), .85 + .42 * sin(rad(a))) for a in range(15, 180, 15)] + [(-.42, .85), (-.42, 0)]
    p.prism(0, -D / 2, 0, arch, T, *pk, r=.02, seg=2); p.box(0, D / 2, 0, W - .2, T, 1.5, *pk, r=.02)
    for sx in (-1, 1): p.box(sx * (W / 2 - .1), 0, 0, T, D, 1.5, *pk, r=.02)
    p.tube([(-.42, -D / 2 - .06, 0), (-.42, -D / 2 - .06, .85)] + [(-.42 * cos(rad(a)), -D / 2 - .06, .85 + .42 * sin(rad(a))) for a in range(15, 180, 15)] + [(.42, -D / 2 - .06, .85), (.42, -D / 2 - .06, 0)], .05, 'mat_pal_plastic', 'yellow', 8)
    n = 7
    for i in range(n): x = -W / 2 + .32 + i * (W - .64) / (n - 1); p.box(x, -D / 2, 1.48, .22, T + .04, .2, *rd, r=.02); p.box(x, D / 2, 1.48, .22, T + .04, .2, *rd, r=.02)
    for sx in (-1, 1):
        for i in range(4): p.box(sx * (W / 2 - .1), -.62 + i * .41, 1.48, T + .04, .22, .2, *rd, r=.02)
        for sy in (-1, 1):
            x, y = sx * (W / 2 - .1), sy * D / 2; h = 2.0 if sy > 0 else 1.75
            p.lathe(x, y, 0, [(0, 0), (.30, 0), (.31, .02), (.31, .1), (.27, .13), (.26, h - .12), (.31, h - .06), (.32, h), (.30, h + .02), (0, h + .02)], *pk, seg=20); p.lathe(x, y, h + .02, [(.0, 0), (.36, 0), (.36, .03), (.22, .28), (.09, .55), (.02, .68), (0, .69)], 'mat_pal_plastic', 'purple' if sy > 0 else 'teal', 20); p.ball(x, y, h + .73, .04, 'mat_pal_gloss', 'yellow')
            for k in range(3): p.box(x + sx * 0, y - .262 if sy < 0 else y + .262, .5 + k * .42, .11, .02, .2, 'mat_pal_matte', 'plum', r=.03) if k < 3 and h - .3 > .5 + k * .42 else None
    p.box(0, -D / 2 - .068, 1.23 + .12, .9, .02, .001, *pk, r=0) if 0 else None
    for x, z, w, c in ((-.85, .35, .3, 'lilac'), (-.8, .95, .34, 'lilac'), (.85, .2, .3, 'lilac'), (.78, .72, .34, 'lilac'), (.9, 1.2, .26, 'lilac'), (-.95, 1.24, .22, 'lilac')): p.box(x, -D / 2 - T / 2, z, w, .02, .16, 'mat_pal_plastic', c, r=.01)
    with p.at(0, -D / 2 - T / 2 - .01, 1.33): [p.ball(.09 * cos(a), 0, .09 * sin(a), .035, 'mat_pal_gloss', 'yellow', sc=(1, .4, 1), seg=8, rings=5) for a in (i * pi / 2.5 for i in range(5))]; p.ball(0, 0, 0, .06, 'mat_pal_gloss', 'orange', sc=(1, .4, 1), seg=12, rings=6)
    p.box(0, 0, 0, W - .3, D - .1, .02, 'mat_plush_purple', r=.005); [p.box(x, .55, .02, .5, .42, .12, m, r=.05, seg=3) for x, m in ((-.6, 'mat_fabric_mustard'), (.3, 'mat_fabric_teal'))]
    for i in range(9): a = i / 8; p.ball(-W / 2 + .25 + a * (W - .5), -D / 2 + .07, 1.42 - .12 * sin(pi * a * 3) ** 2, .022, 'emi_warm', seg=8, rings=6)
    for c in ((0, D / 2, 0, W, .16, 1.6), (-W / 2 + .1, 0, 0, .16, D, 1.6), (W / 2 - .1, 0, 0, .16, D, 1.6), (-.86, -D / 2, 0, .88, .16, 1.6), (.86, -D / 2, 0, .88, .16, 1.6), (0, -D / 2, 1.28, .9, .16, .3)): p.col(*c)
@prop('windup_robot')
def _(p):
    p.box(0, 0, .055, .10, .07, .10, 'mat_pal_metal', 'teal', r=.01); p.box(0, 0, .163, .075, .06, .055, 'mat_pal_metal', 'red', r=.01); p.box(0, -.036, .08, .06, .004, .04, 'mat_pal_plastic', 'black', r=.004); [p.cyl(-.018 + i * .018, -.038, .1, .006, .004, 'mat_pal_gloss', ['green', 'yellow', 'orange'][i], seg=8, axis='y') for i in range(3)]
    for sx in (-1, 1): p.cyl(sx * .018, -.03, .193, .010, .006, 'mat_pal_gloss', 'yellow', seg=12, axis='y'); p.box(sx * .028, -.008, 0, .038, .07, .058, 'mat_pal_metal', 'steel', r=.008); p.box(sx * .062, -.005, .07, .02, .03, .07, 'mat_pal_metal', 'steel', r=.007); p.torus(sx * .062, -.014, .062, .012, .004, 'mat_pal_metal', 'red', 10, 5, axis='y', a0=-60, a1=240)
    p.bar((0, 0, .218), (0, 0, .24), .003, 'mat_pal_metal', 'steel'); p.ball(0, 0, .243, .007, 'mat_pal_gloss', 'red', seg=8, rings=6)
    with p.part('key', (0, .036, .11)): p.bar((0, .034, .11), (0, .062, .11), .004, 'mat_pal_metal', 'brass'); [p.torus(sx * .015, .062, .11, .011, .004, 'mat_pal_metal', 'brass', 12, 6, axis='x' if 0 else 'y') for sx in (-1, 1)]
@prop('windup_duck')
def _(p):
    p.ball(0, .005, .05, .045, 'mat_pal_gloss', 'yellow', sc=(.85, 1.25, .85), seg=16, rings=10); p.ball(0, -.03, .105, .032, 'mat_pal_gloss', 'yellow', seg=14, rings=9); p.ball(0, -.066, .1, .014, 'mat_pal_gloss', 'orange', sc=(1.2, 1.1, .5), seg=10, rings=6); [p.ball(sx * .014, -.055, .113, .006, 'mat_pal_gloss', 'black', seg=6, rings=5) for sx in (-1, 1)]
    for sx in (-1, 1): p.ball(sx * .038, .01, .055, .03, 'mat_pal_gloss', 'amber', sc=(.3, 1.1, .7), seg=10, rings=6); p.box(sx * .02, -.012, 0, .026, .05, .008, 'mat_pal_plastic', 'orange', r=.003)
    with p.part('key', (0, .06, .055)): p.bar((0, .055, .055), (0, .085, .055), .003, 'mat_pal_metal', 'steel'); [p.torus(sx * .011, .085, .055, .008, .003, 'mat_pal_metal', 'steel', 10, 5, axis='y') for sx in (-1, 1)]
@prop('toy_train')
def _(p):
    def wheels(y0, n, c): [p.cyl(sx * .033 - (.004 if sx < 0 else -.0), y0 + i * .05, .018, .018, .008, 'mat_pal_plastic', c, seg=12, axis='x', bev=.002) for sx in (-1, 1) for i in range(n)]
    p.box(0, -.10, .02, .06, .17, .02, 'mat_pal_plastic', 'red', r=.005); p.cyl(0, -.09 + .06, .065, .026, .10, 'mat_pal_plastic', 'blue', seg=16, axis='y'); p.box(0, -.04, .035, .06, .06, .075, 'mat_pal_plastic', 'red', r=.006); p.box(0, -.04, .11, .072, .075, .01, 'mat_pal_plastic', 'yellow', r=.004); p.cyl(0, -.11, .085, .009, .035, 'mat_pal_plastic', 'yellow', r2=.014, seg=12); p.ball(0, -.135, .065, .015, 'mat_pal_gloss', 'yellow', seg=10, rings=6); wheels(-.155, 3, 'black')
    for k, c in ((0, 'green'), (1, 'orange')): y = .07 + k * .15; p.box(0, y, .02, .055, .12, .012, 'mat_pal_plastic', c, r=.004); p.box(0, y, .03, .055, .12, .035, 'mat_pal_plastic', c, r=.004); [p.ball((-1) ** i * .012, y - .04 + i * .027, .07, .015, 'mat_pal_gloss', ['red', 'yellow', 'sky', 'pink'][i], seg=8, rings=6) for i in range(4)]; wheels(y - .035, 2, 'black'); p.bar((0, y - .085, .026), (0, y - .055, .026), .003, 'mat_pal_metal', 'steel')
@prop('blocks_pile')
def _(p):
    r = random.Random(3); cs = ['red', 'blue', 'yellow', 'green', 'orange', 'purple', 'sky', 'pink']
    for i in range(16):
        s = .055; lv = 0 if i < 10 else 1 if i < 14 else 2; a = i * 2.4; q = [.05 + .013 * i, .02 + .02 * (i - 9), .01 * (i - 13)][lv]
        with p.at(q * cos(a) * 1.4, q * sin(a) * 1.2, lv * (s + .001), rz=r.random() * 90): p.box(0, 0, 0, s, s, s, 'mat_pal_plastic', cs[i % 8], r=.006); p.box(0, 0, s - .0005, s * .6, s * .6, .002, 'mat_pal_plastic', 'cream', r=.001, seg=1); p.box(0, -s / 2 - .0005, s * .2, s * .6, .002, s * .6, 'mat_pal_plastic', 'cream', r=.001, seg=1)
@prop('beach_ball')
def _(p):
    cs = ['red', 'white', 'blue', 'white', 'yellow', 'white']
    for i in range(6): p.lathe(0, 0, .16, [(.16 * cos(a), .16 * sin(a)) if abs(abs(a) - pi / 2) > .01 else (0, .16 * sin(a)) for a in (-pi / 2 + pi * k / 10 for k in range(11))], 'mat_pal_gloss', cs[i], 4, a0=i * 60, a1=i * 60 + 60)
@prop('balloons')
def _(p):
    p.box(0, 0, 0, .1, .1, .06, 'mat_pal_gloss', 'magenta', r=.012); r = random.Random(4)
    for i, c in enumerate(('red', 'yellow', 'sky', 'pink', 'orange')):
        a = i * 1.256; x, y, z = .22 * cos(a), .22 * sin(a), 1.75 + .2 * (i % 3); p.lathe(x, y, z, [(0, -.2), (.018, -.195), (.012, -.18), (.03, -.165), (.1, -.09), (.14, 0), (.135, .07), (.09, .135), (.03, .16), (0, .162)], 'mat_pal_gloss', c, 16); p.tube(cr([(0, 0, .06), (x * .2, y * .2, .7), (x, y, z - .2)], 5), .0016, 'mat_pal_matte', 'white', 4)
@prop('peeky_standee')
def _(p):
    import mats
    r = lambda s, z: s
    pts = [(-.34, .0), (-.42, .25), (-.40, .75), (-.33, 1.15), (-.30, 1.42), (-.2, 1.62), (0, 1.7), (.2, 1.62), (.30, 1.42), (.33, 1.15), (.40, .75), (.42, .25), (.34, 0)]; pp = [(v.x, v.y) for v in cr([(a, b, 0) for a, b in pts], 4)]
    p.prism(0, 0, .02, pp, .018, 'mat_pal_matte', 'mustard', r=0); p.prism(0, -.011, .2, [(.27 * cos(rad(a)), .33 + .36 * sin(rad(a))) for a in range(0, 360, 15)], .006, 'mat_pal_matte', 'cream', r=0)
    for sx in (-1, 1):
        for q, (rr, c) in enumerate(((.125, 'grey'), (.112, 'black'), (.075, 'navy'), (.03, 'red'))): p.cyl(sx * .14, -.010 - q * .002, 1.36, rr, .002, 'mat_pal_gloss', c, seg=20, bev=0, axis='y')
        p.cyl(sx * .14 - .04, -.0185, 1.41, .025, .002, 'mat_pal_gloss', 'white', seg=12, bev=0, axis='y')
    m = [(-.25 + .5 * i / 14) for i in range(15)]; p.tube([(x, -.012, 1.02 + 1.6 * x * x) for x in m], .01, 'mat_pal_matte', 'brown', 6); [p.bar((x, -.012, .99 + 1.6 * x * x), (x, -.012, 1.05 + 1.6 * x * x), .006, 'mat_pal_matte', 'brown', 5) for x in m[1:-1:2]]
    p.box(0, .16, 0, .5, .34, .02, 'mat_carton', r=.002); p.prism(0, .1, .01, [(-.05, 0), (.17, 0), (-.05, .9)], .012, 'mat_carton', r=0, axis='x')
    p.box(0, -.03, .02, .8, .02, .17, 'mat_pal_plastic', 'red', r=.006); p.quad(0, -.041, .105, .76, .15, 'toybox_1', crop=(0, 0, 1, .12))
def goods(p, kinds, r, x0, x1, y, z, front):
    x = x0
    while True:
        k = r.choice(kinds); w = {1: .24, 2: .24, 3: .34, 4: .22, 5: .26, 6: .2, 'a': .24, 'k': .24, 'r': .12, 'b': .2}[k]
        if x + w > x1: break
        with p.at(x + w / 2, y, z, rz=(0 if front else 180) + r.uniform(-6, 6)):
            if k == 'a': animal_lo(p, *r.choice([('bunny', 'pink', 'white'), ('bear', 'brown', 'cream'), ('elephant', 'blue', 'white'), ('bear', 'purple', 'white'), ('bunny', 'green', 'cream')]), .2)
            elif k == 'k': peeky(p, .2, 0, sit=True)
            elif k == 'b': p.lathe(0, 0, 0, [(0, 0), (.05, .01), (.085, .05), (.095, .095), (.085, .14), (.05, .18), (0, .19)], 'mat_pal_gloss', r.choice(['red', 'blue', 'yellow', 'green']), 12)
            elif k == 'r': p.box(0, 0, 0, .08, .06, .1, 'mat_pal_metal', r.choice(['teal', 'red', 'gold']), r=.01); p.box(0, 0, .1, .06, .05, .05, 'mat_pal_metal', 'steel', r=.008)
            else:
                toybox(p, k)
        x += w + r.uniform(.01, .05)
def toy_shelf(p, seed, wall, col, mixes):
    W, H = 1.6, 1.95 if wall else 1.5; D = .42 if wall else .84; r = random.Random(seed); p.box(0, 0, 0, W, D, .12, 'mat_pal_plastic', col, r=.01); p.box(0, D / 2 - .02 if wall else 0, .12, W, .03, H - .12, 'mat_pal_plastic', 'cream', r=.004)
    for sx in (-1, 1): p.box(sx * (W / 2 - .015), 0, 0, .04, D + .01, H, 'mat_pal_plastic', col, r=.014)
    lv = (.12, .52, .92, 1.32) if wall else (.12, .55, .98)
    for i, z in enumerate(lv):
        for front in ((1,) if wall else (1, 0)):
            y = (-.02 if wall else (-.215 if front else .215)); dd = D - .04 if wall else D / 2 - .02
            if i: p.box(0, y, z - .025, W - .06, dd, .025, 'mat_pal_plastic', 'white', r=.004)
            p.box(0, y - (dd / 2 + .003) * (1 if front else -1), z - .035, W - .06, .012, .04, 'mat_pal_plastic', 'red' if i % 2 else 'yellow', r=.003); goods(p, mixes[(i + front) % len(mixes)], r, -W / 2 + .05, W / 2 - .05, y - .06 * (1 if front else -1), z, front)
    p.box(0, 0 if not wall else D / 2 - .1, H, W, .10 if not wall else .2, .1, 'mat_pal_plastic', col, r=.02)
prop('shelf_toys_a', sharp=50)(lambda p: toy_shelf(p, 1, True, 'blue', [(1, 2, 5), ('a', 'k', 'a'), (2, 3), (5, 6, 1)])); prop('shelf_toys_b', sharp=50)(lambda p: toy_shelf(p, 5, True, 'red', [(3, 6), (4, 4, 6), ('a', 'k', 'b'), (1, 2, 5)])); prop('shelf_toys_echo', sharp=50)(lambda p: toy_shelf(p, 8, True, 'magenta', [(4,), (4, 'a'), (4,), (4, 6)])); prop('gondola_toys', sharp=50)(lambda p: toy_shelf(p, 3, False, 'green', [(1, 5, 3), (2, 6, 'b', 'r'), ('k', 'a')]))
@prop('ball_bin')
def _(p):
    r = random.Random(2); p.torus(0, 0, .02, .33, .012, 'mat_pal_metal', 'steel', 24, 6); p.torus(0, 0, .45, .36, .012, 'mat_pal_metal', 'steel', 24, 6); p.torus(0, 0, .8, .38, .014, 'mat_pal_metal', 'steel', 24, 6); p.cyl(0, 0, .015, .33, .015, 'mat_pal_metal', 'steel', seg=24)
    for i in range(20): a = i * 2 * pi / 20; p.bar((.33 * cos(a), .33 * sin(a), .02), (.38 * cos(a), .38 * sin(a), .8), .006, 'mat_pal_metal', 'steel', 5)
    for i in range(22): lv = i // 7; a = i * .9 + lv; q = [.21, .21, .2, .08][min(3, lv)]; p.ball(q * cos(a), q * sin(a), .14 + lv * .2 + .02 * (i % 2), .11, 'mat_pal_gloss', ['red', 'blue', 'yellow', 'green', 'pink', 'orange'][i % 6], seg=12, rings=8)
@prop('rocking_horse')
def _(p):
    R = 1.1
    for sx in (-1, 1): p.tube([(sx * .17, R * sin(rad(a)), R - R * cos(rad(a)) + .025) for a in range(-32, 33, 8)], .024, 'mat_pal_plastic', 'red', 8, sx=1.2); [p.bar((sx * .17, y, .06), (sx * .10, y * .72, .52), .026, 'mat_wood_light', r2=0) if 0 else p.bar((sx * .17, y, .09), (sx * .10, y * .72, .52), .026, 'mat_wood_light') for y in (-.34, .34)]
    [p.bar((-.17, y, .10), (.17, y, .10), .018, 'mat_wood_light') for y in (-.3, .3)]
    p.ball(0, 0, .58, .16, 'mat_plush_white', sc=(.85, 2.1, .9), seg=16, rings=10); p.tube(cr([(0, -.24, .62), (0, -.36, .80), (0, -.40, .95)], 4), [.13, .125, .12, .115, .11, .105, .10, .095, .09], 'mat_plush_white', seg=12); p.ball(0, -.48, .97, .095, 'mat_plush_white', sc=(.8, 1.6, .85), seg=12, rings=8)
    for i in range(6): p.ball(0, -.24 - i * .028, .74 + i * .058, .05, 'mat_plush_brown', sc=(.7, 1.2, 1.1), seg=8, rings=6)
    for sx in (-1, 1): p.ball(sx * .07, -.46, 1.0, .018, 'mat_pal_gloss', 'black', seg=8, rings=6); p.lathe(sx * .055, -.37, 1.03, [(0, 0), (.026, 0), (.02, .05), (0, .09)], 'mat_plush_white', seg=8)
    p.tube(cr([(0, .32, .62), (0, .44, .6), (0, .48, .42)], 4), [.03, .04, .05, .055, .055, .05, .045, .035, .02], 'mat_plush_brown', seg=8); p.ball(0, .03, .70, .12, 'mat_leather_red', sc=(1, 1.3, .45), seg=14, rings=8); p.bar((-.2, -.36, .86), (.2, -.36, .86), .016, 'mat_wood_light')
@prop('counter_toys')
def _(p):
    p.box(0, 0, 0, 2.2, .6, .1, 'mat_pal_plastic', 'purple', r=.01); p.box(0, 0, .1, 2.2, .6, .8, 'mat_pal_plastic', 'sky', r=.04, seg=3); p.box(0, 0, .9, 2.28, .7, .06, 'mat_pal_plastic', 'yellow', r=.025, seg=3)
    for i, c in enumerate(('red', 'yellow', 'green', 'orange', 'pink')):
        x = -.86 + i * .43; p.cyl(x, -.3, .5, .15, .025, 'mat_pal_plastic', 'white', seg=24, axis='y'); p.cyl(x, -.32, .5, .125, .02, 'mat_pal_plastic', c, seg=24, axis='y')
    p.lathe(.75, 0, .96, [(0, 0), (.08, 0), (.09, .02), (.1, .16), (.095, .2), (.09, .2), (0, .2)], 'mat_plastic_clear', seg=18); [p.ball(.75 + .055 * cos(i * 2.4) * (i % 3) / 2, .055 * sin(i * 2.4) * (i % 3) / 2, .985 + .012 * i, .02, 'mat_pal_gloss', ['red', 'yellow', 'green', 'sky', 'pink'][i % 5], seg=8, rings=5) for i in range(14)]
