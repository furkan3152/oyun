"""Geo -> Blender objects, materials, FBX export."""
import os, json, math
import numpy as np, bpy
from .mats import M, tile, ALIAS
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..')); ART = ROOT + '/game/Assets/Art'; TEX = ART + '/Textures'
def lin(h): h = h.lstrip('#'); return tuple(((c / 12.92) if c <= .04045 else ((c + .055) / 1.055) ** 2.4) for c in (int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)))
def reset(): bpy.ops.wm.read_factory_settings(use_empty=True)
def texfile(d, kind):
    s = d.get({'a': 'set', 'n': 'nset', 'm': 'mset'}[kind]) or d['set']
    if kind == 'm' and not d.get('mset') and d.get('nset'): s = d['nset']
    p = f"{TEX}/{s}_{kind}." + ('png' if kind == 'm' else 'jpg'); return p if os.path.exists(p) else None
def img(p, data=False):
    i = bpy.data.images.load(p, check_existing=True)
    if data: i.colorspace_settings.name = 'Non-Color'
    return i
def material(name):
    if name in bpy.data.materials: return bpy.data.materials[name]
    d = M[name]; m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N, L = nt.nodes, nt.links; b = next(n for n in N if n.type == 'BSDF_PRINCIPLED'); out = next(n for n in N if n.type == 'OUTPUT_MATERIAL')
    c = lin(d['col']); m.diffuse_color = (*c, 1); b.inputs['Metallic'].default_value = d['metal']
    a = texfile(d, 'a'); uv = N.new('ShaderNodeUVMap'); uv.uv_map = 'UVMap'
    def tx(p, data): t = N.new('ShaderNodeTexImage'); t.image = img(p, data); L.new(uv.outputs[0], t.inputs[0]); return t
    mix = N.new('ShaderNodeMix'); mix.data_type = 'RGBA'; mix.blend_type = 'MULTIPLY'; mix.inputs[0].default_value = 1; mix.inputs[7].default_value = (*c, 1); mix.name = 'ALB'
    mix.inputs[6].default_value = (.86, .86, .86, 1)
    if a: L.new(tx(a, False).outputs[0], mix.inputs[6])
    L.new(mix.outputs[2], b.inputs['Base Color'])
    p = texfile(d, 'm')
    if p:
        t = tx(p, True); t.image.alpha_mode = 'CHANNEL_PACKED'; q = N.new('ShaderNodeMath'); q.operation = 'MULTIPLY_ADD'; q.inputs[1].default_value = -d['smooth']; q.inputs[2].default_value = 1; q.use_clamp = True; L.new(t.outputs[1], q.inputs[0]); L.new(q.outputs[0], b.inputs['Roughness'])
    p = texfile(d, 'n')
    if p: t = tx(p, True); q = N.new('ShaderNodeNormalMap'); q.uv_map = 'UVMap'; q.inputs[0].default_value = d['nstr']; L.new(t.outputs[0], q.inputs[1]); L.new(q.outputs[0], b.inputs['Normal'])
    if d['emi']:
        b.inputs['Emission Color'].default_value = (*lin(d['emi']), 1); b.inputs['Emission Strength'].default_value = d['estr']; m['estr'] = d['estr']; m['layer'] = d['layer']; m['light'] = d.get('light', True)
        if d.get('etex'): L.new(tx(f"{TEX}/{d['etex']}_a.jpg", False).outputs[0], b.inputs['Emission Color'])
    return m
B = lambda p: np.stack([p[..., 0], -p[..., 2], p[..., 1]], -1)   # layout -> blender
CELL, FRAME, REACH = 13., 9999999, 2.4   # metres of one part of a large room, as World/Merged.cs counts them; what runs along a whole wall; how far a part may stick out
def cells_of(t, rect):
    """which part of a large room a triangle belongs to: the room in equal fields of about CELL metres, column * 1000 + row. Skirtings, coves and long walls that reach far beyond their field share the part FRAME, which the game always draws, so no triangle is cut and no light map moves"""
    x0, z0, x1, z1 = rect; nx, nz = max(1, round((x1 - x0) / CELL)), max(1, round((z1 - z0) / CELL)); c = t.mean(1)
    def field(v, a, b, n): i = np.floor((v - a) / (b - a) * n); return np.where((v > a - 3) & (v < b + 3), np.clip(i, 0, n - 1), np.where(v < a, i - 1, i + 1)).astype(int)
    i, k = field(c[:, 0], x0, x1, nx), field(c[:, 2], z0, z1, nz); out = np.zeros(len(t), bool); inside = (i >= 0) & (i < nx) & (k >= 0) & (k < nz)
    for v, a, w, j in ((t[..., 0], x0, (x1 - x0) / nx, i), (t[..., 2], z0, (z1 - z0) / nz, k)): out |= (v.min(1) < a + j * w - REACH) | (v.max(1) > a + (j + 1) * w + REACH)
    return np.where(out & inside, FRAME, np.where(inside, (i + 1) * 1000 + k + 1, 500000 + np.sign(i - nx // 2) * 1000 + np.sign(k)))
def parts_of(objs):
    """box of every part in layout space and its triangles, for the manifest"""
    r = {}
    for o in objs:
        if o.type != 'MESH': continue
        v = np.empty(len(o.data.vertices) * 3, np.float32); o.data.vertices.foreach_get('co', v); v = v.reshape(-1, 3); v = np.stack([v[:, 0], v[:, 2], -v[:, 1]], 1); r[o.name] = dict(min=[round(float(x), 2) for x in v.min(0)], max=[round(float(x), 2) for x in v.max(0)], tris=len(o.data.polygons), always=o.name.endswith('_frame'))
    return r
def to_objects(a, name, mats, chunk=None, named={}):
    """a = packed arrays. chunk = the rect of a large room -> several objects sharing one lightmap"""
    t = a['t']; cells = np.zeros(len(t), int) if not chunk else cells_of(t, chunk)
    objs = []; nm_ = {v[0]: (k, v[1], v[2]) for k, v in named.items()}; cells = np.where(a['o'] > 0, 10 ** 8 + a['o'], cells)
    for i, c in enumerate(np.unique(cells)):
        f = np.where(cells == c)[0]; own = nm_.get(c - 10 ** 8) if c > 10 ** 7 else None; T = B(t[f]).astype(np.float32); NR = B(a['n'][f])
        if own:
            R = np.array([[math.cos(math.radians(own[2])), -math.sin(math.radians(own[2])), 0], [math.sin(math.radians(own[2])), math.cos(math.radians(own[2])), 0], [0, 0, 1]]); T = ((T - B(np.array(own[1]))) @ R).astype(np.float32); NR = NR @ R
        k = np.concatenate([np.round(T.reshape(-1, 3) * 5000).astype(np.int64), (np.repeat(a['p'][f], 3) if a['p'].ndim == 1 else a['p'][f].reshape(-1))[:, None]], 1)
        _, ix, inv = np.unique(k, axis=0, return_index=True, return_inverse=True); V = T.reshape(-1, 3)[ix]; inv = inv.reshape(-1, 3)
        ok = (inv[:, 0] != inv[:, 1]) & (inv[:, 1] != inv[:, 2]) & (inv[:, 0] != inv[:, 2]); f = f[ok]; inv = inv[ok]; NR = NR[ok]
        me = bpy.data.meshes.new(own[0] if own else name if not chunk else f'{name}_frame' if c == FRAME else f'{name}_{i}'); me.vertices.add(len(V)); me.vertices.foreach_set('co', V.ravel()); nf = len(f)
        me.loops.add(nf * 3); me.loops.foreach_set('vertex_index', inv.ravel().astype(np.int32)); me.polygons.add(nf); me.polygons.foreach_set('loop_start', np.arange(0, nf * 3, 3, dtype=np.int32))
        used = np.unique(a['m'][f]); remap = np.zeros(len(mats), np.int32); remap[used] = np.arange(len(used))
        for u in used: me.materials.append(material(ALIAS.get(mats[u], mats[u])))
        me.polygons.foreach_set('material_index', remap[a['m'][f]]); me.polygons.foreach_set('use_smooth', np.ones(nf, bool))
        for nm, k2 in (('UVMap', 'u'), ('Lightmap', 'u2')):
            l = me.uv_layers.new(name=nm); l.data.foreach_set('uv', a[k2][f].astype(np.float32).ravel())
        me.update(calc_edges=True); me.normals_split_custom_set(NR.reshape(-1, 3).astype(np.float32).tolist())
        o = bpy.data.objects.new(me.name, me); bpy.context.scene.collection.objects.link(o); objs.append(o)
        if own: o.location = B(np.array(own[1])).tolist(); o.rotation_euler = (0, 0, math.radians(own[2]))
    for k, (_, p, y) in named.items():
        if not any(o.name == k for o in objs): o = bpy.data.objects.new(k, None); o.location = B(np.array(p)).tolist(); o.rotation_euler = (0, 0, math.radians(y)); bpy.context.scene.collection.objects.link(o); objs.append(o)
    return objs
def export_fbx(objs, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    for o in bpy.context.scene.objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'MESH', 'EMPTY'}, axis_forward='Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', use_mesh_modifiers=False, bake_anim=False, add_leaf_bones=False, path_mode='STRIP', use_custom_props=False, colors_type='LINEAR')
def lamp(l, i, coll):
    from mathutils import Vector, Matrix
    p = Vector((l['pos'][0], -l['pos'][2], l['pos'][1])); d = Vector((l['d'][0], -l['d'][2], l['d'][1])).normalized(); k = l['kind']
    D = bpy.data.lights.new(f"{l['layer']}_{i}", {'area': 'AREA', 'disk': 'AREA', 'spot': 'SPOT', 'point': 'POINT', 'sun': 'SUN'}[k]); D.color = lin(l['color']); D.energy = l['power']
    if k == 'area': D.shape = 'RECTANGLE'; D.size, D.size_y = l['size']; D.spread = math.radians(l['spread'])
    elif k == 'disk': D.shape = 'DISK'; D.size = l['size'][0]; D.spread = math.radians(l['spread'])
    elif k == 'spot': D.spot_size = math.radians(l['angle']); D.spot_blend = l['blend']; D.shadow_soft_size = l['size'][0]
    elif k == 'point': D.shadow_soft_size = l['size'][0]
    elif k == 'sun': D.angle = math.radians(l['size'][0])
    o = bpy.data.objects.new(D.name, D); z = -d; u = Vector((l['u'][0], -l['u'][2], l['u'][1])); u = (u - z * u.dot(z)); u = u.normalized() if u.length > 1e-3 else z.orthogonal().normalized()
    o.matrix_world = Matrix((u, z.cross(u), z)).transposed().to_4x4(); o.matrix_world.translation = p; o['layer'] = l['layer']; coll.objects.link(o); return o
