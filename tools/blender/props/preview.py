#!/opt/bl/bin/python
"""Contact sheet: preview.py out.png cache_dir type [type...]  (3/4 view, warm key + cool fill, Cycles + OIDN)"""
import sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy
from mathutils import Vector, Matrix
def load(cache, t, coll=None):
    with bpy.data.libraries.load(f'{cache}/{t}.blend') as (a, b): b.objects = a.objects
    r = bpy.data.objects.new('root_' + t, None); (coll or bpy.context.scene.collection).objects.link(r)
    for o in b.objects: (coll or bpy.context.scene.collection).objects.link(o); o.parent = r
    return r, b.objects
def setup(w=960, h=540, spp=40, exposure=0):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'CPU'; s.cycles.samples = spp; s.cycles.use_denoising = True; s.cycles.denoiser = 'OPENIMAGEDENOISE'; s.render.resolution_x, s.render.resolution_y = w, h; s.render.threads_mode = 'FIXED'; s.render.threads = 2; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'; s.view_settings.exposure = exposure; s.cycles.max_bounces = 6; s.cycles.transparent_max_bounces = 12; s.cycles.sample_clamp_indirect = 4; return s
def area(loc, tgt, size, power, col):
    l = bpy.data.lights.new('a', 'AREA'); l.size = size; l.energy = power; l.color = col; o = bpy.data.objects.new('a', l); bpy.context.scene.collection.objects.link(o); o.location = loc; o.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
def cam(loc, tgt, lens=40):
    c = bpy.data.cameras.new('c'); c.lens = lens; o = bpy.data.objects.new('c', c); bpy.context.scene.collection.objects.link(o); o.location = loc; o.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); bpy.context.scene.camera = o; return o
if __name__ == '__main__':
    out, cache, types = sys.argv[1], sys.argv[2], sys.argv[3:]; yaw = float(os.environ.get('YAW', 22)); bpy.ops.wm.read_factory_settings(use_empty=True); s = setup(int(os.environ.get('W', 1280)), int(os.environ.get('H', 720)), int(os.environ.get('SPP', 32)))
    items = []
    for t in types:
        r, obs = load(cache, t); bpy.context.view_layer.update(); lo = Vector((9, 9, 9)); hi = -lo
        for o in obs:
            for c in o.bound_box: q = o.location + Vector(c); lo = Vector(map(min, lo, q)); hi = Vector(map(max, hi, q))
        items.append((r, hi - lo))
    # rows: tall at the back
    asp = 16 / 9; tot = sum(max(d.x, .1) * 1.18 + .06 * max(d) for _, d in items); rows = max(1, int(os.environ.get('ROWS', 0)) or round(math.sqrt(tot * .45 / max(.3, max(d.z for _, d in items))))) ; items.sort(key=lambda i: -i[1].z); per = tot / rows; L = [[]]; w = 0
    for it in items:
        dw = max(it[1].x, it[1].y * .6, .05) * 1.15 + .05 * max(it[1])
        if w + dw > per * 1.12 and len(L) < rows: L.append([]); w = 0
        L[-1].append((it, dw)); w += dw
    y = 0; W = max(sum(d for _, d in r) for r in L); ymin = 0
    for r in L:
        dep = max(i[1].y for i, _ in r); x = -sum(d for _, d in r) / 2; y -= dep / 2
        for (o, d), dw in r: o.location = (x + dw / 2, y, 0); o.rotation_euler.z = math.radians(-yaw if 0 else yaw); x += dw
        y -= dep / 2 + .25 * max(.12, dep) + .25 * max(i[1].z for i, _ in r) * .35
    D = -y; top = max(i[1].z for i, _ in L[0])
    me = bpy.data.meshes.new('f'); g = 60; me.from_pydata([(-g, -g, 0), (g, -g, 0), (g, g, 0), (-g, g, 0)], [], [(0, 1, 2, 3)]); f = bpy.data.objects.new('f', me); s.collection.objects.link(f); m = bpy.data.materials.new('floor'); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (.16, .17, .2, 1); b.inputs['Roughness'].default_value = .45; me.materials.append(m)
    wd = bpy.data.worlds.new('w'); s.world = wd; wd.use_nodes = True; wd.node_tree.nodes['Background'].inputs[0].default_value = (.10, .13, .2, 1); wd.node_tree.nodes['Background'].inputs[1].default_value = .8
    c = Vector((0, -D * .42, top * .38)); S = max(W, (D * .55 + top) * asp); k = S * S
    area(c + Vector((-S * .7, -S * .6, S * .9)), c, S * .5, k * 26, (1, .88, .72)); area(c + Vector((S * .8, -S * .3, S * .5)), c, S * .6, k * 7, (.6, .75, 1)); area(c + Vector((S * .2, S * .8, S * .7)), c, S * .4, k * 16, (1, .8, .55))
    e = math.radians(float(os.environ.get('EL', 18))); o = cam(c + Vector((0, -S * math.cos(e), S * math.sin(e))), c, 50); co = []; bpy.context.view_layer.update()
    for (r, _) in items:
        for q in r.children: co += [v for k in q.bound_box for v in (q.matrix_world @ Vector(k))]
    loc, _ = o.camera_fit_coords(bpy.context.evaluated_depsgraph_get(), co); o.location = Vector(loc) + (Vector(loc) - c) * .03; s.render.filepath = out; bpy.ops.render.render(write_still=True)
