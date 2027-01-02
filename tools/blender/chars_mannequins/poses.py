"""The game poses mannequins with Characters/Logic/BodyPose.cs through HumanRig.Apply. This is the same solver in numpy, fed by the same
source file, so a review render and a baked clip show exactly what the player will see. Extra poses of our own are in EXTRA."""
import os, re, copy
import numpy as np
from mq import REPO, C2F
import skel

SRC = os.path.join(REPO, 'game/Assets/OneWatching/Characters/Logic/BodyPose.cs')
U2B = np.array([[-1, 0, 0], [0, 0, -1], [0, 1, 0]], float)       # Unity character axes -> Blender
VEC = ('Hip', 'HipRot', 'SpineRot', 'NeckRot', 'HeadRot', 'HandL', 'HandR', 'ElbowL', 'ElbowR', 'FingersL', 'FingersR', 'BackL', 'BackR', 'FootL', 'FootR')


def _read():
    s = open(SRC, encoding='utf-8').read()
    s = s[s.index('static Poses()'):]
    s = re.sub(r'//[^\n]*', '', s)
    num = lambda t: tuple(float(x.replace('f', '')) for x in t.split(','))

    def val(v):
        v = v.strip()
        m = re.match(r'(?:V|new)\s*\(([^)]*)\)$', v)
        return np.array(num(m.group(1))) if m else float(v.replace('f', ''))
    lib, first = {}, re.search(r'new BodyPose\s*\{(.*?)\};', s, re.S)
    cur = {}
    for m in re.finditer(r'(\w+)\s*=\s*((?:V|new)\s*\([^)]*\)|-?[\d.]+f?)', first.group(1)):
        cur[m.group(1)] = val(m.group(2))
    base = cur
    s = s[first.end():]
    for st in s.split(';'):
        st = st.strip()
        m = re.match(r'lib\["(\w+)"\]\s*=\s*(\w)$', st)
        if m:
            lib[m.group(1)] = copy.deepcopy(base if m.group(2) == 's' else cur)
            continue
        if re.search(r'(^|\s)p\s*=\s*s$', st):
            cur = copy.deepcopy(base)
            continue
        m = re.search(r'(?:^|\s)p\s*=\s*lib\["(\w+)"\]$', st)
        if m:
            cur = copy.deepcopy(lib[m.group(1)])
            continue
        m = re.match(r'((?:p\.\w+\s*=\s*)+)(.+)$', st, re.S)
        if m:
            for k in re.findall(r'p\.(\w+)', m.group(1)):
                cur[k] = val(m.group(2))
    return lib


LIB = _read()
S = LIB['stand']


def _p(base='stand', **kw):
    q = copy.deepcopy(LIB[base])
    for k, v in kw.items():
        q[k] = np.array(v, float) if isinstance(v, (tuple, list)) else float(v)
    return q


# Moments that stopped half way. Values use the units of BodyPose, so they can be pasted into the library.
EXTRA = {
    # somebody was talking and has just noticed you
    'talking': _p(HandR=(.19, 1.12, .33), ElbowR=(.4, -.8, -.1), FingersR=(-.12, .34, .93), BackR=(.35, -.75, .45), CurlR=.26, HandL=(-.20, .93, .13), FingersL=(.2, -.75, .6), HeadRot=(3, 17, 5), NeckRot=(2, 6, 1), SpineRot=(3, 3, -4)),
    'step_l': _p(Hip=(-.012, -.028, .03), HipRot=(3, 9, 1), SpineRot=(3, -14, -1), HeadRot=(-1, 6, 2), HandL=(-.235, .905, -.11), HandR=(.235, .915, .20), ElbowL=(-.25, -.1, -.9), FingersL=(.02, -.95, .1), FingersR=(-.08, -.86, .5),
                 FootL=(-.085, 0, .30), FootR=(.095, .02, -.25), FootTurnL=(-8, -4), FootTurnR=(30, 8), KneeL=0, KneeR=.05, CurlL=.32, CurlR=.28),
    'step_r': _p(Hip=(.012, -.028, .03), HipRot=(3, -9, -1), SpineRot=(3, 13, 2), HeadRot=(1, -4, -3), HandR=(.24, .905, -.12), HandL=(-.23, .92, .19), ElbowR=(.25, -.1, -.9), FingersR=(-.02, -.95, .1), FingersL=(.08, -.86, .5),
                 FootR=(.085, 0, .29), FootL=(-.095, .02, -.25), FootTurnR=(-8, 6), FootTurnL=(31, -8), KneeL=-.05, KneeR=0, CurlL=.28, CurlR=.33),
    'check_watch': _p(HandL=(-.045, 1.165, .28), ElbowL=(-.7, -.6, 0), FingersL=(.95, .12, .2), BackL=(.05, .75, -.62), CurlL=.45, HeadRot=(21, -6, 4), NeckRot=(10, -4, 1), SpineRot=(5, -4, -3)),
    'fix_collar': _p(HandR=(.055, 1.305, .150), ElbowR=(.75, -.65, .1), FingersR=(-.55, .72, .05), BackR=(.35, .2, .9), CurlR=.42, HeadRot=(6, -20, -9), NeckRot=(3, -6, -2), SpineRot=(2, -3, -4)),
    'lean_listen': _p(Hip=(.03, -.03, .02), HipRot=(6, -6, -4), SpineRot=(14, -8, 9), NeckRot=(4, -6, 5), HeadRot=(-4, -16, 17), HandR=(.24, .84, .12), HandL=(-.16, .80, .17)),
}
ALL = {**LIB, **EXTRA}


# ------------------------------------------------------------------ rotations, Unity conventions
def axis(a, deg):
    a = np.asarray(a, float)
    m = np.linalg.norm(a)
    if m < 1e-8:
        return np.eye(3)
    x, y, z = a / m
    t = np.radians(deg)
    c, s = np.cos(t), np.sin(t)
    C = 1 - c
    return np.array([[c + x * x * C, x * y * C - z * s, x * z * C + y * s], [y * x * C + z * s, c + y * y * C, y * z * C - x * s], [z * x * C - y * s, z * y * C + x * s, c + z * z * C]])


def E(v):
    return axis((0, 1, 0), v[1]) @ axis((1, 0, 0), v[0]) @ axis((0, 0, 1), v[2])


def unit(v):
    return v / (np.linalg.norm(v) + 1e-12)


def fromto(a, b):
    a, b = unit(a), unit(b)
    c, d = np.cross(a, b), a @ b
    if d < -.99999:
        return axis(np.cross((1, 0, 0) if abs(a[0]) < .9 else (0, 1, 0), a), 180)
    K = np.array([[0, -c[2], c[1]], [c[2], 0, -c[0]], [-c[1], c[0], 0]])
    return np.eye(3) + K + K @ K / (1 + d)


def look(f, up):
    z = unit(np.asarray(f, float))
    x = np.cross(up, z)
    if x @ x < 1e-8:
        x = np.cross((0, 0, 1), z)
    x = unit(x)
    return np.stack([x, np.cross(z, x), z], 1)


def twobone(root, target, pole, a, b):
    d = target - root
    n = np.linalg.norm(d)
    lo, hi = abs(a - b) * 1.0005 + 1e-4, (a + b) * .9995
    u = d / n if n > 1e-6 else np.array((0, -1., 0))
    n = np.clip(n, lo, hi)
    x = (a * a - b * b + n * n) / (2 * n)
    h = np.sqrt(max(0, a * a - x * x))
    q = pole - root
    q = q - u * (q @ u)
    return root + u * x + unit(q) * h, root + u * n


class Poser:
    """RigMap + HumanRig.Apply on a skeleton from skel.py"""

    def __init__(s, B):
        s.B = B
        s.p = {b: v[0] for b, v in B.items()}
        s.h = {b: U2B.T @ v[1] for b, v in B.items()}
        s.k = np.clip(s.h['Head'][1] / 1.445, .2, 2)
        s.ankle = s.h['LeftFoot'][1]
        s.fw, s.bk = [], []
        for i, N in enumerate(('Left', 'Right')):
            f = unit(s.h[N + 'MiddleProximal'] - s.h[N + 'Hand'])
            b = unit(np.cross(s.h[N + 'IndexProximal'] - s.h[N + 'RingProximal'], f))
            if b[1] < 0 or abs(b[1]) < .05 and b[0] * (-1 if i == 0 else 1) < 0:
                b = -b
            s.fw.append(f)
            s.bk.append(b)

    def fk(s):
        s.D, s.X = {}, {}
        for b in s.B:
            p = s.p[b]
            Dp = s.D[p] if p else np.eye(3)
            s.X[b] = (s.X[p] + Dp @ (s.h[b] - s.h[p]) if p else s.h[b].copy()) + (s.T.get(b, 0) if b in s.T else 0)
            s.D[b] = Dp @ s.A.get(b, np.eye(3))

    def orient(s, b, R):
        s.A[b] = s.D[s.p[b]].T @ R
        s.fk()

    def aim(s, b, child, want):
        s.orient(b, fromto(s.X[child] - s.X[b], want - s.X[b]) @ s.D[b])

    def solve(s, p):
        """-> ({bone: rotation relative to parent, Blender character axes}, {bone: offset})"""
        k = s.k
        s.A, s.T = {}, {'Hips': p['Hip'] * k}
        s.A['Hips'] = E(p['HipRot'])
        for b, w in (('Spine', .34), ('Chest', .36), ('UpperChest', .30)):
            s.A[b] = E(p['SpineRot'] * w)
        s.A['Neck'], s.A['Head'] = E(p['NeckRot']), E(p['HeadRot'])
        s.fk()
        L = lambda a, b: np.linalg.norm(s.h[a] - s.h[b])
        for i, N in enumerate(('Left', 'Right')):
            S_ = N[0]
            turn = p['FootTurn' + S_]
            w = p['Foot' + S_] * k
            pr, ball = np.radians(turn[0]), .12 * k
            fw = axis((0, 1, 0), turn[1]) @ (0, 0, 1)
            w = w + np.array((0, s.ankle * np.cos(pr) + max(0, np.sin(pr)) * ball, 0)) + fw * (ball * (1 - np.cos(pr)) * np.sign(pr))
            u, l, f = N + 'UpperLeg', N + 'LowerLeg', N + 'Foot'
            kn = -p['KneeL'] if i == 0 else p['KneeR']
            j, e = twobone(s.X[u], w, s.X[u] + np.array((kn + (-.06 if i == 0 else .06), -.2, 1)) * k * 2, L(u, l), L(l, f))
            s.aim(u, l, j)
            s.aim(l, f, e)
            s.orient(f, E((turn[0], turn[1], 0)))
            if turn[0] > 0:
                s.A[N + 'Toes'] = E((-turn[0] * .8, 0, 0))
            a, b, h = N + 'UpperArm', N + 'LowerArm', N + 'Hand'
            j, e = twobone(s.X[a], p['Hand' + S_] * k, s.X[a] + p['Elbow' + S_] * k, L(a, b), L(b, h))
            s.aim(a, b, j)
            s.aim(b, h, e)
            s.orient(h, look(p['Fingers' + S_], p['Back' + S_]) @ look(s.fw[i], s.bk[i]).T)
            ax = np.cross(s.fw[i], -s.bk[i])
            c = p['Curl' + S_]
            for q, F in enumerate(('Index', 'Middle', 'Ring', 'Pinky')):
                for n, (J, d) in enumerate((('Proximal', 62), ('Intermediate', 84), ('Distal', 52))):
                    g = .85 if c < 0 else c
                    s.A[N + F + J] = np.eye(3) if c < 0 and q == 0 else axis(ax, g * d)
        s.fk()
        A = {b: U2B @ R @ U2B.T for b, R in s.A.items()}
        T = {b: U2B @ t for b, t in s.T.items()}
        return A, T


def skinned(P, W, B, pose):
    """posed vertices of numpy geometry"""
    A, T = Poser(B).solve(ALL[pose] if isinstance(pose, str) else pose)
    D, H = skel.fk(B, A, T)
    return skel.skin(P, W, B, D, H)
