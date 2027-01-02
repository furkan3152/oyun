"""The apartment, the bedroom, the night in the closet, the washroom and the first birds. Slow, near, nobody else awake."""
from near import *
import m_mech as mm
G = "House, bed, morning"
def K(name, **k): k.setdefault("group", G); k.setdefault("dist", 12); k.setdefault("cls", "foley"); return sfx(name, **k)
def L(name, **k): k.setdefault("group", G); return loop(name, **k)
def coils(r, a, s, e, semi=-4): return shape(cut("gold39", "Spring", a, a + s * 2 ** (semi / 12) + .1, semi, 160, 3600), e, 90)[:n_(s)]
def pillow(k, semi=0): return take("dc_objects", "Pillow, Fluff", (5.04, 7.87, 8.66, 5.58), k, .2, semi=semi, hi=1800)
# ---------------------------------------------------------------- slat door
def slats(r, s, e):
    """twenty loose wooden slats in a frame, breathing"""
    o = np.zeros(n_(s)); at = .03
    while at < s - .05: v = float(e[n_(at)]); add(o, modal(strike(.05, r, .45, .5), np.array([720, 1330, 2150]) * r.uniform(.85, 1.2), [.007, .005, .003], [1, .7, .4]), at, r.uniform(.1, 1) * (.2 + v)); at += r.exponential(.075) / (.3 + v)
    return norm(o)
@K("slat_door_move", n=2, cls="prop", dist=14, src=["red_creaks|R29-31-Slow Wood Floor Creaks"], desc="the slatted closet door is drawn shut from inside, very slowly: wood on carpet, slats tremble, one hinge (1.7 s)")
def _(r, i):
    s = 1.66; t = t_(s); e = np.interp(t, [0, .25, .7, 1.1, 1.5, s], [0, .7, 1, .65, .5, 0]) * (.8 + .2 * smooth_rand(s, r, 4)); a = (1.42, 7.25)[i]; c = shape(cut("red_creaks", "R29-31", a, a + 1.15, -1, 200, 4200, quiet=(2.45, 3.1)), np.interp(np.linspace(0, 1, n_(1.1)), [0, .3, .7, 1], [0, 1, .6, 0]), 160)
    return room(mix((norm(svf(white(s, r), 420 + 700 * e, .7, "bp") * e), 0, -5), (c, .22, -3), (slats(r, s, e), 0, -11), (norm(lp(brown(s, r), 240)) * e, 0, -12)), "small", .14, .3)
@K("slat_door_click", n=2, dist=12, src=["red_foley3|R22-43-Small Wood Drawer Close"], desc="the ball catch of the closet door: wood, then a small round click")
def _(r, i): return room(mix((cut("red_foley3", "R22-43", (2.08, 5.51)[i], (2.24, 5.68)[i], 3, 90, 5000), 0, 0), (tick(r, 1900, .003, 520), .022, -4), (slats(r, .25, np.linspace(1, 0, n_(.25))), .02, -13)), "small", .14, .25)
# ---------------------------------------------------------------- chairs
@K("chair_pull", cls="prop", dist=20, src=["red_creaks|R17-41-Wooden Chair", "red_foley2|R22-34-Light Wood Creaks"], desc="over the radio, in a room where nobody should be: a wooden chair is drawn over the floor and stops half way (1.1 s). It never arrives")
def _(r, i):
    s = .98; t = t_(s); e = np.interp(t, [0, .05, .3, .5, .8, s - .02, s], [0, .8, .6, 1, .75, .9, 0]); a = shape(cut("red_creaks", "Chair", 3.25, 4.35, -2, 130, 5200), e, 70); jd = .45 + .55 * np.maximum(0, np.sin(phase(34 * (.6 + .5 * e)))) ** 1.6; st = friction(s, r, .12 * e, .8 * e, 178 + 30 * smooth_rand(s, r, 4), 9, .4); st = modal(st, [176, 392, 655, 1120], [.02, .016, .011, .007], [1, .9, .6, .35]); return room(mix((fit(a, n_(s)) * jd, 0, 0), (norm(st) * e * jd, 0, -4), (thump(r, 132, .018, .1), 0, -9), (cut("red_foley2", "R22-34", .85, 1.2, -3, 200, 3000), .98, -17)), "small", .20, .35)
@K("chair_scrape", n=2, cls="prop", dist=22, src=["dc_objects|Chair Scrapes", "red_creaks|R17-41-Wooden Chair", "red_foley1|R17-26-Canvas Bag", "red_foley2|R22-34-Light Wood Creaks"], desc="the director's chair is pushed back, canvas and beech, and goes over (made for speed .8; the fall itself is prop_drop)")
def _(r, i):
    s = .36; e = np.interp(t_(s), [0, .03, .15, .3, s], [0, 1, .8, .5, 0]); a = shape(cut("dc_objects", "Chair Scrapes", .5 + i, .95 + i, 2, 220, 5200), e, 60); return P(room(mix((a[:n_(s)], 0, -3), (shape(cut("red_creaks", "Chair", 4.4 + .1 * i, 4.9 + .1 * i, 1, 150, 5200), e, 50)[:n_(s)], 0, 0), (rub(r, .35, bell(.35, .3), "canvas", 0, 200, 3500), .08, -8), (cut("red_foley2", "R22-34", 12.84, 13.12, -2, 200, 4200), .30, -9), (thump(r, 150, .02, .1), .02, -8)), "shop", .14, .4), .8)
# ---------------------------------------------------------------- sitting and lying down
@K("sit_down_heavy", cls="prop", dist=22, src=["dc_objects|Chair, Couch, Sit Down"], desc="Peeky sits down on the floor of the studio beside her: two hundred pounds of plush, slowly let go, knuckles last (made for speed .8)")
def _(r, i):
    import m_peeky; f = .7; return P(room(mix((norm(fur(r, f, bell(f, .45), .6, 1.6)), 0, -8), (cut("dc_objects", "Couch, Sit", .16, .9, -5, 45, 1300), .28, 0), (thump(r, 50, .08, .36, .4), .30, 0), (thump(r, 64, .05, .25, .4), .44, -7), (norm(fur(r, .9, np.exp(-t_(.9) / .28), .5, 1.4)), .34, -9), (porc_hit(r, .8, .3, 1.8, .15, .7), .86, -15), (porc_hit(r, .7, .3, 1.8, .12, .7), .93, -19)), "shop", .16, .5), .8)
@K("sit_bed", n=2, dist=14, src=["dc_objects|Pillow, Fluff", "gold39|G39-10-Metal Spring Stretching", "red_foley2|R18-14-Heavy Clothing Movement in Room", "red_foley2|R21-40a-Bed or Chair Movement"], desc="somebody sits down on the edge of an old spring mattress (made for speed .8)")
def _(r, i): s = .75; e = np.interp(t_(s), [0, .10, .3, s], [0, 1, .45, 0]); return P(room(mix((pillow(i, -3), .02, 0), (thump(r, 74, .045, .22, .4), .04, -5), (coils(r, (1.4, 5.2)[i], s, e, -5), .05, -9), (rub(r, .5, bell(.5, .3), "heavy", 0, 180, 3600), 0, -7), (cut("red_foley2", "R21-40a", 4.2, 4.8, -3, 150, 3000), .32, -15)), "small", .12, .25), .8)
@K("lie_down", dist=14, src=["dc_objects|Pillow, Fluff", "gold39|G39-10-Metal Spring Stretching", "red_foley2|R18-05-Put On and Take Off Coat", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="he lies down on the narrow bed in his clothes, turns to the wall: springs, blanket, pillow last (2 s)")
def _(r, i):
    s = 1.7; e = np.interp(t_(s), [0, .15, .45, .8, 1.15, s], [0, 1, .3, .8, .3, 0]); return room(mix((pillow(0, -3), .06, -2), (thump(r, 70, .05, .24, .4), .08, -6), (coils(r, 2.2, s, e, -5), .05, -9), (rub(r, 1.0, bell(1.0, .4), "heavy", -1, 160, 3600), .0, -5), (rub(r, .7, bell(.7, .5), "coat", -1, 160, 3200), .85, -6), (pillow(1, 0), 1.45, -3), (rub(r, .45, bell(.45, .3), "coat", 2, 250, 4500), 1.48, -10)), "small", .12, .25)
@K("mattress_dip", n=2, dist=14, src=["dc_objects|Pillow, Fluff", "gold39|G39-10-Metal Spring Stretching", "red_foley2|R18-14-Heavy Clothing Movement in Room"], desc="the edge of the bed goes down and nobody has been heard coming in (.9 s). Slow, low, no fabric")
def _(r, i): s = .85; e = np.interp(t_(s), [0, .35, .6, s], [0, 1, .6, 0]); return room(mix((coils(r, (6.1, 3.6)[i], s, e, -8), 0, -2), (norm(lp(brown(s, r), 210)) * e, 0, -3), (lp(pillow(2 + i, -7), 700), .18, -4), (rub(r, s, e, "heavy", -6, 90, 1200), 0, -8)), "small", .12, .25)
@K("nightgown_down_wall", dist=12, src=["red_creaks|R29-31-Slow Wood Floor Creaks", "red_foley2|R18-05-Put On and Take Off Coat"], desc="on the other side of the closet Mom slides down the wall in her nightgown and sits on the floor (made for speed 1.2)")
def _(r, i): s = 1.0; e = np.interp(t_(s), [0, .1, .5, .85, s], [0, .6, .9, 1, .1]); return P(room(mix((rub(r, s, e, "coat", 2, 350, 6000), 0, 0), (norm(svf(white(s, r), 1300 + 900 * e, .7, "bp") * e), 0, -8), (thump(r, 96, .03, .16, .3), .96, -4), (rub(r, .35, bell(.35, .25), "coat", 0, 200, 3000), .97, -7), (cut("red_creaks", "R29-31", 5.6, 6.2, 0, 220, 3000), .9, -19)), "small", .16, .3), 1.2)
@K("slippers", n=6, cls="stepsoft", dist=12, src=["foot_haeldb|step_cloth", "red_foley2|R18-05-Put On and Take Off Coat"], desc="Mom's slippers on the bedroom carpet: a soft sole and the heel that drags after it (.62 s apart)")
def _(r, i): s = .20; e = bell(s, .25, .9); return dry(mix((cut("foot_haeldb", f"step_cloth{1 + i % 4}", 0, .3, -2 + .5 * (i % 3), 70, 2600), 0, 0), (thump(r, 92 + 4 * i, .022, .12, .3), 0, -5), (rub(r, s, e, "coat", 1, 400, 5000), .055 + r.uniform(0, .02), -7), (lp(rub(r, .1, bell(.1), "coat", -2, 200, 2000), 1400), .17, -12)), .08)
# ---------------------------------------------------------------- water in the house
@L("tap_loop", cls="loop", dist=16, src=["dc_water|Sink, Faucet, On, Run, Off", "water40|loop_water_01"], desc="a public washroom tap runs into a porcelain basin and down (8 s)")
def _(r, i):
    s = 8.0; x = make_loop(S("dc_water", "Sink, Faucet", 14, 14 + s + 1.6), s, 1.5); x = loop_fx(x, lambda q: peq(peq(hp(q, 170), 610, 5, 1.8), 1350, 3, 1.4)); g = norm(make_loop(np.concatenate([S("water40", "loop_water_01")] * 9)[:n_(s + 1.2)], s, 1.1)); return loop_room(norm(x) + .22 * loop_fx(g, lambda q: bp(q, 220, 1500, 1)), "small", .5, st=False)
@L("water_pipe_loop", cls="quietloop", dist=14, src=["dc_water|Sink, Faucet, On, Run, Off"], desc="water runs in a pipe inside the wall: somebody else is up. Rush, a low note that wanders, the pipe ticks against its clip (10 s)")
def _(r, i):
    s = 10.0; n = n_(s); x = make_loop(S("dc_water", "Sink, Faucet", 26, 26 + s + 1.7), s, 1.6); w = smooth_rand(s, r, .7, .75, 1.1, True); x = loop_fx(x, lambda q: lp(hp(q, 120), 1100)); a = loop_fx(x, lambda q: sum(g * peq(bp(q, f * .85, f * 1.18, 1), f, 10, 5) for f, g in ((236, 1), (471, .6), (715, .35)))); o = np.zeros(n)
    for k in (1.3, 4.4, 4.62, 8.1): add(o, modal(strike(.12, r, .6, .4), [510, 1240, 2300], [.02, .012, .008], [1, .6, .3]), k + r.uniform(0, .2), r.uniform(.3, .8))
    y = (norm(x) * .7 + norm(a) * .7) * w + .16 * o; return loop_room(y, "small", .3, st=False)
# ---------------------------------------------------------------- birds
def robin(a, b, semi=0.0): x = S("nps_birds", "AMRO", a, b); x = lp(hp(denoise(x, S("nps_birds", "AMRO", 12.9, 14.0), 40), 1650, 4), 5600, 4); e = follow(x, 45); x = x * np.clip((e / e.max() - .03) / .10, 0, 1); return fades(pitch(x, semi) if semi else x, .12, .25)
@L("birds_first", cls="quietloop", dist=60, src=["nps_birds|yell-YELLAMRO20160506SM3"], desc="before it is light: one robin, somewhere behind the parking lot, with long pauses; later a second one, farther off (32 s). The night is over, and one hardly dares to believe it")
def _(r, i):
    s = 32.0; o = np.zeros(n_(s)); a = robin(7.3, 12.4); b = robin(17.7, 20.6); c = robin(26.0, 30.6); [add(o, norm(q), at, g) for q, at, g in ((a, 1.2, 1.0), (b, 10.6, .85), (c, 17.4, .95))]; far = np.zeros(n_(s)); [add(far, norm(lp(pitch(q, .7), 4200)), at, g) for q, at, g in ((b, 14.1, .20), (a, 24.6, .24))]
    air = loop_fx(coloured(s, r, -5), lambda q: bp(q, 90, 1400, 1)); air = make_loop(np.concatenate([air, air[:n_(2)]]), s, 1.5); return loop_room(o + far * .9, "atrium", .30, st=False) + .014 * norm(air)
@L("birds_morning", cls="amb", dim="2D", dist=0, src=["dc_birds|Carolina Wren, Chirping", "dc_birds|House Finch, Calls, Amongst Other BIrds", "nps_birds|yell-YELLAMRO20160506SM3", "nps_birds|yell-YELLDawnChorus"], desc="the American morning under the names: dawn chorus, robins left and right, a finch on the wire, a wren that is louder than its size (48 s, stereo)")
def _(r, i):
    s = 48.0; x = S("nps_birds", "Dawn", 2, 2 + s + 3.2, st=True); x = np.stack([hp(x[:, 0], 260), hp(np.roll(x[:, 1], n_(.011)), 260)], 1); bed = make_loop(x, s, 3.0); bed = bed / np.sqrt(np.mean(bed ** 2)); o = np.zeros((n_(s), 2)); ld = lambda q, at, g, p: add(o, pan(norm(q), p), at, g)
    a, b, c = robin(7.3, 12.4), robin(17.7, 20.6), robin(26.0, 30.6); ld(a, 2.0, 1, -.55); ld(b, 9.4, .55, .6); ld(c, 15.5, .9, -.45); ld(pitch(a, .6), 23.8, .5, .7); ld(b, 31.0, .9, -.5); ld(c, 38.4, .6, .55)
    hf = lambda p, q: fades(hp(denoise(S("dc_birds", "House Finch", p, q), None, 18), 1700, 4), .1, .3); ld(hf(7.2, 10.2), 6.2, .5, .3); ld(hf(20.8, 24.0), 20.6, .5, .15); ld(hf(26.5, 29.0), 34.8, .45, .35)
    w = lambda p, q: fades(hp(denoise(S("dc_birds", "Carolina Wren", p, q), None, 16), 1500, 4), .05, .2); ld(w(4.2, 6.4), 12.8, .42, .85); ld(w(9.9, 12.6), 28.2, .38, .8); ld(w(17.0, 19.0), 44.2, .36, .85); return bed * .055 + loop_room(o, "atrium", .16) * .62
