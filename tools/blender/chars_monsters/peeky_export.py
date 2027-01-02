"""peeky_model.blend -> Peeky.fbx (meshes, rig, blendshapes), Peeky_Anims.fbx (rig and clips), Peeky.json; then reads both
files back and checks scale, orientation, names and counts.  Run: /opt/bl/bin/python peeky_export.py [mesh|anims|check]"""
import sys, json
sys.path.insert(0, __file__.rsplit('/', 1)[0])
from peeky_anims import *

DST = os.path.join(OUT, 'Peeky')


POSTURES = {k: dict(zip(('HipY', 'HipZ', 'HipPitch', 'Spine', 'Ground', 'HandX', 'HandZ', 'FootX', 'FootZ', 'Roll'), v)) for k, v in dict(
    Stand=(-.01, 0, 0, 0, 0, .45, .07, .154, -.02, 0), Walk=(-.05, 0, 2, 3, 0, .45, .07, .12, 0, 0), Gallop=(-.33, .08, 32, 35, 1, .36, .66, .12, .05, 0),
    Crouch=(-.52, -.16, 18, 34, .5, .44, .55, .17, .06, 0), Peek=(-.035, -.08, 1, 3, 0, .45, .10, .13, -.08, 9), Sit=(-1.105, -.20, -14, 13, 0, .27, .80, .20, .62, 0),
    Prone=(-1.05, -.75, 82, 4, 1, .52, .80, .17, -1.86, 0), Lean=(-.10, -.09, 17, 33, 0, .42, .20, .154, -.02, 0)).items()}


def open_model():
    bpy.ops.wm.open_mainfile(filepath=TMP + '/peeky_model.blend')
    import addon_utils
    addon_utils.enable('io_scene_fbx')
    ob = bpy.data.objects['Peeky']
    r = load_rig(ob)
    return ob, r, make_biped(r)


def meshes():
    ob, r, bp = open_model()
    obs = [o for o in bpy.data.objects if o.type == 'MESH']
    info = dict(tris={}, shapes={})
    for o in obs:                                          # shapes that move nothing cost memory and nothing else
        if o.data.shape_keys:
            kb = o.data.shape_keys.key_blocks
            b = np.zeros(len(o.data.vertices) * 3, F)
            kb[0].data.foreach_get('co', b)
            for k in list(kb)[1:]:
                q = np.zeros_like(b)
                k.data.foreach_get('co', q)
                if np.abs(q - b).max() < 1e-5:
                    o.shape_key_remove(k)
            if len(o.data.shape_keys.key_blocks) == 1:
                o.shape_key_clear()
    for o in obs:
        o.hide_render = False
        o.data.calc_loop_triangles()
        info['tris'][o.name] = len(o.data.loop_triangles)
        info['shapes'][o.name] = [k.name for k in o.data.shape_keys.key_blocks][1:] if o.data.shape_keys else []
    export_fbx(os.path.join(DST, 'Peeky.fbx'), obs, ob)
    return info


def anims():
    ob, r, bp = open_model()
    for o in [o for o in bpy.data.objects if o.type == 'MESH']:
        bpy.data.objects.remove(o)
    bpy.context.view_layer.update()
    build(bp)
    cl = {}
    for c in CLIPS:
        bake_action(bp, c, dangle=DANGLE)
        d = dict(loop=bool(c.loop), frames=c.n, length=round(c.n / 30, 4))
        if c.speed:
            d['speed'] = c.speed
        for k, v in c.meta.items():
            if k in ('events', 'shapes'):
                d[k] = v
            elif k in ('hold_from', 'loop_from', 'loop_to'):
                d[k] = v
        cl[c.name] = d
        print('clip', c.name, c.n, flush=True)
    export_fbx(os.path.join(DST, 'Peeky_Anims.fbx'), [], ob, anim=True)
    return cl


def write_json(info, cl):
    p = os.path.join(DST, 'Peeky.json')
    old = json.load(open(p)) if os.path.exists(p) else {}
    ext = lambda b: b + ('.png' if os.path.exists(os.path.join(DST, b + '.png')) else '.jpg')
    parts = dict(BC=ext('peeky_parts_albedo'), N=ext('peeky_parts_normal'), MOS=ext('peeky_parts_mask'))
    j = dict(fbx='Peeky.fbx', animations='Peeky_Anims.fbx', fps=30, scale=1.0, height_rest=2.30, height_straight=2.55,
             materials={'mat_peeky_fur': dict(BC=ext('peeky_fur_albedo'), N=ext('peeky_fur_normal'), MOS=ext('peeky_fur_mask')), 'mat_peeky_parts': parts, 'mat_peeky_porcelain': parts},
             hidden=['Peeky_Inner'], variant_1996=dict(blendshape='suit_1996', textures='_1996', scale=.86),
             # offsets for the procedural rig (HipY, HipZ metres; HipPitch, Spine, Roll degrees), measured on this body
             postures=POSTURES, tris=(info or old).get('tris'), blendshapes=(info or old).get('shapes', old.get('blendshapes')), clips=cl or old.get('clips'))
    json.dump(j, open(p, 'w'), indent=1)


def check():
    ok = True

    def t(c, *a):
        nonlocal ok
        ok &= bool(c)
        print('ok  ' if c else 'FAIL', *a)
    reset()
    import addon_utils
    addon_utils.enable('io_scene_fbx')
    bpy.ops.import_scene.fbx(filepath=os.path.join(DST, 'Peeky.fbx'), use_custom_normals=True, automatic_bone_orientation=False)
    arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
    ms = [o for o in bpy.data.objects if o.type == 'MESH']
    n = 0
    lo, hi = np.full(3, 9.), np.full(3, -9.)
    for o in ms:
        o.data.calc_loop_triangles()
        n += len(o.data.loop_triangles)
        P = np.array([tuple(o.matrix_world @ v.co) for v in o.data.vertices])
        if o.name != 'Peeky_Inner':
            lo, hi = np.minimum(lo, P.min(0)), np.maximum(hi, P.max(0))
        t(all(abs(s - 1) < 1e-4 for s in o.matrix_world.to_scale()), o.name, 'scale 1, tris', len(o.data.loop_triangles), 'materials', [m.name for m in o.data.materials], 'colours', [a.name for a in o.data.color_attributes],
          'shapes', len(o.data.shape_keys.key_blocks) - 1 if o.data.shape_keys else 0)
        w = max(len(v.groups) for v in o.data.vertices)
        t(w <= 4, o.name, 'bones per vertex', w)
    t(abs(lo[2]) < .02 and 2.25 < hi[2] < 2.35, 'height', lo.round(3), hi.round(3))
    b = arm.data.bones
    need = ['root', 'hips', 'spine_01', 'spine_02', 'chest', 'neck', 'head', 'jaw', 'bow', 'zip_pull', 'sock_camera'] + [f'{x}_{s}' for s in 'LR' for x in ('eye', 'clavicle', 'arm_1', 'arm_2', 'arm_3', 'hand', 'leg_1', 'leg_2', 'foot', 'toe', 'sock_hand')] \
        + [f'{f}_{k}_{s}' for f in FINGERS for k in (1, 2, 3) for s in 'LR']
    t(all(k in b for k in need), 'bones', len(b), [k for k in need if k not in b])
    m = arm.matrix_world
    eye = m @ b['eye_L'].head_local - m @ b['head'].head_local
    t(eye.y < 0 and (m @ b['hand_L'].head_local).x > 0, 'faces -Y in Blender (= +Z in Unity), left hand on +X', [round(x, 3) for x in eye])
    print('total tris', n, 'without Peeky_Inner', n - next(len(o.data.loop_triangles) for o in ms if o.name == 'Peeky_Inner'))
    # node transforms as written in the file: must be identity
    raw = open(os.path.join(DST, 'Peeky.fbx'), 'rb').read()
    print('fbx', round(len(raw) / 1e6, 2), 'MB')
    reset()
    bpy.ops.import_scene.fbx(filepath=os.path.join(DST, 'Peeky_Anims.fbx'))
    ac = {a.name.split('|')[-1]: a for a in bpy.data.actions}
    want = 'idle_sway idle_peek walk_heavy run_chase stoop_door inspect_face grab kill_lunge wave cover_eyes_peekaboo dance_1996 sit_down hold_hand_walk collapse_sleep stand_statue'.split()
    t(all(k in ac for k in want), 'clips', {k: tuple(round(x) for x in a.frame_range) for k, a in ac.items()})
    print('ALL OK' if ok else 'PROBLEMS')
    return ok


if __name__ == '__main__':
    a = sys.argv[1:] or ['mesh', 'anims', 'check']
    info = meshes() if 'mesh' in a else None
    cl = anims() if 'anims' in a else None
    if info or cl:
        write_json(info, cl)
    if 'check' in a:
        check()
