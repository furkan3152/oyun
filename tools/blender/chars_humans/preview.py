"""Final pictures, made from the EXPORTED fbx + json + textures only: python preview.py <shot> [spp] [w]   shots: see SHOTS. The rooms are the environment team's own zones."""
import sys, os, json, math, bpy, numpy as np, view, review
from mathutils import Matrix, Vector
from paths import *
sys.dont_write_bytecode = True
PV_ = '/tmp/claude-0/s/282951432626/scratchpad/previews/v2_humans_'
def env():
    "the environment team's preview helpers, loaded under another name (this file is called preview too)"
    import importlib.util as iu
    if 'preview_env' not in sys.modules: sp = iu.spec_from_file_location('preview_env', REPO + '/tools/blender/env/preview.py'); m = iu.module_from_spec(sp); sys.modules['preview_env'] = m; sp.loader.exec_module(m)
    return sys.modules['preview_env']
def room(zones, layer, exposure, look='AgX - Medium High Contrast', bounces=4):
    pe = env(); pe.load(zones); pe.glass(zones); pe.setlayer(layer); pe.cycles(48, w=960, h=540, bounces=bounces); s = bpy.context.scene; s.view_settings.view_transform = 'AgX'; s.view_settings.look = look; s.view_settings.exposure = exposure; s.cycles.adaptive_threshold = .04; s.render.threads_mode = 'FIXED'; s.render.threads = 2
def L(x, y, z): return Vector((x, -z, y))      # layout (x, height, z) -> blender
_acts = {}
def actions():
    if not _acts:
        before, ba = set(bpy.data.objects), set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=OUT + '/Anims/Human_Anims.fbx', use_anim=True)
        for a in bpy.data.actions:
            if a not in ba: _acts[a.name.split('|')[1] if '|' in a.name else a.name] = a
        new = [o for o in bpy.data.objects if o not in before]; _acts['_arm'] = next(o for o in new if o.type == 'ARMATURE'); _acts['_arm'].hide_render = True
    return _acts
def freeze(arm, clip, t):
    "take the pose of an exported clip at time t, carried over as rotations against the T-pose (what a humanoid avatar does)"
    A = actions(); src = A['_arm']; src.animation_data_create(); src.animation_data.action = A[clip]; src.animation_data.action_slot = A[clip].slots[0]; bpy.context.scene.frame_set(int(round(A[clip].frame_range[0] + t * 30))); bpy.context.view_layer.update(); D = {b.name: (b.matrix.to_3x3().normalized() @ b.bone.matrix_local.to_3x3().normalized().inverted()) for b in src.pose.bones}; h0 = src.pose.bones['Hips'].bone.matrix_local.translation; h1 = src.pose.bones['Hips'].matrix.translation; W = {}
    for b in arm.pose.bones:
        b.rotation_mode = 'QUATERNION'; W[b.name] = (D.get(b.name) or W.get(b.parent.name if b.parent else '', Matrix.Identity(3))) if not b.name.startswith('Prop') else W[b.parent.name]
        r = b.bone.matrix_local.to_3x3().normalized(); rp = b.parent.bone.matrix_local.to_3x3().normalized() if b.parent else Matrix.Identity(3); wp = W[b.parent.name] if b.parent else Matrix.Identity(3); b.rotation_quaternion = ((rp.inverted() @ r).inverted() @ (wp @ rp).inverted() @ W[b.name] @ r).to_quaternion()
    h = arm.pose.bones['Hips']; r = h.bone.matrix_local; k = r.translation.y / h0.y; h.location = r.to_3x3().inverted() @ ((h1 - h0) * k); bpy.context.view_layer.update()
def person(name, at, face, clip='idle_casual', t=.5, shapes=None, base=OUT):
    "at, face in blender space; the figure stands on the floor and looks to `face`"
    arm, objs = review.load(name, base); arm.location = at; d = Vector(face) - Vector(at); arm.rotation_euler.z += math.atan2(d.x, -d.y); bpy.context.view_layer.update(); freeze(arm, clip, t); review.key(objs, **(shapes or {})); bpy.context.view_layer.update(); return arm, objs
def head(arm): return (arm.matrix_world @ arm.pose.bones['Head'].matrix).translation
def aim_head(arm, target, k=.8):
    "turn neck and head towards a point"
    for b, f in (('Neck', .4), ('Head', 1.)):
        h = arm.pose.bones[b]; W = arm.matrix_world @ h.matrix; rest = arm.matrix_world @ h.bone.matrix_local; fw = (W.to_3x3().normalized() @ rest.to_3x3().normalized().inverted() @ (arm.matrix_world.to_3x3().normalized() @ Vector((0, 0, 1)))).normalized(); w = (Vector(target) - (W.translation + Vector((0, 0, .07)))).normalized(); q = fw.rotation_difference(w); a, x = q.to_axis_angle() if False else (q.angle, q.axis); review.turn(arm, b, Matrix.Rotation(q.angle * f * k, 3, q.axis))
def eyes(arm, target):
    for b in ('LeftEye', 'RightEye'):
        h = arm.pose.bones[b]; W = arm.matrix_world @ h.matrix; rest = arm.matrix_world @ h.bone.matrix_local; fw = (W.to_3x3().normalized() @ rest.to_3x3().normalized().inverted() @ (arm.matrix_world.to_3x3().normalized() @ Vector((0, 0, 1)))).normalized(); q = fw.rotation_difference((Vector(target) - W.translation).normalized()); review.turn(arm, b, Matrix.Rotation(min(q.angle, .5), 3, q.axis))
def shoot(name, cam, target, lens, spp, w=960, h=540, fstop=None, exposure=None):
    s = bpy.context.scene; view.camera(cam, target, lens, fstop=fstop); s.cycles.samples = spp; s.render.resolution_x, s.render.resolution_y = w, h; s.render.resolution_percentage = 100
    if exposure is not None: s.view_settings.exposure = exposure
    s.render.image_settings.file_format = 'PNG'; s.render.filepath = PV_ + name + '.png'; bpy.ops.render.render(write_still=True); print('PICTURE', s.render.filepath, flush=True)
# ---------------------------------------------------------------- the pictures
def lineup(spp, w):
    "everybody in the atrium"
    room(['concourse_g', 'concourse_f'], 'main', .45); cam = Vector((.5, -13.2, 1.55)); names = [('Crowd_E', 'stand_still_smile', 1), ('Crowd_B', 'idle_casual', 2), ('Kid_a', 'stand_still_smile', 1), ('Ricky', 'stand_still_smile', 1), ('Nell', 'stand_still_smile', 1.5), ('Danny', 'idle_casual', .5), ('Zoe', 'idle_fold_arms', 1), ('Detective', 'idle_casual', 3), ('Doctor', 'stand_still_smile', 2), ('Kid_b', 'idle_casual', 1), ('Crowd_A', 'idle_casual', 4), ('Crowd_D', 'talk_casual', 1), ('Crowd_C', 'idle_casual', 2), ('Crowd_F', 'stand_still_smile', 1)]
    names = [n for n in names if os.path.exists(f'{OUT}/{n[0]}/{n[0]}.fbx')]; n = len(names)
    for i, (k, c, t) in enumerate(names): x = .5 + (i - (n - 1) / 2) * .56; y = -7.4 - .38 * ((i % 2) * 1.) - .012 * (i - n / 2) ** 2; a, o = person(k, (x, y, 0), (x * .5 + cam.x * .5, cam.y, 0), c, t, dict(smile=.35) if k in ('Nell', 'Ricky') else {}); aim_head(a, cam, .7)
    shoot('lineup', cam, (.5, -7, 1.05), 28, spp, w, w * 9 // 16)
def portrait(name, tag, sh, spp, w, mood='day', clip='stand_still_smile', t=1.0, lens=58, dist=1.0, turn=22, fst=5.6, eye=True, lights=None):
    "one person at one metre in the concourse"
    dark = mood == 'phone'; room(['concourse_g'], 'emer' if dark else 'main', 1.1 if dark else .25); at = Vector((-6.5, -7.6, 0)); f = Vector((0, -1, 0)); a, o = person(name, at, at + f, clip, t, sh); h = head(a); c = h + Vector((0, 0, .075)); r = math.radians(turn); cam = c + Vector((math.sin(r), -math.cos(r), .03)) * dist
    if eye: aim_head(a, cam, .55); eyes(a, cam)
    if dark:                    # a phone held low in front of the chest is the only light
        view.light('AREA', c + Vector((-.05, -.40, -.27)), c + Vector((0, 0, -.01)), 1.5, .085, (.70, .84, 1), .15); view.light('AREA', c + Vector((1.1, 1.0, .7)), c, 1.6, .5, (.45, .60, 1))
    else:                       # the tall windows of the entrance on his right, warm mall light from behind
        view.light('AREA', c + Vector((-1.5, -1.1, .55)), c, 27, 1.3, (.84, .92, 1), 2.0); view.light('AREA', c + Vector((1.2, .9, .9)), c, 9, .8, (1, .82, .62)); view.light('AREA', c + Vector((1.6, -1.4, .1)), c, 2.2, 1.4, (1, .92, .84))
    shoot(tag, cam, c + Vector((0, 0, -.015)), lens, spp, w, w * 9 // 16, fst)
KEY = [('Danny', 'talk_camera_1', 1.7, dict(smile=.8, mouth_open=.25), 25), ('Danny', 'idle_scared', 1.2, dict(fear=.7), 25), ('Danny', 'run_panic', .12, dict(fear=.8, mouth_open=.3), 40), ('Danny', 'hide_curl', 1, dict(fear=.4), 35), ('Zoe', 'film_with_phone', 1, {}, 30), ('Nell', 'wave', 1.0, dict(smile=.7), 15), ('Ricky', 'talk_camera_3', 1.5, dict(smile=.9), 20), ('Danny', 'trip_fall', .62, dict(fear=.9), 50)]
def poses(spp, w):
    "eight key poses, each a small picture"
    from PIL import Image
    out = []
    for i, (k, c, t, sh, yaw) in enumerate(KEY):
        bpy.ops.wm.read_factory_settings(use_empty=True); _acts.clear(); room(['concourse_g'], 'main', .35); at = Vector((-7.0, -7.6, 0)); r = math.radians(yaw); a, o = person(k, at, at + Vector((0, -1, 0)), c, t, sh); low = c in ('hide_curl', 'trip_fall'); cam = at + Vector((math.sin(r) * 3.3, -math.cos(r) * 3.3, 1.35 if not low else 1.0)); view.light('AREA', at + Vector((-2.2, -2.4, 2.8)), at + Vector((0, 0, 1)), 60, 1.2, (1, .93, .84)); shoot('pose_%d' % (i + 1), cam, at + Vector((0, 0, .92 if not low else .5)), 48 if not low else 52, spp, w, w); out.append(PV_ + 'pose_%d.png' % (i + 1))
    I = [Image.open(p).convert('RGB') for p in out]; W = I[0].size[0]; S = Image.new('RGB', (W * 4, W * 2))
    for i, im in enumerate(I): S.paste(im, (i % 4 * W, i // 4 * W))
    S.save(PV_ + 'poses.png'); [os.remove(p) for p in out]; print('PICTURE', PV_ + 'poses.png')
def fp(spp, w, clip='fp_phone_hold', t=1.0, tag='fp_phone'):
    "what the player sees"
    room(['concourse_g', 'concourse_f'], 'emer', 1.9); eye = Vector((-9, -8.2, 1.62)); tgt = Vector((-20, -7.0, 1.45)); d = f'{OUT}/Danny_FP'; j = json.load(open(d + '/Danny_FP.json')); before, ba, bm = set(bpy.data.objects), set(bpy.data.actions), set(bpy.data.materials); bpy.ops.import_scene.fbx(filepath=d + '/Danny_FP.fbx', use_anim=True); new = [o for o in bpy.data.objects if o not in before]; arm = next(o for o in new if o.type == 'ARMATURE')
    A = {(a.name.split('|')[1] if '|' in a.name else a.name): a for a in bpy.data.actions if a not in ba}; arm.animation_data_create(); arm.animation_data.action = A[clip]; arm.animation_data.action_slot = A[clip].slots[0]; bpy.context.scene.frame_set(int(round(A[clip].frame_range[0] + t * 30)))
    dv = (tgt - eye).normalized(); yaw = math.atan2(dv.x, -dv.y); pitch = math.asin(dv.z); arm.matrix_world = Matrix.Translation(eye) @ Matrix.Rotation(yaw, 4, 'Z') @ Matrix.Rotation(-pitch, 4, 'X') @ arm.matrix_world
    for m in set(bpy.data.materials) - bm:
        k = m.name.split('.')[0]
        if k in j['materials']: review.nodes(m, d, j['materials'][k], .14 if k == 'skin' else 0)
        elif k == 'phone_screen': screen(m, eye, tgt)
    if clip != 'fp_phone_hold':
        for o in new: o.hide_render = o.hide_render or 'Phone' in o.name
    if 'camcorder' in clip: camcorder(arm, dv, eye, tgt)
    q = view.light('SPOT', eye + Vector((.12, 0, -.12)), tgt + Vector((0, 0, -.5)), 260, .02, (1, .95, .84), spot=46, blend=.7); view.light('AREA', eye + dv * .10 + Vector((0, 0, .30)), eye + dv * .4 + Vector((0, 0, -.2)), .55, .35, (.6, .75, 1)); shoot(tag, eye, tgt, 24.5, spp, w, w * 9 // 16)
def camcorder(arm, dv, eye, tgt):
    "the props team's camcorder, base centre 65 mm under PropR, lens along the view: exactly what the game has to do in frame 0 of fp_camcorder_hold before it parents it to PropR"
    bpy.context.view_layer.update(); before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=REPO + '/game/Assets/Art/Props/Models/camcorder.fbx'); new = [o for o in bpy.data.objects if o not in before]; f = dv; r = f.cross(Vector((0, 0, 1))).normalized(); u = r.cross(f); R = Matrix((-r, -f, u)).transposed().to_4x4(); p = (arm.matrix_world @ arm.pose.bones['PropR'].matrix).translation - u * .058 + f * .010 - r * .040
    COL = dict(mat_pal_plastic=(.060, .060, .063, .50, 0), mat_pal_metal=(.30, .30, .31, .45, 1), mat_pal_gloss=(.012, .012, .014, .22, 0), mat_leather_black=(.030, .027, .025, .60, 0), mat_pal_matte=(.045, .045, .047, .75, 0), emi_red=(.8, .02, .01, .4, 0))
    for o in new:
        if o.parent not in new: o.matrix_world = Matrix.Translation(p) @ R @ o.matrix_world
        for sl in o.material_slots:
            m = sl.material; k = m.name.split('.')[0]
            if k == 'emi_screen': screen(m, eye, tgt); continue
            m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; c = COL.get(k, (.05, .05, .05, .5, 0)); b.inputs['Base Color'].default_value = (*c[:3], 1); b.inputs['Roughness'].default_value = c[3]; b.inputs['Metallic'].default_value = c[4]
            if k == 'emi_red': b.inputs['Emission Color'].default_value = (1, .03, .01, 1); b.inputs['Emission Strength'].default_value = 3
def screen(m, eye, tgt):
    "the live picture on the phone: a small render of the same view would be ideal; a still from the earlier concourse picture does here"
    m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']; p = '/tmp/claude-0/s/282951432626/scratchpad/humans_v2/screen.png'
    if os.path.exists(p): t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(p); nt.links.new(t.outputs[0], b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = 1.2
    b.inputs['Base Color'].default_value = (.01, .01, .012, 1); b.inputs['Roughness'].default_value = .12
def feed(spp, w):
    "the picture that the phone shows"
    global PV_
    room(['concourse_g', 'concourse_f'], 'emer', 2.4); eye = Vector((-9, -8.2, 1.55)); tgt = Vector((-20, -7.0, 1.35)); view.light('SPOT', eye, tgt + Vector((0, 0, -.5)), 260, .02, (1, .95, .84), spot=46, blend=.7); PV_ = '/tmp/claude-0/s/282951432626/scratchpad/humans_v2/'; shoot('screen', eye, tgt, 34, spp, 270, 540)
SHOTS = dict(lineup=lineup, poses=poses, fp=fp, feed=feed, camcorder=lambda s, w: fp(s, w, 'fp_camcorder_hold', 1.0, 'fp_camcorder'),
    danny_neutral=lambda s, w: portrait('Danny', 'danny_neutral', {}, s, w), danny_smile=lambda s, w: portrait('Danny', 'danny_smile', dict(smile=1, brow_up=.35, mouth_open=.12), s, w), danny_fear=lambda s, w: portrait('Danny', 'danny_fear', dict(fear=1, mouth_open=.25), s, w),
    danny_phone_neutral=lambda s, w: portrait('Danny', 'danny_phone_neutral', {}, s, w, 'phone'), danny_phone_smile=lambda s, w: portrait('Danny', 'danny_phone_smile', dict(smile=1, brow_up=.35, mouth_open=.12), s, w, 'phone'), danny_phone_fear=lambda s, w: portrait('Danny', 'danny_phone_fear', dict(fear=1, mouth_open=.25), s, w, 'phone'),
    zoe=lambda s, w: portrait('Zoe', 'zoe', dict(brow_down=.2), s, w), nell=lambda s, w: portrait('Nell', 'nell', dict(smile=.45), s, w), ricky=lambda s, w: portrait('Ricky', 'ricky', dict(smile=.9), s, w), detective=lambda s, w: portrait('Detective', 'detective', {}, s, w), doctor=lambda s, w: portrait('Doctor', 'doctor', {}, s, w))
if __name__ == '__main__':
    a = sys.argv[1:]; [SHOTS[k](int(a[1]) if len(a) > 1 else 64, int(a[2]) if len(a) > 2 else 960) for k in a[0].split(',')]
