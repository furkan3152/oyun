"""Atlas of 8 portrait light-box ads (512x768) and 4 wide menu boards (1024x256), own artwork -> Textures/posters_a.jpg"""
import math, sys, os, json
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from textures import OUT, tilenoise, ROOT, star
from lib.font import fontfile
K = 3
def F(k, s): f, i = fontfile(k); return ImageFont.truetype(f, int(s * K), index=i & 0xffff if f.endswith('.ttc') else 0)
class C:
    def __init__(s, w, h, bg): s.w, s.h = w, h; s.im = Image.new('RGB', (w * K, h * K), bg); s.d = ImageDraw.Draw(s.im)
    def p(s, pts, c): s.d.polygon([(x * K, y * K) for x, y in pts], fill=c)
    def r(s, x0, y0, x1, y1, c, rad=0): s.d.rounded_rectangle((x0 * K, y0 * K, x1 * K, y1 * K), rad * K, fill=c)
    def e(s, x, y, a, b, c, w=0): s.d.ellipse(((x - a) * K, (y - b) * K, (x + a) * K, (y + b) * K), fill=None if w else c, outline=c, width=int(w * K))
    def arc(s, x, y, a, b, t0, t1, c, w):
        P = [((x + a * math.cos(math.radians(t0 + (t1 - t0) * i / 40))) * K, (y + b * math.sin(math.radians(t0 + (t1 - t0) * i / 40))) * K) for i in range(41)]; s.d.line(P, fill=c, width=int(w * K), joint='curve')
        for q in (P[0], P[-1]): s.d.ellipse((q[0] - w * K / 2, q[1] - w * K / 2, q[0] + w * K / 2, q[1] + w * K / 2), fill=c)
    def l(s, pts, c, w): s.d.line([(x * K, y * K) for x, y in pts], fill=c, width=int(w * K), joint='curve')
    def t(s, x, y, txt, size, c, f='sans', a='mm', maxw=None, sp=1.02):
        while maxw and F(f, size).getlength(txt) > maxw * K: size *= .96
        s.d.text((x * K, y * K), txt, font=F(f, size), fill=c, anchor=a); return size
    def rays(s, x, y, R, n, c, a0=0): 
        for i in range(n): b = a0 + i * 2 * math.pi / n; q = math.pi / n / 1.0; s.p([(x, y), (x + R * math.cos(b - q / 2), y + R * math.sin(b - q / 2)), (x + R * math.cos(b + q / 2), y + R * math.sin(b + q / 2))], c)
    def out(s): return s.im.resize((s.w, s.h), Image.LANCZOS)
INK, CR, YE, TE, CO, MA, NV = '#1c1a20', '#efe0bf', '#cf9a34', '#1f5a50', '#9a4029', '#75485c', '#1f2c46'      # printing inks of the late eighties, not signal colours
def face(c, x, y, r, col=YE, ink=INK): c.e(x, y, r, r, col); c.e(x - r * .32, y - r * .22, r * .1, r * .17, ink); c.e(x + r * .32, y - r * .22, r * .1, r * .17, ink); c.arc(x, y - r * .02, r * .62, r * .6, 18, 162, ink, r * .1)
def directory():
    c = C(512, 768, CR); c.r(0, 0, 512, 118, TE); c.t(256, 44, 'MALL DIRECTORY', 42, CR); c.t(256, 88, "Smile! You're at Merryfield!", 21, YE, 'sansb'); L = json.load(open(ROOT + '/game/Assets/StreamingAssets/layout.json'))['rooms']
    col = dict(fashion=MA, fitting=MA, toys=CO, electronics=NV, coffee='#8a5a3a', closed='#c9bda3', entrance='#e9d6a8', restroom='#7fb0a8', stairs='#c9bda3', cinema='#6e2229', cinema_hall='#6e2229', playhouse=YE, arcade='#4a3f6a', food=CO, security='#5d6f86', service='#d9cdb2', concourse='#f3deb0')
    for st, oy, nm in (('G', 270, 'GROUND LEVEL'), ('F', 470, 'UPPER LEVEL')):
        c.t(36, oy - 112, nm, 17, INK, 'sans', 'lm'); s = 6.9; ox = 26 + 36 * s
        for n, r in L.items():
            if r['storey'] != st: continue
            a = r['rect']; c.r(ox + a[0] * s + 1, oy + a[1] * s * .56 + 1 - 12, ox + a[2] * s - 1, oy + a[3] * s * .56 - 1 - 12, col.get(r['style'], '#ddd'), 3)
        c.r(ox - 10 * s, oy - 6 * s * .56 - 12, ox + 10 * s, oy + 6 * s * .56 - 12, '#fffaf0', 4)
        if st == 'G': c.e(ox + 6 * s, oy + 8.5 * s * .56 - 12, 7, 7, '#d2372c'); c.t(ox + 6 * s + 12, oy + 8.5 * s * .56 - 12, 'YOU ARE HERE', 12, '#d2372c', 'sans', 'lm')
    y = 576
    for i, (a, b) in enumerate((("Bellamy's", MA), ('Toy Kingdom', CO), ('VoltHouse', NV), ('Bean There', '#8a5a3a'), ('Starlite Cinema', '#8f1d33'), ("Peeky's Playhouse", YE), ('Galaxy Arcade', '#5a3f9a'), ('Food Court', CO))):
        x = 36 + (i % 2) * 230; yy = y + (i // 2) * 34; c.r(x, yy - 9, x + 18, yy + 9, b, 4); c.t(x + 28, yy, a, 18, INK, 'sansb', 'lm')
    c.r(0, 716, 512, 768, YE); c.t(256, 742, 'LOST? ASK PEEKY. HE SEES EVERYONE.', 19, INK, maxw=450); return c
def camera():
    c = C(512, 768, YE); c.t(256, 96, 'SMILE!', 118, INK); c.e(256, 370, 176, 176, INK); c.e(256, 370, 150, 150, '#34333f'); c.e(256, 370, 104, 104, '#0c0b12'); c.e(256, 370, 104, 104, '#4d5a78', 7); c.e(256, 370, 62, 62, '#1d2740'); c.e(218, 328, 26, 20, '#dfe8f5'); c.e(292, 412, 9, 9, '#8fa4c8')
    c.arc(256, 372, 214, 214, 28, 152, INK, 16); c.t(256, 638, "YOU'RE ON CAMERA", 48, INK, maxw=440); c.t(256, 694, 'For your safety. For our memories.', 21, INK, 'sansb'); return c
def bean():
    c = C(512, 768, '#5a3322'); c.rays(256, 380, 620, 18, '#66402b'); c.p([(136, 300), (376, 300), (342, 560), (170, 560)], CR); c.p([(143, 360), (369, 360), (354, 480), (158, 480)], TE); c.r(126, 280, 386, 312, '#fffaf0', 14); c.arc(256, 402, 46, 40, 20, 160, CR, 11)
    for k in (-60, 0, 60): c.l([(256 + k + 13 * math.sin(i * .5), 258 - i * 7) for i in range(14)], '#caa88a', 7)
    c.t(256, 92, 'BEAN THERE', 72, YE, maxw=440); c.t(256, 632, 'Drank that.', 54, CR, 'serif'); c.t(256, 704, 'Refills 50c. Second refills, we worry.', 21, '#e8c9a8', 'sansb'); return c
def starlite():
    c = C(512, 768, '#241219'); c.rays(256, 330, 640, 16, '#341a20', .1); c.p([(256 + 150 * math.cos(a) * 1.0, 330 + 150 * math.sin(a)) for a in [i * math.pi / 30 for i in range(60)]], '#b9822e'); c.p([(q[0], q[1]) for q in star(256, 330, 190, 5, .45)], '#e8c98a')
    for i in range(5): c.r(116 + i * 58, 452, 164 + i * 58, 540, '#6e2229', 12); c.e(140 + i * 58, 446, 17, 20, '#160810') if i != 3 else None
    c.t(256, 78, 'STARLITE', 88, '#e8c98a', maxw=440); c.t(256, 134, 'C I N E M A', 26, '#a8482f'); c.t(256, 596, 'THE LAST ROW', 56, CR, maxw=430); c.t(256, 650, 'Nobody sits behind you.', 26, '#e9b8a0', 'serif'); c.t(256, 720, 'Late show daily 9:10', 20, '#d99a2b', 'sansb'); return c
def volt():
    c = C(512, 768, NV); c.p([(0, 520), (512, 380), (512, 768), (0, 768)], '#34507c'); c.r(96, 220, 416, 470, '#15161f', 26); c.r(118, 240, 394, 444, '#86aeb0', 14); c.p([(256 + 118 * math.cos(math.pi * i / 20), 342 - (62 * math.sin(math.pi * i / 20))) for i in range(21)] + [(256 - 118 * math.cos(math.pi * i / 20), 342 + (54 * math.sin(math.pi * i / 20))) for i in range(21)], CR); c.e(256, 340, 52, 52, '#2c5a66'); c.e(256, 340, 26, 26, INK); c.e(272, 322, 9, 9, CR); c.r(220, 470, 292, 498, '#15161f'); c.r(170, 496, 342, 512, '#15161f', 8)
    c.p([(286, 40), (196, 134), (246, 134), (214, 208), (322, 104), (266, 104), (310, 40)], YE); c.t(256, 582, 'VOLTHOUSE', 72, '#ffffff', maxw=440); c.t(256, 640, 'The picture is so clear', 27, '#cfe2ff', 'sansb'); c.t(256, 674, 'it looks back.', 27, '#cfe2ff', 'sansb'); c.t(256, 730, '32-inch sets from $399', 21, YE, 'sansb'); return c
def toys():
    c = C(512, 768, CO); c.rays(256, 360, 640, 20, '#ea7250'); c.p([(106, 460), (90, 250), (170, 340), (256, 200), (342, 340), (422, 250), (406, 460)], YE); c.r(100, 440, 412, 492, '#d8941a', 10)
    for x, y in ((90, 244), (256, 192), (422, 244)): c.e(x, y, 22, 22, TE)
    for x in (150, 256, 362): c.e(x, 466, 15, 15, '#ffffff')
    c.t(256, 94, 'TOY KINGDOM', 66, '#ffffff', maxw=450); c.t(256, 574, 'Every king', 54, '#ffffff', 'serif'); c.t(256, 634, 'starts small.', 54, '#ffffff', 'serif'); c.t(256, 716, 'Batteries sold separately. So are friends.', 20, '#ffe2c4', 'sansb', maxw=450); return c
def peeky7():
    c = C(512, 768, TE); r = np.random.default_rng(4)
    for i in range(70): x, y = r.random(2) * (512, 768); c.r(x, y, x + 12, y + 5, [YE, CO, CR, MA][i % 4], 2)
    for i in range(8):
        a = -math.pi * (.06 + .88 * i / 7); x, y = 256 + 176 * math.cos(a), 420 + 190 * math.sin(a); c.l([(x, y + 40), (256, 520)], CR, 3)
        if i < 7: c.e(x, y, 34, 42, [YE, CO, CR, MA, YE, CO, CR][i])
        else: c.e(x, y, 34, 42, CR, 4)
    c.t(256, 90, 'BIRTHDAYS', 76, CR, maxw=440); c.t(256, 142, "at Peeky's Playhouse", 30, YE, 'serif'); c.t(256, 590, 'Seven friends free.', 40, CR, maxw=440); c.t(256, 638, 'Eighth one, ask inside.', 27, '#cfeae4', 'sansb'); c.t(256, 716, 'Socks required.', 22, YE, 'sansb'); return c
def thanks():
    c = C(512, 768, CR); c.rays(256, 330, 330, 14, '#e2cfa4', .1); c.r(76, 210, 436, 400, TE); c.r(66, 194, 446, 216, CO)      # the front of the house, doors shut
    c.p([(156, 400)] + [(256 - 100 * math.cos(math.pi * i / 24), 260 - 100 * math.sin(math.pi * i / 24)) for i in range(25)] + [(356, 400)], CR); c.p([(172, 400)] + [(256 - 84 * math.cos(math.pi * i / 24), 262 - 84 * math.sin(math.pi * i / 24)) for i in range(25)] + [(340, 400)], INK); c.r(252, 262, 260, 400, CR); c.r(172, 258, 340, 265, CR)
    for x in (96, 376): c.r(x, 250, x + 40, 340, YE)
    c.r(56, 400, 456, 410, INK);  c.t(256, 500, '34 YEARS', 86, INK, maxw=420); c.t(256, 566, 'of smiles', 48, TE, 'serif'); c.t(256, 640, 'Thank you, Merryfield.', 30, INK, 'sansb'); c.t(256, 682, 'Closing sale through Sunday', 22, CO, 'sansb'); c.r(18, 18, 494, 26, YE); c.r(18, 742, 494, 750, YE); return c
def board(bg, ac, name, items, tag, ink='#fff7e6'):
    c = C(1024, 256, bg); c.r(0, 0, 330, 256, ac); c.t(165, 104, name[0], 52, '#ffffff', maxw=290); c.t(165, 158, name[1], 52, '#ffffff', maxw=290); c.t(165, 216, tag, 18, '#fff1d0', 'sansb', maxw=300)
    for i, (n, p) in enumerate(items): x = 366 + (i // 3) * 330; y = 56 + (i % 3) * 70; c.t(x, y, n, 25, ink, 'sansb', 'lm'); c.t(x + 292, y, p, 25, YE, 'sans', 'rm')
    return c
def main():
    A = Image.new('RGB', (2048, 2048), '#888')
    for i, f in enumerate((directory, camera, bean, starlite, volt, toys, peeky7, thanks)): A.paste(f().out(), ((i % 4) * 512, (i // 4) * 768))
    B = [board('#3a1712', CO, ('BIG SMILE', 'BURGERS'), [('The Grin', '3.95'), ('Double Grin', '4.95'), ('The Big Smile', '9.95'), ('Curly fries', '1.75'), ('Onion halos', '2.25'), ('Shake', '2.50')], 'Finish it, get your photo up'),
         board('#12302e', TE, ('LUCKY', 'NOODLE'), [('Orange chicken', '5.25'), ('Garlic noodles', '4.50'), ('Egg roll (2)', '1.95'), ('Hot + sour', '2.25'), ('Combo No. 7', '6.75'), ('Tea', '0.95')], 'Fortune included'),
         board('#241630', '#4d3a5e', ('SLICE', 'OF LIFE'), [('Cheese slice', '1.95'), ('Pepperoni', '2.25'), ('Whole pie', '11.50'), ('Garlic knots', '1.50'), ('Calzone', '4.25'), ('Root beer', '1.25')], 'Since 1989'),
         board('#4a2030', '#96566a', ('DAIRY', 'GOOD'), [('Soft serve', '1.50'), ('Twist', '1.75'), ('Sundae', '2.95'), ('Banana boat', '3.75'), ('Sprinkles', 'free'), ('Pretzel', '1.95')], 'Two pretzels, one napkin')]
    for i, b in enumerate(B): A.paste(b.out(), ((i % 2) * 1024, 1536 + (i // 2) * 256))
    a = np.asarray(A, np.float32); n = np.asarray(Image.fromarray((tilenoise(77) * 255).astype(np.uint8)).resize((2048, 2048)), np.float32) / 255; a = a * (.94 + .08 * n[..., None]); g = a.mean(-1, keepdims=True); a = g + (a - g) * .86; a = 14 + a * .90 * np.array([1., .985, .93], np.float32)      # thirty years behind a lamp: thin blacks, yellow paper
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(OUT + '/posters_a.jpg', quality=93)
if __name__ == '__main__': main()
