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
        p.lathe(-r * .19, r * .30, r, [(0, 0), (r * .5, 0), (r * .86, 0), (r, r * .10), (r, r * .28), (r * .86, r * .38), (r * .5, r * .38), (0, r * .38)], RUB, seg=20, axis='x'); [p.prism(s * r * .30, r * .30, r, [(-r * .22, -r * .25), (r * .22, -r * .25), (r * .1, r * 1.15), (-r * .9, r * 1.15)], r * .07, STL, r=.0008, axis='x', seg=1) for s in (-1, 1)]; p.box(0, -r * .10, r * 2.12, r * 1.5, r * 1.5, r * .12, STL, r=.001); p.cyl(-r * .36, r * .30, r, r * .16, r * .72, STL, seg=10, axis='x', bev=.0006); p.lathe(0, -r * .1, r * 2.0, [(r * .5, 0), (r * .42, r * .13)], STL, seg=14)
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
        with p.part(n, None): pass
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
    with p.part('screen_1', (0, yf + .004, sz + sh / 2)): n, m = 12, 9; vs = [(sw * 1.02 * (i / n - .5), yf + .012 - .022 * (1 - (2 * i / n - 1) ** 2) * (1 - .5 * (2 * j / m - 1) ** 2) * (1), sz + sh / 2 + sh * 1.02 * (j / m - .5)) for j in range(m + 1) for i in range(n + 1)]; p.add(vs, [[j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i] for j in range(m) for i in range(n)], 'mat_tube_dark', uv=[(i / n, j / m) for j in range(m + 1) for i in range(n + 1)])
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
    with p.part('emi_clock'): p.box(.040, y + .0235, .620, .060, .003, .016, 'emi_green', r=0, seg=1)
    [p.box(-.03 + i * .030, y + .021, .583, .022, .008, .012, H('plastic', '3A3C3E', gloss=.4), r=.002) for i in range(4)]
    p.box(.225, y + .14, .567, .115, .10, .115, H('paint', '9A9C92', chip=.5, gloss=.4), r=.004); p.lathe(.255, y + .091, .645, [(.017, 0), (.017, .004), (.0125, .006), (.0125, .001)], BLK, seg=18, axis='y')
    with p.part('fuse_cap', (.255, y + .088, .645)): p.lathe(.255, y + .088, .645, [(.0115, 0), (.0115, .014), (.0100, .016), (0, .016)], BLK, seg=16, axis='y', fn=lambda t, i: 1 + (.06 * cos(t * 10) if i < 2 else 0))
    label(p, lambda u, q: (.225 + .088 * (u - .5), y + .0893, .586 + .0268 * q), 1, 1, 'w2l_fusehere', gloss=.4); p.lathe(.200, y + .0905, .645, [(.019, 0), (.019, .003), (.016, .003), (.015, -.006), (0, -.006)], H('plastic', 'E0DCCE', gloss=.4), seg=20, axis='y'); [p.cyl(.200 + s * .0065, y + .098, .645, .0022, .004, 'H|plastic|0A0A0A|gloss=0.1', seg=8, axis='y', bev=0) for s in (-1, 1)]
    if ex == 'a':   # tapes stand on the lowest shelf, leads bundled
        for i in range(8): p.box(-.29 + i * .031, .02, .165, .0265, .19, .106, H('plastic', ('1B1C1D', '26282A', '1B1C1D', '3A2A22')[i % 4], gloss=.4), r=.002); p.box(-.29 + i * .031, -.0762, .182, .018, .001, .070, H('paper', ('E4DCC6', 'D9D2BA')[i % 2]), r=0)
        p.tube([(.19 + (.075 + .004 * sin(a * 3)) * cos(a), .02 + (.075 + .003 * cos(a * 5)) * sin(a), .170 + .0045 * a / 2) for a in np.linspace(0, 8 * pi, 90)], .0042, CAB, seg=6); yellow_tie(p, .19, -.055, .182, .017, 'x', 3)
    else: p.box(-.13, .0, .165, .40, .33, .16, H('card', 'A8804E'), r=.003); p.box(-.13, .0, .325, .05, .335, .001, H('paper', 'CDB98A', gloss=.4), r=0); p.box(.20, -.02, .165, .16, .24, .09, H('plastic', '8A8C86', gloss=.3), r=.008); p.box(.20, -.02, .255, .155, .235, .006, H('plastic', '6E7070', gloss=.3), r=.002)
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
    C_ = H('card', 'A8804E'); p.box(-.13, .06, z0, .42, .44, .31, C_, r=.004); p.box(-.13, .06, z0 + .310, .055, .445, .001, H('paper', 'CDB98A', gloss=.4), r=0)
    with p.at(.20, .05, z0, rz=9): p.box(0, 0, 0, .25, .34, .22, H('card', '9A7446'), r=.004)
    with p.at(-.10, .05, z0 + .312, rz=-6): [p.box(.004 * (i % 2), 0, i * .021, .36 - .006 * i, .30, .022, H('cloth', ('5E6A72', '6A757C')[i % 2], scale=1.6, fade=.4), r=.010, seg=3) for i in range(4)]
    p.fx = [('hand', (s * w / 2, -d / 2, 1.15), .16, .9) for s in (-1, 1)] + [('scuff', .10, .22, 1), ('floor', .16, .6), ('dust', .6)]; p.col(0, 0, 0, .8, .7, .19); p.col(-w / 2, 0, .19, .04, .7, 1.55); p.col(w / 2, 0, .19, .04, .7, 1.55); p.col(0, d / 2, .19, .76, .04, 1.55)
@hprop('rolled_carpet', atlas='back', size=1024, kk=2.2)
def _(p):
    """remnant of the concourse carpet, tied with tape, one end flattened"""
    L, R = 2.96, .160; C_ = H('cloth', '6B2F33', '3E2A3A', scale=2.6, weave=1.3, stripe=34, fade=.4, grime=.7); BK = H('cloth', 'A08E6C', scale=3.5, weave=1.4, grime=.6); n, m = 22, 36
    def f(u, v): a = 2 * pi * v; x = L * (u - .5); r = R * (1 + .012 * sin(7 * u + 2 * a) + .02 * (u > .30) * (u < .34) * -1 - .035 * math.exp(-((u - .27) / .02) ** 2) - .035 * math.exp(-((u - .74) / .02) ** 2)); y, z = r * cos(a), r * sin(a); z = max(z, -.148); return (x, y * (1 + .10 * (1 - z / .16) * .3), z + .148 + .010 * sin(5 * u))
    p.grid(f, n, m, C_)
    for s, mat in ((-1, C_), (1, C_)):   # rolled ends: a spiral you can see into
        T = 5.2; k = 120; pts = [(.018 + (R - .022) * (i / k) , 2 * pi * T * i / k) for i in range(k + 1)]
        for off, mt in ((0, C_), (.0085, BK)):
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
    p.fx = [('worn', (x, y, .746), .16, '9C7B52', .55) for x, y in ((-.52, -.33), (.42, -.35), (-.1, .36), (.62, .30))] + [('stain', (x, y, .746), r, 'A98A60', .7) for x, y, r in ((-.3, -.12, .045), (.18, .10, .045), (.55, -.05, .05), (-.62, .22, .04))] + [('scuff', 0, .10, 1), ('burn', (.30, -.12, .746), .012, .9), ('burn', (.33, -.09, .746), .009, .8)]; p.col(0, 0, .66, 1.8, .9, .09); [p.col(s * .81, 0, 0, .06, .8, .66) for s in (-1, 1)]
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
    p.fx = [('hand', (s * .45, 0, .85), .16, .9) for s in (-1, 1)] + [('floor', .30, .6), ('scuff', .1, .3, .6), ('stain', (.2, -.3, .40), .16, '7A6240', .7), ('stain', (-.35, -.3, .7), .10, '8A7450', .6)]; p.col(0, -d / 2, .1, w, .04, .83); p.col(0, d / 2, .1, w, .04, .83); p.col(-w / 2, 0, .1, .04, d, .83); p.col(w / 2, 0, .1, .04, d, .83); p.col(0, 0, .1, w, d, .10)
@hprop('sewing_table', atlas='house', size=1024, kk=1.7, print_scale=1.5)
def _(p):
    """treadle table with an old machine; yellow thread still in the needle"""
    T = H('wood', '8E623A', dark='3E2414', axis='x', ring=70, gloss=.5, wear=.7, grime=.6); I_ = H('paint', '1E1F20', under='7A6A5A', chip=.5, gloss=.45, rust=.5); w, d = 1.18, .52; zt = .745; p.box(0, 0, zt - .026, w, d, .026, T, r=.006); p.box(0, 0, zt - .11, w - .10, d - .08, .085, T, r=.004)
    for s in (-1, 1): p.box(s * .43, -d / 2 + .035, zt - .100, .20, .012, .070, T, r=.003); p.ball(s * .43, -d / 2 + .024, zt - .065, .010, BR, seg=12, rings=8)
    for s in (-1, 1):   # cast-iron sides
        X = s * .47; p.tube(bend([(X, -.20, .02), (X, -.07, .30), (X, -.17, zt - .10)], .10, 6), .013, I_, seg=8); p.tube(bend([(X, .20, .02), (X, .07, .30), (X, .17, zt - .10)], .10, 6), .013, I_, seg=8); p.tube([(X, -.225, .018), (X, .225, .018)], .016, I_, seg=8); p.torus(X, 0, .47, .075, .008, I_, seg=20, sub=6, axis='x'); p.tube([(X, -.16, .60), (X, .16, .60)], .009, I_, seg=6); [p.lathe(X, q, 0, [(.014, 0), (.018, .010), (.010, .020)], I_, seg=10) for q in (-.215, .215)]
    p.tube([(-.47, .06, .30), (.47, .06, .30)], .010, I_, seg=8); 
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
