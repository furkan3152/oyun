"""The eight contestants, the damaged figure and the display base."""
import json, os
import numpy as np
import bpy, bmesh, mathutils
from mq import *
import mh, skel, sculpt, figure, paint, specs, poses, hair, wear, kit, assemble, locks
import build as bd

NV = sculpt.NV


# ------------------------------------------------------------------ contestants: own head, the shop's body
def portrait(i):
    """body of the shop's standard figure with the contestant's head grown onto its neck"""
    c = specs.CONTESTANTS[i]
    base = specs.BASE[c['base']]
    P0 = figure.body(base)
    S = figure.seams(P0)
    Pc = figure.body(dict(base, body={**base['body'], 'age': c['age'], 'race': c['race'], 'weight': c['weight']}, face=c['face']))
    co, no = S['neck']
    no = np.asarray(no, float) / np.linalg.norm(no)
    d = (P0 - co) @ no
    near = (np.abs(d[:NV]) < .02) & (np.linalg.norm(P0[:NV] - co, axis=1) < .12)
    Pc = Pc + (P0[:NV][near].mean(0) - Pc[:NV][near].mean(0))
    hd = np.linalg.norm(P0 - co, axis=1) < .45
    m = smooth(.006, .050, d) * hd
    return P0 * (1 - m)[:, None] + Pc * m[:, None], S, c


def reskin(src, dst, old, new, size):
    """the standard body sprayed in another skin tone: chips, dust and stamp stay what they are"""
    from PIL import Image
    a = np.asarray(Image.open(src).convert('RGB').resize((size, size), Image.LANCZOS), np.float32) / 255
    old, new = hexc(old), hexc(new)
    r = a / old
    m = r.mean(-1, keepdims=True)
    dv = np.abs(r / (m + 1e-3) - 1).max(-1, keepdims=True)
    k = smooth(.30, .12, dv)
    q = a / old * new
    out = a * (1 - k) + q * k
    Image.fromarray((np.clip(out, 0, 1) * 255 + .5).astype(np.uint8)).save(dst, quality=90, subsampling=0, optimize=True)


def contestant(i, tex=True):
    P, S, c = portrait(i)
    kind = c['base']
    reset()
    H = hair.Moulded(P, **c['hair']) if c.get('hair') else None
    R = figure.make(P, 'man', S=S, hair=H, head_only=True, low={**figure.LOW, 'Head': c.get('head', figure.LOW['Head'])})
    nm = f'contestant_{i}'
    f = specs.PAINT[kind]
    spec = {**f, **c['paint'], 'hair': H}
    if tex:
        bd.textures(R, kind, nm, spec, parts=('Head',), seed=20 + i, wear=.8, dust=.8)
        reskin(os.path.join(bd.OUTM, f'mannequin_{bd.LETTER[kind]}_body_albedo.jpg'), os.path.join(bd.OUTM, nm + '_body_albedo.jpg'), f['skin'], c['paint']['skin'], 512 if bd.FAST else 1024)
    bd.drop_high(R)
    R['low'].update(bd.take_low(kind, ('Body',))[0])
    if c.get('body'):
        figure.decimate(R['low']['Body'], c['body'])
    bd.log('made', nm)
    mats = {}
    obs = bd.common(R, nm, kind, mats, number=i)
    b = f'mannequin_{bd.LETTER[kind]}_body'
    mats[f'mat_{nm}_body'] = dict(BC=nm + '_body_albedo.jpg', N=b + '_normal.png', MOS=b + '_mask.png')
    a, sh = specs.OUTFIT[i]
    cl = bd.dress(R, obs, a, mats, bd.OUTM, tex)
    obs += cl
    if sh.startswith('shoes'):
        obs += bd.dress(R, obs, sh, mats, bd.OUTM, tex)
    else:
        obs.append(bd.pumps(R, sh))
    if c.get('glasses'):
        obs.append(kit.glasses(R, bd.mat('mat_mannequin_trim'), **c['glasses']))
    if i == 7:
        obs.append(kit.brooch(R, cl, bd.mat('mat_mannequin_trim')))
    sash, _ = kit.sash(R, cl + [R['low']['Body']], bd.mat('mat_sash'), row=i - 1, shoulder=1 if i == 7 else -1)
    mats['mat_sash'] = bd.ent('mannequin_sash', 'png', double_sided=True)
    obs.append(sash)
    if c.get('wig'):
        w = c['wig']
        wid = c['name'].lower()
        if w.get('style'):
            o = locks.wig(R['P'], R['eyes'], bd.mat('mat_wig_' + wid), w['style'])
            if tex:
                locks.texture(os.path.join(bd.OUTM, 'wig_' + wid), w['c'], 1024, **w.get('tex', {}))
            e = bd.ent('wig_' + wid, 'png', cutout=True, double_sided=True)
        else:
            left = 14900 - sum(tris(o.data) for o in obs)
            o, e = wear.wig(w['name'], R, bd.OUTM, wid, bd.mat('mat_wig_' + wid), w['c'], w.get('k', .75), target=max(left, 1910), textures=tex)
        mats['mat_wig_' + wid] = e
        obs.append(o)
    bd.finish(f'Contestant_{i}', R, obs, mats, [('pose_' + c['pose'], c['pose'])], number=i, person=c['name'].title(), dressed=[a, sh])


# ------------------------------------------------------------------ the damaged one
class Damage:
    """a knocked-in temple and cheekbone, lost lacquer over plaster, fingers broken to the wire, one hand gone, something dark that ran down inside and out"""

    def __init__(s, P, B, S):
        s.P, s.B, s.S = P, B, S
        s.k = k = P[:NV, 2].max() / 1.8
        s.nz = paint.Noise(77)
        e = (mh.joint(P, 'l-eye'))
        F, _ = mh.faces('body')
        from mathutils.bvhtree import BVHTree
        s.bv = BVHTree.FromPolygons(P[:NV].tolist(), [tuple(f) for f in F])
        o = np.array([0, mh.joint(P, 'head')[1] - .015 * k, e[2] + .018 * k])
        d = np.array([.90, -.42, .20])
        d /= np.linalg.norm(d)
        h = s.bv.ray_cast(mathutils.Vector(o + d * .5), mathutils.Vector(-d))
        s.c, s.n = np.array(h[0]), d
        s.x = np.cross((0, 0, 1), d)
        s.x /= np.linalg.norm(s.x)
        s.y = np.cross(d, s.x)
        # patches where only the lacquer went: (centre on the body, radius)
        L, R_ = B['LeftUpperArm'][1], B['RightLowerArm'][1]
        W = B['RightHand'][1]
        s.patch = [(R_ + (W - R_) * .42 + (0, -.03 * k, .01), .062 * k), (B['LeftUpperLeg'][1] + (.05 * k, -.08 * k, -.05 * k), .070 * k), (B['LeftLowerLeg'][1] + (0, -.05 * k, .015 * k), .040 * k), (B['RightUpperArm'][1] + (-.02 * k, -.03 * k, .03 * k), .045 * k), (B['RightLowerLeg'][1] * .35 + B['RightFoot'][1] * .65 + (0, -.05 * k, 0), .034 * k)]

    def hole(s, V):
        """< 0 inside the hole; metres"""
        q = V - s.c
        u, v, w = q @ s.x, q @ s.y, q @ s.n
        a = np.arctan2(v, u)
        r = np.hypot(u / 1.0, v / 1.25)
        j = s.nz.fbm(np.stack([np.cos(a) * 1.5, np.sin(a) * 1.5, np.zeros_like(a)], 1) + 5, 1.6, 3) - .5
        z = s.nz.fbm(V, 120, 2) - .5
        rad = (.030 + .030 * j + .008 * np.abs(np.sin(a * 3.5 + 1)) + .006 * z) * s.k
        return np.where(w < -.05 * s.k, 1., r - rad)

    def lost(s, V):
        """> 0 where the lacquer has gone and plaster shows; metres"""
        o = np.full(len(V), -1.)
        for c, r in s.patch:
            d = np.linalg.norm(V - c, axis=1)
            q = s.nz.fbm(V + 3, 26, 4) - .5
            o = np.maximum(o, r * (1 + 1.7 * q) * .72 - d)
        return o

    def stain(s, V, N):
        """what ran down from the hole: along the jaw, the neck, the chest"""
        k = s.k
        src = s.c - s.y * .045 * k
        dz = src[2] - V[:, 2]
        # column coordinate round the body axis, drifting towards the middle as the neck narrows
        x = V[:, 0] - np.interp(dz, [0, .10 * k, .17 * k, .30 * k, .60 * k], [src[0] * .98, .050 * k, .040 * k, .062 * k, .070 * k])
        fr = smooth(.35, -.25, N[:, 1])
        w = np.interp(dz, [-.02 * k, .02 * k, .15 * k, .26 * k, .40 * k, .75 * k], [.008, .014, .018, .030, .034, .022]) * k
        ed = s.nz.fbm(np.stack([V[:, 0], V[:, 1], V[:, 2] * .12], 1), 46, 4) - .5
        body_ = smooth(w * 1.15, w * .75, np.abs(x) + ed * .030 * k)
        col = np.stack([V[:, 0] * 1.0, V[:, 1] * .4, np.zeros(len(V))], 1)
        ln = (.16 + .62 * smooth(.38, .74, s.nz.fbm(col, 75, 3)) ** 1.5) * k                         # every run has its own length
        a = body_ * smooth(ln, ln - .05 * k, dz) * smooth(-.012 * k, .006 * k, dz) * fr
        thin = .42 + .50 * s.nz.fbm(col + 9, 160, 2) + .30 * smooth(.10 * k, 0, dz) * s.nz.fbm(V, 40, 3)
        return np.clip(a * thin, 0, 1)

    def hook(s, T, R, part, when):
        n = s.nz
        P = T.P
        if when == 'before':
            return
        sk = (T.part == 0)
        # stain first: it soaked into the lacquer, the plaster drank more of it
        st = s.stain(P, T.N) * sk
        if part == 'Head':
            h = s.hole(P)
            rim = smooth(.016 * s.k, .004 * s.k, h + .010 * s.k * (n.fbm(P + 2, 95, 3) - .5) * 2) * sk
            fr = (.7 + .5 * n.fbm(P, 420, 3))[:, None]
            T.lay(T.col * .62, smooth(.045 * s.k, .008 * s.k, h) * .5 * sk * n.fbm(P, 60, 2) * 1.4)
            T.lay(paint.GESSO * .92 * fr, rim, .14)
            T.h -= 6e-4 * smooth(.1, .8, rim) - 1.6e-4 * n.fbm(P, 520, 2) * rim
            T.lay(paint.FIBRE * .8 * fr, smooth(.0045 * s.k, .001 * s.k, h) * sk, .12)
            # cracks run out from the blow
            q = P - s.c
            a = np.arctan2(q @ s.y, q @ s.x)
            r = np.hypot(q @ s.x, q @ s.y)
            for t0, ln in ((-2.2, .075), (-.9, .055), (.25, .06), (1.25, .085), (2.35, .05)):
                wob = (n.fbm(P + t0, 45, 3) - .5) * .9
                d = np.abs(np.angle(np.exp(1j * (a - t0 - wob)))) * r
                m = smooth(.0009, .0003, d) * smooth(ln * s.k, ln * .7 * s.k, r) * sk * (q @ s.n > -.05)
                T.lay(T.col * .25, m * .9, .2)
                T.h -= 3e-4 * m
        else:
            l = s.lost(P)
            m = smooth(0, .0012, l) * sk
            fr = (.72 + .5 * n.fbm(P, 420, 3))[:, None]
            T.lay(T.col * .55, smooth(-.006, 0, l) * .6 * sk)
            pl = paint.GESSO * .90 * fr
            deep = smooth(.010, .016, l + .010 * (n.fbm(P + 8, 70, 3) - .5)) * sk
            T.lay(pl, m, .13)
            T.lay(paint.FIBRE * 1.05 * fr, deep * .85, .12)
            w = np.minimum(np.abs(((P @ (1, .3, .2)) / .0032) % 1 - .5), np.abs(((P @ (.1, .5, 1)) / .0032) % 1 - .5))
            T.lay(T.col * .6, deep * smooth(.16, .04, w) * .6)                                 # weave of the glass mat
            T.h -= 5.5e-4 * smooth(0, .0014, l) * sk + 4e-4 * deep - 2.4e-4 * n.fbm(P, 420, 3) * m + 1.2e-4 * deep * smooth(.16, .04, w)
        edge = np.clip(4 * st * (1 - st), 0, 1)
        T.lay(hexc('#2b2019'), np.clip(st * .92 + edge * .10, 0, .92), .40)
        T.lay(hexc('#4a3322'), smooth(.02, .35, st) * smooth(.8, .3, st) * .5)
        T.sm += .16 * smooth(.5, .9, st) * n.fbm(P, 20, 2)


def cut_level(ob, f, inside_mat=None):
    """splits the mesh along f = 0 (f of vertices) and removes f < 0. uv and normals are carried along. Returns the boundary loops as point lists"""
    me = ob.data
    cn = np.zeros(len(me.loops) * 3, np.float32)
    me.corner_normals.foreach_get('vector', cn)
    cn = cn.reshape(-1, 3)
    bm = bmesh.new()
    bm.from_mesh(me)
    lay = bm.loops.layers.float_vector.new('cn')
    for fc in bm.faces:
        for l in fc.loops:
            l[lay] = cn[l.index]
    fv = f(np.array([v.co for v in bm.verts]))
    val = {v: x for v, x in zip(bm.verts, fv)}
    new = set()
    for e in list(bm.edges):
        a, b = e.verts
        if val[a] * val[b] < 0:
            t = val[a] / (val[a] - val[b])
            t = min(max(t, .04), .96)
            _, v = bmesh.utils.edge_split(e, a, t)
            val[v] = 0.
            new.add(v)
    for fc in list(bm.faces):
        z = [v for v in fc.verts if v in new]
        if len(z) == 2:
            try:
                bmesh.utils.face_split(fc, z[0], z[1])
            except ValueError:
                pass
    dead = [fc for fc in bm.faces if np.mean([val[v] for v in fc.verts]) < 0]
    bmesh.ops.delete(bm, geom=dead, context='FACES')
    bmesh.ops.triangulate(bm, faces=[fc for fc in bm.faces if len(fc.verts) > 3])
    rim = [(np.array(e.verts[0].co), np.array(e.verts[1].co)) for e in bm.edges if len(e.link_faces) == 1 and e.verts[0] in new and e.verts[1] in new]
    bm.to_mesh(me)
    bm.free()
    q = np.zeros(len(me.loops) * 3, np.float32)
    me.attributes['cn'].data.foreach_get('vector', q)
    me.attributes.remove(me.attributes['cn'])
    q = q.reshape(-1, 3)
    q /= np.linalg.norm(q, axis=1, keepdims=True) + 1e-9
    me.normals_split_custom_set(q.tolist())
    return rim


def damaged(tex=True):
    P = figure.body(specs.BASE['F'])
    reset()
    S = figure.seams(P)
    R = figure.make(P, 'man', S=S)
    k = P[:NV, 2].max() / 1.8
    B = R['B']
    D = Damage(P, B, S)
    f = specs.PAINT['F']
    nm = 'mannequin_d'
    if tex:
        look = {**f['look'], 'gaze': (-6., -3.)}
        bd.textures(R, 'F', nm, {**f, 'skin': '#b9a084', 'gloss': .52, 'yellow': .9, 'look': look}, seed=41, wear=1.9, dust=1.5, hook=D.hook, crack=1.)
    bd.drop_high(R)
    mats = {}
    obs = bd.common(R, nm, 'F', mats)
    h, b = R['low']['Head'], R['low']['Body']
    soup = kit.Soup()
    # head: hole, thickness of the shell, hollow inside
    q0 = verts(h.data)
    _, t0, _ = tri_data(h.data)
    prt = figure.face_attr(h.data)
    skin_ = np.array([prt[p.index] == 0 for p in h.data.polygons])
    rim = cut_level(h, D.hole)
    F, _ = mh.faces('body')
    ce = np.array([0, mh.joint(P, 'head')[1], D.c[2]])
    V, Q = [], []
    for a, c in rim:                                                    # broken edge: 5 mm of plaster and glass mat
        i = len(V)
        for p in (a, c):
            d = (ce - p) / np.linalg.norm(ce - p)
            u = D.nz.fbm(p[None], 180, 2)[0]
            V += [p, p + d * (.0045 + .004 * u) * k + D.n * .001]
        Q += [(i, i + 2, i + 3, i + 1), (i, i + 1, i + 3, i + 2)]
    soup.add(V, Q, 'plaster', 'Head')
    inner = mesh_object('inner', q0, [tuple(t) for t, s_ in zip(t0, skin_) if s_])
    figure.decimate(inner, 620)
    vi, ti = verts(inner.data), tri_data(inner.data)[1]
    n = vnormals(inner.data)
    bpy.data.objects.remove(inner)
    vi = vi - n * (.0065 * k)
    keep = D.hole(vi + n * .0065 * k) > .002 * k
    ti = [tuple(t[::-1]) for t in ti if keep[list(t)].all()]
    soup.add(vi, ti, 'fibre', 'Head')
    # wire armature behind the hole
    c, x, y, nn = D.c, D.x, D.y, D.n
    w = lambda *a: [c + x * p * k + y * q * k + nn * r * k for p, q, r in a]
    for pts in (w((-.050, -.030, -.040), (-.020, -.012, -.022), (.006, .004, -.012), (.020, .030, -.016), (.016, .060, -.045)), w((.030, -.055, -.050), (.012, -.030, -.020), (-.004, -.004, -.004), (-.012, .012, .014), (-.024, .018, .020)), w((-.06, .03, -.05), (-.01, .022, -.026), (.05, .010, -.05))):
        soup.add(*kit.pipe(pts, .0013 * k, 6), 'wire', 'Head')
    # left hand gone: the fitting is left
    co, no = S['Left']
    bz = lambda V_: np.where(np.linalg.norm(V_ - co, axis=1) < .32 * k, (co - V_) @ no + .0004, 1.)
    _drop(b, lambda V_: ((V_ - co) @ no > .0006) & (np.linalg.norm(V_ - co, axis=1) < .32 * k))
    d = np.asarray(no) / np.linalg.norm(no)
    side = np.cross(d, (0, 1, 0))
    side /= np.linalg.norm(side)
    V, Q = kit.pipe([co - d * .002, co + d * .030 * k], .0075 * k, 10)
    soup.add(V, Q, 'steel', 'LeftLowerArm')
    V, Q = kit.pipe([co + d * .022 * k - side * .013 * k, co + d * .022 * k + side * .013 * k], .0022 * k, 6)
    soup.add(V, Q, 'steel', 'LeftLowerArm')
    # right hand: two fingers broken down to the wire
    for fn, at, bone in (('Index', .30, 'Intermediate'), ('Pinky', .55, 'Proximal'), ('Ring', .35, 'Distal')):
        a, e = B['Right' + fn + bone][1], B['Right' + fn + bone][2]
        dr = (e - a) / np.linalg.norm(e - a)
        p0 = a + (e - a) * at
        nd = dr * .9 + np.array((.3, -.2, .2)) * .5
        nd /= np.linalg.norm(nd)
        tip = B['Right' + fn + 'Distal'][2]
        L = np.linalg.norm(tip - p0)
        others = [B['Right' + o + q][j] for o in ('Thumb', 'Index', 'Middle', 'Ring', 'Pinky') if o != fn for q in ('Proximal', 'Intermediate', 'Distal') for j in (1, 2)]

        def fld(V_, a=a, tip=tip, p0=p0, nd=nd, others=np.array(others)):
            ax = tip - a
            t = np.clip((V_ - a) @ ax / (ax @ ax), 0, 1.15)
            me_ = np.linalg.norm(V_ - (a + t[:, None] * ax), axis=1)
            near = me_ < .013 * k
            return np.where(near & ((V_ - a) @ ax > -.2 * (ax @ ax)), -((V_ - p0) @ nd) + .0015 * (D.nz.fbm(V_, 300, 2) - .5), .01)
        r = cut_level(b, fld)
        if not r:
            continue
        pts = np.array([p for s_ in r for p in s_])
        m = pts.mean(0)
        V, Q = [], []
        for u, v in r:
            i = len(V)
            V += [u, v, m + nd * .0014 * k]
            Q += [(i, i + 1, i + 2), (i, i + 2, i + 1)]
        soup.add(V, Q, 'plaster', 'Right' + fn + bone)
        l = min(L * .8, .030 * k)
        s1 = np.cross(dr, (0, 0, 1))
        soup.add(*kit.pipe([m - dr * .004, m + dr * l * .45 + s1 * .001, m + dr * l * .8 + s1 * .004 * k, m + dr * l + s1 * .009 * k + np.array((0, 0, -.004 * k))], .0011 * k, 6), 'wire', 'Right' + fn + bone)
    obs.append(soup.object('Armature_parts', bd.mat('mat_mannequin_trim')))
    # lashes near the hole go with it
    for o in obs:
        if o.name.startswith('Lashes'):
            _drop(o, lambda V_: D.hole(V_) < .004)
    bd.finish('DamagedMannequin', R, obs, mats, bd.ALLCLIPS, missing=['left hand', 'right index, ring and little finger ends'])


def _drop(ob, sel, some=all):
    me = ob.data
    cn = np.zeros(len(me.loops) * 3, np.float32)
    me.corner_normals.foreach_get('vector', cn)
    V = verts(me)
    s = sel(V)
    bm = bmesh.new()
    bm.from_mesh(me)
    lay = bm.loops.layers.float_vector.new('cn')
    cn = cn.reshape(-1, 3)
    for f in bm.faces:
        for l in f.loops:
            l[lay] = cn[l.index]
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if some(s[v.index] for v in f.verts)], context='FACES')
    bm.to_mesh(me)
    bm.free()
    q = np.zeros(len(me.loops) * 3, np.float32)
    me.attributes['cn'].data.foreach_get('vector', q)
    me.attributes.remove(me.attributes['cn'])
    me.normals_split_custom_set(q.reshape(-1, 3).tolist())


# ------------------------------------------------------------------ chrome base
def base(tex=True):
    """round pressed-steel plate, 36 cm, with a rod that holds the right calf of a standing female figure. Origin on the floor between the feet"""
    from scipy.ndimage import gaussian_filter
    reset()
    P = figure.body(specs.BASE['F'])
    B = figure.skeleton(P, figure.seams(P))
    A, T = poses.Poser(B).solve(poses.ALL['stand'])
    Dl, H = skel.fk(B, A, T)
    kn, an = H['RightLowerLeg'], H['RightFoot']
    calf = kn * .42 + an * .58
    rod = calf + np.array((0, .052, 0))
    pr = [(0, .0135), (.030, .0135), (.150, .0105), (.172, .0085), (.1785, .0055), (.180, .002), (.180, 0), (0, 0)]
    n = 48
    V, F, uv, uf = [], [], [], []
    m = len(pr)
    for i in range(n):
        a = 2 * np.pi * i / n
        for r, z in pr:
            V.append((r * np.cos(a), r * np.sin(a), z))
    for i in range(n):
        for j in range(m - 1):
            i2 = (i + 1) % n
            q = [(i, j), (i2, j), (i2, j + 1), (i, j + 1)]
            pts = np.array([V[a * m + b] for a, b in q])
            keep = []
            for w in q:
                if not any(np.allclose(V[w[0] * m + w[1]], V[x[0] * m + x[1]]) for x in keep):
                    keep.append(w)
            if len(keep) < 3:
                continue
            F.append(tuple(a * m + b for a, b in keep))
            uf.append(tuple(range(len(uv), len(uv) + len(keep))))
            for a, b in keep:
                x, y, _ = V[a * m + b]
                s = .245 if j < m - 2 else .10
                c = (.25, .5) if j < m - 2 else (.90, .12)
                uv.append((c[0] + x / .18 * s, c[1] + y / .18 * s * 2))
    pl = mesh_object('Plate', V, F, uf, uv, mats=[bd.mat('mat_chrome')])
    s = kit.Soup()
    up = lambda x, y, z: (x, y, z)
    pts = [up(rod[0], rod[1], .008), up(rod[0], rod[1], calf[2] - .05), up(rod[0], rod[1], calf[2] - .02), up(rod[0], rod[1] - .012, calf[2] - .003), up(rod[0], rod[1] - .045, calf[2])]
    V, F = kit.pipe(pts, .0052, 12)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(np.array(pts), axis=0), axis=1))]
    U = [(.54 + .10 * (j / 12), .04 + .92 * L[i] / L[-1]) for i in range(len(pts)) for j in range(12)]
    s.add(V, F, U, 'x')
    pc = [(0, .030), (.0085, .030), (.0085, .012), (.017, .010), (.0175, .008)]
    V, F, U = [], [], []
    for i in range(16):
        a = 2 * np.pi * i / 16
        for j, (r, z) in enumerate(pc):
            V.append((rod[0] + r * np.cos(a), rod[1] + r * np.sin(a), z + .003))
            U.append((.68 + .12 * i / 16, .1 + .8 * j / 4))
    for i in range(16):
        for j in range(4):
            i2 = (i + 1) % 16
            F.append((i * 5 + j, i2 * 5 + j, i2 * 5 + j + 1, i * 5 + j + 1))
    s.add(V, F, U, 'x')
    th = np.linspace(0, 1, 5)
    V, F = kit.pipe([(rod[0] + .0085, rod[1], .026), (rod[0] + .020, rod[1], .026)], .0028, 8)
    s.add(V, F, np.tile((.74, .5), (len(V), 1)), 'x')
    rd = s.object('Rod', bd.mat('mat_chrome'))
    rd.vertex_groups.clear()
    for o in (pl, rd):
        bm = bmesh.new()
        bm.from_mesh(o.data)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(o.data)
        bm.free()
        activate(o)
        o.data.polygons.foreach_set('use_smooth', np.ones(len(o.data.polygons), bool))
        o.modifiers.new('e', 'EDGE_SPLIT').split_angle = np.radians(40)
        apply_mods(o)
        figure.triangulate(o)
    if tex:
        r = np.random.default_rng(5)
        sz = 1024
        y, x = np.mgrid[0:sz, 0:sz] / sz
        g = lambda a: (lambda q: q / (np.abs(q).max() + 1e-9))(gaussian_filter(r.normal(0, 1, (sz, sz)), a))
        n1, n2, n3 = g(2), g(14), g(60)
        u, v = (x - .25) / .245, (y - .5) / .49
        rr = np.hypot(u, v)
        a_ = np.arctan2(v, u)
        plate = x < .5
        rust = smooth(.42, .78, n1 * .35 + n2 * .55 + .55 * smooth(.80, 1., rr) * plate + .2 * n3 + .15 * ~plate)
        ring = smooth(.03, .0, np.abs(np.hypot((u - .32) / 1.0, (v + .1) / 1.) - .30)) * plate * .5            # where a cup once stood
        col = np.ones((sz, sz, 3)) * hexc('#a9a59c')
        col = mix(col.reshape(-1, 3), hexc('#5c3f28') * (1 + .4 * n1.ravel()[:, None]), rust.ravel() * .9).reshape(sz, sz, 3)
        dust = np.clip(.34 + .5 * n2 + .3 * n3, 0, 1) * plate * smooth(1.02, .85, rr) * .55
        feet = np.maximum(np.exp(-(((u + .45) / .16) ** 2 + ((v + .25) / .5) ** 2) ** 2), np.exp(-(((u - .45) / .16) ** 2 + ((v + .25) / .5) ** 2) ** 2))
        dust = dust * (1 - .85 * feet)
        col = col * (1 - dust[..., None]) + hexc('#8d857a') * dust[..., None]
        me_ = np.clip(1 - rust * .95 - dust * .9, 0, 1)
        sc = smooth(.0, .5, gaussian_filter(r.normal(0, 1, (sz, sz)), (.5, 9)) * 6 - 1.0) * .5
        sm = np.clip(.87 - .22 * np.abs(n2) - .55 * rust - .5 * dust - .15 * sc - .15 * ring, .12, .95)
        save_jpg(os.path.join(bd.OUTM, 'display_base_albedo.jpg'), np.clip(col, 0, 1))
        save_png(os.path.join(bd.OUTM, 'display_base_mask.png'), np.stack([me_, np.ones_like(me_), np.zeros_like(me_), sm], -1)[::2, ::2])
        ht = rust * 2.2 * (1 + .6 * n1) + sc * -.6 + n3 * 3
        gy, gx = np.gradient(ht)
        nn = np.stack([-gx, -gy, np.ones_like(gx)], -1)
        nn /= np.linalg.norm(nn, axis=-1, keepdims=True)
        save_png(os.path.join(bd.OUTM, 'display_base_normal.png'), nn * .5 + .5)
    path = os.path.join(bd.OUTM, 'DisplayBase.fbx')
    export_fbx(path, [pl, rd], None)
    json.dump(dict(materials=dict(mat_chrome=bd.ent('display_base')), facts=dict(triangles={o.name: tris(o.data) for o in (pl, rd)}, note='plate 36 cm, rod to the right calf of the female figure in pose stand; hide Rod for other poses')), open(path[:-4] + '.json', 'w'), indent=1)
    bd.log('DisplayBase', tris(pl.data) + tris(rd.data))
