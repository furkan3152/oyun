"""The game's own Danny for still pictures: load the FBX, set the face, turn the arms."""
import bpy, math, os
from mathutils import Vector, Matrix
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art')
def load(keys):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(ART, 'Chars/Humans/Danny/Danny.fbx')); new = [o for o in bpy.data.objects if o not in before]; rig = next(o for o in new if o.type == 'ARMATURE'); d = os.path.join(ART, 'Chars/Humans/Danny')
    for o in new:
        if o.type != 'MESH': continue
        for i, m in enumerate(o.data.materials):
            kind = 'Body' if m.name.startswith('cloth') else 'Head'; n = bpy.data.materials.get('D' + m.name) or bpy.data.materials.new('D' + m.name); n.use_nodes = True; t = n.node_tree; b = t.nodes['Principled BSDF']
            if len(t.nodes) < 4:
                a = t.nodes.new('ShaderNodeTexImage'); a.image = bpy.data.images.load(f'{d}/T_Danny_{kind}_BC.png'); t.links.new(a.outputs['Color'], b.inputs['Base Color']); q = t.nodes.new('ShaderNodeTexImage'); q.image = bpy.data.images.load(f'{d}/T_Danny_{kind}_N.png'); q.image.colorspace_settings.name = 'Non-Color'; k = t.nodes.new('ShaderNodeNormalMap'); t.links.new(q.outputs['Color'], k.inputs['Color']); t.links.new(k.outputs['Normal'], b.inputs['Normal']); b.inputs['Roughness'].default_value = .55 if kind == 'Head' else .85
                if m.name.startswith('skin'): b.inputs['Subsurface Weight'].default_value = .12; b.inputs['Subsurface Scale'].default_value = .01
                if m.name.startswith('hair'): t.links.new(a.outputs['Alpha'], b.inputs['Alpha'])
            o.data.materials[i] = n
        if o.data.shape_keys:
            for k in o.data.shape_keys.key_blocks[1:]: k.value = 0  # the importer leaves them all at 1
            for k, v in keys.items(): o.data.shape_keys.key_blocks[k].value = v
    bpy.context.view_layer.update(); return rig, new
def _move(rig, bone, make):
    b = rig.pose.bones[bone]; w = rig.matrix_world @ b.matrix; h = w.translation.copy(); b.matrix = rig.matrix_world.inverted() @ (Matrix.Translation(h) @ make(w) @ Matrix.Translation(-h) @ w); bpy.context.view_layer.update()
def aim(rig, bone, to): _move(rig, bone, lambda w: (w.to_3x3() @ Vector((0, 1, 0))).normalized().rotation_difference(Vector(to).normalized()).to_matrix().to_4x4())
def spin(rig, bone, axis, deg): _move(rig, bone, lambda w: Matrix.Rotation(math.radians(deg), 4, axis))
