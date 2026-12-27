"""Atlas of the pictures that stayed behind in the East Wing: 8 portrait sheets (512x768) and 4 wide ones (1024x256), own artwork, bleached by seven years of grey skylight -> Textures/postersold_a.jpg
Same cells as posters_env.py. 0-3 One Way Travel, 4-5 sample portraits, 6 salon, 7 pets, 8-9 newspaper, 10 bank notice, 11 closing banner.   python posters_wing.py"""
import math, random
import numpy as np
from PIL import Image, ImageFilter
from posters_env import C, INK, CR, YE, TE, CO, NV
from textures import OUT, tilenoise
SKY = '#8fb0b4'; SEA = '#3f7480'; SAND = '#e3cf9f'
def ways(c, place, price='FROM $299'):
    c.r(0, 560, 512, 768, CR); c.t(256, 606, 'ONE WAY', 74, CO); c.t(256, 668, place, 34, INK, 'serif', maxw=450); c.t(256, 716, price, 26, TE, 'sansb'); c.t(256, 746, 'One Way Travel, Merryfield Mall', 15, INK, 'sansb')
def island():
    c = C(512, 768, SKY); c.e(380, 150, 62, 62, '#f3e3b2'); c.r(0, 330, 512, 560, SEA); c.e(230, 420, 190, 62, SAND); c.r(0, 440, 512, 560, SEA)
    for k in range(5): c.arc(90 + k * 90, 490 + (k % 2) * 26, 34, 8, 0, 180, '#7fa9ad', 4)
    c.p([(214, 400), (232, 400), (262, 190), (250, 190)], '#6b4b34')
    for a in range(-160, 30, 27): x, y = 256 + 120 * math.cos(math.radians(a)), 205 + 74 * math.sin(math.radians(a)); c.p([(256, 184), (x, y), (256 + (x - 256) * .55, 212 + (y - 205) * .3)], TE)
    ways(c, 'Somewhere else'); return c.out()
def coast():
    c = C(512, 768, '#d9b48a'); c.rays(256, 330, 700, 16, '#e2c49b'); c.e(256, 330, 110, 110, '#cf7a4a'); c.r(0, 336, 512, 560, NV)
    for k in range(9): c.r(256 - 105 + k * 9, 348 + k * 22, 256 + 105 - k * 9, 356 + k * 22, '#cf7a4a', 4)
    c.p([(40, 400), (180, 400), (160, 432), (62, 432)], CR); c.p([(108, 396), (108, 250), (176, 390)], CR); ways(c, 'A coast, any coast'); return c.out()
def north():
    c = C(512, 768, NV)
    for k, q in enumerate(('#28505a', '#3f7480', '#74a39a')): c.p([(x, 210 + 40 * math.sin(x / 80 + k) - k * 46) for x in range(0, 513, 16)] + [(x, 90 + 30 * math.sin(x / 60 + k * 2) - k * 26) for x in range(512, -1, -16)], q)
    c.p([(0, 560), (0, 430), (120, 270), (210, 400), (330, 220), (512, 450), (512, 560)], '#5b6a78'); c.p([(120, 270), (86, 318), (120, 336), (152, 318)], CR); c.p([(330, 220), (284, 288), (330, 312), (384, 290)], CR); c.r(236, 500, 276, 560, INK); c.p([(226, 502), (256, 472), (286, 502)], CO); c.r(249, 516, 263, 532, YE); ways(c, 'As far as it goes'); return c.out()
def city():
    c = C(512, 768, '#c9a57c'); r = random.Random(4)
    for k in range(2):
        x = -10
        while x < 512:
            w = r.randint(38, 74); h = r.randint(150, 330) - k * 90; c.r(x, 560 - h, x + w, 560, ('#8a6f66', '#4b3f4c')[k])
            for i in range(2, int(h / 24)):
                for j in range(int(w / 16)):
                    if r.random() < .35: c.r(x + 7 + j * 16, 560 - h + i * 22 - 30, x + 14 + j * 16, 560 - h + i * 22 - 18, '#e8cf93')
            x += w + 4
    c.p([(150, 150), (330, 110), (344, 124), (260, 152), (300, 200), (284, 204), (226, 166), (170, 178)], CR); ways(c, 'Anywhere but here', 'FROM $199, WHILE IT LASTS'); return c.out()
def eyes(c, x, y, d, r):
    for s in (-1, 1): c.e(x + s * d, y, r * 1.7, r, '#e9e2d2'); c.e(x + s * d, y, r * .92, r * .92, '#2c2622'); c.arc(x + s * d, y + r * .3, r * 2, r * 1.5, 200, 340, '#4a3a30', r * .32)
def head(c, x, y, r, skin, hair, cloth, long=False):
    c.p([(x - r * 2.1, y + r * 3.4), (x - r * 1.6, y + r * 1.75), (x - r * .5, y + r * 1.25), (x + r * .5, y + r * 1.25), (x + r * 1.6, y + r * 1.75), (x + r * 2.1, y + r * 3.4)], cloth); c.e(x, y - r * .18, r * 1.22, r * 1.32, hair)
    if long: c.r(x - r * 1.22, y - r * .2, x + r * 1.22, y + r * 1.3, hair, r * .5)
    c.r(x - r * .34, y + r * .7, x + r * .34, y + r * 1.5, skin); c.e(x, y + r * .05, r * .92, r * 1.14, skin); c.p([(x - r, y - r * .45), (x - r * .2, y - r * .85), (x + r, y - r * .4), (x + r * .8, y - r * 1.15), (x - r * .8, y - r * 1.15)], hair); eyes(c, x, y - r * .02, r * .38, r * .13); c.l([(x - r * .3, y + r * .58), (x + r * .3, y + r * .58)], '#8c5a48', r * .06)
def couple():
    c = C(512, 768, '#8f7a68'); c.e(256, 330, 330, 420, '#a8937e'); head(c, 170, 330, 84, '#d9b698', '#4b352a', '#6b3a31'); head(c, 344, 372, 80, '#dfc0a4', '#6e4a30', '#59614a', True); c.t(256, 726, 'Say Cheese', 40, CR, 'serif'); return c.out()
def child():
    c = C(512, 768, '#6f7d78'); c.e(256, 330, 320, 430, '#8b978f'); head(c, 256, 360, 104, '#e0c2a6', '#7a5535', '#a9803e', True); c.t(256, 726, 'Say Cheese', 40, CR, 'serif'); return c.out()
def hair():
    c = C(512, 768, '#c98f78'); c.e(256, 330, 220, 250, '#dbb09a')
    p = [(300, 180), (330, 230), (326, 280), (352, 330), (330, 344), (334, 372), (318, 384), (322, 420), (270, 440), (276, 530), (150, 560), (170, 430)]; c.p(p, INK); c.e(236, 268, 128, 122, '#5a2f28'); c.e(170, 380, 92, 118, '#5a2f28'); c.arc(236, 268, 96, 90, 160, 330, '#8a4a3a', 12); c.arc(236, 268, 62, 58, 160, 330, '#8a4a3a', 10); c.t(256, 640, 'Shear Delight', 62, CR, 'serif'); c.t(256, 700, 'WALK IN. SIT STILL.', 26, INK, 'sansb'); return c.out()
def pup():
    c = C(512, 768, '#93a07a'); c.e(256, 330, 190, 190, '#b3bd97'); D = '#5d4330'; c.e(256, 440, 104, 130, D); c.e(256, 296, 96, 88, D); c.e(166, 316, 34, 78, '#3f2c20'); c.e(346, 316, 34, 78, '#3f2c20'); c.e(256, 330, 46, 38, '#c9a98a'); c.e(256, 312, 17, 12, INK)
    for s in (-1, 1): c.e(256 + s * 38, 276, 11, 12, INK); c.e(256 + s * 41, 272, 3, 3, CR); c.e(256 + s * 54, 556, 36, 20, D)
    c.t(256, 640, 'TAKE ME HOME', 54, CR); c.t(256, 700, 'Paws and Claws', 32, INK, 'serif'); return c.out()
def news(seed):
    c = C(1024, 256, '#cfc7b2'); r = random.Random(seed); H = ['COUNTY SAYS NO', 'MALL TO GROW EAST', 'RAIN AGAIN', 'WHERE TO EAT', 'SCHOOLS REOPEN', 'LOCAL MAN FOUND WELL', 'PRICES UP', 'SPRING SALE']; r.shuffle(H)
    for q in range(4):
        x = q * 256; c.t(x + 128, 24, H[q], 26, '#3a3834', 'serif', maxw=226); c.r(x + 12, 42, x + 244, 44, '#5a564e')
        ph = r.randint(0, 2)
        for k in range(3):
            y = 54
            if k == ph: c.r(x + 14 + k * 78, 54, x + 84 + k * 78, 120, '#8d877a'); c.e(x + 49 + k * 78, 92, 15, 20, '#5c574e'); y = 128
            while y < 246: c.r(x + 14 + k * 78, y, x + 14 + k * 78 + r.choice((70, 70, 66, 70, 44)), y + 3, '#76716a'); y += 7
        c.r(x + 255, 0, x + 256, 256, '#a49c88')
    return c.out()
def moved():
    c = C(1024, 256, '#e6dcc4'); c.r(0, 0, 1024, 54, '#2c4a40'); c.t(512, 28, 'HALDEN SAVINGS', 32, CR, 'serif'); c.t(512, 104, 'THIS BRANCH HAS MOVED', 52, INK); c.t(512, 168, 'Your boxes were moved with it. Bring your key and a witness.', 27, INK, 'sansb'); c.t(512, 214, 'After 1 March 2019 uncollected keys no longer open anything.', 23, CO, 'sansb'); return c.out()
def go():
    c = C(1024, 256, CO); c.r(14, 14, 1010, 242, CR); c.r(22, 22, 1002, 234, CO); c.t(512, 102, 'EVERYTHING MUST GO', 82, CR); c.t(512, 184, 'You too. Doors close Sunday at six.', 34, CR, 'serif'); return c.out()
def bleach(im, k, seed):
    """printing ink in daylight: yellow and red leave first, black turns to slate, paper turns to straw, the lower edge has drunk water"""
    a = np.asarray(im, np.float32) / 255; h, w = a.shape[:2]; g = a @ np.array([.3, .59, .11], np.float32); n = np.asarray(Image.fromarray(tilenoise(seed, ((3, 1), (7, .5), (15, .25)), 512)).resize((w, h), Image.BICUBIC)); q = np.clip(k + (n - .5) * .22, 0, 1)[..., None]
    pale = (g[..., None] * .50 + .40) * np.array([.96, .96, .92], np.float32); a = a * (1 - q) + pale * q; wet = np.clip((np.linspace(0, 1, h)[:, None] - .86 + (n - .5) * .16) * 30, 0, 1); rim = np.exp(-((np.linspace(0, 1, h)[:, None] - .86 + (n - .5) * .16) * 60) ** 2); a *= 1 - .13 * wet[..., None] * np.array([.6, .9, 1.4]) - .22 * rim[..., None] * np.array([.6, .9, 1.4])
    fine = np.asarray(Image.fromarray(tilenoise(seed + 9, ((40, 1), (90, .6)), 512)).resize((w, h), Image.BICUBIC)); a *= (.95 + .08 * fine)[..., None]
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))
if __name__ == '__main__':
    S = Image.new('RGB', (2048, 2048), '#b8b0a0'); P = [(island, .55), (coast, .7), (north, .5), (city, .62), (couple, .6), (child, .66), (hair, .58), (pup, .55)]
    for i, (f, k) in enumerate(P): S.paste(bleach(f(), k, i + 1), (i % 4 * 512, i // 4 * 768))
    for i, (im, k) in enumerate(((news(1), .25), (news(2), .25), (moved(), .3), (go(), .45))): S.paste(bleach(im, k, 20 + i), (i % 2 * 1024, 1536 + i // 2 * 256))
    S.save(f'{OUT}/postersold_a.jpg', quality=90)
