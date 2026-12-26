"""Rig, single frame clips, json and FBX of an assembled figure; and the way back: import of our own FBX for verification and review."""
import json, os
import numpy as np
import mathutils
from mq import *
import skel, poses, figure

CLIPS = [n for n in poses.LIB if n != 'lie_front'] + list(poses.EXTRA) + ['lie_front']


def rig(B, name='Armature'):
    up = {}
    for b in B:
        up[b] = (0, 0, 1) if b.endswith(('Foot', 'Toes')) else (0, -1, 0)
    r = Rig(name, [(b, p, h, t, up[b]) for b, (p, h, t) in B.items()])
    r.build()
    return r


def clip(r, B, pose, name):
    A, T = poses.Poser(B).solve(poses.ALL[pose] if isinstance(pose, str) else pose)
    if r.ob.animation_data is None:
        r.ob.animation_data_create()
    a = bpy.data.actions.new(name)
    a.use_fake_user = True
    r.ob.animation_data.action = a
    for f in (0, 1):
        for b in r.bones:
            pb = r.ob.pose.bones[b]
            R = r.R[b]
            m = A.get(b)
            pb.rotation_quaternion = mathutils.Matrix((R.T @ m @ R).tolist()).to_quaternion() if m is not None else mathutils.Quaternion()
            pb.location = (R.T @ T[b]).tolist() if b in T else (0, 0, 0)
            pb.keyframe_insert('rotation_quaternion', frame=f, group=b)
            if b in T:
                pb.keyframe_insert('location', frame=f, group=b)
    return a


def export(path, obs, B, mats, clips=(), facts=None):
    """mats: {material name: json entry}. Materials of the objects must already carry these names."""
    r = rig(B)
    for o in obs:
        for g in list(o.vertex_groups):
            if g.name not in B:
                o.vertex_groups.remove(g)
        r.bind(o)
    acts = [clip(r, B, p, n) for n, p in clips]
    for a in acts:
        r.ob.animation_data.action = a
    sc = bpy.context.scene
    sc.frame_start, sc.frame_end = 0, 1
    for pb in r.ob.pose.bones:
        pb.rotation_quaternion = (1, 0, 0, 0)
        pb.location = (0, 0, 0)
    export_fbx(path, obs, r.ob, anim=bool(acts))
    used = sorted({m.name for o in obs for m in o.data.materials if m})
    j = dict(materials={n: mats[n] for n in used if n in mats}, clips={n: dict(loop=False) for n, _ in clips})
    j['facts'] = dict(height=round(float(max(v[2][2] for v in B.values() if v is not None)), 3), triangles={o.name: tris(o.data) for o in obs}, poses={n: p for n, p in clips if isinstance(p, str)}, **(facts or {}))
    json.dump(j, open(os.path.splitext(path)[0] + '.json', 'w'), indent=1)
    miss = [n for n in used if n not in mats]
    if miss:
        raise SystemExit(f'{path}: no textures listed for {miss}')
    for a in acts:
        bpy.data.actions.remove(a)
    bpy.data.objects.remove(r.ob)
    return sum(tris(o.data) for o in obs)


# ------------------------------------------------------------------ and back again
def load(path, coat=.35):
    """imports an exported figure with its textures -> (objects, armature, skeleton)"""
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path, automatic_bone_orientation=False, use_anim=False)
    new = [o for o in bpy.data.objects if o not in before]
    arm = [o for o in new if o.type == 'ARMATURE']
    obs = [o for o in new if o.type == 'MESH']
    j = json.load(open(os.path.splitext(path)[0] + '.json'))
    d = os.path.dirname(path)
    for o in obs:
        for i, m in enumerate(o.data.materials):
            n = m.name.split('.')[0]
            t = j['materials'].get(n)
            if t:
                o.data.materials[i] = json_material(n, t, d, coat)
    B = None
    if arm:
        arm = arm[0]
        M = np.array(arm.matrix_world)
        B = {}
        for b in arm.data.bones:
            f = lambda v: M[:3, :3] @ np.array(v) + M[:3, 3]
            B[b.name] = (b.parent.name if b.parent else None, f(b.head_local), f(b.tail_local))
    return obs, arm or None, B


def json_material(n, t, d, coat=.35):
    f = lambda k: None if not t.get(k) else os.path.join(REPO, 'game', t[k]) if '/' in t[k] else os.path.join(d, t[k])
    m = bpy.data.materials.get('rv_' + n)
    if m:
        return m
    hard = n.startswith(('mat_mannequin_f', 'mat_mannequin_m', 'mat_mannequin_c', 'mat_mannequin_d', 'mat_contestant'))
    if not f('MOS'):
        return flat_material('rv_' + n, f('BC'), t)
    return principled('rv_' + n, (f('BC'), f('N'), f('MOS')), alpha=bool(t.get('cutout')), coat=coat if hard else 0, sheen=.25 if n.startswith('mat_cloth') else 0)


def flat_material(n, p, t):
    m = principled(n, rough=.8)
    nt = m.node_tree
    i = nt.nodes.new('ShaderNodeTexImage')
    i.image = bpy.data.images.load(p, check_existing=True)
    nt.links.new(i.outputs[0], nt.nodes['Principled BSDF'].inputs['Base Color'])
    return m


def strike(arm, B, pose, at=(0, 0, 0), yaw=0.):
    """poses an imported armature exactly like the game would"""
    A, T = poses.Poser(B).solve(poses.ALL[pose] if isinstance(pose, str) else pose)
    D, H = skel.fk(B, A, T)
    G = mathutils.Matrix.Translation(at) @ mathutils.Matrix.Rotation(np.radians(yaw), 4, 'Z')
    arm.matrix_world = G @ arm.matrix_world
    Mi = arm.matrix_world.inverted()
    M0 = G.inverted() @ arm.matrix_world
    for b in arm.data.bones:
        n = b.name
        rest = M0 @ b.matrix_local
        m = np.eye(4)
        m[:3, :3] = D[n] @ np.array(rest)[:3, :3]
        m[:3, 3] = H[n]
        arm.pose.bones[n].matrix = Mi @ G @ mathutils.Matrix(m.tolist())
        bpy.context.view_layer.update()
