"""The pictures of Danny by night: python night.py <picture,picture> [spp] [w] [dir of the exports]   made from the exported fbx + json + textures and the environment team's own zones.
One hard light with a visible source, everything else is what it throws back. Darkness has no colour of its own."""
import sys, os, math, bpy, numpy as np, view, review
import preview as pv
from mathutils import Matrix, Vector
from paths import *
OUTP = os.environ.get('NIGHT_OUT', '/tmp/claude-0/s/282951432626/scratchpad/previews/v3_danny_'); BASE = OUT
BULB, TUBE, SODIUM, SKY = (1, .74, .46), (.93, .97, 1.), (1, .62, .30), (.80, .87, 1.)
A = lambda x, y, z: Vector((x, -z, y))      # layout (x, height, z) -> blender
def room(zones, exposure=.6, look='AgX - Medium High Contrast', bounces=3):
    pv._acts.clear(); pe = pv.env(); pe.load(zones); pe.glass(zones); pe.setlayer('emer'); pe.cycles(48, w=960, h=540, bounces=bounces); s = bpy.context.scene
    for o in bpy.data.objects:
        if o.type == 'LIGHT': o.hide_render = True
    for m in bpy.data.materials:
        if 'layer' in m:
            b = next((n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
            if b: b.inputs['Emission Strength'].default_value = 0
            m.cycles.emission_sampling = 'NONE'
    n = s.world.node_tree.nodes['Background']; n.inputs[0].default_value = (.8, .85, 1, 1); n.inputs[1].default_value = .0015; s.view_settings.view_transform = 'AgX'; s.view_settings.look = look; s.view_settings.exposure = exposure; s.cycles.adaptive_threshold = .05; s.render.threads_mode = 'FIXED'; s.render.threads = 2; s.cycles.sample_clamp_indirect = 3
def lamp(p, watt, col=BULB, r=.03, aim=None, angle=0, blend=.5, seen=None, fog=1.):
    "a source; seen = radius of the glowing body one can look at"
    l = bpy.data.lights.new('key', 'SPOT' if angle else 'POINT'); l.color = col; l.energy = watt; l.shadow_soft_size = r; l.volume_factor = fog if hasattr(l, 'volume_factor') else 1
    if angle: l.spot_size = math.radians(angle); l.spot_blend = blend
    o = bpy.data.objects.new('key', l); bpy.context.scene.collection.objects.link(o); o.location = p
    if aim is not None: o.rotation_euler = (Vector(aim) - Vector(p)).to_track_quat('-Z', 'Y').to_euler()
    if seen: glow(p, seen, col, 40)
    return o
def glow(p, r, col, e, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=p, segments=20, ring_count=12); b = bpy.context.object; b.scale = scale; m = bpy.data.materials.new('glow'); m.use_nodes = True; q = m.node_tree.nodes['Principled BSDF']; q.inputs['Emission Color'].default_value = (*col, 1); q.inputs['Emission Strength'].default_value = e; m.cycles.emission_sampling = 'NONE'; b.data.materials.append(m); b.visible_shadow = False; b.visible_diffuse = False; return b
def box(at, size, col, e=0, rough=.6, bev=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=at); b = bpy.context.object; b.scale = size; m = bpy.data.materials.new('box'); m.use_nodes = True; q = m.node_tree.nodes['Principled BSDF']; q.inputs['Base Color'].default_value = (*col, 1); q.inputs['Roughness'].default_value = rough
    if e: q.inputs['Emission Color'].default_value = (*col, 1); q.inputs['Emission Strength'].default_value = e; m.cycles.emission_sampling = 'NONE'; b.visible_diffuse = False; b.visible_shadow = False
    b.data.materials.append(m); return b
def haze(lo, hi, d=.02):
    c = (Vector(lo) + Vector(hi)) / 2; bpy.ops.mesh.primitive_cube_add(size=1, location=c); b = bpy.context.object; b.scale = Vector(hi) - Vector(lo); b.name = 'haze'; m = bpy.data.materials.new('haze'); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); o = nt.nodes.new('ShaderNodeOutputMaterial'); v = nt.nodes.new('ShaderNodeVolumeScatter'); v.inputs['Density'].default_value = d; v.inputs['Anisotropy'].default_value = .35; nt.links.new(v.outputs[0], o.inputs['Volume']); b.data.materials.append(m); s = bpy.context.scene.cycles; s.volume_bounces = 0; return b
def shoot(name, cam, target, lens, spp, w, fstop=None, ratio=9 / 16):
    s = bpy.context.scene; view.camera(cam, target, lens, fstop=fstop); s.cycles.samples = spp; s.render.resolution_x, s.render.resolution_y = w, int(round(w * ratio)); s.render.image_settings.file_format = 'PNG'; s.render.filepath = OUTP + name + '.png'; bpy.ops.render.render(write_still=True); print('PICTURE', s.render.filepath, flush=True)
def man(at, face, clip='idle_casual', t=.5, shapes=None, name='Danny'): return pv.person(name, at, face, clip, t, shapes, BASE)
SVC = ['svc_n']
def test(spp, w):
    room(SVC, .9); lamp(A(-2, -2.55, -9), 60); lamp(A(6, -2.55, -9), 40); shoot('test', A(-9.6, -3.35, -9.0), A(11, -3.6, -9), 20, spp, w)
def close(tag, shapes, key, spp, w, clip='stand_still_smile', t=1.0, turn=20, dist=1.05, lens=62, expo=.7, look_at=True, drop=0., up=.02, far=True):
    "his face in the service corridor: the bulb he stands beside, and the next one far behind him"
    room(SVC, expo); at = A(-4.5, -5, -9.0); a, o = man(at, at + Vector((-1, 0, 0)), clip, t, shapes); h = pv.head(a); c = h + Vector((0, 0, .075)); r = math.radians(turn); cam = c + Vector((-math.cos(r), -math.sin(r), up)) * dist
    if look_at: pv.aim_head(a, cam, .55); pv.eyes(a, cam)
    if far: lamp(A(5.5, -2.7, -9.0), 90)
    key(c, cam); shoot(tag, cam, c + Vector((0, 0, -.02 - drop)), lens, spp, w, 4.0)
def hands(tag, clip, spp, w, t=1.0, zones=('svc_n',), eye=A(-9.4, -3.37, -8.8), tgt=A(8, -3.75, -9.1), lens=24.5, light=None, expo=.8):
    "what the player sees; the live picture on the glass is the same view, a little longer lens"
    import json
    S = bpy.context.scene; room(list(zones), expo); (light or (lambda: (lamp(A(-1.0, -2.75, -9.0), 95), lamp(A(6.5, -2.75, -9.0), 60))))(); dv = (tgt - eye).normalized(); shot = OUTP + tag + '_live.png'; S = bpy.context.scene
    view.camera(eye + Vector((0, 0, -.05)), tgt, 38); S.cycles.samples = max(spp // 2, 12); S.render.resolution_x, S.render.resolution_y = (960, 460) if 'phone' in clip else (640, 480); S.render.filepath = shot; bpy.ops.render.render(write_still=True)
    d = f'{BASE}/Danny_FP'; j = json.load(open(d + '/Danny_FP.json')); before, ba, bm = set(bpy.data.objects), set(bpy.data.actions), set(bpy.data.materials); bpy.ops.import_scene.fbx(filepath=d + '/Danny_FP.fbx', use_anim=True); new = [o for o in bpy.data.objects if o not in before]; arm = next(o for o in new if o.type == 'ARMATURE')
    C = {(a.name.split('|')[1] if '|' in a.name else a.name): a for a in bpy.data.actions if a not in ba}; arm.animation_data_create(); arm.animation_data.action = C[clip]; arm.animation_data.action_slot = C[clip].slots[0]; S.frame_set(int(round(C[clip].frame_range[0] + t * 30))); head = bpy.data.objects.new('head', None); S.collection.objects.link(head); arm.parent = head; head.matrix_world = Matrix.Translation(eye) @ Matrix.Rotation(math.atan2(dv.x, -dv.y), 4, 'Z') @ Matrix.Rotation(-math.asin(dv.z), 4, 'X'); bpy.context.view_layer.update()      # the clip moves the rig object itself, so the eye is a parent
    for m in set(bpy.data.materials) - bm:
        k = m.name.split('.')[0]
        if k == 'phone_screen': live(m, shot, .8)
        elif k in j['materials']: review.nodes(m, d, j['materials'][k], .14 if k == 'skin' else 0)
    if 'phone' not in clip:
        for o in new: o.hide_render = o.hide_render or 'Phone' in o.name
    if 'camcorder' in clip: pv.screen = lambda m, e, g: live(m, shot, .8); pv.camcorder(arm, dv, eye, tgt)
    r = dv.cross(Vector((0, 0, 1))).normalized(); return eye, tgt, dv, r
def live(m, path, k):
    m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']; t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(path); nt.links.new(t.outputs[0], b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value = k; b.inputs['Base Color'].default_value = (.006, .006, .007, 1); b.inputs['Roughness'].default_value = .10
def hands_phone(spp, w): e, t, dv, r = hands('hands_phone', 'fp_phone_hold', spp, w); lamp(e + r * .70 - dv * .10 + Vector((0, 0, .62)), 14, r=.03); shoot('hands_phone', e, t, 24.5, spp, w)
def hands_camcorder(spp, w): e, t, dv, r = hands('hands_camcorder', 'fp_camcorder_hold', spp, w); lamp(e - r * .75 + dv * .05 + Vector((0, 0, .55)), 13, r=.03); shoot('hands_camcorder', e, t, 24.5, spp, w)
ENTR = ['entrance', 'concourse_g']
def body(tag, spp, w, clip, t, cam, tgt, lens, lights, at, face, zones=('svc_n',), expo=.8, shapes=None, fog=None, fstop=None):
    room(list(zones), expo); a, o = man(at, face, clip, t, shapes); lights(a)
    if fog: haze(*fog)
    shoot(tag, cam, tgt, lens, spp, w, fstop)
def full(spp, w):
    "he has just come round the corner and stopped under the lamp"
    at = A(-3.6, -5, -9.3); body('full', spp, w, 'stand_still_smile', .5, A(-7.4, -3.72, -8.6), A(-3.4, -3.98, -9.1), 33, lambda a: (lamp(A(-4.30, -2.65, -9.85), 95, r=.04, aim=A(-3.7, -4.6, -9.2), angle=88, blend=.7), lamp(A(5.5, -2.8, -9.0), 55)), at, A(-8.2, -5, -8.2))
def back(spp, w):
    "walking away from us, towards the only lamp that burns"
    at = A(-3.9, -5, -8.9); body('back', spp, w, 'walk', .33, A(-8.0, -3.55, -9.35), A(-3.6, -4.02, -8.95), 34, lambda a: (lamp(A(-2.9, -2.7, -9.7), 75, r=.04), lamp(A(-5.3, -2.8, -10.3), 34, r=.04), lamp(A(5.5, -2.8, -9.0), 50)), at, at + Vector((5, 0, 0)))
def silhouette(spp, w):
    "a man in a doorway of light: jacket, backpack, headphones, nothing of a boy"
    at = A(-1.6, -5, -9.0); body('silhouette', spp, w, 'stand_still_smile', 1.1, A(-8.6, -3.85, -9.0), A(1, -3.95, -9.0), 48, lambda a: (lamp(A(1.2, -3.2, -9.0), 70, TUBE, .12), lamp(A(6.5, -3.4, -9.0), 80, TUBE, .12)), at, at + Vector((-1.6, -3, 0)), fog=(A(-9.5, -5, -7.2), A(11, -2.4, -10.8), .045), expo=.55)
PICS = dict(full=full, back=back, silhouette=silhouette, hands_phone=hands_phone, hands_camcorder=hands_camcorder, test=test,
    face=lambda s, w: close('face', {}, lambda c, cam: (lamp(c + Vector((-.85, 1.0, .42)), 26, r=.03), lamp(c + Vector((.8, -.75, .55)), 15.0, BULB, .04)), s, w, lens=50, drop=-.015, expo=.85),
    camera_smile=lambda s, w: close('camera_smile', dict(smile=1, brow_up=.3), lambda c, cam: lamp(cam + Vector((.04, -.24, .17)), 9.0, TUBE, .014), s, w, turn=12, dist=.80, lens=46, expo=.55),
    fear=lambda s, w: close('fear', dict(fear=1), lambda c, cam: (lamp(c + Vector((-.75, -.80, -.12)), 17, r=.02), lamp(c + Vector((.75, .8, .5)), 9.0, BULB, .04)), s, w, clip='idle_scared', t=1.2, turn=24, dist=.98, lens=54, drop=-.01))
if __name__ == '__main__':
    a = sys.argv[1:]; BASE = a[3] if len(a) > 3 else OUT; [PICS[k](int(a[1]) if len(a) > 1 else 64, int(a[2]) if len(a) > 2 else 1600) for k in a[0].split(',')]
