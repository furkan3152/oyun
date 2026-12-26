"""Reads the MakeHuman base mesh, its targets, weights and fitted assets directly (all CC0). No add-on code is used.
Space: Blender axes in metres, feet on z = 0, the figure faces -Y, its left hand is +X."""
import os, gzip, json, re, functools, itertools, numpy as np
from paths import *
T = DATA + '/targets/'

class Mesh: pass
@functools.lru_cache(None)
def base():
    "vertices, uv, faces with group names of the hm08 base mesh"
    f = CACHE + '/base.npz'; g = CACHE + '/base.json'
    if not os.path.exists(f):
        v, vt, fv, ft, gi, names, cur = [], [], [], [], [], [], 0
        for l in open(DATA + '/3dobjs/base.obj'):
            p = l.split()
            if not p: continue
            if p[0] == 'v': v.append([float(a) for a in p[1:4]])
            elif p[0] == 'vt': vt.append([float(a) for a in p[1:3]])
            elif p[0] == 'g': cur = len(names); names.append(p[1])
            elif p[0] == 'f':
                a = [q.split('/') for q in p[1:]]; i = [int(q[0]) - 1 for q in a]; j = [int(q[1]) - 1 if len(q) > 1 and q[1] else 0 for q in a]
                if len(i) == 3: i.append(-1); j.append(-1)
                fv.append(i); ft.append(j); gi.append(cur)
        np.savez(f, v=np.array(v), vt=np.array(vt), fv=np.array(fv), ft=np.array(ft), g=np.array(gi)); json.dump(names, open(g, 'w'))
    d = np.load(f); m = Mesh(); m.v, m.vt, m.f, m.ft, m.g, m.names = d['v'], d['vt'], d['fv'], d['ft'], d['g'], json.load(open(g)); return m
def group(*names):
    "vertex ids used by the faces of groups"
    b = base(); s = [b.names.index(n) for n in names]; i = np.unique(b.f[np.isin(b.g, s)]); return i[i >= 0]
def faces(name):
    b = base(); return np.nonzero(b.g == b.names.index(name))[0]

@functools.lru_cache(None)
def target(path):
    "sparse target: indices, deltas (file units: decimetres, y up)"
    z = np.load(CACHE + '/targets.npz', allow_pickle=False) if False else None
    p = T + path + '.target.gz'
    if not os.path.exists(p): return None
    a = np.array([l.split() for l in gzip.open(p, 'rt') if l.strip() and l[0] != '#'], float).reshape(-1, 4); return a[:, 0].astype(int), a[:, 1:4]
def split(part, x):
    d = json.load(open(T + 'macrodetails/macro.json'))['macrotargets'][part]['parts']
    for p in d:
        if p['lowest'] <= x <= p['highest']:
            t = (x - p['lowest']) / (p['highest'] - p['lowest']); r = {}
            if p['low']: r[p['low']] = 1 - t
            if p['high']: r[p['high']] = t
            return r
    return {}
def macro(race, gender, age, muscle, weight, proportions=.5, height=.5, cup=.5, firm=.5):
    "list of (target, weight) the way MakeHuman mixes its body types"
    G, A, M, W, P, H, C, F = (split(k, x) for k, x in (('gender', gender), ('age', age), ('muscle', muscle), ('weight', weight), ('proportions', proportions), ('height', height), ('cupsize', cup), ('firmness', firm))); out = []
    def add(p, w):
        if w > 1e-4: out.append((p, w))
    s = sum(race.values())
    for (r, a), (g, b), (y, c) in itertools.product(race.items(), G.items(), A.items()): add(f'macrodetails/{r}-{g}-{y}', a / s * b * c)
    for (g, b), (y, c), (m, d), (w, e) in itertools.product(G.items(), A.items(), M.items(), W.items()):
        k = b * c * d * e; n = f'{g}-{y}-{m}-{w}'; add(f'macrodetails/universal-{n}', k)
        for p, q in P.items(): add(f'macrodetails/proportions/{n}-{p}', k * q)
        for p, q in H.items(): add(f'macrodetails/height/{n}-{p}', k * q)
        if g == 'female':
            for (p, q), (u, x) in itertools.product(C.items(), F.items()): add(f'breast/{n}-{p}-{u}', k * q * x)
    return out
def both(name, w):
    "left and right version of a detail target"
    d, n = name.split('/'); return [(f'{d}/l-{n}', w), (f'{d}/r-{n}', w)]
def morph(mac, detail=()):
    """detail: {'nose/nose-hump-incr': .3, 'eyes/@-eye-scale-incr': .2}; '@' = both sides. returns base vertices in Blender space (all helpers included)"""
    v = base().v.copy(); miss = []
    L = macro(**mac)
    for n, w in dict(detail).items(): L += [(n.replace('@', s), w) for s in 'lr'] if '@' in n else [(n, w)]
    for n, w in L:
        t = target(n)
        if t is None: miss.append(n); continue
        v[t[0]] += w * t[1]
    miss = [m for m in miss if 'breast/' not in m and 'proportions' not in m]
    if miss: print('missing targets', miss[:8], len(miss))
    return toB(v)
def toB(v): return np.stack([v[:, 0], -v[:, 2], v[:, 1]], 1) / 10
def delta(name, w=1.0, n=19158):
    d = np.zeros((n, 3)); t = target(name); d[t[0]] += w * t[1]; return toB(d)
def joint(v, name): return v[group('joint-' + name)].mean(0)

@functools.lru_cache(None)
def weights(rig='default'):
    "bone -> (vertex ids, weights) for the base mesh"
    w = json.load(open(f'{DATA}/rigs/standard/weights.{rig}.json'))['weights']; return {k: (np.array([a for a, _ in x], int), np.array([b for _, b in x], float)) for k, x in w.items() if x}

# ---- fitted assets (.mhclo): clothes, eyes, teeth, lashes, hair
def read_obj(p):
    v, vt, fv, ft = [], [], [], []
    for l in open(p, errors='ignore'):
        q = l.split()
        if not q: continue
        if q[0] == 'v': v.append([float(a) for a in q[1:4]])
        elif q[0] == 'vt': vt.append([float(a) for a in q[1:3]])
        elif q[0] == 'f':
            a = [x.split('/') for x in q[1:]]; i = [int(x[0]) - 1 for x in a]; j = [int(x[1]) - 1 if len(x) > 1 and x[1] else 0 for x in a]
            for k in range(1, len(i) - 1) if len(i) > 4 else (): fv.append([i[0], i[k], i[k + 1], -1]); ft.append([j[0], j[k], j[k + 1], -1])
            if len(i) <= 4: fv.append(i + [-1] * (4 - len(i))); ft.append(j + [-1] * (4 - len(j)))
    return np.array(v), np.array(vt) if vt else np.zeros((1, 2)), np.array(fv), np.array(ft)
class Clo: pass
def clo(path):
    "parse a .mhclo"
    c = Clo(); c.scale = {}; c.dele = set(); c.info = {}; sec = None; R = []; d = os.path.dirname(path)
    for l in open(path, errors='ignore'):
        p = l.split()
        if not p or l[0] == '#':
            if 'licen' in l.lower(): c.info['license'] = l.strip('# \n')
            if 'author' in l.lower(): c.info['author'] = l.strip('# \n')
            continue
        k = p[0]
        if k == 'verts': sec = 'v'; continue
        if k in ('weights', 'delete_verts'): sec = k; continue
        if k in ('x_scale', 'y_scale', 'z_scale'): c.scale[k[0]] = (int(p[1]), int(p[2]), float(p[3])); continue
        if k == 'obj_file': c.obj = d + '/' + p[1]; continue
        if k == 'material': c.mat = d + '/' + p[1]; continue
        if re.match(r'^-?[0-9]', k):
            if sec == 'v':
                if len(p) == 1: R.append([int(p[0])] * 3 + [1, 0, 0, 0, 0, 0])
                elif len(p) >= 6: R.append([int(a) for a in p[:3]] + [float(a) for a in p[3:9]] + [0] * (9 - len(p)))
            elif sec == 'delete_verts':
                s = [a for a in p]; i = 0
                while i < len(s):
                    if i + 2 < len(s) and s[i + 1] == '-': c.dele |= set(range(int(s[i]), int(s[i + 2]) + 1)); i += 3
                    else: c.dele.add(int(s[i])); i += 1
        else: c.info.setdefault(k, ' '.join(p[1:]))
    R = np.array(R, float); c.i, c.w, c.o = R[:, :3].astype(int), R[:, 3:6], R[:, 6:9]; c.v0, c.vt, c.f, c.ft = read_obj(c.obj); return c
def fit(c, v):
    "clothes vertices for a morphed base (Blender space in and out)"
    m = np.stack([v[:, 0], v[:, 2], -v[:, 1]], 1) * 10; s = np.ones(3)
    for k, ax in zip('xyz', range(3)):
        if k in c.scale: a, b, d = c.scale[k]; s[ax] = abs(m[a, ax] - m[b, ax]) / d
    p = np.einsum('ij,ijk->ik', c.w, m[c.i]) + c.o * s; return toB(p)
def tri(f):
    "quads (-1 = triangle) to triangles + index of the source face"
    q = f[:, 3] >= 0; a = f[:, [0, 1, 2]]; b = f[q][:, [0, 2, 3]]; i = np.arange(len(f)); return np.vstack([a, b]), np.r_[i, i[q]]
