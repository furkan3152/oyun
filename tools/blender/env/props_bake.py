"""Static props of layout.json (or tools/world/props.json) as occluders and bouncers for the bake: flat mean colours, no textures. Paper that lies on the floor stays out: it bakes black under itself, and is a hole in the floor as soon as it is moved."""
import os, json, math, bpy, numpy as np
from mathutils import Matrix
from lib import blend
from lib.arch import L
P = blend.ART + '/Props'; LIB = {}
def items():
    f = blend.ROOT + '/tools/world/props.json'; a = L.get('props') or (json.load(open(f)) if os.path.exists(f) else []); a = a.get('props', a) if isinstance(a, dict) else a
    return [p for p in a if not p.get('dynamic') and p.get('era', 'now') != '1996' and not set(p.get('extra') or {}) & {'alias', 'start', 'rides', 'swap'} and max(p.get('size') or [1]) >= .3 and (p.get('size') or [1, 1])[1] >= .06 and os.path.exists(f"{P}/Models/{p['type']}.fbx")]
def mat(name, D):
    n = 'PB_' + name
    if n in bpy.data.materials: return bpy.data.materials[n]
    d = D.get(name, {}); c = d.get('baseColor', '#808080'); c = '#' + c.lstrip('#')[:6]; m = bpy.data.materials.new(n); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); o = nt.nodes.new('ShaderNodeOutputMaterial'); b = nt.nodes.new('ShaderNodeBsdfDiffuse'); b.inputs[0].default_value = (*[v * .7 for v in blend.lin(c)], 1); nt.links.new(b.outputs[0], o.inputs[0]); m.cycles.emission_sampling = 'NONE'; return m
def lib(t, D):
    if t not in LIB:
        old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f'{P}/Models/{t}.fbx', use_manual_orientation=True, axis_forward='-Z', axis_up='Y'); new = [o for o in bpy.data.objects if o not in old]; bpy.context.view_layer.update(); R = Matrix.Rotation(math.pi, 4, 'Z'); r = []
        for o in new:
            if o.type == 'MESH':
                me = o.data.copy(); me.transform(R @ o.matrix_world)
                for i, s in enumerate(o.material_slots): me.materials[i] = mat((s.material.name if s.material else 'x').split('.')[0], D)
                r.append(me)
        for o in new: bpy.data.objects.remove(o)
        LIB[t] = r
    return LIB[t]
def place(zones):
    D = json.load(open(P + '/materials.json'))['materials'] if os.path.exists(P + '/materials.json') else {}; LIB.clear(); n = 0
    for p in items():
        x, y, z = p['pos']; rm = p.get('room') or next((k for k, r in sorted(L['rooms'].items(), key=lambda q: not q[1].get('inside')) if r['rect'][0] <= x <= r['rect'][2] and r['rect'][1] <= z <= r['rect'][3] and r['y'] - .2 <= y < r['y'] + r['h'] + .4), None)
        if rm not in zones: continue
        for me in lib(p['type'], D): o = bpy.data.objects.new('prop_' + p['type'], me); o.matrix_world = Matrix.Translation((x, -z, y)) @ Matrix.Rotation(math.radians(p.get('yaw', 0)), 4, 'Z') @ Matrix.Scale(p.get('scale', 1), 4); bpy.context.scene.collection.objects.link(o); n += 1
    print('props in bake:', n)
