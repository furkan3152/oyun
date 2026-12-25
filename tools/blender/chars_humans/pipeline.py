"""Parts -> decimated, unwrapped, skinned, baked, exported characters."""
import bpy, numpy as np, os, json, time
from scipy import ndimage
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
from sdf import *
import skel

def cross2(a, b): return a[..., 0] * b[..., 1] - a[..., 1] * b[..., 0]

class Part:
    def __init__(s, name, f, lo, hi, cell, tris, color, weights, smooth=.35, metal=0.0, disp=None, atlas='body', mat='cloth', obj='Body', density=1.0,
                 uv='fb', origin=(0, 0, 0), rig=None, rigk=None, focus=None, hide=(), eps=5e-4, normal=None, ao=1.0, fine=None, mask=None, hidd=.002, keepn=False):
        s.__dict__.update(locals()); del s.__dict__['s']

def smart_axis(ax_fn): return ax_fn

def tri_mesh(name, v, t):
    me = bpy.data.meshes.new(name); me.vertices.add(len(v)); me.vertices.foreach_set('co', np.asarray(v, 'f').ravel())
    me.loops.add(len(t) * 3); me.loops.foreach_set('vertex_index', np.asarray(t, 'i').ravel()); me.polygons.add(len(t))
    me.polygons.foreach_set('loop_start', np.arange(len(t), dtype='i') * 3); me.update(calc_edges=True); me.validate(); return me
def obj(name, me):
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def activate(o):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
def arr(coll, attr, n, dt='f'):
    a = np.empty(len(coll) * n, dt); coll.foreach_get(attr, a); return a.reshape(-1, n) if n > 1 else a

def dedupe(t):
    s = np.sort(t, 1); g = (s[:, 0] != s[:, 1]) & (s[:, 1] != s[:, 2]); _, i = np.unique(s, axis=0, return_index=True); k = np.zeros(len(t), bool); k[i] = True; return t[k & g]
def decimate(v, q, target, w=None):
    t = np.vstack([q[:, [0, 1, 2]], q[:, [0, 2, 3]]])
    # shorter diagonal
    d1 = norm(v[q[:, 0]] - v[q[:, 2]]); d2 = norm(v[q[:, 1]] - v[q[:, 3]]); m = d2 < d1
    t = np.vstack([np.where(m[:, None], q[:, [0, 1, 3]], q[:, [0, 1, 2]]), np.where(m[:, None], q[:, [1, 2, 3]], q[:, [0, 2, 3]])])
    if len(t) <= target: return v, t
    o = obj('dec', tri_mesh('dec', v, t)); activate(o); mod = o.modifiers.new('d', 'DECIMATE'); mod.ratio = target / len(t)
    if w is not None:
        g = o.vertex_groups.new(name='w'); lv = np.round(np.clip(w, .05, 1) * 20) / 20      # higher weight = kept denser
        for x in np.unique(lv): g.add(np.nonzero(lv == x)[0].tolist(), float(x), 'REPLACE')
        mod.vertex_group = 'w'; mod.vertex_group_factor = 1.0; mod.invert_vertex_group = False
    bpy.ops.object.modifier_apply(modifier='d'); me = o.data; me.calc_loop_triangles()
    v2 = arr(me.vertices, 'co', 3); t2 = arr(me.loop_triangles, 'vertices', 3, 'i'); bpy.data.objects.remove(o); bpy.data.meshes.remove(me); return v2, dedupe(t2)

def face_adj(t):
    e = np.vstack([t[:, [0, 1]], t[:, [1, 2]], t[:, [2, 0]]]); fi = np.tile(np.arange(len(t)), 3); e = np.sort(e, 1)
    o = np.lexsort((e[:, 1], e[:, 0])); e, fi = e[o], fi[o]; m = (e[1:] == e[:-1]).all(1); return fi[:-1][m], fi[1:][m]
def clean_labels(lab, t, v, frac=.04, it=4):
    a, b = face_adj(t); ar = norm(np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]))
    for _ in range(it):
        s = lab[a] == lab[b]; n, c = connected_components(coo_matrix((np.ones(s.sum()), (a[s], b[s])), (len(t),) * 2), directed=False)
        A_ = np.bincount(c, ar, n); small = A_ < ar.sum() * frac
        if not small.any(): break
        # give each small component the label it shares most border with
        x, y = c[a], c[b]; m = x != y; x, y = np.r_[x[m], y[m]], np.r_[y[m], x[m]]; la = np.zeros(n, int); la[c] = lab
        done = False
        for i in np.nonzero(small)[0]:
            nb = y[x == i]
            if len(nb):
                big = nb[~small[nb]] if (~small[nb]).any() else nb; lab[c == i] = np.bincount(la[big]).argmax(); done = True
        if not done: break
    return lab

def cube_labels(v, t, c, fn):
    "six-way split by blurred normal + direction from the centre of each connected piece"
    a, b = face_adj(t); n, comp = connected_components(coo_matrix((np.ones(len(a)), (a, b)), (len(t),) * 2), directed=False)
    k = np.bincount(comp, minlength=n); cen = np.stack([np.bincount(comp, c[:, i], n) / k for i in range(3)], 1); half = np.maximum(np.stack([np.sqrt(np.bincount(comp, (c[:, i] - cen[comp, i]) ** 2, n) / k) for i in range(3)], 1), 1e-4)
    m = fn.copy()
    for _ in range(25):
        q = m.copy(); np.add.at(q, a, m[b]); np.add.at(q, b, m[a]); m = unit(q)
    d = m + .55 * unit((c - cen[comp]) / half[comp]); i = np.abs(d).argmax(1); return i * 2 + (d[np.arange(len(d)), i] > 0)

def fb_labels(t, c, fn):
    "front / back at y = 0; pieces that lie on one side only are split by their blurred normal, a closed piece must have a seam"
    lab = (c[:, 1] > 0).astype(int); a, b = face_adj(t); n, comp = connected_components(coo_matrix((np.ones(len(a)), (a, b)), (len(t),) * 2), directed=False); k = np.bincount(comp, minlength=n); fr = np.bincount(comp, lab, n) / k; m = fn.copy()
    for _ in range(8):
        q = m.copy(); np.add.at(q, a, m[b]); np.add.at(q, b, m[a]); m = unit(q)
    one = ((fr < .08) | (fr > .92))[comp]; lab[one] = m[one, 1] > 0; return lab
UVM = 'MINIMUM_STRETCH'
def unwrap(part, v, t, n):
    "per-loop uv (metric: 1 uv unit = 1 m * density)"
    o = obj('uw', tri_mesh('uw', v, t)); me = o.data; me.uv_layers.new(name='UVMap'); activate(o)
    if True:
        c = v[t].mean(1); fn = unit(np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]))
        lab = part.uv(c, fn) if callable(part.uv) else cube_labels(v, t, c, fn) if part.uv == 'smart' else fb_labels(t, c, fn)
        lab = clean_labels(np.asarray(lab, int), t, v, .012 if part.uv == 'smart' else .04)
        a, b = face_adj(t); bad = lab[a] != lab[b]; ek = {}
        ea = np.sort(np.stack([t[a], ], 0)[0], 1)
        eo = arr(me.edges, 'vertices', 2, 'i'); eo = np.sort(eo, 1); key = eo[:, 0].astype(np.int64) * len(v) + eo[:, 1]
        e = np.vstack([t[:, [0, 1]], t[:, [1, 2]], t[:, [2, 0]]]); e = np.sort(e, 1); fl = np.tile(lab, 3); k = e[:, 0].astype(np.int64) * len(v) + e[:, 1]
        od = np.argsort(k); k, fl = k[od], fl[od]; m = (k[1:] == k[:-1]) & (fl[1:] != fl[:-1]); seam = np.isin(key, k[:-1][m]); me.edges.foreach_set('use_seam', seam)
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.unwrap(method=UVM, margin=.001, **(dict(iterations=30, no_flip=True) if UVM == 'MINIMUM_STRETCH' else {})); bpy.ops.object.mode_set(mode='OBJECT')
    uv = arr(me.uv_layers[0].uv, 'vector', 2).reshape(-1, 3, 2).astype(float); li = arr(me.loops, 'vertex_index', 1, 'i').reshape(-1, 3); assert (li == t).all()
    # island-wise scale to true area
    key = (np.round(uv * 1e5).astype(np.int64)); nodes = np.concatenate([t.reshape(-1, 1), key.reshape(-1, 2)], 1); _, ix = np.unique(nodes, axis=0, return_inverse=True); ix = ix.reshape(-1, 3)
    n_, c = connected_components(coo_matrix((np.ones(len(t) * 2), (np.r_[ix[:, 0], ix[:, 1]], np.r_[ix[:, 1], ix[:, 2]])), (ix.max() + 1,) * 2), directed=False); isl = c[ix[:, 0]]
    a3 = np.bincount(isl, norm(np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]])), n_); d1 = uv[:, 1] - uv[:, 0]; d2 = uv[:, 2] - uv[:, 0]
    a2 = np.bincount(isl, np.abs(d1[:, 0] * d2[:, 1] - d1[:, 1] * d2[:, 0]), n_); sc = np.sqrt(a3 / np.maximum(a2, 1e-12)) * part.density; uv *= np.clip(sc, 0, 50)[isl][:, None, None]
    bpy.data.objects.remove(o); bpy.data.meshes.remove(me); return uv

class Built: pass
def build_part(P, W):
    b = Built(); b.P = P; f = P.f; t0 = time.time()
    v, q = polygonise(f, P.lo, P.hi, P.cell)
    w = P.focus(v) if P.focus else None
    v, t = decimate(v, q, P.tris, w); v = project(f, v.astype(F), 2, P.cell); o = np.array(P.origin, F)
    n = unit(grad(f, v, P.eps)).astype(F)
    if P.rig is not None: pos, nn = rigged(P, v, n)
    else: pos, nn = v, n
    pos = pos + o
    # drop hidden faces
    if P.hide:
        h = np.zeros(len(v), bool)
        for g in P.hide: h |= chunked(g, pos.astype(F)) < -P.hidd
        t = t[~h[t].all(1)]
    if P.mask is not None: t = t[P.mask(v)[t].any(1)]
    use = np.unique(t); ix = np.full(len(v), -1); ix[use] = np.arange(len(use)); t = ix[t]; b.v, b.n, b.pos, b.nn, b.t = v[use], n[use], pos[use], nn[use], t
    b.uv = unwrap(P, b.v, b.t, b.n); b.W = P.weights(b.pos.astype(F)); print(f'  {P.name}: {len(t)} tris {time.time() - t0:.1f}s', flush=True); return b
def rigged(P, v, n, **a):
    p = P.rig(v, P.rigk, **a); r = unit(np.cross(n, [.31, .87, .39])); u = np.cross(n, r); e = 3e-4
    d1 = P.rig((v + e * r).astype(F), P.rigk, **a) - P.rig((v - e * r).astype(F), P.rigk, **a); d2 = P.rig((v + e * u).astype(F), P.rigk, **a) - P.rig((v - e * u).astype(F), P.rigk, **a)
    m = unit(np.cross(d1, d2)); s = np.sign(np.einsum('ij,ij->i', m, n)); s[s == 0] = 1
    return p, (m * s[:, None]).astype(F)

def pack(bs, res):
    "joint island packing of all parts of an atlas"
    V = np.concatenate([b.v for b in bs]); off = np.cumsum([0] + [len(b.v) for b in bs]); T = np.concatenate([b.t + off[i] for i, b in enumerate(bs)]); UV = np.concatenate([b.uv for b in bs])
    o = obj('pk', tri_mesh('pk', V, T)); me = o.data; l = me.uv_layers.new(name='UVMap'); UV = UV / (np.sqrt(sum((np.abs(cross2(b.uv[:, 1] - b.uv[:, 0], b.uv[:, 2] - b.uv[:, 0]))).sum() / 2 for b in bs)) * 1.6)
    l.uv.foreach_set('vector', UV.astype('f').ravel()); activate(o); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.context.tool_settings.use_uv_select_sync = True
    bpy.ops.uv.pack_islands(rotate=True, rotate_method='ANY', scale=True, margin_method='FRACTION', margin=4.0 / res, shape_method='CONCAVE'); bpy.ops.object.mode_set(mode='OBJECT')
    uv = arr(me.uv_layers[0].uv, 'vector', 2).reshape(-1, 3, 2); bpy.data.objects.remove(o); bpy.data.meshes.remove(me); i = 0
    for b in bs: b.uv = uv[i:i + len(b.t)].copy(); i += len(b.t)
    c = uv.reshape(-1, 2); print('  packed uv extent', c.min(0), c.max(0), 'fill', np.abs(cross2(uv[:, 1] - uv[:, 0], uv[:, 2] - uv[:, 0])).sum() / 2)

def raster(uv, res):
    "texel -> (triangle id, barycentrics)"
    tid = np.full((res, res), -1, np.int32); bc = np.zeros((res, res, 3), F); P = uv * res - .5
    d = cross2(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]); lo = np.maximum(np.floor(P.min(1)).astype(int), 0); hi = np.minimum(np.ceil(P.max(1)).astype(int) + 1, res)
    for i in range(len(P)):
        x0, y0 = lo[i]; x1, y1 = hi[i]
        if d[i] == 0 or x1 <= x0 or y1 <= y0: continue
        X = np.arange(x0, x1)[None, :]; Y = np.arange(y0, y1)[:, None]; a, b, c = P[i]
        w1 = ((X - a[0]) * (c[1] - a[1]) - (Y - a[1]) * (c[0] - a[0])) / d[i]; w2 = ((b[0] - a[0]) * (Y - a[1]) - (b[1] - a[1]) * (X - a[0])) / d[i]; w0 = 1 - w1 - w2
        m = (w0 >= -.02) & (w1 >= -.02) & (w2 >= -.02)
        if m.any():
            tid[y0:y1, x0:x1][m] = i; bc[y0:y1, x0:x1][m] = np.stack([w0, w1, w2], -1)[m]
    return tid, bc

def bvh_ao(V, T, P, N, rays=40, dist=.22, seed=1):
    from mathutils.bvhtree import BVHTree
    from mathutils import Vector
    bv = BVHTree.FromPolygons(V.tolist(), T.tolist()); g = np.random.default_rng(seed)
    u = g.random((rays, 2)); r = np.sqrt((np.arange(rays) + u[:, 0]) / rays); ph = np.arange(rays) * 2.39996 + u[:, 1] * .3; L = np.stack([r * np.cos(ph), r * np.sin(ph), np.sqrt(1 - r * r)], 1)
    a = unit(np.cross(N, [.3, .9, .28])); b = np.cross(N, a); out = np.zeros(len(P)); rc = bv.ray_cast
    O_ = P + N * .0018; D = np.einsum('rk,ikj->irj', L, np.stack([a, b, N], 1))
    for i in range(len(P)):
        o = Vector(O_[i]); s = 0
        for d in D[i]:
            h = rc(o, Vector(d), dist)[3]
            if h is not None: s += 1 - (h / dist) ** .8
        out[i] = 1 - s / rays
    return out

def bake(bs, res, allV, allT, name, outdir, aores=None):
    uv = np.concatenate([b.uv for b in bs]); off = np.cumsum([0] + [len(b.t) for b in bs]); voff = np.cumsum([0] + [len(b.v) for b in bs]); t0 = time.time()
    # mikktspace frames on the model-space mesh
    V = np.concatenate([b.v for b in bs]); N = np.concatenate([b.n for b in bs]); T = np.concatenate([b.t + voff[i] for i, b in enumerate(bs)])
    me = tri_mesh('tb', V, T); l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', uv.astype('f').ravel()); me.shade_smooth(); me.normals_split_custom_set_from_vertices(N.tolist()); me.calc_tangents()
    TG = arr(me.loops, 'tangent', 3).reshape(-1, 3, 3); BS = arr(me.loops, 'bitangent_sign', 1).reshape(-1, 3); LN = arr(me.loops, 'normal', 3).reshape(-1, 3, 3); bpy.data.meshes.remove(me)
    tid, bc = raster(uv, res); yy, xx = np.nonzero(tid >= 0); ti = tid[yy, xx]; w = bc[yy, xx]; w = np.clip(w, 0, 1); w /= w.sum(1, keepdims=True)
    col = np.zeros((len(ti), 3), F); smo = np.zeros(len(ti), F); met = np.zeros(len(ti), F); nrm = np.zeros((len(ti), 3), F); nrm[:, 2] = 1; pid = np.searchsorted(off, ti, 'right') - 1; bmask = np.zeros(len(ti), F)
    P = np.einsum('ij,ijk->ik', w, V[T[ti]]).astype(F); Nw = np.einsum('ij,ijk->ik', w, LN[ti]); Tw = np.einsum('ij,ijk->ik', w, TG[ti]); s = BS[ti][:, 0]
    for i, b in enumerate(bs):
        m = np.nonzero(pid == i)[0]; Q = b.P
        if not len(m): continue
        p = P[m]; f = Q.f; disp = Q.disp
        g = f if disp is None else (lambda x, f=f, disp=disp: f(x) - disp(x))
        p = project(f, p, 1, .006, Q.eps)
        gn = unit(grad(g, p, Q.eps)).astype(F); nn = unit(Nw[m]); tt = unit(Tw[m] - nn * np.einsum('ij,ij->i', Tw[m], nn)[:, None]); bb = np.cross(nn, tt) * s[m][:, None]
        t3 = np.stack([np.einsum('ij,ij->i', gn, x) for x in (tt, bb, nn)], 1); t3[:, 2] = np.maximum(t3[:, 2], .15); nrm[m] = unit(t3)
        ch = lambda h: np.concatenate([np.asarray(h(p[j:j + 100000], gn[j:j + 100000])) for j in range(0, len(p), 100000)])
        col[m] = ch(Q.color); smo[m] = ch(Q.smooth) if callable(Q.smooth) else Q.smooth; met[m] = ch(Q.metal) if callable(Q.metal) else Q.metal
        if disp is not None:
            h = chunked(disp, p); bmask[m] = np.clip(h / .0012, -1, 1)
    print(f'  texels {len(ti)} eval {time.time() - t0:.0f}s', flush=True)
    # ambient occlusion on a coarse subset of texels, spread inside islands
    ar = aores or 288; st = max(1, res // ar); sel = (yy % st == 0) & (xx % st == 0); PP = np.concatenate([b.pos for b in bs]); NN = np.concatenate([b.nn for b in bs])
    ap = np.einsum('ij,ijk->ik', w[sel], PP[T[ti[sel]]]); an = unit(np.einsum('ij,ijk->ik', w[sel], NN[T[ti[sel]]])); ao = bvh_ao(allV, allT, ap, an)
    g = np.zeros((res // st,) * 2); k = np.zeros_like(g); g[yy[sel] // st, xx[sel] // st] = ao; k[yy[sel] // st, xx[sel] // st] = 1; g = ndimage.gaussian_filter(g, .8); k = ndimage.gaussian_filter(k, .8)
    G = ndimage.zoom(g, st, order=1, grid_mode=True, mode='nearest'); K = ndimage.zoom(k, st, order=1, grid_mode=True, mode='nearest'); aot = np.clip(G[yy, xx] / np.maximum(K[yy, xx], 1e-3), 0, 1)
    aot = np.where(K[yy, xx] < .02, .8, aot); aot = np.clip(aot * (1 + .10 * np.minimum(bmask, 0)), 0, 1)
    col = np.clip(col * (.60 + .40 * aot ** .9)[:, None] * (1 + .10 * bmask)[:, None], 0, 1)
    print(f'  ao {time.time() - t0:.0f}s', flush=True)
    from PIL import Image
    ix = ndimage.distance_transform_edt(tid < 0, return_distances=False, return_indices=True)
    def save(tag, chans, bg):
        im = np.zeros((res, res, chans.shape[1]), F); im[:] = bg; im[yy, xx] = chans; im = im[ix[0], ix[1]]
        Image.fromarray((np.clip(im[::-1], 0, 1) * 255 + .5).astype('u1')).save(f'{outdir}/T_{name}_{tag}.png', optimize=True)
    save('BC', col, 0); save('N', nrm * .5 + .5, (.5, .5, 1)); save('MOS', np.stack([met, aot, np.zeros_like(met), smo], 1), 0)
    return dict(BC=f'T_{name}_BC.png', N=f'T_{name}_N.png', MOS=f'T_{name}_MOS.png')

# ---------------------------------------------------------------- objects
ROT = np.array([[1, 0, 0], [0, 0, 1], [0, -1, 0]], float)      # Blender world -> FBX/Unity-style data axes (y up, +z forward)
def armature(B, name='HumanRig'):
    """armature whose DATA is y-up / +z-forward, object rotated +90 X: after axis conversion the exported node has zero rotation."""
    ar = bpy.data.armatures.new(name); o = obj(name, ar); activate(o); bpy.ops.object.mode_set(mode='EDIT')
    for n, (p, h, t) in B.items():
        e = ar.edit_bones.new(n); e.head = ROT @ h; e.tail = ROT @ t; e.roll = 0
        if p: e.parent = ar.edit_bones[p]
        e.use_deform = not n.startswith('Prop')
    bpy.ops.object.mode_set(mode='OBJECT'); o.rotation_euler = (np.pi / 2, 0, 0); return o

def material(name, tex, texdir, tint=None):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name); m.use_nodes = True; return m

def assemble(char, bs, B, M, arm, shapes=None, prefix=None):
    """one mesh object per part.obj, T-pose rest, weights, vertex AO, custom normals, shape keys"""
    names = [n for n in B if not n.startswith('Prop')]; groups = {}
    for b in bs: groups.setdefault(b.P.obj, []).append(b)
    out = []
    allV = np.concatenate([b.pos for b in bs]); off = np.cumsum([0] + [len(b.pos) for b in bs]); allT = np.concatenate([b.t + off[i] for i, b in enumerate(bs)])
    for g, L in groups.items():
        voff = np.cumsum([0] + [len(b.v) for b in L]); pos = np.concatenate([b.pos for b in L]); nn = np.concatenate([b.nn for b in L]); T = np.concatenate([b.t + voff[i] for i, b in enumerate(L)]); uv = np.concatenate([b.uv for b in L])
        X = np.concatenate([skel.top4(b.W, names) for b in L]); G = skel.matrices(B, M, X, names); Gi = np.linalg.inv(G)
        vt = np.einsum('ijk,ik->ij', Gi[:, :3, :3], pos) + Gi[:, :3, 3]; nt = unit(np.einsum('ijk,ik->ij', Gi[:, :3, :3], nn))
        me = tri_mesh(f'{char}_{g}', vt @ ROT.T, T); o = obj(f'{char}_{g}', me); me.shade_smooth(); l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', uv.astype('f').ravel())
        ao = bvh_ao(allV, allT, pos, nn, 32); c = me.color_attributes.new('Col', 'BYTE_COLOR', 'POINT'); c.data.foreach_set('color_srgb', np.concatenate([np.repeat(ao[:, None], 3, 1), np.ones((len(ao), 1))], 1).astype('f').ravel())
        mats = []
        for i, b in enumerate(L):
            if b.P.mat not in mats: mats.append(b.P.mat); me.materials.append(material(b.P.mat, None, None))
        me.polygons.foreach_set('material_index', np.concatenate([np.full(len(b.t), mats.index(b.P.mat), 'i') for b in L]))
        for i, n in enumerate(names):
            w = X[:, i]; ii = np.nonzero(w > 0)[0]
            if not len(ii): continue
            vg = o.vertex_groups.new(name=n); q = np.round(w[ii] * 255).astype(int)
            for x in np.unique(q):
                if x: vg.add(ii[q == x].tolist(), x / 255, 'REPLACE')
        me.normals_split_custom_set_from_vertices((nt @ ROT.T).tolist())
        if shapes and any(b.P.rig is not None for b in L):
            o.shape_key_add(name='Basis', from_mix=False)
            for sn, a in shapes.items():
                k = o.shape_key_add(name=sn, from_mix=False); d = np.concatenate([(b.P.rig(b.v, b.P.rigk, **a) - b.P.rig(b.v, b.P.rigk)) if b.P.rig is not None else np.zeros_like(b.v) for b in L])
                k.data.foreach_set('co', ((vt + d) @ ROT.T).astype('f').ravel())
        o.parent = arm; md = o.modifiers.new('Armature', 'ARMATURE'); md.object = arm; out.append(o)
    return out

def export_fbx(path, objs, anim=False, f0=0, f1=0):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH'}, axis_forward='-Z', axis_up='Y', global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL',
        bake_space_transform=False, use_mesh_modifiers=False, mesh_smooth_type='OFF', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', use_armature_deform_only=False, colors_type='SRGB',
        bake_anim=anim, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=True, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, path_mode='STRIP')
