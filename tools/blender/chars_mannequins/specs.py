"""Who is who: body and face parameters of every figure. All faces are invented."""

F_BODY = dict(gender=0, age=.5, muscle=.42, weight=.22, proportions=1., height=.6, cup=.42, firm=1.)
M_BODY = dict(gender=1, age=.5, muscle=.62, weight=.36, proportions=1., height=.6)
F_FIG = {'neck/neck-scale-vert-incr': .55, 'neck/neck-scale-horiz-decr': .25, 'torso/torso-vshape-incr': .35, 'torso/measure-waist-circ-decr': .45,
         'legs/measure-upperleg-height-incr': .35, 'legs/measure-lowerleg-height-incr': .55, 'legs/measure-calf-circ-decr': .25, 'feet/measure-ankle-circ-decr': .3,
         'breast/breast-point-decr': .8, 'breast/breast-trans-up': .35, '|hands/hand-fingers-length-incr': .55, '|hands/hand-fingers-diameter-decr': .55,
         'hands/measure-wrist-circ-decr': .35, 'hip/hip-scale-horiz-incr': .10, 'arms/measure-upperarm-circ-decr': .3}
M_FIG = {'neck/neck-scale-vert-incr': .25, 'torso/torso-vshape-incr': .35, 'legs/measure-lowerleg-height-incr': .35, 'legs/measure-upperleg-height-incr': .2,
         '|hands/hand-fingers-length-incr': .35, 'torso/torso-muscle-pectoral-incr': .1, 'torso/measure-waist-circ-decr': .2}

F_FACE = {'head/head-oval': .35, '|cheek/cheek-bones-incr': .75, '|cheek/cheek-volume-decr': .45, '|cheek/cheek-inner-decr': .3, 'chin/chin-width-decr': .35, 'chin/chin-prominent-incr': .15,
          'chin/chin-jaw-drop-decr': .25, '|eyes/eye-scale-incr': .50, '|eyes/eye-height2-incr': .35, '|eyes/eye-corner2-up': .35, '|eyes/eye-eyefold-up': .3, 'eyebrows/eyebrows-trans-up': .35,
          'eyebrows/eyebrows-angle-up': .35, 'nose/nose-scale-horiz-decr': .45, 'nose/nose-width2-decr': .3, 'nose/nose-point-up': .25, 'nose/nose-hump-decr': .4, 'nose/nose-flaring-decr': .3, 'nose/nose-volume-decr': .15,
          'mouth/mouth-upperlip-volume-incr': .5, 'mouth/mouth-lowerlip-volume-incr': .45, 'mouth/mouth-upperlip-height-incr': .35, 'mouth/mouth-lowerlip-height-incr': .30, 'mouth/mouth-cupidsbow-incr': .5,
          'mouth/mouth-angles-up': .12, 'mouth/mouth-scale-horiz-decr': .1, 'forehead/forehead-temple-incr': .2, 'head/head-back-scale-depth-incr': .2, '|ears/ear-scale-decr': .3}
M_FACE = {'head/head-rectangular': .35, '|cheek/cheek-bones-incr': .5, '|cheek/cheek-volume-decr': .35, 'chin/chin-width-incr': .35, 'chin/chin-prominent-incr': .3, 'chin/chin-cleft-incr': .55, 'chin/chin-bones-incr': .3,
          '|eyes/eye-scale-incr': .2, 'nose/nose-hump-decr': .2, 'nose/nose-flaring-decr': .2, 'mouth/mouth-lowerlip-volume-incr': .3, 'mouth/mouth-upperlip-volume-incr': .2, 'mouth/mouth-scale-horiz-incr': .15,
          'eyebrows/eyebrows-trans-up': .1, '|ears/ear-scale-decr': .15, '|ears/ear-wing-decr': .3}
C_FACE = {'|eyes/eye-scale-incr': .45, 'nose/nose-point-up': .35, 'nose/nose-scale-vert-decr': .2, '|cheek/cheek-volume-incr': .35, 'mouth/mouth-scale-horiz-decr': .15, 'mouth/mouth-upperlip-volume-incr': .3,
          'mouth/mouth-lowerlip-volume-incr': .25, 'mouth/mouth-angles-up': .15, 'head/head-round': .25, '|ears/ear-scale-decr': .1}

BASE = {
    'F': dict(body=F_BODY, fig=F_FIG, face=F_FACE, height=1.85, arch=27),
    'M': dict(body=M_BODY, fig=M_FIG, face=M_FACE, height=1.88, arch=0),
    'C': dict(body=dict(gender=.75, age=.265, muscle=.5, weight=.42, proportions=.85, height=.5), fig={'neck/neck-scale-vert-incr': .2, 'pelvis/bulge-decr': 1.}, face=C_FACE, height=1.35, arch=0),
}


# ------------------------------------------------------------------ paint
PAINT = {
    'F': dict(skin='#cbb09d', gloss=.60, yellow=.35, look=dict(lips='#8a4d46', brow=dict(c='#54402f', w=.0023, line=dict(rise=.0128, arch=.0045)), shadow='#76656b', iris='#6e6a58', liner=1.15, lower_lashes=.55)),
    'M': dict(skin='#bf9f87', gloss=.55, yellow=.4, look=dict(lips='#8f6355', lips_a=.55, lips_sm=.55, lip_grow=-.0002, blush='#a87560', blush_a=.22, contour=.30, shadow='#6d5548', shadow_a=.28, liner=.35, liner_a=.55, iris='#5f5140', iris_r=.0056,
              brow=dict(c='#3b2c22', w=.0034, lean=1.2, line=dict(rise=.0088, arch=.0014, inner=-.002)), stubble=.16, gaze=(-3.5, -1.))),
    'C': dict(skin='#cbab95', gloss=.60, look=dict(lips='#a4695f', lips_a=.7, lip_grow=0., blush='#bd7d6b', blush_a=.5, contour=.05, shadow='#8d7468', shadow_a=.2, liner=.7, iris='#5b6a6e', iris_r=.0060,
              brow=dict(c='#6a5038', w=.0022, line=dict(rise=.0105, arch=.0025)), gaze=(2., 1.5))),
}

# ------------------------------------------------------------------ the eight contestants of 1996: a face each, on the shop's standard bodies
# race: macro mix of the CC0 base; detail: face targets; hair/wig; outfit; paint
CONTESTANTS = {
    1: dict(name='CURTIS', base='M', age=.60, race={'african': 1.}, weight=.55,
            face={'head/head-rectangular': .45, '|cheek/cheek-bones-incr': .25, 'chin/chin-width-incr': .45, 'nose/nose-scale-horiz-incr': .35, 'nose/nose-width2-incr': .3, 'mouth/mouth-lowerlip-volume-incr': .35,
                  'mouth/mouth-scale-horiz-incr': .25, '|eyes/eye-scale-incr': .15, 'eyebrows/eyebrows-trans-down': .2, 'neck/neck-scale-horiz-incr': .2, '|ears/ear-scale-decr': .1},
            hair=dict(style='flat', colour='#1b1512', top=.011, sides=.0035, back=.0045), pose='arms_crossed',
            paint=dict(skin='#6f4d38', gloss=.56, look=dict(lips='#5f3a30', lips_a=.6, lips_sm=.5, blush='#5f3626', blush_a=.18, contour=.25, shadow='#3d2a21', shadow_a=.3, liner=.4, liner_a=.6, iris='#3a271b', iris_r=.0057, sclera='#cdbfa9', warm='#4d2f22', nails='#a07a64',
                       brow=dict(c='#17110e', w=.0036, line=dict(rise=.0082, arch=.0008)), moustache='#17110e', gaze=(4., -1.), lines=[(.024, .020, .031, -.004, .0011, .5)]))),
    2: dict(name='YOLANDA', base='F', age=.66, race={'african': 1.}, weight=.80,
            face={'head/head-round': .55, '|cheek/cheek-volume-incr': .65, 'chin/chin-width-incr': .2, 'nose/nose-scale-horiz-incr': .25, 'nose/nose-width2-incr': .25, 'mouth/mouth-upperlip-volume-incr': .4, 'mouth/mouth-lowerlip-volume-incr': .4,
                  'mouth/mouth-angles-up': .25, '|eyes/eye-scale-incr': .3, 'neck/neck-double-incr': .35, 'eyebrows/eyebrows-angle-up': .2},
            wig=dict(name='short01', c='#1d1512', k=.8), pose='present', head=4600,
            paint=dict(skin='#7d573f', gloss=.60, look=dict(lips='#6e2f31', blush='#7c3f30', blush_a=.35, contour=.12, shadow='#4c3440', shadow_a=.5, liner=1.1, iris='#36241a', sclera='#d2c5b0', warm='#5a3627', nails='#6e2f31', lower_lashes=.4,
                       brow=dict(c='#1d1512', w=.0021, line=dict(rise=.0125, arch=.004)), gaze=(-3., 0.)))),
    3: dict(name='GREG', base='M', age=.47, race={'caucasian': 1.}, weight=.62,
            face={'head/head-square': .60, 'chin/chin-width-incr': .75, 'chin/chin-cleft-incr': .8, 'chin/chin-jaw-drop-incr': .2, '|cheek/cheek-volume-incr': .15, 'nose/nose-hump-incr': .45, 'nose/nose-scale-horiz-incr': .15, 'mouth/mouth-scale-horiz-incr': .45,
                  'mouth/mouth-angles-up': .35, 'eyebrows/eyebrows-trans-down': .45, '|eyes/eye-scale-decr': .10, 'neck/neck-scale-horiz-incr': .45, 'forehead/forehead-scale-vert-decr': .2},
            hair=dict(style='mullet', colour='#7a5c3b', top=.021, sides=.006, back=.013, nape=.022), pose='hand_on_hip',
            paint=dict(skin='#c0977c', gloss=.57, look=dict(lips='#955f53', lips_a=.5, lips_sm=.5, lip_grow=0., blush='#b06a52', blush_a=.38, contour=.16, shadow='#80604f', shadow_a=.22, liner=.3, liner_a=.5, iris='#6b7f86', iris_r=.0056, warm='#a8664e',
                       brow=dict(c='#6b4f33', w=.0037, line=dict(rise=.0080, arch=.0006)), stubble=.10, stubble_c='#6d5138', gaze=(-2., 1.), freckles=.35))),
    4: dict(name='MISSY', base='F', age=.42, race={'asian': 1.}, weight=.40,
            face={'head/head-oval': .3, 'head/head-triangular': .25, '|cheek/cheek-volume-incr': .25, 'chin/chin-width-decr': .35, '|eyes/eye-scale-incr': .55, '|eyes/eye-epicanthus-in': .3, 'nose/nose-scale-vert-decr': .25, 'nose/nose-point-up': .3,
                  'mouth/mouth-scale-horiz-decr': .25, 'mouth/mouth-lowerlip-volume-incr': .4, 'mouth/mouth-angles-up': .2},
            wig=dict(style='bob', c='#1d1917'), pose='clap_open', head=4600,
            paint=dict(skin='#cba98a', gloss=.60, look=dict(lips='#9a5450', blush='#bb7564', blush_a=.35, contour=.06, shadow='#8b7a86', shadow_a=.4, liner=1.2, iris='#3b2a20', warm='#ad7759', nails='#9b6a6a', lower_lashes=.3,
                       brow=dict(c='#2a201c', w=.0022, line=dict(rise=.0128, arch=.0022)), gaze=(4., -2.)))),
    5: dict(name='ARNIE', base='M', age=.86, race={'caucasian': 1.}, weight=.66,
            face={'head/head-oval': .3, 'head/head-fat-incr': .3, '|ears/ear-scale-incr': .85, '|ears/ear-lobe-incr': .5, '|ears/ear-wing-incr': .4, 'nose/nose-volume-incr': .55, 'nose/nose-point-down': .5, 'nose/nose-scale-vert-incr': .3,
                  '|eyes/eye-bag-incr': .5, 'mouth/mouth-upperlip-volume-decr': .5, 'mouth/mouth-lowerlip-volume-decr': .3, 'mouth/mouth-angles-up': .3, 'chin/chin-prominent-decr': .25, 'neck/neck-double-incr': .5, 'eyebrows/eyebrows-angle-down': .5},
            hair=dict(style='ring', colour='#8f887e', top=.006, sides=.0065, back=.007, burns=.006), pose='check_watch',
            paint=dict(skin='#c7a084', gloss=.55, look=dict(lips='#98675a', lips_a=.45, lips_sm=.45, lip_grow=-.0003, blush='#b5695a', blush_a=.5, contour=.22, shadow='#8a6a5c', shadow_a=.4, liner=.25, liner_a=.45, iris='#75858a', iris_r=.0055, warm='#ab6a56',
                       brow=dict(c='#8b8378', w=.0040, lean=.9, line=dict(rise=.0085, arch=.0005, tail=-.005)), gaze=(0., -4.), moles=[(-.034, .030, .0016)],
                       lines=[(.022, .024, .034, -.006, .0014, .75), (.013, -.028, .024, -.030, .0010, .3)]))),
    6: dict(name='DAWN', base='F', age=.70, race={'caucasian': 1.}, weight=.35,
            face={'head/head-rectangular': .5, 'head/head-scale-vert-incr': .25, '|cheek/cheek-volume-decr': .5, 'chin/chin-height-incr': .4, 'nose/nose-scale-vert-incr': .3, 'nose/nose-hump-incr': .3, 'nose/nose-scale-horiz-decr': .2,
                  'mouth/mouth-upperlip-volume-decr': .25, 'mouth/mouth-scale-horiz-decr': .1, '|eyes/eye-scale-incr': .1, 'eyebrows/eyebrows-angle-up': .2, 'mouth/mouth-angles-down': .15},
            wig=dict(style='perm', c='#74523a', tex=dict(wave=20, turns=6.5)), glasses=dict(colour='oxblood', w=.0265, h=.0225, square=.22), pose='shush', head=4200, body=3400,
            paint=dict(skin='#caa890', gloss=.58, look=dict(lips='#a0524c', lips_a=.8, blush='#ba6f60', blush_a=.55, contour=.25, shadow='#6f8288', shadow_a=.55, liner=.9, iris='#6d7461', warm='#a96a58', nails='#a0524c', lower_lashes=.4,
                       brow=dict(c='#7a5a3c', w=.0015, line=dict(rise=.0140, arch=.0055)), gaze=(-4., -1.), lines=[(.021, .022, .030, -.002, .0010, .45)]))),
    7: dict(name='NELL', base='F', age=.385, race={'caucasian': 1.}, weight=.42,
            face={'head/head-oval': .45, '|cheek/cheek-volume-incr': .35, '|cheek/cheek-bones-incr': .2, 'chin/chin-width-decr': .25, '|eyes/eye-scale-incr': .60, '|eyes/eye-height2-incr': .2, 'nose/nose-point-up': .35, 'nose/nose-scale-horiz-decr': .15, 'nose/nose-scale-vert-decr': .15,
                  'mouth/mouth-angles-up': .40, 'mouth/mouth-lowerlip-volume-incr': .35, 'mouth/mouth-upperlip-volume-incr': .15, 'chin/chin-cleft-incr': .15},
            wig=dict(style='long', c='#7a5d42', tex=dict(wave=10, turns=1.6)), pose='wave_low', head=4200, body=4400,
            paint=dict(skin='#cfae98', gloss=.60, look=dict(lips='#a8625a', lips_a=.7, lip_grow=0., blush='#c07b6a', blush_a=.45, contour=.04, shadow='#9a8580', shadow_a=.3, liner=.8, iris='#5f6e5c', iris_r=.0060, warm='#b87a64', nails='#c39a8a', lower_lashes=.25,
                       brow=dict(c='#7d5f41', w=.0024, line=dict(rise=.0122, arch=.0026)), gaze=(1.5, -.5), freckles=.45, moles=[(.021, .020, .0009)]))),
    8: dict(name='DANNY', base='M', age=.56, race={'caucasian': 1.}, weight=.42,                # the man of twenty-nine: same face numbers as tools/blender/chars_humans/cast.py
            face={'|eyes/eye-scale-incr': .16, '|eyes/eye-bag-incr': .40, '|eyes/eye-eyefold-down': .22, '|eyes/eye-corner2-down': .12, 'eyebrows/eyebrows-trans-up': .10, 'eyebrows/eyebrows-angle-up': .55, 'nose/nose-hump-incr': .38, 'nose/nose-point-width-incr': .25, 'nose/nose-volume-incr': .18,
                  'nose/nose-scale-vert-incr': .12, 'nose/nose-scale-horiz-incr': .12, 'mouth/mouth-scale-horiz-incr': .28, 'mouth/mouth-laugh-lines-in': .35, 'mouth/mouth-angles-up': .30, 'head/head-rectangular': .08, 'head/head-oval': .30, 'chin/chin-prominent-incr': .06, 'chin/chin-height-incr': .15,
                  '|cheek/cheek-bones-incr': .28, '|cheek/cheek-volume-decr': .38, '|ears/ear-wing-incr': .34},
            wig=dict(name='short02', c='#3d2d21', k=.8), pose='copy_film', head=4600,
            paint=dict(skin='#bf9a80', gloss=.55, look=dict(lips='#8f6054', lips_a=.5, lips_sm=.5, lip_grow=0., blush='#a86a56', blush_a=.20, contour=.26, shadow='#5f4e52', shadow_a=.52, liner=.30, liner_a=.5, iris='#4c3d28', iris_r=.0056, warm='#9f6751',
                       brow=dict(c='#33251a', w=.0040, line=dict(rise=.0070, arch=.0010)), stubble=.62, gaze=(0., -1.)), lines=[(.021, .022, .030, -.002, .0010, .35)])),
}

OUTFIT = {1: ('curtis', 'shoes_black'), 2: ('yolanda', 'oxblood'), 3: ('greg', 'shoes_white'), 4: ('missy', 'tan'), 5: ('arnie', 'shoes_brown'), 6: ('dawn', 'leather'), 7: ('nell', 'cream'), 8: ('danny', 'shoes_white')}
HAIR_M = dict(style='side', colour='#3a2a20')
HAIR_C = dict(style='kid', colour='#5a4330', top=.013, sides=.009, back=.011)
PAINT['F']['stamp'], PAINT['M']['stamp'], PAINT['C']['stamp'] = 'NO. 12 F / 1987', 'NO. 40 M / 1986', 'NO. 6 C / 1991'
