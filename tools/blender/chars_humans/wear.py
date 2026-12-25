"""Garments, hands, shoes, hair and props as SDF parts (M-pose world space). All builders take a Ctx."""
from sdf import *
import skel
from pipeline import Part
from face import Head, O

def hexc(h): h = h.lstrip('#'); return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))
def flatc(c):
    c = A(c); return lambda p, n: np.tile(c, (len(p), 1))
def blend(c, col, a): return c + (A(col) - c) * np.clip(a, 0, 1)[:, None].astype(F)
def fold(n): return (1 - np.abs(n)) ** 2.2 * 1.25 - .45

class Ctx:
    def __init__(s, sc=1.0, headsc=1.10, girth=1.0, body=None):
        s.sc, s.hs = sc, headsc; s.B = skel.make(sc, headsc); s.M = skel.mpose(s.B); s.W = skel.Weights(s.B, s.M); s.g = girth
        s.S, s.E, s.H, s.K = [s.W.j('Left' + n).astype(F) for n in ('UpperArm', 'LowerArm', 'Hand', 'LowerArm')]
        s.a = A(unit(s.E - s.S)); s.b = A(unit(s.H - s.E)); s.L1 = float(np.linalg.norm(s.E - s.S)); s.L2 = float(np.linalg.norm(s.H - s.E))
        s.parts = []; s.Oh = s.B['Head'][1] + np.array([0, -.010, .115]) * headsc * sc       # head-space origin
        s.body_kw = body or {}
    def arm(s, p):
        "(arclength from shoulder joint, angle around limb, distance to axis, side) on |x|"
        sd = np.where(p[:, 0] < 0, F(-1), F(1)); q = p.copy(); q[:, 0] *= sd
        t1 = np.minimum((q - s.S) @ s.a, s.L1); t2 = np.maximum((q - s.E) @ s.b, 0); x1 = q - s.S - t1[:, None] * s.a; x2 = q - s.E - t2[:, None] * s.b
        d1, d2 = norm(x1), norm(x2); m = d2 < d1; x = np.where(m[:, None], x2, x1); t = np.where(m, s.L1 + t2, t1); d = np.minimum(d1, d2)
        u = A(unit(np.cross(s.a, [0, 1, 0]))); return t, np.arctan2(x @ u, x[:, 1]), d, sd
    def leg(s, p):
        sd = np.where(p[:, 0] < 0, F(-1), F(1)); ax = np.abs(p[:, 0]); return p[:, 2], np.arctan2(p[:, 1], ax - .085 * s.sc), sd
    def armfolds(s, amp=.0035, elbow=1.0, cuff=.8, base=.22, fr=27, seed=0, end=None):
        L = end or (s.L1 + s.L2)
        def f(p):
            t, th, d, sd = s.arm(p); k = 1 / s.sc; t = t * k
            q = np.stack([t * fr + 1.1 * np.sin(th + 1) + sd * 7.3, np.cos(th) * 1.25, np.sin(th) * 1.25], 1)
            m = base + elbow * bump(t, s.L1 * k, .055) + cuff * bump(t, L * k - .03, .045); m = m * smoothstep(.0, .06, t) * smoothstep(.11, .09, d * k)
            return amp * s.sc * m * fold(noise(q, 1.0, 11 + seed)) + amp * .35 * s.sc * m * noise(q, 2.3, 17 + seed)
        return f
    def torsofolds(s, amp=.003, zc=(.86, 1.0), w=.06, fr=(6, 6, 26), seed=0, armpit=.5):
        def f(p):
            q = p / s.sc; wz = q[:, 2] + .035 * np.sin(q[:, 0] * 14 + 2) + .02 * noise(q, 7, 3 + seed)
            m = sum(bump(q[:, 2], z, w) for z in zc) * smoothstep(.27, .20, np.abs(q[:, 0]))
            r = fold(noise(np.stack([q[:, 0] * fr[0], q[:, 1] * fr[1], wz * fr[2]], 1), 1.0, 23 + seed))
            # drag lines from the armpits
            ax = np.abs(q[:, 0]); ap = np.exp(-((ax - .145) / .05) ** 2 - ((q[:, 2] - 1.19) / .06) ** 2) * armpit
            r2 = fold(noise(np.stack([(ax * .75 + q[:, 2] * .66) * 34, q[:, 1] * 5, (ax - q[:, 2]) * 4], 1), 1.0, 31 + seed))
            return amp * s.sc * (m * r + ap * r2)
        return f
    def legfolds(s, amp=.0035, knee=.8, ankle=1.2, hip=.5, seed=0):
        def f(p):
            z, th, sd = s.leg(p / s.sc if s.sc != 1 else p); m = knee * bump(z, .47, .06) + ankle * bump(z, .16, .06) + hip * bump(z, .80, .05) + .12
            q = np.stack([z * 30 + 1.0 * np.sin(th * 1 + 1.5) + sd * 5.1, np.cos(th) * 1.3, np.sin(th) * 1.3], 1)
            return amp * s.sc * m * fold(noise(q, 1.0, 41 + seed))
        return f
def displaced(f, h): return lambda p: f(p) - h(p)
def seam(d, w=.0013, depth=.0011): return -depth * np.exp(-(d / w) ** 2)
def stitch(d, along, off=.0045, w=.0008, period=.0052):
    return .0005 * np.exp(-((np.abs(d) - off) / w) ** 2) * smoothstep(-.3, .3, np.sin(along * 2 * np.pi / period))
def ribs(x, period): return .0011 * np.sin(x * 2 * np.pi / period)

# ------------------------------------------------------------ hands
def hands(c, skin=(.86, .60, .47), blush=(.86, .36, .30), tris=5200, scale=1.0, nails=None, gloves=None, cell=.0030, atlas='head', mat='skin', obj='Body', hide=(), arm_len=.10, density=1.0, k=1.0):
    s = c.sc; M = c.M['LeftHand']; R = M[:3, :3]; J = lambda n, e=1: c.W.j('Left' + n, e)
    def T(x, y, z): return (M @ np.array([x * s, y * s, z * s, 1]))[:3]
    g = scale * s; fs = []
    palm = box(T(.647, .016, 1.306), (.047 * g, .046 * g, .0165 * g), .0155 * g, R)
    palm = union(palm, ellipsoid(T(.632, -.014, 1.296), (.030 * g, .020 * g, .016 * g), R @ rz(-30)), k=.012 * g)
    palm = union(palm, ellipsoid(T(.640, .044, 1.300), (.036 * g, .015 * g, .015 * g), R), k=.010 * g)
    fd = []
    for f, r in (('Index', .0142), ('Middle', .0147), ('Ring', .0138)):
        a, b, d, e = J(f + 'Proximal'), J(f + 'Intermediate'), J(f + 'Distal'), J(f + 'Distal', 2); u = unit(b - a)
        fd.append(tube([a - u * .012 * s, a + u * .004, b, d, e - unit(e - d) * .010 * g], np.array([1.02, 1.0, 1.02, .98, .92]) * r * g))
    fing = union(*fd, k=.0022 * g); th = [J('ThumbProximal'), J('ThumbIntermediate'), J('ThumbDistal'), J('ThumbDistal', 2)]
    tb = tube([th[0], th[1], th[2], th[3] - unit(th[3] - th[2]) * .011 * g], np.array([.0175, .0158, .0158, .0142]) * g)
    f = union(union(palm, fing, k=.011 * g), tb, k=.016 * g)
    wr = tube([T(.600 - arm_len, .014, 1.305), T(.598, .014, 1.305), T(.625, .015, 1.305)], np.array([.030, .0255, .029]) * g); f = union(f, wr, k=.016 * g); F1 = mirror(f)
    nc = []
    up = A(R[:, 2]); tips = []
    for fn, r in (('Index', .0142), ('Middle', .0147), ('Ring', .0138), ('Thumb', .0158)):
        d, e = J(fn + 'Distal'), J(fn + 'Distal', 2); ax = unit(e - d); nn = up if fn != 'Thumb' else A(unit(np.cross(ax, np.cross(up, ax)) * .8 + 0 * ax - .0 * up)); 
        if fn == 'Thumb': nn = A(unit(R @ np.array([.35, -.45, .82])))
        cc = e - ax * .0105 * g + np.array(nn) * r * g * .82; Rn = np.stack([ax, np.cross(nn, ax), nn], 1); tips.append(ellipsoid(cc, (.0085 * g, .0075 * g, .0055 * g), Rn))
    nail = mirror(union(*tips))
    def disp(p):
        d = nail(p); q = p.copy(); return -.0007 * smoothstep(.0012, -.0004, d) * smoothstep(-.0035, -.001, d) * 0 - .0010 * np.exp(-((d - .0002) / .0007) ** 2)
    kn = [J(n + j) for n in ('Index', 'Middle', 'Ring') for j in ('Proximal', 'Intermediate', 'Distal')]
    def col(p, n):
        q = p.copy(); q[:, 0] = np.abs(q[:, 0])
        if gloves is not None: return np.tile(A(gloves), (len(p), 1))
        r = np.tile(A(skin), (len(p), 1)); a = 0
        for e in [J(x + 'Distal', 2) for x in ('Index', 'Middle', 'Ring', 'Thumb')]: a = np.maximum(a, np.exp(-(norm(q - A(e)) / (.018 * g)) ** 2))
        for x in kn: a = np.maximum(a, .7 * np.exp(-(norm(q - A(x) - up * .012) / (.011 * g)) ** 2))
        r = blend(r, blush, .36 * a * k); m = smoothstep(.0008, -.0008, nail(p)); r = blend(r, nails or tuple(np.clip(A(skin) * 1.06 + A((.05, .03, .04)), 0, 1)), m * .9)
        return r * (1 + .02 * fbm(p, 60, 2, 9))[:, None]
    lo = np.minimum(T(.50, 0, 1.2), T(.8, 0, 1.4)) - .08; H = c.H; ext = .30 * s
    lo = np.array([-H[0] - .20 * s, H[1] - .16 * s, H[2] - .24 * s]); hi = np.array([H[0] + .20 * s, H[1] + .12 * s, H[2] + .12 * s])
    def uv(q, n): return (n @ up > 0).astype(int) if False else (np.where(q[:, 0] < 0, n * A([-1, 1, 1]) @ up, n @ up) > 0).astype(int)
    c.hand_sdf = F1
    c.parts.append(Part('hands', F1, lo, hi, cell * s ** .5, tris, col, c.W.hand, smooth=lambda p, n: .42 + .35 * smoothstep(.0005, -.0005, nail(p)), disp=disp, atlas=atlas, mat=mat, obj=obj, uv=uv, hide=hide, density=density))

# ------------------------------------------------------------ head bundle
def head(c, H, objn='Head', atlas='head', mats=('skin', 'skin', 'hair'), tris=11000, cell=.0024, hide=(), simple=False, dens=1.55, neckcut=-.29):
    s = c.hs * c.sc; Oh = c.Oh; k = H.k
    def wrap(f): return lambda p: f(p / F(s)) * F(s)
    def rig(p, kind, **a): return H.rig((p / F(s)).astype(F), kind, **a) * F(s)
    def wc(f): return lambda p, n: f(p / F(s))
    base = c.W; 
    def wt(p):
        W = base.body(p, arms=False, legs=False); return W
    hb = base.rigid('Head'); kw = dict(origin=Oh, rig=rig, atlas=atlas, obj=objn)
    def foc(p):
        q = p / s; m = np.exp(-(np.maximum(norm((q - A((0, H.ys, k['mz']))) * A((.8, .9, 1.2))) - .030, 0) / .014) ** 2)
        r = np.minimum(norm(q - A(H.E)), norm(q - A(H.E * [-1, 1, 1]))); m = np.maximum(m, np.exp(-(np.maximum(r - H.R - .004, 0) / .010) ** 2)); return .15 + .85 * m
    def uv(q, n):
        q = q / F(s); a = (q[:, 1] > .005).astype(int); r = np.minimum(norm(q - A(H.E)), norm(q - A(H.E * [-1, 1, 1])))
        a[(r < H.R + .0012)] = 2; ins = (H.cavity(q.astype(F)) < .0012) & (q[:, 1] > H.ys + .012); a[ins] = 3; return a
    def mask(p):
        q = p / F(s); r = np.minimum(norm(q - A(H.E)), norm(q - A(H.E * [-1, 1, 1]))); return ~((r < H.R + .0011) & (q[:, 1] > H.E[1] - H.R * .52))
    skf = wrap(H.skin)
    def sdisp(p):
        q = p / F(s); r, el, az, _ = H.sph(q); d = 0
        d = d - .0009 * np.exp(-((el - 60) / 3.5) ** 2) * smoothstep(H.R + .012, H.R + .004, r) * (np.abs(az) < 60) * smoothstep(70, 45, np.abs(az))
        dl = H.lips(q); d = d + .00022 * np.sin(q[:, 0] * 2 * np.pi / .0021 + 2 * noise(q, 200, 2)) * smoothstep(.0002, -.0012, dl)
        if k['wrinkle']:
            ax = np.abs(q[:, 0]); d = d - k['wrinkle'] * .0011 * np.exp(-((ax - .052 + .30 * (q[:, 2] + .055)) / .0022) ** 2) * smoothstep(-.092, -.075, q[:, 2]) * smoothstep(-.030, -.045, q[:, 2]) * (q[:, 1] < -.05)
            d = d - k['wrinkle'] * .0007 * sum(np.exp(-((q[:, 2] - z0 - .003 * np.sin(q[:, 0] * 45)) / .0014) ** 2) for z0 in (.066, .076, .086)) * smoothstep(.055, .03, ax) * (q[:, 1] < 0)
        return d * s
    smoothf = wc(lambda q: .40 + .22 * smoothstep(.001, -.001, H.lips(q)) + .10 * np.exp(-(norm(q - A(H.nose_tip)) / .02) ** 2) + .25 * smoothstep(.001, -.002, H.cavity(q)) * (q[:, 1] > H.ys + .008))
    lo, hi = np.array([-.15, -.165, neckcut - .02]) * s, np.array([.15, .17, .18]) * s
    c.parts.append(Part('face', skf, lo, hi, cell * s ** .5, tris, wc(H.color), wt, smooth=smoothf, disp=sdisp, mat=mats[0], uv=uv, rigk='skin', focus=foc, hide=hide, density=dens, eps=4e-4, mask=mask, **kw))
    # eyeballs: only the front cap
    Er, R = H.E * s, H.R * s
    ball = mirror(sphere(Er, R)); m = Er
    def ecol(p, n): q = p.copy(); sx = np.where(q[:, 0] < 0, -1, 1); q = q - A(Er) * np.stack([sx, 0 * sx + 1, 0 * sx + 1], 1); return H.eye_color((q / F(s)).astype(F))
    c.parts.append(Part('eyes', ball, -np.abs(m) - R * 1.2 + [0, 0, 0], np.array([m[0], m[1], m[2]]) + R * 1.2, .0030 * s, 1100 if not simple else 500, ecol, lambda p: dict(LeftEye=(p[:, 0] > 0).astype(F), RightEye=(p[:, 0] <= 0).astype(F)), smooth=.93, mat=mats[1], rigk='eye', density=1.7, ao=.5, mask=lambda p: p[:, 1] < Er[1] - R * .30, uv=lambda q, n: (q[:, 0] > 0).astype(int), **kw))
    hc = k['hair']
    if k.get('brows', True):
        bf = wrap(H.brow_sdf()); c.parts.append(Part('brows', bf, np.array([-.1, -.16, .0]) * s, np.array([.1, 0, .12]) * s, .0018 * s, 700 if not simple else 260, lambda p, n: np.tile(A(k.get('browc') or hc), (len(p), 1)) * (1 + .18 * noise(p * A([1, 1, .3]), 260, 4))[:, None], hb, smooth=.32,
            disp=lambda p: .0005 * np.sin((np.abs(p[:, 0]) + p[:, 2] * .8) * 2 * np.pi / .0032 + 2 * noise(p, 90, 1)), mat=mats[2], rigk='brow', uv='fb', **kw))
    if k['lash']:
        lf = wrap(H.lash_sdf()); c.parts.append(Part('lashes', lf, np.array([-.1, -.16, -.05]) * s, np.array([.1, 0, .06]) * s, .0011 * s, 900, flatc((.045, .03, .035)), hb, smooth=.35, mat=mats[2], rigk='lash', uv='smart', **kw))
    if not simple:
        w = k['mw']
        def tcol(p, n):
            x = p[:, 0] / s; g = np.abs(np.mod(x + .0045, .009) - .0045); c0 = np.tile(A(k.get('teeth', (.94, .92, .85))), (len(p), 1)); return blend(c0, (.62, .50, .42), .55 * np.exp(-(g / .0005) ** 2))
        for nm, up in (('teeth_up', True), ('teeth_low', False)):
            c.parts.append(Part(nm, wrap(H.teeth_sdf(up)), np.array([-w * 1.4, -.14, k['mz'] - .03]) * s, np.array([w * 1.4, .0, k['mz'] + .03]) * s, .0019 * s, 500, tcol, hb, smooth=.75, mat=mats[0], rigk=nm, uv='fb', density=.9, **kw))
        c.parts.append(Part('tongue', wrap(H.tongue_sdf()), np.array([-.06, -.15, k['mz'] - .04]) * s, np.array([.06, .03, k['mz'] + .02]) * s, .0025 * s, 320, flatc((.74, .30, .30)), hb, smooth=.6, mat=mats[0], rigk='tongue', uv='fb', density=.8, **kw))

# ------------------------------------------------------------ hair
class Hair:
    "clumps in (az, el, lift) coordinates over the cranium. az 0 front, +90 = character's left, el from cranium centre"
    def __init__(s, H, seed=1):
        s.H = H; s.c, s.r = [np.array(x, float) for x in H.k['cran']]; s.g = np.random.default_rng(seed); s.cl = []
    def P(s, az, el, lift=0.0):
        a, e = np.radians(az), np.radians(el); d = np.array([np.cos(e) * np.sin(a), -np.cos(e) * np.cos(a), np.sin(e)]); return s.c + s.r * d * (1 + lift)
    def add(s, path, radii, sym=False):
        "path: list of (az, el, lift)"
        P = np.array([s.P(*q) for q in path]); s.cl.append(tube(P, radii, n=max(7, len(P) * 3)))
        if sym: Q = P * [-1, 1, 1]; s.cl.append(tube(Q, radii, n=max(7, len(P) * 3)))
    def raw(s, pts, radii, sym=False):
        P = np.array(pts, float); s.cl.append(tube(P, radii, n=max(7, len(P) * 3)))
        if sym: s.cl.append(tube(P * [-1, 1, 1], radii, n=max(7, len(P) * 3)))
    def cap(s, line, thick=.008, k=.006):
        "scalp shell above the hairline: line = [(az, el)...] for az 0..180, symmetric"
        L = np.array(line, float); f = ellipsoid(s.c, s.r + thick)
        def g(p):
            q = (p - A(s.c)) / A(s.r); az = np.degrees(np.arctan2(np.abs(q[:, 0]), -q[:, 1])); el = np.degrees(np.arctan2(q[:, 2], np.hypot(q[:, 0], q[:, 1])))
            d = (np.interp(az, L[:, 0], L[:, 1]) - el) * np.radians(1) * .115; return smax(f(p), d.astype(F), .008)
        s.capf = g; return g
    def sdf(s, k=.007, ck=.012):
        cl = s.cl; cap = getattr(s, 'capf', None)
        def f(p):
            d = cl[0](p) if cl else None
            for g in cl[1:]: d = smin(d, g(p), k)
            if cap is not None: d = cap(p) if d is None else smin(d, cap(p), ck)
            return d
        return f
def hairpart(c, H, hr, col, col2=None, k=.007, tris=7000, cell=.0032, groove=.0011, crown=(180, 62), strands=46, obj='Head', atlas='head', mat='hair', smooth=.48, hide=(), density=.8, flow=None, name='hair', custom=None, rig=True, ck=.012, weights=None):
    s = c.hs * c.sc; f0 = custom or hr.sdf(k, ck); f = lambda p: f0(p / F(s)) * F(s)
    cr = unit(hr.P(*crown) - hr.c); u = unit(np.cross(cr, [1, 0, 0])); w = np.cross(cr, u); cc = A(hr.c); col2 = col2 or tuple(np.clip(A(col) * 1.9 + .03, 0, 1))
    def st(p):
        if flow: return flow(p / F(s))
        q = (p / F(s) - cc) / A(hr.r); r = norm(q) + 1e-6; q = q / r[:, None]; a = np.arctan2(q @ A(u), q @ A(w)); e = np.arccos(np.clip(q @ A(cr), -1, 1)); return a, e
    def pat(p):
        a, e = st(p); q = np.stack([np.cos(a) * strands / 5, np.sin(a) * strands / 5, e * 1.1 + norm(p) * 6], 1); return noise(q, 1.0, 7) * .6 + noise(q * A([2.6, 2.6, 1]), 1.0, 8) * .4
    def disp(p): return groove * s * pat(p)
    def colf(p, n):
        t = pat(p); r = np.tile(A(col), (len(p), 1)); r = blend(r, col2, .42 * smoothstep(-.1, .75, t) + .18 * smoothstep(.0, 1, n[:, 2])); return r * (1 - .30 * smoothstep(-.1, -.7, t))[:, None]
    if rig: hide = tuple(hide) + (lambda p, g=H.outer, o=A(c.Oh): g((p - o) / F(s)) * F(s) + .003 * s,)      # the inside of the shell is never seen
    c.parts.append(Part(name, f, np.array([-.21, -.21, -.34]) * s, np.array([.21, .24, .27]) * s, cell * s ** .5, tris, colf, weights or c.W.rigid('Head'), smooth=smooth, disp=disp, atlas=atlas, mat=mat, obj=obj, uv='smart', origin=c.Oh, hide=hide, density=density))
    return f

# ------------------------------------------------------------ shoes
def sneakers(c, upper, sole=(.93, .92, .88), accent=(.75, .1, .1), lace=(.95, .95, .92), tris=5200, atlas='body', mat='cloth', hi=0.0, w=1.0, L=1.0, dens=1.0, obj='Body', hide=()):
    s = c.sc; X = .090
    def o(p): return p
    Rz = rz(6)
    def sc(v): return np.array(v) * s
    solef = union(box(sc((X, .012, .022)), sc((.046 * w, .075, .022)), .016 * s, Rz), ellipsoid(sc((X + .010, -.110, .020)), sc((.060 * w, .100 * L, .030)), Rz), k=.03 * s)
    solef = inter(solef, plane((0, 0, .001 * s), (0, 0, -1)), k=.004 * s); solef = inter(solef, plane((0, 0, .046 * s), (0, 0, 1)), k=.005 * s)
    up = union(ellipsoid(sc((X + .009, -.110, .040)), sc((.053 * w, .088 * L, .050)), Rz), ellipsoid(sc((X, .010, .060)), sc((.044 * w, .072, .066)), Rz), k=.045 * s)
    up = union(up, tube([sc((X, .000, .06)), sc((X - .002, .010, .125 + hi * .5)), sc((X - .002, .014, .145 + hi))], np.array([.040, .043, .046]) * s), k=.03 * s)
    up = inter(up, plane((0, 0, .035 * s), (0, 0, -1)), k=.004 * s)
    tong = ellipsoid(sc((X + .002, -.040, .098 + hi * .8)), sc((.025, .014, .042)), rx(38))
    laces = []
    for i in range(4):
        y = -.092 + i * .018; q = np.array([[X + .008 - .026, y + .004, .0], [X + .008, y - .003, 0], [X + .008 + .026, y + .004, 0]]) @ np.eye(3)
        P = []
        for v in q:
            z = np.linspace(.16, .03, 131); d = up((np.stack([np.full(131, v[0]), np.full(131, v[1]), z], 1) * s).astype(F)); j = np.argmax(d < 0); P.append(sc((v[0], v[1], z[j] + .002)))
        laces.append(tube(P, np.array([.0036, .0042, .0036]) * s))
    lac = union(*laces); toe = ellipsoid(sc((X + .012, -.165, .034)), sc((.050 * w, .048, .040)), Rz)
    toe = inter(offset(up, .0022 * s), toe, k=.003 * s)
    upp = union(up, toe, k=.002 * s); upp = union(upp, tong, k=.006 * s)
    allf = union(union(upp, solef, k=.002 * s), lac, k=.0015 * s); f = mirror(allf)
    ms, mt, ml, mg = mirror(solef), mirror(toe), mirror(lac), mirror(tong)
    def col(p, n):
        r = np.tile(A(upper), (len(p), 1)); r = blend(r, tuple(A(upper) * .86), smoothstep(.001, -.001, mg(p)) * .9); r = blend(r, sole, smoothstep(.0004, -.0006, mt(p))); so = smoothstep(.0004, -.0008, ms(p)); r = blend(r, sole, so)
        z = p[:, 2] / s; r = blend(r, accent, so * bump(z, .034, .0035) ** 2); r = blend(r, lace, smoothstep(.0006, -.0006, ml(p)))
        r = blend(r, (.35, .30, .26), .35 * smoothstep(.018, .0, z) * (.6 + .5 * noise(p, 60, 2))); return r
    def disp(p):
        z = p[:, 2] / s; so = ms(p) < .0005; y = p[:, 1] / s
        return np.where(so, .0010 * np.sin(np.arctan2(p[:, 0] / s - X, y + .05) * 60) * smoothstep(.014, .008, z), seam(y + .012 + .25 * (z - .06), .0011, .0009) + seam(y - .052, .0011, .0008) + .0002 * noise(p, 700, 2)) * s
    c.parts.append(Part('shoes', f, sc((-.18, -.24, -.005)), sc((.18, .11, .20 + hi)), .0042 * s, tris, col, c.W.foot, smooth=lambda p, n: .30 + .18 * (ms(p) < 0), disp=disp, atlas=atlas, mat=mat, obj=obj, uv='smart', hide=hide, density=dens)); c.shoe_sdf = f; return f

# ------------------------------------------------------------ trousers
def trousers(c, col, kind='jeans', hip=(.146, .112), thigh=.080, knee=.064, ankle=.060, top=.955, bot=.075, tris=5200, amp=.0035, mat='cloth', belt=None, cuff=0.0, atlas='body', colf=None, smooth=.25, hide=(), dens=1.0, obj='Body', belly=0.0):
    s = c.sc; hx, hy = hip
    hips = loft(np.array([.775, .83, .90, top + .03]) * s, np.array([hx * .80, hx * .98, hx, hx * .95]) * s, np.array([hy * .82, hy * 1.02, hy, hy * .94 + belly]) * s, cys=np.array([.010, .012, .008, .005 - belly * .6]) * s, power=2.3, k=.02 * s)
    z1 = bot + .012
    leg = tube([(.074 * s, .008 * s, .86 * s), (.082 * s, .004 * s, .70 * s), (.085 * s, .000, .47 * s), (.087 * s, .014 * s, .25 * s), (.088 * s, .018 * s, z1 * s)], np.array([thigh * 1.0, thigh, knee, (knee + ankle) / 2, ankle]) * s, n=25)
    leg = inter(leg, plane((0, 0, bot * s), (0, 0, -1)), k=.010 * s)
    if cuff: leg = union(leg, inter(offset(leg, .0045 * s), plane((0, 0, (bot + cuff) * s), (0, 0, 1)), k=.004 * s), k=.001)
    leg = sub(leg, tube([(.088 * s, .018 * s, 0), (.088 * s, .018 * s, (bot + .02) * s)], np.array([1, 1.]) * (ankle - .008) * s), k=.004 * s)
    f = union(hips, mirror(leg), k=.030 * s); fl = c.legfolds(amp); f1 = displaced(f, fl)
    def disp(p):
        z = p[:, 2] / s; ax = np.abs(p[:, 0]) / s; y = p[:, 1] / s; out = smoothstep(.02, .06, ax - .06)
        d = fl(p * A([1, 1, 1])) * .22 + c.legfolds(amp * .5, seed=5)(p) * .5
        if kind == 'jeans':
            side = (y - .008) * (ax > .09); d = d + (seam(y - .008) + stitch(y - .008, z)) * (ax > .09) + (seam(ax - .012 - .3 * np.maximum(.76 - z, 0)) * (z < .76) * (z > .6)) * 0
            d = d + seam(z - bot - .022, .0010, .0008) + stitch(z - bot - .022, ax + y, .0) * 1.2
            fly = np.abs(p[:, 0]) / s; d = d + seam(p[:, 0] / s - .0, .0012, .001) * (z > .82) * (y < 0) + seam((ax - .058) - 1.1 * (.93 - z), .0012, .001) * (z > .86) * (y < .02) 
            pk = np.maximum(np.abs(ax - .066) - .036, np.abs(z - .85) - .040 - .012 * (1 - np.abs(ax - .066) / .036)); d = d + np.where(y > .03, .0012 * smoothstep(.001, -.001, pk) + stitch(pk + .004, ax + z, 0) * 1.2, 0)
        if kind == 'chino': d = d + .0016 * np.exp(-((ax - .084) / .0022) ** 2) * (z < .80) + seam((ax - .070) - .8 * (.93 - z), .0012, .001) * (z > .84) * (y < .03) + seam(p[:, 0] / s, .0012, .001) * (z > .82) * (y < 0)
        return d * s
    def cf(p, n):
        z = p[:, 2] / s; r = np.tile(A(col), (len(p), 1))
        if kind == 'jeans':
            wear = np.exp(-((z - .47) / .10) ** 2) * smoothstep(-.02, -.07, p[:, 1] / s) + .8 * np.exp(-((z - .72) / .12) ** 2) * smoothstep(-.03, -.08, p[:, 1] / s) + .45 * np.exp(-((z - .84) / .05) ** 2) * smoothstep(.06, .11, p[:, 1] / s)
            r = blend(r, tuple(np.clip(A(col) * 1.55 + .06, 0, 1)), .55 * wear * (.8 + .4 * fbm(p, 40, 3, 2))); r = r * (1 + .07 * noise(p * A([1, 1, .12]), 900, 3) + .05 * fbm(p, 120, 2, 8))[:, None]
            st = smoothstep(.0002, .0005, disp(p) - fl(p) * .22 - c.legfolds(amp * .5, seed=5)(p) * .5 * s) * 0; 
            r = blend(r, tuple(np.clip(A(col) * 1.4 + .05, 0, 1)), (z < bot + cuff) * (.8 if cuff else 0))
        else: r = r * (1 + .03 * fbm(p, 90, 3, 2))[:, None]
        if belt is not None: r = blend(r, belt, (np.abs(z - top + .022) < .014).astype(F))
        return r if colf is None else colf(p, n, r)
    if belt is not None:
        f1 = union(f1, inter(offset(hips, .0045 * s), box((0, 0, (top - .022) * s), (.3, .3, .014 * s), .004), k=.003), k=.001); hide = tuple(hide)
    c.parts.append(Part('trousers', f1, np.array([-.20, -.19, bot - .01]) * s, np.array([.20, .19, top + .04]) * s, .0062 * s, tris, cf, lambda p: c.W.body(p, arms=False), smooth=smooth, disp=disp, mat=mat, atlas=atlas, obj=obj, hide=hide, density=dens)); c.pants_sdf = f1; return f1

# ------------------------------------------------------------ tops
def top(c, name, col, prof, sleeve, z=(.80, 1.355), power=2.2, arm_end=None, cuff=None, neckhole=(.062, 1.365), folds=.0032, wr=None, disp=None, colf=None, extra=None, tris=9000, smooth=.22, mat='cloth', atlas='body', skirt=0.0, dens=1.0, hide=(), cell=.0058, armfold=(1.0, .8, .2), k=.040, recess=.012, tz=(.86, 1.0), arm_r=.070, shoulder=.108, obj='Body', metal=0.0, flare=None):
    """prof: list of (z, rx, ry, cy); sleeve: radii at (inner, shoulder, mid-upper, elbow, mid-lower, end)"""
    s = c.sc; pr = np.array(sorted(prof), float); body = loft(pr[:, 0] * s, pr[:, 1] * s, pr[:, 2] * s, cys=pr[:, 3] * s, power=power, k=.012 * s)
    S, E, H = c.S, c.E, c.H; end = arm_end if arm_end is not None else (c.L1 + c.L2) / s - .018
    def along(t): t = t * s; return S + c.a * t if t <= c.L1 else E + c.b * (t - c.L1)
    ts = np.linspace(0, end, 6); ts[0] = 0; rad = np.interp(np.linspace(0, 1, 6), np.linspace(0, 1, len(sleeve) - 1), sleeve[1:])
    pts = [np.array([shoulder * s, .012 * s, 1.292 * s])] + [along(t) for t in ts]; sl = tube(pts, np.r_[sleeve[0], rad] * s, n=25)
    e = along(end); sl = inter(sl, plane(e, c.b if end * s > c.L1 else c.a), k=.007 * s); sl = sub(sl, tube([along(end - .02), along(end + .03)], np.array([1, 1.]) * (rad[-1] - .007) * s), k=.003 * s)
    f = union(body, mirror(sl), k=k * s)
    if neckhole: f = sub(f, tube([(0, .004 * s, (neckhole[1] - .02) * s), (0, -.008 * s, (neckhole[1] + .06) * s)], np.array([neckhole[0], neckhole[0] * 1.15]) * s), k=.008 * s)
    if recess: f = sub(f, loft(np.array([z[0] - .05, z[0] + .022]) * s, np.array([1, 1.]) * (np.interp(z[0], pr[:, 0], pr[:, 1]) - recess) * s, np.array([1, 1.]) * (np.interp(z[0], pr[:, 0], pr[:, 2]) - recess) * s, cys=np.array([1, 1.]) * np.interp(z[0], pr[:, 0], pr[:, 3]) * s, power=power), k=.003 * s)
    c.torso_base = f; ff = c.armfolds(folds * 1.15, *armfold, end=end * s); tf = c.torsofolds(folds, zc=tz)
    big = (lambda p: ff(p) + tf(p)); f1 = displaced(f, big)
    if extra: f1 = extra(f1, f)
    ff2 = c.armfolds(folds * .32, *armfold, fr=52, seed=4, end=end * s); tf2 = c.torsofolds(folds * .32, zc=tz, fr=(10, 10, 42), seed=6)
    def dd(p):
        d = ff2(p) + tf2(p)
        if disp: d = d + disp(p) * s
        return d
    cf = colf or (lambda p, n: np.tile(A(col), (len(p), 1)) * (1 + .035 * fbm(p, 120, 3, 2))[:, None])
    for q in c.parts:
        if q.name in ('trousers', 'legs', 'skirt') and z[0] > .7: q.hide = tuple(q.hide) + (lambda p, g=f1: g(p) + .004,)
    H1 = c.H; x1 = max(abs(float(along(end)[0])) + .08 * s, (pr[:, 1].max() + .03) * s); lz = min(pr[:, 0].min(), 9) * s - .02
    c.parts.append(Part(name, f1, np.array([-x1, -.26 * s if skirt else -.20 * s, min(lz, 99)]), np.array([x1, .26 * s if skirt else .22 * s, 1.46 * s]), cell * s ** .7, tris, cf, wr or (lambda p: c.W.body(p, arm_r=arm_r, skirt=skirt, legk=1.0 if skirt else .5)), smooth=smooth, metal=metal, disp=dd, mat=mat, atlas=atlas, obj=obj, hide=hide, density=dens)); return f1
