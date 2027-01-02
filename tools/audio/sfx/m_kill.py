"""The eight deaths. Everything here is dry, close and small: one hears a tailor at work, not a wound. The frightening thing is that each sound is known from
a sewing table or a doctor's hand. Lengths follow Story/Deaths/Death1..8.cs; the calls play them at .8 to 1.3 speed."""
from near import *
G = "The deaths (dry, close, quiet)"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 12); k.setdefault("cls", "foley"); return sfx(name, **k)
_sn = []
def stalks():
    """single cracks of a celery stalk, the loudest first"""
    if not _sn:
        x = hp(S("dc_gore", "Celery"), 150); o = []
        for h in hits(x, -15, .10, .005, .12):
            h = h[:n_(.32)]; a = int(np.argmax(np.abs(h)))
            if n_(.03) < len(h): o.append((np.abs(h).max(), norm(fades(h, .002, .06))))
        o.sort(key=lambda q: -q[0]); _sn.extend(q for _, q in o[:22])
    return _sn
CEL = ["dc_gore|Celery"]
# ---------------------------------------------------------------- 1 the hug
@K("kill_breath_out", cls="human", src=["breath_tired|breathing tired", "creature2|monster_19", "nhfea|as_h_breath", "red_foley2|R18-05-Put On and Take Off Coat"], desc="D1: the air is pressed out of him inside the hug: one long push through the nose and a closed throat, coat and fur give way (.75 s, then nothing)")
def _(r, i):
    import m_human; s = .78; t = t_(s); e = np.interp(t, [0, .05, .16, .42, .66, s], [0, .55, 1, .62, .2, 0]); b = m_human.breath(r, s, "out", 1.2, .12); b = fit(b, n_(s)) * e ** .5
    th = formants(glottis(np.interp(t, [0, .2, .45, s], [92, 88, 64, 48]), r, .10, .3, tilt=1100) * np.interp(t, [0, .3, .42, .58, .66, s], [0, 0, .5, .9, .0, 0]), [420, 980, 2300, 3300]); return dry(mix((norm(b), 0, 0), (norm(th), 0, -17), (rub(r, .5, bell(.5, .3), "coat", -2, 90, 2600), 0, -9), (norm(fur(r, .6, bell(.6, .35), .5, 1.5)), 0, -12)))
@K("kill_rib", n=6, cls="prop", src=["dc_gore|Breaking Bones, Simulated Using Celery Sticks"], desc="D1: one rib. A crack heard through the chest: short, dull, with a small wet edge (celery, no low boom)")
def _(r, i):
    c = stalks(); a = pitch(c[(i * 3) % len(c)], -5.5 + .5 * (i % 3)); b = pitch(c[(i * 3 + 7) % len(c)], -9); return dry(mix((lp(a, 3400 + 300 * (i % 3)), 0, 0), (lp(b, 1100), .004 + .007 * (i % 2), -2), (thump(r, 128 + 9 * i, .016, .09, .3), .001, -5), (lp(c[(i * 3 + 11) % len(c)], 5200), .028 + r.uniform(0, .02), -13)), .04)
@K("kill_gravel", n=6, src=["dc_gore|Breaking Bones, Flesh Crunching", "foot_tiny|gravel"], desc="D1: laid under each rib: one careful step on gravel, .2 s")
def _(r, i):
    g = hits(S("foot_tiny", "gravel"), -22, .05, .004, .16); k = 1.0 + 1.55 * i + r.uniform(0, .3); f = cut("dc_gore", "Flesh", k, k + .2, -3, 250, 3600, i=.002, o=.12); e = np.exp(-t_(.2) / .055)
    return dry(mix((lp(pitch(fit(g[i % len(g)], n_(.24)), -1.5 + .6 * (i % 4)), 5200), 0, 0), (norm(fit(f, n_(.2)) * e), .006, -5)), .04)
@K("kill_stroke", n=3, src=["red_foley2|R18-05-Put On and Take Off Coat"], desc="D1: a glove strokes once over the back of the head, slowly, the way one calms a child (.6 s)")
def _(r, i):
    s = .62; e = bell(s, .34, 1.1); h = norm(fibre(r, s, e, 45, (1300, 2700), .25)); return dry(mix((rub(r, s, e, "coat", -1, 200, 4200), 0, 0), (norm(fur(r, s, e, .62, .8)), 0, -3), (h, 0, -9)))
# one heavy drop
def drop(r, i, on="vinyl"):
    a = pitch(A("water40", ("slime_04", "slime_09", "slime_12", "slime_15")[i % 4]), 2 + i % 3)[:n_(.07)]; a = lp(norm(fades(a, .001, .05)), 2600); f = {"vinyl": (235, .010), "porc": (640, .008)}[on]; t = t_(.05)
    pl = np.sin(phase((430 + 60 * i) * (1 + .9 * t / .05))) * np.exp(-t / .009) * np.minimum(1, t / .002); b = modal(strike(.12, r, .28, .3), np.array([1, 2.3, 3.9]) * f[0] * r.uniform(.94, 1.06), [f[1], f[1] * .6, f[1] * .4], [1, .5, .25]); return mix((norm(b), 0, 0), (a, .001, -4), (pl, .006, -13))
@K("kill_drop", n=5, src=["water40|slime_"], desc="D1, D5, D8: a single thick drop lands on the round sticker or on the plinth. No splash")
def _(r, i): return dry(drop(r, i, "porc" if i in (2, 4) else "vinyl"), .07)
@K("kill_wipe", n=4, src=["red_foley2|R18-05-Put On and Take Off Coat", "towel|wet_towel_on_floor-0"], desc="D1, D3, D4: a glove is wiped on fur, one short stroke (.4 s), a little damp")
def _(r, i):
    s = .36 + .03 * i; e = bell(s, .28, .9); return dry(mix((rub(r, s, e, "coat", 1, 250, 5200), 0, 0), (norm(fur(r, s, e, .9, 1.6)), 0, -2), (lp(pitch(A("towel", f"floor-{2 + i:02d}"), 3)[:n_(.12)], 1500), .05, -15)))
# ---------------------------------------------------------------- 2 the tape measure
CLO = ["dc_paper|Slow", "dc_cloth|Glove Slap", "red_foley1|R12-62"]
def oilcloth(r, s, e, semi=0.0):
    """waxed ribbon through finger and thumb: a dry hiss, the printed lines as a faint purr"""
    p = shape(cut("dc_paper", "Paper, Slow", .1, 1.6, -4 + semi, 700, 9000), e, 90); return mix((norm(fibre(r, s, e, 70, (1500, 3300), .22)), 0, 0), (p, 0, -6), (rub(r, s, e, "leather", 2 + semi, 500, 6000), 0, -9))
def taut(r, f=230):
    """the tape comes taut between two hands: a flat, padded flick"""
    g = lp(pitch(cut("dc_cloth", "Glove Slap", .0, .2), 2), 5200); t = t_(.12); w = np.sin(phase(f * (1 + .25 * np.exp(-t / .01)))) * np.exp(-t / .020) + .5 * np.sin(phase(f * 2.02 * np.ones(len(t)))) * np.exp(-t / .012); return mix((g, 0, 0), (norm(w), .001, -7))
@K("kill_tape", n=3, src=["dc_cloth|Glove Slap", "dc_paper|Paper, Slow", "red_foley1|R12-62-Bridle and Leather Foley"], desc="D2: an oil-cloth tape measure is drawn out between two hands and comes taut with a soft flick; the brass end ticks (1.1 s)")
def _(r, i):
    s = .92 + .05 * i; t = t_(s); e = np.interp(t, [0, .08, .3, .55, .8, s], [0, .5, .35, .95, .55, 0]); return dry(mix((hshelf(oilcloth(r, s, e), 5200, -6), 0, -4), (tick(r, 5200, .004, 1500, .04), .03, -13), (tick(r, 4700, .003, 1300, .04), .07, -19), (taut(r, 215 + 15 * i), s - .03, 0)), .06)
@K("kill_tape_tight", n=3, cls="prop", src=["dc_cloth|Glove Slap", "red_foley1|R12-62-Bridle and Leather Foley"], desc="D2: he draws it to the number he wants: .3 s of waxed cloth creeping over itself, under tension, stops dead")
def _(r, i):
    s = .31 + .02 * i; t = t_(s); v = np.interp(t, [0, .03, .22, s - .02, s], [0, .7, 1, .8, 0]); c = friction(s, r, .22 + .2 * v, .8 * v, 210 + 150 * t / s, 7, .5); l = rub(r, s, v, "leather", 4, 400, 5200); return dry(mix((l, 0, 0), (norm(lp(hp(c, 260), 4200)) * v, 0, -6), (norm(fibre(r, s, v, 110, (1300, 3000), .5)), 0, -5), (taut(r, 300) , s - .02, -6)), .04)
@K("kill_tape_snap", n=2, cls="prop", src=["dc_cloth|Glove Slap", "snaps|snap_of_the_fingers2", "snaps|snap_of_the_fingers3"], desc="D2, the cut itself: the tape is pulled shut. One flat snap and nothing after it")
def _(r, i):
    s = .11; t = t_(s); v = (t / s) ** 1.5; return mix((norm(fibre(r, s, v, 150, (1600, 4200), .5)), 0, -9), (taut(r, 265 + 25 * i), s - .004, 0), (lp(pitch(A("snaps", f"fingers{2 + i}"), -7), 2600)[:n_(.07)], s, -5), (thump(r, 120, .014, .07, .3), s, -5))
# ---------------------------------------------------------------- 3 needle and thread
@K("kill_thread", n=2, desc="D3: held up to the light, yellow waxed thread runs off a wooden reel (.85 s), stops with a tiny tug")
def _(r, i):
    s = .84; t = t_(s); v = np.interp(t, [0, .06, .35, .62, .8, s], [0, .6, 1, .9, .35, 0]); y = [(norm(fibre(r, s, v, 210, (2400, 5200), .7)), 0, 0)]; at = .05
    while at < s - .06: y.append((norm(modal(strike(.05, r, .5, .4), [820 * r.uniform(.9, 1.1), 1640, 2900], [.004, .003, .002], [.6, .8, .5])), at, -17 - r.uniform(0, 9))); at += r.uniform(.055, .1) / (.35 + float(v[n_(at)]))      # the reel turns on its pin
    y.append((norm(fibre(r, .05, np.linspace(1, 0, n_(.05)), 260, (2600, 4600), .3)), s, -8)); return dry(mix(*y), .05)
@K("kill_needle", n=3, src=["dc_objects|Pillow, Drop"], desc="D3: the needle goes in: a pop like a thimble pushing through felt, no more")
def _(r, i):
    p = lp(cut("dc_objects", "Pillow, Drop", .0, .12, 5 + i), 1500); t = t_(.03); q = svf(r.standard_normal(len(t)), 1500 + 200 * i, 2.2, "bp") * np.exp(-t / .0035); return dry(mix((norm(q), .012, 0), (tick(r, 3900 + 300 * i, .0016, 700, .03), .010, -9), (p, 0, -5), (norm(fibre(r, .09, bell(.09, .3), 120, (900, 1500), .3)), .02, -10)), .05)
@K("kill_thread_skin", n=3, cls="prop", src=["dc_cloth|Glove Slap", "red_foley1|R12-62-Bridle and Leather Foley"], desc="D3: the thread is pulled through and through (.85 s): a low zip that rises while it gets shorter, and stops against the knot")
def _(r, i):
    s = .82 - .05 * i; t = t_(s); v = np.interp(t, [0, .05, .3, .5, s - .07, s], [0, .5, .8, .7, 1, 0]); up = .55 + .75 * (t / s) ** 1.6; n = len(t); z = r.standard_normal(n); tw = .25 + .75 * np.maximum(0, np.sin(phase(96 * up * (.5 + .7 * v)))) ** 2.2
    y = svf(z * tw, 760 * up, 2.2, "bp") + .7 * svf(z * tw, 1850 * up, 1.6, "bp") + .10 * svf(z * tw, 4300 * up, 1.2, "bp"); return dry(mix((norm(lp(y * v ** .8, 5200, 1)), 0, 0), (rub(r, s, v, "leather", -3, 200, 2200), 0, -8), (lp(taut(r, 170), 1400), s - .02, -9)), .04)
# ---------------------------------------------------------------- hands
@K("kill_grip", n=4, src=["dc_objects|Pillow, Fluff", "red_foley1|R12-62-Bridle and Leather Foley", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="D3, D4, D6, D7: gloved fingers take hold and close (.25 s). Firm, careful")
def _(r, i):
    s = .27; e = bell(s, .3); p = take("dc_objects", "Pillow, Fluff", (5.04, 5.31, 5.58, 7.87), i, .12, semi=2, hi=1700); return dry(mix((p, .02, 0), (rub(r, s, e, "heavy", 1, 250, 4200), 0, -5), (rub(r, .22, bell(.22, .6), "leather", -1, 300, 3800), .07, -10)), .05)
@K("kill_joint", n=3, cls="prop", src=["red_foley1|R12-62-Bridle and Leather Foley"], desc="D4: a joint is turned past where it goes, slowly (.85 s): sinew creaks, two small knuckles, a dull one at the end")
def _(r, i):
    s = .82; t = t_(s); v = np.interp(t, [0, .2, .6, .74, s], [0, .4, .8, 1, 0]); c = stalks(); cr = friction(s, r, .05 + .05 * v, .7 * v, 62 + 26 * t / s, 5, .7); y = [(norm(lp(hp(cr, 140), 1900)) * v, 0, -8), (rub(r, s, v, "leather", -6, 160, 1700), 0, -7)]
    for a, g, q in ((.30 + .03 * i, -9, 0), (.47 - .02 * i, -7, 3), (.70, 0, 6)): y.append((fades(lp(pitch(c[(q + i) % len(c)], -4 - .8 * i), 2600)[:n_(.13)], .001, .06), a, g))
    return dry(mix(*y, (thump(r, 150, .013, .07, .3), .702, -7)), .04)
@K("kill_joint_last", n=2, cls="prop", src=["dc_gore|Neck, Snap"], desc="D4, D5: and then it gives: one sharp crack (.15 s). Dry")
def _(r, i):
    c = stalks(); return dry(mix((lp(pitch(c[i], -3), 6500), 0, 0), (lp(pitch(c[4 + i], -8), 2200), .006, -2), (lp(pitch(cut("dc_gore", "Neck", .02, .3), -5), 4200)[:n_(.12)], .0, -5), (thump(r, 105, .02, .1, .3), .002, -4), (lp(c[9 + i], 3500), .05, -12)), .04)
# ---------------------------------------------------------------- 5 the stand
@K("kill_rod", n=3, cls="prop", dist=14, src=["dc_mech|Wrench"], desc="D5: a display stand is let up one hole: spring pin, steel tube. Behind him, and every time higher")
def _(r, i):
    a = take("dc_mech", "CU_Wrench", (29.33, 30.51, 31.30), i, .10, semi=-4, lo=300, hi=9000); tube = modal(strike(.22, r, .7, .4), np.array([412, 1110, 2140, 3480]) * (1 + .015 * i), [.028, .022, .015, .01], [1, .8, .5, .3]); return room(mix((a, 0, 0), (norm(tube), .001, -4), (tick(r, 1900, .003, 420), .038, -3), (norm(modal(strike(.2, r, .6, .4), [430, 1150, 2200], [.022, .016, .01], [1, .7, .4])), .04, -8)), "small", .10, .2)
@K("kill_rod_up", cls="impact", dist=16, src=["dc_mech|Wrench", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="D5: the tube shoots up into its place and carries him: steel slide, one stop, his weight on it (.35 s)")
def _(r, i):
    s = .13; t = t_(s); v = (t / s) ** .7; f, d, a = plate_modes(np.random.default_rng(4), 520, 30, .05); sl = modal(svf(r.standard_normal(len(t)), 1700 + 3800 * v, .9, "bp") * v, f, np.minimum(d, .03), a); return room(mix((norm(sl), 0, -7), (norm(modal(strike(.3, r, .6, .6), [296, 640, 1180, 2050, 3300], [.045, .035, .02, .014, .01], [1, .8, .6, .5, .3])), s, -2), (thump(r, 84, .03, .16, .4), s, 0), (take("dc_mech", "CU_Wrench", (30.12,), 0, .1, semi=-7), s, -6), (rub(r, .25, bell(.25, .2), "heavy", -3, 150, 2500), s, -9)), "small", .10, .2)
@K("kill_dust", n=4, cls="stepsoft", src=["red_foley2|R18-05-Put On and Take Off Coat"], desc="D5: two fingers flick dust from a shoe, twice (.45 s). D6: a hand brushes the carpet flat")
def _(r, i):
    y = []
    for k, a in enumerate((0, .21)): s = .15 + .02 * (i % 2); e = bell(s, .25, .8); y += [(rub(r, s, e, "coat", 4 - k, 500, 7000), a, -2.5 * k), (norm(fibre(r, s, e, 60, (1900, 3800), .3)), a, -7 - 2 * k)]
    return dry(mix(*y))
# ---------------------------------------------------------------- 6 pulled into the dark
@K("kill_drag", n=3, cls="prop", dist=16, src=["kenney_rpg|beltHandle2", "red_foley2|R18-14-Heavy Clothing Movement in Room", "red_foley2|R18-34-Drag Body Across Floor"], desc="D6: one pull at the ankles over carpet: a whole body, coat and backpack, .6 s")
def _(r, i):
    s = .58; e = np.interp(t_(s), [0, .07, .22, .4, s], [0, 1, .85, .45, 0]); a = (.35, 1.6, 2.9)[i]; b = shape(cut("red_foley2", "R18-34", a, a + .8, -2, 90, 2400), e, 120); return room(mix((b, 0, 0), (rub(r, s, e, "heavy", -4, 120, 2200), 0, -3), (thump(r, 70, .03, .16, .4), .03, -4), (norm(lp(brown(s, r), 300)) * e, 0, -8), (backp(r), .09, -15)), "small", .07, .2)
def backp(r): return norm(lp(cut("kenney_rpg", "beltHandle2"), 3200))
@K("kill_nails", n=3, cls="prop", dist=14, src=["red_foley2|R18-34-Drag Body Across Floor"], desc="D6: ten fingernails over carpet: they skip from loop to loop, slower and slower, and let go (.7 s)")
def _(r, i):
    s = .72; n = n_(s); o = np.zeros(n)
    for f in range(8):
        t = r.uniform(0, .03); v = r.uniform(.8, 1.15); fr = r.uniform(900, 1900)
        while t < s - .06:
            u = t / s; k = 64 * v * (1 - .55 * u); w = n_(.006); g = svf(r.standard_normal(w), fr * r.uniform(.9, 1.1), 2.2, "bp") * np.exp(-np.arange(w) / (w * .22)); add(o, g, t, (1 - u) ** .7 * r.uniform(.35, 1) * min(1, t / .03 + .2)); t += r.uniform(.8, 1.2) / k
    e = np.interp(t_(s), [0, .04, .3, s], [0, 1, .6, 0]); return dry(mix((norm(o), 0, 0), (shape(cut("red_foley2", "R18-34", 3.2 + .3 * i, 4.2 + .3 * i, 2, 500, 4200), e, 60), 0, -11)), .06)
# ---------------------------------------------------------------- 7, 8
@K("kill_lids", n=2, cls="stepsoft", dist=6, src=["water40|slime_0"], desc="D7: two fingertips open his eyelids. The smallest sound of the game")
def _(r, i):
    w = lambda k, s: norm(fades(bp(wet(r, 2 + 5 * k + i, 9, 7000), 900, 6500, 1)[:n_(.035)], .001, .03)); y = np.zeros(n_(.16)); [add(y, norm(svf(r.standard_normal(n_(.004)), r.uniform(1900, 3600), 3, "bp") * np.exp(-np.arange(n_(.004)) / 40)), .02 + .011 * k + r.uniform(0, .004), r.uniform(.3, 1) * .8 ** k) for k in range(7)]; return mix((y, 0, 0), (w(0, 0), .012, -3), (w(1, 0), .05, -8))
SH = ["dc_objects|Scissors, Snipping", "red_foley4|R27-04", "dc_objects|Scissors Cutting Cardboard"]
def blades(r, i, s, e, semi):
    """two long blades on each other: recorded knife slide, spread over the movement"""
    a = (14.95, 9.66, 28.58)[i % 3]; x = pvoc(cut("red_foley4", "R27-04", a, a + .28, semi, 900), s / (.28 / 2 ** (semi / 12)) * 1.05); return shape(x, e, 45)
def steel(r, sec=.4): return norm(modal(strike(sec, r, .85, .3), np.array([1240, 2310, 3420, 5170, 7300]) * r.uniform(.99, 1.01), [.022, .030, .024, .016, .010], [.3, 1, .8, .6, .4]))
@K("kill_shears_open", n=2, cls="prop", src=["dc_objects|Scissors, Snipping", "red_foley4|R27-04-Knives Hit and Slide"], desc="D8: ten inches of tailor's shears open beside the ear: the long slide, the bows click (.4 s)")
def _(r, i): s = .34; e = np.interp(t_(s), [0, .05, .22, s], [0, .55, 1, 0]); return dry(mix((blades(r, i, s, e, -3), 0, -4), (norm(fibre(r, s, e, 30, (3000, 5600), .1)), 0, -16), (take("dc_objects", "Scissors, Snipping", (9.72, 14.42), i, .06, semi=-7), s - .03, -2), (steel(r), s - .03, -13)), .08)
@K("kill_shears", n=3, cls="prop", src=["dc_objects|Scissors Cutting Cardboard", "dc_objects|Scissors, Snipping", "red_foley4|R27-04-Knives Hit and Slide"], desc="D8: and close, slowly, through something that is not cloth: shear, a small resistance, tip on tip (.45 s)")
def _(r, i):
    s = .36; t = t_(s); e = np.interp(t, [0, .04, .2, .32, s], [0, .6, .75, 1, .3]); c = shape(cut("dc_objects", "Cutting Cardboard", 1.25 + .1 * i, 1.75 + .1 * i, -4, 200, 3000), bell(s, .6), 30); return dry(mix((blades(r, i + 1, s, e, -2), 0, -7), (c, 0, -8), (take("dc_objects", "Scissors, Snipping", (31.22, 49.75, 59.50), i, .16, semi=-6), s - .05, 0), (steel(r), s, -13), (tick(r, 1500, .003, 380), s + .01, -8)), .08)
