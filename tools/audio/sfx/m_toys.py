"""Toy Kingdom, arcade, playhouse, food court, scooter."""
from mat import *
G = "Toys, arcade & fun"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 16); k.setdefault("cls", "foley"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 14); k.setdefault("cls", "loop"); return loop(name, **k)
M = lambda m: 440 * 2 ** ((m - 69) / 12)
# ---------------------------------------------------------------- wind-up mechanics
def gears(r, sec, rate, shell=1.0):
    """spring motor + escapement in a thin tin / plastic shell"""
    n = n_(sec); f = np.broadcast_to(np.asarray(rate, float), n); ph = np.cumsum(f) / SR; k = np.nonzero(np.diff(np.floor(ph), prepend=-1) > 0)[0]; x = np.zeros(n)
    for j, a in enumerate(k):
        z = strike(.003, r, .9, .7); b = a + int(r.normal(0, 20)); 
        if 0 <= b < n - len(z): x[b:b + len(z)] += z * (1 if j % 2 else .6) * r.normal(1, .12) * (1.5 if j % 12 == 0 else 1)
    y = modal(x, np.array([830, 1510, 2440, 3650, 5200, 7600]) * shell, [.0032, .0026, .002, .0016, .0012, .0008], [.35, 1, 1, .9, .8, .5]); w = svf(r.standard_normal(n), 2600 * shell, 1.5, "bp") * (.4 + .6 * np.abs(np.sin(np.pi * ph))) ; return norm(y) + .10 * norm(w)
@L("toy_windup_loop", n=3, dist=12, src=["bmac_clock|multiwind"], desc="wind-up toy walking: 1 chattering teeth, 2 waddling tin robot, 3 small music-box drum bear (4 s)")
def _(r, i):
    s = 4.0; rt = [12, 8, 10][i]; g = make_loop(gears(r, s + 1, rt * (1 + .06 * np.sin(TAU * .5 * t_(s + 1))), [1.25, .85, 1][i]), s, .25); n = n_(s); o = np.zeros(n)
    if i == 0:
        for k in range(int(s * 6)): add(o, modal(strike(.08, r, .8, .4), [1350, 2210, 3400, 5100], [.006, .005, .004, .003], [1, .9, .6, .4]), k / 6, r.uniform(.7, 1))
    if i == 1:
        for k in range(int(s * 3)): add(o, modal(strike(.2, r, .5, .4), [420, 910, 1480, 2600, 3900], [.02, .018, .014, .01, .007], [1, .8, .7, .5, .3]), k / 3 + .01, r.uniform(.7, 1))
    if i == 2:
        for k in range(int(s * 4)): add(o, modal(strike(.12, r, .3, .5), [330, 560, 870, 1300], [.018, .014, .01, .007], [1, .7, .5, .3]), k / 4, 1 if k % 4 == 0 else .55)
    return g + .7 * norm(o)
@K("toy_wind", n=3, dist=10, src=["bmac_clock|multiwind", "bmac_clock|singlewind"], desc="winding the key (1-2 full, 3 single notch)")
def _(r, i): return [lambda: mix((A("bmac_clock", "multiwind1"), 0, 0), (A("bmac_clock", "multiwind2"), .95, 0)), lambda: A("bmac_clock", "multiwind2"), lambda: A("bmac_clock", "singlewind1")][i]()
@K("toy_rundown", dist=14, desc="wind-up toy runs down and stops (3.5 s) - use for 'something was moving here a second ago'")
def _(r, i): s = 3.5; f = np.interp(t_(s), [0, .8, 2.6, 3.3, s], [20, 17, 6, 1.6, .01]); return room(gears(r, s, f, 1.05) * seg(s, [(0, 1), (2.8, .6), (s, .4)]), "shop", .25, .4)
@K("toy_squeak", n=6, src=["squeaktoy|squeak"], desc="rubber squeak toy / plush squeaker underfoot")
def _(r, i): return vary(A("squeaktoy", ["squeak1", "squeak2", "squeak3", "squeak5", "squeak2", "squeak3"][i]), r, [.5, .5, .5, .5, 4, 5][i], 2)
@K("toy_horn", src=["bikehorn|bicycle-horn"], desc="clown bulb horn")
def _(r, i): return A("bikehorn", "bicycle-horn")
@K("toy_rattle", n=3, desc="plastic baby rattle / maraca")
def _(r, i): s = .5; return cloud(s, r, lambda q: modal(strike(.03, q, .9, .6), [1900, 3300, 5100, 7400], [.003, .003, .002, .002], [1, 1, .8, .5]), lambda t: 25 + 260 * np.exp(-((t - .08) / .05) ** 2) + 220 * np.exp(-((t - .3) / .06) ** 2), (.1, 1))
@K("toy_blocks", n=3, cls="prop", src=["metalwood|wood_falling"], desc="tower of blocks knocked over")
def _(r, i): return mix(*[(vary(A("metalwood", f"wood_falling_0{1 + (k + i) % 5}"), r, 3), .07 * k + r.uniform(0, .06), -1.5 * k) for k in range(5)])
@K("toy_xylophone", n=4, src=["xylo|xylophone"], desc="toy xylophone bar touched by something in the dark")
def _(r, i): return room(mix((pluck(1.2, M([84, 88, 79, 91][i]) * r.uniform(.992, 1.006), r, 1, .22), 0, 0), (modal(strike(.3, r, .7, .5), [2900, 4400], [.02, .012], [1, .6]), 0, -14)), "shop", .4, .7)
@L("toy_musicbox_loop", dist=16, desc="toy-shelf music box, 8 s original lullaby cell, slightly flat (the score's motif is in Music/)")
def _(r, i):
    L_ = 8.0; b = np.zeros(n_(L_ + 3)); seq = [(0, 81), (.5, 86), (1, 88), (1.5, 86), (2, 81), (3, 78), (3.5, 81), (4, 83), (4.5, 86), (5, 83), (5.5, 81), (6, 79), (7, 76)]
    for t, m in seq: f = M(m) * .985 * (1 + r.normal(0, .0012)); g = fm(2.6, f, 1, .15, .7) + .28 * fm(2.6, f * 2.756, 1, .1, .25) + .12 * fm(2.6, f * 5.4, 1, .1, .09); add(b, g, t + r.uniform(0, .02), r.uniform(.7, 1)); add(b, tick(r, 2600, .003, 900), t - .015 if t > .015 else t, .05)
    for t, m in ((0, 62), (2, 57), (4, 59), (6, 55)): add(b, fm(2.6, M(m) * .985, 1, .2, .9), t, .4)
    y = b[:n_(L_)].copy(); y[:n_(3)] += b[n_(L_):n_(L_ + 3)]; g = make_loop(gears(r, L_ + 1, 11, 1.2), L_, 1 / 11 * 2); return loop_room(norm(y) + .05 * g, "shop", .3, st=False)
# ---------------------------------------------------------------- arcade
def chip(r, notes, wave="sq", duty=.5, spd=.06, vib=0.0, dec=.09):
    o = np.zeros(n_(spd * len(notes) + .25)); 
    for k, m in enumerate(notes):
        if m is None: continue
        s = spd * (1 if k < len(notes) - 1 else 3); t = t_(s); f = M(m) * (1 + vib * np.sin(TAU * 7 * t)); x = sg.square(phase(f), duty) if wave == "sq" else (2 * np.abs(2 * ((phase(f) / TAU) % 1) - 1) - 1) if wave == "tri" else np.repeat(r.uniform(-1, 1, int(s * 6000) + 2), 8)[:len(t)]; add(o, fades(x * np.exp(-t / (dec * (1 if k < len(notes) - 1 else 2.5))), .0008, .004), k * spd, .6)
    return np.round(o * 15) / 15
BL = [[72, 76, 79, 84], [84, 79, 76, 72, 67], [60, 72, 60, 72, 84], [88, 88, None, 91], [67, 71, 74, 77, 79, 83], [96, 91, 87, 84, 80, 75, 72, 68], [79, 86, 91], [55, 58, 61, 64, 67, 70, 73, 76]]
@K("arcade_bleep", n=8, cls="device", dist=20, desc="cabinet attract blips (1-4 cheerful, 5-6 power up / hit, 7 coin, 8 wrong)")
def _(r, i): return room(speaker(chip(r, BL[i], "tri" if i in (3, 6) else "sq", [.5, .25, .125, .5, .25, .5, .5, .5][i], [.07, .07, .05, .08, .05, .045, .06, .07][i]), "arcade"), "shop", .25, .5)
@K("arcade_explosion", cls="device", dist=22, desc="8-bit explosion")
def _(r, i): s = .8; t = t_(s); h = np.maximum(2, (40 * t / s)).astype(int); x = np.repeat(r.uniform(-1, 1, len(t) // 3 + 1), 3)[:len(t)]; x = svf(x, 5200 * np.exp(-t / .22) + 200, .7); return room(speaker(np.round(x * np.exp(-t / .25) * 10) / 10, "arcade"), "shop", .25, .5)
@K("arcade_gameover", cls="device", dist=22, desc="cabinet game over, last note sags")
def _(r, i): return room(speaker(warp(chip(r, [72, 67, 64, 60, 57, 53, 48], "sq", .25, .15, .01, .16), np.linspace(1.05, .8, n_(1.35))), "arcade"), "shop", .25, .5)
@K("arcade_coin", src=["coindrop|coin_drop", "laleksic|pickup_coins"], desc="coin through the slot into the box + credit chirp")
def _(r, i): return mix((A("coindrop", "coin_drop"), 0, 0), (A("metalwood", "metal_hit_01"), .32, -7), (speaker(chip(r, [83, 88], "sq", .5, .07, 0, .14), "arcade"), .5, -5))
@K("arcade_button", n=4, dist=8, src=["clips87|click"], desc="arcade button / stick")
def _(r, i): return A("clips87", ["click20", "click49", "click53", "click75"][i])
@L("arcade_attract_loop", dist=24, desc="row of cabinets idling: overlapping chip jingles, 12 s (day / powered arcade)")
def _(r, i):
    L_ = 12.0; n = n_(L_); o = np.zeros((n, 2)); prog = [48, 43, 45, 41]
    for v, (sc, pn, g) in enumerate((([0, 4, 7, 12, 7, 4], -.6, .5), ([12, 11, 7, 4, 7, 11], .5, .4), ([0, 7, 12, 16], .1, .35))):
        st = [.125, .1667, .25][v]; b = np.zeros(n)
        for k in range(int(L_ / st)):
            if (k // 16) % (2 + v) == v % 2: continue
            c = prog[int(k * st // 3) % 4]; add(b, chip(r, [c + 24 + 12 * (v == 1) + sc[k % len(sc)] + [0, 2, -3][v]], "sq", [.25, .5, .125][v], st * .5, 0, .07), k * st, .6)
        o += pan(loop_fx(b[:n], lambda q: speaker(q, "arcade")), pn) * g
    return loop_room(norm(o), "shop", .6, st=True)
@L("arcade_dead_loop", cls="quietloop", dist=14, desc="arcade at night: one cabinet stuck on a slowed, wrong note + monitor whine (8 s)")
def _(r, i): s = 8; t = t_(s); f = per(M(46), s); x = sg.square(TAU * f * t, .25) * (.5 + .5 * np.sin(TAU * per(.25, s) * t)) + .5 * sg.square(TAU * per(M(52) * 1.01, s) * t, .5) * (np.sin(TAU * per(.375, s) * t) > .6); return loop_room(loop_fx(x, lambda q: lp(speaker(q, "arcade"), 1400)) + .06 * np.sin(TAU * per(15734, s) * t), "shop", .7, st=False)
@L("claw_move_loop", cls="machine", dist=14, desc="claw gantry motor (2 s)")
def _(r, i):
    s = 2.0; t = t_(s); y = np.zeros(len(t))
    for k in range(1, 9): y += np.sin(TAU * per(148 * k, s) * t + r.uniform(0, 6) + .5 * np.sin(TAU * per(13.5, s) * t)) * k ** -.8
    return norm(y) * .5 + .35 * norm(make_loop(bp(white(s + 1, r), 900, 5000, 1), s, .2)) * (.6 + .4 * np.sin(TAU * per(13.5, s) * t))
@K("claw_drop", cls="prop", dist=16, desc="claw goes down: motor + cable, soft landing in plush")
def _(r, i): s = 1.7; return mix((motor(trapz(s, .1, .1, 120, 300, r, .02), r, 9, 8, .6) * trapz(s, .05, .06, 0, 1), 0, -5), (thump(r, 90, .04, .2), s - .03, 0), (norm(fur(r, .3, np.exp(-t_(.3) / .08), .6)), s - .03, -8), (tick(r, 1100, .006, 300, .1), s, -5))
@K("claw_grab", dist=14, src=["metalwood|metal_hit"], desc="solenoid closes the claw")
def _(r, i): return mix((tick(r, 1500, .006, 260, .12), 0, 0), (A("metalwood", "metal_hit_05"), .01, -3), (A("metalwood", "metal_falling_02"), .05, -13))
@K("claw_win", cls="device", dist=22, desc="prize chute: thud + fanfare")
def _(r, i): return room(mix((thump(r, 100, .05, .2), 0, 0), (norm(fur(r, .3, np.exp(-t_(.3) / .07), .6)), .02, -9), (speaker(chip(r, [72, 72, 72, 76, 79, 76, 79, 84], "sq", .25, .09, .005, .14), "arcade"), .25, -2)), "shop", .25, .5)
@K("photobooth_flash", n=2, cls="device", dist=16, src=["camerath|photo"], desc="photo booth: capacitor whine, flash pop")
def _(r, i): t = t_(.7); return room(mix((tone(.7, 3000 + 6500 * (t / .7) ** .6) * (t / .7) ** 2 * np.minimum(1, (.7 - t) / .01), 0, -22), (tick(r, 1400, .008, 500, .1), .7, 0), (norm(hp(r.standard_normal(n_(.05)), 1200) * np.exp(-t_(.05) / .006)), .7, -3), (A("camerath", "photo"), .69, -4)), "small", .3, .3)
@K("photobooth_print", dist=14, src=["mech7|mechanical_clicks"], desc="strip printed and dropped, 3 s")
def _(r, i): s = 2.6; return mix((motor(trapz(s, .1, .1, 90, 180, r, .05), r, 6, 8, .8) * (.6 + .4 * (np.sin(TAU * 4 * t_(s)) > 0)), 0, -3), (bp(r.standard_normal(n_(s)), 2000, 8000) * np.maximum(0, np.sin(TAU * 4 * t_(s))) * .3, 0, -8), (A("rpg80", "book_01"), 2.65, -4))
# ---------------------------------------------------------------- popcorn
def pop(r):
    s = .09; t = t_(s); f = r.uniform(520, 1500); x = r.standard_normal(len(t)) * np.exp(-t / r.uniform(.002, .005)); y = svf(x, f, 1.4, "bp") + .5 * svf(x, f * 2.6, 1.2, "bp") + .25 * hp(x, 4000); k = modal(strike(s, r, .6, .4), [980, 2150, 3600, 5400], [.012, .010, .007, .004], [1, .8, .6, .4]); return norm(y) + r.uniform(.05, .35) * norm(k)
@K("popcorn_pop", n=6, dist=12, desc="single kernel hits the kettle lid")
def _(r, i): return room(pop(r), "small", .2, .1)
@L("popcorn_loop", cls="machine", dist=16, src=["house|boiling"], desc="popcorn machine at full tilt: pops, sizzle, kettle motor (8 s)")
def _(r, i):
    s = 8; p = cloud(s, r, pop, lambda t: 13 + 7 * np.sin(TAU * t / s) , (.1, 1), loop=True); si = make_loop(hp(white(s + 1, r), 3500) * (.6 + .4 * smooth_rand(s + 1, r, 40)), s); cr = cloud(s, r, lambda q: svf(q.standard_normal(200), q.uniform(3000, 8000), 3, "bp") * np.exp(-np.arange(200) / 30), 160, (.03, 1), loop=True); t = t_(s); mo = sum(np.sin(TAU * per(60 * k, s) * t + k) / k for k in (1, 2, 3, 4, 7)) * (1 + .2 * np.sin(TAU * per(.5, s) * t)); return p + .10 * norm(si) + .22 * norm(cr) + .012 * hp(mo, 150)
@K("popcorn_scoop", n=2, src=["more202|Plastic", "misc58|Paper_Crunch"], desc="scoop into a paper bag")
def _(r, i): s = .8; return mix((cloud(s, r, lambda q: svf(q.standard_normal(300), q.uniform(1500, 5200), 1.6, "bp") * np.exp(-np.arange(300) / 45), lambda t: 420 * np.sin(np.pi * t / s) ** 2 + 5, (.05, 1)), 0, 0), (A("misc58", "Paper_Crunch"), .35, -4))
@K("eat_crunch", n=3, cls="stepsoft", dim="2D", dist=0, src=["misc58|Crunch"], desc="crackers / popcorn eaten (the three quiet minutes)")
def _(r, i): return lp(A("misc58", f"Crunch_0{1 + i}"), 7000)
# ---------------------------------------------------------------- ball pit
def ball(q):
    """hollow polyethylene ball: 2 ms papery clack, hardly any pitch"""
    f = q.uniform(700, 1900); x = strike(.03, q, .5, 1.6); return norm(modal(x, [f, f * 1.61, f * 2.47, f * 3.7], [.0026, .002, .0014, .001], [1, .9, .6, .4])) + .35 * norm(svf(q.standard_normal(len(x)) * np.exp(-t_(.03) / .002), f * 1.8, .8, "bp"))
@K("ballpit_move", n=6, dist=18, src=["more202|Plastic"], desc="wading through the ball pit, one push each")
def _(r, i): s = r.uniform(.7, 1.2); e = lambda t: 320 * np.sin(np.pi * min(1, t / s)) ** 1.5 + 6; return room(mix((cloud(s + .2, r, ball, e, (.05, 1)), 0, 0), (norm(fur(r, s, np.sin(np.pi * t_(s) / s) ** 1.5, 1.2)), 0, -17), (lp(r.standard_normal(n_(s)), 300) * np.sin(np.pi * t_(s) / s) ** 2, 0, -24)), "shop", .2, .3)
@K("ballpit_dive", cls="prop", dist=25, desc="body goes into the ball pit; hundreds of balls resettle (2 s)")
def _(r, i): return room(mix((cloud(2.0, r, ball, lambda t: 900 * np.exp(-t / .35) + 8, (.05, 1)), 0, 0), (thump(r, 62, .06, .3), .02, -6)), "shop", .22, .5)
@K("ballpit_ball", n=4, dist=14, desc="a single ball rolls and bounces out of the pit")
def _(r, i):
    x = []; t = 0; d = r.uniform(.28, .4); g = 0; b = ball(r)
    while d > .02 and len(x) < 22: x.append((vary(ball(np.random.default_rng(i)), r, .3), t, g)); t += d; d *= .74; g -= 2.4
    return room(mix(*x), "shop", .25, .4)
# ---------------------------------------------------------------- scooter (mall rental animal scooter)
@L("scooter_motor_loop", cls="machine", dim="2D", dist=20, desc="rental plush scooter at speed: chain whine, gearbox, soft tyres (4 s; pitch 0.6-1.2 in code)")
def _(r, i):
    s = 4.0; t = t_(s); y = np.zeros(len(t)); w = .6 * np.sin(TAU * per(6, s) * t)
    for k, g in ((1, 1), (2, .8), (3, .5), (4, .35), (6, .3), (9, .2), (12, .12)): y += g * np.sin(TAU * per(187 * k, s) * t + w * k * .25 + r.uniform(0, 6))
    ch = np.zeros(len(t)); [add(ch, tick(r, r.uniform(1400, 2300), .003, 520), q / 24 + r.uniform(0, .004), r.uniform(.2, .6)) for q in range(int(s * 24) - 1)]; ty = make_loop(bp(pink(s + 1, r), 90, 1400, 1), s); return norm(y) * .5 + .28 * norm(ch) + .5 * norm(ty)
@K("scooter_start", cls="prop", dim="2D", dist=20, desc="scooter pedal: relay + motor pulls away")
def _(r, i): s = 1.3; return mix((tick(r, 900, .008, 200, .12), 0, 0), (motor(np.interp(t_(s), [0, .8, s], [30, 187, 190]), r, 11, 9, .5) * seg(s, [(0, 0), (.1, .9), (.9, .8), (s, 0)]), .02, -2))
@K("scooter_stop", cls="prop", dim="2D", dist=20, desc="scooter coasts to a stop with a rubber chirp")
def _(r, i): s = 1.1; import m_feet; return mix((motor(np.interp(t_(s), [0, .8, s], [187, 40, 20]), r, 11, 9, .5) * seg(s, [(0, .9), (.8, .4), (s, 0)]), 0, 0), (m_feet.rubber(r, .14), .72, -14), (tick(r, 800, .008, 180, .12), .95, -3))
@K("scooter_bump", n=3, cls="prop", dist=22, desc="scooter hits something: hollow plastic body, bell jolts")
def _(r, i): return room(mix((modal(strike(.35, r, .25, .4), np.array([120, 210, 340, 560, 910, 1500]) * r.uniform(.94, 1.06), [.018, .015, .012, .009, .007, .005], [1, .9, .7, .5, .35, .2]), 0, 0), (thump(r, 75, .05, .2), 0, -2), (bellt(.8, 1460, r, .25, 1.2), .01, -21)), "atrium", .16, .8)
@K("scooter_bell", src=["bikebell|bicycle"], desc="scooter bell")
def _(r, i): return A("bikebell", "bicycle-1")
@L("scooter_jingle_loop", cls="machine", dist=26, desc="the scooter's one melody, tiny speaker, 7.2 s, original two-voice tune")
def _(r, i):
    b = .15; seq = [72, 76, 79, 76, 81, 79, 76, None, 74, 77, 81, 77, 83, 81, 77, None, 76, 79, 84, 79, 83, 79, 76, 74, 72, None, 79, None, 72, None, None, None] ; base_ = [48, 55, 52, 55, 50, 57, 53, 57, 52, 55, 48, 55, 48, 55, 48, None]; bt = 7.2 / 32; o = np.zeros(n_(7.2))
    for k, m in enumerate(seq):
        if m: add(o, fades(sg.square(TAU * M(m + 12) * t_(bt * .85), .5) * np.exp(-t_(bt * .85) / .12), .001, .01), k * bt, .7)
    for k, m in enumerate(base_):
        if m: add(o, fades(sg.square(TAU * M(m + 12) * t_(bt * .8), .25) * np.exp(-t_(bt * .8) / .08), .001, .01), k * bt * 2, .45)
    return loop_fx(o, lambda q: speaker(q, "toy"))
@K("scooter_jingle_die", cls="prop", dist=26, desc="jingle runs out of battery (3 s) - chapter 2 callback")
def _(r, i): x = REG["scooter_jingle_loop"]["fn"](r, 0)[:n_(3.6)]; return room(lp(tapestop(x, .6, 2.6, 1.3), 5000), "atrium", .3, 1.4)
# ---------------------------------------------------------------- misc fun
@K("balloon_pop", cls="impact", dist=35, src=["balloon|balloon_pop"], desc="balloon pops in the atrium")
def _(r, i): return room(A("balloon", "balloon_pop"), "atrium", .45, 2)
@K("balloon_rub", n=3, src=["squeaktoy|squeak"], desc="balloon rubbed / twisted")
def _(r, i):
    s = r.uniform(.4, .8); v = np.sin(np.pi * t_(s) / s) ** .8 * (.5 + .5 * smooth_rand(s, r, 9)); f = 300 + 500 * v * r.uniform(.8, 1.4); g = glottis(f, r, .05, .3, .35, 9000) * (smooth_rand(s, r, 22) > .3); y = lp(g, 7000) ; return hp(formants(y, (900, 1700, 2900, 4600), (160, 200, 300, 500), (1, .9, .8, .5)) + .25 * y, 300) * v
@K("jackinbox", cls="prop", dist=20, src=["springs|door spring"], desc="jack-in-the-box: crank notches, lid, spring")
def _(r, i): return room(mix(*[(tick(r, 1700, .003, 600), .14 * k + .02 * r.random(), -7) for k in range(9)], (tick(r, 700, .01, 220, .15), 1.45, 0), (A("springs", "Region #1"), 1.46, 0)), "shop", .25, .5)
@K("slide_body", n=2, dist=16, src=["more202|Cloth"], desc="going down the plastic slide")
def _(r, i): s = 1.1; e = np.sin(np.pi * t_(s) / s) ** .8; return room(mix((norm(svf(r.standard_normal(n_(s)), 400 + 900 * e, .8, "bp") * e), 0, 0), (norm(fur(r, s, e, .8)), 0, -4), (modal(strike(.3, r, .2, .3), [95, 160, 270, 430], [.05, .04, .03, .02], [1, .8, .6, .4]), s - .05, -1)), "small", .4, .4)
