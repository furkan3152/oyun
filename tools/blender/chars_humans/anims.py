"""python anims.py -> Anims/Human_Anims.fbx (skeleton + one take per clip, 30 fps) and Human_Anims.json (length, loop, speed, source, notes)."""
import sys, os, json, time, numpy as np, anim, clips, takes, export as ex
from paths import OUT
FPS = 30
def all_clips(only=None):
    "name -> (R, H, loop, info): library takes first, the rest from the pose functions of clips.py"
    o = {k: v for k, v in takes.clips().items() if not only or k in only}
    for k, (f, T, loop, info) in clips.CLIPS.items():
        if k in o or (only and k not in only): continue
        R, H = anim.bake(f, T); o[k] = (R, H, loop, dict(info, source='keyed by hand (pose functions)'))
    return o
def quat(M):
    from scipy.spatial.transform import Rotation as Q
    q = Q.from_matrix(M).as_quat()[..., [3, 0, 1, 2]]
    for i in range(1, len(q)):
        if q[i] @ q[i - 1] < 0: q[i] = -q[i]
    return q
def curves(act, slot, path, data):
    cb = act.layers[0].strips[0].channelbag(slot, ensure=True); n = len(data)
    for i in range(data.shape[1]): f = cb.fcurves.new(path, index=i); f.keyframe_points.add(n); f.keyframe_points.foreach_set('co', np.stack([np.arange(n), data[:, i]], 1).astype('f').ravel()); f.keyframe_points.foreach_set('interpolation', np.full(n, 1, 'i')); f.update()
def add_clip(arm, B, name, R, H, names=None, rest_hips=None, extra=None):
    "world rotations against the rest pose -> an action on its own NLA strip; the strip name becomes the FBX take"
    import bpy
    names = names or anim.NAMES; ix = {n: i for i, n in enumerate(names)}; W = ex.ROT @ R @ ex.ROT.T; bones = arm.data.bones; n = len(R); rest = {k: np.array(bones[k].matrix_local.to_3x3()) for k in names}; P = {k: W[:, ix[k]] @ rest[k] for k in names}; act = bpy.data.actions.new(name); slot = act.slots.new(id_type='OBJECT', name=arm.name); act.layers.new('l').strips.new(type='KEYFRAME')
    for k in names: p = B[k][0]; L0 = rest[p].T @ rest[k] if p in rest else rest[k]; L = np.swapaxes(P[p], 1, 2) @ P[k] if p in P else P[k]; curves(act, slot, f'pose.bones["{k}"].rotation_quaternion', quat(L0.T @ L))
    if H is not None: curves(act, slot, 'pose.bones["Hips"].location', (H - B['Hips'][1]) @ ex.ROT.T @ rest['Hips'])
    if extra: extra(act, slot, n)
    tr = arm.animation_data.nla_tracks.new(); tr.name = name; s = tr.strips.new(name, 0, act); s.name = name; s.action_slot = slot; s.extrapolation = 'NOTHING'; s.blend_type = 'REPLACE'; return n
def rig(B, name='HumanRig'):
    arm = ex.armature(B, name); arm.animation_data_create()
    for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
    return arm
def manifest(path, C, fbx, extra=None):
    m = {k: dict(loop=bool(l), length=round((len(R) - 1) / FPS, 4), frames=len(R), **{a: (v if isinstance(v, (int, float, str, bool)) else list(v) if isinstance(v, (tuple, list)) else str(v)) for a, v in i.items()}) for k, (R, H, l, i) in C.items()}; json.dump(dict(fbx=fbx, fps=FPS, **(extra or {}), clips=m), open(path, 'w'), indent=1)
def main():
    import bpy
    t0 = time.time(); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = FPS; arm = rig(anim.B); C = all_clips()
    for k in sorted(C): add_clip(arm, anim.B, k, C[k][0], C[k][1])
    sc.frame_start, sc.frame_end = 0, 300; sc.frame_set(-10); os.makedirs(f'{OUT}/Anims', exist_ok=True); ex.fbx(f'{OUT}/Anims/Human_Anims.fbx', [arm], True); manifest(f'{OUT}/Anims/Human_Anims.json', C, 'Anims/Human_Anims.fbx', dict(note='shared skeleton, humanoid, in place; speed = metres per second that matches the planted foot of the 1.76 m adult')); print('done', len(C), 'clips', round(time.time() - t0), 's')
if __name__ == '__main__': main()
