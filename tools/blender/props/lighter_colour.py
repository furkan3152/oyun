"""When a colour changes in mats.py: the lighter versions carry some colours in their points (cloths drawn as one, everything that is far away). This gives those points the new colour. No triangle moves, nothing in the catalog changes.
    python lighter_colour.py OLD_DIR [names]      OLD_DIR holds the materials.json and the T_props_palette.png from before the change. Run it once after build.py; a prop that build.py made again needs lighter.py instead"""
import json, os, sys, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np, lighter as li
from scipy.spatial import cKDTree
NEW = dict(li.MATJ); PAL = 'T_props_palette.png'
def shown(mats, F, uv, table, pal, plain):
    """colour of these places by one table of materials, without occlusion; plain = the colour of the cloth alone, as in the near version"""
    li.MATJ.clear(); li.MATJ.update(table); li._pic.pop(PAL, None)
    if pal: li._pic[PAL] = pal
    c = np.zeros((len(uv), 3))
    for k, m in enumerate(mats):
        i = F == k
        if i.any(): c[i] = np.repeat(li.hexl(table[m]['baseColor'])[None], i.sum(), 0) if plain else li.paint_of(m, uv[i])
    return c
def old_palette(path):
    from PIL import Image
    im = Image.open(path).convert('RGB'); return np.asarray(im, np.uint8), li.linear(np.asarray(im.resize((1, 1), Image.BOX), float)[0, 0] / 255)
def points(T, B):
    """places all over the surface, the large triangles with more of them"""
    a = li.fnormal(T.P)[1]; n = np.clip((a / max(a.sum(), 1e-9) * 6000).astype(int), 1, 60); i = np.repeat(np.arange(len(T)), n); r = np.random.default_rng(1).random((len(i), 2)); s = np.sqrt(r[:, 0]); w = np.stack([1 - s, s * (1 - r[:, 1]), s * r[:, 1]], 1) * .96 + .0133
    return np.einsum('ij,ijk->ik', w, T.P[i]), np.einsum('ij,ijk->ik', w, T.U[i]), T.M[i]
def main():
    old = json.load(open(sys.argv[1] + '/materials.json'))['materials']; pal = old_palette(sys.argv[1] + '/' + PAL); types = json.load(open(li.CAT))['types']; t0 = time.time(); n = 0
    for t in sys.argv[2:] or sorted(types):
        L = types[t].get('light') or {}; todo = [k for k in ('near', 'far') if k in L and any(m == 'mat_far' or m.startswith('mat_light') for m in L[k].get('materials', ()))]
        if not todo or any(m not in old for m in types[t]['materials']): continue
        parts, mats = li.load(f'{li.ART}/Models/{t}.fbx'); full = li.Tri.join([p for p, _ in parts.values()]); X, U, M = points(full, None); part = {}
        a, b = shown(mats, M, U, old, pal, False), shown(mats, M, U, NEW, None, False); ca, cb = shown(mats, M, U, old, pal, True), shown(mats, M, U, NEW, None, True)
        if np.abs(a - b).max() < .004 and np.abs(ca - cb).max() < .004: continue
        fold = [(li.folded_name(m) or ('',))[0] for m in mats]; big = max(types[t]['size'])
        for k in todo:
            f = f'{li.ART}/Models/{t}_{k}.fbx'
            if not os.path.exists(f): continue
            lp, lm = li.load(f); hit = 0.
            for name, (Q, _) in lp.items():
                for j, m in enumerate(lm):
                    if m != 'mat_far' and not m.startswith('mat_light'): continue
                    face = np.flatnonzero(Q.M == j)
                    if not len(face): continue
                    far = m == 'mat_far'; s = np.arange(len(X)) if far else np.flatnonzero(np.isin(M, [i for i, x in enumerate(fold) if x == m]))
                    if not len(s): continue
                    o, w = (a, b) if far else (ca, cb); P = Q.P[face]; P = (P * .8 + P.mean(1, keepdims=True) * .2).reshape(-1, 3); C = Q.C[face].reshape(-1, 3); q = min(48 if far else 24, len(s)); d, i = cKDTree(X[s]).query(P, q); d, i = d.reshape(len(P), q), s[i.reshape(len(P), q)]
                    sh = np.clip((o[i] * C[:, None]).sum(2) / np.maximum((o[i] ** 2).sum(2), 1e-6), 0, 1.25); miss = np.linalg.norm(o[i] * sh[..., None] - C[:, None], axis=2) / np.maximum(np.linalg.norm(C, axis=1), .02)[:, None]; e = (miss + d / (big * .15)).argmin(1); r = np.arange(len(P)); e_, sh = i[r, e], sh[r, e]
                    new = np.clip(C + sh[:, None] * (w[e_] - o[e_]), 0, 1); hit = max(hit, float(np.abs(new - C).max())); Q.C[face] = new.reshape(-1, 3, 3)
            if hit > .004: li.MATJ.clear(); li.MATJ.update(NEW); li.write(f, {x: v[0] for x, v in lp.items()}, lm, {x: v[1] for x, v in lp.items()}); n += 1
        print(t, *todo, f'{time.time() - t0:.0f}s', flush=True)
    print(n, 'files')
main()
