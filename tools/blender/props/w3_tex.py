#!/usr/bin/env python3
"""Prints of the third wave: T_w3_things.png (boxes in his own handwriting, the shoebox, the sheet of the last night, cards, telephone, plates and badges of two cars) and the weave of the gauze T_w3_gauze_*.
usage: w3_tex.py   (w3_portrait.png = a grey picture of the played figure itself)"""
import math, random, json, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import w2_home_tex as H
from w2_home_tex import OUT, HERE, crowd_noise, tile_noise
from w2_home_small_tex import board, stamp, clear, arrows, glass, brolly
from w2_tools_ink import Hand, Layer, write, paper, used, cloud, gary, neat, quick
from pdraw import Cv, hx, age
H.UVF = os.path.join(HERE, 'w3_uv.json')
INK, BLK = '2B2623', '1A1A1E'
him = lambda size=60, seed=77, **k: Hand(seed, size, **{**dict(slant=.03, wide=1.0, loose=.045, w=size * .20, col='17171C', tool='marker', caps=True, drift=.02, sp=.17, word=.55), **k})   # block letters of a man who labels boxes for a living
mum = lambda size=30, seed=9, **k: Hand(seed, size, **{**dict(slant=.10, wide=1.20, loose=.035, join=.45, w=size * .13, col='26315E', tool='felt', drift=.015, sp=.13, word=.6), **k})   # round, upright, patient
def fit(make, t, size, w): h = make(size); q = h.width(t); return h if q <= w else make(size * w / q)
def pips():
    def heart(c, x, y, s, col, up=1): c.smooth_poly([(x, y + s * .55 * up), (x - s * .48, y - s * .02 * up), (x - s * .40, y - s * .42 * up), (x - s * .14, y - s * .44 * up), (x, y - s * .20 * up), (x + s * .14, y - s * .44 * up), (x + s * .40, y - s * .42 * up), (x + s * .48, y - s * .02 * up)], col)
    def spade(c, x, y, s, col, up=1): heart(c, x, y - s * .06 * up, s, col, -up); c.poly([(x - s * .05, y), (x + s * .05, y), (x + s * .20, y + s * .52 * up), (x - s * .20, y + s * .52 * up)], col)
    def club(c, x, y, s, col, up=1): [c.ell(x + a * s, y + b * s * up, s * .23, s * .23, col) for a, b in ((-.24, .08), (.24, .08), (0, -.26))]; c.poly([(x - s * .05, y - s * .1 * up), (x + s * .05, y - s * .1 * up), (x + s * .20, y + s * .52 * up), (x - s * .20, y + s * .52 * up)], col)
    def diam(c, x, y, s, col, up=1): c.poly([(x, y - s * .52), (x + s * .38, y), (x, y + s * .52), (x - s * .38, y)], col)
    return dict(h=heart, s=spade, c=club, d=diam)
PIP = pips(); LAY = {1: [(0, 0)], 2: [(0, -1), (0, 1)], 3: [(0, -1), (0, 0), (0, 1)], 5: [(-1, -1), (1, -1), (0, 0), (-1, 1), (1, 1)], 7: [(-1, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (1, 1), (0, -.5)], 9: [(-1, -1), (1, -1), (-1, -.34), (1, -.34), (-1, .34), (1, .34), (-1, 1), (1, 1), (0, 0)]}
def playing(n, suit, w=168, h=236):
    c = Cv(w, h, 'F4EFE2', 3); col = 'A8252A' if suit in 'hd' else BLK; t = {1: 'A'}.get(n, str(n))
    for x, y in LAY[n]: PIP[suit](c, w / 2 + x * 36, h / 2 + y * 70, 34 if n > 1 else 74, col, 1 if y <= 0 else -1)
    k = Cv(w, h, 'F4EFE2', 3); k.im = Image.new('RGBA', k.im.size, (0, 0, 0, 0)); k.d = ImageDraw.Draw(k.im); k.txt(17, 24, t, 26, col, 'serif'); PIP[suit](k, 17, 48, 17, col); c.over(k.im); c.over(k.im.rotate(180)); return age(c.done(), .35, n + 3, False)
def plate(txt, top, bot, col, w=300, h=148, bg='E9E5D6', seed=1, sticker='97'):
    c = Cv(w, h, bg, 3); c.rect(4, 4, w - 8, h - 8, None, 12, col, 3); [c.ell(x, y, 5, 5, '5A5650') for x in (62, w - 62) for y in (15, h - 15)]; c.txt(w / 2 + 1.5, h / 2 + 4.5, txt, 74, 'B9B4A4', 'bold', fit=w - 46, sp=3); c.txt(w / 2, h / 2 + 3, txt, 74, col, 'bold', fit=w - 46, sp=3); c.txt(w / 2, 20, top, 15, col, 'med'); c.txt(w / 2, h - 18, bot, 13, col, 'med'); c.rect(w - 46, h - 33, 30, 18, '9A2B26', 2); c.txt(w - 31, h - 24, sticker, 12, 'F3EEE4', 'bold')
    im = np.asarray(c.done(), np.float32); n = cloud(w, h, 9, seed)[..., None]; g = np.clip((np.mgrid[0:h, 0:w][0] / h - .45) * 1.6, 0, 1)[..., None]; im[..., :3] = im[..., :3] * (1 - .30 * n * g) + np.array([96, 80, 58]) * .30 * n * g; return Image.fromarray(np.clip(im, 0, 255).astype(np.uint8), 'RGBA')
def boxes(R):
    W, Hh = 560, 383   # front of a carton, .50 x .341 m
    def carton(seed, small): c = clear(W, Hh); c.rect(300, 300, 236, 58, None, 0, '5D4632', 1.6); c.txt(312, 317, 'MEDIUM  3.0 CU FT', 13, '5D4632', 'bold', 'lm'); c.txt(312, 334, small, 10, '5D4632', 'med', 'lm'); c.txt(312, 349, 'LIFT WITH YOUR KNEES', 10, '5D4632', 'med', 'lm'); arrows(c, 40, 334, 44, '5D4632'); glass(c, 92, 332, 46, '5D4632'); return stamp(board(W, Hh, seed, 460), c, .72, seed)
    def mark(name, seed, jobs, small='MAX. LOAD 65 LB'):
        im = carton(seed, small).convert('RGB'); L = Layer(W, Hh); [fit(lambda z: him(z, seed + 40 + i), t, s, mw).line(L, W / 2 - fit(lambda z: him(z, seed + 40 + i), t, s, mw).width(t) / 2 + dx, y, t) for i, (dx, y, t, s, mw) in enumerate(jobs)]; R[name] = L.lay(im, '17171C', 'marker', seed)
    mark('w3_box_kitchen', 1, [(-14, 196, 'KITCHEN', 62, 400)]); mark('w3_box_cables', 2, [(6, 190, 'CABLES', 66, 400)]); mark('w3_box_weddings', 3, [(-6, 190, 'WEDDINGS', 60, 440)]); mark('w3_box_kitchen2', 4, [(-8, 194, 'KITCHEN 2', 60, 440)]); mark('w3_box_bath', 5, [(10, 190, 'BATH', 66, 330)]); mark('w3_box_winter', 6, [(-4, 192, 'WINTER', 64, 400)]); mark('w3_box_misc', 7, [(0, 160, 'MISC', 58, 300), (24, 240, '(TAPES)', 34, 260)]); mark('w3_box_books', 8, [(-10, 160, 'BOOKS', 58, 330), (30, 240, 'HEAVY!', 34, 240)])
    # ---- shoebox: lid from above (tape with her handwriting), end label
    c = Cv(480, 296, '31465C', 2); c.grad('3A526B', '2C4056'); c.txt(240, 118, 'Halvorsen', 74, 'D9CFB4', 'serifit'); c.txt(240, 172, 'SHOES FOR THE FAMILY  ·  MERRYFIELD MALL', 13, 'D9CFB4', 'bold', sp=1); c.line([(70, 192), (410, 192)], 'D9CFB4', 1.4); lid = crowd_noise(c.done(), .5, 6).convert('RGB')
    t = paper(330, 92, 'E7DDBF', 12); a = np.asarray(t, np.float32); a *= (1 + .025 * np.sin(np.arange(92) * 1.1)[:, None, None]); t = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)); L = Layer(330, 92); m = mum(16.5, 9, w=2.5); m.line(L, 26, 40, 'DANNY', 1.12); m.line(L, 26, 78, "MARCH '97 –", 1.0); t = L.lay(t, '26315E', 'felt', 3).convert('RGBA').rotate(1.6, Image.BICUBIC, expand=True); lid = lid.convert('RGBA'); lid.alpha_composite(t, (74, 196)); R['w3_shoelid'] = lid
    c = Cv(296, 160, '31465C', 2); c.grad('3A526B', '2A3D52'); c.rect(40, 26, 216, 108, 'E9E3D2', 3); c.txt(52, 44, 'BOYS', 20, INK, 'black', 'lm'); c.txt(244, 46, '2½', 30, INK, 'black', 'rm'); c.txt(52, 66, 'STYLE 4471   SNEAKER, VELCRO', 9.5, INK, 'mono', 'lm', fit=150); c.txt(52, 82, 'COLOR WHITE / BLUE', 9.5, INK, 'mono', 'lm'); [c.rect(52 + sum((2, 4, 3, 5, 2)[j % 5] for j in range(i)), 94, (1.2, 2.4, 1.2, 3.2, 1.4)[i % 5], 26, INK) for i in range(38)]; c.txt(222, 108, '19.97', 17, '9A2B26', 'black', fit=52); R['w3_shoeend'] = crowd_noise(c.done(), .5, 7)
    for i, (d1, d2) in enumerate((("birthday", "3/97"), ("beach", "7/97"), ("school play", "12/98"), ("fishing", "8/99"))): t = paper(150, 32, 'EFEADB', 30 + i); L = Layer(150, 32); mum(7.6, 9, w=1.25).line(L, 8, 22, d1 + '  ' + d2); t = L.lay(t, '26315E', 'felt', i); d = ImageDraw.Draw(t); d.rectangle((0, 0, 149, 3), fill=hx(('B5462F', '3D6B8A', 'B5462F', '4E7A4A')[i])[:3]); R[f'w3_tapelabel_{i + 1}'] = t
def sheet(R):
    w, h = 720, 1018; S = 1; im = Cv(w, h, 'EFEDE6', 2); im.txt(360, 104, 'MISSING', 150, '141416', 'black', fit=640); im.txt(360, 668, 'DANNY, 29', 74, '141416', 'black', fit=560); im.txt(360, 748, 'Canvas jacket, red hoodie, blue backpack.', 30, '1C1C20', 'med', fit=620); im.txt(360, 794, 'Last seen at Merryfield Mall, June 14.', 30, '1C1C20', 'med', fit=620); im.rect(60, 838, 600, 74, None, 0, '141416', 3); im.txt(360, 876, 'He does not have his warm jacket.', 32, '141416', 'bold', fit=560)
    [im.line([(40 + i * 128, 938), (40 + i * 128, 1012)], '8A8882', 1.2) for i in range(1, 5)]; [im.txt(104 + i * 128, 976, 'ZOE\n555-0137', 17, '1C1C20', 'mono', rot=90) for i in range(5)]
    g = np.asarray(Image.open(os.path.join(HERE, 'w3_portrait.png')).convert('L').resize((400, 427), Image.LANCZOS), np.float32) / 255; g = np.clip((g - .18) / .62, 0, 1) ** 1.15; r = np.random.default_rng(4); yy, xx = np.mgrid[0:427, 0:400]
    dot = .5 + .25 * (np.sin((xx + yy) * 1.12) + np.sin((xx - yy) * 1.12)); p = np.clip((g - dot * .55) * 2.6 + .30, 0, 1) * .55 + np.clip(g * 1.05, 0, 1) * .45; p = p * .90 + .06 + (r.random(p.shape) - .5) * .05   # office copier, second generation
    a = np.asarray(im.done().convert('RGB'), np.float32) / 255; a[184:611, 160:560] = np.clip(p, 0, 1)[..., None] * np.array([.94, .93, .90]); a[184:611, 160:163] = a[184:611, 557:560] = .1; a[184:187, 160:560] = a[608:611, 160:560] = .1
    a *= (1 - .06 * np.clip(1 - np.abs(xx.max() * 0 + np.arange(w) - 610) / 2.2, 0, 1))[None, :, None]; a *= (1 + .04 * (cloud(w, h, 6, 3) - .5) + .03 * (r.random((h, w)) - .5))[..., None]; k = r.random((h, w)) > .99965; a[k] = .35; R['w3_missing'] = used(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)), .10, 5, (), None, 'D9CFB4')
    b = np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).transpose(Image.FLIP_LEFT_RIGHT).resize((432, 611), Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.3)), np.float32) / 255; b = .90 - (.92 - b) * .17; b = b * np.array([1, .985, .945]) * (1 + .04 * (cloud(432, 611, 8, 9) - .5))[..., None]; R['w3_missing_back'] = Image.fromarray((np.clip(b, 0, 1) * 255).astype(np.uint8))   # the print shows through
def small(R):
    for n, s in ((7, 'h'), (1, 's'), (3, 'c'), (9, 'd')): R[f'w3_card_{n}{s}'] = playing(n, s)
    def back(w=168, h=236):
        c = Cv(w, h, 'F4EFE2', 3); c.rect(9, 9, w - 18, h - 18, '7A2030', 7); c.rect(14, 14, w - 28, h - 28, None, 5, 'E9DFC6', 1.4)
        for j in range(17):
            for i in range(11): x, y = 24 + i * 12, 24 + j * 11.75; c.poly([(x, y - 4.6), (x + 4.6, y), (x, y + 4.6), (x - 4.6, y)], 'E9DFC6' if (i + j) % 2 else 'A84A4E')
        c.ell(w / 2, h / 2, 31, 31, '7A2030', 'E9DFC6', 2); c.star(w / 2, h / 2, 24, 11, 8, 'E9DFC6'); c.ell(w / 2, h / 2, 8, 8, '7A2030'); return age(c.done(), .3, 5, False)
    R['w3_card_back'] = back(); c = Cv(176, 244, '6E1D2C', 3); c.rect(8, 8, 160, 228, None, 4, 'D9B768', 2); c.star(88, 104, 46, 22, 8, 'D9B768'); c.ell(88, 104, 15, 15, '6E1D2C'); PIP['h'](c, 88, 104, 17, 'D9B768'); c.txt(88, 34, 'MAGIC', 27, 'F1E6C8', 'black', sp=2); c.txt(88, 182, 'ASTONISH', 20, 'F1E6C8', 'black', fit=136); c.txt(88, 203, 'YOUR FAMILY', 14, 'F1E6C8', 'bold', fit=130); c.txt(88, 224, '52 CARDS  ·  AGES 7+', 9, 'D9B768', 'bold'); R['w3_card_box'] = age(c.done(), .8, 9, True)
    # ---- telephone: twelve keys (4 x 3 field cut by the model), strip with names, card under the window
    K = [('1', ''), ('2', 'ABC'), ('3', 'DEF'), ('4', 'GHI'), ('5', 'JKL'), ('6', 'MNO'), ('7', 'PRS'), ('8', 'TUV'), ('9', 'WXY'), ('*', ''), ('0', 'OPER'), ('#', '')]; c = Cv(240, 240, 'DAD3C2', 3)
    for i, (a, b) in enumerate(K): x, y = 40 + (i % 3) * 80, 30 + (i // 3) * 60; c.grad('E4DDCC', 'D3CBB8', x - 40, y - 30, 80, 60); c.txt(x, y + (-4 if b else (8 if a == '*' else 0)), a, 34 if a != '*' else 46, '2B2B2E', 'bold'); c.txt(x, y + 19, b, 11, '2B2B2E', 'bold')
    R['w3_phonekeys'] = crowd_noise(c.done(), .35, 3)
    c = Cv(260, 150, 'EDE7D6', 3); c.rect(0, 0, 260, 26, '31465C'); c.txt(130, 13, 'MERRYFIELD MALL  ·  SECURITY', 12, 'EDE7D6', 'bold'); c.txt(14, 46, 'EXT.  114', 24, INK, 'bold', 'lm'); [c.line([(14, 76 + i * 22), (246, 76 + i * 22)], '9AA7AE', 1) for i in range(4)]; im = c.done().convert('RGB'); L = Layer(260, 150); g = gary(7.2, 8, w=1.25); [g.line(L, 18, 74 + i * 22, t) for i, t in enumerate(('Info desk 100', 'Dock 131', 'Bellamys 140', 'Dale (home)'))]; R['w3_phonecard'] = L.lay(im, '22305E', 'ball', 2)
    c = Cv(60, 220, 'D8D1C0', 3); [c.rect(4, 5 + i * 43, 52, 37, 'F1ECDD', 2, 'A9A290', 1) for i in range(5)]; [c.txt(30, 24 + i * 43, t, 12, INK, 'bold', fit=44) for i, t in enumerate(('LINE 1', 'LINE 2', 'GATE', 'P.A.', 'HOLD'))]; R['w3_phonelines'] = crowd_noise(c.done(), .3, 4)
    # ---- pen, tape, gauze wrapper, tag of the cleaner
    c = Cv(420, 60, 'EFEBE0', 3); c.txt(150, 30, 'MERRYFIELD MALL', 22, '1B7F7B', 'black', fit=210); c.txt(330, 30, 'since 1992', 17, '1B7F7B', 'serifit'); R['w3_pen'] = crowd_noise(c.done(), .3, 5)
    c = Cv(512, 40, 'C9B187', 2); [c.txt(64 + i * 128, 20, 'PACKRITE 48 mm', 13, '9A2B26', 'bold') for i in range(4)]; R['w3_tapecore'] = crowd_noise(c.done(), .5, 6)
    c = Cv(150, 260, 'F0EAD8', 3); c.rect(8, 8, 134, 244, None, 2, '6A2A33', 2); c.txt(75, 40, 'Kessler', 26, '6A2A33', 'serifit'); c.txt(75, 62, 'CLEANERS', 12, '6A2A33', 'bold', sp=2); im = c.done().convert('RGB'); L = Layer(150, 260); q = quick(9.5, 5, w=1.5, loose=.06); [q.line(L, 20, 104 + i * 30, t) for i, t in enumerate(('suit, blk', '1 pc press', 'paid'))]; im = L.lay(im, '26262A', 'ball', 3); d = Cv(150, 260, '000000', 3); d.im = Image.new('RGBA', d.im.size, (0, 0, 0, 0)); d.d = ImageDraw.Draw(d.im); d.txt(75, 222, '0318', 34, '9A2B26', 'mono'); im = im.convert('RGBA'); im.alpha_composite(d.done()); R['w3_cleaner'] = im
def cars(R):
    R['w3_plate_truck'] = plate('4RG 7082', 'Merryfield County', 'FARM & TRUCK', '2F5A44', seed=4, sticker='24'); R['w3_plate_mom'] = plate('KDP 2914', 'Merryfield County', 'THE QUIET STATE', '2F4B66', seed=7, sticker='24')
    # magnetic sign on the truck's door; the mall is shut, nobody asked for it back
    c = Cv(420, 240, 'E9E3D0', 3); c.rect(7, 7, 406, 226, None, 14, '1B6F6B', 4); c.txt(210, 62, 'MERRYFIELD MALL', 44, '1B6F6B', 'black', fit=350); c.rect(36, 98, 348, 70, '1B6F6B', 6); c.txt(210, 133, 'SECURITY', 58, 'F0EAD8', 'black', fit=310, sp=3); c.txt(210, 198, 'PARKING LOT PATROL', 22, '9A2B26', 'bold', fit=300); im = np.asarray(age(c.done(), .7, 8, False), np.float32).copy(); h, w = im.shape[:2]; n = cloud(w, h, 14, 5)[..., None]; g = np.clip(np.mgrid[0:h, 0:w][0] / h - .35, 0, 1)[..., None]; im[..., :3] = im[..., :3] * (1 - .55 * n * g) + np.array([104, 88, 64]) * .55 * n * g; R['w3_doorsign'] = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8), 'RGBA')
    def badge(t, sub, bg='202226', w=220, h=56): c = Cv(w, h, bg, 3); c.txt(w / 2, h * .46, t, 34, 'D3D0C6', 'blackit', fit=w - 24); c.txt(w / 2, h - 9, sub, 10, 'D3D0C6', 'bold', sp=1) if sub else None; return c.done()
    R['w3_badge_truck'] = badge('RIDGEWAY 150', '', '26282C'); R['w3_badge_mom'] = badge('Lanark Mino', '1.4', '26282C')
    def dash(col, gauges):
        c = Cv(420, 130, '141416', 3)
        for x, r, k in gauges: c.ell(x, 66, r, r, '1B1B1E', 'B9B4A4', 1.4); [c.line([(x + (r - 4) * math.cos(math.radians(a)), 66 + (r - 4) * math.sin(math.radians(a))), (x + (r - (11 if i % 2 == 0 else 7)) * math.cos(math.radians(a)), 66 + (r - (11 if i % 2 == 0 else 7)) * math.sin(math.radians(a)))], 'D9D4C4', 1.5) for i, a in enumerate(range(150, 391, 20))]; a = math.radians(k); c.line([(x, 66), (x + (r - 9) * math.cos(a), 66 + (r - 9) * math.sin(a))], col, 2.4); c.ell(x, 66, 4, 4, '3A3A3E')
        c.rect(180, 100, 60, 15, '26231C'); c.txt(210, 108, '218604', 11, 'D9D4C4', 'mono'); return c.done()
    R['w3_dash_truck'] = dash('D0532A', ((140, 52, 150), (280, 52, 150), (46, 28, 190), (374, 28, 240))); R['w3_dash_mom'] = dash('D0532A', ((130, 48, 170), (290, 48, 160), (210, 26, 215)))
    c = Cv(150, 40, '15181B', 3); [c.txt(18 + i * 29, 20, t, 13, 'C9C6BC', 'bold') for i, t in enumerate(('FM', '1', '2', '3', '4'))]; R['w3_radio'] = c.done()
    c = Cv(128, 92, 'E9E3D0', 3); c.txt(64, 24, 'OIL CHANGE', 15, '2F4B66', 'bold'); c.txt(64, 50, '221,500', 24, '26262A', 'mono'); c.txt(64, 76, 'NEXT SERVICE', 11, '2F4B66', 'bold'); R['w3_oil'] = c.done()
def gauze():
    N = 512; k = 64; u = np.arange(N) / N * k; yy, xx = np.meshgrid(u, u, indexing='ij'); w1 = tile_noise(8, N, 3) - .5; w2 = tile_noise(8, N, 4) - .5; X, Y = xx + w1 * .5, yy + w2 * .5; a = np.abs(np.cos(np.pi * X)) ** 1.2; b = np.abs(np.cos(np.pi * Y)) ** 1.2; ov = (np.floor(X + .5) + np.floor(Y + .5)) % 2; h = np.maximum(a * (.75 + .25 * ov), b * (1. - .25 * ov)); hole = np.clip((.62 - np.maximum(a, b)) / .25, 0, 1)
    A = (.93 - .30 * hole + .06 * (h - .8) + .05 * (tile_noise(6, N, 5) - .5))[..., None] * np.array([1.0, .985, .945]); Image.fromarray((np.clip(A, 0, 1) * 255).astype(np.uint8)).save(f'{OUT}/T_w3_gauze_A.jpg', quality=88)
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 1.1; dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 1.1; n = np.dstack([-dx, dy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).round().astype(np.uint8)).save(f'{OUT}/T_w3_gauze_N.jpg', quality=90)
if __name__ == '__main__':
    R = {}; boxes(R); sheet(R); small(R); cars(R); print(sum(t.width * t.height for t in R.values()) / 2048 ** 2); H.pack(R, (2048, 2048), 'T_w3_things', 'w3'); gauze()
