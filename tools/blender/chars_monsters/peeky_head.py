"""The head: a heavy oval of carved upholstery foam under short fur, thirty years old, crushed on his right side.
A polar grid around HEADC whose rows follow the smile, so the smile is a real slit in the cloth and can tear.
Second slit: the front-left panel seam, closed until the blendshape head_tear."""
from peeky_rig import *

D2 = math.pi / 180
FC = HEADC.astype(float)
N2, N3 = Noise(7), Noise(23)
SEAM_T = 45.0                                     # degrees: the panel seam that gives way on the shutter (his left front)
SEAMS = (45.0, -44.0, 106.0, -105.0, 180.0)       # where the cover was sewn together
ENDL, ENDR = 55.0, -62.0                          # how far somebody has re-sewn the smile (his left, his right)
TEARL, TEARR = 95.0, -98.0                       # how far it can rip
MODE = dict(clean=False)                          # True: the head as it left the workshop in 1996, same vertices


def smile_theta(ph):
    """elevation (deg) of the smile seen from the head centre, ph in degrees. The middle third is the original."""
    ph = np.asarray(ph, float)
    a = np.abs(ph)
    r = ph < 0
    o = -29.5 + 2.6 * (np.minimum(a, 20) / 20) ** 2
    e = np.interp(a, [20, 30, 42, 52, 64, 80, 100, 140, 180], np.array([0, 1.3, 3.6, 5.9, 8.4, 10.4, 10.8, 10, 9]))
    er = np.interp(a, [20, 27, 36, 48, 60, 80, 100, 140, 180], np.array([0, 1.0, 2.2, 5.2, 7.6, 10.6, 11.2, 10, 9]))
    w = .40 * np.sin(ph * .23 + 1.1) + .30 * np.sin(ph * .61)
    return o + np.where(r, er, e) + w * smooth(20, 32, a) * smooth(120, 80, a)


def dirs(ph, th):
    ph, th = np.asarray(ph, float) * D2, np.asarray(th, float) * D2
    return np.stack([np.sin(ph) * np.cos(th), -np.cos(ph) * np.cos(th), np.sin(th)], -1)


def polar(P):
    q = np.asarray(P, float) - FC
    r = np.linalg.norm(q, axis=-1) + 1e-9
    return np.arctan2(q[..., 0], -q[..., 1]) / D2, np.arcsin(np.clip(q[..., 2] / r, -1, 1)) / D2, r


def _smin(a, b, k):
    h = np.clip(.5 + .5 * (b - a) / k, 0, 1)
    return b + (a - b) * h - k * h * (1 - h)


def eye_dir(i):
    e = EYES[i]
    # iterate: the direction whose surface point has the wanted x and z
    ph, th = math.degrees(math.asin(e['x'] / .19)), 9.0
    for _ in range(12):
        p = FC + dirs(ph, th) * radius(np.array([ph]), np.array([th]), eyes=False)[0]
        ph += (e['x'] - p[0]) / .19 / D2 * .8
        th += (e['z'] - p[2]) / .20 / D2 * .8
    return ph, th


def radius(ph, th, eyes=True, detail=True):
    d = dirs(ph, th)
    ph = np.asarray(ph, float)
    th = np.asarray(th, float)
    p = 2.22
    ex = HEADR[0] * (1 - .085 * d[..., 2])
    r = ((np.abs(d[..., 0]) / ex) ** p + (np.abs(d[..., 1]) / HEADR[1]) ** p + (np.abs(d[..., 2]) / HEADR[2]) ** p) ** (-1 / p)
    new = MODE['clean']
    # flattened by thirty years of shelves, straps and one bad fall
    for n, h, k in (((0, -1, -.05), .198, .035), ((0, 1, .10), .190, .03)) if new else (((-.80, -.10, .58), .1885, .024), ((.30, -.80, .42), .2035, .03), ((.08, 1, .10), .183, .03), ((.9, .3, -.25), .190, .03), ((0, -1, -.05), .196, .035)):
        n = unit(n)
        c = d @ n
        r = _smin(r, np.where(c > .05, h / np.maximum(c, .05), 9), k)
    if not detail:
        return r
    P = (d * r[..., None]).reshape(-1, 3).astype(F)
    lum = (N2.fbm(P, 9.0, 3) * .0065 + N3.fbm(P, 24.0, 2) * .0022).reshape(r.shape) * (.3 if new else 1)
    r = r + lum
    # a buckle where the crushed side meets the sound one
    c = np.degrees(np.arccos(np.clip(d @ unit((-.80, -.10, .58)), -1, 1)))
    r = r - (0 if new else .0050) * np.exp(-((c - 31 - 5 * np.sin(ph * .05)) / 3.2) ** 2) * smooth(-150, -110, ph) * smooth(10, -20, ph)
    # panel seams pull in, the foam bulges next to them
    for s in SEAMS:
        x = ((ph - s + 180) % 360 - 180) * D2 * np.cos(th * D2) * r
        f = smooth(86, 74, np.abs(th))
        r = r - f * (.55 if new else 1) * (.0042 * np.exp(-(x / .006) ** 2) - .0016 * np.exp(-((np.abs(x) - .017) / .012) ** 2))
    # the smile draws the cloth in
    s = (th - smile_theta(ph)) * D2 * r
    L = smooth(TEARR + 4, ENDR, ph) * smooth(TEARL - 4, ENDL, ph) if not new else smooth(-24, -19, ph) * smooth(24, 19, ph) * .8
    r = r - L * (.0075 * np.exp(-(s / .0085) ** 2) - .0030 * np.exp(-((s - .024) / .014) ** 2) - .0022 * np.exp(-((s + .022) / .013) ** 2))
    # the cheeks above the ends of the seam
    for a0, k in ((52, .0045), (-55, .0035)):
        r = r + k * np.exp(-((ph - a0) / 15) ** 2 - ((th + 8) / 11) ** 2)
    if eyes:
        for i in (0, 1):
            C = eye_center(i)
            q = P.reshape(d.shape) + FC - C
            rho = np.sqrt(q[..., 0] ** 2 + q[..., 2] ** 2) + 9 * (d[..., 1] > .1)
            r = r - .0115 * np.exp(-(rho / .058) ** 2)
            r = r + (.0012 if new else .0050) * np.exp(-((q[..., 2] - .052) / .014) ** 2 - ((q[..., 0]) / .050) ** 2) * (d[..., 1] < -.1)     # the brow hangs over
    return r


_ec = {}


def eye_center(i):
    i = (i, MODE['clean'])
    if i not in _ec:
        ph, th = eye_dir(i[0])
        _ec[i] = FC + dirs(ph, th) * radius(np.array([ph]), np.array([th]), eyes=False)[0]
    return _ec[i]


def eye_frames():
    """(3x3 columns x, backward, up; position) of the lens mount, set 2.4 cm behind the cloth"""
    out = []
    for i, e in enumerate(EYES):
        s = 1 if i == 0 else -1
        f = unit(A_(math.sin(e['yaw'] * s * D2), -1, -math.sin(e['pitch'] * D2) * .6))
        up = unit(A_(0, 0, 1) - f[2] * f)
        out.append((np.stack([np.cross(-f, up), -f, up], 1), eye_center(i) + A_(0, .0115 + .019, -.001)))
    return out


def surf(ph, th, off=0.0, **k):
    ph, th = np.asarray(ph, float), np.asarray(th, float)
    return FC + dirs(ph, th) * (radius(ph, th, **k) + off)[..., None]


# ------------------------------------------------------------------ blendshapes
KEYS = ('smile_wide', 'jaw_open', 'sad', 'head_tear')
HINGE = FC + A_(0, .070, -.040)


def rx(P, deg, C):
    a = np.asarray(deg, float) * D2
    q = P - C
    c, s = np.cos(a), np.sin(a)
    return np.stack([q[..., 0], q[..., 1] * c - q[..., 2] * s, q[..., 1] * s + q[..., 2] * c], -1) + C


def disp(P, side, key):
    """side: -1 below the smile, +1 above it (array), only used close to the slit. Returns displacement."""
    P = np.asarray(P, float)
    ph, th, r = polar(P)
    ds = th - smile_theta(ph)
    side = np.where(np.abs(side) > 0, side, np.sign(ds))
    low = side < 0
    a = np.where(ph > 0, ph / TEARL, ph / TEARR)
    slit = 1 - smooth(.64, 1.0, a)
    out = np.zeros_like(P)
    d = dirs(ph, th)
    tan = np.stack([np.cos(ph * D2), np.sin(ph * D2), 0 * ph], -1) * np.sign(ph)[..., None]           # away from the middle, along the seam
    if key == 'jaw_open':
        J = np.where(low, slit, 0.0) * smooth(150, 105, np.abs(ph))
        U = np.where(low, 0.0, slit) * np.exp(-(np.maximum(ds, 0) / 46) ** 2)
        Q = rx(P, 33.0 * J, HINGE)
        Q[..., 2] -= .034 * J
        Q = rx(Q, -7.0 * U, HINGE)
        Q[..., 2] += .006 * U
        out = Q - P
        rag = np.sin(ph * 1.9) * .4 + np.sin(ph * 4.7 + 1) * .35 + np.sin(ph * 9.1) * .25                 # torn, not cut
        near = np.exp(-(ds / 3.0) ** 2) * slit
        out[..., 2] += near * rag * .0085 * np.where(low, 1, -1)
        lip = np.exp(-(ds / 7.0) ** 2) * slit
        out += (d * lip[..., None]) * .010                                                                # the edge curls out
        # cheeks are dragged in beside the hole
        ck = np.exp(-((np.abs(ph) - 78) / 22) ** 2 - ((ds + 2) / 26) ** 2)
        out -= d * ck[..., None] * .016
    elif key == 'smile_wide':
        e = np.where(ph > 0, ph / ENDL, ph / ENDR)
        c = np.exp(-((e - .98) / .30) ** 2) * np.exp(-(ds / 17) ** 2)
        out = tan * (c * .013)[..., None]
        out[..., 2] += c * .022
        ck = np.exp(-((e - .92) / .30) ** 2) * np.exp(-((ds - 15) / 10) ** 2)
        out += d * (ck * .011)[..., None]
        g = np.exp(-(ds / 4.5) ** 2) * (1 - smooth(.72, 1.02, e))
        out[..., 2] += g * np.where(low, -.0052, .0032)
    elif key == 'sad':
        e = np.where(ph > 0, ph / ENDL, ph / ENDR)
        c = np.exp(-((e - .95) / .42) ** 2) * np.exp(-(ds / 16) ** 2)
        out[..., 2] -= c * .0135
        m = np.exp(-(ph / 16) ** 2) * np.exp(-((ds + 6) / 12) ** 2)
        out[..., 2] += m * .0040
        for i in (0, 1):
            q = P - eye_center(i)
            o = np.exp(-((q[..., 0] * np.sign(EYES[i]['x']) - .030) / .030) ** 2 - ((q[..., 2] - .040) / .024) ** 2) * (d[..., 1] < 0)
            out[..., 2] -= o * .0062
            o = np.exp(-((q[..., 0] * np.sign(EYES[i]['x']) + .030) / .026) ** 2 - ((q[..., 2] - .046) / .022) ** 2) * (d[..., 1] < 0)
            out[..., 2] += o * .0035
    elif key == 'head_tear':
        x = ph - SEAM_T
        B = smooth(-13, 14, th) * smooth(90, 58, th)
        fr = x < 0
        w = np.where(fr, np.exp(-(x / 30) ** 2), np.exp(-(x / 26) ** 2)) * B * (th > -14)
        w = np.where(np.abs(x) > 120, 0, w)
        t = np.stack([np.cos(ph * D2), np.sin(ph * D2), 0 * ph], -1)
        out = t * (w * np.where(fr, -.082, .070))[..., None] + d * (w * np.where(fr, .036, .022))[..., None]
        out[..., 2] -= w * np.where(fr, .022, .008)
        rag = (np.sin(th * 1.7) * .5 + np.sin(th * 4.3 + 2) * .3) * np.exp(-(x / 3.0) ** 2) * B
        out += t * (rag * .006)[..., None]
    return out


# ------------------------------------------------------------------ the cover
def columns():
    a = np.concatenate([np.linspace(-180, SEAMS[3], 9)[:-1], np.linspace(SEAMS[3], SEAMS[1], 9)[:-1], np.linspace(SEAMS[1], 0, 14)[:-1], np.linspace(0, SEAMS[0], 14)[:-1],
                        np.linspace(SEAMS[0], SEAMS[2], 9)[:-1], np.linspace(SEAMS[2], 180, 9)[:-1]])
    a = np.where(a == 0, 0, a)
    return a


GAP = lambda ph: .0010 + .0042 * np.exp(-((ph - 9) / 9.0) ** 2) + .0030 * np.exp(-((ph + 14) / 5) ** 2) + .0024 * np.exp(-((ph + 39) / 6) ** 2) + .0028 * np.exp(-((ph - 41) / 5) ** 2)


_holes, _angs = {}, {}


def cover(nu=34, nl=11, bottom=-64.0):
    """returns dict: P, F (list), side, lining marks. Fur side only: outside, lips rolled in, eye holes rolled in, bottom hem."""
    C = columns()
    nc = len(C)
    P, side, tag = [], [], []
    Fq = []
    P2 = []

    def ring(pts, sd, tg):
        i = len(P)
        P.extend(pts)
        side.extend(np.broadcast_to(sd, len(pts)).tolist())
        tag.extend(np.broadcast_to(tg, len(pts)).tolist())
        return np.arange(i, i + len(pts))
    st = smile_theta(C)
    inn = (C > TEARR) & (C < TEARL)
    gu = np.linspace(0, 1, nu) ** 1.12
    # above
    rows = []
    g = GAP(C) * (.12 * (np.abs(C) < 20) if MODE['clean'] else 1) * smooth(TEARR + 20, ENDR + 4, C) * smooth(TEARL - 20, ENDL - 4, C)
    for k in range(nu):
        th = st + (86.5 - st) * gu[k]
        p = surf(C, th)
        if k == 0:
            p[:, 2] += g * .45
        rows.append(ring(p, 1, 0))
    top = ring(surf(np.zeros(1), np.full(1, 90.0)), 1, 0)[0]
    # below
    low = []
    gl = np.linspace(0, 1, nl) ** 1.08
    for k in range(nl):
        th = st + (bottom - st) * gl[k]
        p = surf(C, th)
        if k == 0:
            p[:, 2] -= g * .55
            q = ring(p, -1, 0)
            q = np.where(inn, q, rows[0])                 # outside the tear both sides are one cloth
            low.append(q)
        else:
            low.append(ring(p, -1, 0))
    # the front-left seam is a slit too: rows above the smile get a second vertex
    ct = int(np.argmin(np.abs(C - SEAM_T)))
    k0, k1 = 4, nu - 4
    dup = {}
    for k in range(k0 + 1, k1):
        dup[k] = ring(np.array(P)[[rows[k][ct]]], 1, 2)[0]
        tag[rows[k][ct]] = 1

    def quad(a, b):
        for j in range(nc):
            n = (j + 1) % nc
            yield j, n
    for k in range(nu - 1):
        for j in range(nc):
            n = (j + 1) % nc
            a, b, c, d = rows[k][j], rows[k][n], rows[k + 1][n], rows[k + 1][j]
            if j == ct:                                    # faces on the far side of the slit use the copies
                a, d = dup.get(k, a), dup.get(k + 1, d)
            Fq.append((a, b, c, d))
    for j in range(nc):
        Fq.append((rows[-1][j], rows[-1][(j + 1) % nc], top))
    for k in range(nl - 1):
        for j in range(nc):
            n = (j + 1) % nc
            Fq.append((low[k][n], low[k][j], low[k + 1][j], low[k + 1][n]))
    P = [np.asarray(p, float) for p in P]
    A = np.array(P)
    side = np.array(side)
    tag = np.array(tag)
    # ---- eye holes
    F_ = [tuple(int(i) for i in f) for f in Fq]
    rims = []
    for i in (0, 1):
        M, _ = eye_frames()[i]
        c = eye_center(i)
        q = (A - c) @ M
        rho = np.hypot(q[:, 0], q[:, 2]) + 9 * (q[:, 1] > .08)
        hole = _holes.setdefault(i, rho < .0372) if not MODE['clean'] else _holes[i]
        gone = [f for f in F_ if any(hole[v] for v in f)]
        F_ = [f for f in F_ if not any(hole[v] for v in f)]
        cnt = {}
        for f in gone:
            for a, b in zip(f, f[1:] + f[:1]):
                cnt[(a, b)] = 1
        be = [(a, b) for a, b in cnt if (b, a) not in cnt]
        nxt = dict(be)
        s = be[0][0]
        loop = [s]
        while nxt[loop[-1]] != s:
            loop.append(nxt[loop[-1]])
        # twice as many points on the rim as the grid gives
        edge = {}
        for fi, f in enumerate(F_):
            for a, b in zip(f, f[1:] + f[:1]):
                edge[(a, b)] = fi
        new = []
        for a, b in zip(loop, loop[1:] + loop[:1]):
            v = len(A)
            A = np.concatenate([A, .5 * (A[[a]] + A[[b]])])
            side, tag = np.append(side, 0), np.append(tag, 0)
            fi = edge.get((b, a))
            if fi is not None:
                f = list(F_[fi])
                j = f.index(b)
                f.insert(j + 1, v)
                F_[fi] = tuple(f)
            new += [a, v]
        loop = np.array(new)
        q = (A - c) @ M
        ang = np.arctan2(q[loop, 2], q[loop, 0])
        # even angles, blended with where they are
        o = np.unwrap(ang)
        ev = np.linspace(0, 2 * np.pi, len(loop), endpoint=False) * np.sign(o[-1] - o[0]) + np.mean(o - np.linspace(0, 2 * np.pi, len(loop), endpoint=False) * np.sign(o[-1] - o[0]))
        ang = .5 * ev + .5 * o
        if MODE['clean']:
            ang = _angs[i]
        _angs[i] = ang

        def shape(an, i=i):
            """worn, pulled out of round where a strap used to tug"""
            if MODE['clean']:
                return 1 + 0 * an
            return 1 + .05 * np.sin(2 * an + .6 + i) + .035 * np.sin(5 * an + 2 * i) + .11 * np.exp(-((np.angle(np.exp(1j * (an - (-.9 if i == 0 else -2.3))))) / .45) ** 2)

        def onsurf(rho, off, fwd=0.0):
            t = c + (np.cos(ang) * rho * shape(ang))[:, None] * M[:, 0] + (np.sin(ang) * rho * shape(ang))[:, None] * M[:, 2]
            a, b, _ = polar(t)
            for _ in range(3):                              # keep x and z, take the depth from the surface
                s_ = surf(a, b)
                t2 = t.copy()
                t2[:, 1] = s_[:, 1]
                a, b, _ = polar(t2)
            return surf(a, b, off) - M[:, 1] * fwd * -1
        A[loop] = onsurf(.0440, 0)
        n0 = len(A)
        n = len(loop)
        back = M[:, 1]
        r1 = onsurf(.0350, .0010)
        r2 = onsurf(.0318, -.0035)
        r3 = onsurf(.0312, -.0110)
        base = c + (np.cos(ang) * .0325)[:, None] * M[:, 0] + (np.sin(ang) * .0325)[:, None] * M[:, 2]
        r4 = base + back * .034
        A = np.concatenate([A, r1, r2, r3, r4])
        side = np.concatenate([side, np.zeros(4 * n)])
        tag = np.concatenate([tag, np.full(n, 0), np.full(n, 5), np.full(n, 6), np.full(n, 6)])
        prev = loop
        for k in range(4):
            cur = np.arange(n0 + k * n, n0 + (k + 1) * n)
            for j in range(n):
                m = (j + 1) % n
                F_.append((prev[j], prev[m], cur[m], cur[j]))
            prev = cur
        rims.append(prev)
    # ---- lips rolled in, bottom hem, thickness of the torn seam: rows added along edges
    def roll(edge, closed, offs, tg, flip, sd, inward=None):
        nonlocal A, side, tag
        prev = np.array(edge)
        d_in = -(A[prev] - FC) / np.linalg.norm(A[prev] - FC, axis=1, keepdims=True) if inward is None else inward
        P0 = A[prev].copy()
        for k, (din, dz) in enumerate(offs):
            n0 = len(A)
            A = np.concatenate([A, P0 + d_in * din + A_(0, 0, dz)])
            side = np.concatenate([side, np.full(len(prev), sd)])
            tag = np.concatenate([tag, np.full(len(prev), tg)])
            cur = np.arange(n0, n0 + len(prev))
            for j in range(len(prev) - (0 if closed else 1)):
                m = (j + 1) % len(prev)
                f = (prev[j], prev[m], cur[m], cur[j])
                F_.append(f[::-1] if flip else f)
            prev = cur
        return prev
    ii = np.nonzero(inn)[0]
    up = [rows[0][j] for j in ii]
    lo = [low[0][j] for j in ii]
    lu = roll(up, False, [(.006, -.0002), (.016, .0010)], 3, True, 1)
    ll = roll(lo, False, [(.006, .0002), (.016, -.0010)], 3, False, -1)
    hem = roll(low[-1], True, [(.010, .004), (.016, .020), (.018, .045)], 4, True, -1)
    # torn seam: raw foam edge, one strip per side
    ks = list(range(k0, k1 + 1))
    ea = [rows[k][ct] for k in ks]
    eb = [dup.get(k, rows[k][ct]) for k in ks]
    fa = roll(ea, False, [(.024, 0)], 7, False, 1)
    fb = roll(eb, False, [(.024, 0)], 8, True, 1)
    return dict(P=A, F=F_, side=side, tag=tag, cols=C, inn=ii, lip_u=lu, lip_l=ll, hem=hem, rims=rims, tear=(ea, eb), foam=(fa, fb))


def shape_keys(cv):
    """displaced vertices per key, consistent for the doubled seam vertices"""
    P, side, tag = cv['P'], cv['side'], cv['tag']
    K = {}
    for k in KEYS:
        if k == 'head_tear':
            Q = P.copy()
            # vertices on the slit: tag 1/7 belong to the front piece, 2/8 to the back piece
            ph, th, r = polar(P)
            e = np.where((tag == 1) | (tag == 7), -.05, np.where((tag == 2) | (tag == 8), .05, 0))
            X = FC + dirs(np.where(e != 0, SEAM_T + e, ph), th) * r[:, None]
            K[k] = P + disp(X, side, k)
        else:
            K[k] = P + disp(P, side, k)
    return K


def jaw_weight(P, side):
    ph, th, _ = polar(P)
    ds = th - smile_theta(ph)
    low = np.where(side < 0, 1.0, np.where(side > 0, 0.0, (ds < 0) * 1.0))
    a = np.where(ph > 0, ph / TEARL, ph / TEARR)
    return low * (1 - smooth(.62, 1.0, a))


if __name__ == '__main__':
    import sys
    reset()
    cv = cover()
    print('cover', cv['P'].shape, len(cv['F']))
    K = shape_keys(cv)
    key = sys.argv[1] if len(sys.argv) > 1 else ''
    out = os.path.join(TMP, 'r', f'head_{key}.png')
    me = bpy.data.meshes.new('h')
    me.from_pydata((K[key] if key else cv['P']).tolist(), [], cv['F'])
    me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
    ob = bpy.data.objects.new('h', me)
    bpy.context.scene.collection.objects.link(ob)
    me.materials.append(flat_material('m', (.62, .50, .28), .9))
    world((.25, .27, .3), .4)
    light('AREA', (-1.2, -1.6, 3.0), FC, 45, .5, (1, .93, .8))
    light('AREA', (1.5, .4, 2.4), FC, 25, .4, (.7, .8, 1))
    setup_cycles(16, 560, 640, 2)
    for v, a in (('f', (0, -1.75, 2.02)), ('q', (1.15, -1.25, 2.15))):
        camera(a, FC, 80)
        render(out.replace('.png', f'_{v}.png'))
