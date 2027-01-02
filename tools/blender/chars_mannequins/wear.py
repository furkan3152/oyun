"""Clothes and wigs. Patterns come from the CC0 MakeHuman system assets (.mhclo fits any hm08 body); cloth, colour and age are ours."""
import os
import numpy as np
from PIL import Image
from mq import *
import mh, skel

PACK = os.path.join(TMP, 'pack')


def load(kind, name):
    """returns dict(refs (n,3) int, w (n,3), off (n,3), scale refs, F, UV faces, vt, hide [hm08 vertices], dir)"""
    d = os.path.join(PACK, kind, name)
    fn = [f for f in os.listdir(d) if f.endswith('.mhclo')][0]
    ref, w, off, sc, hide, mode, obj = [], [], [], {}, [], '', None
    for ln in open(os.path.join(d, fn), encoding='utf-8', errors='ignore'):
        p = ln.split()
        if not p or p[0][0] == '#':
            continue
        if p[0] == 'obj_file':
            obj = p[1]
        elif p[0] in ('x_scale', 'y_scale', 'z_scale'):
            sc[p[0][0]] = (int(p[1]), int(p[2]), float(p[3]))
        elif p[0] == 'verts':
            mode = 'v'
        elif p[0] == 'delete_verts':
            mode = 'd'
        elif mode == 'v' and p[0].lstrip('-').isdigit():
            if len(p) == 1:
                ref.append((int(p[0]),) * 3)
                w.append((1, 0, 0))
                off.append((0, 0, 0))
            else:
                ref.append([int(q) for q in p[:3]])
                w.append([float(q) for q in p[3:6]])
                off.append([float(q) for q in p[6:9]] if len(p) >= 9 else (0, 0, 0))
        elif mode == 'd' and p[0].lstrip('-').isdigit():
            q = ln.replace('-', ' - ').split()
            i = 0
            while i < len(q):
                if i + 2 < len(q) and q[i + 1] == '-':
                    hide += range(int(q[i]), int(q[i + 2]) + 1)
                    i += 3
                else:
                    hide.append(int(q[i]))
                    i += 1
    F, T, vt = [], [], []
    for ln in open(os.path.join(d, obj)):
        p = ln.split()
        if not p:
            continue
        if p[0] == 'vt':
            vt.append((float(p[1]), float(p[2])))
        elif p[0] == 'f':
            q = [c.split('/') for c in p[1:]]
            F.append(tuple(int(c[0]) - 1 for c in q))
            T.append(tuple(int(c[1]) - 1 for c in q))
    return dict(ref=np.array(ref), w=np.array(w), off=np.array(off), sc=sc, F=F, T=T, vt=vt, hide=np.array(hide, int), dir=d, name=name)


def fit(c, P):
    """clothes vertices on a figure P (hm08, metres)"""
    s = np.array([np.abs(P[c['sc'][a][0]][i] - P[c['sc'][a][1]][i]) / c['sc'][a][2] for a, i in (('x', 0), ('z', 1), ('y', 2))])
    o = np.stack([c['off'][:, 0], -c['off'][:, 2], c['off'][:, 1]], 1) * s
    return (P[c['ref']] * c['w'][..., None]).sum(1) + o


def bind(c, W=None):
    """bone weights through the same references"""
    W = W or skel.weights()
    out = {}
    for b, w in W.items():
        x = (w[c['ref']] * c['w']).sum(1)
        if x.max() > 1e-3:
            out[b] = np.clip(x, 0, None)
    t = sum(out.values())
    return {b: x / np.maximum(t, 1e-6) for b, x in out.items()}


def pieces(c):
    """connected parts: list of face index arrays"""
    p = np.arange(len(c['ref']))

    def f(i):
        while p[i] != i:
            p[i] = p[p[i]]
            i = p[i]
        return i
    for q in c['F']:
        r = f(q[0])
        for v in q[1:]:
            p[f(v)] = r
    lab = np.array([f(q[0]) for q in c['F']])
    return [np.nonzero(lab == l)[0] for l in sorted(set(lab), key=lambda l: -(lab == l).sum())]


def make(c, P, name, keep=None, mats=(), V=None, W=None):
    """Blender object with weights; keep: face indices"""
    V = fit(c, P) if V is None else V
    F, T = c['F'], c['T']
    if keep is not None:
        F, T = [F[i] for i in keep], [T[i] for i in keep]
    used = np.unique([i for f in F for i in f])
    m = np.full(len(V), -1)
    m[used] = np.arange(len(used))
    ob = mesh_object(name, V[used], [tuple(m[i] for i in f) for f in F], T, c['vt'], mats=mats)
    W = W or bind(c)
    for b, w in W.items():
        w = w[used]
        nz = np.nonzero(w > 1e-3)[0]
        if len(nz):
            g = ob.vertex_groups.new(name=b)
            for i in nz:
                g.add([int(i)], float(w[i]), 'REPLACE')
    return ob


def image(path, size=None):
    im = Image.open(path)
    if im.mode not in ('RGB', 'RGBA'):
        im = im.convert('RGBA' if 'A' in im.mode else 'RGB')
    if size:
        im = im.resize((size, size), Image.LANCZOS)
    return np.asarray(im, np.float32) / 255


# ------------------------------------------------------------------ our own cloth on borrowed patterns
def find(c, *keys):
    for f in sorted(os.listdir(c['dir'])):
        if any(k in f for k in keys) and f.endswith('.png'):
            return os.path.join(c['dir'], f)


def cloth_texture(c, base, spec, size=1024, seed=1, dust=.25, N=None, extra=None, normal=None):
    """spec: {piece index: dict(c='#hex', k=how much of the old light and wear stays, mode='tone' | 'stripe' | 'plain', c2='#hex' for the stripes, sm)}.
    Colours are ours; weave, folds and wear come from the pattern's own maps. Logos disappear, because 'plain' keeps the folds only."""
    from scipy.ndimage import gaussian_filter
    ob = mesh_object('t', fit(c, mh.base()[0] * 0 + c['P']), c['F'], c['T'], c['vt'])
    R = Raster(ob.data, size, pad=1.5)
    ps = pieces(c)
    lab = np.zeros(len(c['F']), int)
    for i, q in enumerate(ps):
        lab[q] = i
    pid = R.face(lab)
    D = image(find(c, 'diffuse'), size)[::-1, :, :3]
    d = D[R.mask]
    aof = find(c, '_ao')
    ao = image(aof, size)[::-1, :, 0][R.mask] if aof else np.ones(len(d))
    nz = paint_noise(seed)
    P = R.attr(verts(ob.data)).astype(float)
    Nn = R.attr(vnormals(ob.data))
    col, sm = np.zeros((len(d), 3)), np.full(len(d), .2)
    lum = d @ (.3, .55, .15)
    for i in range(len(ps)):
        m = pid == i
        s = spec.get(i, spec.get('*'))
        if s is None or not m.any():
            continue
        c1 = hexc(s['c'])
        mode, k = s.get('mode', 'tone'), s.get('k', .8)
        if mode == 'stripe':
            hi = smooth(*s.get('cut', (.28, .42)), lum[m])
            q = mix(np.tile(c1, (m.sum(), 1)), hexc(s['c2']), hi)
        elif mode == 'plain':
            q = np.tile(c1, (m.sum(), 1))
        else:
            med = np.median(lum[m])
            q = c1 * (np.clip(lum[m] / med, .25, 1.9) ** k)[:, None]
        f = nz.fbm(P[m], 700, 2) - .5                                   # weave
        g = nz.fbm(P[m], 11, 3) - .5
        q = q * (1 + s.get('weave', .16) * f + .16 * g)[:, None]
        q = mix(q, q.mean(1, keepdims=True) * 1.08 + .03, smooth(.45, .7, nz.fbm(P[m] + 4, 4, 2)) * s.get('fade', .25))     # sun through the shop window
        col[m] = q
        sm[m] = s.get('sm', .20) + .10 * f
    ex = np.zeros(len(d))
    if extra:
        ex = extra(P, Nn, pid, col)
    col *= (.45 + .55 * ao)[:, None]
    du = smooth(.45, 1., Nn[:, 2]) * (.4 + .9 * nz.fbm(P, 40, 3)) * dust
    col = mix(col, hexc('#a39b8e'), np.clip(du, 0, .7))
    im = R.dilate(R.image(col))
    save_jpg(base + '_albedo.jpg', im)
    mk = R.dilate(R.image(np.stack([np.zeros(len(d)), ao, np.zeros(len(d)), np.clip(sm, .02, .9)], 1)))
    save_png(base + '_mask.png', mk.reshape(size // 2, 2, size // 2, 2, 4).mean((1, 3)))
    nf = N or find(c, '_normal')
    if nf:
        n = image(nf, size)[::-1, :, :3] * 2 - 1
        n = np.where(R.mask[..., None], n, (0, 0, 1.))
    else:
        L = gaussian_filter(D @ (.3, .55, .15), 1.0)
        gy, gx = np.gradient(L)
        n = np.stack([-gx * 14, -gy * 14, np.ones_like(L)], -1)
        n[~R.mask] = (0, 0, 1)
    # weave and wear the pattern does not have
    h = R.dilate(R.image(nz.fbm(P, 900, 2) * 1.1e-4 + nz.fbm(P, 60, 2) * 6e-4 + ex))[..., 0]
    tpm = R.dilate(R.image(R.tpm))[..., 0]
    gy, gx = np.gradient(h)
    n[..., 0] -= gx * tpm
    n[..., 1] -= gy * tpm
    n /= np.linalg.norm(n, axis=-1, keepdims=True) + 1e-9
    save_png((normal or base + '_normal') + '.png', n * .5 + .5)
    bpy.data.objects.remove(ob)


def paint_noise(seed):
    import paint
    return paint.Noise(seed)


def wig_texture(c, base, colour, size=1024, k=.75, tip=None, sm=.42):
    """grouped strands of the pattern in our own colour; the area outside the strands carries hair colour too, for shaders without cutout"""
    from scipy.ndimage import distance_transform_edt, gaussian_filter
    D = image(find(c, 'diffuse'), size)[::-1]
    a = D[..., 3] if D.shape[2] == 4 else np.ones(D.shape[:2])
    L = D[..., :3] @ (.35, .5, .15)
    ok = a > .5
    lo, hi = np.percentile(L[ok], (3, 97))
    t = np.clip((L - lo) / (hi - lo + 1e-6), 0, 1)
    m = lambda x, q: gaussian_filter(np.where(ok, x, 0), q) / (gaussian_filter(ok * 1., q) + 1e-3)
    loc = m(t, 9)
    dev = np.sqrt(m((t - loc) ** 2, 24)) + .05
    big = m(t, 60)
    t = np.clip(.46 + .20 * (t - loc) / dev + (big - .5) * .10, 0, 1)                       # baked highlights go, strands stay
    c1 = hexc(colour)
    col = c1 * (.42 + 1.16 * t[..., None] ** (1 / max(k, .1)) * 1.0)
    if tip is not None:
        col = col
    ix = distance_transform_edt(~ok, return_distances=False, return_indices=True)
    col = col[ix[0], ix[1]]
    save_png(base + '_albedo.png', np.concatenate([np.clip(col, 0, 1), a[..., None]], -1))
    mk = np.stack([np.zeros_like(t), .55 + .45 * t, np.zeros_like(t), sm - .12 + .24 * t], -1)[ix[0], ix[1]]
    save_png(base + '_mask.png', mk.reshape(size // 2, 2, size // 2, 2, 4).mean((1, 3)))
    gy, gx = np.gradient(gaussian_filter(t, .8))
    n = np.stack([-gx * 5, -gy * 5, np.ones_like(t)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    save_png(base + '_normal.png', n * .5 + .5)


# ------------------------------------------------------------------ outfits
SHIRT = lambda c, **k: dict(c=c, mode='plain', **k)
OUTFITS = {
    # id: (pattern, colours per piece (largest first), triangles, {options})
    'blouse_rose': ('female_elegantsuit01', {0: dict(c='#6e4a4f', c2='#b9a79a', mode='stripe', cut=(.22, .38)), 1: dict(c='#4a4744', mode='tone', k=.9)}, 2700, {}),
    'suit_brown': ('male_elegantsuit01', {0: dict(c='#4b4138', mode='tone', k=.55, weave=.22), 1: dict(c='#4b4138', mode='tone', k=.55, weave=.22)}, 3900, dict(shirt='#c9c0ae', tie='#6b3f3a')),
    'kid_play': ('female_casualsuit02', {0: SHIRT('#66756f'), 1: SHIRT('#6d5945', weave=.2), '*': SHIRT('#6d5945', weave=.2)}, 2700, dict(loose=.007, longer=.085)),
    'curtis': ('male_casualsuit03', {0: SHIRT('#8b98a3', weave=.10), 1: dict(c='#40434a', mode='tone', k=.5)}, 3300, {}),
    'yolanda': ('female_elegantsuit01', {0: SHIRT('#6b4157', weave=.08, sm=.34), 1: dict(c='#8b7f70', mode='tone', k=.9)}, 2700, {}),
    'greg': ('male_casualsuit04', {0: dict(c='#7d8fa0', mode='tone', k=.9), 1: SHIRT('#6b2f2d')}, 3100, {}),
    'missy': ('female_casualsuit01', {0: SHIRT('#c0b4a0'), 1: dict(c='#54616e', mode='tone', k=.9)}, 2900, {}),
    'arnie': ('male_casualsuit05', {0: dict(c='#5d5340', mode='tone', k=.9), 1: dict(c='#8d7a5f', mode='tone', k=.45), 2: dict(c='#a59a82', c2='#6d5a45', mode='stripe', cut=(.3, .45)), 3: dict(c='#5d5340', mode='tone')}, 3850, {}),
    'dawn': ('female_elegantsuit01', {0: dict(c='#42605a', c2='#8fa198', mode='stripe', cut=(.30, .5)), 1: dict(c='#33394a', mode='tone', k=.9)}, 2700, {}),
    'nell': ('female_elegantsuit01', {0: SHIRT('#d2c695', weave=.10), 1: SHIRT('#d2c695', weave=.10)}, 3000, dict(dress=True)),
    'hoodie': ('male_casualsuit02', {0: SHIRT('#8c3f39', weave=.12, fade=.4), 1: dict(c='#4a5360', mode='tone', k=.8)}, 2700, dict(hoodie=True)),
    'danny': ('male_casualsuit05', {0: dict(c='#5c5239', mode='tone', k=.9), 1: dict(c='#3c4654', mode='tone', k=.7), 2: SHIRT('#8c3f39', weave=.12, fade=.4), 3: dict(c='#40301f', mode='tone')}, 3900, dict(hood=2)),      # the canvas jacket, and the old red hood that comes out of its collar
    'zoe': ('male_casualsuit02', {0: dict(c='#4a5040', mode='plain', weave=.05, sm=.40), 1: dict(c='#26282b', mode='tone', k=.6)}, 3000, dict(bomber=True)),      # her bomber jacket, on a shop figure
    'shoes_brown': ('shoes02', {'*': dict(c='#4a3426', mode='tone', k=.7, sm=.45)}, 900, {}),
    'shoes_black': ('shoes04', {'*': dict(c='#2b2826', mode='tone', k=.6, sm=.5)}, 900, {}),
    'shoes_white': ('shoes06', {'*': dict(c='#a8a395', mode='tone', k=.8, sm=.35)}, 900, {}),
}


def outfit(oid, R, folder, material, first=None, textures=True):
    """builds one outfit on a figure. Returns (objects, hm08 vertices under cloth, keep function, json entries)"""
    import figure, kit
    pat, spec, target, opt = OUTFITS[oid]
    P = R['P']
    k = P[:mh_NV, 2].max() / 1.8
    c = load('clothes', pat)
    c['P'] = P
    V = fit(c, P)
    ps = pieces(c)
    keep = None
    extra = None
    B = R['B']
    if opt.get('dress'):                                           # skirt longer and flared, sleeves cut short
        sk = np.unique([i for f in ps[1] for i in c['F'][f]])
        zw = R['S']['waist'][0][2]
        z = V[sk, 2]
        top, bot = z.max(), z.min()
        t = (top - z) / (top - bot)
        cx = np.array([0, V[sk, 1].mean()])
        fl = 1 + .40 * t ** 1.2
        V[sk, 0] *= fl
        V[sk, 1] = cx[1] + (V[sk, 1] - cx[1]) * (1 + .62 * t ** 1.2)
        V[sk, 2] = top - (top - z) * 1.30
    if opt.get('hoodie') or opt.get('bomber'):
        i0 = np.unique([i for f in ps[0] for i in c['F'][f]])
        t = mesh_object('t', V, c['F'])
        n = vnormals(t.data)
        bpy.data.objects.remove(t)
        nz = paint_noise(8)
        low = smooth(B['Hips'][1][2] + .16 * k, B['Hips'][1][2] + .05 * k, V[i0, 2])
        f = nz.fbm(V[i0] * (1, 1, 2.2), 26, 2) - .5
        V[i0] += n[i0] * ((.007 + .008 * f + .012 * low * smooth(.0, .5, .5 + f)) * k)[:, None]
    if opt.get('loose') or opt.get('longer'):
        t = mesh_object('t', V, c['F'])
        n = vnormals(t.data)
        bpy.data.objects.remove(t)
        V = V + n * opt.get('loose', 0) * k
        i1 = np.unique([i for f in ps[1] for i in c['F'][f]])
        z = V[i1, 2]
        cr = B['LeftUpperLeg'][1][2] - .04 * k                      # below the seat the legs get longer and hang wider
        t_ = np.clip((cr - z) / (cr - z.min()), 0, 1)
        V[i1, 2] -= opt.get('longer', 0) * k * t_
        for sg, N in ((1, 'Left'), (-1, 'Right')):
            a_, b_ = B[N + 'UpperLeg'][1], B[N + 'LowerLeg'][1]
            m_ = V[i1, 0] * sg > 0
            q = i1[m_]
            u = np.clip((a_[2] - V[q, 2]) / (a_[2] - b_[2]), 0, 1)[:, None]
            ax_ = a_ + (b_ - a_) * u
            V[q, :2] = ax_[:, :2] + (V[q, :2] - ax_[:, :2]) * (1 + .16 * t_[m_])[:, None]
    ob = make(c, P, 'Clothes', mats=[material], V=V)
    if opt.get('dress'):
        _sleeves(ob, B, .62)
        _skirt_folds(ob, P, k)
    if tris(ob.data) > target:
        figure.decimate(ob, target)
    figure.triangulate(ob)
    figure.limit_weights(ob)
    hide = c['hide']
    kf = None
    if opt.get('dress'):
        def kf(v):
            r = np.zeros(len(v), bool)
            for N in ('Left', 'Right'):
                a, b = B[N + 'UpperArm'][1], B[N + 'LowerArm'][1]
                d = b - a
                r |= ((v - a) @ d / (d @ d) > .50) & (np.linalg.norm(v - b, axis=1) < .45 * k)
            return r
        hide = np.r_[hide, np.nonzero((P[:mh_NV, 2] < R['S']['waist'][0][2] + .10 * k) & (P[:mh_NV, 2] > B['LeftLowerLeg'][1][2] + .20 * k) & (np.abs(P[:mh_NV, 0]) < .26 * k))[0]]
    obs = [ob]
    if opt.get('hoodie'):
        h = _hood(R, k, material)
        obs.append(h)
    if opt.get('hood') is not None:                                 # a hood without the rest: its cloth comes from a quiet corner of the piece named
        t = np.asarray(c['vt'])[np.unique([i for f in ps[opt['hood']] for i in c['T'][f]])]
        obs.append(_hood(R, k, material, np.median(t, 0), .02))
    if opt.get('hoodie'):

        def extra(Pp, Nn, pid, col):                                # pouch pocket, ribbed hem and cuffs
            x, z = np.abs(Pp[:, 0]), Pp[:, 2] - B['Spine'][1][2]
            fr = (Nn[:, 1] < -.1) & (pid == 0)
            zt, zb = .045 * k, -.115 * k
            w = np.interp(z, [zb, zb + .06 * k, zt], [.135 * k, .135 * k, .085 * k])
            e = np.minimum(np.minimum(w - x, zt - z), z - zb)
            ln = smooth(.0022 * k, .0006 * k, np.abs(e)) * fr
            col[:] = mix(col, col * .55, ln * .8)
            hem = pid == 0
            hz = Pp[hem][:, 2].min()
            rib = hem & (Pp[:, 2] < hz + .05 * k)
            a = np.arctan2(Pp[:, 1], Pp[:, 0])
            r = np.sin(a * 150) * .5 + .5
            col[rib] *= (.78 + .3 * r[rib])[:, None]
            return smooth(-.001 * k, .002 * k, e) * fr * .0016 + rib * r * .0012
    if opt.get('bomber'):

        def extra(Pp, Nn, pid, col):                                # dark ribs at hem, cuffs and neck, a zip, two slanted pockets
            x, z = np.abs(Pp[:, 0]), Pp[:, 2]
            up = pid == 0
            hz = Pp[up & (x < .16 * k)][:, 2].min()
            rib = up & (z < hz + .055 * k) & (x < .24 * k)
            for N in ('Left', 'Right'):
                a, b = B[N + 'LowerArm'][1], B[N + 'Hand'][1]
                d = b - a
                q = (Pp - a) @ d / (d @ d)
                ln_ = np.linalg.norm(d)
                near = up & (np.linalg.norm(Pp - b, axis=1) < .15 * k)
                e_ = q[near].max() if near.any() else 1.
                rib |= near & (q > e_ - .055 * k / ln_)
            nk = B['Neck'][1]
            rib |= up & (np.linalg.norm((Pp - nk)[:, :2], axis=1) < .085 * k) & (z > nk[2] - .012 * k)
            fr = (Nn[:, 1] < -.1) & up & ~rib
            zp = smooth(.0075 * k, .0055 * k, x) * fr
            tooth = np.sin(z / k * 2 * np.pi / .0045) * .5 + .5
            pk = np.abs((z - B['Spine'][1][2] - .045 * k) - .95 * (x - .115 * k))
            po = smooth(.0024 * k, .0009 * k, pk) * (np.abs(x - .115 * k) < .042 * k) * fr
            t = np.where(np.abs(Nn[:, 0]) + np.abs(Nn[:, 1]) > .2, np.arctan2(Pp[:, 1], Pp[:, 0]) * 130 + z / k * 40, z / k * 1500)
            r_ = np.sin(t) * .5 + .5
            col[rib] = hexc('#1d1e20') * (.75 + .55 * r_[rib])[:, None]
            col[:] = mix(col, np.tile(hexc('#5b5a55'), (len(col), 1)) * (.55 + .7 * tooth)[:, None], zp * (x < .004 * k) * .9)
            col[:] = mix(col, col * .45, np.clip(po + zp * (x >= .004 * k) * .6, 0, 1))
            return rib * r_ * .0012 + zp * .0010 * tooth - po * .0012
    if opt.get('tie'):
        def extra(Pp, Nn, pid, col):
            from scipy.ndimage import binary_closing, binary_opening
            I = image(find(c, 'diffuse'), extra.size)[::-1, :, :3]
            n_ = extra.size
            box = np.zeros(I.shape[:2], bool)
            box[int(n_ * .81):, int(n_ * .34):int(n_ * .50)] = True
            blue = binary_opening((I[..., 2] - I[..., 0] > .035) & box, iterations=1)
            r_ = max(int(n_ * .009), 3)
            y_, x_ = np.mgrid[-r_:r_ + 1, -r_:r_ + 1]
            tie = (binary_closing(blue, structure=x_ ** 2 + y_ ** 2 <= r_ * r_) & box)[extra.mask]
            D = I[extra.mask]
            L = D @ (.3, .55, .15)
            wh = (L > .30) & ~tie & (pid == 0)
            col[wh] = hexc(opt['shirt']) * (.55 + .55 * L[wh])[:, None]
            col[tie] = mix(np.tile(hexc(opt['tie']), (tie.sum(), 1)) * (.75 + .5 * L[tie])[:, None], hexc('#a89a84'), smooth(.42, .56, L[tie]) * .8)
            return np.zeros(len(Pp))
    size = 1024
    base = os.path.join(folder, 'cloth_' + oid)
    if textures:
        c2 = dict(c)
        if extra is not None and opt.get('tie'):
            t = mesh_object('t', V, c['F'], c['T'], c['vt'])
            extra.mask, extra.size = Raster(t.data, size, pad=1.5).mask, size
            bpy.data.objects.remove(t)
        cloth_texture(c2, base, spec, size, seed=len(oid) * 7 + 3, extra=extra, dust=.18)
    e = dict(BC=f'cloth_{oid}_albedo.jpg', N=f'cloth_{oid}_normal.png', MOS=f'cloth_{oid}_mask.png', double_sided=True)
    return obs, hide, kf, e


mh_NV = 13380


def _sleeves(ob, B, at):
    import bmesh, mathutils
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    for N in ('Left', 'Right'):
        a, b = B[N + 'UpperArm'][1], B[N + 'LowerArm'][1]
        d = (b - a) / np.linalg.norm(b - a)
        co = a + (b - a) * at
        sg = 1 if N == 'Left' else -1
        tip = b + d * .32
        g = []
        for f in bm.faces:
            q = np.array(f.calc_center_median())
            t = np.clip((q - a) @ d / ((tip - a) @ d), 0, 1)
            if q[0] * sg > .12 and np.linalg.norm(q - (a + (tip - a) * t)) < .12:
                g.append(f)
        es = {e for f in g for e in f.edges}
        vs = {v for f in g for v in f.verts}
        bmesh.ops.bisect_plane(bm, geom=list(vs) + list(es) + g, dist=1e-5, plane_co=co, plane_no=d, clear_outer=True)
        for v in bm.verts:                                         # hem: a little wider than the arm
            q = np.array(v.co) - co
            if v.co.x * sg > .12 and abs(q @ d) < .05 and np.linalg.norm(q) < .12:
                r = q - (q @ d) * d
                v.co = mathutils.Vector(np.array(v.co) + r * .16 * smooth(-.05, 0, q @ d))
    bm.to_mesh(ob.data)
    bm.free()


def _skirt_folds(ob, P, k):
    subsurf(ob, 1)
    V = verts(ob.data)
    # skirt = lower part, wide
    J = mh.joint(P, 'pelvis')
    top = J[2] - .01 * k
    t = smooth(top, V[:, 2].min(), V[:, 2]) * (V[:, 2] < top) * (np.abs(V[:, 0]) < .40 * k)
    c = np.array([0, V[t > 0][:, 1].mean() if (t > 0).any() else 0])
    a = np.arctan2(V[:, 1] - c[1], V[:, 0])
    nz = paint_noise(4)
    ph = 2.2 * nz(np.stack([np.cos(a), np.sin(a), np.zeros_like(a)], 1) + 2, 1.3)
    f = np.sin(a * 13 + ph * 3) * .60 + np.sin(a * 7 + 1.3 + ph * 2) * .4
    r = np.stack([np.cos(a), np.sin(a)], 1)
    V[:, :2] += r * (f * t * .020 * k)[:, None]
    set_verts(ob.data, V)


def _hood(R, k, material, at=None, half=.02):
    """hood lying on the back, and two cords"""
    import kit
    B = R['B']
    P = R['P']
    n = B['Neck'][1]
    s = kit.Soup()
    m, q = 30, 14
    V, F, uv = [], [], []
    nz = paint_noise(12)
    for i in range(m + 1):
        f = -1 + 2 * i / m
        ph = f * np.radians(158)                                    # 0 = behind
        bk = np.cos(ph * .5) ** 2
        rad = (.066 + .012 * bk) * k
        c = np.array([np.sin(ph) * rad * 1.05, n[1] + np.cos(ph) * rad * .98 + .004 * k, n[2] - .006 * k + (.020 * bk - .034 * (1 - bk) ** 2) * k])
        o = np.array([np.sin(ph), np.cos(ph), 0])
        A = (.010 + .034 * bk ** 1.4) * k                              # outwards
        H = (.012 + .020 * bk) * k
        D = .085 * bk ** 2.2 * k                                     # how far the bag hangs down the back
        for j in range(q):
            a = 2 * np.pi * j / q
            x, z = np.cos(a), np.sin(a)
            dn = D * smooth(.1, -1, z) * (.35 + .65 * smooth(-.6, .6, x))
            p = c + o * (A * (x + .55)) + np.array((0, 0, H * z - dn))
            p = p + o * .006 * k * (nz.fbm(p[None] * (1, 1, 1), 38, 2)[0] - .5) * 2 * bk
            V.append(p)
            uv.append((.07 + .20 * i / m, .68 + .22 * abs(1 - 2 * j / q)) if at is None else (at[0] + half * (2 * i / m - 1), at[1] + half * (abs(1 - 2 * j / q) * 2 - 1)))
    for i in range(m):
        for j in range(q):
            F.append((i * q + j, (i + 1) * q + j, (i + 1) * q + (j + 1) % q, i * q + (j + 1) % q))
    F.append(tuple(range(q)))
    F.append(tuple(m * q + j for j in range(q))[::-1])
    w = kit.torso_weights(P, np.array(V))
    s.add(V, F, uv, w)
    from mathutils.bvhtree import BVHTree
    import mathutils
    bv = BVHTree.FromPolygons(P[:mh_NV].tolist(), [tuple(f) for f in mh.faces('body')[0]])
    for sg in (1, -1):
        pts = []
        for t in np.linspace(0, 1, 7):
            x, z = sg * (.030 + .010 * t + .003 * np.sin(t * 5 + sg)) * k, n[2] - (.030 + (.17 if sg > 0 else .20) * t) * k
            h = bv.ray_cast(mathutils.Vector((x, -1, z)), mathutils.Vector((0, 1, 0)))[0]
            pts.append((x, h[1] - (.016 + .004 * t) * k, z))
        V, F = kit.pipe(pts, .0026 * k, 6)
        s.add(V, F, np.tile((.12, .75) if at is None else at, (len(V), 1)), kit.torso_weights(P, V))
    ob = s.object('Hood', material)
    return ob


def wig(name, R, folder, wid, material, colour, k_=.75, cut=None, perm=False, target=None, textures=True, mirror=0, keep=None):
    import figure
    P = R['P']
    k = P[:mh_NV, 2].max() / 1.8
    c = load('hair', name)
    if keep:                                                       # only the largest pieces of the wig, untouched, instead of a thinned out whole
        ps = pieces(c)
        o_ = sorted(ps, key=len)[::-1][:keep]
        c['F'], c['T'] = [c['F'][f] for p_ in o_ for f in p_], [c['T'][f] for p_ in o_ for f in p_]
    V = fit(c, P)
    e = R['eyes']['l']['mid']
    if perm:                                                       # 1996 perm: wide at the sides, flatter on top, down to the jaw
        d = V - np.array([0, mh.joint(P, 'head')[1] + .01, e[2] + .02 * k])
        sd = smooth(.02 * k, .07 * k, np.abs(d[:, 0]))
        V[:, 0] += np.sign(d[:, 0]) * .024 * k * sd
        lo = smooth(.04 * k, -.05 * k, d[:, 2])
        V[:, 2] -= .055 * k * lo * smooth(-.02 * k, .02 * k, d[:, 1] + .035 * k)
        V[:, 2] -= .008 * k * smooth(.06 * k, .11 * k, d[:, 2])
    ob = make(c, P, 'Hair', mats=[material], V=V, W={'Head': np.ones(len(V))})
    if mirror:                                                     # keeps the cards of one side and repeats them: parting in the middle
        _mirror(ob, mirror)
    if cut:                                                        # shorten below: squeeze the lengths, keep the ends of the cards
        W = verts(ob.data)
        z0 = e[2] - .055 * k
        d = np.maximum(z0 - W[:, 2], 0)
        L = d.max()
        W[:, 2] = np.where(d > 0, z0 - d * (cut * .55 * k / L) , W[:, 2])
        t = np.clip(d / L, 0, 1)
        W[:, 0] *= 1 - .10 * t
        W[:, 1] = W[:, 1] + (mh.joint(P, 'neck')[1] + .012 - W[:, 1]) * .18 * t
        set_verts(ob.data, W)
    if target and tris(ob.data) > target:
        figure.decimate(ob, target)
    figure.triangulate(ob)
    base = os.path.join(folder, 'wig_' + wid)
    if textures:
        wig_texture(c, base, colour, 1024, k_)
    return ob, dict(BC=f'wig_{wid}_albedo.png', N=f'wig_{wid}_normal.png', MOS=f'wig_{wid}_mask.png', cutout=True, double_sided=True)


def _mirror(ob, side):
    import bmesh
    bm = bmesh.new()
    bm.from_mesh(ob.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], dist=1e-5, plane_co=(side * .002, 0, 0), plane_no=(side, 0, 0), clear_inner=True)
    g = bm.verts[:] + bm.edges[:] + bm.faces[:]
    r = bmesh.ops.duplicate(bm, geom=g)
    vs = [v for v in r['geom'] if isinstance(v, bmesh.types.BMVert)]
    for v in vs:
        v.co.x = -v.co.x
    bmesh.ops.reverse_faces(bm, faces=[f for f in r['geom'] if isinstance(f, bmesh.types.BMFace)])
    bm.to_mesh(ob.data)
    bm.free()
