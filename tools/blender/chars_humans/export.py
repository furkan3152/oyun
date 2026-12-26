"""Skinned meshes in the rest pose -> FBX + json, the way the game's import rules expect them (metres, scale 1, no rotation, +Z forward)."""
import bpy, numpy as np, os, json
import skel, forge as fg
from forge import unit
ROT = np.array([[1, 0, 0], [0, 0, 1], [0, -1, 0]], float)      # Blender world -> data axes (y up, +z forward)
class M_: pass
class Piece:
    "a finished bit of geometry in the sculpted pose: v, f (quads, -1 = triangle), uv in atlas space, n, W (all bones), ao, shapes {name: delta}"
    def __init__(s, v, f, uv, n, W, mat, ao=None, shapes=None, obj='Body'): s.v, s.f, s.uv, s.n, s.W, s.mat, s.ao, s.shapes, s.obj = v, f, uv, n, W, mat, np.ones(len(v)) if ao is None else ao, shapes or {}, obj
def armature(B, name='HumanRig'):
    "bones are stored y-up / +z forward and the object is turned +90 X, so the exported node has no rotation"
    ar = bpy.data.armatures.new(name); o = bpy.data.objects.new(name, ar); bpy.context.scene.collection.objects.link(o); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='EDIT')
    for n, (p, h, t) in B.items():
        e = ar.edit_bones.new(n); e.head = ROT @ h; e.tail = ROT @ t; e.roll = 0
        if p: e.parent = ar.edit_bones[p]
        e.use_deform = not n.startswith('Prop')
    bpy.ops.object.mode_set(mode='OBJECT'); o.rotation_euler = (np.pi / 2, 0, 0); return o
def top4(W): o = np.sort(W, 1)[:, -4][:, None]; W = np.where(W >= o, W, 0); W = np.where(W < .012, 0, W); return W / W.sum(1, keepdims=True)
def mesh_object(char, name, ps, B, M, arm):
    nm = skel.names(B); off = np.cumsum([0] + [len(p.v) for p in ps]); v = np.vstack([p.v for p in ps]); n = np.vstack([p.n for p in ps]); W = top4(np.vstack([p.W for p in ps])); vt, nt = skel.apply(B, M, W, v, n); W = skel.final_weights(B, W)
    T, U, mi, mats = [], [], [], []
    for i, p in enumerate(ps):
        t, q, c = fg.tris(p.f); T.append(t + off[i]); U.append(p.uv[q[:, None], c])
        if p.mat not in mats: mats.append(p.mat)
        mi.append(np.full(len(t), mats.index(p.mat)))
    T, U, mi = np.vstack(T), np.concatenate(U), np.concatenate(mi); a = np.linalg.norm(np.cross(vt[T[:, 1]] - vt[T[:, 0]], vt[T[:, 2]] - vt[T[:, 0]]), axis=1); ok = (a > 1e-12) & (T[:, 0] != T[:, 1]) & (T[:, 1] != T[:, 2]) & (T[:, 0] != T[:, 2]); T, U, mi = T[ok], U[ok], mi[ok]
    me = bpy.data.meshes.new(f'{char}_{name}'); me.from_pydata((vt @ ROT.T).tolist(), [], T.tolist()); o = bpy.data.objects.new(f'{char}_{name}', me); bpy.context.scene.collection.objects.link(o); me.shade_smooth(); l = me.uv_layers.new(name='UVMap'); l.uv.foreach_set('vector', U.astype('f').ravel())
    ao = np.concatenate([p.ao for p in ps]); c = me.color_attributes.new('Col', 'BYTE_COLOR', 'POINT'); c.data.foreach_set('color_srgb', np.c_[np.repeat(ao[:, None], 3, 1), np.ones(len(ao))].astype('f').ravel())
    for m in mats: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
    me.polygons.foreach_set('material_index', mi.astype('i'))
    for i, b in enumerate(nm):
        w = W[:, i]; ii = np.nonzero(w > 0)[0]
        if not len(ii): continue
        vg = o.vertex_groups.new(name=b); q = np.round(w[ii] * 255).astype(int)
        for x in np.unique(q):
            if x: vg.add(ii[q == x].tolist(), x / 255, 'REPLACE')
    me.normals_split_custom_set_from_vertices((nt @ ROT.T).tolist()); names = list(dict.fromkeys(k for p in ps for k in p.shapes))
    if names:
        o.shape_key_add(name='Basis', from_mix=False)
        for k in names: s = o.shape_key_add(name=k, from_mix=False); s.value = 0; d = np.vstack([p.shapes.get(k, np.zeros_like(p.v)) for p in ps]); s.data.foreach_set('co', ((vt + d) @ ROT.T).astype('f').ravel())
    o.parent = arm; md = o.modifiers.new('Armature', 'ARMATURE'); md.object = arm; return o, len(T), names
def fbx(path, objs, anim=False):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH'}, axis_forward='-Z', axis_up='Y', global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=False, use_mesh_modifiers=False, mesh_smooth_type='OFF', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', use_armature_deform_only=False, colors_type='SRGB',
        bake_anim=anim, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=True, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, path_mode='STRIP')
def cache(path, char, pieces, B, M, atl):
    "small copy of the posed-ready mesh for the clip viewer"
    nm = skel.names(B); V, N, F_, W, C = [], [], [], [], []; o = 0
    for p in pieces:
        w = top4(p.W); v, n = skel.apply(B, M, w, p.v, p.n); t, q, c = fg.tris(p.f); a = atl[p.mat]['BC']; u = p.uv[q[:, None], c].mean(1); r = a.shape[0]; col = a[np.clip((u[:, 1] * r).astype(int), 0, r - 1), np.clip((u[:, 0] * r).astype(int), 0, r - 1)][:, :3]; V.append(v); N.append(n); F_.append(t + o); W.append(skel.final_weights(B, w)); C.append(col); o += len(v)
    keep = [i for i, n in enumerate(nm) if 'Little' not in n]; np.savez(path, v=np.vstack(V).astype('f'), n=np.vstack(N).astype('f'), t=np.vstack(F_), W=np.vstack(W)[:, keep].astype('f'), c=np.vstack(C).astype('f'), names=np.array([nm[i] for i in keep]))
def write(char, pieces, B, M, mats, outdir, note=None, order=('Head', 'Body', 'Hair', 'Backpack', 'Headphones')):
    "mats = {material: dict(BC, N, MOS file names, flags)}"
    os.makedirs(outdir, exist_ok=True); arm = armature(skel.export_bones(B)); objs, tot, info, shapes = [arm], 0, {}, []
    for g in sorted({p.obj for p in pieces}, key=lambda k: order.index(k) if k in order else 9):
        o, t, s = mesh_object(char, g, [p for p in pieces if p.obj == g], B, M, arm); objs.append(o); tot += t; info[o.name] = t; shapes += s
    fbx(f'{outdir}/{char}.fbx', objs); j = dict(fbx=f'{char}/{char}.fbx', scale=1.0, tris=info, meshes={o.name: [m.name for m in o.data.materials] for o in objs[1:]}, materials=mats, blendshapes=list(dict.fromkeys(shapes))); j.update(note or {}); json.dump(j, open(f'{outdir}/{char}.json', 'w'), indent=1); print(f'  {char}: {tot} tris {info} shapes {len(shapes)}', flush=True); return objs
def atlas(res): return dict(BC=np.zeros((res, res, 3), 'f') + .3, N=np.tile(np.array([0, 0, 1], 'f'), (res, res, 1)), MOS=np.tile(np.array([0, 1, 0, .3], 'f'), (res, res, 1)))
def paste(A, img, rect):
    "copy a part's images into its rectangle (resized when needed)"
    R = A['BC'].shape[0]; x0, y0, x1, y1 = [int(round(a * R)) for a in rect]
    for k in A:
        im = img[k]; im = fg.resize(im, x1 - x0, y1 - y0) if im.shape[:2] != (y1 - y0, x1 - x0) else im; A[k][y0:y1, x0:x1] = unit(im) if k == 'N' else im
def save_atlas(A, path): fg.save(path + '_BC.png', A['BC']); fg.save(path + '_N.png', A['N'] * .5 + .5); fg.save(path + '_MOS.png', A['MOS'])
def rect_uv(uv, r): return uv * (np.array(r[2:]) - np.array(r[:2])) + np.array(r[:2])
