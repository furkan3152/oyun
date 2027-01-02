"""Collects the CC0 source shapes Peeky is made from and stores the few parts he needs in data/peeky_cc0.npz.
  hand + forearm, young male head, eyes : MakeHuman base mesh and targets (CC0), shipped inside the MPFB add-on
  leather shoes                         : makehuman_system_assets, clothes/shoes01 (CC0)
Usage: python -I peeky_fetch.py <download dir with mpfb_x/data and shoes/clothes>    (plain numpy, no Blender)
See docs/tech/credits-peeky.md for addresses and licences. The npz is committed, so a normal build needs no network."""
import sys, os, gzip, json
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
D = sys.argv[1]
MH = os.path.join(D, 'mpfb_x/data')


def obj(path):
    V, T, FV, FT, G = [], [], [], [], []
    g = ''
    for l in open(path, encoding='utf8', errors='replace'):
        p = l.split()
        if not p:
            continue
        if p[0] == 'v':
            V.append([float(x) for x in p[1:4]])
        elif p[0] == 'vt':
            T.append([float(x) for x in p[1:3]])
        elif p[0] == 'g':
            g = p[1] if len(p) > 1 else ''
        elif p[0] == 'f':
            q = [x.split('/') for x in p[1:]]
            FV.append([int(x[0]) - 1 for x in q])
            FT.append([int(x[1]) - 1 if len(x) > 1 and x[1] else 0 for x in q])
            G.append(g)
    return np.array(V), np.array(T), FV, FT, G


def target(V, name, k=1.0):
    for l in gzip.open(os.path.join(MH, 'targets', name + '.target.gz'), 'rt', encoding='utf8', errors='replace'):
        p = l.split()
        if len(p) == 4 and not p[0].startswith('#'):
            V[int(p[0])] += k * np.array([float(x) for x in p[1:]])


def bl(V):
    """MakeHuman (decimetres, y up, faces +z) -> Blender metres (z up, faces -y)"""
    return np.stack([V[:, 0], -V[:, 2], V[:, 1]], 1) * .1


def cut(FV, FT, keep, V, T):
    """faces whose vertices are all in keep -> compact arrays, polygons padded with -1"""
    f = [(a, b) for a, b in zip(FV, FT) if all(keep[i] for i in a)]
    ids = sorted({i for a, _ in f for i in a})
    m = {i: k for k, i in enumerate(ids)}
    A = np.full((len(f), 4), -1, np.int32)
    U = np.zeros((len(f), 4, 2), np.float32)
    for k, (a, b) in enumerate(f):
        A[k, :len(a)] = [m[i] for i in a]
        U[k, :len(a)] = T[b]
    return np.array(ids), V[ids].astype(np.float32), A, U


V0, T, FV, FT, G = obj(os.path.join(MH, '3dobjs/base.obj'))
W = json.load(open(os.path.join(MH, 'rigs/standard/weights.default.json')))['weights']
VG = json.load(open(os.path.join(MH, 'mesh_metadata/basemesh_vertex_groups.json')))
out = {}

# ---------------------------------------------------------------- hand and forearm (left)
V = V0.copy()
target(V, 'macrodetails/universal-male-young-averagemuscle-averageweight', .55)
target(V, 'macrodetails/universal-female-young-averagemuscle-averageweight', .45)       # display hands are slimmer than a man's
target(V, 'hands/l-hand-fingers-length-incr', .55)
target(V, 'hands/l-hand-fingers-diameter-decr', .35)
B = bl(V)


def joint(n, X=None):
    X = B if X is None else X
    r = VG[n]
    return np.mean([X[i] for a, b in r for i in range(a, b + 1)], 0)


names = {'lowerarm01.L': 'fore', 'lowerarm02.L': 'fore', 'wrist.L': 'hand'}
for i in range(1, 5):
    names[f'metacarpal{i}.L'] = 'hand'
for i, f in enumerate(('thumb', 'index', 'middle', 'ring', 'pinky')):
    for j in (1, 2, 3):
        names[f'finger{i + 1}-{j}.L'] = f'{f}_{j}'
bones = sorted(set(names.values()))
w = np.zeros((len(V), len(bones)), np.float32)
tot = np.zeros(len(V))
for b, l in W.items():
    for i, x in l:
        tot[i] += x
        if b in names:
            w[i, bones.index(names[b])] += x
body = np.zeros(len(V), bool)
body[:13380] = True
keep = body & (w.sum(1) > .5 * np.maximum(tot, 1e-6)) & (tot > 0)
ids, P, A, U = cut(FV, FT, keep, B, T)
ww = w[ids]
out.update(hand_P=P, hand_F=A, hand_W=ww / ww.sum(1, keepdims=True), hand_bones=np.array(bones))
J = {}
for i, f in enumerate(('thumb', 'index', 'middle', 'ring', 'pinky')):
    J[f] = [joint(f'joint-l-finger-{i + 1}-{j}') for j in (1, 2, 3, 4)]
out['hand_J'] = np.array([J[f] for f in ('thumb', 'index', 'middle', 'ring', 'pinky')], np.float32)
out['hand_wrist'] = joint('joint-l-hand').astype(np.float32)
out['hand_elbow'] = joint('joint-l-elbow').astype(np.float32)

# ---------------------------------------------------------------- the face inside: a young man, calm, looking down
V = V0.copy()
target(V, 'macrodetails/universal-male-young-averagemuscle-averageweight', 1)
target(V, 'macrodetails/caucasian-male-young', .85)
target(V, 'macrodetails/caucasian-female-young', .15)
for n, k in (('expression/units/caucasian/eye-left-closure', .52), ('expression/units/caucasian/eye-right-closure', .52),
             ('expression/units/caucasian/eyebrows-left-inner-up', .25), ('expression/units/caucasian/eyebrows-right-inner-up', .25)):
    target(V, n, k)
B = bl(V)
hb = [b for b in W if any(s in b for s in ('head', 'jaw', 'neck', 'levator', 'oculi', 'orbicularis', 'oris', 'risorius', 'special', 'temporalis'))]
hw = np.zeros(len(V))
for b in hb:
    for i, x in W[b]:
        hw[i] += x
keep = body & (hw > .5 * np.maximum(tot, 1e-6)) & (tot > 0)
ids, P, A, U = cut(FV, FT, keep, B, T)
out.update(head_P=P, head_F=A, head_joint=joint('joint-head').astype(np.float32), head_neck=joint('joint-neck').astype(np.float32))
keep = np.zeros(len(V), bool)
for n in ('helper-l-eye', 'helper-r-eye'):
    for a, b in VG[n]:
        keep[a:b + 1] = True
ids, P, A, U = cut(FV, FT, keep, B, T)
out.update(eye_P=P, eye_F=A, eye_UV=U, eye_L=joint('joint-l-eye').astype(np.float32), eye_R=joint('joint-r-eye').astype(np.float32))

# ---------------------------------------------------------------- shoes
V, T2, FV2, FT2, G2 = obj(os.path.join(D, 'shoes/clothes/shoes01/shoes01.obj'))
B = bl(V)
ids, P, A, U = cut(FV2, FT2, np.ones(len(V), bool), B, T2)
out.update(shoe_P=P, shoe_F=A, shoe_UV=U)
os.makedirs(os.path.join(HERE, 'data'), exist_ok=True)
np.savez_compressed(os.path.join(HERE, 'data', 'peeky_cc0.npz'), **out)
for k, v in out.items():
    print(k, v.shape, (v.min(0), v.max(0)) if v.ndim == 2 and v.dtype == np.float32 and v.shape[1] == 3 else '')
