"""Renders previews from the EXPORTED FBX + textures (nothing from the generators)."""
import sys, os, json, glob; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np, pv
from mathutils import Matrix, Vector, Quaternion, Euler
OUT = '/home/user/oyun/game/Assets/Art/Chars/Humans'
def mat_nodes(m, d, info):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new; o = N('ShaderNodeOutputMaterial'); b = N('ShaderNodeBsdfPrincipled'); L(b.outputs[0], o.inputs[0])
    def tex(f, cs):
        t = N('ShaderNodeTexImage'); t.image = bpy.data.images.load(f'{d}/{f}', check_existing=True); t.image.colorspace_settings.name = cs; return t
    bc = tex(info['BC'], 'sRGB'); n = tex(info['N'], 'Non-Color'); mos = tex(info['MOS'], 'Non-Color'); mos.image.alpha_mode = 'CHANNEL_PACKED'
    col = bc.outputs[0]
    if info.get('tint'):
        x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; L(col, x.inputs[6]); x.inputs[7].default_value = (*[((v / 12.92) if v < .04 else ((v + .055) / 1.055) ** 2.4) for v in info['tint']], 1); col = x.outputs[2]
    L(col, b.inputs['Base Color']); s = N('ShaderNodeSeparateColor'); L(mos.outputs[0], s.inputs[0]); L(s.outputs[0], b.inputs['Metallic'])
    r = N('ShaderNodeMath'); r.operation = 'SUBTRACT'; r.inputs[0].default_value = 1; L(mos.outputs[1], r.inputs[1]); L(r.outputs[0], b.inputs['Roughness'])
    nm = N('ShaderNodeNormalMap'); nm.uv_map = 'UVMap'; L(n.outputs[0], nm.inputs['Color']); L(nm.outputs[0], b.inputs['Normal'])
def load(name, at=(0, 0, 0), yaw=0, shapes=None, folder=None):
    d = f'{OUT}/{folder or name}'; man = json.load(open(f'{d}/{name}.json')); before = set(bpy.data.objects); bm = set(bpy.data.materials)
    bpy.ops.import_scene.fbx(filepath=f'{d}/{name}.fbx', use_custom_normals=True, use_anim=False); new = [o for o in bpy.data.objects if o not in before]
    for m in [m for m in bpy.data.materials if m not in bm]:
        k = m.name.split('.')[0]; mat_nodes(m, d, man['materials'][k])
    arm = [o for o in new if o.type == 'ARMATURE'][0]; W = arm.matrix_world.copy(); arm.matrix_world = Matrix.Translation(at) @ Matrix.Rotation(np.radians(yaw), 4, 'Z') @ W
    set_shapes(new, shapes or {})
    return arm, new
def set_shapes(objs, sh):
    for o in objs:
        if o.type == 'MESH' and o.data.shape_keys:
            for k in o.data.shape_keys.key_blocks:
                if k.name != 'Basis': k.value = sh.get(k.name, 0)
def arms_down(arm, deg=76, yaw=0):
    Y = Matrix.Rotation(np.radians(yaw), 3, 'Z')
    "quick relaxed pose: rotates the upper arms in world space"
    for s, n in ((1, 'Left'), (-1, 'Right')):
        for b, R in ((n + 'UpperArm', Matrix.Rotation(np.radians(s * deg), 3, 'Y')), (n + 'LowerArm', Matrix.Rotation(np.radians(-s * 16), 3, 'Z'))):
            pb = arm.pose.bones[b]; A = (arm.matrix_world.to_3x3().normalized() @ pb.bone.matrix_local.to_3x3()); pb.rotation_mode = 'QUATERNION'; pb.rotation_quaternion = (A.inverted() @ Y @ R @ Y.inverted() @ A).to_quaternion()
def actions(path, names=None):
    "takes of an animation FBX as actions, by clip name"
    before = set(bpy.data.objects); ba = set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=path, use_anim=True); r = {}
    for a in bpy.data.actions:
        if a not in ba: r[a.name.split('|')[1] if '|' in a.name else a.name] = a
    return r, [o for o in bpy.data.objects if o not in before]
def play(arm, act, t):
    arm.animation_data_create(); arm.animation_data.action = act; arm.animation_data.action_slot = act.slots[0]; bpy.context.scene.frame_set(int(round(act.frame_range[0] + t * 30)))
def freeze(arm, act, t):
    "evaluate the action at t and keep the pose (so several characters can show different moments)"
    W = arm.matrix_world.copy(); play(arm, act, t); bpy.context.view_layer.update(); P = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}; arm.animation_data_clear(); arm.matrix_world = W
    for b in arm.pose.bones: b.matrix_basis = P[b.name]
def fp_sheet(out, shots, w=480, h=270, spp=20, fov=66):
    from PIL import Image
    pv.reset(); d = f'{OUT}/Danny_FP'; man = json.load(open(d + '/Danny_FP.json')); A_, new = actions(d + '/Danny_FP.fbx'); arm = [o for o in new if o.type == 'ARMATURE'][0]
    for m in bpy.data.materials:
        k = m.name.split('.')[0]
        if k in man['materials']: mat_nodes(m, d, man['materials'][k])
        elif k == 'phone_screen':
            m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; t = m.node_tree.nodes.new('ShaderNodeTexCoord'); g = m.node_tree.nodes.new('ShaderNodeTexGradient'); c = m.node_tree.nodes.new('ShaderNodeValToRGB'); mp = m.node_tree.nodes.new('ShaderNodeMapping'); mp.inputs['Rotation'].default_value = (0, 0, np.pi / 2); L = m.node_tree.links.new
            L(t.outputs['UV'], mp.inputs[0]); L(mp.outputs[0], g.inputs[0]); L(g.outputs[0], c.inputs[0]); L(c.outputs[0], b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = 1.1; b.inputs['Base Color'].default_value = (.01, .01, .01, 1); e = c.color_ramp.elements; e[0].color = (.03, .10, .16, 1); e[1].color = (.35, .55, .62, 1); b.inputs['Roughness'].default_value = .15
    # a corridor to look at
    s = bpy.context.scene; wd = bpy.data.worlds.new('w'); s.world = wd; wd.use_nodes = True; wd.node_tree.nodes['Background'].inputs[0].default_value = (.05, .06, .09, 1); wd.node_tree.nodes['Background'].inputs[1].default_value = 1
    for loc, sc_, col in (((0, -4, -1.6), (3, 9, .02), (.30, .27, .26)), ((-1.7, -4, 0), (.02, 9, 3.4), (.36, .40, .42)), ((1.7, -4, 0), (.02, 9, 3.4), (.36, .40, .42)), ((0, -8, 0), (4, .02, 3.4), (.25, .22, .2)), ((0, -4, 1.4), (4, 9, .02), (.3, .3, .3))):
        bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.scale = (*[v * 1.0 for v in sc_],) if sc_[1] != 9 else (sc_[0], 9, sc_[2]); o.data.materials.append(pv.flat('c', col, .5))
    pv.light('AREA', (0, -3.2, 1.3), (0, -3.2, 0), 60, .8, (1, .82, .6)); pv.light('AREA', (0, .1, .9), (0, -.6, -.2), 5, .5, (1, .93, .85)); pv.light('AREA', (-.9, -.3, .4), (0, -.5, -.2), 5, .4, (.6, .75, 1))
    c = pv.camera((0, 0, 0), (0, -1, 0)); c.data.sensor_fit = 'VERTICAL'; c.data.angle = np.radians(fov); c.data.clip_start = .03; ims = []; ph = [o for o in new if 'Phone' in o.name]
    for clip, t in shots:
        play(arm, A_[clip], t)
        for o in ph: o.hide_render = 'phone' not in clip
        pv.render(pv.SCR + '_t.png', w, h, spp); ims.append(np.asarray(Image.open(pv.SCR + '_t.png').convert('RGB')))
    n = min(len(ims), 3 if len(ims) > 4 else 2 if len(ims) > 1 else 1); rows = [np.concatenate((ims[i:i + n] + [ims[0] * 0] * n)[:n], 1) for i in range(0, len(ims), n)]; Image.fromarray(np.concatenate(rows)).save(out)
if __name__ == '__main__':
    name = sys.argv[1]; pv.reset(); mode = sys.argv[2] if len(sys.argv) > 2 else 'full'
    if mode == 'full':
        for i, y in enumerate((-25, 90, 205)):
            a, _ = load(name, ((i - 1) * .85, 0, 0), y); arms_down(a, yaw=y)
        pv.studio((0, 0, .95), 2.2); pv.camera((0, -5.2, 1.15), (0, 0, .88), 62); pv.render(pv.SCR + f'{name}_full.png', 1100, 780, 20)
    if mode == 'face':
        for i, (y, sh) in enumerate(((-20, {}), (0, dict(smile=1, mouth_open=.7)), (25, dict(fear=1)))):
            a, _ = load(name, ((i - 1) * .46, 0, 0), y, sh); arms_down(a, yaw=y)
        pv.studio((0, 0, 1.5), .45); pv.camera((0, -2.4, 1.56), (0, 0, 1.51), 62); pv.render(pv.SCR + f'{name}_face.png', 1100, 620, 24)
    if mode == 'fp': fp_sheet(pv.SCR + 'fp.png', [('fp_idle', 0), ('fp_breathe', 1), ('fp_run', .15), ('fp_phone_raise', .25), ('fp_phone_hold', 1), ('fp_interact', .33), ('fp_repair', .8), ('fp_hold_hand', 1), ('fp_cover_eyes', 1.2), ('fp_pose', 1), ('fp_cover_eyes', .3), ('fp_run', .4)], 400, 225, 12)
