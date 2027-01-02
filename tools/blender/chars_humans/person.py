"""One human from settings to finished pieces: body shape, skin, eyes, clothes, hair."""
import numpy as np, glob, time
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
import mh, skel, forge as fg, skin, garment as gm, export as ex
from forge import lin, srgb, lum, smooth, unit
def T(msg, t): print(f'  {msg} {time.time() - t:.0f}s', flush=True)
U = 'expression/units/caucasian/'
def both(n, w): return [(U + n.replace('@', s), w) for s in ('left', 'right')]
def push(c, r, d, w=1.): "a hand-set muscle: point on the neutral head, radii, mm (outwards, back, up), both sides"; return (('push', c, r, d), w)
BROW_IN, BROW_OUT, CHIN = lambda x, y, z: push((.0125, -.155, .7565), (.0085, .02, .0085), (x, y, z)), lambda x, y, z: push((.043, -.142, .7570), (.0100, .02, .0085), (x, y, z)), lambda y, z: push((0, -.152, .6300), (.022, .022, .013), (0, y, z))
SHAPES = dict(
    blink=both('eye-@-closure', 1.0),
    mouth_open=[(U + 'mouth-open', .62), (U + 'mouth-part-later', .3)],
    mouth_wide=[(U + 'mouth-retraction', .75), (U + 'mouth-parling', .40), (U + 'mouth-open', .14)],
    mouth_o=[(U + 'mouth-protusion', .62), (U + 'mouth-pursing', .55), (U + 'mouth-open', .30)],
    smile=[(U + 'mouth-corner-puller', .95), (U + 'mouth-parling', .28), (U + 'mouth-upward-retraction', .55), (U + 'mouth-part-later', .08)] + both('eye-@-slit', .16) + both('eyebrows-@-up', .22),
    sad=[(U + 'mouth-depression', .75), (U + 'mouth-compression', .3)] + both('eyebrows-@-inner-up', 1.05) + both('eye-@-slit', .22) + [BROW_IN(-.8, -.3, 1.6), BROW_OUT(0, 0, -.8)],
    # afraid, not angry: inner ends of the brows up and together, white above the iris, lips drawn back and just apart, chin pulled in
    fear=[(U + 'mouth-retraction', .55), (U + 'mouth-depression', .20), (U + 'mouth-open', .17), (U + 'mouth-part-later', .25), (U + 'neck-platysma', .45), CHIN(2.4, .4)] + both('eyebrows-@-inner-up', 1.35) + both('eyebrows-@-up', .35) + both('eye-@-opened-up', 1.75) + [BROW_IN(-1.5, -.8, 2.6), BROW_OUT(0, 0, -1.4)],
    brow_up=both('eyebrows-@-up', .9) + both('eyebrows-@-inner-up', .35) + both('eye-@-opened-up', .15), brow_down=both('eyebrows-@-down', 1.0) + both('eye-@-slit', .18),
    # a wound: everything pulls towards the eyes, teeth shut. and crying: the fight against it
    pain=[(U + 'mouth-retraction', .60), (U + 'mouth-upward-retraction', .50), (U + 'mouth-parling', .34), (U + 'mouth-open', .05), (U + 'nose-compression', .5), (U + 'neck-platysma', .5)] + both('eyebrows-@-down', .75) + both('eye-@-slit', .75) + both('eye-@-closure', .08) + [BROW_IN(-1.8, -1.2, 1.6), push((.040, -.135, .705), (.014, .02, .010), (0, -1.5, 1.8))],
    cry=[(U + 'mouth-depression', .60), (U + 'mouth-retraction', .28), (U + 'mouth-open', .10), (U + 'mouth-part-later', .22), CHIN(-1.0, 2.4)] + both('eyebrows-@-inner-up', 1.35) + both('eyebrows-@-down', .25) + both('eye-@-slit', .55) + both('eye-@-closure', .10) + [BROW_IN(-1.6, -1.0, 2.2), BROW_OUT(0, 0, -1.4)])
TOP = dict(smile=(-.4, -1.0))      # a smile shows the upper row down to its edge
JAW = dict(smile=(3.2, -4.6), pain=(1.2, -1.1), fear=(.8, -1.4), mouth_wide=(1.0, -1.6), mouth_open=(.6, -1.8), mouth_o=(1.6, -3.2), cry=(.8, -1.6))      # what the lower teeth do besides turning with the chin: mm back, mm up
def exists(p): return mh.target(p) is not None
class Person: pass
def sculpt(v, L):
    "a sculptor's thumb: L = [(point on the neutral body, radii, push in mm (outwards for x, both sides))]; the same rig and shapes stay valid"
    n = skin.neutral()
    for c, r, d in L:
        for sg in ((1, -1) if c[0] else (1,)): k = np.exp(-.5 * (((n - np.array(c) * [sg, 1, 1]) / r) ** 2).sum(1)); v += k[:, None] * np.array(d) * [sg, 1, 1] / 1000
def make(name, c):
    P = Person(); P.name, P.c = name, c; t = time.time(); P.v = mh.morph(c['body'], c.get('face', {})); sculpt(P.v, c.get('sculpt', ())); z_ = P.v[mh.group('body')][:, 2]; gm.REF[:] = [z_.min(), np.ptp(z_)]
    # light stylisation: a hair larger eyes and a cleaner lid line, nothing more
    P.B, P.M, P.up = skel.make(P.v, c.get('sole', .016)); P.Wb = skel.base_weights(P.B); P.pieces = []; P.atl = {}; P.trees = []; P.cols = []; P.hide = np.zeros(len(P.v), bool); P.nm = skel.names(P.B); f = mh.base().f[mh.faces('body')]; P.bt = fg.tris(f)[0]; P.bf = f; P.eyes = [skin.eye_mesh(P.v, s, c.get('head_tris', 9999) < 3000) for s in (1, -1)]; T(f'{name} body {P.v[mh.group("body")][:, 2].max() - P.v[mh.group("body")][:, 2].min():.3f} m', t); return P
def bone(P, n, k): W = np.zeros((k, len(P.nm))); W[:, P.nm.index(n)] = 1; return W
def shape_delta(P, spec, names=None):
    d = np.zeros_like(P.v)
    for n, w in spec:
        if n[0] == 'push':
            q = np.zeros_like(P.v); sculpt(q, [n[1:]]); d += q * w
        elif exists(n): d += mh.delta(n, w)
        else: print('    no unit', n)
    return d * P.c.get('shape_k', 1.0) * (P.v[mh.group('body')][:, 2].max() - mh.joint(P.v, 'neck')[2]) / .26
def shapes(P):
    if not (P.c.get('lead') or P.c.get('talks')): return {}
    out = {}
    for k, spec in {**SHAPES, **{k: [u for n, w in q for u in ([(U + n[2:], w)] if n[0] == 'U' else both(n[2:], w))] for k, q in P.c.get('units', {}).items()}}.items():      # units = this person's own way of doing it
        d = shape_delta(P, spec)
        # lids slide on the eyeball instead of cutting through it
        for (_, _, _, ce, R, _), sg in zip(P.eyes, (1, -1)):
            q = P.v + d; r = q - ce; l = np.linalg.norm(r, axis=1); near = (np.linalg.norm(P.v - ce, axis=1) < R * 1.45) & (r[:, 1] < R * .1); lim = R * (1.055 if k == 'blink' else 1.03) + .0007; fix = near & (l < lim) & (np.linalg.norm(d, axis=1) > 2e-5); d[fix] = ce + r[fix] / l[fix, None] * lim - P.v[fix]
        out[k] = d
    return out
def brow_alpha(P, style):
    "the CC0 brow strip laid on the neutral head -> dense points with opacity"
    c = mh.clo(skin.S + f'eyebrows/{style}/{style}.mhclo'); p = mh.fit(c, skin.neutral()); uv = np.where(c.ft[..., None] >= 0, c.vt[np.maximum(c.ft, 0)], 0); s = fg.subdivide(c.f, len(p), uv, 5); im = fg.load(skin.S + f'eyebrows/{style}/{style}.png')[..., 3]; h, w = im.shape; V = s.S @ p; q = V[s.f]; pts = [q.mean(1), (q[:, 0] + q[:, 1]) / 2, (q[:, 0] + q[:, 3]) / 2, q[:, 0]]; us = [s.uv.mean(1), (s.uv[:, 0] + s.uv[:, 1]) / 2, (s.uv[:, 0] + s.uv[:, 3]) / 2, s.uv[:, 0]]; u = np.vstack(us); return np.vstack(pts), ndimage.map_coordinates(im, [u[:, 1] * h, u[:, 0] * w], order=1)
def covered(P, f, reach=.06, rings=1):
    "skin that lies under cloth is not needed, except a hand's breadth inside sleeves, hems and collars; it would only poke through when he moves"
    from mathutils import Vector
    if not P.trees: return
    n = fg.normals(P.v, f); used = np.unique(f[f >= 0]); used = used[(skin.neutral()[used, 2] < .575) & ~P.hide[used]]; c = np.zeros(len(P.v), bool)
    for i in used:
        o, d = Vector(P.v[i] - n[i] * .002), Vector(n[i]); c[i] = any(t.ray_cast(o, d, reach)[0] is not None for t in P.trees)
    c |= P.hide
    for _ in range(rings): bad = (~np.where(f >= 0, c[np.maximum(f, 0)], True)).any(1); o = np.zeros(len(c), bool); g = f[bad]; o[g[g >= 0]] = True; c &= ~o | P.hide
    print('  skin under cloth: %d vertices gone' % (c & ~P.hide).sum()); P.hide = c
def skin_pieces(P, res, paint=None):
    "paint = folder of an earlier export: take its skin atlas instead of painting again"
    t = time.time(); c = P.c; b = mh.base(); f, ft, isl = skin.head_faces(); covered(P, f); vis = ~P.hide[f].all(1) | (f < 0).all(1); reg = np.where(isl == 0, 0, np.where((isl == 4) | (isl == 7), 1, 2)); u = np.where(ft[..., None] >= 0, b.vt[np.maximum(ft, 0)], 0); N0 = fg.normals(P.v, f); P0 = skin.neutral(); s = fg.subdivide(f, len(P.v), u, 1); hv = s.S @ P.v; hn = fg.normals(hv, s.f); used = np.unique(f[vis]); trees = P.trees + [fg.bvh(P.v, P.bt)] + [fg.bvh(e[0], fg.tris(e[1])[0]) for e in P.eyes]
    ao = np.ones(len(P.v)); ao[used] = fg.ao(P.v[used], N0[used], trees, 26, .11); aoh = s.S @ ao; hp0 = s.S @ P0; T('skin ao', t); A = ex.atlas(res); sh = shapes(P); atl_uv = np.zeros_like(u); k = res / 2048
    for r, (box, rect) in enumerate(((skin.HEADB, skin.RECT['head']), (skin.HANDB, skin.RECT['hands']), (skin.FULLB, skin.RECT['body']))):
        m = (reg == r) & vis
        if not m.any(): continue
        lu = skin.place(u, box, (0, 0, 1, 1)); atl_uv[m] = ex.rect_uv(lu[m], rect)
        if paint: continue
        w, h = int(round((rect[2] - rect[0]) * res)), int(round((rect[3] - rect[1]) * res)); hm = m[s.par]; tx = fg.Tex(s.f[hm], skin.place(s.uv[hm], box, (0, 0, 1, 1)), w, h); N = unit(tx.at(hn)); a = tx.at(aoh)[..., 0]; p0 = tx.at(hp0); g = dict(ao=np.clip(a, 0, 1), mask=tx.mask); nz = lambda sz, sd, o=3: fg.noise(h, w, sz * k, sd + c.get('seed', 0), o)
        g['n1'], g['n2'], g['n3'] = nz(260, 1), nz(36, 2), nz(4, 3); g['stub'] = np.clip(ndimage.gaussian_filter(np.random.default_rng(4).standard_normal((h, w)), (.7 * k + .1, 1.1 * k + .1)) * 2.2 - .5, 0, 1); g['stub2'] = nz(5, 6, 2)
        if r == 0:
            LS, _, _ = lash_root(P); d = np.full((h, w), 1., 'f'); fm = tx.mask & (np.abs(np.abs(p0[..., 0]) - .031) < .026) & (np.abs(p0[..., 2] - .728) < .02) & (p0[..., 1] < -.10); d[fm] = cKDTree(LS).query(p0[fm])[0]; g['lid'] = d
            src = skin.source(c, w, h, skin.HEADB); q = ndimage.gaussian_filter(src, (2 * k, 2 * k, 0)); rd = (q[..., 0] - q[..., 1]) / np.maximum(q[..., 0], .05); zone = skin.blob(p0, (0, -.155, .6675), (.0265, .03, .0135), e=5); base = np.median(rd[skin.blob(p0, (.045, -.13, .69), (.01, .03, .01)) > .5]); lo = c.get('lip_t', (.045, .16)); g['lip'] = np.clip(smooth(lo[0], lo[1], rd - base) * smooth(.15, .5, zone), 0, 1); g['lip'] = ndimage.gaussian_filter(g['lip'].astype('f'), 2.2 * k); g['mouth'] = np.full((h, w), 1., 'f')
            bp, ba = brow_alpha(P, c['brow']); fm = tx.mask & (p0[..., 2] > .725) & (p0[..., 2] < .775) & (p0[..., 1] < -.09); e = np.zeros((h, w), 'f'); sq = np.array([1, .30, 1]); dd, ii = cKDTree(bp * sq).query(p0[fm] * sq, distance_upper_bound=.012); q = np.where(np.isfinite(dd), ba[np.minimum(ii, len(ba) - 1)], 0) * smooth(.0036, .0022, np.where(np.isfinite(dd), dd, 1)); e[fm] = q; e = ndimage.gaussian_filter(e, .5 * k + .2); g['brow'] = e; col, hgt, smo = skin.paint_head(p0, c, res, g)
        else:
            src = skin.source(c, w, h, box); full = fg.load(glob.glob(skin.S + 'skins/' + c['skin'] + '/*diffuse*.png')[0], 512, 512, skin.HEADB)[..., :3]; q = ndimage.gaussian_filter(src, (3 * k, 3 * k, 0)) * .6 + src * .4 if r == 1 else ndimage.gaussian_filter(src, (3 * k, 3 * k, 0)); target = lin(np.array(c['tone'])) * skin.TONE; col = lin(q) * (target / lin(skin.mean_tone(full))); L = lum(col)[..., None]; col = L + (col - L) * c.get('sat', .95)
            if r == 1: kn = np.clip((lum(q)[..., None] < np.median(lum(q))) * 1., 0, 1); col = col * (1 + np.array([.035, -.03, -.03]) * g['n1'][..., None])
            if r == 2: inner = isl_mask(tx, isl[m], (1, 3, 6)); col = np.where(inner[..., None], lin(np.array([.50, .24, .22])) * (.5 + .5 * g['ao'][..., None]), col)
            ck = 0.
            if r == 2 and c.get('socks'): z0 = -.655; ck = smooth(z0 + .0015, z0 - .0005, p0[..., 2]); an = np.arctan2(p0[..., 1] - .02, np.abs(p0[..., 0]) - .115); rib = .5 + .5 * np.cos(an * 46); col = col * (1 - ck[..., None]) + (lin(np.array(c['socks'])) * (.86 + .14 * rib)[..., None] * (1 - .22 * np.exp(-((p0[..., 2] - z0 + .024) / .0022) ** 2))[..., None]) * ck[..., None]
            col = np.clip(col * (.72 + .28 * g['ao'][..., None]), 0, 1); y = lum(src); hgt = (ndimage.gaussian_filter(y, .8) - ndimage.gaussian_filter(y, 6 * k)) * .0016; smo = np.full((h, w), .36) + .03 * g['n2']; hgt = hgt * (1 - ck) + (rib * .00035 + .0012 * smooth(z0 - .024, z0 - .020, p0[..., 2])) * ck if r == 2 and c.get('socks') else hgt; smo = smo * (1 - ck) + .12 * ck
        if r == 1 and c.get('work'): cf, dh, hr_, dry = skin.work_hands(p0, N, tx.mask, k, 17, res); hr_ = np.clip(hr_ * .36, 0, 1)[..., None]; col = np.clip(col * (1 + (cf - 1) * c['work']), 0, 1); col = col * (1 - hr_) + lin(np.array(c.get('beard_col', c['hair']))) * hr_; hgt = hgt + dh * c['work'] + .00012 * hr_[..., 0]; smo = smo - .07 * dry
        low = (P.v, f[m], lu[m], N0); tn = fg.blend_n(fg.bake_normal(low, N), fg.height_normal(hgt, tx.scale(hv))); ex.paste(A, dict(BC=srgb(col), N=tn, MOS=np.stack([np.zeros((h, w)), g['ao'], np.zeros((h, w)), smo], -1)), rect)
    T('skin painted', t); pass
    for face in (True, False):      # the face keeps every loop and carries the shapes; hands and other skin are thinned out
        m = vis & ((isl == 0) | (isl == 1) | (isl == 3) | (isl == 6) if face else (isl == 2) | (isl == 4) | (isl == 7) | (isl == 5) | (isl == 8))
        if not m.any(): continue
        fi, ids = fg.compact(f[m], P.v)[:2]; v_, uv_, W_, n_, a_ = P.v[ids], atl_uv[m], P.Wb[ids], N0[ids], ao[ids]
        if face and not c.get('head_tris') and c.get('thin_scalp', True):
            p0 = skin.neutral()[ids]; mv = np.max([np.linalg.norm(d[ids], axis=1) for d in sh.values()], axis=0) if sh else np.zeros(len(ids)); lock = (mv > 2e-5) | (p0[:, 1] < -.045) & (p0[:, 2] < .80) | (p0[:, 1] < -.105) | (np.abs(p0[:, 0]) > .062) & (p0[:, 2] < .75) & (p0[:, 2] > .66); back = ~lock[np.maximum(fi, 0)].any(1)
            if back.sum() > 300:
                f3, i3 = fg.compact(fi[back], v_)[:2]; e = np.zeros(len(i3)); e[np.concatenate(fg.boundary(f3)).astype(int)] = 1; v2, f2, u2, W2 = gm.decimate(v_[i3], f3, uv_[back], W_[i3], int(back.sum() * 2 * .38), e); q_ = cKDTree(v_[i3]).query(v2)[1]; P.pieces.append(ex.Piece(v2, f2, u2, n_[i3][q_], W2, 'skin', a_[i3][q_], None, 'Head')); f3, i3 = fg.compact(fi[~back], v_)[:2]; P.pieces.append(ex.Piece(v_[i3], f3, uv_[~back], n_[i3], W_[i3], 'skin', a_[i3], {k2: d[ids][i3] for k2, d in sh.items()}, 'Head')); continue
        if face and not c.get('head_tris'): P.pieces.append(ex.Piece(v_, fi, uv_, n_, W_, 'skin', a_, {k2: d[ids] for k2, d in sh.items()}, 'Head')); continue
        e = np.zeros(len(v_)); e[np.concatenate([L for L in fg.boundary(fi)] + [np.zeros(0, int)]).astype(int)] = 1; hid = np.zeros(len(v_)); share = m.sum() * 2; tgt = c['head_tris'] if face else min(share, int(c.get('hand_tris', 2600 if c.get('lead') else 900) * max(1, share / 6400.)))
        keep = np.maximum(e, .35 + .65 * np.exp(-(np.linalg.norm(v_ - (mh.joint(P.v, 'mouth') + [0, -.05, .02]), axis=1) / .07) ** 2)) if face else e; v2, f2, u2, W2 = gm.decimate(v_, fi, uv_, W_, tgt, keep); d_, i_ = cKDTree(v_).query(v2, k=3); w_ = 1 / (d_ + 1e-5) ** 2; w_ /= w_.sum(1, keepdims=True); P.pieces.append(ex.Piece(v2, f2, u2, unit(np.einsum('ij,ijk->ik', w_, n_[i_])), W2, 'skin', np.einsum('ij,ij->i', w_, a_[i_]), None, 'Head' if face else 'Body'))
    # eyes
    er = int(round((skin.RECT['eye'][2] - skin.RECT['eye'][0]) * res)); ec, es, et = skin.paint_eye(c['iris'], er, c.get('seed', 0), c.get('pupil', .36), c.get('tired', 0)); hh = -.00016 * smooth(1.0, .55, et) * 0; ex.paste(A, dict(BC=srgb(ec), N=np.tile(np.array([0, 0, 1.]), (er, er, 1)), MOS=np.stack([np.zeros((er, er)), np.ones((er, er)), np.zeros((er, er)), es], -1)), skin.RECT['eye'])
    for (ev, ef, eu, ce, R, loc), side in zip(P.eyes, ('Left', 'Right')):
        q = {}
        if sh:
            for kk, a in (('look_l', 24), ('look_r', -24)): an = np.radians(a); Rz = np.array([[np.cos(an), -np.sin(an), 0], [np.sin(an), np.cos(an), 0], [0, 0, 1]]); q[kk] = loc @ Rz.T - loc
        P.pieces.append(ex.Piece(ev, ef, ex.rect_uv(eu, skin.RECT['eye']), fg.normals(ev, ef), bone(P, side + 'Eye', len(ev)), 'skin', None, q, 'Head'))
    teeth(P, A, res, sh); (tongue(P, A, sh) if sh else None); lash_piece(P, sh); P.atl['skin'] = A; T('skin done', t)
    if paint: b = f'{paint}/T_{P.name}_Head_'; P.atl['skin'] = dict(BC=fg.load(b + 'BC.png')[..., :3], N=fg.load(b + 'N.png')[..., :3] * 2 - 1, MOS=fg.load(b + 'MOS.png'))
    return P.atl['skin']
def isl_mask(tx, isl, which): m = np.zeros((tx.h, tx.w), bool); a = np.isin(isl, which); # triangles of the subdivided faces keep the order of their coarse face
def _isl(tx, par_isl, which):
    m = np.zeros((tx.h, tx.w), 'f'); ok = np.isin(par_isl[tx.p], which); m[tx.mask] = ok[tx.tid[tx.mask]]; return tx.fill(m[..., None])[..., 0] > .5
isl_mask = lambda tx, isl, which: _isl(tx, np.repeat(isl, 4), which)
def lash_root(P):
    "points along the lid edges on the neutral head"
    out = []
    for s in (1, -1):
        S_, F_, info = skin.lashes(skin.neutral(), s, 3); v = S_ @ skin.neutral(); out.append(v[np.unique(F_[::2][:, 0])])
    q = np.vstack(out); q = np.vstack([q, (q + 0)]); return q, None, None
def lash_piece(P, sh):
    c = P.c; n = (2 if c.get('lead') else 1)
    for s in (1, -1):
        S_, F_, info = skin.lashes(P.v, s, n, lower=bool(c.get('lead')), length=c.get('lash', 1.0)); v = S_ @ P.v; J = mh.joint(P.v, 'l-eye' if s > 0 else 'r-eye'); nn = unit(v - J + np.array([0, -.01, .02])); P.pieces.append(ex.Piece(v, F_, np.full((len(F_), 4, 2), .992), nn, bone(P, 'Head', len(v)), 'hair', np.full(len(v), .8), {k: S_ @ d for k, d in sh.items()}, 'Head'))
def teeth(P, A, res, sh):
    c = mh.clo(skin.S + 'teeth/teeth_base/teeth_base.mhclo'); p = mh.fit(c, P.v); uv = np.where(c.ft[..., None] >= 0, c.vt[np.maximum(c.ft, 0)], 0); W = P.Wb[c.i[:, 0]] * 0; w = np.clip(c.w, 0, None); w /= w.sum(1, keepdims=True); jaw = np.einsum('ij,ij->i', w, P.Wb[c.i][..., P.nm.index('Jaw')] if 'Jaw' in P.nm else w * 0); L = gm.comps(c.f, len(p)); W = np.zeros((len(p), len(P.nm))); W[:, P.nm.index('Head')] = 1
    img = fg.load(skin.S + 'teeth/teeth_base/teeth.png', int(round((skin.RECT['teeth'][2] - skin.RECT['teeth'][0]) * res)))[..., :3]; l = lin(img); gum = smooth(.10, .25, (img[..., 0] - img[..., 1])); white = np.array(P.c.get('teeth', (.80, .76, .68))); y = lum(l); tc = lin(white) * np.clip(y / np.median(y[(gum < .3) & (y > .2)]), .55, 1.15)[..., None]; gc = lin(np.array([.62, .33, .31])) * np.clip(y / np.median(y[gum > .7]), .5, 1.4)[..., None]; col = tc * (1 - gum[..., None]) + gc * gum[..., None]; h, w_ = y.shape; ex.paste(A, dict(BC=srgb(col), N=np.tile(np.array([0, 0, 1.]), (h, w_, 1)), MOS=np.stack([y * 0, y * 0 + .75, y * 0, np.full_like(y, .78)], -1)), skin.RECT['teeth'])
    p = p - np.stack([p[:, 0] * 0, p[:, 0] * 0, np.clip(p[:, 1] - p[:, 1].min() - .003, 0, .045) * .24], 1)      # the source's bite rises steeply to the back: seen from the front its side teeth stood in the corners of the mouth like fangs
    # teeth are bone: the upper row never moves, the lower row turns with the chin round the jaw joint
    ce = p.mean(0); tr = p[np.maximum(c.f, 0)].mean(1); fn = np.cross(p[c.f[:, 1]] - p[c.f[:, 0]], p[c.f[:, 2]] - p[c.f[:, 0]]); rad = unit((tr - [ce[0], tr[:, 1].max(), 0]) * [1, 1, 0]); keep = (fg.dot(unit(fn), rad) > -.25) & (tr[:, 1] < tr[:, 1].min() + .052); f0, ids = fg.compact(c.f[keep], p)[:2]; p, uv, W = p[ids], uv[keep], W[ids]; ll = gm.comps(c.f, int(max(c.f.max() + 1, len(ids) and ids.max() + 1)))[ids]
    n0 = skin.neutral(); chin = np.argsort(np.linalg.norm(n0[:13380] - [0, -.150, .628], axis=1))[:12]; tmj = np.array([0, P.v[chin, 1].mean() + .105, P.v[chin, 2].mean() + .085]); r = P.v[chin].mean(0) - tmj; big = np.bincount(ll).argmax(); zc = np.array([p[ll == i, 2].mean() if (ll == i).any() else np.nan for i in range(ll.max() + 1)]); zz = np.sort(zc[(~np.isnan(zc)) & (np.arange(len(zc)) != big)]); g_ = np.diff(zz); m_ = len(zz) // 4; cut = zz[m_ + g_[m_:-m_].argmax()] + g_[m_:-m_].max() / 2; tgt = P.c.get('teeth_tris', 900 if P.c.get('lead') or P.c.get('talks') else 260)
    # the upper front teeth end just under the line where the lips meet
    mo = shape_delta(P, [(U + 'mouth-open', 1.)]); fr = np.nonzero((np.abs(n0[:13380, 0]) < .006) & (n0[:13380, 1] < -.140) & (np.abs(n0[:13380, 2] - .667) < .020))[0]; mv = mo[fr, 2] < mo[chin, 2].mean() * .5; line = (P.v[fr[~mv], 2].min() + P.v[fr[mv], 2].max()) / 2 if mv.any() and (~mv).any() else cut; edge = np.median([p[ll == i, 2].min() for i in range(len(zc)) if zc[i] >= cut and i != big and abs(p[ll == i, 0].mean()) < .010]); dz = float(np.clip(line - .0092 - edge, -.010, .008)); print('  teeth moved %.1f mm' % (dz * 1000)); p = p + [0, 0, dz]; zc = zc + dz; cut += dz
    lo_ = [i for i in range(len(zc)) if zc[i] < cut and i != big]; up_ = [i for i in range(len(zc)) if zc[i] >= cut and i != big and not np.isnan(zc[i])]
    for S_, sg in ((lo_, 1), (up_, -1)):      # ordinary, even edges: no eye tooth longer than its neighbours
        e = {i: (p[ll == i, 2] * sg).max() for i in S_}; q = [i for i in S_ if abs(p[ll == i, 0].mean()) < .010]; ref = np.median([e[i] for i in q])
        for i in S_: m = ll == i; b = (p[m, 2] * sg).min(); t = min(e[i], ref + (.0002 if sg > 0 else .0003)); p[m, 2] = (b + (p[m, 2] * sg - b) * (t - b) / (e[i] - b)) * sg
    fl_ = ll[f0[:, 0]]; parts = [np.isin(fl_, lo_), np.isin(fl_, up_), ~np.isin(fl_, lo_ + up_)]; V_, F_, U_, W_, B_, n_ = [], [], [], [], [], 0      # the two rows are thinned out apart from each other: they touch, and a vertex that changes sides is torn into a spike when the mouth opens
    for m, tag in zip(parts, (-1, -2, big)):
        if not m.any(): continue
        f1, i1 = fg.compact(f0[m], p)[:2]; a_, b_, c_, d_ = gm.decimate(p[i1], f1, uv[m], W[i1], int(tgt * m.sum() / len(f0))); V_.append(a_); F_.append(np.where(b_ >= 0, b_ + n_, -1)); U_.append(c_ if c_.shape[1] == 4 else np.concatenate([c_, c_[:, :1] * 0], 1)); W_.append(d_); B_.append(np.full(len(a_), tag)); n_ += len(a_)
    v2, f2, u2, W2, lab = np.vstack(V_), np.vstack(F_), np.concatenate(U_), np.vstack(W_), np.concatenate(B_); low = np.where(lab == big, smooth(cut + .001, cut - .001, v2[:, 2]), np.where(lab == -1, 1., 0.)); D = {}
    for k, a in sh.items():
        q = a[chin].mean(0); th = (r[1] * q[2] - r[2] * q[1]) / (r[1] ** 2 + r[2] ** 2); x = v2 - tmj; D[k] = np.stack([x[:, 0] * 0, x[:, 1] * (np.cos(th) - 1) - x[:, 2] * np.sin(th), x[:, 1] * np.sin(th) + x[:, 2] * (np.cos(th) - 1)], 1) * low[:, None] + np.outer(low, np.r_[0, JAW.get(k, (0, 0))]) / 1000 + np.outer(1 - low, np.r_[0, TOP.get(k, (0, 0))]) / 1000
    P.pieces.append(ex.Piece(v2, f2, ex.rect_uv(np.clip(u2, 0, 1), skin.RECT['teeth']), fg.normals(v2, f2), W2, 'skin', np.full(len(v2), .55), D, 'Head'))
def tongue(P, A, sh):
    b = mh.base(); i = mh.faces('helper-tongue'); f, ft = b.f[i], b.ft[i]; u = np.where(ft[..., None] >= 0, b.vt[np.maximum(ft, 0)], 0); r = skin.RECT['body']; c = u.reshape(-1, 2).mean(0); fi, ids = fg.compact(f, P.v)[:2]; box = np.array([.957, .325, .995, .363]); lo, hi = u.reshape(-1, 2).min(0), u.reshape(-1, 2).max(0); uv = (u - lo) / (hi - lo) * .8 + .1; R = A['BC'].shape[0]; y0, y1, x0, x1 = [int(a * R) for a in (.02, .08, .54, .60)]; A['BC'][y0:y1, x0:x1] = (.60, .30, .30); A['MOS'][y0:y1, x0:x1] = (0, .7, 0, .62); n = fg.normals(P.v, f); P.pieces.append(ex.Piece(P.v[ids], fi, uv * np.array([.05, .05]) + np.array([.545, .025]), n[ids], P.Wb[ids], 'skin', np.full(len(ids), .5), {k: d[ids] for k, d in sh.items()}, 'Head'))
def wear(P, src, look, pick=None, levels=2, low=1, tris=None, hide=True, mat='cloth', rect=(0, 0, 1, 1), obj='Body', body_col=True, hems=True, under=None, nk=1.0, trees=None, weights=None, res=None, fill=False, **k):
    "one garment: load, drape over everything worn so far, paint, reduce"
    t = time.time(); R = P.c.get('cloth_res', 2048 if P.c.get('lead') else 1024); res = res or int(round((rect[2] - rect[0]) * R)); g = gm.load(src, P.v, P.Wb, pick)
    if weights: g.W = weights(P, g.v)
    cols = ([(P.v, P.bt)] if body_col else []) + P.cols; gm.drape(g, cols, levels, **k); T(f'drape {src.split("/")[-1]}', t); L = gm.Look(g, res, P.trees + [fg.bvh(P.v, P.bt)], src); g.L = L; out = look(L) if callable(look) else gm.cloth_look(L, **look); gm.finish(g, L, out, low, tris, hems, nk)
    if fill: gm.pack(g, int(round((rect[2] - rect[0]) * R)), int(round((rect[3] - rect[1]) * R)))
    if hide: P.hide[g.dele] = True
    ht = fg.tris(g.sub.f)[0]; P.cols.append((g.hi, ht)); P.trees.append(fg.bvh(g.hi, ht)); ao = np.clip(cKDTree(g.hi).query(g.low['v'])[1], 0, None); full = np.clip(g.sub.last @ L.aov, 0, 1); q = ex.Piece(g.low['v'], g.low['f'], ex.rect_uv(g.low['uv'], rect), g.low['n'], g.low['W'], mat, full[ao], None, obj); q.g = g; P.pieces.append(q); P.atl.setdefault('_' + mat, []).append((g.img, rect)); both = 1 - L.T.mask.sum() / max(1., .5 * np.abs(fg.cross2(L.T.uv[:, 1] - L.T.uv[:, 0], L.T.uv[:, 2] - L.T.uv[:, 0])).sum() * L.T.w * L.T.h); T(f'{src.split("/")[-1]} {len(fg.tris(g.low["f"])[0])} tris, {max(0, both):.0%} of the cloth shares its square', t); return g
def cloth_atlas(P, mat, res):
    A = ex.atlas(res)
    for img, r in P.atl.get('_' + mat, []): ex.paste(A, img, r)
    P.atl[mat] = A; return A
def tidy_cuffs(P, reach=.055, size=1.0, flare=.0):
    "the end of a sleeve is sewn, it stays round: brings the last centimetres back to a smooth ring and cuts the edge straight"
    def f(v, g):
        v = v.copy(); C = g.loops.get('cuff', [])
        for s in ('l', 'r'):
            a, b = mh.joint(P.v, s + '-hand'), mh.joint(P.v, s + '-elbow'); u = unit(a - b); e1 = unit(np.cross(u, [0, 1., 0])); e2 = np.cross(u, e1); sg = np.sign(a[0]); q = v - a; t = q @ u; X, Y = q @ e1, q @ e2; near = (np.sign(v[:, 0]) == sg) & (np.hypot(X, Y) < .12); lp = [L for L in C if np.sign(v[L, 0].mean()) == sg]
            if not lp: continue
            L = max(lp, key=lambda L: np.median(t[L])); te = np.median(t[L]); z = near & (t > te - reach); m = np.concatenate([np.nonzero(z & (t > te - .035))[0]]); cx, cy = X[m].mean(), Y[m].mean(); th = np.arctan2(Y - cy, X - cx); rh = np.hypot(X - cx, Y - cy); B = lambda a_: np.stack([np.ones_like(a_), np.cos(a_), np.sin(a_), np.cos(2 * a_), np.sin(2 * a_)], 1)
            c = np.linalg.lstsq(B(th[m]), rh[m], rcond=None)[0]; tl = np.linalg.lstsq(np.concatenate([B(th[L]), np.stack([np.cos(3 * th[L]), np.sin(3 * th[L])], 1)], 1), t[L], rcond=None)[0]; tz = np.concatenate([B(th[z]), np.stack([np.cos(3 * th[z]), np.sin(3 * th[z])], 1)], 1) @ tl
            w = smooth(te - reach, te - reach * .35, t[z]); r = rh[z] * (1 - w) + (B(th[z]) @ c * size + flare * smooth(te - .03, te, t[z])) * w; tn = t[z] + (te - tz) * w; ring = np.isin(np.nonzero(z)[0], L); tn = np.where(ring, te, np.minimum(tn, te - .0015)); v[z] = a + tn[:, None] * u + (cx + r * np.cos(th[z]))[:, None] * e1 + (cy + r * np.sin(th[z]))[:, None] * e2
        return v
    return f
def repack(P, i, cover=True):
    "garment i again, its pattern pieces laid out anew: only what the layers above leave visible gets a place, so it gets more of it"
    G = [p for p in P.pieces if hasattr(p, 'g')]; p = G[i]; g = p.g; R = P.c.get('cloth_res', 2048); L = P.atl['_' + p.mat]; j = [k for k, (im, r) in enumerate(L) if im is g.img][0]; r = L[j][1]
    gm.pack(g, int(round((r[2] - r[0]) * R)), int(round((r[3] - r[1]) * R)), open_faces(P, G, i) if cover else None); L[j] = (g.img, r); p.uv = ex.rect_uv(g.low['uv'], r)
def open_faces(P, G, i):
    from mathutils import Vector
    p = G[i]; hit = np.zeros(len(p.v), bool)
    for t in [fg.bvh(q.v, fg.tris(q.f)[0]) for q in G[i + 1:] if len(q.v) > 60]:
        for j in np.nonzero(~hit)[0]: hit[j] = t.ray_cast(Vector(p.v[j] + p.n[j] * .0006), Vector(p.n[j]), P.c.get('cull_reach', .035))[0] is not None
    for _ in range(P.c.get('cull_rings', 2) + 1): o = np.zeros(len(p.v), bool); bad = ~np.where(p.f >= 0, hit[np.maximum(p.f, 0)], True).all(1); q = p.f[bad]; o[np.unique(q[q >= 0])] = True; hit &= ~o
    return ~np.where(p.f >= 0, hit[np.maximum(p.f, 0)], True).all(1)
def cull(P):
    "cloth that lies under other cloth is thrown away, except a hem's width at the edges"
    from mathutils import Vector
    G = [p for p in P.pieces if hasattr(p, 'g')]
    for i, p in enumerate(G):
        up = [fg.bvh(q.v, fg.tris(q.f)[0]) for q in G[i + 1:] if len(q.v) > 60]
        if not up: continue
        hit = np.zeros(len(p.v), bool)
        for t in up:
            for j in np.nonzero(~hit)[0]:
                r = t.ray_cast(Vector(p.v[j] + p.n[j] * .0006), Vector(p.n[j]), P.c.get('cull_reach', .035)); hit[j] = r[0] is not None
        for _ in range(P.c.get('cull_rings', 2)):
            o = np.zeros(len(p.v), bool); f = p.f; bad = ~np.where(f >= 0, hit[np.maximum(f, 0)], True).all(1); o[np.unique(f[bad])] = True; o[0] = o[0] and f[bad].min(initial=1) == 0; hit &= ~o
        k = ~np.where(p.f >= 0, hit[np.maximum(p.f, 0)], True).all(1)
        if k.all() or not k.any(): continue
        f, ids = fg.compact(p.f[k], p.v)[:2]; n0 = len(fg.tris(p.f)[0]); p.v, p.n, p.W, p.ao, p.f, p.uv = p.v[ids], p.n[ids], p.W[ids], p.ao[ids], f, p.uv[k]; print('  culled', n0, '->', len(fg.tris(p.f)[0]), flush=True)
def export(P, outdir, note=None):
    import os; os.makedirs(outdir, exist_ok=True); [print('  EMPTY', p.obj, p.mat, len(p.v)) for p in P.pieces if np.ndim(p.f) != 2 or not len(p.f)]; P.pieces = [p for p in P.pieces if np.ndim(p.f) == 2 and len(p.f)]; cull(P); mats = {}; nm = dict(skin='Head', cloth='Body', hair='Hair', cloth_a='ClothA', cloth_b='ClothB', detail='Detail')
    for m in sorted({p.mat for p in P.pieces}):
        if m not in P.atl: cloth_atlas(P, m, P.c.get('cloth_res', 2048 if P.c.get('lead') else 1024))
        b = f'T_{P.name}_{nm.get(m, m)}'
        if m == 'hair' and P.atl[m]['BC'].shape[2] == 4: pass
        ex.save_atlas(P.atl[m], outdir + '/' + b); mats[m] = dict(BC=b + '_BC.png', N=b + '_N.png', MOS=b + '_MOS.png')
        if m == 'hair': mats[m].update(cutout=True, double_sided=True)
    print('  pieces', [(p.obj, p.mat, len(fg.tris(p.f)[0])) for p in P.pieces]); ex.cache(mh.CACHE + f'/{P.name}_view.npz', P.name, P.pieces, P.B, P.M, P.atl); return ex.write(P.name, P.pieces, P.B, P.M, mats, outdir, note)
