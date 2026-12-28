"""Clothes: CC0 MakeHuman patterns fitted to the body, draped with a cloth simulation, the folds baked onto a light mesh, fabric, seams and wear painted on top."""
import numpy as np, glob, os, hashlib, json, time
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
from scipy.sparse.csgraph import connected_components
import mh, forge as fg
from forge import lin, srgb, lum, smooth, unit, noise
class G: pass
def comps(f, n): e, _, _ = fg.edges(f); return connected_components(sparse.coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n, n)), directed=False)[1]
def load(src, v, Wb, pick=None):
    "pick: function(component mean position, component vertices) -> bool"
    d = mh.PACK + '/' + src; c = mh.clo(glob.glob(d + '/*.mhclo')[0]); p = mh.fit(c, v); f, ft = c.f, c.ft
    if pick:
        l = comps(f, len(p)); ok = [i for i in np.unique(l[f[:, 0]]) if pick(p[l == i].mean(0), p[l == i])]; m = np.isin(l[f[:, 0]], ok); f, ft = f[m], ft[m]
    w = np.clip(c.w, 0, None); w /= w.sum(1, keepdims=True); W = np.einsum('ij,ijk->ik', w, Wb[c.i]); uv = np.where(ft[..., None] >= 0, c.vt[np.maximum(ft, 0)], 0); g = G(); g.f, u, g.v = fg.compact(f, p); g.W = W[u]; g.dele = np.array(sorted(k for k in c.dele if k < len(v)), int); g.dir = d
    m = g.f >= 0; lo, hi = uv[m].min(0), uv[m].max(0)
    if lo.min() < -.02 or hi.max() > 1.02: uv = uv - np.floor(uv.min(1).min(0)); uv = uv / max(1, uv[m].max())
    g.uv = uv; g.src = [a for a in sorted(glob.glob(d + '/*')) if a.lower().endswith(('png', 'jpg')) and not any(q in a.lower() for q in ('norm', '_ao', 'spec', 'bump', 'rough', 'height', 'thumb', 'nrm'))]; g.nsrc = [a for a in sorted(glob.glob(d + '/*')) if any(q in a.lower() for q in ('norm', 'nrm')) and a.lower().endswith(('png', 'jpg'))]; return g
def loops(v, f, big=.12):
    "open edges, named by where they sit"
    out = {}
    for L in fg.boundary(f):
        p = v[L]; ln = np.linalg.norm(p - np.roll(p, 1, 0), axis=1).sum(); c = p.mean(0)
        if ln < big: continue
        out.setdefault('all', []).append(L); out.setdefault('_', []).append((c, ln, L))
    return out
REF = [-.8185, 1.7587]      # floor and height of the person being dressed; the limits below are for an adult of 1.76 m
def classify(items, v):
    top = max((c[2] for c, _, _ in items), default=0); names = {}
    for c, ln, L in items:
        k = 1.7587 / REF[1]; c = np.array([c[0] * k, c[1] * k, (c[2] - REF[0]) * k - .8185])
        if abs(c[0]) > .26 and c[2] > -.05: n = 'cuff'
        elif abs(c[0]) > .05 and c[2] < 0: n = 'ankle'
        elif c[2] > .42: n = 'neck'
        elif abs(c[0]) > .09 and c[2] > .2: n = 'cuff'
        else: n = 'hem'
        names.setdefault(n, []).append(L)
    return names
def drape(g, body, levels=2, ease=.06, inflate=.006, pins=None, hold=0., frames=26, key='', pre=None, post=None, gap=.003, relax=0, **kw):
    """body = [(v, tris)] of everything below. pins = {loop name: strength}. result on g.hi (f, uv, v), g.sub"""
    n0 = fg.normals(g.v, g.f); v0 = g.v.copy()
    if pre: v0 = pre(v0, g)
    s = fg.subdivide(g.f, len(g.v), g.uv, levels); q = s.S @ (v0 + n0 * inflate); names = classify(loops(q, s.f).get('_', []), q); g.loops = names; pin = np.full(len(q), hold, float)
    for n, L in names.items():
        k = (pins or {}).get(n, (.6, .05)); k, reach = k if isinstance(k, tuple) else (k, .045)
        if k: d = cKDTree(q[np.concatenate(L)]).query(q)[0]; pin = np.maximum(pin, k * (1 - smooth(.1 * reach, reach, d)))
    if ease is not None:
        h = hashlib.md5(b''.join([np.round(q, 5).tobytes(), np.round(pin, 3).tobytes()] + [np.round(b, 4).tobytes() for b, _ in body] + [json.dumps([ease, frames, gap, sorted(kw.items())]).encode()])).hexdigest()[:16]; c = mh.CACHE + f'/drape_{h}.npy'
        if os.path.exists(c): r = np.load(c)
        else: r = fg.cloth(q, s.f, body, pin, ease=ease, frames=frames, gap=gap, **kw); np.save(c, r)
    else: r = q
    if relax: r = fg.lap(r, s.f, relax, .5)
    for bv, bt in body[-2:]: r = fg.outside(r, fg.bvh(bv, bt), gap * .8, .03)
    if post: r = post(r, g)
    g.sub, g.hi = s, r; return g
def hem(v, f, uv, W, N, depth=.022, thick=.0035, minlen=.12):
    "fold the open edges inwards, so cloth has an edge with thickness and no see-through rim"
    n = fg.normals(v, f); e, fi, ci = fg.edges(f); key = {(int(a), int(b)): (int(i), int(c)) for (a, b), i, c in zip(e, fi, ci)}; V, F_, U, WW, NN = [v], [f], [uv], [W], [N]; nv = len(v)
    for L in fg.boundary(f):
        p = v[L]
        if np.linalg.norm(p - np.roll(p, 1, 0), axis=1).sum() < minlen or len(L) < 5: continue
        m = len(L); inw = np.zeros((m, 3)); uu = np.zeros((m, 2)); ui = np.zeros((m, 2)); A = []
        for j in range(m):
            a, b = int(L[j]), int(L[(j + 1) % m]); k = key.get((a, b))
            if k is None: A = None; break
            i, c = k; kk = int((f[i] >= 0).sum()); A.append((uv[i, c], uv[i, (c + 1) % kk], uv[i, :kk].mean(0))); cen = v[f[i, :kk]].mean(0); inw[j] = cen - (v[a] + v[b]) / 2
        if A is None: continue
        inw = (inw + np.roll(inw, 1, 0)) / 2; t = unit(np.roll(p, -1, 0) - np.roll(p, 1, 0)); inw = unit(inw - t * fg.dot(inw, t)[:, None]); r1 = p - n[L] * thick; r2 = r1 + inw * depth - n[L] * thick * .3; V += [r1, r2]; WW += [W[L], W[L]]; NN += [unit(-inw - n[L] * .4), -n[L]]; q = np.arange(m); nx = (q + 1) % m; a1, a2 = nv + q, nv + m + q
        F_ += [np.stack([L[nx], L[q], a1[q], a1[nx]], 1), np.stack([a1[nx], a1[q], a2[q], a2[nx]], 1)]
        for lay in (0, 1):
            u4 = []
            for ua, ub, uc in A: s0, s1 = (.05, .10) if lay == 0 else (.10, .8); u4.append([ub + (uc - ub) * (0 if lay == 0 else .1), ua + (uc - ua) * (0 if lay == 0 else .1), ua + (uc - ua) * s1, ub + (uc - ub) * s1])
            U.append(np.array(u4))
        nv += 2 * m
    return np.vstack(V), np.vstack(F_), np.concatenate(U), np.vstack(WW), np.vstack(NN)
def decimate(v, f, uv, W, target, keep=None):
    "quads -> triangles, uv kept"
    import bpy
    t, p, c = fg.tris(f)
    if len(t) <= target: return v, f, uv, W
    me = bpy.data.meshes.new('d'); me.from_pydata(v.tolist(), [], t.tolist()); l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', uv[p[:, None], c].astype('f').ravel()); o = bpy.data.objects.new('d', me); bpy.context.scene.collection.objects.link(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = target / len(t); m.use_collapse_triangulate = True; m.delimit = {'UV'}
    if keep is not None:
        g = o.vertex_groups.new(name='k'); q = np.round(np.clip(keep, .02, 1) * 20).astype(int)
        for x in np.unique(q): g.add(np.nonzero(q == x)[0].tolist(), x / 20, 'REPLACE')
        m.vertex_group = 'k'; m.vertex_group_factor = 1; m.invert_vertex_group = True
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data; e.calc_loop_triangles(); V = np.empty(len(e.vertices) * 3, 'f'); e.vertices.foreach_get('co', V); V = V.reshape(-1, 3).astype(float); T = np.empty(len(e.loop_triangles) * 3, 'i'); e.loop_triangles.foreach_get('vertices', T); L = np.empty(len(e.loop_triangles) * 3, 'i'); e.loop_triangles.foreach_get('loops', L); UU = np.empty(len(e.loops) * 2, 'f'); e.uv_layers[0].uv.foreach_get('vector', UU); UU = UU.reshape(-1, 2)[L].reshape(-1, 3, 2).astype(float); bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    d, i = cKDTree(v).query(V, k=4); w = 1 / (d + 1e-5) ** 2; w /= w.sum(1, keepdims=True); W2 = np.einsum('ij,ijk->ik', w, W[i]); T = T.reshape(-1, 3); return V, np.c_[T, -np.ones(len(T), int)], np.concatenate([UU, np.zeros((len(T), 1, 2))], 1), W2

def pack(g, w, h, keep=None, pad=5):
    "lay the pattern pieces of a finished garment closer together (no turning, so the relief stays right): w, h = texels to fill. keep = faces of the light mesh that matter"
    uv, f = g.low['uv'], g.low['f']; ok = np.ones(len(f), bool) if keep is None else keep; q = (uv[ok] * 4096).round().astype(int); k = f[ok] >= 0; idx = np.nonzero(k); pt = q[idx]; _, inv = np.unique(pt[:, 0] * 10007 + pt[:, 1], return_inverse=True); n = inv.max() + 1; ids = np.full(k.shape, -1); ids[idx] = inv; a = ids[:, [0]].repeat(3, 1).ravel(); b = ids[:, 1:].ravel(); m = b >= 0; lab = connected_components(sparse.coo_matrix((np.ones(m.sum()), (a[m], b[m])), (n, n)), directed=False)[1]; fl = lab[ids[:, 0]]; R = g.img['BC'].shape[0]; box = []
    for i in range(fl.max() + 1): u = uv[ok][fl == i][k[fl == i]]; box.append([*u.min(0), *u.max(0)])
    # pieces that lie inside each other (folded hems, pocket linings) stay together
    box = np.array(box); grp = np.arange(len(box)); ch = True
    while ch:
        ch = False
        for i in range(len(box)):
            for j in range(i):
                if grp[i] == grp[j]: continue
                A, B = box[grp == grp[i]], box[grp == grp[j]]; A, B = np.r_[A[:, :2].min(0), A[:, 2:].max(0)], np.r_[B[:, :2].min(0), B[:, 2:].max(0)]; ov = np.minimum(A[2:], B[2:]) - np.maximum(A[:2], B[:2])
                if (ov > .002).all(): grp[grp == grp[i]] = grp[j]; ch = True
    G_ = np.unique(grp); bb = np.array([[*box[grp == i][:, :2].min(0), *box[grp == i][:, 2:].max(0)] for i in G_]); wh = bb[:, 2:] - bb[:, :2]; od = np.argsort(-wh[:, 1]); best = None
    for sc in np.linspace(3.0, .2, 141):      # largest scale at which the shelves fit; sc = target texels per source texel
        x = y = 0; row = 0; pos = {}; good = True
        for i in od:
            a_, b_ = wh[i] * R * sc + 2 * pad
            if a_ > w: good = False; break
            if x + a_ > w: x = 0; y += row; row = 0
            pos[i] = (x, y); x += a_; row = max(row, b_)
            if y + b_ > h: good = False; break
        if good: best = (sc, pos); break
    sc, pos = best; out = {k_: np.zeros((h, w, a_.shape[2]), 'f') for k_, a_ in g.img.items()}; un = np.zeros_like(uv); gi = np.searchsorted(G_, grp)[fl]; un_ = np.zeros_like(uv[ok])
    for i, (x, y) in pos.items():
        x0, y0 = int(x), int(y); b = bb[i]; pw, ph = int(wh[i, 0] * R * sc) + 2 * pad, int(wh[i, 1] * R * sc) + 2 * pad; pw, ph = min(pw, w - x0), min(ph, h - y0); yy, xx = np.mgrid[0:ph, 0:pw]; sy, sx = b[1] * R + (yy + .5 - pad) / sc - .5, b[0] * R + (xx + .5 - pad) / sc - .5
        for k_, a_ in g.img.items():
            src = ndimage.gaussian_filter(a_, (.35 / sc, .35 / sc, 0)) if sc < .8 else a_
            for c_ in range(a_.shape[2]): out[k_][y0:y0 + ph, x0:x0 + pw, c_] = ndimage.map_coordinates(src[..., c_], [sy, sx], order=1, mode='nearest')
        m = gi == i; un_[m] = ((uv[ok][m] - b[:2]) * R * sc + pad + [x0, y0]) / [w, h]
    un[ok] = un_; g.low['uv'] = np.clip(un, .0005, .9995); g.img = out; print('  packed, scale %.2f' % sc); return g
class Look:
    "what a painter function can ask about the cloth, per texel (row 0 = v 0)"
    def __init__(s, g, res, trees, name=''):
        s.g = g; s.res = res; f, uv, v = g.sub.f, g.sub.uv, g.hi; s.T = fg.Tex(f, uv, res, v=v); n = fg.normals(v, f); s.nv = n; s.P = s.T.at(v); s.N = unit(s.T.at(n)); s.mpp = s.T.scale(v); up = g.sub.last; n1 = up.shape[1]; a = fg.ao(v[:n1], n[:n1], trees + [fg.bvh(v, fg.tris(f)[0])], 24, .14); s.aov = a; s.AO = np.clip(s.T.at(up @ a)[..., 0], 0, 1); s.AO = ndimage.gaussian_filter(s.AO, 1.2)
        q = fg.lap(v, f, 3, .5); c = fg.dot(v - q, n); c = fg.lap(c[:, None], f, 1)[:, 0]; s.CV = np.clip(s.T.at(c / (np.std(c) * 2 + 1e-9))[..., 0], -1.5, 1.5); s.seam = s.T.edge(60) * s.mpp; s.g_ = np.random.default_rng(len(name) + 11); s._l = {}
        s.src = fg.load(g.src[0], res)[..., :3] if g.src else None
        z = lambda sz, sd, o=3: s.T.fill(noise(res, res, sz / s.mpp, sd, o)); s.nz = z
    def loop(s, name):
        "distance (m) to the open edge(s) and arc length along them"
        if name not in s._l:
            pts, ar = [], []
            for L in s.g.loops.get(name, []):
                p = s.g.hi[L]; q = np.vstack([p, p[:1]]); d = np.linalg.norm(np.diff(q, axis=0), axis=1); a = np.r_[0, np.cumsum(d)]; t = np.linspace(0, a[-1], max(int(a[-1] / .0008), 8)); pts.append(np.stack([np.interp(t, a, q[:, i]) for i in range(3)], 1)); ar.append(t)
            if not pts: s._l[name] = (np.full((s.res, s.res), 9.), np.zeros((s.res, s.res)))
            else:
                m = s.T.mask; d, i = cKDTree(np.vstack(pts)).query(s.P[m], workers=1); A = np.zeros((s.res, s.res)); D = np.full((s.res, s.res), 9.); A[m] = np.concatenate(ar)[i]; D[m] = d; s._l[name] = (s.T.fill(D[..., None])[..., 0], s.T.fill(A[..., None])[..., 0])
        return s._l[name]
def stitch(d, along, at, mpp, w=.0009, period=.0045): "a row of stitches at distance `at` from a line"; return np.exp(-((d - at) / max(w, mpp * .7)) ** 2) * (.35 + .65 * smooth(-.2, .3, np.sin(along * 2 * np.pi / max(period, 3.2 * mpp))))
def weave(L, kind, k=1.0):
    "small fabric relief (metres), its period never under three texels"
    p = max(.0022, 3.2 * L.mpp); yy, xx = np.mgrid[0:L.res, 0:L.res] * L.mpp; tw = 2 * np.pi / p
    if kind == 'twill': return .00016 * k * np.sin((xx + yy) * tw * .75) * (.8 + .2 * np.sin(xx * tw))
    if kind == 'knit': r = 2 * np.pi / max(.0034, 4 * L.mpp); return .00030 * k * (np.abs(np.sin(xx * r * .5)) ** .7 * (.75 + .25 * np.sin(yy * r + 1.6 * np.abs(np.sin(xx * r * .5)))))
    if kind == 'plain': return .00010 * k * (np.sin(xx * tw) * np.sin(yy * tw))
    if kind == 'fleece': return .00016 * k * L.nz(.003, 3, 2) + .00008 * k * np.sin(xx * tw * .8) * (.6 + .4 * np.sin(yy * tw * .5))
    if kind == 'leather': n = L.nz(.004, 5, 2); return .00012 * k * np.abs(n)
    if kind == 'nylon': return .00004 * k * np.sin(xx * tw) + .00025 * k * L.nz(.014, 9, 2)
    return np.zeros((L.res, L.res))
def cloth_look(L, col, kind='plain', rough=.88, rib=(), hemline=None, fade=.35, dirt=.15, src=0., srcsat=1., seams=True, wk=1.0, seamcol=None, pattern=None, sheen=0, rib_w=.045, hem_w=.022, extra=None, metal=None):
    """generic cloth: colour with slow drift, worn ridges, dirt in the folds, seams at the pattern borders, ribbed or stitched hems.
    src = how much of the pattern's own painted detail (CC0 texture) is used, srcsat = how much of its hue"""
    c = np.broadcast_to(lin(np.array(col)), (L.res, L.res, 3)).copy(); h = weave(L, kind, wk)
    if src and L.src is not None:
        s = lin(L.src); m = L.T.mask; y = lum(s); med = np.median(y[m]) + 1e-4; d = np.clip(y / med, .12, 3.) ** src; c = c * d[..., None]
        if srcsat: hue = s / np.maximum(y[..., None], 1e-4); hm = np.median(hue[m], 0); c = c * np.clip(hue / hm, .5, 2) ** (src * srcsat)
        ys = srgb(y); h = h + (ndimage.gaussian_filter(ys, 1.0) - ndimage.gaussian_filter(ys, 9)) * .0022 * src
    if pattern: c, h = pattern(L, c, h)
    n1, n2 = L.nz(.16, 21), L.nz(.018, 22); c = c * (1 + .05 * n1 + .025 * n2)[..., None]; r = np.full((L.res, L.res), rough) + .02 * n2; ribs = np.zeros((L.res, L.res))
    for nm in rib:
        d, a = L.loop(nm); w = rib_w * (1.15 if nm == 'hem' else .55 if nm == 'neck' else 1); k = smooth(w + .001, w - .002, d); per = max(.0052, 4.5 * L.mpp); h = h * (1 - k) + k * .0011 * np.abs(np.sin(a * np.pi / per)); c = c * (1 - .10 * k * (1 - np.abs(np.sin(a * np.pi / per))))[..., None]; e = np.exp(-((d - w) / .0022) ** 2); h = h - .0012 * e; c = c * (1 - .28 * e)[..., None]; ribs = np.maximum(ribs, k)
    for nm in (hemline or ()):
        d, a = L.loop(nm); st = stitch(d, a, hem_w, L.mpp) + stitch(d, a, hem_w - .006, L.mpp); h = h + .0005 * smooth(hem_w + .003, hem_w - .001, d) - .0004 * np.clip(st, 0, 1); sc = lin(np.array(seamcol)) if seamcol else None; c = c * (1 - .30 * np.clip(st, 0, 1))[..., None] if sc is None else c * (1 - .7 * np.clip(st, 0, 1))[..., None] + sc * .7 * np.clip(st, 0, 1)[..., None]
        wr = smooth(.006, 0, d) * (.6 + .4 * n2); c = c * (1 + fade * .8 * wr)[..., None]
    if seams:
        s = L.seam * (1 - ribs) + 9 * ribs; g = np.exp(-(s / .0016) ** 2); h = h - .0011 * g + .00035 * np.exp(-((s - .005) / .003) ** 2); c = c * (1 - .30 * g)[..., None]; yy, xx = np.mgrid[0:L.res, 0:L.res] * L.mpp; st = stitch(s, xx + yy, .0065, L.mpp); h = h - .00028 * st; c = c * (1 - .16 * st)[..., None]
    if extra: c, h, r = extra(L, c, h, r)
    w = np.clip(L.CV, 0, 1) * fade; m = lum(c)[..., None]; c = c + (m * .45 + c * .55) * 1.0 * (w * (.7 + .3 * n2))[..., None] * .55; f = np.clip(-L.CV, 0, 1) * dirt + dirt * .5 * smooth(.2, 1.2, n1); c = c * (1 - f[..., None] * np.array([.75, .85, 1.0])); c = c * (.55 + .45 * L.AO ** 1.1)[..., None]
    return np.clip(c, 0, 1), h, np.clip(1 - r, .02, .97), metal
def finish(g, L, out, low_level, tri_target=None, hems=True, nk=1.0):
    "images + light mesh"
    c, h, smo, met = out; hiN = L.N; dn = fg.height_normal(ndimage.gaussian_filter(h.astype('f'), .6), L.mpp, nk); st = [g.sub]; f, uv, n, S0 = g.f, g.uv, len(g.v), sparse.identity(len(g.v), format='csr')
    if low_level: s = fg.subdivide(g.f, len(g.v), g.uv, low_level); f, uv, S0 = s.f, s.uv, s.S
    v = g.hi[:S0.shape[0]]; W = np.asarray(S0 @ fg.lap(g.W, g.f, 6, .5)); W /= W.sum(1, keepdims=True)
    if tri_target: v, f, uv, W = decimate(v, f, uv, W, tri_target)
    # normals of the light mesh follow the draped surface a little, the rest is in the map
    nl = fg.normals(v, f); tn = fg.bake_normal((v, f, uv, nl), hiN); tn = fg.blend_n(tn, dn)
    if hems: v, f, uv, W, nl = hem(v, f, uv, W, nl)
    g.low = dict(v=v, f=f, uv=np.clip(uv, .0005, .9995), W=W, n=nl); g.img = {k: L.T.fill(a) for k, a in dict(BC=srgb(c), N=tn, MOS=np.stack([np.broadcast_to(met if met is not None else 0., c.shape[:2]), .6 + .4 * np.clip(L.AO, 0, 1), np.zeros(c.shape[:2]), smo], -1)).items()}; g.img['BC'] = getattr(L, 'plain', lambda im: im)(g.img['BC']); return g
