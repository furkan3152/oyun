"""PEEKY: the measurements everything else agrees on. Blender space: metres, z up, faces -Y, character left = +X.
The rest pose is the way he stands: stooped at 2.3 m, head carried low and forward, arms hanging with one joint too many.
Straightened he is 2.6 m. What fills the suit is a shop mannequin with limbs that are too long, so the inner figure is thin."""
from ow import *

DATA = np.load(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'data', 'peeky_cc0.npz'))
TMP = os.path.join(SCR, 'peeky_v2')
os.makedirs(TMP, exist_ok=True)

A_ = lambda *x: np.array(x, float)
# ---- spine, seen from the side: the pelvis is under him, the ribs lean, the neck reaches forward as if he listens
HIPS, SP1, SP2, CHEST, NECK, HEAD = A_(0, -.012, 1.25), A_(0, .030, 1.345), A_(0, .098, 1.53), A_(0, .084, 1.72), A_(0, -.062, 1.850), A_(0, -.208, 1.900)
HEADC = A_(0, -.285, 2.060)                                       # centre of the foam head
HEADR = A_(.196, .204, .243)                                      # half width, half depth, half height
TOP = A_(0, -.27, 2.303)
SHO = A_(.200, .002, 1.785)
ELB = A_(.338, .050, 1.355)
ELB2 = A_(.450, .022, .945)
WRI = A_(.524, -.075, .600)
HIP = A_(.100, -.010, 1.235)
KNEE = A_(.128, -.058, .690)
ANK = A_(.154, .022, .098)
BALL = A_(.181, -.143, .030)
TOE = A_(.194, -.223, .026)
HANDLEN = .192
SX = lambda s: A_(s, 1, 1)


def hand_dir():
    x = unit(unit(WRI - ELB2) + A_(-.05, -.10, -.35))
    y = A_(-.08, -1.0, 0)
    y = unit(y - (y @ x) * x)
    return x, y


def unit(v):
    v = np.asarray(v, float)
    return v / (np.linalg.norm(v) + 1e-12)


def hand_frame(side=1):
    """columns: fingers, thumb side, back of the hand; and the wrist. Palms turn in and a little back."""
    x, y = hand_dir()
    z = np.cross(y, x)
    if z[0] < 0:
        z = -z
    M = np.stack([x, y, z], 1)
    if side < 0:
        M = np.diag([-1.0, 1, 1]) @ M
    return M, WRI * SX(side)


# eyes: two camcorder lenses, not quite level, the left one turned out a little
EYES = [dict(x=.078, z=2.096, yaw=2.0, pitch=4.0), dict(x=-.080, z=2.085, yaw=1.0, pitch=7.0)]
FINGERS = ('thumb', 'index', 'middle', 'ring', 'pinky')


def hand_map():
    """MakeHuman left hand -> local frame (x fingers, y thumb, z back), origin wrist, metres at life size"""
    J, w = DATA['hand_J'].astype(float), DATA['hand_wrist'].astype(float)
    x = unit(J[2][0] - w)
    n = unit(np.cross(J[1][0] - w, J[4][0] - w))
    y = J[1][0] - J[4][0]
    y = unit(y - (y @ x) * x)
    z = np.cross(x, y)
    # the back of the hand is away from where the fingers curl
    c = J[2][3] - J[2][0]
    if z @ unit(c - (c @ x) * x) > 0:
        z = -z
    M = np.stack([x, y, z], 1)
    s = HANDLEN / np.linalg.norm(J[2][3] - w) * 1.0
    return M, w, s


def finger_joints(side=1):
    M, w, s = hand_map()
    R, t = hand_frame(side)
    return {f: [R @ ((DATA['hand_J'][i][k].astype(float) - w) @ M * s) + t for k in range(4)] for i, f in enumerate(FINGERS)}


def skeleton(eyes):
    """eyes: [(3x3 columns x,-forward,up ; position)] for L and R"""
    F_ = (0, -1, 0)
    B = [('root', None, (0, 0, 0), (0, -.25, 0), (0, 0, 1)),
         ('hips', 'root', HIPS, SP1, F_), ('spine_01', 'hips', SP1, SP2, F_), ('spine_02', 'spine_01', SP2, CHEST, F_), ('chest', 'spine_02', CHEST, NECK, F_),
         ('neck', 'chest', NECK, HEAD, F_), ('head', 'neck', HEAD, HEAD + A_(0, 0, .40), F_),
         ('jaw', 'head', HEADC + A_(0, .05, -.055), HEADC + A_(0, -.18, -.15), (0, 0, 1)),
         ('bow', 'chest', (0, -.215, 1.80), (0, -.225, 1.66), F_),
         ('zip_pull', 'chest', (0, .165, 1.69), (0, .175, 1.63), (0, 1, 0)),
         ('sock_camera', 'head', (0, -.40, 2.27), (0, -.55, 2.27), (0, 0, 1))]
    for i, s in enumerate('LR'):
        M, t = eyes[i]
        B.append((f'eye_{s}', 'head', t, t - M[:, 1] * .06, M[:, 2]))
    for side, s in ((1, 'L'), (-1, 'R')):
        m = SX(side)
        B.append((f'clavicle_{s}', 'chest', A_(.03, .01, 1.79) * m, SHO * m, F_))
        par = f'clavicle_{s}'
        P = [SHO, ELB, ELB2, WRI]
        for k, n in enumerate(('arm_1', 'arm_2', 'arm_3')):
            B.append((f'{n}_{s}', par, P[k] * m, P[k + 1] * m, F_))
            par = f'{n}_{s}'
        M, t = hand_frame(side)
        B.append((f'hand_{s}', par, t, t + M[:, 0] * .09, M[:, 2]))
        for f, p in finger_joints(side).items():
            for k in range(3):
                B.append((f'{f}_{k + 1}_{s}', f'hand_{s}' if k == 0 else f'{f}_{k}_{s}', p[k], p[k + 1], M[:, 2]))
        c = t + M[:, 0] * .085 - M[:, 2] * .035
        B.append((f'sock_hand_{s}', f'hand_{s}', c, c - M[:, 2] * .08, M[:, 0]))
        B += [(f'leg_1_{s}', 'hips', HIP * m, KNEE * m, F_), (f'leg_2_{s}', f'leg_1_{s}', KNEE * m, ANK * m, F_),
              (f'foot_{s}', f'leg_2_{s}', ANK * m, BALL * m, (0, 0, 1)), (f'toe_{s}', f'foot_{s}', BALL * m, TOE * m, (0, 0, 1))]
    return Rig('Peeky', B)


def rig_state(rig):
    return dict(name=rig.name, bones=rig.bones, parent=rig.parent, head=rig.head, tail=rig.tail, up=rig.up, R=rig.R)
