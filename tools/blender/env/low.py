"""Rooms with fewer triangles and fewer materials for the weakest phones: <zone>_low.fbx beside every room of more than 7,000 triangles.   python3 low.py [zone ...]
Which materials become one: lib/lean.py. The bedroom keeps its own: there every material is looked at for minutes.
Made from the cached room (build.py), so run it again after build.py, then manifest.py. Same light maps (no new bake), same names of parts. What is large stays exactly where it is: open edges of large pieces do not move, so no crack opens. Needs meshoptimizer.
Every room is looked at afterwards: rays from the places where people stand, against the full room. More than two in a thousand that see something else and the room is not written."""
import os, sys, json, math; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy, numpy as np, meshoptimizer as mo
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from lib import blend, lean
from lib.arch import L, CACHE
import build; build.registry()      # the rooms have materials of their own
import ctypes as ct; from meshoptimizer._loader import lib as _l; _u, _f, _s = ct.POINTER(ct.c_uint), ct.POINTER(ct.c_float), ct.c_size_t
_l.meshopt_simplifyWithAttributes.argtypes = [_u, _u, _s, _f, _s, _s, _f, _s, _f, _s, ct.POINTER(ct.c_ubyte), _s, ct.c_float, ct.c_uint, _f]; _l.meshopt_simplifyWithAttributes.restype = _s      # the package forgets to say it
ENV = blend.ART + '/Env'; MANY, LARGE, SHARE, SMALLER, OFF, WRONG = 7000, 25000, .22, .38, (.005, .009, .014, .02, .028, .036), .003      # from how many triangles on; from how many it is a large room; what is wanted of a large and of a smaller one; metres a small surface may move, the first that is enough; share of the rays
MORE = dict(cat_ring=.008)      # hangs high over the hall, nobody stands beside it
WRITTEN = .008    # metres the edge of a letter may move
CLOSE = dict(bedroom=(.001,), cat_ring=(.005, .009, .014), concourse_g=(.009, .014, .018), concourse_f=(.009, .014, .018))      # seen from an arm's length for minutes
def read(o, names):
    me = o.data; g = lambda s, at, w, ty: (lambda x: (s.foreach_get(at, x), x)[1])(np.empty(len(s) * w, ty)); n = len(me.polygons); vi = g(me.loops, 'vertex_index', 1, np.int32); [names.append(m.name) for m in me.materials if m.name not in names]
    P = g(me.vertices, 'co', 3, np.float32).reshape(-1, 3)[vi]; N = g(me.corner_normals, 'vector', 3, np.float32).reshape(-1, 3); U, W = (g(me.uv_layers[k].data, 'uv', 2, np.float32).reshape(-1, 2) for k in (0, 1)); m = np.array([names.index(m.name) for m in me.materials])[g(me.polygons, 'material_index', 1, np.int32)]
    return np.c_[P, N, U, W, np.repeat(m, 3)].reshape(n, 3, 11)
def groups(F, n):
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
    a = np.r_[F[:, 0], F[:, 1]]; b = np.r_[F[:, 1], F[:, 2]]; return connected_components(coo_matrix((np.ones(len(a), np.int8), (a, b)), shape=(n, n)), False)[1]
def body(P, g, n):
    a = P - P.mean((0, 1)); return np.abs(np.bincount(g, np.einsum('ij,ij->i', a[:, 0], np.cross(a[:, 1], a[:, 2])) / 6, n))
def fewer(T, share, off, seen=()):
    """a rod or a slat that would turn into a blade of paper is done again with less freedom, at last it stays as it is. So is what glows or is written (seen: numbers of those materials) when it loses surface, a bulb or a letter that would vanish"""
    def piece(X): _, F = np.unique(np.round(X[..., :3].reshape(-1, 3) * 5000).astype(np.int64), axis=0, return_inverse=True); return F.reshape(-1, 3)
    F = piece(T); g = groups(F, F.max() + 1)[F[:, 0]]; T = np.concatenate([T, np.repeat(g[:, None, None], 3, 1)], 2); n = g.max() + 1; was = body(T[..., :3].astype(float), g, n); lo = np.full((n, 3), 1e9); hi = -lo; np.minimum.at(lo, np.repeat(g, 3), T[..., :3].reshape(-1, 3)); np.maximum.at(hi, np.repeat(g, 3), T[..., :3].reshape(-1, 3)); area = np.bincount(g, np.linalg.norm(np.cross(T[:, 1, :3] - T[:, 0, :3], T[:, 2, :3] - T[:, 0, :3]), axis=1) / 2, n); slim = (2 * was / np.maximum(area, 1e-9) < .06) & (np.linalg.norm(hi - lo, axis=1) > .25) & (was > 1e-7); spoken = np.bincount(g, np.isin(T[:, 0, 10], list(seen)), n) > 0; large = np.linalg.norm(hi - lo, axis=1) > .12; sheet = lambda X, h: np.bincount(h, np.linalg.norm(np.cross(X[:, 1, :3] - X[:, 0, :3], X[:, 2, :3] - X[:, 0, :3]), axis=1) / 2, n)
    out = []; e = 0
    for part, free, want in ((T[~spoken[g]], off, share), (T[spoken[g]], min(off, WRITTEN), .1)):
        for k in (1, .4, .15):
            if not len(part): break
            low, err = reduce_(part, want if k == 1 else .1, free * k); e = max(e, err); h = low[:, 0, 11].astype(int); poor = slim & (body(low[..., :3].astype(float), h, n) < .55 * was) | (spoken | large) & (sheet(low, h) < np.where(spoken, .6, .3) * area); poor &= np.bincount(part[:, 0, 11].astype(int), minlength=n) > 0; out.append(low[~poor[h]]); part = part[poor[part[:, 0, 11].astype(int)]]
        out.append(part)
    return np.concatenate(out)[..., :11], e
def reduce_(T, share, off):
    c = T.reshape(-1, 12); k = np.c_[np.round(c[:, :3] * 5000), np.round(c[:, 3:6] * 60), np.round(c[:, 6:8] * 2000), np.round(c[:, 8:10] * 20000), c[:, 10:]].astype(np.int64); _, one, F = np.unique(k, axis=0, return_index=True, return_inverse=True); V = c[one]; F = F.reshape(-1, 3)
    _, w = np.unique(np.round(V[:, :3] * 5000).astype(np.int64), axis=0, return_inverse=True); w = w.ravel(); G = w[F]; e = np.sort(np.stack([G, np.roll(G, -1, 1)], 2).reshape(-1, 2), 1); _, inv, cnt = np.unique(e, axis=0, return_inverse=True, return_counts=True); open_ = e[cnt[inv.ravel()] == 1].ravel()
    g = groups(G, w.max() + 1)[w]; lo = np.full((g.max() + 1, 3), 1e9); hi = -lo; np.minimum.at(lo, g, V[:, :3]); np.maximum.at(hi, g, V[:, :3]); large = (hi - lo).max(1)[g] > .8; edge = np.zeros(w.max() + 1, bool); edge[open_] = True; lock = (edge[w] & large).astype(np.uint8)
    A = V[:, 3:10].astype(np.float32).copy(order='C'); out = np.zeros(F.size, np.uint32); err = np.zeros(1, np.float32); n = mo.simplify_with_attributes(out, F.astype(np.uint32).ravel(), V[:, :3].astype(np.float32).copy(order='C'), A, np.array([.02, .02, .02, .02, .02, 40, 40], np.float32), vertex_lock=lock, target_index_count=int(len(F) * share) * 3, target_error=off, options=mo.SIMPLIFY_ERROR_ABSOLUTE, result_error=err)
    return V[out[:n].reshape(-1, 3)], float(err[0])
def thinner(T, leaf):
    """a leaf has two skins on the same points, which nothing else here may touch: the upper one gets fewer triangles, the lower one the same with its own light"""
    if not leaf.any(): return T
    q = T[leaf]; _, F = np.unique(np.round(q[..., :3].reshape(-1, 3) * 5000).astype(np.int64), axis=0, return_inverse=True); F = F.reshape(-1, 3); _, twin = np.unique(np.sort(F, 1), axis=0, return_inverse=True); twin = twin.ravel(); o = np.argsort(twin, kind='stable'); first = np.ones(len(o), bool); first[1:] = twin[o][1:] != twin[o][:-1]; top = np.zeros(len(q), bool); top[o[first]] = True
    if top.sum() * 2 != len(q): return T
    g = groups(F, F.max() + 1)[F[:, 0]]; out = [T[~leaf]]
    for k in np.unique(g):
        a, A, b, B = q[(g == k) & top], F[(g == k) & top], q[(g == k) & ~top], F[(g == k) & ~top]; u, V = np.unique(A, return_inverse=True); at = np.zeros((len(u), 11)); at[V.ravel()] = a.reshape(-1, 11); under = np.zeros((len(u), 11)); under[np.searchsorted(u, B.ravel())] = b.reshape(-1, 11); r = np.zeros(A.size, np.uint32)
        n = mo.simplify(r, V.astype(np.uint32).ravel(), at[:, :3].astype(np.float32).copy(order='C'), target_index_count=18, target_error=.05, options=mo.SIMPLIFY_ERROR_ABSOLUTE); r = r[:n].reshape(-1, 3)
        if not n: out += [a, b]; continue
        out += [at[r], under[r[:, ::-1]]]
    return np.concatenate(out).astype(T.dtype)
def tree(T): return BVHTree.FromPolygons(T[..., :3].reshape(-1, 3).tolist(), np.arange(len(T) * 3).reshape(-1, 3).tolist())
def compare(a, b, mats=()):
    """share of the rays from standing height that end somewhere else"""
    r = np.random.default_rng(3); A, B = tree(a), tree(b); lo, hi = a[..., :3].min((0, 1)), a[..., :3].max((0, 1)); n = bad = hole = 0; eyes = 0; where = {}
    for _ in range(4000):
        p = Vector((r.uniform(lo[0], hi[0]), r.uniform(lo[1], hi[1]), r.uniform(lo[2] + 1.9, hi[2] - .1))); h = A.ray_cast(p, Vector((0, 0, -1)))
        if h[0] is None or p.z - h[0].z < 1.8 or h[1].z < .9: continue
        q = h[0] + Vector((0, 0, 1.55)); eyes += 1
        for d in r.normal(size=(300, 3)):
            d = Vector(d).normalized(); x, y = A.ray_cast(q, d), B.ray_cast(q, d)
            if x[0] is None: continue
            n += 1; hole += y[0] is None
            if y[0] is None and mats: k = mats[int(a[x[2], 0, 10])]; where[k] = where.get(k, 0) + 1
            bad += y[0] is None or abs(x[3] - y[3]) > .04 + .01 * x[3]
        if eyes >= 60: break
    return bad / max(1, n), hole / max(1, n), f'{n}' + (f'; {where}' if where else '')
def main():
    names = [a for a in sys.argv[1:] if a[:2] != '--'] or [f[:-5] for f in sorted(os.listdir(CACHE + '/zones')) if f.endswith('.json') and json.load(open(f'{CACHE}/zones/{f}'))['tris'] > MANY]
    for z in names:
        bpy.ops.wm.open_mainfile(filepath=f'{CACHE}/zones/{z}.blend'); j = json.load(open(f'{CACHE}/zones/{z}.json')); obs = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.name in j['objects']]; empties = [o for o in bpy.context.scene.objects if o.type == 'EMPTY']; big = 'parts' in j; mats = []; room = [o for o in obs if big or o.name == z]; full = np.concatenate([read(o, mats) for o in room]); best = None; before = len(full); full = full if z == 'bedroom' else thinner(full, np.array(['leaf' in m for m in mats])[full[:, 0, 10].astype(int)]); WRONG_ = MORE.get(z, WRONG); SHARE_ = SHARE if len(full) > LARGE else SMALLER
        spoken = [i for i, m in enumerate(mats) if m.startswith('emi_') or m in lean.KEEP]
        for off in CLOSE.get(z, OFF):
            low, err = fewer(full, SHARE_, off, spoken); bad, hole, n = compare(full, low, mats)
            if best is None or bad <= WRONG_ and len(low) < len(best[0]): best = low, err, bad, hole, n
            if bad > WRONG_ or len(low) < len(full) * (SHARE_ + .02): break
        low, err, bad, hole, n = best; print(f'{z:20} {before} -> {len(low)}  moved {err * 1000:.1f} mm  other {bad * 1000:.2f}, holes {hole * 1000:.2f} of 1000 rays ({n})', flush=True)
        if bad > WRONG_ or z == 'bedroom' and len(low) > .75 * len(full) or '--dry' in sys.argv: print('   not written'); continue
        own = {o.name: (o, fewer(read(o, mats), .4, .003, [i for i, m in enumerate(mats) if m.startswith('emi_')])[0]) for o in obs if o not in room}; new = []; lay = lambda x: np.stack([x[..., 0], x[..., 2], -x[..., 1]], -1).astype(float)
        def mesh(T, rect, name):
            c = T.reshape(-1, 11); _, p = np.unique(np.round(np.c_[c[:, :3] * 5000, c[:, 3:6] * 60, c[:, 6:8] * 2000, c[:, 8:10] * 20000, c[:, 10]]).astype(np.int64), axis=0, return_inverse=True); return blend.to_objects(dict(t=lay(T[..., :3]), n=lay(T[..., 3:6]), u=T[..., 6:8], u2=T[..., 8:10], m=T[:, 0, 10].astype(int), p=p.reshape(-1, 3), o=np.zeros(len(T), int)), name, mats, rect)
        for i, o in enumerate(obs): o.name = f'full_{i}'; o.data.name = f'fullm_{i}'
        r = L['rooms'][z]['rect'] if big else None; new += mesh(low, r, z)
        for k, (o, T) in own.items(): q = mesh(T, None, k); q[0].matrix_world = o.matrix_world; new += q
        if z != 'bedroom': old = len({m for o in new if o.type == 'MESH' for m in o.data.materials}); lean.join(new); print('   materials', old, '->', len({m for o in new if o.type == 'MESH' for m in o.data.materials}), flush=True)
        want = {o for o in j['objects']}; have = {o.name for o in new} | {o.name for o in empties}; assert have == want, (z, want ^ have)
        blend.export_fbx(new + empties, f'{ENV}/{z}_low.new.fbx'); os.replace(f'{ENV}/{z}_low.new.fbx', f'{ENV}/{z}_low.fbx')      # a new file: other copies of the project may hold the old one
if __name__ == '__main__': main()
