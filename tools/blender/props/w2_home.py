"""Bellamy's Home: twenty show rooms on the upper floor. Real furniture of a middle-class department store in its last days: price tags on everything, beds that are made, doors that open, a cloth that was ironed once."""
from w2_home_kit import *
from m_shop import garment
OAK, PINE, WAL, BEECH, WHT = 'mat_w2h_oak', 'mat_w2h_pine', 'mat_w2h_walnut', 'mat_w2h_beech', 'mat_w2h_white'
LW = 'mat_w2h_linen_white'
def valance(p, x0, x1, y0, y1, z0, z1, mat, sides, gap=None, amp=.017, per=.10, seed=0):
    """pleated bed skirt along the given sides ('l','r','f'); gap=(side, a, b) leaves it open between a and b (0..1)"""
    for s in sides:
        A, B = dict(l=((x0, y1), (x0, y0)), f=((x0, y0), (x1, y0)), r=((x1, y0), (x1, y1)))[s]; L = math.hypot(B[0] - A[0], B[1] - A[1]); segs = [(0, 1)] if not gap or gap[0] != s else [(0, gap[1]), (gap[2], 1)]; nx, ny = (B[1] - A[1]) / L, -(B[0] - A[0]) / L
        for a, b in segs:
            n = max(6, round((b - a) * L / per * 4))
            def fn(u, v, a=a, b=b):
                t = a + (b - a) * u; q = t * L / per * 2 * pi; k = (1 - v) ** .6; o = amp * k * (sin(q) + .35 * sin(2.3 * q + seed)) + .012 * k + .010 * nz((t * 5, v, seed), 1.3) * k; return (A[0] + (B[0] - A[0]) * t + nx * o + .3 * amp * cos(q) * (B[0] - A[0]) / L * k, A[1] + (B[1] - A[1]) * t + ny * o + .3 * amp * cos(q) * (B[1] - A[1]) / L * k, z0 + (z1 - z0) * v + .006 * (1 - v) * sin(q * .5 + seed))
            p.grid(fn, n, 4, mat, metres=((b - a) * L, z1 - z0))
def slats(p, W, y0, y1, z, n, mat=PINE):
    for i in range(n): bx(p, 0, y0 + (y1 - y0) * i / (n - 1), z, W, .072, .016, mat, r=0, grain=0)
# ================================================================== beds
@prop('bed_double')
def _(p):
    """oak bed 160 x 200; one lies on the floor under it: 33 cm free, valance with one gap on the room side; turned back on one side as if somebody just got up"""
    W, L, H = 1.68, 2.08, .95; y1 = L / 2; m = OAK
    for s in (-1, 1): bx(p, s * (W / 2 - .035), y1 - .03, 0, .07, .06, H - .05, m, r=.006, grain=2); p.ball(s * (W / 2 - .035), y1 - .03, H - .036, .034, m, seg=12, rings=6); turned(p, s * (W / 2 - .05), -y1 + .05, 0, .345, .034, m)
    p.prism(0, y1 - .03, .62, [(-W / 2 + .06, 0), (W / 2 - .06, 0), (W / 2 - .06, .19)] + [((W / 2 - .06) * (1 - 2 * t / 12), .19 + .085 * sin(pi * t / 12) ** 1.2) for t in range(1, 12)] + [(-W / 2 + .06, .19)], .032, m, r=.006, grain=0)
    bx(p, 0, y1 - .03, .36, W - .13, .03, .07, m, grain=0); [bx(p, -W / 2 + .13 + i * (W - .26) / 8, y1 - .03, .42, .06, .016, .215, m, r=.002, grain=2) for i in range(9)]
    [bx(p, s * (W / 2 - .02), -.03, .335, .026, L - .06, .125, m, grain=1) for s in (-1, 1)]; bx(p, 0, -y1 + .03, .335, W - .05, .028, .125, m, grain=0); bx(p, 0, 0, .335, .06, L - .1, .05, PINE, r=0, grain=1); p.cyl(0, .1, 0, .018, .34, STEEL, 'steel', seg=8); slats(p, W - .07, -y1 + .10, y1 - .12, .385, 13)
    puff(p, 0, -.02, .40, 1.60, 1.98, .235, 'mat_w2h_quilt_cream', r=.045, crown=.012, n=5, pipe=.006); valance(p, -W / 2 - .006, W / 2 + .006, -y1 - .006, y1 - .10, .035, .43, 'mat_w2h_linen_oat', 'lfr', ('r', .52, .80))
    # sheet, duvet that fell, the corner thrown back
    p.grid(lambda u, v: ((u - .5) * 1.64 * (1 - .004 * v), .52 + .42 * v, .638 + .006 * sin(u * 23) * sin(v * 5) - .05 * max(0, abs(2 * u - 1) - .95) / .05), 16, 4, LW, metres=(1.6, .42))
    drape(p, 0, -.31, .70, 2.05, 1.72, 'mat_w2h_quilt_blue', 46, 38, 1600, 60, stiff=7, bend=.5, thick=.012, hem=.03, sm=3, grow=.03, mass=.6)
    p.grid(lambda u, v: ((u - .5) * 1.94 - .012 * sin(v * 9), .46 + .15 * v + .02 * sin(u * 5), .682 + .022 * sin(pi * v) + .004 * sin(u * 31) - .19 * max(0, abs(2 * u - 1) - .80) / .20 - .004), 22, 4, LW, metres=(1.9, .3))
    with p.at(0, .80, .64): pillow2(p, -.39, .03, .0, .70, .46, .17, LW, dent=.075, seed=2, rx=16, rz=3); pillow2(p, .39, .03, .0, .70, .46, .18, LW, seed=5, rx=22, rz=-2)
    pillow2(p, .36, .60, .70, .46, .42, .16, 'mat_w2h_tweed', seed=8, rx=36, rz=7)
    drape(p, -.10, -.80, .84, 1.95, .52, 'mat_w2h_throw', 34, 12, 520, 34, rz=3, stiff=8, bend=1.2, thick=.010, hem=.012, flip=False)
    tag(p, 1, W / 2 - .034, y1 - .062, .80, drop=.05)
    p.col(0, -.02, .40, 1.62, 2.0, .26); p.col(0, y1 - .03, 0, W, .06, H); [p.col(s * .80, -y1 + .05, 0, .07, .07, .34) for s in (-1, 1)]
@prop('armchair')
def _(p):
    """Grandma's high-backed chair: faded roses, wings, a skirt round the feet that has come down on one side, antimacassar, the dent of one person"""
    m = 'mat_w2h_floral'
    for sx in (-1, 1):
        for sy in (-1, 1): turned(p, sx * .30, sy * .28 + .02, 0, .14, .024, WAL, seg=10, k=1)
    puff(p, 0, .0, .13, .74, .72, .20, m, r=.03, crown=.01, n=3)
    puff(p, 0, -.045, .325, .53, .62, .135, m, r=.045, crown=.035, n=5, pipe=.0055, dent=(0, -.04, .035, .2), seed=3)
    back = lambda x, y, z: (x * (1 - .10 * max(0, (z + .02) / .33)), y + .06 * (z + .33) ** 1.0 * 1.2 - .02 * cos(x * 5.2) - .035 * math.exp(-((z + .10) ** 2) / .012), z + (.030 * (1 - (x / .30) ** 2) if z > .2 else 0))
    with p.at(0, .27, .30, rx=-7): puff(p, 0, 0, 0, .60, .17, .62, m, r=.06, crown=.0, n=5, bulge=.004, pipe=None, fn=back, seed=5)
    for s in (-1, 1):
        with p.at(s * .325, 0, .30): puff(p, 0, -.02, 0, .115, .66, .245, m, r=.045, crown=.012, n=4, bulge=.006, seed=9 + s); p.lathe(0, -.352, .195, [(0, .028), (.044, .026), (.058, .012), (.06, 0)], m, seg=14, axis='y')
        with p.at(s * .322, .175, .50, rz=-s * 10, rx=-7): puff(p, 0, 0, 0, .075, .34, .40, m, r=.034, crown=.03, n=4, bulge=.004, seed=12, fn=lambda x, y, z: (x, y * (1 - .16 * (z + .20) / .40) + .025 * (z + .20) / .40 - .035 * sin(pi * min(1, max(0, (z + .20) / .40))) * (y < 0), z))
    valance(p, -.375, .375, -.366, .365, .018, .165, m, 'lfr', amp=.006, per=.16, seed=3)
    drape(p, 0, .27, 1.02, .34, .50, LW, 16, 22, 420, 34, stiff=6, bend=.3, thick=.004, hem=.006, mass=.3)
    tag(p, 3, .36, -.358, .50, drop=.06); p.col(0, .0, 0, .78, .74, .46); p.col(0, .30, .46, .72, .22, .49)

@prop('bed_iron')
def _(p):
    """guest room: a high iron bed, 40 cm of air under it, brass balls, one screw always loose; candlewick spread, a towel and a bar of soap laid out for somebody"""
    W, L = 1.36, 2.06; m, c = 'mat_pal_gloss', 'charcoal'
    for y, H, n in ((L / 2 - .025, 1.18, 7), (-L / 2 + .025, .84, 7)):
        [(p.bar((s * W / 2, y, .03), (s * W / 2, y, H - .03), .017, m, c, 10), p.ball(s * W / 2, y, H, .028, STEEL, 'brass', seg=14, rings=8), p.cyl(s * W / 2, y, 0, .024, .035, MT, 'black', seg=12), p.torus(s * W / 2, y, H - .035, .018, .006, STEEL, 'brass', 12, 5)) for s in (-1, 1)]
        top = cr([(-W / 2, y, H - .16), (-W / 4, y, H - .13), (0, y, H - .02), (W / 4, y, H - .13), (W / 2, y, H - .16)], 6); p.tube(top, .012, m, c, 8); p.bar((-W / 2, y, .50), (W / 2, y, .50), .012, m, c, 8); p.bar((-W / 2, y, H - .30), (W / 2, y, H - .30), .009, m, c, 8)
        for i in range(1, n + 1): x = W * (i / (n + 1) - .5); zt = H - .30; p.bar((x, y, .50), (x, y, zt), .007, m, c, 6); p.ball(x, y, (zt + .50) / 2, .013, STEEL, 'brass', seg=8, rings=5)
        for s in (-1, 1): p.tube(cr([(s * .30, y, H - .29), (s * .40, y, H - .21), (s * .31, y, H - .165), (s * .24, y, H - .215), (s * .285, y, H - .245)], 5), .007, m, c, 6)
    [bx(p, s * (W / 2 - .02), 0, .44, .012, L - .08, .05, STEEL, 'gunmetal', r=0) for s in (-1, 1)]; [bx(p, 0, -L / 2 + .12 + i * .152, .452, W - .05, .03, .004, STEEL, 'grey', r=0) for i in range(13)]
    puff(p, 0, 0, .47, W - .05, L - .10, .20, LW, r=.045, crown=.01, n=5, pipe=.005)
    drape(p, 0, -.16, .72, W + .56, 1.86, 'mat_w2h_quilt_cream', 44, 40, 1500, 60, stiff=7, bend=.4, thick=.010, hem=.012, sm=2, grow=.02, mass=.5)
    pillow2(p, 0, .80, .69, .74, .48, .19, LW, rx=16, seed=4, dent=.03)
    p.box(.16, -.42, .705, .34, .24, .045, 'mat_w2h_linen_rose', r=.018, seg=2); p.box(.16, -.42, .75, .26, .18, .035, 'mat_w2h_linen_white', r=.014, seg=2); p.box(.14, -.43, .787, .075, .05, .022, GL, 'ivory', r=.009); tag(p, 19, -W / 2 + .19, -L / 2 + .008, .54, drop=.05)
    p.col(0, 0, .44, W, L, .30); p.col(0, L / 2 - .02, 0, W, .05, 1.15); p.col(0, -L / 2 + .02, 0, W, .05, .82)
def frame_bed(p, W, L, z, lad=None):
    [bx(p, s * (W / 2 - .018), 0, z, .024, L - .14, .12, PINE, r=.004, grain=1) for s in (-1, 1)]; [bx(p, 0, s * (L / 2 - .035), z, W - .14, .026, .12, PINE, r=.004, grain=0) for s in (-1, 1)]; slats(p, W - .06, -L / 2 + .12, L / 2 - .12, z + .045, 11)
def rungs(p, x, y, z0, z1, w, axis, n, up=0):
    for s in (-1, 1): a = (x + (s * w / 2 if axis == 'x' else 0), y + (s * w / 2 if axis == 'y' else 0)); bx(p, *a, z0, .034 if axis == 'x' else .028, .028 if axis == 'x' else .034, z1 - z0 + up, PINE, r=.005, grain=2)
    for i in range(n): z = z0 + (z1 - z0) * (i + .75) / n; (p.cyl(x - w / 2, y, z, .016, w, PINE, seg=8, axis='x', bev=0) if axis == 'x' else p.cyl(x, y + w / 2, z, .016, w, PINE, seg=8, axis='y', bev=0))
@prop('bunk_bed')
def _(p):
    """pine bunk, bedding in gingham. One lies under the lower bed (32 cm free) and looks up at the slats"""
    W, L, H = 1.02, 2.03, 1.74; X, Y = W / 2 - .034, L / 2 - .034
    for sx in (-1, 1):
        for sy in (-1, 1): bx(p, sx * X, sy * Y, 0, .064, .064, H, PINE, r=.010, grain=2)
    frame_bed(p, W, L, .33); frame_bed(p, W, L, 1.13); [bx(p, 0, Y, q, W - .12, .022, .10, PINE, r=.004, grain=0) for q in (.58, .74, 1.38, 1.54)]; [bx(p, 0, -Y, q, W - .12, .022, .08, PINE, r=.004, grain=0) for q in (.56,)]
    [bx(p, s * X, .0 if s < 0 else .18, q, .020, L - .13 if s < 0 else L - .50, .085, PINE, r=.004, grain=1) for s in (-1, 1) for q in (1.42, 1.57)]; bx(p, X, -.72, 1.25, .024, .05, .405, PINE, r=.004); [bx(p, -.19 - .13, -Y, 1.42 + i * .15, .34, .020, .085, PINE, r=.004, grain=0) for i in range(2)]
    rungs(p, .19, -Y - .001, .0, 1.62, .36, 'x', 6, .10)
    for z in (.425, 1.225): puff(p, 0, 0, z, W - .10, L - .10, .13, LW, r=.035, crown=.006, n=4)
    p.grid(lambda u, v: ((u - .5) * (W - .09), -.34 + 1.10 * (v - .5), .562 + .012 * nz((u * 4, v * 5, 0), 1) + .008 * sin(v * 21) * sin(pi * u) - .022 * max(0, abs(2 * u - 1) - .88) / .12), 16, 12, 'mat_w2h_gingham', metres=(.92, 1.1)); p.grid(lambda u, v: ((u - .5) * (W - .08), .21 + .20 * v, .570 + .018 * sin(pi * v)), 10, 3, LW, metres=(.9, .2))
    pillow2(p, 0, .74, .55, .66, .42, .13, 'mat_w2h_gingham', rx=10, seed=3, dent=.02); pillow2(p, .02, .74, 1.35, .66, .42, .13, 'mat_w2h_gingham', rx=9, seed=6)
    drape(p, .03, -.42, 1.70, 1.30, 1.18, 'mat_w2h_linen_blue', 32, 28, 900, 46, stiff=7, bend=.4, thick=.008, hem=.014, sm=2, grow=.02)
    tag(p, 13, X + .034, -Y, 1.30, face='x', drop=.05); [p.col(sx * X, sy * Y, 0, .07, .07, H) for sx in (-1, 1) for sy in (-1, 1)]; p.col(0, 0, .34, W, L, .24); p.col(0, 0, 1.13, W, L, .26); p.col(.19, -Y, 0, .42, .05, 1.1)
@prop('loft_bed')
def _(p):
    """loft bed 90 x 200 for the room that pretends to be small: ladder built into the long side, one lies on top behind the guard rail"""
    W, L, H = 1.07, 2.03, 2.0; X, Y = W / 2 - .037, L / 2 - .037
    for sx in (-1, 1):
        for sy in (-1, 1): bx(p, sx * X, sy * Y, 0, .07, .07, H, PINE, r=.010, grain=2)
    frame_bed(p, W, L, 1.50); [bx(p, 0, s * Y, q, W - .14, .022, .09, PINE, r=.004, grain=0) for s in (-1, 1) for q in (1.74, 1.88)]; bx(p, 0, Y, .34, W - .14, .022, .12, PINE, r=.004, grain=0); bx(p, -X, 0, .34, .022, L - .14, .12, PINE, r=.004, grain=1); bx(p, 0, Y, .95, W - .14, .022, .10, PINE, r=.004, grain=0)
    bx(p, -X, 0, 1.74, .022, L - .14, .09, PINE, r=.004, grain=1); bx(p, -X, 0, 1.88, .022, L - .14, .09, PINE, r=.004, grain=1); [bx(p, X, -.26, q, .022, L - .58, .09, PINE, r=.004, grain=1) for q in (1.74, 1.88)]; bx(p, X, .50, 1.50, .030, .055, .49, PINE, r=.004, grain=2)
    [p.cyl(X, .945, .26 + i * .26, .017, .44, PINE, seg=8, axis='y', bev=0) for i in range(5)]; bx(p, X, .50, 0, .045, .05, 1.52, PINE, r=.006, grain=2)
    puff(p, 0, 0, 1.60, W - .12, L - .12, .13, LW, r=.035, crown=.006, n=4); pillow2(p, 0, -.74, 1.725, .66, .42, .13, 'mat_w2h_linen_mustard', rx=-9, seed=3, dent=.03)
    drape(p, .03, .30, 1.98, .92, 1.10, 'mat_w2h_quilt_sage', 26, 28, 800, 40, stiff=7, bend=.4, thick=.008, hem=.018, sm=2, grow=.04)
    p.grid(lambda u, v: (.02 + (u - .5) * .92, -.42 + .30 * v, 1.745 + .035 * sin(pi * v) + .008 * sin(u * 17 + v * 3)), 12, 4, LW, metres=(.9, .3))
    with p.at(-.20, .78, 1.755, rz=20): bx(p, 0, 0, 0, .15, .21, .028, MT, 'darkteal', r=.002); bx(p, .003, 0, .003, .148, .204, .022, MT, 'cream', r=0)
    tag(p, 6, X + .036, -.30, 1.735, face='x', drop=.05); [p.col(sx * X, sy * Y, 0, .10, .10, 2.0) for sx in (-1, 1) for sy in (-1, 1)]; p.col(0, 0, 1.50, W, L, .27)
@prop('cot')
def _(p):
    """nursery: white cot with bars, a mobile that has stopped, a tucked blanket. Nobody was ever in it"""
    W, L = .72, 1.32; m = 'mat_w2h_lacq_cream'
    for s in (-1, 1):
        y = s * (L / 2 - .018); H = .92 if s > 0 else .80
        p.prism(0, y, .10, [(-W / 2, 0), (W / 2, 0), (W / 2, H - .16)] + [(W / 2 * cos(pi * t / 10), H - .16 + .06 * sin(pi * t / 10)) for t in range(1, 10)] + [(-W / 2, H - .16)], .026, m, r=.007, grain=2)
        for q in (-1, 1): p.cyl(q * (W / 2 - .06), y, .025, .022, .02, MT, 'black', seg=12, axis='x'); bx(p, q * (W / 2 - .05), y, .04, .03, .024, .07, m)
        for z in (.30, .80): bx(p, s * (W / 2 - .02), 0, z, .026, L - .05, .036, m, r=.006, grain=1)
        [p.bar((s * (W / 2 - .02), -L / 2 + .09 + i * .0814, .33), (s * (W / 2 - .02), -L / 2 + .09 + i * .0814, .81), .0075, m, None, 6, caps=False) for i in range(15)]
    bx(p, 0, 0, .33, W - .07, L - .05, .02, PINE, r=0); puff(p, 0, 0, .35, W - .09, L - .06, .10, LW, r=.03, crown=.006, n=4)
    p.grid(lambda u, v: ((u - .5) * (W - .08), -.22 + .80 * (v - .5), .462 + .010 * nz((u * 4, v * 4, 1), 1) + .006 * sin(v * 15) - .02 * max(0, abs(2 * u - 1) - .86) / .14), 12, 12, 'mat_w2h_quilt_pink', metres=(.64, .8)); p.grid(lambda u, v: ((u - .5) * (W - .07), .17 + .11 * v, .468 + .014 * sin(pi * v)), 8, 3, LW, metres=(.6, .1)); pillow2(p, 0, .46, .45, .40, .28, .07, LW, seed=1, n=6)
    p.tube(cr([(W / 2 - .02, .50, .80), (W / 2 - .02, .50, 1.18), (.26, .50, 1.33), (.05, .44, 1.34), (0, .42, 1.31)], 6), .009, m, None, 7)
    with p.part('mobile', pivot=(0, .42, 1.30)):
        for a in (20, 110): p.bar((-.13 * cos(rad(a)), .42 - .13 * sin(rad(a)), 1.285), (.13 * cos(rad(a)), .42 + .13 * sin(rad(a)), 1.285), .005, PINE, None, 6)
        for i, (a, c, h) in enumerate(((20, 'mustard', .17), (110, 'teal', .13), (200, 'coral', .15), (290, 'sky', .19))):
            x, y = .125 * cos(rad(a)), .42 + .125 * sin(rad(a)); p.bar((x, y, 1.285), (x, y, 1.285 - h), .0009, MT, 'bone', 3, caps=False); z = 1.285 - h
            if i % 2 == 0: p.prism(x, y, z - .05, [(.032 * cos(pi / 2 + k * pi / 5) * (1 if k % 2 == 0 else .45), .028 + .032 * sin(pi / 2 + k * pi / 5) * (1 if k % 2 == 0 else .45)) for k in range(10)], .012, MT, c, r=.002, seg=1)
            else: p.ball(x, y, z - .025, .026, MT, c, seg=10, rings=6)
    p.extra['spin'] = 'mobile'; tag(p, 10, W / 2 - .005, -.30, .795, face='x', drop=.045); p.col(0, 0, 0, W, L, .92)
# ================================================================== cupboards
@prop('wardrobe_slat')
def _(p):
    """four louvred doors, hollow: from inside the light comes in stripes. Clothes were pushed to both ends, so there is room for one in the middle"""
    W, D, H = 1.98, .60, 2.13; m = 'mat_w2h_lacq_cream'
    bx(p, 0, .02, 0, W - .04, D - .06, .08, m); carcass(p, W, D - .024, H - .11, m, .022, z=.08, y=.012); bx(p, 0, 0, H - .03, W + .03, D + .03, .03, m, r=.008); p.box(0, -.006, H - .055, W + .012, D + .012, .026, m, r=.006, seg=1)
    bx(p, 0, .012, 1.80, W - .05, D - .05, .018, m); p.cyl(-W / 2 + .022, .02, 1.72, .013, W - .044, STEEL, 'steel', seg=10, axis='x')
    w = (W - .044) / 4
    for i in range(4): leaf(p, f'door_{i + 1}', (i - 1.5) * w, -D / 2 - .001 + .001, .085, w - .003, H - .15, m, hinge=-1 if i % 2 == 0 else 1, style='slat2', n=30, fr=.052, hw='knob', hz=.98)
    r = random.Random(8); M_ = ['mat_w2h_linen_navy', 'mat_w2h_linen_grey', 'mat_w2h_tweed', 'mat_w2h_linen_oat', 'mat_w2h_linen_wine']
    for i, x in enumerate((-.90, -.815, -.72, .78, .87)): garment(p, x, .02, 1.71, M_[i], w=.42, l=[.80, .95, .78, .90, .74][i], seed=i, rz=90 + r.uniform(-6, 6), sleeve=False)
    p.box(-.62, .05, 1.819, .42, .30, .14, 'mat_w2h_carton', r=.004, seg=1); p.lathe(.45, .03, 1.82, [(0, 0), (.17, 0), (.175, .02), (.175, .15), (.18, .152), (.18, .19), (.172, .20), (0, .20)], 'mat_w2h_linen_rose', seg=20); [pillow2(p, -.05, .03, 1.82 + i * .06, .46, .36, .08, LW, seed=i, n=6) for i in range(2)]
    with p.part('door_4'): tag(p, 4, w + .026, -D / 2 - .022, 1.065, drop=.045)
    [p.col(s * (W / 2 - .012), 0, 0, .03, D, H) for s in (-1, 1)]; p.col(0, D / 2 - .012, 0, W, .03, H); p.col(0, 0, H - .06, W, D, .06)
@prop('closet_home', recenter=False)
def _(p):
    """built-in closet of the teenager's room: two old panelled doors with cream paint that never quite shut, one rail, one single wire hanger (part `hanger`, turns on the rail). No back: a staff door stands in the wall behind it.
    The same closet stands in Danny's bedroom"""
    W, D, H = 1.10, .95, 2.20; m = 'mat_w2h_lacq_cream'; y0 = -D / 2
    for s in (-1, 1): bx(p, s * (W / 2 - .02), .012, 0, .04, D - .024, H, 'mat_w2h_offwhite', r=.002); p.box(s * (W / 2 - .045), y0 + .011, 0, .09, .022, H, m, r=.005, seg=1, grain=2); bx(p, s * (W / 2 - .05), y0 + .09, 0, .018, .02, H - .10, m, r=.002); bx(p, s * (W / 2 - .047), .06, 0, .014, D - .16, .09, m, r=.003, grain=1)
    p.box(0, y0 + .011, H - .10, W, .022, .10, m, r=.005, seg=1, grain=0); p.box(0, y0 + .006, H - .012, W + .0, .035, .012, m, r=.003, seg=1, grain=0); bx(p, 0, .01, H - .02, W - .06, D - .03, .02, 'mat_w2h_offwhite'); bx(p, 0, .10, 1.86, W - .08, D - .38, .02, m, r=.003, grain=0)
    [bx(p, s * (W / 2 - .05), .10, 1.80, .02, D - .40, .06, m, r=.002) for s in (-1, 1)]; p.cyl(-W / 2 + .04, .06, 1.755, .0135, W - .08, STEEL, 'steel', seg=10, axis='x', bev=0); [p.lathe(s * (W / 2 - .04), .06, 1.755, [(0, 0), (.028, 0), (.028, .004), (.018, .010), (.0136, .010)], STEEL, 'steel', 12, axis='x' if s < 0 else 'x') for s in (-1,)]
    w = (W - .182) / 2
    for i in range(2): leaf(p, f'door_{i + 1}', (i - .5) * w, y0 + .0005, .012, w - .003, H - .115, m, hinge=-1 if i == 0 else 1, t=.030, style='shaker2', fr=.075, hz=.98, hcol='brass')
    [p.cyl(s * (w - .002) , y0 - .003, z, .006, .07, STEEL, 'brass', seg=8, bev=.001) for s in (-1, 1) for z in (.22, 1.80)]
    with p.part('hanger', pivot=(-.12, .06, 1.7685)):
        with p.at(-.12, .06, 1.7685, rz=78):
            q = [(0, 0, -.060), (.0, 0, -.036), (.0165, 0, -.022), (.0165, 0, -.006), (0, 0, .0025), (-.013, 0, -.004), (-.0155, 0, -.012)]; p.tube(cr(q, 4), .0014, STEEL, 'grey', 5); p.tube([(0, 0, -.055), (.02, 0, -.068), (.185, 0, -.150), (.205, 0, -.163), (.19, 0, -.168), (-.19, 0, -.168), (-.205, 0, -.163), (-.185, 0, -.150), (-.02, 0, -.068), (0, 0, -.055)], .0014, STEEL, 'grey', 5)
    p.extra['hanger'] = 'hanger'; card(p, 'w2_drawing', -W / 2 + .0405, .22, 1.32, .15, face='x', mat='mat_w2h_paper'); 
    with p.part('door_1'): tag(p, 4, -.04, y0 - .02, .985, drop=.03)
    [p.col(s * (W / 2 - .02), 0, 0, .04, D, H) for s in (-1, 1)]; p.col(0, 0, H - .05, W, D, .05)
@prop('bookcase')
def _(p):
    """bookcase for a study that nobody studies in: real spines, a gap where somebody took one out, a fern of plastic, a globe"""
    W, D, H = .88, .30, 1.94; m = WAL; r = random.Random(5); carcass(p, W, D, H - .06, m, .022, z=.06); bx(p, 0, .01, 0, W - .03, D - .04, .06, m); bx(p, 0, -.006, H - .028, W + .015, D + .012, .028, m, r=.008, grain=0); Z = [.082, .42, .75, 1.08, 1.40]
    for z in Z[1:]: bx(p, 0, .002, z - .02, W - .046, D - .02, .02, m, grain=0)
    x = W / 2 - .026; books(p, -x, x - .22, -.10, Z[0], r, h=(.24, .30)); books(p, -x + .16, x, -.10, Z[1], r); books(p, -x, x - .30, -.10, Z[2], r, h=(.17, .24)); books(p, -.02, x, -.10, Z[3], r, h=(.18, .25)); books(p, -x, -.08, -.10, Z[4], r, h=(.18, .22))
    for i in range(4): bx(p, x - .11, -.01, Z[0] + i * .033, .20, .25, .031, MT, r.choice(BOOKC), r=.002)
    p.ball(-.24, .0, Z[3] + .135, .092, GL, 'sand', seg=18, rings=10); p.torus(-.24, 0, Z[3] + .135, .102, .005, STEEL, 'brass', 24, 5, axis='y', a0=-60, a1=240); p.lathe(-.24, 0, Z[3], [(0, 0), (.055, 0), (.055, .010), (.012, .022), (.010, .035), (0, .035)], WAL, seg=14)
    p.box(-.30, .0, Z[1], .13, .17, .10, 'mat_w2h_linen_wine', r=.006, seg=1); p.lathe(x - .15, .0, Z[2], [(0, 0), (.045, 0), (.062, .05), (.05, .11), (.032, .13), (.036, .14), (0, .138)], GL, 'bone', 16); p.box(.20, .02, Z[4], .17, .02, .22, WAL, r=.004, seg=1); p.quad(.20, .0095, Z[4] + .11, .14, .19, 'w2_style_2', 'mat_w2h_prints'); tag(p, 12, W / 2 - .012, -D / 2 - .003, 1.36, drop=.05); p.col(0, 0, 0, W, D, H)
@prop('tv_bench')
def _(p):
    """low bench for the television; one flap, two drawers, a dead video recorder in the open shelf"""
    W, D, H = 1.6, .40, .45; m = WAL; [turned(p, sx * (W / 2 - .09), sy * (D / 2 - .06), 0, .13, .017, m, seg=8, k=1) for sx in (-1, 1) for sy in (-1, 1)]; carcass(p, W, D, H - .12, m, .02, z=.12); [bx(p, x, 0, .14, .018, D - .02, H - .16, m, grain=2) for x in (-.27, .27)]
    [drawer(p, .53, -D / 2 - .001, .145 + i * .142, .49, .136, m, hw='pull', hcol='gunmetal') for i in range(2)]; leaf(p, 'flap', -.53, -D / 2 - .001, .142, .50, .285, m, hinge=-1, t=.02, style='slab', hw='bar', hcol='gunmetal'); bx(p, 0, .01, .28, .52, D - .06, .012, m)
    p.box(0, -.02, .292, .42, .28, .085, PL, 'black', r=.006, seg=1); bx(p, -.06, -.1615, .335, .20, .003, .026, GL, 'charcoal', r=0); [bx(p, .10 + i * .03, -.162, .315, .02, .004, .010, PL, 'grey', r=0) for i in range(3)]; [bx(p, -.14 + i * .034, -.04, .142, .028, .19, .105, MT, c, r=0) for i, c in enumerate(('charcoal', 'burgundy', 'charcoal', 'navy', 'bone', 'charcoal'))]; tag(p, 18, .53, -D / 2 - .028, .36, drop=.045); p.col(0, 0, 0, W, D, H)
# ================================================================== seats and tables
@prop('sofa_corner')
def _(p):
    """corner sofa in rust corduroy: the seats have sunk where people tried them, one cushion lies as somebody left it"""
    m = 'mat_w2h_cord_rust'; W, D = 2.58, .93; [bx(p, x, y, 0, .06, .06, .07, WAL, r=.004) for x in (-1.2, -.35, .5, 1.2) for y in (-.38, .38)]
    puff(p, 0, 0, .065, W, D, .24, m, r=.03, crown=0, n=6, bulge=.003, wr=.002)
    for i, x in enumerate((-.86, -.02, .78)): w = (.86, .80, .78)[i]; puff(p, x, -.075 if i else -.02, .295, w, .74 if i else .84, .165, m, r=.05, crown=.035, n=5, pipe=.005, seed=i, dent=((.05, .02, .03, .2), (-.08, 0, .045, .22), (.0, .05, .025, .2))[i])
    puff(p, .10, .375, .30, W - .22, .18, .39, m, r=.06, crown=.0, n=6, bulge=.0); puff(p, -1.20, 0, .30, .18, D, .39, m, r=.06, crown=0, n=5, bulge=0); puff(p, 1.215, -.01, .10, .15, D - .02, .50, m, r=.06, crown=.012, n=4)
    for i, x in enumerate((-.0, .77)):
        with p.at(x, .245, .44, rx=-13): puff(p, 0, 0, 0, .77, .17, .41, m, r=.07, crown=.02, n=4, bulge=.02, seed=4 + i, both=True)
    with p.at(-1.05, -.0, .44, rz=90, rx=-13): puff(p, 0, 0, 0, .74, .17, .41, m, r=.07, crown=.02, n=4, bulge=.02, seed=7, both=True)
    with p.at(-.72, .235, .45, rz=20, rx=-16): puff(p, 0, 0, 0, .52, .16, .38, m, r=.07, crown=.02, n=4, bulge=.02, seed=8, both=True)
    pillow2(p, .92, .10, .47, .42, .42, .14, 'mat_w2h_linen_mustard', rx=62, rz=-14, seed=3, n=8); pillow2(p, -.62, -.06, .475, .42, .42, .13, 'mat_w2h_tweed', rx=6, rz=32, seed=5, n=8)
    tag(p, 2, 1.18, -.478, .54, drop=.05); p.col(0, 0, 0, W, D, .44); p.col(.0, .36, .44, W, .20, .38); p.col(-1.18, 0, .44, .20, D, .38); p.col(1.21, 0, .44, .15, D, .18)
CHINA = GL
def plate_set(p, x, y, rz=0, glass=True, napkin='mat_w2h_linen_wine', z=.0, cut=True, col='ivory', r=.13):
    with p.at(x, y, z, rz=rz):
        p.lathe(0, 0, 0, [(0, .004), (r * .60, .003), (r * .64, .007), (r, .020), (r * .985, .0235), (r * .66, .011), (0, .008)], CHINA, col, 20); p.lathe(0, 0, .009, [(0, .003), (r * .42, .002), (r * .46, .006), (r * .74, .017), (r * .72, .020), (r * .46, .009), (0, .007)], CHINA, col, 18)
        if napkin: p.prism(0, 0, .022, [(-.05, -.0), (.05, 0), (0, .085)], .03, napkin, r=.004, seg=1); p.torus(0, 0, .034, .018, .004, STEEL, 'steel', 10, 4, axis='y') if 0 else None
        if cut:
            for s, w in ((-1, .020), (1, .016)): p.box(s * (r + .025), .01, 0, .009, .11, .0022, STEEL, 'steel', r=.0008, seg=1); p.box(s * (r + .025), .085, .0005, w, .055, .0022, STEEL, 'steel', r=.0008, seg=1)
        if glass: p.lathe(r * .78, r + .035, 0, [(0, .001), (.032, .001), (.031, .004), (.004, .008), (.0035, .075), (.012, .085), (.034, .115), (.036, .15), (.031, .185), (.0295, .185), (.034, .15), (.032, .117), (.010, .090), (0, .088)], 'mat_pane', seg=14)
def table_cloth_col(q, W, D, H): q.box(0, 0, H - .03, W, D, .03, MT, 'white', r=.012, seg=2)
@prop('dining_table')
def _(p):
    """laid for six for years: the cloth hangs down to the seats (one hides under it), plastic grapes, a runner, a candle that was never lit, one place where somebody has eaten from the plate"""
    W, D, H = 2.36, 1.02, .735; m = WAL; [turned(p, sx * (W / 2 - .10), sy * (D / 2 - .10), 0, H - .10, .042, m) for sx in (-1, 1) for sy in (-1, 1)]; [bx(p, 0, s * (D / 2 - .10), H - .12, W - .26, .022, .09, m, grain=0) for s in (-1, 1)]; [bx(p, s * (W / 2 - .10), 0, H - .12, .022, D - .26, .09, m, grain=1) for s in (-1, 1)]; p.box(0, 0, H - .03, W, D, .028, m, r=.008, seg=1)
    drape(p, 0, 0, H + .02, W + .62, D + .62, LW, 60, 34, 2100, 70, stiff=7, bend=.18, thick=.006, hem=.010, sm=1, mass=.3, grow=.035, col_extra=lambda q: q.box(0, 0, H - .06, W + .022, D + .022, .064, MT, 'white', r=.012, seg=2))
    with p.at(0, 0, H + .0125):
        for i, x in enumerate((-.78, 0, .78)):
            for s in (-1, 1): plate_set(p, x, s * .345, 0 if s < 0 else 180, napkin='mat_w2h_linen_wine' if (i, s) != (2, -1) else None)
        with p.at(.86, -.33, .014, rz=31): bx(p, 0, 0, 0, .009, .16, .002, STEEL, 'steel', r=0)
        p.quad(.77, -.35, .0165, .10, .09, 'w2_yourroom', 'mat_w2h_paper', 'z', crop=(.02, .1, .12, .5)) if 0 else None
        p.lathe(0, 0, 0, [(0, 0), (.09, 0), (.10, .012), (.05, .03), (.06, .055), (.19, .085), (.20, .095), (.185, .092), (.05, .066), (0, .064)], GL, 'bone', 24)
        for i in range(17): a = i * 2.4; q = .013 * math.sqrt(i) * 1.9; p.ball(.03 + q * cos(a), q * sin(a), .105 + .045 * (1 - q / .11) + .006 * sin(i * 5), .0165, GL, 'plum', seg=8, rings=5)
        [p.ball(-.09 + i * .06, -.07 + .05 * (i % 2), .118, .034, GL, c, seg=12, rings=7) for i, c in enumerate(('darkred', 'mustard'))]
        for s in (-1, 1): p.lathe(s * .36, 0, 0, [(0, 0), (.042, 0), (.044, .008), (.016, .022), (.010, .05), (.017, .08), (.009, .11), (.019, .135), (.021, .15), (0, .15)], STEEL, 'brass', 14); p.cyl(s * .36, 0, .15, .0105, .20, MT, 'ivory', seg=10, bev=.002); p.bar((s * .36, 0, .35), (s * .36 + .001, 0, .359), .0012, MT, 'charcoal', 4)
    tag(p, 7, W / 2 + .012, .18, H - .02, face='x', drop=.03); p.col(0, 0, H - .06, W, D, .07); [p.col(sx * (W / 2 - .10), sy * (D / 2 - .10), 0, .08, .08, H) for sx in (-1, 1) for sy in (-1, 1)]
@prop('garden_table')
def _(p):
    """folding slatted table, varnish gone where the sun of the skylight reached it; a citronella bucket and two plastic lemonades"""
    W, D, H = 1.18, .78, .735; m = 'mat_wood_raw'
    [p.box(0, -D / 2 + .046 + i * .0858, H - .022, W, .074, .022, m, r=.004, seg=1, grain=0) for i in range(9)]; [bx(p, x, 0, H - .05, .035, D - .05, .028, m, r=.002, grain=1) for x in (-.45, .45)]
    for x in (-.42, .42):
        for s in (-1, 1): p.tube([(x + s * .016, -s * .33, .0), (x + s * .016, s * .33, H - .05)], .021, m, None, 4, sx=.6)
        p.cyl(x - .03, 0, H / 2 - .024, .007, .06, STEEL, 'steel', seg=8, axis='x')
    for y in (-.31, .31): p.cyl(-.42, y, .05 if y < 0 else .05, .012, .84, m, seg=6, axis='x', bev=0)
    p.lathe(.12, .06, H, [(0, 0), (.055, 0), (.068, .10), (.071, .102), (.066, .10), (.0, .085)], STEEL, 'mustard', 18); p.tube(cr([(.052, .06, H + .09), (.06, .02, H + .06), (.12, -.012, H + .045), (.18, .02, H + .06), (.188, .06, H + .09)], 4), .002, STEEL, 'steel', 5)
    for x, y in ((-.28, -.16), (-.12, .20)): p.lathe(x, y, H, [(0, .002), (.027, 0), (.034, .125), (.032, .125), (.026, .005), (0, .006)], 'mat_plastic_clear', seg=14); p.lathe(x, y, H + .004, [(0, 0), (.0255, 0), (.031, .09), (0, .09)], 'mat_pal_gloss', 'peach', 14); p.bar((x - .02, y, H + .01), (x + .035, y + .01, H + .19), .003, PL, 'red', 6)
    tag(p, 14, .52, -D / 2 + .004, H - .02, drop=.05); p.col(0, 0, H - .05, W, D, .06); p.col(-.42, 0, 0, .08, .70, H - .05); p.col(.42, 0, 0, .08, .70, H - .05)
@prop('garden_chair')
def _(p):
    """folding garden chair to the table"""
    m = 'mat_wood_raw'; 
    for s in (-1, 1): x = s * .215; p.tube([(x, -.24, 0), (x, .10, .46), (x, .235, .88)], .017, m, None, 4, sx=.7); p.tube([(x * .86, .24, 0), (x * .86, -.19, .43)], .016, m, None, 4, sx=.7)
    [p.box(0, -.17 + i * .062, .435 - i * .004, .40, .050, .016, m, r=.003, seg=1, grain=0) for i in range(7)]
    for z in (.56, .66, .76, .84): y = .10 + (z - .46) * .32 - .012; bx(p, 0, y, z, .43, .014, .055, m, r=.003, grain=0)
    p.cyl(-.19, .19, .06, .010, .38, m, seg=6, axis='x', bev=0); p.col(0, 0, 0, .46, .46, .46); p.col(0, .17, .46, .46, .08, .42)

# ================================================================== kitchen, bath, utility
@prop('kitchen_island')
def _(p):
    """island in sage green with a butcher's top: sink without a pipe, plastic bread, a knife block in which one knife is missing"""
    W, D, H = 1.96, .86, .90; m = 'mat_w2h_lacq_sage'; bx(p, 0, .03, 0, W - .16, D - .20, .10, MT, 'charcoal'); bx(p, 0, .02, .10, W - .06, D - .10, H - .145, m, r=.004); y0 = -D / 2 + .05
    p.box(0, 0, H - .042, W, D, .042, OAK, r=.007, seg=1, grain=0); w = (W - .10) / 4
    for i in range(4):
        x = (i - 1.5) * w; drawer(p, x, y0, H - .195, w - .006, .14, m, hw='cup', hcol='brass')
        if i != 3: leaf(p, None, x, y0, .115, w - .006, H - .32, m, hinge=1 if i % 2 else -1, t=.02, fr=.06, hz=.50)
        else: [drawer(p, x, y0, .115 + k * .194, w - .006, .188, m, hw='cup', hcol='brass') for k in range(3)]
    for s in (-1, 1): bx(p, s * (W / 2 - .025), .02, .10, .018, D - .10, H - .145, m, r=.003); [bx(p, s * (W / 2 - .014), .02 + k * (D - .16) / 2, .10, .012, .06, H - .15, m, r=.002, grain=2) for k in (-1, 1)]; [bx(p, s * (W / 2 - .014), .02, q, .012, D - .22, .06, m, r=.002) for q in (.10, H - .108)]
    p.bar((W / 2 + .018, -.22, H - .10), (W / 2 + .018, .22, H - .10), .007, STEEL, 'brass', 8); [p.bar((W / 2 - .02, q, H - .10), (W / 2 + .018, q, H - .10), .005, STEEL, 'brass', 6) for q in (-.2, .2)]; drape(p, W / 2 + .018, .04, H - .085, .10, .42, 'mat_w2h_gingham', 6, 18, 160, 26, rz=0, thick=.004, hem=0, ground=False, stiff=6, bend=.2) if 0 else p.grid(lambda u, v: (W / 2 + .018 + (.011 + .006 * sin(u * 9)) * (1 if v < .5 else -1) * min(1, abs(v - .5) * 14), -.10 + .24 * u, H - .092 - .30 * abs(v - .5) * 2 * (1 if v < .5 else .82) + .0), 8, 22, 'mat_w2h_gingham', metres=(.24, .6))
    with p.at(-.52, .02, H): p.box(0, 0, -.004, .56, .44, .012, STEEL, 'steel', r=.005, seg=1); bx(p, 0, -.01, .0082, .46, .34, .001, MT, 'gunmetal', r=0); loft(p, [(.19, .13, .0086), (.20, .14, .0092), (.225, .165, .0094), (.232, .172, .0125)][::-1], STEEL, 'grey', 24, 5, caps=(False, True), cy=-.01); p.cyl(0, -.01, .009, .035, .003, STEEL, 'steel', seg=16, bev=.001); tap(p, 0, .185, .006, .24, .19)
    with p.at(.18, -.10, H, rz=12): p.box(0, 0, 0, .42, .27, .022, 'mat_wood_dark', r=.005, seg=1, grain=0); p.meta([(-.07, .02, .072, .055, 1.0, .9, .85), (0, .02, .078, .058, 1.0, .9, .9), (.07, .02, .072, .055, 1, .9, .85)], 'mat_w2h_crust', None, res=.018, tris=260); [p.box(-.155 - .012 * i, .02, .024 + .008 * i, .012, .10, .10, MT, 'bread', r=.004, seg=1) for i in range(0)]
    with p.at(.70, .20, H, rz=-24):
        p.prism(0, 0, 0, [(-.07, 0), (.075, 0), (.03, .20), (-.055, .235)], .11, WAL, r=.006, seg=1, axis='x', grain=2)
        for i in range(5):
            if i == 3: continue
            with p.at(-.036 + (i % 3) * .036, .005 - .03 * (i // 3), .213 - .012 * (i // 3) - (i // 3) * .003, rx=-22): p.box(0, 0, 0, .018, .024, .088, PL, 'black', r=.005, seg=1); [p.cyl(-.0095, 0, q, .003, .019, STEEL, 'steel', seg=6, axis='x', bev=0) for q in (.02, .06)]
    tag(p, 15, -.62, y0 - .03, H - .13, drop=.045); p.col(0, 0, 0, W, D, H)
@prop('bathtub')
def _(p):
    """cast bath on brass feet: a grey tide mark although no water ever came to this floor, a towel over the rim"""
    m = 'mat_w2h_enamel'; e = 2.5; A, B = .84, .365
    outer = [(.40, .17, .115, 2.2), (.58, .235, .125, 2.3), (.70, .285, .20, 2.4), (.755, .315, .34, 2.5), (.775, .325, .46, 2.5), (.79, .335, .52, 2.5), (.82, .352, .535, 2.5), (A, B - .004, .552, 2.5), (A, B - .004, .568, 2.5), (.825, .352, .580, 2.5), (.80, .336, .576, 2.5), (.778, .318, .55, 2.5), (.755, .302, .44, 2.5), (.71, .278, .28, 2.5), (.62, .232, .185, 2.4), (.44, .16, .158, 2.2), (.2, .08, .152, 2.0)]
    loft(p, outer, m, n=36); loft(p, [(.7575, .3035, .425, 2.5), (.7605, .3055, .441, 2.5)], MT, 'stone', 36, caps=(False, False)) if 0 else None
    p.grid(lambda u, v: (lambda a: (ring(1, 1, 36, 2.5)[int(round(u * 36)) % 36][0] * (.7525 - .002 + .0095 * v), ring(1, 1, 36, 2.5)[int(round(u * 36)) % 36][1] * (.3000 - .002 + .0080 * v), .425 + .034 * v))(0), 36, 1, MT, 'stone', flip=True)
    for sx in (-1, 1):
        for sy in (-1, 1): p.tube(cr([(sx * .60, sy * .20, .16), (sx * .64, sy * .245, .13), (sx * .655, sy * .265, .075), (sx * .65, sy * .26, .035)], 4), [.020, .021, .022, .022, .022, .020, .018, .017, .016, .015, .014, .014, .014], STEEL, 'brass', 8); p.ball(sx * .653, sy * .263, .022, .022, STEEL, 'brass', seg=12, rings=7)
    p.cyl(.36, 0, .153, .024, .004, STEEL, 'steel', seg=16, bev=.001); p.lathe(.742, 0, .44, [(0, .010), (.026, .008), (.028, 0)], STEEL, 'steel', 14, axis='x') if 0 else p.lathe(.752, 0, .44, [(.030, 0), (.028, .007), (0, .009)][::1], STEEL, 'steel', 14, axis='-y') if 0 else None
    bx(p, 0, .334, .574, .22, .055, .008, STEEL, 'brass', r=.002); [(p.lathe(s * .08, .335, .582, [(0, 0), (.018, 0), (.014, .02), (.013, .045), (0, .046)], STEEL, 'brass', 12), [p.bar((s * .08 - .026 * cos(q), .335 - .026 * sin(q), .636), (s * .08 + .026 * cos(q), .335 + .026 * sin(q), .636), .0055, STEEL, 'brass', 6) for q in (.4, .4 + pi / 2)], p.cyl(s * .08, .335, .622, .008, .02, STEEL, 'brass', seg=10)) for s in (-1, 1)]; p.tube(cr([(0, .335, .582), (0, .335, .66), (0, .30, .70), (0, .24, .69), (0, .215, .655)], 5), .011, STEEL, 'brass', 8)
    Q = [(outer[k][0], outer[k][1], outer[k][2]) for k in (3, 4, 5, 6, 7, 8, 9, 10, 11, 12)] + [(.735, .291, .36)]; side = lambda x, a, b: b * (1 - min(1, abs(x) / a) ** 2.5) ** .4; TW = [(-.44, .19), (.0, .0)]
    def tow(u, v): i_ = v * (len(Q) - 1); k = min(len(Q) - 2, int(i_)); t = i_ - k; a, b, z = [Q[k][q] * (1 - t) + Q[k + 1][q] * t for q in range(3)]; x = -.44 + .30 * (u - .5) * (1 + .05 * sin(v * 7)); o = .009 + .004 * sin(u * 13 + v * 2) * (1 - .6 * sin(pi * v)); y_ = -side(x, a, b); return (x, y_ + (-o if k < 5 else o), z + (.009 if 4 <= k <= 6 else 0))
    p.grid(tow, 14, 20, 'mat_w2h_linen_sage', metres=(.30, .7)); p.grid(lambda u, v: (lambda q: (q[0], q[1] - .003 + .0015 * v, q[2]))(tow(u, .05 + .02 * v)), 14, 1, LW, metres=(.3, .02))
    tag(p, 5, .50, -B, .57, drop=.05); p.col(0, 0, 0, 1.66, .70, .16); [p.col(0, s * .335, .1, 1.62, .05, .48) for s in (-1, 1)]; [p.col(s * .80, 0, .1, .06, .64, .48) for s in (-1, 1)]
@prop('bathtub_curtain', recenter=False)
def _(p):
    """the same bath behind its curtain: oval rail on two posts, cloth (part `curtain`, gathers at its left end) outside the rim down to the ankle, a hand's breadth open at the right"""
    REG['bathtub'][0](p); a, b, zt = .90, .425, 1.98; P = ring(a, b, 40, 3.2); p.tube([(x, y, zt) for x, y in P], .011, STEEL, 'brass', 8, closed=True)
    for s in (-1, 1): p.tube([(s * .80, .425, 0), (s * .80, .425, zt)], .013, STEEL, 'brass', 10); p.lathe(s * .80, .425, 0, [(0, 0), (.045, 0), (.045, .006), (.018, .016), (0, .016)], STEEL, 'brass', 14); p.ball(s * .80, .425, zt + .008, .019, STEEL, 'brass', seg=10, rings=6)
    Q = ring(a, b, 200, 3.2); k0, k1 = 83, 188; path = [Vector((*Q[i % 200], 0)) for i in range(k0, k1 + 1)]; n = len(path) - 1
    def cl(u, v, o=0, z0=.16, z1=1.955):
        t = u * n; i = min(n - 1, int(t)); q = path[i].lerp(path[i + 1], t - i); d = (path[i + 1] - path[i]).normalized(); nr = Vector((d.y, -d.x, 0)); z = z0 + (z1 - z0) * v; w = (.016 + .012 * (1 - v)) * sin(u * 2 * pi * 21 + 1.2 * sin(u * 11)) + .016 * (1 - v) * nz((u * 6, z, 0), 1.2); q = q + nr * (w + o); return (q.x, q.y, z + .006 * sin(u * 2 * pi * 21))
    with p.part('curtain', pivot=(path[0].x, path[0].y, zt)):
        p.grid(cl, 126, 6, 'mat_w2h_linen_oat', metres=(2.9, 1.8)); p.grid(lambda u, v: cl(u, v, .0025, .16, .20), 126, 1, LW, metres=(2.9, .04)); [p.torus(*cl((i + .5) / 16, 1)[:2], zt + .001, .018, .0022, STEEL, 'brass', 10, 4, axis='y') for i in range(16)]
    p.extra['curtain_open'] = 'scale `curtain` along x to .25 at its pivot'
@prop('shower', recenter=False)
def _(p):
    """shower cabin, complete with everything but water. The curtain (part `curtain`, gathered at the left end of the rail when open) is printed cloth to the knee and clear plastic below: feet can be seen"""
    W, D, H = .95, .95, 2.10; m = 'mat_w2h_white'; loft(p, [(W / 2 - .02, D / 2 - .02, 0), (W / 2, D / 2, .02), (W / 2, D / 2, .115), (W / 2 - .01, D / 2 - .01, .125), (W / 2 - .045, D / 2 - .045, .125), (W / 2 - .06, D / 2 - .06, .075), (.10, .10, .060)], 'mat_w2h_enamel', n=40, e=14); p.cyl(0, 0, .058, .045, .005, STEEL, 'steel', seg=18, bev=.001); [p.cyl(.022 * cos(q), .022 * sin(q), .0632, .006, .0006, MT, 'black', seg=6, bev=0) for q in (0, 1.57, 3.14, 4.71)]
    for s in (-1, 1): bx(p, s * (W / 2 - .02), .005, .12, .022, D - .04, H - .14, m, r=.003); [p.box(s * (W / 2 - .02), y, .12, .034, .034, H - .13, PL, 'lightgrey', r=.005, seg=1) for y in (-D / 2 + .02, D / 2 - .02)]; bx(p, s * (W / 2 - .02), 0, H - .035, .034, D - .05, .028, PL, 'lightgrey', r=.004)
    bx(p, 0, D / 2 - .015, .12, W - .06, .018, H - .14, m, r=.003); [bx(p, 0, D / 2 - .0255, .55 + i * .30, W - .07, .003, .006, MT, 'stone', r=0) for i in range(5)]; [bx(p, x, D / 2 - .0255, .14, .006, .003, H - .18, MT, 'stone', r=0) for x in (-.22, .22)]
    y = D / 2 - .025; p.bar((.02, y - .035, 1.0), (.02, y - .035, 1.86), .010, STEEL, 'steel', 10); [p.box(.02, y - .018, z, .026, .04, .026, STEEL, 'steel', r=.006, seg=1) for z in (1.02, 1.83)]; p.box(.02, y - .022, 1.0 - .11, .26, .045, .045, STEEL, 'steel', r=.014, seg=2); [p.cyl(.02 + s * .145 - .02, y - .022, .912, .024, .04, STEEL, 'steel', seg=14, axis='x') for s in (-1, 1)]
    with p.at(.02, y - .05, 1.70, rx=32): p.cyl(0, 0, -.12, .011, .15, STEEL, 'steel', r2=.014, seg=10); p.lathe(0, 0, .02, [(0, 0), (.02, 0), (.052, .028), (.054, .038), (.048, .042), (0, .042)], STEEL, 'steel', 18, axis='y')
    p.tube(cr([(.02, y - .045, .89), (-.10, y - .10, .72), (-.20, y - .12, .85), (-.16, y - .10, 1.2), (-.02, y - .06, 1.54), (.02, y - .05, 1.60)], 6), .006, STEEL, 'grey', 6)
    bx(p, .28, y - .05, 1.12, .20, .10, .008, 'mat_plastic_clear', r=.002); p.box(.25, y - .05, 1.129, .055, .035, .15, PL, 'mint', r=.010, seg=2); p.cyl(.25, y - .05, 1.279, .010, .02, PL, 'white', seg=10); p.box(.32, y - .05, 1.128, .06, .04, .02, GL, 'ivory', r=.008, seg=2)
    p.cyl(-W / 2 + .03, -D / 2 + .035, 2.02, .012, W - .06, STEEL, 'steel', seg=10, axis='x', bev=0)
    with p.part('curtain', pivot=(-W / 2 + .045, -D / 2 + .035, 2.02)):
        x0, w = -W / 2 + .045, W - .09; yc = -D / 2 + .035; wave = lambda u, z: yc + (.022 + .010 * (2 - z) / 2) * sin(u * 2 * pi * 8 + .8 * sin(u * 9)) + .012 * (2 - z) * nz((u * 4, z, 0), 1.1)
        p.grid(lambda u, v: (x0 + w * u, wave(u, .56 + 1.42 * v), .56 + 1.42 * v), 64, 5, 'mat_w2h_linen_sage', metres=(1.5, 1.42)); p.grid(lambda u, v: (x0 + w * u, wave(u, .15 + .41 * v), .15 + .41 * v), 64, 2, 'mat_plastic_clear'); p.grid(lambda u, v: (x0 + w * u, wave(u, .55 + .02 * v) - .0015, .55 + .02 * v), 64, 1, MT, 'cream')
        [p.torus(x0 + w * (i + .5) / 10, yc, 2.018, .019, .0022, PL, 'white', 12, 4, axis='x') for i in range(10)]
    tag(p, 20, W / 2 - .02, -D / 2 - .001, 1.32, drop=.05); p.col(0, 0, 0, W, D, .12); [p.col(s * .455, 0, 0, .04, D, H) for s in (-1, 1)]; p.col(0, D / 2 - .012, 0, W, .03, H)
@prop('basin_home')
def _(p):
    """washstand: basin in one piece with its top, two doors, a towel that has never been wet, one toothbrush too many"""
    W, D, H = .80, .47, .86; m = 'mat_w2h_lacq_blue'; bx(p, 0, .03, 0, W - .08, D - .12, .08, MT, 'charcoal'); carcass(p, W - .03, D - .05, H - .115, m, .018, z=.08, y=.015, top=False); w = (W - .036) / 2
    [leaf(p, None, (i - .5) * w, -D / 2 + .024, .085, w - .004, H - .125, m, hinge=-1 if i == 0 else 1, t=.018, fr=.055, hz=.60) for i in range(2)]; basin_top(p, W, D, .032, 0, 0, H - .035, .25, .155, .115, 'mat_w2h_enamel', dy=-.025); p.cyl(0, -.025, H - .118, .020, .003, STEEL, 'steel', seg=14, bev=.001); tap(p, 0, .185, H - .002, .13, .13)
    p.lathe(-.30, .16, H - .002, [(0, .003), (.030, 0), (.034, .095), (.032, .095), (.028, .006), (0, .006)], 'mat_pane', seg=16)
    for i, (c, a) in enumerate((('sky', 12), ('coral', -10), ('mustard', 4))): q = rad(a); p.bar((-.30 + .012 * (i - 1), .16, H + .006), (-.30 + .012 * (i - 1) + .17 * sin(q), .165 + .01 * i, H + .17), .0028, PL, c, 6); p.box(-.30 + .012 * (i - 1) + .165 * sin(q), .158 + .01 * i, H + .145, .009, .014, .024, PL, 'white', r=.002, seg=1)
    p.box(.30, .145, H - .002, .085, .06, .022, GL, 'ivory', r=.009, seg=2); [p.box(.28, -.10, H - .002 + i * .024, .17, .15, .024, 'mat_w2h_linen_' + ('white', 'rose')[i % 2], r=.010, seg=2) for i in range(0)]
    tag(p, 9, 0, -D / 2 + .012, .60, drop=.04) if 0 else None; p.col(0, 0, 0, W, D, H)
@prop('washer')
def _(p):
    """washing machine with the door ajar-able (part `door`); one red sock left in the drum"""
    W, D, H = .60, .57, .855; m = 'mat_w2h_white'; y = -D / 2; R = .165; zc = .43
    # front with a round hole: ring of quads from circle to rectangle
    n = 40; vs, fs = [], []; zl, zh = .075, .735; Wf = W / 2 - .004
    for i in range(n): a = 2 * pi * i / n; c, s = cos(a), sin(a); k = min(Wf / max(abs(c), 1e-6), ((zh - zc) if s > 0 else (zc - zl)) / max(abs(s), 1e-6)); vs += [(R * c, y, zc + R * s), (k * c, y, zc + k * s)]
    fs = [[2 * i, 2 * i + 1, 2 * ((i + 1) % n) + 1, 2 * ((i + 1) % n)] for i in range(n)]; p.add(vs, fs, m); p.add([(-Wf, y, zl), (Wf, y, zl), (Wf, y, zh), (-Wf, y, zh)] + [(vs[2 * i + 1]) for i in range(n)], [[4 + (0 + 3) % n, 1, 4 + 2]] if 0 else [], m) if 0 else None
    for cx, cz in ((-1, zl), (1, zl), (-1, zh), (1, zh)):   # corners the ring leaves open
        A = [i for i in range(n) if (cos(2 * pi * i / n) * cx > 0) and ((sin(2 * pi * i / n) > 0) == (cz == zh))]; P1 = [vs[2 * i + 1] for i in A if abs(abs(vs[2 * i + 1][0]) - Wf) < 1e-6]; P2 = [vs[2 * i + 1] for i in A if abs(abs(vs[2 * i + 1][0]) - Wf) >= 1e-6]
        if P1 and P2: a = max(P1, key=lambda q: abs(q[2] - zc)); b = max(P2, key=lambda q: abs(q[0])); t = [a, (cx * Wf, y, cz), b]; p.add(t if (Vector(t[1]) - Vector(t[0])).cross(Vector(t[2]) - Vector(t[0])).y < 0 else t[::-1], [[0, 1, 2]], m)
    [bx(p, s * (W / 2 - .006), 0, .012, .012, D - .002, H - .045, m, r=.004) for s in (-1, 1)]; bx(p, 0, D / 2 - .006, .012, W - .01, .012, H - .05, STEEL, 'lightgrey', r=0); p.box(0, .003, H - .034, W, D + .006, .034, m, r=.010, seg=2); bx(p, 0, .01, .012, W - .012, D - .02, .064, m); bx(p, 0, y - .001, .012, W - .008, .006, .06, m, r=.002); [p.cyl(sx * .24, sy * .22, 0, .018, .014, MT, 'black', seg=10) for sx in (-1, 1) for sy in (-1, 1)]
    bx(p, 0, y + .004, .738, W - .006, .016, H - .034 - .738, PL, 'lightgrey', r=.004); p.quad(.05, y - .0045, .7795, .46, .072, 'w2_washer', 'mat_w2h_prints_gloss'); p.box(-.225, y - .002, .745, .125, .014, .068, m, r=.005, seg=1); p.box(-.225, y - .012, .748, .10, .012, .014, m, r=.004, seg=1); p.lathe(.208 + .03, y - .004, .7795, [(0, .028), (.024, .027), (.027, .020), (.029, 0)][::-1], PL, 'white', 18, axis='y') if 0 else None
    kx = .05 + .46 * (330 / 420 - .5); p.lathe(kx, y - .004, .7795, [(.030, 0), (.027, .020), (.024, .026), (0, .026)], PL, 'white', 18, axis='y'); bx(p, kx, y - .032, .7795, .004, .003, .022, PL, 'charcoal', r=0)
    p.lathe(0, y, zc, [(R + .004, -.002), (R - .004, -.012), (.150, -.05), (.150, -.07), (.20, -.075), (.20, -.33), (0, -.335)], MT, 'gunmetal', 32, axis='y'); [bx(p, .188 * cos(a), .16, zc + .188 * sin(a), .02, .24, .02, STEEL, 'grey', r=.004) for a in (.5, 2.6, 4.7)]
    p.tube(cr([(-.05, -.08, zc - .172), (.03, -.05, zc - .168), (.075, .02, zc - .160), (.06, .07, zc - .165)], 4), [.028, .030, .031, .032, .034, .036, .034, .032, .030, .029, .028, .026, .022], 'mat_fabric_red', None, 8, sx=.5)
    with p.part('door', pivot=(-R - .045, y - .006, zc)): p.lathe(0, y - .002, zc, [(.150, 0), (.205, .0), (.207, .008), (.200, .022), (.170, .030), (.150, .026), (.146, .010)], PL, 'lightgrey', 36, axis='y'); p.lathe(0, y - .008, zc, [(.148, .010), (.140, .004), (.128, -.045), (.10, -.075), (0, -.085)], 'mat_glass_tint', seg=28, axis='y'); p.box(-R - .035, y - .010, zc - .045, .03, .018, .09, STEEL, 'steel', r=.004, seg=1); p.box(R + .022, y - .030, zc - .035, .020, .014, .07, PL, 'grey', r=.005, seg=1)
    card(p, 'w2_energy', .21, y - .0012, .62, .085, mat='mat_w2h_prints_gloss'); tag(p, 11, -.24, y - .012, .752, drop=.05); p.col(0, 0, 0, W, D, H)
@prop('freezer_chest')
def _(p):
    """chest freezer, empty and dry; the lid (part `lid`, hinge at the back) shuts with a rubber lip"""
    W, D, H = 1.38, .66, .885; m = 'mat_w2h_white'; t = .055; zb = .10; zt = H - .065
    for s in (-1, 1): p.box(s * (W / 2 - t / 2), 0, zb, t, D, zt - zb, m, r=.012, seg=2); p.box(0, s * (D / 2 - t / 2), zb, W - .02, t, zt - zb, m, r=.012, seg=2)
    bx(p, 0, 0, zb, W - .04, D - .04, .07, m); bx(p, 0, .02, .02, W - .08, D - .10, .09, MT, 'charcoal'); [bx(p, 0, s * (D / 2 - t - .001), zb + .06, W - 2 * t, .003, zt - zb - .062, STEEL, 'lightgrey', r=0) for s in (-1, 1)]; [bx(p, s * (W / 2 - t - .001), 0, zb + .06, .003, D - 2 * t, zt - zb - .062, STEEL, 'lightgrey', r=0) for s in (-1, 1)]; [p.cyl(sx * .58 - .01, sy * .25, .022, .022, .02, MT, 'black', seg=10, axis='x') for sx in (-1, 1) for sy in (-1, 1)]
    for i in range(9): p.bar((-W / 2 + .07 + i * .045, -D / 2 + t + .01, zt - .02), (-W / 2 + .07 + i * .045, -D / 2 + t + .01, zt - .24), .0022, STEEL, 'white', 4, caps=False); p.bar((-W / 2 + .07 + i * .045, D / 2 - t - .01, zt - .02), (-W / 2 + .07 + i * .045, D / 2 - t - .01, zt - .24), .0022, STEEL, 'white', 4, caps=False); p.bar((-W / 2 + .07 + i * .045, -D / 2 + t + .01, zt - .24), (-W / 2 + .07 + i * .045, D / 2 - t - .01, zt - .24), .0022, STEEL, 'white', 4, caps=False)
    [p.tube([(-W / 2 + .06, -D / 2 + t + .008, z), (-W / 2 + .44, -D / 2 + t + .008, z), (-W / 2 + .44, D / 2 - t - .008, z), (-W / 2 + .06, D / 2 - t - .008, z)], .0035, STEEL, 'white', 5, closed=True) for z in (zt - .018, zt - .24)]
    with p.part('lid', pivot=(0, D / 2 - .012, zt + .004)):
        bx(p, 0, 0, zt, W - .05, D - .05, .012, MT, 'charcoal', r=.003); puff(p, 0, -.004, zt + .010, W, D + .008, .046, m, r=.016, crown=.010, n=4, bulge=0, wr=0); p.box(0, -D / 2 - .012, zt + .012, .20, .028, .026, PL, 'grey', r=.008, seg=2); p.cyl(.05, -D / 2 - .025, zt + .024, .008, .003, STEEL, 'steel', seg=10, axis='y'); bx(p, 0, 0, zt - .002, W - .20, D - .20, .004, STEEL, 'lightgrey', r=0)
    bx(p, .48, -D / 2 - .001, .15, .24, .006, .08, PL, 'grey', r=.002); [p.cyl(.42 + i * .05, -D / 2 - .003, .19, .008, .004, PL, c, seg=10, axis='y') for i, c in enumerate(('darkgreen', 'darkred', 'charcoal'))]; [bx(p, .48 + .0, -D / 2 - .0015, .165, .20, .002, .003, MT, 'charcoal', r=0)]
    with p.part('lid'): tag(p, 16, -.40, -D / 2 - .008, zt + .025, drop=.05)
    card(p, 'w2_energy', .10, -D / 2 - .0015, .60, .09, mat='mat_w2h_prints_gloss'); [p.col(s * (W / 2 - t / 2), 0, 0, t, D, zt) for s in (-1, 1)]; [p.col(0, s * (D / 2 - t / 2), 0, W, t, zt) for s in (-1, 1)]; p.col(0, 0, 0, W, D, .17); p.col(0, 0, zt, W, D, .06)
@prop('fridge_home')
def _(p):
    """fridge-freezer with round shoulders; doors are parts (door_1 below, door_2 above), shelves with a few things somebody meant to come back for. A child's drawing under a magnet"""
    W, D, H = .68, .64, 1.79; m = 'mat_w2h_white'; t = .045; y0 = -D / 2 + .065; zm = 1.22; Db = D - .065
    for s in (-1, 1): p.box(s * (W / 2 - t / 2), y0 + Db / 2, .05, t, Db, H - .05, m, r=.016, seg=2)
    p.box(0, D / 2 - t / 2, .05, W - .02, t, H - .06, m, r=.006, seg=1); p.box(0, y0 + Db / 2, H - t, W - .02, Db, t, m, r=.016, seg=2); bx(p, 0, y0 + Db / 2, .05, W - .02, Db, .06, m); bx(p, 0, y0 + Db / 2, zm - .02, W - .06, Db - .004, .045, m); bx(p, 0, .03, 0, W - .06, D - .12, .05, MT, 'charcoal')
    [bx(p, 0, y0 + .02 + (Db - .07) / 2, z, W - 2 * t - .004, Db - .08, .006, 'mat_pane', r=0) for z in (.46, .72, .97)]; [bx(p, 0, y0 + .018, z, W - 2 * t, .006, .014, PL, 'lightgrey', r=0) for z in (.458, .718, .968)]; p.box(0, y0 + .24, .125, W - 2 * t - .02, .40, .20, 'mat_plastic_clear', r=.008, seg=1)
    p.box(-.17, y0 + .15, .727, .085, .085, .17, MT, 'white', r=.003, seg=1); p.prism(-.17, y0 + .15, .897, [(-.0425, 0), (.0425, 0), (0, .038)], .085, MT, 'sky', r=.001, seg=1); [p.cyl(x, y0 + .16, .467, .032, .10, 'mat_pane', seg=14) for x in (.10, .19)]; [p.cyl(x, y0 + .16, .470, .029, .07, GL, c, seg=12) for x, c in ((.10, 'darkred'), (.19, 'mustard'))]; [p.cyl(x, y0 + .16, .565, .034, .016, STEEL, 'brass', seg=14) for x in (.10, .19)]; p.lathe(.10, y0 + .2, .977, [(0, 0), (.06, 0), (.10, .05), (.097, .052), (.058, .006), (0, .006)], GL, 'bone', 18); p.box(-.16, y0 + .20, .977, .18, .24, .085, PL, 'blue', r=.012, seg=2)
    [bx(p, 0, y0 + Db / 2 + .02, 1.40, W - 2 * t, Db - .10, .006, STEEL, 'lightgrey', r=0)]
    for nme, z0, h in (('door_1', .055, zm - .055 - .006), ('door_2', zm + .004, H - zm - .006)):
        with p.part(nme, pivot=(W / 2 - .008, y0 - .004, z0)):
            p.box(0, y0 - .036, z0, W, .056, h, m, r=.018, seg=3); bx(p, 0, y0 - .006, z0 + .02, W - .05, .010, h - .04, MT, 'grey', r=.002); bx(p, 0, y0 - .003, z0 + .06, W - .14, .014, h - .12, m, r=.004)
            zz = z0 + h - .32 if nme == 'door_1' else z0 + .05; p.tube(cr([(-W / 2 + .045, y0 - .062, zz), (-W / 2 + .045, y0 - .088, zz + .03), (-W / 2 + .045, y0 - .092, zz + .13), (-W / 2 + .045, y0 - .088, zz + .23), (-W / 2 + .045, y0 - .062, zz + .26)], 3), .011, STEEL, 'lightgrey', 8)
            if nme == 'door_1': [p.box(0, y0 + .035, z, W - .16, .075, .055, 'mat_plastic_clear', r=.006, seg=1) for z in (.16, .50, .84)]; [p.ball(-.12 + i * .05, y0 + .03, .895, .021, MT, 'peach', sc=(1, 1, 1.25), seg=8, rings=6) for i in range(4)]; card(p, 'w2_drawing', .10, y0 - .0648, 1.00, .15, mat='mat_w2h_paper'); p.cyl(.10, y0 - .0645, 1.085, .014, .006, GL, 'darkred', seg=12, axis='y'); p.cyl(-.05, y0 - .0645, .80, .012, .006, GL, 'navy', seg=12, axis='y')
            else: card(p, 'w2_energy', .20, y0 - .0648, 1.58, .09, mat='mat_w2h_prints_gloss'); bx(p, 0, y0 - .0650, 1.72, .10, .002, .016, STEEL, 'steel', r=0)
    with p.part('door_2'): tag(p, 17, -W / 2 + .045, y0 - .09, 1.36, drop=.05)
    [p.col(s * (W / 2 - t / 2), 0, 0, t, D, H) for s in (-1, 1)]; p.col(0, D / 2 - .03, 0, W, .05, H); p.col(0, 0, H - .05, W, D, .05); p.col(0, 0, 0, W, D, .10)

# ================================================================== children's room, garden, signs
@prop('play_tent')
def _(p):
    """play house of cloth over four sticks: open at the front, flaps tied back, a mat and a cushion inside. One can sit in it unseen from three sides"""
    R, Z1, Z2 = .60, .98, 1.40; m = 'mat_w2h_linen_mustard'; c2 = 'mat_w2h_gingham'
    for sx in (-1, 1):
        for sy in (-1, 1): p.tube([(sx * (R + .015), sy * (R + .015), 0), (sx * (R - .005), sy * (R - .005), Z1), (sx * .035, sy * .035, Z2 + .03)], .013, PINE, None, 7); p.ball(sx * (R - .005), sy * (R - .005), Z1, .024, PINE, seg=8, rings=5)
    p.lathe(0, 0, Z2 - .02, [(0, 0), (.055, 0), (.06, .02), (.03, .06), (0, .065)], PINE, seg=12)
    sag = lambda u, v: -.030 * sin(pi * u) * sin(pi * v)
    for a in (90, 180, 270):   # walls: right, back, left
        with p.at(0, 0, 0, rz=a): p.grid(lambda u, v: ((u - .5) * 2 * (R + .012 * (1 - v)), -(R + .012 * (1 - v)) - sag(u, v) + .010 * sin(u * 21 + a) * (1 - v) + .006 * nz((u * 5, v * 4, a), 1), .012 + (Z1 - .012) * v), 14, 7, m, metres=(1.2, .96)); p.grid(lambda u, v: ((u - .5) * 2 * (R + .014 * (1 - v)), -(R + .016) - .006 - .010 * sin(u * 21 + a), .010 + .07 * v), 14, 1, c2, metres=(1.2, .07))
    for a in (0, 90, 180, 270):   # roof and its scalloped edge
        with p.at(0, 0, 0, rz=a):
            p.grid(lambda u, v: ((u - .5) * 2 * (R + .02) * (1 - .955 * v), -(R + .02) * (1 - .955 * v) + .045 * sin(pi * v) * sin(pi * u), Z1 + .012 + (Z2 - Z1) * v - .035 * sin(pi * v) * sin(pi * u)), 10, 6, c2, metres=(1.2, .72))
            vs, uv, fs = [], [], []; n = 7; t = 1.7
            for i in range(n * 4 + 1): u = i / (n * 4); x = (u - .5) * 2 * (R + .024); d = .05 + .055 * abs(sin(pi * u * n)) ** .6; vs += [(x, -(R + .024), Z1 + .016), (x, -(R + .036) - .006 * sin(u * 40), Z1 - d)]; uv += [(u * 1.2 * t, 0), (u * 1.2 * t, d * t)]
            fs = [[2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2] for i in range(n * 4)]; p.add(vs, fs, m, uv=uv)
    for s in (-1, 1): p.grid(lambda u, v: (s * (R - .01 - (.05 + .26 * (abs(v - .42) / .58) ** 1.2 * (1 if v > .42 else .55)) * u), -(R + .005) - .016 * sin(u * 16) * (1 - .3 * v) - .01, .01 + (Z1 - .01) * v), 10, 8, m, metres=(.35, .96), flip=s > 0); p.torus(s * (R - .035), -(R + .012), .425, .038, .007, MT, 'burgundy', 10, 5)
    p.box(0, .02, .0, 1.10, 1.08, .030, 'mat_w2h_quilt_sage', r=.014, seg=2); pillow2(p, -.26, .30, .03, .42, .42, .13, 'mat_w2h_linen_wine', rz=17, seed=2); pillow2(p, .28, .34, .03, .38, .38, .12, 'mat_w2h_gingham', rz=-31, seed=4, dent=.03)
    tag(p, 10, R + .02, -R - .02, Z1 - .13, drop=.05) if 0 else None; p.col(0, .60, 0, 1.24, .06, 1.35); [p.col(s * .60, 0, 0, .06, 1.24, 1.0) for s in (-1, 1)]
def boards(p, x0, x1, z0, z1, y, m, n, t=.016, axis='x', hole=None, r=0):
    """overlapping weatherboards on the plane y (outside = -y); hole = (x0,x1,z0,z1)"""
    h = (z1 - z0) / n
    for i in range(n):
        a, b = z0 + i * h, z0 + (i + 1) * h; S = [(x0, x1)]
        if hole and a < hole[3] - .01 and b > hole[2] + .01: S = [(x0, hole[0]), (hole[1], x1)]
        for u, v in S:
            if v - u > .01:
                with p.at((u + v) / 2, y, a, rx=-3.2): bx(p, 0, 0, 0, v - u, t, h + .012, m, r=r, grain=0)
@prop('garden_shed', recenter=False)
def _(p):
    """garden shed as shown in the catalogue: weatherboards in green, felt roof, one window, a ledged door (part `door`), hollow, tools on nails, a bag of soil. Light comes through between the boards"""
    W, D = 1.62, 1.24; Zw, Zr = 1.78, 2.13; m = 'mat_w2h_lacq_green'; raw = 'mat_wood_raw'; y0 = -D / 2; dw = .74; dx = -.14
    bx(p, 0, 0, 0, W + .02, D + .02, .035, raw); [bx(p, x, 0, .0351, .115, D - .02, .004, raw, r=0, grain=1) for x in [-.75 + i * .1155 * 1.0 + 0 for i in range(14)]]
    for sx in (-1, 1):
        for sy in (-1, 1): bx(p, sx * (W / 2 - .03), sy * (D / 2 - .03), .03, .045, .045, Zw - .04, raw, grain=2); bx(p, sx * (W / 2 + .008), sy * (D / 2 + .008), .02, .05, .05, Zw - .03, m, r=.004, grain=2)
    d0, d1 = dx - dw / 2, dx + dw / 2; boards(p, -W / 2, W / 2, .03, Zw, y0, m, 12, hole=(d0 - .03, W / 2 + .01, 0, 1.83)); boards(p, d1 + .035, W / 2, .03, 1.02, y0, m, 7); boards(p, d1 + .035, W / 2, 1.50, 1.83, y0, m, 2)
    with p.at(0, 0, 0, rz=180): boards(p, -W / 2, W / 2, .03, Zw, -D / 2, m, 12)
    for s, a in ((1, 90), (-1, -90)):
        with p.at(0, 0, 0, rz=a): boards(p, -D / 2, D / 2, .03, Zw, -W / 2, m, 12)
    for s in (-1, 1):   # gables
        with p.at(0, s * (D / 2 - .002), Zw - .02): p.prism(0, 0, 0, [(-W / 2, 0), (W / 2, 0), (W / 2, .03), (0, Zr - Zw + .005), (-W / 2, .03)], .018, m, r=0, grain=0); [bx(p, 0, s * .011, .06 + k * .105, (W - .12) * (1 - (.10 + k * .105) / (Zr - Zw + .03)), .006, .012, m, r=0) for k in range(3)]
    pitch = math.degrees(math.atan2(Zr - Zw, W / 2 + .06)); Ls = math.hypot(Zr - Zw, W / 2 + .06)
    for s in (-1, 1):
        with p.at(0, 0, Zr, ry=s * pitch):
            bx(p, s * Ls / 2, 0, -.022, Ls, D + .16, .018, raw, grain=1, r=0); bx(p, s * Ls / 2, 0, -.004, Ls + .012, D + .18, .008, MT, 'charcoal', r=.002); [bx(p, s * (Ls * k + .01), 0, .004, .014, D + .185, .004, MT, 'black', r=0) for k in (.33, .66)]
            [p.box(s * Ls / 2, q * (D / 2 + .092), -.075, Ls + .01, .016, .085, m, r=.003, seg=1, grain=0) for q in (-1, 1)]
    bx(p, 0, 0, Zr - .012, .10, D + .185, .012, MT, 'charcoal', r=.004); bx(p, 0, 0, Zw + .27, .04, D - .02, .05, raw, r=0, grain=1)
    # window with a cross bar and a curtain nobody asked for
    xw = (d1 + .035 + W / 2) / 2; ww = W / 2 - d1 - .06; [bx(p, xw, y0 - .010, z, ww + .03, .03, .04, 'mat_w2h_offwhite') for z in (1.01, 1.475)]; [bx(p, xw + s * (ww / 2 - .005), y0 - .010, 1.02, .04, .03, .48, 'mat_w2h_offwhite') for s in (-1, 1)]; bx(p, xw, y0 - .006, 1.04, .014, .018, .45, 'mat_w2h_offwhite'); bx(p, xw, y0 - .006, 1.255, ww, .018, .014, 'mat_w2h_offwhite'); bx(p, xw, y0, 1.03, ww, .003, .46, 'mat_pane', r=0); p.box(xw, y0 - .055, .955, ww + .04, .09, .07, raw, r=.004, seg=1); [p.ball(xw - ww / 2 + .05 + i * .062, y0 - .055 + .012 * (-1) ** i, 1.035, .030, 'mat_pal_leaf', 'olive', sc=(1, 1, .8), seg=7, rings=4) for i in range(5)]; [p.ball(xw - ww / 2 + .06 + i * .075, y0 - .072, 1.058, .016, MT, 'mustard', sc=(1, .7, 1), seg=7, rings=4) for i in range(4)]
    [bx(p, dx + s * (dw / 2 + .018), y0 - .004, .035, .036, .05, 1.75, m, grain=2) for s in (-1, 1)]; bx(p, dx, y0 - .004, 1.775, dw + .07, .05, .055, m, grain=0)
    with p.part('door', pivot=(d0 + .004, y0 - .010, .04)):
        n = 6; w = (dw - .008) / n; [bx(p, d0 + .004 + (i + .5) * w, y0 - .012, .045, w - .005, .018, 1.72, m, r=.002, grain=2) for i in range(n)]; [bx(p, dx, y0 + .008, z, dw - .05, .022, .085, raw, r=.002, grain=0) for z in (.20, .88, 1.56)]
        for za, zb in ((.285, .88), (.965, 1.56)): L = math.hypot(zb - za, dw - .12); p.tube([(d0 + .07, y0 + .008, za), (d1 - .07, y0 + .008, zb)], .030, raw, None, 4, sx=.4)
        [bx(p, d0 + .16, y0 - .024, z + .025, .30, .005, .03, 'mat_pal_metal', 'black', r=.001) for z in (.20, 1.56)]; bx(p, d1 - .075, y0 - .025, .92, .07, .008, .035, STEEL, 'black', r=.002); p.torus(d1 - .075, y0 - .034, .90, .018, .0045, STEEL, 'black', 12, 5, axis='y'); card(p, 'w2_tag_9', dx, y0 - .0225, 1.42, .10)
    # inside
    bx(p, W / 2 - .13, .05, 1.10, .20, D - .20, .018, raw, r=.002, grain=1); [p.lathe(W / 2 - .13, -.28 + i * .15, 1.118, [(0, 0), (.036, 0), (.050, .075), (.055, .075), (.055, .092), (.048, .092), (.044, .07), (0, .068)], MT, 'terracotta', 12) for i in range(4)]
    for x, k in ((-.52, 0), (-.30, 1)):
        p.bar((x, D / 2 - .055, .28), (x, D / 2 - .05, 1.52), .014, 'mat_w2h_beech', None, 7)
        if k == 0: p.grid(lambda u, v: (x + (u - .5) * .19 * (1 - .35 * max(0, .4 - v) / .4), D / 2 - .06 - .03 * (2 * u - 1) ** 2, .05 + .27 * v), 6, 5, STEEL, 'gunmetal'); p.torus(x, D / 2 - .05, 1.56, .045, .011, 'mat_w2h_beech', None, 12, 6, axis='y')
        else: bx(p, x, D / 2 - .055, .26, .36, .018, .018, STEEL, 'darkgreen', r=.003); [p.tube([(x - .165 + i * .037, D / 2 - .055, .265), (x - .165 + i * .037, D / 2 - .10, .235), (x - .165 + i * .037, D / 2 - .115, .19)], .004, STEEL, 'darkgreen', 5) for i in range(10)]
    puff(p, .55, .32, .04, .42, .30, .16, PL, 'darkgreen', r=.05, crown=.03, n=3, wr=.01); bx(p, .55, .165, .07, .24, .003, .09, MT, 'bone', r=0) if 0 else None
    p.col(0, .67, 0, 1.8, .04, 2.0); [p.col(s * (W / 2 + .01), 0, 0, .05, D + .04, 2.0) for s in (-1, 1)]; p.col((d1 + .035 + W / 2) / 2, y0, 0, W / 2 - d1 - .03, .05, 2.0); p.col((d0 - .03 - W / 2) / 2, y0, 0, d0 + W / 2, .05, 2.0); p.col(0, 0, 0, W, D, .035); p.col(0, 0, 1.95, W, D, .12)
def sign_post(p, reg, w, z=.86):
    p.lathe(0, .0, 0, [(0, 0), (.135, 0), (.14, .006), (.135, .014), (.04, .022), (.016, .035), (.014, .05), (0, .05)], STEEL, 'gunmetal', 24); p.cyl(0, 0, .03, .0095, z + .02, STEEL, 'gunmetal', seg=10, bev=0); h = w / PRN[reg][4]
    with p.at(0, 0, z, rx=-9): p.box(0, 0, 0, w + .024, .012, h + .024, WAL, r=.004, seg=1, grain=2); p.quad(0, -.0066, h / 2 + .012, w, h, reg, 'mat_w2h_prints_gloss'); p.box(0, .008, .03, .05, .02, .06, STEEL, 'gunmetal', r=.004, seg=1)
    p.col(0, 0, 0, .26, .26, 1.25)
@prop('set_sign')
def _(p): sign_post(p, 'w2_floorplan', .40, .94)
for _i in range(1, 21): prop(f'set_sign_{_i}')(lambda p, i=_i: sign_post(p, f'w2_room_{i}', .275, .90))
@prop('tape_outline')
def _(p):
    """room 20 on the bare floor in white tape: door, bed, chair, wardrobe. YOUR ROOM HERE! The bed is drawn a little too short for a grown man and too long for a child"""
    r = random.Random(3); c = 'ivory'
    def tape(a, b, w=.048):
        L = math.hypot(b[0] - a[0], b[1] - a[1]); n = max(1, round(L / .9)); ang = math.degrees(math.atan2(b[1] - a[1], b[0] - a[0]))
        with p.at((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, .0008, rz=ang + r.uniform(-.25, .25)):
            for i in range(n): x0 = -L / 2 + L * i / n; p.box(x0 + L / n / 2, r.uniform(-.002, .002), 0, L / n + .012, w, .0014 + .0004 * (i % 2), MT, c, r=0, seg=1)
    X, Y = 1.575, 1.075; R_ = lambda x0, y0, x1, y1: [tape((x0, y0), (x1, y0)), tape((x1, y0), (x1, y1)), tape((x1, y1), (x0, y1)), tape((x0, y1), (x0, y0))]
    tape((-X, Y), (X, Y)); tape((X, Y), (X, -Y)); tape((-X, Y), (-X, -Y)); tape((-X, -Y), (.35, -Y)); tape((1.15, -Y), (X, -Y)); [tape((1.15 - .8 * sin(a * pi / 12), -Y + .8 * cos(a * pi / 12)), (1.15 - .8 * sin((a + .55) * pi / 12), -Y + .8 * cos((a + .55) * pi / 12)), .03) for a in range(0, 6)]; tape((1.15, -Y), (1.15, -Y + .8), .03)
    R_(-1.45, -.72, -.55, .98); tape((-1.40, .55), (-.60, .55)); R_(-.30, .52, .62, .98); R_(1.05, .35, 1.48, .98)
    p.quad(-.62 + .72, -.36 - .02, .0026, 1.15, 1.15 / PRN['w2_yourroom'][4], 'w2_yourroom', 'mat_w2h_prints', 'z'); [bx(p, .10 + s * .60, -.36, .0010, .05, .10, .0022, MT, 'mustard', r=0) for s in (-1, 1)]
    with p.at(1.56, 1.06, .002, rz=40): p.grid(lambda u, v: ((u - .5) * .09, (v - .5) * .045, .002 + .03 * max(0, u - .4) ** 1.6), 6, 1, MT, c)
@prop('mirror_wall_home', wall=True)
def _(p):
    """tall mirror in an oak frame; the glass is the part `mirror`"""
    W, H = .80, 1.60; f = .065
    [p.prism(s * (W / 2 - f / 2), .0, 0, [(-f / 2, 0), (f / 2, 0), (f / 2, H), (-f / 2, H)], .036, OAK, r=.007, seg=2, grain=2) for s in (-1, 1)]; [p.prism(0, 0, z, [(-W / 2 + f, 0), (W / 2 - f, 0), (W / 2 - f, f), (-W / 2 + f, f)], .034, OAK, r=.006, seg=2, grain=0) for z in (0, H - f)]; bx(p, 0, .010, .03, W - .06, .010, H - .06, MT, 'brown', r=0)
    with p.part('mirror', pivot=(0, .002, H / 2)): p.quad(0, .002, H / 2, W - 2 * f + .004, H - 2 * f + .004, None, 'mat_w2h_mirror')
    p.extra['mirror'] = 'mirror'; tag(p, 4, W / 2 - .10, -.020, H - .03, drop=.05) if 0 else None
# ================================================================== televisions that show nothing
def crt(p, W, H, D, col='charcoal', tagn=8):
    """big tube set of the nineties: deep back, curved glass that mirrors the room"""
    f = .10; p.box(0, -D / 2 + f / 2, 0, W, f, H, PL, col, r=.022, seg=2); loft_ = [(W / 2 - .01, H / 2 - .015, 0), (W / 2 - .03, H / 2 - .03, .10), (W * .36, H * .37, D - f - .06), (W * .33, H * .33, D - f)]
    with p.at(0, -D / 2 + f - .004, H / 2, rx=-90): loft(p, loft_, PL, col, 28, 5)
    [bx(p, 0, .02 + i * .028, H * .5 + H * .43 - i * .012 - .010, W * .5, .008, .012, MT, 'black', r=0) for i in range(5)]
    sw, sh = W - .13, (W - .13) * .75; zc = H - .055 - sh / 2; p.quad(0, 0, 0, .001, .001, None, MT) if 0 else None
    def scr(u, v): x, z = 2 * u - 1, 2 * v - 1; k = 1 - .018 * z * z; q = 1 - .018 * x * x; return (x * sw / 2 * k, -D / 2 - .0025 - .020 * (1 - x * x) ** .8 * (1 - z * z) ** .8 + .004, zc + z * sh / 2 * q)
    fr = .012
    with p.part('screen_1', pivot=(0, -D / 2, zc)): p.grid(scr, 12, 10, 'mat_w2h_deadscreen', region=None, metres=(1, 1))
    ring_ = [(-sw / 2 - fr, zc - sh / 2 - fr), (sw / 2 + fr, zc - sh / 2 - fr), (sw / 2 + fr, zc + sh / 2 + fr), (-sw / 2 - fr, zc + sh / 2 + fr)]; p.tube([(x, -D / 2 + .001, z) for x, z in ring_], .010, PL, 'black', 6, closed=True)
    [bx(p, s * (sw / 2 + .034), -D / 2 - .002, zc - sh / 2, .022, .004, sh, MT, 'black', r=0) for s in (-1, 1)]; bx(p, 0, -D / 2 - .003, .018, sw * .9, .006, .035, PL, 'black', r=.002); [p.cyl(-.10 + i * .03, -D / 2 - .004, .036, .006, .005, PL, 'grey', seg=8, axis='y', bev=.001) for i in range(5)]; p.cyl(sw * .38, -D / 2 - .004, .036, .010, .006, PL, 'grey', seg=10, axis='y', bev=.001); bx(p, 0, -D / 2 - .0008, zc + sh / 2 + .022, .07, .002, .010, STEEL, 'steel', r=0)
    p.col(0, 0, 0, W, D, H); p.extra['screens'] = ['screen_1']; tag(p, tagn, W / 2 - .06, -D / 2 - .012, H + .002, drop=.03)
@prop('tv_dead')
def _(p): crt(p, .74, .60, .52)
@prop('tv_dead_small')
def _(p): crt(p, .46, .40, .40, 'lightgrey')
@prop('tv_dummy')
def _(p):
    """printed carton that plays a television for the show room; dented at one corner, nothing in it"""
    W, H = .92, .60; p.box(0, 0, .02, W, .085, H, MT, 'charcoal', r=.004, seg=1); h = (W - .07) / PRN['w2_tvdummy'][4]; p.quad(0, -.0432, .02 + H / 2, W - .07, H - .06, 'w2_tvdummy', 'mat_w2h_prints_gloss', sub=(4, 4)); [p.prism(s * .28, 0, 0, [(-.09, 0), (.09, 0), (0, .06)], .20, 'mat_w2h_carton', r=.001, seg=1, axis='x') for s in (-1, 1)]; bx(p, 0, .044, .10, .50, .002, .05, 'mat_w2h_carton', r=0); tag(p, 8, W / 2 - .08, -.046, H + .02, drop=.03)
# ================================================================== stock and dust sheets
def sheeted(p, build, w, d, z, nu, nv, tris, frames=60, **k):
    """a dust sheet over furniture; the furniture itself is only there for the fall and leaves its feet behind"""
    build(p); drape(p, 0, k.pop('dy', 0), z, w, d, 'mat_w2h_sheet', nu, nv, tris, frames, uv='1', stiff=8, bend=.35, thick=.010, hem=.010, mass=.35, sm=2, **k)
    keep = p.parts[p.name]; idx = [i for i, (f, m) in enumerate(zip(keep['f'], keep['m'])) if m == 'mat_w2h_sheet' or max(keep['v'][j].z for j in f) < .30]
    for a in 'fms': keep[a] = [keep[a][i] for i in idx]
    keep['uv'] = [keep['uv'][i] for i in idx]; used = sorted({j for f in keep['f'] for j in f}); mp = {j: i for i, j in enumerate(used)}; keep['v'] = [keep['v'][j] for j in used]; keep['f'] = [[mp[j] for j in f] for f in keep['f']]
@prop('sofa_sheeted')
def _(p):
    """sofa under a dust sheet with an address label"""
    def b(q): puff(q, 0, 0, .10, 1.80, .82, .32, 'mat_w2h_cord_sand', r=.04, n=4); [puff(q, s * .82, 0, .40, .16, .80, .22, 'mat_w2h_cord_sand', r=.05, n=3) for s in (-1, 1)]; puff(q, 0, .32, .40, 1.70, .18, .42, 'mat_w2h_cord_sand', r=.06, n=5, crown=.02); [turned(q, sx * .82, sy * .34, 0, .11, .022, WAL, seg=8, k=1) for sx in (-1, 1) for sy in (-1, 1)]
    sheeted(p, b, 2.75, 2.25, .92, 60, 50, 2600, 66); card(p, 'w2_sheetlabel', .30, -.455, .30, .10, mat='mat_w2h_paper') if 0 else None; p.col(0, 0, 0, 1.85, .85, .5); p.col(0, .32, .5, 1.75, .22, .35)
@prop('chair_sheeted')
def _(p):
    """wing chair under a dust sheet; whoever sits in the next one is not under a sheet"""
    def b(q): puff(q, 0, 0, .12, .72, .70, .30, 'mat_w2h_cord_sand', r=.04, n=3); [puff(q, s * .30, -.02, .40, .11, .64, .20, 'mat_w2h_cord_sand', r=.045, n=3) for s in (-1, 1)]; puff(q, 0, .27, .40, .60, .15, .58, 'mat_w2h_cord_sand', r=.055, n=4, crown=.03); [turned(q, sx * .30, sy * .28, 0, .13, .022, WAL, seg=8, k=1) for sx in (-1, 1) for sy in (-1, 1)]
    sheeted(p, b, 1.95, 2.0, 1.06, 46, 46, 2000, 66); p.col(0, 0, 0, .80, .78, .6); p.col(0, .27, .6, .66, .22, .42)
from m_service import pallet, cbox
@prop('pallet_rack')
def _(p):
    """stock rack: blue uprights, orange beams bent once by a fork, flat packs on edge, one bay emptied in a hurry"""
    p.remap = {'mat_carton': ('mat_w2h_carton', None)}
    W, D, H = 2.70, .96, 3.0; r = random.Random(6)
    for sx in (-1, 1):
        x = sx * (W / 2 - .05)
        for sy in (-1, 1): y = sy * (D / 2 - .05); bx(p, x, y, .006, .09, .075, H - .006, 'mat_paint_worn_blue', r=.004, grain=2); bx(p, x, y, 0, .14, .12, .008, 'mat_steel_dark', r=.001); [bx(p, x, y - sy * -.0382, .14 + i * .15, .016, .002, .05, MT, 'black', r=0) for i in range(19)] if sy < 0 else None
        Z = [.18, .78, 1.38, 1.98, 2.58]; [p.bar((x, (-1) ** i * (D / 2 - .09), z), (x, -(-1) ** i * (D / 2 - .09), z + .60 if i < 4 else z), .013, 'mat_paint_worn_blue', None, 6) for i, z in enumerate(Z)]; [p.bar((x, -(D / 2 - .09), z), (x, D / 2 - .09, z), .012, 'mat_paint_worn_blue', None, 6) for z in (.18, 2.85)]
    for z, sag in ((1.22, .018), (2.28, .006)):
        for sy in (-1, 1): y = sy * (D / 2 - .05); p.grid(lambda u, v: (0, 0, 0), 1, 1, MT, 'black') if 0 else [bx(p, (i - 1) * (W - .19) / 3, y, z - sag * (1 if i == 1 else .45), (W - .19) / 3 + .004, .045, .105, 'mat_w2h_beam', r=.004, grain=0) for i in range(3)]; [bx(p, s * (W / 2 - .115), y, z - .03, .045, .05, .17, 'mat_w2h_beam', r=.003) for s in (-1, 1)]
        [bx(p, x, 0, z + .10, .05, D - .10, .018, 'mat_wood_raw', r=0, grain=1) for x in (-1.0, -.5, 0, .5, 1.0)]; bx(p, 0, 0, z + .115, W - .22, D - .04, .014, 'mat_wood_raw', r=0, grain=0)
    lab = lambda x, y, z, w: card(p, 'w2_carton', x, y, z, w)
    z = .0
    with p.at(-.62, 0, 0): pallet(p)
    for i in range(4): bx(p, -.62 + r.uniform(-.02, .02), r.uniform(-.02, .02), .145 + i * .152, 1.10, .78, .148, 'mat_w2h_carton', r=.004); lab(-.75, -.418, .22 + i * .152, .19) if i in (1, 3) else None
    for i in range(5): t = .085; x = .30 + i * .105; w = .70 if i % 2 else .80; h = 1.02 - .06 * (i % 3); bx(p, x, .0, .0, t, w, h, 'mat_w2h_carton', r=.004); bx(p, x, -w / 2 - .001, .1, .03, .002, h - .2, MT, 'bone', r=0) if i % 2 else None
    p.cyl(1.02, .30, .0, .075, 1.16, 'mat_w2h_linen_wine', seg=14); p.cyl(1.03, .10, .0, .065, 1.10, 'mat_w2h_linen_sage', seg=14)
    z = 1.35; bx(p, -.70, .02, z, .95, .80, .20, 'mat_w2h_carton', r=.005); lab(-.60, -.3825, z + .10, .24); bx(p, -.66, .0, z + .202, .90, .76, .16, 'mat_w2h_carton', r=.005); bx(p, -.70, .04, z + .364, .92, .74, .18, 'mat_w2h_carton', r=.005); lab(-.86, -.3325, z + .45, .20); cbox(p, .62, .05, z, .62, .55, .46, rz=5); cbox(p, .60, .08, z + .462, .50, .46, .30, rz=-7)
    z = 2.41; puff(p, -.45, 0, z, 1.45, .85, .20, 'mat_w2h_film', r=.05, n=5, crown=.01, wr=.006); puff(p, -.43, .01, z + .20, 1.45, .85, .20, 'mat_w2h_film', r=.05, n=5, crown=.02, wr=.006); cbox(p, .78, 0, z, .58, .60, .40, rz=0)
    bx(p, 0, -D / 2 + .024, 2.31, .30, .003, .06, MT, 'mustard', r=0); bx(p, -.85, -D / 2 + .024, 1.245, .10, .003, .06, MT, 'bone', r=0); p.col(0, 0, 0, W, D, H)
MATS['mat_w2h_film'] = M('D8DCDD', smooth=.82, normal='T_w2_linen_N.jpg', ns=.25, tile=.8, detail=.5); MATS['mat_w2h_beam'] = T('paintworn', 'D2693A', smooth=.4, tile=.6)
@prop('mattress_stack', recenter=False)
def _(p):
    """two divan bases with a gap between them and three mattresses laid across: a cave 90 cm wide. Film torn at the front, a moving blanket on the floor inside, tidy"""
    for s in (-1, 1): puff(p, s * .72, 0, .06, .53, 1.42, .52, 'mat_w2h_linen_grey', r=.03, n=3, crown=0, wr=.002); [p.cyl(s * .72 + q * .2, k * .6, 0, .025, .06, MT, 'black', seg=8) for q in (-1, 1) for k in (-1, 1)]; bx(p, s * .72, -.712, .30, .44, .003, .015, MT, 'bone', r=0)
    sag = lambda k: (lambda x, y, z: (x, y, z - k * math.cos(min(1, abs(x) / .75) * pi / 2)))
    for i, (m, k) in enumerate((('mat_w2h_quilt_cream', .045), ('mat_w2h_film', .035), ('mat_w2h_quilt_blue', .028))): puff(p, (.03, -.02, .01)[i], (-.01, .03, 0)[i], .585 + i * .232, 1.98, 1.46, .225, m, r=.045, n=7, crown=.008, pipe=.006 if i != 1 else None, fn=sag(k), wr=.003 if i != 1 else .007, seed=i)
    card(p, 'w2_mattress', -.62, -.7475, .70, .20); card(p, 'w2_mattress', .55, -.7375, 1.16, .20); drape(p, .55, -.40, 1.36, .62, 1.10, 'mat_w2h_filmsheet', 16, 24, 420, 34, thick=.006, hem=0, stiff=5, bend=.6, rz=14, only=(p.name,), mass=.15)
    p.box(0, .02, 0, .86, 1.32, .030, 'mat_w2h_quilt_sage', r=.012, seg=2); pillow2(p, .10, .46, .028, .42, .30, .10, 'mat_w2h_linen_oat', rz=8, seed=3, dent=.03); [p.col(s * .72, 0, 0, .54, 1.44, .58) for s in (-1, 1)]; p.col(0, 0, .56, 2.0, 1.48, .72); p.col(0, .72, 0, 1.0, .04, .56)
MATS['mat_w2h_filmsheet'] = M('E8ECEC', smooth=.85, alpha=.34, normal='T_w2_linen_N.jpg', ns=.2, two=True, detail=.4)
@prop('box_furniture', recenter=False)
def _(p):
    """carton of a wardrobe, lying open at the front (part `flap`, hinge on top): one can crawl in and pull the flap down. Foam corners, a bag of screws, somebody's daylight coming through the hand hole"""
    W, D, H = 1.08, .92, 1.10; t = .008; c = 'mat_w2h_carton'
    [bx(p, s * (W / 2 - t / 2), 0, 0, t, D, H, c, r=0, grain=2) for s in (-1, 1)]; bx(p, 0, D / 2 - t / 2, 0, W, t, H, c, r=0, grain=2); bx(p, 0, 0, 0, W, D, t, c, r=0); bx(p, 0, 0, H - t, W, D, t, c, r=0)
    for s in (-1, 1):
        with p.at(s * (W / 2 - .012), -D / 2 + .004, 0, rz=s * 5): bx(p, 0, .17, .012, .005, .34, H - .03, c, r=0, grain=2)   # side leaves folded inwards
        with p.at(s * (W / 2 + .001), .05, H * .66, rz=0): bx(p, 0, 0, 0, .002, .12, .035, MT, 'black', r=0)
    with p.at(0, -D / 2 - .10, 0, rx=2): bx(p, 0, -.06, .001, W - .02, .30, .005, c, r=0)
    with p.part('flap', pivot=(0, -D / 2, H - .004)):
        with p.at(0, -D / 2, H - .004, rx=-72): bx(p, 0, -.003, -.62, W - .01, .005, .62, c, r=0, grain=2)
    [bx(p, sx * (W / 2 - .06), D / 2 - .06, z, .10, .10, .12, MT, 'white', r=.006) for sx in (-1, 1) for z in (.01, H - .14)]; [bx(p, s * .22, 0, H + .0006, .05, D + .002, .0012, MT, 'tan', r=0) for s in (-1, 1)] if 0 else bx(p, 0, .0, H + .0004, .055, D, .0012, MT, 'tan', r=0)
    [card(p, 'w2_carton', s * (W / 2 + .0008), .08, .42, .46, face='x' if s > 0 else '-x') for s in (-1, 1)]; card(p, 'w2_carton', 0, D / 2 + .0008, .5, .5, face='y'); bx(p, .10, .04, H + .001, .86, .46, .075, c, r=.004); card(p, 'w2_carton', -.08, -.1912, H + .038, .10, mat='mat_w2h_prints'); bx(p, .07, .06, H + .077, .80, .40, .06, c, r=.004)
    p.quad(-.18, .10, .0092, .30, .22, None, 'mat_w2h_throw', 'z') if 0 else p.box(.0, .12, t, .90, .60, .022, 'mat_w2h_linen_grey', r=.009, seg=2)
    [p.col(s * (W / 2 - .01), 0, 0, .02, D, H) for s in (-1, 1)]; p.col(0, D / 2 - .01, 0, W, .02, H); p.col(0, 0, H - .01, W, D, .15); p.col(0, 0, 0, W, D, .012)
