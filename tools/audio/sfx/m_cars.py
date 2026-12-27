"""Cars, chains, the street in front of the mall. Three cars: Danny's little one, Mom's tired sedan, Gary's pickup. The endings play several of these slower or
faster than recorded (kit in Story/Chapters/Endings*); where that is so the clip is made the other way round, P() says for which speed."""
from near import *
import m_mech as mm
G = "Cars, chain, street"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 22); k.setdefault("cls", "prop"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 22); k.setdefault("cls", "machine"); return loop(name, **k)
def out(x, wet=.10, tail=.35): return room(x, "shop", wet, tail)          # a parking lot in the snow gives very little back
def band(x, *b):
    for q in b: x = peq(x, *q)
    return x
def latch(k): return cut("gold13", "Car Crank", (50.0, 56.83)[k % 2], (50.52, 57.42)[k % 2], 0, 90, quiet=(48.4, 49.6), red=16)
def slam(k, semi=0.0): return cut("gold13", "Car Crank", (53.14, 58.75)[k % 2], (54.1, 59.7)[k % 2], semi, 40, quiet=(51.6, 52.1), red=12, on=True)
# ---------------------------------------------------------------- doors
@K("car_door_open", n=2, src=["creaky|creaky_door_hinge", "dc_vehicles|Car Door, Open", "gold13|G13.1-06-Car Crank, Idle, Car Doors", "kenney_rpg|creak3", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="Mom's sedan: handle, latch, the hinge that has needed oil since 2009. Stays open (.9 s)")
def _(r, i):
    h = trim(mm.creak(r, .5, 0, bell(.5, .45) * .7, body=((900, 5, 2), (2100, 4, 2))), -40); return out(mix((cut("dc_vehicles", "Car Door, Open", .0, .3, -1), .02, 0), (latch(i), .0, -4), (hp(h, 300), .20, -13), (rub(r, .5, bell(.5, .5), "heavy", -2, 90, 900), .15, -17), (thump(r, 88, .03, .14), .72, -13)))
@K("car_door", src=["dc_vehicles|Car Door, Close", "dc_vehicles|Truck, Open, Close", "gold13|G13.1-06-Car Crank, Idle, Car Doors"], desc="a car door shuts: seal, sheet metal, latch. One file for every car (played at 1 to 1.12)")
def _(r, i): return out(mix((cut("dc_vehicles", "Car Door, Close", 0, .42, .5, 70), 0, -3), (slam(0), .0, -1), (thump(r, 72, .035, .2, .5), .004, -11), (lp(cut("dc_vehicles", "Truck, Open", 1.93, 2.3, 1, on=True), 2500), .003, -7)), .14, .5)
@K("car_boot", src=["dc_vehicles|Car Door, Open", "gold13|G13.1-06-Car Crank, Idle, Car Doors", "springs|door spring - Region #2"], desc="the trunk pops and swings up on tired torsion bars, bumps at the top; then snow slides off it (made for speed .8: 1.05 s there)")
def _(r, i):
    s = .62; e = np.interp(t_(s), [0, .08, .4, s], [0, .6, 1, 0]); sp = cut("springs", "Region #2", 0, .7, -5, 120); sq = trim(mm.creak(r, s, 0, e * .8, body=((620, 6, 2), (1500, 5, 2))), -40)
    x = mix((latch(1), 0, 0), (cut("dc_vehicles", "Car Door, Open", .0, .3, 2), .01, -2), (fit(sp, n_(.6)), .10, -12), (sq, .12, -11), (norm(lp(brown(s, r), 260)) * e, .12, -14), (thump(r, 78, .04, .22, .4), .72, -3), (mm.sheet(r, 170, 40, .18, .35, .35), .72, -8), (norm(bp(white(.4, r), 700, 5200, 1)) * bell(.4, .25), .80, -20)); return P(out(x), .8)
@K("truck_door", n=2, src=["dc_vehicles|Truck, Open, Close", "red_cars1|R03-15-Old Auto Door Open and Close"], desc="Gary's pickup: a bigger, looser door, the glass rattles in it (made for speed .82)")
def _(r, i): return P(out(mix((cut("dc_vehicles", "Truck, Open", 1.93, 2.45, 0, 45, on=True), 0, 0), (cut("red_cars1", "R03-15", 3.42, 4.2, 0, 60, quiet=(2.7, 2.85), on=True), .004, -4), (thump(r, 56, .06, .3, .4), .003, -4), (mm.pane(r, .4, [(0, .5), (.05, .25)], 140), .03, -13), (tick(r, 1500, .004, 420), .07 + .03 * i, -13)), .16, .5), .82)
# ---------------------------------------------------------------- the jack
def rod(r, f=505, ring=.09, sec=.5):
    """solid steel bar, held in two hands: short ring"""
    a, d, g = bar_modes(f, 6, ring, r); return norm(modal(strike(sec, r, .82, .4), a, np.maximum(d, .012), g))
@K("jack_out", src=["dc_metal|Wrench, Drop, On Concrete", "red_foley2|R18-14-Heavy Clothing Movement in Room", "red_metal|R16-43-Metal Rattling and Dragging", "red_metal|R27-37-Metal Clanks and Hits"], desc="the car jack is pulled out from under the spare wheel: scrape, clank, two pounds of steel in the hand (made for speed 1.2)")
def _(r, i):
    a = cut("red_metal", "R27-37", 1.35, 1.95, -3, 150, 7000, o=.1); b = cut("dc_metal", "Wrench, Drop, On Concrete", .0, .3, -5, 120, 8000, o=.08); s = .22; g = shape(cut("red_metal", "R16-43", 1.0, 1.4, -1, 200, 5500), bell(s, .5), 40); return P(out(mix((g, 0, -6), (norm(a[:n_(.3)]), .16, -3), (b, .30, -2), (rod(r, 430, .07), .31, -5), (thump(r, 110, .03, .12), .30, -5), (rub(r, .3, bell(.3), "heavy", -1, 200, 3000), .1, -14)), .08), 1.2)
def blow(r, i, hard):
    """the jack swung with both hands against the steel bar of the glass doors: bar, frame, both leaves shake"""
    m = cut("red_metal", "R27-37", (17.60, 20.34, 25.92)[i], (18.0, 20.75, 26.4)[i], -4, 110, 9000, o=.15); return mix((rod(r, 460 + 25 * i, .11), 0, -1), (m, .001, -2), (mm.sheet(r, 150, 60, .35, .6, .9, 9), .002, -2), (thump(r, 72, .05, .3, .5), 0, 5), (mm.pane(r, 1.0, [(0, 1), (.09, .6), (.21, .35)], 84), .006, -4 + hard), (cut("dc_metal", "Clank, Thin", .01, .5, -5), .0, -5))
for _i in (0, 1, 2):
    def _mk(k):
        SP = (.83, .88, .90)[k]
        def f(r, i):
            y = [(blow(r, k, k), 0, 0)]
            if k == 1: y += [(tick(r, 1700, .004, 520), .24, -12), (tick(r, 2300, .003, 610), .31, -16)]
            if k == 2:
                b = cut("dc_metal", "Bolt, Drop", 2.51, 3.4, -4, 200); w = cut("dc_metal", "Wrench, Drop, On Concrete", 3.10, 3.4, -6, 150); y += [(cut("wood35", "crack04", 0, .5, -9, 200, 4200), .012, -5), (rod(r, 890, .13), .05, -8), (w, .46, -4), (rod(r, 760, .10), .46, -6), (w[: n_(.2)], .63, -11), (b, .52, -13)]      # screws tear out, the handle lands on the step
            return P(room(mix(*[(q, a + .0015, g) for q, a, g in y]), "shop", .22, .9), SP)
        K(f"jack_blow_{k + 1}", cls="impact", dist=46, src=["red_metal|R27-37", "dc_metal|Clank, Thin"] + (["dc_metal|Bolt, Drop", "wood35|crack04"] if k == 2 else []), desc=f"Mom, blow {k + 1} of 3, with the jack at the bar of the locked glass doors" + ("" if k < 2 else ": it tears off and falls") + f" (made for speed {SP})")(f)
    _mk(_i)
@K("handle_ground", n=2, dist=26, src=["dc_metal|Wrench, Drop, On Concrete"], desc="a steel handle falls on asphalt, bounces twice and lies still (.8 s)")
def _(r, i): return out(mix((cut("dc_metal", "Wrench, Drop, On Concrete", (0.0, 7.35)[i], (.62, 7.98)[i], -6, 130, 9000, quiet=(4.4, 5.2)), 0, 0), (rod(r, 560, .12), 0, -4), (rod(r, 565, .10), .19, -10), (rod(r, 552, .08), .31, -16), (thump(r, 120, .025, .1), 0, -6)), .12, .5)
# ---------------------------------------------------------------- driving
@K("tires_stop", dist=46, src=["dc_vehicles|VEHSkid-CU_Car Approach, Tires Screech To Stop", "gold39|G39-10-Metal Spring Stretching", "sse_veh|Car drives in and stops; brakes squeak"], desc="Mom arrives much too fast: the last .7 s on locked wheels, then the car rocks back on its springs")
def _(r, i):
    s = .82; e = np.interp(t_(s), [0, .03, .5, .74, s], [.55, .9, 1, .8, 0]); q = cut("dc_vehicles", "Screech", 1.75, 1.75 + s * 1.2, -2.5, 160, o=.03); b = cut("sse_veh", "squeak", 9.45, 10.3, -1, 300, 6000); return out(mix((fit(q, n_(s)) * e, 0, 0), (fit(b, n_(s)) * e, .0, -8), (norm(lp(brown(s, r), 220)) * e, 0, -8), (thump(r, 47, .07, .35, .3), s - .03, -4), (cut("gold39", "Spring", 2.0, 2.5, -9, 80, 2200), s, -16), (norm(bp(white(.35, r), 600, 6000, 1)) * bell(.35, .15), s - .1, -20)), .12, .6)
def steady(key, pat, a, s, xf=1.2, semi=0.0, red=0, quiet=None):
    b = a + (s + xf + .1) * 2 ** (semi / 12); x = S(key, pat, a, b); x = pitch(x, semi) if semi else x; return make_loop(x, s, xf)
@L("small_car_idle", dist=26, src=["gold13|G13.1-06-Car Crank, Idle, Car Doors"], desc="a small four-cylinder idling in the cold, a little uneven; the game speeds it up when somebody drives (7 s)")
def _(r, i):
    s = 7.0; x = steady("gold13", "Car Crank", 4.6, s, 1.5, 3); x = loop_fx(x, lambda q: hp(band(q, (110, -2, 1), (240, 3, 1.2), (900, -2, .8)), 48)); f = 25.0; t = t_(s); p = per(f, s); k = sum(np.sin(TAU * p * m * t + m) / m for m in (1, 2, 3)) * (1 + .1 * np.sin(TAU * per(6.25, s) * t)); return norm(x) + .10 * norm(k)
@L("truck_idle", dist=36, src=["red_trucks|R19-48-Old Large Truck Start Idle Out"], desc="Gary's pickup, V8, one plug not quite there (made for speed .62 to .74; 8.5 s)")
def _(r, i):
    s = 8.5; a = steady("red_trucks", "R19-48", 9.0, s, 1.5, 6.5); t = t_(s); p = per(27.5, s); miss = 1 - .35 * np.maximum(0, np.sin(TAU * per(3.44, s) * t)) ** 8; k = sum(np.sin(TAU * p * m * t + 1.3 * m) / m ** .8 for m in (1, 2, 3, 4)) * miss; return norm(loop_fx(a, lambda q: hp(band(q, (75, 4, 1), (180, 3, 1.2)), 36)) * miss) + .30 * norm(k)
@L("wipers_loop", dist=10, src=["dc_objects|Window, Mirror, Wiping Squeaks", "dc_vehicles|Windshield Wipers, Interior"], desc="wipers on a dry windscreen: motor, rubber that judders one way and squeaks the other (4 sweeps). Nobody has turned them off")
def _(r, i):
    # the recording: one stroke every .75 s. Two double strokes are laid on an exact grid so that the loop is clean
    x = denoise(S("dc_vehicles", "Wipers, Int"), None, 9); x = lshelf(hp(x, 95), 220, -7); e = follow(hp(x, 90), 30); T = 1.50; s = 4 * T; o = np.zeros(n_(s)); ks = [int(np.argmax(e[n_(a):n_(a + .75)])) + n_(a) for a in (3.55, 4.3, 5.05, 5.8, 6.55, 7.3, 8.2, 8.95)]
    def w(y, at, g): idx = (int(at * SR) + np.arange(len(y))) % len(o); np.add.at(o, idx, y * g)
    m = norm(np.concatenate([x[k - n_(.02):k + n_(.3)] for k in ks])); q = 0
    for k, c in enumerate(ks): h = norm(fades(x[max(0, c - n_(.34)): c + n_(.40)], .12, .14)); w(h, k * T / 2 + .06, .8 + .2 * (k % 2))
    for k in range(8):
        d = .44; v = bell(d, .55); y = shape(cut("dc_objects", "Mirror, Wiping", *((15.7, 16.4) if k % 2 else (17.75, 18.45)), -2 if k % 2 else -7, 350, 5200), v, 50)[:n_(d)]; jd = 1 if k % 2 else (.3 + .7 * np.maximum(0, np.sin(TAU * 21 * t_(d))) ** 2); w(y * jd, k * T / 2 + .20 + r.uniform(0, .015), .42 if k % 2 else .32)
    t = t_(s); mo = sum(np.sin(TAU * per(f, s) * t + f) * g for f, g in ((58, 1), (116, .7), (232, .35), (464, .22), (928, .08))) * (1 + .25 * np.sin(TAU * t / (T / 2))); return norm(o) + .07 * norm(mo)
@K("car_leaves", dist=60, src=["gold13|G13.1-29-Car Door Shuts and Drive Away"], desc="outside: a car starts to roll and is gone, 5 s. Nobody else is coming back")
def _(r, i):
    s = 5.4; x = cut("gold13", "Drive", 14.6, 14.6 + s + .3, 1.5, 45, quiet=(24.0, 28.0), red=12); x = fit(x, n_(s)); t = t_(s); e = np.interp(t, [0, .5, 2.2, 4.2, s], [0, .75, 1, .35, 0]); far = np.interp(t, [0, 2.0, s], [2600, 3600, 420]); return room(svf(x, far, .7) * e, "shop", .22, .8)
@K("horn_short", n=2, dist=60, src=["dc_vehicles|Toyota Highlander, Honking, Various, Outdoors"], desc="a car horn outside, short, impatient: somebody wants to go home")
def _(r, i): a = (5.0, 8.70)[i]; x = cut("dc_vehicles", "Outdoors", a - .01, a + (.42, .56)[i], -2.2, 180, 5200, quiet=(4.62, 4.9), i=.004, o=.06); return room(x, "shop", .30, .9)
@K("car_springs", dist=16, src=["dc_objects|Chair, Couch, Sit Down", "gold39|G39-10-Metal Spring Stretching", "red_foley2|R21-40a-Bed or Chair Movement"], desc="somebody very heavy and very soft gets into a parked car: the seat, the springs, and the car stays low (1.6 s)")
def _(r, i):
    s = 1.0; e = np.interp(t_(s), [0, .15, .5, s], [0, 1, .5, 0]); sp = shape(cut("gold39", "Spring", 3.0, 4.6, -7, 110, 3200), e, 120); sq = trim(mm.creak(r, .7, 0, bell(.7, .4) * .6, body=((420, 6, 2), (980, 5, 2))), -40); return room(mix((norm(fur(r, .8, bell(.8, .3), .6, 1.4)), 0, -8), (cut("dc_objects", "Couch, Sit", .15, .8, -4, 40, 1600), .22, 0), (thump(r, 50, .07, .4, .4), .24, -7), (sp, .26, -7), (sq, .34, -7), (cut("red_foley2", "R21-40a", 4.1, 4.9, -3, 120, 2600), .75, -14), (thump(r, 52, .05, .25), 1.02, -13)), "small", .10, .2)
@K("seat_belt", dist=10, src=["dc_vehicles|Seatbelt, Click, Release, Zuzzes", "red_foley2|R18-05-Put On and Take Off Coat"], desc="the belt is pulled out all the way, the tongue finds the buckle, click (1.5 s). He has seen people do this")
def _(r, i):
    a = cut("dc_vehicles", "Seatbelt", .55, 2.25, 0, 160, quiet=(5.2, 7.2), red=12); b = cut("dc_vehicles", "Seatbelt", 3.70, 4.22, 0, 90, quiet=(5.2, 7.2), red=12); a = pvoc(a, .62); return room(mix((norm(a), 0, -9), (b, 1.05, 0), (tick(r, 1700, .005, 360), 1.15, -8), (rub(r, .5, bell(.5), "coat", -1, 200, 3000), .75, -17)), "small", .10, .2)
# ---------------------------------------------------------------- feet and hands outside
def wetstep(r, i, semi=0.0):
    a = cut("water40", f"splash_{(3, 5, 8, 11, 13, 14)[i % 6]:02d}", 0, .28, 2 + semi, 700, 7500, o=.12); s = .16; m = norm(svf(r.standard_normal(n_(s)), np.linspace(3400, 1700, n_(s)), .8, "bp") * np.interp(t_(s), [0, .01, .06, s], [0, 1, .5, 0])); return a, m
@K("boot_wet_asphalt", n=6, cls="step", src=["foot_gbox|0", "water40|splash_"], desc="Gary's work boots on wet asphalt: heel, sole, a film of melt water (made for speed .86)")
def _(r, i):
    a, m = wetstep(r, i); h = cut("foot_gbox", f"{1 + i:02d}-footstep", 0, .4, -2, 60, 6000); return P(mix((h, 0, -2), (thump(r, 84 + 4 * i, .028, .14, .4), 0, -1), (tick(r, 900, .004, 240), .004, -10), (m, .01, -11), (thump(r, 118, .018, .1), .085 + r.uniform(0, .015), -8), (m, .085, -13), (a, .10, -17)), .86)
@K("slippers_asphalt", n=6, cls="step", src=["dc_cloth|Glove Slap", "foot_haeldb|step_cloth", "water40|splash_"], desc="Mom runs across the wet lot in house slippers: slap, and the heel comes after it (made for speed 1.12)")
def _(r, i):
    a, m = wetstep(r, i + 2, 2); sl = pitch(cut("dc_cloth", "Glove Slap", 0, .2), -6 + .8 * (i % 3)); return P(mix((lp(sl, 4200), 0, 0), (cut("foot_haeldb", f"step_cloth{1 + i % 4}", 0, .3, 1 - i % 2, 90, 5000), 0, -2), (thump(r, 108 + 5 * i, .018, .1, .3), 0, -3), (m, .004, -12), (lp(pitch(sl, 5), 3800), .070 + r.uniform(0, .012), -9), (a, .02, -19)), 1.12)
@K("sit_curb", dist=12, cls="foley", src=["red_foley1|R17-26-Canvas Bag", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="Zoe sits down on the kerb: jacket, jeans, a breath of grit (.7 s)")
def _(r, i): return mix((rub(r, .5, bell(.5, .5), "heavy", 1, 200, 5200), 0, -4), (thump(r, 104, .03, .16, .3), .36, 0), (rub(r, .3, bell(.3, .2), "canvas", 0, 200, 3800), .37, -5), (dust(r, .3, 60, (1500, 5200), .002, lambda t: np.exp(-t / .09)), .37, -14))
@K("whistle_zipper", n=6, cls="foley", dist=10, src=["sse_chains|Rattling chains or spurs; high metal clinks"], desc="Gary's brass whistle knocks against his zipper with every step; the pea rolls (made for speed 1.25, played at .14)")
def _(r, i):
    a = take("sse_chains", "Rattling", (5.14, 11.49, 17.02, 22.78, 30.75, 35.20), i, .16, semi=-1.5, lo=900); w = norm(modal(strike(.2, r, .8, .2), np.array([2890, 4120, 6350, 8800]) * r.uniform(.985, 1.015), [.022, .016, .010, .007], [1, .7, .5, .3])); return P(mix((w, 0, 0), (a, .004, -7), (w * .5, .055 + r.uniform(0, .03), -7), (cloud(.11, r, lambda q: tick(q, q.uniform(2300, 3300), .0015, 1200, .015), 60, (.2, 1)), .02, -13)), 1.25)
# ---------------------------------------------------------------- chain
def links(a, d, semi=0.0, lo=170, hi=11000, o=.06): return cut("dc_chains", "Pick Up", a, a + d, semi, lo, hi, quiet=(8.0, 8.8), red=12, o=o)
@K("chain_run", cls="impact", dist=40, src=["dc_chains|Chains, Pick Up, Drop", "red_metal|R16-33-Chains Dragging"], desc="the cut chain runs out through the door handles, faster and faster (made for speed .62: .6 s there)")
def _(r, i):
    s = .38; t = t_(s); e = np.interp(t, [0, .03, .28, s - .03, s], [0, .6, 1, .9, .0]); a = shape(np.concatenate([links(1.29, .85, 2.5), links(11.6, .9, 3)]), e, 50)[:n_(s)]; y = [(a, 0, 0), (shape(cut("red_metal", "R16-33", 7.3, 8.3, 4, 120, 6500), e, 60)[:n_(s)], 0, -4)]; at = .02
    while at < s - .03: y.append((rod(r, r.uniform(980, 1500), .02, .08), at, -11 - r.uniform(0, 5))); at += r.uniform(.028, .05) * (1.7 - at / s)
    return P(room(mix(*y), "shop", .16, .4), 1.0)
@K("chain_ground", cls="impact", dist=46, src=["dc_chains|Chains, Pick Up, Drop", "red_metal|R16-33-Chains Dragging"], desc="and falls in a heap on the asphalt (made for speed .7)")
def _(r, i): return room(mix((links(24.21, .62, 1.5, 120), 0, 0), (cut("red_metal", "R16-33", 16.15, 16.9, 3, 110, 6000), .01, -3), (thump(r, 118, .03, .16, .4), .01, -2), (links(3.99, .5, 3), .07, -6), (thump(r, 140, .02, .1, .3), .09, -7), (links(28.45, .3, 4), .30, -14)), "shop", .15, .5)
@K("chain_link", dist=20, src=["dc_chains|Chains, Pick Up, Drop", "dc_chains|Chains, Rustling, On Wood"], desc="one hand's length of chain is drawn through the door handles and laid over (.7 s, called seven times)")
def _(r, i):
    s = .62; e = np.interp(t_(s), [0, .06, .24, .4, .47, .54, s], [0, .7, 1, .35, .8, .35, 0]); a = shape(links(19.21, .8, -4), e, 45)[:n_(s)]; return room(mix((a, 0, 0), (shape(cut("dc_chains", "On Wood", 1.0, 1.7, -7, 200, 6500), e, 60)[:n_(s)], 0, -6), (rod(r, 640, .03, .15), .23, -9), (rod(r, 590, .035, .15), .46, -5), (thump(r, 160, .015, .08), .46, -9)), "corridor", .10, .5)
@K("padlock_shut", dist=18, src=["dc_chains|Chains, Pick Up, Drop", "dc_mech|Combination Lock, Locking", "sse_mech|Lock opens; could be door; gun or other small"], desc="the shackle is pressed home. One click, and that was the way out")
def _(r, i): return room(mix((cut("dc_mech", "Combination Lock, Locking", .02, .3, -4), .07, 0), (cut("sse_mech", "Lock opens", 2.92, 3.1, -2, 200), .07, -4), (rod(r, 1130, .035, .2), .078, -7), (tick(r, 1300, .005, 380), .072, -4), (links(9.95, .25, -4), .13, -16), (tick(r, 2600, .002, 900), 0, -15)), "corridor", .12, .5)
@K("chain_drag", dist=26, src=["dc_chains|Chains, Pick Up, Drop", "red_metal|R16-33-Chains Dragging"], desc="the chain is pulled out of the handles from outside and let down (1.3 s, then the key)")
def _(r, i):
    a = cut("red_metal", "R16-33", 7.05, 8.42, -1, 110, 7500, quiet=(9.5, 11.5), red=10, o=.2); return room(mix((a, 0, 0), (links(16.0, .8, -4), .25, -9), (thump(r, 110, .03, .15, .3), 1.12, -5), (links(5.92, .5, -3), 1.10, -5)), "corridor", .10, .5)
@K("bolt_cutter", cls="impact", dist=34, src=["dc_tools|Pruners, Cut, No Branch, Crab Claws", "dc_tools|Wire Cutter, Cutting", "red_metal|R16-30-Large Metal Squeak"], desc="long-handled cutter through a chain link: the jaws bite, the steel holds, the steel gives (made for speed .6)")
def _(r, i): a = cut("dc_tools", "Wire Cutter", 13.65, 13.95, 0, 140); b = take("dc_tools", "Pruners", (9.56,), 0, .3, semi=-1); return room(mix((shape(cut("red_metal", "R16-30", 3.0, 3.16, 2, 300, 5000), bell(.12, .7), 20), 0, -13), (a, .10, 0), (b, .115, -3), (rod(r, 940, .06, .3), .115, -4), (thump(r, 150, .02, .1, .4), .115, -2), (rod(r, 1480, .05, .3), .17, -10)), "shop", .14, .35)
