"""Hands at work: hiding places, things that are carried and dropped, chalk, ladder, mop, the dolls that answer, and the panels one repairs with the back to the dark."""
from near import *
import m_mech as mm, m_elec as el
G = "Hiding, carrying, repairing"; GM = "Minigames (mg_*)"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 16); k.setdefault("cls", "foley"); return sfx(name, **k)
def Q(name, **k): k.setdefault("group", GM); k.setdefault("dist", 14); k.setdefault("cls", "foley"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", GM); k.setdefault("dist", 9); return loop(name, **k)
def squash(x, k): return norm(sat(norm(x) * k, k))
def rod(r, f, ring=.09, sec=.5): a, d, g = bar_modes(f, 6, ring, r); return norm(modal(strike(sec, r, .82, .4), a, np.maximum(d, .012), g))
def flap(k, semi=0.0): a, d = ((.45, .46), (6.34, .35), (.62, .30), (10.9, .5), (2.45, .45))[k % 5]; return norm(hp(cut("dc_objects", "Lift Flaps", a, a + d, semi, 105, 6500, quiet=(9.0, 10.0), red=12, o=.08), 210, 4))
def box(r, f=88): return norm(modal(strike(.35, r, .25, .5), np.array([1, 1.62, 2.35, 3.4, 5.1]) * f, [.035, .03, .02, .014, .01], [1, .8, .55, .3, .2]))          # a big empty carton answers
# ---------------------------------------------------------------- hiding places
@K("carton_in", n=3, dist=20, src=["dc_objects|Box, Cardboard, Lift Flaps, Close, Open, Slow, Fast", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="into (or out of) a big moving box: flap up, a knee against the wall, the flap comes down (1.3 s)")
def _(r, i): return room(mix((flap(i), 0, -2), (rub(r, .7, bell(.7), "heavy", -1, 160, 4200), .25, -6), (box(r, 84 + 6 * i), .42, 0), (thump(r, 74, .035, .16, .4), .42, -4), (box(r, 101), .66 + .03 * i, -5), (norm(svf(white(.4, r), 900, .7, "bp") * bell(.4, .3)), .68, -12), (flap(i + 2, -2), .95, -2)), "small", .10, .25)
@K("carton_shift", n=5, cls="stepsoft", dist=12, src=["dc_objects|Box, Cardboard, Lift Flaps, Close, Open, Slow, Fast", "red_foley2|R18-05-Put On and Take Off Coat"], desc="somebody breathes too hard inside a cardboard box: the wall gives and comes back")
def _(r, i): s = .32; return dry(mix((box(r, r.uniform(86, 118)), .03, -4), (rub(r, s, bell(s, .4), "coat", 0, 180, 3600), 0, -3), (fades(lp(flap(i, -1), 3800)[:n_(.26)], .004, .1), .05, -4), (tick(r, 1300, .003, 330), .16 + r.uniform(0, .06), -14)))
@K("dust_sheet", n=5, dist=14, src=["red_foley1|R17-26-Canvas Bag", "red_foley2|R18-05-Put On and Take Off Coat"], desc="a painter's sheet over old furniture is lifted, or drags with him: thin cotton, much of it, dust")
def _(r, i): s = .62 + .05 * i; e = bell(s, (.3, .45, .25, .5, .35)[i], .9); return dry(mix((rub(r, s, e, "coat", 2, 350, 7500), 0, 0), (rub(r, s, bell(s, .5), "canvas", 1, 260, 3600), .04, -6), (norm(svf(white(s, r), 700 + 1900 * e, .7, "bp") * e ** 1.4), 0, -6), (dust(r, .4, 40, (2500, 6500), .0015, lambda t: np.exp(-t / .15)), s * .5, -24)), .09)
@K("garment_bags", n=4, dist=14, src=["more202|Plastic_0", "red_foley2|R18-05-Put On and Take Off Coat", "sse_chains|Rattling chains or spurs; high metal clinks"], desc="between dry-cleaned dresses in their plastic: film slides on film, one hanger ticks on the rail")
def _(r, i):
    s = .62; e = bell(s, .4, .8); a = shape(hp(np.concatenate([S("more202", f"Plastic_{k:02d}", *q) for k, q in (((1, (.15, .6)), (5, (.04, .3))), ((7, (.04, .34)), (3, (.5, 1.0))), ((5, (.04, .3)), (7, (.04, .34))), ((3, (.5, 1.0)), (1, (.15, .6))))[i]]), 900, 4), np.interp(np.linspace(0, 1, 9), [0, .3, .7, 1], [.3, 1, .7, .1]), 120); return dry(mix((hshelf(pitch(fit(a, n_(s * .8)), -3), 5200, -4) * bell(s * .8 * 2 ** .25, .4, .5)[:len(pitch(fit(a, n_(s * .8)), -3))], 0, 0), (hp(rub(r, s, e, "coat", 1, 600, 5200), 700, 4), 0, -14), (take("sse_chains", "Rattling", (3.94, 7.19, 8.53, 13.99), i, .14, semi=-7, lo=500), .30, -14)), .09)
@K("hangers_ring", n=5, dist=20, src=["red_foley2|R18-05-Put On and Take Off Coat", "sse_chains|Rattling chains or spurs; high metal clinks"], desc="wire hangers on a chrome rail, touched by a shoulder: they go on for a moment after one has stopped")
def _(r, i):
    y = [(rub(r, .4, bell(.4, .3), "coat", 0, 200, 3800), 0, -9)]; at = .03; g = 0
    for k in range(7 + i % 3):
        f = r.uniform(1750, 2900); w = norm(modal(strike(.35, r, .85, .15), f * np.array([1, 1.51, 2.36, 3.12, 4.4]), np.array([.05, .038, .024, .016, .01]) * r.uniform(.6, 1.2), [1, .8, .6, .4, .3])); y.append((w, at, g - 4 - r.uniform(0, 4))); y.append((take("sse_chains", "Rattling", (2.66, 5.14, 11.49, 14.02, 17.02, 18.36, 21.33, 23.99), i * 2 + k, .20, semi=-4.5 + r.uniform(-1, 1), lo=600), at, g - 2 - r.uniform(0, 3))); at += r.uniform(.04, .13) * (1 + .12 * k); g -= 1.6
    return room(mix(*y), "small", .10, .25)
@K("popcorn_crunch", n=6, dist=14, src=["misc58|Crunch_0", "red_foley2|R18-14-Heavy Clothing Movement in Room", "red_foley4|R04-38-Crackling and Crunching"], desc="a hand, then a knee, on old popcorn between two rows of seats")
def _(r, i):
    c = lp(pitch(A("misc58", f"Crunch_0{1 + i % 5}"), -3 - .6 * (i % 3)), 5200); a = .6 + 1.55 * i; f = shape(cut("red_foley4", "R04-38", a, a + .4, -2, 200, 6000, red=8), bell(.36, .3), 90); return dry(mix((fades(c[:n_(.26)], .002, .1), 0, 0), (f, .05, -5), (thump(r, 96, .02, .1, .3), .02, -7), (rub(r, .3, bell(.3), "heavy", 0, 200, 3000), .04, -12)))
@K("seat_flip", n=3, cls="prop", dist=30, src=["dc_wood|Board Hits", "springs|door spring - Region #2"], desc="an old cinema seat snaps up when the weight leaves it: spring, hinge, the back answers, once more, softer")
def _(r, i):
    s = .22; sp = cut("springs", "Region #2", .02 + .05 * i, .45, -4, 200, 4200); return room(mix((norm(svf(white(s, r), np.linspace(400, 1300, n_(s)), .8, "bp") * bell(s, .8)), 0, -15), (sp, .02, -10), (take("dc_wood", "Board Hits", (5.54, 7.65, 8.38), i, .22, semi=-5, hi=3200), .20, 0), (thump(r, 84, .035, .18, .4), .20, -1), (tick(r, 1100, .005, 280), .203, -8), (take("dc_wood", "Board Hits", (7.65, 8.38, 5.54), i, .18, semi=-4, hi=2200), .33 + .015 * i, -10), (thump(r, 96, .025, .12), .33 + .015 * i, -10)), "shop", .20, .7)
@K("dust_cloth", n=4, cls="stepsoft", dist=10, src=["red_foley2|R18-05-Put On and Take Off Coat"], desc="a dry cloth goes once over a marble plinth and round the corner")
def _(r, i): s = .50; t = t_(s); e = np.interp(t, [0, .06, .2, .27, .4, s], [0, .9, .7, .25, 1, 0]); return dry(mix((rub(r, s, e, "coat", 3, 500, 7000), 0, 0), (norm(svf(white(s, r), 1500 + 1600 * e, 1, "bp") * e ** 1.3), 0, -5), (thump(r, 170, .01, .05, .3), .0, -14)))
@K("mop_wet", n=4, dist=16, src=["towel|wet_towel_on_floor-0", "water40|slime_"], desc="a wet mop is laid down and pulled in a long curve over tiles, handle ticks in the wringer hook")
def _(r, i):
    s = .62; t = t_(s); e = np.interp(t, [0, .05, .3, .5, s], [0, .6, 1, .7, 0]); a = lp(pitch(A("towel", f"floor-0{1 + 2 * i}"), -3), 2600); st = np.abs(smooth_rand(s, r, 26)); return dry(mix((a[:n_(.3)], 0, -3), (norm(svf(white(s, r), 700 + 1500 * e, .7, "bp") * e * (.6 + .4 * st)), .03, -1), (fit(wet(r, 3 + i, -4, 2600), n_(.4)) * bell(.4), .10, -4), (wet(r, 9 + i, -1, 3400), .36, -8), (tick(r, 700, .006, 210), .52 + .02 * i, -15)), .14)
# ---------------------------------------------------------------- things in the hand
@K("chalk_tick", n=4, dist=12, desc="tailor's chalk on a wall or a shoulder: down, across. Two strokes, a little squeal in one of four")
def _(r, i):
    def stroke(d, f0, g):
        v = bell(d, .3, .7); st = friction(d, r, .5 * v, .7 * v, f0, 14, .8); return norm(svf(white(d, r), f0 * 1.6, 1.3, "bp") * v * (.45 + .55 * (smooth_rand(d, r, 160) > 0))) + g * norm(st)
    return dry(mix((tick(r, 2600, .0014, 520), 0, -3), (stroke(.13, 2300, .3), .003, -2), (tick(r, 2300, .0014, 480), .24 + .02 * i, -4), (stroke(.11, 2700, .5 if i == 2 else .3), .243 + .02 * i, -3), (box(r, 210), .0, -13), (dust(r, .2, 60, (3000, 7000), .001, lambda t: np.exp(-t / .06)), .3, -24)), .08)
@K("coin_land", n=4, dist=26, src=["dc_objects|"], desc="one coin falls on tiles and spins itself flat. In an empty mall it is heard three shops away")
def _(r, i):
    p, e = (("Quarter, Drop, Spin 02", 1.7), ("Quarter, Drop, Spin 03", 1.5), ("Nickel, Drop, Spin 02", 1.5), ("Quarter, Drop, Spin 07", 1.6))[i]; x = S("dc_objects", p, 0, e); q = S("dc_objects", p); q = q[-n_(.15):]; x = norm(fades(hp(denoise(x, q, 14), 500), .001, .35)); return room(x, "atrium", .10, .9)
def coins(k): return hshelf(pitch(hp(A("more202", f"Money_{k:02d}"), 300), -4), 6500, -6)
@K("coins_rattle", n=5, dist=24, src=["more202|Money_"], desc="eleven quarters in a tin: it tells on you with every step")
def _(r, i):
    ks = ((2, 5, 9), (11, 14, 3), (17, 20, 6), (23, 26, 12), (29, 32, 15))[i]; tin = np.array([612, 1130, 1790, 2640, 3820]); y = []; at = 0
    for k, m in enumerate(ks): c = coins(m)[:n_(.32)]; y += [(norm(fades(c, .001, .1)), at, -k * 2.5), (norm(modal(c, tin, [.022, .018, .012, .009, .006], [1, .8, .7, .4, .3])), at, -1 - k * 2.5)]; at += r.uniform(.07, .13)
    return dry(mix(*y, (thump(r, 240, .01, .05, .2), 0, -12)), .10)
def slosh(r, i, s=.6, semi=-6): return fit(lp(pitch(mix((A("water40", f"splash_{(2, 6, 9, 12)[i % 4]:02d}"), 0, 0), (A("water40", f"slime_{3 + 2 * (i % 5):02d}"), .09, -3), (A("water40", f"bubble_0{1 + i % 3}"), .16, -15)), semi), 1500), n_(s))
def pail(k, semi=-3.0): return take("dc_metal", "Pail", (6.28, 14.0, 9.70, 12.53, 8.98), k, .36, semi=semi, lo=70, hi=5200)
@K("fuel_can_lift", n=2, dist=18, src=["dc_metal|Big Metal Pail, Clanks", "red_foley2|R18-05-Put On and Take Off Coat", "water40|"], desc="the jerry can is taken by its handle: grip, sheet metal oil-cans, two gallons move inside")
def _(r, i): return dry(mix((tick(r, 800, .006, 260), 0, -7), (pail(i, -1), .02, -5), (rub(r, .3, bell(.3), "coat", -1, 200, 3000), 0, -12), (slosh(r, i, .7), .12, -1), (slosh(r, i + 1, .5, -5), .42, -7)), .14)
@K("fuel_can_down", n=3, cls="prop", dist=30, src=["dc_metal|Big Metal Pail, Clanks", "water40|"], desc="and put down, half full: a dull boom, then the fuel catches up with the can")
def _(r, i): return room(mix((pail(i + 2, -4), 0, 0), (thump(r, 78, .045, .22, .4), 0, 0), (mm.sheet(r, 175, 26, .16, .3, .45), .002, -9), (slosh(r, i, .7), .05, -4), (slosh(r, i + 2, .6, -5), .34, -9), (tick(r, 1500, .004, 420), .09, -13)), "shop", .14, .5)
@K("fuel_drip", n=5, cls="stepsoft", dist=9, desc="a drop of fuel from the cap that does not close, on tiles")
def _(r, i): f = r.uniform(620, 860); s = .09; t = t_(s); return dry(mix((norm(np.sin(phase(f * (1 + 1.1 * t / s))) * np.exp(-t / .012)), .006, -4), (norm(hp(white(.02, r), 1800) * np.exp(-t_(.02) / .003)), 0, -6), (thump(r, 260, .006, .04, .3), 0, -5), (norm(np.sin(phase(f * 1.6 * (1 + t / s))) * np.exp(-t / .008)), .05 + r.uniform(0, .02), -14)), .16)
@K("handle_drop", n=3, cls="prop", dist=40, src=["dc_metal|Wrench, Drop, On Concrete"], desc="the winding handle, two pounds of forged steel, hits the mall floor and rolls on its elbow")
def _(r, i):
    x = cut("dc_metal", "Wrench, Drop, On Concrete", (0.0, 3.10, 7.35)[i], (.62, 3.7, 7.98)[i], -7, 110, 9000, quiet=(4.4, 5.2)); y = [(x, 0, 0), (rod(r, 470, .16, .8), 0, -3), (thump(r, 92, .035, .16, .4), 0, -1)]; at, g = .24, -7
    for k in range(3): y += [(rod(r, 470 * r.uniform(.985, 1.015), .13, .6), at, g), (tick(r, 1500, .004, 340), at, g + 2)]; at += .15 * .72 ** k; g -= 4
    return room(mix(*y), "atrium", .20, 1.3)
@K("porcelain_set", n=2, dist=18, src=["dc_ceramics|Bowl, Ceramic, Pick Up, Put Down"], desc="something made of porcelain is set down, very exactly, on something hard")
def _(r, i): return dry(mix((take("dc_ceramics", "Bowl, Ceramic", (7.25, 14.3), i, .30, semi=1, lo=160, hi=8000), 0, 0), (porc_hit(r, .9, .5, 1.3, .2, .6), .001, -6), (porc_hit(r, .7, .5, 1.6, .12), .055 + .01 * i, -14), (porc_scrape(r, .16, .2 * bell(.16), .8, .5), .07, -22)), .16)
@K("porcelain_drop", n=3, cls="prop", dist=40, src=["dc_ceramics|Ceramic, Clink", "dc_ceramics|Cookie Jar, Open, Close"], desc="a mannequin's hand hits the floor: it is hollow, it loses a finger, the finger rolls on")
def _(r, i):
    y = [(porc_hit(r, 1.5, .8, .9, .4, .8), 0, 0), (cut("dc_ceramics", "Ceramic, Clink", 0, .3, -4 - i, 200, 9000), 0, -1), (cut("dc_ceramics", "Cookie Jar", 5.83, 6.1, -2, 150, 6000, on=True), .001, -3), (thump(r, 120, .02, .1, .4), 0, -3)]; at, g = .15 + .02 * i, -5
    for k in range(7): y.append((porc_hit(r, r.uniform(.3, .55), .8, 1.4, .14), at, g - r.uniform(0, 3))); at += r.uniform(.05, .13) * (1 - .07 * k); g -= 2.1
    y.append((porc_scrape(r, .35, .3 * np.exp(-t_(.35) / .14), .35, .5), at - .1, -21)); return room(mix(*y), "atrium", .20, 1.3)
# ---------------------------------------------------------------- ladder
@K("ladder_step", n=6, dist=20, src=["dc_metal|Big Metal Pail, Clanks", "foot_haeldb|step_metal", "red_foley1|R17-26-Canvas Bag"], desc="a shoe on the rung of a steel ladder; the whole ladder knows about it")
def _(r, i): return room(mix((cut("foot_haeldb", "step_metal", 0, .35, -3 + .7 * (i % 3), 90, 6000) if i % 2 else pail(i, 1), 0, -3), (rod(r, r.choice([392, 415, 440, 466]), .06, .4), 0, -5), (thump(r, 98, .025, .12, .4), 0, -4), (rub(r, .16, bell(.16, .3), "canvas", 2, 300, 4000), .02, -10), (tick(r, 1900, .003, 560), .09 + r.uniform(0, .03), -16)), "corridor", .10, .5)
@K("ladder_down", cls="impact", dist=40, src=["dc_metal|Big Metal Pail, Clanks", "dc_metal|Metal, Clank, Thin", "red_metal|R16-43-Metal Rattling and Dragging"], desc="the escape ladder is pulled and runs down its rails, rung after rung, and stands (1.5 s). Everybody has heard it")
def _(r, i):
    s = .95; t = t_(s); e = np.interp(t, [0, .06, .6, s], [0, .5, 1, .85]); a = shape(cut("red_metal", "R16-43", 9.2, 10.4, -1, 130, 7000), e, 60)[:n_(s)]; y = [(tick(r, 900, .007, 300), 0, -4), (a, .08, -4)]; at = .10; d = .13
    while at < s + .02: y.append((rod(r, 330 * r.uniform(.98, 1.02), .05, .25), at, -9 + 4 * at / s)); y.append((tick(r, 1300, .004, 360), at, -10 + 4 * at / s)); at += d; d = max(.045, d * .87)
    return room(mix(*y, (cut("dc_metal", "Clank, Thin", .01, .6, -7), s + .08, 0), (pail(1, -7), s + .08, 0), (thump(r, 62, .06, .3, .5), s + .08, 2), (rod(r, 300, .2, .9), s + .082, -5), (pail(3, -6), s + .21, -10)), "corridor", .22, 1.2)
# ---------------------------------------------------------------- dolls and walkie-talkie
@K("doll_hello", cls="device", dist=16, desc="a doll's voice box wakes a tenth of a second before she speaks: relay, breath of a tiny amplifier, one eyelid (.4 s; the words are a voice line)")
def _(r, i): s = .36; h = speaker(.5 * r.standard_normal(n_(s)) + .4 * np.sin(TAU * 120 * t_(s)), "toy") * np.interp(t_(s), [0, .02, .25, s], [0, 1, .7, 0]); return dry(mix((click2(r, 1900, .021, 420, .003), .004, 0), (norm(h), .03, -15), (porc_hit(r, .32, .6, 2.2, .08), .16, -9), (tick(r, 1100, .004, 380), .162, -8)), .10)
@K("doll_whisper", n=4, cls="device", dist=26, desc="the echo doll says after him what he has whispered, through forty cents' worth of loudspeaker: too fast, too high, without a throat (.9 s)")
def _(r, i):
    s = .78; v = babble(s + .3, r, 210, ("aeoi", "oeai", "ieao", "aoei")[i], 5.4, whisper=True, scale=1.18, pause=.05)[n_(.1):n_(.1 + s)]; v = norm(v) * np.interp(t_(s), [0, .04, s - .12, s], [0, 1, .9, 0]); q = np.round(sat(v * 1.8, 1.5) * 28) / 28; x = speaker(.9 * q + .02 * r.standard_normal(len(q)), "toy"); return dry(mix((tick(r, 1900, .002, 480), .002, -8), (norm(peq(x, 2300, 4, 1.3)), .03, 0), (tick(r, 1600, .002, 420), s + .05, -12)), .10)
@K("walkie_bubbles", cls="device", dist=20, src=["water40|loop_bubbles_1"], desc="walkie-talkie: somebody holds the button down and says nothing. An aquarium pump, far too close. Then he lets go (7 s; also runs as a loop)")
def _(r, i):
    s = 7.0; n = n_(s); b = S("water40", "loop_bubbles_1"); b = hp(b, 180); on = 5.55; k = np.zeros(n_(on)); at = 0.0
    while at < on - .1: a = r.uniform(0, 2.4); d = r.uniform(.7, 1.8); g = norm(fades(warp(b[n_(a):n_(a + d)], r.uniform(.82, 1.12)), .06, .12)); add(k, g, at, r.uniform(.6, 1)); at += len(g) / SR * .72
    pump = sum(np.sin(TAU * 60 * m * t_(on) + m) / m ** 1.1 for m in (2, 3, 4, 6, 8, 10)); room_ = room(norm(k) + .10 * norm(pump), "small", .5, .1)[:n_(on)]; x = speaker(sat(norm(room_) * 1.7, 1.6), "phone"); hs = lambda d, g: norm(bp(white(d, r), 500, 3200)) * g
    o = np.zeros(n); add(o, hs(.055, .5) * np.linspace(1, .3, n_(.055)), .02); add(o, click2(r, 1700, .02, 420, .003) * .6, .02); add(o, fades(norm(x), .012, .006), .07, .62); add(o, hs(on, .035), .07); add(o, fades(hs(.17, .62), .001, .012), .07 + on); add(o, tick(r, 1300, .003, 420) * .5, .07 + on + .17); o += hs(s, .006); return fades(o, .002, .02)
# ================================================================ minigames
def clk(k, r, s=.6, semi=0.0): return fades(pitch(vary(A("clips87", f"click{k}")[:n_(.16)], r, s), semi), .0005, .05)
@Q("mg_key_soft", n=4, cls="device", dist=10, desc="a rubber key without a tone: clear, enter, or the keypad going back to sleep")
def _(r, i): return dry(mix((lp(modal(strike(.12, r, .25, .5), [240 + 14 * i, 520, 1150], [.014, .010, .006], [1, .7, .4]), 3200), 0, 0), (tick(r, 1500, .002, 420), .012, -8), (lp(tick(r, 1100, .003, 300), 2600), .085 + r.uniform(0, .015), -10)), .10)
@Q("mg_key_wrong", cls="device", dist=26, desc="wrong code: two flat tones, the second lower, and the bolt that stays where it is (.55 s)")
def _(r, i): z = lambda f, d: speaker(sat(np.sin(TAU * f * t_(d)) + .7 * np.sin(TAU * f * 1.059 * t_(d)), 2) * adsr(d, .003, .02, .85, .02), "cam"); return room(mix((z(932, .15), 0, 0), (z(698, .26), .19, 0), (tick(r, 420, .012, 130), .49, -6)), "small", .12, .25)
@Q("mg_key_ok", cls="device", dist=26, src=["breaker|switch on", "doorlock|UnlockDoor"], desc="right code: two rising tones, the magnet lets go of the door")
def _(r, i): z = lambda f, d: speaker(np.sin(TAU * f * t_(d)) * adsr(d, .003, .03, .8, .05) + .2 * np.sin(TAU * 2 * f * t_(d)) * adsr(d, .003, .03, .5, .05), "cam"); return room(mix((z(1046, .11), 0, -3), (z(1568, .24), .13, -3), (lp(A("breaker", "switch on"), 3200), .36, 0), (thump(r, 92, .035, .16, .4), .365, -3), (A("doorlock", "UnlockDoor"), .40, -6)), "small", .16, .35)
@Q("mg_relief", cls="impact", dist=36, src=["red_metal|R27-37-Metal Clanks and Hits", "steam|steam hisses - Marker #2"], desc="the relief valve opens by itself: a bang in the pipe, a jet of steam past the ear, it closes chattering (1.6 s)")
def _(r, i):
    s = 1.5; t = t_(s); p = np.minimum(1, t / .012) * np.interp(t, [0, .5, 1.0, s], [1, .75, .35, 0]) * (1 - .55 * (t > .85) * (np.sin(TAU * (19 + 9 * t) * t) > .1)); return room(mix((norm(hshelf(mm.hiss(r, s, p, 1.0), 5000, -6)), .01, -1), (fit(norm(S("steam", "Marker #2")), n_(s)) * p, .01, -5), (cut("red_metal", "R27-37", 17.60, 18.0, -3, 100, 7000), 0, -5), (thump(r, 74, .05, .25, .5), 0, -2), (rod(r, 410, .1), 0, -7), (tick(r, 1400, .005, 420), 1.36, -8)), "corridor", .20, .9)
@L("mg_hiss", cls="loop", dist=12, src=["steam|steam hisses - Marker #3", "steam|steam hisses - Marker #4", "steam|steam hisses - Marker #5"], desc="steam through a gap one cannot see, at arm's length (6 s). The game makes it louder and higher with the pressure")
def _(r, i):
    s = 6.0; p = .62 + .12 * smooth_rand(s + 1, r, 2); a = make_loop(mm.hiss(r, s + 1, p), s, 1); x = np.concatenate([norm(fades(S("steam", f"Marker #{k}", .15, 1.15), .2, .3)) for k in (3, 4, 5)] * 4); o = np.zeros(n_(s)); q = 0.0
    while q < s: k = int(r.integers(0, len(x) - n_(1.0))); g = x[k:k + n_(1.0)] * np.hanning(n_(1.0)); idx = (int(q * SR) + np.arange(len(g))) % len(o); np.add.at(o, idx, g); q += .25
    return norm(loop_fx(a, lambda z: peq(hshelf(hp(z, 220), 4200, -11), 1900, -2, .8))) + .5 * norm(loop_fx(o, lambda z: hshelf(z, 5000, -6)))
@Q("mg_grab", n=5, cls="stepsoft", dist=10, src=["clips87|click", "red_foley2|R18-05-Put On and Take Off Coat"], desc="fingers close round a small part")
def _(r, i): return dry(mix((clk(("33", "54", "60", "64", "79")[i], r, .5, -3), .012, -3), (rub(r, .14, bell(.14, .3), "coat", 1, 300, 4500), 0, -6), (thump(r, 180, .01, .05, .3), .010, -5)), .08)
@Q("mg_wire_seat", n=4, src=["clips87|click"], desc="copper strands go home under the clamp, the spring shuts, a tiny live tick")
def _(r, i): s = .10; return dry(mix((norm(svf(white(s, r), 3000 + 2200 * bell(s, .6), 1.4, "bp") * bell(s, .6) * (.5 + .5 * (smooth_rand(s, r, 300) > 0))), 0, -10), (clk(("84", "12.", "35", "54")[i], r, .6, -2), .095, 0), (tick(r, 2300, .003, 700), .097, -4), (el.arc(r, .06, np.exp(-t_(.06) / .012), .1), .10, -14), (thump(r, 160, .012, .06, .3), .095, -7)), .10)
@Q("mg_fuse_in", n=3, dist=18, src=["metalint|metal_button_press1"], desc="a ceramic fuse pushed between two spring clips: scrape, then both jaws, one after the other")
def _(r, i): return dry(mix((porc_scrape(r, .15, .4 * bell(.15, .6), .5, .5), 0, -9), (A("metalint", "metal_button_press1"), .14, 0), (tick(r, 2500, .006, 880, .1), .145, -4), (tick(r, 2150, .006, 820, .1), .172 + .008 * i, -7), (porc_hit(r, .5, .7, 1.8, .10), .147, -9), (thump(r, 150, .014, .07, .3), .145, -6)), .14)
@Q("mg_fuse_pull", n=3, dist=16, src=["metalint|metal_button_press2", "red_foley2|R18-05-Put On and Take Off Coat"], desc="and pulled out: the jaws let go one after the other, blackened ceramic")
def _(r, i): return dry(mix((tick(r, 1900, .006, 700, .1), 0, -3), (A("metalint", "metal_button_press2"), .02 + .008 * i, 0), (porc_scrape(r, .14, .35 * np.exp(-t_(.14) / .06), .5, .5), .04, -10), (porc_hit(r, .45, .6, 1.8, .10), .16, -12), (rub(r, .16, bell(.16), "coat", 0, 300, 4000), .08, -14)), .14)
@Q("mg_breaker", n=4, cls="prop", dist=30, src=["breaker|switch off", "breaker|switch on", "clips87|click35"], desc="one breaker of the row is thrown: a stiff spring over its dead point, the sheet-metal door answers")
def _(r, i): return room(mix((vary(A("breaker", "switch on" if i % 2 == 0 else "switch off"), r, 1), 0, 0), (clk("35", r, .6, -4), .004, -5), (thump(r, 104, .022, .11, .4), .003, -4), (mm.sheet(r, 230, 24, .10, .3, .3), .006, -14)), "small", .14, .3)
@Q("mg_trip", n=2, cls="impact", dist=44, src=["bmac_elec|spark", "breaker|switch off", "clips87|click35", "clips87|click64", "clips87|click84"], desc="the main throws itself out: bang, blue flash, twelve relays fall one after the other, the hum of the building goes down")
def _(r, i):
    t = t_(.8); h = sat(np.sin(phase(120 * np.exp(-t / .6))), 3) * np.exp(-t / .22); y = [(A("breaker", "switch off"), 0, 0), (vary(A("breaker", "switch off"), r, 2), .010, -3), (A("bmac_elec", "spark"), .0, -4), (el.arc(r, .12, np.exp(-t_(.12) / .035), .3), .003, -3), (thump(r, 66, .05, .25, .5), 0, 0), (norm(lp(h, 900)), .02, -13)]; at = .13
    for k in range(9): y.append((lp(clk(("35", "84", "64")[k % 3], r, 2, -3), 5000), at, -11 - .8 * k)); at += r.uniform(.022, .06)
    return room(mix(*y), "corridor", .22, 1.2)
@Q("mg_spark", n=4, cls="prop", dist=24, src=["bmac_elec|spark"], desc="live metal touches live metal: one blue snap in front of the face, embers")
def _(r, i): return room(mix((vary(A("bmac_elec", "spark"), r, 2.5), 0, 0), (el.arc(r, .05 + .02 * i, np.exp(-t_(.05 + .02 * i) / .012), .15), .001, -2), (thump(r, 170, .012, .07, .5), 0, -5), (dust(r, .4, 60, (3500, 10000), .0012, lambda t: np.exp(-t / .1)), .03, -15)), "small", .12, .3)
@Q("mg_fuse_blow", n=2, cls="impact", dist=32, src=["bmac_elec|spark", "misc58|Pop_01", "misc58|Pop_02"], desc="the wrong fuse: the wire inside goes in a thirtieth of a second, the ceramic tube cracks, it smells")
def _(r, i): s = .42; return room(squash(mix((A("misc58", f"Pop_0{1 + i}"), 0, 0), (A("bmac_elec", "spark"), .0, -2), (el.arc(r, .10, np.exp(-t_(.10) / .03), .4), .002, -1), (porc_hit(r, .55, .9, 1.6, .15), .004, -5), (thump(r, 118, .025, .13, .5), 0, -2), (norm(cloud(s, r, lambda q: tick(q, q.uniform(2600, 5200), .001, 1500, .01), lambda t: 130 * np.exp(-t / .12), (.1, 1))), .05, -12), (norm(hp(white(s, r), 3500) * np.exp(-t_(s) / .12)), .03, -20)), 2.6), "small", .16, .4)
@L("mg_hum", cls="quietloop", dist=8, desc="an open panel at arm's length: transformer, one lamina that buzzes, a contactor that is not sure (6 s)")
def _(r, i):
    s = 6.0; y = el.mains(s, r, {1: 1, 2: .8, 3: .28, 4: .42, 5: .16, 6: .24, 8: .12, 10: .09, 14: .05}, .08); t = t_(s); g = np.maximum(0, np.sin(TAU * per(120, s) * t)) ** 10; bz = loop_fx(r.standard_normal(n_(s)) * g, lambda q: bp(q, 1300, 4600)); o = np.zeros(n_(s)); [add(o, tick(r, 1300, .003, 420), a, r.uniform(.4, 1)) for a in (1.31, 1.36, 3.9, 4.72, 4.75, 4.80)]; return norm(y) + .10 * norm(bz) * (.7 + .3 * np.sin(TAU * t / s)) + .10 * o
@Q("mg_valve", n=4, dist=20, src=["creaky|creaky_door_hinge", "red_metal|R16-43-Metal Rattling and Dragging"], desc="the hand wheel moves a quarter turn: dry thread, rust, a squeal that is louder than the steam")
def _(r, i):
    s = .42 + .04 * i; e = bell(s, .35, .8); q = trim(mm.creak(r, s, 0, e * .8, body=((760, 7, 2), (1750, 6, 2), (3100, 5, 1.5))), -40); f = (610, 690, 560, 745)[i] * (1 + .22 * e + .03 * smooth_rand(s, r, 20)); w = sum(np.sin(phase(f * k) + k) / k ** .9 for k in range(1, 7)) * e ** 1.4 * (.55 + .45 * (smooth_rand(s, r, 60) > -.2)); return room(mix((q, 0, -3), (norm(sat(lp(w, 5200), 1.6)), 0, -6), (shape(cut("red_metal", "R16-43", 30.0 + .5 * i, 30.6 + .5 * i, 2, 300, 6000), e, 60)[:n_(s)], 0, -3), (rod(r, 350, .05, .2), s - .03, -12)), "corridor", .14, .5)
@Q("mg_howl", cls="device", dist=26, desc="the receiver catches its own loudspeaker: a howl that climbs for half a second until the hand lets the knob go")
def _(r, i): s = .62; t = t_(s); e = np.interp(t, [0, .38, .50, .53, s], [.02, .8, 1, .0, 0]); f = 1180 * (1 + .05 * t / s + .008 * np.sin(TAU * 7 * t)); return room(mix((norm(speaker(sat((np.sin(phase(f)) + .35 * np.sin(phase(2.01 * f)) + .1 * np.sin(phase(3.02 * f))) * e * 1.5, 1.4) + .03 * r.standard_normal(len(t)) * e, "cam")), 0, 0), (tick(r, 900, .005, 260), .53, -10)), "small", .20, .4)
@L("mg_reel", cls="loop", dist=20, desc="the projector runs under one's hands: claw 24 times a second, the splice comes round, the take-up reel is not quite true (5 s)")
def _(r, i):
    import m_tape; s = 5.0; p = make_loop(m_tape.proj(r, s + 1, 24), s, .25); t = t_(s); w = 1 + .16 * np.sin(TAU * .8 * t); o = np.zeros(n_(s))
    for k in range(4): a = .35 + 1.25 * k; add(o, tick(r, 1700, .003, 520), a); add(o, norm(hp(white(.05, r), 1500) * np.exp(-t_(.05) / .012)), a + .004, .35)
    ax = sum(np.sin(TAU * per(24 * m, s) * t + m) / m for m in (1, 2, 3, 4, 5)); return norm(peq(p, 1500, 2, 1)) * w + .16 * o + .12 * norm(ax)
@Q("mg_bite", n=5, dim="2D", dist=0, cls="stepsoft", src=["misc58|Crunch_0", "water40|slime_0"], desc="a bite as one hears it from inside one's own head: crust through the jaw, then two slower chews")
def _(r, i): c = pitch(A("misc58", f"Crunch_0{1 + i}"), -5); b = lp(lshelf(c, 260, 6), 2400); q = fades(b[:n_(.24)], .002, .10); return mix((q, .001, 0), (thump(r, 120, .014, .07, .4), 0, -5), (lp(q, 1300), .24 + r.uniform(0, .03), -8), (lp(q, 900), .46 + r.uniform(0, .04), -12), (fades(wet(r, 2 + i, -5, 1100)[:n_(.2)], .03, .1), .27, -17))
