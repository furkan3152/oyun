"""Articulated porcelain mannequin hand (left hand), shared by Peeky and the mannequins.
Local frame: +x = finger direction, +y = thumb side, +z = back of the hand. Origin = wrist centre. Unit = hand length 1."""
from ow import *

FN = ['thumb', 'index', 'middle', 'ring', 'pinky']


def layout(long=1.0):
    """joint positions per finger (4 points) and radii, in units of hand length ~ 1 (middle finger tip at x~1)."""
    J = {}
    #            base                dir (x,y,z)           lengths (3)          radii
    spec = {
        'index': ((.440, .125, .010), (1, .075, 0), (.205, .135, .105), (.043, .037, .031, .021)),
        'middle': ((.460, .040, .018), (1, .012, 0), (.230, .155, .115), (.045, .038, .032, .021)),
        'ring': ((.440, -.045, .012), (1, -.055, 0), (.215, .145, .110), (.043, .036, .030, .020)),
        'pinky': ((.400, -.122, -.004), (1, -.130, 0), (.165, .110, .090), (.037, .031, .026, .018)),
    }
    for f, (b, d, ls, r) in spec.items():
        d = np.array(d, float)
        d /= np.linalg.norm(d)
        p = [np.array(b, float)]
        k = 1 + (long - 1) * 1.0
        for i, l in enumerate(ls):
            dd = d + np.array([0, 0, -.05 * (i + .4)])
            dd /= np.linalg.norm(dd)
            p.append(p[-1] + dd * l * k)
        J[f] = (p, r)
    p = [np.array([.115, .105, -.035])]
    for l, dd in ((.175, (.72, .66, -.22)), (.150, (.86, .48, -.16)), (.125, (.95, .30, -.10))):
        dd = np.array(dd) / np.linalg.norm(dd)
        p.append(p[-1] + dd * l * (1 + (long - 1) * .5))
    J['thumb'] = (p, (.056, .046, .039, .025))
    return J


def phalanx(a, d, up, sd, ra, rb, L, last, sides):
    """clean lathe segment with rounded lips and hollow cups; the last one gets a pad and a nail"""
    g = .10 * ra
    rm = (ra + rb) * .455
    if not last:
        pr = [(.45 * ra, .55 * ra), (.80 * ra, .22 * ra), (.93 * ra, g + .02 * ra), (1.0 * ra, g + .10 * ra), (1.02 * ra, g + .28 * ra),
              (rm * 1.03, L * .40), (rm, L * .58), (rb * 1.06, L - .55 * rb), (rb * 1.09, L - .24 * rb), (rb * 1.04, L - .10 * rb),
              (rb * .92, L - .06 * rb), (rb * .80, L - .16 * rb), (rb * .45, L - .5 * rb)]
    else:
        pr = [(.45 * ra, .55 * ra), (.80 * ra, .22 * ra), (.93 * ra, g + .02 * ra), (1.0 * ra, g + .10 * ra), (1.0 * ra, g + .30 * ra),
              (.93 * ra, L * .36), (.93 * ra, L * .48), (.90 * ra, L * .60), (.83 * ra, L * .72), (.72 * ra, L * .83),
              (.55 * ra, L * .92), (.33 * ra, L * .98), (.08 * ra, L * 1.0)]
    p = lathe(pr, sides, 'porcelain')
    # lathe: local x,z radial, axis -y
    x, z, t = p.P[:, 0], p.P[:, 2], -p.P[:, 1]
    if last:
        k = smooth(L * .25, L * .55, t)
        under = np.clip(-z / ra, 0, 1)
        z = z - under * k * ra * .16
        n = np.clip(z / ra, 0, 1)
        nail = smooth(L * .50, L * .58, t) * smooth(.45, .62, n)
        z = z * (1 - .10 * k * n) + nail * ra * .055
    P = np.asarray(a) + np.outer(t, d) + np.outer(x, sd) + np.outer(z, up)
    nring = len(pr)
    f = list(p.F) + [tuple(range(sides))[::-1], tuple((nring - 1) * sides + j for j in range(sides))]
    q = Part(P, f, 'porcelain', U=p.U)
    return q


def build(scale, h, long=1.0, sides=14, side=1, damaged=False, bones='{f}_{i}_{s}', hand_bone='hand_{s}', wrist=True):
    """Returns (parts, joints). Parts are in the LEFT hand local frame, metres; mirror by the caller transform."""
    J = layout(long)
    s = 'L' if side > 0 else 'R'
    parts = []
    hs = h / scale

    def palm(P):
        P = P.copy()
        a = np.full(len(P), 1e3, F)
        for f, rr in (('index', .062), ('middle', .064), ('ring', .062), ('pinky', .055)):
            k = J[f][0][0]
            q = np.array([.10, k[1] * .42, 0])
            a = smin(a, cone(P, q, k - np.array([.030, 0, 0]), .074, rr * .92, flat=((0, 0, 1), .74)), .045)
        t0, t1 = J['thumb'][0][0], J['thumb'][0][1]
        a = smin(a, cone(P, (.09, .05, -.02), t0 + (t1 - t0) * .16, .066, .064), .05)      # thenar mound
        a = smin(a, ellipsoid(P, (.24, -.085, -.030), (.15, .055, .045)), .05)              # hypothenar
        a = smin(a, cone(P, (-.02, 0, 0), (.10, 0, 0), .058, .070, flat=((0, 0, 1), .82)), .05)
        a = smax(a, -sphere(P, (.30, .015, -.135), .100), .05)                              # hollow of the palm
        a = smax(a, -sphere(P, np.array([-.055, 0, 0]), .068), .010)
        return a
    pt = from_sdf(lambda P: palm(P), (-.10, -.24, -.16), (.55, .26, .16), hs * 2.1, "porcelain", relax=5, tag='palm')
    parts.append(pt.xf(np.eye(3), (0, 0, 0), scale).rigid(hand_bone.format(s=s)))
    for f in FN:
        p, r = J[f]
        dirs = [(p[i + 1] - p[i]) / np.linalg.norm(p[i + 1] - p[i]) for i in range(3)]
        for i in range(3):
            a, b, d = p[i], p[i + 1], dirs[i]
            ra, rb = r[i], r[i + 1]
            L = np.linalg.norm(b - a)
            up = np.array([0, 0, 1.0]) - d[2] * d
            up /= np.linalg.norm(up)
            sd = np.cross(up, d)

            q = phalanx(a, d, up, sd, ra, rb, L, i == 2, sides)
            q.tag = f'{f}{i}'
            parts.append(q.xf(np.eye(3), (0, 0, 0), scale).rigid(bones.format(f=f, i=i + 1, s=s)))
            # joint ball
            bs = boxsphere(2, 'joint')
            n = bs.P / np.linalg.norm(bs.P, axis=1, keepdims=True)
            bs.P = (a + n * ra * .90).astype(np.float32)
            bs.L = bs.P.copy()
            bs.tag = 'ball'
            parts.append(bs.xf(np.eye(3), (0, 0, 0), scale).rigid(bones.format(f=f, i=i + 1, s=s)))
    if wrist:
        bs = boxsphere(4, 'joint')
        n = bs.P / np.linalg.norm(bs.P, axis=1, keepdims=True)
        bs.P = (np.array([-.050, 0, 0]) + n * .060).astype(np.float32)
        bs.L = bs.P.copy()
        parts.append(bs.xf(np.eye(3), (0, 0, 0), scale).rigid(hand_bone.format(s=s)))
    joints = {f: [q * scale for q in J[f][0]] for f in FN}
    return parts, joints


def finger_bones(joints, M, t, side, hand='hand', fmt='{f}_{i}_{s}'):
    """bone tuples for Rig. M (3x3, columns local axes in world), t wrist position."""
    s = 'L' if side > 0 else 'R'
    out = []
    M = np.asarray(M, float)
    for f in FN:
        p = [M @ q + t for q in joints[f]]
        for i in range(3):
            out.append((fmt.format(f=f, i=i + 1, s=s), f'{hand}_{s}' if i == 0 else fmt.format(f=f, i=i, s=s),
                        p[i], p[i + 1], M[:, 2]))
    return out
