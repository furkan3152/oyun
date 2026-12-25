"""Small numpy SDF toolkit: primitives, noise, surface nets, projection/relaxation."""
import numpy as np
from scipy.ndimage import map_coordinates

F = np.float32


def v3(*a):
    return np.array(a, F)


def smin(a, b, k):
    h = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1)
    return b + (a - b) * h - k * h * (1 - h)


def smax(a, b, k):
    return -smin(-a, -b, k)


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def rot(axis, deg):
    a = np.radians(deg)
    c, s = np.cos(a), np.sin(a)
    if axis == 'x':
        return np.array([[1, 0, 0], [0, c, -s], [0, s, c]], F)
    if axis == 'y':
        return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]], F)
    return np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]], F)


def ellipsoid(P, c, r, R=None, egg=0.0, p=2.0):
    """Ellipsoid; egg>0 widens the bottom (local -z); p>2 makes it boxier."""
    q = P - np.asarray(c, F)
    if R is not None:
        q = q @ R
    r = np.asarray(r, F)
    q = q / r
    if egg:
        t = np.clip(q[:, 2], -1.15, 1.15)
        s = 1 - egg * t
        q = q.copy()
        q[:, 0] /= s
        q[:, 1] /= s
    if p == 2.0:
        k0 = np.sqrt((q * q).sum(1))
    else:
        k0 = (np.abs(q) ** p).sum(1) ** (1 / p)
    k1 = np.sqrt(((q / r) ** 2).sum(1)) + 1e-6
    return k0 * (k0 - 1) / k1


def sphere(P, c, r):
    return np.sqrt(((P - np.asarray(c, F)) ** 2).sum(1)) - r


def cone(P, a, b, ra, rb, flat=None):
    """Tapered capsule. flat=(axis_vec, scale) squashes the section along axis_vec."""
    a = np.asarray(a, F)
    b = np.asarray(b, F)
    ab = b - a
    q = P - a
    if flat is not None:
        n = np.asarray(flat[0], F)
        n = n / np.linalg.norm(n)
        d = q @ n
        ax = ab / np.linalg.norm(ab)
        q = q + np.outer(d * (1 / flat[1] - 1), n)
    t = np.clip(q @ ab / (ab @ ab), 0, 1)
    return np.sqrt(((q - t[:, None] * ab) ** 2).sum(1)) - (ra + (rb - ra) * t)


def tube(P, pts, rad, sub=6):
    """Smooth radius/centre-line tube through control points (Catmull-Rom)."""
    pts, rad = catmull(np.asarray(pts, float), np.asarray(rad, float), sub)
    best = np.full(len(P), 1e9, F)
    for i in range(len(pts) - 1):
        best = np.minimum(best, cone(P, pts[i], pts[i + 1], rad[i], rad[i + 1]))
    return best


def catmull(pts, rad, sub):
    X = np.concatenate([pts, rad[:, None]], 1)
    X = np.concatenate([2 * X[:1] - X[1:2], X, 2 * X[-1:] - X[-2:-1]])
    out = []
    for i in range(1, len(X) - 2):
        for t in np.linspace(0, 1, sub, endpoint=False):
            p0, p1, p2, p3 = X[i - 1:i + 3]
            out.append(0.5 * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t
                              + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
    out.append(X[-2])
    out = np.array(out)
    return out[:, :3], out[:, 3]


# ---------------------------------------------------------------- noise
class Noise:
    def __init__(self, seed=1, n=64):
        self.n = n
        self.g = np.random.default_rng(seed).random((n, n, n)).astype(F) * 2 - 1

    def __call__(self, P, scale=1.0, off=0.0):
        q = P * scale + off
        i = np.floor(q)
        f = q - i
        f = f * f * (3 - 2 * f)
        c = ((i % self.n) + f).T
        g = self.g
        n = self.n
        i0 = np.floor(q).astype(np.int64) % n
        i1 = (i0 + 1) % n
        fx, fy, fz = f[:, 0], f[:, 1], f[:, 2]
        x0, y0, z0 = i0.T
        x1, y1, z1 = i1.T
        c00 = g[x0, y0, z0] * (1 - fx) + g[x1, y0, z0] * fx
        c10 = g[x0, y1, z0] * (1 - fx) + g[x1, y1, z0] * fx
        c01 = g[x0, y0, z1] * (1 - fx) + g[x1, y0, z1] * fx
        c11 = g[x0, y1, z1] * (1 - fx) + g[x1, y1, z1] * fx
        return (c00 * (1 - fy) + c10 * fy) * (1 - fz) + (c01 * (1 - fy) + c11 * fy) * fz

    def fbm(self, P, scale=1.0, octaves=4, gain=0.5):
        s = 0
        a = 1.0
        t = 0
        for o in range(octaves):
            s = s + a * self(P, scale * 2 ** o, off=17.3 * o)
            t += a
            a *= gain
        return s / t

    def ridged(self, P, scale=1.0, octaves=3):
        """thin crack-like lines -> 0 on the line, 1 far"""
        return np.abs(self.fbm(P, scale, octaves))


def worley(P, scale, seed=3):
    """distance to nearest and second nearest feature point (cell units)."""
    q = P * scale
    c = np.floor(q).astype(np.int64)
    d1 = np.full(len(P), 9.0, F)
    d2 = np.full(len(P), 9.0, F)
    idv = np.zeros(len(P), F)
    for dx in (-1, 0, 1):
        for dy in (-1, 0, 1):
            for dz in (-1, 0, 1):
                cc = c + np.array([dx, dy, dz])
                h = (cc[:, 0] * 73856093) ^ (cc[:, 1] * 19349663) ^ (cc[:, 2] * 83492791) ^ (seed * 2654435761)
                h = h & 0xFFFFFFFF
                r = []
                for _ in range(3):
                    h = (h * 1103515245 + 12345) & 0x7FFFFFFF
                    r.append((h >> 8 & 0xFFFF) / 65535.0)
                pt = cc + np.stack(r, 1)
                d = np.sqrt(((q - pt) ** 2).sum(1))
                m = d < d1
                d2 = np.where(m, d1, np.minimum(d2, d))
                idv = np.where(m, r[0], idv)
                d1 = np.where(m, d, d1)
    return d1, d2, idv


# ---------------------------------------------------------------- meshing
def chunked(f, P, n=400000):
    P = np.asarray(P, F)
    if len(P) <= n:
        return f(P).astype(F)
    return np.concatenate([f(P[i:i + n]).astype(F) for i in range(0, len(P), n)])


def grad(f, P, e=1.5e-3):
    g = np.zeros_like(P)
    for a in range(3):
        d = np.zeros(3, F)
        d[a] = e
        g[:, a] = (chunked(f, P + d) - chunked(f, P - d)) / (2 * e)
    return g


def normals(f, P, e=1.5e-3):
    g = grad(f, P, e)
    return g / (np.linalg.norm(g, axis=1, keepdims=True) + 1e-9)


def project(f, P, it=4, e=1.5e-3):
    P = P.copy()
    for _ in range(it):
        g = grad(f, P, e)
        d = chunked(f, P)
        P -= (np.clip(d / ((g * g).sum(1) + 1e-6), -0.03, 0.03))[:, None] * g
    return P


def surface_nets(f, lo, hi, h, relax=6, e=1.5e-3):
    """Uniform quad mesh of {f=0}: naive surface nets + tangential relaxation + projection."""
    lo = np.asarray(lo, F)
    hi = np.asarray(hi, F)
    n = np.ceil((hi - lo) / h).astype(int) + 1
    ax = [lo[i] + h * np.arange(n[i], dtype=F) for i in range(3)]
    V = np.empty(n, F)
    slab = max(1, int(300000 // (n[1] * n[2])))
    for i in range(0, n[0], slab):
        X, Y, Z = np.meshgrid(ax[0][i:i + slab], ax[1], ax[2], indexing='ij')
        V[i:i + slab] = f(np.stack([X.ravel(), Y.ravel(), Z.ravel()], 1).astype(F)).reshape(X.shape)
    S = V < 0
    cn = n - 1
    acc = np.zeros((*cn, 3), F)
    cnt = np.zeros(cn, F)
    corners = [(i, j, k) for i in (0, 1) for j in (0, 1) for k in (0, 1)]

    def sl(c):
        return tuple(slice(c[a], c[a] + cn[a]) for a in range(3))
    for a in range(3):
        for c in corners:
            if c[a] == 1:
                continue
            c2 = list(c)
            c2[a] = 1
            v0, v1 = V[sl(c)], V[sl(c2)]
            m = S[sl(c)] != S[sl(c2)]
            t = np.where(m, v0 / np.where(m, v0 - v1, 1), 0)
            for b in range(3):
                acc[..., b] += np.where(m, (t if b == a else c[b]), 0)
            cnt += m
    act = cnt > 0
    idx = np.full(cn, -1, np.int64)
    idx[act] = np.arange(act.sum())
    ijk = np.argwhere(act)
    P = lo + h * (ijk + acc[act] / cnt[act][:, None])
    quads = []
    for a in range(3):
        b, c = (a + 1) % 3, (a + 2) % 3
        s0 = [slice(None)] * 3
        s1 = [slice(None)] * 3
        s0[a] = slice(0, n[a] - 1)
        s1[a] = slice(1, n[a])
        m = S[tuple(s0)] != S[tuple(s1)]
        e_ = np.argwhere(m)
        ok = (e_[:, b] > 0) & (e_[:, c] > 0) & (e_[:, b] < n[b] - 1) & (e_[:, c] < n[c] - 1)
        e_ = e_[ok]
        ins = S[tuple(e_.T)]
        q = []
        for db, dc in ((-1, -1), (0, -1), (0, 0), (-1, 0)):
            z = e_.copy()
            z[:, b] += db
            z[:, c] += dc
            q.append(idx[tuple(z.T)])
        q = np.stack(q, 1)
        q[~ins] = q[~ins][:, ::-1]
        quads.append(q)
    Q = np.concatenate(quads)
    P = P.astype(F)
    if relax:
        ed = np.concatenate([Q[:, [0, 1]], Q[:, [1, 2]], Q[:, [2, 3]], Q[:, [3, 0]]])
        P = project(f, P, 2, e)
        for _ in range(relax):
            s = np.zeros_like(P)
            k = np.zeros(len(P), F)
            np.add.at(s, ed[:, 0], P[ed[:, 1]])
            np.add.at(k, ed[:, 0], 1)
            L = s / k[:, None] - P
            N = normals(f, P, e)
            L -= (L * N).sum(1, keepdims=True) * N
            P += 0.6 * L
            P = project(f, P, 1, e)
    return P, Q


def ray_root(f, O, D, t0, t1, steps=48, it=22):
    """first sign change of f along O + t D (outside->inside when marching t0->t1)."""
    O = np.asarray(O, F)
    D = np.asarray(D, F)
    ts = np.linspace(t0, t1, steps)
    a = np.full(len(O), t1, float)
    b = np.full(len(O), t1, float)
    prev = chunked(f, O + D * t0)
    done = np.zeros(len(O), bool)
    for i in range(1, steps):
        v = chunked(f, O + D * ts[i])
        m = (~done) & (np.sign(v) != np.sign(prev))
        a[m] = ts[i - 1]
        b[m] = ts[i]
        done |= m
        prev = v
    fa = chunked(f, (O + D * a[:, None]).astype(F))
    for _ in range(it):
        c = 0.5 * (a + b)
        fc = chunked(f, (O + D * c[:, None]).astype(F))
        l = np.sign(fc) == np.sign(fa)
        a = np.where(l, c, a)
        b = np.where(l, b, c)
    return (O + D * (0.5 * (a + b))[:, None]).astype(F)
