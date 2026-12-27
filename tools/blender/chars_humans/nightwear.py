"""A cotton nightgown that hangs: from the shoulders and the widest place of the chest it falls straight to the calf, in soft pleats from the yoke. It shows no figure below it. Sleeves to the elbow, a small round neck."""
import numpy as np
from scipy import ndimage
from scipy.spatial import cKDTree
import mh, forge as fg, garment as gm, props as pr, export as ex, workwear as ww
from forge import lin, smooth, unit
def fall(room=.006, pleats=17, deep=(.0010, .0060, .0120)):
    """runs after the drape. The torso is read as a distance from an upright axis for every direction and height; going down, the distance may grow but hardly shrink, and hollows between two high places are bridged: that is what loose cloth does"""
    def post(r, g):
        f = fg.subdivide(g.f, len(g.v), g.uv, 1).f; r = fg.lap(r, f, 30, .5 * smooth(.30, .05, r[:, 2])); z = r[:, 2]; y0 = -.012; X, Y = r[:, 0], r[:, 1] - y0; th = np.arctan2(X, -Y); R = np.hypot(X, Y); nt, nz = 96, 150; z1, z0 = z.max(), z.min(); ti = ((th + np.pi) / (2 * np.pi) * nt).astype(int) % nt; zi = np.clip(((z1 - z) / (z1 - z0) * (nz - 1)).round().astype(int), 0, nz - 1); M = np.zeros((nz, nt)); np.maximum.at(M, (zi, ti), R)
        hole = M <= 0; idx = ndimage.distance_transform_edt(np.hstack([hole] * 3), return_distances=False, return_indices=True); M = np.hstack([M] * 3)[tuple(idx)][:, nt:2 * nt]; zg = np.linspace(z1, z0, nz); dz = zg[0] - zg[1]; wrap = lambda A, s: ndimage.gaussian_filter(A, s, mode=('nearest', 'wrap')); chest = smooth(.585, .490, zg)[:, None]; tc = np.abs(np.degrees((np.arange(nt) + .5) / nt * 2 * np.pi - np.pi)); free = np.maximum(np.maximum(smooth(84, 56, tc), .8 * smooth(112, 140, tc))[None], smooth(.16, .02, zg)[:, None]); chest = chest * free      # at the sides, where the arms hang, it stays as close as the pattern
        Q = np.maximum(M, wrap(ndimage.maximum_filter(M, (3, 11), mode=('nearest', 'wrap')), (1.5, 4.)) * chest); Q = Q + room * chest
        for k in range(1, nz): Q[k] = np.maximum(Q[k], (Q[k - 1] - .14 * dz) * chest[k] + Q[k] * (1 - chest[k]))
        for _ in range(3): Q = np.maximum(wrap(Q, (3., 3.2)), M + .004 * chest)
        a = (th + np.pi) / (2 * np.pi) * nt - .5; b = (z1 - z) / (z1 - z0) * (nz - 1); new = ndimage.map_coordinates(np.hstack([Q[:, -4:], Q, Q[:, :4]]), [b, a + 4], order=1, mode='nearest'); t = np.interp(z, [-.60, .05, .40, .52], [deep[2], deep[1], deep[0] * 3, 0]); w = np.sin(th * pleats + .8 * np.sin(th * 3 + 1) + 1.1 * np.sin(z * 4.)) * .65 + np.sin(th * (pleats - 6) + 2 + z * 2.5) * .35; new = new + t * w
        L = [np.array(l) for l in fg.boundary(f)]; e = np.concatenate([l for l in L if r[l, 2].mean() > .2] or [np.zeros(0, int)]); keep = smooth(.004, .050, cKDTree(r[e]).query(r)[0]) if len(e) else np.ones(len(r)); k = keep * smooth(.60, .52, z); q = r.copy(); s = (R + (new - R) * k) / np.maximum(R, 1e-6); q[:, 0], q[:, 1] = X * s, Y * s + y0; return fg.lap(q, f, 2, .35)
    return post
def sleeves(P, night, look, rects, res, length=.93, n=44, m=26, ease=(.0075, .0125)):
    "both sleeves, set into the armholes of the gown: gathered a little at the top, wide at the elbow, a narrow sewn hem. They become one piece with the gown"
    g = night.g; f = g.sub.f; h = g.hi; tree = fg.bvh(P.v, P.bt); gt = fg.bvh(h, fg.tris(f)[0]); n0 = len(P.pieces); made = []
    for s, sg in (('l', 1), ('r', -1)):
        a, b = mh.joint(P.v, s + '-shoulder'), mh.joint(P.v, s + '-elbow'); u = unit(b - a); ln = np.linalg.norm(b - a); e1 = unit(np.cross(u, [0, 1., 0])); e2 = np.cross(u, e1); L = [np.array(l) for l in fg.boundary(f)]; L = [l for l in L if h[l, 0].mean() * sg > .06 and h[l, 2].mean() > .2]
        if not L: print('  no armhole', s); continue
        lp = h[max(L, key=len)]; q = lp - lp.mean(0); la = np.degrees(np.arctan2(q @ e2, q @ e1)) % 360; o = np.argsort(la); la, lp = la[o], lp[o]; an = np.degrees(np.arctan2(-e2[2], -e1[2])) + np.linspace(0, 360, n); A = np.stack([np.interp(an % 360, np.r_[la[-1] - 360, la, la[0] + 360], np.r_[lp[-1:, i], lp[:, i], lp[:1, i]]) for i in range(3)], 1); t0 = max(((A - a) @ u).max() + .012, .02); V = np.zeros((n, m, 3)); rd = np.radians(an); D = np.cos(rd)[:, None] * e1 + np.sin(rd)[:, None] * e2; rng = np.linspace(0, 1, m); skin_ = P.v[:13380]; tt = (skin_ - a) @ u; rr = np.linalg.norm(skin_ - a - tt[:, None] * u, axis=1); G = np.random.default_rng(3 + (sg > 0)); wob = ndimage.gaussian_filter1d(G.standard_normal(n - 1), 1.6, mode='wrap') * 2; wob = np.r_[wob, wob[:1]]
        for j, w in enumerate(rng):
            t = t0 + (ln * length - t0) * max(0, (w - .10) / .90); c = a + u * t; near = (np.abs(tt - t) < .018) & (rr < .085); rad = np.quantile(rr[near], .93) if near.any() else .05; k = rad + ease[0] + (ease[1] - ease[0]) * w; ring = c + D * (k + wob[:, None] * .0014 * (.4 + w) + .0016 * np.sin(rd * 5 + 1 + 3 * w)[:, None] * w) + np.array([0, 0, -.003]) * w; x = smooth(0, .30, w); V[:, j] = A * (1 - x) + ring * x + D * .006 * np.sin(np.pi * min(w / .30, 1))
        V[-1] = V[0]; V = np.stack([ndimage.gaussian_filter1d(V[..., i], .8, axis=1, mode='nearest') for i in range(3)], -1); V[:, 0] = A - D * .002 - u * .006; V = ww.clear(V, [tree], .006, 5, (1.2, 1.2), 1); V[-1] = V[0]
        def W(v, V=V, n=n, m=m):
            d, i = cKDTree(P.v[:13380]).query(v, k=8); w = 1 / (d + .006) ** 2; w /= w.sum(1, keepdims=True); B = np.einsum('ij,ijk->ik', w, P.Wb[i]); d, i = cKDTree(night.v).query(v, k=6); w = 1 / (d + .004) ** 2; w /= w.sum(1, keepdims=True); N = np.einsum('ij,ijk->ik', w, night.W[i]); x = np.tile(smooth(.05, .42, np.linspace(0, 1, m)), n)[:, None]; return N * (1 - x) + B * x
        p = ww.sew(P, V, ww.measured(look, V), rects[s], 400, int(.45 * res), 'sleeve ' + s, W=W, hem=(.012, .0028), ref=V.mean((0, 1)), trees=P.trees); made.append(p); tr = fg.tris(ww.quads(n, m))[0]; P.cols.append((V.reshape(-1, 3), tr)); P.trees.append(fg.bvh(V.reshape(-1, 3), tr))
    for p in made: k = len(night.v); night.v, night.n, night.W, night.ao, night.uv = np.vstack([night.v, p.v]), np.vstack([night.n, p.n]), np.vstack([night.W, p.W]), np.r_[night.ao, p.ao], np.concatenate([night.uv, p.uv]); night.f = np.vstack([night.f, np.where(p.f >= 0, p.f + k, -1)])
    del P.pieces[n0:]; return night
def yoke(P, night, look, rect, res, n=81, m=21):
    "closes the wide neck of the pattern: a plain yoke over chest and shoulders up to a small round neck with a narrow band"
    f = night.g.sub.f; h = night.g.hi; J = mh.joint(P.v, 'neck'); L = [np.array(l) for l in fg.boundary(f)]; L = max((l for l in L if len(l) > 20 and abs(h[l, 0].mean()) < .04), key=lambda l: h[l, 2].mean()); c = np.array([0, J[1] - .018]); lp = h[L]; a = np.degrees(np.arctan2(lp[:, 0], -(lp[:, 1] - c[1]))) % 360; o = np.argsort(a); a, lp = a[o], lp[o]; ph = np.linspace(180, 540, n); A = np.stack([np.interp(ph % 360, np.r_[a[-1] - 360, a, a[0] + 360], np.r_[lp[-1:, i], lp[:, i], lp[:1, i]]) for i in range(3)], 1); A = np.stack([ndimage.gaussian_filter1d(A[:-1, i], 1.5, mode='wrap') for i in range(3)], 1); A = np.vstack([A, A[:1]])
    p = np.radians(ph); N = np.stack([.076 * np.sin(p), c[1] - .064 * np.cos(p), J[2] - .014 - .026 * np.cos(p) + .012 * np.sin(p) ** 2], 1); t = np.linspace(0, 1.07, m); V = N[:, None] * (1 - t)[None, :, None] + A[:, None] * t[None, :, None]; V[..., 2] += (.012 * np.sin(np.pi * np.clip(t, 0, 1)))[None]; out = unit(V - np.array([0, c[1], J[2] - .16])); V = ww.clear(V, [fg.bvh(P.v, P.bt)], .0055, 8, (1.4, 1.4), 0); V -= out * (.0045 * smooth(.86, 1.02, t))[None, :, None]; V[-1] = V[0] = (V[0] + V[-1]) / 2
    def W(v):
        d, i = cKDTree(P.v[:13380]).query(v, k=10); w = 1 / (d + .008) ** 2; w /= w.sum(1, keepdims=True); B = np.einsum('ij,ijk->ik', w, P.Wb[i]); d, i = cKDTree(night.v).query(v, k=6); w = 1 / (d + .004) ** 2; w /= w.sum(1, keepdims=True); N_ = np.einsum('ij,ijk->ik', w, night.W[i]); x = np.tile(smooth(.55, 1., t), n)[:, None]; return B * (1 - x) + N_ * x
    q = ww.sew(P, V, ww.measured(look, V), rect, 700, int(.45 * res), 'yoke', W=W, hem=(.009, .0026), ref=np.array([0, J[1], J[2] - .16]), trees=P.trees); P.pieces.pop(); T = fg.tris(ww.quads(n, m))[0]; P.cols.append((V.reshape(-1, 3), T)); P.trees.append(fg.bvh(V.reshape(-1, 3), T)); k = len(night.v); night.v, night.n, night.W, night.ao, night.uv = np.vstack([night.v, q.v]), np.vstack([night.n, q.n]), np.vstack([night.W, q.W]), np.r_[night.ao, q.ao], np.concatenate([night.uv, q.uv]); night.f = np.vstack([night.f, np.where(q.f >= 0, q.f + k, -1)]); return night
def cotton(col, edges=(), placket=False):
    "washed plain cotton, stitched along its hems"
    def look(L):
        def e(L, c, h, r):
            d, al = L.UVg[..., 1] * L.width, L.UVg[..., 0] * L.length
            for at in edges: at = at if at >= 0 else L.width + at; c, h = ww.rows(c, h, d, al, at, L.mpp, .0004, .16)
            if placket:
                x, z = L.P[..., 0], L.P[..., 2]; f = L.P[..., 1] < -.03; s = np.exp(-((np.abs(x) - .0145) / .0008) ** 2) * f; h = h + .0009 * smooth(.0165, .0150, np.abs(x)) * f - .0004 * s; c = c * (1 - .15 * s)[..., None]
                for k in placket: q = np.hypot(x, z - k); b = smooth(.0056, .0048, q) * f; h = h + .0015 * b; c = c * (1 - b)[..., None] + lin(np.array((.80, .78, .72))) * b[..., None]
            n = L.nz(.03, 71, 2); return c, h + .0006 * n, r
        return gm.cloth_look(L, col, 'plain', .92, seams=False, fade=.16, dirt=.14, wk=1.3, extra=e)
    return look
def room_for(P, coat, night, gap=.0065, reach=.034, rounds=4, zmin=.02):
    "coat and gown come to terms: on the arms the wool gives way a little, everywhere else the thin cotton sinks back. Whole patches move together, so neither loses its shape"
    from mathutils import Vector
    body = fg.bvh(P.v, P.bt); more = lambda t, v, s, k: (lambda d, j: (np.exp(-(d / s) ** 2), j, d))(*cKDTree(t).query(v, k=k))
    for r in range(rounds):
        n = fg.unit(fg.lap(fg.normals(night.v, night.f), night.f, 4, .5)); T = fg.bvh(coat.v, fg.tris(coat.f)[0]); need = np.zeros(len(night.v)); q = night.v
        for k in np.nonzero(q[:, 2] > zmin)[0]:
            a = T.ray_cast(Vector(q[k] + n[k] * .0004), Vector(-n[k]), reach); b = T.ray_cast(Vector(q[k] - n[k] * .0004), Vector(n[k]), gap)
            if b[0] is not None: need[k] = max(0, gap - b[3])
            elif a[0] is not None and body.ray_cast(Vector(q[k] - n[k] * .0004), Vector(-n[k]), a[3])[0] is None: need[k] = a[3] + gap
        arm = smooth(.165, .205, np.abs(q[:, 0])); field = lambda v, f, s: (lambda w, j, d: (np.maximum((w * f[j]).max(1) * .85, (w * f[j]).sum(1) / (w.sum(1) + 1e-9)), j, d))(*more(q, v, s, 40))
        out, j, d = field(coat.v, need * arm, .030); D = fg.unit(n[j[:, :16]].mean(1)); out = np.minimum(out, .008) * smooth(.050, .030, d[:, 0]) * smooth(.150, .200, np.abs(coat.v[:, 0])); w, m, _ = more(coat.v, coat.v, .020, 24); out = np.maximum(out * .8, (w * out[m]).sum(1) / w.sum(1)); back, _, _ = field(q, need * (1 - arm), .022); coat.v = coat.v + D * out[:, None]; night.v = fg.outside(q - n * np.minimum(back, .012)[:, None], body, .0030, .02); print('  coat and gown: %.1f mm, %d points' % (need.max() * 1000, (need > .001).sum()), flush=True)
    coat.n = fg.normals(coat.v, coat.f); night.n = fg.normals(night.v, night.f)
