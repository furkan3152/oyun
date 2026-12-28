"""python duo.py D Z        the two figures that stand where a friend has dropped out: the shop's own man and woman in the clothes he and she came in, each with the orange band.
They have the plain face of the shop (nobody's), so they mean one thing only: your friend is not here. Out: Mannequins/StandIn_Danny.fbx, StandIn_Zoe.fbx (+ json). The names must not begin with
"mannequin": the shop picks its stock by that word. python duo.py look out.png   draws both. MQ_FAST=1, MQ_NOTEX=1 as in build.py"""
import json, os, sys
import numpy as np
from mq import *
from mathutils.bvhtree import BVHTree
import mh, skel, figure, paint, specs, hair, wear, kit, assemble, locks
import build as bd

BAND = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'props', 'w4_uv.json')))['w4']['w4_band'][:4]
PROPS = 'Assets/Art/Props/Textures/'
CLIPS = ['stand', 'reach', 'copy_crouch', *[p for p in ('stand_ready', 'crouch_curtain', 'hold_washer', 'arms_forward', 'sit_chair', 'lie_bed', 'lean_edge', 'face_up', 'carry_third') if p in bd.poses.LIB]]


def tree(obs):
    V, T, o = [], [], 0
    for ob in obs:
        v = verts(ob.data)
        V.append(v)
        T.append(tri_data(ob.data)[1] + o)
        o += len(v)
    return BVHTree.FromPolygons(np.concatenate(V).tolist(), np.concatenate(T).tolist())


def lathe(prof, at, ax, seg=14):
    ax = np.asarray(ax, float) / np.linalg.norm(ax)
    u = np.cross(ax, (0, 0, 1))
    u /= np.linalg.norm(u)
    v = np.cross(ax, u)
    V, F = [], []
    for r, h in prof:
        for i in range(seg):
            a = 2 * np.pi * i / seg
            V.append(np.asarray(at) + ax * h + (np.cos(a) * u + np.sin(a) * v) * max(r, 1e-4))
    for j in range(len(prof) - 1):
        for i in range(seg):
            q = (i + 1) % seg
            F.append((j * seg + i, (j + 1) * seg + i, (j + 1) * seg + q, j * seg + q))
    return np.array(V), F


def phones(R, cloth, trim):
    """headphones round the neck: they rest on the collar, the shells hang on the collarbones"""
    B, k = R['B'], R['P'][:mh_NV, 2].max() / 1.8
    bv = tree(cloth + [R['low']['Head'], R['low']['Body']])
    n = B['Neck'][1]
    c = n + np.array((0, .004, .030)) * k
    pts = []
    for a in np.radians(np.linspace(-62, 242, 23)):
        d = np.array((np.cos(a), np.sin(a), 0))
        h = bv.ray_cast(mathutils.Vector(c + d * .30 * k), mathutils.Vector(-d), .30 * k)
        r = np.linalg.norm(np.array(h[0]) - c) if h[0] is not None else .07 * k
        pts.append([a, np.clip(r, .062 * k, .108 * k) + .008 * k])
    a, r = np.array(pts).T
    r = np.convolve(np.pad(r, 3, 'edge'), np.ones(7) / 7, 'valid')
    P = np.stack([np.cos(a) * r, np.sin(a) * r, (.016 * np.sin(a).clip(0) + .006) * k], 1) + c
    s = kit.Soup()
    w = {'UpperChest': .65, 'Neck': .35}
    wt = lambda V: {b: np.full(len(V), x) for b, x in w.items()}
    V, F = kit.pipe(P, np.interp(np.arange(23), [0, 4, 11, 18, 22], [.0050, .0062, .0088, .0062, .0050]) * k, 6)
    s.add(V, F, 'black', wt(V))
    for i, sg in ((0, 1), (-1, -1)):
        e = .037 * k
        o = P[i] + np.array((sg * .004, -.010, -.030)) * k
        h = bv.ray_cast(mathutils.Vector((o[0], o[1] - .3, o[2])), mathutils.Vector((0, 1, 0)), .5)
        if h[0] is not None:
            o[1] = min(o[1], h[0][1] - .024 * k)
        ax = np.array((sg * .42, -.86, .22))
        for prof, colr in (([(0, .014), (.55, .0135), (.86, .010), (.97, .004), (1, -.002), (.97, -.007), (.8, -.009)], 'black'), ([(.82, -.007), (1, -.010), (1.02, -.016), (.9, -.022), (.6, -.0235), (0, -.020)], 'leather'), ([(0, .0150), (.42, .0147), (.46, .0125)], 'steel')):
            V, F = lathe([(q * e, z * k) for q, z in prof], o, ax)
            s.add(V, F, colr, wt(V))
        V, F = kit.pipe([P[i], P[i] * .5 + (o + ax * .006 * k) * .5 + np.array((0, -.004, .010)) * k, o + ax * .008 * k + np.array((0, 0, .020)) * k], .0042 * k, 5)
        s.add(V, F, 'grey', wt(V))
    return s.object('Headphones', trim)


def band(R, cloth, mat, side):
    """the orange paper cloth of the shop round one sleeve, just above the wrist, with the print on the outside"""
    B, k = R['B'], R['P'][:mh_NV, 2].max() / 1.8
    N = 'Left' if side > 0 else 'Right'
    a, b = B[N + 'LowerArm'][1], B[N + 'Hand'][1]
    d = (b - a) / np.linalg.norm(b - a)
    f = np.cross(d, (0, 1, 0))
    f /= np.linalg.norm(f)
    f = f if f[2] > 0 else -f                                       # up: the outside of a sleeve that hangs
    g = np.cross(d, f)
    bv = tree(cloth + [R['low']['Body']])
    n, m = 32, 4
    X = []
    for j in range(m):
        c = b - d * (.082 - .040 * j / (m - 1)) * k
        r = []
        for i in range(n):
            t = 2 * np.pi * i / n
            q = np.cos(t) * f + np.sin(t) * g
            h = bv.ray_cast(mathutils.Vector(c + q * .12 * k), mathutils.Vector(-q), .12 * k)
            r.append(np.linalg.norm(np.array(h[0]) - c) if h[0] is not None else np.nan)
        r = np.array(r)
        r = np.where(np.isfinite(r), r, np.nanmedian(r))
        X.append((c, np.clip(r, None, np.median(r) * 1.15)))
    r = np.max([x[1] for x in X], 0)
    r = np.maximum(r, np.convolve(np.r_[r[-3:], r, r[:3]], np.ones(7) / 7, 'valid')) + .0022 * k
    s = kit.Soup()
    V, T = [], []
    u0, v0, u1, v1 = BAND
    for j, (c, _) in enumerate(X):
        for i in range(n + 1):
            t = 2 * np.pi * (i % n) / n
            V.append(c + (np.cos(t) * f + np.sin(t) * g) * (r[i % n] + .0012 * k * np.sin(np.pi * j / (m - 1))))
            h = (i / n * 2) % 1 if i < n else 1.
            T.append((u0 + (u1 - u0) * h, v0 + (v1 - v0) * j / (m - 1)))
    F = [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(m - 1) for i in range(n)]
    ob = mesh_object('Band', V, F, F, T, mats=[mat])
    uv = get_uv(ob.data).reshape(-1, 4, 2)                          # the print goes round twice: close the seam in the middle
    mid = [i for i, q in enumerate(F) if q[0] % (n + 1) == n // 2 - 1]
    for i in mid:
        for l, vi in enumerate(F[i]):
            if vi % (n + 1) == n // 2:
                uv[i, l, 0] = u1
    ob.data.uv_layers.active.data.foreach_set('uv', uv.astype(np.float32).ravel())
    v = verts(ob.data)
    nrm = np.cross(v[F[0][1]] - v[F[0][0]], v[F[0][3]] - v[F[0][0]]) @ (v[F[0][0]] - X[0][0])
    if nrm < 0:
        ob.data.flip_normals()
    ob.vertex_groups.new(name=N + 'LowerArm').add(list(range(len(v))), 1., 'REPLACE')
    return ob


mh_NV = wear.mh_NV


def stand_in(who, tex=True):
    man = who == 'Danny'
    kind = 'M' if man else 'F'
    mats = {}
    if man:                                                         # the moulded hair of the shop's man would stand through a wig: his head is made once more without it
        P = figure.body(specs.BASE['M'])
        reset()
        S = figure.seams(P)
        R = figure.make(P, 'man', S=S, head_only=True, low={**figure.LOW, 'Head': 4200})
        nm = 'stand_in_danny'
        if tex:
            bd.textures(R, 'M', nm, {**specs.PAINT['M'], 'hair': None}, parts=('Head',), seed=61, size=1024, wear=.8, dust=.8)
        bd.drop_high(R)
        R['low'].update(bd.take_low('M', ('Body',))[0])
        figure.decimate(R['low']['Body'], 4300)
        figure.limit_weights(R['low']['Body'])
        obs = bd.common(R, nm, 'M', mats)
        mats[f'mat_{nm}_body'] = bd.ent('mannequin_m_body')
        obs += bd.dress(R, obs, 'danny', mats, bd.OUTM, False)
        cloth = [o for o in obs if o.name.startswith(('Clothes', 'Hood'))]
        obs += bd.dress(R, obs, 'shoes_white', mats, bd.OUTM, False)
    else:
        R, nm = bd.base_figure('F', False)
        obs = bd.common(R, nm, 'F', mats)
        obs += bd.dress(R, obs, 'zoe', mats, bd.OUTM, tex)
        cloth = [o for o in obs if o.name.startswith(('Clothes', 'Hood'))]
        sh = bd.dress(R, obs, 'shoes_black', mats, bd.OUTM, False)
        lo = min(verts(o.data)[:, 2].min() for o in sh)             # the shop's woman stands on heels: under flat shoes the soles have to be thick, or she floats
        for o in sh:
            v = verts(o.data)
            v[:, 2] -= lo * smooth(lo + .060, lo + .022, v[:, 2])
            set_verts(o.data, v)
        obs += sh
    trim = bd.mat('mat_mannequin_trim')
    mats['mat_band_collab'] = dict(BC=PROPS + 'T_w4_things.png', double_sided=True)
    obs.append(band(R, cloth, bd.mat('mat_band_collab'), 1 if man else -1))
    if man:
        obs.append(phones(R, cloth, trim))
        o, e = wear.wig('short02', R, bd.OUTM, 'danny', bd.mat('mat_wig_danny'), '#3d2d21', .8, target=max(1910, 14900 - sum(tris(q.data) for q in obs)), textures=False)
        mats['mat_wig_danny'] = e
    else:
        o = locks.wig(R['P'], R['eyes'], bd.mat('mat_wig_zoe'), 'bob')
        if tex:
            keep = locks.save_png

            def ends(path, im):                                     # dark, and the lower third dyed teal some weeks ago
                if path.endswith('_albedo.png'):
                    v = (np.arange(len(im)) + .5)[:, None] / len(im)
                    j = np.interp(np.arange(im.shape[1]), np.linspace(0, im.shape[1], 40), np.random.default_rng(4).normal(0, .05, 40))[None]
                    w = smooth(.44, .22, v + j)[..., None]
                    g = im[..., :3].mean(-1, keepdims=True)
                    im = np.concatenate([im[..., :3] * (1 - w) + np.clip(g / (hexc('#1f1c1d').mean()) * hexc('#1c5a5c') * .85, 0, 1) * w, im[..., 3:]], -1)
                keep(path, im)
            locks.save_png = ends
            locks.texture(os.path.join(bd.OUTM, 'wig_zoe'), '#1f1c1d', 1024)
            locks.save_png = keep
        o.data.materials.append(bd.mat('mat_wig_missy'))             # the fringe is not dyed: the same dark strands that the shop's own bob has
        v, e = verts(o.data), R['eyes']['l']['mid']
        for f in o.data.polygons:
            c = v[list(f.vertices)].mean(0)
            if c[1] < e[1] + .035 and c[2] > e[2] - .004 and abs(c[0]) < .062:
                f.material_index = 1
        mats['mat_wig_missy'] = bd.ent('wig_missy', 'png', cutout=True, double_sided=True)
        mats['mat_wig_zoe'] = bd.ent('wig_zoe', 'png', cutout=True, double_sided=True)
    obs.append(o)
    bd.finish('StandIn_' + who, R, obs, mats, [('pose_stand_in_' + who.lower(), 'stand')], stands_for=who, dressed=['danny', 'shoes_white'] if man else ['zoe', 'shoes_black'], band='left' if man else 'right')


def look(out, poses_=('stand', 'reach', 'copy_crouch'), names=('StandIn_Danny', 'StandIn_Zoe')):
    import quick
    from quick import vnorm
    ims = []
    for f in names:
        for i, p in enumerate(poses_):
            reset()
            obs, arm, B = assemble.load(os.path.join(bd.OUTM, f + '.fbx'))
            assemble.strike(arm, B, p)
            bpy.context.view_layer.update()
            j = json.load(open(os.path.join(bd.OUTM, f + '.json')))
            parts = []
            for o in obs:
                e = o.evaluated_get(bpy.context.evaluated_depsgraph_get())
                me = e.to_mesh()
                V = verts(me) @ np.array(o.matrix_world)[:3, :3].T + np.array(o.matrix_world)[:3, 3]
                me.calc_loop_triangles()
                T = np.array([t.vertices for t in me.loop_triangles])
                L = np.array([t.loops for t in me.loop_triangles])
                uv = np.array([d.uv for d in me.uv_layers.active.data])[L]
                mi = np.array([t.material_index for t in me.loop_triangles])
                for q in range(len(o.data.materials)):
                    if (mi == q).any():
                        m = j['materials'][o.data.materials[q].name.split('.')[0].replace('rv_', '')]
                        n = o.data.materials[q].name
                        parts.append(dict(V=V, T=T[mi == q], N=vnorm(V, T), uv=uv[mi == q], rough=.85 if 'cloth' in n else .5, tex=[os.path.join(REPO, 'game', m['BC']) if '/' in m['BC'] else os.path.join(bd.OUTM, m['BC'])]))
            o_ = f'{out[:-4]}_{f}_{i}.png'
            low = min(q['V'][:, 2].min() for q in parts)
            hi = max(q['V'][:, 2].max() for q in parts)
            quick.draw(o_, parts, (1.5, -3.4, 1.5), (0, 0, .86), 31, (480, 720))
            print(f, p, 'lowest', round(low, 3), 'highest', round(hi, 3))
            ims.append(o_)
            if i == 0:
                o_ = o_[:-4] + 'c.png'
                quick.draw(o_, parts, (.5, -1.5, 1.6), (0, 0, 1.52), 26, (480, 720))
                ims.append(o_)
    quick.sheet(ims, out, len(poses_) + 1)
    [os.remove(o) for o in ims]


if __name__ == '__main__':
    t = not int(os.environ.get('MQ_NOTEX', '0'))
    a = sys.argv[1:]
    if a[0] == 'look':
        look(a[1], a[2].split(',') if len(a) > 2 else ('stand', 'reach', 'copy_crouch'), a[3].split(',') if len(a) > 3 else ('StandIn_Danny', 'StandIn_Zoe'))
    else:
        for w in a:
            stand_in(dict(D='Danny', Z='Zoe')[w], t)
