"""VHS, CRT televisions, projector, security monitors."""
from mat import *
G = "VHS, CRT & projector"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 14); k.setdefault("cls", "foley"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); k.setdefault("dist", 9); k.setdefault("cls", "quietloop"); return loop(name, **k)
def reel(r, sec, f, harm=8): return motor(np.broadcast_to(np.asarray(f, float), n_(sec)).copy(), r, 12, harm, .7, .03, .7)
@K("vhs_insert", src=["taperec|tape_recorder_closing", "lego|Brick"], desc="cassette pushed in: shell rattle, loader motor takes it, carriage drops, drum threads (2.6 s)")
def _(r, i):
    m = motor(trapz(1.0, .12, .2, 70, 230, r, .04), r, 9, 8, .6) * trapz(1.0, .05, .05, 0, 1); d = reel(r, 1.1, np.interp(t_(1.1), [0, .7, 1.1], [60, 900, 900])) * seg(1.1, [(0, 0), (.4, .5), (.8, .6), (1.1, 0)])
    return room(mix((A("lego", "Brick 02"), 0, -6), (A("lego", "Brick 06"), .16, -5), (m, .38, -10), (A("taperec", "closing"), .5, -1), (thump(r, 130, .025, .12), 1.34, -4), (d, 1.45, -17)), "small", .2, .3)
@K("vhs_eject", src=["taperec|tape_recorder_opening"], desc="unthread, carriage up, cassette pops out")
def _(r, i): return room(mix((reel(r, .5, np.interp(t_(.5), [0, .5], [800, 60])) * seg(.5, [(0, .6), (.5, 0)]), 0, -14), (motor(trapz(.9, .1, .1, 70, 210, r, .04), r, 9, 8, .6) * trapz(.9, .05, .05, 0, 1), .35, -10), (A("taperec", "opening"), .55, 0), (A("lego", "Brick 06"), 1.35, -6)), "small", .2, .3)
@K("vhs_button", n=3, src=["clips87|click"], desc="piano-key button on the VCR")
def _(r, i): return mix((A("clips87", ["click19", "click8.", "click47"][i]), 0, 0), (thump(r, 160, .012, .06), 0, -9))
@K("vhs_play", src=["clips87|click"], desc="play: key, solenoid, picture locks")
def _(r, i): return room(mix((A("clips87", "click8."), 0, 0), (tick(r, 800, .006, 190, .1), .22, -2), (reel(r, .8, np.interp(t_(.8), [0, .5, .8], [300, 900, 900])) * seg(.8, [(0, .1), (.4, .7), (.8, 0)]), .2, -15), (bp(r.standard_normal(n_(.35)), 800, 7500) * np.repeat(r.random(22) > .35, SR // 60)[:n_(.35)] * .3, .5, -9)), "small", .15, .2)
@L("vhs_run_loop", desc="VCR transport while a tape plays: drum 30 Hz purr, capstan, faint reel tick (4 s)")
def _(r, i):
    s = 4.0; t = t_(s); d = np.zeros(len(t))
    for k in range(1, 20): d += np.sin(TAU * per(29.97 * k, s) * t + r.uniform(0, 6)) * k ** -.7 * (1.6 if k in (8, 9) else 1)
    n = make_loop(bp(pink(s + 1, r), 400, 6000, 1), s); return norm(d) * .5 + norm(n) * .5 * (.85 + .15 * np.sin(TAU * per(29.97, s) * t)) + .1 * norm(sum(np.sin(TAU * per(f, s) * t) for f in (1480, 2220)))
@L("vhs_rewind_loop", cls="machine", dist=14, desc="rewind at speed: reel whirr, tape flutter, shell chatter (4 s)")
def _(r, i):
    s = 4.0; n = n_(s); f = 612 * (1 + .012 * np.sin(TAU * per(3.5, s) * t_(s))); f = f * round(612 * s) / (f.sum() / SR); p = phase(f); y = np.zeros(n)
    for k in range(1, 9): y += np.sin(k * p + r.uniform(0, 6)) * k ** -1.1 * (1 + .3 * np.sin(p / 12 * (k % 3 + 1)))
    ns = make_loop(bp(white(s + 1, r), 1800, 9000, 1), s); ch = np.zeros(n)
    for q in range(int(s * 17)): add(ch, tick(r, r.uniform(1300, 2400), .003, 480), q / 17 + r.uniform(0, .008), r.uniform(.2, 1))
    return norm(y) * .45 + norm(ns) * .5 * (.6 + .4 * np.sin(p / 12)) + .35 * norm(ch)
@K("vhs_rewind_stop", src=["clips87|click"], desc="rewind hits the leader and stops with a clack")
def _(r, i): s = .55; f = np.interp(t_(s), [0, .35, .5, s], [612, 560, 120, 30]); return room(mix((motor(f, r, 12, 8, .9) * seg(s, [(0, .8), (.4, .7), (s, 0)]), 0, -7), (A("clips87", "click47"), .47, 0), (thump(r, 120, .03, .12), .47, -3)), "small", .2, .25)
@L("vhs_noise_loop", cls="loop", dim="2D", dist=0, src=["static|ScatterNoise"], desc="tape hiss + head-switch buzz + dropouts; lies over every 1996 cassette scene (6 s)")
def _(r, i):
    s = 6.0; t = t_(s); h = make_loop(hshelf(pink(s + 1, r), 3000, 7), s); h = loop_fx(h, lambda q: lp(hp(q, 180), 9500, 2)); sw = np.zeros(len(t)); k = int(s * 60)
    for j in range(k): a = int(j / 60 * SR); sw[a:a + 60] += np.hanning(60) * (1 + .3 * r.normal())
    sw = loop_fx(sw, lambda q: bp(q, 150, 3600, 1)); dr = np.zeros(len(t))
    for a in r.uniform(0, s - .1, 14): m = n_(r.uniform(.004, .05)); add(dr, r.standard_normal(m) * np.hanning(m), a, r.uniform(.2, 1))
    return .8 * norm(h) + .16 * norm(sw) + .22 * loop_fx(dr, lambda q: hp(q, 1200)) + .05 * mains(s, r)
def mains(sec, r): t = t_(sec); return sum(np.sin(TAU * 60 * k * t + k) / k for k in (1, 2, 3, 5))
@K("vhs_glitch", n=5, cls="device", dim="2D", dist=0, src=["static|ScatterNoise"], desc="tracking tear, pitch lurch")
def _(r, i):
    s = r.uniform(.25, .8); t = t_(s); w = 40 * np.cumsum(smooth_rand(s, r, 14, -1, 1)) / SR; car = np.sin(TAU * 420 * t + 6 * np.sin(TAU * 60 * t) + 9 * w); x = .5 * sat(car, 3) * (smooth_rand(s, r, 18) > .5) + r.standard_normal(len(t)) * (smooth_rand(s, r, 25) > .45) * .8; g = .4 + .6 * ((t * 60) % 1 > r.uniform(.2, .6)); return speaker(x * g, "tv")
@K("crt_on", n=2, cls="device", dist=14, desc="CRT television on: degauss thunk, flyback spin-up, static bloom")
def _(r, i):
    s = 1.5; t = t_(s); dg = np.sin(TAU * 60 * t) * np.exp(-t / .16) + .5 * np.sin(TAU * 180 * t) * np.exp(-t / .12) + .25 * sat(np.sin(TAU * 120 * t), 5) * np.exp(-t / .1); fb = tone(s, 15734 * (1 - .35 * np.exp(-t / .12))) * seg(s, [(0, 0), (.1, 1), (.9, .7), (s, 0)]); st = hp(r.standard_normal(len(t)), 5000) * np.exp(-((t - .3) / .16) ** 2) + dust(r, s, 150, (5000, 14000), .0008, lambda q: np.exp(-((q - .3) / .3) ** 2))
    return room(mix((click2(r, 1200, .03, 220, .006), 0, 0), (norm(dg), .03, -1), (norm(fb), .05, -20), (norm(st), .02, -13)), "small", .15, .2)
@K("crt_off", n=2, cls="device", dist=14, desc="CRT off: clack, picture collapses, static crackle on the glass")
def _(r, i):
    s = 1.0; t = t_(s); fb = tone(s, 15734 * np.exp(-t / .5)) * np.exp(-t / .09); return room(mix((click2(r, 1000, .026, 190, .006), 0, 0), (thump(r, 95, .03, .14), .01, -4), (norm(fb), 0, -17), (dust(r, s, 170, (4500, 14000), .0009, lambda q: np.exp(-q / .22)), .04, -8), (hp(r.standard_normal(len(t)), 6000) * np.exp(-t / .12), .03, -20)), "small", .15, .2)
@L("crt_whine_loop", dist=6, desc="CRT idle: 15.7 kHz line whine (soft) + 60 Hz deflection buzz, 2 s")
def _(r, i): s = 2; t = t_(s); b = np.zeros(len(t)); [b.__iadd__(np.sin(TAU * 60 * k * t + r.uniform(0, 6)) * k ** -.6) for k in range(1, 40)]; return .16 * np.sin(TAU * per(15734, s) * t) * (1 + .05 * np.sin(TAU * 60 * t)) + .5 * norm(loop_fx(b, lambda q: hp(q, 200))) + .10 * make_loop(bp(white(s + 1, r), 1000, 8000, 1), s)
@L("tv_static_loop", cls="loop", dist=14, src=["static|ScatterNoise"], desc="detuned TV: snow through a small speaker (5 s)")
def _(r, i): s = 5; x = make_loop(white(s + 1, r), s); t = t_(s); return loop_fx(x * (1 + .12 * sg.square(TAU * 60 * t, .1)), lambda q: speaker(q, "tv")) + .05 * mains(s, r)
@K("tv_channel", n=3, cls="device", dist=14, src=["clips87|click"], desc="channel / CCTV switch: click, burst of snow, sync")
def _(r, i): s = .3; g = np.repeat(r.random(20) > .3, SR // 60)[:n_(s)]; return speaker(mix((tick(r, 1500, .004, 300), 0, 0), (r.standard_normal(n_(s)) * g * seg(s, [(0, 1), (.2, .7), (s, 0)]), .005, -9), (tone(.12, 60 * 7) * np.exp(-t_(.12) / .04), .2, -12)), "tv")
@L("tv_wall_loop", cls="loop", dist=22, src=["radio|radio_news", "crowdshout|crowd", "kids|children"], desc="VoltHouse TV wall: 24 sets of whine, buzz and unintelligible chatter (8 s)")
def _(r, i):
    s = 8; o = np.zeros(n_(s))   # reversed, overlapped CC0 speech: natural voices, no words
    for k, (key, p, a) in enumerate((("radio", "radio_news", 22), ("radio", "radio_news", 41), ("crowdshout", "crowd", 2), ("kids", "children", 0), ("radio", "radio_news", 55))):
        v = S(key, p, a, a + s + 1.2)[::-1]; v = make_loop(np.tile(v, 2), s, .8); o += loop_fx(norm(v), lambda q: speaker(q, "tv")) * r.uniform(.35, .7)
    return loop_room(norm(o) + .05 * norm(np.tile(REG["crt_whine_loop"]["fn"](r, 0), 4)) + .06 * norm(np.tile(REG["tv_static_loop"]["fn"](r, 0), 2)[:n_(s)]), "shop", .5, st=False)
# projector: 24 fps claw + shutter + sprocket film flap + lamp fan
def proj(r, sec, fps, flap=1.0):
    n = n_(sec); f = np.broadcast_to(np.asarray(fps, float), n); ph = np.cumsum(f) / SR; k = np.nonzero(np.diff(np.floor(ph), prepend=-1) > 0)[0]; x = np.zeros(n); fl = np.zeros(n)
    for j, a in enumerate(k):
        T = SR / f[a]
        for o, g, h in ((0, 1, .85), (.23, .45, .7), (.5, .6, .8), (.77, .3, .6)):
            b = int(a + o * T + r.normal(0, 14)); 
            if 0 <= b < n - 200: z = strike(.004, r, h, .8); x[b:b + len(z)] += z[:n - b] * g * r.normal(1, .1)
        b = a + int(.3 * T); m = n_(.012); 
        if b + m < n: fl[b:b + m] += r.standard_normal(m) * np.hanning(m) * r.uniform(.5, 1)
    y = modal(x, [310, 720, 1240, 1980, 2900, 4300, 6300], [.007, .006, .005, .004, .003, .002, .0015], [.8, 1, .9, .8, .7, .5, .35]); return norm(y) + .22 * flap * norm(bp(fl, 1200, 7000, 1))
@L("projector_loop", cls="machine", dist=18, src=["house|computerfans"], desc="35 mm projector running: claw, shutter, film flap, lamp fan (5 s)")
def _(r, i):
    s = 5; p = proj(r, s + 1, 24); p = make_loop(p, s, .25); fan = loop_fx(make_loop(S("house", "computerfans01", 3, 4 + s), s), lambda q: bp(q, 120, 3500, 1)); return p + .30 * norm(fan) + .07 * mains(s, r)
@K("projector_start", cls="prop", dist=22, src=["clips87|click"], desc="projector switched on and runs up (2.4 s)")
def _(r, i): s = 2.4; f = np.interp(t_(s), [0, 1.4, s], [2, 24, 24]); return room(mix((A("breaker", "switch on"), 0, -4), (proj(r, s, f) * seg(s, [(0, .4), (1.4, 1), (2.0, 1), (s, 0)]), .08, 0), (motor(f * 9, r, 9, 7, .5) * seg(s, [(0, 0), (.3, 1), (2, .7), (s, 0)]), .05, -12)), "shop", .2, .4)
@K("projector_stop", cls="prop", dist=22, desc="film runs out: tail slaps the reel, motor coasts down (3 s)")
def _(r, i):
    s = 3.0; f = np.interp(t_(s), [0, .8, 2.6, s], [24, 24, 2, 1]); x = [(proj(r, s, f) * seg(s, [(0, 1), (.8, .8), (2.7, .2), (s, 0)]), 0, -2)]; t = .15
    for k in range(9): x.append((lp(norm(clap(r, dict(f=1500, q=1, tau=.005, flat=1))), 7000), t, -3 - .6 * k)); t += .13 * (1 + .14 * k)
    return room(mix(*x), "shop", .2, .5)
@K("slide_change", n=2, src=["clips87|click", "bmac_mech|squeakyclick"], desc="slide carousel advance")
def _(r, i): return mix((A("bmac_mech", "squeakyclick1"), 0, -2), (A("bmac_mech", "squeakyclick2"), .28, 0), (motor(trapz(.3, .05, .05, 80, 260), r, 7, 6, .5), .02, -16))
