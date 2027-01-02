"""Everything on Peeky that is not the hanging suit: shoes, mannequin hands, lenses, teeth, the face inside, ribbon and badge, threads."""
from peeky_rig import *

SHOE_SCALE, TOE_OUT = 1.10, 9.0


def shoe_place(P, side):
    """shoe data (left, metres, sole at 0) -> under his ankle"""
    Q = np.asarray(P, float) - A_(.197, -.012, 0)
    Q = Q * A_(1.06, SHOE_SCALE, 1.08)
    Q = Q @ rot('z', TOE_OUT).astype(float).T + A_(ANK[0], ANK[1], 0)
    return Q * SX(side)


def shoe_raw():
    """left shoe and sock: vertices, faces (n,4), uv per corner, True where a face is sock"""
    P, Fq, U = DATA['shoe_P'].astype(float), DATA['shoe_F'], DATA['shoe_UV']
    fm = P[Fq[:, 0], 0] > 0
    Fq, U = Fq[fm], U[fm]
    ids, inv = np.unique(Fq[Fq >= 0], return_inverse=True)
    G = np.full(Fq.shape, -1)
    G[Fq >= 0] = inv
    Q = P[ids].copy()
    Q[:, 2] -= Q[:, 2].min()
    sock = np.zeros(len(G), bool)
    from scipy.sparse import coo_matrix
    from scipy.sparse.csgraph import connected_components
    e = np.concatenate([G[:, [0, 1]], G[:, [1, 2]]])
    n, l = connected_components(coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), shape=(len(Q),) * 2), directed=False)
    big = np.bincount(l).argmax()
    sock = l[G[:, 0]] != big
    return Q, G, U, sock


def shoe_shell(side):
    P, G, U, sock = shoe_raw()
    Q = shoe_place(P, side)
    return Q, (G if side > 0 else np.where(G[:, ::-1] >= 0, G[:, ::-1], -1))


# ================================================================= threads and seams
import peeky_head as H
from mathutils.bvhtree import BVHTree

rng = np.random.default_rng(1996)
THREADS = dict(brown=0, black=1, red=2, white=3, green=4, lace=5)


def thread(pts, rad, kind, sides=3, sub=2):
    c, r = catmull(np.asarray(pts, float), np.broadcast_to(np.asarray(rad, float), (len(pts),)).copy(), sub)
    p = sweep(c, r, sides, 'thread_' + kind, caps=False)
    p.tag = 'thread'
    return p


class Cloth:
    """the finished suit as a surface: find points by their place in the uncut cloth or in space"""

    def __init__(s, P, Q, rest):
        s.P, s.Q, s.R = np.asarray(P, float), Q, np.asarray(rest, float)
        f = [tuple(int(i) for i in q) for q in Q]
        s.bR = BVHTree.FromPolygons([tuple(p) for p in s.R], f)
        s.bP = BVHTree.FromPolygons([tuple(p) for p in s.P], f)
        n = np.zeros_like(s.P)
        fn = np.cross(s.P[Q[:, 2]] - s.P[Q[:, 0]], s.P[Q[:, 3]] - s.P[Q[:, 1]])
        for k in range(4):
            np.add.at(n, Q[:, k], fn)
        s.N = n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-12)

    def _bary(s, V, i, p):
        q = s.Q[i]
        d = np.linalg.norm(V[q] - np.asarray(p), axis=1)
        w = 1 / (d ** 2 + 1e-7)
        w /= w.sum()
        return q, w

    def of_rest(s, p):
        """point of the cut cloth -> (position, normal, vertices, weights)"""
        loc, n, i, d = s.bR.find_nearest(tuple(p))
        q, w = s._bary(s.R, i, loc)
        return w @ s.P[q], unit(w @ s.N[q]), q, w

    def ray(s, o, d, far=9.0):
        loc, n, i, dist = s.bP.ray_cast(tuple(o), tuple(unit(d)), far)
        if loc is None:
            return None
        q, w = s._bary(s.P, i, loc)
        return np.array(loc), unit(w @ s.N[q]), q, w

    def rest_ray(s, o, d, far=3.0):
        loc, n, i, dist = s.bR.ray_cast(tuple(o), tuple(unit(d)), far)
        if loc is None:
            return None
        q, w = s._bary(s.R, i, loc)
        return w @ s.P[q], unit(w @ s.N[q]), q, w

    def near(s, p):
        loc, n, i, d = s.bP.find_nearest(tuple(p))
        q, w = s._bary(s.P, i, loc)
        return np.array(loc), unit(w @ s.N[q]), q, w


def stitch(a, na, b, nb, kind, rad=.0011, lift=.0035, sink=.004):
    """one hand stitch from a to b over the cloth"""
    a, b = np.asarray(a, float), np.asarray(b, float)
    m = .5 * (a + b)
    nm = unit(na + nb)
    p = [a - na * sink, a + na * lift * .55, m + nm * lift, b + nb * lift * .55, b - nb * sink]
    return thread(p, [rad * .8, rad, rad, rad, rad * .8], kind, sub=1)


# ================================================================= what belongs to the face
def with_keys(p, side=None, anchor=None, bone='head', jaw=None):
    """face parts follow the face shapes; anchor (3,) makes them ride as one rigid piece"""
    for k in H.KEYS:
        if anchor is not None:
            v = H.disp(np.asarray(anchor, float)[None], np.array([0.0]), k)[0]
            p.keys[k] = (p.P + v).astype(F)
        else:
            sd = np.zeros(len(p.P)) if side is None else side
            p.keys[k] = (p.P + H.disp(p.P, sd, k)).astype(F)
    if jaw is None:
        p.rigid(bone)
    else:
        p.W = {'jaw': np.asarray(jaw, F), 'head': 1 - np.asarray(jaw, F)}
    return p


def lens(i):
    """an old camcorder lens in its mount: about 5 cm, black anodised, dull glass. Local frame -y forward, z up"""
    M, t = H.eye_frames()[i]
    b = 'eye_' + 'LR'[i]
    S = 30
    out = []
    bar = lathe([(.0262, -.034), (.0262, .000), (.0266, .0012), (.0274, .0018), (.0274, .0052), (.0268, .0062), (.0252, .0066), (.0236, .0060), (.0232, .0046), (.0222, .0040), (.0218, .0022), (.0206, .0016),
                 (.0202, -.0006), (.0188, -.0016), (.0182, -.0040), (.0166, -.0052), (.0160, -.0085)], S, 'barrel')
    out.append(bar)
    out.append(lathe([(.0170, -.0072), (.0150, -.0120), (.0120, -.0150), (.0080, -.0160), (.0040, -.0150), (.0003, -.0146)], 22, 'lens_inner'))
    nb = 7
    for k in range(nb):
        def blade(R, k=k):
            a0 = 2 * np.pi * k / nb
            P = np.zeros((5, 3, 3))
            for a, u in enumerate(np.linspace(-.60, .80, 5)):
                e = np.array([math.cos(a0), math.sin(a0)]) * R + np.array([-math.sin(a0), math.cos(a0)]) * u * (.0215 - .25 * R) + np.array([math.cos(a0), math.sin(a0)]) * (u * u) * .003
                an = math.atan2(e[1], e[0])
                o = np.array([math.cos(an), math.sin(an)]) * .0172
                for c, w in enumerate((0, .45, 1)):
                    q = e * (1 - w) + o * w
                    n = np.linalg.norm(q)
                    if n > .0172:
                        q = q / n * .0172
                    P[a, c] = (q[0], .0078 + .0005 * (u + .2) + .0007 * w, q[1])
            return P
        g = grid(blade(.0100), 'blade')
        g.keys['lens_iris'] = grid(blade(.0032), 'blade').P
        g.U[:, 2] = k
        out.append(g)
    R0, sag = .0224, .0050
    out.append(lathe([(max(R0 * np.sin(a) / np.sin(1.0), .0003), .0040 + sag * (np.cos(a) - np.cos(1.0)) / (1 - np.cos(1.0))) for a in np.linspace(1.0, 0.0, 6)], S, 'glass'))
    if i == 0:      # one small tally light in the rim, his left eye only
        led = lathe([(.0021, -.001), (.0021, .0006), (.0015, .0015), (.0002, .0018)], 10, 'emi_rec')
        out.append(led.xf(np.eye(3), (.0252 * math.cos(.95), -.0058, .0252 * math.sin(.95))))
    for p in out:
        p.L = p.P.copy()
        p.L[:, 1] += 3 * i
        kk = dict(p.keys)
        p.keys = {}
        p.xf(M, t)
        c = H.eye_center(i)
        with_keys(p, anchor=c, bone=b)
        for k, v in kk.items():
            p.keys[k] = (v @ M.T.astype(F) + t.astype(F)).astype(F)
        p.tag = 'eye'
    return out


def scratches(i):
    """what thirty years of sleeves and floors have done to the glass: dull hairs all over it, and in his right eye a crack from rim to rim.
    Real hairs of geometry on the dome, because the shader of the lens takes no picture"""
    M, t = H.eye_frames()[i]
    g = np.random.default_rng(77 + i)
    R0, sag = .0224, .0050

    def dome(q):
        q = np.asarray(q, float)
        a = np.arcsin(np.clip(np.hypot(q[:, 0], q[:, 1]) / R0 * np.sin(1.0), 0, 1))
        return np.stack([q[:, 0], -(.0040 + sag * (np.cos(a) - np.cos(1.0)) / (1 - np.cos(1.0)) + .00005), q[:, 1]], 1)
    L = []
    if i == 1:
        for pts, r in ((((-.0205, .0060), (-.0120, .0052), (-.0060, .0016), (.0010, .0012), (.0075, -.0045), (.0125, -.0058), (.0180, -.0112)), .00021),
                       (((-.0060, .0016), (-.0048, -.0050), (-.0070, -.0110), (-.0058, -.0200)), .00016), (((.0075, -.0045), (.0098, .0030), (.0150, .0075)), .00013)):
            p = np.array(pts)
            s = np.linspace(0, len(p) - 1, 5 * (len(p) - 1) + 1)
            q = np.stack([np.interp(s, np.arange(len(p)), p[:, k]) for k in (0, 1)], 1)
            q[1:-1] += g.normal(0, .00022, (len(q) - 2, 2))
            L.append((q, r))
    for _ in range(9):
        c, a, l, b = g.uniform(-.013, .013, 2), g.normal(.5 if i else 2.4, .45), g.uniform(.004, .011), g.uniform(-25, 25)
        s = np.linspace(-.5, .5, 6) * l
        q = c + np.stack([s * np.cos(a) - b * s * s * np.sin(a), s * np.sin(a) + b * s * s * np.cos(a)], 1)
        if np.hypot(*q.T).max() < .0208:
            L.append((q, g.uniform(.00007, .00011)))
    out = []
    for q, r in L:
        p = sweep(dome(q), np.full(len(q), r), 3, 'thread_white', caps=False)
        p.xf(M, t)
        with_keys(p, anchor=H.eye_center(i), bone='eye_' + 'LR'[i])
        p.tag = 'eye'
        out.append(p)
    return out


def head_threads(clean=False):
    """the smile, thread by thread. The middle is the original embroidery; the rest was added over the years with whatever there was."""
    out = []
    ends = []
    # original: small, even, dark brown satin stitches along the seam
    def cross(ph, wu, wl, kind, rad, slant=0.0, lift=.0032, loose=False):
        for part in (0, 1):           # each thread is two halves that part when the seam rips
            pass
        s0 = float(H.smile_theta(ph))
        A = H.surf(ph + slant, s0 + wu, 0.0)
        B = H.surf(ph - slant, s0 - wl, 0.0)
        na, nb = H.dirs(ph + slant, s0 + wu), H.dirs(ph - slant, s0 - wl)
        up = H.surf(ph, s0 + .4, .0035 + lift * .4)
        lo = H.surf(ph, s0 - .4, .0035 + lift * .4)
        m = .5 * (up + lo) + H.dirs(ph, s0) * lift * .3
        tu = thread([A - na * .004, A + na * lift * .6, up, m], rad, kind, sub=1)
        tl = thread([m, lo, B + nb * lift * .6, B - nb * .004], rad, kind, sub=1)
        q = rng.uniform(.7, 1.3)
        for p, sd, anc in ((tu, 1, A), (tl, -1, B)):
            L = np.clip((p.P - anc) @ unit(m - anc) / max(np.linalg.norm(m - anc), 1e-6), 0, 1)
            with_keys(p, anchor=anc, jaw=np.full(len(p.P), float(H.jaw_weight(anc[None], np.array([sd]))[0])))
            for k in ('jaw_open',):
                v = H.disp(anc[None], np.array([float(sd)]), k)[0]
                op = np.linalg.norm(v)
                Q = p.P + v
                w = smooth(.012, .05, op)              # snapped: the end hangs down and shrinks back
                Q = Q + w * L[:, None] ** 1.5 * (A_(0, 0, -.016 * q) + unit(H.dirs(ph, s0)) * .006 - (m - anc) * .4)
                p.keys[k] = Q.astype(F)
            v = H.disp(anc[None], np.array([float(sd)]), 'smile_wide')[0]
            o = H.disp(m[None], np.array([-float(sd)]), 'smile_wide')[0]
            p.keys['smile_wide'] = (p.P + v * (1 - L[:, None]) + .5 * (v + o) * L[:, None]).astype(F)
            out.append(p)
    a = 21.0
    for ph in np.arange(-a + 1.2, a, 2.45):
        cross(ph + rng.uniform(-.15, .15), 1.25 + rng.uniform(-.1, .1), 1.25, 'brown', .00100, 0, .0018)
    if clean:
        return out
    # his left: black button thread, then a stretch of white string pulled too tight
    ph = a + 1.5
    while ph < H.ENDL:
        k = 'black' if ph < 34 else 'white' if ph < 42 else 'green'
        cross(ph, rng.uniform(1.4, 3.1), rng.uniform(1.3, 3.0), k, {'black': .0008, 'white': .0011, 'green': .0013}[k] * rng.uniform(.85, 1.15), rng.uniform(-1.5, 1.7), rng.uniform(.0025, .0045))
        ph += rng.uniform(2.3, 4.6)
    ph = -a - 1.3
    while ph > H.ENDR:
        k = 'red' if ph > -36 else 'black' if ph > -46 else 'white'
        cross(ph, rng.uniform(1.4, 3.3), rng.uniform(1.4, 3.0), k, {'red': .0013, 'black': .0008, 'white': .0010}[k] * rng.uniform(.85, 1.15), rng.uniform(-1.8, 1.4), rng.uniform(.0025, .0050))
        ph -= rng.uniform(2.2, 4.4)
    # ends nobody cut
    for ph, k, ln, kr in ((H.ENDL + 1.0, 'green', .055, .4), (H.ENDR - 1, 'white', .070, .3), (-35.5, 'red', .034, .5)):
        s0 = float(H.smile_theta(ph))
        A = H.surf(ph, s0 - 1.0, 0)
        n = H.dirs(ph, s0)
        t = A_(math.cos(ph * H.D2), math.sin(ph * H.D2), 0)
        pts = [A - n * .003, A + n * .004]
        for u in np.linspace(.2, 1, 5):
            pts.append(A + n * (.005 + .006 * math.sin(u * 3)) + t * kr * ln * .35 * math.sin(u * 2.4) + A_(0, 0, -ln * u))
        p = thread(pts, .0011 if k in ('red', 'green') else .0009, k, sub=1)
        with_keys(p, anchor=A, jaw=np.full(len(p.P), float(H.jaw_weight(A[None], np.array([-1]))[0])))
        out.append(p)
    # the panel seam on his left front: it has been opened before
    th = 74.0
    while th > -9:
        w = rng.uniform(1.4, 2.6) / max(math.cos(th * H.D2), .35)
        q = rng.uniform(-1.2, 1.2)
        A, B = H.surf(H.SEAM_T - w, th + q, 0), H.surf(H.SEAM_T + w, th - q, 0)
        na, nb = H.dirs(H.SEAM_T - w, th + q), H.dirs(H.SEAM_T + w, th - q)
        m = H.surf(H.SEAM_T, th, .0062)
        k = 'white' if 18 < th < 52 else 'black'
        for pts, anc in (([A - na * .004, A + na * .0022, m], A), ([m, B + nb * .0022, B - nb * .004], B)):
            p = thread(pts, .0009 * rng.uniform(.85, 1.2), k, sub=1)
            with_keys(p, anchor=anc)
            L = np.clip((p.P - anc) @ unit(m - anc) / max(np.linalg.norm(m - anc), 1e-6), 0, 1)
            p.keys['head_tear'] = (p.keys['head_tear'] + smooth(.01, .04, np.linalg.norm(H.disp(anc[None], np.zeros(1), 'head_tear'))) * L[:, None] * A_(0, 0, -.012)).astype(F)
            out.append(p)
        th -= rng.uniform(3.2, 6.0)
    return out


def repairs(cloth, clean=False):
    """thick thread on the patches and the rip: each stitch is a small length of geometry"""
    import peeky_tex as T
    out = []
    for i, kind in ((0, 'green'), (2, 'white')):
        c, w, h, rotd, sgn, _ = T.PATCHES[i]
        a = rotd * H.D2
        rim = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2), (-w / 2, -h / 2)]
        ln = np.concatenate([[0], np.cumsum([math.dist(p, q) for p, q in zip(rim, rim[1:])])])
        s = .006
        while s < ln[-1] - .004:
            k = min(int(np.searchsorted(ln, s, 'right')) - 1, 3)
            p, q = A_(*rim[k]), A_(*rim[k + 1])
            d = unit(q - p)
            e = p + d * (s - ln[k])
            o = A_(d[1], -d[0])
            sl = rng.uniform(-.006, .006)
            pts = []
            for m, r in ((-1, rng.uniform(.004, .009)), (1, rng.uniform(.004, .010))):
                u, v = e + o * m * r + d * sl * m
                x, z = c[0] + u * math.cos(a) - v * math.sin(a), c[1] + u * math.sin(a) + v * math.cos(a)
                pts.append(cloth.rest_ray((x, .8 * sgn, z), (0, -sgn, 0)))
            if None not in pts:
                g = stitch(pts[0][0], pts[0][1], pts[1][0], pts[1][1], kind, .00135 if kind == 'green' else .0011, .0052, .003)
                g.copyw = cloth
                out.append(g)
            s += rng.uniform(.012, .024)
    R = np.array(T.RIP)
    for i, u in enumerate(np.linspace(0, 1, 15)):
        x, z = [np.interp(u, np.linspace(0, 1, len(R)), R[:, k]) for k in (0, 1)]
        q = [cloth.rest_ray((x + s * rng.uniform(.008, .015), -.8, z + s * rng.uniform(-.005, .008)), (0, 1, 0)) for s in (-1, 1)]
        if None in q:
            continue
        g = stitch(q[0][0], q[0][1], q[1][0], q[1][1], 'black', .0012, .0056, .003)
        g.copyw = cloth
        out.append(g)
    return out


def tooth(w, h, d, kind):
    """a plain human crown: flat front, rounded corners, biting edge down. x width, y depth (front -), z up, origin at the gum"""
    b = boxsphere(3, 'tooth')
    n = b.P / np.linalg.norm(b.P, axis=1, keepdims=True)
    p = np.sign(n) * np.abs(n) ** np.array([.62, .75, .70])
    p = p / np.maximum(np.abs(p).max(1, keepdims=True), 1e-6) * (.55 + .45 * np.linalg.norm(n, ord=4, axis=1, keepdims=True))
    z = p[:, 2]
    tz = (z + 1) / 2                                   # 0 edge, 1 gum
    wx = {'i': 1 - .16 * tz ** 1.5, 'c': 1 - .12 * tz - .42 * np.clip(.35 - tz, 0, 1), 'm': 1 - .06 * tz}[kind]
    dy = {'i': .32 + .68 * tz, 'c': .45 + .55 * tz, 'm': .92 + .08 * tz}[kind]
    b.P = np.stack([p[:, 0] * w / 2 * wx, p[:, 1] * d / 2 * dy, (z - 1) * h / 2], 1).astype(F)
    b.L = b.P.copy()
    b.L[:, 2] = tz
    return b


def teeth():
    """ordinary teeth of an ordinary mouth, about six centimetres behind the cloth. When the suit tears they hardly move."""
    out = []
    C = H.FC + A_(.004, -.098, -.104)                    # middle of the dental arch, a little off centre
    S = [('i', .0086, .0100, .0068), ('i', .0067, .0088, .0060), ('c', .0076, .0102, .0078), ('m', .0070, .0082, .0088), ('m', .0068, .0078, .0090), ('m', .0100, .0072, .0104)]
    S2 = [('i', .0054, .0086, .0060), ('i', .0060, .0088, .0060), ('c', .0068, .0100, .0076), ('m', .0070, .0082, .0082), ('m', .0072, .0078, .0088), ('m', .0106, .0070, .0102)]
    drop = A_(0, .004, -.0215)

    def arch(s):                                        # arc length -> position, heading; parabola 52 mm wide, 42 mm deep
        t = np.linspace(0, .036, 400)
        x, y = t * .80, 28.0 * t * t * 1.05
        l = np.concatenate([[0], np.cumsum(np.hypot(np.diff(x), np.diff(y)))])
        i = np.interp(s, l, np.arange(400))
        xx, yy = np.interp(i, np.arange(400), x), np.interp(i, np.arange(400), y)
        g = math.atan2(np.interp(i, np.arange(400), np.gradient(y)), np.interp(i, np.arange(400), np.gradient(x)))
        return xx, yy, g
    for up in (1, 0):
        row = S if up else S2
        for q in (1, -1):
            s = .0003
            for k, (kind, w, h, d) in enumerate(row):
                s += w / 2
                x, y, g = arch(s)
                s += w / 2 + .0002
                t = tooth(w, h * (1 + rng.uniform(-.05, .05)), d, kind)
                R = rot('z', math.degrees(g) * q + rng.uniform(-3, 3)) @ rot('y', rng.uniform(-2.5, 2.5)) @ rot('x', -5 + rng.uniform(-3, 3))
                if not up:
                    R = R @ rot('y', 180)
                pos = C + A_(x * q, y + (0 if up else .0022), .0062 if up else -.0128)
                t.xf(R, pos)
                t.tag = f't{up}{q}{k}'
                t.U[:] = (hash((up, q, k)) % 97) / 97
                t.keys = {k_: t.P.copy() for k_ in ()}
                if not up:
                    t.keys['jaw_open'] = (t.P + drop).astype(F)
                t.rigid('head')
                out.append(t)
        # gum: a low ridge the teeth stand in
        u = np.linspace(-.0445, .0445, 25)
        c = []
        for a in u:
            x, y, g = arch(abs(a))
            c.append(C + A_(x * np.sign(a), y + .001, .0098 if up else -.0165))
        g = sweep(np.array(c), .0062, 8, 'gum', up=(0, 0, 1))
        if not up:
            g.keys['jaw_open'] = (g.P + drop).astype(F)
        g.rigid('head')
        out.append(g)
    return out


def mouth_bag(cv):
    """black lining between the two lips; when the seam tears there is only this and the dark"""
    ii = cv['inn']
    U, L = cv['P'][cv['lip_u']], cv['P'][cv['lip_l']]
    ph = cv['cols'][ii]
    n = len(ii)
    rows, js = [], []
    c = H.FC + A_(0, -.010, -.080)
    prof = [(0, 0, 0), (.24, .012, .04), (.56, .030, .14), (.88, .028, .32), (.97, 0, .5), (.88, -.028, .68), (.56, -.030, .86), (.24, -.012, .96), (1.0, 0, 1)]
    for k, (s, dz, j) in enumerate(prof):
        a = U if j < .5 else L if j > .5 else .5 * (U + L)
        if k == len(prof) - 1:
            q = L.copy()
        else:
            q = a * (1 - s) + (c + (a - c) * A_(.62, .24, .25)) * s
            q[:, 2] += dz * np.cos(np.clip(ph / 98, -1, 1) * np.pi / 2) ** .5
        rows.append(q)
        js.append(np.full(n, j))
    P = np.array(rows)
    g = grid(P, 'throat')
    J = np.array(js).reshape(-1)
    sd = np.where(J < .5, 1.0, -1.0)
    sl = np.tile(np.arange(n), len(prof))
    for k in H.KEYS:
        du = H.disp(U, np.ones(n), k)[sl]
        dl = H.disp(L, -np.ones(n), k)[sl]
        g.keys[k] = (g.P + du * (1 - J)[:, None] + dl * J[:, None]).astype(F)
    jw = H.jaw_weight(L, -np.ones(n))[sl] * J
    g.W = {'jaw': jw.astype(F), 'head': (1 - jw).astype(F)}
    return g


def foam_shell(cv):
    """the raw inside of the foam head, seen only when the seam opens: old yellow foam, glue, black cloth behind the lenses"""
    e = [H.eye_dir(i) for i in (0, 1)]                 # a square hole for each lens mount: grid lines at its four sides
    w = 11.0

    def lines(a, k):
        k = np.array(k)
        return np.sort(np.concatenate([[q for q in a if q in (a[0], a[-1]) or np.abs(k - q).min() > 4.5], k]))
    e0 = [((q[0] - H.SEAM_T) % 360 + H.SEAM_T, q[1]) for q in e]
    ph = lines(np.linspace(H.SEAM_T, H.SEAM_T + 360, 37), [q[0] + s * w for q in e0 for s in (-1, 1)])
    tl = [q[1] + s * w for q in e0 for s in (-1, 1)]
    th = lines(np.linspace(-14, 89.9, 15), [tl[0], tl[1]] if abs(tl[0] - tl[2]) < 3.5 else tl)
    PH, TH = np.meshgrid(ph, th, indexing='ij')
    PH = (PH + 180) % 360 - 180
    PH[0], PH[-1] = H.SEAM_T + .05, H.SEAM_T - .05
    r0 = H.radius(PH, TH, eyes=False, detail=False)
    k = np.abs((PH - H.SEAM_T + 180) % 360 - 180)
    r = r0 - .028 + .021 * np.maximum(np.where(k < 1, 1, 0), smooth(66, 84, TH) * smooth(110, 60, k))        # the shell meets the torn edge, so that nothing shows through
    P = H.FC + H.dirs(PH, TH) * r[..., None]
    g = grid(P, 'foam', flip=True)
    cp, ct = PH.ravel(), TH.ravel()
    keep = []
    for f in g.F:
        f = list(f)
        x, y = cp[f], ct[f]
        keep.append(not any(np.abs((x - q[0] + 180) % 360 - 180).max() < w + 1.5 and np.abs(y - q[1]).max() < w + 4.5 for q in e))
    g.F = [f for f, k in zip(g.F, keep) if k]
    if getattr(g, 'M', None) is not None and len(g.M) == len(keep):
        g.M = [m for m, k in zip(g.M, keep) if k]
    log_hole = len(keep) - len(g.F)
    assert log_hole >= 2, log_hole
    X = H.FC + H.dirs(PH, TH) * r0[..., None]
    with_keys(g)
    for k in H.KEYS:
        g.keys[k] = (g.P + H.disp(X.reshape(-1, 3), np.zeros(len(g.P)), k)).astype(F)
    g.U[:, 0] = PH.ravel()
    g.U[:, 1] = TH.ravel()
    return g


def inner_face(target=4400):
    """the shop mannequin inside: a painted young man, eyes lowered. Its own mesh, Peeky_Inner."""
    import peeky_tex as T
    P, Fq = DATA['head_P'].astype(float), DATA['head_F']
    nose = P[np.argmin(P[:, 1])]
    c = A_(0, .5 * (P[:, 1].min() + P[:, 1].max()), nose[2] + .02)
    keep = P[:, 2] > .672                                 # the neck ends where the black tube starts
    f = Fq[keep[np.where(Fq < 0, Fq[:, :1], Fq)].all(1)]
    ids, inv = np.unique(f[f >= 0], return_inverse=True)
    g = np.full(f.shape, -1)
    g[f >= 0] = inv
    me = bpy.data.meshes.new('tmp')
    me.from_pydata((P[ids] - c).tolist(), [], [tuple(int(i) for i in q if i >= 0) for q in g])
    ob = bpy.data.objects.new('tmp', me)
    bpy.context.scene.collection.objects.link(ob)
    n = sum(len(q.vertices) - 2 for q in me.polygons)
    m = ob.modifiers.new('d', 'DECIMATE')
    m.ratio = min(1, target / n)
    e = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh()
    L = np.array([v.co for v in e.vertices])
    F_ = [tuple(q.vertices) for q in e.polygons]
    nr = np.array([v.normal for v in e.vertices])
    bpy.data.objects.remove(ob)
    bpy.context.view_layer.update()
    M, t = INNER
    hm = T.hair_mask(L.astype(F))
    # cast hair: combed back from a side parting, half a centimetre proud of the skull
    x, y, z = L.T
    comb = np.sin(x * 210 + z * 60 + y * 90)
    H_ = L + nr * (hm * (.0062 + .0022 * comb + .010 * np.exp(-((z - .098) / .03) ** 2 - ((y + .055) / .04) ** 2)))[:, None]
    out = [Part(H_ @ M.T + t, F_, 'inner', L=L)]
    E, Ef = DATA['eye_P'].astype(float), DATA['eye_F']
    b = Part((E - c) @ M.T + t, [tuple(int(i) for i in q if i >= 0) for q in Ef], 'inner_eye', L=E - c)
    rel = E - np.where(E[:, :1] > 0, DATA['eye_L'].astype(float), DATA['eye_R'].astype(float))
    b.U[:, 0] = np.sign(E[:, 0])
    b.U[:, 1:] = rel[:, [0, 2]]
    out.append(b)
    for p in out:
        p.rigid('head')
        p.tag = 'inner'
    return out


INNER = (rot('x', 15).astype(float), H.FC + A_(.006, -.010, .012))


def neck_tube(cloth):
    """black stretch cloth from the collar up into the head: what you see in the gap under the chin"""
    n, m = 26, 7
    P = np.zeros((m, n, 3))
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    A, B = NECK + A_(0, -.012, -.035), HEAD + A_(0, -.050, .075)
    ax = unit(B - A)
    x = A_(1, 0, 0)
    y = np.cross(ax, x)
    for i, t in enumerate(np.linspace(0, 1, m)):
        c = A + (B - A) * t
        r = np.interp(t, [0, .25, .6, 1], [.100, .074, .072, .098])
        w = 1 + .05 * np.sin(5 * a + 3 * t) + .035 * np.sin(9 * a - 5 * t)
        P[i] = c + np.outer(np.cos(a) * r * w, x) + np.outer(np.sin(a) * r * w * .95, y)
    idx = np.arange(m * n).reshape(m, n)
    Fq = [(idx[i, j], idx[i, (j + 1) % n], idx[i + 1, (j + 1) % n], idx[i + 1, j]) for i in range(m - 1) for j in range(n)]
    p = Part(P.reshape(-1, 3), Fq, 'jersey', U=np.stack([np.tile(a, m), np.repeat(np.linspace(0, 1, m), n), 0 * np.tile(a, m)], 1))
    t = np.repeat(np.linspace(0, 1, m), n)
    p.W = {'chest': np.clip(1 - t * 2.2, 0, 1).astype(F), 'head': np.clip(t * 2.2 - 1.2, 0, 1).astype(F)}
    p.W['neck'] = 1 - p.W['chest'] - p.W['head']
    return p


# ================================================================= hands
def hand(side, clean=False):
    """a display hand, life size, with the forearm it was cast with. Wrist seam, hairlines at the knuckles."""
    M, w, s = hand_map()
    R, t = hand_frame(1)
    P, Fq, W = DATA['hand_P'].astype(float), DATA['hand_F'], DATA['hand_W']
    L = (P - w) @ M * s
    L = L * A_(1, .97, .94)
    names = list(DATA['hand_bones'])
    # the forearm turns into the line of the last arm segment
    e = (DATA['hand_elbow'].astype(float) - w) @ M * s
    tgt = R.T @ unit(ELB2 - WRI)
    ax = np.cross(unit(e), tgt)
    an = math.degrees(math.atan2(np.linalg.norm(ax), unit(e) @ tgt))
    B = np.array(mathutils.Matrix.Rotation(math.radians(an), 3, mathutils.Vector(unit(ax))))
    k = smooth(.012, -.05, L[:, 0])[:, None]
    Q = L * (1 - k) + (L @ B.T) * k
    slim = 1 - .10 * smooth(-.02, -.12, L[:, 0])
    # the break between hand and arm: a 2 mm step
    st = smooth(-.0195, -.0215, L[:, 0]) * .0013
    c = Q.copy()
    c[:, 1:] = 0
    rr = Q - c
    axis = unit(tgt)
    base = np.outer(np.clip(Q @ axis, 0, None), axis)
    rad = np.where(L[:, :1] < -.01, Q - base, 0)
    Q = Q - rad * (1 - slim)[:, None] - rad / (np.linalg.norm(rad, axis=1, keepdims=True) + 1e-9) * st[:, None]
    if side > 0 and not clean:                          # his left ring finger lost its tip on some corner
        J = (DATA['hand_J'][3].astype(float) - w) @ M * s
        d = unit(J[3] - J[2])
        o = J[2] + (J[3] - J[2]) * .74
        wr = W[:, names.index('ring_3')] > .4
        h = (Q - o) @ unit(d + A_(0, .35, .30))
        cut = wr & (h > 0)
        Q[cut] -= np.outer(h[cut] * (.92 + .1 * np.sin(60 * h[cut])), d)
    if clean:                                            # 1996: a cotton glove over a warm hand
        n = _vn(Q, Fq)
        Q = Q + n * .0022 * smooth(-.05, -.03, L[:, 0])[:, None]
    P2 = Q @ R.T + t
    f = [tuple(int(i) for i in q if i >= 0) for q in Fq]
    if side < 0:
        P2 = P2 * A_(-1, 1, 1)
        f = [q[::-1] for q in f]
    p = Part(P2, f, 'porcelain', L=L + A_(0, 0, 0))
    S = 'L' if side > 0 else 'R'
    p.W = {(f'arm_3_{S}' if b == 'fore' else f'hand_{S}' if b == 'hand' else f'{b}_{S}'): W[:, j].astype(F) for j, b in enumerate(names)}
    fr = smooth(-.010, -.030, L[:, 0])
    a3 = p.W[f'arm_3_{S}']
    # the wrist is a joint between two hard pieces, not skin
    hw = p.W[f'hand_{S}']
    tot = a3 + hw
    p.W[f'arm_3_{S}'] = np.where(tot > .5, tot * (L[:, 0] < -.0205), a3).astype(F)
    p.W[f'hand_{S}'] = np.where(tot > .5, tot * (L[:, 0] >= -.0205), hw).astype(F)
    seg = np.argmax(W, 1)
    p.U[:, 0] = seg
    p.U[:, 1] = side
    p.tag = 'hand' + S
    return p


def _vn(P, Fq):
    n = np.zeros_like(P)
    q = np.where(Fq < 0, Fq[:, 2:3], Fq)
    fn = np.cross(P[q[:, 2]] - P[q[:, 0]], P[q[:, 3]] - P[q[:, 1]])
    for k in range(4):
        np.add.at(n, q[:, k], fn)
    return n / (np.linalg.norm(n, axis=1, keepdims=True) + 1e-12)


# ================================================================= shoes, ribbon, badge
def shoe(side):
    P, G, U, sock = shoe_raw()
    S = 'L' if side > 0 else 'R'
    out = []
    for sk, mat in ((False, 'leather'), (True, 'sock')):
        f = G[sock == sk]
        uv = U[sock == sk]
        ids, inv = np.unique(f[f >= 0], return_inverse=True)
        g = np.full(f.shape, -1)
        g[f >= 0] = inv
        Q = P[ids].copy()
        if not sk:                                       # worn: the toes curl up, the backs are trodden down
            Q[:, 2] += .010 * smooth(-.13, -.22, Q[:, 1]) ** 2
            Q[:, 2] -= .008 * smooth(.02, .05, Q[:, 1]) * smooth(.06, .10, Q[:, 2])
            Q[:, 2] += .0025 * np.sin(Q[:, 1] * 260) * np.exp(-((Q[:, 1] + .135) / .025) ** 2) * smooth(.03, .06, Q[:, 2])
        W3 = shoe_place(Q, side)
        faces = [tuple(int(i) for i in q if i >= 0) for q in g]
        cuv = [[tuple(uv[k][j]) for j in range(4) if g[k][j] >= 0] for k in range(len(g))]
        if side < 0:
            faces = [q[::-1] for q in faces]
            cuv = [q[::-1] for q in cuv]
        p = Part(W3, faces, mat, L=Q)
        p.uv = cuv
        ty = smooth(-.120, -.185, Q[:, 1])
        if sk:
            z = Q[:, 2]
            k = smooth(.10, .17, z)
            p.W = {f'foot_{S}': (1 - k).astype(F), f'leg_2_{S}': k.astype(F)}
        else:
            p.W = {f'toe_{S}': ty.astype(F), f'foot_{S}': (1 - ty).astype(F)}
        p.U[:, 0] = side
        p.tag = mat + S
        out.append(p)
    return out


def ribbon(cloth, clean=False):
    """stained satin ribbon tied once under the collar, the ends hanging. Not a bow tie."""
    out = []
    n = 44
    C = NECK + A_(0, -.022, .004)
    ax = unit(HEAD - NECK + A_(0, 0, .16))
    x = A_(1, 0, 0)
    y = np.cross(ax, x)
    if y[1] > 0:
        y = -y                                          # y points forward
    rows = np.zeros((n + 1, 3, 3))
    a = np.linspace(0, 2 * np.pi, n + 1)
    for i, an in enumerate(a):
        d = x * math.sin(an) + y * math.cos(an)
        for j, h in enumerate((-.017, 0, .017)):
            o = C + ax * (h - .012 * math.cos(an) + .004 * math.sin(3 * an))
            r = cloth.ray(o, d, .4)
            q = r[0] if r is not None else o + d * .118
            rows[i, j] = q + d * (.0045 + (.002 if j == 1 else 0))
    rr = np.linalg.norm(rows - C, axis=2)
    for _ in range(3):
        rr[1:-1] = .25 * rr[:-2] + .5 * rr[1:-1] + .25 * rr[2:]
    for i, an in enumerate(a):
        for j in range(3):
            v = rows[i, j] - C
            rows[i, j] = C + v / np.linalg.norm(v) * max(rr[i, j], np.linalg.norm(v))
    g = grid(rows, 'satin', thick=0)
    g.U[:, 0] = np.repeat(a / (2 * np.pi) * .75, 3)
    g.tag = 'band'
    out.append(g)
    K = rows[0].mean(0)
    fw = unit(rows[0, 1] - C)
    # the knot
    k = boxsphere(4, 'satin')
    nn = k.P / np.linalg.norm(k.P, axis=1, keepdims=True)
    k.P = (nn * A_(.021, .012, .019) * (1 + .10 * np.sin(nn[:, :1] * 7 + nn[:, 2:] * 5))).astype(F)
    k.U = np.stack([nn[:, 0] * .05 + .85, nn[:, 2] * .5 + .5, nn[:, 1]], 1).astype(F)
    k.tag = 'knot'
    out.append(k.xf(np.eye(3), K + fw * .008 + A_(0, 0, -.004)))
    # two tails lying on the chest
    for q, ln, w, sw in ((1, .235, .034, .040), (-1, .175, .034, -.030)):
        m = 15
        T = np.zeros((m, 4, 3))
        for i, u in enumerate(np.linspace(0, 1, m)):
            cx = K[0] + q * .010 + sw * u + .012 * q * math.sin(u * 4.2)
            cz = K[2] - .012 - ln * u
            tw = .5 * math.sin(u * 3.0 + q) * u
            for j, v in enumerate((-.5, -.17, .17, .5)):
                px = cx + v * w * math.cos(tw) * (.55 + .45 * min(1, u * 5))
                o = A_(px, -.60, cz + v * w * .25 * q * u)
                r = cloth.ray(o, (0, 1, 0), 1.0)
                yy = r[0][1] if r is not None and r[0][1] < K[1] + .16 else K[1] + .03
                T[i, j] = (px, yy, o[2])
        # cloth bridges the hollows: smooth the depth, keep it outside
        d = T[..., 1].copy()
        for _ in range(4):
            d2 = d.copy()
            d2[1:-1] = .25 * d[:-2] + .5 * d[1:-1] + .25 * d[2:]
            d = np.minimum(d2, T[..., 1])
        T[..., 1] = d - .0055 - .0035 * np.sin(np.linspace(0, 1, m) * 9 + q)[:, None] * np.linspace(0, 1, m)[:, None]
        T[0, :, 1] = K[1] - .006
        g = grid(T, 'satin', flip=q < 0)
        g.U[:, 0] = np.repeat(np.linspace(0, ln / .5, m), 4) + (.1 if q > 0 else .5)
        g.tag = 'tail' + ('L' if q > 0 else 'R')
        out.append(g)
    for p in out:
        if p.tag.startswith('tail'):
            u = np.repeat(np.linspace(0, 1, 15), 4)
            p.W = {'bow': (.85 * smooth(0, .35, u)).astype(F), 'chest': (1 - .85 * smooth(0, .35, u)).astype(F)}
        elif p.tag == 'knot':
            p.W = {'chest': np.full(len(p.P), .8, F), 'neck': np.full(len(p.P), .2, F)}
        else:
            p.W = {'chest': np.full(len(p.P), .72, F), 'neck': np.full(len(p.P), .28, F)}
    return out


def badge(cloth, clean=False):
    """stitched staff badge on his left breast"""
    cx, cz, w, h = .098, 1.640, .104, .058
    a, b = 9, 5
    P = np.zeros((a, b, 3))
    W = []
    tl = -4 * H.D2
    for i, u in enumerate(np.linspace(-.5, .5, a)):
        for j, v in enumerate(np.linspace(-.5, .5, b)):
            x = cx + (u * w * math.cos(tl) - v * h * math.sin(tl))
            z = cz + (u * w * math.sin(tl) + v * h * math.cos(tl))
            r = cloth.ray((x, -.7, z), (0, 1, 0), 1.2)
            P[i, j] = r[0] if r is not None else (x, -.2, z)
            W.append((r[2], r[3]) if r is not None else None)
    d = P[..., 1]
    for _ in range(3):                                   # stiffer than the fur under it
        e = d.copy()
        e[1:-1] = .25 * d[:-2] + .5 * d[1:-1] + .25 * d[2:]
        e[:, 1:-1] = .25 * e[:, :-2] + .5 * e[:, 1:-1] + .25 * e[:, 2:]
        d = np.minimum(e, d + .004)
    P[..., 1] = d - .0105
    n = np.tile(A_(0, -1, 0), (a, b, 1))
    g = grid(P, 'badge', thick=.004, normal=n)
    g.tag = 'badge'
    g.copyw = cloth
    edge = []
    if True:                                             # whip stitches round the edge, two missing
        rim = [(i, 0) for i in range(a)] + [(a - 1, j) for j in range(1, b)] + [(i, b - 1) for i in range(a - 2, -1, -1)] + [(0, j) for j in range(b - 2, 0, -1)]
        rim = np.array([P[i, j] for i, j in rim])
        ln = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(np.concatenate([rim, rim[:1]]), axis=0), axis=1))])
        c = rim.mean(0)
        for s in np.arange(0, ln[-1] - .006, .0125):
            if not clean and (.10 < s < .13):
                continue
            q = np.array([np.interp(s, ln, np.append(rim[:, k], rim[0, k])) for k in range(3)])
            o = unit((q - c) * A_(1, 0, 1))
            A, B = q - o * .005 + A_(0, -.0005, 0), q + o * .006 + A_(0, .006, 0)
            edge.append(stitch(A, A_(0, -1, 0), B, unit(o + A_(0, -1, 0)), 'brown', .0009, .0016))
    for e in edge:
        e.copyw = cloth
    return [g] + edge


def zipper_pull():
    p = lathe([(.0003, .000), (.0050, .0005), (.0058, .0020), (.0050, .0032), (.0003, .0036)], 10, 'metal')
    p.P = p.P * A_(1, 1, 1)
    t = grid(np.array([[(x, y, z) for x in (-.0055, .0055)] for y, z in ((0, 0), (.001, -.012), (.0015, -.030), (.001, -.040))], float), 'metal', thick=.0016, normal=np.tile(A_(0, 1, 0), (4, 2, 1)))
    out = []
    for q in (p, t):
        q.xf(np.eye(3), (0, 0, 0))
        q.rigid('zip_pull')
        out.append(q)
    return out
