"""Shared Blender/numpy helpers for the monster generators: parts, meshes, UV raster textures, rigs, FBX, renders."""
import os, math, json
import numpy as np
import bpy, mathutils
from sdf import *

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
OUT = os.environ.get('OW_OUT') or os.path.join(REPO, 'game/Assets/Art/Chars/Monsters')     # OW_OUT: try things out without touching the game
SCR = os.environ.get('OW_SCRATCH', '/tmp/ow-work')
TMP = os.path.join(SCR, 'chars_monsters')
PREV = os.path.join(SCR, 'previews')
FONTS = os.path.join(os.path.dirname(bpy.__file__), f'{bpy.app.version[0]}.{bpy.app.version[1]}', 'datafiles', 'fonts')
for d in (OUT, TMP, PREV):
    os.makedirs(d, exist_ok=True)


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    sc.unit_settings.system = 'METRIC'
    sc.unit_settings.scale_length = 1.0
    sc.render.fps = 30
    return sc


# ================================================================= parts
class Part:
    """Geometry chunk. P verts, F faces (list of index tuples), W {bone: weights}, L local coords for texturing,
    U free parameters (n,3), mat = material key, keys {shape: displaced P}."""

    def __init__(s, P, F, mat, W=None, L=None, U=None, smooth=True, tag=''):
        s.P = np.asarray(P, np.float32)
        s.F = [tuple(int(i) for i in f) for f in F]
        s.mat = mat
        s.W = W if W is not None else {}
        s.L = s.P.copy() if L is None else np.asarray(L, np.float32)
        s.U = np.zeros((len(s.P), 3), np.float32) if U is None else np.asarray(U, np.float32)
        s.smooth = smooth
        s.tag = tag
        s.keys = {}
        s.uvscale = 1.0
        s.pre = None

    def xf(s, R, t, scale=1.0):
        R = np.asarray(R, np.float32)
        s.P = (s.P * scale) @ R.T + np.asarray(t, np.float32)
        if np.linalg.det(R) < 0:
            s.F = [f[::-1] for f in s.F]
        return s

    def rigid(s, bone):
        s.W = {bone: np.ones(len(s.P), np.float32)}
        return s

    def copy(s):
        import copy
        return copy.deepcopy(s)


def from_sdf(f, lo, hi, h, mat, relax=5, **k):
    P, Q = surface_nets(f, lo, hi, h, relax)
    return Part(P, Q, mat, **k)


def lathe(profile, seg, mat, closed=False, U_scale=1.0):
    """Revolve profile [(r, a)] about the +Y... axis: local frame x,z radial, axis = -Y (forward). a = forward distance."""
    pr = np.asarray(profile, float)
    n = len(pr)
    th = np.linspace(0, 2 * np.pi, seg, endpoint=False)
    P = np.zeros((n, seg, 3))
    U = np.zeros((n, seg, 3))
    P[..., 0] = pr[:, None, 0] * np.cos(th)
    P[..., 2] = pr[:, None, 0] * np.sin(th)
    P[..., 1] = -pr[:, None, 1]
    U[..., 0] = th
    U[..., 1] = pr[:, None, 0]
    U[..., 2] = pr[:, None, 1]
    F = []
    for i in range(n - 1 + int(closed)):
        a, b = i, (i + 1) % n
        for j in range(seg):
            k = (j + 1) % seg
            F.append((a * seg + j, a * seg + k, b * seg + k, b * seg + j))
    return Part(P.reshape(-1, 3), F, mat, U=U.reshape(-1, 3))


def sweep(C, rad, sides, mat, up=None, closed=False, flat=1.0, caps=True, normals_=None):
    """Tube along points C. rad scalar/array. normals_: per-point reference normals (section x axis)."""
    C = np.asarray(C, float)
    n = len(C)
    rad = np.broadcast_to(np.asarray(rad, float), (n,))
    if closed:
        T = np.roll(C, -1, 0) - np.roll(C, 1, 0)
    else:
        T = np.gradient(C, axis=0)
    T /= np.linalg.norm(T, axis=1, keepdims=True) + 1e-12
    if normals_ is None:
        N = np.zeros_like(C)
        a = np.array([0, 0, 1.0]) if abs(T[0, 2]) < 0.8 else np.array([1.0, 0, 0])
        if up is not None:
            a = np.asarray(up, float)
        N[0] = a - (a @ T[0]) * T[0]
        for i in range(1, n):
            N[i] = N[i - 1] - (N[i - 1] @ T[i]) * T[i]
            N[i] /= np.linalg.norm(N[i]) + 1e-12
        N[0] /= np.linalg.norm(N[0]) + 1e-12
    else:
        N = np.asarray(normals_, float)
        N = N - (N * T).sum(1, keepdims=True) * T
        N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-12
    B = np.cross(T, N)
    th = np.linspace(0, 2 * np.pi, sides, endpoint=False)
    P = C[:, None] + rad[:, None, None] * (np.cos(th)[None, :, None] * N[:, None] * flat + np.sin(th)[None, :, None] * B[:, None])
    ln = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(C, axis=0), axis=1))])
    U = np.zeros((n, sides, 3))
    U[..., 0] = th
    U[..., 1] = ln[:, None]
    U[..., 2] = rad[:, None]
    F = []
    for i in range(n - 1 + int(closed)):
        a, b = i, (i + 1) % n
        for j in range(sides):
            k = (j + 1) % sides
            F.append((a * sides + j, a * sides + k, b * sides + k, b * sides + j))
    if caps and not closed:
        F.append(tuple(range(sides))[::-1])
        F.append(tuple((n - 1) * sides + j for j in range(sides)))
    p = Part(P.reshape(-1, 3), F, mat, U=U.reshape(-1, 3))
    p.ring = np.repeat(np.arange(n), sides)
    return p


def grid(P, mat, U=None, flip=False, thick=0.0, normal=None):
    """P (a,b,3) grid surface; thick>0 -> closed slab (offset along given normals)."""
    a, b = P.shape[:2]
    idx = np.arange(a * b).reshape(a, b)
    F = np.stack([idx[:-1, :-1], idx[1:, :-1], idx[1:, 1:], idx[:-1, 1:]], -1).reshape(-1, 4)
    if flip:
        F = F[:, ::-1]
    if U is None:
        uu, vv = np.meshgrid(np.linspace(0, 1, a), np.linspace(0, 1, b), indexing='ij')
        U = np.stack([uu, vv, 0 * uu], -1)
    P = P.reshape(-1, 3)
    U = U.reshape(-1, 3)
    if thick:
        n = normal.reshape(-1, 3)
        P2 = P - n * thick
        U2 = U.copy()
        U2[:, 2] = -1
        F2 = F[:, ::-1] + a * b
        rim = np.concatenate([idx[0, :], idx[1:, -1], idx[-1, :-1][::-1], idx[1:-1, 0][::-1]])
        R = []
        for i in range(len(rim)):
            p, q = rim[i], rim[(i + 1) % len(rim)]
            r = (p, q, q + a * b, p + a * b)
            R.append(r if flip else r[::-1])
        # orientation of the rim is fixed by recalculating normals later
        return Part(np.concatenate([P, P2]), [tuple(f) for f in F] + [tuple(f) for f in F2] + R, mat,
                    U=np.concatenate([U, U2]))
    return Part(P, F, mat, U=U)


def boxsphere(n, mat):
    """Unit cube [-1,1]^3 surface grid, welded; caller deforms it."""
    pts = {}
    P = []
    F = []

    def vid(p):
        k = tuple(np.round(p, 5))
        if k not in pts:
            pts[k] = len(P)
            P.append(p)
        return pts[k]
    g = np.linspace(-1, 1, n + 1)
    for a in range(3):
        for s in (-1, 1):
            b, c = (a + 1) % 3, (a + 2) % 3
            for i in range(n):
                for j in range(n):
                    q = []
                    for (u, v) in ((g[i], g[j]), (g[i + 1], g[j]), (g[i + 1], g[j + 1]), (g[i], g[j + 1])):
                        p = np.zeros(3)
                        p[a] = s
                        p[b] = u
                        p[c] = v
                        q.append(vid(p))
                    F.append(tuple(q if s > 0 else q[::-1]))
    return Part(np.array(P), F, mat)


# ================================================================= blender mesh
def build_object(name, parts, matnames, shape_fields=None):
    """Join parts into one object. matnames: {part.mat: blender material}. Returns obj + merged arrays."""
    off = 0
    P = []
    F = []
    M = []
    ids = []
    mats = []
    for p in parts:
        P.append(p.P)
        F += [tuple(i + off for i in f) for f in p.F]
        mm = matnames[p.mat]
        if mm not in mats:
            mats.append(mm)
        M += [mats.index(mm)] * len(p.F)
        off += len(p.P)
    V = np.concatenate(P)
    me = bpy.data.meshes.new(name)
    me.from_pydata(V.tolist(), [], F)
    for m in mats:
        me.materials.append(m)
    me.polygons.foreach_set('material_index', M)
    sm = np.concatenate([np.full(len(p.F), p.smooth) for p in parts])
    me.polygons.foreach_set('use_smooth', sm)
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    # weights
    bones = sorted({b for p in parts for b in p.W})
    acc = {b: np.zeros(len(V), np.float32) for b in bones}
    off = 0
    for p in parts:
        for b, w in p.W.items():
            acc[b][off:off + len(p.P)] = w
        off += len(p.P)
    if bones:
        A = np.stack([acc[b] for b in bones], 1)
        A[A < 0.004] = 0
        if A.shape[1] > 4:
            kth = np.partition(A, -4, axis=1)[:, -4][:, None]
            A = np.where(A >= kth, A, 0)
        A /= A.sum(1, keepdims=True) + 1e-9
        for i, b in enumerate(bones):
            vg = ob.vertex_groups.new(name=b)
            w = A[:, i]
            nz = np.nonzero(w)[0]
            for val in np.unique(np.round(w[nz], 3)):
                vg.add(nz[np.round(w[nz], 3) == val].tolist(), float(val), 'REPLACE')
    keys = []
    for p in parts:
        for k in p.keys:
            if k not in keys:
                keys.append(k)
    if keys:
        ob.shape_key_add(name='Basis')
        for k in keys:
            Q = np.concatenate([p.keys.get(k, p.P) for p in parts])
            sk = ob.shape_key_add(name=k)
            sk.data.foreach_set('co', Q.astype(np.float32).ravel())
            sk.value = 0
    arr = dict(P=V, L=np.concatenate([p.L for p in parts]), U=np.concatenate([p.U for p in parts]),
               pid=np.concatenate([np.full(len(p.P), i) for i, p in enumerate(parts)]),
               fpid=np.concatenate([np.full(len(p.F), i) for i, p in enumerate(parts)]))
    me.update()
    return ob, arr


def activate(ob):
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob


def fix_normals(ob):
    activate(ob)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.object.mode_set(mode='OBJECT')


def unwrap(ob, fchart=None, angle=60, margin=0.004, fscale=None, prerotate=False, skip=None):
    """fchart: per-face chart ids -> seams at chart borders + unwrap; else smart project. fscale: per-face uv density.
    skip: per-face, these get no place of their own (the others lie as if they were not there)."""
    me = ob.data
    if not me.uv_layers:
        me.uv_layers.new(name='UVMap')
    activate(ob)
    if fchart is not None:
        ef = {}
        for p in me.polygons:
            for ek in p.edge_keys:
                ef.setdefault(ek, []).append(fchart[p.index])
        seam = np.zeros(len(me.edges), bool)
        for i, e in enumerate(me.edges):
            c = ef.get(tuple(sorted(e.vertices)), [])
            seam[i] = len(c) != 2 or c[0] != c[1]
        a = me.attributes.get('uv_seam') or me.attributes.new('uv_seam', 'BOOLEAN', 'EDGE')
        a.data.foreach_set('value', seam)
    if skip is not None:
        me.polygons.foreach_set('hide', np.asarray(skip, bool))
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    if fchart is not None:
        bpy.ops.uv.unwrap(method='ANGLE_BASED', margin=0.001)
        bpy.ops.uv.select_all(action='SELECT')
        bpy.ops.uv.average_islands_scale()
    else:
        bpy.ops.uv.smart_project(angle_limit=math.radians(angle), island_margin=0.0, scale_to_bounds=False)
        bpy.ops.uv.select_all(action='SELECT')
        bpy.ops.uv.average_islands_scale()
    bpy.ops.object.mode_set(mode='OBJECT')
    if fscale is not None:
        uv = get_uv(me)
        ls = np.zeros(len(me.polygons), int)
        lt = np.zeros(len(me.polygons), int)
        me.polygons.foreach_get('loop_start', ls)
        me.polygons.foreach_get('loop_total', lt)
        s = np.repeat(np.asarray(fscale, np.float32), lt)
        uv *= s[:, None]
        me.uv_layers.active.data.foreach_set('uv', uv.ravel())
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.pack_islands(rotate=True, margin=margin, shape_method='CONCAVE')
    bpy.ops.object.mode_set(mode='OBJECT')
    uv = get_uv(me)
    use = uv if skip is None else uv[np.repeat(~np.asarray(skip, bool), np.array([p.loop_total for p in me.polygons]))]
    lo, hi = use.min(0), use.max(0)
    uv = (uv - lo) / (hi - lo).max() * (1 - 2 * margin) + margin
    me.uv_layers.active.data.foreach_set('uv', uv.astype(np.float32).ravel())
    if skip is not None:
        me.polygons.foreach_set('hide', np.zeros(len(me.polygons), bool))


def get_uv(me):
    a = np.zeros(len(me.loops) * 2, np.float32)
    me.uv_layers.active.data.foreach_get('uv', a)
    return a.reshape(-1, 2)


def tri_data(me):
    me.calc_loop_triangles()
    n = len(me.loop_triangles)
    tl = np.zeros(n * 3, int)
    tv = np.zeros(n * 3, int)
    tp = np.zeros(n, int)
    me.loop_triangles.foreach_get('loops', tl)
    me.loop_triangles.foreach_get('vertices', tv)
    me.loop_triangles.foreach_get('polygon_index', tp)
    return tl.reshape(-1, 3), tv.reshape(-1, 3), tp


def vnormals(me):
    a = np.zeros(len(me.vertices) * 3, np.float32)
    me.vertex_normals.foreach_get('vector', a)
    return a.reshape(-1, 3)


class Raster:
    """Rasterise a mesh's UV layout: per texel triangle index + barycentrics -> any vertex attribute."""

    def __init__(s, me, size, tris=None, pad=1.0):
        s.size = size
        tl, tv, tp = tri_data(me)
        uv = get_uv(me)[tl] * size - 0.5
        s.tv = tv
        s.tp = tp
        ti = np.full((size, size), -1, np.int32)
        bc = np.zeros((size, size, 2), np.float32)
        it = range(len(tl)) if tris is None else tris
        for t in it:
            a, b, c = uv[t]
            x0 = max(int(min(a[0], b[0], c[0]) - pad), 0)
            x1 = min(int(max(a[0], b[0], c[0]) + pad) + 2, size)
            y0 = max(int(min(a[1], b[1], c[1]) - pad), 0)
            y1 = min(int(max(a[1], b[1], c[1]) + pad) + 2, size)
            d = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
            if abs(d) < 1e-9 or x1 <= x0 or y1 <= y0:
                continue
            X = np.arange(x0, x1)[None, :] - a[0]
            Y = np.arange(y0, y1)[:, None] - a[1]
            u = (X * (c[1] - a[1]) - (c[0] - a[0]) * Y) / d
            v = ((b[0] - a[0]) * Y - X * (b[1] - a[1])) / d
            e = 0.6 * pad / max(np.sqrt(abs(d)), 1.0)
            m = (u >= -e) & (v >= -e) & (u + v <= 1 + e)
            strict = (u >= 0) & (v >= 0) & (u + v <= 1)
            old = ti[y0:y1, x0:x1]
            w = strict | (m & (old < 0))
            old[w] = t
            sb = bc[y0:y1, x0:x1]
            sb[..., 0][w] = u[w]
            sb[..., 1][w] = v[w]
        s.mask = ti >= 0
        s.ti = ti[s.mask]
        s.bc = bc[s.mask]
        # texels per metre
        P = np.zeros(len(me.vertices) * 3, np.float32)
        me.vertices.foreach_get('co', P)
        P = P.reshape(-1, 3)
        A3 = np.linalg.norm(np.cross(P[tv[:, 1]] - P[tv[:, 0]], P[tv[:, 2]] - P[tv[:, 0]]), axis=1)
        e1, e2 = uv[:, 1] - uv[:, 0], uv[:, 2] - uv[:, 0]
        A2 = np.abs(e1[:, 0] * e2[:, 1] - e1[:, 1] * e2[:, 0])
        s.tpm = np.sqrt(A2 / (A3 + 1e-12))[s.ti]

    def attr(s, A):
        """vertex attribute (nv,k) -> texel values"""
        A = np.asarray(A, np.float32)
        t = s.tv[s.ti]
        u, v = s.bc[:, 0], s.bc[:, 1]
        w = 1 - u - v
        if A.ndim == 1:
            return A[t[:, 0]] * w + A[t[:, 1]] * u + A[t[:, 2]] * v
        return A[t[:, 0]] * w[:, None] + A[t[:, 1]] * u[:, None] + A[t[:, 2]] * v[:, None]

    def face(s, A):
        return np.asarray(A)[s.tp[s.ti]]

    def image(s, val, fill=0.0):
        val = np.asarray(val, np.float32)
        k = 1 if val.ndim == 1 else val.shape[1]
        im = np.full((s.size, s.size, k), fill, np.float32)
        im[s.mask] = val.reshape(-1, k)
        return im

    def dilate(s, im, it=12):
        """fill outside texels with the nearest inside texel"""
        from scipy.ndimage import distance_transform_edt
        idx = distance_transform_edt(~s.mask, return_distances=False, return_indices=True)
        return im[idx[0], idx[1]]

    def normal_from_height(s, h, strength=1.0):
        """h in metres per texel -> tangent space normal image (OpenGL, +Y up), v up = row index up"""
        H = s.dilate(s.image(h))[..., 0]
        T = s.dilate(s.image(s.tpm))[..., 0]
        gx = np.zeros_like(H)
        gy = np.zeros_like(H)
        gx[:, 1:-1] = (H[:, 2:] - H[:, :-2]) * 0.5
        gy[1:-1] = (H[2:] - H[:-2]) * 0.5
        n = np.stack([-gx * T * strength, -gy * T * strength, np.ones_like(H)], -1)
        n /= np.linalg.norm(n, axis=-1, keepdims=True)
        return n * 0.5 + 0.5


def srgb(x):
    x = np.clip(x, 0, 1)
    return np.where(x <= 0.0031308, x * 12.92, 1.055 * x ** (1 / 2.4) - 0.055)


def lin(x):
    x = np.asarray(x, np.float32)
    return np.where(x <= 0.04045, x / 12.92, ((x + 0.055) / 1.055) ** 2.4)


def hexc(h):
    """'#rrggbb' -> sRGB float triple"""
    h = h.lstrip('#')
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)], np.float32)


def save_png(path, im):
    """im (h,w,k) float 0..1, row 0 = bottom (v=0). k 3 or 4"""
    from PIL import Image
    a = (np.clip(im[::-1], 0, 1) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(a, 'RGB' if a.shape[2] == 3 else 'RGBA').save(path, optimize=True)
    return path


def text_mask(lines, w, h, font='DejaVuSans-Bold.ttf', pad=0.06, spacing=1.0, sizes=None):
    """Render text lines into a (h,w) float mask, row 0 = bottom."""
    from PIL import Image, ImageDraw, ImageFont
    im = Image.new('L', (w, h), 0)
    d = ImageDraw.Draw(im)
    p = '/usr/share/fonts/truetype/dejavu/' + font if not os.path.isabs(font) else font
    n = len(lines)
    sizes = sizes or [1.0 / n] * n
    y = h * pad
    for t, s in zip(lines, sizes):
        hh = (h * (1 - 2 * pad)) * s
        fs = 8
        f = ImageFont.truetype(p, fs)
        while fs < 600:
            f2 = ImageFont.truetype(p, fs + 4)
            b = d.textbbox((0, 0), t, font=f2)
            if b[2] - b[0] > w * (1 - 2 * pad) or b[3] - b[1] > hh * 0.86:
                break
            fs += 4
            f = f2
        b = d.textbbox((0, 0), t, font=f)
        d.text(((w - (b[2] - b[0])) / 2 - b[0], y + (hh - (b[3] - b[1])) / 2 - b[1]), t, font=f, fill=255)
        y += hh
    return np.asarray(im, np.float32)[::-1] / 255


def sample(mask, u, v):
    """bilinear lookup in a (h,w[,k]) array with u,v in 0..1 (clamped)"""
    h, w = mask.shape[:2]
    c = [np.clip(v, 0, 1) * (h - 1), np.clip(u, 0, 1) * (w - 1)]
    if mask.ndim == 2:
        return map_coordinates(mask, c, order=1)
    return np.stack([map_coordinates(mask[..., i], c, order=1) for i in range(mask.shape[2])], -1)


def mix(a, b, t):
    t = np.clip(np.asarray(t, np.float32), 0, 1)
    a = np.asarray(a, np.float32)
    b = np.asarray(b, np.float32)
    if a.ndim == 1 or b.ndim == 1 or (a.ndim == 2 and t.ndim == 1):
        if t.ndim == 1:
            t = t[:, None]
    return a + (b - a) * t


def bake_ao(ob, size, samples=32, dist=0.35, others=()):
    """Cycles AO bake -> float image (size,size) row0=bottom."""
    sc = bpy.context.scene
    setup_cycles(samples)
    img = bpy.data.images.new('ao', size, size, float_buffer=True)
    old = [m for m in ob.data.materials]
    m = bpy.data.materials.new('aobake')
    m.use_nodes = True
    n = m.node_tree.nodes.new('ShaderNodeTexImage')
    n.image = img
    m.node_tree.nodes.active = n
    for i in range(len(ob.data.materials)):
        ob.data.materials[i] = m
    if sc.world is None:
        sc.world = bpy.data.worlds.new('w')
    sc.world.light_settings.distance = dist
    activate(ob)
    bpy.ops.object.bake(type='AO', margin=8, use_clear=True)
    a = np.zeros(size * size * 4, np.float32)
    img.pixels.foreach_get(a)
    for i, o in enumerate(old):
        ob.data.materials[i] = o
    bpy.data.images.remove(img)
    bpy.data.materials.remove(m)
    return a.reshape(size, size, 4)[..., 0]


def set_colors(ob, rgba, name='Col'):
    """per-vertex RGBA (linear bytes) stored as corner byte colour attribute."""
    me = ob.data
    if name in me.color_attributes:
        me.color_attributes.remove(me.color_attributes[name])
    at = me.color_attributes.new(name, 'BYTE_COLOR', 'CORNER')
    li = np.zeros(len(me.loops), int)
    me.loops.foreach_get('vertex_index', li)
    at.data.foreach_set('color_srgb', np.asarray(rgba, np.float32)[li].ravel())
    me.color_attributes.active_color = at


# ================================================================= materials / render
def tex_material(name, base, normal=True, transmission=0.0, emis=None, coat=0.0, sheen=0.0, spec=0.5, nstrength=1.0,
                 rough=None):
    """Principled material that mirrors the Unity set: <base>_albedo/_normal/_mask.png (mask R metal G ao B dirt A smooth)."""
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    b = nt.nodes['Principled BSDF']
    if base:
        def im(sfx, cs):
            n = nt.nodes.new('ShaderNodeTexImage')
            n.image = bpy.data.images.load(base + sfx + '.png', check_existing=True)
            n.image.colorspace_settings.name = cs
            return n
        a = im('_albedo', 'sRGB')
        k = im('_mask', 'Non-Color')
        sep = nt.nodes.new('ShaderNodeSeparateColor')
        nt.links.new(k.outputs['Color'], sep.inputs[0])
        mx = nt.nodes.new('ShaderNodeMix')
        mx.data_type = 'RGBA'
        mx.blend_type = 'MULTIPLY'
        mx.inputs['Factor'].default_value = 0.8
        nt.links.new(a.outputs['Color'], mx.inputs['A'])
        nt.links.new(sep.outputs['Green'], mx.inputs['B'])
        nt.links.new(mx.outputs['Result'], b.inputs['Base Color'])
        nt.links.new(sep.outputs['Red'], b.inputs['Metallic'])
        inv = nt.nodes.new('ShaderNodeMath')
        inv.operation = 'SUBTRACT'
        inv.inputs[0].default_value = 1
        nt.links.new(k.outputs['Alpha'], inv.inputs[1])
        nt.links.new(inv.outputs[0], b.inputs['Roughness'])
        if normal:
            n = im('_normal', 'Non-Color')
            nm = nt.nodes.new('ShaderNodeNormalMap')
            nm.inputs['Strength'].default_value = nstrength
            nt.links.new(n.outputs['Color'], nm.inputs['Color'])
            nt.links.new(nm.outputs[0], b.inputs['Normal'])
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Coat Roughness'].default_value = 0.04
    b.inputs['Sheen Weight'].default_value = sheen
    b.inputs['Specular IOR Level'].default_value = spec
    if transmission:
        b.inputs['Transmission Weight'].default_value = transmission
    if emis:
        b.inputs['Emission Color'].default_value = (*emis[0], 1)
        b.inputs['Emission Strength'].default_value = emis[1]
    return m


def flat_material(name, col, rough=0.5, metal=0.0, emis=0.0, coat=0.0, trans=0.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    c = lin(np.array(col[:3]))
    b.inputs['Base Color'].default_value = (*[float(x) for x in c], 1)
    b.inputs['Roughness'].default_value = rough
    b.inputs['Metallic'].default_value = metal
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Transmission Weight'].default_value = trans
    if emis:
        b.inputs['Emission Color'].default_value = (*[float(x) for x in c], 1)
        b.inputs['Emission Strength'].default_value = emis
    m.diffuse_color = (*[float(x) for x in c], 1)
    return m


def glass_material(name='glass', tint=(0.9, 0.95, 1.0), rough=0.0):
    """Cheap thin glass: fresnel glossy over transparent (what the Unity transparent material does)."""
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    o = nt.nodes.new('ShaderNodeOutputMaterial')
    mx = nt.nodes.new('ShaderNodeMixShader')
    fr = nt.nodes.new('ShaderNodeFresnel')
    fr.inputs[0].default_value = 1.7
    t = nt.nodes.new('ShaderNodeBsdfTransparent')
    t.inputs[0].default_value = (*tint, 1)
    g = nt.nodes.new('ShaderNodeBsdfGlossy')
    g.inputs['Roughness'].default_value = rough
    nt.links.new(fr.outputs[0], mx.inputs[0])
    nt.links.new(t.outputs[0], mx.inputs[1])
    nt.links.new(g.outputs[0], mx.inputs[2])
    nt.links.new(mx.outputs[0], o.inputs[0])
    return m


def setup_cycles(samples=48, w=960, h=540, threads=2):
    sc = bpy.context.scene
    sc.render.engine = 'CYCLES'
    sc.cycles.device = 'CPU'
    sc.cycles.samples = samples
    sc.cycles.use_adaptive_sampling = True
    sc.cycles.adaptive_threshold = 0.03
    sc.cycles.use_denoising = True
    sc.cycles.denoiser = 'OPENIMAGEDENOISE'
    sc.cycles.max_bounces = 5
    sc.cycles.diffuse_bounces = 2
    sc.cycles.glossy_bounces = 3
    sc.cycles.transparent_max_bounces = 12
    sc.cycles.sample_clamp_indirect = 4
    sc.render.threads_mode = 'FIXED'
    sc.render.threads = threads
    sc.render.resolution_x = w
    sc.render.resolution_y = h
    sc.render.resolution_percentage = 100
    sc.view_settings.view_transform = 'AgX'
    sc.view_settings.look = 'None'
    sc.render.image_settings.file_format = 'PNG'
    return sc


def camera(loc, target, lens=50, roll=0, dof=None, fstop=2.8):
    sc = bpy.context.scene
    c = bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))
    sc.collection.objects.link(c)
    d = mathutils.Vector(target) - mathutils.Vector(loc)
    c.location = loc
    c.rotation_mode = 'QUATERNION'
    c.rotation_quaternion = d.to_track_quat('-Z', 'Y') @ mathutils.Quaternion((0, 0, 1), math.radians(roll))
    c.data.lens = lens
    c.data.clip_start = 0.02
    if dof:
        c.data.dof.use_dof = True
        c.data.dof.focus_distance = dof
        c.data.dof.aperture_fstop = fstop
    sc.camera = c
    return c


def light(kind, loc, target, power, size=1.0, color=(1, 1, 1), spot=60, blend=0.6):
    l = bpy.data.lights.new('l', kind)
    l.energy = power
    l.color = color
    if kind == 'AREA':
        l.size = size
    else:
        l.shadow_soft_size = size
    if kind == 'SPOT':
        l.spot_size = math.radians(spot)
        l.spot_blend = blend
    o = bpy.data.objects.new('l', l)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    d = mathutils.Vector(target) - mathutils.Vector(loc)
    o.rotation_mode = 'QUATERNION'
    o.rotation_quaternion = d.to_track_quat('-Z', 'Y')
    return o


def world(col=(0.02, 0.02, 0.025), k=1.0):
    sc = bpy.context.scene
    if sc.world is None:
        sc.world = bpy.data.worlds.new('w')
    sc.world.use_nodes = True
    b = sc.world.node_tree.nodes.get('Background')
    b.inputs[0].default_value = (*col, 1)
    b.inputs[1].default_value = k


def render(path):
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    return path


# ================================================================= rig
class Rig:
    """bones: ordered list (name, parent, head, tail, up). 'up' = approximate direction of the bone's local Z."""

    def __init__(s, name, bones):
        s.name = name
        s.bones = [b[0] for b in bones]
        s.parent = {b[0]: b[1] for b in bones}
        s.head = {b[0]: np.array(b[2], float) for b in bones}
        s.tail = {b[0]: np.array(b[3], float) for b in bones}
        s.up = {b[0]: np.array(b[4] if len(b) > 4 and b[4] is not None else (0, -1, 0), float) for b in bones}
        s.R = {}
        for b in s.bones:
            y = s.tail[b] - s.head[b]
            y /= np.linalg.norm(y)
            z = s.up[b] - (s.up[b] @ y) * y
            if np.linalg.norm(z) < 1e-3:
                z = np.array([0, 0, 1.0]) - y[2] * y
            z /= np.linalg.norm(z)
            x = np.cross(y, z)
            s.R[b] = np.stack([x, y, z], 1)

    def build(s):
        ad = bpy.data.armatures.new(s.name)
        ob = bpy.data.objects.new(s.name, ad)
        bpy.context.scene.collection.objects.link(ob)
        activate(ob)
        bpy.ops.object.mode_set(mode='EDIT')
        for b in s.bones:
            e = ad.edit_bones.new(b)
            e.head = s.head[b]
            e.tail = s.tail[b]
            e.align_roll(mathutils.Vector(s.R[b][:, 2]))
            if s.parent[b]:
                e.parent = ad.edit_bones[s.parent[b]]
        bpy.ops.object.mode_set(mode='OBJECT')
        for pb in ob.pose.bones:
            pb.rotation_mode = 'QUATERNION'
        s.ob = ob
        for b in s.bones:  # exact rest matrices as Blender stores them
            m = np.array(ad.bones[b].matrix_local)
            s.R[b] = m[:3, :3]
        return ob

    def bind(s, ob):
        ob.parent = s.ob
        m = ob.modifiers.new('Armature', 'ARMATURE')
        m.object = s.ob
        for b in s.bones:
            if b not in ob.vertex_groups:
                pass

    def apply(s, A, T=None, frame=None):
        """A {bone: 3x3 rotation in character axes relative to parent}, T {bone: offset in parent's posed axes}."""
        T = T or {}
        for b in s.bones:
            pb = s.ob.pose.bones[b]
            R = s.R[b]
            a = A.get(b)
            q = mathutils.Matrix((R.T @ a @ R).tolist()).to_quaternion() if a is not None else mathutils.Quaternion()
            if frame is not None and q.dot(pb.rotation_quaternion) < 0:
                q = -q
            pb.rotation_quaternion = q
            t = T.get(b)
            pb.location = (R.T @ np.asarray(t, float)).tolist() if t is not None else (0, 0, 0)
            if frame is not None:
                pb.keyframe_insert('rotation_quaternion', frame=frame, group=b)
                if t is not None or b in ('root', 'hips', 'jaw'):
                    pb.keyframe_insert('location', frame=frame, group=b)

    def fk(s, A, T=None):
        """posed (D rotation, head position) for every bone."""
        T = T or {}
        D = {}
        H = {}
        for b in s.bones:
            p = s.parent[b]
            Dp = D[p] if p else np.eye(3)
            h = H[p] + Dp @ (s.head[b] - s.head[p]) if p else s.head[b].copy()
            if b in T:
                h = h + Dp @ np.asarray(T[b], float)
            H[b] = h
            D[b] = Dp @ A.get(b, np.eye(3))
        return D, H


def euler(p=0, r=0, y=0):
    """Character-axis rotation in degrees. pitch +: nod down/forward (about +X), roll +: tilt towards character's
    left... (about -Y), yaw +: turn to character's left (about +Z)."""
    return (rot('z', y) @ rot('x', p) @ rot('y', r)).astype(float)


# ================================================================= FBX
C2F = mathutils.Matrix.Rotation(-math.pi / 2, 4, 'X')   # blender -> y-up data


def export_fbx(path, meshes, rig_ob=None, anim=False):
    """Export so that Unity gets scale 1, zero rotation, facing +Z (model faces -Y in Blender).
    The data is pre-rotated by C and the objects counter-rotated, so node transforms are identity in the file."""
    inv = C2F.inverted()
    for o in meshes:
        o.data.transform(C2F, shape_keys=True)
        o.data.update()
    if rig_ob is not None:
        act = rig_ob.animation_data.action if rig_ob.animation_data else None
        rig_ob.data.transform(C2F)
        rig_ob.matrix_world = inv
        for o in meshes:
            o.matrix_parent_inverse.identity()
            o.matrix_basis.identity()
    else:
        for o in meshes:
            o.matrix_world = inv
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    for o in meshes + ([rig_ob] if rig_ob else []):
        o.select_set(True)
    bpy.context.view_layer.objects.active = rig_ob or meshes[0]
    # plain clip names: the stock exporter writes "<object>|<action>"
    import io_scene_fbx.export_fbx_bin as xb
    if not hasattr(xb, '_ow'):
        xb._ow = xb.fbx_animations_do

        def patched(sd, ref_id, f0, f1, start_zero, objects=None, force_keep=False):
            r = xb._ow(sd, ref_id, f0, f1, start_zero, objects, force_keep)
            if r:
                r = list(r)
                nm = r[3].decode() if isinstance(r[3], bytes) else r[3]
                r[3] = nm.split('|')[-1].encode() if isinstance(r[3], bytes) else nm.split('|')[-1]
                r = tuple(r)
            return r
        xb.fbx_animations_do = patched
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH'}, global_scale=1.0, apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
        use_mesh_modifiers=False, mesh_smooth_type='FACE', use_tspace=False, use_triangles=False, colors_type='SRGB',
        prioritize_active_color=True, add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X',
        use_armature_deform_only=False, bake_anim=anim, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=False,
        bake_anim_use_all_actions=True, bake_anim_force_startend_keying=True, bake_anim_step=1.0,
        bake_anim_simplify_factor=0.0, path_mode='STRIP', embed_textures=False)
    for o in meshes:
        o.data.transform(inv, shape_keys=True)
        o.data.update()
    if rig_ob is not None:
        rig_ob.data.transform(inv)
        rig_ob.matrix_world.identity()
    else:
        for o in meshes:
            o.matrix_world.identity()
    return path
