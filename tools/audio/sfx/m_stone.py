"""Chapel, candles, stone, water, glass floor."""
from mat import *
G = "Chapel, stone, glass & water"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 24); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 18); k.setdefault("cls", "loop"); return loop(name, **k)
B = lambda p: A("breaking", p)
def flame(r, s, loop_=True):
    n = brown(s + 1, r); f = lp(r.standard_normal(n_(s + 1)), 12); f = 1 + .5 * f / f.std(); y = bp(n, 60, 700, 1) * np.maximum(0, f); c = dust(r, s + 1, 6, (1500, 6000), .0012); y = norm(y) + .10 * norm(c); return make_loop(y, s) if loop_ else y[:n_(s)]
@K("candle_light", n=3, cls="foley", dist=10, src=["laleksic|match", "zippo|"], desc="match struck, flame catches the wick")
def _(r, i): m = norm(sat(vary(A("laleksic", "match"), r, 2) * 3, 1.5)); m = m * np.minimum(1, .25 + np.arange(len(m)) / n_(.12)); return room(mix((m, 0, 0), (flame(r, .8, False) * seg(.8, [(0, 0), (.1, 1), (.8, 0)]), .35, -10)), "chapel", .22, 1.6)
@K("candle_out", n=3, cls="foley", dist=12, desc="candle blown / snuffed out: puff, wick hiss")
def _(r, i): s = .38; t = t_(s); return room(mix((norm(lp(pink(s, r), 1500) * np.exp(-((t - .08) / .06) ** 2)), 0, 0), (norm(hp(r.standard_normal(n_(.7)), 5000) * np.exp(-t_(.7) / .16)), .14, -17)), "chapel", .3, 1.8)
@K("candles_out_all", cls="impact", dist=45, dim="2D", desc="every candle in the chapel dies in one breath, front to back (1.5 s)")
def _(r, i): return room(mix(*[(pan(REG["candle_out"]["fn"](r, 0), r.uniform(-1, 1)), .03 + .9 * (k / 24) ** 1.3 + r.uniform(0, .05), -r.uniform(0, 8)) for k in range(24)], (pan(norm(svf(pink(1.4, r), 300 + 1500 * np.sin(np.pi * t_(1.4) / 1.4), .7, "bp") * np.sin(np.pi * t_(1.4) / 1.4) ** 2), 0), 0, -5)), "chapel", .4, 3, st=True)
@L("candle_loop", cls="quietloop", dist=5, desc="candle flame flutter with tiny wax ticks (6 s)")
def _(r, i): return flame(r, 6.0)
@L("cross_drone_loop", cls="mind", dist=26, desc="the cross room: iron cross bowed by the air, two beating low partials and a distant choir-like formant (16 s)")
def _(r, i):
    s = 16.0; t = t_(s); y = np.zeros(len(t))
    for k, (f, a) in enumerate(((55, 1), (55.375, .8), (82.5, .5), (110.25, .35), (116.6, .22), (164.9, .16), (220.6, .10), (233.1, .07))): y += a * np.sin(TAU * per(f, s) * t + r.uniform(0, 6)) * (.65 + .35 * np.sin(TAU * per(.0625 * (1 + k % 3), s) * t + k))
    b = loop_fx(r.standard_normal(len(t)), lambda q: modal(q * .02, [331, 497, 742, 1108, 1661], [.5, .4, .35, .25, .2], [1, .7, .5, .3, .2])) * (.5 + .5 * np.sin(TAU * per(.125, s) * t)); v = np.zeros(len(t))
    for f0 in (146.8, 155.6, 220.0): v += make_loop(formants(glottis(np.full(n_(s + 2), f0) * (1 + .008 * np.sin(TAU * 4.7 * t_(s + 2) + f0)), r, .006, .03) + .05 * r.standard_normal(n_(s + 2)), (380, 780, 2500, 3300), (90, 120, 250, 300), (1, .5, .1, .05)), s, 1.8)
    return loop_room(norm(sat(y, 1.2)) + .35 * norm(b) + .22 * norm(v), "chapel", .6, dry=.8, hpf=60)
@K("cross_turn", cls="impact", dist=35, src=["stonedoor|stone_door", "scrapes|"], desc="the cross turns over by itself: iron on stone, a slow half circle, a knock (3 s)")
def _(r, i):
    s = 2.6; e = np.sin(np.pi * t_(s) / s) ** .6; x = pitch(S("stonedoor", "stone_door"), -4); x = fit(np.tile(x, 3), n_(s)) * e; ir_ = modal(strike(1.6, r, .6, .4), [212, 318, 547, 881, 1290, 2100], [.35, .3, .22, .16, .1, .06], [1, .8, .7, .5, .35, .25]); return room(mix((norm(x), 0, -2), (norm(friction(s, r, .2 * e + .01, .9, 212, 40, .3)) * e, 0, -9), (ir_, s - .05, -1), (thump(r, 60, .08, .4), s - .05, 0)), "chapel", .5, 3)
@K("stone_slide", n=2, cls="impact", dist=32, src=["stonedoor|stone_door", "laleksic|grind_stone", "boulder|move"], desc="stone slab / altar slides open")
def _(r, i): s = 2.2 + .5 * i; e = seg(s, [(0, 0), (.15, 1), (s - .25, .85), (s, 0)]) * (.7 + .4 * smooth_rand(s, r, 9)); a = np.tile(S("stonedoor", "stone_door", .1, 1.4), 4)[:n_(s)]; b = np.tile(pitch(S("laleksic", "grind_stone"), -8), 4)[:n_(s)]; return room(mix((norm(fit(a, n_(s)) * e), 0, 0), (norm(fit(b, n_(s)) * e), 0, -6), (lp(brown(s, r), 140) * e / 1.0, 0, -8), (thump(r, 48, .1, .5), s - .12, -1), (B("rock_falling_01"), s - .1, -10)), "chapel", .4, 2)
@K("stone_crumble", n=3, cls="prop", dist=20, src=["breaking|rock_falling"], desc="mortar and grit fall")
def _(r, i): return room(mix((B(f"rock_falling_0{1 + 2 * i}"), 0, 0), (B(f"rock_falling_0{2 + 2 * i}"), .22, -4), (dust(r, 1.2, 70, (2500, 9000), .0009, lambda t: np.exp(-t / .3)), .05, -14)), "chapel", .3, 1.4)
@K("drip", n=6, cls="foley", dist=14, desc="water drop into a puddle / basin")
def _(r, i):
    s = .22; t = t_(s); f = r.uniform(620, 1500); y = np.zeros(n_(s)); add(y, r.standard_normal(60) * np.hanning(60), 0, .5)
    for k in range(int(r.integers(1, 3))): d = .012 + .03 * k + r.uniform(0, .012); u = t_(s - d); add(y, np.sin(phase(f * (1 + .25 * k) * (1 + 2.2 * u))) * np.exp(-u / r.uniform(.006, .013)) * np.minimum(1, u / .002), d, 1 - .4 * k)
    return room(mix((y, 0, 0), (norm(hp(r.standard_normal(n_(.03)), 1500) * np.exp(-t_(.03) / .004)), 0, -12)), "tunnel", .2, .8)
# ---------------------------------------------------------------- glass
def crack(r, big=1.0):
    """stress crack: a burst train of tiny fractures racing across the pane (accelerating), pane answers"""
    y = np.zeros(n_(.7 + .3 * big)); t = 0; dt = r.uniform(.012, .025)
    while t < .28 * big: add(y, strike(.02, r, .97, 1.2), t, r.uniform(.25, 1)); t += dt * r.exponential(1); dt *= .93; dt = max(.0012, dt)
    f, d, a = glass_modes(r, 240 / big, 30, .10); return norm(norm(hp(y, 1500)) + .8 * norm(modal(y, f, d, a)))
@K("glass_crack", n=6, cls="impact", dist=40, src=["breaking|glass_hit", "glassbreak|glass_breaking"], desc="one running crack in the glass floor / shop window")
def _(r, i):
    import m_mech; return room(mix((crack(r, 1 + .3 * (i % 3)), 0, 0), (B("glass_hit_01" if i % 2 else "glass_hit_02"), 0, -4), (vary(S("glassbreak", "glass_breaking", 0, .16), r, 3), .002, -5), (m_mech.pane(r, .8, [(0, 1)], 62), 0, -2)), "atrium", .3, 1.8)
@K("glass_stress", n=4, cls="prop", dist=30, src=["creaky|creaky"], desc="glass floor groans under weight before it cracks: low bow + tick")
def _(r, i):
    import m_mech; s = 1.3; v = np.sin(np.pi * t_(s) / s) * (.35 + .8 * smooth_rand(s, r, 6)); g = fit(pitch(np.pad(m_mech.creak(r, s, 30, v), (0, n_(1.0))), 5 + 2 * i), n_(s)); return room(mix((norm(peq(peq(hp(g, 500), 2300, 7, 2), 5200, 5, 2) + .35 * norm(hp(r.standard_normal(n_(s)) * v ** 2, 3500))), 0, -4), (norm(lp(hp(brown(s, r), 45), 140) * v), 0, -6), *[(crack(r, .25), r.uniform(.15, 1.1), -r.uniform(3, 13)) for _ in range(9)], (crack(r, .4), r.uniform(.6, .9), 0)), "atrium", .16, 1.5)
@K("glass_shatter", cls="climax", dist=60, src=["breaking|glass", "glassbreak|glass_breaking", "wood35|"], desc="the big atrium glass floor lets go: crack, boom, two storeys of falling glass (5 s). Stops the music")
def _(r, i):
    s = 5.0; o = []; bank = [B(f"glass_breaking_0{k}") for k in range(1, 7)] + [A("glassbreak", "glass_breaking")] + [B(f"glass_falling_0{k}") for k in range(1, 5)]
    for k in range(9): o.append((pan(vary(bank[k % 7], r, 5), r.uniform(-.8, .8)), r.uniform(0, .10), -r.uniform(0, 5)))
    for k in range(70): a = .55 + r.exponential(.62); o.append((pan(vary(bank[int(r.integers(1, 11))], r, 7), r.uniform(-1, 1)), min(a, 4), -4 - 7 * (a - .5) - r.uniform(0, 7)))
    sh = np.stack([cloud(s, r, lambda q: modal(strike(.12, q, .97, .2), np.array([1, 1.7, 2.6]) * q.uniform(2300, 6500), [.025, .015, .01], [1, .7, .5]), lambda t: 260 * np.exp(-((t - .75) / .45) ** 2) + 90 * np.exp(-t / .9), (.02, .6)) for _ in range(2)], 1); boom = mix((thump(r, 38, .22, 1.2, 1, .4), .52, 2), (thump(r, 52, .12, .8, 1, .4), 0, 0), (norm(lp(brown(1.6, r), 170) * np.exp(-t_(1.6) / .4)), .5, -2)); y = room(mix((pan(crack(r, 1.4), 0), 0, -1), *o, (norm(sh), 0, -5), (pan(boom, 0), 0, 4)), "atrium", .3, 3, st=True, hpf=120); y = norm(y); return np.tanh(y * 2.6) / np.tanh(2.6)          # pressed together: everything at once, not a pretty tinkle
@K("glass_debris", n=4, cls="foley", dist=18, src=["breaking|glass_falling"], desc="late shards slide and settle")
def _(r, i): return room(mix((B(f"glass_falling_0{1 + i}"), 0, 0), (vary(B("glass_falling_04"), r, 5), .3, -8), (dust(r, .8, 25, (3500, 9000), .003), .05, -14)), "atrium", .25, 1.2)
@K("glass_break_small", n=3, cls="impact", dist=30, src=["glassbreak|glass_breaking", "breaking|glass"], desc="small pane / bottle / picture frame breaks")
def _(r, i): return room(mix((vary([A("glassbreak", "glass_breaking"), B("glass_breaking_01"), B("glass_breaking_06")][i], r, 1), 0, 0), (B(f"glass_falling_0{1 + i}"), .25, -7)), "shop", .22, .6)
@K("water_splash", n=2, cls="prop", dist=18, src=["water40|splash"], desc="step into standing water (depot)")
def _(r, i): return room(vary(A("water40", "splash_0"), r, 3), "tunnel", .3, .8)
