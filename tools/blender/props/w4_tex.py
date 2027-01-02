#!/usr/bin/env python3
"""Prints of the night for two: T_w4_things.png and w4_uv.json. Tag under the drum, tag of the old maintenance man, plates of the sign deck, the card in the window, the contractor's note,
the two chalk outlines of the lid, the halves of the photo strip (needs Art/UI/photo_duo_1..4.jpg), the orange band.  usage: w4_tex.py"""
import os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import w2_home_tex as H
from w2_home_tex import HERE, crowd_noise
from w2_tools_ink import Hand, Layer, write, paper, used, cloud, neat, walt, curve, typed
from pdraw import Cv, hx, age
H.UVF = os.path.join(HERE, 'w4_uv.json'); UI = os.path.join(HERE, '../../../game/Assets/Art/UI'); R = {}
def hole(im, x, y, r=11, col='9A7A4A'): d = ImageDraw.Draw(im); d.ellipse((x - r * 1.9, y - r * 1.9, x + r * 1.9, y + r * 1.9), fill=hx(col)[:3]); d.ellipse((x - r, y - r, x + r, y + r), fill=(22, 19, 17)); return im
# ---- steel tag, letters struck in and filled with black
def steel(w, h, items, seed, bg='A9A59B', fg='1F1D1B'):
    c = Cv(w, h, bg, 3); c.rect(6, 6, w - 12, h - 12, None, 12, '6D6961', 2); [c.ell(x, h / 2, 7, 7, '4A4640', '2A2724', 1.5) for x in (24, w - 24)]
    for x, y, t, z, fit in items: c.txt(x + 1.3, y + 1.6, t, z, 'D8D4C9', 'bold', fit=fit, sp=2); c.txt(x, y, t, z, fg, 'bold', fit=fit, sp=2)
    a = np.asarray(c.done().convert('RGB'), np.float32); n = cloud(w, h, 6, seed)[..., None]; s = np.asarray(Image.fromarray((np.random.default_rng(seed).random((h, 24)) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32)[..., None] / 255; e = np.clip((n - .56) * 5, 0, 1); a = a * (.90 + .16 * s) * (1 - .10 * n); a = a * (1 - .42 * e) + np.array([104, 66, 40]) * .42 * e
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
R['w4_tag_drum'] = steel(520, 220, [(260, 78, 'SIGN WINCH.', 52, 400), (260, 146, 'CARRIES ONE.', 52, 400)], 4)
R['w4_plate_one'] = steel(440, 130, [(220, 67, 'ONE PERSON', 54, 330)], 9, 'B8A676', '2A211A')
R['w4_plate_winch'] = steel(210, 72, [(105, 37, 'WINCH 1', 30, 126)], 12, 'B8A676', '2A211A'); R['w4_plate_chair'] = steel(210, 72, [(105, 37, 'CHAIR 1', 30, 126)], 13, 'B8A676', '2A211A')
# ---- card tag tied to the winch: pencil, weather, two winters
im = paper(760, 420, 'D9C391', 31); h_ = walt(15, 3, tool='felt', w=3.0)
def j(L):
    y = 96
    for t in ('DRUM IN WORKSHOP, LOWER LEVEL,', '11/2019. TWO TO LIFT.', 'UP THROUGH HOME, RM 18.', 'THE OTHER HATCH IS FOR PEOPLE.', 'CRANK: INFO DESK, SAME AS SHUTTER.'): k = min(1.35, 640 / h_.width(t)); h_.line(L, 74, y, t, k); y += 60
    h_.line(L, 640, y - 4, 'W.', 1.5)
R['w4_tag_winch'] = hole(used(write(im, [j], '2A2A30', 'felt', 5), .8, 6, (('v', .5),), [(.80, .30, .10, .5)], thumb=[(.94, .8, .05, .6)]), 34, 210)
# ---- the card he put into the window: every letter as in a shop
im = paper(460, 290, 'F2ECDD', 41); hh = neat(27, 21, w=3.0, join=.0, slant=.0, wide=1.1, col='5A1F22'); q = lambda L: (hh.line(L, 230 - hh.width('ONE') * .62, 104, 'ONE', 1.24), hh.line(L, 230 - hh.width('FOR THE') * .5, 168, 'FOR THE', 1.0), hh.line(L, 230 - hh.width('OTHER.') * .62, 244, 'OTHER.', 1.24))
im = used(write(im, [q], '5A1F22', 'felt', 7), .25, 8); d = ImageDraw.Draw(im); d.rectangle((13, 13, 446, 276), outline=(150, 122, 72), width=2); d.rectangle((19, 19, 440, 270), outline=(150, 122, 72), width=1); R['w4_card_other'] = im
# ---- the contractor
im = paper(560, 720, 'F1EFE6', 51); im = typed(im, [(280, 92, 'HALVORSEN', 44, 'black', 'mm'), (280, 130, 'SITE SERVICES', 20, 'bold', 'mm'), (280, 300, 'ALL PUBLIC DOORS', 45, 'black', 'mm'), (280, 356, 'CHAINED FROM OUTSIDE', 38, 'black', 'mm'), (280, 412, 'PER CONTRACT.', 45, 'black', 'mm'), (280, 632, 'HALVORSEN SITE SERVICES', 18, 'bold', 'mm')]); d = ImageDraw.Draw(im); [d.line((48, y, 512, y), fill=(60, 58, 56), width=3) for y in (164, 596)]; R['w4_note_contractor'] = used(im, .4, 52, (('h', .5),))
# ---- the lid: two people laid out in chalk on raw boards; seen from each side one of them is finished
def boards(w, h, seed):
    r = np.random.default_rng(seed); yy, xx = np.mgrid[0:h, 0:w].astype(np.float32); g = np.asarray(Image.fromarray((r.random((h // 2, 14)) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32) / 255; g2 = np.asarray(Image.fromarray((r.random((h, 40)) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32) / 255; a = np.array([104, 80, 56], np.float32) * (.74 + .30 * g + .16 * g2 + .16 * (cloud(w, h, 5, seed) - .5))[..., None]; return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
W_, H_ = 1500, 500; PX = W_ / 2.1       # lying figure, head to the left, 2.1 m x .7 m
def person(kind, L, h, k=1., part=1.):
    top = .16; tall = 1.80 if kind == 'd' else 1.72; X = lambda m: (top + (1.80 - tall) * .5 + m) * PX; Y = lambda m: H_ / 2 + m * PX
    s = lambda P, w=5.: L.stroke(curve([(X(a) + h.r.gauss(0, 1.2), Y(b) + h.r.gauss(0, 1.2)) for a, b in P], 7), w * k, h); m = lambda P: [(a, -b) for a, b in P]
    t = tall; sh = .235 if kind == 'd' else .205; head = [(.255, .055), (.22, .092), (.13, .105), (.04, .085), (.0, .0)] if kind == 'd' else [(.30, .125), (.22, .128), (.12, .118), (.035, .085), (.0, .0)]
    arm = [(.255, .055), (.30, .13), (.335, sh), (.50, sh + .055), (.68, sh + .085), (.80, sh + .092), (.86, sh + .06), (.80, sh + .02), (.62, sh - .01), (.52, sh - .035)]; leg = [(.52, sh - .035), (.78, .165), (.98, .175), (1.35, .150), (t - .06, .125), (t, .135), (t - .01, .040), (1.35, .045), (.99, .012)]
    if kind == 'z': arm = [(.255, .06), (.29, .14), (.325, sh + .03), (.46, sh + .10), (.62, sh + .115), (.70, sh + .075), (.80, sh + .07), (.83, sh + .035), (.72, sh + .02), (.56, sh + .005), (.52, sh - .02)]; leg = [(.52, sh - .02), (.68, sh + .005), (.72, .185), (.98, .172), (1.32, .140), (t - .07, .105), (t, .115), (t - .01, .035), (1.32, .040), (.99, .012)]
    jobs = [head, m(head), arm, m(arm), leg, m(leg)]
    for J in jobs[:max(1, round(len(jobs) * part))]: s(J); (s([(a + .004, b + .003) for a, b in J], 2.6) if part == 1 else None)
    if part < 1: return
    if kind == 'd':
        s([(.33, -.13), (.34, .0), (.33, .13)], 4); s([(.33, .13), (.60, .155), (.79, .14), (.80, 0), (.79, -.14), (.60, -.155), (.33, -.13)], 4.5); s([(.60, -.10), (.59, .0), (.60, .10), (.74, .10), (.74, -.10), (.60, -.10)], 3.5)         # the backpack over the figure
    else: s([(.30, .012), (.50, .01), (.72, .012)], 3.5); s([(.70, -.19), (.695, .0), (.70, .19)], 3.5); s([(.275, -.10), (.315, .0), (.275, .10)], 4); s([(.44, .10), (.50, .13), (.52, .12)], 3)               # the bomber jacket: zip, ribbed hem, collar
    def dim(a, b, off, txt, z=.9):
        s([(a, off), (b, off)], 2.4); [s([(q, off - .02), (q, off + .02)], 2.4) for q in (a, b)]; h.line(L, X((a + b) / 2) - h.width(txt) * z / 2, Y(off) + (-7 if off > 0 else 38), txt, z)
    dim(.0, t, .305, '181' if kind == 'd' else '170'); dim(.335, .335 + (.61 if kind == 'd' else .57), -.305, '61' if kind == 'd' else '57'); s([(.335, -sh), (.335, sh)], 2.4); h.line(L, X(.36), Y(.0) + 12, '47' if kind == 'd' else '40', .9); h.line(L, X(1.10), Y(.19) + 8, '83' if kind == 'd' else '79', .8)
def chalk(kind, seed):
    im = boards(W_, H_, seed); L = Layer(W_, H_, 2); h = neat(17, 21, w=3.4, join=0, slant=0); person('z' if kind == 'd' else 'd', L, h, .8, .5); f = np.asarray(L.im.resize((W_, H_), Image.LANCZOS), np.float32) / 255 * .30
    L = Layer(W_, H_, 2); person(kind, L, h); a = np.maximum(f, np.asarray(L.im.resize((W_, H_), Image.LANCZOS), np.float32) / 255); r = np.random.default_rng(seed + 1); a = np.clip(a * (.45 + .95 * np.asarray(Image.fromarray((r.random((H_ // 2, W_ // 2)) * 255).astype(np.uint8)).resize((W_, H_), Image.BICUBIC), np.float32) / 255), 0, 1); dust = np.asarray(Image.fromarray((a * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(9)), np.float32) / 255; a = np.clip(a + dust * .30, 0, .94)[..., None]
    b = np.asarray(im, np.float32); return Image.fromarray(np.clip(b * (1 - a) + np.array([226, 222, 210]) * a, 0, 255).astype(np.uint8))
R['w4_chalk_d'] = chalk('d', 61); R['w4_chalk_z'] = chalk('z', 61)
# ---- the strip, cut lengthwise: everybody keeps the half with the other one on it
for n, side in (('w4_half_zoe', 1), ('w4_half_danny', 0)):
    s = Image.new('RGB', (130, 720), (232, 227, 214))
    for i in range(4): p = Image.open(f'{UI}/photo_duo_{i + 1}.jpg').convert('RGB'); w, h = p.size; p = p.crop((w // 2, 0, w, h) if side else (0, 0, w // 2, h)).resize((130, 176), Image.LANCZOS); s.paste(p, (0, 2 + i * 179))
    R[n] = s
# ---- orange band, woven, the word that is on every parcel of theirs
w, h = 640, 74; c = Cv(w, h, 'C8611E', 3); [c.rect(0, y, w, 5, 'A84C14') for y in (4, h - 9)]; [c.txt(x, h / 2 + 1, 'COLLAB', 39, 'F3E6CF', 'black', sp=5) for x in (160, 480)]; a = np.asarray(c.done().convert('RGB'), np.float32); yy, xx = np.mgrid[0:h, 0:w]; a *= (1 + .07 * np.sin(xx * 1.57) * np.where(yy % 4 < 2, 1, -1) - .10 * (cloud(w, h, 9, 3) - .5))[..., None]; R['w4_band'] = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
import w3_tex; H.UVF = os.path.join(HERE, 'w4_uv.json')
R['w4_plate_zoe'] = w3_tex.plate('ZRV 6048', 'Merryfield County', 'THE QUIET STATE', '2F4B66', seed=11, sticker='26')
print(round(sum(t.width * t.height for t in R.values()) / 2048 ** 2, 2)); H.pack(R, (2048, 2048), 'T_w4_things', 'w4')
