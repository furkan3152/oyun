"""Homes and institutions: bedroom, kitchen, hospital, police station."""
from lib import *
from m_tech import laptop
from m_service import *
STEEL = 'mat_pal_metal'
def pillow(p, x, y, z, m='mat_fabric_white', rz=0):
    with p.at(x, y, z, rz=rz): p.ball(0, 0, .06, .30, m, sc=(1.0, .62, .24), seg=20, rings=10)
def duvet(p, w, l, z, m, y0):
    p.grid(lambda u, v: ((u - .5) * (w + .10) , y0 - l * (v - .5), z + .10 + .018 * sin(u * 9 + 3 * v) * sin(v * 11) - .34 * max(0, abs(2 * u - 1) - .86) / .14 - .20 * max(0, v - .94) / .06), 22, 16, m, metres=(w, l), flip=True); p.box(0, y0, z - .02, w - .04, l - .04, .10, m, r=.04)
@prop('bed_single')
def _(p):
    p.box(0, 0, .14, 1.0, 2.02, .16, 'mat_wood_mid', r=.02); p.box(0, .99, 0, 1.06, .06, .95, 'mat_wood_mid', r=.02, seg=3); [p.box(sx * .46, sy * .92, 0, .07, .07, .16, 'mat_wood_mid', r=.01) for sx in (-1, 1) for sy in (-1, 1)]; p.box(0, -.01, .28, .96, 1.94, .20, 'mat_fabric_white', r=.06, seg=3); pillow(p, 0, .72, .46); duvet(p, .98, 1.35, .47, 'mat_fabric_navy', -.28); p.col(0, 0, 0, 1.06, 2.05, .55)
@prop('desk_home')
def _(p): p.box(0, 0, .72, 1.5, .70, .035, 'mat_wood_light', r=.012); [p.box(s * .70, 0, 0, .035, .64, .72, 'mat_wood_painted', r=.006) for s in (-1, 1)]; p.box(.46, .0, .50, .44, .60, .20, 'mat_wood_painted', r=.006); [p.box(.46, -.31, .51 + i * .095, .42, .014, .088, 'mat_wood_painted', r=.004) for i in range(2)]; p.box(0, .31, .40, 1.36, .015, .32, 'mat_wood_painted', r=.003); p.col(0, 0, 0, 1.5, .7, .76)
@prop('gaming_chair')
def _(p):
    for a in range(5): t = a * 72 + 18; c, s = cos(rad(t)), sin(rad(t)); p.bar((.03 * c, .03 * s, .10), (.30 * c, .30 * s, .08), .022, 'mat_pal_plastic', 'black'); p.cyl(.30 * c, .30 * s, 0, .032, .06, 'mat_pal_plastic', 'red', seg=12)
    p.cyl(0, 0, .09, .03, .32, STEEL, 'steel'); p.box(0, 0, .41, .52, .50, .10, 'mat_leather_black', r=.045, seg=3); [p.box(s * .24, 0, .44, .08, .46, .10, 'mat_leather_red', r=.036, seg=3) for s in (-1, 1)]
    with p.at(0, .25, .50, rx=-12): p.box(0, 0, 0, .44, .09, .78, 'mat_leather_black', r=.04, seg=3); [p.box(s * .21, -.02, .10, .08, .11, .52, 'mat_leather_red', r=.035, seg=3) for s in (-1, 1)]; p.box(0, -.055, .56, .26, .07, .14, 'mat_leather_red', r=.03, seg=3)
    for s in (-1, 1): p.bar((s * .29, .05, .46), (s * .29, .05, .64), .016, 'mat_pal_plastic', 'black'); p.box(s * .29, 0, .64, .07, .27, .03, 'mat_pal_plastic', 'black', r=.013)
@prop('nightstand')
def _(p): p.box(0, 0, .06, .45, .38, .46, 'mat_wood_mid', r=.012); p.legs4(.38, .31, .08, .018, 'mat_wood_dark'); [p.box(0, -.194, .09 + i * .215, .40, .014, .20, 'mat_wood_mid', r=.005) for i in range(2)]; [p.ball(0, -.21, .19 + i * .215, .014, STEEL, 'brass', seg=10) for i in range(2)]
@prop('lamp_table')
def _(p):
    p.lathe(0, 0, 0, [(0, 0), (.07, 0), (.075, .015), (.045, .04), (.06, .12), (.05, .20), (.018, .24), (.015, .28), (0, .28)], 'mat_pal_gloss', 'teal', 22); p.lathe(0, 0, .24, [(.15, 0), (.10, .20), (.098, .20), (.148, 0)], 'mat_fabric_cream', seg=24)
    with p.part('emi_lamp'): p.ball(0, 0, .33, .035, 'emi_warm', seg=12)
@prop('dresser')
def _(p): p.box(0, 0, .08, 1.0, .46, .82, 'mat_wood_painted', r=.012); p.box(0, 0, .90, 1.04, .50, .03, 'mat_wood_light', r=.01); p.legs4(.9, .38, .1, .02, 'mat_wood_light'); [p.box(s * .245, -.234, .11 + i * .262, .46, .014, .245, 'mat_wood_painted', r=.005) for s in (-1, 1) for i in range(3)]; [p.ball(s * .245, -.25, .235 + i * .262, .015, STEEL, 'brass', seg=10) for s in (-1, 1) for i in range(3)]
@prop('rug_persian')
def _(p): p.box(0, 0, 0, 1.5, 2.25, .008, 'mat_pal_matte', 'burgundy', r=.003); p.quad(0, 0, .0086, 1.46, 1.46 / PRN['rug_persian'][4], 'rug_persian', 'mat_prints', 'z')
@prop('kitchen_counter')
def _(p): p.box(0, .02, 0, 1.8, .54, .10, 'mat_pal_matte', 'black', r=.004); p.box(0, 0, .10, 1.8, .60, .76, 'mat_wood_painted', r=.006); p.box(0, -.01, .86, 1.84, .64, .04, 'mat_wood_mid', r=.012); [p.box(-.675 + i * .45, -.306, .13, .43, .016, .70, 'mat_wood_painted', r=.006) for i in range(4)]; [p.ball(-.52 + i * .45 - .31 * (i % 2), -.322, .74, .013, STEEL, 'brass', seg=10) for i in range(4)]; p.box(.35, 0, .895, .55, .40, .012, STEEL, 'steel', r=.005); p.box(.35, 0, .84, .48, .34, .062, STEEL, 'gunmetal', r=.02); p.tube(cr([(.35, .22, .90), (.35, .22, 1.12), (.35, .12, 1.18), (.35, .04, 1.12)], 5), .012, STEEL, 'steel', 8)
@prop('stove')
def _(p):
    p.box(0, 0, 0, .60, .60, .90, 'mat_pal_gloss', 'white', r=.012); p.box(0, -.302, .16, .52, .016, .46, 'mat_pal_gloss', 'black', r=.01); p.bar((-.22, -.335, .66), (.22, -.335, .66), .011, STEEL, 'steel'); [p.cyl(-.20 + i * .10, -.30, .80, .022, .025, 'mat_pal_plastic', 'black', seg=14, axis='y') for i in range(5)]; [p.torus(sx * .14, sy * .13, .905, r, .008, STEEL, 'black', 20, 5) for sx in (-1, 1) for sy in (-1, 1) for r in (.05, .08)]; p.box(0, .28, .90, .60, .04, .16, 'mat_pal_gloss', 'white', r=.01)
    p.lathe(-.14, -.13, .915, [(0, 0), (.10, 0), (.105, .01), (.105, .13), (.11, .135), (.10, .135), (.10, .10), (0, .10)], 'mat_pal_gloss', 'red', 24)
@prop('hospital_bed')
def _(p):
    p.box(0, 0, .38, .92, 2.0, .05, STEEL, 'lightgrey', r=.012); [p.bar((sx * .40, sy * .85, .06), (sx * .40, sy * .85, .40), .018, STEEL, 'steel') for sx in (-1, 1) for sy in (-1, 1)]; [p.cyl(sx * .40 - .015, sy * .85, .05, .05, .03, 'mat_pal_plastic', 'black', seg=16, axis='x') for sx in (-1, 1) for sy in (-1, 1)]; [p.box(0, s * 1.0, .30, .92, .04, .62 if s > 0 else .45, 'mat_pal_plastic', 'sky', r=.02, seg=3) for s in (-1, 1)]; p.box(0, -.35, .43, .86, 1.2, .13, 'mat_fabric_white', r=.05, seg=3)
    with p.at(0, .22, .44, rx=26): p.box(0, .36, .0, .86, .76, .13, 'mat_fabric_white', r=.05, seg=3); pillow(p, 0, .52, .13)
    duvet(p, .88, 1.15, .56, 'mat_fabric_teal', -.38); [p.tube([(s * .47, -.1, .45), (s * .47, -.1, .78), (s * .47, .5, .78), (s * .47, .5, .45)], .012, STEEL, 'steel', 7) for s in (-1, 1)]; p.col(0, 0, 0, .98, 2.05, .7)
@prop('iv_stand')
def _(p): [p.bar((0, 0, .08), (.26 * cos(rad(a)), .26 * sin(rad(a)), .04), .012, STEEL, 'steel') for a in range(18, 378, 72)]; p.bar((0, 0, .06), (0, 0, 1.85), .012, STEEL, 'steel'); p.bar((-.14, 0, 1.85), (.14, 0, 1.85), .006, STEEL, 'steel'); p.box(.12, 0, 1.56, .11, .03, .22, 'mat_plastic_clear', r=.02); p.tube(cr([(.12, 0, 1.56), (.10, -.05, 1.2), (.2, -.1, .9), (.3, -.05, .85)], 5), .003, 'mat_plastic_clear', seg=5); p.box(0, -.06, 1.05, .16, .10, .2, 'mat_pal_plastic', 'white', r=.015)
@prop('interview_table')
def _(p): p.box(0, 0, .72, 1.4, .8, .035, STEEL, 'grey', r=.008); p.legs4(1.25, .66, .72, .024, STEEL, 'gunmetal'); p.box(.2, .1, .755, .2, .14, .05, 'mat_pal_plastic', 'black', r=.01); p.quad(-.25, -.1, .7565, .2, .25, 'police_form', 'mat_print_paper', 'z'); p.col(0, 0, 0, 1.4, .8, .76)
@prop('sofa')
def _(p): p.box(0, 0, .10, 1.9, .85, .28, 'mat_fabric_teal', r=.05, seg=3); [p.box(s * .43, -.06, .36, .84, .70, .16, 'mat_fabric_teal', r=.06, seg=3) for s in (-1, 1)]; [p.box(s * .43, .30, .46, .84, .20, .42, 'mat_fabric_teal', r=.08, seg=3) for s in (-1, 1)]; [p.box(s * .93, 0, .10, .16, .85, .54, 'mat_fabric_teal', r=.06, seg=3) for s in (-1, 1)]; p.legs4(1.7, .7, .12, .025, 'mat_wood_dark'); p.box(-.55, .12, .52, .38, .12, .36, 'mat_fabric_mustard', r=.05, seg=3)
