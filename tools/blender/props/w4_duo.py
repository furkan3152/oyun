"""The night for two: what two people carry, wind, hold and sit on. Measures from docs/tasarim/16, chapter 7. Things that lie in a hand say so in their text; everything else stands on its bottom centre, front = Unity +Z."""
import inspect
from w3_small import *
from w3_small import R_ as _R
import w3_cars
from w2_home_small import chain, padlock
UV4 = json.load(open(os.path.join(HERE, 'w4_uv.json')))['w4']; PRN.update(UV4)
MATS.update({'mat_w4_things': M(tex='T_w4_things.png', smooth=.22, detail=.4), 'mat_w4_plate': M(tex='T_w4_things.png', smooth=.52, metallic=.35, detail=.8), 'mat_w4_paper': M(tex='T_w4_things.png', smooth=.10, two=True, detail=0), 'mat_w4_photo': M(tex='T_w4_things.png', smooth=.70, detail=.3),
 'mat_w4_letter': M('CDBf9C'.upper(), .0, .38, None, 'T_rust_N.jpg', .45, 1.2, detail=1.0), 'mat_w4_letterback': M('5F5B53', .35, .30, None, 'T_rust_N.jpg', .8, 1.4, detail=1.0), 'mat_w4_paint_zoe': M('6F7F84', .12, .70, None, None, 1., 1., detail=.5), 'mat_w4_fog': M('C9D0D2', .0, .12, alpha=.42, two=True, detail=.5), 'mat_w4_dark': M('1B1A1C', .2, .35, None, 'T_rust_N.jpg', .4, 2., detail=.8)})
T4, P4, H4, B4 = 'mat_w4_things', 'mat_w4_plate', 'mat_w4_paper', 'mat_w4_photo'; ST, SD, RU, WR, WO, LEA = 'mat_steel', 'mat_steel_dark', 'mat_rust_metal', 'mat_paint_worn', 'mat_wood_raw', 'mat_leather_tan'; ROPE = 'mat_w2h_cord_sand'; LO, WEB = 'mat_w2h_linen_oat', 'mat_w2h_linen_mustard'
def ratio(n): return UV4[n][4]
def strap(p, pts, w, t, mat, col=None, up=None):
    "flat webbing along points; up = normal of its broad side at every point (or one for all)"
    P = [Vector(q) for q in pts]; n = len(P); vs, L = [], 0.; uv = []
    for i in range(n):
        d = (P[min(n - 1, i + 1)] - P[max(0, i - 1)]).normalized(); u = Vector(up[i] if isinstance(up, list) else up or (0, 0, 1)); u = (u - d * u.dot(d)).normalized(); s = d.cross(u); L += (P[i] - P[i - 1]).length if i else 0; t_ = MATS[mat]['tiling'] if not mat.startswith('mat_pal') else 1
        for a, b in ((-1, 1), (1, 1), (1, -1), (-1, -1)): vs.append(P[i] + s * a * w / 2 + u * b * t / 2); uv.append((L * t_, (a * .5 + .5) * w * t_))
    fs = [[i * 4 + j, i * 4 + (j + 1) % 4, i * 4 + 4 + (j + 1) % 4, i * 4 + 4 + j][::-1] for i in range(n - 1) for j in range(4)] + [[0, 1, 2, 3], [n * 4 - 1, n * 4 - 2, n * 4 - 3, n * 4 - 4]]; p.add(vs, fs, mat, col, uv=uv, smooth=False)
def bolt(p, x, y, z, r=.010, axis='z', col='gunmetal'): p.cyl(x, y, z, r, r * .8, STEEL, col, seg=6, bev=.001, axis=axis)
def rope(p, pts, r=.008, n=6, mat=ROPE): p.tube(cr(pts, n), r, mat, None, 7)
# ================================================================== the drum
def drum(p, R=.45, H_=.55, tagged=True):
    for z, s in ((0, 1), (H_ - .035, -1)):
        p.lathe(0, 0, z, [(.055, 0), (R - .03, 0), (R - .008, .004), (R, .012), (R, .026), (R - .008, .035), (R - .03, .031), (.055, .031)], WR, None, 40); [p.box(.245 * cos(a), .245 * sin(a), z - .006 if s > 0 else z + .029, .012, .012, .012, SD, r=.002) if 0 else None for a in ()]
        for i in range(6):          # pressed ribs of the flange
            a = i * pi / 3 + .26; zz = z + (.0325 if s < 0 else -.0015)
            with p.at(.25 * cos(a), .25 * sin(a), zz, rz=math.degrees(a)): p.box(0, 0, -.004, .27, .035, .010, WR, r=.004, seg=1)
        p.lathe(0, 0, z - (.012 if s > 0 else 0), [(.030, 0), (.070, 0), (.074, .004), (.074, .043), (.070, .047), (.030, .047), (.030, 0)], SD, None, 20)
    r = p.rnd; z0 = .038; rr = .0125; rows = int((H_ - .076) / (rr * 1.93)); [p.torus(0, 0, z0 + rr + i * rr * 1.93, .335 + (.004 if i % 2 else 0) + r.uniform(-.001, .002), rr, ROPE, None, 40, 7) for i in range(rows)]
    k = rows // 2; [p.torus(0, 0, z0 + rr + (i + .5) * rr * 1.93, .357, rr, ROPE, None, 40, 7) for i in range(k)]; ze = z0 + rr + (k - .5) * rr * 1.93       # second layer lies half way; its end is tied under itself
    rope(p, [(.357 * cos(a), .357 * sin(a), ze + .010 * i) for i, a in enumerate((-1.2, -1.0, -.8, -.6))] + [(.33, -.14, ze + .075), (.352, -.05, ze + .03), (.36, .02, ze - .04), (.375, .03, ze - .10)], rr * .92)
    for s in (-1, 1):       # two leather eyes, riveted through the upper flange: one for each pair of hands
        Y = (-.055, .055); L = [(s * (R - .065), Y[0], H_ - .006), (s * (R - .02), Y[0], H_ + .004), (s * (R + .020), Y[0] * .95, H_ - .010), (s * (R + .062), Y[0] * .62, H_ - .035), (s * (R + .078), 0, H_ - .046), (s * (R + .062), Y[1] * .62, H_ - .035), (s * (R + .020), Y[1] * .95, H_ - .010), (s * (R - .02), Y[1], H_ + .004), (s * (R - .065), Y[1], H_ - .006)]
        strap(p, cr(L, 3), .034, .0065, LEA, up=(0, 0, 1)); [p.cyl(s * (R - .045), y, H_ - .001, .010, .008, STEEL, 'brass', seg=10, bev=.002) for y in Y]
@prop('drum_winch', ao_dist=.5)
def _(p):
    """the drum of the sign winch: steel, .9 m across, rope on it, two leather eyes. The tag is on the UNDERSIDE (part of the model): turn it, or look when it hangs. Two carry it, 1.6 m from one to the other"""
    drum(p); w = .30; h = w / ratio('w4_tag_drum')
    with p.at(0, -.255, -.0065): p.box(0, 0, -.003, w + .006, h + .006, .004, SD, r=.001, seg=1); p.quad(0, 0, -.0036, w, h, 'w4_tag_drum', P4, '-z')
    p.extra.update(tag=[0, 0, .255], tag_faces='down', eyes=[[.51, .51, 0], [-.51, .51, 0]])
@prop('straps_lift', recenter=False, ao=False)
def _(p):
    """a lifting harness, WORN: over both shoulders, crossed on the back, one tail in front that ends in a hook. Origin = the upper chest bone's place on the spine line, 1.30 m above the floor for a person of 1.80; hang it on UpperChest"""
    fr, bk = -.150, .135
    for s in (-1, 1):
        L = [(s * .020, fr + .012, -.30), (s * .060, fr - .006, -.16), (s * .105, fr - .010, .0), (s * .125, fr + .010, .11), (s * .128, -.055, .195), (s * .115, .03, .205), (s * .085, bk - .02, .125), (s * .010, bk + .012, -.02), (-s * .085, bk, -.17), (-s * .150, bk - .055, -.26), (-s * .165, .0, -.29), (-s * .13, fr + .055, -.30), (-s * .03, fr + .008, -.305)]
        C = cr(L, 4); U = [Vector((q.x * .8, q.y * 1.1, max(0, q.z - .08) * 2.2)).normalized() for q in C]; strap(p, C, .046, .0035, WEB, up=[tuple(u) for u in U]); q = C[8]; p.box(q.x, q.y - .004, q.z, .056, .008, .034, STEEL, 'gunmetal', r=.003, seg=1)
    p.torus(0, fr + .002, -.315, .026, .0045, STEEL, 'steel', 16, 6, axis='y'); T_ = cr([(0, fr + .002, -.335), (0, fr - .018, -.44), (0, fr - .035, -.56), (0, fr - .040, -.62)], 4); strap(p, T_, .046, .0035, WEB, up=(0, -1, 0)); hook(p, 0, fr - .040, -.62); p.box(0, fr - .034, -.50, .054, .014, .050, STEEL, 'gunmetal', r=.004, seg=1)
def hook(p, x, y, z, s=1.):
    with p.at(x, y, z, sc=s): p.tube(cr([(0, 0, .012), (0, 0, -.025), (0, -.004, -.040), (.0, -.028, -.066), (0, -.030, -.092), (0, -.006, -.108), (0, .020, -.098), (0, .028, -.075)], 4), [.0075] * 26 + [.0065, .005, .003], STEEL, 'steel', 8); p.torus(0, 0, .014, .016, .005, STEEL, 'steel', 14, 6, axis='y')
@prop('straps_lift_folded')
def _(p):
    """the same harness, put down: webbing in a figure of eight, the hook on top"""
    P_ = [(.15 * sin(a) + .012 * sin(a * 2.3), .075 * sin(2 * a) + .006 * cos(a * 3.1), .012 + .0055 * a / pi * (1 + .1 * sin(a * 5))) for a in [i * pi / 9 for i in range(64)]]; strap(p, P_, .046, .0035, WEB, up=(0, 0, 1)); e = Vector(P_[-1]); strap(p, cr([e, e + V(.05, -.05, .004), e + V(.11, -.10, -.030), e + V(.16, -.11, -.045)], 4), .046, .0035, WEB)
    with p.at(e.x + .185, e.y - .115, .012, ry=-88, rz=10): hook(p, 0, 0, 0)
    p.box(-.06, .02, e.z - .002, .056, .040, .010, STEEL, 'gunmetal', r=.003, seg=1); p.torus(.02, -.02, e.z + .004, .026, .0045, STEEL, 'steel', 16, 6)
# ================================================================== the crate that fits one person
BODY = [((-.80, 0), (-.76, 0), .135), ((-.66, 0), (-.60, 0), .080), ((-.50, -.13), (-.50, .13), .125), ((-.50, 0), (.02, 0), .185), ((-.42, -.235), (.06, -.262), .068), ((-.42, .235), (.06, .262), .068), ((.02, -.085), (.42, -.095), .098), ((.02, .085), (.42, .095), .098), ((.42, -.095), (.82, -.085), .075), ((.42, .095), (.82, .085), .075), ((.80, -.085), (.86, -.10), .080), ((.80, .085), (.86, .10), .080)]
def bodyd(x, y):
    m = 9
    for (ax, ay), (bx_, by), r in BODY: dx, dy = bx_ - ax, by - ay; l = dx * dx + dy * dy; t = 0 if l < 1e-9 else max(0, min(1, ((x - ax) * dx + (y - ay) * dy) / l)); m = min(m, math.hypot(x - ax - t * dx, y - ay - t * dy) - r)
    return m
@prop('crate_hollow', ao_dist=.5)
def _(p):
    """a crate as they are made for something that must not move: padded to the rim, and in the padding the hollow of ONE person on the back, head to the left. Room to lie in, 28 cm deep. Lid: crate_lid_ribbed"""
    W, D, H_ = 2.1, .7, .7; n = 5
    for s in (-1, 1):
        for i in range(n): z = .06 + i * (H_ - .06) / n; h = (H_ - .06) / n - .006; p.box(0, s * (D / 2 - .012), z, W - .02, .022, h, WO, r=.003, seg=1); p.box(s * (W / 2 - .012), 0, z, .022, D - .05, h, WO, r=.003, seg=1)
        for x in (-W / 2 + .05, -.35, .35, W / 2 - .05): p.box(x, s * (D / 2 + .008), 0, .09, .020, H_, 'mat_wood_light', r=.004, seg=1); [p.cyl(x + q, s * (D / 2 + .018), z, .005, .003, STEEL, 'gunmetal', seg=6, bev=0, axis='y' if s < 0 else '-y') for q in (-.025, .025) for z in (.10, .34, .60)]
        [p.box(s * (W / 2 + .008), y, 0, .020, .09, H_, 'mat_wood_light', r=.004, seg=1) for y in (-.25, .25)]; p.tube(cr([(s * (W / 2 + .02), -.10, .50), (s * (W / 2 + .035), -.095, .46), (s * (W / 2 + .040), 0, .41), (s * (W / 2 + .035), .095, .46), (s * (W / 2 + .02), .10, .50)], 4), .010, ROPE, None, 7)
    [p.box(x, 0, 0, .09, D, .06, WO, r=.004, seg=1) for x in (-.8, 0, .8)]; bx(p, 0, 0, .055, W - .06, D - .06, .012, MT, 'brown', r=0)
    L, B = W - .048, D - .048; top = H_ - .035
    def f(u, v):
        x, y = (u - .5) * L, (v - .5) * B; d = bodyd(x, y); k = max(0, min(1, .5 - d / .075)); k = k * k * (3 - 2 * k); e = min(L / 2 - abs(x), B / 2 - abs(y)); tuft = .010 * abs(sin(pi * (x + y) / .115) * sin(pi * (x - y) / .115)) ** .5; return (x, y, top + .012 * min(1, e / .05) - .28 * k + tuft * (1 - k * .5) - .020 * (e < .004) + .004 * nz((x, y, 0), 5))
    p.grid(f, 92, 34, LO, metres=(L, B)); r = p.rnd
    for i in range(-9, 10):      # cloth buttons where the seams cross, only on the rim: the hollow is smooth
        for j in range(-3, 4):
            x, y = i * .115, j * .115
            if (i + j) % 2 == 0 and abs(x) < L / 2 - .05 and abs(y) < B / 2 - .04 and bodyd(x, y) > .055: p.ball(x, y, f(x / L + .5, y / B + .5)[2] + .001, .010, MT, 'tan', sc=(1, 1, .5), seg=8, rings=4)
    for s in (-1, 1): p.tube([(-L / 2, s * (B / 2 - .004), top + .004), (L / 2, s * (B / 2 - .004), top + .004)], .006, 'mat_w2h_linen_wine', None, 6); p.tube([(s * (L / 2 - .004), -B / 2, top + .004), (s * (L / 2 - .004), B / 2, top + .004)], .006, 'mat_w2h_linen_wine', None, 6)
    p.quad(.70, -D / 2 - .0245, .34, .30, .30 / PRN['stencil_fragile'][4], 'stencil_fragile', 'mat_prints'); p.extra.update(head='-x (Unity +x)', hollow_floor=round(top - .28, 3)); p.col(0, 0, 0, W, D, .39); [p.col(0, s * .335, .39, W, .03, .31) for s in (-1, 1)]; [p.col(s * 1.03, 0, .39, .04, D, .31) for s in (-1, 1)]
@prop('crate_lid_ribbed', ao_dist=.2)
def _(p):
    """the lid. Boards with ribs along their length: from the front one sees the front sides of the ribs, from behind the others, and each side carries its own chalk drawing. FRONT (Unity +Z) = the figure with the backpack finished, BACK = the figure with the bomber jacket. Head at Unity +X for both, lying"""
    W, D, n, h, z0 = 2.1, .7, 24, .019, .026; p.box(0, 0, 0, W, D, z0, WO, r=.003, seg=1); [p.box(x, 0, -.0, .10, D - .02, .001, WO, r=0) for x in ()]; s = D / n
    for reg, side_ in (('w4_chalk_d', 0), ('w4_chalk_z', 1)):
        u0, v0, u1, v1 = PRN[reg][:4]
        for i in range(n):
            y = -D / 2 + i * s; a, b = ((y, z0), (y + s / 2, z0 + h)) if side_ == 0 else ((y + s / 2, z0 + h), (y + s, z0)); k = lambda q: (q + D / 2) / D; lo, hi = (i / n, (i + 1) / n); vs = [(-W / 2 + .004, *a), (W / 2 - .004, *a), (W / 2 - .004, *b), (-W / 2 + .004, *b)]
            if side_ == 0: uv = [(u0, v0 + (v1 - v0) * lo), (u1, v0 + (v1 - v0) * lo), (u1, v0 + (v1 - v0) * hi), (u0, v0 + (v1 - v0) * hi)]
            else: uv = [(u0, v1 - (v1 - v0) * lo), (u1, v1 - (v1 - v0) * lo), (u1, v1 - (v1 - v0) * hi), (u0, v1 - (v1 - v0) * hi)]    # from behind the picture stands on its feet as well
            p.add(vs, [[0, 1, 2, 3]], T4, uv=uv, smooth=False)
    for sx in (-1, 1): p.add([(sx * (W / 2 - .004), -D / 2 + i * s / 2, z0 + (h if i % 2 else 0)) for i in range(2 * n + 1)], [([i, i + 1, i + 2] if sx > 0 else [i + 2, i + 1, i]) for i in range(0, 2 * n, 2)], WO, smooth=False); p.box(sx * (W / 2 + .011), 0, 0, .022, D + .02, .050, 'mat_wood_light', r=.004, seg=1)
@prop('flats_stage', ao_dist=.4)
def _(p):
    """two stage flats, one before the other, in front of a door: painted canvas on battens. Front = the audience's side; stays 2.1 m, closes 1.2"""
    for k, (x, y, m, tilt) in enumerate(((0.0, .070, 'mat_w2h_muslin', 0), (.05, -.012, 'mat_w2h_linen_oat', -1.5))):
        with p.at(x * .4, y, 0, rx=tilt):
            w, h = 1.16, 2.09; [p.box(s * (w / 2 - .035), 0, 0, .07, .024, h, WO, r=.003, seg=1) for s in (-1, 1)]; [p.box(0, 0, z, w - .14, .024, .07, WO, r=.003, seg=1) for z in (.0, h / 2, h - .07)]
            for s, z in ((-1, 0), (1, h - .30)):
                with p.at(s * (w / 2 - .19), .001, z + .15, ry=45 * s if z else -45 * s): p.box(0, .004, -.19, .05, .018, .38, WO, r=.003, seg=1)
            q = lambda u, v: ((u - .5) * w, -.0145 - .0035 * nz((u * 2, v * 3, k), 2, 3) * min(1, 9 * u * (1 - u)) - .001, v * h)
            p.grid(q, 10, 14, m, metres=(w, h))
            if k:       # painted on it: the wall of a parlour, bottle green below, a rail, two panels
                pt = lambda u0, u1, v0, v1, mm, o: p.grid(lambda u, v: (lambda c: (c[0], c[1] - o, c[2]))(q(u0 + (u1 - u0) * u, v0 + (v1 - v0) * v)), 8, 6, mm, metres=((u1 - u0) * w, (v1 - v0) * h))
                pt(0, 1, 0, .40, 'mat_w2h_velour_green', .0008); pt(0, 1, .40, .425, 'mat_w2h_linen_wine', .0014); pt(0, 1, .0, .055, 'mat_w2h_linen_black', .0014); [pt(a + .0, a + .36, .47, .92, 'mat_w2h_linen_sage', .0008) for a in (.09, .55)]; [pt(a, a + .36, .10, .36, 'mat_w2h_linen_black', .0012) for a in ()]
            [p.cyl(s * (w / 2 - .02), -.017, .1 + i * .19, .004, .002, STEEL, 'gunmetal', seg=6, bev=0, axis='y') for s in (-1, 1) for i in range(11)]
    p.bar((.42, .10, 1.45), (.50, .52, .01), .016, WO, None, 6); p.box(.50, .50, 0, .20, .16, .11, 'mat_w2h_tarp', r=.04, seg=2)
if 'palm' in (_B := json.load(open(HERE + '/w2_blood_uv.json'))):
    for _st in ('wet', 'dry'): MATS.setdefault(f'mat_w2_blood_{_st}', M('FFFFFF', 0., 1., f'T_w2_blood_{_st}_A.png', 'T_w2_blood_N.jpg', 1. if _st == 'wet' else .55, 1., detail=0, ms=f'T_w2_blood_{_st}_MS.png', cutout=True, two=True))
    for _nm, _st in (('print_hand', 'wet'), ('print_hand_dry', 'dry')):
        @prop(_nm, wall=True, ao=False)
        def _(p, st=_st):
            """a hand was here, just now (print_hand) or long ago (print_hand_dry): a thin card with a hard edge, pivot in its middle"""
            d = _B['palm']; u0, v0, u1, v1 = d['uv']; w, h = d['size']; p.add([(-w / 2, -.0012, -h / 2), (w / 2, -.0012, -h / 2), (w / 2, -.0012, h / 2), (-w / 2, -.0012, h / 2)], [[0, 1, 2, 3]], f'mat_w2_blood_{st}', uv=[(u0, v0), (u1, v0), (u1, v1), (u0, v1)]); p.extra.update(decal=True, wet='mat_w2_blood_wet', dry='mat_w2_blood_dry', mask='T_w2_blood_M')
# ================================================================== the hoist
@prop('hoist_wheel_set')
def _(p):
    """hand hoist, lower end: wheel on a post, centre 1.10 m high. `wheel` turns about its axle (local z in Unity); under it the second axle, bare: a square end where a crank would go"""
    for s in (-1, 1): p.box(s * .075, .10, 0, .030, .11, 1.42, WR, r=.004, seg=1)
    p.box(0, .150, 0, .18, .010, 1.42, WR, r=.002, seg=1); p.box(0, .10, 0, .34, .26, .016, SD, r=.003, seg=1); [bolt(p, x, y, .016, .013) for x in (-.14, .14) for y in (.0, .20)]; [p.box(0, .10, z, .18, .12, .014, SD, r=.002, seg=1) for z in (.30, .72, 1.40)]
    p.cyl(0, .16, 1.10, .024, .30, STEEL, 'steel', seg=16, axis='y'); [p.lathe(0, y, 1.10, [(.026, 0), (.055, 0), (.060, .006), (.060, .022), (.050, .028), (.026, .028)], SD, None, 18, axis='y') for y in (.045,)]
    p.cyl(0, .16, .52, .022, .24, STEEL, 'steel', seg=16, axis='y'); p.lathe(0, .045, .52, [(.024, 0), (.050, 0), (.055, .006), (.055, .022), (.046, .028), (.024, .028)], SD, None, 18, axis='y'); p.box(0, -.105, .5075, .025, .055, .025, STEEL, 'steel', r=.003, seg=1)
    with p.part('wheel', pivot=(0, -.10, 1.10)):
        y = -.10; p.torus(0, y, 1.10, .285, .0165, WR, None, 44, 10, axis='y'); p.lathe(0, y + .032, 1.10, [(0, 0), (.040, 0), (.046, .006), (.046, .054), (.040, .062), (0, .064)], SD, None, 18, axis='y')
        for i in range(5): a = 2 * pi * i / 5 + .3; p.tube([(.040 * cos(a), y, 1.10 + .040 * sin(a)), (.16 * cos(a + .05), y + .010, 1.10 + .16 * sin(a + .05)), (.285 * cos(a), y, 1.10 + .285 * sin(a))], [.014, .011, .012], WR, None, 8)
        p.cyl(.285 * cos(.3 + 2 * pi / 10), y - .012, 1.10 + .285 * sin(.3 + 2 * pi / 10), .013, .115, 'mat_wood_mid', seg=12, axis='y', r2=.016)
    p.extra.update(wheel='turn about local z', axle=[0, .52, .13]); p.col(0, .08, 0, .30, .24, 1.42)
@prop('hoist_brake')
def _(p):
    """upper end of the hoist: a toothed quadrant on a post, 1.2 m, and the long lever. `lever` turns about local x; upright = free, 38 degrees towards the front = brake on. The hole in quadrant and lever takes hoist_pin"""
    p.box(0, 0, 0, .24, .24, .014, SD, r=.003, seg=1); [bolt(p, x, y, .014, .011) for x in (-.09, .09) for y in (-.09, .09)]; p.box(.0, .02, 0, .08, .08, .86, WR, r=.005, seg=1)
    for s in (-1, 1):
        n = 13; A = [(.225 * cos(rad(50 + 80 * i / n)), .225 * sin(rad(50 + 80 * i / n))) for i in range(n + 1)]; p.prism(s * .026, 0, .82, [(-.030, -.02), (.030, -.02)] + [q for q in A] , .010, SD, r=.0015, seg=1, axis='x')
    for i in range(12): a = rad(54 + 72 * i / 11); p.box(0, .228 * cos(a), .82 + .228 * sin(a) - .006, .060, .012, .012, SD, r=.002, seg=1)
    p.cyl(-.055, 0, .82, .016, .11, STEEL, 'steel', seg=14, axis='x'); p.cyl(-.036, -.045, .985, .013, .012, MT, 'black', seg=12, axis='x', bev=0); p.torus(.033, -.045, .985, .016, .004, STEEL, 'steel', 14, 5, axis='x')
    with p.part('lever', pivot=(0, 0, .82)):
        p.box(0, 0, .78, .024, .042, .30, SD, r=.004, seg=1); p.tube([(0, 0, 1.06), (0, 0, 1.13), (0, 0, 1.20)], [.013, .013, .013], SD, None, 10); p.lathe(0, 0, 1.12, [(0, 0), (.016, 0), (.019, .01), (.018, .10), (.020, .125), (.014, .137), (0, .139)], MT, 'black', 14)
    p.extra.update(lever='x: 0 free, 38 on', pin=[0, .985, .045], lamp_place=[-.10, .8, 0])
@prop('hoist_pin', recenter=False)
def _(p):
    """the pin, 42 cm of steel with a ring and a bit of chain. Lies along local x, middle at the origin"""
    p.lathe(-.21, 0, .012, [(0, 0), (.006, .002), (.011, .020), (.011, .395), (.018, .397), (.018, .410), (.012, .420), (0, .420)], STEEL, 'steel', 14, axis='x'); p.torus(.222, 0, .008, .026, .0035, STEEL, 'steel', 18, 6); chain(p, cr([(.245, .0, .008), (.262, .03, .006), (.255, .07, .006), (.225, .09, .006)], 5), .022, .0022)
@prop('hoist_cab', ao_dist=.7)
def _(p):
    """the cab of the goods hoist: 1.7 x 1.0, sides 1.15 m, open at the top and at the front; slats, steel corners, a hand lamp on a hook (`lamp` carries the light, on from the start). Four hangers to a ring; the scene draws the rope from there"""
    W, D, H_ = 1.7, 1.0, 1.15; [p.box(-W / 2 + (i + .5) * W / 9, 0, .045, W / 9 - .006, D - .03, .026, WO, r=.003, seg=1) for i in range(9)]; [p.box(0, y, 0, W, .07, .045, SD, r=.004, seg=1) for y in (-.42, 0, .42)]
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (W / 2 - .02), sy * (D / 2 - .02), 0, .040, .040, H_, SD, r=.004, seg=1)
        for i in range(6): p.box(sx * (W / 2 - .012), 0, .10 + i * .178, .018, D - .08, .135, WO, r=.003, seg=1)
        p.box(sx * (W / 2 - .02), 0, H_ - .03, .045, D - .02, .030, SD, r=.004, seg=1)
    for i in range(6): p.box(0, D / 2 - .012, .10 + i * .178, W - .08, .018, .135, WO, r=.003, seg=1)
    p.box(0, D / 2 - .02, H_ - .03, W - .02, .045, .030, SD, r=.004, seg=1); p.box(0, -D / 2 + .012, .045, W - .08, .020, .060, SD, r=.003, seg=1)
    [p.bar((sx * (W / 2 - .02), sy * (D / 2 - .02), H_ - .01), (sx * .03, 0, H_ + .62), .008, STEEL, 'gunmetal', 7) for sx in (-1, 1) for sy in (-1, 1)]; p.torus(0, 0, H_ + .66, .045, .010, STEEL, 'gunmetal', 20, 7, axis='y')
    x, y, z = -.62, .40, H_ - .04; p.tube(cr([(x, y + .06, z), (x, y + .01, z + .03), (x, y - .03, z), (x, y - .03, z - .04)], 3), .005, STEEL, 'steel', 6); p.torus(x, y - .03, z - .06, .022, .003, STEEL, 'steel', 12, 5); p.lathe(x, y - .03, z - .36, [(0, 0), (.044, 0), (.048, .006), (.048, .022), (.044, .028), (0, .028)], SD, None, 14); p.lathe(x, y - .03, z - .12, [(.046, 0), (.050, .008), (.032, .034), (.012, .040), (0, .040)], SD, None, 14); [p.tube([(x + .046 * cos(a), y - .03 + .046 * sin(a), z - .34), (x + .054 * cos(a), y - .03 + .054 * sin(a), z - .23), (x + .046 * cos(a), y - .03 + .046 * sin(a), z - .11)], .0024, STEEL, 'steel', 4) for a in [i * pi / 3 for i in range(6)]]
    with p.part('lamp', pivot=(x, y - .03, z - .23)): p.lathe(x, y - .03, z - .332, [(0, 0), (.032, 0), (.036, .02), (.036, .18), (.030, .208), (0, .210)], 'emi_warm' if 'emi_warm' in MATS else 'emi_white', None, 14)
    p.extra.update(ring=[0, round(H_ + .66, 2), 0], lamp=[.62, round(z - .23, 2), -.37]); p.col(0, 0, 0, W, D, .075); [p.col(s * (W / 2 - .02), 0, .075, .045, D, H_ - .075) for s in (-1, 1)]; p.col(0, D / 2 - .02, .075, W, .045, H_ - .075)
@prop('grille_glass')
def _(p):
    """brass vent that lies in the glass floor: .40 x .30, bars wide enough for the crank to fall through, a ring to lift it by. The underside is made as well: somebody stands below it"""
    W, D, h = .40, .30, .030; BR = lambda *a, **k: p.box(*a, STEEL, 'brass', **{**dict(r=.0025, seg=1), **k})
    [BR(0, s * (D / 2 - .012), 0, W, .024, h) for s in (-1, 1)]; [BR(s * (W / 2 - .012), 0, 0, .024, D - .048, h) for s in (-1, 1)]; [BR(-W / 2 + .024 + (i + 1) * (W - .048) / 8, 0, .004, .009, D - .048, .022) for i in range(7)]; [BR(0, y, .002, W - .048, .010, .012) for y in (-.055, .055)]; BR(0, 0, .003, .070, .070, .024)
    p.torus(0, .012, h + .0005, .024, .0035, STEEL, 'brass', 20, 7); p.box(0, -.013, .024, .016, .010, .010, STEEL, 'brass', r=.003, seg=1); [p.cyl(sx * (W / 2 - .012), sy * (D / 2 - .012), h - .001, .0055, .002, STEEL, 'bronze' if 0 else 'brass', seg=8, bev=.0005) for sx in (-1, 1) for sy in (-1, 1)]; [p.ball(x, y, .001, .006, 'mat_rust_metal', None, sc=(1.5, 1, .4), seg=6, rings=4) for x, y in ((.10, .13), (-.15, -.12), (.17, .05))]
@prop('card_one_for_other')
def _(p):
    """the card in his window, folded so that it stands: ONE FOR THE OTHER. In the hand that letters every price here"""
    w = .23; h = w / ratio('w4_card_other')
    with p.at(0, -.028, 0, rx=-12): p.quad(0, 0, h / 2, w, h, 'w4_card_other', H4, '-y'); p.quad(0, .0012, h / 2, w, h, None, MT, 'y', ) if 0 else p.box(0, .0010, 0, w, .0012, h, MT, 'cream', r=0)
    with p.at(0, .058, 0, rx=16): p.box(0, 0, 0, w, .0012, h * 1.012, MT, 'cream', r=0)
@prop('comb', recenter=False)
def _(p):
    """tortoiseshell, one tooth missing. HELD: right hand, origin at the wrist, +z along the fingers, back of the comb in the grip, teeth away from the palm's heel"""
    with p.at(-.034, -.012, .098, rz=90, rx=8):
        n = 30; L = .165; [p.prism(0, 0, 0, [(-L / 2, 0), (L / 2, 0), (L / 2 + .003, .008), (L / 2 - .004, .016), (0, .019), (-L / 2 + .004, .016), (-L / 2 - .003, .008)], .0042, GL, 'brown', r=.0012, seg=1)]
        for i in range(n):
            x = -L / 2 + .004 + i * (L - .008) / (n - 1)
            if i != 19: p.prism(x, 0, 0, [(-.0009 if i > 13 else -.0014, .001), (.0009 if i > 13 else .0014, .001), (.0004, -.024), (-.0004, -.024)], .0030, GL, 'brown', r=0)
        [p.tube([(-L / 2, s * .0022, .0085), (L / 2, s * .0022, .0085)], .0009, GL, 'tan', 4) for s in (-1, 1)]
for _nm, _rg, _tx in (('photo_strip_half', 'w4_half_zoe', 'her'), ('photo_strip_half_2', 'w4_half_danny', 'him')):
    @prop(_nm)
    def _(p, rg=_rg):
        """half of a strip of four, cut lengthwise and not quite straight; lies with a slight curl. photo_strip_half = her half (he keeps it), photo_strip_half_2 = his half (she keeps it)"""
        w, L = .026, .144; c = lambda u: .0040 * (2 * u - 1) ** 2 + .0008; e = lambda u: .0006 * nz((u * 6, 0, 0), 1, 4); k = 1 if rg.endswith('zoe') else -1
        for up in (1, 0): p.grid(lambda u, v: ((u - .5) * w + (e(v) if (u < .5) == (k > 0) else 0), (v - .5) * L, c(v) + (.0003 if up else 0)), 1, 10, B4 if up else MT, None if up else 'ivory', region=rg if up else None, flip=not up)
# ================================================================== the sign deck
def letter(p, ch, x0, w, H_=2.42, z0=.10, d=.26, s=.34):
    F, B = 'mat_w4_letter', 'mat_w4_letterback'
    def slab(pts):
        with p.at(x0, 0, z0): p.prism(0, -d / 2 + .012, 0, pts, .024, F, r=.004, seg=1); n = len(pts); A = sum(pts[i][0] * pts[(i + 1) % n][1] - pts[(i + 1) % n][0] * pts[i][1] for i in range(n)); q = pts if A > 0 else pts[::-1]; vs = [(x, y, z) for x, z in q for y in (-d / 2 + .02, d / 2)]; m = len(q); fs = [[2 * i, 2 * ((i + 1) % m), 2 * ((i + 1) % m) + 1, 2 * i + 1] for i in range(m)]; p.add(vs, fs, F, smooth=False); vi = [(x, y, z) for (x, z), (cx, cz) in zip(q, inset(q, .012)) for (x, z) in ((cx, cz),) for y in (-d / 2 + .026, d / 2)]; p.add(vi, [f[::-1] for f in fs], B, smooth=False); p.add([vs[2 * i + 1] for i in range(m)] + [vi[2 * i + 1] for i in range(m)], [[i, (i + 1) % m, m + (i + 1) % m, m + i] for i in range(m)], B, smooth=False); bk = [(x, -d / 2 + .026, z) for x, z in q]; tri = __import__('mathutils').geometry.tessellate_polygon([[Vector((x, z, 0)) for x, z in q]]); p.add(bk, [list(t) if ((Vector(bk[t[1]]) - Vector(bk[t[0]])).cross(Vector(bk[t[2]]) - Vector(bk[t[0]]))).y > 0 else list(t)[::-1] for t in tri], B, smooth=False)
    if ch == 'I': slab([(0, 0), (s, 0), (s, H_), (0, H_)])
    if ch == 'L': slab([(0, 0), (w, 0), (w, s), (s, s), (s, H_), (0, H_)])
    if ch == 'E': m = H_ / 2; slab([(0, 0), (w, 0), (w, s), (s, s), (s, m - s / 2), (w * .86, m - s / 2), (w * .86, m + s / 2), (s, m + s / 2), (s, H_ - s), (w, H_ - s), (w, H_), (0, H_)])
    if ch == 'D':
        n = 12; O = [(w - H_ * .36 + H_ * .36 * cos(a), H_ / 2 + H_ / 2 * sin(a)) for a in [-pi / 2 + pi * i / n for i in range(n + 1)]]; I = [(w - H_ * .36 + (H_ * .36 - s) * cos(a), H_ / 2 + (H_ / 2 - s) * sin(a)) for a in [pi / 2 - pi * i / n for i in range(n + 1)]]; O = [(max(x, s), z) for x, z in O]; I = [(max(x, s), z) for x, z in I]; slab([(0, 0), (s, 0), (s, H_), (0, H_)]); slab([(s - .002, 0)] + O[0:] + [(s - .002, H_), (s - .002, H_ - s)] + I + [(s - .002, s)])
    # behind it: posts, struts to the deck, tubes, wire
    for x in ((x0 + s / 2,) if ch == 'I' else (x0 + s / 2, x0 + w - .22)):
        t = H_ * .93 if x < x0 + s else H_ * (.26 if ch == 'L' else .80); p.box(x, d / 2 + .045, 0, .055, .055, z0 + t, RU, r=.004, seg=1); p.bar((x, d / 2 + .06, z0 + t * .86), (x, d / 2 + .95, .03), .020, RU, None, 7); p.box(x, d / 2 + .95, 0, .16, .16, .022, RU, r=.003, seg=1); [p.box(x, d / 2 + .010, z0 + t * k, .05, .05, .04, RU, r=.003, seg=1) for k in (.12, .88)]
    tubes = {'I': [[(s / 2, .15), (s / 2, H_ - .15)]], 'L': [[(s / 2, H_ - .15), (s / 2, s / 2), (w - .12, s / 2)]], 'E': [[(w - .12, H_ - s / 2), (s / 2, H_ - s / 2), (s / 2, s / 2), (w - .12, s / 2)], [(s / 2, H_ / 2), (w * .86 - .12, H_ / 2)]], 'D': [[(s / 2, .16), (s / 2, H_ - .17), (w * .55, H_ - .17), (w - .20, H_ * .72), (w - .17, H_ / 2), (w - .20, H_ * .28), (w * .55, .17)]]}[ch]
    [p.tube([(x0 + a, .02, z0 + b) for a, b in L], .011, 'mat_w2h_lens_clear' if 0 else PL, 'ivory', 6) for L in tubes]; p.box(x0 + s / 2, .035, z0 + .9, .12, .09, .20, 'mat_w4_dark', r=.006, seg=1)
def inset(q, k):
    n = len(q); o = []
    for i in range(n): a, b, c = (Vector((*q[(i + j) % n], 0)) for j in (-1, 0, 1)); u, v = (b - a).normalized(), (c - b).normalized(); m, l = Vector((-u.y, u.x, 0)), Vector((-v.y, v.x, 0)); g = m + l; g = g / max(.3, g.dot(m)) if g.length > .01 else m; o.append((b.x + g.x * k, b.y + g.y * k))
    return o
@prop('sign_letters_back', recenter=False, ao_dist=.8)
def _(p):
    """the last four letters of MERRYFIELD on their frame, 2.5 m high, a gap of .40 m between L and D that one can look through. ORIGIN = the middle of that gap on the deck; front = the street, the players see the backs: open tin, struts, dead tubes. Parts letter_i, letter_e, letter_l, letter_d"""
    for ch, x0, w in (('I', -3.66, .34), ('E', -3.12, 1.30), ('L', -1.55, 1.35), ('D', .20, 1.35)):
        with p.part(f'letter_{ch.lower()}', pivot=(x0 + w / 2, 0, 0)): letter(p, ch, x0, w)
    for z in (.30, 1.42):       # the rails run behind all of them, not across the gap at eye height
        for a, b in (((-3.75, -.20), (.20, 1.60)) if z > 1 else ((-3.75, 1.60),)): p.box((a + b) / 2, .20, z, b - a, .045, .045, RU, r=.003, seg=1)
    p.tube(cr([(-3.7, .24, .36), (-2.8, .25, .31), (-1.6, .25, .37), (-.6, .26, .31), (.5, .25, .36), (1.4, .25, .33)], 6), .009, MT, 'black', 6); p.extra.update(gap=.40, seats=[[.20, .4, -.62], [-.70, .4, -.62]]); [p.col(x, .05, 0, w, .40, 2.52) for x, w in ((-3.49, .36), (-2.47, 1.32), (-.875, 1.37), (.875, 1.37))]
@prop('sign_arm', recenter=False, ao_dist=.6)
def _(p):
    """steel arm that carries the chair past the letters: 3.1 m high, reaches 2.4 m out to the front (the street). `arm` swings about the post (yaw). ORIGIN = foot of the post"""
    p.box(0, 0, 0, .50, .50, .020, RU, r=.004, seg=1); [bolt(p, x, y, .020, .016) for x in (-.19, .19) for y in (-.19, .19)]; p.cyl(0, 0, .02, .062, 2.60, WR, seg=18); [p.prism(0, 0, .02, [(.055, 0), (.23, 0), (.055, .34)], .014, RU, r=.002, seg=1, axis=a) for a in 'xy']; [p.prism(0, 0, .02, [(-.055, 0), (-.23, 0), (-.055, .34)], .014, RU, r=.002, seg=1, axis=a) for a in 'xy']
    with p.part('arm', pivot=(0, 0, 2.30)):
        p.lathe(0, 0, 2.22, [(.064, 0), (.082, 0), (.082, .10), (.064, .10)], SD, None, 18); p.cyl(0, 0, 2.60, .076, .50, WR, seg=18); p.box(0, -1.10, 2.96, .075, 2.62, .12, WR, r=.006, seg=1); p.bar((0, -.06, 2.30), (0, -1.45, 2.95), .028, WR, None, 10); p.bar((0, .15, 2.98), (0, .05, 2.66), .02, WR, None, 8)
        for y in (-2.33, .10): [p.box(s * .050, y, 2.86, .012, .14, .20, SD, r=.003, seg=1) for s in (-1, 1)]; p.lathe(-.030, y, 2.90, [(.014, 0), (.082, 0), (.086, .006), (.066, .024), (.066, .036), (.086, .054), (.082, .060), (.014, .060)], STEEL, 'steel', 22, axis='x'); p.cyl(-.062, y, 2.90, .012, .124, STEEL, 'gunmetal', seg=10, axis='x')
        rope(p, [(0, .17, .95), (0, .172, 1.8), (0, .176, 2.86), (0, .10, 2.978), (0, -.4, 2.974), (0, -1.6, 2.972), (0, -2.33, 2.976), (0, -2.405, 2.90), (0, -2.41, 2.60)], .0085, 4, ROPE); p.quad(0, -.0, 1.5, .001, .001, None, MT, '-y') if 0 else None
    p.extra.update(rope_end=[0, 2.60, 2.41], arm='yaw about the post'); p.col(0, 0, 0, .5, .5, .05); p.col(0, 0, .05, .14, .14, 3.0)
@prop('sign_winch', ao_dist=.5)
def _(p):
    """the winch of the sign deck: an A-frame on a plate with an empty cradle. The axle sticks out on BOTH sides, 1.02 m high, square ends: two cranks fit (`crank_second`, the desk's crank). Part `axle` turns about local x; part `drum` = the drum in its place, hidden until they have brought it"""
    p.box(0, 0, 0, 1.0, .9, .022, RU, r=.004, seg=1); [bolt(p, x, y, .022, .016) for x in (-.44, .44) for y in (-.38, .38)]
    for s in (-1, 1):
        x = s * .37; [p.box(x, y, 0, .06, .06, .001, RU, r=0) for y in ()]; [p.tube([(x, q * .36, .02), (x, q * .055, 1.04)], .027, WR, None, 4) for q in (-1, 1)]; p.box(x, 0, .42, .040, .50, .050, WR, r=.004, seg=1); p.lathe(x - .035, 0, 1.02, [(.028, 0), (.075, 0), (.080, .008), (.080, .062), (.075, .070), (.028, .070)], SD, None, 20, axis='x'); p.box(x, 0, 1.08, .055, .09, .10, SD, r=.006, seg=1); p.ball(x, 0, 1.19, .011, STEEL, 'brass', seg=8, rings=5)
    [p.bar((-.37, y, z), (.37, y, z), .018, WR, None, 8) for y, z in ((-.30, .22), (.30, .22), (.24, .42))]
    with p.part('axle', pivot=(0, 0, 1.02)):
        p.cyl(-.47, 0, 1.02, .026, .94, STEEL, 'steel', seg=16, axis='x'); [p.box(s * .505, 0, 1.0065, .090, .027, .027, STEEL, 'steel', r=.003, seg=1) for s in (-1, 1)]; R_1 = .10; [p.lathe(-.300, 0, 1.02, [(.026, 0), (R_1, 0), (R_1, .014), (.026, .014)], SD, None, 22, axis='x')]; [p.box(-.293, .108 * cos(a), 1.02 + .108 * sin(a) - .009, .014, .022, .018, SD, r=.002, seg=1) for a in [i * pi / 7 for i in range(14)]]
    with p.part('drum', pivot=(0, 0, 1.02)):
        with p.at(-.255, 0, 1.02, ry=90, sc=(.92, .92, .92)): drum(p)
    p.box(-.293, .155, 1.05, .016, .10, .024, SD, r=.003, seg=1); p.box(-.33, .20, .98, .05, .03, .14, SD, r=.004, seg=1)       # the pawl
    w = .22; [p.quad(x, -.392 + .0, z, w, w / ratio(n), n, P4, '-y') for x, z, n in ()]; p.box(0, -.335, .30, .26, .008, .11, SD, r=.002, seg=1); p.quad(0, -.3395, .355, .20, .20 / ratio('w4_plate_winch'), 'w4_plate_winch', P4, '-y'); p.extra.update(axles=[[.55, 1.02, 0], [-.55, 1.02, 0]], tag=[-.37, .78, .16]); p.col(0, 0, 0, .86, .8, 1.15)
@prop('crank_second', recenter=False)
def _(p):
    """a second crank, blackened, from a box of spares. ORIGIN = the square socket; +Z (Unity) goes away from the machine, the arm hangs down .21 m; turn it about local z"""
    p.lathe(0, .030, 0, [(0, .062), (.020, .062), (.026, .056), (.026, .004), (.022, 0), (.0195, 0), (.0195, .03), (0, .03)][::-1], FO, None, 14, axis='y'); p.box(0, .006, -.0135, .027, .040, .027, 'mat_w2h_dark', r=0) if 0 else None
    p.tube(cr([(0, -.018, 0), (0, -.022, -.05), (0, -.030, -.15), (0, -.034, -.21)], 4), [.014] * 6 + [.011] * 7, FO, None, 10); p.lathe(0, -.020, -.21, [(0, 0), (.018, 0), (.020, .004), (.020, .020), (.017, .024), (0, .024)], FO, None, 14, axis='y'); p.lathe(0, -.046, -.21, [(.012, 0), (.0165, .004), (.0195, .05), (.018, .10), (.0205, .120), (.013, .130), (0, .131)], GL, 'brown', 14, axis='y')
@prop('chair_bosun', ao_dist=.35)
def _(p):
    """the chair of the sign painter: a board, four ropes, a harness, a plate. Seat 46 cm above its lowest point; sit with the back to +y. `belt` = the harness across the lap, shown when closed"""
    W, D, z = .56, .30, .46; p.box(0, 0, z - .032, W, D, .032, 'mat_wood_mid', r=.010, seg=2); [p.box(x, 0, z - .062, .06, D + .02, .030, WO, r=.005, seg=1) for x in (-.21, .21)]; puff(p, 0, 0, z, W - .10, D - .04, .028, 'mat_leather_brown' if 'mat_leather_brown' in MATS else LEA, r=.012, crown=.008, n=3)
    p.box(0, -.18, 0, .44, .10, .022, WO, r=.005, seg=1); [p.tube(cr([(s * .20, -.15, z - .05), (s * .205, -.19, z * .5), (s * .20, -.18, .022)], 3), .006, ROPE, None, 6) for s in (-1, 1)]       # rest for the feet
    for sx in (-1, 1):
        for sy in (-1, 1): p.tube(cr([(sx * .23, sy * .11, z - .070), (sx * .235, sy * .112, z + .05), (sx * .215, sy * .085, z + .50), (sx * .10, sy * .035, z + 1.00), (sx * .012, sy * .006, z + 1.22)], 3), .0075, ROPE, None, 7); p.ball(sx * .23, sy * .11, z - .074, .015, ROPE, None, seg=8, rings=5)
        p.torus(sx * .172, 0, z + .66, .012, .003, STEEL, 'steel', 10, 5)
    p.torus(0, 0, z + 1.25, .034, .008, STEEL, 'gunmetal', 20, 7, axis='y'); p.torus(0, 0, z + 1.20, .018, .008, ROPE, None, 12, 6); bk = lambda q: [(s_ * .22, .085, q) for s_ in (-1, 1)]
    strap(p, cr([(-.222, .06, z + .34), (-.15, .15, z + .33), (0, .185, z + .325), (.15, .15, z + .33), (.222, .06, z + .34)], 4), .085, .006, LEA, up=[(-sin(rad(-60 + 120 * i / 16)) * -1, cos(rad(-60 + 120 * i / 16)), 0) for i in range(17)]); w = .17
    with p.at(0, -D / 2 - .003, z - .016): p.box(0, 0, -.026, w + .008, .003, .052 + .002, SD, r=.001, seg=1); p.quad(0, -.0022, 0, w, w / ratio('w4_plate_one'), 'w4_plate_one', P4, '-y')
    with p.part('belt', pivot=(0, 0, z + .2)): strap(p, cr([(-.224, .02, z + .28), (-.19, -.10, z + .20), (-.09, -.175, z + .17), (0, -.185, z + .165), (.09, -.175, z + .17), (.19, -.10, z + .20), (.224, .02, z + .28)], 4), .050, .005, LEA, up=[(sin(rad(-80 + 160 * i / 24)), -cos(rad(-80 + 160 * i / 24)), .25) for i in range(25)]); p.box(.03, -.192, z + .140, .055, .010, .052, STEEL, 'brass', r=.004, seg=1)
    p.extra.update(ring=[0, round(z + 1.28, 2), 0], seat=[0, z + .03, 0]); p.col(0, 0, z - .06, W, D, .10)
@prop('letters_seat', ao_dist=.4)
def _(p):
    """where the sign people had their lunch: a scaffold board on two ballast blocks, a folded tarp on it. Two sit on it side by side, .40 m high, 1.90 long"""
    [p.box(x, 0, 0, .28, .36, .20, 'mat_concrete' if 'mat_concrete' in MATS else 'mat_w2h_blocks', r=.012, seg=1) for x in (-.70, .70)]; [p.box(x, 0, .20, .26, .34, .145, 'mat_concrete' if 'mat_concrete' in MATS else 'mat_w2h_blocks', r=.012, seg=1) for x in (-.695, .71)]; [p.box(0, y, .345, 1.90, .155, .038, WO, r=.004, seg=1) for y in (-.080, .080)]; [p.box(s * .93, 0, .343, .030, .322, .043, STEEL, 'steel', r=.002, seg=1) for s in (-1, 1)]
    puff(p, .02, 0, .383, 1.30, .31, .020, 'mat_w2h_tarp', r=.009, crown=.004, n=9, wr=.004); p.cyl(.86, -.05, .383, .034, .095, STEEL, 'grey', seg=14, bev=.003)
# ================================================================== the way out of the front
@prop('front_steel_slits', ao_dist=.35)
def _(p):
    """the steel over the main doors, let down: 5.0 x 3.0. Slats between .40 and 1.80 have slits one can see and reach through. Every slat is its own part `slat_00` (lowest) .. `slat_19`: raise them one after the other, .15 each, and the light comes in strips. Rails and box stay"""
    W, H_, n = 5.0, 3.0, 20; h = H_ / n; G_ = WR
    prof = [(.000, 0), (-.013, .018), (-.018, .050), (-.018, .100), (-.013, .132), (.000, h)]
    for i in range(n):
        z = i * h
        with p.part(f'slat_{i:02d}', pivot=(0, 0, z)):
            if .40 <= z + h / 2 <= 1.80:
                z0, z1 = z + .050, z + .100; m = 14; cell = (W - .10) / m; rail = lambda P_: [p.grid(lambda u, v: ((u - .5) * (W - .04), P_[0][0] + (P_[1][0] - P_[0][0]) * v + o, z + P_[0][1] + (P_[1][1] - P_[0][1]) * v), 1, 1, G_, flip=o > 0, metres=(W, .03)) for o in (0, .012)]
                [rail(q) for q in list(zip(prof, prof[1:]))[:2] + list(zip(prof, prof[1:]))[3:]]
                [p.box(-W / 2 + .05 + j * cell, -.012, z0 - .001, .085 if 0 < j < m else .06, .013, z1 - z0 + .002, G_, r=.001, seg=1) for j in range(m + 1)]; [p.box(0, -.012, q, W - .04, .013, .004, SD, r=0) for q in (z0 - .002, z1 - .002)]
            else: [p.grid(lambda u, v, a=a, b=b: ((u - .5) * (W - .04), a[0] + (b[0] - a[0]) * v + o, z + a[1] + (b[1] - a[1]) * v), 1, 1, G_, flip=o > 0, metres=(W, .03)) for o in (0, .012) for a, b in zip(prof, prof[1:])]
            p.tube([(-W / 2 + .02, .006, z + .002), (W / 2 - .02, .006, z + .002)], .009, SD, None, 5)
            if i == 0: p.box(0, .006, 0, W - .04, .040, .040, SD, r=.004, seg=1); [p.tube([(x - .06, -.016, .02), (x - .05, -.045, .02), (x + .05, -.045, .02), (x + .06, -.016, .02)], .007, STEEL, 'steel', 6) for x in (-1.2, 1.2)]
    [p.box(s * (W / 2 - .01), .005, 0, .070, .085, H_, SD, r=.004, seg=1) for s in (-1, 1)]; p.extra.update(slats=n, step=h, slits=[.40, 1.80]); p.col(0, 0, 0, W, .06, H_)
@prop('chain_front', recenter=False, wall=True)
def _(p):
    """chain through both pull handles of the main doors, padlock closed. ORIGIN = between the two handles (.24 apart), front = away from the doors"""
    a = .12; L = [(-a - .035, -.030, .02), (-a - .040, .012, .01), (-a + .015, .018, .0), (-a + .040, -.030, -.005), (-.04, -.045, -.045), (.04, -.045, -.05), (a - .035, -.030, -.010), (a - .010, .016, 0), (a + .040, .010, .01), (a + .035, -.030, .015), (.05, -.058, -.012), (-.05, -.058, -.016), (-a - .03, -.036, .015)]; chain(p, cr(L, 6), .036, .0040); padlock(p, .0, -.056, -.045, rz=6, open_=False); chain(p, cr([(a + .03, -.036, .0), (a + .045, -.040, -.10), (a + .040, -.036, -.22)], 5), .036, .0040)
@prop('iron_bar', recenter=False)
def _(p):
    """90 cm of six-sided iron, one end flat, the other bent to a claw. Lies along local x, middle at the origin; works for either hand and for two people"""
    P_ = cr([(-.45, 0, .012), (-.40, 0, .012), (0, 0, .012), (.36, 0, .012), (.405, 0, .016), (.435, 0, .034), (.448, 0, .062)], 4); p.tube(P_, [.010, .0115, .0125, .013] + [.013] * (len(P_) - 6) + [.012, .010], FO, None, 6, sx=1.); p.box(-.462, 0, .0075, .050, .034, .008, FO, r=.002, seg=1, taper=(1, 1)); [p.prism(.449, s * .009, .060, [(-.006, 0), (.006, 0), (.002, .034), (-.003, .034)], .012, FO, r=.001, seg=1) for s in (-1, 1)]; p.tube([(-.10, 0, .012), (.10, 0, .012)], .0136, 'mat_w3_redpaint' if 0 else MT, 'black', 6)
def jack(p, hz):
    A = .185; dz = hz / 2 - .022; dx = math.sqrt(max(1e-4, A * A - (dz - .0) ** 2)); zc = hz / 2; p.box(0, 0, 0, .13, .10, .006, SD, r=.002, seg=1); [p.box(s * .058, 0, .003, .014, .10, .018, SD, r=.002, seg=1) for s in (-1, 1)] if 0 else None
    for sy in (-1, 1):
        for sx in (-1, 1): p.tube([(sx * .022, sy * .026, .022), (sx * dx, sy * .024, zc)], .016, WR, None, 4, sx=.30); p.tube([(sx * dx, sy * .024, zc), (sx * .022, sy * .026, hz - .022)], .016, WR, None, 4, sx=.30)
    for z in (.022, hz - .022): p.box(0, 0, z - .014, .085, .046, .028, SD, r=.004, seg=1); [p.cyl(sx * .022, -.036, z, .008, .072, STEEL, 'steel', seg=8, axis='-y') for sx in (-1, 1)]
    [p.box(s * dx, 0, zc - .017, .034, .050, .034, SD, r=.005, seg=1) for s in (-1, 1)]; p.cyl(-dx - .03, 0, zc, .0085, 2 * dx + .10, STEEL, 'steel', seg=10, axis='x'); p.torus(dx + .078, 0, zc, .013, .0045, STEEL, 'steel', 12, 6, axis='y'); p.box(0, 0, hz - .008, .10, .055, .008, SD, r=.002, seg=1); [p.box(0, s * .024, hz, .10, .007, .010, SD, r=.002, seg=1) for s in (-1, 1)]
@prop('scissor_jack')
def _(p):
    """the jack from her car, wound down: .12 m high, .40 long. Wound up: scissor_jack_up"""
    jack(p, .122)
@prop('scissor_jack_up')
def _(p):
    """the same jack at work under the steel: .34 m high"""
    jack(p, .34)
@prop('note_contractor', wall=True)
def _(p):
    """a sheet of the contractor on a panel, two strips of tape"""
    w = .21; h = w / ratio('w4_note_contractor'); p.grid(lambda u, v: ((u - .5) * w, -.0015 - .006 * max(0, abs(u - .5) * 2 - .75) * (1 - v) - .003 * v * (1 - v), (v - .5) * h), 6, 6, H4, region='w4_note_contractor'); [p.quad(s * .07, -.0030, h / 2 - .004, .045, .022, None, 'mat_w2h_paper' if 0 else 'mat_w4_fog', '-y') for s in (-1, 1)]
@prop('tag_winch')
def _(p):
    """what the old maintenance man tied to the empty winch, November 2019. Wire through the eyelet; reads from the front. Hung: pivot is its bottom centre"""
    w = .24; h = w / ratio('w4_tag_winch')
    with p.at(0, 0, 0, ry=2.5): p.grid(lambda u, v: ((u - .5) * w, -.004 * sin(pi * u) - .001, v * h), 8, 1, H4, region='w4_tag_winch'); p.grid(lambda u, v: ((u - .5) * w, -.004 * sin(pi * u) + .0002, v * h), 8, 1, MT, 'tan', flip=True); p.tube(cr([(-w / 2 + .011, -.006, h / 2), (-w / 2 - .004, -.008, h / 2 + .03), (-w / 2 + .02, .004, h + .03), (-w / 2 + .03, .006, h + .06), (-w / 2 + .014, .002, h + .07), (-w / 2 + .004, .004, h + .03), (-w / 2 + .011, .002, h / 2)], 4), .0011, STEEL, 'gunmetal', 4)
for _nm, _rg, _w in (('plate_one_person', 'w4_plate_one', .30), ('plate_winch_1', 'w4_plate_winch', .16), ('plate_chair_1', 'w4_plate_chair', .16)):
    @prop(_nm, wall=True)
    def _(p, rg=_rg, w=_w):
        """a small brass plate, struck letters, two screws"""
        h = w / ratio(rg); p.box(0, -.0015, -h / 2, w, .003, h, STEEL, 'brass', r=.001, seg=1); p.quad(0, -.0032, 0, w, h, rg, P4, '-y')
@prop('sign_co_deck', wall=True)
def _(p):
    """WINCH 1 over CHAIR 1, on one board beside the hatch"""
    p.box(0, -.006, -.105, .26, .012, .21, WR, r=.003, seg=1); [p.quad(0, -.0125, z, .20, .20 / ratio(n), n, P4, '-y') for z, n in ((.042, 'w4_plate_winch'), (-.042, 'w4_plate_chair'))]; [bolt(p, x, -.012, z, .006, 'y') for x in (-.115, .115) for z in (-.09, .09)]
# ================================================================== cars
MATS['mat_w4_belt'] = M('26262A', .0, .35, normal='T_w2_cord_N.jpg', ns=.6, tile=5.0, two=True, detail=.4)
_src = inspect.getsource(REG['car_mom'][0].__closure__[0].cell_contents if REG['car_mom'][0].__closure__ else REG['car_mom'][0]); _src = _src[_src.index('def _(p)'):].replace("mat_w3_paint_mint", "mat_w4_paint_zoe").replace("w3_plate_mom", "w4_plate_zoe").replace("mat_w3_seat_grey", "mat_w2h_velour_brown").replace("def _(p)", "def _zoe(p)", 1)
_ln = [l for l in _src.split('\n') if not any(k in l for k in ("'mat_plaid'", "GL, 'burgundy'", 'q.x - .012', "MT, 'cream', 4)", 'm.x + .031', '# dent in the', 'mat_w3_roadfilm'))]; _src = '\n'.join(_ln); _src = _src.replace("m = Vector(ws(.5, .90))", "m = Vector(ws(.5, .90))"); _g = dict(vars(w3_cars)); _g['TG'] = 'mat_w3_gloss'; MATS['mat_w4_gloss'] = M(tex='T_w4_things.png', smooth=.74, detail=.35)
exec(compile(_src.replace("'w4_plate_zoe', TG", "'w4_plate_zoe', 'mat_w4_gloss'"), 'w3_cars_zoe', 'exec'), _g)
def belts(p):
    for s in (-1, 1):
        x = s * .335; o = x + s * .255; strap(p, cr([(o, .30, 1.02), (o - s * .012, .20, .99), (o - s * .03, .16, .80), (o - s * .02, .16, .55), (o, .17, .36)], 4), .046, .0016, 'mat_w4_belt', up=(s, -.4, 0)); p.box(o, .315, .99, .030, .045, .06, DK_, r=.008, seg=1); p.box(o - s * .028, .150, .70, .010, .012, .050, STEEL, 'steel', r=.002, seg=1); p.box(x - s * .235, .02, .47, .022, .030, .085, DK_, r=.006, seg=1); p.box(x - s * .235, .02, .553, .014, .018, .004, PL, 'red' if 0 else 'darkred', r=.001, seg=1)
DK_ = 'mat_w4_dark'; _car = REG['car_mom'][1]
@prop('car_zoe_out', **_car)
def _(p):
    """her car in the rain in front of the doors: the same small hatchback people drive in this town, grey blue, her plate. Parts and axes as in car_mom (`door_l`, `boot`, `wiper_l`, `wiper_r`, `lamp_head`, `lamp_tail`); it has seats and dashboard: one can sit in it"""
    _g['_zoe'](p); belts(p)
@prop('car_zoe_in', **_car)
def _(p):
    """the same car for the scene that plays inside it: with `fog`, the breath of two people on the inside of the glass (show, or fade its material), a photo clipped to the sun visor, two cups. Seats as in car_zoe_out"""
    _g['_zoe'](p); belts(p); G = lambda yb, yt, v: V(.745 + (.565 - .745) * v ** 1.08 - .022, yb + (yt - yb) * v, .935 + .427 * v)
    with p.part('fog', pivot=(0, 0, 1.0)):
        for s in (-1, 1):
            for (a, c), (b, d) in (((-.76, -.255), (.18, .150)), ((.29, .250), (1.02, .88))): p.grid(lambda u, v: (lambda A, B: ((A.x * (1 - u) + B.x * u) * s, A.y * (1 - u) + B.y * u, A.z))(G(a, c, .07 + .85 * v), G(b, d, .07 + .85 * v)), 2, 2, 'mat_w4_fog', flip=s > 0)
        p.grid(lambda u, v: ((2 * u - 1) * (.70 + (.53 - .70) * v), -.885 + (-.352 + .905) * v - (.125 - .065 * v) * (1 - (2 * u - 1) ** 2) + .012, .950 + .400 * v), 8, 3, 'mat_w4_fog')
    [p.lathe(x, -.33, .405, [(0, 0), (.026, 0), (.036, .095), (.038, .098), (.034, .100), (0, .096)], MT, 'cream', 14) for x in (-.045, .045)]
# ================================================================== beds, cloth, small things
@prop('mattress', ao_dist=.35)
def _(p):
    """a single mattress on its long edge, the way two people carry it: .20 thick (local x), .90 high, 1.90 long (local z). Lying: turn it 90 degrees about z and lift it by .12. Cloth handles on both broad sides"""
    W, L, T_ = .90, 1.90, .20
    with p.at(0, 0, W / 2, ry=90):
        with p.at(0, 0, -T_ / 2): puff(p, 0, 0, 0, W, L, T_, 'mat_w2h_quilt_cream', r=.045, crown=.012, n=9, bulge=.010, wr=.006, pipe=.0065, both=True, seed=3, dent=(.0, -.30, .016, .34))
        for s in (-1, 1):
            for y in (-.55, .55): strap(p, cr([(s * (W / 2 + .006), y - .10, .0), (s * (W / 2 + .012), y - .085, .0), (s * (W / 2 + .032), y, .0), (s * (W / 2 + .012), y + .085, 0), (s * (W / 2 + .006), y + .10, 0)], 4), .035, .004, 'mat_w2h_linen_blue', up=(s, 0, 0))
            for x in (-.22, .22):
                for y in (-.62, -.21, .21, .62): p.ball(x, y, s * (T_ / 2 + .006), .013, 'mat_w2h_linen_blue', None, sc=(1, 1, .4), seg=8, rings=4)
        p.box(.27, -L / 2 - .006, -.03, .11, .002, .06, MT, 'cream', r=0)
@prop('washer_shell', ao_dist=.6)
def _(p):
    """a washing machine that has never washed: the shell of the show model on four castors, hollow, no back. One person fits, knees under the chin. `door` = glass door, hinge at Unity +X side; open by yaw"""
    W, D, H_ = .60, .57, .855; m = 'mat_w2h_white'; z0 = .085; y = -D / 2; R = .165; zc = z0 + .39; n = 28; hole = [(R * cos(2 * pi * i / n), zc + R * sin(2 * pi * i / n)) for i in range(n)]; e = W / 2 - .004
    with p.at(0, y, 0): panel(p, [(-e, z0), (e, z0), (e, z0 + .640), (-e, z0 + .640)], [hole[::-1]], .012, m, 'mat_w4_dark')
    for s in (-1, 1): p.box(s * (W / 2 - .006), 0, z0, .012, D - .002, H_ - z0 - .03, m, r=.004, seg=1); p.quad(s * (W / 2 - .0125), 0, (z0 + H_) / 2, D - .03, H_ - z0 - .06, None, 'mat_w4_dark', '-x' if s > 0 else 'x'); [p.box(s * (W / 2 - .025), q, z0, .025, .025, H_ - z0 - .03, 'mat_w4_dark', r=.002, seg=1) for q in (-D / 2 + .03, D / 2 - .015)]
    p.box(0, .003, H_ - .034, W, D + .006, .034, m, r=.010, seg=2); p.quad(0, 0, H_ - .035, W - .02, D - .02, None, 'mat_w4_dark', '-z'); bx(p, 0, 0, z0 - .012, W - .01, D - .01, .014, SD, r=.002); bx(p, 0, D / 2 - .012, z0, W - .02, .012, .05, SD)
    zp = z0 + .642; bx(p, 0, y + .004, zp, W - .006, .016, H_ - .034 - zp, PL, 'lightgrey', r=.003); p.quad(.05, y - .0045, (zp + H_ - .034) / 2, .46, .072, 'w2_washer', 'mat_w2h_prints_gloss'); p.lathe(.238, y - .004, (zp + H_ - .034) / 2, [(0, .028), (.024, .027), (.027, .020), (.029, 0)][::-1], PL, 'white', 18, axis='y')
    p.lathe(0, y - .004, zc, [(R + .030, 0), (R + .028, .010), (R + .006, .014), (R - .002, .006), (R - .002, -.02)], STEEL, 'lightgrey', 32, axis='y')
    with p.part('door', pivot=(-R - .025, y - .012, zc)): p.lathe(0, y - .012, zc, [(.118, .004), (.125, .016), (R + .012, .018), (R + .020, .010), (R + .020, .0), (R - .006, -.002), (.118, .0)], PL, 'lightgrey', 32, axis='y'); p.lathe(0, y - .012, zc, [(.120, .006), (.10, -.018), (.06, -.030), (0, -.034)][::-1], 'mat_w2h_deadscreen', None, 24, axis='y'); p.box(R - .002, y - .036, zc - .035, .022, .010, .07, PL, 'grey', r=.004, seg=1)
    for sx in (-1, 1):
        for sy in (-1, 1): q = V(sx * .235, sy * .215, 0); p.lathe(q.x - .012, q.y + .010, .030, [(0, 0), (.026, 0), (.030, .004), (.030, .020), (.026, .024), (0, .024)], MT, 'black', 16, axis='x'); [p.box(q.x + s * .017, q.y + .004, .024, .004, .034, .050, STEEL, 'steel', r=.001, seg=1) for s in (-1, 1)]; p.cyl(q.x, q.y, .066, .018, .008, STEEL, 'steel', seg=12)
    p.extra.update(eyes=[0, round(zc, 3), .29], door='yaw about its pivot'); p.col(0, 0, 0, W, D, H_)
@prop('band_collab', recenter=False, ao=False)
def _(p):
    """the orange band. Worn: ORIGIN = the wrist, +z along the fingers; it lies 3 to 7 cm above the wrist on the sleeve side. The same for left and right"""
    A, B, z0, z1 = .0335, .0265, -.072, -.034; n = 28; q = lambda u, k: (cos(2 * pi * u) * (A + k) * (1 + .012 * sin(6 * pi * u)), sin(2 * pi * u) * (B + k)); u0, v0, u1, v1 = PRN['w4_band'][:4]
    for a, b in ((0, .5), (.5, 1.)): p.grid(lambda u, v: (*[(lambda c: (c[1], c[0]))(q(b + (a - b) * u, .0016 + .0008 * sin(pi * v)))][0], z0 + (z1 - z0) * v), n // 2, 2, T4, region='w4_band')
    p.grid(lambda u, v: (*[(lambda c: (c[1], c[0]))(q(u, 0))][0], z0 + (z1 - z0) * v), n, 1, 'mat_w2h_linen_mustard'); [p.grid(lambda u, v: (*[(lambda c: (c[1], c[0]))(q(u, .0016 * v))][0], z), n, 1, 'mat_w2h_linen_mustard', flip=z == z0) for z in (z0, z1)]
@prop('plywood_door')
def _(p):
    """a sheet of plywood that the site people screwed over a door: 1.0 x 2.1, front = the side they left it from"""
    p.box(0, 0, 0, 1.0, .018, 2.1, 'mat_wood_raw', r=.002, seg=1); [p.cyl(x, -.009, z, .006, .003, STEEL, 'steel', seg=8, bev=.0005, axis='y') for x in (-.46, 0, .46) for z in (.05, .55, 1.05, 1.55, 2.05) if x or z in (.05, 2.05)]; [p.box(0, -.018, z, 1.06, .020, .095, WO, r=.003, seg=1) for z in (.48, 1.52)]; p.quad(.22, -.0105, 1.25, .24, .24 / PRN['stencil_fragile'][4], 'stencil_fragile', 'mat_prints') if 0 else None
WAVE = lambda u, v, t: .5 + .5 * nz((u * 1.3, v * 1.2, t * 1.7), 1.6, 5)
def air(k):
    "k 0..1: thrown up and out, belly full of air, coming down on the bed. u across, v from his hands (y +) to the far end"
    W, L = 1.5, 1.9; s = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(max(0, min(1, (x - a) / (b - a)))); hand = 1.25 - .57 * s(.25, .9, k) + .52 * sin(pi * min(1, k * 1.7 + .15)) * (1 - s(.3, .8, k)); far = lambda v: s(0, .55, k + .35 - .35 * v)
    def f(u, v):
        x = (u - .5) * W * (1 - .10 * (1 - s(.5, 1, k)) * v); y = L / 2 - v * L * (.62 + .38 * s(.0, .7, k)); belly = .62 * sin(pi * v ** (.75 + .3 * k)) * (1 - s(.45, 1., k)) * (.55 + .45 * sin(pi * u)); z = .60 + (hand - .60) * (1 - v) ** (1 + k) + belly + (.34 * (1 - k) * v * v if k < 1 else 0) + (.10 * (WAVE(u, v, k) - .5) + .020 * sin(u * 23 + v * 5)) * (.35 + .65 * (1 - k)) * (1 - s(.6, 1., k) * .72)
        over_ = max(0, abs(u - .5) * W - .47); z -= over_ * .95 * s(.72, 1, k); x -= math.copysign(over_ * .75 * s(.72, 1, k), u - .5); return (x, y, max(.12, z))
    return f
def airsheet(p, k, nu=24, nv=30):
    f = air(k); g = lambda u, v: (lambda q: (q[0], q[1], q[2] + .016 * nz((u * 3.1, v * 2.2, 1), 2, 7) + .010 * sin((u * 1.3 + v) * 19) * nz((u * 2, v * 2, 4), 1.5) + .007))(f(u, v)); p.grid(g, nu, nv, 'mat_w2h_linen_white', metres=(1.5, 1.9))
@prop('sheet_air', ground=None, recenter=False) if 0 else prop('sheet_air', recenter=False)
def _(p):
    """a bed sheet in the air, thrown by somebody who stands behind it (Unity -Z); hangs still in the picture. ORIGIN = the floor under the middle of the bed. Down: sheet_air_down. Moving: sheet_air_fall"""
    airsheet(p, .22)
@prop('sheet_air_down', recenter=False)
def _(p):
    """the same sheet where it comes to rest, on a bed 60 cm high"""
    airsheet(p, 1.)
@prop('sheet_air_fall', recenter=False, ao=False)
def _(p):
    """the same sheet as a clip: ten parts `f0`..`f9`, show one at a time, .12 s each (1.2 s from the hands to the bed)"""
    for i in range(10):
        with p.part(f'f{i}', pivot=(0, 0, .6)): airsheet(p, i / 9, 16, 20)
    p.extra.update(frames=10, step=.12)
@prop('rag_yellow')
def _(p):
    """a yellow cloth, folded once, used once: what he wipes the frames with"""
    f = lambda u, v, t: ((u - .5) * .26 + .012 * nz((u * 2, v * 2, t), 2), (v - .5) * .19 + .010 * nz((v * 2, u * 2, t + 3), 2), .004 + .011 * t + .016 * abs(nz((u * 2.3, v * 1.7, t), 2, 2)) * (1 if t else .5) + .010 * max(0, 1 - 3 * min(u, v, 1 - u)) * t * nz((u * 5, v * 5, 1), 1))
    [p.grid(lambda u, v: f(u, v, t), 14, 11, 'mat_plush_yellow' if 0 else 'mat_w2h_linen_mustard', metres=(.26, .19)) for t in (0, 1)]; p.grid(lambda u, v: (V(*f(u, 0, 0)) * (1 - v) + V(*f(u, 0, 1)) * v + V(0, -.012 * sin(pi * v), 0)), 14, 3, 'mat_w2h_linen_mustard', metres=(.26, .03), flip=False)
BL = 'mat_w2h_throw'
@prop('blanket')
def _(p):
    """a blanket, 1.4 x 1.0, dropped on the floor by somebody who had no time"""
    drape(p, 0, 0, .34, 1.4, 1.0, BL, 34, 26, 900, 48, stiff=7, bend=.35, thick=.010, hem=.012, sm=2, start=lambda u, v: ((u - .5) * 1.30, (v - .5) * .90, .05 + .10 * sin(u * 7) * sin(v * 5) + .05 * nz((u, v, 0), 5)), selfcol=True)
def lying(q, x, side=1):
    "invisible: somebody who sleeps on the side, head towards +y"
    q.ball(x, .02, .13, .17, MT, 'grey', sc=(.80, 1.5, .85)); q.ball(x, .34, .15, .16, MT, 'grey', sc=(.85, 1.1, 1.05)); q.ball(x + .06 * side, -.36, .12, .14, MT, 'grey', sc=(.9, 1.9, .85)); q.ball(x - .05 * side, -.80, .08, .10, MT, 'grey', sc=(.9, 2.3, .8))
@prop('blanket_body', recenter=False)
def _(p):
    """the same blanket over one person who lies on the side, head towards Unity -Z; covers shoulders to shins. ORIGIN = the floor under the hips"""
    drape(p, 0, -.10, .46, 1.0, 1.4, BL, 30, 40, 1100, 60, stiff=7, bend=.35, thick=.010, hem=.012, sm=2, col_extra=lambda q: lying(q, 0))
@prop('blanket_two', recenter=False)
def _(p):
    """the same blanket over two people back to back: it is too small for that. ORIGIN = the floor between them"""
    drape(p, 0, -.10, .48, 1.4, 1.0, BL, 40, 30, 1200, 60, stiff=7, bend=.35, thick=.010, hem=.012, sm=2, col_extra=lambda q: (lying(q, -.21, -1), lying(q, .21, 1)))
@prop('mannequin_hand_sewn', recenter=False)
def _(p):
    """a shop figure's right hand for the moment when somebody turns the view to it: a cut across the palm, sewn with tiny yellow stitches that a thumb can count. ORIGIN = the wrist, fingers to the front, palm DOWN; for a left hand scale x by -1"""
    from mathutils.bvhtree import BVHTree
    h = json.load(open(os.path.join(HERE, 'w2_tools_hand.json'))); bm = bmesh.new(); vs = [bm.verts.new(v) for v in h['v']]
    for f in h['f']:
        try: bm.faces.new([vs[i] for i in f])
        except ValueError: pass
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=(0, -.030, 0), plane_no=(0, 1, 0), clear_inner=True)
    f = bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=200)['faces']; bmesh.ops.inset_region(bm, faces=f, thickness=.0022, depth=0); bmesh.ops.inset_region(bm, faces=f, thickness=.0008, depth=-.0055); t = BVHTree.FromBMesh(bm); j = {k: Vector(v) for k, v in h['j'].items()}
    a, b = j['2-1'].lerp(j['5-1'], -.12), j['5-1'].lerp(j['2-1'], -.10); w = Vector((0, .0, 0)); a, b = a * .80, b * .58; n = 40; line = []
    for i in range(n + 1):          # the line of the cut, laid on the palm from below
        u = i / n; q = a.lerp(b, u) + Vector((0, .004 * sin(pi * u) + .0008 * sin(9 * u), 0)); c, nn, _, _ = t.ray_cast(Vector((q.x, q.y, -.2)), Vector((0, 0, 1))); line.append((c, nn))
    for v in bm.verts:              # its lips are drawn together and stand up a little; between them it is deep
        if v.normal.z < .2:
            d = min((v.co - c).length for c, _ in line)
            if d < .006: v.co += v.normal * .0007 * (1 - d / .006)
    M0 = rot(0, 0, 180); old = p.M; p.M = p.M @ M0; p.bm(bm, 'mat_porcelain'); L = [c + nn * .0005 for c, nn in line]; p.tube(L, [.0002 + .0011 * min(1, 6 * min(i, n - i) / n) for i in range(n + 1)], 'mat_pal_matte', 'black', 6)
    k = 13; Y = 'mat_pal_matte'
    for i in range(k):              # every stitch goes over and comes up again a little further on; one is not quite straight
        u = (i + .7) / (k + .4); m = int(u * n); c, nn = line[m]; tg = (line[min(n, m + 1)][0] - line[max(0, m - 1)][0]).normalized(); s = tg.cross(nn).normalized(); sl = tg * (.0010 + (.0012 if i == 8 else 0)); q = lambda x, z: c + s * x + sl * (x / .0036) + nn * z
        p.tube([q(-.0040, -.0006), q(-.0034, .0010), q(-.0012, .0022), q(.0012, .0022), q(.0034, .0010), q(.0040, -.0006)], .00062, Y, 'mustard', 6)
    c, nn = line[-3]; p.ball(*(c + nn * .0016), .0017, Y, 'mustard', seg=8, rings=5); [p.tube([c + nn * .0016, c + nn * .003 + Vector((x * .5, .004, 0)), c + nn * .0022 + Vector((x, .009, 0))], .0005, Y, 'mustard', 5) for x in (-.003, .002)]
    W = lambda v: [round(x, 4) for x in (p.M @ v)]; p.extra.update(cut=[W(line[0][0]), W(line[-1][0])], palm='down', stitches=k); p.M = old
