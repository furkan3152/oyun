"""python plush.py        The Peeky plush the mall sold in 1996: velboa over polyester, plastic lens eyes, embroidered smile, felt hands and shoes, satin ribbon,
sewn-in care label. A cheap product, made honestly and a little crooked. Sits 24 cm high, origin on the shelf under its seat."""
import json, os, sys
import numpy as np
import bpy, mathutils
from mathutils.bvhtree import BVHTree
from mq import *
import figure, paint, kit
import build as bd

nz = paint.Noise(17)
FUR, FELT, SHOE, RIB, EYE, THREAD, BADGE, LABEL, TAG = range(9)


class Set:
    def __init__(s):
        s.V, s.F, s.k, s.c, s.n = [], [], [], [], 0
        s.uvw = []

    def add(s, V, F, kind, chart=None):
        """chart: per face id (any ints) or None for one"""
        o = sum(len(v) for v in s.V)
        s.V.append(np.asarray(V, float))
        s.F += [tuple(int(i) + o for i in f) for f in F]
        s.k += [kind] * len(F)
        ch = np.zeros(len(F), int) if chart is None else np.asarray(chart)
        s.c += list(ch + s.n)
        s.n += int(ch.max()) + 1


def frame(d, up=(0, 0, 1)):
    d = np.asarray(d, float) / np.linalg.norm(d)
    x = np.cross(up, d)
    x /= np.linalg.norm(x) + 1e-12
    return np.stack([x, np.cross(d, x), d], 1)


def ball(c, r, R=np.eye(3), nu=26, nv=17, f=None, lump=.05, seed=0., seams=()):
    """a stuffed oval: radii r, lumps, pinched along the seams (angles round the long axis, degrees)"""
    V, F, ch = [], [], []
    for j in range(nv + 1):
        th = np.pi * j / nv
        for i in range(nu):
            a = 2 * np.pi * i / nu
            V.append((np.sin(th) * np.sin(a), -np.sin(th) * np.cos(a), np.cos(th)))
    V = np.array(V)
    az = np.degrees(np.arctan2(V[:, 0], -V[:, 1]))
    q = V * np.asarray(r)
    if f is not None:
        q = f(q, V)
    m = 1 + lump * (nz.fbm(V * 1.2 + seed, 1.7, 3) - .5) * 2
    for s in seams:
        d = np.abs((az - s + 180) % 360 - 180) * np.sin(np.arccos(np.clip(V[:, 2], -1, 1)))
        m = m * (1 - .035 * np.exp(-(d / 7) ** 2))
    q = q * m[:, None]
    for j in range(nv):
        for i in range(nu):
            i2 = (i + 1) % nu
            t = (j * nu + i, (j + 1) * nu + i, (j + 1) * nu + i2, j * nu + i2)
            if j == 0:
                t = t[:3]
            elif j == nv - 1:
                t = (t[0], t[1], t[3])
            F.append(t)
            ch.append(int(((i + .5) / nu * 4) % 4))
    return np.asarray(c) + q @ np.asarray(R).T, F, ch


def limb(P, r, seg=14, n=16, lump=.10, seed=0.):
    """stuffed tube along a curve; creased where it bends"""
    c = paint.curve(P, n)
    t = np.gradient(c, axis=0)
    t /= np.linalg.norm(t, axis=1, keepdims=True)
    u = np.array((1., 0, 0)) if abs(t[0][0]) < .8 else np.array((0, 0, 1.))
    V, F, ch = [], [], []
    R = np.interp(np.linspace(0, 1, n), np.linspace(0, 1, len(r)), r)
    k = np.linalg.norm(np.gradient(t, axis=0), axis=1)
    for i in range(n):
        u = u - (u @ t[i]) * t[i]
        u /= np.linalg.norm(u)
        v = np.cross(t[i], u)
        for j in range(seg):
            a = 2 * np.pi * j / seg
            d = np.cos(a) * u + np.sin(a) * v
            q = c[i] + d * R[i]
            w = 1 + lump * (nz.fbm(q[None] * 1 + seed, 42, 3)[0] - .5) * 2 - .05 * np.sin(i * 2.1 + a) * min(k[i] * 6, 1)
            V.append(c[i] + d * R[i] * w)
    for i in range(n - 1):
        for j in range(seg):
            F.append((i * seg + j, i * seg + (j + 1) % seg, (i + 1) * seg + (j + 1) % seg, (i + 1) * seg + j))
            ch.append(0 if j < seg // 2 else 1)
    for e, o in ((0, -1), (n - 1, 1)):
        b = len(V)
        V.append(c[e] + t[e] * o * R[e] * .55)
        for j in range(seg):
            f = (e * seg + (j + 1) % seg, e * seg + j, b)
            F.append(f if o < 0 else f[::-1])
            ch.append(0 if j < seg // 2 else 1)
    return np.array(V), F, ch


def pad(outline, c, R, h, n_in=3):
    """two layers of felt sewn round the edge with a little stuffing between"""
    o = np.asarray(outline, float)
    ce = o.mean(0)
    V, F, ch = [], [], []
    m = len(o)
    for sd in (1, -1):
        b = len(V)
        for k in range(n_in + 1):
            t = k / n_in
            for p in o:
                q = p + (ce - p) * t * .92
                z = h * np.sqrt(max(0, 1 - (1 - t) ** 2.4)) * sd
                V.append((q[0], q[1], z))
        V.append((ce[0], ce[1], h * sd))
        for k in range(n_in):
            for j in range(m):
                f = (b + k * m + j, b + k * m + (j + 1) % m, b + (k + 1) * m + (j + 1) % m, b + (k + 1) * m + j)
                F.append(f if sd > 0 else f[::-1])
                ch.append(0 if sd > 0 else 1)
        for j in range(m):
            f = (b + n_in * m + j, b + n_in * m + (j + 1) % m, len(V) - 1)
            F.append(f if sd > 0 else f[::-1])
            ch.append(0 if sd > 0 else 1)
    return np.asarray(c) + np.array(V) @ np.asarray(R).T, F, ch


HAND = [(-.010, -.012), (.010, -.012), (.0135, .002), (.0215, .006), (.0245, .013), (.0195, .0165), (.0125, .0135), (.0125, .026), (.0080, .0305), (.0040, .027), (.0005, .0325), (-.0045, .032), (-.0060, .0275), (-.0105, .0285), (-.0140, .024), (-.0135, .008)]


def build():
    s = Set()
    zc, tilt = .168, rot('y', 7) @ rot('x', 9)                                     # the head is too heavy for the neck
    hc = np.array((.004, -.012, zc))

    def bodyf(q, V):
        z = V[:, 2]
        w = 1.06 - .20 * z - .05 * smooth(.3, .9, z)
        q = q * np.c_[w, w * (1 + .10 * smooth(.2, -.6, z) * (V[:, 1] < 0)), np.ones(len(z))]
        q[:, 2] = np.maximum(q[:, 2], -.052)
        return q
    V, F, c = ball((0, .004, .0525), (.0505, .0455, .060), f=bodyf, seed=3, seams=(0, 180, 90, -90), lump=.045)
    s.add(V, F, FUR, c)
    body = BVHTree.FromPolygons(V.tolist(), F)

    def headf(q, V):
        z = V[:, 2]
        q = q * np.c_[1 + .055 * smooth(.2, -.7, z), np.ones(len(z)), np.ones(len(z))]
        q[:, 0] *= 1 - .05 * smooth(-.2, .8, V[:, 0]) * smooth(-.2, .6, z)                # squashed in the carton
        q[:, 1] = np.where(q[:, 1] < 0, q[:, 1] * .93, q[:, 1])
        return q
    V, F, c = ball(hc, (.0595, .0510, .0700), tilt, nu=44, nv=28, f=headf, seed=9, seams=(0, 180, 78, -78), lump=.035)
    s.add(V, F, FUR, c)
    head = BVHTree.FromPolygons(V.tolist(), F)
    on = lambda az, el: head.ray_cast(mathutils.Vector(hc + tilt @ (np.array((np.sin(np.radians(az)) * np.cos(np.radians(el)), -np.cos(np.radians(az)) * np.cos(np.radians(el)), np.sin(np.radians(el)))) * .3)),
                                      mathutils.Vector(-(tilt @ np.array((np.sin(np.radians(az)) * np.cos(np.radians(el)), -np.cos(np.radians(az)) * np.cos(np.radians(el)), np.sin(np.radians(el)))))))
    # lens eyes: a grey plastic barrel, a black dome in it; not quite level, one glued a little deeper
    for az, el, deep in ((-21.5, 6.0, .0008), (22.5, 8.2, -.0004)):
        h = on(az, el)
        p, n = np.array(h[0]), np.array(h[1])
        n = n * .6 + (tilt @ np.array((np.sin(np.radians(az)) * .6, -1, .08))) * .5
        R = frame(n)
        pr = [(.0098, -.004), (.0098, .0024), (.0092, .0033), (.0080, .0033), (.0077, .0018), (.0077, .0020), (.0062, .0040), (.0036, .0052), (0, .0056)]
        V, F = [], []
        m = 18
        for r, z in pr:
            for i in range(m):
                a = 2 * np.pi * i / m
                V.append(p + R @ np.array((r * np.cos(a), r * np.sin(a), z - deep)))
        for j in range(len(pr) - 1):
            for i in range(m):
                q = (j * m + i, j * m + (i + 1) % m, (j + 1) * m + (i + 1) % m, (j + 1) * m + i)
                F.append(q if j < len(pr) - 2 else q[:3])
        s.add(V, F, EYE, [0 if j < 5 * m else 1 for j in range(len(F))])
    # embroidered smile: a short shallow curve, back stitch in brown thread, the last one pulled
    pts = []
    for az in np.linspace(-19, 20, 24):
        h = on(az, -24 + 5.5 * (abs(az) / 20) ** 2 + .25 * np.sin(az * .2))
        pts.append(np.array(h[0]) + np.array(h[1]) * .0007)
    pts = np.array(pts)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pts, axis=0), axis=1))]
    at = lambda t: np.array([np.interp(t * L[-1], L, pts[:, i]) for i in range(3)])
    for i in range(8):
        a, b = i / 8 + .004, (i + 1) / 8 - .012
        q = [at(a + (b - a) * x) for x in (0, .5, 1)]
        q[0], q[2] = q[0] + (0, .0010, 0), q[2] + (0, .0010, 0)                       # in and out of the cloth
        s.add(*kit.pipe(q, .00062, 6), THREAD)
    # arms, long and thin, one hand resting on the leg
    for sg, P in ((1, [(.036, .000, .098), (.058, -.010, .078), (.062, -.030, .052), (.050, -.052, .035)]), (-1, [(-.036, .000, .098), (-.060, -.004, .074), (-.071, -.014, .042), (-.076, -.034, .0165)])):
        V, F, c = limb(P, [.0135, .0125, .0110, .0105, .0100], seed=sg)
        s.add(V, F, FUR, c)
        d = np.array(P[-1]) - np.array(P[-2])
        d = d / np.linalg.norm(d)
        n = np.array((sg * .45, -.25, .85)) if sg > 0 else np.array((-.25, -.1, 1))
        R = frame(np.cross(np.cross(d, n), d), d)
        # local: x across, y along the hand, z out of the back of the hand
        X = np.stack([np.cross(d, R[:, 2]) * -sg, d, R[:, 2]], 1)
        if np.linalg.det(X) < 0:
            o = np.array(HAND)[::-1] * (1, 1)
            V, F, c = pad(o, np.array(P[-1]) + d * .014, X, .0042)
        else:
            V, F, c = pad(HAND, np.array(P[-1]) + d * .014, X, .0042)
        s.add(V, _out(V, F), FELT, c)
    # legs straight out, turned a little, feet dropped sideways
    for sg, P, tw in ((1, [(.024, -.022, .021), (.034, -.062, .021), (.043, -.106, .0175)], 24), (-1, [(-.024, -.022, .021), (-.036, -.060, .023), (-.046, -.100, .0170)], -38)):
        V, F, c = limb(P, [.0170, .0165, .0150, .0135], seed=5 * sg)
        s.add(V, F, FUR, c)
        d = np.array(P[-1]) - np.array(P[-2])
        d /= np.linalg.norm(d)

        def shoe(q, V):
            q = q.copy()
            q[:, 0] = np.maximum(q[:, 0], -.0095)
            return q
        R = np.stack([np.cross(d, (0, 0, 1)), np.array((0, 0, 1.)), d], 1)
        up = rot('y', tw) @ np.array((0, 0, 1.))
        x = up - (up @ d) * d
        x /= np.linalg.norm(x)
        R = np.stack([d, np.cross(x, d), x], 1)                                # sole looks along d, toe up along x
        V, F, c = ball(np.array(P[-1]) + d * .007 + x * .010, (.0115, .0155, .0245), R, nu=18, nv=12, seed=7 * sg, lump=.05, seams=(90, -90))
        V[:, 2] = np.maximum(V[:, 2], .0005)
        s.add(V, _out(V, F), SHOE, c)
    # ribbon round the neck, one end hanging, badge stitched on
    m = 40
    V, F = [], []
    for i in range(m):
        a = 2 * np.pi * i / m
        for j in range(4):
            v = (j - 1.5) / 1.5
            z = .1085 + .0055 * v + .0035 * np.cos(a) + .0012 * np.sin(a * 5)
            d = np.array((np.sin(a), -np.cos(a), 0))
            h = body.ray_cast(mathutils.Vector((d[0] * .2, .004 + d[1] * .2, min(z, .104))), mathutils.Vector(-d))[0]
            r = np.linalg.norm(np.array(h)[:2] - (0, .004)) if h is not None else .03
            V.append(np.array((0, .004, z)) + d * (max(r, .034) + .0022 + .0010 * np.sin(a * 9 + j)))
    for i in range(m):
        for j in range(3):
            F.append((i * 4 + j, ((i + 1) % m) * 4 + j, ((i + 1) % m) * 4 + j + 1, i * 4 + j + 1))
    s.add(V, _out(np.array(V), F), RIB, [i // (3 * 20) for i in range(len(F))])
    def front(x, z, o=0.):
        h = body.ray_cast(mathutils.Vector((x, -.3, z)), mathutils.Vector((0, 1, 0)))
        if h[0] is None:
            h = body.find_nearest(mathutils.Vector((x, -.05, z)))
        n = np.array(h[1])
        n = n if n[1] < 0 else -n
        return np.array(h[0]) + n * (.0012 + o)
    for x0, x1, z1, tw in ((-.003, -.013, .068, .5), (.004, .010, .076, -.4)):
        V, F = [], []
        for i in range(9):
            t = i / 8
            c = np.array((x0 + (x1 - x0) * t, 0, .106 + (z1 - .106) * t))
            for j in range(3):
                x = c[0] + (j - 1) * .0052
                p = front(x, min(c[2], .100), .001 + .0016 * np.sin(t * 6 + tw * 3) * t)
                V.append((p[0], p[1] - (.0022 if t < .2 else 0), c[2] + (.004 * (j == 1) if i == 8 else 0)))
        for i in range(8):
            for j in range(2):
                F.append((i * 3 + j, (i + 1) * 3 + j, (i + 1) * 3 + j + 1, i * 3 + j + 1))
        s.add(V, _face(np.array(V), F, (0, -1, 0)), RIB)
    # badge
    V, F = [], []
    q = 11
    for i in range(q):
        for j in range(5):
            x, z = .0205 + (i / (q - 1) - .5) * .034, .084 + (j / 4 - .5) * .0135 + .05 * ((i / (q - 1)) - .5) * .034
            V.append(front(x, z, .0024))
    for i in range(q - 1):
        for j in range(4):
            F.append((i * 5 + j, (i + 1) * 5 + j, (i + 1) * 5 + j + 1, i * 5 + j + 1))
    s.add(V, _face(np.array(V), F, (0, -1, 0)), BADGE)
    # care label sewn into the side seam, sticking out
    V, F = [], []
    for i in range(6):
        t = i / 5
        for j in range(4):
            V.append((-.0475 - .024 * t, .012 + (j / 3 - .5) * .016, .040 + .006 * np.sin(t * 2.6) - .010 * t * t))
    for i in range(5):
        for j in range(3):
            F.append((i * 4 + j, (i + 1) * 4 + j, (i + 1) * 4 + j + 1, i * 4 + j + 1))
    s.add(V, _face(np.array(V), F, (0, 0, 1)), LABEL)
    # price tag on a plastic thread through the ear line of the head seam
    h = on(80, 12)
    p = np.array(h[0])
    s.add(*kit.pipe([p - (.003, 0, 0), p + (.010, -.004, -.006), p + (.013, -.008, -.020)], .00035, 4), LABEL)
    o = p + np.array((.0135, -.009, -.0215))
    ax, ay = np.array((.35, -.93, .05)), np.array((-.10, .02, -1.))
    ax /= np.linalg.norm(ax)
    ay -= (ay @ ax) * ax
    ay /= np.linalg.norm(ay)
    c = [(-.4, 0), (.4, 0), (1, .22), (1, 1.6), (0, 1.62), (-1, 1.6), (-1, .22)]
    V = [o + ax * a * .0125 + ay * b * .021 + np.cross(ax, ay) * .0012 * b * b for a, b in c]
    q = _face(np.array(V), [tuple(range(7))], (1, -.4, 0))
    s.add(V, q, TAG)
    s.add([v - np.array((.94, .35, 0)) * .0004 for v in V], [f[::-1] for f in q], TAG)
    return s


def _out(V, F):
    """faces look away from the middle"""
    V = np.asarray(V)
    c = V.mean(0)
    a = 0.
    for f in F:
        v = V[list(f)]
        a += np.cross(v[1] - v[0], v[2] - v[0]) @ (v.mean(0) - c)
    return F if a > 0 else [f[::-1] for f in F]


def _face(V, F, d):
    v = V[list(F[len(F) // 2])]
    return F if np.cross(v[1] - v[0], v[2] - v[0]) @ np.asarray(d, float) > 0 else [f[::-1] for f in F]


def plush(tex=True):
    reset()
    s = build()
    V = np.concatenate(s.V)
    ob = mesh_object('PeekyPlush', V, s.F)
    k = np.array(s.k)
    a = ob.data.attributes.new('part', 'INT', 'FACE')
    a.data.foreach_set('value', k.astype(np.int32))
    sc = np.choose(k, [1., 1., 1., .9, 1.3, .6, 2.6, 1.4, 1.6])
    unwrap(ob, np.array(s.c), sc, .004)
    uvc = _planar(ob, k)
    figure.triangulate(ob)
    base = os.path.join(bd.OUTE, 'peeky_plush')
    if tex:
        paint_it(ob, base, uvc, 512 if bd.FAST else 1024)
    ob.data.materials.clear()
    ob.data.materials.append(bd.mat('mat_peeky_plush'))
    p = os.path.join(bd.OUTE, 'PeekyPlush.fbx')
    export_fbx(p, [ob], None)
    json.dump(dict(materials=dict(mat_peeky_plush=bd.ent('peeky_plush', double_sided=True)), facts=dict(triangles=tris(ob.data), height=round(float(V[:, 2].max()), 3), note='sitting; origin under the seat, faces +Z in Unity')), open(p[:-4] + '.json', 'w'), indent=1)
    bd.log('PeekyPlush', tris(ob.data), 'height', V[:, 2].max())


def _planar(ob, k):
    """frames of the printed pieces: {kind: (origin, x axis, y axis, w, h)}"""
    V = verts(ob.data)
    out = {}
    for q in (BADGE, LABEL, TAG):
        i = np.unique([v for p, kk in zip(ob.data.polygons, k) if kk == q for v in p.vertices])
        P = V[i]
        if q == LABEL:
            P = P[P[:, 0] < -.04]
        out[q] = P
    return out


def paint_it(ob, base, pc, size):
    T = paint.Texels(ob, size, 23)
    P, N, n = T.P, T.N, T.nz
    a = figure.bake(ob, None, size // 2, 'AO', 32, dist=.030)[..., 0]
    T.ao = np.clip(bd.up2(a, size)[T.R.mask] * 1.06, 0, 1)
    fur, felt, shoe, rib = (T.part == q for q in (FUR, FELT, SHOE, RIB))
    # velboa: 2 mm pile that lies in strokes and catches the light in patches
    q = np.stack([P[:, 0], P[:, 1], P[:, 2] * .35], 1)
    f1, f2 = n.fbm(q, 2400, 2), n.fbm(q + 3, 900, 3)
    brush = n.fbm(P, 95, 3)
    pile = .5 * f1 + .5 * f2
    c = hexc('#9c8350')
    T.col[:] = c
    T.col = T.col * (.60 + .55 * pile + .30 * (brush - .5))[:, None]
    T.lay(T.col * (.88, .80, .66), smooth(.4, .7, n.fbm(P + 1, 26, 3)) * .6)
    T.sm[:] = .13 + .05 * brush
    T.h += 4.5e-4 * pile + 5e-4 * brush
    # seams: the pile parts and the backing shows
    hc, ti = np.array((.004, -.012, .168)), rot('y', 7) @ rot('x', 9)
    for c0, R, S_, box in ((hc, ti, (0, 180, 78, -78), P[:, 2] > .108), (np.array((0, .004, .0525)), np.eye(3), (0, 180, 90, -90), (P[:, 2] < .112) & (np.abs(P[:, 0]) < .055) & (P[:, 1] > -.056))):
        l = (P - c0) @ R
        az = np.degrees(np.arctan2(l[:, 0], -l[:, 1]))
        rr = np.hypot(l[:, 0], l[:, 1])
        for s0 in S_:
            d = np.abs((az - s0 + 180) % 360 - 180) * np.pi / 180 * rr
            g = smooth(.0016, .0003, d + .0005 * (n.fbm(P, 700, 2) - .5)) * fur * box * (np.abs(np.radians((az - s0 + 180) % 360 - 180)) < 1)
            if s0 == 0 and c0 is hc:
                g = g * smooth(.150, .185, P[:, 2]) + g * smooth(.135, .120, P[:, 2])                      # hidden behind the face appliqué
            T.lay(T.col * .52, g * .85)
            T.h -= 9e-4 * g
    # felt hands, stitched round the edge; faux leather shoes
    fl = n.fbm(P, 1300, 3)
    T.col[felt] = (hexc('#c2b498') * (.86 + .28 * fl)[:, None])[felt]
    T.sm[felt] = .08
    T.h[felt] = (2.4e-4 * fl)[felt]
    T.col[shoe] = (hexc('#3a2a25') * (.8 + .4 * n.fbm(P, 60, 3))[:, None])[shoe]
    T.sm[shoe] = (.42 - .2 * n.fbm(P, 90, 3))[shoe]
    T.h[shoe] = (2.0e-4 * n.fbm(P, 800, 2))[shoe]
    cr = smooth(.10, .02, np.abs(n.fbm(P + 7, 150, 2) - .5)) * shoe
    T.lay(hexc('#6d5a4c'), cr * .35)
    # ribbon
    w = n.fbm(P * (1, 1, 6), 500, 2)
    T.col[rib] = (hexc('#8c4a48') * (.86 + .22 * w)[:, None])[rib]
    T.sm[rib] = .52
    T.h[rib] = (1.2e-4 * w)[rib]
    T.lay(hexc('#b0917a'), rib * smooth(.62, .74, n.fbm(P, 75, 3)) * .35, .3)
    # eyes: barrel, glass, painted aperture
    e = T.part == EYE
    T.h[e] = 0
    for x0 in (-1, 1):
        m = e & (P[:, 0] * x0 > 0)
        co = P[m].mean(0)
        ax = N[m].mean(0)
        ax /= np.linalg.norm(ax)
        d = P[m] - co
        r = np.linalg.norm(d - np.outer(d @ ax, ax), axis=1)
        cc = np.where((r > .0074)[:, None], hexc('#6f6a62') * 1., hexc('#0c0c0f'))
        cc = mix(cc, hexc('#1d2430'), smooth(.0052, .0048, r) * .9)
        cc = mix(cc, hexc('#07070a'), smooth(.0030, .0026, r))
        cc = mix(cc, hexc('#8c867a'), (np.abs(r - .0084) < .00025) * .5)
        T.col[m] = cc
        T.sm[m] = np.where(r > .0074, .5, .93)
        sc = n.fbm(P[m], 1500, 2)
        T.sm[m] -= .12 * smooth(.6, .8, sc)
    th = T.part == THREAD
    T.col[th] = (hexc('#3a251a') * (.8 + .5 * (np.sin((P @ (1, .4, 1)) * 14000) * .5 + .5))[:, None])[th]
    T.sm[th] = .32
    # printed parts

    def text(kind, lines, ink, bg, sizes, x, y, w, h, sm, font='DejaVuSans-Bold.ttf', o=None, a_=.9, flip=1.):
        m = T.part == kind
        d = P[m] - o
        u, v = (d @ x) * flip / w + .5, (d @ y) / h + .5
        t = sample(text_mask(lines, 512, int(512 * h / w), font, .08, sizes=sizes), np.clip(u, 0, 1), np.clip(v, 0, 1)) * (np.abs(u - .5) < .5) * (np.abs(v - .5) < .5)
        c = hexc(bg) * (.92 + .16 * n.fbm(P[m], 900, 2))[:, None]
        T.col[m] = mix(c, hexc(ink), t * a_)
        T.sm[m] = sm
        T.h[m] = 2.5e-4 * t if kind == BADGE else 0
        return m, u, v
    p = pc[BADGE]
    o = p.mean(0)
    m, u, v = text(BADGE, ['PEEKY'], '#4d2322', '#c4b797', [1.], np.array((1, 0, .05)), np.array((0, 0, 1.)), .034, .0135, .15, o=o)
    ed = np.maximum(np.abs(u - .5), np.abs(v - .5) * 1.0)
    fr = smooth(.44, .465, np.maximum(np.abs(u - .5) * 1.0 + .03, np.abs(v - .5)))
    T.col[m] = mix(T.col[m], hexc('#4d2322') * (.8 + .4 * (np.sin(u * 260) * np.sin(v * 100) > 0))[:, None], fr * .9)
    p = pc[LABEL]
    x = np.array((0, 1., 0))
    y = np.array((-1., 0, -.25))
    y /= np.linalg.norm(y)
    text(LABEL, ['ALL NEW MATERIAL', 'POLYESTER FIBER', 'SURFACE WASH', 'MERRYFIELD MALL', '1996'], '#4b4a4a', '#cfc9bc', [.17, .17, .17, .25, .24], -x, -y, .016, .023, .3, o=p[p[:, 0] < -.05].mean(0), a_=.8)
    p = pc[TAG]
    ax, ay = np.array((.35, -.93, .05)), np.array((-.10, .02, -1.))
    ax /= np.linalg.norm(ax)
    ay -= (ay @ ax) * ax
    ay /= np.linalg.norm(ay)
    o = (p.max(0) + p.min(0)) / 2
    sgn = np.where(N[T.part == TAG] @ np.cross(ax, -ay) > 0, 1., -1.)
    text(TAG, ['PEEKY', 'says hello!', '$9.99'], '#5a2a28', '#c9b98f', [.36, .22, .42], ax, -ay, .025, .034, .35, o=o, flip=sgn)
    # handling: grey bloom on what sticks out, dust on top
    T.lay(T.col * (.72, .68, .62), smooth(.50, .75, n.fbm(P + 9, 30, 4)) * .35 * (T.part != EYE))
    T.lay(T.col * .35, np.clip(1 - T.ao, 0, 1) * .85 * (T.part != EYE))
    T.lay(paint.DUST, smooth(.35, 1., N[:, 2]) * (.2 + .6 * n.fbm(P, 120, 3)) * .42, None)
    T.write(base, None, None, size // 2, jpg=True)


if __name__ == '__main__':
    plush(not int(os.environ.get('MQ_NOTEX', '0')))
