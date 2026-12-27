"""24 original posters / flyers / notices (1024 px high-res textures, one material each: mat_poster_<name>)."""
import math, random
from pdraw import Cv, peeky, age, hx
YEL, RED, NAVY, CRM = 'F6C62A', 'D5322A', '1C2B57', 'FBF1D8'
P = {}
def poster(name, w=768, h=1152, aged=.35, seed=1, folds=True):
    def deco(fn):
        def run(): c = Cv(w, h, 'FFFFFF', 2); fn(c); return age(c.done(), aged, seed, folds)
        P[name] = (run, w / h); return fn
    return deco
def person(c, x, y, s, skin='E3AC84', hair='3A2A20', top='D5322A', face=True, arms=True, pose=0, long=False, skirt=None, legs=True):
    """flat cut-out figure; x,y = head centre, s = head radius"""
    if long: c.rect(x - s * 1.15, y - s * .6, s * 2.3, s * 3.0, hair, s * .8)
    c.rect(x - s * .3, y + s * .7, s * .6, s * .9, skin); c.rect(x - s * 1.35, y + s * 1.3, s * 2.7, s * 4.2, top, s * .7)
    if arms:
        for k in (-1, 1): c.line([(x + k * s * 1.15, y + s * 1.8), (x + k * s * (1.9 if k == pose else 1.65), y + s * (3.2)), (x + k * s * (2.4 if k == pose else 1.45), y + s * (1.6 if k == pose else 4.8))], top, s * .62); c.ell(x + k * s * (2.4 if k == pose else 1.45), y + s * (1.4 if k == pose else 5.0), s * .32, s * .34, skin)
    if skirt: c.poly([(x - s * 1.2, y + s * 5), (x + s * 1.2, y + s * 5), (x + s * 2.0, y + s * 8), (x - s * 2.0, y + s * 8)], skirt)
    elif legs: c.rect(x - s * 1.15, y + s * 5.1, s * 1.05, s * 5, NAVY, s * .3); c.rect(x + s * .1, y + s * 5.1, s * 1.05, s * 5, NAVY, s * .3)
    c.ell(x, y, s * .92, s * 1.08, skin); c.d.pieslice(c._b((x - s * 1.04, y - s * 1.3, x + s * 1.04, y + s * .75)), 178, 362, fill=hx(hair))
    if face: c.ell(x - s * .33, y + s * .12, s * .1, s * .13, '17171B'); c.ell(x + s * .33, y + s * .12, s * .1, s * .13, '17171B'); c.d.arc(c._b((x - s * .4, y + s * .1, x + s * .4, y + s * .72)), 15, 165, fill=hx('8A3028'), width=int(s * .16))
def photo(c, name, src, x, y, w, h, sat=.6, dark=1., ink=(1, 1, 1), dots=0, fade=0):
    """a real picture of his in the print: src = rectangle of Art/UI/<name>.jpg; sat, dark, ink = what the cheap printer has left of the colours, dots = its raster, fade = how far down it comes out of the colour above"""
    import os, numpy as np
    from PIL import Image
    i = Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/UI', name + '.jpg')).convert('RGB').crop(src).resize((int(w * c.S), int(h * c.S)), Image.LANCZOS); a = np.asarray(i, np.float32) / 255; g = (a @ (.3, .59, .11))[..., None]; a = (g + (a - g) * sat) ** dark
    if dots: v, u = np.mgrid[0:a.shape[0], 0:a.shape[1]] / c.S; k = np.sin((u + v) * np.pi / dots) * np.sin((u - v) * np.pi / dots); a = a + (k[..., None] * .10 * (1 - np.abs(g * 2 - 1)))
    i = Image.fromarray((np.clip(a * ink, 0, 1) * 255).astype(np.uint8)).convert('RGBA'); n = a.shape[0]
    if fade: i.putalpha(Image.fromarray((np.repeat(np.clip(np.arange(n) / (fade * c.S), 0, 1)[:, None], a.shape[1], 1) * 255).astype(np.uint8)))
    c.over(i, x, y)

@poster('living_window', aged=.55, seed=3)
def _(c):
    c.grad('0F6B66', '1C2B57'); c.rays(384, 520, 24, '17807A'); c.dots(0, 900, 768, 260, 26, 9, '2BA8A0', .9)
    c.txt(384, 70, 'MERRYFIELD MALL PRESENTS', 34, YEL, 'bold', sp=5); c.txt(384, 160, 'THE LIVING', 100, 'FFFFFF', 'blackit', ow=6, oc=RED, sh=(7, 9), shc='0A1230', rot=2); c.txt(384, 262, 'WINDOW', 142, YEL, 'blackit', ow=8, oc=RED, sh=(8, 10), shc='0A1230', rot=2)
    c.rect(178, 350, 412, 470, 'BFE6FA', 14, 'FBF1D8', 12); c.grad('FFE9B8', 'F7B46A', 196, 368, 376, 434); person(c, 384, 480, 30, top='F088AF', hair='C8963C', long=True, pose=1, skirt='F088AF'); c.rect(290, 744, 188, 58, 'FBF3DA', 8, 'B88A3E', 4); c.txt(384, 773, 'No. 7', 40, NAVY, 'serif')
    c.poly([(200, 372), (300, 372), (230, 800), (200, 800)], (255, 255, 255, 46))
    c.star(640, 420, 104, 78, 14, RED); c.txt(640, 420, '24\nHOURS', 50, 'FFFFFF', 'black', rot=10, lh=.95); c.txt(384, 872, 'DO NOT MOVE. DO NOT BLINK (MUCH).', 36, 'FFFFFF', 'bold', fit=690); c.txt(384, 936, 'LAST ONE STANDING STILL WINS', 40, YEL, 'black', fit=690); c.txt(384, 1000, '$5,000 + YOUR FACE ON TV!', 48, 'FFFFFF', 'blackit', fit=690); c.txt(384, 1072, 'SAT. OCT. 19, 1996 · DOORS 8 AM · HOST: RICKY VALENTINE', 24, 'BFE6FA', 'bold', fit=690); c.txt(384, 1112, 'Eight windows. Eight stars. One of them is YOU.', 26, 'BFE6FA', 'hand')
@poster('peeky_smile', aged=.35, seed=4)
def _(c):
    c.grad('5DBBE6', '2963C5'); c.rays(384, 560, 20, '7CCBEF'); peeky(c, 384, 480, 142, wave=True, rec=False); c.txt(384, 116, 'SMILE!', 190, 'FFFFFF', 'blackit', ow=10, oc=RED, sh=(9, 12), shc='5E1210', rot=4); c.rect(0, 1020, 768, 132, RED); c.txt(384, 1066, "You're at Merryfield!", 66, 'FFFFFF', 'serifit', fit=700); c.txt(384, 1122, 'Somebody is always happy to see you.', 25, 'FFE1A0', 'bold')
@poster('closing', aged=.12, seed=5, folds=False)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx(YEL)); c.stripes(0, 0, 768, 70, 24, '17171B', 60); c.stripes(0, 1082, 768, 70, 24, '17171B', 60); c.txt(384, 210, '60 YEARS', 130, '17171B', 'black'); c.txt(384, 320, 'OF MEMORIES', 78, '17171B', 'black'); c.rect(50, 390, 668, 300, RED, 18); c.txt(384, 470, 'EVERYTHING', 100, 'FFFFFF', 'blackit', fit=600); c.txt(384, 600, 'MUST GO', 142, 'FFFFFF', 'blackit', fit=600); c.txt(384, 790, 'FINAL DAY', 110, '17171B', 'black'); c.txt(384, 890, 'Doors close at 9 PM. For good.', 40, '17171B', 'bold'); c.txt(384, 990, 'Merryfield Mall thanks you for looking.', 34, '6A4025', 'serifit')
@poster('missing_sam', aged=.9, seed=6)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('F6F2E6')); c.txt(384, 110, 'MISSING', 170, '17171B', 'black', fit=640); c.rect(184, 210, 400, 470, 'B9B4A6', 0, '17171B', 4); person(c, 384, 370, 62, skin='E6E0D2', hair='4A463E', top='8F8A7C', arms=False); c.rect(184, 676, 400, 8, '17171B'); c.d.rectangle(c._b((150, 684, 620, 1000)), fill=hx('F6F2E6')); c.txt(384, 740, 'SAMUEL "SAMMY"', 62, '17171B', 'black', fit=640); c.para(90, 790, "Age 24. 6'1\". Brown hair. Last seen at Merryfield Mall, Saturday, June 14, 1996, at work. He was wearing a YELLOW COSTUME.", 34, 600, '26262C', 'bold', 1.35); c.txt(384, 1010, 'He would never leave his sister.', 36, '26262C', 'hand')
    for i in range(9): c.rect(i * 86, 1058, 82, 94, 'FFFFFF' if i not in (2, 6) else 'C9C2AE'); (c.txt(i * 86 + 41, 1105, '555-0142', 19, '26262C', 'mono', rot=90)) if i not in (2, 6) else None
@poster('playhouse', aged=.3, seed=7)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('EE7A24')); c.dots(0, 0, 768, 1152, 64, 18, 'F4A321'); peeky(c, 384, 690, 170, bust=True, rec=False); c.txt(384, 130, "PEEKY'S", 160, YEL, 'blackit', ow=9, oc='6F43AF', sh=(8, 10), shc='2A1050', rot=-4); c.txt(384, 280, 'PLAYHOUSE', 120, 'FFFFFF', 'blackit', ow=8, oc='6F43AF', sh=(8, 10), shc='2A1050', rot=-4, fit=680); c.rect(0, 980, 768, 172, '6F43AF'); c.txt(384, 1030, 'BALLS! SLIDES! HUGS!', 62, 'FFFFFF', 'black', fit=690); c.txt(384, 1098, 'Upper floor · grown-ups may watch from the bench', 30, 'E4D4FF', 'bold')
@poster('birthday', aged=.3, seed=8)
def _(c):
    c.grad('F9C8D6', 'F088AF'); rnd = random.Random(3)
    for i in range(90): x, y = rnd.random() * 768, rnd.random() * 1152; c.rect(x, y, 14, 14, [YEL, RED, '3BA24E', '2963C5', 'FFFFFF'][i % 5], 3)
    c.txt(384, 130, 'BIRTHDAY\nON YOU?', 128, 'FFFFFF', 'blackit', ow=8, oc='D63680', lh=.95, fit=680); peeky(c, 384, 540, 110, wave=True, rec=False)
    c.poly([(384, 330), (330, 430), (438, 430)], '2963C5'); c.ell(384, 326, 18, 18, YEL); c.rect(90, 990, 588, 110, 'FFFFFF', 50); c.txt(384, 1045, 'Peeky never forgets a face.', 44, 'D63680', 'serifit', fit=520)
@poster('bellamys', aged=.2, seed=9)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('E9D9C4')); c.rect(0, 0, 768, 1152, None, 0, '5E1A2B', 22); c.txt(384, 150, "Bellamy's", 160, '5E1A2B', 'serifit', fit=640); c.txt(384, 250, 'FALL COLLECTION', 38, '5E1A2B', 'bold', sp=12)
    for x, t, k, h in ((220, '5E1A2B', 'B88A3E', 'C2A37A'), (384, '1D5637', '1D5637', '3A2A20'), (548, 'B88A3E', '5E1A2B', '17171B')): person(c, x, 400, 44, skin='F3EFE8', top=t, hair=h, face=False, arms=True, skirt=k); c.rect(x - 34, 740, 22, 190, 'F3EFE8', 8); c.rect(x + 12, 740, 22, 190, 'F3EFE8', 8)
    c.rect(60, 930, 648, 6, '5E1A2B'); c.txt(384, 1000, 'Stand out. Stand still.', 62, '5E1A2B', 'serifit', fit=600); c.txt(384, 1068, 'EVERYTHING 70% OFF UNTIL THERE IS NOTHING', 24, '5E1A2B', 'bold', sp=2, fit=640)
@poster('toy_kingdom', aged=.2, seed=10)
def _(c):
    c.grad('2A6CB0', '8AD0F0'); c.dots(0, 0, 768, 500, 90, 5, 'FFFFFF'); from make_prints import logo_toys; logo_toys(c, 384, 150, 92); c.poly([(140, 1152), (140, 560), (190, 500), (240, 560), (240, 700), (528, 700), (528, 560), (578, 500), (628, 560), (628, 1152)], 'D63680'); c.rect(240, 660, 288, 500, 'E8569A')
    for i in range(5): c.rect(240 + i * 62, 620, 42, 60, 'E8569A')
    c.rect(300, 860, 168, 300, '5E1A2B', 84); peeky(c, 384, 960, 52, bust=True); c.txt(384, 380, 'COME IN AND HIDE', 70, YEL, 'blackit', ow=6, oc=NAVY, fit=680); c.rect(0, 1080, 768, 72, YEL); c.txt(384, 1116, 'GROUND FLOOR · NEXT TO BELLAMY\'S', 30, NAVY, 'black')
@poster('volthouse', aged=.15, seed=11)
def _(c):
    c.grad('0A1230', '1C2B57'); [c.line([(384, 560), (384 + 900 * math.cos(a / 20 * 2 * math.pi), 560 + 900 * math.sin(a / 20 * 2 * math.pi))], '24407E', 6) for a in range(20)]
    for i in range(3):
        for j in range(3): x, y = 110 + i * 190, 290 + j * 145; c.rect(x, y, 176, 136, '17171B', 8, '85868C', 4); c.grad(['D63680', '1B9C97', 'EE7A24', '6F43AF', '5DBBE6', '3BA24E', 'D5322A', '2963C5', 'F6C62A'][i + j * 3], '17171B', x + 12, y + 12, 152, 112); c.ell(x + 88, y + 60, 16, 20, 'F3EFE8') if (i, j) != (1, 1) else peeky(c, x + 88, y + 58, 26, bust=True)
    from make_prints import logo_volt; logo_volt(c, 400, 140, 100); c.txt(384, 232, '100 SCREENS. ALL OF THEM ON.', 40, YEL, 'black', fit=680); c.txt(384, 905, 'SEE\nYOURSELF\nIN COLOR', 94, 'FFFFFF', 'blackit', lh=.95); c.txt(384, 1090, 'Robot vacuums from $49 — they find you.', 32, 'BFE6FA', 'bold')
@poster('film_quiet_floor', aged=.12, seed=12)
def _(c):
    c.grad('1A0A10', '5E1A2B'); c.poly([(300, 430), (468, 430), (700, 1152), (68, 1152)], '3A1018'); c.rect(300, 200, 168, 240, 'F1D9A0'); c.rect(366, 300, 36, 140, '17171B', 14); c.ell(384, 286, 17, 20, '17171B'); c.poly([(366, 430), (402, 430), (470, 900), (300, 900)], '17080C'); c.txt(384, 790, 'THE QUIET', 110, 'F1D9A0', 'serif', sp=6, fit=660); c.txt(384, 910, 'FLOOR', 160, 'F1D9A0', 'serif', sp=16, fit=660); c.txt(384, 1030, 'Everyone else got off the elevator.', 34, 'D9A0A0', 'hand'); c.txt(384, 1100, 'A FILM BY  I. MARSH    ·    TONIGHT 9:40', 22, 'D9A0A0', 'med', sp=3)
@poster('film_love_late', aged=.12, seed=13)
def _(c):
    c.grad('F9C8D6', 'F2A36B'); c.ell(384, 520, 270, 270, 'FFE9C2'); person(c, 280, 470, 46, top='2963C5', pose=1); person(c, 490, 480, 44, skin='8A5A3A', top='D5322A', hair='17171B', long=True, pose=-1); c.d.rectangle(c._b((0, 800, 768, 1152)), fill=hx('FFFFFF')); c.txt(384, 872, 'Running Late', 120, 'D5322A', 'serifit', fit=680); c.txt(384, 960, 'TO LOVE', 70, '1C2B57', 'black', sp=14); c.txt(384, 1040, 'She said seven. He heard eleven.', 34, '303138', 'hand'); c.txt(384, 1100, 'NOW SHOWING · SCREEN 1', 26, '1C2B57', 'bold', sp=3); c.txt(384, 120, '"I laughed. My wife looked at me." — The Courier', 25, '7E1B16', 'hand')
@poster('film_captain_toast', aged=.12, seed=14)
def _(c):
    c.grad('123A7A', '5DBBE6'); c.rays(384, 620, 18, '2A5AA6'); c.poly([(180, 560), (90, 1000), (320, 800)], RED); c.rect(210, 400, 348, 400, 'CF8B3F', 70); c.rect(240, 430, 288, 340, 'F5D29A', 50); c.ell(316, 570, 38, 46, 'FFFFFF'); c.ell(452, 570, 38, 46, 'FFFFFF'); c.ell(324, 578, 18, 22, '17171B'); c.ell(444, 578, 18, 22, '17171B'); c.d.pieslice(c._b((310, 600, 458, 740)), 0, 180, fill=hx('7E1B16')); c.rect(300, 330, 168, 90, YEL, 10); c.poly([(300, 340), (330, 290), (356, 340), (384, 280), (412, 340), (438, 290), (468, 340)], YEL); c.txt(384, 150, 'CAPTAIN\nTOAST', 140, 'FFFFFF', 'blackit', ow=9, oc=RED, sh=(8, 10), shc='0A1230', lh=.9, rot=3); c.txt(384, 960, '2: BURNT EDGES', 72, YEL, 'black', ow=5, oc=NAVY, fit=680); c.txt(384, 1070, 'KIDS EAT POPCORN FREE BEFORE NOON', 28, 'FFFFFF', 'bold')
@poster('little_echo', aged=.55, seed=15)
def _(c):
    c.grad('FBE3EC', 'F3A9C4'); [c.star((i * 173) % 768, (i * 277) % 1152, 22, 9, 5, 'FFFFFF') for i in range(34)]; c.txt(384, 110, 'LITTLE', 90, 'FFFFFF', 'serifit', ow=6, oc='D63680'); c.txt(384, 220, 'ECHO', 170, 'FFFFFF', 'serifit', ow=8, oc='D63680', sp=8)
    c.poly([(290, 700), (478, 700), (570, 1000), (198, 1000)], 'F6C62A'); c.rect(300, 600, 168, 130, 'F6C62A', 40); c.ell(384, 500, 120, 126, 'F5C9A8'); c.d.pieslice(c._b((252, 350, 516, 600)), 170, 370, fill=hx('C8763C')); [c.ell(x, 560, 40, 62, 'C8763C') for x in (268, 500)]; [(c.ell(x, 505, 21, 25, 'FFFFFF'), c.ell(x, 508, 14, 18, '3E86C8'), c.ell(x, 508, 7, 9, '17171B'), c.ell(x - 5, 500, 5, 5, 'FFFFFF')) for x in (340, 428)]; [c.ell(x, 552, 20, 12, 'F29AA6') for x in (314, 454)]; c.d.arc(c._b((356, 530, 412, 578)), 10, 170, fill=hx('B03048'), width=10); c.ell(384, 660, 20, 20, 'FFFFFF', 'D63680', 5)
    c.rect(470, 330, 260, 110, 'FFFFFF', 40); c.poly([(510, 430), (560, 430), (500, 475)], 'FFFFFF'); c.txt(600, 385, '"Hello!\nGood luck!"', 36, 'D63680', 'serifit'); c.txt(384, 1050, 'WHISPER TO HER. SHE NEVER FORGETS.', 34, 'A02060', 'black', fit=690); c.txt(384, 1105, '$19.99 · 3 phrases · batteries included', 25, 'A02060', 'bold')
@poster('bean_there', aged=.2, seed=16)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('143F3C')); c.ell(384, 560, 270, 270, '1B9C97'); c.poly([(250, 420), (518, 420), (480, 760), (288, 760)], 'FBF3DA'); c.rect(234, 396, 300, 44, 'FFFFFF', 14); c.poly([(262, 520), (506, 520), (492, 640), (276, 640)], 'B78858'); c.txt(384, 580, 'you', 54, 'FFFFFF', 'hand'); [c.line([(320 + i * 64 + math.sin(t * .5) * 12, 370 - t * 9) for t in range(16)], 'BFE0DC', 9) for i in range(3)]; c.txt(384, 130, 'Stay a while.', 110, 'FFE9C2', 'serifit', fit=660); c.txt(384, 920, 'BEAN THERE', 90, 'FFE9C2', 'black'); c.txt(384, 1010, 'Refills until we close.', 38, 'BFE0DC', 'hand')
@poster('cctv_notice', aged=.3, seed=17)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('F3EEE4')); c.rect(0, 0, 768, 300, NAVY); c.txt(384, 110, 'FOR YOUR SAFETY', 78, 'FFFFFF', 'black', fit=680); c.txt(384, 215, 'YOU ARE BEING WATCHED', 60, YEL, 'black', fit=680); c.ell(384, 610, 220, 220, 'C2C4C8'); c.ell(384, 610, 190, 190, '26262C'); c.ell(384, 610, 130, 130, '3A3D48'); c.ell(384, 610, 84, 84, '0B0C12'); c.ell(384, 610, 26, 26, 'FF2B1E'); c.ell(320, 540, 34, 24, 'FFFFFF'); c.txt(384, 920, '24 cameras. 24 hours.', 60, NAVY, 'bold', fit=640); c.txt(384, 1010, 'Please wave.', 48, '303138', 'hand'); c.txt(384, 1095, 'MERRYFIELD SECURITY · EXT. 208', 26, '85868C', 'bold')
@poster('duty_roster', aged=.75, seed=18)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('FBF8EC')); c.txt(384, 70, 'STAFF POSITIONS — 1997 REVIEW', 40, '17171B', 'mono', fit=680); c.line([(40, 110), (728, 110)], '17171B', 4)
    rows = [('NIGHT SECURITY (2)', 'reduce to 1'), ('JANITORIAL (6)', 'reduce to 3'), ('DISPLAY DEPT. (4)', 'eliminated'), ('PROMOTIONS (3)', 'eliminated'), ('ESCALATOR ATTENDANT', 'eliminated'), ('ORGANIST, SEASONAL', 'eliminated'), ('MASCOT (1)', 'position eliminated'), ('INFO DESK (2)', 'keep'), ('PARKING (3)', 'keep')]
    for i, (a, b) in enumerate(rows): y = 170 + i * 84; c.txt(50, y, a, 28, '26262C', 'mono', 'lm'); c.txt(718, y, b, 28, '26262C', 'mono', 'rm'); c.line([(40, y + 42), (728, y + 42)], 'B5B0A0', 2)
    c.txt(420, 980, 'who took my mug (daisies)', 46, '2A2A8A', 'hand', rot=4); c.txt(384, 1090, 'POST IN BREAK ROOM', 26, '85868C', 'mono')
@poster('monster_burger', aged=.25, seed=19)
def _(c):
    from make_prints import brand_icon; c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('C8281F')); c.rays(384, 600, 22, 'D8483C'); brand_icon(c, 'burger', 384, 620, 250); c.txt(384, 120, 'THE MERRYFIELD', 100, YEL, 'blackit', ow=6, oc='5E1210', fit=660); c.txt(384, 250, 'MONSTER', 180, 'FFFFFF', 'blackit', ow=8, oc='5E1210'); c.star(620, 400, 96, 72, 14, YEL); c.txt(620, 400, '5\nPOUNDS', 40, RED, 'black', rot=10, lh=.95); c.txt(384, 920, 'FINISH IT IN 30 MIN: IT\'S FREE', 48, 'FFFFFF', 'black', fit=690); c.txt(384, 990, 'DON\'T: WE TAKE A PHOTO', 48, YEL, 'black', fit=690); c.txt(384, 1080, 'Hall of Shame inside. 0 winners since 1991.', 28, 'FFD9B0', 'bold')
@poster('arcade_night', aged=.25, seed=20)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('160A30')); [c.line([(384 + (i - 8) * 30, 640), (384 + (i - 8) * 190, 1152)], 'D63680', 4) for i in range(17)]; [c.line([(0, 640 + k * k * 9), (768, 640 + k * k * 9)], 'D63680', 4) for k in range(8)]; c.ell(384, 460, 200, 200, 'EE7A24'); [c.rect(150, 480 + i * 34, 468, 6 + i * 3, '160A30') for i in range(6)]; c.d.rectangle(c._b((0, 632, 768, 648)), fill=hx('5DE0FF')); c.txt(384, 110, 'ALL-NIGHT', 110, '5DE0FF', 'blackit', fit=680); c.txt(384, 230, 'ARCADE', 160, 'FF5FB0', 'blackit', ow=5, oc='FFFFFF', fit=680); c.rect(70, 840, 628, 230, '160A30', 20, YEL, 6); c.txt(384, 900, 'TURBO GRANNY FINALS', 48, YEL, 'black', fit=580); c.txt(384, 970, 'High score stays on the wall.', 34, 'FFFFFF', 'bold'); c.txt(384, 1026, 'So does your picture.', 34, '5DE0FF', 'hand')
@poster('contestants', w=1152, h=768, aged=.6, seed=21)
def _(c):
    c.d.rectangle(c._b((0, 0, 1152, 768)), fill=hx('0F6B66')); c.rect(16, 16, 1120, 736, None, 16, YEL, 8); c.txt(576, 82, "MEET YOUR WINDOW STARS!", 70, YEL, 'blackit', ow=5, oc='0A1230', fit=1040)
    T = [('DALE', 'D5322A', '3A2A20'), ('KIM', '6F43AF', '17171B'), ('TRISH', 'EE7A24', 'C8963C'), ('MARCUS', '2963C5', '17171B'), ('JOANNE', '3BA24E', 'A8522A'), ('BERNIE', 'B78858', 'C2C4C8'), ('NELL', 'F088AF', 'C8963C'), ('', '', '')]; S = ['E3AC84', 'F0C8A0', 'F3D0B0', '6A4025', 'F0C8A0', 'E3AC84', 'F5D0B4', '']
    for i, (n, q, h) in enumerate(T):
        x, y = 60 + i % 4 * 262, 140 + i // 4 * 290; c.rect(x, y, 244, 270, 'FBF3DA', 8); c.grad('BFE6FA', '8FC1EA', x + 14, y + 14, 216, 190)
        if n: person(c, x + 122, y + 92, 34, S[i], h, q, arms=False, legs=False, long=n in ('KIM', 'TRISH', 'NELL')); c.rect(x, y + 204, 244, 66, 'FBF3DA', 8)
        else: c.rect(x + 14, y + 14, 216, 190, '8F9A9A'); c.txt(x + 122, y + 108, 'NO\nSHOW', 54, 'C9D2D2', 'black', rot=12)
        c.d.rectangle(c._b((x, y + 270, x + 244, y + 290)), fill=hx('0F6B66')); c.txt(x + 34, y + 238, str(i + 1), 46, RED, 'serif'); c.txt(x + 146, y + 238, n or '- - -', 34, NAVY, 'black', fit=160)
@poster('history', aged=.6, seed=22)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('E3D3AE')); c.rect(24, 24, 720, 1104, None, 0, '6A4025', 5); c.txt(384, 100, 'What was here before', 68, '3A2410', 'serifit', fit=620); c.rect(90, 170, 588, 400, 'BCA878'); c.poly([(230, 560), (230, 360), (384, 230), (538, 360), (538, 560)], '7A6238'); c.poly([(350, 270), (384, 190), (418, 270)], '6A5230'); c.rect(380, 176, 7, 46, '3A2410'); c.rect(368, 190, 31, 7, '3A2410'); c.rect(352, 460, 64, 110, '3A2410', 30); [c.rect(x, 420, 34, 70, 'E3D3AE', 16) for x in (268, 466)]; c.para(80, 620, "In 1891 the farm families of Merry Field raised a small chapel by hand. When the mall was built in 1991 they asked only that it not be torn down.\n\nSo it wasn't. Look down: through the glass floor of the atrium you can still see the light they left on.", 33, 610, '3A2410', 'serifr', 1.42)
@poster('danny', aged=.22, seed=23, folds=False)
def _(c):
    # his own work: his own face, printed at the copy shop, once
    c.grad('5E1D1A', '6E2420'); photo(c, 'ui_gallery_pointing', (55, 20, 535, 590), 0, 210, 768, 912, sat=.55, dark=1.25, ink=(.98, .90, .80), dots=5, fade=150)
    c.txt(384, 118, 'Danny', 178, 'F1E4C8', 'blackit', ow=7, oc='2A0D0B'); c.txt(384, 262, 'IS HERE', 124, 'E3A81C', 'blackit', ow=6, oc='2A0D0B')
    c.d.rectangle(c._b((0, 1010, 768, 1152)), fill=hx('171311')); c.txt(384, 1060, 'new videos whenever', 46, 'EFE6D2', 'hand'); c.txt(384, 1116, '(proof print 1 of 1)', 28, '8E877A', 'mono')
@poster('safety', w=1152, h=768, aged=.6, seed=24)
def _(c):
    c.d.rectangle(c._b((0, 0, 1152, 768)), fill=hx('F3EEE4')); c.d.rectangle(c._b((0, 0, 1152, 130)), fill=hx('3BA24E')); c.txt(576, 66, 'DISPLAY FIGURE HANDLING', 70, 'FFFFFF', 'black', fit=1040)
    for i, t in enumerate(('Lift with two people.', 'Count them out.\nCount them in.', 'Keep the lights on\nwhile you work.', 'Do not turn\nyour back.')): x = 40 + i * 274; c.rect(x, 170, 254, 380, 'FFFFFF', 16, '1D5637', 5); c.ell(x + 127, 330, 100, 100, YEL); person(c, x + 127, 275, 15, legs=False, skin='F3EFE8', top='F3EFE8', hair='F3EFE8', face=False); c.txt(x + 30, 200, str(i + 1), 40, '1D5637', 'black'); c.txt(x + 127, 500, t, 25, '26262C', 'bold')
    c.txt(576, 630, 'DAYS SINCE LAST INCIDENT', 38, '26262C', 'black', 'mm'); c.rect(486, 660, 180, 90, '17171B', 10); c.txt(576, 705, '0', 80, 'FF4A38', 'mono')
@poster('band', aged=.7, seed=25)
def _(c):
    c.d.rectangle(c._b((0, 0, 768, 1152)), fill=hx('17171B')); c.ell(384, 520, 300, 300, 'D63680'); c.ell(384, 520, 230, 230, '17171B'); c.ell(384, 520, 160, 160, YEL); c.ell(384, 520, 60, 60, '17171B'); c.txt(384, 130, 'THE STILLS', 130, 'FFFFFF', 'black', fit=680, sp=4); c.txt(384, 920, 'NOBODY DANCES', 78, 'D63680', 'black', fit=680); c.txt(384, 1010, 'THE TOUR', 60, YEL, 'black', sp=14); c.txt(384, 1090, 'oct 4 · barn 9', 30, 'C2C4C8', 'mono')
def main(out):
    import sys, os
    only = os.environ.get('POSTERS'); 
    for n, (run, _) in P.items():
        if only and n not in only.split(','): continue
        run().convert('RGB').save(f'{out}/T_poster_{n}.jpg', quality=88)
    print('posters', len(P))
