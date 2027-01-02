#!/opt/bl/bin/python
"""Renders dressed rooms: the room models of tools/blender/env plus every prop of layout.json, lit by the lights of the room.
usage: rooms.py cache_dir out_dir view[,view...] [--layer main|emer] [--spp N] [--w N] [--exp E]
view = name from tools/blender/env/views.json, or name=zone+zone:ex,ey,ez:tx,ty,tz[:lens] (layout coordinates)"""
import sys, os, json, math, argparse, time
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + '/../../..')
sys.path = [ROOT + '/tools/blender/env'] + [p for p in sys.path if os.path.abspath(p or '.') != HERE]   # both kits have a module called lib
import bpy
from mathutils import Matrix
import preview as env
def mesh_parts(cache, t, lib={}):
    if t not in lib:
        with bpy.data.libraries.load(f'{cache}/{t}.blend') as (a, b): b.objects = a.objects
        lib[t] = [(o.data, o.location.copy()) for o in b.objects if o.type == 'MESH']
    return lib[t]
def dress(cache, zones, layout):
    n = 0; mesh_parts.__defaults__[0].clear(); R = {k: r for k, r in layout['rooms'].items() if k in zones}
    for p in layout['props']:
        x, y, z = p['pos']
        if not any(r['rect'][0] - .1 <= x <= r['rect'][2] + .1 and r['rect'][1] - .1 <= z <= r['rect'][3] + .1 and r['y'] - .2 <= y < r['y'] + 4.6 for r in R.values()): continue
        M = Matrix.Translation((x, -z, y)) @ Matrix.Rotation(math.radians(p['yaw'] + 180), 4, 'Z')
        for me, loc in mesh_parts(cache, p['type']): o = bpy.data.objects.new(p['id'], me); o.matrix_world = M @ Matrix.Translation(loc); bpy.context.scene.collection.objects.link(o); n += 1
    return n
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('cache'); ap.add_argument('out'); ap.add_argument('views'); ap.add_argument('--layer', default='main'); ap.add_argument('--spp', type=int, default=40); ap.add_argument('--w', type=int, default=960); ap.add_argument('--exp', type=float); a = ap.parse_args()
    layout = json.load(open(ROOT + '/game/Assets/StreamingAssets/layout.json')); os.makedirs(a.out, exist_ok=True)
    for vn in a.views.split(',') if '=' not in a.views else a.views.split():
        t0 = time.time()
        if '=' in vn: vn, d = vn.split('='); q = d.split(':'); v = [q[0].split('+'), [float(k) for k in q[1].split(',')], [float(k) for k in q[2].split(',')], float(q[3]) if len(q) > 3 else 20]
        else: v = env.V[vn]
        zones = [z for z in v[0] if os.path.exists(f'{env.CACHE}/{z}.blend')]; env.load(zones); env.glass([z for z in zones if os.path.exists(f'{env.CACHE}/{z}.json')]); n = dress(a.cache, zones, layout); env.setlayer(a.layer)
        env.cycles(a.spp, w=a.w, h=a.w * 9 // 16, bounces=4); env.camera(v); s = bpy.context.scene; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'; s.view_settings.exposure = a.exp if a.exp is not None else dict(main=.45, day=.2, emer=2.6)[a.layer]
        s.render.filepath = f'{a.out}/{vn}.png'; bpy.ops.render.render(write_still=True); print('ROOM', vn, n, 'meshes', f'{time.time() - t0:.0f}s', flush=True)
if __name__ == '__main__': main()
