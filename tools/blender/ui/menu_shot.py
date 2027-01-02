"""The menu as the game shows it, from the files of the game: python menu_shot.py OUT.png [--w 1920 --h 1080] [--lamp 1] [--size 1] [--turned 0] [--eight hand1] [--way 1] [--sit] [--note "..."] [--photo x.jpg] [--bare]
Same rectangles, fonts and order as MainMenu (UI/Views/SceneViews.cs). For looking, not for the game."""
import os, argparse, numpy as np
from PIL import Image, ImageDraw, ImageFont
UI = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/UI'); X = [1248, 1335, 1445, 1518, 1633, 1706, 1830, 1919]; NAMES = ['Continue', 'New Game', 'Two Players', 'Modes', 'Settings', 'Wipe My Memory', 'Quit', '']; ORDER = [3, 6, 1, 5, 2, 7, 4]
def shot(w=1920, h=1080, lamp=1, size=1., turned=0, eight=None, way=0, sit=False, note=None, photo=None, visits=0, bare=False, ring=False):
    k = h / 1080; W = w / k; left = (W - 2520) / 2 if W >= 2520 else -min((2520 - W) / 2, 344 - 36); im = Image.new('RGB', (w, h))
    def pic(n, r, a=1.):
        p = next((q for q in (f'{UI}/{n}.jpg', f'{UI}/{n}.png') if os.path.exists(q)), None)
        if not p: return
        x0, y0, x1, y1 = [round(v * k) for v in (left + r[0], r[1], left + r[0] + r[2], r[1] + r[3])]; i = Image.open(p).convert('RGBA').resize((x1 - x0, y1 - y0), Image.LANCZOS); m = i.getchannel('A').point(lambda v: int(v * a)); im.paste(i.convert('RGB'), (x0, y0), m)
    pic('menu_window', (0, 0, 2520, 1080)); WIN, SE, E8 = (1161, 0, 1068, 1080), (1182, 150, 957, 930), (1845, 150, 255, 930)
    if sit: pic('menu_sit_0', SE)
    if lamp: pic(f'menu_sit_{lamp}' if sit else f'menu_lamp_{lamp}', SE if sit else WIN)
    if not sit:
        for i in ORDER[:turned]: r = (X[i - 1] - 60 + (14 if i == 6 else 0), 285, 120, 135); pic(f'menu_head_{i}_0', r); abs(lamp - i) < 2 and lamp and pic(f'menu_head_{i}_{lamp}', r)
    if eight: pic(f'menu_eight_{eight}_0', E8); lamp in (7, 8) and pic(f'menu_eight_{eight}_{lamp}', E8)
    if way: pic(f'menu_way_{way}', (924, 120, 222, 660))
    if lamp:
        g = (1240, 170, 830, 515); q = [round(v * k) for v in (left + g[0], g[1], left + g[0] + g[2], g[1] + g[3])]; before = im.copy(); [pic(f'menu_haze_{n}', (X[lamp - 1] - 210, 170, 420, 820), a) for n, a in ((0, .75), (1, .4))]; pane = im.crop(q); im.paste(before); im.paste(pane, q[:2])
    if bare: return im
    B = (344, 188, 579, 834); pic('menu_board', B); d = ImageDraw.Draw(im); F = lambda n, s: ImageFont.truetype(f'{UI}/Fonts/{n}.ttf', max(6, round(s * k))); P = lambda x, y: ((left + B[0] + x) * k, (B[1] + y) * k); free = 834 - 78 - 26; nh = 26 * size if note else 0; rh = min(49 * size, (free - nh) / 8); num = 44 * size if size < 1.5 else 0
    for i in range(8):
        y = 78 + i * rh + (nh if i else 0) + rh / 2; on = i + 1 == lamp; x = 26 + 22
        if on: a, b = P(26 + 8, y); r = 6 * k; d.ellipse((a - r, b - r, a + r, b + r), fill='#e3a81c')
        if num or i == 7: d.text(P(x, y), str(i + 1), font=F('Onest-SemiBold', 31 * size * .8), fill='#e3a81c' if on else '#b39a66', anchor='lm')
        d.text(P(x + num, y), NAMES[i], font=F('Onest-SemiBold', min(31 * size, (527 - 28 - num) / (.6 * max(1, len(NAMES[i]))))), fill='#fff6e2' if on else '#6a6457' if i == 0 and not note else '#c9c0ab', anchor='lm')
    if note: d.text(P(26 + num + 22, 78 + rh - 5 * size), note, font=F('Onest-Regular', 20 * size), fill='#b9ad92', anchor='lt')
    top = 78 + 8 * rh + nh + 14; room = 834 - 26 - top - 34; ph = min(room, 196)
    high = min(room + 20, (579 - 76) * 52 / 121); wide = high * 121 / 52
    if not photo and high > 120:
        px, py = (579 - wide) / 2, top + max(0, (room + 34 - high) / 2); pic('menu_plan', (B[0] + px, B[1] + py, wide, high)); at = lambda m: P(px + (m[0] + 38) / 121 * wide, py + (m[1] + 26) / 52 * high); O = [(68, 0), (54, 0), (40, 1), (26, 6), (12, 7), (-2, 6), (-12, 0), (-17.4, -5.6)]
        for m, r, c in ([(O[min(visits, 8) - 1], 5, '#efe6d2')] if visits else []) + [((-20, -7), 7, '#e3a81c')]: u, v = at(m); d.ellipse((u - r * k, v - r * k, u + r * k, v + r * k), fill=c)
        u, v = at((-20, -7)); d.text((u + 14 * k, v), 'You Are Here', font=F('Onest-SemiBold', min(19 * size, 22)), fill='#d9b45c', anchor='lm')
    if photo and ph > 84:
        pw = ph * 16 / 9; f = Image.new('RGB', (round(pw * k), round(ph * k)), '#cfc7b4'); q = Image.open(photo).convert('RGB').resize((round((pw - 12) * k), round((ph - 12) * k)), Image.LANCZOS); f.paste(Image.fromarray((np.asarray(q) * (.81, .776, .706)).astype(np.uint8)), (round(6 * k), round(6 * k))); m = Image.new('L', f.size, 255).rotate(1.4, expand=True, resample=Image.BICUBIC); f = f.rotate(1.4, expand=True, resample=Image.BICUBIC); a, b = P(578 / 2, top + (room - ph) / 2 + ph / 2); im.paste(f, (round(a - f.width / 2), round(b - f.height / 2)), m); d.text(P(578 / 2, top + (room - ph) / 2 + ph + 21), 'L A S T   S E E N', font=F('Onest-SemiBold', min(20 * size, 24)), fill='#b9ad92', anchor='mm')
    f = F('Corben-Bold', 94 * min(size, 1.3)); [d.text((72 * k + o, 40 * k + o), '1 watching', font=f, fill=c) for o, c in ((2, '#000000'), (0, '#ffffff'))]; return im
if __name__ == '__main__':
    a = argparse.ArgumentParser(); a.add_argument('out'); [a.add_argument('--' + n, type=t, default=v) for n, t, v in (('w', int, 1920), ('h', int, 1080), ('lamp', int, 1), ('size', float, 1.), ('turned', int, 0), ('eight', str, None), ('way', int, 0), ('visits', int, 0), ('note', str, None), ('photo', str, None))]; a.add_argument('--sit', action='store_true'); a.add_argument('--bare', action='store_true'); q = vars(a.parse_args()); o = q.pop('out'); shot(**q).save(o, quality=92)
