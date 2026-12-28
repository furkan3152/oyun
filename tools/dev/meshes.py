"""Reads the models of the game (binary FBX as the exporter in tools/blender writes them) without Blender or the engine: triangles in the axes of the engine, names of parts and materials, how many vertices the engine makes of them.
Used by phone_budget.py. What was read once is kept in $OW_CACHE (default: /tmp/ow-meshes) until the file changes."""
import os, struct, zlib, math
import numpy as np
CACHE = os.environ.get('OW_CACHE', '/tmp/ow-meshes')

def nodes(b):
    big = struct.unpack_from('<I', b, 23)[0] >= 7500; head = '<QQQB' if big else '<IIIB'; size = struct.calcsize(head); T = {b'i': '<i4', b'd': '<f8', b'f': '<f4', b'l': '<i8', b'b': '?', b'c': 'u1'}
    def props(at, n):
        out = []
        for _ in range(n):
            t = b[at:at + 1]; at += 1
            if t in b'SR': l = struct.unpack_from('<I', b, at)[0]; out.append(b[at + 4:at + 4 + l]); at += 4 + l
            elif t in b'YCIFDL': f = {b'Y': '<h', b'C': '<?', b'I': '<i', b'F': '<f', b'D': '<d', b'L': '<q'}[t]; out.append(struct.unpack_from(f, b, at)[0]); at += struct.calcsize(f)
            else: n_, enc, l = struct.unpack_from('<III', b, at); d = b[at + 12:at + 12 + l]; out.append(np.frombuffer(zlib.decompress(d) if enc else d, T[t], n_)); at += 12 + l
        return out
    def read(at, end):
        got = []
        while at < end:
            stop, n, length, k = struct.unpack_from(head, b, at)
            if stop == 0: break
            name = b[at + size:at + size + k].decode(); p = at + size + k; got.append((name, props(p, n), read(p + length, stop))); at = stop
        return got
    return read(27, len(b))
def child(n, name): return next((c for c in n[2] if c[0] == name), None)
def euler(r):
    x, y, z = (math.radians(a) for a in r); X = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]]); Y = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]]); Z = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]]); return Z @ Y @ X

class Piece:
    """one object: P triangles x 3 x 3 in the axes of the engine, M material of each, V numbers of its vertices as the engine splits them, N, U and C normal, both pictures' places and colour of each corner"""
    __slots__ = ('name', 'P', 'M', 'V', 'N', 'U', 'C', 'mats', 'count')
def layer(g, kind, values, index, corners, width):
    l = child(g, kind)
    if not l: return np.zeros((len(corners), width))
    v = child(l, values)[1][0].reshape(-1, width); how = child(l, 'MappingInformationType')[1][0]; ix = child(l, index); i = np.arange(len(corners)) if how == b'ByPolygonVertex' else corners
    return v[ix[1][0][i]] if ix else v[i]
def read(path):
    st = os.stat(path); key = f'{CACHE}/{os.path.basename(path)}.z.{st.st_size}.{int(st.st_mtime)}.npz'
    if os.path.exists(key):
        z = np.load(key, allow_pickle=False); out = []
        for i, n in enumerate(z['names']): p = Piece(); p.name = str(n); p.P = z[f'P{i}']; p.M = z[f'M{i}']; p.V = z[f'V{i}']; p.N = z[f'N{i}']; p.U = z[f'U{i}']; p.C = z[f'C{i}']; p.mats = [str(m) for m in z[f'm{i}']]; p.count = int(p.V.max()) + 1 if p.V.size else 0; out.append(p)
        return out
    top = nodes(open(path, 'rb').read()); obj = next(n for n in top if n[0] == 'Objects'); con = next(n for n in top if n[0] == 'Connections'); geo = {}; model = {}; mat = {}
    for n in obj[2]: {'Geometry': geo, 'Model': model, 'Material': mat}.get(n[0], {})[n[1][0]] = n
    up = {}; mats = {}
    for c in con[2]:
        a, b = c[1][1], c[1][2]
        if a in geo or a in model: up[a] = b
        elif a in mat: mats.setdefault(b, []).append(mat[a][1][1].split(b'\0')[0].decode())
    unit = 1.0
    for n in top:
        if n[0] == 'GlobalSettings':
            for p in child(n, 'Properties70')[2]:
                if p[1][0] == b'UnitScaleFactor': unit = p[1][4] / 100
    def place(i):
        if i not in model: return np.eye(4)
        t, r, s = (0, 0, 0), (0, 0, 0), (1, 1, 1); q = child(model[i], 'Properties70')
        for p in q[2] if q else []:
            if p[1][0] == b'Lcl Translation': t = p[1][4:7]
            elif p[1][0] == b'Lcl Rotation': r = p[1][4:7]
            elif p[1][0] == b'Lcl Scaling': s = p[1][4:7]
        m = np.eye(4); m[:3, :3] = euler(r) * np.array(s); m[:3, 3] = t; return place(up.get(i, 0)) @ m
    out = []
    for gi, g in geo.items():
        m = place(up[gi]); pts = child(g, 'Vertices')[1][0].reshape(-1, 3) @ m[:3, :3].T + m[:3, 3]; ix = child(g, 'PolygonVertexIndex')[1][0]; ends = ix < 0; c = np.where(ends, -ix - 1, ix); poly = np.concatenate([[0], np.cumsum(ends)[:-1]]); start = np.flatnonzero(np.concatenate([[True], ends[:-1]])); size = np.diff(np.append(start, len(ix))); tri = []; who = []
        for k in np.unique(size):
            f = np.flatnonzero(size == k)
            for j in range(1, k - 1): tri.append(np.stack([start[f], start[f] + j, start[f] + j + 1], 1)); who.append(f)
        tri = np.concatenate(tri); who = np.concatenate(who); o = np.argsort(who, kind='stable'); tri, who = tri[o], who[o]; lm = child(g, 'LayerElementMaterial'); mm = child(lm, 'Materials')[1][0] if lm else np.zeros(1, int); M = mm[who] if len(mm) > 1 else np.zeros(len(who), int) + mm[0]
        N = layer(g, 'LayerElementNormal', 'Normals', 'NormalsIndex', c, 3); uv = [n for n in g[2] if n[0] == 'LayerElementUV']; U = [layer((0, 0, [u]), 'LayerElementUV', 'UV', 'UVIndex', c, 2) for u in uv]; col = layer(g, 'LayerElementColor', 'Colors', 'ColorIndex', c, 4)
        full = np.concatenate([pts[c] * 5000, N * 200] + [u * 8000 for u in U] + [col * 250], 1).round().astype(np.int64); _, V = np.unique(full.view([('', full.dtype)] * full.shape[1]).ravel(), return_inverse=True); p = Piece(); p.name = model[up[gi]][1][1].split(b'\0')[0].decode() if up[gi] in model else ''; tri = tri[:, [0, 2, 1]]; p.P = (pts[c][tri] * [-1, 1, 1] * unit).astype(np.float32); p.M = M.astype(np.int16); p.V = V.ravel()[tri].astype(np.int32); w = N @ m[:3, :3].T * [-1, 1, 1]; p.N = np.rint(w / np.maximum(np.linalg.norm(w, axis=1, keepdims=True), 1e-12) * 127).astype(np.int8)[tri]; p.U = np.concatenate([*U[:2], np.zeros((len(c), 4))], 1)[:, :4].astype(np.float32)[tri]; p.C = (np.clip(col[:, :3], 0, 1) * 255 + .5).astype(np.uint8)[tri]; p.mats = mats.get(up[gi], ['mat_wall_cream']); p.count = int(V.max()) + 1; out.append(p)
    os.makedirs(CACHE, exist_ok=True); d = {'names': np.array([p.name for p in out])}
    for i, p in enumerate(out): d.update({f'P{i}': p.P, f'M{i}': p.M, f'V{i}': p.V, f'N{i}': p.N, f'U{i}': p.U, f'C{i}': p.C, f'm{i}': np.array(p.mats)})
    np.savez_compressed(key, **d); return out
