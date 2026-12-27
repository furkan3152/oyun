"""The game's own Danny for still pictures: load the FBX with the materials its json names, set the face, turn the limbs."""
import bpy, json, math, os
from mathutils import Vector, Matrix
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art')
def _material(name, t, d):
    """one material of Danny.json: picture, normals, and metal / occlusion / smoothness packed as in the game"""
    n = bpy.data.materials.get('D' + name)
    if n: return n
    n = bpy.data.materials.new('D' + name); n.use_nodes = True; g = n.node_tree; b = g.nodes['Principled BSDF']; hair = name == 'hair'
    def tex(k, data):
        i = g.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(f'{d}/{t[k]}', check_existing=True); i.image.colorspace_settings.name = 'Non-Color' if data else 'sRGB'; i.image.alpha_mode = 'CHANNEL_PACKED' if data else 'STRAIGHT'; return i
    a = tex('BC', False); g.links.new(a.outputs['Color'], b.inputs['Base Color'])
    if t.get('cutout'): g.links.new(a.outputs['Alpha'], b.inputs['Alpha'])
    k = g.nodes.new('ShaderNodeNormalMap'); g.links.new(tex('N', True).outputs['Color'], k.inputs['Color']); g.links.new(k.outputs['Normal'], b.inputs['Normal'])
    if hair: b.inputs['Roughness'].default_value = .55; b.inputs['Specular IOR Level'].default_value = .25
    else: m = tex('MOS', True); q = g.nodes.new('ShaderNodeMath'); q.operation = 'SUBTRACT'; q.inputs[0].default_value = 1; g.links.new(m.outputs['Alpha'], q.inputs[1]); g.links.new(q.outputs[0], b.inputs['Roughness'])
    if name == 'skin': b.inputs['Subsurface Weight'].default_value = .12; b.inputs['Subsurface Scale'].default_value = .01; b.inputs['Subsurface Radius'].default_value = (1, .35, .2)
    return n
def load(keys, without=()):
    """keys: blend shapes by name. without: parts to leave at home ('Backpack', 'Headphones')"""
    before = set(bpy.data.objects); d = os.path.join(ART, 'Chars/Humans/Danny'); bpy.ops.import_scene.fbx(filepath=d + '/Danny.fbx'); new = [o for o in bpy.data.objects if o not in before]; rig = next(o for o in new if o.type == 'ARMATURE'); J = json.load(open(d + '/Danny.json'))['materials']
    for o in list(new):
        if o.type != 'MESH': continue
        if any(o.name.split('.')[0].endswith(w) for w in without): new.remove(o); bpy.data.objects.remove(o); continue
        for i, m in enumerate(o.data.materials): k = m.name.split('.')[0]; k = k if k in J else next((q for q in J if k.lower().startswith(q)), 'cloth'); o.data.materials[i] = _material(k, J[k], d)
        if o.data.shape_keys:
            for k in o.data.shape_keys.key_blocks[1:]: k.value = 0  # the importer leaves them all at 1
            for k, v in keys.items():
                if k in o.data.shape_keys.key_blocks: o.data.shape_keys.key_blocks[k].value = v
    bpy.context.view_layer.update(); return rig, new
def _move(rig, bone, make):
    b = rig.pose.bones[bone]; w = rig.matrix_world @ b.matrix; h = w.translation.copy(); b.matrix = rig.matrix_world.inverted() @ (Matrix.Translation(h) @ make(w) @ Matrix.Translation(-h) @ w); bpy.context.view_layer.update()
def aim(rig, bone, to): _move(rig, bone, lambda w: (w.to_3x3() @ Vector((0, 1, 0))).normalized().rotation_difference(Vector(to).normalized()).to_matrix().to_4x4())
def spin(rig, bone, axis, deg): _move(rig, bone, lambda w: Matrix.Rotation(math.radians(deg), 4, axis))
def hands(rig, curl=1.):
    """the hands of somebody who is not using them: thumbs to the front, fingers a little bent, the little one most"""
    for s, q in (('Left', 1), ('Right', -1)):
        palm = Vector((-q, .25, 0))
        for f, a in (('Index', 14), ('Middle', 20), ('Ring', 25), ('Little', 29), ('Thumb', 6)):
            for j in ('Proximal', 'Intermediate', 'Distal'):
                n = s + f + j
                if n in rig.pose.bones:
                    w = rig.matrix_world @ rig.pose.bones[n].matrix; d = (w.to_3x3() @ Vector((0, 1, 0))).normalized(); _move(rig, n, lambda w, ax=d.cross(palm).normalized(), a=a: Matrix.Rotation(math.radians(a * curl), 4, ax))
def stand(rig, curl=1.):
    """arms down, weight on the left leg, nothing symmetrical"""
    for s, q in (('Left', 1), ('Right', -1)): aim(rig, s + 'UpperArm', (q * .19, .05 - .03 * q, -1)); aim(rig, s + 'LowerArm', (q * .08, -.16 - .05 * q, -1)); spin(rig, s + 'LowerArm', 'Z', -8 * q); aim(rig, s + 'Hand', (q * .03, -.12, -1))
    hands(rig, curl)
