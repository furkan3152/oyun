"""Everything a display figure wears or stands on: lashes, number tag, sash, wig, clothes, pumps, glasses, brooch, chrome base."""
import os
import numpy as np
import mathutils
from mathutils.bvhtree import BVHTree
from scipy.spatial import cKDTree
from mq import *
import mh, skel, sculpt, figure, wear, paint

NV = sculpt.NV

# ------------------------------------------------------------------ small swatch texture: every little part samples one cell of it
SW = {  # name: (albedo, metal, smoothness)
    'paper': ('#cdbf9f', 0, .18), 'cord': ('#b9ab8c', 0, .15), 'black': ('#1c1a1a', 0, .55), 'horn': ('#4a3021', 0, .72), 'gold': ('#b08d4a', 1, .66), 'steel': ('#8d8a84', 1, .55),
    'wire': ('#4c4742', .85, .34), 'plaster': ('#cbc3b4', 0, .12), 'petal': ('#c9ad4c', 0, .62), 'trumpet': ('#b87a2c', 0, .62), 'leaf': ('#5c6b45', 0, .55), 'leather': ('#2f2523', 0, .58),
    'fibre': ('#5a4c38', 0, .15), 'cream': ('#c8bfa8', 0, .50), 'oxblood': ('#532a27', 0, .60), 'tan': ('#8a6a4b', 0, .45),
    'vinyl': ('#d3ab93', 0, .50), 'lash': ('#17120f', 0, .30), 'string': ('#c4baa2', 0, .12), 'ring': ('#cfc6b2', 0, .66), 'shoe': ('#efe8da', 0, .1), 'sock': ('#c9c1b0', 0, .10), 'satin': ('#8f5550', 0, .56), 'felt': ('#c7b79c', 0, .08),
    'thread': ('#332620', 0, .30), 'glass': ('#0d0d0f', 0, .93), 'maryjane': ('#33222a', 0, .74), 'grey': ('#77726a', 0, .4), 'button': ('#b9ab90', 0, .6), 'gum': ('#6a4d38', 0, .2), 'white': ('#d9d2c4', 0, .35), 'red': ('#7d2c28', 0, .6)}
SWN = list(SW)                                  # 8 x 4 cells


def swatches(folder):
    n = 256
    a, k = np.zeros((n, 2 * n, 3)), np.zeros((n, 2 * n, 4))
    r = np.random.default_rng(3)
    for i, s in enumerate(SWN):
        y, x = divmod(i, 8)
        q = (slice(y * 64, y * 64 + 64), slice(x * 64, x * 64 + 64))
        c, m, g = SW[s]
        v = r.normal(0, 1, (64, 64))
        from scipy.ndimage import gaussian_filter
        v = gaussian_filter(v, 1.2, mode='wrap') * 1.6 + gaussian_filter(v, 6, mode='wrap') * 6
        a[q] = np.clip(hexc(c) * (1 + .07 * v[..., None]), 0, 1)
        k[q] = np.stack([np.full((64, 64), m), np.ones((64, 64)), np.zeros((64, 64)), np.clip(g + .05 * v, 0, 1)], -1)
    save_png(os.path.join(folder, 'mannequin_trim_albedo.png'), a)
    save_png(os.path.join(folder, 'mannequin_trim_mask.png'), k)


def cell(name, u=.5, v=.5):
    y, x = divmod(SWN.index(name), 8)
    return ((x + .08 + .84 * u) / 8, (y + .08 + .84 * v) / 4)


class Soup:
    """collects little pieces for one object"""

    def __init__(s):
        s.V, s.F, s.T, s.W = [], [], [], []

    def add(s, V, F, uv, bone):
        """uv: per vertex (n,2) or a swatch name; bone: name or {name: per vertex weight}"""
        o = len(s.V)
        V = np.asarray(V, float)
        if isinstance(uv, str):
            c = V - V.min(0)
            c = c / (c.max() + 1e-9)
            uv = [cell(uv, a, b) for a, b in zip((c[:, 0] + c[:, 1]) * .5, c[:, 2])]
        s.V += list(map(tuple, V))
        s.F += [tuple(i + o for i in f) for f in F]
        s.T += [tuple(i + o for i in f) for f in F]
        s.vt = getattr(s, 'vt', []) + list(map(tuple, uv))
        s.W += [bone] * len(V) if isinstance(bone, str) else [{b: w[i] for b, w in bone.items()} for i in range(len(V))]

    def object(s, name, mat=None):
        ob = mesh_object(name, s.V, s.F, s.T, s.vt, mats=[mat] if mat else ())
        g = {}
        for i, w in enumerate(s.W):
            for b, x in ({w: 1.} if isinstance(w, str) else w).items():
                if x > 1e-3:
                    if b not in g:
                        g[b] = ob.vertex_groups.new(name=b)
                    g[b].add([i], float(x), 'REPLACE')
        return ob


def pipe(pts, r, seg=6, closed=False, caps=True):
    """tube along points -> V, F. r scalar or per point"""
    P = np.asarray(pts, float)
    n = len(P)
    r = np.broadcast_to(np.asarray(r, float), n)
    t = np.roll(P, -1, 0) - np.roll(P, 1, 0) if closed else np.gradient(P, axis=0)
    t /= np.linalg.norm(t, axis=1, keepdims=True) + 1e-12
    u = np.cross(t[0], (0, 0, 1) if abs(t[0][2]) < .9 else (1, 0, 0))
    u /= np.linalg.norm(u)
    V, F = [], []
    for i in range(n):
        u = u - (u @ t[i]) * t[i]
        u /= np.linalg.norm(u)
        v = np.cross(t[i], u)
        for k in range(seg):
            a = 2 * np.pi * k / seg
            V.append(P[i] + r[i] * (np.cos(a) * u + np.sin(a) * v))
    for i in range(n if closed else n - 1):
        j = (i + 1) % n
        for k in range(seg):
            q = (k + 1) % seg
            F.append((i * seg + k, i * seg + q, j * seg + q, j * seg + k))
    if caps and not closed:
        F.append(tuple(range(seg))[::-1])
        F.append(tuple((n - 1) * seg + k for k in range(seg)))
    return np.array(V), F


# ------------------------------------------------------------------ lashes, tag
def lashes(R, uv, mat, length=.0062, n=24):
    """false lashes glued to the upper lid: short curved spikes on a strip"""
    k = R['P'][:NV, 2].max() / 1.8
    s = Soup()
    for q, e in R['eyes'].items():
        l = R['P'][e['loop']]
        sg = 1 if q == 'l' else -1
        o, c = e['o'], l.mean(0)
        a, b = l[np.argmin(np.abs(l[:, 0]))], l[np.argmax(np.abs(l[:, 0]))]
        up = l[l[:, 2] > np.interp(np.abs(l[:, 0]), [abs(a[0]), abs(b[0])], [a[2], b[2]]) - .0003]
        up = up[np.argsort(np.abs(up[:, 0]))]
        d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(up, axis=0), axis=1))]
        L = lambda t: np.array([np.interp(t * d[-1], d, up[:, i]) for i in range(3)])
        for i in range(n):
            t = .10 + .90 * (i + .5) / n
            p = L(t)
            out = p - o
            out /= np.linalg.norm(out)
            side = L(min(t + .02, 1)) - L(max(t - .02, 0))
            side /= np.linalg.norm(side)
            ln = length * k * (.45 + .75 * smooth(0, .75, t)) * (1 + .18 * np.sin(i * 2.4))
            fan = side * (t - .42) * .75
            m = p + (out * .80 + np.array((0, 0, .12)) + fan * .6) * ln * .55
            tip = p + (out * .92 + np.array((0, 0, .62)) + fan) * ln
            w = side * .00055 * k
            V = [p - w, p + w, m + w * .7, m - w * .7, tip]
            s.add(V, [(0, 1, 2, 3), (3, 2, 4)], np.tile(np.array(uv), (5, 1)), 'Head')
    return s.object('Lashes', mat)


def tag(R, mat, trim, number=None):
    """paper tag on a cord round the right ankle, where the game hangs its printed number (Bodies.HangTag)"""
    B = R['B']
    k = B['Head'][1][2] / 1.445
    f = B['RightFoot'][1]
    c = f + np.array((-.012, -.062, -.018)) * k                   # Unity (.012, -.018, .062) in Blender axes
    # the quad of the game: tilted 52 degrees back, five degrees askew
    import poses
    Ru = poses.axis((1, 0, 0), -52) @ poses.axis((0, 0, 1), 5) @ poses.axis((0, 1, 0), 180)
    M = poses.U2B @ Ru
    n = M @ (0, 0, 1)
    x, y = M @ (1, 0, 0), M @ (0, 1, 0)
    w, h = .033 * k, .0185 * k
    c = c - n * .0016
    # card: corners cut on the string side
    U = np.array([(-1, -1), (1, -1), (1, .45), (.72, 1), (-.72, 1), (-1, .45)], float)
    V = [c + x * a * w + y * b * h + n * (.0010 * (a * a) + .0014 * b * b) for a, b in U]
    s = Soup()
    uv = np.stack([.5 - U[:, 0] * .5, U[:, 1] * .5 + .5], 1)
    fr = (0, 1, 2, 3, 4, 5)
    fn = np.cross(V[1] - V[0], V[2] - V[1])
    if fn @ n < 0:
        fr = fr[::-1]
    s.add(V, [fr], uv, 'RightFoot')
    V2 = [v - n * .0006 for v in V]
    s.add(V2, [fr[::-1]], uv * .06 + .9, 'RightFoot')
    t = s.object('Tag', mat)
    # cord
    s = Soup()
    a = np.linspace(0, 2 * np.pi, 15)[:-1]
    sh = R['P'][:NV]
    ax = f + np.array((0, 0, .020 * k))
    pts = []
    ring = sh[(np.abs(sh[:, 2] - ax[2]) < .012 * k) & (np.linalg.norm(sh[:, :2] - ax[:2], axis=1) < .09 * k)]
    cc = (ring.min(0) + ring.max(0)) / 2
    for q in a:
        d = np.array((np.cos(q), np.sin(q)))
        r = ((ring[:, :2] - cc[:2]) @ d).max() + .0018
        pts.append((cc[0] + d[0] * r, cc[1] + d[1] * r, ax[2] - d[1] * -.010 * k))
    s.add(*pipe(pts, .0011, 5, True), 'cord', 'RightFoot')
    i = np.argmin([p[1] for p in pts])
    top = c + y * h * .8 + n * .001
    s.add(*pipe([pts[i], (np.array(pts[i]) + top) / 2 + np.array((.002, -.004, 0)), top], .0010, 5), 'cord', 'RightFoot')
    return t, s.object('Cord', trim)


def tag_texture(path, number=None, seed=1, name=None):
    r = np.random.default_rng(seed)
    from scipy.ndimage import gaussian_filter
    h, w = 160, 288
    p = np.ones((h, w, 3)) * hexc('#cbbd9c')
    nz = gaussian_filter(r.normal(0, 1, (h, w)), 1) * .9 + gaussian_filter(r.normal(0, 1, (h, w)), 14) * 9
    p *= 1 + .035 * nz[..., None]
    y, x = np.mgrid[0:h, 0:w]
    st = np.hypot((x - 226) / 60., (y - 34) / 34.)
    p = mix(p.reshape(-1, 3), hexc('#8d7550'), (.45 * smooth(.22, .0, np.abs(st - .95)) + .10 * smooth(1, .7, st)).ravel()).reshape(h, w, 3)
    e = np.minimum(np.minimum(x, w - x), np.minimum(y, h - y))
    p *= (1 - .22 * smooth(14, 0, e) * (.5 + .8 * gaussian_filter(r.random((h, w)), 5)))[..., None]
    ink = np.zeros((h, w))
    ln = text_mask(['MERRYFIELD DISPLAY'], w, 24)
    ink[h - 34:h - 10] = np.maximum(ink[h - 34:h - 10], ln * .75)
    ink[h - 38, 18:w - 18] = .6
    if number is not None:
        t = text_mask([str(number)], 180, 104, pad=.02)
        ink[12:116, 54:234] = np.maximum(ink[12:116, 54:234], t * .92)
    if name:
        t = text_mask([name], 220, 40, font='DejaVuSerif.ttf')
        ink[6:46, 34:254] = np.maximum(ink[6:46, 34:254], t * .8)
    ink *= .72 + .5 * gaussian_filter(r.random((h, w)), 1.2)
    p = p * (1 - ink[..., None]) + hexc('#26263a') * ink[..., None]
    hole = np.hypot(x - w / 2, y - (h - 8))
    p[hole < 5] = hexc('#4a4030')
    save_png(path + '_albedo.png', p)


# ------------------------------------------------------------------ cloth on a figure
def inside_flags(P, hide, V):
    """which vertices of the light mesh lie under cloth: hm08 vertices are listed by the pattern"""
    fl = np.zeros(NV, bool)
    fl[hide[hide < NV]] = True
    d, i = cKDTree(P[:NV]).query(V, k=4)
    return fl[i].mean(1) >= .75


def strip_under(ob, P, hide, keep=None):
    """removes the body under the clothes"""
    import bmesh
    V = verts(ob.data)
    fl = inside_flags(P, hide, V)
    if keep is not None:
        fl &= ~keep(V)
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    bm.verts.ensure_lookup_table()
    dead = [f for f in bm.faces if all(fl[v.index] for v in f.verts)]
    # custom normals would be lost with the topology: keep them as an attribute
    me = ob.data
    cn = np.zeros(len(me.loops) * 3, np.float32)
    me.corner_normals.foreach_get('vector', cn)
    cn = cn.reshape(-1, 3)
    lay = bm.loops.layers.float_vector.new('cn')
    for f in bm.faces:
        for l in f.loops:
            l[lay] = cn[l.index]
    bmesh.ops.delete(bm, geom=dead, context='FACES')
    bm.to_mesh(me)
    bm.free()
    a = np.zeros(len(me.loops) * 3, np.float32)
    me.attributes['cn'].data.foreach_get('vector', a)
    me.attributes.remove(me.attributes['cn'])
    me.normals_split_custom_set(a.reshape(-1, 3).tolist())
    return len(dead)


def torso_weights(P, V):
    """spine only: for sashes and brooches that must not follow an arm"""
    W = skel.weights()
    B = ('Hips', 'Spine', 'Chest', 'UpperChest')
    M = np.stack([W[b][:NV] for b in B], 1)
    ok = M.sum(1) > .55
    T_ = cKDTree(P[:NV][ok])
    d, i = T_.query(V, k=6)
    w = 1 / (d + .004)
    m = (M[ok][i] * w[..., None]).sum(1)
    m /= m.sum(1, keepdims=True)
    return {b: m[:, j] for j, b in enumerate(B)}


def sash(R, cloth, mat, row=0, rows=8, width=.088, lift=.0085, shoulder=-1):
    """satin band from one shoulder to the opposite hip, lying on whatever is worn below. shoulder -1: her right"""
    P, B = R['P'], R['B']
    k = P[:NV, 2].max() / 1.8
    tv, tf, o = [], [], 0
    for ob in cloth:
        ob.data.calc_loop_triangles()
        V = verts(ob.data)
        _, t, _ = tri_data(ob.data)
        sp = {'Hips', 'Spine', 'Chest', 'UpperChest', 'LeftShoulder', 'RightShoulder', 'Neck'}
        gi = {g.index for g in ob.vertex_groups if g.name in sp}
        w = np.array([sum(g.weight for g in v.groups if g.group in gi) for v in ob.data.vertices])
        t = t[(w[t] > .30).all(1)]
        tv.append(V)
        tf.append(t + o)
        o += len(V)
    bv = BVHTree.FromPolygons(np.concatenate(tv).tolist(), np.concatenate(tf).tolist())
    a = B['UpperChest'][2] * .30 + B['RightUpperArm' if shoulder < 0 else 'LeftUpperArm'][1] * .70 + (0, 0, .055 * k)
    b = B['Hips'][1] + np.array((-shoulder * .125 * k, 0, .015 * k))
    ax = b - a
    ax[1] = 0
    ax /= np.linalg.norm(ax)                       # long way across the chest
    nrm = np.cross(ax, (0, 1, 0))                  # the band lies in the plane spanned by ax and depth
    c = (a + b) / 2
    c[1] = B['Chest'][1][1] - .01
    n, m = 56, 5
    X = np.zeros((n, m, 3))
    for j in range(m):
        of = (j / (m - 1) - .5) * width * k
        pr = []
        for i in range(n):
            t = 2 * np.pi * i / n
            d = np.cos(t) * ax + np.sin(t) * np.array((0, -1., 0))
            o_ = c + nrm * of + d * 1.0
            h, no, _, ds = bv.ray_cast(mathutils.Vector(o_), mathutils.Vector(-d), 1.2)
            pr.append(np.linalg.norm(np.array(h) - (c + nrm * of)) if h is not None else np.nan)
        pr = np.array(pr)
        ok = np.isfinite(pr)
        pr = np.interp(np.arange(n), np.nonzero(ok)[0], pr[ok], period=n)
        # cloth under tension does not follow hollows: convex hull in the plane
        t = 2 * np.pi * np.arange(n) / n
        q = np.stack([np.cos(t) * pr, np.sin(t) * pr], 1)
        from scipy.spatial import ConvexHull
        hu = ConvexHull(q)
        for i in range(n):
            u = np.array((np.cos(t[i]), np.sin(t[i])))
            den = hu.equations[:, :2] @ u
            r = np.min(np.where(den > 1e-6, -hu.equations[:, 2] / np.maximum(den, 1e-6), 1e9))
            r = pr[i] + (r - pr[i]) * .82 + lift * (1 + .35 * np.cos(j * 2.1 + i * .7) * .5)
            X[i, j] = c + nrm * of + (u[0] * ax + u[1] * np.array((0, -1., 0))) * r
    V = X.reshape(-1, 3)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(X[:, m // 2], axis=0), axis=1))]
    tot = L[-1] + np.linalg.norm(X[-1, m // 2] - X[0, m // 2])
    F, T, vt = [], [], []
    for i in range(n + 1):
        u = (L[i] if i < n else tot) / tot
        for j in range(m):
            v = 1 - j / (m - 1)
            u_, v = (u, v) if shoulder > 0 else (1 - u, 1 - v)                     # the lettering always runs from left to right for whoever looks at it
            vt.append((u_, (row + .03 + .94 * v) / rows))
    for i in range(n):
        for j in range(m - 1):
            q = (i * m + j, i * m + j + 1, ((i + 1) % n) * m + j + 1, ((i + 1) % n) * m + j)
            r = (i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j)
            F.append(q)
            T.append(r)
    f0 = V[list(F[n // 4 * (m - 1)])]
    nn = np.cross(f0[1] - f0[0], f0[2] - f0[1])
    if nn @ (f0.mean(0) - c) < 0:
        F, T = [f[::-1] for f in F], [f[::-1] for f in T]
    ob = mesh_object('Sash', V, F, T, vt, mats=[mat])
    # it lies on the cloth, so it moves with the cloth: weights of what is underneath, evened out along the band
    names, cv, cw = [], [], []
    for o_ in cloth:
        nm = {g.index: g.name for g in o_.vertex_groups}
        for v in o_.data.vertices:
            cv.append(tuple(v.co))
            cw.append({nm[g.group]: g.weight for g in v.groups})
    names = sorted({b for w in cw for b in w if not any(q in b for q in ('LowerArm', 'Hand', 'Proximal', 'Intermediate', 'Distal', 'Leg', 'Foot', 'Toes', 'Head'))})
    M = np.array([[w.get(b, 0) for b in names] for w in cw])
    d, i = cKDTree(np.array(cv)).query(V, k=8)
    q = 1 / (d + .01)
    W = (M[i] * q[..., None]).sum(1)
    W = W.reshape(n, m, -1)
    W = W.mean(1, keepdims=True) * .6 + W * .4
    for _ in range(6):
        W = W * .5 + (np.roll(W, 1, 0) + np.roll(W, -1, 0)) * .25
    W = W.reshape(n * m, -1)
    top4 = np.sort(W, 1)[:, -4][:, None] if W.shape[1] > 4 else 0
    W = np.where(W >= top4, W, 0)
    W /= W.sum(1, keepdims=True)
    for j, bn in enumerate(names):
        g = ob.vertex_groups.new(name=bn)
        for i_ in np.nonzero(W[:, j] > 1e-3)[0]:
            g.add([int(i_)], float(W[i_, j]), 'REPLACE')
    return ob, tot


def _last(P, E, an, ball, toe, fw, sg, k, ns=17, m=14, edge=None, pad=.0028, reach=.26, blunt=1.9):
    """shoe upper and sole as one skin lofted over the foot: hull of each slice, one pointed toe box instead of toes, an open throat"""
    from scipy.spatial import ConvexHull
    sd = np.cross((0, 0, 1.), fw)
    Q = np.stack([(P[:NV] - an) @ fw, (P[:NV] - an) @ sd, P[:NV, 2]], 1)
    near = (P[:NV, 0] * sg > 0) & (np.linalg.norm(P[:NV] - an, axis=1) < reach * k) & (P[:NV, 2] < an[2] + .03 * k)
    e = E[near[E].all(1)]
    heel, tip = Q[near & (Q[:, 2] < an[2])][:, 0].min(), Q[near][:, 0].max()
    bt = (ball - an) @ fw
    s0 = bt + (tip - bt) * .22                                       # from here on the foot is replaced by a toe box
    end = tip + .010 * k
    st = np.r_[heel - .003 * k, heel + .006 * k, heel + .020 * k, np.linspace(heel + .040 * k, s0, ns - 8), np.array([s0 + (end - s0) * u for u in (.30, .58, .80, .94, 1.)])]

    def hull(t):
        a, b = Q[e[:, 0]], Q[e[:, 1]]
        m_ = (a[:, 0] - t) * (b[:, 0] - t) < 0
        a, b = a[m_], b[m_]
        w = ((t - a[:, 0]) / (b[:, 0] - a[:, 0]))[:, None]
        q = (a + (b - a) * w)[:, 1:]
        return q[ConvexHull(q).vertices]
    V, tw = [], []
    base = hull(s0)
    hs = [hull(float(np.clip(t, heel + .005 * k, s0))) for t in st]
    hs[0] = hs[1] = hs[2]                                           # the counter: closed at the back, a little wider than the tendon
    y0 = np.array([h[:, 0].min() / 2 + h[:, 0].max() / 2 for h in hs])
    thr = bt - .012 * k                                             # throat: the vamp closes just behind the toes
    phi = np.linspace(0, 1, m + 1)
    for i, t in enumerate(st):
        h = hs[i]
        zb, zt = h[:, 1].min(), h[:, 1].max()
        cy = y0[i]
        lim = edge(t) if edge else an[2] + .016 * k - smooth(heel + .015 * k, thr - .010 * k, t) * (an[2] - .020 * k) * .60   # height of the edge
        u = np.clip((t - s0) / (end - s0), 0, 1)
        zt_ = min(zt, lim) if t < thr or edge else zt
        cz = zb + (zt_ - zb) * .5
        d = np.stack([np.sin(2 * np.pi * phi), -np.cos(2 * np.pi * phi)], 1)   # 0 = sole, 1/2 = top
        H = ConvexHull(h)
        def ray(d_):
            den = H.equations[:, :2] @ d_
            off = H.equations[:, :2] @ np.array((cy, cz)) + H.equations[:, 2]
            return np.min(np.where(den > 1e-6, -off / np.maximum(den, 1e-6), 1e9))
        full = i == 0 or (t >= thr if edge is None else lim >= zt)
        # both halves run from the edge (or the ridge) down to the middle of the sole
        for side in (-1, 1):
            if not full:
                A = np.linspace(.3, np.pi - .02, 60)
                z = np.array([cz - np.cos(a) * ray(np.array((side * np.sin(a), -np.cos(a)))) for a in A])
                j_ = np.nonzero(z >= lim)[0]
                am = A[j_[0]] if len(j_) else np.pi * .97
                if edge is None:
                    am = am + (np.pi - am) * smooth(thr - .030 * k, thr, t) ** 2
            else:
                am = np.pi
            row = []
            for a in np.linspace(am, 0, m // 2 + 1):
                r = ray(np.array((side * np.sin(a), -np.cos(a)))) + pad * k
                q = np.array((cy + side * np.sin(a) * r, cz - np.cos(a) * r))
                row.append(q)
            row = np.array(row)
            if u > 0:                                                 # the box: narrows to an almond tip, gets flat
                w = (1 - u ** 2.3) ** (1 / blunt)
                row[:, 0] = cy + (row[:, 0] - cy) * max(w, .02)
                zt2 = zb + (row[:, 1].max() - zb) * (1 - .38 * u)
                row[:, 1] = zb + (row[:, 1] - zb) * (1 - .38 * u) * (max(w, .02) ** .45) + .004 * k * u * (1 - w ** .3)
            row[:, 1] = np.maximum(row[:, 1], .0025)
            if i == 0:                                                # back of the counter: closed, rounded
                row[:, 0] = cy + (row[:, 0] - cy) * .50
                row[:, 1] = np.minimum(row[:, 1], lim)
            if i == 1:
                row[:, 0] = cy + (row[:, 0] - cy) * .88
            row = row if side < 0 else row[::-1][1:]
            for q in row:
                V.append(an * (1, 1, 0) + fw * (t + (.007 * k * smooth(zb + .02 * k, lim, q[1]) if i < 2 else 0)) + sd * q[0] + np.array((0, 0, q[1])))
                tw.append(smooth(bt - .01 * k, bt + .015 * k, t))
    V = np.array(V)
    n = m + 1
    F = [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(len(st) - 1) for j in range(m)]
    F += [tuple(range(n))[::-1]]
    f = V[list(F[m // 2 - 1])]
    if np.cross(f[1] - f[0], f[2] - f[1])[2] > 0:                       # the sole faces down
        F = [q[::-1] for q in F]
    return V, F, np.array(tw)


def pumps(R, trim, colour='leather', tris_=760):
    """court shoes grown from the foot itself: the arched feet of a female figure need heels"""
    P = R['P']
    k = P[:NV, 2].max() / 1.8
    F, _ = mh.faces('body')
    s = Soup()
    cov = []
    E = edges_of(F)
    for N, q, S_, sg in skel.SIDES:
        an, ball, toe = R['B'][N + 'Foot'][1], R['B'][N + 'Toes'][1], R['B'][N + 'Toes'][2]
        fw = ball - an
        fw[2] = 0
        fw /= np.linalg.norm(fw)
        rel = P[:NV] - an
        t = rel @ fw
        top = an[2] + .012 * k - smooth(-.01 * k, .055 * k, t) * (an[2] - .010 * k) * .62
        sel = (np.linalg.norm(rel, axis=1) < .24 * k) & (P[:NV, 2] < top) & (P[:NV, 0] * sg > 0)
        used = np.nonzero(sel)[0]
        cov.append(used[P[used, 2] < top[used] - .010 * k])
        c, cf, tw = _last(P, E, an, ball, toe, fw, sg, k)
        uv = np.array([cell(colour, u, v) for u, v in zip(np.clip((c @ fw - (an @ fw)) / (.25 * k) + .4, 0, 1), np.clip(c[:, 2] / (.12 * k), 0, 1))])
        ti = len(s.W)
        s.add(c, cf, uv, N + 'Foot')
        for i, w in enumerate(tw):
            s.W[ti + i] = {N + 'Foot': 1 - w, N + 'Toes': w}
        # heel
        rear = c[(c @ fw) < (c @ fw).min() + .02 * k]
        bk = np.array([rear[:, 0].min() + rear[:, 0].max(), rear[:, 1].min() + rear[:, 1].max(), 0]) / 2
        bk = bk + fw * ((c @ fw).min() - bk @ fw)
        hz = c[(c @ fw) < (bk @ fw) + .03 * k][:, 2].min()
        ce = bk + fw * .027 * k
        V, Fh = [], []
        for z, r, sh in ((hz + .012 * k, .022, 0), (hz - .004 * k, .019, .001), (hz * .5, .0105, .004), (.0005, .0085, .006)):
            for j in range(10):
                a = 2 * np.pi * j / 10
                sd = np.cross(fw, (0, 0, 1))
                u = np.cos(a)
                V.append(np.array((ce[0], ce[1], z)) + (fw * (min(u, .55) * r + sh) + sd * np.sin(a) * r * .92) * k)
        for i in range(3):
            for j in range(10):
                Fh.append((i * 10 + j, i * 10 + (j + 1) % 10, (i + 1) * 10 + (j + 1) % 10, (i + 1) * 10 + j))
        Fh.append(tuple(30 + j for j in range(10)))
        v = np.array(V)
        f0 = Fh[0]
        nn = np.cross(v[f0[1]] - v[f0[0]], v[f0[2]] - v[f0[1]])
        if nn @ (v[f0[0]] - ce) * 1 < 0:
            Fh = [f[::-1] for f in Fh]
        s.add(V, Fh, colour, N + 'Foot')
    ob = s.object('Shoes', trim)
    figure.decimate(ob, tris_)
    figure.triangulate(ob)
    return ob, np.unique(np.concatenate(cov))


def glasses(R, trim, colour='horn', w=.026, h=.0205, bridge=.0085, r=.0016, drop=.004, square=.35):
    """plastic frames without lenses, as display frames come"""
    P, e = R['P'], R['eyes']
    k = P[:NV, 2].max() / 1.8
    s = Soup()
    body = BVHTree.FromPolygons(P[:NV].tolist(), [tuple(f) for f in mh.faces('body')[0]])
    z0 = (e['l']['mid'][2] + e['r']['mid'][2]) / 2 - drop * k
    nose = body.ray_cast(mathutils.Vector((0, -1, z0 + .003 * k)), mathutils.Vector((0, 1, 0)))[0]
    y0 = nose[1] - .0025 * k
    ear = mh.joint(P, 'head')
    for sg in (1, -1):
        cx = sg * (bridge + w) * k
        pts = []
        for i in range(24):
            a = 2 * np.pi * i / 24
            c, d = np.cos(a), np.sin(a)
            ex = 1 - square
            x = np.sign(c) * abs(c) ** ex * w * k
            z = np.sign(d) * abs(d) ** ex * h * k
            z += .0014 * k * (c * 1) * (1 if d > 0 else 0)
            pts.append((cx + sg * x, y0 + .012 * k * (abs(cx + sg * x) / (.06 * k)) ** 2, z0 + z))
        s.add(*pipe(pts, r * k, 6, True), colour, 'Head')
        # temple
        x1 = sg * (bridge + 2 * w + .001) * k
        side = np.abs(P[:NV][np.abs(P[:NV, 2] - z0) < .02 * k][:, 0])
        yb = ear[1] + .006 * k
        hx_ = [np.abs(P[:NV, 0][(np.abs(P[:NV, 2] - z0) < .012 * k) & (np.abs(P[:NV, 1] - y) < .02 * k)]).max() for y in (y0 + .05 * k, yb)]
        y1 = y0 + .012 * k * (abs(x1) / (.06 * k)) ** 2
        s.add(*pipe([(x1, y1, z0 + h * .55 * k), (sg * max(abs(x1) + .002, 0), y1 + .010 * k, z0 + h * .6 * k), (sg * (max(hx_[0], abs(x1)) + .001), (y1 + yb) / 2, z0 + h * .55 * k), (sg * (min(hx_[1], .082 * k) - .004 * k), yb, z0 + h * .42 * k), (sg * (min(hx_[1], .082 * k) - .010 * k), yb + .016 * k, z0 - h * .5 * k)], r * k, 6), colour, 'Head')
    s.add(*pipe([(-bridge * k, y0 + .0004, z0 + h * .35 * k), (0, y0 - .0012 * k, z0 + h * .50 * k), (bridge * k, y0 + .0004, z0 + h * .35 * k)], r * k, 6), colour, 'Head')
    return s.object('Glasses', trim)


def brooch(R, cloth, trim, at=(-.068, .285)):
    """enamel daffodil pinned on the side the sash leaves free. at: (x, height above the waist seam) in metres of a 1.8 m figure"""
    P = R['P']
    k = P[:NV, 2].max() / 1.8
    bv = [BVHTree.FromPolygons(verts(o.data).tolist(), tri_data(o.data)[1].tolist()) for o in cloth]
    z = R['S']['waist'][0][2] + at[1] * k
    hit = [b.ray_cast(mathutils.Vector((at[0] * k, -1, z)), mathutils.Vector((0, 1, 0)), 2) for b in bv]
    hit = min([h for h in hit if h[0] is not None], key=lambda h: h[3])
    c, n = np.array(hit[0]), np.array(hit[1])
    n = n if n[1] < 0 else -n
    n = n * .8 + np.array((0, -.2, 0))
    n /= np.linalg.norm(n)
    x = np.cross((0, 0, 1), n)
    x /= np.linalg.norm(x)
    y = np.cross(n, x)
    c = c + n * .003 * k
    s = Soup()
    w = {b: v for b, v in torso_weights(P, np.array([c])).items()}
    W = lambda m: {b: np.repeat(v, m) for b, v in w.items()}
    r = .0135 * k
    for i in range(6):
        a = np.pi / 3 * i + .2
        d, q = np.cos(a) * x + np.sin(a) * y, -np.sin(a) * x + np.cos(a) * y
        lift = n * (.0012 if i % 2 else .0004)
        V = [c + lift + d * r * .22, c + lift + d * r * .62 + q * r * .30 + n * .0012, c + lift + d * r * 1.04 + n * .0004, c + lift + d * r * .62 - q * r * .30 + n * .0012, c + lift + d * r * .62 + n * .0022]
        s.add(V, [(0, 3, 4), (3, 2, 4), (2, 1, 4), (1, 0, 4)], 'petal', W(5))
    pr = [(0, .30), (.0035, .34), (.0058, .42), (.0064, .50), (.0056, .40), (.0030, .20)]
    V, F = [], []
    for j, (h, q) in enumerate(pr):
        for i in range(10):
            a = 2 * np.pi * i / 10
            V.append(c + n * (h * k + .001) + (np.cos(a) * x + np.sin(a) * y) * r * q * (1 + (.08 if j in (2, 3) else 0) * (-1) ** i))
    for j in range(len(pr) - 1):
        for i in range(10):
            F.append((j * 10 + i, j * 10 + (i + 1) % 10, (j + 1) * 10 + (i + 1) % 10, (j + 1) * 10 + i))
    F.append(tuple(50 + i for i in range(10)))
    s.add(V, F, 'trumpet', W(len(V)))
    st = [c - n * .0005 + (-y * .6 + x * .1) * r * .3, c - y * r * 1.3 + x * r * .18, c - y * r * 2.1 + x * r * .1]
    V, F = pipe(st, .0010 * k, 5)
    s.add(V, F, 'leaf', W(len(V)))
    V = [c - y * r * 1.9 + x * r * .1, c - y * r * 1.1 + x * r * .75 + n * .001, c - y * r * .3 + x * r * 1.15, c - y * r * 1.0 + x * r * .45 + n * .002]
    s.add(V, [(0, 1, 2, 3)], 'leaf', W(4))
    return s.object('Brooch', trim)


def sash_texture(base, w=2048, h=1024, rows=8):
    """eight satin bands, one number each"""
    from scipy.ndimage import gaussian_filter
    import paint
    r = np.random.default_rng(9)
    q = h // rows
    im = np.zeros((h, w, 3))
    sm = np.zeros((h, w))
    ht = np.zeros((h, w))
    for i in range(rows):
        y, x = np.mgrid[0:q, 0:w]
        v = (y + .5) / q
        nz = gaussian_filter(r.normal(0, 1, (q, w)), (14, 40)) * 60
        weave = r.normal(0, 1, (q, 1)) * .4 + gaussian_filter(r.normal(0, 1, (q, w)), (.6, 6)) * 2.2
        c = hexc('#b9ad94') * (1 + .030 * weave + .05 * nz)[..., None]
        ed = np.minimum(v, 1 - v)
        ink = hexc('#5d2b2c')
        c = np.where(((ed > .10) & (ed < .135))[..., None], ink * (1 + .05 * weave)[..., None], c)
        # shoulder -> hip across the front is u .02 .. .45; the back repeats it
        t = np.zeros((q, w))
        for u0 in (.075, .575):
            m = text_mask(['CONTESTANT'], int(w * .20), int(q * .40), font='DejaVuSerif-Bold.ttf', pad=.01)
            n = text_mask([str(i + 1)], int(w * .060), int(q * .66), font='DejaVuSerif-Bold.ttf', pad=.01)
            x0 = int(u0 * w)
            t[(q - m.shape[0]) // 2:(q - m.shape[0]) // 2 + m.shape[0], x0:x0 + m.shape[1]] = m
            x1 = x0 + m.shape[1] + int(w * .012)
            t[(q - n.shape[0]) // 2:(q - n.shape[0]) // 2 + n.shape[0], x1:x1 + n.shape[1]] = n
        t *= .80 + .25 * gaussian_filter(r.random((q, w)), 1.5)
        c = c * (1 - t[..., None]) + ink * t[..., None]
        fox = np.clip(nz * .5, 0, 1)[..., None] * .25                        # old water marks
        c = c * (1 - fox) + hexc('#8a7657') * fox
        st = np.abs(ed - .055) < .012
        c = np.where((st & ((x // 5) % 2 == 0))[..., None], c * .82, c)
        a = slice(i * q, i * q + q)
        im[a], sm[a], ht[a] = c, .56 + .05 * weave - .22 * t - .1 * fox[..., 0], .25 * weave + nz * .6 + t * .5
    # row 0 sits at v = 0 (bottom of the texture)
    im, sm, ht = (np.concatenate([z[i * q:(i + 1) * q] for i in range(rows)]) for z in (im, sm, ht))
    save_png(base + '_albedo.png', np.clip(im, 0, 1))
    mk = np.stack([np.zeros_like(sm), np.ones_like(sm), np.zeros_like(sm), np.clip(sm, 0, 1)], -1)
    save_png(base + '_mask.png', mk[::2, ::2])
    gy, gx = np.gradient(ht)
    n = np.stack([-gx, -gy, np.ones_like(gx)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    save_png(base + '_normal.png', (n * .5 + .5)[::2, ::2])
