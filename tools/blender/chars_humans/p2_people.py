"""The people who come at the end of the night: his mother, the guard, the two officers. Same base, rig, shapes and slots as the leads in cast.py.
python p2_people.py mom|guard|officer|officer_b [atlas size] [folder]"""
import numpy as np, mh, person as ps, forge as fg, garment as gm, skin, props as pr, hair as hr, cast as ca
from forge import lin, smooth, unit
from scipy import ndimage
C = 'sys/clothes/'
# ---------------------------------------------------------------- his mother
CAMEL, NIGHT = (.604, .482, .341), (.735, .765, .800)      # the coat is the one that lies round his shoulders later
WRINKLES = [([(.0500, -.127, .7325), (.0560, -.12, .7362), (.0625, -.115, .7415)], .0008, .95), ([(.0508, -.126, .7275), (.0575, -.12, .7272), (.0640, -.115, .7285)], .0008, 1.0), ([(.0500, -.127, .7225), (.0560, -.12, .7188), (.0615, -.116, .7135)], .0008, .8),
    ([(.0185, -.146, .7165), (.0290, -.148, .7100), (.0405, -.142, .7125)], .0011, .75), ([(.0, -.155, .7735), (.018, -.153, .7748), (.036, -.145, .7722)], .0011, .45), ([(.0, -.155, .7845), (.018, -.152, .7858), (.032, -.147, .7842)], .0011, .40), ([(.0060, -.158, .7480), (.0066, -.158, .7545), (.0060, -.157, .7610)], .0009, .55),
    ([(.0165, -.156, .6945), (.0268, -.147, .6825), (.0330, -.140, .6655)], .0014, .85), ([(.0300, -.142, .6620), (.0315, -.138, .6540), (.0305, -.135, .6450)], .0011, .55), ([(.007, -.158, .6795), (.0068, -.158, .6765)], .0006, .5), ([(.013, -.157, .6785), (.0135, -.157, .6755)], .0006, .45)]
def mom(res=2048):
    "fifty-two, tired and warm, somebody who got out of bed and into the car: his eyes and his nose in a softer face"
    c = dict(lead=True, cloth_res=res, sole=.013, skin='middleage_caucasian_female', skin2=('old_caucasian_female', .30), tone=(.815, .625, .525), hair=(.250, .180, .130), grey=.34, lips=(.665, .345, .325), brow='eyebrow001', brow_col=(.235, .175, .135), brow_k=.80, iris=((.15, .14, .10), (.33, .28, .17)), blush=.62, shadow=.52, liner=.34, tired=.55, crease=.0026, freckles=.12, lash=.92, hair_gloss=.50, hairline=.785, oil=1.1, lines=WRINKLES, moles=[(.046, -.12, .676, .0010)], teeth=(.80, .75, .66),
        body=ca.cau(gender=.02, age=.715, muscle=.42, weight=.565, proportions=.52, height=.515, cup=.55, firm=.25), face={'eyes/@-eye-scale-incr': .16, 'eyes/@-eye-bag-incr': .50, 'eyes/@-eye-eyefold-down': .38, 'eyes/@-eye-corner2-down': .20, 'eyebrows/eyebrows-angle-up': .45, 'eyebrows/eyebrows-trans-up': .08, 'nose/nose-hump-incr': .30, 'nose/nose-volume-incr': .10, 'nose/nose-width2-incr': .10, 'nose/nose-scale-horiz-incr': .06, 'mouth/mouth-scale-horiz-incr': .18, 'mouth/mouth-laugh-lines-in': .45, 'mouth/mouth-angles-up': .28, 'mouth/mouth-lowerlip-volume-incr': .10, 'head/head-oval': .35, 'cheek/@-cheek-volume-incr': .18, 'cheek/@-cheek-bones-incr': .22, 'chin/chin-width-decr': .08, 'chin/chin-height-decr': .06, 'ears/@-ear-wing-incr': .20, 'asym/asym-nose-1-l': .15, 'asym/asym-mouth-1-r': .20, 'asym/asym-brown-1-l': .25, 'asym/asym-eye-3-r': .15})
    P = ps.make('Mom', c); P.c['cull_reach'] = .0
    ps.wear(P, 'dress01/clothes/wdg_mycenaean_tunic', gown, None, 2, 1, 4200, rect=(.60, .30, 1, 1), ease=.035, inflate=.004, pins=dict(neck=(1, .05), cuff=(.5, .03), hem=(0, .01)), pre=longer, frames=34)
    slippers(P, res)
    trees, cols = list(P.trees), list(P.cols)
    ps.wear(P, 'suits01/clothes/toigo_female_suit_2', wool, lambda m, p: abs(m[0]) < .02 and m[2] > 0 and np.ptp(p[:, 0]) > .6, 1, 0, 6800, rect=(0, .34, .60, 1), ease=.02, inflate=.013, hold=.07, pins=dict(neck=(1, .10), cuff=(.8, .05), hem=(0, .02)), hems=True, pre=coat, hide=False, obj='Coat')
    P.skin_trees = trees; return finish_mom(P, res)
def finish_mom(P, res):
    hr.long(P, length=.205, part=-.014, wave=(.0050, .075), n=(125, 205, 150), width=.0165, lift=.34, vol=.013, taper=.24, mess=.085, seg=8, grav=.66, face=.060); temples(P); P.atl['hair'] = hr.texture(P, res // 2); return P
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
def longer(v, g):
    "knee-length tunic -> a wide nightgown that ends on the calf"
    w = v.copy(); z = v[:, 2]; arm = np.abs(v[:, 0]) > .235; z0 = .16; lo = z[~arm].min(); k = np.clip((z0 - z) / (z0 - lo), 0, 1); zn = np.where(z < z0, z0 - k * (z0 + .585), z); a = 1 + .20 * smooth(.0, .5, k) + .20 * smooth(.3, 1, k); w[:, 2] = np.where(arm, z, zn); w[:, 0] = np.where(arm, v[:, 0], v[:, 0] * a); cy = .0; w[:, 1] = np.where(arm, v[:, 1], (v[:, 1] - cy) * (1 + .30 * smooth(.0, .6, k)) + cy); return w
def coat(v, g):
    "jacket pattern -> her old winter coat: to the knee, straight, wide enough for a nightgown"
    z0 = .14; k = np.clip(z0 - v[:, 2], 0, None); q = v.copy(); arm = np.abs(v[:, 0]) > .26; q[:, 2] = np.where(v[:, 2] < z0, z0 - k * 2.02, v[:, 2]); s = smooth(.30, -.45, q[:, 2]); q[:, 0] *= 1 + .16 * s; q[:, 1] = (q[:, 1] + .01) * (1 + .22 * s) - .01; q[arm] = v[arm]; return q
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
        p = g.hi[l]; p = np.vstack([p[-1:], p, p[:1]]); m = 40; t = np.linspace(0, 1, m); d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p[1:], axis=0), axis=1))]; q = np.stack([np.interp(t * d[-1], d, p[1:, i]) for i in range(3)], 1); r = .0068 + .0012 * np.random.default_rng(3).standard_normal(m) * .6; q = q + [0, 0, .0015]; q[0] = q[-1] = (q[0] + q[-1]) / 2; v, f, u = pr.tube(q, r, 8); ca_ = P.pieces[n0]; from scipy.spatial import cKDTree; W = ca_.W[cKDTree(ca_.v).query(v)[1]]; pr.add(P, v, f, u * [6, 1] % 1.0001, a, W)
    tr.done()
ALL = dict(mom='Mom')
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
