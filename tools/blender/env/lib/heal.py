"""Turns faces that the player would see from behind (holes in the game). Rays start where eyes can be: standing, crouching, on every walkable metre of the room.
A group of faces (one add() call, one direction) that is only ever hit from behind is turned round; one that is hit from both sides gets a back."""
import math, numpy as np
from shapely.geometry import Point
def eyes(z, step=2.6, heights=(1.65, .8), n=70):
    if not getattr(z, 'r', None): return []
    x0, z0, x1, z1 = z.reg.bounds; k = max(step, math.sqrt((x1 - x0) * (z1 - z0) / n)); nx, nz = max(1, round((x1 - x0) / k)), max(1, round((z1 - z0) / k)); q = z.reg.buffer(-.3)
    P = [(x0 + (x1 - x0) * (i + .5) / nx + .017, z0 + (z1 - z0) * (j + .5) / nz + .013) for i in range(nx) for j in range(nz)]; solid = [(c['min'], c['max']) for c in z.cols]
    return [(x, z.y + h, zz) for x, zz in P for h in heights if q.contains(Point(x, zz)) and not any(a[0] < x < b[0] and a[1] < z.y + h < b[1] and a[2] < zz < b[2] for a, b in solid)]
def heal(z, extra=(), rays=2600):
    from mathutils.bvhtree import BVHTree
    E = [(e, False) for e in eyes(z)] + [(e, True) for e in extra]         # extra: looks in from another storey, whose own floor and ceiling are not here to hide the level faces
    if not E or not z.t: return 0, 0
    t = np.concatenate(z.t); chunk = np.repeat(np.arange(len(z.t)), [len(q) for q in z.t]); g = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]); g /= np.linalg.norm(g, axis=1, keepdims=True) + 1e-12
    # a face with a twin that looks the other way is two-sided already
    key = np.round(np.sort(np.round(t.sum(2) * 0 + t @ np.array([1., 173.3, 29929.7]), 2), axis=1), 1); _, inv, cnt = np.unique(key, axis=0, return_inverse=True, return_counts=True); twin = cnt[inv.ravel()] > 1
    tree = BVHTree.FromPolygons(t.reshape(-1, 3).tolist(), np.arange(len(t) * 3).reshape(-1, 3).tolist(), all_triangles=True); i = np.arange(rays); y = 1 - 2 * (i + .5) / rays; r = np.sqrt(1 - y * y); a = i * 2.399963; D = np.stack([r * np.cos(a), y, r * np.sin(a)], 1)
    F, B = np.zeros(len(t)), np.zeros(len(t)); dl = D.tolist()
    for e, far in E:
        for d in dl:
            h = tree.ray_cast(e, d)
            if h[2] is not None:
                c = g[h[2]] @ np.asarray(d)
                if c > 2e-3: B[h[2]] += not (far and abs(g[h[2]][1]) > .9)
                elif c < -2e-3: F[h[2]] += 1
    B[twin] = 0; q = np.round(g * 1.4).astype(int); grp = np.unique(np.concatenate([chunk[:, None], q], 1), axis=0, return_inverse=True)[1].ravel(); n = grp.max() + 1; f, b = np.bincount(grp, F, n), np.bincount(grp, B, n)
    flip = ((b > 0) & (f <= b * .02))[grp]; both = ((b > 1) & (f > b * .02))[grp] & ~flip; s0 = 0; add = 0
    for k, m in enumerate([len(q) for q in z.t]):
        fl, bo = flip[s0:s0 + m] & ~twin[s0:s0 + m], both[s0:s0 + m] & ~twin[s0:s0 + m]; s0 += m
        if fl.any(): 
            for l in (z.t, z.u, z.u2): l[k][fl] = l[k][fl][:, ::-1]
            z.n[k][fl] = -z.n[k][fl][:, ::-1]
        if bo.any():
            for l in (z.t, z.u, z.u2): l[k] = np.concatenate([l[k], l[k][bo][:, ::-1]])
            z.n[k] = np.concatenate([z.n[k], -z.n[k][bo][:, ::-1]]); own = z.c[k][bo]
            if (own > 0).any(): ch, iv = np.unique(own, return_inverse=True); own = np.where(own > 0, z.nchart + 1 + iv.ravel(), 0); z.nchart += len(ch) + 1
            pt = z.p[k][bo]; pu, iv = np.unique(pt, return_inverse=True); z.c[k] = np.concatenate([z.c[k], own]); z.p[k] = np.concatenate([z.p[k], z.npart + 1 + iv.ravel()]); z.npart += len(pu) + 1
            for l in (z.o, z.m, z.w): l[k] = np.concatenate([l[k], l[k][bo]])
            add += int(bo.sum())
    return int((flip & ~twin).sum()), add
