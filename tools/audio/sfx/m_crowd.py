"""People: 1996 applause, the happy mall, kids, PA. Applause is the scariest sound of the game; first heard as a happy one."""
from mat import *
G = "Crowd, applause & PA"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 45); k.setdefault("cls", "scare"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 45); k.setdefault("cls", "crowd"); return loop(name, **k)
HALL = ["applause_hall|applause"]
def hall(a, b): return S("applause_hall", "applause", a, b, st=True)
def studio(x, wet=.35, tail=1.0): return room(x, "shop", wet, tail, st=True)
@K("clap_single", n=6, cls="prop", dist=35, desc="one pair of porcelain-cold hands, one clap (also Peeky's attention clap)", src=["misc58|Hand_Clap"])
def _(r, i): P = dict(f=820 + 60 * i, q=1.6, tau=.011, flat=.8); return room(sat(1.4 * norm(mix((norm(clap(r, P)), 0, -5), (vary(A("misc58", f"Hand_Clap_0{1 + i % 3}"), r, 1.5), .0005, 0), (porc_hit(r, 1.1, .8, 1.5, .15), .0005, -15))), 2.2), "atrium", .16, 1.6)
@K("applause_small", dim="2D", dist=0, cls="crowd1", src=HALL, desc="polite 1996 studio applause, a dozen people, 4 s")
def _(r, i):
    s = 4.2; x = cluster(s, r, 20, lambda k: (r.uniform(0, .5), r.uniform(2.6, 4.0)), spread=.8); return studio(mix((norm(x), 0, -4), (norm(hall(24, 24 + s)) * seg(s, [(0, 0), (.3, .8), (2.8, .6), (s, 0)])[:, None], 0, 0)), .4)
@K("applause_big", dim="2D", dist=0, cls="crowd1", src=HALL, desc="full, happy, warm applause with a swell, 8 s")
def _(r, i):
    s = 8.0; near = cluster(s, r, 34, lambda k: (r.exponential(.35), s - r.exponential(1.6) - .3)); h = norm(hall(4, 4 + s)); e = seg(s, [(0, 0), (.6, .8), (2.2, 1), (5.5, .8), (s, 0)])[:, None]; return studio(mix((h * e, 0, 0), (norm(near) * e ** .5, 0, -6)), .25, 1.2)
@L("applause_endless_loop", dim="2D", dist=0, src=HALL, desc="applause that never ends (12 s, no dynamics on purpose)")
def _(r, i):
    s = 12.0; h = make_loop(hall(6, 6 + s + 2.5), s, 2.4); near = np.zeros((n_(s), 2)); c = cluster(s + 1, r, 26); near = make_loop(c, s, .9); g = comp(norm(h), -22, 4, 60, 400); return norm(g) + .38 * norm(near)
@K("applause_wrong", dim="2D", dist=0, cls="crowd1", src=HALL, desc="signature: happy applause slides into perfect unison, slows, drops in pitch, becomes porcelain; ends on one pair of hands (14 s)")
def _(r, i):
    s = 14.0; t = t_(s); rate = lambda q: float(np.interp(q, [0, 4, 9, 12.5, 14], [3.8, 3.3, 2.1, 1.25, 1.0])); sync = lambda q: float(np.clip((q - 2.0) / 4.5, 0, 1) ** 1.4)
    c = cluster(s, r, 46, lambda k: (0, s if k < 5 else np.interp(k, [5, 46], [12.2, 7.5]) + r.uniform(-.6, .6)), sync, rate); h = norm(hall(5, 5 + s + 5)); rt = np.interp(t, [0, 3, 10], [1, 1, .52]); h = fit(warp(h, rt), n_(s)) * np.interp(t, [0, 2, 7, 10], [1, 1, .35, 0])[:, None]
    p = np.zeros((n_(s), 2)); q = beat_time(rate, 0) ; B = [0.0]
    while B[-1] < s - .3: B.append(B[-1] + 1 / rate(B[-1]))
    for b in B:
        if b > 5.5: add(p, pan(porc_hit(r, 1.0, .8, 1.2, .25), r.uniform(-.3, .3)), b, .75 * np.clip((b - 5.5) / 5, 0, 1))
    dark = np.interp(t, [0, 3, 11], [15000, 14000, 2600]); c = np.stack([svf(c[:, k], dark) for k in (0, 1)], 1); y = studio(mix((norm(c), 0, 0), (h, 0, 3), (p, 0, -5)), .3, 2.0); w = room(mix((norm(c) * np.interp(t, [0, 7, 14], [0, .4, 1.2])[:, None], 0, 0), (p, 0, -4)), "atrium", .8, 2.5, st=True, dry=0); return mix((y, 0, 0), (w, 0, -3))
@K("applause_to_one", dim="2D", dist=0, cls="crowd1", src=HALL, desc="cold open: applause thins until a single slow pair remains (10 s)")
def _(r, i):
    s = 10.0; N = 40; c = cluster(s, r, N, lambda k: (0, s - .4 if k == 0 else 1.0 + 6.4 * (1 - (k / N)) ** 1.5 + r.uniform(-.3, .3))); h = norm(hall(8, 8 + s)) * seg(s, [(0, 1), (1.5, .7), (4.5, .06), (6, 0), (s, 0)])[:, None]; return mix((studio(mix((c, 0, 3), (norm(h), 0, 2)), .25, 1.4), 0, 0), (room(c * np.interp(t_(s), [0, 6, s], [0, .3, 1.4])[:, None], "atrium", .8, 2.5, st=True, dry=0), 0, 0))
@K("applause_cut", dim="2D", dist=0, cls="crowd1", src=HALL, desc="applause that stops dead as if someone lifted the needle, room tail only (3 s)")
def _(r, i): s = 1.9; return room(mix((norm(hall(9, 9 + s)), 0, 0), (norm(cluster(s, r, 26)), 0, -5)), "atrium", .5, 2, st=True)
def talk(key, p, a, b, rev=False): x = S(key, p, a, b); return norm(x[::-1] if rev else x)
def walla(r, s, layers=9, st=True):
    """crowd murmur: many offset, pitch-shifted, reversed copies of CC0 chatter in the atrium"""
    o = np.zeros((n_(s + 2), 2)); src = [("crowdshout", "crowd", 27.3)] * 2 + [("kids", "children", 8.0)]
    for k in range(layers):
        key, p, L_ = src[k % 3]; x = S(key, p); x = np.concatenate([x, x if key == "kids" else x[::-1]]); x = np.roll(x, int(r.integers(len(x)))); x = pitch(np.tile(x, 3), r.uniform(-2.5, 1.0))[:n_(s + 2)]; g = r.uniform(.4, 1) * (.18 if key == "kids" else 1); x = comp(norm(hp(x, 180)), -24, 2.5); x = lp(x, r.uniform(1800, 5200), 1); o += pan(x, r.uniform(-1, 1)) * g
    return o
@L("crowd_walla_loop", dim="2D", dist=0, cls="crowd", src=["crowdshout|crowd", "kids|children"], desc="happy mall murmur, daytime (20 s)")
def _(r, i): s = 20.0; return loop_room(make_loop(walla(r, s), s, 1.8), "atrium", 1.0, dry=.35)
@K("crowd_laugh", n=2, dim="2D", dist=0, cls="crowd1", src=["giggle_group|group", "crowdshout|crowd"], desc="1996 audience laughs at the doll (1 warm, 2 the same laugh a little too long)")
def _(r, i):
    x = S("giggle_group", "group"); s = len(x) / SR; L_ = [(0, 0, 0), (-2, .12, -2), (2, .2, -3), (-4, .3, -3), (4, .07, -6), (-1, .45, -4), (1, .6, -5)]; o = [(pan(norm(pitch(x, a + r.uniform(-.4, .4))), r.uniform(-.9, .9)), b, g) for a, b, g in L_]; y = mix(*o); w = walla(r, 3, 5)[:len(y)]; y = mix((y, 0, 0), (norm(w) * seg(len(w) / SR, [(0, .2), (1, 1), (len(w) / SR, 0)])[:, None], 0, -11))
    if i: y = warp(np.concatenate([y[:n_(3.5)], y[n_(1.5):]]), np.linspace(1.0, .78, int((len(y) + n_(2)) * 1.08)))
    return studio(fades(y, .02, 1), .35, 1)
@K("crowd_gasp", dim="2D", dist=0, cls="crowd1", src=["femvoice|healed3", "crowdshout|crowd"], desc="audience draws one breath together (then nothing)")
def _(r, i):
    o = []; 
    for k in range(26): d = r.uniform(.32, .6); t = t_(d); e = (t / d) ** .7 * np.minimum(1, (d - t) / .05); f = r.uniform(.85, 1.35); x = formants(r.standard_normal(len(t)), (650 * f, 1350 * f, 2600 * f, 3700), (180, 220, 300, 400), (1, .9, .7, .5)); o.append((pan(norm(x * e), r.uniform(-1, 1)), r.uniform(0, .22), r.uniform(-9, 0)))
    return studio(mix(*o), .4, .9)
@K("crowd_aww", dim="2D", dist=0, cls="crowd1", desc="audience 'aww' (used once, chapter 3 tape 2)")
def _(r, i):
    s = 1.8; o = []
    for k in range(18):
        f0 = r.choice([r.uniform(110, 165), r.uniform(190, 290)]); t = t_(s); d = r.uniform(1.0, 1.5); f = f0 * (1.12 - .25 * np.clip(t / d, 0, 1) + .05 * np.sin(np.pi * np.clip(t / .5, 0, 1))) * (1 + .012 * (smooth_rand(s, r, 6) - .5)); e = np.interp(t, [0, .12, d * .6, d, s], [0, 1, .7, 0, 0]); sc = 1.0 if f0 < 170 else 1.17; v = formants(glottis(f, r, .012, .08) + .03 * r.standard_normal(len(t)), vowel_path([(0, "a"), (.5, "o"), (1.2, "u")], s), scale=sc * r.uniform(.96, 1.05)); o.append((pan(norm(v * e), r.uniform(-1, 1)), r.uniform(0, .2), r.uniform(-7, 0)))
    return studio(mix(*o), .5, 1)
@K("kids_far", n=2, dist=40, cls="prop", src=["kids|children"], desc="children somewhere in the mall (day: real; night: the same clip, further away)")
def _(r, i): x = S("kids", "children", 0 if i == 0 else 3.5, 4 if i == 0 else 8); return room(lp(x, [6000, 1700][i], 2), "atrium", [.5, 1.2][i], 2.4, dry=[1, .25][i])
# ---------------------------------------------------------------- PA
@K("pa_chime", dim="2D", dist=0, cls="crowd1", desc="Merryfield PA chime: the four notes (E C A G) on tubular bells, horn speakers, atrium")
def _(r, i): return room(lp(mix(*[(norm(speaker(bellt(2.6, hz(m), r, 1.0, .8), "pa")), b * BEAT, -1.2 * k) for k, (b, d, m) in enumerate(SMILE[:4])]), 4500), "atrium", .7, 2.5, st=True, dry=.7)
@K("pa_chime_wrong", dim="2D", dist=0, cls="crowd1", desc="the chime at night: tape-slow, three notes; the fourth never comes, the third bends down")
def _(r, i):
    x = mix(*[(norm(speaker(bellt(3.6, hz(m - 3) * (1 + .004 * d), r, 1.4, .6), "pa")), b * .86, -1.2 * k) for k, (b, d, m) in enumerate(SMILE[:3])]); n = len(x); x = warp(x, np.interp(np.arange(n), [0, n * .55, n], [1, 1, .72])); return room(lp(tape(x, r, .02, .004), 3200), "atrium", 1.0, 3, st=True, dry=.45)
@K("pa_click", n=2, dim="2D", dist=0, cls="device", src=["clicks10|click"], desc="PA microphone keyed: click + hum opens")
def _(r, i): return room(speaker(mix((tick(r, 900, .008, 240, .1), 0, 0), (sum(np.sin(TAU * 120 * k * t_(.5)) / k for k in (1, 2, 3, 4)) * np.exp(-t_(.5) / .15), .01, -12), (bp(r.standard_normal(n_(.5)), 500, 4000) * np.exp(-t_(.5) / .2), 0, -16)), "pa"), "atrium", .6, 1.5, st=True)
@K("pa_feedback", dim="2D", dist=0, cls="crowd1", desc="microphone feedback howl, 2 s")
def _(r, i): s = 1.9; t = t_(s); e = np.interp(t, [0, .5, 1.5, 1.62, s], [0, .5, 1, 0, 0]); f = 1475 * (1 + .012 * np.sin(TAU * .8 * t)); return room(speaker(sat((tone(s, f) + .3 * tone(s, 2 * f + 3)) * e * 1.4, 1.5) + .02 * r.standard_normal(len(t)) * e, "pa"), "atrium", .6, 2, st=True)
@L("pa_dead_air_loop", dim="2D", dist=0, cls="quietloop", desc="open PA line with nobody speaking (6 s)")
def _(r, i): s = 6; x = make_loop(pink(s + 1, r), s); h = sum(np.sin(TAU * 120 * k * t_(s) + k) / k ** .8 for k in (1, 2, 3, 5, 7)); return loop_room(loop_fx(.5 * norm(x) + .25 * norm(h), lambda q: speaker(q, "pa")), "atrium", .7)

# ---------------------------------------------------------------- names used by the story / co-op code
@L("applause_loop", dim="3D", dist=40, src=HALL, desc="happy studio applause bed (cold open): warm, with whistles of air and life (14 s)")
def _(r, i):
    s = 14.0; h = make_loop(hall(3, 3 + s + 2.5), s, 2.4); n = make_loop(cluster(s + 1, r, 24), s, .9); w = make_loop(walla(r, s + 1, 5), s, 1.2); return mono(norm(h) * (.85 + .3 * smooth_rand(s, r, .5, loop=True)[:, None]) + .3 * norm(n) + .16 * norm(w))
@K("applause_far", n=2, cls="prop", dim="2D", dist=0, src=HALL, desc="applause from somewhere that has no audience (5 s)")
def _(r, i): s = 4.5; return room(lp(norm(hall(10 + 6 * i, 10 + 6 * i + s)) * np.sin(np.pi * t_(s) / s)[:, None] ** 1.2, 1500 - 400 * i, 2), "atrium", 1.0, 2.5, st=True, dry=.25)
@K("crowd_cheer", n=2, dist=40, cls="crowd1", src=HALL + ["crowdshout|crowd", "femvoice|"], desc="audience cheers: applause jump + voices (4 s)")
def _(r, i):
    s = 3.6; e = seg(s, [(0, 0), (.18, 1), (1.4, .8), (s, 0)]); w = fit(mono(walla(r, s, 9)), n_(s)); o = []
    for k in range(16): f0 = r.choice([r.uniform(150, 210), r.uniform(260, 390)]); d = r.uniform(.6, 1.5); t = t_(d); f = f0 * (1 + .35 * np.sin(np.pi * np.minimum(1, t / d * 1.2))) * (1 + .012 * smooth_rand(d, r, 9, -1, 1)); v = formants(glottis(f, r, .02, .1) + .06 * r.standard_normal(len(t)), vowel_path([(0, "u"), (.25, "a"), (d, "o")], d), scale=1.0 if f0 < 220 else 1.17); o.append((norm(v) * np.sin(np.pi * t / d) ** .6, r.uniform(0, .9), r.uniform(-9, 0)))
    return studio_m(mix((mono(norm(hall(5 + 5 * i, 5 + 5 * i + s))) * e, 0, 0), (norm(w) * e, 0, -5), (norm(mix(*o)), .05, -8), (norm(fit(mono(cluster(s, r, 22)), n_(s))) * e, 0, -8)))
def studio_m(x): return room(x, "shop", .35, 1.0)
@K("clap_one", dim="2D", dist=0, cls="device", src=["misc58|Hand_Clap"], desc="menu clap: the attention clap, dry and close")
def _(r, i): return room(mix((norm(A("misc58", "Hand_Clap_02")), 0, 0), (norm(clap(r, dict(f=760, q=1.5, tau=.012, flat=.9))), 0, -2)), "shop", .28, .8, st=True)
@L("clap_table_loop", dist=20, cls="loop", src=HALL, desc="food court tables clap along in rhythm while he eats (112.5 bpm, 8 beats)")
def _(r, i):
    s = 8 * BEAT; o = np.zeros(n_(s)); P = [person(r) for _ in range(11)]
    for b in range(8):
        for q in P:
            if r.random() < .12: continue
            c = norm(clap(r, q)); k = (int((b * BEAT + .06 + r.normal(0, .022)) * SR) + np.arange(len(c))) % len(o); np.add.at(o, k, c * r.uniform(.3, 1))
    w = make_loop(mono(walla(r, s + 1, 5)), s, .8); return loop_room(norm(o) + .13 * norm(w), "shop", .4, st=False)
@K("pa_answer", dist=50, cls="prop", desc="second playthrough: the PA answers with his own breath and one chime note")
def _(r, i): import m_human; return room(speaker(mix((m_human.breath(r, 1.1, "in", .9), 0, -3), (bellt(2.4, hz(76), r, .9, .5), 1.2, 0), (bp(r.standard_normal(n_(2.4)), 400, 3500) * .05, 0, -10)), "pa"), "atrium", .8, 2.4, dry=.6)
@K("monkey_clap", n=4, cls="prop", dist=24, src=["pans|", "more202|Kitchen_10"], desc="cymbal monkey: one tin cymbal hit + spring arm")
def _(r, i): f = np.sort(r.uniform(1900, 9500, 34)); return room(mix((modal(strike(.7, r, .9, .5), f, .10 * (f / 1900) ** -.5 * r.uniform(.4, 1, 34), r.uniform(.3, 1, 34)), 0, 0), (hp(r.standard_normal(n_(.12)), 3500) * np.exp(-t_(.12) / .02), 0, -7), (tick(r, 1500, .003, 520), -.0, -7)), "shop", .22, .5)
@L("monkey_loop", cls="loop", dist=24, desc="cymbal monkey running: arms, gears, cymbals at 5 Hz (4 s)")
def _(r, i):
    import m_toys; s = 4.0; g = make_loop(m_toys.gears(r, s + 1, 15, 1.1), s, .2); o = np.zeros(n_(s))
    for k in range(20): x = REG["monkey_clap"]["fn"](r, 0); q = (int(k * .2 * SR) + np.arange(len(x))) % len(o); np.add.at(o, q, x * r.uniform(.6, 1))
    return norm(o) + .25 * g
@K("monkey_laugh", n=2, cls="prop", dist=26, src=["giggle_group|group"], desc="toy laugh box: rubber-disc laughter, too fast, too small")
def _(r, i): x = norm(S("giggle_group", "group", .2 + 2 * i, 2.2 + 2 * i)); return room(speaker(np.round(pitch(x, 9) * 40) / 40 + .02 * r.standard_normal(len(pitch(x, 9))), "toy"), "shop", .2, .4)
