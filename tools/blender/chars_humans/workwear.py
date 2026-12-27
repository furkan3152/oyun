"""What a man of twenty-nine wears to work, sewn by hand: a hood that lies in folds behind the neck, its two cords, and the front bands, collar and flaps of a canvas jacket.
Everything here is laid over the draped garments of garment.py; sheets are grids (columns along the seam, rows across), so every edge has a thickness and a stitch line at a known distance."""
import numpy as np, hashlib, json, os, time
from scipy import ndimage
from scipy.spatial import cKDTree
import mh, forge as fg, garment as gm, props as pr, export as ex
from forge import lin, srgb, lum, smooth, unit
from mathutils import Vector
CEN = np.array([0, -.030])      # middle of the neck, seen from above
def quads(n, m):
    i = np.arange(n * m).reshape(n, m); return np.stack([i[:-1, :-1], i[1:, :-1], i[1:, 1:], i[:-1, 1:]], -1).reshape(-1, 4)
def facing(v, f, ref):
    "turns the faces so that they look away from ref (one point per face or one for all)"
    n = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]); return f if fg.dot(n, v[f].mean(1) - ref).sum() > 0 else f[:, ::-1]
def cast(trees, o, d, far=2.):
    "nearest hit of a ray on several bodies"
    b = None
    for t in trees:
        h, _, _, k = t.ray_cast(Vector(o), Vector(d), far)
        if h is not None and (b is None or k < b[1]): b = (np.array(h), k)
    return None if b is None else b[0]
def resample(p, n):
    d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; t = np.linspace(0, d[-1], n); return np.stack([np.interp(t, d, p[:, i]) for i in range(p.shape[1])], 1), t
def soft(p, it, k=.5, ends=True):
    p = p.copy()
    for _ in range(it): q = p.copy(); q[1:-1] = p[1:-1] * (1 - k) + (p[:-2] + p[2:]) * .5 * k; p = q
    return p
def sim(v, f, body, pin, frames=40, stiff=14, bend=1.2, gap=.004, selfd=.0055, ease=.0, mass=.35, grav=1., air=2):
    "one sheet, may lie on itself"
    key = hashlib.md5(b''.join([np.round(v, 5).tobytes(), np.round(pin, 3).tobytes()] + [np.round(b, 4).tobytes() for b, _ in body] + [json.dumps([frames, stiff, bend, gap, selfd, ease, mass, grav, air]).encode()])).hexdigest()[:16]; c = mh.CACHE + f'/sheet_{key}.npy'
    if os.path.exists(c): return np.load(c)
    import bpy
    t0 = time.time(); sc = bpy.context.scene; o = fg.bmesh_obj('sheet', v, f); cols = []
    for bv, bt in body: q = fg.bmesh_obj('col', bv, bt); q.modifiers.new('c', 'COLLISION'); q.collision.thickness_outer = gap; q.collision.thickness_inner = .02; q.collision.cloth_friction = 12; cols.append(q)
    g = o.vertex_groups.new(name='pin'); q = np.round(np.clip(pin, 0, 1) * 20).astype(int)
    for x in np.unique(q):
        if x: g.add(np.nonzero(q == x)[0].tolist(), x / 20, 'REPLACE')
    m = o.modifiers.new('cl', 'CLOTH'); s = m.settings; s.quality = 8; s.mass = mass; s.tension_stiffness = s.compression_stiffness = stiff; s.shear_stiffness = stiff * .4; s.bending_model = 'ANGULAR'; s.bending_stiffness = bend; s.tension_damping = s.compression_damping = 10; s.shear_damping = 6; s.bending_damping = 1.; s.air_damping = air; s.vertex_group_mass = 'pin'; s.pin_stiffness = 1.; s.shrink_min = -ease; s.effector_weights.gravity = grav
    k = m.collision_settings; k.collision_quality = 4; k.distance_min = gap; k.use_self_collision = True; k.self_distance_min = selfd; m.point_cache.frame_start = 1; m.point_cache.frame_end = frames; sc.frame_start, sc.frame_end = 1, frames
    for i in range(1, frames + 1): sc.frame_set(i)
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); r = np.empty(len(v) * 3, 'f'); e.data.vertices.foreach_get('co', r); r = r.reshape(-1, 3).astype(float)
    for x in [o] + cols: d = x.data; bpy.data.objects.remove(x); bpy.data.meshes.remove(d)
    print(f'    sheet {len(v)} v {frames} f {time.time() - t0:.0f}s moved {np.linalg.norm(r - v, axis=1).mean() * 1000:.1f} mm', flush=True); np.save(c, r); return r
# ---------------------------------------------------------------- the hood
def hood_shape(neck, n=121, m=57, seed=4):
    "neck = open edge of the hoodie (points). A hood that has been thrown back: up along the neck, over in a soft roll, down on the back, round the bottom of the bag and up again to its open edge"
    p = neck - np.r_[CEN, 0]; a = np.degrees(np.arctan2(p[:, 0], -p[:, 1])) % 360; o = np.argsort(a); a, p = a[o], neck[o]; ph = np.linspace(5., 355., n); N = np.stack([np.interp(ph, np.r_[a[-1] - 360, a, a[0] + 360], np.r_[p[-1:, i], p[:, i], p[:1, i]]) for i in range(3)], 1); N = soft(N, 6)
    q = np.minimum(ph, 360 - ph); b = smooth(80, 160, q); s = smooth(8, 85, q); g = np.random.default_rng(seed); wob = lambda k: ndimage.gaussian_filter1d(g.standard_normal(n), k, mode='nearest') * np.sqrt(k) * 1.9
    h, ro, D, r2, U = .020 + .024 * s - .004 * b + .0035 * wob(9), .0065 + .0095 * s + .006 * b, .018 + .046 * s + .120 * b + .006 * wob(7), .005 + .009 * b, .004 + .016 * s + .135 * b + .006 * wob(8)
    d = np.stack([np.sin(np.radians(ph)), -np.cos(np.radians(ph))], 1); d[:, 0] *= 1 - .50 * b; d = unit(d); V = np.zeros((n, m, 3)); t = np.linspace(0, np.pi, 9)
    e_ = .22 + .78 * smooth(4, 30, q); h, D, U = h * (.75 + .25 * e_), D * e_, U * e_
    for i in range(n):
        A = [(-.001, -.008), (.004, h[i] * .5), (.011, h[i])]; c = .011 + ro[i]; A += [(c - ro[i] * np.cos(x), h[i] + ro[i] * np.sin(x)) for x in t[1:]]; e = c + ro[i] + .022 * b[i]; A += [(e - .006 * b[i], h[i] - D[i] * .5), (e, h[i] - D[i])]; c = e + r2[i]; A += [(c - r2[i] * np.cos(x), h[i] - D[i] - r2[i] * np.sin(x)) for x in t[1:]]; A += [(c + r2[i] + .012 * b[i], h[i] - D[i] + U[i] * .5), (c + r2[i] + .004 * b[i], h[i] - D[i] + U[i])]
        r = resample(np.array(A), m)[0]; V[i, :, :2] = N[i, :2] + d[i] * r[:, :1]; V[i, :, 2] = N[i, 2] + r[:, 1]
    # cloth is never even: soft pleats that run with the roll
    x = np.linspace(0, 1, m); w = (wob(3)[:, None] * np.sin(x * np.pi) ** .7 * .0034 + ndimage.gaussian_filter(g.standard_normal((n, m)), (5, 7)) * .10 * np.sin(x * np.pi)) * (.35 + .65 * s[:, None]); V[..., :2] += d[:, None] * w[..., None]; V[..., 2] += .5 * w
    return V, ph
def sheet_uv(n, m, flip=False): u = np.stack(np.meshgrid(np.linspace(.002, .998, n), np.linspace(.004, .996, m), indexing='ij'), -1); return u.reshape(-1, 2)
def clear(V, trees, gap=.007, it=14, sig=(3.0, 2.2), hold=3):
    "moves a grid out of the bodies below it without crumpling: the way out is spread over the neighbours, so the sheet keeps its folds"
    n, m = V.shape[:2]; k = smooth(0, hold, np.arange(m))[None, :, None]; V = V.copy()
    for i in range(it):
        q = V.reshape(-1, 3)
        for t in trees: q = fg.outside(q, t, gap, .05)
        D = q.reshape(n, m, 3) - V; s = [ndimage.gaussian_filter(D[..., j], tuple(x * (1 - .6 * i / it) for x in sig), mode='nearest') for j in range(3)]; V = V + np.stack(s, -1) * 1.5 * k
    return V
def spread(g, u1, v1, w, h):
    "the used corner of a sheet's picture is laid over its whole place on the atlas"
    R = g.img['BC'].shape[0]; yy, xx = np.mgrid[0:h, 0:w]; sy, sx = (yy + .5) / h * v1 * R - .5, (xx + .5) / w * u1 * R - .5; ky, kx = v1 * R / h, u1 * R / w; out = {}
    for k, a in g.img.items(): q = ndimage.gaussian_filter(a, (.35 * ky if ky > 1.2 else 0, .35 * kx if kx > 1.2 else 0, 0)); out[k] = np.stack([ndimage.map_coordinates(q[..., c], [sy, sx], order=1, mode='nearest') for c in range(a.shape[2])], -1).astype('f')
    g.img = out; g.low['uv'] = np.clip(g.low['uv'] / [u1, v1], .0005, .9995)
def sew(P, V, look, rect, tris, res, name, W=None, mat='cloth', hem=(.012, .0042), ref=None, depth=True, trees=None, nk=1., edges=None):
    """a sheet becomes a garment like the draped ones: relief and folds go into the maps, the mesh is thinned out, open edges are folded in and keep their thickness.
    the picture is laid out in true proportion, so the weave has one size everywhere"""
    n, m = V.shape[:2]; v = V.reshape(-1, 3); f = quads(n, m); a = np.linalg.norm(np.diff(V, axis=0), axis=2).sum(0).mean(); b = np.linalg.norm(np.diff(V, axis=1), axis=2).sum(1).mean(); s = max(a, b); q = np.stack(np.meshgrid(np.linspace(0, a / s, n), np.linspace(0, b / s, m), indexing='ij'), -1).reshape(-1, 2) * .97 + .012; uv = q[f]
    fn = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]]); r = np.asarray(ref) if ref is not None else v.mean(0)
    if (fg.dot(fn, (r if r.ndim > 1 else r[None]) * 1.) if depth == 'dir' else fg.dot(fn, v[f].mean(1) - r)).sum() < 0: f, uv = f[:, ::-1], uv[:, ::-1]
    g = gm.G(); g.v, g.f, g.uv, g.hi, g.src, g.loops, g.dele = v, f, uv, v, None, dict(edges(v.reshape(n, m, 3)) if edges else {}), np.zeros(0, int); g.sub = fg.subdivide(f, len(v), uv, 0); g.W = pr.cloth_weights(P, v, 12) if W is None else W(v) if callable(W) else W
    L = gm.Look(g, res, (trees if trees is not None else P.trees) + [fg.bvh(P.v, P.bt)], name); L.grid = (n, m); L.UVg = L.T.at(np.stack([np.repeat(np.linspace(0, 1, n), m), np.tile(np.linspace(0, 1, m), n)], 1)); g.L = L; h0 = gm.hem; gm.hem = lambda v, f, uv, W, N, *_: h0(v, f, uv, W, N, *hem)
    try: gm.finish(g, L, look(L), 0, tris, bool(hem), nk)
    finally: gm.hem = h0
    R = P.c.get('cloth_res', 2048); spread(g, a / s * .97 + .024, b / s * .97 + .024, int(round((rect[2] - rect[0]) * R)), int(round((rect[3] - rect[1]) * R))); ao = np.clip(L.aov, 0, 1)[cKDTree(g.hi).query(g.low['v'])[1]]; p = ex.Piece(g.low['v'], g.low['f'], ex.rect_uv(g.low['uv'], rect), g.low['n'], g.low['W'], mat, ao, None, 'Body'); p.g = g; P.pieces.append(p); P.atl.setdefault('_' + mat, []).append((g.img, rect)); print(f'  {name} {len(fg.tris(p.f)[0])} tris', flush=True); return p
def rows(c, h, d, along, at, mpp, deep=.0006, dark=.32, w=.0010):
    "one line of sewing thread with the pucker it leaves in heavy cloth"
    s = np.clip(gm.stitch(d, along, at, mpp, w), 0, 1); k = np.exp(-((d - at) / .0028) ** 2); return c * (1 - dark * s - .10 * k)[..., None], h - deep * s - deep * .7 * k
# ---------------------------------------------------------------- the jacket's own parts
def front_edge(coat, n=64, z0=.012, z1=.634):
    "the open front of the coat, both sides: smooth lines of (x, y, z) from the hem to the collar"
    v, f = coat.g.hi, coat.g.sub.f; L = max(fg.boundary(f), key=len); p = v[L]; out = {}
    for s in (1, -1):
        q = p[(p[:, 0] * s > .06) & (p[:, 0] * s < .175) & (p[:, 1] < -.055) & (p[:, 2] > z0 - .02) & (p[:, 2] < z1 + .02)]; z = np.linspace(z0, z1, n); o = np.argsort(q[:, 2]); q = q[o]; B = np.abs(z[:, None] - q[None, :, 2]); w = np.exp(-(B / .014) ** 2) + 1e-9; w /= w.sum(1, keepdims=True); out[s] = np.c_[w @ q[:, 0], w @ q[:, 1], z]
    return out
def front_band(P, coat, s, E, width=.044, m=13, lift=.0032):
    "the doubled strip that carries the buttons: runs over the raw edge and round behind it"
    tr = [fg.bvh(coat.g.hi, fg.tris(coat.g.sub.f)[0])]; n = len(E); w = np.linspace(-.005, width, m); Y = np.full((n, m), np.nan)
    for i in range(n):
        for j in range(m):
            h = cast(tr, (E[i, 0] + s * w[j], -.40, E[i, 2]), (0, 1, 0), .5)
            if h is not None and abs(h[1] - E[i, 1]) < .06: Y[i, j] = h[1]
    for i in range(n):
        ok = np.isfinite(Y[i]) & (w > .008)
        if ok.sum() < 3: Y[i] = E[i, 1]; continue
        c = np.polyfit(w[ok], Y[i, ok], 1); r = np.polyval(c, w); Y[i] = np.where(ok, .5 * Y[i] + .5 * r, r); Y[i] = np.minimum(Y[i], np.where(np.isfinite(Y[i]), Y[i], r))
    Y = np.minimum(ndimage.gaussian_filter(Y, (2.2, 1.6), mode='nearest'), ndimage.gaussian_filter(ndimage.minimum_filter(Y, (3, 3), mode='nearest'), (1.2, 1.), mode='nearest') + .0015) - lift
    w = w[None] + .014 * smooth(.600, .632, E[:, 2])[:, None]; F = np.stack([E[:, None, 0] + s * w, Y, np.broadcast_to(E[:, None, 2], Y.shape)], -1); a = F[:, 0]; back = np.stack([a + [s * .016, .0105, 0], a + [s * .006, .0100, 0], a + [s * .0006, .0070, 0], a + [-s * .0006, .0035, 0]], 1); return np.concatenate([back, F], 1)
def duck_strip(col, lines, kind='twill', worn=.5):
    "canvas of a doubled part: stitched parallel to its edges, bald on the ridge"
    def look(L):
        def e(L, c, h, r):
            d = L.UVg[..., 1] * L.width; along = L.UVg[..., 0] * L.length; n = L.nz(.006, 41, 2)
            for at in lines: c, h = rows(c, h, d, along, at, L.mpp)
            e_ = np.minimum(np.abs(d - L.ridge), L.width - d) if L.ridge is not None else L.width - d; w = np.clip(smooth(.006, 0, e_) * (.55 + .5 * n), 0, 1) * worn; m = lum(c)[..., None]; c = c * (1 + .8 * w)[..., None] + m * .35 * w[..., None]; pk = .0009 * np.sin(along * 2 * np.pi / .021 + 2 * n) * np.exp(-(np.minimum.reduce([np.abs(d - a) for a in lines]) / .006) ** 2); return c, h + pk * .5, r
        return gm.cloth_look(L, col, kind, .90, seams=False, fade=.40, dirt=.24, wk=1.5, extra=e)
    return look
def measured(look, V, ridge=None):
    a = np.linalg.norm(np.diff(V, axis=0), axis=2).sum(0).mean(); b = np.linalg.norm(np.diff(V, axis=1), axis=2).sum(1).mean()
    def f(L): L.length, L.width, L.ridge = a, b, ridge; return look(L)
    return f
def neat_edges(v, g, reach=.034, it=26):
    "a coat's front and neck are cut and sewn: takes the ragged run out of its long open edge and calms the cloth beside it"
    v = v.copy(); f = g.sub.f if hasattr(g, 'sub') else fg.subdivide(g.f, len(g.v), g.uv, 2).f; L = max(fg.boundary(f), key=len); p = v[L]; q = p.copy()
    for _ in range(it): q = q * .5 + (np.roll(q, 1, 0) + np.roll(q, -1, 0)) * .25
    up = smooth(.0, .05, p[:, 2])[:, None]; D = (q - p) * up; d, i = cKDTree(p).query(v, k=6); w = 1 / (d + .003) ** 2; w /= w.sum(1, keepdims=True); k = smooth(reach, .004, d[:, 0]); v += np.einsum('ij,ijk->ik', w, D[i]) * k[:, None]; v[L] = p + D; e = np.zeros(len(v)); e[L] = 1; k = smooth(reach * 1.5, .012, d[:, 0]) * (1 - e) * smooth(.0, .05, v[:, 2]); return fg.lap(v, f, 14, .55 * k)
def collar_shape(coat, E, n=97, m=31, fall=.060, point=.024, on=()):
    "a shirt-like canvas collar: stands two fingers high, folds over and lies down on the shoulders; its points lie on the chest"
    tr = [fg.bvh(coat.g.hi, fg.tris(coat.g.sub.f)[0])]; v, f = coat.g.hi, coat.g.sub.f; L = max(fg.boundary(f), key=len); p = v[L]; q = p[(p[:, 2] > .600) & ((p[:, 1] > -.115) | (p[:, 2] > .62))]; a = np.degrees(np.arctan2(q[:, 0], -(q[:, 1] - .0))) % 360; o = np.argsort(a); a, q = a[o], q[o]; ph = np.linspace(a[0] + 2, a[-1] - 2, n); K = np.exp(-((ph[:, None] - a[None]) / 9.) ** 2) + 1e-12; K /= K.sum(1, keepdims=True); N = np.stack([K @ q[:, i] for i in range(3)], 1); at = lambda e: np.array([np.interp(.622, e[:, 2], e[:, i]) for i in range(3)]); N[0] = N[0] * .3 + at(E[1]) * .7; N[-1] = N[-1] * .3 + at(E[-1]) * .7; N = resample(soft(N, 4), n)[0]
    b = smooth(60, 150, np.minimum(ph, 360 - ph)); d = unit(N[:, :2] - [0, -.01]); t = np.linspace(0, np.pi, 8); u = np.linspace(0, 1, n); k = np.maximum(smooth(.30, .04, u), smooth(.70, .96, u)); T = unit(np.gradient(N, axis=0)); V = np.zeros((n, m, 3)); ro = .0055
    for i in range(n):
        sg = np.sign(N[i, 0]) or 1; st = .013 + .017 * b[i]; fl = fall + .012 * k[i]; out = unit(np.r_[d[i] * .42, -.91] * (1 - k[i]) + np.array([sg * .93, -.10, -.36]) * k[i]); up = unit(np.array([0, 0, 1.]) * (1 - .65 * k[i]) + np.r_[d[i], 0] * -.10 + np.array([0, -1., .2]) * .65 * k[i]); hd = unit(np.r_[d[i], 0] * (1 - k[i]) + np.array([sg, 0, 0]) * k[i]); A = [N[i] + hd * .006 - up * .024, N[i] + hd * .002 - up * .008, N[i] - hd * .003 + up * st * .4, N[i] - hd * .005 + up * st]; A += [N[i] - hd * .005 + hd * (ro - ro * np.cos(x)) + up * (st + ro * np.sin(x)) for x in t[1:]]; e = A[-1]; A += [e + out * fl * x for x in (.33, .66, 1.)]; r, l = resample(np.array(A), m); g = -T[i] if u[i] < .5 else T[i]; V[i] = r + (g * smooth(l[-1] - fl * .8, l[-1], l)[:, None]) * point * k[i] ** 3
    V = clear(V, tr, .0045, 8, (2.2, 1.6), 12); h = 15
    G = ndimage.gaussian_filter(V, (1.6, 1.2, 0), mode='nearest'); z = smooth(h - 5, h + 3, np.arange(m))[None, :, None]; V = V * (1 - z) + G * z; Y = V[..., 1].copy()      # then, on the chest, the cloth lies flat on the highest places below it
    for i in np.nonzero(k > .02)[0]:
        for j in range(h - 2, m):
            c = cast(tr + list(on), (V[i, j, 0], -.45, V[i, j, 2]), (0, 1, 0), .7)
            if c is not None: Y[i, j] = min(c[1], V[i, j, 1] + .03)
    for e in (slice(0, n // 2), slice(n // 2, n)): Y[e] = ndimage.gaussian_filter(ndimage.minimum_filter(Y[e], (5, 5), mode='nearest'), (2., 1.6), mode='nearest') - .0062
    V[..., 1] += (Y - V[..., 1]) * k[:, None] * smooth(h - 2, h + 6, np.arange(m))[None]; return V, N
def flap(coat, s, x0=.158, x1=.262, z=.500, h=.058, n=25, m=17, lift=.0045):
    "chest pocket flap with a blunt point in the middle"
    tr = [fg.bvh(coat.g.hi, fg.tris(coat.g.sub.f)[0])]; u = np.linspace(0, 1, n); X = s * (x0 + (x1 - x0) * u); lo = h * (1 + .20 * (1 - np.abs(u * 2 - 1))) ; Y = np.zeros((n, m)); Z = z - np.linspace(0, 1, m)[None] * lo[:, None] - .004 * u[:, None]; last = -.12
    for j in range(m):
        for i in range(n): c = cast(tr, (X[i], -.45, Z[i, j]), (0, 1, 0), .6); Y[i, j] = last = c[1] if c is not None and c[1] < .02 else last
    Y = np.minimum(ndimage.gaussian_filter(Y, 2.2, mode='nearest'), ndimage.gaussian_filter(ndimage.minimum_filter(Y, 3), 1.2) + .001) - lift * np.linspace(.45, 1.25, m)[None]; return np.stack([np.broadcast_to(X[:, None], Y.shape), Y, Z], -1)
def studs(P, tr, F, j=.52, col=(.36, .30, .22), rows_=(8, 21, 34, 47, 59)):
    "jacket buttons, dull brass"
    m = tr.patch(col, .50, .9, 'brush', 0, .35)
    for i in rows_:
        a = F[i, 4 + int(j * (F.shape[1] - 5))]; n = unit(np.cross(F[i + 1, 8] - F[i - 1, 8], F[i, 11] - F[i, 6])); n = n if n[1] < 0 else -n; v, f, uv = pr.lathe([(0, .0030), (.0045, .0031), (.0062, .0040), (.0080, .0036), (.0086, .0020), (.0084, -.0010)], a, n, 10); pr.add(P, v, f, uv, m, pr.cloth_weights(P, v))
def cords(P, tr, at, lens=(.175, .150), col=(.50, .455, .40), r=.0027):
    "two round draw strings out of metal eyelets in the hood, each with a knot near its end; at = ((point, outward normal), ...)"
    a, e = tr.patch(col, .16, 0, 'web', 0, .25), tr.patch((.42, .40, .36), .55, .9, 'brush'); co = pr.P_coll(P); W = lambda v: pr.cloth_weights(P, v)
    for (o, n), ln, s in zip(at, lens, (1, -1)):
        n = unit(n); v, f, uv = pr.lathe([(.0030, .0004), (.0036, .0016), (.0052, .0014), (.0056, -.0004)], o, n, 14); pr.add(P, v, f, uv, e, W(v)); z = np.linspace(0, 1, 15); q = o + n * .002 + np.stack([s * .008 * z + .0030 * np.sin(z * 6 + s), -.012 * smooth(0, .15, z), -ln * z], 1); q[0] = o - n * .003; w = q[1:]; w, _, _, _ = co.push(w, np.full(len(w), r + .0030)); w = soft(w, 3); w, _, _, _ = co.push(w, np.full(len(w), r + .0024)); q = np.vstack([q[:1], w]); v, f, uv = pr.tube(q, r, 6, up=(0, -1, 0)); pr.add(P, v, f, uv, a, W(v)); d = unit(q[-1] - q[-2]); c = q[-1]
        kn = np.stack([c - d * .003, c + d * .0005, c + d * .004, c + d * .0075, c + d * .010]); v, f, uv = pr.tube(kn, np.array([.0026, .0052, .0058, .0048, .0026]), 8, up=(0, -1, 0)); pr.add(P, v, f, uv, a, W(v)); v, f, uv = pr.tube(np.stack([c + d * .009, c + d * .016, c + d * .024 + [s * .001, 0, 0]]), np.array([.0026, .0029, .0036]), 7, up=(0, -1, 0)); pr.add(P, v, f, uv, a, W(v))
def fleece_hood(red):
    "the same washed fleece as the body of the hoodie; a wide double-stitched hem round the opening"
    def look(L):
        def e(L, c, h, r):
            d, al = (1 - L.UVg[..., 1]) * L.width, L.UVg[..., 0] * L.length
            for at in (.019, .0225): c, h = rows(c, h, d, al, at, L.mpp, .0005, .22)
            h = h + .0007 * smooth(.024, .021, d); k = np.exp(-((L.UVg[..., 0] - .5) * L.length / .0016) ** 2) * smooth(.015, .03, d); h = h - .0010 * k; c = c * (1 - .28 * k)[..., None]; pl = L.nz(.007, 61, 2); c = c * (1 + .05 * np.clip(pl, -1, 1.5))[..., None]; return c, h + .00022 * pl, r
        return gm.cloth_look(L, red, 'fleece', .95, seams=False, fade=.34, dirt=.24, wk=1.6, extra=e)
    return look
def lay(V, trees, gap=.006, top=.80, first=14, sig=(3.2, 2.0), back=(125., 150.), ph=None):
    "lays the outer rows of a grid on what is below: seen from above on the shoulders, from behind on the back. Uses heights, so a raw edge below cannot catch the sheet"
    n, m = V.shape[:2]; V = V.copy(); q = np.minimum(ph, 360 - ph); b = smooth(*back, q); H, Y = np.zeros((n, m)), np.zeros((n, m))
    for i in range(n):
        for j in range(first, m):
            x, y, z = V[i, j]
            if b[i] < 1: c = cast(trees, (x, y, z + .05), (0, 0, -1), .16); H[i, j] = max(0, c[2] + gap - z) if c is not None else 0
            if b[i] > 0: c = cast(trees, (x, y + .07, z), (0, -1, 0), .20); Y[i, j] = max(0, c[1] + gap - y) if c is not None else 0
    k = smooth(first - 1, first + 4, np.arange(m))[None]; sm = lambda A: ndimage.gaussian_filter(np.maximum.accumulate(ndimage.maximum_filter(A, (5, 3), mode='nearest'), 1) * .35 + ndimage.maximum_filter(A, (5, 5), mode='nearest') * .65, sig, mode='nearest'); V[..., 2] += sm(H) * (1 - b)[:, None] * k; V[..., 1] += sm(Y) * b[:, None] * k; G = ndimage.gaussian_filter(V, (3.2, 1.2, 0), mode='nearest'); e = (smooth(0, 9, np.minimum(np.arange(n), n - 1 - np.arange(n)))[:, None] * k * .85)[..., None]; return V * (1 - e) + G * e
def zip_line(L, c, h, r, z0=.125, z1=.695, wave=.003):
    "the two stitched edges beside the zip; it never hangs quite straight"
    x, y, z = L.P[..., 0] - wave * np.sin(L.P[..., 2] * 17), L.P[..., 1], L.P[..., 2]; f = ((y < -.02) & (z > z0) & (z < z1)) * 1.; d = np.abs(x); e = np.exp(-((d - .0095) / .0016) ** 2) * f; c = c * (1 - .35 * e)[..., None]
    for at in (.0135,): c, h = rows(c, h, np.where(f > 0, d, 9.), z, at, L.mpp, .0006, .26)
    h = h + .0013 * smooth(.0205, .0110, d) * f + .0008 * f * np.exp(-(d / .03) ** 2) * np.sin(z * 2 * np.pi / .034 + 2.2 * np.sin(z * 31)); return c, h, r
def pull(P, tr, x, z):
    "the slider of the zip and its little tab"
    m = tr.patch((.40, .36, .29), .52, .9, 'brush'); c = cast(P.trees[-1:] + P.trees, (x, -.45, z), (0, 1, 0), .6)
    if c is None: return
    for sz, o in (((.0085, .0050, .0110), (0, -.0032, 0)), ((.0048, .0014, .0210), (.0006, -.0066, -.0135))): v, f, uv = pr.rbox(sz, 0, .5); v = v + c + o; pr.add(P, v, f, uv, m, pr.cloth_weights(P, v))
def trim(coat, N, E, z0=.606):
    "what stands out inside the seam of the collar is cut off"
    a = lambda p: np.degrees(np.arctan2(p[:, 0], -(p[:, 1] + .01))) % 360; o = np.argsort(a(N)); r = np.interp(a(coat.v), a(N)[o], np.hypot(N[o, 0], N[o, 1] + .01)); out = (coat.v[:, 2] > z0) & (np.hypot(coat.v[:, 0], coat.v[:, 1] + .01) < r + .0045); x, z = coat.v[:, 0], coat.v[:, 2]
    for s in (1, -1): out |= (x * s > .03) & (z > .02) & (z < .634) & (coat.v[:, 1] < -.04) & (x * s < np.interp(z, E[s][:, 2], E[s][:, 0] * s) + .017)      # and what the doubled front covers
    q = np.maximum(coat.f, 0); k = ~np.where(coat.f >= 0, out[q], True).all(1) & ~((np.where(coat.f >= 0, out[q], False).any(1)) & (z[q[:, 0]] > .555) & (coat.v[q[:, 0], 1] < -.045)); coat.v = coat.v.copy(); f, ids = fg.compact(coat.f[k], coat.v)[:2]; coat.v, coat.n, coat.W, coat.ao, coat.f, coat.uv = coat.v[ids], coat.n[ids], coat.W[ids], coat.ao[ids], f, coat.uv[k]; coat.g.low.update(v=coat.v, f=f, uv=coat.g.low['uv'][k], W=coat.W, n=coat.n)
ZIP = .0252      # length of the piece of zip that repeats
def zip_tile(w, h, red):
    "two rows of brass teeth between two strips of tape, one repeat"
    x, z = np.meshgrid(((np.arange(w) + .5) / w - .5) * .019, (np.arange(h) + .5) / h * ZIP); d = np.abs(x); per = ZIP / 9; t = np.sin(z * 2 * np.pi / per + np.pi * (x > 0)); th = smooth(-.25, .25, t) * smooth(.0034, .0029, d) * smooth(-.0001, .0002, d - .0002 + .0006 * (t > 0)); mid = smooth(.0036, .0031, d); n = fg.noise(h, w, 5, 7); c = lin(np.array(red)) * (.52 + .06 * np.sin(z * 2 * np.pi / (ZIP / 20)))[..., None] * (1 + .06 * n)[..., None]; c = c * (1 - .8 * mid)[..., None]; c = c * (1 - th)[..., None] + lin(np.array((.46, .40, .30))) * (.75 + .25 * np.cos(x / .0030 * 1.5))[..., None] * th[..., None]; st = np.exp(-((d - .0068) / .0004) ** 2) * (.4 + .6 * (np.sin(z * 2 * np.pi / (ZIP / 8)) > -.2)); c = c * (1 - .35 * st)[..., None]; hh = th * .0012 - mid * (1 - th) * .0006 - st * .0003
    return dict(BC=srgb(np.clip(c, 0, 1)), N=fg.height_normal(ndimage.gaussian_filter(hh, .5), .019 / w, .8), MOS=np.stack([th * .85, 1 - .5 * mid * (1 - th), th * 0, .10 + .40 * th], -1))
def zipper(P, hood, rect, res, red, z0=.128, z1=.694, wave=.003, wide=.0095):
    "the zip as a thing of its own, laid on the front of the hoodie"
    R = P.c.get('cloth_res', 2048); P.atl.setdefault('_cloth', []).append((zip_tile(int(round((rect[2] - rect[0]) * R)), int(round((rect[3] - rect[1]) * R)), red), rect)); t = [fg.bvh(hood.g.hi, fg.tris(hood.g.sub.f)[0])]; n = int((z1 - z0) / ZIP); z = np.linspace(z1 - n * ZIP, z1, n + 1); x = wave * np.sin(z * 17); w = np.array([-1.1, -1, -.34, .34, 1, 1.1]) * wide; Y = np.zeros((n + 1, 6))
    for i in range(n + 1):
        for j in range(6): c = cast(t, (x[i] + w[j], -.45, z[i]), (0, 1, 0), .6); Y[i, j] = c[1] if c is not None else (Y[i - 1, j] if i else -.1)
    Y = ndimage.gaussian_filter(Y, (.8, .8), mode='nearest') - np.array([-.002, .0014, .0030, .0030, .0014, -.002]); V, F_, U = [], [], []
    for i in range(n):
        k = len(V) * 12; V.append(np.stack([np.stack([x[a] + w, Y[a], np.full(6, z[a])], 1) for a in (i, i + 1)]).reshape(-1, 3)); u = np.clip(w / (2 * wide) + .5, .01, .99)
        for j in range(5): F_.append([k + j, k + j + 1, k + 7 + j, k + 6 + j]); U.append([[u[j], .004], [u[j + 1], .004], [u[j + 1], .996], [u[j], .996]])
    v, f, uv = np.vstack(V), np.array(F_), np.array(U, float); nn = np.zeros_like(v); G = fg.normals(v, f)
    for a in range(len(v)): nn[a] = G[np.linalg.norm(v - v[a], axis=1) < 1e-6].sum(0)
    pr.add(P, v, f, uv, rect, pr.cloth_weights(P, v, 6, [hood]), n=unit(nn))
def dress(P, i_hood, i_coat, red, duck, cordc, res, rects):
    "everything above the draped hoodie and coat: bands, collar, flaps, hood. rects = where each lies on the sheet"
    hood, coat = P.pieces[i_hood], P.pieces[i_coat]; E = front_edge(coat); out = {}; zipper(P, hood, rects['zip'], res, red)
    for s, nm in ((1, 'band_l'), (-1, 'band_r')): F = front_band(P, coat, s, E[s]); out[nm] = F; sew(P, F, measured(duck_strip(duck, (.0165, .0215, .0510)), F, .0125), rects[nm], 330, int(.42 * res), nm, trees=P.trees, hem=(.006, .0016), depth='dir', ref=np.array([[0, -1., 0]]))
    for s, nm in ((1, 'flap_l'), (-1, 'flap_r')): F = flap(coat, s); out[nm] = F; sew(P, F, measured(duck_strip(duck, (.0600, .0640)), F, None), rects[nm], 130, int(.17 * res), nm, hem=(.010, .0040), depth='dir', ref=np.array([[0, -1., 0]]))
    on = [fg.bvh(out[k].reshape(-1, 3), fg.tris(quads(*out[k].shape[:2]))[0]) for k in ('band_l', 'band_r')]; C, N = collar_shape(coat, E, on=on); nc, mc = C.shape[:2]; sew(P, C, measured(duck_strip(cordc, (.108, .1125), 'none', .7), C, .052), rects['collar'], 1000, int(.55 * res), 'collar', hem=(.010, .0045), ref=np.array([0, 0, .62])); ct = fg.tris(quads(nc, mc))[0]; P.trees.append(fg.bvh(C.reshape(-1, 3), ct)); out['collar'] = C; trim(coat, N, E)
    hf, hv = hood.g.sub.f, hood.g.hi; nl = max((L for L in fg.boundary(hf) if hv[L][:, 2].mean() > .42), key=len); V, ph = hood_shape(hv[nl]); th = fg.bvh(hv, fg.tris(hf)[0]); tc = fg.bvh(coat.g.hi, fg.tris(coat.g.sub.f)[0]); V = lay(V, [tc, P.trees[-1], th], ph=ph); V = clear(V, [th], .006, 5, (2.5, 2.), 4); z = smooth(3, 8, np.arange(V.shape[1]))[None, :, None]; V = V * (1 - z) + ndimage.gaussian_filter(V, (1.6, .7, 0), mode='nearest') * z; q = np.minimum(ph, 360 - ph); z = (smooth(34, 14, q)[:, None] * smooth(0, 3, np.arange(V.shape[1]))[None])[..., None]; V = V * (1 - z) + ndimage.gaussian_filter(V, (3.5, 1.5, 0), mode='nearest') * z; out['hood'] = V; sew(P, V, measured(fleece_hood(red), V), rects['hood'], 2300, int(.50 * res), 'hood', hem=(.016, .0058), ref=np.array([0, -.02, .70])); P.trees.append(fg.bvh(V.reshape(-1, 3), fg.tris(quads(*V.shape[:2]))[0])); return out
CUT = .58      # below: the coat's cuff, above: the ribbed one of the hoodie
def cuff_sheet(w, h, duck, red, turn=False, seed=5):
    "both cuffs on one strip: u runs round the wrist, v from the forearm over the edge and into the sleeve, where it gets dark"
    if turn: w, h = h, w
    u, v = np.meshgrid((np.arange(w) + .5) / w, (np.arange(h) + .5) / h); mpp = .27 / w; n0 = lambda s, sd, o=3: fg.noise(h, w, max(s / mpp, 1.6), sd, o); n1, n2, n3 = n0(.05, seed), n0(.008, seed + 1), n0(.0025, seed + 2, 2); a = v < CUT; t = np.where(a, v / CUT, (v - CUT) / (1 - CUT)); d = t * np.where(a, .110, .052); al = u * .27      # d: metres from the start of the strip
    c = np.where(a[..., None], lin(np.array(duck)), lin(np.array(red))) * (1 + .09 * n1 + .06 * n2)[..., None]; hh = np.where(a, .00015 * np.sin((al * 1. + d) * 2 * np.pi / max(.0024, 3.2 * mpp)) + .00012 * n3, .00012 * n3)
    for at in (.0085, .0125, .0515, .0555): s = np.clip(gm.stitch(d, al, at, mpp, .0010, .27 / 66), 0, 1) * a; k = np.exp(-((d - at) / .0026) ** 2) * a; c = c * (1 - .34 * s - .10 * k)[..., None]; hh = hh - .0006 * s - .0005 * k
    hh = hh + a * .0006 * np.sin(u * 2 * np.pi * 15 + 2 * n1) * np.exp(-((d - .053) / .012) ** 2); w_ = a * np.exp(-((d - .0655) / .0030) ** 2) * (.5 + .5 * np.clip(n2 + .4, 0, 1.4)); m = lum(c)[..., None]; c = c * (1 + .55 * w_)[..., None] + m * .28 * w_[..., None]; g = a * np.clip(n1 * .8 + .2, 0, 1) * smooth(.030, .062, d); c = c * (1 - .30 * g[..., None] * np.array([.8, .9, 1.]))
    r = np.abs(np.sin(u * np.pi * 58)); b = ~a; hh = hh + b * .0011 * r; c = c * np.where(b, .60 + .45 * r, 1.)[..., None]; dark = np.where(a, smooth(.066, .080, d) * .86, np.maximum(smooth(.036, .046, d) * .85, smooth(.020, .006, d) * .55)); c = c * (1 - dark)[..., None]
    q = dict(BC=srgb(np.clip(c, 0, 1)), N=fg.height_normal(ndimage.gaussian_filter(hh, .5), mpp, 1.), MOS=np.stack([hh * 0, 1 - .7 * dark, hh * 0, np.where(a, .10, .07) + .02 * n2], -1))
    if turn: h0 = ndimage.gaussian_filter(hh, .5).T; q = {k: np.swapaxes(x, 0, 1) for k, x in q.items()}; q['N'] = fg.height_normal(h0, mpp, 1.)
    return q
def cuff_uv(rect, turn, rib):
    x0, y0, x1, y1 = rect
    def f(around, along):
        a = np.clip(around, .002, .998); b = CUT + (1 - CUT) * np.clip(along / .052, .02, .985) if rib else CUT * np.clip(along / .110, .01, .985)
        if turn: a, b = b, a
        return np.stack([x0 + (x1 - x0) * a, y0 + (y1 - y0) * b], -1)
    return f
