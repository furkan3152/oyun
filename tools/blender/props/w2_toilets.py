"""Second wave: toilets and janitor's closet. Fitted about 1979, cleaned every day by the same four people: chrome worn dull where hands go, lime where taps drip, laminate chipped to the brown core."""
from w2_backhouse import *
PO, LAM, KRAFT = H('porcelain', 'E2DDCF', craze=.5, lime=.5, grime=.4), H('paint', '6F8579', under='5A4028', chip=.55, gloss=.55, rust=0, grime=.45, peel=0), H('wood', '5A4028', gloss=.2)
CHR2 = H('metal', 'C6C8C8', gloss=.88, tarnish=.35, grime=.5); SST = H('metal', 'A7AAAB', gloss=.62, tarnish=.35, brushed=.8, grime=.55); SEAT = H('plastic', '1B1B1C', gloss=.62, scuff=.7); ENA = H('paint', 'D2CDBC', under='7C7E80', chip=.45, gloss=.6, rust=.35, peel=0)
WTR = 'mat_clear_smoke' if 'mat_clear_smoke' in MATS else 'mat_plastic_clear'
def ring(rx, yf, yb, z, n=40, sq=1., cx=0):
    """egg-shaped ring: half width rx, front at yf, back at yb; z number or function of the angle"""
    yc = yb - min(rx * 1.05, abs(yb - yf) * .45); out = []
    for i in range(n): a = 2 * pi * i / n; c, s = cos(a), sin(a); sg = lambda q: math.copysign(abs(q) ** sq, q); y = yc + (sg(s) * (yb - yc) if s > 0 else sg(s) * (yc - yf)); out.append((cx + rx * sg(c), y, z(a) if callable(z) else z))
    return out
def loft(p, rows, mat, flip=False, bot=True, top=True):
    n = len(rows[0]); vs = [q for r in rows for q in r]; fs = [[j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i] for j in range(len(rows) - 1) for i in range(n)]
    if bot: fs.append([i for i in range(n)][::-1])
    if top: fs.append([(len(rows) - 1) * n + i for i in range(n)])
    p.add(vs, [f[::-1] for f in fs] if flip else fs, mat)
@hprop('wc_pan', atlas='wash', size=1024, kk=1.6, print_scale=1.3)
def _(p):
    """floor pan with flush valve and an open-front seat; the seat (part) lifts, the lever (part) is pressed"""
    rows = [ring(*r, sq=.92) for r in ((.112, -.52, -.115, 0), (.115, -.525, -.112, .008), (.104, -.50, -.125, .035), (.100, -.495, -.13, .11), (.110, -.52, -.125, .19), (.138, -.580, -.105, .265), (.166, -.640, -.092, .325), (.180, -.672, -.085, .362), (.185, -.682, -.082, .378), (.184, -.681, -.083, .390), (.178, -.674, -.088, .396), (.150, -.642, -.175, .396), (.138, -.628, -.205, .391), (.128, -.616, -.222, .378), (.131, -.618, -.222, .360), (.122, -.600, -.235, .30), (.098, -.545, -.262, .235), (.070, -.480, -.300, .190), (.045, -.430, -.330, .160), (.020, -.395, -.360, .150))]; loft(p, rows, PO)
    p.lathe(0, -.392, .222, [(0, 0), (.080, .0004)], WTR, seg=20) if False else p.add([(x, y, .222) for x, y, _ in ring(.092, -.532, -.268, 0, 24)], [list(range(24))], WTR, uv=[(0, 0)] * 24)
    [p.lathe(s * .098, -.200, .010, [(.0125, 0), (.0125, .010), (.008, .018), (0, .020)], PO, seg=12) for s in (-1, 1)]
    # flush valve
    p.lathe(0, -.130, .392, [(.030, 0), (.030, .008), (.021, .016), (.021, .030), (.0165, .033)], CHR2, seg=20); p.tube([(0, -.130, .40), (0, -.130, .600)], .0155, CHR2, seg=14); p.lathe(0, -.130, .590, [(.0165, 0), (.023, .004), (.023, .034), (.019, .040), (.019, .060), (.028, .066), (.033, .078), (.033, .120), (.036, .124), (.036, .134), (.031, .148), (.018, .156), (0, .158)], CHR2, seg=24)
    p.tube([(0, -.130, .690), (0, 0, .690)], .0150, CHR2, seg=12); p.lathe(0, 0, .690, [(.040, 0), (.038, .008), (.022, .014), (.016, .015)], CHR2, seg=24, axis='y'); p.lathe(.050, -.130, .690, [(.0175, 0), (.0175, .022), (.010, .026)], CHR2, seg=14, axis='-x') if False else p.tube([(.030, -.130, .690), (.052, -.130, .690)], .0165, CHR2, seg=14)
    with p.part('flush', (.052, -.130, .690)): p.tube([(.050, -.130, .690), (.066, -.132, .690), (.112, -.146, .686), (.138, -.155, .684)], [.0095, .0085, .0088, .0098], CHR2, seg=12)
    [p.lathe(s * .072, -.130, .4115, [(.013, -.010), (.013, .010)], SEAT, seg=12, axis='x') for s in ()]
    with p.part('seat', (0, -.150, .412)):
        O, I = [], []
        for i in range(37): a = rad(-90 + 22) + (2 * pi - rad(44)) * i / 36; c, s = cos(a), sin(a); O.append((.186 * c, -.300 + (s * .150 if s > 0 else s * .388))); I.append((.112 * c, -.322 + (s * .100 if s > 0 else s * .300)))
        plate(p, 0, 0, .402, [O + I[::-1]], .021, SEAT, bev=.0065, seg=3); [p.box(s * .072, -.150, .402, .032, .034, .020, SEAT, r=.006) for s in (-1, 1)]; p.tube([(-.095, -.140, .412), (.095, -.140, .412)], .0062, CHR2, seg=8); [p.box(s * .13, y, .3965, .020, .032, .006, H('rubber', '6A6A64'), r=.002) for s in (-1, 1) for y in (-.52, -.27)]
    p.fx = [('hand', (.12, -.145, .69), .05, 1), ('drip', (0, -.27, .36), .17, .035, '7A4A22', .75), ('stain', (0, -.40, .20), .10, '8A7A56', .8), ('stain', (.10, -.12, 0), .10, '6A5A3E', .6), ('stain', (-.10, -.5, 0), .08, '6A5A3E', .5), ('worn', (.15, -.36, .42), .06, '4A4A48', .5), ('worn', (-.15, -.38, .42), .06, '4A4A48', .5), ('floor', .05, .6), ('drip', (0, -.13, .60), .18, .02, 'B8C0A8', .5)]; p.col(0, -.34, 0, .37, .56, .42); p.col(0, -.09, .42, .10, .18, .34)
def shoe(p, x, y, z=0):   # chrome foot of a pilaster
    p.box(x, y, z, .088, .048, .075, SST, r=.004)
@hprop('cubicle_panel', atlas='wash', size=1024, kk=2.4)
def _(p):
    """side wall of a cubicle: hangs 0.30 above the floor on brackets and a foot; scratches at sitting height"""
    p.box(0, 0, .30, 1.62, .026, 1.52, LAM, r=.0015); p.box(-.76, 0, .02, .09, .034, 1.98, LAM, r=.0015) if False else None
    p.box(-.79, 0, .05, .115, .034, 1.90, LAM, r=.0015); shoe(p, -.79, 0); p.box(-.79, 0, .0, .10, .042, .004, SST, r=.001); p.box(0, 0, 1.94, 1.70, .034, .036, SST, r=.004)
    for z in (.42, 1.70):
        for s in (-1, 1): p.box(.79, s * .021, z - .03, .060, .016, .060, SST, r=.002); [p.lathe(.79 + q, s * .029, z, [(.006, 0), (.006, .002), (0, .003)], SST, seg=8, axis='y' if s < 0 else '-y') for q in (-.016, .016)]
        p.box(.832, 0, z - .04, .012, .058, .080, SST, r=.002)
    for z in (.55, 1.60): [p.lathe(-.70, s * .017, z, [(.0085, 0), (.0085, .0022), (0, .003)], SST, seg=10, axis='y' if s < 0 else '-y') for s in (-1, 1)]
    p.fx = [('scuff', .30, .42, 1), ('hand', (-.74, -.02, 1.15), .16, .7), ('hand', (-.74, .02, 1.2), .16, .7), ('hand', (.15, -.014, .95), .22, .5), ('chip', (-.40, 0, .30), .06, 1), ('stain', (.30, -.013, .36), .16, '5A4A34', .5), ('dust', .4)]; p.col(0, 0, .28, 1.7, .04, 1.72); p.col(-.79, 0, 0, .12, .04, .3)
@hprop('cubicle_front', atlas='wash', size=1024, kk=2.2, print_scale=1.1)
def _(p):
    """front of a cubicle: two posts and a door (part) with gaps one can see through; the disc (part lock) shows green or red, the bolt (part) moves with it"""
    for s in (-1, 1): p.box(s * .41, 0, .05, .18, .032, 1.90, LAM, r=.0015); shoe(p, s * .41 - .02, 0) if False else p.box(s * .41, 0, 0, .110, .046, .078, SST, r=.004)
    p.box(0, 0, 1.944, 1.0, .040, .040, SST, r=.005); hx = -.312
    for z in (.36, 1.70): p.box(-.330, .0, z, .030, .046, .075, SST, r=.003); p.lathe(-.314, -.0, z + .008, [(.0095, 0), (.0095, .058)], CHR2, seg=12)
    p.box(.325, .024, 1.035, .020, .022, .075, CHR2, r=.003); p.box(.326, -.0, .93, .006, .034, .30, H('rubber', '2A2A2A'), r=.001)
    with p.part('door', (hx, 0, 1.05)):
        p.box(.0, 0, .30, .606, .026, 1.42, LAM, r=.0015)
        for z in (.36, 1.70 - .055): p.box(hx + .040, -.0145, z + .01, .060, .004, .050, SST, r=.001)
        yb = -.0135; p.lathe(.262, yb, 1.07, [(.0320, 0), (.0320, .004), (.0290, .007), (.0245, .007), (.0245, .003)], CHR2, seg=26, axis='y')
        p.box(.262, yb - .004, .965, .030, .010, .060, CHR2, r=.004); p.box(.262, .0165, 1.045, .066, .008, .050, CHR2, r=.003)
        with p.part('lock', (.262, yb - .0045, 1.07)): disc(p, .262, yb - .0042, 1.07, .0242, 'w2l_occ', gloss=.6, wear=.2); p.box(.262, yb - .0075, 1.0685, .012, .0022, .003, BLK, r=0)
        plate(p, .262, yb - .0060, 1.07, [[(.0243 * cos(t), .0243 * sin(t)) for t in np.linspace(-pi, 0, 15)] + [(.006, 0), (.006 * cos(pi * .5), .006), (-.006, 0)]], .0012, CHR2, bev=.0003, axis='y')   # half-moon cover: the window above it is green, turn `lock` by 180 degrees and it is red
        with p.part('bolt', (.262, .024, 1.07)): p.box(.285, .0235, 1.063, .078, .006, .014, CHR2, r=.002); p.lathe(.248, .027, 1.07, [(.0085, 0), (.0085, .010), (.006, .012), (0, .012)], CHR2, seg=14, axis='-y'); p.box(.248, .043, 1.063, .034, .008, .014, CHR2, r=.003)
        p.box(0, .0155, 1.60, .032, .005, .050, CHR2, r=.002); p.tube(cr([(0, .016, 1.615), (0, .050, 1.615), (0, .066, 1.635), (0, .066, 1.655)], 4), .0048, CHR2, seg=8); p.ball(0, .066, 1.658, .0075, H('rubber', '2A2A2A'), seg=10, rings=6); p.tube(cr([(0, .016, 1.608), (0, .036, 1.600), (0, .044, 1.612)], 4), .0042, CHR2, seg=8)
    p.fx = [('hand', (.20, -.014, 1.10), .13, 1), ('hand', (.26, .014, 1.02), .12, 1), ('scuff', .30, .48, 1), ('chip', (.30, 0, .30), .05, 1), ('chip', (-.30, 0, .30), .05, .8), ('chip', (.303, 0, 1.07), .06, .8), ('dust', .35), ('hand', (-.05, .014, 1.35), .25, .5)]; p.extra['door_gap'] = [.30, .009]; p.extra['lock'] = 'rotate part lock 180 degrees about z: red'; p.col(-.41, 0, 0, .18, .04, 2.0); p.col(.41, 0, 0, .18, .04, 2.0)
@hprop('urinal', atlas='wash', size=1024, kk=1.4, wall=True)
def _(p):
    """wall urinal; the push button is a part"""
    N = 44; zr = lambda a: .245 + .465 * ((1 + sin(a)) / 2) ** 1.25
    def rw(rx, yf, yb, t, dz=0, sq=.9): return [(x, y, t * (zr(2 * pi * i / N) + dz) + (1 - t) * .02) for i, (x, y, _) in enumerate(ring(rx, yf, yb, 0, N, sq))]
    low = [ring(.060, -.150, -.004, .0, N, .9), ring(.085, -.180, -.003, .008, N, .9), ring(.120, -.230, -.002, .045, N, .9), ring(.150, -.285, -.001, .10, N, .9)]
    mid = [[(x * (1 - k) + X * k, y * (1 - k) + Y * k, z * (1 - k) + Z * k) for (x, y, z), (X, Y, Z) in zip(low[-1], rw(.196, -.352, 0, 1, -.02))] for k in (.25, .5, .75, .92)]
    rim = [rw(.198, -.356, 0, 1, -.004), rw(.196, -.354, -.001, 1, .006), rw(.186, -.344, -.006, 1, .011), rw(.170, -.328, -.018, 1, .008), rw(.160, -.318, -.032, 1, -.006)]
    inn = [[(x * (1 - k) + X * k, y * (1 - k) + Y * k, z * (1 - k) + Z * k) for (x, y, z), (X, Y, Z) in zip(rw(.157, -.312, -.045, 1, -.02), ring(.105, -.250, -.070, .135, N, .9))] for k in (0, .3, .6, .85, 1)] + [ring(.070, -.205, -.090, .112, N, .95), ring(.028, -.165, -.115, .104, N)]
    loft(p, low + mid + rim + inn, PO); p.lathe(0, -.143, .1035, [(.030, .001), (.030, .004), (.026, .006), (0, .006)], CHR2, seg=18); [p.lathe(.016 * cos(a), -.143 + .016 * sin(a), .1097, [(.0035, 0), (0, .0002)], BLK, seg=8) for a in np.linspace(0, 2 * pi, 7)[:-1]]; p.lathe(.03, -.17, .106, [(.0, .024), (.020, .022), (.026, .012), (.022, .0)], H('plastic', '4E7A8A', gloss=.3), seg=16)
    p.tube([(0, -.030, .700), (0, -.030, .775)], .0115, CHR2, seg=12); p.lathe(0, -.030, .700, [(.024, 0), (.022, .008), (.013, .012)], CHR2, seg=18); p.lathe(0, -.030, .765, [(.015, 0), (.021, .004), (.021, .050), (.017, .056), (0, .057)], CHR2, seg=20); p.lathe(0, 0, .790, [(.026, 0), (.024, .006), (.014, .009)], CHR2, seg=20, axis='y')
    with p.part('push', (0, -.050, .790)): p.lathe(0, -.050, .790, [(.0125, 0), (.0125, .010), (.011, .013), (0, .013)], CHR2, seg=16, axis='y')
    p.fx = [('hand', (0, -.06, .79), .03, 1), ('drip', (0, -.06, .62), .42, .06, '9A8A5E', .7), ('stain', (0, -.14, .11), .07, '7A5A2E', .9), ('drip', (.0, -.34, .24), .20, .05, 'A89A70', .5)]; p.col(0, -.17, .05, .38, .34, .70)
def cross_tap(p, x, y, z, part, letter, col, hsz=.026):
    p.lathe(x, y, z, [(.024, 0), (.024, .004), (.017, .010), (.012, .024), (.0125, .040)], CHR2, seg=20)
    with p.part(part, (x, y, z + .040)):
        p.lathe(x, y, z + .038, [(.0135, 0), (.0150, .004), (.0150, .015), (.0118, .020), (0, .0205)], CHR2, seg=20); [p.tube([(x + cos(a) * .010, y + sin(a) * .010, z + .047), (x + cos(a) * hsz, y + sin(a) * hsz, z + .048), (x + cos(a) * hsz * 1.12, y + sin(a) * hsz * 1.12, z + .048)], [.0052, .0066, .0050], CHR2, seg=9) for a in (rad(20), rad(110), rad(200), rad(290))]; p.lathe(x, y, z + .0584, [(.0085, 0), (.0075, .0014), (0, .0018)], H('plastic', col, gloss=.8, scuff=.5), seg=16)
def spout(p, x, y, z, L=.125):
    p.lathe(x, y, z, [(.026, 0), (.026, .004), (.019, .010), (.0155, .030)], CHR2, seg=20); p.tube(cr([(x, y, z + .02), (x, y - .004, z + .065), (x, y - .040, z + .092), (x, y - L + .02, z + .082), (x, y - L, z + .060)], 6), [.0145 - .0040 * i / 24 for i in range(25)], CHR2, seg=14); p.lathe(x, y - L - .001, z + .050, [(.0092, 0), (.0118, .001), (.0118, .016)], CHR2, seg=14); p.lathe(x, y - L - .001, z + .0502, [(0, 0), (.0092, 0)], BLK, seg=12)
def trap(p, x, y, z):
    p.lathe(x, y, z - .05, [(.022, 0), (.022, .05)], CHR2, seg=14); p.tube(bend([(x, y, z - .04), (x, y, z - .16), (x, y + .055, z - .16), (x, y + .055, z - .09), (x, y + .13, z - .09), (x, .0, z - .09)], .022, 6), .0165, CHR2, seg=12); p.lathe(x, 0, z - .09, [(.036, 0), (.034, .006), (.018, .010)], CHR2, seg=18, axis='y'); [p.lathe(x + a, b, z - c, [(.0215, 0), (.0215, .016)], CHR2, seg=10) for a, b, c in ((0, y, .115), (0, y + .055, .125))]
def leg(p, x, y, z, r=.0135):
    p.tube([(x, y, .01), (x, y, z)], r, CHR2, seg=12); p.lathe(x, y, 0, [(0, 0), (r * 2.1, 0), (r * 2.1, .004), (r * 1.5, .012), (r * 1.05, .030)], CHR2, seg=16); p.lathe(x, y, z - .02, [(r * 1.05, 0), (r * 1.7, .012), (r * 1.7, .02)], CHR2, seg=16)
def bowl(p, cx, yf, yb, rx, z, depth=.135, n=32, drain=True):
    rows = [ring(rx * a, (yf + yb) / 2 - abs(yf - yb) / 2 * a, (yf + yb) / 2 + abs(yf - yb) / 2 * a, z + dz, n, .88, cx) for a, dz in ((1.045, -.002), (1.045, .004), (1.02, .007), (.985, .003), (.965, -.012), (.93, -.05), (.83, -.095), (.62, -.125), (.34, -.134), (.12, -.137))]; loft(p, rows, PO, bot=False)
    und = [ring(rx * a, (yf + yb) / 2 - abs(yf - yb) / 2 * a, (yf + yb) / 2 + abs(yf - yb) / 2 * a, z + dz, n, .88, cx) for a, dz in ((1.0, -.005), (.975, -.05), (.88, -.105), (.66, -.140), (.3, -.150))]; loft(p, und[::-1], PO, top=False); yc = (yf + yb) / 2; q = ring(rx * .12, yc - abs(yf - yb) * .06, yc + abs(yf - yb) * .06, 0, 8, 1, cx); ym = sum(v[1] for v in q) / 8; p.lathe(cx, ym, z - depth - .003, [(.021, 0), (.021, .004), (.015, .003), (.012, .000), (0, .0)], CHR2, seg=16); return ym
@hprop('basin_row', atlas='wash', size=1024, kk=2., print_scale=1.2)
def _(p):
    """two basins in one counter; four taps (parts) turn, one of them drips"""
    T = H('card', 'A8A296', flute=0, gloss=.55, grime=.5); zt = .82; w, d = 1.40, .52; LM = H('paint', 'B9AE94', under='5A4028', chip=.5, gloss=.6, rust=0, peel=0, grime=.5); X = (-.35, .35); yf, yb = -.455, -.150
    hole = lambda cx: [(x, y - 0) for x, y, _ in ring(.205, yf, yb, 0, 30, .88, cx)]
    plate(p, 0, 0, zt - .032, [[(-w / 2, -d), (w / 2, -d), (w / 2, -.001), (-w / 2, -.001)], hole(X[0]), hole(X[1])], .032, LM, bev=.002); p.box(0, -.010, zt, w, .018, .075, LM, r=.003); p.box(0, -d - .004, zt - .055, w, .014, .055, LM, r=.004); [p.box(s * (w / 2 - .02), -d / 2 - .02, .45, .022, d - .08, .34, LM, r=.002) for s in (-1, 1)]
    for i, cx in enumerate(X): ym = bowl(p, cx, yf, yb, .212, zt); trap(p, cx, ym, zt - .135); spout(p, cx, -.080, zt); cross_tap(p, cx - .095, -.080, zt, f'tap_{2 * i + 1}', 'H', 'A8322A'); cross_tap(p, cx + .095, -.080, zt, f'tap_{2 * i + 2}', 'C', '2E5A8A'); [p.tube(cr([(cx + s * .095, -.08, zt - .03), (cx + s * .097, -.075, zt - .15), (cx + s * .085, -.03, zt - .30), (cx + s * .085, 0, zt - .30)], 5), .0062, CHR2, seg=8) for s in (-1, 1)]
    [leg(p, s * (w / 2 - .035), -d + .035, zt - .05) for s in (-1, 1)]; p.lathe(.0, -.22, zt, [(.034, 0), (.036, .004), (.030, .006), (.026, .003), (0, .003)], PO, seg=20); p.lathe(.002, -.222, zt + .004, [(.0, .012), (.016, .010), (.021, .004), (.019, 0)], H('plastic', 'C9B08A', gloss=.6, scuff=0, yellow=.5), seg=18, fn=lambda a, i: 1 + .18 * abs(cos(a)))
    p.fx = [('hand', (cx + s * .095, -.08, zt + .05), .04, .9) for cx in X for s in (-1, 1)] + [('drip', (-.35, -.21, zt - .02), .11, .022, '7A5A3A', .9), ('stain', (-.35, -.30, zt - .13), .05, '7A6A4A', .8), ('stain', (.35, -.30, zt - .13), .05, '7A6A4A', .6), ('stain', (-.16, -.09, zt), .07, 'C8C2AE', .6), ('stain', (.44, -.05, zt), .06, 'C8C2AE', .6), ('chip', (.5, -d, zt - .04), .08, 1), ('wet', (-.35, -.3, zt - .13), .06, .8), ('smooth', (0, -d, zt), .3, .1)]; p.col(0, -d / 2, .62, w, d, .22); p.extra['drip'] = [.35, round(zt + .050, 3), .206]
@hprop('basin_small', atlas='wash', size=512, kk=1.6)
def _(p):
    """single wall basin; two taps (parts)"""
    zt = .80; hb = [ring(rx, yf, -.001, zt + dz, 36, .62) for rx, yf, dz in ((.10, -.20, -.20), (.15, -.30, -.17), (.205, -.375, -.10), (.232, -.405, -.03), (.236, -.410, -.006), (.232, -.406, .006), (.222, -.396, .010))]
    inn = [ring(rx, yf, yb, zt + dz, 36, .74) for rx, yf, yb, dz in ((.198, -.374, -.120, .008), (.188, -.364, -.130, .000), (.176, -.350, -.138, -.04), (.150, -.318, -.155, -.090), (.10, -.275, -.18, -.118), (.03, -.245, -.215, -.124))]; loft(p, hb + inn, PO); p.lathe(0, -.23, zt - .125, [(.021, 0), (.021, .004), (.015, .003), (.012, .000), (0, .0)], CHR2, seg=16); p.box(0, -.010, zt + .004, .44, .020, .075, PO, r=.008)
    spout(p, 0, -.070, zt + .008, .10); cross_tap(p, -.095, -.068, zt + .008, 'tap_1', 'H', 'A8322A'); cross_tap(p, .095, -.068, zt + .008, 'tap_2', 'C', '2E5A8A'); trap(p, 0, -.20, zt - .17); [leg(p, s * .175, -.335, zt - .115, .0115) for s in (-1, 1)]; p.fx = [('drip', (0, -.13, zt - .01), .10, .022, '7A5A3A', .9), ('stain', (0, -.23, zt - .12), .05, '7A6A4A', .8), ('hand', (-.095, -.07, zt + .05), .04, 1), ('hand', (.095, -.07, zt + .05), .04, 1), ('floor', .1, .1)]; p.col(0, -.20, zt - .20, .46, .40, .22)
@hprop('mirror_long', atlas='wash', size=1024, kk=1.6, wall=True)
def _(p):
    """mirror over the basins: the silver has gone at the bottom corners, where water stands"""
    w, h = 1.40, .95; plate(p, 0, -.004, h / 2, [rrect(w - .004, h - .004, .004, 2)], .012, H('metal', '5A5E60', gloss=.4, tarnish=.6), bev=.001, axis='y')
    with p.part('mirror', (0, -.0125, h / 2)): p.quad(0, -.0125, h / 2, w - .024, h - .024, None, 'mat_mirror')
    for s in (-1, 1): p.box(s * (w / 2 - .007), -.010, 0, .014, .020, h, SST, r=.003); p.box(0, -.010, (h - .014) if s > 0 else 0, w - .028, .020, .014, SST, r=.003)
    r = p.rnd; RT = H('metal', '3A3630', gloss=.25, tarnish=1., rust=.8, grime=.8)
    def blot(x, z, rx, rz, k):
        n = 26; q = [r.uniform(.72, 1.18) for _ in range(n)]; vs = [(max(-w / 2 + .012, min(w / 2 - .012, x + rx * cos(2 * pi * i / n) * (q[i] + q[(i + 1) % n]) / 2)), -.0129 - .0001 * k, max(.012, min(h - .012, z + rz * sin(2 * pi * i / n) * (q[i] + q[(i + 1) % n]) / 2))) for i in range(n)]; p.add([(max(-w / 2 + .02, min(w / 2 - .02, x)), -.0129 - .0001 * k, max(.013, z))] + vs, [[0, 1 + i, 1 + (i + 1) % n] for i in range(n)], RT)
    for k, (x, z, a, b) in enumerate(((-.685, .016, .075, .055), (-.60, .010, .10, .020), (-.44, .008, .12, .010), (.688, .013, .050, .085), (.62, .010, .08, .014), (.05, .008, .20, .007), (-.690, .30, .010, .06), (.30, .009, .10, .012), (.690, .93, .022, .018), (-.52, .046, .010, .008), (-.565, .062, .006, .005), (.60, .040, .007, .006))): blot(x, z, a, b, k % 4)
    for x in (-.45, .45): p.box(x, -.0185, h - .022, .032, .005, .034, CHR2, r=.002); p.box(x, -.0185, -.004, .032, .005, .030, CHR2, r=.002)
    p.fx = [('dust', .5), ('stain', (0, -.02, 0), .4, '8A8A76', .4)]
@hprop('hand_dryer', atlas='wash', size=1024, kk=1.2, wall=True, print_scale=1.2)
def _(p):
    """enamel hand dryer; button and nozzle are parts, the nozzle turns up for wet faces"""
    w, d, h = .29, .165, .30; z0 = .055; n = 40; sup = lambda k, dz, dy=0: [(math.copysign(abs(cos(a)) ** .42, cos(a)) * w / 2 * k, -d / 2 * 1.0 + math.copysign(abs(sin(a)) ** .42, sin(a)) * d / 2 * (1 if sin(a) > 0 else k) - dy, z0 + dz) for a in np.linspace(0, 2 * pi, n, endpoint=False)]
    loft(p, [sup(.90, 0), sup(.965, .004), sup(.995, .018), sup(1.0, .04), sup(.985, h - .07), sup(.955, h - .030), sup(.89, h - .008), sup(.80, h)], ENA); p.box(0, -.004, z0 - .006, w * .96, .008, h + .012, SST, r=.003)
    with p.part('nozzle', (0, -.095, z0)): p.lathe(0, -.095, z0 + .006, [(.034, 0), (.034, -.012)], CHR2, seg=24); p.tube(cr([(0, -.095, z0 + .002), (0, -.097, z0 - .020), (0, -.115, z0 - .036), (0, -.140, z0 - .044)], 5), [.0295, .0295, .0290, .0285, .0280, .0275, .0270, .0262, .0255, .0250, .0245, .0240, .0238, .0238, .0240, .0245][:16], CHR2, seg=20, caps=False); p.tube(cr([(0, -.110, z0 - .034), (0, -.139, z0 - .0436)], 3), .0215, BLK, seg=16)
    with p.part('button', (0, -d - .003, z0 + .115)): p.lathe(0, -d - .002, z0 + .115, [(.0215, 0), (.0215, .009), (.0195, .0125), (.010, .0130), (0, .0126)], CHR2, seg=26, axis='y')
    p.lathe(0, -d + .004, z0 + .115, [(.0310, 0), (.0310, .006), (.0270, .009), (.0225, .008), (.0225, .003)], CHR2, seg=28, axis='y'); label(p, lambda u, v: (.132 * (u - .5), -d - .0006 + .006 * max(0, v - .6) ** 1.5, z0 + .165 + .080 * v), 6, 6, 'w2l_dryer', gloss=.6, wear=.5); [p.lathe(s * .118, -.02, z0 - .001, [(.005, 0), (.005, -.003), (0, -.003)], CHR2, seg=6) for s in (-1, 1)]
    p.fx = [('hand', (0, -d, z0 + .115), .055, 1), ('worn', (0, -d, z0 + .115), .05, 'A8A294', .6), ('burn', (0, -.11, z0), .05, .5), ('stain', (0, -.12, z0 - .02), .06, '7A7060', .5), ('chip', (.14, -d, z0 + .02), .05, 1), ('dust', .6)]; p.col(0, -.085, .03, .29, .17, .33); p.extra['button'] = [0, .17, .168]
@hprop('towel_dispenser', atlas='wash', size=512, kk=1.2, wall=True, print_scale=1.1)
def _(p):
    """folded paper towels; the next sheet (part) hangs out"""
    w, d, h = .29, .115, .37; z0 = .03; p.prism(0, -d / 2, z0, [(-d / 2, .0), (d / 2, 0), (d / 2, h), (-d / 2 + .055, h), (-d / 2, h - .055)], w, SST, r=.006, axis='x', seg=2); p.box(0, -d - .0002, z0 + .06, .018, .002, .20, BLK, r=0); p.box(0, -d + .0005, z0 + .06, .014, .002, .14, H('paper', 'D8D2C2'), r=0); p.lathe(0, -d + .02, z0 + h - .032, [(.010, 0), (.010, .004), (0, .0045)], CHR2, seg=16, axis='y') if False else p.lathe(.09, -d - .0002, z0 + .26, [(.009, 0), (.009, .003), (0, .0035)], CHR2, seg=16, axis='y'); p.box(0, -.062, z0 - .001, .235, .060, .003, BLK, r=0)
    with p.part('towel', (0, -.062, z0)):
        f = lambda u, v: (.21 * (u - .5) + .006 * v * v, -.062 - .010 * sin(v * 2.6) - .004 * sin(u * 7 + v * 3) * v, z0 + .004 - .085 * v - .010 * u * v * v); [p.grid(lambda u, v: tuple(Vector(f(u, v)) - Vector((0, .0004 * s, 0))), 10, 7, H('paper', 'CFC4A8', gloss=.05), flip=s < 0) for s in (1, -1)]
    p.fx = [('hand', (0, -d, z0), .09, .9), ('hand', (.09, -d, z0 + .26), .04, .6), ('dust', .5)]; p.col(0, -.06, .03, .29, .12, .37)
@hprop('soap_dispenser', atlas='wash', size=256, kk=.9, wall=True, print_scale=1.1)
def _(p):
    """liquid soap with a push lever (part); a dried run below"""
    p.box(0, -.004, .02, .095, .008, .175, SST, r=.003); p.box(0, -.050, .065, .092, .084, .130, H('plastic', 'CFC6AE', gloss=.55, yellow=.8), r=.014, seg=3); p.box(0, -.0925, .085, .052, .002, .075, H('plastic', '5A3A2A', gloss=.8, scuff=.2), r=.0005); sticker(p, 0, -.0928, .182, .056, .028, 'w2l_soap', gloss=.4) if False else label(p, lambda u, v: (.056 * (u - .5), -.0926, .1625 + .028 * v), 1, 1, 'w2l_soap', gloss=.4); p.lathe(0, -.060, .036, [(.0085, 0), (.0085, .030)], BLK, seg=12)
    with p.part('lever', (0, -.030, .062)): p.prism(0, -.062, .028, [(-.052, .000), (-.046, -.006), (.020, .020), (.020, .030), (-.048, .012)], .050, CHR2, r=.002, axis='x')
    p.fx = [('hand', (0, -.10, .035), .04, 1), ('drip', (0, -.066, .034), .05, .02, 'C9A06A', .8), ('dust', .5)]
@hprop('paper_holder', atlas='wash', size=512, kk=1., wall=True)
def _(p):
    """two toilet rolls behind steel; one nearly finished, roll parts turn"""
    PAP = H('paper', 'DAD3C4', gloss=.04); p.box(0, -.003, .0, .30, .006, .135, SST, r=.002); p.prism(0, -.062, .070, [(-.066, .012), (-.050, .045), (.0, .064), (.059, .066), (.059, .062), (.0, .060), (-.047, .041), (-.0625, .010)], .30, SST, r=.0006, axis='x', seg=1); [p.box(s * .149, -.060, .055, .003, .118, .075, SST, r=.0008) for s in (-1, 1)]; p.box(0, -.060, .056, .004, .100, .070, SST, r=.0008)
    for i, (x, R_) in enumerate(((-.075, .055), (.075, .029))):
        with p.part(f'roll_{i + 1}', (x, -.062, .070)): p.lathe(x - .052, -.062, .070, [(.0200, 0), (R_, 0), (R_ + .0004, .003), (R_ + .0004, .101), (R_, .104), (.0200, .104)], PAP, seg=32, axis='x'); p.lathe(x - .052, -.062, .070, [(.0200, .104), (.0190, .104), (.0190, 0), (.0200, 0)], H('card', '8A745A'), seg=20, axis='x'); f = lambda u, v, x=x, R_=R_: (x + .101 * (u - .5), -.062 - (R_ + .0006) + .010 * v * v + .002 * sin(u * 9) * v, .070 - (.05 + .03 * (1 - i)) * v - .012 * abs(sin(u * 3.1 + 1)) * (v > .9)); [p.grid(lambda u, v: tuple(Vector(f(u, v)) - Vector((0, .0003 * s, 0))), 8, 6, PAP, flip=s < 0) for s in (1, -1)]
    p.tube([(-.149, -.062, .070), (.149, -.062, .070)], .007, STL, seg=10); p.fx = [('hand', (0, -.12, .08), .10, .7), ('dust', .4)]
@hprop('baby_change', atlas='wash', size=1024, kk=1.8, wall=True, print_scale=1.6)
def _(p):
    """folding baby changing table; the tray (part) folds down about its lower edge, closed at rest"""
    W, h, d = .88, .52, .10; C_ = H('plastic', 'B7B2A2', gloss=.42, yellow=.6, grain=.5); plate(p, 0, -.022, h / 2, [rrect(W, h, .045, 5)], .044, C_, bev=.006, axis='y', seg=2)
    [p.lathe(s * .36 - .03, -.050, .045, [(.016, 0), (.016, .06)], SST, seg=14, axis='x') for s in (-1, 1)]
    with p.part('tray', (0, -.050, .045)):
        plate(p, 0, -.075, h / 2, [rrect(W - .012, h - .012, .042, 5)], .050, C_, bev=.010, axis='y', seg=3); plate(p, 0, -.1012, h / 2, [rrect(W - .13, h - .13, .03, 4), rrect(W - .145, h - .145, .025, 4)], .004, C_, bev=.001, axis='y'); label(p, lambda u, v: (.40 * (u - .5), -.1004, h / 2 - .062 + .125 * v), 1, 1, 'w2l_baby', gloss=.4, wear=.5); p.box(0, -.104, h - .070, .16, .014, .028, BLK, r=.006)
        plate(p, 0, -.0485, h / 2, [rrect(W - .10, h - .10, .05, 4)], .003, H('plastic', '9FA39A', gloss=.3), bev=.001, axis='y')
        for s in (-1, 1): p.tube(cr([(s * .06, -.046, .22), (s * .10, -.040, .26), (s * .22, -.045, .24), (s * .30, -.046, .26)], 4), .011, H('cloth', '2A3A4A', scale=.8, weave=1.4), seg=6, sx=.14, up=(0, 1, 0))
    p.fx = [('hand', (0, -.105, h - .06), .12, 1), ('chip', (.43, -.1, .02), .06, .8), ('scuff', 0, .05, .6), ('dust', .7)]; p.col(0, -.055, 0, W, .11, h); p.extra['open'] = -90
@hprop('grab_rail', atlas='wash', size=256, kk=1.4, wall=True)
def _(p):
    """steel grab rail, dull in the middle"""
    p.tube(bend([(-.35, 0, .05), (-.35, -.072, .05), (.35, -.072, .05), (.35, 0, .05)], .035, 7), .0165, SST, seg=14)
    for s in (-1, 1): p.lathe(s * .35, 0, .05, [(.040, 0), (.040, .004), (.036, .006), (.018, .007)], SST, seg=24, axis='y'); [p.lathe(s * .35 + .028 * cos(a), -.0052, .05 + .028 * sin(a), [(.0045, 0), (.004, .002), (0, .0024)], STL, seg=8, axis='y') for a in (pi / 2, pi * 7 / 6, pi * 11 / 6)]
    p.fx = [('worn', (.05, -.08, .05), .16, 'C2C5C7', .5), ('hand', (0, -.08, .05), .2, .8)]
@hprop('mop_sink', atlas='wash', size=1024, kk=1.8)
def _(p):
    """low sink of the cleaners: enamel with rust, tap (part), hose, grid to stand the bucket on"""
    E_ = H('porcelain', 'D2CBB8', craze=.7, lime=.8, grime=.8, gloss=.7); w, d = .60, .50; o = lambda k, z, e=0: [(math.copysign(abs(cos(a)) ** .30, cos(a)) * (w / 2 - k), -d / 2 + math.copysign(abs(sin(a)) ** .30, sin(a)) * (d / 2 - k), z) for a in np.linspace(0, 2 * pi, 44, endpoint=False)]
    loft(p, [o(.012, .05), o(.004, .06), o(0, .10), o(0, .285), o(.004, .296), o(.014, .300), o(.034, .300), o(.044, .295), o(.048, .280), o(.058, .14), o(.075, .105), o(.12, .095), o(.20, .090)], E_); [p.box(s * .22, y, 0, .06, .06, .056, E_, r=.008) for s in (-1, 1) for y in (-.42, -.09)]; p.lathe(0, -.25, .090, [(.030, 0), (.030, .004), (.024, .003), (0, .002)], CHR2, seg=18)
    for i in range(7): p.tube([(-.24, -.40 + i * .05, .262 if i not in (0, 6) else .270), (.24, -.40 + i * .05, .262 if i not in (0, 6) else .270)], .0040, SST, seg=6)
    [p.tube([(x, -.41, .270), (x, -.09, .270)], .0045, SST, seg=6) for x in (-.235, .235)]; p.box(0, -.010, .30, .60, .020, .22, H('paint', 'B8B3A2', chip=.3, gloss=.6, peel=0), r=.003)
    p.lathe(-.0, -.018, .70, [(.028, 0), (.026, .008), (.016, .012), (.016, .05)], H('metal', BRASS, tarnish=.7), seg=18, axis='y'); B_ = H('metal', BRASS, gloss=.55, tarnish=.7); p.tube(cr([(0, -.05, .70), (0, -.10, .70), (0, -.13, .685), (0, -.135, .65)], 5), .0125, B_, seg=12); p.lathe(0, -.135, .625, [(.012, 0), (.014, .002), (.014, .018), (.012, .024)], B_, seg=14); p.lathe(0, -.085, .708, [(.012, 0), (.012, .020), (.007, .026), (.007, .040)], B_, seg=14)
    with p.part('tap', (0, -.085, .748)): p.lathe(0, -.085, .744, [(.010, 0), (.010, .010), (0, .011)], B_, seg=12); p.tube(cr([(-.034, -.085, .754), (-.012, -.085, .750), (.012, -.085, .750), (.034, -.085, .754)], 4), [.0065, .006, .0052, .005, .005, .005, .005, .005, .005, .0052, .006, .0063, .0065][:13], H('paint', '8E2C25', under=BRASS, chip=.9), seg=10)
    p.tube(cr([(0, -.135, .628), (.006, -.138, .54), (.05, -.16, .42), (.12, -.20, .32), (.15, -.26, .285), (.10, -.30, .275), (.02, -.28, .278)], 6), .0095, H('rubber', '6A3A2A', gloss=.3), seg=10)
    p.fx = [('drip', (0, -.03, .60), .30, .03, 'A8B49A', .7), ('stain', (0, -.25, .09), .14, '7A5230', .9), ('drip', (.10, -.06, .29), .17, .05, '7A4A22', .7), ('chip', (.28, -.48, .30), .06, 1), ('chip', (-.1, -.5, .30), .05, 1), ('floor', .08, .8), ('hand', (0, -.085, .755), .04, 1)]; p.col(0, -.25, 0, .6, .5, .30); p.extra['drip'] = [0, .62, .135]
@hprop('drinking_fountain', atlas='wash', size=1024, kk=1.6, print_scale=1.2)
def _(p):
    """wall fountain in brushed steel; the button (part) still works"""
    w, d = .42, .36; z0, zt = .52, .92; out = lambda k, z: [(math.copysign(abs(cos(a)) ** .45, cos(a)) * (w / 2) * k, -d / 2 + math.copysign(abs(sin(a)) ** .45, sin(a)) * d / 2 * (1 if sin(a) > 0 else k), z) for a in np.linspace(0, 2 * pi, 44, endpoint=False)]; bas = lambda k, z: [(x * 1, -d / 2 - .012 + (y + d / 2) * .94, z) for x, y, _ in out(k, z)]
    loft(p, [out(.58, z0 - .05), out(.66, z0), out(.84, z0 + .12), out(.96, z0 + .24), out(1.0, zt - .08), out(1.0, zt - .012), out(.985, zt - .002), out(.965, zt), bas(.86, zt - .002), bas(.84, zt - .010), bas(.80, zt - .022), bas(.60, zt - .036), bas(.25, zt - .044), bas(.05, zt - .046)], SST)
    p.lathe(.0, -.165, zt - .047, [(.022, 0), (.022, .003), (.016, .002), (0, .001)], CHR2, seg=18); p.box(0, -.022, zt - .004, .36, .040, .055, SST, r=.010); p.tube(cr([(.12, -.075, zt - .02), (.12, -.075, zt + .030), (.105, -.085, zt + .048), (.082, -.098, zt + .050)], 4), .0085, CHR2, seg=12); p.lathe(.078, -.100, zt + .042, [(.013, 0), (.016, .004), (.015, .018), (.008, .024), (0, .024)], CHR2, seg=16); p.prism(.066, -.106, zt + .062, [(-.018, 0), (.014, 0), (.010, .016), (-.012, .020)], .030, CHR2, r=.003)
    p.lathe(-.06, -.043, zt + .028, [(.022, 0), (.022, .006), (.018, .009), (.0165, .004)], CHR2, seg=22, axis='y')
    with p.part('button', (-.06, -.050, zt + .028)): p.lathe(-.06, -.046, zt + .028, [(.0155, 0), (.0155, .012), (.013, .016), (0, .0165)], CHR2, seg=20, axis='y')
    p.tube([(-.05, -.030, .01), (-.05, -.030, z0 + .02)], .0125, CHR2, seg=12); p.lathe(-.05, -.030, 0, [(0, 0), (.032, 0), (.031, .006), (.016, .012)], CHR2, seg=18); p.lathe(-.05, -.030, .22, [(.0125, 0), (.0185, .003), (.0185, .028), (.0125, .031)], CHR2, seg=8)
    label(p, lambda u, v: (-.06 + .040 * (u - .5), -.0424, zt + .0 + .012 * (v - .5) - .001), 1, 1, 'w2l_flush', gloss=.4); [p.box(0, -d * .985, z0 + .16 + i * .018, .20, .004, .006, BLK, r=0) for i in ()]; p.tube(bend([(0, -.12, z0 - .04), (0, -.12, z0 - .14), (0, 0, z0 - .14)], .03, 6), .0165, CHR2, seg=12); p.lathe(0, 0, z0 - .14, [(.036, 0), (.034, .006), (.018, .010)], CHR2, seg=18, axis='y'); p.tube(bend([(.08, -.07, z0 - .03), (.08, -.07, z0 - .20), (.08, 0, z0 - .20)], .02, 5), .0065, CHR2, seg=8)
    p.fx = [('hand', (-.06, -.06, zt + .028), .04, 1), ('hand', (0, -d, zt), .14, .7), ('stain', (0, -.165, zt - .04), .07, '8A8468', .8), ('drip', (.07, -.12, zt - .012), .04, .03, 'A8B49A', .8), ('drip', (.12, -d, zt - .03), .22, .03, 'C2C2B0', .5), ('stain', (.1, -.2, zt - .03), .05, 'C2C2B0', .5)]; p.col(0, -.18, .47, .42, .36, .50); p.extra['spout'] = [-.07, round(zt + .066, 3), .10]
@hprop('cleaning_cart', atlas='wash', size=1024, kk=2.6, print_scale=1.6)
def _(p):
    """the cleaner's cart: canvas bag at one end, bottles, rags, spare rolls, a broom clipped on; an hour's work laid out in order"""
    G = H('plastic', '4C5258', gloss=.35, scuff=.8, grain=.5); T = H('metal', 'A7AAAB', gloss=.6, tarnish=.5, rust=.2); L, D = 1.08, .48
    for z in (.16, .52): plate(p, .13, 0, z, [rrect(.78, D, .03, 4)], .018, G, bev=.004); plate(p, .13, 0, z + .014, [rrect(.78, D, .03, 4), rrect(.752, D - .028, .02, 4)], .030, G, bev=.003)
    plate(p, .13, 0, .885, [rrect(.78, D, .03, 4)], .022, G, bev=.005); plate(p, .13, 0, .902, [rrect(.78, D, .03, 4), rrect(.745, D - .035, .02, 4)], .035, G, bev=.004)
    for x in (-.24, .50):
        for y in (-1, 1): p.tube([(x, y * (D / 2 - .025), .12), (x, y * (D / 2 - .025), .90)], .0135, T, seg=10); castor(p, x, y * (D / 2 - .03), .060, rz=30 * y + 20 * x)
    p.box(.13, 0, .125, .78, D - .04, .030, T, r=.004); p.tube(bend([(.50, -.20, .90), (.56, -.20, 1.00), (.56, .20, 1.00), (.50, .20, .90)], .03, 5), .013, T, seg=10); p.tube(bend([(-.25, -.215, .93), (-.54, -.215, .93), (-.54, .215, .93), (-.25, .215, .93)], .04, 5), .0105, T, seg=10); p.tube(bend([(-.25, -.19, .20), (-.52, -.19, .20), (-.52, .19, .20), (-.25, .19, .20)], .04, 5), .0105, T, seg=10); castor(p, -.50, 0, .045, rz=10) if False else [castor(p, -.47, y, .060, rz=60 * y) for y in (-.15, .15)]; [p.box(-.38, y, .125, .28, .05, .02, T, r=.004) for y in (-.15, .15)]
    BG = H('cloth', '9A8C5A', scale=2., weave=1.2, fade=.6, grime=.8); rng = p.rnd; sc = lambda k, z, s: [(-.40 + math.copysign(abs(cos(a)) ** .5, cos(a)) * .125 * k * (1 + .06 * sin(5 * a + s)), math.copysign(abs(sin(a)) ** .5, sin(a)) * .200 * k * (1 + .05 * sin(4 * a + 2 * s)), z + .006 * sin(3 * a + s)) for a in np.linspace(0, 2 * pi, 26, endpoint=False)]
    loft(p, [sc(.70, .215, 1), sc(.92, .235, 1), sc(1.04, .34, 2), sc(1.08, .48, 3), sc(1.02, .64, 4), sc(1.05, .78, 5), sc(1.06, .915, 6), sc(1.13, .945, 6), sc(1.16, .925, 6), sc(1.14, .895, 6)], BG, top=False); loft(p, [sc(1.05, .938, 6), sc(.98, .85, 5), sc(.96, .74, 4)], H('cloth', '3A362A', scale=2.), flip=True, bot=False)
    def bottle(x, y, z, h, r, c, cap, trig=False):
        p.lathe(x, y, z, [(0, 0), (r * .9, 0), (r, .004), (r, h * .60), (r * .85, h * .72), (r * .38, h * .84), (r * .36, h * .92)], H('plastic', c, gloss=.55, scuff=.5), seg=18); p.lathe(x, y, z + h * .90, [(r * .42, 0), (r * .42, h * .08), (r * .36, h * .10), (0, h * .10)], H('plastic', cap, gloss=.4), seg=14)
        if trig: p.box(x, y - .012, z + h * .985, .020, .062, .026, H('plastic', cap, gloss=.4), r=.006); p.tube([(x, y - .018, z + h * .985), (x, y - .030, z + h * .955), (x, y - .026, z + h * .90)], .0045, H('plastic', cap), seg=6)
    for (x, y, h, r, c, cap, t), lb in zip( ((-.16, .13, .22, .038, 'C8C4B2', '2E5A8A', 1), (-.06, .14, .22, .038, '8FA59A', 'A8322A', 1), (.05, .13, .27, .045, '2F4A6A', 'D8D2C2', 0), (.17, .14, .24, .040, 'D8CFA8', '2F5A3A', 0)), ('glass', 'tile', 'bleach', 'floor')): bottle(x, y, .908, h, r, c, cap, t); label(p, lambda u, v: (x + (r + .0007) * sin(rad(-62 + 124 * u + 9)), y - (r + .0007) * cos(rad(-62 + 124 * u + 9)), .908 + h * .22 + .036 * v + .003 * u), 8, 2, 'w2l_bot_' + lb, gloss=.2, wear=.5)
    for i in range(6):
        with p.at(.34 + rng.uniform(-.005, .005), .06, .908 + i * .011, rz=rng.uniform(-4, 4)): p.box(0, 0, 0, .19, .15, .010, H('cloth', ('C2B79A', 'A8B0A4', 'B98A7A')[i % 3], scale=.8, fade=.5, grime=.6), r=.004)
    for i in range(4):
        for k in range(2): p.lathe(-.12 + i * .125, .10 - k * .13, .535, [(.020, .0), (.054, .0), (.055, .003), (.055, .100), (.054, .103), (.020, .103), (.019, .0)], H('paper', 'D6D0C0', gloss=.04), seg=16)
    p.lathe(.02, -.02, .175, [(0, 0), (.105, 0), (.112, .008), (.135, .230), (.142, .234), (.142, .244), (.130, .244), (.108, .012), (0, .012)], H('plastic', '8E2C25', gloss=.35, scuff=.8), seg=28); p.tube(cr([(-.115, -.02, .40), (-.09, -.10, .37), (.02, -.155, .33), (.13, -.10, .37), (.155, -.02, .40)], 4), .0030, T, seg=6); p.box(.36, 0, .175, .20, .30, .22, H('card', '8A6E4A'), r=.004); p.box(.36, 0, .394, .20, .05, .002, H('paper', 'A08A5E', gloss=.5), r=0)
    # broom in its clips on the front side
    W_ = H('wood', 'A8804E', axis='x', wear=.7); y = -D / 2 - .022; p.tube([(-.10, y, .30), (.46, y - .004, 1.035)], .0115, W_, seg=10) if False else p.tube([(.42, y, .12), (.42, y - .004, 1.42)], .0115, H('wood', 'A8804E', axis='z', wear=.7), seg=10); [p.box(.42, y + .012, z, .035, .024, .020, BLK, r=.004) for z in (.53, .895)]
    p.box(.42, y - .0, .085, .27, .045, .045, H('wood', '7A5A38', axis='x'), r=.008); r2 = random.Random(3)
    for i in range(64): x = .30 + .24 * r2.random(); yy = y + .032 * (r2.random() - .5); p.tube([(x, yy, .09), (x + r2.uniform(-.012, .012), yy + r2.uniform(-.010, .010), .012 + r2.uniform(0, .008))], .0021, H('fur', '3A2C1E', scale=.5), seg=3, caps=False)
    p.fx = [('hand', (.56, 0, 1.0), .22, 1), ('hand', (.42, y, 1.1), .14, .8), ('scuff', .12, .22, 1), ('floor', .20, .7), ('dust', .2), ('stain', (.0, .1, .91), .12, '9AA090', .4)]; p.col(0, 0, .1, 1.08, .48, .85)
@hprop('cleaning_plan', atlas='wash', size=512, kk=1., wall=True)
def _(p):
    """the cleaned-at sheet behind plastic, pen on a string"""
    w, h = .30, .42; p.box(0, -.004, 0, w, .008, h, H('plastic', 'A9A494', gloss=.4, yellow=.6), r=.002); [p.box(s * (w / 2 - .007), -.010, 0, .014, .014, h, SST, r=.003) for s in (-1, 1)]; [p.box(0, -.010, z, w, .014, .014, SST, r=.003) for z in (0, h - .014)]
    with p.at(0, -.0088, h / 2, rx=90): sheet(p, w - .034, h - .036, 'w2_clean', nx=3, ny=3)
    p.quad(0, -.0125, h / 2, w - .030, h - .030, None, 'mat_plastic_clear'); loose_string(p, [(.13, -.014, .02), (.134, -.016, -.05), (.125, -.018, -.12), (.128, -.016, -.16)], .0010, 'C8C2B2'); p.tube([(.128, -.016, -.155), (.131, -.016, -.27), (.1315, -.016, -.285)], [.0042, .0042, .0010], H('plastic', '2E4E7A', gloss=.6), seg=8); p.fx = [('hand', (.13, -.016, -.2), .05, .7), ('dust', .5)]
@hprop('sensor_lamp', atlas='wash', size=512, kk=1.2, wall=True, print_scale=1.2)
def _(p):
    """oval bulkhead lamp with a movement eye under it: lights for whoever moves"""
    B_ = H('paint', '8E9088', under='8B8D8E', chip=.5, gloss=.45, rust=.4); zc = .19; ov = lambda k, y, m=1.: [(.135 * k * cos(a), y, zc + .090 * k * sin(a)) for a in np.linspace(0, 2 * pi, 40, endpoint=False)]
    loft(p, [ov(1.0, 0), ov(1.02, -.004), ov(1.02, -.030), ov(.99, -.036), ov(.90, -.036)], B_, top=False); 
    with p.part('emi_lamp', (0, -.045, zc)): loft(p, [ov(.90, -.034), ov(.88, -.050), ov(.78, -.066), ov(.55, -.077), ov(.25, -.081), ov(.04, -.082)], 'emi_warm' if 'emi_warm' in MATS else 'emi_white', bot=False)
    loft(p, [ov(.985, -.035), ov(.985, -.043), ov(.92, -.047), ov(.885, -.043), ov(.885, -.035)], B_, bot=False, top=False)
    for x in (-.055, .055): p.tube(cr([(x, -.040, zc + .085), (x, -.078, zc + .062), (x, -.092, zc), (x, -.078, zc - .062), (x, -.040, zc - .085)], 5), .0032, STL, seg=7)
    p.tube(cr([(-.130, -.040, zc), (-.10, -.076, zc), (0, -.092, zc), (.10, -.076, zc), (.130, -.040, zc)], 6), .0032, STL, seg=7); p.box(0, -.020, .055, .060, .040, .050, H('plastic', 'C2BEB0', gloss=.4, yellow=.7), r=.008)
    with p.part('eye', (0, -.030, .052)): p.ball(0, -.032, .052, .0205, H('plastic', 'D8D6CE', gloss=.6, scuff=.2), seg=18, rings=10); [p.torus(0, -.032, .052 + dz, math.sqrt(max(0, .0207 ** 2 - dz * dz)), .0005, H('plastic', '8E8C84'), seg=18, sub=3) for dz in (-.012, -.006, 0, .006)]
    with p.part('emi_led', (.018, -.0405, .090)): p.ball(.018, -.0405, .090, .0022, 'emi_red', seg=8, rings=5)
    p.tube([(0, -.012, zc + .088), (0, -.012, zc + .30)], .010, STL, seg=10); p.lathe(0, -.012, zc + .085, [(.016, 0), (.016, .020)], STL, seg=12); p.fx = [('dust', .8), ('stain', (.05, -.08, zc - .06), .06, '3A3226', .6)]; p.extra['sensor'] = dict(range=4.5, off_after=20)
for _k, _n in (('m', 'men'), ('w', 'women'), ('a', 'access')):
    def _mk(k, n):
        @hprop(f'sign_wc_{n}', atlas='wash', size=256, kk=1., wall=True, print_scale=1.)
        def _(p): plate(p, 0, -.004, .10, [rrect(.20, .20, .016, 4)], .008, H('plastic', '2F4A4E', gloss=.5, scuff=.6), bev=.0015, axis='y', seg=2); label(p, lambda u, v: (.186 * (u - .5), -.0084, .007 + .186 * v), 1, 1, f'w2l_wc_{k}', gloss=.5, wear=.4); [p.lathe(s * .086, -.0082, z, [(.0035, 0), (.003, .0014), (0, .0018)], CHR2, seg=8, axis='y') for s in (-1, 1) for z in (.014, .186)]; p.fx = [('hand', (.08, -.01, .05), .05, .3), ('dust', .5)]
    _mk(_k, _n)
@hprop('sanitary_bin', atlas='wash', size=256, kk=1.2)
def _(p):
    """small bin of the women's cubicles; lid is a part"""
    B_ = H('plastic', 'A7A498', gloss=.45, yellow=.4, scuff=.7); s = lambda kx, ky, z: [(math.copysign(abs(cos(a)) ** .4, cos(a)) * .075 * kx, math.copysign(abs(sin(a)) ** .4, sin(a)) * .21 * ky, z) for a in np.linspace(0, 2 * pi, 32, endpoint=False)]; loft(p, [s(.90, .95, 0), s(.94, .97, .006), s(1, 1, .40), s(1.05, 1.02, .404), s(1.05, 1.02, .416), s(.98, .985, .416), s(.94, .97, .39)], B_, top=False)
    with p.part('lid', (0, .205, .418)): loft(p, [s(1.06, 1.03, .416), s(1.07, 1.035, .424), s(1.05, 1.02, .440), s(.90, .95, .450), s(.5, .6, .454)], B_)
    p.fx = [('hand', (0, -.2, .43), .08, .9), ('scuff', 0, .1, 1), ('floor', .08, .5)]; p.col(0, 0, 0, .15, .42, .45)
@hprop('floor_drain', atlas='wash', size=256, kk=.9)
def _(p):
    """floor drain, cast grating"""
    I_ = H('metal', '6A6C6A', gloss=.45, tarnish=.8, rust=.5, grime=.9); plate(p, 0, 0, 0, [rrect(.20, .20, .008, 3), circ(.082, 32)], .006, SST, bev=.0015); p.lathe(0, 0, .0004, [(.083, 0), (0, .0002)], BLK, seg=24); holes = [[(r_ * cos(t) + 0, r_ * sin(t)) for r_, t in [(q, a0 + s * da) for q, s in ((r0, -1), (r1, -1), (r1, 1), (r0, 1))]] for r0, r1, n, da in ((.022, .040, 6, .28), (.050, .070, 12, .15)) for a0 in np.linspace(0, 2 * pi, n, endpoint=False)]; plate(p, 0, 0, .002, [circ(.0805, 40)] + holes, .0038, I_, bev=.0008); p.lathe(0, 0, .0052, [(.006, 0), (.005, .002), (0, .0022)], STL, seg=10); p.fx = [('stain', (.02, .01, .005), .09, '5A4A32', .8), ('floor', .01, .4), ('hand', (0, 0, 0), .001, 0)]
@hprop('floor_polisher', atlas='wash', size=1024, kk=2., print_scale=1.4)
def _(p):
    """the polisher that hums through the prologue; handle and disc are parts"""
    R_ = H('paint', '7A2E28', under='8B8D8E', chip=.6, gloss=.5, rust=.2); p.lathe(0, 0, .035, [(.10, .0), (.205, 0), (.218, .010), (.222, .035), (.210, .058), (.150, .085), (.120, .092), (.115, .10)], R_, seg=40); p.torus(0, 0, .055, .221, .012, RUB, seg=36, sub=8)
    with p.part('disc', (0, 0, .03)): p.lathe(0, 0, .0, [(.05, 0), (.200, 0), (.205, .006), (.205, .026), (.195, .032), (.05, .034)], H('foam', '6A3A2A', cell=.6, grime=.8), seg=36); p.lathe(0, 0, .030, [(.03, 0), (.19, .0), (.19, .008), (.03, .010)], BLK, seg=24)
    p.lathe(0, 0, .130, [(.112, 0), (.116, .006), (.116, .150), (.108, .165), (.085, .180), (.04, .188), (0, .189)], H('metal', '9A9C9C', gloss=.55, tarnish=.5), seg=32, fn=lambda a, i: 1 + (.03 if int(a / (2 * pi) * 32) % 2 and 0 < i < 3 else 0)); p.box(0, .150, .10, .16, .07, .08, R_, r=.012); [p.lathe(s * .105 - .011, .175, .045, [(0, 0), (.036, 0), (.044, .004), (.044, .018), (.036, .022), (0, .022)], RUB, seg=20, axis='x') for s in (-1, 1)]; p.tube([(-.12, .175, .045), (.12, .175, .045)], .007, STL, seg=8)
    with p.part('handle', (0, .155, .16)):
        p.tube([(-.0, .155, .16), (0, .47, 1.04)], .0165, CHR2, seg=14); p.box(0, .462, 1.02, .075, .080, .115, H('plastic', '2A2B2C', gloss=.4), r=.014); p.tube(bend([(-.20, .54, 1.055), (-.17, .475, 1.075), (.17, .475, 1.075), (.20, .54, 1.055)], .03, 5), .0125, CHR2, seg=12); [p.tube([(s * .125, .475, 1.075), (s * .172, .478, 1.074), (s * .203, .546, 1.053)], .0175, H('rubber', '1B1B1C', gloss=.3), seg=12) for s in (-1, 1)]; p.box(.0, .425, 1.095, .028, .040, .014, H('plastic', 'A8322A', gloss=.5), r=.003)
        [p.tube(cr([(s * .03, .43 + .004 * k, .98 - k * .004), (s * .07, .415, .84), (s * .03, .375, .62 + k * .02), (-s * .02, .33, .60)], 5), .0045, H('rubber', 'B07A2A', gloss=.35), seg=7) for s in (-1, 1) for k in range(3)]; p.box(0, .345, .60, .09, .02, .02, STL, r=.004)
    cablerun(p, [(0, .43, 1.0), (-.04, .36, .72), (-.03, .22, .42), (0, .10, .29)], .0048, H('rubber', 'B07A2A', gloss=.35)); sticker(p, 0, -.1168, .215, .10, .067, 'w2l_college', gloss=.4, wear=.6) if False else None
    p.fx = [('hand', (s * .19, .51, 1.065), .06, 1) for s in (-1, 1)] + [('scuff', .03, .10, 1), ('floor', .08, .5), ('dust', .2)]; p.col(0, 0, 0, .44, .44, .32); p.col(0, .33, .3, .10, .30, .80)
@hprop('broom_dustpan', atlas='wash', size=512, kk=1.4)
def _(p):
    """lobby broom and long dustpan, leaning on nothing: made to stand against a wall behind them (+y)"""
    W_ = H('wood', 'B08A56', axis='z', wear=.7); BL = H('plastic', '2F5A44', gloss=.35, scuff=.7)
    with p.at(-.13, 0, 0, rx=-7):
        p.tube([(0, 0, .16), (0, 0, 1.02)], .0110, W_, seg=10); p.box(0, 0, .125, .22, .040, .050, BL, r=.010); r2 = random.Random(5)
        for i in range(110): x = -.10 + .20 * r2.random(); y = .030 * (r2.random() - .5); p.tube([(x, y, .13), (x * 1.10 + .014 + r2.uniform(-.006, .006), y * 1.6, .004 + r2.uniform(0, .010))], .0014, H('fur', '6A5A3E', scale=.4), seg=3, caps=False)
    with p.at(.15, -.02, 0, rx=-6): p.tube([(0, .055, .12), (0, .06, .92)], .0085, STL, seg=10); p.tube(bend([(0, .06, .88), (0, .06, .955), (0, -.0, .955)], .02, 4), .012, RUB, seg=10); p.prism(0, 0, 0, [(-.115, 0), (.07, .004), (.075, .16), (.055, .165), (.050, .02), (-.115, .003)], .26, BL, r=.002, axis='x'); [p.box(s * .128, -.02, .002, .005, .17, .09, BL, r=.002) for s in (-1, 1)]
    p.fx = [('hand', (-.13, .1, .9), .12, 1), ('hand', (.15, .05, .93), .06, 1), ('floor', .12, .8), ('scuff', 0, .06, 1)]; p.col(0, .04, 0, .50, .20, 1.0)
