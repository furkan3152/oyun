"""East Wing: a street of the mall that was closed for a renovation nobody finished. Swept floors, watered plants, sheets over the seats, a salon, a portrait studio, a pet shop, a travel agency, a dry fountain and a long table laid for eight."""
from w2_home_kit import *
from w2_home import sheeted, plate_set, valance, OAK, PINE, WAL, BEECH, WHT, LW, crt
SH = 'mat_w2h_sheet'
def bench_shape(q):
    [bx(q, x, 0, .02, .08, .60, .40, STEEL, 'gunmetal', r=.01) for x in (-.72, .72)]; puff(q, 0, -.02, .42, 1.72, .56, .08, OAK, r=.02, n=5, crown=0)
    with q.at(0, .26, .48, rx=-10): puff(q, 0, 0, 0, 1.72, .06, .42, OAK, r=.02, n=5, crown=0)
    [q.ball(x, .02, .86, .11, MT, 'grey', seg=12, rings=8) for x in ()]
@prop('bench_sheeted')
def _(p):
    """mall bench under a dust sheet that reaches the floor on three sides; hiding place: under the sheet, beside the bench end. A label in a neat hand: EW 1-8"""
    sheeted(p, bench_shape, 2.95, 2.35, 1.0, 62, 50, 2600, 66); q = p.parts[p.name]; card(p, 'w2_sheetlabel', .52, -.405, .56, .10, mat='mat_w2h_paper') if 0 else None; p.col(0, .0, 0, 1.75, .62, .5); p.col(0, .30, .5, 1.75, .14, .42)
@prop('tall_sheeted')
def _(p):
    """something tall under a sheet: a planter with a dead tree, says the plan. The sheet (part `sheet`) can be lifted; the thing under it is a clothes tree with a hat"""
    p.lathe(0, 0, 0, [(0, 0), (.24, 0), (.25, .02), (.24, .045), (.06, .07), (.03, .10), (0, .10)], STEEL, 'gunmetal', 22); p.cyl(0, 0, .08, .021, 1.72, STEEL, 'gunmetal', seg=10); p.ball(0, 0, 1.82, .045, STEEL, 'brass', seg=12, rings=8)
    arms = lambda q, m, c: [q.tube(cr([(0, 0, z), (.12 * cos(a), .12 * sin(a), z + .02), (.23 * cos(a), .23 * sin(a), z + .10), (.25 * cos(a), .25 * sin(a), z + .15)], 4), .011, m, c, 6) for z, k in ((1.58, 0), (1.28, .8)) for a in (k, k + 2.09, k + 4.19)]
    arms(p, STEEL, 'gunmetal')
    with p.part('sheet', pivot=(0, 0, 1.86)):
        drape(p, 0, 0, 1.92, 3.3, 3.3, SH, 58, 58, 3000, 120, uv='1', stiff=8, bend=.6, thick=.012, hem=.010, mass=.35, sm=5, rz=20, col_extra=lambda q: (q.ball(0, 0, 1.76, .115, MT, 'grey', sc=(1, 1, 1.1), seg=14, rings=9), q.lathe(0, 0, 1.18, [(0, 0), (.20, 0), (.245, .12), (.235, .26), (.10, .37), (0, .40)], MT, 'grey', 16, sq=.72), arms(q, MT, 'grey'), [q.ball(.25 * cos(a), .25 * sin(a), z, .055, MT, 'grey', seg=10, rings=6) for z, k in ((1.72, 0), (1.42, .8)) for a in (k, k + 2.09, k + 4.19)], q.lathe(0, 0, .0, [(0, 0), (.30, 0), (.22, .6), (.20, 1.2), (0, 1.25)], MT, 'grey', 16)))
    p.col(0, 0, 0, .3, .3, 1.8)
@prop('table_long')
def _(p):
    """the table by the dry fountain, laid for eight: four and four, one linen cloth, eight plates. Seven are chipped and eaten from; the eighth (Unity local x -1.15, z -.35) is clean and polished, its napkin folded into a fan. Crackers for the eighth plate are placed separately"""
    W, D, H = 3.16, .96, .735; [bx(p, sx * (W / 2 - .16), sy * (D / 2 - .12), 0, .07, .07, H - .06, 'mat_wood_raw', r=.006, grain=2) for sx in (-1, 0, 1) for sy in (-1, 1)]; [bx(p, 0, s * (D / 2 - .12), H - .11, W - .3, .03, .07, 'mat_wood_raw', r=.003) for s in (-1, 1)]; p.box(0, 0, H - .035, W, D, .032, 'mat_wood_raw', r=.005, seg=1, grain=0)
    drape(p, 0, 0, H + .02, W + .50, D + .52, 'mat_w2h_linen_oat', 72, 30, 2300, 66, stiff=7, bend=.18, thick=.006, hem=.010, sm=1, mass=.3, grow=.035, col_extra=lambda q: q.box(0, 0, H - .06, W + .022, D + .022, .064, MT, 'white', r=.012, seg=2))
    X = (-1.10, -.35, .40, 1.15); r = random.Random(7); z = H + .0125
    for x in X:
        for s in (-1, 1):
            eighth = x == 1.15 and s == 1
            with p.at(x + (0 if eighth else r.uniform(-.012, .012)), s * (.35 if eighth else .345), z, rz=(180 if s > 0 else 0) + (0 if eighth else r.uniform(-7, 7))):
                R_ = .125; p.lathe(0, 0, 0, [(0, .004), (R_ * .60, .003), (R_ * .64, .007), (R_, .020), (R_ * .985, .0235), (R_ * .66, .011), (0, .008)], GL, 'white' if eighth else 'bone', 18)
                for q, w in ((-1, .020), (1, .015)): dx = q * (R_ + .025); a = 0 if eighth else r.uniform(-9, 9); [p.at(dx, .0, 0, rz=a).__enter__(), bx(p, 0, -.02, 0, .008, .11, .0022, STEEL, 'steel', r=0), bx(p, 0, .055, .0004, w, .05, .0022, STEEL, 'steel', r=0), p.stack and p.__setattr__('M', p.stack.pop())]
                if eighth: [p.prism(0, .0 + .004 * k, .011, [(-.055 + .02 * k, 0), (.055 - .02 * k, 0), (.075 - .03 * k, .075), (0, .105 - .01 * k), (-.075 + .03 * k, .075)], .006, LW, r=.002, seg=1) for k in range(3)]
                else: p.box(R_ + .085, .0, 0, .085, .13, .010, 'mat_w2h_linen_' + r.choice(('white', 'grey')), r=.004, seg=1); [p.ball(r.uniform(-.05, .05), r.uniform(-.05, .05), .011, r.uniform(.002, .005), MT, 'bread', seg=5, rings=3) for _ in range(4)]
                p.lathe(-.12 if s < 0 else .12, .155, 0, [(0, .002), (.030, 0), (.033, .09), (.031, .09), (.028, .006), (0, .006)], 'mat_pane', seg=12)
    p.lathe(0, 0, z, [(0, 0), (.055, 0), (.075, .05), (.06, .12), (.038, .17), (.045, .20), (.040, .20), (.034, .17), (0, .165)], GL, 'bone', 18)
    for i in range(7): a = i * .9; q = cr([(0, 0, z + .16), (.03 * cos(a), .03 * sin(a), z + .27), (.075 * cos(a), .075 * sin(a), z + .345 + .02 * (i % 3)), (.115 * cos(a), .115 * sin(a), z + .33 + .02 * (i % 3))], 3); p.tube(q, .0022, 'mat_pal_leaf', 'olive', 4); p.lathe(.118 * cos(a), .118 * sin(a), z + .315 + .02 * (i % 3), [(0, .0), (.012, .004), (.026, .010), (.010, .012), (.013, .030), (.009, .031), (0, .015)], MT, 'mustard', 8)
    p.col(0, 0, H - .06, W, D, .07); [p.col(sx * (W / 2 - .16), sy * (D / 2 - .12), 0, .08, .08, H - .06) for sx in (-1, 1) for sy in (-1, 1)]
# ================================================================== the dry fountain
def tile_poly(p, P, z0, z1, mat, **k):
    pass
@prop('fountain_rim', recenter=False)
def _(p):
    """one side of the octagonal basin (radius 2.2 m to the middle of the wall): terrazzo coping to sit on, small tiles, mitred ends so that eight close without a gap. Lime shows how high the water stood"""
    R = 2.2; T_ = .35; H = .46; t = math.tan(pi / 8); yo, yi = -T_ / 2, T_ / 2; wo, wi = (R + T_ / 2) * t, (R - T_ / 2) * t
    def slab(y0, y1, z0, z1, mat, col=None, ends=True):
        a, b = (R - y0) * t, (R - y1) * t; vs = [(-a, y0, z0), (a, y0, z0), (b, y1, z0), (-b, y1, z0), (-a, y0, z1), (a, y0, z1), (b, y1, z1), (-b, y1, z1)]; p.add(vs, [[0, 1, 5, 4], [2, 3, 7, 6], [4, 5, 6, 7]] + ([[1, 2, 6, 5], [3, 0, 4, 7]] if ends else []), mat, col, grain=0)
    slab(yo + .035, yi - .02, 0, H - .055, 'mat_w2h_mosaic'); slab(yo + .012, yo + .05, 0, .07, 'mat_angel_stone')
    P = [(yo, H - .055), (yo, H - .012), (yo + .012, H), (yi - .012, H), (yi, H - .012), (yi, H - .055)]; vs = []
    for y, z in P: q = (R - y) * t; vs += [(-q, y, z), (q, y, z)]
    p.add(vs, [[2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2] for i in range(5)] + [[1, 0, 10, 11]] + [[0, 2, 4, 6, 8, 10], [11, 9, 7, 5, 3, 1]], 'mat_angel_stone', grain=0)
    p.grid(lambda u, v: ((u - .5) * 2 * ((R - yi + .021) * t - .01), yi - .019, .13 + .035 * v + .006 * nz((u * 9, 0, 0), 1)), 16, 1, MT, 'bone', flip=True)
    r = random.Random(4); [p.cyl(r.uniform(-.6, .6), r.uniform(yo + .06, yi - .06), H, .010, .0016, STEEL, r.choice(('copper', 'steel')), seg=9, bev=0) for _ in range(3)]
    p.extra['true_width_outer_inner'] = [round(2 * wo, 3), round(2 * wi, 3)]; p.col(0, 0, 0, 2 * wi + .12, T_, H)
@prop('fountain_floor', recenter=False)
def _(p):
    """floor of the basin: small tiles falling to a drain, coins in the lime, leaves of the one plant that is still watered. Lies inside the eight rims"""
    R = 2.05 / cos(pi / 8); n = 8; A = [(R * cos(pi / 8 + i * pi / 4), R * sin(pi / 8 + i * pi / 4)) for i in range(n)]; vs = [(x * k, y * k, h) for k, h in ((1, .055), (.55, .040), (.18, .028)) for x, y in A] + [(0, 0, .026)]; fs = [[j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i] for j in range(2) for i in range(n)] + [[2 * n + i, 2 * n + (i + 1) % n, 3 * n] for i in range(n)]
    p.add(vs, fs, 'mat_w2h_mosaic', uv=[(x * 2.0, y * 2.0) for x, y, _ in vs]); r = random.Random(9); hz = lambda x, y: .030 + .026 * min(1, max(0, (math.hypot(x, y) - .37) / 1.7))
    for i in range(46):
        a = r.uniform(0, 6.28); q = .5 + 1.35 * r.random() ** .7; x, y = q * cos(a), q * sin(a)
        with p.at(x, y, hz(x, y) + .004, rx=r.uniform(-4, 4), ry=r.uniform(-4, 4)): p.cyl(0, 0, 0, r.choice((.0095, .0105, .012)), .0018, STEEL, r.choice(('copper', 'copper', 'steel', 'grey')), seg=9, bev=0)
    for i in range(14):
        a = r.uniform(0, 6.28); q = 1.0 + .8 * r.random(); x, y = q * cos(a), q * sin(a)
        with p.at(x, y, hz(x, y) + .008, rz=r.uniform(0, 360), rx=r.uniform(-8, 8)): p.grid(lambda u, v: ((u - .5) * .11, (v - .5) * .045 * sin(pi * min(.98, max(.02, u))), .018 * (2 * u - 1) ** 2 + .006 * abs(2 * v - 1)), 5, 2, 'mat_pal_leaf', r.choice(('tan', 'brown', 'olive')))
    p.col(0, 0, 0, 3.7, 3.7, .05)
@prop('fountain_bowl')
def _(p):
    """two stone bowls on a stem; dry since 2019, the lime has kept the shape of the water. A brass spout, one bulrush of copper pipe where the pump was"""
    m = 'mat_angel_stone'; p.lathe(0, 0, 0, [(0, 0), (.30, 0), (.31, .03), (.30, .07), (.24, .09), (.22, .13), (.12, .20), (.095, .32), (.11, .44), (.15, .52), (.13, .56), (0, .56)], m, seg=26)
    flute = lambda a, i: 1 + .035 * abs(sin(a * 8)) * (1 if 1 <= i <= 4 else .3); p.lathe(0, 0, .54, [(0, 0), (.13, 0), (.28, .045), (.40, .12), (.435, .175), (.45, .19), (.44, .205), (.415, .20), (.38, .15), (.26, .085), (0, .065)], m, seg=48, fn=flute)
    p.lathe(0, 0, .60, [(0, 0), (.09, .0), (.07, .06), (.052, .20), (.06, .33), (.085, .38), (.07, .41), (0, .41)], m, seg=22); p.lathe(0, 0, 1.0, [(0, 0), (.08, 0), (.16, .03), (.235, .085), (.25, .115), (.24, .125), (.215, .115), (.15, .065), (0, .05)], m, seg=40, fn=flute); p.lathe(0, 0, 1.05, [(0, 0), (.055, 0), (.045, .06), (.06, .11), (.05, .16), (.03, .20), (.045, .25), (.052, .30), (.035, .345), (0, .36)], m, seg=18); p.lathe(0, 0, 1.40, [(0, 0), (.016, 0), (.012, .05), (.014, .09), (.008, .10), (0, .10)], STEEL, 'brass', 12)
    r = random.Random(3)
    PB = [(.448, .73), (.434, .712), (.40, .66), (.28, .585), (.13, .542)]; PT = [(.250, 1.112), (.234, 1.083), (.16, 1.03), (.082, 1.002)]
    def along(P_, t):
        k = t * (len(P_) - 1); i = min(len(P_) - 2, int(k)); f = k - i; return P_[i][0] * (1 - f) + P_[i + 1][0] * f, P_[i][1] * (1 - f) + P_[i + 1][1] * f
    for P_, n in ((PB, 22), (PT, 13)):   # lime where the water ran over the lip and back under it
        for i in range(n):
            a = i * 6.283 / n + r.uniform(-.1, .1); L = r.uniform(.2, .8); w = r.uniform(.008, .024)
            def run(u, v): q, z = along(P_, L * v); k = 1 + .035 * abs(sin(a * 8)); b = a + (u - .5) * w * 2 * (1 - .75 * v) / max(q, .1); return (q * k * 1.012 * cos(b), q * k * 1.012 * sin(b), z - .004)
            p.grid(run, 2, 6, MT, 'ivory', flip=True)
    p.lathe(0, 0, .618, [(.30, .055), (.33, .075), (.352, .09)], MT, 'bone', 32) if 0 else None; p.col(0, 0, 0, .62, .62, .55); p.col(0, 0, .55, .9, .9, .2); p.col(0, 0, .75, .5, .5, .7)
# ================================================================== salon Shear Delight
def salon_base(p, r=.27):
    p.lathe(0, 0, 0, [(0, 0), (r, 0), (r + .005, .010), (r - .01, .022), (.10, .045), (.055, .07), (.052, .10), (0, .10)], STEEL, 'steel', 28); p.cyl(0, 0, .09, .040, .20, STEEL, 'steel', seg=16); p.cyl(0, 0, .27, .055, .06, PL, 'black', seg=16)
@prop('salon_chair', recenter=False)
def _(p):
    """hydraulic chair, oxblood leatherette gone matt where people sat, a crack mended with tape; a cape folded over the back"""
    L = 'mat_w2h_vinyl'; salon_base(p); p.tube([(.05, .10, .20), (.05, .24, .16), (.05, .30, .17)], .010, STEEL, 'steel', 7); p.box(.05, .31, .155, .05, .06, .014, PL, 'black', r=.006, seg=1)
    puff(p, 0, -.02, .33, .52, .52, .125, L, r=.045, crown=.025, n=5, pipe=.005, dent=(0, 0, .02, .16)); bx(p, 0, -.02, .315, .44, .44, .02, STEEL, 'gunmetal')
    with p.at(0, .245, .47, rx=-9): puff(p, 0, 0, 0, .50, .085, .50, L, r=.038, crown=.0, n=5, bulge=.012, both=True, fn=lambda x, y, z: (x, y + .05 * (x / .25) ** 2 * -1, z + (.02 * (1 - (x / .25) ** 2) if z > .15 else 0))); p.box(0, .055, .02, .30, .012, .40, STEEL, 'steel', r=.004, seg=1)
    for s in (-1, 1): p.tube(cr([(s * .275, .20, .40), (s * .30, .19, .58), (s * .30, .12, .64), (s * .30, -.18, .64), (s * .29, -.235, .60), (s * .27, -.20, .40)], 4), .013, STEEL, 'steel', 8); p.box(s * .30, -.02, .645, .055, .32, .028, L, r=.012, seg=2)
    p.tube(cr([(-.13, -.22, .36), (-.13, -.36, .24), (-.12, -.42, .16)], 4), .012, STEEL, 'steel', 7); p.tube(cr([(.13, -.22, .36), (.13, -.36, .24), (.12, -.42, .16)], 4), .012, STEEL, 'steel', 7); p.box(0, -.425, .140, .34, .11, .016, STEEL, 'steel', r=.006, seg=1); [bx(p, 0, -.46 + i * .022, .156, .30, .008, .004, MT, 'black', r=0) for i in range(4)]
    with p.at(.10, -.05, .488, rz=24): bx(p, 0, 0, 0, .10, .024, .0012, MT, 'gunmetal', r=0)
    zt = .47 + .52; p.grid(lambda u, v: ((u - .5) * .40 + .01 * sin(v * 6), .245 + .0 + (.085 if v > .5 else -.004) + .09 * (zt - .47) * 1.0 * (1) + (-.055 if v < .5 else .0) * 1.0 + .010 * sin(u * 17) * abs(2 * v - 1) - .16 * (abs(2 * v - 1)) * .30 * 1, zt + .035 - .30 * abs(2 * v - 1) - .02 * (1 - abs(2 * v - 1)) * 0), 14, 12, 'mat_w2h_cape', metres=(.4, .6)); p.col(0, -.02, 0, .60, .62, .48); p.col(0, .27, .48, .52, .14, .56)
MATS['mat_w2h_vinyl'] = T('leather', '623638', smooth=.5, tile=2.0); MATS['mat_w2h_cape'] = M('3B3942', smooth=.42, normal='T_w2_linen_N.jpg', ns=.3, tile=2.0, two=True, detail=.3); MATS['mat_w2h_hood'] = M('C9C2B0', smooth=.66, detail=.6)
def dryer(p, caped=False):
    L = 'mat_w2h_vinyl'; [p.tube([(s * .26, -.26, 0), (s * .26, -.24, .38)], .016, STEEL, 'steel', 8) for s in (-1, 1)]; [p.tube([(s * .26, .30, 0), (s * .26, .25, .38)], .016, STEEL, 'steel', 8) for s in (-1, 1)]; [p.cyl(s * .26, y, 0, .022, .012, MT, 'black', seg=10) for s in (-1, 1) for y in (-.26, .30)]
    puff(p, 0, -.02, .36, .56, .54, .13, L, r=.045, crown=.03, n=5, pipe=.005, dent=(0, 0, .022, .17)); [puff(p, s * .29, -.02, .50, .075, .46, .13, L, r=.032, crown=.01, n=3) for s in (-1, 1)]
    with p.at(0, .25, .49, rx=-8): puff(p, 0, 0, 0, .54, .10, .46, L, r=.045, crown=0, n=5, bulge=.014, both=True); [bx(p, 0, -.058, .10 + i * .11, .46, .004, .008, L, r=0) for i in range(3)]
    p.tube([(0, .33, .30), (0, .36, .75), (0, .36, 1.12)], .021, STEEL, 'steel', 10); p.box(0, .35, .70, .10, .06, .12, PL, 'black', r=.012, seg=2)
    with p.part('hood', pivot=(0, .345, 1.13)):
        p.tube(cr([(0, .36, 1.10), (0, .35, 1.17), (0, .30, 1.21), (0, .22, 1.22)], 4), .024, STEEL, 'steel', 10); q = 'mat_w2h_hood'
        with p.at(0, -.045, 1.10, rx=6): p.lathe(0, 0, 0, [(.185, .0), (.198, .003), (.205, .03), (.200, .10), (.178, .19), (.130, .265), (.06, .30), (0, .306)], q, seg=30, sq=1.12); p.lathe(0, 0, 0, [(.185, .0), (.180, .03), (.172, .10), (.150, .18), (.10, .24), (0, .262)][::-1], PL, 'charcoal', 26, sq=1.12); p.torus(0, 0, .012, .197, .008, STEEL, 'steel', 30, 5) if 0 else None; p.lathe(0, 0, .298, [(0, .02), (.05, .018), (.055, 0)][::-1], PL, 'black', 16); p.box(0, -.222, .055, .11, .022, .035, PL, 'black', r=.007, seg=1); [p.cyl(-.03 + i * .03, -.234, .072, .008, .007, PL, c, seg=10, axis='y') for i, c in enumerate(('ivory', 'darkred', 'ivory'))]
    p.col(0, 0, 0, .66, .62, .50); p.col(0, .30, .50, .60, .16, .95)
@prop('dryer_chair', recenter=False)
def _(p):
    """drying hood on a chair (part `hood` tips back). Somebody left a magazine on the seat, open, pages stuck together"""
    dryer(p); p.at(.02, -.04, .513, rz=14).__enter__(); p.box(-.105, 0, 0, .205, .27, .008, 'mat_print_paper', r=.001, seg=1) if 0 else None; bx(p, -.10, 0, 0, .20, .27, .007, MT, 'cream', r=.001); bx(p, .10, 0, 0, .20, .27, .005, MT, 'cream', r=.001); p.quad(-.10, 0, .0078, .19, .26, 'w2_style_1', 'mat_w2h_prints_gloss', 'z'); p.quad(.10, 0, .0058, .19, .26, 'w2_salon_prices', 'mat_w2h_prints', 'z'); p.M = p.stack.pop()
@prop('dryer_chair_caped', recenter=False)
def _(p):
    """the same chair with a salon cape spread over it down to the footrest (part `cape`): hiding place under hood and cape"""
    dryer(p)
    with p.part('cape', pivot=(0, .16, 1.02)):
        body = lambda q: (q.ball(0, .04, 1.00, .10, MT, 'grey', sc=(1, 1, 1.1), seg=12, rings=8), q.lathe(0, .10, .52, [(0, 0), (.19, 0), (.225, .20), (.20, .33), (.075, .40), (0, .42)], MT, 'grey', 16, sq=.62), *[(q.tube([(s * .11, .08, .58), (s * .13, -.30, .585), (s * .13, -.40, .50), (s * .13, -.42, .10)], [.085, .075, .07, .06], MT, 'grey', 10)) for s in (-1, 1)])
        drape(p, 0, -.08, 1.12, 1.60, 1.72, 'mat_w2h_cape', 42, 46, 2100, 70, stiff=7, bend=.22, thick=.010, hem=.010, sm=2, mass=.35, skip=('hood',), col_extra=body, cut=lambda u, v: math.hypot((u - .5) * 1.6, (v - .565) * 1.72) < .085)
@prop('backwash', recenter=False)
def _(p):
    """basin with a chair in front of it: neck rest worn grey, hose, two bottles, a towel. The chair looks to the front (-Y), the basin stands behind"""
    L = 'mat_w2h_vinyl'; loft(p, [(.17, .16, 0, 5), (.17, .16, .52, 5), (.20, .19, .60, 5)], 'mat_w2h_white', n=24, cy=.38); bx(p, 0, .19, .02, .20, .02, .30, STEEL, 'gunmetal') if 0 else None
    pr = [(.10, .09, .575), (.22, .20, .60), (.275, .235, .68), (.30, .25, .80), (.312, .262, .842), (.306, .256, .858), (.285, .236, .850), (.262, .216, .78), (.20, .16, .67), (.06, .05, .645)]; nk = lambda x, y, z: z
    vs0 = len(p.parts.get(p.name, dict(v=[]))['v']); loft(p, pr, 'mat_w2h_enamel', n=36, e=2.8, cy=.36, caps=(True, True))
    for v in p.parts[p.name]['v'][vs0:]:   # the dip for the neck at the front
        if v.y < .30 and v.z > .70: v.z -= .10 * math.exp(-(v.x / .10) ** 2) * min(1, (.30 - v.y) / .16)
    p.box(0, .095, .735, .19, .06, .045, PL, 'charcoal', r=.02, seg=2); p.cyl(0, .36, .647, .026, .004, STEEL, 'steel', seg=16, bev=.001); tap(p, 0, .565, .85, .13, .12); p.tube(cr([(.10, .56, .86), (.12, .52, .96), (.15, .44, .93), (.17, .38, .88), (.15, .33, .86)], 5), .008, STEEL, 'steel', 7); p.at(.15, .325, .855, rx=35).__enter__(); p.lathe(0, 0, 0, [(0, 0), (.012, 0), (.026, .05), (.027, .06), (0, .06)], PL, 'black', 14); p.M = p.stack.pop()
    puff(p, 0, -.30, .30, .54, .54, .13, L, r=.045, crown=.025, n=5, pipe=.005, dent=(0, 0, .02, .16)); [puff(p, s * .285, -.28, .44, .07, .44, .12, L, r=.030, crown=.01, n=3) for s in (-1, 1)]
    with p.at(0, -.03, .42, rx=-22): puff(p, 0, 0, 0, .52, .10, .44, L, r=.045, crown=0, n=4, bulge=.012, both=True)
    [p.tube([(s * .24, -.52, 0), (s * .24, -.48, .32)], .016, STEEL, 'steel', 8) for s in (-1, 1)]; p.tube([(-.24, -.50, .10), (.24, -.50, .10)], .010, STEEL, 'steel', 6); [bx(p, s * .24, -.20, .27, .03, .62, .03, STEEL, 'gunmetal') for s in (-1, 1)]
    for i, (x, c) in enumerate(((-.20, 1), (-.27, 3))): bottle(p, x, .555, .852, c)
    p.box(.24, .56, .852, .13, .12, .055, 'mat_w2h_linen_white', r=.018, seg=2); p.col(0, -.28, 0, .64, .62, .50); p.col(0, .36, 0, .60, .50, .86)
def bottle(p, x, y, z, n, h=.17, r=.030):
    c = {1: 'burgundy', 2: 'darkteal', 3: 'mustard', 4: 'bone'}[n]; p.lathe(x, y, z, [(0, 0), (r, 0), (r + .001, .006), (r + .001, h * .72), (r * .45, h * .82), (r * .42, h * .86), (0, h * .86)], PL, c, 14); p.cyl(x, y, z + h * .85, r * .5, h * .15, PL, 'charcoal', seg=10); p.grid(lambda u, v: (x + (r + .0018) * sin((u - .5) * 2.0), y - (r + .0018) * cos((u - .5) * 2.0), z + h * (.12 + .46 * v)), 6, 1, 'mat_w2h_prints', region=f'w2_bottle_{n}')
@prop('salon_station', wall=True, recenter=False)
def _(p):
    """working place at the wall: mirror (part `mirror`) with bulbs (part `emi_lamp`), a shelf with scissors, combs in blue water, price list, and one picture from the photo booth strip in the corner of the mirror"""
    W, H = .98, 1.90; m = 'mat_w2h_offwhite'; y1 = .165; bx(p, 0, y1 - .012, .62, W, .024, H - .62, m, r=.004); p.box(0, .0, .74, W, .33, .035, 'mat_marble', r=.008, seg=2); bx(p, 0, .02, .58, W - .06, .27, .155, m); [drawer(p, s * .23, -.115, .59, .44, .135, m, hw='pull', hcol='steel') for s in (-1, 1)]; [p.prism(s * (W / 2 - .06), .06, .24, [(.10, 0), (.10, .34), (-.13, .34)], .03, m, r=.004, seg=1, axis='x') for s in (-1, 1)]
    fr = .03; mw, mh = .70, .88; z0 = .86; [p.box(s * (mw / 2 + fr / 2), y1 - .038, z0 - fr, fr, .028, mh + 2 * fr, STEEL, 'brass', r=.005, seg=1) for s in (-1, 1)]; [p.box(0, y1 - .038, z, mw, .028, fr, STEEL, 'brass', r=.005, seg=1) for z in (z0 - fr, z0 + mh)]
    with p.part('mirror', pivot=(0, y1 - .030, z0 + mh / 2)): p.quad(0, y1 - .030, z0 + mh / 2, mw, mh, None, 'mat_w2h_mirror')
    [p.lathe(s * .445, y1 - .024, z0 + .06 + i * .19, [(0, 0), (.022, 0), (.020, .012), (0, .013)], STEEL, 'brass', 12, axis='y') for s in (-1, 1) for i in range(5)]
    with p.part('emi_lamp'): [p.ball(s * .445, y1 - .056, z0 + .06 + i * .19, .022, 'emi_warm', seg=10, rings=7) for s in (-1, 1) for i in range(5) if (s, i) != (1, 3)]
    p.ball(.445, y1 - .056, z0 + .06 + 3 * .19, .022, GL, 'gunmetal', seg=10, rings=7)
    p.lathe(-.36, .02, .775, [(0, 0), (.034, 0), (.034, .13), (.031, .13), (.030, .006), (0, .006)], 'mat_pane', seg=16); p.cyl(-.36, .02, .782, .029, .085, GL, 'darkteal', seg=14); [bx(p, -.375 + i * .016, .02 + .008 * (i % 2), .79, .004, .024, .17, PL, ('charcoal', 'bone', 'charcoal')[i], r=0) for i in range(3)]; [bottle(p, .22 + i * .068, .08, .775, n, h=.18 - .02 * (i % 2)) for i, n in enumerate((2, 1, 4))]
    with p.at(.02, -.06, .778, rz=24):
        for s in (-1, 1): p.tube([(-s * .004, -.075, .003), (s * .010, .055, .003)], .0035, STEEL, 'steel', 5, sx=.6); p.torus(s * .019, .075, .003, .017, .0035, PL, 'black', 14, 5)
    with p.at(-.16, -.05, .776, rz=-60): p.tube(cr([(0, -.10, .02), (0, -.02, .02), (0, .03, .024)], 4), [.012] * 4 + [.013] * 4 + [.016], PL, 'black', 8); p.cyl(0, .10, .026, .042, .10, PL, 'burgundy', seg=16, axis='y', r2=.036); p.cyl(0, .005, .022, .013, .03, PL, 'black', seg=8, axis='y')
    card(p, 'w2_salon_prices', .20, y1 - .0315, .99, .13, mat='mat_w2h_prints') if 0 else None; card(p, 'w2_haircolours', -.40 + .02, y1 - .0255, 1.80 - .0, .085) if 0 else None
    p.quad(-mw / 2 + .055, y1 - .0325, z0 + mh - .075, .046, .062, 'photo_strip', 'mat_prints', crop=(.04, .51, .96, .745)); bx(p, -mw / 2 + .055, y1 - .0315, z0 + mh - .110, .050, .0008, .070, MT, 'ivory', r=0); p.col(0, 0, .55, W, .33, .25)

# ================================================================== portrait studio Say Cheese
@prop('photo_backdrop', recenter=False)
def _(p):
    """painted autumn on muslin, hung from a pole and running out over the floor; behind it a gap wide enough to stand in. Front = the painted side"""
    W, H = 2.72, 2.52; yb = -.02
    for s in (-1, 1): x = s * 1.42; p.bar((x, yb, .10), (x, yb, 2.60), .016, STEEL, 'gunmetal', 10); [p.bar((x, yb, .30), (x + .24 * cos(a) * .55, yb + .24 * sin(a), .012), .009, STEEL, 'gunmetal', 7) for a in (1.571, 3.665 if s > 0 else 5.76, 4.712)]; [p.cyl(x, yb, z, .024, .05, PL, 'black', seg=12) for z in (1.30, .28)]
    p.cyl(-1.47, yb, 2.565, .020, 2.94, 'mat_w2h_beech', seg=12, axis='x'); [p.box(x, yb, 2.535, .03, .05, .055, STEEL, 'steel', r=.004, seg=1) for x in (-1.30, 1.30)]
    y = lambda u, z: yb - .022 - .018 * sin(u * 23 + .5 * z) * (1 - .55 * z / H) - .030 * nz((u * 5, z * .7, 0), 1.2) * (1 - .6 * z / H) - .012 * sin(u * 61) * max(0, (z - 2.2) / .3)
    def sheet_(u, v): z = .16 + (H - .16) * v; return ((u - .5) * W * (1 - .012 * sin(v * 3)), y(u, z), z)
    p.grid(sheet_, 60, 14, 'mat_w2h_backdrop', region=None)
    P = p.parts[p.name]; n = 60 * 14
    for k in range(n):   # picture 0..1 over the hanging part
        f = P['f'][-n + k]; P['uv'][-n + k] = [((P['v'][i].x / W + .5) * .98 + .01, .02 + .96 * (P['v'][i].z - .16) / (H - .16)) for i in f]
    def run(u, v): t = v; a = t * pi / 2; yy = y(u, .16); return ((u - .5) * W * (1 + .012 * v), yy - (.16 - .16 * cos(a)) - .34 * max(0, t - .5) / .5 * 0 - 0, .16 - .152 * sin(a) + .004 * sin(u * 30) * v)
    p.grid(lambda u, v: run(u, 1 - v), 60, 5, 'mat_w2h_muslin', metres=(W, .25)); p.grid(lambda u, v: ((u - .5) * W * (1.012 + .01 * (1 - v)), y(u, .16) - .16 - .42 * (1 - v), .008 + .005 * sin(u * 30 + v * 4) * v + .004 * nz((u * 6, v * 2, 3), 1)), 60, 4, 'mat_w2h_muslin', metres=(W, .42))
    [p.lathe(x, yb - .24, .010, [(0, 0), (.03, 0), (.032, .03), (.012, .045), (0, .045)], STEEL, 'black', 12) for x in (-1.1, 1.1)]; p.extra['picture'] = 'autumn'; [p.col(s * 1.42, 0, 0, .06, .06, 2.6) for s in (-1, 1)]
@prop('portrait_camera')
def _(p):
    """studio camera on a column stand, lens cap on a string, cable release; a squeaky duck is clamped above the lens so that everybody looks there. It is dusted"""
    [p.tube([(0, 0, .20), (.27 * cos(a), .27 * sin(a), .045)], .014, STEEL, 'gunmetal', 8) for a in (pi / 2, pi / 2 + 2.094, pi / 2 + 4.189)]; [p.cyl(.27 * cos(a), .27 * sin(a), 0, .024, .045, MT, 'black', seg=12) for a in (pi / 2, pi / 2 + 2.094, pi / 2 + 4.189)]; p.cyl(0, 0, .15, .028, .60, STEEL, 'gunmetal', seg=14); p.cyl(0, 0, .75, .020, .40, STEEL, 'steel', seg=12); p.cyl(0, 0, .72, .036, .05, PL, 'black', seg=14); p.lathe(.055, 0, .735, [(0, 0), (.02, 0), (.022, .01), (.02, .02), (0, .02)], PL, 'black', 10, axis='x')
    p.box(0, 0, 1.15, .15, .17, .022, STEEL, 'gunmetal', r=.005, seg=1); p.tube([(.05, .06, 1.15), (.09, .27, 1.05)], .008, STEEL, 'steel', 7); p.tube([(.084, .245, 1.062), (.095, .30, 1.035)], .013, PL, 'black', 8)
    z = 1.172; p.box(0, .05, z, .17, .15, .17, 'mat_leather_black', r=.010, seg=2); p.box(0, .135, z + .02, .13, .03, .13, PL, 'black', r=.008, seg=1); [p.box(0, -.028 - i * .0135, z + .012 + .002 * i, .150 - .006 * i, .0085, .146 - .006 * i, MT, 'charcoal' if i % 2 else 'black', r=.003, seg=1) for i in range(6)]; p.box(0, -.115, z + .008, .13, .02, .14, 'mat_leather_black', r=.006, seg=1); p.box(0, -.06, z - .006, .06, .19, .012, STEEL, 'steel', r=.002, seg=1)
    p.lathe(0, -.124, z + .078, [(.050, 0), (.050, .02), (.044, .024), (.044, .060), (.050, .064), (.050, .074), (.042, .074), (.038, .045), (0, .042)], PL, 'black', 24, axis='y'); p.lathe(0, -.168, z + .078, [(.037, .0), (.02, .008), (0, .010)], 'mat_w2h_deadscreen', seg=20, axis='y'); p.torus(0, -.158, z + .078, .0505, .0022, STEEL, 'brass', 24, 4, axis='y')
    p.tube(cr([(.05, -.15, z + .05), (.075, -.17, z - .02), (.07, -.16, z - .09), (.062, -.15, z - .11)], 4), .0012, MT, 'black', 4); p.lathe(.062, -.145, z - .155, [(.044, 0), (.046, .003), (.046, .012), (0, .013)], PL, 'black', 18, axis='y')
    p.tube(cr([(-.06, .11, z + .05), (-.12, .20, z - .10), (-.10, .24, z - .35), (-.05, .16, z - .52), (-.03, .05, z - .42)], 6), .0032, MT, 'black', 5); p.cyl(-.03, .05, z - .43, .008, .05, STEEL, 'steel', seg=8)
    p.box(0, .03, z + .17, .04, .06, .012, STEEL, 'gunmetal', r=.003, seg=1); p.tube([(0, -.0, z + .18), (0, -.05, z + .215)], .004, STEEL, 'steel', 6)
    with p.part('squeaker', pivot=(0, -.05, z + .215)):
        q = z + .213; p.meta([(0, -.045, q + .034, .040, 1.0, 1.25, .85), (0, -.005, q + .050, .020, .9, 1.1, .8), (0, -.080, q + .082, .029, 1, 1, .95)], PL, 'mustard', res=.011, tris=420); p.lathe(0, -.103, q + .080, [(.011, 0), (.012, .006), (.006, .016), (0, .018)], PL, 'rust', 10, axis='y', sq=.55); [p.ball(s * .016, -.099, q + .092, .0045, GL, 'black', seg=8, rings=5) for s in (-1, 1)]
    p.col(0, 0, 0, .45, .45, .3); p.col(0, 0, .3, .2, .34, 1.15)
@prop('portrait_frames', wall=True, recenter=False)
def _(p):
    """thirty framed portraits, 1996 to 2025: the same seven people in the same order with the same faces. Frames come from thirty different sales; the thirty-first is empty and already has its nail straight"""
    r = random.Random(12); F_ = [('mat_wood_dark', None), (WAL, None), (OAK, None), (STEEL, 'brass'), (MT, 'black'), (GL, 'white'), (STEEL, 'grey')]; k = 0; W = 4.16; rows = [(0, 11), (1, 10), (2, 10)]; hh = [1.20, .72, .22]
    for row, n in rows:
        x0 = -W / 2 + (.02 if row == 0 else .10); st = (W - 2 * (.02 if row == 0 else .10)) / n
        for i in range(n):
            w = .30 + .05 * r.random(); h = w / (200 / 140); cx = x0 + (i + .5) * st + r.uniform(-.012, .012); cz = hh[row] + .16 + r.uniform(-.035, .035); m, c = F_[(r.randrange(len(F_)))]; f = r.uniform(.014, .024); t = r.uniform(.014, .024); mg = r.choice((0, 0, .018)); a = r.uniform(-1.3, 1.3) if k < 30 else 0
            if k == 30: m, c = STEEL, 'brass'; f = .02; mg = 0
            with p.at(cx, .025, cz, ry=a):
                [bx(p, s * (w / 2 - f / 2), -t / 2, -h / 2, f, t, h, m, c, r=.003, grain=2) for s in (-1, 1)]; [bx(p, 0, -t / 2, z, w - 2 * f, t, f, m, c, r=.003, grain=0) for z in (-h / 2, h / 2 - f)]
                if mg: p.quad(0, -.0042, 0, w - 2 * f, h - 2 * f, None, 'mat_w2h_offwhite')
                if k < 30: p.quad(0, -.0050, 0, w - 2 * f - 2 * mg, h - 2 * f - 2 * mg, f'w2_port_{k + 1}', 'mat_w2h_portraits')
                else: p.quad(0, -.0042, 0, w - 2 * f, h - 2 * f, None, 'mat_w2h_linen_wine')
            k += 1
    p.extra['prints'] = 30; p.extra['empty_frame'] = 'bottom row, last on the right as seen from the room (Unity local -x)'
# ================================================================== pet shop
@prop('fish_tank')
def _(p):
    """aquarium that is still looked after: clean glass, light, bubbles, and one old fish (part `fish`, swims by code along x) with a cloudy eye. Water, plants, a sunken plaster arch; feed tin and a clean cloth beneath"""
    W, D = 1.78, .56; zc = .74; m = WAL; carcass(p, W, D, zc - .06, m, .022, z=.06, back=True); bx(p, 0, .02, 0, W - .06, D - .08, .06, MT, 'black'); w = (W - .044) / 4; [leaf(p, None, (i - 1.5) * w, -D / 2 - .001, .085, w - .004, zc - .115, m, hinge=-1 if i % 2 == 0 else 1, t=.02, fr=.05, hw='knob', hz=.48) for i in range(4)]; bx(p, 0, 0, zc, W, D, .02, m, r=.005, grain=0)
    z0, z1, tw, td = zc + .02, 1.36, W - .03, D - .04; g = 'mat_pane'; [bx(p, 0, s * (td / 2 - .005), z0, tw, .010, z1 - z0, g, r=0) for s in (-1, 1)]; [bx(p, s * (tw / 2 - .005), 0, z0, .010, td - .02, z1 - z0, g, r=0) for s in (-1, 1)]; [bx(p, 0, s * (td / 2), z, tw + .012, .014, .022, PL, 'black', r=.002) for s in (-1, 1) for z in (z0, z1 - .018)]; [bx(p, s * (tw / 2), 0, z, .014, td, .022, PL, 'black', r=.002) for s in (-1, 1) for z in (z0, z1 - .018)]
    p.quad(0, td / 2 - .012, (z0 + z1) / 2, tw - .02, z1 - z0 - .02, 'w2_tankback', 'emi_w2h'); p.quad(0, td / 2 - .010, (z0 + z1) / 2, tw - .02, z1 - z0 - .02, None, PL, 'y', col='black')
    r = random.Random(5); p.grid(lambda u, v: ((u - .5) * (tw - .022), (v - .5) * (td - .03), z0 + .055 + .022 * nz((u * 6, v * 3, 0), 1) + .03 * v), 24, 6, 'mat_concrete_block', metres=(1.7, .5)); bx(p, 0, -td / 2 + .013, z0 + .006, tw - .03, .002, .046, 'mat_concrete_block', r=0)
    [p.ball(r.uniform(-.8, .8), r.uniform(-.18, .16), z0 + .06, r.uniform(.016, .04), 'mat_rock', sc=(1.2, 1, .7), seg=9, rings=6) for _ in range(12)]
    for x, c, n, h in ((-.68, 'darkgreen', 9, .36), (-.50, 'leaf', 7, .26), (.60, 'darkgreen', 10, .40), (.74, 'olive', 7, .30)):
        for i in range(n):
            a = r.uniform(0, 6.28); L = h * r.uniform(.7, 1.05); dx, dy = .07 * cos(a), .05 * sin(a); w_ = r.uniform(.008, .013); p.grid(lambda u, v: (x + dx * v + .018 * sin(v * 6 + i) + (u - .5) * 2 * w_ * (1 - v) ** .5 * cos(a + 1.5), .05 + dy * v + (u - .5) * 2 * w_ * (1 - v) ** .5 * sin(a + 1.5), z0 + .06 + L * v), 1, 7, 'mat_pal_leaf', c)
    p.tube([(.16 + .13 * cos(a), .06, z0 + .06 + .15 * sin(a) + (.0 if 0 < a < pi else 0)) for a in (i * pi / 10 for i in range(11))], [.034, .030, .032, .028, .030, .033, .028, .031, .029, .033, .036], 'mat_angel_stone', None, 9); p.cyl(-.02, .06, z0 + .05, .036, .03, 'mat_angel_stone', seg=10)
    p.quad(0, 0, z1 - .045, tw - .025, td - .025, None, 'mat_w2h_water', 'z'); p.box(0, 0, z1 + .004, W - .02, D - .03, .085, PL, 'black', r=.018, seg=2); p.box(-.55, 0, z1 + .089, .34, .20, .010, PL, 'charcoal', r=.004, seg=1)
    with p.part('emi_lamp', pivot=(0, 0, z1)): p.cyl(-.60, -.06, z1 - .016, .013, 1.2, 'emi_white', seg=8, axis='x', bev=0)
    p.cyl(-.80, .17, z0 + .12, .011, .50, 'mat_plastic_clear', seg=8, bev=0); p.box(-.80, .17, z1 - .16, .07, .05, .12, PL, 'black', r=.008, seg=1)
    with p.part('bubbles', pivot=(-.80, .10, z0 + .1)): [p.ball(-.80 + r.uniform(-.018, .018) + .03 * sin(i), .10 + r.uniform(-.015, .015), z0 + .12 + i * .030, r.uniform(.0028, .0062), 'mat_plastic_clear', seg=6, rings=4) for i in range(13)]
    with p.part('fish', pivot=(-.12, -.05, z0 + .30)):
        x0, y0, z = -.12, -.05, z0 + .30; c = 'mat_w2h_fish'
        L = [(-.088, .004, .010), (-.080, .013, .020), (-.060, .021, .035), (-.030, .026, .046), (.005, .025, .047), (.040, .017, .036), (.068, .009, .021), (.086, .0045, .014)]
        vs, fs = [], []; n = 12
        for t, a, b in L: vs += [(x0 + t, y0 + a * cos(2 * pi * i / n), z + b * sin(2 * pi * i / n) * (1.12 if sin(2 * pi * i / n) < 0 else 1)) for i in range(n)]
        for j in range(len(L) - 1): fs += [[j * n + i, (j + 1) * n + i, (j + 1) * n + (i + 1) % n, j * n + (i + 1) % n] for i in range(n)]
        fs += [list(range(n)), [(len(L) - 1) * n + i for i in range(n)][::-1]]; p.add(vs, fs, c)
        fin = lambda pts, cx=0: p.add([(x0 + a, y0 + cx + d, z + b) for a, b, d in pts], [[0, i, i + 1] for i in range(1, len(pts) - 1)], 'mat_w2h_fin')
        fin([(.080, 0, 0), (.112, .042, .004), (.150, .050, .010), (.134, .018, .006), (.120, -.002, .002), (.138, -.028, -.004), (.146, -.056, -.010), (.110, -.044, -.004)]); fin([(-.030, .044, 0), (-.018, .078, .002), (.012, .076, .004), (.040, .058, .003), (.052, .034, 0)]); fin([(-.022, -.050, 0), (-.006, -.080, .004), (.016, -.072, .004), (.012, -.048, 0)]); [fin([(-.040, -.018, s * .022), (-.012, -.040, s * .044), (.004, -.026, s * .046), (-.012, -.008, s * .026)]) for s in (-1, 1)]
        [p.ball(x0 - .066, y0 + s * .0175, z + .012, .0072, GL, 'black' if s > 0 else 'stone', seg=9, rings=6) for s in (-1, 1)]
    card(p, 'w2_tank', .52, -td / 2 - .0085, 1.29, .22) if 0 else card(p, 'w2_tank', .50, -D / 2 - .0245, .60, .25); p.lathe(.62, -.06, z1 + .089, [(0, 0), (.035, 0), (.035, .07), (.037, .071), (.037, .085), (0, .086)], PL, 'tan', 16); p.box(.40, .02, z1 + .089, .20, .16, .022, 'mat_w2h_linen_white', r=.009, seg=2); p.tube([(.74, -.12, z1 + .094), (.80, .10, z1 + .094)], .004, STEEL, 'steel', 5); p.torus(.725, -.17, z1 + .094, .045, .003, STEEL, 'steel', 14, 4); p.extra['swim'] = 'fish'; p.col(0, 0, 0, W, D, 1.46)
MATS['mat_w2h_water'] = M('9FC6C0', smooth=.96, alpha=.22, two=True, detail=0); MATS['mat_w2h_fish'] = M('B8703A', 0, .72, None, 'T_props_detail_N.jpg' if False else None, detail=.5); MATS['mat_w2h_fin'] = M('C98A55', smooth=.6, alpha=.72, two=True, detail=.2)
def mesh_panel(p, w, h, step=.05, r=.0022, col='steel', fr=.012):
    """wire mesh in the x-z plane, origin at the lower middle"""
    p.tube([(-w / 2 + fr, 0, fr), (w / 2 - fr, 0, fr), (w / 2 - fr, 0, h - fr), (-w / 2 + fr, 0, h - fr)], fr * .72, STEEL, col, 6, closed=True); n = max(2, round((w - 2 * fr) / step)); [p.bar((-w / 2 + fr + (w - 2 * fr) * i / n, 0, fr), (-w / 2 + fr + (w - 2 * fr) * i / n, 0, h - fr), r, STEEL, col, 4, caps=False) for i in range(1, n)]; k = max(1, round((h - 2 * fr) / (step * 5))); [p.bar((-w / 2 + fr, r * 1.6, fr + (h - 2 * fr) * i / k), (w / 2 - fr, r * 1.6, fr + (h - 2 * fr) * i / k), r * 1.3, STEEL, col, 4, caps=False) for i in range(1, k)]
@prop('kennel_row', recenter=False)
def _(p):
    """one large kennel below (hiding place, door = part `door_1`) and two small ones above (door_2, door_3). Washed, disinfected; a blanket, a bowl with the name, a chewed corner. Cards: they all found homes, except one"""
    W, D, H = 1.08, .98, 1.60; z1 = 1.075; m = 'mat_w2h_white'; t = .02
    [bx(p, s * (W / 2 - t / 2), 0, .04, t, D, H - .04, m, r=.003) for s in (-1, 1)]; bx(p, 0, D / 2 - t / 2, .04, W - 2 * t, t, H - .06, m, r=0); bx(p, 0, 0, H - t, W, D, t, m, r=.004); bx(p, 0, 0, z1, W - 2 * t, D - .01, t, m, r=.002); bx(p, 0, 0, .04, W - 2 * t, D - .01, t, STEEL, 'steel', r=.002); bx(p, 0, .005, z1 + t, t, D - .02, H - z1 - 2 * t, m, r=.002); bx(p, 0, .02, 0, W - .06, D - .08, .04, MT, 'charcoal')
    [p.tube([(x, -D / 2 - .001, .045), (x, -D / 2 - .001, H - .02)], .011, STEEL, 'steel', 6) for x in (-W / 2 + .012, W / 2 - .012)]; p.tube([(-W / 2 + .012, -D / 2, z1 + .010), (W / 2 - .012, -D / 2, z1 + .010)], .012, STEEL, 'steel', 6); p.tube([(0, -D / 2, z1), (0, -D / 2, H - .01)], .010, STEEL, 'steel', 6)
    with p.part('door_1', pivot=(-W / 2 + .03, -D / 2 - .012, .075)):
        with p.at(0, -D / 2 - .012, .075): mesh_panel(p, W - .055, z1 - .085, .052); p.box(W / 2 - .07, -.012, .50, .07, .018, .035, STEEL, 'steel', r=.004, seg=1); p.bar((W / 2 - .10, -.018, .518), (W / 2 - .02, -.018, .518), .006, STEEL, 'steel', 6)
    for i, (n, x) in enumerate((('door_2', -.262), ('door_3', .262))):
        with p.part(n, pivot=(x - .245, -D / 2 - .012, z1 + .035)):
            with p.at(x, -D / 2 - .012, z1 + .028): mesh_panel(p, .50, H - z1 - .055, .045); p.box(.215, -.010, .20, .05, .016, .03, STEEL, 'steel', r=.004, seg=1)
    [card(p, f'w2_kennel_{n}', x, -D / 2 - .024, z, .17, mat='mat_w2h_paper') for n, x, z in ((1, -.262, 1.52), (2, .262, 1.52), (4, -.18, .99))]
    p.grid(lambda u, v: ((u - .5) * .92, .02 + (v - .5) * .84, .064 + .020 * abs(nz((u * 5, v * 5, 0), 1)) + .012 * sin(u * 14 + 3 * v) ** 2), 14, 12, 'mat_w2h_linen_grey', metres=(1.1, 1.0)); p.lathe(.36, -.36, .062, [(0, .0), (.085, 0), (.075, .05), (.066, .05), (.060, .015), (0, .013)], GL, 'navy', 20); p.ball(-.36, -.33, .098, .034, MT, 'darkred', seg=12, rings=8)
    [p.box(s * .262, .05, z1 + t, .44, .74, .045, 'mat_w2h_linen_' + ('sage', 'rose')[s > 0], r=.018, seg=2) for s in (-1, 1)]; p.lathe(.40, -.36, z1 + t, [(0, 0), (.05, 0), (.044, .035), (.038, .035), (.034, .010), (0, .009)], STEEL, 'steel', 16)
    [p.col(s * (W / 2 - .01), 0, 0, .03, D, H) for s in (-1, 1)]; p.col(0, D / 2 - .01, 0, W, .03, H); p.col(0, 0, z1, W, D, H - z1); p.col(0, 0, 0, W, D, .06)
@prop('pet_pen')
def _(p):
    """run for rabbits: wire panels, sawdust, a little house, a water bottle that is full"""
    W, D, H = 1.58, 1.18, .60; bx(p, 0, 0, 0, W - .01, D - .01, .06, PL, 'darkgreen', r=.012); p.grid(lambda u, v: ((u - .5) * (W - .06), (v - .5) * (D - .06), .062 + .022 * abs(nz((u * 7, v * 6, 2), 1)) + .02 * math.exp(-((u - .75) ** 2 + (v - .7) ** 2) * 30)), 22, 16, MT, 'sand')
    for a, w, o in ((0, W, D), (180, W, D), (90, D, W), (270, D, W)):
        with p.at(0, 0, .05, rz=a), p.at(0, -o / 2 + .012, 0): mesh_panel(p, w - .02, H - .05, .055, .0019)
    with p.at(.42, .26, .07, rz=-14):
        [bx(p, s * .16, 0, 0, .014, .30, .20, 'mat_w2h_pine', r=.002) for s in (-1, 1)]; bx(p, 0, .143, 0, .31, .014, .20, 'mat_w2h_pine', r=.002); [bx(p, s * .115, -.143, 0, .09, .014, .20, 'mat_w2h_pine', r=.002) for s in (-1, 1)]; bx(p, 0, -.143, .15, .15, .014, .05, 'mat_w2h_pine', r=.002)
        for s in (-1, 1):
            with p.at(0, 0, .30, ry=s * 28): bx(p, s * .115, 0, -.012, .235, .36, .012, 'mat_w2h_lacq_wine', r=.003)
        p.prism(0, -.143, .198, [(-.165, 0), (.165, 0), (0, .088)], .013, 'mat_w2h_pine', r=0); p.prism(0, .143, .198, [(-.165, 0), (.165, 0), (0, .088)], .013, 'mat_w2h_pine', r=0)
    p.lathe(-.45, -.25, .078, [(0, 0), (.09, 0), (.082, .055), (.072, .055), (.066, .018), (0, .015)], GL, 'bone', 20); [p.ball(-.45 + .035 * cos(i * 2.4) * (i % 3) * .7, -.25 + .035 * sin(i * 2.4) * (i % 3) * .7, .098, .009, MT, 'tan', seg=6, rings=4) for i in range(12)]
    p.lathe(-W / 2 + .06, .20, .28, [(0, 0), (.024, .01), (.034, .04), (.034, .20), (0, .205)], 'mat_plastic_clear', seg=14); p.lathe(-W / 2 + .06, .20, .285, [(0, .0), (.022, .01), (.031, .04), (.031, .165), (0, .165)], 'mat_w2h_water2', seg=12); p.tube([(-W / 2 + .06, .20, .285), (-W / 2 + .075, .20, .245), (-W / 2 + .10, .20, .215)], .006, STEEL, 'steel', 7); card(p, 'w2_kennel_3', .30, -D / 2 - .012, .45, .19, mat='mat_w2h_paper'); p.col(0, 0, 0, W, D, .60)
MATS['mat_w2h_water2'] = M('A9C6CC', smooth=.95, alpha=.42, detail=0)
@prop('pet_food_pile')
def _(p):
    """sacks of feed on a low pallet, one slit open and folded shut again with a clothes peg"""
    r = random.Random(3); bx(p, 0, 0, 0, .98, .66, .07, 'mat_wood_raw', r=.004)
    def sack(x, y, z, n, rz, w=.42, l=.60, h=.13): pillow2(p, x, y, z, w, l, h, PL, {1: 'darkred', 2: 'gunmetal', 3: 'olive'}[n], n=8, seed=x * 9 + z * 5, rz=rz, region=f'w2_petfood_{n}')
    for k, (z, L) in enumerate(((.07, ((-.24, 0, 1, 2), (.24, 0, 2, -3))), (.185, ((-.23, .01, 1, -4), (.25, .0, 3, 3))), (.30, ((-.10, .02, 2, 82),)))): [sack(x, y, z, n, a) for x, y, n, a in L]
    p.col(0, 0, 0, .98, .66, .40)
# ================================================================== travel agency, hoarding
@prop('brochure_rack')
def _(p):
    """rack of a travel agency in which every trip is one way: ten places, forty pockets, the top row refilled last week"""
    W, D, H = 1.18, .33, 1.80; m = 'mat_w2h_white'; [p.prism(s * (W / 2 - .012), 0, 0, [(D / 2, 0), (D / 2, H), (D / 2 - .07, H), (-D / 2, .30), (-D / 2, 0)], .022, WAL, r=.004, seg=1, axis='x', grain=2) for s in (-1, 1)]; bx(p, 0, D / 2 - .012, .04, W - .05, .016, H - .06, m, r=0); bx(p, 0, 0, .02, W - .05, D - .03, .24, m, r=.003); r = random.Random(8); n = 9; st = (W - .07) / n
    p.box(0, D / 2 - .052, H - .19, W - .05, .02, .17, 'mat_w2h_lacq_blue', r=.004, seg=1); p.quad(-.18, D / 2 - .0625, H - .105, .34, .12, 'w2_attendant', 'mat_w2h_prints') if 0 else None
    for row in range(5):
        z = .32 + row * .256; y = -D / 2 + .030 + (z - .30) / (H - .30) * (D - .07) + .012; bx(p, 0, y + .010, z, W - .05, .045, .012, WAL, r=.002, grain=0); bx(p, 0, y - .012, z + .010, W - .05, .003, .050, 'mat_plastic_clear', r=0)
        for i in range(n):
            if r.random() < (.10 if row != 4 else 0) + .10 * (row == 1): continue
            k = (i * 3 + row * 4) % 10 + 1; c = r.randint(1, 6) if row != 4 else 7; a = r.uniform(-1.5, 1.5)
            with p.at((i - (n - 1) / 2) * st, y + .004, z + .013, rx=-9 + r.uniform(-1, 1), ry=a if c < 3 else a * .3): h = .205; w = h * PRN['w2_broch_1'][4]; bx(p, 0, c * .0010, 0, w, c * .0020, h, MT, 'cream', r=0); p.quad(0, -.0006, h / 2, w, h, f'w2_broch_{k}', 'mat_w2h_prints_gloss')
    for i, k in enumerate((10, 4)): 
        with p.at(-.28 + i * .5, -D / 2 - .001, .15): p.quad(0, 0, 0, .10, .19, f'w2_broch_{k}', 'mat_w2h_paper') if 0 else None
    bx(p, 0, D / 2 - .0635, H - .165, .62, .002, .115, MT, 'cream', r=0); p.quad(0, D / 2 - .0650, H - .108, .60, .10, 'w2_oneway', 'mat_w2h_prints') ; p.col(0, 0, 0, W, D, H)
@prop('hoarding_poster', wall=True)
def _(p):
    """printed board of the building site: how the East Wing was going to look. One corner has come loose in five years"""
    W, H = 2.40, 1.584
    def f(u, v): c = max(0, u + (1 - v) - 1.80) ** 1.5; return ((u - .5) * W, -.006 - .55 * c - .003 * nz((u * 5, v * 4, 0), 1), v * H + .10 * c)
    p.grid(f, 24, 16, 'mat_w2h_prints', region='w2_hoarding'); [p.cyl((u - .5) * (W - .08), -.0075, z, .011, .003, STEEL, 'steel', seg=10, axis='y', bev=.001) for u in (0, .5, 1) for z in (.05, H - .05) if (u, z) != (1, .05)]; p.bar((-W / 2, .0, .004), (-W / 2, 0, .006), .0012, MT, 'grey', 3)
