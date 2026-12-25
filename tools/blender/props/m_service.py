"""Back of house: security, loading, mannequin storage, generator, boiler, archive."""
from lib import *
from m_tech import screen, laptop, vhs
STEEL = 'mat_pal_metal'
@prop('security_desk')
def _(p):
    W, D = 2.4, .85; p.box(0, 0, .72, W, D, .04, 'mat_wood_mid', r=.012); [p.box(s * (W / 2 - .24), .02, 0, .46, D - .08, .72, STEEL, 'gunmetal', r=.012) for s in (-1, 1)]; p.box(0, D / 2 - .06, .1, W - .9, .03, .62, STEEL, 'gunmetal', r=.004)
    for s in (-1, 1):
        for i in range(3): p.box(s * (W / 2 - .24), -D / 2 + .048, .05 + i * .22, .42, .015, .20, STEEL, 'grey', r=.006); p.box(s * (W / 2 - .24), -D / 2 + .035, .17 + i * .22, .12, .02, .015, STEEL, 'steel', r=.005)
    p.box(-.05, .02, .76, 1.0, .46, .08, 'mat_pal_plastic', 'charcoal', r=.02)
    with p.at(-.05, .0, .84, rx=6):
        for r_ in range(3):
            for c in range(8): p.box(-.42 + c * .072, -.13 + r_ * .072, 0, .05, .05, .014, 'mat_pal_plastic', ('lightgrey', 'red', 'green')[(c * 3 + r_) % 7 == 0 and 1 or (c + r_) % 5 == 0 and 2 or 0], r=.006)
        p.cyl(.33, -.02, 0, .05, .02, 'mat_pal_plastic', 'black', seg=18); p.bar((.33, -.02, .02), (.34, -.03, .12), .010, STEEL, 'steel'); p.ball(.34, -.032, .13, .022, 'mat_pal_plastic', 'black', seg=12)
    with p.part('emi_leds'): [p.box(-.42 + c * .072, .115, .852 + .012, .02, .008, .004, 'emi_green' if c % 3 else 'emi_red', r=0, seg=1) for c in range(8)]
    p.lathe(.62, -.16, .76, [(0, 0), (.04, 0), (.042, .09), (.038, .09), (.036, .012), (0, .012)], 'mat_pal_gloss', 'white', 18); p.torus(.67, -.16, .805, .026, .006, 'mat_pal_gloss', 'white', 14, 6, axis='y'); p.lathe(.62, -.16, .835, [(.037, 0), (0, .001)], 'mat_pal_gloss', 'brown', 14)
    p.box(-.82, -.1, .76, .22, .30, .012, 'mat_wood_mid', r=.003); p.quad(-.82, -.1, .7726, .20, .27, 'police_form', 'mat_paper', 'z'); p.bar((-.72, -.2, .778), (-.62, -.06, .778), .004, 'mat_pal_gloss', 'blue')
    # walkie charging stand
    p.box(.95, .12, .76, .14, .12, .05, 'mat_pal_plastic', 'black', r=.012); p.box(.95, .12, .79, .055, .035, .15, 'mat_pal_plastic', 'charcoal', r=.010); p.bar((.968, .12, .94), (.968, .12, 1.06), .006, 'mat_pal_plastic', 'black'); p.box(.95, .098, .83, .035, .006, .05, 'mat_pal_plastic', 'black', r=.002)
    p.col(0, 0, 0, W, D, .76)
@prop('monitors', wall=True, ao_dist=.3)
def _(p):
    """fits the frame on the south wall of the security room (4.9 x 1.8 m): 6 CCTV tubes = screen_1..6 (2 rows of 3) + recorder rack"""
    W, H = 4.9, 1.78; p.box(0, .12, 0, W, .04, H, 'mat_pal_matte', 'black', r=.004); regs = [f'cam_{i}' for i in range(1, 7)]; p.box(0, -.05, .84, W - .1, .34, .03, STEEL, 'gunmetal', r=.006); p.box(0, -.05, .02, W - .1, .34, .03, STEEL, 'gunmetal', r=.006)
    for r_ in range(2):
        for c in range(3):
            x, z = -1.75 + c * 1.12, .87 + .05 - r_ * .82; w, h = 1.02, .72; p.box(x, -.04, z, w, .30, h, 'mat_pal_plastic', 'charcoal', r=.03, seg=3); p.box(x, -.19, z + .075, w - .10, .02, h - .10, 'mat_pal_gloss', 'black', r=.02); screen(p, r_ * 3 + c + 1, x, -.2015, z + .39, w - .17, h - .17, regs[r_ * 3 + c], bulge=.018)
            p.quad(x - .36, -.1912, z + .037, .14, .03, 'sticker_cam' if 'sticker_cam' in PRN else 'stencil_fragile') if 0 else None; [p.cyl(x + .30 + i * .05, -.19, z + .037, .010, .012, 'mat_pal_plastic', 'grey', seg=10, axis='y') for i in range(3)]
            with p.part('emi_leds'): p.ball(x + .20, -.192, z + .037, .007, 'emi_green', seg=8, rings=4)
    p.box(1.95, -.05, .06, .78, .32, 1.66, STEEL, 'gunmetal', r=.012)
    for i in range(6):
        z = .10 + i * .265; p.box(1.95, -.215, z, .72, .02, .235, STEEL, ['charcoal', 'grey'][i % 2], r=.008); p.box(1.83, -.228, z + .10, .36, .012, .08, 'mat_pal_plastic', 'black', r=.004); [p.cyl(2.10 + k * .06, -.226, z + .14, .014, .014, 'mat_pal_plastic', 'lightgrey', seg=10, axis='y') for k in range(3)]
        with p.part('emi_leds'): p.box(1.72, -.2345, z + .04, .10, .003, .02, 'emi_green' if i != 3 else 'emi_red', r=0, seg=1); p.ball(2.22, -.226, z + .05, .006, 'emi_red' if i % 2 else 'emi_green', seg=6, rings=4)
@prop('office_chair')
def _(p):
    for a in range(5): t = a * 72 + 18; c, s = cos(rad(t)), sin(rad(t)); p.bar((.03 * c, .03 * s, .10), (.29 * c, .29 * s, .075), .02, 'mat_pal_plastic', 'black'); p.cyl(.29 * c - .0, .29 * s, .0, .03, .055, 'mat_pal_plastic', 'charcoal', seg=12)
    p.cyl(0, 0, .09, .03, .32, STEEL, 'steel'); p.box(0, 0, .42, .50, .48, .09, 'mat_fabric_navy', r=.04, seg=3)
    with p.at(0, .24, .50, rx=-10): p.box(0, 0, .08, .46, .08, .52, 'mat_fabric_navy', r=.038, seg=3); p.box(0, .045, -.08, .07, .025, .32, 'mat_pal_plastic', 'black', r=.01)
    for s in (-1, 1): p.tube(cr([(s * .24, .06, .45), (s * .30, .05, .52), (s * .30, .02, .66)], 4), .014, 'mat_pal_plastic', 'black', 8); p.box(s * .30, -.02, .66, .055, .26, .03, 'mat_pal_plastic', 'black', r=.013)
@prop('desk_office')
def _(p):
    W, D = 1.5, .75; p.box(0, 0, .72, W, D, .035, 'mat_wood_mid', r=.01); p.box(W / 2 - .24, 0, 0, .44, D - .06, .72, STEEL, 'sand', r=.01); p.box(-W / 2 + .03, 0, 0, .03, D - .06, .72, STEEL, 'sand', r=.006); p.box(0, D / 2 - .06, .28, W - .1, .02, .44, STEEL, 'sand', r=.004)
    for i in range(3): p.box(W / 2 - .24, -D / 2 + .035, .06 + i * .22, .40, .014, .20, STEEL, 'bone', r=.006); p.box(W / 2 - .24, -D / 2 + .025, .18 + i * .22, .10, .016, .014, STEEL, 'steel', r=.005)
    p.box(-.45, .08, .755, .30, .22, .03, 'mat_pal_matte', 'white', r=.002); p.quad(-.45, .08, .7856, .28, .20, 'police_form', 'mat_paper', 'z') if 0 else None; [p.box(-.45, .08, .785 + i * .012, .28 - i * .01, .20, .011, 'mat_pal_matte', ['cream', 'white', 'sand'][i % 3], r=.001) for i in range(4)]; p.lathe(.1, .18, .755, [(0, 0), (.035, 0), (.038, .09), (.034, .09), (.03, .01), (0, .01)], 'mat_pal_gloss', 'teal', 14); [p.bar((.1, .18, .76), (.1 + .05 * cos(i * 1.7), .18 + .05 * sin(i * 1.7), .92), .004, 'mat_pal_gloss', c, seg=6) for i, c in enumerate(('yellow', 'red', 'blue', 'black'))]
    # banker lamp
    p.cyl(.45, .12, .755, .07, .02, STEEL, 'brass', seg=20); p.bar((.45, .12, .77), (.45, .12, 1.06), .009, STEEL, 'brass')
    with p.part('emi_lamp'): p.cyl(.36, .10, 1.045, .022, .18, 'emi_warm', axis='x', seg=10)
    p.lathe(.33, .10, 1.055, [(.02, -.0), (.075, -.02), (.08, .02), (.05, .055), (0, .065)], 'mat_pal_gloss', 'darkgreen', 16) if 0 else p.box(.45, .10, 1.05, .28, .13, .055, 'mat_pal_gloss', 'darkgreen', r=.026, seg=3)
@prop('locker')
def _(p): lock(p, 1, True)
def lock(p, n, hide=False, H=2.02):
    """open-front hide locker (a person fits): the World adds the moving door leaf itself"""
    W, D = .90, .70; C = 'teal'; [p.box(s * (W / 2 - .015), 0, .08, .03, D, H - .08, 'mat_paint_worn_blue', r=.004) for s in (-1, 1)]; p.box(0, D / 2 - .012, .08, W, .024, H - .08, 'mat_paint_worn_blue', r=.003); p.box(0, 0, H - .03, W, D, .03, 'mat_paint_worn_blue', r=.005); p.box(0, 0, .05, W, D, .05, 'mat_paint_worn_blue', r=.005); p.box(0, .02, 0, W - .08, D - .08, .06, 'mat_pal_matte', 'black', r=.004)
    p.box(0, .10, 1.72, W - .06, D - .22, .02, 'mat_paint_worn_blue', r=.003); p.bar((-.40, .12, 1.64), (.40, .12, 1.64), .012, STEEL, 'steel'); p.box(-.2, .14, 1.74, .28, .22, .14, 'mat_carton', r=.004); p.ball(.2, .12, 1.82, .09, 'mat_pal_plastic', 'yellow', sc=(1, 1.25, .8), seg=16); p.box(.2, .02, 1.765, .16, .12, .012, 'mat_pal_plastic', 'yellow', r=.005)
    p.grid(lambda u, v: (.30 + .05 * sin(u * 9 + v * 3) * (1 - v) + .012 * cos(u * 25), .30 - .22 * u, .72 + .90 * v), 14, 5, 'mat_fabric_navy', metres=(.4, .9)); p.col(-W / 2 + .015, 0, 0, .03, D, H); p.col(W / 2 - .015, 0, 0, .03, D, H); p.col(0, D / 2 - .012, 0, W, .024, H); p.col(0, 0, H - .05, W, D, .05)
@prop('lockers_row')
def _(p):
    """5 staff lockers, closed"""
    n, w, D, H = 5, .32, .48, 1.92; p.box(0, .01, 0, n * w - .02, D - .06, .08, 'mat_pal_matte', 'black', r=.004); p.box(0, .01, .08, n * w, D - .02, H - .08, 'mat_paint_worn_blue', r=.008)
    for i in range(n):
        x = (i - (n - 1) / 2) * w
        with p.part(f'door_{i + 1}', (x - w / 2 + .01, -D / 2 + .01, 0)):
            p.box(x, -D / 2 + .004, .11, w - .018, .018, H - .14, 'mat_paint_worn_blue', r=.005); [p.box(x, -D / 2 - .008, H - .30 - k * .035, .16, .008, .012, 'mat_pal_plastic', 'darkteal', r=.003) for k in range(4)]; [p.box(x, -D / 2 - .008, .24 + k * .035, .16, .008, .012, 'mat_pal_plastic', 'darkteal', r=.003) for k in range(3)]; p.box(x + .10, -D / 2 - .012, 1.02, .022, .02, .11, STEEL, 'steel', r=.006); p.box(x, -D / 2 - .0065, 1.44, .07, .004, .035, STEEL, 'brass', r=.001)
            if i == 1: p.quad(x - .02, -D / 2 - .0060, 1.24, .12, .17, 'note_10' if 'note_10' in PRN else 'photo_mom', 'mat_paper')
            if i == 3: p.quad(x, -D / 2 - .0060, 1.22, .10, .10, 'danny_sticker')
            if i in (0, 2, 4): p.cyl(x + .10, -D / 2 - .026, .985, .016, .012, STEEL, 'brass', seg=12, axis='y')
@prop('keypad', wall=True)
def _(p):
    p.box(0, 0, 0, .13, .035, .21, 'mat_pal_plastic', 'charcoal', r=.012, seg=3); p.quad(0, -.0182, .083, .092, .115, 'keypad', 'mat_prints_gloss')
    with p.part('emi_screen'): p.box(0, -.0185, .152, .09, .003, .032, 'emi_red', r=0, seg=1)
    with p.part('emi_ok'): p.ball(.045, -.018, .195, .005, 'emi_green', seg=8, rings=4)
@prop('exit_bar', wall=True)
def _(p):
    """push bar; the moving part is 'bar' (translate -Z in Unity by .02)"""
    for s in (-1, 1): p.box(s * .42, 0, 0, .10, .07, .11, STEEL, 'gunmetal', r=.012)
    p.box(0, .015, .025, .78, .035, .06, STEEL, 'steel', r=.008)
    with p.part('bar', (0, -.03, .055)): p.box(0, -.032, .015, .74, .035, .08, 'mat_pal_gloss', 'red', r=.014, seg=3); p.quad(0, -.0502, .055, .40, .05, 'push_bar')
@prop('panel_electric', wall=True)
def _(p):
    """fuse panel. parts: door (hinge on the viewer's left), lever (pull down 70 deg about X), fuse_1..3 (the player's fuse goes to fuse_3, hidden until used), emi_ok / emi_bad"""
    W, H, D = .62, .86, .22; b = D / 2; [p.box(s * (W / 2 - .012), 0, 0, .024, D, H, 'mat_paint_worn_green', r=.006) for s in (-1, 1)]; [p.box(0, 0, z, W, D, .024, 'mat_paint_worn_green', r=.006) for z in (0, H - .024)]; p.box(0, b - .012, 0, W, .024, H, 'mat_paint_worn_green', r=.004); p.box(0, b - .03, .03, W - .06, .012, H - .06, STEEL, 'grey', r=.003)
    for i in range(3):
        x = -.16 + i * .16; p.box(x, b - .055, .48, .10, .04, .24, 'mat_pal_plastic', 'bone', r=.008); [p.box(x, b - .082, z, .05, .025, .03, STEEL, 'copper', r=.004) for z in (.50, .67)]
        with p.part(f'fuse_{i + 1}', (x, b - .10, .60)): fuse(p, x, b - .10, .515, i == 2)
    p.box(.13, b - .06, .10, .16, .05, .28, 'mat_pal_plastic', 'black', r=.01)
    with p.part('lever', (.13, b - .085, .18)):
        with p.at(.13, b - .085, .18, rx=-28): p.bar((0, 0, 0), (0, 0, .15), .012, STEEL, 'steel'); p.box(0, 0, .13, .075, .03, .035, 'mat_pal_gloss', 'red', r=.012, seg=3)
    for i in range(6): p.box(-.22 + (i % 3) * .075, b - .055, .12 + (i // 3) * .13, .05, .04, .10, 'mat_pal_plastic', 'black', r=.006); p.box(-.22 + (i % 3) * .075, b - .08, .165 + (i // 3) * .13, .022, .03, .03, 'mat_pal_plastic', 'red' if i == 4 else 'white', r=.005)
    for k, c in enumerate(('red', 'yellow', 'blue')): p.tube(cr([(-.2 + k * .03, b - .045, .82), (-.2 + k * .05, b - .06, .77), (-.16 + k * .16, b - .06, .72)], 5), .007, 'mat_pal_plastic', c, 6)
    with p.part('emi_bad'): p.cyl(.22, b - .035, .78, .016, .015, 'emi_red', seg=12, axis='y')
    with p.part('emi_ok'): p.cyl(.17, b - .035, .78, .016, .015, 'emi_green', seg=12, axis='y')
    p.cyl(0, b - .06, H - .002, .03, .22, STEEL, 'grey', seg=14)
    with p.part('door', (-W / 2, -b, 0)):
        p.box(0, -b - .008, .008, W - .008, .018, H - .016, 'mat_paint_worn_green', r=.006); p.quad(0, -b - .0178, .60, .24, .24, 'hazard_elec'); p.box(W / 2 - .05, -b - .026, .40, .03, .025, .08, STEEL, 'steel', r=.008); [p.box(0, -b - .02, .14 + i * .03, .30, .008, .012, STEEL, 'gunmetal', r=.003) for i in range(4)]; [p.cyl(-W / 2 + .006, -b - .008, z, .010, .06, STEEL, 'steel', seg=10) for z in (.12, .68)]
def fuse(p, x, y, z, new=False): p.cyl(x, y, z, .024, .17, 'mat_plastic_clear' if 0 else 'mat_pal_gloss', 'orange' if new else 'bone', seg=16, bev=.003); [p.cyl(x, y, zz, .028, .032, STEEL, 'brass', seg=16, bev=.004) for zz in (z - .002, z + .14)]; p.box(x, y - .0238, z + .055, .025, .002, .06, 'mat_pal_matte', 'red', r=0)
@prop('fuse')
def _(p):
    with p.at(0, 0, .028, rx=0, ry=90): fuse(p, 0, 0, -.085, True)
@prop('fuse_box_empty')
def _(p):
    p.box(0, 0, 0, .26, .18, .05, 'mat_carton', r=.003); 
    for i in range(3): p.box(-.08 + i * .08, 0, .05, .065, .16, .003, 'mat_pal_matte', 'black', r=0)
@prop('breaker', wall=True)
def _(p):
    """main breaker cabinet; parts handle (throw up 100 deg about X), emi_ok, emi_bad, gauge needle"""
    W, H, D = 1.5, 2.0, .42; b = -D / 2; p.box(0, 0, .06, W, D, H - .06, 'mat_paint_worn_green', r=.02); p.box(0, .0, 0, W - .1, D - .08, .06, 'mat_pal_matte', 'black', r=.004); p.box(0, b - .004, .10, .012, .012, H - .16, 'mat_pal_matte', 'black', r=0)
    p.box(-.375, b - .01, 1.02, .58, .02, .82, STEEL, 'grey', r=.008); p.quad(-.375, b - .0205, 1.72, .50, .18, 'breaker_labels', 'mat_prints') if 0 else None
    for r_ in range(4):
        for c in range(6): x, z = -.375 + (c - 2.5) * .085, 1.10 + r_ * .13; p.box(x, b - .035, z, .055, .035, .085, 'mat_pal_plastic', 'black', r=.006); p.box(x, b - .058, z + (.045 if (c + r_ * 2) % 5 else .015), .024, .02, .026, 'mat_pal_plastic', 'white' if (c + r_ * 2) % 5 else 'red', r=.004)
    p.quad(-.375, b - .0205, 1.72, .5, .5 / PRN['breaker_labels'][4], 'breaker_labels', 'mat_prints')
    p.box(.375, b - .02, .62, .46, .05, .80, STEEL, 'gunmetal', r=.014); p.box(.375, b - .05, .74, .07, .03, .56, 'mat_pal_matte', 'black', r=.004)
    with p.part('handle', (.375, b - .05, 1.02)):
        with p.at(.375, b - .05, 1.02, rx=35): p.bar((-.09, 0, 0), (-.09, 0, -.30), .015, STEEL, 'steel'); p.bar((.09, 0, 0), (.09, 0, -.30), .015, STEEL, 'steel'); p.cyl(-.15, 0, -.30, .028, .30, 'mat_pal_gloss', 'red', seg=16, axis='x', bev=.010)
    for i in range(3): x = .20 + i * .175; p.cyl(x, b - .01, 1.66, .070, .04, STEEL, 'steel', seg=24, axis='y'); p.quad(x, b - .0515, 1.66, .118, .118, 'gauge', 'mat_prints_gloss')
    with p.part('emi_bad'): p.cyl(.24, b - .01, 1.48, .024, .03, 'emi_red', seg=14, axis='y')
    with p.part('emi_ok'): p.cyl(.50, b - .01, 1.48, .024, .03, 'emi_green', seg=14, axis='y')
    p.quad(-.375, b - .0008, .60, .30, .30, 'hazard_elec'); [p.box(-.375, b - .006, .16 + i * .05, .44, .012, .02, STEEL, 'gunmetal', r=.004) for i in range(5)]; [p.cyl(x, .05, H, .055, .35, STEEL, 'grey', seg=16) for x in (-.5, -.3, .4)]
@prop('generator', ao_dist=.3)
def _(p):
    """diesel generator, 2.9 m. parts: fan (spin about Z), pull (recoil handle), cap (fuel cap), emi_ok, emi_bad, emi_gauge; control panel faces the front"""
    p.box(0, 0, 0, 2.9, 1.1, .16, STEEL, 'gunmetal', r=.02); [p.box(s * 1.2, 0, 0, .18, 1.24, .10, STEEL, 'black', r=.015) for s in (-1, 1)]
    # engine block
    p.box(-.25, .02, .22, 1.25, .56, .52, 'mat_paint_worn_green', r=.05, seg=3); p.box(-.25, .02, .74, 1.15, .36, .20, 'mat_paint_worn_green', r=.05, seg=3)
    for i in range(4): x = -.70 + i * .30; p.box(x, .02, .93, .22, .34, .10, STEEL, 'gunmetal', r=.025, seg=3); p.cyl(x, .02, 1.02, .02, .03, STEEL, 'steel', seg=6); p.tube(cr([(x, .30, .86), (x, .42, .90), (x + .05, .46, 1.0)], 4), .04, 'mat_rust', None, 10); p.tube(cr([(x, -.17, .96), (x + .02, -.30, .92), (x + .02, -.29, .66)], 4), .010, STEEL, 'copper', 6)
    p.cyl(-.75, .46, 1.02, .062, 1.25, 'mat_rust', axis='x', seg=16); p.tube(cr([(.30, .46, 1.02), (.52, .46, 1.05), (.56, .46, 1.30), (.56, .46, 1.72)], 5), .062, 'mat_rust', None, 14); p.torus(.56, .46, 1.72, .07, .014, STEEL, 'steel', 18, 6)
    # radiator + fan at the left end
    p.box(-1.22, 0, .18, .16, .94, 1.0, 'mat_pal_plastic', 'black', r=.03); [p.box(-1.305, 0, .26 + i * .065, .02, .80, .03, STEEL, 'gunmetal', r=.006) for i in range(13)]; p.box(-1.22, 0, 1.16, .22, 1.0, .10, STEEL, 'gunmetal', r=.03); p.cyl(-1.22, .2, 1.25, .045, .04, STEEL, 'steel', seg=16); p.torus(-1.08, 0, .68, .36, .02, STEEL, 'yellow', 30, 6, axis='x')
    with p.part('fan', (-1.06, 0, .68)):
        p.cyl(-1.10, 0, .68, .07, .08, STEEL, 'steel', seg=18, axis='x')
        for i in range(6):
            with p.at(-1.06, 0, .68, rx=i * 60): p.box(0, 0, .06, .012, .11, .27, 'mat_pal_gloss', 'red', r=.005)
    for a in range(8): t = a * pi / 4; p.bar((-1.03, 0, .68), (-1.03, .36 * cos(t), .68 + .36 * sin(t)), .005, STEEL, 'yellow', 5)
    # alternator
    p.cyl(.42, .02, .52, .36, .70, STEEL, 'gunmetal', seg=32, axis='x', bev=.05); [p.torus(.56 + i * .11, .02, .52, .362, .012, STEEL, 'steel', 32, 6, axis='x') for i in range(5)]; p.cyl(1.10, .02, .52, .20, .10, STEEL, 'grey', seg=24, axis='x', bev=.03)
    # control box
    p.box(1.05, -.12, .92, .60, .40, .56, 'mat_paint_worn_green', r=.03); p.box(1.05, -.10, .16, .10, .2, .78, STEEL, 'gunmetal', r=.01); p.box(1.05, -.325, .97, .52, .02, .46, STEEL, 'black', r=.012); p.quad(1.05, -.3362, 1.39, .30, .30 / PRN['gen_label'][4], 'gen_label')
    for i in range(2): p.cyl(.92 + i * .17, -.335, 1.28, .062, .02, STEEL, 'steel', seg=22, axis='y'); p.quad(.92 + i * .17, -.3566, 1.28, .105, .105, 'gauge', 'mat_prints_gloss')
    p.cyl(1.22, -.335, 1.06, .042, .03, 'mat_pal_gloss', 'red', seg=18, axis='y', bev=.012); p.cyl(1.08, -.335, 1.06, .022, .02, STEEL, 'steel', seg=14, axis='y'); p.box(1.08, -.365, 1.045, .008, .02, .03, STEEL, 'brass', r=.002)
    with p.part('emi_bad'): p.cyl(.86, -.335, 1.06, .016, .015, 'emi_red', seg=12, axis='y')
    with p.part('emi_ok'): p.cyl(.94, -.335, 1.06, .016, .015, 'emi_green', seg=12, axis='y')
    # tank on top + cap
    p.box(.05, -.02, 1.10, .86, .56, .30, 'mat_pal_gloss', 'yellow', r=.09, seg=4); [p.box(x, -.02, 1.03, .04, .58, .39, STEEL, 'black', r=.008) for x in (-.24, .34)]
    with p.part('cap', (.05, -.12, 1.40)): p.cyl(.05, -.12, 1.395, .06, .045, 'mat_pal_plastic', 'black', seg=16); p.box(.05, -.12, 1.435, .09, .018, .018, 'mat_pal_plastic', 'red', r=.005)
    # recoil starter
    p.cyl(.18, -.27, .48, .16, .09, STEEL, 'black', seg=26, axis='y', bev=.02); p.cyl(.18, -.36, .48, .10, .02, STEEL, 'steel', seg=20, axis='y'); 
    with p.part('pull', (.18, -.40, .62)): p.box(.18, -.41, .605, .15, .035, .04, 'mat_pal_plastic', 'red', r=.015, seg=3); p.bar((.18, -.36, .60), (.18, -.41, .62), .007, 'mat_pal_matte', 'white')
    p.cyl(-.55, -.27, .32, .05, .14, 'mat_pal_gloss', 'white', seg=16, axis='y'); p.tube(cr([(.3, -.2, 1.12), (.45, -.34, .95), (.35, -.36, .7), (.0, -.3, .5)], 5), .014, 'mat_pal_plastic', 'black', 7); p.box(-.55, .0, .06, .30, .5, .0 + .12, 'mat_pal_plastic', 'black', r=.01); p.box(-.9, -.40, .16, .26, .2, .22, 'mat_pal_plastic', 'black', r=.015); [p.cyl(-.96 + i * .12, -.40, .38, .014, .02, STEEL, 'steel', seg=10) for i in range(2)]; p.tube(cr([(-.96, -.40, .4), (-.8, -.42, .52), (-.6, -.3, .46)], 5), .011, 'mat_pal_plastic', 'red', 6)
    p.col(0, 0, 0, 2.9, 1.1, 1.4)
@prop('fuel_can')
def _(p):
    p.box(0, 0, 0, .34, .17, .36, 'mat_pal_plastic', 'red', r=.035, seg=3); [p.box(0, s * .0855, .08, .22, .006, .20, 'mat_pal_plastic', 'darkred', r=.002) for s in (-1, 1)]; p.tube(cr([(-.11, 0, .34), (-.10, 0, .43), (.0, 0, .445), (.04, 0, .43), (.05, 0, .35)], 4), .018, 'mat_pal_plastic', 'red', 8)
    with p.at(.12, 0, .345, ry=32): p.cyl(0, 0, 0, .032, .05, 'mat_pal_plastic', 'yellow', seg=14); p.cyl(0, 0, .05, .016, .15, 'mat_pal_plastic', 'yellow', seg=12)
@prop('valve', wall=True)
def _(p):
    """gate valve on a stub pipe out of the wall; part wheel spins about local Z"""
    p.cyl(0, .16, .20, .07, .20, 'mat_rust', seg=18, axis='y') if 0 else p.bar((0, .17, .22), (0, -.02, .22), .055, 'mat_paint_worn', seg=16); p.cyl(0, .17, .22, .10, .025, STEEL, 'gunmetal', seg=20, axis='y'); p.ball(0, -.02, .22, .095, 'mat_paint_worn', sc=(1.1, 1, 1), seg=18); [p.cyl(s * .10 - (.03 if s > 0 else 0), -.02, .22, .085, .03, STEEL, 'gunmetal', seg=18, axis='x') for s in (-1, 1)]; p.bar((0, -.10, .22), (0, -.22, .22), .018, STEEL, 'steel')
    with p.part('wheel', (0, -.22, .22)):
        p.torus(0, -.22, .22, .17, .017, 'mat_pal_gloss', 'red', 32, 8, axis='y'); p.cyl(0, -.235, .22, .036, .04, 'mat_pal_gloss', 'red', seg=16, axis='-y' if 0 else 'y'); [p.bar((0, -.225, .22), (.165 * cos(a), -.22, .22 + .165 * sin(a)), .012, 'mat_pal_gloss', 'red') for a in [k * 2 * pi / 5 + .3 for k in range(5)]]
@prop('pipes_wall', wall=True)
def _(p):
    for i, (z, r, m) in enumerate(((.30, .07, 'mat_rust'), (.55, .05, 'mat_paint_worn'), (.75, .035, 'mat_paint_worn_blue'))):
        p.bar((-1.5, 0, z), (1.5, 0, z), r, m, seg=14); [p.cyl(x - .02, 0, z, r * 1.35, .04, STEEL, 'gunmetal', seg=16, axis='x') for x in (-1.0, .1, 1.1)]
    [p.box(x, .06, .15, .04, .05, .72, STEEL, 'gunmetal', r=.004) for x in (-1.2, 1.25)]; p.ball(.6, -.08, .55, .03, 'mat_pal_gloss', 'red')
@prop('pipe_loose')
def _(p): 
    for i, (x, y, z, L, a) in enumerate(((0, 0, .05, 1.8, 2), (.1, .12, .05, 1.5, -4), (-.05, .06, .14, 1.6, 5))):
        with p.at(x, y, z, rz=a): p.bar((-L / 2, 0, 0), (L / 2, 0, 0), .05, 'mat_rust' if i else 'mat_paint_worn', seg=12)
@prop('wire_spool')
def _(p):
    for z in (0, .40): p.cyl(0, 0, z, .36, .04, 'mat_wood_raw', seg=32, bev=.008); p.cyl(0, 0, z + (.038 if z else -.0), .06, .006, STEEL, 'gunmetal', seg=16)
    [p.torus(0, 0, .065 + i * .033, .235, .019, 'mat_pal_plastic', 'black' if i % 4 else 'charcoal', 28, 7) for i in range(10)]; p.tube(cr([(.25, 0, .3), (.40, -.10, .12), (.52, -.05, .02), (.62, .15, .02), (.5, .3, .02)], 5), .019, 'mat_pal_plastic', 'black', 7)
@prop('wire_spool_small')
def _(p):
    for z in (0, .13): p.cyl(0, 0, z, .11, .012, 'mat_pal_plastic', 'yellow', seg=24, bev=.003)
    [p.torus(0, 0, .022 + i * .015, .075, .009, 'mat_pal_plastic', 'red', 24, 6) for i in range(8)]
@prop('crate')
def _(p): crate(p, 1.0, .8, .8)
def crate(p, W, D, H, lid=True, n=5):
    for s in (-1, 1):
        for i in range(n): z = .06 + i * (H - .10) / n; p.box(0, s * (D / 2 - .012), z, W - .02, .02, (H - .10) / n - .012, 'mat_wood_raw', r=.003); p.box(s * (W / 2 - .012), 0, z, .02, D - .06, (H - .10) / n - .012, 'mat_wood_raw', r=.003)
        for sx in (-1, 1): p.box(sx * (W / 2 - .05), s * (D / 2 + .006), 0, .09, .022, H, 'mat_wood_light', r=.004)
        p.box(0, s * (D / 2 + .008), .02, W, .018, .08, 'mat_wood_light', r=.004); p.box(0, s * (D / 2 + .008), H - .10, W, .018, .08, 'mat_wood_light', r=.004); p.box(s * .3 * W, 0, 0, .08, D, .06, 'mat_wood_raw', r=.004)
    if lid: [p.box(0, -D / 2 + (i + .5) * D / 6, H - .012, W + .03, D / 6 - .008, .022, 'mat_wood_raw', r=.003) for i in range(6)]
    p.quad(0, -D / 2 - .0185, H * .5, min(.4, W * .5), min(.4, W * .5) / PRN['stencil_fragile'][4], 'stencil_fragile', 'mat_prints') if W > .5 else None; p.box(0, 0, .055, W - .06, D - .06, .01, 'mat_pal_matte', 'brown', r=0)
@prop('crate_small')
def _(p): crate(p, .6, .5, .5, n=3)
@prop('crate_open')
def _(p):
    """tipped lid, packing straw and a porcelain hand"""
    crate(p, 1.0, .8, .7, lid=False); p.grid(lambda u, v: ((u - .5) * .94, (v - .5) * .74, .56 + .05 * sin(u * 9 + 1) * sin(v * 8) + .02 * sin(u * 31) * cos(v * 27)), 16, 12, 'mat_pal_matte', 'sand')
    R = p.rnd
    for i in range(46): a = R.random() * 6.28; x, y = R.uniform(-.42, .42), R.uniform(-.32, .32); p.box(x, y, .57 + R.uniform(-.02, .05), .16, .006, .004, 'mat_pal_matte', R.choice(('sand', 'gold', 'cream')), r=0) if 0 else p.bar((x, y, .58 + R.uniform(-.01, .04)), (x + .10 * cos(a), y + .10 * sin(a), .59 + R.uniform(0, .05)), .003, 'mat_pal_matte', R.choice(('sand', 'mustard', 'cream')), 4)
    with p.at(.12, -.05, .54, rx=14, rz=30): hand(p)
    with p.at(-.62, .05, .0, rx=0, ry=-20): [p.box(0, -.3 + i * .125, 0, .022, .118, 1.0, 'mat_wood_raw', r=.003) for i in range(6)]
def hand(p, m='mat_porcelain', s=1.0):
    """standing porcelain hand, about .22 high"""
    with p.at(sc=s):
        p.lathe(0, 0, 0, [(0, 0), (.030, 0), (.030, .02), (.026, .06), (.030, .09)], m, seg=16); p.ball(0, 0, .125, .042, m, sc=(1.0, .48, 1.15), seg=16, rings=10)
        for i, (x, a, l) in enumerate(((-.030, -9, .070), (-.010, -2, .084), (.011, 4, .078), (.030, 12, .060))): t = rad(a); p.tube([(x, 0, .150), (x + l * .5 * sin(t), -.003, .15 + l * .5), (x + l * sin(t), -.012, .15 + l), (x + l * 1.06 * sin(t), -.014, .15 + l * 1.08)], [.0095, .0092, .0078, .003], m, seg=8)
        p.tube([(-.034, 0, .10), (-.058, -.008, .135), (-.064, -.016, .165), (-.064, -.018, .172)], [.012, .0105, .009, .003], m, seg=8); p.torus(0, 0, .0, .031, .003, 'mat_pal_metal', 'brass', 16, 5)
@prop('porcelain_hand')
def _(p):
    with p.at(0, 0, .02, rx=90): hand(p)
@prop('pallet')
def _(p): pallet(p)
def pallet(p):
    [p.box(0, -.4 + i * .8 / 6, .12, 1.2, .10, .02, 'mat_wood_raw', r=.003) for i in range(7)]; [p.box(x, 0, .02, .10, .9, .10, 'mat_wood_raw', r=.003) for x in (-.54, 0, .54)]; [p.box(0, y, 0, 1.2, .10, .02, 'mat_wood_raw', r=.003) for y in (-.4, 0, .4)]
def cbox(p, x, y, z, w, d, h, rz=0, tape=True, lab=True):
    with p.at(x, y, z, rz=rz):
        p.box(0, 0, 0, w, d, h, 'mat_carton', r=.004); p.box(0, 0, h - .0006, w * .999, .05, .0012, 'mat_pal_gloss', 'tan', r=0) if tape else None; p.box(0, -d / 2 - .0002, h * .62, .05, .0012, h * .38, 'mat_pal_gloss', 'tan', r=0) if tape else None
        if lab: p.quad(w * .22, -d / 2 - .0012, h * .32, min(.16, w * .35), min(.16, w * .35) / PRN['stencil_fragile'][4], 'stencil_fragile')
@prop('pallet_boxes')
def _(p):
    pallet(p); R = p.rnd; z = .14
    for L in range(3):
        for i in range(3 if L < 2 else 2):
            for j in range(2): cbox(p, -.39 + i * .39 + R.uniform(-.01, .01), -.22 + j * .44, z, .37, .42, .34, R.uniform(-2, 2), lab=(i + j + L) % 2 == 0)
        z += .342
    p.col(0, 0, 0, 1.2, .92, 1.16)
@prop('pallet_wrapped')
def _(p):
    pallet(p); [cbox(p, -.29 + i * .58, -.22 + j * .44, .14 + k * .40, .56, .42, .39, lab=k == 1) for i in range(2) for j in range(2) for k in range(3)]; p.box(0, 0, .15, 1.18, .90, 1.23, 'mat_plastic_clear', r=.03, seg=3)
@prop('boxes_stack')
def _(p): cbox(p, 0, 0, 0, .56, .42, .40, 3); cbox(p, .03, .01, .40, .46, .38, .32, -8); cbox(p, .50, .06, 0, .36, .34, .30, 14); cbox(p, -.02, 0, .72, .34, .28, .22, 20, lab=False)
@prop('box_carton')
def _(p): cbox(p, 0, 0, 0, .50, .38, .34)
@prop('box_open')
def _(p):
    w, d, h = .5, .4, .32; [p.box(s * w / 2, 0, 0, .006, d, h, 'mat_carton', r=0) for s in (-1, 1)]; [p.box(0, s * d / 2, 0, w, .006, h, 'mat_carton', r=0) for s in (-1, 1)]; p.box(0, 0, 0, w, d, .006, 'mat_carton', r=0)
    for s in (-1, 1):
        with p.at(s * w / 2, 0, h, ry=s * 128): p.box(0, 0, 0, .005, d, .20, 'mat_carton', r=0)
        with p.at(0, s * d / 2, h, rx=-s * 118): p.box(0, 0, 0, w, .005, .18, 'mat_carton', r=0)
    for i in range(5): p.box(-.14 + i * .07, .02, .05, .05, .2, .24 + .02 * (i % 2), 'mat_pal_plastic', ['black', 'red', 'cream', 'teal', 'mustard'][i], r=.004)
def shelf(p, W, D, H, zs, col='grey'):
    for sx in (-1, 1):
        for sy in (-1, 1): p.box(sx * (W / 2 - .02), sy * (D / 2 - .02), 0, .04, .04, H, STEEL, col, r=.004)
    for z in zs: p.box(0, 0, z, W - .02, D - .01, .025, STEEL, 'lightgrey', r=.004); [p.box(0, s * (D / 2 - .008), z - .03, W - .06, .012, .05, STEEL, col, r=.003) for s in (-1, 1)]
    for s in (-1, 1): p.bar((-W / 2 + .03, D / 2 - .01, .1), (W / 2 - .03, D / 2 - .01, H - .1), .005, STEEL, col, 5) if s > 0 else p.bar((W / 2 - .03, D / 2 - .01, .1), (-W / 2 + .03, D / 2 - .01, H - .1), .005, STEEL, col, 5)
@prop('shelf_metal')
def _(p):
    shelf(p, 1.5, .5, 2.0, (.12, .72, 1.32, 1.92)); R = p.rnd; cbox(p, -.42, 0, .145, .52, .40, .38, 2); cbox(p, .20, 0, .145, .50, .40, .34, -3); cbox(p, .0, .02, .745, .44, .36, .28, 5); [p.lathe(-.6 + i * .13, 0, .745, [(0, 0), (.05, 0), (.052, .13), (.045, .14), (0, .14)], STEEL, c, 14) for i, c in enumerate(('red', 'teal', 'grey'))]; p.box(.52, 0, .745, .26, .3, .22, 'mat_pal_plastic', 'blue', r=.02); cbox(p, -.38, 0, 1.345, .60, .38, .30, 0); [p.cyl(.15 + i * .20, 0, 1.345, .075, .22, 'mat_pal_plastic', c, seg=16) for i, c in enumerate(('white', 'orange', 'white'))]; cbox(p, .3, 0, 1.945, .5, .4, .26, 6, lab=False)
    p.col(0, 0, 0, 1.5, .5, 2.0)
@prop('shelf_cleaning')
def _(p):
    shelf(p, 1.2, .45, 1.8, (.15, .70, 1.25, 1.75), 'gunmetal')
    for j, z in enumerate((.725, 1.275)):
        for i in range(7): c = ['sky', 'green', 'white', 'yellow', 'pink', 'white', 'orange'][(i + j * 3) % 7]; p.lathe(-.48 + i * .155, 0, z, [(0, 0), (.045, 0), (.05, .02), (.05, .17), (.02, .22), (.02, .26), (0, .26)], 'mat_pal_plastic', c, 14); p.box(-.48 + i * .155, -.049, z + .05, .055, .003, .08, 'mat_pal_matte', 'white', r=0)
    [p.lathe(-.35 + i * .35, 0, .175, [(0, 0), (.12, 0), (.15, .26), (.145, .26), (.115, .012), (0, .012)], 'mat_pal_plastic', c, 20) for i, c in enumerate(('red', 'blue', 'yellow'))]; [p.lathe(-.4 + i * .13, 0, 1.775, [(.02, 0), (.055, 0), (.055, .10), (.02, .10), (.02, 0)], 'mat_pal_matte', 'white', 16) for i in range(6)]
def mhead(p, m='mat_porcelain', s=1.0, face=True):
    """faceless display head, about .32 high from the neck base"""
    with p.at(sc=s): p.meta([(0, .012, .215, .098, .86, 1.02, 1.12), (0, -.026, .165, .072, .82, .92, 1.0), (0, -.050, .118, .036, 1.0, .8, .8)], m, res=.022, tris=420); p.lathe(0, .012, 0, [(0, 0), (.055, 0), (.052, .02), (.046, .07), (.05, .13), (0, .15)], m, seg=18); p.ball(0, -.106, .182, .014, m, sc=(.8, .9, 1.7), seg=10) if face else None
def mtorso(p, m='mat_porcelain'):
    p.meta([(0, 0, .50, .135, 1.42, .80, .95), (0, 0, .36, .125, 1.15, .82, 1), (0, 0, .22, .11, 1.02, .82, 1), (0, .005, .08, .13, 1.15, .95, .8), (-.055, -.055, .44, .07, 1, .8, 1), (.055, -.055, .44, .07, 1, .8, 1)], m, res=.03, tris=900); p.lathe(0, 0, .60, [(.06, 0), (.052, .04), (.05, .07), (0, .07)], m, seg=18); [p.cyl(s * .185 - (.02 if s > 0 else 0), 0, .54, .048, .02, STEEL, 'steel', seg=16, axis='x') for s in (-1, 1)]
def marm(p, m='mat_porcelain'):
    """arm lying along +X, .62 long"""
    p.tube([(0, 0, .045), (.03, 0, .045), (.16, 0, .045), (.27, .005, .042), (.36, .01, .040), (.47, .012, .036), (.50, .012, .034)], [.046, .050, .046, .036, .037, .026, .024], m, seg=12); 
    with p.at(.49, .012, .034, ry=90, rz=0): hand(p, m)
def mleg(p, m='mat_porcelain'):
    """leg standing, .86 high"""
    p.tube([(0, 0, .86), (0, 0, .80), (0, -.004, .62), (0, .0, .44), (0, .012, .30), (0, .006, .12), (0, 0, .07)], [.078, .082, .074, .050, .056, .034, .036], m, seg=14); p.meta([(0, .01, .045, .042, 1, 1, .9), (0, -.06, .034, .036, 1.1, 1.4, .8), (0, -.12, .025, .030, 1.2, 1.3, .7)], m, res=.018, tris=300); p.cyl(0, 0, .86, .07, .012, STEEL, 'steel', seg=18)
@prop('mannequin_head')
def _(p): mhead(p)
@prop('mannequin_torso')
def _(p): mtorso(p)
@prop('mannequin_arm')
def _(p): marm(p)
@prop('mannequin_leg')
def _(p): mleg(p)
@prop('mannequin_parts')
def _(p):
    """heap on the floor"""
    with p.at(0, 0, .13, rx=84, rz=12): mtorso(p)
    with p.at(.45, -.1, 0, rz=70): marm(p)
    with p.at(-.55, -.15, .02, rz=-160): marm(p)
    with p.at(-.2, .55, .08, rx=90, rz=60): mleg(p)
    with p.at(.32, .30, .095, rx=-70, rz=-40): mhead(p)
@prop('shelf_mannequin')
def _(p):
    """rack with heads, arms and folded torsos; seven heads, the eighth place is empty"""
    shelf(p, 1.8, .60, 2.1, (.10, .72, 1.32, 1.92), 'gunmetal')
    for i in range(8):
        if i == 5: p.box(-.77 + i * .22, 0, 1.3455, .13, .13, .0008, 'mat_pal_matte', 'charcoal', r=0); continue
        with p.at(-.77 + i * .22, .0, 1.345, rz=0 if i != 2 else 24): mhead(p, face=True)
    for i in range(5):
        with p.at(-.80, -.18 + i * .09, .745 + .0 * i, rz=0): marm(p)
    for i in range(4):
        with p.at(.10, -.16 + i * .10, .745): marm(p)
    for i in range(2):
        with p.at(-.48 + i * .85, .0, .125, rz=[8, -14][i]): mtorso(p)
    with p.at(.0, .06, 1.945): p.box(-.4, 0, 0, .7, .42, .16, 'mat_carton', r=.004); p.box(.42, 0, 0, .5, .4, .13, 'mat_carton', r=.004)
    p.col(0, 0, 0, 1.8, .6, 2.1)
@prop('mannequin_crate')
def _(p):
    """upright shipping crate with a wrapped figure inside, front open"""
    W, D, H = .92, .74, 2.12; [p.box(s * (W / 2 - .015), 0, .06, .03, D, H - .06, 'mat_wood_raw', r=.004) for s in (-1, 1)]; [p.box(-W / 2 + (i + .5) * W / 5, D / 2 - .015, .06, W / 5 - .006, .03, H - .06, 'mat_wood_raw', r=.003) for i in range(5)]; [p.box(0, 0, z, W, D, .03, 'mat_wood_raw', r=.004) for z in (.05, H - .03)]; [p.box(0, y, 0, W, .09, .05, 'mat_wood_light', r=.004) for y in (-.28, .28)]
    for z in (.08, 1.0, H - .10): [p.box(s * (W / 2 + .008), 0, z, .02, D, .09, 'mat_wood_light', r=.004) for s in (-1, 1)]
    with p.at(0, .10, .08): [p_leg(p, s * .085) for s in (-1, 1)]; p.M = p.M @ Matrix.Translation((0, 0, .84)); mtorso(p); p.M = p.M @ Matrix.Translation((0, 0, .66)); mhead(p)
    p.grid(lambda u, v: ((.30 + .02 * sin(v * 14)) * cos(pi + u * pi * 1.0) * (1 - .35 * max(0, v - .8) / .2), .12 - (.26 + .02 * sin(v * 9 + u * 7)) * sin(u * pi) * (1 - .3 * max(0, v - .8) / .2) , .10 + v * 1.80), 14, 12, 'mat_plastic_clear', metres=(1, 1.8)); [p.torus(0, .10, z, .27, .010, 'mat_pal_gloss', 'tan', 22, 5) for z in (.62, 1.22)]
    p.quad(W / 2 + .0195, 0, 1.45, .3, .3 / PRN['stencil_fragile'][4], 'stencil_fragile', face='x'); p.col(0, 0, 0, W, D, H)
def p_leg(p, x):
    with p.at(x, 0, 0): mleg(p)
@prop('crate_hide')
def _(p):
    """big wooden crate, empty, open front: hiding place (inside .92 x .86 x 1.95)"""
    W, D, H = 1.06, .98, 2.05; n = 6
    for s in (-1, 1): [p.box(s * (W / 2 - .02), -D / 2 + (i + .5) * D / n, .05, .03, D / n - .012, H - .08, 'mat_wood_raw', r=.003) for i in range(n)]; [p.box(s * (W / 2 + .006), 0, z, .025, D, .10, 'mat_wood_light', r=.004) for z in (.04, H - .14)]
    [p.box(-W / 2 + (i + .5) * W / n, D / 2 - .015, .05, W / n - .012, .03, H - .08, 'mat_wood_raw', r=.003) for i in range(n)]; [p.box(0, -D / 2 + (i + .5) * D / n, H - .035, W + .02, D / n - .010, .035, 'mat_wood_raw', r=.003) for i in range(n)]; p.box(0, 0, 0, W, D, .05, 'mat_wood_raw', r=.003); p.quad(-W / 2 - .0195, 0, 1.1, .5, .5 / PRN['stencil_fragile'][4], 'stencil_fragile', face='-x')
    R = p.rnd; [p.bar((R.uniform(-.4, .4), R.uniform(-.4, .4), .055), (R.uniform(-.4, .4), R.uniform(-.4, .4), .06), .004, 'mat_pal_matte', 'sand', 4) for _ in range(26)]
    p.col(-W / 2 + .02, 0, 0, .04, D, H); p.col(W / 2 - .02, 0, 0, .04, D, H); p.col(0, D / 2 - .02, 0, W, .04, H); p.col(0, 0, H - .05, W, D, .05)
@prop('mop_bucket')
def _(p):
    p.box(0, 0, .07, .36, .52, .32, 'mat_pal_plastic', 'yellow', r=.05, seg=3, taper=(1.12, 1.08)); [p.ball(sx * .13, sy * .19, .035, .035, 'mat_pal_plastic', 'black', seg=10) for sx in (-1, 1) for sy in (-1, 1)]; p.box(0, .16, .38, .30, .20, .18, 'mat_pal_plastic', 'yellow', r=.03); p.lathe(0, -.04, .345, [(.14, 0), (0, .002)], 'mat_liquid', seg=18)
    p.bar((.02, .10, .20), (.10, .34, 1.48), .014, 'mat_wood_light'); p.bar((.15, .20, .5), (.20, .10, .80), .012, STEEL, 'steel')
@prop('extinguisher', wall=True)
def _(p): p.cyl(0, -.02, .02, .075, .40, 'mat_pal_gloss', 'red', seg=20, bev=.03); p.cyl(0, -.02, .42, .028, .05, STEEL, 'steel', seg=12); p.box(0, -.05, .47, .035, .13, .02, 'mat_pal_plastic', 'black', r=.006); p.tube(cr([(.03, -.02, .45), (.11, -.02, .42), (.105, -.02, .20)], 5), .011, 'mat_pal_plastic', 'black', 7); p.cyl(.105, -.02, .10, .018, .10, 'mat_pal_plastic', 'black', seg=10); p.box(0, -.0965, .16, .10, .004, .14, 'mat_pal_matte', 'white', r=0); p.box(0, .065, .05, .10, .02, .40, STEEL, 'gunmetal', r=.004)
@prop('ladder')
def _(p):
    for s in (-1, 1): p.bar((s * .24, -.38, 0), (s * .17, 0, 1.9), .022, STEEL, 'steel'); p.bar((s * .24, .42, 0), (s * .17, .02, 1.9), .018, 'mat_pal_plastic', 'yellow')
    for i in range(6): t = (i + 1) / 7; p.box(0, -.38 * (1 - t), 1.9 * t - .012, 2 * (.24 - .07 * t), .09, .024, STEEL, 'steel', r=.004)
    p.box(0, .0, 1.89, .40, .24, .04, 'mat_pal_plastic', 'yellow', r=.012); p.bar((-.2, -.18, .95), (-.2, .21, .95), .008, STEEL, 'steel')
@prop('toolbox')
def _(p): p.box(0, 0, 0, .46, .22, .17, 'mat_pal_gloss', 'red', r=.012); p.box(0, 0, .17, .46, .22, .06, 'mat_pal_gloss', 'red', r=.02); p.tube(cr([(-.12, 0, .23), (-.11, 0, .28), (.11, 0, .28), (.12, 0, .23)], 4), .010, STEEL, 'steel', 7); [p.box(s * .13, -.115, .14, .05, .012, .05, STEEL, 'steel', r=.004) for s in (-1, 1)]
@prop('hand_truck')
def _(p):
    for s in (-1, 1): p.tube(cr([(s * .19, .10, .12), (s * .19, .14, .7), (s * .18, .20, 1.15), (s * .10, .23, 1.28)], 4), .016, 'mat_pal_gloss', 'blue', 8); p.cyl(s * .24 - .025, .16, .12, .12, .05, 'mat_pal_plastic', 'black', seg=22, axis='x', bev=.012)
    p.bar((-.10, .23, 1.28), (.10, .23, 1.28), .016, 'mat_pal_gloss', 'blue'); [p.bar((-.19, .11 + .1 * z, z), (.19, .11 + .1 * z, z), .011, 'mat_pal_gloss', 'blue') for z in (.3, .55, .8)]; p.bar((-.24, .16, .12), (.24, .16, .12), .012, STEEL, 'steel'); p.box(0, -.06, 0, .46, .30, .012, STEEL, 'gunmetal', r=.004); p.box(0, .09, 0, .46, .012, .22, STEEL, 'gunmetal', r=.004)
@prop('boiler_tank')
def _(p):
    p.lathe(0, 0, .16, [(0, 0), (.30, 0), (.42, .06), (.45, .16), (.45, 1.40), (.42, 1.50), (.30, 1.56), (0, 1.58)], 'mat_paint_worn', seg=28); [p.torus(0, 0, z, .455, .016, STEEL, 'gunmetal', 30, 6) for z in (.40, 1.0, 1.52)]; [p.cyl(.33 * cos(a), .33 * sin(a), 0, .03, .22, STEEL, 'gunmetal', seg=10) for a in (.8, 2.4, 3.9, 5.5)]; p.cyl(0, 0, 1.72, .05, .25, STEEL, 'copper', seg=14)
    p.cyl(0, -.44, 1.18, .075, .05, STEEL, 'steel', seg=22, axis='y'); p.quad(0, -.4915, 1.18, .125, .125, 'gauge', 'mat_prints_gloss'); p.box(0, -.47, .42, .26, .06, .26, STEEL, 'gunmetal', r=.02)
    with p.part('emi_glow'): p.box(0, -.5005, .49, .16, .004, .05, 'emi_candle' if 0 else 'emi_warm', r=0)
@prop('workbench')
def _(p):
    W, D = 1.8, .7; p.box(0, 0, .84, W, D, .06, 'mat_wood_mid', r=.008); p.legs4(W - .16, D - .14, .84, .035, STEEL, 'gunmetal'); p.box(0, 0, .22, W - .1, D - .1, .025, STEEL, 'grey', r=.004); p.box(0, D / 2 - .012, .90, W, .02, .72, 'mat_wood_raw', r=.003)
    for i, (x, l) in enumerate(((-.7, .30), (-.55, .24), (-.40, .26))): p.box(x, D / 2 - .035, 1.52 - l, .026, .014, l * .62, 'mat_pal_plastic', ['red', 'yellow', 'blue'][i], r=.006); p.bar((x, D / 2 - .035, 1.52 - l * .4), (x, D / 2 - .035, 1.52), .006, STEEL, 'steel')
    p.box(.05, D / 2 - .035, 1.18, .03, .02, .30, 'mat_wood_light', r=.008); p.box(.05, D / 2 - .035, 1.46, .13, .035, .045, STEEL, 'gunmetal', r=.008); p.torus(.45, D / 2 - .04, 1.36, .10, .012, 'mat_pal_plastic', 'orange', 22, 6, axis='y'); p.torus(.45, D / 2 - .055, 1.355, .095, .012, 'mat_pal_plastic', 'orange', 22, 6, axis='y')
    p.box(.62, -.20, .90, .13, .20, .06, STEEL, 'blue', r=.012); p.box(.62, -.26, .96, .16, .03, .07, STEEL, 'steel', r=.006); p.box(.62, -.16, .96, .16, .05, .07, STEEL, 'blue', r=.010); p.bar((.62, -.36, .985), (.62, -.12, .985), .010, STEEL, 'steel'); p.bar((.55, -.36, .985), (.69, -.36, .985), .006, STEEL, 'steel')
    with p.at(-.35, -.05, .90, rz=20): p.box(0, 0, 0, .36, .19, .15, 'mat_pal_gloss', 'red', r=.012)
    cbox(p, .3, 0, .245, .5, .4, .30, 4); cbox(p, -.4, 0, .245, .42, .4, .24, -6, lab=False); [p.lathe(.1 + i * .1, .12, .90, [(0, 0), (.036, 0), (.036, .10), (0, .10)], STEEL, c, 14) for i, c in enumerate(('grey', 'red'))]
@prop('barrel')
def _(p): p.lathe(0, 0, 0, [(0, .015), (.27, .015), (.285, 0), (.29, .02), (.285, .05), (.285, .28), (.297, .30), (.285, .32), (.285, .56), (.297, .58), (.285, .60), (.285, .84), (.29, .87), (.275, .88), (.27, .865), (0, .865)], 'mat_paint_worn_blue', seg=30); p.cyl(.16, 0, .865, .035, .02, STEEL, 'steel', seg=14); p.quad(0, -.2865, .44, .20, .20, 'hazard_elec') if 0 else None
@prop('filing_cabinet')
def _(p):
    p.box(0, 0, .03, .46, .60, 1.30, STEEL, 'sand', r=.012); p.box(0, 0, 0, .42, .54, .04, 'mat_pal_matte', 'black', r=.004)
    for i in range(4):
        z = .06 + i * .32; o = .20 if i == 2 else 0; p.box(0, -.302 - o, z, .42, .016, .30, STEEL, 'bone', r=.006); p.box(0, -.318 - o, z + .20, .12, .02, .02, STEEL, 'steel', r=.006); p.box(0, -.312 - o, z + .245, .08, .004, .03, 'mat_pal_matte', 'white', r=0)
        if o: [p.box(s * .195, -.2 - o / 2, z + .02, .006, o + .1, .20, STEEL, 'grey', r=0) for s in (-1, 1)]; [p.box(0, -.31 - .02 - k * .028, z + .03, .36, .010, .25 + .01 * (k % 3), 'mat_pal_matte', ['mustard', 'sand', 'cream'][k % 3], r=.001) for k in range(6)]
@prop('archive_shelf', ao_dist=.2)
def _(p):
    """double-sided steel rack full of tapes; both long faces dressed"""
    W, D, H = 2.4, .62, 2.2; Z = (.10, .50, .90, 1.30, 1.70); [p.box(s * (W / 2 - .015), 0, 0, .03, D, H, STEEL, 'darkgreen', r=.005) for s in (-1, 1)]; p.box(0, 0, 0, .025, D - .02, H, STEEL, 'darkgreen', r=.004); [p.box(0, 0, z, W - .03, D - .02, .025, STEEL, 'darkgreen', r=.004) for z in Z]; p.box(0, 0, H - .02, W, D, .025, STEEL, 'darkgreen', r=.004); p.box(0, 0, .1, W - .04, .006, H - .12, STEEL, 'gunmetal', r=0)
    R = p.rnd; a = PRN['vhs_spines'][4]
    for z in Z:
        for s in (-1, 1):
            for c in (-1, 1):
                k = R.random()
                if k < .60:
                    w = 1.0 if R.random() < .6 else R.uniform(.6, .9); h = .19; x = c * (W / 4) - (0 if w == 1 else (.5 - w / 2) * R.choice((-1, 1))); y = s * (D / 2 - .13); p.box(x, y, z + .025, w, .16, h, 'mat_pal_plastic', 'black', r=.002)
                    n = max(1, round(w / (h * a))); [p.quad(x - w / 2 + (i + .5) * w / n, y + s * .0808, z + .025 + h / 2, w / n - .001, h - .004, 'vhs_spines', face='-y' if s < 0 else 'y') for i in range(n)]
                elif k < .92: [cbox(p, c * (W / 4) - .27 + i * .52, s * (D / 2 - .15), z + .025, .44 + R.uniform(-.04, .03), .26, R.uniform(.24, .30), R.uniform(-4, 4) + (0 if s < 0 else 180), lab=R.random() < .5) for i in range(2)]
                else: [p.cyl(c * W / 4 - .2 + i * .02, s * (D / 2 - .14), z + .16, .13, .018, STEEL, 'steel', seg=20, axis='x') for i in range(8)]
    for c in range(2): p.box(-W / 2 - .003 if c == 0 else W / 2 + .003, 0, 1.45, .006, .22, .16, 'mat_pal_plastic', 'cream', r=.002)
    p.col(0, 0, 0, W, D, H)
@prop('shelf_lostfound')
def _(p):
    """LOST & FOUND shelf: one of everything, and a row of single children's shoes"""
    shelf(p, 2.0, .45, 1.7, (.12, .62, 1.12, 1.62), 'gunmetal'); 
    for i, c in enumerate(('red', 'navy', 'pink', 'teal', 'white', 'mustard', 'purple')): x = -.84 + i * .235; p.box(x, 0, 1.145, .075, .19, .022, 'mat_pal_plastic', 'white', r=.008); p.ball(x, .035, 1.18, .05, 'mat_pal_gloss', c, sc=(.75, 1.1, .8), seg=12); p.ball(x, -.05, 1.175, .042, 'mat_pal_gloss', c, sc=(.85, 1.1, .6), seg=12)
    p.tube(cr([(-.7, 0, .645), (-.7, 0, .75), (-.68, 0, .95), (-.60, 0, 1.0), (-.55, 0, .95)], 4), .012, 'mat_wood_dark', seg=7) if 0 else None
    p.lathe(-.72, 0, .645, [(0, 0), (.02, 0), (.10, .20), (.07, .24), (.02, .26), (0, .26)], 'mat_fabric_red', seg=16); p.box(-.35, 0, .645, .30, .16, .26, 'mat_leather_tan', r=.04, seg=3); p.torus(-.35, 0, .90, .08, .010, 'mat_leather_tan', None, 18, 6, axis='y'); p.lathe(.05, 0, .645, [(0, 0), (.13, 0), (.14, .01), (.07, .02), (.075, .10), (.05, .12), (0, .12)], 'mat_pal_matte', 'sand', 22); p.box(.38, 0, .645, .24, .18, .28, 'mat_pal_plastic', 'sky', r=.05, seg=3); p.box(.38, -.095, .69, .16, .02, .12, 'mat_pal_plastic', 'pink', r=.02); p.box(.75, 0, .645, .25, .30, .10, 'mat_plaid', r=.03, seg=3)
    cbox(p, -.6, 0, .145, .55, .38, .30, 2); cbox(p, .1, 0, .145, .5, .36, .26, -5); p.box(.68, 0, .145, .36, .28, .20, 'mat_pal_plastic', 'red', r=.03); cbox(p, .4, 0, 1.645, .5, .36, .24, 3, lab=False); [p.bar((-.75 + i * .07, .05, 1.655), (-.40 + i * .07, -.02, 1.69), .016, 'mat_pal_matte', c) for i, c in enumerate(('black', 'navy', 'red'))]
    p.col(0, 0, 0, 2, .45, 1.7)
@prop('corkboard', wall=True)
def _(p): p.box(0, 0, 0, 1.3, .03, .9, 'mat_wood_mid', r=.008); p.quad(0, -.0158, .45, 1.22, .82, 'corkboard', 'mat_prints')
@prop('clock_wall', wall=True)
def _(p):
    p.cyl(0, .03, .17, .17, .05, 'mat_pal_plastic', 'black', seg=36, axis='y', bev=.012); p.quad(0, -.0212, .17, .30, .30, 'clock', 'mat_prints')
    with p.part('hand_hour', (0, -.024, .17)): p.box(0, -.024, .165, .014, .003, .085, 'mat_pal_matte', 'black', r=0)
    with p.part('hand_minute', (0, -.027, .17)): p.box(0, -.027, .165, .009, .003, .125, 'mat_pal_matte', 'black', r=0)
@prop('trash_bag')
def _(p): p.meta([(0, 0, .20, .25, 1, .95, .8), (.10, .05, .14, .18), (-.12, .03, .13, .16), (0, 0, .42, .07)], 'mat_pal_gloss', 'black', res=.055, tris=520); p.lathe(0, 0, .43, [(.03, 0), (.025, .03), (.07, .10), (.05, .10), (0, .05)], 'mat_pal_gloss', 'black', 10)
@prop('crank_box', wall=True)
def _(p):
    """hand crank for the entrance shutter; part crank spins about local Z"""
    p.box(0, 0, 0, .34, .20, .46, 'mat_paint_worn', r=.02); p.quad(0, -.1012, .36, .26, .08, 'push_bar'); p.cyl(0, -.10, .18, .06, .03, STEEL, 'steel', seg=18, axis='y'); [p.cyl(s * .14, -.10, z, .010, .008, STEEL, 'steel', seg=6, axis='y') for s in (-1, 1) for z in (.03, .43)]
    with p.part('crank', (0, -.15, .18)): p.cyl(0, -.13, .18, .03, .05, STEEL, 'gunmetal', seg=14, axis='y'); p.bar((0, -.165, .18), (0, -.165, .38), .013, STEEL, 'steel'); p.cyl(0, -.165, .38, .022, .11, 'mat_pal_plastic', 'red', seg=14, axis='y')
@prop('lever_release', wall=True)
def _(p):
    """red shutter-release lever under a glass flap; part lever (about X), part flap (hinge at the top)"""
    p.box(0, 0, 0, .22, .07, .34, 'mat_pal_plastic', 'yellow', r=.014); p.box(0, -.03, .03, .16, .02, .26, 'mat_pal_plastic', 'black', r=.008)
    with p.part('lever', (0, -.045, .10)):
        with p.at(0, -.045, .10, rx=20): p.bar((0, 0, 0), (0, 0, .14), .011, STEEL, 'steel'); p.box(0, 0, .12, .10, .03, .035, 'mat_pal_gloss', 'red', r=.014, seg=3)
    with p.part('flap', (0, -.04, .30)): p.box(0, -.13, .02, .19, .005, .29, 'mat_plastic_clear', r=.002) if 0 else p.box(0, -.125, .03, .18, .006, .27, 'mat_plastic_clear', r=.002); [p.box(s * .09, -.08, .03, .006, .09, .27, 'mat_plastic_clear', r=.002) for s in (-1, 1)]
@prop('av_cart')
def _(p):
    """rolling TV + VCR cart (tape station). parts screen_1, emi_led, deck_slot"""
    for z in (.10, .52, .98): p.box(0, 0, z, .74, .52, .03, STEEL, 'black', r=.008)
    for sx in (-1, 1):
        for sy in (-1, 1): p.bar((sx * .34, sy * .23, .06), (sx * .34, sy * .23, 1.0), .014, STEEL, 'steel'); p.cyl(sx * .34 - .015, sy * .23, .035, .035, .03, 'mat_pal_plastic', 'black', seg=14, axis='x')
    W, H = .60, .50; p.box(0, -.04, 1.01, W, .28, H, 'mat_pal_plastic', 'charcoal', r=.03, seg=3); p.box(0, .15, 1.05, W - .14, .20, H - .12, 'mat_pal_plastic', 'charcoal', r=.05, seg=3); p.box(-.045, -.182, 1.055, W - .13, .016, H - .09, 'mat_pal_gloss', 'black', r=.02); screen(p, 1, -.045, -.191, 1.26, W - .19, H - .15, 'static', bulge=.016); [p.cyl(.255, -.18, z, .018, .02, 'mat_pal_plastic', 'grey', seg=12, axis='y') for z in (1.40, 1.34)]; [p.box(.255, -.184, 1.10 + i * .02, .045, .008, .008, 'mat_pal_plastic', 'black', r=.002) for i in range(7)]
    p.box(0, -.04, .55, .43, .34, .095, 'mat_pal_plastic', 'bone', r=.008); p.box(0, -.212, .555, .42, .006, .085, 'mat_pal_plastic', 'black', r=.003); p.box(-.07, -.2165, .597, .20, .004, .03, 'mat_pal_plastic', 'charcoal', r=.002); [p.box(.09 + i * .035, -.217, .57, .026, .008, .018, 'mat_pal_plastic', 'lightgrey', r=.002) for i in range(3)]
    with p.part('deck_slot', (-.07, -.22, .612)): p.box(-.07, -.219, .60, .19, .002, .024, 'mat_pal_matte', 'black', r=0)
    with p.part('emi_led'): p.box(.12, -.2165, .608, .06, .003, .016, 'emi_green', r=0, seg=1)
    [p.box(-.24 + i * .032, .0, .13, .028, .19, .105, 'mat_pal_plastic', ['black', 'charcoal'][i % 2], r=.002) for i in range(9)]; p.tube(cr([(.2, .13, .60), (.27, .26, .75), (.12, .24, 1.05)], 5), .006, 'mat_pal_plastic', 'black', 6)
    p.col(0, 0, 0, .76, .54, 1.02); p.col(0, 0, 1.0, .6, .4, .52)
@prop('storage_bench')
def _(p):
    """long bench with foot tags, wax tins and a half dressed arm"""
    p.box(0, 0, .80, 2.2, .75, .05, 'mat_wood_raw', r=.008); p.legs4(2.0, .6, .80, .035, 'mat_wood_raw'); p.box(0, 0, .22, 2.0, .6, .03, 'mat_wood_raw', r=.004); [p.box(s * 1.0, 0, .45, .05, .55, .06, 'mat_wood_raw', r=.004) for s in (-1, 1)]
    with p.at(-.75, -.05, .85, rz=8): marm(p)
    with p.at(.30, .10, .85, rz=-20): mhead(p)
    [p.lathe(.62 + i * .14, .14, .85, [(0, 0), (.055, 0), (.055, .06), (.05, .07), (0, .07)], STEEL, c, 18) for i, c in enumerate(('brass', 'steel', 'red'))]; p.box(.7, -.15, .85, .26, .16, .02, 'mat_pal_matte', 'cream', r=.002); [p.box(-.1 + i * .06, -.22 + .02 * (i % 2), .851, .05, .09, .001, 'mat_pal_matte', 'sand', r=0) for i in range(7)]; cbox(p, -.5, 0, .25, .6, .45, .32, 3); cbox(p, .4, 0, .25, .5, .42, .28, -7); p.bar((-.1, .2, .855), (.12, .26, .86), .009, 'mat_wood_dark'); p.box(.15, .27, .855, .05, .025, .02, 'mat_pal_matte', 'black', r=.004)
    p.col(0, 0, 0, 2.2, .75, .85)
@prop('forklift_jack')
def _(p):
    """hand pallet jack"""
    for s in (-1, 1): p.box(s * .20, -.35, .06, .16, 1.15, .05, 'mat_pal_gloss', 'orange', r=.012); p.cyl(s * .20 - .04, -.80, .04, .04, .08, 'mat_pal_plastic', 'black', seg=14, axis='x')
    p.box(0, .26, .06, .56, .16, .34, 'mat_pal_gloss', 'orange', r=.03); p.cyl(0, .30, .10, .06, .40, STEEL, 'steel', seg=16); [p.cyl(s * .08 - .03, .36, .09, .09, .06, 'mat_pal_plastic', 'black', seg=18, axis='x') for s in (-1, 1)]; p.bar((0, .34, .40), (0, .52, 1.12), .02, 'mat_pal_gloss', 'orange'); p.torus(0, .55, 1.22, .11, .016, 'mat_pal_plastic', 'black', 20, 7, axis='y')
@prop('fan_floor')
def _(p):
    p.cyl(0, 0, 0, .20, .04, 'mat_pal_plastic', 'charcoal', seg=26); p.bar((0, 0, .04), (0, 0, .60), .02, STEEL, 'steel'); p.cyl(0, .12, .75, .08, .14, 'mat_pal_plastic', 'charcoal', seg=18, axis='y'); [p.torus(0, y, .75, r, .006, STEEL, 'steel', 30, 5, axis='y') for y, r in ((-.05, .24), (.02, .24), (-.08, .14))]; [p.tube([(.05 * cos(a), -.09, .75 + .05 * sin(a)), (.16 * cos(a), -.08, .75 + .16 * sin(a)), (.24 * cos(a), -.04, .75 + .24 * sin(a)), (.24 * cos(a), .03, .75 + .24 * sin(a))], .0035, STEEL, 'steel', 4) for a in [k * pi / 8 for k in range(16)]]
    with p.part('blades', (0, -.02, .75)):
        for i in range(4):
            with p.at(0, -.02, .75, ry=i * 90, rx=0): p.box(.11, 0, -.05, .17, .012, .10, 'mat_pal_plastic', 'teal', r=.005)
@prop('ceiling_sprinkler_leak')
def _(p): p.lathe(0, 0, 0, [(.42, 0), (.30, .003), (0, .004)], 'mat_liquid', seg=22, fn=lambda a, i: 1 + .18 * sin(3 * a + 1) + .08 * sin(7 * a))
