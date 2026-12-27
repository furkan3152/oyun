"""Danny's room at its own origin: the origin is the webcam's foot (lens at 0,1.18,0 looking to layout -z = Unity +z). Room x -2.05..2.10, Unity z -.42..3.72, h 2.5."""
from lib.arch import *
Z = {}
def zone(f): Z[f.__name__] = f; return f
X0, X1, ZN, ZS, H = -2.05, 2.10, -3.72, .42, 2.5
def sheet(z, x0, x1, z0, z1, y, mat, fn, nx=22, nz=26, drop=None):
    """soft cloth from a height function"""
    xs, zs = np.linspace(x0, x1, nx + 1), np.linspace(z0, z1, nz + 1); P = A([[(x, y + fn((x - x0) / (x1 - x0), (q - z0) / (z1 - z0)), q) for x in xs] for q in zs]); dx = np.gradient(P, axis=1); dz = np.gradient(P, axis=0); N = unit(np.cross(dz, dx)); f = lambda G: np.concatenate([np.stack([G[:-1, :-1], G[1:, :-1], G[1:, 1:]], 2).reshape(-1, 3, 3), np.stack([G[:-1, :-1], G[1:, 1:], G[:-1, 1:]], 2).reshape(-1, 3, 3)]); q = f(P); z.add(q, mat, f(N), uv=q[..., [0, 2]], uv2=q[..., [0, 2]])
def pillow(z, sx, sy, sz, mat):
    def f(u, v): e = max(0, 1 - abs(2 * u - 1) ** 5) * max(0, 1 - abs(2 * v - 1) ** 5); return sy * (e ** .45) * (1 + .05 * math.sin(9 * u + 2) * math.sin(7 * v))
    sheet(z, -sx / 2, sx / 2, -sz / 2, sz / 2, 0, mat, f, 14, 12)
@zone
def bedroom(z):
    r = random.Random(6); room = sbox(X0, ZN, X1, ZS); dl, dr, dh = .84, 1.66, 2.02; wl, wr, w0, w1 = -2.42, -1.58, 1.02, 2.08   # window on the west wall (layout z)
    z.y, z.top = 0., H; rug = rrect(-.75, -2.75, 1.25, -1.05, .5, 8)
    z.partition(room, [(rug, 'mat_carpet_grey'), (rug.difference(rug.buffer(-.05)), 'mat_carpet_navy')], 'mat_carpet_taupe', '+y', 0); z.flat(room, '-y', H, 'mat_ceil_white')
    wall = 'mat_wallpaint_blue'; z.flat(sbox(X0, 0, X1, H).difference(sbox(dl, 0, dr, dh)), '+z', ZN, wall); z.flat(sbox(X0, 0, X1, H), '-z', ZS, wall); z.flat(sbox(ZN, 0, ZS, H).difference(sbox(wl, w0, wr, w1)), '+x', X0, wall); z.flat(sbox(ZN, 0, ZS, H), '-x', X1, wall)
    for a, b, c, d, y in ((X0, ZN, dl - .07, ZN + .016, 0), (dr + .07, ZN, X1, ZN + .016, 0), (X0, ZN, X0 + .016, ZS, 0), (X1 - .016, ZN, X1, ZS, 0), (X0, ZS - .016, X1, ZS, 0)): z.box(a, 0, b, c, .1, d, 'mat_wood_white', b=.006, skip='-y')
    for a, b, c, d in ((X0, ZN, X1, ZN + .05), (X0, ZN, X0 + .05, ZS), (X1 - .05, ZN, X1, ZS), (X0, ZS - .05, X1, ZS)): z.box(a, H - .06, b, c, H, d, 'mat_wood_white', b=.02, skip='+y')
    # door: painted too often; light under it
    for x in (dl - .07, dr): z.box(x, 0, ZN - .01, x + .07, dh + .07, ZN + .03, 'mat_wood_white', b=.012)
    z.box(dl, dh, ZN - .01, dr, dh + .07, ZN + .03, 'mat_wood_white', b=.012); z.box(dl, .001, ZN - .1, dr, .003, ZN, 'mat_parquet', b=0); z.flat(sbox(dl + .01, .002, dr - .01, .016), '+z', ZN - .045, 'emi_door_gap', w=.6)
    z.light('area', ((dl + dr) / 2, .012, ZN - .02), '#ffb468', 2.2, 'main', (.78, .012), (0, .05, 1), fixture=False)
    with z.obj('bedroom_door', (dl, 0, ZN - .02)):   # hinge left edge, leaf runs along +x
        w = dr - dl; z.box(.004, .016, -.02, w - .004, dh - .004, .02, 'mat_wood_white', b=.004)
        for y0, y1 in ((.22, .9), (1.06, 1.86)):
            for a, b in ((.1, w / 2 - .04), (w / 2 + .04, w - .1)): z.extrude(sbox(a, y0, b, y1).difference(sbox(a + .025, y0 + .025, b - .025, y1 - .025)), .02, .028, 'mat_wood_white', bevel=.005); z.extrude(sbox(a + .05, y0 + .05, b - .05, y1 - .05), .02, .027, 'mat_wood_white', bevel=.006)
        with z.at(T(w - .07, 1.0, .02)): z.lathe([(.028, 0), (.028, .006), (.012, .012), (.012, .035), (.028, .045), (.03, .06), (.02, .072), (.001, .075)], 'mat_brass', 20) if False else None
        with z.at(T(w - .07, 1.0, .02), RX(90)): z.lathe([(.028, 0), (.028, .006), (.012, .012), (.012, .035), (.028, .045), (.03, .06), (.02, .072), (.001, .075)], 'mat_brass', 20)
        with z.at(T(w / 2 - .02, 1.52, .021), RZ(-3)):   # his sign
            z.extrude(rrect(-.17, -.09, .17, .09, .015), 0, .004, 'mat_paper'); t, tw = font.text('RECORDING', .031, .2); z.flat(affinity.translate(t, 0, .015), '+z', .0045, 'mat_plastic_red', w=1.4); t, tw = font.text('please knock', .022, .16); z.flat(affinity.translate(t, 0, -.05), '+z', .0045, 'mat_plastic_black', w=1.4)
    # how tall he was, on the casing of the door. The last line is new: same height, another pen
    for h_, n_, m_ in ((1.02, '6', 'mat_plastic_charcoal'), (1.15, '8', 'mat_plastic_charcoal'), (1.29, '10', 'mat_plastic_charcoal'), (1.46, '12', 'mat_plastic_charcoal'), (1.63, '14', 'mat_plastic_charcoal'), (1.765, '16', 'mat_plastic_charcoal'), (1.80, '18', 'mat_plastic_charcoal'), (1.803, '29', 'mat_plastic_red')):
        old = n_ != '29'; z.flat(sbox(dl - (.062 if old else .034), h_ - .0012, dl - (.036 if old else .010), h_ + .0012), '+z', ZN + .0304, m_, w=1.5); t, tw = font.text(n_, .017, .15); z.flat(affinity.translate(t, dl - (.049 if old else .022), h_ + .004), '+z', ZN + .0304, m_, w=2.)
    # what he took down himself, and what the wall still knows: the blue of a boy of twelve, and the tape
    with z.at(T(X1, 0, -3.30), RY(-90)):
        z.flat(sbox(-.21, 1.18, .21, 1.78), '+z', .0012, 'mat_enamel_slate'); [z.flat(affinity.rotate(sbox(a - .022, b - .009, a + .022, b + .009), q), '+z', .002, 'mat_paper_yellow', w=.6) for a, b, q in ((-.21, 1.78, 44), (.21, 1.78, -40), (.205, 1.19, 48))]
    # window, night, curtains
    z.flat(sbox(wl, w0, wr, w1), '+x', X0 - .09, 'emi_sky')
    for a, b, c, d in ((wl, w0, wr, w0 + .001), ): pass
    z.box(X0 - .09, w0 - .02, wl, X0 + .06, w0 + .005, wr, 'mat_wood_white', b=.008); z.box(X0 - .09, w1 - .005, wl, X0, w1 + .02, wr, 'mat_wood_white', b=.004); z.box(X0 - .09, w0, wl - .02, X0, w1, wl + .005, 'mat_wood_white', b=.004); z.box(X0 - .09, w0, wr - .005, X0, w1, wr + .02, 'mat_wood_white', b=.004)
    for a, b, y0, y1 in ((wl - .07, wl, w0 - .07, w1 + .07), (wr, wr + .07, w0 - .07, w1 + .07), (wl, wr, w1, w1 + .07), (wl, wr, w0 - .09, w0 - .02)): z.box(X0, y0, a, X0 + .022, y1, b, 'mat_wood_white', b=.006)
    m = (wl + wr) / 2; z.box(X0 - .07, w0, m - .018, X0 - .035, w1, m + .018, 'mat_wood_white', b=.006); z.box(X0 - .07, (w0 + w1) / 2 - .015, wl, X0 - .035, (w0 + w1) / 2 + .015, wr, 'mat_wood_white', b=.006)
    with z.at(T(X0 + .085, 0, m), RY(90)):
        z.tube([(-.72, 2.2, 0), (.72, 2.2, 0)], .011, 'mat_brass', 10); [z.sphere(s * .74, 2.2, 0, .024, 'mat_brass', 14, 8) for s in (-1, 1)]; z.curtain(-.70, -.36, .72, 2.19, 'mat_cloth_grey', 4, .03, two=True); z.curtain(.38, .70, .72, 2.19, 'mat_cloth_grey', 4, .03, two=True)
    z.light('area', (X0 - .02, 1.55, m), '#b4bac2', 5.5, 'emer', (.8, 1.0), (1, -.5, .12), spread=140, fixture=True)
    # string lights along the door wall: he put them up for the picture
    pts = []
    for i in range(61): k = i / 60; pts.append((X0 + .1 + (dl - .15 - X0 - .1) * k, 2.2 - .13 * math.sin(k * math.pi * 3) ** 2, ZN + .03))
    z.tube(pts, .003, 'mat_plastic_black', 5, w=.5)
    for i in range(26): p = pts[round(i * 60 / 25)]; z.sphere(p[0], p[1] - .016, p[2] + .004, .011, 'emi_bulb', 10, 7, w=.3)
    for i in range(3): z.light('area', (X0 + .55 + i * .85, 2.1, ZN + .07), '#ffb45e', 5.5, 'main', (.8, .05), (0, -.35, 1), fixture=i == 1)
    # posters (own designs) + corkboard
    with z.at(T(-.42, 0, ZN)): z.poster(0, 1.12, .54, .8, 7, 'mat_plastic_black', .015, border=.012); 
    with z.at(T(.28, 0, ZN), RZ(-1.2)): z.poster(0, 1.3, .42, .6, 3, 'mat_plastic_white', .006, border=.004)
    with z.at(T(-1.42, 0, ZN)):
        z.extrude(rrect(-.36, 1.32, .36, 1.84, .01), 0, .02, 'mat_osb', 'mat_wood_oak', bevel=.004)
        for i in range(9): a, b = -.27 + (i % 3) * .27 + r.uniform(-.03, .03), 1.42 + (i // 3) * .15 + r.uniform(-.015, .015); z.extrude(affinity.rotate(rrect(a - .055, b - .045, a + .055, b + .045, .002), r.uniform(-9, 9)), .02, .022, r.choice(('mat_paper', 'mat_paper', 'mat_paper_yellow', 'mat_plastic_mint'))); z.extrude(circle(a, b + .035, .006, 8), .022, .03, 'mat_plastic_red')
    # subscriber count that he moved by hand
    with z.at(T(X1, 0, -.35), RY(-90)): z.poster(0, 1.25, .5, .7, 5, 'mat_plastic_black', .015, border=.012)
    # bed, made by somebody else this morning
    bx, bz = -1.45, -2.62
    for x in (-.5, .46): z.box(bx + x, .1, bz - 1.0, bx + x + .04, .3, bz + 1.0, 'mat_wood_walnut', b=.008)
    z.box(bx - .5, .1, bz + .98, bx + .5, .42, bz + 1.02, 'mat_wood_walnut', b=.012); z.extrude_x if False else None
    with z.at(T(bx, 0, bz - 1.05)): z.extrude(unary_union([sbox(-.53, .05, .53, .85), ellipse(0, .85, .53, .14, 40)]), -.02, .02, 'mat_wood_walnut', bevel=.01, back=True)
    for x in (-.5, .46):
        for q in (-1.0, .96): z.box(bx + x, 0, bz + q, bx + x + .05, .12, bz + q + .05, 'mat_wood_walnut', b=.006)
    z.box(bx - .47, .24, bz - .99, bx + .47, .46, bz + .97, 'mat_cloth_white', b=.05, seg=3)
    with z.at(T(bx, .455, bz - .74), RX(9), RY(3)): pillow(z, .66, .15, .42, 'mat_cloth_cream')
    wr_ = lambda u, v: .035 * min(1, 9 * v) * min(1, 7 * (1 - v) + .3) + .009 * math.sin(11 * u + 5 * v) * math.sin(8 * v + 1) - .33 * max(0, (u - .93) / .07) ** 1.6 - .30 * max(0, (.05 - u) / .05) ** 1.6
    sheet(z, bx - .525, bx + .535, bz - .48, bz + 1.0, .47, 'mat_cloth_grey', wr_, 40, 30); z.box(bx - .49, .475, bz - .56, bx + .49, .52, bz - .4, 'mat_cloth_plaid', b=.02, seg=2)
    with z.at(T(bx - .2, .52, bz + .62), RY(28)): pillow(z, .5, .05, .42, 'mat_cloth_red')   # hoodie, folded by Mom
    # night stand + lamp
    nx, nz = -.68, -3.46; z.box(nx - .2, .06, nz - .2, nx + .2, .48, nz + .2, 'mat_wood_walnut', b=.012); z.box(nx - .22, .48, nz - .22, nx + .22, .505, nz + .22, 'mat_wood_walnut', b=.008); z.box(nx - .17, .28, nz + .2, nx + .17, .45, nz + .212, 'mat_wood_walnut', b=.005); z.sphere(nx, .365, nz + .222, .013, 'mat_brass', 12, 8); [z.box(nx + a - .015, 0, nz + b - .015, nx + a + .015, .06, nz + b + .015, 'mat_wood_walnut', b=.003) for a in (-.17, .17) for b in (-.17, .17)]
    with z.at(T(nx, .505, nz - .02)): z.lathe([(.001, 0), (.06, 0), (.065, .012), (.03, .03), (.045, .08), (.055, .12), (.03, .17), (.01, .19), (.01, .24), (.001, .24)][::-1], 'mat_brass', 24); z.lathe([(.12, .2), (.085, .37), (.083, .37), (.118, .2)], 'mat_cloth_cream', 28); z.sphere(0, .27, 0, .028, 'emi_bulb', 12, 8, w=.3)
    z.light('point', (nx, .79, nz - .02), '#ffb060', 11, 'main', (.04,), fixture=True); z.light('area', (nx, .915, nz - .02), '#ffb060', 3.5, 'main', (.13, .13), (0, 1, 0)); z.light('area', (nx, .67, nz - .02), '#ffb060', 3.5, 'main', (.18, .18), (0, -1, 0))
    with z.at(T(nx + .13, .505, nz + .08), RY(20)): z.box(-.055, 0, -.04, .055, .07, .04, 'mat_plastic_black', b=.012); t, tw = font.text('6:12', .032, .2); z.flat(affinity.translate(t, 0, .02), '+z', .041, 'emi_sign_teal', w=1.5)
    # desk against the monitor wall
    z.box(-.95, .712, -.57, .95, .748, .25, 'mat_wood_oak', b=.008, seg=2)
    for x in (-.9, .9):
        for q in (-.5, .2): z.box(x - .02, 0, q - .02, x + .02, .712, q + .02, 'mat_metalpaint_black', b=.004)
        z.box(x - .015, .66, -.5, x + .015, .7, .2, 'mat_metalpaint_black', b=.004)
    z.box(-.9, .64, .2, .9, .7, .215, 'mat_metalpaint_black', b=.004)
    # monitor (lens above its top edge, so it is behind the camera), keyboard, mouse, mug
    z.box(-.31, .80, .015, .31, 1.16, .045, 'mat_plastic_black', b=.012, seg=2); z.flat(rrect(-.297, .815, .297, 1.147, .004), '-z', .0148, 'emi_led_blue', w=.4) if False else z.flat(rrect(-.297, .815, .297, 1.147, .004), '-z', .0148, 'emi_monitor', w=.4)
    z.box(-.03, .76, .05, .03, 1.0, .075, 'mat_plastic_black', b=.008); z.box(-.13, .748, -.02, .13, .76, .15, 'mat_plastic_black', b=.005); z.light('area', (0, .98, -.005), '#c6ced8', 7, 'main', (.58, .32), (0, .06, -1), spread=150, fixture=True)
    z.box(-.22, .748, -.37, .22, .766, -.23, 'mat_plastic_charcoal', b=.006); 
    for i in range(4):
        for j in range(13): z.box(-.206 + j * .0318, .766, -.355 + i * .031, -.206 + j * .0318 + .027, .773, -.355 + i * .031 + .026, 'mat_plastic_charcoal' if (i + j) % 11 else 'mat_plastic_grey', b=.003, skip='-y', w=.4)
    with z.at(T(.31, .748, -.3)): z.sphere(0, 0, 0, .034, 'mat_plastic_black', 18, 10, sy=.75) if False else z.box(-.03, 0, -.05, .03, .034, .05, 'mat_plastic_black', b=.016, seg=3)
    with z.at(T(-.55, .748, -.18)): z.lathe([(.001, .006), (.034, .006), (.036, .088), (.04, .09), (.041, .085), (.041, .004), (.038, 0), (.001, 0)], 'mat_enamel_cream', 26); z.tube([(.039, .07, 0), (.066, .066, 0), (.07, .045, 0), (.06, .025, 0), (.039, .02, 0)], .006, 'mat_enamel_cream', 8); z.flat(circle(0, 0, .0345, 18), '+y', .07, 'mat_plastic_brown', w=.5)
    with z.at(T(-.72, .748, -.05), RY(12)):   # what comes in the mail, and he has not opened it
        for i in range(7): q = r.uniform(-7, 7); z.box(-.055 + q * .0012, i * .005, -.115 + q * .001, .055 + q * .0012, i * .005 + .0042, .115 + q * .001, 'mat_paper' if i % 3 else 'mat_paper_yellow', b=.0012)
        with z.at(T(0, .0355, 0), RX(-90), RZ(90)): z.flat(sbox(-.10, .022, -.02, .036), '+z', .0004, 'mat_plastic_red', w=1.5); t, tw = font.text('FINAL NOTICE', .011, .2); z.flat(affinity.translate(t, .03, -.038), '+z', .0004, 'mat_plastic_red', w=2.); z.flat(sbox(.005, -.012, .085, .012), '+z', .0004, 'mat_plastic_grey', w=1.)
    with z.obj('bedroom_photo', (-.36, .748, -.02), 18):
        with z.at(RX(-12)): z.extrude(sbox(-.075, 0, .075, .11).difference(sbox(-.062, .013, .062, .097)), 0, .012, 'mat_wood_oak', bevel=.003, back=True); z.flat(sbox(-.062, .013, .062, .097), '+z', .003, 'mat_paper'); z.flat(sbox(-.055, .03, .055, .09), '+z', .0035, 'mat_wall_peach', w=1.5); [z.flat(unary_union([circle(px, .062, .009, 14), rrect(px - .013, .03, px + .013, .052, .006)]), '+z', .004, m_, w=1.6) for px, m_ in ((-.02, 'mat_cloth_teal'), (.018, 'mat_cloth_red'))]; t, tw = font.text('06/14', .01, .18); z.flat(affinity.translate(t, .03, .016), '+z', .0036, 'mat_plastic_red', w=2.)
    with z.obj('bedroom_postit', (.235, 1.09, .012)):
        with z.at(RY(180), RZ(4)): z.quad((-.0375, -.0375, .012), (.0375, -.0375, .008), (.0375, .0375, .001), (-.0375, .0375, .001), 'mat_paper_yellow', w=2, two=True); t, tw = font.text('EAT.', .022, .18); z.flat(affinity.translate(t, 0, .002), '+z', .0125, 'mat_plastic_navy', w=2.); t, tw = font.text('-Mom', .013, .16); z.flat(affinity.translate(t, .008, -.022), '+z', .0125, 'mat_plastic_navy', w=2.)
    # shelf: what he collected, and room for what he will (dolls land on y .871 and 1.271)
    sx0, sx1, s0, s1 = 1.70, 2.06, -2.27, -1.13
    for q in (s0, s1): z.box(sx0, 0, q - .0125, sx1, 1.9, q + .0125, 'mat_wood_oak', b=.004)
    for y in (.06, .46, .86, 1.26, 1.66, 1.9): z.box(sx0, y - .011, s0, sx1, y + .011, s1, 'mat_wood_oak', b=.004)
    z.flat(sbox(s0, 0, s1, 1.9), '-x', sx1, 'mat_wood_walnut'); sp = ['mat_cloth_navy', 'mat_cardboard', 'mat_plastic_black', 'mat_paper', 'mat_enamel_oxblood', 'mat_enamel_bottle', 'mat_enamel_stone']
    for y in (.071, .471):
        q = s1 - .03
        while q > s0 + .25: t = .018 + r.random() * .03; bh = .19 + r.random() * .1; z.box(sx0 + .04 + r.random() * .02, y, q - t, sx0 + .25, y + bh, q, r.choice(sp), b=.003); q -= t + (.07 if r.random() < .1 else .0015)
        if y < .1: z.box(sx0 + .03, y, s0 + .03, sx0 + .27, y + .2, s0 + .24, 'mat_cardboard', b=.004)
    for i in range(5): z.box(sx0 + .05, 1.671 + i * .027, s1 - .32, sx0 + .24, 1.671 + i * .027 + .025, s1 - .1, 'mat_plastic_black', b=.003)
    for i, (q, h_, c) in enumerate(((-1.62, .2, 'mat_enamel_oxblood'),)):   # one of the wind-up robots, the one that still walks
        with z.at(T(1.86, 1.671, q), RY(-90 + i * 14)): z.box(-.035, .04, -.025, .035, h_ * .62, .025, c, b=.01, seg=2); z.box(-.026, h_ * .64, -.022, .026, h_, .022, c, b=.01, seg=2); [z.box(s * .02 - .012, 0, -.02, s * .02 + .012, .045, .03, 'mat_plastic_grey', b=.004) for s in (-1, 1)]; [z.sphere(s * .012, h_ * .84, .021, .006, 'mat_plastic_white', 10, 6) for s in (-1, 1)]; [z.tube([(s * .036, h_ * .52, 0), (s * .05, h_ * .3, .012)], .007, 'mat_plastic_grey', 7) for s in (-1, 1)]
    for i in range(12): z.objs[f'bedroom_doll_{i + 1}'] = (len(z.objs) + 1, (1.84, .871 if i < 6 else 1.271, -(1.22 + i % 6 * .19)), 90.)
    with z.at(T(1.88, 1.671, -1.93), RY(-90 + 8)):   # helmet and gloves of the last job
        z.sphere(0, .012, 0, .125, 'mat_enamel_cream', 26, 12, sy=.92); z.lathe([(.001, .004), (.150, .004), (.153, .010), (.150, .016), (.001, .018)][::-1], 'mat_enamel_cream', 34); z.box(-.014, .10, -.11, .014, .134, .11, 'mat_enamel_cream', b=.008, seg=2)
    with z.at(T(1.84, 1.671, -1.755), RY(-70)): z.box(-.06, 0, -.10, .06, .022, .10, 'mat_cloth_mustard', b=.010, seg=2); z.box(-.052, .020, -.09, .066, .040, .11, 'mat_cloth_mustard', b=.010, seg=2)
    # chair (own object: it turns)
    with z.obj('bedroom_chair', (.0, 0, -.95), 0):
        z.box(-.24, .42, -.24, .24, .50, .22, 'mat_cloth_black', b=.035, seg=3); 
        with z.at(T(0, .60, -.25), RX(-8)): z.box(-.22, -.02, -.035, .22, .58, .035, 'mat_cloth_black', b=.03, seg=3); z.box(-.17, .06, .03, .17, .5, .05, 'mat_vinyl_black', b=.018, seg=2)
        z.box(-.025, .44, -.29, .025, .66, -.265, 'mat_darkmetal', b=.004); z.cyl(0, .1, 0, .025, .33, 'mat_steel', 16)
        for i in range(5):
            with z.at(RY(i * 72)): z.box(-.022, .055, 0, .022, .09, .28, 'mat_plastic_black', b=.008); z.sphere(0, .028, .27, .028, 'mat_plastic_black', 14, 8)
        for s in (-1, 1): z.box(s * .265 - .02, .62, -.14, s * .265 + .02, .645, .12, 'mat_plastic_black', b=.01, seg=2); z.box(s * .265 - .015, .46, -.03, s * .265 + .015, .62, .02, 'mat_plastic_black', b=.005)
    # the things that go in the bag
    with z.obj('bedroom_camera', (-.62, .748, -.42), -150):
        z.box(-.03, .012, -.07, .03, .085, .06, 'mat_plastic_charcoal', b=.014, seg=2); 
        with z.at(T(0, .05, .06), RX(90)): z.lathe([(.001, .035), (.02, .035), (.026, .038), (.027, .03), (.027, 0), (.001, 0)][::-1], 'mat_plastic_black', 22)
        z.box(.03, .02, -.045, .038, .078, .035, 'mat_plastic_grey', b=.003); z.box(-.012, .085, -.05, .012, .1, .03, 'mat_plastic_black', b=.005)
    with z.obj('bedroom_powerbank', (.58, .748, -.45), 20): z.box(-.035, 0, -.07, .035, .022, .07, 'mat_plastic_black', b=.008, seg=2); [z.flat(circle(-.015 + i * .01, .05, .002, 8), '+y', .0222, 'emi_led_blue', w=.5) for i in range(4)]
    with z.obj('bedroom_phone', (.36, .748, -.42), -8): z.box(-.036, 0, -.076, .036, .009, .076, 'mat_plastic_black', b=.004, seg=2); z.flat(rrect(-.033, -.073, .033, .073, .006), '+y', .0092, 'mat_plastic_black')
    with z.obj('bedroom_rig', (-1.0, .52, -2.0), 24):   # auto-follow rig, still in the shrink wrap
        z.box(-.15, 0, -.22, .15, .11, .22, 'mat_plastic_navy', b=.004); z.flat(rrect(-.13, -.2, .13, .2, .01), '+y', .1105, 'mat_plastic_white'); t, tw = font.outline('AUTO-FOLLOW', .032, 'sans'); z.flat(affinity.translate(t, 0, .1), '+y', .111, 'mat_plastic_navy', w=1.3) if False else None
        with z.at(T(0, .1105, 0), RX(-90)): z.flat(affinity.translate(font.outline('AutoFollow', .036, 'sans')[0], 0, .11), '+z', .001, 'mat_plastic_navy', w=1.3); z.flat(affinity.translate(font.outline('never be out of frame', .014, 'sansb')[0], 0, .075), '+z', .001, 'mat_plastic_red', w=1.3); z.flat(circle(0, -.05, .07, 32), '+z', .001, 'mat_plastic_teal'); z.flat(circle(0, -.05, .045, 28), '+z', .0015, 'mat_plastic_black'); z.flat(circle(0, -.05, .028, 24), '+z', .002, 'mat_plastic_grey')
        z.box(-.153, -.002, -.223, .153, .113, .223, 'mat_wrap', b=.004, w=.3)
    z.objs['bedroom_webcam'] = (len(z.objs) + 1, (0, 1.18, 0), 0.)
    # floor life: sneakers, basket, plate, extension lead, ring light
    for i, (x, q, a) in enumerate(((.56, -3.32, 10), (.70, -3.27, -19))):   # boots, size twelve, next to where the small ones used to stand
        with z.at(T(x, 0, q), RY(a)): z.box(-.054, 0, -.155, .054, .032, .155, 'mat_rubber', b=.012, seg=2); z.box(-.049, .028, .0, .049, .092, .148, 'mat_vinyl_oxblood', b=.034, seg=3); z.box(-.047, .028, -.148, .047, .185, .035, 'mat_vinyl_oxblood', b=.022, seg=3); z.box(-.040, .183, -.135, .040, .186, .022, 'mat_cloth_black', b=.001); [z.tube([(-.026, .100 + k * .024, .040 - k * .006), (.026, .104 + k * .024, .040 - k * .006)], .0026, 'mat_cloth_cream', 5) for k in range(4)]
    with z.at(T(1.88, 0, -.86)): z.lathe([(.13, 0), (.17, .42), (.165, .42), (.125, .01), (.001, .01)][::-1], 'mat_plastic_grey', 28); pillow(z, .3, .1, .3, 'mat_cloth_mustard') if False else None
    with z.at(T(1.88, .33, -.86)): pillow(z, .29, .13, .29, 'mat_cloth_mustard')
    with z.at(T(1.05, .001, -1.0)): z.tube([(-.2, .008, .9), (.0, .008, .5), (.2, .008, .3), (.25, .008, -.1)], .006, 'mat_plastic_black', 6); z.box(.2, 0, -.4, .28, .035, -.1, 'mat_plastic_white', b=.008)
    with z.at(T(.98, 0, -.38)):   # ring light, off
        for i in range(3):
            with z.at(RY(i * 120 + 30)): z.tube([(0, .3, 0), (0, .02, .3)], .009, 'mat_plastic_black', 7)
        z.tube([(0, .28, 0), (0, 1.42, 0)], .011, 'mat_plastic_black', 8)
        with z.at(T(0, 1.6, 0), RY(200)): z.tube([(.17 * math.cos(t * math.pi / 18), .17 * math.sin(t * math.pi / 18), 0) for t in range(36)], .026, 'mat_plastic_white', 10, closed=True); z.tube([(0, -.19, 0), (0, -.14, -.02)], .012, 'mat_plastic_black', 7)
    z.flat(rrect(-.34, -3.71, .0, -3.70, .001), '+y', .0001, 'mat_paper') if False else None
    z.extra['set'] = dict(origin='foot of the webcam: x right, y up, layout z south; Unity: webcam at (0,1.18,0) looks along +z', room=[X0, ZN, X1, ZS, H])
    z.col(-.95, 0, -.57, .95, .75, .25); z.col(bx - .5, 0, bz - 1.05, bx + .5, .5, bz + 1.0); z.col(1.70, 0, -2.27, 2.06, 1.9, -1.13); z.col(nx - .22, 0, nz - .22, nx + .22, .5, nz + .22)
