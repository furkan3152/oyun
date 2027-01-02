"""Tiny procedural mesh kit (numpy + shapely). All coordinates are LAYOUT space: x east, y up, z south, metres (right handed).
Triangles only. uv1 = metres (divided by the material tile size at export), uv2 = packed non-overlapping lightmap charts."""
import math, contextlib
import numpy as np, shapely, mapbox_earcut
from shapely.geometry import Polygon, MultiPolygon, LineString, Point, box as sbox
from shapely import affinity
from shapely.ops import unary_union
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
A = np.array
def unit(v): v = np.asarray(v, float); return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-12)
def polys(p):
    if p is None or p.is_empty: return []
    if isinstance(p, Polygon): return [p]
    return [q for g in p.geoms for q in polys(g)] if hasattr(p, 'geoms') else []
def tri2d(p):
    """triangulate polygon with holes -> (M,3,2) counter-clockwise"""
    out = []
    for q in polys(p):
        if q.area < 1e-7: continue
        q = shapely.geometry.polygon.orient(q, 1.); rings = [np.asarray(q.exterior.coords)[:-1]] + [np.asarray(r.coords)[:-1] for r in q.interiors]
        v = np.concatenate(rings); e = np.cumsum([len(r) for r in rings]).astype(np.uint32)
        t = mapbox_earcut.triangulate_float64(v, e).reshape(-1, 3)
        if len(t): out.append(v[t])
    if not out: return np.zeros((0, 3, 2))
    t = np.concatenate(out); a = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]) if False else (t[:, 1, 0] - t[:, 0, 0]) * (t[:, 2, 1] - t[:, 0, 1]) - (t[:, 1, 1] - t[:, 0, 1]) * (t[:, 2, 0] - t[:, 0, 0])
    t = t[np.abs(a) > 1e-9]; a = a[np.abs(a) > 1e-9]; t[a < 0] = t[a < 0][:, ::-1]; return t
def rrect(x0, y0, x1, y1, r, n=5): 
    r = min(r, (x1 - x0) / 2 - 1e-4, (y1 - y0) / 2 - 1e-4); return sbox(x0 + r, y0 + r, x1 - r, y1 - r).buffer(r, quad_segs=n) if r > 1e-4 else sbox(x0, y0, x1, y1)
def circle(x, y, r, n=32): return Polygon([(x + r * math.cos(i * 2 * math.pi / n), y + r * math.sin(i * 2 * math.pi / n)) for i in range(n)])
def ellipse(x, y, a, b, n=40): return Polygon([(x + a * math.cos(i * 2 * math.pi / n), y + b * math.sin(i * 2 * math.pi / n)) for i in range(n)])
def star(x, y, r, k=5, q=.45, a0=0.): return Polygon([(x + (r if i % 2 == 0 else r * q) * math.sin(a0 + i * math.pi / k), y + (r if i % 2 == 0 else r * q) * math.cos(a0 + i * math.pi / k)) for i in range(2 * k)])
def arcpts(cx, cy, r, a0, a1, n=12): return [(cx + r * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cy + r * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]
# transforms (4x4)
def T(x=0, y=0, z=0): m = np.eye(4); m[:3, 3] = x, y, z; return m
def RY(d): a = math.radians(d); m = np.eye(4); c, s = math.cos(a), math.sin(a); m[0, 0] = c; m[0, 2] = s; m[2, 0] = -s; m[2, 2] = c; return m
def RX(d): a = math.radians(d); m = np.eye(4); c, s = math.cos(a), math.sin(a); m[1, 1] = c; m[1, 2] = -s; m[2, 1] = s; m[2, 2] = c; return m
def RZ(d): a = math.radians(d); m = np.eye(4); c, s = math.cos(a), math.sin(a); m[0, 0] = c; m[0, 1] = -s; m[1, 0] = s; m[1, 1] = c; return m
def SC(s): m = np.eye(4); m[0, 0] = m[1, 1] = m[2, 2] = s; return m
def frame(o, u, v):
    """matrix whose local x=u, y=v, z=u×v"""
    u, v = unit(u), unit(v); m = np.eye(4); m[:3, 0] = u; m[:3, 1] = v; m[:3, 2] = np.cross(u, v); m[:3, 3] = o; return m
FACES = {'+x': 0, '-x': 1, '+y': 2, '-y': 3, '+z': 4, '-z': 5}

class Geo:
    def __init__(s, name):
        s.name = name; s.t = []; s.n = []; s.u = []; s.u2 = []; s.m = []; s.w = []; s.c = []; s.p = []; s.mats = []; s.stack = [np.eye(4)]
        s.nchart = 1; s.npart = 1; s.lmw = 1.; s.lights = []; s.uvrot = False; s.o = []; s.cur = 0; s.objs = {}
    # -- state
    @contextlib.contextmanager
    def at(s, *ms):
        m = s.stack[-1]
        for k in ms: m = m @ k
        s.stack.append(m); yield s; s.stack.pop()
    @contextlib.contextmanager
    def obj(s, name, pivot, yaw=0., place=True):
        """everything added inside becomes its own object (index in objs) with its pivot at `pivot`; layout yaw in degrees"""
        i = len(s.objs) + 1; s.objs[name] = (i, tuple(map(float, pivot)), yaw); old = s.cur; s.cur = i
        if place: s.stack.append(s.stack[-1] @ T(*pivot) @ RY(yaw))
        yield s; s.cur = old
        if place: s.stack.pop()
    @contextlib.contextmanager
    def lm(s, w): o = s.lmw; s.lmw = o * w; yield s; s.lmw = o
    @contextlib.contextmanager
    def rot(s): o = s.uvrot; s.uvrot = True; yield s; s.uvrot = o
    def mi(s, m):
        if m not in s.mats: s.mats.append(m)
        return s.mats.index(m)
    def xp(s, p): p = np.asarray(p, float); M = s.stack[-1]; return p @ M[:3, :3].T + M[:3, 3]
    def tris(s): return sum(len(t) for t in s.t)
    # -- raw
    def add(s, t, mat, n=None, uv=None, uv2=None, chart=False, w=1., newpart=True):
        t = np.asarray(t, float)
        if not len(t): return
        M = s.stack[-1]; R = M[:3, :3]; t = t @ R.T + M[:3, 3]
        g = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]); ok = np.linalg.norm(g, axis=1) > 1e-10
        t = t[ok]; g = unit(g[ok])
        if not len(t): return
        n = np.repeat(g[:, None], 3, 1) if n is None else unit(np.asarray(n, float)[ok] @ R.T)
        bd = (g * n.sum(1)).sum(1) < .2
        if bd.any(): n = n.copy(); n[bd] = g[bd][:, None]
        k = len(t); s.t.append(t); s.n.append(n)
        s.u.append(np.full((k, 3, 2), np.nan) if uv is None else np.asarray(uv, float)[ok])
        if s.uvrot and uv is not None: s.u[-1] = s.u[-1][..., ::-1]
        s.u2.append(np.full((k, 3, 2), np.nan) if uv2 is None else np.asarray(uv2, float)[ok] * abs(np.linalg.det(R)) ** (1 / 3))
        if uv2 is not None or chart: s.nchart += 1
        s.c.append(np.full(k, s.nchart if (uv2 is not None or chart) else 0))
        if newpart: s.npart += 1
        s.p.append(np.full(k, s.npart)); s.o.append(np.full(k, s.cur)); s.m.append(np.full(k, s.mi(mat))); s.w.append(np.full(k, w * s.lmw))
        if s.uvrot and uv is None: s.u[-1][:, :, 0] = np.inf   # marks "rotate projection"
    def quad(s, a, b, c, d, mat, uv=None, w=1., two=False):
        t = [[a, b, c], [a, c, d]]; q = None if uv is None else [[uv[0], uv[1], uv[2]], [uv[0], uv[2], uv[3]]]
        s.add(t, mat, uv=q, w=w)
        if two: s.add([[c, b, a], [d, c, a]], mat, uv=None if uv is None else [[uv[2], uv[1], uv[0]], [uv[3], uv[2], uv[0]]], w=w)
    # -- planar polygon; plane: '+y' floor facing up (2d = x,z) '-y' ceiling (x,z), '+z' facing south (x,y) '-z', '+x' (z,y) '-x'
    def flat(s, p, plane, off, mat, w=1., chart=True, uv=None):
        t = tri2d(p)
        if not len(t): return
        a, b = t[..., 0], t[..., 1]; o = np.full(a.shape, float(off)); ax = plane[1]
        P = {'y': (a, o, b), 'z': (a, b, o), 'x': (o, b, a)}[ax]; q = np.stack(P, -1); g = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0])
        i = 'xyz'.index(ax); sg = 1 if plane[0] == '+' else -1; fl = g[:, i] * sg < 0; q[fl] = q[fl][:, ::-1]
        if uv is not None: 
            x0, y0, x1, y1 = p.bounds; uu = np.stack([(a - x0) / (x1 - x0), (b - y0) / (y1 - y0)], -1); uu = uu * A([uv[2] - uv[0], uv[3] - uv[1]]) + A([uv[0], uv[1]]); uu[fl] = uu[fl][:, ::-1]
            if plane in ('-z', '+x'): uu[..., 0] = uv[0] + uv[2] - uu[..., 0]
            uv = uu
        s.add(q, mat, chart=chart, w=w, uv=uv)
    def partition(s, region, shapes, base, plane, off, w=1.):
        """coplanar inlay: shapes=[(poly, mat)] later ones win; everything shares ONE lightmap chart"""
        s.nchart += 1; cid = s.nchart; occ = None; parts = []
        for p, m in reversed(shapes):
            q = p.intersection(region); q = q if occ is None else q.difference(occ)
            if not q.is_empty: parts.append((q, m)); occ = q if occ is None else occ.union(q)
        parts.append((region if occ is None else region.difference(occ), base))
        for q, m in parts:
            k = len(s.c); s.flat(q, plane, off, m, w=w)
            for j in range(k, len(s.c)): s.c[j][:] = cid
        s.nchart += 1
    # -- extrusion of a 2d polygon in local xy along local z (z0->z1), front = +z; bevel on the front edge
    def extrude(s, p, z0, z1, mat, side=None, bevel=0., back=False, wside=1., wface=1., round=1, chart=False, smooth=40):
        side = side or mat
        for q in polys(p):
            q = shapely.geometry.polygon.orient(q, 1.)
            inn = q.buffer(-bevel, join_style=2, mitre_limit=2.5) if bevel else q
            use = bevel and len(polys(inn)) == 1 and len(polys(inn)[0].interiors) == len(q.interiors)
            zt = z1 - bevel if use else z1
            f = tri2d(polys(inn)[0] if use else q); s.add(np.concatenate([f, np.full(f.shape[:2] + (1,), z1)], -1), mat, w=wface, chart=True)
            if back: s.add(np.concatenate([f, np.full(f.shape[:2] + (1,), z0)], -1)[:, ::-1], side, w=wside, chart=True)
            rings = [q.exterior] + list(q.interiors)
            for r in rings:
                c = np.asarray(r.coords)[:-1]; k = len(c); d = np.roll(c, -1, 0) - c; L = np.linalg.norm(d, axis=1); e = unit(d); no = np.stack([e[:, 1], -e[:, 0]], -1)
                nv0 = no.copy(); nv1 = no.copy(); cos = math.cos(math.radians(smooth)); pr = np.roll(no, 1, 0); nx = np.roll(no, -1, 0)
                sm = (no * pr).sum(1) > cos; nv0[sm] = unit(no + pr)[sm]; sm = (no * nx).sum(1) > cos; nv1[sm] = unit(no + nx)[sm]
                b = np.roll(c, -1, 0); z = lambda v, h: np.concatenate([v, np.full((k, 1), h)], 1); n3 = lambda v, h=0: np.concatenate([v, np.full((k, 1), h)], 1)
                a0, b0, b1, a1 = z(c, z0), z(b, z0), z(b, zt), z(c, zt)
                cu = np.concatenate([[0], np.cumsum(L)]); u0, u1 = cu[:-1], cu[1:]; uv = lambda u, h: np.stack([u, np.full(k, h)], -1)
                ts = np.concatenate([np.stack([a0, b0, b1], 1), np.stack([a0, b1, a1], 1)]); ns = np.concatenate([np.stack([n3(nv0), n3(nv1), n3(nv1)], 1), np.stack([n3(nv0), n3(nv1), n3(nv0)], 1)])
                us = np.concatenate([np.stack([uv(u0, z0), uv(u1, z0), uv(u1, zt)], 1), np.stack([uv(u0, z0), uv(u1, zt), uv(u0, zt)], 1)])
                long = L.max() > 1.5 and k < 12
                if long: s.add(ts, side, ns, w=wside)      # box-like: let the auto charter split it
                else: s.add(ts, side, ns, uv=us, uv2=us, w=wside)
                if use:   # mitred chamfer computed from vertex normals
                    m = unit(no + pr); m = m / np.clip((m * no).sum(1), .35, 1)[:, None]; ci = c - m * bevel; bi = np.roll(ci, -1, 0); f1 = z(ci, z1); g1 = z(bi, z1)
                    nt = np.zeros((k, 3)); nt[:, 2] = 1; n0, n1 = n3(nv0, .0), n3(nv1, .0)
                    s.add(np.concatenate([np.stack([a1, b1, g1], 1), np.stack([a1, g1, f1], 1)]), mat, np.concatenate([np.stack([n0, n1, nt], 1), np.stack([n0, nt, nt], 1)]),
                          uv=np.concatenate([np.stack([uv(u0, 0), uv(u1, 0), uv(u1, bevel)], 1), np.stack([uv(u0, 0), uv(u1, bevel), uv(u0, bevel)], 1)]) if not long else None,
                          uv2=np.concatenate([np.stack([uv(u0, 0), uv(u1, 0), uv(u1, bevel)], 1), np.stack([uv(u0, 0), uv(u1, bevel), uv(u0, bevel)], 1)]) if not long else None, w=wside * .7)
    # -- boxes
    def box(s, x0, y0, z0, x1, y1, z1, mat, b=.012, seg=1, skip='', w=1.):
        lo = A([min(x0, x1), min(y0, y1), min(z0, z1)], float); hi = A([max(x0, x1), max(y0, y1), max(z0, z1)], float)
        b = min(b, float((hi - lo).min()) * .49); sk = [skip[i:i + 2] for i in range(0, len(skip), 2)]
        ang = [-math.pi / 4 + math.pi / 4 * i / seg for i in range(seg)] + [0.] if b > 0 else []
        tn = [math.tan(a) for a in ang] if b > 0 else [0.]
        ts, ns = [], []
        for f, i in FACES.items():
            if f in sk: continue
            ax = i // 2; sg = 1 if i % 2 == 0 else -1; u, v = (ax + 1) % 3, (ax + 2) % 3
            pu = [(lo[u] + b, t) for t in tn] + [(hi[u] - b, -t) for t in reversed(tn)]; pv = [(lo[v] + b, t) for t in tn] + [(hi[v] - b, -t) for t in reversed(tn)]
            G = np.zeros((len(pu), len(pv), 3)); N = np.zeros_like(G)
            for a, (cu, tu) in enumerate(pu):
                for c, (cv, tv) in enumerate(pv):
                    d = np.zeros(3); d[ax] = sg; d[u] = tu; d[v] = tv; d /= np.linalg.norm(d); p = np.zeros(3); p[ax] = hi[ax] - b if sg > 0 else lo[ax] + b; p[u] = cu; p[v] = cv
                    G[a, c] = p + d * b
                    if seg == 1: d = np.zeros(3); d[ax] = sg   # face weighted: chamfer blends between face normals
                    if seg == 1 and b > 0 and (tu != 0 or tv != 0): e = np.zeros(3); e[ax] = sg; e[u] = tu; e[v] = tv; d = unit(e)
                    N[a, c] = d
            a, b_, c, d = G[:-1, :-1], G[1:, :-1], G[1:, 1:], G[:-1, 1:]; na, nb, nc, nd = N[:-1, :-1], N[1:, :-1], N[1:, 1:], N[:-1, 1:]
            q = np.concatenate([np.stack([a, b_, c], 2).reshape(-1, 3, 3), np.stack([a, c, d], 2).reshape(-1, 3, 3)]); m = np.concatenate([np.stack([na, nb, nc], 2).reshape(-1, 3, 3), np.stack([na, nc, nd], 2).reshape(-1, 3, 3)])
            if sg < 0: q = q[:, ::-1]; m = m[:, ::-1]
            ts.append(q); ns.append(m)
        s.add(np.concatenate(ts), mat, np.concatenate(ns), w=w)
    def cbox(s, cx, cy, cz, sx, sy, sz, mat, **k): s.box(cx - sx / 2, cy - sy / 2, cz - sz / 2, cx + sx / 2, cy + sy / 2, cz + sz / 2, mat, **k)
    # -- surface of revolution around local y. profile [(r,y)...] bottom->top outside; crease degrees
    def lathe(s, prof, mat, seg=24, crease=35, a0=0., a1=360., w=1., uvs=1., flip=False):
        P = A(prof, float); d = np.diff(P, axis=0); L = np.linalg.norm(d, axis=1); keep = L > 1e-6; nr = np.stack([d[:, 1], -d[:, 0]], -1) / np.maximum(L, 1e-9)[:, None]
        cu = np.concatenate([[0], np.cumsum(L)]); rm = P[:, 0].max(); th = np.radians(np.linspace(a0, a1, seg + 1)); C, S = np.cos(th), np.sin(th); cos = math.cos(math.radians(crease))
        T3, N3, U = [], [], []
        for i in range(len(d)):
            if not keep[i]: continue
            n0 = n1 = nr[i]
            if i > 0 and keep[i - 1] and nr[i] @ nr[i - 1] > cos: n0 = unit(nr[i] + nr[i - 1])
            if i + 1 < len(d) and keep[i + 1] and nr[i] @ nr[i + 1] > cos: n1 = unit(nr[i] + nr[i + 1])
            pt = lambda r, y, c, s_: np.stack([r * c, np.full_like(c, y), r * s_], -1); a, b = P[i], P[i + 1]
            p00, p01, p10, p11 = pt(*a, C[:-1], S[:-1]), pt(*a, C[1:], S[1:]), pt(*b, C[:-1], S[:-1]), pt(*b, C[1:], S[1:])
            m00, m01, m10, m11 = pt(*n0, C[:-1], S[:-1]), pt(*n0, C[1:], S[1:]), pt(*n1, C[:-1], S[:-1]), pt(*n1, C[1:], S[1:])
            uu = -th * rm; uvp = lambda u, v: np.stack([u, np.full_like(u, v)], -1); v0, v1 = cu[i], cu[i + 1]
            T3 += [np.stack([p00, p10, p11], 1), np.stack([p00, p11, p01], 1)]; N3 += [np.stack([m00, m10, m11], 1), np.stack([m00, m11, m01], 1)]
            U += [np.stack([uvp(uu[:-1], v0), uvp(uu[:-1], v1), uvp(uu[1:], v1)], 1), np.stack([uvp(uu[:-1], v0), uvp(uu[1:], v1), uvp(uu[1:], v0)], 1)]
        t, n, u = np.concatenate(T3), np.concatenate(N3), np.concatenate(U)
        if flip: t, n, u = t[:, ::-1], -n[:, ::-1], u[:, ::-1]
        s.add(t, mat, n, uv=u * uvs, uv2=u, w=w)
    def cyl(s, x, y0, z, r, h, mat, seg=20, b=.01, cap=True, w=1., bot=False):
        with s.at(T(x, y0, z)):
            pr = [(r, 0), (r, h - b), (r - b, h)] if b else [(r, 0), (r, h)]
            if bot: pr = [(r - b, 0), (r, b)] + pr[1:]
            s.lathe(pr, mat, seg, w=w, crease=50)
            if cap: s.flat(circle(0, 0, r - b, seg), '+y', h, mat, w=w)
            if bot: s.flat(circle(0, 0, r - b, seg), '-y', 0, mat, w=w)
    def sphere(s, x, y, z, r, mat, seg=20, rings=10, w=1., sy=1.):
        with s.at(T(x, y, z)): s.lathe([(max(1e-5, r * math.sin(math.pi * i / rings)), -r * sy * math.cos(math.pi * i / rings)) for i in range(rings + 1)], mat, seg, crease=80, w=w)
    # -- tube along a 3d path
    def tube(s, path, r, mat, sides=8, closed=False, caps=True, w=1., smooth=True):
        P = A(path, float); k = len(P)
        if closed: P = np.concatenate([P, P[:1]]); k += 1
        d = unit(np.diff(P, axis=0)); tn = np.concatenate([d[:1], unit(d[1:] + d[:-1]), d[-1:]])
        if closed: tn[0] = tn[-1] = unit(d[0] + d[-1])
        up = A([0, 1., 0]) if abs(tn[0][1]) < .9 else A([1., 0, 0]); X = unit(np.cross(up, tn[0])); fr = [X]
        for i in range(1, k): X = unit(X - tn[i] * (X @ tn[i])); fr.append(X)
        fr = A(fr); Y = np.cross(tn, fr); th = np.arange(sides + 1) * 2 * math.pi / sides
        st = np.ones(k); st[1:-1] = 1 / np.clip((tn[1:-1] * d[:-1]).sum(1), .5, 1)
        N = fr[:, None] * np.cos(th)[None, :, None] + Y[:, None] * np.sin(th)[None, :, None]; V = P[:, None] + N * r * st[:, None, None]
        L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]); U = np.stack(np.broadcast_arrays(L[:, None], th[None] * r), -1)
        f = lambda G: np.concatenate([np.stack([G[:-1, :-1], G[:-1, 1:], G[1:, 1:]], 2).reshape(-1, 3, G.shape[-1]), np.stack([G[:-1, :-1], G[1:, 1:], G[1:, :-1]], 2).reshape(-1, 3, G.shape[-1])])
        t = f(V); g = np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]); n = f(N); fl = (g * n.sum(1)).sum(1).mean() < 0; u = f(U)
        if fl: t, n, u = t[:, ::-1], n[:, ::-1], u[:, ::-1]
        s.add(t, mat, n, uv=u, uv2=u, w=w)
        if caps and not closed:
            for i, sg in ((0, -1), (k - 1, 1)):
                q = A([[P[i], V[i, j], V[i, j + 1]] for j in range(sides)]); g = np.cross(q[0, 1] - q[0, 0], q[0, 2] - q[0, 0])
                s.add(q if g @ tn[i] * sg > 0 else q[:, ::-1], mat, w=w)
    # -- horizontal moulding: 2d path (x,z), profile [(out,up)], 'out' = right hand side of travel direction seen from above
    def sweep(s, path, y, prof, mat, closed=False, w=1., crease=35, psm=30, mats=None):
        P = A(path, float); k = len(P)
        if closed: d = unit(np.roll(P, -1, 0) - P); pd = np.roll(d, 1, 0); nd = d
        else: d0 = unit(np.diff(P, axis=0)); nd = np.concatenate([d0, d0[-1:]]); pd = np.concatenate([d0[:1], d0])
        rt = lambda v: np.stack([-v[:, 1], v[:, 0]], -1)
        np_, nn = rt(pd), rt(nd); m = unit(np_ + nn); m = m / np.clip((m * nn).sum(1), .3, 1)[:, None]
        Q = A(prof, float); e = np.diff(Q, axis=0); L = np.linalg.norm(e, axis=1); pn = np.stack([e[:, 1], -e[:, 0]], -1) / np.maximum(L, 1e-9)[:, None]; cc = math.cos(math.radians(crease)); cp = math.cos(math.radians(psm)); cum = np.concatenate([[0], np.cumsum(L)])
        segs = k if closed else k - 1; dist = 0.; group = None
        for i in range(segs):
            j = (i + 1) % k; ln = float(np.linalg.norm(P[j] - P[i])); a_s = (np_[i] @ nn[i]) > cp; b_s = (np_[j] @ nn[j]) > cp
            na = unit(np_[i] + nn[i]) if a_s and (closed or i > 0) else nn[i]; nb = unit(np_[j] + nn[j]) if b_s and (closed or j < k - 1) else nn[i]
            t, n, u, mm = [], [], [], []
            for q in range(len(e)):
                if L[q] < 1e-6: continue
                n0 = n1 = pn[q]
                if q > 0 and pn[q] @ pn[q - 1] > cc: n0 = unit(pn[q] + pn[q - 1])
                if q + 1 < len(e) and pn[q] @ pn[q + 1] > cc: n1 = unit(pn[q] + pn[q + 1])
                pt = lambda v, r: A([P[v][0] + m[v][0] * r[0], y + r[1], P[v][1] + m[v][1] * r[0]]); nr = lambda v, r: A([v[0] * r[0], r[1], v[1] * r[0]])
                a, b, c, f = pt(i, Q[q]), pt(j, Q[q]), pt(j, Q[q + 1]), pt(i, Q[q + 1]); q0, q1 = cum[q], cum[q + 1]
                tt = [[a, b, c], [a, c, f]]; nn_ = [[nr(na, n0), nr(nb, n0), nr(nb, n1)], [nr(na, n0), nr(nb, n1), nr(na, n1)]]; uu = [[(dist, q0), (dist + ln, q0), (dist + ln, q1)], [(dist, q0), (dist + ln, q1), (dist, q1)]]
                g = np.cross(tt[0][1] - tt[0][0], tt[0][2] - tt[0][0])
                if g @ (nn_[0][0] + nn_[0][1] + nn_[0][2]) < 0: tt, nn_, uu = [x[::-1] for x in tt], [x[::-1] for x in nn_], [x[::-1] for x in uu]
                t += tt; n += nn_; u += uu; mm += [q, q]
            # smooth curves share a chart: detect via tiny segments
            if mats: 
                t, n, u, mm = A(t), A(n), A(u), A(mm)
                for mt in dict.fromkeys(mats): sel = A([mats[x] == mt for x in mm]); s.add(t[sel], mt, n[sel], uv=u[sel], uv2=u[sel], w=w)
            else: s.add(t, mat, n, uv=u, uv2=u, w=w)
            if ln < .45 and s.name and len(s.c) > 1 and group is not None and not mats: s.c[-1][:] = group
            else: group = s.c[-1][0] if ln < .45 and not mats else None
            dist += ln
    # -- lights: kind area/disk/spot/point/sun ; d = direction ; layer main/emer/day
    def light(s, kind, pos, color, power, layer='main', size=(1, 1), d=(0, -1, 0), spread=180, fixture=False, u=(1, 0, 0), angle=60, blend=.6, fi=None):
        M = s.stack[-1]; r = M[:3, :3]
        s.lights.append(dict(kind=kind, pos=[float(v) for v in s.xp(pos)], color=color, power=float(power), layer=layer, size=list(size), d=[float(v) for v in r @ A(d, float)], u=[float(v) for v in r @ A(u, float)], spread=spread, angle=angle, blend=blend, fixture=bool(fixture), fi=fi))
    # ------------------------------------------------------------ finalize
    def arrays(s, tiles):
        t = np.concatenate(s.t); n = np.concatenate(s.n); u = np.concatenate(s.u); u2 = np.concatenate(s.u2); m = np.concatenate(s.m); w = np.concatenate(s.w); c = np.concatenate(s.c); p = np.concatenate(s.p)
        g = unit(np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0])); ag = np.abs(g) * A([1.0, 1.0005, 1.001]); ax = ag.argmax(1)
        nan = ~np.isfinite(u).all(axis=(1, 2)); ro = np.isinf(u[:, 0, 0]); X, Y, Z = t[..., 0], t[..., 1], t[..., 2]
        U = np.where((ax == 1)[:, None], X, np.where((ax == 0)[:, None], -Z * np.sign(g[:, :1]), X * np.sign(g[:, 2:3]))); V = np.where((ax == 1)[:, None], -Z, Y)
        V = np.where(((ax == 1) & (g[:, 1] < 0))[:, None], Z, V)
        pr = np.stack([U, V], -1); pr[ro] = pr[ro][..., ::-1]; u = np.where(nan[:, None, None], pr, u)
        tl = A([tiles(x) for x in s.mats])[m]; u = u / tl[:, None, None]
        # shift uv close to origin per part (precision) : skip, coordinates are < 100
        # charts for the rest: same part, same dominant signed axis, sharing an edge
        auto = np.where(c == 0)[0]; chart = c.copy()
        if len(auto):
            q = np.round(t[auto] * 5000).astype(np.int64).reshape(-1, 3); key = np.concatenate([q, np.repeat(p[auto], 3)[:, None]], 1); _, vid = np.unique(key, axis=0, return_inverse=True); vid = vid.reshape(-1, 3)
            sx = ax[auto] * 2 + (np.take_along_axis(g[auto], ax[auto][:, None], 1)[:, 0] > 0); k = len(auto)
            e = np.concatenate([vid[:, [0, 1]], vid[:, [1, 2]], vid[:, [2, 0]]]); e.sort(1); fi = np.tile(np.arange(k), 3); sx3 = np.tile(sx, 3); ek = np.concatenate([e, sx3[:, None]], 1)
            o = np.lexsort(ek.T); eo = ek[o]; fo = fi[o]; same = (eo[1:] == eo[:-1]).all(1)
            G = coo_matrix((np.ones(same.sum()), (fo[:-1][same], fo[1:][same])), shape=(k, k)); _, lab = connected_components(G, directed=False); chart[auto] = lab + s.nchart + 10
        ids, chart = np.unique(chart, return_inverse=True); nc = len(ids); own = np.isfinite(u2).all(axis=(1, 2))
        area = np.linalg.norm(np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]), axis=1) / 2
        an = np.zeros((nc, 3)); np.add.at(an, chart, g * area[:, None]); an = unit(an); dt = (g * an[chart]).sum(1); mn = np.full(nc, 1.); np.minimum.at(mn, chart, dt)
        bad = (mn < .15) | (np.linalg.norm(an, axis=1) < .5); snap = np.zeros((nc, 3)); np.add.at(snap, chart, np.eye(3)[ax] * np.sign(np.take_along_axis(g, ax[:, None], 1))); an[bad] = unit(snap[bad])
        up = np.where((np.abs(an[:, 1]) > .99)[:, None], A([[0, 0, 1.]]), A([[0, 1., 0]])); uu = unit(np.cross(up, an)); vv = np.cross(an, uu)
        pl = np.stack([(t * uu[chart][:, None]).sum(-1), (t * vv[chart][:, None]).sum(-1)], -1); L = np.where(own[:, None, None], u2, pl)
        # try PCA alignment for slanted charts
        def bb(L):
            lo = np.full((nc, 2), 1e9); hi = -lo
            for j in range(3): np.minimum.at(lo, chart, L[:, j]); np.maximum.at(hi, chart, L[:, j])
            return lo, hi
        lo, hi = bb(L); mid = (lo + hi) / 2; q = (L - mid[chart][:, None]); cv = np.zeros((nc, 2, 2)); np.add.at(cv, chart, np.einsum('fij,fik->fjk', q, q))
        th = .5 * np.arctan2(2 * cv[:, 0, 1], cv[:, 0, 0] - cv[:, 1, 1]); R = np.stack([np.stack([np.cos(th), np.sin(th)], -1), np.stack([-np.sin(th), np.cos(th)], -1)], 1); L2 = np.einsum('fab,fvb->fva', R[chart], q)
        lo2, hi2 = bb(L2); use = (hi2 - lo2).prod(1) < .8 * (hi - lo).prod(1); L = np.where(use[chart][:, None, None], L2, L); lo = np.where(use[:, None], lo2, lo); hi = np.where(use[:, None], hi2, hi)
        cw = np.zeros(nc); np.maximum.at(cw, chart, w); cw = np.maximum(cw, 1e-3); sz = np.maximum(hi - lo, 1e-5)
        return dict(o=np.concatenate(s.o), t=t, n=n, u=u, m=m, p=p, g=g, chart=chart, L=L, lo=lo, sz=sz, cw=cw)
    def pack(s, a, size, pad=2):
        sz, cw = a['sz'], a['cw']; nc = len(sz)
        def dims(d): 
            px = np.maximum(np.ceil(sz * (d * cw)[:, None] - .05), 2).astype(int); return px
        def attempt(d):
            px = dims(d); 
            if (px > size - 2 * pad).any(): px = np.minimum(px, size - 2 * pad)
            rot = px[:, 1] > px[:, 0]; W = np.where(rot, px[:, 1], px[:, 0]) + 2 * pad; H = np.where(rot, px[:, 0], px[:, 1]) + 2 * pad
            if (W * H).sum() > size * size * .985: return None
            order = np.lexsort((-W, -H)); pos = np.zeros((nc, 2), int); sky = [[0, 0, size]]   # x,y,w
            for i in order:
                w_, h_ = int(W[i]), int(H[i]); best = None
                for r in range(len(sky)):
                    x = sky[r][0]
                    if x + w_ > size: break
                    y = 0; rem = w_; q = r; waste = 0
                    while rem > 0: y = max(y, sky[q][1]); rem -= sky[q][2]; q += 1
                    if y + h_ <= size and (best is None or y < best[0]): best = (y, r, x)
                    if best and best[0] == 0: break
                if best is None: return None
                y, r, x = best; pos[i] = x, y; new = [x, y + h_, w_]; q = r; rem = w_
                while rem > 0:
                    if sky[q][2] <= rem: rem -= sky[q][2]; sky.pop(q)
                    else: sky[q][0] += rem; sky[q][2] -= rem; rem = 0
                sky.insert(r, new)
                if r > 0 and sky[r - 1][1] == new[1]: sky[r - 1][2] += new[2]; sky.pop(r); r -= 1
                if r + 1 < len(sky) and sky[r + 1][1] == sky[r][1]: sky[r][2] += sky[r + 1][2]; sky.pop(r + 1)
                if len(sky) > 160:   # merge tiny steps
                    j = min(range(len(sky) - 1), key=lambda j: min(sky[j][2], sky[j + 1][2])); sky[j] = [sky[j][0], max(sky[j][1], sky[j + 1][1]), sky[j][2] + sky[j + 1][2]]; sky.pop(j + 1)
            return pos, px, rot
        hi = math.sqrt(size * size / max(1e-6, (sz.prod(1) * cw ** 2).sum())); lo = hi * .2; best = None
        for _ in range(8):
            d = (lo + hi) / 2 if best else lo
            r = attempt(d)
            if r: best = (d, r); lo = d
            else: hi = d
            if not best and r is None: hi = lo * 1.0; lo *= .6
            if best and hi / lo < 1.02: break
        d, (pos, px, rot) = best; c = a['chart']; q = (a['L'] - a['lo'][c][:, None]) / sz[c][:, None]
        r = rot[c]; q[r] = np.stack([q[r][..., 1], 1 - q[r][..., 0]], -1)
        P = np.where(rot[:, None], px[:, ::-1], px); a['u2'] = (q * P[c][:, None] + pos[c][:, None] + pad) / size; a['density'] = d; a['size'] = size; return a
