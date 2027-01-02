"""Mind, omens and stingers. Rule: these are feelings, never information (no fake scrapes, no fake lens)."""
from mat import *
G = "Mind, omens & stingers"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 0); k.setdefault("cls", "sting"); k.setdefault("dim", "2D"); return sfx(name, **k)
def F(name, **k): k.setdefault("group", G); k.setdefault("dist", 60); k.setdefault("cls", "prop"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 0); k.setdefault("cls", "mind"); k.setdefault("dim", "2D"); return loop(name, **k)
def strings(r, s, fs, bright=1.0, curve=None, n=5):
    """section of bowed strings playing behind the bridge: detuned saw clusters through a wooden body, noisy bow"""
    t = t_(s); o = np.zeros((len(t), 2)); c = 1 if curve is None else curve
    for f in fs:
        for k in range(n): d = f * (1 + r.normal(0, .006)) * c * (1 + .006 * np.sin(TAU * r.uniform(5, 7) * t + r.uniform(0, 6))) * (1 + .004 * smooth_rand(s, r, 9, -1, 1)); x = sg.sawtooth(phase(d)) * (.8 + .4 * smooth_rand(s, r, 11)); o += pan(x, r.uniform(-1, 1))
    nz = np.stack([bp(r.standard_normal(len(t)), 1500, 8000, 1) for _ in (0, 1)], 1); o = norm(o) + .12 * norm(nz) * (.4 + .6 * np.abs(o) / (np.abs(o).max() + 1e-9)); return lp(peq(peq(hp(o, 120), 480, 4, 1), 2600, 5 * bright, .9), 6000 + 5000 * bright, 1)
def impact(r, f=38, s=2.4):
    t = t_(s); y = np.sin(phase(f * (1 + 1.4 * np.exp(-t / .05)))) * np.exp(-t / .55) + .5 * lp(r.standard_normal(len(t)), 260) * 6 * np.exp(-t / .12); return norm(sat(y, 2.2))
HH = lambda *names: [("horrorhit", n) for n in names]
def hh(i): 
    import glob; fs = sorted(set(os.path.splitext(os.path.basename(p))[0] for p in glob.glob(os.path.join(CACHE, "horrorhit", "**", "*.*"), recursive=True) if p.lower().endswith((".wav", ".ogg", ".mp3")))); return norm(S("horrorhit", fs[i % len(fs)]))
@K("sting_seen", desc="1/6: he has looked back. Dry string cluster cut off by silence (1.6 s)")
def _(r, i): s = .95; x = strings(r, s, (587, 622, 659, 1245, 1319), 1.1) * seg(s, [(0, 0), (.012, 1), (.35, .55), (s - .02, .8), (s, 0)])[:, None]; return room(mix((x, 0, 0), (pan(impact(r, 46, .8), 0), 0, -3), (pan(porc_hit(r, 1.2, .9, 1, .3), 0), 0, -8)), "atrium", .3, 1.6, st=True)
@K("sting_reveal", desc="2/6: slow reveal: reversed swell into a low hit, lights on something that was always there (4 s)")
def _(r, i):
    s = 2.1; t = t_(s); x = strings(r, s, (92.5, 98, 138.6, 277), .4) * ((t / s) ** 2.6)[:, None]; h = norm(S("applause_hall", "applause", 6, 6 + s, st=True)) * ((t / s) ** 3)[:, None]; return room(mix((x, 0, 0), (h, 0, -9), (pan(impact(r, 34, 2.6), 0), s, 1), (strings(r, 1.8, (98, 103.8, 207), .3) * np.exp(-t_(1.8) / .7)[:, None], s, -5)), "atrium", .4, 2.5, st=True)
@K("sting_wrong", desc="3/6: something is one too many (61st mannequin): single bowed glass tone that bends a quarter-tone (3 s)")
def _(r, i): s = 2.8; t = t_(s); f = 1174.7 * np.interp(t, [0, .9, 2.0, s], [1, 1, .971, .965]) * (1 + .002 * np.sin(TAU * 5 * t)); y = np.sin(phase(f)) + .3 * np.sin(phase(f * 2.32)) + .10 * np.sin(phase(f * 4.25)) + .15 * bp(r.standard_normal(len(t)), 1000, 3500); y = y * seg(s, [(0, 0), (.35, 1), (1.9, .8), (s, 0)]); return room(mix((pan(y, -.2), 0, 0), (pan(tone(s, f * .4985) * seg(s, [(0, 0), (.6, 1), (s, 0)]), .3), 0, -6)), "chapel", .5, 2.5, st=True)
@K("sting_rise", desc="4/6: riser, 5 s, ends dead (cut to silence)")
def _(r, i):
    s = 5.0; t = t_(s); c = 2 ** (np.linspace(0, 1, len(t)) ** 1.7 * 13 / 12); x = strings(r, s, (110, 116.5, 220, 233, 349), .9, c, 3); e = np.interp(t, [0, 4.9, 4.985, s], [0, 1, 1, 0]) ** 1.8; h = norm(cluster(s, r, 24)) * (e ** 1.5)[:, None]; sh = np.stack([svf(r.standard_normal(len(t)), 300 + 6500 * (t / s) ** 2, 1.2, "bp") for _ in (0, 1)], 1); return mix((x * e[:, None], 0, 0), (h, 0, -7), (norm(sh) * e[:, None] ** 2, 0, -8))
@K("sting_break", src=["breaking|glass"], desc="5/6: hard scare (max twice in the game): impact, torn strings, porcelain (2.5 s)")
def _(r, i): s = 1.1; t = t_(s); c = np.interp(t, [0, .1, s], [1.0, 1.06, .62]); x = sat(strings(r, s, (466, 494, 740, 988, 1480), 1.3, c, 4) * 1.6, 2) * np.interp(t, [0, .004, .5, s], [0, 1, .8, 0])[:, None]; return room(mix((x, 0, 0), (pan(impact(r, 36, 2.4), 0), 0, 1), (stereo(A("breaking", "hit_03")), 0, -3), (pan(porc_hit(r, 1.6, .95, .8, .5), .2), .004, -4), (stereo(A("breaking", "glass_breaking_03")), .01, -9)), "atrium", .35, 2, st=True)
@K("sting_goodbye", desc="6/6: soft sting for loss: two low strings and a music-box tine that does not resolve (5 s)")
def _(r, i): s = 4.2; e = seg(s, [(0, 0), (.9, 1), (2.8, .7), (s, 0)])[:, None]; x = strings(r, s, (146.8, 174.6, 220), .15, None, 4) * e; return room(mix((lp(x, 1800), 0, 0), (pan(fm(2.4, 659.3, 1, .1, .8) + .25 * fm(2.4, 659.3 * 2.756, 1, .1, .25), .2), .6, -7), (pan(fm(2.4, 523.3, 1, .1, .8), .1), 1.4, -8), (pan(fm(2.6, 440, 1, .1, .9), 0), 1.95, -8)), "chapel", .45, 2.5, st=True)
# ---------------------------------------------------------------- beds of the mind
@L("whispers_loop", src=["chant|", "femvoice|"], desc="whispers without words, front to back around the head; no language on purpose (18 s)")
def _(r, i):
    s = 18.0; o = np.zeros((n_(s), 2))
    for k in range(7):
        w = make_loop(babble(s + 1.5, r, r.uniform(120, 220), rate=r.uniform(4.5, 6.5), whisper=True, scale=r.uniform(.95, 1.2), pause=.5), s, 1.2); g = smooth_rand(s, r, .35, 0, 1, loop=True) ** 1.6; p = np.sin(TAU * per(r.uniform(.05, .13), s) * t_(s) + r.uniform(0, 6)); a = (p + 1) * np.pi / 4; o += np.stack([w * np.cos(a), w * np.sin(a)], 1) * g[:, None]
    c = S("chant", "09"); c = make_loop(np.tile(hp(c, 900), 1 + n_(s + 2) // len(c)), s, 1.5) if len(c) > n_(1) else np.zeros(n_(s)); return loop_room(lp(hp(o, 350), 7500, 1) / (np.abs(o).max() + 1e-9) + .16 * stereo(norm(c)), "small", .3)
@L("whispers_name_loop", src=["chant|"], desc="same bed, closer and faster, used when sanity is below 20 (10 s)")
def _(r, i):
    s = 10.0; o = np.zeros((n_(s), 2))
    for k in range(4): w = make_loop(babble(s + 1.2, r, 160, "aii@", 7, True, 1.1, .3), s, 1); o += pan(w, (-1, 1, -.5, .5)[k]) * (.4 + .6 * smooth_rand(s, r, .6, loop=True)[:, None])
    return lp(hp(o, 500), 9000, 1)
@K("tinnitus", cls="device", desc="ears ring after a loud event: 6.1 kHz + 4.3 kHz, fades over 6 s (kept soft and below 7 kHz on purpose)")
def _(r, i): s = 6.0; t = t_(s); e = seg(s, [(0, 0), (.05, 1), (1.2, .7), (s, 0)]) ** 1.3; return np.stack([(np.sin(TAU * 6130 * t) + .5 * np.sin(TAU * 4310 * t + q) + .03 * bp(r.standard_normal(len(t)), 3000, 8000)) * e for q in (0, 1.4)], 1)
@L("tinnitus_loop", cls="quietloop", desc="quiet ear ringing for deaf / dead-silence moments (6 s)")
def _(r, i): s = 6.0; t = t_(s); return np.stack([(np.sin(TAU * per(6130, s) * t) * (.8 + .2 * np.sin(TAU * per(.33, s) * t + q)) + .35 * np.sin(TAU * per(4310, s) * t + q)) for q in (0, 1.4)], 1)
@L("sanity_low_loop", src=["applause_hall|applause"], desc="low sanity layer: sub pulse, applause slowed to rain, a breathing filter (16 s). Fade in by sanity")
def _(r, i):
    s = 16.0; t = t_(s); h = stretch(mono(S("applause_hall", "applause", 8, 14)), 3.2, r=r); h = make_loop(pitch(h, -9)[:n_(s + 2)] if len(pitch(h, -9)) >= n_(s + 2) else np.tile(pitch(h, -9), 2)[:n_(s + 2)], s, 1.8); sub = np.sin(TAU * per(41.2, s) * t) * (.6 + .4 * np.sin(TAU * per(.125, s) * t)) + .6 * np.sin(TAU * per(43.6, s) * t); br = .5 + .5 * np.sin(TAU * per(.25, s) * t); a = loop_fx(norm(h), lambda q: lp(q, 1400)); b = loop_fx(norm(h), lambda q: bp(q, 1400, 4000)); hi = strings(r, s + 2, (1318, 1397), .3, None, 3); hi = make_loop(hi, s, 1.8); return stereo(a * (.5 + .5 * br)) + widen(b * br * .25) + .5 * stereo(sub) + .12 * norm(hi) * (smooth_rand(s, r, .4, loop=True)[:, None])
@K("panic_rise", n=2, cls="device", desc="panic spikes: blood rush + rising filtered noise, 1.6 s")
def _(r, i): s = 1.6; t = t_(s); e = np.interp(t, [0, 1.0, s], [0, 1, 0]) ** 1.6; x = np.stack([svf(pink(s, r), 180 + 1700 * (t / s) ** 2, 1.4, "bp") for _ in (0, 1)], 1) * e[:, None]; return mix((x, 0, 0), (pan(np.sin(phase(48 + 14 * t)) * e, 0), 0, -5))
@K("sanity_drop", n=2, cls="device", desc="sanity lost: floor drops away, detuned pair sinks (1.8 s)")
def _(r, i): s = 1.8; t = t_(s); f = 196 * np.exp(-t / 1.5); return room(mix((pan(np.sin(phase(f)) * np.exp(-t / .6), -.4), 0, 0), (pan(np.sin(phase(f * 1.032)) * np.exp(-t / .6), .4), 0, 0), (pan(lp(brown(s, r), 200) * np.exp(-t / .4), 0), 0, -6)), "chapel", .4, 1.5, st=True)
@K("sanity_up", cls="device", desc="sanity regained: room air opens, one warm note")
def _(r, i): s = 1.8; t = t_(s); e = np.sin(np.pi * t / s) ** 1.2; return room(mix((np.stack([svf(pink(s, r), 400 + 2600 * (t / s), .8) for _ in (0, 1)], 1) * e[:, None] * .3, 0, -8), (pan(fm(s, 392, 1, .2, .7), 0), .15, 0), (pan(fm(s, 587.3, 1, .15, .6), .2), .28, -5)), "shop", .4, 1, st=True)
# ---------------------------------------------------------------- the building, far away
@F("far_bang", n=5, src=["metalwood|metal", "breaking|hit"], desc="distant metal bang somewhere in the mall")
def _(r, i):
    import m_mech; return room(lp(mix((A("metalwood", ["metal_slam_01", "metal_close_01", "metal_falling_01", "metal_sheet_01", "metal_hit_03"][i]), 0, 0), (m_mech.sheet(r, 70, 60, .5, .3, 1.4), 0, -3), (thump(r, 48, .1, .5), 0, 0)), 900 + 250 * i, 2), "atrium", 1.2, 3, dry=.16)
@F("far_creak", n=4, src=["creaky|creaky", "wood35|"], desc="building settles: long low creak in the steel roof")
def _(r, i):
    import m_mech; s = 2.4; return room(lp(pitch(m_mech.creak(r, s, 30, .25 + .3 * smooth_rand(s, r, 2)), -7 - i)[:n_(s * 1.5)], 1300), "atrium", 1.1, 3, dry=.2)
@F("far_glass", n=2, src=["breaking|glass_falling"], desc="a little glass falls far away")
def _(r, i): return room(lp(A("breaking", f"glass_falling_0{1 + i}"), 3500), "atrium", 1.1, 3, dry=.15)
@F("far_music", n=2, desc="two seconds of a toy playing by itself, three rooms away")
def _(r, i): return room(lp(REG["toy_musicbox_loop"]["fn"](r, 0)[n_(1 + 3 * i):n_(4 + 3 * i)] * seg(3, [(0, 0), (.05, 1), (2.6, .8), (3, 0)]), 1800), "corridor", 1.2, 3, dry=.2)
@F("roof_tick", n=5, cls="foley", src=["metalwood|metal_hit"], desc="roof steel cools: single tick / pop")
def _(r, i):
    x = [(vary(A("metalwood", ["metal_hit_02", "metal_sheet_02", "metal_hit_04", "metal_hit_05", "metal_sheet_06"][i]), r, 3), 0, 0), (dust(r, .4, 60, (2500, 8000), .001, lambda q: np.exp(-q / .08)), .01, -16)]
    if i % 2: x.append((vary(A("metalwood", "metal_hit_02"), r, 3), .11, -9))
    return room(lp(mix(*x), 5200, 1), "atrium", .3, 2.0, dry=.7)
@F("thunder", n=3, cls="impact", src=["rainkres|"], desc="distant thunder through the skylight (5-7 s)")
def _(r, i):
    s = 6.0 + i; t = t_(s); e = np.zeros(len(t)); 
    for k in range(9 + 3 * i): a = r.exponential(1.1); e += np.where(t > a, np.exp(-(t - a) / r.uniform(.25, .9)), 0) * np.minimum(1, np.maximum(0, t - a) / .03) * r.uniform(.2, 1)
    x = brown(s, r); y = svf(x, 700 * np.exp(-t / 1.4) + 90, .7) * e; cr = bp(r.standard_normal(len(t)), 300, 2500) * np.exp(-t / .12) * (i == 2); return room(fades(mix((norm(y), 0, 0), (cr, 0, -14)), .05, 1.5), "atrium", .5, 3, st=False, hpf=40)
@K("time_rewind", cls="device", src=["trev|Reverse"], desc="retry / rewind to checkpoint: tape runs backwards (1.6 s)")
def _(r, i): s = 1.6; t = t_(s); x = make_loop(pink(s + 1, r), s, .2); f = np.interp(t, [0, .2, 1.3, s], [200, 900, 1500, 200]); m = motor(f, r, 12, 8, .9) * np.interp(t, [0, .1, 1.4, s], [0, 1, 1, 0]); v = norm(warp(S("trev", "Reverse")[: n_(4)], np.full(n_(s), 1.8))); nz = norm(bp(x, 700, 7000, 1)) * (.5 + .5 * np.sin(phase(f / 24))) * np.interp(t, [0, .1, 1.4, s], [0, 1, 1, 0]); return stereo(mix((m, 0, -9), (nz, 0, 0), (fit(v, n_(s)) * np.interp(t, [0, .1, 1.4, s], [0, 1, 1, 0]), 0, -7), (tick(r, 900, .006, 210, .1), s - .06, -1)))
