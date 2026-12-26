"""Shared bpy/numpy helpers of the mannequin generators. UV rasteriser, rig and FBX export come from the first monster pipeline
(chars_monsters/ow.py); mesh plumbing, baking and the review stage are new."""
import math, os, sys
import numpy as np
import bpy, mathutils
from scipy.ndimage import map_coordinates

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..', '..'))
OUT = os.path.join(REPO, 'game/Assets/Art/Chars/Monsters')
ENVTEX = os.path.join(REPO, 'game/Assets/Art/Textures')
SCR = os.environ.get('OW_SCRATCH', '/tmp/claude-0/s/282951432626/scratchpad')
TMP = os.path.join(SCR, 'mannequins_v2')
PREV = os.path.join(SCR, 'previews')
for d in (TMP, PREV):
    os.makedirs(d, exist_ok=True)


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    sc.unit_settings.system = 'METRIC'
    sc.unit_settings.scale_length = 1.0
    sc.render.fps = 30
    return sc


def rot(axis, deg):
    a = np.radians(deg)
    c, s = np.cos(a), np.sin(a)
    if axis == 'x':
        return np.array([[1, 0, 0], [0, c, -s], [0, s, c]])
    if axis == 'y':
        return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]])
    return np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]])


def smooth(a, b, x):
    t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


# ================================================================= mesh plumbing
def mesh_object(name, V, F, uvf=None, vt=None, mats=(), matidx=None, smooth_=True):
    """uvf: per face tuple of uv indices into vt"""
    me = bpy.data.meshes.new(name)
    me.from_pydata(np.asarray(V, float).tolist(), [], [tuple(int(i) for i in f) for f in F])
    if uvf is not None:
        l = me.uv_layers.new(name='UVMap')
        l.data.foreach_set('uv', np.asarray([vt[i] for f in uvf for i in f], np.float32).ravel())
    for m in mats:
        me.materials.append(m)
    if matidx is not None:
        me.polygons.foreach_set('material_index', np.asarray(matidx, np.int32))
    me.polygons.foreach_set('use_smooth', np.full(len(F), smooth_))
    me.update()
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    return ob


def verts(me):
    a = np.zeros(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', a)
    return a.reshape(-1, 3).astype(float)


def set_verts(me, P):
    me.vertices.foreach_set('co', np.asarray(P, np.float32).ravel())
    me.update()


def apply_mods(ob):
    activate(ob)
    for m in list(ob.modifiers):
        bpy.ops.object.modifier_apply(modifier=m.name)


def subsurf(ob, n=2):
    m = ob.modifiers.new('ss', 'SUBSURF')
    m.levels = m.render_levels = n
    m.uv_smooth = 'PRESERVE_BOUNDARIES'
    apply_mods(ob)


def duplicate(ob, name):
    o = ob.copy()
    o.data = ob.data.copy()
    o.name = name
    bpy.context.scene.collection.objects.link(o)
    return o


def join(obs, name):
    for o in list(bpy.context.view_layer.objects):
        if o is not None:
            o.select_set(False)
    for o in obs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    if len(obs) > 1:
        bpy.ops.object.join()
    obs[0].name = name
    obs[0].data.name = name
    return obs[0]


def edges_of(F):
    E = set()
    for f in F:
        for a, b in zip(f, f[1:] + f[:1]):
            E.add((min(a, b), max(a, b)))
    return np.array(sorted(E))


def laplace(P, E, mask, it=10, k=.5):
    """masked umbrella smoothing"""
    P = P.copy()
    n = np.zeros(len(P))
    np.add.at(n, E[:, 0], 1)
    np.add.at(n, E[:, 1], 1)
    mask = np.where(n > 0, mask, 0)
    n = np.maximum(n, 1)[:, None]
    for _ in range(it):
        s = np.zeros_like(P)
        np.add.at(s, E[:, 0], P[E[:, 1]])
        np.add.at(s, E[:, 1], P[E[:, 0]])
        P += (s / n - P) * (k * mask)[:, None]
    return P


def fair(P, E, sel, order=2):
    """replaces the selected vertices by the smoothest surface through their surroundings (biharmonic, 1/length weights)"""
    import scipy.sparse as sp
    from scipy.sparse.linalg import spsolve
    n = len(P)
    w = 1 / (np.linalg.norm(P[E[:, 0]] - P[E[:, 1]], axis=1) + 1e-6)
    W = sp.coo_matrix((np.r_[w, w], (np.r_[E[:, 0], E[:, 1]], np.r_[E[:, 1], E[:, 0]])), (n, n)).tocsr()
    d = np.asarray(W.sum(1)).ravel()
    L = sp.identity(n, format='csr') - sp.diags(1 / np.maximum(d, 1e-9)) @ W
    A = L if order == 1 else L @ L
    s = np.nonzero(sel)[0]
    o = np.nonzero(~np.asarray(sel) & (d > 0))[0]
    X = spsolve(A[s][:, s].tocsc(), -(A[s][:, o] @ P[o]))
    Q = P.copy()
    Q[s] = X
    return Q


def tris(me):
    me.calc_loop_triangles()
    return len(me.loop_triangles)


# ================================================================= UV raster, colour
def activate(ob):
    for o in list(bpy.context.view_layer.objects):
        if o is not None:
            o.select_set(False)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob


def unwrap(ob, fchart, fscale, margin=.004, iters=3):
    """seams at chart borders, angle based unwrap, pack with a density per face"""
    me = ob.data
    if not me.uv_layers:
        me.uv_layers.new(name='UVMap')
    fchart = np.asarray(fchart).copy()
    ef = {}
    for p in me.polygons:
        for ek in p.edge_keys:
            ef.setdefault(ek, []).append(p.index)
    # no teeth along the borders: a face joins the chart most of its neighbours are in
    for _ in range(iters):
        nb = [[] for _ in me.polygons]
        for l in ef.values():
            if len(l) == 2:
                nb[l[0]].append(l[1])
                nb[l[1]].append(l[0])
        new = fchart.copy()
        for i, l in enumerate(nb):
            c = [fchart[j] for j in l]
            for v in set(c):
                if v != fchart[i] and c.count(v) >= 2:
                    new[i] = v
        fchart = new
    seam = np.zeros(len(me.edges), bool)
    for i, e in enumerate(me.edges):
        l = ef.get(tuple(sorted(e.vertices)), [])
        seam[i] = len(l) != 2 or fchart[l[0]] != fchart[l[1]]
    a = me.attributes.get('uv_seam') or me.attributes.new('uv_seam', 'BOOLEAN', 'EDGE')
    a.data.foreach_set('value', seam)
    activate(ob)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.unwrap(method='ANGLE_BASED', margin=0.001)
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.average_islands_scale()
    bpy.ops.object.mode_set(mode='OBJECT')
    lt = np.zeros(len(me.polygons), int)
    me.polygons.foreach_get('loop_total', lt)
    uv = get_uv(me) * np.repeat(np.asarray(fscale, np.float32), lt)[:, None]
    me.uv_layers.active.data.foreach_set('uv', uv.ravel())
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.pack_islands(rotate=True, margin=margin, shape_method='CONCAVE')
    bpy.ops.object.mode_set(mode='OBJECT')
    uv = get_uv(me)
    lo, hi = uv.min(0), uv.max(0)
    uv = (uv - lo) / (hi - lo).max() * (1 - 2 * margin) + margin
    me.uv_layers.active.data.foreach_set('uv', uv.astype(np.float32).ravel())
    return fchart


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


def save_jpg(path, im, q=91):
    from PIL import Image
    a = (np.clip(im[::-1, :, :3], 0, 1) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(a, 'RGB').save(path, quality=q, subsampling=0, optimize=True)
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


# ================================================================= materials for review renders and baking
def principled(name, base=None, rough=.5, metal=0., coat=0., color=None, emis=0., spec=.5, trans=0., alpha=False, sheen=0., nstr=1., two=True, coat_rough=.12, sss=0.):
    """base: path prefix of <base>_albedo/_normal/_mask.png, exactly what Unity gets (R metal, G occlusion, A smoothness)."""
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    b = nt.nodes['Principled BSDF']
    b.inputs['Roughness'].default_value = rough
    b.inputs['Metallic'].default_value = metal
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Coat Roughness'].default_value = coat_rough
    b.inputs['Specular IOR Level'].default_value = spec
    b.inputs['Transmission Weight'].default_value = trans
    b.inputs['Sheen Weight'].default_value = sheen
    b.inputs['Subsurface Weight'].default_value = sss
    if sss:
        b.inputs['Subsurface Radius'].default_value = (.008, .003, .0015)
        b.inputs['Subsurface Scale'].default_value = 1.
    if color is not None:
        c = lin(np.asarray(color[:3]))
        b.inputs['Base Color'].default_value = (*[float(x) for x in c], 1)
        m.diffuse_color = (*[float(x) for x in c], 1)
        if emis:
            b.inputs['Emission Color'].default_value = (*[float(x) for x in c], 1)
            b.inputs['Emission Strength'].default_value = emis
    if base:
        files = dict(zip(('_albedo', '_normal', '_mask'), base)) if isinstance(base, tuple) else {x: base + x + ('.png' if os.path.exists(base + x + '.png') else '.jpg') for x in ('_albedo', '_normal', '_mask')}

        def im(sfx, cs):
            n = nt.nodes.new('ShaderNodeTexImage')
            n.image = bpy.data.images.load(files[sfx], check_existing=True)
            n.image.colorspace_settings.name = cs
            return n
        a, k = im('_albedo', 'sRGB'), im('_mask', 'Non-Color')
        sep = nt.nodes.new('ShaderNodeSeparateColor')
        nt.links.new(k.outputs['Color'], sep.inputs[0])
        mx = nt.nodes.new('ShaderNodeMix')
        mx.data_type = 'RGBA'
        mx.blend_type = 'MULTIPLY'
        mx.inputs['Factor'].default_value = .55
        nt.links.new(a.outputs['Color'], mx.inputs['A'])
        nt.links.new(sep.outputs['Green'], mx.inputs['B'])
        nt.links.new(mx.outputs['Result'], b.inputs['Base Color'])
        nt.links.new(sep.outputs['Red'], b.inputs['Metallic'])
        inv = nt.nodes.new('ShaderNodeMath')
        inv.operation = 'SUBTRACT'
        inv.inputs[0].default_value = 1
        nt.links.new(k.outputs['Alpha'], inv.inputs[1])
        nt.links.new(inv.outputs[0], b.inputs['Roughness'])
        if files['_normal'] and os.path.exists(files['_normal']):
            nm = nt.nodes.new('ShaderNodeNormalMap')
            nm.inputs['Strength'].default_value = nstr
            nt.links.new(im('_normal', 'Non-Color').outputs['Color'], nm.inputs['Color'])
            nt.links.new(nm.outputs[0], b.inputs['Normal'])
        if alpha:
            cut = nt.nodes.new('ShaderNodeMath')
            cut.operation = 'GREATER_THAN'
            cut.inputs[1].default_value = .4
            nt.links.new(a.outputs['Alpha'], cut.inputs[0])
            nt.links.new(cut.outputs[0], b.inputs['Alpha'])
    return m


def env_mat(tex, scale=1., tint=None, rough=None):
    """a wall or floor of the real mall: the environment team's own texture, box mapped in metres"""
    m = bpy.data.materials.new('env_' + tex)
    m.use_nodes = True
    nt = m.node_tree
    b = nt.nodes['Principled BSDF']
    tc = nt.nodes.new('ShaderNodeTexCoord')
    mp = nt.nodes.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value = (scale,) * 3
    nt.links.new(tc.outputs['Object'], mp.inputs[0])

    def im(sfx, cs):
        for e in ('.jpg', '.png'):
            p = os.path.join(ENVTEX, tex + sfx + e)
            if os.path.exists(p):
                n = nt.nodes.new('ShaderNodeTexImage')
                n.image = bpy.data.images.load(p, check_existing=True)
                n.image.colorspace_settings.name = cs
                n.projection = 'BOX'
                n.projection_blend = .1
                nt.links.new(mp.outputs[0], n.inputs[0])
                return n
    a = im('_a', 'sRGB')
    if a:
        if tint is not None:
            mx = nt.nodes.new('ShaderNodeMix')
            mx.data_type = 'RGBA'
            mx.blend_type = 'MULTIPLY'
            mx.inputs['Factor'].default_value = 1
            mx.inputs['B'].default_value = (*[float(x) for x in lin(np.asarray(tint))], 1)
            nt.links.new(a.outputs[0], mx.inputs['A'])
            nt.links.new(mx.outputs['Result'], b.inputs['Base Color'])
        else:
            nt.links.new(a.outputs[0], b.inputs['Base Color'])
    k = im('_m', 'Non-Color')
    if rough is not None or k is None:
        b.inputs['Roughness'].default_value = rough if rough is not None else .5
    else:
        inv = nt.nodes.new('ShaderNodeMath')
        inv.operation = 'SUBTRACT'
        inv.inputs[0].default_value = 1
        nt.links.new(k.outputs['Alpha'], inv.inputs[1])
        nt.links.new(inv.outputs[0], b.inputs['Roughness'])
    return m


def box(name, lo, hi, mat, bevel=0.):
    lo, hi = np.asarray(lo, float), np.asarray(hi, float)
    c = [(x, y, z) for x in (0, 1) for y in (0, 1) for z in (0, 1)]
    V = [tuple(lo + (hi - lo) * np.array(p)) for p in c]
    F = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    ob = mesh_object(name, V, F, mats=[mat], smooth_=False)
    if bevel:
        m = ob.modifiers.new('b', 'BEVEL')
        m.width = bevel
        m.segments = 2
        apply_mods(ob)
    return ob


def tube(name, pts, r, mat, seg=12):
    """polyline tube (review props)"""
    cu = bpy.data.curves.new(name, 'CURVE')
    cu.dimensions = '3D'
    cu.bevel_depth = r
    cu.bevel_resolution = max(seg // 4, 1)
    cu.use_fill_caps = True
    sp = cu.splines.new('POLY')
    sp.points.add(len(pts) - 1)
    for p, q in zip(sp.points, pts):
        p.co = (*q, 1)
    cu.materials.append(mat)
    o = bpy.data.objects.new(name, cu)
    bpy.context.scene.collection.objects.link(o)
    return o


def stage(kind='shop'):
    """A corner of the building. shop: Bellamy's by day light, low; night: the same place with only a flashlight and an exit sign;
    window: seen from the corridor through the shop window. Characters stand near the origin and face -Y."""
    fl = env_mat('terrazzo', 1., rough=.20)
    wall = env_mat('wallpaint', .5, tint=(.50, .33, .37))
    skirt = principled('skirt', rough=.35, color=(.26, .15, .10))
    cream = env_mat('plaster', .5, tint=(.86, .80, .70))
    box('floor', (-6, -7, -.1), (6, 2.6, 0), fl)
    box('back', (-6, 2.4, 0), (6, 2.6, 3.6), wall)
    box('dado', (-6, 2.37, .92), (6, 2.4, 1.0), skirt)
    box('base', (-6, 2.37, 0), (6, 2.4, .14), skirt)
    box('side', (3.6, -7, 0), (3.8, 2.6, 3.6), wall)
    box('side2', (-5.4, -7, 0), (-5.2, 2.6, 3.6), cream)
    box('ceil', (-6, -7, 3.6), (6, 2.6, 3.7), cream)
    chrome = principled('chrome', rough=.16, metal=1., color=(.72, .72, .74))
    # a coat rail against the wall
    for x in (-3.4, -1.75):
        tube('post', [(x, 1.95, 0), (x, 1.95, 1.62)], .014, chrome)
    tube('rail', [(-3.4, 1.95, 1.62), (-1.75, 1.95, 1.62)], .014, chrome)
    rng = np.random.default_rng(4)
    cols = [(.34, .27, .22), (.22, .24, .29), (.42, .36, .27), (.30, .16, .15), (.27, .30, .25), (.16, .15, .16)]
    for i in range(17):
        x = -3.3 + i * .092 + rng.uniform(-.012, .012)
        m = principled('coat%d' % i, rough=.9, color=cols[int(rng.integers(len(cols)))])
        w, L = .021 + rng.uniform(0, .008), rng.uniform(.82, 1.08)
        o = box('coat', (x - w, 1.95 - .22, 1.56 - L), (x + w, 1.95 + .22, 1.56), m, .018)
        P = verts(o.data)
        t = (P[:, 2] - (1.56 - L)) / L
        P[:, 1] = 1.95 + (P[:, 1] - 1.95) * (1.05 - .55 * np.clip((t - .82) / .18, 0, 1))
        P[:, 0] += .012 * np.sin(t * 5 + i)
        set_verts(o.data, P)
    world((.012, .013, .017) if kind != 'night' else (.004, .005, .009))
    if kind == 'shop':
        warm, cool = (1., .87, .71), (.74, .87, 1.)
        for x in (-2.4, .0, 2.4):
            em = principled('panel', color=(1, .93, .80), emis=5.)
            box('panel', (x - .3, .3, 3.585), (x + .3, .9, 3.6), em)
            light('AREA', (x, .6, 3.55), (x, .6, 0), 46, .6, warm)
        light('SPOT', (-1.9, -2.6, 3.4), (0, 0, 1.25), 330, .05, warm, 42, .7)
        light('SPOT', (2.2, 1.5, 3.4), (0, 0, 1.4), 260, .05, warm, 50, .7)
        light('AREA', (4.8, -6.4, 2.4), (0, 0, 1), 60, 2.2, cool)
    elif kind == 'night':
        light('SPOT', (.45, -3.3, 1.35), (-.05, 0, 1.25), 190, .02, (1, .95, .86), 36, .5)
        em = principled('exit', color=(.35, 1., .55), emis=7.)
        box('exit', (1.5, 2.33, 2.55), (1.95, 2.37, 2.72), em)
        light('AREA', (1.72, 2.25, 2.6), (1.5, 0, 1.0), 5, .4, (.35, 1., .5))
        light('AREA', (-3.6, 1.6, 3.0), (0, 0, 1.2), 26, .8, (.45, .58, 1.))
    return chrome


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
    for o in list(bpy.context.view_layer.objects):
        if o is not None:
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
