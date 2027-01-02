"""Sheets of menu_set.py -> the pictures of the menu: python menu_pack.py SHEETS [OUT] [parts]
SHEETS holds R L X (the street, right, left, far right), B (heads turned to you), C (they sit), H0 H1 H2 Kb Kf (who stands on eight), G1 G2 G3 (who stands at the end of the passage).
Every file is a finished picture of one state; the menu lays them over each other. All rectangles are those of MainMenu (P: 2520 x 1080)."""
import sys, os, json, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import menu_grade as G
from PIL import Image
K = 4 / 3                                                                           # pixels of the files per P
CROP = dict(R=(1160, 2230, 0, 1080), L=(0, 1190, 0, 1080), X=(2200, 2520, 0, 1080), B=(1200, 2100, 250, 450), C=(1180, 2140, 150, 1080), **{k: (1790, 2100, 150, 1080) for k in ('H0', 'H1', 'H2', 'Kb', 'Kf')}, **{k: (924, 1146, 120, 780) for k in ('G1', 'G2', 'G3')})
TINT = np.array((.93, 1.0, 1.10), np.float32)                                       # the lamps of the window are warm, not orange
X = [1248, 1335, 1445, 1518, 1633, 1706, 1830, 1919]; BOARD, WIN, SEATS, EIGHTH, WAY = (344, 188, 579, 834), (1161, 0, 1068, 1080), (1182, 150, 957, 930), (1845, 150, 255, 930), (924, 120, 222, 660); HEAD = (120, 285, 135)
class Sheets:
    """linear light on the canvas of the whole picture, one sheet after the other and forgotten again"""
    def __init__(s, d): s.d = d
    def raw(s, n, l): return G.exr(f'{s.d}/{n}_{l}.exr')[..., :3]
    def rest(s, n, far=1.):
        a = s.raw(n, 'base') * G.GAIN['base'] + s.raw(n, 'far') * (G.GAIN['far'] * far) + (s.raw(n, 'board') * G.GAIN['board'] if os.path.exists(f'{s.d}/{n}_board.exr') else 0)
        c = 1493 - px(CROP[n][0])                                                   # three pixels of polished door frame mirror the two lamps of the passage: true, and it looks like a mistake
        if 0 <= c < a.shape[1]: a[:, c:c + 7] = np.minimum(a[:, c:c + 7], .012)
        return a
    def lamp(s, n, k): return s.raw(n, f'l{k}') * TINT * G.GAIN['lamp']
def px(v): return int(round(v * K))
def cut(a, n, r):
    """rectangle r (P: x y w h) out of sheet n"""
    c = CROP[n]; x, y = px(r[0]) - px(c[0]), px(r[1]) - px(c[2]); w, h = px(r[2]), px(r[3]); assert x >= 0 and y >= 0 and x + w <= a.shape[1] and y + h <= a.shape[0], (n, r, a.shape); return a[y:y + h, x:x + w]
def out(lin): return G.srgb(G.curve(lin * G.EXP))
rng = np.random.default_rng(8)
def save(a, path, q=91, alpha=None):
    a = np.clip(a * 255 + rng.normal(0, .55, a.shape[:2] + (1,)), 0, 255)             # a breath of grain, so that the dark has no steps
    h, w = (a.shape[0] // 4) * 4, (a.shape[1] // 4) * 4; im = Image.fromarray(a[:h, :w].round().astype(np.uint8))
    if alpha is not None: im.putalpha(Image.fromarray((np.clip(alpha[:h, :w], 0, 1) * 255).round().astype(np.uint8))); im.save(path + '.png', optimize=True)
    else: im.save(path + '.jpg', quality=q, subsampling=0, optimize=True)
def edge(n, feather, lo=True, hi=True):
    t = np.arange(n) + .5; e = np.ones(n)
    if lo: e = np.minimum(e, t / feather)
    if hi: e = np.minimum(e, (n - t) / feather)
    e = np.clip(e, 0, 1); return (e * e * (3 - 2 * e)).astype(np.float32)
def main(d, o, only=None):
    S = Sheets(d); do = lambda p: only is None or p in only; H, W = px(1080), px(2520)
    if do('window'):
        a = np.zeros((H, W, 3), np.float32); w = np.zeros((1, W, 1), np.float32)
        for n in 'LRX':
            if not os.path.exists(f'{d}/{n}_base.exr'): continue
            s = S.rest(n); x = px(CROP[n][0]); e = edge(s.shape[1], 34, n != 'L', n != 'X')[None, :, None] + 1e-4; a[:s.shape[0], x:x + s.shape[1]] += s[:H, :W - x] * e[:, :W - x]; w[:, x:x + s.shape[1]] += e[:, :W - x]
        a /= np.maximum(w, 1e-4); p = out(a) * edge(W, 90)[None, :, None]
        b = [px(v) for v in BOARD]; save(p[b[1]:b[1] + b[3], b[0]:b[0] + b[2]], f'{o}/menu_board')
        m = 22                                                                      # the board is a picture of its own and moves: behind its rim goes on what is beside it
        x0, x1, y0, y1 = b[0], b[0] + b[2], b[1], b[1] + b[3]; p[y0:y1, x0:x0 + m] = p[y0:y1, x0 - m:x0][:, ::-1]; p[y0:y1, x1 - m:x1] = p[y0:y1, x1:x1 + m][:, ::-1]; p[y0:y0 + m, x0:x1] = p[y0 - m:y0, x0:x1][::-1]; p[y1 - m:y1, x0:x1] = p[y1:y1 + m, x0:x1][::-1]
        save(p, f'{o}/menu_window', 92)
    if do('lamp'):
        s = S.rest('R'); e = edge(px(WIN[2]), 46)[None, :, None]
        for k in range(1, 9): save(out(cut(s, 'R', WIN) + cut(S.lamp('R', k), 'R', WIN) * e), f'{o}/menu_lamp_{k}')
    if do('head'):
        s = S.rest('B'); h = (px(HEAD[2]), px(HEAD[0])); al = np.minimum(edge(h[0], 20)[:, None], edge(h[1], 14)[None])
        for i in range(7):
            r = (X[i] - HEAD[0] / 2 + (14 if i == 5 else 0), HEAD[1], HEAD[0], HEAD[2])
            m = max(0, px(CROP['B'][0]) - px(r[0])); b = al.copy(); pad = lambda v: np.pad(cut(v, 'B', (r[0] + m / K, r[1], r[2] - m / K, r[3])), ((0, 0), (h[1] - px(r[2] - m / K), 0), (0, 0)), 'edge')      # the first one stands so near the frame that the sheet ends beside him
            if m: b[:, :m] = 0; b[:, m:m + 14] *= edge(28, 14)[None, :14]
            for l in {0, i, i + 1, i + 2}: save(out(pad(s) + (pad(S.lamp('B', l)) if l else 0)), f'{o}/menu_head_{i + 1}_{l}', alpha=b)
    if do('sit'):
        s = S.rest('C'); e = np.minimum(edge(px(SEATS[2]), 40)[None], edge(px(SEATS[3]), 40, True, False)[:, None])[..., None]; r0 = cut(S.rest('R'), 'R', SEATS)
        for k in range(0, 9): v = cut(s, 'C', SEATS) + (cut(S.lamp('C', k), 'C', SEATS) if k else 0); save(out(r0 * (1 - e) + v * e), f'{o}/menu_sit_{k}', 90)
    if do('eight'):
        for n, f in (('H0', 'hand0'), ('H1', 'hand1'), ('H2', 'hand2'), ('Kb', 'back'), ('Kf', 'front')):
            if not os.path.exists(f'{d}/{n}_base.exr'): continue
            s = S.rest(n); r = cut(S.rest('R'), 'R', EIGHTH); e = np.minimum(edge(px(EIGHTH[2]), 26)[None], edge(px(EIGHTH[3]), 30, True, False)[:, None])[..., None]
            t = np.clip((np.arange(px(EIGHTH[3])) / K + EIGHTH[1] - 330) / 300, 0, 1)[:, None, None].astype(np.float32); near = .46 + .54 * t * t * (3 - 2 * t)      # his head is half a metre under the lamp: a lens would close there
            for k in (0, 7, 8): v = cut(s, n, EIGHTH) + (cut(S.lamp(n, k), n, EIGHTH) * (near if k == 8 else 1) if k else 0); q = r + (cut(S.lamp('R', k), 'R', EIGHTH) if k else 0); save(out(q * (1 - e) + v * e), f'{o}/menu_eight_{f}_{k}')
    if do('way'):
        r = cut(S.rest('L'), 'L', WAY); e = np.minimum(edge(px(WAY[2]), 8)[None], edge(px(WAY[3]), 24)[:, None])[..., None]; save(out(r * (1 - e) + cut(S.rest('L', .04), 'L', WAY) * e), f'{o}/menu_way_0')
        for k in (1, 2, 3):
            if os.path.exists(f'{d}/G{k}_base.exr'): save(out(r * (1 - e) + cut(S.rest(f'G{k}'), f'G{k}', WAY) * e), f'{o}/menu_way_{k}')
    if do('haze'):
        from scipy.ndimage import gaussian_filter as gf
        h, w = 820, 420; y, x = np.mgrid[0:h, 0:w].astype(np.float32); y /= h; x = (x - w / 2) / (w / 2)
        for k in range(3):
            n = sum(gf(np.random.default_rng(80 + k * 9 + j).normal(size=(h, w)), (s * 1.7, s), mode='wrap') * s * g for j, (s, g) in enumerate(((56, 1.), (24, .6), (10, .3)))); n = (n - n.mean()) / n.std(); half = .10 + .52 * y; c = np.exp(-(x / half) ** 2 * 1.6) * np.clip((y - .045) * 14, 0, 1) * np.exp(-y * 2.1) * np.clip((1 - y) * 3, 0, 1)
            a = np.clip(c * (.62 + .30 * n), 0, 1) * .17; save(np.ones((h, w, 3)) * np.array((1., .86, .64)), f'{o}/menu_haze_{k}', alpha=a)
if __name__ == '__main__':
    d = sys.argv[1]; o = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, '../../../game/Assets/Art/UI'); main(d, o, sys.argv[3].split(',') if len(sys.argv) > 3 else None)
