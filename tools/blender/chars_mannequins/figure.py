"""Assembles one figure: parameters -> body -> pieces -> smooth high version, light game version, uv, baked normal and occlusion."""
import numpy as np
import bpy, bmesh, mathutils
from mq import *
import mh, skel, sculpt, specs

LOW = dict(Head=5000, Torso=2300, Legs=2400, HandL=1250, HandR=1250)          # triangles without caps


def body(spec, face=None):
    """full hm08 vertex array of a figure in metres, on the ground"""
    s = spec
    det = {**s.get('fig', {}), **(face or s['face'])}
    P = mh.shape(detail=det, **s['body'])
    P = sculpt.arch(P, s.get('arch', 0))
    P = mh.ground(P)
    P *= s['height'] / P[:sculpt.NV, 2].max()
    F, _ = mh.faces('body')
    P = sculpt.soften(P, F, s)
    P = crown(P, F)
    return P


def crown(P, F):
    """a clean skull: the hm08 crown is a little faceted"""
    E = edges_of(F)
    eye = (mh.joint(P, 'l-eye') + mh.joint(P, 'r-eye')) / 2
    H = P[:sculpt.NV, 2].max()
    m = np.zeros(len(P))
    b = slice(0, sculpt.NV)
    x, y, z = P[b].T
    ear = mh.joint(P, 'head')[1]
    m[b] = np.maximum(smooth(eye[2] + .045 * H / 1.8, eye[2] + .075 * H / 1.8, z), smooth(ear + .045, ear + .075, y) * smooth(eye[2] - .06, eye[2] - .03, z))
    Q = laplace(P, E, m, 14, .6)
    top0, top1 = P[b][:, 2].max(), Q[b][:, 2].max()
    d = P - Q
    c = np.array([0, ear, eye[2] + .02])
    r = np.linalg.norm(Q - c, axis=1, keepdims=True) + 1e-9
    out = (Q - c) / r
    k = (d * out).sum(1)
    k[b] = laplace(np.c_[k, k, k], E, np.minimum(m * 2, 1), 40, .6)[b][:, 0]
    return Q + out * (k * m)[:, None]


def seams(P):
    J = lambda n: mh.joint(P, n)
    chin = P[:sculpt.NV][(np.abs(P[:sculpt.NV, 0]) < .01) & (P[:sculpt.NV, 1] < J('mouth')[1] - .01)]
    chin = chin[chin[:, 2] > J('neck')[2] + .02, 2].min()
    nk = J('neck').copy()
    nk[2] = J('neck')[2] + (chin - J('neck')[2]) * .28
    nk[1] = J('neck')[1] * .7 + J('head')[1] * .3
    S = dict(neck=(nk, (0, -.20, 1)), waist=(J('spine-3') + (0, 0, .012), (0, -.07, 1)))
    for N, s, _, sg in skel.SIDES:
        d = J(s + '-hand') - J(s + '-elbow')
        d /= np.linalg.norm(d)
        S[N] = (J(s + '-hand') - d * .010, d)
    return S


def skeleton(P, S):
    return skel.skeleton(P, S['neck'][0], S['waist'][0], S.get('wrists') or {N: S[N][0] for N in ('Left', 'Right')})


def decimate(ob, target, protect=None):
    """protect: per vertex 0..1, 1 = keep"""
    n = tris(ob.data)
    if n <= target:
        return
    m = ob.modifiers.new('d', 'DECIMATE')
    m.ratio = target / n
    m.use_collapse_triangulate = True
    if protect is not None:
        g = ob.vertex_groups.new(name='_keep')
        for i, w in enumerate(1 - np.clip(protect, 0, 1)):
            g.add([i], float(w), 'REPLACE')
        m.vertex_group = '_keep'
        m.vertex_group_factor = .0012
    apply_mods(ob)
    if protect is not None:
        ob.vertex_groups.remove(ob.vertex_groups['_keep'])


def triangulate(ob):
    m = ob.modifiers.new('t', 'TRIANGULATE')
    m.min_vertices = 4
    apply_mods(ob)


def limit_weights(ob, n=4):
    activate(ob)
    bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=n)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False)


def high(ob, levels=2):
    h = duplicate(ob, ob.name + '_hi')
    subsurf(h, levels)
    return h


def pack(ob, scale, margin=.004, offset=None):
    """scale: per polygon density factor; offset: per polygon integer to split islands"""
    me = ob.data
    activate(ob)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.object.mode_set(mode='OBJECT')
    ls, lt = np.zeros(len(me.polygons), int), np.zeros(len(me.polygons), int)
    me.polygons.foreach_get('loop_start', ls)
    me.polygons.foreach_get('loop_total', lt)
    uv = get_uv(me)
    if offset is not None:
        uv[:, 0] += np.repeat(np.asarray(offset, np.float32) * 7, lt)
        me.uv_layers.active.data.foreach_set('uv', uv.ravel())
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.uv.average_islands_scale()
    bpy.ops.object.mode_set(mode='OBJECT')
    uv = get_uv(me) * np.repeat(np.asarray(scale, np.float32), lt)[:, None]
    me.uv_layers.active.data.foreach_set('uv', uv.ravel())
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.uv.select_all(action='SELECT')
    bpy.ops.uv.pack_islands(rotate=True, margin=margin, shape_method='CONCAVE')
    bpy.ops.object.mode_set(mode='OBJECT')
    uv = get_uv(me)
    lo, hi = uv.min(0), uv.max(0)
    uv = (uv - lo) / (hi - lo).max() * (1 - 2 * margin) + margin
    me.uv_layers.active.data.foreach_set('uv', uv.astype(np.float32).ravel())


def face_attr(me, name='part'):
    a = me.attributes.get(name)
    v = np.zeros(len(me.polygons), int)
    if a:
        a.data.foreach_get('value', v)
    return v


def centers(me):
    c = np.zeros(len(me.polygons) * 3, np.float32)
    me.polygons.foreach_get('center', c)
    return c.reshape(-1, 3)


def charts(c, B):
    """front and back halves of the body, along the axis of whatever limb a face belongs to"""
    seg = []
    for N in ('Left', 'Right'):
        s = 1 if N == 'Left' else -1
        a = lambda n, e=1: B[N + n][e]
        up, fr = np.array((0, 0, 1.)), np.array((0, -1., 0))
        arm = a('LowerArm') - a('UpperArm')
        wr = a('Hand')
        dors = np.cross(a('IndexProximal') - wr, a('PinkyProximal') - wr) * s
        dors /= np.linalg.norm(dors)
        seg += [(a('UpperArm') * (.25, 1, 1), a('UpperArm'), fr, 0), (a('UpperArm'), a('LowerArm'), fr, 0), (a('LowerArm'), wr, fr, 0),
                (a('UpperLeg'), a('LowerLeg'), fr, 0), (a('LowerLeg'), a('Foot'), fr, 0), (a('Foot'), a('Toes'), up, 2), (a('Toes'), a('Toes', 2), up, 2)]
        for f in ('Index', 'Middle', 'Ring', 'Pinky', 'Thumb'):
            p = [wr] + [a(f + j) for j in ('Proximal', 'Intermediate', 'Distal')] + [a(f + 'Distal', 2)]
            seg += [(p[i], p[i + 1], dors if f != 'Thumb' else dors * .6 + np.array((s * .5, 0, .3)), 1) for i in range(4)]
    seg.append((B['Hips'][1] - (0, 0, .15), B['Neck'][1], np.array((0, -1., 0)), 0))
    best, fro, kind, sd = np.full(len(c), 9.), np.zeros(len(c), bool), np.zeros(len(c), int), np.zeros(len(c), int)
    for a, b, n, k in seg:
        ab = b - a
        t = np.clip((c - a) @ ab / (ab @ ab), 0, 1)
        q = c - a - t[:, None] * ab
        nn = n - (n @ ab) / (ab @ ab) * ab
        d = np.linalg.norm(q, axis=1) * (.55 if abs(a[0]) < 1e-6 else 1)
        m = d < best
        best[m], fro[m], kind[m], sd[m] = d[m], (q @ nn > 0)[m], k, 1 if (a[0] + b[0]) > 0 else 2
    hand, foot = kind == 1, kind == 2
    ch = fro.astype(int)
    ch[hand] += 4 + 2 * sd[hand]
    waist = B['Spine'][1][2]
    legs = (c[:, 2] < waist) & (np.abs(c[:, 0]) < abs(B['LeftHand'][1][0]) - .06) & ~hand
    ch[legs] += 20 + 2 * (c[legs, 0] > 0)
    return ch, hand, foot


def make(P, name, low=LOW, S=None, head_only=False, hair=None):
    """pieces, high and low meshes. Returns dict(low={'Head': ob, 'Body': ob}, high={...}, B=skeleton, eyes=..., S=seams)"""
    S = S or seams(P)
    B = skeleton(P, S)
    pc, ey = sculpt.build(P, S, name)
    if head_only:
        for k in ('Torso', 'Legs', 'HandL', 'HandR'):
            bpy.data.objects.remove(pc.pop(k))
    hi, lo = {}, {}
    for k, ob in pc.items():
        hi[k] = high(ob)
        if k == 'Head' and hair:
            subsurf(ob, 1)
            for o in (hi[k], ob):
                q = face_attr(o.data)
                skin_ = np.zeros(len(o.data.vertices), bool)
                for p in o.data.polygons:
                    if q[p.index] == 0:
                        skin_[list(p.vertices)] = True
                V0 = verts(o.data)
                V1 = hair.displace(V0, vnormals(o.data))
                V0[skin_] = V1[skin_]
                set_verts(o.data, V0)
        V = verts(ob.data)
        pr = None
        if k == 'Head':
            e = (ey['l']['mid'] + ey['r']['mid']) / 2
            d = np.linalg.norm((V - (e + (0, .02, -.035))) / (.055, .06, .075), axis=1)
            pr = smooth(1.5, .8, d) * .75 + .1
            pr = np.maximum(pr, .34 * smooth(e[2] + .03, e[2] + .05, V[:, 2]))
            if hair:
                pr = np.maximum(pr, .30 * smooth(-.004, .004, hair.field(V)[0]))
        elif k == 'Legs':
            pr = .55 * smooth(.16, .25, V[:, 2]) + .1
        # the loops at the cuts stay whole on both sides, or daylight shows through
        fp = face_attr(ob.data)
        a, b_ = np.zeros(len(V), bool), np.zeros(len(V), bool)
        for p, q in zip(ob.data.polygons, fp):
            if q == 0:
                a[list(p.vertices)] = True
            elif q == 2:
                b_[list(p.vertices)] = True
        pr = np.zeros(len(V)) + .1 if pr is None else pr
        pr[a & b_] = 1
        decimate(ob, low[k] + (1300 if hair and k == 'Head' else 0), pr)
        triangulate(ob)
        lo[k] = ob
    out = dict(B=B, eyes=ey, S=S, P=P, high={}, low={})
    out['high']['Head'], out['low']['Head'] = hi['Head'], lo['Head']
    if not head_only:
        for q, d in (('high', hi), ('low', lo)):
            out[q]['Body'] = join([d[k] for k in ('Torso', 'Legs', 'HandL', 'HandR')], name + ('_Body' if q == 'low' else '_Body_hi'))
    out['low']['Head'].name = name + '_Head'
    # uv: the face gets the pixels
    h = out['low']['Head']
    c, part = centers(h.data), face_attr(h.data)
    ear = mh.joint(P, 'head')[1]
    k = P[:, 2].max() / 1.8
    back = (c[:, 1] > ear + .022 * k) & (part == 0)
    ch = np.where(part == 3, 10 + (c[:, 0] > 0), np.where((part == 1) | (part == 2), 20, back.astype(int)))
    sc = np.where(part == 3, 2.4, np.where(ch == 20, .4, np.where(back, .62, 1.)))
    unwrap(h, ch, sc, .004)
    if not head_only:
        b = out['low']['Body']
        c, part = centers(b.data), face_attr(b.data)
        ch, hand, foot = charts(c, B)
        cp = (part == 1) | (part == 2)
        ch = np.where(cp, 90 + np.digitize(c[:, 2], [P[:, 2].max() * .59, P[:, 2].max() * .7]) * 3 + (c[:, 0] > .1) + 2 * (c[:, 0] < -.1), ch)
        unwrap(b, ch, np.where(cp, .4, np.where(hand, 1.45, np.where(foot, .85, 1.))), .003)
    for o in out['low'].values():
        limit_weights(o)
        good_normals(o, out['high'][ 'Head' if o is out['low']['Head'] else 'Body'])
    return out


def group_normals(me, sel):
    """area weighted vertex normals that only see the chosen polygons"""
    tl, tv, tp = tri_data(me)
    V = verts(me)
    t = tv[sel[tp]]
    n = np.cross(V[t[:, 1]] - V[t[:, 0]], V[t[:, 2]] - V[t[:, 0]])
    N = np.zeros_like(V)
    for k in range(3):
        np.add.at(N, t[:, k], n)
    return V, t, N / (np.linalg.norm(N, axis=1, keepdims=True) + 1e-15)


def good_normals(lo, hi, groups=((0,), (1, 2), (3,))):
    """corner normals of the smooth surface on the light mesh: no decimation facets in the gloss, hard edge at the cuts and lids"""
    from mathutils.bvhtree import BVHTree
    from mathutils.interpolate import poly_3d_calc
    me = lo.data
    pl, ph = face_attr(me), face_attr(hi.data)
    lt, lv = np.zeros(len(me.polygons), int), np.zeros(len(me.loops), int)
    me.polygons.foreach_get('loop_total', lt)
    me.loops.foreach_get('vertex_index', lv)
    lp = np.repeat(pl, lt)
    L = verts(me)
    out = np.zeros((len(lv), 3))
    for g in groups:
        sl = np.isin(pl, g)
        if not sl.any():
            continue
        N0 = group_normals(me, sl)[2]
        V, t, N = group_normals(hi.data, np.isin(ph, g))
        tr = BVHTree.FromPolygons(V.tolist(), t.tolist()) if len(t) else None
        ln = np.nonzero(np.isin(lp, g))[0]
        for i in np.unique(lv[ln]):
            n = N0[i]
            if tr:
                co, no, k, d = tr.find_nearest(mathutils.Vector(L[i]), .02)
                if k is not None:
                    w = poly_3d_calc([mathutils.Vector(V[j]) for j in t[k]], co)
                    q = sum(N[j] * x for j, x in zip(t[k], w))
                    q = q / (np.linalg.norm(q) + 1e-9)
                    if q @ n > .3:
                        n = q
            out[ln[lv[ln] == i]] = n
    me.normals_split_custom_set(out.tolist())


def bake(lo, hi, size, kind='NORMAL', samples=1, ext=.004, dist=.25, threads=2):
    """selected to active; returns float image, row 0 = bottom"""
    sc = setup_cycles(samples, threads=threads)
    sc.cycles.use_denoising = False
    img = bpy.data.images.new('bake', size, size, float_buffer=True)
    m = bpy.data.materials.new('bake')
    m.use_nodes = True
    n = m.node_tree.nodes.new('ShaderNodeTexImage')
    n.image = img
    m.node_tree.nodes.active = n
    old = list(lo.data.materials)
    lo.data.materials.clear()
    lo.data.materials.append(m)
    if sc.world is None:
        sc.world = bpy.data.worlds.new('w')
    sc.world.light_settings.distance = dist
    vis = {o: o.hide_render for o in bpy.data.objects}
    for o in bpy.data.objects:
        o.hide_render = o not in (lo, hi)
    for o in list(bpy.context.view_layer.objects):
        if o is not None:
            o.select_set(False)
    if hi is not None:
        hi.hide_set(False)
        hi.select_set(True)
    lo.select_set(True)
    bpy.context.view_layer.objects.active = lo
    bpy.ops.object.bake(type=kind, use_selected_to_active=hi is not None, cage_extrusion=ext, max_ray_distance=ext * 2, margin=8, use_clear=True, normal_space='TANGENT')
    a = np.zeros(size * size * 4, np.float32)
    img.pixels.foreach_get(a)
    for o, v in vis.items():
        o.hide_render = v
    lo.data.materials.clear()
    for o in old:
        lo.data.materials.append(o)
    bpy.data.images.remove(img)
    bpy.data.materials.remove(m)
    return a.reshape(size, size, 4)[..., :3]
