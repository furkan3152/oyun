"""One human from settings to finished pieces: body shape, skin, eyes, clothes, hair."""
import numpy as np, glob, time
from scipy import ndimage, sparse
from scipy.spatial import cKDTree
import mh, skel, forge as fg, skin, garment as gm, export as ex
from forge import lin, srgb, lum, smooth, unit
def T(msg, t): print(f'  {msg} {time.time() - t:.0f}s', flush=True)
U = 'expression/units/caucasian/'
def both(n, w): return [(U + n.replace('@', s), w) for s in ('left', 'right')]
SHAPES = dict(
    blink=both('eye-@-closure', 1.0),
    mouth_open=[(U + 'mouth-open', .75), (U + 'mouth-part-later', .3)],
    mouth_wide=[(U + 'mouth-retraction', .75), (U + 'mouth-parling', .5), (U + 'mouth-open', .16)],
    mouth_o=[(U + 'mouth-protusion', .7), (U + 'mouth-pursing', .45), (U + 'mouth-open', .34)],
    smile=[(U + 'mouth-corner-puller', .95), (U + 'mouth-parling', .42), (U + 'mouth-part-later', .25), (U + 'mouth-elevation', .12)] + both('eye-@-slit', .32) + both('eyebrows-@-up', .12),
    sad=[(U + 'mouth-depression', .75), (U + 'mouth-compression', .3)] + both('eyebrows-@-inner-up', .95) + both('eye-@-slit', .22) + both('eyebrows-@-down', .12),
    fear=[(U + 'mouth-depression-retraction', .55), (U + 'mouth-open', .24), (U + 'mouth-parling', .3)] + both('eyebrows-@-inner-up', .9) + both('eyebrows-@-up', .45) + both('eye-@-opened-up', .85),
    brow_up=both('eyebrows-@-up', .9) + both('eyebrows-@-inner-up', .35) + both('eye-@-opened-up', .15), brow_down=both('eyebrows-@-down', 1.0) + both('eye-@-slit', .18))
def exists(p): return mh.target(p) is not None
class Person: pass
def make(name, c):
    P = Person(); P.name, P.c = name, c; t = time.time(); P.v = mh.morph(c['body'], c.get('face', {}))
    # light stylisation: a hair larger eyes and a cleaner lid line, nothing more
    P.B, P.M, P.up = skel.make(P.v); P.Wb = skel.base_weights(P.B); P.pieces = []; P.atl = {}; P.trees = []; P.cols = []; P.hide = np.zeros(len(P.v), bool); P.nm = skel.names(P.B); f = mh.base().f[mh.faces('body')]; P.bt = fg.tris(f)[0]; P.bf = f; P.eyes = [skin.eye_mesh(P.v, s) for s in (1, -1)]; T(f'{name} body {P.v[mh.group("body")][:, 2].max() - P.v[mh.group("body")][:, 2].min():.3f} m', t); return P
def bone(P, n, k): W = np.zeros((k, len(P.nm))); W[:, P.nm.index(n)] = 1; return W
def shape_delta(P, spec, names=None):
    d = np.zeros_like(P.v)
    for n, w in spec:
        if exists(n): d += mh.delta(n, w)
        else: print('    no unit', n)
    return d * P.c.get('shape_k', 1.0) * (P.v[mh.group('body')][:, 2].max() - mh.joint(P.v, 'neck')[2]) / .26
def shapes(P):
    if not P.c.get('lead'): return {}
    out = {}
    for k, spec in SHAPES.items():
        d = shape_delta(P, spec)
        # lids slide on the eyeball instead of cutting through it
        for (_, _, _, ce, R, _), sg in zip(P.eyes, (1, -1)):
            q = P.v + d; r = q - ce; l = np.linalg.norm(r, axis=1); near = (np.linalg.norm(P.v - ce, axis=1) < R * 1.45) & (r[:, 1] < R * .1); lim = R * (1.055 if k == 'blink' else 1.03) + .0007; fix = near & (l < lim) & (np.linalg.norm(d, axis=1) > 2e-5); d[fix] = ce + r[fix] / l[fix, None] * lim - P.v[fix]
        out[k] = d
    return out
def brow_alpha(P, style):
    "the CC0 brow strip laid on the neutral head -> dense points with opacity"
    c = mh.clo(skin.S + f'eyebrows/{style}/{style}.mhclo'); p = mh.fit(c, skin.neutral()); uv = np.where(c.ft[..., None] >= 0, c.vt[np.maximum(c.ft, 0)], 0); s = fg.subdivide(c.f, len(p), uv, 5); im = fg.load(skin.S + f'eyebrows/{style}/{style}.png')[..., 3]; h, w = im.shape; V = s.S @ p; q = V[s.f]; pts = [q.mean(1), (q[:, 0] + q[:, 1]) / 2, (q[:, 0] + q[:, 3]) / 2, q[:, 0]]; us = [s.uv.mean(1), (s.uv[:, 0] + s.uv[:, 1]) / 2, (s.uv[:, 0] + s.uv[:, 3]) / 2, s.uv[:, 0]]; u = np.vstack(us); return np.vstack(pts), ndimage.map_coordinates(im, [u[:, 1] * h, u[:, 0] * w], order=1)
def skin_pieces(P, res, paint=None):
    "paint = folder of an earlier export: take its skin atlas instead of painting again"
    t = time.time(); c = P.c; b = mh.base(); f, ft, isl = skin.head_faces(); vis = ~P.hide[f].all(1) | (f < 0).all(1); reg = np.where(isl == 0, 0, np.where((isl == 4) | (isl == 7), 1, 2)); u = np.where(ft[..., None] >= 0, b.vt[np.maximum(ft, 0)], 0); N0 = fg.normals(P.v, f); P0 = skin.neutral(); s = fg.subdivide(f, len(P.v), u, 1); hv = s.S @ P.v; hn = fg.normals(hv, s.f); used = np.unique(f[vis]); trees = P.trees + [fg.bvh(P.v, P.bt)] + [fg.bvh(e[0], fg.tris(e[1])[0]) for e in P.eyes]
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
            src = fg.load(glob.glob(skin.S + 'skins/' + c['skin'] + '/*diffuse.png')[0], w, h, skin.HEADB)[..., :3]; q = ndimage.gaussian_filter(src, (2 * k, 2 * k, 0)); rd = (q[..., 0] - q[..., 1]) / np.maximum(q[..., 0], .05); zone = skin.blob(p0, (0, -.155, .6675), (.0265, .03, .0135), e=5); base = np.median(rd[skin.blob(p0, (.045, -.13, .69), (.01, .03, .01)) > .5]); lo = c.get('lip_t', (.045, .16)); g['lip'] = np.clip(smooth(lo[0], lo[1], rd - base) * smooth(.15, .5, zone), 0, 1); g['lip'] = ndimage.gaussian_filter(g['lip'].astype('f'), 2.2 * k); g['mouth'] = np.full((h, w), 1., 'f')
            bp, ba = brow_alpha(P, c['brow']); fm = tx.mask & (p0[..., 2] > .725) & (p0[..., 2] < .775) & (p0[..., 1] < -.09); e = np.zeros((h, w), 'f'); dd, ii = cKDTree(bp).query(p0[fm], distance_upper_bound=.012); q = np.where(np.isfinite(dd), ba[np.minimum(ii, len(ba) - 1)], 0) * smooth(.012, .008, np.where(np.isfinite(dd), dd, 1)); e[fm] = q; g['brow'] = e; col, hgt, smo = skin.paint_head(p0, c, res, g)
        else:
            src = fg.load(glob.glob(skin.S + 'skins/' + c['skin'] + '/*diffuse.png')[0], w, h, box)[..., :3]; full = fg.load(glob.glob(skin.S + 'skins/' + c['skin'] + '/*diffuse.png')[0], 512, 512, skin.HEADB)[..., :3]; q = ndimage.gaussian_filter(src, (3 * k, 3 * k, 0)) * .6 + src * .4 if r == 1 else ndimage.gaussian_filter(src, (3 * k, 3 * k, 0)); target = lin(np.array(c['tone'])); col = lin(q) * (target / lin(skin.mean_tone(full))); L = lum(col)[..., None]; col = L + (col - L) * c.get('sat', .95)
            if r == 1: kn = np.clip((lum(q)[..., None] < np.median(lum(q))) * 1., 0, 1); col = col * (1 + np.array([.035, -.03, -.03]) * g['n1'][..., None])
            if r == 2: inner = isl_mask(tx, isl[m], (1, 3, 6)); col = np.where(inner[..., None], lin(np.array([.50, .24, .22])) * (.5 + .5 * g['ao'][..., None]), col)
            col = np.clip(col * (.72 + .28 * g['ao'][..., None]), 0, 1); y = lum(src); hgt = (ndimage.gaussian_filter(y, .8) - ndimage.gaussian_filter(y, 6 * k)) * .0016; smo = np.full((h, w), .36) + .03 * g['n2']
        low = (P.v, f[m], lu[m], N0); tn = fg.blend_n(fg.bake_normal(low, N), fg.height_normal(hgt, tx.scale(hv))); ex.paste(A, dict(BC=srgb(col), N=tn, MOS=np.stack([np.zeros((h, w)), g['ao'], np.zeros((h, w)), smo], -1)), rect)
    T('skin painted', t); pass
    for face in (True, False):      # the face keeps every loop and carries the shapes; hands and other skin are thinned out
        m = vis & ((isl == 0) | (isl == 1) | (isl == 3) | (isl == 6) if face else (isl == 2) | (isl == 4) | (isl == 7) | (isl == 5) | (isl == 8))
        if not m.any(): continue
        fi, ids = fg.compact(f[m], P.v)[:2]; v_, uv_, W_, n_, a_ = P.v[ids], atl_uv[m], P.Wb[ids], N0[ids], ao[ids]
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
    teeth(P, A, res, sh); tongue(P, A, sh); lash_piece(P, sh); P.atl['skin'] = A; T('skin done', t)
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
    img = fg.load(skin.S + 'teeth/teeth_base/teeth.png', int(round((skin.RECT['teeth'][2] - skin.RECT['teeth'][0]) * res)))[..., :3]; l = lin(img); gum = smooth(.10, .25, (img[..., 0] - img[..., 1])); white = np.array(P.c.get('teeth', (.80, .76, .68))); y = lum(l); tc = lin(white) * np.clip(y / np.median(y[(gum < .3) & (y > .2)]), .35, 1.15)[..., None]; gc = lin(np.array([.62, .33, .31])) * np.clip(y / np.median(y[gum > .7]), .5, 1.4)[..., None]; col = tc * (1 - gum[..., None]) + gc * gum[..., None]; h, w_ = y.shape; ex.paste(A, dict(BC=srgb(col), N=np.tile(np.array([0, 0, 1.]), (h, w_, 1)), MOS=np.stack([y * 0, y * 0 + .75, y * 0, np.full_like(y, .78)], -1)), skin.RECT['teeth'])
    d = {k: np.einsum('ij,ijk->ik', c.w, a[c.i]) for k, a in sh.items()}; tgt = P.c.get('teeth_tris', 800 if P.c.get('lead') else 260); v2, f2, u2, W2 = gm.decimate(p, c.f, uv, W, tgt); dd, ii = cKDTree(p).query(v2, k=3); ww = 1 / (dd + 1e-5) ** 2; ww /= ww.sum(1, keepdims=True); P.pieces.append(ex.Piece(v2, f2, ex.rect_uv(np.clip(u2, 0, 1), skin.RECT['teeth']), fg.normals(v2, f2), W2, 'skin', np.full(len(v2), .55), {k: np.einsum('ij,ijk->ik', ww, a[ii]) for k, a in d.items()}, 'Head'))
def tongue(P, A, sh):
    b = mh.base(); i = mh.faces('helper-tongue'); f, ft = b.f[i], b.ft[i]; u = np.where(ft[..., None] >= 0, b.vt[np.maximum(ft, 0)], 0); r = skin.RECT['body']; c = u.reshape(-1, 2).mean(0); fi, ids = fg.compact(f, P.v)[:2]; box = np.array([.957, .325, .995, .363]); lo, hi = u.reshape(-1, 2).min(0), u.reshape(-1, 2).max(0); uv = (u - lo) / (hi - lo) * .8 + .1; R = A['BC'].shape[0]; y0, y1, x0, x1 = [int(a * R) for a in (.02, .08, .54, .60)]; A['BC'][y0:y1, x0:x1] = (.60, .30, .30); A['MOS'][y0:y1, x0:x1] = (0, .7, 0, .62); n = fg.normals(P.v, f); P.pieces.append(ex.Piece(P.v[ids], fi, uv * np.array([.05, .05]) + np.array([.545, .025]), n[ids], P.Wb[ids], 'skin', np.full(len(ids), .5), {k: d[ids] for k, d in sh.items()}, 'Head'))
def wear(P, src, look, pick=None, levels=2, low=1, tris=None, hide=True, mat='cloth', rect=(0, 0, 1, 1), obj='Body', body_col=True, hems=True, under=None, nk=1.0, trees=None, weights=None, res=None, **k):
    "one garment: load, drape over everything worn so far, paint, reduce"
    t = time.time(); R = P.c.get('cloth_res', 2048 if P.c.get('lead') else 1024); res = res or int(round((rect[2] - rect[0]) * R)); g = gm.load(src, P.v, P.Wb, pick)
    if weights: g.W = weights(P, g.v)
    cols = ([(P.v, P.bt)] if body_col else []) + P.cols; gm.drape(g, cols, levels, **k); T(f'drape {src.split("/")[-1]}', t); L = gm.Look(g, res, P.trees + [fg.bvh(P.v, P.bt)], src); g.L = L; out = look(L) if callable(look) else gm.cloth_look(L, **look); gm.finish(g, L, out, low, tris, hems, nk)
    if hide: P.hide[g.dele] = True
    ht = fg.tris(g.sub.f)[0]; P.cols.append((g.hi, ht)); P.trees.append(fg.bvh(g.hi, ht)); ao = np.clip(cKDTree(g.hi).query(g.low['v'])[1], 0, None); full = np.clip(g.sub.last @ L.aov, 0, 1); q = ex.Piece(g.low['v'], g.low['f'], ex.rect_uv(g.low['uv'], rect), g.low['n'], g.low['W'], mat, full[ao], None, obj); q.g = g; P.pieces.append(q); P.atl.setdefault('_' + mat, []).append((g.img, rect)); T(f'{src.split("/")[-1]} {len(fg.tris(g.low["f"])[0])} tris', t); return g
def cloth_atlas(P, mat, res):
    A = ex.atlas(res)
    for img, r in P.atl.get('_' + mat, []): ex.paste(A, img, r)
    P.atl[mat] = A; return A
def export(P, outdir, note=None):
    import os; os.makedirs(outdir, exist_ok=True); mats = {}; nm = dict(skin='Head', cloth='Body', hair='Hair', cloth_a='ClothA', cloth_b='ClothB', detail='Detail')
    for m in sorted({p.mat for p in P.pieces}):
        if m not in P.atl: cloth_atlas(P, m, P.c.get('cloth_res', 2048 if P.c.get('lead') else 1024))
        b = f'T_{P.name}_{nm.get(m, m)}'
        if m == 'hair' and P.atl[m]['BC'].shape[2] == 4: pass
        ex.save_atlas(P.atl[m], outdir + '/' + b); mats[m] = dict(BC=b + '_BC.png', N=b + '_N.png', MOS=b + '_MOS.png')
        if m == 'hair': mats[m].update(cutout=True, double_sided=True)
    print('  pieces', [(p.obj, p.mat, len(fg.tris(p.f)[0])) for p in P.pieces]); ex.cache(mh.CACHE + f'/{P.name}_view.npz', P.name, P.pieces, P.B, P.M, P.atl); return ex.write(P.name, P.pieces, P.B, P.M, mats, outdir, note)
