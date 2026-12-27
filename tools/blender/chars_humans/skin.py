"""Head, hands and other visible skin of one person, with eyes, teeth, tongue, lashes. The colour starts from the soft (blurred) part of the CC0 MakeHuman
skins; everything that gives a face its character is painted on top by position on the neutral base mesh, so it lands in the same place on every face."""
import numpy as np, glob, functools
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
import mh, forge as fg
from forge import lin, srgb, lum, smooth, unit
S = mh.PACK + '/sys/'
# atlas of the `skin` material: (source box in the base uv square) -> (box in the atlas). all with v up
HEADB, HANDB, FULLB = (.636, .140, 1.0, .824), (.355, .005, .770, .200), (0, 0, 1, 1)
RECT = dict(head=(0, 0, .532, 1.0), hands=(.540, .784, .995, .998), body=(.540, .325, .995, .780), eye=(.540, .09, .765, .315), teeth=(.772, .09, .995, .315))
TONE = np.array([.90, .85, .81])      # the tones in cast.py were picked by eye on a bright screen; indoor light wants them a little deeper
P0 = None
def neutral():
    global P0
    if P0 is None: P0 = mh.toB(mh.base().v)
    return P0
def blob(p, c, r, mirror=True, e=2.0):
    "soft ellipsoid mask around a point of the neutral head"
    c, r = np.array(c, float), np.array(r, float); q = p.copy()
    if mirror: q[..., 0] = np.abs(q[..., 0])
    return np.exp(-.5 * (np.abs((q - c) / r) ** e).sum(-1))
def body_uv(ft):
    "atlas uv and region of the body faces"
    b = mh.base(); u = np.where(ft[..., None] >= 0, b.vt[np.maximum(ft, 0)], 0); k = (ft >= 0).sum(1); c = u.sum(1) / k[:, None]; reg = np.full(len(ft), 2); reg[(c[:, 0] > .640) & (c[:, 1] > .149) & (c[:, 1] < .82)] = 0; reg[(c[:, 0] > .358) & (c[:, 0] < .766) & (c[:, 1] < .198)] = 1; o = u.copy()
    # the head island and the torso island touch in u .64-.75: tell them apart by height on the body
    return u, reg
def head_faces():
    b = mh.base(); f = b.f[mh.faces('body')]; ft = b.ft[mh.faces('body')]; from scipy.sparse.csgraph import connected_components
    q = ft[:, 3] >= 0; e = np.vstack([ft[:, [0, 1]], ft[:, [1, 2]], ft[q][:, [2, 3]]]); k, l = connected_components(sparse.coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (len(b.vt),) * 2), directed=False); return f, ft, l[ft[:, 0]]
def place(u, box, rect): return (u - box[:2]) / (np.array(box[2:]) - box[:2]) * (np.array(rect[2:]) - rect[:2]) + rect[:2]
def mean_tone(im): return np.median(im[int(im.shape[0] * .42):int(im.shape[0] * .58), int(im.shape[1] * .52):int(im.shape[1] * .58)].reshape(-1, 3), 0)

def source(c, w, h, box):
    "the painted CC0 skin a person starts from; skin2 = (another age of the same kind, share) puts first lines into a young face"
    r = lambda n: fg.load(glob.glob(S + 'skins/' + n + '/*diffuse*.png')[0], w, h, box)[..., :3]; a = r(c['skin'])
    if c.get('skin2'): n, k = c['skin2']; b = r(n); m = lambda im: np.maximum(np.median(im.reshape(-1, 3), 0), .02); a = np.clip(a * (1 - k) + b * (m(a) / m(b)) * k, 0, 1)
    return a
def trim(c): return c.get('neat') or c.get('trim')      # the barber's outline round the ears
def neat(x, y, z, hairs=0.):
    "a barber's outline: short sideburns to the middle of the ear, free ears, a rounded nape. x = distance from the middle; > 0 where hair grows (metres to the edge)"
    t = smooth(.722, .752, z); edge = -.0655 - .0135 * t - .004 * smooth(.752, .785, z); f = y - edge; low = np.where(y < -.040, .711, .650 + 7.0 * np.clip(x - .030, 0, .05) ** 1.5 + .60 * np.clip(-.004 - y, 0, .05)); return np.minimum(f, (z - low) * .9) + .0016 * hairs
def strokes(P, lines, k=1.):
    "creases: lines = [(points on the neutral head, width m, depth 0..1)], seen from the front for the face. returns 0..1 (dark line) and its soft neighbourhood"
    a, b = np.zeros(P.shape[:2], 'f'), np.zeros(P.shape[:2], 'f'); x, y, z = np.abs(P[..., 0]), P[..., 1], P[..., 2]
    for pts, w, d in lines:
        q = np.array(pts, float); t = np.linspace(0, 1, 40); s = np.linspace(0, 1, len(q)); q = np.stack([np.interp(t, s, q[:, i]) for i in range(3)], 1); lo, hi = q.min(0) - w * 6, q.max(0) + w * 6; m = (x > lo[0]) & (x < hi[0]) & (z > lo[2]) & (z < hi[2]) & (np.abs(y - q[:, 1].mean()) < .05)
        if not m.any(): continue
        dd, i = cKDTree(q[:, [0, 2]]).query(np.stack([x[m], z[m]], 1)); e = np.sin(np.pi * (i + .5) / 40) ** .6 * d; a[m] = np.maximum(a[m], e * np.exp(-(dd / w) ** 2)); b[m] = np.maximum(b[m], e * np.exp(-(dd / (w * 3.2)) ** 2))
    return a, b
def bristles(P, mask, dens, n=8000, length=(.0014, .0026), seed=3, up=2, way=None):
    "single short hairs on the skin, each drawn along the way it grows; dens = where (0..1). returns 0..1"
    h, w = dens.shape; g = np.random.default_rng(seed); p = np.where(mask, dens, 0).ravel(); ok = p > .02; i = g.choice(np.nonzero(ok)[0], n, p=p[ok] / p[ok].sum()); r, c = np.unravel_index(i, dens.shape); r, c = np.clip(r, 2, h - 3), np.clip(c, 2, w - 3); Ju = (P[r, c + 2] - P[r, c - 2]) / 4; Jv = (P[r + 2, c] - P[r - 2, c]) / 4; X = P[r, c]; sg = np.sign(X[:, 0]); ax = np.abs(X[:, 0]); neck = smooth(.622, .612, X[:, 2]); lip = np.exp(-(((ax - .012) / .012) ** 2 + ((X[:, 2] - .680) / .006) ** 2)); d = np.stack([sg * (.9 * lip - .25 * smooth(.03, .06, ax)), .55 * smooth(.035, .06, ax) - .5 * neck, -1. + .5 * neck], 1) + g.normal(0, .28, (n, 3))
    if way: d = way(X, sg, ax) + g.normal(0, .16, (n, 3))
    a, b, e = (Ju * Ju).sum(1), (Ju * Jv).sum(1), (Jv * Jv).sum(1); D = np.maximum(a * e - b * b, 1e-16); q, s = (Ju * d).sum(1), (Jv * d).sum(1); du, dv = (e * q - b * s) / D, (a * s - b * q) / D; l3 = np.linalg.norm(Ju * du[:, None] + Jv * dv[:, None], axis=1) + 1e-9; L = g.uniform(*length, n) / l3; im = np.zeros((h * up, w * up), 'f'); far = np.hypot(du, dv) * L; good = far < 26; k = g.uniform(.55, 1, n); fr, fc = g.random(n), g.random(n)
    for t in np.linspace(0, 1, 26 * up): y = ((r + fr + dv * L * t) * up).astype(int); x = ((c + fc + du * L * t) * up).astype(int); m = good & (y >= 0) & (y < h * up) & (x >= 0) & (x < w * up); np.maximum.at(im, (y[m], x[m]), (k * (1 - .55 * t))[m])
    im = ndimage.gaussian_filter(im, .55 * up / 2 + .1) * 1.5; return im.reshape(h, up, w, up).mean((1, 3)) * 1.35

def work_hands(P, N, mask, k, seed, res):
    """hands that have carried things: knuckles, veins and sinews on the back, short hair on the forearm, dirt in the nail folds, a few old scratches.
    P, N = neutral position and normal per texel. returns colour factor, height (m), hair 0..1, dry skin 0..1"""
    v = neutral(); J = lambda n: mh.joint(v, 'l-' + n); X = P * np.where(P[..., :1] < 0, np.array([-1, 1, 1.]), 1.); M = N * np.where(P[..., :1] < 0, np.array([-1, 1, 1.]), 1.); wr, el = J('hand'), J('elbow'); F = {i: [J(f'finger-{i}-{j}') for j in (1, 2, 3, 4)] for i in range(1, 6)}; fw = unit(F[3][0] - wr); pn = unit(np.cross(F[5][0] - F[2][0], fw)); pn = pn * np.sign(pn @ (F[3][3] - F[3][0])); back = smooth(.05, .55, -(M @ pn)); red = np.zeros(P.shape[:2]); h = red.copy(); ven = red.copy(); g = np.random.default_rng(seed)
    d = lambda c, r: np.exp(-(((X - c) ** 2).sum(-1)) / r ** 2)
    def line(p, w):
        "distance to a bent line -> 0..1"
        p = np.asarray(p); out = np.zeros(P.shape[:2])
        for a, b in zip(p[:-1], p[1:]): u = b - a; t = np.clip(((X - a) @ u) / (u @ u), 0, 1); q = X - a - t[..., None] * u; out = np.maximum(out, np.exp(-((q - (q @ pn)[..., None] * pn) ** 2).sum(-1) / w ** 2) * ((q ** 2).sum(-1) < .025 ** 2))
        return out
    for i in (2, 3, 4, 5):
        k1, k2, k3 = F[i][:3]; red += .9 * d(k1 - pn * .008, .010) + 1.0 * d(k2 - pn * .006, .0075) + .55 * d(k3 - pn * .005, .006); h += .0007 * line([k1, k1 + (wr - k1) * .72], .0026) * back      # sinew
        for q, r in ((k2, .0075), (k3, .0055)):      # folds over the middle joints
            ax = unit(F[i][3] - k1); t = (X - q) @ ax; h -= .00045 * d(q - pn * .006, r * 1.2) * (.5 + .5 * np.cos(t * 2 * np.pi / .0021)) * back
    red += .8 * d(F[1][1], .010) + .5 * d(F[1][2], .008); K = {i: F[i][0] for i in (2, 3, 4, 5)}; m = lambda a, b, t=.5: a * (1 - t) + b * t; arm = unit(el - wr)
    for p in ([m(K[2], K[3]), m(m(K[2], K[3]), wr, .45) + .003 * fw, m(m(K[3], K[4]), wr, .75), wr + arm * .03, wr + arm * .09 - .010 * np.cross(arm, pn), wr + arm * .15], [m(K[3], K[4]), m(m(K[3], K[4]), wr, .40), m(m(K[3], K[4]), wr, .75)], [m(K[4], K[5]), m(m(K[4], K[5]), wr, .5) , wr + .010 * np.cross(fw, pn) + arm * .02, wr + arm * .10 + .008 * np.cross(arm, pn)]): ven = np.maximum(ven, line(p, .0021))
    ven *= back; h += .0009 * ndimage.gaussian_filter(ven, 1.5 * k); tip = np.zeros_like(red)
    for i in range(1, 6): tip += d(F[i][3], .011)
    n = fg.noise(*P.shape[:2], 26 * k, seed + 1); dirt = np.clip(tip * .8 + red * .25, 0, 1) * smooth(-.4, 1., n); scr = np.zeros_like(red)
    for _ in range(7): c0 = m(K[int(g.integers(2, 6))], wr, g.uniform(.05, .8)) - pn * .008; a = unit(np.cross(pn, g.normal(size=3))); scr = np.maximum(scr, line([c0, c0 + a * g.uniform(.006, .013)], .0006))
    scr *= back; t = np.clip(((X - wr) @ arm) / np.linalg.norm(el - wr), -1, 2); dens = back * smooth(-.10, .22, t) * .9 + .5 * back * sum(d(F[i][0] * .45 + F[i][1] * .55 - pn * .007, .007) for i in (2, 3, 4, 5)); side = np.cross(arm, pn)
    hair = bristles(P, mask, np.clip(dens, 0, 1), 520, (.0045, .0085), seed + 2, way=lambda q, sg, ax: np.stack([sg, sg * 0 + 1, sg * 0 + 1], 1) * unit(side * .9 - arm * .55)); red = np.clip(red, 0, 1.2)[..., None]
    col = (1 - red * np.array([.03, .17, .17])) * (1 - ven[..., None] * np.array([.13, .06, .03])) * (1 - dirt[..., None] * np.array([.20, .26, .32])) * (1 + scr[..., None] * np.array([.10, -.16, -.14])); return col, h, hair, np.clip(red[..., 0] * .5 + scr, 0, 1)

def paint_head(P, c, res, geo):
    """P = neutral position per texel, c = character settings, geo = dict(N, ao, brow alpha image). returns linear colour, height (m), smoothness"""
    h, w = P.shape[:2]; k = res / 2048.; src = source(c, w, h, HEADB); G = lambda im, s: ndimage.gaussian_filter(im, (s * k, s * k, 0) if im.ndim == 3 else s * k)
    x, y, z = P[..., 0], P[..., 1], P[..., 2]; ax = np.abs(x); B = lambda *a, **q: blob(P, *a, **q)
    soft = G(src, 7); a = lin(soft * .72 + G(src, 1.6) * .28); L = lum(lin(G(src, 14)))
    g_ = np.random.default_rng(12); xg = np.linspace(-.12, .12, 400); hairs = np.interp(x + .02 * np.sign(x) * np.clip(z - .78, 0, 1), xg, ndimage.gaussian_filter1d(g_.standard_normal(400), .8) * 1.4)      # roots, as fine streaks that run back over the head
    # scalp: where hair grows. the painted stubble of the source tells where the hairline is
    front = smooth(.772, .800, z + .10 * np.clip(ax - .035, 0, 1)); sc = np.maximum(front, 0); hl = c.get('hairline', .783); back = smooth(-.070, -.045, y - .55 * np.clip(z - .74, -.05, .1)); hz = hl - .30 * np.clip(ax - .030, 0, .05) + c.get('temple', 0) * blob(P, (.050, -.12, .79), (.014, .05, .02))
    top = smooth(-.006, .006, z - hz + .0035 * geo['n1'] + .002 * geo['n2']) * smooth(-.040, -.075, -y - .0 * z) if False else smooth(-.0015, .0035, z - hz + .0015 * geo['n1'] + .0022 * hairs)
    side = smooth(-.004, .005, (y + .088) + .25 * np.clip(z - .745, -.1, .05) + .003 * geo['n1']) * smooth(.655, .675, z + .45 * np.clip(y + .03, -.1, .1)); side = smooth(-.0012, .0040, neat(ax, y, z, hairs + .5 * geo['n1'])) if trim(c) else side; scalp = np.clip(np.maximum(top, side), 0, 1)
    if trim(c): scalp = np.where(y < -.055, np.maximum(top * smooth(.776, .782, z + .45 * np.clip(ax - .048, 0, .05)), side), scalp)
    if trim(c): ear = smooth(.7430, .7395, z) * smooth(.671, .676, z) * smooth(-.0655, -.0625, y) * smooth(-.029, -.034, y) * np.where(y < -.047, smooth(.0700, .0712, ax), smooth(.0740, .0752, ax))
    else: ear = np.clip(blob(P, (.083, -.028, .712), (.014, .022, .034), e=4) * 1.6, 0, 1)
    scalp = scalp * (1 - ear)      # nothing grows on the ear and its root
    scalp = G(scalp.astype('f'), 2)
    face = lin(mean_tone(src)); target = lin(np.array(c['tone'])) * TONE; sk = a * (target / face)
    # flat skin under the source's hair stubble
    sc0 = smooth(.0, .5, np.clip(1 - L / lum(face), 0, 1)) * np.maximum(smooth(.785, .815, z), smooth(-.075, -.05, y) * smooth(.66, .69, z)); sk = sk * (1 - .9 * sc0[..., None]) + target * .97 * .9 * sc0[..., None]
    m = lum(sk)[..., None]; sk = m + (sk - m) * c.get('sat', .95)
    # the three zones painters use: warm middle, cooler jaw, yellower brow, plus slow colour drift
    red = np.array([1.10, .93, .90]); mul = lambda s, col, amt: s * (1 + (np.array(col) - 1) * np.clip(amt, 0, 1)[..., None])
    sk = mul(sk, (1.05, 1.02, .93), B((0, -.14, .775), (.05, .03, .022))); sk = mul(sk, (.95, 1.0, 1.04), B((.03, -.12, .635), (.05, .05, .016)) * (1 - geo['lip'])); sk = mul(sk, (1.04, .985, .96), .8 * geo['n1']); sk = mul(sk, (.97, 1.01, 1.02), .8 * -geo['n1'])
    bl = c.get('blush', .5); sk = mul(sk, (1.16, .82, .80), bl * (B((.047, -.128, .692), (.016, .03, .013)) + .8 * B((0, -.168, .695), (.011, .02, .008)) + .9 * ear + .35 * B((0, -.145, .632), (.012, .03, .010))))
    # sockets: the thin skin round the eyes is a little darker and cooler; short sleep shows under them
    sk = mul(sk, (.86, .80, .82), .55 * B((.031, -.142, .738), (.017, .02, .006))); us = c.get('shadow', .35); under = blob(P, (.030, -.146, .7135), (.0135, .02, .0045), e=2.4) + .6 * blob(P, (.0185, -.145, .7175), (.0055, .02, .0055)); sk = mul(sk, (.74, .66, .76), us * under)
    lid = np.clip(1 - geo['lid'] / .0022, 0, 1); sk = mul(sk, (.92, .62, .60), .55 * lid); sk = mul(sk, (.36, .28, .28), c.get('liner', .35) * np.clip(1 - np.abs(geo['lid'] - .0006) / .0011, 0, 1) * smooth(.7280, .7310, z))
    cr = strokes(P, c['lines']) if c.get('lines') else None
    if cr: sk = mul(sk, (.62, .50, .47), .75 * cr[0]); sk = mul(sk, (.90, .84, .82), .6 * cr[1])
    # lips: keep the source's shape, own colour
    lp = np.clip(geo['lip'], 0, 1)[..., None]; lc = lin(np.array(c['lips'])); lt = lum(sk)[..., None] / max(lum(target), 1e-4); sk = sk * (1 - .8 * lp) + lc * np.clip(lt, .55, 1.2) * .8 * lp; seam = np.exp(-(np.abs(geo['mouth']) / .0011) ** 2) * smooth(.0275, .020, ax) * (y < -.135); sk = mul(sk, (.42, .30, .32), .8 * seam)
    # beard shadow (skin tone cooled and darkened, with short soft strokes), freckles, moles
    be = c.get('beard', 0); bz = smooth(.6925, .682, z - .10 * np.clip(ax - .035, -.02, .1)) * smooth(-.045, -.060, y - .25 * (z - .67)) * smooth(.600, .620, z) * (1 - np.clip(lp[..., 0] * 1.4, 0, 1)) * (1 - .75 * B((.040, -.13, .682), (.012, .03, .010))) * (1 - .6 * blob(P, (.0, -.15, .651), (.006, .02, .003))); bz = np.clip(bz + .8 * B((0, -.155, .6795), (.021, .03, .0045)) * (z < .6845) * (1 - lp[..., 0]), 0, 1) * (1 - .9 * B((.0265, -.14, .6675), (.0065, .03, .0065))); hair = lin(np.array(c['hair']))
    if be: sk = mul(sk, (.80, .84, .90), be * bz); st = np.clip(geo['stub'] * 1.8, 0, 1) * bz * min(1, be * 1.1); sk = sk * (1 - .55 * st[..., None]) + (hair * .8 + .01) * .55 * st[..., None]
    st2 = None
    if c.get('stubble'):
        q = c['stubble']; ck = smooth(.030, .058, ax); bz2 = smooth(.699, .667, z - .24 * np.clip(ax - .044, -.004, .02)) * smooth(-.050, -.062, y - .25 * (z - .67)) * smooth(.592, .610, z); bz2 = np.maximum(bz2, smooth(-.064, -.069, -y * 0 + y + .004) * 0 + smooth(.0585, .0635, ax) * smooth(.722, .714, z) * smooth(-.048, -.054, y) * smooth(-.092, -.080, y)); mo = smooth(.0265, .021, ax) * smooth(.6735, .6755, z) * smooth(.6885, .6850, z + .10 * ax) * (y < -.12) * (.80 + .20 * smooth(.002, .006, ax)); bz2 = np.maximum(bz2 * (1 - .92 * B((.0265, -.14, .6665), (.0050, .03, .0060))) * (1 - .45 * B((.040, -.13, .684), (.012, .03, .008))) * (1 - .7 * B((.0095, -.15, .6545), (.0055, .02, .0032))), mo) * (1 - np.clip(lp[..., 0] * 1.6, 0, 1)); bz2 = np.clip(bz2, 0, 1)
        sk = mul(sk, (.70, .755, .83), q * .78 * G(bz2.astype('f'), 4) * (.9 + .1 * geo['n2'])); st2 = bristles(P, geo['mask'], bz2 * (.45 + .55 * smooth(-.6, .5, geo['n2'])) * (.62 + .38 * smooth(.668, .640, z)), int(15000 * q)); bh = lin(np.array(c.get('beard_col', c['hair']))); st2 = np.clip(st2, 0, 1); sk = sk * (1 - .66 * st2[..., None]) + bh * .66 * st2[..., None]
    fr = c.get('freckles', 0)
    if fr: g = np.random.default_rng(7); q = np.zeros((h, w), 'f'); n = int(420 * fr); X = P[geo['mask']]; ids = np.nonzero(geo['mask'].ravel())[0]; pr = np.exp(-((np.abs(X[:, 0]) - .028) / .024) ** 2 - ((X[:, 2] - .700) / .016) ** 2) * (X[:, 1] < -.10); ii = g.choice(ids, n, p=pr / pr.sum()); q.ravel()[ii] = g.uniform(.4, 1, n); q = ndimage.gaussian_filter(q, 2.0 * k) * (2.0 * k) ** 2 * 5; sk = mul(sk, (.80, .62, .52), np.clip(q, 0, 1) * .7)
    for mx, my, mz, r in c.get('moles', ()): d = np.sqrt((x - mx) ** 2 + (z - mz) ** 2 + (.4 * (y - my)) ** 2); sk = mul(sk, (.42, .30, .26), .85 * smooth(r * 1.35, r * .6, d))
    if 'tan' in c: line, tcol = c['tan']; tm = smooth(line - .004, line + .003, z + .0025 * geo['n1'] - .12 * (y + .06)); sk = sk * (tm[..., None] * np.array(tcol) + (1 - tm[..., None]) * np.array([1.05, 1.03, 1.05]))
    # brows and scalp in the hair colour
    ba = np.clip(smooth(.16, .54, geo['brow']) * c.get('brow_k', 1.0), 0, 1)[..., None]
    if c.get('neat'): bd = np.clip(G(ba[..., 0].astype('f'), 1.5), 0, 1); ba = np.clip(.30 * bd ** 1.5 + .80 * bristles(P, geo['mask'], bd ** 1.8 * (.55 + .45 * smooth(-.5, .4, geo['n3'])), 620, (.0040, .0075), 21, way=lambda X, sg, ax: np.stack([sg * 1., .45 * smooth(.03, .05, ax), .75 * smooth(.026, .008, ax) - .30 * smooth(.034, .052, ax)], 1)), 0, 1)[..., None] * c.get('brow_k', 1.0)
    if True: bc = lin(np.array(c.get('brow_col', c['hair']))) * .9 + .004; sk = sk * (1 - .92 * ba) + bc * .92 * ba
    if c.get('neat'):      # clippered sides and nape: dense single hairs on a dark shadow, so no skin shines between the locks
        sd = np.clip(scalp, 0, 1) * smooth(.805, .775, z); nb = bristles(P, geo['mask'], sd, 26000, (.0035, .0065), 9); bh = hair * .55; sk = sk * (1 - .55 * sd[..., None]) + (bh * .5 + target * .06) * .55 * sd[..., None]; sk = sk * (1 - .85 * nb[..., None]) + bh * .85 * nb[..., None]
    sh = (np.clip(scalp * 1.25, 0, 1) ** 1.6 * min(1., c.get('scalp', .8) * 1.2) * np.clip(.94 + .06 * hairs, .80, 1))[..., None]; sk = sk * (1 - sh) + (hair * .30 + target * .01) * sh
    if 'partline' in c: pl = smooth(.0017, .0006, np.abs(x - c['partline'] * smooth(.03, -.08, y) + .0006 * np.sin(y * 420))) * smooth(.788, .796, z) * smooth(.035, .0, y) * .55; sk = sk * (1 - pl[..., None]) + target * .55 * pl[..., None]      # the pale line of a parting, as thin as a real one
    sk = sk * (.78 + .22 * geo['ao'][..., None] ** 1.2) * np.stack([np.ones((h, w)), .93 + .07 * geo['ao'], .92 + .08 * geo['ao']], -1)
    # relief: only broad things and creases of the source, no pores
    g1 = lum(G(src, 2.0)) - lum(G(src, 9)); hgt = g1 * c.get('crease', .0011) * (1 - scalp) * (1 - .6 * lp[..., 0]); hgt += geo['n3'] * .00001; hgt += lp[..., 0] * .00011 * np.sin((x + .0012 * geo['n2']) * 5200) * smooth(.028, .010, ax); hgt += ba[..., 0] * .0002 - lid * .0001 - seam * .0004; hgt = hgt - (cr[0] * .00042 - cr[1] * .00010) if cr else hgt; hgt = ndimage.gaussian_filter(hgt.astype('f'), .8); hgt = hgt + st2 * .00010 if st2 is not None else hgt
    oil = B((0, -.15, .775), (.030, .03, .014)) + B((0, -.168, .700), (.008, .03, .016)) + .6 * B((.044, -.13, .706), (.010, .03, .006)); smo = .36 + .11 * oil * c.get('oil', 1) + .035 * geo['n2'] + .20 * lp[..., 0] + .42 * lid - .06 * bz * be; smo = smo - .10 * bz2 * c['stubble'] - .10 * st2 if st2 is not None else smo; smo = smo * (1 - scalp) + .30 * scalp; return np.clip(sk, 0, 1), hgt, np.clip(smo, .15, .85)

class Skin: pass
def eye_mesh(v, side, lite=False):
    "one closed eyeball with a cornea bulge; returns v, f, uv (0..1), the weights come from the eye bone"
    c = mh.clo(S + 'eyes/low-poly/low-poly.mhclo'); p = mh.fit(c, v); p = p[p[:, 0] > 0] if side > 0 else p[p[:, 0] < 0]; lo, hi = p.min(0), p.max(0); R = (hi[2] - lo[2]) / 2; ce = (lo + hi) / 2; ce[1] = hi[1] - R if False else lo[1] + R * 1.045; J = mh.joint(v, 'l-eye' if side > 0 else 'r-eye'); ce[[0, 2]] = (ce[[0, 2]] + J[[0, 2]]) / 2
    th = np.radians([0, 9, 17, 24.5, 32, 48, 70, 92] if lite else [0, 7, 13, 18, 21.5, 24.5, 28, 34, 42, 52, 64, 78, 95]); m = 12 if lite else 20; V, U, F_ = [np.zeros(3)], [np.array([.5, .5])], []; iris = np.radians(24.5)
    def rad(t): b = np.clip(1 - (t / np.radians(29)) ** 2, 0, 1); return R * (1 + .055 * b ** 1.2)
    V[0] = np.array([0, -rad(0), 0])
    for i, t in enumerate(th[1:]):
        for j in range(m): a = 2 * np.pi * j / m; r = rad(t); V.append(np.array([np.sin(t) * np.cos(a), -np.cos(t), np.sin(t) * np.sin(a)]) * r); U.append(.5 + .5 * np.sin(min(t, np.pi / 2)) * (1 if t < np.pi / 2 else 1.0) * .98 * np.array([np.cos(a), np.sin(a)]))
    for j in range(m): F_.append([0, 1 + j, 1 + (j + 1) % m, -1])
    for i in range(len(th) - 2):
        for j in range(m): a, b = 1 + i * m + j, 1 + i * m + (j + 1) % m; F_.append([a, a + m, b + m, b])
    V, U, F_ = np.array(V), np.array(U), np.array(F_); F_ = np.where(F_[:, 3:4] < 0, F_[:, [0, 2, 1, 3]], F_[:, ::-1]) if fg.dot(np.cross(V[F_[25, 1]] - V[F_[25, 0]], V[F_[25, 2]] - V[F_[25, 0]]), V[F_[25, 0]]) < 0 else F_
    return V + ce, F_, np.where(F_[..., None] >= 0, U[np.maximum(F_, 0)], 0), ce, R, V
def paint_eye(col, res, seed=0, pupil=.36, tired=0.):
    "colour + smoothness of the eyeball front; col = (outer, inner) iris colours, sRGB"
    g = fg.load(S + 'eyes/materials/grey_eye.png', 1024, 1024); cx, cy, r0 = 302, 302, 302.; yy, xx = np.mgrid[0:res, 0:res]; u = (xx + .5) / res * 2 - 1; w = (yy + .5) / res * 2 - 1; u, w = u / .98, w / .98; r = np.sqrt(u * u + w * w); samp = lambda q: np.stack([ndimage.map_coordinates(q[..., i], [cy + w * r0, cx + u * r0], order=1, mode='nearest') for i in range(3)], -1); src = lin(samp(g[..., :3])); ir = .392; t = r / ir
    fib = lum(src); inner = (t < 1.02); mu = np.median(fib[(t > .5) & (t < .9)]); fib = np.clip(fib / mu, .35, 1.9) ** .8; ang = np.arctan2(w, u); q = smooth(.40, .95, t + .06 * np.sin(ang * 9 + 2 * np.sin(ang * 4)))[..., None]; iris = (lin(np.array(col[1])) * (1 - q) + lin(np.array(col[0])) * q) * fib[..., None]
    iris = iris * (1 + .55 * smooth(-.2, -.9, w / ir)[..., None]) * (1 - .30 * smooth(.2, .9, w / ir)[..., None]); iris = iris * (1 - .80 * smooth(.80, 1.0, t)[..., None]); pu = smooth(pupil + .03, pupil - .03, t)[..., None]; iris = iris * (1 - pu) + .004 * pu
    n = fg.noise(res, res, res / 9, 3 + seed)[..., None]; veins = np.clip(1.15 - lum(src) / np.median(lum(src)[(t > 1.4) & (t < 2)]), 0, 1)[..., None] * smooth(1.25, 2.0, t)[..., None]
    sc = lin(np.array([.875, .845, .815])) * (1 + .03 * n); sc = sc * (1 - np.array([.10, .30, .32]) * (smooth(1.3, 2.5, t)[..., None] * .55 + veins * (.5 + tired))); sc = sc * (1 - .22 * smooth(.2, 1.0, w)[..., None]); k = smooth(.955, 1.05, t)[..., None]; c = iris * (1 - k) + sc * k; return np.clip(c, 0, 1), np.where(t < 1.15, .96, .90), t

def lashes(v, side, n_up=3, lower=True, length=1.0, seed=0):
    "every lash is a thin tapered blade on the helper strips; returns sparse map from base vertices, faces, and is linear in the base mesh (so shapes and weights carry over)"
    c = mh.clo(S + 'eyelashes/eyelashes01/eyelashes01.mhclo'); idx = c.i[:, 0]; p = v[idx]; n = len(idx); e, _, _ = fg.edges(c.f); A = sparse.coo_matrix((np.ones(len(e) * 2), (np.r_[e[:, 0], e[:, 1]], np.r_[e[:, 1], e[:, 0]])), (n, n)).tocsr(); from scipy.sparse.csgraph import connected_components
    k, l = connected_components(A, directed=False); J = mh.joint(v, 'l-eye' if side > 0 else 'r-eye'); g = np.random.default_rng(5 + seed); R, C, D, F_ = [], [], [], []; nv = 0; info = []
    for i in range(k):
        m = np.nonzero(l == i)[0]
        if np.sign(p[m, 0].mean()) != side: continue
        d = np.linalg.norm((p[m] - J), axis=1); up = p[m, 2].mean() > J[2]
        if not up and not lower: continue
        cnt = np.diff(A[m].indptr); root = m[d < d.min() + .30 * (d.max() - d.min())]; lev = {int(a): 0 for a in root}; fr = list(lev)
        rows = [np.array(fr)]
        while fr:
            nx = []
            for a in fr:
                for b in A[a].indices:
                    if int(b) not in lev: lev[int(b)] = lev[a] + 1; nx.append(int(b))
            fr = nx
            if nx: rows.append(np.array(nx))
        paths = []
        for a in rows[0]:
            q = [int(a)]
            while True:
                o = [b for b in A[q[-1]].indices if lev[int(b)] == lev[q[-1]] + 1]
                if not o: break
                dv = p[q[-1]] - (p[q[-2]] if len(q) > 1 else J); o.sort(key=lambda b: -unit(p[b] - p[q[-1]]) @ unit(dv)); q.append(int(o[0]))
            if len(q) > 1: paths.append(q)
        paths.sort(key=lambda q: p[q[0], 0]); info.append((up, len(paths), len(rows))); sub = n_up if up else max(1, n_up - 1)
        for a, b in zip(paths[:-1], paths[1:]):
            for s in range(sub):
                t = (s + g.uniform(.1, .9)) / sub; wd = (.00030 if up else .00020) * g.uniform(.8, 1.2); L = (g.uniform(.75, 1.05) if up else g.uniform(.45, .7)) * length; pts = []
                for h, wk in ((0, 1.), (.45, .8), (1., 0)):
                    x = {}; hh = h * L
                    for q, tw in ((a, 1 - t), (b, t)):
                        u = min(hh * (len(q) - 1), len(q) - 1 - 1e-6); j = int(u); fr_ = u - j; x[q[j]] = x.get(q[j], 0) + tw * (1 - fr_); x[q[j + 1]] = x.get(q[j + 1], 0) + tw * fr_
                    pts.append((x, wk))
                base = nv
                for x, wk in pts:
                    for sg in ((-1, 1) if wk else (0,)):
                        for q, w in x.items(): R.append(nv); C.append(idx[q]); D.append(w)
                        gap = np.linalg.norm(p[a[0]] - p[b[0]]) + 1e-6; off = sg * wk * wd / gap      # sideways along the lid
                        for q, w in ((a[0], -off), (b[0], off)): R.append(nv); C.append(idx[q]); D.append(w)
                        nv += 1
                F_ += [[base, base + 1, base + 3, base + 2], [base + 2, base + 3, base + 4, -1]]
    return sparse.csr_matrix((D, (R, C)), (nv, len(v))), np.array(F_), info
