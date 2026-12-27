"""Hands on glass, paper, plastic and on each other; the lens that looks for something; the four notes for every toy, chime, telephone and piano in the building."""
from near import *
import m_mech as mm
G = "Hands, glass, paper"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 16); k.setdefault("cls", "foley"); return sfx(name, **k)
def squeak(a, d, semi=0.0, lo=250, hi=5200): return cut("dc_objects", "Mirror, Wiping", a, a + d, semi, lo, hi, quiet=(13.0, 13.6), red=12)
# ---------------------------------------------------------------- glass
@K("back_down_glass", src=["dc_objects|Window, Mirror, Wiping Squeaks", "red_foley1|R12-62-Bridle and Leather Foley", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="he slides down the locked glass door with his back until he sits: jacket and backpack drag, the pane hums a little, then his weight arrives (1.2 s)")
def _(r, i):
    s = 1.05; t = t_(s); e = np.interp(t, [0, .12, .6, .95, s], [0, .55, .9, 1, .1]); q = shape(squeak(15.15, 1.5, -5, 150, 2600), e, 110); hum = norm(modal(svf(brown(s, r), 420, .7, "bp") * e, [96, 141, 203, 287], [.05, .05, .04, .03], [1, .8, .5, .4])); return room(mix((rub(r, s, e, "heavy", -2, 160, 4200), 0, 0), (fit(q, n_(s)), 0, -9), (rub(r, s, e, "leather", -1, 250, 3500), 0, -10), (hum, 0, -12), (thump(r, 76, .04, .2, .4), 1.03, 0), (mm.pane(r, .5, [(0, .6)], 92), 1.02, -8), (rub(r, .3, bell(.3, .2), "heavy", -3, 120, 2600), 1.03, -6)), "small", .10, .25)
@K("fist_glass", n=5, cls="impact", dist=44, src=["dc_cloth|Swish, Impact, Fight"], desc="he beats with the side of his fist on the locked glass doors; both leaves work against the lock (made for speed .62; up to nine in a row, .24 s apart)")
def _(r, i):
    h = take("dc_cloth", "Swish, Impact", (5.49, 7.03, 11.62, 24.08, 38.90), i, .16, semi=-1 + .5 * (i % 3), hi=2600); return P(room(mix((norm(sat(mm.pane(r, .7, [(.0015, 1), (.045 + .01 * (i % 2), .30)], 76 + 2 * i) * 2.2, 2.2)), 0, 0), (thump(r, 74 + 2 * i, .045, .24, .5), .0015, 1), (h, 0, -3), (mm.sheet(r, 210, 40, .10, .3, .3, 6), .03, -14), (links_lock(r), .05 + .01 * (i % 3), -15)), "shop", .16, .4), .62)
def links_lock(r): return norm(modal(strike(.12, r, .7, .5), [740 * r.uniform(.97, 1.03), 1610, 2900], [.018, .012, .008], [1, .7, .4]))
@K("palm_glass", dist=20, src=["dc_objects|Window, Mirror, Wiping Squeaks", "misc58|Hand_Clap_02"], desc="Mom lays her flat hand on the pane. Not a knock (made for speed .75)")
def _(r, i): return P(room(mix((mm.pane(r, .6, [(0, .6), (.02, .4)], 104), 0, -2), (lp(pitch(A("misc58", "Hand_Clap_02"), -7), 1700)[:n_(.12)], .004, -3), (thump(r, 118, .02, .1, .3), .002, -4), (squeak(17.7, .3, -3, 300, 3000), .10, -17)), "shop", .14, .35), .75)
@K("palm_lens", cls="device", dist=10, src=["misc58|Hand_Clap_01", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="a palm comes down over the lens of the camera one is looking through: skin on the hood, the microphone is covered too (made for speed .7)")
def _(r, i):
    s = .55; e = np.interp(t_(s), [0, .02, .12, s], [0, 1, .5, 0]); return P(mix((lp(pitch(A("misc58", "Hand_Clap_01"), -9), 1100)[:n_(.14)], .0, -1), (thump(r, 92, .035, .2, .5), 0, 0), (lp(rub(r, s, e, "heavy", -5, 60, 900), 700), .01, -5), (tick(r, 1400, .004, 420), .012, -11), (norm(lp(brown(s, r), 180)) * e, .01, -8)), .7)
@K("paper_glass", n=2, dist=12, src=["paperlu|Paper Sound - 1", "paperlu|Paper Sound - 3"], desc="a sheet of paper is laid against a pane and smoothed with four fingers")
def _(r, i):
    s = .42; p = shape(cut("paperlu", f"Paper Sound - {1 + 2 * i}.wav", 0, .9, 0, 300, 9000), np.interp(t_(s), [0, .05, .2, .3, s], [0, 1, .35, .5, 0]), 40); y = [(p, 0, 0), (mm.pane(r, .3, [(0, .3)], 150), .05, -12)] + [(lp(tick(r, r.uniform(700, 1000), .004, 230), 2600), .10 + .018 * k + r.uniform(0, .006), -11 - k) for k in range(4)]
    f = .34; v = bell(f, .45); y.append((norm(svf(white(f, r), 1600 + 2600 * v, .9, "bp") * v), .24, -8)); return dry(mix(*y), .10)
def peel(r, s, v, semi=0.0):
    """adhesive tape coming off its roll: real rip, cut into overlapping grains that follow the hand; the glue sticks and lets go"""
    src = cut("dc_objects", "OBJTape", .07, .43, semi, 250); n = n_(s); o = np.zeros(n); at = 0.0; hold = 0
    while at < s - .02:
        d = r.uniform(.035, .08); k = int(r.integers(0, len(src) - n_(d))); g = src[k:k + n_(d)] * np.hanning(n_(d)) ** .5; add(o, g, at, r.uniform(.55, 1)); at += d * .55
    st = np.clip(.55 + .75 * smooth_rand(s, r, 9, -.4, 1), .12, 1); return norm(svf(o * st * v, 3200 + 9000 * v * st, .7, "lp"))
@K("tape_pull", n=2, dist=14, src=["dc_objects|Rip", "red_foley2|R18-05-Put On and Take Off Coat"], desc="a strip of parcel tape is pulled off the roll and torn over the edge (made for speed 1.5: 1.4 s there; slower it is the strip coming off again)")
def _(r, i):
    s = 1.27; t = t_(s); v = np.interp(t, [0, .04, .3, .5, .62, 1.1, s], [0, .8, 1, .55, .7, 1, .6]); e = cut("dc_objects", "OBJTape", .28, .60, 3, 400); return P(room(mix((peel(r, s, v), 0, 0), (norm(modal(strike(.1, r, .3, .5), [310, 620, 1050], [.02, .012, .008], [1, .5, .3])), .02, -14), (e[:n_(.12)], s + .03, -1), (rub(r, .3, bell(.3), "coat", 1, 300, 4000), s - .1, -20)), "small", .08, .2), 1.5)
# ---------------------------------------------------------------- hands
@K("fingers_fold", n=2, cls="stepsoft", dist=8, src=["red_foley2|R18-05-Put On and Take Off Coat"], desc="fingers find each other and close: skin and the cuff of a cardigan (made for speed 1.2)")
def _(r, i): s = .5; e = np.interp(t_(s), [0, .1, .2, .34, s], [0, .8, .35, 1, 0]); return P(dry(mix((rub(r, s, e, "coat", 0, 220, 3000), 0, 0), (norm(svf(white(s, r), 1100 + 500 * e, .8, "bp") * e ** 1.4), 0, -7), (thump(r, 190, .010, .05, .3), .30, -17))), 1.2)
@K("thumb_on_plastic", n=2, cls="stepsoft", dist=8, desc="a thumb comes down on the back of a phone and stays there (made for speed 1.6)")
def _(r, i): return P(dry(mix((lp(modal(strike(.12, r, .22, .4), np.array([310, 690, 1240, 2100]) * (1 + .05 * i), [.012, .009, .006, .004], [1, .7, .5, .3]), 4000), 0, 0), (norm(svf(white(.16, r), 1500, .9, "bp") * np.exp(-t_(.16) / .05)), .012, -15)), .06), 1.6)
@K("marker_circle", cls="ui", dim="2D", dist=0, src=["dc_objects|Marker, Dry Erase, Squeaking", "dc_objects|Permanent Marker, Writing"], desc="a fat red marker draws one circle on a glossy print, .7 s, and closes it with a squeak")
def _(r, i):
    s = .70; t = t_(s); v = np.interp(t, [0, .03, .35, .6, s], [0, .8, 1, .75, 0]) * (.75 + .25 * np.sin(TAU * t / s * 1.0 - 1)); w = shape(cut("dc_objects", "Permanent Marker, Writing", 5.0, 5.8, -2, 500, 9000), v, 70); q = shape(cut("dc_objects", "Dry Erase, Squeaking", 10.45, 11.1, -4, 600, 6500, quiet=(7.6, 8.2)), np.interp(t, [0, .3, .5, .64, s], [0, .1, .7, 1, 0]), 40); return dry(mix((w[:n_(s)], 0, 0), (norm(svf(white(s, r), 1900 + 1300 * v, 1.1, "bp") * v), 0, -4), (q[:n_(s)], 0, -9), (tick(r, 900, .004, 260), .0, -8)), .08)
@K("lens_hunts", n=2, cls="device", dist=20, desc="Peeky's eye looks for somebody who is not there: the servo runs out, comes back, runs out again, shorter each time (1.1 s). Never ends in the click of `lens`")
def _(r, i):
    o = np.zeros(n_(1.25)); at = .02
    for k, (d, p, q) in enumerate(((.30, 620, 1420), (.24, 1300, 760), (.17, 820, 1240), (.12, 1180, 940), (.07, 980, 1080))):
        d *= r.uniform(.95, 1.05); f = trapz(d, .03, .04, min(p, q) * .9, max(p, q), r, .04); f = f if q > p else f[::-1].copy(); m = norm(motor(f, r, 13, 6, 1.3, .05, .5)) * trapz(d, .012, .03, 0, 1); g = norm(sum((np.pad(tick(r, r.uniform(2200, 4000), .0012, 1100, .02), (int((j + .3) * d * SR / 8), n_(d)))[:n_(d)]) * r.uniform(.4, 1) for j in range(int(3 + 14 * d * 1.6)))); add(o, .55 * m + g * .8, at, .9 ** k); at += d + (.05, .07, .05, .04, 0)[k]
    return room(o, "small", .12, .2)
@K("tock", cls="prop", dist=26, src=["dc_ceramics|Bowl, Ceramic, Pick Up, Put Down", "dc_ceramics|Cookie Jar, Open, Close", "house|clangingglass02", "house|forkonplate01", "more202|Kitchen_08", "more202|Kitchen_09", "more202|Kitchen_12"], desc="two lacquered hands touch and stay: one round, hollow tock, and the smallest answer from the fingers. The whole game walks towards this sound (made for speed .7)")
def _(r, i):
    a = cut("dc_ceramics", "Cookie Jar", 1.655, 1.80, 2, 120, 7000, o=.08, on=True); b = take("dc_ceramics", "Bowl, Ceramic", (7.25,), 0, .22, semi=-1, lo=150, hi=6500); f = np.array([418, 655, 1010, 1530, 2260, 3180]); h = norm(modal(strike(.5, r, .46, .18), f, [.040, .032, .020, .013, .009, .006], [1, .62, .5, .34, .2, .12])); w = norm(modal(strike(.3, r, .30, .3), [212, 330], [.030, .022], [1, .6]))
    n2 = [(porc_hit(r, .5, .55, 1.6, .10, .2), .052, -19), (porc_hit(r, .46, .5, 1.6, .08, .2), .078, -23), (porc_hit(r, .55, .45, 1.8, .08, .2), .112, -27)]; return P(room(mix((h, 0, 0), (a, .0, -7), (b, .001, -8), (w, .001, -5), *n2), "atrium", .15, 1.5), .7)
# ---------------------------------------------------------------- the four notes: E5 C5 A4 G4
FOUR = (76, 72, 69, 67)
def comb(r, f, tau=1.1):
    """steel tine of a small musical box on a wooden lid"""
    F = f * np.array([1, 6.27, 17.55, 2.0]); s = 2.1; x = strike(s, r, .74, .25); y = modal(x, F, np.array([tau, tau * .22, tau * .06, tau * .35]) * (1046 / f) ** .4, [1, .20, .06, .05]); lid = modal(strike(s, r, .4, .5), [335, 610, 980, 1720], [.022, .016, .010, .007], [1, .7, .5, .3]); return mix((fades(norm(y) * np.minimum(1, t_(s) / .0008), 0.0005, .9), 0, 0), (norm(lid), 0, -15), (tick(r, 3900, .0016, 900), 0, -20))
def toyv(r, f):
    """a tired toy: square voice, small paper cone, battery at half"""
    s = .62; t = t_(s); g = f * 2 * (1.004 - .011 * (t / s) ** 2) * (1 + .003 * np.sin(TAU * 5.3 * t)); x = sg.square(phase(g), .42) * adsr(s, .006, .06, .62, .16) * np.exp(-t / .9); return speaker(x + .012 * r.standard_normal(len(t)), "toy") + .10 * fit(tick(r, 1600, .003, 420), len(t))
def phonev(r, f):
    s = .40; t = t_(s); x = (np.sin(TAU * 2 * f * t) + .35 * np.sin(TAU * 4 * f * t) + .12 * np.sin(TAU * 6 * f * t)) * adsr(s, .004, .05, .7, .10); return speaker(x, "cam")
def feltpiano(r, f):
    """an old upright, played softly with one finger"""
    s = 3.4; o = np.zeros(n_(s)); B = .0005
    for c in (-.35, 0, .4):
        for k in range(1, 15):
            q = f * k * np.sqrt(1 + B * k * k) * 2 ** (c / 1200); 
            if q > 9000: break
            t = t_(s); a = np.exp(-.30 * k) * abs(np.sin(np.pi * k / 8.3)) + 1e-4; o += a * np.sin(TAU * q * t + r.uniform(0, 6)) * (.62 * np.exp(-t / (.55 / k ** .5)) + .38 * np.exp(-t / (2.0 / k ** .6)))
    k = norm(modal(strike(.3, r, .22, .6), [98, 187, 322, 540, 890], [.05, .04, .025, .015, .01], [1, .9, .6, .4, .2])); return mix((fades(norm(o), .003, 1.2), .004, 0), (k, 0, -15))
def _notes():
    V = dict(box=(lambda r, f: room(comb(r, 2 * f), "small", .12, .3), "musical box: steel comb, wooden lid"), chime=(lambda r, f: room(mix((bellt(3.0, f, r, 1.5, .8), 0, 0), (thump(r, 210, .015, .08), 0, -18)), "shop", .22, 1.0), "door chime of a shop: struck tube, felt hammer"),
             toy=(lambda r, f: room(toyv(r, f), "small", .10, .2), "tired toy with a paper loudspeaker"), phone=(lambda r, f: phonev(r, f), "ring tone in somebody's pocket"), piano=(lambda r, f: room(feltpiano(r, f), "shop", .18, .8), "old upright behind a wall, one finger"))
    for t, (v, d) in V.items():
        for k in range(4):
            def f(r, i, v=v, k=k): return v(r, hz(FOUR[k]))
            sfx(f"jingle_{t}_{k + 1}", group="The four notes", cls="device" if t != "chime" else "prop", dist=26, desc=(f"note {k + 1} of 4, {d}" if k < 3 else f"note 4 of 4, {d}. Only where the danger is over"))(f)
_notes()
