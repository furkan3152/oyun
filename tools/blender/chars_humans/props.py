"""Worn things: straps, bags, headphones, sash, brooch, badge. Simple solids shaped against the dressed body; colours sit in a small patch sheet inside the clothes atlas."""
import numpy as np
from scipy import ndimage
from scipy.spatial import cKDTree
import mh, forge as fg, export as ex, garment as gm, skin
from forge import unit, smooth, lin, srgb
class Trim:
    "patch sheet: every patch is a small flat material with a little life in it"
    def __init__(s, P, mat, rect, n=4, res=256): s.P, s.mat, s.rect, s.n, s.res = P, mat, rect, n, res; s.A = ex.atlas(res); s.i = 0
    def patch(s, col, smo=.4, met=0., kind=None, seed=0, wear=.12):
        k = s.i; s.i += 1; q = s.res // s.n; x, y = k % s.n * q, k // s.n * q; nz = fg.noise(q, q, q / 3, 40 + k); fine = fg.noise(q, q, 3, 50 + k); c = lin(np.array(col)) * (1 + wear * .5 * nz + wear * .4 * fine)[..., None]; h = np.zeros((q, q))
        if kind == 'web': yy, xx = np.mgrid[0:q, 0:q]; h = .5 * np.sin(yy * 2.1) * np.sin(xx * 1.05); c = c * (1 + .12 * h)[..., None]
        if kind == 'brush': b = ndimage.gaussian_filter(np.random.default_rng(k).standard_normal((q, q)), (.6, 14)) * 6; c = c * (1 + .06 * b)[..., None]; h = b * .1
        s.A['BC'][y:y + q, x:x + q] = srgb(np.clip(c, 0, 1)); s.A['N'][y:y + q, x:x + q] = fg.height_normal(h, 1., .25); s.A['MOS'][y:y + q, x:x + q] = np.stack([np.full((q, q), met), np.ones((q, q)), np.zeros((q, q)), np.clip(smo + .05 * nz, 0, 1)], -1); e = 4 / s.res; r = (x / s.res + e, y / s.res + e, (x + q) / s.res - e, (y + q) / s.res - e); return tuple(ex.rect_uv(np.array(r).reshape(2, 2), s.rect).ravel())
    def done(s): s.P.atl.setdefault('_' + s.mat, []).append((s.A, s.rect))
def cloth_weights(P, v, k=6, src=None):
    "weights from the nearest worn cloth (or skin); src = only these pieces"
    t, w = [], []
    for p in src or P.pieces:
        if p.obj in ('Body',): t.append(p.v); w.append(p.W)
    t, w = np.vstack(t), np.vstack(w); d, i = cKDTree(t).query(v, k=k); q = 1 / (d + .004) ** 2; q /= q.sum(1, keepdims=True); return np.einsum('ij,ijk->ik', q, w[i])
def one(P, bone, n): W = np.zeros((n, len(P.nm))); W[:, P.nm.index(bone)] = 1; return W
def add(P, v, f, uv, rect, W, mat='cloth', obj='Body', n=None, ao=None, aok=True):
    n = fg.normals(v, f) if n is None else n
    if aok and ao is None: ao = .35 + .65 * fg.ao(v, n, P.trees + [fg.bvh(v, fg.tris(f)[0])], 18, .06)
    q = ex.Piece(v, f, ex.rect_uv(np.clip(uv, 0, 1), rect), n, W, mat, ao, None, obj); P.pieces.append(q); return q
def grid(nu, nv, closed_u=False):
    "faces and uv of a (nu, nv) vertex grid"
    i = np.arange(nu * nv).reshape(nu, nv); a = np.r_[np.arange(nu - 1), nu - 1] if closed_u else np.arange(nu - 1); b = (a + 1) % nu; f = np.stack([i[a][:, :-1], i[b][:, :-1], i[b][:, 1:], i[a][:, 1:]], -1).reshape(-1, 4); U = np.stack(np.meshgrid(np.arange(len(a) + 1) / len(a), np.linspace(0, 1, nv), indexing='ij'), -1); u = np.stack([U[:-1, :-1], U[1:, :-1], U[1:, 1:], U[:-1, 1:]], 2).reshape(-1, 4, 2); return f, u
def orient(v, f, uv, c=None):
    n = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]); m = v[f].mean(1); s = fg.dot(n, m - (m.mean(0) if c is None else c)).sum(); return (f, uv) if s > 0 else (f[:, ::-1], uv[:, ::-1])
def path_frames(p, up=(0, 0, 1)):
    t = unit(np.gradient(p, axis=0)); u = np.broadcast_to(np.asarray(up, float), p.shape); s = unit(np.cross(t, u)); return t, s, np.cross(s, t)
def tube(p, r, sides=8, closed=False, flat=1.0, up=(0, 0, 1)):
    "round (or flattened) rod along a path; r scalar or per point"
    p = np.asarray(p, float); t, s, u = path_frames(p, up); r = np.broadcast_to(r, len(p)); a = np.arange(sides) / sides * 2 * np.pi; v = p[None] + (s[None] * np.cos(a)[:, None, None] + u[None] * np.sin(a)[:, None, None] * flat) * r[None, :, None]; f, uv = grid(sides, len(p), True); v = v.reshape(-1, 3)
    if not closed:
        k = len(v); v = np.vstack([v, p[:1], p[-1:]]); i = np.arange(sides); j = (i + 1) % sides; L = len(p); f = np.vstack([f, np.stack([j * L, i * L, np.full(sides, k), np.full(sides, -1)], 1), np.stack([i * L + L - 1, j * L + L - 1, np.full(sides, k + 1), np.full(sides, -1)], 1)]); uv = np.vstack([uv, np.full((2 * sides, 4, 2), .5)])
    n = np.cross(v[f[0, 1]] - v[f[0, 0]], v[f[0, 2]] - v[f[0, 0]])
    if n @ (v[f[0, :3]].mean(0) - p[0]) < 0: k = f[:, 3] < 0; f2 = f[:, ::-1].copy(); f2[k] = f[k][:, [1, 0, 2, 3]]; uv = np.where(k[:, None, None], uv[:, [1, 0, 2, 3]], uv[:, ::-1]); f = f2
    return v, f, uv
def lathe(prof, o, ax, sides=20, up=(0, 0, 1)):
    "prof [(radius, height along ax)]"
    ax = unit(np.asarray(ax, float)); s = unit(np.cross(ax, up)); u = np.cross(s, ax); a = np.arange(sides) / sides * 2 * np.pi; pr = np.asarray(prof, float); v = np.asarray(o)[None, None] + (s * np.cos(a)[:, None] + u * np.sin(a)[:, None])[:, None] * pr[None, :, 0:1] + ax * pr[None, :, 1:2]; f, uv = grid(sides, len(pr), True); v = v.reshape(-1, 3); f, uv = orient(v, f, uv); return v, f, uv
def rbox(size, seg=2, bev=.5):
    "soft box centred on 0: a subdivided cube pulled to its limit"
    x, y, z = np.asarray(size) / 2; b = min(x, y, z) * bev; L = lambda h: [-h, -h + b, h - b, h]; import itertools
    V, F_ = [], []; idx = {}
    def vid(p):
        k = tuple(np.round(p, 6))
        if k not in idx: idx[k] = len(V); V.append(p)
        return idx[k]
    for ax in range(3):
        o = [i for i in range(3) if i != ax]; g1, g2 = L([x, y, z][o[0]]), L([x, y, z][o[1]])
        for s in (-1, 1):
            for i in range(3):
                for j in range(3):
                    q = []
                    for a, c in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)): p = [0, 0, 0]; p[ax] = s * [x, y, z][ax]; p[o[0]] = g1[a]; p[o[1]] = g2[c]; q.append(vid(p))
                    F_.append(q)
    V, F_ = np.array(V, float), np.array(F_); uv = np.zeros((len(F_), 4, 2)); s = fg.subdivide(F_, len(V), uv, seg); v = s.S @ V; f = s.f; n = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]); flip = fg.dot(n, v[f].mean(1)) < 0; f = np.where(flip[:, None], f[:, ::-1], f); n = np.abs(fg.normals(v, f))[f].mean(1); k = n.argmax(1); q = v / (np.abs(v).max(0) * 2) + .5; u = np.stack([np.where(k == 0, q[:, 1][f].T, q[:, 0][f].T).T, np.where(k == 2, q[:, 1][f].T, q[:, 2][f].T).T], -1); return v, f, u
def ring(P, origin, normal, start, a0, a1, n, width, rows=3, off=.004, thick=.002, relax=3, reach=.45, trees=None, sink=.35):
    """a band laid on the dressed body: rays leave `origin` inside the plane (normal) and stop on the outermost cloth.
    returns outer grid (n, rows, 3) with outward normals"""
    from mathutils import Vector
    N = unit(np.asarray(normal, float)); X = unit(np.asarray(start, float) - N * (np.asarray(start, float) @ N)); Y = np.cross(N, X); an = np.radians(np.linspace(a0, a1, n)); D = np.cos(an)[:, None] * X + np.sin(an)[:, None] * Y; G = np.zeros((n, rows, 3)); tr = trees or P.trees + [fg.bvh(P.v, P.bt)]
    for j in range(rows):
        o = np.asarray(origin, float) + N * width * (j / (rows - 1) - .5)
        for i in range(n):
            b = None
            for t in tr:
                h, _, _, d = t.ray_cast(Vector(o + D[i] * reach), Vector(-D[i]), reach)
                if h is not None and (b is None or d < b): b = d
            G[i, j] = o + D[i] * ((reach - b) if b is not None else np.nan)
    m = np.isnan(G[..., 0]); 
    if m.any():
        for j in range(rows): k = ~m[:, j]; r = np.linalg.norm(np.nan_to_num(G[:, j]) - (np.asarray(origin) + N * width * (j / (rows - 1) - .5)), axis=1); r = np.interp(np.arange(n), np.nonzero(k)[0], r[k]); G[:, j] = np.asarray(origin) + N * width * (j / (rows - 1) - .5) + D * r[:, None]
    for _ in range(relax): R = G.copy(); R[1:-1] = (G[:-2] + G[2:]) / 2; d = fg.dot(R - G, D[:, None]); G = G + D[:, None] * np.maximum(d, d * sink)[..., None]      # a taut band bridges hollows
    G = G + D[:, None] * off; return G, np.broadcast_to(D[:, None], G.shape)
def taut(G, D, o, n=14, gap=.0015):
    "a strap under load: it spans the hollows, lies flat across its width and never follows every fold below"
    R0 = np.einsum('ijk,ijk->ij', G - o, D); R = R0.copy()
    for _ in range(n): Q = R.copy(); Q[1:-1] = .5 * R[1:-1] + .25 * (R[:-2] + R[2:]); R = np.maximum(R0, Q)
    j = np.linspace(-1, 1, R.shape[1]); m, b = R.mean(1, keepdims=True), (R @ j / (j @ j))[:, None] * .6; L = m + b * j; L += np.maximum((R - L).max(1, keepdims=True), 0)
    for _ in range(3): Q = L.copy(); Q[1:-1] = .5 * L[1:-1] + .25 * (L[:-2] + L[2:]); L = np.maximum(Q, R)
    return G + D * (L + gap - R0)[..., None]
def band(P, G, D, thick, rect, W=None, closed=False, **k):
    "closed cross-section strip from a ring grid"
    n, r, _ = G.shape; V = np.concatenate([G + D * thick, (G - D * thick * .5)[:, ::-1]], 1); f, uv = grid(2 * r, n, True); v = V.transpose(1, 0, 2).reshape(-1, 3); uv = uv[..., ::-1].copy(); c = G.mean((0, 1)); fn = np.cross(v[f[0, 1]] - v[f[0, 0]], v[f[0, 2]] - v[f[0, 0]])
    if fn @ D[0, 0] < 0: f, uv = f[:, ::-1], uv[:, ::-1]
    uv[..., 1] = np.clip(uv[..., 1] * 2, 0, 1); return add(P, v, f, uv, rect, cloth_weights(P, v) if W is None else W, **k)
# ---------------------------------------------------------------- the things themselves
def headphones(P, tr, shell=(.10, .10, .11), pad=(.06, .06, .065), accent=(.42, .43, .45), out=(0, 0, 0)):
    "over-ear headphones resting round the neck"
    a, b, m = tr.patch(shell, .52), tr.patch(pad, .30, 0, None, 1, .3), tr.patch(accent, .62, .85, 'brush'); nk = P.up * 0 + np.array(P.B['Neck'][1]) - P.up; c = np.array([0, nk[1] - .012, nk[2] + .034]); an = np.radians(np.linspace(-58, 238, 21)); R = .083; pt = np.stack([np.cos(an) * R * .98, np.sin(an) * R * .92 + .004, .010 * np.sin(an) + .016 * np.sin(an) * (np.sin(an) > 0) - .010], 1) + c; pt = pt + np.outer(smooth(-.030, -.095, pt[:, 1]), np.array(out)) * np.stack([np.sign(pt[:, 0]), pt[:, 0] * 0 + 1, pt[:, 0] * 0 + 1], 1); W = lambda n: one(P, 'Neck', n) * .35 + one(P, 'UpperChest', n) * .65
    q = np.vstack([pt]); v, f, u = tube(q, np.interp(np.arange(21), [0, 3, 10, 17, 20], [.0050, .0062, .0085, .0062, .0050]), 6, flat=.55); add(P, v, f, u, a, W(len(v)), obj='Headphones'); s = pt[4:17] + unit(c - pt[4:17]) * .0045; v, f, u = tube(s, .0072, 6, flat=.6); add(P, v, f, u, b, W(len(v)), obj='Headphones')
    for i, sg in ((0, 1), (-1, -1)):
        o = pt[i] + np.array([sg * .002, -.018, -.012]); ax = unit(np.array([sg * .52, -.80, .30])); e = .037; v, f, u = lathe([(0, .013), (e * .55, .0125), (e * .86, .0095), (e * .97, .004), (e, -.002), (e * .97, -.007), (e * .80, -.009)], o, ax, 24); add(P, v, f, u, a, W(len(v)), obj='Headphones'); v, f, u = lathe([(e * .82, -.007), (e * 1.0, -.010), (e * 1.02, -.016), (e * .92, -.022), (e * .66, -.0235), (e * .52, -.019), (e * .48, -.013), (0, -.012)], o, ax, 22); add(P, v, f, u, b, W(len(v)), obj='Headphones'); v, f, u = lathe([(0, .0142), (e * .40, .0139), (e * .44, .0120)], o, ax, 18); add(P, v, f, u, m, W(len(v)), obj='Headphones'); y = np.stack([pt[i], pt[i] * .5 + (o + ax * .004) * .5 + [0, 0, .006], o + ax * .006]); v, f, u = tube(y, .0042, 6); add(P, v, f, u, m, W(len(v)), obj='Headphones')
def backpack(P, tr, col=(.17, .20, .21), trim=(.09, .10, .105), rect=None, res=384, under=None, on=None, seg=1):
    "school-bag sized day pack with a front pocket and shoulder straps"
    w = tr.patch(trim, .22, 0, 'web'); z = tr.patch((.30, .30, .31), .55, .7, 'brush'); uc = np.array(P.B['UpperChest'][1]) - P.up; from mathutils import Vector
    ys = [t.ray_cast(Vector((x, .6, uc[2] - .10)), Vector((0, -1, 0)), .6)[0] for t in P.trees for x in (-.05, .05)]; yb = max(h.y for h in ys if h is not None); g = gm.G(); V, F_, U = [], [], []
    def solid(size, at, tilt=0, bulge=0., seg=2, bev=.7):
        v, f, u = rbox(size, seg, bev); k = np.clip(v[:, 1] / (size[1] / 2), 0, 1); v[:, 1] += bulge * k * (1 - (v[:, 0] / size[0] * 2) ** 2) * (1 - (v[:, 2] / size[2] * 2 + .25) ** 2 * .7); top = smooth(.1, .5, v[:, 2] / size[2]); v[:, 1] -= top * size[1] * .22 * k; v[:, 0] *= 1 - .10 * top; c, s = np.cos(tilt), np.sin(tilt); v = v @ np.array([[1, 0, 0], [0, c, s], [0, -s, c]]); return v + np.asarray(at), f, u
    A = [solid((.285, .125, .43), (0, yb + .062, uc[2] - .155), .07, .022, 1), solid((.225, .050, .20), (0, yb + .140, uc[2] - .245), .07, .014, seg)]; W = lambda n: one(P, 'UpperChest', n) * .75 + one(P, 'Chest', n) * .25
    q = ex.atlas(res); yy, xx = np.mgrid[0:res, 0:res] / res; n1, n2 = fg.noise(res, res, 70, 61), fg.noise(res, res, 9, 62); h = .5 * np.sin(yy * res * 1.9) * np.sin(xx * res * 1.9) + .9 * n2 + 2.2 * n1; zp = np.exp(-((yy - .80) / .008) ** 2) + np.exp(-((yy - .805) / .02) ** 2) * .4; sm_ = np.exp(-(np.minimum(np.abs(xx - .06), np.abs(xx - .94)) / .006) ** 2) + np.exp(-(np.abs(yy - .06) / .006) ** 2); c = lin(np.array(col)) * (1 + .10 * n1 + .05 * n2 - .35 * np.clip(sm_, 0, 1) - .45 * np.clip(zp, 0, 1))[..., None]; c = c * (1 + .25 * smooth(.90, 1, yy) * (n2 > 0))[..., None]; q['BC'] = srgb(np.clip(c, 0, 1)); q['N'] = fg.height_normal(h - 3 * sm_ - 2 * zp, 1., .16); q['MOS'][..., 3] = .24 + .05 * n1; P.atl.setdefault('_cloth', []).append((q, rect))
    for v, f, u in A: add(P, v, f, u, rect, W(len(v)), obj='Backpack')
    hv = np.array([[-.035, yb + .035, uc[2] + .062], [-.030, yb + .036, uc[2] + .088], [0, yb + .037, uc[2] + .096], [.030, yb + .036, uc[2] + .088], [.035, yb + .035, uc[2] + .062]]); v, f, u = tube(hv, .0065, 6, flat=.6); add(P, v, f, u, w, W(len(v)), obj='Backpack')
    for s in (1, -1):
        G, D = ring(P, (s * .128, .0, uc[2] - .035), (1, s * .10, 0), (0, 1, .55), 0, 214, 26, .046, 4, .0075, relax=8, trees=under, sink=0.); G = taut(G, D, np.array([s * .128, .0, uc[2] - .035])); th = np.interp(np.arange(26), [0, 3, 15, 19, 25], [.005, .007, .006, .003, .002])[:, None, None]; k = np.interp(np.arange(26), [0, 14, 19, 25], [1, 1, .5, .42])[:, None, None]; m = G.mean(1, keepdims=True); G = m + (G - m) * k; band(P, G, D, th, w, W=cloth_weights(P, np.concatenate([G + D * th, (G - D * th * .5)[:, ::-1]], 1).transpose(1, 0, 2).reshape(-1, 3), src=on), obj='Backpack')
        e = G[-1].mean(0); L = np.linspace(0, 1, 9)[:, None]; b0 = np.array([s * .125, yb + .015, uc[2] - .33]); side = np.array([s * .205, .015, (e[2] + b0[2]) / 2 - .02]); pth = e * (1 - L) ** 2 + 2 * side * L * (1 - L) + b0 * L ** 2; co = P_coll(P); pth, _, _, _ = co.push(pth, np.full(9, .008)); v, f, u = tube(pth, .011, 6, flat=.18, up=(s, 0, .2)); add(P, v, f, u, w, cloth_weights(P, v), obj='Backpack'); v, f, u = rbox((.034, .010, .024), 1, .4); add(P, v + e + [0, -.004, 0], f, u, z, cloth_weights(P, v + e), obj='Backpack')
def P_coll(P):
    import hair
    if not hasattr(P, '_co') or P._cn != len(P.cols): P._co = hair.Coll(P, True, -9.); P._cn = len(P.cols)
    return P._co
def cords(P, tr, col=(.80, .76, .72), length=.15):
    "hood draw strings hanging from the collar"
    a = tr.patch(col, .2, 0, 'web'); m = tr.patch((.6, .6, .62), .7, .9); co = P_coll(P); nk = np.array(P.B['Neck'][1]) - P.up
    for s, k in ((1, 1.), (-1, .86)): z = np.linspace(0, 1, 10)[:, None]; p = np.array([s * .042, -.115, nk[2] - .030]) + z * np.array([s * .006, -.02, -length * k]) + np.stack([.004 * np.sin(z[:, 0] * 5 + s), z[:, 0] * 0, z[:, 0] * 0], 1); p, n, _, _ = co.push(p, np.full(10, .0035)); p = p + n * 0; v, f, u = tube(p, .0024, 6, up=(0, -1, 0)); add(P, v, f, u, a, cloth_weights(P, v)); v, f, u = tube(np.stack([p[-1] + [0, 0, .002], p[-1] - [0, 0, .014]]), .0030, 7, up=(0, -1, 0)); add(P, v, f, u, m, cloth_weights(P, v))
def daffodil(P, tr, at, n, size=.021):
    "enamel brooch: six petals and a trumpet"
    y, d, g = tr.patch((.93, .77, .20), .72), tr.patch((.86, .56, .12), .72), tr.patch((.72, .60, .36), .72, .9); n = unit(np.asarray(n, float)); u = unit(np.cross([0, 0, 1], n)); w = np.cross(n, u); o = np.asarray(at) + n * .003; fr = lambda q: o + q[:, :1] * u + q[:, 1:2] * w + q[:, 2:] * n; W = lambda v: cloth_weights(P, v)
    v, f, uv = lathe([(0, .0002), (size * .5, .0006), (size * .52, 0), (size * .4, -.001)], o - n * .001, n, 12); add(P, v, f, uv, g, W(v))
    for i in range(6): a = i * np.pi / 3 + .2; r = np.linspace(.12, 1, 6) * size; wd = size * .34 * np.array([.5, .8, 1, .92, .55, .06]); L = [np.array([ri, sgn * wi, .0025 + (.0016 if sgn == 0 else 0) + .0025 * (ri / size) ** 2 + (.0006 if i % 2 else 0)]) for ri, wi in zip(r, wd) for sgn in (-1, 0, 1)]; q = np.array(L); q = np.stack([q[:, 0] * np.cos(a) - q[:, 1] * np.sin(a), q[:, 0] * np.sin(a) + q[:, 1] * np.cos(a), q[:, 2]], 1); v = fr(q); f, uv = grid(6, 3); f, uv = orient(v, f, uv, v.mean(0) - n); add(P, v, f, uv, y, W(v))
    v, f, uv = lathe([(size * .17, .003), (size * .20, .007), (size * .27, .0125), (size * .33, .0145), (size * .30, .0140), (size * .16, .008), (0, .006)], o, n, 14); add(P, v, f, uv, d, W(v))
