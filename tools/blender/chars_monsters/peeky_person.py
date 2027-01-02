"""A plain visitor, 1.78 m, only used as a yardstick in Peeky's preview pictures (not shipped with the game).
MakeHuman base mesh + makehuman_system_assets clothes/male_casualsuit01, hair/short02 (all CC0) -> data/peeky_person.npz
Usage: python -I peeky_person.py <dir with mpfb_x/data> <dir with clothes/ and hair/>"""
import sys, os, runpy, json, io
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, 'peeky_fetch.py')).read().split("V0, T, FV, FT, G = obj(")[0]
exec(compile(src, 'peeky_fetch_helpers', 'exec'))
PK = sys.argv[2]
V, T, FV, FT, G = obj(os.path.join(MH, '3dobjs/base.obj'))
W = json.load(open(os.path.join(MH, 'rigs/standard/weights.default.json')))['weights']
VG = json.load(open(os.path.join(MH, 'mesh_metadata/basemesh_vertex_groups.json')))
target(V, 'macrodetails/universal-male-young-averagemuscle-averageweight', 1)
target(V, 'macrodetails/caucasian-male-young', 1)
n = len(V)


def J(k):
    return np.mean([V[i] for a, b in VG[k] for i in range(a, b + 1)], 0)


def R(ax, d):
    a = np.radians(d)
    c, s = np.cos(a), np.sin(a)
    return {'z': np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]]), 'x': np.array([[1, 0, 0], [0, c, -s], [0, s, c]]), 'y': np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]])}[ax]


# helper geometry (clothes sit on it) has no weights: borrow from the nearest skin vertex
def weights(pred):
    w = np.zeros(n)
    for b, l in W.items():
        if pred(b):
            for i, x in l:
                w[i] += x
    return w


from scipy.spatial import cKDTree
tot = weights(lambda b: True)
have = np.nonzero(tot[:13380] > 0)[0]
nn = cKDTree(V[have]).query(V)[1]
borrow = np.arange(n)
borrow[tot <= 0] = have[nn][tot <= 0]


def bend(pred, pivot, M):
    global V
    w = np.clip(weights(pred)[borrow], 0, 1)[:, None]
    V = V * (1 - w) + ((V - pivot) @ M.T + pivot) * w


arm = lambda s: (lambda b: b.endswith(s) and any(k in b for k in ('upperarm', 'lowerarm', 'wrist', 'finger', 'metacarpal')))
fore = lambda s: (lambda b: b.endswith(s) and any(k in b for k in ('lowerarm', 'wrist', 'finger', 'metacarpal')))
for s, m in (('L', 1), ('R', -1)):
    k = s.lower()
    bend(arm('.' + s), J(f'joint-{k}-shoulder'), R('z', -40 * m))
    bend(fore('.' + s), J(f'joint-{k}-elbow'), R('x', -(14 if m > 0 else 38)) @ R('z', -3 * m))
head = lambda b: any(k in b for k in ('head', 'neck', 'jaw', 'levator', 'oculi', 'orbicularis', 'oris', 'risorius', 'special', 'temporalis', 'eye'))
bend(head, J('joint-neck'), R('x', -11))


def fit(path):
    """MakeHuman clothes: every vertex hangs on three body vertices"""
    base = path.rsplit('.', 1)[0]
    o = obj(base + '.obj')
    sc = {}
    rows = []
    on = False
    for l in open(path, encoding='utf8', errors='replace'):
        p = l.split()
        if not p or p[0].startswith('#'):
            continue
        if p[0] in ('x_scale', 'y_scale', 'z_scale'):
            i = 'xyz'.index(p[0][0])
            sc[i] = abs(V[int(p[1])][i] - V[int(p[2])][i]) / float(p[3])
        elif p[0] == 'verts':
            on = True
        elif p[0] == 'delete_verts':
            on = False
        elif on and p[0][0].isdigit():
            rows.append([float(x) for x in p])
    P = []
    for r in rows:
        if len(r) == 1:
            P.append(V[int(r[0])])
        else:
            q = sum(V[int(r[i])] * r[3 + i] for i in range(3))
            P.append(q + np.array([r[6 + i] * sc.get(i, 1) for i in range(3)]))
    return np.array(P), o


out = {}
C, oc = fit(os.path.join(PK, 'clothes/male_casualsuit01/male_casualsuit01.mhclo'))
Hr, oh = fit(os.path.join(PK, 'hair/short02/short02.mhclo'))
# skin that shows: head, neck, hands
show = (weights(head) > .5) | (weights(lambda b: any(k in b for k in ('wrist', 'finger', 'metacarpal'))) > .5)
show[13380:] = False
for k, (P, F_, FT_, T_, keep) in dict(skin=(V, FV, FT, T, show), suit=(C, oc[2], oc[3], oc[1], np.ones(len(C), bool)), hair=(Hr, oh[2], oh[3], oh[1], np.ones(len(Hr), bool))).items():
    ids, p, f, u = cut(F_, FT_, keep, P, T_)
    out[k + '_P'], out[k + '_F'], out[k + '_U'] = p, f, u.astype(np.float16)
for a, b in (('hl', 'helper-l-eye'), ('hr', 'helper-r-eye')):
    pass
lo = min(out['suit_P'][:, 1].min(), out['skin_P'][:, 1].min())
hi = V[:13380, 1].max()
s = 1.78 / (hi - lo)
for k in ('skin', 'suit', 'hair'):
    p = out[k + '_P'].astype(float)
    p[:, 1] -= lo
    p *= s
    out[k + '_P'] = np.stack([p[:, 0], -p[:, 2], p[:, 1]], 1).astype(np.float32)
for k, f in (('suit_tex', 'clothes/male_casualsuit01/male_casualsuit01_diffuse.png'), ('hair_tex', 'hair/short02/short02_diffuse.png')):
    im = Image.open(os.path.join(PK, f)).convert('RGBA').resize((1024, 1024) if 'suit' in k else (512, 512), Image.LANCZOS)
    b = io.BytesIO()
    im.save(b, 'PNG')
    out[k] = np.frombuffer(b.getvalue(), np.uint8)
np.savez_compressed(os.path.join(HERE, 'data', 'peeky_person.npz'), **out)
for k, v in out.items():
    print(k, v.shape, (v.min(0), v.max(0)) if v.ndim == 2 and v.shape[1] == 3 else '')
