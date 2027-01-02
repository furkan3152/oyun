"""Pose/clip system: hand-placed keys per channel (monotone cubic between keys, so holds hold and nothing floats),
analytic multi-segment IK, follow-through by lag and spring simulation. Character axes: x = left, -y = forward, z = up."""
from ow import *


def unit(v):
    v = np.asarray(v, float)
    return v / (np.linalg.norm(v) + 1e-12)


def axis_angle(ax, deg):
    return np.array(mathutils.Matrix.Rotation(math.radians(deg), 3, mathutils.Vector(unit(ax))))


class Track:
    """keys [(frame, value)], value scalar/tuple; pchip; loop = period or None"""

    def __init__(s, keys, loop=None):
        keys = sorted(((k, np.atleast_1d(np.asarray(v, float))) for k, v in keys), key=lambda q: q[0])
        s.loop = loop
        if loop:
            keys = [k for k in keys if 0 <= k[0] < loop]
            keys = [(k - loop * n, v) for n in (2, 1) for k, v in keys] + keys + [(k + loop * n, v) for n in (1, 2) for k, v in keys]
            keys.sort(key=lambda q: q[0])
        s.t = np.array([k[0] for k in keys], float)
        s.v = np.array([k[1] for k in keys])
        if len(s.t) > 1:
            from scipy.interpolate import PchipInterpolator
            s.f = PchipInterpolator(s.t, s.v, axis=0)

    def __call__(s, t):
        if len(s.t) == 1:
            return s.v[0]
        if s.loop:
            t = t % s.loop
        return s.f(np.clip(t, s.t[0], s.t[-1]))


def chain_ik(S, T, lens, pole, bias=0.0):
    """S root, T target; returns directions of each segment and the bend normal. bulges towards pole."""
    n = len(lens)
    v = np.asarray(T, float) - S
    d = np.linalg.norm(v)
    L = sum(lens)
    d = min(max(d, .12 * L), .9985 * L)
    u = unit(v)
    p = np.asarray(pole, float)
    p = p - (p @ u) * u
    if np.linalg.norm(p) < 1e-4:
        p = np.array([0, 1.0, 0]) - u[1] * u
    p = unit(p)
    w = np.linspace(1, -1, n)
    if n == 3:
        w = np.array([1.0, bias, -1.0 + .0 * bias])

    def ext(th):
        a = w * th
        x = sum(l * math.cos(q) for l, q in zip(lens, a))
        y = sum(l * math.sin(q) for l, q in zip(lens, a))
        return math.hypot(x, y), math.atan2(y, x), a
    lo, hi = 0.0, math.pi * .93
    for _ in range(40):
        m = .5 * (lo + hi)
        if ext(m)[0] > d:
            lo = m
        else:
            hi = m
    _, off, a = ext(lo)
    dirs = [u * math.cos(q - off) + p * math.sin(q - off) for q in a]
    nrm = np.cross(u, p)
    return dirs, nrm


def frame3(d, n):
    d = unit(d)
    n = unit(n - (n @ d) * d)
    return np.stack([d, n, np.cross(d, n)], 1)


class Biped:
    """Applies channel values to a Rig. conf: names and rest data of the character."""

    def __init__(s, rig, arm=('arm_1', 'arm_2', 'arm_3'), leg=('leg_1', 'leg_2'), spine=('spine_01', 'spine_02', 'chest'), clav='clavicle',
                 neck='neck', head='head', jaw='jaw', pelvis='hips', hand='hand', foot='foot', toe='toe', fingers=True, handM=None, ankle=.115, heel=.12):
        s.r = rig
        s.arm, s.leg, s.spine, s.clav, s.neck, s.head, s.jaw, s.pelvis = arm, leg, spine, clav, neck, head, jaw, pelvis
        s.hand, s.foot, s.toe, s.fingers = hand, foot, toe, fingers
        s.ankle = ankle
        s.heel = heel
        s.alen = [np.linalg.norm(rig.tail[f'{a}_L'] - rig.head[f'{a}_L']) for a in arm]
        s.handM = handM      # {side: 3x3 columns fingers, thumb, back}
        s.lleg = [np.linalg.norm(rig.head[f'{b}_L'] - rig.head[f'{a}_L']) for a, b in zip(leg, list(leg[1:]) + [foot])]

    def torso(s, c, t):
        """c(name, t) -> value. returns A,T partial dicts"""
        A, T = {}, {}
        T[s.pelvis] = c('hip', t)
        T['root'] = c('root', t)
        A['root'] = euler(y=float(c('rooty', t)[0]))
        A[s.pelvis] = euler(*c('hipr', t))
        n = len(s.spine)
        for i, b in enumerate(s.spine):
            A[b] = euler(*(c('spine', t - 1.0 * (i + 1)) / n))
        A[s.neck] = euler(*(c('head', t - 2.0) * .42))
        A[s.head] = euler(*(c('head', t - 3.0) * .58))
        if s.jaw:
            j = c('jaw', t)
            A[s.jaw] = euler(p=j[0], r=j[3] if len(j) > 3 else 0)
            T[s.jaw] = np.array([0, -j[2] if len(j) > 2 else 0, -j[1] if len(j) > 1 else 0])
        for q in 'LR':
            m = 1 if q == 'L' else -1
            k = c('clav' + q, t)       # raise, forward
            A[f'{s.clav}_{q}'] = axis_angle((0, 1, 0), -m * k[0]) @ axis_angle((0, 0, 1), -m * k[1])
        return A, T

    def hand_mat(s, f, p, q):
        f = unit(f)
        z = -unit(np.asarray(p, float) - (np.asarray(p, float) @ f) * f)
        y = np.cross(z, f) * (1 if q == 'R' else -1)
        return np.stack([f, y, z], 1)

    def limbs(s, A, T, D, H, q, wrist, fdir, pdir, pole, bias, ankle, frot, toe, kpole, fing):
        r = s.r
        m = 1 if q == 'L' else -1
        # arm
        par = D[f'{s.clav}_{q}']
        names = [f'{a}_{q}' for a in s.arm]
        S = H[f'{s.clav}_{q}'] + par @ (r.head[names[0]] - r.head[f'{s.clav}_{q}'])
        dirs, nrm = chain_ik(S, wrist, s.alen, pole, bias)
        for b, d in zip(names, dirs):
            rd = r.tail[b] - r.head[b]
            rn = np.cross(unit(rd), np.array([0, 1.0, 0]))          # rest pole = backwards
            G = frame3(d, nrm) @ frame3(rd, rn).T
            A[b] = par.T @ G
            par = G
        M = s.hand_mat(fdir, pdir, q)
        G = M @ np.linalg.inv(s.handM[q])
        A[f'{s.hand}_{q}'] = par.T @ G
        if s.fingers:
            R0 = s.handM[q]
            x, y, z = R0.T
            curl = np.cross(x, -z)
            mcp, pip, spread, th = fing[:4]
            ext = fing[4:] if len(fing) > 4 else ()
            for i, f in enumerate(('index', 'middle', 'ring', 'pinky')):
                e = ext[i] if i < len(ext) else 0
                k = 1 + .08 * i
                sp = (1.2 - i) * spread
                A[f'{f}_1_{q}'] = axis_angle(-np.cross(x, y), -sp * 1.0) @ axis_angle(curl, (mcp + e) * k)
                A[f'{f}_2_{q}'] = axis_angle(curl, (pip + e) * k)
                A[f'{f}_3_{q}'] = axis_angle(curl, (pip * .65 + e * .6) * k)
            td = unit(r.tail[f'thumb_1_{q}'] - r.head[f'thumb_1_{q}'])
            tc = np.cross(td, unit(-z * .8 - y * .6))
            A[f'thumb_1_{q}'] = axis_angle(tc, th * .5)
            A[f'thumb_2_{q}'] = axis_angle(tc, th * .8)
            A[f'thumb_3_{q}'] = axis_angle(tc, th * .8)
        # leg; the sole never goes through the floor
        G = euler(*frot)
        fb = r.head[f'{s.foot}_{q}']
        ball = r.head[f'{s.toe}_{q}'] if s.toe else r.tail[f'{s.foot}_{q}']
        pts = [ball * np.array([1, 1, 0]) - fb, np.array([fb[0], fb[1] + s.heel, 0]) - fb]
        if s.toe:
            tp = r.tail[f'{s.toe}_{q}']
            pts.append((ball - fb) + euler(p=toe) @ (tp * np.array([1, 1, 0]) - ball))
        low = min((G @ p)[2] for p in pts) + ankle[2]
        if low < 0:
            ankle = np.asarray(ankle, float) + np.array([0, 0, -low])
        names = [f'{a}_{q}' for a in s.leg]
        par = D[s.pelvis]
        S = H[s.pelvis] + par @ (r.head[names[0]] - r.head[s.pelvis])
        dirs, nrm = chain_ik(S, ankle, s.lleg, kpole)
        ends = [r.head[names[1]], r.head[f'{s.foot}_{q}']]
        for b, d, e in zip(names, dirs, ends):
            rd = e - r.head[b]
            rn = np.cross(unit(rd), np.array([0, -1.0, 0]))
            G = frame3(d, nrm) @ frame3(rd, rn).T
            A[b] = par.T @ G
            par = G
        A[f'{s.foot}_{q}'] = par.T @ euler(*frot)
        if s.toe:
            A[f'{s.toe}_{q}'] = euler(p=toe)


DEFAULTS = dict(root=(0, 0, 0), rooty=0, hip=(0, 0, 0), hipr=(0, 0, 0), spine=(0, 0, 0), head=(0, 0, 0), jaw=(0, 0, 0, 0),
                clavL=(0, 0), clavR=(0, 0), eyeL=(0, 0), eyeR=(0, 0),
                hL=(.5, 0, .5), hR=(-.5, 0, .5), oL=(.10, .02, -1.17), oR=(-.10, .02, -1.17), wL=1, wR=1,       # w: 1 = hangs from the shoulder
                fL=(0, 0, -1), fR=(0, 0, -1), pL=(-1, 0, 0), pR=(1, 0, 0), aL=1, aR=1,                            # a: 1 = auto drape orientation
                poleL=(.45, 1, .0), poleR=(-.45, 1, .0), biasL=.2, biasR=.2,
                gL=(16, 22, 2, 14, 0, 0, 0, 0), gR=(16, 22, 2, 14, 0, 0, 0, 0),
                ftL=(.225, .045, .115), ftR=(-.225, .045, .115), frL=(0, 0, 8), frR=(0, 0, -8), toeL=0, toeR=0,
                knL=(.18, -1, 0), knR=(-.18, -1, 0))


class Clip:
    def __init__(s, name, frames, loop=False, speed=0.0, **meta):
        s.name, s.n, s.loop, s.speed = name, frames, loop, speed
        s.meta = meta
        s.tr = {}
        s.spring = (.18, .72)      # stiffness, damping of hanging hands
        s.extra = None

    def key(s, ch, *keys):
        s.tr[ch] = Track(list(keys), s.n if s.loop else None)
        return s

    def both(s, ch, *keys, off=0, mirror=None):
        """same keys on L and R (mirrored x where it makes sense), R shifted by off frames"""
        mx = ch in ('h', 'o', 'f', 'p', 'pole', 'ft', 'kn') if mirror is None else mirror
        rot = ch == 'fr'
        for q in 'LR':
            ks = []
            for k, v in keys:
                v = np.atleast_1d(np.asarray(v, float)).copy()
                if q == 'R' and mx:
                    v[0] *= -1
                if q == 'R' and rot:
                    v[1:] *= -1
                t = k + (off if q == 'R' else 0)
                ks.append((t % s.n if s.loop else t, v))
            s.tr[ch + q] = Track(ks, s.n if s.loop else None)
        return s

    def val(s, ch, t):
        if ch in s.tr:
            return s.tr[ch](t)
        return np.atleast_1d(np.asarray(DEFAULTS[ch], float))


def solve(bp, clip, frames=None, tip=.40, eyes=True, dangle=()):
    """returns list of (A, T) per frame"""
    n = clip.n
    fr = list(range(n + 1)) if frames is None else frames
    c = clip.val
    base = []
    for f in range(n + 1):
        A, T = bp.torso(c, f)
        D, H = bp.r.fk(A, T)
        base.append((A, T, D, H))
    # hanging hands: spring simulation towards shoulder + offset
    hang = {}
    for q in 'LR':
        b0 = f'{bp.arm[0]}_{q}'
        cl = f'{bp.clav}_{q}'
        tg = np.array([H[cl] + D[cl] @ (bp.r.head[b0] - bp.r.head[cl]) + c('o' + q, f) for f, (A, T, D, H) in enumerate(base)])
        k, d = clip.spring
        x = tg[0].copy()
        v = np.zeros(3)
        out = np.zeros_like(tg)
        for lap in range(3 if clip.loop else 1):
            for f in range(n + 1):
                if lap and f == 0:
                    continue
                v = v * d + (tg[f] - x) * k
                x = x + v
                out[f] = x
            if clip.loop:
                out[0] = x
                x = out[n].copy()
        if clip.loop:
            out[n] = out[0] = .5 * (out[0] + out[n])
        hang[q] = out
    res = []
    for f in fr:
        A, T, D, H = base[f]
        A = dict(A)
        for q in 'LR':
            m = 1 if q == 'L' else -1
            w = float(c('w' + q, f)[0])
            a = float(c('a' + q, f)[0])
            wr = hang[q][f] * w + (1 - w) * c('h' + q, f)
            # drape: fingers hang down, or trail on the floor when the wrist is low
            fd = unit(c('f' + q, f))
            pd = unit(c('p' + q, f))
            if a > .001:
                wz = wr[2]
                if wz < .06 and w > .5:
                    wr = wr.copy()
                    wr[2] = wz = .06
                sn = np.clip((wz - .035) / tip, .0, 1)
                lie = 1 - sn
                fa = np.array([m * .10, math.sqrt(1 - sn * sn) + .05, -sn])
                pa = np.array([-m * (1 - .75 * lie), -.15 * (1 - lie), .95 * lie])
                fd = unit(fd * (1 - a) + fa * a)
                pd = unit(pd * (1 - a) + pa * a)
            bp.limbs(A, T, D, H, q, wr, fd, pd, unit(c('pole' + q, f)), float(c('bias' + q, f)[0]), c('ft' + q, f), c('fr' + q, f),
                     float(c('toe' + q, f)[0]), unit(c('kn' + q, f)), c('g' + q, f))
            if eyes:
                e = c('eye' + q, f)
                A[f'eye_{q}'] = euler(p=e[1], y=e[0])
        for (bone, chan, gain, lag) in dangle:       # secondary parts lag behind the spine
            g = lambda t: c(chan, t) if not clip.loop or True else 0
            dv = (g(f) - g(f - lag)) * gain
            A[bone] = euler(*dv)
        if clip.extra:
            clip.extra(f, A, T)
        res.append((A, {k: v for k, v in T.items()}))
    return res


def bake_action(bp, clip, dangle=(), tip=.40, eyes=True):
    ob = bp.r.ob
    if ob.animation_data is None:
        ob.animation_data_create()
    act = bpy.data.actions.new(clip.name)
    act.use_fake_user = True
    ob.animation_data.action = act
    for f, (A, T) in enumerate(solve(bp, clip, dangle=dangle, tip=tip, eyes=eyes)):
        for b in ('root', bp.pelvis):
            T.setdefault(b, np.zeros(3))
        bp.r.apply(A, T, frame=f)
    act.use_frame_range = True
    act.frame_start = 0
    act.frame_end = clip.n
    return act
