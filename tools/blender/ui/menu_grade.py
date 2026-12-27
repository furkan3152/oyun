"""Lamps to picture: python menu_grade.py DIR NAME OUT.png --lamp 2 [--exp 1]"""
import sys, os, numpy as np
def exr(p):
    import bpy
    i = bpy.data.images.load(p, check_existing=False); i.colorspace_settings.name = 'Non-Color'; w, h = i.size; a = np.empty(w * h * i.channels, np.float32); i.pixels.foreach_get(a); a = a.reshape(h, w, i.channels)[::-1].copy(); bpy.data.images.remove(i); return a
def curve(x):
    """a print, not a lamp: a soft foot that keeps black black, a long shoulder that never burns out, colour that leaves with the light"""
    x = np.maximum(x, 0); l = (x * (.2126, .7152, .0722)).sum(-1, keepdims=True); f = lambda v: v * (1 + v * .06) / (1 + v * .92); y = f(l); c = x * (y / np.maximum(l, 1e-6)); d = np.clip((c.max(-1, keepdims=True) - .72) / .6, 0, 1); return np.clip(c + (y - c) * d * .8, 0, 1)
def srgb(x): return np.where(x <= .0031308, x * 12.92, 1.055 * np.maximum(x, 1e-8) ** (1 / 2.4) - .055)
GAIN = dict(base=.60, far=.50, lamp=1.7, board=1.0); EXP = 2.2      # menu_pack.py bakes these numbers into the sheets
def mix(d, n, lamp, exp=2.2, gain=None):
    g = {**GAIN, **(gain or {})}; s = exr(f'{d}/{n}_base.exr')[..., :3] * g['base'] + exr(f'{d}/{n}_far.exr')[..., :3] * g['far'] + (exr(f'{d}/{n}_board.exr')[..., :3] * g['board'] if os.path.exists(f'{d}/{n}_board.exr') else 0)
    for k in ([lamp] if isinstance(lamp, int) else lamp): s = s + exr(f'{d}/{n}_l{k}.exr')[..., :3] * g['lamp'] if k else s
    return srgb(curve(s * exp))
if __name__ == '__main__':
    from PIL import Image; import argparse; a = argparse.ArgumentParser(); a.add_argument('d'); a.add_argument('n'); a.add_argument('out'); a.add_argument('--lamp', default='2'); a.add_argument('--exp', type=float, default=EXP); a.add_argument('--base', type=float, default=.6); a.add_argument('--far', type=float, default=.5); a.add_argument('--key', type=float, default=1.7); a.add_argument('--board', type=float, default=1.); q = a.parse_args(); R = []
    for l in q.lamp.split(','): R.append(mix(q.d, q.n, int(l), q.exp, dict(base=q.base, far=q.far, lamp=q.key, board=q.board)))
    Image.fromarray((np.concatenate(R) * 255 + .5).astype(np.uint8)).save(q.out); print([round(float(np.percentile(r, p)), 3) for r in R for p in (50, 90, 99)])
