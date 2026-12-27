"""Second wave: things that are held in the hand and read from close by. Every prop here is painted (w2_tools_kit), papers come from w2_tools_ink."""
from w2_tools_kit import *
import w2_tools_ink as ink
_uv = os.path.join(HERE, 'w2_tools_uv.json')
if os.path.exists(_uv): PRN.update({k: v for k, v in json.load(open(_uv)).items() if k.startswith('w2_')})
MATS['mat_w2_papers'] = M(tex='T_w2_papers_A.jpg', smooth=.10, detail=.20)
STEEL, BRASS, DARK = '9A9C9E', 'B08A46', '4A4A4C'
def tapeflag(p, x, y, z, w, h, art, ry=0, rx=0, r=.009):
    """cloth tape folded round a bar (axis x) and stuck to itself like a flag"""
    with p.at(x, y, z, rx=rx, ry=ry):
        f = lambda s: (lambda u, v: (w * (u - .5) * s, -s * (.0004 + (r * .9 if v > .999 else 0) + .0006 * sin(3 * u + v)), -r * .72 - h * (1 - v) if v < .999 else -r * .45)); label(p, f(1), 8, 5, art, gloss=.2, wear=.35); label(p, f(-1), 8, 5, art, gloss=.2, wear=.35)
        p.tube([(-w / 2, 0, 0), (w / 2, 0, 0)], r * 1.06, H('paper', 'DCCFA8', gloss=.2), seg=14, caps=False)
def loose_string(p, pts, r=.0011, col='B9A987', n=5): p.tube(cr(pts, n), r, H('cloth', col, scale=.35, fade=.2), seg=5)

@hprop('winding_handle', size=1024, kk=1.0)
def _(p):
    """crank for the shutters: socket to the back (+z of the shaft), grip to the front; lies flat"""
    B = H('paint', '59664F', under='7C7F82', chip=.75, gloss=.45, rust=.35); z = .019; S = H('metal', '86888A', gloss=.60, tarnish=.6, rust=.25)
    p.tube(bend([(-.10, .075, z), (-.10, 0, z), (.10, 0, z), (.10, -.032, z)], .026, 6), .0082, B, seg=14)
    p.tube([(-.10, .048, z), (-.10, .056, z), (-.10, .064, z), (-.10, .070, z)], [.0084, .0125, .0140, .0135], S, seg=14, caps=False)          # weld bead
    sq = [(c * .0085, d * .0085) for c, d in ((1, 1), (-1, 1), (-1, -1), (1, -1))]; plate(p, -.10, .089, z, [circ(.0165, 28), sq], .044, S, bev=.0012, axis='y', seg=2); p.box(-.10, .072, z - .008, .016, .004, .016, 'H|plastic|0C0B0A|gloss=0.1|scuff=0', r=0)
    screw(p, -.10, .097, z + .0162, .0045, S, 'z')
    with p.part('grip', (.10, -.09, z)):
        W = H('wood', '9A6B3E', dark='4A2C16', axis='y', gloss=.42, ring=150, wear=.8, grime=.9)
        p.lathe(.10, -.030, z, [(.0095, 0), (.0135, .0015), (.0150, .006), (.0142, .014), (.0155, .030), (.0176, .055), (.0180, .072), (.0168, .092), (.0140, .107), (.0100, .1135), (.0086, .115)], W, seg=24, axis='y'); p.lathe(.10, -.0290, z, [(.0125, 0), (.0135, .0008), (.0135, .0022), (.0086, .003)], S, seg=20, axis='y')
        p.lathe(.10, -.145, z, [(.0112, 0), (.0115, .0016), (.0078, .0019), (.0072, .0045), (.0045, .0066), (0, .0072)], S, seg=18, axis='y')
    tapeflag(p, .012, 0, z, .082, .0142, 'w2l_desk', rx=-62, r=.0084)
    p.fx = [('hand', (.10, -.09, z), .075, .9), ('hand', (-.03, 0, z), .06, .8), ('hand', (.085, 0, z), .035, .6), ('chip', (-.10, .05, z), .05, 1), ('stain', (.10, -.05, z), .03, '7A5A40', .5), ('dust', .22)]; p.extra['socket'] = [.10, .019, -.111]
@hprop('gary_torch', size=1024, kk=.9)
def _(p):
    """four-cell torch of the night guard; the beam goes to the front"""
    K = H('paint', '1D1E20', under='A9ABAE', chip=.55, gloss=.50, grime=.35); r, z = .0195, .0345
    p.lathe(0, .150, z, [(0, 0), (.0125, 0), (.0165, .0015), (.0190, .006), (.0196, .012), (.0190, .0165), (.0178, .0175), (.0178, .0190), (r, .0200), (r, .066)], K, seg=36, axis='y')
    p.lathe(0, .150, z, [(r, .066), (r + .0004, .0675), (r + .0004, .163), (r, .1645), (r, .168)], K, seg=36, axis='y')
    p.lathe(0, .150, z, [(r, .168), (r, .2185), (.0180, .2200), (.0180, .2222), (.0205, .2235), (.0215, .2290), (.0262, .2440), (.0310, .2580), (.0330, .2640), (.0330, .2680), (.0316, .2688), (.0316, .2712), (.0330, .2720), (.0330, .2752), (.0316, .2760), (.0316, .2784), (.0332, .2792), (.0342, .2830), (.0342, .2985), (.0334, .3000), (.0304, .3004), (.0300, .2970)], K, seg=40, axis='y')
    p.lathe(0, .150, z, [(.0300, .2970), (.0285, .2935), (.0215, .2760), (.0120, .2630), (.0050, .2590), (.0046, .2590)], H('metal', 'D8DADB', gloss=.93, tarnish=.15, grime=.1), seg=36, axis='y')
    with p.part('emi_bulb', (0, -.12, z)): p.lathe(0, .150, z, [(.0045, .2590), (.0045, .2640), (.0038, .2665), (0, .2680)], 'emi_white', seg=12, axis='y')
    with p.part('lens', (0, -.145, z)): p.lathe(0, .150, z, [(0, .2958), (.0301, .2958)], 'mat_plastic_clear', seg=28, axis='y')
    with p.at(0, -.040, z + r):   # switch plate
        plate(p, 0, 0, -.0012, [rrect(.0165, .034, .008, 6)], .0032, H('rubber', '232425'), bev=.0010, seg=2)
        with p.part('switch', (0, .006, .0012)): p.lathe(0, .006, .0012, [(.0056, 0), (.0056, .0016), (.0046, .0030), (.0020, .0036), (0, .0037)], H('rubber', '7A1E18', gloss=.35), seg=18); 
        for i in range(4): p.box(0, -.0045 - i * .0024, .0017, .0096, .0011, .0011, H('rubber', '232425'), r=.0004, seg=1)
    label(p, lambda u, v: ((r + .0011 + .0006 * (u > .97)) * sin(rad(-24 + 46 * v)), .064 - .074 * u + .002 * v, z + (r + .0011 + .0006 * (u > .97)) * cos(rad(-24 + 46 * v))), 12, 7, 'w2l_nottoy', gloss=.25, wear=.4, grime=.5)
    p.tube(cr([(.006, .150, z), (.012, .163, z - .006), (.0, .170, z - .014), (-.012, .162, z - .010), (-.006, .150, z)], 5), .0012, H('metal', STEEL), seg=6); loose_string(p, [(0, .170, z - .013), (.012, .190, .010), (.034, .196, .0035), (.056, .170, .0022), (.052, .130, .0022), (.030, .112, .0022), (.024, .140, .003), (.018, .172, .010), (.002, .170, z - .012)], .0016, '2B2C30')
    p.fx = [('knurl', (0, 0, z), 'y', -.012, .082, .0003, 40, .0032), ('hand', (0, .03, z), .085, .8), ('chip', (0, -.150, z), .03, 1), ('scuff', 0, .012, .8), ('dust', .10)]
@hprop('gary_torch_cradle', size=512, kk=1.1)
def _(p):
    """charging cradle on the wall of the security office"""
    P_ = H('plastic', '2A2B2D', gloss=.35, scuff=.5); plate(p, 0, .034, .11, [rrect(.085, .22, .012, 5)], .012, P_, bev=.002, axis='y', seg=2)
    for zz in (.035, .165):
        p.torus(0, 0, zz, .0245, .0052, P_, seg=22, sub=8, a0=-250, a1=70); p.box(0, .0265, zz - .013, .030, .014, .026, P_, r=.004)
    p.box(0, .008, .0, .058, .056, .012, P_, r=.004); [p.box(s * .012, .008, .012, .004, .010, .002, H('metal', BRASS), r=.0006) for s in (-1, 1)]; [screw(p, 0, .0278, q, .004, H('metal', STEEL)) for q in (.10, .205)]
    with p.part('emi_led', (.028, .027, .095)): p.cyl(.028, .0282, .095, .0024, .003, 'emi_green', seg=10, axis='y', bev=.0008)
    sticker(p, 0, .0278, .130, .052, .0090, 'w2l_nottoy', rz=2); p.tube(cr([(-.030, .034, .004), (-.034, .030, -.03), (-.030, .036, -.08), (-.036, .036, -.16)], 6), .0026, H('rubber', '1A1A1B'), seg=8); p.fx = [('hand', (0, 0, .10), .07, .4), ('dust', .7)]
@hprop('walkie', size=1024, kk=.8)
def _(p):
    K = H('plastic', '26282A', gloss=.38, scuff=.75, grain=1.); K2 = H('plastic', '1B1C1D', gloss=.30, scuff=.6); w, d = .060, .033
    with p.at(0, 0, 0): p.prism(0, 0, 0, [(-.0285, 0), (.0285, 0), (.0295, .008), (.0300, .062), (.0288, .066), (.0288, .072), (.0300, .076), (.0300, .150), (.0270, .157), (-.0270, .157), (-.0300, .150), (-.0300, .076), (-.0288, .072), (-.0288, .066), (-.0300, .062), (-.0295, .008)], d, K, r=.0042, seg=3)
    plate(p, 0, -.0170, .1085, [rrect(.047, .070, .006, 4)], .0024, K2, bev=.0009, axis='y', seg=2)
    for i in range(9): p.box(0, -.0183, .1085 - .0145 + i * .0044, .036 - .010 * (abs(i - 4) / 4) ** 3, .0024, .0021, K, r=.0008, seg=1)
    [p.cyl(q, -.0181, .1385, .0011, .0008, 'H|plastic|070707|gloss=0.05', seg=8, axis='y', bev=0) for q in (-.004, 0, .004)]; sticker(p, 0, -.0184, .0800, .0290, .0125, 'w2l_radio', gloss=.4, wear=.5)
    sticker(p, 0, -.0168, .040, .046, .0066, 'w2l_nottoy', rz=-3, gloss=.2); p.box(0, -.0172, .016, .030, .0018, .010, K2, r=.0007); [p.box(0, -.0182, .0178 + i * .0024, .026, .0010, .0011, K, r=.0003, seg=1) for i in range(3)]
    p.lathe(-.0165, 0, .155, [(.0088, 0), (.0088, .008), (.0076, .010), (.0070, .013), (.0070, .040), (.0062, .044), (.0055, .046), (.0050, .118), (.0056, .121), (.0056, .134), (.0046, .138), (0, .139)], H('rubber', '1C1D1E', gloss=.28), seg=16)
    with p.part('knob', (.0070, 0, .157)):
        p.lathe(.0070, 0, .1575, [(.0080, 0), (.0080, .0095), (.0072, .0108), (0, .0110)], K2, seg=20, fn=lambda a, i: 1 + (.05 * cos(a * 10) if i == 1 or i == 0 else 0)); p.box(.0070, -.0055, .1680, .0011, .005, .0011, H('plastic', 'E8E4D8'), r=.0003, seg=1)
    p.lathe(.0215, 0, .1575, [(.0056, 0), (.0056, .007), (.0048, .0080), (0, .0082)], K2, seg=14)
    with p.part('emi_led', (.0145, -.010, .157)): p.ball(.0145, -.0105, .1570, .0018, 'emi_red', seg=10, rings=5, z0=0)
    with p.part('ptt', (-.0305, 0, .115)): p.box(-.0308, 0, .098, .0042, .0150, .034, H('rubber', '2A2B2C', gloss=.3), r=.0018, seg=2); [p.box(-.0331, 0, .108 + i * .0045, .0010, .010, .0016, H('rubber', '2A2B2C'), r=.0004, seg=1) for i in range(4)]
    [p.box(-.0306, 0, q, .0032, .0100, .0085, K2, r=.0014) for q in (.078, .0885)]; p.box(.0305, 0, .115, .0030, .014, .024, K2, r=.001)
    with p.at(0, .0180, 0): p.prism(0, .0040, .070, [(-.011, 0), (.011, 0), (.013, .012), (.013, .062), (.009, .070), (-.009, .070), (-.013, .062), (-.013, .012)], .0016, H('metal', '6E7072', gloss=.55), r=.0004, seg=1); p.box(0, .0, .124, .022, .009, .014, K2, r=.002)
    p.fx = [('hand', (-.03, 0, .12), .035, 1), ('hand', (0, 0, .05), .05, .4), ('chip', (.03, 0, .157), .02, 1), ('scuff', 0, .02, 1), ('dust', .12)]
@hprop('walkie_cradle', size=512, kk=1.1)
def _(p):
    K = H('plastic', '2A2C2E', gloss=.35, scuff=.5)
    for s in (-1, 1): p.prism(s * .0405, 0, 0, [(-.045, 0), (.045, 0), (.045, .038), (.036, .046), (-.030, .032), (-.045, .016)], .010, K, r=.002, axis='x', seg=2)
    p.box(0, .031, 0, .076, .024, .044, K, r=.002); p.box(0, -.031, 0, .076, .028, .020, K, r=.002); p.box(0, 0, 0, .076, .044, .008, K, r=.001); [p.box(q * .010, .002, .008, .004, .008, .002, H('metal', BRASS), r=.0004) for q in (-1, 1)]
    with p.part('emi_led', (.028, -.0455, .010)): p.cyl(.028, -.0450, .010, .0022, .0026, 'emi_red', seg=10, axis='y', bev=.0008)
    sticker(p, -.010, -.0452, .010, .046, .0078, 'w2l_radio', gloss=.4); p.tube(cr([(.02, .043, .010), (.03, .060, .004), (.06, .085, .003), (.05, .12, .003)], 6), .0024, H('rubber', '1A1A1B'), seg=8); p.fx = [('dust', .8)]
@hprop('diesel_can', size=1024, kk=1.5, print_scale=1.5)
def _(p):
    """ten litres, borrowed 2/11"""
    Y = H('paint', 'A27C24', under='5D564B', chip=.72, gloss=.42, rust=.75, grime=.8); w, d, h = .285, .125, .345
    def rel(x, z):
        u, v = abs(x) / (w / 2), abs(z - h / 2) / (h / 2); q = 0
        if u < .74 and v < .80: e = min((.74 - u) * w / 2, (.80 - v) * h / 2); q = -.0055 * min(1, e / .010); k = abs(u / .74 - v / .80); q += .0055 * max(0, 1 - k / .13) if (u > .60 or v > .52) else 0
        return q
    shell(p, w, d, h, .038, Y, rel, rings=15, dome=.003, edge=.016, n=7, seam=(.0045, .0045))
    for y in (-.034, 0, .034): p.tube(bend([(-.105, y, h - .012), (-.098, y, h + .036), (.052, y, h + .036), (.058, y, h - .012)], .018, 5), .0072, Y, seg=10)
    S = H('metal', '77797B', gloss=.5, rust=.4); p.lathe(.104, 0, h - .016, [(.030, 0), (.030, .012), (.026, .020), (.0235, .024), (.0235, .046), (.0265, .048), (.0265, .053), (.021, .054)], Y, seg=24)
    with p.part('cap', (.128, 0, h + .036)):
        p.lathe(.104, 0, h + .037, [(.0285, 0), (.0285, .010), (.0265, .0135), (.012, .0150), (0, .0145)], S, seg=24); p.box(.104, 0, h + .049, .012, .058, .006, S, r=.002); p.tube(bend([(.130, -.030, h + .036), (.130, -.030, h + .052), (.075, -.018, h + .062), (.070, 0, h + .062), (.075, .018, h + .062), (.130, .030, h + .052), (.130, .030, h + .036)], .008, 3), .0028, S, seg=8); p.lathe(.104, 0, h + .034, [(.0215, 0), (.0215, .004)], H('rubber', '171717'), seg=20)
    p.box(.133, 0, h + .018, .008, .070, .020, S, r=.002)
    sticker(p, 0, -.0600, .158, .150, .075, 'w2l_diesel', gloss=.35, wear=.75, grime=.6); sticker(p, -.018, -.0605, .222, .150, .028, 'w2l_borrowed', rz=-2.5, gloss=.2, wear=.35, grime=.7)
    p.fx = [('drip', (.112, -.066, h + .02), .30, .020, '1E160C', .75), ('drip', (.085, -.066, h - .01), .14, .010, '1E160C', .6), ('drip', (.145, 0, h + .02), .30, .028, '1E160C', .7), ('stain', (.104, 0, h), .075, '5A4326', .85), ('hand', (-.02, 0, h + .036), .07, 1), ('scuff', 0, .035, 1), ('floor', .05, .5), ('dust', .25)]
@hprop('coin_tin', size=1024, kk=1.0, print_scale=1.35)
def _(p):
    """biscuit tin with a slot cut in the lid"""
    B = H('paint', '2C4A57', under='B2AFA6', chip=.65, gloss=.55, rust=.25); G = H('paint', 'B7913F', under='B2AFA6', chip=.7, gloss=.5); T = H('metal', 'A9A69C', gloss=.55, tarnish=.6); O = rrect(.170, .118, .024, 6); o = O
    def wall(z0, z1, L, mat, fl=False): n = len(L); vs = [(u, v, z0) for u, v in L] + [(u, v, z1) for u, v in L]; f = [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)]; p.add(vs, [q[::-1] for q in f] if fl else f, mat)
    I = rrect(.1675, .1155, .0228, 6); wall(.003, .012, O, G); wall(.012, .058, O, B); wall(.058, .074, O, G); wall(.004, .074, I, T, True); plate(p, 0, 0, 0, [rrect(.172, .120, .025, 6)], .0040, G, bev=.0012); p.tube([(u, v, .074) for u, v in rrect(.1688, .1168, .0234, 6)], .0011, T, seg=6, closed=True)
    r = random.Random(4); R = [(.0122, 'metal', 'B98F45'), (.0122, 'metal', 'B98F45'), (.0095, 'metal', '9A9C9E'), (.0122, 'metal', '9A9C9E'), (.0095, 'metal', '8A5230')]
    for i in range(34): q = r.choice(R); x, y = r.uniform(-.066, .066), r.uniform(-.042, .042); lev = i // 12; p.at_ = None; \
        [None for _ in [0]]; ctx = p.at(x, y, .0055 + lev * .0034 + r.uniform(0, .002), rx=r.uniform(-13, 13) * (lev > 0), ry=r.uniform(-13, 13) * (lev > 0)); ctx.__enter__(); p.lathe(0, 0, 0, [(0, 0), (q[0], 0), (q[0], .0018), (q[0] * .88, .0018), (q[0] * .85, .0014), (0, .0014)], H('metal', q[2], gloss=.55, tarnish=.7), seg=14); ctx.__exit__()
    with p.part('lid', (0, .060, .074)):
        L = rrect(.1745, .1225, .0262, 6); slot = rrect(.034, .0050, .0008, 1); wall(.0622, .0780, L, G); wall(.0622, .0775, rrect(.1725, .1205, .0252, 6), T, True); plate(p, 0, 0, .0770, [rrect(.1745, .1225, .0262, 6), slot], .0022, B, bev=.0009); p.tube([(u, v, .0790) for u, v in rrect(.150, .098, .016, 6)], .0012, G, seg=6, closed=True)
        label(p, lambda u, v: (-.0785 + .157 * u, -.0312 + .0265 * (v - .5), .07955 + .0004 * (u > .97)), 8, 2, 'w2l_college', gloss=.2, wear=.25, grime=.4)
    label(p, lambda u, v: (-.066 + .132 * u, -.05945 - .0002, .023 + .0245 * v), 8, 2, 'w2l_college', gloss=.2, wear=.4, grime=.6)
    p.fx = [('hand', (0, -.06, .07), .06, .8), ('worn', (.0, 0, .079), .022, 'B2AFA6', .8), ('hand', (.085, 0, .04), .04, .7), ('chip', (-.087, -.06, .078), .03, 1), ('scuff', 0, .008, 1), ('dust', .15)]
@hprop('coin', size=256, kk=.5)
def _(p): p.lathe(0, 0, 0, [(0, 0), (.0116, 0), (.0122, .0004), (.0122, .0017), (.0116, .0021), (.0106, .0021), (.0102, .0016), (0, .0016)], H('metal', 'B98F45', gloss=.6, tarnish=.6), seg=28); plate(p, 0, 0, .0013, [[(.0072 * (1 if i % 2 else .42) * cos(pi * i / 5 + pi / 2), .0072 * (1 if i % 2 else .42) * sin(pi * i / 5 + pi / 2)) for i in range(10)]], .0006, H('metal', 'B98F45', gloss=.7), bev=.0002); p.fx = [('hand', (0, 0, .002), .010, .8)]

@hprop('reel_last', size=1024, kk=1.2, print_scale=1.5)
def _(p):
    """reel 5 of 5, lies flat; the last metres hang loose"""
    A = H('metal', 'A4A6A7', gloss=.60, tarnish=.45, brushed=.6); R = .19; h = .044
    def kid(a, r0=.072, r1=.150, w=27): q = []; [q.append((r1 * cos(rad(a + t)), r1 * sin(rad(a + t)))) for t in np.linspace(-w, w, 9)]; [q.append((r0 * cos(rad(a + t)), r0 * sin(rad(a + t)))) for t in np.linspace(w * .72, -w * .72, 6)]; c = Vector((sum(x for x, y in q) / len(q), sum(y for x, y in q) / len(q), 0)); return [tuple((Vector((x, y, 0)) * .97 + c * .03).to_2d()) for x, y in cr([(x, y, 0) for x, y in q], 2, True) for x, y in [(x, y)]] if False else q
    for z in (0, h - .0026): plate(p, 0, 0, z, [circ(R, 72), circ(.0135, 24)] + [kid(a) for a in range(30, 390, 72)] + [circ(.0042, 10, .030 * cos(rad(a)), .030 * sin(rad(a))) for a in (0, 120, 240)], .0026, A, bev=.0009)
    for z in (0, h - .0040): p.torus(0, 0, z + .002, R - .0012, .0024, A, seg=72, sub=6)
    F = H('plastic', '2A1D16', gloss=.55, scuff=.15, grime=.1); p.lathe(0, 0, .0045, [(.050, 0), (.1560, 0), (.1572, .0006), (.1572, .0344), (.1560, .035), (.050, .035)], F, seg=72); p.lathe(0, 0, .003, [(.0500, 0), (.0500, .038)], H('metal', '8E9092', gloss=.5), seg=36); p.lathe(0, 0, .0022, [(.0300, 0), (.0300, .040), (.0140, .040), (.0140, 0)], A, seg=28)
    # loose end: film with perforation, edge standing up as it leaves the reel
    path = cr([(.1575 * cos(rad(200 + a)), .1575 * sin(rad(200 + a)), 0) for a in range(0, 60, 12)] + [(-.012, -.172, 0), (.050, -.196, 0), (.118, -.186, 0), (.165, -.215, 0), (.150, -.262, 0), (.096, -.270, 0), (.070, -.238, 0)], 6); n = len(path)
    for sg in (1, -1):
        vs, uv = [], []
        for i, q in enumerate(path): t = (path[min(n - 1, i + 1)] - path[max(0, i - 1)]).normalized(); nn = Vector((t.y, -t.x, 0)) * .00012 * sg; k = max(0, (i / n - .45) / .55); tilt = nn.normalized() * sg * .006 * k * sin(i * .35); [vs.append(tuple(q + nn + tilt * (j * 2 - 1) + Vector((0, 0, .0048 + .034 * j - .0035 * k)))) for j in (0, 1)]; [uv.append((i / (n - 1) * 5.0 % 1.0001, j)) for j in (0, 1)]
        fs = [[2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1] for i in range(n - 1)]; p.add(vs, fs if sg > 0 else [f[::-1] for f in fs], H('print', 'w2l_film', gloss=.62, wear=.1, grime=.1), uv=uv)
    with p.at(-.112, .092, h - .0001, rz=38): label(p, lambda u, v: (.115 * (u - .5), .029 * (v - .5), .0004 + .0009 * abs(2 * u - 1) ** 6), 8, 2, 'w2l_reel', gloss=.15, wear=.25)
    p.fx = [('rings', (0, 0, 0), 'z', .050, .157, .00020, .0011), ('hand', (-.16, -.09, h), .06, .8), ('hand', (.17, .06, h), .05, .8), ('scuff', 0, .004, .6), ('dust', .22)]
_hand = json.load(open(os.path.join(HERE, 'w2_tools_hand.json')))
for _v in [*_hand['v'], *_hand['j'].values()]: _v[0] *= -1     # the cut was taken in a left-handed frame: this makes it the right hand again
def hand_mesh(tris=None, cut=-.034):
    """right hand of the CC0 base mesh; thumb towards -x, y to the finger tips, z out of the back of the hand"""
    me = bpy.data.meshes.new('h'); me.from_pydata([tuple(v) for v in _hand['v']], [], _hand['f']); o = bpy.data.objects.new('h', me); bpy.context.scene.collection.objects.link(o); bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=(0, cut, 0), plane_no=(0, 1, 0), clear_inner=True); bpy.data.objects.remove(o); return bm
@hprop('mannequin_hand', size=1024, kk=.9)
def _(p):
    """right hand off a shop-window figure, palm down, fingers to the front. The ring finger broke once and was mended by somebody neat"""
    B = H('bone', 'D8C6A8', gloss=.66, chip=.75, under='A79C88', grime=.55); bm = hand_mesh(cut=-.030); j = {k: Vector(v) for k, v in _hand['j'].items()}
    a, b = j['4-1'], j['4-4']; d = (b - a).normalized(); brk = a.lerp(j['4-2'], .72)
    for v in bm.verts:
        c = v.co; w = min(1, abs(c.y + .030) / .02)
        if (c - brk).dot(d) > 0 and (c - (a + d * (c - a).dot(d))).length < .0125: v.co = brk + rot(0, 3.0, -2.2) @ (c - brk) + Vector((.0005, 0, .0003))     # the mended part sits a little off
    bot = min(v.co.z for v in bm.verts); M0 = Matrix.Translation((0, 0, 0)) @ rot(-9, 0, 180); rim = [e for e in bm.edges if e.is_boundary]; f = bmesh.ops.holes_fill(bm, edges=rim, sides=200)['faces']; bmesh.ops.inset_region(bm, faces=f, thickness=.0022, depth=0); g = bmesh.ops.inset_region(bm, faces=f, thickness=.0008, depth=-.0055); bmesh.ops.triangulate(bm, faces=f)
    old = p.M; p.M = p.M @ M0; p.bm(bm, B); S = H('metal', '7D7F82', gloss=.5, rust=.4)
    with p.at(0, -.030, -.006): p.lathe(0, .0060, 0, [(.0125, 0), (.0125, .0030), (.0070, .0034), (.0070, .0125), (.0095, .0130), (.0095, .0185), (.0083, .0198), (0, .0200)], S, seg=20, axis='y'); p.box(0, -.0060, -.0125, .0030, .0052, .025, S, r=.0008)
    W = lambda v: tuple(p.M @ Vector(v)); wn = lambda v: tuple((p.M.to_3x3() @ Vector(v)).normalized()); bk, n0 = W(brk), wn(d); p.M = old
    p.fx = [('seam', bk, n0, .0011, 'EDE3CC', .85, .013), ('seam', bk, n0, .00035, '3A2C1E', .8, .013), ('chip', W(j['2-4']), .016, 1.2), ('chip', W(j['5-3']), .014, .9), ('chip', W((-.03, -.02, 0)), .035, .9), ('worn', W(j['1-4']), .010, 'A79C88', .8), ('hand', W((0, .05, 0)), .05, .4), ('stain', W((.01, -.028, 0)), .040, '8A7458', .8), ('dust', .28, '8F8676')]; p.extra['mended'] = [round(x, 4) for x in (-bk[0], bk[2], -bk[1])]
@hprop('windup_mouse', size=1024, kk=.6)
def _(p):
    """tin mouse with a key; runs to the front"""
    T = H('paint', '6F6A64', under='A8A294', chip=.65, gloss=.55, rust=.2, peel=0); L = .046; n, m = 28, 20
    def body(u, v):   # u along the body nose(-y) to tail, v around
        t = u; r = (sin(pi * min(1, t * 1.02)) ** .62) * (.0205 if t > .45 else .0205 * (.30 + .70 * sst(0, .5, t))); r *= 1 - .10 * max(0, t - .6); a = 2 * pi * v; hx_ = r * 1.02 * sin(a); hz = r * 1.18 * cos(a); y = -L + 2 * L * t; zc = .0125 + .0062 * sst(0, .6, t); z = zc + hz; return (hx_, y, max(z, .0068 + .0002 * cos(a)))
    vs = [body(i / n, j / m) for i in range(1, n) for j in range(m)]; k = len(vs); vs += [(0, -L - .0015, .0128), (0, L, .0165)]; fs = [[(i - 1) * m + j, (i - 1) * m + (j + 1) % m, i * m + (j + 1) % m, i * m + j] for i in range(1, n - 1) for j in range(m)] + [[k, (j + 1) % m, j] for j in range(m)] + [[k + 1, (n - 2) * m + j, (n - 2) * m + (j + 1) % m] for j in range(m)]; p.add(vs, [f[::-1] for f in fs], T)
    p.box(0, .004, .0042, .030, .066, .0040, H('metal', '8C8A84', gloss=.5, rust=.35), r=.001)
    for s in (-1, 1):   # felt ears, eyes, whiskers, folded tin tabs
        with p.at(s * .0105, -.0195, .0300, rx=-8, ry=s * 20, rz=s * 30, sc=.86):
            E = H('cloth', '8C6A66', scale=.4, fade=.3); p.grid(lambda u, v: ((u - .5) * .0165 * (1 - .15 * v) * (sin(pi * (.15 + .7 * v)) ** .5), -.0030 * (2 * u - 1) ** 2 * -1 - .0006, .0150 * v + .0022 * cos(pi * (u - .5)) * v), 8, 6, E); p.grid(lambda u, v: ((u - .5) * .0165 * (1 - .15 * v) * (sin(pi * (.15 + .7 * v)) ** .5), -.0030 * (2 * u - 1) ** 2 * -1 + .0006, .0150 * v + .0022 * cos(pi * (u - .5)) * v), 8, 6, H('cloth', '6F6A64', scale=.4), flip=True)
        p.ball(s * .0072, -.0345, .0205, .0019, H('plastic', '0D0C0B', gloss=.92, scuff=.1, grime=.1), seg=12, rings=8)
        for q in range(3): p.tube(cr([(s * .0032, -.0445, .0125), (s * .012, -.0475, .0135 + q * .0026 - .002), (s * .0205, -.0460 + q * .002, .0112 + q * .0045)], 4), [.0003] * 8 + [.00015], H('plastic', '1A1816'), seg=4)
        with p.part('wheel_l' if s > 0 else 'wheel_r', (s * .0165, .010, .0075)): p.lathe(s * .0165 + .0017, .010, .0075, [(0, -.0036), (.0060, -.0036), (.0075, -.0030), (.0075, -.0006), (.0060, 0), (.0020, 0), (.0018, .0006), (0, .0007)], H('rubber', '2A2422', gloss=.3), seg=20, axis='x')
        for q in range(4): p.box(s * .0196, -.018 + q * .014, .0066, .0012, .004, .0020, T, r=.0003, seg=1)
    p.ball(0, -L - .0018, .0132, .0026, H('plastic', '5A2B2A', gloss=.6), seg=12, rings=8)
    with p.part('wheel_f', (0, -.026, .0050)): p.lathe(-.0022, -.026, .0050, [(0, 0), (.0042, 0), (.0050, .0006), (.0050, .0038), (.0042, .0044), (0, .0044)], H('rubber', '2A2422'), seg=16, axis='x')
    p.tube(cr([(0, L - .001, .0150), (.002, .056, .0135), (.012, .070, .0060), (.030, .082, .0030), (.046, .076, .0026), (.050, .060, .0026), (.040, .052, .0026)], 6), [.0017] * 14 + [.0014] * 10 + [.0011] * 13, H('leather', '5E4638'), seg=8)
    with p.part('key', (.0205, .012, .0215)):
        K = H('metal', 'A98B4A', gloss=.6, tarnish=.55); p.lathe(.0195, .012, .0215, [(.0040, 0), (.0040, .0012), (.0021, .0016), (.0021, .0110), (.0030, .0114), (.0030, .0150)], K, seg=14, axis='x'); w = [(.0095 + .0072 * cos(a) * (1 if cos(a) > 0 else .8), .0068 * sin(a)) for a in np.linspace(0, 2 * pi, 18, endpoint=False)]; plate(p, .0365, .012, .0215, [[(x, y) for x, y in w], circ(.0030, 10, .0095)][:2], .0016, K, bev=.0004, axis='x') if False else None
        for s in (-1, 1): old = p.M; p.M = p.M @ Matrix.Translation((.0350, .012, .0215)) @ rot(0, 0, 0); plate(p, 0, s * .0082, 0, [[(.0062 * cos(a) , .0062 * sin(a) + 0) for a in np.linspace(0, 2 * pi, 16, endpoint=False)], circ(.0026, 10)], .0015, K, bev=.0004, axis='x'); p.M = old
        p.box(.0342, .012, .0193, .0016, .008, .0044, K, r=.0004)
    p.fx = [('worn', (0, -L, .014), .012, 'A8A294', .9), ('worn', (.0, .006, .0415), .011, 'A8A294', .8), ('seam', (0, 0, 0), (1, 0, 0), .0004, '2A2620', .75, .08), ('hand', (.0205, .012, .0215), .016, .8), ('scuff', 0, .009, 1), ('dust', .12)]
@hprop('plaster', size=512, kk=.5, print_scale=2.2)
def _(p):
    """a plaster in its paper, torn open and folded back for him"""
    w = H('paper', 'ECE7D9', gloss=.16); S = lambda x, y: .0009 + .0020 * abs(sin(x * 60 + 1)) * .4 + .0004 * sin(y * 300)
    for s, L in ((0, .040), (1, .040)):
        with p.at(0, 0, 0): p.grid(lambda u, v: ((-.050 + .058 * u) if s == 0 else (-.050 + .040 * u), .014 * (2 * v - 1), .0002 if s == 0 else .0030 + .0015 * sin(pi * v) + .020 * max(0, u - .55) ** 1.6), 14, 4, w); p.grid(lambda u, v: ((-.050 + .058 * u) if s == 0 else (-.050 + .040 * u), .014 * (2 * v - 1), .0000 if s == 0 else .0028 + .0015 * sin(pi * v) + .020 * max(0, u - .55) ** 1.6), 14, 4, w, flip=True)
    with p.at(-.033, 0, .0048, rz=90): label(p, lambda u, v: (.024 * (u - .5), .026 * (v - .5), .0010 - .0008 * (2 * u - 1) ** 2), 6, 4, 'w2l_plaster', gloss=.16)
    P = H('cloth', 'C99E7C', scale=.5, fade=.1, gloss=.18, grime=.2); arc = lambda t: (-.034 + .082 * t, .0016 + .0050 * max(0, t - .6) ** 1.5 * 4 + .0008 * sin(9 * t)); hw = lambda t: .0095 * (1 - max(0, abs(2 * t - 1) - .80) ** 2 * 11)
    for sg in (1, -1): p.grid(lambda u, v: (arc(u)[0], hw(u) * (2 * v - 1), arc(u)[1] + .0003 * sg), 26, 4, P if sg > 0 else H('paper', 'E9E1CE', gloss=.35), flip=sg < 0)
    p.box(.007, 0, .0020, .023, .0145, .0011, H('cloth', 'F0ECE2', scale=.35, fade=0, grime=.1), r=.0005); [p.cyl(.026 + i * .0035, (j - 1) * .005, .00245 + .0050 * max(0, (.026 + i * .0035 + .034) / .082 - .6) ** 1.5 * 4, .0005, .00012, 'H|plastic|3A2A20|gloss=0.1', seg=6, bev=0) for i in range(4) for j in range(3)]
    p.fx = [('hand', (-.04, 0, 0), .02, .3)]
@hprop('plaster_box', size=512, kk=.8, print_scale=1.6)
def _(p):
    B = H('paint', 'E4DCC6', under='9FA0A0', chip=.5, gloss=.6, rust=.3); p.box(0, 0, 0, .072, .030, .088, B, r=.004); label(p, lambda u, v: (.058 * (u - .5), -.0152, .012 + .062 * v), 2, 2, 'w2l_cross', gloss=.5, wear=.6)
    with p.part('lid', (0, .0155, .086)): p.box(0, 0, .0800, .0745, .0325, .0115, H('paint', '2F6B4A', under='9FA0A0', chip=.6, gloss=.6, rust=.3), r=.0042); p.box(0, -.0165, .0790, .016, .002, .006, H('metal', STEEL), r=.0008)
    [p.cyl(s * .024, .0165, .0835, .0018, .016, H('metal', STEEL), seg=8, axis='x', bev=.0004) for s in (-1, .4)]; p.fx = [('hand', (0, -.016, .082), .02, .8), ('chip', (-.036, -.016, 0), .015, 1), ('dust', .3)]
@hprop('bandage_roll', size=512, kk=.8)
def _(p):
    """gauze bandage, a hand's length unrolled"""
    G = H('cloth', 'E3DCCB', scale=.75, weave=1.2, fade=.15, grime=.3); R = .0265; p.lathe(0, 0, R, [(.0060, -.030), (R * .985, -.0305), (R, -.0290), (R * 1.004, 0), (R, .0290), (R * .985, .0305), (.0060, .030)], G, seg=36, axis='x'); p.lathe(0, 0, R, [(.0060, .030), (.0060, -.030)], H('card', 'B79B73'), seg=16, axis='x')
    path = [(0, R * -1.01 * cos(rad(a)), R + R * 1.01 * sin(rad(a))) for a in range(40, -90, -13)] + [(0, .010, .0009), (.001, .030, .0012), (.002, .045, .0048), (.003, .060, .0012), (.003, .078, .0010), (.004, .092, .0040), (.004, .100, .0012)]; path = [(x, -y, z) for x, y, z in path]; path = [(x, y if i < 10 else -abs(y) - .0, z) for i, (x, y, z) in enumerate(path)]; path = cr([(q[0], q[1], q[2]) for q in path], 3); n = len(path) - 1
    ribbon(p, [(q[0], q[1], q[2] + .0004) for q in path], (1, 0, 0), .0605, .0009, G)
    p.fx = [('rings', (0, 0, R), 'x', .006, .027, .0004, .0011), ('stain', (.02, -.095, 0), .02, 'B8A080', .5)]
@hprop('first_aid_box', atlas='back', size=1024, kk=1.5, print_scale=1.3)
def _(p):
    """wall and carry box: opens to the front, two trays of what is left"""
    G = H('paint', 'D9D3C2', under='8B8D8E', chip=.65, gloss=.55, rust=.45); I = H('paint', 'B9B6AA', chip=.3, gloss=.4); w, d, h = .32, .105, .235; S = H('metal', '8C8E90', gloss=.55, rust=.3)
    plate(p, 0, 0, h / 2, [rrect(w, h, .012, 4), rrect(w - .004, h - .004, .010, 4)], d, G, bev=.0008, axis='y'); p.box(0, d / 2 - .001, 0, w - .003, .002, h, I, r=0); p.box(0, .004, h * .52, w - .006, d - .012, .0022, I, r=0)
    with p.at(0, 0, .002): r_ = p.rnd
    for x, y, rr, hh in ((-.112, -.004, .024, .056), (-.060, .008, .0205, .050)): p.lathe(x, y, .003, [(.006, 0), (rr, 0), (rr, hh), (.006, hh)], H('cloth', 'E3DCCB', scale=.75, weave=1.2, fade=.2), seg=22)
    p.lathe(.0, .008, .003, [(0, 0), (.016, 0), (.017, .002), (.017, .058), (.012, .068), (.009, .070), (.009, .078)], H('plastic', '6A3A1C', gloss=.8, scuff=.1), seg=20); p.lathe(0, .008, .078, [(.011, 0), (.011, .013), (.010, .014), (0, .014)], H('plastic', 'E4E0D4', gloss=.4), seg=16); label(p, lambda u, v: (.0174 * sin(rad(-70 + 140 * u)), .008 - .0174 * cos(rad(-70 + 140 * u)), .012 + .034 * v), 8, 2, 'w2l_cross', gloss=.3, wear=.5)
    p.box(.070, .005, .003, .080, .060, .040, H('card', 'D8D2C0'), r=.001); sticker(p, .070, -.0253, .023, .072, .030, 'w2l_firstaid', gloss=.2)
    for i, (x, hh) in enumerate(((-.125, .062), (-.095, .070), (-.078, .066), (-.02, .040))): p.box(x, 0, h * .52 + .002, .013 if i < 3 else .09, .058, hh, H('paper', ('E9E4D8', 'DCD5C4', 'E9E4D8', 'E2DAC6')[i], gloss=.2), r=.0015)
    with p.at(.085, -.010, h * .52 + .004, rz=12, ry=90 * 0): plate(p, 0, 0, 0, [rrect(.030, .009, .004, 3, .022), circ(.0040, 10, .030)], .002, S); p.tube([(0, 0, .002), (-.055, .004, .002)], .0022, S, seg=6); p.torus(.030, 0, .002, .0085, .0018, S, seg=16, sub=6); p.torus(.030, .017, .004, .0085, .0018, S, seg=16, sub=6)
    with p.part('lid', (-w / 2, -d / 2, h / 2)):
        z = 0; plate(p, 0, -d / 2 - .0125, h / 2, [rrect(w + .003, h + .003, .013, 4), rrect(w - .002, h - .002, .011, 4)], .024, G, bev=.0008, axis='y'); shell_ = H('paint', 'D9D3C2', under='8B8D8E', chip=.7, gloss=.55, rust=.45); plate(p, 0, -d / 2 - .0245, h / 2, [rrect(w + .003, h + .003, .013, 4)], .0024, shell_, bev=.0011, axis='y', seg=2)
        label(p, lambda u, v: (.110 * (u - .5), -d / 2 - .02585, .085 + .110 * v), 2, 2, 'w2l_cross', gloss=.5, wear=.75); sticker(p, 0, -d / 2 - .0259, .046, .170, .040, 'w2l_firstaid', gloss=.5, wear=.7)
        for q in (.06, .175): p.box(w / 2 + .003, -d / 2 - .010, q - .012, .004, .026, .024, S, r=.001); p.box(w / 2 + .0055, -d / 2 - .001, q - .007, .003, .012, .014, S, r=.001)
    for q in (.05, .185): p.cyl(-w / 2 - .0015, -d / 2, q - .012, .0030, .024, S, seg=10, bev=.0005)
    p.tube(bend([(-.045, .01, h), (-.045, .01, h + .024), (.045, .01, h + .024), (.045, .01, h)], .008, 4), .0042, H('plastic', '2F3230', gloss=.4), seg=10); p.fx = [('hand', (w / 2, -d / 2, .06), .05, 1), ('hand', (w / 2, -d / 2, .175), .05, 1), ('hand', (0, .01, h + .024), .05, .8), ('chip', (-w / 2, -d / 2 - .02, 0), .05, 1), ('scuff', 0, .02, 1), ('dust', .35)]; p.col(0, 0, 0, w, d + .025, h)
@hprop('fuse_card', size=512, kk=.6, print_scale=1.8)
def _(p):
    """six cartridge fuses on a card. Six; the seventh pocket was never printed"""
    p.grid(lambda u, v: (.118 * (u - .5), .080 * (v - .5), .0010 + .0012 * (2 * u - 1) ** 2 + .003 * max(0, u + v - 1.75) ** 1.5), 8, 5, H('card', 'D6CBAE')); p.grid(lambda u, v: (.118 * (u - .5), .080 * (v - .5), .0000 + .0012 * (2 * u - 1) ** 2 + .003 * max(0, u + v - 1.75) ** 1.5), 8, 5, H('card', 'B79F78'), flip=True)
    label(p, lambda u, v: (.114 * (u - .5), .076 * (v - .5), .0013 + .0012 * (2 * u * .966 - .966) ** 2 + .003 * max(0, u + v - 1.75) ** 1.5), 8, 5, 'w2l_fusecard', gloss=.25, wear=.35)
    for i in range(6):
        x = -.040 + i * .016
        with p.part(f'fuse_{i + 1}', (x, -.010, .0044)):
            for s in (-1, 1): p.lathe(x, -.010 + s * .0125 + .0035, .0046, [(0, 0), (.0026, 0), (.0031, .0005), (.0031, .0065), (.0026, .0070), (0, .0070)], H('metal', 'B9BABB', gloss=.75, tarnish=.35), seg=14, axis='y')
            p.lathe(x, .0010, .0046, [(.0028, 0), (.0028, .022)], 'mat_plastic_clear', seg=14, axis='y'); p.tube(cr([(x, .0, .0046), (x + .0004, -.006, .0040), (x - .0003, -.014, .0051), (x, -.021, .0046)], 3), .00016, H('metal', 'C9CACB'), seg=4)
    for y in (-.0035, -.0165): p.tube([(-.052, y, .0016)] + [(-.040 + i * .016 + dx, y, z) for i in range(6) for dx, z in ((-.0050, .0022), (0, .0084), (.0050, .0022))] + [(.052, y, .0016)], .0010, H('rubber', 'C7B48C', gloss=.3), seg=5, sx=2.2)
    p.fx = [('hand', (.05, -.03, 0), .02, .7), ('stain', (-.045, .03, 0), .02, '8A7048', .5)]
@hprop('chalk', size=256, kk=.5)
def _(p):
    p.lathe(.028, 0, .0052, [(0, 0), (.0030, .0002), (.0046, .0014), (.0050, .004), (.0052, .040), (.0051, .050), (.0044, .0512), (0, .0514)], H('foam', 'E8E4DA', cell=.6, grime=.3), seg=16, axis='x')
    for i in range(3): p.torus(.066 + i * .0016, 0, .0052, .0054, .0008, H('cloth', 'B9A987', scale=.3), seg=14, sub=5, axis='x')
    loose_string(p, [(.0695, .004, .006), (.082, .010, .0012), (.095, -.012, .0010), (.070, -.040, .0010), (.025, -.036, .0010), (-.020, -.050, .0010), (-.055, -.024, .0010), (-.050, .012, .0010), (-.020, .030, .0010), (.010, .024, .0012), (.006, .008, .0026), (-.010, .020, .0012)], .0009); p.fx = [('worn', (.028, 0, .006), .008, 'F4F2EC', .8), ('hand', (.05, 0, .005), .012, .5)]
def spool(p, x, y, z, col, fill=1., rz=0, lie=True, r=.0135, h=.032):
    """wooden reel of thread; fill 0..1 of what is still on it"""
    W = H('wood', 'C09A66', dark='8A6338', axis='y' if lie else 'z', gloss=.35, ring=220, grime=.4)
    with p.at(x, y, z + (r if lie else 0), rx=90 if lie else 0, rz=rz):
        p.lathe(0, 0, -h / 2 if lie else 0, [(.0030, 0), (r - .0008, 0), (r, .0008), (r, .0026), (.0068, .0062), (.0066, h - .0062), (r, h - .0026), (r, h - .0008), (r - .0008, h), (.0030, h)], W, seg=22); q = .0069 + (.0128 - .0069) * fill
        p.lathe(0, 0, -h / 2 if lie else 0, [(.0066, .0050), (q - .0006, .0044 + (.0128 - q) * .3), (q, .0062), (q * 1.01, h / 2), (q, h - .0062), (q - .0006, h - .0044 - (.0128 - q) * .3), (.0066, h - .0050)], H('cloth', col, scale=.14, weave=1.4, fade=.12, gloss=.22, grime=.25), seg=22); p.lathe(0, 0, (-h / 2 if lie else 0) + .0002, [(.0030, h), (.0030, 0)], 'H|plastic|1A120C|gloss=0.1', seg=10)
YEL = ('E8C93F', 'DDB52F', 'F0D868', 'C99A2A', 'E3BE58', 'B98A34', 'D9B23C')
@hprop('repair_kit', size=1024, kk=.9, print_scale=1.4)
def _(p):
    """the mascot's sewing tin, open: seven yellows, the seventh nearly used up"""
    B = H('paint', '4E3B33', under='A8A39A', chip=.7, gloss=.55, rust=.3); T = H('metal', 'A9A69C', gloss=.5, tarnish=.7); w, d, h = .230, .150, .040; O = rrect(w, d, .014, 5); I = rrect(w - .003, d - .003, .0125, 5); n = len(O)
    def wall(z0, z1, L, mat, fl=False): vs = [(u, v, z0) for u, v in L] + [(u, v, z1) for u, v in L]; f = [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)]; p.add(vs, [q[::-1] for q in f] if fl else f, mat)
    wall(.002, h, O, B); wall(.002, h, I, T, True); plate(p, 0, 0, 0, [rrect(w, d, .014, 5)], .003, B, bev=.0009); p.tube([(u, v, h) for u, v in rrect(w - .0015, d - .0015, .0132, 5)], .0012, T, seg=6, closed=True); p.box(.0, .012, .003, w - .004, .0016, h - .012, T, r=0)
    for i, c in enumerate(YEL): spool(p, -.094 + i * .0305 + (.004 if i == 6 else 0), .044, .003, c, (.95, .82, 1., .62, .9, .74, .07)[i], rz=(0, 3, -2, 1, -3, 2, 16)[i])
    loose_string(p, [(.092, .030, .012), (.080, .008, .036), (.060, -.012, .020), (.030, -.030, .012), (.045, -.050, .010), (.075, -.046, .010)], .0004, YEL[6])
    # fur patches, needles in felt, thimble, snips
    for x, y, a, c, s in ((-.078, -.034, 14, 'C9A23A', 1.), (-.066, -.040, -22, 'D8B54A', .8)): \
        [None for _ in (0,)]; ctx = p.at(x, y, .004 + (.006 if s < 1 else 0), rz=a); ctx.__enter__(); p.grid(lambda u, v: (.062 * s * (u - .5) + .003 * sin(v * 7), .050 * s * (v - .5) + .003 * sin(u * 8), .0035 + .0030 * noise(np.array([[u * .9 + s, v * .9, .2]]), 9)[0] + .003 * u * v), 16, 14, H('foam', c, cell=.35, grime=.3)); p.grid(lambda u, v: (.062 * s * (u - .5) + .003 * sin(v * 7), .050 * s * (v - .5) + .003 * sin(u * 8), .0004), 8, 8, H('cloth', 'A98C4A'), flip=True); ctx.__exit__()
    p.box(-.002, -.032, .003, .046, .060, .0050, H('cloth', '7C2E2C', scale=.5, fade=.3), r=.0015)
    for i in range(6): L = .030 + .006 * (i % 3); p.tube([(-.018 + i * .0064, -.054, .0094), (-.018 + i * .0064 + .001 * (i - 3), -.054 + L, .0086 - .001 * (i % 2))], [.00045, .0002], H('metal', 'D0D2D3', gloss=.85, tarnish=.1), seg=5)
    p.lathe(.040, -.050, .003, [(.0088, 0), (.0092, .0010), (.0088, .0022), (.0078, .014), (.0060, .0185), (0, .0200)], H('metal', 'B4B6B7', gloss=.7), seg=18)
    with p.at(.075, -.036, .006, rz=72): S = H('metal', 'A6A8AA', gloss=.75, tarnish=.3); [plate(p, 0, 0, i * .0016, [[(x_, y_ * (1 - 2 * i)) for x_, y_ in ((-.004, .0030), (.044, .0012), (.046, 0), (-.004, -.0024))]], .0014, S, bev=.0004) for i in (0, 1)]; [p.tube(bend([(0, s * .001, .0015), (-.018, s * .004, .0015)], .004), .0020, S, seg=6) for s in (-1, 1)]; [p.torus(-.028, s * .0108, .0016, .0100, .0021, H('plastic', '2A2624', gloss=.4), seg=18, sub=6) for s in (-1, 1)]; p.cyl(0, 0, .0030, .0026, .0014, S, seg=10, bev=.0003)
    with p.part('lid', (0, d / 2, h)):
        with p.at(0, d / 2 + .001, h + .002, rx=106):
            L = rrect(w + .004, d + .004, .016, 5); C_ = [(u, v - d / 2 - .002) for u, v in L]; plate(p, 0, 0, -.0016, [C_], .0016, B, bev=.0006); wl = [(u, v - d / 2 - .002) for u, v in L]; wall(0, .012, wl, B, False); wall(0, .012, [(u * .985, (v + d / 2) * .985 - d / 2) for u, v in wl], T, True); label(p, lambda u, v: (.180 * (.5 - u), -d / 2 - .002 - .062 * (v - .5) * 1, .0004), 4, 2, 'w2l_yellows', gloss=.2, wear=.3); p.add([(u * .985, (v + d / 2) * .985 - d / 2, .0002) for u, v in wl], [list(range(n))], T)
    [p.cyl(q, d / 2 + .001, h - .002, .0022, .022, T, seg=8, axis='x', bev=.0004) for q in (-.075, .053)]; p.fx = [('hand', (0, -d / 2, h), .05, .8), ('chip', (w / 2, -d / 2, h), .03, 1), ('scuff', 0, .008, .8), ('dust', .18)]
def key_flat(p, L, cuts, mat, bow='oval'):
    """flat key along +x, bow at the origin"""
    r = p.rnd; top = [(.012 + (L - .016) * i / cuts, .0030 - .0016 * r.random() * (1 if i % 2 else .3)) for i in range(cuts + 1)]; o = [(.0115 * cos(a) - .002, .0105 * sin(a)) for a in np.linspace(rad(20), rad(340), 16)] if bow == 'oval' else [(.0100, .0095), (.004, .0115), (-.010, .0115), (-.0135, .008), (-.0135, -.008), (-.010, -.0115), (.004, -.0115), (.0100, -.0095)]
    plate(p, 0, 0, 0, [o + [(.012, -.0030), (L - .003, -.0030), (L, 0)] + top[::-1], circ(.0036, 10, -.0075)], .0021, mat, bev=.0004); p.box(.012 + (L - .016) * .5, -.0012, .0018, L - .022, .0010, .0005, H('metal', '6E6A60', gloss=.4), r=0)
@hprop('car_key', size=512, kk=.6, print_scale=1.5)
def _(p):
    """hire-car keys with the paper tag: SAYER"""
    S = H('metal', 'A8AAAC', gloss=.7, tarnish=.35)
    with p.at(.012, -.010, .0006, rz=-34): key_flat(p, .050, 11, S)
    with p.at(.014, .004, .0032, rz=-8, ry=2): plate(p, -.004, 0, 0, [[(.0125, .0085), (.009, .012), (-.012, .012), (-.016, .008), (-.016, -.008), (-.012, -.012), (.009, -.012), (.0125, -.0085)], circ(.0030, 10, -.0120)], .0078, H('plastic', '1D1E20', gloss=.35, scuff=.8), bev=.0022, seg=3); plate(p, .009, 0, .0028, [[(0, -.0038), (.038, -.0038), (.042, 0), (.038, .0038), (0, .0038)]], .0022, S, bev=.0004); p.box(.028, 0, .0046, .030, .0012, .0006, H('metal', '6E6A60'), r=0)
    p.tube([(.0135 * cos(a) - .010, .0135 * sin(a) - .002, .0050 + .0016 * sin(a * 2)) for a in np.linspace(0, 4 * pi, 44, endpoint=False)], .0008, S, seg=6)
    with p.at(-.024, .006, .0012, rz=196):
        O = [(0, .010), (.006, .016), (.052, .016), (.052, -.016), (.006, -.016), (0, -.010)]; plate(p, 0, 0, 0, [O, circ(.0022, 10, .006)], .0009, H('card', 'DCCDA6', flute=0), bev=.0002)
        with p.at(.031, 0, .00105, rz=180): label(p, lambda u, v: (.039 * (u - .5), .0245 * (v - .5), .0001), 2, 2, 'w2l_sayer', gloss=.15, wear=.2)
    loose_string(p, [(-.0295, .0045, .0024), (-.026, .010, .0040), (-.020, .008, .0060), (-.0215, .0, .0052), (-.0295, .0040, .0016)], .0006); p.fx = [('hand', (.02, 0, .008), .016, .8), ('stain', (-.06, 0, 0), .02, '9A8258', .4)]
@hprop('cap_boy', size=512, kk=1.1)
def _(p):
    """a child's cap, sat down in by its owner for a whole summer"""
    R, N = .082, 36; top = .085
    def dome(k):
        def f(u, v):
            a = 2 * pi * u; t = v * pi / 2; r = (R + k) * cos(t) ** .72 * (1 + .006 * cos(6 * a)); return (r * .94 * cos(a), r * 1.06 * sin(a) + .010, .0060 + (top + k) * sin(t) ** .92 * (1 - .10 * (cos(a - 1.1) ** 2) * sin(2 * t)) - .006 * max(0, cos(a + pi / 2)) * sin(2 * t))
        return f
    for q in range(6): p.grid(lambda u, v, q=q: dome(0)((q + u) / 6 - .25, v * .985), 6, 10, H('cloth', '2E4A6B' if q % 6 not in (0, 5) else 'D9CFB4', scale=.7, fade=.7, grime=.7))
    p.grid(lambda u, v: dome(-.0022)(u, v * .985), 30, 8, H('cloth', '26303C', scale=.7), flip=True); p.lathe(0, .010, top + .0052, [(.0075, -.002), (.0070, .0015), (.004, .0038), (0, .0044)], H('cloth', '9E2F2A', scale=.5), seg=14)
    for a in range(0, 360, 60): f = dome(.0006); p.tube([f(a / 360 - .25, v / 10 * .97) for v in range(0, 11)], .0010, H('cloth', '22384F', scale=.4, fade=.6), seg=5)
    brim = lambda dz: (lambda u, v: ((R + .0) * .94 * cos(rad(200 + 140 * u)) * (1 + .10 * v), .010 + R * 1.06 * sin(rad(200 + 140 * u)) - .062 * v * sin(pi * u) ** .55, .0075 + dz - .020 * v * v * (abs(2 * u - 1)) ** 1.6 + .008 * v * (1 - (2 * u - 1) ** 2)))
    RD = H('cloth', '9E2F2A', scale=.7, fade=.7, grime=.8); p.grid(brim(.0032), 22, 8, RD, flip=True); p.grid(brim(0), 22, 8, H('cloth', '4C5A4A', scale=.7), flip=False); f0, f1 = brim(.0032), brim(0); p.tube([tuple((Vector(f0(i / 22, 1)) + Vector(f1(i / 22, 1))) / 2) for i in range(23)], .0021, RD, seg=6)
    for i in range(1, 5): g = brim(.0035); p.tube([g(j / 22, i / 5.2) for j in range(1, 22)], .0004, H('cloth', '7A221F', scale=.3), seg=4)
    p.fx = [('hand', (0, -.13, .01), .05, .9), ('stain', (0, -.07, .03), .05, '6E5638', .8), ('dust', .4)]
@hprop('daffodil_dry', size=512, kk=.8)
def _(p):
    """one daffodil, pressed flat by years; still yellow at the heart"""
    P_ = H('paper', 'B89A4C', gloss=.12, grime=.2); st = cr([(-.115, .012, .0030), (-.06, .004, .0030), (.0, -.002, .0032), (.045, .0, .0040), (.066, .002, .0075)], 6); p.tube(st, [.0021 + .0004 * sin(i * 1.3) for i in range(len(st))], H('leather', '7A7038', gloss=.2), seg=7)
    for s in (1, -1): p.grid(lambda u, v: (-.10 + .15 * u, .010 + .026 * u * (1 - .25 * u) + .0050 * (2 * v - 1) * sin(pi * min(1, u * .97 + .03)) ** .6, .0016 + .0016 * sin(5 * u) ** 2 + .0010 * (2 * v - 1) ** 2 + .0002 * s), 16, 2, H('paper', '8E8448', gloss=.1), flip=s < 0)
    c = Vector((.074, .003, .0085))
    for i in range(6):
        a = rad(60 * i + 14); L = .036 + .003 * sin(i * 2.4); cu = .5 + .4 * sin(i * 1.9)
        for s in (1, -1): p.grid(lambda u, v: tuple(c + Vector((cos(a), sin(a), 0)) * (.004 + L * u) * (1 - .12 * cu * u) + Vector((-sin(a), cos(a), 0)) * (.0125 * sin(pi * min(1, .08 + u * .92)) ** .7 * (2 * v - 1)) * (1 - .3 * cu * u) + Vector((0, 0, max(-.0078, .003 * sin(u * 3 + i) + .012 * cu * u * u - .006 * u + .0030 * (2 * v - 1) ** 2 * (1 if i % 2 else -1) + .00015 * s + (.001 if i % 2 else 0))))), 9, 4, P_, flip=s < 0)
    fr = lambda a, i: 1 + (.10 * sin(a * 9) if i >= 4 else .02 * sin(a * 6))
    with p.at(*c, rx=-14, ry=16): p.lathe(0, 0, 0, [(.0040, 0), (.0072, .004), (.0086, .011), (.0100, .018), (.0132, .0225)], H('paper', 'C08A2C', gloss=.12), seg=24, fn=fr); p.lathe(0, 0, .0003, [(.0128, .0225), (.0096, .018), (.0082, .011), (.0068, .004), (0, .0010)], H('paper', 'A8701E', gloss=.1), seg=24, fn=lambda a, i: fr(a, 4 - i)); [p.tube([(0, 0, .001), (.0016 * cos(k), .0016 * sin(k), .012 + .001 * (k % 2))], [.0004, .0009], H('foam', 'C9A03A'), seg=5) for k in range(1, 6)]
    p.fx = [('stain', (.03, 0, 0), .04, '8A6A3A', .5), ('stain', (.10, .02, .01), .02, '7A5428', .7)]
# ------------------------------------------------------------------ paper. Loose sheets lie on their back, readable from the front; wall sheets hang
PAP = 'mat_w2_papers'
def sheet(p, w, h, front, back='w2_paperback', z=lambda x, y: 0, nx=12, ny=12, crop=(0, 0, 1, 1), t=.00025, bcrop=(0, 0, 1, 1)):
    for s, reg, c in ((1, front, crop), (-1, back, bcrop)):
        u0, v0, u1, v1 = PRN[reg][:4]; a, b, d, e = c; vs, uv = [], []
        for j in range(ny + 1):
            for i in range(nx + 1): u, v = i / nx, j / ny; x, y = w * (u - .5), h * (v - .5); vs.append((x, y, z(x, y) + t * s / 2)); q = u if s > 0 else 1 - u; q = a + (d - a) * q; r = b + (e - b) * v; uv.append((u0 + (u1 - u0) * q, v0 + (v1 - v0) * r))
        fs = [[j * (nx + 1) + i, j * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i] for j in range(ny) for i in range(nx)]; fs = [t for a_, b_, c_, d_ in fs for t in ((a_, b_, c_), (a_, c_, d_))]; p.add(vs, [list(f) if s > 0 else list(f[::-1]) for f in fs], PAP, uv=uv)
def folded(w, h, vx=(), hy=(), a=.006, curl=.004, seed=0):
    """height of a sheet that was folded and opened again: ridges and valleys that do not lie down any more, one corner up"""
    r = random.Random(seed); X = [-w / 2] + [w * (q - .5) for q in vx] + [w / 2]; Y = [-h / 2] + [h * (.5 - q) for q in sorted(hy, reverse=True)] + [h / 2]; hx_ = [a * (.25 + r.random()) * (k % 2) for k in range(len(X))]; hy_ = [a * (.25 + r.random()) * ((k + 1) % 2) for k in range(len(Y))]
    f = lambda q, K, H_: next((H_[k] + (H_[k + 1] - H_[k]) * (q - K[k]) / (K[k + 1] - K[k]) for k in range(len(K) - 1) if q <= K[k + 1] + 1e-9), H_[-1])
    c0 = r.choice((-1, 1))
    return lambda x, y: .0004 + f(x, X, hx_) + (f(y, Y, hy_) if hy else 0) + curl * max(0, c0 * x / w * 1.2 - y / h * .9 - .35) ** 1.5 * 6 + curl * .4 * max(0, -c0 * x / w + y / h - .5) * 4
def paperprop(name, w, h, front, back='w2_paperback', vx=(), hy=(), a=.005, curl=.004, n=12):
    @prop(name, ao_dist=.03)
    def _(p):
        sheet(p, w, h, front, back, folded(w, h, vx, hy, a, curl, len(name)), n + 4 * len(vx), n + 4 * len(hy)); p.extra['paper'] = front
paperprop('walt_map', .300, .206, 'w2_map_front', 'w2_map_back', (.25, .5, .75), (.5,), .007)
paperprop('note_stock', .150, .206, 'w2_note_stock', curl=.007); paperprop('note_rules', .150, .206, 'w2_note_rules', hy=(.33, .66)); paperprop('note_contestants', .150, .206, 'w2_note_contest', hy=(.5,)); paperprop('note_rowa', .150, .152, 'w2_note_rowa', hy=(.5,)); paperprop('note_lens', .150, .123, 'w2_note_lens', vx=(.5,)); paperprop('note_staff97', .150, .206, 'w2_note_staff', hy=(.33, .66)); paperprop('note_regret', .150, .1875, 'w2_note_regret', hy=(.33, .66)); paperprop('note_dale', .130, .1625, 'w2_note_dale', curl=.010); paperprop('note_reel', .120, .084, 'w2_note_reel', vx=(.52,)); paperprop('note_phonebill', .150, .206, 'w2_phonebill', hy=(.33, .66)); paperprop('parking_ticket', .054, .0845, 'w2_ticket', hy=(.47,), a=.004)
def openbook(p, w, h, left, right, t=.012, cover='2F3A33', nx=18, tabs=False):
    """book lying open: two blocks of pages that fall away from the gutter"""
    prof = lambda x: t * (1 - math.exp(-abs(x) / .010)) * (1 - .30 * (abs(x) / w) ** 2.2) + .0032
    for s, (reg, crop) in ((-1, left), (1, right)):
        z = lambda q, y, s=s: prof(q) if False else 0
        vs, uv = [], []; u0, v0, u1, v1 = PRN[reg][:4]; a, b, d, e = crop
        for j in range(7):
            for i in range(nx + 1): u = i / nx; x = w * u ** 1.7 if s > 0 else -w * (1 - u) ** 1.7; vs.append((x, h * (j / 6 - .5), prof(x) + .0012 * sin(j * 1.1) * (abs(x) / w) ** 3)); q = abs(x) / w; q = q if s > 0 else 1 - q; uv.append((u0 + (u1 - u0) * (a + (d - a) * q), v0 + (v1 - v0) * (b + (e - b) * j / 6)))
        p.add(vs, [[j * (nx + 1) + i, j * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i] for j in range(6) for i in range(nx)], PAP, uv=uv)
        E = H('paper', 'D8CCB0', gloss=.08); n = 14; X = [s * w * (i / n) ** 1.7 for i in range(n + 1)]
        for yy, fl in ((-h / 2, s < 0), (h / 2, s > 0)): p.add([(x, yy, .0030) for x in X] + [(x, yy, prof(x) + (.0012 * sin(0 if yy < 0 else 6.6)) * (abs(x) / w) ** 3) for x in X], [([i, i + 1, n + 2 + i, n + 1 + i] if not fl else [n + 1 + i, n + 2 + i, i + 1, i]) for i in range(n)], E)
        p.add([(s * w, -h / 2, .0030), (s * w, h / 2, .0030)] + [(s * w, h * (j / 6 - .5), prof(w) + .0012 * sin(j * 1.1)) for j in range(6, -1, -1)], [list(range(9)) if s > 0 else list(range(9))[::-1]], E)
    C_ = H('leather', cover, gloss=.35); [p.box(s * (w / 2 + .0035), 0, 0, w + .001, h + .010, .0028, C_, r=.0011) for s in (-1, 1)]; p.box(0, 0, 0, .012, h + .010, .0024, C_, r=.001)
@hprop('appointment_book', size=512, kk=1., ao_dist=.03)
def _(p):
    openbook(p, .160, .220, ('w2_book', (0, 0, .5, 1)), ('w2_book', (.5, 0, 1, 1)), cover='6E2F3A'); p.tube(cr([(.002, .111, .010), (.004, .06, .0065), (.003, -.02, .0060), (.006, -.09, .0065), (.008, -.116, .004), (.018, -.140, .0012), (.012, -.158, .0010)], 5), .0022, H('cloth', '8E2A2E', scale=.4), seg=5, sx=.35, up=(1, 0, 0)); p.fx = [('hand', (.16, -.08, 0), .03, .7)]
@hprop('security_logbook', size=512, kk=1., ao_dist=.03)
def _(p): openbook(p, .150, .206, ('w2_paperback', (0, 0, 1, 1)), ('w2_logbook', (0, 0, 1, 1)), t=.016, cover='23272B'); p.fx = [('hand', (.15, -.09, 0), .03, .8), ('stain', (-.15, .09, 0), .03, '6A5438', .5)]
@hprop('clipboard_consign', size=512, kk=1., ao_dist=.04)
def _(p):
    """consignment note on its board: complete set only"""
    plate(p, 0, 0, 0, [rrect(.232, .320, .012, 4), circ(.0045, 12, 0, .150)], .0034, H('card', '6A4A30', gloss=.35, flute=0), bev=.0009); S = H('metal', 'A9ABAC', gloss=.65, tarnish=.4)
    with p.at(0, -.012, .0040): sheet(p, .205, .2665, 'w2_consign', z=lambda x, y: .0003 + .010 * max(0, x / .205 * .9 - y / .2665 - .55) ** 1.4 * 3, nx=12, ny=14); sheet(p, .205, .2665, 'w2_paperback', z=lambda x, y: -.0004 + .004 * max(0, x / .205 * .9 - y / .2665 - .6) ** 1.4 * 3, nx=6, ny=6)
    p.box(0, .134, .0034, .112, .034, .0022, S, r=.0009); p.prism(0, .1245, .0046, [(-.056, 0), (.056, 0), (.056, .0016), (.030, .0075), (.018, .0085), (-.018, .0085), (-.030, .0075), (-.056, .0016)], .012, S, r=.0006, seg=1); p.lathe(-.030, .137, .0092, [(0, 0), (.0040, 0), (.0040, .060), (0, .060)], S, seg=14, axis='x')
    with p.at(0, .142, .0095, rx=28): p.box(0, .010, 0, .050, .026, .0014, S, r=.0005)
    [p.lathe(s * .038, .140, .0056, [(.0036, 0), (.0030, .0012), (0, .0016)], S, seg=12) for s in (-1, 1)]; loose_string(p, [(0, .150, .004), (.03, .158, .006), (.09, .150, .005), (.122, .10, .0012), (.126, .02, .0010), (.121, -.03, .0010)], .0008); p.fx = [('hand', (.10, -.15, 0), .04, .8), ('hand', (0, .15, .01), .03, .8), ('chip', (-.115, -.158, 0), .02, 1)]
def tapes(p, w, h, col='D8CBA0', where=((-1, 1), (1, 1), (-1, -1), (1, -1))):
    r = p.rnd
    for sx, sz in where:
        a = 45 * sx * sz * -1 + r.uniform(-9, 9)
        with p.at(sx * (w / 2 - .004), -.0012, h / 2 + sz * (h / 2 - .004), ry=a): p.grid(lambda u, v: (.044 * (u - .5), -.0005 - .0006 * (u > .93) - .0004 * sin(6 * u), .019 * (v - .5) + .0012 * ((int(v * 9.9) % 2) if u in (0, 1) else 0)), 6, 5, H('paper', col, gloss=.35))
def wallpaper(name, w, h, front, size=256, col='D8CBA0', sag=.004, hy=(), where=((-1, 1), (1, 1), (-1, -1), (1, -1))):
    @hprop(name, size=size, kk=1., wall=True, ao_dist=.03)
    def _(p):
        z = folded(w, h, (), hy, .004, .0, len(name))
        with p.at(0, 0, h / 2, rx=90): sheet(p, w, h, front, z=lambda x, y: .0006 + z(x, y) * (1 if hy else 0) + sag * (1 - (2 * x / w) ** 2) * (1 - (2 * y / h) ** 2) + (.010 * max(0, x / w - y / h - .62) ** 1.3 * 4 if len(where) < 4 else 0), nx=10, ny=10)
        tapes(p, w, h, col, where)
wallpaper('sign_dock_note', .260, .130, 'w2_dock'); wallpaper('sign_sensor', .280, .200, 'w2_sensor'); wallpaper('sign_firestair', .210, .289, 'w2_firestair', where=((-1, 1), (1, 1), (-1, -1))); wallpaper('sign_noforce', .200, .1286, 'w2_noforce', where=((-1, 1), (1, 1))); wallpaper('sign_starter', .220, .220, 'w2_starter', col='B9A67E'); wallpaper('rota_paper', .297, .216, 'w2_rota', where=((-1, 1), (1, 1), (1, -1)))
@hprop('sign_winding', size=512, kk=1.4, wall=True, print_scale=1.5)
def _(p):
    """enamelled plate beside the shutter crank"""
    w, h = .300, .197; E = H('paint', 'D8C27E', under='6A4A38', chip=.7, gloss=.7, rust=.9); plate(p, 0, -.0014, h / 2, [rrect(w, h, .010, 4)] + [circ(.0030, 10, sx * (w / 2 - .012), sz * (h / 2 - .012)) for sx in (-1, 1) for sz in (-1, 1)], .0026, E, bev=.0009, axis='y', seg=2)
    label(p, lambda u, v: ((w - .030) * (u - .5), -.0029, .012 + (h - .024) * v), 2, 2, 'w2l_wind', gloss=.7, wear=.75); [screw(p, sx * (w / 2 - .012), -.0028, h / 2 + sz * (h / 2 - .012), .0050, H('metal', '8A8C8E', rust=.6)) for sx in (-1, 1) for sz in (-1, 1)]
    p.fx = [('drip', (sx * (w / 2 - .012), -.003, h - .012), .075, .006, '6A3A1C', .8) for sx in (-1, 1)] + [('chip', (w / 2, 0, h), .05, 1), ('hand', (-.10, 0, .05), .05, .4), ('dust', .2)]
