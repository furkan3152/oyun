"""Procedural character animation: a clip is a function u(time s) -> Pose controls; IK + FK solve them on the shared skeleton.
Space: Blender world of the character (x = left, -y = forward, z = up), metres for the 1.76 m adult."""
import numpy as np, functools, mh, skel
from forge import unit
def smoothstep(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def _r(i, j, d): a = np.radians(d); m = np.eye(3); m[i, i] = m[j, j] = np.cos(a); m[i, j] = -np.sin(a); m[j, i] = np.sin(a); return m
rx, ry, rz = (lambda d: _r(1, 2, d)), (lambda d: _r(2, 0, d)), (lambda d: _r(0, 1, d))
FPS = 30
def _body():
    import cast; v = mh.morph(cast.DANNY_BODY); B, M, up = skel.make(v); return skel.export_bones(B)
B = _body(); NAMES = [n for n in B if not n.startswith('Prop')]
HEAD = {n: B[n][1] for n in B}
SIDES = (('L', 'Left', 1), ('R', 'Right', -1))
L1 = np.linalg.norm(HEAD['LeftLowerArm'] - HEAD['LeftUpperArm']); L2 = np.linalg.norm(HEAD['LeftHand'] - HEAD['LeftLowerArm'])
G1 = np.linalg.norm(HEAD['LeftLowerLeg'] - HEAD['LeftUpperLeg']); G2 = np.linalg.norm(HEAD['LeftFoot'] - HEAD['LeftLowerLeg'])
ANK = HEAD['LeftFoot'][2]
# clips were written for a 1.76 m figure with narrower shoulders and shorter limbs: targets are carried over joint by joint
SH = HEAD['LeftUpperArm'] - HEAD['UpperChest']; KA = (L1 + L2) / .45; KL = (G1 + G2) / .76; HIP0 = .90
def tgt(T, space):
    T = np.asarray(T, float)
    if space == 'chest': return np.array([T[0] * (1 + (KA - 1) * min(1, abs(T[0]) / .12)), T[1] * KA, (T[2] - .11) * KA + SH[2]])
    if space == 'head': return np.array([T[0] * .90, T[1] * .94, T[2] * .74 + .004])
    if space == 'hips': return T * [1.12, 1.10, 1.06]
    return T
def hipz(d): return d * (1 if d > -.12 else 1.) if d > -.05 else (HIP0 + d) + .035 - HEAD['Hips'][2] if d < -.18 else d + (HIP0 + .035 - HEAD['Hips'][2]) * (-d - .05) / .13
def euler(p=0, y=0, r=0):
    "pitch>0 bends forward/down, yaw>0 turns to the character's left, roll>0 leans to the character's left"
    return rz(y) @ rx(p) @ ry(r)
def frame(x, n):
    x = unit(x); z = unit(np.cross(x, n)) ; n = np.cross(z, x); return np.stack([x, n, z], 1)
def rotmap(a0, n0, a, n): return frame(a, n) @ frame(a0, n0).T
def slerp_part(R, t):
    from scipy.spatial.transform import Rotation as Q
    return Q.from_rotvec(Q.from_matrix(R).as_rotvec() * t).as_matrix()

class P(dict):
    """controls (all optional):
    hip=(x,y,z offset) hipr=(pitch,yaw,roll); spine/chest/neck/head=(p,y,r) degrees, distributed
    lh/rh = hand target (wrist) in 'space' lhs/rhs: 'chest' (default, relative to UpperChest joint, axes follow the chest), 'world', 'head', 'hips'
    lhr/rhr = (finger dir, palm normal) in the same space; lel/rel = elbow pole direction in the same space
    lf/rf = ankle position offset from its rest place (world), lfr/rfr = (pitch, yaw, roll) of the foot, toe = extra toe bend; lk/rk knee pole
    lc/rc = finger curl 0..1 or (thumb, index, middle, ring); lsp/rsp finger spread; lsh/rsh=(up, forward) clavicle"""
    __getattr__ = dict.get

def two_bone(S, T, a, b, pole, eps=.997):
    d = T - S; D = np.linalg.norm(d); D2 = min(D, (a + b) * eps); D2 = max(D2, abs(a - b) + .02); u = d / (D + 1e-9)
    ca = (a * a + D2 * D2 - b * b) / (2 * a * D2); ca = np.clip(ca, -1, 1); p = pole - u * (pole @ u); p = p / (np.linalg.norm(p) + 1e-9)
    K = S + u * a * ca + p * a * np.sqrt(1 - ca * ca); return K, S + u * D2

def solve(c):
    "controls -> {bone: 3x3 world rotation relative to T rest}, hips position"
    R = {}; pos = {}
    g = lambda k, d: np.array(c.get(k) if c.get(k) is not None else d, float)
    R['Root'] = np.eye(3); pos['Root'] = np.zeros(3)
    h_ = g('hip', (0, 0, 0)); H = HEAD['Hips'] + np.array([h_[0], h_[1], hipz(h_[2])]); R['Hips'] = euler(*g('hipr', (0, 0, 0))); pos['Hips'] = H
    sp, ch = g('spine', (0, 0, 0)), g('chest', (0, 0, 0)); ne, he = g('neck', (0, 0, 0)), g('head', (0, 0, 0))
    def child(n, p, L): R[n] = R[p] @ L; pos[n] = pos[p] + R[p] @ (HEAD[n] - HEAD[p])
    child('Spine', 'Hips', euler(*(sp * .5))); child('Chest', 'Spine', euler(*(sp * .5 + ch * .4))); child('UpperChest', 'Chest', euler(*(ch * .6)))
    if c.gaze is not None:            # keep the head level with the world: gaze=(pitch,yaw,roll) world
        W = euler(*g('gaze', (0, 0, 0))); rel = R['UpperChest'].T @ W; k = c.get('gazek', 1.0); rel = slerp_part(rel, k) @ euler(*ne)
        child('Neck', 'UpperChest', slerp_part(rel, .45)); child('Head', 'Neck', R['Neck'].T @ R['UpperChest'] @ rel @ euler(*he))
    else: child('Neck', 'UpperChest', euler(*ne)); child('Head', 'Neck', euler(*he))
    child('Jaw', 'Head', np.eye(3)); ey = g('eyes', (0, 0, 0))
    for _, n, s in SIDES: child(n + 'Eye', 'Head', euler(*ey))
    UC, PC = R['UpperChest'], pos['UpperChest'] + 0
    for k, n, s in SIDES:
        l = k.lower(); space = c.get(l + 'hs', 'chest')
        F_, O_ = dict(chest=(UC, pos['UpperChest']), world=(np.eye(3), np.zeros(3)), head=(R['Head'], pos['Head']), hips=(R['Hips'], pos['Hips']))[space]
        T = O_ + F_ @ tgt(g(l + 'h', (s * .225, -.03, -.305) if space == 'chest' else (s * .235, 0, .70)), space)
        fd, pn = c.get(l + 'hr') or ((s * .10, -.12, -1), (-s * 1, .05, 0)); fd, pn = F_ @ unit(fd), F_ @ unit(pn); el = F_ @ unit(c.get(l + 'el') or (s * .55, .8, -.35))
        # clavicle follows the hand
        S0 = PC + UC @ (HEAD[n + 'UpperArm'] - HEAD['UpperChest']); dloc = UC.T @ (T - S0); d1 = unit(dloc); ext = np.linalg.norm(dloc) / (L1 + L2)
        up, fw = g(l + 'sh', (0, 0)); up = up + 26 * np.clip(d1[2] + .25, 0, 1.25) * np.clip(ext * 1.4, 0, 1); fw = fw + 16 * np.clip(-d1[1], 0, 1) * np.clip(ext * 1.2, 0, 1) + 10 * np.clip(-s * d1[0], 0, 1)
        child(n + 'Shoulder', 'UpperChest', rz(-s * fw) @ ry(-s * up)); S = pos[n + 'Shoulder'] + R[n + 'Shoulder'] @ (HEAD[n + 'UpperArm'] - HEAD[n + 'Shoulder']); pos[n + 'UpperArm'] = S
        E, W_ = two_bone(S, T, L1, L2, el); a, b = unit(E - S), unit(W_ - E); nrm = np.cross(a, b)
        if np.linalg.norm(nrm) < 1e-4: nrm = np.cross(a, el)
        nrm = unit(nrm); a0 = np.array([s, 0, 0.]); n0 = np.cross(a0, [0, -1, 0])
        Ru = rotmap(a0, n0, a, nrm); Rf = rotmap(a0, n0, b, nrm); R[n + 'UpperArm'] = Ru; pos[n + 'LowerArm'] = S + a * L1
        # hand: fingers along fd, palm normal pn (rest: fingers +-x, palm -z)
        Rh = rotmap(a0, np.array([0, 0, -1.]), fd, pn)
        rel = Rf.T @ Rh; ang = twist(rel, a0); R[n + 'LowerArm'] = Rf @ axis_rot(a0, ang * .55); pos[n + 'Hand'] = pos[n + 'LowerArm'] + b * L2; R[n + 'Hand'] = Rh
        cu = c.get(l + 'c', .25); cu = (cu * .8, cu, cu, cu) if np.isscalar(cu) else cu; sp_ = c.get(l + 'sp', .15)
        for f, v, so in (('Index', cu[1], -1), ('Middle', cu[2], 0), ('Ring', cu[3], 1)):
            p = n + 'Hand'
            for j, m in (('Proximal', 74), ('Intermediate', 92), ('Distal', 62)):
                L = ry(s * m * v)
                if j == 'Proximal': L = L @ rz(-s * so * sp_ * -14 * -1)
                child(n + f + j, p, L); p = n + f + j
        t = cu[0]; p = n + 'Hand'
        for j, m in (('Proximal', 34), ('Intermediate', 46), ('Distal', 46)):
            child(n + 'Thumb' + j, p, axis_rot(unit([s * .35, .30, -.10]) if j == 'Proximal' else unit([s * .60, .62, 0.05]), 0) @ thumb(s, m * t)); p = n + 'Thumb' + j
    for k, n, s in SIDES:
        l = k.lower(); T = HEAD[n + 'Foot'] + g(l + 'f', (0, 0, 0)); fr = g(l + 'fr', (0, 0, 0)); S = H + R['Hips'] @ (HEAD[n + 'UpperLeg'] - HEAD['Hips'])
        Fr = rz(fr[1]) @ rx(fr[0]) @ ry(fr[2]); kp = np.array(c.get(l + 'k') or (Fr @ np.array([s * .10, -1, 0])), float)
        if c.get(l + 'fs') == 'hips': T = H + R['Hips'] @ (T - HEAD['Hips']); kp = R['Hips'] @ kp; Fr = R['Hips'] @ Fr
        K, A_ = two_bone(S, T, G1, G2, kp); a, b = unit(K - S), unit(A_ - K); nrm = unit(np.cross(a, b)) if np.linalg.norm(np.cross(a, b)) > 1e-4 else unit(np.cross(kp, a))
        r1, r2 = unit(HEAD[n + 'LowerLeg'] - HEAD[n + 'UpperLeg']), unit(HEAD[n + 'Foot'] - HEAD[n + 'LowerLeg']); n0 = unit(np.cross(np.array([0, -1., 0]), r1))
        if nrm @ np.cross(kp, a) < 0 : nrm = nrm
        R[n + 'UpperLeg'] = rotmap(r1, n0, a, nrm_fix(nrm, kp, a)); R[n + 'LowerLeg'] = rotmap(r2, n0, b, nrm_fix(nrm, kp, a)); pos[n + 'UpperLeg'] = S; R[n + 'Foot'] = Fr
        toe = c.get(l + 'toe', 0); R[n + 'Toes'] = Fr @ rx(-toe) if toe else Fr
    return R, H
def nrm_fix(n, kp, a):
    r = unit(np.cross(kp, a)); return n if n @ r >= 0 else -n
def thumb(s, deg):
    "flexion of the thumb towards the palm"
    ax = unit(np.array([-.28, -s * 0 - .30, .90]) * [1, 1, s]) if False else unit(np.array([.25, .35 * s, .90 * s])); return axis_rot(ax, np.radians(deg))
def axis_rot(ax, a):
    from scipy.spatial.transform import Rotation as Q
    return Q.from_rotvec(np.asarray(ax) * a).as_matrix()
def twist(R, ax):
    from scipy.spatial.transform import Rotation as Q
    q = Q.from_matrix(R).as_quat(); v = q[:3] @ ax; a = 2 * np.arctan2(v, q[3]); return (a + np.pi) % (2 * np.pi) - np.pi

# ---- timing helpers -------------------------------------------------------------------------------------
def sm(x): x = np.clip(x, 0, 1); return x * x * (3 - 2 * x)
def ease(t, a, b): return sm((t - a) / (b - a))
def pulse(t, a, b, c, d): return ease(t, a, b) * (1 - ease(t, c, d))
def lerp(a, b, k): return np.asarray(a, float) + (np.asarray(b, float) - np.asarray(a, float)) * k
def S(t, T, ph=0, h=1): return np.sin(2 * np.pi * (h * t / T + ph))
def C(t, T, ph=0, h=1): return np.cos(2 * np.pi * (h * t / T + ph))
def wob(t, T, seed=0, hs=(1, 2, 3)):
    "loopable organic noise, about -1..1"
    r = np.random.default_rng(seed); return sum(np.sin(2 * np.pi * (h * t / T + r.random())) * (.8 / h ** .6) for h in hs) / 1.5
def keys(t, ks, loop=None):
    """ks: [(time, value or tuple)], C1 cubic (monotone-ish) interpolation. loop=T makes it periodic"""
    T = np.array([k[0] for k in ks], float); V = np.array([k[1] for k in ks], float); V = V.reshape(len(T), -1)
    if loop: T = np.r_[T[-1] - loop, T, T[0] + loop]; V = np.vstack([V[-1], V, V[0]])
    if t <= T[0]: r = V[0]
    elif t >= T[-1]: r = V[-1]
    else:
        i = np.searchsorted(T, t, 'right') - 1; h = T[i + 1] - T[i]; u = (t - T[i]) / h
        def m(j):
            if T[j] - T[max(j - 1, 0)] <= 0 or T[min(j + 1, len(T) - 1)] - T[j] <= 0: return np.zeros(V.shape[1])
            if j == 0 or j == len(T) - 1: return np.zeros(V.shape[1])
            a, b = (V[j] - V[j - 1]) / (T[j] - T[j - 1]), (V[j + 1] - V[j]) / (T[j + 1] - T[j]); return np.where(a * b > 0, 2 * a * b / np.where(a + b == 0, 1, a + b), 0)
        r = V[i] * (1 + 2 * u) * (1 - u) ** 2 + m(i) * h * u * (1 - u) ** 2 + V[i + 1] * u * u * (3 - 2 * u) + m(i + 1) * h * u * u * (u - 1)
    return r[0] if len(r) == 1 else r
def blendp(a, b, k):
    "mix two pose dicts (numeric keys)"
    if k <= 0: return a
    if k >= 1: return b
    o = P(a)
    for q in set(a) | set(b):
        x, y = a.get(q), b.get(q)
        if isinstance(x, str) or isinstance(y, str): o[q] = y if (k > .5 and y is not None) else (x or y); continue
        if q.endswith('hr') and q[0] in 'lr' and len(q) == 3 and (x or y):
            s = 1 if q[0] == 'l' else -1; d = ((s * .10, -.12, -1), (-s * 1, .05, 0)); x, y = x or d, y or d; o[q] = tuple(unit(lerp(unit(i), unit(j), k)) for i, j in zip(x, y)); continue
        if x is None: x = DEF_.get(q, np.zeros_like(np.asarray(y, float)))
        if y is None: y = DEF_.get(q, np.zeros_like(np.asarray(x, float)))
        x, y = np.asarray(x, float), np.asarray(y, float)
        if x.ndim != y.ndim: 
            if x.ndim == 0: x = np.array([x * .8, x, x, x])
            if y.ndim == 0: y = np.array([y * .8, y, y, y])
        o[q] = x + (y - x) * k; o[q] = float(o[q]) if o[q].ndim == 0 else tuple(o[q])
    return o
DEF_ = dict(lh=(.225, -.03, -.305), rh=(-.225, -.03, -.305), lel=(.55, .8, -.35), rel=(-.55, .8, -.35), lc=.25, rc=.25, lsp=.15, rsp=.15, gazek=1.0)

def bake(fn, T, fps=FPS):
    """evaluate fn(t) for 0..T inclusive -> (nframes, nbones, quat wxyz local basis), hips loc basis"""
    from scipy.spatial.transform import Rotation as Q
    n = int(round(T * fps)); out = []; loc = []
    for i in range(n + 1):
        R, H = solve(fn(i / fps)); out.append(np.stack([R[k] for k in NAMES])); loc.append(H)
    return np.stack(out), np.stack(loc)
