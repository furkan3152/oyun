"""python build.py <what> [...]      builds textures, FBX and json into game/Assets/Art/Chars/Monsters/Mannequins
S shared small textures | F M C undressed female, male, dressed child | F2 M2 dressed female and male (use the textures of F and M) | D damaged | B chrome base |
1 .. 8 contestants (use the body textures of F and M) | ALL everything in the right order. Little Echo and the plush: echo.py, plush.py. First: fetch.py. Last: verify.py.
Environment: MQ_FAST=1 half size textures, MQ_NOTEX=1 geometry only."""
import json, os, sys, time
import numpy as np
from mq import *
from mathutils.bvhtree import BVHTree
import mh, skel, sculpt, figure, paint, specs, poses, hair, wear, kit, assemble

FAST = int(os.environ.get('MQ_FAST', '0'))
OUTM = os.path.join(OUT, 'Mannequins')
OUTE = os.path.join(OUT, 'Echo')
for d in (OUTM, OUTE):
    os.makedirs(d, exist_ok=True)
T0 = time.time()


def log(*a):
    print('[%6.1f]' % (time.time() - T0), *a, flush=True)


def ao_bake(ob, others, size, dist=.12, samples=24):
    """occlusion of the assembled figure on one part"""
    for o in bpy.data.objects:
        o.hide_render = True
    a = figure.bake(ob, None, size, 'AO', samples, dist=dist)[..., 0]
    from scipy.ndimage import gaussian_filter
    return gaussian_filter(a, .7)


def up2(a, n):
    k = n // a.shape[0]
    if k <= 1:
        return a
    from scipy.ndimage import zoom
    return zoom(a, k, order=1, mode='nearest', grid_mode=True)


def textures(R, kind, name, spec, wear=1., dust=1., seed=5, size=2048, parts=('Head', 'Body'), hook=None, crack=.5, body_size=None, only_colour=()):
    """paints Head and Body of a figure and writes <name>_head / <name>_body _albedo.jpg _normal.png _mask.png"""
    size = size // 2 if FAST else size
    look = paint.colours(spec['look'])
    L = paint.landmarks(R['P'], R['eyes'])
    for part in parts:
        n = body_size // (2 if FAST else 1) if part == 'Body' and body_size else size
        lo, hi = R['low'][part], R['high'][part]
        nb = figure.bake(lo, hi, n, 'NORMAL', 1, .004)
        ao = ao_bake(lo, None, min(n, 1024) // (2 if FAST else 1), .10 if part == 'Body' else .055)
        log(part, 'baked')
        T = paint.Texels(lo, n, seed)
        T.ao = np.clip(up2(ao, n)[T.R.mask] * 1.04, 0, 1)
        paint.coat(T, hexc(spec['skin']), wear, spec.get('gloss', .6), spec.get('yellow', .5))
        if part == 'Head':
            paint.face(T, L, look)
            if spec.get('hair'):
                spec['hair'].paint(T, look)
            e = paint.edge_map(T, R, kind) * .8
            ear = np.linalg.norm(T.P - np.array(mh.joint(R['P'], 'head')) * (0, 1, 1), axis=1)
            nose = T.P[:, 1] < R['P'][mh.base()[3]['body'], 1][R['P'][mh.base()[3]['body'], 2] > L['mouth'][:, 2].mean()].min() + .004
            e += 1.2 * nose * (T.part == 0) + .8 * (np.abs(T.P[:, 0]) > np.abs(R['P'][:sculpt.NV, 0][R['P'][:sculpt.NV, 2] > L['mouth'][:, 2].mean()]).max() - .006)
        else:
            paint.body(T, R, look, kind, wear, dust, spec.get('stamp'))
            e = paint.edge_map(T, R, kind)
        paint.caps(T)
        if hook:
            hook(T, R, part, 'before')
        paint.dirt(T, wear * (.32 if part == 'Head' else 1.), dust, e * (T.part != 3), crack * (.4 if part == 'Head' else 1))
        if hook:
            hook(T, R, part, 'after')
        if part == 'Head':
            paint.eyes(T, L, look)
            R['pupil'] = pupil_uv(T, L)
        base = os.path.join(OUTM, f'{name}_{part.lower()}')
        T.write(base, nb, nsize=None, msize=n // 2, jpg=True)
        log(part, 'painted', os.path.basename(base))


def pupil_uv(T, L):
    """a black texel, for the lashes"""
    m = np.nonzero(T.part == 3)[0]
    i = m[np.argmin(T.col[m].sum(1))]
    yx = np.argwhere(T.R.mask)[i]
    return ((yx[1] + .5) / T.size, (yx[0] + .5) / T.size)


def tex(name, folder=None):
    """review material set of one of our texture names"""
    return os.path.join(folder or OUTM, name)


# ------------------------------------------------------------------ materials of the export: names only, the json carries the textures
def mat(name, colour=(.7, .6, .5)):
    m = bpy.data.materials.get(name)
    if not m:
        m = bpy.data.materials.new(name)
        m.diffuse_color = (*colour, 1)
        m.use_nodes = True
        b = m.node_tree.nodes['Principled BSDF']
        b.inputs['Base Color'].default_value = (*colour, 1)
    return m


def setmat(ob, name):
    ob.data.materials.clear()
    ob.data.materials.append(mat(name))
    return ob


def ent(base, bc='jpg', **k):
    return dict(BC=f'{base}_albedo.{bc}', N=f'{base}_normal.png', MOS=f'{base}_mask.png', **k)


TRIM = dict(BC='mannequin_trim_albedo.png', MOS='mannequin_trim_mask.png')
LETTER = dict(F='f', M='m', C='c')


def keep_low(kind, R):
    """the light meshes the textures were painted on, for every later figure that wears them"""
    f = os.path.join(TMP, f'low_{kind}.blend')
    for k, o in R['low'].items():
        o.name = f'low_{kind}_{k}'
        o.data.materials.clear()
    bpy.data.libraries.write(f, set(R['low'].values()), fake_user=True)
    json.dump(R.get('pupil'), open(f[:-6] + '.json', 'w'))


def take_low(kind, parts=('Head', 'Body')):
    f = os.path.join(TMP, f'low_{kind}.blend')
    if not os.path.exists(f):
        sys.exit(f'build {kind} first')
    n = [f'low_{kind}_{k}' for k in parts]
    with bpy.data.libraries.load(f, link=False) as (a, b):
        b.objects = n
    out = {}
    for k, o in zip(parts, b.objects):
        bpy.context.scene.collection.objects.link(o)
        o.name = 'man_' + k
        out[k] = o
    return out, json.load(open(f[:-6] + '.json'))


def base_figure(kind, paint_it=True, name=None, hook=None, spec=None, **kw):
    P = figure.body(specs.BASE[kind])
    reset()
    if not paint_it and hook is None and os.path.exists(os.path.join(TMP, f'low_{kind}.blend')):
        S = figure.seams(P)
        F_, T_ = sculpt.cage(P)
        low, pup = take_low(kind)
        return dict(P=P, S=S, B=figure.skeleton(P, S), eyes=sculpt.shell(P, F_, T_)[3], low=low, high={}, pupil=pup), 'mannequin_' + LETTER[kind]
    H = {'M': specs.HAIR_M, 'C': specs.HAIR_C}.get(kind)
    H = hair.Moulded(P, **H) if H else None
    R = figure.make(P, 'man', hair=H)
    log('made', kind, {k: tris(o.data) for k, o in R['low'].items()})
    nm = name or 'mannequin_' + LETTER[kind]
    if paint_it:
        textures(R, kind, nm, {**specs.PAINT[kind], 'hair': H, **(spec or {})}, hook=hook, **kw)
    drop_high(R)
    if paint_it and name is None:
        keep_low(kind, R)
    return R, nm


def drop_high(R):
    for o in R['high'].values():
        bpy.data.objects.remove(o)
    R['high'] = {}


def common(R, nm, kind, mats, number=None):
    """head, body, tag, cord, lashes"""
    h, b = R['low']['Head'], R['low']['Body']
    setmat(h, f'mat_{nm}_head')
    setmat(b, f'mat_{nm}_body')
    mats[f'mat_{nm}_head'], mats[f'mat_{nm}_body'] = ent(nm + '_head'), ent(nm + '_body')
    mats['mat_mannequin_trim'] = TRIM
    mats['mat_number'] = dict(BC='mannequin_number_albedo.png' if number is None else f'mannequin_number_{number}_albedo.png')
    obs = [h, b]
    t, c = kit.tag(R, mat('mat_number'), mat('mat_mannequin_trim'))
    if kind == 'F':
        l = kit.lashes(R, R.get('pupil') or (0, 0), mat(f'mat_{nm}_head'))
        obs.append(l)
    return obs + [t, c]


def dress(R, obs, oid, mats, folder, tex=True):
    m = 'mat_cloth_' + oid
    a, hide, keep, e = wear.outfit(oid, R, folder, mat(m), textures=tex)
    mats[m] = e
    kit.strip_under(R['low']['Body'], R['P'], hide, keep)
    sink(R['low']['Body'], a, R['P'][:, 2].max() / 1.8)
    return a


def sink(body, cloth, k):
    """skin that is left just below a garment goes a few millimetres in, so nothing shows through when the figure moves"""
    V = verts(body.data)
    for o in cloth:
        bv = BVHTree.FromPolygons(verts(o.data).tolist(), tri_data(o.data)[1].tolist())
        for i, v in enumerate(V):
            p, n, _, d = bv.find_nearest(mathutils.Vector(v), .03 * k)
            if p is None:
                continue
            p, n = np.array(p), np.array(n)
            sg = (v - p) @ n
            lat = np.linalg.norm(v - p - sg * n)
            w = smooth(.012 * k, .002 * k, lat)
            if sg > -.006 * k and w > 0:
                V[i] = v - n * (sg + .006 * k) * w
    set_verts(body.data, V)


def pumps(R, colour='leather'):
    o, cov = kit.pumps(R, mat('mat_mannequin_trim'), colour)
    kit.strip_under(R['low']['Body'], R['P'], cov)
    return o


def finish(name, R, obs, mats, clips, folder=None, **facts):
    n = assemble.export(os.path.join(folder or OUTM, name + '.fbx'), obs, R['B'], mats, clips, facts)
    log(name, 'triangles', n)


ALLCLIPS = [('pose_' + p, p) for p in assemble.CLIPS]


def shared():
    # the six poses that are not in the game's library yet, in the units of BodyPose (only what differs from 'stand')
    st = poses.LIB['stand']
    ex = {n: {k: np.asarray(v).round(4).tolist() for k, v in p.items() if not np.allclose(v, st.get(k, 1e9))} for n, p in poses.EXTRA.items()}
    json.dump(dict(base='stand', poses=ex), open(os.path.join(OUTM, 'mannequin_extra_poses.json'), 'w'), indent=1)
    kit.swatches(OUTM)
    kit.sash_texture(os.path.join(OUTM, 'mannequin_sash'))
    kit.tag_texture(os.path.join(OUTM, 'mannequin_number'))
    for i, c in specs.CONTESTANTS.items():
        kit.tag_texture(os.path.join(OUTM, f'mannequin_number_{i}'), i, seed=i, name='DANNY' if i == 8 else None)


def F(tex=True):
    R, nm = base_figure('F', tex)
    mats = {}
    obs = common(R, nm, 'F', mats)
    finish('Mannequin_F_A', R, obs, mats, ALLCLIPS)


def F2(tex=True):
    R, nm = base_figure('F', False)
    mats = {}
    obs = common(R, nm, 'F', mats)
    obs += dress(R, obs, 'blouse_rose', mats, OUTM, tex)
    obs.append(pumps(R))
    w, e = wear.wig('short03', R, OUTM, 'short_dark', mat('mat_wig_short_dark'), '#3b2a21', textures=tex)
    mats['mat_wig_short_dark'] = e
    finish('Mannequin_F_B', R, obs + [w], mats, [('pose_present', 'present')])


def M(tex=True):
    R, nm = base_figure('M', tex)
    mats = {}
    obs = common(R, nm, 'M', mats)
    finish('Mannequin_M_A', R, obs, mats, ALLCLIPS)


def M2(tex=True):
    R, nm = base_figure('M', False)
    mats = {}
    obs = common(R, nm, 'M', mats)
    obs += dress(R, obs, 'suit_brown', mats, OUTM, tex) + dress(R, obs, 'shoes_brown', mats, OUTM, tex)
    finish('Mannequin_M_B', R, obs, mats, [('pose_talking', 'talking')])


def C(tex=True):
    R, nm = base_figure('C', tex, size=1024)
    mats = {}
    obs = common(R, nm, 'C', mats)
    obs += dress(R, obs, 'kid_play', mats, OUTM, tex) + dress(R, obs, 'shoes_white', mats, OUTM, tex)
    finish('Mannequin_Child', R, obs, mats, ALLCLIPS)


TARGETS = dict(S=lambda t: shared(), F=F, F2=F2, M=M, M2=M2, C=C)

if __name__ == '__main__':
    t = not int(os.environ.get('MQ_NOTEX', '0'))
    import build, cast                                             # one copy of this module for everybody
    build.T0 = T0
    TARGETS.update(D=cast.damaged, B=cast.base)
    todo = ['S', 'F', 'M', 'C', 'F2', 'M2', 'D', 'B', *'12345678'] if sys.argv[1:] == ['ALL'] else sys.argv[1:]
    for a in todo:
        TARGETS[a](t) if a in TARGETS else cast.contestant(int(a), t)
