"""The hm08 base body (CC0) as plain numpy: macro targets, detail targets, joints and skin weights. Output in metres, Blender axes
(z up, faces -Y, +X = the character's left)."""
import functools, gzip, json, os
import numpy as np
from fetch import MPFB

T = os.path.join(MPFB, 'targets')


@functools.lru_cache(1)
def base():
    v, vt, faces, groups, cur = [], [], [], {}, None
    for ln in open(os.path.join(MPFB, '3dobjs', 'base.obj')):
        if ln.startswith('v '):
            v.append([float(x) for x in ln.split()[1:4]])
        elif ln.startswith('vt '):
            vt.append([float(x) for x in ln.split()[1:3]])
        elif ln.startswith('g '):
            cur = ln.split()[1]
        elif ln.startswith('f '):
            p = [q.split('/') for q in ln.split()[1:]]
            faces.append((cur, tuple(int(q[0]) - 1 for q in p), tuple(int(q[1]) - 1 for q in p)))
            groups.setdefault(cur, set()).update(int(q[0]) - 1 for q in p)
    return np.array(v, np.float64), np.array(vt, np.float64), faces, {k: np.array(sorted(s)) for k, s in groups.items()}


@functools.lru_cache(400)
def target(name):
    d = np.zeros((len(base()[0]), 3))
    with gzip.open(os.path.join(T, name + '.target.gz'), 'rt') as f:
        for ln in f:
            if ln[:1] in '#\n':
                continue
            i, x, y, z = ln.split()
            d[int(i)] = (float(x), float(y), float(z))
    return d


def _split(x, names, knots):
    for (a, b), (n, m) in zip(zip(knots, knots[1:]), zip(names, names[1:])):
        if x <= b:
            t = (x - a) / (b - a)
            return [(n, 1 - t), (m, t)]
    return [(names[-1], 1.0)]


def shape(gender=0., age=.5, muscle=.5, weight=.5, proportions=.5, height=.5, cup=.5, firm=.5, race=None, detail=None):
    """gender 0 female .. 1 male; age 0 baby, .1875 child, .5 young, 1 old. detail: {target: weight}; 'x-*' style names with a
    leading '|' are applied to the left and right copies ('|cheek/cheek-bones-incr')."""
    P = base()[0].copy()
    G = [(g, w) for g, w in (('female', 1 - gender), ('male', gender)) if w > 1e-4]
    A = [(a, w) for a, w in _split(age, ('baby', 'child', 'young', 'old'), (0, .1875, .5, 1)) if w > 1e-4]
    M = [(m + 'muscle', w) for m, w in _split(muscle, ('min', 'average', 'max'), (0, .5, 1)) if w > 1e-4]
    W = [(m + 'weight', w) for m, w in _split(weight, ('min', 'average', 'max'), (0, .5, 1)) if w > 1e-4]
    R = race or {'caucasian': 1.}
    for g, wg in G:
        for a, wa in A:
            for r, wr in R.items():
                P += target(f'macrodetails/{r}-{g}-{a}') * wg * wa * wr
            for m, wm in M:
                for k, wk in W:
                    w = wg * wa * wm * wk
                    P += target(f'macrodetails/universal-{g}-{a}-{m}-{k}') * w
                    if abs(proportions - .5) > 1e-3:
                        n = 'ideal' if proportions > .5 else 'uncommon'
                        P += target(f'macrodetails/proportions/{g}-{a}-{m}-{k}-{n}proportions') * w * abs(proportions - .5) * 2
                    if abs(height - .5) > 1e-3:
                        n = 'max' if height > .5 else 'min'
                        P += target(f'macrodetails/height/{g}-{a}-{m}-{k}-{n}height') * w * abs(height - .5) * 2
                    if g == 'female' and a in ('child', 'young', 'old'):
                        for c, wc in _split(cup, ('min', 'average', 'max'), (0, .5, 1)):
                            for f, wf in _split(firm, ('min', 'average', 'max'), (0, .5, 1)):
                                if wc * wf < 1e-4 or (c == 'average' and f == 'average'):
                                    continue
                                n = f'breast/{g}-{a}-{m}-{k}-{c}cup-{f}firmness'
                                if os.path.exists(os.path.join(T, n + '.target.gz')):
                                    P += target(n) * w * wc * wf
    for n, w in (detail or {}).items():
        if n[0] == '|':
            d, f = n[1:].split('/')
            P += target(f'{d}/l-{f}') * w + target(f'{d}/r-{f}') * w
        else:
            P += target(n) * w
    return to_blender(P)


def to_blender(P):
    return np.stack([P[:, 0], -P[:, 2], P[:, 1]], 1) * .1


def joint(P, name):
    return P[base()[3]['joint-' + name]].mean(0)


def ground(P):
    P[:, 2] -= P[base()[3]['body'], 2].min()
    return P


@functools.lru_cache(1)
def weights():
    """{bone: (index array, weight array)} of the default MakeHuman rig"""
    w = json.load(open(os.path.join(MPFB, 'rigs', 'standard', 'weights.default.json')))['weights']
    return {b: (np.array([p[0] for p in l], int), np.array([p[1] for p in l])) for b, l in w.items() if l}


def faces(*groups):
    """faces and uv faces of the wanted groups; vertex ids are kept"""
    return [f for g, f, t in base()[2] if g in groups], [t for g, f, t in base()[2] if g in groups]
