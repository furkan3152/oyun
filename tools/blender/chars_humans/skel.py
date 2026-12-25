"""The one shared humanoid skeleton (T-pose rest, Blender axes: faces -Y, +X = character's LEFT) and the modelling pose
(M-pose: arms ~52 deg down). Garments are modelled and skinned in the M-pose and taken to the T-pose with the inverse of their own
skinning matrix, so posing the arms down reproduces the modelled shoulder exactly."""
import numpy as np
from sdf import rx, ry, rz, smoothstep, A, F, norm, unit

def make(scale=1.0, head_scale=1.10):
    """returns ordered dict name -> (parent, head, tail). scale is applied to everything (children)."""
    B = {}
    def b(n, p, h, t): B[n] = (p, np.array(h, float) * scale, np.array(t, float) * scale)
    b('Root', None, (0, 0, 0), (0, 0, .15))
    b('Hips', 'Root', (0, .005, .90), (0, .005, .985)); b('Spine', 'Hips', (0, .005, .985), (0, .008, 1.085))
    b('Chest', 'Spine', (0, .008, 1.085), (0, .012, 1.195)); b('UpperChest', 'Chest', (0, .012, 1.195), (0, .020, 1.365))
    b('Neck', 'UpperChest', (0, .020, 1.365), (0, .010, 1.445)); b('Head', 'Neck', (0, .010, 1.445), (0, .010, 1.70))
    b('Jaw', 'Head', (0, .005, 1.54), (0, -.080, 1.45))
    for s, n in ((1, 'Left'), (-1, 'Right')):
        def m(x, y, z): return (s * x, y, z)
        b(n + 'Eye', 'Head', m(.0445, -.065, 1.56), m(.0445, -.105, 1.56))
        z = 1.305
        b(n + 'Shoulder', 'UpperChest', m(.028, .010, 1.315), m(.150, .014, z)); b(n + 'UpperArm', n + 'Shoulder', m(.150, .014, z), m(.385, .014, z))
        b(n + 'LowerArm', n + 'UpperArm', m(.385, .014, z), m(.600, .014, z)); b(n + 'Hand', n + 'LowerArm', m(.600, .014, z), m(.690, .014, z))
        for f, (y, x0, L) in dict(Index=(-.0300, .092, (.038, .029, .026)), Middle=(.0010, .096, (.041, .031, .027)), Ring=(.0310, .090, (.037, .028, .025))).items():
            x = .600 + x0; p = n + 'Hand'; yy = .014 + y; dy = {'Index': -.06, 'Middle': 0, 'Ring': .06}[f]
            for j, l in zip(('Proximal', 'Intermediate', 'Distal'), L):
                q = (x + l * np.cos(dy), yy + l * np.sin(dy)); b(n + f + j, p, m(x, yy, z), m(q[0], q[1], z)); p = n + f + j; x, yy = q
        d = np.array([.70, -.66, -.28]); d /= np.linalg.norm(d); q = np.array([.618, .014 - .030, z - .008]); p = n + 'Hand'
        for j, l in zip(('Proximal', 'Intermediate', 'Distal'), (.040, .033, .028)):
            e = q + d * l; b(n + 'Thumb' + j, p, m(*q), m(*e)); p = n + 'Thumb' + j; q = e
        b('Prop' + n[0], n + 'Hand', m(.672, .014, z - .030), m(.672, .014, z - .080))
        b(n + 'UpperLeg', 'Hips', m(.082, .005, .855), m(.084, .000, .470)); b(n + 'LowerLeg', n + 'UpperLeg', m(.084, .000, .470), m(.086, .018, .095))
        b(n + 'Foot', n + 'LowerLeg', m(.086, .018, .095), m(.092, -.105, .030)); b(n + 'Toes', n + 'Foot', m(.092, -.105, .030), m(.094, -.185, .030))
    b('PropHead', 'Head', (0, .010, 1.70), (0, .010, 1.76)); b('PropBack', 'UpperChest', (0, .12, 1.22), (0, .20, 1.22))
    if head_scale != 1:
        o = B['Head'][1].copy()
        for n in ('Head', 'Jaw', 'LeftEye', 'RightEye', 'PropHead'):
            p, h, t = B[n]; B[n] = (p, o + (h - o) * head_scale, o + (t - o) * head_scale)
    return B

ARM = 52.0
def mpose(B):
    "4x4 matrices (T-rest world -> M-pose world) per bone"
    M = {}
    for n, (p, h, t) in B.items():
        L = np.eye(3); s = 1 if n.startswith('Left') else -1
        if n.endswith('UpperArm'): L = ry(s * ARM)
        elif n.endswith('LowerArm'): L = ry(s * 5) @ rz(-s * 14)
        P = M[p] if p else np.eye(4); X = np.eye(4); X[:3, :3] = L; X[:3, 3] = h - L @ h; M[n] = P @ X
    return M
def pt(M, B, n, end=1):
    v = B[n][end]; return (M[n] @ np.append(v, 1))[:3]

class Weights:
    "analytic skinning in M-pose. all methods: p(N,3) -> dict bone -> weight array"
    def __init__(s, B, M): s.B, s.M = B, M; s.sc = B['Hips'][1][2] / .90
    def j(s, n, e=1): return pt(s.M, s.B, n, e)
    def body(s, p, arm_r=.070, leg_soft=.055, arms=True, legs=True, skirt=0.0, head=True, legk=1.0):
        k = s.sc; z = p[:, 2]; W = {}
        rest = np.ones(len(p), F)
        if arms:
            for sd, n in ((1, 'Left'), (-1, 'Right')):
                S, E, H = s.j(n + 'UpperArm'), s.j(n + 'LowerArm'), s.j(n + 'Hand'); a = (E - S) / np.linalg.norm(E - S); b = (H - E) / np.linalg.norm(H - E)
                q = p - A(S); t = q @ A(a); perp = norm(q - t[:, None] * A(a)); side = smoothstep(.02 * k, .07 * k, sd * p[:, 0])
                nd = unit(np.array([-sd, 0, 0]) - a * (a @ np.array([-sd, 0, 0]))); si = q @ A(nd)      # towards the torso
                w = smoothstep(-.050 * k, .050 * k, t) * smoothstep((arm_r + .006) * k, (arm_r - .026) * k, si - .18 * np.maximum(t - .12 * k, 0)) * side
                w = np.maximum(w, smoothstep(.17 * k, .24 * k, t) * smoothstep(.17 * k, .11 * k, perp) * side)
                bi = (a + b); bi /= np.linalg.norm(bi); e = (p - A(E)) @ A(bi); lo = smoothstep(-.040 * k, .040 * k, e)
                h = smoothstep(-.012 * k, .020 * k, (p - A(H)) @ A(b))
                W[n + 'UpperArm'] = w * (1 - lo); W[n + 'LowerArm'] = w * lo * (1 - h); W[n + 'Hand'] = w * lo * h; rest = rest - w
        if legs:
            wl = smoothstep(-.012 * k, .012 * k, p[:, 0])
            up = smoothstep(s.j('LeftUpperLeg')[2] + (.045 + .02) * k, s.j('LeftUpperLeg')[2] - .055 * k, z) * (z < 1.05 * k)
            up = up * legk
            if skirt: up = up * (1 - skirt * smoothstep(.10 * k, 0, np.abs(p[:, 0])) * .6); wl = smoothstep(-.07 * k, .07 * k, p[:, 0])
            for w1, n in ((wl, 'Left'), (1 - wl, 'Right')):
                w = up * w1 * rest; K, An = s.j(n + 'LowerLeg'), s.j(n + 'Foot'); lo = smoothstep(K[2] + leg_soft * k, K[2] - leg_soft * k, z)
                if skirt: lo = lo * (1 - .7 * skirt)
                W[n + 'UpperLeg'] = w * (1 - lo); W[n + 'LowerLeg'] = w * lo
            rest = rest * (1 - up)
        cuts = [('Hips', None), ('Spine', s.j('Spine')[2]), ('Chest', s.j('Chest')[2]), ('UpperChest', s.j('UpperChest')[2])]
        if head: cuts += [('Neck', s.j('Neck')[2] + .012 * k), ('Head', s.j('Head')[2])]
        up = np.ones(len(p), F); acc = []
        for i, (n, c) in enumerate(cuts):
            w = np.ones(len(p), F) if c is None else smoothstep(c - .042 * k, c + .042 * k, z); acc.append(w)
        for i, (n, c) in enumerate(cuts):
            nx = acc[i + 1] if i + 1 < len(acc) else 0
            W[n] = W.get(n, 0) + rest * np.clip(acc[i] - nx, 0, 1)
        # clavicle share
        for sd, n in ((1, 'Left'), (-1, 'Right')):
            sh = smoothstep(.045 * k, .135 * k, sd * p[:, 0]) * smoothstep(1.17 * k, 1.27 * k, z) * .75; t = W['UpperChest'] * sh; W[n + 'Shoulder'] = t; W['UpperChest'] = W['UpperChest'] - t
        return W
    def rigid(s, bone): return lambda p: {bone: np.ones(len(p), F)}
    def foot(s, p):
        W = {}; k = s.sc
        for sd, n in ((1, 'Left'), (-1, 'Right')):
            m = (sd * p[:, 0] > 0).astype(F); t = smoothstep(-.085 * k, -.125 * k, p[:, 1]); a = smoothstep(.115 * k, .175 * k, p[:, 2])
            W[n + 'Foot'] = m * (1 - t) * (1 - a); W[n + 'Toes'] = m * t * (1 - a); W[n + 'LowerLeg'] = m * a
        return W
    def hand(s, p):
        k = s.sc; W = {}
        for sd, n in ((1, 'Left'), (-1, 'Right')):
            m = sd * p[:, 0] > 0
            if not m.any(): continue
            q = p[m]; H = s.j(n + 'Hand'); b = s.j(n + 'MiddleProximal') - H; b /= np.linalg.norm(b)
            ds = []; tags = []
            for f in ('Thumb', 'Index', 'Middle', 'Ring'):
                c = [s.j(n + f + 'Proximal'), s.j(n + f + 'Intermediate'), s.j(n + f + 'Distal'), s.j(n + f + 'Distal', 2)]
                best = np.full(len(q), 9., F)
                for i in range(3):
                    a_, b_ = A(c[i]), A(c[i + 1]); ab = b_ - a_; h = np.clip((q - a_) @ ab / (ab @ ab), 0, 1); best = np.minimum(best, norm(q - a_ - h[:, None] * ab))
                ds.append(best); tags.append((f, c))
            ds = np.stack(ds); near = ds.argmin(0); hand = np.ones(len(q), F); w = {}
            for i, (f, c) in enumerate(tags):
                mm = near == i; r = 1.0
                pr = []
                for a_, b_ in zip(c[:3], c[1:]):
                    d = A((b_ - a_) / np.linalg.norm(b_ - a_)); pr.append(smoothstep(-.009 * k, .009 * k, (q - A(a_)) @ d))
                if f == 'Thumb': pr[0] = pr[0] * smoothstep(.034 * k, .020 * k, ds[i])
                a0, a1, a2 = pr[0] * mm, pr[0] * pr[1] * mm, pr[0] * pr[1] * pr[2] * mm
                w[n + f + 'Proximal'] = a0 - a1; w[n + f + 'Intermediate'] = a1 - a2; w[n + f + 'Distal'] = a2; hand = hand - a0
            fo = smoothstep(.010 * k, -.022 * k, (q - A(H)) @ A(b)); w[n + 'Hand'] = hand * (1 - fo); w[n + 'LowerArm'] = hand * fo
            for a_, v in w.items():
                x = np.zeros(len(p), F); x[m] = v; W[a_] = W.get(a_, 0) + x
        return W
def top4(W, names):
    X = np.stack([np.asarray(W[n], F) if n in W else 0 * next(iter(W.values())) for n in names], 1); X = np.clip(X, 0, 1)
    o = np.sort(X, 1)[:, -4][:, None]; X = np.where(X >= o, X, 0); X[X < .004] = 0
    return X / (X.sum(1, keepdims=True) + 1e-9)
def matrices(B, M, X, names):
    G = np.stack([M[n] for n in names]); return np.einsum('ij,jkl->ikl', X, G)
