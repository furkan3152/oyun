"""Danny's body: heart, lungs. body_* are fired beat by beat by the game's BodyClock; the loops are for cutscenes and menus."""
from mat import *
G = "Danny's body"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 14); k.setdefault("cls", "human"); k.setdefault("dim", "2D"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 14); k.setdefault("cls", "loop"); k.setdefault("dim", "2D"); return loop(name, **k)
HS = ["heart1|heartbeat", "nhfea|as_h_heart"]
def lub(r, g=1.0):
    t = t_(.26); f = 38 + 26 * np.exp(-t / .03); y = np.sin(phase(f)) * np.exp(-t / .055) * np.minimum(1, t / .006); y += .5 * lp(r.standard_normal(len(t)), 150) / .06 * .12 * np.exp(-t / .035); y += .22 * bp(r.standard_normal(len(t)), 90, 420, 1) * np.exp(-t / .02) * 3; return norm(y) * g
def dub(r, g=.62):
    t = t_(.2); f = 52 + 34 * np.exp(-t / .02); y = np.sin(phase(f)) * np.exp(-t / .036) * np.minimum(1, t / .004); y += .3 * bp(r.standard_normal(len(t)), 110, 520, 1) * np.exp(-t / .014) * 3; return norm(y) * g
def chest(x): return sat(peq(lp(x, 520, 2), 110, 4, .8), 1.4)     # audible on laptop speakers too: drive adds 2nd/3rd harmonics
def real(part):
    x = hp(S("heart1", "heartbeat"), 25); h = hits(x, -16, .10, .01, .08); return h
def beat(r, which): h = norm(fit(trim(S("nhfea", "as_h_heart"), -30), n_(.24))); y = lub(r) if which == 0 else dub(r, 1); return chest(mix((y, 0, 0), (pitch(h, -2 if which == 0 else 2.5)[:n_(.2)], 0, -8)))
@K("body_lub", n=3, src=HS, desc="first heart sound (S1); fired by the game's body clock")
def _(r, i): return beat(r, 0)
@K("body_dub", n=3, src=HS, desc="second heart sound (S2), shorter and higher")
def _(r, i): return beat(r, 1)
def heart_loop(r, bpm, beats, hard):
    T = 60 / bpm; s = beats * T; o = np.zeros(n_(s)); gap = min(.32, .30 * (T ** .5))
    def w(x, at, g):
        k = int(at * SR); idx = (k + np.arange(len(x))) % len(o); np.add.at(o, idx, x * g)
    for b in range(beats): j = r.normal(0, .006); g = r.uniform(.88, 1); w(beat(r, 0), b * T + .02 + j, g); w(beat(r, 1), b * T + .02 + gap + j, g * .62)
    return sat(o, hard)
@L("heart_slow_loop", src=HS, desc="calm heart 60 bpm, 8 beats")
def _(r, i): return heart_loop(r, 60, 8, 1)
@L("heart_med_loop", src=HS, desc="worried heart 96 bpm, 8 beats")
def _(r, i): return heart_loop(r, 96, 8, 1.4)
@L("heart_fast_loop", src=HS, desc="panic heart 142 bpm, 12 beats, harder and closer")
def _(r, i): return heart_loop(r, 142, 12, 2.2)
# ---------------------------------------------------------------- lungs
def air(r, d, kind="in", bright=1.0, trem=0.0, voice=0.0):
    """turbulent breath through mouth / nose. Recordings show almost nothing below 500 Hz and formant bands up to 8 kHz"""
    n = n_(d); t = np.arange(n) / n; w = r.standard_normal(n)
    if kind == "in": e = np.sin(np.pi * t ** .8) ** 1.3; F = (950, 1900, 3300, 5200); f = 1900 + 1500 * t * bright
    elif kind == "gasp": e = np.minimum(1, t / .10) * (1 - t) ** .6 * (.6 + .4 * t); F = (1050, 2150, 3500, 5400); f = 2300 + 1100 * t
    else: e = np.minimum(1, t / .07) ** 1.4 * (1 - t) ** 1.7; F = (780, 1500, 2700, 4300); f = 1700 - 600 * t
    y = norm(formants(w, F, (170, 240, 360, 700), (1, .95, .8, .55))) + .55 * norm(svf(w, f, 1.3, "bp")); y = y * (.75 + .5 * smooth_rand(d, r, 24))
    if trem: y = y * (1 + trem * np.sin(phase(np.full(n, 8.5) * (1 + .3 * smooth_rand(d, r, 3)))) * (t > .15))
    y = norm(y * e)
    if voice: v = formants(glottis(135 * (1.25 - .4 * t), r, .03, .2), (560, 1300, 2500, 3500), (120, 160, 260, 400)); y = y + voice * norm(v * e ** 2)
    return hshelf(lp(hp(y, 480, 2), 9500, 1), 5000, -4 + 3 * bright)
CUTS = {"in": [("nhfea", "as_h_breath", .08, .37), ("nhfea", "as_h_breath", .80, 1.07), ("nhfea", "as_h_breath", 1.53, 1.80), ("creature1", "breath", 0, None)],
        "out": [("nhfea", "as_h_breath", .39, .76), ("nhfea", "as_h_breath", 1.09, 1.50), ("nhfea", "as_h_breath", 1.80, 2.19), ("creature2", "monster_19", 0, .95), ("breath_tired", "", .10, .62), ("breath_tired", "", 1.28, 1.76)]}
_tk = {}
def takes(kind):
    if kind not in _tk: _tk[kind] = [norm(fades(hp(denoise(x, red=12) if k == "breath_tired" else x, 420, 3), .015, .05)) for k, p, a, b in CUTS[kind] for x in [S(k, p, a, b)]]
    return _tk[kind]
def breath(r, d, kind="in", bright=1.0, trem=0, voice=0, real_db=6.0):
    """a real CC0 breath (stretched as noise, so no phasiness) with the modelled airflow under it"""
    b = takes("out" if kind == "out" else "in"); h = b[int(r.integers(len(b)))]; h = pitch(h, r.uniform(-1.5, .5)); k = d * SR / len(h); h = fit(stretch(h, k, .045, r) if k > 1.25 else h, n_(d)); n = len(h); t = np.arange(n) / n
    if trem: h = h * (1 + trem * .8 * np.sin(phase(np.full(n, 8.0))) * (t > .15))
    return fades(mix((air(r, d, kind, bright, trem, voice), 0, -4), (norm(h), 0, real_db)), .02, .06)
BS = ["breath_tired|", "nhfea|as_h_breath", "creature1|breath", "creature2|monster_19"]
@K("breath_in", n=4, src=BS, desc="ordinary breath in, 0.9 s")
def _(r, i): return breath(r, r.uniform(.8, 1.0), "in", .9)
@K("breath_out", n=4, src=BS, desc="ordinary / rushed breath out, 0.9 s")
def _(r, i): return breath(r, r.uniform(.8, 1.0), "out", 1)
@K("breath_in_slow", n=3, src=BS, desc="guided calm breath in through the nose, 1.9 s (breathing rhythm)")
def _(r, i): return breath(r, 1.9, "in", .45, real_db=5)
@K("breath_out_slow", n=3, src=BS, desc="long relieved breath out, 2.4 s (breathing rhythm)")
def _(r, i): return breath(r, 2.4, "out", .7, real_db=5)
@K("body_in", n=5, src=BS, desc="automatic breath in under stress (first person)")
def _(r, i): return breath(r, r.uniform(.55, .75), "in", 1.2, .12)
@K("body_out", n=5, src=BS, desc="automatic breath out under stress (first person)")
def _(r, i): return breath(r, r.uniform(.6, .85), "out", 1.1, .22)
@K("body_gasp", n=3, src=BS, desc="air runs out: gasp in + shaking out")
def _(r, i): return mix((breath(r, .42, "gasp", 1.5, 0, .16), 0, 0), (breath(r, .95, "out", 1.1, .35), .5, -5))
@K("danny_breath", n=4, dim="3D", dist=12, src=BS, desc="partner Danny breathes heavily (co-op, 3D): out + in")
def _(r, i): return mix((breath(r, .6, "out", 1, .15), 0, 0), (breath(r, .5, "in", 1), .7, -2))
@K("danny_gasp", n=4, src=BS, desc="short frightened gasp, one breath in")
def _(r, i): return breath(r, r.uniform(.28, .4), "gasp", 1.6, 0, .12)
@K("danny_breath_hold", n=2, src=BS, desc="sharp sniff in, lips close, silence")
def _(r, i): return mix((breath(r, .38, "gasp", 1.1), 0, 0), (norm(lp(r.standard_normal(n_(.03)), 1500) * np.hanning(n_(.03))), .41, -20))
@K("danny_breath_release", n=2, src=BS, desc="held breath finally let go, shaking")
def _(r, i): return mix((breath(r, 1.5, "out", 1, .4, .05), 0, 0), (breath(r, .5, "in", 1), 1.7, -5))
@K("danny_swallow", n=2, desc="dry swallow")
def _(r, i): return mix((modal(strike(.1, r, .25, .6), [260, 520, 1100], [.012, .009, .005], [1, .7, .4]), 0, 0), (norm(svf(r.standard_normal(n_(.1)), 900 * np.linspace(1.4, .6, n_(.1)), 3, "bp") * np.hanning(n_(.1))), .03, -5), (tick(r, 1500, .003, 380), .15, -8))
@K("danny_shiver", n=2, src=BS, desc="teeth-chatter breath in the cold chapel")
def _(r, i):
    y = breath(r, 1.3, "out", 1.2, .6); x = [(y, 0, 0)]
    for k in range(9): x.append((tick(r, 2600, .0015, 1200), .25 + k * .085 + r.uniform(0, .02), -15 - r.uniform(0, 5)))
    return mix(*x)
@L("danny_breath_calm_loop", cls="quietloop", src=BS, desc="calm breathing 14/min (2 breaths, 8.6 s)")
def _(r, i):
    o = np.zeros(n_(8.6)); [add(o, breath(r, d, k, .5, real_db=5), a, g) for a, d, k, g in ((.1, 1.5, "in", .7), (1.8, 1.9, "out", .8), (4.4, 1.5, "in", .65), (6.1, 1.9, "out", .85))]; return o
@L("danny_breath_scared_loop", src=BS, desc="scared breathing 38/min (6 breaths, 9.5 s)")
def _(r, i):
    s = 9.5; o = np.zeros(n_(s)); T = s / 6
    for k in range(6): j = r.uniform(0, .05); d1, d2 = r.uniform(.42, .6), r.uniform(.5, .74); add(o, breath(r, d1, "in", 1.3, .15), k * T + .04 + j, r.uniform(.6, 1)); add(o, breath(r, d2, "out", 1.1, .3), k * T + .06 + d1 + j + r.uniform(0, .08), r.uniform(.6, 1))
    return o
@L("danny_breath_hidden_loop", cls="quietloop", src=BS, desc="breathing through a hand over the mouth, hiding (8 s)")
def _(r, i):
    s = 8.0; o = np.zeros(n_(s))
    for k in range(4): add(o, breath(r, .7, "in", .8, .15), k * 2 + .05 + r.uniform(0, .06), r.uniform(.6, .8)); add(o, breath(r, .85, "out", .7, .35), k * 2 + .95, r.uniform(.8, 1))
    return peq(lp(o, 1900, 2), 700, 5, 1.2)
@K("breath_in_close", dim="3D", cls="enemy", dist=18, src=BS + ["nhfea|as_d_near"], desc="someone breathes in right behind the camera (cold open, critical cue)")
def _(r, i): h = trim(S("nhfea", "as_d_near"), -34); h = fades(pitch(h, 1.0)[:n_(1.25)], .15, .08); return room(mix((breath(r, 1.25, "in", 1.1, .05), 0, 0), (norm(hp(h, 200)), 0, -6), (lp(hp(brown(1.25, r), 60), 160) * np.sin(np.pi * t_(1.25) / 1.25), 0, -24)), "small", .08, .2)

# the second player (Zoe): same airflow, shorter tract, lighter voice
@K("zoe_breath", n=4, dim="3D", cls="stepsoft", dist=8, src=["nhfea|as_h_breath", "creature1|breath"], desc="co-op partner Zoe breathing, one in-out (scaled by panic in the code)")
def _(r, i): a, b = r.uniform(.45, .6), r.uniform(.55, .8); return pitch(mix((breath(r, a, "in", 1.35), 0, 0), (breath(r, b, "out", 1.2, 0, .12), a + r.uniform(.04, .12), -1)), 2.5)
@K("zoe_gasp", n=2, dim="3D", dist=14, src=["nhfea|as_h_breath"], desc="Zoe catches her breath")
def _(r, i): return pitch(breath(r, .42 + .1 * i, "gasp", 1.3), 2)
