"""The second pair of hands for the night for two, and what can happen to four hands.
python duo_fp.py zoe [res]        -> Zoe_FP/Zoe_FP.fbx: her jacket sleeves and hands at first person quality, same bones and same origin (the eye) as Danny_FP; no phone, no clips (the arms are posed by the player's code)
python duo_fp.py states [who]     -> T_<who>_FP_Hands_<state>_BC / _N / _MOS.png next to the clean ones: cut, plaster, plaster_dirty, gloves, gloves_spot
python duo_fp.py bodies              -> T_<who>_Head_<marks>_BC.jpg next to the skin of the bodies: the same hands and one yellow stitch at the mouth, as the other one sees them
python duo_fp.py look / worn / seen out.png     pictures: all states, hand with sleeve, marks on the bodies"""
import sys, os, json, time, numpy as np
from paths import OUT
HANDS = OUT + '/{0}_FP/T_{0}_FP_Hands'
STATES = ('cut', 'plaster', 'plaster_dirty', 'gloves', 'gloves_spot')
unit = lambda v: np.asarray(v, float) / (np.linalg.norm(v) + 1e-12)
smooth = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((np.asarray(x, float) - a) / (b - a), 0, 1))
KNIT = (.150, .150, .158)
def knit(P, coat, seg=48):
    "her jacket ends in a ribbed knit band that sits on the wrist; the crumpled end the simulation left is taken away"
    import mh, forge as fg, workwear as ww, export as ex; th = np.linspace(0, 2 * np.pi, seg + 1); B = lambda a, n: np.stack([np.ones_like(a)] + [g(k * a) for k in range(1, n + 1) for g in (np.cos, np.sin)], -1); out = []; keep = np.ones(len(coat.f), bool); sw = ww.cuff_uv((.86, 0, 1, 1), True, True)
    for s, sg in (('l', 1), ('r', -1)):
        a = mh.joint(P.v, s + '-hand'); u = unit(a - mh.joint(P.v, s + '-elbow')); e1 = unit(np.cross(u, [0, 1., 0])); e2 = np.cross(u, e1)
        def loc(v): q = v - a; t, x, y = q @ u, q @ e1, q @ e2; return t, x, y, (np.sign(v[:, 0]) == sg) & (np.hypot(x, y) < .13) & (t > -.24) & (t < .12)
        def fit(v, lo, hi, n, sel=True): t, x, y, m = loc(v); m = m & (t > lo) & (t < hi) & sel; cx, cy = (x[m].min() + x[m].max()) / 2, (y[m].min() + y[m].max()) / 2; return np.array([cx, cy]), B(th, n) @ np.linalg.lstsq(B(np.arctan2(y[m] - cy, x[m] - cx), n), np.hypot(x[m] - cx, y[m] - cy), rcond=None)[0], m
        t, _, _, m = loc(coat.v); te = np.quantile(t[m], .985); cut = te - .066; te -= .007; c0, r0, m0 = fit(coat.v, cut - .022, cut, 5); sk = np.arange(len(P.v)) < 13380; c1, r1, _ = fit(P.v, te - .035, te + .004, 3, sk); r1 = r1 + .0012; W0 = coat.W[m0].mean(0); W0 /= W0.sum(); ts, _, _, ms = loc(P.v); ms &= sk
        q_ = coat.v - a; x, y = q_ @ e1 - c0[0], q_ @ e2 - c0[1]; r = np.hypot(x, y); lim = np.interp(np.arctan2(y, x) % (2 * np.pi), th, r0) + .0008; k = m * smooth(cut - .050, cut - .024, t); d_ = np.minimum(lim - r, 0) * k; coat.v += ((x / r * d_)[:, None] * e1 + (y / r * d_)[:, None] * e2)      # the sewn edge lies under the band
        # (along the arm, 0 = the sleeve's own width .. 1 = the wrist's, offset, place on the strip of knit)
        L = [(cut - .021, 0, -.006, .001), (cut - .0225, 0, .0034, .003), (cut - .012, .01, .0052, .006), (cut - .003, .08, .0036, .009), (cut + .005, .42, .0030, .012), (cut + .012, .78, .0050, .015), (cut + .022, .97, .0062, .019), (te - .026, 1, .0066, .024), (te - .010, 1, .0070, .030), (te - .003, 1, .0068, .033), (te, 1, .0050, .035), (te - .002, 1, .0030, .037), (te - .014, 1, .0018, .042), (te - .030, 1, .0014, .050)]
        v = np.concatenate([a + q * u + ((c0 + (c1 - c0) * k)[0] + (r0 + (r1 - r0) * k + o) * np.cos(th))[:, None] * e1 + ((c0 + (c1 - c0) * k)[1] + (r0 + (r1 - r0) * k + o) * np.sin(th))[:, None] * e2 for q, k, o, _ in L]); n, w = len(L), seg + 1; i = np.arange(n * w).reshape(n, w); f = np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1).reshape(-1, 4); f = f if np.cross(v[f[3 * seg, 1]] - v[f[3 * seg, 0]], v[f[3 * seg, 3]] - v[f[3 * seg, 0]]) @ (v[f[3 * seg, 0]] - a - L[3][0] * u) > 0 else f[:, ::-1]
        nn = fg.normals(v, f).reshape(n, w, 3); nn[:, 0] = nn[:, -1] = np.stack([unit(q) for q in nn[:, 0] + nn[:, -1]]); uv = np.stack([sw(th / (2 * np.pi), np.full(w, q[3])) for q in L]).reshape(-1, 2); Wr = []
        for q, k, _, _ in L: z = P.Wb[ms & (np.abs(ts - q) < .014)].mean(0); z = z / z.sum(); Wr.append(W0 * (1 - .6 * k) + z * .6 * k)
        out.append(ex.Piece(v, f, uv[f], nn.reshape(-1, 3), np.repeat(Wr, w, 0), coat.mat, np.repeat([.3, .7, .9, .7, .85, 1, 1, 1, 1, 1, .8, .5, .3, .2], w), None, 'Arms')); keep &= ~np.where(coat.f >= 0, (m & (t > cut))[np.maximum(coat.f, 0)], False).any(1)
    f, ids = fg.compact(coat.f[keep], coat.v)[:2]; coat.v, coat.n, coat.W, coat.ao, coat.f, coat.uv = coat.v[ids], coat.n[ids], coat.W[ids], coat.ao[ids], f, coat.uv[keep]; return out
def zoe_arms(res):
    "as fp.arms does it for him: sleeves of the simulated jacket, hands one step finer than on the body"
    import fp, person as ps, cast, skin, workwear as ww, export as ex, garment as gm, mh, forge as fg
    class Stop(Exception): pass
    wear, box = ps.wear, {}
    def hook(P, src, look, pick=None, levels=2, low=1, tris=None, **k):
        box['P'] = P; box['n'] = box.get('n', 0) + 1
        if box['n'] != 3: return wear(P, src, look, pick, levels, low, tris, **k)
        k['rect'] = (0, 0, 1, 1); k['res'] = res; wear(P, src, look, pick, levels, low, None, **k); raise Stop
    ps.wear = hook
    try: cast.zoe(res)
    except Stop: pass
    ps.wear = wear; P = box['P']; nm = P.nm; parts = ('UpperArm', 'LowerArm', 'Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Little'); ai = [[i for i, n in enumerate(nm) if n.startswith(s) and any(b in n for b in parts)] for s in ('Left', 'Right')]; coat = P.pieces[-1]
    w_ = lambda p: np.maximum(p.W[:, ai[0]].sum(1), p.W[:, ai[1]].sum(1)); k = np.where(coat.f >= 0, w_(coat)[np.maximum(coat.f, 0)] > .55, True).all(1); g = coat.g; gm.pack(g, int(round(.86 * res)), res, k); coat.uv = ex.rect_uv(g.low['uv'], (0, 0, .86, 1)); P.pieces = []; P.atl = dict(_cloth=[(g.img, (0, 0, .86, 1)), (ww.cuff_sheet(int(round(.14 * res)), res, KNIT, KNIT, True), (.86, 0, 1, 1))])
    f, ids = fg.compact(coat.f[k], coat.v)[:2]; sl = ex.Piece(coat.v[ids], f, coat.uv[k], coat.n[ids], coat.W[ids], coat.mat, coat.ao[ids], None, 'Arms'); d = np.full(len(P.v), 9.)
    for s in ('l', 'r'): a, b = mh.joint(P.v, s + '-hand'), mh.joint(P.v, s + '-elbow'); u = unit(b - a); t = (P.v - a) @ u; r = np.linalg.norm(P.v - a - t[:, None] * u, axis=1); d = np.minimum(d, np.where(r < .14, t, 9))
    P.hide = d > .080; keep = dict(skin.RECT); skin.RECT.update(hands=(0, .5, 1, 1), body=(0, 0, .1, .1), head=(.2, 0, .3, .1)); P.c['hand_tris'] = 10 ** 6; P.trees = [fg.bvh(coat.v, fg.tris(coat.f)[0])]; ps.skin_pieces(P, res); skin.RECT.update(keep)
    def cut(p): q = p.f; k = (w_(p)[np.maximum(q, 0)] > .55).all(1); fi, ids = fg.compact(q[k], p.v)[:2]; return ex.Piece(p.v[ids], fi, p.uv[k], p.n[ids], p.W[ids], p.mat, p.ao[ids], None, 'Arms')
    sk = max([cut(p) for p in P.pieces if p.obj == 'Body' and p.mat == 'skin'], key=lambda p: len(p.f)); sb = fg.subdivide(sk.f, len(sk.v), sk.uv, 1); v = sb.S @ sk.v; W = sb.S @ sk.W; v2, f2, u2, W2 = gm.decimate(v, sb.f, sb.uv, W, 11000, None); from scipy.spatial import cKDTree
    n = fg.normals(v, sb.f); i = cKDTree(v).query(v2)[1]; hand = ex.Piece(v2, f2, u2 * [1, 2] - [0, 1], n[i], W2, 'skin', (sb.S @ sk.ao)[i], None, 'Arms'); A = {k: a[a.shape[0] // 2:] for k, a in P.atl['skin'].items()}; ps.cloth_atlas(P, 'cloth', res); return P, [hand, sl] + knit(P, sl), dict(skin=A, cloth=P.atl['cloth'])
def zoe(res=2048):
    import bpy, view, export as ex, anims, skel
    t0 = time.time(); view.reset(); P, pcs, atl = zoe_arms(res); I = {n: np.eye(4) for n in P.M}
    for p in pcs: p.v, p.n = skel.apply(P.B, P.M, ex.top4(p.W), p.v, p.n)
    EYE = (np.array(P.B['LeftUpperArm'][1]) + np.array(P.B['RightUpperArm'][1])) / 2 + np.array([0, -.060, .215]) - 0; out = OUT + '/Zoe_FP'; os.makedirs(out, exist_ok=True); mats = {}
    for m, k in (('skin', 'Hands'), ('cloth', 'Sleeves')): b = f'T_Zoe_FP_{k}'; ex.save_atlas(atl[m], f'{out}/{b}'); mats[m] = dict(BC=b + '_BC.png', N=b + '_N.png', MOS=b + '_MOS.png')
    for p in pcs: p.v = p.v - EYE
    B0 = {n: (a, h - EYE, t - EYE) for n, (a, h, t) in P.B.items()}; arm = anims.rig(ex.skel.export_bones(B0)); o, t, _ = ex.mesh_object('Zoe_FP', 'Arms', pcs, B0, I, arm); ex.fbx(out + '/Zoe_FP.fbx', [arm, o], False)
    json.dump(dict(fbx='Zoe_FP/Zoe_FP.fbx', fps=30, scale=1.0, note='origin = eye, bones and names as in Danny_FP; the held phone is the one of Danny_FP', tris={o.name: t}, meshes={o.name: [m.name for m in o.data.materials]}, materials=mats, clips={}), open(out + '/Zoe_FP.json', 'w'), indent=1); print('done Zoe_FP', t, round(time.time() - t0), 's')
if __name__ == '__main__' and sys.argv[1] == 'zoe': zoe(int(sys.argv[2]) if len(sys.argv) > 2 else 2048)
# ---------------------------------------------------------------- what happens to hands
def mq():
    sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'chars_mannequins')); import mq as m, paint; return m, paint
def load(who):
    "the exported arms: skin faces, and for every vertex its place on its own hand: side, a = along the fingers from the wrist, b = towards the thumb, n = out of the palm"
    import bpy; m, _ = mq(); m.reset(); bpy.ops.import_scene.fbx(filepath=OUT + f'/{who}_FP/{who}_FP.fbx', automatic_bone_orientation=False, use_anim=False); arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); o = next(o for o in bpy.data.objects if o.type == 'MESH' and 'Arms' in o.name); o.data = o.data.copy()
    si = [i for i, q in enumerate(o.data.materials) if q.name.split('.')[0].endswith('skin')][0]; import bmesh; bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index != si], context='FACES'); bm.to_mesh(o.data); bm.free(); M = np.array(o.matrix_world); V = m.verts(o.data) @ M[:3, :3].T + M[:3, 3]; o.matrix_world = __import__('mathutils').Matrix.Identity(4); o.parent = None; m.set_verts(o.data, V)
    A = np.array(arm.matrix_world); hd = {b.name: A[:3, :3] @ np.array(b.head_local) + A[:3, 3] for b in arm.data.bones}; return m, o, V, hd
def frame(P, hd):
    s = np.where(P[:, 0] > 0, 1., -1.); wr = np.where((s > 0)[:, None], hd['LeftHand'], hd['RightHand']); mid = np.where((s > 0)[:, None], hd['LeftMiddleProximal'], hd['RightMiddleProximal']); f = mid - wr; L = np.linalg.norm(f, axis=1, keepdims=True); f /= L; k = L[:, 0] / .098      # everything below in metres of a hand whose middle knuckle is .098 from the wrist
    up = np.tile([0, 0, 1.], (len(P), 1)); b = np.cross(up, f) * s[:, None]; b *= np.sign((b * [0, -1, 0]).sum(1))[:, None]; n = np.cross(f, b); n *= np.sign((n * [0, 0, -1]).sum(1))[:, None]; q = P - wr; return s, (q * f).sum(1) / k, (q * b).sum(1) / k, (q * n).sum(1) / k, n, f, b, k
def paint_state(T, state, seed=3):
    "T: dict of texel values (col srgb, sm, h metres, P, N) and hand coordinates; paints in place"
    m, pt = mq(); s, a, b, d, n, f, bb, k = T['F']; N, P = T['N'], T['P']; nz = pt.Noise(seed); fb = lambda x, fr, o=3: nz.fbm(P + x, fr, o); face = (N * n).sum(1); palm = smooth(-.15, .30, face); right = s < 0; hexc = m.hexc
    def lay(c, w, sm=None): w = np.clip(w, 0, 1)[:, None]; T['col'][:] = T['col'] * (1 - w) + np.asarray(c) * w; T['sm'][:] = T['sm'] if sm is None else T['sm'] * (1 - w[:, 0]) + sm * w[:, 0]
    # the crank opened the right palm: from under the forefinger to the heel below the little finger
    A_, B_ = np.array([.078, .036]), np.array([.052, -.034]); e = B_ - A_; L = np.linalg.norm(e); e /= L; g = np.array([-e[1], e[0]]); u = (a - A_[0]) * e[0] + (b - A_[1]) * e[1]; v = (a - A_[0]) * g[0] + (b - A_[1]) * g[1] - .0035 * np.sin(np.pi * np.clip(u / L, 0, 1)) + .0010 * (fb(7, 180, 2) - .5) * 2; end = smooth(-.001, .006, u) * smooth(L + .001, L - .006, u); on = palm * right * (d > -.02)
    def wound(fresh=1.):
        w = .0013 * end + 1e-5; red = smooth(.0135, .001, np.abs(v) + .009 * (fb(1, 70) - .35)) * smooth(-.014, .004, u) * smooth(L + .014, L - .004, u); lay(T['col'] * [1.04, .72, .68], red * on * .75); st = smooth(.0052, .0012, np.abs(v) + .0052 * (fb(2, 120) - .42) * 2) * end; lay(hexc('#8a1a14'), st * on * .80 * fresh, .52)
        run = smooth(.0024, .0006, np.abs(v)) * end; lay(hexc('#6c0f0c'), run * on * .95, .66); core = smooth(w, w * .4, np.abs(v)) * end * on; lay(hexc('#30070a'), core, .72); T['h'] += on * end * (.00055 * np.exp(-((np.abs(v) - .0024) / .0012) ** 2) - .0011 * np.exp(-(v / .0010) ** 2))
        cr = smooth(.62, .74, fb(9, 260, 3)) * smooth(.034, .006, np.abs(v)) * smooth(-.02, .01, u) * smooth(L + .02, L - .01, u); lay(hexc('#7c1812'), cr * on * .55 * fresh, .4)      # what dried in the lines of the hand
    if state == 'cut': wound()
    if state.startswith('plaster'):
        dirty = state.endswith('dirty'); wound(.45); W, ln = .0105, L / 2 + .019; x, y = u - L / 2, v; r = .0085; qx, qy = np.maximum(np.abs(x) - ln + r, 0), np.maximum(np.abs(y) - W + r, 0); sd = r - np.hypot(qx, qy) + np.where((qx == 0) & (qy == 0), np.minimum(ln - r - np.abs(x), W - r - np.abs(y)).clip(0), 0); q = right * smooth(-.55, -.25, face) * (d > -.035) * (1 - smooth(.05, .25, T['thumb'])); w = smooth(-.0003, .0004, sd) * q
        lay(T['col'] * .72, smooth(-.0035, 0, sd) * q * (1 - w) * (.75 if dirty else .45)); weave = .5 + .25 * np.sin(x * 2 * np.pi / .0011) + .25 * np.sin(y * 2 * np.pi / .0011); c = hexc('#c79f80')[None] * (.93 + .10 * weave + .10 * (fb(3, 60) - .5))[:, None]; lay(c, w, .22); hole = smooth(.00055, .0003, np.hypot((x + .00225) % .0045 - .00225, (y + .00225) % .0045 - .00225)) * smooth(.012, .0125, np.abs(x)); lay(hexc('#7c5a45'), hole * w * .75)
        pad = smooth(.0118, .0100, np.abs(x)) * smooth(.0086, .0070, np.abs(y)); T['h'] += w * (.0005 + .0008 * pad + .00005 * weave) - w * hole * .0003; lay(c * 1.05, pad * w * .5)
        if dirty: seep = smooth(.011, .002, np.hypot(x * .55, y) + .006 * (fb(4, 110) - .5) * 2) * w; lay(hexc('#7d2a1c'), seep * .72); gr = smooth(.40, .75, fb(5, 45, 4)) * w; lay(hexc('#4d4136'), gr * .55); lay(hexc('#3a3029'), smooth(.0022, .0002, sd) * w * .75 * (.5 + .5 * fb(6, 150)), .12); lay(hexc('#574a3c'), smooth(.45, .8, fb(8, 32, 4)) * (1 - w) * palm * .35)
    if state.startswith('gloves'):
        we = .5 + .5 * np.sin((a * k + fb(1, 30) * .001) * 2 * np.pi / .00085) * np.sin(b * k * 2 * np.pi / .00085); fold = fb(11, 38, 4) - .5; c = hexc('#e2ddd0')[None] * (.90 + .07 * we + .16 * fold)[:, None] * T['ao'][:, None]; lay(c, np.ones(len(a)), .14); T['h'][:] = .00008 * we + .0009 * fold; T['flat'] = .30
        back = smooth(.1, .5, -face)
        for bk in (-.017, .001, .019):       # three raised seams on the back, as on every parade glove
            l = b - bk * (1 + .35 * smooth(.02, .09, a)); q = back * smooth(.018, .026, a) * smooth(.090, .082, a); T['h'] += .0008 * np.exp(-(l / .0010) ** 2) * q; lay(hexc('#8d877a'), .42 * np.exp(-((np.abs(l) - .0017) / .0006) ** 2) * q)
        side = np.exp(-(face / .11) ** 2) * smooth(.082, .098, a); T['h'] += .0004 * side; lay(hexc('#9b9484'), side * .35); tip = smooth(.135, .185, a) * palm; lay(hexc('#8f8674'), tip * .22 * (.5 + fb(12, 60))); lay(hexc('#8f8674'), palm * smooth(.45, .8, fb(13, 26, 3)) * .20)
        if state.endswith('spot'): r = np.hypot((u - L * .42) * .8, v) + .0065 * (fb(14, 95, 4) - .5) * 2; w = smooth(.0120, .0060, r) * on; lay(hexc('#a51d17'), w * .92, .20); lay(hexc('#6f0f0d'), smooth(.0062, .0015, r) * on * .7); lay(hexc('#b5473c'), smooth(.0145, .0118, r) * (1 - w) * on * .55)
def states(who, only=STATES, size=2048):
    from PIL import Image; m, o, V, hd = load(who); R = m.Raster(o.data, size, pad=2.); P = R.attr(V).astype(float); N = R.attr(m.vnormals(o.data)); N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9; F = frame(P, hd); gi = {g.index for g in o.vertex_groups if 'ThumbIntermediate' in g.name or 'ThumbDistal' in g.name}; TH = R.attr(np.array([sum(g.weight for g in q.groups if g.group in gi) for q in o.data.vertices])); base = HANDS.format(who)
    def rd(x): im = Image.open(f'{base}_{x}.png').convert('RGBA' if x == 'MOS' else 'RGB').resize((size, size), Image.BICUBIC); return np.asarray(im, np.float32)[::-1] / 255
    BC, Nn, MOS = rd('BC'), rd('N'), rd('MOS'); half = lambda im, w: np.asarray(im).reshape(w // 2, size // (w // 2), w, size // w, -1).mean((1, 3))
    for st in only:
        T = dict(col=BC[R.mask].astype(float).copy(), sm=MOS[R.mask][:, 3].astype(float).copy(), ao=.55 + .45 * MOS[R.mask][:, 1], thumb=TH, h=np.zeros(len(P)), P=P, N=N, F=F, flat=1.); paint_state(T, st); im = R.dilate(R.image(T['col'])); m.save_jpg(f'{base}_{st}_BC.jpg', half(im, 2048), 90); x = MOS.copy(); x[R.mask, 3] = T['sm']; x[..., 3] = R.dilate(x[..., 3:4])[..., 0]; m.save_png(f'{base}_{st}_MOS.png', half(x, 1024))
        q = R.normal_from_height(T['h']) * 2 - 1; q[..., 1] *= 1.; a = Nn * 2 - 1; z = np.stack([a[..., 0] * T['flat'] + q[..., 0], a[..., 1] * T['flat'] + q[..., 1], np.maximum(a[..., 2], .05) * q[..., 2]], -1); z /= np.linalg.norm(z, axis=-1, keepdims=True); m.save_png(f'{base}_{st}_N.png', half(z, 1024) * .5 + .5); print('state', who, st)
def look(out, who=('Danny', 'Zoe')):
    import quick; m, _ = mq(); from PIL import Image; ims = []
    for w in who:
        mm, o, V, hd = load(w); tl, tv, _ = m.tri_data(o.data); uv = m.get_uv(o.data)[tl]; b = HANDS.format(w)
        for st in ('',) + STATES:
            for up in (-1, 1):
                t = [b + (f'_{st}_BC.jpg' if st else '_BC.png'), b + (f'_{st}_N.png' if st else '_N.png'), b + (f'_{st}_MOS.png' if st else '_MOS.png')]; c = hd['RightHand'] * .35 + hd['RightMiddleProximal'] * .65; p = f'{out[:-4]}_{len(ims)}.png'; quick.draw(p, [dict(V=V, T=tv, N=m.vnormals(o.data), uv=uv, tex=t)], c + np.array([0, -.10, .42 * up]), c, 32, (400, 340), key=(-.8, -1., up * 1.4), rim=(1.2, .8, up * .6), bg=(.2, .2, .2)); ims.append(p)
    quick.sheet(ims, out, 6); [os.remove(p) for p in ims]
def worn(out, who=('Danny', 'Zoe')):
    "hand and sleeve together: is the wrist closed from every side"
    import bpy, quick; m, _ = mq(); ims = []
    for w in who:
        mm, o, V, hd = load(w); b = HANDS.format(w); parts = [(V, o.data, [b + '_BC.png', b + '_N.png', b + '_MOS.png'])]; q = next(x for x in bpy.data.objects if x.type == 'ARMATURE'); bpy.ops.import_scene.fbx(filepath=OUT + f'/{w}_FP/{w}_FP.fbx', automatic_bone_orientation=False, use_anim=False); z = [x for x in bpy.data.objects if x.type == 'MESH' and 'Arms' in x.name and x is not o][-1]; me = z.data; si = [i for i, k in enumerate(me.materials) if 'cloth' in k.name][0]; import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index != si], context='FACES'); bm.to_mesh(me); bm.free(); M = np.array(z.matrix_world); U = m.verts(me) @ M[:3, :3].T + M[:3, 3]; m.set_verts(me, U); c_ = b.replace('_Hands', '_Sleeves'); parts.append((U, me, [c_ + '_BC.png', c_ + '_N.png', c_ + '_MOS.png'])); L = []
        for v, d, t in parts: tl, tv, _x = m.tri_data(d); L.append(dict(V=v, T=tv, N=m.vnormals(d), uv=m.get_uv(d)[tl], tex=t))
        c = hd['RightHand'] + np.array([.0, 0, 0])
        for e in ((0, -.05, .45), (0, -.05, -.45), (0, -.45, .05), (0, .45, .05), (.2, -.2, .3)): p = f'{out[:-4]}_{len(ims)}.png'; quick.draw(p, L, c + np.array(e), c, 36, (440, 340), key=(-.8, -1., 1.4 if e[2] > 0 else -1.4), rim=(1.2, .8, .6), bg=(.2, .2, .2)); ims.append(p)
    quick.sheet(ims, out, 5); [os.remove(p) for p in ims]
if __name__ == '__main__' and sys.argv[1] == 'worn': mq(); worn(sys.argv[2])
if __name__ == '__main__' and sys.argv[1] == 'states': [states(w) for w in (sys.argv[2:] or ('Danny', 'Zoe'))]
if __name__ == '__main__' and sys.argv[1] == 'look': mq(); look(sys.argv[2])
# ---------------------------------------------------------------- the same marks on the bodies, as the other one sees them. the hands lie in one corner of the head's texture
BODY = {'gloves': ('gloves', 0), 'gloves_spot': ('gloves_spot', 0), 'gloves_stitch': ('gloves', 1), 'gloves_spot_stitch': ('gloves_spot', 1), 'cut': ('cut', 0), 'plaster': ('plaster', 0), 'plaster_dirty': ('plaster_dirty', 0)}
CORNER = dict(Danny=(817, 1090), Zoe=(836, 1091))      # just outside the fold where the lips meet, in pixels of the 2048 sheet; the face lies on its side there: down is +x, outwards is +y
def stitch(im, at, mm=2.9, k=4):
    "one yellow stitch across the corner of the mouth: two small holes, the thread between them pressed into the skin"
    from scipy.ndimage import zoom; r = 40; x0, y0 = at[0] - r, at[1] - r; c = im[y0:y0 + 2 * r, x0:x0 + 2 * r].astype(float); C = np.repeat(np.repeat(c, k, 0), k, 1); y, x = (np.mgrid[0:2 * r * k, 0:2 * r * k] + .5) / k - r; x, y = x / mm, y / mm; L = 6.4; v = y - .10 * x + .25 * np.cos(x / L * np.pi / 2); lay = lambda col, w: C.__setitem__(slice(None), C * (1 - w[..., None]) + np.array(col, float) * w[..., None])
    on = smooth(L + .25, L - .25, np.abs(x)); red = smooth(3.4, .6, np.hypot((np.abs(x) - L) * .9, v)); lay((150, 62, 52), red * .45); lay((112, 58, 48), smooth(1.35, .5, np.abs(v)) * on * .55)
    for s in (-1, 1): lay((58, 20, 18), smooth(.85, .45, np.hypot(x - s * L, v)) * .95)
    tw = .5 + .5 * np.sin((x * 1.6 + v * 2.2) * 2 * np.pi / 1.5); rd = np.sqrt(np.clip(1 - (v / .80) ** 2, 0, 1)); w = smooth(.86, .68, np.abs(v)) * smooth(L + .1, L - .15, np.abs(x)); lay((0, 0, 0), w); C += (np.array([222, 172, 52.]) * (.50 + .38 * rd + .14 * tw)[..., None]) * w[..., None]
    im = im.copy(); im[y0:y0 + 2 * r, x0:x0 + 2 * r] = np.clip(C.reshape(2 * r, k, 2 * r, k, 3).mean((1, 3)), 0, 255).astype('u1'); return im
def bodies(who):
    from PIL import Image; import skin; b = f'{OUT}/{who}/T_{who}_Head'; A = np.asarray(Image.open(b + '_BC.png').convert('RGB')); S = A.shape[0]; r = skin.RECT['hands']; x0, x1, y0, y1 = [int(round(q * S)) for q in (r[0], r[2], 1 - r[3], 1 - r[1])]
    for name, (st, sew) in BODY.items():
        im = A.copy(); h = Image.open(HANDS.format(who) + f'_{st}_BC.jpg').resize((x1 - x0, y1 - y0), Image.LANCZOS); im[y0:y1, x0:x1] = np.asarray(h); im = stitch(im, CORNER[who]) if sew else im; Image.fromarray(im).save(f'{b}_{name}_BC.jpg', quality=90, subsampling=0, optimize=True)
def seen(out, who=('Danny', 'Zoe')):
    "the marks on the bodies: hands in the resting pose, the mouth from the front and from the side"
    import bpy, quick; m, _ = mq(); ims = []
    for w in who:
        m.reset(); bpy.ops.import_scene.fbx(filepath=f'{OUT}/{w}/{w}.fbx', automatic_bone_orientation=False, use_anim=False); L = {}; b = f'{OUT}/{w}/T_{w}_Head'; hd = None
        for o in [o for o in bpy.data.objects if o.type == 'MESH' and ('Head' in o.name and 'phones' not in o.name or 'Body' in o.name)]:
            M = np.array(o.matrix_world); V = m.verts(o.data) @ M[:3, :3].T + M[:3, 3]; tl, tv, tp = m.tri_data(o.data); mi = np.zeros(len(o.data.polygons), int); o.data.polygons.foreach_get('material_index', mi); k = np.isin(mi[tp], [i for i, q in enumerate(o.data.materials) if 'skin' in q.name]); N = m.vnormals(o.data) @ M[:3, :3].T; N /= np.linalg.norm(N, axis=1, keepdims=True); L[o.name] = (V, tv[k], N, m.get_uv(o.data)[tl][k])
        def D(st): return [dict(V=v, T=t, N=n, uv=u, tex=[b + (f'_{st}_BC.jpg' if st else '_BC.png'), b + '_N.png', b + '_MOS.png']) for v, t, n, u in L.values()]
        arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); A = np.array(arm.matrix_world); j = {q.name: A[:3, :3] @ np.array(q.head_local) + A[:3, 3] for q in arm.data.bones}; h = j['RightMiddleProximal']; f = j['Head'] + np.array([0, -.08, .035])
        for st, c, e, fov in (('', f, (.10, -.50, 0), 22), ('gloves_stitch', f, (.10, -.50, 0), 22), ('gloves_stitch', f + np.array([-.02, 0, 0]), (-.25, -.42, .02), 14), ('gloves', h, (0, -.12, .45), 30), ('gloves_spot', h, (0, -.12, -.45), 30), ('cut', h, (0, -.12, -.45), 30)): p = f'{out[:-4]}_{len(ims)}.png'; quick.draw(p, D(st), c + np.array(e), c, fov, (400, 340), key=(-.6, -1., 1.2 if e[2] >= 0 else -1.2), rim=(1.2, .8, .6), bg=(.2, .2, .2)); ims.append(p)
    quick.sheet(ims, out, 6); [os.remove(p) for p in ims]
if __name__ == '__main__' and sys.argv[1] == 'bodies': [bodies(w) for w in ('Danny', 'Zoe')]
if __name__ == '__main__' and sys.argv[1] == 'seen': mq(); seen(sys.argv[2])
