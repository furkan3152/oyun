"""Who the people are. Each function returns a Person with everything on."""
import numpy as np, mh, person as ps, forge as fg, garment as gm, skin, props as pr, hair as hr, workwear as ww
from forge import lin, smooth
C = 'sys/clothes/'
nosock = lambda m, p: len(p) != 144
CUT = [.15]      # height that tells tops from trousers in the two-piece patterns (children: lower)
upper = lambda m, p: m[2] > CUT[0]
lower = lambda m, p: m[2] < CUT[0]
def cau(**k): return dict(race=dict(caucasian=1), **k)
DANNY_BODY = cau(gender=1, age=.56, muscle=.57, weight=.50, proportions=.64, height=.549)      # 29, 1.80 m: over .5 the pattern leaves the boy behind
def danny(res=2048, quick=False):
    "a tired, likeable man of twenty-nine who carries things for a living"
    c = dict(lead=True, skin='young_caucasian_male', skin2=('middleage_caucasian_male', .45), tone=(.718, .525, .405), sat=1.0, teeth=(.60, .565, .49), units=dict(smile=SHUT_SMILE), hair=(.255, .175, .118), hair_gloss=.36, lips=(.64, .41, .365), brow='eyebrow012', brow_k=.78, brow_col=(.20, .138, .098), iris=((.15, .14, .10), (.33, .28, .17)), stubble=.85, work=1., beard_col=(.165, .115, .085), blush=.62, shadow=.62, freckles=.10, tired=.5, liner=.22, crease=.0019, oil=1.15, neat=True, hairline=.790, temple=.007, scalp=1.0, moles=[(.046, -.12, .676, .0011), (-.020, -.14, .655, .0008)],
        body=DANNY_BODY,
        face={'eyes/@-eye-scale-incr': .16, 'eyes/@-eye-bag-incr': .40, 'eyes/@-eye-eyefold-down': .22, 'eyes/@-eye-corner2-down': .12, 'eyebrows/eyebrows-trans-up': .10, 'eyebrows/eyebrows-angle-up': .55, 'eyebrows/eyebrows-trans-forward': .08, 'nose/nose-hump-incr': .38, 'nose/nose-point-width-incr': .25, 'nose/nose-volume-incr': .18, 'nose/nose-scale-vert-incr': .12, 'nose/nose-scale-horiz-incr': .12, 'nose/nose-width2-incr': .15, 'mouth/mouth-scale-horiz-incr': .28, 'mouth/mouth-laugh-lines-in': .35, 'mouth/mouth-angles-up': .50, 'head/head-rectangular': .08, 'head/head-oval': .30, 'chin/chin-prominent-incr': .06, 'chin/chin-bones-incr': .02, 'chin/chin-width-incr': .02, 'chin/chin-height-incr': .15, 'cheek/@-cheek-bones-incr': .28, 'cheek/@-cheek-volume-decr': .38, 'ears/@-ear-wing-incr': .34, 'asym/asym-nose-1-l': .22, 'asym/asym-mouth-1-r': .25, 'asym/asym-brown-1-l': .30, 'asym/asym-eye-3-r': .20, 'asym/asym-jaw-1-l': .15, 'neck/neck-scale-horiz-incr': .35, 'neck/neck-scale-depth-incr': .20, 'forehead/forehead-nubian-decr': .10, 'torso/measure-shoulder-dist-incr': .25, 'hands/@-hand-scale-incr': .22, 'hands/@-hand-fingers-diameter-incr': .40},
        sculpt=[((.027, -.150, .7515), (.017, .02, .0065), (0, -1.2, -.4)), ((0, -.074, .596), (.0075, .02, .0105), (0, -5.5, 0)), ((.060, -.072, .655), (.013, .026, .016), (1.0, 0, -.8)), ((.018, -.06, .585), (.010, .03, .03), (1.2, -1.4, 0))],
        lines=[([(.0500, -.127, .7325), (.0555, -.12, .7355), (.0605, -.117, .7395)], .0007, .75), ([(.0508, -.126, .7275), (.0570, -.12, .7272), (.0625, -.116, .7280)], .0007, .85), ([(.0500, -.127, .7225), (.0555, -.12, .7192), (.0600, -.117, .7150)], .0007, .60), ([(.0185, -.146, .7165), (.0290, -.148, .7105), (.0400, -.142, .7125)], .0010, .55), ([(.0, -.155, .7735), (.018, -.153, .7745), (.036, -.145, .7725)], .0010, .32), ([(.004, -.155, .7845), (.018, -.152, .7855), (.030, -.147, .7845)], .0010, .26), ([(.0058, -.158, .7480), (.0064, -.158, .7545), (.0058, -.157, .7610)], .0008, .42), ([(.0165, -.156, .6935), (.0262, -.147, .6820), (.0318, -.140, .6655)], .0013, .55)])
    P = ps.make('Danny', c)
    P.c['cloth_res'] = res; P.c['cull_reach'] = .11; P.c['cull_rings'] = 1; jeans = dict(col=(.20, .255, .335), kind='twill', rough=.88, src=.85, srcsat=.20, fade=.35, hemline=('ankle',), seamcol=(.52, .42, .29), dirt=.25)
    ps.wear(P, C + 'male_casualsuit02', jeans, lower, 2, 1, 1500, rect=(.60, .52, 1, 1), ease=.050, inflate=.005, pins=dict(hem=(1, .05), ankle=(.12, .03)))
    ps.wear(P, C + 'male_casualsuit02', hoodie, upper, 2, 1, 3000, rect=(.60, .22, 1, .52), res=int(.52 * res), ease=.045, inflate=.007, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.55, .05)), post=ps.tidy_cuffs(P, .05, .90)); P.pieces[-1].W = stiff(P, P.pieces[-1].W, .85)
    shoes(P, C + 'shoes06', trainers, (0, .14, .24, .40), pick=nosock, tris=1400)
    ps.wear(P, C + 'male_casualsuit05', canvas, field, 2, 1, 3200, rect=(0, .40, .60, 1), res=int(1.1 * res), ease=.018, inflate=.007, pins=dict(neck=(1, .05), cuff=(.55, .04), hem=(.12, .02)), pre=broad, post=lambda v, g: ww.neat_edges(ps.tidy_cuffs(P, .06, 1.10, .003)(v, g), g), nk=1.1, weights=lambda P, v: stiff(P, pr.cloth_weights(P, v, 8, P.pieces[1:2])))      # moves with the hoodie below, so that never comes through
    ps.repack(P, 1); ps.repack(P, 3, cover=False); P.cuff = ((.48, .22, .60, .28), False); P.atl['_cloth'].append((ww.cuff_sheet(int(.12 * res), int(.06 * res), DUCK, RED), P.cuff[0]))
    top = ww.dress(P, 1, 3, RED, DUCK, CORDUROY, res, dict(band_l=(.24, .13, .52, .158), band_r=(.24, .10, .52, .128), flap_l=(0, .10, .12, .14), flap_r=(.12, .10, .24, .14), collar=(0, 0, .52, .10), hood=(.52, 0, 1, .22), zip=(.481, .161, .519, .219))); under, on = list(P.trees), P.pieces[3:4] + P.pieces[-1:]
    tr = pr.Trim(P, 'cloth', (.48, .28, .60, .40)); pr.backpack(P, tr, col=(.155, .165, .16), rect=(.24, .16, .48, .40), res=int(.24 * res), under=under, on=on, seg=0); pr.headphones(P, tr, out=(.004, -.021, -.012)); H = top['hood']; ww.studs(P, tr, top['band_l']); ww.pull(P, tr, .002, .604); ww.cords(P, tr, [(H[i, 22] + fg.unit(H[i, 22] - H[i, 6]) * .004, H[i, 22] - H[i, 6]) for i in (-6, 5)]); tr.done()
    P.pieces += cuffs(P, P.pieces[3], P.pieces[1], 26); hr.grown(P, n=(312, 392, 165), width=.0154); P.atl['hair'] = hr.texture(P, res // 2); return P
def swatch(p, sel, u, ds, dt, seed=3):
    "a clean rectangle of a garment's own cloth, away from its seams: returns f(across, along) -> uv, in metres, mirrored at its borders"
    T, ti, co = fg.tris(p.f); V, U = p.v[T], p.uv[ti[:, None], co]; e1, e2 = U[:, 1] - U[:, 0], U[:, 2] - U[:, 0]; det = e1[:, 0] * e2[:, 1] - e1[:, 1] * e2[:, 0]; ok = np.abs(det) > 1e-10; g = np.random.default_rng(seed); C = np.nonzero(ok & sel[T].all(1))[0]; best = None
    for k in g.permutation(C)[:160]:
        n = fg.unit(np.cross(V[k, 1] - V[k, 0], V[k, 2] - V[k, 0])); al = fg.unit(u - n * (u @ n)); ac = np.cross(n, al); E = np.stack([V[k, 1] - V[k, 0], V[k, 2] - V[k, 0]]); J = np.linalg.solve(E @ np.stack([ac, al], 1), np.stack([e1[k], e2[k]])); c, c3 = U[k].mean(0), V[k].mean(0)
        X = np.array([[x * ds, y * dt] for x in (-1, -.5, 0, .5, 1) for y in (-1, 0, 1)]); q = c + X @ J; hit = 0
        for a, (x, y) in zip(q, X):
            d = a - U[:, 0]; l1, l2 = (d[:, 0] * e2[:, 1] - d[:, 1] * e2[:, 0]) / np.where(ok, det, 1), (e1[:, 0] * d[:, 1] - e1[:, 1] * d[:, 0]) / np.where(ok, det, 1); m = np.nonzero(ok & (l1 > -.02) & (l2 > -.02) & (l1 + l2 < 1.02))[0]; hit += any(np.linalg.norm(V[z].mean(0) - c3) < .035 + np.hypot(ds, dt) for z in m)
        if best is None or hit > best[0]: best = (hit, c, J)
        if hit == len(X): break
    fold = lambda x, L: np.abs((x + L) % (4 * L) - 2 * L) - L; h, c, J = best; print('  swatch %d of 15' % h); return lambda x, y: c + np.stack([fold(x, ds), fold(y, dt)], -1) @ J
def cuffs(P, coat, hood, seg=30, obj='Body'):
    """both sleeves end in a sewn band: the coat's is wide and stiff, the hoodie's ribbed one sits on the wrist and looks out of it. what the simulation left there is taken away"""
    import mh, export as ex; out = []; keep_c, keep_h = np.ones(len(coat.f), bool), np.ones(len(hood.f), bool); th = np.linspace(0, 2 * np.pi, seg + 1); B = lambda a, n=2: np.stack([np.ones_like(a)] + [g(k * a) for k in range(1, n + 1) for g in (np.cos, np.sin)], -1); arm = hood.W[:, [j for j, n in enumerate(P.nm) if any(b in n for b in ('UpperArm', 'LowerArm', 'Hand'))]].sum(1)
    for s, sg in (('l', 1), ('r', -1)):
        a = mh.joint(P.v, s + '-hand'); u = fg.unit(a - mh.joint(P.v, s + '-elbow')); e1 = fg.unit(np.cross(u, [0, 1., 0])); e2 = np.cross(u, e1)
        def loc(v): q = v - a; t, x, y = q @ u, q @ e1, q @ e2; return t, x, y, (np.sign(v[:, 0]) == sg) & (np.hypot(x, y) < .13) & (t > -.22) & (t < .12)
        def fit(v, lo, hi, sel=None, n=2):
            t, x, y, m = loc(v); m = m & (t > lo) & (t < hi) & (True if sel is None else sel); cx, cy = (x[m].min() + x[m].max()) / 2, (y[m].min() + y[m].max()) / 2; an, rr = np.arctan2(y[m] - cy, x[m] - cx), np.hypot(x[m] - cx, y[m] - cy); return np.array([cx, cy]), B(th, n) @ np.linalg.lstsq(B(an, n), rr, rcond=None)[0], m
        tc_, _, _, mc = loc(coat.v); th_, _, _, mh_ = loc(hood.v); te = np.quantile(tc_[mc], .985); hh = mh_ & (th_ > te - .03); tw = max(np.quantile(th_[hh], .985) if hh.any() else te + .02, te + .014); cut = te - .052; c0, r0, m0 = fit(coat.v, cut - .035, cut, n=5); c1, r1, _ = fit(coat.v, te - .040, te - .004); skin_ = np.arange(len(P.v)) < 13380; r1 = r0 * .5 * (1 + r1.mean() / r0.mean()) if r1.mean() < r0.mean() else r0
        wv = fit(P.v, te - .03, tw + .012, skin_); r1 = np.maximum(r1, wv[1] + .0165); c1 = c1 * .5 + wv[0] * .5; W0 = coat.W[m0].mean(0); W0 /= W0.sum()
        def tube(prof, W, sw, ao):
            v, x = [], np.r_[0, np.cumsum([np.hypot(p1[0] - p0[0], (p1[1] - p0[1]).mean()) for p0, p1 in zip(prof[:-1], prof[1:])])]
            for t, rr, c in prof: v.append(a + t * u + (c[0] + rr * np.cos(th))[:, None] * e1 + (c[1] + rr * np.sin(th))[:, None] * e2)
            v = np.stack(v); n, m = v.shape[:2]; idx = np.arange(n * m).reshape(n, m); f = np.stack([idx[:-1, :-1], idx[:-1, 1:], idx[1:, 1:], idx[1:, :-1]], -1).reshape(-1, 4); rad = np.mean([q[1].mean() for q in prof]); uv = np.stack([sw(th / (2 * np.pi), np.full(m, x[k])) for k in range(n)]).reshape(-1, 2); vv = v.reshape(-1, 3)
            if np.cross(vv[f[0, 1]] - vv[f[0, 0]], vv[f[0, 3]] - vv[f[0, 0]]) @ (vv[f[0, 0]] - (a + prof[0][0] * u)) < 0: f = f[:, ::-1]
            nn = fg.normals(vv, f).reshape(n, m, 3); e = fg.unit(nn[:, 0] + nn[:, -1]); nn[:, 0] = nn[:, -1] = e; return ex.Piece(vv, f, uv[f], nn.reshape(-1, 3), np.repeat(W, m, 0), coat.mat, np.repeat(np.asarray(ao, float), m), None, obj)
        wob = .0011 * np.sin(3 * th + 1 + sg) + .0008 * np.sin(5 * th + 2.1); mix = lambda t: (t - cut) / (te - cut); R = lambda t, o: (t, r0 * (1 - mix(t)) + r1 * mix(t) + o + wob * np.clip(mix(t), 0, 1), c0 * (1 - mix(t)) + c1 * mix(t))
        prof = [R(cut - .017, -.0075), R(cut - .0185, .0034), R(cut - .012, .0042), R(cut - .009, .0030), R(cut + .012, .0044), R(te - .016, .0044), R(te - .0115, .0030), R(te - .008, .0042), R(te - .002, .0040), R(te, .0020), R(te - .001, .0000), R(te - .010, -.0012), R(te - .034, -.0014)]
        far = tc_ < te - .045; out.append(tube(prof, np.repeat(W0[None], len(prof), 0), ww.cuff_uv(*P.cuff, False), [.55, .8, 1, .8, 1, 1, .8, 1, 1, .8, .5, .35, .2]))
        q = lambda t, o: (t, wv[1] + o, wv[0]); prof = [q(te - .026, .0075), q(te - .008, .0082), q((te + tw) / 2, .0088), q(tw - .006, .0080), q(tw - .001, .0062), q(tw, .0044), q(tw - .002, .0028), q(tw - .012, .0016)]; tt = np.array([k[0] for k in prof]); ts, _, _, ms = loc(P.v); ms &= skin_; Ws = np.stack([P.Wb[ms & (np.abs(ts - t) < .014)].mean(0) for t in tt]); Ws /= Ws.sum(1, keepdims=True); Ws = Ws * .5 + W0 * .5
        out.append(tube(prof, Ws, ww.cuff_uv(*P.cuff, True), [.25, .45, .85, 1, 1, .8, .6, .35])); F = lambda f, m: np.where(f >= 0, m[np.maximum(f, 0)], False).any(1); keep_c &= ~F(coat.f, mc & (tc_ > cut))
    sh = arm + hood.W[:, [j for j, n in enumerate(P.nm) if n.endswith('Shoulder')]].sum(1); keep_h = ~np.where(hood.f >= 0, ((arm > .5) | ((sh > .30) & (np.abs(hood.v[:, 0]) > .160)))[np.maximum(hood.f, 0)], True).all(1)      # shoulders under a coat are never seen, they only come through when he shrugs
    for p, k in ((coat, keep_c), (hood, keep_h)): f, ids = fg.compact(p.f[k], p.v)[:2] if k.any() else (p.f[:0], np.arange(0)); p.v, p.n, p.W, p.ao, p.f, p.uv = p.v[ids], p.n[ids], p.W[ids], p.ao[ids], f, p.uv[k]
    return out
def over(P, i, below, gap=.0035, reach=.030, deep=.018, thin=.0015, rounds=3):
    """piece i lies on the pieces below it and never dips into them: a clean edge with a shadow under it instead of a ragged one.
    only the side of the cloth below that looks outwards counts"""
    from mathutils import Vector
    p = P.pieces[i]; V, F, body = [], [], fg.bvh(P.v, P.bt); n0 = 0
    for q in below:
        t = fg.tris(q.f)[0]; c = q.v[t].mean(1); n = fg.unit(np.cross(q.v[t[:, 1]] - q.v[t[:, 0]], q.v[t[:, 2]] - q.v[t[:, 0]])); own = fg.bvh(q.v, t)
        out = np.array([own.ray_cast(Vector(a + b * .0015), Vector(b), .05)[0] is None and body.ray_cast(Vector(a + b * .0015), Vector(b), .08)[0] is None for a, b in zip(c, n)]); V.append(q.v); F.append(t[out] + n0); n0 += len(q.v)
    V, F = np.vstack(V), np.vstack(F); tree = fg.bvh(V, F); E = fg.edges(p.f); E = E[0] if isinstance(E, tuple) else E; E = np.asarray(E)[:, :2]
    for _ in range(rounds):
        D = np.zeros_like(p.v); N = fg.normals(p.v, p.f)
        for k in range(len(p.v)):
            a, n, _i, d = tree.find_nearest(Vector(p.v[k]), reach)
            if a is None: continue
            s = (Vector(p.v[k]) - a).dot(n); g = gap if N[k] @ np.array(n) > 0 else thin
            if -deep < s < g: D[k] = np.array(n) * (g - s)
        m = np.linalg.norm(D, axis=1); a = np.zeros_like(D); c = np.zeros(len(D))
        for u, w in ((E[:, 0], E[:, 1]), (E[:, 1], E[:, 0])): np.add.at(a, u, D[w]); np.add.at(c, u, 1)
        a /= np.maximum(c, 1)[:, None]; p.v = p.v + np.where((m > 1e-5)[:, None], D, a * .6)
    p.n = fg.normals(p.v, p.f)
def shown(P, i, above, reach=.06):
    "faces of piece i that lie under other cloth are thrown away: they would come through when he moves"
    from mathutils import Vector
    p = P.pieces[i]; T = [fg.bvh(q.v, fg.tris(q.f)[0]) for q in above]; ce = np.array([0, .02, 0]); hit = np.zeros(len(p.v), bool); o = fg.unit(p.v * [1, 1, 0] - ce); o[:, 2] = .5; o = fg.unit(o)
    for k in range(len(p.v)): hit[k] = any(t.ray_cast(Vector(p.v[k] + d * .0008), Vector(d), reach)[0] is not None for t in T for d in (p.n[k], o[k]))
    k = ~np.where(p.f >= 0, hit[np.maximum(p.f, 0)], True).all(1); f, ids = fg.compact(p.f[k], p.v)[:2]; p.v, p.n, p.W, p.ao, p.f, p.uv = p.v[ids], p.n[ids], p.W[ids], p.ao[ids], f, p.uv[k]
def stiff(P, W, k=1.):
    "a cuff of heavy cloth stays with the forearm when the hand bends"
    W = W.copy()
    for s in ('Left', 'Right'):
        i = [j for j, n in enumerate(P.nm) if n.startswith(s) and any(b in n for b in ('Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Little'))]; W[:, P.nm.index(s + 'LowerArm')] += W[:, i].sum(1) * k; W[:, i] *= 1 - k
    return W
def field(m, p): return m[2] > .15 and np.ptp(p[:, 0]) > .4      # the coat of the suit, without the shirt front
def lapels(m, p): return m[2] > .15 and np.ptp(p[:, 2]) < .4
def cord(L):
    "corduroy, bald where the neck rubs"
    def ribs(L, c, h): xx = np.mgrid[0:L.res, 0:L.res][1] * L.mpp; t = np.abs(np.sin(xx * np.pi / max(.0032, 4 * L.mpp))); return c * (.62 + .45 * t)[..., None], h + .0008 * t
    return gm.cloth_look(L, (.235, .165, .115), 'none', .93, pattern=ribs, fade=.40, dirt=.2)
def broad(v, g):
    "room for a hoodie underneath: a work coat is cut wide, and longer in the body"
    z = v[:, 2]; k = smooth(.52, .30, z) * (np.abs(v[:, 0]) < .26); w = v.copy(); w[:, 2] -= .035 * k; w[:, 1] -= .012 * smooth(.02, -.06, v[:, 1]) * k; s = smooth(.40, .56, np.abs(v[:, 0])); w[:, 0] -= np.sign(v[:, 0]) * .034 * s; return w
DUCK = (.335, .285, .205)
def canvas(L):
    "brown duck, washed for years: pale at the edges and elbows, dark where the hands go"
    P = L.P; x, y, z = P[..., 0], P[..., 1], P[..., 2]; ax = np.abs(x)
    q = lin(L.src); m = L.T.mask; k = smooth(.55, .30, fg.lum(q) / np.median(fg.lum(q)[m])); from scipy import ndimage; k = ndimage.gaussian_filter(ndimage.maximum_filter(k * m, 5), 2)[..., None]; L.src = fg.srgb(q * (1 - k) + np.median(q[m], 0) * k)      # nothing is painted where a pocket covers the cloth
    def wear_(L, c, h, r):
        e = smooth(.010, 0, L.seam) * .55; n = L.nz(.006, 41, 2); hm = np.maximum.reduce([smooth(.014, 0, L.loop(k)[0]) for k in ('hem', 'cuff', 'neck')]); w = np.clip((np.maximum(e, hm) + .30 * n) * 1.1, 0, 1) * .55; m = fg.lum(c)[..., None]; c = c * (1 + .9 * w)[..., None] + m * .35 * w[..., None]
        el = np.exp(-((ax - .40) / .05) ** 2) * smooth(-.02, .05, y); c = c * (1 + .28 * el * (.8 + .4 * n))[..., None]; g = np.clip(L.nz(.05, 43, 3) - .35, 0, 1) * smooth(.45, .10, z); c = c * (1 - .38 * g[..., None] * np.array([.8, .9, 1.])); d = np.clip(L.nz(.012, 44, 2) - 1.15, 0, 1); c = c * (1 - .5 * np.clip(d, 0, .8))[..., None]; return c, h, r
    return gm.cloth_look(L, DUCK, 'twill', .90, src=1.0, srcsat=0, fade=.42, dirt=.26, hemline=('cuff', 'hem'), hem_w=.020, wk=1.5, extra=wear_)
def chesty(P, v): return pr.one(P, 'UpperChest', len(v)) * .8 + pr.one(P, 'Neck', len(v)) * .2
def hood_fit(v, g): c = v.mean(0); q = (v - c) * [.92, .72, .80] + c; return q + [0, -.018, -.035]
def trainers(L): return gm.cloth_look(L, (.50, .49, .47), 'none', .62, src=1.0, srcsat=.10, seams=False, fade=.10, dirt=.35)
RED = (.492, .250, .196)      # washed out, but it has to stay red in the blue light of a screen, which has little red to give
CORDUROY = (.300, .205, .140)
SHUT_SMILE = [('U:mouth-corner-puller', .95), ('U:mouth-upward-retraction', .14), ('L:eye-@-slit', .16), ('L:eyebrows-@-up', .22)]      # he smiles with his lips together
def hoodie(L):
    P = L.P; x, y, z = P[..., 0], P[..., 1], P[..., 2]; front = (y < .02)
    def pocket(L, c, h, r):
        # kangaroo pocket: a second layer of cloth stitched on the belly
        zz = z - .10; e = np.minimum.reduce([.135 - np.abs(x) - .30 * np.clip(zz - .07, 0, 1), zz - .008, .175 - zz]); e = np.where(front, e, -1); open_ = np.where(front, np.abs((.135 - np.abs(x)) - .30 * np.clip(zz - .07, 0, 1)), 1); k = smooth(0, .003, e); h = h + .0016 * k; st = gm.stitch(e, z + x, .006, L.mpp) + gm.stitch(e, z + x, .011, L.mpp); h = h - .0005 * np.clip(st, 0, 1); dk = np.exp(-(e / .002) ** 2); c = c * (1 - .30 * dk - .14 * np.clip(st, 0, 1))[..., None]; n = L.nz(.007, 61, 2); c = c * (1 + .05 * np.clip(n, -1, 1.5))[..., None]; return ww.zip_line(L, c, h + .00022 * n, r)
    return gm.cloth_look(L, RED, 'fleece', .95, rib=('cuff', 'hem', 'neck'), fade=.34, dirt=.24, wk=1.6, extra=pocket)

# ---------------------------------------------------------------- looks
def zip_front(L, c, h, r, z0, z1, x0=0., w=.0045, col=(.48, .47, .44)):
    "a zip down the front, a placket either side of it"
    x, y, z = L.P[..., 0] - x0, L.P[..., 1], L.P[..., 2]; f = (y < -.02) & (z > z0) & (z < z1); d = np.abs(x); k = smooth(w + .001, w - .001, d) * f; per = max(.0036, 4 * L.mpp); t = .5 + .5 * np.sin(z * 2 * np.pi / per + np.pi * (x > 0)); c = c * (1 - k)[..., None] + lin(np.array(col)) * (.35 + .65 * t)[..., None] * k[..., None]; h = h + k * (.0006 + .0006 * t); r = r * (1 - k) + .40 * k; e = np.exp(-((d - .0125) / .0016) ** 2) * f; h = h - .0008 * e; c = c * (1 - .30 * e)[..., None]; return c, h, r
def bomber(L):
    z = L.P[..., 2]; ax = np.abs(L.P[..., 0])
    def ex_(L, c, h, r):
        c, h, r = zip_front(L, c, h, r, -9, .62); y = L.P[..., 1]; o = lambda e: np.exp(-(e / .0018) ** 2); pk = o((z - .20) - .9 * (ax - .115)) * (np.abs(ax - .115) < .045) * (y < -.02); h = h - .0011 * pk; c = c * (1 - .4 * pk)[..., None]; q = L.nz(.05, 31, 2); h = h + .0009 * q * smooth(.0, .03, L.loop('hem')[0] - .05); return c, h, r
    k = gm.cloth_look(L, (.30, .315, .255), 'nylon', .62, rib=('cuff', 'hem', 'neck'), fade=.30, dirt=.14, extra=ex_, rib_w=.052); c, h, s, m = k; rb = np.zeros_like(z)
    for n, w in (('cuff', .052), ('hem', .060), ('neck', .0286)): rb = np.maximum(rb, smooth(w + .001, w - .002, L.loop(n)[0]))
    y = fg.lum(c)[..., None]; c = c * (1 - rb[..., None]) + (y / .085) * lin(np.array((.115, .115, .12))) * rb[..., None]; return c, h, s * (1 - rb) + .10 * rb, m
def daisies(L):
    "pale yellow cotton with a tiny printed flower, and a worn-in softness"
    def pat(L, c, h):
        g = np.random.default_rng(5); yy, xx = np.mgrid[0:L.res, 0:L.res] * L.mpp; s = .024; W = L.res * L.mpp; n = int(W / s) + 1; w, d2 = np.zeros((L.res, L.res)), np.zeros((L.res, L.res))
        for i in range(n):
            for j in range(n):
                cx, cy = (i + .5 * (j % 2) + g.uniform(-.18, .18)) * s, (j + g.uniform(-.18, .18)) * s * .9; r = int(.0052 / L.mpp) + 2; a, b = int(cx / L.mpp), int(cy / L.mpp); y0, y1, x0, x1 = max(b - r, 0), min(b + r, L.res), max(a - r, 0), min(a + r, L.res)
                if y1 <= y0 or x1 <= x0: continue
                X, Y = xx[y0:y1, x0:x1] - cx, yy[y0:y1, x0:x1] - cy; q = np.hypot(X, Y); an = np.arctan2(Y, X) + g.uniform(0, 6); w[y0:y1, x0:x1] = np.maximum(w[y0:y1, x0:x1], smooth(.0044, .0036, q / (.68 + .32 * np.abs(np.cos(an * 2.5))))); d2[y0:y1, x0:x1] = np.maximum(d2[y0:y1, x0:x1], smooth(.0015, .0010, q))
        c = c * (1 - .85 * w)[..., None] + lin(np.array((.93, .91, .86))) * .85 * w[..., None]; c = c * (1 - .8 * d2)[..., None] + lin(np.array((.66, .50, .25))) * .8 * d2[..., None]; return c, h
    return gm.cloth_look(L, (.90, .825, .555), 'plain', .86, fade=.16, dirt=.10, hemline=('hem',), hem_w=.018, pattern=pat)
def suit(L, col, shirt=(.90, .89, .86), tie=((.42, .12, .15), (.80, .66, .36)), kind='plain', rough=.74, stripe=0., buttons=(.10, .08, .07)):
    "tailoring: the pattern's own painted lapels, pockets and buttons, with new cloth, shirt and tie"
    s = L.src; y = fg.lum(s); sat = (s.max(-1) - s.min(-1)) / np.maximum(s.max(-1), .05); x, py, z = L.P[..., 0], L.P[..., 1], L.P[..., 2]
    sh = smooth(.42, .58, y); core = np.clip(1.25 - np.abs(x) / np.interp(z, [.24, .30, .44, .52], [.012, .036, .030, .022]), 0, 1); from scipy import ndimage; t = (np.abs(x) < np.interp(z, [.20, .26, .44, .50, .56], [.004, .036, .026, .022, .016])) & (py < -.05) & (z > .20) & (ndimage.maximum_filter((sat > .14) & (y > .18), 7)); t = ndimage.binary_closing(t, iterations=4) * 1.; t = ndimage.gaussian_filter(t, 1.) * (z < .535); sh = np.clip(ndimage.maximum_filter(sh, 3) - t, 0, 1)
    c, h, sm_, m = gm.cloth_look(L, col, kind, rough, src=.55, srcsat=0, fade=.16, dirt=.10, seams=True, wk=.8); xx = np.mgrid[0:L.res, 0:L.res][1] * L.mpp
    if stripe: c = c * (1 + stripe * smooth(.8, 1, np.cos(xx * 2 * np.pi / .012)))[..., None]
    ao = (.55 + .45 * L.AO)[..., None]; c = c * (1 - sh[..., None]) + lin(np.array(shirt)) * ao * np.clip(y / .85, .6, 1.05)[..., None] * sh[..., None]; ph = np.sin((x * .8 + z) * 2 * np.pi / .017); tc = np.where((ph > .82)[..., None], lin(np.array(tie[1])), lin(np.array(tie[0]))) * ao; c = c * (1 - t[..., None]) + tc * t[..., None]; h = h * (1 - .7 * np.maximum(sh, t)) + t * .0006 * np.sin((x + z) * 2200) * .2; return c, h, sm_ * (1 - t) + .46 * t + .06 * sh, m
def leather(L, col=(.16, .11, .085), rough=.48): return gm.cloth_look(L, col, 'leather', rough, src=.6, srcsat=.15, seams=False, fade=.30, dirt=.18)
def plain_shoe(col, rough=.6, src=.8, sat=.15): return lambda L: gm.cloth_look(L, col, 'none', rough, src=src, srcsat=sat, seams=False, fade=.12, dirt=.3)
def tee(col, **k): return dict(dict(col=col, kind='plain', rough=.88, fade=.2, hemline=('cuff', 'hem'), hem_w=.014, rib=('neck',), rib_w=.036), **k)
def jean(col, **k): return dict(dict(col=col, kind='twill', rough=.86, src=.85, srcsat=.25, fade=.35, hemline=('ankle',), seamcol=(.62, .50, .34)), **k)
def shoes(P, src, look, rect, mat='cloth', tris=1900, pick=None, bare=False, **k):
    "footwear; whatever the trouser leg covers is cut away or tucked inside it"
    legs = [(v, t) for v, t in P.cols if v[:, 2].min() < P.v[mh.group('body')][:, 2].min() + .16]; g = ps.wear(P, src, look, pick, 1, 0, tris, rect=rect, ease=None, inflate=0, hems=False, mat=mat, **k)
    if bare or g is None: return g
    q = P.pieces[-1]; z0 = q.v[:, 2].min(); fz = q.v[np.maximum(q.f, 0)][..., 2].min(1); keep = fz < z0 + .105
    if not keep.all(): f, ids = fg.compact(q.f[keep], q.v)[:2]; q.v, q.n, q.W, q.ao, q.f, q.uv = q.v[ids], q.n[ids], q.W[ids], q.ao[ids], f, q.uv[keep]
    from mathutils import Vector
    for hv, ht in legs:
        t = fg.bvh(hv, ht)
        for _ in range(2):
            for i in range(len(q.v)):
                c, n, fi, r = t.find_nearest(Vector(q.v[i]), .05)
                if c is None or q.v[i, 2] < c.z - .002: continue
                s_ = (Vector(q.v[i]) - c).dot(n)
                if s_ > -.005: q.v[i] -= np.array(n) * [1, 1, .3] * (s_ + .005)
    return g
# ---------------------------------------------------------------- the other leads
def zoe(res=2048):
    c = dict(lead=True, cloth_res=res, skin='young_caucasian_female', tone=(.815, .645, .55), hair=(.105, .082, .075), hair_tip=((.13, .42, .44), .70), lips=(.62, .36, .34), brow='eyebrow001', brow_col=(.13, .10, .09), brow_k=1.0, iris=((.20, .25, .24), (.36, .42, .34)), blush=.42, shadow=.34, liner=.95, freckles=0, tired=.2, moles=[(.0225, -.15, .6815, .0011)], lash=1.12, scalp=1.0, partline=.020, hair_gloss=.56,
        body=cau(gender=.03, age=.535, muscle=.50, weight=.40, proportions=.75, height=.59, cup=.42, firm=.6), face={'eyes/@-eye-scale-incr': .22, 'eyes/@-eye-corner2-up': .28, 'eyes/@-eye-eyefold-down': .2, 'nose/nose-hump-incr': .16, 'nose/nose-scale-horiz-decr': .25, 'nose/nose-point-up': .15, 'cheek/@-cheek-bones-incr': .40, 'cheek/@-cheek-volume-decr': .25, 'chin/chin-triangle': .30, 'chin/chin-width-decr': .12, 'mouth/mouth-scale-horiz-incr': .10, 'mouth/mouth-lowerlip-volume-incr': .20, 'eyebrows/eyebrows-angle-up': .05, 'head/head-oval': .2, 'mouth/mouth-angles-down': .08})
    P = ps.make('Zoe', c)
    ps.wear(P, C + 'male_casualsuit02', jean((.105, .11, .125), seamcol=(.20, .19, .18), srcsat=.1, src=.6), lower, 2, 1, 2500, rect=(.52, .48, 1, .96), ease=.03, inflate=.0015, pins=dict(hem=(1, .05), ankle=(.4, .04)))
    ps.wear(P, 'shirts01/clothes/toigo_basic_tucked_t-shirt', tee((.70, .69, .66)), None, 1, 0, 900, rect=(.26, .22, .50, .46), ease=None, inflate=.0015); sleeveless(P)
    ps.wear(P, C + 'male_casualsuit02', bomber, upper, 2, 1, 3700, rect=(0, .48, .52, 1), ease=.075, inflate=.014, pins=dict(neck=(1, .035), cuff=(.95, .055), hem=(.75, .06)), pre=lambda v, g: v + np.where((v[:, 2] > .505)[:, None] & (v[:, 1] < -.02)[:, None], 0, 0))
    shoes(P, 'shoes01/clothes/toigo_ankle_boots_male', lambda L: leather(L, (.13, .12, .12)), (0, .22, .24, .46))
    tr = pr.Trim(P, 'cloth', (.76, .36, .88, .48)); collar(P, tr, (.115, .115, .12)); tr.done(); hr.long(P, length=.215, part=.020, wave=(.0012, .09), n=(150, 240, 170), width=.014, lift=.20, vol=.009, taper=.05, flip=-.008, mess=.04, seg=7, grav=.75); P.atl['hair'] = hr.texture(P, res // 2); return P
def sleeveless(P, x=.165):
    "the shirt under a jacket needs no sleeves: they would only print through"
    q = P.pieces[-1]; k = np.abs(q.v[np.maximum(q.f, 0)][..., 0]).max(1) < x; f, ids = fg.compact(q.f[k], q.v)[:2]; q.v, q.n, q.W, q.ao, q.f, q.uv = q.v[ids], q.n[ids], q.W[ids], q.ao[ids], f, q.uv[k]; P.cols.pop(); P.trees.pop()      # the jacket falls on the body, not on the cut edge of the shirt
def collar(P, tr, col, h=.030, back=.004):
    "a soft ribbed stand-up collar round the neck opening of the last garment"
    a = tr.patch(col, .10, 0, 'web', wear=.25); g = [p for p in P.pieces if hasattr(p, 'g')][-2 if P.pieces[-1].g.loops.get('ankle') or not P.pieces[-1].g.loops.get('neck') else -1].g; L = g.loops['neck'][0]; p = g.hi[L]; n = len(p); q = np.stack([np.interp(np.linspace(0, n, 49), np.arange(n + 1), np.r_[p[:, i], p[:1, i]]) for i in range(3)], 1)[:-1]; ce = q.mean(0); r = fg.unit((q - ce) * [1, 1, 0]); fr = smooth(-.055, -.085, q[:, 1]); lay = []
    for t, o in ((0, .0015), (.5, .0035), (1, .001), (1, -.003), (.4, -.003), (-.15, -.003)): lay.append(q + r * o - r * (.010 * max(t, 0))[..., None] if False else q + r * o - r * .012 * max(t, 0) + np.array([0, 0, 1]) * (h * t * (1 - .35 * fr))[:, None])
    v = np.stack(lay, 1); f, uv = pr.grid(48, 6, True); v = v.reshape(-1, 3); fn = np.cross(v[f[0, 1]] - v[f[0, 0]], v[f[0, 2]] - v[f[0, 0]])
    if fn @ r[0] < 0: f, uv = f[:, ::-1], uv[:, ::-1]
    pr.add(P, v, f, uv * [8, 1] % 1.0001, a, pr.cloth_weights(P, v))
def nell(res=2048):
    c = dict(lead=True, sole=.010, cloth_res=res, skin='young_caucasian_female', tone=(.835, .655, .55), hair=(.36, .235, .14), lips=(.74, .42, .41), brow='eyebrow001', brow_col=(.30, .20, .13), brow_k=.9, iris=((.14, .22, .25), (.32, .40, .38)), blush=.85, shadow=.16, liner=.55, freckles=.5, lash=1.1, hair_gloss=.55, teeth=(.84, .80, .73),
        body=cau(gender=.0, age=.43, muscle=.42, weight=.44, proportions=.68, height=.565, cup=.42, firm=.6), face={'eyes/@-eye-scale-incr': .32, 'eyes/@-eye-height2-incr': .25, 'nose/nose-point-up': .25, 'nose/nose-scale-vert-decr': .2, 'nose/nose-curve-concave': .2, 'cheek/@-cheek-volume-incr': .35, 'head/head-oval': .3, 'chin/chin-width-decr': .15, 'mouth/mouth-angles-up': .35, 'mouth/mouth-cupidsbow-incr': .2, 'mouth/mouth-upperlip-volume-incr': .1})
    P = ps.make('Nell', c)
    ps.wear(P, 'shirts01/clothes/toigo_basic_tucked_t-shirt', tee((.90, .885, .85), rib_w=.030), None, 2, 1, 1900, rect=(.52, .60, .90, .98), ease=.02, inflate=.0025, pins=dict(neck=(1, .06), cuff=(.5, .03), hem=(1, .08)), hems=False)
    ps.wear(P, 'dress01/clothes/toigo_camisole_dress_with_full_skirt', daisies, None, 1, 0, 5000, rect=(0, .48, .52, 1), ease=.02, inflate=.0035, pins=dict(neck=(1, .10), cuff=(1, .05), hem=(0, .01)), frames=30)
    shoes(P, 'shoes01/clothes/toigo_mj_cloth_shoes', lambda L: leather(L, (.33, .20, .13), .5), (0, .26, .20, .46), bare=True); socks(P)
    tr = pr.Trim(P, 'cloth', (.76, .36, .88, .48)); sash(P, res); g = P.trees[1]; from mathutils import Vector; hit, n, _, _ = g.ray_cast(Vector((.072, -.4, .405)), Vector((0, 1, 0)), .6); hit = hit or P.trees[0].ray_cast(Vector((.072, -.4, .405)), Vector((0, 1, 0)), .6)[0]; pr.daffodil(P, tr, np.array(hit), np.array([.28, -1, .22])); tr.done()
    hr.long(P, length=.30, part=-.022, wave=(.0045, .085), n=(122, 200, 146), width=.0172, lift=.26, vol=.011, taper=.20, mess=.06, seg=8, grav=.62); P.atl['hair'] = hr.texture(P, res // 2); return P
def socks(P): P.c['socks'] = (.90, .89, .86)
def sash(P, res, text='7'):
    "satin contest sash from the right shoulder to the left hip, with the number seven"
    o = np.array([0, -.012, .27]); n = fg.unit(np.array([.62, .05, .60])); G, D = pr.ring(P, o, n, (0, -1, 0), 0, 360, 57, .088, 5, .0070, relax=14, sink=0.); G = G[:-1]; D = D[:-1]; i = np.arange(56); V = np.concatenate([G + D * .0011, (G - D * .0008)[:, ::-1]], 1); v = V.transpose(1, 0, 2).reshape(-1, 3); r = 10; f, uv = [], []
    for a in range(r):
        b = (a + 1) % r
        for j in range(56): k = (j + 1) % 56; f.append([a * 56 + j, b * 56 + j, b * 56 + k, a * 56 + k]); w = (a / 4 if a < 4 else .02, b / 4 if b < 5 and a < 4 else .05); uv.append([[j / 56, w[0]], [j / 56, w[1]], [(j + 1) / 56, w[1]], [(j + 1) / 56, w[0]]])
    f, uv = np.array(f), np.array(uv); fn = np.cross(v[f[56, 1]] - v[f[56, 0]], v[f[56, 2]] - v[f[56, 0]]); fl = fn @ D[0, 0] < 0
    if fl: f, uv = f[:, ::-1], uv[:, ::-1]
    from PIL import Image, ImageDraw, ImageFont; w, h = int(.76 * res), int(.075 * res); im = Image.new('L', (w * 2, h * 2), 0); dr = ImageDraw.Draw(im); fnt = '/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf'; import glob; fnt = fnt if __import__('os').path.exists(fnt) else (glob.glob('/usr/share/fonts/**/*erif*old*.ttf', recursive=True) + glob.glob('/usr/share/fonts/**/*.ttf', recursive=True))[0]; F1 = ImageFont.truetype(fnt, int(h * 1.35)); F2 = ImageFont.truetype(fnt, int(h * .52)); dr.text((0, 0), '', font=F1)
    L_ = np.linalg.norm(np.diff(np.vstack([G[:, 2], G[:1, 2]]), axis=0), axis=1).sum(); asp = L_ / .088; sx = (w * 2) / (h * 2) / asp; t = Image.new('L', (int(h * 2 * 6), h * 2), 0); d2 = ImageDraw.Draw(t); d2.text((h * .2, h * 1.0), 'CONTESTANT', font=F2, fill=255, anchor='lm'); wd = d2.textlength('CONTESTANT', font=F2); d2.text((h * .5 + wd, h * .98), text, font=F1, fill=255, anchor='lm'); tw = int(h * .5 + wd + d2.textlength(text, font=F1) + h * .2); t = t.crop((0, 0, tw, h * 2)); t = t.resize((int(tw * sx), h * 2), Image.LANCZOS); t = t.transpose(Image.FLIP_LEFT_RIGHT) if P.c.get('sash_flip') else t; pos = P.c.get('sash_at', .0); x0 = int((pos % 1) * w * 2) - t.size[0] // 2
    for q in (-w * 2, 0, w * 2): im.paste(t, (x0 + q, 0))
    m = np.asarray(im.resize((w, h), Image.LANCZOS), 'f')[::-1] / 255; vv = (np.arange(h) + .5)[:, None] / h; e = np.exp(-(np.minimum(vv, 1 - vv) - .07) ** 2 / .018 ** 2) * np.ones((h, w)); nz = fg.noise(h, w, 60, 3); base = lin(np.array((.90, .88, .83))) * (1 + .04 * nz)[..., None]; gold = lin(np.array((.70, .55, .27))); c = base * (1 - e[..., None]) + gold * e[..., None]; c = c * (1 - m[..., None]) + lin(np.array((.20, .17, .26))) * m[..., None]; x = np.arange(w)[None] * np.ones((h, 1)); rect = (.0, .10, .76, .175); img = dict(BC=fg.srgb(c), N=fg.height_normal(1.2 * fg.noise(h, w, 26, 8) + m * .8 + e, 1., .12), MOS=np.stack([c[..., 0] * 0, c[..., 0] * 0 + 1, c[..., 0] * 0, .52 + .1 * nz], -1)); P.atl.setdefault('_cloth', []).append((img, rect)); pr.add(P, v, f, uv, rect, pr.cloth_weights(P, v)); P.trees.append(fg.bvh(v, fg.tris(f)[0]))
def ricky(res=2048):
    c = dict(lead=True, trim=True, sole=.018, cloth_res=res, skin='middleage_caucasian_male', tone=(.80, .565, .415), hair=(.135, .085, .06), lips=(.66, .40, .35), brow='eyebrow008', brow_col=(.12, .08, .06), brow_k=1.1, iris=((.15, .23, .31), (.33, .45, .53)), beard=.16, blush=.42, shadow=.34, liner=.35, grey=.10, tan=(.631, (1.03, .97, .92)), teeth=(.93, .92, .89), hair_gloss=.66, hairline=.790, temple=.010, crease=.0022, oil=1.7, shape_k=1.0, moles=[],
        body=cau(gender=1, age=.70, muscle=.52, weight=.58, proportions=.66, height=.585), face={'head/head-rectangular': .30, 'chin/chin-prominent-incr': .35, 'chin/chin-cleft-incr': .35, 'chin/chin-width-incr': .15, 'nose/nose-scale-vert-incr': .15, 'nose/nose-hump-incr': .2, 'mouth/mouth-scale-horiz-incr': .45, 'mouth/mouth-angles-up': .30, 'mouth/mouth-laugh-lines-in': .4, 'cheek/@-cheek-bones-incr': .3, 'eyes/@-eye-bag-incr': .25, 'eyes/@-eye-scale-incr': .10, 'forehead/forehead-scale-vert-incr': .15})
    P = ps.make('Ricky', c); lk = lambda L: suit(L, (.24, .10, .135), shirt=(.90, .88, .83), tie=((.16, .24, .30), (.78, .64, .34)), stripe=.10, rough=.70)
    ps.wear(P, C + 'male_elegantsuit01', lk, lower, 1, 0, None, rect=(.52, .48, 1, .96), ease=.02, inflate=.002, pins=dict(hem=(1, .06), ankle=(.3, .03)))
    ps.wear(P, C + 'male_elegantsuit01', lk, upper, 1, 0, 8200, rect=(0, .48, .52, 1), ease=.006, inflate=.0015, hold=.35, pins=dict(neck=(1, .08), cuff=(1, .06), hem=(.35, .02)), frames=18, hems=False, body_col=True)
    shoes(P, 'shoes01/clothes/toigo_ankle_boots_male', lambda L: leather(L, (.10, .065, .055), .30), (.26, .22, .50, .46)); tr = pr.Trim(P, 'cloth', (.76, .36, .88, .48)); square(P, tr); tr.done()
    hr.back_(P, n=(190, 330), width=.0135, vol=.009, mess=.03, pull=.0, rise=1.3, lift=.20, seg=7); P.atl['hair'] = hr.texture(P, res // 2); return P
def square(P, tr):
    "folded silk in the breast pocket"
    a = tr.patch((.78, .64, .34), .45); from mathutils import Vector; zc = P.B['UpperChest'][1][2] - P.up[2] + .012
    for i, (dx, h, t) in enumerate(((-.010, .020, -.25), (.004, .026, .05), (.017, .018, .35))): q = [np.array([.088 + dx + x * np.cos(t) - z * np.sin(t), -.4, zc + x * np.sin(t) + z * np.cos(t)]) for x, z in ((-.012, -.012), (.012, -.012), (.002, h), (-.004, h * .6))]; p = [P.trees[1].ray_cast(Vector(x), Vector((0, 1, 0)), .8)[0] for x in q]; p = np.array([np.array(b) if b is not None else x * [1, 0, 1] + [0, -.13, 0] for x, b in zip(q, p)]) + [0, -.003 - .0012 * i, 0]; v = np.vstack([p, p + [0, .002, 0]]); f = np.array([[0, 1, 2, 3], [7, 6, 5, 4], [0, 4, 5, 1], [1, 5, 6, 2], [2, 6, 7, 3], [3, 7, 4, 0]]); uv = np.tile(np.array([[0, 0], [1, 0], [1, 1], [0, 1.]]), (6, 1, 1)); pr.add(P, v, f, uv, a, pr.cloth_weights(P, v))

# ---------------------------------------------------------------- the two adults who come later, and the crowd (12k triangles, 1k maps)
def low_c(**k): return dict(dict(cloth_res=1024, head_tris=2700, hand_tris=700, moles=[]), **k)
def trousers(P, look, n=1050, **k): ps.wear(P, C + 'male_casualsuit02', look, lower, 2, 0, n, rect=(0, .30, .70, 1), mat='cloth_b', **dict(dict(ease=.045, inflate=.004, pins=dict(hem=(1, .05), ankle=(.12, .03))), **k))
def wool(P, look, n=1150, **k): ps.wear(P, 'pants01/clothes/toigo_wool_pants', look, None, 1, 0, n, rect=(0, .30, .70, 1), mat='cloth_b', **dict(dict(ease=.03, inflate=.002, pins=dict(hem=(1, .05), ankle=(.15, .03))), **k))
def crowd_shoes(P, src, look, n=700): shoes(P, src, look, (.70, .30, 1, .60), 'cloth_b', n, nosock if 'sys/' in src else None)
FULL = (0, 0, 1, 1)
def slacks(col, **k): return dict(dict(col=col, kind='plain', rough=.80, src=.4, srcsat=0, fade=.14, dirt=.12, hemline=('ankle',), hem_w=.03), **k)
def glasses(P, col=(.10, .085, .08)):
    g = ps.wear(P, 'glasses01/clothes/spamrakuen_tbm_glasses_frames_01', dict(col=col, kind='none', rough=.35, seams=False, fade=0, dirt=0), None, 0, 0, None, rect=(.88, .88, 1, 1) if P.c.get('lead') is None else (.90, .36, .98, .44), ease=None, inflate=0, hems=False, hide=False, mat='cloth_a', weights=lambda P, v: pr.one(P, 'Head', len(v)), obj='Head'); return g
def detective(res=2048):
    c = dict(cloth_res=res, res=2048, hand_tris=2000, trim=True, talks=True, skin='middleage_caucasian_female', tone=(.80, .625, .52), hair=(.24, .185, .15), grey=.38, lips=(.62, .40, .36), brow='eyebrow001', brow_col=(.20, .15, .12), iris=((.22, .21, .17), (.42, .38, .28)), blush=.35, shadow=.50, liner=.35, tired=.5, crease=.0026, lash=.9, hair_gloss=.42, moles=[(-.047, -.12, .70, .0014)],
        body=cau(gender=.02, age=.62, muscle=.50, weight=.52, proportions=.60, height=.595, cup=.5, firm=.4), face={'eyes/@-eye-bag-incr': .4, 'nose/nose-hump-incr': .3, 'nose/nose-scale-vert-incr': .15, 'mouth/mouth-angles-down': .25, 'mouth/mouth-laugh-lines-in': .3, 'cheek/@-cheek-bones-incr': .2, 'eyebrows/eyebrows-angle-up': .20})
    P = ps.make('Detective', c); lk = lambda col, sh: (lambda L: fsuit(L, col, sh))
    F = 'suits01/clothes/toigo_female_suit_2'; ps.wear(P, F, slacks((.20, .20, .215), src=0), lambda m, p: m[2] < -.2, 1, 0, 3000, rect=(0, .30, .70, 1), mat='cloth_b', ease=.03, inflate=.004, hold=.25, pins=dict(hem=(1, .10), ankle=(.4, .06)), hems=False)
    ps.wear(P, F, dict(col=(.70, .73, .76), kind='plain', rough=.82, src=.8, srcsat=0, fade=.05), lambda m, p: m[2] > .3 and abs(m[0]) < .02 and np.ptp(p[:, 0]) < .3, 1, 0, 1500, rect=(.70, .55, 1, .85), mat='cloth_a', ease=None, inflate=0, hems=False)
    ps.wear(P, F, dict(col=(.70, .73, .76), kind='plain', rough=.82, src=.8, srcsat=0, fade=.05), lambda m, p: abs(m[0]) > .3 and len(p) > 60, 1, 0, 300, rect=(.70, .85, .85, 1), mat='cloth_a', ease=None, inflate=0, hems=False)
    ps.wear(P, F, dict(col=(.355, .315, .27), kind='plain', rough=.84, src=.9, srcsat=0, fade=.25, dirt=.2, wk=1.4), lambda m, p: abs(m[0]) < .02 and m[2] > 0 and np.ptp(p[:, 0]) > .6, 1, 0, 6500, rect=(0, .30, .70, 1), mat='cloth_a', ease=.02, inflate=.004, hold=.12, pins=dict(neck=(1, .08), cuff=(.8, .05), hem=(.25, .02)), hems=False)
    shoes(P, 'shoes01/clothes/toigo_ankle_boots_female', lambda L: leather(L, (.12, .10, .09), .42), (.70, .30, 1, .60), 'cloth_b', 1600)
    tr = pr.Trim(P, 'cloth_a', (.86, .86, .985, .985)); badge(P, tr); tr.done(); hr.back_(P, bun=.030, n=(120, 230), mess=.06, vol=.008); P.atl['hair'] = hr.texture(P, 1024); return P
def fsuit(L, col, sh): return gm.cloth_look(L, col, 'plain', .82, src=.9, srcsat=0)
def badge(P, tr, at=(.030, .22), cord=(.10, .13, .20)):
    "a badge on a neck cord"
    a, b, w = tr.patch(cord, .25, 0, 'web'), tr.patch((.78, .64, .33), .66, .85), tr.patch((.10, .085, .075), .5); co = pr.P_coll(P); nk = np.array(P.B['Neck'][1]) - P.up; x0, z0 = at; L = np.linspace(0, 1, 16)[:, None]; end = np.array([x0, -.24, z0])
    for s in (1, -1): p = np.array([s * .062, .0, nk[2] + .008]) * (1 - L) ** 2 + 2 * L * (1 - L) * np.array([s * .070, -.20, nk[2] - .05]) + end * L ** 2; p, n, _, h = co.push(p, np.full(16, .003)); k = h > .012; p[k] -= n[k] * (h[k] - .008)[:, None] * .7; p, n, _, _ = co.push(p, np.full(16, .003)); v, f, u = pr.tube(p, .0042, 6, flat=.3, up=(0, -1, .01)); pr.add(P, v, f, u, a, pr.cloth_weights(P, v)); end = p[-1] if s > 0 else end
    c = end + [0, 0, -.030]; c = co.push(c[None], np.array([.006]))[0][0]; v, f, u = pr.rbox((.056, .007, .074), 1, .5); pr.add(P, v + c, f, u, w, pr.cloth_weights(P, v + c)); v, f, u = pr.lathe([(0, .0052), (.013, .0050), (.019, .0040), (.0205, .002), (.019, 0)], c, (0, -1, 0), 12); pr.add(P, v, f, u, b, pr.cloth_weights(P, v))
def doctor(res=2048):
    c = dict(cloth_res=res, res=2048, hand_tris=2000, trim=True, talks=True, skin='young_asian_female', tone=(.80, .625, .50), hair=(.085, .07, .065), lips=(.64, .40, .37), brow='eyebrow001', brow_col=(.10, .085, .08), iris=((.10, .07, .05), (.26, .17, .11)), blush=.35, shadow=.40, liner=.5, tired=.3, crease=.0016, hair_gloss=.55,
        body=dict(race=dict(asian=1), gender=.03, age=.56, muscle=.46, weight=.44, proportions=.62, height=.55, cup=.45, firm=.5), face={'eyes/@-eye-scale-incr': .12, 'cheek/@-cheek-bones-incr': .15, 'head/head-oval': .25, 'mouth/mouth-angles-up': .05})
    P = ps.make('Doctor', c); F = 'suits01/clothes/toigo_female_suit_2'; ps.wear(P, F, slacks((.235, .25, .275), src=0), lambda m, p: m[2] < -.2, 1, 0, 2600, rect=(0, .30, .70, 1), mat='cloth_b', ease=.03, inflate=.004, hold=.25, pins=dict(hem=(1, .10), ankle=(.4, .06)), hems=False)
    ps.wear(P, F, dict(col=(.42, .56, .62), kind='plain', rough=.82, src=.8, srcsat=0, fade=.05), lambda m, p: m[2] > .3 and abs(m[0]) < .02 and np.ptp(p[:, 0]) < .3, 1, 0, 1500, rect=(.70, .55, 1, .85), mat='cloth_a', ease=None, inflate=0, hems=False)
    ps.wear(P, F, dict(col=(.86, .865, .855), kind='plain', rough=.84, src=.75, srcsat=0, fade=.05, dirt=.12), lambda m, p: abs(m[0]) < .02 and m[2] > 0 and np.ptp(p[:, 0]) > .6, 1, 0, 6500, rect=(0, .30, .70, 1), mat='cloth_a', ease=.02, inflate=.010, hold=.06, pins=dict(neck=(1, .10), cuff=(.8, .05), hem=(0, .02)), hems=False, pre=coat)
    shoes(P, 'shoes01/clothes/toigo_flats', lambda L: leather(L, (.14, .12, .115), .42), (.70, .30, 1, .60), 'cloth_b', 1300)
    tr = pr.Trim(P, 'cloth_a', (.86, .86, .985, .985)); steth(P, tr); tr.done(); hr.back_(P, tail=.17, n=(120, 230), mess=.05, vol=.007); P.atl['hair'] = hr.texture(P, 1024); return P
def coat(v, g):
    "suit jacket pattern -> knee length white coat"
    z0 = .10; k = np.clip(z0 - v[:, 2], 0, None); q = v.copy(); q[:, 2] = np.where(v[:, 2] < z0, z0 - k * 2.35, v[:, 2]); s = smooth(0, .45, z0 - q[:, 2]); arm = np.abs(v[:, 0]) > .26; q[:, 0] = np.where(arm, v[:, 0], q[:, 0] * (1 + .10 * s)); q[:, 1] = np.where(arm, v[:, 1], (q[:, 1] + .01) * (1 + .16 * s) - .01); q[arm] = v[arm]; return q
def steth(P, tr):
    a, m = tr.patch((.10, .12, .15), .55), tr.patch((.72, .73, .75), .75, .95); co = pr.P_coll(P); nk = np.array(P.B['Neck'][1]) - P.up; an = np.radians(np.linspace(-150, -30, 0)); p = np.array([[.045, -.17, .28], [.060, -.16, .36], [.072, -.12, .44], [.070, -.05, nk[2] + .005], [.045, .030, nk[2] + .018], [0, .050, nk[2] + .022], [-.045, .030, nk[2] + .018], [-.070, -.05, nk[2] + .005], [-.072, -.12, .44], [-.062, -.16, .36], [-.050, -.17, .30], [-.046, -.175, .25]]); t = np.linspace(0, 11, 40); q = np.stack([np.interp(t, np.arange(12), p[:, i]) for i in range(3)], 1)
    for _ in range(4): q[1:-1] = (q[:-2] + q[2:] + 2 * q[1:-1]) / 4
    for _ in range(3): q, n, _, h = co.push(q, np.full(40, .0055)); q = q - n * np.clip(h - .009, 0, .03)[:, None] * .8
    v, f, u = pr.tube(q, .0042, 7, up=(0, -1, .01)); pr.add(P, v, f, u, a, pr.cloth_weights(P, v)); e = q[-1]; v, f, u = pr.lathe([(0, .008), (.010, .0075), (.019, .005), (.021, .002), (.020, -.001), (.008, -.004)], e + [0, -.004, -.014], (0, -1, .1), 16); pr.add(P, v, f, u, m, pr.cloth_weights(P, v)); v, f, u = pr.tube(np.stack([q[0], q[0] + [.004, -.004, -.035], q[0] + [.014, -.006, -.075]]), .0026, 6, up=(0, -1, .01)); pr.add(P, v, f, u, m, pr.cloth_weights(P, v)); v, f, u = pr.tube(np.stack([q[0], q[0] + [-.004, -.004, -.035], q[0] + [-.012, -.006, -.072]]), .0026, 6, up=(0, -1, .01)); pr.add(P, v, f, u, m, pr.cloth_weights(P, v))
def crowd_a(res=1024):
    P = ps.make('Crowd_A', low_c(trim=True, skin='young_caucasian_male', tone=(.80, .61, .50), hair=(.17, .12, .085), lips=(.66, .43, .38), brow='eyebrow009', iris=((.20, .22, .20), (.40, .40, .32)), beard=.75, blush=.4, shadow=.4, seed=3, body=cau(gender=1, age=.56, muscle=.52, weight=.58, proportions=.5, height=.60), face={'head/head-square': .3, 'nose/nose-scale-horiz-incr': .3, 'chin/chin-width-incr': .2}))
    trousers(P, jean((.27, .33, .42), hemline=())); J = C + 'male_casualsuit05'; ps.wear(P, J, dict(col=(.62, .58, .52), kind='plain', rough=.86, src=.35, srcsat=0, fade=.1, hemline=()), lambda m, p: m[2] > .15 and np.ptp(p[:, 0]) < .4, 1, 0, 700, rect=(.70, .55, 1, .85), mat='cloth_a', ease=None, inflate=0, hems=False)
    ps.wear(P, J, dict(col=(.42, .42, .34), kind='twill', rough=.88, src=.9, srcsat=0, fade=.35, dirt=.2), lambda m, p: m[2] > .15 and np.ptp(p[:, 0]) > .4, 1, 0, 2300, rect=(0, .30, .70, 1), mat='cloth_a', ease=.03, inflate=.006, pins=dict(neck=(1, .08), cuff=(.7, .04), hem=(.2, .02))); crowd_shoes(P, C + 'shoes01', lambda L: leather(L, (.36, .24, .16), .55)); hr.short(P, top=.045, side=.016, n=(95, 115, 95), sweep=-.4, mess=.10, width=.018); P.atl['hair'] = hr.texture(P, 512); return P
def crowd_b(res=1024):
    P = ps.make('Crowd_B', low_c(trim=True, skin='young_african_female', tone=(.50, .335, .245), hair=(.055, .043, .038), lips=(.46, .26, .24), brow='eyebrow001', brow_col=(.05, .04, .035), iris=((.07, .045, .03), (.20, .12, .07)), blush=.25, shadow=.25, liner=.6, seed=5, lip_t=(.02, .12), body=dict(race=dict(african=1), gender=.0, age=.53, muscle=.48, weight=.54, proportions=.55, height=.56, cup=.5, firm=.5)))
    trousers(P, jean((.17, .19, .24), srcsat=.1, hemline=())); ps.wear(P, 'shirts01/clothes/toigo_fisherman_sweater', dict(col=(.60, .53, .40), kind='knit', rough=.94, src=.55, srcsat=0, fade=.16, rib=('cuff', 'hem', 'neck'), wk=1.4), None, 2, 1, 2050, rect=(0, .30, .70, 1), mat='cloth_a', ease=.05, inflate=.006, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.5, .04)))
    shoes(P, 'shoes01/clothes/toigo_ankle_boots_female', lambda L: leather(L, (.22, .15, .11), .5), (.70, .30, 1, .60), 'cloth_b', 700); hr.back_(P, bun=.040, n=(75, 125), width=.022, vol=.006, seg=5); P.atl['hair'] = hr.texture(P, 512); return P
def crowd_c(res=1024):
    P = ps.make('Crowd_C', low_c(trim=True, skin='young_caucasian_male', tone=(.80, .63, .495), hair=(.075, .062, .058), lips=(.68, .46, .41), brow='eyebrow012', brow_col=(.09, .075, .07), iris=((.08, .055, .04), (.22, .14, .09)), beard=.12, blush=.35, shadow=.35, seed=7, body=dict(race=dict(asian=1), gender=1, age=.455, muscle=.45, weight=.42, proportions=.6, height=.54)))
    wool(P, slacks((.25, .24, .235))); ps.wear(P, 'shirts01/clothes/namuhekam_male_polo_shirt', dict(col=(.62, .36, .30), kind='knit', rough=.88, src=0, fade=.15, hemline=('cuff', 'hem'), hem_w=.018, wk=.5), None, 1, 0, 2200, rect=(0, .30, .70, 1), mat='cloth_a', ease=.045, inflate=.005, pins=dict(neck=(1, .09), cuff=(.3, .03), hem=(.2, .02)), hems=False)
    crowd_shoes(P, C + 'shoes02', plain_shoe((.22, .21, .20), .55)); hr.short(P, top=.055, side=.022, n=(95, 115, 95), sweep=.2, fwd=1.2, mess=.08, width=.018); P.atl['hair'] = hr.texture(P, 512); return P
def crowd_d(res=1024):
    P = ps.make('Crowd_D', low_c(skin='young_caucasian_female', tone=(.82, .645, .54), hair=(.36, .22, .13), lips=(.70, .42, .40), brow='eyebrow001', brow_col=(.26, .17, .11), iris=((.17, .24, .20), (.40, .46, .32)), blush=.55, shadow=.25, liner=.6, freckles=.3, seed=9, body=cau(gender=.02, age=.47, muscle=.45, weight=.47, proportions=.6, height=.58, cup=.45, firm=.6)))
    trousers(P, jean((.34, .41, .50), hemline=())); ps.wear(P, C + 'male_casualsuit02', dict(col=(.50, .56, .58), kind='fleece', rough=.92, fade=.3, rib=('cuff', 'hem', 'neck')), upper, 2, 1, 2050, rect=(0, .30, .70, 1), mat='cloth_a', ease=.06, inflate=.009, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.55, .05))); crowd_shoes(P, C + 'shoes05', plain_shoe((.74, .73, .70), .5)); hr.long(P, length=.27, part=.015, n=(80, 100, 75), width=.024, wave=(.003, .1), seg=6); P.atl['hair'] = hr.texture(P, 512); return P
def crowd_e(res=1024):
    P = ps.make('Crowd_E', low_c(trim=True, skin='old_caucasian_male', tone=(.80, .615, .52), hair=(.60, .58, .55), lips=(.62, .42, .38), brow='eyebrow011', brow_col=(.50, .47, .44), iris=((.20, .24, .27), (.44, .50, .52)), beard=.35, blush=.7, shadow=.5, crease=.003, hairline=.808, temple=.02, scalp=.45, seed=11, body=cau(gender=1, age=.88, muscle=.42, weight=.56, proportions=.45, height=.52)))
    wool(P, slacks((.40, .36, .30))); ps.wear(P, C + 'male_casualsuit03', dict(col=(.56, .60, .62), kind='plain', rough=.85, src=.10, srcsat=0, fade=.12, hemline=('cuff', 'hem'), pattern=check), upper, 1, 0, 2200, rect=(0, .30, .70, 1), mat='cloth_a', ease=.05, inflate=.006, pins=dict(neck=(1, .06), cuff=(.8, .04), hem=(.2, .02))); crowd_shoes(P, C + 'shoes01', lambda L: leather(L, (.27, .19, .14), .5)); glasses(P); hr.short(P, top=.030, side=.018, n=(95, 115, 70), sweep=.2, mess=.08, width=.018, lift=.12, vol=.006); P.atl['hair'] = hr.texture(P, 512); return P
def check(L, c, h):
    yy, xx = np.mgrid[0:L.res, 0:L.res] * L.mpp; a = (np.sin(xx * 2 * np.pi / .034) > .5) * 1. + (np.sin(yy * 2 * np.pi / .034) > .5) * 1.; return c * (1 - .16 * a)[..., None], h
def crowd_f(res=1024):
    P = ps.make('Crowd_F', low_c(skin='old_caucasian_female', tone=(.83, .66, .57), hair=(.66, .64, .61), lips=(.66, .42, .40), brow='eyebrow002', brow_col=(.52, .46, .41), brow_k=.8, iris=((.21, .25, .27), (.45, .50, .52)), blush=.7, shadow=.35, crease=.003, seed=13, scalp=.5, body=cau(gender=.02, age=.86, muscle=.40, weight=.58, proportions=.45, height=.53, cup=.5, firm=.3)))
    ps.wear(P, 'shirts01/clothes/toigo_fisherman_sweater', dict(col=(.52, .42, .50), kind='knit', rough=.94, src=.4, srcsat=0, fade=.14, rib=('cuff', 'hem', 'neck')), None, 1, 0, 2200, rect=(0, .30, .70, 1), mat='cloth_a', ease=.05, inflate=.008, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.5, .04))) if False else None
    wool(P, slacks((.33, .33, .37))); ps.wear(P, 'shirts01/clothes/toigo_fisherman_sweater', dict(col=(.55, .45, .53), kind='knit', rough=.94, src=.35, srcsat=0, fade=.14, rib=('cuff', 'hem', 'neck')), None, 2, 1, 2050, rect=(0, .30, .70, 1), mat='cloth_a', ease=.05, inflate=.008, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.45, .04))); crowd_shoes(P, C + 'shoes02', plain_shoe((.20, .16, .15), .5)); hr.long(P, length=.165, part=.02, n=(80, 100, 75), width=.024, wave=(.006, .06), seg=6, lift=.45, vol=.020); P.atl['hair'] = hr.texture(P, 512); return P
def kid_a(res=1024):
    CUT[0] = -.12
    P = ps.make('Kid_a', low_c(skin='young_caucasian_female', tone=(.85, .68, .58), hair=(.30, .19, .12), lips=(.74, .45, .43), brow='eyebrow001', brow_col=(.24, .16, .11), brow_k=.7, iris=((.17, .22, .22), (.38, .44, .40)), blush=.8, shadow=.12, liner=.25, freckles=.4, seed=15, hand_tris=700, body=cau(gender=.10, age=.185, muscle=.45, weight=.45, proportions=.5, height=.50, cup=.0, firm=.5)))
    trousers(P, jean((.30, .37, .47), hemline=()), 1050); ps.wear(P, C + 'male_casualsuit02', dict(col=(.68, .56, .34), kind='fleece', rough=.92, fade=.25, rib=('cuff', 'hem', 'neck'), rib_w=.032), upper, 2, 1, 2050, rect=(0, .30, .70, 1), mat='cloth_a', ease=.06, inflate=.007, pins=dict(neck=(1, .03), cuff=(.9, .04), hem=(.55, .04))); crowd_shoes(P, C + 'shoes05', plain_shoe((.70, .66, .64), .5)); hr.long(P, length=.24, part=.012, n=(80, 105, 75), width=.022, wave=(.002, .09), seg=6, face=.056, grav=.70, stiff=.40); P.atl['hair'] = hr.texture(P, 512); return P
def kid_b(res=1024):
    CUT[0] = -.12
    P = ps.make('Kid_b', low_c(trim=True, skin='young_african_male', tone=(.585, .41, .30), hair=(.07, .052, .045), lips=(.52, .31, .28), brow='eyebrow009', brow_col=(.07, .055, .05), brow_k=.8, iris=((.08, .05, .035), (.22, .13, .08)), blush=.3, shadow=.12, seed=17, lip_t=(.02, .12), hand_tris=700, body=dict(race=dict(african=.7, caucasian=.3), gender=.9, age=.18, muscle=.45, weight=.46, proportions=.5, height=.50)))
    trousers(P, jean((.36, .34, .30), srcsat=0, hemline=()), 1050); ps.wear(P, C + 'male_casualsuit02', dict(col=(.33, .46, .50), kind='fleece', rough=.92, fade=.25, rib=('cuff', 'hem', 'neck'), rib_w=.032, pattern=bands), upper, 2, 1, 2050, rect=(0, .30, .70, 1), mat='cloth_a', ease=.06, inflate=.007, pins=dict(neck=(1, .03), cuff=(.9, .04), hem=(.55, .04))); crowd_shoes(P, C + 'shoes06', plain_shoe((.62, .60, .57), .5)); hr.short(P, top=.022, side=.012, n=(105, 145, 95), sweep=.1, mess=.25, width=.015, lift=.3, vol=.008); P.atl['hair'] = hr.texture(P, 512); return P
def bands(L, c, h): z = L.P[..., 2]; m = (smooth(-.001, .001, z + .005) * smooth(.046, .044, z) * (np.abs(L.P[..., 0]) < .28))[..., None]; return c * (1 - m) + lin(np.array((.80, .77, .70))) * m, h
ALL = dict(danny='Danny', zoe='Zoe', nell='Nell', ricky='Ricky', detective='Detective', doctor='Doctor', crowd_a='Crowd_A', crowd_b='Crowd_B', crowd_c='Crowd_C', crowd_d='Crowd_D', crowd_e='Crowd_E', crowd_f='Crowd_F', kid_a='Kid_a', kid_b='Kid_b')
if __name__ == '__main__':
    import sys, view, mh, os
    view.reset(); n = sys.argv[1]; res = int(sys.argv[2]) if len(sys.argv) > 2 else 2048; P = globals()[n](res); ps.skin_pieces(P, P.c.get('res', res)); ps.export(P, mh.OUT + '/' + P.name if len(sys.argv) < 4 else sys.argv[3] + '/' + P.name)
