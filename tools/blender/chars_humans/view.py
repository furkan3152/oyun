"""Review scenes in the mall (Cycles, 2 threads) and small helpers to look at raw meshes."""
import bpy, numpy as np, os, math
from mathutils import Vector, Matrix
from paths import *
TEX = REPO + '/game/Assets/Art/Textures/'
def reset(view='AgX'):
    bpy.ops.wm.read_factory_settings(use_empty=True); s = bpy.context.scene; s.render.engine = 'CYCLES'; c = s.cycles; c.device = 'CPU'; c.use_denoising = True; c.denoiser = 'OPENIMAGEDENOISE'; c.max_bounces = 6; c.diffuse_bounces = 3; c.glossy_bounces = 3; c.transmission_bounces = 4; c.transparent_max_bounces = 12
    c.use_adaptive_sampling = True; c.adaptive_threshold = .03; c.sample_clamp_indirect = 4; s.render.threads_mode = 'FIXED'; s.render.threads = 2; s.view_settings.view_transform = view; return s
def lin(c): c = np.asarray(c, float); return np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055) ** 2.4)
def srgb(c): c = np.clip(np.asarray(c, float), 0, None); return np.where(c <= .0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - .055)
def link(o): bpy.context.scene.collection.objects.link(o); return o
def light(kind, loc, target, energy, size=1, color=(1, 1, 1), size_y=None, spot=45, blend=.3):
    l = bpy.data.lights.new('l', kind); l.energy = energy; l.color = color
    if kind == 'AREA':
        l.size = size
        if size_y: l.shape = 'RECTANGLE'; l.size_y = size_y
    elif kind == 'SPOT': l.spot_size = math.radians(spot); l.spot_blend = blend; l.shadow_soft_size = size
    elif kind == 'POINT': l.shadow_soft_size = size
    o = link(bpy.data.objects.new('l', l)); o.location = loc; o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
def camera(loc, target, lens=50, roll=0, fstop=None):
    c = bpy.data.cameras.new('c'); c.lens = lens; c.clip_start = .02; o = link(bpy.data.objects.new('c', c)); o.location = loc; o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); bpy.context.scene.camera = o
    if fstop: c.dof.use_dof = True; c.dof.aperture_fstop = fstop; c.dof.focus_distance = (Vector(target) - Vector(loc)).length
    return o
def render(path, w=960, h=540, spp=48, exposure=0):
    s = bpy.context.scene; s.cycles.samples = spp; s.render.resolution_x = w; s.render.resolution_y = h; s.view_settings.exposure = exposure; s.render.image_settings.file_format = 'PNG'; s.render.filepath = path; bpy.ops.render.render(write_still=True)
def world(col=(.02, .025, .04), k=1):
    w = bpy.data.worlds.new('w'); bpy.context.scene.world = w; w.use_nodes = True; b = w.node_tree.nodes['Background']; b.inputs[0].default_value = (*col, 1); b.inputs[1].default_value = k
def flat(name, col, rough=.5, metal=0, emi=0, sss=0):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*lin(col), 1); b.inputs['Roughness'].default_value = rough; b.inputs['Metallic'].default_value = metal
    if emi: b.inputs['Emission Color'].default_value = (*lin(col), 1); b.inputs['Emission Strength'].default_value = emi
    if sss: b.inputs['Subsurface Weight'].default_value = sss; b.inputs['Subsurface Radius'].default_value = (.012, .005, .003); b.inputs['Subsurface Scale'].default_value = 1
    return m
def tiled(name, tex, size=1.0, tint=(1, 1, 1), rough=None):
    "a surface of the building: the environment team's own tiling texture"
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']; N = nt.nodes.new; L = nt.links.new; g = N('ShaderNodeNewGeometry'); mp = N('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (1 / size,) * 3; L(g.outputs['Position'], mp.inputs[0])
    def t(s, cs):
        i = N('ShaderNodeTexImage'); i.image = bpy.data.images.load(TEX + tex + s, check_existing=True); i.image.colorspace_settings.name = cs; i.projection = 'BOX'; i.projection_blend = .1; L(mp.outputs[0], i.inputs[0]); return i
    a = t('_a.jpg', 'sRGB'); mx = N('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1; L(a.outputs[0], mx.inputs[6]); mx.inputs[7].default_value = (*lin(tint), 1); L(mx.outputs[2], b.inputs['Base Color'])
    if rough is None and os.path.exists(TEX + tex + '_m.png'):
        q = t('_m.png', 'Non-Color'); r = N('ShaderNodeMath'); r.operation = 'SUBTRACT'; r.inputs[0].default_value = 1; L(q.outputs[1], r.inputs[1]); L(r.outputs[0], b.inputs['Roughness'])
    else: b.inputs['Roughness'].default_value = rough or .5
    return m
def mesh(name, v, f, uv=None, mats=(), mi=None, smooth=True, nrm=None):
    me = bpy.data.meshes.new(name); f = np.asarray(f)
    if f.shape[1] == 4 and (f[:, 3] < 0).any(): me.from_pydata(np.asarray(v).tolist(), [], [[int(a) for a in q if a >= 0] for q in f])
    else:
        n, k = f.shape; me.vertices.add(len(v)); me.vertices.foreach_set('co', np.asarray(v, 'f').ravel()); me.loops.add(n * k); me.loops.foreach_set('vertex_index', f.astype('i').ravel()); me.polygons.add(n); me.polygons.foreach_set('loop_start', np.arange(n, dtype='i') * k); me.update(calc_edges=True)
    if uv is not None: l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', np.asarray(uv, 'f').ravel())
    for m in mats: me.materials.append(m)
    if mi is not None: me.polygons.foreach_set('material_index', np.asarray(mi, 'i'))
    if smooth: me.shade_smooth()
    if nrm is not None: me.normals_split_custom_set_from_vertices(np.asarray(nrm, float).tolist())
    return link(bpy.data.objects.new(name, me))
def corridor(w=5.0, l=16, h=3.6, night=False, on=(1, 1, 1, 1), floor='smooth', k=1.0):
    "a plain stretch of the mall: terrazzo floor, painted wall with tiled dado, ceiling grid, troffer lights. +Y runs away from the camera"
    T = tiled; import glob
    fl = 'terrazzo' if os.path.exists(TEX + 'terrazzo_a.jpg') else 'checker'
    def box(c, s, m): bpy.ops.mesh.primitive_cube_add(size=1, location=c); o = bpy.context.object; o.scale = s; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); o.data.materials.append(m); return o
    F, W, C, D = T('floor', fl, 1.2), T('wall', 'plaster', 2.0, (.86, .80, .68)), T('ceil', 'ceiltile', 1.2), T('dado', 'lino', 1.0, (.42, .36, .30))
    y = l / 2 - 3; box((0, y, -.05), (w, l, .1), F); box((-w / 2 - .05, y, h / 2), (.1, l, h), W); box((w / 2 + .05, y, h / 2), (.1, l, h), W); box((0, y + l / 2, h / 2), (w, .1, h), W); box((0, y, h + .05), (w, l, .1), C)
    for s in (-1, 1): box((s * (w / 2 - .01), y, .075), (.04, l, .15), D); box((s * (w / 2 - .015), y, 1.0), (.05, l, .10), T('rail%d' % s, 'planks', .8, (.5, .42, .34)))
    e = flat('tube', (1, .95, .86), emi=(9 if not night else 0) * k); eo = flat('tube_off', (.55, .55, .52), .4)
    for i, q in enumerate(on):
        yy = -1 + i * 3.4; box((0, yy, h - .012), (1.2, .3, .03), e if q else eo)
        if q: light('AREA', (0, yy, h - .05), (0, yy, 0), 95 * k * q, 1.2, (1, .93, .82) if i % 2 else (.96, 1, .90), .3)
