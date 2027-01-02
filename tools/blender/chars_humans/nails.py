"""Finger nails and the folds over the joints, painted into the hand sheets of the first person arms. fp.py and duo_fp.py call it once, right after they have written the clean sheets.
python nails.py who [base]     by hand, on clean sheets only: the json remembers it and a second call does nothing"""
import sys, json, numpy as np
from paths import OUT
from duo_fp import load, mq, smooth, unit
def fingers(o, V, hd):
    "for each of the ten: the axis of its last bone measured on the skin, tip, back of the finger, half its width, and the joints behind it"
    names = {g.name: g.index for g in o.vertex_groups}; W = np.zeros((len(V), len(names)))
    for v in o.data.vertices:
        for g in v.groups: W[v.index, g.group] = g.weight
    out = []
    for S, sg in (('Left', 1), ('Right', -1)):
        for f in ('Thumb', 'Index', 'Middle', 'Ring', 'Little'):
            b = 'Ring' if f == 'Little' else f; m = W[:, names[S + b + 'Distal']] > .6; D, I, Pj = hd[S + b + 'Distal'], hd[S + b + 'Intermediate'], hd[S + b + 'Proximal']; a = unit(D - I); sh = np.zeros(3)
            if b == 'Ring':      # the little finger goes with the ring finger: two heaps of points side by side
                y = V[:, 1]; c = np.array([y[m].min(), y[m].max()])
                for _ in range(20): k = np.abs(y[m, None] - c).argmin(1); c = np.array([y[m][k == i].mean() for i in (0, 1)])
                lit = np.abs(y - c.max()) < np.abs(y - c.min()); m &= lit if f == 'Little' else ~lit
            P = V[m]; tip = (P @ a).max(); q = P[(P @ a) > tip - .020]; u, s, vt = np.linalg.svd(q - q.mean(0)); 
            if f == 'Little': a = unit(unit(vt[0] * np.sign(vt[0] @ a)) + a)
            if f == 'Thumb': ax = unit([.25, .35 * sg, .90 * sg]); up = -np.cross(ax, a)
            else: up = np.array([0, 0, 1.])
            up = unit(up - a * (up @ a)); side = np.cross(a, up); t = P @ a; tip = t.max(); r = P[(t > tip - .012) & (t < tip - .005)]; mid = (r @ side).min() / 2 + (r @ side).max() / 2; half = np.ptp(r @ side) / 2
            if f == 'Little': sh = side * (mid - D @ side); j = [np.array(D) + sh - a * .004, np.array(I) + sh - a * .010]
            else: j = [D, I]
            out.append(dict(f=f, m=m, a=a, up=up, side=side, tip=tip, mid=mid, half=half, joints=j, bone=S + b, axis2=unit(I - Pj)))
    return out, W, names
SIZE = dict(Thumb=(.0145, .80), Index=(.0118, .78), Middle=(.0122, .78), Ring=(.0116, .78), Little=(.0095, .78))      # length, share of the finger's width
def paint(who, base=None, size=2048):
    from PIL import Image; import duo_fp; keep = duo_fp.OUT
    if base: duo_fp.OUT = base
    d = f'{base or OUT}/{who}_FP'; js = json.load(open(f'{d}/{who}_FP.json'))
    if js.get('nails'): print('nails: already there', who); return
    m, o, V, hd = load(who); duo_fp.OUT = keep; pt = mq()[1]; R = m.Raster(o.data, size, pad=2.); P = R.attr(V).astype(float); N = R.attr(m.vnormals(o.data)).astype(float); N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9; F, W, names = fingers(o, V, hd); b = f'{d}/T_{who}_FP_Hands'; nz = pt.Noise(5)
    raw = {k: np.asarray(Image.open(f'{b}_{k}.png'), np.float32)[::-1] / 255 for k in ('BC', 'N', 'MOS')}; H0, W0 = raw['BC'].shape[:2]; big = lambda im: np.repeat(np.repeat(im, size // H0, 0), size // W0, 1); BC, Nn, MOS = (big(raw[k]) for k in ('BC', 'N', 'MOS'))
    col = BC[R.mask][:, :3].astype(float).copy(); sm = MOS[R.mask][:, 3].astype(float).copy(); h = np.zeros(len(P)); on = np.zeros(len(P)); fb = lambda x, fr, oc=3: nz.fbm(P + x, fr, oc) - .5
    def lay(c, w, s=None): w = np.clip(w, 0, 1); col[:] = col * (1 - w[:, None]) + np.asarray(c) * w[:, None]; on[:] = np.maximum(on, w); (sm.__setitem__(slice(None), sm * (1 - w) + s * w) if s is not None else None)
    for q in F:
        wd = R.attr(q['m'].astype(float)); near = smooth(.3, .7, wd); t = q['tip'] - P @ q['a']; x = P @ q['side'] - q['mid']; back = N @ q['up']; L, k = SIZE[q['f']]; w = q['half'] * k; skin = np.median(col[(wd > .8) & (t > .013) & (t < .022) & (back > .2)], 0); red = skin * [1.02, .90, .88]
        lay(red * (1 + .10 * fb(1, 160))[:, None], near * smooth(.021, .014, t) * .85, .42)                 # the pale patch of the old picture, which was no nail, goes under skin
        y = (t - .0004) / L; g = np.abs(x) / w; r = np.maximum(g, 0) ** 3.2 + np.maximum((y - .45) / .55, 0) ** 2.4; e = (1 - r) * w * .5; lim = smooth(-.15, .20, back) * near * (t > -.002); plate = smooth(-.00020, .00025, e) * lim
        rim = np.exp(-((e + .0002) / .00055) ** 2) * lim * smooth(.0006, .0022, t + (g > .8) * .002); lay(skin * [.60, .47, .44], rim * .80); fold = np.exp(-((e + .0016) / .0011) ** 2) * lim * smooth(.002, .005, t); h += fold * .00022 - rim * .00022
        nail = np.array([.70, .485, .42]) * (.5 + .5 * skin.mean() / .53); c = nail[None] * (1 + .05 * fb(3, 420, 2) + .06 * np.cos(np.clip(g, 0, 1) * np.pi / 2))[:, None]; lay(c, plate, .64); lay(nail * [1.10, 1.22, 1.24], plate * smooth(.9, .98, y + .16 * (1 - g ** 2) - .06) * .5); free = smooth(.0017, .0009, t + .0005 * g ** 2); lay([.80, .715, .61], plate * free * .85); lay(skin * [.55, .42, .38], plate * np.exp(-((t - .0020 + .0004 * g ** 2) / .00025) ** 2) * .35); h += plate * (.00022 + .000006 * np.sin(x / .0011 * 2 * np.pi)) 
        if q['f'] == 'Thumb': pass
        for i, J in enumerate(q['joints']):          # folds over the joints: flat arcs that open when the finger bends
            A = q['a'] if i == 0 else q['axis2'] if q['f'] != 'Little' else q['a']; s = (P - J) @ A; lat = (P - J) @ q['side']; inn = R.attr(sum(W[:, names[q['bone'] + z]] for z in ('Proximal', 'Intermediate', 'Distal')).astype(float)); lm = smooth(.35, .75, inn) * smooth(.05, .5, back) * smooth(q['half'] * 1.25, q['half'] * .8, np.abs(lat)); n = 3 if i == 0 else 5; sp = .0017 if i == 0 else .0021
            for j in range(n): z = (j - (n - 1) / 2) * sp; l = s - z * (1 + .8 * (lat / q['half']) ** 2) + .0012 * fb(11 + j, 210, 2); a_ = (1 - .22 * abs(j - (n - 1) / 2)) * lm * (.6 + .8 * (fb(31 + j, 90, 2) + .5)); g_ = np.exp(-(l / .00038) ** 2) * a_; h -= .00030 * g_; lay(col * [.80, .70, .67], g_ * .62)
            lay(col * [1.03, .90, .87], lm * smooth(.0085, .002, np.abs(s)) * .55)
    half = lambda im: np.asarray(im).reshape(H0, size // H0, W0, size // W0, -1).mean((1, 3)); wi = half(R.dilate(R.image(np.repeat(on[:, None], 3, 1))))[..., :1]; mix = lambda a, n: a * (1 - wi) + n * wi
    im = mix(raw['BC'][..., :3], half(R.dilate(R.image(col)))); m.save_png(f'{b}_BC.png', im); x = MOS.copy(); x[R.mask, 3] = sm; x[..., 3] = R.dilate(x[..., 3:4])[..., 0]; o_ = raw['MOS'].copy(); o_[..., 3:4] = mix(o_[..., 3:4], half(x)[..., 3:4]); m.save_png(f'{b}_MOS.png', o_)
    q = R.normal_from_height(h) * 2 - 1; q = half(q); a = raw['N'][..., :3] * 2 - 1; z = np.stack([a[..., 0] * (1 - .5 * wi[..., 0]) + q[..., 0], a[..., 1] * (1 - .5 * wi[..., 0]) + q[..., 1], np.maximum(a[..., 2], .05) * q[..., 2]], -1); z /= np.linalg.norm(z, axis=-1, keepdims=True); m.save_png(f'{b}_N.png', z * .5 + .5)
    js['nails'] = True; json.dump(js, open(f'{d}/{who}_FP.json', 'w'), indent=1); print('nails', who, [(q['f'], round(q['half'] * 1000, 1)) for q in F[:5]])
if __name__ == '__main__': paint(sys.argv[1], *(sys.argv[2:3]))
