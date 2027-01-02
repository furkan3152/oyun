"""PEEKY behind a curtain with an arm round each of two people, as still meshes for the pictures of the photo booth: python duo_embrace.py out.blend
objects near_<mesh> (the hands lie on both far shoulders) and edge_<mesh> (he is only at the rim of the picture)"""
import sys
sys.path.insert(0, __file__.rsplit('/', 1)[0])
import peeky_preview as pp
from peeky_anims import *
import peeky_anims as PA
rig, obs = pp.load(); r = load_rig(rig); bp = make_biped(r); keep = []
for tag, hx, hy, hz in (('near', .365, -.735, 1.475), ('edge', .47, -.70, 1.46)):
    PA.CLIPS.clear(); c = clip(tag, 2); c.key('hip', (0, (0, .06, -.02))).key('spine', (0, (6, 0, 0))).key('head', (0, (4, 7, 0))); c.both('w', (0, 0)).both('a', (0, 0)).both('h', (0, (hx + .05, hy + .10, hz + .06))).both('f', (0, (-.35, -.62, -.72))).both('p', (0, (-.55, .25, -.70))).both('g', (0, (16, 20, 4, 10, 0, 0, 0, 0))).both('pole', (0, (1, .4, .1)))
    A, T = solve(bp, c, frames=[1], dangle=DANGLE)[0]; r.apply(A, T); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    for n, o in obs.items():
        if n == 'Peeky_Inner': continue
        me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); q = bpy.data.objects.new(f'{tag}_{n}', me); me.transform(o.matrix_world)
        if tag == 'edge':        # the head stays behind the curtain: nobody has seen it yet
            import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[v for v in bm.verts if abs(v.co.x) < .30 and v.co.z > 1.45], context='VERTS'); bm.to_mesh(me); bm.free()
        bpy.context.scene.collection.objects.link(q); keep.append(q)
bpy.data.libraries.write(sys.argv[1], set(keep), fake_user=True, compress=True); print('saved', len(keep))
