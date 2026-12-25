"""Food court and kitchens. The zone model already has counters, canopies and menu boards; these are the machines, the food and the furniture."""
from lib import *
from m_tech import screen
def bun(p, r, z, h=.5, seeds=26, seg=28):
    p.lathe(0, 0, z, [(0, 0), (r * .96, 0), (r, r * .10), (r * .98, r * .22), (r * .86, r * h * .72), (r * .58, r * h * .95), (r * .25, r * h * 1.05), (0, r * h * 1.07)], 'mat_pal_plastic', 'bread', seg)
    for i in range(seeds): a = i * 2.39996; q = r * .82 * math.sqrt((i + .5) / seeds); zz = z + r * h * (1.07 - .55 * (q / r) ** 2.6); p.ball(q * cos(a), q * sin(a), zz, r * .035, 'mat_pal_matte', 'ivory', sc=(1.5 if i % 2 else 1, 1 if i % 2 else 1.5, .6), seg=6, rings=4)
def wavy(p, r, z, amp, th, mat, col, n=9, seg=54):
    f = lambda a, k=1: r * (1 + .05 * sin(n * a) * k); vs = []; 
    p.lathe(0, 0, z, [(0, 0), (r * .8, 0), (r, -amp), (r * 1.06, -amp * .4), (r * .98, th), (r * .7, th), (0, th)], mat, col, seg, fn=lambda a, i: 1 + (.055 * sin(n * a + i * .4) if 2 <= i <= 4 else 0))
def burger(p, r, layers=2, seg=28):
    z = 0; p.lathe(0, 0, 0, [(0, 0), (r * .85, 0), (r * .98, r * .08), (r, r * .2), (r * .94, r * .28), (0, r * .28)], 'mat_pal_plastic', 'bread', seg); z = r * .27
    for i in range(layers):
        wavy(p, r * 1.02, z + r * .04, r * .05, r * .06, 'mat_pal_plastic', 'lettuce', 9 + i); z += r * .07
        p.lathe(0, 0, z, [(0, 0), (r * .92, 0), (r * 1.0, r * .06), (r * 1.0, r * .17), (r * .92, r * .23), (0, r * .23)], 'mat_pal_matte', 'patty', seg, fn=lambda a, k: 1 + .02 * sin(11 * a + k)); z += r * .22
        with p.at(0, 0, z, rz=20 + 30 * i): p.grid(lambda u, v: ((u - .5) * r * 1.72, (v - .5) * r * 1.72, r * .035 - (r * .26 * max(0, (math.hypot(u - .5, v - .5) - .47) / .24) ** 1.3)), 8, 8, 'mat_pal_gloss', 'cheese')
        z += r * .035
        if i == layers - 1: [p.cyl(r * .42 * cos(a), r * .42 * sin(a), z, r * .46, r * .08, 'mat_pal_gloss', 'tomato', seg=20, bev=r * .02) for a in (.4, 2.5, 4.6)]; z += r * .08
    wavy(p, r * 1.0, z + r * .02, r * .06, r * .05, 'mat_pal_plastic', 'lettuce', 8); bun(p, r, z + r * .05, .62)
@prop('giant_burger')
def _(p):
    """display burger, .9 m across, on a red disc; the pride of Big Smile Burgers"""
    p.lathe(0, 0, 0, [(0, 0), (.48, 0), (.5, .015), (.5, .045), (.48, .06), (0, .06)], 'mat_pal_gloss', 'red', 40); p.torus(0, 0, .03, .5, .012, 'mat_pal_metal', 'brass', 40, 6)
    with p.at(0, 0, .06): burger(p, .42, 3)
    p.bar((0, 0, .9), (0, 0, 1.13), .008, 'mat_pal_matte', 'white'); p.prism(.09, 0, 1.07, [(-.09, -.05), (.09, 0), (-.09, .05)], .006, 'mat_pal_plastic', 'yellow', r=.002)
@prop('merryfield_monster')
def _(p):
    """the edible one: on a tray with fries and a card; part burger"""
    p.box(0, 0, 0, .46, .34, .012, 'mat_pal_plastic', 'red', r=.006); p.box(0, 0, .012, .47, .35, .012, 'mat_pal_plastic', 'red', r=.005) if 0 else None; p.quad(0, 0, .0125, .42, .29, 'tray_paper', 'mat_paper', 'z')
    with p.part('burger', (-.05, 0, .013)):
        with p.at(-.05, 0, .013): burger(p, .13, 3, 24)
    p.bar((-.05, 0, .28), (-.05, 0, .37), .0025, 'mat_wood_light'); p.prism(-.02, 0, .35, [(-.03, -.018), (.03, 0), (-.03, .018)], .002, 'mat_pal_plastic', 'yellow', r=0)
    with p.at(.15, .02, .013, rz=-15): fries(p)
@prop('burger_small')
def _(p): burger(p, .05, 1, 18)
def fries(p):
    p.grid(lambda u, v: ((.038 + .01 * v) * cos(2 * pi * u), (.024 + .006 * v) * sin(2 * pi * u), .0 + v * (.085 + .02 * cos(4 * pi * u))), 16, 2, 'mat_pal_leaf', 'red', closed_u=True); R = random.Random(4)
    for i in range(16): x, y = R.uniform(-.03, .03), R.uniform(-.015, .015); p.box(x, y, .03, .008, .008, R.uniform(.075, .11), 'mat_pal_matte', 'cheese', r=.001, seg=1)
@prop('fries_small')
def _(p): fries(p)
@prop('tray')
def _(p): p.box(0, 0, 0, .40, .28, .010, 'mat_pal_plastic', 'terracotta', r=.004); [p.box(x, y, .006, w, d, .016, 'mat_pal_plastic', 'terracotta', r=.005) for x, y, w, d in ((0, .137, .41, .014), (0, -.137, .41, .014), (.2, 0, .014, .28), (-.2, 0, .014, .28))]; p.quad(0, 0, .0105, .37, .24, 'tray_paper', 'mat_paper', 'z')
def cup(p, x, y, z, s=1, c='red', lid=True): p.lathe(x, y, z, [(0, 0), (.028 * s, 0), (.038 * s, .11 * s), (0, .11 * s)], 'mat_pal_matte', c, 16); (p.lathe(x, y, z + .108 * s, [(.041 * s, 0), (.042 * s, .006 * s), (.036 * s, .014 * s), (0, .014 * s)], 'mat_pal_gloss', 'white', 16), p.bar((x, y, z + .1 * s), (x + .012, y, z + .20 * s), .003, 'mat_pal_plastic', 'sky')) if lid else None
def tray_(p, c='terracotta'):
    REG['tray'][0](p)
@prop('tray_meal')
def _(p):
    tray_(p); 
    with p.at(-.08, -.02, .011): burger(p, .052, 1, 18)
    with p.at(.05, .05, .011, rz=20): fries(p)
    cup(p, .14, -.03, .011); p.ball(.02, -.09, .02, .016, 'mat_pal_matte', 'white', sc=(1.4, 1, .6), seg=7, rings=4)
@prop('tray_mess', ao_dist=.08)
def _(p):
    tray_(p); p.quad(.05, .02, .012, .16, .16, 'pack_burger', 'mat_paper', 'z')
    with p.at(.12, .04, .034, rx=90, rz=35): cup(p, 0, 0, -.05, 1, 'teal', False)
    for i in range(9): R = p.rnd; p.box(R.uniform(-.15, .1), R.uniform(-.09, .09), .012, .05, .008, .008, 'mat_pal_matte', 'cheese', r=.001, seg=1)
    p.ball(-.1, .06, .03, .03, 'mat_pal_matte', 'white', sc=(1.2, 1, .6), seg=9, rings=6)
@prop('tray_stack')
def _(p):
    for i in range(12): 
        with p.at(p.rnd.uniform(-.006, .006), p.rnd.uniform(-.006, .006), i * .015): p.box(0, 0, 0, .41, .29, .013, 'mat_pal_plastic', ['terracotta', 'mustard', 'teal'][(i // 4) % 3], r=.005)
prop('cup_soda')(lambda p: cup(p, 0, 0, 0, 1, 'red'))
@prop('cups_stack')
def _(p):
    for j, c in enumerate(('red', 'teal', 'yellow')):
        for i in range(9): p.lathe(j * .09, 0, .012 * i, [(.026, 0), (.037, .105), (.035, .105), (.024, .004), (0, .004)], 'mat_pal_matte', c, 14)
@prop('pretzel')
def _(p): p.tube(cr([(0, -.03, .014), (.05, -.045, .014), (.075, 0, .014), (.05, .05, .016), (.0, .02, .024), (-.045, -.045, .016), (-.02, -.058, .014), (0, -.045, .024), (.02, -.058, .014), (.045, -.045, .026), (0, .02, .028), (-.05, .05, .016), (-.075, 0, .014), (-.05, -.045, .014)], 4, True), .0125, 'mat_pal_gloss', 'bread', 8, closed=True); [p.box(.06 * cos(i * .9), .035 * sin(i * .9), .026, .004, .004, .004, 'mat_pal_matte', 'white', r=0) for i in range(8)]
@prop('crackers')
def _(p):
    p.box(0, 0, 0, .12, .055, .035, 'mat_plastic_clear', r=.008); [p.box(-.045 + i * .018, 0, .004, .007, .044, .028, 'mat_pal_matte', 'orange', r=.002) for i in range(6)]; [p.box(-.045 + i * .018 + .008, 0, .006, .006, .040, .024, 'mat_pal_matte', 'tan', r=.002) for i in range(5)]
@prop('food_table')
def _(p):
    p.lathe(0, 0, .70, [(0, 0), (.44, 0), (.46, .014), (.46, .032), (.44, .042), (0, .042)], 'mat_pal_gloss', 'cream', 36); p.torus(0, 0, .722, .46, .011, 'mat_pal_metal', 'steel', 36, 6); p.lathe(0, 0, 0, [(0, 0), (.27, 0), (.28, .012), (.12, .04), (.04, .08), (.035, .3), (.035, .62), (.08, .69), (.2, .70), (0, .70)], 'mat_pal_metal', 'steel', 28)
    p.box(.08, .05, .742, .10, .07, .07, 'mat_pal_metal', 'steel', r=.006); p.box(.08, .05, .75, .085, .072, .05, 'mat_pal_matte', 'white', r=.003); [p.lathe(-.05 - i * .05, .08, .742, [(0, 0), (.015, 0), (.018, .07), (.008, .09), (.004, .115), (0, .115)], 'mat_pal_gloss', c, 12) for i, c in enumerate(('red', 'mustard'))]
@prop('food_chair')
def _(p):
    p.box(0, -.01, .43, .42, .40, .028, 'mat_pal_plastic', 'teal', r=.014, seg=3)
    with p.at(0, .19, .46, rx=-10): p.box(0, 0, .06, .41, .024, .36, 'mat_pal_plastic', 'teal', r=.012, seg=3); p.box(0, -.002, .16, .16, .028, .05, 'mat_pal_plastic', 'darkteal', r=.012); [p.bar((s * .17, .01, -.04), (s * .17, .012, .10), .011, 'mat_pal_metal', 'steel') for s in (-1, 1)]
    p.legs4(.34, .32, .435, .0135, 'mat_pal_metal', 'steel', splay=.035)
@prop('highchair')
def _(p): p.box(0, 0, .52, .32, .30, .03, 'mat_wood_light', r=.01); p.legs4(.30, .28, .54, .015, 'mat_wood_light', splay=.07); [p.box(s * .16, 0, .55, .022, .30, .18, 'mat_wood_light', r=.008) for s in (-1, 1)]; p.box(0, .14, .55, .32, .022, .30, 'mat_wood_light', r=.008); p.box(0, -.16, .70, .36, .10, .02, 'mat_wood_light', r=.008); p.box(0, .02, .18, .34, .3, .02, 'mat_wood_light', r=.006)
@prop('station_burger')
def _(p):
    """grill + twin fryer, back unit for the burger stall, 2.4 m"""
    p.box(0, 0, .10, 2.4, .72, .78, 'mat_steel', r=.012); [p.cyl(x, y, 0, .025, .10, 'mat_pal_plastic', 'black', seg=10) for x in (-1.1, 0, 1.1) for y in (-.28, .28)]; p.box(0, .34, .88, 2.4, .04, .36, 'mat_steel', r=.006); p.box(-.5, -.01, .88, 1.3, .62, .035, 'mat_pal_metal', 'gunmetal', r=.008); p.box(-.5, -.34, .87, 1.3, .05, .05, 'mat_pal_metal', 'steel', r=.01)
    for i in range(5): p.cyl(-1.05 + i * .275, -.365, .74, .028, .03, 'mat_pal_plastic', 'black', seg=14, axis='y'); 
    for i in range(6): x, y = -1.0 + (i % 3) * .24, -.14 + (i // 3) * .22; p.lathe(x, y, .915, [(0, 0), (.055, 0), (.058, .012), (.05, .02), (0, .02)], 'mat_pal_matte', 'patty', 14)
    for sx in (.45, .85):
        p.box(sx, 0, .87, .36, .54, .02, 'mat_pal_metal', 'steel', r=.004); p.box(sx, -.02, .875, .28, .42, .018, 'mat_liquid', r=.002); p.box(sx, -.10, .885, .12 * 2, .30, .05, 'mat_pal_metal', 'gunmetal', r=.006); p.bar((sx, -.24, .92), (sx, -.44, 1.0), .010, 'mat_pal_plastic', 'black'); [p.box(sx + p.rnd.uniform(-.09, .09), -.10 + p.rnd.uniform(-.11, .11), .925, .05, .010, .010, 'mat_pal_matte', 'cheese', r=.001, seg=1) for _ in range(12)]
    with p.at(-.2, .1, .915, rz=30): p.box(0, 0, .0, .10, .12, .003, 'mat_pal_metal', 'steel', r=0); p.bar((0, -.06, .003), (0, -.30, .05), .010, 'mat_pal_plastic', 'black')
    [p.box(-.9 + i * .6, -.362, .22, .52, .012, .40, 'mat_pal_metal', 'steel', r=.006) for i in range(4)]
@prop('station_noodle')
def _(p):
    p.box(0, 0, .10, 2.4, .70, .78, 'mat_steel', r=.012); [p.cyl(x, y, 0, .025, .10, 'mat_pal_plastic', 'black', seg=10) for x in (-1.1, 0, 1.1) for y in (-.28, .28)]; p.box(0, .33, .88, 2.4, .04, .30, 'mat_pal_gloss', 'red', r=.006)
    for x, r, h in ((-.85, .22, .36), (-.32, .20, .30)): p.torus(x, 0, .90, r * .9, .014, 'mat_pal_metal', 'gunmetal', 24, 6); p.lathe(x, 0, .91, [(0, 0), (r * .95, 0), (r, .02), (r, h), (r * 1.05, h + .01), (r * .95, h + .008), (r * .95, h - .05), (0, h - .05)], 'mat_pal_metal', 'steel', 28); p.lathe(x, 0, .91 + h - .045, [(r * .94, 0), (0, .004)], 'mat_liquid', seg=22); [p.tube(cr([(x + s * r, 0, .91 + h * .6), (x + s * (r + .06), 0, .91 + h * .64), (x + s * (r + .06), 0, .91 + h * .8), (x + s * r, 0, .91 + h * .82)], 3), .010, 'mat_pal_metal', 'steel', 6) for s in (-1, 1)]
    for i in range(4): p.lathe(.28, 0, .88 + i * .105, [(0, 0), (.18, 0), (.18, .1), (.17, .1), (.17, .02), (0, .02)], 'mat_wood_light', None, 26); p.torus(.28, 0, .93 + i * .105, .181, .006, 'mat_pal_matte', 'brown', 26, 5)
    p.lathe(.28, 0, 1.30, [(.18, 0), (.18, .02), (.1, .06), (0, .07)], 'mat_wood_light', None, 26); p.ball(.28, 0, 1.385, .02, 'mat_pal_gloss', 'red')
    for i in range(6): p.lathe(.85, .08, .88 + i * .03, [(0, 0), (.04, 0), (.09, .06), (.087, .06), (.036, .006), (0, .006)], 'mat_pal_gloss', 'white' if i % 2 else 'red', 18)
    p.lathe(.68, -.18, .88, [(0, 0), (.04, 0), (.05, .12), (.045, .12), (.035, .01), (0, .01)], 'mat_pal_plastic', 'red', 14); [p.bar((.68 + .02 * cos(i), -.18 + .02 * sin(i), .89), (.68 + .045 * cos(i), -.18 + .045 * sin(i), 1.12), .003, 'mat_wood_light', seg=5) for i in range(7)]; p.lathe(1.05, -.2, .88, [(0, 0), (.03, 0), (.032, .14), (.012, .18), (.012, .21), (0, .21)], 'mat_pal_gloss', 'brown', 14)
    [p.box(-.9 + i * .6, -.352, .22, .52, .012, .40, 'mat_pal_metal', 'steel', r=.006) for i in range(4)]
@prop('station_pizza')
def _(p):
    p.box(0, 0, .0, 2.2, .74, .16, 'mat_pal_matte', 'black', r=.01); p.box(-.35, 0, .16, 1.5, .76, 1.18, 'mat_steel', r=.02)
    for z in (.30, .72):
        p.box(-.35, -.375, z, 1.2, .03, .30, 'mat_pal_metal', 'gunmetal', r=.012); p.box(-.35, -.392, z + .08, .8, .008, .13, 'mat_pal_gloss', 'black', r=.004); p.bar((-.85, -.43, z + .26), (.15, -.43, z + .26), .013, 'mat_pal_metal', 'steel'); [p.bar((x, -.43, z + .26), (x, -.38, z + .26), .009, 'mat_pal_metal', 'steel') for x in (-.8, .1)]
        with p.part('emi_oven'): p.box(-.35, -.397, z + .10, .74, .003, .06, 'emi_warm', r=0)
    [p.cyl(.32, -.385, z, .026, .03, 'mat_pal_plastic', 'black', seg=14, axis='y') for z in (.36, .5, .78, .92)]; p.box(.75, 0, .16, .70, .72, .72, 'mat_wood_mid', r=.012); p.box(.75, 0, .88, .74, .76, .04, 'mat_marble', r=.012)
    with p.at(.75, -.05, .92): pizza(p, .21)
    for i in range(7): p.box(-.55 + p.rnd.uniform(-.01, .01), .05, 1.34 + i * .042, .40, .40, .04, 'mat_carton', r=.003)
    p.quad(-.55, -.153, 1.36 + .1, .0001, .0001, 'pack_pizza') if 0 else None; p.quad(-.55, .05, 1.6352, .36, .36, 'pack_pizza', 'mat_prints', 'z'); [p.box(.1 + i * .02, .1, 1.34, .012, .3, .3, 'mat_pal_metal', 'steel', r=.002) for i in range(5)]
def pizza(p, r, cut=True):
    p.lathe(0, 0, 0, [(0, 0), (r * .95, 0), (r, .012), (r * .97, .03), (r * .90, .03), (r * .86, .016), (0, .016)], 'mat_pal_matte', 'bread', 32); p.lathe(0, 0, .0165, [(r * .87, 0), (0, .002)], 'mat_pal_gloss', 'cheese', 28)
    for i in range(11): a = i * 2.4; q = r * .72 * math.sqrt((i + .4) / 11); p.cyl(q * cos(a), q * sin(a), .018, r * .11, .005, 'mat_pal_gloss', 'tomato', seg=12, bev=.001)
@prop('pizza_pie')
def _(p): p.cyl(0, 0, 0, .23, .006, 'mat_pal_metal', 'steel', seg=32, bev=.002); p.M = p.M @ Matrix.Translation((0, 0, .006)); pizza(p, .20); p.M = Matrix()
@prop('pizza_box')
def _(p): p.box(0, 0, 0, .36, .36, .042, 'mat_carton', r=.003); p.quad(0, 0, .0426, .33, .33, 'pack_pizza', 'mat_prints', 'z')
@prop('station_cone')
def _(p):
    p.box(0, 0, .0, 2.2, .70, .12, 'mat_pal_matte', 'black', r=.01); p.box(0, 0, .12, 2.2, .72, .76, 'mat_pal_plastic', 'pink', r=.02); p.box(0, 0, .88, 2.24, .76, .04, 'mat_marble', r=.012); [p.box(-1.1 + .11 + i * .22, -.366, .14, .10, .01, .72, 'mat_pal_plastic', 'white', r=.004) for i in range(10)]
    for x, c in ((-.62, 'white'), (.0, 'white')):
        p.box(x, .06, .92, .46, .52, .66, 'mat_pal_gloss', c, r=.05, seg=3); p.box(x, -.205, 1.24, .38, .03, .28, 'mat_pal_metal', 'steel', r=.012); p.box(x, -.22, .94, .40, .16, .03, 'mat_pal_metal', 'steel', r=.008)
        for d, q in ((-.11, 'pink'), (0, 'ivory'), (.11, 'brown')): p.cyl(x + d, -.24, 1.24, .022, .08, 'mat_pal_metal', 'steel', seg=12); p.bar((x + d, -.24, 1.32), (x + d, -.29, 1.42), .008, 'mat_pal_plastic', 'black'); p.ball(x + d, -.292, 1.425, .017, 'mat_pal_gloss', q, seg=10, rings=6)
        with p.part('emi_panel'): p.box(x, -.2015, 1.53, .30, .006, .03, 'emi_pink', r=.002)
    for i in range(8): p.lathe(.55 + (i % 4) * .12, .12 - (i // 4) * .16, .92, [(0, 0), (.035, 0), (.04, .10), (.037, .10), (.03, .01), (0, .01)], 'mat_plastic_clear', seg=12); p.lathe(.55 + (i % 4) * .12, .12 - (i // 4) * .16, .925, [(0, 0), (.03, 0), (.034, .06), (0, .065)], 'mat_pal_matte', ['pink', 'brown', 'yellow', 'sky', 'red', 'lime', 'purple', 'orange'][i], 10)
    for j in range(2):
        for i in range(6): p.lathe(.62 + j * .1, -.24, .92 + i * .028, [(.008, 0), (.032, .10), (.029, .10), (.0, .012)], 'mat_pal_matte', 'sand', 12)
    with p.at(.95, .12, .92): cone_ice(p, .5)
def cone_ice(p, s=1.0):
    with p.at(sc=s): p.lathe(0, 0, 0, [(0, 0), (.20, 0), (.21, .02), (.05, .05), (.04, .12), (0, .12)], 'mat_pal_gloss', 'white', 24); p.lathe(0, 0, .10, [(0, 0), (.05, 0), (.22, .55), (.24, .56), (.24, .62), (0, .62)], 'mat_pal_matte', 'sand', 24); [p.tube([(.052 * cos(a) * 1.02 + 0, .052 * sin(a) * 1.02, .11), (.222 * cos(a + d) * 1.02, .222 * sin(a + d) * 1.02, .65)], .006, 'mat_pal_matte', 'bread', 5) for a in [k * pi / 5 for k in range(10)] for d in (.7, -.7)]
    with p.at(sc=s): pts = [(.21 * (1 - t / 34) * cos(t * .62), .21 * (1 - t / 34) * sin(t * .62), .72 + t * .0145) for t in range(34)]; p.tube(pts, [.085 * (1 - .75 * t / 34) for t in range(34)], 'mat_pal_plastic', 'ivory', 10); p.ball(0, 0, .74, .17, 'mat_pal_plastic', 'ivory', seg=16, rings=8); p.ball(0, 0, 1.24, .045, 'mat_pal_gloss', 'red', seg=14)
@prop('statue_cone')
def _(p): cone_ice(p, .66)
@prop('statue_pizza')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.2, 0), (.21, .02), (.05, .05), (.03, .16), (0, .16)], 'mat_pal_gloss', 'white', 24)
    tri = [(0, .06), (-.36, .74), (.36, .74)]; p.prism(0, 0, .06, tri, .10, 'mat_pal_gloss', 'cheese', r=.03, seg=3); p.tube(cr([(-.38, 0, .80), (0, 0, .84), (.38, 0, .80)], 6), .075, 'mat_pal_plastic', 'bread', 12)
    for x, z in ((-.14, .62), (.12, .58), (-.02, .40), (.04, .74), (.0, .24)): p.cyl(x, -.045, z, .062, .02, 'mat_pal_gloss', 'tomato', seg=20, axis='y', bev=.006)
@prop('statue_noodle')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.17, 0), (.19, .03), (.20, .06), (.40, .30), (.43, .40), (.44, .42), (.42, .43), (.39, .36), (0, .34)], 'mat_pal_gloss', 'red', 36); p.torus(0, 0, .36, .425, .02, 'mat_pal_gloss', 'yellow', 36, 6)
    for i in range(16): R = p.rnd; a = i * .8; p.tube(cr([(.3 * cos(a), .3 * sin(a), .36), (.22 * cos(a + .6), .22 * sin(a + .6), .47 + .03 * (i % 3)), (.1 * cos(a + 1.5), .1 * sin(a + 1.5), .50 + .03 * (i % 2)), (.26 * cos(a + 2.4), .26 * sin(a + 2.4), .42), (.32 * cos(a + 2.8), .32 * sin(a + 2.8), .35)], 3), .026, 'mat_pal_plastic', 'cheese', 7)
    p.ball(-.12, -.18, .47, .09, 'mat_pal_gloss', 'white', sc=(1, 1, .7), seg=16); p.ball(-.12, -.21, .52, .05, 'mat_pal_gloss', 'orange', sc=(1, 1, .6), seg=14); [p.tube(cr([(.12 + i * .05, -.16, .46), (.15 + i * .05, -.22, .50), (.18 + i * .05, -.16, .52)], 3), .018, 'mat_pal_plastic', 'lettuce', 6) for i in range(3)]
    [p.bar((.02, .04 + s * .05, .42), (.42, .16 + s * .06, .92), .016, 'mat_pal_gloss', 'brown') for s in (-1, 1)]
@prop('fridge_kitchen')
def _(p):
    """walk-in upright steel fridge, open inside (a person fits: .86 x .72 x 1.95); part door hinged on the viewer's left, modelled closed"""
    W, D, H = 1.0, .94, 2.14; S = 'mat_steel'; [p.box(s * (W / 2 - .035), 0, .08, .07, D, H - .08, S, r=.012) for s in (-1, 1)]; p.box(0, D / 2 - .035, .08, W, .07, H - .08, S, r=.012); p.box(0, 0, H - .16, W, D, .16, S, r=.014); p.box(0, 0, .02, W, D, .08, 'mat_pal_plastic', 'black', r=.01); p.box(0, .0, .10, W - .13, D - .12, .012, 'mat_pal_metal', 'gunmetal', r=0)
    for z in (1.62, 1.80): [p.bar((-.42, y, z), (.42, y, z), .005, 'mat_pal_metal', 'steel', seg=5) for y in (.10, .16, .22, .28, .34)]
    [p.lathe(-.3 + i * .16, .24, 1.625, [(0, 0), (.04, 0), (.05, .1), (.05, .12), (0, .12)], 'mat_pal_plastic', c, 14) for i, c in enumerate(('red', 'mustard', 'white', 'lettuce'))]; p.box(.18, .2, 1.805, .3, .24, .12, 'mat_carton', r=.004)
    with p.part('emi_lamp'): p.box(0, -.3, H - .172, .5, .05, .014, 'emi_white', r=.003)
    with p.part('door', (-W / 2 + .02, -D / 2, 0)):
        p.box(0, -D / 2 - .03, .10, W - .01, .06, H - .28, S, r=.012); p.bar((W / 2 - .09, -D / 2 - .10, .85), (W / 2 - .09, -D / 2 - .10, 1.45), .014, 'mat_pal_metal', 'steel'); [p.bar((W / 2 - .09, -D / 2 - .10, z), (W / 2 - .09, -D / 2 - .05, z), .011, 'mat_pal_metal', 'steel') for z in (.88, 1.42)]; p.quad(-.12, -D / 2 - .0612, 1.45, .22, .30, 'calendar'); p.quad(.12, -D / 2 - .0614, 1.30, .14, .18, 'note_2', 'mat_paper'); p.ball(.12, -D / 2 - .064, 1.385, .014, 'mat_pal_gloss', 'red', seg=8, rings=5)
    p.col(-W / 2 + .035, 0, 0, .07, D, H); p.col(W / 2 - .035, 0, 0, .07, D, H); p.col(0, D / 2 - .035, 0, W, .07, H); p.col(0, 0, H - .16, W, D, .16); p.extra['hide'] = 'stand inside, front open when the door part is hidden or rotated'
@prop('prep_table')
def _(p):
    p.box(0, 0, .86, 1.6, .70, .04, 'mat_steel', r=.01); p.legs4(1.48, .58, .86, .022, 'mat_pal_metal', 'steel'); p.box(0, 0, .24, 1.5, .6, .025, 'mat_steel', r=.006); p.box(-.45, 0, .90, .42, .30, .025, 'mat_wood_light', r=.008); [p.ball(-.5 + i * .1, .02, .95, .035, 'mat_pal_gloss', 'tomato', sc=(1, 1, .85), seg=12, rings=7) for i in range(2)]; p.ball(-.36, -.04, .965, .055, 'mat_pal_matte', 'lettuce', seg=12, rings=7)
    for i in range(3): p.lathe(.15 + i * .02, .1, .27 + i * .06, [(0, 0), (.16, 0), (.2, .12), (.195, .12), (.15, .01), (0, .01)], 'mat_pal_metal', 'steel', 20)
    p.box(.5, .08, .90, .36, .26, .14, 'mat_carton', r=.004); p.box(-.5, 0, .265, .5, .4, .28, 'mat_carton', r=.005); [p.lathe(.12 + i * .08, .22, .90, [(0, 0), (.026, 0), (.028, .14), (.012, .18), (0, .19)], 'mat_pal_plastic', c, 12) for i, c in enumerate(('red', 'mustard'))]
@prop('register_food')
def _(p): p.box(0, 0, 0, .34, .34, .10, 'mat_pal_plastic', 'charcoal', r=.012); p.box(0, -.172, .02, .30, .006, .06, 'mat_pal_plastic', 'gunmetal', r=.002); p.bar((0, .05, .1), (0, .08, .26), .02, 'mat_pal_plastic', 'charcoal'); p.M = p.M @ Matrix.Translation((0, .03, .33)) @ rot(-22); p.box(0, .012, -.11, .33, .03, .23, 'mat_pal_plastic', 'charcoal', r=.012); screen(p, 1, 0, -.004, .005, .29, .19, 'register'); p.M = Matrix(); p.box(.24, .06, 0, .10, .16, .11, 'mat_pal_plastic', 'gunmetal', r=.012); p.box(.24, .0, .10, .06, .003, .08, 'mat_pal_matte', 'white', r=0)
@prop('napkin_station')
def _(p):
    p.box(0, 0, 0, .9, .5, .92, 'mat_wood_light', r=.015); p.box(0, 0, .92, .94, .54, .03, 'mat_pal_gloss', 'cream', r=.01); [p.box(s * .22, -.252, .55, .28, .01, .14, 'mat_pal_plastic', 'black', r=.004) for s in (-1, 1)]; p.quad(-.22, -.2585, .74, .2, .07, 'push_bar') if 0 else None; [p.box(-.25 + i * .18, .05, .95, .13, .16, .14, 'mat_pal_metal', 'steel', r=.01) for i in range(2)]; [p.lathe(.16 + i * .1, .05, .95, [(0, 0), (.035, 0), (.035, .15), (.01, .18), (.01, .2), (0, .2)], 'mat_pal_plastic', c, 14) for i, c in enumerate(('red', 'mustard', 'white'))]
@prop('hall_of_shame', wall=True)
def _(p):
    """framed polaroids of people who did not finish the burger"""
    p.box(0, 0, 0, 1.3, .03, .9, 'mat_wood_dark', r=.01); p.box(0, -.016, .03, 1.24, .004, .84, 'mat_pal_matte', 'red', r=0); p.box(0, -.02, .74, .8, .006, .10, 'mat_pal_plastic', 'yellow', r=.004); R = p.rnd
    for i in range(12):
        x, z = -.5 + (i % 6) * .2, .52 - (i // 6) * .27
        if i == 11: continue
        with p.at(x, -.022, z, ry=R.uniform(-7, 7)): p.box(0, 0, -.10, .15, .003, .19, 'mat_pal_matte', 'white', r=0); p.box(0, -.0022, -.06, .13, .001, .13, 'mat_pal_matte', ['sky', 'mint', 'sand', 'lilac'][i % 4], r=0); c = ['skin', 'brown', 'peach', 'tan'][i % 4]; p.cyl(0, -.003, .015, .028, .001, 'mat_pal_matte', c, seg=14, axis='y', bev=0); p.cyl(0, -.0026, .033, .031, .001, 'mat_pal_matte', ['brown', 'black', 'gold', 'rust'][(i * 3) % 4], seg=14, axis='y', bev=0); p.box(0, -.003, -.055, .08, .001, .045, 'mat_pal_matte', ['red', 'navy', 'green', 'mustard'][(i + 1) % 4], r=0)
