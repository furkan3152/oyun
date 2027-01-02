"""The night for two: hands, a drum and a mattress between two people, the hoist, the sign deck, the steel in front of the doors, a small car.
Most of it happens at arm's length and is quiet. What is heavy sounds heavy, and nothing here is a cartoon."""
from near import *
import m_mech as mm, m_cars as mc, m_house as mh, m_human as hu, m_work as mw
from m_feet import base, onset
G = "The night for two"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 14); k.setdefault("cls", "foley"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 16); k.setdefault("cls", "loop"); return loop(name, **k)
def put(o, y, at, g=1.0):
    "into a loop: what hangs over the end goes on at the beginning"
    np.add.at(o, (int(at * SR) + np.arange(len(y))) % len(o), y * g)
again = mm.again
WOOD, COAT, HEAVY, BAG = "red_creaks|R29-31-Slow Wood Floor Creaks", "red_foley2|R18-05-Put On and Take Off Coat", "red_foley2|R18-14-Heavy Clothing Movement in Room", "red_foley1|R17-26-Canvas Bag"
LEATHER, RATTLE, CLANK, SPRING = "red_foley1|R12-62", "red_metal|R16-43-Metal Rattling and Dragging", "red_metal|R27-37-Metal Clanks and Hits", "gold39|G39-10-Metal Spring Stretching"
def rattle(a, d, e, semi=0, lo=140, hi=6500): return shape(cut("red_metal", "R16-43", a, a + d * 2 ** (semi / 12) + .1, semi, lo, hi), e, 60)[:len(e)]
def clank(k, semi=0, d=.45): a = (1.35, 17.60, 20.34, 25.92)[k % 4]; return cut("red_metal", "R27-37", a, a + d, semi, 110, 8000, o=.12)
def drum(r, sec=.7, hard=.4, g=1.0):
    "an empty steel winch drum, 0.9 m, on cast flanges: dull, wide, a short dark ring. Never a gong"
    q = np.random.default_rng(1996); f, d, a = plate_modes(q, 66, 60, .16, .55); return norm(modal(strike(sec, r, hard, .4), f * r.uniform(.985, 1.015), d * r.uniform(.8, 1.1), a * r.uniform(.4, 1, len(a)))) * g
def skin(r, s, e, semi=0): return norm(svf(white(s, r), 1000 + 700 * e, .8, "bp") * e ** 1.3) + .7 * norm(lp(rub(r, s, e, "coat", semi, 160, 2600), 2200))
def palm(r, i, semi=-7): return lp(pitch(A("misc58", "Hand_Clap_02"), semi + .5 * (i % 3)), 1500)[:n_(.12)]
def hum(notes, slow, spk=False, r=None):
    "he hums with his mouth shut, in his chest, behind four centimetres of plush"
    o = np.zeros(n_(sum(d for _, d in notes) + 1.0)); at = 0
    for m, d in notes:
        s = d * .97; t = t_(s); f = 440 * 2 ** ((m - 24 - 69) / 12) * .985 * (1 + .011 * np.sin(TAU * 4.4 * t) * np.minimum(1, t / .5)) * np.interp(t, [0, .08], [.965, 1]); v = formants(glottis(f, r, .009, .05), (270, 760, 2100, 3100), (70, 120, 200, 300), (1, .30, .07, .03))
        add(o, norm(v) * seg(s, [(0, 0), (min(.09, s * .3), 1), (s * .7, .85), (s - .02, .0), (s, 0)]), at); at += d
    return o
# ================================================================ 7.1 he shows how it is done
@K("arm_raise", n=2, cls="enemy", dist=20, src=[HEAVY], desc="a very large plush arm goes up slowly and stays there: pile, one seam, the glove settles (.9 s)")
def _(r, i): s = .84; e = bell(s, .45, .8); return room(mix((norm(fur(r, s, e, .7, 1.5)), 0, 0), (rub(r, s, e, "heavy", -4, 90, 1800), 0, -5), (tick(r, 1300, .003, 420), .52 + .06 * i, -17), (porc_hit(r, .7, .3, 1.8, .1, .6), .80, -16)), "small", .16, .3)
# ================================================================ 7.2 friends
@K("friend_wake", dist=10, cls="human", src=hu.BS + [HEAVY], desc="somebody comes back into the place where a figure stood: a breath like after a long dive, and cloth that is warm again (1.6 s)")
def _(r, i): return room(mix((hu.breath(r, .52, "gasp", 1.0, 0, .05), .05, 0), (hu.breath(r, .85, "out", .8, .15), .68, -4), (rub(r, .7, bell(.7, .4), "heavy", 0, 150, 4000), .12, -7), (rub(r, .5, bell(.5, .3), "coat", 1, 250, 4500), .85, -11), (thump(r, 96, .025, .14, .3), .5, -14)), "small", .10, .25)
@K("blanket_on", n=2, dist=10, src=[HEAVY, COAT, "dc_objects|Pillow, Fluff"], desc="a wool blanket is laid round somebody's shoulders, and pulled together in front (1.0 s)")
def _(r, i): return dry(mix((rub(r, .55, bell(.55, .35), "heavy", -2, 110, 2600), 0, -2), (norm(svf(white(.4, r), 420 + 700 * bell(.4, .4), .7, "bp") * bell(.4, .4)), 0, -8), (mh.pillow(i, -4), .34, -5), (rub(r, .42, bell(.42, .5), "coat", -2, 150, 2800), .52, -5)), .08)
@K("blanket_off", n=2, dist=10, src=[HEAVY, "dc_objects|Pillow, Fluff"], desc="the blanket comes off (.6 s)")
def _(r, i): return dry(mix((rub(r, .5, bell(.5, .25), "heavy", 0, 130, 3400), 0, 0), (norm(svf(white(.45, r), 500 + 1200 * bell(.45, .3), .7, "bp") * bell(.45, .3)), 0, -7), (mh.pillow(i + 2, -5), .40, -8)), .08)
# ================================================================ 7.3 carried by two
@K("strap_creak", n=4, dist=12, src=[LEATHER, BAG], desc="the webbing of a carrying strap takes the weight: leather, a stitched seam, the shoulder under it (.4 to .8 s)")
def _(r, i): s = (.42, .55, .68, .80)[i]; e = bell(s, (.3, .5, .4, .6)[i], .7); q = trim(mm.creak(r, s, 0, e * .45, body=((520, 6, 2), (1300, 5, 1.5))), -38); return dry(mix((rub(r, s, e, "leather", -3, 110, 3800), 0, 0), (rub(r, s, e, "canvas", -1, 160, 3000), .02, -6), (hp(q, 260), .05, -13)), .07)
DR = [CLANK, RATTLE, WOOD]
@K("drum_lift", n=2, cls="prop", dist=26, src=DR + [LEATHER], desc="two people take the drum up: it lets go of the floor, the rope end knocks once, the straps answer (.8 s)")
def _(r, i): return room(mix((rattle(3.2 + i, .22, bell(.22, .5), -4), 0, -7), (drum(r, .6, .22), .16, -3), (thump(r, 84, .03, .16, .4), .16, -7), (rub(r, .45, bell(.45, .5), "leather", -4, 110, 3200), .12, -6), (tick(r, 700, .007, 210), .36, -10), (rub(r, .3, bell(.3), "heavy", -1, 160, 3000), .4, -13)), "corridor", .13, .5)
@K("drum_set", n=2, cls="prop", dist=28, src=DR, desc="set down with care, one flange first, then the other (.9 s)")
def _(r, i): return room(mix((drum(r, .6, .28), 0, -3), (thump(r, 72, .045, .25, .4), 0, -2), (rattle(5.0 + i, .2, bell(.2, .4), -4), .08, -10), (drum(r, .6, .25), .27 + .04 * i, -5), (thump(r, 64, .05, .28, .4), .27 + .04 * i, -4), (rub(r, .3, bell(.3, .2), "leather", -2, 120, 3400), .38, -12)), "corridor", .15, .6)
@K("drum_drop", n=2, cls="impact", dist=60, src=DR + ["metalwood|metal_slam_01"], desc="a hundred and forty pounds of steel out of two hands, half a metre down. It rolls a hand's breadth and lies. He has heard that (1.4 s)")
def _(r, i): return room(mix((drum(r, .9, .62), 0, 0), (thump(r, 46, .11, .55, .7), 0, 1), (clank(i + 1, -6, .5), .002, -5), (lp(A("metalwood", "metal_slam_01"), 3200), 0, -7), (drum(r, .7, .45), .21, -6), (thump(r, 60, .06, .3), .21, -5), (rattle(6.4, .5, bell(.5, .2), -5), .30, -13), (drum(r, .5, .3), .62, -13), (tick(r, 620, .008, 190), .80, -17)), "corridor", .34, 1.2)
@K("drum_knock", n=3, dist=30, cls="prop", src=DR, desc="a careless step: the drum knocks against a wall or a rail (.3 s)")
def _(r, i): return room(mix((drum(r, .34, .34 + .05 * i), 0, 0), (thump(r, (98, 84, 110)[i], .022, .12, .3), 0, -5), (tick(r, (820, 640, 980)[i], .006, 240), .004, -10)), "corridor", .16, .5)
@L("drum_roll_loop", dist=34, cls="machine", src=DR, desc="one alone rolls the drum: flanges on terrazzo, the empty barrel hums, a weld comes round every second (4 s)")
def _(r, i):
    s = 4.0; b = make_loop(brown(s + 1, r), s, .8); g = make_loop(shape(cut("red_metal", "R16-43", 9.0, 14.4, -7, 90, 3600), np.ones(n_(s + 1)), 120), s, .8); t = t_(s); w = 1 + .28 * np.sin(TAU * per(1.0, s) * t) + .12 * np.sin(TAU * per(2.0, s) * t + 1); y = norm(loop_fx(b, lambda q: bp(q, 48, 260, 1))) * w + .42 * norm(g) * w; f, d, a = plate_modes(np.random.default_rng(1996), 66, 40, .12, .55); y = norm(y) + .55 * norm(loop_fx(norm(y), lambda q: modal(q * .02, f, d, a)))
    for k in range(4): put(y, drum(r, .3, .25), k + .06, .30 * r.uniform(.8, 1)); put(y, thump(r, 78, .03, .14), k + .06, .30)
    return loop_room(y, "corridor", .16, st=False)
@L("carry_breath_zoe_loop", dist=9, cls="quietloop", src=hu.BS, desc="Zoe carries her half and does not say so: short in, held on the step, out through the teeth (4 s)")
def _(r, i):
    s = 4.0; o = np.zeros(n_(s)); [put(o, pitch(hu.breath(r, d, k, b, .08), 2.6), at, g) for at, d, k, b, g in ((.08, .46, "in", 1.2, .8), (.74, .62, "out", 1.0, 1), (1.66, .44, "in", 1.2, .75), (2.24, .70, "out", .9, .95), (3.18, .36, "in", 1.3, .8), (3.60, .34, "out", 1.1, .7))]; return o
@K("weight_back", cls="prop", dist=12, src=[LEATHER, HEAVY, SPRING], desc="where two carried, a third has helped; and now lets go. All of it is back in one jolt: straps, both knees, the breath out of her (.9 s)")
def _(r, i): return room(mix((rub(r, .3, np.interp(t_(.3), [0, .02, .1, .3], [0, 1, .5, 0]), "leather", -4, 90, 3600), .02, 0), (thump(r, 58, .06, .32, .5), .02, 0), (drum(r, .5, .3), .03, -7), (rub(r, .4, bell(.4, .15), "heavy", -2, 120, 3000), .05, -5), (hu.breath(r, .42, "out", 1.0), .10, -7), (thump(r, 90, .025, .14, .3), .30, -7), (rub(r, .4, bell(.4), "leather", -5, 110, 2600), .42, -9)), "small", .12, .3)
# ================================================================ 7.4 hands in the dark
@K("hand_take", n=2, dist=6, cls="stepsoft", dim="3D", src=["misc58|Hand_Clap_02", COAT], desc="a hand finds a hand: palm, sleeve, fingers close (.5 s)")
def _(r, i): return dry(mix((palm(r, i), .06, -2), (skin(r, .38, bell(.38, .4)), .05, 0), (rub(r, .3, bell(.3, .3), "coat", 0, 250, 4200), 0, -6)), .05)
@K("hand_squeeze", n=2, dist=5, cls="stepsoft", src=[COAT, LEATHER], desc="one squeeze: skin and a cuff (.3 s)")
def _(r, i): return dry(mix((skin(r, .26, bell(.26, .4, 1.2)), 0, 0), (rub(r, .22, bell(.22), "leather", 2, 220, 3000), .02, -11)), .04)
@K("hand_cold", dist=6, cls="stepsoft", src=["house|forkonplate01"], desc="the hand one has taken is porcelain, and it is cold: four light fingertips against a palm (.6 s). Quiet; the thumb understands before the ear")
def _(r, i): return dry(mix((palm(r, 0, -9), .02, -5), *[(porc_hit(r, .42 + .03 * k, .28, 1.9, .10, .3), .05 + .035 * k + r.uniform(0, .01), -4 - 1.5 * k) for k in range(4)], (porc_scrape(r, .28, bell(.28, .4) * .3, .6, .5), .22, -13), (skin(r, .3, bell(.3)), .24, -11)), .07)
@K("hand_pat", n=2, dist=10, src=[HEAVY], desc="he pats a hand twice, softly, very content (.5 s)")
def _(r, i): return dry(mix(*[(lp(porc_hit(r, .9, .25, 2, .12, .8), 1800), a, g) for a, g in ((.0, 0), (.25 + .02 * i, -2))], *[(thump(r, 118, .02, .12, .3), a, g - 2) for a, g in ((.0, 0), (.25 + .02 * i, -2))], (norm(fur(r, .48, bell(.48, .5), .6)), 0, -8)), .07)
@K("joint_tock", n=3, dist=22, cls="prop", src=["house|forkonplate01"], desc="a ball joint sets itself: the one dry tock of a figure (.2 s)")
def _(r, i): return room(mix((porc_hit(r, .58 + .05 * i, .6, 1.8, .12, .55), 0, 0), (modal(strike(.1, r, .3, .4), np.array([540, 1180, 1960]) * (1 + .04 * i), [.009, .006, .004], [1, .6, .3]), .002, -3), (tick(r, 1500, .003, 380), .046, -14)), "corridor", .16, .45)
@K("lamp_cord", n=2, dist=14, src=["kenney_rpg|creak3"], desc="the cord of a hanging lamp is pulled: bead chain, the switch, and the lamp swings away (.4 s)")
def _(r, i): return room(mix((cloud(.14, r, lambda q: tick(q, q.uniform(2600, 4300), .0016, 1500, .02), 70, (.2, 1)), 0, -9), (click2(r, 1900, .016, 420, .0045), .13, 0), (modal(strike(.24, r, .3, .3), [610, 1430, 2260], [.03, .02, .012], [1, .5, .3]), .15, -9), (trim(mm.creak(r, .2, 0, bell(.2) * .4), -36), .2, -20)), "small", .15, .3)
@K("plastic_fold", n=3, dist=22, cls="prop", src=["more202|Plastic_0", COAT], desc="in the dark somebody folds a big sheet of plastic, edge to edge, with great care, and smooths it (1.5 to 2.5 s)")
def _(r, i):
    s = (1.15, 1.5, 1.95)[i]; o = np.zeros(n_(s + .3)); src = ((1, .15, .6), (5, .04, .3), (7, .04, .34), (3, .5, 1.0))
    for k in range(3 + i): q, a, b = src[(k + i) % 4]; x = pitch(hp(S("more202", f"Plastic_{q:02d}", a, b), 500), -5 - k % 2); d = min(len(x), n_(.7)) / SR; add(o, norm(x)[:n_(d)] * bell(d, .4, .6)[:len(x)], k * (s - .5) / (3 + i) + r.uniform(0, .05), r.uniform(.6, 1))
    e = np.interp(t_(.5), [0, .1, .4, .5], [0, 1, .7, 0]); return room(mix((lp(o, 6500), 0, 0), (norm(svf(white(.5, r), 1700, .7, "bp") * e), s - .45, -9), (rub(r, s, bell(s, .4, .4), "coat", -2, 200, 3000), 0, -11)), "corridor", .22, .7)
@K("hum_three_notes", n=3, cls="enemy", dist=26, desc="Peeky hums while he works, for himself: three notes of his tune, never the fourth (2 s)")
def _(r, i): b = .42 * (1, 1.06, .95)[i]; return room(peq(lp(hum(((76, b * 1.5), (72, b * .6), (69, b * 1.3)), 0, r=r), 1400, 2), 300, 4, .9), ("corridor", "corridor", "tunnel")[i], .26, .8)
# ================================================================ 7.5 the hoist, the comb, the booth
def wheel(r, s, turns, heavy):
    "a hand wheel on a bare axle: bearing, pawl, the rope winding on. turns = whole turns in the loop"
    t = t_(s); w = turns / s; v = 1 + (.32 if heavy else .12) * np.sin(TAU * 2 * w * t - .6); b = make_loop(rattle(12.0, s + .6, np.ones(n_(s + .6)), -6 if heavy else -3, 120, 3200), s, .5); y = .5 * norm(b) * v + .34 * norm(loop_fx(make_loop(brown(s + .6, r), s, .5), lambda q: lp(q, 210))) * v; n = turns * 12
    for k in range(n): put(y, tick(r, r.uniform(1000, 1150) * (.8 if heavy else 1), .005, 300), k * s / n + r.uniform(0, .008), (.42 if k % 3 else .6) * r.uniform(.8, 1))
    for k in range(turns): put(y, rub(r, .5, bell(.5, .4), "leather", -6 if heavy else -3, 100, 2600), k * s / turns + .1, .45 if heavy else .28); put(y, trim(mm.creak(r, .5, 0, bell(.5, .5) * (.7 if heavy else .4), body=((430, 6, 3), (980, 5, 2))), -36), k * s / turns + .34, .30 if heavy else .12)
    return loop_room(y, "corridor", .14, st=False)
@L("hoist_wheel_loop", dist=24, cls="machine", src=[RATTLE, LEATHER, "creaky|creaky_door_hinge"], desc="the hand wheel of the goods hoist, one friend winds: pawl, bearing, rope on the drum (3 s)")
def _(r, i): return wheel(r, 3.0, 2, False)
@L("hoist_wheel_heavy_loop", dist=26, cls="machine", src=[RATTLE, LEATHER, "creaky|creaky_door_hinge"], desc="the same wheel with somebody in the cab who weighs far too much (3 s)")
def _(r, i): return wheel(r, 3.0, 1, True)
@K("hoist_brake_click", dist=18, src=[CLANK], desc="the pin drops into the brake lever (.2 s)")
def _(r, i): return room(mix((mw.rod(r, 820, .035, .2), 0, 0), (tick(r, 1250, .005, 330), 0, -2), (tick(r, 900, .006, 260), .045, -6)), "corridor", .12, .3)
@K("hoist_brake_off", dist=26, cls="prop", src=[CLANK, RATTLE, SPRING], desc="the brake lever goes over: shoe off the drum, a spring, the rope takes it (.5 s)")
def _(r, i): return room(mix((mw.rod(r, 390, .05, .35), .0, -2), (clank(0, -4, .3), .01, -6), (thump(r, 96, .03, .16, .4), .01, -4), (cut("gold39", "Spring", 2.0, 2.4, -3, 160, 3600), .08, -13), (rub(r, .3, bell(.3, .3), "leather", -5, 100, 2600), .16, -7)), "corridor", .16, .5)
@K("hoist_knock", cls="prop", dist=36, src=[CLANK], desc="from below, on the floor of the cab, twice, politely (.6 s)")
def _(r, i): f = [118, 231, 372, 560, 890, 1380]; k = lambda: norm(modal(strike(.3, r, .35, .4), f, [.05, .04, .03, .02, .014, .009], [1, .8, .6, .4, .3, .2])); return room(mix((k(), 0, 0), (porc_hit(r, 1.0, .4, 1.8, .14, .6), 0, -8), (k(), .27, -1), (porc_hit(r, 1.0, .4, 1.8, .14, .6), .27, -9)), "tunnel", .22, .9)
@K("hoist_rope_hand", n=3, dist=14, src=[BAG, LEATHER], desc="a hoist rope through a hand, an arm's length: hemp, twist after twist (.7 s)")
def _(r, i): s = .62 + .04 * i; e = bell(s, .4, .7); return room(mix((fibre(r, s, e, 120 + 14 * i, (500, 1500), .5), 0, 0), (rub(r, s, e, "canvas", -3, 130, 3000), 0, -4), (rub(r, s, e, "leather", -5, 100, 1800), .04, -10)), "corridor", .10, .4)
@K("tag_turn", dist=8, src=["paperlu|", "kenney_rpg|beltHandle"], desc="a tin tag on a wire is turned over (.5 s)")
def _(r, i): p = lambda f, g: norm(modal(strike(.2, r, .6, .5), np.array([f, f * 2.3, f * 3.9]), [.014, .009, .006], [1, .7, .5])) * g; return dry(mix((p(1450, 1), .05, -3), (p(1510, 1), .28, 0), (cloud(.4, r, lambda q: tick(q, q.uniform(2400, 3900), .0015, 1300, .015), 26, (.1, .6)), .02, -10), (skin(r, .4, bell(.4)), 0, -12)), .08)
def tuck(L_):
    @K(f"tuck_hum_{L_}", cls="loop", dim="3D", dist=26, desc=f"he hums while he puts somebody into place, and that is the clock: {L_} s of his tune, slower and slower over the last quarter, and it ends on the third note")
    def _(r, i):
        seqn = [(1.5, 76), (.5, 72), (1, 69), (1, 67), (1.5, 69), (.5, 72), (2, 74), (1.5, 77), (.5, 74), (1.5, 72), (.5, 76), (2, 74)]; end = [(1.5, 76), (.5, 72), (3.2, 69)]; S_ = L_ - .25; b0 = .70 * (.92 if L_ == 50 else 1); out = []; at = 0.; k = 0; rest = 0
        beat = lambda t: b0 * (1 + 1.15 * max(0., (t / S_ - .75) / .25) ** 1.4)
        while True:
            q = seqn[k % 12]; d = q[0] * beat(at)
            if k % 12 == 0 and at + sum(x[0] for x in seqn) * beat(at) + sum(x[0] for x in end) * beat(S_) > S_: break
            out.append((q[1], d)); at += d; k += 1
            if k % 12 == 0: out.append((None, .9 * beat(at))); at += .9 * beat(at)
        left = S_ - at; tail = [];
        for q in seqn: tail.append(q)
        w = sum(x[0] for x in end); n = 0; mid = []
        while sum(x[0] * beat(at) for x in mid + [seqn[n]]) + w * beat(S_ * .96) < left: mid.append(seqn[n]); n += 1
        if n: mid.append((.5, None))
        u = [(m, d) for d, m in mid + end]; g = np.linspace(1, 1.45, len(u)); c = left / sum(d * q for (_, d), q in zip(u, g)); out += [(m, d * q * c) for (m, d), q in zip(u, g)]
        o = np.zeros(n_(L_)); at = 0.; pr = None
        for m, d in out:
            if m is not None: add(o, hum(((m, d),), 0, r=r)[:n_(d)], at, r.uniform(.85, 1))
            at += d
        # he works while he hums: cloth now and then, and his breath between the phrases
        at = 1.5
        while at < L_ - 3: d = r.uniform(.5, 1.1); add(o, norm(fur(r, d, bell(d, .5), .5, 1.3)), at, .10); at += r.uniform(3.5, 7.5)
        o = o[:n_(L_)]; return room(peq(lp(o, 1350, 2), 290, 4, .9), "small", .22, .4)[:n_(L_)]
for _l in (100, 75, 50): tuck(_l)
@K("comb", n=3, dist=8, src=[COAT], desc="a comb goes through hair that is not his, slowly, to the end; a few teeth click over the collar (.8 s)")
def _(r, i):
    s = .74; e = bell(s, .45, .7); return dry(mix((fibre(r, s, e, 260 + 30 * i, (1500, 3400), .7), 0, 0), (cloud(s, r, lambda q: tick(q, q.uniform(2500, 4200), .0012, 1600, .012), lambda t: 20 + 46 * (t / s) ** 2, (.1, .6)), 0, -9), (norm(fur(r, s, e, .8)), 0, -9)), .06)
@K("glove_pull", n=2, dist=7, src=[COAT, LEATHER], desc="a tight cotton glove is pulled on, finger by finger, and then the cuff (1.6 s)")
def _(r, i): s = 1.5; e = np.interp(t_(s), [0, .15, .28, .42, .55, .70, .82, 1.02, 1.12, 1.3, s], [0, .7, .15, .75, .15, .7, .1, .2, 1, .8, 0]); return dry(mix((rub(r, s, e, "coat", 2, 280, 5200), 0, 0), (fibre(r, s, e, 190, (1000, 2300), .5), 0, -9), (skin(r, s, e), 0, -8)), .05)
@K("band_slip", dist=6, cls="stepsoft", src=[COAT], desc="a cloth wrist band is moved to the other arm (.5 s)")
def _(r, i): s = .45; e = np.interp(t_(s), [0, .1, .22, .32, s], [0, .9, .3, .8, 0]); return dry(mix((fibre(r, s, e, 170, (900, 2000), .4), 0, -3), (skin(r, s, e), 0, 0), (palm(r, 1, -4), .36, -9)), .05)
@K("booth_coin", dist=16, cls="prop", src=["coindrop|"], desc="a quarter falls through the photo booth: slot, chute, tray (.5 s)")
def _(r, i): c = lambda f: norm(modal(strike(.16, r, .85, .3), np.array([f, f * 1.72, f * 2.61]), [.028, .018, .011], [1, .7, .5])); return room(mix((c(5100), 0, -5), (tick(r, 1500, .003, 420), 0, -5), (c(4700), .12, -7), (c(4950), .19, -9), (modal(strike(.2, r, .4, .4), [260, 540, 910, 1600], [.03, .025, .018, .012], [1, .8, .6, .4]), .33, 0), (c(5000), .33, -3), (click2(r, 1300, .02, 300, .005), .37, -4)), "small", .14, .3)
@K("brass_ring", dist=14, cls="prop", src=[CLANK], desc="a flat brass ring in a floor plate is folded up and falls back (.6 s)")
def _(r, i): q = lambda f, g: norm(modal(strike(.35, r, .75, .3), np.array([f, f * 2.76, f * 5.4]), [.07, .035, .016], [1, .55, .3])) * g; return room(mix((q(880, 1), 0, -7), (rattle(20.0, .2, bell(.2), 5, 700, 6500), .04, -12), (q(905, 1), .32, 0), (tick(r, 1100, .004, 320), .32, -3), (q(898, 1), .39, -9)), "corridor", .12, .4)
@K("crank_catch", dist=14, src=[CLANK, COAT], desc="a falling crank is caught with two hands (.5 s). It has not reached the floor")
def _(r, i): return dry(mix((palm(r, 0, -5), .06, 0), (palm(r, 2, -8), .13, -4), (mw.rod(r, 430, .03, .3), .06, -9), (rub(r, .34, bell(.34, .25), "heavy", 0, 150, 3600), .02, -4), (hu.breath(r, .3, "gasp", .9), .16, -12)), .08)
@K("crank_floor", cls="impact", dist=55, src=["dc_metal|Wrench, Drop, On Concrete", CLANK], desc="the steel crank hits the terrazzo, twice, and turns on its handle until it lies (.9 s)")
def _(r, i): return room(mix((cut("dc_metal", "Wrench, Drop, On Concrete", 0, .5, -5, 130, 9000), 0, 0), (mw.rod(r, 470, .13), 0, -1), (thump(r, 100, .03, .16), 0, -5), (mw.rod(r, 478, .10), .24, -6), (clank(2, -2, .3), .24, -8), (mw.rod(r, 466, .07), .42, -12), (rattle(26.0, .34, bell(.34, .1), 0), .48, -14)), "atrium", .22, 1.2)
@K("glass_steps_two", dist=34, cls="step", src=["kenney_rpg|footstep"], desc="on the glass floor of the atrium, seen by nobody: one pair of feet; and then, when it has stopped, a second (6 s)")
def _(r, i):
    o = np.zeros(n_(6.0)); [add(o, again("foot_glass", r, k), .1 + .62 * k + r.uniform(0, .03), .9) for k in range(4)]; [add(o, pitch(again("foot_glass", r, k + 2), -2.5), 3.35 + .74 * k + r.uniform(0, .03), .62 + .06 * k) for k in range(3)]; return o
# ================================================================ 7.6 the roof, the steel in front of the doors, the small car
@K("gravel_step", n=6, cls="step", dist=16, src=["red_foley4|R04-38-Crackling and Crunching", "kenney_rpg|footstep"], desc="roof gravel over tar: stones give, and lock (.4 s)")
def _(r, i):
    s = .36; e = np.interp(t_(s), [0, .012, .07, .15, .2, s], [0, 1, .5, .35, .55, 0]); st = lambda q: norm(modal(strike(.02, q, .85, .4), np.array([1, 1.8, 2.9]) * q.uniform(1100, 3600), [.004, .003, .002], [1, .6, .4])) * q.uniform(.2, 1); g = cloud(s, r, st, lambda t: 420 * np.interp(t, [0, .012, .07, .15, .2, s], [0, 1, .4, .3, .5, 0]) + 2, (.1, 1))
    return mix((norm(g), 0, 0), (norm(svf(white(s, r), 1500, .6, "bp") * e), 0, -8), (lp(base(r, i, -3), 900), 0, -5), (thump(r, 80 + 4 * i, .028, .14, .4), .004, -5), (thump(r, 96, .02, .1), .15, -10))
@L("chair_ratchet_loop", cls="machine", dist=30, src=[RATTLE, BAG], desc="the bosun's chair on the winch: slow pawl, wire over a sheave, the seat turning a little in its straps (3 s)")
def _(r, i):
    s = 3.0; y = .4 * norm(make_loop(rattle(16.0, s + .6, np.ones(n_(s + .6)), -4, 200, 4200), s, .5)) + .2 * norm(make_loop(lp(brown(s + .6, r), 240), s, .5))
    for k in range(10): put(y, norm(mix((tick(r, 1180, .006, 340), 0, 0), (mw.rod(r, 700, .03, .16), .002, -8), (tick(r, 820, .006, 250), .035, -7))), k * .3 + r.uniform(0, .01), r.uniform(.75, 1))
    for k in range(2): put(y, rub(r, .7, bell(.7), "canvas", -3, 150, 2800), k * 1.5 + .4, .22)
    return loop_room(y, "shop", .10, st=False)
@L("wind_13m_loop", cls="amb", dim="2D", dist=0, desc="thirteen metres up in winter: no roar, wide cold air that leans on you, and the back of the sign answers it (12 s, stereo)")
def _(r, i):
    s = 12.0; g = smooth_rand(s, r, .45, .35, 1, True); f = lambda: make_loop(coloured(s + 2, r, -4), s, 1.6); w = np.stack([f(), f()], 1); w = loop_fx(w, lambda q: bp(q, 90, 1500, 1)); w = w / np.std(w); c = make_loop(brown(s + 2, r), s, 1.6); c = norm(loop_fx(c, lambda q: bp(q, 42, 170, 1))); e = make_loop(coloured(s + 2, r, -3), s, 1.6); e = np.stack([loop_fx(e, lambda q: svf(q, 420, 9, "bp")), loop_fx(e, lambda q: svf(q, 468, 9, "bp"))], 1); e = e / np.std(e)
    return norm(w * .30 * (g ** 1.2)[:, None] + (c * .5 * (.6 + .4 * g))[:, None] + e * (.10 * np.clip(g - .55, 0, 1) ** 1.3 * 2)[:, None])
@K("chain_blow", n=4, cls="impact", dist=60, src=[CLANK, "dc_metal|Clank, Thin", "dc_chains|Chains, Pick Up, Drop"], desc="the iron bar on the chain of the front steel: links, bar, and the whole steel behind it (1.0 s). He knows where that is")
def _(r, i): return mc.out(mix((mw.rod(r, 430 + 22 * i, .10), 0, -3), (clank(i, -4, .5), .001, -2), (mc.links((24.21, 28.45, 3.99, 5.92)[i], .5, -1), .004, -2), (mm.sheet(r, 88, 60, .30, .5, .9, 17), .004, -6), (thump(r, 64, .05, .3, .5), 0, 0), (mc.links((9.95, 16.0, 11.6, 19.21)[i], .5, 1), .16, -10)), .18, .7)
@K("chain_off", cls="impact", dist=50, src=[CLANK, "dc_chains|Chains, Pick Up, Drop", "red_metal|R16-33-Chains Dragging"], desc="a link gives, the chain runs out of the slats and lies on the asphalt (1.4 s)")
def _(r, i): return mc.out(mix((mw.rod(r, 880, .06, .3), 0, -2), (clank(3, 0, .3), 0, -4), (warp(again("chain_run", r, 0), .7), .05, -3), (warp(again("chain_ground", r, 0), .8), .56, 0)), .12, .5)
@K("door_leaf_pull", cls="prop", dist=24, src=["dc_objects|Window, Mirror, Wiping Squeaks", HEAVY, "creaky|creaky_door_hinge"], desc="four hands pull one glass leaf open against the wind: seal, hinge, the draught comes in (1.8 s)")
def _(r, i): s = 1.6; e = np.interp(t_(s), [0, .15, .5, .9, 1.3, s], [0, .8, .4, 1, .8, 0]); return room(mix((mm.pane(r, .6, [(0, .6), (.05, .3)], 90), .02, -5), (trim(mm.creak(r, s, 0, e * .6, body=((340, 6, 3), (900, 5, 2))), -36), .05, -8), (norm(svf(white(s, r), 380 + 700 * e, .7, "bp") * np.interp(t_(s), [0, .3, 1.2, s], [0, .4, 1, .5])), .05, -5), (rub(r, 1.2, bell(1.2), "heavy", -1, 130, 3200), 0, -7), (thump(r, 74, .05, .25), 1.45, -7)), "shop", .18, .6)
@K("jack_stroke", n=4, dist=22, cls="prop", src=[RATTLE, "creaky|creaky_door_hinge", CLANK], desc="one turn of a scissor jack: hook in the eye, dry thread, the load sits a finger higher (.7 s)")
def _(r, i): s = .56; e = bell(s, .45, .7); return mc.out(mix((tick(r, 980 + 60 * i, .005, 290), 0, -5), (rattle(28.0 + i, s, e, -2, 160, 5000), .03, -2), (trim(mm.creak(r, s, 0, e * .6, body=((690, 7, 3), (1600, 6, 2))), -38), .04, -5), (mw.rod(r, 520, .035, .2), .50, -7), (thump(r, 92, .02, .12), .50, -8)), .10, .4)
@K("steel_creak", n=4, dist=44, cls="prop", src=["red_metal|R16-30-Large Metal Squeak", "creaky|creaky_door_hinge"], desc="a ton of slats thinks about it (1.0 s)")
def _(r, i): s = .9; e = bell(s, (.3, .5, .4, .65)[i], .7); return mc.out(mix((shape(cut("red_metal", "R16-30", (3.0, 1.4, 5.0, 6.2)[i], (3.0, 1.4, 5.0, 6.2)[i] + .75, -9, 70, 2600), e, 90)[:n_(s)], 0, -1), (norm(friction(s, r, .16 * e + .01, .9, (64, 78, 71, 58)[i], 12, .35)) * e, 0, -3), (mm.sheet(r, 60, 60, .4, .2, .9, 17), .3, -12)), .2, .8)
@K("steel_lift_hand", cls="enemy", dist=60, src=["red_metal|R16-30-Large Metal Squeak", RATTLE], desc="and then the steel goes up. Not in strokes: in one movement, quietly, as one lifts a blanket. Slat after slat after slat (2.2 s)")
def _(r, i):
    s = 2.0; e = np.interp(t_(s), [0, .2, 1.2, 1.8, s], [0, .6, 1, .8, 0]); y = [(rattle(9.2, s, e, -7, 70, 3000), 0, -2), (norm(lp(brown(s, r), 150)) * e, 0, -3), (shape(cut("red_metal", "R16-30", 1.4, 3.3, -12, 60, 1600), e, 140)[:n_(s)], 0, -8), (norm(fur(r, s, e, .4, 1.4)), 0, -17)]; at = .12
    while at < s - .1: y.append((norm(modal(strike(.16, r, .3, .5), np.array([190, 340, 610, 1100]) * r.uniform(.94, 1.06), [.03, .02, .014, .008], [1, .8, .5, .3])), at, -5)); at += .16
    return mc.out(mix(*y, (thump(r, 52, .07, .35), s, -5)), .20, .9)
@K("steel_down_soft", cls="prop", dist=50, src=["red_metal|R16-30-Large Metal Squeak", RATTLE], desc="he lets it down behind him, slowly, so that nobody wakes: slats one after the other, and the last centimetre with great care (2.8 s)")
def _(r, i):
    s = 2.5; e = np.interp(t_(s), [0, .3, 1.4, 2.2, s], [0, .8, .7, .3, 0]); y = [(rattle(9.4, s, e, -8, 70, 2400), 0, -2), (norm(lp(brown(s, r), 150)) * e, 0, -5)]; at = .1; d = .15
    while at < s - .1: y.append((norm(modal(strike(.16, r, .22, .5), np.array([180, 330, 590, 1040]) * r.uniform(.94, 1.06), [.028, .02, .013, .008], [1, .8, .5, .3])), at, -5 - 3 * at / s)); at += d; d *= 1.09
    return mc.out(mix(*y, (thump(r, 60, .05, .3, .3), s + .06, -3), (mm.sheet(r, 80, 40, .2, .15, .4, 17), s + .06, -12)), .20, .8)
@K("door_wedge", cls="prop", dist=16, src=["dc_objects|Window, Mirror, Wiping Squeaks", BAG], desc="a rubber wedge is pushed under the glass leaf with the foot, once, and once more: rubber on tile, the leaf sits (.9 s)")
def _(r, i):
    from m_hands import squeak; k = lambda d: bell(d, .6, .8)
    return room(mix((rub(r, .26, k(.26), "canvas", -4, 140, 2600), 0, -5), (squeak(1.2, .16, -9, 180, 2600), .10, -19), (thump(r, 118, .022, .14), .24, -2), (rub(r, .16, k(.16), "canvas", -6, 120, 2200), .46, -5), (thump(r, 104, .030, .18), .58, 0), (mm.pane(r, .35, [(0, .5)], 90), .585, -17), (tick(r, 900, .004, 300), .60, -14)), "shop", .14, .4)
@K("asphalt_slide", n=2, dist=14, src=[HEAVY, BAG], desc="somebody slides out from under it on the back: jacket, grit, heels (1.2 s)")
def _(r, i): s = 1.1; e = np.interp(t_(s), [0, .1, .35, .5, .85, s], [0, 1, .5, .3, .9, 0]); return mc.out(mix((rub(r, s, e, "canvas", -1, 170, 4800), 0, 0), (norm(svf(white(s, r), 1900 + 900 * e, .6, "bp") * e), 0, -6), (dust(r, s, 130, (1400, 5200), .002, lambda t: np.interp(t, t_(s), e) if np.ndim(t) else 1), 0, -10), (rub(r, s, e, "heavy", -2, 120, 2400), 0, -5), (thump(r, 88, .025, .14), .30, -8), (thump(r, 94, .025, .14), .82, -9)), .06, .3)
CAR = "gold13|G13.1-06-Car Crank, Idle, Car Doors"
def inside(x): return peq(peq(lp(x, 900, 2), 120, 5, .9), 330, -3, 1)
@K("car_start", dist=40, cls="prop", src=[CAR], desc="Zoe's small car: the starter, half a second too long, and then it is there (1.5 s)")
def _(r, i):
    s = .72; t = t_(s); m = motor(82 + 14 * np.sin(TAU * 9.2 * t) - 10 * t, r, 9, 7, .5); m = norm(m) * (.65 + .35 * np.sin(TAU * 9.2 * t)) * trapz(s, .03, .06, 0, 1); id_ = mc.steady("gold13", "Car Crank", 4.6, 1.2, .3, 3); k = t_(1.2); g = norm(pitch(id_, 5))[:n_(.7)]; f = np.interp(t_(.85), [0, .06, .3, .85], [0, 1, .75, .55]); x = fit(mix((g * np.linspace(1, 0, len(g)) ** .5, 0, 0), (norm(id_), .12, -3)), n_(.85)); return mc.out(mix((tick(r, 1200, .004, 350), 0, -10), (hp(m, 90), .04, -4), (norm(x) * f, .68, 0), (thump(r, 58, .06, .3), .69, -6)), .10, .4)
@L("car_idle_loop", cls="machine", dist=26, src=[CAR], desc="the small car idles, outside; the exhaust has a hole in it (4 s)")
def _(r, i): s = 4.0; x = mc.steady("gold13", "Car Crank", 5.2, s, 1.0, 3); t = t_(s); p = per(25.0, s); k = sum(np.sin(TAU * p * m * t + m) / m for m in (1, 2, 3)) * (1 + .12 * np.sin(TAU * per(6.25, s) * t)); return norm(loop_fx(x, lambda q: hp(peq(q, 230, 3, 1.2), 48))) + .12 * norm(k)
@L("car_drive_loop", cls="machine", dim="2D", dist=0, src=[CAR, "rainkres|"], desc="inside: the small car rolls across a wet lot, second gear, not fast (4 s)")
def _(r, i):
    s = 4.0; x = mc.steady("gold13", "Car Crank", 5.2, s, 1.0, 8); x = loop_fx(x, inside); t = t_(s); p = per(48.0, s); k = sum(np.sin(TAU * p * m * t + m) / m for m in (1, 2, 3)) * (1 + .06 * np.sin(TAU * per(3.0, s) * t)); w = make_loop(coloured(s + 1, r, -4), s, .8); w = loop_fx(w, lambda q: bp(q, 70, 700, 1)); h = loop_fx(make_loop(white(s + 1, r), s, .8), lambda q: bp(q, 1500, 4200, 1)); return norm(x) + .22 * norm(k) + .5 * norm(w) + .035 * h / np.std(h) * (.8 + .2 * smooth_rand(s, r, 2, loop=True))
def horn(s): t = t_(s); return norm(sum(np.sin(TAU * per(f, s) * m * t + m * m) / m ** .55 * (1 if m < 9 else .4) for f in (412, 519) for m in range(1, 13)) * (1 + .02 * np.sin(TAU * per(61, s) * t)))
@L("car_horn_out_loop", cls="machine", dist=80, src=[], desc="the horn of a small car, held down, across the lot (2 s)")
def _(r, i): return loop_room(loop_fx(horn(2.0), lambda q: peq(bp(q, 330, 4200, 1), 1900, 4, 1)) + .02 * loop_fx(white(2.0, r), lambda q: bp(q, 900, 3000, 1)), "shop", .28, st=False)
@L("car_horn_in_loop", cls="machine", dim="2D", dist=0, src=[], desc="the same horn, from the seat behind it: through the firewall, in the steering column (2 s)")
def _(r, i): return loop_fx(horn(2.0), lambda q: peq(peq(lp(q, 1500, 1), 420, 5, 1), 200, 3, 1))
@K("belt_click", n=2, dist=8, src=["dc_vehicles|Seatbelt, Click, Release, Zuzzes"], desc="the tongue goes into the buckle (.4 s)")
def _(r, i): return room(mix((cut("dc_vehicles", "Seatbelt", 3.70, 4.12, -.6 * i, 90, quiet=(5.2, 7.2), red=12), 0, 0), (tick(r, 1700, .005, 360), .1, -8)), "small", .08, .2)
@L("belt_chime_loop", cls="quietloop", dim="2D", dist=0, desc="the car would like everybody to put the belt on: a soft double tone, and the pause (2 s)")
def _(r, i):
    o = np.zeros(n_(2.0))
    for k in range(2): put(o, fm(.8, 1244.5, 1, .25, .22) + .5 * fm(.8, 987.8, 1, .2, .26), .02 + k * 1.0, 1)
    return loop_fx(o, lambda q: lp(hp(q, 300), 3800))
@L("wiper_loop", cls="quietloop", dim="2D", dist=0, src=["dc_objects|Window, Mirror, Wiping Squeaks", "dc_vehicles|Windshield Wipers, Interior", "rainkres|"], desc="the wipers of the small car from inside, in rain: there and back (2 s)")
def _(r, i):
    s = 2.0; o = np.zeros(n_(s)); t = t_(s)
    for k in range(2):
        d = .62; v = bell(d, .5, .8); put(o, norm(svf(white(d, r), 900 + 1200 * v, .7, "bp") * v), k + .08, .55 if k else .7); put(o, shape(cut("dc_objects", "Mirror, Wiping", *((15.7, 16.4) if k else (17.75, 18.45)), -5 - 2 * k, 260, 3000), v, 50)[:n_(d)], k + .08, .20); put(o, norm(mix((thump(r, 150, .015, .09, .3), 0, 0), (tick(r, 700, .004, 260), 0, -8))), k + .74, .6)
    return loop_fx(o + .05 * norm(sum(np.sin(TAU * f * t) * g for f, g in ((58, 1), (116, .6), (232, .3))) * (1 + .3 * np.sin(TAU * 1 * t))), lambda q: lp(q, 3600))
@K("bird_first", cls="stepsoft", dist=60, src=["nps_birds|yell-YELLAMRO20160506SM3"], desc="one bird, before it is light, somewhere behind the lot (6 s)")
def _(r, i): return room(mix((norm(mh.robin(7.3, 12.4)), .1, 0)), "atrium", .28, 1.4)
@K("glass_star", n=3, cls="prop", dist=26, src=["breaking|glass"], desc="a star jumps into a windscreen, or grows: one crack, and small ones after it (.6 s)")
def _(r, i):
    sh = cloud(.5, r, lambda q: modal(strike(.03, q, .95, .2), np.array([1, 1.7, 2.6]) * q.uniform(3200, 6800), [.006, .004, .003], [1, .7, .5]), lambda t: 130 * np.exp(-t / .12) + 6, (.03, .6)); return room(mix((cut("wood35", "crack04", 0, .3, 1 + i, 500, 9000), 0, -3), (mm.pane(r, .4, [(0, 1)], 150 + 14 * i), 0, -3), (norm(sh), .006, -5), (tick(r, 3300, .002, 1100), 0, -3)), "small", .12, .3)
# ================================================================ 7.7 the house that is put to bed
@K("bed_sheet_air", n=2, cls="enemy", dist=34, src=[COAT, HEAVY], desc="over a wall one hears it before one sees it: a sheet is thrown up, stands in the air, and comes down (1.4 s)")
def _(r, i): s = 1.3; e = np.interp(t_(s), [0, .10, .24, .5, 1.0, s], [0, 1, .5, .18, .5, 0]); return room(mix((norm(lp(brown(.2, r), 300) * bell(.2, .2)), .03, -2), (norm(svf(white(s, r), 380 + 1500 * e, .6, "bp") * e), 0, 0), (rub(r, s, e, "coat", 1 + i, 260, 5200), 0, -2), (rub(r, .3, bell(.3, .15), "canvas", 1, 200, 4200), .02, -4), (mh.pillow(i, -6), 1.05, -8)), "shop", .22, .8)
@K("bed_tuck", cls="enemy", dist=24, src=[COAT, "dc_objects|Pillow, Fluff", SPRING], desc="a large hand tucks a blanket under a mattress: three strokes and a pat (1.2 s)")
def _(r, i): s = 1.0; e = np.interp(t_(s), [0, .12, .26, .38, .52, .64, .8, s], [0, .9, .15, 1, .15, .9, .3, 0]); return room(mix((rub(r, s, e, "coat", -2, 170, 3600), 0, 0), (rub(r, s, e, "heavy", -3, 110, 2000), 0, -3), (mh.coils(r, 3.6, s, e, -7), 0, -14), (mh.pillow(1, -4), 1.0, -2)), "small", .15, .4)
@K("pillow_beat", n=2, cls="enemy", dist=26, src=["dc_objects|Pillow, Fluff"], desc="he beats up a pillow, left, right (.6 s)")
def _(r, i): return room(mix((mh.pillow(i, -5), 0, 0), (thump(r, 92, .03, .16, .4), 0, -5), (mh.pillow(i + 2, -4), .29, -1), (thump(r, 100, .03, .16, .4), .29, -6), (norm(fur(r, .5, bell(.5), .5)), .05, -13)), "shop", .16, .5)
@K("rope_haul", n=3, dist=26, cls="prop", src=[BAG, LEATHER, "creaky|creaky_door_hinge"], desc="a full haul on the rope with the drum on it: hands, hemp over the edge of the hatch, the beam complains (1.6 s)")
def _(r, i): s = 1.45; e = np.interp(t_(s), [0, .15, .55, .75, .9, 1.2, s], [0, .8, 1, .35, .7, .9, 0]); return room(mix((fibre(r, s, e, 95 + 9 * i, (380, 1200), .6), 0, 0), (rub(r, s, e, "leather", -5, 90, 2400), 0, -4), (trim(mm.creak(r, s, 0, e * .45, body=((240, 6, 3), (560, 5, 2))), -36), .05, -8), (rub(r, .6, bell(.6), "heavy", -1, 140, 3000), .1, -9), (drum(r, .4, .2), 1.25, -15)), "corridor", .14, .5)
@K("ladder_hold", dist=16, src=["foot_haeldb|step_metal", CLANK], desc="somebody takes hold of the ladder below, and it stops shaking (.5 s). It is a very firm grip")
def _(r, i): return room(mix((porc_hit(r, 1.0, .35, 1.9, .14, .7), 0, -4), (mw.rod(r, 415, .03, .3), .002, -4), (thump(r, 90, .03, .16), .002, -3), (norm(fur(r, .3, np.exp(-t_(.3) / .09), .6)), .02, -7), (rattle(31.0, .22, np.linspace(1, 0, n_(.22)) ** 2, 1), .0, -11)), "corridor", .14, .5)
# ================================================================ 7.8 the daytime shift
@K("clap_second", cls="stepsoft", dist=110, src=["misc58|Hand_Clap_02"], desc="the second clap. From the building, sixty metres off, one and a half seconds after theirs; more walls than hand (.5 s)")
def _(r, i): return room(lp(hp(pitch(A("misc58", "Hand_Clap_02"), -5), 180), 1700), "atrium", 1.1, .8, dry=.22)[:n_(.55)]
MT = ["dc_objects|Pillow, Fluff", SPRING, HEAVY]
@K("mattress_whump", n=2, cls="prop", dist=30, src=MT, desc="a mattress falls over flat (.8 s)")
def _(r, i): return room(mix((norm(lp(brown(.35, r), 260) * bell(.35, .35)), 0, -5), (mh.pillow(i, -7), .20, 0), (thump(r, 58, .06, .34, .4), .20, 0), (norm(svf(white(.4, r), 520, .6, "bp") * np.exp(-t_(.4) / .08)), .20, -4), (mh.coils(r, 2.2, .5, np.exp(-t_(.5) / .14), -6), .21, -10)), "shop", .18, .5)
@L("mattress_drag_loop", cls="loop", dist=22, src=MT + [BAG], desc="two people drag a mattress over carpet tiles: ticking on pile, two pulls (3 s)")
def _(r, i):
    s = 3.0; o = np.zeros(n_(s))
    for k in range(2): e = np.interp(t_(1.42), [0, .2, .8, 1.2, 1.42], [0, .8, 1, .6, 0]); put(o, rub(r, 1.42, e, "canvas", -3, 110, 2600), k * 1.5 + .02, 1); put(o, norm(svf(white(1.42, r), 520 + 380 * e, .6, "bp") * e), k * 1.5 + .02, .7); put(o, mh.coils(r, 3.0 + k, .8, bell(.8), -6), k * 1.5 + .2, .14)
    return loop_room(o + .12 * norm(make_loop(lp(brown(s + 1, r), 160), s, .8)), "shop", .12, st=False)
@L("washer_roll_loop", cls="machine", dist=30, src=[RATTLE], desc="an empty washer shell on four castors, one of which has its own opinion (2 s)")
def _(r, i):
    s = 2.0; y = .6 * norm(make_loop(rattle(33.0, s + .5, np.ones(n_(s + .5)), -5, 110, 3400), s, .4)) + .5 * norm(loop_fx(make_loop(brown(s + .5, r), s, .4), lambda q: bp(q, 60, 340, 1))); f = np.array([92, 141, 203, 318, 505, 820]); y = norm(y) + .5 * norm(loop_fx(norm(y), lambda q: modal(q * .02, f, [.05, .045, .04, .03, .02, .012], [1, .9, .8, .5, .4, .2])))
    for k in range(8): put(y, norm(modal(strike(.1, r, .6, .4), [980, 1720, 2900], [.007, .005, .003], [1, .7, .4])), k * .25 + r.uniform(0, .012), .30 if k % 2 else .16)
    return loop_room(y, "shop", .14, st=False)
@K("washer_slip", cls="prop", dist=36, src=[RATTLE, CLANK], desc="nobody holds it and it rolls: castors, and the shell against a shelf (.8 s)")
def _(r, i): return room(mix((rattle(34.0, .4, np.linspace(.2, 1, n_(.4)), -4, 110, 3800), 0, -6), (mm.sheet(r, 110, 60, .3, .4, .7, 23), .38, 0), (thump(r, 78, .045, .25), .38, -1), (tick(r, 900, .006, 260), .38, -6), (mm.sheet(r, 116, 40, .2, .25, .4, 23), .54, -10)), "shop", .20, .6)
@K("ladder_home_down", cls="impact", dist=46, src=["dc_metal|Big Metal Pail, Clanks", RATTLE, CLANK], desc="over room 18 the folded ladder comes down, section by section, and stands on the display floor (3 s)")
def _(r, i):
    y = [(tick(r, 900, .007, 300), 0, -4), (trim(mm.creak(r, .5, 0, bell(.5) * .6, body=((520, 6, 3),)), -36), .05, -9)]; at = .35
    for k, d in enumerate((.62, .58, .5)): e = np.interp(t_(d), [0, .1, d - .06, d], [0, .6, 1, 0]); y += [(rattle(9.2 + 2 * k, d, e, -1, 130, 6500), at, -5), (clank(k, -2, .4), at + d, -3), (mw.rod(r, (392, 440, 415)[k], .08, .5), at + d, -4), (thump(r, 84, .03, .16), at + d, -5)]; at += d + .12
    return room(mix(*y, (thump(r, 62, .06, .3), at + .1, 0), (mw.rod(r, 330, .10, .5), at + .1, -4), (mm.sheet(r, 100, 40, .25, .3, .5, 5), at + .1, -9)), "shop", .22, .9)
@K("hangers_swing", n=3, dist=26, cls="prop", src=["sse_chains|Rattling chains or spurs; high metal clinks", COAT], desc="somebody has walked through the coats and is no longer there: the hangers go on, slower and slower (1.5 s)")
def _(r, i):
    y = [(rub(r, .4, bell(.4, .25), "coat", 0, 220, 4000), 0, -8)]; at = .02; d = .075
    while at < 1.35: y.append((norm(modal(strike(.16, r, .7, .25), np.array([2150, 3480, 5300]) * r.uniform(.94, 1.06), [.022, .014, .008], [1, .6, .35])), at, -3 - 13 * at)); y.append((take("sse_chains", "Rattling", (5.14, 11.49, 17.02, 22.78, 30.75, 35.20), len(y), .1, semi=-3, lo=900), at, -9 - 12 * at)); at += d * r.uniform(.8, 1.2); d *= 1.22
    return room(mix(*y), "shop", .14, .4)
@L("steps_together_loop", cls="loop", dist=30, src=["kenney_rpg|footstep"], desc="two friends walk in step, so that it sounds like one. One pair of feet; and one that is a hair late (8 s)")
def _(r, i):
    s = 8.0; o = np.zeros(n_(s)); n = 16
    for k in range(n): put(o, again("foot_terrazzo", r, k % 8), k * s / n + .05, .85); put(o, pitch(again("foot_terrazzo", r, (k * 3 + 1) % 8), 1.4), k * s / n + .05 + .045 + r.uniform(0, .018), .6); put(o, lp(again("foot_echo", r, k % 8), 1500), k * s / n + .05 + .20 + r.uniform(0, .02), .10 if k in (6, 7, 14, 15) else 0)
    return o
@K("strip_cut", n=2, dist=8, src=["dc_tools|Wire Cutter, Cutting", "paperlu|"], desc="scissors go once through a strip of photographs (.5 s)")
def _(r, i): s = .3; e = np.interp(t_(s), [0, .03, .24, s], [0, 1, .8, 0]); return dry(mix((norm(svf(white(s, r), 3200 + 1200 * np.linspace(0, 1, n_(s)), .9, "bp") * e * (.6 + .4 * smooth_rand(s, r, 70))), .04, -2), (norm(friction(s, r, .3 * e + .01, .7, 2100, 10, .3)) * e, .04, -13), (tick(r, 2600, .003, 900), .35, 0), (norm(modal(strike(.12, r, .8, .2), [3350, 5200, 7400], [.018, .012, .008], [1, .6, .4])), .35, -8)), .06)
# ================================================================ 7.9 the epilogue
@L("car_rain_inside_loop", cls="amb", dim="2D", dist=0, src=["rainkres|"], desc="rain on the roof of a small car, two people in it, nobody says anything (12 s, stereo)")
def _(r, i):
    s = 12.0; f = lambda: loop_fx(make_loop(coloured(s + 2, r, -3), s, 1.5), lambda q: bp(q, 180, 2600, 1)); b = np.stack([f(), f()], 1); b = b / np.std(b) * .10; m = np.array([170, 290, 460, 720, 1150, 1900]); n = int(s * 62)
    for k in range(n): q = r.uniform(.72, 1.35); y = norm(modal(strike(.05, r, r.uniform(.3, .75), .5), m * q, [.010, .009, .008, .006, .004, .003], r.uniform(.2, 1, 6))) * r.exponential(.16); p = r.uniform(.15, .85); at = r.uniform(0, s); put(b[:, 0], y, at, np.cos(p * np.pi / 2)); put(b[:, 1], y, at + r.uniform(0, .0006), np.sin(p * np.pi / 2))
    return b
