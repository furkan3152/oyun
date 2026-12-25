"""Ambience beds: seamless stereo loops. Room beds are called amb_<layout style>; the audio director adds amb_tone, amb_air and amb_hum itself,
so a room bed carries only what is special about that room. Nothing in a bed may be mistaken for information (no scrapes, no steps, no voices at night)."""
from mat import *
G = "Ambience"
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 0); k.setdefault("cls", "amb"); k.setdefault("dim", "2D"); k.setdefault("sub", "Ambience"); return loop(name, **k)
def P(name, **k): k.setdefault("dim", "3D"); return L(name, **k)
def LR(fn): return np.stack([fn(), fn()], 1)
def air(r, s, lo, hi, tilt=-3, move=.25):
    """moving air: decorrelated above 200 Hz, common below, slow uneven swell"""
    c = make_loop(coloured(s + 2, r, tilt), s, 1.6); w = LR(lambda: make_loop(coloured(s + 2, r, tilt), s, 1.6)); w = loop_fx(w, lambda q: hp(q, 200, 1)) + stereo(loop_fx(c, lambda q: lp(q, 200, 1))); w = loop_fx(w, lambda q: bp(q, lo, hi, 1)); return norm(w) * (1 - move + 2 * move * smooth_rand(s, r, .35, loop=True))[:, None]
def rec(key, pat, s, a=0, xf=1.5, red=0, tile=False, lo=None, hi=None, semi=0):
    """CC0 field recording -> seamless stereo bed (second channel = other part of the same recording, so it is wide but phase-safe)"""
    x = S(key, pat, a); x = pitch(x, semi) if semi else x; need = n_(s + xf + .05)
    if len(x) < need: b = make_loop(x, len(x) / SR - min(1.2, len(x) / SR * .25), min(1.2, len(x) / SR * .25)); x = np.tile(b, int(np.ceil(2 * need / len(b))) + 1)
    d = min(len(x) - need, int(.37 * len(x))); y = np.stack([make_loop(x[:need], s, xf), make_loop(x[d:d + need], s, xf)], 1)
    if lo: y = loop_fx(y, lambda q: hp(q, lo))
    if hi: y = loop_fx(y, lambda q: lp(q, hi))
    m = y.mean(1, keepdims=True); return norm(.8 * y + .3 * m)
def ev(o, x, at, g, p=0.0):
    """event written with wrap-around, so the loop has no safe / empty zone near its seam"""
    y = pan(x, p) if x.ndim == 1 else x; k = (int(at * SR) + np.arange(len(y))) % len(o); np.add.at(o, k, y * g)
def hum(r, s, amps, base=120): t = t_(s); return sum(a * np.sin(TAU * per(base * k, s) * t + r.uniform(0, 6)) for k, a in amps.items())
def st(x): return stereo(x)
def lev(x, d): return x / (np.sqrt(np.mean(x ** 2)) + 1e-12) * db(d)
def sumlev(*parts):
    """layers given with their RMS level in dB relative to each other"""
    o = 0
    for x, d in parts: o = o + stereo(lev(x, d))
    return o
def pings(r, s, rate, fn, g=(.1, 1), sp="atrium", wet=1.0, dry=.3):
    o = np.zeros((n_(s), 2)); k = r.poisson(rate * s)
    for _ in range(max(1, k)): ev(o, fn(r), r.uniform(0, s), r.uniform(*g), r.uniform(-.9, .9))
    return loop_room(o, sp, wet, dry=dry)
def steel(r): return modal(strike(.3, r, .7, .4), np.array([430, 790, 1310, 2150, 3300]) * r.uniform(.7, 1.3), [.008, .007, .006, .004, .003], [1, .9, .8, .6, .5])
def water(r): import m_stone; return REG["drip"]["fn"](r, 0)
HV = ["house|airconditioner01", "house|industrialblower01"]; RN = ["rainkres|"]
# ---- layers the audio director asks for by name
@L("amb_tone", desc="basic room tone of the closed mall: big air, almost nothing (20 s)")
def _(r, i): s = 20; return sumlev((air(r, s, 40, 420, -5, .12), 0), (air(r, s, 300, 3000, -3, .1), -17))
@L("amb_air", src=HV, desc="ventilation, upper floors (24 s)")
def _(r, i): s = 24; return sumlev((rec("house", "airconditioner01", s, 2, hi=2600, lo=60), 0), (air(r, s, 150, 1800, -4, .3), -4), (hum(r, s, {1: 1, 2: .4}, 58), -22))
@L("amb_air_basement", src=HV + ["house|computerfans01"], desc="basement air: ducts, lower and tighter, pressure (24 s)")
def _(r, i): s = 24; x = loop_fx(rec("house", "industrialblower01", s, 2, lo=35, hi=900, semi=-5), lambda q: peq(peq(q, 92, 6, 3), 187, 4, 4)); return sumlev((x, 0), (air(r, s, 35, 260, -6, .25), -1), (hum(r, s, {1: 1, 2: .5, 3: .3}, 60), -20))
@L("amb_hum", desc="mains hum of a powered zone: 120 Hz stack + tube sizzle (8 s)")
def _(r, i): import m_elec; s = 8; return sumlev((hum(r, s, {1: 1, 2: .5, 3: .3, 4: .25, 5: .12, 6: .12}), 0), (LR(lambda: m_elec.fluo(s, r, (r.uniform(2000, 3000), 5200), .7, .3)), -13))
@L("amb_outside", src=["wind|wind", "rainkres|"], desc="outside the glass doors at night: wind over an empty car park, far highway, chain (30 s)")
def _(r, i):
    s = 30; o = np.zeros((n_(s), 2)); 
    for a in (7.3, 21.9): ev(o, lp(vary(A("rpg80", "chain_02"), r, 1), 2600), a, .5, .5)
    hw = air(r, s, 60, 480, -5, .5); cr = LR(lambda: hum(r, s, {1: 1}, 4350) * (np.maximum(0, np.sin(TAU * per(26, s) * t_(s))) * (smooth_rand(s, r, .5, loop=True) > .45))); cr = loop_fx(cr, lambda q: lp(q, 9000)); return sumlev((air(r, s, 130, 1100, -4, .75), 0), (hw, 1), (cr, -30), (o, -27))
@L("amb_crowd", cls="crowd", src=["crowdshout|crowd", "kids|children"], desc="daytime crowd of the mall as a bed (24 s), no words")
def _(r, i): import m_crowd; s = 24.0; return loop_room(make_loop(m_crowd.walla(r, s, 10), s, 1.8), "atrium", 1.1, dry=.28)
# ---- rooms, by layout style
@L("amb_concourse", src=HV, desc="night concourse / atrium: huge air, skylight steel ticking, one far fan (30 s)")
def _(r, i): s = 30; return sumlev((air(r, s, 50, 700, -5, .35), 0), (rec("house", "industrialblower01", s, 8, lo=90, hi=700, semi=-3), -7), (pings(r, s, .14, steel), -23))
@L("amb_mall_day", cls="crowd", src=["crowdshout|crowd", "kids|children", "water40|loop_water"], desc="opening hours: crowd, fountain, distant shutters of life (24 s)")
def _(r, i): import m_crowd; s = 24.0; w = loop_room(make_loop(m_crowd.walla(r, s, 10), s, 1.8), "atrium", 1.0, dry=.35); return sumlev((w, 0), (rec("water40", "loop_water_02", s, 0, 1, lo=350, hi=5000), -17), (air(r, s, 60, 900, -4, .2), -14))
@L("amb_rain_skylight", src=RN, desc="rain on the atrium skylight, glass drumming far above, gutter (40 s)")
def _(r, i):
    s = 40; x = rec("rainkres", "", s, 3); g = loop_fx(x, lambda q: hshelf(peq(peq(hp(q, 220), 620, 5, .8), 1500, 3, 1), 6000, -6)); d = np.stack([cloud(s, r, lambda q: modal(strike(.03, q, .55, .5), np.array([520, 1130, 1900]) * q.uniform(.7, 1.6), [.006, .004, .003], [1, .7, .4]), 26, (.02, 1), loop=True) for _ in (0, 1)], 1); return sumlev((loop_room(g, "atrium", .5), 0), (loop_room(d, "atrium", .6), -14), (air(r, s, 50, 300, -6, .3), -13))
@L("amb_fashion", src=HV, desc="clothes shop: soft, dead, hangers barely touching (24 s)")
def _(r, i): s = 24; h = pings(r, s, .16, lambda q: modal(strike(.12, q, .6, .2), np.array([2100, 3350, 4700]) * q.uniform(.9, 1.1), [.012, .009, .006], [1, .6, .4]), (.1, .6), "small", .3, .8); return sumlev((loop_fx(air(r, s, 80, 900, -5, .2), lambda q: hshelf(q, 1200, -8)), 0), (h, -30))
@L("amb_toys", src=HV, desc="Toy Kingdom at night: plastic ticks, one wind-up spring relaxing (24 s)")
def _(r, i):
    import m_toys; s = 24; o = np.zeros((n_(s), 2))
    for a in (3.1, 11.8, 19.2): d = 1.6; ev(o, norm(m_toys.gears(r, d, np.interp(t_(d), [0, d], [5, .6]), 1.2)) * seg(d, [(0, .8), (d, .1)]), a, .8, r.uniform(-.8, .8))
    return sumlev((air(r, s, 80, 1200, -4, .2), 0), (loop_room(o, "shop", .5), -27), (pings(r, s, .3, m_toys.ball, (.05, .4), "shop", .5, .6), -32))
@L("amb_electronics", src=["house|computerfans01"], desc="VoltHouse: standby whine, fans, flyback of twenty sets (16 s)")
def _(r, i): s = 16; w = LR(lambda: sum(np.sin(TAU * per(15734 * r.uniform(.9995, 1.0005), s) * t_(s) + k) for k in range(3))); return sumlev((rec("house", "computerfans01", s, 3, hi=3500, lo=90), 0), (hum(r, s, {1: 1, 2: .6, 3: .4, 5: .3, 7: .2}), -9), (w, -30))
@L("amb_arcade", src=["house|computerfans01"], desc="arcade powered down to standby: monitor hum, fans, one stuck chip note (16 s)")
def _(r, i): s = 16; a = REG["arcade_dead_loop"]["fn"](r, 0); return sumlev((rec("house", "computerfans01", s, 9, hi=1800, lo=70, semi=-3), 0), (hum(r, s, {1: 1, 2: .7, 3: .5, 5: .3, 7: .2, 9: .15}), -5), (np.tile(a, 2)[:n_(s)], -20))
@L("amb_cinema", src=HV, desc="cinema lobby: carpet silence, low ventilation (20 s)")
def _(r, i): s = 20; return sumlev((air(r, s, 35, 380, -6, .2), 0), (rec("house", "airconditioner01", s, 6, lo=60, hi=500, semi=-6), -5))
@L("amb_cinema_hall", src=HV + ["house|computerfans01"], desc="auditorium: very dead room, projector fan behind the wall (20 s)")
def _(r, i): s = 20; return sumlev((air(r, s, 30, 260, -6, .15), 0), (rec("house", "computerfans01", s, 1, lo=180, hi=900, semi=-2), -11))
@L("amb_food", src=["fridge|amb_fridge", "house|kitchenstovefan01"], desc="food court at night: fridge row, extractor, one compressor (18.4 s)")
def _(r, i): s = 18.4; return sumlev((rec("fridge", "amb_fridge", s, 0, lo=45, hi=5000), 0), (rec("house", "kitchenstovefan01", s, 2, lo=120, hi=1600, semi=-4), -8), (air(r, s, 60, 600, -5, .3), -4))
@L("amb_coffee", src=["fridge|amb_fridge"], desc="coffee shop: display fridge, boiler ticking as it cools (18 s)")
def _(r, i): s = 18; return sumlev((rec("fridge", "amb_fridge", s, 0, lo=60, hi=3000, semi=3), 0), (air(r, s, 80, 900, -4, .2), -5), (pings(r, s, .4, steel, (.1, .7), "small", .3, .8), -26))
@L("amb_kitchen_fridge", src=["fridge|amb_fridge"], desc="restaurant kitchen: big compressor close, fluorescent, drip in a steel sink (18.4 s)")
def _(r, i): s = 18.4; o = np.zeros((n_(s), 2)); [ev(o, modal(strike(.2, r, .5, .3), [640, 1480, 2550], [.03, .02, .012], [1, .6, .4]), a, .6, .4) for a in (2.2, 8.4, 14.7)]; return sumlev((rec("fridge", "amb_fridge", s, 0, lo=40), 0), (loop_room(o, "small", .4), -24), (hum(r, s, {1: 1, 2: .5, 3: .4, 5: .2}), -12))
@L("amb_playhouse", src=HV, desc="playhouse: foam-dead air, blower of the inflatable castle (20 s)")
def _(r, i): s = 20; return sumlev((rec("house", "industrialblower01", s, 4, lo=70, hi=1200), 0), (air(r, s, 60, 500, -5, .3), -3))
@L("amb_restroom", src=["water40|loop_water"], desc="restroom: tiled ring, cistern refilling, slow drip (20 s)")
def _(r, i): s = 20; o = np.zeros((n_(s), 2)); [ev(o, water(r), a, .8, .3) for a in np.arange(1.4, 19, 3.35) + r.uniform(-.2, .2, 6)]; return sumlev((loop_room(loop_fx(LR(lambda: make_loop(white(s + 1, r), s)), lambda q: bp(q, 1700, 6500, 1)), "tunnel", .5), -8), (loop_room(air(r, s, 90, 700, -4, .2), "tunnel", .5), 0), (o, -20))
@L("amb_security", src=["house|computerfans01"], desc="security office: monitor bank, PC fans, tape deck running (12 s)")
def _(r, i): s = 12; v = np.tile(REG["vhs_run_loop"]["fn"](r, 0), 3)[:n_(s)]; return sumlev((rec("house", "computerfans01", s, 4, hi=4500, lo=100), 0), (hum(r, s, {1: 1, 2: .6, 3: .4, 4: .2, 5: .2}), -9), (v, -14), (np.sin(TAU * per(15734, s) * t_(s)), -33))
@L("amb_service", src=HV + ["water40|loop_water"], desc="service corridor / closed units: duct rumble, pipes, water in the wall (24 s)")
def _(r, i): s = 24; x = loop_fx(rec("house", "industrialblower01", s, 10, lo=40, hi=600, semi=-7), lambda q: peq(q, 140, 6, 4)); w = loop_fx(rec("water40", "loop_water_01", s, 0, .8), lambda q: lp(hp(q, 300), 1300)); return sumlev((loop_room(x, "corridor", .4), 0), (w * smooth_rand(s, r, .3, loop=True)[:, None], -17), (pings(r, s, .2, steel, (.1, .8), "corridor", .8, .3), -24))
@L("amb_storage", src=HV, desc="mannequin depot: concrete cold, drips, polythene breathing (24 s)")
def _(r, i): s = 24; pl = LR(lambda: loop_fx(r.standard_normal(n_(s)) * np.maximum(0, smooth_rand(s, r, .8, -1, 1, loop=True)) ** 1.5 * smooth_rand(s, r, 19, loop=True), lambda q: bp(q, 1800, 7000, 1))); return sumlev((loop_room(air(r, s, 35, 300, -6, .3), "tunnel", .5), 0), (loop_room(pl, "tunnel", .4), -21), (pings(r, s, .22, water, (.2, 1), "tunnel", .9, .3), -21))
@L("amb_archive", desc="tape archive: paper-dead, dehumidifier behind shelves (20 s)", src=["house|computerfans01"])
def _(r, i): s = 20; return sumlev((rec("house", "computerfans01", s, 0, lo=70, hi=700, semi=-6), 0), (air(r, s, 40, 300, -6, .15), -2), (hum(r, s, {1: 1, 2: .3}, 60), -14))
@L("amb_studio", src=HV, desc="the 1996 studio set: lamp housings ticking hot, camera pedestal hum, held-breath silence (20 s)")
def _(r, i): s = 20; return sumlev((air(r, s, 40, 320, -6, .15), 0), (hum(r, s, {1: 1, 2: .5, 3: .5, 5: .25}), -11), (pings(r, s, .5, steel, (.05, .6), "shop", .4, .6), -25))
@L("amb_chapel", src=["wind|wind"], desc="chapel: stone air, candles, wind in a flue that almost sings (32 s)")
def _(r, i):
    import m_stone; s = 32; w = np.zeros((n_(s), 2))
    for f in (196, 293.7, 440): w += loop_fx(LR(lambda: make_loop(white(s + 1, r), s)), lambda q: np.stack([sg.lfilter(*sg.iirpeak(f, 55, fs=SR), q[:, c]) for c in (0, 1)], 1)) * (smooth_rand(s, r, .22, loop=True) ** 2)[:, None] * (220 / f)
    c = LR(lambda: make_loop(m_stone.flame(r, s + 1, False), s, .8)); return sumlev((loop_room(air(r, s, 35, 420, -5, .35), "chapel", .6), 0), (loop_room(w, "chapel", .7), -12), (c, -15))
@L("amb_generator", src=["house|industrialblower01", "water40|loop_water"], desc="generator room with the generator off: fuel tank ticks, pipe hiss, louvre wind (20 s)")
def _(r, i): s = 20; h = LR(lambda: make_loop(bp(white(s + 1, r), 2600, 7000, 1), s)) * (.6 + .4 * smooth_rand(s, r, .5, loop=True))[:, None]; return sumlev((loop_room(rec("house", "industrialblower01", s, 6, lo=35, hi=420, semi=-8), "tunnel", .4), 0), (h, -24), (pings(r, s, .35, steel, (.1, 1), "tunnel", .7, .5), -21))
@L("amb_electric_room", desc="switch room, powered: transformer stack, busbar sizzle (12 s)")
def _(r, i): s = 12; a = np.tile(REG["elec_hum_loop"]["fn"](r, 0), 2); z = LR(lambda: loop_fx(r.standard_normal(n_(s)) * np.abs(np.sin(np.pi * 120 * t_(s))) ** 6, lambda q: hp(q, 3500))); return sumlev((a, 0), (z, -19), (air(r, s, 60, 700, -5, .2), -9))
@L("amb_loading", src=["wind|wind"], desc="loading bay: wind under the roller door, steel cooling (28 s)")
def _(r, i): s = 28; g = air(r, s, 160, 900, -4, .8); return sumlev((loop_room(air(r, s, 40, 400, -5, .4), "tunnel", .4), 0), (loop_fx(g, lambda q: peq(q, 330, 9, 5)), -4), (pings(r, s, .16, lambda q: norm(modal(strike(.5, q, .3, .4), np.array([140, 233, 390, 610]) * q.uniform(.9, 1.1), [.06, .05, .03, .02], [1, .8, .6, .4])), (.2, 1), "tunnel", .8, .4), -18))
@L("amb_stairs", desc="concrete stairwell: narrow column of air, long ring (20 s)")
def _(r, i): s = 20; return sumlev((loop_room(air(r, s, 60, 500, -5, .3), "corridor", 1.0, dry=.3), 0), (loop_room(air(r, s, 500, 2500, -3, .5), "corridor", 1, dry=.1), -17))
@L("amb_hospital", src=["house|airconditioner01"], desc="hospital room at night: filtered air, infusion pump, one soft monitor blip every 2 s (16 s)")
def _(r, i):
    s = 16; o = np.zeros((n_(s), 2))
    for k in range(8): ev(o, fades(tone(.09, 880), .008, .03), k * 2 + .3, .5, .35)
    pu = LR(lambda: loop_fx(r.standard_normal(n_(s)) * np.maximum(0, np.sin(TAU * per(.5, s) * t_(s))) ** 8, lambda q: bp(q, 300, 1300))); return sumlev((rec("house", "airconditioner01", s, 12, lo=120, hi=3500, semi=2), 0), (loop_room(o, "small", .5), -21), (pu, -17), (hum(r, s, {1: 1, 2: .4}), -16))
def clock(r, s, period=1.0):
    o = np.zeros((n_(s), 2)); a = trim(S("clock2", "tick"), -30)[:n_(.12)]; b = pitch(a, -1.6)
    for k in range(int(s / period)): ev(o, norm(fades(a if k % 2 == 0 else b, .001, .03)), k * period + .1 + r.normal(0, .002), 1, -.35)
    return loop_room(o, "small", .35)
def cutlery(r, s, n):
    import mat; o = np.zeros((n_(s), 2)); b = mat.chinks()
    for a in np.sort(r.uniform(0, s, n)):
        for q in range(int(r.integers(1, 4))): ev(o, lp(b[int(r.integers(len(b)))], 7000), a + q * r.uniform(.07, .2), r.uniform(.15, .7), r.uniform(-.5, .5))
    return loop_room(o, "small", .3)
CK = ["clock2|tick", "house|forkonplate01", "house|clangingglass02", "boil|cooking_with_cover", "fridge|amb_fridge"]
@L("amb_home_kitchen", src=CK, desc="home: wall clock, pot simmering with its lid on, warm fridge, a plate now and then (24 s)")
def _(r, i): s = 24; return sumlev((rec("boil", "cooking_with_cover", s, 1, 1.2, lo=150, hi=6000), 0), (rec("fridge", "amb_fridge", s, 0, lo=50, hi=900, semi=-1), -4), (clock(r, s), -11), (cutlery(r, s, 4), -17))
@L("amb_bedroom", src=["house|computerfans01", "clock2|tick"], desc="Danny's room: PC fan, warm house behind the door (20 s)")
def _(r, i): s = 20; return sumlev((rec("house", "computerfans01", s, 5, lo=110, hi=2400), 0), (air(r, s, 45, 260, -6, .15), 1), (loop_fx(clock(r, s), lambda q: lp(q, 1200)), -26))
@P("amb_kitchen_far", cls="loop", dist=14, src=CK, desc="kitchen heard through a closed door: cutlery, tap, pot, no words (24 s, 3D mono)")
def _(r, i): s = 24; x = sumlev((rec("boil", "cooking_with_cover", s, 1, 1.2, lo=100), -5), (cutlery(r, s, 13), 0), (rec("house", "kitchensink01", s, 1, lo=200) * (np.convolve(np.r_[smooth_rand(s, r, .25, loop=True) > .72], np.ones(n_(.15)) / n_(.15), "same"))[:, None], -5)); return loop_fx(mono(x), lambda q: lp(peq(q, 260, 4, 1), 1500, 1))
@P("amb_pc_fan", cls="quietloop", dist=6, src=["house|computerfans01"], desc="desktop PC under the desk (10 s, 3D mono)")
def _(r, i): s = 10; return mono(sumlev((rec("house", "computerfans01", s, 3, lo=120, hi=5000, semi=2), 0), (hum(r, s, {1: 1, 2: .4}), -16), (tone(s, per(2350, s)), -34)))
@L("amb_house_night", src=["fridge|amb_fridge", "clock2|tick"], desc="ending 4 / false morning: ordinary house noises at night (24 s)")
def _(r, i): s = 24; return sumlev((air(r, s, 45, 350, -6, .2), 0), (loop_fx(rec("fridge", "amb_fridge", s, 0, lo=50, hi=500), lambda q: lp(q, 400)), -5), (loop_fx(clock(r, s), lambda q: lp(q, 2500)), -17), (pings(r, s, .1, lambda q: norm(modal(strike(.2, q, .25, .4), [180, 310, 520], [.03, .02, .014], [1, .7, .4])), (.3, 1), "shop", .5, .5), -20))
@L("amb_wardrobe", desc="inside a closet / locker / hide spot: your own small box of air, cloth close to the ears (16 s)")
def _(r, i): s = 16; return sumlev((loop_fx(air(r, s, 60, 500, -5, .3), lambda q: peq(q, 210, 7, 2)), 0), (LR(lambda: loop_fx(r.standard_normal(n_(s)) * smooth_rand(s, r, 1.2, loop=True) ** 3, lambda q: bp(q, 700, 3500, 1))), -20))
