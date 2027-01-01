#!/usr/bin/env python3
"""Draws every 2D artwork of the props: palette, grunge detail, print atlas, emissive atlas, posters. 100% original designs.
usage: make_prints.py [all|palette|prints|emi|posters]   -> game/Assets/Art/Props/Textures + prints_uv.json"""
import json, os, sys, math, random
import numpy as np
from PIL import Image, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from mats import PAL, PAL_N, grad
from pdraw import Cv, peeky, age, hx
from posters import photo
OUT = os.path.join(HERE, '..', '..', '..', 'game/Assets/Art/Props/Textures'); os.makedirs(OUT, exist_ok=True)

def palette():
    n = 1024; c = n // PAL_N; im = np.zeros((n, n, 3), np.uint8) + 128
    for i, h in enumerate(PAL.values()):
        x, y = i % PAL_N * c, i // PAL_N * c
        for j in range(c): im[y + j, x:x + c] = grad(h, 1 - min(1, max(0, (j / (c - 1) - .12) / .76)))
    Image.fromarray(im).save(f'{OUT}/T_props_palette.png', optimize=True)
def detail():
    """Tiling grunge: R = smoothness variation (0.5 neutral), G = dirt mask, B = fine scratches. For UV1 (metres)."""
    r = np.random.default_rng(3); n = 1024
    def noise(k):
        g = r.random((k, k)); g = np.pad(g, ((0, 4), (0, 4)), 'wrap'); im = Image.fromarray((g * 255).astype(np.uint8)).resize((int(n * (k + 4) / k),) * 2, Image.BICUBIC); return np.asarray(im, np.float32)[:n, :n] / 255
    base = sum(noise(k) * w for k, w in ((4, .3), (9, .25), (22, .2), (60, .15), (160, .1)))
    sc = Cv(n, n, '000000', 1); rnd = random.Random(5)
    for _ in range(420):
        x, y, a, L = rnd.random() * n, rnd.random() * n, rnd.random() * math.pi, rnd.uniform(15, 140); v = rnd.randint(40, 200); c = '%02X%02X%02X' % (v, v, v)
        for ox in (-n, 0, n):
            for oy in (-n, 0, n): sc.line([(x + ox, y + oy), (x + ox + L * math.cos(a), y + oy + L * math.sin(a))], c, 1)
    s = np.asarray(sc.im.convert('L').filter(ImageFilter.GaussianBlur(.6)), np.float32) / 255
    R = np.clip(.5 + (base - base.mean()) * 1.5 - s * .28, 0, 1); G = np.clip((noise(6) * .5 + noise(26) * .5 - .5) * 3, 0, 1)
    Image.fromarray((np.dstack([R, G, s]) * 255).astype(np.uint8)).save(f'{OUT}/T_props_detail.png', optimize=True)

# ------------------------------------------------------------------ brand helpers
YEL, RED, NAVY, CRM = 'F6C62A', 'D5322A', '1C2B57', 'FBF1D8'
def logo_mall(c, x, y, s, col='FFFFFF', col2=YEL):
    c.txt(x, y, 'Merryfield', s, col, 'serifit', ow=s * .05, oc=NAVY, sh=(s * .05, s * .06), shc=NAVY); c.txt(x + s * 1.3, y + s * .62, 'M A L L', s * .3, col2, 'bold')
    for k in range(5): a = -math.pi / 2 + (k - 2) * .45; c.ell(x - s * 2.15 + math.cos(a) * s * .2, y - s * .42 + math.sin(a) * s * .2, s * .09, s * .09, col2)
    c.ell(x - s * 2.15, y - s * .38, s * .08, s * .08, 'EE7A24')
def logo_toys(c, x, y, s):
    cols = [RED, 'EE7A24', YEL, '3BA24E', '2963C5', '6F43AF', 'D63680', 'EE7A24', RED, YEL, '3BA24E', '2963C5']; t = 'TOY KINGDOM'; X = x - s * 3.3
    for i, ch in enumerate(t):
        if ch != ' ': c.txt(X, y + math.sin(i * 1.3) * s * .06, ch, s, cols[i], 'black', ow=s * .07, oc='FFFFFF', sh=(s * .04, s * .07), shc=NAVY, rot=[6, -5, 3, 0, -6, 5, -3, 6, -4, 4, -6][i])
        X += s * .66
def logo_volt(c, x, y, s, col='FFFFFF'):
    c.txt(x, y, 'VOLTHOUSE', s, col, 'blackit', sp=s * .02); c.poly([(x - s * 3.3, y - s * .5), (x - s * 3.0, y - s * .5), (x - s * 3.12, y - s * .08), (x - s * 2.9, y - s * .08), (x - s * 3.35, y + s * .55), (x - s * 3.2, y + s * .08), (x - s * 3.42, y + s * .08)], YEL)
BRANDS = dict(burger=("Big Smile Burgers", 'BURGERS & SHAKES', 'C8281F', YEL), noodle=('Lucky Noodle', 'HOT BOWLS · FAST', '0F6B66', 'FFE9C2'), pizza=('Slice of Life', 'PIZZA BY THE SLICE', '1F5B34', 'FFFFFF'), cone=('Dairy Good', 'SOFT SERVE & SUNDAES', 'E0709C', 'FFFFFF'))
def brand_icon(c, b, x, y, s):
    if b == 'burger':
        c.d.pieslice(c._b((x - s, y - s, x + s, y + s * .7)), 180, 360, fill=hx('CF8B3F')); c.rect(x - s * 1.05, y - s * .15, s * 2.1, s * .2, '76B63E', s * .1); c.rect(x - s, y + s * .02, s * 2, s * .28, '4F2C1B', s * .1); c.poly([(x - s * .8, y + s * .02), (x + s * .5, y + s * .02), (x + s * .1, y + s * .32)], 'F8BC3A'); c.rect(x - s, y + s * .3, s * 2, s * .35, 'CF8B3F', s * .16)
        for i in range(5): c.ell(x - s * .6 + i * s * .3, y - s * (.45 + .12 * (i % 2)), s * .06, s * .035, 'FFF0C8')
    elif b == 'noodle':
        for i in range(9): c.line([(x - s * .8 + i * s * .2 + math.sin(t * .7 + i) * s * .06, y - t * s * .045) for t in range(16)], 'F3D98A', s * .09)
        c.d.pieslice(c._b((x - s, y - s, x + s, y + s)), 0, 180, fill=hx('D5322A')); c.rect(x - s * 1.06, y - s * .1, s * 2.12, s * .2, 'FFFFFF', s * .1); c.line([(x + s * .1, y - s * .1), (x + s * 1.0, y - s * 1.1)], '8A5A33', s * .08); c.line([(x + s * .3, y - s * .1), (x + s * 1.2, y - s * 1.0)], '8A5A33', s * .08)
    elif b == 'pizza':
        c.poly([(x - s * .8, y - s * .7), (x + s * .8, y - s * .7), (x, y + s)], 'F8BC3A'); c.rect(x - s * .95, y - s * .95, s * 1.9, s * .36, 'C07A36', s * .18)
        for px, py in ((-.3, -.3), (.3, -.35), (0, .2), (-.02, -.05 + .0)): c.ell(x + px * s, y + py * s, s * .15, s * .15, 'C22A22')
    else:
        c.poly([(x - s * .5, y), (x + s * .5, y), (x, y + s * 1.1)], 'D89B54')
        for r, yy in ((.62, -.05), (.5, -.35), (.36, -.62)): c.ell(x, y + yy * s, r * s, s * .26, 'FFF6E8')
        c.ell(x, y - s * .92, s * .13, s * .13, 'D5322A')
def toybox(kind):
    c = Cv(256, 336, YEL); 
    if kind == 1: c.rays(128, 150, 14, 'FFD95E'); peeky(c, 128, 142, 42, wave=True, rec=False); c.txt(128, 32, 'PEEKY', 50, 'FFFFFF', 'blackit', ow=4, oc=RED, sh=(3, 4), shc='5E1210', rot=3); c.rect(0, 296, 256, 40, RED); c.txt(128, 316, 'HE LOVES IT WHEN YOU LOOK!', 15, 'FFFFFF', 'bold')
    if kind == 2:
        c.grad('123A7A', '5DBBE6'); c.dots(0, 180, 256, 160, 12, 4, 'FFFFFF', .9)
        c.rect(78, 120, 100, 90, 'C2C4C8', 14, '303138', 4); c.rect(92, 84, 72, 48, 'D5322A', 12, '303138', 4); c.ell(112, 108, 10, 10, YEL); c.ell(144, 108, 10, 10, YEL); c.rect(100, 140, 56, 34, '17171B', 6); c.rect(108, 148, 16, 18, '3BA24E', 3); c.rect(130, 148, 16, 18, 'EE7A24', 3); c.rect(50, 130, 24, 70, '85868C', 10, '303138', 4); c.rect(182, 130, 24, 70, '85868C', 10, '303138', 4); c.rect(88, 210, 30, 52, '85868C', 6, '303138', 4); c.rect(138, 210, 30, 52, '85868C', 6, '303138', 4)
        c.txt(128, 44, 'ROBO-BUD', 46, YEL, 'black', ow=4, oc=NAVY, sh=(3, 4), shc='000000', fit=235); c.txt(128, 312, 'WALKS! BEEPS! NEVER SLEEPS!', 15, 'FFFFFF', 'bold')
    if kind == 3:
        c.grad('EE7A24', RED); c.stripes(0, 170, 256, 60, 8, 'FFFFFF', 30); c.poly([(30, 200), (60, 160), (110, 140), (170, 142), (230, 180), (236, 210), (30, 214)], '2963C5'); c.poly([(100, 146), (120, 118), (158, 120), (176, 146)], 'BFE6FA'); c.ell(74, 212, 24, 24, '17171B'); c.ell(74, 212, 12, 12, 'C2C4C8'); c.ell(192, 212, 24, 24, '17171B'); c.ell(192, 212, 12, 12, 'C2C4C8'); c.txt(128, 52, 'TURBO TRAX', 44, 'FFFFFF', 'blackit', ow=4, oc='17171B', skew=-.1, fit=236); c.txt(128, 296, '32 PIECES · AGES 5+', 18, YEL, 'bold')
    if kind == 4:
        c.grad('F7C9DB', 'F088AF')
        for i in range(14): c.star(random.Random(i).random() * 256, random.Random(i + 50).random() * 336, 9, 4, 5, 'FFFFFF')
        c.txt(128, 36, 'LITTLE', 34, 'FFFFFF', 'serifit', ow=3, oc='D63680'); c.txt(128, 76, 'ECHO', 58, 'FFFFFF', 'serifit', ow=4, oc='D63680', sp=2); c.rect(40, 112, 176, 160, 'FFF6EC', 16, 'D63680', 4); c.txt(128, 294, 'SHE SAYS WHAT YOU SAY!', 16, 'A02060', 'bold'); c.txt(128, 316, 'press my tummy & talk', 14, 'FFFFFF', 'bold')
    if kind == 5:
        c.grad('3BA24E', '1D5637'); c.txt(128, 50, 'BIG BLOX', 50, 'FFFFFF', 'black', ow=4, oc='123A24', fit=230)
        for i, (x, y, q) in enumerate(((60, 220, RED), (120, 220, '2963C5'), (180, 220, YEL), (90, 160, 'EE7A24'), (150, 160, 'D63680'), (120, 100, '5DBBE6'))): c.rect(x - 28, y - 28, 56, 56, q, 8, '17171B', 3); c.txt(x, y, 'WATCH!'[i], 34, 'FFFFFF')
        c.txt(128, 300, '60 PIECES', 24, YEL, 'bold')
    if kind == 6:
        c.grad('4A2454', '17171B'); rnd = random.Random(4)
        for _ in range(60): c.ell(rnd.random() * 256, rnd.random() * 336, 1.4, 1.4, 'FFFFFF')
        c.ell(128, 180, 66, 66, '8AD2B4'); c.ell(104, 158, 12, 12, '5CA88A'); c.ell(150, 200, 18, 18, '5CA88A'); c.ell(128, 180, 104, 22, None, YEL, 7); c.txt(128, 48, 'MOON\nMARBLES', 38, YEL, 'black', ow=4, oc='4A2454', fit=220); c.txt(128, 304, 'GLOW IN THE DARK', 20, '8AD2B4', 'bold')
    return age(c.done(), .12, kind, False)

PR, EM = {}, {}
def R(d, name, im, src=None): d[name] = im.done() if isinstance(im, Cv) else im
def prints():
    for i in range(1, 7): PR[f'toybox_{i}'] = toybox(i)
    for i in range(1, 9):
        c = Cv(128, 128, 'FBF3DA'); c.rect(6, 6, 116, 116, None, 10, 'B88A3E', 5); c.txt(64, 62, str(i), 92, '1C2B57', 'serif'); PR[f'num_{i}'] = age(c.done(), .5, i, False)
    for i in range(1, 8):
        c = Cv(256, 128, 'F6F1E2'); c.rect(0, 0, 256, 30, ['D5322A', 'EE7A24', 'F4A321', '3BA24E', '2963C5', '6F43AF', '17171B'][i - 1]); c.txt(128, 15, 'MERRYFIELD PROMOTIONS', 15, 'FFFFFF', 'bold'); c.txt(14, 62, 'The Living Window', 26, '1E2A60', 'hand', 'lm'); c.txt(14, 98, ['OPENING DAY', 'HOUR 9: HIGHLIGHTS', 'SIGN-UPS', 'MASCOT TRYOUT', 'LITTLE ECHO: DEMO', 'HOUR 19: RAW', 'PEEKY CAM'][i - 1], 25, 'B02020' if i in (6, 7) else '1E2A60', 'mono', 'lm', fit=172); c.txt(242, 98, "'96", 30, 'B02020', 'hand', 'rm'); PR[f'vhs_{i}'] = age(c.done(), .5, i, False)
    for i, (t, q) in enumerate((('XMAS 94', '2963C5'), ('SECURITY 3', '303138'), ('PEEKY AD MASTER', 'DB9E1B'), ('do not erase', 'B02020'))):
        c = Cv(256, 128, 'F1ECDD'); c.rect(0, 0, 256, 24, q); c.txt(128, 74, t, 32, '26262C', 'hand', fit=230); PR[f'vhsg_{i+1}'] = age(c.done(), .6, i + 9, False)
    # shop + sale signage: the reds have hung in the light for months and are brick now
    OLDRED = 'A0483C'
    for n, t, b, fg in (('sale_70', '70% OFF', OLDRED, 'FFFFFF'), ('sale_all', 'EVERYTHING\nMUST GO!', 'D2B466', 'B31B17'), ('sale_close', 'CLOSING\nFOREVER', '17171B', YEL), ('sale_last', 'LAST DAY', OLDRED, 'E3C983')):
        c = Cv(384, 224, b); c.rect(8, 8, 368, 208, None, 8, fg, 6); c.txt(192, 112, t, 78, fg, 'blackit', fit=330, lh=.95); PR[n] = age(c.done(), .3, 3, False)
    c = Cv(96, 144, 'FFFFFF'); c.rect(0, 0, 96, 40, RED); c.txt(48, 20, 'SALE', 26, 'FFFFFF', 'blackit'); c.txt(48, 76, '$9', 52, '17171B'); c.txt(48, 118, 'was $39', 16, '85868C', 'bold'); c.line([(18, 118), (78, 118)], RED, 2); R(PR, 'pricetag', c)
    c = Cv(512, 128, 'EFE8DA'); c.txt(256, 50, "Bellamy's", 80, '5E1A2B', 'serifit'); c.txt(256, 113, 'FINE CLOTHING · SINCE 1958', 17, '5E1A2B', 'bold', sp=3); R(PR, 'sign_bellamys', c)
    c = Cv(512, 96, NAVY); logo_volt(c, 266, 48, 62); R(PR, 'sign_volt', c)
    c = Cv(512, 96, '2A6CB0'); logo_toys(c, 262, 48, 62); R(PR, 'sign_toys', c)
    c = Cv(256, 512, YEL); c.poly([(128, 40), (228, 210), (28, 210)], 'FFFFFF'); c.poly([(128, 60), (212, 200), (44, 200)], '17171B'); c.ell(138, 104, 12, 12, 'FFFFFF'); c.line([(134, 120), (118, 150), (146, 166), (168, 190)], 'FFFFFF', 13); c.line([(120, 150), (84, 176)], 'FFFFFF', 12); c.line([(134, 126), (170, 132)], 'FFFFFF', 9); c.txt(128, 268, 'CAUTION', 50, '17171B'); c.txt(128, 348, 'WET\nFLOOR', 60, '17171B', lh=.95); c.txt(128, 462, 'CUIDADO', 30, '17171B', 'bold'); PR['wetfloor'] = age(c.done(), .25, 5, False)
    # tech
    def keys(rows, w, h, bg, kc, tc, labels=None):
        c = Cv(w, h, bg); n = len(rows); kh = (h - 12) / n
        for j, r in enumerate(rows):
            tot = sum(k[1] if isinstance(k, tuple) else 1 for k in r); kw = (w - 12) / tot; x = 6
            for k in r:
                l, q = k if isinstance(k, tuple) else (k, 1); c.rect(x + 1.5, 6 + j * kh + 1.5, kw * q - 3, kh - 3, kc, 4); c.txt(x + kw * q / 2, 6 + j * kh + kh / 2, l, min(kh * .5, 18), tc, 'bold', fit=kw * q * .8) if l else None; x += kw * q
        return c.done()
    KB = [[('`', 1)] + list('1234567890-=') + [('back', 1.8)], [('tab', 1.4)] + list('QWERTYUIOP[]') + [('\\', 1.4)], [('caps', 1.7)] + list("ASDFGHJKL;'") + [('enter', 2.1)], [('shift', 2.2)] + list('ZXCVBNM,./') + [('shift', 2.6)], [('ctrl', 1.3), ('fn', 1.2), ('alt', 1.3), ('', 6.4), ('alt', 1.2), ('ctrl', 1.2), ('<', 1), ('>', 1)]]
    PR['keys_dark'] = keys(KB, 512, 180, '1B1B20', '303138', 'D8D8DC'); PR['keys_beige'] = keys(KB, 512, 180, 'B8AE97', 'E4DBC6', '4A463E')
    PR['keypad'] = keys([list('123'), list('456'), list('789'), ['*', '0', '#']], 192, 256, '26272D', 'D9D9D2', '17171B'); PR['register_keys'] = keys([['7', '8', '9', ('VOID', 1.6)], ['4', '5', '6', ('%', 1.6)], ['1', '2', '3', ('NO SALE', 1.6)], ['0', '00', '.', ('TOTAL', 1.6)]], 288, 200, '34353B', 'E9E4D6', '17171B')
    c = Cv(512, 144, 'D9D5CB'); 
    for i, q in enumerate(('17171B', '17171B', '17171B')): c.rect(16 + i * 60, 40, 48, 26, q, 3); c.txt(40 + i * 60, 82, ['PLAY', 'STOP', 'REC'][i], 14, '303138', 'bold')
    c.ell(160, 53, 6, 6, RED); c.rect(210, 28, 150, 56, '101214', 4); c.txt(285, 56, '--:--', 34, '46F0C0', 'mono'); c.txt(440, 40, 'HI-FI', 26, '303138', 'blackit'); c.txt(440, 74, '4 HEAD VCR', 14, '303138', 'bold'); 
    for i in range(6): c.ell(395 + i * 18, 112, 6, 6, '303138')
    R(PR, 'vcr_panel', c)
    # mall map
    c = Cv(512, 768, 'F3EEE4'); c.rect(0, 0, 512, 110, '1B9C97'); logo_mall(c, 250, 48, 58); c.txt(256, 136, 'YOU ARE HERE', 26, RED, 'black')
    for lv, y0, rooms in (('GROUND FLOOR', 170, ((0, 0, 170, 70, "Bellamy's", 'E8A7B8'), (172, 0, 156, 70, 'Toy Kingdom', 'F8D060'), (330, 0, 150, 70, 'VoltHouse', '8FC1EA'), (0, 72, 480, 90, 'ATRIUM', 'FFFFFF'), (0, 164, 108, 60, 'Coffee', 'C9A07A'), (110, 164, 76, 60, 'CLOSED', 'CFCFCF'), (188, 164, 108, 84, 'ENTRANCE', 'A9DDB8'), (298, 164, 76, 60, 'WC', 'C9D6EA'), (376, 164, 104, 60, 'CLOSED', 'CFCFCF'))), ('UPPER FLOOR', 460, ((0, 0, 170, 70, 'Cinema', 'C6A6E0'), (172, 0, 156, 70, "Peeky's Playhouse", 'F8D060'), (330, 0, 150, 70, 'Arcade', 'F19AC6'), (0, 72, 480, 90, 'GALLERY', 'FFFFFF'), (0, 164, 218, 76, 'Food Court', 'F4A968'), (220, 164, 78, 60, 'STAFF', 'CFCFCF')))):
        c.txt(16, y0, lv, 20, NAVY, 'black', 'lm')
        for x, y, w, h, t, q in rooms: c.rect(16 + x, y0 + 16 + y, w - 2, h - 2, q, 5, '6B6B70', 1.5); c.txt(16 + x + w / 2, y0 + 16 + y + h / 2, t, 17, '26262C', 'bold', fit=w - 10)
    c.ell(268, 310, 11, 11, RED, 'FFFFFF', 3); c.txt(256, 738, 'Smile! You\'re at Merryfield!', 24, '1B9C97', 'serifit'); R(PR, 'map', c)
    # food packaging
    c = Cv(256, 256, 'FFFFFF'); c.stripes(0, 0, 256, 256, 8, RED); R(PR, 'popcorn_stripes', c)
    c = Cv(256, 256, RED); c.stripes(0, 0, 256, 256, 8, 'FFFFFF'); c.rect(30, 74, 196, 108, YEL, 54, '8E1210', 5); c.txt(128, 128, 'POPCORN', 44, RED, 'blackit', ow=2, oc='FFFFFF', fit=176); R(PR, 'popcorn_box', c)
    for b, (nm, sub, bg, fg) in BRANDS.items():
        c = Cv(192, 192, bg); brand_icon(c, b, 96, 74, 40); c.txt(96, 156, nm, 34, fg, 'serifit', fit=172); R(PR, f'pack_{b}', c)
    c = Cv(256, 256, 'F3EEE4'); c.ell(128, 128, 100, 100, '1B9C97'); c.txt(128, 102, 'Bean', 66, 'FFFFFF', 'serifit'); c.txt(128, 158, 'THERE', 40, 'FFFFFF', 'black', sp=4); R(PR, 'coffee_logo', c)
    c = Cv(512, 320, 'F4EFE2'); c.stripes(0, 0, 512, 24, 32, RED); c.stripes(0, 296, 512, 24, 32, RED); brand_icon(c, 'burger', 90, 150, 50); c.txt(330, 90, 'THE MERRYFIELD MONSTER', 44, RED, 'blackit', fit=330); c.para(180, 130, 'Eat the whole 5 lb burger in 30 minutes and it is FREE. Nobody has asked for seconds.', 21, 310, '303138', 'bold'); c.txt(256, 262, 'word search · maze · colour me!', 20, '85868C', 'hand'); R(PR, 'tray_paper', c)
    # arcade side art / control panels
    for n, a, b2, fn in (('arc_side_1', '1C2B57', '6F43AF', 0), ('arc_side_2', '0E5A56', '5DBBE6', 1), ('arc_side_3', '8E1F22', 'EE7A24', 2)):
        c = Cv(256, 512, a); c.grad(a, b2); 
        if fn == 0:
            for i, (x, y, q) in enumerate(((60, 380, RED), (110, 380, YEL), (160, 380, '3BA24E'), (110, 330, '5DBBE6'), (160, 330, 'D63680'), (160, 280, 'EE7A24'), (60, 430, '3BA24E'), (110, 430, 'D63680'), (160, 430, YEL), (210, 430, RED))): c.rect(x - 24, y - 24, 48, 48, q, 6, 'FFFFFF', 3)
            c.txt(128, 130, 'BLOCK\nPANIC', 68, YEL, 'blackit', ow=5, oc='17171B', rot=8, fit=230)
        elif fn == 1:
            c.rays(128, 330, 12, '1B9C97'); c.ell(128, 350, 78, 86, '6A4025'); c.ell(128, 390, 50, 40, 'E3AC84'); c.ell(100, 322, 16, 18, 'FFFFFF'); c.ell(156, 322, 16, 18, 'FFFFFF'); c.ell(103, 325, 7, 8, '17171B'); c.ell(153, 325, 7, 8, '17171B'); c.ell(128, 360, 16, 12, 'F088AF'); c.star(200, 250, 40, 16, 5, YEL); c.txt(128, 120, 'STAR\nMOLE', 72, 'FFFFFF', 'blackit', ow=5, oc=NAVY, rot=-6, fit=230)
        else:
            c.stripes(0, 300, 256, 212, 6, '17171B', 120); c.ell(128, 330, 62, 66, 'E8E4DC'); c.ell(128, 340, 50, 54, 'E3AC84'); c.rect(74, 316, 108, 26, '17171B', 12); c.ell(104, 329, 18, 16, '5DBBE6'); c.ell(152, 329, 18, 16, '5DBBE6'); c.line([(108, 372), (150, 368)], '6A2018', 5); c.txt(128, 120, 'TURBO\nGRANNY', 60, 'FFFFFF', 'blackit', ow=5, oc='17171B', skew=-.15, fit=226)
        PR[n] = age(c.done(), .25, fn, False)
    c = Cv(512, 160, '17171B'); c.stripes(0, 0, 512, 160, 10, '26262C', 60); 
    for x, t in ((110, 'P1'), (366, 'P2')): c.ell(x - 40, 80, 34, 34, None, YEL, 3); c.txt(x - 40, 140, t, 18, YEL, 'bold')
    c.txt(256, 28, '1 COIN = 1 GO', 20, 'FFFFFF', 'bold'); R(PR, 'arc_panel', c)
    c = Cv(512, 512, '26262C'); c.d.rectangle(c._b((0, 0, 512, 512)), fill=hx('303138'))
    for x, y, q, a in ((256, 86, 'D63680', 0), (426, 256, '5DBBE6', 90), (256, 426, 'D63680', 180), (86, 256, '5DBBE6', 270)):
        c.rect(x - 76, y - 76, 152, 152, '17171B', 14, q, 6); L = [(0, -52), (52, 0), (22, 0), (22, 48), (-22, 48), (-22, 0), (-52, 0)]; ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a)); c.poly([(x + u * ca - v * sa, y + u * sa + v * ca) for u, v in L], q)
    c.rect(180, 180, 152, 152, '4A4B52', 14, 'C2C4C8', 4); c.txt(256, 256, 'STEP\nFEVER', 40, YEL, 'blackit')
    for x in (86, 426):
        for y in (86, 426): c.rect(x - 70, y - 70, 140, 140, '3A3B42', 12); c.star(x, y, 34, 14, 5, '55565E')
    R(PR, 'dance_pad', c)
    # labels / service
    c = Cv(256, 192, YEL); c.poly([(64, 24), (112, 108), (16, 108)], '17171B'); c.poly([(70, 42), (52, 74), (63, 74), (56, 98), (80, 64), (68, 64), (76, 42)], YEL); c.txt(182, 48, 'DANGER', 34, '17171B', fit=130); c.txt(182, 86, 'HIGH\nVOLTAGE', 24, '17171B', 'bold'); c.txt(128, 156, 'AUTHORIZED STAFF ONLY', 18, '17171B', 'bold'); PR['hazard_elec'] = age(c.done(), .5, 2, False)
    c = Cv(256, 192, 'F3EEE4'); c.rect(0, 0, 256, 46, RED); c.txt(128, 23, 'DIESEL ONLY', 28, 'FFFFFF'); c.para(16, 60, '1. Open fuel valve\n2. Prime pump x3\n3. Turn key, hold 4 s\n4. DO NOT refuel hot', 19, 230, '26262C', 'bold', 1.4); PR['gen_label'] = age(c.done(), .7, 4, False)
    c = Cv(192, 256, 'F3EEE4')
    for i, t in enumerate(('ATRIUM', 'SIGNS', 'SHOPS W', 'SHOPS E', 'CINEMA', 'ARCADE', 'DOORS', 'MUSIC')): c.rect(10, 10 + i * 30, 26, 22, NAVY, 3); c.txt(23, 21 + i * 30, str(i + 1), 15, 'FFFFFF', 'bold'); c.txt(46, 21 + i * 30, t, 17, '26262C', 'hand' if i in (6, 7) else 'bold', 'lm')
    PR['breaker_labels'] = age(c.done(), .7, 6, False)
    c = Cv(256, 128, 'C39A62'); c.txt(128, 40, 'FRAGILE', 48, '7E1B16', 'black'); c.txt(128, 86, 'MERRYFIELD DISPLAY DEPT.', 16, '3A2A20', 'mono', fit=230); c.txt(128, 108, 'FIGURE - FEMALE - SEATED', 15, '3A2A20', 'mono', fit=230); R(PR, 'stencil_fragile', c)
    c = Cv(128, 128, 'F3EEE4'); c.ell(64, 64, 60, 60, 'FFFFFF', '303138', 4)
    for i in range(9): a = math.radians(210 - i * 30) ; c.line([(64 + 50 * math.cos(a), 64 - 50 * math.sin(a)), (64 + 40 * math.cos(a), 64 - 40 * math.sin(a))], '17171B', 3)
    c.d.arc(c._b((18, 18, 110, 110)), -20, 30, fill=hx(RED), width=10); c.txt(64, 96, 'PSI', 15, '303138', 'bold'); R(PR, 'gauge', c)
    c = Cv(128, 128, 'FFFFFF'); c.ell(64, 64, 62, 62, 'FFFDF4', '17171B', 4)
    for i in range(12): a = math.pi / 6 * i; c.line([(64 + 54 * math.sin(a), 64 - 54 * math.cos(a)), (64 + 45 * math.sin(a), 64 - 45 * math.cos(a))], '17171B', 4 if i % 3 == 0 else 2)
    c.line([(64, 64), (64 + 26 * math.sin(3.67), 64 - 26 * math.cos(3.67))], '17171B', 6); c.line([(64, 64), (64 + 40 * math.sin(math.pi * 2 * 12 / 60), 64 - 40 * math.cos(math.pi * 2 * 12 / 60))], '17171B', 4); c.ell(64, 64, 5, 5, RED); R(PR, 'clock', c)
    # papers
    def note(w, h, bg, seed, fn, a=.6): c = Cv(w, h, bg); fn(c); return age(c.done(), a, seed)
    def lined(c):
        for i in range(3, 20): c.line([(0, i * 16), (c.w, i * 16)], 'B9CBE0', 1)
        c.line([(28, 0), (28, c.h)], 'E8A0A0', 1)
    # the ten notes of the beat sheet (9.3) + small story papers
    H, TY = 'hand', 'type'
    PR['note_1'] = note(224, 304, 'FBF6DC', 1, lambda c: (lined(c), c.txt(34, 40, 'BREAKERS.', 26, RED, 'hand', 'lm'), c.para(34, 62, "A: Bellamy's.\nB: Arcade.\nC: Cinema booth.\nAll three or the basement stairs stay locked. Don't ask me why.\n   - Walt, Maint.", 20, 182, '1E2A60', H, 1.5)))
    PR['note_2'] = note(224, 304, 'FDEFF4', 2, lambda c: (c.rays(112, 90, 16, 'F9D3E2'), c.txt(112, 40, 'LITTLE ECHO!', 30, 'D63680', 'serifit', fit=200), c.para(20, 76, 'She says whatever you whisper!\n\nHolds 3 messages.', 20, 186, '303138', 'bold', 1.4), c.txt(112, 268, 'Not a monitoring device.', 12, '85868C', 'bold')))
    PR['note_3'] = note(224, 304, 'FFF3A8', 3, lambda c: c.para(20, 50, "If the reel runs out, just let it.\n\nNobody's ever in here past nine.", 27, 186, '2A2A66', H, 1.35), .2)
    PR['note_4'] = note(224, 304, 'FFFFFF', 4, lambda c: (c.txt(112, 26, 'STOCK COUNT', 24, '17171B', 'mono'), [c.line([(14, 56 + i * 30), (210, 56 + i * 30)], 'B5B5B8', 1) for i in range(8)], [c.txt(20, 74 + i * 30, t, 22, RED if '61' in t else '1E2A60', H, 'lm') for i, t in enumerate(('60', 'Recount: 60', 'Recount: 61', 'Recount: 60'))], c.txt(112, 236, "I'm going home.", 26, '1E2A60', H, rot=5)))
    PR['note_5'] = note(224, 304, 'F6F2E6', 5, lambda c: (c.rect(0, 0, 224, 44, RED), c.txt(112, 15, 'THE LIVING WINDOW', 17, 'FFFFFF', 'black'), c.txt(112, 34, 'OFFICIAL RULES', 13, YEL, 'bold'), c.para(18, 62, "1. Don't move.\n2. Smile.\n3. If you need to\nstop, raise your hand.", 20, 196, '26262C', 'bold', 1.5), c.line([(14, 132), (150, 128)], '1E2A60', 3), c.line([(14, 162), (206, 158)], '1E2A60', 3), c.txt(118, 210, 'looks bad on camera', 22, '1E2A60', H, rot=5)))
    PR['note_6'] = note(224, 304, 'F6F2E6', 6, lambda c: (c.rect(0, 0, 224, 34, NAVY), c.txt(112, 17, 'CONTESTANTS', 17, 'FFFFFF', 'bold'), [(c.line([(14, 66 + i * 28), (210, 66 + i * 28)], '85868C', 1), c.txt(20, 54 + i * 28, f'{i+1}', 15, '17171B', 'bold', 'lm'), c.txt(44, 54 + i * 28, ['Dale R.', 'Kim O.', 'Trish', 'Marcus W.', 'Joanne', 'B. Pruitt', 'Nell', 'De'][i], 19, '1E2A60', H, 'lm')) for i in range(8)], c.poly([(76, 238), (90, 250), (84, 262), (100, 276), (224, 270), (224, 236)], '3A3B42')))
    PR['note_7'] = note(224, 304, 'EFE8D2', 7, lambda c: (c.txt(112, 24, 'STUDIO AUDIENCE', 18, '17171B', 'mono'), c.txt(112, 46, 'ROW A', 16, RED, 'mono'), [(c.line([(14, 84 + i * 32), (210, 84 + i * 32)], '85868C', 1), c.txt(20, 70 + i * 32, t, 21, ['1E2A60', 'B02020', '1E2A60', '26262C', '1E2A60', '1D5637'][i], H, 'lm')) for i, t in enumerate(('R. Kowalski', 'Deb (from Shoes!)', 'Tina M.', 'Big Walt', 'Marcy G.', 'Coach Phil'))]))
    PR['note_8'] = note(224, 304, 'FFFFFF', 8, lambda c: (c.txt(16, 26, 'PROMOTIONS / MEMO', 14, '17171B', 'mono', 'lm'), c.line([(14, 40), (210, 40)], '17171B', 2), c.para(16, 56, "Performer says the lenses fog up after twenty minutes and he can't see out.\n\nTold him it's a smile, not a window.", 17, 194, '26262C', TY, 1.5)))
    PR['note_9'] = note(224, 304, 'FFFFFF', 9, lambda c: (c.txt(112, 26, 'STAFF 1997', 20, '17171B', 'mono'), [c.txt(14, 58 + i * 24, t, 13, '26262C', 'mono', 'lm', fit=196) for i, t in enumerate(('NIGHT SECURITY: 1', 'JANITORIAL: 3', 'DISPLAY: eliminated', 'PROMOTIONS: eliminated', 'MASCOT: position eliminated', 'INFO DESK: 2'))], c.txt(150, 262, 'post in break room', 13, '85868C', 'mono')))
    PR['note_10'] = note(224, 304, 'FBFAF4', 10, lambda c: (c.txt(112, 34, 'Merryfield Mall', 22, '1D5637', 'serifit'), c.line([(30, 52), (194, 52)], '1D5637', 2), c.para(18, 70, 'We regret the event of the 14th. Audience response made it difficult for staff to determine when the performance had ended.', 16, 190, '26262C', 'serifr', 1.5), c.txt(208, 262, 'Merryfield Guest Relations', 14, '26262C', 'serifit', 'rm')))
    PR['postit'] = note(96, 96, 'FFF07A', 11, lambda c: (c.txt(48, 38, 'EAT.', 32, '2A2A66', H), c.txt(56, 70, '-Mom', 20, '2A2A66', H)), .1)
    for i in (7, 8): c = Cv(128, 80, 'FFFFFF'); c.rect(0, 0, 128, 26, RED); c.txt(64, 13, 'CONTESTANT', 14, 'FFFFFF', 'bold'); c.txt(64, 54, str(i), 48, NAVY, 'serif'); R(PR, f'name_tag_{i}', c)
    PR['tag_hold'] = note(64, 112, 'E3C48F', 12, lambda c: (c.ell(32, 14, 6, 6, '26262C'), c.txt(32, 52, 'HOLD', 22, RED, 'mono', fit=52), c.txt(32, 84, '6/14', 18, '1E2A60', H)), .3)
    PR['tag_foot'] = note(64, 112, 'E3C48F', 13, lambda c: (c.ell(32, 14, 6, 6, '26262C'), c.txt(32, 50, '1996', 20, '26262C', 'mono'), c.txt(32, 82, 'display', 16, '26262C', 'mono', fit=52)), .3)
    PR['card_linda'] = note(160, 208, 'FFE3EC', 14, lambda c: (c.rays(80, 90, 14, 'FFD0DF'), c.txt(80, 46, 'HAPPY\nLAST DAY', 26, 'D63680', 'serifit'), c.txt(80, 110, 'LINDA!', 40, RED, H, rot=-6), c.ell(80, 164, 22, 22, YEL), c.d.arc(c._b((68, 152, 92, 178)), 20, 160, fill=hx('17171B'), width=3)), .1)
    c = Cv(320, 416, 'EDE6D2'); c.txt(160, 34, 'The Merryfield Courier', 28, '17171B', 'serif'); c.line([(12, 56), (308, 56)], '17171B', 2); c.txt(160, 84, 'CONTEST ENDS EARLY', 26, '17171B', 'serif', fit=290); c.txt(160, 108, 'Crowd "thought it was part of the show"', 14, '303138', 'serifit'); c.rect(20, 126, 150, 110, '8F8A80'); c.rect(60, 146, 70, 86, 'C9C3B4'); c.ell(95, 166, 12, 14, '6B665C'); c.poly([(76, 232), (84, 184), (106, 184), (114, 232)], '6B665C')
    for i in range(26): c.line([(182 if i < 8 else 20, 132 + i * 14 if i < 8 else 250 + (i - 8) % 9 * 16), ((300 if i % 4 else 270) if i < 8 else 160, 132 + i * 14 if i < 8 else 250 + (i - 8) % 9 * 16)], '6B665C', 3) if i < 17 else c.line([(172, 250 + (i - 17) * 16), (300, 250 + (i - 17) * 16)], '6B665C', 3)
    PR['newspaper'] = age(c.done(), .8, 8)
    for i, (n, t, q) in enumerate((('keycard_a', 'STAFF', '2963C5'), ('keycard_b', 'SECURITY', RED), ('keycard_c', 'MAINTENANCE', 'EE7A24'))):
        c = Cv(192, 128, 'F6F4EE'); c.rect(0, 0, 192, 34, q); c.txt(96, 17, 'MERRYFIELD MALL', 17, 'FFFFFF', 'bold'); c.rect(12, 46, 48, 58, 'C2C4C8', 4); c.ell(36, 66, 11, 12, '85868C'); c.ell(36, 98, 20, 18, '85868C'); c.txt(70, 62, t, 22, q, 'black', 'lm', fit=112); c.txt(70, 88, f'ID 00{i+4}7', 16, '303138', 'mono', 'lm'); c.rect(0, 112, 192, 16, '26262C'); R(PR, n, c)
    c = Cv(96, 192, '17171B'); c.rect(0, 0, 96, 60, 'C8963C'); c.txt(48, 118, 'EVERVOLT', 20, 'FFFFFF', 'black', rot=90); R(PR, 'battery', c)
    # photos, misc
    c = Cv(192, 240, 'FFFFFF'); c.grad('8FC1EA', 'BFDCA0', 12, 12, 168, 168); c.ell(72, 104, 22, 24, 'E3AC84'); c.rect(46, 124, 52, 60, RED, 16); c.ell(120, 92, 23, 26, 'E3AC84'); c.ell(120, 76, 27, 18, '5A3A24'); c.rect(92, 116, 58, 70, '46648F', 18); c.ell(72, 86, 23, 12, '3A2A20'); c.rect(12, 180, 168, 60, 'FFFFFF'); c.txt(96, 210, "06/14  (he never blinks)", 18, '303138', 'hand'); PR['photo_mom'] = age(c.done(), .2, 5, False)
    c = Cv(128, 384, '17171B')
    for i in range(4):
        c.rect(10, 10 + i * 93, 108, 85, ['3E86C8', '3E86C8', '3E86C8', '1C2B57'][i]); c.ell(54, 52 + i * 93, 19, 22, 'E3AC84'); c.rect(28, 72 + i * 93, 54, 23, RED, 8); c.ell(54, 34 + i * 93, 20, 9, '3A2A20')
        c.ell(48, 50 + i * 93, 2.5, 3, '17171B'); c.ell(61, 50 + i * 93, 2.5, 3, '17171B'); c.d.arc(c._b((46, 52 + i * 93, 62, 66 + i * 93)), 10, 170, fill=hx('6A2018'), width=4)
        if i >= 2: c.ell(98, 40 + i * 93, 16 + i, 20 + i * 2, 'EDB224'); c.ell(94, 36 + i * 93, 5, 5, '17171B'); c.ell(104, 36 + i * 93, 5, 5, '17171B')
        c.rect(118, 0, 10, 384, '17171B')
    R(PR, 'photo_strip', c)
    c = Cv(512, 128, '3A2A20'); x = 4; rnd = random.Random(2); cl = [RED, NAVY, '1D5637', 'DB9E1B', '5E1A2B', '46648F', 'EFE3CB', '4A2454', '1B9C97', '303138']
    while x < 505: w = rnd.randint(16, 34); q = rnd.choice(cl); h = rnd.randint(98, 124); c.rect(x, 128 - h, w, h, q, 2); c.rect(x, 128 - h + 12, w, 5, 'E9D4A0'); c.rect(x + w / 2 - 2, 128 - h + 34, 4, h - 60, 'E9D4A0'); x += w + 1
    R(PR, 'books', c)
    c = Cv(512, 128, '1B1B20'); x = 3; i = 0
    while x < 508: c.rect(x, 6, 23, 120, ['26262C', '303138', '3A3B42'][i % 3], 2); c.rect(x + 3, 26, 17, 70, ['F6F1E2', 'F1ECDD', 'FFE58A', 'F6F1E2', 'F3C4C4'][rnd.randint(0, 4)]); c.txt(x + 11, 61, rnd.choice(['XMAS 93', 'SEC 04', 'ADS', 'SHOW 12', 'LW 96', 'PARADE', 'SEC 11', '???']), 12, '26262C', 'hand', rot=90); x += 25; i += 1
    R(PR, 'vhs_spines', c)
    for i, (t, q, q2) in enumerate((('HOLLOW LIFE', 'D63680', 'FFFFFF'), ('GLOW', '5DBBE6', NAVY), ('RIG MONTHLY', '17171B', YEL))):
        c = Cv(160, 208, q); c.grad(q, 'F3EEE4'); c.ell(80, 118, 32, 38, 'E3AC84'); c.ell(80, 88, 38, 26, ['3A2A20', 'C8963C', '17171B'][i]); c.rect(36, 154, 88, 60, ['1C2B57', 'D5322A', '303138'][i], 24); c.txt(80, 28, t, 32, q2, 'black', fit=146); R(PR, f'mag_{i+1}', c)
    c = Cv(256, 256, 'F3EEE4'); c.rect(0, 0, 256, 64, 'D5322A'); c.txt(128, 32, 'JUNE', 34, 'FFFFFF')
    for i in range(30): x, y = 22 + (i + 2) % 7 * 35, 88 + (i + 2) // 7 * 34; c.txt(x, y, str(i + 1), 17, '303138', 'bold'); (c.line([(x - 11, y - 11), (x + 11, y + 11)], RED, 3)) if i < 13 else None; c.ell(x, y, 15, 15, None, RED, 3) if i == 13 else None
    PR['calendar'] = age(c.done(), .3, 3, False)
    c = Cv(256, 336, 'F6E27A'); c.grad('F6C62A', 'EE7A24'); c.txt(128, 44, 'SUGAR', 54, 'FFFFFF', 'black', ow=4, oc=RED); c.txt(128, 92, 'RINGS', 54, 'FFFFFF', 'black', ow=4, oc=RED)
    for i in range(16): c.ell(34 + (i % 5) * 47 + (i // 5 % 2) * 14 - 8, 150 + (i // 5) * 48, 19, 19, None, [RED, '3BA24E', '2963C5', 'F088AF'][i % 4], 9)
    R(PR, 'cereal', c)
    c = Cv(512, 512, '2963C5'); rnd = random.Random(9)
    for i in range(70):
        x, y, q = rnd.random() * 512, rnd.random() * 512, [YEL, RED, '3BA24E', 'F088AF', '5DBBE6'][i % 5]
        [lambda: c.star(x, y, 26, 11, 5, q, rnd.random() * 6), lambda: c.ell(x, y, 15, 15, None, q, 6), lambda: c.line([(x + k * 12, y + (k % 2) * 14) for k in range(5)], q, 6)][i % 3]()
    R(PR, 'rug_play', c)
    c = Cv(512, 256, RED); c.rect(14, 14, 484, 228, None, 20, YEL, 8); peeky(c, 108, 126, 46, bust=True, rec=False); c.txt(330, 84, "RIDE WITH\nPEEKY!", 58, 'FFFFFF', 'blackit', ow=4, oc='5E1210', fit=280, lh=.95); c.txt(330, 188, '50c · AGES 2 TO 6', 28, YEL, 'bold'); PR['ride_side'] = age(c.done(), .45, 4, False)
    c = Cv(384, 256, '5DBBE6'); c.txt(192, 60, 'ZOOMIES', 72, 'FFFFFF', 'blackit', ow=5, oc=NAVY, skew=-.12); c.txt(192, 128, 'Rent-a-Ride', 40, YEL, 'serifit', ow=3, oc=NAVY); c.txt(192, 200, '10 min · $5 · no racing\n(we mean it)', 24, NAVY, 'bold'); R(PR, 'zoomies', c)
    c = Cv(256, 384, 'F3EEE4'); c.rect(0, 0, 256, 60, RED); c.txt(128, 30, '4 POSES · $3', 30, 'FFFFFF'); [c.rect(24, 76 + i * 72, 60, 64, '3E86C8', 6) for i in range(4)]; c.para(98, 84, '1. Pay\n2. Sit\n3. Close the curtain\n4. Look at the red light\n5. Hold still', 22, 150, '26262C', 'bold', 1.75); R(PR, 'booth_panel', c)
    c = Cv(512, 128, '2E7D4F'); c.txt(256, 64, 'PUSH TO OPEN · ALARM WILL SOUND', 26, 'FFFFFF', 'black'); R(PR, 'push_bar', c)
    c = Cv(512, 160, 'E8E4D8'); c.rect(8, 8, 496, 144, 'C8362F'); c.rect(14, 14, 484, 132, 'E8E4D8'); c.txt(256, 56, 'SHUTTER · HAND CRANK', 34, '1E2430', 'black'); c.txt(256, 108, 'turn slowly, it is older than you', 22, '1E2430', 'black'); R(PR, 'crank_label', c)
    c = Cv(768, 96, 'F6C62A'); c.txt(384, 48, 'HALL OF ALMOST', 60, 'C8362F', 'black'); R(PR, 'hall_sign', c)
    c = Cv(256, 320, 'FFFFFF'); c.txt(20, 26, 'MISSING PERSON REPORT', 17, '17171B', 'black', 'lm')
    for i in range(13): c.line([(18, 58 + i * 19), (238 if i % 3 else 190, 58 + i * 19)], 'B5B5B8', 2)
    c.txt(24, 50, 'Name: Daniel', 16, '1E2A60', 'hand', 'lm'); c.txt(176, 280, 'RECEIVED', 24, 'B02020', 'black', rot=12); R(PR, 'police_form', c)
    c = Cv(256, 320, 'FFFFFF'); c.rect(0, 0, 256, 40, '7FA6C9'); c.txt(128, 20, 'ST. AGATHA GENERAL', 18, 'FFFFFF', 'bold')
    pts = [(10 + i * 3, 110 + (0 if i % 26 not in (10, 11, 12, 13) else [-8, 14, -44, 26][i % 26 - 10])) for i in range(79)]; c.line(pts, 'D5322A', 2.5); [c.line([(18, 170 + i * 18), (238, 170 + i * 18)], 'C9D3DE', 2) for i in range(8)]; R(PR, 'medchart', c)
    c = Cv(384, 256, 'E3D3AE'); rnd = random.Random(12)
    for i in range(9): x, y = 16 + i % 5 * 73, 18 + i // 5 * 118; q = ['FFFFFF', 'FFF3A8', 'F9C8D6', 'BFE6FA'][i % 4]; c.rect(x, y, 60, 84, q); c.ell(x + 30, y + 5, 4, 4, RED); [c.line([(x + 8, y + 24 + k * 12), (x + (52 if k % 2 else 44), y + 24 + k * 12)], '85868C', 2) for k in range(5)]
    c.line([(46, 24), (195, 150), (268, 24), (340, 150)], RED, 2); R(PR, 'corkboard', c)
    c = Cv(256, 256, 'F3EEE4'); [c.rect(i % 4 * 64, i // 4 * 64, 64, 64, 'C9D6DC') for i in range(16) if (i + i // 4) % 2]; R(PR, 'checker', c)
    c = Cv(256, 384, '9A6B3E'); 
    for i, (w, q) in enumerate(((60, '7E1B16'), (120, 'E3D3AE'), (100, '1C2B57'), (70, 'E3D3AE'), (30, 'DB9E1B'))): c.rect(128 - w * 1.05 - 2, 20 + i * 70, w * 2.1, 60, q, 4)
    c = Cv(256, 384, '5E1A2B'); c.rect(14, 14, 228, 356, None, 0, 'DB9E1B', 5); c.rect(28, 28, 200, 328, None, 0, 'E3D3AE', 2)
    for i in range(6): c.star(128, 50 + i * 57, 24, 12, 4, 'DB9E1B'); c.star(64, 78 + i * 50, 12, 6, 4, 'E3D3AE'); c.star(192, 78 + i * 50, 12, 6, 4, 'E3D3AE')
    PR['rug_persian'] = age(c.done(), .5, 5, False)
    c = Cv(256, 192, '1C2B57'); c.txt(128, 58, 'DannyIsHere', 38, 'FFFFFF', 'blackit', fit=230); c.ell(128, 112, 26, 26, 'EE7A24'); c.ell(128, 106, 9, 10, 'FFFFFF'); c.d.pieslice(c._b((110, 114, 146, 146)), 180, 360, fill=hx('FFFFFF')); c.txt(128, 164, '312 strong!', 24, YEL, 'hand'); R(PR, 'danny_sticker', c)
    c = Cv(256, 96, 'F3EEE4'); c.txt(128, 34, 'SECURITY', 36, NAVY); c.txt(128, 70, 'PLEASE KNOCK. LOUDLY.', 17, '303138', 'bold'); R(PR, 'sign_security', c)
    c = Cv(256, 64, 'B88A3E'); c.txt(128, 32, 'THE LIVING WINDOW', 22, '3A2410', 'serif', fit=236); R(PR, 'plaque', c)
    c = Cv(256, 96, 'B88A3E'); c.txt(128, 32, 'PEEKY', 36, '3A2410', 'serif'); c.txt(128, 68, '"He sees the best in you." 1996', 15, '3A2410', 'serifit', fit=230); R(PR, 'plaque_peeky', c)

def emis():
    def E(n, w, h, bg, fn): c = Cv(w, h, bg); fn(c); EM[n] = c.done()
    for i, (t, a, b, q) in enumerate((('BLOCK PANIC', '2A1A78', 'D63680', YEL), ('STAR MOLE', '0F6B66', '5DBBE6', 'FFFFFF'), ('TURBO GRANNY', '8E1F22', 'F4A321', 'FFFFFF'))): E(f'marquee_{i+1}', 512, 144, a, lambda c: (c.grad(a, b), c.rays(256, 72, 16, a), c.txt(256, 70, t, 82, q, 'blackit', ow=6, oc='17171B', skew=-.1, fit=470)))
    def s1(c):
        for i, (x, y, q) in enumerate([(k % 8, 13 - k // 8, [RED, YEL, '3BA24E', '5DBBE6', 'D63680', 'EE7A24'][(k * 7) % 6]) for k in range(38) if k % 9 != 4] + [(3, 5, YEL), (4, 4, YEL), (4, 5, YEL), (5, 5, YEL), (4, 6, YEL)]): c.rect(24 + x * 20, 30 + y * 20, 19, 19, q, 3)
        c.rect(20, 26, 166, 288, None, 0, 'FFFFFF', 3); c.txt(222, 60, 'NEXT', 18, 'FFFFFF', 'mono'); c.txt(222, 160, 'SCORE\n007100', 18, YEL, 'mono'); c.txt(222, 260, 'LV 3', 20, '46F0C0', 'mono')
    E('arc_screen_1', 256, 336, '0A0620', s1)
    def s2(c):
        c.grad('0E1E3E', '1B6B8A'); [c.star(random.Random(i).random() * 256, random.Random(i + 9).random() * 180, 4, 2, 5, 'FFFFFF') for i in range(24)]; [c.ell(50 + (i % 3) * 78, 196 + (i // 3) * 74, 32, 17, '3A2A20') for i in range(6)]; [(c.ell(x, y - 16, 23, 27, '8A5A33'), c.ell(x - 8, y - 22, 4, 5, 'FFFFFF'), c.ell(x + 8, y - 22, 4, 5, 'FFFFFF'), c.ell(x, y - 10, 6, 5, 'F088AF')) for x, y in ((50, 196), (206, 270))]; c.txt(128, 36, 'WHACK THE STAR!', 24, YEL, 'mono', fit=230); c.txt(128, 318, 'INSERT COIN', 24, 'FF6A5A', 'mono')
    E('arc_screen_2', 256, 336, '000000', s2)
    def s3(c):
        c.grad('F08A3A', '6F43AF', 0, 0, 256, 170); c.grad('3A3B42', '17171B', 0, 170, 256, 166); [c.rect(126 - k, 176 + k * k * 9, 4 + 2 * k, 8 + k * 4, 'FFFFFF') for k in range(5)]; c.ell(128, 150, 40, 40, YEL); c.rect(88, 248, 80, 44, 'D63680', 12); c.ell(128, 244, 20, 22, 'E8E4DC'); c.rect(92, 280, 16, 20, '000000', 4); c.rect(148, 280, 16, 20, '000000', 4); c.txt(128, 30, '148 MPH', 32, 'FFFFFF', 'mono'); c.txt(200, 62, 'LAP 2/3', 16, YEL, 'mono')
    E('arc_screen_3', 256, 336, '000000', s3)
    E('dance_screen', 384, 288, '1A0838', lambda c: (c.grad('4A1690', '0A0420'), [c.poly([(60 + i * 88 + dx, 60 + (i * 53) % 150 + dy) for dx, dy in ((0, -28), (28, 0), (12, 0), (12, 26), (-12, 26), (-12, 0), (-28, 0))], [ 'FF5FB0', '5DE0FF', YEL, '7CFF9A'][i]) for i in range(4)], c.txt(192, 250, 'COMBO x40', 42, YEL, 'blackit', ow=3, oc='D63680')))
    E('dance_marquee', 512, 128, 'D63680', lambda c: (c.grad('D63680', '6F43AF'), c.dots(0, 0, 512, 128, 16, 5, 'F9A0D0', .8), c.txt(256, 62, 'STEP FEVER 96', 74, 'FFFFFF', 'blackit', ow=5, oc='2A0A50', fit=480)))
    E('claw_sign', 512, 128, YEL, lambda c: (c.rays(256, 64, 20, 'FFDD6A'), peeky(c, 62, 62, 34, bust=True, rec=False), c.txt(300, 62, "PEEKY'S PRIZE GRAB", 52, RED, 'blackit', ow=4, oc='FFFFFF', fit=370)))
    E('applause', 512, 160, '2A0806', lambda c: (c.rect(8, 8, 496, 144, 'E02418', 16, 'FFD9A0', 5), c.txt(256, 80, 'APPLAUSE', 100, 'FFF6E0', 'black', fit=450)))
    E('onair', 256, 96, 'E02418', lambda c: c.txt(128, 48, 'ON AIR', 60, 'FFFFFF'))
    for b, (nm, sub, bg, fg) in BRANDS.items():
        E(f'sign_{b}', 768, 176, bg, lambda c: (c.rect(6, 6, 756, 164, None, 20, fg, 5), brand_icon(c, b, 96, 88, 50), c.txt(440, 70, nm, 90, fg, 'serifit', ow=3, oc='17171B', sh=(4, 5), shc='17171B', fit=540), c.txt(440, 142, sub, 28, fg, 'bold', sp=3)))
    menus = dict(burger=[('The Smile', '4.99'), ('The Monster', '14.99'), ('Curly Fries', '2.99'), ('Shake', '3.49')], noodle=[('Slurp Bowl', '6.99'), ('Big Slurp', '8.49'), ('Dumplings', '4.25'), ('Iced Tea', '1.99')], pizza=[('Cheese', '2.50'), ('Pepperoni', '2.99'), ('The Works', '3.49'), ('Garlic Knots', '2.25')], cone=[('Small', '1.75'), ('Large', '2.75'), ('Banana Boat', '4.50'), ('Sprinkles', 'free')])
    for b, it in menus.items(): E(f'menu_{b}', 384, 288, 'FFF6E0', lambda c: (c.rect(0, 0, 384, 56, BRANDS[b][2]), c.txt(192, 28, BRANDS[b][0], 34, BRANDS[b][3], 'serifit'), brand_icon(c, b, 306, 180, 46), [(c.txt(18, 90 + i * 48, n, 25, '26262C', 'bold', 'lm'), c.txt(236, 90 + i * 48, p, 23, RED, 'black', 'rm')) for i, (n, p) in enumerate(it)]))
    E('menu_coffee', 384, 288, '143F3C', lambda c: (c.txt(192, 34, 'Bean There', 40, 'FFE9C2', 'serifit'), [(c.txt(20, 84 + i * 38, n, 25, 'FFE9C2', 'bold', 'lm'), c.txt(364, 84 + i * 38, p, 25, YEL, 'bold', 'rm')) for i, (n, p) in enumerate((('Drip', '2.00'), ('Latte', '3.75'), ('Mocha', '4.25'), ("Mom's Tea", '1.50'), ('Muffin', '2.50')))]))
    E('photos_sign', 384, 112, 'D5322A', lambda c: (c.rect(6, 6, 372, 100, None, 16, 'FFE9C2', 4), c.txt(192, 54, 'PHOTOS', 84, 'FFF6E0', 'black', sp=6, fit=330)))
    E('booth_screen', 256, 192, '10243E', lambda c: (c.txt(128, 60, 'LOOK HERE', 40, 'FFFFFF'), c.ell(128, 128, 30, 30, None, RED, 6), c.ell(128, 128, 12, 12, RED)))
    E('exit', 256, 112, '0C5A2C', lambda c: c.txt(128, 56, 'EXIT', 88, 'EFFFF2', 'black', sp=5))
    def vend(c):   # filled up for the last time in autumn: packets of thirty years ago behind a yellowed tube, every third spiral empty
        r = random.Random(1996); c.grad('CFC9AE', '8F8B78'); PACK = ('9A5A4C', '5F7486', '6B7F62', 'BFA468', 'A9784F', 'D8CDB2', '71616F')
        for j in range(6):
            y = 18 + j * 80; c.rect(0, y - 16, 256, 14, '4A4A48')
            for i in range(5):
                x = 12 + i * 48; [c.line([(x + 4, y + 58 - k * 7), (x + 36, y + 54 - k * 7)], '77766F', 1.5) for k in range(3)]
                if (i * 3 + j * 5) % 7 in (1, 4) or r.random() < .12: continue
                h = r.choice((46, 52, 56)); p = PACK[(i * 3 + j * 2) % 7]; c.rect(x + 2, y + 58 - h, 36, h, p, 3); c.rect(x + 2, y + 58 - h, 36, 5, 'C9C4B4'); c.rect(x + 7, y + 74 - h, 26, 13, 'E4DCC4' if p != 'D8CDB2' else '7C4A40', 2)
            c.rect(0, y + 60, 256, 6, '6C6B66'); [c.rect(18 + i * 48, y + 60, 22, 6, 'DAD6C6') for i in range(5)]
    E('vend_front', 256, 512, '10151E', vend)
    E('soda_front', 256, 512, '123A7A', lambda c: (c.grad('7FA9B8', '2C4867'), [c.ell(random.Random(i).random() * 256, random.Random(i + 7).random() * 512, 4 + i % 9, 4 + i % 9, None, 'DFF4FF', 2) for i in range(50)], c.txt(128, 250, 'FIZZLE', 150, 'EFE9DA', 'blackit', ow=6, oc='A5483C', rot=90, fit=440)))
    E('laptop', 512, 320, 'F9F9FA', lambda c: (c.rect(0, 0, 512, 34, 'FFFFFF'), c.ell(27, 17, 10, 10, 'EE7A24'), c.txt(48, 17, 'vidshare', 18, '17171B', 'black', 'lm'), photo(c, 'ui_gallery_shocked_left', (110, 0, 1280, 655), 14, 46, 300, 168, sat=.8), c.txt(14, 232, 'I tried being a mime for 24 HOURS (gone quiet)', 14, '17171B', 'bold', 'lm', fit=300), c.txt(14, 254, '11 views', 20, '17171B', 'black', 'lm'), c.txt(14, 280, 'DannyIsHere · 312 subscribers', 13, '606066', 'med', 'lm'), [(c.rect(330, 46 + i * 62, 80, 50, ['7A2C28', '2F4A3E', 'B08A3A', '3A3B42'][i], 4), c.rect(418, 50 + i * 62, 80, 7, 'C2C4C8', 3), c.rect(418, 64 + i * 62, 52, 6, 'DCDCE0', 3)) for i in range(4)]))
    E('phone', 176, 352, '101218', lambda c: (c.grad('1C2B57', '4A2454'), c.txt(88, 70, '6:12', 60, 'FFFFFF', 'med'), c.rect(12, 130, 152, 56, 'FFFFFF', 12), c.txt(24, 146, 'Mom', 16, '17171B', 'bold', 'lm'), c.txt(24, 168, 'did you eat', 16, '303138', 'med', 'lm'), c.rect(12, 194, 152, 40, 'E9E4F2', 12), c.txt(24, 214, 'Mom (4)', 15, '303138', 'med', 'lm')))
    E('register', 192, 64, '041A10', lambda c: c.txt(180, 32, '0.00', 46, '58FFB0', 'mono', 'rm'))
    E('clock_digi', 192, 80, '180404', lambda c: c.txt(96, 40, '12:12', 62, 'FF4A38', 'mono'))
    E('static', 256, 192, '303030', lambda c: None); r = np.random.default_rng(1); n = (r.random((192, 256)) ** 1.6 * 200).astype(np.uint8); n[::2] = n[::2] // 2; EM['static'] = Image.fromarray(np.dstack([n, n, (n * 1.0).astype(np.uint8), np.full_like(n, 255)]), 'RGBA')
    E('bars', 256, 192, '000000', lambda c: [c.rect(i * 256 / 7, 0, 37, 192, q) for i, q in enumerate(('C0C0C0', 'C0C000', '00C0C0', '00C000', 'C000C0', 'C00000', '0000C0'))])
    E('tv_cartoon', 256, 160, '5DBBE6', lambda c: (c.rays(128, 80, 14, '8AD0F0'), peeky(c, 128, 60, 34, wave=True), c.txt(220, 146, 'LIVE', 14, RED, 'black')))
    E('tv_sale', 256, 160, RED, lambda c: (c.rays(128, 80, 16, 'E8564A'), c.txt(128, 80, 'LAST\nDAY!', 60, YEL, 'blackit', ow=4, oc='5E1210')))
    E('tv_sea', 256, 160, '0A3A6A', lambda c: (c.grad('4AB0E0', '06203E'), [c.poly([(x, y), (x + 26, y - 9), (x + 26, y + 9)], q) or c.ell(x + 36, y, 18, 10, q) for x, y, q in ((40, 60, YEL), (150, 96, 'EE7A24'), (90, 120, 'F088AF'))]))
    def cam(i, fn):
        def f(c):
            c.grad('39423E', '131816'); fn(c); [c.line([(0, y), (256, y)], '0C100E', 1) for y in range(0, 160, 4)]; c.txt(8, 12, f'CAM {i:02d}', 14, 'DFFFE8', 'mono', 'lm'); c.txt(248, 148, '02:1%d:07' % i, 13, 'DFFFE8', 'mono', 'rm')
        E(f'cam_{i}', 256, 160, '1E2422', f)
    def corr(c, dx=0): c.poly([(0, 0), (100 + dx, 50), (100 + dx, 100), (0, 160)], '2A322E'); c.poly([(256, 0), (156 + dx, 50), (156 + dx, 100), (256, 160)], '2A322E'); c.rect(100 + dx, 50, 56, 50, '4A5650'); c.rect(118 + dx, 66, 20, 34, '141816')
    cam(1, corr); cam(2, lambda c: (corr(c, 20), [c.rect(40 + i * 34, 96, 6, 30, '7A8A82') for i in range(3)], [c.ell(43 + i * 34, 90, 6, 7, '9AAAA2') for i in range(3)])); cam(3, lambda c: (corr(c, -26), c.rect(180, 80, 50, 34, '5A6660'))); cam(4, lambda c: ([c.rect(10 + i * 42, 40 + (i % 2) * 6, 34, 50, '4E5A54') for i in range(6)], c.rect(0, 100, 256, 60, '2A322E')))
    cam(5, lambda c: (corr(c, 0), c.ell(128, 74, 8, 14, '0A0C0B'), c.ell(125, 68, 1.6, 1.6, 'FFFFFF'), c.ell(131, 68, 1.6, 1.6, 'FFFFFF'))); cam(6, lambda c: (c.ell(128, 96, 70, 26, '4E5A54'), c.rect(108, 40, 40, 50, '6A7870', 12))); 
    E('cam_off', 256, 160, '050708', lambda c: c.txt(128, 80, 'NO SIGNAL', 26, '8FB0A0', 'mono'))
    E('nowshowing', 512, 96, '17171B', lambda c: (c.rect(5, 5, 502, 86, None, 10, YEL, 4), [c.ell(18 + i * 28, 14 if j else 82, 4, 4, 'FFF2C0') for i in range(18) for j in (0, 1)], c.txt(256, 49, 'NOW SHOWING', 52, YEL, 'black', sp=3)))
    E('film_leader', 512, 288, 'D8D0BC', lambda c: (c.ell(256, 144, 110, 110, None, '303138', 5), c.ell(256, 144, 94, 94, None, '303138', 3), c.line([(256, 0), (256, 288)], '303138', 3), c.line([(0, 144), (512, 144)], '303138', 3), c.txt(256, 142, '3', 170, '26262C', 'serif')))
    E('popcorn_sign', 384, 96, RED, lambda c: (c.stripes(0, 0, 384, 96, 24, 'E8564A'), c.txt(192, 48, 'POPCORN', 70, YEL, 'blackit', ow=5, oc='5E1210', fit=350)))
    E('info_sign', 128, 128, '1B9C97', lambda c: c.txt(64, 62, 'i', 110, 'FFFFFF', 'serif'))
    E('jukebox', 256, 128, '6F43AF', lambda c: (c.grad('F4A321', 'D63680'), c.txt(128, 64, 'PLAY', 60, 'FFFFFF', 'blackit')))
    E('monitor_heart', 256, 160, '04120C', lambda c: (c.line([(4 + i * 3, 70 + (0 if i % 28 not in (10, 11, 12, 13) else [-6, 12, -44, 22][i % 28 - 10])) for i in range(83)], '46FF9A', 3), c.txt(236, 132, '72', 46, '46FF9A', 'mono', 'rm'), c.line([(4 + i * 3, 116 + 8 * math.sin(i * .35)) for i in range(50)], '5DE0FF', 2)))

def pack(d, size, name):
    items = sorted(d.items(), key=lambda kv: (-kv[1].height, -kv[1].width, kv[0])); W, H = size; im = Image.new('RGBA', size, (128, 128, 128, 255)); uv = {}; p = 6; free = [(0, 0, W, H)]
    for n, t in items:  # guillotine best-short-side fit
        w, h = t.width + 2 * p, t.height + 2 * p; best = min((f for f in free if f[2] >= w and f[3] >= h), key=lambda f: (min(f[2] - w, f[3] - h), f[1], f[0]), default=None); assert best, f'atlas {name} full at {n}'
        free.remove(best); x, y, fw, fh = best
        free += [(x + w, y, fw - w, h), (x, y + h, fw, fh - h)] if fw - w < fh - h else [(x + w, y, fw - w, fh), (x, y + h, w, fh - h)]
        a = np.pad(np.asarray(t.convert('RGBA')), ((p, p), (p, p), (0, 0)), 'edge'); im.paste(Image.fromarray(a), (x, y)); uv[n] = [round(v, 6) for v in ((x + p + .5) / W, 1 - (y + p + t.height - .5) / H, (x + p + t.width - .5) / W, 1 - (y + p + .5) / H, t.width / t.height)]
    im.convert('RGB').save(f'{OUT}/{name}.png', optimize=True); print(name, len(d), 'free', round(sum(f[2] * f[3] for f in free) / W / H, 2)); return uv

if __name__ == '__main__':
    what = sys.argv[1:] or ['all']; al = 'all' in what
    if al or 'palette' in what: palette(); detail()
    uvp = os.path.join(HERE, 'prints_uv.json'); uv = json.load(open(uvp)) if os.path.exists(uvp) else {}
    if al or 'prints' in what: prints(); uv['prints'] = pack(PR, (4096, 2048), 'T_props_prints')
    if al or 'emi' in what: emis(); uv['emi'] = pack(EM, (4096, 2048), 'T_props_emi')
    if al or 'posters' in what:
        import posters; posters.main(OUT)
    json.dump(uv, open(uvp, 'w'), indent=0)
