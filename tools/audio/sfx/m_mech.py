"""Doors of every kind in layout.py, hiding places, shutters, lift, escalator, machines, valves, keypad."""
from mat import *
G = "Doors & hiding places"; GM = "Machines"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 20); return sfx(name, **k)
def M(name, **k): k.setdefault("group", GM); k.setdefault("dist", 20); return sfx(name, **k)
def L(name, **k): k.setdefault("group", GM); k.setdefault("dist", 20); return loop(name, **k)
def pane(r, sec, hits_, lo=88):
    """big framed glass panel: damped low plate modes + rubber gasket rattle"""
    q = np.random.default_rng(12); f = lo * (1 + np.cumsum(q.exponential(.42, 34))); d = .05 * (f / lo) ** -.6 * q.uniform(.5, 1.2, 34); a = q.uniform(.3, 1, 34) * (f / lo) ** -.25; x = np.zeros(n_(sec))
    for t, g in hits_: add(x, strike(.05, r, .3, .8), t, g); add(x, strike(.03, r, .6, .6), t + r.uniform(.006, .02), g * .5)
    e = follow(x, 40); return norm(norm(modal(x, f * r.uniform(.98, 1.02), d, a)) + .3 * norm(bp(r.standard_normal(len(x)), 700, 4200, 1) * sg.lfilter([1], [1, -np.exp(-1 / (.03 * SR))], e)))

def creak(r, sec, f0=0, vel=1.0, body=(), **_):
    """hinge: recorded stick-slip creak replayed along the door's own speed curve"""
    n = n_(sec); v = np.broadcast_to(np.asarray(vel, float), n); src = CREAK(int(r.integers(4))); rate = (.45 + .75 * np.clip(v, 0, 1.4)) * r.uniform(.8, 1.25) * (1 + .1 * (smooth_rand(sec, r, 7) - .5))
    k = int(r.integers(0, max(1, int(len(src) * .3)))); y = np.tile(np.concatenate([src, src[::-1]]), 1 + int(rate.sum() * 1.1 / len(src)))[k:]; y = fit(warp(y, rate), n) * np.clip(v, 0, 1) ** .5
    for b in body: y = peq(y, *b)
    return norm(fades(y, .02, .08))
_cr = {}
def CREAK(i):
    if i not in _cr:
        k, p, a, b = [("creaky", "creaky", .28, 2.3), ("creaky", "creaky", 1.0, 3.2), ("creaky", "creaky", .28, 1.4), ("kenney_rpg", "creak3", 0, None)][i]; x = trim(S(k, p, a, b), -40)
        _cr[i] = fades(hp(denoise(x, red=10) if k == "creaky" else x, 140), .02, .04)
    return _cr[i]
def bell_env(sec, pk=.4): t = t_(sec) / sec; return np.where(t < pk, np.sin(np.pi / 2 * t / pk), np.cos(np.pi / 2 * (t - pk) / (1 - pk))) ** 1.0
def sheet(r, f0, n=70, dec=.5, hard=.5, sec=1.2, seed=5):
    """sheet steel / panel: very dense short modes hit by a chattering contact (never a bell)"""
    q = np.random.default_rng(seed); f, d, a = plate_modes(q, f0, n * 3, dec * .42, .5); f = f0 + (f - f0) / 2.6; d = np.minimum(d * q.uniform(.4, 1, len(d)), .05 + .10 * f / (f0 * 4)); a = a * (.12 + .88 * np.minimum(1, (f / (f0 * 4)))) * r.uniform(.3, 1, len(a)); x = np.zeros(n_(sec)); t = 0
    for k in range(int(r.integers(5, 9))): add(x, strike(.03, r, hard * r.uniform(.8, 1.15), .7), t, .8 ** k * r.uniform(.6, 1)); t += r.uniform(.002, .014) * (1 + k * .3)
    nz = r.standard_normal(len(x)) * np.exp(-t_(sec) / (dec * .10)) * .05; return norm(modal(x + nz, f * r.uniform(.97, 1.03), d, a))
def whoosh(r, sec, lo, hi, pk=.5): e = bell_env(sec, pk); return norm(svf(r.standard_normal(n_(sec)), lo + (hi - lo) * e, .7, "bp") * e ** 1.5)

# ---------------------------------------------------------------- wood (cinema hall, studio, chapel)
@K("door_open_wood", n=2, src=["kenney_rpg|doorOpen"], desc="heavy wooden door: latch, hinge, air")
def _(r, i):
    c = creak(r, 1.3, 34, .3 + .9 * bell_env(1.3, .35)); return room(mix((A("kenney_rpg", "doorOpen_1" if i == 0 else "doorOpen_2"), 0, 0), (lshelf(c, 300, 3), .28, -13), (thump(r, 70, .05, .25), .1, -9)), "shop", .22, .5)
@K("door_close_wood", n=2, src=["kenney_rpg|doorClose"], desc="closes and latches")
def _(r, i):
    c = creak(r, .7, 40, bell_env(.7, .5)); return room(mix((c, 0, -17), (A("kenney_rpg", "doorClose_3" if i == 0 else "doorClose_4"), .42, 0), (thump(r, 64, .06, .3), .5, -3)), "shop", .25, .5)
@K("door_locked_wood", n=2, src=["doorlock|LockedDoorHandleJiggle"], desc="handle rattle, will not open")
def _(r, i): x = S("doorlock", "LockedDoorHandleJiggle"); x = hshelf(vary(x, r, .8, 1), 3000, 3); return mix((norm(x), 0, 0), (thump(r, 95, .03, .15), .26, -8), (thump(r, 90, .03, .15), .6, -8))
@K("door_slam_wood", cls="scare", dist=35, src=["kenney_rpg|doorClose", "metalwood|wood_slam"], desc="slammed behind the player")
def _(r, i): return room(mix((A("metalwood", "wood_slam_01"), 0, 0), (A("kenney_rpg", "doorClose_1", .14), 0, -2), (thump(r, 52, .12, .6, .9, .4), 0, 1), (dust(r, .5, 80, (900, 5000), .002, lambda t: np.exp(-t * 7)), .02, -20)), "corridor", .5, 1.6)
@K("door_creak_slow", n=3, cls="foley", dist=22, src=["creaky|creaky"], desc="a door moves by itself, 3-4 s (no latch)")
def _(r, i):
    if i == 2: return room(denoise(S("creaky", "creaky", .25, 3.3), red=14), "corridor", .35, 1)
    s = 3.2 + i; v = .12 + .5 * smooth_rand(s, r, 1.6) * bell_env(s, .5); return room(creak(r, s, 38 + 9 * i, v) * bell_env(s, .5) ** .4, "corridor", .4, 1)
# ---------------------------------------------------------------- metal service doors
def latch(r): return A("doorlock", "DoorOpen")
@K("door_open_metal", n=2, src=["metalwood|metal_open", "doorlock|DoorOpen"], desc="steel service door opens")
def _(r, i):
    c = creak(r, 1.1, 52, .25 + .9 * bell_env(1.1, .3), body=((330, 8, 5), (870, 8, 4), (2100, 6, 3))); return room(mix((latch(r), 0, -2), (vary(A("metalwood", "metal_open_01"), r, 1.5), .12, 0), (sheet(r, 118, 50, .22, .35, .7), .16, -8), (c, .3, -15), (whoosh(r, .9, 120, 700), .2, -20)), "corridor", .26, .8)
@K("door_close_metal", n=2, src=["metalwood|metal_close", "more202|Key_Lock_Door_48"], desc="closer pulls the steel door shut")
def _(r, i): return room(mix((whoosh(r, .5, 150, 900, .8), 0, -18), (vary(A("metalwood", "metal_close_01"), r, 1), .36, 0), (A("more202", "Key_Lock_Door_48", .3), .37, -4), (sheet(r, 92, 60, .3, .3, 1), .37, -4), (thump(r, 58, .07, .35), .37, -2), (A("doorlock", "DoorLock"), .5, -9)), "corridor", .32, 1.1)
@K("door_locked_metal", n=2, src=["doorlock|LockedDoorHandleJiggle", "metalwood|metal_sheet"], desc="steel door rattles in its frame")
def _(r, i):
    x = [(hshelf(norm(S("doorlock", "LockedDoorHandleJiggle")), 2500, 5), 0, -2)]
    for t, g in ((.12, -6), (.34, -3), (.5, -8)): x.append((sheet(r, 120, 40, .12, .4, .4), t + r.uniform(-.02, .02), g)); x.append((thump(r, 88, .03, .12), t, g - 2))
    return room(mix(*x), "corridor", .25, .6)
@K("door_slam_metal", cls="scare", dist=45, src=["metalwood|metal_slam", "metalwood|metal_close"], desc="steel door slams, long corridor tail")
def _(r, i): return room(mix((A("metalwood", "metal_slam_01"), 0, 0), (A("metalwood", "metal_close_01"), 0, -1), (sheet(r, 74, 80, .55, .45, 1.8), 0, -7), (sheet(r, 117, 60, .4, .6, 1.3, 9), .004, -12), (thump(r, 46, .10, .6, 1), 0, 0)), "corridor", .42, 1.8)
# ---------------------------------------------------------------- emergency exit with crash bar and chain
@K("door_open_exit", dist=30, cls="impact", src=["metalwood|metal_open", "metalwood|metal_close"], desc="crash bar gives way, exit door swings to the outside")
def _(r, i): return room(mix((A("metalwood", "metal_close_01"), 0, -3), (thump(r, 80, .05, .2), 0, -3), (sheet(r, 105, 60, .3, .4, 1), .03, -11), (A("metalwood", "metal_open_01"), .1, -2), (creak(r, 1.3, 46, .2 + bell_env(1.3, .3)), .25, -14), (whoosh(r, 1.6, 150, 1500, .3), .2, -13)), "corridor", .25, 1.3)
@K("door_locked_exit", n=3, dist=25, src=["rpg80|chain", "metalwood|metal_sheet"], desc="crash bar slams against the lock and the chain outside answers")
def _(r, i): return room(mix((A("metalwood", "metal_sheet_03"), 0, 0), (sheet(r, 100, 60, .25, .45, .8), .005, -8), (thump(r, 72, .05, .2), 0, -4), (A("rpg80", f"chain_0{i + 1}"), .06, -1), (vary(A("rpg80", "chain_03"), r, 2), .22, -11)), "corridor", .35, 1)
@K("door_exit_alarm", cls="impact", dist=60, desc="exit alarm chirp: piezo horn, 1.2 s, loopable by retrigger")
def _(r, i): t = t_(1.2); f = np.where((t * 8) % 1 < .5, 2730, 3110); x = sg.square(phase(f)) * (np.minimum(1, (1.2 - t) / .02)); return room(speaker(x, "cam"), "corridor", .4, .8)
# ---------------------------------------------------------------- glass entrance, lift, vent, curtain, open
@K("door_open_glass", src=['metalint|metal_button_press1', 'more202|Kitchen_16'], desc="aluminium / glass entrance door")
def _(r, i): return room(mix((A("more202", "Kitchen_16", 0, 1.1), 0, -1), (pane(r, .7, [(0, 1), (.09, .4)]), .03, -3), (A("metalint", "metal_button_press1"), 0, -8), (whoosh(r, 1.1, 200, 1700, .35), .05, -12)), "atrium", .14, .8)
@K("door_close_glass", src=['more202|Key_Lock_Door_48'], desc="glass door swings shut, rubber seal, panel shiver")
def _(r, i): return room(mix((whoosh(r, .45, 300, 1500, .8), .25, -14), (A("more202", "Key_Lock_Door_48"), .2, 0), (pane(r, .9, [(0, 1), (.075, .35), (.13, .15)]), .6, -2)), "atrium", .18, 1.2)
@K("door_locked_glass", n=2, dist=25, src=["rpg80|chain", "doorlock|LockedDoorHandleJiggle"], desc="locked glass doors shake in their frame")
def _(r, i):
    h = [(t + r.uniform(0, .03), r.uniform(.5, 1)) for t in (0, .15, .33, .47)]; return room(mix((pane(r, 1.0, h), 0, -1), (lp(A("kenney_rpg", "doorClose_2"), 1800), .0, -5), (lp(A("kenney_rpg", "doorClose_4"), 1800), .33, -6), (A("doorlock", "LockedDoorHandleJiggle"), 0, -3)), "atrium", .18, 1)
@K("door_open_lift", src=["oldelev|old_elevator", "elevdoor|elevator_door"], dist=22, desc="lift doors slide open")
def _(r, i): x = S("oldelev", "old_elevator"); m = motor(trapz(1.9, .3, .5, 90, 260), r, 9, 6, .5); return room(mix((norm(x), 0, 0), (m * .5, .1, -14), (thump(r, 70, .04, .2), 0, -9)), "shop", .2, .5)
@K("door_close_lift", src=["oldelev|old_elevator"], dist=22, desc="lift doors slide shut")
def _(r, i): x = S("oldelev", "old_elevator")[::-1].copy(); x = fades(x, .15, .02); m = motor(trapz(2.2, .4, .3, 90, 240), r, 9, 6, .5); return room(mix((norm(x), 0, -2), (m * .5, .1, -14), (thump(r, 66, .06, .25), 2.95, 0), (sheet(r, 130, 40, .15, .4, .4), 2.95, -7)), "shop", .2, .5)
@K("door_vent", n=2, src=["metalwood|metal_sheet"], desc="vent grille pried off: sheet metal boom")
def _(r, i): return room(mix((A("metalwood", "metal_sheet_06" if i else "metal_sheet_03"), 0, 0), (sheet(r, 62, 90, .5, .35, 1.4, 21), .01, -3), (A("scrapes", f"scrape-{1 + i}"), .1, -14), (vary(A("metalwood", "metal_sheet_01"), r, 2), .42, -6)), "tunnel", .3, .9)
@K("vent_crawl", n=5, cls="foley", dist=14, src=["metalwood|metal_sheet"], desc="crawling in ducts: panel oil-canning under knees and hands")
def _(r, i): f, d, a = plate_modes(np.random.default_rng(21), 55, 50, .3, .6); return room(mix((norm(modal(strike(.8, r, .15, .3), f * r.uniform(.95, 1.05), d, a * r.uniform(.2, 1, len(a)))), 0, 0), (norm(pitch(S("metalwood", f"metal_sheet_0{1 + i}"), -5)), .03, -11), (norm(fur(r, .35, bell_env(.35), .7)), 0, -17)), "tunnel", .3, .7)
def rings(r, sec, up=True):
    v = bell_env(sec, .35); ring = lambda q: modal(strike(.09, q, .9, .3), np.array([2350, 3810, 5240, 7150, 9300]) * q.uniform(.9, 1.12), [.018, .014, .01, .008, .005], [1, .9, .7, .5, .3])
    return norm(cloud(sec, r, ring, lambda t: 4 + 75 * np.interp(t, np.linspace(0, sec, len(v)), v), (.1, 1)))
@K("curtain_open", n=2, cls="foley", dist=12, src=["more202|Cloth"], desc="fitting room / cinema curtain pulled aside: rings and heavy cloth")
def _(r, i): return mix((rings(r, .75), .02, -6), (norm(fur(r, .9, bell_env(.9, .4), 1.1)), 0, -3), (A("more202", "Cloth_01"), 0, 0))
@K("curtain_close", n=2, cls="foley", dist=12, src=["more202|Cloth"], desc="curtain drawn, slower")
def _(r, i): return mix((rings(r, 1.0), .02, -8), (norm(fur(r, 1.2, bell_env(1.2, .4), .9)), 0, -3), (A("more202", "Cloth_03"), .1, 0))
# ---------------------------------------------------------------- hiding places
@K("locker_open", n=2, cls="foley", dist=16, src=["metalwood|metal_open", "metalwood|metal_sheet"], desc="steel locker opened carefully")
def _(r, i): return room(mix((A("doorlock", "UnlockDoor"), 0, -5), (sheet(r, 178, 50, .14, .4, .5, 31), .16, -8), (vary(A("metalwood", "metal_sheet_02"), r, 2), .17, 0), (creak(r, .8, 70, bell_env(.8, .4), body=((700, 9, 4), (1900, 8, 3))), .25, -15)), "small", .3, .3)
@K("locker_close", n=2, cls="foley", dist=16, src=["metalwood|metal_sheet"], desc="locker closed from the inside")
def _(r, i): return room(mix((creak(r, .5, 74, bell_env(.5, .5), body=((700, 9, 4), (1900, 8, 3))), 0, -15), (sheet(r, 170, 50, .2, .35, .6, 31), .42, -8), (vary(A("metalwood", "metal_sheet_04"), r, 1), .42, 0), (A("doorlock", "DoorLock"), .5, -8)), "small", .3, .35)
@K("locker_bump", n=2, cls="prop", dist=18, src=["metalwood|metal_sheet"], desc="something leans against the locker you are in")
def _(r, i): return room(mix((sheet(r, 142, 60, .35, .12, .9, 31), 0, 0), (thump(r, 66, .07, .3), 0, 0), (porc_hit(r, 1.6, .5, 1.2, .2), .11, -11)), "small", .35, .5)
@K("stall_open", cls="foley", dist=14, src=["kenney_rpg|doorOpen_2"], desc="restroom stall door")
def _(r, i): return room(mix((A("more202", "Key_Lock_Door_12", 0, .5), 0, -5), (lp(A("kenney_rpg", "doorOpen_2"), 6000), .1, 0), (creak(r, .7, 88, bell_env(.7), body=((900, 8, 4), (2300, 8, 3))), .25, -17)), "small", .4, .4)
@K("stall_close", cls="foley", dist=14, src=["kenney_rpg|doorClose_2"], desc="restroom stall latch")
def _(r, i): return room(mix((A("kenney_rpg", "doorClose_2"), 0, 0), (A("metalint", "metal_button_press2"), .5, -8)), "small", .4, .4)
@K("fridge_open", dist=18, src=['metalwood|metal_open', 'more202|Kitchen_24'], desc="walk-in freezer: lever, seal suck, cold air")
def _(r, i): return room(mix((A("metalwood", "metal_open_01"), 0, -3), (A("more202", "Kitchen_24"), .1, 0), (whoosh(r, .22, 200, 900, .7), .16, -8), (whoosh(r, 1.4, 300, 2600, .2), .28, -16)), "small", .3, .5)
@K("fridge_close", dist=18, src=['metalwood|metal_close', 'more202|Key_Lock_Door_48'], desc="walk-in freezer closes: thick insulated thud")
def _(r, i): return room(mix((lshelf(A("more202", "Key_Lock_Door_48"), 160, 5), 0, 0), (lp(A("metalwood", "metal_close_01"), 2600), .38, -4), (A("metalwood", "metal_open_01"), .52, -9)), "small", .3, .5)
@K("crate_open", cls="foley", dist=14, src=["metalwood|wood_misc"], desc="wooden crate / wardrobe panel moved")
def _(r, i): return mix((A("metalwood", "wood_squeak_01"), 0, -5), (A("metalwood", "wood_falling_05"), .25, 0), (A("metalwood", "wood_misc_09"), .6, -4))
# ---------------------------------------------------------------- shutters
def slats(r, sec, v, heavy=1.0):
    """interlocked steel slats running over the drum: periodic clacks (rate ~ speed) with random slat resonances + rail rattle"""
    n = n_(sec); q = np.random.default_rng(64); f, d, a = plate_modes(q, 150, 60, .10, .5); x = np.zeros(n); ph = np.cumsum(17 * v) / SR; k = np.nonzero(np.diff(np.floor(ph), prepend=0) > 0)[0]
    for j in k:
        for _ in range(3): o = j + int(abs(r.normal(0, .006)) * SR); g = r.uniform(.3, 1) * v[j] ** .8; m = n_(.0006); x[o:o + m] += (np.hanning(m + 2)[1:-1] * g * r.choice([-1, 1]))[:max(0, min(m, n - o))]
    rat = (r.random(n) < 260 * v / SR) * r.normal(0, .35, n) * v; y = modal(x + rat, f, d, a); m2 = modal(np.roll(x, 90) + rat, f * 1.37 + 60, d * .7, a); return norm(norm(y) + .7 * norm(m2) + .45 * heavy * norm(lp(r.standard_normal(n), 170) * v * (.6 + .4 * smooth_rand(sec, r, 12))))
def shut(r, sec, v): 
    dr = S("workshop", "dragging metal", 3.0, 10.4); dr = np.tile(dr, 2)[:n_(sec)]; return mix((slats(r, sec, v), 0, 0), (norm(dr) * v, 0, -9), (motor(90 + 150 * v, r, 13, 9, .5) * (v > .02), 0, -13))
@K("shutter_up", cls="impact", dist=40, src=["workshop|dragging metal"], desc="shop shutter rolls up (3.4 s, motor + slats, end stop)")
def _(r, i):
    s = 3.4; v = seg(s, [(0, 0), (.25, .55), (.8, .9), (2.9, 1), (3.15, .5), (3.2, 0), (s, 0)]); return room(mix((A("breaker", "switch on"), 0, -9), (shut(r, s, v), .1, 0), (sheet(r, 84, 70, .4, .45, 1, 64), 3.27, 0), (thump(r, 58, .09, .4), 3.27, 0)), "atrium", .35, 2)
@K("shutter_down", cls="impact", dist=45, src=["workshop|dragging metal"], desc="shutter comes down and hits the floor (3.2 s)")
def _(r, i):
    s = 3.0; v = seg(s, [(0, 0), (.2, .6), (.7, .95), (2.8, 1.15), (2.85, 0), (s, 0)]); return room(mix((shut(r, s, v), 0, -2), (sheet(r, 71, 90, .6, .5, 1.6, 64), 2.84, 1), (A("metalwood", "metal_slam_01"), 2.84, -1), (thump(r, 48, .13, .6, .8), 2.84, 2), (slats(r, .5, np.exp(-t_(.5) / .12)), 2.88, -9)), "atrium", .4, 2.6)
@K("shutter_rattle", n=3, dist=25, src=["metalwood|metal_sheet"], desc="closed shutter shaken by hand")
def _(r, i):
    s = .9; v = np.abs(np.sin(TAU * (3.3 + .3 * i) * t_(s))) ** 2 * np.exp(-t_(s) / .5); return room(mix((slats(r, s, v * 1.6, .4), 0, 0), (sheet(r, 95, 60, .2, .4, .6, 64), 0, -11), (vary(A("metalwood", "metal_sheet_06"), r, 2), .16, -3), (vary(A("metalwood", "metal_sheet_02"), r, 2), .32, -6)), "atrium", .22, 1.2)
@K("shutter_slam", cls="scare", dist=60, src=["metalwood|metal_slam", "workshop|loud clatter"], desc="shutter drops all at once (trap / chase)")
def _(r, i):
    v = seg(.7, [(0, .3), (.55, 2.2), (.7, 2.2)]); return room(mix((slats(r, .7, v), 0, -5), (sheet(r, 62, 100, .9, .55, 2.4, 64), .68, 2), (A("metalwood", "metal_slam_01"), .68, 0), (thump(r, 41, .2, .9, 1.2, .4), .68, 4), (A("workshop", "loud clatter"), .74, -8)), "atrium", .55, 3)

# ================================================================ machines
@L("escalator_loop", cls="machine", dist=20, src=["metalwood|metal_spring", "defmotor|fan_interval"], desc="escalator running: chain, step rollers, comb-plate ticks (8 s)")
def _(r, i):
    s = 8.0; x = S("defmotor", "fan_interval"); bed = make_loop(np.tile(x, 5)[:n_(s + 1)] * 1, s, 1.0); n = n_(s); per_ = .4; k = np.zeros(n)
    for c in range(int(s / per_)): add(k, tick(r, r.uniform(900, 1500), .005, 260, .09), c * per_ + .02, r.uniform(.5, 1)); add(k, tick(r, r.uniform(600, 900), .006, 180, .1), c * per_ + .23, r.uniform(.2, .6))
    p = TAU * per(98.6, s) * t_(s); hum = np.sin(p) + .5 * np.sin(2 * p + 1) + .3 * np.sin(3 * p) + .22 * np.sin(5 * p) + .12 * np.sin(9 * p); q = np.random.default_rng(4); w = loop_fx(np.sin(TAU * per(2.5, s) * t_(s)) * .5 + .5, lambda z: z)
    sq = make_loop(creak(r, s + 1, 160, .25 + .75 * (np.sin(TAU * per(1.25, s) * t_(s + 1)) > .93), body=((1900, 9, 6),)), s, .5)
    return loop_room(norm(bed) + .16 * norm(hum) * (.8 + .2 * w) + .3 * norm(k) + .045 * norm(sq), "shop", .22, st=False)
@M("escalator_stop", cls="impact", dist=30, src=["machdown|MachinePowerOff"], desc="escalator loses power and jerks to a halt")
def _(r, i): return room(mix((A("breaker", "switch off"), 0, -6), (norm(S("machdown", "MachinePowerOff")), .02, 0), (sheet(r, 88, 50, .3, .35, .8), 1.55, -9), (thump(r, 60, .08, .3), 1.55, 0)), "atrium", .3, 1.6)
@M("lift_ding", cls="prop", dist=25, desc="lift arrival bell (two-partial strike, slightly tired)")
def _(r, i): return room(mix((bellt(2.2, 830, r, .9, 1.2), 0, 0)), "atrium", .25, 1.4)
@M("lift_button", cls="foley", dist=6, desc="lift call button")
def _(r, i): return mix((click2(r, 1600, .02, 300, .005), 0, 0), (fm(.2, 1400, 1, .2, .04), .03, -14))
@L("lift_move_loop", cls="machine", dim="2D", dist=0, src=["genloop|loop_generator"], desc="inside the moving lift (6 s)")
def _(r, i):
    s = 6.0; p = TAU * per(58.3, s) * t_(s); h = np.sin(p) + .6 * np.sin(2 * p + 1) + .35 * np.sin(4 * p) + .2 * np.sin(7 * p + 2); b = make_loop(lp(brown(s + 1, r), 420) + .12 * bp(pink(s + 1, r), 500, 2500), s); k = np.zeros(n_(s))
    for c in range(5): add(k, thump(r, 95, .03, .14) + .4 * tick(r, 700, .004, 210, .14)[:n_(.14)], .3 + c * 1.2, r.uniform(.5, 1))
    return loop_room(.8 * norm(h) * (.85 + .15 * np.sin(TAU * per(.5, s) * t_(s))) + norm(b) + .5 * k, "small", .4)
@M("lift_stop", dist=20, desc="lift settles on its cables")
def _(r, i): return room(mix((thump(r, 55, .1, .4), 0, 0), (creak(r, .9, 30, bell_env(.9, .2), body=((160, 9, 4), (420, 7, 3))), .06, -7), (thump(r, 48, .07, .3), .42, -6)), "small", .4, .6)
# keypad
KEY = [(1336, 941), (1209, 697), (1336, 697), (1477, 697), (1209, 770), (1336, 770), (1477, 770), (1209, 852), (1336, 852), (1477, 852)]
@M("keypad_key", n=10, cls="device", dist=10, desc="security keypad, one clip per digit: keypad_key_1 = digit 1 ... _9 = 9, _10 = 0")
def _(r, i):
    a, b = KEY[(i + 1) % 10]; x = (sg.square(TAU * a * 1.5 * t_(.11)) + .6 * np.sin(TAU * b * 1.5 * t_(.11))) * adsr(.11, .002, .02, .8, .012); return mix((click2(r, 1500, .03, 380, .005), 0, -2), (speaker(x, "cam"), .012, -3))
@M("keypad_ok", cls="device", dist=16, src=["metalint|metal_button_press1"], desc="code accepted: rising pair + bolt")
def _(r, i): z = lambda f, s: speaker(sg.square(TAU * f * t_(s)) * adsr(s, .002, .02, .8, .02), "cam"); return mix((z(1865, .1), 0, -4), (z(2489, .22), .12, -4), (A("metalint", "metal_button_press1"), .36, 0), (A("breaker", "switch on"), .37, -3))
@M("keypad_error", cls="device", dist=16, desc="wrong code: three flat tones")
def _(r, i): z = lambda s: speaker(sg.square(TAU * 1175 * t_(s)) * adsr(s, .002, .02, .8, .01) + sg.square(TAU * 1245 * t_(s)) * .5, "cam"); return mix(*[(z(.12), k * .17, 0) for k in range(3)])
# keys, padlock, switches
@M("keys_jingle", n=3, cls="foley", dist=14, src=["more202|Key_Lock_Door", "metalwood|keys"], desc="key ring")
def _(r, i): return [lambda: A("metalwood", "keys_05"), lambda: A("metalwood", "keys_06"), lambda: A("more202", "Key_Lock_Door_08")][i]()
@M("key_unlock", cls="foley", dist=14, src=["more202|Key_Lock_Door"], desc="key in cylinder, bolt turns")
def _(r, i): return mix((A("more202", "Key_Lock_Door_01"), 0, 0), (A("doorlock", "UnlockDoor"), 1.35, -1))
@M("switch_click", n=3, cls="foley", dist=10, src=["lightsw|light_switch", "clicks10|click"], desc="wall light switch")
def _(r, i): return A(*[("lightsw", "turn_on"), ("lightsw", "turn_off"), ("clicks10", "click.5")][i])
# valves, steam
@M("valve_squeak", n=5, cls="foley", dist=16, src=["workshop|scrape", "pings|Marker #26"], desc="big rusty hand wheel, one pull each")
def _(r, i):
    s = r.uniform(.55, .95); v = bell_env(s, .35); f = r.uniform(480, 760); t = t_(s); fr = f * (1 + .35 * v + .04 * smooth_rand(s, r, 18)); w = np.zeros(len(t))
    for k, g in enumerate((1, .7, .5, .3, .2, .12)): w += g * np.sin(phase(fr * (k + 1)) + k)
    w *= v ** 1.2 * (.35 + .65 * smooth_rand(s, r, 45)); g = creak(r, s, 95, v, body=((520, 9, 5), (1300, 9, 4), (2600, 8, 3))); q = trim(S("workshop", ["scrape3", "scrape2", "scrape4", "scrape3", "scrape5"][i]), -30); k = int(len(q) * r.uniform(0, .35)); q = fit(warp(q[k:], (.6 + .5 * v)[: len(q) - k]), len(v)) * v ** .6
    return room(mix((norm(q), 0, 0), (norm(g), 0, -5), (norm(w), 0, -15), (sheet(r, 205, 30, .3, .3, .8), s * .85, -11), (thump(r, 90, .04, .2), s * .85, -10)), "corridor", .28, .7)
@M("valve_lock", cls="prop", dist=16, src=["metalwood|metal_hit"], desc="valve reaches its stop")
def _(r, i): return room(mix((sheet(r, 240, 30, .45, .5, 1.2), 0, 0), (A("metalwood", "metal_hit_04"), 0, -4), (thump(r, 80, .05, .25), 0, -3)), "corridor", .35, .9)
def hiss(r, sec, pr, bright=1.0):
    n = n_(sec); x = r.standard_normal(n); y = svf(x, 1500 + 6500 * pr * bright, .55, "bp") + .5 * svf(x, 500 + 1500 * pr, .7, "bp") + .5 * hp(x, 6000) * pr; return y * pr ** 1.2 * (.86 + .14 * smooth_rand(sec, r, 55))
@M("steam_burst", n=3, cls="impact", dist=28, src=["steam|Marker"], desc="steam jet from a broken joint")
def _(r, i): s = 1.9 + .4 * i; t = t_(s); p = np.minimum(1, t / .018) * np.exp(-t / (s * .3)) * (1 + .25 * np.sin(TAU * 11 * t) * np.exp(-t / .3)); x = norm(S("steam", f"Marker #{1 + i}")); return room(mix((norm(hiss(r, s, np.clip(p, 0, 1.3))), 0, 0), (x, 0, -3), (tick(r, 700, .006, 240), 0, -12)), "corridor", .3, 1.2)
@L("steam_loop", cls="machine", dist=18, desc="continuous leak (6 s)")
def _(r, i): s = 6; p = .55 + .18 * smooth_rand(s + 1, r, 3) ; return make_loop(hiss(r, s + 1, p), s, 1)
@M("steam_stop", cls="prop", dist=18, desc="leak closed: jet pinches off into drips")
def _(r, i): t = t_(1.0); p = np.maximum(0, 1 - t) ** 1.5 * .7; w = tone(1.0, 2900 + 2400 * t) * p * smooth_rand(1.0, r, 30); return room(mix((norm(hiss(r, 1.0, p)), 0, 0), (norm(w), 0, -20)), "corridor", .3, .8)
# vacuum robot
def vac(r, sec, load=0.0):
    n = n_(sec); return None
@L("vacuum_loop", cls="machine", dist=14, src=["house|vacuum"], desc="VoltHouse robot vacuum: BLDC fan whine, brush roll, wheels (6 s)")
def _(r, i):
    s = 6.0; f = per(412, s) * np.ones(n_(s)); t = t_(s); m = np.zeros(len(t)); w = .004 * np.sin(TAU * per(.5, s) * t)
    for k, g in ((1, 1), (2, .6), (3, .25), (4, .3), (7, .3), (14, .12)): m += g * np.sin(TAU * per(412 * k, s) * t + k * w * 40 + k)
    b = make_loop(bp(pink(s + 1, r), 500, 9000, 1) + .5 * bp(white(s + 1, r), 2500, 6000), s); br = .5 + .5 * np.sin(TAU * per(23, s) * t) ** 3; wh = np.zeros(len(t)); p = TAU * per(118, s) * t
    for k in range(1, 8): wh += np.sin(k * p + r.uniform(0, 6)) / k ** .8
    v = S("house", "vacuumcleaner01", 4, 4 + s + 1.4); v = norm(loop_fx(make_loop(pitch(v, 5) if len(pitch(v, 5)) >= n_(s + 1.2) else np.tile(pitch(v, 5), 2), s, 1.2), lambda q: hp(q, 250)))
    return .8 * v + norm(m) * .28 + norm(b) * (.72 + .28 * br) * .9 + norm(wh) * .22
@M("vacuum_bump", n=4, cls="foley", dist=16, src=["more202|Plastic"], desc="robot vacuum bumps a skirting board and re-plans")
def _(r, i): return mix((modal(strike(.2, r, .3, .3), np.array([260, 470, 820, 1500, 2300]) * r.uniform(.93, 1.07), [.02, .016, .012, .008, .006], [1, .8, .6, .4, .3]), 0, 0), (tick(r, 1900, .003, 500), .012, -8), (motor(trapz(.5, .08, .2, 90, 330), r, 7, 6, .4), .22, -13))
@M("vacuum_chirp", n=3, cls="device", dist=14, desc="robot vacuum voice chip: start / confused / dying")
def _(r, i): z = lambda f, s: fm(s, f, 1, .6, s * .4); return speaker([mix((z(880, .2), 0, 0), (z(1318, .4), .14, 0)), mix((z(1175, .2), 0, 0), (z(1109, .2), .16, 0), (z(1175, .3), .32, 0)), pitch(mix((z(1318, .25), 0, 0), (z(880, .3), .2, 0), (z(440, .7), .44, 0)), -3)][i], "toy")
# popcorn machine, claw machine live in m_toys; generic motor
@M("cctv_pan", n=2, cls="foley", dist=12, desc="security camera head turns")
def _(r, i): s = 1.1 + .4 * i; return mix((motor(trapz(s, .1, .15, 60, 210, r, .03), r, 11, 8, .5) * trapz(s, .05, .08, 0, 1), 0, 0), (tick(r, 900, .004, 260), s - .03, -4))
@M("trolley_roll", cls="foley", dist=16, src=["workshop|quiet scrape"], desc="one-shot, 2.5 s: mannequin trolley / shopping cart rolls by")
def _(r, i): s = 2.5; e = bell_env(s, .5); return room(mix((norm(S("workshop", "quiet scrape", .5, 3.0)) * e, 0, -3), (norm(cloud(s, r, lambda q: tick(q, q.uniform(1500, 3600), .004, 420), lambda t: 28, (.1, 1))) * e, 0, -7), (creak(r, s, 150, .3 + .7 * (np.sin(TAU * 1.6 * t_(s)) > .8), body=((2100, 9, 6),)) * e, 0, -16)), "corridor", .3, .8)

# ================================================================ names the door code asks for: door_<open|close|peek|slam|latch>_<kind>, door_lock, door_unlock, door_locked ...
def again(name, r, i=0): return REG[name]["fn"](r, i)

@K("door_close_exit", dist=30, cls="prop", src=["metalwood|metal_close", "more202|Key_Lock_Door_48"], desc="exit door pulled shut, crash bar springs back")
def _(r, i): return room(mix((again("door_close_metal", r, 0), 0, 0), (sheet(r, 130, 40, .2, .4, .6), .5, -7)), "corridor", .15, .6)
for _k, _s in (("wood", "shop"), ("metal", "corridor"), ("exit", "corridor")):
    def _f(r, i, k=_k, sp=_s):
        c = creak(r, 1.1, 40, (.14 + .3 * bell_env(1.1, .5)) * r.uniform(.8, 1.2), body=() if k == "wood" else ((330, 6, 4), (900, 5, 3))); return room(mix((A("doorlock", "DoorOpen"), 0, -9 if k == "wood" else -6), (c, .12, -9)), sp, .22, .5)
    K(f"door_peek_{_k}", n=2, cls="foley", dist=12, src=["creaky|creaky", "doorlock|DoorOpen"], desc=f"{_k} door eased open a hand's width")(_f)
    def _g(r, i, k=_k, sp=_s): return room(mix((vary(A("doorlock", "DoorLock"), r, 1.5), 0, 0), (thump(r, 90 if k == "wood" else 74, .03, .14), .004, -6)) if k == "wood" else mix((vary(A("more202", "Key_Lock_Door_48", .3), r, 1), 0, 0), (sheet(r, 120, 40, .12, .4, .4), 0, -10)), sp, .2, .5)
    K(f"door_latch_{_k}", n=2, cls="foley", dist=16, src=["doorlock|DoorLock", "more202|Key_Lock_Door_48"], desc=f"{_k} door: latch drops home")(_g)
@K("door_peek_glass", cls="foley", dist=12, src=["metalint|metal_button_press1"], desc="glass door eased open, seal lets go")
def _(r, i): return room(mix((pane(r, .5, [(0, .6)]), 0, -4), (A("metalint", "metal_button_press1"), 0, -8), (whoosh(r, .7, 200, 900, .4), .02, -8)), "atrium", .12, .6)
@K("door_peek_lift", cls="foley", dist=12, desc="lift doors forced apart a little")
def _(r, i): return room(mix((sheet(r, 100, 40, .15, .35, .5), 0, 0), (motor(trapz(.6, .1, .1, 60, 90, r), r, 9, 7, .9) * trapz(.6, .05, .1, 0, 1), .03, -10)), "corridor", .25, .5)
@K("door_slam_glass", cls="scare", dist=45, src=["more202|Key_Lock_Door_48", "glassbreak|glass"], desc="glass door hits its frame, whole panel shudders (does not break)")
def _(r, i): return room(mix((A("more202", "Key_Lock_Door_48", .3), 0, 0), (pane(r, 1.2, [(0, 1), (.05, .6), (.11, .35), (.19, .2)]), 0, 0), (thump(r, 60, .1, .5), 0, -1)), "atrium", .4, 2)
@K("door_slam_exit", cls="scare", dist=45, src=["metalwood|metal_slam"], desc="exit door slams, chain answers")
def _(r, i): return mix((again("door_slam_metal", r), 0, 0), (room(A("rpg80", "chain_01"), "corridor", .6, 1.2), .07, -10))
@K("door_slam_lift", cls="scare", dist=40, src=["metalwood|metal_close"], desc="lift doors crash shut")
def _(r, i): return room(mix((A("metalwood", "metal_close_01"), 0, 0), (sheet(r, 70, 70, .4, .4, 1.3), 0, -8), (sheet(r, 96, 50, .3, .4, 1), .06, -11), (thump(r, 55, .1, .5), 0, -1)), "corridor", .32, 1.5)
@K("door_slam_vent", cls="impact", dist=35, src=["metalwood|metal_sheet"], desc="vent grille slams")
def _(r, i): return room(mix((A("metalwood", "metal_sheet_05"), 0, 0), (sheet(r, 170, 50, .25, .5, .8), 0, -4)), "tunnel", .5, 1)
@K("door_lock", n=2, cls="foley", dist=16, src=["more202|Key_Lock", "doorlock|DoorLock"], desc="bolt thrown")
def _(r, i): return room(mix((vary(A("doorlock", "DoorLock"), r, 1), 0, 0), (tick(r, 1300, .006, 240, .1), .02, -6)), "small", .2, .25)
@K("door_unlock", n=2, cls="foley", dist=16, src=["doorlock|UnlockDoor"], desc="lock released")
def _(r, i): return room(vary(A("doorlock", "UnlockDoor"), r, 1), "small", .2, .25)
@K("door_locked", n=3, cls="prop", dist=18, src=["doorlock|LockedDoorHandleJiggle"], desc="any locked door: handle works, door does not")
def _(r, i): x = vary(A("doorlock", "LockedDoorHandleJiggle"), r, 1.6, 2); return room(mix((x, 0, 0), (thump(r, 92, .03, .15), .2, -7), (thump(r, 86, .03, .15), .5 + .05 * i, -8)), "shop", .2, .4)
@K("door_curtain", n=3, cls="foley", dist=12, src=["more202|Cloth"], desc="curtain drawn on rings (doorway, fitting room, photo booth)")
def _(r, i): return again("curtain_open" if i % 2 == 0 else "curtain_close", r, 0)
@K("curtain_soft", n=2, cls="stepsoft", dist=9, src=["more202|Cloth"], desc="curtain touched and let go")
def _(r, i): s = .9; return norm(fur(r, s, bell_env(s, .3) ** 1.4, .9)) + .12 * fit(REG["cloth_move"]["fn"](r, i) if "cloth_move" in REG else np.zeros(1), n_(s))
@K("door_push_bar", n=3, cls="prop", dist=22, src=["metalwood|metal_sheet", "rpg80|chain"], desc="Danny pushes the emergency bar; it does not open")
def _(r, i): return again("door_locked_exit", r, i)
@K("door_far", n=2, cls="foley", dist=40, src=["metalwood|metal_close"], desc="a door closes somewhere else in the building")
def _(r, i): return room(lp(again(["door_close_metal", "door_close_wood"][i], r, 0), 1500), "corridor", 1.1, 2, dry=.25)
@K("door_house", cls="foley", dim="2D", dist=0, src=["kenney_rpg|doorOpen", "kenney_rpg|doorClose", "more202|Key_Lock"], desc="home: key, front door opens, closes again (3 s)")
def _(r, i): return room(mix((A("doorlock", "UnlockDoor"), 0, -5), (A("kenney_rpg", "doorOpen_2"), .75, -2), (creak(r, .9, 40, .25 + .4 * bell_env(.9, .4)), .9, -17), (A("kenney_rpg", "doorClose_3"), 2.2, 0), (thump(r, 68, .05, .25), 2.25, -7)), "small", .35, .6)
@K("shutter_stop", n=2, cls="prop", dist=32, src=["metalwood|metal_sheet"], desc="shutter reaches its end stop")
def _(r, i): return room(mix((A("metalwood", "metal_sheet_04"), 0, 0), (sheet(r, 110, 60, .25, .35, .9), 0, -3), (thump(r, 70, .05, .25), 0, -4)), "atrium", .3, 1.4)
