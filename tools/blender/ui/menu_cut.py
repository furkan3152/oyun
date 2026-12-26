"""Cuts the menu renders into what the menu loads: one whole picture (nothing on the plinths, lamps off) and, for each plinth, soft-edged columns to fade over it.
usage: python3 menu_cut.py renderdir"""
import os, sys, numpy as np
from PIL import Image, ImageFilter
SRC = sys.argv[1]; OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/UI'); X = [-688.9, -506.7, -302.2, -111.1, 93.3, 282.2, 488.9, 684.4]  # MainMenu.X
def load(n): return np.asarray(Image.open(os.path.join(SRC, n + '.png')).convert('RGB')).astype(float)
def smooth(t): t = np.clip(t, 0, 1); return t * t * (3 - 2 * t)
base = load('empty_off'); h, w = base.shape[:2]; k = h / 1080; Image.fromarray(base.astype('uint8')).save(os.path.join(OUT, 'menu_window.jpg'), quality=95, subsampling=0)
y = (np.arange(h) / k)[:, None]
def cut(n, i, name, top, full):
    im = load(n); a0 = int(round(w / 2 + (X[i] - 120) * k)); cw = int(round(240 * k)); c = im[:, a0:a0 + cw]; x = np.arange(cw)[None] / k; mid = [(X[i] - X[i - 1]) / 2 if i else 120, (X[i + 1] - X[i]) / 2 if i < 7 else 120]
    # neighbours stand closer than 240: fade out before the middle between two plinths
    l, r = 120 - min(mid[0], 118), 120 + min(mid[1], 118); a = smooth((x - l) / 16) * smooth((r - x) / 16) * smooth((y - top) / 60) * (1 if full else smooth((800 - y) / 50))
    if full: a = smooth(x / 56) * smooth((240 - x) / 56) * smooth((y - 20) / 60)  # the lit curtain fades out over the neighbour, who is the same in both pictures
    Image.fromarray(np.dstack([c, np.broadcast_to(a * 255, c.shape[:2])]).astype('uint8'), 'RGBA').save(os.path.join(OUT, f'menu_col_{i + 1}_{name}.png'))
def alone(n, i, name):
    """One plinth on black, for the ending screens: the plinth by its outline, what stands on it by its light. The curtain goes."""
    top = [562, 507, 543, 480, 535, 566, 498, 552][i]; im = load(n); a0 = int(round(w / 2 + (X[i] - 120) * k)); cw = int(round(240 * k)); c = im[:, a0:a0 + cw]; x = np.arange(cw)[None] / k - 120
    row = base[int((top + 60) * k):int((top + 90) * k), a0:a0 + cw].max(2).mean(0); on = row > (row[cw // 2] * .45 + 6); l = cw // 2
    while l > 0 and on[l]: l -= 1
    l = l / k - 124; r = l + 157  # the light comes from the left, only that edge is sure
    body = smooth((x - l + 2) / 3) * smooth((r + 2 - x) / 3) * smooth((706 - y) / 14); soft = np.asarray(Image.fromarray(c.max(2).astype('uint8')).filter(ImageFilter.GaussianBlur(2.2 * k))).astype(float); red = np.asarray(Image.fromarray(c[:, :, 0].astype('uint8')).filter(ImageFilter.GaussianBlur(1.6 * k))).astype(float); room = min(112, X[i + 1] - X[i] - 90) if i < 7 else 112
    item = np.maximum(np.clip((soft - 46) / 34, 0, 1), np.clip((red - 13) / 13, 0, 1)) * smooth((room - x) / 8) * smooth((118 - np.abs(x)) / 12) * smooth((y - 200) / 40); t = smooth((y - (top - 6)) / 5); a = body * t + item * (1 - t)
    Image.fromarray(np.dstack([c, a * 255]).astype('uint8'), 'RGBA').save(os.path.join(OUT, f'ending_{i + 1}_{name}.png'))
for n in ('empty_on', 'full_off', 'full_on'):
    for i in range(8): cut(n, i, n, 232, False)
for n in ('danny_back', 'danny_front'): cut(n, 7, n, 40, True)
for i in range(8): alone('empty_off', i, 'off'); alone('full_on', i, 'on')
