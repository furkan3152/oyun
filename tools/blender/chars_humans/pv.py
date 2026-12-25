"""Preview scene helpers (Cycles CPU, 2 threads)."""
import bpy, numpy as np, os
SCR = '/tmp/claude-0/s/282951432626/scratchpad/chars_humans/'; PRE = '/tmp/claude-0/s/282951432626/scratchpad/previews/'
os.makedirs(PRE, exist_ok=True)
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene; s.render.engine = 'CYCLES'; c = s.cycles; c.device = 'CPU'; c.use_denoising = True; c.denoiser = 'OPENIMAGEDENOISE'
    c.max_bounces = 5; c.diffuse_bounces = 3; c.glossy_bounces = 2; c.use_adaptive_sampling = True
    s.render.threads_mode = 'FIXED'; s.render.threads = 2; s.view_settings.view_transform = "Khronos PBR Neutral"
    return s
def light(kind, loc, target, energy, size=1, color=(1, 1, 1)):
    from mathutils import Vector
    l = bpy.data.lights.new('l', kind); l.energy = energy; l.color = color
    if kind == 'AREA': l.size = size
    o = bpy.data.objects.new('l', l); bpy.context.scene.collection.objects.link(o); o.location = loc
    o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
def studio(center=(0, 0, 1), k=1.0, bg=(.30, .30, .34), floor=True, fcol=(.42, .40, .42)):
    c = np.array(center); s = bpy.context.scene
    w = bpy.data.worlds.new('w'); s.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (*bg, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .55
    light('AREA', c + (-1.6, -2.2, 1.5), c, 70 * k, 1.2, (1, .93, .84)); light('AREA', c + (2.2, -1.2, .4), c, 20 * k, 1.8, (.72, .82, 1)); light('AREA', c + (.9, 2.2, 1.5), c, 80 * k, .8, (1, .82, .62)); light('AREA', c + (-1.7, 1.6, 1.0), c, 36 * k, .8, (.55, .75, 1))
    if floor:
        bpy.ops.mesh.primitive_plane_add(size=60, location=(0, 0, 0)); o = bpy.context.object; o.data.materials.append(flat('floor', fcol, .55))
def flat(name, col, rough=.5, metal=0, emi=0):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*col, 1); b.inputs['Roughness'].default_value = rough; b.inputs['Metallic'].default_value = metal
    if emi: b.inputs['Emission Color'].default_value = (*col, 1); b.inputs['Emission Strength'].default_value = emi
    return m
def vcol_mat(name='v', rough=.45, coat=0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']
    a = nt.nodes.new('ShaderNodeVertexColor'); a.layer_name = 'Col'; nt.links.new(a.outputs[0], b.inputs['Base Color']); b.inputs['Roughness'].default_value = rough; b.inputs['Coat Weight'].default_value = coat
    return m
def quick(name, v, q, col, rough=.45):
    me = bpy.data.meshes.new(name); me.from_pydata(v.tolist(), [], q.tolist()); me.shade_smooth()
    a = me.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT'); lin = np.where(col <= .04045, col / 12.92, ((col + .055) / 1.055) ** 2.4)
    a.data.foreach_set('color', np.concatenate([lin, np.ones((len(v), 1))], 1).astype('f').ravel()); me.materials.append(vcol_mat(name, rough))
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def camera(loc, target, lens=50):
    from mathutils import Vector
    c = bpy.data.cameras.new('c'); c.lens = lens; o = bpy.data.objects.new('c', c); bpy.context.scene.collection.objects.link(o); o.location = loc
    o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); bpy.context.scene.camera = o; return o
def render(path, w=960, h=540, spp=32):
    s = bpy.context.scene; s.cycles.samples = spp; s.render.resolution_x = w; s.render.resolution_y = h; s.render.resolution_percentage = 100
    s.render.image_settings.file_format = 'PNG'; s.render.filepath = path; bpy.ops.render.render(write_still=True)
