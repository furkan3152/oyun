from lib.arch import *
Z = {}
def zone(f): Z[f.__name__] = f; return f
WARM = '#ffdfb2'
def front(z, side, x0, x1, fascia, trim='mat_brass', bulk='mat_mosaic_white', pil='mat_mosaic_teal', y0=3.34, y1=4.22, lamps=True, ends=(True, True), dots=None):
    """shopfront dressing in wall frame. returns nothing; sign goes on z=.2"""
    e = z.edge(side)[0]; U = lambda v: z.wu(e, v); a, b = sorted((U(x0), U(x1))); ops = [o for o in e['ops'] if x0 < (o['a'] + o['b']) / 2 < x1]
    with z.at(z.wallframe(e)):
        z.extrude(rrect(a + .34, y0, b - .34, y1, .16), 0, .17, fascia, bevel=.02); z.box(a + .3, y0 - .07, 0, b - .3, y0, .21, trim, b=.015); z.box(a + .3, y1, 0, b - .3, y1 + .05, .2, trim, b=.012)
        if dots:
            n = int((b - a - 1.2) / .32)
            for i in range(n): z.flat(circle(a + .6 + (b - a - 1.2) * i / (n - 1), y0 + .07, .022, 10), '+z', .1725, dots, w=.1); z.flat(circle(a + .6 + (b - a - 1.2) * i / (n - 1), y1 - .07, .022, 10), '+z', .1725, dots, w=.1)
        for k, p in enumerate((a, b)):
            if not ends[k]: continue
            s = 1 if k == 0 else -1; z.box(p - .02 * s, 0, 0, p + .42 * s, .2, .3, 'mat_travertine', b=.015); z.box(p - .02 * s, .2, 0, p + .38 * s, 4.3, .24, pil, b=.02); z.box(p - .02 * s, 3.16, 0, p + .41 * s, 3.24, .27, trim, b=.01)
        for o in ops:
            u0, u1 = sorted((U(o['a']), U(o['b']))); lo, hi = o['y0'] - z.y, o['y1'] - z.y
            if not o['door']:
                z.extrude(sbox(u0 - .02, .0, u1 + .02, lo - .03), 0, .05, bulk, bevel=.008); z.box(u0 - .06, lo - .05, -.1, u1 + .06, lo + .005, .12, trim, b=.012)
                n = max(2, round((u1 - u0) / 2.3))
                for i in range(n + 1): p = u0 + (u1 - u0) * i / n; p = min(max(p, u0 + .03), u1 - .03); z.box(p - .03, lo, -.05, p + .03, hi, .05, trim, b=.008, w=.7)
                z.box(u0, hi - .06, -.05, u1, hi, .05, trim, b=.008, w=.7); z.box(u0, lo, -.05, u1, lo + .05, .05, trim, b=.008, w=.7)
            else:
                for p, s in ((u0, -1), (u1, 1)): z.box(p, 0, -.02, p + s * .14, hi, .1, trim, b=.015)
                if o['kind'] == 'shutter': z.box(u0 - .14, hi, -.1, u1 + .14, hi + .16, .1, 'mat_metalpaint_grey', b=.02)
        if lamps:
            n = max(2, int((b - a) / 2.4))
            for i in range(n):
                p = a + (b - a) * (i + .5) / n
                with z.lm(.4): z.flat(circle(p, .1, .05, 14), '-y', y0 - .0712, 'emi_bulb', w=.2)
                z.light('spot', (p, y0 - .1, .12), WARM, 14, 'main', (.05,), (0, -1, .28), angle=95, blend=.8)
def bands(kind='cream'): return [(0, 4.4, 'mat_wall_' + kind)]
def ribbon(x0, x1, z0, amp, lam, w, ph=0.): return LineString([(x, z0 + amp * math.sin(2 * math.pi * x / lam + ph)) for x in np.arange(x0, x1 + .01, .25)]).buffer(w / 2, cap_style=2)
def terrazzo(up=False):
    r = random.Random(5 if up else 2); S = []; P = ['mat_terrazzo_teal', 'mat_terrazzo_coral', 'mat_terrazzo_mustard', 'mat_terrazzo_mauve', 'mat_terrazzo_sage']
    fr = sbox(-30.9, -11.9, 30.9, 11.9); S.append((fr.difference(fr.buffer(-.32, join_style=2)), 'mat_terrazzo_charcoal')); S.append((fr.buffer(-.42, join_style=2).difference(fr.buffer(-.5, join_style=2)), 'mat_terrazzo_mustard'))
    for sz in (-1, 1): S.append((ribbon(-30, 30, sz * 8.7, .7, 12, .62, 0 if sz > 0 else 1.6), 'mat_terrazzo_teal')); S.append((ribbon(-30, 30, sz * 8.7, .7, 12, .14, (0 if sz > 0 else 1.6) + .75), 'mat_terrazzo_coral'))
    shp = []
    for cx, cz in ((-27.6, -5.4), (-27.2, 5.6), (-14.4, -3.6), (-14.2, 4.2), (15.2, -5.2), (14.8, 4.6), (27.8, -5.2), (27.4, 5.2), (-20.6, 5.5), (22.4, -5.6), (22.6, 5.6), (-20.4, -5.4)):
        c, c2 = r.sample(P, 2); k = r.randrange(5); a = r.random() * 6.28
        if k == 0: shp += [(circle(cx, cz, 1.15, 48), c), (circle(cx + .4, cz - .3, .6, 40), c2)]
        elif k == 1: shp.append((Polygon([(cx + 1.35 * math.cos(a + i * 2.0944), cz + 1.35 * math.sin(a + i * 2.0944)) for i in range(3)]), c)); shp.append((circle(cx, cz, .32, 32), c2))
        elif k == 2: shp.append((Polygon([(cx, cz)] + arcpts(cx, cz, 1.6, math.degrees(a), math.degrees(a) + 90, 14)), c)); shp.append((Polygon([(cx, cz)] + arcpts(cx, cz, .85, math.degrees(a), math.degrees(a) + 90, 12)), c2))
        elif k == 3: 
            z_ = [((i - 3) * .42, .3 if i % 2 else -.3) for i in range(7)]; shp.append((LineString([(cx + p * math.cos(a) - q * math.sin(a), cz + p * math.sin(a) + q * math.cos(a)) for p, q in z_]).buffer(.13, cap_style=2, join_style=2), c))
        else: shp.append((circle(cx, cz, 1.05, 44).difference(circle(cx, cz, .78, 40)), c)); shp.append((circle(cx, cz, .3, 28), c2))
    return S + shp
@zone
def concourse_g(z):
    G = 'mat_terrazzo_'; hole = sbox(-4, -3, 4, 3); S = terrazzo()
    for x, c in ((-20, 'mauve'), (1, 'coral'), (21, 'charcoal')): S += [(circle(x, -12, 3.0, 56), G + 'mustard'), (circle(x, -12, 2.86, 56), G + c)]
    S += [(circle(-24, 12, 2.6, 48), G + 'coral'), (circle(0, 12, 3.4, 56), G + 'mustard'), (circle(0, 12, 3.2, 56), G + 'teal')]
    S += [(ellipse(0, 0, 8.9, 5.8, 72), G + 'mustard'), (ellipse(0, 0, 8.6, 5.5, 72), G + 'coral'), (ellipse(0, 0, 7.6, 4.75, 72), 'mat_terrazzo_cream')]
    for i in range(24): a = i * math.pi / 12; S.append((Polygon([(5.4 * math.cos(a), 3.6 * math.sin(a)), (7.35 * math.cos(a - .05), 4.55 * math.sin(a - .05)), (7.35 * math.cos(a + .05), 4.55 * math.sin(a + .05))]), G + ('teal' if i % 2 else 'mustard')))
    S.append((rrect(-4.55, -3.55, 4.55, 3.55, .5), G + 'charcoal')); z.floor('mat_terrazzo_cream', S, minus=hole)
    # frame of the glass floor (brass) + side of the well down to the chapel ceiling
    f = sbox(-4.16, -3.16, 4.16, 3.16).difference(hole)
    with z.at(T(0, 0, 0), RX(-90)): z.extrude(affinity.scale(f, 1, -1, origin=(0, 0)), -.02, .012, 'mat_brass', bevel=.006)
    for sg in (-1, 1): z.flat(sbox(-4, -.12, 4, 0), '-z' if sg > 0 else '+z', sg * 3, 'mat_darkmetal'); z.flat(sbox(-3, -.12, 3, 0), '-x' if sg > 0 else '+x', sg * 4, 'mat_darkmetal')
    z.walls([(0, 4.4, 'mat_wall_cream')], sides=dict(e=[(0, 4.4, 'mat_wall_teal'), (0, .9, 'mat_wall_tealdk')], w=[(0, 4.4, 'mat_wall_cream'), (0, 1.1, 'mat_wall_teal')]), casing='mat_metalpaint_cream', reveal='mat_travertine')
    z.skirting('mat_travertine', .16, .025)
    # ceiling with troughs
    void = sbox(-10, -6, 10, 6); hl = [void]; kw = dict(y=4.4, power=150)
    tr = [(-29.2, -10.2, -16.2, -8.0), (-11.6, -9.9, 11.6, -7.9), (16.2, -10.2, 29.2, -8.0), (-29.2, 8.0, -16.2, 10.2), (-11.6, 7.9, 11.6, 9.9), (16.2, 8.0, 29.2, 10.2), (-29.4, -5.6, -26.4, 5.6), (26.4, -5.6, 29.4, 5.6), (-17.8, -5.4, -12.2, 5.4)]
    for t in tr: z.cove(*t, 4.4, 14 * ((t[2] - t[0]) + (t[3] - t[1])), color='#ffdcae'); hl.append(rrect(*t, .35, 5))
    bandc = []
    for t in tr: bandc.append((rrect(*t, .35, 5).buffer(.3), 'mat_wall_peach'))
    z.ceil('mat_ceil_white', hl, shapes=bandc)
    for x, zz in [(a, b) for a in (-22.7, 22.7) for b in (-4.6, 4.6)] + [(a, b) for a in (-13.4, 13.4) for b in (-11.1, 11.1)] + [(x, -11.2) for x in (-25, -19, -3, 5, 17, 25)] + [(x, 11.1) for x in (-28, -24, -20, -2.5, 2.5, 12, 24)]: z.down(x, zz, power=32)
    # atrium rim fascia 4.4 -> 5
    rim = [(-10, -6), (-10, 6), (10, 6), (10, -6)]
    z.sweep(rim, 4.4, [(.0, .6), (.05, .6), (.05, .5), (.02, .48), (.02, .16), (.06, .13), (.06, -.03), (-.12, -.03), (-.12, 0)], 'mat_wall_coral', closed=True, mats=['mat_brass', 'mat_brass', 'mat_brass', 'mat_wall_coral', 'mat_brass', 'mat_brass', 'mat_brass', 'mat_wall_cream'])
    # shopfronts
    e = z.edge('n')[0]
    front(z, 'n', -31 + .12, -9, 'mat_wall_plum', bulk='mat_marble_black', pil='mat_travertine', dots=None)
    front(z, 'n', -9, 11, 'mat_plastic_red', trim='mat_plastic_yellow', bulk='mat_mosaic_coral', pil='mat_mosaic_mustard', dots='emi_bulb')
    front(z, 'n', 11, 31 - .12, 'mat_plastic_black', trim='mat_steel', bulk='mat_plastic_black', pil='mat_tile_dark')
    with z.at(z.wallframe(e)):
        with z.at(T(-20, 3.5, .17)): z.letters("Bellamy's", .56, 'emi_sign_white', 'mat_brass', .1, font_='serif', bevel=.01)
        cols = ['red', 'yellow', 'teal', 'white', 'pink', 'green', 'orange', 'blue', 'yellow', 'teal']; tx = 'TOYKINGDOM'; wds = [font.text(c, .56, .26)[1] for c in tx]; gp = .1; tot = sum(wds) + gp * 9 + .4; x = 1 - tot / 2
        for i, (c, w) in enumerate(zip(tx, wds)):
            if i == 3: x += .4
            with z.at(T(x + w / 2, 3.52 + (.045 if i % 2 else -.03), .17), RZ((-1) ** i * 5)): z.letters(c, .56, 'emi_sign_' + ('white' if i % 2 == 0 else 'yellow'), 'mat_plastic_white', .13, weight=.26)
            x += w + gp
        for sx in (-6.6, 8.6):
            with z.at(T(sx, 3.52, .17)): z.extrude(Polygon([(-.42, 0), (-.5, .42), (-.24, .22), (0, .54), (.24, .22), (.5, .42), (.42, 0)]).buffer(.03), 0, .1, 'emi_sign_yellow', 'mat_plastic_yellow', bevel=.015, wface=.3)
        with z.at(T(21.35, 3.52, .17)): z.letters('VOLTHOUSE', .54, 'emi_sign_blue', 'mat_chrome', .12, weight=.2, slant=.18, wide=1.12)
        with z.at(T(16.6, 3.4, .17)): z.extrude(Polygon([(.3, .76), (-.12, .3), (.1, .3), (-.1, -.02), (.42, .42), (.18, .42), (.4, .76)]), 0, .12, 'emi_sign_yellow', 'mat_chrome', bevel=.012, wface=.3)
    # south wall
    front(z, 's', -31 + .12, -17, 'mat_wood_cherry', bulk='mat_mosaic_white', pil='mat_brick_red', ends=(True, True), trim='mat_plastic_black')
    e = z.edge('s')[0]
    def shut(x0, x1, ghost, col):
        front(z, 's', x0, x1, col, trim='mat_metalpaint_grey', pil='mat_mosaic_sage', lamps=False)
        with z.at(z.on('s', (x0 + x1) / 2)):
            w = (x1 - x0) / 2 - .8
            z.box(-w - .1, 0, 0, -w, 3.27, .1, 'mat_metalpaint_grey', b=.01); z.box(w, 0, 0, w + .1, 3.27, .1, 'mat_metalpaint_grey', b=.01)
            for i in range(27): z.extrude_x([(0, i * .12), (.045, i * .12 + .02), (.045, i * .12 + .085), (0, i * .12 + .12)], -w, w, 'mat_metalpaint_cream') if False else z.box(-w, i * .12, 0, w, i * .12 + .112, .05, 'mat_metalpaint_cream', b=.02, skip='-z+x-x', w=.7)
            with z.at(T(0, 3.56, .17)): z.letters(ghost, .42, 'mat_plastic_grey', 'mat_plastic_grey', .03, weight=.2)
            z.poster(-w * .45, 1.0, .7, 1.05, 7, 'mat_plastic_white'); z.box(-.22, .1, .05, .22, .16, .09, 'mat_steel', b=.01)
    shut(-17, -7, 'SHOES ETC', 'mat_wall_sage'); shut(17, 31 - .12, 'HEARTH & HOME', 'mat_wall_mauve')
    with z.at(z.wallframe(e)):
        with z.at(T(24, 3.52, .17)): z.letters('BEAN THERE', .54, 'emi_sign_orange', 'mat_plastic_black', .12, weight=.24)
        with z.at(T(27.6, 3.78, .2)): z.extrude(circle(0, 0, .36, 32), 0, .06, 'mat_plastic_cream', bevel=.02); z.neonpath(arcpts(0, .02, .2, 200, 340, 12), 'emi_sign_orange', .018, .1)
        # entrance arch
        z.extrude(sbox(-5.6, 0, 5.6, 4.4).difference(sbox(-4, -1, 4, 3.4)), 0, .14, 'mat_mosaic_teal', bevel=.02)
        with z.at(T(0, 3.62, .14)): z.letters('THANK YOU FOR SMILING', .4, 'emi_sign_white', 'mat_brass', .08, weight=.2)
        with z.at(T(-12, 0, 0)):
            z.extrude(sbox(-5, 0, 5, 4.4).difference(sbox(-.89, -1, .89, 2.5)), 0, .03, 'mat_tile_white', bevel=.005) if False else None
            with z.at(T(0, 2.75, 0)): z.extrude(rrect(-1.25, 0, 1.25, .46, .1), 0, .08, 'mat_plastic_navy', bevel=.015); 
            with z.at(T(0, 2.85, .08)): z.letters('RESTROOMS', .22, 'emi_sign_white', 'mat_plastic_white', .03, weight=.18)
    z.camsign('s', 9.4, 1.0); z.cctv(9.4, 11.3); z.cctv(-12, -10.6); z.cctv(12.6, 10.4)
    with z.at(z.on('s', 15)): z.poster(0, .95, .8, 1.2, 0, 'mat_brass', lit=True)
    # east feature wall: the slogan
    with z.at(z.on('e', 0)):
        z.extrude(circle(0, 2.2, 1.72, 64), 0, .08, 'mat_plastic_yellow', bevel=.02)
        for i in range(20): 
            a = (i + .5) * math.pi / 10; z.extrude(Polygon([(1.9 * math.cos(a - .06), 2.2 + 1.9 * math.sin(a - .06)), (2.32 * math.cos(a), 2.2 + 2.32 * math.sin(a)), (1.9 * math.cos(a + .06), 2.2 + 1.9 * math.sin(a + .06))]).intersection(sbox(-3, .2, 3, 4.3)), 0, .06, 'mat_plastic_orange', bevel=.012)
        with z.at(T(0, 2.2, .08)): z.smile(1.5, 'mat_plastic_black', 'mat_plastic_black', .05)
        for s, a, b in ((-1, 'SMILE!', None), (1, None, None)):
            if a:
                with z.at(T(-6.6, 2.2, 0)): z.letters("SMILE!", .95, 'emi_sign_yellow', 'mat_plastic_white', .16, weight=.24)
                with z.at(T(6.7, 2.55, 0)): z.letters("YOU'RE AT", .42, 'emi_sign_white', 'mat_plastic_white', .12, weight=.2)
                with z.at(T(6.7, 1.7, 0)): z.letters("MERRYFIELD", .56, 'emi_sign_yellow', 'mat_plastic_white', .14, weight=.22)
        for q in (-9.6, 9.8): z.poster(q, 1.0, 1.0, 1.5, 2 if q < 0 else 5, 'mat_brass', lit=True)
    with z.at(z.on('w', 3)): z.poster(0, 1.0, 1.0, 1.5, 3, 'mat_brass', lit=True); z.poster(3.2, 1.0, 1.0, 1.5, 6, 'mat_brass', lit=True) if False else None
    with z.at(z.on('w', 6.5)): z.poster(0, 1.0, 1.0, 1.5, 6, 'mat_brass', lit=True)
    with z.at(z.on('w', -5)):
        z.extrude(rrect(-.7, 2.62, .7, 2.94, .06), 0, .05, 'mat_plastic_navy', bevel=.01)
        with z.at(T(0, 2.7, .05)): z.letters('STAFF & STAIRS', .15, 'emi_sign_white', 'mat_plastic_white', .015, weight=.18)
    # columns
    for c in L['columns']:
        if c['storey'] == 'G': z.column(c['pos'][0], c['pos'][2], c['r'], tile_='mat_mosaic_teal' if abs(c['pos'][0]) > 12 else 'mat_mosaic_coral')
    kiosk_w(z); lift_block(z, 'g'); kiosk_e(z); escalators(z); fountain(z, -16.0, 0)
    for i, (x, zz) in enumerate(((-12.4, -4.9), (-12.4, 4.9), (12.6, -5.6), (12.6, 5.6), (-29.4, 10.4), (29.4, -10.3), (29.4, 10.4), (-29.4, -10.3))): z.planter(x, zz, .62 if i < 4 else .55, .52, 'mat_mosaic_' + ('mustard' if i % 2 else 'coral'), i, kind=0 if i % 3 else 1)
    # emergency layer
    z.exit_sign(0, 3.12, 11.55, 180, hang=.0, arrow=None); z.exit_sign(-30.6, 2.86, -5, 90, both=False) if False else None
    with z.at(z.on('w', -5)): z.exit_sign(0, 3.15, .06, 0, both=False)
    z.exit_sign(-13.5, 4.02, 0, 90, hang=.12, arrow=1); z.exit_sign(14.5, 4.02, 9, 90, hang=.12, arrow=-1); z.exit_sign(-22, 4.02, 9.2, 90, hang=.12, arrow=1)
    for sd, v in (('n', -9), ('n', 11), ('s', 6.6), ('s', -17), ('s', 30), ('w', 9.5), ('e', -8)): z.emer_lamp(sd, v, 2.95 if sd != 'n' else 3.02) if sd in 'swe' else None
    for x in (-9, 11):
        with z.at(T(x, 0, .26)): z.emer_lamp('n', 0, 2.8) if False else None
    for sz in (-1, 1): z.strip([(-30.5, sz * 6.9), (-11.3, sz * 6.9)]); z.strip([(11.3, sz * 6.9), (30.5, sz * 6.9)]); z.strip([(-9.5, sz * 6.35), (9.5, sz * 6.35)])
    for sz in (-1, 1):
        for x in (-20, 0, 20): z.light('area', (x, .03, sz * 6.7), '#d5e4ff', 5, 'emer', (14, .05), (0, 1, 0))
    # moonlight and daylight enter through the skylight: see concourse_f; day/night at the void are baked with both storeys loaded
def kiosk_w(z):
    x0, z0, x1, z1 = -25, -2.5, -19, 2.5; bx, bw, bd = -22, .78, 1.75; alc = sbox(bx - bw, z1 - bd, bx + bw, z1 + 1); body = rrect(x0, z0, x1, z1, .55, 6).difference(alc)
    ring = lambda p: np.asarray(shapely.geometry.polygon.orient(p, 1.).exterior.coords)[:-1]
    def skin(poly, y0, y1, mat, nx=None):
        with z.at(T(0, y0, 0), RX(-90)): z.extrude(affinity.scale(poly, 1, -1, origin=(0, 0)), 0, y1 - y0, mat, bevel=0)
    skin(body, .2, 1.0, 'mat_mosaic_coral'); skin(body.buffer(.03, join_style=1), 0, .2, 'mat_travertine'); skin(body.buffer(.03), 1.0, 1.07, 'mat_brass'); skin(body, 1.07, 3.2, 'mat_wall_cream'); full = rrect(x0, z0, x1, z1, .55, 6)
    skin(full.buffer(.09), 3.2, 3.95, 'mat_wall_teal'); skin(full.buffer(.12), 3.12, 3.2, 'mat_brass'); skin(full.buffer(.12), 3.95, 4.02, 'mat_brass'); skin(full.buffer(-.1), 4.02, 4.4, 'mat_wall_cream')
    z.flat(full.buffer(.09), '-y', 3.12, 'mat_wall_cream', w=.4)
    # alcove = photo booth interior
    a0, a1, b0 = bx - bw, bx + bw, z1 - bd
    z.quad((a0, 0, b0), (a1, 0, b0), (a1, 2.3, b0), (a0, 2.3, b0), 'mat_velvet_red'); z.quad((a0, 0, z1), (a0, 0, b0), (a0, 2.3, b0), (a0, 2.3, z1), 'mat_plastic_cream'); z.quad((a1, 0, b0), (a1, 0, z1), (a1, 2.3, z1), (a1, 2.3, b0), 'mat_plastic_cream'); z.flat(sbox(a0, b0, a1, z1), '-y', 2.3, 'mat_plastic_cream')
    z.quad((a0, 2.3, z1), (a1, 2.3, z1), (a1, 3.2, z1), (a0, 3.2, z1), 'mat_wall_cream')
    z.flat(sbox(a0 + .25, b0 + .3, a1 - .25, b0 + .8), '-y', 2.292, 'emi_panel_warm', w=.2); z.light('area', (bx, 2.27, b0 + .55), '#fff0d8', 14, 'main', (1, .5), fixture=True)
    z.box(a1 - .42, 0, b0 + .25, a1 - .02, .48, b0 + .75, 'mat_vinyl_red', b=.05, seg=2) if False else None
    with z.at(T(bx, 0, z1)):
        for s in (-1, 1): z.box(s * bw, 0, -.06, s * (bw + .1), 2.4, .06, 'mat_chrome', b=.02)
        z.box(-bw - .1, 2.3, -.06, bw + .1, 2.42, .06, 'mat_chrome', b=.02); z.extrude(rrect(-bw - .2, 2.46, bw + .2, 3.02, .1), 0, .1, 'mat_plastic_red', bevel=.02)
        with z.at(T(0, 2.58, .1)): z.letters('PHOTOS', .32, 'emi_sign_yellow', 'mat_plastic_white', .06, weight=.22)
        with z.at(T(0, 1.02, .0)): z.poster(1.85, 0, 1.0, 1.5, 7, 'mat_brass', lit=True); z.poster(-1.85, 0, 1.0, 1.5, 4, 'mat_brass', lit=True)
    with z.at(T(-22, 0, -2.5), RY(180)):
        for i, q in enumerate((-1.7, 0, 1.7)): z.poster(q, 1.25, 1.1, 1.65, (6, 1, 3)[i], 'mat_brass', lit=True)
    for sx, yw in ((-25, -90), (-19, 90)):
        with z.at(T(sx, 0, 0), RY(yw)): z.poster(0, 1.2, 1.2, 1.8, 5 if sx < -20 else 0, 'mat_brass', lit=True)
        with z.at(T(sx + (.09 if yw > 0 else -.09), 3.38, 0), RY(yw)): z.letters('SMILE!', .4, 'emi_sign_white', 'mat_brass', .06, weight=.22)
    for yy, hh in ((-1, 0),):
        with z.at(T(-22, 3.4, -2.59), RY(180)): z.letters('MERRYFIELD MALL', .34, 'emi_sign_white', 'mat_brass', .06, weight=.2)
        with z.at(T(-22, 3.4, 2.59)): z.letters('MERRYFIELD MALL', .34, 'emi_sign_white', 'mat_brass', .06, weight=.2)
    z.col(x0, 0, z0, x1, 4.4, z1 - bd); z.col(x0, 0, z1 - bd, a0, 4.4, z1); z.col(a1, 0, z1 - bd, x1, 4.4, z1)
def lift_block(z, st):
    """x 17..20 z -2..2, door at x=17; cabin behind the landing door"""
    y = z.y; h = 4.4 if st != 'b' else 4.2; clad = dict(g='mat_travertine', f='mat_travertine', b='mat_metalpaint_grey')[st]; X0, X1, Zw = 17, 20, 2.
    side = sbox(-2, 0, 2, h).difference(sbox(-.8, -1, .8, 2.4))
    with z.at(T(17, y, 0), RY(-90)):
        z.flat(side, '+z', 0, clad)
        for s in (-1, 1): z.box(s * .8, 0, -.25, s * .94, 2.54, .05, 'mat_steel', b=.01)
        z.box(-.94, 2.4, -.25, .94, 2.54, .05, 'mat_steel', b=.01); z.box(-.8, -.02, -.24, .8, .004, .0, 'mat_steel', b=.002)
        z.box(1.12, 1.0, 0, 1.3, 1.34, .03, 'mat_steel', b=.01); z.flat(circle(1.21, 1.24, .032, 14), '+z', .031, 'emi_sign_orange', w=.2); z.flat(circle(1.21, 1.11, .032, 14), '+z', .031, 'emi_sign_orange', w=.2)
        z.extrude(rrect(-.34, 2.66, .34, 2.92, .05), 0, .05, 'mat_plastic_black', bevel=.01)
        with z.at(T(0, 2.71, .05)): z.letters(dict(g='G', f='2', b='B')[st], .16, 'emi_sign_orange', 'mat_plastic_black', .01, weight=.18)
    if st != 'b':
        z.quad((20, y, 2), (17, y, 2), (17, y + h, 2), (20, y + h, 2), clad) if False else None
        for sg in (-1, 1): z.flat(sbox(17, y, 20, y + h), '+z' if sg > 0 else '-z', sg * 2, clad)
        if st == 'f': z.flat(sbox(-2, y, 2, y + h), '+x', 20, clad)
    # cabin
    c0, c1, cw = 17.24, 19.2, 1.0; W = 'mat_wood_walnut'
    z.quad((c1, y, -cw), (c1, y, cw), (c1, y + 2.5, cw), (c1, y + 2.5, -cw), 'mat_chrome'); z.flat(sbox(c0, y, c1, y + 2.5), '+z', -cw, W); z.flat(sbox(c0, y, c1, y + 2.5), '-z', cw, W); z.flat(sbox(c0, -cw, c1, cw), '+y', y + .001, 'mat_rubber'); z.flat(sbox(c0, -cw, c1, cw), '-y', y + 2.5, 'mat_steel'); z.flat(sbox(c0 + .4, -.6, c1 - .4, .6), '-y', y + 2.49, 'emi_panel_warm', w=.2)
    for s in (-1, 1): z.flat(sbox(s * .8 if s > 0 else -cw, y, cw if s > 0 else -.8, y + 2.5), '+x', c0, 'mat_steel')
    z.flat(sbox(-.8, y + 2.4, .8, y + 2.5), '+x', c0, 'mat_steel'); z.tube([(c0 + .2, y + .95, cw - .06), (c1 - .06, y + .95, cw - .06), (c1 - .06, y + .95, -cw + .06), (c0 + .2, y + .95, -cw + .06)], .02, 'mat_brass', 8)
    z.light('area', (18.2, y + 2.46, 0), '#ffe9c8', 16, 'main', (1, 1), fixture=True)
    if st != 'b': z.col(17.1, y, -2, 20, y + h, -.98); z.col(17.1, y, .98, 20, y + h, 2); z.col(19.2, y, -1, 20, y + h, 1)
def kiosk_e(z):
    x0, z0, x1, z1 = 20, -2.5, 25, 2.5; full = unary_union([rrect(x0, z0, x1, z1, .5, 6), sbox(x0, z0, x0 + 1, z1)])
    def skin(poly, y0, y1, mat):
        with z.at(T(0, y0, 0), RX(-90)): z.extrude(affinity.scale(poly, 1, -1, origin=(0, 0)), 0, y1 - y0, mat)
    skin(full.buffer(.03), 0, .2, 'mat_travertine'); skin(full, .2, 1.0, 'mat_mosaic_mustard'); skin(full.buffer(.03), 1.0, 1.07, 'mat_brass'); skin(full, 1.07, 3.2, 'mat_wall_cream'); skin(full.buffer(.09), 3.2, 3.95, 'mat_wall_coral'); skin(full.buffer(.12), 3.12, 3.2, 'mat_brass'); skin(full.buffer(.12), 3.95, 4.02, 'mat_brass'); skin(full.buffer(-.1), 4.02, 4.4, 'mat_wall_cream'); z.flat(full.buffer(.09), '-y', 3.12, 'mat_wall_cream', w=.4)
    for sg in (-1, 1):
        with z.at(T(22.6, 0, sg * 2.5), RY(0 if sg > 0 else 180)):
            for i, q in enumerate((-1.3, 1.3)): z.poster(q, 1.25, 1.1, 1.65, (2, 7, 4, 6)[i + (0 if sg > 0 else 2)], 'mat_brass', lit=True)
        with z.at(T(22.6, 3.4, sg * 2.59), RY(0 if sg > 0 else 180)): z.letters("SMILE! YOU'RE HERE", .3, 'emi_sign_white', 'mat_brass', .06, weight=.2)
    with z.at(T(25, 0, 0), RY(90)):
        z.lathe([(0, 0)], 'mat_brass') if False else None
        z.extrude(circle(0, 2.1, .74, 48), 0, .07, 'mat_brass', bevel=.02); z.extrude(circle(0, 2.1, .66, 48), .07, .085, 'emi_sign_white', wface=.4)
        for i in range(12): a = i * math.pi / 6; z.extrude(affinity.translate(affinity.rotate(sbox(-.018, .5, .018, .62), -30 * i, origin=(0, 0)), 0, 2.1), .085, .095, 'mat_plastic_black')
        for a, l, w in ((-96, .36, .03), (72, .5, .02)): z.extrude(affinity.translate(affinity.rotate(rrect(-w, -.08, w, l, .015), -a, origin=(0, 0)), 0, 2.1), .095, .105, 'mat_plastic_black')
        z.extrude(circle(0, 2.1, .045, 16), .095, .12, 'mat_brass')
    z.col(x0, 0, z0, x1, 4.4, z1)
def fountain(z, x, zz):
    with z.at(T(x, 0, zz)):
        R = 1.45; z.lathe([(R - .05, 0), (R - .05, .06), (R, .08), (R, .4)], 'mat_mosaic_teal', 48, crease=30); z.lathe([(R, .4), (R + .05, .41), (R + .06, .45), (R + .04, .48), (R - .2, .48), (R - .24, .46), (R - .24, .3)], 'mat_travertine', 48, crease=40); z.lathe([(R - .24, .3), (R - .24, .06), (.01, .06)][::-1], 'mat_mosaic_white', 48, flip=False)
        z.lathe([(.3, .06), (.26, .4), (.16, .55), (.14, .8), (.2, .9), (.55, 1.0), (.62, 1.05), (.6, 1.08), (.5, 1.06), (.12, 1.0), (.1, 1.2), (.14, 1.3), (.3, 1.36), (.33, 1.4), (.3, 1.42), (.02, 1.4)], 'mat_travertine', 36, crease=50)
        r = random.Random(3)
        for i in range(34): a, q = r.random() * 6.28, r.uniform(.4, 1.12); z.cyl(q * math.cos(a), .062, q * math.sin(a), .013, .004, r.choice(('mat_brass', 'mat_steel')), 8, b=0, w=.2)
    z.col(x - 1.5, 0, zz - 1.5, x + 1.5, .48, zz + 1.5, 'cyl'); z.col(x - .3, 0, zz - .3, x + .3, 1.4, zz + .3, 'cyl')
def escalators(z):
    for n in ('esc_up', 'esc_down'):
        x0, z0, x1, z1 = L['ramps'][n]['rect']; Ln = x1 - x0; sl = 5 / Ln; m = (z0 + z1) / 2; hw = (z1 - z0) / 2; pr = 5 / math.hypot(Ln, 5)
        Y = lambda x: max(0., min(5., (x - x0) * sl))
        prof = lambda dy, xa=x0 - .9, xb=x1 + .0: [(xa, dy), (x0 - .15, dy), (x0 + .25, dy + .08)] + [(x, Y(x) + dy) for x in (x0 + .7, x1 - .7)] + [(x1 - .2, 5 + dy - .06), (xb, 5 + dy)]
        # side trusses: outer cladding polygon in xy
        body = Polygon([(x0 - .9, 0)] + prof(.12) + [(x1, 4.42), (x1 - 1.2, 4.42), (x0 + 1.6, 0)])
        for sg in (-1, 1):
            zc = m + sg * (hw - .02)
            with z.at(T(0, 0, zc - .11)): z.extrude(body, 0, .22, 'mat_steel' if False else 'mat_plastic_cream', bevel=0, back=True, smooth=20, side='mat_steel')
            deck = prof(.12); z.tube([(x, y + .0, zc) for x, y in deck], .05, 'mat_steel', 8, w=.6)
            hr = [(x0 - .95, .62), (x0 - 1.08, .74), (x0 - 1.08, .9), (x0 - .95, 1.02)] + [(x, y - .0) for x, y in prof(1.02, x0 - .7)[1:]]; z.tube([(x, y, zc) for x, y in hr], .037, 'mat_rubber', 10)
            z.glass.append(('esc', [(x0 - .95, .14), (x0 - 1.03, .72), (x0 - 1.03, .9), (x0 - .93, .98)] + [(x, y) for x, y in prof(.98, x0 - .7)[1:]] + [(x1, 5.12)] + prof(.12)[::-1][1:-1], zc))
        und = [(x0 + 1.6, 0), (x1 - 1.2, 4.42), (x1, 4.42)]
        for (a, b), (c, d) in zip(und[:-1], und[1:]): z.quad((a, b, m - hw + .09), (c, d, m - hw + .09), (c, d, m + hw - .09), (a, b, m + hw - .09), 'mat_steel'); 
        # steps
        k = 25; run = Ln / k; iw = hw - .14
        z.box(x0 - .95, 0, m - iw, x0 + .02, .012, m + iw, 'mat_diamond', b=.004, skip='-y'); z.box(x1 - .02, 4.96, m - iw, x1 + .35, 5.012, m + iw, 'mat_diamond', b=.004, skip='-y')
        for i in range(k):
            a = x0 + i * run; h = (i + 1) * 5 / k
            z.box(a, h - .3, m - iw, a + run * 1.15, h - .001, m + iw, 'mat_darkmetal', b=.006, skip='-y+x+z-z', w=.8)
            z.box(a + .002, h - .003, m - iw + .02, a + .035, h + .002, m + iw - .02, 'mat_plastic_yellow', b=0, skip='-y', w=.3)
            for g in range(-2, 3): pass
        for sg in (-1, 1): z.strip([(x0 - .8, m + sg * (iw + .06)), (x0 + .2, m + sg * (iw + .06))]) if False else None
@zone
def concourse_f(z):
    y = 5.; void = sbox(-10, -6, 10, 6); G = 'mat_terrazzo_'; S = terrazzo(True)
    for x, c in ((-20, 'coral'), (1, 'teal'), (21, 'mauve')): S += [(circle(x, -12, 3.0, 56), G + 'mustard'), (circle(x, -12, 2.86, 56), G + c)]
    ri = sbox(-10.9, -6.9, 10.9, 6.9); S += [(ri, G + 'charcoal'), (ri.buffer(-.14, join_style=2), G + 'mustard'), (ri.buffer(-.28, join_style=2), G + 'teal')]; z.floor('mat_terrazzo_cream', S, minus=void)
    z.walls([(0, 4.4, 'mat_wall_cream')], sides=dict(e=[(0, 4.4, 'mat_wall_peach'), (0, 1.1, 'mat_wall_coral')], w=[(0, 4.4, 'mat_wall_peach'), (0, 1.1, 'mat_wall_coral')]), reveal='mat_travertine'); z.skirting('mat_travertine', .16, .025)
    # ceiling, skylight well
    top = 9.4; sky = sbox(-9, -5, 9, 5); hl = [sky]; tr = [(-29.2, -10.2, -16.2, -8.0), (-11.6, -10.3, 11.6, -8.4), (16.2, -10.2, 29.2, -8.0), (-29.2, 8.0, -16.2, 10.2), (-11.6, 8.4, 11.6, 10.3), (16.2, 8.0, 29.2, 10.2), (-29, -5.4, -23, 5.4), (23, -5.4, 29, 5.4)]
    for t in tr: z.cove(*t, top, 14 * ((t[2] - t[0]) + (t[3] - t[1])), color='#ffdcae'); hl.append(rrect(*t, .35, 5))
    z.ceil('mat_ceil_white', hl, shapes=[(rrect(*t, .35, 5).buffer(.3), 'mat_wall_peach') for t in tr] + [(sbox(-9.7, -5.7, 9.7, 5.7), 'mat_wall_teal'), (sbox(-9.35, -5.35, 9.35, 5.35), 'mat_wall_cream')])
    skylight(z, top)
    for x, zz in [(a, b) for a in (-13.4, 13.4) for b in (-11.1, 11.1)] + [(x, -11.2) for x in (-26, -20, -14.5, -3, 5, 17, 25)] + [(x, 11.1) for x in (2, 9, 13, 18, 24, 29)] + [(a, b) for a in (-20.4, 20.8) for b in (-4.4, 4.4)] + [(a, b) for a in (-11.8, 11.8) for b in (-3, 3)]: z.down(x, zz, power=32)
    # railings (gap at the escalators)
    z.railing([(10.12, -2.45), (10.12, 6.12), (-10.12, 6.12), (-10.12, -6.12), (10.12, -6.12), (10.12, -5.75)], y, glass=z.rail_glass)
    z.sweep([(-10.2, -6.2), (-10.2, 6.2), (10.2, 6.2), (10.2, -6.2)], y, [(.2, 0), (.2, .03), (.0, .03), (0, 0)][::-1], 'mat_travertine', closed=True) if False else None
    # fronts
    front(z, 'n', -31 + .12, -9, 'mat_wall_burgundy', bulk='mat_marble_black', pil='mat_mosaic_navy', dots='emi_bulb'); front(z, 'n', -9, 11, 'mat_plastic_teal', trim='mat_plastic_yellow', bulk='mat_mosaic_teal', pil='mat_mosaic_mustard', dots='emi_bulb'); front(z, 'n', 11, 31 - .12, 'mat_plastic_navy', trim='mat_plastic_purple', bulk='mat_plastic_black', pil='mat_tile_dark')
    e = z.edge('n')[0]
    with z.at(z.wallframe(e)):
        with z.at(T(-20, 0, 0)):   # cinema marquee
            z.extrude(rrect(-3.7, 3.28, 3.7, 4.28, .12), .15, .62, 'mat_plastic_red', bevel=.03)
            with z.at(T(0, 3.58, .62)): z.letters('STARLITE CINEMA', .42, 'emi_sign_yellow', 'mat_plastic_white', .09, weight=.22)
            for i in range(31):
                for yy in (3.36, 4.2): z.sphere(-3.55 + i * 7.1 / 30, yy, .63, .028, 'emi_bulb', 8, 5, w=.15)
            for s in (-1, 1): z.extrude(star(s * 4.6, 3.78, .4), .17, .25, 'emi_sign_yellow', 'mat_plastic_white', bevel=.015, wface=.3)
            z.light('area', (0, 3.25, .4), '#ffd590', 60, 'main', (6.6, .3), fixture=True)
        for q, i in ((-28.4, 3), (-26.4, 6), (-13.6, 3), (-11.6, 2)): z.poster(q, 1.05, 1.1, 1.65, i, 'mat_brass', lit=True)
        with z.at(T(1.0, 3.53, .17)): z.letters("PEEKY'S PLAYHOUSE", .52, 'emi_sign_yellow', 'mat_plastic_white', .13, weight=.27, jump=.05)
        for s in (-1, 1):
            with z.at(T(1 + s * 7.4, 3.78, .17)): z.extrude(circle(0, 0, .4, 32), 0, .09, 'emi_sign_yellow', 'mat_plastic_white', bevel=.02, wface=.3); 
            with z.at(T(1 + s * 7.4, 3.78, .26)): z.smile(.42, 'mat_plastic_black', 'mat_plastic_black', .015)
        with z.at(T(21.2, 3.5, .2)): z.neon('GALAXY ARCADE', .5, 'emi_sign_pink', slant=.15, gap=.32); 
        with z.at(T(21.2, 3.5, .17)): z.neonpath([(-3.4, -.02), (3.3, -.02)], 'emi_sign_teal', .014, .03); z.neonpath([(-4.35 + .42 * math.cos(t * math.pi / 12), .28 + .42 * math.sin(t * math.pi / 12)) for t in range(24)], 'emi_sign_teal', .016, .05, closed=True); z.neonpath([(-4.35 + .7 * math.cos(t * math.pi / 14) * .96 + .1 * math.sin(t * math.pi / 14), .28 + .16 * math.sin(t * math.pi / 14) + .2 * math.cos(t * math.pi / 14)) for t in range(28)], 'emi_sign_yellow', .012, .09, closed=True)
    e = z.edge('s')[0]
    with z.at(z.wallframe(e)):   # wall frame x = -layout x
        z.extrude(rrect(6.2, 3.68, 27.8, 4.24, .14), 0, .16, 'mat_wall_teal', bevel=.02); z.box(5.9, 3.6, -.1, 28.1, 3.68, .2, 'mat_brass', b=.012)
        with z.at(T(17, 3.76, .16)): z.letters('FOOD COURT', .4, 'emi_sign_white', 'mat_brass', .1, weight=.24, gap=.42)
        for q, c in ((10, 'coral'), (24, 'yellow')):
            with z.at(T(q, 3.96, .16)): z.smile(.3, 'emi_sign_' + ('orange' if c == 'coral' else c), 'mat_brass', .06)
        for q in (5.8, 28.2): z.box(q - .25, 0, 0, q + .25, 4.3, .22, 'mat_mosaic_teal', b=.02)
        with z.at(T(-2, 2.62, 0)): z.extrude(rrect(-.85, 0, .85, .36, .06), 0, .05, 'mat_plastic_navy', bevel=.01)
        with z.at(T(-2, 2.72, .05)): z.letters('SECURITY', .17, 'emi_sign_white', 'mat_plastic_white', .02, weight=.18)
        for q, i in ((-13.5, 5), (-15.6, 2), (-17.7, 6), (-22, 4), (-24.1, 7), (-26.2, 3)): z.poster(q, 1.05, 1.1, 1.65, i, 'mat_brass', lit=True)
        with z.at(T(-20, 0, 0)): pass
        o = L['windows']['w_sec']['rect']; z.extrude(sbox(-6.28, 1.02, -3.12, 2.28).difference(sbox(-6.2, 1.1, -3.2, 2.2)), -.1, .04, 'mat_steel', bevel=.008)
    z.camsign('s', 7.4, 1.0); z.cctv(7.4, 11.2); z.cctv(-12, 9); z.cctv(12, -10.8)
    for sd, col in (('e', 'teal'), ('w', 'coral')):
        with z.at(z.on(sd, 0)):
            for i in range(3): z.extrude(LineString([(q, 1.9 + i * .5 + .3 * math.sin(q * 1.1)) for q in np.arange(-10, 10.1, .3)]).buffer(.13), 0, .035, 'mat_plastic_' + ('teal', 'yellow', 'orange')[i], bevel=.012)
    for c in L['columns']:
        if c['storey'] == 'F': z.column(c['pos'][0], c['pos'][2], c['r'], tile_='mat_mosaic_mustard')
    lift_block(z, 'f')
    for i, (x, zz) in enumerate(((-29.3, -10.2), (29.3, -10.2), (29.3, 10.3), (-12.0, -7.6), (12.4, 7.4), (-12.0, 7.6), (22.4, 0))): z.planter(x, zz, .55, .5, 'mat_mosaic_' + ('teal' if i % 2 else 'coral'), 20 + i, kind=i % 2)
    # atrium banner: hanging smile disc + lettering, both sides
    for sg in (1, -1):
        with z.at(T(0, 8.2, 1.6 if sg > 0 else -1.6), RY(0 if sg > 0 else 180)): z.extrude(rrect(-5.2, -.95, 5.2, .95, .3), 0, .08, 'mat_plastic_teal', bevel=.02, back=True); 
        with z.at(T(0, 8.2, 1.68 if sg > 0 else -1.68), RY(0 if sg > 0 else 180)):
            with z.at(T(1.0, .2, 0)): z.letters("SMILE!", .56, 'emi_sign_yellow', 'mat_plastic_white', .09, weight=.25)
            with z.at(T(1.0, -.62, 0)): z.letters("YOU'RE AT MERRYFIELD!", .42, 'emi_sign_white', 'mat_plastic_white', .07, weight=.22)
            z.extrude(circle(-4.0, 0, .8, 40), 0, .06, 'mat_plastic_yellow', bevel=.015)
            with z.at(T(-4.0, 0, .06)): z.smile(.7, 'mat_plastic_black', 'mat_plastic_black', .02)
        for q in (-4.6, 4.6): z.tube([(q, 9.1, 1.64 * sg), (q, 10.9, 1.64 * sg)], .012, 'mat_steel', 6, w=.4)
    # emergency
    with z.at(z.on('s', 9)): z.exit_sign(0, 2.78, .06, 0, both=False)
    with z.at(z.on('w', 8.5)): z.exit_sign(0, 2.8, .06, 0, both=False)
    z.exit_sign(4.6, 9.0, 9.2, 90, hang=.12, arrow=1); z.exit_sign(-15.5, 9.0, 9.4, 90, hang=.12, arrow=-1); z.exit_sign(20, 9.0, -9.1, 90, hang=.12, arrow=1)
    for sd, v in (('s', 12), ('s', 30), ('w', -8), ('e', 6), ('s', -30.4)): z.emer_lamp(sd, v, 2.95)
    for sz in (-1, 1):
        z.strip([(-30.5, sz * 7.5), (30.5, sz * 7.5)])
        for x in (-20, 0, 20): z.light('area', (x, 5.03, sz * 7.3), '#d5e4ff', 5, 'emer', (14, .05), (0, 1, 0))
def skylight(z, top):
    """lightwell 18x10, glazed ridge roof with steel ribs. glass separate"""
    x0, z0, x1, z1 = -9, -5, 9, 5; H = 1.1; ring = [(x0, z0), (x0, z1), (x1, z1), (x1, z0)]
    z.sweep(ring, top, [(0, 0), (0, H)][::-1], 'mat_wall_cream', closed=True, mats=['mat_wall_cream']); z.sweep(ring, top, [(0, .0), (-.06, .0), (-.06, .1), (0, .1)], 'mat_brass', closed=True)
    # side faces must look inwards: sweep normal handling flips by profile; add ribs
    yb = top + H; ry = yb + 2.3; n = 9
    for i in range(n + 1):
        x = x0 + (x1 - x0) * i / n; w = .05
        for sg in (-1, 1): z.tube([(x, yb, sg * 5), (x, ry, 0)], .05, 'mat_metalpaint_cream', 8, caps=False)
    for zz, yy in ((0, ry), (-2.5, yb + 1.15), (2.5, yb + 1.15), (-5, yb), (5, yb)): z.tube([(x0, yy, zz), (x1, yy, zz)], .045 if zz else .08, 'mat_metalpaint_cream', 8, caps=False)
    for x in (x0, x1):
        z.add([[(x, yb, -5), (x, yb, 5), (x, ry, 0)] if x > 0 else [(x, yb, 5), (x, yb, -5), (x, ry, 0)]], 'mat_wall_cream', chart=True); z.add([[(x, yb, 5), (x, yb, -5), (x, ry, 0)] if x > 0 else [(x, yb, -5), (x, yb, 5), (x, ry, 0)]], 'mat_wall_cream', chart=True)
    for i in range(n): a, b = x0 + (x1 - x0) * i / n + .05, x0 + (x1 - x0) * (i + 1) / n - .05; z.sky_glass += [((a, yb, -5), (b, yb, -5), (b, ry, 0), (a, ry, 0)), ((a, yb, 5), (b, yb, 5), (b, ry, 0), (a, ry, 0))]
    # warm cove around the well (mains) ; moon + dusk
    for sg in (-1, 1): z.light('area', (0, top + .16, sg * 4.86), '#ffcf94', 210, 'main', (17, .08), (0, 1, -.35 * sg), u=(1, 0, 0)); z.box(-9, top + .08, sg * 4.99, 9, top + .12, sg * 4.8, 'mat_plastic_cream', b=.006); z.flat(sbox(-8.9, 4.83 * sg - .05, 8.9, 4.83 * sg + .05), '+y', top + .125, 'emi_cove', w=.1)
