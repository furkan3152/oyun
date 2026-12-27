"""Peeky in one pose with his real fur, saved for the still pictures of the menu and of the shop page: python peeky_still.py OUT.blend CLIP FRAME [--fur N] [--rec 5] [--head] [--smile 0..1] [--jaw 0..1]
--head: strands only where the head and the hands are (the rest of him is in the dark)."""
import sys, os, argparse
a = argparse.ArgumentParser(); a.add_argument('out'); a.add_argument('clip'); a.add_argument('frame', type=int); a.add_argument('--fur', type=int, default=0); a.add_argument('--rec', type=float, default=5.); a.add_argument('--head', action='store_true'); a.add_argument('--smile', type=float, default=0.); a.add_argument('--jaw', type=float, default=0.); q = a.parse_args(); sys.argv = sys.argv[:1]
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '../chars_monsters'))
import peeky_preview as P, bpy, numpy as np
from mathutils import Vector
ob, obs = P.load(rec=q.rec); P.pose(ob, q.clip, q.frame); P.shape(obs, lens_iris=.25, smile_wide=q.smile, jaw_open=q.jaw); bpy.context.view_layer.update(); EYE = None
dg = bpy.context.evaluated_depsgraph_get()
for n, o in obs.items():
    e = o.evaluated_get(dg); m = e.to_mesh(); v = np.zeros(len(m.vertices) * 3, np.float32); m.vertices.foreach_get('co', v); v = v.reshape(-1, 3) @ np.array(e.matrix_world)[:3, :3].T + np.array(e.matrix_world)[:3, 3]; print(n, len(v), v.min(0).round(2), v.max(0).round(2))
    if n == 'Peeky_Eyes': EYE = v.mean(0)
    for i, w in enumerate(o.data.materials):
        k = [x for f in m.polygons if f.material_index == i for x in f.vertices]
        if w.name.startswith('r_rec') and k: print('RED LIGHT', v[k].mean(0).round(3), 'of', n)
    e.to_mesh_clear()
if q.fur: P.fur(obs['Peeky_Fur'], q.fur, width=.00034, box_=(EYE + (0, .2, -.25), .74) if q.head else None)
for o in list(bpy.data.objects):
    if o.type in ('CAMERA', 'LIGHT'): bpy.data.objects.remove(o)
bpy.ops.wm.save_as_mainfile(filepath=q.out, compress=True); print('SAVED', q.out, os.path.getsize(q.out) // 1024, 'KB', [o.name for o in bpy.data.objects])
