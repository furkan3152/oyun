"""Paint of a display figure, thirty years old: sprayed base coat, airbrushed shading, a face painted by hand, semi gloss lacquer that
yellowed, dust on everything that looks up, chips that show gesso and glass fibre. Painted per texel in 3D rest space, so no seams."""
import numpy as np
from scipy.spatial import cKDTree
from scipy.ndimage import map_coordinates, gaussian_filter
from mq import *
import mh, skel, sculpt, figure

GESSO, FIBRE, DUST, GRIME = hexc('#d8d0c0'), hexc('#6d6350'), hexc('#a59d90'), hexc('#4a3d31')


class Noise:
    def __init__(s, seed):
        r = np.random.default_rng(seed)
        s.g = r.random((64, 64, 64), np.float32)

    def __call__(s, P, f):
        """value noise 0..1, f = features per metre"""
        return map_coordinates(s.g, ((P * f) % 64).T, order=1, mode='grid-wrap')

    def fbm(s, P, f, o=4, g=.5):
        a, t, w = 0, 0, 1.
        for i in range(o):
            a = a + w * s(P + i * 7.3, f * 2 ** i)
            t += w
            w *= g
        return a / t


def seg_dist(p, poly, closed=False):
    """distance of 2D points to a polyline, and the parameter along it"""
    poly = np.asarray(poly, float)
    q = np.roll(poly, -1, 0) if closed else poly[1:]
    a = poly if closed else poly[:-1]
    best, par = np.full(len(p), 1e9), np.zeros(len(p))
    n = len(a)
    for i, (u, v) in enumerate(zip(a, q)):
        d = v - u
        t = np.clip((p - u) @ d / (d @ d + 1e-12), 0, 1)
        e = np.linalg.norm(p - u - t[:, None] * d, axis=1)
        m = e < best
        best[m], par[m] = e[m], (i + t[m]) / n
    return best, par


def inside(p, poly):
    poly = np.asarray(poly, float)
    c = np.zeros(len(p), bool)
    x, y = p.T
    for (x0, y0), (x1, y1) in zip(poly, np.roll(poly, -1, 0)):
        if y0 == y1:
            continue
        m = (y0 > y) != (y1 > y)
        c ^= m & (x < (x1 - x0) * (y - y0) / (y1 - y0) + x0)
    return c


def sdf(p, poly):
    """negative inside"""
    return seg_dist(p, poly, True)[0] * np.where(inside(p, poly), -1, 1)


def curve(pts, n=40):
    """smooth curve through points (Catmull-Rom)"""
    P = np.asarray(pts, float)
    P = np.r_[[2 * P[0] - P[1]], P, [2 * P[-1] - P[-2]]]
    out = []
    m = len(P) - 3
    for t in np.linspace(0, m - 1e-6, n):
        i = int(t)
        u = t - i
        a, b, c, d = P[i:i + 4]
        out.append(.5 * ((2 * b) + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3))
    return np.array(out)


# ------------------------------------------------------------------ landmarks of a face
def rings():
    """ordered rings of hm08 vertices around the mouth: number 7 is the border of the lips"""
    F, T = sculpt.cage(mh.base()[0])
    m = [l for l in sculpt.loops(F) if len(l) == 38][0]
    return F, m


def lip_border(P, k=7):
    F, loop = rings()
    nb = {}
    for f in F:
        for a, b in zip(f, f[1:] + f[:1]):
            nb.setdefault(a, set()).add(b)
            nb.setdefault(b, set()).add(a)
    seen = set(loop)
    for _ in range(k):
        loop = [min(nb[a] - seen, default=a) for a in loop]
        seen |= set(loop)
    return loop


def landmarks(P, ey):
    k = P[:sculpt.NV, 2].max()
    L = dict(lips=P[lip_border(P)], eyes={}, H=k)
    F, m = rings()
    L['mouth'] = P[m]
    for s in 'lr':
        lo = P[ey[s]['loop']]
        L['eyes'][s] = dict(loop=lo, o=ey[s]['o'], r=ey[s]['r'], mid=ey[s]['mid'], inner=lo[np.argmin(np.abs(lo[:, 0]))], outer=lo[np.argmax(np.abs(lo[:, 0]))],
                            top=lo[np.argmax(lo[:, 2])], bot=lo[np.argmin(lo[:, 2])])
    J = lambda n: mh.joint(P, n)
    L['J'] = J
    return L


def brow_line(e, sg, rise=.0125, arch=.004, length=1.18, inner=-.001, tail=-.003):
    """centre line above one eye as (|x|, z)"""
    a, b = np.array([abs(e['inner'][0]), e['inner'][2]]), np.array([abs(e['outer'][0]), e['outer'][2]])
    w = b[0] - a[0]
    z = e['top'][2]
    x0 = a[0] + inner
    return curve([(x0, z + rise - .002), (x0 + w * .30, z + rise), (x0 + w * .72 * length, z + rise + arch), (x0 + w * 1.02 * length, z + rise + arch * .4 + tail)], 30)


# ------------------------------------------------------------------ helpers of the painter
class Texels:
    def __init__(s, ob, size, seed=1):
        me = ob.data
        s.ob, s.R = ob, Raster(me, size)
        s.P = s.R.attr(verts(me)).astype(np.float64)
        s.N = s.R.attr(vnormals(me))
        s.N /= np.linalg.norm(s.N, axis=1, keepdims=True) + 1e-9
        s.part = s.R.face(figure.face_attr(me))
        s.size = size
        s.nz = Noise(seed)
        s.rng = np.random.default_rng(seed)
        s.h = np.zeros(len(s.P))                      # relief in metres
        s.ao = np.ones(len(s.P))
        s.col = np.zeros((len(s.P), 3))
        s.sm = np.full(len(s.P), .6)
        s.me = np.zeros(len(s.P))

    def lay(s, col, a, sm=None):
        a = np.clip(a, 0, 1)
        s.col = mix(s.col, col, a)
        if sm is not None:
            s.sm = s.sm + (sm - s.sm) * a

    def write(s, base, nbake=None, nsize=None, msize=None, jpg=False, colour=True, rest=True):
        R = s.R
        if colour:
            im = R.dilate(R.image(s.col))
            if jpg:
                save_jpg(base + '_albedo.jpg', im)
            else:
                save_png(base + '_albedo.png', im)
        if not rest:
            return
        mk = R.dilate(R.image(np.stack([s.me, s.ao, np.zeros(len(s.P)), np.clip(s.sm, 0, 1)], 1)))
        n = R.normal_from_height(s.h)
        if nbake is not None:
            a, b = nbake * 2 - 1, n * 2 - 1
            q = np.stack([a[..., 0] + b[..., 0], a[..., 1] + b[..., 1], np.maximum(a[..., 2], .05) * b[..., 2]], -1)
            q /= np.linalg.norm(q, axis=-1, keepdims=True) + 1e-9
            n = q * .5 + .5
        save_png(base + '_normal.png', shrink(n, nsize))
        save_png(base + '_mask.png', shrink(mk, msize))


def shrink(a, n):
    if not n or n >= a.shape[0]:
        return a
    k = a.shape[0] // n
    return a.reshape(n, k, n, k, -1).mean((1, 3))


def scatter(T, w, n):
    """n texels, chance proportional to w"""
    c = np.cumsum(np.maximum(w, 0))
    return np.searchsorted(c, T.rng.random(n) * c[-1])


def chips(T, w, n, r0=.0005, r1=.004, grow=1.):
    """paint knocked off: returns depth 0..1. Broken outlines: the distance is measured in a warped space and every chip is stretched."""
    i = scatter(T, w, n)
    r = r0 + (r1 - r0) * T.rng.random(n) ** 5
    Q = T.P + np.stack([T.nz.fbm(T.P + o, 260 * grow, 4) - .5 for o in (0, 31, 57)], 1) * .0075
    ax = T.rng.normal(size=(n, 3))
    ax /= np.linalg.norm(ax, axis=1, keepdims=True)
    st = T.rng.uniform(1., 2.6, n)
    out = np.zeros(len(T.P))
    d, j = cKDTree(Q[i]).query(Q, k=4, distance_upper_bound=r1 * 2.6)
    for k in range(4):
        ok = np.nonzero(np.isfinite(d[:, k]))[0]
        jj = j[ok, k]
        u = Q[ok] - Q[i][jj]
        al = (u * ax[jj]).sum(1)
        e = np.sqrt(np.maximum((u ** 2).sum(1) - al ** 2, 0) * st[jj] + al ** 2 / st[jj])
        # small ones never reach the fibre
        out[ok] = np.maximum(out[ok], (1 - e / r[jj]) * np.clip(r[jj] / (.55 * r1), .45, 1))
    return np.clip(out, 0, 1)


def scratches(T, w, n, lo=.01, hi=.06, width=.0004):
    """hairlines: walks over the surface"""
    pts = []
    tr = cKDTree(T.P[::7])
    ix = np.arange(len(T.P))[::7]
    for i in scatter(T, w, n):
        p, nn = T.P[i], T.N[i]
        d = np.cross(nn, T.rng.normal(size=3))
        d /= np.linalg.norm(d) + 1e-9
        L = lo + (hi - lo) * T.rng.random() ** 2
        for _ in range(int(L / .0008)):
            pts.append(p)
            q, j = tr.query(p + d * .0008)
            p = p + d * .0008 - T.N[ix[j]] * ((p + d * .0008 - T.P[ix[j]]) @ T.N[ix[j]])
            d = d + T.rng.normal(size=3) * .02
            d -= (d @ T.N[ix[j]]) * T.N[ix[j]]
            d /= np.linalg.norm(d) + 1e-9
    if not pts:
        return np.zeros(len(T.P))
    d, _ = cKDTree(np.array(pts)).query(T.P, distance_upper_bound=width * 3)
    return np.where(np.isfinite(d), smooth(width * 1.6, width * .4, np.where(np.isfinite(d), d, 1)), 0)


def coat(T, skin, wear=1., gloss=.60, yellow=.5):
    """sprayed base coat and what thirty years did to it. Fills colour, smoothness, relief"""
    P, n = T.P, T.nz
    big = n.fbm(P, 5, 3)
    T.col[:] = skin
    T.col = T.col * (1 + (.05 * (big - .5) + .035 * (n.fbm(P, 60, 2) - .5))[:, None])
    T.lay(np.asarray(skin) * (.98, .90, .72), yellow * smooth(.42, .72, n.fbm(P + 3, 3.1, 3)) * .7)
    T.sm[:] = gloss + .07 * (n.fbm(P, 9, 3) - .5) * 2
    T.h += 1.3e-5 * n.fbm(P, 700, 2) + 5e-5 * n.fbm(P, 120, 2)             # orange peel of the lacquer, filler underneath


def dirt(T, wear=1., dust=1., edges=None, crack=.5):
    """crevices, dust, chips, scratches; edges: per texel chance of a knock"""
    P, n = T.P, T.nz
    crev = np.clip((1 - T.ao) * 1.5 - .10, 0, 1) * (.55 + .75 * n.fbm(P, 90, 3))
    T.lay(T.col * .52 + GRIME * .22, crev * .62 * wear, .34)
    g = smooth(.52, .78, n.fbm(P + 9, 14, 4)) * wear                         # hand grease and old cleaning
    T.sm -= .16 * g
    T.lay(T.col * (.93, .90, .85), g * .55)
    if edges is not None:
        c = chips(T, edges, int(260 * wear), .0005, .0045)
        T.lay(T.col * .6, smooth(.0, .10, c) * .5)
        T.lay(GESSO * (.80 + .2 * n.fbm(P, 500, 2))[:, None], smooth(.08, .14, c), .22)
        T.lay(FIBRE * (.75 + .5 * n.fbm(P, 900, 2))[:, None], smooth(.52, .60, c), .16)
        T.h -= 2.4e-4 * smooth(.06, .16, c) + 2.0e-4 * smooth(.50, .62, c)
        s = scratches(T, edges * .3 + 1, int(46 * wear))
        T.lay(T.col * .75 + GESSO * .2, s * .55, .35)
        T.h -= 4e-5 * s
    if crack:
        c = crackle(T, crack)
        T.lay(T.col * .42 + GRIME * .15, c * .75, .35)
        T.h -= 6e-5 * c
    up = T.N[:, 2]
    d = smooth(.25, .95, up) * (.45 + .8 * n.fbm(P, 30, 4)) * dust
    d = np.maximum(d, .16 * dust * smooth(.4, .75, n.fbm(P + 5, 160, 2)))
    T.lay(DUST, np.clip(d * .42, 0, .8), .26)


def caps(T):
    """the inside faces of the joints: raw glass fibre, dark towards the middle"""
    c = T.part == 1
    T.col[c] = FIBRE * (.55 + .35 * T.nz.fbm(T.P[c], 420, 3))[:, None]
    T.sm[c] = .22
    T.h[c] = 3e-4 * T.nz.fbm(T.P[c], 380, 3)
    l = T.part == 2
    T.col[l] = T.col[l] * .72


def groove(T, dist, w=.0006, depth=.0006, dark=.7):
    """joint line: dist = distance in metres"""
    g = smooth(w * 2.2, w * .6, np.abs(dist))
    T.h -= depth * g
    T.lay(T.col * .30, g * dark, .25)
    T.ao *= 1 - .5 * g


def face(T, L, look):
    """the painter's work. look: colours and habits"""
    P, n = T.P, T.nz
    k = L['H'] / 1.8
    x, y, z = P.T
    front = T.N[:, 1] < .25
    xz = P[:, (0, 2)]
    off = np.array(look.get('slip', (.0004, -.0003)))                          # the stencil never sat quite right
    # airbrush: warmth of cheeks, nose, chin; shadow under brow and cheekbone
    J = L['J']
    el, er = L['eyes']['l'], L['eyes']['r']
    ez = (el['mid'][2] + er['mid'][2]) / 2
    mz = L['mouth'][:, 2].mean()
    ew = abs(el['outer'][0])
    spray = .75 + .5 * n.fbm(P, 900, 2)
    for sg in (1, -1):
        c = np.array([sg * ew * 1.02, ez - (ez - mz) * .50])
        a = np.array([[.90, sg * -.42], [sg * .42, .90]])
        q = (xz - c) @ a.T / (.021 * k, .0125 * k)
        T.lay(look.get('blush', hexc('#b5705f')), np.exp(-(q ** 2).sum(1)) * look.get('blush_a', .42) * spray * front)
    e = el if True else er
    sh = look.get('contour', .22)
    T.lay(T.col * (.74, .66, .62), sh * smooth(.0, 1., np.exp(-((np.abs(x) - ew * 1.12) / (.012 * k)) ** 2 - ((z - (mz + .008)) / (.022 * k)) ** 2)) * front)
    # eye shadow, lids
    for s, e in L['eyes'].items():
        sg = 1 if s == 'l' else -1
        poly = e['loop'][:, (0, 2)]
        cc = poly.mean(0)
        w = np.ptp(poly[:, 0])
        d = sdf(xz, poly)
        th = (z - cc[1])
        m = front & (np.abs(x - cc[0]) < w) & (np.abs(th) < w)
        sd = look.get('shadow', hexc('#7d6a72'))
        tilt = th - (np.abs(x) - abs(cc[0])) * .22
        a = smooth(.0125 * k, .0015 * k, d) * smooth(-.001 * k, .003 * k, tilt) * m
        T.lay(sd, a * look.get('shadow_a', .5) * spray)
        T.lay(T.col * .55, smooth(.0034 * k, 0, np.abs(d - .0062 * k)) * smooth(.001, .004, th) * m * .30)                        # painted crease
        # liner: thick on the upper lid, thin on the lower
        up = smooth(-.0022 * k, .0012 * k, th - (np.abs(x) - abs(cc[0])) * .05)
        wd = (.0004 + .0011 * up * look.get('liner', 1.)) * k
        T.lay(look.get('liner_c', hexc('#2b211e')), smooth(wd * 1.25, wd * .5, d) * smooth(-.0022 * k, -.0008 * k, d) * m * look.get('liner_a', .9), .5)
        if look.get('lower_lashes', 0):
            u = np.arctan2(th, x - cc[0])
            st = (np.sin(u * 46) > .62) & (d > 0) & (d < .0032 * k) & (th < -.0005)
            T.lay(look.get('liner_c', hexc('#2b211e')), (st & m) * .6 * look['lower_lashes'])
    # brows: rows of short strokes
    b = look.get('brow', {})
    for s, e in L['eyes'].items():
        sg = 1 if s == 'l' else -1
        ln = brow_line(e, sg, **{q: v * k for q, v in b.get('line', {}).items() if q != 'length'}, **{q: v for q, v in b.get('line', {}).items() if q == 'length'})
        ln = ln * 1.0
        q = np.stack([x * sg, z], 1) - (0, off[1] * .6 * sg)
        near = (np.abs(q[:, 0] - ln[:, 0].mean()) < .04 * k) & (np.abs(q[:, 1] - ln[:, 1].mean()) < .02 * k) & front
        i = np.nonzero(near)[0]
        d, t = seg_dist(q[i], ln)
        side = np.sign(q[i, 1] - np.interp(q[i, 0], ln[:, 0], ln[:, 1]))
        hw = b.get('w', .0026) * k * (smooth(-.12, .10, t) * (1 - .78 * smooth(.45, 1.0, t)))
        L_ = np.linalg.norm(np.diff(ln, axis=0), axis=1).sum()
        lean = t * L_ - side * d * b.get('lean', 1.6)
        hair = .5 + .5 * np.sin(lean * 7600 / k + 9 * n(P[i], 170))
        rag = hw * (.86 + .5 * n(P[i], 900))
        a = smooth(rag * 1.2, rag * .6, d) * (.50 + .50 * smooth(.2, .8, hair)) * (.55 + .45 * smooth(0, .25, t))
        T.lay_at(i, b.get('c', hexc('#4a3629')), a * b.get('a', .85))
        T.h[i] += b.get('rel', 0) * a * (.6 + .4 * hair)
    # lips
    lp = L['lips'][:, (0, 2)] + off
    d = sdf(xz, lp)
    lf = front & (np.abs(z - mz) < .03 * k) & (np.abs(x) < .045 * k)
    a = smooth(look.get('lip_grow', .0004) * k + .0005 * k, look.get('lip_grow', .0004) * k - .0006 * k, d) * lf
    lc = look.get('lips', hexc('#8a4d46'))
    T.lay(lc, a * look.get('lips_a', .85), look.get('lips_sm', .72))
    T.lay(lc * .62, a * smooth(-.0022 * k, 0, d) * .45 * look.get('lips_a', .85))
    md, _ = seg_dist(xz, L['mouth'][:, (0, 2)], True)
    if look.get('stubble'):
        jaw = smooth(mz + .016 * k, mz + .002 * k, z) * smooth(mz - .075 * k, mz - .045 * k, z) * (a < .1) * smooth(J('head')[1] + .02, J('head')[1] - .02, y)
        T.lay(hx(look.get('stubble_c', '#4d4640')), jaw * look['stubble'] * (.55 + .9 * (n(P, 1600) > .45)) * spray)
    ms = look.get('moustache')
    if ms is not None:
        up = lp[:, 1].max()
        cx = np.abs(x)
        top, wd = mz + (up - mz) + .0062 * k, .026 * k
        zc = up + .0036 * k - .0070 * k * smooth(.3, 1, cx / wd) ** 1.5
        q = np.abs(z - zc) / (.0050 * k * (1 - .55 * smooth(.35, 1.02, cx / wd))) 
        m_ = smooth(1.15, .7, q) * smooth(wd * 1.06, wd * .92, cx) * front * (1 - a)
        hr = .5 + .5 * np.sin((cx * 1.5 + (z - zc) * 1.1) * 5600 / k + 7 * n(P, 260))
        T.lay(hx(ms), m_ * (.55 + .45 * hr) * look.get('moustache_a', .92), .5)
        T.h += 9e-4 * m_ * (.55 + .45 * hr)
    for (mx, mzz, r) in look.get('moles', ()):
        T.lay(hexc('#5a3a2c'), smooth(r * 1.15, r * .8, np.hypot(x - mx * k, z - (mz + mzz * k))) * front * .85)
    if look.get('freckles'):
        f_ = smooth(.70, .78, n(P, 310)) * np.exp(-((z - (ez - .022 * k)) / (.014 * k)) ** 2) * np.exp(-(x / (.05 * k)) ** 2) * front
        T.lay(hexc('#8d5f47'), f_ * look['freckles'])
    for (x0, z0, x1, z1, w_, a_) in look.get('lines', ()):                                          # age, drawn with a thin brush, both sides
        d_, t_ = seg_dist(np.stack([np.abs(x), z], 1), curve([(x0 * k, mz + z0 * k), ((x0 + x1) / 2 * k + .0016 * k, mz + (z0 + z1) / 2 * k), (x1 * k, mz + z1 * k)], 12))
        g_ = smooth(w_ * k, 0, d_) * np.sin(np.pi * np.clip(t_ * .9 + .05, 0, 1)) * front
        T.lay(T.col * (.62, .54, .50), g_ * a_)
        T.h -= 2.2e-4 * g_ * a_
    T.lay(np.array(lc) * .28, smooth(.0010 * k, .0002 * k, md) * lf * .85)
    # nostrils
    # (occlusion does the rest)


def lay_at(s, i, col, a):
    c = s.col[i]
    s.col[i] = c + (np.asarray(col) - c) * np.clip(a, 0, 1)[:, None]


Texels.lay_at = lay_at


def eyes(T, L, look):
    """painted eyeballs under clear lacquer. The gaze passes just beside whoever stands in front."""
    k = L['H'] / 1.8
    gy, gp = look.get('gaze', (3.0, -1.5))
    iris, rad = np.asarray(look.get('iris', hexc('#5d6f78'))), look.get('iris_r', .0059) * k
    for s, e in L['eyes'].items():
        sg = 1 if s == 'l' else -1
        m = (T.part == 3) & (T.P[:, 0] * sg > 0)
        p = T.P[m]
        d = rot('z', gy + look.get('cross', 0) * sg) @ rot('x', -gp) @ np.array([0, -1., 0])
        c = e['o'] + d * e['r']
        # centre the iris in the opening, not on the axis of the human eye
        c = c + (np.array([e['mid'][0], 0, (e['top'][2] + e['bot'][2]) / 2]) - np.array([e['o'][0], 0, e['o'][2]])) * (1, 0, 1) * look.get('centre', .85)
        u = p - c
        r = np.hypot(u[:, 0], u[:, 2])
        a = np.arctan2(u[:, 2], u[:, 0])
        lid, _ = seg_dist(p[:, (0, 2)], e['loop'][:, (0, 2)], True)
        up = p[:, 2] - (e['top'][2] + e['bot'][2]) / 2
        w = np.array(look.get('sclera', hexc('#d3cabb')), float) * np.ones((len(p), 3))
        w = mix(w, hexc('#b58f80'), smooth(.55, 1.0, np.abs(p[:, 0] - e['mid'][0]) / (.0145 * k)) * .55)
        w = mix(w, hexc('#3b2a25'), smooth(.0010 * k, .0002 * k, lid) * .85)
        w = mix(w, w * .52, smooth(.0052 * k, 0, lid) * smooth(-.004 * k, .003 * k, up) * .85)                                      # shadow of the lid
        ray = .5 + .5 * np.sin(a * 38 + 4 * T.nz(p, 1500)) * np.sin(a * 17 + 1.7)
        ic = iris * (.72 + .55 * ray[:, None]) * (1.18 - .35 * smooth(.35, 1, r / rad))[:, None]
        ic = mix(ic, ic * 1.35 + .03, smooth(0, 1, -u[:, 2] / rad) * .5)
        ic = mix(ic, hexc('#1b1715'), smooth(rad * .80, rad * .99, r) * .85)
        ic = mix(ic, hexc('#100d0c'), smooth(rad * .43, rad * .36, r))
        ic = mix(ic, ic * .45, smooth(.0045 * k, 0, lid) * smooth(-.004 * k, .003 * k, up) * .8)
        w = mix(w, ic, smooth(rad * 1.05, rad * .95, r))
        hl = np.hypot(u[:, 0] + .0020 * k, u[:, 2] - .0021 * k)                                                                    # a dot of white, same side in both eyes
        w = mix(w, hexc('#e9e4d8'), smooth(.00105 * k, .0007 * k, hl) * .92)
        T.col[m] = w
        T.sm[m] = .90
        T.h[m] = 0
        T.me[m] = 0


def hx(c):
    return hexc(c) if isinstance(c, str) else np.asarray(c, float)


def colours(d):
    """'#rrggbb' strings of a look -> arrays"""
    return {k: (colours(v) if isinstance(v, dict) else hexc(v) if isinstance(v, str) and v[:1] == '#' else v) for k, v in d.items()}


def crackle(T, amount, cell=.012, width=.00022, where=None):
    """age cracks of the lacquer: cell borders, only in patches"""
    n = max(int(1.9 / cell ** 2 * .5), 300)
    i = T.rng.integers(0, len(T.P), min(n, 40000))
    Q = T.P + np.stack([T.nz.fbm(T.P + o, 55, 3) - .5 for o in (3, 40, 77)], 1) * .012
    d, _ = cKDTree(Q[i]).query(Q, k=2)
    e = (d[:, 1] - d[:, 0]) * .5
    m = smooth(.56, .66, T.nz.fbm(T.P + 21, 8, 3)) if where is None else where
    return smooth(width * 2.2, width * .5, e) * m * amount


def body(T, R, look, kind, wear=1., dust=1., stamp='F-7'):
    """torso, legs, hands of an undressed figure"""
    P, n, B, S = T.P, T.nz, R['B'], R['S']
    k = R['P'][:sculpt.NV, 2].max() / 1.8
    skin = T.col.copy()
    warm = hx(look.get('warm', '#b0745f'))
    # airbrush at knees, elbows, knuckles, heels, hollows
    for N, s, _, sg in skel.SIDES:
        for c, r, a in ((B[N + 'LowerLeg'][1] + (0, -.055 * k, 0), .045, .30), (B[N + 'LowerArm'][1] + (0, .035 * k, 0), .032, .25), (B[N + 'Foot'][1] + (0, .05 * k, -.03 * k), .035, .25)):
            T.lay(warm, a * np.exp(-((P - c) ** 2).sum(1) / (r * k) ** 2) * (.7 + .6 * n.fbm(P, 700, 2)))
        for f, _k in skel.FINGERS:
            a, b, c = (B[N + f + q] for q in ('Proximal', 'Intermediate', 'Distal'))
            for q in (a[1], b[1], c[1]):
                T.lay(warm, .30 * np.exp(-((P - q) ** 2).sum(1) / (.0085 * k) ** 2))
            tip, h0 = c[2], c[1]
            d = tip - h0
            L_ = np.linalg.norm(d)
            d /= L_
            t = (P - h0) @ d / L_
            near = np.linalg.norm(P - (h0 + tip) / 2, axis=1) < L_ * 1.1
            wr = B[N + 'Hand'][1]
            dor = np.cross(B[N + 'IndexProximal'][1] - wr, B[N + 'PinkyProximal'][1] - wr) * sg
            if f == 'Thumb':
                dor = dor / np.linalg.norm(dor) * .45 + np.array((sg * .3, -.55, .35))
            dor -= (dor @ d) * d
            dor /= np.linalg.norm(dor)
            lat = np.cross(d, dor)
            v = P - h0 - np.outer(t * L_, d)
            rad = np.linalg.norm(v[near & (T.N @ dor > .5)], axis=1).mean() if (near & (T.N @ dor > .5)).any() else .007
            nail = near & (T.N @ dor > .15)
            dd = np.hypot((t - .72) * L_ / (.0060 * k), (v @ lat) / (rad * .78))
            a_ = smooth(1.05, .92, dd) * nail
            T.lay(hx(look.get('nails', '#c49a88')), a_ * .85, .74)
            T.h -= 1.2e-4 * smooth(.14, 0, np.abs(dd - 1.02)) * nail
    T.lay(skin * (.80, .72, .68), smooth(.45, .95, 1 - T.ao) * .35)
    # arm fitting: a joint line round the shoulder, bolted from inside; a small brass plate edge at the waist
    for N, s, _, sg in skel.SIDES:
        a, b = B[N + 'UpperArm'][1], B[N + 'LowerArm'][1]
        d = (b - a) / np.linalg.norm(b - a)
        d = d * .8 + np.array((sg * .35, 0, .10))
        d /= np.linalg.norm(d)
        q = P - (a + d * .012 * k)
        near = np.linalg.norm(q, axis=1) < .085 * k
        groove(T, np.where(near, q @ d, 1), .0007, .0009, .8)
    # stamp of the maker above the waist seam, at the back
    if stamp:
        m = text_mask(['MERRYFIELD DISPLAY', stamp], 256, 90, sizes=[.45, .55])
        z0 = S['waist'][0][2] + .035 * k
        u, v = (-P[:, 0] + .034 * k) / (.068 * k), (P[:, 2] - z0) / (.024 * k)
        i = np.nonzero((u > 0) & (u < 1) & (v > 0) & (v < 1) & (T.N[:, 1] > .3))[0]
        T.lay_at(i, hexc('#3f4a5c'), sample(m, u[i], v[i]) * .62 * smooth(.25, .6, n.fbm(P[i], 260, 2)))


def edge_map(T, R, kind):
    """where a display figure gets knocked: seams, finger tips, toes, heels, knees, hips, bust, nose"""
    P, B = T.P, R['B']
    k = R['P'][:sculpt.NV, 2].max() / 1.8
    w = np.full(len(P), .012)
    w[T.part == 2] = 2.2
    for key in ('neck', 'waist', 'Left', 'Right'):
        co, no = R['S'][key]
        no = np.asarray(no, float) / np.linalg.norm(no)
        q = P - co
        lim = .11 if key in ('Left', 'Right') else .3
        w += 1.6 * smooth(.012, .001, np.abs(q @ no)) * (np.linalg.norm(q, axis=1) < lim) * (T.part != 1)
    for N in ('Left', 'Right'):
        for f, _ in skel.FINGERS:
            w += 1.1 * smooth(.012 * k, .002, np.linalg.norm(P - B[N + f + 'Distal'][2], axis=1))
            w += .18 * smooth(.012 * k, .002, np.linalg.norm(P - B[N + f + 'Intermediate'][1], axis=1))
        w += .22 * smooth(.09 * k, 0, P[:, 2]) * (P[:, 2] < .12)
        w += .10 * smooth(.05 * k, 0, np.linalg.norm(P - B[N + 'LowerLeg'][1] - (0, -.06 * k, 0), axis=1))
        w += .12 * smooth(.04 * k, 0, np.linalg.norm(P - B[N + 'LowerArm'][1] - (0, .03 * k, 0), axis=1))
    return w
