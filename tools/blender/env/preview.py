"""Cycles previews: python preview.py <view> [--layer main|emer|day] [--spp N] [--baked] [--check] [--night] [--out name] [--exp E]
python preview.py <zone,zone> --at x,y,z,tx,ty,tz[,lens] --out name     the same without an entry in views.json
--check paints holes of the game magenta; --night burns only what burns at night (lighting.json)"""
import sys, os, json, math, argparse, time
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy, numpy as np
from mathutils import Vector
from lib import blend, mats
from lib.arch import L, OTHER, CACHE as _C
CACHE = _C + '/zones'; PV = os.environ.get('ENV_PREVIEWS') or '/tmp/claude-0/s/282951432626/scratchpad/previews'
# view: (zones, eye(x,y,z layout), target, lens mm)
V = json.load(open(HERE + '/views.json'))
def load(zones):
    blend.reset(); S = bpy.context.scene; cols = {}
    for z in zones:
        with bpy.data.libraries.load(f'{CACHE}/{z}.blend') as (s, d): d.objects = list(s.objects)
        c = bpy.data.collections.new(z); S.collection.children.link(c)
        for o in d.objects: c.objects.link(o)
        cols[z] = c
    # merge duplicated materials / images
    for m in list(bpy.data.materials):
        b = m.name.rsplit('.', 1)
        if len(b) == 2 and b[1].isdigit() and b[0] in bpy.data.materials: m.user_remap(bpy.data.materials[b[0]])
    for m in list(bpy.data.images):
        b = m.name.rsplit('.', 1)
        if len(b) == 2 and b[1].isdigit() and b[0] in bpy.data.images: m.user_remap(bpy.data.images[b[0]])
    return cols
def glass(zones, bake=False):
    """architectural glass panes: thin-walled look, shadowless"""
    m = bpy.data.materials.new('glass_pv'); m.use_nodes = True; nt = m.node_tree; N, K = nt.nodes, nt.links; o = next(n for n in N if n.type == 'OUTPUT_MATERIAL'); N.remove(next(n for n in N if n.type == 'BSDF_PRINCIPLED'))
    tr, gl, mx, fr, lp, m2 = (N.new('ShaderNode' + t) for t in ('BsdfTransparent', 'BsdfGlossy', 'MixShader', 'Fresnel', 'LightPath', 'MixShader')); tr.inputs[0].default_value = (.93, .97, .96, 1); gl.inputs['Roughness'].default_value = .02; fr.inputs[0].default_value = 1.35
    K.new(fr.outputs[0], mx.inputs[0]); K.new(tr.outputs[0], mx.inputs[1]); K.new(gl.outputs[0], mx.inputs[2]); K.new(lp.outputs['Is Camera Ray'], m2.inputs[0]); K.new(tr.outputs[0], m2.inputs[1]); K.new(mx.outputs[0], m2.inputs[2]); K.new(m2.outputs[0], o.inputs[0])
    quads = []
    for z in zones:
        j = json.load(open(f'{CACHE}/{z}.json')); quads += [[(p[0], a, p[1]), (q[0], a, q[1]), (q[0], b, q[1]), (p[0], b, p[1])] for p, q, a, b in j['rail_glass']] + j['sky_glass']; st = z
        for g in j['glass']:
            if g[0] == 'esc': quads.append([(x, y, g[2]) for x, y in g[1]])
    for w in L['windows'].values():
        a = w['rect']; quads.append([(a[0], w['y0'], a[1]), (a[2], w['y0'], a[3]), (a[2], w['y1'], a[3]), (a[0], w['y1'], a[1])])
    quads.append([(-4, 0, -3), (4, 0, -3), (4, 0, 3), (-4, 0, 3)])
    v, f = [], []
    for q in quads: f.append(list(range(len(v), len(v) + len(q)))); v += [(p[0], -p[2], p[1]) for p in q]
    me = bpy.data.meshes.new('glass'); me.from_pydata(v, [], f); me.materials.append(m); ob = bpy.data.objects.new('glass', me); bpy.context.scene.collection.objects.link(ob); return ob
MOON = dict(sun=('#7fa2ff', .55, (.35, -1, .42)), sky=('#1d3570', .16)); DAY = dict(sun=('#ffd9a0', 3.2, (.55, -1, .38)), sky=('#ffd8b8', 1.1))
def setlayer(layer, only=None):
    S = bpy.context.scene
    for o in bpy.data.objects:
        if o.type == 'LIGHT' and 'layer' in o: h = o['layer'] != layer; o.hide_render = h; o.hide_viewport = h
    for m in bpy.data.materials:
        if 'layer' in m:
            b = next((n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
            if b: b.inputs['Emission Strength'].default_value = m['estr'] if m['layer'] == layer else 0.
            m.cycles.emission_sampling = 'AUTO' if m['light'] and m['layer'] == layer else 'NONE'
    w = bpy.data.worlds.get('W') or bpy.data.worlds.new('W'); S.world = w; w.use_nodes = True; bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND'); c = dict(main=None, emer=MOON, day=DAY)[layer]
    bg.inputs[0].default_value = (*(blend.lin(c['sky'][0]) if c else (0, 0, 0)), 1); bg.inputs[1].default_value = c['sky'][1] if c else 0
    old = bpy.data.objects.get('SUN')
    if old: bpy.data.objects.remove(old)
    if c:
        d = c['sun'][2]; col = S.collection; o = blend.lamp(dict(kind='sun', pos=(0, 30, 0), color=c['sun'][0], power=c['sun'][1], layer=layer, size=[2.0 if layer == 'emer' else 3], d=d, u=(1, 0, 0)), 0, col); o.name = 'SUN'
def cycles(spp, thr=2, w=960, h=540, bounces=6):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; c = s.cycles; c.samples = spp; c.use_denoising = True; c.denoiser = 'OPENIMAGEDENOISE'; c.use_adaptive_sampling = True; c.adaptive_threshold = .03; c.max_bounces = bounces; c.diffuse_bounces = bounces; c.glossy_bounces = 3; c.transparent_max_bounces = 12; c.caustics_reflective = c.caustics_refractive = False; c.sample_clamp_indirect = 6; c.use_light_tree = True
    s.render.resolution_x, s.render.resolution_y = w, h; s.render.resolution_percentage = 100; s.render.threads_mode = 'FIXED'; s.render.threads = thr
def baked(layer, k=1.0, zones=()):
    """replace every material by emission = albedo * lightmap (what the game shows without real-time lights)"""
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name == 'glass': continue
        z = o.users_collection[0].name; p = f'{CACHE}/lightmaps/{z}_{layer}.exr' if OTHER else f'{blend.ART}/Lightmaps/{z}_{layer}.exr'
        if not os.path.exists(p): continue
        im = bpy.data.images.load(p, check_existing=True); im.colorspace_settings.name = 'Non-Color'
        for i, s in enumerate(o.material_slots):
            n = f'{s.material.name}@{z}'
            m = bpy.data.materials.get(n)
            if not m:
                m = s.material.copy(); m.name = n; nt = m.node_tree; b = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); out = next(x for x in nt.nodes if x.type == 'OUTPUT_MATERIAL'); uv = nt.nodes.new('ShaderNodeUVMap'); uv.uv_map = 'Lightmap'; t = nt.nodes.new('ShaderNodeTexImage'); t.image = im; nt.links.new(uv.outputs[0], t.inputs[0])
                mx = nt.nodes.new('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1; nt.links.new(nt.nodes['ALB'].outputs[2], mx.inputs[6]); nt.links.new(t.outputs[0], mx.inputs[7]); e = nt.nodes.new('ShaderNodeEmission'); nt.links.new(mx.outputs[2], e.inputs[0]); add = nt.nodes.new('ShaderNodeAddShader'); e2 = nt.nodes.new('ShaderNodeEmission')
                if m.get('layer') == layer:
                    l = b.inputs['Emission Color'].links
                    if l: nt.links.new(l[0].from_socket, e2.inputs[0])
                    else: e2.inputs[0].default_value = b.inputs['Emission Color'].default_value
                    e2.inputs[1].default_value = m['estr']
                else: e2.inputs[1].default_value = 0
                gl = nt.nodes.new('ShaderNodeBsdfGlossy'); 
                nt.links.new(e.outputs[0], add.inputs[0]); nt.links.new(e2.outputs[0], add.inputs[1]); nt.links.new(add.outputs[0], out.inputs[0])
            s.material = m
    for o in bpy.data.objects:
        if o.type == 'LIGHT': o.hide_render = True
def check():
    """unlit look at the geometry; back faces magenta (they would be holes in the game)"""
    for o in bpy.data.objects:       # faces that have a twin looking the other way are fine
        if o.type != 'MESH' or not o.data.polygons: continue
        me = o.data; c = np.empty(len(me.polygons) * 3, np.float32); me.polygons.foreach_get('center', c); _, inv, cnt = np.unique(np.round(c.reshape(-1, 3), 3), axis=0, return_inverse=True, return_counts=True); at = me.attributes.new('one', 'FLOAT', 'FACE'); at.data.foreach_set('value', (cnt[inv.ravel()] < 2).astype(np.float32))
    for m in bpy.data.materials:
        if not m.node_tree or 'ALB' not in m.node_tree.nodes: continue
        nt = m.node_tree; N, K = nt.nodes, nt.links; out = next(x for x in N if x.type == 'OUTPUT_MATERIAL'); g = N.new('ShaderNodeNewGeometry'); lw = N.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value = .5; mr = N.new('ShaderNodeMapRange'); mr.inputs[3].default_value = 1.0; mr.inputs[4].default_value = .25; K.new(lw.outputs['Facing'], mr.inputs[0]); e = N.new('ShaderNodeEmission'); K.new(N['ALB'].outputs[2], e.inputs[0]); K.new(mr.outputs[0], e.inputs[1])
        if m.get('estr'): e.inputs[1].default_value = 3
        b = N.new('ShaderNodeEmission'); b.inputs[0].default_value = (1, 0, 1, 1); b.inputs[1].default_value = 3; mx = N.new('ShaderNodeMixShader'); at = N.new('ShaderNodeAttribute'); at.attribute_name = 'one'; mu = N.new('ShaderNodeMath'); mu.operation = 'MULTIPLY'; K.new(g.outputs['Backfacing'], mu.inputs[0]); K.new(at.outputs['Fac'], mu.inputs[1]); K.new(mu.outputs[0], mx.inputs[0]); K.new(e.outputs[0], mx.inputs[1]); K.new(b.outputs[0], mx.inputs[2]); K.new(mx.outputs[0], out.inputs[0])
    for o in bpy.data.objects:
        if o.type == 'LIGHT': o.hide_render = True
def night(zones, gangs=(0,), moon=1.):
    """a quick look at the surfaces by night: the lamps of lighting.json that burn on the night circuit, moon through the roof, signs. Direct light and one bounce"""
    J = json.load(open(blend.ART + '/../StreamingAssets/lighting.json')); S = bpy.context.scene; h = lambda c: blend.lin(c)
    for o in bpy.data.objects:
        if o.type == 'LIGHT': o.hide_render = o.get('layer') != 'emer'
    def spot(p, aim, f, k=1.):
        l = bpy.data.lights.new('n', 'SPOT' if f.get('angle') else 'POINT'); l.color = h(f['hex']); l.energy = f['intensity'] * 4 * math.pi * k; l.shadow_soft_size = .06
        if f.get('angle'): l.spot_size = math.radians(f['angle']); l.spot_blend = .8
        o = bpy.data.objects.new('n', l); S.collection.objects.link(o); o.location = (p[0], -p[2], p[1]); d = Vector((aim[0] - p[0], -(aim[2] - p[2]), aim[1] - p[1])); o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
    for z in zones:
        q = J['zones'].get(z)
        for l in q['lamps'] if q else ():
            if l['g'] in gangs: spot(l['p'], (l['p'][0], l['p'][1] - 3, l['p'][2] + 1e-3), J['fittings'][q['fit']])
    m = J['lamps']['moon_roof']
    if moon and 'concourse_f' in zones: spot(m['pos'], m['aim'], m, moon)
    S.world.node_tree.nodes['Background'].inputs[0].default_value = (*h('#24365c'), 1); S.world.node_tree.nodes['Background'].inputs[1].default_value = .012
def camera(v):
    s = bpy.context.scene; cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(cam); s.camera = cam; e, t = v[1], v[2]; cam.location = (e[0], -e[2], e[1]); cam.rotation_euler = (Vector((t[0], -t[2], t[1])) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = v[3] if len(v) > 3 else 20; cam.data.clip_start = .05; return cam
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('views'); ap.add_argument('--layer', default='main'); ap.add_argument('--spp', type=int, default=32); ap.add_argument('--baked', action='store_true'); ap.add_argument('--check', action='store_true'); ap.add_argument('--props', action='store_true'); ap.add_argument('--out'); ap.add_argument('--exp', type=float); ap.add_argument('--w', type=int, default=960); ap.add_argument('--layout'); ap.add_argument('--night', action='store_true'); ap.add_argument('--gangs', default='0'); ap.add_argument('--at', help='x,y,z,tx,ty,tz[,lens]: own camera, views = zones'); a = ap.parse_args(); last = None
    for vn in a.views.split(','):
        t0 = time.time()
        if a.at: q = [float(x) for x in a.at.split(',')]; v = [a.views.split(','), q[:3], q[3:6], q[6] if len(q) > 6 else 18]; vn = a.out or a.views.replace(',', '_')[:40]
        else: v = V[vn]
        if a.night: a.layer = 'emer'
        if v[0] != last: cols = load([z for z in v[0] if os.path.exists(f'{CACHE}/{z}.blend')]); glass([z for z in v[0] if os.path.exists(f'{CACHE}/{z}.json')]); setlayer(a.layer); last = v[0]; (__import__('props_bake').place(v[0]) if a.props else None); (baked(a.layer) if a.baked else None); (check() if a.check else None); (night(v[0], [int(g) for g in a.gangs.split(',')]) if a.night else None)
        cycles(1 if a.baked or a.check else a.spp, w=a.w, h=a.w * 9 // 16, bounces=2 if a.night else 4); s = bpy.context.scene; camera(v)
        if a.baked or a.check: s.cycles.samples = 6; s.cycles.use_denoising = False; s.cycles.max_bounces = 0; s.world = None
        s.view_settings.view_transform = 'Khronos PBR Neutral' if a.baked else 'AgX'; s.view_settings.look = 'None' if a.baked else 'AgX - Medium High Contrast'; s.view_settings.exposure = a.exp if a.exp is not None else .12 if a.baked else 1.2 if a.night else dict(main=.45, day=.2, emer=2.6)[a.layer]
        s.render.filepath = f'{PV}/{a.out or vn}{"_baked" if a.baked else "_check" if a.check else ""}{"_night" if a.night else "" if a.layer == "main" else "_" + a.layer}.png'; bpy.ops.render.render(write_still=True); print('VIEW', vn, s.render.filepath, f'{time.time() - t0:.0f}s', flush=True)
        if a.at: break
if __name__ == '__main__': main()
