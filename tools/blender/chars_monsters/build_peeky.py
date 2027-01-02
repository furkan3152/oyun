"""Builds PEEKY: hanging suit, foam head, lenses, hands, what is inside; rig, blendshapes, textures (worn and 1996).
Writes the textures into the game folder and peeky_model.blend into scratch for peeky_export.py and peeky_preview.py.
Run: /opt/bl/bin/python build_peeky.py [draft] [nopaint] [parts] [worn]   (the cloth is simulated once and cached, see peeky_suit.py)"""
import sys, pickle, time
sys.path.insert(0, __file__.rsplit('/', 1)[0])
import peeky_suit as S
import peeky_head as H
import peeky_parts as X
import peeky_tex as T
from peeky_rig import *
from scipy.spatial import cKDTree

DRAFT = 'draft' in sys.argv
TEX = os.path.join(OUT, 'Peeky')
os.makedirs(TEX, exist_ok=True)
T0 = time.time()


def log(*a):
    print(f'[{time.time() - T0:6.0f}s]', *a, flush=True)


# ================================================================= the cloth object
def loops(Q, n):
    ed = S.edges(Q)
    be = ed[S.edge_border(Q, ed)]
    # orientation: follow the face winding
    dirn = {}
    for q in Q:
        for a, b in zip(q, np.roll(q, -1)):
            dirn[(int(a), int(b))] = 1
    nx = {}
    for a, b in be:
        a, b = int(a), int(b)
        if (a, b) in dirn:
            nx[a] = b
        else:
            nx[b] = a
    out = []
    left = set(nx)
    while left:
        s = min(left)
        l = [s]
        left.discard(s)
        while nx[l[-1]] in left:
            l.append(nx[l[-1]])
            left.discard(l[-1])
        out.append(np.array(l))
    return [l for l in out if len(l) > 6]


def suit_weights(P0, Q):
    P0 = np.asarray(P0, F)
    x, y, z = P0.T
    ax = np.abs(x)
    W = {}

    def add(b, w):
        W[b] = W.get(b, 0) + w
    arm = T.arm_mask(P0)
    tt, off, d = T.arm_axis(P0)
    l1 = np.linalg.norm(ELB - SHO)
    l2 = l1 + np.linalg.norm(ELB2 - ELB)
    b = .085
    k1, k2 = smooth(l1 - b, l1 + b, tt), smooth(l2 - b, l2 + b, tt)
    top = smooth(-.03, .15, tt)
    L = smooth(-.035, .035, x)
    for s, side in (('L', L), ('R', 1 - L)):
        a = arm * side
        add(f'arm_1_{s}', a * (1 - k1) * top)
        add(f'arm_2_{s}', a * (k1 - k2))
        add(f'arm_3_{s}', a * k2)
        add(f'clavicle_{s}', a * (1 - k1) * (1 - top) * .7)
        add('chest', a * (1 - k1) * (1 - top) * .3)
    body = 1 - arm
    g = smooth(1.21, .98, z)
    kn = smooth(KNEE[2] + .10, KNEE[2] - .10, z)
    ft = .32 * smooth(.24, .06, z)
    L2 = smooth(-.03, .03, x)
    for s, side in (('L', L2), ('R', 1 - L2)):
        a = body * g * side
        add(f'leg_1_{s}', a * (1 - kn))
        add(f'leg_2_{s}', a * kn * (1 - ft))
        add(f'foot_{s}', a * kn * ft)
    tr = body * (1 - g)
    e = [smooth(c - w, c + w, z) for c, w in ((SP1[2] + .03, .09), (SP2[2], .10), (CHEST[2] - .02, .09))]
    nk = smooth(-.055, .01, (P0 - S.NECKO.astype(F)) @ S.NECKN.astype(F)) * .55 * (z > 1.75)
    add('hips', tr * (1 - e[0]))
    add('spine_01', tr * (e[0] - e[1]))
    add('spine_02', tr * (e[1] - e[2]))
    up = tr * e[2]
    cl = smooth(.06, .17, ax) * smooth(1.60, 1.74, z) * .75
    add('neck', up * nk)
    add('chest', up * (1 - nk) * (1 - cl))
    for s, side in (('L', x > 0), ('R', x <= 0)):
        add(f'clavicle_{s}', up * (1 - nk) * cl * side)
    # cloth does not bend in lines: spread
    ed = S.edges(Q)
    B = list(W)
    A = np.stack([np.asarray(W[k], float) for k in B], 1)
    dg = np.zeros(len(P0))
    np.add.at(dg, ed.ravel(), 1)
    for _ in range(9):
        N_ = np.zeros_like(A)
        np.add.at(N_, ed[:, 0], A[ed[:, 1]])
        np.add.at(N_, ed[:, 1], A[ed[:, 0]])
        A = .5 * A + .5 * N_ / dg[:, None]
    return B, A / A.sum(1, keepdims=True)


def cloth_part():
    """suit + head cover as one skin. Returns the part, its per-vertex tables and the two finished cloths."""
    d, d96 = S.cached(), S.cached(clean=True)
    P0, P, Q, kind = (np.asarray(d[k]) for k in ('rest', 'P', 'Q', 'kind'))
    P96 = np.asarray(d96['P'])
    assert len(P96) == len(P) and np.array_equal(d96['Q'], Q)
    B, W = suit_weights(P0, Q)
    cl, cl96 = X.Cloth(P, Q, P0), X.Cloth(P96, Q, P0)
    n = len(P)
    faces = [tuple(int(i) for i in q) for q in Q]
    R = [P.astype(float)]
    R0, R96 = [P0.astype(float)], [P96.astype(float)]
    Wr = [W]
    ins = [np.zeros(n)]
    hemf = []
    c0, _ = S.cut(P0)
    cutP = [c0]
    m = n
    for l in loops(Q, n):
        k = int(np.bincount(kind[l]).argmax())
        sd = np.sign(P0[l, 0].mean())
        ax = {1: -S.NECKN, 2: -S.CUFFN * SX(sd), 3: A_(0, 0, 1)}[k]
        steps = {1: [(.004, -.002), (.009, .008), (.012, .050)], 2: [(.004, -.002), (.007, .006), (.009, .055)], 3: [(.005, -.003), (.010, .008), (.016, .070)]}[k]
        prev = l
        for j, (r, u) in enumerate(steps):
            cur = np.arange(m, m + len(l))
            for A, src in ((R, P), (R96, P96), (R0, P0)):
                q = src[l].astype(float)
                c = q.mean(0)
                v = q - c
                v -= np.outer(v @ ax, ax)
                v /= np.linalg.norm(v, axis=1, keepdims=True) + 1e-9
                A.append(q - v * r + ax * u)
            cutP.append(c0[l] + ax * u * 1.2)
            Wr.append(W[l])
            ins.append(np.full(len(l), 0. if j == 0 else 1.))
            for i in range(len(l)):
                e = (i + 1) % len(l)
                faces.append((int(prev[e]), int(prev[i]), int(cur[i]), int(cur[e])))
                hemf.append((len(faces) - 1, k, sd))
            m += len(l)
            prev = cur
    suit = dict(P=np.concatenate(R), P0=np.concatenate(R0), P96=np.concatenate(R96), W=np.concatenate(Wr), ins=np.concatenate(ins), cut=np.concatenate(cutP), F=faces, n=n)
    # ---- head
    cv = H.cover()
    H.MODE['clean'] = True
    cv96 = H.cover()
    H.MODE['clean'] = False
    assert len(cv['P']) == len(cv96['P'])
    nh = len(cv['P'])
    ns = len(suit['P'])
    P_ = np.concatenate([suit['P'], cv['P']])
    fs = suit['F'] + [tuple(int(i) + ns for i in f) for f in cv['F']]
    part = Part(P_, fs, 'fur')
    BB = B + ['head']
    A = np.zeros((ns + nh, len(BB)))
    A[:ns, :len(B)] = suit['W']
    A[ns:, -1] = 1
    part.W = {b: A[:, i].astype(F) for i, b in enumerate(BB)}
    HK = H.shape_keys(cv)
    for k in H.KEYS:
        part.keys[k] = np.concatenate([suit['P'], HK[k]]).astype(F)
    part.keys['suit_1996'] = np.concatenate([suit['P96'], cv96['P']]).astype(F)
    tag = cv['tag']
    tb = dict(P0=np.concatenate([suit['P0'], cv['P']]).astype(F), P96=part.keys['suit_1996'], head=np.concatenate([np.zeros(ns), np.ones(nh)]).astype(F),
              ins=np.concatenate([suit['ins'], np.isin(tag, (3, 4, 6, 7, 8)) * 1.0]).astype(F), cut=np.concatenate([suit['cut'], cv['P'] + A_(0, 0, 1)]))
    # ---- charts
    ch = np.zeros(len(fs), int)
    sc = np.ones(len(fs), F)
    C = np.array([tb['P0'][list(f)].mean(0) for f in fs])
    nq = len(Q)
    c = C[:nq]
    arm = T.arm_mask(c.astype(F)) > .5
    tt, off, _ = T.arm_axis(c.astype(F))
    fr = c[:, 1] < T.LEGY(c[:, 2])
    sd = c[:, 0] > 0
    leg = c[:, 2] < T.CROTCH + .01
    ch[:nq] = np.where(arm, 10 + 2 * sd + (off[:, 1] < 0), np.where(leg, 20 + 2 * sd + fr, 30 + fr + 2 * sd * ~fr))
    for i, k, s in hemf:
        ch[i] = 40 + 3 * k + int(s > 0)
        sc[i] = .42
    t = tag
    for i, f in enumerate(cv['F']):
        j = len(suit['F']) + i
        tg = [t[v] for v in f]
        ph, th, _ = H.polar(np.mean([cv['P'][v] for v in f], 0))
        if any(g in (3, 4, 6, 7, 8) for g in tg):
            ch[j] = 100 + max(tg) * 10 + (int(ph > 0) if 6 in tg else 0) + (cv['side'][f[0]] > 0) * 3 * (3 in tg)
            sc[j] = .5
        else:
            w = 0 if -44 <= ph < 45 else 1 if 45 <= ph < 106 else 2 if ph >= 106 else 3 if ph < -105 else 4
            ch[j] = 200 + w * 2 + (th > H.smile_theta(ph))
            sc[j] = 1.38
    return part, tb, ch, sc, cv, cv96, cl, cl96, (B, W)


# ================================================================= the rest
def to_1996(p, q):
    p.keys['suit_1996'] = np.asarray(q, F)
    return p


def collar(cl, cl96, B, W):
    """the cloth has one side only: where one looks into the neck there is a dark lining, closed at the bottom"""
    z0 = 1.60
    use = np.array([cl.R[q][:, 2].min() > z0 and np.abs(cl.R[q][:, 0]).max() < .175 for q in cl.Q])
    ix = np.unique(cl.Q[use])
    mp = np.full(len(cl.P), -1)
    mp[ix] = np.arange(len(ix))
    p = Part(cl.P[ix] - cl.N[ix] * .004, [tuple(int(mp[v]) for v in q[::-1]) for q in cl.Q[use]], 'jersey', tag='open')
    p.W = {b: W[ix, k].astype(F) for k, b in enumerate(B) if W[ix, k].max() > .004}
    to_1996(p, cl96.P[ix] - cl96.N[ix] * .004)
    low = p.P[(cl.R[ix][:, 2] < z0 + .03)]
    c, m = low.mean(0), 20
    a = np.linspace(0, 2 * np.pi, m, endpoint=False)
    ra = np.arctan2(low[:, 1] - c[1], low[:, 0] - c[0])
    rr = np.hypot(low[:, 1] - c[1], low[:, 0] - c[0])
    R = np.array([rr[np.argsort(np.abs((ra - q + np.pi) % (2 * np.pi) - np.pi))[:5]].mean() for q in a]) * 1.02
    D = np.concatenate([[c + A_(0, 0, -.02)], c + np.stack([np.cos(a) * R, np.sin(a) * R, 0 * a + .015], 1)])
    d = Part(D, [(0, 1 + i, 1 + (i + 1) % m) for i in range(m)], 'jersey', tag='open')
    d.rigid('chest')
    to_1996(d, D)
    return [p, d]


def groups(cv, cv96, cl, cl96, BW):
    B, W = BW
    tr = cKDTree(cl.P)

    def skin(p):
        d, i = tr.query(p.P, 6)
        w = 1 / (d ** 2 + 1e-6)
        w /= w.sum(1, keepdims=True)
        A = (W[i] * w[..., None]).sum(1)
        if p.tag in ('thread', 'badge'):
            A = np.repeat(A.mean(0, keepdims=True), len(A), 0) * .6 + A * .4
        p.W = {b: A[:, k].astype(F) for k, b in enumerate(B) if A[:, k].max() > .004}
        return p

    def ride(p):
        d, i = tr.query(p.P, 6)
        w = 1 / (d ** 2 + 1e-5)
        w /= w.sum(1, keepdims=True)
        return to_1996(p, p.P + ((cl96.P - cl.P)[i] * w[..., None]).sum(1))

    def gone(p, c):
        return to_1996(p, np.repeat(np.asarray(c, float)[None], len(p.P), 0))
    eyes = []
    # the smile and the head seam
    X.rng = np.random.default_rng(1996)
    trim = X.head_threads()
    X.rng = np.random.default_rng(1996)
    H.MODE['clean'] = True
    t96 = X.head_threads()
    H.MODE['clean'] = False
    for p, q in zip(trim, t96):
        ph, th, r = H.polar(p.P.mean(0))
        if p.mat == 'thread_brown' and abs(ph) < 24 and th < 0:
            to_1996(p, q.P)
        else:
            gone(p, H.FC + A_(0, .02, 0))
    for p in X.repairs(cl):
        skin(p)
        trim.append(gone(p, p.P.mean(0) + .03 * unit(A_(0, 0, p.P.mean(0)[2]) + A_(0, .02, 0) - p.P.mean(0))))
    rb, rb96 = X.ribbon(cl), X.ribbon(cl96)
    for p, q in zip(rb, rb96):
        if p.tag == 'band':
            skin(p)
        trim.append(to_1996(p, q.P))
    for p in X.badge(cl):
        trim.append(ride(skin(p)))
    z = cl.near((0, .30, 1.70))
    for p in X.zipper_pull():
        p.P = p.P + (z[0] + z[1] * .004).astype(F)
        trim.append(ride(p))
    for s in (1, -1):
        trim += X.shoe(s)
    trim.append(X.neck_tube(cl))
    trim += collar(cl, cl96, B, W)
    trim.append(X.foam_shell(cv))
    mouth = X.teeth()
    bag, bag96 = X.mouth_bag(cv), X.mouth_bag(cv96)
    mouth.append(to_1996(bag, bag96.P))
    H.MODE['clean'] = True
    e96 = [H.eye_center(i) for i in (0, 1)]
    H.MODE['clean'] = False
    for i in (0, 1):
        dv = e96[i] - H.eye_center(i)
        eyes += [to_1996(p, p.P + dv) for p in X.lens(i)]
    scr = [gone(p, e96[i] + A_(0, .03, 0)) for i in (0, 1) for p in X.scratches(i)]                # behind the glass and no larger than a point while he is new
    return [('Peeky_Trim', trim), ('Peeky_Hands', [X.hand(1), X.hand(-1)]), ('Peeky_Mouth', mouth), ('Peeky_Eyes', eyes), ('Peeky_Inner', X.inner_face()), ('on the glass', scr)]


# ================================================================= maps
def save(path, im, jpg=False):
    from PIL import Image
    a = (np.clip(im[::-1], 0, 1) * 255 + .5).astype(np.uint8)
    base = path.rsplit('.', 1)[0]
    for e in ('.png', '.jpg'):
        if os.path.exists(base + e):
            os.remove(base + e)
    if jpg:
        Image.fromarray(a, 'RGB').save(base + '.jpg', quality=92, subsampling=0, optimize=True)
    else:
        Image.fromarray(a, 'RGB' if a.shape[2] == 3 else 'RGBA').save(base + '.png', optimize=True)


def vertex_ao(P, N, faces, dist, rays=40, block=None):
    """sky visibility per vertex by ray casting (cosine weighted); block = (P, faces) that also casts shade"""
    from mathutils.bvhtree import BVHTree
    V, Fc = [tuple(p) for p in P.tolist()], [tuple(f) for f in faces]
    if block is not None:
        k = len(V)
        V = V + [tuple(p) for p in block[0].tolist()]
        Fc = Fc + [tuple(i + k for i in f) for f in block[1]]
    t = BVHTree.FromPolygons(V, Fc)
    g = np.random.default_rng(4)
    u, v = (np.arange(rays) + .5) / rays, (np.arange(rays) * .618034) % 1
    r, a = np.sqrt(u * .97), 2 * np.pi * v
    d = np.stack([r * np.cos(a), r * np.sin(a), np.sqrt(1 - r * r)], 1)
    n = N / (np.linalg.norm(N, axis=1, keepdims=True) + 1e-9)
    x = np.cross(n, np.where(np.abs(n[:, 2:3]) < .9, A_(0, 0, 1), A_(1, 0, 0)))
    x /= np.linalg.norm(x, axis=1, keepdims=True) + 1e-9
    y = np.cross(n, x)
    ph = g.random(len(P)) * 6.283
    out = np.zeros(len(P))
    for i in range(len(P)):
        c, s = math.cos(ph[i]), math.sin(ph[i])
        X, Y = x[i] * c + y[i] * s, y[i] * c - x[i] * s
        o = P[i] + n[i] * .0015
        D = d[:, :1] * X + d[:, 1:2] * Y + d[:, 2:] * n[i]
        o = mathutils.Vector(o.tolist())
        q = 0.0
        for w in D.tolist():
            h = t.ray_cast(o, w, dist)[3]
            q += 1 if h is None else (h / dist) ** .7 * .8
        out[i] = q / rays
    return np.clip(out * 1.12, 0, 1).astype(F)


def get(coll, name, w=3):
    a = np.zeros(len(coll) * w, np.float32)
    coll.foreach_get(name, a)
    return a.reshape(-1, w)


def big(fn, n, step=400000):
    rs = [fn(slice(i, i + step)) for i in range(0, n, step)]
    return [np.concatenate([r[k] for r in rs]) for k in range(len(rs[0]))]


def maps(base, R, col, h, metal, rough, ao, dirt, msize, strength=1.0):
    jpg = R.size > 2048
    save(base + '_albedo.png', R.dilate(R.image(col)), jpg)
    save(base + '_normal.png', R.normal_from_height(h, strength).astype(F), jpg)
    m = R.dilate(R.image(np.stack([metal, ao, dirt, 1 - rough], 1).astype(F)))
    k = R.size // msize
    if k > 1:
        m = m.reshape(msize, k, msize, k, 4).mean((1, 3))
    save(base + '_mask.png', m)


def split(ob, name, faces, tris=None):
    import bmesh
    o = ob.copy()
    o.data = ob.data.copy()
    o.name = o.data.name = name
    bpy.context.scene.collection.objects.link(o)
    activate(o)
    sel = np.ones(len(o.data.polygons), bool)
    sel[faces] = False
    o.data.vertices.foreach_set('select', np.zeros(len(o.data.vertices), bool))
    o.data.edges.foreach_set('select', np.zeros(len(o.data.edges), bool))
    o.data.polygons.foreach_set('select', sel)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.context.tool_settings.mesh_select_mode = (False, False, True)
    bpy.ops.mesh.delete(type='FACE')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.delete_loose(use_verts=True, use_edges=True, use_faces=False)      # points no triangle uses would drag every shape along
    bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.material_slot_remove_unused()
    if o.data.shape_keys:
        kb = o.data.shape_keys.key_blocks
        co = np.zeros(len(o.data.vertices) * 3, F)
        kb[0].data.foreach_get('co', co)
        for k in list(kb)[1:]:
            c2 = np.zeros_like(co)
            k.data.foreach_get('co', c2)
            if np.abs(c2 - co).max() < 1e-5:
                o.shape_key_remove(k)
        if len(o.data.shape_keys.key_blocks) == 1:
            o.shape_key_clear()
    return o


def main():
    reset()
    log('cloth')
    fur, tb, chart, scale, cv, cv96, cl, cl96, BW = cloth_part()
    log('parts')
    G = groups(cv, cv96, cl, cl96, BW)
    rig = skeleton(H.eye_frames())
    M = {'fur': flat_material('mat_peeky_fur', (.62, .50, .30), .95), 'parts': flat_material('mat_peeky_parts', (.5, .5, .5)), 'porcelain': flat_material('mat_peeky_porcelain', (.75, .68, .52), .3),
         'glass': glass_material('mat_peeky_glass'), 'rec': flat_material('emi_rec', (.5, .02, .02), .4)}
    mm = {'fur': M['fur'], 'glass': M['glass'], 'emi_rec': M['rec'], 'porcelain': M['porcelain'], 'inner': M['porcelain'], 'inner_eye': M['porcelain']}
    allp = [p for _, ps in G for p in ps]
    for p in allp:
        mm.setdefault(p.mat, M['parts'])
    keys = fur.keys
    fur.keys = {}
    # unwrap the uncut cloth, not the folds
    real = fur.P
    fur.P = tb['cut'].astype(F)
    fo, _ = build_object('Peeky_Fur', [fur], mm)
    log('uv fur', len(fur.F))
    unwrap(fo, fchart=chart, margin=.002, fscale=scale)
    fur.P = real
    fo.data.vertices.foreach_set('co', real.ravel())
    fo.data.update()
    for nm, me_ in (('worn', real), ('new', tb['P96'])):
        fo.data.vertices.foreach_set('co', me_.ravel())
        fo.data.update()
        tb['N' if nm == 'worn' else 'N96'] = vnormals(fo.data).copy()
    fo.data.vertices.foreach_set('co', tb['P0'].ravel())
    fo.data.update()
    tb['N0'] = vnormals(fo.data).copy()
    fo.data.vertices.foreach_set('co', real.ravel())
    fo.data.update()
    gid = np.concatenate([[g] * len(ps) for g, (_, ps) in enumerate(G)]).astype(int)
    late = gid == 5                                          # came after the textures of 1996: borrows a place in them instead of moving everything else
    gid[late] = 3
    G = G[:3] + [(G[3][0], G[3][1] + G[5][1]), G[4]]
    po, pa = build_object('parts', allp, mm)
    open_ = np.array([p.mat in ('throat', 'foam') or p.tag == 'open' for p in allp])[pa['fpid']]
    fn = lambda: get(po.data.polygons, 'normal')
    want = fn()
    fix_normals(po)
    turn = open_ & ((fn() * want).sum(1) < 0)                 # open sheets keep the side they were built for
    po.data.polygons.foreach_set('select', turn)
    activate(po)
    bpy.context.tool_settings.mesh_select_mode = (False, False, True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.flip_normals()
    bpy.ops.object.mode_set(mode='OBJECT')
    assert ((fn() * want).sum(1)[open_] > 0).all()
    dens = {'tooth': 1.5, 'porcelain': 1.25, 'barrel': 2.0, 'badge': 2.4, 'satin': 1.15, 'throat': .3, 'foam': .28, 'jersey': .45, 'glass': .1, 'emi_rec': .3, 'lens_inner': .8, 'blade': .9, 'metal': 1, 'gum': 1.0,
            'leather': .9, 'sock': .4, 'inner': 1.25, 'inner_eye': 1.2}
    fs = np.array([dens.get(p.mat, .85) for p in allp])[pa['fpid']]
    log('uv parts', len(pa['fpid']))
    lf = late[pa['fpid']]
    unwrap(po, angle=60, margin=.0012, fscale=fs, skip=lf)
    uv = get_uv(po.data)
    lt = np.array([p.loop_total for p in po.data.polygons])
    fp = np.repeat(np.array([p.mat == 'thread_white' for p in allp])[pa['fpid']] & ~lf, lt)
    uv[np.repeat(lf, lt)] = uv[np.nonzero(fp)[0][:4]].mean(0)                          # the middle of one face of the white thread
    po.data.uv_layers.active.data.foreach_set('uv', uv.ravel())
    pn_all = vnormals(po.data).copy()
    ntri = lambda o: (o.data.calc_loop_triangles(), len(o.data.loop_triangles))[1]
    log('triangles: fur', ntri(fo), 'parts', ntri(po), {g: sum(sum(len(f) - 2 for f in p.F) for p in ps) for g, ps in G})
    if 'nopaint' not in sys.argv:
        SF, SP = (1024, 1024) if DRAFT else (4096, 2048)
        log('ao')
        names = [p.mat for p in allp]
        # the parts are shaded on their own; the suit without them
        ff = fur.F
        aof = vertex_ao(real, tb['N'], ff, .22)
        aof96 = vertex_ao(tb['P96'], tb['N96'], ff, .22)
        aop = vertex_ao(pa['P'], pn_all, [tuple(q.vertices) for q in po.data.polygons], .05)
        log('ao done')
        nd = lambda q: q / (np.linalg.norm(q, axis=1, keepdims=True) + 1e-9)
        for clean in () if 'parts' in sys.argv else (False,) if 'worn' in sys.argv else (False, True):            # `parts`: the fur maps on disk are still right; `worn`: only the 1996 ones are
            sz = SF if not clean else min(SF, 2048)
            Rf = Raster(fo.data, sz)
            a = np.clip(Rf.attr(aof96 if clean else aof), 0, 1).astype(F)
            log('paint fur', sz, clean, len(a))
            Pv, Nv = (tb['P96'], tb['N96']) if clean else (real, tb['N'])
            tv, bc, ti = Rf.tv, Rf.bc, Rf.ti

            def at(A, s):
                t = tv[ti[s]]
                u, v = bc[s, 0], bc[s, 1]
                w = np.stack([1 - u - v, u, v], 1)
                return (A[t] * (w[..., None] if A.ndim == 2 else w)).sum(1).astype(F)
            col, h, ro, di, me = big(lambda s: T.paint_fur(at(Pv, s), nd(at(Nv, s)), at(tb['P0'], s), nd(at(tb['N0'], s)), at(tb['head'], s), at(tb['ins'], s), a[s], clean), len(a))
            maps(os.path.join(TEX, 'peeky_fur' + ('_1996' if clean else '')), Rf, col, h, me.astype(F), ro, a, di, min(sz, 2048), .85)
            del Rf, col, h, ro, di, me
        Rp = Raster(po.data, SP)
        ap = np.clip(Rp.attr(aop), 0, 1).astype(F)
        pid = Rp.face(pa['fpid'])
        pc, pl, pu, pn = (Rp.attr(k) for k in (pa['P'], pa['L'], pa['U'], pn_all))
        for clean in (False,) if 'worn' in sys.argv else (False, True):
            log('paint parts', clean)
            col, h, me, ro, di = big(lambda s: T.paint_parts(names, pid[s], pc[s], nd(pn[s]), pl[s], pu[s], ap[s], clean), len(pc))
            maps(os.path.join(TEX, 'peeky_parts' + ('_1996' if clean else '')), Rp, col, h, me, ro, ap, di, SP)
        # ---- vertex colours: R fur length, G occlusion, B matting and dirt
        f = T.fields(real, tb['N'], tb['P0'], tb['N0'], tb['head'], False, tb['ins'])
        va = aof
        set_colors(fo, np.stack([f['R'], va, np.clip(.65 * f['mat'] + .35 * f['hem'] + .3 * f['tide'] + .3 * f['eye'], 0, 1), f['day']], 1))            # A: the length it had in 1996, see _FurNew in OwChar.hlsl
        vp = aop
        set_colors(po, np.stack([0 * vp, vp, 0 * vp, 0 * vp + 1], 1))
    # ---- blendshapes of the cloth
    fo.shape_key_add(name='Basis')
    for k, q in keys.items():
        sk = fo.shape_key_add(name=k)
        sk.data.foreach_set('co', np.asarray(q, F).ravel())
        sk.value = 0
    log('split, bind')
    rig.build()
    obs = [fo]
    for g, (nm, _) in enumerate(G):
        obs.append(split(po, nm, np.nonzero(gid[pa['fpid']] == g)[0]))
    bpy.data.objects.remove(po)
    tot = 0
    for o in obs:
        rig.bind(o)
        a = o.data.attributes.get('uv_seam')
        if a:
            o.data.attributes.remove(a)
        t = ntri(o)
        tot += t
        log('  ', o.name, 'tris', t, 'verts', len(o.data.vertices), 'keys', [k.name for k in o.data.shape_keys.key_blocks][1:] if o.data.shape_keys else [], 'mats', [m.name for m in o.data.materials])
    log('total', tot)
    pickle.dump(rig_state(rig), open(TMP + '/peeky_rig.pkl', 'wb'))
    bpy.ops.wm.save_as_mainfile(filepath=TMP + '/peeky_model.blend', compress=False)
    log('saved')


if __name__ == '__main__':
    main()
