"""Direct light at a point, by the numbers the game uses: URP falloff, cones, and walls that stop it. No bounce, no furniture. Layout space."""
import math
import numpy as np
WHITE_K = 4300.   # the camera is balanced between a shop tube and a bulb: 4300 K is plain white, 2700 K is warm, 6500 K is cold

def _xy(T):
    T = float(np.clip(T, 1667, 25000)); x = -.2661239e9 / T**3 - .2343589e6 / T**2 + .8776956e3 / T + .179910 if T < 4000 else -3.0258469e9 / T**3 + 2.1070379e6 / T**2 + .2226347e3 / T + .240390
    y = -1.1063814 * x**3 - 1.34811020 * x**2 + 2.18555832 * x - .20219683 if T < 2222 else -.9549476 * x**3 - 1.37418593 * x**2 + 2.09137015 * x - .16748867 if T < 4000 else 3.0817580 * x**3 - 5.87338670 * x**2 + 3.75112997 * x - .37001483
    return x, y
BRAD = np.array([[.8951, .2664, -.1614], [-.7502, 1.7135, .0367], [.0389, -.0685, 1.0296]]); XYZ2RGB = np.array([[3.2404542, -1.5371385, -.4985314], [-.9692660, 1.8760108, .0415560], [.0556434, -.2040259, 1.0572252]])
def kelvin(T, white=WHITE_K):
    """linear sRGB of a black body seen by a camera balanced for `white`, brightest channel = 1"""
    f = lambda t: (lambda x, y: np.array([x / y, 1, (1 - x - y) / y]))(*_xy(t)); D = np.array([.95047, 1, 1.08883]); s = BRAD @ f(white); d = BRAD @ D; c = XYZ2RGB @ (np.linalg.inv(BRAD) @ ((BRAD @ f(T)) * d / s)); c = np.maximum(c, .0); return c / c.max()
def srgb(c): c = np.asarray(c, float); return np.where(c <= .0031308, c * 12.92, 1.055 * np.power(np.maximum(c, 1e-9), 1 / 2.4) - .055)
def lin(h): c = np.array([int(h.lstrip('#')[i:i + 2], 16) / 255 for i in (0, 2, 4)]); return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)
def hexof(c): return '#' + ''.join(f'{int(round(v * 255)):02x}' for v in np.clip(srgb(c), 0, 1))
def hue(h):
    r, g, b = lin(h); m, n = max(r, g, b), min(r, g, b)
    if m - n < 1e-6: return 0., 0.
    d = m - n; k = ((g - b) / d) % 6 if m == r else (b - r) / d + 2 if m == g else (r - g) / d + 4; return k * 60, d / m

class Walls:
    """walls and blocks of the layout as axis-aligned plates, storey slabs with their holes"""
    def __init__(s, L):
        X, Z = [], []
        for w in L['walls']: (X if w['axis'] == 'x' else Z).append((w['c'], w['a'], w['b'], w['y0'], w['y1']))
        B = L['blocks']
        for b in (B.values() if isinstance(B, dict) else B):
            x0, z0, x1, z1 = b['rect']; y0, y1 = b['y'], b['y'] + b['h']; e = .02; X += [(z0 + e, x0, x1, y0, y1), (z1 - e, x0, x1, y0, y1)]; Z += [(x0 + e, z0, z1, y0, y1), (x1 - e, z0, z1, y0, y1)]
        s.X, s.Z = np.array(X, float), np.array(Z, float); st = L['storeys'] if 'storeys' in L else {}; s.slabs = []
        ys = {'G': 0., 'F': 5., 'C': 10., 'R': 13.}
        for k, y in ys.items(): s.slabs.append((y - .1, [h['rect'] for h in L['holes'] if h['storey'] == k]))
    def clear(s, a, b):
        """does the straight line from a to b meet nothing?"""
        a, b = np.asarray(a, float), np.asarray(b, float); d = b - a
        for W, i, j in ((s.X, 2, 0), (s.Z, 0, 2)):
            if abs(d[i]) < 1e-9: continue
            t = (W[:, 0] - a[i]) / d[i]; ok = (t > 1e-3) & (t < 1 - 1e-3); u, y = a[j] + d[j] * t, a[1] + d[1] * t
            if np.any(ok & (u > W[:, 1]) & (u < W[:, 2]) & (y > W[:, 3]) & (y < W[:, 4])): return False
        for y, holes in s.slabs:
            if (a[1] - y) * (b[1] - y) < 0:
                t = (y - a[1]) / d[1]; x, z = a[0] + d[0] * t, a[2] + d[2] * t
                if not any(r[0] <= x <= r[2] and r[1] <= z <= r[3] for r in holes): return False
        return True
def falloff(d2, rng):
    """URP punctual light: 1/d2 with the smooth window that reaches zero at the range"""
    f = d2 / (rng * rng); return max(0., 1 - f * f) ** 2 / max(d2, .01)
def one(l, p, W=None, n=(0, 1, 0)):
    """radiance of a white matt surface at p lit by l = {pos, dir, i, range, angle, inner}. n None: averaged over directions, for a body"""
    q = np.asarray(l['pos'], float); d = np.asarray(p, float) - q; d2 = float(d @ d); r = l.get('range', 8)
    if d2 >= r * r: return 0.
    k = falloff(d2, r) * l['i']; u = d / max(math.sqrt(d2), 1e-6)
    if l.get('angle'):
        v = np.asarray(l.get('dir', (0, -1, 0)), float); v /= np.linalg.norm(v); c = float(u @ v); co, ci = math.cos(math.radians(l['angle'] / 2)), math.cos(math.radians(l.get('inner', l['angle'] * .5) / 2)); k *= min(max((c - co) / max(ci - co, 1e-4), 0), 1) ** 2
    k *= .5 if n is None else max(0., float(-u @ np.asarray(n, float)))
    return 0. if k < 1e-5 or (W is not None and not W.clear(q, p)) else k
def total(lights, p, W=None, n=(0, 1, 0)): return sum(one(l, p, W, n) for l in lights)
