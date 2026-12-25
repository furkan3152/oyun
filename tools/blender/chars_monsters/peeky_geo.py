"""PEEKY geometry. Blender space: metres, z up, faces -Y, character left = +X. Bind pose = A-pose (arms 40 deg down)."""
from ow import *
import hands

rng = np.random.default_rng(1996)
CY = -0.045                      # axis of the head (y)
PHI = np.radians(67)             # half angle of the smile
HU, HL = .078, .118              # lip half heights at the centre (closed teeth pose)
SH = np.array([.290, .03, 1.495])          # shoulder
AD = np.array([math.cos(math.radians(40)), 0, -math.sin(math.radians(40))])
ARM = (.47, .41, .36)
WR = SH + AD * sum(ARM)
EYE = [np.array([.212, 0, 2.335]), np.array([-.212, 0, 2.325])]      # x, z are used; y comes from the surface
HINGE = np.array([0, .05, 2.02])
HANDLEN = .37


# ------------------------------------------------------------ mouth space
def zc(s):
    return 1.865 + .325 * np.abs(s) ** 2.05


def Hx(s):
    return np.clip(1 - s * s, 0, 1) ** .62


def polar(P):
    x, y = P[:, 0], P[:, 1] - CY
    return np.arctan2(x, -y), np.sqrt(x * x + y * y)


def jawf(P):
    """0 above the mouth, 1 below, smooth around the corners, fades at the neck and behind the ears."""
    phi, r = polar(P)
    s = phi / PHI
    m = P[:, 2] - zc(np.clip(s, -1.25, 1.25))
    H = Hx(s)
    hw = np.maximum((HU + HL) / 2 * H, .028 + .17 * smooth(.80, 1.45, np.abs(s)))
    c = (HU - HL) / 2 * H
    J = 1 - smooth(-1, 1, (m - c) / hw)
    J = J * (1 - smooth(1.15, 1.95, np.abs(s))) * smooth(1.46, 1.70, P[:, 2]) * (r < .75)
    return J


# ------------------------------------------------------------ body SDF
def f_head(P):
    a = ellipsoid(P, (0, CY, 2.13), (.560, .490, .570), egg=.055, p=2.22)
    for sx in (-1, 1):     # cheeks pushed up by the smile
        a = smin(a, ellipsoid(P, (sx * .345, CY - .235, 2.205), (.17, .15, .13)), .11)
    a = smin(a, ellipsoid(P, (0, CY - .20, 1.73), (.27, .25, .12)), .14)       # heavy chin
    return a


def f_torso(P):
    a = ellipsoid(P, (0, .035, 1.13), (.325, .290, .60), egg=.24, p=2.12)
    a = smin(a, ellipsoid(P, (0, -.070, .91), (.315, .270, .30)), .12)        # pot belly
    a = smin(a, ellipsoid(P, (0, .04, 1.52), (.285, .21, .20)), .14)           # sloping shoulders
    return a


def armpt(t, side=1):
    p = SH + AD * t
    return p * np.array([side, 1, 1])


def f_arm(P, side=1):
    Q = P * np.array([side, 1, 1], F)
    pts = [SH - AD * .12, SH, SH + AD * .22, SH + AD * .47, SH + AD * .68, SH + AD * .88, SH + AD * 1.09, SH + AD * 1.215]
    rad = [.110, .092, .073, .064, .060, .058, .061, .064]
    a = tube(Q, pts, rad, 3)
    a = smin(a, sphere(Q, SH + AD * 1.215, .058), .02)
    return a


def f_leg(P, side=1):
    Q = P * np.array([side, 1, 1], F)
    a = tube(Q, [(.175, .03, .72), (.200, .025, .50), (.215, .035, .30), (.220, .04, .13)], [.138, .122, .110, .112], 3)
    ft = ellipsoid(Q, (.238, -.125, .085), (.165, .315, .105), R=rot('z', 9), p=2.3)
    ft = smin(ft, ellipsoid(Q, (.263, -.30, .105), (.150, .13, .095), p=2.2), .06)       # puffy toe end
    a = smin(a, ft, .075)
    return smax(a, .004 - Q[:, 2], .03)


def wrinkle(P):
    """soft plush folds: ankles, elbows, neck, hips"""
    z = P[:, 2]
    r = np.zeros(len(P), F)
    for z0, k, a in ((1.62, .030, .012), (.68, .035, .012), (.20, .022, .010), (.27, .022, .007)):
        w = .01 * np.sin(P[:, 0] * 14 + z0 * 40) + .008 * np.sin(P[:, 1] * 19)
        r += a * np.exp(-((z - z0 + w) / k) ** 2) * (np.abs(P[:, 0]) < .55)
    ax = np.abs(P[:, 0])
    t = (ax - SH[0]) * AD[0] + (z - SH[2]) * AD[2]
    d = np.sqrt((ax - SH[0] - t * AD[0]) ** 2 + (z - SH[2] - t * AD[2]) ** 2 + (P[:, 1] - SH[1]) ** 2)
    on = (d < .16) & (t > -.05)
    for t0, k, a in ((.035, .028, .012), (.455, .016, .008), (.49, .014, .007), (.86, .016, .008), (.895, .014, .007), (1.15, .012, .006), (1.12, .010, .004)):
        r += on * a * np.exp(-((t - t0) / k) ** 2)
    return r


def f_core(P):
    a = smin(f_head(P), f_torso(P), .10)
    return a


def f_body(P):
    a = f_core(P)
    a = smin(a, np.minimum(f_leg(P, 1), f_leg(P, -1)), .06)
    a = smin(a, np.minimum(f_arm(P, 1), f_arm(P, -1)), .055)
    a = a + wrinkle(P)
    # lips: padded roll around the opening
    phi, r = polar(P)
    s = phi / PHI
    z = P[:, 2]
    hd = (z > 1.6) & (z < 2.5) & (np.abs(s) < 1.3)
    m = z - zc(np.clip(s, -1.2, 1.2))
    H = Hx(s)
    do = np.maximum(m - HU * H, -m - HL * H)
    do = np.sqrt(np.maximum(do, 0) ** 2 + (np.maximum(np.abs(s) - 1, 0) * .55) ** 2)
    a = a - np.where(hd, .020 * np.exp(-(do / .045) ** 2), 0)
    # eye pads
    for e in EYE:
        d = np.sqrt((P[:, 0] - e[0]) ** 2 + (z - e[2]) ** 2)
        a = a - np.where(P[:, 1] < CY, .014 * np.exp(-((d - .165) / .035) ** 2) - .02 * np.exp(-(d / .12) ** 4), 0)
    # zipper lips on the back
    zz = zipw(z)
    a = a - np.where((P[:, 1] > 0) & (z > .7) & (z < 1.72), .012 * np.exp(-((np.abs(P[:, 0]) - zz) / .03) ** 2), 0)
    return a


Z0, Z1, Z2 = .80, 1.14, 1.66


def zipw(z):
    """half width of the zipper gap at height z"""
    t = np.clip((z - Z1) / (Z2 - Z1), 0, 1)
    return .046 * np.clip(np.sin(np.pi * t ** .8), 0, 1) ** .9


def mouth_open(P):
    """<0 inside the smile outline (projected), roughly metres"""
    phi, r = polar(P)
    s = phi / PHI
    m = P[:, 2] - zc(np.clip(s, -1.1, 1.1))
    H = Hx(s)
    return np.maximum(np.maximum(m - HU * H, -m - HL * H), (np.abs(s) - 1) * .5)


# ------------------------------------------------------------ surface helpers
def f_front(P):
    return f_body(P)


def surf_polar(phi, z, off=0.0, f=None):
    """point + normal on the head/torso surface at azimuth phi (0 = front), height z"""
    phi = np.atleast_1d(np.asarray(phi, float))
    z = np.broadcast_to(np.asarray(z, float), phi.shape)
    f = f or f_core_w
    O = np.stack([0 * phi, 0 * phi + CY, z], 1)
    D = np.stack([np.sin(phi), -np.cos(phi), 0 * phi], 1)
    P = ray_root(f, O, D, .95, .02, steps=60)
    N = normals(f, P, 3e-3)
    return P + N * off, N


def f_core_w(P):
    """core without limbs, with lip/eye/zipper padding (same as f_body near the head/torso)"""
    a = f_core(P) + wrinkle(P) * (np.abs(P[:, 0]) < .3)
    z = P[:, 2]
    phi, r = polar(P)
    s = phi / PHI
    hd = (z > 1.6) & (z < 2.5) & (np.abs(s) < 1.3)
    m = z - zc(np.clip(s, -1.2, 1.2))
    H = Hx(s)
    do = np.maximum(m - HU * H, -m - HL * H)
    do = np.sqrt(np.maximum(do, 0) ** 2 + (np.maximum(np.abs(s) - 1, 0) * .55) ** 2)
    a = a - np.where(hd, .020 * np.exp(-(do / .045) ** 2), 0)
    zz = zipw(z)
    a = a - np.where((P[:, 1] > 0) & (z > .7) & (z < 1.72), .012 * np.exp(-((np.abs(P[:, 0]) - zz) / .03) ** 2), 0)
    return a


# ------------------------------------------------------------ skeleton
def eye_frames():
    out = []
    for i, e in enumerate(EYE):
        O = np.array([[e[0], -1.2, e[2]]])
        P = ray_root(f_core_w, O, np.array([[0, 1.0, 0]]), 0, 1.2, steps=80)[0]
        N = normals(f_core_w, P[None], .02)[0].astype(float)
        fwd = N * .42 + np.array([0, -1, 0]) * .58          # look mostly ahead
        fwd /= np.linalg.norm(fwd)
        if i == 1:                                           # the right eye sags a little
            fwd = rot('x', 4) @ (rot('z', 3) @ fwd)
        up = np.array([0, 0, 1.0]) - fwd[2] * fwd
        up /= np.linalg.norm(up)
        x = np.cross(-fwd, up)                               # local x; -y = fwd, z = up
        M = np.stack([x, -fwd, up], 1)
        out.append((M, P.astype(float) + fwd * .006))
    return out


def hand_frame(side=1):
    """columns: fingers, thumb side, back of hand (left hand local -> world)"""
    x = AD
    y = np.array([0, -1.0, 0])
    z = -np.cross(x, y)      # back of the hand: outwards/up (the hand builder makes a right hand, so mirrored)
    M = np.stack([x, y, z], 1)
    if side < 0:
        M = np.diag([-1.0, 1, 1]) @ M
    t = WR * np.array([side, 1, 1])
    return M, t


def skeleton(joints, eyes):
    B = [('root', None, (0, 0, 0), (0, -.25, 0), (0, 0, 1)),
         ('hips', 'root', (0, .03, .74), (0, .03, .92), (0, -1, 0)),
         ('spine_01', 'hips', (0, .03, .92), (0, .035, 1.15), (0, -1, 0)),
         ('spine_02', 'spine_01', (0, .035, 1.15), (0, .035, 1.38), (0, -1, 0)),
         ('chest', 'spine_02', (0, .035, 1.38), (0, .02, 1.60), (0, -1, 0)),
         ('neck', 'chest', (0, .02, 1.60), (0, -.01, 1.78), (0, -1, 0)),
         ('head', 'neck', (0, -.01, 1.78), (0, -.045, 2.70), (0, -1, 0)),
         ('jaw', 'head', tuple(HINGE), (0, -.48, 1.76), (0, 0, 1)),
         ('bow', 'chest', (0, -.20, 1.55), (0, -.38, 1.55), (0, 0, 1)),
         ('zip_pull', 'spine_01', (0, .36, 1.135), (0, .37, 1.02), (0, 1, 0)),
         ('sock_camera', 'head', (0, -.30, 2.62), (0, -.45, 2.62), (0, 0, 1))]
    for i, s in enumerate('LR'):
        M, t = eyes[i]
        B.append((f'eye_{s}', 'head', t - (-M[:, 1]) * 0, t - M[:, 1] * .12, M[:, 2]))
    for side, s in ((1, 'L'), (-1, 'R')):
        m = np.array([side, 1, 1.0])
        p = [SH + AD * x for x in (0, ARM[0], ARM[0] + ARM[1], sum(ARM))]
        B.append((f'clavicle_{s}', 'chest', np.array([.08, .03, 1.52]) * m, p[0] * m, (0, -1, 0)))
        par = f'clavicle_{s}'
        for k, n in enumerate(('arm_1', 'arm_2', 'arm_3')):
            B.append((f'{n}_{s}', par, p[k] * m, p[k + 1] * m, (0, -1, 0)))
            par = f'{n}_{s}'
        M, t = hand_frame(side)
        B.append((f'hand_{s}', par, t, t + M[:, 0] * .16, M[:, 2]))
        B += hands.finger_bones(joints, M, t, side)
        B.append((f'sock_hand_{s}', f'hand_{s}', t + M[:, 0] * .15 - M[:, 2] * .05, t + M[:, 0] * .15 - M[:, 2] * .15, M[:, 0]))
        B += [(f'leg_1_{s}', 'hips', np.array([.185, .03, .70]) * m, np.array([.205, .015, .40]) * m, (0, -1, 0)),
              (f'leg_2_{s}', f'leg_1_{s}', np.array([.205, .015, .40]) * m, np.array([.222, .05, .115]) * m, (0, -1, 0)),
              (f'foot_{s}', f'leg_2_{s}', np.array([.222, .05, .115]) * m, np.array([.262, -.25, .05]) * m, (0, 0, 1)),
              (f'toe_{s}', f'foot_{s}', np.array([.262, -.25, .05]) * m, np.array([.283, -.43, .04]) * m, (0, 0, 1))]
    return Rig('Peeky', B)


def weights(P):
    """analytic smooth skinning of the plush body"""
    z = P[:, 2]
    ax = np.abs(P[:, 0])
    W = {}
    left = P[:, 0] > 0
    # arm coordinate
    t = (ax - SH[0]) * AD[0] + (z - SH[2]) * AD[2]
    d = np.sqrt((ax - SH[0] - t * AD[0]) ** 2 + (z - SH[2] - t * AD[2]) ** 2 + (P[:, 1] - SH[1]) ** 2)
    arm = smooth(-.02, .13, t) * (1 - smooth(.13, .20, d))
    arm = np.where(t > .16, (d < .22) * 1.0, arm)
    clav = smooth(-.20, .0, t) * (1 - smooth(.10, .24, d)) * (z > 1.25) * (1 - arm) * .75
    a1 = 1 - smooth(ARM[0] - .075, ARM[0] + .075, t)
    a3 = smooth(ARM[0] + ARM[1] - .07, ARM[0] + ARM[1] + .07, t)
    a2 = np.clip(1 - a1 - a3, 0, 1)
    # legs
    lx = smooth(.0, .11, ax)
    leg = (1 - smooth(.52, .80, z)) * lx * (1 - arm)
    foot = 1 - smooth(.10, .235, z)
    toe = foot * smooth(.205, .305, -P[:, 1])
    l2 = (1 - smooth(.32, .48, z)) * (1 - foot)
    l1 = np.clip(1 - l2 - foot, 0, 1)
    rest = np.clip(1 - arm - clav - leg, 0, 1)
    # spine chain
    knots = [('hips', .74), ('spine_01', 1.02), ('spine_02', 1.27), ('chest', 1.50), ('neck', 1.66), ('head', 1.80)]
    zs = [k[1] for k in knots]
    J = jawf(P)
    for i, (b, k) in enumerate(knots):
        w = np.ones(len(P), F)
        if i > 0:
            w *= smooth(zs[i - 1], k, z)
        if i < len(knots) - 1:
            w *= 1 - smooth(k, zs[i + 1], z)
        w = w * rest
        W[b] = w * (1 - J)
    W['jaw'] = rest * J
    for s, m in (('L', left), ('R', ~left)):
        W[f'clavicle_{s}'] = clav * m
        W[f'arm_1_{s}'] = arm * a1 * m
        W[f'arm_2_{s}'] = arm * a2 * m
        W[f'arm_3_{s}'] = arm * a3 * m
        W[f'leg_1_{s}'] = leg * l1 * m
        W[f'leg_2_{s}'] = leg * l2 * m
        W[f'foot_{s}'] = leg * (foot - toe) * m
        W[f'toe_{s}'] = leg * toe * m
    return W


# ------------------------------------------------------------ blendshape fields
def disp(P, key):
    P = np.asarray(P, np.float32)
    phi, r = polar(P)
    s = phi / PHI
    z = P[:, 2]
    J = jawf(P)
    out = np.zeros_like(P)
    hd = smooth(1.50, 1.72, z)
    if key == 'jaw_open':
        R = rot('x', 13)
        q = P - HINGE
        t = q @ R.T - q + np.array([0, -.045, -.150], F)
        out += J[:, None] * t
        # corners are pulled in, upper face stretches up a little
        c = np.exp(-((np.abs(s) - 1) / .28) ** 2) * np.exp(-((z - 2.17) / .16) ** 2)
        out[:, 2] -= c * .035
        up = (1 - J) * np.exp(-((z - 1.98) / .16) ** 2) * np.exp(-(s / .9) ** 4) * hd
        out[:, 2] += up * .022
        nk = np.exp(-((z - 1.60) / .10) ** 2) * np.exp(-(phi / 1.0) ** 2) * (J < .99)
        out[:, 2] -= .03 * nk * (1 - J)
    elif key == 'smile_wide':
        c = np.exp(-((np.abs(s) - 1.0) / .33) ** 2) * np.exp(-((z - 2.19) / .17) ** 2)
        tang = np.stack([np.cos(phi) * np.sign(phi), np.sin(phi) * np.sign(phi), 0 * phi], 1)
        rad = np.stack([np.sin(phi), -np.cos(phi), 0 * phi], 1)
        out += c[:, None] * (tang * .055 + np.array([0, 0, .085], F) + rad * .012)
        ck = np.exp(-((np.abs(s) - .78) / .22) ** 2) * np.exp(-((z - 2.27) / .09) ** 2)
        out += ck[:, None] * rad * .028
        mid = np.exp(-(s / .55) ** 2) * hd
        out[:, 2] -= mid * J * .035
        out[:, 2] += mid * (1 - J) * np.exp(-((z - 1.96) / .08) ** 2) * .018
    elif key == 'sad':
        c = np.exp(-((np.abs(s) - 1.0) / .42) ** 2) * np.exp(-((z - 2.17) / .22) ** 2)
        mid = np.exp(-(s / .50) ** 2) * np.exp(-((z - 1.87) / .20) ** 2) * hd
        tang = np.stack([np.cos(phi) * np.sign(phi), np.sin(phi) * np.sign(phi), 0 * phi], 1)
        out[:, 2] += -.285 * c + .085 * mid
        out -= c[:, None] * tang * .045
        # close the mouth a bit and let the forehead sag over the outer eye corners
        H = Hx(s)
        mc = z - zc(np.clip(s, -1, 1))
        inm = np.exp(-(mc / .13) ** 2) * (np.abs(s) < 1.1) * hd
        out[:, 2] += (J - .5) * .05 * inm * H
        fh = np.exp(-((z - 2.55) / .12) ** 2) * hd
        out[:, 2] -= fh * (.010 + .050 * smooth(.15, .5, np.abs(P[:, 0]))) * (P[:, 1] < .1)
        bl = np.exp(-((z - 1.50) / .12) ** 2) * (P[:, 1] < 0)
        out[:, 2] -= bl * .012
    return out


SHAPES = ('smile_wide', 'jaw_open', 'sad')


def skin_field(p, base=None):
    """weights + shape keys from the continuous fields; base = rigid anchor positions per vertex (else own)."""
    B = p.P if base is None else np.asarray(base, np.float32)
    p.W = weights(B)
    for k in SHAPES:
        p.keys[k] = p.P + disp(B, k)
    return p


# ------------------------------------------------------------ parts
def outline(n=72, off=0.0, grow=0.0):
    """closed loop around the opening: phi,z and surface point/normal. first half upper lip (left->right), then lower."""
    a = np.linspace(0, np.pi, n // 2, endpoint=False)
    s = np.concatenate([-np.cos(a), np.cos(a)])
    up = np.concatenate([np.ones(n // 2), np.zeros(n // 2)]).astype(bool)
    H = Hx(s)
    z = zc(s) + np.where(up, (HU + grow) * H, -(HL + grow) * H)
    P, N = surf_polar(s * PHI, z, off)
    return s, up, P, N


def fur_body(h=.0245):
    lo, hi = (-1.42, -.62, -.02), (1.42, .48, 2.76)
    cutd = lambda P: np.maximum(mouth_open(P) + .004, -(f_core_w(P) + .10))

    def zcut(P):
        z = P[:, 2]
        g = np.abs(P[:, 0]) - zipw(z) + .004
        return np.maximum(np.maximum(g, np.maximum(Z1 + .01 - z, z - Z2 + .01)), -(P[:, 1] - .10))

    def f(P):
        a = f_body(P)
        c = np.where(P[:, 1] < CY + .3, cutd(P), 1.0)
        a = np.maximum(a, -c)
        return np.maximum(a, -zcut(P))
    P, Q = surface_nets(f_body, lo, hi, h, relax=8)
    # cut the openings by removing cells fully inside, then snap the rim onto the outline
    c = np.minimum(np.where((P[:, 2] > 1.6) & (P[:, 1] < .1), mouth_open(P), 1), np.where(P[:, 1] > .1, zcut(P), 1))
    keep = ~(c[Q] < 0).all(1)
    Q = Q[keep]
    used = np.unique(Q)
    mp = np.full(len(P), -1)
    mp[used] = np.arange(len(used))
    P = P[used]
    c = c[used]
    Q = mp[Q]
    # move inner rim verts to the outline
    from scipy.sparse import coo_matrix
    ed = np.concatenate([Q[:, [0, 1]], Q[:, [1, 2]], Q[:, [2, 3]], Q[:, [3, 0]]])

    def op(X):
        return np.minimum(np.where((X[:, 2] > 1.6) & (X[:, 1] < .1), mouth_open(X), 1), np.where(X[:, 1] > .1, zcut(X), 1))
    ins = np.nonzero(c < 0)[0]
    X = P[ins]
    for _ in range(8):
        v = op(X)
        g = np.zeros_like(X)
        for a in range(3):
            d = np.zeros(3, F)
            d[a] = 2e-3
            g[:, a] = (op(X + d) - op(X - d)) / 4e-3
        g[:, 1] = 0
        X = X - (np.clip(v / ((g * g).sum(1) + 1e-3), -.01, .01))[:, None] * g
    P[ins] = project(f_body, X, 2)
    p = Part(P, Q, 'fur')
    return skin_field(p)


def lips():
    s, up, P, N = outline(96, off=.004)
    J = jawf(P)
    C = P
    p = sweep(C, .0195, 8, 'felt_lip', closed=True, normals_=N, flat=.80)
    return skin_field(p, np.repeat(P, 8, 0))


def lip_stitches():
    """big hand stitches around the lips; some torn, some still spanning the mouth"""
    out = []
    n = 44
    a = (np.arange(n) + .5) / n * np.pi
    for upper in (True, False):
        s = -np.cos(a) * .985
        H = Hx(s)
        z = zc(s) + (HU if upper else -HL) * H
        P, N = surf_polar(s * PHI, z)
        T = np.gradient(P, axis=0)
        T /= np.linalg.norm(T, axis=1, keepdims=True)
        O = np.cross(N, T) * (1 if upper else -1)       # away from the mouth?
        for i in range(n):
            o = O[i]
            ctr = np.array([0, 0, zc(0.0)])
            if (o[2] > 0) != upper:
                o = -o
            if i % 2 == 1 and rng.random() < .8:
                continue
            tl = T[i] * rng.uniform(-.006, .006)
            q = [P[i] + o * .036 - N[i] * .010, P[i] + o * .030 + N[i] * .012, P[i] + N[i] * .026 + tl, P[i] - o * .020 + N[i] * .012 + tl,
                 P[i] - o * .026 - N[i] * .02 + tl]
            c, r = catmull(np.array(q), np.full(len(q), .0042), 2)
            t = sweep(c, r, 4, 'thread')
            skin_field(t, np.repeat(P[i][None], len(t.P), 0))
            out.append(t)
            if rng.random() < .42 and abs(s[i]) < .93:      # torn thread end hanging from the hole
                L = rng.uniform(.03, .085)
                d = np.array([rng.uniform(-.4, .4), -.30, -1.0]) if upper else np.array([rng.uniform(-.6, .6), -.9, -.7])
                d = d / np.linalg.norm(d)
                b = P[i] - o * .012 + N[i] * .022
                q = [b, b + d * L * .3 + N[i] * .010, b + d * L * .65 + T[i] * rng.uniform(-.015, .015), b + d * L + T[i] * rng.uniform(-.03, .03)]
                c, r = catmull(np.array(q), np.array([.0040, .0038, .0034, .0024]), 2)
                t = sweep(c, r, 4, 'thread')
                skin_field(t, np.repeat(P[i][None], len(t.P), 0))
                out.append(t)
    # surviving stitches still spanning the mouth near the corners
    for s0, ds in ((-.955, .012), (-.90, -.02), (-.84, .02), (.86, -.025), (.925, .015), (.965, 0)):
        H = Hx(np.array([s0, s0 + ds]))
        Pu, Nu = surf_polar([s0 * PHI], zc(s0) + HU * H[0], .016)
        Pl, Nl = surf_polar([(s0 + ds) * PHI], zc(s0 + ds) - HL * H[1], .016)
        k = np.linspace(0, 1, 7)[:, None]
        c = Pu * (1 - k) + Pl * k + Nu * .008 * np.sin(np.pi * k)
        t = sweep(c, .0044, 5, 'thread')
        b = np.repeat(Pu * (1 - k) + Pl * k, 5, 0)
        # weights blend linearly between both lips
        kk = np.repeat(k[:, 0], 5)
        wu, wl = weights(Pu), weights(Pl)
        t.W = {b_: wu[b_][0] * (1 - kk) + wl[b_][0] * kk for b_ in wu}
        for key in SHAPES:
            du, dl = disp(Pu, key), disp(Pl, key)
            t.keys[key] = t.P + du * (1 - kk)[:, None] + dl * kk[:, None]
        out.append(t)
    return out


def pull_threads():
    """taut cords that hoist the mouth corners up to knots at the temples"""
    out = []
    for sx in (-1, 1):
        ends = [(1.06, 2.500), (1.30, 2.560), (1.52, 2.470)] if sx > 0 else [(1.04, 2.530), (1.27, 2.585), (1.50, 2.45)]
        for j, (se, ze) in enumerate(ends):
            s0 = sx * (.955 + .025 * j)
            z0 = zc(s0) + .012 - .010 * j
            n = 12
            k = np.linspace(0, 1, n)
            ph = PHI * (s0 + (sx * se - s0) * k)
            z = z0 + (ze - z0) * k
            P, N = surf_polar(ph, z)
            # straighten: a taut cord cuts across hollows
            line = P[:1] + (P[-1:] - P[:1]) * k[:, None]
            off = np.maximum(((line - P) * N).sum(1), 0.010) + .008
            C = P + N * off[:, None]
            C[0] = P[0] - N[0] * .01
            C[-1] = P[-1] - N[-1] * .01
            c, r = catmull(C, np.full(n, .0060), 2)
            t = sweep(c, r, 6, 'cord')
            cb, _ = catmull(P, np.zeros(n), 2)
            skin_field(t, np.repeat(cb, 6, 0))
            out.append(t)
            # knot + loose ends
            kb = boxsphere(3, 'cord')
            kb.P = kb.P / np.linalg.norm(kb.P, axis=1, keepdims=True) * np.array([.017, .013, .015]) + P[-1] + N[-1] * .008
            kb.L = kb.P.copy()
            skin_field(kb, np.repeat(P[-1:], len(kb.P), 0))
            out.append(kb)
            for q in range(2):
                d = np.array([sx * rng.uniform(.1, .6), rng.uniform(-.5, .5), rng.uniform(-.9, .1)])
                L = rng.uniform(.04, .08)
                b = P[-1] + N[-1] * .012
                c, r = catmull(np.array([b, b + N[-1] * .02 + d * L * .4, b + N[-1] * .016 + d * L * .8 - np.array([0, 0, .012])]),
                               np.array([.0055, .005, .0035]), 4)
                t = sweep(c, r, 5, 'cord')
                skin_field(t, np.repeat(P[-1:], len(t.P), 0))
                out.append(t)
        # puckered corner: cross stitch
        P, N = surf_polar([sx * PHI * 1.0], zc(1.0), .012)
        for a in (-35, 38, 5):
            d = np.array([0, np.sin(np.radians(a)), np.cos(np.radians(a))])
            d = d - (d @ N[0]) * N[0]
            c, r = catmull(np.array([P[0] - d * .040 - N[0] * .015, P[0] - d * .02 + N[0] * .010, P[0] + d * .02 + N[0] * .010, P[0] + d * .040 - N[0] * .015]),
                           np.full(4, .0052), 3)
            t = sweep(c, r, 5, 'cord')
            skin_field(t, np.repeat(P, len(t.P), 0))
            out.append(t)
    return out


def mouth_bag():
    s, up, P, N = outline(72, off=-.004, grow=-.009)
    n = len(s)
    rings = []
    ctr = np.array([0, .10, 1.95])
    sizes = [(0, 0), (.10, .35), (.28, .75), (.52, 1.0), (.78, 1.0), (.95, .8), (1.0, .3)]
    back = np.stack([s * .30, 0 * s + .16, 1.93 + np.where(up, .13, -.13) * Hx(s)], 1)
    for i, (t, w) in enumerate(sizes):
        c = P * (1 - t) + back * t
        # balloon up/down so the cavity is roomier than the lips
        c[:, 2] += np.where(up, 1, -1) * w * .075 * Hx(s) * (1 - t * .5)
        if i == len(sizes) - 1:
            c = ctr + (c - ctr) * np.array([.35, 1, .35])
        rings.append(c)
    R = np.stack(rings)
    k = len(sizes)
    idx = np.arange(k * n).reshape(k, n)
    Fq = []
    for i in range(k - 1):
        for j in range(n):
            Fq.append((idx[i, j], idx[i, (j + 1) % n], idx[i + 1, (j + 1) % n], idx[i + 1, j]))
    Fq.append(tuple(idx[-1]))
    U = np.zeros((k, n, 3))
    U[..., 0] = s
    U[..., 1] = np.linspace(0, 1, k)[:, None]
    U[..., 2] = up
    p = Part(R.reshape(-1, 3), Fq, 'throat', U=U.reshape(-1, 3))
    base = np.repeat(P[None], k, 0).reshape(-1, 3)
    skin_field(p, base)
    # deeper rings follow the jaw less
    d = np.repeat(np.linspace(0, 1, k), n)
    f = 1 - .55 * d
    j = p.W['jaw'] * f
    p.W['head'] = p.W['head'] + p.W['jaw'] - j
    p.W['jaw'] = j
    p.keys = {q: p.P + (v - p.P) * f[:, None] for q, v in p.keys.items()}
    return p


def tooth(kind, w, h, d, n=4):
    """one human-like tooth. local: x width, y depth (-y = front), z down = crown (root at 0, tip at -h)"""
    p = boxsphere(n, 'tooth')
    u = p.P.astype(float)
    # superellipsoid rounding
    e = 5.0
    r = (np.abs(u) ** e).sum(1) ** (1 / e)
    u = u / r[:, None]
    x, y, z = u.T
    t = (1 - z) / 2                      # 0 root .. 1 tip
    gum = 1 - smooth(0, .55, t)
    X = x * w * .5 * (1 - .16 * gum)
    Y = y * d * .5
    if kind == 'incisor':
        Y = Y * (1 - .62 * smooth(.25, 1.0, t)) - d * .10 * np.sin(np.pi * np.clip(t, 0, 1)) + d * .08 * smooth(.5, 1, t)
        Z = -h * t + h * .025 * np.cos(x * 5.5) * (t > .9)
    elif kind == 'canine':
        Y = Y * (1 - .55 * smooth(.25, 1.0, t)) - d * .16 * np.sin(np.pi * np.clip(t, 0, 1)) * (1 - x * x * .6)
        Z = -h * t * (1 - .22 * np.abs(x) * smooth(.5, 1, t))
        X = X * (1 - .18 * smooth(.6, 1, t))
    else:                                 # molars: broad with cusps
        Y = Y * 1.25 * (1 - .10 * smooth(.4, 1.0, t))
        Z = -h * t + smooth(.85, 1, t) * h * .07 * (np.cos(x * 6.3) * .6 + np.cos(y * 6.3) * .6)
    p.P = np.stack([X, Y, Z], 1).astype(np.float32)
    p.L = p.P.copy()
    p.U = np.stack([x, t, y], 1).astype(np.float32)
    return p


def teeth():
    out = []
    gums = []
    tid = 0
    for upper in (True, False):
        for row in (0, 1):
            wid = [.066, .055, .056, .054, .054, .060, .058, .054, .050, .046, .042] if upper else [.050, .050, .053, .052, .053, .058, .060, .056, .052, .048, .044]
            hgt = [1.0, .93, 1.04, .90, .86, .80, .74, .66, .58, .50, .42]
            kinds = ['incisor', 'incisor', 'canine', 'molar', 'molar'] + ['molar'] * 6
            inset = .040 if row == 0 else .105
            if row:
                wid = [w * .80 for w in wid]
            # walk along the arc in both directions
            sg = np.linspace(-1, 1, 201)
            G, Ng = surf_polar(sg * PHI, zc(sg) + (HU if upper else -HL) * Hx(sg), -inset)
            ln = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(G, axis=0), axis=1))])
            ln -= np.interp(0, sg, ln)
            for sx in (-1, 1):
                pos = 0.0
                for i, (w, hh, kd) in enumerate(zip(wid, hgt, kinds)):
                    c = sx * (pos + w / 2)
                    pos += w * .985
                    s = np.interp(c, ln, sg)
                    if abs(s) > .90:
                        break
                    P = np.array([np.interp(c, ln, G[:, a]) for a in range(3)])
                    N = np.array([np.interp(c, ln, Ng[:, a]) for a in range(3)])
                    N[2] = 0
                    N /= np.linalg.norm(N)
                    tx = np.cross(np.array([0, 0, 1.0]), N)
                    H = float(Hx(np.array([s]))[0])
                    h = (.116 if upper else .098) * hh ** .5 * (H ** .75) * (1 if row == 0 else .80)
                    t = tooth(kd, w * 1.0, h, .036 if kd != 'molar' else .046, 4 if row == 0 else 2)
                    j = rng.normal(0, 1, 6)
                    A = rot('y', j[0] * 2.6) @ rot('x', j[1] * 3.5 + (-6 if row == 0 else 14)) @ rot('z', j[2] * 5.0)
                    if not upper:
                        A = rot('y', j[0] * 3.0) @ rot('x', j[1] * 4 + (5 if row == 0 else -12)) @ rot('z', j[2] * 6) @ np.diag([1, 1, -1.0])
                    M = np.stack([tx, -N, [0, 0, 1.0]], 1)
                    base = P + np.array([0, 0, .016 if upper else -.016]) + N * j[3] * .0025
                    t.U[:, 2] = tid
                    tid += 1
                    t.xf(M @ A, base)
                    t.L = np.concatenate([t.L[:, :2], np.full((len(t.P), 1), tid * 1.37)], 1)
                    wp, _ = surf_polar([s * PHI], zc(s) + (HU if upper else -HL) * H)
                    skin_field(t, np.repeat(wp, len(t.P), 0))
                    t.kind = 'u' if upper else 'l'
                    out.append(t)
            # gum: fat scalloped roll
            sg = np.linspace(-.955, .955, 110)
            Hh = Hx(sg)
            wp, _ = surf_polar(sg * PHI, zc(sg) + (HU if upper else -HL) * Hh)
            G, Ng = surf_polar(sg * PHI, zc(sg) + (HU if upper else -HL) * Hh, -inset - .002)
            lnn = np.interp(sg, np.linspace(-1, 1, 201), ln)
            cw = np.cumsum([0] + [w * .985 for w in wid])
            cen = np.concatenate([-(cw[1:] + cw[:-1])[::-1] / 2, (cw[1:] + cw[:-1]) / 2])
            dd = np.abs(lnn[:, None] - cen[None]).min(1)
            sc = smooth(0, .026, dd)                         # 0 at tooth centre, 1 between teeth
            sgn = 1 if upper else -1
            C = G + np.stack([0 * sg, 0 * sg, sgn * (.012 - .010 * sc)], 1)
            rad = (.026 + .007 * sc) * (.55 + .45 * Hh) * (1 if row == 0 else .75)
            g = sweep(C, rad, 9, 'gum', normals_=np.tile([0, 0, 1.0], (len(sg), 1)), flat=1.15)
            g.U[:, 2] = np.repeat(sc, 9)
            skin_field(g, np.repeat(wp, 9, 0))
            gums.append(g)
    return out, gums


def tongue():
    n, m = 12, 12
    C = np.array([[0, .13, 1.80], [0, .02, 1.815], [0, -.12, 1.80], [0, -.25, 1.785], [0, -.335, 1.785]])
    c, r = catmull(C, np.array([.06, .115, .125, .105, .045]), 3)
    p = sweep(c, r, 12, 'tongue', normals_=np.tile([0, 0, 1.0], (len(c), 1)), flat=.36)
    x = p.P[:, 0]
    p.P[:, 2] -= .010 * np.exp(-(x / .012) ** 2) * (p.P[:, 2] > np.repeat(c[:, 2], 12))
    base = np.tile(surf_polar([0], zc(0) - HL)[0], (len(p.P), 1))
    skin_field(p, base)
    back = np.repeat(np.linspace(.55, 0, len(c)), 12)
    j = p.W['jaw']
    p.W['head'] += j * back
    p.W['jaw'] = j * (1 - back)
    return p


def eyes():
    """camera lens eyes. local frame: -y forward, z up"""
    out = []
    fr = eye_frames()
    for ei, (M, t) in enumerate(fr):
        bone = 'eye_' + 'LR'[ei]
        loc = []
        # stitched button rim (part of the face -> head bone)
        rim = lathe([(.098, -.05), (.099, .020), (.104, .032), (.112, .036), (.119, .031), (.125, .026), (.134, .026), (.142, .032), (.150, .034),
                     (.158, .028), (.163, .014), (.162, -.002), (.155, -.05)], 36, 'button')
        loc.append((rim, 'head'))
        for k in range(8):
            a = np.radians(22.5 + 45 * k + rng.uniform(-3, 3))
            d = np.array([np.cos(a), 0, np.sin(a)])
            o = np.array([-np.sin(a), 0, np.cos(a)])
            f = np.array([0, -1.0, 0])
            for q in (-1, 1):
                sh = o * q * .0065
                pts = [d * .130 + f * .012 + sh, d * .133 + f * .036 + sh, d * .150 + f * .043 + sh * .9, d * .170 + f * .026 + sh * .8, d * .184 + f * .006 + sh * .5,
                       d * .188 - f * .03 + sh * .4]
                c, r = catmull(np.array(pts), np.full(6, .0046), 1)
                loc.append((sweep(c, r, 4, 'thread'), 'head'))
        # barrel
        bar = lathe([(.094, -.05), (.094, .030), (.0945, .046), (.0965, .049), (.0965, .070), (.0955, .074),
                     (.0915, .079), (.0860, .0795), (.0810, .078), (.0800, .074), (.0770, .066), (.0700, .0600), (.0690, .050), (.0620, .044), (.0600, .036),
                     (.0600, .026)], 40, 'barrel')
        loc.append((bar, bone))
        # REC ring: thin glowing torus
        th = np.linspace(0, 2 * np.pi, 7)[:-1]
        rec = lathe([(.0655 + .0034 * np.cos(q), .0515 + .0034 * np.sin(q)) for q in th], 40, 'emi_rec', closed=True)
        loc.append((rec, bone))
        # pupil: deep dark element behind the blades
        pup = lathe([(.060, .030), (.055, .012), (.045, .004), (.030, .006), (.015, .010), (.0008, .011)], 32, 'lens_inner')
        loc.append((pup, bone))
        # aperture blades
        nb = 8
        for b in range(nb):
            def blade(open_r, b=b):
                # crescent blade: inner edge tangent to a circle of open_r, outer edge under the housing
                a0 = 2 * np.pi * b / nb
                P = np.zeros((7, 3, 3))
                for i, u in enumerate(np.linspace(-.62, .80, 7)):
                    base = np.array([open_r * math.cos(a0), open_r * math.sin(a0)])
                    tang = np.array([-math.sin(a0), math.cos(a0)])
                    e = base + tang * u * (.075 - .25 * open_r) + np.array([math.cos(a0), math.sin(a0)]) * (u * u) * .011
                    ang = math.atan2(e[1], e[0])
                    o_ = np.array([math.cos(ang), math.sin(ang)]) * .0615
                    for j, k in enumerate((0, .45, 1)):
                        q = e * (1 - k) + o_ * k
                        if np.linalg.norm(q) > .0615:
                            q = q / np.linalg.norm(q) * .0615
                        P[i, j] = (q[0], -(.0345 - .0016 * (u + .2) / 1.4 - .0025 * k), q[1])
                return P
            p0, p1 = blade(.036), blade(.011)
            g = grid(p0, 'blade', flip=False)
            g.keys['lens_iris'] = grid(p1, 'blade').P
            g.U[:, 2] = b
            loc.append((g, bone))
        # front glass
        R0, sag = .0800, .016
        prof = [(max(R0 * np.sin(a) / np.sin(1.0), .0006), .067 + sag * (np.cos(a) - np.cos(1.0)) / (1 - np.cos(1.0))) for a in np.linspace(1.0, 0.0, 8)]
        loc.append((lathe(prof, 40, 'glass'), bone))
        for p, b in loc:
            p.L = p.P.copy()
            if ei == 1:
                p.L[:, 1] += 5        # different noise per eye
            has = dict(p.keys)
            p.keys = {}
            P0 = p.P.copy()
            p.xf(M, t)
            for k, v in has.items():
                p.keys[k] = v @ M.T.astype(np.float32) + t.astype(np.float32)
            p.rigid(b)
            # the whole eye rides on the face shapes as a rigid piece
            for k in SHAPES:
                dv = disp(t[None].astype(np.float32), k)[0]
                p.keys[k] = p.P + dv
            out.append(p)
    return out


def bowtie():
    """small tattered party bow under the chin"""
    out = []
    P, N = surf_polar([0], 1.545, .0)
    o = P[0] + np.array([0, -.030, 0])
    A = rot('y', -7)                       # hangs crooked
    n, m = 11, 9
    for sx in (-1, 1):
        G = np.zeros((n, m, 3))
        Nn = np.zeros_like(G)
        for i, u in enumerate(np.linspace(0, 1, n)):
            for j, v in enumerate(np.linspace(-1, 1, m)):
                w = .020 + .064 * smooth(0, .75, u) - .008 * smooth(.85, 1, u)
                x = .016 + .148 * u
                puff = .034 * np.sin(np.pi * min(u, 1) ** .8) * (1 - .55 * v * v)
                fold = .008 * np.cos(v * 7.5) * (1 - u) ** .8
                G[i, j] = (sx * x, -puff - fold, v * w)
        # tattered outer edge
        jag = np.array([0, .012, -.016, .010, -.004, .014, -.022, .006, 0]) * (1 if sx > 0 else -1.0)
        G[-1, :, 0] += sx * jag
        G[-2, :, 0] += sx * jag * .3
        front = G.copy()
        back = G.copy()
        back[..., 1] = -back[..., 1] * .55 + .006
        U = np.zeros_like(G)
        U[..., 0] = np.linspace(0, 1, n)[:, None]
        U[..., 1] = np.linspace(0, 1, m)[None]
        for q, fl in ((front, sx > 0), (back, sx < 0)):
            g = grid(q, 'bow', U=U, flip=fl)
            out.append(g)
    kn = boxsphere(4, 'bow')
    r = np.linalg.norm(kn.P, axis=1, keepdims=True)
    kn.P = (kn.P / r ** .8 * np.array([.030, .030, .034])).astype(np.float32) + np.array([0, -.012, 0], F)
    kn.U = np.stack([kn.P[:, 0] * 5 + .5, kn.P[:, 2] * 5 + .5, 0 * r[:, 0]], 1)
    out.append(kn)
    for sx, L, a in ((-1, .135, 20), (1, .100, -26)):       # two ribbon tails, one torn short
        G = np.zeros((9, 5, 3))
        for i, u in enumerate(np.linspace(0, 1, 9)):
            for j, v in enumerate(np.linspace(-1, 1, 5)):
                jag = (.022 * (abs(v)) if sx < 0 else .02 * math.sin(v * 4 + 1)) * (u > .95)
                G[i, j] = (v * (.013 + .013 * u), -.012 - .012 * math.sin(u * 5), -.02 - L * u + jag)
        G = G @ rot('y', a).T
        U = np.zeros_like(G)
        U[..., 0] = np.linspace(0, 1, 9)[:, None]
        U[..., 1] = np.linspace(0, 1, 5)[None]
        U[..., 2] = 1
        g = grid(G, 'bow', U=U, thick=.003, normal=np.tile([0, -1.0, 0], (9, 5, 1)))
        out.append(g)
    for p in out:
        p.L = p.P.copy()
        p.xf(A, o)
        p.rigid('bow')
        d = {k: disp(o[None].astype(np.float32), k)[0] for k in SHAPES}
        p.keys['jaw_open'] = p.P + d['jaw_open'] + np.array([0, -.035, -.055], F)
    return out


PA0, PAU, PZ0, PZH = .46, .33, 1.335, .072


def patch_geo():
    """faded name patch, chest left, one corner peeling"""
    n, m = 13, 9
    G = np.zeros((n, m, 3))
    Nn = np.zeros_like(G)
    us = np.linspace(-1, 1, n)
    vs = np.linspace(-1, 1, m)
    ph = PA0 + us * PAU
    for j, v in enumerate(vs):
        z = PZ0 + v * PZH + .035 * us * .35
        P, N = surf_polar(ph, z, .006)
        G[:, j] = P
        Nn[:, j] = N
    uu, vv = np.meshgrid(us, vs, indexing='ij')
    lift = smooth(.70, 1.4, (uu * .7 - vv * .7)) * .035
    G += Nn * lift[..., None]
    G[..., 2] -= lift * .3
    U = np.stack([(uu + 1) / 2, (vv + 1) / 2, 0 * uu], -1)
    p = grid(G, 'patch', U=U, flip=False, thick=.004, normal=Nn)
    skin_field(p, np.concatenate([G.reshape(-1, 3)] * 2))
    st = []
    for (a, b, k) in [((-1, -1), (1, -1), 9), ((1, -1), (1, 1), 6), ((1, 1), (-1, 1), 9), ((-1, 1), (-1, -1), 6)]:
        for i in range(k):
            q = (i + .5) / k
            u = a[0] + (b[0] - a[0]) * q
            v = a[1] + (b[1] - a[1]) * q
            if u * .7 - v * .7 > .72:
                continue             # torn stitches at the peeling corner
            c = []
            for e in (.90, .94, 1.03, 1.06):
                uu_, vv_ = (u, v * e) if a[1] == b[1] else (u * e, v)
                P, N = surf_polar([PA0 + uu_ * PAU], PZ0 + vv_ * PZH + .035 * uu_ * .35, .014 if e in (.94, 1.03) else -.002)
                c.append(P[0])
            c, r = catmull(np.array(c), np.full(4, .0034), 2)
            t = sweep(c, r, 4, 'thread')
            skin_field(t)
            st.append(t)
    return [p] + st


def zipper():
    out = []
    zz = np.linspace(Z0, Z2, 44)
    yb = lambda x, z: ray_root(f_core_w, np.stack([x, 0 * x + 1.0, z], 1), np.tile([0, -1.0, 0], (len(x), 1)), 0, 1.1, steps=60)
    for sx in (-1, 1):
        w = zipw(zz)
        G = np.zeros((len(zz), 4, 3))
        Nn = np.zeros_like(G)
        for j, o in enumerate((.030, .018, .007, .001)):
            x = sx * (w + o)
            P = yb(x, zz)
            N = normals(f_core_w, P, 3e-3)
            fl = np.array([.004, .007, .008, .006])[j] + (w / .05) * np.array([0, .006, .016, .020])[j]
            G[:, j] = P + N * fl[:, None]
            Nn[:, j] = N
        U = np.zeros_like(G)
        U[..., 0] = np.linspace(0, 1, 4)[None]
        U[..., 1] = zz[:, None]
        t = grid(G, 'ziptape', U=U, thick=.004, normal=Nn)
        skin_field(t, np.concatenate([G.reshape(-1, 3)] * 2))
        out.append(t)
        # metal teeth
        k = 46
        zt = np.linspace(Z0 + .006, Z2 - .01, k) + (0 if sx > 0 else .5 * (Z2 - Z0) / k)
        w = zipw(zt)
        P = yb(sx * (w + .001), zt)
        N = normals(f_core_w, P, 3e-3)
        P = P + N * (.007 + w / .05 * .020)[:, None]
        for i in range(k):
            b = boxsphere(1, 'metal')
            b.smooth = False
            b.P = b.P * np.array([.0062, .0045, .0034], F)
            nn = N[i] / np.linalg.norm(N[i])
            z_ = np.array([0, 0, 1.0]) - nn[2] * nn
            z_ /= np.linalg.norm(z_)
            b.L = b.P.copy()
            b.xf(np.stack([np.cross(nn, z_), nn, z_], 1), P[i] - np.array([sx * .002, 0, 0]))
            skin_field(b, np.repeat(P[i:i + 1], len(b.P), 0))
            out.append(b)
    # slider + pull tab
    P = yb(np.array([0.0]), np.array([Z1 - .012]))[0]
    N = normals(f_core_w, P[None], 3e-3)[0]
    b = boxsphere(4, 'metal')
    r = np.linalg.norm(b.P, axis=1, keepdims=True)
    b.P = b.P / r ** .6 * np.array([.020, .010, .024], F)
    b.xf(np.eye(3), P + N * .014)
    skin_field(b, np.repeat(P[None], len(b.P), 0))
    out.append(b)
    th = np.linspace(0, 2 * np.pi, 21)[:-1]
    C = np.stack([.015 * np.sin(th), 0 * th + .012, -.055 - .055 * np.cos(th) * 1.0], 1)
    C[:, 0] *= 1 + .35 * np.clip(-(C[:, 2] + .055) / .055, 0, 1)
    tab = sweep(C, .0045, 6, 'metal', closed=True)
    tab.xf(np.eye(3), P + N * .016 + np.array([0, 0, .012]))
    tab.rigid('zip_pull')
    out.append(tab)
    # darkness inside
    n = 40
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    zt = (Z1 + Z2) / 2 + (Z2 - Z1) / 2 * np.cos(a)
    x = np.sign(np.sin(a)) * zipw(zt)
    P = yb(x, zt)
    P[:, 1] -= .002
    R = [P, P - np.array([0, .05, 0]) + np.stack([np.sign(np.sin(a)) * .015, 0 * a, 0 * a], 1), P - np.array([0, .13, 0])]
    q = np.concatenate(R)
    Fq = []
    for i in range(2):
        for j in range(n):
            Fq.append((i * n + j, i * n + (j + 1) % n, (i + 1) * n + (j + 1) % n, (i + 1) * n + j))
    Fq.append(tuple(2 * n + j for j in range(n)))
    v = Part(q, Fq, 'void')
    skin_field(v, np.concatenate([P] * 3))
    out.append(v)
    return out


def cuffs():
    """stitched felt cuffs where the plush sleeve meets the porcelain wrist"""
    out = []
    for side in (1, -1):
        L = sum(ARM)
        m = np.array([side, 1, 1.0])
        ax = AD * m
        prof = [(.050, -.060), (.064, -.052), (.0735, -.034), (.0745, -.018), (.0725, -.004), (.066, .006), (.057, .006), (.050, -.004), (.046, -.03)]
        c = lathe(prof, 28, 'cuff')
        c.L = c.P.copy()
        y = -ax
        x = np.array([0, 1.0, 0])
        M = np.stack([x, y, np.cross(x, y)], 1)
        c.xf(M, WR * m - ax * .012)
        c.rigid('arm_3_' + ('L' if side > 0 else 'R'))
        out.append(c)
        for k in range(12):
            a = 2 * np.pi * k / 12 + .1
            d = np.array([np.cos(a), 0, np.sin(a)])
            f = np.array([0, -1.0, 0])
            pts = [d * .070 + f * -.018, d * .0795 + f * -.024, d * .079 + f * -.050, d * .066 + f * -.066]
            cc, r = catmull(np.array(pts), np.full(4, .0036), 2)
            t = sweep(cc, r, 4, 'thread')
            t.xf(M, WR * m - ax * .012)
            t.rigid('arm_3_' + ('L' if side > 0 else 'R'))
            out.append(t)
    return out


def hands_geo():
    out = []
    joints = None
    for side in (1, -1):
        ps, joints = hands.build(HANDLEN, .0056, long=1.22, side=side, sides=12)
        M, t = hand_frame(side)
        for p in ps:
            p.L = p.P.copy()
            if side < 0:
                p.L[:, 1] += 1.0
            p.U = np.zeros((len(p.P), 3)) + [side, 0, 0]
            out.append(p.xf(M, t))
    return out, joints


def seam_threads():
    """visible ladder stitches on the plush seams (forehead, side of the head, shoulder ring)"""
    out = []
    def st(Pa, Pb, N, r=.0036, base=None):
        c = np.array([Pa - N * .004, Pa * .75 + Pb * .25 + N * .009, Pa * .25 + Pb * .75 + N * .009, Pb - N * .004])
        c, rr = catmull(c, np.full(4, r), 2)
        t = sweep(c, rr, 4, 'thread')
        skin_field(t, np.repeat(((Pa + Pb) / 2)[None], len(t.P), 0))
        out.append(t)
    # forehead repair scar: slanted, between the eyes to the crown
    k = np.linspace(0, 1, 11)
    for i, q in enumerate(k):
        x = .03 + .10 * q
        z = 2.46 + .20 * q
        O = np.array([[x - .022, -1.2, z + .010], [x + .022, -1.2, z - .006], [x, -1.2, z]])
        P = ray_root(f_core_w, O, np.tile([0, 1.0, 0], (3, 1)), 0, 1.5, steps=100)
        N = normals(f_core_w, P[2:], 3e-3)[0]
        st(P[0], P[1], N)
    return out


def smile_panel():
    """closed friendly felt mouth for the 1996 / daytime version: fills the opening, hides teeth"""
    n, m = 41, 7
    s = -np.cos(np.linspace(0, np.pi, n)) * .995
    G = np.zeros((n, m, 3))
    Nn = np.zeros_like(G)
    U = np.zeros_like(G)
    for j, v in enumerate(np.linspace(0, 1, m)):
        H = Hx(s)
        z = zc(s) - HL * H + (HU + HL) * H * v
        P, N = surf_polar(s * PHI, z, -.002)
        G[:, j] = P + N * (.012 * np.sin(np.pi * v) * H)[:, None]
        U[:, j] = np.stack([s, 0 * s + v, H], 1)
    p = grid(G, 'smilefelt', U=U)
    return skin_field(p)
