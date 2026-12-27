"""looks at what lighter.py made and throws out what a player would notice. Run it after every lighter.py, for the same names:
    python lighter_check.py [names] [--pictures DIR]      needs embreex; a quarter of an hour for all
far:    drawn from 10 to 25 metres on a small screen of 576 lines beside the full model. The distance from which on nobody sees a difference goes into catalog.json as light.far.err, in the unit the game counts with (err * 149 = metres on the weakest phone); what is still seen at 25 metres is deleted.
shade:  how much false darkness it throws on the thing itself and how much shadow the floor loses or gains. If the blocks are too coarse the thing's own surface with few triangles is taken, otherwise none.
near:   printed, and with --pictures drawn beside the full one from 1.5 metres: look at them. What is bad goes into WHOLE, LOOKING or ALIVE in lighter.py"""
import sys, os; sys.path[:0] = [os.path.dirname(os.path.abspath(__file__))]
from lighter_view import *; from lighter import load, write, shade_fine, moved, outline, Tri, solid, CAT, STAND
STEPS, PER_ERR = (10, 13, 16, 20, 25), 149.
SHARE, PEAK = .12, .25                      # of a far version: share of the thing that changed, and the strongest place
DARK, MORE, LESS = .05, .13, .35            # of a stand-in for the shadow
SUN = [unit(np.array(q, float)) for q in ((.5, -.6, .8), (-.8, -.4, .5), (.1, -.9, .35), (.3, .8, .7), (-.6, .2, 1.), (.05, -.05, 1), (.9, -.2, .2))]
def with_rest(g, f):
    """parts without a lighter version stay as they are"""
    q = np.isin(f.part, [i for i, n in enumerate(f.names) if n not in g.names]) if len(f.names) > 1 or len(g.names) > 1 else np.zeros(len(f.P), bool); n = len(g.mats)
    return g if not q.any() else Geo(P=np.r_[g.P, f.P[q]], N=np.r_[g.N, f.N[q]], U=np.r_[g.U, f.U[q]], C=np.r_[g.C, f.C[q]], M=np.r_[g.M, f.M[q] + n], mats=g.mats + f.mats)
def far_from(f, g, wall, shade):
    """metres from which on nobody notices, or None"""
    g = with_rest(g, f); good = None
    for d in STEPS[::-1]:
        for yaw in (25, -50) if wall else (25, -50, 200):
            a, m = view(f, d, yaw, like=f, shadow=f); b, n = view(g, d, yaw, like=f, shadow=None if shade else f); D = np.abs(blur(a, 1) - blur(b, 1)).max(-1); body = (m > .3) | (n > .3)
            if body.any() and (D > .15)[body].mean() > SHARE or blur(D, 2.5).max() > PEAK: return good
        good = d
    return good
def shadow(f, s, k=5000):
    """false darkness on the thing, shadow on the floor that is too much and that is missing"""
    s = with_rest(s, f); rg = np.random.default_rng(1); w = f.area * ~f.clear; i = rg.choice(len(f.P), k, p=w / w.sum()); p = np.einsum('ij,ijk->ik', rg.dirichlet((1, 1, 1), k), f.P[i]); n = f.F[i]; dark = seen = more = less = both = 0
    hit = lambda o, d, g: g.cast(o, np.broadcast_to(d, o.shape).copy(), skip_clear=True, cull=False)[0] >= 0
    for d in SUN:
        a = n @ d > .15; o = p[a] + n[a] * .004; dark += (~hit(o + d * .004, d, f) & hit(o + n[a] * .015 + d * .03, d, s)).sum(); seen += a.sum()
        if d[2] > .3:
            off = -d[:2] / d[2] * (f.hi[2] - f.lo[2]); lo, hi = np.minimum(f.lo[:2], f.lo[:2] + off), np.maximum(f.hi[:2], f.hi[:2] + off); X, Y = np.meshgrid(np.linspace(lo[0], hi[0], 100), np.linspace(lo[1], hi[1], 100)); q = np.stack([X.ravel(), Y.ravel(), np.full(X.size, f.lo[2] - .002)], 1); x, y = hit(q, d, f), hit(q, d, s); more += (~x & y).sum(); less += (x & ~y).sum(); both += (x | y).sum()
    return dark / seen, more / max(1, both), less / max(1, both)
def fits(v): return v[0] <= DARK and v[1] <= MORE and v[2] <= LESS
def judge(t, info, pictures=None):
    L = info['light']; path = f'{ART}/Models/{t}_'; f = Geo(t); said = []
    def drop(k): L.pop(k); os.path.exists(path + k + '.fbx') and os.remove(path + k + '.fbx'); os.path.exists(path + k + '.fbx.meta') and os.remove(path + k + '.fbx.meta')
    if 'shade' in L:
        v = shadow(f, Geo(t + '_shade')); note = 'blocks'
        if not fits(v):
            parts, mats = load(f'{ART}/Models/{t}.fbx'); full = Tri.join([p for p, _ in parts.values()]); body = full[np.array([solid(m) for m in mats])[full.M]]
            for budget in (190, STAND):
                s = shade_fine(parts, mats, budget)
                if s is None or sum(map(len, s.values())) > min(STAND, len(body) * .7): continue
                write(path + 'shade.fbx', s, mats + ['mat_far'], {k: q[1] for k, q in parts.items()}, True); v = shadow(f, Geo(t + '_shade'))
                if fits(v): al = Tri.join(list(s.values())); L['shade'] = dict(tris=len(al), err=round(moved(body, al, not info['wall']), 4), outline=round(outline(body, al), 3), parts=sorted(s), of=L['shade'].get('of')); note = f'own surface {len(al)}'; break
            else: drop('shade'); note = 'none'
        said.append('shade ' + note + ' %.2f %.2f %.2f' % v)
    if 'far' in L:
        g = Geo(t + '_far'); d = far_from(f, g, info['wall'], 'shade' in L); said.append(f'far from {d}')
        if d is None: drop('far')
        else: x = L['far']; x['moved'] = x.get('moved', x['err']); x['err'] = round(max(x['moved'], d / PER_ERR), 4)
    if 'near' in L:
        g = Geo(t + '_near'); w = []
        for yaw in (-40, 25): a, _ = view(f, 1.5, yaw, like=f, shadow=f); b, _ = view(g, 1.5, yaw, like=f); w.append((*differ(a, b), a, b))
        w = max(w, key=lambda x: x[1]); said.append('near changed %.3f strongest %.2f' % w[:2])
        if pictures: pic(np.concatenate([w[2], w[3]], 1)).save(f'{pictures}/{t}.jpg', quality=88)
    for k in ('near', 'far', 'shade'):
        if k in L: L[k]['tris'] = len(Geo(f'{t}_{k}').P)
    print(f'{t:22}', '   '.join(said), flush=True)
def main():
    a = sys.argv[1:]; pictures = a[a.index('--pictures') + 1] if '--pictures' in a else None; names = [x for i, x in enumerate(a) if x[:2] != '--' and (i == 0 or a[i - 1] != '--pictures')]; types = json.load(open(CAT))['types']; done = {}
    if pictures: os.makedirs(pictures, exist_ok=True)
    try:
        for t in names or [t for t in types if types[t].get('light')]:
            if types[t].get('light'): judge(t, types[t], pictures); done[t] = types[t]['light']
    finally:
        c = json.load(open(CAT))
        for t, l in done.items():
            if l: c['types'][t]['light'] = l
            else: c['types'][t].pop('light', None)
        json.dump(c, open(CAT, 'w'), indent=1)
if __name__ == '__main__': main()
