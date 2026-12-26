"""Electricity: hum, fluorescents, arcs, breakers, fuses, wires, generator."""
from mat import *
G = "Electricity & generator"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 18); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 12); k.setdefault("cls", "machine"); return loop(name, **k)
def mains(sec, r, amps, wob=.0, base=120.0):
    """harmonics of 120 Hz (US mains, magnetostriction) - exactly periodic in the loop"""
    t = t_(sec); y = np.zeros(len(t)); w = 1 + wob * (np.sin(TAU * per(.37, sec) * t) + .5 * np.sin(TAU * per(1.13, sec) * t + 1))
    for k, a in amps.items(): y += a * np.sin(TAU * per(base * k, sec) * t + r.uniform(0, 6)) * (w if k % 2 else 1)
    return y
def fluo(sec, r, res=(2600, 5100), bite=.8, base_amp=1.0):
    """ballast + tube: every half cycle the arc restrikes -> a 120 Hz train of tiny clicks ringing the fixture's sheet metal"""
    n = n_(sec); p = np.zeros(n); k = int(round(sec * 120)); 
    for j in range(k): i = int(j * n / k); p[i] += 1 + .25 * r.normal() * (1 if j % 2 else .6); p[(i + n // k // 2 + int(r.normal(0, 5))) % n] += .25
    y = loop_fx(p, lambda q: modal(q, [res[0], res[1], 1180, 7800], [.0016, .0010, .003, .0006], [1, .7, .5, .35])); g = norm(y) * bite; m = mains(sec, r, {1: 1, 2: .5, 3: .33, 4: .2, 5: .2, 6: .1, 7: .12, 9: .08, 11: .05}, .06)
    ns = loop_fx(r.standard_normal(n), lambda q: bp(q, 2500, 9000, 1)); gate = .3 + .7 * np.abs(np.sin(np.pi * 120 * np.arange(n) / SR)) ** 6
    return g + .45 * base_amp * norm(m) + .05 * ns * gate
@L("lamp_buzz_loop", n=4, cls="quietloop", dist=7, desc="fluorescent tube buzz, one per lamp: 1 healthy, 2 nasal, 3 loose cover rattles, 4 dying (irregular) - 4 s")
def _(r, i):
    s = 4.0; y = fluo(s, r, [(2600, 5100), (1750, 3900), (2200, 6100), (3100, 5600)][i], [.7, 1, .9, 1.1][i])
    if i == 2: y = y + .5 * loop_fx(np.maximum(0, np.sin(TAU * 60 * t_(s))) ** 40 * (.4 + .6 * smooth_rand(s, r, 3, loop=True)) * r.normal(1, .3, n_(s)), lambda q: modal(q, [890, 1520, 2430, 3700], [.006, .005, .004, .003], [1, .8, .7, .4]) * .02)
    if i == 3: y = y * (.35 + .65 * (smooth_rand(s, r, 7, loop=True) > .42).astype(float)); y = loop_fx(y, lambda q: lp(q, 9000))
    return y
def arc(r, sec, dens, hum=.25, bright=1.0):
    """electric arc: 120 Hz gated avalanche of micro discharges + harsh hum"""
    n = n_(sec); t = t_(sec); d = np.broadcast_to(np.asarray(dens, float), n); gate = np.maximum(0, np.abs(np.sin(np.pi * 120 * t)) - .55) / .45; imp = (r.random(n) < 9000 * d * gate / SR) * np.abs(r.standard_t(2.2, n)).clip(0, 14) * r.choice([-1, 1], n)
    y = modal(imp, [2100, 3900, 6800, 10500, 14500], [.0009, .0006, .0004, .0003, .0002], [1, 1, .9 * bright, .8 * bright, .5 * bright]) ; h = sat(np.sin(TAU * 120 * t) + .5 * np.sin(TAU * 360 * t + 1) + .35 * np.sin(TAU * 600 * t), 3) * d * (.7 + .3 * smooth_rand(sec, r, 40)); return norm(y) + hum * h
@K("elec_arc", n=4, cls="prop", dist=22, src=["bmac_elec|spark"], desc="sustained arc across broken contacts, 0.5-1.2 s")
def _(r, i): s = .5 + .23 * i; e = (smooth_rand(s, r, 22) > .3) * seg(s, [(0, 1), (s * .7, .8), (s, 0)]); return room(mix((arc(r, s, lp(e, 60, 1)), 0, 0), (A("bmac_elec", "spark"), 0, -3), (A("bmac_elec", "spark"), s * .75, -7)), "shop", .2, .4)
@K("elec_spark", n=5, cls="prop", dist=20, src=["bmac_elec|spark"], desc="single spark snap with falling embers")
def _(r, i): return room(mix((vary(A("bmac_elec", "spark"), r, 3), 0, 0), (arc(r, .06, np.exp(-t_(.06) / .012), .1), .006, -4), (dust(r, .5, 75, (3500, 11000), .0012, lambda t: np.exp(-t / .13)), .02, -13)), "shop", .22, .4)
@L("elec_spark_loop", cls="machine", dist=16, src=["bmac_elec|spark"], desc="broken cable spitting irregularly, 8 s")
def _(r, i):
    s = 8.0; y = np.zeros(n_(s)); 
    for t in np.sort(r.uniform(.1, s - .9, 11)): d = r.uniform(.05, .35); add(y, arc(r, d, seg(d, [(0, 1), (d * .8, .7), (d, 0)]), .2) * r.uniform(.25, 1), t); add(y, vary(A("bmac_elec", "spark"), r, 3), t, r.uniform(.3, 1))
    return y + .012 * norm(mains(s, r, {1: 1, 2: .5, 3: .5, 5: .3}))
@L("elec_hum_loop", cls="quietloop", dist=9, desc="switchgear / transformer hum with loose lamination, 6 s")
def _(r, i): s = 6; y = mains(s, r, {.5: .25, 1: 1, 2: .75, 3: .3, 4: .4, 5: .15, 6: .22, 8: .1, 10: .08, 12: .05}, .1); return norm(y) + .06 * loop_fx(r.standard_normal(n_(s)), lambda q: bp(q, 1500, 5000)) * np.abs(np.sin(np.pi * 120 * t_(s))) ** 8
@L("elec_panel_loop", cls="quietloop", dist=8, desc="open breaker panel: hum + contactor chatter, 6 s")
def _(r, i):
    s = 6; y = .6 * REG["elec_hum_loop"]["fn"](r, 0); k = np.zeros(n_(s))
    for t in np.sort(r.uniform(.1, s - .3, 9)): add(k, tick(r, r.uniform(1100, 2600), .003, 420), t, r.uniform(.1, .5))
    return y + .5 * k + .5 * fluo(s, r, (1500, 3400), .5, .6)
@K("breaker_clunk", n=4, cls="prop", dist=30, src=["breaker|switch", "clips87|click35"], desc="heavy knife switch / breaker thrown")
def _(r, i): return room(mix((A("breaker", "switch on" if i % 2 else "switch off"), 0, 0), (vary(A("metalwood", "metal_close_01"), r, 2)[:n_(.3)], .004, -5), (thump(r, 85, .045, .2), 0, -3), (tick(r, 900, .008, 210, .12), .055, -6)), "corridor", .35, 1.1)
@K("breaker_trip", cls="impact", dist=40, src=["breaker|switch"], desc="breaker trips by itself: clack, arc, dying hum")
def _(r, i): t = t_(.9); h = sat(np.sin(phase(120 * np.exp(-t / .7))), 4) * np.exp(-t / .25); return room(mix((A("breaker", "switch off"), 0, 0), (arc(r, .18, np.exp(-t_(.18) / .05), .3), .004, 0), (thump(r, 80, .04, .15), 0, -5), (vary(A("breaker", "switch off"), r, 2), .012, -4), (lp(h, 1500), .02, -22), (dust(r, .6, 90, (3000, 10000), .001, lambda q: np.exp(-q / .15)), .03, -14)), "corridor", .25, 1.4)
@K("breaker_sabotage", cls="prop", dist=25, src=["breaker|switch"], desc="chapter 4: a porcelain hand calmly lowers the switch (finger ticks, slow lever, clunk)")
def _(r, i): return room(mix(*[(porc_hit(r, .75, .8, 1.6, .12), .02 + .075 * k + r.uniform(0, .015), -13 - k) for k in range(4)], (porc_scrape(r, .6, .25 * np.sin(np.pi * t_(.6) / .6), .8, .4), .45, -20), (A("breaker", "switch off"), 1.25, 0), (thump(r, 78, .05, .2), 1.25, -3)), "corridor", .45, 1.5)
@K("fuse_in", n=2, cls="foley", dist=12, src=["plug|Plug", "eqclick|equipmentclick"], desc="ceramic fuse pushed into its clips")
def _(r, i): return room(mix((porc_scrape(r, .22, .35 * np.sin(np.pi * t_(.22) / .22), .7, .5), 0, -10), (tick(r, 2400, .006, 900, .1), .2, -4), (A("metalint", "metal_button_press1"), .23, 0), (porc_hit(r, .6, .7, 1.4, .15), .235, -7), (arc(r, .05, np.exp(-t_(.05) / .01), .1), .24, -12)), "small", .25, .3)
@K("fuse_out", cls="foley", dist=12, src=["metalint|metal_button_press2"], desc="burnt fuse pulled")
def _(r, i): return room(mix((A("metalint", "metal_button_press2"), 0, 0), (porc_scrape(r, .18, .4 * np.exp(-t_(.18) / .08), .7, .5), .05, -9), (porc_hit(r, .6, .6, 1.4, .15), .22, -12)), "small", .25, .3)
@K("wire_connect", n=4, cls="foley", dist=10, src=["clips87|click", "bmac_elec|spark"], desc="repair minigame: wire snaps into its terminal, small live crackle")
def _(r, i): return mix((A("clips87", ["click12.", "click54", "click33", "click64"][i]), 0, 0), (fm(.18, [523, 587, 659, 784][i] * 2, 2, .4, .04), .015, -13), (arc(r, .12, np.exp(-t_(.12) / .03), .15), .02, -11))
@K("wire_wrong", cls="foley", dist=12, src=["bmac_elec|spark"], desc="wrong terminal: buzz + spark kick")
def _(r, i): return room(mix((arc(r, .35, seg(.35, [(0, 1), (.25, .8), (.35, 0)]), .7), 0, 0), (A("bmac_elec", "spark"), .0, 0)), "small", .2, .2)
@K("wire_pick", n=3, cls="stepsoft", dist=8, src=["clips87|click"], desc="wire end picked up / stripped")
def _(r, i): return A("clips87", ["click84", "click79", "click60"][i])
@K("lamp_on", n=3, cls="foley", dist=16, desc="fluorescent start: starter ticks, two failed strikes, tube catches")
def _(r, i):
    s = .9 + .25 * i; g = np.zeros(n_(s)); t = t_(s)
    for a in np.sort(r.uniform(.04, s * .6, 3 + i)): g += np.exp(-((t - a) / .016) ** 2) * r.uniform(.4, .9)
    g += np.clip((t - s * .66) / .02, 0, 1) * np.where(t > s * .72, np.exp(-(t - s * .72) / .12) * .75 + .25, 1) * np.clip((s - t) / .1, 0, 1); f = norm(hp(fluo(s, r, (2300 + 200 * i, 5200), .9, .4), 260)); x = [(f * g, 0, 0)]
    for a in np.sort(r.uniform(.02, s * .66, 4)): x.append((tick(r, r.uniform(1500, 2800), .004, 700), a, r.uniform(-9, -3)))
    return room(mix(*x), "shop", .25, .4)
@K("lamp_off", n=2, cls="foley", dist=16, desc="tube drops out: clack + glass tick")
def _(r, i): return room(mix((norm(fluo(.12, r)) * np.exp(-t_(.12) / .04), 0, -8), (tick(r, 1300, .005, 340, .1), .005, 0), (modal(strike(.25, r, .9, .2), [3150, 4720, 7600], [.05, .035, .02], [1, .6, .4]), .03, -20)), "shop", .3, .4)
@K("lamp_flicker", n=5, cls="foley", dist=14, desc="short buzz bursts for each visible flicker")
def _(r, i):
    s = r.uniform(.12, .4); g = np.repeat(r.random(int(s * 40) + 2) > .4, SR // 40)[:n_(s)].astype(float); return room(mix((norm(hp(fluo(s, r, (r.uniform(2000, 3000), 5200), .9, .4), 300)) * lp(g, 300, 1), 0, 0), (tick(r, 2000, .004, 600), 0, -5)), "shop", .22, .3)
@K("lamp_burst", n=2, cls="impact", dist=30, src=["bmac_elec|spark", "breaking|glass"], desc="tube bursts over your head: pop, arc, thin glass rain")
def _(r, i): return room(mix((A("breaking", "glass_breaking_02" if i else "glass_breaking_05"), .003, 0), (A("bmac_elec", "spark"), 0, 0), (thump(r, 150, .02, .1), 0, -3), (arc(r, .25, np.exp(-t_(.25) / .06), .3), .01, -5), (A("breaking", "glass_falling_02" if i else "glass_falling_01"), .38, -7), (A("breaking", "glass_falling_03"), .55, -13)), "shop", .3, .8)
@K("power_down", cls="impact", dim="2D", dist=0, src=["machdown|MachinePowerOff", "breaker|switch"], desc="whole-zone blackout: contactors fall one after another, HVAC and signs wind down (3 s)")
def _(r, i):
    s = 3.2; t = t_(s); f = 120 * np.exp(-t / 1.6); h = np.zeros(len(t))
    for k, a in ((1, 1), (2, .6), (3, .5), (4, .25), (5, .25), (7, .12)): h += a * np.sin(k * phase(f) + k)
    h = svf(h, 2600 * np.exp(-t / .6) + 90) * np.exp(-t / .9); fan = svf(r.standard_normal(len(t)), 1300 * np.exp(-t / .8) + 80, .7) * np.exp(-t / 1.0); x = [(norm(h), 0, -3), (norm(fan), 0, -6)]
    for k, a in enumerate((0, .21, .37, .66, .98)): x += [(A("breaker", "switch off"), a, -1 - 2.6 * k), (thump(r, 75, .06, .25), a, -4 - 2.6 * k)]
    return room(mix(*x), "atrium", .5, 2, st=True)
@K("power_up", cls="impact", dim="2D", dist=0, src=["breaker|switch"], desc="power returns: breakers, ballast swell, whole mall wakes (3 s)")
def _(r, i):
    s = 3.0; t = t_(s); h = norm(fluo(s, r, (2300, 5100), .5)) * np.clip((t - .25) / .9, 0, 1) ** 2 * np.clip((s - t) / 1.2, 0, 1); f = 120 * (1 - np.exp(-t / .35)); m = np.sin(phase(f)) + .5 * np.sin(2 * phase(f)) + .3 * np.sin(3 * phase(f) + 1); m = m * np.clip(t / .2, 0, 1) * np.clip((s - t) / 1.4, 0, 1); x = [(h, 0, -9), (norm(lp(m, 900)), 0, -7)]
    for k, a in enumerate((0, .28, .47, .83)): x += [(A("breaker", "switch on"), a, 0 - 2 * k), (thump(r, 78, .06, .25), a, -3 - 2 * k)]
    return room(mix(*x), "atrium", .5, 2.2, st=True)
@K("panel_open", cls="foley", dist=12, src=["metalwood|metal_open"], desc="electrical panel door")
def _(r, i): return room(mix((A("doorlock", "UnlockDoor"), 0, -4), (A("metalwood", "metal_sheet_02"), .3, 0), (A("metalwood", "metal_open_01"), .32, -4)), "small", .25, .3)
@K("panel_close", cls="foley", dist=12, src=["metalwood|metal_sheet"], desc="electrical panel shut")
def _(r, i): return room(mix((A("metalwood", "metal_sheet_05"), 0, 0), (A("metalwood", "metal_close_01"), .005, -6)), "small", .25, .3)

# ---------------------------------------------------------------- generator: 4 cylinder 1800 rpm diesel + 60 Hz alternator
CYL = [1.0, .86, .95, .79]
def engine(r, sec, rpm, load=1.0, loopn=None):
    """rpm per sample. exhaust pulses -> pipe resonances; injector knock -> block modes; valve gear; fan"""
    n = n_(sec); rp = np.broadcast_to(np.asarray(rpm, float), n); fire = np.cumsum(rp / 60 * 2) / SR; k = np.nonzero(np.diff(np.floor(fire), prepend=-1) > 0)[0]; ex = np.zeros(n); kn = np.zeros(n); ld = np.broadcast_to(np.asarray(load, float), n); L = n_(.011); w = np.exp(-np.arange(L) / (L * .22)) * np.sin(np.pi * np.minimum(1, np.arange(L) / (L * .12)) / 2)
    for j, i in enumerate(k):
        g = CYL[j % 4] * r.normal(1, .07) * ld[i]; ex[i:i + L] += w[:n - i] * g if n - i < L else w * g; m = i + int(r.normal(40, 14)); kn[min(n - 1, max(0, m))] += g * r.uniform(.7, 1.2)
    d = n_(.0071); pipe = sg.lfilter([1], np.concatenate([[1], np.zeros(d - 1), [.62]]), ex - ex.mean()); pipe = lp(hp(pipe, 32), 900, 2) + .35 * bp(pipe, 200, 2200, 1); q = np.random.default_rng(6); f = np.sort(q.uniform(420, 3600, 22)); block = modal(kn, f, .006 * (f / 420) ** -.5, q.uniform(.3, 1, 22)); vf = np.cumsum(rp / 60 * 4) / SR; vk = (np.diff(np.floor(vf), prepend=0) > 0) * r.uniform(.3, 1, n); val = modal(vk, [2300, 3700, 5900], [.002, .0015, .001], [1, .8, .5])
    fan = svf(r.standard_normal(n), 300 + rp * .5, .6, "bp") * (rp / 1800) ** 1.5 * (1 + .25 * np.sin(phase(rp / 60 * 7))); return norm(pipe) + .38 * norm(block) + .10 * norm(val) + .22 * norm(fan)
@L("generator_loop", dist=45, src=["boiler|generator_loop", "genloop|loop_generator"], desc="diesel generator under load, 8 s (exhaust pulses, knock, alternator hum)")
def _(r, i):
    s = 8.0; e = make_loop(engine(r, s + 1, 1800 * (1 + .004 * np.sin(TAU * .5 * t_(s + 1)))), s, .2667 * 3); h = norm(mains(s, r, {.5: 1, 1: .8, 2: .4, 3: .3, 5: .15})); b = make_loop(S("boiler", "generator_loop", 1, 11), s, 1.5); g = S("genloop", "loop_generator"); g = make_loop(np.tile(g, 3), s, .3); return loop_room(.75 * norm(e) + .06 * h + .10 * norm(b) + .9 * norm(g), "shop", .16, st=False)
@K("generator_start", cls="impact", dist=60, src=["carstart|generic_car", "breaker|switch"], desc="starter cranks, catches, revs up and settles (5 s) -> cross-fade into generator_loop")
def _(r, i):
    c = S("carstart", "startengine_0" if False else "startengine", 0, 1.0); s = 5.2; t = t_(s); rpm = np.interp(t, [0, 1.0, 1.25, 1.6, 2.2, 2.6, 3.4, 5.2], [240, 260, 520, 1150, 2150, 1950, 1760, 1800]); ld = np.interp(t, [0, .95, 1.0, 1.3, 1.9, s], [0, 0, .5, 1.2, 1.3, 1]); e = engine(r, s, rpm, ld) * np.interp(t, [0, .9, 1.05, 1.5, 4.2, s], [0, 0, .7, 1.1, 1, 0]); st = motor(np.interp(t, [0, .1, 1.1, 1.3], [80, 420, 470, 90]) * (1 + .12 * np.sin(TAU * 8.4 * t)), r, 9, 10, .6) * np.interp(t, [0, .03, 1.1, 1.25], [0, 1, 1, 0])
    return room(mix((A("breaker", "switch on"), 0, -4), (norm(c), .02, -4), (st, 0, -9), (e, 0, 0)), "corridor", .3, 1)
@K("generator_fail", n=2, cls="impact", dist=50, src=["carstart|generic_car"], desc="cranks, coughs, dies (3 s)")
def _(r, i):
    s = 3.0; t = t_(s); rpm = np.interp(t, [0, 1.1, 1.4, 1.9, 2.6], [250, 260, 620 + 150 * i, 380, 90]); c = S("carstart", "startengine", 0, 1.05); ld = (smooth_rand(s, r, 9) > .35) * np.interp(t, [0, 1.0, 1.05, 1.7, 2.4], [0, 0, 1.3, .9, 0]); e = engine(r, s, rpm, ld) * np.interp(t, [0, 1, 1.1, 2.0, 2.6], [0, 0, 1, .7, 0]); return room(mix((norm(vary(c, r, 1)), 0, -3), (e, 0, 0), (thump(r, 60, .1, .4), 2.35, -6), (hp(r.standard_normal(n_(.7)), 1500) * np.exp(-t_(.7) / .2) * .3, 2.3, -14)), "corridor", .35, 1)
@K("generator_stop", cls="impact", dist=50, desc="generator shuts down, flywheel shudder (3 s)")
def _(r, i): s = 3.0; t = t_(s); rpm = 1800 * np.maximum(.03, 1 - t / 2.4) ** 1.2; e = engine(r, s, rpm, np.interp(t, [0, .3, 2.2], [1, .5, .15])) * np.interp(t, [0, 1.6, 2.5, s], [1, .7, .25, 0]); return room(mix((e, 0, 0), (sheet_(r), 2.3, -8), (thump(r, 55, .1, .4), 2.3, -4)), "corridor", .35, 1.2)
def sheet_(r): import m_mech; return m_mech.sheet(r, 70, 60, .3, .3, 1)
@K("generator_fuel", cls="foley", dist=14, src=["water40|loop_water", "ecriv|Muck"], desc="diesel poured into the tank, 3 s")
def _(r, i): x = S("water40", "loop_water_03", 0, 3.2); return room(lp(peq(norm(x) * seg(len(x) / SR, [(0, 0), (.2, 1), (2.7, 1), (3.2, 0)]), 380, 6, 1.5), 5000), "small", .5, .4)
@K("generator_pull", n=3, cls="prop", dist=25, src=["boil|", "metalwood|metal_spring"], desc="recoil starter rope pulled, engine does not catch")
def _(r, i): s = .75; t = t_(s); v = np.sin(np.pi * np.minimum(1, t / .45)) ** 1.3; m = motor(60 + 520 * v, r, 8, 9, .8) * v ** .7; return room(mix((m, 0, 0), (engine(r, s, 60 + 900 * v, .7) * v, 0, -4), (A("metalwood", "metal_spring_01"), .42, -8), (thump(r, 80, .04, .2), .5, -7)), "corridor", .28, .7)
