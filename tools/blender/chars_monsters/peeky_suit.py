"""The suit: a home-made fake fur overall, cut for somebody wider and shorter, hanging on a thin figure.
A loose shape is meshed, then dropped with Blender's cloth solver over the figure, shoes and floor, in the pose he stands in.
Gravity makes the folds; elastic at the cuffs, extra length in the legs and self collision make the bunching."""
from peeky_rig import *

N1 = Noise(11)
rng = np.random.default_rng(1996)


def seg(P, a, b):
    """closest parameter and distance to a segment"""
    ab = np.asarray(b, F) - np.asarray(a, F)
    q = P - np.asarray(a, F)
    t = np.clip(q @ ab / (ab @ ab), 0, 1)
    return t, np.linalg.norm(q - t[:, None] * ab, axis=1)


def loft(P, C, sub=8, k=.02):
    """union of sections (centre, half width x, half depth) along a mostly vertical centre line"""
    C = np.asarray(C, float)
    X = np.concatenate([2 * C[:1] - C[1:2], C, 2 * C[-1:] - C[-2:-1]])
    pts = []
    for i in range(1, len(X) - 2):
        for t in np.linspace(0, 1, sub, endpoint=False):
            a, b, c, d = X[i - 1:i + 3]
            pts.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    pts.append(X[-2])
    pts = np.array(pts, F)
    out = np.full(len(P), 1e3, F)
    for a, b in zip(pts[:-1], pts[1:]):
        ab = b[:3] - a[:3]
        t = np.clip((P - a[:3]) @ ab / (ab @ ab), 0, 1)
        q = P - a[:3] - t[:, None] * ab
        rx = a[3] + (b[3] - a[3]) * t
        ry = a[4] + (b[4] - a[4]) * t
        r = np.sqrt((q[:, 0] / rx) ** 2 + (q[:, 1] / ry) ** 2 + (q[:, 2] / np.minimum(rx, ry)) ** 2)
        out = np.minimum(out, (r - 1) * np.minimum(rx, ry))
    return out


# ------------------------------------------------------------ what is inside
def f_inner(P):
    """thin shop figure: hollow ribs, knobs for shoulders, broomstick limbs"""
    ax = P.copy()
    ax[:, 0] = np.abs(ax[:, 0])
    a = cone(P, HIPS + A_(0, 0, -.03), SP1, .118, .088, flat=((0, 1, 0), .74))
    a = smin(a, cone(P, SP1, SP2 + A_(0, -.01, 0), .078, .096, flat=((0, 1, 0), .72)), .04)
    a = smin(a, cone(P, SP2 + A_(0, -.01, 0), CHEST + A_(0, -.02, 0), .100, .118, flat=((0, 1, 0), .70)), .04)
    a = smin(a, cone(P, CHEST + A_(0, -.02, .02), NECK, .085, .052), .04)
    a = smin(a, cone(P, NECK, HEAD, .050, .046), .02)
    a = smin(a, cone(ax, (.03, .01, 1.795), SHO + A_(0, 0, .016), .036, .034), .02)
    a = np.minimum(a, cone(ax, SHO, ELB, .037, .034))
    a = np.minimum(a, cone(ax, ELB, ELB2, .034, .031))
    a = np.minimum(a, cone(ax, ELB2, WRI, .031, .028))
    a = smin(a, cone(ax, HIP + A_(.01, 0, .02), KNEE, .066, .043), .03)
    a = np.minimum(a, cone(ax, KNEE, ANK, .043, .036))
    return a


# ------------------------------------------------------------ the pattern, before gravity
def f_suit(P):
    ax = P.copy()
    ax[:, 0] = np.abs(ax[:, 0])
    T = [(0, -.118, 1.912, .102, .100), (0, -.070, 1.848, .122, .126), (0, -.004, 1.80, .200, .142), (0, .026, 1.71, .214, .172), (0, .030, 1.58, .194, .188), (0, .010, 1.44, .196, .200),
         (0, -.010, 1.30, .212, .204), (0, -.014, 1.18, .218, .194), (0, -.006, 1.12, .200, .165)]
    a = loft(P, T)
    L = [(.118, .000, 1.16, .112, .140), (.128, -.014, 1.00, .098, .118), (.134, -.034, .84, .090, .104), (.138, -.046, .68, .088, .099), (.147, -.026, .45, .086, .096), (.156, -.004, .25, .094, .104), (.162, -.012, .02, .108, .126)]
    a = smin(a, loft(ax, L), .022)
    e1, e2 = ELB, ELB2
    c = ELB2 + (WRI - ELB2) * .60
    arm = tube(ax, [SHO + A_(-.05, .012, -.025), SHO + (e1 - SHO) * .38, e1, e1 + (e2 - e1) * .5, e2, ELB2 + (WRI - ELB2) * .34, c, c + (WRI - ELB2) * .3], [.105, .088, .074, .073, .074, .072, .052, .048], sub=4)
    a = smin(a, arm, .012 + .022 * smooth(1.58, 1.70, P[:, 2]))
    return a


CUFF = ELB2 + (WRI - ELB2) * .60
CUFFN = unit(WRI - ELB2)
NECKN = unit(HEAD - NECK)
NECKO = A_(0, -.106, 1.895)


def pattern(h=.0190):
    P, Q = surface_nets(f_suit, (-.62, -.32, .03), (.62, .34, 2.0), h, relax=8)
    ax = P * A_(1, 1, 1)
    ax[:, 0] = np.abs(ax[:, 0])
    dn = (P - NECKO) @ NECKN                       # beyond the neck hole
    dc = np.where(ax[:, 0] > .33, (ax - CUFF) @ CUFFN, -1)
    dh = .046 - P[:, 2]
    dead = (dn > 0) | (dc > 0) | (dh > 0)
    Q = Q[~dead[Q].any(1)]
    # keep the big component
    from scipy.sparse import coo_matrix
    from scipy.sparse.csgraph import connected_components
    e = np.concatenate([Q[:, [0, 1]], Q[:, [1, 2]], Q[:, [2, 3]]])
    n, lab = connected_components(coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), shape=(len(P), len(P))), directed=False)
    Q = Q[lab[Q[:, 0]] == np.bincount(lab[Q[:, 0]]).argmax()]
    ids, inv = np.unique(Q, return_inverse=True)
    Q = inv.reshape(-1, 4)
    P, dn, dc, dh = P[ids], dn[ids], dc[ids], dh[ids]
    B = boundary(Q, len(P))
    ax = P.copy()
    ax[:, 0] = np.abs(ax[:, 0])
    # straighten the three kinds of hem
    kind = np.zeros(len(P), int)
    for i in np.nonzero(B)[0]:
        d = [-dn[i], -dc[i], -dh[i]]
        k = int(np.argmin(np.abs(d)))
        kind[i] = k + 1
        if k == 0:
            P[i] -= NECKN * dn[i]
        elif k == 1:
            P[i] -= CUFFN * SX(np.sign(P[i, 0])) * dc[i]
        else:
            P[i, 2] = .046
    # even out the edge loops
    ed = edges(Q)
    be = ed[(kind[ed] > 0).all(1) & edge_border(Q, ed)]
    for _ in range(12):
        s = np.zeros_like(P)
        k = np.zeros(len(P))
        np.add.at(s, be[:, 0], P[be[:, 1]])
        np.add.at(s, be[:, 1], P[be[:, 0]])
        np.add.at(k, be.ravel(), 1)
        m = k > 1
        P[m] += .5 * (s[m] / k[m][:, None] - P[m])
    return P.astype(F), Q, kind


def cut(P, clean=False):
    """positions of the uncreased cloth: longer legs and sleeves, a front that was never meant to bend"""
    P = np.asarray(P, float)
    R = P.copy()
    z, ax = P[:, 2], np.abs(P[:, 0])
    arm = smooth(.205, .255, ax - .22 * np.clip((1.55 - z) / 1.0, 0, 1)) * (z < 1.74) * (z > .55)
    k = .35 if clean else 1.0
    leg = np.interp(z, [.04, .30, .60, .80, 1.05], [.20, .135, .060, .030, 0]) * k * (1 - arm)
    front = smooth(.08, -.12, P[:, 1])
    belly = np.interp(z, [1.05, 1.28, 1.44, 1.62], [.105, .085, .040, 0]) * k * front * (1 - arm)
    R[:, 2] -= leg + belly
    # sleeves: pushed up from the cuff, slack at the elbows
    C = [SHO, ELB, ELB2, CUFF]
    ln = np.cumsum([0] + [np.linalg.norm(b - a) for a, b in zip(C, C[1:])])
    q = np.stack([ax, P[:, 1], z], 1)
    best, tt = np.full(len(P), 9.0), np.zeros(len(P))
    for i, (a, b) in enumerate(zip(C, C[1:])):
        t, d = seg(q, a, b)
        m = d < best
        best = np.where(m, d, best)
        tt = np.where(m, ln[i] + t * (ln[i + 1] - ln[i]), tt)
    ex = np.interp(tt, [0, .30, .46, .58, .80, .95, ln[-1]], [0, .015, .045, .062, .085, .100, .165]) * k * arm
    d = unit(CUFF - SHO)
    R += (ex[:, None] * d) * np.stack([np.sign(P[:, 0]), np.ones(len(P)), np.ones(len(P))], 1)
    more = np.full(len(P), .45 * k)
    return R, more


def edges(Q):
    e = np.concatenate([Q[:, [0, 1]], Q[:, [1, 2]], Q[:, [2, 3]], Q[:, [3, 0]]])
    return np.unique(np.sort(e, 1), axis=0)


def edge_border(Q, ed):
    e = np.sort(np.concatenate([Q[:, [0, 1]], Q[:, [1, 2]], Q[:, [2, 3]], Q[:, [3, 0]]]), 1)
    n = Q.max() + 1
    u, c = np.unique(e[:, 0].astype(np.int64) * n + e[:, 1], return_counts=True)
    k = ed[:, 0].astype(np.int64) * n + ed[:, 1]
    return c[np.searchsorted(u, k)] == 1


def boundary(Q, n):
    ed = edges(Q)
    b = np.zeros(n, bool)
    b[ed[edge_border(Q, ed)].ravel()] = True
    return b


def shoe_mesh(side=1, lift=0.0):
    """left shoe in place (the sock is cut off); returns P, F (list), UV per corner"""
    P, Fq, U = DATA['shoe_P'].astype(float), DATA['shoe_F'], DATA['shoe_UV']
    left = P[:, 0] > 0
    fm = left[Fq[:, 0]]
    zmin = P[left][:, 2].min()
    Q = P.copy()
    Q[:, 2] -= zmin
    return Q, Fq[fm], U[fm]


def add_mesh(name, P, Q):
    me = bpy.data.meshes.new(name)
    me.from_pydata(np.asarray(P, float).tolist(), [], [tuple(int(i) for i in f if i >= 0) for f in Q])
    me.update()
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    return ob


def collider(ob, outer=.006, fr=12):
    ob.modifiers.new('Collision', 'COLLISION')
    c = ob.collision
    c.thickness_outer = outer
    c.thickness_inner = .03
    c.cloth_friction = fr
    c.damping = .6
    c.use_culling = False
    c.use_normal = False


def group(ob, name, w):
    g = ob.vertex_groups.new(name=name)
    w = np.round(np.clip(w, 0, 1), 3)
    for v in np.unique(w[w > 0]):
        g.add(np.nonzero(w == v)[0].tolist(), float(v), 'REPLACE')
    return g


def simulate(frames=90, h=.0190, clean=False, log=True, quality=7, selfcol=True):
    """clean: the same suit on the person it was cut for, 1996"""
    import time
    P, Q, kind = pattern(h)
    reset()
    ob = add_mesh('suit', P, Q)
    f_in = f_inner if not clean else f_person
    ip, iq = surface_nets(f_in, (-.60, -.42, .06), (.60, .30, 2.02), .022, relax=3)
    inn = add_mesh('inner', ip, iq)
    collider(inn, .008, 18)
    import peeky_parts
    for s in (1, -1):
        sp, sf = peeky_parts.shoe_shell(s)
        collider(add_mesh('shoe', sp, sf), .008, 14)
    fl = add_mesh('floor', [(-2, -2, 0), (2, -2, 0), (2, 2, 0), (-2, 2, 0)], [(0, 1, 2, 3)])
    collider(fl, .008, 25)
    z = P[:, 2]
    ax = np.abs(P[:, 0])
    # The suit was cut straight and too long. "Rest" is that cut; the start is the same cloth pushed together on the stooped figure.
    rest, more = cut(P, clean)
    start = P + rng.normal(0, .0012, P.shape)
    ob.shape_key_add(name='Basis')
    k = ob.shape_key_add(name='cut')
    k.value = 0.0
    k.data.foreach_set('co', rest.astype(F).ravel())
    ob.data.vertices.foreach_set('co', start.astype(F).ravel())
    ob.data.shape_keys.key_blocks[0].data.foreach_set('co', start.astype(F).ravel())
    group(ob, 'more', more)
    pin = np.where(kind == 1, 1.0, 0) + np.where(kind == 2, 1.0, 0)
    group(ob, 'pin', pin)
    m = ob.modifiers.new('Cloth', 'CLOTH')
    s = m.settings
    s.quality = quality
    s.mass = .55
    s.air_damping = 1.5
    s.tension_stiffness = s.compression_stiffness = 22
    s.shear_stiffness = 9
    s.bending_stiffness = 11
    s.tension_damping = s.compression_damping = 12
    s.shear_damping = 8
    s.bending_damping = 2.5
    s.vertex_group_mass = 'pin'
    s.pin_stiffness = 1
    s.vertex_group_shrink = 'more'
    s.shrink_min = 0.0
    s.shrink_max = -.10
    s.rest_shape_key = k
    c = m.collision_settings
    c.use_collision = True
    c.collision_quality = 3
    c.distance_min = .006
    c.use_self_collision = selfcol
    c.self_distance_min = .007
    c.self_friction = 6
    sc = bpy.context.scene
    sc.frame_start, sc.frame_end = 1, frames
    m.point_cache.frame_start, m.point_cache.frame_end = 1, frames
    t = time.time()
    dg = bpy.context.evaluated_depsgraph_get()
    for f in range(1, frames + 1):
        sc.frame_set(f)
        if log and f % 10 == 0:
            e = ob.evaluated_get(bpy.context.evaluated_depsgraph_get())
            co = np.zeros(len(P) * 3, F)
            e.data.vertices.foreach_get('co', co)
            print(f, round(time.time() - t, 1), 's', 'low', co[2::3].min(), flush=True)
    e = ob.evaluated_get(bpy.context.evaluated_depsgraph_get())
    co = np.zeros(len(P) * 3, F)
    e.data.vertices.foreach_get('co', co)
    return P, co.reshape(-1, 3), Q, kind


def f_person(P):
    """1996: an ordinary dancer inside, foam padding at the belly, everything filled"""
    return f_suit(P) + .022


def finish(a):
    """after the simulation: the jitter of single threads out, the folds stay; the gusset between the legs lies flat"""
    P, Q, kind = a['P'].astype(float), a['Q'], a['kind']
    e = edges(Q)
    dg = np.maximum(np.bincount(e.ravel(), minlength=len(P)), 1)[:, None]
    fix = kind > 0

    def lap(X):
        s = np.zeros_like(X)
        np.add.at(s, e[:, 0], X[e[:, 1]])
        np.add.at(s, e[:, 1], X[e[:, 0]])
        return s / dg - X
    for i in range(3):
        for k in (.5, -.45):
            d = lap(P) * k
            d[fix] = 0
            P = P + d
    m = np.exp(-(P[:, 0] / .080) ** 2 - ((P[:, 2] - .945) / .095) ** 2)
    m[fix] = 0
    for i in range(26):
        P = P + lap(P) * .6 * m[:, None]
    P[:, 1] += .010 * m * (P[:, 1] < 0)
    r = {k: a[k] for k in ('rest', 'Q', 'kind')}
    r['P'] = P.astype('f4')
    return r


def cached(clean=False, **k):
    if os.environ.get('PEEKY_FAST'):                       # coarse cloth for quick tests
        return finish(np.load(os.path.join(TMP, 'suit_fast.npz')))
    p = os.path.join(TMP, 'suit_1996.npz' if clean else 'suit.npz')
    if not os.path.exists(p):
        a = simulate(clean=clean, **k)
        np.savez_compressed(p, rest=a[0], P=a[1], Q=a[2], kind=a[3])
    return finish(np.load(p))


if __name__ == '__main__':
    import sys
    if 'fast' in sys.argv:
        r = simulate(80, .022, quality=6)
        np.savez_compressed(os.path.join(TMP, 'suit_fast.npz'), rest=r[0], P=r[1], Q=r[2], kind=r[3])
    else:
        cached('1996' in sys.argv)
