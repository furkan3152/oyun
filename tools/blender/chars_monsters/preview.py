"""Preview helpers: load peeky_model.blend with the exported textures, grow preview fur on the evaluated (posed) mesh.
The fur follows the same vertex-colour contract as the Unity shell shader: length = R * maxLength."""
from ow import *

TEXP = os.path.join(OUT, 'Peeky')


def load_peeky(clean=False, rec=6.0, friendly=False):
    bpy.ops.wm.open_mainfile(filepath=TMP + '/peeky_model.blend')
    sfx = '_1996' if clean else ''
    bpy.data.materials['mat_peeky_fur'].name = 'old_fur'
    bpy.data.materials['mat_peeky_parts'].name = 'old_parts'
    mf = tex_material('mat_peeky_fur', TEXP + '/peeky_fur' + sfx, sheen=.25, spec=.2)
    mp = tex_material('mat_peeky_parts', TEXP + '/peeky_parts' + sfx)
    for m, tx in ((mf, 'peeky_fur'), (mp, 'peeky_parts')):
        for n in m.node_tree.nodes:
            if n.type == 'TEX_IMAGE' and '_normal' in n.image.filepath:
                n.image = bpy.data.images.load(f'{TEXP}/{tx}_normal.png', check_existing=True)
                n.image.colorspace_settings.name = 'Non-Color'
    e = bpy.data.materials['emi_rec'].node_tree.nodes['Principled BSDF']
    e.inputs['Emission Strength'].default_value = rec
    e.inputs['Emission Color'].default_value = (1, .012, .008, 1)
    e.inputs['Base Color'].default_value = (.12, 0, 0, 1)
    obs = {o.name: o for o in bpy.data.objects if o.type == 'MESH'}
    for o in obs.values():
        for i, m in enumerate(o.data.materials):
            if m.name == 'old_fur':
                o.data.materials[i] = mf
            elif m.name == 'old_parts':
                o.data.materials[i] = mp
    obs['Peeky_Mouth'].hide_render = friendly
    obs['Peeky_SmilePanel'].hide_render = not friendly
    return bpy.data.objects['Peeky'], obs


def set_shape(obs, **k):
    for o in obs.values():
        if o.data.shape_keys:
            for n, v in k.items():
                if n in o.data.shape_keys.key_blocks:
                    o.data.shape_keys.key_blocks[n].value = v


def fur_material(rough=.55):
    m = bpy.data.materials.new('hair')
    m.use_nodes = True
    nt = m.node_tree
    b = nt.nodes['Principled BSDF']
    a = nt.nodes.new('ShaderNodeAttribute')
    a.attribute_name = 'col'
    hi = nt.nodes.new('ShaderNodeHairInfo')
    ramp = nt.nodes.new('ShaderNodeMapRange')
    ramp.inputs['To Min'].default_value = .42       # darker roots = shell-fur style occlusion
    ramp.inputs['To Max'].default_value = 1.10
    nt.links.new(hi.outputs['Intercept'], ramp.inputs['Value'])
    mx = nt.nodes.new('ShaderNodeVectorMath')
    mx.operation = 'SCALE'
    nt.links.new(a.outputs['Color'], mx.inputs[0])
    nt.links.new(ramp.outputs[0], mx.inputs['Scale'])
    nt.links.new(mx.outputs[0], b.inputs['Base Color'])
    b.inputs['Roughness'].default_value = rough
    b.inputs['Specular IOR Level'].default_value = .25
    return m


def grow_fur(ob, count=260000, length=.030, tex=None, seed=1, width=.00085, clump=.55, droop=.55):
    """hair_curves object on the evaluated mesh"""
    dg = bpy.context.evaluated_depsgraph_get()
    ev = ob.evaluated_get(dg)
    me = ev.to_mesh()
    tl, tv, tp = tri_data(me)
    P = np.zeros(len(me.vertices) * 3, F)
    me.vertices.foreach_get('co', P)
    P = P.reshape(-1, 3)
    N = vnormals(me).copy()
    uv = get_uv(ob.data)
    ca = ob.data.color_attributes['Col']
    c = np.zeros(len(ob.data.loops) * 4, F)
    ca.data.foreach_get('color_srgb', c)
    R = c.reshape(-1, 4)[:, 0]
    rng = np.random.default_rng(seed)
    ar = np.linalg.norm(np.cross(P[tv[:, 1]] - P[tv[:, 0]], P[tv[:, 2]] - P[tv[:, 0]]), axis=1)
    t = rng.choice(len(tl), count, p=ar / ar.sum())
    u, v = rng.random(count), rng.random(count)
    f = u + v > 1
    u[f], v[f] = 1 - u[f], 1 - v[f]
    w = np.stack([1 - u - v, u, v], 1).astype(F)
    ip = lambda A, ix: (A[ix[t]] * w[..., None]).sum(1) if A.ndim == 2 else (A[ix[t]] * w).sum(1)
    p, n, q, r = ip(P, tv), ip(N, tv), ip(uv, tl), ip(R, tl)
    n /= np.linalg.norm(n, axis=1, keepdims=True)
    L = length * r * rng.uniform(.65, 1.1, count)
    k = L > .0025
    p, n, q, L = p[k], n[k], q[k], L[k]
    m = len(p)
    ns = Noise(5)
    j = np.stack([ns(p, 34), ns(p, 34, 31.7), ns(p, 34, 77.1)], 1) + .5 * np.stack([ns(p, 90), ns(p, 90, 11.7), ns(p, 90, 47.1)], 1)
    fine = rng.normal(0, .16, (m, 3))
    g = np.array([0, 0, -1.0]) - (-n[:, 2:3]) * n
    d1 = n + .45 * clump * j + fine + droop * .35 * g
    d2 = n * .55 + 1.0 * clump * j + fine * 1.4 + droop * 1.1 * g
    d1 /= np.linalg.norm(d1, axis=1, keepdims=True)
    d2 /= np.linalg.norm(d2, axis=1, keepdims=True)
    K = np.stack([p - n * .001, p + d1 * (L * .36)[:, None], p + (d1 * .36 + (d1 + d2) * .5 * .34) * L[:, None],
                  p + (d1 * .36 + (d1 + d2) * .5 * .34 + d2 * .30) * L[:, None]], 1)
    hc = bpy.data.hair_curves.new('fur')
    hc.add_curves([4] * m)
    hc.attributes['position'].data.foreach_set('vector', K.astype(F).ravel())
    ra = hc.attributes.get('radius') or hc.attributes.new('radius', 'FLOAT', 'POINT')
    ra.data.foreach_set('value', np.tile(np.array([1.0, .95, .72, .25], F) * width, m))
    from PIL import Image
    im = np.asarray(Image.open(tex).convert('RGB'), F)[::-1] / 255
    col = lin(sample(im, q[:, 0], q[:, 1])) * rng.uniform(.80, 1.18, (m, 1)).astype(F)
    a = hc.attributes.new('col', 'FLOAT_COLOR', 'CURVE')
    a.data.foreach_set('color', np.concatenate([col, np.ones((m, 1), F)], 1).astype(F).ravel())
    ob_ = bpy.data.objects.new('fur_preview', hc)
    bpy.context.scene.collection.objects.link(ob_)
    hc.materials.append(fur_material())
    ob_.matrix_world = ob.matrix_world
    ev.to_mesh_clear()
    return ob_


def corridor(length=22, w=3.4, h=3.2, floor=(.16, .17, .17)):
    """simple dark service corridor set"""
    sc = bpy.context.scene

    def box(c, s, m):
        p = boxsphere(1, 'x')
        me = bpy.data.meshes.new('b')
        me.from_pydata((p.P * np.array(s) / 2 + np.array(c)).tolist(), [], p.F)
        me.materials.append(m)
        o = bpy.data.objects.new('b', me)
        sc.collection.objects.link(o)
        b = o.modifiers.new('b', 'BEVEL')
        b.width = .012
        b.segments = 2
        return o
    mf = flat_material('floor', floor, .22)
    nt = mf.node_tree
    n = nt.nodes.new('ShaderNodeTexNoise')
    n.inputs['Scale'].default_value = 1.7
    n.inputs['Detail'].default_value = 6
    mr = nt.nodes.new('ShaderNodeMapRange')
    mr.inputs['From Min'].default_value = .35
    mr.inputs['From Max'].default_value = .65
    mr.inputs['To Min'].default_value = .08
    mr.inputs['To Max'].default_value = .55
    tc = nt.nodes.new('ShaderNodeTexCoord')
    nt.links.new(tc.outputs['Object'], n.inputs['Vector'])
    nt.links.new(n.outputs[0], mr.inputs[0])
    nt.links.new(mr.outputs[0], nt.nodes['Principled BSDF'].inputs['Roughness'])
    mw = flat_material('wall', (.30, .37, .36), .55)
    mw2 = flat_material('wall2', (.42, .16, .10), .5)
    mc = flat_material('ceil', (.20, .20, .20), .9)
    md = flat_material('door', (.12, .16, .19), .35, .3)
    box((0, 0, -.05), (w, length, .1), mf)
    box((0, 0, h + .05), (w, length, .1), mc)
    for sx in (-1, 1):
        box((sx * (w / 2 + .05), 0, h / 2), (.1, length, h), mw)
        box((sx * (w / 2 - .005), 0, .62), (.02, length, .14), mw2)
        box((sx * (w / 2 - .01), 0, .07), (.03, length, .14), md)
        for y in np.arange(-length / 2 + 2, length / 2, 4.4):
            box((sx * (w / 2 - .01), y + (1.2 if sx > 0 else 0), 1.08), (.05, 1.06, 2.16), md)
            box((sx * (w / 2 - .045), y + (1.2 if sx > 0 else 0) + .38, 1.02), (.05, .12, .03), flat_material('k', (.6, .6, .6), .25, 1))
    for y in np.arange(-length / 2 + 1.1, length / 2, 2.2):
        box((0, y, h - .08), (w, .10, .14), mc)
    for x in (-.9, -.7):
        p = sweep([(x, -length / 2, h - .22), (x, length / 2, h - .22)], .05, 10, 'x')
        me = bpy.data.meshes.new('pipe')
        me.from_pydata(p.P.tolist(), [], p.F)
        me.materials.append(md)
        o = bpy.data.objects.new('pipe', me)
        sc.collection.objects.link(o)
    box((0, length / 2, h / 2), (w, .1, h), mc)
    return box


def fog(density=.02, size=(3.3, 22, 3.2), col=(.8, .9, 1)):
    p = boxsphere(1, 'x')
    me = bpy.data.meshes.new('fog')
    me.from_pydata((p.P * np.array(size) / 2 + np.array([0, 0, size[2] / 2])).tolist(), [], p.F)
    o = bpy.data.objects.new('fog', me)
    bpy.context.scene.collection.objects.link(o)
    m = bpy.data.materials.new('fog')
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    v = nt.nodes.new('ShaderNodeVolumeScatter')
    v.inputs['Density'].default_value = density
    v.inputs['Color'].default_value = (*col, 1)
    ou = nt.nodes.new('ShaderNodeOutputMaterial')
    nt.links.new(v.outputs[0], ou.inputs['Volume'])
    me.materials.append(m)
    bpy.context.scene.cycles.volume_bounces = 0
    return o
