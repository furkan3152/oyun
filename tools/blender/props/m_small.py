"""Pocket-sized things, papers, posters, story items."""
from lib import *
from m_tech import screen, phone, vhs
from m_toys import peeky
STEEL = 'mat_pal_metal'
def sheet(p, reg, w, mat='mat_paper', curl=.004, z=0.0008, crop=None):
    """thin paper lying flat, face up, readable from the front"""
    h = w / PRN[reg][4]; p.grid(lambda u, v: ((u - .5) * w, (v - .5) * h, z + curl * ((2 * u - 1) ** 2 * (2 * v - 1) ** 2) + curl * .5 * (2 * v - 1) ** 4), 6, 6, mat, region=reg)
for i in range(1, 11): prop(f'note_{i}')(lambda p, i=i: sheet(p, f'note_{i}', .21))
prop('newspaper')(lambda p: (p.box(0, 0, 0, .29, .375, .008, 'mat_pal_matte', 'cream', r=.002), sheet(p, 'newspaper', .29, z=.0086, curl=.002)))
prop('photo_mom')(lambda p: sheet(p, 'photo_mom', .11, 'mat_prints_gloss', .003))
prop('photo_strip')(lambda p: sheet(p, 'photo_strip', .05, 'mat_prints_gloss', .003))
prop('postit')(lambda p: sheet(p, 'postit', .076, curl=.006))
prop('tag_foot')(lambda p: (sheet(p, 'tag_foot', .05, curl=.002), p.tube(cr([(0, .042, .002), (.01, .07, .004), (-.008, .10, .002)], 4), .0008, 'mat_pal_matte', 'sand', 4)))
prop('tag_hold')(lambda p: sheet(p, 'tag_hold', .06, curl=.003)); prop('calendar_page')(lambda p: sheet(p, 'calendar', .26)); prop('form_police')(lambda p: sheet(p, 'police_form', .21)); prop('form_medical')(lambda p: sheet(p, 'medchart', .21))
def card(p, reg, w, h, stand=False):
    p.box(0, 0, 0, w, .0012, h, 'mat_pal_matte', 'white', r=0)
@prop('card_linda')
def _(p):
    """birthday card, standing half open, cover to the front"""
    w = .13; h = w / PRN['card_linda'][4]
    with p.at(-w / 2, 0, 0, rz=0): p.quad(w / 2, -.0008, h / 2, w, h, 'card_linda'); p.box(w / 2, 0, 0, w, .001, h, 'mat_pal_matte', 'cream', r=0)
    with p.at(-w / 2, .0, 0, rz=38): p.box(w / 2, .0012, 0, w, .001, h, 'mat_pal_matte', 'white', r=0)
for n in (7, 8):
    @prop(f'name_tag_{n}')
    def _(p, n=n):
        """badge with a ribbon loop, standing/hanging, print to the front"""
        w = .10; h = w / PRN[f'name_tag_{n}'][4]; p.box(0, 0, 0, w, .004, h, 'mat_pal_plastic', 'white', r=.002); p.quad(0, -.0023, h / 2, w - .004, h - .004, f'name_tag_{n}', 'mat_prints_gloss'); p.box(0, 0, h - .004, .02, .006, .012, STEEL, 'steel', r=.002)
        p.tube(cr([(0, 0, h + .008), (-.05, 0, h + .10), (-.06, .02, h + .19), (0, .05, h + .24), (.06, .02, h + .19), (.05, 0, h + .10), (0, 0, h + .008)], 4), .004, 'mat_pal_matte', 'red', 5, sx=.35)
@prop('booth_sign')
def _(p):
    """little framed rule card that hangs inside the photo booth"""
    p.box(0, 0, 0, .26, .014, .17, 'mat_pal_plastic', 'black', r=.004); p.quad(0, -.0075, .085, .25, .158, 'booth_panel', 'mat_prints_gloss', crop=(0, .62, 1, .38)); p.tube([(-.10, 0, .165), (0, .004, .225), (.10, 0, .165)], .0018, STEEL, 'steel', 5)
@prop('danny_camera')
def _(p): REG['camcorder'][0](p)
for c, col in (('a', 'red'), ('b', 'sky'), ('c', 'yellow')):
    @prop(f'keycard_{c}')
    def _(p, c=c, col=col): p.box(0, 0, 0, .086, .054, .0018, 'mat_pal_gloss', 'white', r=.0006, seg=1); p.quad(0, 0, .0021, .082, .0547, f'keycard_{c}', 'mat_prints_gloss', 'z'); p.tube(cr([(-.034, .02, .002), (-.05, .06, .002), (-.02, .10, .003), (.03, .09, .002), (.01, .05, .003), (-.03, .022, .003)], 5), .0022, 'mat_pal_matte', col, 5)
def batt(p, x, y, z, ax='z'):
    p.cyl(x, y, z, .0072, .046, 'mat_pal_plastic', 'black', seg=14, axis=ax, bev=.001)
@prop('battery')
def _(p):
    for i, x in enumerate((-.0085, .0085)): p.cyl(x, 0, 0, .0078, .034, 'mat_pal_gloss', 'black', seg=16, bev=.0008); p.cyl(x, 0, .034, .0078, .014, STEEL, 'copper', seg=16, bev=.001); p.cyl(x, 0, .048, .003, .002, STEEL, 'steel', seg=8, bev=0)
    p.box(0, -.0079, .010, .033, .0008, .016, 'mat_pal_plastic', 'yellow', r=0)
@prop('battery_pack')
def _(p):
    p.box(0, 0, 0, .10, .002, .13, 'mat_pal_matte', 'yellow', r=.001); p.quad(0, -.0012, .095, .034, .068, 'battery') if 0 else None; [p.cyl(-.027 + i * .018, -.010, .015, .0078, .05, 'mat_pal_gloss', 'black', seg=12, bev=.001) for i in range(4)]; [p.cyl(-.027 + i * .018, -.010, .052, .0080, .013, STEEL, 'copper', seg=12, bev=.001) for i in range(4)]; p.box(0, -.0013, .09, .08, .001, .03, 'mat_pal_matte', 'red', r=0)
def coffee(p, lid=True):
    p.lathe(0, 0, 0, [(0, .004), (.028, .004), (.029, 0), (.040, .105), (.0405, .108), (0, .108)], 'mat_pal_matte', 'white', 24); p.lathe(0, 0, .030, [(.0325, 0), (.0375, .048)], 'mat_pal_matte', 'teal', 24)
    for a in (-90, 90): p.grid(lambda u, v, a=a: ((.0345 + .0036 * v) * cos(rad(a - 30 + 60 * u)), (.0345 + .0036 * v) * sin(rad(a - 30 + 60 * u)), .036 + .036 * v), 6, 1, 'mat_paper', region='coffee_logo')
    if lid: p.lathe(0, 0, .105, [(.042, 0), (.043, .005), (.038, .009), (.037, .016), (.034, .018), (.032, .014), (0, .013)], 'mat_pal_plastic', 'charcoal', 24)
prop('coffee_cup')(lambda p: coffee(p))
@prop('coffee_cup_spilled', ao_dist=.05)
def _(p):
    with p.at(0, 0, .042, ry=94, rz=25): coffee(p, False)
    p.lathe(.20, .06, .0004, [(.13, 0), (.09, .002), (0, .0025)], 'mat_liquid', seg=24, fn=lambda a, i: 1 + .22 * sin(2 * a + 1) + .1 * sin(5 * a))
@prop('mug')
def _(p): p.lathe(0, 0, 0, [(0, 0), (.036, 0), (.040, .006), (.040, .092), (.036, .092), (.035, .01), (0, .01)], 'mat_pal_gloss', 'yellow', 22); p.torus(.05, 0, .048, .024, .006, 'mat_pal_gloss', 'yellow', 16, 7, axis='y'); p.lathe(0, 0, .078, [(.035, 0), (0, .001)], 'mat_pal_gloss', 'brown', 14); [p.ball(-.012 + .007 * cos(k * 1.26), -.0402, .05 + .007 * sin(k * 1.26), .005, 'mat_pal_matte', 'white', sc=(1, .2, 1), seg=6, rings=4) for k in range(5)]
@prop('phone', recenter=False)
def _(p):
    """Danny's phone for the hand: upright, screen to the front (Unity +Z), top = +Y, pivot = where the fingers hold it (5 cm above the lower edge)"""
    with p.at(0, .0045, .03, rx=90): phone(p, col='red')
@prop('flashlight', recenter=False)
def _(p): 
    with p.at(0, -.0705, -.024): _torch(p)
def _torch(p):
    """hand torch; pivot = grip on the beam axis, beam along Unity +Z, glass .138 ahead of the pivot. part emi_lens"""
    p.cyl(0, .10, .024, .0165, .125, 'mat_pal_plastic', 'black', seg=20, axis='y', bev=.002); [p.torus(0, .09 - i * .014, .024, .0168, .0012, 'mat_pal_plastic', 'charcoal', 20, 5, axis='y') for i in range(7)]; p.cyl(0, -.025, .024, .024, .045, 'mat_pal_gloss', 'red', seg=24, axis='y', bev=.004); p.cyl(0, .115, .024, .0175, .018, 'mat_pal_gloss', 'red', seg=20, axis='y', bev=.003); p.box(0, .0, .040, .012, .026, .005, 'mat_pal_plastic', 'yellow', r=.002)
    p.lathe(0, -.0695, .024, [(.0225, 0), (.0225, .002), (.0195, .002), (.0195, -.004)], STEEL, 'steel', 24, axis='y')
    with p.part('emi_lens'): p.lathe(0, -.0675, .024, [(.0195, 0), (.010, .002), (0, .0025)], 'emi_white', seg=20, axis='y')
    p.tube(cr([(0, .118, .024), (.02, .15, .012), (.0, .19, .006), (-.02, .16, .008), (0, .12, .020)], 5), .0016, 'mat_pal_matte', 'grey', 5)
@prop('backpack')
def _(p):
    p.box(0, 0, 0, .33, .17, .44, 'mat_fabric_teal', r=.07, seg=4); p.box(0, -.10, .04, .26, .08, .22, 'mat_fabric_navy', r=.035, seg=3); p.box(0, -.144, .205, .22, .006, .012, STEEL, 'steel', r=.002); p.tube(cr([(-.15, -.03, .22), (-.13, -.05, .36), (0, -.06, .42), (.13, -.05, .36), (.15, -.03, .22)], 5), .0055, STEEL, 'steel', 5); p.tube(cr([(-.05, .03, .43), (-.045, .03, .48), (.045, .03, .48), (.05, .03, .43)], 4), .009, 'mat_fabric_navy', seg=7)
    for s in (-1, 1): p.tube(cr([(s * .08, .07, .41), (s * .11, .125, .36), (s * .12, .13, .18), (s * .13, .07, .05)], 5), .024, 'mat_fabric_navy', seg=8, sx=.4)
    p.quad(-.06, -.1412, .12, .09, .068, 'danny_sticker')
    with p.at(.12, -.13, .10): peeky(p, .075, 0)
@prop('scooter_ghost')
def _(p): REG['scooter'][0](p)
@prop('auto_follow_rig')
def _(p):
    """gimbal mount in torn shrink-wrap: arm, clamp, big friendly lens"""
    p.lathe(0, 0, 0, [(0, 0), (.055, 0), (.058, .01), (.05, .03), (.022, .04), (.02, .10), (0, .10)], 'mat_pal_plastic', 'black', 26); p.tube(cr([(0, 0, .09), (0, .03, .13), (0, .035, .19), (0, .0, .22)], 5), .012, 'mat_pal_plastic', 'black', 10); p.cyl(0, .0, .20, .022, .04, 'mat_pal_gloss', 'grey', seg=18, axis='y'); p.box(0, -.045, .15, .09, .014, .13, 'mat_pal_plastic', 'charcoal', r=.006); [p.box(s * .042, -.055, .15, .010, .022, .13, 'mat_pal_plastic', 'black', r=.004) for s in (-1, 1)]
    p.cyl(0, -.052, .30, .018, .012, 'mat_pal_gloss', 'black', seg=16, axis='y') if 0 else None
    with p.part('emi_led'): p.ball(0, -.054, .285, .004, 'emi_red', seg=8, rings=5)
    p.lathe(0, 0, .002, [(.075, 0), (.078, .06), (.070, .18), (.055, .24)], 'mat_plastic_clear', seg=18, fn=lambda a, i: 1 + .06 * sin(5 * a + i * 2))
@prop('power_bank')
def _(p):
    p.box(0, 0, 0, .07, .145, .017, 'mat_pal_plastic', 'black', r=.007, seg=3)
    with p.part('emi_led'): [p.box(-.018 + i * .008, -.055, .0170, .004, .004, .0008, 'emi_blue', r=0, seg=1) for i in range(4)]
@prop('clipboard')
def _(p): p.box(0, 0, 0, .23, .32, .004, 'mat_wood_mid', r=.001); p.quad(0, -.01, .0052, .205, .256, 'police_form', 'mat_paper', 'z'); p.box(0, .145, .004, .10, .03, .012, STEEL, 'steel', r=.004)
for i in (1, 2, 3): prop(f'magazine_{i}')(lambda p, i=i: (p.box(0, 0, 0, .205, .27, .004, 'mat_pal_gloss', 'white', r=.001), sheet(p, f'mag_{i}', .206, 'mat_prints_gloss', .001, .0046)))
@prop('magazines_fan')
def _(p):
    for i, a in ((1, -22), (2, 0), (3, 24)):
        with p.at((i - 2) * .12, 0, (i - 1) * .005, rz=-a): p.box(0, 0, 0, .205, .27, .004, 'mat_pal_gloss', 'white', r=.001); sheet(p, f'mag_{i}', .206, 'mat_prints_gloss', .001, .0046)
@prop('papers_scatter')
def _(p):
    R = p.rnd
    for i in range(9):
        with p.at(R.uniform(-.45, .45), R.uniform(-.35, .35), .0012 * i, rz=R.uniform(0, 360)): sheet(p, ['police_form', 'note_3', 'tray_paper', 'medchart', 'calendar', 'police_form', 'note_7', 'newspaper', 'medchart'][i] if i not in (1, 6) else 'police_form', .20, curl=.006)
@prop('flyers_scatter')
def _(p):
    R = p.rnd
    for i in range(12):
        with p.at(R.uniform(-.6, .6), R.uniform(-.45, .45), .0012 * i, rz=R.uniform(0, 360)): sheet(p, ['sale_all', 'sale_70', 'sale_last', 'sale_close'][i % 4], .20, curl=.006)
@prop('books_row')
def _(p): p.quad(0, -.0905, .125, .8, .2, 'books', crop=(0, 0, 1, 1)); p.box(0, 0, .025, .8, .18, .2, 'mat_pal_matte', 'cream', r=.002)
@prop('books_stack')
def _(p): [p.box(p.rnd.uniform(-.01, .01), p.rnd.uniform(-.01, .01), z, .19, .26 - .01 * i, .028, 'mat_pal_plastic', c, r=.003) for i, (z, c) in enumerate(((0, 'navy'), (.029, 'red'), (.058, 'mustard'), (.087, 'teal')))]
@prop('daffodil_pin')
def _(p): [p.ball(.011 * cos(k * pi / 3), .011 * sin(k * pi / 3), .003, .008, 'mat_pal_gloss', 'yellow', sc=(1, 1, .3), seg=8, rings=5) for k in range(6)]; p.lathe(0, 0, .003, [(.004, 0), (.007, .008), (.006, .008), (0, .003)], 'mat_pal_gloss', 'orange', 12)
@prop('keys_ring')
def _(p): p.torus(0, 0, .003, .018, .0016, STEEL, 'steel', 20, 5); [(p.box(.03 * cos(a), .03 * sin(a), 0, .018, .018, .002, STEEL, c, r=.004), p.bar((.036 * cos(a), .036 * sin(a), .001), (.066 * cos(a), .066 * sin(a), .001), .002, STEEL, c, 5)) for a, c in ((.2, 'brass'), (1.4, 'steel'), (2.5, 'brass'))]
@prop('party_hat')
def _(p): p.lathe(0, 0, 0, [(.06, 0), (0, .17)], 'mat_pal_gloss', 'magenta', 18); p.ball(0, 0, .172, .015, 'mat_plush_white', seg=10); p.torus(0, 0, .002, .06, .004, 'mat_pal_gloss', 'yellow', 18, 5)
@prop('shoe_single')
def _(p): p.box(0, 0, 0, .075, .19, .022, 'mat_pal_plastic', 'white', r=.008); p.ball(0, .035, .035, .05, 'mat_pal_gloss', 'red', sc=(.75, 1.1, .8), seg=12); p.ball(0, -.05, .030, .042, 'mat_pal_gloss', 'red', sc=(.85, 1.1, .6), seg=12)
@prop('sticker_danny')
def _(p): sheet(p, 'danny_sticker', .08, curl=0, z=.0006)
@prop('cork_photo_wall', wall=True)
def _(p):
    R = random.Random(4); p.quad(0, 0, .45, .001, .001, 'photo_mom') if 0 else None
    for i in range(7):
        x, z = -.45 + (i % 4) * .30 + R.uniform(-.03, .03), .55 - (i // 4) * .38 + R.uniform(-.03, .03)
        with p.at(x, -.001 * i, z, ry=R.uniform(-6, 6)): p.box(0, .002, -.13, .22, .002, .26, 'mat_pal_matte', 'white', r=0); p.quad(0, .0004, .015, .19, .19, ['photo_mom', 'zoomies', 'photo_mom', 'corkboard', 'checker', 'photo_mom', 'photo_mom'][i] if 0 else 'photo_mom', 'mat_prints_gloss', crop=(0, .2, 1, .8)); p.box(0, -.001, .115, .05, .001, .02, 'mat_pal_plastic', 'cream', r=0)
import glob
LAND = {'contestants', 'safety'}
for f in sorted(glob.glob(os.path.join(TEX, 'T_poster_*.jpg'))):
    n = os.path.basename(f)[9:-4]
    def _(p, n=n):
        """one sheet with two curling corners; 0.61 x 0.915 m (landscape 0.90 x 0.60), back plane on the wall"""
        w, h = (.90, .60) if n in LAND else (.61, .915); p.poster(w, h, f'mat_poster_{n}')
    prop('poster_' + n, wall=True)(_)
@prop('poster_frame', wall=True)
def _(p):
    """empty lit frame for a .61 x .915 poster"""
    for s in (-1, 1): p.box(s * .335, 0, 0, .05, .05, 1.0, STEEL, 'steel', r=.008); p.box(0, 0, .0 if s < 0 else .955, .62, .05, .045, STEEL, 'steel', r=.008)
    p.box(0, .015, .04, .62, .015, .92, 'mat_pal_matte', 'black', r=0)
