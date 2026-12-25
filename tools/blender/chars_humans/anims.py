"""python anims.py -> Anims/Human_Anims.fbx (skeleton + one take per clip, 30 fps) and Human_Anims.json (length, loop, speed, notes)."""
import sys, os, json, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np, pipeline as pl, anim, clips, skel
OUT = '/home/user/oyun/game/Assets/Art/Chars/Humans'
def quat(M):
    from scipy.spatial.transform import Rotation as Q
    q = Q.from_matrix(M).as_quat()[..., [3, 0, 1, 2]]
    for i in range(1, len(q)):
        if q[i] @ q[i - 1] < 0: q[i] = -q[i]
    return q
def curves(act, slot, path, data):
    cb = act.layers[0].strips[0].channelbag(slot, ensure=True); n = len(data)
    for i in range(data.shape[1]):
        f = cb.fcurves.new(path, index=i); f.keyframe_points.add(n); co = np.stack([np.arange(n), data[:, i]], 1); f.keyframe_points.foreach_set('co', co.astype('f').ravel()); f.keyframe_points.foreach_set('interpolation', np.full(n, 1, 'i')); f.update()
def add_clip(arm, B, name, fn, T, extra=None, off=np.zeros(3)):
    "bakes a pose function to an action on its own NLA strip; the strip name becomes the FBX take"
    R, H = anim.bake(fn, T); names = anim.NAMES; ix = {n: i for i, n in enumerate(names)}; W = pl.ROT @ R @ pl.ROT.T; bones = arm.data.bones; n = len(R)
    rest = {k: np.array(bones[k].matrix_local.to_3x3()) for k in names}; P = {k: W[:, ix[k]] @ rest[k] for k in names}
    act = bpy.data.actions.new(name); slot = act.slots.new(id_type='OBJECT', name=arm.name); act.layers.new('l').strips.new(type='KEYFRAME')
    for k in names:
        p = B[k][0]; L0 = rest[p].T @ rest[k] if p else rest[k]; L = np.swapaxes(P[p], 1, 2) @ P[k] if p else P[k]; curves(act, slot, f'pose.bones["{k}"].rotation_quaternion', quat(L0.T @ L))
    curves(act, slot, 'pose.bones["Hips"].location', (H - anim.HEAD['Hips']) @ pl.ROT.T @ rest['Hips'])
    if extra: extra(act, slot, n)
    tr = arm.animation_data.nla_tracks.new(); tr.name = name; s = tr.strips.new(name, 0, act); s.name = name; s.action_slot = slot; s.extrapolation = 'NOTHING'; s.blend_type = 'REPLACE'; tr.mute = False; return n
def rig(B, name='HumanRig'):
    arm = pl.armature(B, name); arm.animation_data_create()
    for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
    return arm
def manifest(path, C, fbx, extra=None):
    m = {}
    for k, (f, T, loop, info) in C.items(): m[k] = dict(loop=bool(loop), length=round(T, 4), frames=int(round(T * 30)) + 1, **{a: (v if isinstance(v, (int, float, str, bool)) else list(v) if isinstance(v, tuple) else str(v)) for a, v in info.items()})
    json.dump(dict(fbx=fbx, fps=30, **(extra or {}), clips=m), open(path, 'w'), indent=1)
def main(only=None):
    t0 = time.time(); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; arm = rig(anim.B); C = {k: v for k, v in clips.CLIPS.items() if not only or k in only}
    for k, (f, T, loop, info) in C.items(): add_clip(arm, anim.B, k, f, T)
    sc.frame_start, sc.frame_end = 0, 300; sc.frame_set(-10); os.makedirs(f'{OUT}/Anims', exist_ok=True); print('baked', round(time.time() - t0), 's', flush=True)
    pl.export_fbx(f'{OUT}/Anims/Human_Anims.fbx', [arm], True); manifest(f'{OUT}/Anims/Human_Anims.json', C, 'Anims/Human_Anims.fbx', dict(note='shared skeleton, humanoid; in place; speed = metres per second that matches the feet of a 1.76 m adult')); print('done', len(C), 'clips', round(time.time() - t0), 's')
if __name__ == '__main__': main(sys.argv[1:] or None)
