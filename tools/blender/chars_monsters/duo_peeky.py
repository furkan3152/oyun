"""PEEKY in the night for two: what he does with his hands for two people of whom he can keep one. Same body, same rules, same channels as
peeky_anims.py; an own file, so that his old clips are not written again.
python duo_peeky.py sheet out.png clip[,clip] [yaw] [frames]    contact sheet, no renderer
python duo_peeky.py export                                      Peeky/Peeky_Anims_Duo.fbx and .json, read back and checked
Lengths are the seconds of docs/tasarim/16, 7.1 to 7.8. Where he touches something, `contact` in the json says where, in metres from
his root (left, up, forward), so that the scene can put the thing or the person there."""
import sys, json
sys.path.insert(0, __file__.rsplit('/', 1)[0])
from peeky_anims import *
import peeky_anims as PA
FIST = (62, 66, 0, 34, 0, 0, 0, 0)
GRIP = (48, 56, 0, 30, 0, 0, 0, 0)
FOLD = (26, 24, 1, 14, 0, 0, 0, 0)
POINT = (56, 62, 0, 30, -54, 0, 0, 0)
CUP = (16, 18, 3, 10, 0, 0, 0, 0)
UPL, UPR = (HANG[0], HANG[1], HANG[2]), (-HANG[0], HANG[1], HANG[2])


def free(c, q, *k):
    "the hand leaves its side: weight of hanging and of draping together. k = (frame, 1 hangs .. 0 placed)"
    c.key('w' + q, *k).key('a' + q, *k)


def build(bp):
    PA.CLIPS.clear()
    # ------------------------------------------------ 7.1 two people hold him
    c = clip('look_between', 72, True, additive='neck and head and the lenses, everything else stays at zero')
    c.key('head', (0, (1, 3, 21)), (27, (1, 3, 21)), (33, (1, -4, -20)), (63, (1, -4, -20)), (69, (1, 3, 21)))
    c.both('eye', (0, (3, 0)), (26, (3, 0)), (29, (-7, 0)), (36, (-3, 0)), (62, (-3, 0)), (65, (7, 0)), (71, (3, 0)))
    c = clip('arm_up_slow', 90, hold_from=84, events=dict(start=8, top=80))
    c.key('spine', (0, (0, 0, 0)), (80, (-4, 3, 0)), (90, (-4, 3, 0))).key('head', (0, (0, 0, 0)), (90, (0, 0, 0)))
    free(c, 'R', (0, 1), (8, 1), (24, 0), (90, 0))
    c.key('hR', (0, (-.45, -.07, .60)), (8, (-.45, -.07, .60)), (30, (-.68, -.36, .86)), (58, (-1.02, -.62, 1.62)), (80, (-.98, -.56, 2.28)), (90, (-.98, -.56, 2.28)))
    c.key('fR', (0, (0, 0, -1)), (24, (-.1, -.2, -1)), (58, (-.1, -.55, -.75)), (80, (-.05, -.62, -.62)), (90, (-.05, -.62, -.62)))       # the hand hangs from the wrist: he lifts it the way he lifts theirs
    c.key('pR', (0, (1, 0, 0)), (58, (.5, .5, -.6)), (80, (.2, .7, -.7)), (90, (.2, .7, -.7)))
    c.key('gR', (0, RELAX), (58, (10, 12, 2, 6, 0, 0, 0, 0)), (90, (10, 12, 2, 6, 0, 0, 0, 0)))
    c.key('poleR', (0, (-.35, 1, 0)), (40, (-.5, .7, -.8)), (90, (-.4, .5, -1)))
    # ------------------------------------------------ 7.4 one finger on the torch
    c = clip('torch_off_finger', 66, events=dict(click=34), contact=dict(finger=(-.115, 1.17, 1.10), frame=34))
    c.key('hip', (0, (0, 0, -.006)), (20, (0, .04, -.05)), (50, (0, .04, -.05)), (66, (0, 0, -.006))).key('hipr', (0, (0, 0, 0)), (20, (7, 0, 0)), (50, (7, 0, 0)), (66, (0, 0, 0)))
    c.key('spine', (0, (0, 0, 0)), (22, (15, -2, 6)), (50, (15, -2, 6)), (66, (0, 0, 0))).key('head', (0, (0, 0, 0)), (22, (-8, 7, 0)), (50, (-8, 7, 0)), (66, (0, 0, 0)))
    free(c, 'R', (0, 1), (8, 0), (54, 0), (66, 1))
    at = (-.125, -.915, 1.225)
    c.key('hR', (0, (-.45, -.07, .60)), (16, (-.30, -.70, 1.18)), (26, (at[0], at[1] + .045, at[2] + .025)), (34, at), (39, at), (46, (at[0], at[1] + .06, at[2] + .03)), (66, (-.45, -.07, .60)))
    c.key('fR', (0, (0, 0, -1)), (16, (.10, -.95, -.15)), (26, (.04, -.95, -.30)), (48, (.04, -.95, -.30)), (62, (0, 0, -1)))
    c.key('pR', (0, (1, 0, 0)), (16, (.4, -.2, -.9)), (48, (.4, -.2, -.9)), (62, (1, 0, 0)))
    c.key('gR', (0, RELAX), (20, POINT), (48, POINT), (62, RELAX)).key('poleR', (0, (-.35, 1, 0)), (18, (-.8, .5, -.6)), (48, (-.8, .5, -.6)), (66, (-.35, 1, 0)))
    # ------------------------------------------------ 7.5 the hoist, the comb, the bed
    def sit(c, *hz):
        c.key('hip', (0, (0, .22, -1.105))).key('hipr', (0, (-6, 0, 0)))
        c.both('ft', (0, (.060, -.205, FZ))).both('fr', (0, (0, 0, 0))).both('kn', (0, (.0, -.55, 1)))
        c.key('wL', (0, 0)).key('wR', (0, 0)).key('aL', (0, 0)).key('aR', (0, 0))
    c = clip('sit_cab', 120, True, contact=dict(drum_edge=(.32, .60, .12)), note='his left side against the drum, both gloves folded on its rim')
    sit(c); c.key('spine', (0, (-9, -2, 6))).key('head', (0, (3, 2, -6)), (60, (3, 2.6, -6)))
    c.key('hL', (0, (.520, -.175, .665))).key('fL', (0, (-.86, -.42, -.10))).key('pL', (0, (.02, .10, -1))).key('gL', (0, FOLD)).key('poleL', (0, (.45, 1, -.45)))
    c.key('hR', (0, (.215, -.330, .705)), (60, (.215, -.330, .706))).key('fR', (0, (.86, .30, -.13))).key('pR', (0, (.02, .05, -1))).key('gR', (0, FOLD), (84, FOLD), (88, (26, 24, 1, 14, 12, 0, 0, 0)), (94, FOLD)).key('poleR', (0, (-.8, .35, -.55)))
    c = clip('read_tag', 180, hold_from=112, events=dict(take=20, turned=62), contact=dict(rim=(.42, .42, .30)), note='starts in sit_cab. The drum is tipped up on its edge towards him between 24 and 62; the finger follows the line')
    sit(c); c.key('spine', (0, (-9, -2, 6)), (24, (2, 5, 14)), (62, (0, 4, 15)), (180, (0, 4, 15))).key('head', (0, (3, 2, -6)), (18, (6, 3, 22)), (62, (13, 9, 24)), (100, (13, 9, 24)), (106, (15, -5, 24)), (180, (15, -5, 24)))
    c.key('hL', (0, (.520, -.175, .665)), (20, (.62, -.40, .50)), (28, (.62, -.40, .44)), (62, (.60, -.34, .93)), (180, (.60, -.34, .93)))
    c.key('fL', (0, (-.86, -.42, -.10)), (20, (.35, -.75, -.5)), (62, (.30, -.50, .75)), (180, (.30, -.50, .75))).key('pL', (0, (.02, .10, -1)), (20, (.1, .6, -.8)), (62, (.72, .55, 0)), (180, (.72, .55, 0)))
    c.key('gL', (0, FOLD), (16, WIDE), (26, GRIP), (180, GRIP)).key('poleL', (0, (.45, 1, -.45)))
    c.key('hR', (0, (.215, -.330, .705)), (20, (.20, -.52, .46)), (28, (.20, -.52, .40)), (62, (.12, -.50, .60)), (84, (.10, -.44, .66)), (96, (.115, -.44, .69)), (128, (.185, -.44, .675)), (180, (.185, -.44, .675)))
    c.key('fR', (0, (.86, .30, -.13)), (20, (.55, -.7, -.4)), (62, (.8, -.3, .4)), (84, (.92, -.22, .05)), (180, (.92, -.22, .05))).key('pR', (0, (.02, .05, -1)), (20, (-.1, .6, -.8)), (62, (.4, .8, .3)), (84, (.25, -.1, -.95)), (180, (.25, -.1, -.95)))
    c.key('gR', (0, FOLD), (16, WIDE), (26, GRIP), (62, GRIP), (82, POINT), (180, POINT)).key('poleR', (0, (-.8, .35, -.55)))
    c.both('eye', (0, (0, 0)), (90, (-4, 0)), (128, (5, 0)), (180, (5, 0)))
    c = clip('rope_hand', 48, True, climbs=.90, contact=dict(rope=(0, 0, .30)), note='one round carries him up .90 m; the scene moves the root, the closed hand stays where it is on the rope')
    S_, n = .45, 48
    c.key('hip', (0, (.018, .02, .06)), (24, (-.018, .02, .06))).key('hipr', (0, (4, 4, 5)), (24, (4, -4, -5))).key('spine', (0, (-4, 6, 7)), (24, (-4, -6, -7))).key('head', (0, (-22, 0, 0)))
    c.both('w', (0, 0)).both('a', (0, 0))
    c.key('hL', (0, (.035, -.30, 2.50)), (24, (.035, -.30, 2.50 - S_)), (44, (.035, -.30, 2.50 - 1.83 * S_)), (45, (.060, -.24, 1.70)), (47, (.050, -.24, 2.40)))
    c.key('hR', (24, (-.035, -.30, 2.50)), (0, (-.035, -.30, 2.50 - S_)), (20, (-.035, -.30, 2.50 - 1.83 * S_)), (21, (-.060, -.24, 1.70)), (23, (-.050, -.24, 2.40)))
    c.both('f', (0, (-.92, -.30, .22))).both('p', (0, (-.25, .2, -.1))).both('g', (0, GRIP), (19.5, GRIP), (21, WIDE), (23, WIDE), (24, GRIP), off=24, mirror=False).both('pole', (0, (.9, .3, -.5)))
    c.tr['gL'] = Track([(0, GRIP), (43, GRIP), (45, WIDE), (46.5, WIDE), (47.5, GRIP)], 48); c.tr['gR'] = Track([(24, GRIP), (19, GRIP), (21, WIDE), (22.5, WIDE), (23.5, GRIP), (0, GRIP)], 48)
    c.both('ft', (0, (.050, .10, .30)), (24, (.050, .10, .34))).both('fr', (0, (34, 0, 0))).both('toe', (0, -14)).both('kn', (0, (.1, -1, .1)))
    c = clip('comb_collar', 180, True, events=dict(comb_1=14, comb_2=54, comb_3=94, collar=132), contact=dict(hair=(-.02, 1.28, .58), collar=(.06, 1.08, .50)), note='he stands behind somebody who sits (head 1.30 m, .58 m in front of him). Comb in the right hand')
    c.key('hip', (0, (0, .07, -.05))).key('hipr', (0, (9, 0, 0))).key('spine', (0, (24, 0, 0)), (120, (24, 0, 0)), (134, (27, 3, 0)), (166, (27, 3, 0))).key('head', (0, (-6, 8, 0)), (40, (-6, 8, 0)), (46, (-6, -5, 0)), (84, (-6, -5, 0)), (92, (-6, 8, 0)))
    c.both('w', (0, 0)).both('a', (0, 0)); st = []
    for i, x in enumerate((-.045, .000, .045)): o = i * 40; st += [(o + 4, (x - .03, -.46, 1.47)), (o + 14, (x - .02, -.47, 1.40)), (o + 34, (x - .02, -.33, 1.13))]
    c.key('hR', *st, (128, (-.10, -.40, 1.17)), (134, (-.115, -.43, 1.14)), (150, (-.115, -.43, 1.165)), (166, (-.115, -.43, 1.165)))
    c.key('fR', (4, (.12, -.9, -.35)), (34, (.12, -.72, -.62)), (44, (.12, -.9, -.35)), (74, (.12, -.72, -.62)), (84, (.12, -.9, -.35)), (114, (.12, -.72, -.62)), (134, (.25, -.85, -.4)), (166, (.25, -.85, -.4))).key('pR', (0, (.55, -.2, -.8)), (134, (.8, .2, -.5)), (166, (.8, .2, -.5)))
    c.key('gR', (0, (30, 36, 0, 34, -10, 0, 0, 0))).key('poleR', (0, (-.8, .6, .1)))
    c.key('hL', (0, (.150, -.40, 1.13)), (122, (.150, -.40, 1.13)), (134, (.110, -.42, 1.13)), (150, (.110, -.42, 1.165)), (166, (.110, -.42, 1.165))).key('fL', (0, (-.15, -.9, -.4))).key('pL', (0, (-.3, .1, -.95)), (134, (-.8, .2, -.5)), (166, (-.8, .2, -.5))).key('gL', (0, CUP), (128, CUP), (136, (30, 34, 0, 26, 0, 0, 0, 0)), (166, (30, 34, 0, 26, 0, 0, 0, 0))).key('poleL', (0, (.8, .6, .1)))
    def over(c, z, *keys):
        "bent over a bed or somebody who lies: keys = (frame, left hand, right hand)"
        c.key('hip', (0, (0, .16, -.17))).key('hipr', (0, (24, 0, 0))); c.both('w', (0, 0)).both('a', (0, 0)); c.key('hL', *[(f, l) for f, l, r in keys]).key('hR', *[(f, r) for f, l, r in keys])
        c.both('pole', (0, (.9, .4, .5))); c.key('ftL', (0, (.17, -.05, FZ))).key('ftR', (0, (-.17, .16, FZ)))
    c = clip('tuck_in', 180, hold_from=168, events=dict(pull=28, tuck_1=68, tuck_2=102, pat_1=134, pat_2=146), contact=dict(edge=(0, .62, .95)), note='beside a bed: top of the cover .58 m high, the person across in front of him')
    over(c, .6, (0, (.26, -.66, .66), (-.26, -.66, .66)), (12, (.24, -.98, .66), (-.24, -.98, .66)), (28, (.24, -.98, .68), (-.24, -.98, .68)), (46, (.40, -.86, .73), (-.02, -.86, .73)), (58, (.46, -.70, .64), (.10, -.70, .66)), (68, (.46, -.60, .54), (.10, -.60, .54)), (80, (.10, -.70, .66), (-.40, -.70, .66)), (92, (-.06, -.70, .64), (-.46, -.70, .64)), (102, (-.06, -.60, .54), (-.46, -.60, .54)), (120, (.10, -.80, .74), (-.05, -.92, .76)), (134, (.10, -.80, .70), (-.05, -.92, .695)), (140, (.10, -.80, .70), (-.05, -.92, .75)), (146, (.10, -.80, .70), (-.05, -.92, .695)), (180, (.10, -.80, .70), (-.05, -.92, .695)))
    c.key('spine', (0, (22, 0, 0)), (12, (31, 0, 0)), (46, (31, 0, 9)), (68, (27, 0, 11)), (92, (27, 0, -11)), (120, (30, 0, 0)), (180, (30, 0, 0))).key('head', (0, (-14, 0, 0)), (60, (-10, 0, 8)), (92, (-10, 0, -8)), (122, (-14, 9, 5)), (180, (-14, 9, 5)))
    c.both('f', (0, (-.1, -.95, -.3)), (12, (-.05, -.98, -.15)), (52, (-.05, -.95, -.3)), (68, (0, -.75, -.66)), (92, (0, -.8, -.6)), (102, (0, -.75, -.66)), (120, (0, -1, -.1)), (180, (0, -1, -.1))).both('p', (0, (0, 0, -1)))
    c.both('g', (0, CUP), (10, CUP), (18, GRIP), (54, GRIP), (62, FLAT), (104, FLAT), (180, FLAT))
    c = clip('stand_back_turned', 240, True, note='between the doors and the street, hands folded in front; turn his back to whoever comes. Nothing moves but one tilt of the head at 150: he has heard you')
    c.key('hip', (0, (.012, 0, -.010))).key('spine', (0, (-7, 0, 0))).key('head', (0, (3, 0, 0)), (150, (3, 0, 0)), (155, (2, 7, 9)), (214, (2, 7, 9)), (222, (3, 0, 0)))
    c.both('w', (0, 0)).both('a', (0, 0)); hands = ((.052, -.345, .985), (-.058, -.355, 1.005))
    c.key('hL', (0, (.100, -.300, .985))).key('fL', (0, (-.72, -.18, -.60))).key('pL', (0, (-.25, .95, -.05))).key('gL', (0, FOLD)).key('hR', (0, (-.095, -.340, 1.000))).key('fR', (0, (.72, -.10, -.62))).key('pR', (0, (.20, .95, .05))).key('gR', (0, FOLD)).both('pole', (0, (.9, .6, -.1)))
    # ------------------------------------------------ 7.6 the winch, the glove, the steel, the belt
    c = clip('wind_second', 48, True, turns=1, contact=dict(axle=(0, 1.02, .66), radius=.21), note='second crank on the other side of the winch: axle towards him, one turn in a round, clockwise seen by him')
    n, R, C0 = 48, .21, (0, -.66, 1.02); ring = lambda q, d: [(i * n / 12, (C0[0] - R * math.sin(2 * math.pi * i / 12) + d, C0[1] + .10, C0[2] + R * math.cos(2 * math.pi * i / 12) + .012)) for i in range(12)]
    c.both('w', (0, 0)).both('a', (0, 0)).key('hR', *ring('R', -.052)).key('hL', *ring('L', .052)); c.key('fR', (0, (.55, -.78, -.25))).key('fL', (0, (-.55, -.78, -.25))).key('pR', (0, (.05, -.25, -1))).key('pL', (0, (-.05, -.25, -1))).both('g', (0, GRIP)).both('pole', (0, (.9, .5, -.2)))
    c.key('hip', *[(i * 6, (-.030 * math.sin(math.pi * i / 4), .02 - .02 * math.cos(math.pi * i / 4), -.06 + .018 * math.cos(math.pi * i / 4))) for i in range(8)]).key('hipr', (0, (7, 0, 0))).key('spine', *[(i * 6, (15 - 6 * math.cos(math.pi * i / 4), 3 * math.sin(math.pi * i / 4), 5 * math.sin(math.pi * i / 4))) for i in range(8)])
    c.key('head', *[(i * 6, (-20 + 5 * math.cos(math.pi * i / 4), 0, 0)) for i in range(8)]); c.key('ftL', (0, (.19, -.12, FZ))).key('ftR', (0, (-.19, .13, FZ)))
    c = clip('glove_fold', 210, hold_from=196, events=dict(stop=4, see=40, fold=96, away=128, out=172), note='starts where wind_second stops. He sees the red in his right glove, folds it together, puts it behind him and holds the left one out; ends in offer_hand')
    c.both('w', (0, 0)).both('a', (0, 0))
    c.key('hip', (0, (0, .02, -.05)), (40, (0, 0, -.01)), (210, (0, 0, -.02))).key('hipr', (0, (7, 0, 0)), (40, (0, 0, 0)), (170, (0, 0, 0)), (190, (4, 0, 0)), (210, (4, 0, 0))).key('spine', (0, (9, 0, 0)), (40, (2, 0, 0)), (150, (2, 0, 0)), (190, (10, 3, -7)), (210, (10, 3, -7)))
    c.key('head', (0, (-14, 0, 0)), (12, (-14, 0, 0)), (34, (15, 4, -6)), (62, (15, 4, -6)), (68, (15, -6, -6)), (110, (15, -6, -6)), (134, (4, 0, 0)), (190, (-6, 9, 5)), (210, (-6, 9, 5)))
    c.key('hR', (0, (-.052, -.56, 1.24)), (10, (-.052, -.56, 1.24)), (40, (-.13, -.50, 1.36)), (100, (-.13, -.50, 1.36)), (112, (-.16, -.48, 1.34)), (134, (-.40, .02, .98)), (150, (-.12, .27, 1.02)), (210, (-.12, .27, 1.02)))
    c.key('fR', (0, (.55, -.78, -.25)), (10, (.55, -.78, -.25)), (40, (.28, -.42, .86)), (112, (.28, -.42, .86)), (134, (0, -.3, -1)), (150, (.85, .25, -.35)), (210, (.85, .25, -.35))).key('pR', (0, (.05, -.25, -1)), (10, (.05, -.25, -1)), (40, (.10, .93, .35)), (112, (.10, .93, .35)), (134, (1, 0, 0)), (150, (.3, -.9, 0)), (210, (.3, -.9, 0)))
    c.key('gR', (0, GRIP), (14, GRIP), (38, FLAT), (92, FLAT), (98, (4, 6, 0, 40, 0, 0, 0, 0)), (108, (66, 74, 0, 42, 0, 0, 0, 0)), (210, (66, 74, 0, 42, 0, 0, 0, 0))).key('poleR', (0, (-.9, .5, -.2)), (134, (-.8, .8, .2)), (210, (-.8, .8, .2)))
    c.key('hL', (0, (.052, -.56, 1.24)), (14, (.052, -.56, 1.24)), (40, (.36, -.12, .72)), (150, (.36, -.12, .72)), (172, (.24, -.66, 1.02)), (184, (.21, -.78, 1.055)), (210, (.21, -.78, 1.055)))
    OF, OP = (-.10, -.98, -.10), (-.18, -.12, .97)
    c.key('fL', (0, (-.55, -.78, -.25)), (14, (-.55, -.78, -.25)), (40, (0, -.1, -1)), (150, (0, -.1, -1)), (172, (-.1, -.9, -.4)), (184, OF), (210, OF)).key('pL', (0, (-.05, -.25, -1)), (14, (-.05, -.25, -1)), (40, (-1, 0, 0)), (150, (-1, 0, 0)), (184, OP), (210, OP)).key('gL', (0, GRIP), (16, GRIP), (40, RELAX), (166, RELAX), (184, CUP), (210, CUP)).key('poleL', (0, (.9, .5, -.2)), (40, (.35, 1, 0)), (150, (.35, 1, 0)), (184, (.7, .5, -.7)), (210, (.7, .5, -.7)))
    c = clip('offer_hand', 120, True, contact=dict(palm=(.20, 1.06, .87)), note='left palm up, low enough for whoever stands or sits')
    c.key('hip', (0, (0, 0, -.02))).key('hipr', (0, (4, 0, 0))).key('spine', (0, (10, 3, -7))).key('head', (0, (-6, 9, 5)), (70, (-6, 9.6, 5))); free(c, 'L', (0, 0)); free(c, 'R', (0, 0))
    c.key('hL', (0, (.21, -.78, 1.055)), (60, (.21, -.782, 1.051))).key('fL', (0, OF)).key('pL', (0, OP)).key('gL', (0, CUP), (80, CUP), (86, (4, 4, 5, 4, 0, 0, 0, 0)), (100, CUP)).key('poleL', (0, (.7, .5, -.7)))
    c.key('hR', (0, (-.12, .27, 1.02))).key('fR', (0, (.85, .25, -.35))).key('pR', (0, (.3, -.9, 0))).key('gR', (0, (66, 74, 0, 42, 0, 0, 0, 0))).key('poleR', (0, (-.8, .8, .2)))
    def kneel(c): c.key('hip', (0, (0, .05, -.70))).key('hipr', (0, (30, 0, 0))); c.both('ft', (0, (.17, .62, .115))).both('fr', (0, (86, 0, 0))).both('toe', (0, -10)).both('kn', (0, (.22, -1, -.05))); c.both('w', (0, 0)).both('a', (0, 0))
    c = clip('kneel_pull', 60, True, speed=.25, events=dict(pull=6, take=52), contact=dict(ankles=(.13, .14, 1.05)), note='on his knees; draws two ankles towards him .5 m in a round, then moves back: the scene pulls the person .25 m/s')
    kneel(c); c.key('spine', (0, (45, 0, 0)), (46, (27, 0, 0)), (54, (40, 0, 0))).key('head', (0, (-42, 5, 0)), (46, (-34, 5, 0)))
    c.both('h', (0, (.135, -.93, .20)), (46, (.135, -.56, .23)), (50, (.16, -.62, .29)), (57, (.15, -.92, .26))).both('f', (0, (-.25, -.90, -.42))).both('p', (0, (-.75, .05, -.62))).both('g', (0, GRIP), (47, GRIP), (50, WIDE), (57, WIDE)).both('pole', (0, (.9, .5, .5)))
    c = clip('lift_steel', 150, hold_from=96, events=dict(under=30, lift=52, up=92), contact=dict(edge=(.34, .40, .52), rise=.12), note='two gloves under the edge at 40 cm, then 12 cm up and held. Played backwards from 150 he lets it down')
    c.key('hip', (0, (0, 0, -.006)), (30, (0, .17, -.40)), (52, (0, .17, -.40)), (92, (0, .14, -.31)), (150, (0, .14, -.31))).key('hipr', (0, (0, 0, 0)), (30, (26, 0, 0)), (92, (23, 0, 0)), (150, (23, 0, 0))).key('spine', (0, (0, 0, 0)), (30, (40, 0, 0)), (92, (34, 0, 0)), (150, (34, 0, 0))).key('head', (0, (0, 0, 0)), (30, (-16, 0, 0)), (92, (-22, 0, 0)), (104, (-22, 0, 0)), (110, (-10, 7, 0)), (150, (-10, 7, 0)))
    c.both('w', (0, 1), (10, .3), (18, 0), (150, 0)).both('a', (0, 1), (16, 0), (150, 0)).both('h', (0, (.45, -.07, .60)), (20, (.35, -.44, .32)), (30, (.34, -.425, .345)), (52, (.34, -.425, .350)), (92, (.34, -.425, .470)), (150, (.34, -.425, .470)))
    c.both('f', (0, (0, 0, -1)), (20, (-.05, -.97, -.1)), (30, (-.05, -.97, .12)), (150, (-.05, -.97, .12))).both('p', (0, (-1, 0, 0)), (20, (-.1, .1, 1)), (150, (-.1, .1, 1))).both('g', (0, RELAX), (20, FLAT), (36, (22, 40, 0, 6, 0, 0, 0, 0)), (150, (22, 40, 0, 6, 0, 0, 0, 0))).both('pole', (0, (.35, 1, 0)), (24, (.9, .6, .3)), (150, (.9, .6, .3)))
    c.both('ft', (0, (FX, FY, FZ)), (30, (FX + .03, FY, FZ)), (150, (FX + .03, FY, FZ))).both('kn', (0, (.20, -1, 0)), (30, (.55, -1, 0)), (150, (.55, -1, 0)))
    c = clip('sit_belt', 150, hold_from=112, events=dict(take=26, click=82), contact=dict(reel=(-.27, 1.02, -.04), buckle=(.20, .47, .02), seat=(0, .46, 0)), note='passenger seat: root on the floor under the front edge of the seat, seat .46 m high; ends with both hands on his knees')
    c.key('hip', (0, (0, .20, -.70))).key('hipr', (0, (-12, 0, 0))).key('spine', (0, (17, 0, 0)), (24, (15, 0, -13)), (82, (22, 0, 11)), (112, (18, 0, 0)), (150, (18, 0, 0))).key('head', (0, (14, 0, 0)), (22, (16, 0, -26)), (40, (16, 0, -26)), (78, (24, 0, 24)), (86, (24, 0, 24)), (108, (10, 0, 0)), (150, (10, 0, 0)))
    c.both('ft', (0, (.115, -.44, FZ))).both('kn', (0, (.05, -.6, 1))).both('w', (0, 0)).both('a', (0, 0)); KN = (.135, -.43, .66)
    c.key('hL', (0, KN), (54, KN), (76, (.25, -.10, .60)), (84, (.25, -.10, .575)), (112, KN), (150, KN)).key('hR', (0, (-KN[0], *KN[1:])), (12, (-.42, -.22, .92)), (26, (-.33, -.02, 1.11)), (32, (-.33, -.02, 1.11)), (58, (-.02, -.40, .88)), (82, (.13, -.14, .565)), (88, (.13, -.14, .565)), (112, (-KN[0], *KN[1:])), (150, (-KN[0], *KN[1:])))
    c.key('fR', (0, (.05, -.80, -.6)), (26, (-.1, .5, .8)), (58, (.75, -.55, -.2)), (82, (.8, .3, -.5)), (112, (.05, -.80, -.6)), (150, (.05, -.80, -.6))).key('pR', (0, (0, .3, -1)), (26, (.6, .6, -.4)), (58, (.3, .8, -.4)), (82, (.3, .5, -.8)), (112, (0, .3, -1)), (150, (0, .3, -1)))
    c.key('fL', (0, (-.05, -.80, -.6)), (54, (-.05, -.80, -.6)), (76, (-.5, .4, -.7)), (112, (-.05, -.80, -.6)), (150, (-.05, -.80, -.6))).key('pL', (0, (0, .3, -1)), (76, (-.8, 0, -.4)), (112, (0, .3, -1)), (150, (0, .3, -1)))
    c.key('gR', (0, CUP), (20, WIDE), (30, GRIP), (84, GRIP), (92, CUP), (150, CUP)).key('gL', (0, CUP)).both('pole', (0, (.9, .5, -.1)))
    # ------------------------------------------------ 7.7 Home at night
    c = clip('make_bed', 180, events=dict(sheet_up=26, sheet_down=62, smooth_1=84, smooth_2=108, tuck=140), contact=dict(edge=(0, .58, .80)), note='the sheet hangs between his hands: `sheet_air` clip or pose `up` from 26, `down` from 62')
    P = [(0, (.44, -.60, .74)), (12, (.46, -.58, .66)), (26, (.52, -.62, 1.72)), (34, (.53, -.70, 1.84)), (62, (.50, -.84, .72)), (68, (.46, -.80, .68)), (74, (.12, -.84, .70)), (96, (.50, -.90, .69)), (106, (.12, -.72, .70)), (124, (.50, -.72, .68)), (134, (.34, -.62, .62)), (142, (.34, -.55, .52)), (152, (.34, -.60, .60)), (180, (.44, -.60, .74))]
    c.both('w', (0, 0)).both('a', (0, 0)).both('h', *P); c.key('hip', (0, (0, .13, -.12)), (12, (0, .13, -.16)), (30, (0, .02, -.01)), (62, (0, .14, -.15)), (142, (0, .16, -.21)), (180, (0, .13, -.12))).key('hipr', (0, (16, 0, 0)), (30, (2, 0, 0)), (62, (20, 0, 0)), (142, (25, 0, 0)), (180, (16, 0, 0)))
    c.key('spine', (0, (22, 0, 0)), (12, (27, 0, 0)), (28, (-6, 0, 0)), (62, (26, 0, 0)), (142, (31, 0, 0)), (180, (22, 0, 0))).key('head', (0, (-8, 0, 0)), (28, (-6, 0, 0)), (62, (-6, 0, 0)), (150, (-6, 0, 0)), (158, (-10, 9, 0)), (172, (-10, 9, 0)), (180, (-8, 0, 0)))
    c.both('f', (0, (-.15, -.9, -.35)), (26, (-.10, -.75, .55)), (62, (-.1, -1, -.15)), (130, (-.1, -1, -.15)), (142, (0, -.75, -.66)), (180, (-.15, -.9, -.35))).both('p', (0, (-.2, 0, -1)), (26, (-.2, -.5, -.8)), (62, (0, 0, -1)), (180, (-.2, 0, -1))).both('g', (0, GRIP), (66, GRIP), (72, FLAT), (150, FLAT), (168, GRIP), (180, GRIP)).both('pole', (0, (.9, .4, .3)), (30, (.9, .4, -.3)), (62, (.9, .4, .3)))
    c.key('ftL', (0, (.18, -.06, FZ))).key('ftR', (0, (-.18, .14, FZ)))
    c = clip('hold_ladder', 150, True, contact=dict(rails=(.23, 1.34, .52)), note='at the bottom of a ladder .46 m wide; the head follows whoever climbs')
    c.key('hip', (0, (0, .06, -.03))).key('hipr', (0, (5, 0, 0))).key('spine', (0, (4, 0, 0))).key('head', (0, (-30, 0, 0)), (90, (-30, 0, 0)), (95, (-34, 5, 0)), (135, (-34, 5, 0)), (142, (-30, 0, 0))); c.both('w', (0, 0)).both('a', (0, 0))
    c.key('hL', (0, (.268, -.44, 1.39))).key('hR', (0, (-.268, -.44, 1.20))).both('f', (0, (-.62, -.72, .12))).both('p', (0, (-.80, .55, 0))).both('g', (0, GRIP)).both('pole', (0, (.9, .5, -.5))); c.key('ftL', (0, (.16, -.36, FZ))).key('ftR', (0, (-.17, .18, FZ))).key('frR', (0, (0, 0, -14)))
    # ------------------------------------------------ 7.8 the coats, the way to the window
    c = clip('coat_step', 60, hold_from=12, events=dict(step=1, still=11), moves=(.56, 0), note='.35 s: one step to his left into the rail; the root stays, he ends .56 m beside it. Arms along the seams, chin down, and he hangs there like the rest of them')
    k = [(0, 0), (3, .10), (8, .48), (11, .56), (60, .56)]; c.key('hip', *[(f, (x, 0, -.006 - .05 * math.sin(math.pi * min(1, f / 11)))) for f, x in k]).key('hipr', (0, (0, 0, 0)), (5, (0, 7, 0)), (11, (0, 0, 0)), (60, (0, 0, 0)))
    c.key('spine', (0, (0, 0, 0)), (5, (0, -8, 0)), (11, (6, 0, 0)), (60, (6, 0, 0))).key('head', (0, (0, 0, 0)), (11, (31, 0, 0)), (60, (31, 0, 0))).both('clav', (0, (0, 0)), (11, (9, 6)), (60, (9, 6)))
    c.key('ftL', (0, (FX, FY, FZ)), (1, (FX, FY, FZ + .02)), (4, (FX + .36, FY, FZ + .06)), (7, (FX + .54, FY, FZ)), (60, (FX + .54, FY, FZ))).key('ftR', (0, (-FX, FY, FZ)), (6, (-FX, FY, FZ)), (9, (.24, FY, FZ + .05)), (11, (.44, FY, FZ)), (60, (.44, FY, FZ)))
    c.both('w', (0, 1), (3, .4), (8, 0), (60, 0)).both('a', (0, 1), (6, 0), (60, 0)); c.key('hL', (0, (.45, -.07, .60)), (11, (.86, -.03, .66)), (60, (.86, -.03, .66))).key('hR', (0, (-.45, -.07, .60)), (11, (.26, -.03, .66)), (60, (.26, -.03, .66))).both('f', (0, (0, 0, -1))).both('p', (0, (-1, .1, 0))).both('g', (0, RELAX))
    c = clip('lead_by_shoulders', 48, True, speed=.62, events=dict(footstep_L=2, footstep_R=26), contact=dict(friend=(.50, 0, .02), far_shoulder=(.70, 1.42, .02)), note='somebody 1.75 m tall walks half a metre to his left; the arm lies round the shoulders, the hand on the far one')
    walk(c, .248, .055, period=48)
    c.key('hip', (0, (0, 0, -.055)), (6, (.014, 0, -.062)), (14, (.024, 0, -.036)), (24, (0, 0, -.055)), (30, (-.014, 0, -.062)), (38, (-.024, 0, -.036))).key('hipr', (0, (2, 2, -4)), (24, (2, 2, 4))).key('spine', (0, (6, 9, 6)), (24, (6, 9, -1))).key('head', (0, (9, 10, 24)), (24, (9, 11, 24)))
    c.key('wL', (0, 0)).key('aL', (0, 0)).key('hL', (0, (.655, .050, 1.470)), (24, (.660, .040, 1.476))).key('fL', (0, (.62, -.62, -.42))).key('pL', (0, (-.45, .05, -.88))).key('gL', (0, (18, 22, 2, 12, 0, 0, 0, 0)), (14, (24, 28, 2, 14, 0, 0, 0, 0)), (26, (18, 22, 2, 12, 0, 0, 0, 0))).key('poleL', (0, (.3, 1, .5)))
    return PA.CLIPS


def names(): return [c.name for c in PA.CLIPS]


def sheet(out, want, yaw=35, n=6, w=230, h=290):
    "poses as points of the real mesh, shaded: enough to see whether a hand is where it says it is"
    from PIL import Image, ImageDraw
    from peeky_export import open_model
    ob, r, bp = open_model(); build(bp); want = names() if want == 'all' else want.split(','); G = []
    ms = [o for o in bpy.data.objects if o.type == 'MESH' and o.name != 'Peeky_Inner']; col = dict(Peeky_Fur=(214, 168, 40), Peeky_Hands=(232, 230, 224), Peeky_Trim=(120, 34, 36), Peeky_Eyes=(40, 40, 46), Peeky_Mouth=(170, 160, 150))
    for o in ms:
        me = o.data; me.calc_loop_triangles(); V = np.array([v.co for v in me.vertices]); T = np.array([t.vertices for t in me.loop_triangles]); W = np.zeros((len(V), len(r.bones))); gi = {g.index: r.bones.index(g.name) for g in o.vertex_groups if g.name in r.bones}
        for v in me.vertices:
            for g in v.groups:
                if g.group in gi: W[v.index, gi[g.group]] = g.weight
        W /= np.maximum(W.sum(1, keepdims=True), 1e-6); G.append((V, T, W, np.array(col.get(o.name, (150, 150, 150)), float)))
    rng = np.random.default_rng(1); S_ = []
    for V, T, W, c in G:
        a = np.linalg.norm(np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]]), axis=1); ti = rng.choice(len(T), int(26000 + 90000 * a.sum() / 6), p=a / a.sum()); b = rng.dirichlet((1, 1, 1), len(ti)); S_.append((ti, b))
    rows = []
    for nm in want:
        c = next(x for x in PA.CLIPS if x.name == nm); fr = [round(c.n * i / (n if c.loop else n - 1)) for i in range(n)]; row = []
        for f, (A, T_) in zip(fr, solve(bp, c, frames=fr, dangle=DANGLE)):
            D, H_ = r.fk(A, T_); X = np.stack([np.c_[D[b], H_[b] - D[b] @ r.head[b]] for b in r.bones]); P, N, C_ = [], [], []
            for (V, T, W, col_), (ti, b) in zip(G, S_):
                M = np.einsum('vb,bij->vij', W, X); v = np.einsum('vij,vj->vi', M[:, :, :3], V) + M[:, :, 3]; t = v[T[ti]]; nn = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]); nn /= np.linalg.norm(nn, axis=1, keepdims=True) + 1e-9; P.append(np.einsum('kj,kjc->kc', b, t)); N.append(nn); C_.append(np.repeat(col_[None], len(ti), 0))
            P, N, C_ = np.concatenate(P), np.concatenate(N), np.concatenate(C_); ry = math.radians(yaw); R = np.array([[math.cos(ry), -math.sin(ry), 0], [math.sin(ry), math.cos(ry), 0], [0, 0, 1.]]); pt = math.radians(8); Rp = np.array([[1, 0, 0], [0, math.cos(pt), -math.sin(pt)], [0, math.sin(pt), math.cos(pt)]]); Q = P @ R.T @ Rp.T; Nn = N @ R.T @ Rp.T; sc = h / 2.75
            x = (w / 2 + Q[:, 0] * sc).astype(int); y = (h * .93 - Q[:, 2] * sc).astype(int); sh = np.clip(Nn @ np.array([-.4, -.6, .7]), 0, 1) * .75 + .32; o = np.argsort(-Q[:, 1]); im = np.full((h, w, 3), 74, 'u1'); im[int(h * .93):] = 60
            xx = np.concatenate([x[o] + dx for dx in (0, 1)]); 
            for dx in (0, 1):
                pass
            X_ = np.stack([x[o], x[o] + 1, x[o], x[o] + 1], 1).ravel(); Y_ = np.stack([y[o], y[o], y[o] + 1, y[o] + 1], 1).ravel(); CC = np.repeat(np.clip(C_[o] * sh[o, None], 0, 255), 4, 0).astype('u1'); m = (X_ >= 0) & (X_ < w) & (Y_ >= 0) & (Y_ < h); im[Y_[m], X_[m]] = CC[m]
            I = Image.fromarray(im); ImageDraw.Draw(I).text((5, 4), f'{nm} {f}', fill=(255, 255, 0)); row.append(np.asarray(I))
        rows.append(np.concatenate(row, 1))
    Image.fromarray(np.concatenate(rows)).save(out); print('sheet', out)


def export():
    from peeky_export import open_model, DST
    ob, r, bp = open_model()
    for o in [o for o in bpy.data.objects if o.type == 'MESH']: bpy.data.objects.remove(o)
    bpy.context.view_layer.update(); build(bp); cl = {}
    for c in PA.CLIPS:
        bake_action(bp, c, dangle=DANGLE); d = dict(loop=bool(c.loop), frames=c.n, length=round(c.n / 30, 4)); d.update({k: v for k, v in c.meta.items() if k != 'spring'}); cl[c.name] = d; (d.update(speed=c.speed) if c.speed else None)
    export_fbx(os.path.join(DST, 'Peeky_Anims_Duo.fbx'), [], ob, anim=True); json.dump(dict(fbx='Peeky_Anims_Duo.fbx', rig='Peeky.fbx', fps=30, note='clips of the night for two; contact = (left, up, forward) in metres from his root', clips=cl), open(os.path.join(DST, 'Peeky_Anims_Duo.json'), 'w'), indent=1)
    reset(); bpy.ops.import_scene.fbx(filepath=os.path.join(DST, 'Peeky_Anims_Duo.fbx')); ac = {a.name.split('|')[-1]: tuple(round(x) for x in a.frame_range) for a in bpy.data.actions}; bad = [k for k in cl if k not in ac or ac[k][1] - ac[k][0] != cl[k]['frames']]; print('read back', len(ac), 'clips;', 'PROBLEMS ' + str(bad) if bad else 'ALL OK')


if __name__ == '__main__':
    a = sys.argv[1:]
    if a[0] == 'sheet': sheet(a[1], a[2], float(a[3]) if len(a) > 3 else 35, int(a[4]) if len(a) > 4 else 6)
    else: export()
