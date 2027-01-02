"""Skeleton of a mannequin: Unity's humanoid bone names (what RigMap looks for), joints from the hm08 joint cubes, weights from the
MakeHuman default rig, linear blend skinning in numpy for pose previews and for modelling poses."""
import numpy as np
import mh

SIDES = (('Left', 'l', 'L', 1), ('Right', 'r', 'R', -1))
FINGERS = (('Thumb', 1), ('Index', 2), ('Middle', 3), ('Ring', 4), ('Pinky', 5))      # RigMap asks for index, middle, ring, pinky


def _u(v):
    v = np.asarray(v, float)
    return v / (np.linalg.norm(v) + 1e-12)


def skeleton(P, neck=None, waist=None, wrists=None, feet=True):
    """ordered {bone: (parent, head, tail)}. neck, waist, wrists: centres of the seams, where the pieces of a mannequin really turn"""
    J = lambda n: mh.joint(P, n)
    B = {}

    def b(n, p, h, t):
        B[n] = (p, np.array(h, float), np.array(t, float))
    hips, w = J('pelvis'), J('spine-3') if waist is None else waist
    ch, uc = J('spine-2'), J('spine-2') * .45 + J('spine-1') * .55
    nk = J('neck') if neck is None else neck
    top = P[mh.base()[3]['body'], 2].max()
    # the atlas lies behind the ear lobe, a little under the skull
    hd = J('head') * .75 + J('neck') * .25
    hd[1] = J('head')[1] * .6 + J('neck')[1] * .4
    b('Root', None, (0, 0, 0), (0, 0, .12))
    b('Hips', 'Root', hips, w)
    b('Spine', 'Hips', w, ch)
    b('Chest', 'Spine', ch, uc)
    b('UpperChest', 'Chest', uc, nk)
    b('Neck', 'UpperChest', nk, hd)
    b('Head', 'Neck', hd, (hd[0], hd[1], top))
    b('PropHead', 'Head', (0, hd[1], top), (0, hd[1], top + .06))
    b('PropBack', 'UpperChest', uc + (0, .12, .02), uc + (0, .2, .02))
    for N, s, S, sg in SIDES:
        j = lambda n: J(f'{s}-{n}')
        wr = j('hand') if wrists is None else wrists[N]
        b(N + 'Shoulder', 'UpperChest', j('clavicle'), j('shoulder'))
        b(N + 'UpperArm', N + 'Shoulder', j('shoulder'), j('elbow'))
        b(N + 'LowerArm', N + 'UpperArm', j('elbow'), wr)
        b(N + 'Hand', N + 'LowerArm', wr, j('finger-3-1'))
        for f, k in FINGERS:
            p = N + 'Hand'
            q = [j(f'finger-{k}-{i}') for i in (1, 2, 3, 4)]
            for i, m in enumerate(('Proximal', 'Intermediate', 'Distal')):
                b(N + f + m, p, q[i], q[i + 1])
                p = N + f + m
        g = j('finger-3-1') * .55 + j('hand') * .45
        n = _u(np.cross(j('finger-2-1') - j('hand'), j('finger-5-1') - j('hand'))) * sg
        b('Prop' + S, N + 'Hand', g + n * .03, g + n * .09)
        b(N + 'UpperLeg', 'Hips', j('upper-leg'), j('knee'))
        b(N + 'LowerLeg', N + 'UpperLeg', j('knee'), j('ankle'))
        ball = P[mh.base()[3][f'joint-{s}-toe-3-1']].mean(0)
        b(N + 'Foot', N + 'LowerLeg', j('ankle'), ball)
        b(N + 'Toes', N + 'Foot', ball, ball + _u((ball - j('ankle')) * (1, 1, 0)) * .06)
    return B


def _map():
    M = {'root': 'Hips', 'spine05': 'Spine', 'spine04': 'Spine', 'spine03': 'Chest', 'spine02': 'UpperChest', 'spine01': 'UpperChest',
         'neck01': 'Neck', 'neck02': 'Neck', 'neck03': 'Neck'}
    for N, s, S, sg in SIDES:
        e = '.' + S
        for a, c in (('pelvis', 'Hips'), ('breast', 'UpperChest'), ('clavicle', N + 'Shoulder'), ('shoulder01', N + 'Shoulder'), ('upperarm01', N + 'UpperArm'),
                     ('upperarm02', N + 'UpperArm'), ('lowerarm01', N + 'LowerArm'), ('lowerarm02', N + 'LowerArm'), ('wrist', N + 'Hand'), ('upperleg01', N + 'UpperLeg'),
                     ('upperleg02', N + 'UpperLeg'), ('lowerleg01', N + 'LowerLeg'), ('lowerleg02', N + 'LowerLeg'), ('foot', N + 'Foot')):
            M[a + e] = c
        for i in range(1, 5):
            M[f'metacarpal{i}' + e] = N + 'Hand'
        for f, k in FINGERS:
            for i, m in enumerate(('Proximal', 'Intermediate', 'Distal')):
                M[f'finger{k}-{i + 1}' + e] = N + f + m
        for k in range(1, 6):
            for i in range(1, 4):
                M[f'toe{k}-{i}' + e] = N + 'Toes'
    return M


def weights(n=None):
    """{bone: per hm08 vertex weight}, everything of the face goes to the head"""
    n = n or len(mh.base()[0])
    M, W = _map(), {}
    for b, (i, w) in mh.weights().items():
        a = W.setdefault(M.get(b, 'Head'), np.zeros(n))
        a[i] += w
    t = sum(W.values())
    for a in W.values():
        a /= np.maximum(t, 1e-9)
    return W


def fk(B, A, T=None):
    """A {bone: 3x3 rotation in character axes, relative to the parent}, T {bone: offset}. Returns world rotation and head position."""
    T = T or {}
    D, H = {}, {}
    for b, (p, h, t) in B.items():
        Dp = D[p] if p else np.eye(3)
        x = H[p] + Dp @ (h - B[p][1]) if p else h.copy()
        if b in T:
            x = x + Dp @ np.asarray(T[b], float)
        H[b] = x
        D[b] = Dp @ A.get(b, np.eye(3))
    return D, H


def skin(P, W, B, D, H):
    out = np.zeros_like(P)
    tot = np.zeros(len(P))
    for b, w in W.items():
        if b not in B:
            continue
        s = w > 0
        out[s] += w[s, None] * ((P[s] - B[b][1]) @ D[b].T + H[b])
        tot += w
    r = tot > 1e-6
    out[r] /= tot[r, None]
    out[~r] = P[~r]
    return out
