#!/opt/bl/bin/python
"""Full, near, far and shade beside each other, by the light of one lamp: lighter_look.py out.png DIR type ...      DIR holds what lighter.py wrote. SPP, W, YAW, ONLY="full near" from the environment."""
import sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy, lib, preview, mats, json
from mathutils import Vector
from lighter import ART, MAT_FAR
J = json.load(open(ART + '/materials.json'))['materials']; J['mat_far'] = MAT_FAR
def main():
    out, d, types = sys.argv[1], sys.argv[2], sys.argv[3:]; e = os.environ; only = e.get('ONLY', 'full near far shade').split(); yaw = math.radians(float(e.get('YAW', 25))); bpy.ops.wm.read_factory_settings(use_empty=True); f = d + '/light.json'
    if os.path.exists(f): J.update(json.load(open(f))['materials'])
    mats.MATS.update(J); s = preview.setup(int(e.get('W', 1400)), 600, int(e.get('SPP', 12))); y = 0.; W = 0; rows = []
    for t in types:
        x = 0.; row = []
        for k in only:
            p = f'{ART}/Models/{t}.fbx' if k == 'full' else f'{d}/{t}_{k}.fbx'
            if not os.path.exists(p): continue
            was = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=p, colors_type='LINEAR'); new = [o for o in bpy.data.objects if o not in was and o.type == 'MESH']; bpy.context.view_layer.update(); r = bpy.data.objects.new('r', None); s.collection.objects.link(r); lo, hi = Vector((9, 9, 9)), Vector((-9, -9, -9))
            raw = {m: m.name.split('.')[0] for o in new for m in o.data.materials}
            for m in raw:
                if not m.get('ours'): m.name = 'raw ' + m.name
            for o in new:
                for i, m in enumerate(o.data.materials): n = raw[m]; g = lib.material((n if n in J else 'mat_pal_plastic') if k != 'shade' else 'mat_far'); g['ours'] = 1; o.data.materials[i] = g
                for a, b in zip(o.data.color_attributes, ['AO']): a.name = b
                for a, b in zip(list(o.data.uv_layers), ['UV0', 'UV1']): a.name = b
                for c in o.bound_box: q = o.matrix_world @ Vector(c); lo = Vector(map(min, lo, q)); hi = Vector(map(max, hi, q))
                m = o.matrix_world.copy(); o.parent = r; o.matrix_world = m
            z = hi - lo; w = abs(z.x * math.cos(yaw)) + abs(z.y * math.sin(yaw)); r.rotation_euler.z = yaw; row.append((r, x + w / 2, z)); x += w * 1.08
        dep = max(abs(z.y * math.cos(yaw)) + abs(z.x * math.sin(yaw)) for _, _, z in row); rows.append((row, x, dep, max(z.z for _, _, z in row)))
    W = max(x for _, x, _, _ in rows); y = 0
    for row, x, dep, h in rows:
        k = W / x; y -= h * k * 1.12
        for r, a, z in row: r.scale = (k,) * 3; r.location = (a * k - W / 2, 0, y)
    lam = bpy.data.worlds.new('w'); s.world = lam; lam.use_nodes = True; lam.node_tree.nodes['Background'].inputs[0].default_value = (.35, .4, .5, 1); lam.node_tree.nodes['Background'].inputs[1].default_value = .7; H = -y
    preview.area((-W * .5, -W * 1.1, W * .5 - H / 2), (0, 0, -H / 2), W * .3, W * W * 34, (1, .9, .76)); c = bpy.data.cameras.new('c'); c.type = 'ORTHO'; c.ortho_scale = max(W, 1e-3) * 1.02; o = bpy.data.objects.new('c', c); s.collection.objects.link(o); el = math.radians(12); mid = Vector((0, 0, -H * .5 + H * .03)); o.location = mid + Vector((0, -math.cos(el), math.sin(el))) * W * 3; o.rotation_euler = (mid - o.location).to_track_quat('-Z', 'Y').to_euler(); s.camera = o; c.clip_end = 1000
    s.render.resolution_y = min(2000, int(s.render.resolution_x * H * 1.08 / W)); 
    if s.render.resolution_y > s.render.resolution_x: c.ortho_scale = W * 1.02 * s.render.resolution_y / s.render.resolution_x
    if s.render.resolution_y == 2000: c.ortho_scale = H * 1.08
    s.cycles.max_bounces = 2; s.render.filepath = out; bpy.ops.render.render(write_still=True)
main()
