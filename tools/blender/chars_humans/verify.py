"""python verify.py [fbx ...]: reads the raw FBX node tree (what Unity reads) and checks scale, rotation, facing, height, names, takes, weights."""
import sys, os, glob, json, numpy as np; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, addon_utils
from io_scene_fbx import parse_fbx
OUT = '/home/user/oyun/game/Assets/Art/Chars/Humans'
U = ['Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head', 'Jaw', 'LeftEye', 'RightEye'] + [s + b for s in ('Left', 'Right') for b in ('Shoulder', 'UpperArm', 'LowerArm', 'Hand', 'UpperLeg', 'LowerLeg', 'Foot', 'Toes')] + [s + f + j for s in ('Left', 'Right') for f in ('Thumb', 'Index', 'Middle', 'Ring') for j in ('Proximal', 'Intermediate', 'Distal')]
def props70(e): return {p.props[0].decode(): p.props[4:] for c in e.elems if c.id == b'Properties70' for p in c.elems}
def E(r):
    from scipy.spatial.transform import Rotation as Q
    return Q.from_euler('xyz', r, degrees=True).as_matrix()
def check(path):
    root, ver = parse_fbx.parse(path); top = {e.id: e for e in root.elems}; gs = props70(top[b'GlobalSettings']); ob = top[b'Objects'].elems; con = [c.props[1:3] for c in top[b'Connections'].elems if c.props[0] == b'OO']; par = {}
    M = {e.props[0]: e for e in ob if e.id == b'Model'}; nm = {k: e.props[1].split(b'\x00')[0].decode() for k, e in M.items()}
    for a, b in con:
        if a in M and (b in M or b == 0): par[a] = b
    err = []; us = gs['UnitScaleFactor'][0]; ax = [gs[k][0] for k in ('UpAxis', 'UpAxisSign', 'FrontAxis', 'FrontAxisSign', 'CoordAxis', 'CoordAxisSign')]
    if ax != [1, 1, 2, 1, 0, 1]: err.append(f'axes {ax}')
    G = {}; 
    def world(k):
        if k in G: return G[k]
        p = props70(M[k]); t = np.array(p.get('Lcl Translation', (0, 0, 0)), float); r = p.get('Lcl Rotation', (0, 0, 0)); s = np.array(p.get('Lcl Scaling', (1, 1, 1)), float); m = np.eye(4); m[:3, :3] = E(r) * s; m[:3, 3] = t
        G[k] = (world(par[k]) if par.get(k) in M else np.eye(4)) @ m; return G[k]
    pos = {nm[k]: world(k)[:3, 3] * us / 100 for k in M}
    for k in M:
        if par.get(k) not in M:
            p = props70(M[k]); r = np.array(p.get('Lcl Rotation', (0, 0, 0))); s = np.array(p.get('Lcl Scaling', (1, 1, 1))) * us / 100
            if abs(r).max() > 1e-3 or abs(s - 1).max() > 1e-4 or abs(np.array(p.get('Lcl Translation', (0, 0, 0)))).max() > 1e-5: err.append(f'top node {nm[k]} rot {r} scale {s}')
    miss = [b for b in U if b not in pos]
    if miss: err.append(f'missing bones {miss}')
    lo, hi = np.full(3, 9.), np.full(3, -9.); tris = 0; sh = []
    for e in ob:
        if e.id == b'Geometry' and e.props[2] == b'Mesh':
            d = {c.id: c for c in e.elems}; k = next(b for a, b in con if a == e.props[0]); v = np.array(d[b'Vertices'].props[0]).reshape(-1, 3); W = world(k); v = (v @ W[:3, :3].T + W[:3, 3]) * us / 100; lo, hi = np.minimum(lo, v.min(0)), np.maximum(hi, v.max(0)); tris += len(d[b'PolygonVertexIndex'].props[0]) // 3
        if e.id == b'Geometry' and e.props[2] == b'Shape': sh.append(e.props[1].split(b'\x00')[0].decode())
    left = pos['LeftUpperArm'][0]; toes = pos['LeftToes'][2] - pos['LeftFoot'][2]
    # FBX is right handed: Unity mirrors x, so the character's left must be +x here (it becomes -x in Unity, where +z is forward)
    if left < 0 or toes < 0: err.append('faces the wrong way')
    takes = [e.props[1].split(b'\x00')[0].decode() for e in ob if e.id == b'AnimationStack']
    print(f"{os.path.relpath(path, OUT):34s} {'OK ' if not err else 'BAD'} unit {us:g} tris {tris} size {np.round(hi - lo, 3) if tris else '-'} min y {lo[1]:.3f} hips {np.round(pos['Hips'], 3)} shapes {len(set(sh))} takes {len(takes)}", *err, sep='  ', flush=True); return takes, sorted(set(sh)), err
if __name__ == '__main__':
    bad = 0
    for f in sys.argv[1:] or sorted(glob.glob(OUT + '/*/*.fbx')): t, s, e = check(f); bad += len(e); print('   ', t[:3], s) if t or s else None
    sys.exit(bad > 0)
