"""Look at an exported character: python review.py Danny:shot:dir ... reads the FBX, json and textures back, poses it and renders it in the mall."""
import bpy, sys, os, json, math, numpy as np, view
from mathutils import Matrix, Vector
from paths import *
def nodes(m, d, spec, sss=0.):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N, L = nt.nodes.new, nt.links.new; o = N('ShaderNodeOutputMaterial'); b = N('ShaderNodeBsdfPrincipled'); L(b.outputs[0], o.inputs[0])
    def t(k, cs): i = N('ShaderNodeTexImage'); i.image = bpy.data.images.load(d + '/' + spec[k], check_existing=True); i.image.colorspace_settings.name = cs; return i
    a, n, q = t('BC', 'sRGB'), t('N', 'Non-Color'), t('MOS', 'Non-Color'); L(a.outputs[0], b.inputs['Base Color']); nm = N('ShaderNodeNormalMap'); L(n.outputs[0], nm.inputs[1]); L(nm.outputs[0], b.inputs['Normal']); s = N('ShaderNodeSeparateColor'); L(q.outputs[0], s.inputs[0]); L(s.outputs[0], b.inputs['Metallic']); r = N('ShaderNodeMath'); r.operation = 'SUBTRACT'; r.inputs[0].default_value = 1; L(q.outputs[1], r.inputs[1]); L(r.outputs[0], b.inputs['Roughness'])
    if sss: b.inputs['Subsurface Weight'].default_value = sss; b.inputs['Subsurface Radius'].default_value = (.010, .0036, .002); b.inputs['Subsurface Scale'].default_value = 1
    if spec.get('cutout'): L(a.outputs[1], b.inputs['Alpha'])
def load(name, base=OUT):
    d = f'{base}/{name}'; j = json.load(open(f'{d}/{name}.json')); old = set(bpy.data.objects); mo = set(bpy.data.materials); bpy.ops.import_scene.fbx(filepath=f'{d}/{name}.fbx'); new = [o for o in bpy.data.objects if o not in old]; arm = next(o for o in new if o.type == 'ARMATURE')
    for m in set(bpy.data.materials) - mo: k = m.name.split('.')[0]; nodes(m, d, j['materials'][k], .16 if k == 'skin' else 0) if k in j['materials'] else None
    return arm, [o for o in new if o.type == 'MESH']
def turn(arm, bone, R):
    "rotate a bone by a world-space rotation about its head"
    bpy.context.view_layer.update(); p = arm.pose.bones[bone]; W = arm.matrix_world @ p.matrix; h = W.translation.copy(); W2 = Matrix.Translation(h) @ R.to_4x4() @ Matrix.Translation(-h) @ W; p.matrix = arm.matrix_world.inverted() @ W2; bpy.context.view_layer.update()
def rot(ax, deg): return Matrix.Rotation(math.radians(deg), 3, ax)
def rest(arm, down=74, bend=14, curl=16):
    "arms hang, elbows and fingers a little bent"
    for S, s in (('Left', 1), ('Right', -1)):
        turn(arm, S + 'Shoulder', rot('Y', s * 4)); turn(arm, S + 'UpperArm', rot('X', -6) @ rot('Y', s * down)); turn(arm, S + 'LowerArm', rot('X', -bend)); turn(arm, S + 'Hand', rot('Z', -s * 0) @ rot('X', -4))
        for f, k in (('Index', .8), ('Middle', 1), ('Ring', 1.2)):
            for j in ('Proximal', 'Intermediate', 'Distal'):
                b = arm.pose.bones[S + f + j]; W = arm.matrix_world @ b.matrix; d = (W.to_3x3() @ Vector((0, 1, 0))).normalized(); turn(arm, S + f + j, Matrix.Rotation(math.radians(curl * k) * s, 3, 'Y') if False else Matrix.Rotation(math.radians(curl * k), 3, d.cross(Vector((-s, 0, 0))).normalized()))
def key(objs, **k):
    for o in objs:
        if o.data.shape_keys:
            for n, v in k.items():
                if n in o.data.shape_keys.key_blocks: o.data.shape_keys.key_blocks[n].slider_max = 1.5; o.data.shape_keys.key_blocks[n].value = v
def headpos(arm): return (arm.matrix_world @ arm.pose.bones['Head'].matrix).translation
if __name__ == '__main__':
    name, shot, base = (sys.argv[1].split(':') + ['full', OUT])[:3] if sys.argv[1].count(':') < 2 else sys.argv[1].split(':'); view.reset(); view.world((.55, .62, .75), .06); view.corridor(); arm, objs = load(name, base or OUT); rest(arm); h = headpos(arm)
    kv = dict(a.split('=') for a in sys.argv[2:] if '=' in a); key(objs, **{k: float(v) for k, v in kv.items() if k not in ('yaw', 'spp', 'w', 'h', 'out', 'q')}); arm.rotation_euler.z += math.radians(float(kv.get('yaw', 18))); bpy.context.view_layer.update()
    if shot == 'face': view.light('AREA', (-1.1, -1.5, h.z + .75), (0, 0, h.z + .08), 16, .7, (1, .90, .78)); view.light('AREA', (1.3, .5, h.z + .5), (0, 0, h.z + .05), 9, .5, (.72, .84, 1)); view.camera((0.12, -1.02, h.z + .13), (0, 0, h.z + .085), 85, fstop=9)
    elif shot == 'bust': view.light('AREA', (-1.4, -2, h.z + .8), (0, 0, h.z), 40, 1, (1, .90, .78)); view.camera((0.1, -2.1, h.z + .05), (0, 0, h.z - .16), 70)
    elif shot == 'back': view.light('AREA', (1.4, 2.4, 2.4), (0, 0, 1.2), 70, 1.2, (1, .92, .82)); arm.rotation_euler.z += math.pi; view.camera((0.1, -3.3, 1.3), (0, 0, .92), 50)
    elif shot == 'hand': p = (arm.matrix_world @ arm.pose.bones['LeftHand'].matrix).translation; view.light('AREA', (p.x + .5, -1.5, p.z + .8), p, 20, .6); view.camera((p.x + .35, p.y - .75, p.z + .1), (p.x, p.y, p.z - .06), 70)
    else: view.light('AREA', (-1.6, -2.6, 2.6), (0, 0, 1.0), 80, 1.4, (1, .92, .82)); view.camera((0.1, -3.6, 1.25), (0, 0, .90), 50)
    q = kv.get('q', '1') == '1'; c = bpy.context.scene.cycles
    if q: c.max_bounces = 3; c.diffuse_bounces = 2; c.glossy_bounces = 1; c.adaptive_threshold = .1
    view.render(kv.get('out', f'{SHOT}/{name}_{shot}.png'), int(kv.get('w', 460)), int(kv.get('h', 500)), int(kv.get('spp', 10)))
