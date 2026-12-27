"""Second wave: behind the shops. Shutter stand, engine starter, section console, TV carts, staff corridor, staff room, workshop, costume store, trailer, walkways, roof, and the objects of the eight deaths."""
from w2_tools import *
STL, GRY, BLK, YLW = H('metal', '8E9092', gloss=.55, rust=.3), H('paint', '6F7672', under='7E8082', chip=.55, gloss=.42, rust=.35), H('plastic', '1E1F20', gloss=.35, scuff=.4), H('paint', 'C49A2C', under='6A6256', chip=.7, gloss=.5, rust=.5)
RUB = H('rubber', '1B1B1C'); CAB = H('rubber', '141415', gloss=.3); BR = H('metal', BRASS, gloss=.6, tarnish=.5); CHR = H('metal', 'C2C5C7', gloss=.86, tarnish=.25)
def disc(p, x, y, z, r, art, face='-y', gloss=.6, wear=.1, seg=24):
    with p.at(x, y, z, **{'-y': {}, 'x': dict(rz=90), '-x': dict(rz=-90), 'y': dict(rz=180), 'z': dict(rx=-90)}[face]): vs = [(0, 0, 0)] + [(r * cos(2 * pi * i / seg), 0, r * sin(2 * pi * i / seg)) for i in range(seg)]; p.add(vs, [[0, 1 + i, 1 + (i + 1) % seg] for i in range(seg)], H('print', art, gloss=gloss, wear=wear, grime=.2), uv=[(.5, .5)] + [(.5 + .5 * cos(2 * pi * i / seg), .5 + .5 * sin(2 * pi * i / seg)) for i in range(seg)])
def gauge(p, x, y, z, r, art, deg, part, body=.03, bez=CHR):
    """round dial facing -y at depth y; the needle is a part that turns about the axis to the front (deg 0 = up, clockwise positive)"""
    p.lathe(x, y + body, z, [(r * 1.04, 0), (r * 1.04, body - .002), (r * 1.14, body - .001), (r * 1.15, body + .004), (r * 1.09, body + .008), (r * 1.00, body + .0085), (r * .985, body + .002)], bez, seg=32, axis='y'); disc(p, x, y - .0015, z, r, art)
    with p.part(part, (x, y - .0045, z)):
        a = rad(deg); d = Vector((sin(a), 0, cos(a))); s = Vector((cos(a), 0, -sin(a))); c = Vector((x, y - .0045, z)); w = r * .035; vs = [c - d * r * .22 - s * w * 1.6, c - d * r * .22 + s * w * 1.6, c + s * w * 1.2, c + d * r * .84, c - s * w * 1.2]; vs = [tuple(v) for v in vs]; p.add([v for v in vs] + [(v[0], v[1] + .001, v[2]) for v in vs], [[0, 1, 2, 4], [4, 2, 3], [5, 6, 1, 0], [6, 7, 2, 1], [7, 8, 3, 2], [8, 9, 4, 3], [9, 5, 0, 4]], H('plastic', '8E1F1A' if r > .05 else '17130F', gloss=.4)); p.lathe(x, y - .003, z, [(r * .085, 0), (r * .085, .004), (r * .05, .006), (0, .006)], BLK, seg=14, axis='y')
    with p.part('glass_' + part, (x, y - .008, z)): p.lathe(x, y, z, [(0, .0092), (r * .5, .0088), (r * .99, .0070)], 'mat_plastic_clear', seg=24, axis='y')
def lamp(p, x, y, z, r, mat, part, face='y'):
    with p.at(x, y, z): p.lathe(0, 0, 0, [(r * 1.5, 0), (r * 1.5, r * .5), (r * 1.25, r * .8), (r * 1.1, r * .8)], CHR, seg=18, axis=face)
    with p.part(part, (x, y, z)):
        with p.at(x, y, z): p.lathe(0, 0, 0, [(r * 1.1, r * .5), (r * 1.1, r * 1.1), (r * .9, r * 1.6), (r * .5, r * 1.95), (0, r * 2.05)], mat, seg=16, axis=face)
def button(p, x, y, z, r, col, part, h=None, ring=CHR):
    h = h or r * .6; p.lathe(x, y, z, [(r * 1.5, 0), (r * 1.5, r * .25), (r * 1.3, r * .5), (r * 1.08, r * .5), (r * 1.08, 0)], ring, seg=20, axis='y')
    with p.part(part, (x, y, z)): p.lathe(x, y, z, [(r, 0), (r, h), (r * .92, h + r * .14), (r * .5, h + r * .10), (0, h + r * .08)], H('plastic', col, gloss=.5, scuff=.6), seg=20, axis='y')
def castor(p, x, y, r=.05, rz=0, brake=False, z=0):
    with p.at(x, y, z, rz=rz):
        p.lathe(-r * .19, r * .30, r, [(0, 0), (r * .5, 0), (r * .86, 0), (r, r * .10), (r, r * .28), (r * .86, r * .38), (r * .5, r * .38), (0, r * .38)], RUB, seg=16, axis='x'); [p.prism(s * r * .30, r * .30, r, [(-r * .22, -r * .25), (r * .22, -r * .25), (r * .1, r * 1.15), (-r * .9, r * 1.15)], r * .07, STL, r=.0008, axis='x', seg=1) for s in (-1, 1)]; p.box(0, -r * .10, r * 2.12, r * 1.5, r * 1.5, r * .12, STL, r=.001); p.cyl(-r * .36, r * .30, r, r * .16, r * .72, STL, seg=8, axis='x', bev=0); p.lathe(0, -r * .1, r * 2.0, [(r * .5, 0), (r * .42, r * .13)], STL, seg=10)
def cablerun(p, pts, r=.004, mat=None, n=6, seg=8): p.tube(cr(pts, n), r, mat or CAB, seg=seg)
def yellow_tie(p, x, y, z, r, axis='z', turns=3):
    """cables bound with the seventh yellow"""
    for i in range(turns): d = (i - (turns - 1) / 2) * .0022; q = dict(x=(d, 0, 0), y=(0, d, 0), z=(0, 0, d))[axis]; p.torus(x + q[0], y + q[1], z + q[2], r, .0011, H('cloth', 'D9B23C', scale=.2, fade=.05, grime=.1), seg=12, sub=5, axis=axis)
    e = Vector((x, y - r, z)); p.tube(cr([e, e + Vector((.004, -.006, -.004)), e + Vector((.007, -.005, -.016)), e + Vector((.004, -.004, -.024))], 4), .0009, H('cloth', 'D9B23C', scale=.2, fade=.05, grime=.1), seg=4)
def tray(p, w, d, h, mat, t=.004, r=.012, x=0, y=0, z=0):
    """open sheet-metal tray"""
    plate(p, x, y, z, [rrect(w, d, r, 3)], t, mat, bev=.0012); plate(p, x, y, z + t * .5, [rrect(w, d, r, 3), rrect(w - 2 * t, d - 2 * t, max(.001, r - t), 3)], h - t * .5, mat, bev=.0012)

@hprop('shutter_stand', atlas='house', size=2048, kk=2.4, print_scale=2.0)
def _(p):
    """motor stand of the front shutter: chain guard, dial of 140 turns, hand shaft with cover, buttons on a lead"""
    G = H('paint', '5B6A62', under='7C7E80', chip=.65, gloss=.42, rust=.45); G2 = G + '|big=0.55'; w = 1.25
    for s in (-1, 1): p.box(s * .52, .02, 0, .07, .26, .014, G2, r=.003); p.box(s * .52, .06, .012, .055, .055, 1.50, G2, r=.004); p.prism(s * .52, .06, .014, [(-.12, 0), (-.0275, 0), (-.0275, .13)], .010, G2, r=.001, axis='x', seg=1); [p.lathe(s * .52 + q, -.075 + 0 * q, .014, [(.011, 0), (.011, .008), (.0065, .009), (.0065, .018), (0, .018)], STL, seg=6) for q in (-.020, .020)]
    p.box(0, .065, .62, w - .10, .030, .86, G + '|big=0.7', r=.004); p.box(0, .05, 1.478, w - .06, .075, .036, G2, r=.004); p.box(0, .05, .60, w - .06, .06, .036, G2, r=.004)
    # gear case with shaft, left of the middle
    gx, gz = -.30, 1.02; p.lathe(gx, .052, gz, [(.150, 0), (.150, .055), (.145, .062), (.060, .066), (.052, .078), (.048, .100), (.034, .102)], G, seg=36, axis='y'); [p.lathe(gx + .130 * cos(a), -.010, gz + .130 * sin(a), [(.0080, 0), (.0080, .0050), (.0050, .0058), (0, .0058)], STL, seg=6, axis='y') for a in np.linspace(.4, .4 + 2 * pi, 6, endpoint=False)]
    with p.part('shaft', (gx, -.05, gz)): p.lathe(gx, -.045, gz, [(.024, 0), (.024, .010), (.016, .012), (.016, .020), (0, .020)], STL, seg=22, axis='y'); p.box(gx, -.0855, gz - .0080, .016, .048, .016, H('metal', 'B0B2B4', gloss=.7, tarnish=.3), r=.0015); p.box(gx + .013, -.0600, gz - .003, .012, .006, .006, STL, r=.001)
    with p.part('cover', (gx - .040, -.052, gz + .044)): p.lathe(gx - .082, -.050, gz + .070, [(0, .046), (.030, .046), (.036, .040), (.037, .002), (.039, 0), (.034, .001), (.033, .038), (0, .042)], H('paint', '8E2C25', under='7C7E80', chip=.8, gloss=.5, rust=.4), seg=24, axis='y'); p.box(gx - .043, -.0525, gz + .040, .020, .004, .016, STL, r=.001)
    p.lathe(gx + .11, .048, gz - .105, [(.0, .070), (.030, .070), (.034, .066), (.034, .0)], STL, seg=18, axis='y')
    with p.part('clutch', (gx + .11, -.024, gz - .105)): p.tube(bend([(gx + .11, -.028, gz - .105), (gx + .11, -.040, gz - .105), (gx + .185, -.050, gz - .165)], .012, 4), .0065, STL, seg=10); p.ball(gx + .190, -.0505, gz - .169, .015, H('plastic', '8E1F1A', gloss=.55), seg=14, rings=8)
    gauge(p, .055, .012, 1.155, .098, 'w2l_dial140', -140, 'needle', body=.045)
    sticker(p, .055, .0490, .955, .170, .1115, 'w2l_wind', wear=.6, gloss=.5); sticker(p, .395, .0490, 1.375, .165, .118, 'w2l_danger', wear=.7, gloss=.45); sticker(p, .055, .0490, 1.375, .150, .028, 'w2l_gate', gloss=.4)
    # motor behind, chain guard going up, junction box opened and tied by somebody
    p.lathe(-.10, .125, .800, [(0, 0), (.040, 0), (.062, .012), (.066, .030), (.066, .230), (.062, .246), (.030, .262), (0, .262)], H('paint', '4C5A66', under='7C7E80', chip=.6, gloss=.4, rust=.4), seg=28, axis='x', fn=lambda a, i: 1 + (.05 * (1 if int(a / (2 * pi) * 28) % 2 else 0) if 2 < i < 5 else 0)); p.box(.06, .115, .60, .12, .09, .14, G, r=.004); p.box(gx, .105, 1.05, .15, .06, .43, G, r=.004)
    jx = .385; plate(p, jx, .030, 1.14, [rrect(.20, .26, .008, 3), rrect(.192, .252, .006, 3)], .075, H('plastic', 'A5A69E', gloss=.35), bev=.001, axis='y'); p.box(jx, .062, 1.012, .195, .004, .255, H('plastic', '8E8F88', gloss=.3), r=0)
    button(p, jx - .045, .058, 1.20, .0215, '2F6B45', 'btn_up', .010) if False else None
    for i, (c, n, t) in enumerate((('2E6B45', 'btn_up', 1.215), ('8A2A22', 'btn_down', 1.115))): button(p, jx - .048, .046, t, .0205, c, n, .016)
    plate(p, jx - .048, .050, 1.165, [rrect(.080, .235, .006, 3)], .006, H('paint', 'B4B5AD', chip=.4), bev=.001, axis='y'); sticker(p, jx - .048, .0466, 1.165, .044, .020, 'w2l_updown', gloss=.4) if False else None
    for t, a in ((1.262, (0, .82, 1, 1)), (1.066, (0, 0, 1, .18))): label(p, lambda u, v, t=t: (jx - .048 + .052 * (u - .5), .0464, t + .017 * (v - .5)), 1, 1, 'w2l_up' if t > 1.2 else 'w2l_down', gloss=.4)
    for i, c in enumerate(('7E2420', '1F1F22', 'C8B14A', '2E4E7A', '6A5236')): cablerun(p, [(jx + .010 + i * .009, .052, 1.262), (jx + .018 + i * .010, .030, 1.22 - i * .006), (jx + .040 + .003 * cos(i * 1.3), .016, 1.165), (jx + .030 + .008 * i, .034, 1.10), (jx + .012 + i * .014, .052, 1.040)], .0022, H('rubber', c, gloss=.35), seg=6)
    yellow_tie(p, jx + .040, .016, 1.166, .0085, 'z', 4)
    with p.part('jb_lid', (jx + .10, .0, 1.14)):
        with p.at(jx + .100, -.008, 1.14, rz=-118): plate(p, -.100, 0, 0, [rrect(.20, .26, .008, 3)], .010, H('plastic', 'A5A69E', gloss=.35), bev=.002, axis='y')
    lamp(p, jx, .046, 1.325, .009, 'emi_green', 'emi_ready'); cablerun(p, [(jx, .07, 1.01), (jx, .075, .80), (jx - .08, .10, .66), (.12, .115, .66)], .009); cablerun(p, [(jx + .05, .07, 1.01), (jx + .055, .08, .70), (.50, .115, .40), (.51, .118, .02)], .011)
    p.fx = [('hand', (gx, -.07, gz), .10, 1), ('hand', (jx - .048, .04, 1.16), .08, .9), ('hand', (gx + .19, -.05, gz - .17), .05, .8), ('scuff', 0, .16, 1), ('floor', .20, .7), ('drip', (gx, .0, gz - .12), .40, .03, '1C140C', .7), ('drip', (gx - .06, .04, gz - .14), .34, .02, '1C140C', .6), ('stain', (gx, .05, gz), .20, '4A3A28', .5), ('dust', .7)]; p.extra['shaft'] = [round(-gx, 3), gz, .1095]; p.extra['needle_deg'] = [-140, 140]; p.col(0, .02, 0, 1.25, .26, 1.52)
@hprop('engine_starter', atlas='house', size=2048, kk=2., print_scale=2.2)
def _(p):
    """starter panel of the big engine: fuel, pressure, and the lever that will not stay down by itself"""
    G = H('paint', '556058', under='7C7E80', chip=.65, gloss=.42, rust=.5); w, h, z0, d = .66, .78, .74, .15
    for s in (-1, 1): p.tube(bend([(s * .25, .02, .012), (s * .25, .02, 1.40)], .01), .024, G, seg=14); p.lathe(s * .25, .02, 0, [(.070, 0), (.070, .010), (.030, .013), (.0245, .030)], G, seg=20); [p.lathe(s * .25 + .052 * cos(a), .02 + .052 * sin(a), .010, [(.0085, 0), (.0085, .006), (0, .0062)], STL, seg=6) for a in (.8, 2.4, 3.9, 5.5)]
    p.tube([(-.25, .02, .30), (.25, .02, .30)], .016, G, seg=10); y = -d / 2; p.box(0, 0, z0, w, d, h, G, r=.008, seg=2); plate(p, 0, y - .001, z0 + h / 2, [rrect(w - .05, h - .05, .010, 3)], .006, H('paint', '4A544D', under='7C7E80', chip=.6, gloss=.45, rust=.35), bev=.0015, axis='y'); f = y - .004
    [screw(p, sx * (w / 2 - .042), f, z0 + h / 2 + sz * (h / 2 - .042), .0062, STL) for sx in (-1, 1) for sz in (-1, 1)]; p.prism(0, .0, z0 + h, [(-w / 2 - .02, 0), (w / 2 + .02, 0), (w / 2 + .02, .010), (-w / 2 - .02, .010)], d + .10, G, r=.002)
    gauge(p, -.185, f, z0 + .60, .066, 'w2l_fuel', -57, 'needle_fuel', body=.004); gauge(p, -.185, f, z0 + .42, .066, 'w2l_press8', -120, 'needle_pressure', body=.004)
    for i, z in enumerate((.655, .575, .495)): lamp(p, .055, f, z0 + z, .0125, 'emi_green', f'emi_{"abc"[i]}'); sticker(p, .190, f - .0004, z0 + z, .200, .0457, f'w2l_circ{i + 1}', gloss=.4, wear=.4)
    # starter: slotted guide, lever on a spring
    cx, cz = .10, z0 + .235; plate(p, cx, f - .003, cz, [rrect(.105, .300, .012, 3), rrect(.024, .215, .010, 4)], .008, STL, bev=.0012, axis='y'); p.box(cx, f + .001, cz - .115, .040, .002, .23, BLK, r=0); sticker(p, cx, f - .0076, cz - .1335, .062, .0232, 'w2l_start', gloss=.4)
    with p.part('starter', (cx, f + .060, cz)): p.tube([(cx, f + .055, cz), (cx, f - .030, cz + .062), (cx, f - .105, cz + .108)], [.0115, .0105, .0095], STL, seg=12); p.lathe(cx, 0, 0, [(0, 0)] * 0 or [(0, 0), (.001, .0001)], STL, seg=4) if False else None; q = Vector((cx, f - .105, cz + .108)); dd = Vector((0, -.075, .046)).normalized(); p.tube([q - dd * .008, q, q + dd * .012, q + dd * .045, q + dd * .070, q + dd * .080], [.0100, .0165, .0195, .0190, .0205, .0120], H('plastic', '7E211C', gloss=.5, scuff=.7), seg=18)
    p.tube([(cx + .0075 * cos(a), f - .012 - .0010 * 0, cz + .030 + 0 * a) for a in ()] or [(cx + .010 * cos(a), f - .016 + .010 * sin(a), cz + .012 - a * .0022) for a in np.linspace(0, 2 * pi * 8, 80)], .0016, STL, seg=5)
    with p.part('emergency', (.265, f, z0 + .235)): p.lathe(.265, f, z0 + .235, [(.014, 0), (.014, .018), (.027, .022), (.028, .032), (.022, .040), (0, .042)], H('plastic', '9A231C', gloss=.55, scuff=.5), seg=24, axis='y')
    p.lathe(.265, f + .0005, z0 + .235, [(.036, 0), (.036, .003), (.015, .0035)], YLW, seg=24, axis='y')
    with p.part('valve', (-.185, f, z0 + .195)): p.torus(-.185, f - .040, z0 + .195, .044, .0065, H('paint', 'A8322A', chip=.8, gloss=.5, rust=.4), seg=26, sub=8, axis='y'); [p.bar((-.185, f - .034, z0 + .195), (-.185 + .042 * cos(a), f - .040, z0 + .195 + .042 * sin(a)), .0042, H('paint', 'A8322A', chip=.8, gloss=.5, rust=.4), seg=7) for a in (.5, 2.6, 4.7)]; p.cyl(-.185, f, z0 + .195, .0095, .044, STL, seg=12, axis='y')
    p.lathe(-.185, f + .001, z0 + .195, [(.022, 0), (.022, .006), (.014, .012)], BR, seg=18, axis='y')
    for i, x in enumerate((-.26, -.20, .20, .27)): p.tube(bend([(x, .03, z0 + .01), (x, .03, z0 - .16 - .05 * i), (x + (.10 if x < 0 else -.10), .055, z0 - .30 - .05 * i), (x + (.10 if x < 0 else -.10), .058, .01)], .05, 5), (.011, .008, .013, .008)[i], CAB if i % 2 else H('metal', '8A6A44', gloss=.4, tarnish=.7), seg=10)
    p.fx = [('hand', (cx, f - .14, cz + .13), .08, 1), ('hand', (-.185, f - .04, z0 + .195), .07, .8), ('scuff', 0, .14, 1), ('floor', .22, .8), ('drip', (-.20, f, z0 + .17), .17, .02, '1C140C', .7), ('drip', (cx, f, z0 + .09), .10, .02, '1C140C', .5), ('stain', (.0, y, z0 + .02), .20, '3A2C1C', .5), ('dust', .7)]; p.extra['starter_deg'] = [0, 52]; p.extra['needles'] = dict(needle_fuel=[-60, 60], needle_pressure=[-120, 120], green=[30, 90]); p.col(0, .0, 0, .70, .25, 1.55)
@hprop('section_console', atlas='house', size=2048, kk=1.8, print_scale=2.0)
def _(p):
    """light sections of the house: two at a time and no more"""
    G = H('paint', '7B7F78', under='8B8D8E', chip=.45, gloss=.40, rust=.15); w = .92; p.prism(0, 0, 0, [(-.24, .06), (.24, .06), (.24, 1.06), (.13, 1.10), (-.20, .90), (-.24, .86)], w, G, r=.006, axis='x', seg=2); p.box(0, .02, 0, w - .06, .38, .065, BLK, r=.003)
    for q in (.30, .58): p.box(0, -.2405, q, w - .05, .004, .004, BLK, r=0)
    with p.part('door', (-w / 2 + .03, -.243, .45)): p.box(0, -.244, .10, w - .06, .008, .68, G, r=.003); p.box(w / 2 - .08, -.252, .42, .016, .012, .09, CHR, r=.004)
    # sloping desk: local frame, x across, y up the slope, z out of it
    a = math.degrees(math.atan2(.20, .33))
    with p.at(0, -.035, 1.000, rx=a):
        plate(p, 0, 0, .001, [rrect(w - .05, .345, .008, 3)], .005, H('paint', '3A3D3E', under='8B8D8E', chip=.4, gloss=.45), bev=.001)
        with p.at(0, 0, .0062): L = lambda x, y, ww, hh, art, **k: label(p, lambda u, v: (x + ww * (u - .5), y + hh * (v - .5), .0003), 1, 1, art, gloss=.42, **k); L(0, .145, .52, .065, 'w2l_sections'); [L(-.330 + i * .150, .092, .100, .0375, f'w2l_sec{i + 1}') for i in range(4)]; L(.345, .092, .105, .032, 'w2l_updown2'); L(-.255, -.140, .150, .0457, 'w2l_fusehere')
        for i in range(4):
            x = -.330 + i * .150; p.lathe(x, .004, .006, [(.0370, 0), (.0370, .0025), (.0300, .0045), (.022, .0045)], CHR, seg=26)
            with p.part(f'switch_{i + 1}', (x, .004, .008)):
                with p.at(x, .004, .010, rz=(-42, 42, 42, -42)[i]): p.lathe(0, 0, 0, [(.0225, 0), (.0225, .006), (.0195, .0085), (0, .0090)], BLK, seg=22); p.box(0, 0, .007, .0125, .046, .017, BLK, r=.004); p.box(0, .0175, .0235, .0022, .010, .0012, H('plastic', 'EDE8DA'), r=.0004)
        for i in range(4): x = -.330 + i * .150; lamp(p, x, .060, .006, .0068, 'emi_green' if i in (1, 2) else 'emi_red', f'emi_s{i + 1}', 'z')
    for n, dy, c in (('btn_up', .035, '2E6B45'), ('btn_down', -.045, '8A2A22')):
        with p.at(0, -.035, 1.000, rx=a):
            p.lathe(.345, dy, .006, [(.030, 0), (.030, .005), (.0255, .010), (.022, .010), (.022, 0)], CHR, seg=22)
            with p.part(n, (.345, dy, .006)): p.lathe(.345, dy, .006, [(.0205, 0), (.0205, .0125), (.0185, .0150), (0, .0145)], H('plastic', c, gloss=.5, scuff=.6), seg=20)
    with p.at(0, -.035, 1.000, rx=a):
        p.lathe(-.255, -.085, .006, [(.0225, 0), (.0225, .004), (.0165, .006), (.0165, .0)], BLK, seg=20)
        with p.part('fuse_cap', (-.255, -.085, .008)): p.lathe(-.255, -.085, .008, [(.0150, 0), (.0150, .016), (.0135, .0180), (0, .0180)], BLK, seg=20, fn=lambda t, i: 1 + (.06 * cos(t * 12) if i < 2 else 0)); p.box(-.255, -.085, .0255, .020, .0026, .0012, H('plastic', 'EDE8DA'), r=.0003)
        for i in range(10): p.box(.03 + i * .012, -.105, .0058, .005, .060, .0014, BLK, r=.0004, seg=1)
    p.fx = [('hand', (x, -.03, 1.02), .07, .7) for x in (-.33, -.18, -.03, .12)] + [('hand', (.345, -.04, 1.0), .08, .9), ('scuff', .05, .25, 1), ('floor', .16, .7), ('dust', .5), ('stain', (.10, -.10, .98), .05, '6A5236', .6)]; p.extra['switch_deg'] = [-42, 42]; p.col(0, 0, 0, w, .48, 1.08)
MATS['mat_tube_dark'] = M('0A0D0C', smooth=.94)
def tvset(p, z, col, W=.62, HH=.50, D=.46, deck=True):
    """glass-tube set with a deep back; screen_1 is a part of its own with uv 0..1"""
    K = H('plastic', col, gloss=.35, scuff=.4, grime=.6); yf = -D / 2; p.prism(0, yf + .055, z, [(-W / 2, .010), (-W / 2 + .010, 0), (W / 2 - .010, 0), (W / 2, .010), (W / 2 - .006, HH - .012), (W / 2 - .020, HH), (-W / 2 + .020, HH), (-W / 2 + .006, HH - .012)], .11, K, r=.006, seg=2)
    p.lathe(0, yf + .108, z + HH * .53, [(W * .66, 0), (W * .66, .06), (W * .62, .12), (W * .40, .25), (W * .32, .33), (W * .30, .335), (0, .335)], K, seg=4, a0=45, a1=405, axis='-y') if False else [p.add([(sx * (W / 2 - .02) * k, y, z + HH * .06 * (2 - k) + (HH * (.90 * k + .02 * (1 - k))) * t) for y, k in ((yf + .108, 1.), (yf + .20, .96), (yf + .33, .70), (yf + D, .56)) for sx, t in ((-1, 0), (1, 0), (1, 1), (-1, 1))], [[i * 4 + j, i * 4 + (j + 1) % 4, i * 4 + 4 + (j + 1) % 4, i * 4 + 4 + j] for i in range(3) for j in range(4)] + [[12, 13, 14, 15]], K)]
    sw, sh, sz = W - .105, HH - .135, z + .085; plate(p, 0, yf - .002, sz + sh / 2, [rrect(W - .03, HH - .06, .02, 4, 0, .012), rrect(sw, sh, .030, 6)], .012, H('plastic', '161718', gloss=.55, scuff=.4), bev=.003, axis='y', seg=2)
    with p.part('screen_1', (0, yf + .004, sz + sh / 2)): n, m = 12, 9; vs = [(sw * 1.02 * (i / n - .5), yf - .0012 - .012 * (1 - (2 * i / n - 1) ** 2) * (1 - .5 * (2 * j / m - 1) ** 2) * (1), sz + sh / 2 + sh * 1.02 * (j / m - .5)) for j in range(m + 1) for i in range(n + 1)]; p.add(vs, [[j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i] for j in range(m) for i in range(n)], 'mat_tube_dark', uv=[(i / n, j / m) for j in range(m + 1) for i in range(n + 1)])
    for i in range(7): p.box(-W / 2 + .06 + i * .030, yf - .003, z + .030, .021, .006, .010, H('plastic', '2A2B2C', gloss=.4), r=.0015, seg=1)
    with p.part('emi_led', (W / 2 - .055, yf - .003, z + .035)): p.cyl(W / 2 - .055, yf + .001, z + .035, .0032, .005, 'emi_red', seg=8, axis='y', bev=.001)
    for i in range(16): p.box(-W / 2 + .30 + i * .0115, yf - .0025, z + .026, .0060, .003, .018, BLK, r=0)
    for i in range(12): p.box(0, yf + .19 + i * .012, z + HH * .955 - .004 - i * .0045 * (i > 3) - .004 * max(0, i - 3), W * .5, .004, .003, BLK, r=0) if False else None
def tvcart(p, v):
    B, ex = v; C_ = H('paint', B['frame'], under='7C7E80', chip=.6, gloss=.45, rust=.3); w, d = .74, .54
    for z in (.135, .56, .94): tray(p, w, d, .026, C_, .003, .018, z=z); p.box(0, 0, z + .003, w - .012, d - .012, .004, H('rubber', '2A2A2A', gloss=.2), r=.001)
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (w / 2 - .016), sy * (d / 2 - .016), .125, .026, .026, .845, C_, r=.004); castor(p, sx * (w / 2 - .035), sy * (d / 2 - .035), .046, rz=B['rz'] + 40 * sx * sy)
    p.tube(bend([(-w / 2 + .02, d / 2 - .01, .90), (-w / 2 + .02, d / 2 + .06, .96), (w / 2 - .02, d / 2 + .06, .96), (w / 2 - .02, d / 2 - .01, .90)], .03, 4), .011, STL, seg=10)
    tvset(p, .970, B['tv']); S = H('cloth', B['strap'], scale=.5, gloss=.2)   # strap over the set
    for x in (.13,): p.tube(bend([(x, -.255, .962), (x, -.262, 1.478), (x, -.10, 1.4795), (x, .12, 1.415), (x, .262, 1.27), (x, .272, .965)], .018, 3), .0021, S, seg=5, sx=9.5, up=(0, 1, 0)); p.box(x, -.270, 1.20, .050, .010, .032, STL, r=.002)
    # recorder with fuse holder and sockets
    VC = H('plastic', B['vcr'], gloss=.35, scuff=.4); y = -.21; p.box(-.10, .0, .567, .43, .36, .098, VC, r=.005); p.box(-.10, y + .027, .572, .418, .006, .086, BLK, r=.002)
    with p.part('deck_slot', (-.17, y + .021, .640)): p.box(-.17, y + .023, .614, .205, .004, .030, H('plastic', '101112', gloss=.6), r=.001)
    with p.part('emi_clock', (.040, y + .0235, .628)): p.box(.040, y + .0235, .620, .060, .003, .016, 'emi_green', r=0, seg=1)
    [p.box(-.03 + i * .030, y + .021, .583, .022, .008, .012, H('plastic', '3A3C3E', gloss=.4), r=.002) for i in range(4)]
    p.box(.225, y + .14, .567, .115, .10, .115, H('paint', '9A9C92', chip=.5, gloss=.4), r=.004); p.lathe(.255, y + .091, .645, [(.017, 0), (.017, .004), (.0125, .006), (.0125, .001)], BLK, seg=18, axis='y')
    with p.part('fuse_cap', (.255, y + .088, .645)): p.lathe(.255, y + .088, .645, [(.0115, 0), (.0115, .014), (.0100, .016), (0, .016)], BLK, seg=16, axis='y', fn=lambda t, i: 1 + (.06 * cos(t * 10) if i < 2 else 0))
    label(p, lambda u, q: (.225 + .088 * (u - .5), y + .0893, .586 + .0268 * q), 1, 1, 'w2l_fusehere', gloss=.4); p.lathe(.200, y + .0905, .645, [(.019, 0), (.019, .003), (.016, .003), (.015, -.006), (0, -.006)], H('plastic', 'E0DCCE', gloss=.4), seg=20, axis='y'); [p.cyl(.200 + s * .0065, y + .098, .645, .0022, .004, 'H|plastic|0A0A0A|gloss=0.1', seg=8, axis='y', bev=0) for s in (-1, 1)]
    if ex == 'a':   # tapes stand on the lowest shelf, leads bundled
        for i in range(8): p.box(-.29 + i * .031, .02, .165, .0265, .19, .106, H('plastic', ('1B1C1D', '26282A', '1B1C1D', '3A2A22')[i % 4], gloss=.4), r=.002); p.box(-.29 + i * .031, -.0762, .182, .018, .001, .070, H('paper', ('E4DCC6', 'D9D2BA')[i % 2]), r=0)
        p.tube([(.19 + (.075 + .004 * sin(a * 3)) * cos(a), .02 + (.075 + .003 * cos(a * 5)) * sin(a), .170 + .0045 * a / 2) for a in np.linspace(0, 8 * pi, 90)], .0042, CAB, seg=6); yellow_tie(p, .19, -.055, .182, .017, 'x', 3)
    else: p.box(-.13, .0, .165, .40, .33, .16, H('card', '9C8058'), r=.003); p.box(-.13, .0, .325, .05, .335, .001, H('paper', 'CDB98A', gloss=.4), r=0); p.box(.20, -.02, .165, .16, .24, .09, H('plastic', '8A8C86', gloss=.3), r=.008); p.box(.20, -.02, .255, .155, .235, .006, H('plastic', '6E7070', gloss=.3), r=.002)
    cablerun(p, [(.08, .18, .60), (.16, .27, .62), (.27, .285, .82), (.12, .275, 1.03), (.02, .235, 1.10)], .0042); cablerun(p, [(.225, .02, .59), (.28, .20, .54), (.30, .295, .40), (.27, .31, .12), (.20, .34, .006), (.05, .37, .005), (-.10, .35, .005), (-.16, .40, .005)], .0046); p.box(-.175, .415, 0, .026, .040, .022, H('plastic', '1D1E1F'), r=.006)
    p.fx = [('hand', (0, d / 2 + .06, .96), .25, .9), ('scuff', .10, .17, 1), ('scuff', .54, .58, .7), ('dust', .7), ('hand', (.255, y + .08, .645), .05, .5), ('chip', (w / 2, -d / 2, .95), .06, 1)]; p.extra['socket'] = [-.2, .645, .12]; p.col(0, 0, 0, w, d, .97); p.col(0, .0, .97, .62, .46, .51)
@hprop('tv_cart_a', atlas='house', size=1024, kk=2., print_scale=1.6)
def _(p): tvcart(p, (dict(frame='3B4146', tv='2B2C2E', strap='5A4A2E', vcr='B9B5A6', rz=20), 'a'))
@hprop('tv_cart_b', atlas='house', size=1024, kk=2., print_scale=1.6)
def _(p): tvcart(p, (dict(frame='8A8676', tv='4A4640', strap='2E3A4A', vcr='2B2C2E', rz=-35), 'b'))
# ------------------------------------------------------------------ corridor
@hprop('timer_light', atlas='back', size=256, kk=1., wall=True, print_scale=1.6)
def _(p):
    """push button of the corridor light, 40 seconds"""
    E = H('plastic', 'D9D3C0', gloss=.45, yellow=.8); p.box(0, -.018, 0, .092, .036, .140, E, r=.006); p.box(0, -.0365, .010, .080, .004, .120, E, r=.003)
    label(p, lambda u, v: (.060 * (u - .5), -.0389, .068 + .058 * v), 1, 1, 'w2l_timer1', gloss=.35, wear=.5); label(p, lambda u, v: (.060 * (u - .5), -.0389, .014 + .014 * v), 1, 1, 'w2l_timer2', gloss=.35, wear=.5)
    p.lathe(0, -.038, .0475, [(.0195, 0), (.0195, .004), (.0165, .006), (.0160, .001)], CHR, seg=24, axis='y')
    with p.part('emi_button', (0, -.040, .0475)): p.lathe(0, -.039, .0475, [(.0155, 0), (.0155, .008), (.0135, .0105), (0, .0112)], 'emi_red', seg=20, axis='y')
    p.fx = [('hand', (0, -.04, .05), .035, 1), ('stain', (0, -.04, .05), .05, '8A745A', .8), ('dust', .4)]
@hprop('time_clock', atlas='house', size=1024, kk=1.6, wall=True, print_scale=1.7)
def _(p):
    """time recorder with a rack of cards beside it; all but one card were clocked out"""
    G = H('paint', '545A58', under='7C7E80', chip=.55, gloss=.45, rust=.2); cx = -.20; p.box(cx, -.085, .06, .30, .17, .36, G, r=.014, seg=3); p.prism(cx, -.085, 0, [(-.085, .0), (.085, .02), (.085, .062), (-.085, .062)], .26, G, r=.004, axis='x'); gauge(p, cx, -.171, .305, .092, 'w2l_clock', 112, 'hand_hour', body=.004)
    with p.part('hand_minute', (cx, -.177, .305)): a = rad(-162); d = Vector((sin(a), 0, cos(a))); s = Vector((cos(a), 0, -sin(a))); c = Vector((cx, -.1775, .305)); p.add([tuple(c - d * .015 - s * .002), tuple(c - d * .015 + s * .002), tuple(c + d * .080 + s * .001), tuple(c + d * .080 - s * .001)], [[0, 1, 2, 3], [3, 2, 1, 0]], H('plastic', '17130F'))
    label(p, lambda u, v: (cx + .200 * (u - .5), -.1708, .118 + .0625 * v), 1, 1, 'w2l_punch', gloss=.4, wear=.4); p.box(cx, -.168, .088, .105, .012, .018, BLK, r=.003); p.box(cx, -.1745, .0945, .092, .003, .005, 'H|plastic|050505|gloss=0.1', r=0)
    with p.part('lever', (cx + .15, -.09, .20)): p.tube(bend([(cx + .148, -.09, .20), (cx + .172, -.09, .20), (cx + .172, -.17, .235)], .01, 4), .0055, STL, seg=10); p.ball(cx + .172, -.175, .237, .012, BLK, seg=12, rings=8)
    rx = .17; W, HH = .30, .56; p.box(rx, -.012, -.05 + .05, W, .024, HH, G, r=.004); n = 0
    for c in range(2):
        for r in range(7):
            x, z = rx - .072 + c * .144, .030 + r * .072; p.prism(x, -.036, z, [(-.012, 0), (.012, 0), (.012, .055), (-.012, .040)], .118, G, r=.0015, axis='x', seg=1)
            if (r, c) not in ((2, 1), (5, 0), (6, 1)): h_ = .024 + .010 * p.rnd.random(); label(p, lambda u, v, x=x, z=z, h_=h_: (x + .088 * (u - .5), -.0330 + .002 * v, z + .034 + h_ * v + .0025 * (u - .5) * (n % 3 - 1)), 1, 1, 'w2l_cardtop', gloss=.15, wear=.2); n += 1
    label(p, lambda u, v: (rx + .20 * (u - .5), -.0245, .532 + .022 * v), 1, 1, 'w2l_inout', gloss=.4); p.fx = [('hand', (cx, -.17, .09), .06, 1), ('hand', (cx + .17, -.17, .235), .05, .8), ('dust', .7), ('chip', (cx - .15, -.17, .06), .04, 1)]
@hprop('cage_trolley', atlas='back', size=1024, kk=2.2)
def _(p):
    """roll cage of the back corridors: three sides of wire, a folding gate"""
    W = H('metal', '8A8C8E', gloss=.55, tarnish=.7, rust=.45); w, d, h = .76, .66, 1.72; z0 = .165
    for sx in (-1, 1):
        for sy in (-1, 1): p.tube([(sx * w / 2, sy * d / 2, z0 - .02), (sx * w / 2, sy * d / 2, h)], .0135, W, seg=10); castor(p, sx * (w / 2 - .05), sy * (d / 2 - .05), .062, rz=(30 if sx > 0 else 150) + 25 * sy)
    p.box(0, 0, z0 - .032, w, d, .020, W, r=.003); p.box(0, 0, z0 - .012, w - .02, d - .02, .012, H('wood', '8A6B48', axis='x', ring=60, wear=.9, grime=.9), r=.003)
    def side(a, b, zs=9, vs=7, r=.0031):
        a, b = Vector(a), Vector(b); [p.tube([a + Vector((0, 0, z)), b + Vector((0, 0, z))], r, W, seg=5, caps=False) for z in np.linspace(z0 + .03, h - .01, zs)]; [p.tube([a.lerp(b, k) + Vector((0, 0, z0)), a.lerp(b, k) + Vector((0, 0, h))], r, W, seg=5, caps=False) for k in np.linspace(0, 1, vs + 2)[1:-1]]
    side((-w / 2, -d / 2, 0), (-w / 2, d / 2, 0)); side((w / 2, -d / 2, 0), (w / 2, d / 2, 0)); side((-w / 2, d / 2, 0), (w / 2, d / 2, 0), vs=8)
    for s in ((-w / 2, d / 2, w / 2, d / 2), (-w / 2, -d / 2, -w / 2, d / 2), (w / 2, -d / 2, w / 2, d / 2)): p.tube([(s[0], s[1], h), (s[2], s[3], h)], .0115, W, seg=8)
    with p.part('gate', (-w / 2, -d / 2, .9)):
        with p.at(-w / 2, -d / 2, 0, rz=38): p.tube(bend([(.02, 0, .62), (w - .02, 0, .62), (w - .02, 0, 1.20), (.02, 0, 1.20), (.02, 0, .63)], .03, 4), .0085, W, seg=8); [p.tube([(.02 + (w - .04) * k, 0, .62), (.02 + (w - .04) * k, 0, 1.20)], .0031, W, seg=5) for k in np.linspace(0, 1, 8)[1:-1]]; [p.tube([(.0, 0, z), (.02, 0, z)], .010, W, seg=8) for z in (.70, 1.10)]; p.tube(bend([(w - .02, 0, .92), (w + .012, 0, .92), (w + .012, .02, .92)], .006, 3), .0055, W, seg=6)
    # what was left in it: two cartons, a coil of strapping, a folded blanket
    C_ = H('card', '9C8058'); p.box(-.13, .06, z0, .42, .44, .31, C_, r=.004); p.box(-.13, .06, z0 + .310, .055, .445, .001, H('paper', 'CDB98A', gloss=.4), r=0)
    with p.at(.20, .05, z0, rz=9): p.box(0, 0, 0, .25, .34, .22, H('card', '8E7450'), r=.004)
    with p.at(-.10, .05, z0 + .312, rz=-6): [p.box(.004 * (i % 2), 0, i * .021, .36 - .006 * i, .30, .022, H('cloth', ('5E6A72', '6A757C')[i % 2], scale=1.6, fade=.4), r=.010, seg=3) for i in range(4)]
    p.fx = [('hand', (s * w / 2, -d / 2, 1.15), .16, .9) for s in (-1, 1)] + [('scuff', .10, .22, 1), ('floor', .16, .6), ('dust', .6)]; p.col(0, 0, 0, .8, .7, .19); p.col(-w / 2, 0, .19, .04, .7, 1.55); p.col(w / 2, 0, .19, .04, .7, 1.55); p.col(0, d / 2, .19, .76, .04, 1.55)
@hprop('rolled_carpet', atlas='back', size=1024, kk=2.2)
def _(p):
    """remnant of the concourse carpet, tied with tape, one end flattened"""
    L, R = 2.96, .160; C_ = H('cloth', '7A3A3C', scale=2.6, weave=1.1, fade=.2, grime=.5); BK = H('cloth', '9A8A6C', scale=3.5, weave=1.4, fade=.25, grime=.8); n, m = 22, 36   # rolled pile inwards, as a fitter does: the jute back is outside
    def f(u, v): a = 2 * pi * v; x = L * (u - .5); r = R * (1 + .012 * sin(7 * u + 2 * a) + .02 * (u > .30) * (u < .34) * -1 - .035 * math.exp(-((u - .27) / .02) ** 2) - .035 * math.exp(-((u - .74) / .02) ** 2)); y, z = r * cos(a), r * sin(a); z = max(z, -.148); return (x, y * (1 + .10 * (1 - z / .16) * .3), z + .148 + .010 * sin(5 * u))
    p.grid(f, n, m, BK)
    e = lambda u, v: (L * (u - .5) * .999, -.02 - (R + .004) * math.cos(-.55 + .02 * sin(9 * u)) - .035 * v * (1 + .5 * sin(5 * u + 1)), .148 + (R + .004) * math.sin(-.55) - .055 * v * (1 - .3 * sin(4 * u)) )   # the loose edge has sprung open: pile shows
    p.grid(e, 26, 3, C_); p.grid(lambda u, v: tuple(np.array(e(u, 1 - v)) + (0, .004, .007)), 26, 3, BK)
    for s, mat in ((-1, C_), (1, C_)):   # rolled ends: a spiral you can see into
        T = 5.2; k = 120; pts = [(.018 + (R - .022) * (i / k) , 2 * pi * T * i / k) for i in range(k + 1)]
        for off, mt in ((0, BK), (.0085, C_)):
            vs = []; [vs.extend([(s * L / 2, (r + off) * cos(a), (r + off) * sin(a) * .97 + .150), (s * (L / 2 - .001 - .05 * 1), (r + off) * cos(a), (r + off) * sin(a) * .97 + .150)]) for r, a in pts]; fs = [[2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1] for i in range(k)]; p.add(vs, fs if (s > 0) == (off > 0) else [q[::-1] for q in fs], mt)
        vs = []; [vs.extend([(s * L / 2, r * cos(a), r * sin(a) * .97 + .150), (s * L / 2, (r + .0085) * cos(a), (r + .0085) * sin(a) * .97 + .150)]) for r, a in pts]; fs = [[2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2] for i in range(k)]; p.add(vs, fs if s > 0 else [q[::-1] for q in fs], H('cloth', '7E3A3C', scale=1.2))
    for u in (.27, .74): x = L * (u - .5); p.tube([(x, (R * .985) * cos(a), max(.0012, .150 + R * .985 * sin(a) + .010 * sin(5 * u))) for a in np.linspace(0, 2 * pi, 30, endpoint=False)], .0011, H('paper', 'B9A372', gloss=.45), seg=5, sx=20, closed=True)
    p.fx = [('floor', .06, .7), ('dust', .7), ('stain', (.6, -.1, .2), .30, '4A3A2A', .6), ('stain', (-1.3, 0, .1), .22, '5A4632', .7)]; p.col(0, 0, 0, L, .32, .30)
# ------------------------------------------------------------------ staff room, first aid
WOODT, MELA = H('wood', 'A57C4E', axis='x', ring=45, wear=.7, grime=.6), H('plastic', 'CBBF9F', gloss=.42, scuff=.7, yellow=.7, grime=.5)
@hprop('staff_table', atlas='back', size=1024, kk=2.4)
def _(p):
    """canteen table: laminate worn through where people sat"""
    p.box(0, 0, .722, 1.80, .90, .024, MELA, r=.003); p.tube([(u, v, .734) for u, v in rrect(1.802, .902, .012, 3)], .0135, H('rubber', '3A2E26', gloss=.35), seg=8, closed=True); S = H('paint', '4A4E50', under='8B8D8E', chip=.6, gloss=.4, rust=.3)
    for sx in (-1, 1):
        for sy in (-1, 1): p.tube([(sx * .82, sy * .37, .0), (sx * .80, sy * .35, .70)], .0165, S, seg=12); p.lathe(sx * .82, sy * .37, 0, [(.021, 0), (.022, .004), (.021, .030), (.0168, .034)], RUB, seg=12)
        p.box(sx * .80, 0, .665, .030, .70, .050, S, r=.003)
    for sy in (-1, 1): p.box(0, sy * .35, .665, 1.60, .024, .050, S, r=.003)
    p.fx = [('worn', (x, y, .746), .13, 'B08C62', .35) for x, y in ((-.52, -.33), (.42, -.35), (-.1, .36), (.62, .30))] + [('stain', (x, y, .746), r, 'A98A60', .4) for x, y, r in ((-.3, -.12, .045), (.18, .10, .045), (.55, -.05, .05), (-.62, .22, .04))] + [('scuff', 0, .10, 1), ('burn', (.30, -.12, .746), .012, .9), ('burn', (.33, -.09, .746), .009, .8)]; p.col(0, 0, .66, 1.8, .9, .09); [p.col(s * .81, 0, 0, .06, .8, .66) for s in (-1, 1)]
@hprop('fridge_staff', atlas='back', size=1024, kk=2.4, print_scale=2.)
def _(p):
    """old fridge of the staff room; door is a part, light inside"""
    G = H('paint', 'D5D0BE', under='8B8D8E', chip=.45, gloss=.62, rust=.5); I = H('plastic', 'DAD6C8', gloss=.5, yellow=.8, grime=.4); w, d, h = .68, .62, 1.74; zf = .44
    for a, b, c, dd, e, f in ((-w / 2 + .02, .02, .04, .04, d, h - .04), (w / 2 - .02, .02, .04, .04, d, h - .04)): p.box(a, b, c, dd, e, f, G, r=.010)
    p.box(0, .02 + d / 2 - .02, .04, w, .04, h - .04, G, r=.006); p.box(0, .02, h - .045, w, d, .045, G, r=.012); p.box(0, .02, .04, w, d, .05, G, r=.006); p.box(0, .05, .0, w - .08, d - .12, .045, BLK, r=.002); p.box(0, .02, 1.255, w - .06, d - .04, .05, I, r=.003)
    for x in (-1, 1): p.box(x * (w / 2 - .043), .02, .09, .006, d - .06, 1.62, I, r=0)
    p.box(0, .305, .09, w - .08, .006, 1.62, I, r=0)
    for z in (.42, .72, 1.00): [p.tube([(-w / 2 + .045, y, z), (w / 2 - .045, y, z)], .0022 if 0 < i < 11 else .0038, STL, seg=5) for i, y in enumerate(np.linspace(-.24, .27, 12))]
    p.box(-.15, .05, .425, .15, .14, .10, H('card', 'C7B48C'), r=.002); p.lathe(.12, .06, .725, [(0, 0), (.035, 0), (.036, .11), (.020, .15), (.018, .18), (0, .18)], H('plastic', '8A2E24', gloss=.6), seg=18); p.box(.16, .05, .09, .20, .30, .12, H('plastic', 'B7C4BE', gloss=.55), r=.01)
    with p.part('emi_light', (0, .29, 1.18)): p.box(0, .295, 1.16, .09, .02, .05, 'emi_warm', r=.006)
    for n, z0, hh in (('door', .055, 1.215), ('door_freezer', 1.285, .445)):
        with p.part(n, (w / 2, -d / 2 + .02, z0 + hh / 2)):
            p.box(0, -d / 2 - .005, z0, w, .055, hh, G, r=.014, seg=3); p.box(0, -d / 2 + .027, z0 + .02, w - .06, .014, hh - .04, I, r=.004); hx_ = -w / 2 + .055; hz = z0 + hh - .32 if n == 'door' else z0 + .06; p.tube(bend([(hx_, -d / 2 - .030, hz), (hx_, -d / 2 - .066, hz + .02), (hx_, -d / 2 - .066, hz + .22), (hx_, -d / 2 - .030, hz + .24)], .015, 4), .011, CHR, seg=10)
            if n == 'door':
                [p.box(0, -d / 2 + .060, z0 + q, w - .12, .07, .05, I, r=.006) for q in (.10, .45, .80)]; yy = -d / 2 - .0335
                with p.at(.06, yy, .98, ry=2.5): label(p, lambda u, v: (.21 * (u - .5), -.0006 - .004 * (v < .01) * abs(u - .5), .153 * (v - .5)), 4, 3, 'w2_rota', gloss=.12, wear=.1)
                with p.at(-.10, yy, .74, ry=-5): label(p, lambda u, v: (.12 * (u - .5), -.0006 - .008 * (1 - v) ** 3, .084 * (v - .5)), 4, 4, 'w2l_milk', gloss=.12, wear=.1)
                [p.lathe(x, yy, z, [(.010, 0), (.010, .004), (.007, .006), (0, .006)], H('plastic', c, gloss=.5), seg=14, axis='y') for x, z, c in ((.02, 1.045, '8A2A22'), (.10, 1.048, '2E4E7A'), (-.10, .775, 'C8B14A'), (.22, .60, '2E6B45'))]
    p.fx = [('hand', (-w / 2 + .05, -d / 2 - .05, 1.05), .16, 1), ('hand', (-w / 2 + .05, -d / 2 - .05, 1.40), .10, .8), ('scuff', .04, .20, .9), ('floor', .12, .5), ('stain', (0, -d / 2, .06), .20, '9A7A50', .5), ('drip', (.2, -d / 2 - .03, 1.28), .5, .02, '7A5A34', .5), ('dust', .7)]; p.col(0, 0, 0, .7, .7, h)
@hprop('first_aid_cabinet', atlas='back', size=512, kk=1.6, wall=True, print_scale=1.4)
def _(p):
    G = H('paint', 'E3DECF', under='8B8D8E', chip=.4, gloss=.6, rust=.35); w, h, d = .44, .50, .15; I = H('paint', 'CBC7BA', chip=.2, gloss=.4)
    plate(p, 0, -d / 2, h / 2, [rrect(w, h, .010, 3), rrect(w - .004, h - .004, .008, 3)], d, G, bev=.0009, axis='y'); p.box(0, -.002, .002, w - .004, .003, h - .004, I, r=0); [p.box(0, -d / 2 + .004, z, w - .006, d - .016, .003, I, r=0) for z in (.17, .33)]
    r = p.rnd
    for z in (.003, .173, .333):
        x = -.18
        while x < .17:
            k = r.random(); q = r.uniform(.03, .055)
            if k < .4: p.lathe(x + q / 2, -.05 - r.random() * .03, z, [(0, 0), (q / 2, 0), (q / 2, .06), (q * .22, .078), (q * .22, .090), (q * .30, .091), (q * .30, .108), (0, .108)], H('plastic', r.choice(('6A3A1C', 'D8D4C8', '6A3A1C')), gloss=.7, scuff=.1), seg=14)
            elif k < .75: p.box(x + q / 2, -.06, z, q, .06, r.uniform(.05, .11), H('card', r.choice(('E2DCC8', 'C9D2CE', 'D8C9A8'))), r=.0015)
            else: p.lathe(x + q / 2, -.055, z, [(.006, 0), (q / 2, 0), (q / 2, .05), (.006, .05)], H('cloth', 'E3DCCB', scale=.75, weave=1.2, fade=.2), seg=16)
            x += q + r.uniform(.012, .05)
    with p.part('door', (-w / 2, -d, h / 2)): plate(p, 0, -d - .008, h / 2, [rrect(w, h, .010, 3)], .018, G, bev=.002, axis='y', seg=2); label(p, lambda u, v: (.17 * (u - .5), -d - .0174, .21 + .17 * v), 1, 1, 'w2l_cross', gloss=.55, wear=.5); label(p, lambda u, v: (.24 * (u - .5), -d - .0174, .10 + .06 * v), 1, 1, 'w2l_firstaid', gloss=.55, wear=.5); p.lathe(w / 2 - .03, -d - .017, .25, [(.010, 0), (.010, .006), (.014, .010), (.012, .018), (0, .019)], CHR, seg=16, axis='y')
    p.fx = [('hand', (w / 2 - .03, -d - .02, .25), .06, 1), ('dust', .7), ('chip', (w / 2, -d, 0), .05, 1), ('drip', (-w / 2 + .01, -d - .01, .05), .05, .01, '6E4A2A', .5)]
@hprop('privacy_screen', atlas='back', size=512, kk=2.6)
def _(p):
    """three-leaf ward screen, cloth on wire"""
    T = H('paint', 'B9B8AC', under='8B8D8E', chip=.6, gloss=.5, rust=.4); C_ = H('cloth', '8FA39A', scale=2.2, fade=.5, grime=.6); w, h = .60, 1.70
    pts = [(-.90, .10), (-.32, -.06), (.26, .08), (.84, -.10)]
    for i in range(3):
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]; a = math.degrees(math.atan2(y1 - y0, x1 - x0)); L = math.hypot(x1 - x0, y1 - y0)
        with p.part(f'leaf_{i + 1}', (x0, y0, .9)):
            with p.at(x0, y0, 0, rz=a):
                p.tube(bend([(.012, 0, .06), (.012, 0, h), (L - .012, 0, h), (L - .012, 0, .06)], .06, 5), .0115, T, seg=10); p.tube([(.012, 0, .22), (L - .012, 0, .22)], .008, T, seg=8)
                for s in (1, -1): p.grid(lambda u, v: (.026 + (L - .052) * u, .0070 * sin(u * 34 + 3 * sin(v * 3 + i)) * (.35 + .65 * v) + .0008 * s, .235 + (h - .27) * v), 34, 8, C_, flip=s < 0)
                [p.tube([(.02, 0, z), (L - .02, 0, z)], .0026, STL, seg=5) for z in (.24, h - .035)]
                for x in (.012, L - .012): p.lathe(x, 0, .0, [(0, 0), (.016, .003), (.021, .014), (.020, .030), (.009, .040), (.009, .065)], RUB, seg=12)
    p.fx = [('hand', (.84, -.1, 1.2), .15, .8), ('stain', (.1, 0, .35), .25, '8A7A5A', .5), ('dust', .4), ('floor', .12, .6)]; p.col(0, 0, 0, 1.76, .20, 1.7)
# ------------------------------------------------------------------ workshop with laundry
@hprop('industrial_washer', atlas='back', size=1024, kk=2.4, print_scale=1.8)
def _(p):
    G = H('metal', 'A4A7A8', gloss=.58, tarnish=.5, brushed=.8, rust=.25); w, d, h = .90, .90, 1.42; R = .235; cz = .70; yf = -d / 2 + .02
    p.box(0, .02, .08, w, d - .04, h - .08, G, r=.012, seg=2); p.box(0, .03, 0, w - .06, d - .12, .09, H('paint', '3A3D3E', chip=.6), r=.004); p.box(0, yf - .004, h - .235, w - .03, .016, .20, H('paint', '2E4650', under='8B8D8E', chip=.4, gloss=.5), r=.004); p.box(0, yf - .002, .30, w - .05, .004, .004, BLK, r=0)
    p.lathe(0, yf + .006, cz, [(R + .075, 0), (R + .075, .008), (R + .060, .018), (R + .030, .022), (R + .022, .010), (R + .020, -.10)], CHR, seg=48, axis='y'); p.lathe(0, yf + .10, cz, [(R + .02, .0), (R + .02, -.34), (0, -.34)], H('metal', '9A9DA0', gloss=.7, tarnish=.3), seg=40, axis='y'); [p.lathe(rr * cos(a), yf + .435, cz + rr * sin(a), [(.009, 0), (0, .0005)], BLK, seg=6, axis='y') for rr, n in ((.07, 8), (.13, 14), (.19, 20)) for a in np.linspace(0, 2 * pi, n, endpoint=False)]
    [p.prism(0, yf + .27, cz, [(-.03, R + .018), (.03, R + .018), (.0, R - .045)], .30, H('metal', '9A9DA0', gloss=.7), r=.004, axis='y') if k == 0 else None for k in range(1)]
    with p.part('door', (-R - .070, yf - .03, cz)):
        p.lathe(0, yf - .016, cz, [(R - .050, .000), (R + .036, .000), (R + .044, .008), (R + .040, .024), (R + .012, .034), (R - .030, .030), (R - .052, .014), (R - .052, .0)], CHR, seg=48, axis='y')
        with p.part('door_glass', (-R - .070, yf - .03, cz)): p.lathe(0, yf - .010, cz, [(0, -.050), (R * .55, -.040), (R - .055, .004)], 'mat_clear_smoke', seg=32, axis='y')
        p.box(-R - .062, yf - .034, cz - .06, .05, .030, .12, CHR, r=.006); p.tube(bend([(R + .030, yf - .030, cz - .07), (R + .050, yf - .070, cz - .06), (R + .050, yf - .070, cz + .06), (R + .030, yf - .030, cz + .07)], .02, 4), .0105, H('plastic', '1E1F20', gloss=.4), seg=10)
    label(p, lambda u, v: (-.27 + .22 * (u - .5), yf - .0125, h - .19 + .11 * v), 1, 1, 'w2l_wash', gloss=.4)
    with p.part('knob', (.05, yf - .012, h - .135)): p.lathe(.05, yf - .012, h - .135, [(.036, 0), (.036, .004), (.026, .006), (.024, .024), (0, .025)], BLK, seg=26, axis='y'); p.box(.05, yf - .040, h - .135 - .004, .006, .008, .030, H('plastic', 'E8E2D0'), r=.001)
    [button(p, .17 + i * .055, yf - .012, h - .135, .014, c, f'btn_{i + 1}') for i, c in enumerate(('2E6B45', 'B9B5A6', '8A2A22'))]; lamp(p, .35, yf - .012, h - .135, .009, 'emi_red', 'emi_run')
    p.box(.28, yf - .002, .13, .24, .012, .13, G, r=.003); [p.box(.28, yf - .009, .15 + i * .018, .18, .004, .006, BLK, r=.001, seg=1) for i in range(5)]
    p.fx = [('drip', (x, yf - .02, cz - R - .02), .34, .03, '6E5A3E', .55) for x in (-.05, .06)] + [('hand', (R + .05, yf - .07, cz), .10, .9), ('hand', (.05, yf, h - .13), .08, .6), ('scuff', .05, .22, 1), ('floor', .20, .7), ('dust', .7)]; p.col(0, 0, 0, .9, .95, 1.42)
@hprop('laundry_hamper', atlas='back', size=1024, kk=2.2, print_scale=1.5)
def _(p):
    """canvas truck on castors; somebody could hide in it"""
    C_ = H('cloth', 'A79A78', scale=2.4, weave=1.3, fade=.4, grime=.8); w, d, z0, h = .90, .60, .17, .93; W = H('wood', '8A6B48', axis='x', ring=60, wear=.8, grime=.8)
    p.box(0, 0, .125, w - .06, d - .06, .030, W, r=.004); [castor(p, sx * (w / 2 - .09), sy * (d / 2 - .08), .058, rz=35 * sx + 80 * sy) for sx in (-1, 1) for sy in (-1, 1)]; O = rrect(1, 1, .16, 5); n = len(O)
    def wall(inn): 
        rows = []
        for j in range(11): t = j / 10; k = 1 - (.012 if inn else 0); bul = .030 * sin(pi * t) ** .8; W2, D2 = (w - .08 + .08 * t + 2 * bul) * k, (d - .08 + .08 * t + 2 * bul) * k; rows.append([(u * W2 + .006 * sin(v * 30 + 5 * t), v * D2 + .006 * sin(u * 26 + 4 * t), z0 + (h - z0) * t + (.006 if inn else 0) - .012 * (t > .95) * abs(sin(u * 5))) for u, v in O])
        return rows
    for inn in (False, True):
        R_ = wall(inn); vs = [q for r in R_ for q in r]; fs = [[j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i] for j in range(10) for i in range(n)]; p.add(vs, [f[::-1] for f in fs] if inn else fs, C_)
    p.tube([(u * (w + .004), v * (d + .004), h - .012 * abs(sin(u * 5))) for u, v in O], .0165, H('leather', '6E4A2E', gloss=.4), seg=8, closed=True); p.grid(lambda u, v: (.84 * (u - .5), .54 * (v - .5), .42 + .07 * sin(u * 7) * sin(v * 5 + 1) + .05 * sin(u * 17 + v * 9) + .10 * (1 - (2 * u - 1) ** 2) * (1 - (2 * v - 1) ** 2)), 22, 16, H('cloth', 'CFC8B6', scale=2, fade=.3, grime=.4))
    p.grid(lambda u, v: (.30 + .38 * (u - .5) + .03 * sin(v * 6), -.05 + .40 * (v - .5) + .03 * sin(u * 5), .515 + .05 * sin(u * 9 + 1) * sin(v * 7) + .03 * sin(v * 15)), 14, 12, H('cloth', '7E3A3C', scale=1.6, fade=.4)); label(p, lambda u, v: (.34 * (u - .5), -(d / 2 + .008 + .027 * sin(pi * (.42 + .22 * v)) ** .8) + .008 * 0, .50 + .10 * v), 6, 3, 'w2l_laundry', gloss=.08, wear=.6)
    for s in (-1, 1): p.tube(cr([(s * (w / 2 + .012), -.09, h - .06), (s * (w / 2 + .045), -.05, h - .10), (s * (w / 2 + .045), .05, h - .10), (s * (w / 2 + .012), .09, h - .06)], 4), .010, H('cloth', '8A7A5A', scale=.7), seg=7)
    p.fx = [('hand', (s * .45, 0, .85), .16, .9) for s in (-1, 1)] + [('floor', .30, .6), ('scuff', .1, .3, .6), ('stain', (.2, -.3, .36), .15, '8A7450', .40), ('stain', (-.35, -.3, .7), .10, '8F7C58', .35)]; p.col(0, -d / 2, .1, w, .04, .83); p.col(0, d / 2, .1, w, .04, .83); p.col(-w / 2, 0, .1, .04, d, .83); p.col(w / 2, 0, .1, .04, d, .83); p.col(0, 0, .1, w, d, .10)
@hprop('sewing_table', atlas='house', size=1024, kk=1.7, print_scale=1.5)
def _(p):
    """treadle table with an old machine; yellow thread still in the needle"""
    T = H('wood', '8E623A', dark='3E2414', axis='x', ring=70, gloss=.5, wear=.7, grime=.6); I_ = H('paint', '1E1F20', under='7A6A5A', chip=.5, gloss=.45, rust=.5); w, d = 1.18, .52; zt = .745; p.box(0, 0, zt - .026, w, d, .026, T, r=.006); p.box(0, 0, zt - .11, w - .10, d - .08, .085, T, r=.004)
    for s in (-1, 1): p.box(s * .43, -d / 2 + .035, zt - .100, .20, .012, .070, T, r=.003); p.ball(s * .43, -d / 2 + .024, zt - .065, .010, BR, seg=12, rings=8)
    for s in (-1, 1):   # cast-iron sides
        X = s * .47; p.tube(bend([(X, -.20, .02), (X, -.07, .30), (X, -.17, zt - .10)], .10, 6), .013, I_, seg=8); p.tube(bend([(X, .20, .02), (X, .07, .30), (X, .17, zt - .10)], .10, 6), .013, I_, seg=8); p.tube([(X, -.225, .018), (X, .225, .018)], .016, I_, seg=8); p.torus(X, 0, .47, .075, .008, I_, seg=20, sub=6, axis='x'); p.tube([(X, -.16, .60), (X, .16, .60)], .009, I_, seg=6); [p.lathe(X, q, 0, [(.014, 0), (.018, .010), (.010, .020)], I_, seg=10) for q in (-.215, .215)]
    p.tube([(-.47, .06, .30), (.47, .06, .30)], .010, I_, seg=8); 
    p.tube([(-.47, -.01, .083), (.47, -.01, .083)], .008, I_, seg=8); [p.tube([(q, -.01, .018), (q, -.01, .095)], .011, I_, seg=8) for q in (-.47, .47)]
    with p.part('treadle', (0, 0, .085)): p.box(0, -.01, .075, .40, .26, .014, I_, r=.004); [p.box(-.17 + i * .0425, -.01, .088, .012, .22, .006, I_, r=.002, seg=1) for i in range(9)]
    with p.part('wheel', (.38, .13, .30)): p.torus(.38, .13, .30, .155, .010, I_, seg=36, sub=7, axis='x'); [p.bar((.38, .13, .30), (.38, .13 + .15 * cos(a), .30 + .15 * sin(a)), .006, I_, seg=6) for a in np.linspace(0, 2 * pi, 5, endpoint=False)]; p.cyl(.365, .13, .30, .018, .03, I_, seg=12, axis='x')
    # the machine
    K = H('paint', '16181A', under='A9A08C', chip=.45, gloss=.78, rust=.1, grime=.4); z = zt; p.box(.02, .03, z, .40, .18, .020, K, r=.006); p.prism(.02, .03, z + .02, [(-.19, 0), (.19, 0), (.17, .022), (-.17, .022)], .165, K, r=.005)
    arm = [(.165, z + .04), (.165, z + .16), (.150, z + .215), (.095, z + .245), (.0, z + .240), (-.10, z + .232), (-.140, z + .235)]; p.tube(cr([(x, .03, zz) for x, zz in arm], 5), [.040 - .012 * min(1, i / 9) + .006 * (i > 24) for i in range(31)], K, seg=16, sx=.78); p.box(-.150, .03, z + .125, .050, .062, .135, K, r=.014, seg=3)
    p.cyl(-.150, .03, z + .062, .0045, .07, CHR, seg=10); p.tube([(-.150, .03, z + .064), (-.150, .03, z + .030)], [.0014, .0005], CHR, seg=6); p.box(-.150, .018, z + .042, .012, .030, .003, CHR, r=.001); p.cyl(-.138, .040, z + .044, .003, .085, CHR, seg=8); p.box(-.150, .03, z + .042, .075, .085, .0014, CHR, r=.0004)
    with p.part('handwheel', (.225, .03, z + .215)): p.lathe(.200, .03, z + .215, [(.020, 0), (.052, .002), (.060, .006), (.060, .018), (.052, .022), (.030, .016), (.018, .022), (.018, .032), (0, .033)], K, seg=30, axis='x'); p.lathe(.214, .03, z + .215, [(.0602, -.004), (.0610, .0), (.0602, .004)], CHR, seg=30, axis='x')
    with p.at(.09, .03, z + .262): spool(p, 0, 0, 0, 'D9B23C', .8, lie=False)
    p.tube([(.09, .017, z + .278), (.02, .012, z + .268), (-.10, .005, z + .262), (-.146, -.004, z + .235), (-.150, -.003, z + .15), (-.150, .028, z + .055), (-.1495, .0285, z + .034), (-.165, .06, z + .026), (-.22, .13, z + .023)], .00055, H('cloth', 'D9B23C', scale=.2, grime=.1), seg=4); label(p, lambda u, v: (.022 + .115 * (u - .5), .0010 - .0 + .004 * abs(u - .5), z + .222 + .030 * v), 4, 1, 'w2l_model', gloss=.7, wear=.5) if False else None
    for s in (1, -1): p.grid(lambda u, v: (-.32 + .36 * u, -.10 + .30 * v + .02 * sin(u * 5), z + .0225 + .0006 * s + .012 * (1 - sst(.0, .25, np.array(u))) * -1.6 + .008 * sin(u * 9 + v * 4) * (abs(u - .47) > .16) + (-.0 if u > .1 else 0)), 20, 12, H('fur', 'C29A38', bald=.25, scale=.7) if s > 0 else H('cloth', 'A98C4A'), flip=s < 0)
    p.fx = [('hand', (.225, .03, z + .215), .07, 1), ('hand', (-.15, .03, z + .20), .06, .5), ('worn', (-.05, -.24, zt), .16, 'A67C4C', .5), ('scuff', 0, .10, .8), ('dust', .45), ('hand', (0, -.26, zt), .20, .8)]; p.col(0, 0, 0, w, d, zt); p.col(.02, .03, zt, .42, .18, .27)
@hprop('steam_press', atlas='back', size=1024, kk=2.2, print_scale=1.4)
def _(p):
    """laundry press; head is a part that comes down"""
    G = H('paint', '5F7470', under='7C7E80', chip=.6, gloss=.45, rust=.4); C_ = H('cloth', 'C9BD9E', scale=1.6, fade=.2, grime=.7); buck = lambda sc, zz, t, mat, up: plate(p, 0, 0, zz, [[(x * sc, y * sc) for x, y in ([(cos(a) * .50 - .05, sin(a) * .19 - .10) for a in np.linspace(pi / 2, 3 * pi / 2, 12)] + [(.40, -.235), (.545, -.18), (.56, -.10), (.545, -.02), (.40, .035)])]], t, mat, bev=.012, seg=3)
    p.box(.02, .05, 0, .72, .52, .05, G, r=.008); p.box(.02, .08, .04, .50, .34, .74, G, r=.02, seg=3); p.box(.02, -.092, .16, .40, .010, .44, G, r=.004); [p.box(.02, -.098, .22 + i * .03, .28, .004, .012, BLK, r=.001, seg=1) for i in range(5)]
    buck(1., .800, .045, G, 0); buck(.985, .842, .030, C_, 0); p.box(.02, .22, .70, .20, .12, .42, G, r=.02, seg=3)
    with p.part('head', (.02, .24, 1.06)):
        with p.at(.02, .24, 1.06, rx=-34):
            with p.at(-.02, -.24, -1.06): p.box(.02, .10, 1.02, .13, .40, .085, G, r=.02, seg=3); buck(1., .962, .058, G, 0); buck(.99, .952, .012, STL, 0); p.tube(bend([(-.22, -.26, .99), (-.22, -.36, 1.00), (.30, -.36, 1.00), (.30, -.26, .99)], .03, 4), .013, CHR, seg=10); p.tube([(-.14, -.36, 1.0), (.22, -.36, 1.0)], .0175, H('plastic', '1E1F20', gloss=.35), seg=12)
    for s in (-1, 1): 
        with p.part('pedal_l' if s < 0 else 'pedal_r', (s * .16, .1, .10)): p.tube(bend([(s * .16, .10, .10), (s * .16, -.24, .13), (s * .16, -.30, .10)], .05, 3), .014, STL, seg=8); p.box(s * .16, -.32, .085, .15, .09, .014, H('rubber', '232323'), r=.004)
    p.tube(cr([(.30, .20, .40), (.42, .26, .55), (.44, .28, .90), (.30, .30, 1.12), (.12, .30, 1.14)], 5), .013, H('cloth', '8A8578', scale=.8), seg=9); gauge(p, .22, -.100, .66, .036, 'w2l_press8', -120, 'needle', body=.004)
    p.fx = [('hand', (.04, -.36, 1.2), .30, 1), ('scuff', .03, .20, 1), ('floor', .18, .6), ('stain', (-.1, -.1, .87), .22, '9A7A50', .6), ('burn', (.25, -.12, .872), .035, .5), ('dust', .5)]; p.col(0, 0, 0, 1.1, .60, .87); p.col(.02, .1, .87, 1.0, .45, .33)
# ------------------------------------------------------------------ costume store and trailer
def limp_suit(p, x, col, seed, L=1.0):
    """an old walk-around suit on its hanger, no head: the foam body fallen in, sleeves and legs hanging"""
    r = random.Random(seed); F = H('fur', col, bald=.25 + .2 * r.random(), scale=1.4, grime=.8); z0 = 1.60; w = .235 * (1 + .06 * r.uniform(-1, 1)); tw = r.uniform(-8, 8)
    with p.at(x, 0, 0, rz=tw):
        prof = [(.0, .062, .5), (.03, .135, .62), (.07, .205, .74), (.16, w, .85), (.32, w * 1.02, 1.0), (.52, w * 1.10, 1.1), (.68, w * 1.10, 1.08), (.78, w * .98, .96), (.84, w * .80, .8)]; n = 18; rows = []
        for i, (dz, ww, dd) in enumerate(prof): rows.append([(ww * cos(a) * (1 + .03 * sin(3 * a + seed)), .105 * dd * sin(a) * (1 + .22 * sin(4 * a + dz * 9 + seed) * min(1, dz * 3)) + .012 * sin(dz * 7 + seed), z0 - dz * L) for a in np.linspace(0, 2 * pi, n, endpoint=False)])
        vs = [q for R_ in rows for q in R_]; fs = [[(j + 1) * n + i, (j + 1) * n + (i + 1) % n, j * n + (i + 1) % n, j * n + i] for j in range(len(rows) - 1) for i in range(n)]; fs.append([(len(rows) - 1) * n + i for i in range(n)][::-1]); p.add(vs, fs, F); p.lathe(0, .004, z0 - .004, [(.055, .012), (.066, .0), (.070, -.02)], H('cloth', '4A3A24', scale=.8), seg=18, sq=.55)
        p.lathe(0, 0, z0 - .012, [(.052, 0), (0, .001)], H('foam', '3A2E1C', cell=.7), seg=16, sq=.5)
        for s in (-1, 1):
            k = r.uniform(.9, 1.06); q = cr([(s * .16, 0, z0 - .075), (s * .235, .0, z0 - .16), (s * (.262 + .02 * r.random()), -.01, z0 - .36), (s * (.268 + .02 * r.random()), -.02 - .02 * r.random(), z0 - .60 * k), (s * .262, -.03, z0 - .74 * k)], 2); p.tube(q, [.060 + .008 * sin(i * 1.9 + seed) - .0006 * i for i in range(len(q))], F, seg=8, sx=.72); e = q[-1]; p.ball(e.x, e.y - .004, e.z - .045, .062, F, sc=(.80, .62, 1.10), seg=8, rings=5); p.ball(e.x - s * .040, e.y - .012, e.z - .022, .026, F, sc=(.8, .8, 1.3), seg=6, rings=3)
            q = cr([(s * .105, .0, z0 - .80 * L), (s * .118, -.006, z0 - .96), (s * .120, .012 * r.uniform(-1, 1), z0 - 1.14), (s * (.118 + .01 * r.random()), -.004, z0 - 1.32)], 3); p.tube(q, [.092 + .010 * sin(i * 1.3 + seed) - .002 * i for i in range(len(q))], F, seg=10, sx=.78)
        for i in range(5): zz = z0 - .12 - i * .115; p.box(0, .101 + .006 * sin(i) + .010 * min(1, i / 3), zz, .016, .006, .009, BR, r=0)   # hooks down the back
    hanger(p, x, tw)
def hanger(p, x, tw=0, z=1.60, w=.20, col='9A7448'):
    with p.at(x, 0, z, rz=tw): p.tube(cr([(-w, 0, -.075), (-w * .55, 0, -.025), (0, 0, .002), (w * .55, 0, -.025), (w, 0, -.075)], 2), .0095, H('wood', col, axis='x', ring=160, wear=.6), seg=7, sx=.7); p.tube([(0, 0, .0), (0, 0, .055)] + [(.0225 * (1 - cos(a)) - .0, 0, .060 + .0235 * sin(a) * 1.0 + .012) for a in np.linspace(.3, pi + .7, 8)], .0021, STL, seg=5)
def rail(p, w, z, d=.50, col=None):
    C_ = col or CHR; p.tube([(-w / 2, 0, z), (w / 2, 0, z)], .0150, C_, seg=12)
    for s in (-1, 1): p.tube([(s * (w / 2 - .02), 0, .13), (s * (w / 2 - .02), 0, z + .02)], .0165, C_, seg=12); p.ball(s * (w / 2 - .02), 0, z + .022, .021, C_, seg=12, rings=6); p.box(s * (w / 2 - .02), 0, .105, .045, d, .030, C_, r=.004); [castor(p, s * (w / 2 - .02), q * (d / 2 - .035), .046, rz=50 * s + 30 * q) for q in (-1, 1)]
    p.tube([(-w / 2 + .02, 0, .125), (w / 2 - .02, 0, .125)], .0125, C_, seg=10)
@hprop('rail_suits', atlas='store', size=1024, kk=2.4)
def _(p):
    """costume store: six old suits, a free hanger, and the camera on the eighth"""
    w = 2.60; rail(p, w, 1.668); X = [-1.10 + i * .335 for i in range(6)]
    for i, (x, c) in enumerate(zip(X, ('B78E32', 'C19A3C', 'A98430', 'B99444', 'AD8A3A', 'C4A04A'))):
        with p.part(f'suit_{i + 1}', (x, 0, 1.668)):
            with p.at(0, 0, 0): old = p.M; p.M = p.M @ Matrix.Translation((x, 0, 0)) @ rot(0, 0, 68 + 6 * ((i * 7) % 5 - 2)); limp_suit(p, 0, c, i + 3, 1 - .03 * (i % 3)); p.M = old
    with p.part('hanger_7', (.90, 0, 1.668)):
        with p.at(.90, 0, 0, rz=74): hanger(p, 0)
    with p.part('hanger_8', (1.10, 0, 1.668)):
        with p.at(1.10, 0, 0, rz=58): hanger(p, 0)
        with p.at(1.10, -.02, 1.24, rz=-24):   # tape 7: camera hanging by its strap
            K = H('plastic', '1E1F21', gloss=.38, scuff=.6); p.box(0, .02, 0, .072, .200, .098, K, r=.012, seg=3); p.lathe(0, -.075, .050, [(.030, 0), (.034, .003), (.034, .052), (.030, .056), (.027, .050), (.0, .044)], K, seg=22, axis='y'); p.lathe(0, -.119, .050, [(0, 0), (.026, .001)], H('plastic', '1A2230', gloss=.95, scuff=0), seg=18, axis='y'); p.box(.046, .03, .012, .020, .130, .070, H('plastic', '2A2B2D', gloss=.35), r=.006); p.tube([(-.0, .02, .110), (-.0, .125, .114)], .015, K, seg=12)
            with p.part('emi_rec', (.022, -.082, .088)): p.ball(.022, -.082, .088, .0035, 'emi_red', seg=8, rings=5)
        p.tube(cr([(1.095, -.10, 1.33), (1.085, -.03, 1.47), (1.10, .0, 1.592), (1.115, .03, 1.47), (1.115, .10, 1.335)], 6), .0035, H('cloth', '2A2A2C', scale=.4), seg=5, sx=3)
    p.fx = [('dust', .45), ('floor', .10, .5)]; p.col(0, 0, .3, w, .46, 1.4)
@hprop('garment_rail_long', atlas='store', size=1024, kk=2.4, print_scale=2.2)
def _(p):
    """seven garment bags and an empty eighth hanger; the bags swing"""
    w = 2.40; rail(p, w, 1.86, .58); r = p.rnd
    for i in range(7):
        x = -1.02 + i * .285 + r.uniform(-.02, .02); a = 74 + r.uniform(-12, 12); L = 1.28 + .10 * r.random(); C_ = H('cloth', ('8C8A7E', '7E8078', '938C78', '868478')[i % 4], scale=2., weave=.7, gloss=.22, fade=.35, grime=.6)
        with p.part(f'bag_{i + 1}', (x, 0, 1.86)):
            with p.at(x, 0, 0, rz=a):
                n = 26; rows = []
                for t in (0, .015, .05, .10, .2, .35, .5, .65, .8, .93, 1): ww = .26 * min(1, .16 + t * 9) if t < .1 else .27 + .02 * t; dd = .062 * (min(1, .3 + t * 5)) * (1 + .15 * sin(5 * t + i)); rows.append([(math.copysign(abs(cos(q)) ** .55, cos(q)) * ww, math.copysign(abs(sin(q)) ** .8, sin(q)) * dd * (1 + .28 * sin(5 * q + 6 * t + i) * t ** .5) + .010 * sin(4 * t + i), 1.775 - L * t - .02 * (1 - t) * abs(cos(q)) * (t < .1) - (.075 * abs(cos(q)) if t < .06 else .075 * abs(cos(q)) * max(0, 1 - (t - .06) * 6))) for q in np.linspace(0, 2 * pi, n, endpoint=False)])
                vs = [q for R_ in rows for q in R_]; fs = [[(j + 1) * n + k, (j + 1) * n + (k + 1) % n, j * n + (k + 1) % n, j * n + k] for j in range(len(rows) - 1) for k in range(n)]; p.add(vs, fs + [[(len(rows) - 1) * n + k for k in range(n)][::-1], list(range(n))], C_)
                p.tube([(0 + .004 * sin(t * 9), -.066 - .012 * sin(3 * t + i) - (.012 if t > .1 else 0), 1.72 - L * .94 * t) for t in np.linspace(.03, 1, 12)], .0032, BR, seg=5); hanger(p, 0, 0, 1.765, .05); sticker(p, .13, -.078, 1.47, .058, .058, f'w2l_tag{i + 1}', gloss=.2, wear=.3)
    with p.part('hanger_8', (1.04, 0, 1.86)):
        with p.at(1.04, 0, 0, rz=80): hanger(p, 0, 0, 1.792)
    p.fx = [('dust', .5), ('floor', .10, .5)]; p.col(0, 0, .4, w, .54, 1.5)
@hprop('thread_rack', atlas='store', size=512, kk=1.2, wall=True)
def _(p):
    """thread on pegs; the row of yellows is nearly bare"""
    W = H('wood', '9A7446', axis='x', ring=60, wear=.6, grime=.6); w, h = .72, .52; p.box(0, -.009, 0, w, .018, h, W, r=.003); cols = ['7E2A2A', '9A3A30', '2E4E7A', '4A6A8A', '2F5A44', '5A7A4A', 'E6E0D2', 'B9AE98', '1E1E20', '4A4038', '6A4A6A', 'B06A7A']; r = p.rnd
    for j in range(5):
        for i in range(9):
            x, z = -.31 + i * .0775, .075 + j * .092
            p.tube([(x, -.016, z - .004), (x, -.050, z + .040)], .0040, W, seg=6, caps=True)
            if j == 2 and i not in (1, 6) or j != 2 and r.random() < .10: continue
            c = YEL[(i * 2) % 7] if j == 2 else cols[(j * 5 + i * 7) % 12]; f = .15 if j == 2 else r.uniform(.35, 1.)
            with p.at(x, -.0225, z + .0045, rx=38): p.lathe(0, 0, 0, [(.0045, 0), (.0135, 0), (.0135, .003), (.0068, .006), (.0068, .032), (.0135, .035), (.0135, .038), (.0045, .038)], H('wood', 'C09A66', dark='8A6338', axis='y', ring=220), seg=10); q = .0070 + .0060 * f; p.lathe(0, 0, 0, [(.0068, .006), (q, .007), (q, .031), (.0068, .032)], H('cloth', c, scale=.14, weave=1.4, fade=.12, grime=.3), seg=10)
    p.box(0, -.022, h - .030, w, .026, .008, W, r=.002); p.fx = [('dust', .8)]
# half outline of a standing person with headphones, (x, z) from the crown to the crotch
MAN_ = [(0, 1.752), (.055, 1.745), (.088, 1.71), (.098, 1.665), (.120, 1.655), (.124, 1.585), (.100, 1.572), (.078, 1.52), (.064, 1.49), (.070, 1.455), (.150, 1.425), (.212, 1.395), (.245, 1.33), (.262, 1.21), (.278, 1.08), (.305, .93), (.330, .80), (.332, .71), (.300, .68), (.272, .73), (.254, .84), (.226, .98), (.204, 1.10), (.186, 1.20), (.176, 1.06), (.174, .96), (.190, .86), (.186, .68), (.166, .46), (.150, .24), (.152, .10), (.170, .045), (.160, .012), (.070, .012), (.058, .06), (.060, .25), (.056, .50), (.040, .72), (0, .82)]
def silhouette(k=1., dz=0, n=2): P_ = MAN_[1:-1]; P2 = [(0, MAN_[0][1])] + P_ + [(0, MAN_[-1][1])] + [(-x, z) for x, z in P_[::-1]]; q = cr([(x * k, z * k + dz, 0) for x, z in P2], n, True); return [(v.x, v.y) for v in q]
def crate(p, num, foam=None):
    """plywood case for one standing figure: .78 x 2.10 x .62, battens, steel corners, stencilled number"""
    w, h, d = .78, 2.04, .60; W, B = 'mat_wood_raw', H('wood', 'A98A5E', axis='z', ring=40, wear=.7, grime=.8); BX = H('wood', 'A98A5E', axis='x', ring=40, wear=.7, grime=.8); z0 = .09
    for x in (-.30, 0, .30): p.box(x, 0, 0, .09, d - .02, .072, BX, r=.004)
    p.box(0, 0, .070, w, d, .022, W, r=.002)
    if not foam: p.box(0, 0, z0, w - .044, d - .044, h - z0 - .02, W, r=.002)
    else:
        for s in (-1, 1): p.box(s * (w / 2 - .031), .0, z0, .018, d - .044, h - z0 - .02, W, r=.001)
        p.box(0, d / 2 - .031, z0, w - .05, .018, h - z0 - .02, W, r=.001); p.box(0, 0, h - .036, w - .05, d - .05, .018, W, r=.001)
    def batt(yy, sg):
        for s in (-1, 1): p.box(s * (w / 2 - .036), yy, z0, .072, .022, h - z0 - .02, B, r=.002)
        for z in (z0, h - .092): p.box(0, yy, z, w - .146, .022, .072, BX, r=.002)
        if sg: p.box(0, yy, 1.03, w - .146, .022, .072, BX, r=.002)
    batt(d / 2 - .011, True)
    for s in (-1, 1):
        for y in (-1, 1): p.box(s * (w / 2 - .011), y * (d / 2 - .058), z0, .022, .072, h - z0 - .02, B, r=.002)
        for z in (z0, 1.03, h - .092): p.box(s * (w / 2 - .011), 0, z, .022, d - .190, .072, BX, r=.002)
    p.box(0, 0, h - .020, w, d, .020, W, r=.002)
    for sx in (-1, 1):
        for z in (.10, h - .075):
            for y in ((-1, 1) if not foam else (1,)): p.box(sx * (w / 2 - .022), y * (d / 2 + .001), z, .062, .003, .075, STL, r=.0008); p.box(sx * (w / 2 + .001), y * (d / 2 - .030), z, .003, .062, .075, STL, r=.0008)
        p.tube(bend([(sx * (w / 2 + .001), -.08, 1.20), (sx * (w / 2 + .040), -.08, 1.185), (sx * (w / 2 + .040), .08, 1.185), (sx * (w / 2 + .001), .08, 1.20)], .02, 4), .0085, STL, seg=8)
    def lid():
        p.box(0, -d / 2 + .013, z0, w - .044, .016, h - z0 - .02, W, r=.001); batt(-d / 2 - .001, True); yy = -d / 2 - .0128
        label(p, lambda u, v: (.29 * (u - .5), -d / 2 + .0045, 1.30 + .29 * v), 1, 1, f'w2l_st{num}', gloss=.12, wear=.35, big=2.0); label(p, lambda u, v: (.40 * (u - .5) + .004 * v, -d / 2 + .0040, .80 + .125 * v), 2, 1, 'w2l_group', gloss=.12, wear=.35, big=1.8)
        for sx in (-1, 1):
            for z in (.30, 1.06, 1.80): p.lathe(sx * (w / 2 - .036), yy, z, [(.009, 0), (.009, .003), (.004, .005), (0, .005)], STL, seg=6, axis='y')
    if not foam: lid()
    else:
        F1, F2, F3 = H('foam', '3E4144', cell=.5), H('foam', '55585A', cell=.5), H('foam', '2A2C2E', cell=.5); iw, ih = w - .064, h - z0 - .040; Z = z0 + .002; R_ = [(-iw / 2, 0), (iw / 2, 0), (iw / 2, ih), (-iw / 2, ih)]; zs = .055
        plate(p, 0, -d / 2 + .125, Z, [R_, silhouette(1., zs)] + ([[(x, y) for x, y in ((.30, .82), (.336, .82), (.336, 1.72), (.355, 1.72), (.355, 1.84), (.245, 1.84), (.245, 1.72), (.30, 1.72))]] if foam == 'camera' and False else []), .150, F1, bev=.006, axis='y', seg=2)
        if foam == 'pack': hole = [(x, z + zs) for x, z in cr2(rrect(.300, .430, .075, 4, 0, 1.155))]; sil = [R_, hole]
        else: sil = [R_, [(x, z + zs) for x, z in rrect(.230, .300, .06, 4, 0, 1.18)]]
        plate(p, 0, -d / 2 + .265, Z, sil, .130, F2, bev=.006, axis='y', seg=2); p.box(0, -d / 2 + .345, Z, iw, .020, ih, F3, r=0); p.box(0, -d / 2 + .46, Z, iw, .20, ih, F1, r=.004)
        y2 = -d / 2 + .1995
        if foam == 'pack':   # grooves for the two straps, cut with a knife: he is wearing the backpack
            for s in (-1, 1): q = cr([(s * .085, y2 - .001, 1.385 + zs + Z), (s * .112, y2 - .001, 1.33 + zs + Z), (s * .150, y2 - .001, 1.22 + zs + Z), (s * .158, y2 - .001, 1.05 + zs + Z), (s * .140, y2 - .001, .95 + zs + Z)], 6); p.tube(q, .017, H('foam', '101112', cell=.5, grime=.9), seg=8, sx=.12, up=(1, 0, 0))
            p.box(0, y2 - .002, 1.392 + zs + Z, .16, .004, .012, H('foam', '101112', cell=.5), r=0)
        else:   # a camera on a stick, held out in the right hand
            sx = -.315; p.box(sx, -d / 2 + .0485, 1.02 + Z, .040, .004, .62, H('foam', '101112', cell=.5), r=0); p.box(sx + .005, -d / 2 + .0480, 1.62 + Z, .110, .004, .155, H('foam', '101112', cell=.5), r=0)
        # soft marks where the block was tried on: a chin rest and a chalk line
        p.tube(cr([(x * 1.06, -d / 2 + .0488, z * 1.015 + zs + Z - .02) for x, z in [(-.13, 1.70), (-.07, 1.79), (0, 1.80), (.07, 1.79), (.13, 1.70)]], 5), .0016, H('foam', 'D9D5CA', cell=.3), seg=4)
        with p.part('lid', (w / 2, -d / 2, 1.0)):
            with p.at(w / 2 + .055, -d / 2 - .01, 0, rz=-98):
                with p.at(-w / 2, d / 2, 0): lid(); p.box(0, -d / 2 + .036, z0 + .05, w - .10, .030, h - z0 - .13, F1, r=.006)
    p.fx = [('hand', (s * (w / 2 + .04), 0, 1.19), .10, 1) for s in (-1, 1)] + [('scuff', .06, .20, 1), ('floor', .16, .7), ('chip', (w / 2, -d / 2, .10), .10, 1), ('dust', .5)]
    if foam: p.col(0, d / 2 - .03, 0, w, .06, h); p.col(-w / 2 + .03, 0, 0, .06, d, h); p.col(w / 2 - .03, 0, 0, .06, d, h); p.col(0, .13, 0, w, .30, h)
    else: p.col(0, 0, 0, w, d, h)
def cr2(L): return L
for _n in range(1, 9):
    def _mk(n):
        @hprop(f'trailer_crate_{n}', atlas='store', size=512 if n < 7 else 1024, kk=2.4, print_scale=1.6)
        def _(p): crate(p, n, {7: 'camera', 8: 'pack'}.get(n))
    _mk(_n)
def sst_(x, a, b): x = min(1, max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x)
@hprop('cargo_strap', atlas='store', size=512, kk=1.6)
def _(p):
    """ratchet strap, coiled and dropped"""
    S = H('cloth', '3E5A86', scale=.9, weave=1.4, fade=.4, grime=.6); q = [((.085 + .010 * a / 6 + .006 * sin(2.3 * a)) * cos(a), (.080 + .010 * a / 6 + .004 * cos(3 * a)) * sin(a), .0255 + .003 * sin(a * 1.7)) for a in np.linspace(0, 6 * pi, 74)] + [(.150, .03, .024), (.21, -.02, .020), (.28, -.03, .010), (.36, .01, .0032), (.44, .02, .0030)]; p.tube(q, .0018, S, seg=6, sx=1, up=(0, 0, 1)) if False else None
    q = q[:74] + [tuple(v) for v in cr([q[73], (.128, .036, .0250), (.165, .020, .0200), (.205, -.018, .0140), (.25, -.030, .0075), (.32, -.012, .0022), (.38, .012, .0016), (.445, .02, .0040)], 4)][1:]; W_ = [(0, sst_(i, 76, 90), 1 - sst_(i, 76, 90)) for i in range(len(q))]; ribbon(p, q, W_, .048, .0018, S)
    with p.at(-.16, -.05, .0, rz=24): [p.prism(s * .030, 0, .012, [(-.055, -.010), (.050, -.010), (.058, .006), (.010, .026), (-.050, .012)], .003, STL, r=.0006, axis='x', seg=1) for s in (-1, 1)]; p.cyl(-.031, .01, .020, .008, .062, STL, seg=12, axis='x'); p.box(0, -.060, .010, .060, .040, .012, H('rubber', 'B03A2A'), r=.004); [p.lathe(s * .026 - .002, .01, .020, [(.016, 0), (.016, .004)], STL, seg=12, axis='x', fn=lambda a, i: 1 + .12 * cos(a * 12)) for s in (-1, 1)]
    p.tube(bend([(.44, .02, .004), (.47, .02, .004), (.50, .035, .004), (.51, .015, .004), (.49, .0, .004)], .012, 4), .0045, STL, seg=8); p.fx = [('floor', .02, .6)]
@hprop('chain_hoist', atlas='store', size=512, kk=1.4, wall=True)
def _(p):
    """hand chain of the dock door: endless loop from the guard on the shaft"""
    G = H('paint', '6A6E68', under='7C7E80', chip=.6, gloss=.4, rust=.6); C_ = H('metal', '8A8C8E', gloss=.6, tarnish=.5, rust=.5); zc = 1.76; p.box(0, -.010, zc - .13, .16, .020, .26, G, r=.003); p.lathe(0, -.02, zc, [(.112, 0), (.118, .004), (.118, .058), (.112, .064), (.03, .068), (0, .068)], G, seg=32, axis='y'); [p.lathe(s * .06, -.02, zc + t, [(.008, 0), (.008, .008), (0, .0085)], STL, seg=6, axis='y') for s in (-1, 1) for t in (-.105, .105)]; p.lathe(0, -.086, zc, [(.020, 0), (.020, .012), (0, .013)], STL, seg=16, axis='y')
    with p.part('chain', (0, -.055, zc)):
        zb = .34; path = [(-.090, zc - .02 - i * .030) for i in range(47)]; L = [(x + .006 * sin(z * 5), z) for x, z in path]; m = len(L); arc = [(-.090 * cos(a), L[-1][1] - .030 - .062 * sin(a)) for a in np.linspace(.3, pi - .3, 6)]; R_ = [(.090 + .005 * sin(z * 4 + 1), z) for x, z in path[::-1]]; A = L + arc + R_
        for i, (x, z) in enumerate(A):
            a, b = A[max(0, i - 1)], A[min(len(A) - 1, i + 1)]; t = math.degrees(math.atan2(b[0] - a[0], b[1] - a[1]))
            with p.at(x, -.055, z, ry=t, rz=0):
                with p.at(rz=45 + 90 * (i % 2)): p.tube([(.0085 * sx, 0, .0125 * sz) for sx, sz in ((1, -.7), (1, .7), (.45, 1.45), (-.45, 1.45), (-1, .7), (-1, -.7), (-.45, -1.45), (.45, -1.45))], .0030, C_, seg=4, closed=True)
    p.box(.0, -.016, .86, .05, .032, .10, G, r=.003); p.tube(bend([(0, -.03, .93), (0, -.075, .93), (0, -.075, .965)], .012, 4), .0055, STL, seg=8); p.fx = [('hand', (s * .09, -.055, 1.15), .40, 1) for s in (-1, 1)] + [('drip', (0, -.09, zc - .1), .2, .03, '1C140C', .6), ('dust', .5)]
# ------------------------------------------------------------------ walkways
@hprop('folding_chair', atlas='store', size=1024, kk=1.8)
def _(p):
    """steel folding chair; the seat is warm. One of four over the ceilings"""
    G = H('paint', '6E6A5C', under='8B8D8E', chip=.75, gloss=.45, rust=.45); r = .0105
    for s in (-1, 1): p.tube(bend([(s * .205, -.225, .012), (s * .205, .165, .845), (s * .165, .172, .850), (0, .175, .852)], .04, 5), r, G, seg=10); p.tube(bend([(s * .182, .235, .012), (s * .182, -.165, .440)], .02), r, G, seg=10); [p.lathe(x, y, 0, [(0, 0), (.0140, .001), (.0150, .006), (.0140, .022), (.0112, .024)], RUB, seg=12) for x, y in ((s * .205, -.231), (s * .182, .240))]; p.lathe(s * .182 - (.0 if s > 0 else 0), .030, .235, [(.0085, -.034 * 1), (.0085, .034), (0, .035)], STL, seg=8, axis='x') if False else p.bar((s * .176, .044, .222), (s * .212, .044, .222), .0075, STL, seg=8)
    p.tube([(-.205, -.150, .172), (.205, -.150, .172)], .0080, G, seg=8); p.tube([(-.182, .180, .070), (.182, .180, .070)], .0080, G, seg=8)
    def seat(u, v): x, y = .385 * (u - .5), -.215 + .385 * v; e = min(u, 1 - u, v, 1 - v); return (x * (1 - .06 * v), y, .452 + .010 * (1 - sst(0, .10, np.array(e))) * -1 - .014 * (sin(pi * u) * sin(pi * v)) ** 1.2 + .010)
    for sg in (1, -1): p.grid(lambda u, v: tuple(Vector(seat(u, v)) + Vector((0, 0, .0009 * sg))), 18, 16, G, flip=sg < 0)
    p.tube([seat(u, v) for u, v in [(i / 10, 0) for i in range(10)] + [(1, i / 10) for i in range(10)] + [(1 - i / 10, 1) for i in range(10)] + [(0, 1 - i / 10) for i in range(10)]], .0052, G, seg=7, closed=True)
    def back(u, v): x = .385 * (u - .5); z = .600 + .185 * v; return (x, .058 + (z - .600) * .47 + .026 * (1 - (2 * u - 1) ** 2) - .0, z)
    for sg in (1, -1): p.grid(lambda u, v: tuple(Vector(back(u, v)) + Vector((0, -.0009 * sg, .0004 * sg))), 16, 8, G, flip=sg < 0)
    for v in (0, 1): p.tube([back(i / 14, v) for i in range(15)], .0050, G, seg=7)
    p.fx = [('worn', (0, -.02, .452), .16, '9A9A94', .75), ('worn', (0, .10, .70), .10, '9A9A94', .5), ('hand', (0, .17, .85), .12, 1), ('hand', (-.19, -.1, .45), .06, .7), ('hand', (.19, -.1, .45), .06, .7), ('scuff', 0, .05, 1), ('chip', (.2, -.22, .02), .05, 1), ('dust', .35)]; p.col(0, 0, 0, .42, .46, .46); p.col(0, .11, .46, .42, .10, .39)
def kernel(p, x, y, z, k, s=1.):
    r = random.Random(k); C_ = H('foam', ('EFE2BE', 'E6CF92', 'F0E8D2')[k % 3], cell=.5, grime=.15)
    for i in range(3): a = r.uniform(0, 6.3); p.ball(x + .0042 * s * cos(a), y + .0042 * s * sin(a), z + .0045 * s + r.uniform(0, .004), .0052 * s * r.uniform(.7, 1.1), C_, sc=(r.uniform(.8, 1.2), r.uniform(.8, 1.2), r.uniform(.7, 1)), seg=6, rings=4)
def popcup(p, x, y, full, tilt=0, rz=0, crush=0):
    with p.at(x, y, .036 if tilt else 0, ry=tilt, rz=rz):
        if tilt: p.M = p.M @ Matrix.Translation((0, 0, -.055))
        prof = [(.030, 0), (.0315, .003), (.0395, .098)]; n = 28; f = lambda a, i: 1 - crush * max(0, cos(a - .6)) ** 3 * (.35 if i > 1 else .1)
        def wall(u, v): a = 2 * pi * u; r_ = (.030 + .0095 * v) * (1 - crush * max(0, cos(a - .6)) ** 3 * (.1 + .35 * v)); return (r_ * cos(a), r_ * sin(a), .002 + .098 * v)
        label(p, lambda u, v: wall(u, v), 28, 5, 'w2l_popcorn', gloss=.35, wear=.25); p.grid(lambda u, v: tuple(Vector(wall(u, v)) * 1 - Vector((cos(2 * pi * u), sin(2 * pi * u), 0)) * .0006), 28, 5, H('paper', 'DCD2BA', gloss=.3), flip=True); p.lathe(0, 0, .004, [(.0302, 0), (0, .0001)], H('paper', 'C9B88E', gloss=.3), seg=20); p.lathe(0, 0, .001, [(0, 0), (.0305, 0)], H('paper', 'E4DAC4', gloss=.3), seg=20); p.tube([wall(i / 28, 1) for i in range(28)], .0014, H('paper', 'EDE4CE', gloss=.3), seg=6, closed=True)
        if full:
            r = p.rnd; p.lathe(0, 0, .070, [(.0355, 0), (.024, .010), (0, .014)], H('foam', 'D9BF82', cell=.6), seg=14)
            for i in range(26): a, q = r.uniform(0, 6.3), .033 * r.random() ** .5; kernel(p, q * cos(a), q * sin(a), .074 + .018 * (1 - (q / .034) ** 2) + r.uniform(0, .008), i)
@hprop('popcorn_cup', atlas='store', size=512, kk=1., print_scale=1.2)
def _(p):
    """paper cup, still half warm"""
    popcup(p, 0, 0, True); [kernel(p, x, y, 0, i, 1) for i, (x, y) in enumerate(((.055, -.02), (.062, .012), (-.05, -.034)))]; p.fx = [('stain', (.02, -.03, .02), .025, 'B08A4A', .7), ('stain', (0, 0, .0), .035, 'A88A5A', .5)]
@hprop('popcorn_cups_old', atlas='store', size=512, kk=1., print_scale=1.2)
def _(p):
    """three empty cups pushed into each other and one that fell over: he has been sitting here for years"""
    popcup(p, 0, 0, False)
    for i in (1, 2):
        with p.at(.0015 * i, .001, .017 * i, rz=70 * i): popcup(p, 0, 0, False)
    popcup(p, .13, -.03, False, tilt=84, rz=-28, crush=.7); r = p.rnd; [kernel(p, .07 + .17 * r.random(), -.10 + .17 * r.random(), 0, i, r.uniform(.8, 1.05)) for i in range(18)]; p.fx = [('dust', .6), ('stain', (0, 0, .01), .05, 'A88A5A', .8), ('stain', (.14, -.03, .02), .05, '9A7A4A', .7)]
@hprop('ladder_fold', atlas='store', size=512, kk=1.8, wall=True)
def _(p):
    """ladder that hangs folded under a ceiling hatch and lets itself down; three sections as parts, opened length 3.2 m"""
    A_ = H('metal', 'A4A6A8', gloss=.55, tarnish=.6, brushed=.5)
    for k in range(3):
        n = f'section_{k + 1}'; y0 = -.035 - k * .085
        with p.part(n, (0, y0, (.02 if k % 2 else 1.14))):
            for s in (-1, 1): p.box(s * (.235 - .018 * k), y0, .02, .026, .058, 1.12, A_, r=.004)
            for i in range(4): p.tube([(-.235 + .018 * k, y0, .15 + i * .28), (.235 - .018 * k, y0, .15 + i * .28)], .0145, A_, seg=10)
            for s in (-1, 1): p.lathe(s * (.250 - .018 * k), y0 - .040, (1.12 if k % 2 == 0 else .04), [(.014, -.004), (.014, .004), (0, .0045)], STL, seg=12, axis='x')
    p.box(0, -.012, .98, .55, .024, .06, STL, r=.002); p.box(0, -.012, .10, .55, .024, .06, STL, r=.002); loose_string(p, [(.0, -.24, .10), (.01, -.245, .0), (-.005, -.24, -.10), (.0, -.24, -.20)], .0022, 'A08E6C'); p.ball(0, -.24, -.215, .014, H('wood', 'A5402F', wear=.8), seg=12, rings=8); p.fx = [('hand', (0, -.2, .1), .12, .8), ('dust', .6)]
@hprop('ladder_fixed', atlas='store', size=512, kk=2.2, wall=True)
def _(p):
    """wall ladder, 3 m, rungs polished in the middle"""
    G = H('paint', '7A6E3A', under='7C7E80', chip=.8, gloss=.45, rust=.5)
    for s in (-1, 1): p.box(s * .23, -.115, 0, .012, .050, 3.0, G, r=.002); [p.prism(s * .236, -.058, z, [(-.070, -.02), (.056, -.02), (.056, .02), (-.070, .02)], .008, G, r=.001, axis='x', seg=1) for z in (.25, 1.5, 2.75)]; [p.box(s * .255, -.004, z - .04, .05, .008, .08, G, r=.001) for z in (.25, 1.5, 2.75)]
    for i in range(10): p.tube([(-.23, -.115, .15 + i * .30), (.23, -.115, .15 + i * .30)], .0125, G, seg=10)
    p.fx = [('hand', (0, -.115, .15 + i * .30), .13, 1) for i in range(10)] + [('hand', (s * .23, -.115, 1.3), .25, .8) for s in (-1, 1)] + [('dust', .3)]; p.extra['climb'] = [3.0, .30]
# ------------------------------------------------------------------ roof
GAL = 'mat_paint_worn'
def louver(p, x, y, z, w, h, n, mat, face='-y', d=.03):
    with p.at(x, y, z, **{'-y': {}, 'x': dict(rz=90), '-x': dict(rz=-90), 'y': dict(rz=180)}[face]):
        p.box(0, .012, 0, w, .004, h, BLK, r=0)
        for i in range(n):
            zz = (i + .5) * h / n; hh = h / n
            with p.at(0, 0, zz, rx=-38): p.box(0, 0, -hh * .55, w, .0022, hh * 1.1, mat, r=.0004, seg=1)
        for s in (-1, 1): p.box(s * (w / 2 + .008), 0, -.016, .022, .034, h + .032, mat, r=.002); 
        for zz in (-.016, h): p.box(0, 0, zz, w, .034, .016, mat, r=.002)
@hprop('air_handler', atlas='store', size=1024, kk=3.4, print_scale=2.)
def _(p):
    """air plant over the ceilings: fan part turns, a glove on the filter door"""
    P_, F = H('paint', '8E928A', under='8B8D8E', chip=.35, gloss=.4, rust=.3), H('metal', '8A8D8E', gloss=.5, tarnish=.5, rust=.3); w, d, h = 3.1, 1.45, 1.70; z0 = .16
    for y in (-1, 1): p.box(0, y * (d / 2 - .08), 0, w, .10, z0, F, r=.004)
    for x in (-w / 2, -.35, .85, w / 2):
        for y in (-1, 1): p.box(x - .025 * (x > 0) + .025 * (x < 0), y * (d / 2 - .025), z0, .05, .05, h, F, r=.004)
    for z in (z0, z0 + h - .05):
        for y in (-1, 1): p.box(0, y * (d / 2 - .025), z, w, .05, .05, F, r=.004)
        for x in (-1, 1): p.box(x * (w / 2 - .025), 0, z, .05, d, .05, F, r=.004)
    p.box(0, 0, z0 + .01, w - .05, d - .05, h - .02, GAL, r=0)
    for x0, x1, n in ((-w / 2 + .05, -.375, 'door_filter'), (-.325, .825, None), (.875, w / 2 - .05, 'door_fan')):
        c, ww = (x0 + x1) / 2, x1 - x0
        def leaf(): p.box(c, -d / 2 + .004, z0 + .055, ww - .008, .030, h - .11, P_, r=.004); [p.box(x1 - .06, -d / 2 - .020, z0 + z, .030, .030, .11, BLK, r=.006) for z in (.45, 1.15)]; [p.box(x0 + .02, -d / 2 - .016, z0 + z, .030, .016, .09, F, r=.003) for z in (.25, 1.35)]
        if n:
            with p.part(n, (x0, -d / 2, z0 + h / 2)): leaf()
        else: leaf()
    with p.at(1.215, -d / 2 - .012, z0 + 1.05): p.lathe(0, 0, 0, [(.13, 0), (.13, .006), (.115, .010), (.112, .004)], F, seg=28, axis='y'); p.lathe(0, 0, 0, [(0, .003), (.112, .003)], 'mat_glass_tint', seg=24, axis='y')
    gauge(p, -.10, -d / 2 - .013, z0 + 1.30, .045, 'w2l_press8', -40, 'needle', body=.004); p.box(.55, -d / 2 - .06, z0 + .95, .26, .10, .36, H('plastic', 'A5A69E', gloss=.35), r=.006); lamp(p, .50, -d / 2 - .111, z0 + 1.22, .009, 'emi_green', 'emi_on'); lamp(p, .60, -d / 2 - .111, z0 + 1.22, .009, 'emi_red', 'emi_fault')
    with p.part('isolator', (.55, -d / 2 - .112, z0 + 1.08)): p.lathe(.55, -d / 2 - .110, z0 + 1.08, [(.036, 0), (.036, .010), (.030, .014), (0, .014)], H('plastic', '8E1F1A', gloss=.5), seg=20, axis='y'); p.box(.55, -d / 2 - .135, z0 + 1.045, .018, .022, .07, H('plastic', '8E1F1A', gloss=.5), r=.004)
    with p.at(0, 0, z0 + h): p.box(-1.0, 0, 0, .70, .70, .10, F, r=.004); p.box(-1.0, 0, .08, .62, .62, .10, 'mat_fabric_dark' if 'mat_fabric_dark' in MATS else RUB, r=.02); p.box(1.0, 0, 0, .62, .62, .16, F, r=.004)
    cablerun(p, [(.55, -d / 2 - .06, z0 + .95), (.55, -d / 2 - .05, z0 + .5), (.62, -d / 2 - .06, .06), (.70, -d / 2 - .20, .015), (1.3, -d / 2 - .22, .012)], .013)
    louver(p, -w / 2 - .018, .0, z0 + .30, 1.0, 1.1, 12, F, '-x'); p.fx = [('hand', (x - .06, -d / 2 - .02, z0 + z), .12, 1) for x in (-.375, .825, w / 2 - .05) for z in (.5, 1.2)] + [('floor', .3, .5), ('dust', .8), ('drip', (.30, -d / 2 - .01, z0 + .5), .4, .04, '6E4A2A', .6)]; p.col(0, 0, 0, w, d, 1.95)
@hprop('lift_machine', atlas='store', size=1024, kk=2.4, print_scale=1.8)
def _(p):
    """winding engine of the lift: motor, gearbox, brake; the sheave is a part and turns"""
    G, R_ = H('paint', '5E7A6E', under='7C7E80', chip=.6, gloss=.5, rust=.3), H('paint', 'A8412F', under='7C7E80', chip=.6, gloss=.5, rust=.4); C_ = H('metal', '7E8082', gloss=.65, tarnish=.5, rust=.2)
    p.box(0, 0, -.34, 1.42, 1.06, .34, 'mat_concrete_block', r=.012)
    for y in (-.36, .36): p.box(0, y, 0, 1.36, .12, .18, H('paint', '4A4E50', chip=.5, rust=.4), r=.004); p.box(0, y, .0, 1.36, .20, .014, H('paint', '4A4E50', chip=.5, rust=.4), r=.002)
    p.box(-.10, 0, .18, 1.10, .86, .035, G, r=.006); p.box(-.12, .0, .215, .40, .34, .50, G, r=.05, seg=4); p.lathe(-.12, .20, .47, [(.21, 0), (.225, .01), (.225, .36), (.21, .38), (.10, .40)], G, seg=32, axis='y') if False else p.lathe(-.12, .19, .47, [(.205, 0), (.220, .012), (.220, .368), (.205, .380), (.09, .390), (.09, .42), (0, .421)], G, seg=36, axis='y')
    with p.part('sheave', (-.12, .30, .47)): p.lathe(-.12, .36, .47, [(.05, 0), (.30, .0), (.355, .004), (.365, .012)] + [(q, .018 + i * .009) for i, q in enumerate((.365, .345, .365, .345, .365, .345, .365, .345, .365))] + [(.365, .100), (.355, .108), (.30, .112), (.05, .112)], C_, seg=48, axis='y'); [p.box(-.12 + .19 * cos(a) - .0, .243, .47 + .19 * sin(a) - .035, .07, .002, .07, BLK, r=0) for a in np.linspace(0, 2 * pi, 6, endpoint=False)]
    p.lathe(-.12, -.18, .47, [(.045, 0), (.045, .10), (.13, .105), (.13, .165), (.045, .17), (.045, .19)], C_, seg=28, axis='y'); [p.box(-.12 + s * .152, -.315, .36, .035, .07, .22, R_, r=.008) for s in (-1, 1)]; p.tube([(-.29, -.315, .60), (.05, -.315, .60)], .012, C_, seg=10); p.box(-.12, -.315, .605, .10, .07, .07, R_, r=.008)
    with p.part('brake_lever', (.05, -.315, .60)): p.tube([(.05, -.315, .60), (.30, -.36, .74)], .012, R_, seg=10); p.tube([(.27, -.355, .725), (.37, -.372, .78)], .017, H('rubber', '1E1E1F'), seg=12)
    p.lathe(.12, .0, .47, [(.05, 0), (.05, .06), (.19, .075), (.205, .09), (.205, .42), (.19, .445), (.11, .455), (.11, .50), (0, .505)], G, seg=36, axis='x', fn=lambda a, i: 1 + (.035 if (int(a / (2 * pi) * 36) % 2 and 3 < i < 6) else 0)); p.box(.42, 0, .66, .16, .14, .10, G, r=.01); p.box(.42, .0, .215, .30, .30, .06, G, r=.008)
    for i in range(5): p.tube([(-.12 - .355, .335 - .018 * i * 1.0 + .0, .47), (-.12 - .355, .335 - .018 * i, .0)], .0055, C_, seg=6, caps=False); p.tube([(-.12 + .355, .335 - .018 * i, .47), (-.12 + .355, .335 - .018 * i, .0)], .0055, C_, seg=6, caps=False)
    label(p, lambda u, v: (-.12 + .24 * (u - .5), -.1712, .30 + .1125 * v * .7), 1, 1, 'w2l_load', gloss=.5, wear=.5); cablerun(p, [(.42, 0, .75), (.44, -.05, .84), (.60, -.20, .60), (.62, -.30, .10), (.62, -.46, .02)], .012); p.fx = [('hand', (.34, -.37, .77), .08, 1), ('drip', (-.05, -.172, .45), .22, .05, '1C140C', .8), ('stain', (-.12, -.1, .22), .35, '2A1E12', .8), ('dust', .7), ('hand', (-.12, .3, .82), .10, .5)]; p.col(0, 0, -.34, 1.42, 1.06, .58); p.col(-.12, .05, .24, .74, .70, .62); p.col(.38, 0, .24, .50, .42, .45)
@hprop('control_cabinet', atlas='store', size=1024, kk=2.4, print_scale=1.7)
def _(p):
    """lift controller: rows of relays behind glass; relay parts click"""
    G = H('paint', '7E857C', under='8B8D8E', chip=.45, gloss=.45, rust=.25); w, d, h = .96, .40, 2.0; p.box(0, .02, .0, w - .06, d - .06, .09, BLK, r=.004); plate(p, 0, .0, .08 + (h - .08) / 2, [rrect(w, h - .08, .008, 3), rrect(w - .006, h - .086, .006, 3)], d, G, bev=.001, axis='y'); p.box(0, d / 2 - .004, .083, w - .006, .004, h - .086, G, r=0); p.box(0, .10, .14, w - .08, .006, h - .20, H('paint', 'B9A25E', chip=.2, gloss=.35), r=.001); r = p.rnd
    for j in range(5):
        z = .55 + j * .27; p.box(0, .085, z - .045, w - .14, .014, .010, STL, r=.001)
        for i in range(8):
            x = -.36 + i * .103; n = f'relay_{j * 8 + i + 1}'
            if j in (1, 3) and i == 7: continue
            p.box(x, .062, z - .030, .072, .070, .125, H('plastic', ('2A2B2C', '3A2A22')[(i + j) % 2], gloss=.4), r=.004, seg=1); p.box(x, .024, z + .020, .050, .008, .030, H('metal', 'A9865A', gloss=.55, tarnish=.6), r=.002, seg=1); [p.tube(cr([(x + s * .022, .060, z - .032), (x + s * .024, .040, z - .06), (x + s * .03 + .01, .070, z - .10)], 2), .0021, H('rubber', r.choice(('7E2420', '2E4E7A', '1F1F22', 'B9A24A')), gloss=.35), seg=4, caps=False) for s in (-1, 1)]
    for i in range(9): p.box(-.32 + i * .08, .07, .24, .055, .05, .16, H('plastic', 'D9D3C0', gloss=.4, yellow=.7), r=.004)
    with p.part('door', (-w / 2, -d / 2, h / 2)):
        plate(p, 0, -d / 2 - .010, .08 + (h - .08) / 2, [rrect(w, h - .084, .008, 3), rrect(w - .24, 1.36, .02, 4, 0, .14)], .022, G, bev=.002, axis='y', seg=2)
        with p.part('door_glass', (-w / 2, -d / 2, h / 2)): p.quad(0, -d / 2 - .008, .08 + (h - .08) / 2 + .14, w - .24, 1.36, None, 'mat_pane')
        p.box(w / 2 - .055, -d / 2 - .030, .90, .022, .022, .14, CHR, r=.006); label(p, lambda u, v: (-.10 + .34 * (u - .5), -d / 2 - .0216, .20 + .1036 * v), 1, 1, 'w2l_load', gloss=.45) if False else sticker(p, -.12, -d / 2 - .0216, .235, .28, .20, 'w2l_danger', wear=.5, gloss=.45, bow=0)
    with p.part('emi_floor', (.24, -d / 2 - .022, .24)): p.box(.24, -d / 2 - .0215, .215, .10, .003, .05, 'emi_red', r=.001)
    p.fx = [('hand', (w / 2 - .055, -d / 2 - .03, .97), .10, 1), ('scuff', .08, .25, 1), ('dust', .8)]; p.col(0, 0, 0, w, .44, h)
@hprop('hatch_house', atlas='store', size=512, kk=3.2)
def _(p):
    """roof hatch: kerb in lead, lid part opens to the back"""
    L_ = H('metal', '74797C', gloss=.32, tarnish=.8, rust=.2); w, d, h = 1.20, 1.20, .52; t = .10
    for s in (-1, 1): p.box(s * (w / 2 - t / 2), 0, 0, t, d, h, GAL, r=.01); p.box(0, s * (d / 2 - t / 2), 0, w - 2 * t, t, h, GAL, r=.01)
    plate(p, 0, 0, 0, [rrect(w + .20, d + .20, .02, 3), rrect(w - .01, d - .01, .02, 3)], .012, L_, bev=.003); plate(p, 0, 0, h, [rrect(w + .03, d + .03, .03, 3), rrect(w - 2 * t + .01, d - 2 * t + .01, .02, 3)], .030, L_, bev=.006)
    with p.part('lid', (0, d / 2 + .03, h + .03)): p.prism(0, 0, h + .030, [(-d / 2 - .05, 0), (d / 2 + .05, 0), (d / 2 + .05, .085), (0, .125), (-d / 2 - .05, .085)], w + .10, L_, r=.010, axis='x'); [p.box(s * .30, 0, h + .112, .02, d + .06, .035, L_, r=.004) for s in (-1, 1)]; p.tube(bend([(-.10, -d / 2 - .055, h + .08), (-.10, -d / 2 - .095, h + .08), (.10, -d / 2 - .095, h + .08), (.10, -d / 2 - .055, h + .08)], .015, 3), .009, STL, seg=8); p.box(0, -d / 2 - .05, h + .005, .07, .02, .06, STL, r=.003)
    [p.cyl(s * .38, d / 2 + .055, h + .035, .014, .12, STL, seg=10, axis='x') for s in (-1.15, .85)]; p.fx = [('hand', (0, -d / 2 - .09, h + .08), .12, 1), ('drip', (.35, -d / 2 - .06, h + .06), .5, .06, '4A3A2A', .6), ('drip', (-.42, -d / 2 - .06, h + .06), .4, .05, 'B9B7A8', .5), ('stain', (.2, .1, h + .14), .45, '8A8A72', .6), ('dust', .3)]; p.col(0, 0, 0, 1.2, 1.2, .66)
@hprop('vent_cowl', atlas='store', size=512, kk=2.6)
def _(p):
    """turning ventilator; rotor is a part about its axis"""
    G = H('metal', '8E9294', gloss=.5, tarnish=.7, rust=.35); p.lathe(0, 0, 0, [(.36, 0), (.365, .012), (.27, .06), (.235, .16), (.228, .44), (.245, .45), (.245, .47), (.10, .475)], G, seg=36)
    with p.part('rotor', (0, 0, .48)):
        N_ = 20; p.lathe(0, 0, .48, [(.24, 0), (.262, .004), (.262, .020), (.24, .024)], G, seg=36)
        for i in range(N_):
            a0 = 2 * pi * i / N_; pr = lambda t: (.255 + .115 * sin(pi * t) ** .8, .50 + .44 * t)
            for sg in (1, -1): p.grid(lambda u, v: (lambda r_, z, a: (r_ * cos(a), r_ * sin(a), z))(pr(v)[0] * (1 - .20 * u) + .0012 * sg, pr(v)[1], a0 + (u - .3) * .30), 2, 7, G, flip=sg < 0)
        p.lathe(0, 0, .935, [(.255, 0), (.262, .006), (.20, .040), (.08, .062), (.02, .066), (.02, .085), (0, .088)], G, seg=36)
    p.fx = [('stain', (.2, -.2, .5), .25, '6E4A2A', .5), ('dust', .4), ('drip', (.18, -.16, .44), .3, .04, '6E4A2A', .6), ('drip', (-.2, -.1, .44), .25, .03, 'B9B7A8', .5)]; p.col(0, 0, 0, .7, .7, 1.0)
@hprop('roof_condenser', atlas='store', size=1024, kk=3.4, print_scale=1.8)
def _(p):
    """cooling unit with two fans (parts) and combed fins"""
    G = H('paint', 'A09F92', under='8B8D8E', chip=.45, gloss=.4, rust=.5); F = H('metal', '8A8D8E', gloss=.45, tarnish=.6, rust=.3); w, d, h = 2.5, 1.1, 1.35; z0 = .14
    [p.box(0, y, 0, w - .1, .10, z0, F, r=.004) for y in (-.40, .40)]; p.box(0, 0, z0, w, d, .06, G, r=.006); p.box(0, 0, h - .10, w, d, .10, G, r=.010)
    for x in (-w / 2 + .03, 0, w / 2 - .03):
        for y in (-1, 1): p.box(x, y * (d / 2 - .03), z0, .06, .06, h - z0, G, r=.004)
    p.box(0, 0, z0 + .05, w - .08, d - .10, h - z0 - .14, 'mat_steel_dark', r=0)
    for y in (-1, 1):
        for x in (-w / 4, w / 4): louver(p, x, y * (d / 2 - .02), z0 + .09, w / 2 - .12, h - z0 - .22, 24, F, '-y' if y < 0 else 'y')
    p.box(w / 2 + .004, 0, z0 + .08, .012, d - .14, h - z0 - .22, G, r=.003); p.box(-w / 2 - .004, 0, z0 + .08, .012, d - .14, h - z0 - .22, G, r=.003)
    for i, x in enumerate((-w / 4, w / 4)):
        p.lathe(x, 0, h - .005, [(.47, 0), (.47, .10), (.455, .125), (.44, .125), (.44, 0)], G, seg=40); p.lathe(x, 0, h - .002, [(.44, 0), (0, .0005)], BLK, seg=28)
        with p.part(f'fan_{i + 1}', (x, 0, h + .05)):
            p.lathe(x, 0, h + .010, [(0, 0), (.075, 0), (.08, .02), (.07, .075), (0, .08)], BLK, seg=18)
            for k in range(5):
                a = 2 * pi * k / 5 + i
                for sg in (1, -1): p.grid(lambda u, v: (lambda r_, t: (x + r_ * cos(a + t), r_ * sin(a + t), h + .045 + .040 * (.5 - v) * 1.6 + .0012 * sg))(.07 + .35 * u, (v - .5) * (.75 - .20 * u) + .25 * u), 5, 4, H('paint', '3A3D3E', chip=.4), flip=sg > 0)
        for r_ in np.linspace(.09, .44, 7): p.torus(x, 0, h + .126, r_, .0022, F, seg=32, sub=4)
        for a in np.linspace(0, pi, 4, endpoint=False): p.tube([(x + .45 * cos(a), .45 * sin(a), h + .122), (x - .45 * cos(a), -.45 * sin(a), h + .122)], .0036, F, seg=5)
    for y, r_ in ((.20, .022), (.32, .013)): p.tube(bend([(w / 2, y, .50), (w / 2 + .10, y, .50), (w / 2 + .10, y, .02)], .05, 4), r_, H('rubber', '2A2A2A'), seg=10)
    sticker(p, w / 2 + .0112, -.25, 1.0, .20, .143, 'w2l_danger', face='x', wear=.7, gloss=.4, bow=0); p.fx = [('drip', (q, -d / 2 - .01, h - .10), .5, .05, '6E4A2A', .6) for q in (-.9, .1, .8)] + [('floor', .25, .5), ('dust', .4), ('stain', (.3, 0, h), .5, '7A745A', .5)]; p.col(0, 0, 0, w, d, 1.47)

# ------------------------------------------------------------------ the objects of the eight deaths (17)
@hprop('tape_measure', size=512, kk=.7, print_scale=1.)
def _(p):
    """tailor's tape, cloth, brass ends: half rolled, half running out"""
    q = [((.0045 + .0135 * i / 96) * cos(i * .42), (.0045 + .0135 * i / 96) * sin(i * .42), 0) for i in range(97)]; e = Vector(q[-1]); path = [Vector(v) for v in q]; w = .0200
    def strip(P_, z0, tilt, u0, u1, flip_=False):
        n = len(P_) - 1
        for sg in (1, -1):
            vs, uv = [], []
            for i, a in enumerate(P_):
                t = (P_[min(n, i + 1)] - P_[max(0, i - 1)]).normalized(); k = tilt(i / n); nn = Vector((-t.y, t.x, 0)); up = Vector((0, 0, 1)) * cos(k) + nn * sin(k); off = up.cross(t) * .00028 * sg; z = z0(i / n)
                for j in (0, 1): vs.append(tuple(a + off + Vector((0, 0, z)) + up * w * (j - (0 if abs(k) < .2 else .5 * sin(abs(k)) ** 2)))); uv.append((j if sg > 0 else 1 - j, 1 - (u0 + (u1 - u0) * i / n)))
            fs = [[2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1] for i in range(n)]; p.add(vs, fs if sg < 0 else [f[::-1] for f in fs], H('print', 'w2l_tape', gloss=.28, wear=.25, grime=.4), uv=uv)
    strip(path, lambda t: .0004, lambda t: 0, .30, .62)
    out = cr([e, e + Vector((.012, .004, 0)), (.050, -.006, 0), (.095, -.030, 0), (.150, -.022, 0), (.190, .018, 0), (.170, .052, 0), (.120, .056, 0), (.075, .080, 0), (.030, .092, 0)], 7); strip(out, lambda t: .0004 + .0012 * sst(0, .3, np.array(t)) + .0060 * math.exp(-((t - .62) / .07) ** 2), lambda t: 1.52 * float(sst(.02, .30, np.array(t))), .62, .985); last = out[-1]
    with p.at(last.x, last.y, .0010, rz=math.degrees(math.atan2(out[-1].y - out[-3].y, out[-1].x - out[-3].x))): p.box(.004, 0, 0, .011, .0212, .0014, BR, r=.0004); p.cyl(.004, 0, .0012, .0015, .0005, STL, seg=8, bev=0)
    p.fx = [('hand', (.03, .09, 0), .03, .8), ('stain', (.17, .0, 0), .02, '8A6A34', .6)]
@hprop('needle_thread', size=256, kk=.35)
def _(p):
    """curved upholstery needle with half a metre of the seventh yellow"""
    N_ = H('metal', 'D2D4D5', gloss=.9, tarnish=.1, grime=.1); R = .030; q = [(R * cos(a), R * sin(a), .0012) for a in np.linspace(rad(20), rad(200), 26)]; p.tube(q, [.0004 + .00055 * min(1, i / 5) for i in range(20)] + [.00095, .0010, .0011, .0011, .0009, .0005], N_, seg=7); e = Vector(q[-3]); Y_ = H('cloth', 'D9B23C', scale=.16, weave=1.3, fade=.05, grime=.15)
    p.tube(cr([e + Vector((.004, .004, .0004)), e + Vector((.0, .0, .0012)), e + Vector((-.008, -.012, .0008)), (-.012, -.038, .0006), (.020, -.050, .0006), (.052, -.036, .0006), (.060, .004, .0006), (.040, .030, .0006), (.010, .044, .0007), (-.030, .050, .0006), (-.056, .032, .0006), (-.062, .0, .0006), (-.050, -.020, .0006), (-.070, -.040, .0006)], 7), .00055, Y_, seg=5); p.tube(cr([e, e + Vector((.004, -.010, .0010)), e + Vector((.012, -.016, .0006)), e + Vector((.016, -.012, .0006))], 5), .00055, Y_, seg=5)
@hprop('hand_mirror', size=512, kk=.8)
def _(p):
    """the small mirror he holds up for the customer; lies on its back"""
    W = H('wood', '6A3E24', dark='2E1810', axis='y', gloss=.6, ring=130, wear=.7, grime=.7); O = [(.062 * cos(a), .074 * sin(a) + .062) for a in np.linspace(0, 2 * pi, 44, endpoint=False)]; plate(p, 0, 0, 0, [O], .0100, W, bev=.0034, seg=3); plate(p, 0, 0, .0092, [O, [(.0545 * cos(a), .0665 * sin(a) + .062) for a in np.linspace(0, 2 * pi, 44, endpoint=False)]], .0036, H('metal', 'A08048', gloss=.6, tarnish=.7), bev=.0014, seg=2)
    with p.part('mirror', (0, .062, .0106)): vs = [(0, .062, .0106)] + [(.0550 * cos(a), .0670 * sin(a) + .062, .0106) for a in np.linspace(0, 2 * pi, 44, endpoint=False)]; p.add(vs, [[0, 1 + i, 1 + (i + 1) % 44] for i in range(44)], 'mat_mirror', uv=[(0, 0)] * 45)
    p.lathe(0, .0, .0068, [(0, -.142), (.0090, -.140), (.0112, -.132), (.0104, -.115), (.0082, -.090), (.0100, -.060), (.0092, -.030), (.0120, -.010), (.0135, .004)], W, seg=18, axis='-y', sq=.62) if False else p.tube([(0, y, .0068) for y in (.006, -.008, -.030, -.055, -.080, -.105, -.124, -.134, -.139)], [.0135, .0118, .0092, .0098, .0086, .0104, .0114, .0092, .0030], W, seg=16, sx=1.0)
    p.fx = [('hand', (0, -.08, .007), .06, 1), ('worn', (.0, -.10, .015), .02, '9A6B40', .6), ('dust', .1)]
@hprop('display_stand8', atlas='back', size=1024, kk=1.8, print_scale=1.3)
def _(p):
    """shop-window stand: base with the round sticker, rod, waist clamp. The eighth is free"""
    B_ = H('metal', 'B9BCBE', gloss=.75, tarnish=.35, brushed=.6, rust=.15); p.lathe(0, 0, 0, [(0, .0), (.186, 0), (.190, .002), (.190, .007), (.186, .0100), (.02, .0135), (0, .0135)], B_, seg=56); p.lathe(0, .05, .0118, [(.030, 0), (.030, .006), (.022, .010), (.0125, .012), (.0125, .040)], B_, seg=22)
    p.tube([(0, .05, .02), (0, .05, .62)], .0085, B_, seg=14); p.tube([(0, .05, .52), (0, .05, 1.06)], .0062, B_, seg=12)
    with p.part('collar', (0, .05, .60)): p.lathe(0, .05, .590, [(.0135, 0), (.0135, .036), (.0085, .038)], B_, seg=18); p.lathe(0, .041, .608, [(.0045, 0), (.0045, .012), (.012, .014), (.012, .022), (.010, .024), (0, .024)], BLK, seg=16, axis='y')
    with p.part('clamp', (0, .05, 1.06)):   # two sprung fingers that go round the waist
        p.box(0, .05, 1.045, .030, .022, .030, B_, r=.004)
        for s in (-1, 1): p.tube(cr([(s * .010, .05, 1.062), (s * .060, .055, 1.066), (s * .104, .020, 1.066), (s * .118, -.040, 1.066), (s * .098, -.092, 1.066), (s * .078, -.106, 1.066)], 5), .0042, B_, seg=9); p.ball(s * .078, -.106, 1.066, .0075, H('rubber', '2A2A2A'), seg=10, rings=6)
        p.tube(cr([(.012, .042, 1.05), (.03, .03, 1.02), (.02, .03, .98)], 4), .0022, H('cloth', 'D9B23C', scale=.2), seg=5)
    a = [2 * pi * i / 36 for i in range(36)]; vs = [(0, -.092, .0128)] + [(.052 * cos(t), -.092 + .052 * sin(t), .0125 - .0008 * (1 if abs(t - 5.4) < .3 else 0) + .0016 * max(0, cos(t - 5.6)) ** 8) for t in a]; p.add(vs, [[0, 1 + i, 1 + (i + 1) % 36] for i in range(36)], H('print', 'w2l_eight', gloss=.45, wear=.15, grime=.2), uv=[(.5, .5)] + [(.5 + .5 * cos(t), .5 + .5 * sin(t)) for t in a])
    p.fx = [('hand', (0, .04, .61), .05, .9), ('hand', (0, .05, 1.05), .06, .6), ('scuff', 0, .012, .7), ('dust', .4)]; p.col(0, 0, 0, .38, .38, .02); p.col(0, .05, .02, .03, .03, 1.05)
@hprop('tailor_shears', atlas='back', size=1024, kk=.7)
def _(p):
    """heavy tailor's shears, 28 cm, slightly open; the two halves are parts about the screw"""
    S_ = H('metal', 'B4B7B9', gloss=.78, tarnish=.35, rust=.12); L_ = H('paint', '17181A', under='8C8E90', chip=.7, gloss=.6, rust=.2, peel=0)
    def half(s, z):
        bl = [(-.010, -.006), (.02, -.0105), (.08, -.0088), (.140, -.0030), (.152, .0004), (.150, .0018), (.10, .0036), (.03, .0050), (.0, .0090), (-.012, .0085)]; plate(p, 0, 0, z, [[(x, y * s) for x, y in (bl if s > 0 else bl[::-1])]], .0032, S_, bev=.0009, seg=2)
        q = cr([(-.004, s * .004, z + .0028), (-.026, s * .0085, z + .0036), (-.045, s * .0160, z + .0048), (-.058, s * .0235, z + .0055)], 4); p.tube(q, [.0075, .0072, .0068, .0064, .0062, .0060, .0058, .0058, .0056, .0056, .0056, .0056, .0056], L_, seg=10, sx=.72)
        rx, ry, cx, cy = ((.034, .0165, -.090, s * .034) if s > 0 else (.024, .0170, -.080, s * .0345)); pts = [(cx + rx * cos(a) - .10 * ry * sin(a) * s, cy + ry * sin(a) + .16 * rx * cos(a) * -s, z + .0056) for a in np.linspace(0, 2 * pi, 30, endpoint=False)]; p.tube(pts, [.0056 + .0016 * abs(cos(a / 2 + .3)) for a in np.linspace(0, 2 * pi, 30, endpoint=False)], L_, seg=10, closed=True, sx=.85)
    for s, n, z in ((1, 'blade_a', .0004), (-1, 'blade_b', .0036)):
        with p.part(n, (0, 0, .004)):
            with p.at(rz=-s * 9): half(s, z)
    p.lathe(0, 0, .0062, [(.0080, 0), (.0080, .0016), (.0068, .0030), (0, .0034)], S_, seg=20); p.box(0, 0, .0094, .0120, .0014, .0008, BLK, r=0); p.fx = [('hand', (-.08, s * .034, .006), .035, 1) for s in (-1, 1)] + [('stain', (.03, 0, .004), .03, '8A7A60', .4)]
@hprop('pincushion', size=512, kk=.7)
def _(p):
    """wrist pincushion, pins with glass heads"""
    C_ = H('cloth', '7E2A2E', scale=.55, weave=1.2, fade=.5, grime=.5, gloss=.2); p.lathe(0, 0, .004, [(.018, 0), (.030, .004), (.034, .012), (.031, .021), (.020, .028), (.006, .0305), (0, .0300)], C_, seg=30, fn=lambda a, i: 1 + .035 * abs(cos(a * 4)) ** .5 * (1 if 0 < i < 5 else 0)); [p.tube([(.0345 * cos(a) * k, .0345 * sin(a) * k, z) for k, z in ((.55, .0045), (1.0, .0135), (.93, .0235), (.62, .0315), (.0, .0350))], .0007, H('cloth', 'D9B23C', scale=.2), seg=4) for a in np.linspace(0, 2 * pi, 8, endpoint=False)]; p.box(0, 0, .0, .034, .15, .0030, H('leather', '3A2A22', gloss=.35), r=.001); p.lathe(0, 0, .0028, [(.028, 0), (.028, .002)], H('card', '6A4A30'), seg=20); r = p.rnd
    for i in range(16): a, t = r.uniform(0, 6.3), r.uniform(.1, 1.0); d = Vector((cos(a) * t, sin(a) * t, 1.1 - .5 * t)).normalized(); o = Vector((cos(a) * t * .026, sin(a) * t * .026, .030 - .010 * t * t)); L = r.uniform(.008, .020); p.tube([o, o + d * L], .00032, H('metal', 'C9CBCC', gloss=.85), seg=4); p.ball(*(o + d * L), .0017, H('plastic', r.choice(('E8E4DA', 'A82A22', '2E4E7A', 'D9B23C', '1E1E20')), gloss=.9, scuff=0), seg=7, rings=5)
    p.fx = [('dust', .3)]
# ------------------------------------------------------------------ shafts, batteries, wrapped figures
def ringfold(z, rx, ry, n, amp, k, s, cx=0, cy=0): return [(cx + cos(a) * rx * (1 + amp * sin(k * a + s) + amp * .6 * sin((k * 2 + 1) * a + 2.1 * s)), cy + sin(a) * ry * (1 + amp * sin(k * a + s) + amp * .6 * sin((k * 2 + 1) * a + 2.1 * s)), z + .004 * sin(3 * a + s)) for a in np.linspace(0, 2 * pi, n, endpoint=False)]
def lofted(p, rows, mat, bot=True, top=True):
    n = len(rows[0]); vs = [q for r in rows for q in r]; fs = [[j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i] for j in range(len(rows) - 1) for i in range(n)]; p.add(vs, fs + ([[i for i in range(n)][::-1]] if bot else []) + ([[(len(rows) - 1) * n + i for i in range(n)]] if top else []), mat)
@hprop('figure_wrapped', atlas='back', size=1024, kk=2.2)
def _(p):
    """a shop figure under a dust sheet, tied at neck, waist and knees by somebody who did it carefully; one hand has worked itself free"""
    C_ = H('cloth', 'A39B86', scale=1.8, weave=.9, fade=.4, grime=.75); n = 44
    prof = [(1.90, .012, .012, .0, 0), (1.885, .055, .062, .03, 3), (1.855, .080, .092, .04, 3), (1.79, .092, .108, .04, 4), (1.71, .088, .104, .05, 4), (1.655, .070, .080, .09, 5), (1.625, .058, .064, .13, 6), (1.60, .062, .067, .13, 6), (1.57, .100, .080, .11, 6), (1.52, .175, .098, .07, 6), (1.46, .222, .112, .05, 6), (1.36, .240, .125, .05, 7), (1.22, .232, .125, .07, 8), (1.10, .205, .118, .10, 9), (1.055, .186, .110, .13, 9), (1.03, .188, .112, .13, 9), (.98, .212, .128, .09, 8), (.88, .228, .138, .07, 8), (.74, .220, .135, .09, 8), (.60, .196, .126, .12, 9), (.545, .172, .115, .15, 9), (.52, .174, .117, .15, 9), (.44, .200, .140, .11, 8), (.30, .222, .168, .11, 8), (.16, .245, .198, .12, 9), (.05, .270, .225, .13, 9), (.012, .285, .240, .14, 9)]; lofted(p, [ringfold(z, rx, ry, n, a, k, z * 3.1, .012 * sin(z * 2), .010 * cos(z * 3)) for z, rx, ry, a, k in prof[::-1]], C_, bot=False)
    S_ = H('cloth', 'B9A987', scale=.5, fade=.3)
    for z, rx, ry in ((1.628, .063, .069), (1.042, .200, .124), (.532, .186, .126)): p.tube([(rx * 1.05 * cos(a) + .012 * sin(z * 2), ry * 1.05 * sin(a) + .010 * cos(z * 3), z + .004 * sin(2 * a)) for a in np.linspace(0, 2 * pi, 26, endpoint=False)], .0036, S_, seg=6, closed=True); q = Vector((.012 * sin(z * 2) + .02, -ry * 1.10 + .010 * cos(z * 3), z)); [p.tube(cr([q, q + Vector((s * .022, -.012, .010)), q + Vector((s * .034, -.012, -.006)), q + Vector((0, -.004, 0))], 4), .0030, S_, seg=5) for s in (-1, 1)]; [p.tube(cr([q, q + Vector((s * .010, -.010, -.03)), q + Vector((s * .016, -.004, -.075))], 4), .0030, S_, seg=5) for s in (-1, 1)]
    bm = hand_mesh(cut=-.020); [setattr(f, 'smooth', True) for f in bm.faces]; bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=200)
    with p.at(-.262, -.035, .845, rx=168, ry=6, rz=-78): p.bm(bm, H('bone', 'CDBB9E', gloss=.62, chip=.8, under='A79C88', grime=.6))
    bs = H('metal', 'B9BCBE', gloss=.7, tarnish=.5, rust=.2); p.lathe(0, 0, 0, [(0, 0), (.170, 0), (.174, .002), (.174, .008), (.168, .010), (0, .012)], bs, seg=36); sticker(p, .06, -.155, 1.30, .070, .046, 'w2l_borrowed', gloss=.25, wear=.4, bow=.001); p.fx = [('dust', 1.), ('floor', .14, .9), ('stain', (.12, -.1, .3), .18, '7A6A4C', .5), ('stain', (0, 0, 1.9), .07, '8A7A5C', .5)]; p.col(0, 0, 0, .46, .30, 1.9)
@hprop('floor_grate', atlas='back', size=1024, kk=1.8)
def _(p):
    """walkway grating over the shaft; the plate is a part and can be lifted at the strap"""
    w, d = 1.30, .90; I_ = H('metal', '74787A', gloss=.42, tarnish=.7, rust=.55, grime=.8); plate(p, 0, 0, 0, [rrect(w, d, .004, 2), rrect(w - .07, d - .07, .003, 2)], .010, I_, bev=.0015)
    with p.part('grate', (-w / 2 + .04, 0, .004)):
        for y in np.linspace(-d / 2 + .042, d / 2 - .042, 26): p.box(0, y, .004, w - .078, .0045, .024, I_, r=0)
        for x in np.linspace(-w / 2 + .045, w / 2 - .045, 13): p.tube([(x, -d / 2 + .040, .0265), (x, d / 2 - .040, .0265)], .0032, I_, seg=5)
        [p.box(s * (w / 2 - .0415), 0, .004, .005, d - .076, .0255, I_, r=.001) for s in (-1, 1)]; p.tube(cr([(w / 2 - .10, -.05, .024), (w / 2 - .10, -.045, .030), (w / 2 - .10, .045, .030), (w / 2 - .10, .05, .024)], 4), .009, H('cloth', '4A4636', scale=1., weave=1.4), seg=6, sx=.25, up=(1, 0, 0))
    p.fx = [('floor', .03, .7), ('worn', (.1, 0, .03), .30, 'A5A8AA', .5), ('stain', (-.4, .2, .02), .2, '5A3A22', .6)]
@hprop('duct_mouth', atlas='back', size=1024, kk=2.6)
def _(p):
    """end of the return-air duct, big enough to crawl in; the grille is a part on two hinges, its screws are gone"""
    w, h, d = 1.04, 1.02, 1.16; z0 = .10; G = H('metal', '8E9294', gloss=.48, tarnish=.6, rust=.25, brushed=.3); GI = H('metal', '5A5D5E', gloss=.35, tarnish=.9, rust=.4, grime=.9); y0 = -d / 2 + .03
    for s in (-1, 1):
        p.grid(lambda u, v, s=s: (s * (w / 2 - .012 * sin(pi * u) * sin(pi * v)), y0 + (d - .03) * (u if s > 0 else 1 - u), z0 + h * v), 6, 6, G); p.grid(lambda u, v, s=s: (s * (w / 2 - .003 - .012 * sin(pi * u) * sin(pi * v)), y0 + (d - .03) * (1 - u if s > 0 else u), z0 + h * v), 6, 6, GI)
        for q in (.25, .75): p.tube([(s * (w / 2 + .000), y0 + .03 + (d - .10) * 0, z0 + h * q), (s * (w / 2 + .000), y0 + d - .06, z0 + h * q)], .004, G, seg=5) if False else None
    p.grid(lambda u, v: (w * (u - .5), y0 + (d - .03) * v, z0 + h - .014 * sin(pi * u) * sin(pi * v)), 6, 6, G); p.grid(lambda u, v: (w * (.5 - u), y0 + (d - .03) * v, z0 + h - .003 - .014 * sin(pi * u) * sin(pi * v)), 6, 6, GI); p.grid(lambda u, v: (w * (.5 - u), y0 + (d - .03) * v, z0), 4, 4, G); p.grid(lambda u, v: (w * (u - .5), y0 + (d - .03) * v, z0 + .003), 4, 4, GI); p.box(0, d / 2 - .004, z0 + .002, w - .008, .004, h - .008, BLK, r=0)
    for y in (y0 + .012, y0 + .56, d / 2 - .02):   # flanges with slips
        for s in (-1, 1): p.box(s * (w / 2 + .014), y, z0 - .02, .030, .026, h + .045, G, r=.002)
        for z in (z0 - .024, z0 + h): p.box(0, y, z, w + .058, .026, .028, G, r=.002)
    [p.box(x, y, 0, .06, .16, z0 - .02, H('wood', '8A6E4A', axis='y'), r=.003) for x in (-.40, .40) for y in (-.40, .42)]
    with p.part('grille', (-w / 2 - .01, -d / 2 + .012, z0 + h / 2)):
        yy = -d / 2 + .010; plate(p, 0, yy, z0 + h / 2, [rrect(w + .03, h + .02, .004, 2), rrect(w - .07, h - .08, .003, 2)], .016, G, bev=.002, axis='y')
        for i in range(17):
            with p.at(0, yy, z0 + .055 + i * (h - .11) / 16, rx=-35): p.box(0, 0, -.022, w - .07, .0016, .044, G, r=0)
        [p.box(x, yy + .004, z0 + .04, .006, .010, h - .08, G, r=.001) for x in (-.16, .16)]; [p.lathe(x, yy - .0082, z, [(.0065, 0), (.0065, .001)], BLK, seg=10, axis='y') for x in (.505,) for z in (z0 + .10, z0 + h - .10)]
    p.fx = [('hand', (.45, -d / 2, z0 + .55), .14, 1), ('dust', .9), ('scuff', z0, z0 + .10, .8), ('stain', (0, -.3, z0), .35, '3A3226', .5)]; p.col(-w / 2, 0, z0, .05, d, h); p.col(w / 2, 0, z0, .05, d, h); p.col(0, 0, z0 + h - .02, w, d, .05); p.col(0, d / 2 - .02, 0, w, .05, z0 + h); p.extra['crawl'] = [w - .06, h - .06]
@hprop('battery_rack', atlas='back', size=1024, kk=2., print_scale=1.4)
def _(p):
    """batteries of the emergency lamps: glass-clear cells on two steps, one shelf dry and furred at the poles"""
    W_ = H('paint', '5E6E66', under='7C7E80', chip=.5, gloss=.4, rust=.5); w, d = 1.56, .52
    for s in (-1, 0, 1):
        for y in (-1, 1): p.box(s * (w / 2 - .03), y * (d / 2 - .03), 0, .045, .045, 1.28 if y > 0 else .72, W_, r=.003)
        for z in (.12, .74): p.box(s * (w / 2 - .03), 0 if z < .5 else .10, z, .040, d - .10 if z < .5 else d - .26, .035, W_, r=.003)
    for z, y in ((.17, -.06), (.17, .08), (.79, .06), (.79, .20)): p.box(0, y, z - .018, w, .055, .035, W_, r=.003)
    r = p.rnd; J_ = H('plastic', 'B9BFA8', gloss=.75, yellow=.6, scuff=.4); LID = H('plastic', '2A2B2C', gloss=.4); PB = H('metal', '6E7072', gloss=.35, tarnish=.9); poles = []
    for j, (z, y) in enumerate(((.187, .01), (.807, .13))):
        for i in range(8):
            x = -.69 + i * .197; p.box(x, y, z, .165, .20, .255, J_, r=.005, seg=1); p.box(x, y, z + .255, .170, .205, .028, LID, r=.004, seg=1); p.box(x, y - .1008, z + .02, .148, .002, .16, H('metal', '4A4B4A', tarnish=1., gloss=.3), r=0); [p.quad(x - .066 + k * .0165, y - .1026, z + .10, .0040, .156, None, H('metal', '7A7C78', gloss=.3)) for k in range(9)]; p.lathe(x, y, z + .283, [(.020, 0), (.020, .010), (.016, .014), (0, .014)], H('plastic', ('8E2C25', 'B8B39A')[(i + j) % 5 == 0]), seg=10)
            for s, c in ((-1, 0), (1, 1)): q = (x + s * .055, y + .055 * (1 if i % 2 else -1) * s, z + .283); p.lathe(*q, [(.009, 0), (.009, .022), (0, .026)], PB, seg=7); poles.append((j, i, c, q))
        P_ = {(i, c): q for jj, i, c, q in poles if jj == j}
        for i in range(7): a, b = Vector(P_[i, 1]), Vector(P_[i + 1, 0]); p.box((a.x + b.x) / 2, (a.y + b.y) / 2, a.z + .010, abs(b.x - a.x) + .026, .020, .007, PB, r=.002)
    for (j, i, c, q) in poles[17:23:2]:   # white-blue bloom
        for k in range(7): a = r.uniform(0, 6.3); p.ball(q[0] + .012 * cos(a), q[1] + .012 * sin(a), q[2] + .008 + r.uniform(0, .014), r.uniform(.005, .009), H('foam', '9FB4AE', cell=1.4, grime=.2), seg=6, rings=4)
    cablerun(p, [(poles[0][3][0], poles[0][3][1], .49), (-.76, -.06, .54), (-.79, .10, .70), (-.76, .16, 1.0), (poles[16][3][0], poles[16][3][1], 1.11)], .008, H('rubber', '7E2420', gloss=.3)); cablerun(p, [(poles[15][3][0], poles[15][3][1], .49), (.74, .05, .56), (.80, .16, .62), (.80, .22, 1.10), (.70, .235, 1.26)], .008); cablerun(p, [(poles[31][3][0], poles[31][3][1], 1.11), (.72, .16, 1.17), (.72, .22, 1.24)], .008, H('rubber', '7E2420', gloss=.3))
    p.box(.60, .22, 1.10, .20, .06, .18, H('plastic', 'A5A69E', gloss=.35), r=.006); sticker(p, .60, .1895, 1.215, .12, .086, 'w2l_danger', wear=.6); lamp(p, .60, .189, 1.13, .008, 'emi_green', 'emi_charge'); p.fx = [('dust', .8), ('floor', .15, .6), ('drip', (.0, -.10, .79), .30, .06, 'B9C2B4', .6), ('stain', (.05, 0, .13), .16, '9AA89E', .6)]; p.col(0, 0, 0, w, d, 1.12); p.col(0, .22, 1.1, w, .08, .18)

@hprop('stock_cage', atlas='back', size=1024, kk=2.6, print_scale=1.6)
def _(p):
    """wire cage for stock, half full of flattened cartons tied in bales: room behind them for one who crouches; the gate is a part"""
    G = H('metal', '85888A', gloss=.45, tarnish=.6, rust=.55); w, d, h = 1.24, 1.04, 1.90; z0 = .14; r = p.rnd
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (w / 2 - .015), sy * (d / 2 - .015), z0, .030, .030, h - z0, G, r=.003); castor(p, sx * (w / 2 - .09), sy * (d / 2 - .09), .062, rz=r.uniform(-90, 90))
    for z in (z0, h - .03): [p.box(0, sy * (d / 2 - .015), z, w, .030, .030, G, r=.003) for sy in ((1,) if z > 1 else (-1, 1))]; [p.box(sx * (w / 2 - .015), 0, z, .030, d - .06, .030, G, r=.003) for sx in (-1, 1)]
    p.box(0, 0, z0 + .028, w - .05, d - .05, .010, 'mat_wood_raw', r=0)
    def mesh(a, b, zz0, zz1, nx, nz):
        a, b = Vector(a), Vector(b)
        for i in range(1, nx): q = a.lerp(b, i / nx); p.tube([(q.x, q.y, zz0), (q.x, q.y, zz1)], .0024, G, seg=3, caps=False)
        for i in range(1, nz): z = zz0 + (zz1 - zz0) * i / nz; p.tube([(a.x, a.y, z), (b.x, b.y, z)], .0024, G, seg=3, caps=False)
    mesh((-w / 2 + .015, -d / 2 + .03), (-w / 2 + .015, d / 2 - .03), z0 + .03, h - .03, 9, 16); mesh((w / 2 - .015, -d / 2 + .03), (w / 2 - .015, d / 2 - .03), z0 + .03, h - .03, 9, 16); mesh((-w / 2 + .03, d / 2 - .015), (w / 2 - .03, d / 2 - .015), z0 + .03, h - .03, 11, 16)
    with p.part('gate', (-w / 2 + .015, -d / 2 + .015, 1.0)):
        y = -d / 2 + .012; [p.tube([(x, y, z0 + .05), (x, y, h - .02)], .012, G, seg=8) for x in (-w / 2 + .035, w / 2 - .035)]; [p.tube([(-w / 2 + .035, y, z), (w / 2 - .035, y, z)], .012, G, seg=8) for z in (z0 + .05, 1.02, h - .02)]; mesh((-w / 2 + .035, y), (w / 2 - .035, y), z0 + .05, h - .02, 11, 16); p.box(w / 2 - .10, y - .012, .98, .11, .012, .08, G, r=.002); p.tube(bend([(w / 2 - .06, y - .02, 1.03), (w / 2 - .06, y - .045, 1.03), (w / 2 - .06, y - .045, .93)], .012, 4), .006, STL, seg=8); sticker(p, -.26, y - .013, 1.30, .20, .14, 'w2l_danger', wear=.6) if False else None
    for bx, by, W_, D_, H_, nn in ((-.24, -.22, .66, .42, .70, 13), (.30, -.24, .44, .40, .52, 10), (-.24, -.22, .62, .40, .46, 9)):   # bales: sheets on edge, tied
        zb = z0 + .04 + (.71 if nn == 9 else 0)
        for i in range(nn):
            yy = by - D_ / 2 + D_ * (i + .5) / nn; hh = H_ * r.uniform(.84, 1.0); ww = W_ * r.uniform(.86, 1.0)
            with p.at(bx + r.uniform(-.02, .02), yy, zb, rx=r.uniform(-2.2, 2.2), ry=r.uniform(-1.2, 1.2)): p.box(0, 0, 0, ww, D_ / nn * .82, hh, 'mat_carton', r=.003, seg=1)
        for x in (-.18, .18): p.tube([(bx + x * W_ / .66, by + sy * (D_ / 2 + .006), zb + zz) for sy, zz in ((-1, .0), (-1, H_ * .98), (1, H_ * .98), (1, .0))], .0045, H('cloth', 'B9A987', scale=.5), seg=5, closed=True)
    p.fx = [('hand', (w / 2 - .06, -d / 2, 1.0), .12, 1), ('scuff', z0, z0 + .16, 1), ('dust', .7)]; [p.col(s * (w / 2 - .015), 0, 0, .04, d, h) for s in (-1, 1)]; p.col(0, d / 2 - .015, 0, w, .04, h); p.col(-.24, -.22, z0, .68, .44, 1.2)
