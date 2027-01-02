"""Footsteps and body foley. Base transients: Kenney / Fantozzi / HaelDB CC0 recordings; surfaces and weight are modelled."""
from mat import *
G = "Footsteps & body"
SRC = ["kenney_rpg|footstep", "foot_fant|Stone", "foot_haeldb|step_cloth"]
def F(name, **k): k.setdefault("cls", "step"); k.setdefault("group", G); k.setdefault("src", SRC); k.setdefault("dist", 12); return sfx(name, **k)
def base(r, i, semi=0, gap=1.0):
    x = trim(S("kenney_rpg", f"footstep0{[0,1,2,3,4,6,9,7,5,8][i % 10]}"), -42); y = pitch(x, semi + r.uniform(-.8, .8)); y = hshelf(y, 3000, r.uniform(-1.5, 2))
    if gap != 1: y = warp(y, 1 / gap)
    return norm(y)
def onset(x): return int(np.argmax(np.abs(x) > .3 * np.abs(x).max())) / SR
def rubber(r, sec=.09):
    """sneaker squeak on polished floor: friction whistle 900-1500 Hz with fast glide"""
    t = t_(sec); f = r.uniform(950, 1500) * (1 + r.uniform(-.2, .25) * t / sec + .03 * np.sin(TAU * 60 * t)); e = np.sin(np.pi * t / sec) ** 1.5
    return norm((tone(sec, f) + .5 * tone(sec, 2 * f) + .3 * tone(sec, 3.01 * f)) * e * (.6 + .4 * smooth_rand(sec, r, 90)))
@F("foot_terrazzo", n=8, desc="Danny walking, sneakers on polished terrazzo (mall floors)")
def _(r, i):
    b = base(r, i); o = onset(b); s = modal(strike(.12, r, .8, .5), [780, 1450, 2380, 3900, 6100], [.005, .004, .003, .002, .0015], [1, .8, .7, .5, .35])
    L = [(b, 0, 0), (norm(s), o, -11), (thump(r, 82, .022, .12), o, -9)]
    if i in (2, 6): L.append((rubber(r), o + .05, -21))
    return room(mix(*L), "shop", .16, .12)
@F("foot_terrazzo_run", n=6, cls="step", dist=18, desc="Danny running on terrazzo")
def _(r, i):
    b = base(r, i + 3, -1.5, .72); o = onset(b); s = modal(strike(.12, r, .75, .6), [640, 1290, 2100, 3700], [.006, .005, .003, .002], [1, .8, .6, .4])
    L = [(b, 0, 0), (norm(s), o, -8), (thump(r, 74, .035, .16), o, -4), (norm(clap(r, dict(f=420, q=1, tau=.012, flat=.4))), o, -11)]
    if i % 3 == 1: L.append((rubber(r, .07), o + .03, -19))
    return room(mix(*L), "shop", .2, .16)
@F("foot_carpet", n=8, cls="stepsoft", dist=8, desc="cinema / home carpet")
def _(r, i):
    b = lp(base(r, i, -2), 700, 2); c = trim(S("foot_haeldb", f"step_cloth{1 + i % 4}")); f = fur(r, .16, np.sin(np.pi * np.minimum(1, t_(.16) / .16)) ** 2, .35)
    return mix((norm(b), 0, 0), (norm(lp(denoise(c, red=10), 5000)), .004, -4), (norm(f), .02, -15), (thump(r, 68, .03, .14), .01, -5))
@F("foot_metal", n=8, dist=18, desc="service stairs / generator grating")
def _(r, i):
    b = base(r, i, -1); o = onset(b); q = np.random.default_rng(77); f, d, a = plate_modes(q, 172, 46, .11, .5); f = f * r.uniform(.97, 1.03); m = modal(strike(.5, r, .45, .4), f, d * r.uniform(.8, 1.2), a * r.uniform(.4, 1, len(a)))
    toe = modal(strike(.5, r, .55, .4), f * 1.01, d * .8, a * r.uniform(.2, 1, len(a))); rat = modal((r.random(n_(.25)) < 70 / SR) * r.normal(0, 1, n_(.25)) * np.exp(-t_(.25) / .06), f[8:30] * 2.1, d[8:30] * .4, a[8:30])
    return room(mix((b, 0, 0), (norm(m), o, -5), (norm(toe), o + .075, -11), (norm(rat), o + .02, -17)), "shop", .16, .2)
@F("foot_stone", n=8, dist=16, desc="chapel / boiler stone with grit")
def _(r, i):
    b = base(r, i, -.7); o = onset(b); g = trim(S("foot_fant", f"Stone{'LR'[i % 2]}{1 + (i // 2) % 3}"), -38)[:n_(.24)]; g = fades(vary(g, r, 1.5), .002, .08)
    return room(mix((b, 0, 0), (norm(hp(g, 900)), o * .6, -13), (norm(modal(strike(.1, r, .8, .4), [520, 1130, 1960, 3300], [.006, .005, .003, .002], [1, .8, .6, .4])), o, -9)), "chapel", .22, .5)
@F("foot_glass", n=6, dist=16, desc="walking over the atrium glass floor: stiff laminated panel answers underneath")
def _(r, i):
    b = base(r, i); o = onset(b); f = np.array([96, 141, 188, 263, 377, 512, 801, 1240, 1890, 2700]) * r.uniform(.99, 1.01); d = np.array([.09, .08, .07, .055, .045, .035, .025, .018, .012, .008]); a = np.array([1, .9, .8, .7, .6, .5, .4, .3, .25, .18]) * r.uniform(.6, 1, 10)
    return room(mix((lp(b, 6000, 1), 0, -1), (norm(modal(strike(.45, r, .5, .2), f, d, a)), o, -2)), "shop", .2, .2)
@F("foot_wood", n=6, desc="1996 studio stage boards / home floor", src=["kenney_rpg|footstep", "foot_tiny|wood"])
def _(r, i):
    b = base(r, i, -1.2); o = onset(b); w = norm(trim(S("foot_tiny", f"wood0{1 + i % 3}"))); f = np.array([118, 197, 286, 433, 640]) * r.uniform(.95, 1.05)
    return mix((b, 0, 0), (vary(w, r, 1), max(0, o - .01), -5), (norm(modal(strike(.3, r, .3, .2), f, [.045, .035, .028, .02, .014], [1, .8, .6, .5, .3])), o, -5))
@F("foot_echo", n=8, dist=14, desc="the SECOND footstep: play each one half a step after Danny's. Heavier, barer, a trace of cloth; dry enough to doubt")
def _(r, i):
    b = lp(base(r, i + 5, -3.5, 1.15), 2600, 1); o = onset(b); c = fur(r, .22, np.sin(np.pi * np.minimum(1, t_(.22) / .2)) ** 2, .5)
    return room(mix((b, .05, 0), (thump(r, 58, .05, .2), .05 + o, -3), (porc_hit(r, 2.2, .3, 2, .12), .05 + o, -17), (norm(c), 0, -19)), "corridor", .3, .5)
@F("foot_shuffle", n=4, cls="stepsoft", desc="turning on the spot / nervous weight shift")
def _(r, i):
    s = r.uniform(.22, .34); e = np.sin(np.pi * t_(s) / s) ** 1.4; g = trim(S("foot_fant", f"StoneL{1 + i % 3}"), -40)[:n_(s)]; return mix((lp(fades(g, .02, .08), 4200), 0, 0), (norm(fur(r, s, e, .8)), 0, -5), (lp(base(r, i), 900), s * .5, -9))
@F("foot_land", n=2, cls="prop", desc="Danny drops from a height (vent, ledge)")
def _(r, i): return room(mix((base(r, i, -3, .7), 0, 0), (base(r, i + 4, -3.5, .8), .028, -1), (thump(r, 62, .07, .3), .008, 0), (trim(S("more202", "Cloth_04")), 0, -8)), "shop", .25, .3)
@F("body_fall", n=2, cls="prop", desc="body hits the floor", src=["more202|Cloth"])
def _(r, i): return room(mix((thump(r, 55, .08, .4), 0, 0), (lp(base(r, i + 7, -5), 1500), 0, -2), (thump(r, 80, .05, .3), .11 + .05 * i, -4), (lp(norm(clap(r, dict(f=380, q=1, tau=.018, flat=.4))), 2000), .115 + .05 * i, -8), (norm(trim(S("more202", "Cloth_01" if i else "Cloth_03"))), 0, -7)), "shop", .25, .35)
@F("cloth_move", n=8, cls="stepsoft", dist=6, src=["rpgpack|cloth", "kenney_rpg|cloth", "more202|Cloth"], desc="hoodie / backpack movement, layer under steps and turns")
def _(r, i):
    k, p = [("kenney_rpg", "cloth1"), ("kenney_rpg", "cloth2"), ("kenney_rpg", "cloth3"), ("kenney_rpg", "cloth4"), ("rpgpack", "cloth.wav"), ("more202", "Cloth_02"), ("more202", "Cloth_06"), ("more202", "Cloth_07")][i]
    return hp(vary(trim(S(k, p), -38), r, .5), 110)
@F("backpack", n=3, cls="foley", dist=8, src=["kenney_rpg|clothBelt", "kenney_rpg|beltHandle"], desc="backpack strap / buckle handling")
def _(r, i): return trim(S("kenney_rpg", ["clothBelt.", "clothBelt2", "beltHandle2"][i]))
@F("hide_enter", n=2, cls="foley", dist=9, src=["more202|Cloth"], desc="squeezing into a hiding place (add the matching door/curtain sound)")
def _(r, i): return mix((trim(S("more202", ["Cloth_01", "Cloth_03"][i])), 0, 0), (lp(base(r, i, -4), 900), .5, -4), (lp(base(r, i + 2, -4), 700), .95, -7), (norm(trim(S("kenney_rpg", "cloth1"))), .8, -6))

# the co-op partner asks for footstep_<surface>, which the sound table turns into foot_<surface>
@F("foot_tile", n=6, desc="ceramic tile (restroom, kitchens): short, hard, small bright room")
def _(r, i):
    b = base(r, i + 1); o = onset(b); return room(mix((b, 0, 0), (norm(modal(strike(.1, r, .85, .4), [1150, 2060, 3300, 5200], [.004, .003, .002, .0015], [1, .8, .6, .4])), o, -9), (thump(r, 95, .018, .1), o, -11)), "small", .28, .3)
@F("foot_vinyl", n=6, desc="vinyl floor (service rooms, bedroom hall): softer heel, faint sole squeak")
def _(r, i):
    b = lp(base(r, i + 2, -1), 3800, 1); o = onset(b); L = [(b, 0, 0), (thump(r, 78, .024, .12), o, -6), (norm(bp(r.standard_normal(n_(.06)), 900, 4000, 1) * np.exp(-t_(.06) / .014)), o, -14)]
    if i in (1, 4): L.append((rubber(r, .06), o + .05, -20))
    return room(mix(*L), "small", .15, .2)
@F("foot_concrete", n=6, desc="bare concrete (loading bay, storage): dull knock and grit")
def _(r, i):
    b = lp(base(r, i + 4, -1.5), 5200, 1); o = onset(b); g = norm(cloud(.16, r, lambda q: svf(q.standard_normal(90), q.uniform(2500, 7000), 2, "bp") * np.exp(-np.arange(90) / 22), 160, (.05, 1)) * np.exp(-t_(.16) / .05)); return room(mix((b, 0, 0), (thump(r, 70, .026, .14), o, -6), (g, o + .008, -13)), "tunnel", .13, .6)
@F("foot_foam", n=6, cls="stepsoft", dist=8, desc="soft-play foam mats: a dull press and the vinyl skin letting go")
def _(r, i):
    d = r.uniform(.2, .26); e = np.sin(np.pi * t_(d) / d) ** 1.4; return mix((thump(r, 62, .045, .2), 0, 0), (norm(lp(bp(r.standard_normal(n_(d)), 200, 1500, 1), 1300) * e), .01, -6), (norm(friction(d, r, .25 * e, .8, 420, 9, .4) * e), .06, -15))
