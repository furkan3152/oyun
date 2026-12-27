"""Second wave: blood. Every trace is computed from what made it: a drop that falls, a palm that presses, a hand that drags, a run that loses its volume, a cloth that soaks, somebody who wipes.
python w2_blood.py [sheet.png]  computes the traces and writes  T_w2_blood_wet_A.png  T_w2_blood_dry_A.png  T_w2_blood_N.jpg  T_w2_blood_wet_MS.png  T_w2_blood_dry_MS.png  T_w2_blood_M.png  T_w2_wallhands_*  and w2_blood_uv.json
Wet and dry share one layout: the same quad changes from one to the other by changing its material. Alpha is a hard-edged coverage (cutout at 0.5).
T_w2_blood_M: R film thickness, G arrival time (0 first, 1 last: raise a threshold and the trace grows), B edge that dries first and stays when somebody wipes, A coverage. Only numpy, scipy and PIL."""
import sys, os, json, math
import numpy as np
from math import sin, cos, pi, radians as rad
from PIL import Image
from scipy.ndimage import gaussian_filter, gaussian_filter1d, distance_transform_edt, map_coordinates, label as lab, binary_dilation, zoom
from scipy.spatial import cKDTree
HERE = os.path.dirname(os.path.abspath(__file__)); TEX = os.path.abspath(HERE + '/../../../game/Assets/Art/Props/Textures'); AW, AH = 4096, 2048
def sst(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
class Pad:
    """a sheet of w x h mm at q pixels per mm; x to the right, y up. h film (0..1.6), t arrival, k thickness of the dried rim"""
    def __init__(s, w, h, q, seed=0):
        s.w, s.hh, s.q = w, h, q; s.W, s.H = int(round(w * q)), int(round(h * q)); s.r = np.random.default_rng(seed); s.h = np.zeros((s.H, s.W), np.float32); s.t = np.zeros_like(s.h); s.x, s.y = np.meshgrid((np.arange(s.W) + .5) / q - w / 2, h / 2 - (np.arange(s.H) + .5) / q); s.x, s.y = s.x.astype(np.float32), s.y.astype(np.float32); s.dry = 0; s.keep = None
    def n(s, mm, seed=0, ax=None):
        """smooth noise 0..1 with cells of about mm (ax: other size along y)"""
        g = np.random.default_rng(seed + 977); sy, sx = (ax or mm) * s.q, mm * s.q; gh, gw = int(s.H / sy) + 4, int(s.W / sx) + 4; a = g.random((gh, gw)).astype(np.float32); Y, X = np.meshgrid(np.arange(s.H) / sy + 1, np.arange(s.W) / sx + 1, indexing='ij'); return map_coordinates(a, [Y, X], order=2, mode='nearest')
    def put(s, h, t): m = h > s.h; s.t = np.where((s.h > 0) & (h > 0), np.minimum(s.t, t), np.where(h > 0, t, s.t)); s.h = np.where(m, h, s.h)
    def drop(s, x, y, r, along=None, ecc=1., t=0., amp=.02, seed=0, vol=1.):
        """a drop that has landed: cap with a round shoulder, edge a little uneven; ecc > 1: it fell from a moving hand (long axis = along, in degrees)"""
        g = np.random.default_rng(seed + 31); dx, dy = s.x - x, s.y - y; a = rad(along or 0); u, v = dx * cos(a) + dy * sin(a), -dx * sin(a) + dy * cos(a); u = u / ecc; th = np.arctan2(v, u); d = np.hypot(u, v); R = r * (1 + sum(amp * g.uniform(.3, 1) / (1 + .15 * k) * np.cos(k * th + g.uniform(0, 6.3)) for k in (2, 3, 5, 8, 13)))
        if ecc > 1.15: R = R * (1 + .10 * (ecc - 1) * np.maximum(0, np.cos(th)) ** 6)   # tail points where the hand was going
        q = np.clip(d / R, 0, 1.5); h = np.where(q < 1, np.maximum(0, 1 - q ** 5) ** .5 * (.62 + .38 * (1 - q ** 2)) * vol, 0); s.put(h.astype(np.float32), (t + .02 * q).astype(np.float32)); return s
    def run(s, x, y, vol, w=2.4, t=0., speed=.004, seed=0, wander=1., stop=None, h0=.55, slope=None):
        """a rivulet: a heavy head goes down, leaves a film behind and stops when it has nothing left. slope(x, y) -> sideways drift"""
        g = np.random.default_rng(seed + 57); ds = .35 / s.q * 2; dirx = 0.; L = 0; P = []; pause = 0
        while vol > 0 and (stop is None or y > stop) and y > -s.hh / 2 + 3:
            dirx = .965 * dirx + g.normal(0, .055) * wander + (slope(x, y) if slope else 0); dirx = max(-.9, min(.9, dirx)); x += ds * dirx; y -= ds; L += ds; ww = w * (.86 + .22 * sin(L * .13 + seed) + .10 * sin(L * .41)); vol -= ds * ww * .055 * h0; P.append((x, y, ww, t + L * speed))
        if not P: return s
        A = np.array(P); tr = cKDTree(A[:, :2]); x0, x1, y0, y1 = A[:, 0].min() - 6, A[:, 0].max() + 6, A[:, 1].min() - 7, A[:, 1].max() + 5; m = (s.x > x0) & (s.x < x1) & (s.y > y0) & (s.y < y1); d, i = tr.query(np.stack([s.x[m], s.y[m]], 1), distance_upper_bound=9); ok = np.isfinite(d); i = np.minimum(i, len(A) - 1); ww = A[i, 2] / 2; end = np.clip(1 - (len(A) - 1 - i) * ds / (w * 2.4), 0, 1) ** 1.2; ww = ww * (1 + .42 * end); q = np.where(ok, d / ww, 9); h = np.where(q < 1, (1 - np.minimum(q, 1) ** 4) ** .5 * (h0 * .62 + (1.15 - h0 * .4) * end), 0); H = np.zeros_like(s.h); H[m] = h; T = np.zeros_like(s.h); T[m] = A[i, 3]; s.put(H, T); return s
    # ---- hands
    def press(s, C, x=0, y=0, ang=0, scale=1., load=None, t=0., ridges=True, seed=0, wet=.5, keep=0.):
        """contact map C (dict from hand_contact) printed at x, y: film where skin touched, ridge lines, a border squeezed out"""
        a = rad(ang); dx, dy = (s.x - x) / scale, (s.y - y) / scale; u, v = dx * cos(a) + dy * sin(a), -dx * sin(a) + dy * cos(a); sm = lambda f, o=1: map_coordinates(f, [(C['y1'] - v) * C['q'], (u - C['x0']) * C['q']], order=o, mode='constant'); c = sm(C['c']); ph = sm(C['ridge']); L = sm(load) if load is not None else 1.; n1, n2 = s.n(7, seed + 1), s.n(1.6, seed + 2); L = L * (.55 + .75 * n1); th = .50 + (1 - np.clip(L, 0, 1)) * .30 + .20 * (n2 - .5); on = sst(th - .06, th + .06, c); rg = np.clip(.5 + .62 * np.sin(ph), 0, 1) if ridges else 1.; dens = np.clip(L * 1.25 - .15, 0, 1.2)
        h = on * (.10 + wet * dens * (.55 + .45 * n2)); thin = 1 - sst(.20, .62, dens * (.7 + .6 * n2) + .25 * (s.n(3.2, seed + 3) - .4)); h = h * (1 - thin * (1 - (.52 + .48 * rg))); e = np.clip(on - gaussian_filter(on, 1.1 * s.q), 0, 1); h = h * (1 + .9 * e); h = np.where(h > .045, h, 0); s.put(h.astype(np.float32), np.full_like(h, t)); return s
    def drag(s, C, path, ang=0, load=None, lam=60., t=0., seed=0, wet=.55, x=0, y=0, scale=1., bristle=.8, lift=.35):
        """the hand slides: every point of the skin carries what it has and gives it away along its way. path: list of (dx, dy) in mm"""
        P = np.array(path, float); seg = np.hypot(*np.diff(P, axis=0).T); S = np.concatenate([[0], np.cumsum(seg)]); n = max(8, int(S[-1] * s.q / 1.5)); q = np.linspace(0, S[-1], n); X, Y = np.interp(q, S, P[:, 0]), np.interp(q, S, P[:, 1]); a = rad(ang); acc = np.zeros_like(s.h); tt = np.full_like(s.h, 9.)
        for i in range(n):
            dx, dy = (s.x - x - X[i]) / scale, (s.y - y - Y[i]) / scale; u, v = dx * cos(a) + dy * sin(a), -dx * sin(a) + dy * cos(a); c = map_coordinates(C['c'], [(C['y1'] - v) * C['q'], (u - C['x0']) * C['q']], order=1, mode='constant'); L = 1. if load is None else map_coordinates(load, [(C['y1'] - v) * C['q'], (u - C['x0']) * C['q']], order=1, mode='constant')
            # streaks: lines fixed to the skin
            k = map_coordinates(C['hair'], [(C['y1'] - v * .02) * C['q'], (u - C['x0']) * C['q']], order=1, mode='nearest') if C.get('hair') is not None else .5; f = np.exp(-q[i] / (lam * (.35 + 1.5 * k))) * (1 - lift * (q[i] / max(1, S[-1])) ** 3); h = sst(.45, .62, c) * np.clip(L * 1.3 * f * (.45 + 1.1 * k) - .05, 0, 1.3) * wet; m = h > acc; acc = np.where(m, h, acc); tt = np.where(m & (tt > 8), t + q[i] / 400, tt)
        g = s.n(bristle, seed + 5, 6.) * .5 + s.n(bristle * .45, seed + 6, 3.) * .5; h = acc * (.45 + 1.1 * g); h = np.where(h > .035 + .075 * (1 - g), h, 0); s.put(h.astype(np.float32), np.where(tt > 8, 0, tt).astype(np.float32)); return s
    def soak(s, x, y, rx, ry, t=0., weave=.55, seed=0, fringe=1., ang=0, core=1.):
        """cloth drinks: the front goes along the threads, faster in one direction, and stands still where the cloth is dry"""
        a = rad(ang); dx, dy = s.x - x, s.y - y; u, v = dx * cos(a) + dy * sin(a), -dx * sin(a) + dy * cos(a); warp, weft = np.sin(2 * pi * u / weave), np.sin(2 * pi * v / weave); chk = np.sign(warp * weft); jx, jy = s.n(1.3, seed + 3, .5), s.n(.5, seed + 4, 1.3); nn = s.n(9, seed + 1) * .6 + s.n(4, seed + 2) * .4; d = np.hypot(u / rx, v / ry) * (1 + .55 * (nn - .5)) + fringe * .055 * ((jx + jy) - 1) + .022 * chk; T = np.clip(d, 0, 2); on = 1 - sst(.985, 1.015, d); dens = np.clip(.95 - .52 * d + .25 * (nn - .5), .18, 1) * core; rim = np.exp(-((d - .955) / .030) ** 2); h = on * (.16 + .42 * dens) * (1 + .22 * chk * (.4 + .6 * d)) + on * rim * .10; s.put(h.astype(np.float32), (t + T * .9).astype(np.float32)); s.dry = 1; return s
    def wipe(s, a, b, w, left=.12, seed=0, bend=0.):
        """a cloth goes from a to b (mm), width w: takes what is wet, leaves the dried rim and thin arcs"""
        a, b = np.array(a, float), np.array(b, float); D = b - a; L = np.hypot(*D); D /= L; N_ = np.array([-D[1], D[0]]); u = (s.x - a[0]) * D[0] + (s.y - a[1]) * D[1]; v = (s.x - a[0]) * N_[0] + (s.y - a[1]) * N_[1] + bend * (u / L - .5) ** 2 * 4; e = w / 2 + 5 * (s.n(14, seed + 8) - .5); m = sst(-6, 2, u) * (1 - sst(L - 2, L + 8, u)) * (1 - sst(e - 2, e + 1, np.abs(v))); rim = s.rim(); hair = map_coordinates(np.random.default_rng(seed).random((1, 4000)).astype(np.float32), [np.zeros_like(v), (v * 3.2 + 2000)], order=1, mode='nearest'); up = np.maximum.accumulate(s.h[:, ::-1], 1)[:, ::-1] if abs(D[0]) > abs(D[1]) and D[0] > 0 else s.h; took = gaussian_filter(s.h, 6 * s.q); str_ = np.clip(took * 1.9, 0, 1) * sst(.55, .95, hair) * sst(.25, .75, s.n(5, seed + 12, 3) * .6 + hair * .5) * left * 1.5 * np.exp(-np.maximum(0, u) / (L * .7)); rr = rim * sst(.42, .62, s.n(6, seed + 9) * .65 + s.n(1.6, seed + 10) * .35) * .40; h = s.h * (1 - m) + m * np.maximum(str_, rr * (s.h > 0)); s.h = np.where(h > .05, h, 0).astype(np.float32); return s
    def rim(s):
        on = s.h > .02; d = distance_transform_edt(np.pad(on, 1))[1:-1, 1:-1] / s.q; return np.exp(-((d - .45) / .42) ** 2) * on
# ------------------------------------------------------------------ the right hand of the base mesh pressed flat
def hand_contact(q=6., soft=9.0, seed=1):
    J = json.load(open(HERE + '/w2_tools_hand.json')); V = np.array(J['v'], float) * 1000; V[:, 0] *= -1; j = {k: np.array(v) * [-1000, 1000, 1000] for k, v in J['j'].items()}; x0, x1, y0, y1 = -88, 72, -52, 190; W, H = int((x1 - x0) * q), int((y1 - y0) * q); X, Y = np.meshgrid(x0 + (np.arange(W) + .5) / q, y1 - (np.arange(H) + .5) / q); Z = np.full((H, W), 1e3, np.float32)
    # stretch the fingers: straighten the relaxed bend by lifting each point by the bend of its nearest bone, thumb turned out flat
    bones = []
    for f in '12345':
        for k in '123': bones.append((j[f'{f}-{k}'], j[f'{f}-{int(k) + 1}'], f))
    F = []
    for f in J['f']: F += [(f[0], f[i], f[i + 1]) for i in range(1, len(f) - 1)]
    def lift(P):   # height of the bone line below the plane of the knuckles, by distance weights
        w = np.zeros(len(P)); z = np.zeros(len(P))
        for a, b, _ in bones:
            d = b - a; t = np.clip(((P - a) @ d) / (d @ d), 0, 1); c = a + t[:, None] * d; g = 1 / (np.linalg.norm((P - c)[:, :2], axis=1) + 1.5) ** 4; w += g; z += g * c[:, 2]
        pal = 1 / (np.maximum(0, np.abs(P[:, 0] + 0) - 34) + np.maximum(0, P[:, 1] - 78) + 4.) ** 4 * 3; w += pal; return z / w
    V2 = V.copy(); V2[:, 2] -= lift(V)
    for a, b, c in F:
        A = V2[[a, b, c]]; u = np.stack([(A[:, 0] - x0) * q, (y1 - A[:, 1]) * q], 1); lo, hi = np.floor(u.min(0)).astype(int), np.ceil(u.max(0)).astype(int) + 1; lo = np.maximum(lo, 0); hi = np.minimum(hi, [W, H]); det = (u[1, 0] - u[0, 0]) * (u[2, 1] - u[0, 1]) - (u[2, 0] - u[0, 0]) * (u[1, 1] - u[0, 1])
        if abs(det) < 1e-6 or (hi <= lo).any(): continue
        gx, gy = np.meshgrid(np.arange(lo[0], hi[0]) + .5, np.arange(lo[1], hi[1]) + .5); w1 = ((gx - u[0, 0]) * (u[2, 1] - u[0, 1]) - (u[2, 0] - u[0, 0]) * (gy - u[0, 1])) / det; w2 = ((u[1, 0] - u[0, 0]) * (gy - u[0, 1]) - (gx - u[0, 0]) * (u[1, 1] - u[0, 1])) / det; m = (w1 >= -.02) & (w2 >= -.02) & (w1 + w2 <= 1.02); z = A[0, 2] + w1 * (A[1, 2] - A[0, 2]) + w2 * (A[2, 2] - A[0, 2]); S = Z[lo[1]:hi[1], lo[0]:hi[0]]; S[m] = np.minimum(S[m], z[m])
    on = Z < 900; Z = np.where(on, Z, 60.); big = gaussian_filter(np.where(on, Z, 0), 13 * q) / np.maximum(gaussian_filter(on.astype(np.float32), 13 * q), .02); rel = gaussian_filter(np.where(on, Z - big, 30.), .5 * q); c = np.where(on, 1 - sst(-2.6, soft - 4.2, rel), 0); inside = distance_transform_edt(on) / q; c *= sst(.8, 3.2, inside)
    # hollow of the palm, creases at the joints and the three lines of the palm
    G = lambda x, y, sx, sy, a=0: np.exp(-(((X - x) * cos(a) + (Y - y) * sin(a)) / sx) ** 2 - ((-(X - x) * sin(a) + (Y - y) * cos(a)) / sy) ** 2)
    a, b = j['1-2'], j['1-3']; dd = (b - a)[:2]; c = np.maximum(c, .82 * G(*((a + b)[:2] / 2), np.linalg.norm(dd) * .62, 8.5, math.atan2(dd[1], dd[0])) * on)
    c *= 1 - .80 * G(1, 38, 8, 19, .25); c *= 1 - .35 * G(-8, 62, 16, 5, .2); c *= sst(-4, 9, Y + 3 * np.sin(X / 6))
    nz = lambda k, mm: (lambda n: np.clip(n / (n.std() * 4) + .5, 0, 1))(gaussian_filter(np.random.default_rng(seed + k).normal(0, 1, X.shape).astype(np.float32), mm * q)); n1, n2, n3 = nz(21, 1.1), nz(22, 3.2), nz(23, .35)   # a wet hand bridges its creases here and there
    def crease(P, w, k):
        P = np.array(P, float); t = np.linspace(0, 1, 260); n = len(P) - 1; Q = sum(np.outer(math.comb(n, i) * (1 - t) ** (n - i) * t ** i, P[i]) for i in range(n + 1)); d = cKDTree(Q).query(np.stack([X.ravel(), Y.ravel()], 1), distance_upper_bound=6)[0].reshape(X.shape); d = np.where(np.isfinite(d), d, 9); return 1 - k * sst(.26, .66, n2 * .6 + n1 * .4) * np.exp(-((d + .5 * (n3 - .5)) / (w * (.20 + .95 * n1))) ** 2)
    for f in '2345':
        for k, w, o in (('2', 1.5, 0), ('3', 1.1, 0), ('1', 1.7, 22)):
            a, b = j[f'{f}-{k}'], j[f'{f}-{int(k) + 1}']; d = (b - a)[:2] / np.linalg.norm((b - a)[:2]); n = np.array([-d[1], d[0]]); m = a[:2] + d * o; c *= crease([m - n * 13, m - d * 1.4, m + n * 13], w, .95)
    a, b = j['1-3'], j['1-4']; d = (b - a)[:2] / np.linalg.norm((b - a)[:2]); n = np.array([-d[1], d[0]]); c *= crease([a[:2] - n * 14, a[:2] + n * 14], 1.4, .95)
    c *= crease([(-36, 74), (-10, 66), (-2, 40), (-6, 4)], .9, .9); c *= crease([(-34, 72), (0, 66), (30, 52)], .8, .85); c *= crease([(36, 66), (10, 68), (-6, 84), (-12, 92)], .8, .85)
    # skin ridges: 0.5 mm apart, loops on the finger tips, arches across the palm
    ph = 2 * pi * (Y + .22 * X + 5 * np.sin(X / 26) + 2.4 * gaussian_filter(np.random.default_rng(seed).normal(0, 1, X.shape), 5 * q) * 5 * q) / .62
    for f in '12345':
        a, b = j[f'{f}-3'][:2], j[f'{f}-4'][:2]; d = (b - a) / np.linalg.norm(b - a); co = b - d * 9.5; u, v = (X - co[0]) * d[0] + (Y - co[1]) * d[1], -(X - co[0]) * d[1] + (Y - co[1]) * d[0]; R = np.hypot(np.where(u > 0, u, u * .55), v * 1.05 + .6 * np.sin(u * .5)); w = 1 - sst(9.5, 12.5, np.hypot(u * .7, v)); ph = np.where(w > .5, 2 * pi * R / .60, ph)
    hair = np.random.default_rng(seed + 4).random((1, W)).astype(np.float32); hair = gaussian_filter1d(hair, .35 * q, axis=1) * .5 + gaussian_filter1d(np.random.default_rng(seed + 5).random((1, W)), 1.6 * q, axis=1) * .5; hair = np.clip((hair - hair.mean()) / (hair.std() * 3.6) + .5, 0, 1); hair = np.repeat(hair, H, 0).astype(np.float32)
    # what the cut gives: open across the palm from the ball of the thumb to under the little finger
    cut = 1 - crease([(-22, 44), (4, 58), (30, 60)], 1.1, 1.); src = np.clip(gaussian_filter(cut, 7 * q) * 9, 0, 1); pal = .25 + .95 * src + .25 * G(20, 30, 20, 34); fing = {f: .30 + .22 * np.random.default_rng(int(f) + 3).random() for f in '12345'}
    for f, k in fing.items(): a, b = j[f'{f}-2'], j[f'{f}-4']; m = (a + b)[:2] / 2; dd = (b - a)[:2]; L = np.linalg.norm(dd); an = math.atan2(dd[1], dd[0]); pal = pal * (1 - G(*m, L * .85, 13, an)) + k * 1.5 * G(*m, L * .85, 13, an)
    return dict(c=(c * 1.12).astype(np.float32), q=q, x0=x0, y1=y1, ridge=ph.astype(np.float32), hair=hair, load=pal.astype(np.float32), cut=cut.astype(np.float32), j=j, only=lambda fs: sum(G(*((j[f'{f}-3'] + j[f'{f}-4'])[:2] / 2 + 2), 13, 15) for f in fs))

# ------------------------------------------------------------------ the traces
def traces():
    C = hand_contact(5.); ld = C['load']; D = {}; one = np.ones_like(ld); f4 = C['only']('2345'); tips = np.clip(f4 * 1.3, 0, 1.2)
    def only(m): return dict(C, c=(C['c'] * np.clip(m, 0, 1)).astype(np.float32))
    def add(name, pad, where='wall', note=''): D[name] = (pad, where, note)
    # drops: his hand hangs, he stands or walks
    add('drop_a', Pad(26, 26, 8, 1).drop(0, 0, 8.4, seed=1), 'floor', 'one drop, he stood still'); add('drop_b', Pad(30, 24, 8, 2).drop(-2, 0, 7.4, along=0, ecc=1.32, seed=2).drop(10.6, 1.0, .75, seed=9, vol=.7), 'floor', 'one drop from a walking man, the tail points where he went'); add('drops_c', Pad(44, 40, 7, 3).drop(-8, 5, 8.0, seed=5, vol=1.05).drop(4.5, -4.5, 6.0, seed=6).drop(13, 10, 3.0, seed=7, vol=.8).drop(-6, -12, 2.1, seed=8, vol=.8), 'floor', 'a second and a third drop on the same spot: he waited here')
    p = Pad(560, 84, 2.3, 4); g = np.random.default_rng(12); x = -258
    for i in range(9): p.drop(x, g.normal(0, 15), 5.8 * (1 - .045 * i) * g.uniform(.86, 1.08), along=g.normal(0, 9), ecc=g.uniform(1.18, 1.42), seed=20 + i, t=i / 9); x += g.uniform(48, 72)
    add('drip_trail', p, 'floor', 'a hand hanging while he walks from left to right, one drop at every other step')
    # on porcelain: falls into water, thins and finds the drain
    p = Pad(74, 230, 3.6, 5); p.drop(0, 96, 7.4, seed=3, vol=.95); p.run(1.0, 91, 14, w=5.2, seed=4, wander=.9, h0=.30, speed=.003); p.run(-2.2, 90, 6.5, w=2.2, seed=8, wander=1.3, h0=.26, speed=.003); p.h *= (1 - .55 * sst(60, -100, p.y)) * (.75 + .5 * p.n(5, 3)); p.h = np.where(p.h > .06, p.h, 0); add('basin_run', p, 'basin', 'a drop in a wet basin, pulled thin towards the drain')
    # hands
    add('palm', Pad(140, 196, 4.4, 6).press(C, 4, -76, 4, load=ld, seed=3, wet=.62), 'wall', 'right hand put flat against something, the cut gives most under the ball of the thumb')
    p = Pad(140, 400, 2.8, 7); p.drag(C, [(0, 0), (-3, -40), (3, -105), (-6, -190)], load=ld, lam=95, seed=4, x=4, y=6, ang=3); p.press(C, 4, 6, 3, load=ld * .8, seed=5, wet=.35); add('palm_slide', p, 'wall', 'the same hand, and then the knees gave way')
    p = Pad(150, 330, 3.0, 8); p.press(C, 4, -20, -5, load=ld * 1.12, seed=11, wet=.75); p.run(-20, 22, 30, w=2.9, seed=3, wander=.55, t=.35); p.run(16, 30, 19, w=2.5, seed=6, wander=.6, t=.45); p.run(33, 26, 7, w=2.1, seed=9, wander=.7, t=.5); add('hand_on_glass', p, 'glass', 'wet hand on the inside of the glass, runs start at the cut')
    p = Pad(126, 88, 4.8, 9); p.press(only(tips), -6, -146, 0, load=np.maximum(ld, .62), seed=7, wet=.6); add('finger_tips', p, 'wall', 'four finger tips: latch, switch, edge of a door')
    p = Pad(40, 66, 8, 10); T = only(C['only']('1') * 1.4); jx, jy = C['j']['1-4'][:2] * .5 + C['j']['1-3'][:2] * .5; a = 38; ca, sa = cos(rad(a)), sin(rad(a)); ox, oy = -(jx * ca - jy * sa), 14 - (jx * sa + jy * ca); p.drag(T, [(0, 0), (1.5, -13), (5, -27)], ang=a, load=one * .62, lam=17, seed=6, x=ox, y=oy, bristle=.5, wet=.42); p.press(T, ox, oy, a, load=one * .55, seed=8, wet=.36); add('thumb_glass', p, 'glass', 'the thumb on the glass of the phone: a tap and a swipe')
    p = Pad(134, 108, 4.2, 11); K = dict(C, c=np.clip(C['c'] * (1 - .0) + .35 * f4, 0, 1.12).astype(np.float32)); [(p.press(K, 3, y_, 0, load=np.maximum(ld, .60) * 1.1, seed=12, wet=.7), p.drag(only(f4), [(0, 0), (7, 1.2)], load=one * .8, lam=10, seed=13, x=3, y=y_, wet=.45)) for y_ in (-96, -204)]; add('grip', p, 'handle', 'fingers closed round a bar and slipped a little; wraps round a 34 mm grip')
    # a glove of cloth: no ridges, weave instead, only what was wet
    p = Pad(134, 176, 3.8, 12); G_ = only(np.clip(f4 * 1.2 + .35, 0, 1)); w = .5 + .5 * np.sin(p.x * 2 * pi / .9) * np.sin(p.y * 2 * pi / .9); p.drag(G_, [(0, 0), (4, -24), (2, -58)], load=ld * .75, lam=44, seed=14, x=2, y=-94, wet=.5, bristle=1.2); p.h *= (.42 + .8 * w) * (.5 + .9 * p.n(8, 5)); p.h = np.where(p.h > .07, p.h, 0); add('glove_stroke', p, 'cloth', 'a white cloth glove stroked the back of a head and leaves what it had')
    # runs
    p = Pad(84, 380, 2.7, 13); [p.run(x, y, v, w=w, seed=i, t=t, wander=.8) for i, (x, y, v, w, t) in enumerate(((-13, 189, 47, 3.3, 0), (6, 189, 31, 2.9, .08), (19, 189, 15, 2.3, .16), (-25, 189, 5, 2.0, .2)))]; add('runs', p, 'wall', 'three runs from one edge; the longest had the most')
    p = Pad(46, 128, 5, 14); sl = lambda x, y: .018 * sst(20, -14, y) - .012 * sst(-22, -50, y); p.run(-4, 52, 11, w=3.0, seed=2, wander=.5, slope=sl, speed=.007); p.run(-1, 49, 4.6, w=1.9, seed=5, wander=.6, slope=sl, speed=.007, t=.2); p.drop(-3, 53, 4.6, along=20, ecc=1.5, seed=3); add('temple_run', p, 'skin', 'from a chip at the temple round the cheekbone to the jaw')
    p = Pad(74, 40, 6.4, 15)
    for i, (x, y) in enumerate(((-27, 11), (-15, 7), (-2, 5.4), (11, 6.6), (24, 11))): p.drop(x, y, 1.15 + .3 * (i % 2), seed=30 + i, vol=.9); p.run(x + .2, y - .6, (.62, .16, 1.05, .34, .08)[i], w=(1.5, 1.2, 1.6, 1.3, 1.1)[i], seed=40 + i, wander=.6, t=.1 * i, h0=.5)
    add('stitches', p, 'skin', 'five holes of a needle in a row that bends upwards, each with its own little run')
    p = Pad(118, 118, 5, 16); p.run(-9, 57, 13, w=3.6, seed=3, wander=.6, speed=.006, slope=lambda x, y: .004); p.run(-4, 57, 5.8, w=2.4, seed=8, wander=.7, speed=.006); R = np.hypot(p.x, p.y); th = np.arctan2(p.y, p.x); a0 = 2.05; arc = (th - a0 + pi) % (2 * pi) - pi; arc = np.where(arc > 0, arc * .8, -arc * 1.9); q = np.clip(np.abs(R - 51.5 - .8 * np.sin(th * 7)) / (2.0 * np.clip(1.15 - arc / (.95 if 1 else 1), 0, 1) * (.75 + .5 * p.n(9, 5)) + .01), 0, 1); p.put(np.where((q < 1) & (arc < 1.4), (1 - q ** 4) ** .5 * .62, 0).astype(np.float32), (.2 + .4 * arc).astype(np.float32)); add('sticker_run', p, 'floor', 'comes down the rod, runs along the edge of the round sticker first and then over the number')
    p = Pad(150, 118, 3.6, 17); R = np.hypot((p.x + 4) / 1.18, p.y - 2) / (43 * (1 + .22 * (p.n(38, 3) - .5) + .05 * (p.n(13, 4) - .5) + .012 * (p.n(4, 5) - .5))); m = R < 1; d = distance_transform_edt(m) / p.q; p.put(np.where(m, np.sqrt(np.clip(d / 2.6, 0, 1)) * .95 + .25 * sst(3, 20, d), 0).astype(np.float32), np.clip(R, 0, 1).astype(np.float32)); p.drop(58, -40, 5.6, along=-20, ecc=1.2, seed=8); p.drop(-60, 36, 3.2, seed=9, vol=.8); add('pool', p, 'floor', 'what comes together under something that stood there for minutes')
    # wiped
    p = Pad(250, 180, 3, 18); [p.drop(*a, seed=60 + i) for i, a in enumerate(((-52, 26, 10.5), (-30, 6, 8.0), (-62, -10, 6.2), (-12, 34, 4.0)))]; p.wipe((-96, 20), (98, 34), 58, left=.55, seed=3, bend=-9); p.wipe((-92, -16), (84, -6), 50, left=.45, seed=5, bend=7); add('wiped', p, 'wall', 'somebody wiped twice with a cloth: rims that were dry already, thin arcs')
    p = Pad(136, 130, 4.2, 19); p.press(only(np.clip(f4 + .3, 0, 1)), 0, -118, 0, load=ld * 1.2, seed=21, wet=.6); p.wipe((-62, 14), (66, 30), 84, left=.6, seed=7, bend=7); add('wiped_print', p, 'wall', 'his print on the switch after the white hand was there')
    # cloth
    add('soak_1', Pad(30, 28, 8, 20).soak(0, 0, 6.5, 5.6, seed=2, weave=.55), 'cloth', 'through a plaster or two layers of gauze, first minutes'); add('soak_2', Pad(64, 54, 6, 21).soak(1, 0, 22, 16, seed=3, weave=.6, ang=12), 'cloth', 'an hour'); p = Pad(110, 92, 4.4, 22).soak(-10, 4, 32, 25, seed=5, weave=.65, ang=8); p.soak(24, -10, 18, 14, seed=9, weave=.65, t=.2, ang=8); add('soak_3', p, 'cloth', 'he has turned a handle with it: it opened again beside the first place')
    p = Pad(200, 240, 2.4, 23); hair = p.n(2.2, 3, 16) * .6 + p.n(1.0, 4, 6) * .4; pl = p.n(1.1, 5, 3.0)
    for i, (x, w, y0, y1, k, bn) in enumerate(((-46, 34, 82, -74, .8, 10), (-8, 42, 96, -92, .62, -8), (40, 30, 70, -100, .75, 12))): u = (y0 - p.y) / (y0 - y1); v = (p.x - x - bn * (u - .5) ** 2 * 4) / (w / 2 * (1 - .25 * np.clip(u, 0, 1))); e = sst(-.03, .04, u) * (1 - sst(.7, 1.05, u + .3 * (hair - .5))) * (1 - sst(.72, 1.02, np.abs(v) + .3 * (hair - .5))); hh = e * k * (1.05 - .75 * np.clip(u, 0, 1)) * (.25 + 1.2 * hair) * (pl > .22); p.put(np.where(hh > .16, hh, 0).astype(np.float32), np.full_like(p.h, i / 3))
    p.dry = 1; add('sleeve_wipe', p, 'fur', 'wiped on a sleeve, more than once, over years: only the tips of the pile took it')
    p = Pad(380, 104, 2.8, 24); yy = p.y + 12 * np.cos(p.x / 190 * 1.45) - 8; e = p.n(30, 3) * .6 + p.n(9, 4) * .4; d = np.maximum(np.abs(yy) - 24 - 20 * (e - .5), 0) + np.maximum(np.abs(p.x) - 128 - 44 * (p.n(26, 6) - .5), 0) * .42; T = np.clip(d / 13 + .25 * (1 - e), 0, 2); on = 1 - sst(.92, 1.0, T + .16 * (p.n(1.6, 7, .6) - .5)); p.put((on * (.95 - .45 * T + .3 * (e - .5) + .14 * np.exp(-((T - .9) / .05) ** 2))).clip(0, 1.2).astype(np.float32), T.clip(0, 1).astype(np.float32)); p.dry = 1; add('collar', p, 'cloth', 'inside of the collar: a neck, a whole evening, thirty years ago')
    # ten nails on carpet
    p = Pad(520, 860, 1.28, 25); g = np.random.default_rng(5); tuft = p.n(2.4, 3) * .5 + p.n(1.3, 4) * .5
    for hnd, (cx, sw) in enumerate(((-128, -1), (124, 1))):
        for i, off in enumerate((-46, -24, -2, 20, 47)):
            y0 = (398, 412, 416, 406, 352)[i if sw > 0 else 4 - i] - 14 * hnd; L = g.uniform(600, 735); u = np.clip((y0 - p.y) / L, -1, 2); xx = cx + off * (1 - .16 * u) + sw * (30 * u ** 2 - 5 * np.sin(u * 3.4)) + (g.normal(0, 7) * u + g.normal(0, 3.5) * np.sin(u * g.uniform(2, 4.5) + i)) + sw * 5 * sst(.40, .425, u) - sw * 3 * sst(.68, .70, u) + 1.6 * (p.n(26, 50 + i + 5 * hnd) - .5); w = (1.7 + .9 * sst(0, .1, u)) * (1 - .55 * sst(.72, 1, u)); v = np.abs(p.x - xx) / w; k = (.50 + .5 * sst(.25, .8, u)) * (1 - sst(.93, 1, u)) * sst(-.004, .008, u); hh = np.where(v < 1.5, (1 - np.minimum(v / 1.5, 1) ** 2) * k * (.15 + 1.25 * tuft) * (.72 + .5 * p.n(30, 70 + i, 60)), 0); p.put(np.where((hh > .22) & (u > 0) & (u < 1), hh, 0).astype(np.float32), (u * .9).clip(0, 1).astype(np.float32))
    p.dry = 1; add('ten_nails', p, 'carpet', 'two hands, pulled backwards: ten lines, broken by the pile, thicker towards the end')
    return D
def shade(p, state):
    """film to colour: thin film lets the light through and is red, thick film is nearly black. Dry blood is brown, matt, darker along the rim and cracked where it was thick"""
    h = p.h; on = h > .02; lin = lambda c: np.array([int(c[i:i + 2], 16) for i in (0, 2, 4)], np.float32) / 255; n1, n2 = p.n(6, 41), p.n(1.1, 42); hs = gaussian_filter(h, .25 * p.q); rim = p.rim()
    if state == 'wet': K = [(0, '8E1E14'), (.22, '74100D'), (.50, '4C0808'), (.85, '2A0506'), (1.4, '190405')]; k = hs * (.86 + .28 * n1); S = .93 - .10 * (n2 - .5) - .26 * (1 - sst(.08, .30, hs)) - .22 * p.dry
    else: K = [(0, '6E4029'), (.22, '55291A'), (.50, '3A1A12'), (.85, '26110D'), (1.4, '1A0C0A')]; k = hs * (.80 + .40 * n1) + .30 * rim * (1 - .6 * p.dry); S = .30 + .16 * sst(.45, .95, hs) * (1 - p.dry) - .10 * n2
    xs = [a for a, _ in K]; cols = np.stack([lin(c) for _, c in K]); a = np.stack([np.interp(k, xs, cols[:, i]) for i in range(3)], -1); a *= (.94 + .12 * n2)[..., None]
    if state == 'dry' and not p.dry: # cracks in thick places
        g = np.random.default_rng(3); q = g.uniform([p.x.min(), p.y.min()], [p.x.max(), p.y.max()], (max(4, int(p.w * p.hh / 5.5)), 2)); d, _ = cKDTree(q).query(np.stack([p.x.ravel() + .5 * (p.n(2, 8).ravel() - .5), p.y.ravel()], 1), k=2); cr = 1 - sst(.03, .13, (d[:, 1] - d[:, 0]).reshape(h.shape)); cr *= sst(.72, .98, hs); a = a * (1 - .55 * cr)[..., None]; S = S - .15 * cr
    z = gaussian_filter(np.where(on, h, 0) * (1 if state == 'wet' else .5), .18 * p.q) * .55; gy, gx = np.gradient(z * p.q); N = np.stack([-gx, gy, np.ones_like(gx) * 1.0], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); m = np.where(on, 1., 0.); al = np.clip(gaussian_filter(m, .6) * 1.0, 0, 1); ii = distance_transform_edt(~on, return_distances=False, return_indices=True) if on.any() else None
    if ii is not None: a = a[ii[0], ii[1]]; S = S[ii[0], ii[1]]
    return a.clip(0, 1), S.clip(.02, .97), N, al, np.stack([np.clip(h / 1.3, 0, 1), np.clip(p.t, 0, 1), np.clip(rim, 0, 1), al], -1)
def pack(D, W, H, gap=8, g=8):
    """first free place on a coarse grid, biggest trace first"""
    occ = np.zeros((H // g, W // g), np.int32); P = {}; print('atlas used', round(sum((p.W + gap) * (p.H + gap) for p, _, _ in D.values()) / W / H, 2))
    for n in sorted(D, key=lambda n: -max(D[n][0].H * 1.6, D[n][0].W)):
        w, h = -(-(D[n][0].W + gap) // g), -(-(D[n][0].H + gap) // g); I = np.pad(occ.cumsum(0).cumsum(1), ((1, 0), (1, 0))); free = (I[h:, w:] - I[:-h, w:] - I[h:, :-w] + I[:-h, :-w]) == 0; q = np.argwhere(free); assert len(q), 'atlas is full: ' + n
        y, x = q[np.lexsort((q[:, 0], q[:, 1]))[0]]; occ[y:y + h, x:x + w] = 1; P[n] = (int(x) * g, int(y) * g)
    return P
def wallhands(D):
    """brown hands of grown-ups who sat along this wall, under a coat of white paint put on with a roller in one go; where the coat is thin they come through"""
    C = hand_contact(5., seed=9); p = Pad(1840, 900, 1.1130435, 30); g = np.random.default_rng(8); L = np.maximum(C['load'], .45); M = dict(C, c=C['c'][:, ::-1], ridge=C['ridge'][:, ::-1], hair=C['hair'][:, ::-1], x0=-(C['x0'] + C['c'].shape[1] / C['q'])); LM = L[:, ::-1]
    for i in range(8):
        cx = -735 + i * 208 + g.normal(0, 18); cy = -60 + g.normal(0, 46)
        for s_, K, LL in ((1, C, L), (-1, M, LM)):
            if g.random() < .16: continue
            x, y, a = cx + s_ * g.uniform(48, 84), cy + g.normal(0, 40), -s_ * g.uniform(-6, 24); sc = g.uniform(.93, 1.08); mode = g.random()
            t = Pad(250, 460, p.q, int(g.integers(1e5)))     # each hand on its own small sheet, then onto the wall
            if mode < .55: t.press(K, 0, 0, a, sc, load=LL * g.uniform(.8, 1.2), seed=int(g.integers(1e5)), ridges=False, wet=.6)
            else: t.drag(K, [(0, 0), (g.normal(0, 14), -g.uniform(60, 170))], a, load=LL, lam=g.uniform(60, 120), seed=int(g.integers(1e5)), x=0, y=20, scale=sc, bristle=2.0, wet=.7)
            X0, Y0 = int((x + p.w / 2) * p.q - t.W / 2), int((p.hh / 2 - y) * p.q - t.H / 2); x0, y0 = max(0, X0), max(0, Y0); x1, y1 = min(p.W, X0 + t.W), min(p.H, Y0 + t.H); q = np.s_[y0:y1, x0:x1]; p.h[q] = np.maximum(p.h[q], t.h[y0 - Y0:y1 - Y0, x0 - X0:x1 - X0])
    hs = p.h; dk = np.array([int(c, 16) / 255 for c in ('45', '25', '18')], np.float32); lt = np.array([int(c, 16) / 255 for c in ('86', '57', '3A')], np.float32); kb = sst(.02, .6, hs)[..., None]; br = lt + (dk - lt) * kb; on = gaussian_filter((hs > .03).astype(np.float32), .7)
    # roller: vertical passes 230 mm wide, thin at the overlaps' far edge, dry at the end of each pass
    cov = np.zeros_like(hs); W = p.W
    for i, x in enumerate(np.arange(-796, 860, 198)):
        x += g.normal(0, 12); top, bot = 360 + g.normal(0, 34), -372 + g.normal(0, 30); u = np.abs(p.x - x) / 115; e = (1 - sst(.93, 1.0, u + .06 * (p.n(18, i + 60) - .5))) * sst(top + 14, top - 10, p.y + 26 * (p.n(26, i + 80) - .5)) * sst(bot - 14, bot + 12, p.y + 40 * (p.n(12, i + 90, 50) - .5)); dry = .50 + .42 * p.n(120, i + 3, 300) - .25 * sst(-120, -360, p.y); cov = np.where(e > .02, 1 - (1 - cov) * (1 - e * dry), cov)
    nap = p.n(1.9, 70) * .5 + p.n(3.8, 71) * .5; cov = np.clip(cov + .30 * (nap - .5) * (cov > .05), 0, 1); wh = np.array([.845, .835, .795], np.float32); a = wh * (1 - .05 * p.n(200, 77)[..., None]); see = on * (1 - sst(.22, .86, cov)) * (.55 + .45 * p.n(160, 21, 220)); see = np.clip(see + on * .08 * kb[..., 0], 0, .88); a = a * (1 - see[..., None]) + br * see[..., None]; halo = gaussian_filter(on * np.clip(hs, 0, 1), 5) * .16 * cov; a = a * (1 - halo[..., None] * np.array([.2, .75, 1.], np.float32)); alpha = np.clip(np.maximum(sst(.10, .22, cov), on * (hs > .05)), 0, 1); z = gaussian_filter(nap * .5 * cov + cov * .8, .7) * .22; gy, gx = np.gradient(z); N = np.stack([-gx, gy, np.ones_like(gx)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); S = .34 + .16 * cov - .12 * see
    return a.clip(0, 1), S, N, alpha, np.stack([np.clip(hs, 0, 1), see, cov, on], -1)
def write(sheet=None):
    D = traces(); P = pack(D, AW, AH); u8 = lambda a: (np.clip(a, 0, 1) * 255 + .5).astype(np.uint8); A = {s: np.zeros((AH, AW, 4), np.uint8) for s in ('wet', 'dry')}; S = {s: np.full((AH, AW), 90, np.uint8) for s in A}; N = np.zeros((AH, AW, 3), np.float32); N[..., 2] = 1; M = np.zeros((AH, AW, 4), np.uint8); uv = {}
    for s in A: A[s][..., :3] = (40, 14, 11) if s == 'dry' else (60, 9, 8)
    for n, (p, where, note) in D.items():
        x, y = P[n]; q = np.s_[y:y + p.H, x:x + p.W]
        for s in A: a, sm, nn, al, mk = shade(p, s); A[s][q] = u8(np.dstack([a, al])); S[s][q] = u8(sm); (N.__setitem__(q, nn) if s == 'wet' else None)
        M[q] = u8(mk); uv[n] = dict(uv=[x / AW, 1 - (y + p.H) / AH, (x + p.W) / AW, 1 - y / AH], size=[p.w / 1000, p.hh / 1000], on=where, cause=note, cover=round(float((p.h > .02).mean()), 3))
    for s in A: Image.fromarray(A[s], 'RGBA').save(f'{TEX}/T_w2_blood_{s}_A.png', optimize=False, compress_level=6); m = np.zeros((AH, AW, 4), np.uint8); m[..., 3] = S[s]; Image.fromarray(m, 'RGBA').resize((AW // 2, AH // 2), Image.LANCZOS).save(f'{TEX}/T_w2_blood_{s}_MS.png')
    Image.fromarray(u8(N * .5 + .5)).save(f'{TEX}/T_w2_blood_N.jpg', quality=93); Image.fromarray(M, 'RGBA').resize((AW // 2, AH // 2), Image.LANCZOS).save(f'{TEX}/T_w2_blood_M.png')
    a, sm, nn, al, mk = wallhands(D); Image.fromarray(u8(np.dstack([a, al])), 'RGBA').save(f'{TEX}/T_w2_wallhands_A.png'); Image.fromarray(u8(nn * .5 + .5)).save(f'{TEX}/T_w2_wallhands_N.jpg', quality=92); m = np.zeros(a.shape[:2] + (4,), np.uint8); m[..., 3] = u8(sm); Image.fromarray(m, 'RGBA').resize((1024, 501), Image.LANCZOS).save(f'{TEX}/T_w2_wallhands_MS.png'); json.dump(uv, open(HERE + '/w2_blood_uv.json', 'w'), indent=0)
    if sheet:
        bg = np.array([176, 168, 150], np.float32); O = []
        for s in A: f = A[s][..., 3:] / 255.; O.append(A[s][..., :3] * f + bg * (1 - f))
        Image.fromarray(np.vstack(O).astype(np.uint8)).save(sheet); al = u8(np.dstack([a, al])); f = al[..., 3:] / 255.; Image.fromarray((al[..., :3] * f + np.array([150, 146, 138]) * (1 - f)).astype(np.uint8)).save(sheet.replace('.png', '_wall.png'))
    print('blood', len(uv), 'traces', {n: v['cover'] for n, v in uv.items()})
OLD = ('temple_run', 'collar', 'sleeve_wipe', 'wiped', 'wiped_print')
if __name__ == '__main__': write(sys.argv[1] if len(sys.argv) > 1 else None)
else:
    from w2_tools_kit import *
    for _s in ('wet', 'dry'): MATS[f'mat_w2_blood_{_s}'] = M('FFFFFF', 0., 1., f'T_w2_blood_{_s}_A.png', 'T_w2_blood_N.jpg', 1. if _s == 'wet' else .55, 1., detail=0, ms=f'T_w2_blood_{_s}_MS.png', cutout=True, two=True)
    MATS['mat_w2_wallhands'] = M('FFFFFF', 0., 1., 'T_w2_wallhands_A.png', 'T_w2_wallhands_N.jpg', 1., 1., detail=0, ms='T_w2_wallhands_MS.png', cutout=True)
    _uv = json.load(open(HERE + '/w2_blood_uv.json')) if os.path.exists(HERE + '/w2_blood_uv.json') else {}
    def _decal(n, d):
        floor = d['on'] in ('floor', 'carpet'); wrap = n == 'grip'; w, h = d['size']; soft = d['on'] in ('skin', 'cloth', 'fur')
        @prop('blood_' + n, wall=not floor, ao=False, recenter=floor)
        def _(p):
            """a trace of blood: a thin card with a hard edge, pivot in its middle, 1.2 mm off the surface it lies on"""
            u0, v0, u1, v1 = d['uv']; nx, ny = (2, 36) if wrap else (6, 8) if soft else (1, 1); R = h / (2 * pi); vs, uv = [], []
            for j in range(ny + 1):
                for i in range(nx + 1):
                    u, v = i / nx, j / ny; x, y = w * (u - .5), h * (v - .5); uv.append((u0 + (u1 - u0) * u, v0 + (v1 - v0) * v)); a = y / R; vs.append((x, y, .0012) if floor else ((x, -(R + .0004) * cos(a), (R + .0004) * sin(a)) if wrap else (x, -.0012, y)))
            p.add(vs, [[j * (nx + 1) + i, j * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i] for j in range(ny) for i in range(nx)], 'mat_w2_blood_dry' if n in OLD else 'mat_w2_blood_wet', uv=uv)
            p.extra.update(decal=True, wet='mat_w2_blood_wet', dry='mat_w2_blood_dry', mask='T_w2_blood_M', cause=d['cause'], **({'wrap_radius': round(R, 4)} if wrap else {}))
    for _n, _d in _uv.items(): _decal(_n, _d)
    @prop('blood_wall_hands', wall=True, ao=False)
    def _(p):
        """behind the drums: brown hands of eight people who sat here, under new white paint"""
        p.quad(0, -.0015, .0, 1.84, .90, None, 'mat_w2_wallhands', uv=[(0, 0), (1, 0), (1, 1), (0, 1)]) if False else p.add([(-.92, -.0015, -.45), (.92, -.0015, -.45), (.92, -.0015, .45), (-.92, -.0015, .45)], [[0, 1, 2, 3]], 'mat_w2_wallhands', uv=[(0, 0), (1, 0), (1, 1), (0, 1)]); p.extra.update(decal=True, cause='those who waited there in 1996, painted over later')
