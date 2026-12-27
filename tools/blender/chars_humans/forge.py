"""Mesh parts: subdivision, cloth simulation, bakes (high -> low through the shared UV layout), atlases.
A part keeps its sculpted (A-pose) shape in Blender metres; faces are quads, -1 marks a triangle; uv is per face corner in the part's own 0..1 square."""
import bpy, numpy as np, time
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
def unit(v, ax=-1): return v / np.maximum(np.linalg.norm(v, axis=ax, keepdims=True), 1e-12)
def dot(a, b): return np.einsum('...i,...i->...', a, b)
def smooth(a, b, x): t = np.clip((x - a) / (b - a + 1e-12), 0, 1); return t * t * (3 - 2 * t)
def tris(f):
    q = f[:, 3] >= 0; i = np.arange(len(f)); return np.vstack([f[:, [0, 1, 2]], f[q][:, [0, 2, 3]]]), np.r_[i, i[q]], np.vstack([np.tile([0, 1, 2], (len(f), 1)), np.tile([0, 2, 3], (q.sum(), 1))])
def tuv(f, uv): t, p, c = tris(f); return uv[p[:, None], c]
def normals(v, f):
    t = tris(f)[0]; n = np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]); o = np.zeros_like(v)
    for k in range(3): np.add.at(o, t[:, k], n)
    return unit(o)
def edges(f):
    a = f; b = np.where(f[:, [1, 2, 3, 0]] < 0, f[:, [0]], f[:, [1, 2, 3, 0]]); m = a >= 0; e = np.stack([a[m], b[m]], 1); fi = np.nonzero(m); return e, fi[0], fi[1]      # directed edge of every corner
def compact(f, *arr):
    u = np.unique(f[f >= 0]); ix = np.full(max(len(a) for a in arr) + 1, -1); ix[u] = np.arange(len(u)); return (ix[f], u) + tuple(a[u] for a in arr)

# ---------------------------------------------------------------- Catmull-Clark as a sparse matrix, so weights and shapes go through the same step
def cc(f, n, crease=True):
    e, fi, ci = edges(f); s = np.sort(e, 1); key = s[:, 0].astype(np.int64) * n + s[:, 1]; uk, first, inv, cnt = np.unique(key, return_index=True, return_inverse=True, return_counts=True); ne = len(uk); ev = s[first]; nf = len(f); k = (f >= 0).sum(1)
    R, C, D = [], [], []
    def put(r, c, d): R.append(np.asarray(r)); C.append(np.asarray(c)); D.append(np.broadcast_to(np.asarray(d, float), np.shape(r)))
    F_ = sparse.csr_matrix((1.0 / k[fi], (fi, e[:, 0])), (nf, n))      # face points
    bnd = cnt != 2; Ef = sparse.csr_matrix((np.where(bnd[inv], 0, .25), (inv, fi)), (ne, nf)) @ F_; Em = sparse.csr_matrix((np.where(bnd, .5, .25).repeat(2), (np.arange(ne).repeat(2), ev.ravel())), (ne, n)); E_ = Ef + Em
    vb = np.zeros(n, bool); vb[ev[bnd].ravel()] = True; val = np.bincount(ev.ravel(), minlength=n).astype(float); inner = ~vb & (val > 0)
    Q = sparse.csr_matrix((1.0 / np.maximum(np.bincount(e[:, 0], minlength=n), 1)[e[:, 0]], (e[:, 0], fi)), (n, nf)) @ F_; Rm = sparse.csr_matrix((np.ones(2 * ne) * .5, (ev.ravel(), np.arange(ne).repeat(2))), (n, ne)) @ sparse.csr_matrix((np.ones(2 * ne), (np.arange(ne).repeat(2), ev.ravel())), (ne, n)); Rm = sparse.diags(1 / np.maximum(val, 1)) @ Rm
    m = np.maximum(val, 1); V = sparse.diags(np.where(inner, 1 / m, 0)) @ Q + sparse.diags(np.where(inner, 2 / m, 0)) @ Rm + sparse.diags(np.where(inner, (m - 3) / m, 0))
    be = ev[bnd]; nb = np.bincount(be.ravel(), minlength=n); A = sparse.csr_matrix((np.ones(2 * len(be)), (np.r_[be[:, 0], be[:, 1]], np.r_[be[:, 1], be[:, 0]])), (n, n)); two = vb & (nb == 2)
    V = V + sparse.diags(np.where(two, .125, 0)) @ A + sparse.diags(np.where(two, .75, np.where(inner, 0, 1.)))
    S = sparse.vstack([V, E_, F_]).tocsr(); cor = np.full((nf, 4), -1); cor[fi, ci] = inv
    f2 = []; par = []; cr = []
    for j in range(4):
        m = f[:, j] >= 0; i = np.nonzero(m)[0]; pj = np.where(j > 0, j - 1, k[i] - 1); f2.append(np.stack([f[i, j], n + cor[i, j], n + ne + i, n + cor[i, pj]], 1)); par.append(i); cr.append(np.full(len(i), j))
    f2, par, cr = np.vstack(f2), np.concatenate(par), np.concatenate(cr); o = np.lexsort((cr, par)); f2, par, cr = f2[o], par[o], cr[o]
    def uvs(uv):
        kk = k[par]; a = uv[par, cr]; b = uv[par, (cr + 1) % kk]; d = uv[par, (cr - 1) % kk]; w = (np.arange(4)[None] < k[:, None])[..., None]; c = ((uv * w).sum(1) / k[:, None])[par]; return np.stack([a, (a + b) / 2, c, (a + d) / 2], 1)
    return f2, S, par, uvs
class Sub: pass
def subdivide(f, n, uv, levels):
    s = Sub(); s.f, s.uv, s.par, s.S = f, uv, np.arange(len(f)), sparse.identity(n, format='csr'); s.last = s.S
    for _ in range(levels): f2, S, par, u = cc(s.f, s.S.shape[0]); s.uv = u(s.uv); s.f = f2; s.par = s.par[par]; s.S = S @ s.S; s.last = S
    return s
def lap(v, f, it=1, k=.5, keep=None):
    e, _, _ = edges(f); n = len(v); A = sparse.csr_matrix((np.ones(2 * len(e)), (np.r_[e[:, 0], e[:, 1]], np.r_[e[:, 1], e[:, 0]])), (n, n)); A.data[:] = 1; A = sparse.diags(1 / np.maximum(np.asarray(A.sum(1)).ravel(), 1)) @ A; k = np.asarray(k, float); k = k[:, None] if k.ndim else k
    for _ in range(it): v = v + k * (A @ v - v)
    return v
def boundary(f):
    "ordered open edge loops (vertex ids)"
    e, _, _ = edges(f); s = np.sort(e, 1); u, inv, c = np.unique(s, axis=0, return_inverse=True, return_counts=True); b = e[c[inv.ravel()] == 1]; nx = {}
    for a, d in b: nx.setdefault(int(a), []).append(int(d))
    out = []
    while nx:
        a = next(iter(nx)); L = [a]
        while L[-1] in nx:
            q = nx[L[-1]]; d = q.pop()
            if not q: del nx[L[-1]]
            if d == L[0]: break
            L.append(d)
        out.append(np.array(L))
    return out

# ---------------------------------------------------------------- cloth
def bmesh_obj(name, v, f):
    me = bpy.data.meshes.new(name); me.from_pydata(np.asarray(v).tolist(), [], [[int(a) for a in q if a >= 0] for q in f]); me.update(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def cloth(v, f, body, pin, ease=.04, frames=26, mass=.25, stiff=12, bend=.35, quality=6, gap=.003, self_=False, wind=None, air=2, grav=1.0, rest=None):
    """drape: v, f garment; body = [(v, tris)] colliders; pin 0..1 per vertex; ease = how much longer the cloth is than the pattern"""
    t0 = time.time(); sc = bpy.context.scene; o = bmesh_obj('cloth', v, f); cols = []
    for bv, bt in body:
        c = bmesh_obj('col', bv, bt); m = c.modifiers.new('c', 'COLLISION'); c.collision.thickness_outer = gap; c.collision.thickness_inner = .02; c.collision.cloth_friction = 6; cols.append(c)
    g = o.vertex_groups.new(name='pin'); q = np.round(np.clip(pin, 0, 1) * 20).astype(int)
    for x in np.unique(q):
        if x: g.add(np.nonzero(q == x)[0].tolist(), x / 20, 'REPLACE')
    m = o.modifiers.new('cl', 'CLOTH'); s = m.settings; s.quality = quality; s.mass = mass; s.tension_stiffness = s.compression_stiffness = stiff; s.shear_stiffness = stiff * .35; s.bending_model = 'ANGULAR'; s.bending_stiffness = bend; s.tension_damping = s.compression_damping = 8; s.shear_damping = 5; s.bending_damping = .6; s.air_damping = air; s.vertex_group_mass = 'pin'; s.pin_stiffness = 1.0; s.shrink_min = -ease; s.effector_weights.gravity = grav
    c = m.collision_settings; c.collision_quality = 3; c.distance_min = gap; c.use_self_collision = self_; c.self_distance_min = .003
    m.point_cache.frame_start = 1; m.point_cache.frame_end = frames; sc.frame_start = 1; sc.frame_end = frames
    for i in range(1, frames + 1): sc.frame_set(i)
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); r = np.empty(len(v) * 3, 'f'); e.data.vertices.foreach_get('co', r); r = r.reshape(-1, 3).astype(float)
    for x in [o] + cols: d = x.data; bpy.data.objects.remove(x); bpy.data.meshes.remove(d)
    bad = ~np.isfinite(r).all(1); r[bad] = v[bad]; print(f'    cloth {len(v)} v {frames} f {time.time() - t0:.0f}s moved {np.linalg.norm(r - v, axis=1).mean() * 1000:.1f} mm', flush=True); return r
def bvh(v, t):
    from mathutils.bvhtree import BVHTree
    return BVHTree.FromPolygons(np.asarray(v).tolist(), np.asarray(t).tolist())
def outside(p, tree, gap, reach=.05, keep=None):
    "push points out of a closed body to at least gap"
    from mathutils import Vector
    p = p.copy(); g = np.broadcast_to(gap, len(p))
    for i in range(len(p)):
        c, n, _, d = tree.find_nearest(Vector(p[i]), reach)
        if c is None: continue
        s = (Vector(p[i]) - c).dot(n)
        if s < g[i]: p[i] = np.array(c) + np.array(n) * g[i] if s < 0 or d < 1e-6 else p[i] + np.array(n) * (g[i] - s)
    return p
def ao(p, n, trees, rays=28, dist=.16, off=.002):
    from mathutils import Vector
    k = np.arange(rays) + .5; r = np.sqrt(k / rays); ph = np.arange(rays) * 2.39996; L = np.stack([r * np.cos(ph), r * np.sin(ph), np.sqrt(1 - r * r)], 1); a = unit(np.cross(n, [.3, .9, .28])); b = np.cross(n, a); D = np.einsum('rk,ikj->irj', L, np.stack([a, b, n], 1)); O = p + n * off; out = np.zeros(len(p))
    for i in range(len(p)):
        o = Vector(O[i]); s = 0
        for d in D[i]:
            h = dist
            for t in trees:
                x = t.ray_cast(o, Vector(d), h)[3]
                if x is not None: h = x
            s += 1 - (h / dist) ** .7
        out[i] = 1 - s / rays
    return out

# ---------------------------------------------------------------- texture space
def cross2(a, b): return a[..., 0] * b[..., 1] - a[..., 1] * b[..., 0]
def raster(uv, w, h=None, side=None):
    "uv (T,3,2) -> triangle id and barycentrics per texel; row 0 = v 0. side = x per triangle: where a left and a right piece share one square, the +x piece is the one that counts"
    h = h or w; tid = np.full((h, w), -1, np.int32); bc = np.zeros((h, w, 3), 'f'); P = uv * [w, h] - .5; d = cross2(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]); lo = np.floor(P.min(1)).astype(int); hi = np.ceil(P.max(1)).astype(int) + 1; X0 = np.arange(w)[None, :]; Y0 = np.arange(h)[:, None]
    for i in (np.arange(len(d)) if side is None else np.argsort(np.asarray(side) > 0, kind='stable')):
        if d[i] == 0: continue
        x0, y0 = max(lo[i, 0], 0), max(lo[i, 1], 0); x1, y1 = min(hi[i, 0], w), min(hi[i, 1], h)
        if x1 <= x0 or y1 <= y0: continue
        X, Y = X0[:, x0:x1], Y0[y0:y1]; a, b, c = P[i]; w1 = ((X - a[0]) * (c[1] - a[1]) - (Y - a[1]) * (c[0] - a[0])) / d[i]; w2 = ((b[0] - a[0]) * (Y - a[1]) - (b[1] - a[1]) * (X - a[0])) / d[i]; w0 = 1 - w1 - w2; m = (w0 >= -.01) & (w1 >= -.01) & (w2 >= -.01)
        if m.any(): s = tid[y0:y1, x0:x1]; s[m] = i; bc[y0:y1, x0:x1][m] = np.stack([w0, w1, w2], -1)[m]
    return tid, bc
class Tex:
    "one square of texture space over a mesh: evaluates per-vertex data per texel"
    def __init__(s, f, uv, w, h=None, v=None):
        s.w, s.h = w, h or w; s.t, s.p, s.c = tris(f); s.uv = uv[s.p[:, None], s.c]; s.tid, s.bc = raster(s.uv, s.w, s.h, None if v is None else v[s.t][:, :, 0].mean(1)); s.mask = s.tid >= 0; s.near = ndimage.distance_transform_edt(~s.mask, return_distances=False, return_indices=True)
    def at(s, a):
        a = np.asarray(a, float); a = a[:, None] if a.ndim == 1 else a; o = np.zeros((s.h, s.w, a.shape[1]), 'f'); m = s.mask; o[m] = np.einsum('ij,ijk->ik', s.bc[m], a[s.t[s.tid[m]]]); return s.fill(o)
    def corner(s, a):
        "per triangle-corner data"
        o = np.zeros((s.h, s.w, a.shape[2]), 'f'); m = s.mask; o[m] = np.einsum('ij,ijk->ik', s.bc[m], a[s.tid[m]]); return s.fill(o)
    def fill(s, im): return im[s.near[0], s.near[1]]
    def edge(s, cap=40):
        "distance in texels to the border of the uv island"
        return np.minimum(ndimage.distance_transform_edt(s.mask), cap)
    def scale(s, v):
        "metres per texel"
        a = np.linalg.norm(np.cross(v[s.t[:, 1]] - v[s.t[:, 0]], v[s.t[:, 2]] - v[s.t[:, 0]]), axis=1).sum(); b = np.abs(cross2(s.uv[:, 1] - s.uv[:, 0], s.uv[:, 2] - s.uv[:, 0])).sum(); return np.sqrt(a / (b * s.w * s.h))
def tangents(v, f, uv, n):
    "mikktspace frames per triangle corner"
    t, p, c = tris(f); u = uv[p[:, None], c]; me = bpy.data.meshes.new('tb'); me.from_pydata(v.tolist(), [], t.tolist()); l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', u.astype('f').ravel()); me.shade_smooth(); me.normals_split_custom_set_from_vertices(n.tolist()); me.calc_tangents()
    T = np.empty(len(t) * 9, 'f'); me.loops.foreach_get('tangent', T); B = np.empty(len(t) * 3, 'f'); me.loops.foreach_get('bitangent_sign', B); bpy.data.meshes.remove(me); return t, u, T.reshape(-1, 3, 3), B.reshape(-1, 3, 1)
def bake_normal(low, hiN):
    "low = (v, f, uv, n), hiN = image of world normals -> tangent space normal image (xyz)"
    v, f, uv, n = low; h, w = hiN.shape[:2]; t, u, T, B = tangents(v, f, uv, n); s = Tex.__new__(Tex); s.w, s.h, s.t, s.uv = w, h, t, u; s.tid, s.bc = raster(u, w, h, v[t][:, :, 0].mean(1)); s.mask = s.tid >= 0; s.near = ndimage.distance_transform_edt(~s.mask, return_distances=False, return_indices=True)
    N = s.at(n); X = s.corner(T); sg = np.sign(s.corner(B)); N = unit(N); X = unit(X - N * dot(X, N)[..., None]); Y = np.cross(N, X) * sg; o = np.stack([dot(hiN, X), dot(hiN, Y), np.maximum(dot(hiN, N), .2)], -1); return unit(o)
def height_normal(h, mpp, k=1.0):
    "tangent normal of a height image (metres); mpp = metres per texel; row 0 = v 0"
    gy, gx = np.gradient(h); return unit(np.stack([-gx * k / mpp, -gy * k / mpp, np.ones_like(h)], -1))
def blend_n(a, b): return unit(np.stack([a[..., 0] * b[..., 2] + b[..., 0] * a[..., 2], a[..., 1] * b[..., 2] + b[..., 1] * a[..., 2], a[..., 2] * b[..., 2]], -1))
def lin(c): c = np.asarray(c, float); return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)
def srgb(c): c = np.clip(np.asarray(c, float), 0, None); return np.where(c <= .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055)
def lum(c): return c @ [.2126, .7152, .0722]
def noise(h, w, size, seed=0, octaves=3):
    "tileless smooth noise -1..1, size in texels"
    g = np.random.default_rng(seed); o = np.zeros((h, w), 'f'); a = 1.; t = 0
    for i in range(octaves):
        s = max(size / 2 ** i, 1); k = g.standard_normal((int(h / s) + 4, int(w / s) + 4)); z = ndimage.zoom(k, s, order=3)[:h, :w] if s > 1 else k[:h, :w]; o += a * z; t += a * a; a *= .55
    return o / np.sqrt(t) / 1.3
def resize(im, w, h):
    from PIL import Image
    im = np.asarray(im, 'f'); im = im[..., None] if im.ndim == 2 else im; return np.stack([np.asarray(Image.fromarray(im[..., i], 'F').resize((w, h), Image.LANCZOS)) for i in range(im.shape[2])], -1)
def load(path, w=None, h=None, box=None):
    "image as float 0..1 sRGB values, row 0 = v 0 (bottom)"
    from PIL import Image
    im = Image.open(path); im = im.convert('RGBA' if im.mode in ('RGBA', 'P', 'LA') else 'RGB'); W, H = im.size
    if box: im = im.crop((int(box[0] * W), int((1 - box[3]) * H), int(box[2] * W), int((1 - box[1]) * H)))
    if w: im = im.resize((w, h or w), Image.LANCZOS)
    return np.asarray(im, 'f')[::-1] / 255
def save(path, im):
    from PIL import Image
    Image.fromarray((np.clip(im[::-1], 0, 1) * 255 + .5).astype('u1')).save(path, optimize=True)
