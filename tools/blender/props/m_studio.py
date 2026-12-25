"""The 1996 studio, wardrobe and mannequin work."""
from lib import *
from m_tech import screen
from m_toys import peeky
from m_shop import *
STEEL = 'mat_pal_metal'
@prop('tv_camera_1996')
def _(p):
    """studio camera on a rolling pedestal, lens to the front. parts: head (pan about Y / tilt), emi_tally"""
    for a in (90, 210, 330):
        c, s = cos(rad(a)), sin(rad(a)); p.box(c * .30, s * .30, .06, .14 + abs(c) * .3, .14 + abs(s) * .3, .08, 'mat_pal_plastic', 'grey', r=.03); [p.cyl(c * .44 + k * .035 - .012, s * .44, .06, .06, .025, 'mat_pal_plastic', 'black', seg=16, axis='x') for k in (-1, 1)]
    p.lathe(0, 0, .10, [(0, 0), (.24, 0), (.25, .03), (.20, .09), (.17, .11), (.17, .62), (.15, .64), (0, .64)], 'mat_pal_plastic', 'grey', 28); p.cyl(0, 0, .72, .10, .32, STEEL, 'steel', seg=24); p.torus(0, 0, .82, .30, .017, 'mat_pal_plastic', 'black', 34, 8); [p.bar((.1 * cos(rad(a)), .1 * sin(rad(a)), .80), (.3 * cos(rad(a)), .3 * sin(rad(a)), .82), .010, STEEL, 'steel') for a in (30, 150, 270)]
    with p.part('head', (0, 0, 1.06)):
        p.box(0, 0, 1.02, .22, .22, .10, 'mat_pal_plastic', 'black', r=.03); p.box(0, .02, 1.14, .30, .62, .36, 'mat_pal_plastic', 'bone', r=.035, seg=3); p.box(0, .02, 1.20, .312, .50, .20, 'mat_pal_plastic', 'grey', r=.015); p.box(0, -.32, 1.17, .28, .10, .30, 'mat_pal_plastic', 'charcoal', r=.03)
        p.cyl(0, -.34, 1.32, .105, .30, 'mat_pal_plastic', 'black', seg=30, axis='y', bev=.012); [p.torus(0, y, 1.32, .108, .008, 'mat_pal_plastic', 'charcoal', 30, 6, axis='y') for y in (-.42, -.48, -.54)]; p.cyl(0, -.62, 1.32, .13, .10, 'mat_pal_plastic', 'black', seg=30, axis='y', bev=.012); p.lathe(0, -.715, 1.32, [(0, -.03), (.06, -.024), (.11, -.004)][::-1], 'mat_pal_gloss', 'navy', 28, axis='y')
        p.box(0, -.10, 1.50, .24, .30, .20, 'mat_pal_plastic', 'charcoal', r=.03); p.box(0, .12, 1.52, .28, .24, .22, 'mat_pal_plastic', 'charcoal', r=.03); screen(p, 1, 0, .2415, 1.63, .20, .15, 'static', face='y'); p.box(.158, .05, 1.25, .01, .26, .10, 'mat_pal_plastic', 'red', r=.003); p.box(-.158, .05, 1.25, .01, .26, .10, 'mat_pal_plastic', 'red', r=.003)
        for s in (-1, 1): p.tube(cr([(s * .10, .12, 1.06), (s * .16, .34, 1.08), (s * .22, .60, 1.16)], 4), .013, STEEL, 'steel', 8); p.bar((s * .205, .53, 1.14), (s * .235, .66, 1.18), .019, 'mat_pal_plastic', 'black', 10)
        p.tube(cr([(.10, .32, 1.22), (.14, .46, 1.0), (.10, .34, .5), (.2, .3, .1), (.5, .5, .015), (.7, .4, .012)], 5), .012, 'mat_pal_plastic', 'black', 7)
    with p.part('emi_tally'): p.box(0, -.10, 1.70, .10, .05, .035, 'emi_red', r=.008)
    p.col(0, 0, 0, .9, .9, .9); p.col(0, -.05, .9, .4, 1.3, .85)
@prop('applause_sign', wall=True)
def _(p):
    """hanging APPLAUSE box, .95 wide; part emi_sign"""
    p.box(0, 0, 0, .95, .16, .32, 'mat_pal_plastic', 'charcoal', r=.02); [p.cyl(s * .35, 0, .32, .008, .30, STEEL, 'steel', seg=8) for s in (-1, 1)]
    with p.part('emi_sign'): p.quad(0, -.0812, .16, .88, .25, 'applause', 'emi_prints')
@prop('applause_sign_stand')
def _(p):
    with p.at(0, 0, 1.75): p.box(0, 0, 0, .95, .16, .32, 'mat_pal_plastic', 'charcoal', r=.02)
    with p.part('emi_sign'): p.quad(0, -.0812, 1.91, .88, .25, 'applause', 'emi_prints')
    p.bar((0, 0, .1), (0, 0, 1.76), .018, STEEL, 'steel'); [p.bar((0, 0, .5), (.42 * cos(rad(a)), .42 * sin(rad(a)), .015), .013, STEEL, 'gunmetal') for a in (90, 210, 330)]
@prop('studio_light')
def _(p):
    """fresnel on a stand with barn doors. part emi_lens"""
    [p.bar((0, 0, .62), (.48 * cos(rad(a)), .48 * sin(rad(a)), .015), .014, STEEL, 'gunmetal') for a in (90, 210, 330)]; p.bar((0, 0, .35), (0, 0, 1.95), .017, STEEL, 'steel'); p.cyl(0, 0, 1.25, .026, .06, 'mat_pal_plastic', 'black', seg=12)
    p.tube(cr([(-.19, 0, 2.20), (-.19, 0, 2.02), (0, 0, 1.96), (.19, 0, 2.02), (.19, 0, 2.20)], 4), .012, STEEL, 'gunmetal', 8)
    with p.at(0, 0, 2.20, rx=20):
        p.cyl(0, .16, 0, .165, .30, 'mat_pal_plastic', 'charcoal', seg=26, axis='y', bev=.02); [p.torus(0, .10 - i * .05, 0, .167, .006, STEEL, 'gunmetal', 26, 5, axis='y') for i in range(4)]
        with p.part('emi_lens'): p.lathe(0, -.142, 0, [(.140, 0), (.10, .018), (.05, .026), (0, .028)], 'emi_warm', seg=24, axis='y')
        for s in (-1, 1):
            with p.at(s * .165, -.14, 0, rz=s * 32): p.box(0, -.10, -.13, .005, .20, .26, STEEL, 'black', r=0)
            with p.at(0, -.14, s * .165, rx=-s * 32): p.box(0, -.10, 0, .26, .20, .005, STEEL, 'black', r=0)
    p.col(0, 0, 0, .5, .5, 2.4)
@prop('chair_audience')
def _(p):
    """folding chair, red velour; the back legs are chained with a tag"""
    p.box(0, -.02, .43, .42, .40, .055, 'mat_drape_red', r=.025, seg=3)
    with p.at(0, .19, .50, rx=-11): p.box(0, 0, .06, .42, .045, .34, 'mat_drape_red', r=.02, seg=3)
    for s in (-1, 1): p.tube([(s * .225, -.26, .01), (s * .225, .06, .46), (s * .215, .20, .60), (s * .205, .27, .93)], .012, STEEL, 'gunmetal', 8); p.tube([(s * .235, .28, .01), (s * .235, -.10, .44)], .012, STEEL, 'gunmetal', 8)
    p.bar((-.225, -.20, .10), (.225, -.20, .10), .009, STEEL, 'gunmetal'); p.bar((-.235, .22, .08), (.235, .22, .08), .009, STEEL, 'gunmetal')
@prop('chairs_audience_row')
def _(p):
    for i in range(4):
        with p.at((i - 1.5) * .56, 0, 0): REG['chair_audience'][0](p)
@prop('curtain_stage')
def _(p):
    """floor-to-rail drape, 2.0 x 3.2"""
    p.grid(lambda u, v: ((u - .5) * 2.0, .10 * sin(u * 11 * pi) * (1 - .35 * v) + .02 * sin(u * 23 + v * 3), .02 + v * 3.18), 66, 6, 'mat_drape_red', metres=(3.2, 3.2), flip=False); p.bar((-1.05, 0, 3.22), (1.05, 0, 3.22), .022, STEEL, 'gunmetal'); p.box(0, 0, 0, 1.9, .10, .05, 'mat_drape_red', r=.02)
    p.col(0, 0, 0, 2.0, .24, 3.2)
@prop('curtain_folded')
def _(p): [p.box(0, 0, i * .075, 1.1 - .02 * i, .6 - .02 * (i % 2), .08, 'mat_drape_red', r=.036, seg=3) for i in range(4)]
@prop('wardrobe')
def _(p):
    """tall costume wardrobe, open front: hiding place (inside 1.02 x .70 x 1.95) with costumes pushed aside"""
    W, D, H = 1.14, .80, 2.15; m = 'mat_wood_dark'; [p.box(s * (W / 2 - .02), 0, .06, .04, D, H - .10, m, r=.006) for s in (-1, 1)]; p.box(0, D / 2 - .012, .06, W - .04, .024, H - .1, m, r=.003); p.box(0, 0, H - .06, W + .06, D + .04, .06, m, r=.016, seg=3); p.box(0, 0, 0, W + .03, D + .02, .08, m, r=.012); p.bar((-W / 2 + .04, .05, 1.86), (W / 2 - .04, .05, 1.86), .014, STEEL, 'brass')
    p.box(0, .05, 1.95, W - .08, D - .16, .02, m, r=.003); p.box(-.25, .05, 1.97, .4, .3, .10, 'mat_carton', r=.004)
    for i, (x, c) in enumerate(((-.44, 'mat_fabric_mustard'), (-.36, 'mat_plush_yellow'), (-.28, 'mat_fabric_red'), (.40, 'mat_fabric_navy'), (.47, 'mat_plaid'))):
        k = 40 * i; p.tube(cr([(x, -.01 + .05, 1.86), (x, .05, 1.90), (x, .02, 1.88)], 3), .004, STEEL, 'steel', 5); p.grid(lambda u, v, x=x, k=k: (x + .022 * (.35 + 1.1 * (1 - v)) * cos(2 * pi * u) + .008 * sin(14 * u + k), .05 + (.20 + .03 * (1 - v)) * (1 if v < .93 else .45) * sin(2 * pi * u), .62 + .1 * (i % 2) + v * (1.20 - .1 * (i % 2))), 16, 6, c, metres=(1, 1.2), closed_u=True)
    [p.box(-.42 + i * .13, .02, .08, .09, .26, .08, 'mat_leather_black' if i % 2 else 'mat_leather_red', r=.03, seg=3) for i in range(2)]
    p.col(-W / 2 + .02, 0, 0, .04, D, H); p.col(W / 2 - .02, 0, 0, .04, D, H); p.col(0, D / 2 - .012, 0, W, .03, H); p.col(0, 0, H - .06, W, D, .06)
@prop('costume_peeky')
def _(p):
    """empty Peeky suit hanging from a hook: body sagging, head on the shelf hook. sad thing of the wardrobe"""
    p.lathe(0, 0, .55, [(.24, 0), (.31, .03), (.33, .25), (.30, .55), (.22, .80), (.12, .92), (.10, .94)], 'mat_plush_yellow', seg=26, fn=lambda a, i: (1 + .10 * sin(5 * a + i)) * (.72 if abs(sin(a)) > .7 else 1)); p.lathe(0, 0, .56, [(.10, .93), (.21, .79), (.29, .55), (.31, .25), (.23, .0)], 'mat_pal_matte', 'black', 20, fn=lambda a, i: .72 if abs(sin(a)) > .7 else .97)
    for s in (-1, 1): p.tube(cr([(s * .20, 0, 1.32), (s * .36, 0, 1.1), (s * .38, -.02, .7), (s * .35, -.03, .36)], 5), [.06] * 10 + [.05] * 6, 'mat_plush_yellow', seg=9); p.tube(cr([(s * .14, 0, .60), (s * .16, .02, .3), (s * .15, -.03, .08)], 5), .085, 'mat_plush_yellow', seg=9)
    p.tube(cr([(0, 0, 1.46), (0, 0, 1.62), (.03, 0, 1.68), (.06, 0, 1.64)], 4), .006, STEEL, 'steel', 6)
@prop('vanity')
def _(p):
    """make-up table with bulbs; screen_mirror is only a glossy plate"""
    p.box(0, 0, .74, 1.4, .50, .04, 'mat_wood_painted', r=.012); [p.box(s * .52, .01, 0, .34, .46, .74, 'mat_wood_painted', r=.012) for s in (-1, 1)]; [p.box(s * .52, -.228, .08 + i * .22, .30, .014, .20, 'mat_wood_painted', r=.005) for s in (-1, 1) for i in range(3)]; [p.ball(s * .52, -.243, .18 + i * .22, .013, STEEL, 'brass', seg=10) for s in (-1, 1) for i in range(3)]
    p.box(0, .21, .78, 1.2, .04, .95, 'mat_wood_painted', r=.012); p.box(0, .186, .86, 1.0, .006, .79, STEEL, 'steel', r=.002)
    with p.part('emi_bulbs'): [p.ball(x, .175, z, .028, 'emi_warm', seg=12, rings=8) for x in (-.55, .55) for z in (.88, 1.04, 1.20, 1.36, 1.52)] + [p.ball(x, .175, 1.685, .028, 'emi_warm', seg=12, rings=8) for x in (-.36, -.12, .12, .36)]
    for i, c in enumerate(('red', 'pink', 'gold', 'skin', 'burgundy')): p.lathe(-.5 + i * .07, .06 - .03 * (i % 2), .78, [(0, 0), (.017, 0), (.017, .05), (.010, .055), (.010, .08), (0, .08)], 'mat_pal_gloss', c, 12)
    p.lathe(.40, .0, .78, [(0, 0), (.06, 0), (.062, .03), (.055, .035), (0, .035)], 'mat_pal_gloss', 'white', 20); p.box(.15, -.08, .78, .16, .11, .012, 'mat_pal_plastic', 'black', r=.004); [p.cyl(.10 + (i % 3) * .05, -.10 + (i // 3) * .045, .790, .017, .004, 'mat_pal_matte', c, seg=12, bev=0) for i, c in enumerate(('skin', 'peach', 'red', 'sky', 'mustard', 'white'))]; p.quad(.38, .182, 1.42, .14, .18, 'photo_mom', 'mat_prints_gloss') if 0 else None
@prop('wig_stand')
def _(p):
    from m_service import mhead
    p.cyl(0, 0, 0, .07, .02, 'mat_wood_dark', seg=20)
    with p.at(0, 0, .02): mhead(p, 'mat_pal_matte'); p.meta([(0, .03, .25, .115, 1, 1.05, 1.0), (0, .07, .14, .09, 1.25, .7, 1.4), (.07, .0, .2, .06), (-.07, 0, .2, .06)], 'mat_pal_gloss', 'brown', res=.03, tris=420)
@prop('control_desk')
def _(p):
    """studio gallery desk: 6 small preview screens (screen_1..6), faders, mic"""
    W = 2.4; p.box(0, .0, .72, W, .80, .05, 'mat_wood_dark', r=.012); [p.box(s * (W / 2 - .05), 0, 0, .06, .74, .72, STEEL, 'gunmetal', r=.008) for s in (-1, 1)]; p.box(0, .30, .1, W - .1, .03, .62, STEEL, 'gunmetal', r=.004)
    with p.at(0, -.08, .77, rx=9):
        p.box(0, 0, 0, W - .3, .46, .06, STEEL, 'charcoal', r=.012)
        for i in range(20): x = -.95 + i * .10; p.box(x, -.06, .06, .010, .18, .003, 'mat_pal_matte', 'black', r=0); p.box(x, -.12 + .10 * ((i * 7) % 5) / 5, .062, .028, .04, .016, 'mat_pal_plastic', ['white', 'red', 'white', 'yellow'][i % 4], r=.005); p.cyl(x, .10, .06, .014, .018, 'mat_pal_plastic', 'lightgrey', seg=10); p.box(x, .165, .06, .026, .018, .008, 'mat_pal_plastic', ['green', 'red', 'amber'][i % 3], r=.003)
    p.box(0, .30, .77, W - .2, .30, .52, STEEL, 'charcoal', r=.02)
    for i in range(6): x = -.92 + i * .368; p.box(x, .145, .84, .33, .02, .30, 'mat_pal_gloss', 'black', r=.012); screen(p, i + 1, x, .1335, .99, .29, .24, ['tv_cartoon', 'cam_5', 'static', 'bars', 'tv_cartoon', 'cam_off'][i], bulge=.008)
    with p.part('emi_leds'): [p.box(-.92 + i * .368, .143, 1.20, .06, .006, .02, 'emi_red' if i == 1 else 'emi_green', r=0, seg=1) for i in range(6)]
    p.tube(cr([(.9, .05, .84), (.9, .02, 1.0), (.82, -.10, 1.10)], 5), .006, STEEL, 'black', 6); p.ball(.81, -.115, 1.105, .022, 'mat_pal_matte', 'black', sc=(1, 1.3, 1), seg=12)
    p.col(0, 0, 0, W, .86, 1.29)
@prop('mic_stand')
def _(p): p.lathe(0, 0, 0, [(0, 0), (.14, 0), (.145, .012), (.05, .035), (0, .035)], STEEL, 'gunmetal', 26); p.bar((0, 0, .03), (0, 0, 1.38), .010, STEEL, 'steel'); p.cyl(0, 0, .8, .017, .05, 'mat_pal_plastic', 'black', seg=12); p.bar((0, .02, 1.38), (0, -.07, 1.46), .014, 'mat_pal_plastic', 'black'); p.ball(0, -.095, 1.483, .030, STEEL, 'steel', seg=16, rings=10)
@prop('boom_mic')
def _(p):
    [p.bar((0, 0, .7), (.5 * cos(rad(a)), .5 * sin(rad(a)), .015), .014, STEEL, 'gunmetal') for a in (90, 210, 330)]; p.bar((0, 0, .5), (0, 0, 1.85), .016, STEEL, 'steel'); p.bar((.35, .75, 1.62), (-.35, -1.25, 2.35), .012, STEEL, 'steel'); p.box(.35, .75, 1.50, .1, .12, .16, 'mat_pal_matte', 'black', r=.02); p.bar((-.35, -1.25, 2.35), (-.38, -1.33, 2.16), .026, 'mat_pal_matte', 'charcoal', 12)
@prop('director_chair')
def _(p):
    for s in (-1, 1): p.bar((s * .27, -.20, 0), (s * -.27 + 0, -.20, .48), .014, 'mat_wood_light'); p.bar((s * .27, .20, 0), (s * -.27, .20, .48), .014, 'mat_wood_light'); p.bar((s * .27, -.20, .48), (s * .27, -.20, .66), .014, 'mat_wood_light'); p.bar((s * .27, .20, .48), (s * .27, .20, .92), .014, 'mat_wood_light'); p.box(s * .27, 0, .66, .05, .50, .02, 'mat_wood_light', r=.007)
    p.grid(lambda u, v: ((u - .5) * .54, (v - .5) * .42, .48 - .035 * sin(u * pi)), 8, 2, 'mat_fabric_black', metres=(.5, .4)); p.grid(lambda u, v: ((u - .5) * .54, (v - .5) * .42, .475 - .035 * sin(u * pi)), 8, 2, 'mat_fabric_black', metres=(.5, .4), flip=True); p.box(0, .20, .72, .54, .012, .19, 'mat_fabric_black', r=.003); p.box(0, .1925, .775, .34, .002, .07, 'mat_pal_matte', 'yellow', r=0)
@prop('clapperboard')
def _(p): p.box(0, 0, 0, .30, .012, .22, 'mat_pal_matte', 'black', r=.003); p.box(0, 0, .225, .30, .014, .03, 'mat_pal_matte', 'white', r=.003); [p.box(-.12 + i * .06, -.0075, .227, .03, .001, .026, 'mat_pal_matte', 'black', r=0) for i in range(5)]; [p.box(0, -.0065, z, .27, .001, .003, 'mat_pal_matte', 'white', r=0) for z in (.05, .10, .15)]
@prop('backdrop_roll')
def _(p): [p.cyl(-1.2, y, z, .09, 2.4, 'mat_pal_matte', c, axis='x', seg=20) for y, z, c in ((-.10, .09, 'sky'), (.09, .09, 'peach'), (0, .245, 'mint'))]
@prop('road_case')
def _(p):
    p.box(0, 0, .09, .9, .6, .6, 'mat_pal_matte', 'black', r=.01); [p.box(0, s * .3, z, .9, .02, .03, STEEL, 'steel', r=.004) for s in (-1, 1) for z in (.09, .46, .66)]; [p.box(sx * .44, sy * .29, .09, .035, .035, .6, STEEL, 'steel', r=.006) for sx in (-1, 1) for sy in (-1, 1)]; [p.box(sx * .43, sy * .28, z, .07, .07, .05, STEEL, 'steel', r=.02) for sx in (-1, 1) for sy in (-1, 1) for z in (.08, .65)]; [p.cyl(sx * .34 - .02, sy * .2, .045, .045, .04, 'mat_pal_plastic', 'sky', seg=14, axis='x') for sx in (-1, 1) for sy in (-1, 1)]; [p.box(x, -.312, .44, .09, .015, .07, STEEL, 'steel', r=.006) for x in (-.25, .25)]; p.quad(0, -.3112, .28, .30, .30 / PRN['stencil_fragile'][4], 'stencil_fragile')
@prop('cable_coil')
def _(p):
    for i in range(6): p.torus(p.rnd.uniform(-.015, .015), p.rnd.uniform(-.015, .015), .012 + i * .015, .20 + p.rnd.uniform(-.015, .015), .010, 'mat_pal_plastic', 'black', 28, 6)
    p.tube(cr([(.2, 0, .02), (.38, .08, .011), (.6, -.05, .011), (.9, .06, .011)], 6), .010, 'mat_pal_plastic', 'black', 6)
@prop('living_window')
def _(p):
    """small replica set of the bedroom window for the archive: frame, curtains, painted sky. 2.0 x 2.1"""
    p.box(0, .10, 0, 2.0, .04, 2.1, 'mat_pal_matte', 'lilac', r=.004); [p.box(s * .92, 0, .55, .10, .14, 1.35, 'mat_wood_painted', r=.02) for s in (-1, 1)]; [p.box(0, 0, z, 1.94, .16, .10, 'mat_wood_painted', r=.02) for z in (.50, 1.86)]; p.box(0, .02, .6, .05, .05, 1.28, 'mat_wood_painted', r=.01); p.box(0, .02, 1.2, 1.8, .05, .05, 'mat_wood_painted', r=.01); p.box(0, .07, .6, 1.78, .02, 1.28, 'mat_pal_matte', 'navy', r=0); [p.ball(x, .055, z, .012, 'mat_pal_gloss', 'yellow', sc=(1, .3, 1), seg=8) for x, z in ((-.6, 1.6), (-.3, 1.4), (.2, 1.7), (.55, 1.5), (.7, 1.0), (-.7, .9))]
@prop('name_plaque')
def _(p): p.box(0, 0, 0, .30, .02, .12, STEEL, 'brass', r=.006); p.quad(0, -.0104, .06, .26, .26 / PRN['plaque'][4], 'plaque')
