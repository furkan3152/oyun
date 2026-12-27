"""The people who come at the end of the night: his mother, the guard, the two officers. Same base, rig, shapes and slots as the leads in cast.py.
python p2_people.py mom|guard|officer|officer_b [atlas size] [folder]"""
import numpy as np, mh, person as ps, forge as fg, garment as gm, skin, props as pr, hair as hr, cast as ca
from forge import lin, smooth, unit
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
import p2_uniform as un
from p2_uniform import like
C = 'sys/clothes/'; QUICK = bool(__import__('os').environ.get('QUICK'))      # QUICK=1: only the head, to judge a face
# ---------------------------------------------------------------- his mother
CAMEL, NIGHT = (.604, .482, .341), (.735, .765, .800)      # the coat is the one that lies round his shoulders later
WRINKLES = [([(.0500, -.127, .7325), (.0560, -.12, .7362), (.0625, -.115, .7415)], .0008, .95), ([(.0508, -.126, .7275), (.0575, -.12, .7272), (.0640, -.115, .7285)], .0008, 1.0), ([(.0500, -.127, .7225), (.0560, -.12, .7188), (.0615, -.116, .7135)], .0008, .8),
    ([(.0185, -.146, .7165), (.0290, -.148, .7100), (.0405, -.142, .7125)], .0011, .75), ([(.0, -.155, .7735), (.018, -.153, .7748), (.036, -.145, .7722)], .0011, .34), ([(.0, -.155, .7845), (.018, -.152, .7858), (.032, -.147, .7842)], .0011, .28), ([(.0060, -.158, .7480), (.0066, -.158, .7545), (.0060, -.157, .7610)], .0009, .10),
    ([(.0165, -.156, .6945), (.0268, -.147, .6825), (.0330, -.140, .6655)], .0014, .62), ([(.0300, -.142, .6620), (.0315, -.138, .6540), (.0305, -.135, .6450)], .0010, .28), ([(.007, -.158, .6795), (.0068, -.158, .6765)], .0006, .5), ([(.013, -.157, .6785), (.0135, -.157, .6755)], .0006, .45)]
def mom(res=2048):
    "fifty-two, tired and warm, somebody who got out of bed and into the car: his eyes and his nose in a softer face"
    c = dict(lead=True, cloth_res=res, sole=.013, skin='middleage_caucasian_female', skin2=('old_caucasian_female', .30), tone=(.825, .635, .535), hair=(.375, .262, .182), grey=.34, lips=(.735, .300, .305), brow='eyebrow001', brow_col=(.235, .175, .135), brow_k=.66, iris=((.15, .14, .10), (.33, .28, .17)), blush=.80, shadow=.46, liner=.48, tired=.62, crease=.0026, freckles=.12, lash=.92, hair_gloss=.50, hairline=.785, oil=1.1, lines=WRINKLES, moles=[(.046, -.12, .676, .0010)], teeth=(.80, .75, .66),
        body=ca.cau(gender=.0, age=.76, muscle=.42, weight=.565, proportions=.52, height=.515, cup=.55, firm=.25), face={'eyes/@-eye-scale-incr': .36, 'eyes/@-eye-height2-incr': .16, 'eyes/@-eye-bag-incr': .52, 'eyes/@-eye-eyefold-down': .24, 'eyes/@-eye-corner2-down': .22, 'eyebrows/eyebrows-angle-up': .80, 'eyebrows/eyebrows-trans-up': .55, 'eyebrows/eyebrows-trans-backward': .20, 'nose/nose-hump-incr': .16, 'nose/nose-volume-decr': .12, 'nose/nose-point-up': .12, 'mouth/mouth-scale-horiz-incr': .16, 'mouth/mouth-laugh-lines-in': .30, 'mouth/mouth-angles-up': .54, 'mouth/mouth-lowerlip-volume-incr': .42, 'mouth/mouth-upperlip-volume-incr': .40, 'mouth/mouth-cupidsbow-incr': .20, 'head/head-oval': .55, 'cheek/@-cheek-volume-incr': .34, 'cheek/@-cheek-bones-incr': .28, 'chin/chin-width-decr': .42, 'chin/chin-triangle': .18, 'chin/chin-height-decr': .12, 'ears/@-ear-wing-incr': .15, 'asym/asym-nose-1-l': .12, 'asym/asym-mouth-1-r': .16, 'asym/asym-brown-1-l': .22, 'asym/asym-eye-3-r': .12})
    P = ps.make('Mom', c); P.c['cull_reach'] = .0
    if QUICK: return finish_mom(P, res)
    with mended(edge_cut): ps.wear(P, 'dress01/clothes/toigo_shift_dress', gown, None, 1, 0, 4200, rect=(.60, .30, 1, 1), ease=.03, inflate=.004, pins=dict(neck=(1, .04), cuff=(1, .04), hem=(0, .01)), pre=longer(P), frames=34)
    night = P.pieces[-1]
    trees = list(P.trees)      # the slippers come last: the coat has to feel the gown, and only the last two layers push
    with mended(sewn): ps.wear(P, 'suits01/clothes/toigo_female_suit_2', wool, lambda m, p: abs(m[0]) < .02 and m[2] > 0 and np.ptp(p[:, 0]) > .6, 1, 0, 6800, rect=(0, .34, .60, 1), ease=.02, inflate=.013, hold=.07, pins=dict(neck=(1, .10), cuff=(.8, .05), hem=(0, .02)), hems=True, pre=over_gown(P, night), relax=2, post=taut(P), hide=False, obj='Coat')
    P.coat_at = len(P.pieces) - 1; tr = pr.Trim(P, 'cloth', (.36, .22, .48, .34)); buttons(P, tr); tr.done(); m = (smooth(.39, .45, night.v[:, 2]) * smooth(.060, .035, cKDTree(P.pieces[P.coat_at].v).query(night.v)[0]))[:, None]; night.W = night.W * (1 - m) + like(night.v, P.pieces[P.coat_at]) * m; tuck(P, night, P.pieces[P.coat_at]); k = len(P.trees); slippers(P, res); P.skin_trees = trees + P.trees[k:]; return finish_mom(P, res)
def finish_mom(P, res):
    hr.long(P, length=.225, part=-.030, wave=(.0125, .100), n=(160, 270, 200), width=.0132, lift=.42, vol=.015, taper=.45, mess=.095, seg=10, grav=.60, stiff=.50, face=.058); temples(P); P.atl['hair'] = hr.texture(P, res // 2); return P
def temples(P):
    "damp locks that stick to the temples: she drove with the window down, or she cried"
    g = np.random.default_rng(5); co = hr.Coll(P, False); n = 16; s = np.where(np.arange(n) % 2, 1., -1.); q0 = np.stack([s * g.uniform(.050, .066, n), g.uniform(-.112, -.086, n), g.uniform(.752, .776, n)], 1); nz = skin.neutral(); i = np.array([np.argmin(np.linalg.norm(nz[:13380] - q, axis=1)) for q in q0]); q, q0 = P.v[i], nz[i]
    pts, N = hr.grow(P, co, q, q0, g.uniform(.035, .070, n), lambda p, nn: hr.tang(np.stack([np.sign(p[:, 0]) * .10, .28 + 0 * p[:, 0], -np.ones(len(p))], 1), nn), 7, lift=.0, offs=.0012, grav=.05, mess=.10, stiff=.62, wave=(.0022, .035), seed=8); P.pieces.append(hr.strips(P, pts, N, .0050, (0, 8), .3, 1, .10, 31, layer=.9))
def gown(L):
    "cotton washed a hundred times: small faded sprigs, a yoke with four buttons, a narrow edge at neck, sleeves and hem"
    def sprigs(L, c, h):
        g = np.random.default_rng(8); yy, xx = np.mgrid[0:L.res, 0:L.res] * L.mpp; s = .030; n = int(L.res * L.mpp / s) + 1; w, d = np.zeros((L.res, L.res)), np.zeros((L.res, L.res))
        for i in range(n):
            for j in range(n):
                cx, cy = (i + .5 * (j % 2) + g.uniform(-.2, .2)) * s, (j + g.uniform(-.2, .2)) * s * .85; r = int(.0075 / L.mpp) + 2; a, b = int(cx / L.mpp), int(cy / L.mpp); y0, y1, x0, x1 = max(b - r, 0), min(b + r, L.res), max(a - r, 0), min(a + r, L.res)
                if y1 <= y0 or x1 <= x0: continue
                X, Y = xx[y0:y1, x0:x1] - cx, yy[y0:y1, x0:x1] - cy; t = g.uniform(0, 6.28); u, v = X * np.cos(t) + Y * np.sin(t), -X * np.sin(t) + Y * np.cos(t); stem = smooth(.0009, .0004, np.abs(v - 12 * u ** 2)) * (np.abs(u) < .0055); f = np.maximum(smooth(.0022, .0015, np.hypot(u - .0045, v - .0004)), smooth(.0017, .0011, np.hypot(u + .001, v - .0022))); w[y0:y1, x0:x1] = np.maximum(w[y0:y1, x0:x1], f); d[y0:y1, x0:x1] = np.maximum(d[y0:y1, x0:x1], stem)
        c = c * (1 - .55 * w)[..., None] + lin(np.array((.70, .47, .50))) * .55 * w[..., None]; c = c * (1 - .45 * d)[..., None] + lin(np.array((.43, .52, .47))) * .45 * d[..., None]; return c, h
    def yoke(L, c, h, r):
        x, y, z = L.P[..., 0], L.P[..., 1], L.P[..., 2]; f = y < -.01; zt = L.neck; e = np.abs(np.abs(x) - .016); pl = smooth(.0165, .0150, np.abs(x)) * f * (z > zt - .185); h = h + .0010 * pl; s = np.exp(-((e - .002) / .0008) ** 2) * f * (z > zt - .185); h = h - .0004 * s; c = c * (1 - .16 * s)[..., None]
        for k in range(4): q = np.hypot(x, z - (zt - .030 - .040 * k)); b = smooth(.0058, .0050, q) * f; hole = smooth(.0010, .0006, np.minimum(np.abs(q - .0016), 9)); h = h + .0016 * b * (1 - .4 * hole); c = c * (1 - b)[..., None] + lin(np.array((.88, .86, .80))) * (1 - .5 * hole * b)[..., None] * b[..., None]; r = r * (1 - b) + .40 * b
        t = np.abs(z - (zt - .118)); st = np.exp(-(t / .0010) ** 2) * (np.abs(x) < .19); h = h - .0006 * st; c = c * (1 - .14 * st)[..., None]; g_ = smooth(zt - .118, zt - .124, z) * smooth(zt - .25, zt - .13, z) * (np.abs(x) < .17); pk = np.sin(x * 2 * np.pi / .0135 + 1.2 * np.sin(z * 24)); h = h + .0010 * g_ * pk; c = c * (1 + .05 * g_ * pk)[..., None]; return c, h, r
    L.neck = float(max(L.g.hi[l][:, 2].min() for l in L.g.loops.get('neck', [np.arange(1)]))); return gm.cloth_look(L, NIGHT, 'plain', .90, src=0, fade=.16, dirt=.10, hemline=('hem', 'cuff', 'neck'), hem_w=.014, pattern=sprigs, extra=yoke, seams=False)
def longer(P):
    def pre(v, g): q = longer_(v, P); g.W = hang(P, q, g.W); return q
    return pre
def hang(P, q, W):
    "one field for everything that hangs below the hips: gown and coat follow the legs as one, so the lower one never comes through"
    I = P.nm.index; x, z = q[:, 0], q[:, 2]; F = np.zeros_like(W); s = .90 * smooth(.13, -.16, z); l = smooth(-.13, .13, x); low = .94 * smooth(-.24, -.54, z); F[:, I('Hips')] = 1 - s
    for n, a in (('Left', l), ('Right', 1 - l)): F[:, I(n + 'UpperLeg')] = s * a * (1 - low); F[:, I(n + 'LowerLeg')] = s * a * low
    arm = W[:, [i for i, n in enumerate(P.nm) if any(k in n for k in ('Arm', 'Hand', 'Shoulder', 'Thumb', 'Index', 'Middle', 'Ring', 'Little'))]].sum(1); m = (smooth(.20, .09, z) * smooth(.30, .10, arm))[:, None]; return W * (1 - m) + F * m
def over_gown(P, gown_):
    def pre(v, g):
        "the coat moves with what is under it, only its sleeves are its own"
        q = coat(v, g); t = like(q, gown_); m = (smooth(.070, .030, cKDTree(gown_.v).query(q)[0]) * smooth(.46, .40, q[:, 2]))[:, None]; g.W = hang(P, q, g.W * (1 - m) + t * m); return q
    return pre
PITS = [((.180, -.085, 1.262), .034, .0095), ((.265, -.022, 1.250), .036, .0075), ((.130, -.010, 1.342), .026, .0110)]      # where (m, on the floor), how wide, how deep
def tuck(P, gown_, coat_, gap=.013, reach=.024):
    "where the coat lies close, skin and gown sink a few millimetres together: no elbow and no strap comes through when she bends"
    from mathutils import Vector
    T = fg.bvh(coat_.v, fg.tris(coat_.f)[0]); bt = np.asarray(P.bt)[:, :3]; b = np.unique(bt.ravel()); b = b[b < 13380]; b = b[P.v[b][:, 2] < .545]; nb = fg.normals(P.v, np.c_[bt, np.full(len(bt), -1)])[b]; ng = fg.normals(gown_.v, gown_.f); a = np.concatenate([P.v[b], gown_.v]); n = np.concatenate([nb, ng]); need = np.zeros(len(a))
    for i in range(len(a)):
        h = T.ray_cast(Vector(a[i]), Vector(n[i]), reach)
        if h[0] is not None: need[i] = max(0, gap - h[3])
    t = cKDTree(a); d, j = t.query(a, 24, distance_upper_bound=.030); w = np.where(np.isfinite(d), np.exp(-(np.minimum(d, 1) / .013) ** 2), 0); nx = np.append(need, 0)[np.minimum(j, len(a))]; e = np.maximum(need, (w * nx).sum(1) / w.sum(1) * 1.25); e[:len(b)] = np.maximum(e[:len(b)], np.where(cKDTree(gown_.v).query(P.v[b])[0] < .02, e[len(b):][cKDTree(gown_.v).query(P.v[b])[1]], 0)); e = np.minimum(e, gap); c = a + P.up      # armpit and strap: there the coat hangs wide at rest and comes close when she lifts her arms
    for q, r, k in PITS: e = np.maximum(e, k * np.exp(-(np.linalg.norm(c - np.array(q), axis=1) / r) ** 2)); e = np.maximum(e, k * np.exp(-(np.linalg.norm(c - np.array(q) * [-1, 1, 1], axis=1) / r) ** 2))
    P.v[b] -= nb * e[:len(b), None]; gown_.v = gown_.v - ng * e[len(b):, None]; print('  tuck: skin %d gown %d points, most %.1f mm' % ((e[:len(b)] > .0005).sum(), (e[len(b):] > .0005).sum(), e.max() * 1000), flush=True)
def longer_(v, P):
    "short close dress without sleeves -> a wide cotton nightgown that ends on the calf"
    w = v.copy(); z = v[:, 2]; z0 = .20; lo = z.min(); k = np.clip((z0 - z) / (z0 - lo), 0, 1); w[:, 2] = np.where(z < z0, z0 - k * (z0 + .585), z); a = 1 + .05 * smooth(.42, .30, z) + .10 * smooth(.30, .12, z) + .16 * smooth(.0, .5, k) + .22 * smooth(.35, 1, k); w[:, 0] = v[:, 0] * a; w[:, 1] = (v[:, 1] - .02) * (1 + (a - 1) * 1.15) + .02 + .022 * smooth(.25, .9, k) * smooth(-.02, .05, v[:, 1]); return w      # room for the calves behind
def coat(v, g):
    "jacket pattern -> her old winter coat: to the knee, straight, wide enough for a nightgown"
    z0 = .14; k = np.clip(z0 - v[:, 2], 0, None); q = v.copy(); arm = np.abs(v[:, 0]) > .26; q[:, 2] = np.where(v[:, 2] < z0, z0 - k * 2.02, v[:, 2]); s = smooth(.30, -.45, q[:, 2]); q[:, 0] *= 1 + .16 * s; q[:, 1] = (q[:, 1] + .01) * (1 + .22 * s) - .01; q[arm] = v[arm]; e = np.exp(-((np.abs(q[:, 0]) - .325) / .075) ** 4) * (np.abs(q[:, 0]) > .22); q = q + (fg.lap(q, g.f, 14, .5) - q) * e[:, None]; n = fg.lap(fg.normals(q, g.f), g.f, 6, .5); n = unit(n); fat = smooth(.20, .30, np.abs(v[:, 0])) * smooth(.485, .455, np.abs(v[:, 0])); q = q + n * (.011 * fat + .007 * e)[:, None]
    return q
def edge_cut(g, n=4):
    "takes the rolled edge off neck and armholes: the hem is folded anew after the drape, one layer cannot ruffle"
    e = fg.edges(g.f)[0]; A = sparse.coo_matrix((np.ones(len(e) * 2), (np.r_[e[:, 0], e[:, 1]], np.r_[e[:, 1], e[:, 0]])), (len(g.v),) * 2).tocsr(); d = np.zeros(len(g.v))
    for l in fg.boundary(g.f):
        if g.v[l][:, 2].mean() > 0: d[l] = 1
    for _ in range(n - 1): d = np.maximum(d, A @ d > 0)
    k = ~np.where(g.f >= 0, d[np.maximum(g.f, 0)] > 0, False).any(1); renew(g, g.f[k], g.uv[k])
def renew(g, f, uv): g.f, u, g.v = fg.compact(f, g.v); g.W, g.uv = g.W[u], uv
def sewn(g):
    "short slits along the front of the pattern are sewn shut"
    m = np.arange(len(g.v))
    for l in fg.boundary(g.f):
        p = g.v[l]
        if not 2 < len(l) < 9 or np.abs(p[:, 0]).max() > .04: continue
        l = np.roll(l, -int(p[:, 2].argmax()))
        for k in range(1, (len(l) + 1) // 2): a, b = l[k], l[len(l) - k]; g.v[a] = (g.v[a] + g.v[b]) / 2; m[b] = a
    f = np.where(g.f >= 0, m[np.maximum(g.f, 0)], -1); s_ = np.sort(f, 1); ok = ~((s_[:, 1:] == s_[:, :-1]) & (s_[:, 1:] >= 0)).any(1); renew(g, f[ok], g.uv[ok]); pocket_off(g)
def pocket_off(g):
    "cuts the suit's breast pocket and its handkerchief out of the pattern and lets a plain piece of the same cloth in"
    v, x, z = g.v, g.v[:, 0], g.v[:, 2]; m = (x > .033) & (x < .128) & (z > .372 - .17 * (x - .035) - .006) & (z < .4035) & (v[:, 1] < -.02); hit = np.where(g.f >= 0, m[np.maximum(g.f, 0)], False).any(1)
    if not hit.any(): return
    F, U, old = g.f[~hit], g.uv[~hit], np.unique(g.f[hit][g.f[hit] >= 0]); L = [l for l in fg.boundary(F) if len(l) > 8 and np.isin(l, old).all()]
    assert len(L) == 1, 'pocket'
    l = np.array(L[0]); n = len(l); at = {int(a): b for a, b in zip(F[F >= 0], U[F >= 0])}; u0 = np.array([at[int(i)] for i in l]); area = lambda q: abs(np.cross(np.append(q[2] - q[0], 0), np.append(q[3] - q[1], 0))[2]); m0 = len(v)
    a, o = max(((a, o) for a in range(3, n // 2 - 2) for o in range(n)), key=lambda c: area(u0[[c[1], (c[1] + c[0]) % n, (c[1] + n // 2) % n, (c[1] + n // 2 + c[0]) % n]])); b = n // 2 - a; r = np.roll(np.arange(n), -o); e0, e1, e2, e3 = r[:a + 1], r[a:a + b + 1], r[a + b:2 * a + b + 1][::-1], np.append(r[2 * a + b:], r[0])[::-1]
    def fill(q):
        "Coons patch between the four sides"
        s_, t_ = np.meshgrid(np.linspace(0, 1, a + 1), np.linspace(0, 1, b + 1)); s_, t_ = s_[..., None], t_[..., None]; A, B, C, D = q[e0], q[e1], q[e2], q[e3]; return (1 - t_) * A[None] + t_ * C[None] + (1 - s_) * D[:, None] + s_ * B[:, None] - ((1 - s_) * (1 - t_) * A[0] + s_ * (1 - t_) * A[-1] + (1 - s_) * t_ * C[0] + s_ * t_ * C[-1])
    ids = np.zeros((b + 1, a + 1), int); ids[1:-1, 1:-1] = m0 + np.arange((a - 1) * (b - 1)).reshape(b - 1, a - 1); ids[0], ids[-1], ids[:, 0], ids[:, -1] = l[e0], l[e2], l[e3], l[e1]; inn = lambda q: fill(q)[1:-1, 1:-1].reshape(-1, q.shape[1]); V = inn(v[l]); uu = fill(u0); g.W = np.concatenate([g.W, np.clip(inn(g.W[l]), 0, 1)]); g.v = np.vstack([v, V])
    quad = lambda q: np.stack([q[:-1, :-1], q[:-1, 1:], q[1:, 1:], q[1:, :-1]], 2).reshape((-1, 4) + q.shape[2:]); f, fu = quad(ids), quad(uu); nn = fg.normals(v, F)[l].mean(0); c = np.cross(g.v[f[:, 1]] - g.v[f[:, 0]], g.v[f[:, 2]] - g.v[f[:, 1]]).sum(0)
    if c @ nn < 0: f, fu = f[:, ::-1], fu[:, ::-1]
    free = np.zeros(len(g.v), bool); free[m0:] = True; free[l[(v[l, 0] > .045) & (v[l, 2] < .385)]] = True; f = np.concatenate([F, f]); free = free[np.unique(f[f >= 0])]; renew(g, f, np.concatenate([U, fu])); s = g.v.copy()
    for _ in range(30): s = fg.lap(s, g.f, 1, .5); s[~free] = g.v[~free]
    g.v = s
class mended:
    "while it is open every garment that is loaded goes through a pair of scissors first"
    def __init__(s, cut): s.cut = cut
    def __enter__(s):
        s.old = gm.load
        def load(*a, **k): g = s.old(*a, **k); s.cut(g); return g
        gm.load = load
    def __exit__(s, *a): gm.load = s.old
def taut(P):
    "heavy wool does not follow a bust, it hangs over it: every point of the front keeps its direction, its distance is that of a skin drawn over what lies below"
    def post(r, g):
        from mathutils import Vector
        f = fg.subdivide(g.f, len(g.v), g.uv, 1).f; B = [np.array(l) for l in fg.boundary(f) if len(l) > 20]; edge = np.zeros(len(r), bool); [edge.__setitem__(l, True) for l in B]; T = fg.bvh(*P.cols[-1]); r = r.copy()
        x, z = np.abs(r[:, 0]), r[:, 2]; w = smooth(.215, .175, x) * smooth(.175, .225, z) * smooth(.485, .435, z) * smooth(.005, -.03, r[:, 1])
        for _ in range(9):
            q = fg.lap(r, f, 2, .5); q[edge] = r[edge]
            for l in B: p = r[l]; q[l] = p + (sum(np.roll(p, k, 0) for k in (-2, -1, 1, 2)) / 4 - p) * .7
            r = r + (q - r) * w[:, None]
        w = w * smooth(.018, .045, cKDTree(r[edge]).query(r)[0]); i = np.nonzero(w > 0)[0]; ax = np.array([0, -.02, 0]); d = r - ax; d[:, 2] = 0; R = np.linalg.norm(d, axis=1); d /= R[:, None]; need = np.zeros(len(r))
        for j in i:
            o = ax + [0, 0, r[j, 2]] + d[j] * .5; h = T.ray_cast(Vector(o), Vector(-d[j]), .5)[0]
            if h is not None: need[j] = np.linalg.norm(np.array(h)[:2] - ax[:2]) + .0075
        q = np.maximum(R, need)
        for _ in range(160): q = q + (fg.lap(q[:, None], f, 1, .5)[:, 0] - q) * np.minimum(w * 3, 1); q = np.where(w > 0, np.maximum(q, need * (w > .3)), q)
        r = r + d * (q - R)[:, None]; x, z = np.abs(r[:, 0]), r[:, 2]; k = smooth(.385, .425, z) * smooth(.105, .135, x) * smooth(.285, .250, x); k[edge] = 0; k = k[:, None]      # the cap of the sleeve: the open armhole of the gown must not leave a dent in it
        for _ in range(26): r = r + (fg.lap(r, f, 1, .5) - r) * k
        r = r + (fg.outside(r, fg.bvh(P.v, P.bt), .010, .03) - r) * (k > .02); n = fg.normals(r, f); up = np.zeros(len(r))
        for j in np.nonzero(k[:, 0] > .02)[0]:
            h = T.ray_cast(Vector(r[j] + n[j] * .03), Vector(-n[j]), .05)
            if h[0] is not None: up[j] = max(0, .030 - h[3] + .0075)
        e = fg.lap(up[:, None], f, 6, .5)[:, 0] * 1.5; return r + n * np.maximum(up, e)[:, None]
    return post
def buttons(P, tr):
    "three big horn buttons, one of them sewn on again with the wrong thread"
    a, b = tr.patch((.17, .11, .075), .62, 0, None, 2, .5), tr.patch((.62, .20, .16), .2, 0, 'web'); from mathutils import Vector; co = P.trees[-1]
    for i, z in enumerate((.262, .150, .038)):
        h, n, _, _ = co.ray_cast(Vector((-.012, -.6, z)), Vector((0, 1, 0)), .8)
        if h is None: continue
        n = unit(np.array(n) * [.5, 1, .5]); n = n if n[1] < 0 else -n; o = np.array(h) + n * .0012; v, f, u = pr.lathe([(0, .0030), (.0070, .0026), (.0095, .0046), (.0128, .0046), (.0142, .0022), (.0130, -.001)], o, n, 22); pr.add(P, v, f, u, a, like(v, P.pieces[P.coat_at]), obj='Coat')
        x = unit(np.cross(n, [0, 0, 1])); y = np.cross(x, n)
        for s in (1, -1): p = np.stack([o + n * .0024 + (x * s + y) * .0026, o + n * .0052 + (x * s + y) * .0002, o + n * .0024 - (x * s + y) * .0026]); v, f, u = pr.tube(p, .0007, 5, up=n); pr.add(P, v, f, u, b if i == 1 else a, like(v, P.pieces[P.coat_at]), obj='Coat')
def wool(L):
    "camel wool, bald at the edges and pilled under the arms"
    def ex_(L, c, h, r):
        n = L.nz(.0045, 71, 2); h = h + .00022 * n; e = np.maximum(smooth(.012, 0, L.loop('hem')[0]), smooth(.012, 0, L.loop('cuff')[0])) * (.6 + .4 * n); m = fg.lum(c)[..., None]; c = c * (1 - .18 * np.clip(e, 0, 1))[..., None] + m * .10 * np.clip(e, 0, 1)[..., None]; pill = np.clip(L.nz(.007, 73, 2) - 1.5, 0, 1); h = h + .0006 * pill; return c * (1 + .12 * pill)[..., None], h, r
    return gm.cloth_look(L, CAMEL, 'fleece', .95, src=.80, srcsat=0, fade=.24, dirt=.22, wk=1.7, extra=ex_)
def slippers(P, res):
    "suede house shoes with a pile lining that looks out at the top"
    n0 = len(P.pieces); puff = lambda v, g: v + fg.normals(v, g.f) * (.0045 * smooth(-.82, -.79, v[:, 2]))[:, None]
    ca.shoes(P, 'shoes01/clothes/toigo_ballet_flats', lambda L: gm.cloth_look(L, (.52, .36, .33), 'fleece', .92, src=0, seams=False, fade=.30, dirt=.40), (0, .10, .22, .34), bare=True, pre=puff); g = P.pieces[n0].g
    tr = pr.Trim(P, 'cloth', (.24, .22, .36, .34)); a = tr.patch((.80, .75, .66), .06, 0, None, 1, .5)
    for l in g.loops.get('all', []) or [L for v in g.loops.values() for L in v]:
        p = g.hi[l]; p = np.vstack([p[-1:], p, p[:1]]); m = 40; t = np.linspace(0, 1, m); d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p[1:], axis=0), axis=1))]; q = np.stack([np.interp(t * d[-1], d, p[1:, i]) for i in range(3)], 1); r = .0088 + .0016 * np.random.default_rng(3).standard_normal(m) * .6; q = q + [0, 0, .0015]; q[0] = q[-1] = (q[0] + q[-1]) / 2; v, f, u = pr.tube(q, r, 8); W = like(v, P.pieces[n0], 3); pr.add(P, v, f, u * [6, 1] % 1.0001, a, W)
    tr.done()
# ---------------------------------------------------------------- the guard
NAVY, INK = (.105, .120, .175), (.085, .095, .135)
CROWS = [([(.004, -.155, .7935), (.018, -.152, .7950), (.032, -.147, .7930)], .0011, .32), ([(.0525, -.125, .7255), (.0600, -.119, .7235), (.0665, -.114, .7215)], .0007, .8), ([(.0305, -.143, .6740), (.0350, -.139, .6640), (.0360, -.136, .6540)], .0010, .4)]
def dress(P, res, c, trouser, stripe=None, boots=(.075, .070, .070), look=.42):
    "dark duty trousers over work boots"
    def side(L, c_, h, r):
        z, y = L.P[..., 2], L.P[..., 1]; ax = np.abs(L.P[..., 0]); cy = -.012 + .02 * smooth(.1, -.6, z); e = np.abs(y - cy); k = smooth(.0122, .0108, L.seam) * smooth(.0, .2, L.N[..., 0] * np.sign(L.P[..., 0])) * (e < .022 + .05 * smooth(-.80, -.60, z)) * (z < .20)      # the braid is sewn on the outer seam: measured along the cloth, so no fold makes it wider
        L.plain = lambda im, c0=c_: np.where((ndimage.distance_transform_edt(~L.T.mask) > 5)[..., None], fg.srgb(L.T.fill(c0 + 0 * im)), im) if stripe else im      # beside the cut pattern the cloth is plain: a stripe on the seam must not run on there
        if stripe: c_ = c_ * (1 - k[..., None]) + lin(np.array(stripe)) * (.9 + .1 * L.nz(.004, 5, 2))[..., None] * k[..., None]; h = h + .0005 * k
        cr = np.exp(-((np.abs(L.P[..., 0]) - (.112 + .06 * smooth(.1, -.8, z))) / .0022) ** 2) * (np.abs(L.N[..., 1]) > .5) * smooth(.02, -.10, z); return c_ * (1 + .22 * cr)[..., None], h + .0010 * cr, r
    ps.wear(P, 'pants01/clothes/toigo_wool_pants', lambda L: gm.cloth_look(L, trouser, 'twill', .84, src=.35, srcsat=0, fade=.22, dirt=.18, hemline=('ankle',), hem_w=.03, extra=side), None, 2, 1, 2600, rect=(.62, .42, 1, 1), ease=.035, inflate=.004, pins=dict(hem=(1, .05), ankle=(.15, .03)))
    ca.shoes(P, 'shoes01/clothes/toigo_ankle_boots_male', lambda L: ca.leather(L, boots, look), (.62, .20, .84, .42))
def guard(res=2048):
    "sixty-six, thirty-two winters of the same round: a short nylon jacket with a pile collar, keys, a whistle on the zip"
    c = dict(cloth_res=res, res=2048, hand_tris=2000, trim=True, talks=True, sole=.018, skin='old_african_male', tone=(.455, .305, .225), hair=(.335, .325, .320), grey=.06, lips=(.40, .245, .225), brow='eyebrow011', brow_col=(.52, .50, .48), iris=((.075, .05, .035), (.20, .125, .075)), beard=.30, beard_col=(.42, .41, .40), blush=.18, shadow=.34, tired=.55, crease=.0030, hairline=.800, temple=.014, scalp=.95, lip_t=(.02, .12), hair_gloss=.06, seed=21, moles=[(.050, -.12, .706, .0012), (.057, -.11, .697, .0009), (-.052, -.12, .702, .0010)],
        body=dict(race=dict(african=1), gender=1, age=.93, muscle=.36, weight=.590, proportions=.42, height=.508), lines=WRINKLES + CROWS, face={'head/head-age-incr': .45, 'stomach/stomach-pregnant-incr': .16, 'eyes/@-eye-bag-incr': .75, 'eyes/@-eye-corner2-down': .25, 'eyes/@-eye-height2-decr': .35, 'eyes/@-eye-height3-decr': .45, 'eyebrows/eyebrows-angle-up': .30, 'mouth/mouth-laugh-lines-in': .4, 'mouth/mouth-angles-up': .18, 'cheek/@-cheek-bones-incr': .25, 'head/head-oval': .15, 'ears/@-ear-scale-incr': .20})
    P = ps.make('Guard', c)
    if QUICK: return cropped(P)
    dress(P, res, c, (.155, .155, .165), boots=(.085, .078, .074), look=.55); J = un.jacket(P, (0, .34, .62, 1), col=(.135, .130, .140), rough=.66, back=('SECURITY', (206, 168, 72, 255)), patch=un.patch_guard, rib=(.075, .072, .076), flaps=False); P.coat_t = len(P.trees) - 1
    tr = pr.Trim(P, 'cloth', (.84, .20, 1, .36), 4, 256); T = tr.patch; lea, nk, pile, cordc, gold, dark, brass = T((.065, .058, .055), .50, 0, None, 1, .3), T((.70, .71, .73), .72, .95, 'brush'), T((.205, .165, .130), .06, 0, None, 3, 1.1), T((.06, .06, .065), .20, 0, 'web'), T((.72, .57, .28), .66, .9), T((.05, .05, .055), .40), T((.62, .50, .27), .60, .85, 'brush')
    un.collar(P, J, pile, stand=.040, fall=.058, point=.022, spread=.012, thick=.003, pile=.0052); b = un.Belt(P, .176, lea, .046, .0030); b.put(0, *un.box(.052, .050, .005, 1, .3), gold); un.keys(b, 72, nk, brass, dark); un.radio(b, 285, dark, dark, lea); b.put(108, *un.box(.050, .070, .026, 2, .6), lea, dz=-.012)
    un.badge(P, J, .098, .455, nk, dark, .046, .056); un.tag(P, J, -.098, .455, gold, .056, .013); un.whistle(P, J, cordc, nk); tr.done()
    return cropped(P)
def cropped(P):
    "grey wool, cut to the skin at the sides: it lies flat and close, one even tone, no tufts"
    hr.short(P, top=.0070, side=.0045, n=(900, 900, 1), sweep=.1, mess=.55, width=.0034, lift=.05, vol=.0022, back=.0050, fringe=.1); P.atl['hair'] = hr.texture(P, 1024); return P
def police(P, res, side=1):
    "what an officer of a small town carries in winter; side = where the pistol is not"
    J = un.jacket(P, (0, .34, .62, 1), col=NAVY, rough=.60, back=('POLICE',), patch=un.patch_police, rib=(.075, .085, .125)); P.coat_t = len(P.trees) - 1; tr = pr.Trim(P, 'cloth', (.84, .20, 1, .36), 4, 256); T = tr.patch
    lea, shell, gold, dark, cordc, steel = T((.050, .048, .050), .56, 0, None, 1, .3), T(NAVY, .36, 0, None, 2, .3), T((.80, .64, .32), .70, .92), T((.055, .055, .060), .42), T((.045, .045, .05), .48), T((.60, .61, .63), .70, .95, 'brush'); un.collar(P, J, shell, stand=.036, fall=.054, point=.030)
    for s in (1, -1):       # shoulder straps and pocket flaps
        n, m = 9, 5; t, k = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, m), indexing='ij'); w = .021 * np.interp(t, [0, .8, .92, 1], [1.05, .92, .75, .15]); un.laid(P, J, np.stack([s * (.196 - .092 * t), .004 + k * w, np.full_like(t, 1.1)], -1), (0, 0, -1), shell); o = np.array([s * .114, .004, 1.1]); h = P.trees[P.coat_t].ray_cast(un.Vector(o), un.Vector((0, 0, -1)), 1.2); q = np.array(h[0]) + [0, 0, .004]; v, f, u = pr.lathe([(0, .0026), (.0045, .0024), (.0058, .0008), (.0055, -.001)], q, (s * .3, 0, 1), 12); pr.add(P, v, f, u, gold, like(v, J))
        t, k = np.meshgrid(np.linspace(0, 1, 7), np.linspace(-1, 1, 13), indexing='ij'); un.laid(P, J, np.stack([s * .108 + k * .062, np.full_like(t, -.6), .474 - t * (.040 + .012 * (1 - np.abs(k)))], -1), (0, 1, 0), shell); o, nn = un.on_chest(P, s * .108, .432); v, f, u = pr.lathe([(0, .0060), (.0042, .0058), (.0055, .0042), (.0052, .001)], o, nn, 12); pr.add(P, v, f, u, gold, like(v, J))
    un.badge(P, J, .108, .520, gold, dark); un.tag(P, J, -.108, .492, gold); b = un.Belt(P, .176, lea, .056, .0036); b.put(0, *un.box(.060, .058, .006, 1, .3), gold)
    un.holster(b, 268, lea, dark); r = un.radio(b, 96, dark, dark, lea)
    for a_, w, h, d in ((32, .044, .078, .030), (50, .044, .078, .030), (326, .036, .088, .030), (215, .066, .070, .032), (150, .058, .060, .024)): b.put(a_, *un.box(w, h, d, 2, .55), lea, dz=-.006); b.put(a_, *un.box(w * .98, h * .34, d + .006, 1, .5), lea, dz=h * .30 - .006); p, R = b.at(a_); v, f, u = pr.lathe([(0, .0022), (.0040, .0020), (.0052, .0006), (.005, -.001)], p + R @ np.array([0, h * .16, d + .010]), R[:, 2], 10); pr.add(P, v, f, u, steel, b.W(v))
    p, R = b.at(128); q = p + R @ np.array([0, 0, .024]) + np.linspace(.075, -.165, 9)[:, None] * np.array([0, 0, 1.]); v, f, u = pr.tube(q, [.0190, .0195, .0185, .0140, .0135, .0135, .0135, .0138, .0130], 12); pr.add(P, v, f, u, dark, b.W(v, .3)); t = np.linspace(0, 2 * np.pi, 16); v, f, u = pr.tube(p + R @ np.array([0, .006, .022]) + np.stack([np.cos(t) * .0175, np.sin(t) * .0175, 0 * t], 1), .0032, 5); pr.add(P, v, f, u, lea, b.W(v))
    o, nn = un.on_chest(P, .150, .590); R = un.frame(nn); v, f, u = pr.rbox((.040, .062, .022), 2, .5); v = o + nn * .013 + v @ R.T; pr.add(P, v, f, u, dark, like(v, J))
    for i in range(4): v, f, u = pr.rbox((.024, .0024, .002), 1, .3); v = o + nn * .0245 + (v + [0, .016 - .0062 * i, 0]) @ R.T; pr.add(P, v, f, u, shell, like(v, J))
    un.cord(P, J, [o + nn * .012 + R @ np.array([.006, -.032, 0]), [.150, -.22, .50], [.168, -.24, .40], [.195, -.20, .30], [.205, -.12, .24], r + [.004, -.004, .012]], cordc); tr.done()
def officer(res=2048):
    "fifty-five, the end of a long shift: patient, sure of himself"
    c = dict(cloth_res=res, res=2048, hand_tris=2000, trim=True, talks=True, sole=.018, skin='middleage_caucasian_male', tone=(.795, .590, .485), hair=(.205, .175, .150), grey=.38, lips=(.60, .40, .36), brow='eyebrow009', brow_col=(.20, .17, .145), iris=((.17, .21, .24), (.38, .44, .46)), beard=.42, blush=.62, shadow=.55, tired=.70, crease=.0028, hairline=.800, temple=.018, scalp=.95, hair_gloss=.17, seed=23, lines=WRINKLES + CROWS, moles=[(-.044, -.12, .668, .0012)],
        body=ca.cau(gender=1, age=.835, muscle=.47, weight=.645, proportions=.46, height=.568), face={'eyes/@-eye-bag-incr': .60, 'eyes/@-eye-eyefold-down': .30, 'eyes/@-eye-corner2-down': .25, 'nose/nose-volume-incr': .25, 'nose/nose-hump-incr': .25, 'mouth/mouth-laugh-lines-in': .55, 'mouth/mouth-angles-down': .12, 'chin/chin-width-incr': .25, 'head/head-square': .25, 'cheek/@-cheek-volume-incr': .20, 'neck/neck-double-incr': .35})
    P = ps.make('Officer', c); dress(P, res, c, INK, stripe=(.33, .35, .40)); police(P, res); hr.short(P, top=.030, side=.013, n=(620, 900, 520), sweep=.80, mess=.09, width=.0062, lift=.10, vol=.0052, back=.014, fringe=.45); P.atl['hair'] = hr.texture(P, 1024); return P
def officer_b(res=2048):
    "thirty-three, bored, big; he always has something in his mouth"
    c = dict(cloth_res=res, res=2048, hand_tris=2000, trim=True, talks=True, sole=.018, skin='young_caucasian_male', tone=(.815, .635, .530), hair=(.235, .150, .095), lips=(.66, .43, .38), brow='eyebrow012', brow_col=(.20, .13, .09), brow_k=1.05, iris=((.13, .10, .06), (.30, .22, .13)), beard=.50, blush=.75, shadow=.40, tired=.35, crease=.0018, hairline=.788, temple=.006, scalp=.95, hair_gloss=.20, seed=25, freckles=.15, moles=[(.036, -.13, .690, .0011)],
        body=ca.cau(gender=1, age=.58, muscle=.56, weight=.70, proportions=.48, height=.580), face={'head/head-round': .35, 'cheek/@-cheek-volume-incr': .55, 'nose/nose-scale-vert-decr': .15, 'nose/nose-point-up': .15, 'chin/chin-prominent-decr': .10, 'chin/chin-width-incr': .20, 'neck/neck-double-incr': .30, 'eyes/@-eye-eyefold-down': .25, 'mouth/mouth-scale-horiz-decr': .10, 'ears/@-ear-wing-incr': .25})
    P = ps.make('Officer_b', c); dress(P, res, c, INK, stripe=(.33, .35, .40)); police(P, res); hr.short(P, top=.019, side=.0095, n=(680, 980, 560), sweep=.15, mess=.12, width=.0056, lift=.16, vol=.0048, back=.0105, fringe=.3); P.atl['hair'] = hr.texture(P, 1024); return P
ALL = dict(mom='Mom', guard='Guard', officer='Officer', officer_b='Officer_b')
def skin_pieces(P, res):
    "skin under a garment that can come off stays; so it is only hidden by what is always worn"
    if hasattr(P, 'skin_trees'):
        t, cov = P.trees, ps.covered
        def keep(P_, f, **k): P_.trees = P_.skin_trees; cov(P_, f, **k); P_.trees = t
        ps.covered = keep; r = ps.skin_pieces(P, res); ps.covered = cov; return r
    return ps.skin_pieces(P, res)
if __name__ == '__main__':
    import sys, view
    view.reset(); n = sys.argv[1]; res = int(sys.argv[2]) if len(sys.argv) > 2 else 2048; P = globals()[n](res); skin_pieces(P, P.c.get('res', res)); ps.export(P, (sys.argv[3] if len(sys.argv) > 3 else mh.OUT) + '/' + P.name)
