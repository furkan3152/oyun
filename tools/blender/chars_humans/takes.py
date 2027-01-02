"""Clips that start from the CC0 Universal Animation Library (professional hand animation): copied joint by joint onto our skeleton (both rest in the same
T-pose), legs solved again so the feet stay where the animator planted them, then adjusted: posture, tempo, hands."""
import numpy as np, functools
from scipy.spatial.transform import Rotation as Q
import anim, ual
from anim import HEAD, B, NAMES, rx, ry, rz, unit, two_bone, rotmap, nrm_fix, FPS
MAP1 = {'Hips': 'DEF-hips', 'Spine': 'DEF-spine.001', 'Chest': 'DEF-spine.002', 'UpperChest': 'DEF-spine.003', 'Neck': 'DEF-neck', 'Head': 'DEF-head'}
MAP2 = {'Hips': 'pelvis', 'Spine': 'spine_01', 'Chest': 'spine_02', 'UpperChest': 'spine_03', 'Neck': 'neck_01', 'Head': 'Head'}
for S, a, b in (('Left', 'L', 'l'), ('Right', 'R', 'r')):
    for k, x, y in (('Shoulder', 'shoulder', 'clavicle'), ('UpperArm', 'upper_arm', 'upperarm'), ('LowerArm', 'forearm', 'lowerarm'), ('Hand', 'hand', 'hand'), ('UpperLeg', 'thigh', 'thigh'), ('LowerLeg', 'shin', 'calf'), ('Foot', 'foot', 'foot'), ('Toes', 'toe', 'ball')): MAP1[S + k] = f'DEF-{x}.{a}'; MAP2[S + k] = f'{y}_{b}'
    for f in ('Thumb', 'Index', 'Middle', 'Ring'):
        for j, p in enumerate(('Proximal', 'Intermediate', 'Distal')): MAP1[S + f + p] = f'DEF-{"thumb" if f == "Thumb" else "f_" + f.lower()}.0{j + 1}.{a}'; MAP2[S + f + p] = f'{f.lower()}_0{j + 1}_{b}'
@functools.lru_cache(None)
def lib(k): return ual.Lib(k)
def resample(R, X, n):
    m = len(X); t = np.linspace(0, m - 1, n); i = np.minimum(t.astype(int), m - 2); u = t - i; o = np.empty((n,) + R.shape[1:])
    for j in range(R.shape[1]): a = Q.from_matrix(R[i, j]); b = Q.from_matrix(R[i + 1, j]); o[:, j] = (a * Q.from_rotvec((a.inv() * b).as_rotvec() * u[:, None])).as_matrix()
    return o, X[i] * (1 - u)[:, None] + X[i + 1] * u[:, None]
IX = {n: i for i, n in enumerate(NAMES)}
def take(k, name, T=None, rep=1, rng=None, legs=True, narrow=1., curl=None, up=0., close=0, dz=0.):
    "-> R (n, bones, 3, 3) world rotations against the rest pose, hips (n, 3), speed m/s of the planted foot"
    l = lib(k); M = MAP1 if k == 1 else MAP2; _, W, X = l.clip(name); _, W0, X0 = l.clip(None); n = len(X[M['Hips']]); a, b = (0, n) if rng is None else (int(rng[0] * FPS), int(rng[1] * FPS) + 1); R = np.tile(np.eye(3), (b - a, len(NAMES), 1, 1))
    for i, nm in enumerate(NAMES):
        s = M.get(nm) or (M['Head'] if nm in ('Jaw', 'LeftEye', 'RightEye') else None)
        if s: R[:, i] = W[s][a:b] @ W0[s][0].T
    kh = HEAD['Hips'][2] / X0[M['Hips']][0][2]; H = HEAD['Hips'] + (X[M['Hips']][a:b] - X0[M['Hips']][0]) * kh; ft = {S: HEAD[S + 'Foot'] + (X[M[S + 'Foot']][a:b] - X0[M[S + 'Foot']][0]) * [kh, kh, 1.0] for S in ('Left', 'Right')}
    if narrow != 1:                 # the library figure stands like a hero: feet under the hips again, toes less turned out
        for S, sg in (('Left', 1), ('Right', -1)):
            x0 = HEAD[S + 'Foot'][0]; ft[S][:, 0] = x0 + (ft[S][:, 0] - x0) * narrow
            for i in range(len(R)):
                for n in (S + 'Foot', S + 'Toes'): w = R[i, IX[n]] @ np.array([0, -1., 0]); yw = np.degrees(np.arctan2(w[0], -w[1])); R[i, IX[n]] = rz(-(yw - sg * 7) * (1 - narrow)) @ R[i, IX[n]]
    if close:                       # make a loop out of a stretch: the end runs into the start
        c = close; w = np.linspace(0, 1, c + 1)[1:]; w = w * w * (3 - 2 * w)
        for j, a in enumerate(w):
            i = len(R) - c + j
            for b_ in range(len(NAMES)): A_, B_ = Q.from_matrix(R[i, b_]), Q.from_matrix(R[0, b_]); R[i, b_] = (A_ * Q.from_rotvec((A_.inv() * B_).as_rotvec() * a)).as_matrix()
            H[i] = H[i] * (1 - a) + H[0] * a
            for S in ft: ft[S][i] = ft[S][i] * (1 - a) + ft[S][0] * a
    H[:, 2] += dz
    if up: local(R, 'Neck', rx(-up * .4)); local(R, 'Head', rx(-up * .6))
    if legs: solve_legs(R, H, ft)
    if curl is not None: fingers(R, curl)
    v = []
    for S in ('Left', 'Right'): p = ft[S]; z = p[:, 2]; d = np.diff(p[:, 1]) * FPS; low = (z[1:] < z.min() + .02); v += list(d[low & (d > .15)])
    sp = float(np.median(v)) if v else 0.
    if rep > 1: R = np.concatenate([R[:-1]] * (rep - 1) + [R]); H = np.concatenate([H[:-1]] * (rep - 1) + [H])
    if T: L = (len(H) - 1) / FPS; sp *= L / T; R, H = resample(R, H, int(round(T * FPS)) + 1)
    return R, H, sp
def solve_legs(R, H, ft):
    for S in ('Left', 'Right'):
        r1, r2 = unit(HEAD[S + 'LowerLeg'] - HEAD[S + 'UpperLeg']), unit(HEAD[S + 'Foot'] - HEAD[S + 'LowerLeg']); n0 = unit(np.cross(np.array([0, -1., 0]), r1))
        for i in range(len(H)):
            Sg = H[i] + R[i, IX['Hips']] @ (HEAD[S + 'UpperLeg'] - HEAD['Hips']); a0 = R[i, IX[S + 'UpperLeg']] @ r1; b0 = R[i, IX[S + 'LowerLeg']] @ r2; pole = unit(a0 * anim.G1 - b0 * anim.G2); fw = R[i, IX[S + 'UpperLeg']] @ np.array([0, -1., 0]); pole = unit(pole * 0 + fw + .0 * pole) if np.linalg.norm(np.cross(a0, b0)) < .15 else unit(a0 - unit(a0 + b0) * (a0 @ unit(a0 + b0))); pole = pole if pole @ fw > 0 else fw
            K, A = two_bone(Sg, ft[S][i], anim.G1, anim.G2, pole); a, b = unit(K - Sg), unit(A - K); nr = np.cross(a, b); nr = unit(nr) if np.linalg.norm(nr) > 1e-4 else unit(np.cross(pole, a)); nr = nrm_fix(nr, pole, a); R[i, IX[S + 'UpperLeg']] = rotmap(r1, n0, a, nr); R[i, IX[S + 'LowerLeg']] = rotmap(r2, n0, b, nr)
def fingers(R, curl):
    "relaxed fingers in place of the library's fists: curl = (thumb, index, middle, ring) or one pair per hand"
    l, r = curl if isinstance(curl[0], (tuple, list)) else (curl, curl); Rs, _ = anim.solve(anim.P(lc=l, rc=r))
    for S in ('Left', 'Right'):
        for n in sub(S + 'Hand')[1:]: R[:, IX[n]] = R[:, IX[S + 'Hand']] @ (Rs[S + 'Hand'].T @ Rs[n])
REST = (.22, .24, .32, .40)
def sub(name):
    "bone and everything below it"
    out = [name]
    for n in NAMES:
        if B[n][0] in out: out.append(n)
    return out
def add(R, bone, rot):
    "turn a bone and its children by a world-space rotation (3x3 or one per frame), in place"
    rot = np.asarray(rot); r = rot if rot.ndim == 3 else np.tile(rot, (len(R), 1, 1))
    for n in sub(bone): R[:, IX[n]] = r @ R[:, IX[n]]
def local(R, bone, rot):
    p = B[bone][0]; w = R[:, IX[p]]; r = np.asarray(rot); r = r if r.ndim == 3 else np.tile(r, (len(R), 1, 1)); add(R, bone, w @ r @ np.swapaxes(w, 1, 2))
def overlay(R, H, fn, bones, T):
    "bones follow a pose function (relative to the upper chest), the rest keeps the take"
    for i in range(len(R)):
        Rs, _ = anim.solve(fn(i / (len(R) - 1) * T)); C = R[i, IX['UpperChest']] @ Rs['UpperChest'].T
        for n in bones: R[i, IX[n]] = C @ Rs[n]
    return R, H
ARM = lambda S: sub(S + 'Shoulder')
def curve(n, *k): t = np.linspace(0, 1, n); return np.interp(t, [a for a, _ in k], [b for _, b in k])
def hunch(R, p, neck=0, up=0):
    "round the back (degrees over spine, chest, upper chest), keep the head up"
    local(R, 'Spine', rx(p * .3)); local(R, 'Chest', rx(p * .35)); local(R, 'UpperChest', rx(p * .35)); local(R, 'Neck', rx(neck - p * .45)); local(R, 'Head', rx(-p * .45 + up))
    return R
def stand(R, H, on='Right', ahead=.07, k=1., sway=.006, T=6., legs=(.092, .118), out=(9, 16)):
    """people do not wait like fencers: the legs of a standing take are put under him again. One leg carries (`on`), its knee nearly straight and the hip over it a little higher; the other foot rests
    `ahead` metres in front, knee loose. The trunk keeps what the take does; the weight goes slowly over the feet and back. k = how much of the take's own way of the hips stays"""
    n = len(R); t = np.arange(n) / FPS; w = 2 * np.pi * np.round(max((n - 1) / FPS / T, 1)) * t / ((n - 1) / FPS); so, sf = (1, -1) if on == 'Left' else (-1, 1); free = 'Right' if on == 'Left' else 'Left'; D = (H - H.mean(0)) * k; roll = -so * (3.2 + .5 * np.sin(w)); yaw = so * 4.
    x = so * (.030 + sway * np.sin(w)) + D[:, 0]; y = -.010 + .5 * sway * np.sin(2 * w + .8) + D[:, 1] - HEAD['Hips'][1] * 0; Rh = np.stack([rz(yaw) @ ry(r) @ rx(2.) for r in roll]); lift = lambda S: np.einsum('ijk,k->ij', Rh, HEAD[S + 'UpperLeg'] - HEAD['Hips'])
    ft = {on: HEAD[on + 'Foot'] * [0, 1, 1] + [so * legs[0], 0, 0], free: HEAD[free + 'Foot'] * [0, 1, 1] + [sf * legs[1], -ahead, 0]}; L = np.sqrt(anim.G1 ** 2 + anim.G2 ** 2 + 2 * anim.G1 * anim.G2 * np.cos(np.radians(9.5 - 1.5 * np.sin(w)))); H = np.stack([x, HEAD['Hips'][1] + y, np.zeros(n)], 1); s = H + lift(on); d = ft[on] - s; z = np.sqrt(L ** 2 - d[:, 0] ** 2 - d[:, 1] ** 2) + ft[on][2]; H[:, 2] = z - lift(on)[:, 2] + np.minimum(D[:, 2], 0)
    R[:, IX['Hips']] = Rh
    for S, a in ((on, so * out[0]), (free, sf * out[1])):
        r1, r2 = unit(HEAD[S + 'LowerLeg'] - HEAD[S + 'UpperLeg']), unit(HEAD[S + 'Foot'] - HEAD[S + 'LowerLeg']); n0 = unit(np.cross(np.array([0, -1., 0]), r1)); pole = rz(a * .8) @ np.array([0, -1., 0]); q = lift(S) + H
        for i in range(n): K, A = two_bone(q[i], ft[S], anim.G1, anim.G2, pole, .9985); b, c = unit(K - q[i]), unit(A - K); nr = nrm_fix(unit(np.cross(b, c)), pole, b); R[i, IX[S + 'UpperLeg']] = rotmap(r1, n0, b, nr); R[i, IX[S + 'LowerLeg']] = rotmap(r2, n0, c, nr); R[i, IX[S + 'Foot']] = R[i, IX[S + 'Toes']] = rz(a)
    for b, g in (('Spine', .55), ('Chest', .3)): local(R, b, np.stack([ry(-r * g) for r in roll]))          # the back leans home over the hip that is pushed out
    return R, H
def clips():
    "name -> (R, H, loop, info)"
    import clips as C; o = {}; f = lambda n: C.CLIPS[n][0]
    def put(n, R, H, loop, **i): o[n] = (R, H, loop, i)
    R, H, _ = take(1, 'Idle_Loop', 6.0, 2, narrow=.2, curl=REST, up=9); R, H = stand(R, H); put('idle_casual', R, H, True, source='UAL1 Idle_Loop')
    R, H, s = take(1, 'Walk_Loop', 1.10, narrow=.6, curl=REST, up=6); put('walk', R, H, True, speed=round(s, 3), source='UAL1 Walk_Loop')
    R, H, s = take(1, 'Walk_Loop', 1.5333, narrow=.6); hunch(R, 16, 4); R, H = overlay(R, H, lambda t: C.CLIPS['walk_scared'][0](t / 1.5333 * C.CLIPS['walk_scared'][1]), ARM('Left') + ARM('Right'), 1.5333); put('walk_scared', R, H, True, speed=round(s, 3), source='UAL1 Walk_Loop, posture and arms changed')
    R, H, s = take(1, 'Jog_Fwd_Loop', .80, narrow=.7, curl=(.4, .55, .6, .62), up=4); put('run', R, H, True, speed=round(s, 3), source='UAL1 Jog_Fwd_Loop')
    R, H, s = take(1, 'Sprint_Loop', narrow=.7, curl=(.2, .30, .36, .42)); m = len(R); w = 2 * np.pi * np.linspace(0, 1, m)
    local(R, 'Neck', np.stack([ry(5 * np.sin(a)) @ rx(-7) for a in w])); local(R, 'UpperChest', np.stack([rz(5 * np.sin(a)) for a in w])); put('run_panic', R, H, True, speed=round(s, 3), source='UAL1 Sprint_Loop, head and shoulders loosened, open hands')
    R, H, s = take(1, 'Crouch_Idle_Loop', curl=REST, up=10); put('crouch_idle', R, H, True, source='UAL1 Crouch_Idle_Loop')
    R, H, s = take(1, 'Crouch_Fwd_Loop', 1.7, curl=REST, up=10); put('crouch_walk', R, H, True, speed=round(s, 3), source='UAL1 Crouch_Fwd_Loop')
    R, H, s = take(1, 'Walk_Loop', 1.3333, narrow=.6, curl=REST, up=6); R, H = overlay(R, H, lambda t: f('hold_hand_walk')(t / 1.3333 * C.CLIPS['hold_hand_walk'][1]), ARM('Left'), 1.3333); put('hold_hand_walk', R, H, True, speed=round(s, 3), left_hand_at=[.42, -.05, 1.32], source='UAL1 Walk_Loop + held arm')
    R, H, s = take(1, 'Dance_Loop', None, 3, curl=(.3, .4, .45, .5), up=8); put('dance_arcade', R, H, True, source='UAL1 Dance_Loop')
    R, H, s = take(1, 'Fixing_Kneeling', rng=(1.1, 4.1), close=14); put('repair_kneel', R, H, True, source='UAL1 Fixing_Kneeling, middle part closed to a loop')
    R, H, s = take(1, 'Interact', narrow=.2, curl=REST, up=4); R, H = stand(R, H, sway=0.); put('open_door', R, H, False, hand='left', source='UAL1 Interact')
    R, H, s = take(1, 'Death01', narrow=.5, curl=REST); put('die_fall_back', R, H, False, source='UAL1 Death01', note='extra clip: falls on the back (not for characters with a backpack)')
    R, H, s = take(2, 'LayToIdle', curl=REST); put('get_up_back', R, H, False, source='UAL2 LayToIdle', note='extra clip: from lying on the back')
    R, H, s = take(1, 'Sitting_Idle_Loop', 5.0, 2, narrow=.6, curl=REST, up=5); put('sit_idle', *seat(R, H, .46), True, seat=.46, source='UAL1 Sitting_Idle_Loop')
    R, H, s = take(1, 'Sitting_Talking_Loop', None, 1, narrow=.6, up=4); put('sit_talk', *seat(R, H, .46), True, seat=.46, source='UAL1 Sitting_Talking_Loop', note='extra clip')
    R, H, s = take(2, 'Idle_TalkingPhone_Loop', narrow=.2, up=7); R, H = stand(R, H, 'Left', .05, legs=(.095, .125)); put('talk_phone', R, H, True, source='UAL2 Idle_TalkingPhone_Loop', note='extra clip: phone at the ear')
    R, H, s = take(2, 'Idle_FoldArms_Loop', 5.0, 2, narrow=.2, up=7); R, H = stand(R, H, 'Left', .09); put('idle_fold_arms', R, H, True, source='UAL2 Idle_FoldArms_Loop', note='extra clip')
    R, H, s = take(1, 'Idle_Talking_Loop', 5.8667, 2, narrow=.2, up=7); R, H = stand(R, H, 'Left', .06, sway=.009); put('talk_casual', R, H, True, source='UAL1 Idle_Talking_Loop', note='extra clip')
    R, H, s = take(1, 'Walk_Formal_Loop', narrow=.6, curl=REST, up=4); put('walk_formal', R, H, True, speed=round(s, 3), source='UAL1 Walk_Formal_Loop', note='extra clip: detective, doctor, Ricky')
    return o
def seat(R, H, z):
    "lower or lift a sitting take so the seat of the trousers rests at height z (hips joint = seat + .095), feet stay on the floor"
    ft = {}
    for S in ('Left', 'Right'):
        p = H + np.einsum('ijk,k->ij', R[:, IX['Hips']], HEAD[S + 'UpperLeg'] - HEAD['Hips']); p = p + np.einsum('ijk,k->ij', R[:, IX[S + 'UpperLeg']], HEAD[S + 'LowerLeg'] - HEAD[S + 'UpperLeg']); ft[S] = p + np.einsum('ijk,k->ij', R[:, IX[S + 'LowerLeg']], HEAD[S + 'Foot'] - HEAD[S + 'LowerLeg'])
    H = H.copy(); H[:, 2] += z + .095 - H[:, 2].mean(); solve_legs(R, H, ft); return R, H
