"""People: 1996 applause, the happy mall, kids, PA. Applause is the scariest sound of the game; first heard as a happy one."""
from mat import *
G = "Crowd, applause & PA"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 45); k.setdefault("cls", "scare"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 45); k.setdefault("cls", "crowd"); return loop(name, **k)
HALL = ["applause_hall|applause"]
def hall(a, b): return S("applause_hall", "applause", a, b, st=True)
def studio(x, wet=.35, tail=1.0): return room(x, "shop", wet, tail, st=True)
@K("clap_single", n=6, cls="prop", dist=35, desc="one pair of porcelain-cold hands, one clap (also Peeky's attention clap)", src=["misc58|Hand_Clap"])
def _(r, i): P = dict(f=820 + 60 * i, q=1.6, tau=.011, flat=.8); return room(mix((norm(clap(r, P)), 0, 0), (norm(A("misc58", "Hand_Clap_02")), .0005, -5), (porc_hit(r, 1.1, .8, 1.5, .15), .0005, -12)), "atrium", .4, 2)
@K("applause_small", dim="2D", dist=0, cls="crowd1", src=HALL, desc="polite 1996 studio applause, a dozen people, 4 s")
def _(r, i):
    s = 4.2; x = cluster(s, r, 13, lambda k: (r.uniform(0, .5), r.uniform(2.6, 4.0)), spread=.8); return studio(mix((norm(x), 0, 0), (hall(24, 24 + s) * seg(s, [(0, 0), (.5, .6), (2.6, .5), (s, 0)])[:, None], 0, -13)), .4)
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
    dark = np.interp(t, [0, 3, 11], [15000, 14000, 2600]); c = np.stack([svf(c[:, k], dark) for k in (0, 1)], 1); y = studio(mix((norm(c), 0, 0), (h, 0, -2), (p, 0, -5)), .3, 2.0); w = room(mix((norm(c) * np.interp(t, [0, 7, 14], [0, .4, 1.2])[:, None], 0, 0), (p, 0, -4)), "atrium", .8, 2.5, st=True, dry=0); return mix((y, 0, 0), (w, 0, -3))
@K("applause_to_one", dim="2D", dist=0, cls="crowd1", src=HALL, desc="cold open: applause thins until a single slow pair remains (10 s)")
def _(r, i):
    s = 10.0; N = 40; c = cluster(s, r, N, lambda k: (0, s - .4 if k == 0 else 1.0 + 6.4 * (1 - (k / N)) ** 1.5 + r.uniform(-.3, .3))); h = norm(hall(8, 8 + s)) * seg(s, [(0, 1), (1.5, .7), (4.5, .06), (6, 0), (s, 0)])[:, None]; return mix((studio(mix((c, 0, 3), (h, 0, -2)), .25, 1.4), 0, 0), (room(c * np.interp(t_(s), [0, 6, s], [0, .3, 1.4])[:, None], "atrium", .8, 2.5, st=True, dry=0), 0, 0))
@K("applause_cut", dim="2D", dist=0, cls="crowd1", src=HALL, desc="applause that stops dead as if someone lifted the needle, room tail only (3 s)")
def _(r, i): s = 1.9; return room(mix((norm(hall(9, 9 + s)), 0, 0), (norm(cluster(s, r, 26)), 0, -5)), "atrium", .5, 2, st=True)
def talk(key, p, a, b, rev=False): x = S(key, p, a, b); return norm(x[::-1] if rev else x)
def walla(r, s, layers=9, st=True):
    """crowd murmur: many offset, pitch-shifted, reversed copies of CC0 chatter in the atrium"""
    o = np.zeros((n_(s + 2), 2)); src = [("crowdshout", "crowd", 27.3)] * 2 + [("kids", "children", 8.0)]
    for k in range(layers):
        key, p, L_ = src[k % 3]; x = S(key, p); x = np.concatenate([x, x[::-1]]); x = np.roll(x, int(r.integers(len(x)))); x = pitch(np.tile(x, 3), r.uniform(-2.5, 2.5))[:n_(s + 2)]; g = r.uniform(.4, 1) * (.35 if key == "kids" else 1); x = comp(norm(hp(x, 180)), -24, 2.5); x = lp(x, r.uniform(1800, 5200), 1); o += pan(x, r.uniform(-1, 1)) * g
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
@K("pa_chime", dim="2D", dist=0, cls="crowd1", desc="Merryfield PA chime: four original tubular notes, horn speakers, atrium")
def _(r, i): return room(lp(mix(*[(speaker(bellt(2.6, f, r, 1.0, .8), "pa"), .42 * k, -1.5 * (k == 0)) for k, f in enumerate((587.3, 740, 880, 659.3))]), 4500), "atrium", .7, 2.5, st=True, dry=.7)
@K("pa_chime_wrong", dim="2D", dist=0, cls="crowd1", desc="same chime at night: tape-slow, one note missing its partner, last note bends down")
def _(r, i):
    x = mix(*[(speaker(bellt(3.6, f, r, 1.4, .6), "pa"), .72 * k, 0) for k, f in enumerate((587.3 * .84, 740 * .845, 880 * .82, 622 * .84))]); n = len(x); x = warp(x, np.interp(np.arange(n), [0, n * .55, n], [1, 1, .72])); return room(lp(tape(x, r, .02, .004), 3200), "atrium", 1.0, 3, st=True, dry=.45)
@K("pa_click", n=2, dim="2D", dist=0, cls="device", src=["clicks10|click"], desc="PA microphone keyed: click + hum opens")
def _(r, i): return room(speaker(mix((tick(r, 900, .008, 240, .1), 0, 0), (sum(np.sin(TAU * 120 * k * t_(.5)) / k for k in (1, 2, 3, 4)) * np.exp(-t_(.5) / .15), .01, -12), (bp(r.standard_normal(n_(.5)), 500, 4000) * np.exp(-t_(.5) / .2), 0, -16)), "pa"), "atrium", .6, 1.5, st=True)
@K("pa_feedback", dim="2D", dist=0, cls="crowd1", desc="microphone feedback howl, 2 s")
def _(r, i): s = 1.9; t = t_(s); e = np.interp(t, [0, .5, 1.5, 1.62, s], [0, .5, 1, 0, 0]); f = 1475 * (1 + .012 * np.sin(TAU * .8 * t)); return room(speaker(sat((tone(s, f) + .3 * tone(s, 2 * f + 3)) * e * 1.4, 1.5) + .02 * r.standard_normal(len(t)) * e, "pa"), "atrium", .6, 2, st=True)
@L("pa_dead_air_loop", dim="2D", dist=0, cls="quietloop", desc="open PA line with nobody speaking (6 s)")
def _(r, i): s = 6; x = make_loop(pink(s + 1, r), s); h = sum(np.sin(TAU * 120 * k * t_(s) + k) / k ** .8 for k in (1, 2, 3, 5, 7)); return loop_room(loop_fx(.5 * norm(x) + .25 * norm(h), lambda q: speaker(q, "pa")), "atrium", .7)
