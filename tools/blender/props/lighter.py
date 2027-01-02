#!/opt/bl/bin/python
"""Lighter versions of the finished props, made from Models/<type>.fbx, so paint, unwrap and occlusion are the ones of the full model.
usage: lighter.py [--out DIR] [--dry] [type ...]     nothing = every prop of the plan that needs one; --stale = those whose full model or whose colours have changed since (mats.py!). DIR also gets <type>.npz for pictures (lighter_look.py).
  <type>_near.fbx   for phones, instead of the full model: same parts, same pivots, same pictures. Blocks are built again as plain blocks, everything else keeps the outline within the error written into the catalog
  <type>_far.fbx    about 400 triangles, colours in the points, one material for all props (mat_far, no picture at all)
  <type>_shade.fbx  under 320 triangles, only for shadow maps; lies a little inside the prop, so the prop does not darken itself
catalog.json gets "light": {near|far|shade: {tris, err, parts, materials}}; err in metres: how far a surface moved (of far after the check: how far it may be counted as moved, moved holds the real one). `build.py` drops the entry of a prop it builds again: run this afterwards, and after this always lighter_check.py: it looks at the results, sets from how far a far version is taken and deletes what a player would notice.
Needs meshoptimizer (pip) on PYTHONPATH."""
import sys, os, json, math, collections, time
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + '/../../..'); ART = ROOT + '/game/Assets/Art/Props'; CAT = ART + '/catalog.json'; sys.path.insert(0, HERE)
import numpy as np
np.seterr(all='ignore')
ROOM = .5  # metres: the floor hides what looks down only that far round a prop. The lower side of a high shelf or of a roof is seen from below
THROUGH = 60  # degrees: an edge sharper than this keeps two normals
def hemi(n):
    i = np.arange(n); u = (i + .5) / n; a = i * 2.399963; r = np.sqrt(u); return np.stack([r * np.cos(a), r * np.sin(a), np.sqrt(1 - u)], 1)
def ball(n): i = np.arange(n) + .5; z = 1 - 2 * i / n; a = i * 2.399963; r = np.sqrt(1 - z * z); return np.stack([r * np.cos(a), r * np.sin(a), z], 1)
def unit(v): l = np.linalg.norm(v, axis=-1, keepdims=True); return v / np.maximum(l, 1e-20)
def fnormal(P): n = np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]); l = np.linalg.norm(n, axis=1); return n / np.maximum(l, 1e-20)[:, None], l / 2
def groups(a, b, n):
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
    return connected_components(coo_matrix((np.ones(len(a), np.int8), (a, b)), shape=(n, n)), False)[1]
class Tri:
    """triangles with everything on their corners: P position, N normal, U and W the two sets of coordinates, C colour; M material index"""
    K = ('P', 'N', 'U', 'W', 'C', 'M')
    def __init__(s, **k): [setattr(s, n, k[n]) for n in s.K]
    def __len__(s): return len(s.P)
    def __getitem__(s, i): return Tri(**{k: getattr(s, k)[i] for k in s.K})
    @staticmethod
    def join(l): return Tri(**{k: np.concatenate([getattr(t, k) for t in l]) for k in Tri.K})
def load(path):
    """parts by name: (Tri in the space of the prop, pivot), and the names of the materials"""
    import bpy
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=path, use_custom_normals=True, colors_type='LINEAR'); bpy.context.view_layer.update(); parts, mats = {}, []
    for o in bpy.context.scene.objects:
        if o.type != 'MESH': continue
        me = o.data; me.calc_loop_triangles(); n = len(me.loop_triangles); li = np.empty(n * 3, np.int32); me.loop_triangles.foreach_get('loops', li); vi = np.empty(n * 3, np.int32); me.loop_triangles.foreach_get('vertices', vi); mi = np.empty(n, np.int32); me.loop_triangles.foreach_get('material_index', mi)
        v = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', v); R = np.array(o.matrix_world); v = v.reshape(-1, 3).astype(float) @ R[:3, :3].T + R[:3, 3]; nr = np.empty(len(me.loops) * 3, np.float32); me.corner_normals.foreach_get('vector', nr); nr = unit(nr.reshape(-1, 3) @ np.linalg.inv(R[:3, :3]))
        def uv(k):
            if len(me.uv_layers) <= k: return np.zeros((n, 3, 2))
            a = np.empty(len(me.loops) * 2, np.float32); me.uv_layers[k].data.foreach_get('uv', a); return a.reshape(-1, 2)[li].reshape(n, 3, 2).astype(float)
        c = np.ones((n, 3, 3))
        if me.color_attributes: ca = me.color_attributes[0]; a = np.empty(len(ca.data) * 4, np.float32); ca.data.foreach_get('color', a); c = a.reshape(-1, 4)[li if ca.domain == 'CORNER' else vi, :3].reshape(n, 3, 3).astype(float)
        names = [m.name.split('.')[0] for m in me.materials] or ['mat_pal_plastic']; [mats.append(m) for m in names if m not in mats]
        t = Tri(P=v[vi].reshape(n, 3, 3), N=nr[li].reshape(n, 3, 3), U=uv(0), W=uv(1), C=c, M=np.array([mats.index(m) for m in names])[np.clip(mi, 0, len(names) - 1)]); t = t[fnormal(t.P)[1] > 1e-11]; parts[o.name.split('.')[0]] = (t, R[:3, 3].copy())
    return parts, mats
# ------------------------------------------------------------------ seeing
class Rays:
    def __init__(s, P, ground=False):
        from mathutils.bvhtree import BVHTree
        V = [tuple(v) for v in P.reshape(-1, 3)]; F = [(i, i + 1, i + 2) for i in range(0, len(V), 3)]; s.n = len(F)
        if ground: z = P[..., 2].min() - .002; b = len(V); (x0, y0), (x1, y1) = P[..., :2].min((0, 1)) - ROOM, P[..., :2].max((0, 1)) + ROOM; V += [(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)]; F += [(b, b + 1, b + 2), (b, b + 2, b + 3)]
        s.t = BVHTree.FromPolygons(V, F)
    def cast(s, o, d, far=1e9): h = s.t.ray_cast(o, d, far); return h[2], h[3]
    def free(s, p, n, k=20, lift=8e-4):
        """share of the directions in front of a surface from which it can be seen"""
        from mathutils import Vector
        q = Vector((0, 0, 1)).rotation_difference(Vector(n)).to_matrix(); D = hemi(k) @ np.array(q).T; o = p + n * lift; return sum(s.t.ray_cast(o, d)[0] is None for d in D) / k
    def near(s, p): c, n, i, d = s.t.find_nearest(p); return i, np.array(c), d
def tri_seen(rays, P, n, k=20):
    """can any place of this triangle be seen from anywhere? Large ones are asked in many places"""
    from mathutils import Vector
    a = np.linalg.norm(np.cross(P[1] - P[0], P[2] - P[0])) / 2; W = B4 if a < 4e-4 else B10 if a < 4e-3 else B36; D = (hemi(k) @ np.array(Vector((0, 0, 1)).rotation_difference(Vector(n)).to_matrix()).T).tolist(); return any(rays.t.ray_cast(o, d)[0] is None for o in (W @ P + n * 8e-4).tolist() for d in D)
def bary(m): b = np.array([(i, j, m - i - j) for i in range(m + 1) for j in range(m + 1 - i)]) / m; return np.r_[[[1 / 3] * 3], b * .94 + .02]
B4, B10, B36 = bary(1), bary(3), bary(7)
def seen(rays, T): n = fnormal(T.P)[0]; return np.array([tri_seen(rays, p, m) for p, m in zip(T.P, n)])
# ------------------------------------------------------------------ what a piece looks like
def weld(P, tol=2e-5):
    k = np.round(P.reshape(-1, 3) / tol).astype(np.int64); _, first, ix = np.unique(k, axis=0, return_index=True, return_inverse=True); return P.reshape(-1, 3)[first], ix.reshape(-1, 3)
def pieces(T):
    if not len(T): return []
    V, F = weld(T.P); e = np.sort(np.stack([F, np.roll(F, -1, 1)], 2).reshape(-1, 2), 1); _, k = np.unique(e, axis=0, return_inverse=True); k = k.ravel() + len(T); g = groups(np.repeat(np.arange(len(T)), 3), k, k.max() + 1)[:len(T)]   # by their edges: blocks that only touch at a corner stay two
    o = np.argsort(g, kind='stable'); return np.split(o, np.flatnonzero(np.diff(g[o])) + 1)
def charts(T):
    """pieces of one unwrap: triangles that share an edge, its coordinates and the material"""
    k = np.concatenate([np.round(T.P / 2e-5), np.round(T.U / 2e-5), np.repeat(T.M[:, None, None], 3, 1)], 2).reshape(-1, 6).astype(np.int64); _, ix = np.unique(k, axis=0, return_inverse=True); F = ix.reshape(-1, 3); return groups(np.r_[F[:, 0], F[:, 0]], np.r_[F[:, 1], F[:, 2]], ix.max() + 1)[F[:, 0]]
def frame_of(T):
    """the block round a piece: axes, middle, half sizes. The axes follow its largest flat sides"""
    n, a = fnormal(T.P); q = n * np.sign(n[np.arange(len(n)), np.abs(n).argmax(1)])[:, None]; best = None; k = np.round(q * 24).astype(int); _, ix = np.unique(k, axis=0, return_inverse=True); ix = ix.ravel(); s = np.bincount(ix, a); i = s.argmax(); x = unit((q[ix == i] * a[ix == i, None]).sum(0)); r = np.abs(q @ x) < .05
    if r.any(): j = np.bincount(ix[r], a[r], len(s)).argmax(); y = (q[(ix == j) & r] * a[(ix == j) & r, None]).sum(0); y = unit(y - x * (y @ x))
    else: y = unit(np.cross(x, (0, 0, 1) if abs(x[2]) < .9 else (1, 0, 0)))
    A = np.stack([x, y, np.cross(x, y)]); c = T.P.reshape(-1, 3) @ A.T; lo, hi = c.min(0), c.max(0); w = np.eye(3); cw = T.P.reshape(-1, 3); l2, h2 = cw.min(0), cw.max(0)
    if np.abs(A).max(1).min() > .999999 or not r.any() and np.prod(h2 - l2 + 1e-3) <= np.prod(hi - lo + 1e-3) * 1.02: return w, (l2 + h2) / 2, (h2 - l2) / 2
    return A, (lo + hi) / 2 @ A, (hi - lo) / 2
SIDES = [(i, s) for i in range(3) for s in (-1, 1)]; SIGNS = np.array([(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)])
def block(A, c, h):
    """six sides of a block: normal, four corners counter-clockwise from outside"""
    out = []
    for i, s in SIDES:
        a, b = (i + 1) % 3, (i + 2) % 3; e = np.array([(-1, -1), (1, -1), (1, 1), (-1, 1)]); e = e if s > 0 else e[::-1]; q = np.zeros((4, 3)); q[:, i] = s * h[i]; q[:, a] = e[:, 0] * h[a]; q[:, b] = e[:, 1] * h[b]; out.append((A[i] * s, c + q @ A))
    return out
def is_block(T, A, c, h, tol):
    p = np.abs((T.P.reshape(-1, 3) - c) @ A.T); d = (h - p).min(1)
    if d.max() > tol: return False
    n, w = fnormal(T.P); m = np.einsum('ij,kj->ik', T.P.mean(1) - c, A); f = n @ A.T; out = ((np.abs(h - m * np.sign(f)) < tol * 1.5) & (np.abs(f) > .55)).any(1)   # every surface lies on a side and looks outwards
    if w[~out].sum() > .08 * w.sum(): return False
    a = w.sum(); full = 8 * (h[0] * h[1] + h[1] * h[2] + h[2] * h[0])
    if not .86 * full - 1e-7 < a < 1.12 * full: return False
    k = c + (SIGNS * h) @ A; q = T.P.reshape(-1, 3); return max(np.linalg.norm(q - x, axis=1).min() for x in k) < tol * 2.2
def fit(src, X, Y):
    """Y as a flat function of the place, at the corners src"""
    B = np.c_[X, np.ones(len(X))]; w = np.linalg.lstsq(B, Y, rcond=1e-6)[0]; return np.c_[src, np.ones(len(src))] @ w
BARY = np.array([(i, j, 6 - i - j) for i in range(7) for j in range(7 - i)]) / 6.; BARY = BARY * .88 + .04
class Skin:
    """gives new triangles the paint of the old ones"""
    def __init__(s, T): s.T = T; s.r = Rays(T.P); s.ch = charts(T); s.n = fnormal(T.P)[0]
    def at(s, i, p):
        t = s.T.P[i]; a, b = t[1] - t[0], t[2] - t[0]; q = p - t[0]; aa, ab, bb, qa, qb = a @ a, a @ b, b @ b, q @ a, q @ b; d = aa * bb - ab * ab
        if abs(d) < 1e-24: return np.array([1 / 3] * 3)
        v, w = (bb * qa - ab * qb) / d, (aa * qb - ab * qa) / d; return np.array([1 - v - w, v, w])
    def nearest(s, p, n):
        """the closest old triangle that looks the same way"""
        i, c, d = s.r.near(p)
        if s.n[i] @ n > .5: return i
        h = s.r.t.find_nearest_range(p, d + .02); g = [(x[3] - (.04 if s.n[x[2]] @ n > .5 else 0), x[2]) for x in h]; return min(g)[1] if g else i
    def smooth(s, p, n, wide):
        """the old triangle whose shading a corner takes: not that of a rounded edge which is gone, or the side of a tin gets streaks"""
        i = s.nearest(p, n)
        if s.n[i] @ n > .97: return i
        g = [(x[3] + wide * 11 * (1 - s.n[x[2]] @ n), x[2]) for x in s.r.t.find_nearest_range(p, wide)]; return min(g)[1] if g else i
    def dress(s, P, flat=False):
        T = s.T; n, _ = fnormal(P); m = len(P); N = np.repeat(n[:, None], 3, 1); U, W, C, M = np.zeros((m, 3, 2)), np.zeros((m, 3, 2)), np.ones((m, 3, 3)), np.zeros(m, int)
        for k in range(m):
            q = BARY @ P[k]; hit = [s.nearest(x, n[k]) for x in q[::3]]; ch = collections.Counter(s.ch[hit]).most_common(1)[0][0]; j = [i for i in hit if s.ch[i] == ch]; M[k] = T.M[j[0]]
            i = collections.Counter(j).most_common(1)[0][0]; src = np.flatnonzero(s.ch == ch) if flat else sorted(set(j)); X, Y = T.P[src].reshape(-1, 3), T.U[src].reshape(-1, 2)
            U[k] = fit(P[k], X, Y) if len(src) > 1 else np.stack([s.at(i, p) @ T.U[i] for p in P[k]]); lo, hi = Y.min(0), Y.max(0); e = np.maximum((hi - lo) * .1, 2e-4)
            if not flat or len(src) == 1: # each corner by itself where the old skin is curved: from the closest old triangle of the same piece of the unwrap
                own = np.flatnonzero(s.ch == ch) if len(T) < 4000 else src
                for c in range(3):
                    t = T.P[own]; d = np.linalg.norm(t.reshape(-1, 3) - P[k, c], axis=1).argmin(); f, g = own[d // 3], d % 3
                    if np.linalg.norm(T.P[f, g] - P[k, c]) < 4e-4: U[k, c] = T.U[f, g]
                    else: U[k, c] = np.clip(U[k, c], lo - e, hi + e)
            else: U[k] = np.clip(U[k], lo - e, hi + e)
            ax = np.delete(np.arange(3), np.abs(n[k]).argmax()); W[k] = P[k][:, ax]; col = np.stack([np.clip(s.at(i, x), 0, 1) @ T.C[i] for i, x in zip(hit, q[::3])]); C[k] = np.clip(np.linalg.lstsq(np.r_[BARY[::3], np.eye(3) * .25], np.r_[col, np.repeat(col.mean(0)[None], 3, 0) * .25], rcond=None)[0], .02, 1)
            if not flat:
                wide = min(.03, max(.007, .15 * np.linalg.norm(P[k] - P[k][[1, 2, 0]], axis=1).max()))
                for c in range(3):
                    f = s.smooth(P[k, c] * .97 + P[k].mean(0) * .03, n[k], wide); w = np.clip(s.at(f, P[k, c]), 0, 1); v = unit((w / w.sum()) @ T.N[f]); N[k, c] = v if v @ n[k] > .5 else n[k]
        return Tri(P=P, N=N, U=U, W=W, C=C, M=M)
def even(T):
    """corners that meet with the same normal share one colour"""
    k = np.concatenate([np.round(T.P / 1e-4), np.round(T.N * 6), np.repeat(T.M[:, None, None], 3, 1)], 2).reshape(-1, 7).astype(np.int64); _, ix = np.unique(k, axis=0, return_inverse=True); ix = ix.ravel(); n = np.bincount(ix); T.C = np.stack([np.bincount(ix, T.C.reshape(-1, 3)[:, i]) / n for i in range(3)], 1)[ix].reshape(-1, 3, 3); return T
def paints(T, mats_flat):
    """a number for each colour: where two meet, the line between them has to stay"""
    c = T.U.mean(1); cell = np.floor(np.clip(c, 0, .9999) * 16).astype(int); return T.M * 1000 + np.where(np.isin(T.M, mats_flat), cell[:, 0] + 16 * cell[:, 1] + 1, 0)
def squeeze(P, target, err, prune=True, sloppy=False, own=None):
    """fewer triangles over the same points; returns them and how far the surface moved"""
    import meshoptimizer as mo
    V, F = weld(P)
    if own is not None and len(np.unique(own)) > 1: u, k = np.unique(F * 100000 + np.unique(own, return_inverse=True)[1].ravel()[:, None], return_inverse=True); V = V[u // 100000]; F = k.reshape(-1, 3)
    ix = F.astype(np.uint32).ravel(); v = V.astype(np.float32).copy(order='C'); out = np.zeros(len(ix), np.uint32); e = np.zeros(1, np.float32); target = max(3, int(target) * 3)
    if sloppy: n = mo.simplify_sloppy(out, ix, v, target_index_count=target, target_error=err / mo.simplify_scale(v), result_error=e); return V[out[:n].reshape(-1, 3)], float(e[0]) * mo.simplify_scale(v)
    n = mo.simplify(out, ix, v, target_index_count=target, target_error=err, options=mo.SIMPLIFY_ERROR_ABSOLUTE | (mo.SIMPLIFY_PRUNE if prune else 0), result_error=e); return V[out[:n].reshape(-1, 3)], float(e[0])
# ------------------------------------------------------------------ colours
MATJ = json.load(open(ART + '/materials.json'))['materials']
def linear(c): c = np.asarray(c, float); return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)
def hexl(h): return linear([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)])
_pic = {}
def picture(f):
    if f not in _pic:
        from PIL import Image
        Image.MAX_IMAGE_PIXELS = None; im = Image.open(ART + '/Textures/' + f).convert('RGB'); k = 1024 if min(im.size) >= 1024 else min(im.size); im = im.resize((k, max(1, im.size[1] * k // im.size[0])), Image.BOX) if im.size[0] > k else im; _pic[f] = (np.asarray(im, np.uint8), linear(np.asarray(im.resize((1, 1), Image.BOX), float)[0, 0] / 255))
    return _pic[f]
def paint_of(name, uv):
    """what the material shows at these places, without light"""
    m = MATJ[name]; c = hexl(m['baseColor']) * (1 - .45 * m['metallic']); uv = np.asarray(uv)
    if not m['baseMap']: return np.repeat(c[None], len(uv), 0)
    im, mean = picture(m['baseMap'])
    if m['tiling'] != 1 or 'palette' not in m['baseMap'] and uv.max(initial=0) > 1.5: return np.repeat((c * mean)[None], len(uv), 0)
    h, w = im.shape[:2]; return c * linear(im[np.clip(((1 - uv[:, 1] % 1) * h).astype(int), 0, h - 1), np.clip((uv[:, 0] % 1 * w).astype(int), 0, w - 1)] / 255.)
def solid(name): return MATJ[name]['alpha'] >= 1
def glows(name): return bool(MATJ[name]['emission'])
class Look:
    """the whole prop as it is seen from outside: colour with occlusion"""
    def __init__(s, T, mats):
        s.T = T; s.r = Rays(T.P); s.n = fnormal(T.P)[0]; q = np.array([[.6, .2, .2], [.2, .6, .2], [.2, .2, .6]]); s.c = np.zeros((len(T), 3, 3)); uv = np.einsum('ij,njk->nik', q, T.U); ao = np.einsum('ij,njk->nik', q, T.C); s.box = T.P.reshape(-1, 3)
        for k, m in enumerate(mats):
            i = T.M == k
            if i.any(): s.c[i] = paint_of(m, uv[i].reshape(-1, 2)).reshape(-1, 3, 3)
        s.c = s.c * ao
    def at(s, i, p): t = s.T.P[i]; return s.c[i, np.linalg.norm(t - p, axis=1).argmin()]
    def side(s, C, n, nu, nv, own=None, out=.12):
        """colours of nu x nv fields of a rectangle, looked at from outside; and how many looks met anything"""
        P0, e1, e2 = C[0], C[1] - C[0], C[3] - C[0]; g = np.zeros((nv, nu, 3)); hit = np.zeros((nv, nu)); k = 3 if nu * nv > 6 else 5
        for b in range(nv * k):
            for a in range(nu * k):
                p = P0 + e1 * (a + .5) / (nu * k) + e2 * (b + .5) / (nv * k); i, d = s.r.cast(p + n * out, -n, out + .35)
                while i is not None and own is not None and s.who[i] not in (-1, own):
                    x, e = s.r.cast(p + n * (out - d - 2e-4), -n, .35 + out - d); i, d = (None, 0) if x is None else (x, d + e + 2e-4)
                if i is not None: q = p + n * (out - d); g[b // k, a // k] += s.at(i, q); hit[b // k, a // k] += 1
        m = g.sum((0, 1)) / max(1, hit.sum()) if hit.sum() else np.array([.05] * 3); g = np.where(hit[..., None] > 0, g / np.maximum(hit, 1)[..., None], m); return g, hit.sum() / (nu * nv * k * k)
# ------------------------------------------------------------------ the three versions
def rect(C): return C[[0, 1, 2]], C[[0, 2, 3]]
G5 = np.array([((1 - x) * (1 - y), x * (1 - y), x * y, (1 - x) * y) for x in (.5, .03, .97, .25, .75) for y in (.5, .03, .97, .25, .75)])
def side_seen(rays, C, n, k=24):
    """can any of 25 places of this side be seen from anywhere?"""
    from mathutils import Vector
    D = (hemi(k) @ np.array(Vector((0, 0, 1)).rotation_difference(Vector(n)).to_matrix()).T).tolist(); return any(rays.t.ray_cast(o, d)[0] is None for o in (G5 @ C + n * 1.2e-3).tolist() for d in D)
def near_part(T, budget, ground, tol, fine=.002, clear=(), flat=(), names=(), eyes=False):
    """blocks stay blocks, the rest loses points where it changes least"""
    hides = lambda t: t.P[~np.isin(t.M, clear)] if len(clear) and not np.isin(t.M, clear).all() else t.P; vis = seen(Rays(hides(T), ground), T); ps = [i for i in pieces(T) if vis[i].max() > 0]; full = Rays(hides(T[np.concatenate(ps)]), ground); out = []; rest = []; used = 0; soft = []
    for i in ps:
        q = T[i]; A, c, h = frame_of(q); one = len(np.unique(q.M)) == 1
        if len(i) > 8 and one and is_block(q, A, c, h, tol):
            tris = []
            for n, C in block(A, c, h):
                if side_seen(full, C, n): tris += rect(C)
            if tris: out.append(Skin(q).dress(np.array(tris), True)); used += len(tris)
        elif eyes and one and len(i) > 8 and h.max() < .16 and names[q.M[0]].startswith(('mat_pal_', 'mat_porcelain')):   # the eyes of a toy, its teeth and stitches: what makes it look at him never goes
            P = squeeze(q.P, 12 if h.max() < .015 else 24 if h.max() < .03 else 64 if h.max() < .08 else 140, 1.)[0]; n, a = fnormal(P); P, n = P[a > 1e-9], n[a > 1e-9]; P = P[np.array([tri_seen(full, p, m) for p, m in zip(P + n[:, None] * .001, n)], bool)] if len(P) else P
            if len(P): out.append(Skin(q).dress(P)); used += len(P)
        elif one and len(i) > 100 and h.max() < .04 and abs(np.einsum('ij,ij->i', q.P[:, 0], np.cross(q.P[:, 1], q.P[:, 2])).sum() / 6) < .47 * 8 * np.prod(h):   # small rings: for themselves, or nothing but splinters stays of them
            P = squeeze(q.P, 36, 1.)[0]; P = P[fnormal(P)[1] > 1e-9]; out.append(Skin(q).dress(P)); used += len(P)
        elif len(i) <= 4 or not one and len(i) <= 12:
            if h.min() < 1e-4 and one and 'print' in names[q.M[0]]: q.P = q.P + q.N * fine * .7   # a label stays above what it is stuck to, although that may move a little
            out.append(q); used += len(i)
        else: rest.append(i)
    if rest:
        i = np.concatenate(rest); q = T[i]; own = paints(q, flat); aim = want = max(budget - used, 30 + 8 * len(rest) if budget > 300 else 12)
        for _ in range(4):
            P, e = squeeze(q.P, 4, fine, own=own); P, e = (P, e) if len(P) <= aim else squeeze(q.P, aim, 1., own=own); n, a = fnormal(P); P, n = P[a > 1e-9], n[a > 1e-9]; r = Rays(np.concatenate(([P] if not len(clear) or not np.isin(q.M, clear).any() else [P[~np.isin(Skin(q).dress(P).M, clear)]]) + [hides(t) for t in out if not np.isin(t.M, clear).all()]), ground); s = np.array([tri_seen(r, p, m) for p, m in zip(P, n)]); m = int(s.sum())
            if m >= want * .9 or aim >= len(q) or m == 0 or e <= fine: break
            aim = min(len(q), int(aim * want / m))
        if len(P) > len(q) * .9: out.append(q[vis[i] > 0])
        else: out.append(Skin(q).dress(P[s]))
    return even(Tri.join(out)) if out else T
def coarse(q, err, vol, glow=False, h=None):
    """a piece with as few triangles as the error allows: over its own points while that keeps its surface, otherwise its closed hull"""
    a0 = fnormal(q.P)[1].sum(); h = frame_of(q)[2]
    if len(q) <= 8: return q.P
    P = squeeze(q.P, 4, err, False)[0]; n, a = fnormal(P); P = P[a > 1e-7]; good = len(P) >= 4 and .62 * a0 < a.sum() < 1.15 * a0
    if glow: return P if len(P) >= 2 else q.P
    from scipy.spatial import ConvexHull
    V = np.unique(q.P.reshape(-1, 3).round(5), axis=0)
    try: H = ConvexHull(V)
    except Exception: return P if good else None
    if h.min() > .012 and max(0, vol - a0 * .002) > .45 * H.volume:
        F = V[H.simplices]; n = fnormal(F)[0]; back = np.einsum('ij,ij->i', n, H.equations[:, :3]) < 0; F[back] = F[back][:, ::-1]
        for e in (err, err * .6, err * .35):
            G = squeeze(F, 8, e, False)[0]; n, a = fnormal(G); G = G[a > 1e-7]
            if len(G) >= 8 and abs(np.einsum('ij,ij->i', G[:, 0], np.cross(G[:, 1], G[:, 2])).sum() / 6) > .55 * H.volume: return G if not good or len(G) <= len(P) else P
    return P if good else None
def items_of(parts, mats, ground, err, colour):
    """every piece as a block or, if it is large and no block, as a coarse mesh"""
    out = []
    for name, (T, piv) in parts.items():
        ok = np.array([solid(m) for m in mats])[T.M] if len(T) else np.zeros(0, bool); T = T[ok]
        if not len(T) or name.startswith(('screen_', 'glass')): continue
        r = Rays(T.P, ground)
        for i in pieces(T):
            q = T[i]; n, a = fnormal(q.P); v = max(r.free(q.P[k].mean(0), n[k], 10) for k in (np.arange(len(i)) if len(i) < 12 else np.argsort(-a)[:12].tolist() + list(range(0, len(i), max(1, len(i) // 12)))))
            if v == 0: continue
            A, c, h = frame_of(q); glow = colour and glows(mats[q.M[0]]); lo, hi = q.P.reshape(-1, 3).min(0), q.P.reshape(-1, 3).max(0); area = a.sum() / 2; vol = min(8 * np.prod(h), abs(np.einsum('ij,ij->i', q.P[:, 0], np.cross(q.P[:, 1], q.P[:, 2])).sum() / 6) + area * .004)
            it = dict(part=name, lo=lo, hi=hi, A=A, c=c, h=h, vol=vol, area=area, glow=glow, src=q, srcs=[q], mesh=None)
            if not is_block(q, A, c, h, .02) and (h.max() * 2 > .12 or glow): 
                it['mesh'] = coarse(q, err, vol, glow)
                if it['mesh'] is None and filled(h * 2, vol, area) > area * .8:   # a frame, a rope: as a block it would cover what lies inside it
                    for e in (err * .5, err * .25, err * .12):
                        P = squeeze(q.P, 4, e, False)[0]; w = fnormal(P)[1]; P = P[w > 1e-7]
                        if len(P) <= 90 and area * 1.1 < w.sum() < area * 2.4: it['mesh'] = P; break
                    else: continue
            out.append(it)
    return out
def filled(size, vol, area):
    """how much a block says is there that is not: as an area"""
    a, b, c = np.moveaxis(size, -1, 0); return np.maximum(np.maximum(a * b * c - vol, 0) ** (2 / 3), .8 * np.maximum(a * b + b * c + c * a - area, 0))
def cost(I): return sum(len(i['mesh']) if i['mesh'] is not None else 10 for i in I)
def merge(I, budget, hard=1., thin=.02):
    """joins what lies closest together, or leaves out the smallest, until the budget is kept"""
    I = list(I)
    while cost(I) > budget and len(I) > 1:
        n = len(I); lo, hi = np.array([i['lo'] for i in I]), np.array([i['hi'] for i in I]); vol = np.array([i['vol'] for i in I]); area = np.array([i['area'] for i in I]); part = np.array([hash(i['part']) for i in I]); glow = np.array([i['glow'] for i in I]); gain = np.array([len(i['mesh']) if i['mesh'] is not None else 10 for i in I]); best = (1e18, None, None)
        k = np.argsort(area)[:160]; L = np.minimum(lo[k][:, None], lo[None]); H = np.maximum(hi[k][:, None], hi[None]); e = filled(np.maximum(H - L, .004), vol[k][:, None] + vol[None], area[k][:, None] + area[None]) * hard + 1e-5
        e[(part[k][:, None] != part[None]) | glow[k][:, None] | glow[None] | (k[:, None] == np.arange(n)[None])] = 1e17; e = e / np.minimum(gain[k][:, None] + gain[None] - 10, 60).clip(1); a, b = np.unravel_index(e.argmin(), e.shape); best = (e[a, b], k[a], b)
        d = area * .8 * np.minimum(1, np.array([np.sort(i['h'])[1] * 2 for i in I]) / thin) / gain.clip(1, 60); d[[sum(part == p) == 1 for p in part]] *= 6; j = d.argmin(); box = [(2. * float(filled(I[q]['h'] * 2, vol[q], area[q])) * hard / max(1, gain[q] - 10), q) for q in range(n) if I[q]['mesh'] is not None and gain[q] > 12 and not I[q]['glow']]; q = min(box) if box else (1e18, 0)
        if d[j] < min(best[0], q[0]): I.pop(j); continue
        if q[0] < best[0]: I[q[1]]['mesh'] = None; continue
        x, y = I[best[1]], I[best[2]]; lo_, hi_ = np.minimum(x['lo'], y['lo']), np.maximum(x['hi'], y['hi']); big = x if x['area'] > y['area'] else y
        I = [i for i in I if i is not x and i is not y] + [dict(part=x['part'], lo=lo_, hi=hi_, A=np.eye(3), c=(lo_ + hi_) / 2, h=np.maximum((hi_ - lo_) / 2, .002), vol=x['vol'] + y['vol'], area=x['area'] + y['area'], glow=False, src=None, srcs=x['srcs'] + y['srcs'], mesh=None)]
    return I
def again(i, err):
    m = coarse(i['src'], err, i['vol'], i['glow']); return i['mesh'] if m is None and filled(i['h'] * 2, i['vol'], i['area']) > i['area'] * .8 else m
def far_of(parts, mats, ground, budget):
    err = .022; full = Tri.join([t for n, (t, _) in parts.items()]); look = Look(full[np.array([solid(m) for m in mats])[full.M]], mats); I = items_of(parts, mats, ground, err, True)
    if not I: return None
    while sum(len(i['mesh']) for i in I if i['mesh'] is not None) > budget * .62 and err < .09:
        err *= 1.35
        for i in I:
            if i['mesh'] is not None and len(i['mesh']) > 8: i['mesh'] = again(i, err)
    I = merge(I, budget * .8); look.who = np.full(len(look.T), -1); key = {tuple(p): k for k, p in enumerate(np.round(look.T.P.mean(1), 5).tolist())}
    for k, i in enumerate(I):
        for q in i['srcs']: look.who[[key.get(tuple(p), 0) for p in np.round(q.P.mean(1), 5).tolist()]] = k
        i['no'] = k
    boxes = [(i, n, C) for i in I if i['mesh'] is None for n, C in block(i['A'], i['c'], i['h'])]; r = Rays(np.concatenate([np.array(rect(C)) for _, _, C in boxes] + [i['mesh'] for i in I if i['mesh'] is not None]), ground); sides = [(i, n, C) for i, n, C in boxes if side_seen(r, C, n)]; left = budget - 2 * len(sides) - sum(len(i['mesh']) for i in I if i['mesh'] is not None); cut = {}
    # large sides get fields of colour, the most colourful first
    plan = []
    for k, (i, n, C) in enumerate(sides):
        w, h = np.linalg.norm(C[1] - C[0]), np.linalg.norm(C[3] - C[0])
        if w * h < .03: continue
        nu, nv = int(min(8, max(1, round(w / .13)))), int(min(8, max(1, round(h / .13))))
        while nu * nv > 40: nu, nv = max(1, nu * 3 // 4), max(1, nv * 3 // 4)
        g, _ = look.side(C, n, nu, nv, i['no']); v = np.abs(np.sqrt(g) - np.sqrt(g).mean((0, 1))).sum(2).mean() * w * h; plan.append((v / (nu * nv), k, nu, nv, g))
    for v, k, nu, nv, g in sorted(plan, key=lambda x: -x[0]):
        extra = 2 * (nu * nv - 1)
        if v > 2e-4 and extra <= left: cut[k] = (nu, nv, g); left -= extra
    out = collections.defaultdict(list); M = len(mats)
    for k, (i, n, C) in enumerate(sides):
        nu, nv, g = cut.get(k) or (1, 1, look.side(C, n, 1, 1, i['no'])[0])
        for b in range(nv):
            for a in range(nu):
                q = [C[0] + (C[1] - C[0]) * x / nu + (C[3] - C[0]) * y / nv for x, y in ((a, b), (a + 1, b), (a + 1, b + 1), (a, b + 1))]; P = np.array(rect(np.array(q))); out[i['part']].append(Tri(P=P, N=np.broadcast_to(n, (2, 3, 3)).copy(), U=np.zeros((2, 3, 2)), W=np.zeros((2, 3, 2)), C=np.broadcast_to(g[b, a], (2, 3, 3)).copy(), M=np.full(2, M)))
    for i in I:
        if i['mesh'] is None: continue
        P = i['mesh']; n, _ = fnormal(P); s = np.array([tri_seen(r, p, m) for p, m in zip(P, n)]); P, n = P[s], n[s]
        if not len(P): continue
        t = Skin(i['src']).dress(P)
        if not i['glow']:
            own = Look(i['src'], mats)
            for k in range(len(P)):
                q = BARY[::3] @ P[k]; h = [own.r.near(x) for x in q]; col = np.stack([own.at(j, x) for j, x, _ in h]); t.C[k] = np.clip(np.linalg.lstsq(np.r_[BARY[::3], np.eye(3) * .4], np.r_[col, np.repeat(col.mean(0)[None], 3, 0) * .4], rcond=None)[0], .002, 1)
            t.M[:] = M; t.U[:] = 0; t.W[:] = 0; t = even(t)
        out[i['part']].append(t)
    return {p: Tri.join(l) for p, l in out.items()}
def shade_of(parts, mats, ground, budget, inset=.008):
    """a closed, slightly smaller body that throws the same shadow"""
    err = .03; I = items_of(parts, mats, ground, err, False)
    if not I: return None
    while sum(len(i['mesh']) for i in I if i['mesh'] is not None) > budget * .7 and err < .12:
        err *= 1.35
        for i in I:
            if i['mesh'] is not None and len(i['mesh']) > 8: i['mesh'] = again(i, err)
    I = merge(I, budget, 1., .03); out = collections.defaultdict(list); allb = []
    for i in I:
        if i['mesh'] is None:
            h = i['h'] - np.minimum(inset, i['h'] * .3); allb += [(i['part'], n, C) for n, C in block(i['A'], i['c'], h)]
        else:
            V, F = weld(i['mesh']); n, a = fnormal(i['mesh']); vn = np.zeros_like(V); [np.add.at(vn, F[:, c], n * a[:, None]) for c in range(3)]; t = i['h'].min(); allb += [(i['part'], n[k], P) for k, P in enumerate((V - unit(vn) * min(inset, t * .3))[F])]
    tri = np.concatenate([np.array(rect(C)) if len(C) == 4 else C[None] for _, _, C in allb]); r = Rays(tri, ground)
    for p, n, C in allb:
        s = side_seen(r, C, n) if len(C) == 4 else tri_seen(r, C, n)
        if s: P = np.array(rect(C)) if len(C) == 4 else C[None]; k = len(P); out[p].append(Tri(P=P, N=np.broadcast_to(n, (k, 3, 3)).copy(), U=np.zeros((k, 3, 2)), W=np.zeros((k, 3, 2)), C=np.ones((k, 3, 3)), M=np.full(k, len(mats))))
    return {p: Tri.join(l) for p, l in out.items()}
def shade_fine(parts, mats, budget, inset=.008):
    """for what is no heap of blocks: its own surface with few triangles, a little further in"""
    ok = np.array([solid(m) for m in mats]); body = {k: p.P[ok[p.M]] for k, (p, _) in parts.items() if len(p) and ok[p.M].any() and not k.startswith(('screen_', 'glass'))}; total = sum(map(len, body.values())); out = {}
    for k, B in body.items():
        P = squeeze(B, max(8, budget * len(B) / total), 1.)[0]; P = P[fnormal(P)[1] > 1e-9]
        if not len(P): continue
        V, F = weld(P); n, a = fnormal(P); vn = np.zeros_like(V); [np.add.at(vn, F[:, c], n * a[:, None]) for c in range(3)]; t = np.full(len(V), inset)
        for i in pieces(Tri(P=P, N=np.repeat(n[:, None], 3, 1), U=np.zeros((len(P), 3, 2)), W=np.zeros((len(P), 3, 2)), C=np.ones((len(P), 3, 3)), M=np.zeros(len(P), int))): t[np.unique(F[i])] = min(inset, np.ptp(P[i].reshape(-1, 3), axis=0).min() * .15)
        P = (V - unit(vn) * t[:, None])[F]; n, a = fnormal(P); P, n = P[a > 1e-9], n[a > 1e-9]; m = len(P); out[k] = Tri(P=P, N=np.repeat(n[:, None], 3, 1), U=np.zeros((m, 3, 2)), W=np.zeros((m, 3, 2)), C=np.ones((m, 3, 3)), M=np.full(m, len(mats)))
    return out or None
# ------------------------------------------------------------------ how good is it
def moved(full, light, ground, n=500):
    """how far what one sees of the full prop lies from the light one: the distance 95 of 100 points keep, in metres"""
    a = fnormal(full.P)[1]; rg = np.random.default_rng(3); i = rg.choice(len(full), n, p=a / a.sum()); w = rg.dirichlet((1, 1, 1), n); p = np.einsum('ij,ijk->ik', w, full.P[i]); fn = fnormal(full.P)[0][i]; r, l = Rays(full.P, ground), Rays(light.P); d = [l.near(x)[2] for x, m in zip(p, fn) if r.free(x, m, 6) > 0]; return float(np.percentile(d, 95)) if d else 0.
def outline(full, light, dirs=7, n=52):
    """share of the outlines of both that is the same, from several sides"""
    a, b = Rays(full.P), Rays(light.P); V = full.P.reshape(-1, 3); c = (V.min(0) + V.max(0)) / 2; R = np.linalg.norm(V - c, axis=1).max(); both = one = 0
    for k in range(dirs):
        t = k * 2 * math.pi / dirs + .3; e = (.1, .35, .9)[k % 3]; d = -unit(np.array([math.cos(t), math.sin(t), e])); s = unit(np.cross(d, (0, 0, 1))); u = np.cross(s, d)
        for i in range(n):
            for j in range(n): o = c - d * R * 3 + s * R * (2 * (i + .5) / n - 1) + u * R * (2 * (j + .5) / n - 1); x, y = a.cast(o, d)[0] is not None, b.cast(o, d)[0] is not None; both += x and y; one += x or y
    return both / max(1, one)
def colours(full, light, mats, lmats, dirs=9, n=60):
    """share of what one sees from outside that has clearly another colour than before"""
    a, b = Look(full, mats), Look(light, lmats); V = full.P.reshape(-1, 3); c = (V.min(0) + V.max(0)) / 2; R = np.linalg.norm(V - c, axis=1).max(); bad = all_ = 0; where = []
    for k in range(dirs):
        t = k * 2 * math.pi / dirs + .2; e = (.08, .4, 1.1)[k % 3]; d = -unit(np.array([math.cos(t), math.sin(t), e])); s = unit(np.cross(d, (0, 0, 1))); u = np.cross(s, d)
        for i in range(n):
            for j in range(n):
                o = c - d * R * 3 + s * R * (2 * (i + .5) / n - 1) + u * R * (2 * (j + .5) / n - 1); x, dx = a.r.cast(o, d); y, dy = b.r.cast(o, d)
                if x is None or y is None: continue
                all_ += 1
                if np.abs(np.sqrt(a.at(x, o + d * dx)) - np.sqrt(b.at(y, o + d * dy))).max() > .3: bad += 1; where.append((mats[full.M[x]], lmats[light.M[y]]))
    return bad / max(1, all_), collections.Counter(where).most_common(3)
# ------------------------------------------------------------------ one material for all colours of a cloth
def folded_name(m):
    """materials that differ in nothing but their plain colour become one; the colour goes into the points. The look is the same, twenty cloths are drawn at once"""
    d = MATJ[m]
    if not d['baseMap'] and not d['normalMap'] or d['emission'] or d['alpha'] < 1 or d['baseColor'].upper() == 'FFFFFF' or 'palette' in (d['baseMap'] or ''): return None
    k = {a: b for a, b in d.items() if a not in ('baseColor', 'smoothness')}; k['smoothness'] = round(d['smoothness'] * 5) / 5; import hashlib
    return 'mat_light_' + ((d['baseMap'] or d['normalMap'])[2:].split('.')[0].rsplit('_', 1)[0]).lower() + '_' + hashlib.md5(json.dumps(k, sort_keys=True).encode()).hexdigest()[:3], dict(k, baseColor='FFFFFF')
def fold(T, mats, extra):
    out = []
    for k, m in enumerate(mats):
        i = np.flatnonzero(T.M == k)
        if not len(i): continue
        f = folded_name(m)
        if f: T.C[i] = T.C[i] * hexl(MATJ[m]['baseColor']); extra[f[0]] = f[1]; m = f[0]
        if m not in out: out.append(m)
        T.M[i] = -1 - out.index(m)
    T.M = -1 - T.M; return T, out
SHEEN = 1.07  # the gloss of wood and lacquer that the one matt material does not have
def far_fine(parts, mats, ground, budget):
    """for what blocks do not do justice, a shelf full of toys, slats, wheels: its own surface with its colours in the points, and then those points go whose colour and place the others can carry"""
    import meshoptimizer as mo, ctypes as ct; from meshoptimizer._loader import lib as l; u, r_, z = ct.POINTER(ct.c_uint), ct.POINTER(ct.c_float), ct.c_size_t; l.meshopt_simplifyWithAttributes.argtypes = [u, u, z, r_, z, z, r_, z, r_, z, ct.POINTER(ct.c_ubyte), z, ct.c_float, ct.c_uint, r_]; l.meshopt_simplifyWithAttributes.restype = z
    full = Tri.join([t for t, _ in parts.values()]); hard = np.array([solid(m) for m in mats]); shine = np.array([glows(m) for m in mats]); rays = Rays(full.P[hard[full.M]], ground); look = Look(full[hard[full.M]], mats); out = {}; todo = {}
    for name, (T, _) in parts.items():
        if name.startswith(('screen_', 'glass')) or not hard[T.M].any(): continue
        T = T[hard[T.M]]; two = np.array([bool(MATJ[m].get('doubleSided')) for m in mats])[T.M]
        if two.any(): b = T[two]; T = Tri.join([T, Tri(P=b.P[:, ::-1], N=-b.N[:, ::-1], U=b.U[:, ::-1], W=b.W[:, ::-1], C=b.C[:, ::-1], M=b.M)])      # the one material of everything far away has one side
        todo[name] = T[np.array([tri_seen(rays, q, n, 12) for q, n in zip(T.P, fnormal(T.P)[0])], bool)]
    M = len(mats); weight = {k: fnormal(t.P)[1].sum() ** .6 for k, t in todo.items() if len(t)}; whole = sum(weight.values())
    for name in weight:
        T = todo[name]; got = []
        for glow in (0, 1):
            q = T[shine[T.M] == bool(glow)]
            if not len(q): continue
            P = q.P; own = q.M
            while not glow and len(P) < 60000:      # large sides get points enough to carry a pattern
                e = np.linalg.norm(P - np.roll(P, -1, 1), axis=2); k = e.argmax(1); long = e.max(1) > .08
                if not long.any(): break
                i = np.arange(len(P)); a, b, c = P[i, k], P[i, (k + 1) % 3], P[i, (k + 2) % 3]; h = (a + b) / 2; P = np.concatenate([P[~long], np.stack([a, h, c], 1)[long], np.stack([h, b, c], 1)[long]])
            n = fnormal(P)[0]; c = np.zeros((len(P) * 3, 3)) if glow else np.stack([look.at(*((lambda x: (x[0], x[1]))(look.r.near(x)))) for x in (P * .94 + P.mean(1, keepdims=True) * .06).reshape(-1, 3)]); k = np.c_[(P.reshape(-1, 3) * 5000).round(), (np.repeat(n, 3, 0) * 1.5).round()].astype(np.int64); _, one, F = np.unique(k, axis=0, return_index=True, return_inverse=True); F = F.ravel(); m = np.bincount(F).astype(float); C = np.stack([np.bincount(F, np.sqrt(np.clip(c[:, i], 0, 1))) / m for i in range(3)], 1); N = unit(np.stack([np.bincount(F, np.repeat(n, 3, 0)[:, i]) for i in range(3)], 1)); V = P.reshape(-1, 3)[one]
            most = max(8, int(budget * weight[name] / whole * (.12 if glow else .88 if shine[T.M].any() else 1))); ix = np.zeros(len(F), np.uint32); w = mo.simplify_with_attributes(ix, F.astype(np.uint32), V.astype(np.float32).copy(order='C'), np.c_[N, C].astype(np.float32).copy(order='C'), np.array([.02] * 3 + [.2] * 3, np.float32), target_index_count=most * 3, target_error=.2, options=mo.SIMPLIFY_ERROR_ABSOLUTE | mo.SIMPLIFY_PRUNE)
            if w > most * 3.6:      # islands that hold each other: by their places alone
                v2, f2 = weld(P); ix = np.zeros(f2.size, np.uint32); w = mo.simplify(ix, f2.astype(np.uint32).ravel(), v2.astype(np.float32).copy(order='C'), target_index_count=most * 3, target_error=.2, options=mo.SIMPLIFY_ERROR_ABSOLUTE | mo.SIMPLIFY_PRUNE); V = v2
            P = V[ix[:w].reshape(-1, 3)]; P = P[fnormal(P)[1] > 1e-7]
            if not len(P): continue
            if glow: got.append(Skin(q).dress(P)); continue
            t = Tri(P=P, N=np.repeat(fnormal(P)[0][:, None], 3, 1), U=np.zeros((len(P), 3, 2)), W=np.zeros((len(P), 3, 2)), C=np.ones((len(P), 3, 3)), M=np.full(len(P), M))
            for k in range(len(P)):
                x = BARY[::3] @ P[k]; h = [look.r.near(y) for y in x]; col = np.stack([look.at(j, y) for j, y, _ in h]); t.C[k] = np.clip(np.linalg.lstsq(np.r_[BARY[::3], np.eye(3) * 1.2], np.r_[col, np.repeat(col.mean(0)[None], 3, 0) * 1.2], rcond=None)[0], .002, 1)
            t.C = np.minimum(t.C * SHEEN, 1); got.append(even(t))
        if got: out[name] = Tri.join(got)
    return out
MAT_FAR = dict(baseColor='FFFFFF', metallic=0.0, smoothness=.35, baseMap=None, normalMap=None, normalScale=1.0, metallicSmoothnessMap=None, tiling=1.0, emission=None, alpha=1.0, surface='opaque', doubleSided=False, detail=0)
def write(path, parts, mats, pivots, plain=False):
    import bpy
    bpy.ops.wm.read_factory_settings(use_empty=True); obs = []; used = set()
    for name, T in parts.items():
        V, F = weld(T.P, 1e-5); good = (F[:, 0] != F[:, 1]) & (F[:, 1] != F[:, 2]) & (F[:, 2] != F[:, 0]); _, one = np.unique(np.sort(F, 1), axis=0, return_index=True); keep = np.zeros(len(F), bool); keep[one] = True; twin = np.flatnonzero(~keep & good); piv = pivots[name]; b = len(V)
        if len(twin): V = np.r_[V, T.P[twin].reshape(-1, 3)]; F = F.copy(); F[twin] = b + np.arange(len(twin) * 3).reshape(-1, 3)   # two skins on the same points
        T, F = T[good], F[good]; me = bpy.data.meshes.new(name); me.from_pydata((V - piv).tolist(), [], F.tolist()); ms = sorted(set(T.M.tolist()))
        for m in ms: me.materials.append(bpy.data.materials.get(mats[m]) or bpy.data.materials.new(mats[m])); used.add(mats[m])
        me.polygons.foreach_set('material_index', [ms.index(m) for m in T.M]); me.polygons.foreach_set('use_smooth', [True] * len(F))
        if not plain:
            for k, u in (('UV0', T.U), ('UV1', T.W)): me.uv_layers.new(name=k).data.foreach_set('uv', u.reshape(-1).astype(np.float32))
            c = me.color_attributes.new('AO', 'FLOAT_COLOR', 'CORNER'); c.data.foreach_set('color', np.concatenate([T.C, np.ones((len(T), 3, 1))], 2).reshape(-1).astype(np.float32)); me.uv_layers.active_index = 0
        assert len(me.polygons) == len(T); me.normals_split_custom_set(T.N.reshape(-1, 3).tolist()); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); o.location = piv; obs.append(o)
    [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]; os.path.exists(path) and os.remove(path)   # other copies of the project may hold the same file
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', use_space_transform=True, bake_space_transform=True, axis_forward='-Z', axis_up='Y', object_types={'MESH'}, mesh_smooth_type='OFF', use_mesh_modifiers=False, colors_type='LINEAR', bake_anim=False, add_leaf_bones=False, path_mode='STRIP', use_metadata=False)
    return sorted(used)
# ------------------------------------------------------------------ which prop needs what
FAR, SHADE, MOST, LEAST, LEAST_FACE = 400, 190, 3000, 800, 1800; STAND = 320   # the most a stand-in for the shadow may have
# What has a face or stands like somebody: its outline and its shadow frighten. A near version for phones, never a coarser one, never another shadow.
SOMEBODY = ('angel', 'figure', 'peeky_statue', 'peeky_doll', 'costume', 'echo_doll', 'mannequin_head', 'mannequin_torso', 'bench_sheeted', 'sofa_sheeted', 'chair_sheeted', 'tall_sheeted', 'standee')
def wish(size):
    """one triangle for twelve points of the weakest phone, three metres away: the rule of tools/dev/phone_budget.py"""
    w, h, d = size; lines = 756000 ** .5 * .663 / math.tan(math.radians(23.5)) / 2 / 3; return min(MOST, max(300, 2 * max(w, d) * h * lines * lines / 12))
def plan(types):
    L = json.load(open(ROOT + '/tools/world/layout_next.json')); n = collections.Counter(p['type'] for p in L['props']); loose = {p['type'] for p in L['props'] if p.get('dynamic')}; return n, loose
def make(t, info, loose, out, want=('near', 'far', 'shade')):
    t0 = time.time(); parts, mats = load(f'{ART}/Models/{t}.fbx'); piv = {k: v[1] for k, v in parts.items()}; full = Tri.join([p for p, _ in parts.values()]); ground = not info['wall'] and t not in loose; size = info['size']; big = max(size); res = {}; extra = {}; have = len(full); hard = np.array([solid(m) for m in mats])[full.M]; body = full[hard] if hard.any() else full; keep = {}
    if t in SPECIAL: parts_near = SPECIAL[t](parts, mats)
    else: parts_near = None
    who = any(w in t for w in SOMEBODY); aim = int(FULLER if t in LOOKING else max(wish(size), LEAST_FACE if who else LEAST)); tol = min(.012, .02 * big + .003)   # what lies in his hand is seen from close by: no less than this
    if 'near' in want and have > 1000 and t not in WHOLE:   # blocks and flat things give more than half without a visible change, however few triangles they may have
        light = {}; big_ = {k: p for k, (p, _) in parts.items() if len(p) > 40}; fixed = have - sum(len(p) for p in big_.values()); total = sum(len(p) ** .75 for p in big_.values())
        for k, (p, _) in parts.items(): light[k] = p if parts_near else near_part(p, int((aim * .97 - fixed) * len(p) ** .75 / total), ground and p.P[..., 2].min() < .03, tol, min(.002, .006 * big), [i for i, m in enumerate(mats) if not solid(m)], [i for i, m in enumerate(mats) if 'palette' in (MATJ[m]['baseMap'] or '')], mats, any('plush' in m for m in mats) or 'peeky' in t) if k in big_ and k not in ALIVE else p
        if parts_near: light = parts_near
        al = Tri.join(list(light.values())); res['near'] = dict(tris=len(al), err=round(moved(body, al, ground), 4), outline=round(outline(full, al), 3)); see = lambda t: t[np.array([solid(m) for m in mats])[t.M]]; cl = colours(see(full), see(al), mats, mats); res['near']['paint'] = round(cl[0], 3); cl[0] > .03 and print('   colour', t, cl); idx = [len(v) for v in light.values()]; T, ms = fold(al, mats, extra); at = np.cumsum([0] + idx); light = {k: T[np.arange(at[i], at[i + 1])] for i, k in enumerate(light)}; res['near']['materials'] = write(f'{out}/{t}_near.fbx', light, ms, piv); keep['near'] = 1
    if who: want = ()
    if 'far' in want and 'clock' not in t and t not in NOT_FAR and have > FAR * 1.4 and big > .3:
        f = (far_fine if t in FINE else far_of)(parts, mats, ground, int(min(FAR, max(120, FAR * min(1, big / .9))) * (1.7 if t in FINE and have > 5000 else 1)))
        if f: al = Tri.join(list(f.values())); res['far'] = dict(tris=len(al), err=round(moved(body, al, ground), 4), outline=round(outline(body, al), 3), parts=sorted(f)); res['far']['materials'] = write(f'{out}/{t}_far.fbx', f, mats + ['mat_far'], piv); extra['mat_far'] = MAT_FAR
    if 'shade' in want and have > 200 and big > .2 and hard.any():
        for part in (1, .85, .7):
            f = shade_of(parts, mats, ground, int(part * min(SHADE, max(60, SHADE * min(1, big / .8)))))
            if not f or sum(map(len, f.values())) < 200: break
        if f: al = Tri.join(list(f.values())); res['shade'] = dict(tris=len(al), err=round(moved(body, al, ground), 4), outline=round(outline(body, al), 3), parts=sorted(f)); write(f'{out}/{t}_shade.fbx', f, mats + ['mat_far'], piv, True)
    if 'near' in res and res['near']['tris'] > have * .75: del res['near']; os.remove(f'{out}/{t}_near.fbx')
    for k, off, like in (('far', .25, .6), ('shade', .4, .4)):   # a net or a palm that came out as something else: then rather none
        if k in res and (res[k]['err'] > off or res[k]['outline'] < like): del res[k]; os.remove(f'{out}/{t}_{k}.fbx')
    print(f'{t:22}{have:7} ' + '  '.join(f'{k} {v["tris"]:5} {v["err"] * 1000:5.1f}mm {v["outline"]:.2f} m{len(v.get("materials", "-"))}' for k, v in res.items()) + f'  {time.time() - t0:.0f}s', flush=True); return res, extra
def balls(parts, mats):
    """the pool: each ball is a roof of four sides whose normals are those of a ball, so it is lit as one. Flat leaves were tried: seen from the edge the pool became a heap of cards"""
    T = parts['ballpit'][0]; out = []
    for i in pieces(T):
        q = T[i]; V = q.P.reshape(-1, 3); lo, hi = V.min(0), V.max(0)
        if (hi - lo)[0] > .5: out.append(q[fnormal(q.P)[0][:, 2] > -.5]); continue
        top = V[V[:, 2].argmax()]; low = np.unique(V[V[:, 2] < lo[2] + 1e-4].round(5), axis=0); c = np.array([*low.mean(0)[:2], lo[2]]); r = top[2] - c[2]; a = np.arctan2(low[0, 1] - c[1], low[0, 0] - c[0]) + np.arange(4) * np.pi / 2; d = np.stack([np.cos(a), np.sin(a), a * 0], 1); R = np.r_[c + d * r * 1.22 + [0, 0, r * .12], [[*c[:2], c[2] + r * 1.02]]]; n = np.r_[unit(d * .93 + [0, 0, .36]), [[0, 0, 1.]]]; f = np.array([(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]); m = len(f); dim = np.r_[np.full(4, .42), 1.][f][..., None]; k = np.unravel_index(q.P[..., 2].argmax(), q.P.shape[:2]); col = np.maximum(q.C[k], .05)
        out.append(Tri(P=R[f], N=n[f], U=np.broadcast_to(q.U[k], (m, 3, 2)).copy(), W=R[f][..., :2], C=np.broadcast_to(col, (m, 3, 3)) * dim, M=np.full(m, q.M[0])))
    return dict(ballpit=Tri.join(out))
def cloth(most):
    """a sheet over something: every point keeps its own fold, light and paint, and those go whose fold the others can carry. The hem on the floor does not move"""
    def f(parts, mats):
        import meshoptimizer as mo, ctypes as ct; from meshoptimizer._loader import lib as l; u, r_, z = ct.POINTER(ct.c_uint), ct.POINTER(ct.c_float), ct.c_size_t; l.meshopt_simplifyWithAttributes.argtypes = [u, u, z, r_, z, z, r_, z, r_, z, ct.POINTER(ct.c_ubyte), z, ct.c_float, ct.c_uint, r_]; l.meshopt_simplifyWithAttributes.restype = z      # the package forgets to say it
        out = {}; total = sum(len(p) for p, _ in parts.values())
        for k, (T, _) in parts.items():
            c = np.c_[T.P.reshape(-1, 3) * 1e4, T.N.reshape(-1, 3) * 100, T.U.reshape(-1, 2) * 4000, T.C.reshape(-1, 3) * 100, np.repeat(T.M, 3)].round().astype(np.int64); _, one, F = np.unique(c, axis=0, return_index=True, return_inverse=True); F = F.reshape(-1, 3); P, N, C = (x.reshape(-1, 3)[one] for x in (T.P, T.N, T.C)); _, w = np.unique((P * 1e4).round().astype(np.int64), axis=0, return_inverse=True); w = w.ravel(); G = w[F]
            e, inv, n = np.unique(np.sort(np.stack([G, np.roll(G, -1, 1)], 2).reshape(-1, 2), 1), axis=0, return_inverse=True, return_counts=True); rim = np.zeros(w.max() + 1, bool); rim[e[n == 1].ravel()] = True; A = np.c_[N, C].astype(np.float32).copy(order='C'); r = np.zeros(F.size, np.uint32)
            n = mo.simplify_with_attributes(r, F.astype(np.uint32).ravel(), P.astype(np.float32).copy(order='C'), A, np.array([.03] * 3 + [.02] * 3, np.float32), target_index_count=int(most * len(T) / total) * 3, target_error=.03, options=mo.SIMPLIFY_ERROR_ABSOLUTE); r = r[:n].reshape(-1, 3); g = lambda x, d: x.reshape(-1, d)[one][r]; mat = np.repeat(T.M, 3)[one][r[:, 0]]
            out[k] = Tri(P=g(T.P, 3), N=g(T.N, 3), U=g(T.U, 2), W=g(T.W, 2), C=g(T.C, 3), M=mat)
        return out
    return f
SPECIAL = dict(ballpit=balls, bench_sheeted=cloth(1100), tall_sheeted=cloth(1500), chair_sheeted=cloth(1100), sofa_sheeted=cloth(1400))
WHOLE = ('barrier_post', 'lamp_pendant', 'freezer_chest', 'play_tent', 'peeky_standee', 'hall_of_shame', 'balloons', 'wagon', 'ball_bin', 'plush_elephant', 'plush_bear', 'plush_bunny')   # stripes that are only colour, a door with a gap, eyes of flat discs, strings, small toys he looks in the face: looked at, and worse than what they save
LOOKING, FULLER = ('claw_machine', 'plush_pile', 'peeky_ride', 'peeky_statue', 'peeky_plush_big', 'scooter', 'kiosk_cart', 'castle'), 3600   # faces and cloth that are looked at for long
ALIVE = ('fish',)   # parts of a prop that stay as they are
FINE = ('bench', 'train_table', 'extinguisher')   # as blocks they were noticed. The game takes only far versions of one material, so nothing that glows
NOT_FAR = ('shelf_mannequin', 'mannequin_crate', 'lamp_pendant', 'vac_island')   # its printed boxes would turn blank; heads and a figure: never fewer, never blocks; a shade that would hang free of its flex
def main():
    a = sys.argv[1:]; dry = '--dry' in a; out = a[a.index('--out') + 1] if '--out' in a else ART + '/Models'; want = [x for i, x in enumerate(a) if x[:2] != '--' and (i == 0 or a[i - 1] != '--out')]; os.makedirs(out, exist_ok=True); types = json.load(open(CAT))['types']; n, loose = plan(types); done = {}; extra = {}
    if '--stale' in a: want = stale(types); print('out of date:', *want)
    if '--stale' in a and not want: return
    for t in want or sorted((t for t in types if t in n), key=lambda t: -types[t]['tris'] * min(n[t], 20)):
        try: r, e = make(t, types[t], loose, out)
        except Exception as x: import traceback; print('FAILED', t, traceback.format_exc()[-700:], flush=True); continue
        done[t] = r; extra.update(e)
        json.dump(dict(types=done, materials=extra), open(out + '/light.json', 'w'), indent=1) if dry else None
    if not dry: note(done, extra)
def origin(t, info):
    """of what a lighter version was made: the full file and the colours of its materials, which are in the points of the lighter one"""
    import hashlib
    d = json.load(open(ART + '/materials.json'))['materials']; h = hashlib.md5(open(f'{ART}/Models/{t}.fbx', 'rb').read()); [h.update(json.dumps(d.get(m), sort_keys=True).encode()) for m in sorted(info['materials'])]; return h.hexdigest()[:10]
def stale(types): return [t for t, v in types.items() if v.get('light') and any(l.get('of') != origin(t, v) for l in v['light'].values())]
def put(path, what):
    """never into the file itself: other copies of the project may hold the same one"""
    json.dump(what, open(path + '.new', 'w'), indent=1); os.replace(path + '.new', path)
def note(done, extra):
    """into catalog.json and materials.json"""
    c = json.load(open(CAT))
    for t, r in done.items():
        if r: o = origin(t, c['types'][t]); [v.update(of=o) for v in r.values()]; c['types'][t]['light'] = r
        else: c['types'][t].pop('light', None)
        for k in ('near', 'far', 'shade'):
            f = f'{ART}/Models/{t}_{k}.fbx'
            if k not in (r or {}) and os.path.exists(f): os.remove(f); os.path.exists(f + '.meta') and os.remove(f + '.meta')
    put(CAT, c); m = json.load(open(ART + '/materials.json')); m['materials'].update(extra); m['materials'] = dict(sorted(m['materials'].items())); put(ART + '/materials.json', m)
if __name__ == '__main__': main()
