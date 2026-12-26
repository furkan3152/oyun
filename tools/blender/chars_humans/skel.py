"""The one shared humanoid skeleton: names, hierarchy and rest pose (T-pose, palms down, fingers straight along X) are the same for everybody,
joint positions come from the joint markers of each morphed body. The sculpted pose of the base mesh (A-pose) is kept as the reference shape:
meshes are taken to the T-pose with the inverse of their own skinning, so turning the arms down again gives back the sculpted shoulder exactly.
Blender axes: faces -Y, +X = the character's left."""
import numpy as np, mh
def unit(v, ax=-1): return v / np.maximum(np.linalg.norm(v, axis=ax, keepdims=True), 1e-12)
def frame(x, n):
    "columns: x, third, n (n made orthogonal to x)"
    x = unit(np.asarray(x, float)); n = np.asarray(n, float); n = unit(n - x * (n @ x)); return np.stack([x, np.cross(n, x), n], 1)
FING = dict(Thumb=1, Index=2, Middle=3, Ring=4, Little=5); PH = ('Proximal', 'Intermediate', 'Distal'); SPREAD = dict(Index=-3.5, Middle=0., Ring=3.5, Little=8.)
ORDER = ['Root', 'Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head', 'Jaw', 'LeftEye', 'RightEye']
def make(v, sole=.016):
    """v: morphed base (A-pose). returns B {name: (parent, head, tail)} in the rest pose and M {name: 4x4 rest -> A-pose}; 'Little' bones are helpers and are not exported"""
    J = lambda n: mh.joint(v, n); ground = v[mh.group('body')][:, 2].min(); B, M = {}, {}
    def put(n, p, h, t, R=np.eye(3), hA=None):
        h, t = np.asarray(h, float), np.asarray(t, float); hA = h if hA is None else np.asarray(hA, float); X = np.eye(4); X[:3, :3] = R; X[:3, 3] = hA - R @ h; B[n] = (p, h, t); M[n] = X
    # legs first: they decide how high the hips stand when the feet are together
    L = {}
    for s, S in (('l', 'Left'), ('r', 'Right')):
        H, K, A, F1, F2 = (J(f'{s}-{k}') for k in ('upper-leg', 'knee', 'ankle', 'foot-1', 'foot-2')); d1, d2 = K - H, A - K; l1, l2 = np.linalg.norm(d1), np.linalg.norm(d2); sg = 1 if s == 'l' else -1
        t1 = unit(np.array([sg * .012, d1[1] / l1, -1])); t2 = unit(np.array([sg * .010, d2[1] / l2, -1])); L[S] = (H, K, A, F1, F2, t1 * l1, t2 * l2)
    drop = np.mean([(H + a + b)[2] - A[2] for H, K, A, F1, F2, a, b in L.values()])      # negative: the straight leg reaches lower
    up = np.array([0, 0, -ground - drop + sole])      # everybody stands on shoes
    c = lambda p: np.asarray(p, float) + up; pv, s4, s2, s1, nk, hd, hd2 = (J(k) for k in ('pelvis', 'spine-4', 'spine-2', 'spine-1', 'neck', 'head', 'head-2')); s3 = J('spine-3')
    put('Root', None, (0, 0, 0), (0, 0, .15)); T = lambda n, p, h, t: put(n, p, c(h), c(t), hA=h)
    pv = np.array([0, pv[1], J('l-upper-leg')[2] - .020]); T('Hips', 'Root', pv, s4); T('Spine', 'Hips', s4, (s3 + s2) / 2); T('Chest', 'Spine', (s3 + s2) / 2, s1); T('UpperChest', 'Chest', s1, nk)
    a = nk * .75 + hd * .25      # the head turns low in the neck: that is where a real nod happens on average, and game code measures the figure by this joint
    T('Neck', 'UpperChest', nk - [0, -.004, .030], a); T('Head', 'Neck', a, [a[0], a[1], v[mh.group('body')][:, 2].max()]); T('Jaw', 'Head', J('mouth'), J('jaw'))
    for s, S in (('l', 'Left'), ('r', 'Right')):
        e = J(s + '-eye'); T(S + 'Eye', 'Head', e, e + [0, -.03, 0])
    for s, S, sg in (('l', 'Left', 1), ('r', 'Right', -1)):
        cl, sh, el, wr = (J(f'{s}-{k}') for k in ('clavicle', 'shoulder', 'elbow', 'hand')); X = np.array([sg, 0, 0.]); D = np.array([0, 0, -1.])
        T(S + 'Shoulder', 'UpperChest', cl, sh); a, b = el - sh, wr - el; l1, l2 = np.linalg.norm(a), np.linalg.norm(b); hinge = np.cross(a, b) * sg
        FT = lambda x, n: frame(x, n); RU = FT(a, hinge) @ FT(X, D).T; k = {f: [J(f'{s}-finger-{i}-{j}') for j in (1, 2, 3, 4)] for f, i in FING.items()}
        fw = k['Middle'][0] - wr; pn = np.cross(k['Little'][0] - k['Index'][0], fw) * sg; pn = pn * np.sign(pn @ (np.mean([q[3] for q in list(k.values())[1:]], 0) - k['Middle'][0]))      # palm side: where the relaxed fingers go
        RH = FT(fw, pn) @ FT(X, D).T; ha = unit(hinge - b * (hinge @ b) / (b @ b)); hp = unit(pn - b * (pn @ b) / (b @ b)); ha = ha if ha @ hp > -.2 else hp; RL = FT(b, unit(ha * .45 + hp * .55)) @ FT(X, D).T
        S0 = c(sh); E0 = S0 + X * l1; W0 = E0 + X * l2; put(S + 'UpperArm', S + 'Shoulder', S0, E0, RU, sh); put(S + 'LowerArm', S + 'UpperArm', E0, W0, RL, el); toT = lambda p: W0 + RH.T @ (p - wr); put(S + 'Hand', S + 'LowerArm', W0, toT(k['Middle'][0]), RH, wr)
        for f, q in k.items():
            p = S + 'Hand'; h = toT(q[0])
            if f == 'Thumb':
                for j in range(3): put(S + f + PH[j], p, toT(q[j]), toT(q[j + 1]), RH, q[j]); p = S + f + PH[j]
                continue
            g = np.radians(SPREAD[f]); x = np.array([sg * np.cos(g), np.sin(g), 0])
            for j in range(3):
                d = q[j + 1] - q[j]; l = np.linalg.norm(d); put(S + f + PH[j], p, h, h + x * l, FT(d, pn) @ FT(x, D).T, q[j]); p = S + f + PH[j]; h = h + x * l
        pc = (toT(k['Index'][0]) + toT(k['Ring'][0]) + 2 * W0) / 4 * .55 + .45 * (toT(k['Index'][0]) + toT(k['Ring'][0])) / 2; put('Prop' + S[0], S + 'Hand', pc + [0, 0, -.030], pc + [0, 0, -.080], RH, wr + RH @ (pc + [0, 0, -.030] - W0))
        H, K, A, F1, F2, d1, d2 = L[S]; h0 = c(H); k0 = h0 + d1; a0 = k0 + d2; f = lambda x, d: frame(d, [0, -1, 0]); RA = f(0, K - H) @ f(0, d1).T; RB = f(0, A - K) @ f(0, d2).T
        put(S + 'UpperLeg', 'Hips', h0, k0, RA, H); put(S + 'LowerLeg', S + 'UpperLeg', k0, a0, RB, K); put(S + 'Foot', S + 'LowerLeg', a0, a0 + F1 - A, hA=A); put(S + 'Toes', S + 'Foot', a0 + F1 - A, a0 + F2 - A, hA=F1)
    h = B['Head'][2]; put('PropHead', 'Head', h, h + [0, 0, .06], hA=h - up); u = (B['UpperChest'][1] + B['Chest'][1]) / 2; u = np.array([0, v[mh.group('body')][:, 1].max() * .9, B['UpperChest'][1][2] + .03]); put('PropBack', 'UpperChest', u, u + [0, .08, 0], hA=u - up)
    return B, M, up
MAP = dict(root='Hips', spine05='Hips', spine04='Spine', spine03='Spine', spine02='Chest', spine01='UpperChest', neck01='Neck', neck02='Neck', neck03='Head', clavicle='Shoulder', shoulder01=(('Shoulder', .35), ('UpperArm', .65)), upperarm01='UpperArm', upperarm02='UpperArm', lowerarm01='LowerArm', lowerarm02='LowerArm', wrist='Hand', upperleg01='UpperLeg', upperleg02='UpperLeg', lowerleg01='LowerLeg', lowerleg02='LowerLeg', foot='Foot', pelvis='Hips', breast='UpperChest')
def names(B): return [n for n in B if not n.startswith('Prop')]
def base_weights(B):
    "dense (vertices of the base, bones) weights on the shared skeleton, 'Little' bones included"
    nm = names(B); ix = {n: i for i, n in enumerate(nm)}; W = np.zeros((len(mh.base().v), len(nm)))
    for b, (i, w) in mh.weights().items():
        k, side = (b[:-2], dict(L='Left', R='Right')[b[-1]]) if b[-2:] in ('.L', '.R') else (b, ''); t = MAP.get(k)
        if k.startswith('finger'): f, j = int(k[6]), int(k[8]); t = [n for n, q in FING.items() if q == f][0] + PH[j - 1]
        elif k.startswith('metacarpal'): t = 'Hand'
        elif k.startswith('toe'): t = 'Toes'
        elif t is None: t = 'Head'; side = ''
        for n, a in (t if isinstance(t, tuple) else ((t, 1.),)):
            n = n if n in ('Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head') else side + n; np.add.at(W[:, ix[n]], i, w * a)
    s = W.sum(1); bad = s < 1e-6; W[bad, ix['Head']] = 1; W /= W.sum(1, keepdims=True); return W
def apply(B, M, W, v, n=None, inverse=True):
    "A-pose -> rest pose (inverse) or back, for points and normals"
    G = np.einsum('ij,jkl->ikl', W, np.stack([M[b] for b in names(B)])); G = np.linalg.inv(G) if inverse else G; p = np.einsum('ijk,ik->ij', G[:, :3, :3], v) + G[:, :3, 3]
    if n is None: return p
    N = np.linalg.inv(G[:, :3, :3]).transpose(0, 2, 1); return p, unit(np.einsum('ijk,ik->ij', N, n))
def final_weights(B, W):
    "the little finger follows the ring finger (game code drives three fingers), at most four bones per vertex"
    nm = names(B); W = W.copy()
    for S in ('Left', 'Right'):
        for p in PH: W[:, nm.index(S + 'Ring' + p)] += W[:, nm.index(S + 'Little' + p)]; W[:, nm.index(S + 'Little' + p)] = 0
    o = np.sort(W, 1)[:, -4][:, None]; W = np.where(W >= o, W, 0); W[W < .01] = 0; return W / W.sum(1, keepdims=True)
def export_bones(B): return {n: b for n, b in B.items() if 'Little' not in n}
