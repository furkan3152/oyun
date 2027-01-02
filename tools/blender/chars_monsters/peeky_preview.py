"""Preview pictures of Peeky in believable mall rooms (Cycles, CPU). The rooms use the game's own surface textures and a few
of its props; they only exist for these pictures. Fur is grown as strands from the exported vertex colours and textures
(length = R * 42 mm), which is what the shell shader of the game approximates; `shells` renders that approximation itself.
Run: /opt/bl/bin/python peeky_preview.py <day|clean|door|torch|tear|chase|sil|shells|...> [draft]"""
import sys
sys.path.insert(0, __file__.rsplit('/', 1)[0])
import peeky_head as H
from peeky_rig import *
import io
import re

GT = os.path.join(REPO, 'game/Assets/Art/Textures')
PROPS = os.path.join(REPO, 'game/Assets/Art/Props/Models')
TEX = os.path.join(OUT, 'Peeky')
DRAFT = 'draft' in sys.argv
PRE = os.path.join(TMP, 'r') if DRAFT else PREV


# ================================================================= materials of the building
_m = {}


def surf_mat(name, size=2.0, tint=(1, 1, 1), rough=None, bump=.6, key=None, wear=0.0, coat=0.0):
    k = key or (name, size, tint, rough)
    if k in _m:
        return _m[k]
    m = bpy.data.materials.new('set_' + name)
    m.use_nodes = True
    nt = m.node_tree
    N = nt.nodes
    b = N['Principled BSDF']
    tc = N.new('ShaderNodeTexCoord')
    mp = N.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value = (1 / size,) * 3
    nt.links.new(tc.outputs['Object'], mp.inputs[0])

    def im(sfx, cs):
        n = N.new('ShaderNodeTexImage')
        n.image = bpy.data.images.load(os.path.join(GT, name + sfx), check_existing=True)
        n.image.colorspace_settings.name = cs
        n.projection = 'BOX'
        n.projection_blend = .1
        nt.links.new(mp.outputs[0], n.inputs[0])
        return n
    a = im('_a.jpg', 'sRGB')
    mx = N.new('ShaderNodeMix')
    mx.data_type = 'RGBA'
    mx.blend_type = 'MULTIPLY'
    mx.inputs['Factor'].default_value = 1
    mx.inputs['B'].default_value = (*[float(x) for x in tint], 1)
    nt.links.new(a.outputs[0], mx.inputs['A'])
    col = mx.outputs['Result']
    if wear:                                                     # soft large dirt so that no wall is one colour
        no = N.new('ShaderNodeTexNoise')
        no.inputs['Scale'].default_value = .9
        no.inputs['Detail'].default_value = 7
        nt.links.new(tc.outputs['Object'], no.inputs['Vector'])
        mr = N.new('ShaderNodeMapRange')
        mr.inputs['From Min'].default_value, mr.inputs['From Max'].default_value = .35, .7
        mr.inputs['To Min'].default_value, mr.inputs['To Max'].default_value = 1 - wear, 1
        nt.links.new(no.outputs[0], mr.inputs[0])
        s = N.new('ShaderNodeVectorMath')
        s.operation = 'SCALE'
        nt.links.new(col, s.inputs[0])
        nt.links.new(mr.outputs[0], s.inputs['Scale'])
        col = s.outputs[0]
    nt.links.new(col, b.inputs['Base Color'])
    k_ = im('_m.png', 'Non-Color')
    if rough is None:
        iv = N.new('ShaderNodeMath')
        iv.operation = 'SUBTRACT'
        iv.inputs[0].default_value = 1
        nt.links.new(k_.outputs['Alpha'], iv.inputs[1])
        nt.links.new(iv.outputs[0], b.inputs['Roughness'])
    else:
        b.inputs['Roughness'].default_value = rough
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Coat Roughness'].default_value = .12
    n = im('_n.jpg', 'Non-Color')
    nm = N.new('ShaderNodeNormalMap')
    nm.inputs['Strength'].default_value = bump
    nt.links.new(n.outputs[0], nm.inputs['Color'])
    nt.links.new(nm.outputs[0], b.inputs['Normal'])
    _m[k] = m
    return m


def emit(col, k, name='lamp'):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    e = nt.nodes.new('ShaderNodeEmission')
    e.inputs[0].default_value = (*col, 1)
    e.inputs[1].default_value = k
    o = nt.nodes.new('ShaderNodeOutputMaterial')
    nt.links.new(e.outputs[0], o.inputs[0])
    return m


def box(lo, hi, m, bevel=.0):
    lo, hi = np.array(lo, float), np.array(hi, float)
    p = boxsphere(1, 'x')
    me = bpy.data.meshes.new('b')
    me.from_pydata((p.P * (hi - lo) / 2 + (hi + lo) / 2).tolist(), [], p.F)
    me.materials.append(m)
    o = bpy.data.objects.new('b', me)
    bpy.context.scene.collection.objects.link(o)
    if bevel:
        b = o.modifiers.new('b', 'BEVEL')
        b.width = bevel
        b.segments = 2
    return o


def text(s, at, size, m, font='LiberationSans-Bold.ttf', depth=.02, rx=90, rz=0):
    c = bpy.data.curves.new('t', 'FONT')
    c.body = s
    c.size = size
    c.extrude = depth
    c.align_x = 'CENTER'
    p = f'/usr/share/fonts/truetype/liberation/{font}'
    if os.path.exists(p):
        c.font = bpy.data.fonts.load(p, check_existing=True)
    o = bpy.data.objects.new('t', c)
    bpy.context.scene.collection.objects.link(o)
    o.location = at
    o.rotation_euler = (math.radians(rx), 0, math.radians(rz))
    c.materials.append(m)
    return o


_pm = {}


def prop_material(name, tint=None):
    """the material of a game prop, read from the game's own materials.json"""
    import json
    if 'json' not in _pm:
        _pm['json'] = json.load(open(os.path.join(REPO, 'game/Assets/Art/Props/materials.json')))['materials']
    j = _pm['json'].get(re.sub(r'\.\d+$', '', name), {})
    m = bpy.data.materials.new('p_' + name)
    m.use_nodes = True
    nt = m.node_tree
    N = nt.nodes
    b = N['Principled BSDF']
    c = lin(np.array(hexc('#' + j.get('baseColor', '8a8478').lstrip('#')), F)) if tint is None else np.array(tint)
    td = os.path.join(REPO, 'game/Assets/Art/Props/Textures')

    def im(k, cs):
        if not j.get(k):
            return None
        n = N.new('ShaderNodeTexImage')
        n.image = bpy.data.images.load(os.path.join(td, os.path.basename(j[k])), check_existing=True)
        n.image.colorspace_settings.name = cs
        mp = N.new('ShaderNodeMapping')
        uv = N.new('ShaderNodeUVMap')
        mp.inputs['Scale'].default_value = (j.get('tiling', 1),) * 3
        nt.links.new(uv.outputs[0], mp.inputs[0])
        nt.links.new(mp.outputs[0], n.inputs[0])
        return n

    def mul(x, y):
        q = N.new('ShaderNodeMix')
        q.data_type, q.blend_type = 'RGBA', 'MULTIPLY'
        q.inputs['Factor'].default_value = 1
        nt.links.new(x, q.inputs['A'])
        if isinstance(y, tuple):
            q.inputs['B'].default_value = y
        else:
            nt.links.new(y, q.inputs['B'])
        return q.outputs['Result']
    b.inputs['Roughness'].default_value = 1 - j.get('smoothness', .4)
    b.inputs['Metallic'].default_value = j.get('metallic', 0)
    t = im('baseMap', 'sRGB')
    col = (*[float(x) for x in c[:3]], 1)
    if t is not None:
        nt.links.new(mul(t.outputs[0], col), b.inputs['Base Color'])
    else:
        b.inputs['Base Color'].default_value = col
    n = im('normalMap', 'Non-Color')
    if n is not None:
        nm = N.new('ShaderNodeNormalMap')
        nt.links.new(n.outputs[0], nm.inputs['Color'])
        nt.links.new(nm.outputs[0], b.inputs['Normal'])
    e = j.get('emission')
    if e and max(e) > 0:
        b.inputs['Emission Color'].default_value = (*[x / max(e) for x in e], 1)
        b.inputs['Emission Strength'].default_value = max(e)
    return m


def prop(name, at, rz=0, tint=None):
    """a prop of the game"""
    p = os.path.join(PROPS, name + '.fbx')
    if not os.path.exists(p):
        return []
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=p)
    new = [o for o in bpy.data.objects if o not in old]
    e = bpy.data.objects.new('prop', None)
    bpy.context.scene.collection.objects.link(e)
    for o in new:
        if o.parent is None:
            o.parent = e
        if o.type == 'MESH':
            for i, m in enumerate(o.data.materials):
                o.data.materials[i] = prop_material(m.name if m else 'x', tint)
    e.location = at
    e.rotation_euler = (0, 0, math.radians(rz))
    return new


# ================================================================= him
def load(clean=False, rec=0.0):
    bpy.ops.wm.open_mainfile(filepath=TMP + '/peeky_model.blend')
    _m.clear()
    sfx = '_1996' if clean else ''

    def mk(name, base, **k):
        m = tex_mat(name, os.path.join(TEX, base + sfx), **k)
        return m
    M = {'mat_peeky_fur': mk('r_fur', 'peeky_fur', sheen=.12, spec=.18, sat=.80), 'mat_peeky_parts': mk('r_parts', 'peeky_parts'), 'mat_peeky_porcelain': mk('r_porc', 'peeky_parts', coat=.35),
         'mat_peeky_glass': glass_material('r_glass', (.93, .95, .95)), 'emi_rec': flat_material('r_rec', (.45, .02, .015), .3, emis=0)}
    if rec:
        b = M['emi_rec'].node_tree.nodes['Principled BSDF']
        b.inputs['Emission Color'].default_value = (1, .03, .015, 1)
        b.inputs['Emission Strength'].default_value = rec
    obs = {o.name: o for o in bpy.data.objects if o.type == 'MESH'}
    for o in obs.values():
        for i, m in enumerate(o.data.materials):
            o.data.materials[i] = M[m.name]
        o.data.materials.update() if hasattr(o.data.materials, 'update') else None
    obs['Peeky_Inner'].hide_render = True
    _m.clear()
    if clean:
        shape(obs, suit_1996=1)
    return bpy.data.objects['Peeky'], obs


def shape(obs, **k):
    for o in obs.values():
        if o.data.shape_keys:
            for n, v in k.items():
                if n in o.data.shape_keys.key_blocks:
                    o.data.shape_keys.key_blocks[n].value = v


def tex_file(base):
    for e in ('.png', '.jpg'):
        if os.path.exists(base + e):
            return base + e
    raise FileNotFoundError(base)


def tex_mat(name, base, coat=0.0, sheen=0.0, spec=.5, sat=1.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    N = nt.nodes
    b = N['Principled BSDF']

    def im(s, cs):
        n = N.new('ShaderNodeTexImage')
        n.image = bpy.data.images.load(tex_file(base + s), check_existing=True)
        n.image.colorspace_settings.name = cs
        return n
    a, k, n = im('_albedo', 'sRGB'), im('_mask', 'Non-Color'), im('_normal', 'Non-Color')
    sp = N.new('ShaderNodeSeparateColor')
    nt.links.new(k.outputs[0], sp.inputs[0])
    hs = N.new('ShaderNodeHueSaturation')
    hs.inputs['Saturation'].default_value = sat
    nt.links.new(a.outputs[0], hs.inputs['Color'])
    nt.links.new(hs.outputs[0], b.inputs['Base Color'])
    nt.links.new(sp.outputs[0], b.inputs['Metallic'])
    iv = N.new('ShaderNodeMath')
    iv.operation = 'SUBTRACT'
    iv.inputs[0].default_value = 1
    nt.links.new(k.outputs['Alpha'], iv.inputs[1])
    nt.links.new(iv.outputs[0], b.inputs['Roughness'])
    nm = N.new('ShaderNodeNormalMap')
    nt.links.new(n.outputs[0], nm.inputs['Color'])
    nt.links.new(nm.outputs[0], b.inputs['Normal'])
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Coat Roughness'].default_value = .10
    b.inputs['Sheen Weight'].default_value = sheen
    b.inputs['Specular IOR Level'].default_value = spec
    return m


def pose(rig_ob, clip, frame):
    from peeky_anims import load_rig, make_biped, build, CLIPS, DANGLE
    from anim import solve
    r = load_rig(rig_ob)
    bp = make_biped(r)
    build(bp)
    c = next(c for c in CLIPS if c.name == clip)
    A, T = solve(bp, c, frames=[frame], dangle=DANGLE)[0]
    r.apply(A, T)
    bpy.context.view_layer.update()
    return c


def fur(ob, count, clean=False, box_=None, width=.00030, length=.042, seed=1, clump=.5, droop=.7, root=.60):
    """strands on the posed cloth; box_ = (centre, radius) limits them to what the camera sees"""
    dg = bpy.context.evaluated_depsgraph_get()
    ev = ob.evaluated_get(dg)
    me = ev.to_mesh()
    tl, tv, tp = tri_data(me)
    P = np.zeros(len(me.vertices) * 3, F)
    me.vertices.foreach_get('co', P)
    P = P.reshape(-1, 3)
    N = vnormals(me).copy()
    mw = np.array(ev.matrix_world, F)
    P = P @ mw[:3, :3].T + mw[:3, 3]
    N = N @ mw[:3, :3].T
    N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9
    length = length * float(np.linalg.norm(mw[:3, 0]))
    uv = get_uv(ob.data)
    ca = ob.data.color_attributes['Col']
    c = np.zeros(len(ob.data.loops) * 4, F)
    ca.data.foreach_get('color_srgb', c)
    R, Mt = c.reshape(-1, 4)[:, 0], c.reshape(-1, 4)[:, 2]
    if clean:
        R = c.reshape(-1, 4)[:, 3]                                # the length of 1996
        R = np.where(R > .02, np.maximum(R, .24), R)
        Mt = Mt * .1
    g = np.random.default_rng(seed)
    ar = np.linalg.norm(np.cross(P[tv[:, 1]] - P[tv[:, 0]], P[tv[:, 2]] - P[tv[:, 0]]), axis=1)
    ar *= (R[tl].max(1) > .02)
    if box_ is not None:
        ar *= np.linalg.norm(P[tv].mean(1) - np.asarray(box_[0], F), axis=1) < box_[1]
    t = g.choice(len(tl), count, p=ar / ar.sum())
    u, v = g.random(count), g.random(count)
    f = u + v > 1
    u[f], v[f] = 1 - u[f], 1 - v[f]
    w = np.stack([1 - u - v, u, v], 1).astype(F)
    ip = lambda A, ix: (A[ix[t]] * w[..., None]).sum(1) if A.ndim == 2 else (A[ix[t]] * w).sum(1)
    p, n, q, r, mt = ip(P, tv), ip(N, tv), ip(uv, tl), ip(R, tl), ip(Mt, tl)
    n /= np.linalg.norm(n, axis=1, keepdims=True)
    L = length * r * g.uniform(.6, 1.1, count)
    k = L > .0018
    p, n, q, L, mt = p[k], n[k], q[k], L[k], mt[k]
    m = len(p)
    ns = Noise(5)
    j = np.stack([ns(p, 46), ns(p, 46, 31.7), ns(p, 46, 77.1)], 1) + .6 * np.stack([ns(p, 130), ns(p, 130, 11.7), ns(p, 130, 47.1)], 1)
    fine = g.normal(0, .13, (m, 3))
    dn = np.array([0, 0, -1.0]) - (-n[:, 2:3]) * n
    cl = (clump * (.55 + 1.1 * mt))[:, None]
    d1 = n * .9 + .5 * cl * j + fine + droop * .45 * dn
    d2 = n * .42 + 1.05 * cl * j + fine * 1.4 + droop * 1.15 * dn
    d1 /= np.linalg.norm(d1, axis=1, keepdims=True)
    d2 /= np.linalg.norm(d2, axis=1, keepdims=True)
    K = np.stack([p - n * .0008, p + d1 * (L * .36)[:, None], p + (d1 * .36 + (d1 + d2) * .5 * .34) * L[:, None], p + (d1 * .36 + (d1 + d2) * .5 * .34 + d2 * .30) * L[:, None]], 1)
    hc = bpy.data.hair_curves.new('fur')
    hc.add_curves([4] * m)
    hc.attributes['position'].data.foreach_set('vector', K.astype(F).ravel())
    ra = hc.attributes.get('radius') or hc.attributes.new('radius', 'FLOAT', 'POINT')
    ra.data.foreach_set('value', np.tile(np.array([1.0, .95, .75, .3], F) * width, m))
    from PIL import Image
    im = np.asarray(Image.open(tex_file(os.path.join(TEX, 'peeky_fur' + ('_1996' if clean else '') + '_albedo'))).convert('RGB').resize((2048, 2048)), F)[::-1] / 255
    col = lin(sample(im, q[:, 0], q[:, 1])) * g.uniform(.80, 1.20, (m, 1)).astype(F)
    col = col + (col.mean(1, keepdims=True) - col) * .13          # light that bounces between strands saturates; the shells of the game do not
    a = hc.attributes.new('col', 'FLOAT_COLOR', 'CURVE')
    a.data.foreach_set('color', np.concatenate([col, np.ones((m, 1), F)], 1).astype(F).ravel())
    o = bpy.data.objects.new('fur_preview', hc)
    bpy.context.scene.collection.objects.link(o)
    ma = bpy.data.materials.new('strand')
    ma.use_nodes = True
    nt = ma.node_tree
    b = nt.nodes['Principled BSDF']
    at = nt.nodes.new('ShaderNodeAttribute')
    at.attribute_name = 'col'
    hi = nt.nodes.new('ShaderNodeHairInfo')
    mr = nt.nodes.new('ShaderNodeMapRange')
    mr.inputs['To Min'].default_value, mr.inputs['To Max'].default_value = root, 1.14
    nt.links.new(hi.outputs['Intercept'], mr.inputs[0])
    s = nt.nodes.new('ShaderNodeVectorMath')
    s.operation = 'SCALE'
    nt.links.new(at.outputs['Color'], s.inputs[0])
    nt.links.new(mr.outputs[0], s.inputs['Scale'])
    nt.links.new(s.outputs[0], b.inputs['Base Color'])
    b.inputs['Roughness'].default_value = .62
    b.inputs['Specular IOR Level'].default_value = .22
    hc.materials.append(ma)
    ev.to_mesh_clear()
    return o


def person(at, rz):
    """the 1.78 m yardstick"""
    d = np.load(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'data', 'peeky_person.npz'))
    e = bpy.data.objects.new('person', None)
    bpy.context.scene.collection.objects.link(e)
    for k in ('skin', 'suit', 'hair'):
        me = bpy.data.meshes.new(k)
        Fq, U = d[k + '_F'], d[k + '_U'].astype(F)
        me.from_pydata(d[k + '_P'].astype(float).tolist(), [], [tuple(int(i) for i in f if i >= 0) for f in Fq])
        uv = me.uv_layers.new(name='UVMap')
        uv.data.foreach_set('uv', np.concatenate([U[i][Fq[i] >= 0] for i in range(len(Fq))]).ravel())
        me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
        if k == 'skin':
            m = flat_material('skin', (.72, .53, .43), .5)
        else:
            t = os.path.join(TMP, f'person_{k}.png')
            open(t, 'wb').write(d[k + '_tex'].tobytes())
            m = bpy.data.materials.new(k)
            m.use_nodes = True
            nt = m.node_tree
            b = nt.nodes['Principled BSDF']
            i = nt.nodes.new('ShaderNodeTexImage')
            i.image = bpy.data.images.load(t)
            nt.links.new(i.outputs[0], b.inputs['Base Color'])
            b.inputs['Roughness'].default_value = .85 if k == 'suit' else .6
            if k == 'hair':
                nt.links.new(i.outputs[1], b.inputs['Alpha'])
        me.materials.append(m)
        o = bpy.data.objects.new(k, me)
        bpy.context.scene.collection.objects.link(o)
        o.parent = e
        s = o.modifiers.new('s', 'SUBSURF')
        s.levels = s.render_levels = 1 if k != 'hair' else 0
    e.location = at
    e.rotation_euler = (0, 0, math.radians(rz))
    return e


# ================================================================= rooms
def shopfront(y, x0, x1, name, lit=(1.0, .74, .46), power=60, dark=False):
    """one storefront seen from the hall: fascia, letters, bronze mullions, glass, a shop behind it"""
    wall = surf_mat('wallpaint', 2.4, (.80, .74, .62), wear=.18)
    tile = surf_mat('tilesmall', 1.2, (.30, .44, .40), rough=.25)
    bronze = flat_material('bronze', (.30, .24, .17), .38, .85)
    fas = surf_mat('wallpaint', 2.4, (.22, .33, .30) if not dark else (.33, .14, .11), rough=.45, key=('fas', name))
    box((x0, y, 2.62), (x1, y + .30, 3.42), fas)
    box((x0, y + .02, 3.42), (x1, y + .30, 4.4), wall)
    box((x0, y - .03, 2.56), (x1, y + .30, 2.62), bronze, .004)
    box((x0, y - .03, 3.42), (x1, y + .30, 3.46), bronze, .004)
    for x in (x0, x1):
        box((x - .20, y - .06, 0), (x + .20, y + .30, 2.56), tile, .006)
        box((x - .22, y - .08, 0), (x + .22, y + .30, .16), surf_mat('marbleblk', 1.0, rough=.2), .006)
    n = max(2, int(round((x1 - x0 - .4) / 1.15)))
    xs = np.linspace(x0 + .2, x1 - .2, n + 1)
    door = n // 2
    for x in xs:
        box((x - .025, y + .06, 0), (x + .025, y + .14, 2.56), bronze, .004)
    box((x0 + .2, y + .06, .0), (x1 - .2, y + .14, .14), bronze, .004)
    box((x0 + .2, y + .07, 2.10), (x1 - .2, y + .13, 2.15), bronze, .003)
    g = glass_material('pane', (.93, .96, .95))
    for i in range(n):
        if i != door:
            box((xs[i], y + .098, .1), (xs[i + 1], y + .102, 2.56), g)
    # the shop
    fl = surf_mat('carpet', 1.5, (.75, .68, .60))
    iw = surf_mat('wallpaint', 2.4, (.86, .76, .62), key=('iw',))
    box((x0, y + .3, -.02), (x1, y + 4.2, .002), fl)
    box((x0, y + 4.2, 0), (x1, y + 4.3, 3), iw)
    box((x0 - .02, y + .3, 0), (x0 + .02, y + 4.2, 3), iw)
    box((x1 - .02, y + .3, 0), (x1 + .02, y + 4.2, 3), iw)
    box((x0, y + .3, 2.9), (x1, y + 4.2, 3.0), surf_mat('ceiltile', 1.2, rough=.9))
    text(name, ((x0 + x1) / 2, y - .02, 2.86), .40, emit((1, .86, .62) if not dark else (.25, .20, .16), 5.0 if not dark else .25), 'LiberationSerif-BoldItalic.ttf')
    if not dark:
        for x in np.linspace(x0 + .8, x1 - .8, 3):
            box((x - .28, y + 1.6, 2.885), (x + .28, y + 2.2, 2.899), emit(lit, 7))
        light('AREA', ((x0 + x1) / 2, y + 2.0, 2.8), ((x0 + x1) / 2, y + 2.0, 0), power, 2.0, lit)


def atrium():
    """daytime: under a skylight, 1980s mall, terrazzo, shops on the far side"""
    world((.55, .62, .70), .11)
    box((-9, -7, -.10), (9, 6.2, 0), surf_mat('terrazzo', 1.9, (.96, .92, .86), coat=.18))
    ter = surf_mat('terrazzotint', 1.6, (.52, .24, .15), coat=.18)
    teal = surf_mat('terrazzotint', 1.6, (.16, .33, .30), coat=.18, key='teal')
    brass = flat_material('brass', (.55, .43, .22), .3, .95)
    for y0, y1, m in ((3.9, 4.5, ter), (4.56, 4.72, teal)):
        box((-9, y0, -.05), (9, y1, .0008), m)
    for y in (3.88, 4.53, 4.74):
        box((-9, y - .006, -.05), (9, y + .006, .0012), brass)
    for x in (-3.6, .0, 3.6):
        box((x - .004, -7, -.05), (x + .004, 3.88, .0010), brass)
    shopfront(6.2, -8.2, -2.7, "Bellamy's")
    shopfront(6.2, -2.7, 2.7, 'Toy Kingdom', (1, .80, .55), 90)
    shopfront(6.2, 2.7, 8.2, 'VoltHouse', (.75, .85, 1.0), 70)
    for x, nm in ((-5.6, 'rack_round'), (-4.4, 'dress_form'), (-1.6, 'shelf_toys_a'), (1.7, 'shelf_toys_b'), (4.6, 'shelf_tech')):
        prop(nm, (x, 8.3 + (.4 if 'shelf' in nm else 0), 0), 0)
    # soffit over the walkway, downlights; the slab edge of the floor above
    cl = surf_mat('ceiltile', 1.2, (.94, .92, .86), rough=.9)
    box((-9, 2.9, 4.4), (9, 6.6, 4.5), cl)
    box((-9, 2.75, 4.25), (9, 2.9, 5.0), surf_mat('wallpaint', 2.4, (.42, .17, .11), rough=.5, key='slab'))
    for x in np.arange(-7.2, 7.3, 1.8):
        o = lathe([(.0003, 0), (.085, 0)], 20, 'x')
        me = bpy.data.meshes.new('d')
        me.from_pydata((o.P[:, [0, 2, 1]] + A_(x, 5.2, 4.395)).tolist(), [], o.F)
        me.materials.append(emit((1, .82, .58), 25))
        q = bpy.data.objects.new('d', me)
        bpy.context.scene.collection.objects.link(q)
        light('SPOT', (x, 5.2, 4.38), (x, 5.2, 0), 55, .05, (1, .80, .56), 80, .7)
    col = surf_mat('tilesmall', 1.2, (.55, .27, .18), rough=.25, key='col')
    for x in (-5.4, 5.4):
        box((x - .3, 2.8, 0), (x + .3, 3.4, 2.2), col, .01)
        box((x - .28, 2.82, 2.2), (x + .28, 3.38, 4.3), surf_mat('plaster', 2, (.88, .84, .74)), .01)
        prop('planter_palm', (x + (1.05 if x < 0 else -1.05), 3.2, 0), 20)
    prop('bench', (2.55, 2.5, 0), 180)
    # skylight: a grid of bars 9 m up, sun through it, soft sky under it
    bar = flat_material('bar', (.5, .48, .44), .5)
    for x in np.arange(-6, 6.1, 1.5):
        box((x - .06, -6, 9.2), (x + .06, 2.9, 9.4), bar)
    for y in np.arange(-6, 3, 1.5):
        box((-6, y - .06, 9.2), (6, y + .06, 9.4), bar)
    box((-9, 2.9, 5.0), (9, 3.1, 9.6), surf_mat('plaster', 2.4, (.86, .82, .72), key='up'))
    sky = light('AREA', (0, -1.6, 9.0), (0, -1.6, 0), 620, 8.0, (.80, .90, 1.0))
    s = light('SUN', (0, 0, 12), (1.9, 4.9, 0), 3.6, .02, (1, .90, .74))
    s.data.angle = math.radians(1.2)
    return sky


def corridor_night(exit_x=1.02):
    """after closing: a dark stock room, its door open to a service corridor that still has light"""
    world((.10, .13, .18), .03)
    wall = surf_mat('wallpaint', 2.4, (.62, .60, .52), wear=.35)
    low = surf_mat('wallpaint', 2.4, (.20, .30, .27), rough=.45, key='low')
    steel = surf_mat('smooth', 1.5, (.34, .30, .25), rough=.42, key='steel')
    fl = surf_mat('lino', 1.6, (.62, .58, .48), coat=.25)
    rub = flat_material('skirt', (.09, .085, .08), .5)
    # partition at y 0 .. .16 with a 1.0 x 2.24 opening from x -.5 to .5
    for x0, x1 in ((-3.2, -.5), (.5, 3.2)):
        box((x0, 0, 0), (x1, .16, 2.95), wall)
        box((x0, -.004, 0), (x1, .164, 1.05), low)
        box((x0, -.010, 1.05), (x1, .170, 1.075), rub, .003)
        box((x0, -.014, 0), (x1, .174, .11), rub, .004)
    box((-.5, 0, 2.24), (.5, .16, 2.95), wall)
    for x0, x1 in ((-.56, -.5), (.5, .56)):
        box((x0, -.02, 0), (x1, .18, 2.30), steel, .006)
    box((-.56, -.02, 2.24), (.56, .18, 2.30), steel, .006)
    box((-3.2, -4.2, -.1), (3.2, .08, 0), surf_mat('concretefloor', 2.2, (.62, .58, .52)))
    box((-9, .08, -.1), (9, 2.5, 0), fl)
    box((-9, 2.5, 0), (9, 2.6, 2.95), wall)
    box((-9, 2.496, 0), (9, 2.5, 1.05), low)
    box((-9, 2.488, 1.05), (9, 2.5, 1.075), rub, .003)
    box((-9, 2.48, 0), (9, 2.5, .11), rub)
    cl = surf_mat('ceiltile', 1.2, (.80, .77, .68), rough=.9)
    box((-9, .1, 2.95), (9, 2.6, 3.0), cl)
    box((-3.2, -4.2, 2.95), (3.2, .1, 3.0), cl)
    box((-3.3, -4.2, 0), (-3.2, .1, 3), wall)
    box((3.2, -4.2, 0), (3.3, .1, 3), wall)
    return wall


def shot(name, samples, w=960, h=540):
    setup_cycles(12 if DRAFT else samples, w // (2 if DRAFT else 1), h // (2 if DRAFT else 1), 2)
    sc = bpy.context.scene
    sc.cycles.transparent_max_bounces = 16
    sc.cycles.use_preview_denoising = False
    sc.view_settings.look = 'AgX - Medium High Contrast'
    p = os.path.join(PRE, name + '.png')
    render(p)
    print('->', p, flush=True)


CNT = (lambda n: n // 3 if DRAFT else n)


# ================================================================= pictures
def day(clean=False):
    ob, obs = load(clean)
    if not clean:
        pose(ob, 'idle_sway', 0)
    else:
        ob.scale = (.86,) * 3
        pose(ob, 'wave', 40)
    bpy.context.view_layer.update()
    fur(obs['Peeky_Fur'], 1000000 if not DRAFT else 600000, clean, width=.00052, clump=.20, droop=1.0, root=.85)
    atrium()
    person((-1.02, -.35, 0) if not clean else (-1.34, -.28, 0), 180 + 52 if not clean else 62)
    camera((1.15, -5.0, 1.52), (-.30, .2, 1.24), 38, dof=5.3, fstop=4.0)
    light('AREA', (-4.6, -1.7, 3.9), (0, 0, 1.3), 120, 1.1, (1, .95, .86))
    light('AREA', (2.6, -4.4, 2.6), (0, 0, 1.3), 14, 1.8, (.80, .90, 1))
    shot('v2_peeky_1996' if clean else 'v2_peeky_day', 56)


def tube_light(at, k, col=(.86, .95, 1.0), L=1.15, power=14, along='x'):
    """a fluorescent fitting: housing, tube, and the light it gives"""
    x, y, z = at
    w, d = (L / 2, .07) if along == 'x' else (.07, L / 2)
    box((x - w - .03, y - d - .02, z), (x + w + .03, y + d + .02, z + .05), flat_material('fit', (.55, .54, .50), .5))
    box((x - w, y - (.018 if along == 'x' else d), z - .03), (x + w, y + (.018 if along == 'x' else d), z + .001), emit(col, k))
    l = light('AREA', (x, y, z - .04), (x, y, 0), power, L, col)
    l.data.shape = 'RECTANGLE'
    l.data.size, l.data.size_y = (L, .08) if along == 'x' else (.08, L)
    return l


def exit_sign(at, rz=0, k=5.0):
    x, y, z = at
    box((x - .17, y - .02, z - .10), (x + .17, y + .02, z + .10), flat_material('exitbox', (.75, .73, .66), .5), .004)
    text('EXIT', (x, y - .022, z - .058), .165, emit((1, .10, .05), k), depth=.001)
    light('AREA', (x, y - .06, z), (x, y - 2, z - 1.2), 2.2, .25, (1, .14, .07))


def door():
    """half of him behind a door frame, seen from a dark stock room"""
    ob, obs = load(rec=5.0)
    pose(ob, 'idle_peek', 120)
    shape(obs, lens_iris=.25)
    ob.location = (-.535, .66, 0)
    bpy.context.view_layer.update()
    fur(obs['Peeky_Fur'], CNT(420000), width=.00036)
    corridor_night()
    tube_light((1.55, 1.75, 2.90), 12, power=62)
    tube_light((-3.6, 1.30, 2.90), 9, power=40)
    exit_sign((.62, 2.47, 2.36), k=6)
    prop('shelf_metal', (2.25, -.75, 0), -90)
    prop('box_carton', (1.05, -.55, 0), 24)
    prop('mannequin_torso', (-1.30, -.42, 0), 30)
    prop('mop_bucket', (.95, 2.0, 0), 10)
    # a caged work lamp somewhere behind the camera: weak, warm, from the right
    light('SPOT', (1.35, -2.75, 2.10), (-.30, .10, 1.78), 95, .05, (1, .80, .56), 30, 1.0)
    light('AREA', (.75, -2.30, 1.95), (-.35, .2, 2.0), 1.1, .07, (1, .92, .80))
    light('AREA', (-1.9, -3.4, 2.6), (0, 0, 1.2), 4.0, 1.6, (.45, .60, .85))
    camera((.52, -2.35, 1.60), (-.20, .1, 1.53), 38, dof=2.62, fstop=2.8)
    shot('v2_peeky_door', 56)


def torch():
    """sixty centimetres, the light of a phone"""
    ob, obs = load()
    pose(ob, 'idle_sway', 150)
    shape(obs, lens_iris=.35)
    ob.location = (0, -1.45, 0)
    bpy.context.view_layer.update()
    c = np.array(ob.matrix_world @ ob.pose.bones['head'].matrix @ ob.data.bones['head'].matrix_local.inverted() @ mathutils.Vector(tuple(HEADC + A_(0, -.19, -.005))))
    fur(obs['Peeky_Fur'], CNT(620000), box_=(c + A_(0, .15, -.15), .58), width=.00017)
    corridor_night()
    tube_light((1.9, 1.35, 2.90), 5, power=10)
    exit_sign((.62, 2.44, 2.30), k=5)
    cam = c + A_(.115, -.59, -.045)
    camera(cam, c + A_(.004, 0, -.012), 30, dof=.585, fstop=5.6)
    light('SPOT', cam + A_(-.035, .0, .055), c + A_(0, 0, -.01), 8.5, .004, (1, .965, .90), 74, .75)
    light('AREA', cam + A_(0, -.25, -.55), c, .16, .6, (.9, .85, .8))
    shot('v2_peeky_torch', 56)


def scream():
    """the seam gives way: the last thing before the picture is lost"""
    ob, obs = load(rec=3.0)
    pose(ob, 'kill_lunge', 30)
    shape(obs, jaw_open=1, lens_iris=0)
    ob.location = (0, -.55, 0)
    bpy.context.view_layer.update()
    c = np.array(ob.matrix_world @ ob.pose.bones['head'].matrix @ ob.data.bones['head'].matrix_local.inverted() @ mathutils.Vector(tuple(HEADC + A_(0, -.15, -.07))))
    fur(obs['Peeky_Fur'], CNT(520000), box_=(c + A_(0, .2, -.1), .75), width=.00020)
    corridor_night()
    tube_light((1.6, 1.35, 2.90), 8, power=30)
    exit_sign((.62, 2.44, 2.30), k=5)
    cam = c + A_(.10, -.80, -.12)
    camera(cam, c + A_(.0, 0, -.03), 28, dof=.80, fstop=5.6)
    light('SPOT', cam + A_(-.035, .0, .055), c + A_(0, 0, -.03), 15, .004, (1, .965, .90), 80, .75)
    light('AREA', cam + A_(0, -.25, -.55), c, .2, .6, (.9, .85, .8))
    shot('v2_peeky_jaw_open', 56)


def tear():
    """chapter 5: the seam opens on the shutter. Less than a second in the game."""
    ob, obs = load()
    pose(ob, 'idle_sway', 0)
    shape(obs, head_tear=1.0, lens_iris=.5)
    obs['Peeky_Inner'].hide_render = False
    ob.location = (0, -.62, 0)
    bpy.context.view_layer.update()
    c = np.array(ob.matrix_world @ mathutils.Vector(tuple(HEADC)))
    fur(obs['Peeky_Fur'], CNT(420000), box_=(c + A_(0, 0, -.1), .50), width=.00022)
    world((.10, .13, .18), .03)
    box((-4, .3, 0), (4, .4, 3.2), surf_mat('corrugated', 1.0, (.62, .60, .55), rough=.42, bump=1.2))
    for x in (-1.5, 1.7):
        box((x - .06, .2, 0), (x + .06, .34, 3.2), surf_mat('smooth', 1.5, (.30, .27, .23), rough=.4, key='steel'), .005)
    box((-4, -6, -.1), (4, .4, 0), surf_mat('terrazzo', 1.9, (.9, .85, .8)))
    box((-4, -.2, 2.9), (4, .5, 3.4), surf_mat('wallpaint', 2.4, (.42, .17, .11), rough=.5, key='slab'))
    exit_sign((-1.05, .12, 2.55), k=5)
    light('AREA', (1.35, -2.75, 2.28), c + A_(.06, 0, .03), 24, .26, (1, .86, .66))
    light('AREA', (2.1, -.35, 2.5), c, 9, .5, (1, .22, .10))
    light('AREA', (-1.7, -2.4, 2.5), c, 6.5, .45, (.60, .74, 1))
    camera((.98, -1.93, 2.02), c + A_(.03, 0, -.03), 58, dof=1.3, fstop=5.6)
    shot('v2_peeky_tear', 56)


def hall_long(far=9.5):
    """service corridor, lights in islands"""
    world((.10, .13, .18), .03)
    wall = surf_mat('wallpaint', 2.4, (.66, .64, .55), wear=.35)
    low = surf_mat('wallpaint', 2.4, (.20, .30, .27), rough=.45, key='low')
    rub = flat_material('skirt', (.09, .085, .08), .5)
    steel = surf_mat('smooth', 1.5, (.30, .33, .33), rough=.42, key='steel')
    box((-1.35, -6, -.1), (1.35, far, 0), surf_mat('lino', 1.6, (.62, .58, .48), coat=.30))
    box((-1.35, -6, 2.95), (1.35, far, 3.0), surf_mat('ceiltile', 1.2, (.80, .77, .68), rough=.9))
    box((-1.35, far, 0), (1.35, far + .1, 3), wall)
    for s in (-1, 1):
        a, b = sorted((s * 1.35, s * 1.45))
        box((a, -6, 0), (b, far, 3), wall)
        for o, z0, z1, m in ((.004, 0, 1.05, low), (.012, 1.05, 1.075, rub), (.012, 0, .11, rub)):
            a, b = sorted((s * (1.35 - o), s * 1.36))
            box((a, -6, z0), (b, far, z1), m)
        for y in (-1.8 + (1.2 if s > 0 else 0), 3.2 + (1.4 if s > 0 else 0), 7.4):
            a, b = sorted((s * 1.325, s * 1.36))
            box((a, y - .52, 0), (b, y + .52, 2.22), steel, .006)
            a, b = sorted((s * 1.29, s * 1.33))
            box((a, y + .32, .98), (b, y + .44, 1.01), flat_material('lever', (.6, .58, .52), .3, .9), .004)
    for x, r in ((-1.05, .055), (-.90, .04), (1.12, .03)):
        p = sweep([(x, -6, 2.80), (x, far, 2.80)], r, 12, 'x')
        me = bpy.data.meshes.new('pipe')
        me.from_pydata(p.P.tolist(), [], p.F)
        me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
        me.materials.append(surf_mat('smooth', 1.5, (.45, .40, .32), rough=.5, key='pipe'))
        bpy.context.scene.collection.objects.link(bpy.data.objects.new('pipe', me))


def chase():
    """six moments of the chase cycle, one picture"""
    from PIL import Image, ImageDraw
    fr = (0, 3, 6, 10, 13, 16)
    cells = []
    for i, f in enumerate(fr):
        _m.clear()
        ob, obs = load(rec=0)
        pose(ob, 'run_chase', f)
        shape(obs, lens_iris=0)
        ob.location = (.44, 0, 0)                          # his left hand works along the wall
        bpy.context.view_layer.update()
        fur(obs['Peeky_Fur'], CNT(260000), width=.00048, seed=i)
        hall_long()
        tube_light((0, -1.0, 2.90), 8, (1, .93, .78), power=30, along='y')
        tube_light((0, 4.4, 2.90), 6, power=24, along='y')
        exit_sign((0, 9.4, 2.45), k=8)
        light('AREA', (-.4, -5.2, 1.6), (0, 0, 1.0), 3.2, .8, (.62, .74, .95))
        camera((-.40, -4.1, 1.05), (.40, -.3, .80), 46)
        setup_cycles(12 if DRAFT else 48, 480 // (2 if DRAFT else 1), 400 // (2 if DRAFT else 1), 2)
        bpy.context.scene.view_settings.look = 'AgX - Medium High Contrast'
        p = os.path.join(TMP, f'chase_{i}.png')
        render(p)
        cells.append(p)
        print('cell', i, flush=True)
    ims = [Image.open(p).convert('RGB') for p in cells]
    w, h = ims[0].size
    sh = Image.new('RGB', (w * 3, h * 2))
    for i, im in enumerate(ims):
        sh.paste(im, (w * (i % 3), h * (i // 3)))
    p = os.path.join(PRE, 'v2_peeky_chase.png')
    sh.save(p)
    print('->', p, flush=True)


def sil():
    """64 pixels tall at the end of a corridor, and the same pixels enlarged"""
    from PIL import Image
    ob, obs = load()
    pose(ob, 'idle_sway', 150)
    ob.location = (.1, 6.0, 0)
    bpy.context.view_layer.update()
    hall_long(10.5)
    tube_light((0, 8.6, 2.90), 9, power=60, along='x')
    tube_light((0, -2.5, 2.90), 2, (1, .9, .75), power=7, along='y')
    exit_sign((-.86, 10.4, 2.45), k=8)
    d = 2.27 * (40 / 36 * 960) / 64                      # distance at which he is 64 px tall
    camera((0, 6.0 - min(d, 11.8), 1.55), (0, 6, 1.35), 40 * min(1, 11.8 / d))
    shot('sil_raw', 48)
    im = Image.open(os.path.join(PRE, 'sil_raw.png')).convert('RGB')
    from bpy_extras.object_utils import world_to_camera_view as wv
    sc = bpy.context.scene
    a, b = (wv(sc, sc.camera, mathutils.Vector((.1, 5.9, z))) for z in (0, 2.27))
    x, y0, y1 = a.x * im.width, (1 - b.y) * im.height, (1 - a.y) * im.height
    print('height px', y1 - y0)
    q = 45
    cy = (y0 + y1) / 2
    z = im.crop((int(x - q), int(cy - q), int(x + q), int(cy + q))).resize((540, 540), Image.NEAREST)
    s = Image.new('RGB', (960 + 540, 540))
    s.paste(im.resize((960, 540)), (0, 0))
    s.paste(z, (960, 0))
    s.save(os.path.join(PRE, 'v2_peeky_silhouette.png'))
    os.remove(os.path.join(PRE, 'sil_raw.png'))


def look():
    """working picture: head and shoulders by day"""
    ob, obs = load('clean96' in sys.argv)
    pose(ob, 'idle_sway', 0)
    kv = dict(a.split('=') for a in sys.argv if '=' in a)
    shape(obs, **{k: float(v) for k, v in kv.items() if k not in ('at', 'name')})
    if 'inner' in sys.argv:
        obs['Peeky_Inner'].hide_render = False
    bpy.context.view_layer.update()
    c = HEADC + A_(0, 0, -.10)
    if 'nofur' not in sys.argv:
        fur(obs['Peeky_Fur'], CNT(700000), 'clean96' in sys.argv, box_=(c, .75), width=.00028)
    atrium()
    light('AREA', (-2.4, -2.6, 3.4), c, 55, 1.2, (.90, .95, 1))
    if 'face' in sys.argv:
        c = HEADC + A_(0, -.15, -.01)
        camera(c + A_(float(kv.get('at', .30)), -1.05, -.02), c, 58)
    else:
        camera((.55, -2.35, 1.86), c, 52)
    shot(kv.get('name', 'look'), 32)


def main():
    a = sys.argv[1]
    if a == 'clean':
        return day(True)
    globals()[a]()


if __name__ == '__main__':
    main()
