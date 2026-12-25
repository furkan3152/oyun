"""Small numpy SDF modelling kernel: primitives, smooth booleans, noise, surface-nets polygoniser.
Every shape is a function p(N,3 float32) -> distance(N). Metres, Blender axes (x = character's left, -y = forward, z up)."""
import numpy as np
F = np.float32

def A(v): return np.asarray(v, F)
def norm(v): return np.sqrt(np.einsum('ij,ij->i', v, v))
def unit(v):
    v = np.asarray(v, np.float64); return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-12)
def smoothstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def bump(x, c, w): return np.exp(-((x - c) / w) ** 2)
def mix(a, b, t): return a + (b - a) * t

def rot(axis, deg):
    a = np.radians(deg); c, s = np.cos(a), np.sin(a); x, y, z = unit(axis)
    return np.array([[c + x*x*(1-c), x*y*(1-c) - z*s, x*z*(1-c) + y*s],
                     [y*x*(1-c) + z*s, c + y*y*(1-c), y*z*(1-c) - x*s],
                     [z*x*(1-c) - y*s, z*y*(1-c) + x*s, c + z*z*(1-c)]])
def rx(d): return rot((1, 0, 0), d)
def ry(d): return rot((0, 1, 0), d)
def rz(d): return rot((0, 0, 1), d)

# ---- booleans
def smin(a, b, k):
    if k <= 0: return np.minimum(a, b)
    h = np.maximum(k - np.abs(a - b), 0) / k
    return np.minimum(a, b) - h * h * k * .25
def smax(a, b, k): return -smin(-a, -b, k)
def union(*fs, k=0.0):
    def f(p):
        d = fs[0](p)
        for g in fs[1:]: d = smin(d, g(p), k)
        return d
    return f
def sub(a, b, k=0.0): return lambda p: smax(a(p), -b(p), k)
def inter(a, b, k=0.0): return lambda p: smax(a(p), b(p), k)
def offset(a, r): return lambda p: a(p) - r
def mirror(f):
    "evaluate f on |x| (f modelled on the +x side)"
    def g(p):
        q = p.copy(); q[:, 0] = np.abs(q[:, 0]); return f(q)
    return g
def flip(f):
    def g(p):
        q = p.copy(); q[:, 0] = -q[:, 0]; return f(q)
    return g

# ---- primitives
def sphere(c, r):
    c = A(c); return lambda p: norm(p - c) - F(r)
def ellipsoid(c, r, R=None):
    c, r = A(c), A(r); M = None if R is None else A(R)
    def f(p):
        q = p - c
        if M is not None: q = q @ M           # world->local for column-axes R
        k0 = norm(q / r); k1 = norm(q / (r * r)) + 1e-9
        return np.where(k0 < 1e-3, -r.min(), k0 * (k0 - 1) / k1)
    return f
def capsule(a, b, ra, rb=None):
    a, b = A(a), A(b); rb = ra if rb is None else rb; ab = b - a; l2 = float(ab @ ab) + 1e-12
    def f(p):
        q = p - a; h = np.clip(q @ ab / l2, 0, 1)
        return norm(q - h[:, None] * ab) - (F(ra) + F(rb - ra) * h)
    return f
def box(c, h, r=0.005, R=None):
    c, h = A(c), A(h) - F(r); M = None if R is None else A(R)
    def f(p):
        q = p - c
        if M is not None: q = q @ M
        q = np.abs(q) - h
        return norm(np.maximum(q, 0)) + np.minimum(q.max(1), 0) - F(r)
    return f
def torus(c, R0, r, R=None, sy=1.0):
    "ring in local xy plane, sy squashes the ring in local y"
    c = A(c); M = None if R is None else A(R)
    def f(p):
        q = p - c
        if M is not None: q = q @ M
        a = np.sqrt(q[:, 0] ** 2 + (q[:, 1] / F(sy)) ** 2) - F(R0)
        return np.sqrt(a * a + q[:, 2] ** 2) - F(r)
    return f
def plane(c, n):
    c, n = A(c), A(unit(n)); return lambda p: (p - c) @ n

def spline(pts, n):
    "Catmull-Rom resample of k points (any dimension) to n samples"
    P = np.asarray(pts, float); k = len(P)
    if k == 2: return P[0] + (P[1] - P[0]) * np.linspace(0, 1, n)[:, None]
    P = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]])
    t = np.linspace(0, k - 1, n); i = np.minimum(t.astype(int), k - 2); u = (t - i)[:, None]
    a, b, c, d = P[i], P[i + 1], P[i + 2], P[i + 3]
    return .5 * (2*b + (c - a)*u + (2*a - 5*b + 4*c - d)*u**2 + (3*b - a - 3*c + d)*u**3)
def interp(zs, vs):
    "smooth (C1) 1-D profile through (zs, vs)"
    from scipy.interpolate import PchipInterpolator
    g = PchipInterpolator(zs, vs); lo, hi = zs[0], zs[-1]
    t = np.linspace(lo, hi, 512); tab = g(t).astype(F)
    return lambda z: np.interp(z, t, tab).astype(F)

def tube(pts, radii, n=None, k=0.0, flat=None):
    """swept round tube through pts; radii same length. Returns f; f.info(p) -> (d, t 0..1 along, nearest axis point)"""
    n = n or max(2, (len(pts) - 1) * 4 + 1)
    P = spline(pts, n).astype(F); r = spline(np.asarray(radii, float)[:, None], n)[:, 0].astype(F)
    r = np.maximum(r, 1e-4)
    a, b = P[:-1], P[1:]; ab = b - a; l2 = (ab * ab).sum(1) + 1e-12
    c = P.mean(0); br = float(np.linalg.norm(P - c, axis=1).max() + r.max())
    def info(p):
        best = np.full(len(p), 1e9, F); t = np.zeros(len(p), F); ax = np.zeros((len(p), 3), F)
        for i in range(len(a)):
            q = p - a[i]; h = np.clip(q @ ab[i] / l2[i], 0, 1); x = h[:, None] * ab[i]
            d = norm(q - x) - (r[i] + (r[i + 1] - r[i]) * h)
            m = d < best
            best[m] = d[m]; t[m] = (i + h[m]) / len(a); ax[m] = a[i] + x[m]
        return best, t, ax
    def f(p):
        lb = norm(p - c) - br; far = lb > .05
        if far.all(): return lb + .001
        out = lb.astype(F); near = ~far; q0 = p[near]
        best = np.full(len(q0), 1e9, F)
        for i in range(len(a)):
            q = q0 - a[i]; h = np.clip(q @ ab[i] / l2[i], 0, 1)
            best = np.minimum(best, norm(q - h[:, None] * ab[i]) - (r[i] + (r[i + 1] - r[i]) * h))
        out[near] = best
        return out
    f.info = info; f.pts = P; f.radii = r
    return f

def loft(zs, rxs, rys, cxs=None, cys=None, power=2.0, k=0.01):
    """vertical elliptical/superelliptical loft with rounded ends"""
    X, Y = interp(zs, rxs), interp(zs, rys)
    CX = interp(zs, cxs) if cxs is not None else (lambda z: 0)
    CY = interp(zs, cys) if cys is not None else (lambda z: 0)
    lo, hi = zs[0], zs[-1]
    def f(p):
        z = np.clip(p[:, 2], lo, hi); a, b = X(z), Y(z)
        u = np.abs(p[:, 0] - CX(z)) / a; v = np.abs(p[:, 1] - CY(z)) / b
        if power == 2.0:
            k0 = np.sqrt(u*u + v*v); k1 = np.sqrt((u/a)**2 + (v/b)**2) + 1e-9
            d = np.where(k0 < 1e-3, -np.minimum(a, b), k0 * (k0 - 1) / k1)
        else:
            q = (u**power + v**power + 1e-12) ** (1/power)
            g = np.sqrt((u**(power-1)/a)**2 + (v**(power-1)/b)**2) / (q**(power-1) + 1e-6) + 1e-6
            d = (q - 1) / np.maximum(g, 1/np.maximum(a, b))
        return smax(d.astype(F), np.maximum(lo - p[:, 2], p[:, 2] - hi), k)
    f.X, f.Y, f.CX, f.CY = X, Y, CX, CY
    return f

# ---- noise (value noise on a hashed lattice, C2)
def _hash(ix, iy, iz, s):
    h = (ix * 374761393 + iy * 668265263 + iz * 2147483647 + s * 1274126177) & 0xffffffff
    h = ((h ^ (h >> 13)) * 1274126177) & 0xffffffff
    return ((h ^ (h >> 16)) & 0xffff).astype(F) / 65535
def noise(p, freq=1.0, seed=0):
    "-1..1"
    q = p * F(freq) if np.isscalar(freq) else p * A(freq)
    i = np.floor(q).astype(np.int64); f = (q - i).astype(F); u = f*f*f*(f*(f*6 - 15) + 10)
    r = 0
    for dx in (0, 1):
        for dy in (0, 1):
            for dz in (0, 1):
                w = (u[:, 0] if dx else 1-u[:, 0]) * (u[:, 1] if dy else 1-u[:, 1]) * (u[:, 2] if dz else 1-u[:, 2])
                r = r + w * _hash(i[:, 0]+dx, i[:, 1]+dy, i[:, 2]+dz, seed)
    return r * 2 - 1
def fbm(p, freq, oct=3, seed=0):
    r, a = 0, 1.0; s = 0
    for o in range(oct):
        r = r + a * noise(p, np.asarray(freq) * 2.03 ** o if not np.isscalar(freq) else freq * 2.03 ** o, seed + o); s += a; a *= .5
    return r / s

# ---- evaluation helpers
def chunked(f, p, n=120000):
    if len(p) <= n: return np.asarray(f(p))
    return np.concatenate([np.asarray(f(p[i:i + n])) for i in range(0, len(p), n)])
def grad(f, p, e=4e-4):
    k = A([[1, -1, -1], [-1, -1, 1], [-1, 1, -1], [1, 1, 1]])
    def g(q):
        r = 0
        for v in k: r = r + v[None] * f(q + v * F(e))[:, None]
        return r / (4 * F(e))
    return chunked(g, p)
def project(f, p, it=3, step=.004, e=4e-4):
    for _ in range(it):
        d = chunked(f, p); g = grad(f, p, e); m = d / np.maximum((g * g).sum(1), .05)
        p = p - (np.clip(m, -step, step)[:, None] * g).astype(F)
    return p

def polygonise(f, lo, hi, cell, relax=4, tol=1.7):
    """naive surface nets on a narrow band, relaxed and re-projected. returns verts, quads (CCW outside)"""
    lo, hi = np.asarray(lo, float), np.asarray(hi, float); B = 4
    nb = np.ceil((hi - lo) / (cell * B)).astype(int) + 1; n = nb * B + 1
    ax = [lo[i] + np.arange(n[i]) * cell for i in range(3)]
    cs = [ax[i][:-1].reshape(-1, B)[:, 0] + cell * B / 2 for i in range(3)]
    C = np.stack(np.meshgrid(*cs, indexing='ij'), -1).reshape(-1, 3).astype(F)
    dc = chunked(f, C)
    act = np.abs(dc) < cell * B * tol
    act = act.reshape(nb)
    V = np.repeat(np.repeat(np.repeat(np.where(dc.reshape(nb) < 0, F(-1), F(1)), B, 0), B, 1), B, 2)
    V = np.pad(V, ((0, 1),) * 3, mode='edge')
    mask = np.zeros(n, bool); ab = np.argwhere(act)
    o = np.stack(np.meshgrid(*[np.arange(B + 1)] * 3, indexing='ij'), -1).reshape(-1, 3)
    idx = (ab[:, None] * B + o[None]).reshape(-1, 3); mask[idx[:, 0], idx[:, 1], idx[:, 2]] = True
    I = np.argwhere(mask); P = np.stack([ax[i][I[:, i]] for i in range(3)], 1).astype(F)
    V[mask] = chunked(f, P)
    V[V == 0] = 1e-7
    S = V < 0
    cnt = np.zeros(n - 1, np.int8)
    for dx in (0, 1):
        for dy in (0, 1):
            for dz in (0, 1): cnt += S[dx:n[0]-1+dx, dy:n[1]-1+dy, dz:n[2]-1+dz]
    cellmask = (cnt > 0) & (cnt < 8); cells = np.argwhere(cellmask)
    ids = np.full(n - 1, -1, np.int64); ids[cellmask] = np.arange(len(cells))
    acc = np.zeros((len(cells), 3)); num = np.zeros(len(cells))
    for axis in range(3):
        e = np.zeros(3, int); e[axis] = 1; oth = [i for i in range(3) if i != axis]
        for a in (0, 1):
            for b in (0, 1):
                c0 = cells.copy(); c0[:, oth[0]] += a; c0[:, oth[1]] += b; c1 = c0 + e
                v0 = V[tuple(c0.T)]; v1 = V[tuple(c1.T)]; m = (v0 < 0) != (v1 < 0)
                t = v0[m] / (v0[m] - v1[m]); acc[m] += c0[m] + t[:, None] * e; num[m] += 1
    verts = (lo + acc / num[:, None] * cell).astype(F)
    quads = []
    for axis in range(3):
        u, v = (axis + 1) % 3, (axis + 2) % 3
        sl0 = [slice(None)] * 3; sl1 = [slice(None)] * 3; sl0[axis] = slice(0, -1); sl1[axis] = slice(1, None)
        ch = S[tuple(sl0)] != S[tuple(sl1)]; E = np.argwhere(ch)
        E = E[(E[:, u] > 0) & (E[:, v] > 0) & (E[:, u] < n[u] - 1) & (E[:, v] < n[v] - 1)]
        inside0 = S[tuple(E.T)]
        def c(du, dv):
            q = E.copy(); q[:, u] -= du; q[:, v] -= dv; return ids[tuple(q.T)]
        q = np.stack([c(1, 1), c(0, 1), c(0, 0), c(1, 0)], 1)
        q[~inside0] = q[~inside0][:, ::-1]; quads.append(q)
    quads = np.vstack(quads); quads = quads[(quads >= 0).all(1)]
    verts = project(f, verts, 2, cell)
    if relax:
        e = np.vstack([quads[:, [i, (i + 1) % 4]] for i in range(4)])
        for _ in range(relax):
            s = np.zeros_like(verts); k = np.zeros(len(verts), F)
            np.add.at(s, e[:, 0], verts[e[:, 1]]); np.add.at(k, e[:, 0], 1)
            verts = project(f, verts * .4 + (s / np.maximum(k, 1)[:, None]) * .6, 1, cell)
        verts = project(f, verts, 2, cell)
    return verts, quads
