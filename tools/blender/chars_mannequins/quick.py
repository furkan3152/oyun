"""A small software renderer (numpy) for judging shape and paint while the machine is busy: z-buffer, one shadowed key light, sky fill,
rim light, GGX highlights. Final judgement is always made on Cycles renders (preview.py)."""
import numpy as np
from PIL import Image


def look(eye, target, up=(0, 0, 1)):
    f = np.asarray(target, float) - eye
    f /= np.linalg.norm(f)
    r = np.cross(f, up)
    r /= np.linalg.norm(r)
    return np.stack([r, np.cross(r, f), f])


def raster(S, Z, T, w, h, cull=None):
    """S screen xy, Z depth (bigger = farther) -> triangle index, barycentrics"""
    ti = np.full((h, w), -1, np.int32)
    zb = np.full((h, w), np.inf, np.float32)
    b1 = np.zeros((h, w), np.float32)
    b2 = np.zeros((h, w), np.float32)
    A, B, C = S[T[:, 0]], S[T[:, 1]], S[T[:, 2]]
    d = (B[:, 0] - A[:, 0]) * (C[:, 1] - A[:, 1]) - (C[:, 0] - A[:, 0]) * (B[:, 1] - A[:, 1])
    lo = np.minimum(np.minimum(A, B), C)
    hi = np.maximum(np.maximum(A, B), C)
    x0 = np.clip(np.ceil(lo[:, 0] - .5), 0, w).astype(int)
    x1 = np.clip(np.floor(hi[:, 0] - .5) + 1, 0, w).astype(int)
    y0 = np.clip(np.ceil(lo[:, 1] - .5), 0, h).astype(int)
    y1 = np.clip(np.floor(hi[:, 1] - .5) + 1, 0, h).astype(int)
    ok = (x1 > x0) & (y1 > y0) & (np.abs(d) > 1e-12) & (Z[T].min(1) > .02)
    if cull is not None:
        ok &= d * cull > 0
    zi = 1 / Z
    for t in np.nonzero(ok)[0]:
        X = np.arange(x0[t], x1[t])[None] + .5 - A[t, 0]
        Y = np.arange(y0[t], y1[t])[:, None] + .5 - A[t, 1]
        u = (X * (C[t, 1] - A[t, 1]) - (C[t, 0] - A[t, 0]) * Y) / d[t]
        v = ((B[t, 0] - A[t, 0]) * Y - X * (B[t, 1] - A[t, 1])) / d[t]
        i, j, k = T[t]
        z = 1 / (zi[i] * (1 - u - v) + zi[j] * u + zi[k] * v)
        s = (slice(y0[t], y1[t]), slice(x0[t], x1[t]))
        m = (u >= 0) & (v >= 0) & (u + v <= 1) & (z < zb[s])
        if m.any():
            zb[s][m] = z[m]
            ti[s][m] = t
            b1[s][m] = (z * zi[j] * u)[m]
            b2[s][m] = (z * zi[k] * v)[m]
    return ti, zb, b1, b2


def vnorm(V, T):
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]])
    N = np.zeros_like(V)
    for i in range(3):
        np.add.at(N, T[:, i], n)
    return N / (np.linalg.norm(N, axis=1, keepdims=True) + 1e-12)


def lin(x):
    return np.where(x <= .04045, x / 12.92, ((x + .055) / 1.055) ** 2.4)


def bil(im, uv):
    h, w = im.shape[:2]
    x, y = np.mod(uv[:, 0], 1) * w - .5, np.mod(uv[:, 1], 1) * h - .5
    i, j = np.floor(x).astype(int), np.floor(y).astype(int)
    a, b = (x - i)[:, None], (y - j)[:, None]
    f = lambda q, p: im[p % h, q % w]
    return (f(i, j) * (1 - a) + f(i + 1, j) * a) * (1 - b) + (f(i, j + 1) * (1 - a) + f(i + 1, j + 1) * a) * b


_cache = {}


def image(path):
    if path not in _cache:
        _cache[path] = np.asarray(Image.open(path), np.float32)[::-1] / 255
    return _cache[path]


def draw(path, parts, eye, target, fov=30, size=(720, 540), key=(-1.2, -2.2, 1.4), rim=(1.6, 1.6, 1.2), exposure=1., ss=2, bg=(.16, .12, .13),
         keyc=(1., .90, .78), rimc=(.62, .78, 1.), fill=.30):
    """parts: dicts V (n,3), T (m,3), optional N, uv per corner (m,3,2), color or tex=(albedo[, normal, mask]) paths, rough, metal, vc (vertex colour)"""
    w, h = size[0] * ss, size[1] * ss
    V, T, N, off, pid, UV, NC = [], [], [], 0, [], [], []
    for k, p in enumerate(parts):
        v = np.asarray(p['V'], float)
        t = np.asarray(p['T'])
        nn = p['N'] if p.get('N') is not None else vnorm(v, t)
        nc = p['Nc'] if p.get('Nc') is not None else nn[t]
        uvp = np.asarray(p['uv'], float) if p.get('uv') is not None else np.zeros((len(t), 3, 2))
        if p.get('tex') and image(p['tex'][0]).shape[2] == 4:              # cut out: whole triangles only, good enough for a quick look
            c_ = uvp.mean(1)
            al = np.mean([bil(image(p['tex'][0]), c_ + (q - c_) * .6)[:, 3] for q in (uvp[:, 0], uvp[:, 1], uvp[:, 2], c_)], 0)
            t, nc, uvp = t[al > .35], nc[al > .35], uvp[al > .35]
        V.append(v)
        T.append(t + off)
        N.append(nn)
        NC.append(nc)
        pid.append(np.full(len(t), k))
        UV.append(uvp)
        off += len(v)
    V, T, N, pid, UV, NC = (np.concatenate(x) for x in (V, T, N, pid, UV, NC))
    eye, target = np.asarray(eye, float), np.asarray(target, float)
    R = look(eye, target)
    Q = (V - eye) @ R.T
    f = h / 2 / np.tan(np.radians(fov / 2))
    S = np.stack([Q[:, 0] / Q[:, 2] * f + w / 2, h / 2 - Q[:, 1] / Q[:, 2] * f], 1)
    ti, zb, b1, b2 = raster(S, Q[:, 2], T, w, h)
    # shadow map
    c = target
    kd = np.asarray(key, float)
    leye = c + kd / np.linalg.norm(kd) * 8
    LR = look(leye, c)
    LQ = (V - leye) @ LR.T
    ext = max(np.abs(LQ[:, :2]).max(), .1)
    r = np.linalg.norm(eye - target) * np.tan(np.radians(fov / 2)) * 1.9
    ext = min(ext, r)
    sm = 1400
    LS = np.stack([(LQ[:, 0] / ext + 1) * sm / 2, (1 - LQ[:, 1] / ext) * sm / 2], 1)
    _, lz, _, _ = raster(LS, LQ[:, 2], T, sm, sm)
    m = ti >= 0
    t = ti[m]
    u, v = b1[m], b2[m]
    W = np.stack([1 - u - v, u, v], 1)
    pos = (V[T[t]] * W[..., None]).sum(1)
    n = (NC[t] * W[..., None]).sum(1)
    n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9
    uv = (UV[t] * W[..., None]).sum(1)
    alb = np.zeros((len(t), 3))
    rough = np.zeros(len(t))
    metal = np.zeros(len(t))
    ao = np.ones(len(t))
    keep = np.ones(len(t), bool)
    for k, p in enumerate(parts):
        s = pid[t] == k
        if not s.any():
            continue
        rough[s] = p.get('rough', .45)
        metal[s] = p.get('metal', 0)
        if p.get('tex'):
            a = bil(image(p['tex'][0]), uv[s])
            alb[s] = lin(a[:, :3])
            if a.shape[1] == 4:
                q = np.nonzero(s)[0]
                keep[q[a[:, 3] < .02]] = True
            if len(p['tex']) > 2 and p['tex'][2]:
                mk = bil(image(p['tex'][2]), uv[s])
                metal[s], ao[s], rough[s] = mk[:, 0], mk[:, 1], 1 - mk[:, 3]
            if len(p['tex']) > 1 and p['tex'][1]:
                nm = bil(image(p['tex'][1]), uv[s])[:, :3] * 2 - 1
                tt = t[s]
                e1, e2 = V[T[tt, 1]] - V[T[tt, 0]], V[T[tt, 2]] - V[T[tt, 0]]
                d1, d2 = UV[tt, 1] - UV[tt, 0], UV[tt, 2] - UV[tt, 0]
                det = d1[:, 0] * d2[:, 1] - d2[:, 0] * d1[:, 1]
                det = np.where(np.abs(det) < 1e-14, 1e-14, det)[:, None]
                tg = (e1 * d2[:, 1:] - e2 * d1[:, 1:]) / det
                bt = (e2 * d1[:, :1] - e1 * d2[:, :1]) / det
                nn = n[s]
                tg -= (tg * nn).sum(1, keepdims=True) * nn
                tg /= np.linalg.norm(tg, axis=1, keepdims=True) + 1e-9
                b = np.cross(nn, tg)
                b *= np.sign((b * bt).sum(1, keepdims=True) + 1e-12)
                q = tg * nm[:, :1] + b * nm[:, 1:2] + nn * nm[:, 2:]
                n[s] = q / (np.linalg.norm(q, axis=1, keepdims=True) + 1e-9)
        elif p.get('vc') is not None:
            alb[s] = lin((np.asarray(p['vc'])[T[t[s]] - _off(parts, k)] * W[s][..., None]).sum(1))
        else:
            alb[s] = lin(np.asarray(p.get('color', (.8, .66, .56)), float))
    vw = eye - pos
    vw /= np.linalg.norm(vw, axis=1, keepdims=True)
    fl = (n * vw).sum(1) < 0
    n[fl] *= -1
    # soft shadow lookup
    lp = (pos + n * .004 - leye) @ LR.T
    sx, sy = (lp[:, 0] / ext + 1) * sm / 2, (1 - lp[:, 1] / ext) * sm / 2
    sh = np.zeros(len(t))
    rng = [(a, b) for a in (-3, -1.5, 0, 1.5, 3) for b in (-3, -1.5, 0, 1.5, 3)]
    for a, b in rng:
        i, j = np.clip((sx + a).astype(int), 0, sm - 1), np.clip((sy + b).astype(int), 0, sm - 1)
        sh += lz[j, i] > lp[:, 2] - .006
    sh /= len(rng)

    def ggx(l, col, k):
        l = np.asarray(l, float) / np.linalg.norm(l)
        nl = np.clip(n @ l, 0, 1)
        hh = vw + l
        hh /= np.linalg.norm(hh, axis=1, keepdims=True)
        nh, vh = np.clip((n * hh).sum(1), 0, 1), np.clip((vw * hh).sum(1), 0, 1)
        nv = np.clip((n * vw).sum(1), .02, 1)
        a = np.maximum(rough, .08) ** 2
        D = a * a / (np.pi * ((nh * nh) * (a * a - 1) + 1) ** 2)
        g = .25 / (nl * (nv * (1 - a / 2) + a / 2) + nv * (nl * (1 - a / 2) + a / 2) + 1e-4) * 2
        F0 = .045 * (1 - metal)[:, None] + alb * metal[:, None]
        Fr = F0 + (1 - F0) * (1 - vh[:, None]) ** 5
        return ((alb * (1 - metal)[:, None] / np.pi + D[:, None] * g[:, None] * Fr) * nl[:, None]) * np.asarray(col) * np.asarray(k).reshape(-1, 1)
    c = ggx(kd, keyc, 4.4 * sh) + ggx(rim, rimc, np.full(len(t), 1.9))
    up = .5 + .5 * n[:, 2]
    c += alb * (1 - metal)[:, None] * (np.array((.40, .32, .30)) * (1 - up[:, None]) + np.array((.95, .85, .75)) * up[:, None]) * fill * ao[:, None]
    rf = 2 * (n * vw).sum(1, keepdims=True) * n - vw
    en = (np.clip(rf[:, 2:], 0, 1) ** 2 * .9 + .1) * (1 - rough[:, None]) ** 2
    F0 = .045 * (1 - metal)[:, None] + alb * metal[:, None]
    c += en * (F0 + (1 - F0) * (1 - np.clip((n * vw).sum(1), 0, 1)[:, None]) ** 5) * .8 * ao[:, None]
    im = np.zeros((h, w, 3))
    im[:] = np.asarray(bg) ** 2.2 * np.linspace(1.6, .6, h)[:, None, None]
    c[~keep] = np.asarray(bg) ** 2.2
    im[m] = c
    im *= exposure
    im = im * (2.51 * im + .03) / (im * (2.43 * im + .59) + .14)          # filmic curve
    im = np.clip(im, 0, 1) ** (1 / 2.2)
    im = im.reshape(size[1], ss, size[0], ss, 3).mean((1, 3))
    Image.fromarray((im * 255).astype(np.uint8)).save(path)
    return path


def _off(parts, k):
    return sum(len(p['V']) for p in parts[:k])


def from_object(ob, matrix=True, **kw):
    """evaluated mesh of a Blender object -> list of parts, one per material"""
    import bpy
    dg = bpy.context.evaluated_depsgraph_get()
    e = ob.evaluated_get(dg)
    me = e.to_mesh()
    me.calc_loop_triangles()
    n = len(me.loop_triangles)
    V = np.zeros(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', V)
    V = V.reshape(-1, 3).astype(float)
    if matrix:
        M = np.array(e.matrix_world)
        V = V @ M[:3, :3].T + M[:3, 3]
    T, L, mi = np.zeros(n * 3, np.int32), np.zeros(n * 3, np.int32), np.zeros(n, np.int32)
    me.loop_triangles.foreach_get('vertices', T)
    me.loop_triangles.foreach_get('loops', L)
    me.loop_triangles.foreach_get('material_index', mi)
    T, L = T.reshape(-1, 3), L.reshape(-1, 3)
    uv = None
    if me.uv_layers:
        uv = np.zeros(len(me.loops) * 2, np.float32)
        me.uv_layers.active.data.foreach_get('uv', uv)
        uv = uv.reshape(-1, 2)[L]
    cn = np.zeros(len(me.loops) * 3, np.float32)
    me.corner_normals.foreach_get('vector', cn)
    Nc = cn.reshape(-1, 3)[L]
    if matrix:
        Nc = Nc @ np.linalg.inv(M[:3, :3])
    names = [m.name if m else '' for m in me.materials] or ['']
    e.to_mesh_clear()
    out = []
    N = vnorm(V, T)
    for i, nm in enumerate(names):
        s = mi == i
        if s.any():
            out.append(dict(V=V, T=T[s], N=N, Nc=Nc[s], uv=uv[s] if uv is not None else None, mat=nm, **kw))
    return out


def sheet(paths, out, cols=None):
    ims = [Image.open(p) for p in paths]
    cols = cols or len(ims)
    rows = -(-len(ims) // cols)
    w, h = ims[0].size
    s = Image.new('RGB', (w * cols, h * rows))
    for i, im in enumerate(ims):
        s.paste(im, (i % cols * w, i // cols * h))
    s.save(out)
    return out
