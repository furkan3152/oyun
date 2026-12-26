"""From a human base to a shop mannequin: idealised, smoothed, cut at neck, waist and wrists like the real product, eyes and mouth
closed into one shell. Everything is built as separate pieces (head, torso, legs, two hands), each with a rounded lip and a cap."""
import numpy as np
import bpy, bmesh, mathutils
from mq import *
import mh, skel

NV = 13380


def cage(P, lips=.0012):
    """hm08 body without mouth cavity and eye sockets -> (faces, uv faces, eye loops, lip pairs)"""
    f, t = mh.faces('body')
    vt = mh.base()[1]
    c = np.array([np.mean([vt[i] for i in q], 0) for q in t])
    inner = ((c[:, 0] > .755) & (c[:, 1] < .145)) | ((c[:, 0] < .155) & (c[:, 1] > .545) & (c[:, 1] < .635))
    keep = np.nonzero(~inner)[0]
    return [f[i] for i in keep], [t[i] for i in keep]


def loops(F):
    """ordered boundary loops"""
    E = {}
    for f in F:
        for a, b in zip(f, f[1:] + f[:1]):
            E[(a, b)] = E.get((a, b), 0) + 1
    nx = {b: a for (a, b) in E if (b, a) not in E}
    out = []
    while nx:
        a = next(iter(nx))
        l = [a]
        while True:
            b = nx.pop(l[-1])
            if b == l[0]:
                break
            l.append(b)
        out.append(l)
    return out


def vgroups(ob, W, idx):
    for b, w in W.items():
        w = w[idx]
        nz = np.nonzero(w > 1e-3)[0]
        if not len(nz):
            continue
        g = ob.vertex_groups.new(name=b)
        for i in nz:
            g.add([int(i)], float(w[i]), 'REPLACE')


def soften(P, F, kind):
    """what a sculptor of display figures leaves out: nipples, navel, sex, tendons"""
    E = edges_of(F)
    J = lambda n: mh.joint(P, n)
    x, y, z = P.T
    ch = J('spine-1')[2]
    k = P[:NV, 2].max() / 1.8
    Q = P
    for s in (1, -1):                                                  # nipples
        q = (s * x > .02) & (np.abs(z - (ch - .06 * k)) < .12 * k) & (np.abs(x) < .16 * k) & (np.arange(len(P)) < NV)
        i = np.nonzero(q)[0][np.argmin(y[q])]
        Q = fair(Q, E, (np.linalg.norm(P - P[i], axis=1) < .046 * k) & q)
    b = np.arange(len(P)) < NV
    Q = fair(Q, E, b & (np.hypot(x, z - (J('spine-3')[2] - .015 * k)) < .032 * k) & (y < J('spine-3')[1]))        # navel
    g = J('pelvis')[2] - .085 * k
    Q = fair(Q, E, b & (np.abs(x) < .034 * k) & (np.abs(z - g) < .075 * k))                                       # groin
    m = .5 * smooth(J('pelvis')[2] - .10 * k, J('pelvis')[2], z) * smooth(J('neck')[2] - .02 * k, J('neck')[2] - .07 * k, z) * smooth(.26 * k, .2 * k, np.abs(x))
    m = np.maximum(m, .4 * smooth(.09 * k, .02 * k, np.abs(z - J('l-knee')[2])))
    m = np.maximum(m, .9 * smooth(.13 * k, .07 * k, np.abs(z - (ch - .06 * k))) * smooth(.17 * k, .13 * k, np.abs(x)) * (y < J('spine-1')[1]))      # bust: one clean curve
    m[~b] = 0
    Q = laplace(Q, E, m, 12, .5)
    return Q


def arch(P, deg):
    """the foot of a female display figure is made for a heel: heel up, toes flat"""
    if not deg:
        return P
    W, B = skel.weights(), skel.skeleton(P)
    A = {}
    for N, s, S, sg in skel.SIDES:
        A[N + 'Foot'], A[N + 'Toes'] = rot('x', deg), rot('x', -deg)
    D, H = skel.fk(B, A)
    Q = skel.skin(P, W, B, D, H)
    h = mh.base()[3]
    body = np.arange(NV)
    out = P.copy()
    out[body] = Q[body]
    for k, i in h.items():                     # the joint cubes move with the bone they belong to
        for N, s, S, sg in skel.SIDES:
            if k.startswith(f'joint-{s}-toe'):
                out[i] = (P[i] - B[N + 'Foot'][1]) @ D[N + 'Foot'].T + H[N + 'Foot']
    return out


def eye_fit(P, s):
    i = mh.base()[3][f'helper-{s}-eye']
    Q = P[i]
    A = np.c_[2 * Q, np.ones(len(Q))]
    c = np.linalg.lstsq(A, (Q ** 2).sum(1), rcond=None)[0]
    return c[:3], np.sqrt(c[3] + c[:3] @ c[:3])


def shell(P, F, T, gaze=(5., -2.)):
    """closes eyes and mouth. Returns V, F, uv faces (None for new faces), eye masks {side: (first, count)}"""
    V = [p for p in P[:NV]]
    F, T = list(F), list(T)
    ey = {}
    for l in loops(F):
        c = P[l].mean(0)
        lpts = P[l]
        if np.ptp(lpts[:, 0]) > .03 and abs(c[0]) < .005 and c[2] > mh.joint(P, 'neck')[2]:                      # the lips
            n = len(l)
            i0 = int(np.argmax(P[l][:, 0]))
            l = l[i0:] + l[:i0]
            i1 = int(np.argmin(P[l][:, 0]))
            a, b = l[1:i1], l[i1 + 1:][::-1]
            # zip upper and lower lip a little inside
            m = min(len(a), len(b))
            for k in range(max(len(a), len(b))):
                ka, kb = a[min(k, len(a) - 1)], b[min(k, len(b) - 1)]
                q = (P[ka] + P[kb]) / 2 + (0, .0016, 0)
                V[ka], V[kb] = q + (V[ka] - q) * .30 + (0, 0, 0), q + (V[kb] - q) * .30
            path = [(a[min(k, len(a) - 1)], b[min(k, len(b) - 1)]) for k in range(max(len(a), len(b)))]
            tri = [(l[0], path[0][0], path[0][1])]
            for (p, q), (r, s) in zip(path, path[1:]):
                tri.append((p, r, s, q) if p != r and q != s else (p, r, s) if q == s else (p, r, q))
            tri.append((path[-1][0], l[i1], path[-1][1]))
            for f in tri:
                F.append(tuple(f[::-1]))
                T.append(None)
        elif np.ptp(lpts[:, 0]) < .05 and c[2] > mh.joint(P, 'neck')[2]:                                          # an eye
            s = 'l' if c[0] > 0 else 'r'
            o, r = eye_fit(P, s)
            r *= 1.005
            g = P[l].mean(0) - o
            g /= np.linalg.norm(g)
            first = len(V)
            ring = l
            R0 = np.array([V[i] for i in l])
            mid = o + g * r
            for q in (0, .12, .30, .52, .76):
                new = []
                for p in R0:
                    if q == 0:                 # the lid turns in and meets the ball
                        x = o + (p - o) / np.linalg.norm(p - o) * min(r, np.linalg.norm(p - o) - .0004)
                    else:
                        x = p + (mid - p) * q
                        x = o + (x - o) / np.linalg.norm(x - o) * r
                    new.append(len(V))
                    V.append(x)
                for k in range(len(l)):
                    k2 = (k + 1) % len(l)
                    F.append((ring[k2], ring[k], new[k], new[k2])[::-1])
                    T.append(None)
                ring = new
            V.append(mid)
            for k in range(len(l)):
                F.append((ring[(k + 1) % len(l)], ring[k], len(V) - 1)[::-1])
                T.append(None)
            ey[s] = dict(first=first, count=len(V) - first, o=o, r=r, loop=list(l), mid=mid)
    return np.array(V), F, T, ey


def piece_cut(bm, co, no, lip=.0007, inset=.0016, core=.25, only=None):
    """cuts bm at a plane and returns (part below, part above) as two bmeshes with rounded lips and caps. no points 'up'."""
    co, no = mathutils.Vector(co), mathutils.Vector(no).normalized()
    out = []
    for side in (-1, 1):
        b = bm.copy()
        g = b.verts[:] + b.edges[:] + b.faces[:]
        r = bmesh.ops.bisect_plane(b, geom=g, dist=1e-5, plane_co=co, plane_no=no, clear_outer=side < 0, clear_inner=side > 0)
        ed = [e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge) and e.is_boundary]
        cap(b, ed, no * -side, lip, inset, core)
        out.append(b)
    return out


def cap(b, ed, inward, lip, inset, core):
    """inward: direction from the cut into the piece"""
    uv = b.loops.layers.uv.active
    tag = b.faces.layers.int.get('part') or b.faces.layers.int.new('part')
    dl = b.verts.layers.deform.active
    vs = sorted({v for e in ed for v in e.verts}, key=lambda v: (round(v.co.x, 6), round(v.co.y, 6), round(v.co.z, 6)))      # same start every run
    c = sum((v.co for v in vs), mathutils.Vector()) / len(vs)
    n = -inward
    for v in vs:
        v.co += inward * lip * 1.5
    # order the loop
    nb = {}
    for e in ed:
        for v in e.verts:
            nb.setdefault(v, []).append(e.other_vert(v))
    l = [vs[0], nb[vs[0]][0]]
    while len(l) < len(vs):
        a = [x for x in nb[l[-1]] if x is not l[-2]]
        if not a or a[0] is l[0]:
            break
        l.append(a[0])
    rings = [l]
    for off, ins in ((lip * .35, inset * .45), (0, inset * 1.4), (.0006, inset * 5)):
        new = []
        for v in l:
            d = (c - v.co)
            d -= d.dot(n) * n
            p = v.co + inward * (off - lip * 1.5) + d.normalized() * min(ins, d.length * .5)
            w = b.verts.new(p)
            if dl:
                for k, x in v[dl].items():
                    w[dl][k] = x
            new.append(w)
        rings.append(new)
    mid = b.verts.new(c + inward * .0006)
    if dl:
        for k, x in l[0][dl].items():
            mid[dl][k] = x
    fs = []
    m = len(l)
    for r0, r1 in zip(rings, rings[1:]):
        for k in range(m):
            fs.append((b.faces.new((r0[k], r0[(k + 1) % m], r1[(k + 1) % m], r1[k])), r0 is rings[0]))
    for k in range(m):
        fs.append((b.faces.new((rings[-1][k], rings[-1][(k + 1) % m], mid)), False))
    # orientation: caps look along n
    f0 = fs[-1][0]
    f0.normal_update()
    if f0.normal.dot(n) < 0:
        for f, _ in fs:
            f.normal_flip()
    t = n.orthogonal().normalized()
    s = n.cross(t)
    for f, first in fs:
        f.smooth = True
        f[tag] = 2 if first else 1
        for q in f.loops:
            d = q.vert.co - c
            q[uv].uv = (d.dot(t) * .6 + .5, d.dot(s) * .6 + 2.5)


def rigid(b, names, side_of=None):
    """moves all weight of the listed bones to the first one"""
    dl = b.verts.layers.deform.active
    for v in b.verts:
        w = v[dl]
        s = sum(w.get(k, 0) for k in names)
        for k in names[1:]:
            if k in w:
                del w[k]
        if s:
            w[names[0]] = s


def to_object(b, name, like, mats=()):
    me = bpy.data.meshes.new(name)
    b.to_mesh(me)
    b.free()
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    for g in like.vertex_groups:
        ob.vertex_groups.new(name=g.name)
    for m in mats:
        me.materials.append(m)
    return ob


def build(P, seams, name='man'):
    """P: full hm08 vertex array, already idealised and grounded. seams: dict(neck=(co,no), waist=(co,no), Left=(co,no), Right=(co,no)).
    Returns {'Head','Torso','Legs','HandL','HandR'} objects with weights, uv (hm08 layout), the skeleton and eye data."""
    F, T = cage(P)
    V, F, T, ey = shell(P, F, T)
    vt = mh.base()[1]
    n0 = len(mh.base()[1])
    # uv for the new faces: eyes and lip strip get charts of their own (packed later)
    vt2 = [tuple(x) for x in vt]
    TT = []
    c0 = {s: e for s, e in ey.items()}
    for f, t in zip(F, T):
        if t is not None:
            TT.append(t)
            continue
        q = []
        for i in f:
            s = 'l' if V[i][0] > 0 else 'r'
            e = c0[s]
            if any(j >= e['first'] and j < e['first'] + e['count'] for j in f):
                q.append((V[i][0] - e['mid'][0] + (3.5 if s == 'l' else 4.5), V[i][2] - e['mid'][2] + .5))
            else:
                q.append((V[i][0] + 5.5, V[i][2] * 4))
        TT.append(tuple(range(len(vt2), len(vt2) + len(q))))
        vt2 += q
    W = skel.weights()
    W = {k: np.concatenate([w[:NV], np.zeros(len(V) - NV)]) for k, w in W.items()}
    W['Head'][NV:] = 1
    ob = mesh_object(name, V, F, TT, vt2)
    vgroups(ob, W, np.arange(len(V)))
    used = np.unique([i for f in F for i in f])
    b = bmesh.new()
    b.from_mesh(ob.data)
    b.verts.ensure_lookup_table()
    vl = b.verts.layers.int.new('vid')
    pl = b.faces.layers.int.new('part')
    for i, v in enumerate(b.verts):
        v[vl] = i
    eyes = {}
    for f in b.faces:
        if all(v.index >= NV for v in f.verts):
            f[pl] = 3
    bmesh.ops.delete(b, geom=[v for v in b.verts if not v.link_faces], context='VERTS')
    gi = {g.name: g.index for g in ob.vertex_groups}
    ix = lambda *a: [gi[k] for k in a if k in gi]
    out = {}
    rest, head = piece_cut(b, *seams['neck'])
    rigid(head, ix('Neck', 'UpperChest', 'Chest', 'LeftShoulder', 'RightShoulder', 'LeftUpperArm', 'RightUpperArm'))
    rigid(rest, ix('UpperChest', 'Neck', 'Head'))
    out['Head'] = to_object(head, name + '_Head', ob)
    legs, torso = _split_waist(rest, seams, gi, ix, ob, name, out)
    out['Legs'] = to_object(legs, name + '_Legs', ob)
    for N in ('Right', 'Left'):
        co, no = seams[N]
        arm, hand = _cut_hand(torso, co, no, 1 if N == 'Left' else -1, seams.get('reach', .30))
        rigid(hand, ix(N + 'Hand', N + 'LowerArm'))
        rigid(arm, ix(N + 'LowerArm', *[g for g in gi if g.startswith(N) and any(k in g for k in ('Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Pinky'))]))
        out['Hand' + N[0]] = to_object(hand, name + '_Hand' + N[0], ob)
        torso = arm
    out['Torso'] = to_object(torso, name + '_Torso', ob)
    bpy.data.objects.remove(ob)
    return out, ey


def _split_waist(rest, seams, gi, ix, ob, name, out):
    # hands hang lower than the waist: cut only the trunk by lifting the arms out of the way first
    co, no = seams['waist']
    lay = rest.verts.layers.float_vector.new('keep')
    dl = rest.verts.layers.deform.active
    arm = set(ix(*[g for g in gi if any(k in g for k in ('Arm', 'Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Pinky'))]))
    for v in rest.verts:
        a = sum(w for k, w in v[dl].items() if k in arm)
        v[lay] = (0, 0, 10. * a)
        v.co.z += 10. * a
    legs, torso = piece_cut(rest, co, no)
    for b in (legs, torso):
        l = b.verts.layers.float_vector.get('keep')
        for v in b.verts:
            v.co.z -= v[l].z
    rigid(legs, ix('Hips', 'Spine', 'Chest', 'UpperChest'))
    rigid(torso, ix('Spine', 'Hips', 'LeftUpperLeg', 'RightUpperLeg'))
    return legs, torso


def _cut_hand(b, co, no, sg, reach=.30):
    """only the geometry on that side of the body, near the wrist, is cut"""
    lay = b.verts.layers.float_vector.get('keep2') or b.verts.layers.float_vector.new('keep2')
    co, no = mathutils.Vector(co), mathutils.Vector(no).normalized()
    for v in b.verts:
        far = (v.co - co).length > reach or v.co.x * sg < .1
        d = mathutils.Vector()
        if far and (v.co - co).dot(no) > -.05:
            d = -no * 20
        v[lay] = d
        v.co += d
    arm, hand = piece_cut(b, co, no)
    for q in (arm, hand):
        l = q.verts.layers.float_vector.get('keep2')
        for v in q.verts:
            v.co -= v[l]
    return arm, hand
