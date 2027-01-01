"""Sheets of key_set.py -> the key picture: python key_grade.py DIR NAME OUT.png [--w 2560] [--base .75 ...]"""
import sys, os, argparse, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); import menu_grade as G
from scipy.ndimage import gaussian_filter as gf
from PIL import Image
GAIN = dict(base=.80, l8=1.6, throw=1.05, title=.74, eye=1., rim=3.0, face=.17, him=.14, inside=.45, exp=2.2, glow=.10, red=.17)      # red: a tally light the size of a pinhead, never an eye that glows; face: a guess, never a lit face
TINT = np.array((.93, 1.0, 1.10), np.float32)
def grade(d, n, left=.2925, chin=.76, **k):
    g = {**GAIN, **k}; R = lambda l: G.exr(f'{d}/{n}_{l}.exr'); z = R('z')[..., 0]; H = z.shape[0]; px = H / 1440; him = gf((z < 3.2).astype(np.float32), .6 * px + .3)[..., None]
    left = 0 if z.shape[1] == H else left      # the dark way beside the shop is only in the wide picture
    W = z.shape[1]; X = np.arange(W, dtype=np.float32)[None, :, None] / W; deep = gf(((z > 10.72) & (z < 40)).astype(np.float32), .8 * px + .3)[..., None]      # who stands behind the glass stays a shape
    room = R('base')[..., :3] * g['base'] + (R('l8')[..., :3] * g['l8'] + R('throw')[..., :3] * g['throw'] * (1 - deep * (1 - g['inside']))) * TINT; face = (R('rim')[..., :3] * g['rim'] + R('face')[..., :3] * g['face']) * TINT * np.clip((X - .012) / .05, 0, 1); Y = np.arange(H, dtype=np.float32)[:, None, None] / H; t = np.clip((Y - chin) / .125, 0, 1); face = face * (1 - .975 * t * t * (3 - 2 * t))      # below the chin he goes into the dark: a head, and then nothing one could measure
    foot = np.clip((Y - .772) * 90, 0, 1); q = np.clip((X - .10) / .42, 0, 1); room = room * (1 - foot * .72 * (1 - q * q * (3 - 2 * q))); way = np.clip((left - X) * 400, 0, 1) * (1 - foot); room = room * (1 - way * .45); grey = room.min(-1, keepdims=True) * np.array((1.15, .9, .65)); room = room * (1 - way) + np.minimum(np.minimum(room, grey * 1.6), .006) * way      # there is one coloured light in this picture, and it is not the exit
    x = room * (1 - him) + room * him * g['him'] + face + R('title')[..., :3] * TINT * g['title']
    y = np.minimum(x, 1.2) * (1 - him); x = x + (sum(np.stack([gf(y[..., c], s * px) for c in range(3)], -1) * w for s, w in ((14, .4), (60, .35), (190, .25)))) * g['glow']      # the air in front of a lit window
    e = R('eye')[..., :3].max(-1); e = np.minimum(e, 4.); x = x + e[..., None] * np.array((.55, .012, .006)) * g['red']; b = sum(gf(e, s * px) * w for s, w in ((5, 1.2), (16, 1.6), (52, 2.6))); x = x + b[..., None] * np.array((.55, .018, .008)) * g['red']                                         # the small red light: it burns, and the cloth round it knows
    yy, xx = np.mgrid[0:H, 0:z.shape[1]]; r = np.hypot((xx / z.shape[1] - .5) * 1.0, (yy / H - .5) * .8); x = x * (1 - np.clip(r - .34, 0, 1) * 1.1)[..., None]
    return G.srgb(G.curve(x * g['exp']))
if __name__ == '__main__':
    a = argparse.ArgumentParser(); a.add_argument('d'); a.add_argument('n'); a.add_argument('out'); a.add_argument('--w', type=int, default=0); a.add_argument('--left', type=float, default=.2925); a.add_argument('--chin', type=float, default=.76); [a.add_argument('--' + k, type=float, default=v) for k, v in GAIN.items()]; q = vars(a.parse_args()); d, n, o, w = [q.pop(k) for k in ('d', 'n', 'out', 'w')]; f = grade(d, n, **q)
    f = np.clip(f * 255 + np.random.default_rng(1).normal(0, .8, f.shape[:2] + (1,)), 0, 255).round().astype(np.uint8); i = Image.fromarray(f); i = i.resize((w, round(w * i.height / i.width)), Image.LANCZOS) if w else i; i.save(o, **({} if o.endswith('png') else dict(quality=93, subsampling=0)))
