"""Peeky (2.4 m plush mascot, porcelain hands, a camcorder lens for one eye, a shop PA for a voice) and the mannequins.
Signature rules (docs/tasarim/03): 'lens' is one identical file; one mannequin_scrape = one mannequin step."""
from mat import *
G = "Peeky"; GM = "Mannequins"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 26); k.setdefault("cls", "enemy"); return sfx(name, **k)
def M(name, **k): k.setdefault("group", GM); k.setdefault("dist", 24); k.setdefault("cls", "enemy"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 20); k.setdefault("cls", "machine"); return loop(name, **k)
SCR = ["scrapes|"]
def rec_scrape(r, sec, i=None):
    """real stone / ceramic scrape, high-passed so only the grain is left"""
    k = int(r.integers(1, 9)) if i is None else i; x = trim(S("scrapes", f"{k}."), -35); x = np.tile(x, 1 + int(n_(sec + .3) / max(1, len(x)))); a = int(r.integers(0, max(1, len(x) - n_(sec) - 1))); return norm(hp(x[a:a + n_(sec)], 500))
def scrape_step(r, size=1.0, sec=.36, set_db=0.0):
    """one porcelain foot dragged over terrazzo, then set down"""
    t = t_(sec); v = np.sin(np.pi * (t / sec) ** .75) ** 1.2 * (.75 + .5 * smooth_rand(sec, r, 18)); a = porc_scrape(r, sec, .55 * v, size, 1.2); b = rec_scrape(r, sec) * v; h = porc_hit(r, size, .72, 1.2, .3, .7)
    return mix((norm(a), 0, -9), (norm(b), 0, -3), (h, sec - .02, set_db), (thump(r, 105, .022, .12), sec - .02, set_db - 6))
# ---------------------------------------------------------------- mannequins
@M("mannequin_scrape", n=8, dist=30, src=SCR, desc="THE scrape: one porcelain step on terrazzo. Never play it decoratively")
def _(r, i): return room(scrape_step(r, r.uniform(.92, 1.08), r.uniform(.30, .42)), "atrium", .11, .9)
@M("mannequin_step_carpet", n=4, dist=20, desc="mannequin step on carpet / foam")
def _(r, i): return mix((norm(fur(r, .3, np.sin(np.pi * t_(.3) / .3), .8)), 0, -4), (lp(porc_hit(r, 1.1, .4, 1.8, .2, .8), 2600), .27, 0), (thump(r, 90, .03, .14), .27, -2))
@M("mannequin_snap", n=6, dist=24, src=SCR, desc="pose snaps to a new pose: joint clicks, ceramic clack")
def _(r, i):
    x = [(porc_hit(r, r.uniform(.8, 1.2), .85, 1.1, .3), 0, 0), (tick(r, 1900, .003, 620, .05), 0, -5)]; t = 0
    for k in range(int(r.integers(2, 5))): t += r.uniform(.018, .06); x.append((porc_hit(r, r.uniform(.6, 1.1), .8, 1.3, .2, .3), t, -3 - 2.5 * k))
    return room(mix(*x), "shop", .22, .5)
@M("mannequin_turn", n=4, dist=16, src=SCR, desc="neck turns: ceramic ring grinding on a rod, 0.7-1.2 s, stops with a tick")
def _(r, i):
    s = .7 + .17 * i; t = t_(s); v = np.sin(np.pi * t / s) ** .6 * (.5 + .7 * smooth_rand(s, r, 13)); a = porc_scrape(r, s, .22 * v, .6, .5, damp=2.6); n = np.zeros(n_(s)); q = 0
    while q < s - .06: add(n, tick(r, r.uniform(1700, 2700), .0022, 900), q, r.uniform(.2, .8)); q += r.uniform(.03, .10)
    return room(mix((norm(a), 0, -8), (rec_scrape(r, s, 3) * v, 0, -5), (n, 0, -6), (porc_hit(r, .7, .7, 1.6, .16, .3), s - .01, -5)), "shop", .2, .4)
@M("mannequin_turn_many", n=2, dist=45, cls="impact", src=SCR, desc="forty heads turn at once, not quite together (1.4 s)")
def _(r, i):
    x = [(REG["mannequin_turn"]["fn"](r, k % 4), abs(r.normal(0, .10)), -r.uniform(0, 14)) for k in range(22)]; return room(mix(*[(pan(a, r.uniform(-1, 1)), b, c) for a, b, c in x]), "atrium", .45, 1.6, st=True)
@M("mannequin_hand", n=4, dist=12, desc="cold ceramic hand laid on a wall / shoulder / counter: four finger taps then the palm")
def _(r, i): return room(mix(*[(porc_hit(r, .55 + .06 * k, .75, 1.5, .1, .2), .045 * k + r.uniform(0, .012), -8 - k) for k in range(4)], (porc_hit(r, 1.0, .5, 1.9, .25, .6), .23, 0), (thump(r, 120, .02, .1), .23, -7)), "small", .2, .25)
@M("mannequin_grab", n=3, cls="scare", dist=26, src=SCR, desc="caught: five hands close, ceramic on ceramic, cloth jerks")
def _(r, i):
    x = [(norm(fur(r, .5, np.exp(-t_(.5) / .10), 1.4)), 0, -3), (thump(r, 70, .07, .3), .03, -1)]
    for k in range(9): x.append((porc_hit(r, r.uniform(.6, 1.2), .85, 1.2, .25), r.uniform(0, .16), -r.uniform(0, 7)))
    for k in range(5): x.append((porc_hit(r, .5, .8, 1.5, .1, .2), r.uniform(.12, .5), -r.uniform(7, 15)))
    return room(mix(*x), "shop", .22, .5)
@M("mannequin_fall", n=2, cls="impact", dist=34, src=["metalwood|wood_falling"], desc="mannequin tips over, bounces, does not break")
def _(r, i):
    x = [(porc_hit(r, 1.7, .6, .9, .6, 1), 0, 0), (thump(r, 78, .07, .3), 0, -1)]; t = 0; d = .22
    for k in range(8): t += d * r.uniform(.8, 1.2); d *= .72; x += [(porc_hit(r, r.uniform(.8, 1.5), .7, 1.1, .3, .7), t, -3 - 2.1 * k), (porc_hit(r, .7, .8, 1.3, .2), t + r.uniform(.01, .04), -7 - 2.1 * k)]
    return room(mix(*x), "atrium", .3, 1.5)
@M("mannequin_shatter", n=2, cls="impact", dist=40, src=["breaking|glass"], desc="mannequin breaks: hollow ceramic bursts, shards settle")
def _(r, i):
    sh = cloud(1.5, r, lambda q: porc_hit(q, q.uniform(.12, .5), .95, 1.0, .12, .1), lambda t: 210 * np.exp(-t / .13) + 26 * np.exp(-t / .5), (.03, .7)); return room(mix((porc_hit(r, 1.6, .9, .8, .5, 1), 0, 0), (thump(r, 90, .05, .25), 0, -3), (porc_hit(r, 1.0, .95, .8, .4), .006, -2), (norm(sh), .008, -3), (vary(A("breaking", "glass_falling_01"), r, 3), .25, -15)), "atrium", .3, 1.4)
@M("glass_tap", n=3, dist=26, desc="one porcelain fingertip on shop glass")
def _(r, i):
    import m_mech; return room(mix((porc_hit(r, .5, .8, 1.4, .1, .2), 0, 0), (m_mech.pane(r, .5, [(0, 1)], 150), 0, -5)), "shop", .22, .5)
@M("glass_knuckles", n=2, dist=26, desc="porcelain knuckles on glass: three slow knocks")
def _(r, i):
    import m_mech; x = []
    for k in range(3): t = .42 * k + r.uniform(0, .02); x += [(porc_hit(r, .85, .7, 1.5, .16, .4), t, 0 - k * .5), (m_mech.pane(r, .6, [(0, 1)], 110), t, -3)]
    return room(mix(*x), "shop", .25, .7)
# ---------------------------------------------------------------- Peeky: feet and hands
def plush(r, heavy=1.0, sec=.42):
    """140 kg of wet stuffing coming down: broad soft thud, fur compression, floor answering below"""
    e = np.interp(t_(sec), [0, .02, .09, sec], [0, 1, .45, 0]); return mix((thump(r, 52 * r.uniform(.93, 1.07), .085, .4, .6, .35), 0, 0), (norm(lp(fur(r, sec, e ** 1.3, .8, 1.5), 3800)), 0, -8), (norm(lp(r.standard_normal(n_(.16)), 420) * np.exp(-t_(.16) / .04)), .012, -5 + heavy))
def knuckles(r, sec=.34, amt=1.0):
    """long porcelain hand trailing behind on terrazzo: scrape with 3-5 finger skips"""
    t = t_(sec); v = np.sin(np.pi * (t / sec) ** .6) ** 1.1; x = [(norm(porc_scrape(r, sec, .4 * v, .8, .9, damp=2.6)), 0, -8), (rec_scrape(r, sec) * v, 0, -2)]
    for k in range(int(r.integers(2, 5))): x.append((porc_hit(r, r.uniform(.45, .7), .75, 1.5, .1, .25), r.uniform(.03, sec), -5 - r.uniform(0, 7)))
    return mix(*x)
@K("peeky_step", n=8, dist=34, src=SCR, desc="Peeky walks: heavy plush thud, then the porcelain knuckles drag after it")
def _(r, i): return room(mix((plush(r), 0, 0), (norm(fur(r, .35, np.exp(-t_(.35) / .09), .9)), .005, -9), (knuckles(r, r.uniform(.26, .4)), .13 + r.uniform(0, .05), -6)), "atrium", .15, 1.1)
@K("peeky_step_run", n=6, dist=42, src=SCR, desc="Peeky at full speed: harder thud, hand slaps the floor")
def _(r, i): return room(mix((plush(r, 3, .3), 0, 0), (porc_hit(r, 1.1, .85, 1.2, .25, .6), .07, -7), (knuckles(r, .14), .08, -10)), "atrium", .24, 1.4)
@K("peeky_step_back", n=5, dist=30, desc="Peeky steps back because you looked: lighter, fur only, one knuckle tick")
def _(r, i): return room(mix((plush(r, -2, .5), 0, 0), (norm(fur(r, .6, np.sin(np.pi * t_(.6) / .6), .9)), 0, -10), (porc_hit(r, .5, .6, 1.7, .1, .2), .33, -13)), "atrium", .2, 1.2)
@K("peeky_step_soft", n=4, dist=16, desc="Peeky tiptoes (peekaboo): stuffing creaks, floor barely answers")
def _(r, i): return room(mix((lp(plush(r, -4, .6), 700), 0, -3), (norm(fur(r, .7, np.sin(np.pi * t_(.7) / .7), .8)), 0, -5)), "shop", .2, .5)
@K("peeky_tap", n=3, dist=26, desc="one patient porcelain fingertip on a door / table (tap ... he waits)")
def _(r, i): return room(sat(1.4 * norm(mix((porc_hit(r, .62, .75, 1.5, .12, .3), 0, 0), (thump(r, 190, .018, .1), .001, -7))), 2.2), "shop", .3, .6)
@K("peeky_clap", dist=30, src=["misc58|Hand_Clap"], desc="one clap of two big porcelain hands in fur mittens; identical every time")
def _(r, i): return room(sat(1.4 * norm(mix((norm(clap(r, dict(f=640, q=1.3, tau=.014, flat=1))), 0, -5), (pitch(A("misc58", "Hand_Clap_02"), -4), 0, 0), (porc_hit(r, 1.4, .8, 1.3, .3, .8), .001, -7), (thump(r, 110, .03, .15), 0, -6))), 2.2), "atrium", .2, 1.6)
@K("peeky_fur", n=5, cls="foley", dist=12, src=["more202|Cloth"], desc="fur and stuffing shift when he leans, crouches or tilts his head")
def _(r, i): s = r.uniform(.6, 1.2); e = np.sin(np.pi * t_(s) / s) ** 1.2 * (.5 + .7 * smooth_rand(s, r, 7)); return mix((norm(fur(r, s, e, .85, 1.4)), 0, 0), (lp(brown(s, r), 260) * e, 0, -16))
@K("peeky_squeeze", n=3, dist=22, src=["creaky|creaky", "more202|Cloth"], desc="far too much body goes through a doorway: fur drags, frame creaks, seams strain (2.4 s)")
def _(r, i):
    import m_mech; s = 2.4; e = np.sin(np.pi * t_(s) / s) ** .7 * (.55 + .6 * smooth_rand(s, r, 5)); x = [(norm(fur(r, s, e, 1.1, 1.8)), 0, 0), (m_mech.creak(r, s, 30, .10 + .35 * e), 0, -10), (norm(svf(brown(s, r), 160 + 220 * e, 2, "bp") * e), 0, -5)]
    for k in range(7): x.append((tick(r, r.uniform(900, 2100), .002, 500), r.uniform(.4, 2.1), -r.uniform(9, 18)))
    return room(mix(*x), "corridor", .22, .7)
@K("peeky_hug", cls="enemy", dim="2D", dist=0, src=["more202|Cloth"], desc="the hug: fur closes around both ears, stuffing presses, the world goes dull (3.5 s)")
def _(r, i):
    s = 3.5; t = t_(s); e = np.interp(t, [0, .5, 1.4, 2.8, s], [0, 1, .7, .55, 0]); a = np.stack([norm(svf(fur(r, s, e * (.6 + .5 * smooth_rand(s, r, 4)), 1, 1.7), np.interp(t, [0, 1.2, s], [9000, 900, 500]))) for _ in range(2)], 1); low = lp(brown(s, r), 90) * e; return mix((a, 0, 0), (pan(norm(low), 0), 0, -4), (pan(norm(plush(r)), 0), .1, -5))
# ---------------------------------------------------------------- lens / REC
@K("lens", dist=30, src=["camerath|photo"], desc="THE lens: short servo whir and a click. He has focused on you. One identical file, nowhere else")
def _(r, i):
    s = .42; t = t_(s); f = 9.5 * np.interp(t, [0, .04, .34, .39, s], [18, 46, 62, 30, 6]); m = motor(f, r, 11, 7, .45, .015, .9) * np.interp(t, [0, .015, .36, s], [0, 1, .9, 0]); w = S("camerath", "photo", .53, .8); w = norm(hp(w, 900)) * np.hanning(len(w)); return room(mix((norm(m), 0, -5), (w, .05, -8), (tick(r, 2900, .0022, 1150, .05), .425, 0), (tick(r, 2100, .003, 740, .06), .452, -4)), "small", .16, .22)
@L("peeky_servo_loop", cls="quietloop", dist=9, desc="lens hunting for focus when the picture is dark: tiny back-and-forth servo (4 s)")
def _(r, i):
    s = 4.0; o = np.zeros(n_(s)); t0 = .05
    while t0 < s - .5: d = r.uniform(.12, .38); add(o, norm(motor(trapz(d, .03, .04, 150, r.uniform(420, 640), r, .02), r, 11, 7, .5)) * trapz(d, .01, .03, 0, 1), t0, r.uniform(.4, 1)); add(o, tick(r, 2600, .002, 900), t0 + d, .35); t0 += d + r.uniform(.05, .5)
    return o
@K("peeky_rec_beep", cls="device", dist=22, desc="REC light in his eye goes on: exactly the camcorder's own beep (cam_beep)")
def _(r, i): return REG["cam_beep"]["fn"](rng_for("cam_beep"), 0)
# ---------------------------------------------------------------- breath, voice, smile
def thru(x, r): """through 4 cm of damp plush"""; return peq(lp(hp(x, 90), 1500, 2), 420, 5, .9)
def bigbreath(r, d, inn=True, depth=1.0):
    t = t_(d) / d; e = (t ** .8 * np.minimum(1, (1 - t) / .12) if inn else np.minimum(1, t / .08) * (1 - t) ** 1.1); F = (380, 900, 2100, 3000) if inn else (330, 760, 1900, 2800); x = formants(pink(d, r), F, (160, 240, 400, 500), (1, .8, .4, .2)); fl = 1 + .12 * np.sin(phase(17 + 9 * t) + 1) * (t > .5 if not inn else t > .8); return norm(x * e * fl) * depth
@K("peeky_breath", n=6, dist=14, src=["nhfea|as_h_breath", "nhfea|as_d_near", "breath_tired|"], desc="one breath through fabric, too slow and too large (odd = in, even = out)")
def _(r, i):
    inn = i % 2 == 0; d = r.uniform(1.4, 2.0) if inn else r.uniform(1.9, 2.8); b = bigbreath(r, d, inn); src = [("nhfea", "as_h_breath", -6), ("breath_tired", "", -7), ("nhfea", "as_d_near", -2)][(i // 2) % 3]; h = trim(S(*src[:2]), -34); h = norm(pitch(h, src[2])); k = int(np.argmax(follow(h, 80))); a = max(0, k - n_(d * .5)); h = fit(h[a:a + n_(d)], n_(d)) * np.sin(np.pi * t_(d) / d) ** .7
    return room(mix((thru(h, r), 0, 0), (thru(b, r), 0, -5), (norm(fur(r, d, np.sin(np.pi * t_(d) / d), .6)), 0, -19)), "small", .15, .3)
@L("peeky_breath_loop", cls="loop", dist=13, src=["nhfea|as_h_breath", "nhfea|as_d_near", "breath_tired|"], desc="Peeky stands behind the wall / over the hiding place and breathes (2 breaths, 11 s)")
def _(r, i):
    s = 11.0; o = np.zeros(n_(s)); 
    for k, a in enumerate((.2, 5.7)): add(o, REG["peeky_breath"]["fn"](r, 0), a, .9); add(o, REG["peeky_breath"]["fn"](r, 1), a + 2.3 + .2 * k, 1)
    return o + .02 * make_loop(lp(brown(s + 1, r), 200), s) / 1
def pa_talk(r, sec, f0=96, rate=3.1, wh=.0, seq="aoe@ou"):
    v = babble(sec, r, f0, seq, rate, scale=.86); w = babble(sec, r, f0 * 1.013, seq, rate, whisper=True, scale=.86); return norm(v) + wh * norm(w)
@K("peeky_voice", n=6, dist=30, desc="detuned shop-PA voice noises (no words): 1-2 greeting shapes, 3-4 questions, 5 pleased, 6 disappointed")
def _(r, i):
    d = [1.2, 1.5, 1.1, 1.4, .9, 1.8][i]; t = t_(d); c = [[1, 1.12, .95], [1, .9, 1.1], [.95, 1, 1.32], [.9, .95, 1.28], [1.1, 1.3, 1.18], [1.05, .85, .6]][i]; f = 104 * np.interp(t / d, [0, .5, 1], c); x = pa_talk(r, d, f, 3.4, .25); x = fit(x, n_(d)) * seg(d, [(0, 0), (.04, 1), (d - .12, .8), (d, 0)]); y = .6 * x + .5 * pitch(np.concatenate([x, np.zeros(n_(.2))]), -.45)[:len(x)] + .35 * x * np.sin(TAU * 57 * t); return room(speaker(tape(sat(y, 1.6), r, .015, .004), "pa"), "atrium", .16, 1.4)
@K("peeky_hum", dist=24, desc="Peeky hums the four notes to himself, the last one missing (3.6 s)")
def _(r, i):
    b = 60 / 112.5 * 1.35; o = np.zeros(n_(b * 3 + 1.2))
    for m, a, d in ((76, 0, 1.4), (72, 1.5, .5), (69, 2, 1.1)): t = t_(d * b + .1); f = 440 * 2 ** ((m - 24 - 69) / 12) * .985 * (1 + .012 * np.sin(TAU * 4.6 * t)) * np.interp(t, [0, .06], [.96, 1]); v = formants(glottis(f, r, .01, .05), (290, 820, 2300, 3300), (70, 110, 200, 300), (1, .35, .1, .05)); add(o, norm(v) * seg(len(t) / SR, [(0, 0), (.07, 1), (len(t) / SR - .12, .75), (len(t) / SR, 0)]), a * b)
    return room(speaker(tape(o, r, .012, .003), "pa"), "atrium", .3, 1.4)
@K("peeky_stitch", n=2, cls="scare", dist=26, src=["more202|Velcro", "paperlu|"], desc="the smile opens: thread after thread pops, wet cloth tears (2.2 s)")
def _(r, i):
    s = 2.2; x = []; t = .05; dt = .17
    while t < s - .15:
        x.append((mix((tick(r, r.uniform(1300, 3000), .0018, 480, .05), 0, 0), (norm(bp(r.standard_normal(n_(.05)), 1200, 7500) * np.exp(-t_(.05) / .010)), .001, -4)), t, -r.uniform(0, 5))); t += dt * r.uniform(.6, 1.4); dt = max(.026, dt * .88)
    v = trim(S("more202", "Velcro_03" if i else "Velcro_01"), -38); v = pitch(v, -7); v = fit(np.tile(v, 1 + n_(s) // len(v)), n_(s)) * np.interp(t_(s), [0, .4, 1.8, s], [0, .25, 1, 0]); return room(mix(*x, (norm(lp(v, 5200)), 0, -4), (norm(fur(r, s, np.interp(t_(s), [0, 1.8, s], [.2, 1, 0]), 1, 1.6)), 0, -10), (friction_low(r, s), 0, -9)), "shop", .2, .5)
def friction_low(r, s): v = np.interp(t_(s), [0, 1.7, s], [.1, 1, 0]) * (.6 + .5 * smooth_rand(s, r, 8)); return norm(hp(friction(s, r, .22 * v + .01, .8, 118 * (1 + .5 * v), 14, .4), 80) * v)
@K("peeky_giggle", n=3, dist=30, src=["giggle_group|group"], desc="peekaboo giggle: old children's laughter played back by a shop loudspeaker, slightly slow; stops too suddenly")
def _(r, i):
    a, d, st = [(.1, 1.25, 4.5), (1.9, 1.5, 3.5), (3.6, 1.35, 5.5)][i]; x = fades(norm(S("giggle_group", "group", a, a + d)), .02, .015); x = tape(pitch(x, st), r, .02, .005); n = len(x); c = np.interp(np.arange(n), [0, n * .75, n], [1, 1, .82]); x = warp(x, c); t = np.arange(len(x)) / SR
    return room(speaker(sat(x * (1 + .22 * np.sin(TAU * 61 * t)), 1.3), "pa"), "atrium", .14, 1.0)
@K("peeky_tapestop", cls="enemy", dist=34, desc="his voice / music runs down like a stopped tape (1.3 s)")
def _(r, i): x = pa_talk(r, 1.6, 110, 3.4, .2); x = fit(x, n_(1.6)) + .5 * sum(sg.sawtooth(TAU * f * t_(1.6)) for f in (220, 277, 330)) / 3; return room(speaker(tapestop(x, .15, 1.15, 1.5), "pa"), "atrium", .35, 1.4)
def roar(r, s, i):
    """the chase roar: a whole hall clapping, pitched down and dragged to a stop, over an animal low end"""
    t = t_(s); h = norm(mono(S("applause_hall", "applause", 3 + 4 * i, 3 + 4 * i + s * 1.6))); near = norm(mono(cluster(s * 1.6, r, 15))); rt = np.interp(t, [0, .12, .5 * s, .8 * s, s], [1.35, 1.0, .60, .34, .10]); a = fit(warp(.45 * h + 1.25 * near, rt), n_(s)); a = sat(a / (np.abs(a).max() + 1e-9) * 1.6, 1.2); a = svf(a, np.interp(t, [0, .1, .7 * s, s], [4000, 15000, 6500, 700]))
    vf = np.interp(t, [0, .15, .45 * s, s], [70, 128, 92, 34]) * (1 + .05 * smooth_rand(s, r, 30, -1, 1)); g = glottis(vf, r, .09, .4, .5, 5000); g = g + .7 * glottis(vf * .502, r, .06, .3, .5, 3000); v = sat(formants(norm(g) + .25 * r.standard_normal(n_(s)), (520, 1050, 2300, 3300), (150, 220, 350, 500), (1, .85, .6, .4), .78), 3); c = norm(pitch(trim(S("nhfea", "as_d_roar"), -40), -5)); c = fit(c, n_(s)); sub = np.sin(phase(np.interp(t, [0, .2, s], [44, 58, 26]))) * np.interp(t, [0, .1, .7 * s, s], [0, 1, .7, 0]); e = np.interp(t, [0, .05, .75 * s, s], [0, 1, .8, 0]); return mix((norm(a) * e, 0, 0), (norm(v) * e, 0, -7), (norm(c) * e, 0, -7), (sub, 0, -10), (norm(bp(a, 1800, 5200)) * e, 0, -7))
@K("peeky_roar", n=2, cls="scare", dist=60, src=["applause_hall|applause", "nhfea|as_d_roar"], desc="chase roar: hundreds of clapping hands dragged down like a dying tape (2.4 / 3.2 s). Max once per chase")
def _(r, i): return room(roar(r, 2.4 + .8 * i, i), "atrium", .16, 2.0, hpf=90)
@K("peeky_lunge", n=2, cls="scare", dist=40, src=["applause_hall|applause"], desc="he goes for you: short inhaled applause, reversed, ends in a plush impact")
def _(r, i): s = .55; h = mono(S("applause_hall", "applause", 7 + i, 7 + i + s)); a = norm(h) * (t_(s) / s) ** 2.2; return room(mix((a[:n_(s)], 0, -3), (plush(r, 4), s - .01, 0), (norm(fur(r, .5, np.exp(-t_(.5) / .1), 1.2)), s, -6), (porc_hit(r, 1.2, .9, 1.1, .3), s + .01, -5)), "atrium", .25, 1.3)
@K("peeky_catch", cls="scare", dim="2D", dist=0, src=["applause_hall|applause", "breath_horror|"], desc="game over: hug slams shut, applause swells inside the fur, one click (4 s)")
def _(r, i):
    s = 4.0; t = t_(s); h = norm(S("applause_hall", "applause", 8, 8 + s, st=True)); lo = np.stack([svf(h[:, k], np.interp(t, [0, 2.8, 3.4, s], [300, 1100, 7000, 9000])) for k in (0, 1)], 1) * np.interp(t, [0, .3, 3.4, 3.45, s], [0, .25, 1, 0, 0])[:, None]; f = np.stack([norm(fur(r, s, np.exp(-t / .5), 1, 1.7)) for _ in (0, 1)], 1); return mix((pan(plush(r, 5), 0), 0, 0), (f, 0, -5), (norm(lo), 0, -2), (pan(REG["lens"]["fn"](rng_for("lens"), 0), 0), 3.55, -12))

@K("lens_focus", n=3, cls="device", dist=20, desc="his eye hunts and finds focus: tiny servo forth and back. Not `lens`: that click stays unique")
def _(r, i):
    a, b = .13 + .03 * i, .09; f = lambda d, p, q: norm(motor(trapz(d, .02, .03, p, q, r, .05), r, 13, 6, 1.6, .05, .5)) * trapz(d, .01, .03, 0, 1); g = lambda d: norm(sum((lambda y: np.pad(y, (int(k * d * SR / 9), 0))[:n_(d)])(np.pad(tick(r, r.uniform(2200, 4200), .0012, 1100, .02), (0, n_(d)))) * r.uniform(.4, 1) for k in range(9)))
    return room(mix((f(a, 700, 1350 + 80 * i), 0, -5), (g(a), 0, 0), (f(b, 1200, 640), a + .05, -9), (g(b), a + .05, -4), (tick(r, 2300, .0016, 900, .03), a + b + .06, -5)), "small", .12, .2)
@K("knock", n=3, cls="enemy", dist=26, src=["breaking|wood_hit"], desc="Peeky knocks: three polite porcelain knuckles on a door. He waits after the third")
def _(r, i):
    x = []; t = 0
    for k in range(3): x += [(porc_hit(r, .95, .6, 1.4, .15, .5), t, -7), (modal(strike(.25, r, .45, .8), np.array([171, 262, 410, 660, 1040]) * r.uniform(.98, 1.02), [.014, .012, .009, .007, .005], [1, .9, .7, .5, .35]), t, -4), (vary(A("breaking", f"wood_hit_0{[2, 3, 2][k]}"), r, 1), t, 0)]; t += .40 + r.uniform(-.01, .01)
    return room(mix(*x), "corridor", .22, .9)
