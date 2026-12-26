"""python verify.py [file ...]      re-imports every exported FBX and checks what the game relies on"""
import glob, json, os, re, sys
import numpy as np
from mq import *
import poses

NEED = ['Root', 'Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head', 'PropL', 'PropR', 'PropHead', 'PropBack'] + [s + b for s in ('Left', 'Right') for b in ('Shoulder', 'UpperArm', 'LowerArm', 'Hand', 'UpperLeg', 'LowerLeg', 'Foot', 'Toes')] \
    + [s + f + j for s in ('Left', 'Right') for f in ('Index', 'Middle', 'Ring', 'Pinky') for j in ('Proximal', 'Intermediate', 'Distal')]


def check(p):
    reset()
    bad = []
    bpy.ops.import_scene.fbx(filepath=p, use_anim=True)
    j = json.load(open(p[:-4] + '.json'))
    d = os.path.dirname(p)
    obs = [o for o in bpy.data.objects if o.type == 'MESH']
    arm = [o for o in bpy.data.objects if o.type == 'ARMATURE']
    n = sum(tris(o.data) for o in obs)
    P = np.concatenate([verts(o.data) @ np.array(o.matrix_world)[:3, :3].T + np.array(o.matrix_world)[:3, 3] for o in obs])
    lo, hi = P.min(0), P.max(0)
    for o in obs + arm:
        s = np.array(o.matrix_world.to_scale())
        if np.abs(s - 1).max() > 1e-3:
            bad.append(f'scale {o.name} {s}')
    for m in {m.name.split('.')[0] for o in obs for m in o.data.materials}:
        e = j['materials'].get(m)
        if not e:
            bad.append('no textures for ' + m)
            continue
        for k in ('BC', 'N', 'MOS'):
            if e.get(k) and not os.path.exists(os.path.join(REPO, 'game', e[k]) if '/' in e[k] else os.path.join(d, e[k])):
                bad.append(f'missing file {e[k]}')
    clips = sorted({a.name.split('|')[-1] for a in bpy.data.actions})
    want = set(j.get('clips', {}))
    if want - set(clips):
        bad.append(f'clips missing: {sorted(want - set(clips))[:5]}')
    if arm:
        bn = {b.name for b in arm[0].data.bones}
        if 'LittleEcho' not in p:
            miss = [b for b in NEED if b not in bn]
            if miss:
                bad.append(f'bones missing {miss}')
            hd = arm[0].matrix_world @ arm[0].data.bones['Head'].head_local
            j['head'] = hd.z
        for o in obs:
            un = sum(1 for v in o.data.vertices if not v.groups or sum(g.weight for g in v.groups) < .98)
            mx = max((sum(1 for g in v.groups if g.weight > 1e-4) for v in o.data.vertices), default=0)
            if un:
                bad.append(f'{o.name}: {un} vertices without full weight')
            if mx > 4:
                bad.append(f'{o.name}: {mx} bones per vertex')
    lim = 18000 if 'LittleEcho' in p else 15000 if arm else 9000
    if n > lim:
        bad.append(f'{n} triangles > {lim}')
    if abs(lo[2]) > .012:
        bad.append(f'lowest point {lo[2]:.3f}')
    for o in obs:
        uv = get_uv(o.data)
        if len(uv) and (uv.min() < -.01 or uv.max() > 1.01):
            bad.append(f'uv outside 0..1 on {o.name}: {uv.min():.2f} {uv.max():.2f}')
    raw = open(p, 'rb').read()
    if re.search(rb'[/\\](home|root|tmp)[/\\]', raw):
        bad.append('a local path is written in the file')
    print(f"{'FAIL' if bad else 'ok  '} {os.path.basename(p):26s} {n:6d} tris  height {hi[2]:.3f}  depth y {lo[1]:.2f}..{hi[1]:.2f}  clips {len(clips):2d}  objects {[o.name for o in obs]}", flush=True)
    for b in bad:
        print('     -', b, flush=True)
    return not bad


if __name__ == '__main__':
    fs = sys.argv[1:] or sorted(glob.glob(os.path.join(OUT, 'Mannequins', '*.fbx')) + glob.glob(os.path.join(OUT, 'Echo', '*.fbx')))
    r = [check(f) for f in fs]
    print(sum(r), 'of', len(r), 'ok')
    sys.exit(0 if all(r) else 1)
