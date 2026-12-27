"""Hair as many tapered locks (strips) that grow from the scalp, slide over the head and clothes, and carry a painted strand texture with alpha.
Every strip narrows to its tip, so it still reads as hair in a shader that ignores alpha. The scalp under it is painted in the hair colour (skin.py)."""
import numpy as np
from scipy import ndimage
from scipy.spatial import cKDTree
import mh, forge as fg, skin, export as ex
from forge import unit, smooth, lin, srgb
CROWN = np.array([.012, -.022, .846])
def scalp(p, c):
    "0..1 where hair grows, on neutral head positions; matches the painted hairline"
    x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]; hl = c.get('hairline', .783); hz = hl - .30 * np.clip(x - .030, 0, .05) + c.get('temple', 0) * np.exp(-.5 * (((p - [.050, -.12, .79]) / [.014, .05, .02]) ** 2).sum(1)); top = smooth(-.002, .004, z - hz); side = smooth(-.002, .006, (y + .088) + .25 * np.clip(z - .745, -.1, .05)) * smooth(.655, .672, z + .45 * np.clip(y + .03, -.1, .1)); ear = np.exp(-(np.abs((np.stack([x, y, z], 1) - [.083, -.030, .710]) / [.018, .021, .030]) ** 4).sum(1) / 2); side = smooth(-.0012, .0035, skin.neat(x, y, z)) if skin.trim(c) else side; top = np.where(y < -.055, top * smooth(.777, .782, z + .45 * np.clip(x - .048, 0, .05)), top) if skin.trim(c) else top; return np.maximum(top, side) * ((ear < .35) | (x < .0765)) if skin.trim(c) else np.maximum(top, side) * (ear < .35)
def roots(P, n, seed, mask, dmin=None):
    b = mh.base(); f = b.f[mh.faces('body')]; hz = skin.neutral()[f].mean(1); f = f[(hz[:, 2] > .64)]; t = fg.tris(f)[0]; p0 = skin.neutral(); g = np.random.default_rng(seed); c = p0[t].mean(1); m = scalp(c, P.c) * mask(c); a = np.linalg.norm(np.cross(P.v[t[:, 1]] - P.v[t[:, 0]], P.v[t[:, 2]] - P.v[t[:, 0]]), axis=1) * m; k = n * 6; i = g.choice(len(t), k, p=a / a.sum()); w = g.dirichlet((1, 1, 1), k); q0 = np.einsum('ij,ijk->ik', w, p0[t[i]]); q = np.einsum('ij,ijk->ik', w, P.v[t[i]]); ok = scalp(q0, P.c) > .5; q, q0 = q[ok], q0[ok]; dmin = dmin or np.sqrt(a.sum() / 2 / n / np.pi) * 1.25
    keep = []; tree = cKDTree(q); dead = np.zeros(len(q), bool)
    for j in range(len(q)):
        if dead[j]: continue
        keep.append(j); dead[tree.query_ball_point(q[j], dmin)] = True
        if len(keep) >= n: break
    return q[keep], q0[keep]
class Coll:
    def __init__(s, P, cloth=True, z=.35):
        b = mh.base(); f = b.f[mh.faces('body')]; sub = fg.subdivide(f, len(P.v), np.zeros((len(f), 4, 2)), 1); v = sub.S @ P.v; n = fg.normals(v, sub.f); p0 = sub.S @ skin.neutral(); m = (p0[:, 2] > .50) & (np.linalg.norm(n, axis=1) > .5) & ~((np.abs(p0[:, 0]) < .045) & (p0[:, 1] < -.05) & (p0[:, 1] > -.125) & (p0[:, 2] > .60) & (p0[:, 2] < .75)); s.v, s.n, s.p0 = [v[m]], [n[m]], [p0[m]]; s.head = cKDTree(v[m])
        if cloth:
            for hv, ht in P.cols: nn = fg.normals(hv, np.c_[ht, -np.ones(len(ht), int)]); k = hv[:, 2] > z; s.v.append(hv[k]); s.n.append(nn[k]); s.p0.append(np.full((k.sum(), 3), [0, 0, .5]))
        s.v, s.n, s.p0 = np.vstack(s.v), np.vstack(s.n), np.vstack(s.p0); s.t = cKDTree(s.v)
    def push(s, p, off):
        d, i = s.t.query(p, k=3); w = 1 / (d + 1e-4); w /= w.sum(1, keepdims=True); n = unit(np.einsum('ij,ijk->ik', w, s.n[i])); q = np.einsum('ij,ijk->ik', w, s.v[i]); h = fg.dot(p - q, n); near = d[:, 0] < .06; g = np.where(near, np.maximum(off - h, 0), 0); return p + n * g[:, None], n, np.einsum('ij,ijk->ik', w, s.p0[i]), h
def grow(P, co, q, q0, length, flow, seg=6, lift=.35, offs=.006, grav=.25, mess=.15, stiff=.75, wave=(0, 0), seed=0, guard=None):
    "q roots, length (n,), flow(p0, n) -> wanted direction. returns (n, seg+1, 3) and surface normals"
    g = np.random.default_rng(seed); n = len(q); _, nr, p0, _ = co.push(q, np.full(n, -1.)); rnd = g.standard_normal((n, 3)); lift = np.broadcast_to(lift, n); offs = np.broadcast_to(offs, n); d = unit(nr * lift[:, None] + unit(flow(q0, nr)) * (1 - lift)[:, None] + rnd * mess * .4); p = q + nr * offs[:, None] * .25; pts, N = [p], [nr]; sw = np.linspace(.35, 1.45, seg) if seg > 5 else np.linspace(.6, 1.3, seg); sw /= sw.sum(); st = length[:, None]; ph = g.uniform(0, 6.28, n)
    for k in range(seg):
        t = sw[:k + 1].sum(); r = p + d * st * sw[k]; r, nn, pz, h = co.push(r, offs * min(1, .45 + t * 1.5)); r = guard(r, pz) if guard else r; dn = unit(r - p); p = r; pts.append(p); N.append(nn); fr = smooth(.012, .032, h)[:, None] * min(1, grav * 2); want = unit(flow(pz, nn)) * (1 - t * .5) * (1 - fr) + np.array([0, 0, -1]) * (grav * (.6 + t) + 1.4 * fr) + rnd * mess * .5 + g.standard_normal((n, 3)) * mess * .35; d = unit(dn * stiff + want * (1 - stiff))
    pts, N = np.stack(pts, 1), np.stack(N, 1)
    if wave[0]:
        s = np.cumsum(np.r_[0, sw])[None] * length[:, None]; D = unit(np.gradient(pts, axis=1)); sd = unit(np.cross(D, N)); a = wave[0] * smooth(.02, .09, s); f = s * 2 * np.pi / wave[1] + ph[:, None]; pts = pts + sd * (a * np.sin(f))[..., None] + N * (a * .6 * (1 + np.cos(f)))[..., None]
    return pts, N
def strips(P, pts, N, width, cols, tips=.16, cross=2, bulge=.25, seed=0, centre=None, ao0=.45, layer=1.0, soft=.55, tw=0.):
    "pts (n, k, 3) -> strip geometry; cols = (first, last+1) strand columns of the texture"
    g = np.random.default_rng(seed + 9); n, k, _ = pts.shape; D = unit(np.gradient(pts, axis=1)); sd = unit(np.cross(D, N)); up = np.cross(sd, D); a = (g.standard_normal(n) * tw)[:, None, None]; sd, up = sd * np.cos(a) + up * np.sin(a), up * np.cos(a) - sd * np.sin(a); t = np.linspace(0, 1, k); prof = np.interp(t, [0, .25, .65, 1], [.55, 1, .95, tips]); w = np.broadcast_to(width, n)[:, None] * prof[None] * .5; m = cross + 1; s = np.linspace(-1, 1, m); V = pts[:, :, None] + sd[:, :, None] * (w[..., None] * s)[..., None] + up[:, :, None] * ((1 - s ** 2) * bulge * w[..., None])[..., None]
    ce = (mh.joint(P.v, 'head') + mh.joint(P.v, 'head-2')) / 2 if centre is None else centre; ns = unit(V - ce); nl = unit(up[:, :, None] + sd[:, :, None] * s[None, None, :, None] * .7); NN = unit(nl * (1 - soft) + ns * soft); idx = np.arange(n * k * m).reshape(n, k, m); f = np.stack([idx[:, :-1, :-1], idx[:, :-1, 1:], idx[:, 1:, 1:], idx[:, 1:, :-1]], -1).reshape(-1, 4); c = g.integers(cols[0], cols[1], n); fl = g.integers(0, 2, n); u0 = (c[:, None, None] + .06 + .88 * np.where(fl[:, None, None], 1 - (s + 1) / 2, (s + 1) / 2)) / NC; vv = np.broadcast_to((.985 - t * .965)[None, :, None], (n, k, m)); UV = np.stack([np.broadcast_to(u0, (n, k, m)), vv], -1); uv = UV.reshape(-1, 2)[f]; ao = np.broadcast_to((ao0 + (1 - ao0) * smooth(0, .6, t))[None, :, None] * layer, (n, k, m)).reshape(-1)
    V, NN = V.reshape(-1, 3), NN.reshape(-1, 3); q = f[len(f) // 2]
    fn = np.cross(V[f[:, 1]] - V[f[:, 0]], V[f[:, 2]] - V[f[:, 0]]); f = f if (fg.dot(fn, NN[f[:, 0]]) > 0).mean() > .5 else f[:, ::-1]; uv = uv if (fg.dot(fn, NN[f[:, 0]]) > 0).mean() > .5 else uv
    if f[0, 0] != idx[0, 0, 0] and f[0, 3] == idx[0, 0, 0]: uv = uv[:, ::-1]
    return ex.Piece(V, f, uv, NN, np.repeat(np.eye(len(P.nm))[[P.nm.index('Head')]], len(V), 0), 'hair', ao, None, 'Hair')
NC = 8
def texture(P, res=1024, seed=1):
    """strand columns, root at the top (v 1). hair colours: `hair` root/mid, `hair_tip` (colour, start) for grown-out dye, `grey` share of grey strands"""
    c = P.c; g = np.random.default_rng(seed); W = res // NC; A = ex.atlas(res); base, tip = lin(np.array(c['hair'])), c.get('hair_tip'); im = np.zeros((res, res, 3), 'f'); al = np.zeros((res, res), 'f'); hg = np.zeros((res, res), 'f'); v = (np.arange(res) + .5) / res; tt = 1 - v
    for i in range(NC):
        # every card is a few thin locks that part towards the tip and end at different heights: the outline is hair, not a leaf
        n = int(W * .85); m = 3 + i % 4; lc_ = (np.arange(m) + .5 + g.uniform(-.25, .25, m)) / m; ll = np.clip(1 - np.abs(lc_ - .5) * g.uniform(.1, .8, m) - g.uniform(0, .22, m), .5, 1); ll[g.integers(0, m)] = 1.; own = g.integers(0, m, n); x0 = np.clip(lc_[own] + g.normal(0, .26 / m, n), .02, .98); x0[:n // 4] = g.uniform(.03, .97, n // 4); od = np.argsort(x0); x0, own = x0[od], own[od]; stray = g.random(n) < .07; xs = np.arange(W) / W; amp = g.uniform(.004, .022, n) * (1 + i % 3); fr = g.uniform(.6, 2.2, n); ph = g.uniform(0, 6.28, n); L = np.clip(ll[own] * (1 - np.abs(x0 - lc_[own]) * m * g.uniform(.05, .35, n)) - g.exponential(.035, n), .35, 1.0); br = np.exp(g.normal(0, .26, n)) * np.exp(g.normal(0, .12, m))[own]; hue = g.normal(0, 1, n); gy = g.random(n) < c.get('grey', 0); order = g.permutation(n); col = np.tile(base * .55, (res, W, 1)).astype('f'); a = np.zeros((res, W), 'f'); h = np.zeros((res, W), 'f'); wd = g.uniform(.7, 1.5, n) / W * (res / 1024.); gather = np.where(stray, -.25, .72); ro = g.uniform(.0, .055, n)
        for j in order:
            cx = x0[j] + amp[j] * np.sin(tt * fr[j] * 6.28 + ph[j]) + (lc_[own[j]] - x0[j]) * gather[j] * smooth(.15, 1., tt); w = wd[j] * np.clip((L[j] - tt) * 14, 0, 1) ** .5 * np.clip((tt - ro[j]) * 60, 0, 1) ** .5; k = np.exp(-((xs[None] - cx[:, None]) / np.maximum(w, 1e-4)[:, None]) ** 2) * (w > 1e-3)[:, None]; cc = base * br[j] * np.array([1 + .05 * hue[j], 1, 1 - .05 * hue[j]]); cc = cc * .5 + .16 * np.array([1, .98, .95]) if gy[j] else cc; C_ = np.broadcast_to(cc, (res, 3)).copy()
            if tip: ts = smooth(tip[1] - .10, tip[1] + .12, tt + .06 * hue[j])[:, None]; C_ = C_ * (1 - ts) + lin(np.array(tip[0])) * br[j] * ts
            col = col * (1 - k[..., None]) + C_[:, None] * k[..., None]; a = np.maximum(a, k); h = np.maximum(h * (1 - k), k)
        im[:, i * W:(i + 1) * W] = col; al[:, i * W:(i + 1) * W] = np.clip(a * 1.5, 0, 1); hg[:, i * W:(i + 1) * W] = h
    sh = (.42 + .58 * smooth(0, .30, tt))[:, None, None]; im = im * sh; A['BC'] = np.dstack([srgb(np.clip(im, 0, 1)), np.maximum(al, .0)]).astype('f'); A['N'] = fg.height_normal(ndimage.gaussian_filter(hg, (2, .7)) * .0007, .0001 * 1024 / res, .55).astype('f'); A['MOS'] = np.stack([np.zeros((res, res)), .55 + .45 * np.broadcast_to(smooth(0, .4, tt)[:, None], (res, res)), np.zeros((res, res)), np.full((res, res), c.get('hair_gloss', .50)) + .06 * (hg - .5)], -1).astype('f'); s = int(res * .016); lc = srgb(np.minimum(base * .5, .012)); A['BC'][-s:, -s:] = (*lc, 1); A['MOS'][-s:, -s:, 3] = .45; A['N'][-s:, -s:] = (0, 0, 1); return A
def tang(d, n): return d - n * fg.dot(d, n)[:, None]
def clear(P, m, y0=-.020):
    "no lock starts beside a trimmed ear: there the hair is clipped to the skin, painted"
    return m if not skin.trim(P.c) else lambda p: m(p) * (1. - smooth(y0, y0 - .012, p[:, 1]) * smooth(.764, .754, p[:, 2]))
def short(P, top=.068, side=.026, fwd=1.0, part=0., n=(230, 330, 230), lift=.30, mess=.13, width=.0125, fringe=.62, back=.034, sweep=.75, vol=.013):
    "a man's cut: longer, untidy top swept forwards and to one side, tapered sides"
    co = Coll(P, False); P.hairs = []
    def flow(p, nn):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]; r = p - CROWN; r[:, 2] *= .2; r = unit(r); a = np.stack([-r[:, 1] * .55, r[:, 0] * .55, r[:, 2] * 0], 1); f = np.stack([np.full(len(p), sweep) + part * np.sign(x), -np.ones(len(p)) * fwd, np.zeros(len(p))], 1); k = smooth(.79, .83, z)[:, None] * smooth(.03, -.03, y)[:, None]; dn = np.array([[0, .25, -1.]]); w = smooth(.815, .775, z)[:, None]; return tang((r + a) * (1 - k) + f * k + dn * w * 1.6, nn)
    def ln(p, g): z, y = p[:, 2], p[:, 1]; k = smooth(.775, .825, z); b = smooth(-.02, .03, y); L = side * (1 - k) + top * k; L = L * (1 - b * smooth(.80, .74, z)) + back * b * smooth(.80, .74, z); fr = smooth(-.095, -.115, y) * k; L = L * (1 - .55 * smooth(-.045, -.060, y) * smooth(.745, .725, z)); return L * (1 - fr * fringe * g.uniform(0, 1.3, len(p)) - .12 * fr) * g.uniform(.75, 1.2, len(p))
    for i, (m, w, off, lay, cr, sg) in enumerate(((n[0], 1.25, .0025, .62, 1, 4), (n[1], .95, .006, .85, 1, 4), (n[2], .85, vol, 1.0, 1, 5))):
        g = np.random.default_rng(31 + i + P.c.get('seed', 0)); q, q0 = roots(P, m, 3 + i, clear(P, (lambda p: np.ones(len(p))) if i < 2 else (lambda p: smooth(.785, .815, p[:, 2]) + .10))); L = ln(q0, g); k = smooth(.78, .83, q0[:, 2]); pts, N = grow(P, co, q, q0, L, flow, sg, lift=(.06 + lift * k) * (1 if i else .4), offs=off * (.35 + .65 * k), grav=.10, mess=mess * (.4 + .6 * i / 2), stiff=.60, seed=5 + i); P.pieces.append(strips(P, pts, N, width * w * (.68 + .42 * k), (0, 8), .42, cr, .26, i, layer=lay, tw=.12)); P.hairs.append(pts)
def long(P, length=.24, part=.018, bangs=None, wave=(0, .1), n=(130, 210, 130), width=.017, lift=.30, vol=.012, taper=.12, tuck=0., back=None, flip=0., mess=.10, seg=9, grav=.55, stiff=.45, face=.064):
    "parted hair that falls over the head: bob to shoulder length. length = how far below the crown the tips sit (m, neutral head)"
    co = Coll(P, True); k0 = (P.v[mh.group('body')][:, 2].max() - mh.joint(P.v, 'neck')[2]) / .26
    def flow(p, nn):
        x, y, z = p[:, 0] - part * smooth(.03, -.08, p[:, 1]), p[:, 1], p[:, 2]; s = np.where(x > 0, 1., -1.); h = smooth(.79, .835, z); front = smooth(-.070, -.095, y) * smooth(.080, .060, np.abs(p[:, 0]))
        d = np.stack([s * (1.0 * h + .10 + 1.1 * front * (1 - h)), .30 * h + .10 + .55 * front, -1.0 * (1 - h) * (1 - .55 * front) - .12], 1); b = smooth(-.03, .02, y)[:, None]; bk = np.stack([x * 6, np.ones(len(p)) * h, -(1.1 - h)], 1); return tang(d * (1 - b) + bk * b, nn) + np.array([0, 0, -.30]) * (1 - h)[:, None]
    def guard(r, pz):
        "the face stays free: hair slides out to the side of it"
        s = np.where(r[:, 0] > part * .5, 1., -1.); k = smooth(-.050, -.075, pz[:, 1]) * smooth(.800, .785, pz[:, 2]) * smooth(.60, .62, pz[:, 2]); lim = face; g = np.clip(lim - np.abs(r[:, 0]), 0, .05) * k; r = r.copy(); r[:, 0] += s * g; r[:, 1] += g * .25; return r
    zt = .846 - length; lite = P.c.get('head_tris', 9999) < 3000
    for i, (m, w, off, lay, cr) in enumerate(((n[0], 1.35, .003, .55, 1), (n[1], 1.05, .006, .82, 1), (n[2], .80, vol + .003, 1.0, 1 if lite else 2), (44 if lite else 150, 1.2 if lite else .85, vol * .45, .95, 1))):
        g = np.random.default_rng(71 + i); q, q0 = roots(P, m, 13 + i, (lambda p: np.exp(-((p[:, 0] - part * smooth(.03, -.08, p[:, 1])) / (.008 if lite else .0055)) ** 2) * smooth(P.c.get('hairline', .783) - .003, P.c.get('hairline', .783) + .004, p[:, 2]) * smooth(.045, .02, p[:, 1]) + .9 * smooth(.040, .032, np.abs(p[:, 0] - part)) * smooth(-.07, -.09, p[:, 1]) * smooth(P.c.get('hairline', .783) + .010, P.c.get('hairline', .783) + .005, p[:, 2])) if i == 3 else (lambda p: np.ones(len(p))) if i < 1 else (lambda p: smooth(.70, .74, p[:, 2]) + .15) if i < 2 else (lambda p: smooth(.77, .81, p[:, 2]) + .05), dmin=(.0045 if lite else .0032) if i == 3 else None); drop = np.clip(q0[:, 2] - zt, .02, 1); arc = np.sqrt(np.clip(.846 - q0[:, 2], 0, 1)) * 0 + smooth(.77, .845, q0[:, 2]) * .045; L = (drop + arc) * k0 * g.uniform(1 - taper, 1 + taper * .3, len(q)); L = np.where(q0[:, 1] > .0, L * (1 if back is None else back), L)
        if bangs: fr = (q0[:, 1] < -.105) & (np.abs(q0[:, 0]) < bangs[1]) & (q0[:, 2] > .78); L = np.where(fr & (i > 0), bangs[0] * g.uniform(.8, 1.1, len(q)), L)
        pts, N = grow(P, co, q, q0, L, flow, seg, lift=lift * (1 if i else .4) * smooth(.74, .82, q0[:, 2]) + .06, offs=off, grav=grav, mess=mess, stiff=stiff, wave=wave, seed=25 + i, guard=None if bangs and i == 2 else guard)
        if flip: s = np.linspace(0, 1, seg + 1); r = pts - np.array([0, mh.joint(P.v, 'head')[1], 0]); r[..., 2] = 0; pts = pts - unit(r) * (flip * smooth(.72, 1, s))[None, :, None]
        P.pieces.append(strips(P, pts, N, width * w * g.uniform(.8, 1.25, len(q)), (0, 8), .45, cr, .22, i + 3, layer=lay, tw=.10))
def back_(P, bun=None, tail=None, n=(130, 260), width=.015, vol=.007, mess=.05, gloss=0, pull=1.0, height=.735, seg=7, lift=.12, rise=0.):
    "hair combed back: slick (no bun), into a low bun (centre offset radius) or a pony tail (length)"
    co = Coll(P, True); tgt = np.array([0, .035, height])
    def flow(p, nn): x, y, z = p[:, 0], p[:, 1], p[:, 2]; r = tgt - p; r[:, 1] += .03; f = np.stack([-x * .4, np.ones(len(p)), np.full(len(p), .0) - 1.2 * smooth(.02, .05, y) - .25], 1); k = pull; return tang(unit(r) * k + f * (1 - k), nn)
    for i, (m, w, off, lay, cr) in enumerate(((n[0], 1.3, .0025, .7, 1), (n[1], 1.0, vol, 1.0, 1), (n[0] // 2, .75, vol * .55, .9, 1))):
        g = np.random.default_rng(91 + i); hl = P.c.get('hairline', .783); q, q0 = roots(P, m, 23 + i, (lambda p: smooth(-.055, -.075, p[:, 1]) * smooth(hl + .020, hl + .008, p[:, 2] + .30 * np.clip(np.abs(p[:, 0]) - .030, 0, .05))) if i == 2 else clear(P, lambda p: np.ones(len(p)), -.002), dmin=.004 if i == 2 else None); d = np.linalg.norm((q0 - tgt) * [1, 1, 1], axis=1) if (bun or tail) else np.interp(q0[:, 2], [.70, .75, .79], [.030, .045, .088]) * np.ones(len(q0)); L = d * (1.18 if (bun or tail) else 1.) * g.uniform(.92, 1.06, len(q)); pts, N = grow(P, co, q, q0, L, flow, seg, lift=lift * (.25 if bun or tail else 1) + rise * smooth(.80, .83, q0[:, 2]) * smooth(-.05, -.10, q0[:, 1]), offs=off * (.7 if bun or tail else 1) * (1 + 1.0 * rise * smooth(.79, .83, q0[:, 2])), grav=.03, mess=mess * (.25 if bun or tail else 1), stiff=.30 if bun or tail else .55, seed=35 + i); P.pieces.append(strips(P, pts, N, width * w, (0, 8), .42, cr, .20, i + 6, layer=lay))
    k0 = (P.v[mh.group('body')][:, 2].max() - mh.joint(P.v, 'neck')[2]) / .26; c0 = P.v[np.argmin(np.linalg.norm(skin.neutral() - tgt, axis=1) + (np.arange(len(P.v)) > 13379) * 9)]
    if bun: r = bun * k0; ce = c0 + np.array([0, r * .62, 0]); g = np.random.default_rng(7); lite = P.c.get('head_tris', 9999) < 3000; m = 64 if lite else 120; a = g.uniform(0, 2 * np.pi, m); el = g.uniform(-1.05, 1.50, m); th = np.linspace(0, 2.6, 5 if lite else 7); rr = r * g.uniform(.82, 1.04, m); pts = np.stack([np.stack([rr * np.cos(el) * np.cos(a + t), rr * np.sin(el) * .95 * np.ones(m), rr * np.cos(el) * np.sin(a + t)], 1) for t in th], 1); pts = pts[..., [0, 1, 2]] + ce; N = unit(pts - ce); P.pieces.append(strips(P, pts, N, .013 * k0 * (1.35 if lite else 1), (0, 6), .4, 1 if lite else 2, .3, 8, centre=ce, layer=.95, ao0=.7))
    if tail:
        g = np.random.default_rng(17); lite = P.c.get('head_tris', 9999) < 3000; m = 48 if lite else 90; s = np.linspace(0, 1, 9); a = g.uniform(0, 6.28, m); rr = np.sqrt(g.uniform(0, 1, m)) * .020 * k0; o = np.stack([np.cos(a) * rr, np.zeros(m), np.sin(a) * rr], 1); ax = np.stack([np.zeros(9), .022 + .035 * np.sin(np.clip(s * 2.2, 0, np.pi)) ** 1, .012 * np.sin(s * 6) * 0 - tail * s ** 1.15], 1) * k0; sp = np.interp(s, [0, .08, .4, 1], [.45, .8, 1.25, .75]); pts = c0 + ax[None] + np.stack([o[:, None, 0] * sp, o[:, None, 2] * sp * .8, o[:, None, 2] * 0 + g.uniform(-.03, .01, m)[:, None] * s], -1) * 1.0; N = unit(np.stack([o[:, 0], o[:, 2] + .006, o[:, 0] * 0], 1))[:, None].repeat(9, 1); ln, N2, _, _ = co.push(pts.reshape(-1, 3), np.full(m * 9, .004)); P.pieces.append(strips(P, ln.reshape(m, 9, 3), N, .015 * k0 * (1.3 if lite else 1), (0, 8), .45, 1 if lite else 2, .3, 9, centre=c0 + [0, -.03, 0], layer=1, ao0=.6))
def grown(P, part=.026, top=.070, side=.017, back=.030, n=(430, 520, 210), width=.0135, vol=.011, mess=.06, lift=.34, loose=9):
    "a man's short cut that was right two months ago: side parting, the top pushed over and back off the forehead, close at the ears, a few locks that do not listen"
    co = Coll(P, False); hl = P.c.get('hairline', .783); whorl = np.array([-.010, .012, .842]); P.hairs = []
    def flow(p, nn):
        x, y, z = p[:, 0], p[:, 1], p[:, 2]; o = np.ones(len(p)); t = smooth(.782, .812, z); f = smooth(.012, -.040, y); r = p - whorl; r[:, 2] = 0; r = unit(r + [0, 1e-4, 0]); s = smooth(part - .012, part + .010, x + .004 * np.sin(p[:, 1] * 900))[:, None]; fr = smooth(-.085, -.120, y)
        over = np.stack([-o * (1.0 - .25 * fr), .42 + .45 * fr, .9 * fr], 1) * (1 - s) + np.stack([o * .9, .45 * o, -.5 * o], 1) * s
        crown = np.stack([r[:, 0] - .35 * r[:, 1], r[:, 1] + .35 * r[:, 0], -.35 * o], 1); down = np.stack([-.25 * np.sign(x) * smooth(.0, .06, y) * smooth(.74, .66, z), .50 * smooth(.03, -.03, y) + .10, -o], 1)
        tp = over * f[:, None] + crown * (1 - f)[:, None]; return tang(tp * t[:, None] + down * (1 - t)[:, None], nn)
    def ln(p, g):
        x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]; t = smooth(.770, .815, z); b = smooth(-.03, .03, y); low = smooth(.785, .725, z); L = (side * (1 - b) + back * b) * (1 - .30 * low) * (1 - t) + top * (1 - .28 * b) * t; ear = np.exp(-(((x - .078) / .02) ** 2 + ((y + .034) / .030) ** 2 + ((z - .755) / .026) ** 2)); edge = np.clip(smooth(.0, .012, skin.neat(x, y, z)) + smooth(.780, .795, z), 0, 1)
        return L * (1 - .62 * ear) * (.55 + .45 * edge) * g.uniform(.82, 1.12, len(p))
    H = lambda p: smooth(.780, .808, p[:, 2]); al = lambda p: 1. - smooth(-.004, -.018, p[:, 1]) * smooth(.762, .752, p[:, 2])      # beside the ear the hair is clipped to the skin: painted
    dense = lambda p: np.maximum(smooth(hl + .016, hl + .006, p[:, 2] + .30 * np.clip(np.abs(p[:, 0]) - .030, 0, .05)), smooth(.008, .003, np.abs(p[:, 0] - part))) * (p[:, 1] < -.045)
    for i, (m, w, off, lay, sg, mask) in enumerate(((n[0], 1.25, .0016, .58, 5, al), (n[1], 1.0, .0042, .84, 5, al), (n[2], .92, vol, 1.0, 6, lambda p: H(p) + .06), (110, .62, vol * .45, .92, 5, dense), (loose, .55, vol * 1.25, 1.0, 6, lambda p: H(p) * smooth(-.02, -.08, p[:, 1])))):
        g = np.random.default_rng(131 + i + P.c.get('seed', 0)); q, q0 = roots(P, m, 43 + i, mask, dmin=.0046 if i == 3 else None); k = H(q0); L = ln(q0, g) * (1.0 if i < 4 else 1.15); ls = i == 4
        pts, N = grow(P, co, q, q0, L, flow, sg, lift=.04 + lift * k * (.35 if i == 0 else .75 if i in (1, 3) else 1.0) * (1.3 if ls else 1), offs=off * (.35 + .65 * k), grav=.05 + .10 * (1 - k.mean()), mess=mess * (3.0 if ls else .5 + .35 * i), stiff=.55, wave=(0, 0) if i < 2 else (.0011, .07), seed=65 + i); low = smooth(.775, .735, q0[:, 2]) * smooth(-.02, -.05, q0[:, 1]); P.pieces.append(strips(P, pts, N, width * w * (.62 + .46 * k) * (1 - .38 * low), (0, 8), .40, 1, .24, 20 + i, layer=lay, tw=.08)); P.hairs.append(pts)
