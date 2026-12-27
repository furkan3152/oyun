"""Proof frames. Shoots a view once with every lamp in its own light group, then develops any beat or state from it with the numbers of lighting.json: two baked layers as factors, realtime lamps without bounce, ambient on the albedo, fog, light shafts and the URP post chain of post.py.
  /opt/bl/bin/python render.py shoot street 960 540 20      (Cycles, slow)
  /opt/bl/bin/python render.py develop street [c1.09 c1.12 ...]   (seconds)"""
import json, math, os, re, sys, time, glob
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np
import rig, field, post
from field import lin, hexof
from views import V
SCR = os.environ.get('OW_SCRATCH', '/tmp/claude-0/s/282951432626/scratchpad/malllogic'); OUT = SCR + '/light/shots'; os.makedirs(OUT, exist_ok=True)
OLD = json.load(open(HERE + '/old_rooms.json')); BOOST = 12.
EM = dict(emi_em_exit=('sign', 1.5), emi_em_strip=('sign', .16), emi_em_lamp=('head', 8.), emi_em_red=(None, 0), emi_em_candle=('candles_altar', 6.), emi_sky=(None, 0))   # emergency parts of the room models
def rooms_of(J, v): return sorted({z for z in v['zones'] + v.get('stand', [])})
def layers(J, v, b, st, tag=''):
    """{group: level} for one development. Groups: main:<zone>, sign, <lamp id>, pool:<zone>:<gang>, pool:<zone>:<branch>, head"""
    e = J['beats'].get(b); s = J['states'][st]; R = rooms_of(J, v); G = {}
    for z in R:
        if z not in J['zones']: continue
        r = rig.of(J, st, z, b)
        if r['main'] > .004: G['main:' + z] = r['main']
        if r['main'] >= .3: G['lens:' + z] = min(1., r['main'])
        if r['main'] < 1:
            for g in r['gangs']: G[f'pool:{z}:{g}'] = 1.
            for x in r.get('branches', []): G[f'pool:{z}:{x}'] = 1.
    if s['battery']['sign']: G['sign'] = s['battery']['sign']
    if s['battery']['heads']: G['head'] = s['battery']['heads']
    if s['sky']['glass']['level']: G['roofglass'] = 1.
    for i, x in (e['lamps'] if e else {}).items(): G[i] = x
    for i, y in v.get('extra', {}).get(b or st, {}).items(): G[i] = y
    for i in v.get('without', {}).get(b or st, []): G.pop(i, None)
    for i, y in v.get('variants', {}).get(tag.partition('+')[2], {}).items(): G[i] = y
    return {k: y for k, y in G.items() if y}
def split(x):
    """'c2.06', 'c4.05/generator' or 'state:cut' -> beat, state"""
    if x.startswith('state:'): return None, x[6:].partition('+')[0]
    b, _, s = x.partition('+')[0].partition('/'); return b, s or None
def shoot(name, w=480, h=270, spp=12):
    import bpy, stage as S
    from mathutils import Vector
    J = rig.load(); v = V[name]; t0 = time.time(); S.reset(); sc = bpy.context.scene; LY = S.L; D = [split(x) for x in v['develop']]; need = {}
    for b, st in D:
        st = st or J['beats'][b]['state']
        for g, x in layers(J, v, b, st).items(): need[g] = max(need.get(g, 0), x)
    for z in v['zones']: S.zone(z)
    for z in v.get('stand', []): S.standin(z)
    n = S.props(rooms_of(J, v), v['eye'], v.get('far', 30), v.get('skip', ())); print('props', n, round(time.time() - t0), 's', flush=True)
    for f in v.get('people', []): S.figure(*f[:3], **(f[3] if len(f) > 3 else {}))
    for kind, P in v.get('crowd', []): S.crowd(kind, P)
    if v.get('build'): v['build'](S, S.L)
    vl = bpy.context.view_layer; vl.cycles.denoising_store_passes = True; vl.use_pass_z = True; made = {}
    def group(g):
        k = 'g%02d' % len(made) if g not in made else made[g]
        if g not in made: vl.lightgroups.add(name=k); made[g] = k
        return k
    bg = S.bg(); bg.inputs[1].default_value = 0
    # emissive parts of the room models go with their layer
    cols = {}
    for o in [o for c in bpy.data.collections if c.name[:2] in ('Z_', 'pr') for o in c.objects if o.type == 'MESH']:
        em = [i for i, m in enumerate(o.data.materials) if m and m.get('estr')]
        if not em: continue
        z = o.users_collection[0].name[2:] if o.users_collection[0].name.startswith('Z_') else None; parts = {}
        for i in em:
            m = o.data.materials[i]; ly = m.get('layer', 'prop'); g = ('lens:' + z if ly == 'main' else EM.get(m.name.split('.')[0], (None, 0))[0]) if z else v.get('lit', {}).get(re.sub(r'\.\d{3}$', '', o.name[2:])); parts.setdefault(g, []).append(i)
        for g, ix in parts.items():
            for i in ix:
                m = o.data.materials[i]; k = m.name + '|' + str(g)
                if k not in cols:
                    c = m.copy(); b = next((x for x in c.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'), None); cols[k] = c
                    if b: b.inputs['Emission Strength'].default_value = (EM[m.name.split('.')[0]][1] * (BOOST / 2 if g == 'sign' else 1) if m.name.split('.')[0] in EM else min(m['estr'], 5.)) if g in need else 0.
                    c.cycles.emission_sampling = 'NONE'
        for g, ix in parts.items():
            if len(parts) > 1 or z:
                me = o.data.copy(); import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index not in ix], context='FACES'); bm.to_mesh(me); bm.free()
                for i in ix: me.materials[i] = cols[o.data.materials[i].name + '|' + str(g)]
                q = bpy.data.objects.new(o.name + '_em', me); q.matrix_world = o.matrix_world; o.users_collection[0].objects.link(q)
            else:
                q = o
                if o.data.users > 1: o.data = o.data.copy()
                for i in ix: o.data.materials[i] = cols[o.data.materials[i].name + '|' + str(g)]
            if g in need: q.lightgroup = group(g)
        if len(parts) > 1 or z:
            me = o.data = o.data.copy() if o.data.users > 1 else o.data; import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in em], context='FACES'); bm.to_mesh(me); bm.free()
    LC = S.coll('lamps')
    for g, pts, hx, k in v.get('glows', []):
        if g in need: o = S.quad('glow_' + g, pts, S.glow('q_' + g + hx + str(k), lin(hx), k * (min(max(BOOST / J['lamps'][g]['intensity'], .05), 40) if g in J['lamps'] else 1)), 'lamps'); o.lightgroup = group(g); o.visible_shadow = o.visible_diffuse = False
    def put(l, g, watts=None, bounce=False, soft=.045, lens=True, k=1.):
        spot = bool(l.get('angle')); d = bpy.data.lights.new(l['id'], 'SPOT' if spot else 'POINT'); d.energy = (39.48 * l['i'] if watts is None else watts) * k; d.color = l['col']; d.shadow_soft_size = soft; d.use_shadow = True; d.cycles.max_bounces = 1024 if bounce else 0
        if spot: d.spot_size = math.radians(min(l['angle'], 178)); d.spot_blend = min(1, 1.15 * (1 - math.tan(math.radians(l['inner'] / 2)) / math.tan(math.radians(min(l['angle'], 176) / 2))))
        o = bpy.data.objects.new(l['id'], d); LC.objects.link(o); o.location = S.P2(l['pos']); o.lightgroup = group(g)
        if spot: o.rotation_euler = S.P2(l['dir']).to_track_quat('-Z', 'Y').to_euler()
        f = J['fittings'].get(l.get('fit'), {})
        if lens and f.get('lens') and l.get('fit') in LENS: disc(l, f, group(g), k)
        return o
    LENS = dict(downlight=(.075, .075), bulkhead=(.14, .14), dome=(.1, .1), track=(.05, .05), window_spot=(.055, .055), bay=(.07, .72), batten=(.05, .6), troffer=(.29, .29), panel=(.29, .29), pull_cord=(.06, .06), bare_bulb=(.04, .04), pendant=(.12, .12), cage_lamp=(.05, .05), set_lamp=(.055, .055), salon_lamp=(.05, .05), twin_head=(.07, .07), stage=(.08, .08), follow_spot=(.08, .08), flashlight=(.035, .035), work_lamp=(.1, .07), mirror_light=(.3, .03), hand_lamp=(.05, .05), headlight=(.09, .09), candle=(.012, .012), night_light=(.03, .03), exit_sign=(0, 0), street_lamp=(.2, .2))
    def disc(l, f, g, k):
        a, b = LENS[l['fit']]
        if not a: return
        n = S.glow('lens_' + l['id'], l['col'], f['lens'] * k); d = Vector(S.P2(l.get('dir') or (0, -1, 0))); p = S.P2(l['pos'])
        if l.get('angle'): u = d.orthogonal().normalized(); w_ = d.cross(u).normalized(); c = p - d.normalized() * .004; q = [c + u * a * i + w_ * b * j for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; me = bpy.data.meshes.new('lens'); me.from_pydata([tuple(x) for x in q], [], [(0, 1, 2, 3)])
        else: import bmesh; bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=a); me = bpy.data.meshes.new('lens'); bm.to_mesh(me); bm.free(); [vv.__setattr__('co', vv.co + p) for vv in me.vertices]
        me.materials.append(n); o = bpy.data.objects.new('lens_' + l['id'], me); LC.objects.link(o); o.lightgroup = g; o.visible_shadow = o.visible_diffuse = o.visible_glossy = False
    scale = {}
    for g in need:
        if g.startswith('main:'):
            z = g[5:]; q = J['zones'][z]; r = LY['rooms'][z]; a, c = r['rect'][2] - r['rect'][0], r['rect'][3] - r['rect'][1]; area = 2 * (a * c + (a + c) * r['h']); O = [x for x in OLD.get(z, []) if x[1] == 'm'] if z in v['zones'] else []; f = J['fittings'][q['fit']]
            if O:
                flux = sum(x[8] * ((1 - math.cos(math.radians(x[14] / 2))) / 2 if x[0] == 'S' else 1) for x in O); k = q['bake']['main'] * area * math.pi / (1.7 * max(flux, 1e-3))
                for j, x in enumerate(O):
                    if math.dist(x[2:5], v['eye']) > v.get('far', 30) + 8: continue
                    if x[0] == 'A':
                        d = bpy.data.lights.new('a', 'AREA'); d.shape = 'RECTANGLE'; d.size, d.size_y = max(x[12], .02), max(x[13], .02); d.energy = x[8] * k; d.color = x[9:12]; o = bpy.data.objects.new('a', d); LC.objects.link(o); Z_ = -S.P2(x[5:8]).normalized(); X_ = S.P2(x[15:18]).normalized(); from mathutils import Matrix; M = Matrix((X_, Z_.cross(X_), Z_)).transposed().to_4x4(); M.translation = S.P2(x[2:5]); o.matrix_world = M; o.lightgroup = group(g); o.visible_camera = False
                    else: put(dict(id=f'b{j}', pos=x[2:5], dir=x[5:8], angle=x[14] if x[0] == 'S' else 0, inner=x[14] * .5, col=x[9:12], i=1), g, x[8] * k, True, max(x[12], .03), False)
            else:
                flux = sum(39.48 * f['intensity'] * ((1 - math.cos(math.radians(f['angle'] / 2))) / 2 if f['form'] == 'spot' else 1) for _ in q['lamps']); k = q['bake']['main'] * area * math.pi / (1.7 * max(flux, 1e-3))
                for j, x in enumerate(q['lamps']):
                    l = dict(id=f'{z}m{j}', fit=q['fit'], pos=x['p'], dir=(0, -1, 0), angle=f['angle'] if f['form'] == 'spot' else 0, inner=f['inner'], col=lin(f['hex']), i=f['intensity']); put(l, g, 39.48 * l['i'] * k, True, .06, need[g] >= 1)
            scale[g] = 1.
        elif g.startswith('pool:'):
            _, z, x = g.split(':'); q = J['zones'][z]; f = J['fittings'][q['fit']]; hit = False
            for j, l in enumerate(q['lamps']):
                if (str(l['g']) == x if x.isdigit() else l.get('b') == x) and math.dist(l['p'], v['eye']) < v.get('far', 30) + 8: hit = True; put(dict(id=f'{z}#{j}_{x}', fit=q['fit'], pos=l['p'], dir=(0, -1, 0), angle=f['angle'] if f['form'] == 'spot' else 0, inner=f['inner'], col=lin(f['hex']), i=f['intensity']), g)
            scale[g] = 1.
            if not hit: need[g] = 0
        elif g.startswith('lens:'): scale[g] = 1.
        elif g == 'sign':
            f = J['fittings']['exit_sign']; scale[g] = BOOST / 2
            for x in LY['safety']['exit_signs']:
                p = x['pos']
                if math.dist(p, v['eye']) < v.get('far', 30) + 4 and S.inroom(*[p[0], p[1] - 2.2, p[2]]) in rooms_of(J, v): y = math.radians(x['yaw']); n = (-math.sin(y), 0, -math.cos(y)); put(dict(id=x['id'], pos=[p[0] + n[0] * .3, p[1] - .05, p[2] + n[2] * .3], col=lin(f['hex']), i=f['intensity']), g, None, True, .12, False, BOOST / 2); sign(S, x, group(g), lin(f['hex']), BOOST / 2, f['lens'])
        elif g == 'head':
            scale[g] = 1.; f = J['fittings']['twin_head']
            for i, x in J['heads'].items():
                if x['room'] in rooms_of(J, v): put(dict(id=i, fit='twin_head', pos=[a + b * .12 for a, b in zip(x['pos'], x['dir'])], dir=x['dir'], angle=f['angle'], inner=f['inner'], col=lin(f['hex']), i=f['intensity']), g)
        elif g == 'roofglass':
            scale[g] = 1.; o = S.quad('skyglass', [(-9.4, 14.6, -5.4), (9.4, 14.6, -5.4), (9.4, 14.6, 5.4), (-9.4, 14.6, 5.4)], S.glow('sky', (1, 1, 1), 1.), 'lamps'); o.lightgroup = group(g); o.visible_shadow = o.visible_diffuse = False
        else:
            l = {**rig.light(J, g), **v.get('move', {}).get(g, {})}; k = min(max(BOOST / l['i'], .05), 40); scale[g] = k; put(l, g, None, l['fit'] in ('candle', 'candle_group') and False, dict(moon=.5, sky_glass=1.6, sun=.5, tv_wall=.6, crt=.12, monitor=.2, vending=.35, cabinet=.12, screen_bounce=1.2, door_gap=.3, window_spot=.05, salon_lamp=.09, set_lamp=.08).get(l['fit'], .05), l['fit'] not in ('moon', 'sky_glass', 'sun'), k)
    S.camera(v['eye'], v['look'], v.get('lens', 20)); S.cycles(spp, w, h, 2, 3); sc.cycles.use_denoising = False; sc.cycles.use_adaptive_sampling = False; d = f'{OUT}/{name}'; os.makedirs(d, exist_ok=True); [os.remove(f) for f in glob.glob(d + '/*.exr')]
    ng = bpy.data.node_groups.new('C', 'CompositorNodeTree'); sc.compositing_node_group = ng; sc.render.use_compositing = True; rl = ng.nodes.new('CompositorNodeRLayers'); rl.scene = sc; fo = ng.nodes.new('CompositorNodeOutputFile'); fo.directory = d; fo.file_name = ''; fo.format.media_type = 'IMAGE'; fo.format.file_format = 'OPEN_EXR'; fo.format.color_depth = '16'; fo.format.color_mode = 'RGB'
    for k in made.values():
        dn = ng.nodes.new('CompositorNodeDenoise'); ng.links.new(rl.outputs['Combined_' + k], dn.inputs['Image']); ng.links.new(rl.outputs['Denoising Albedo'], dn.inputs['Albedo']); ng.links.new(rl.outputs['Denoising Normal'], dn.inputs['Normal']); fo.file_output_items.new('RGBA', k); ng.links.new(dn.outputs[0], fo.inputs[k])
    for k, q, t in (('albedo', 'Denoising Albedo', 'RGBA'), ('normal', 'Denoising Normal', 'RGBA'), ('depth', 'Depth', 'FLOAT')): fo.file_output_items.new(t, k); ng.links.new(rl.outputs[q], fo.inputs[k])
    print(name, len(made), 'groups', len(LC.objects), 'lamps', round(time.time() - t0), 's set-up', flush=True); sc.render.filepath = f'{SCR}/light/_{name}.exr'; bpy.ops.render.render(write_still=False); R = {}
    for f in glob.glob(d + '/*.exr'):
        im = bpy.data.images.load(f); im.colorspace_settings.name = 'Non-Color'; a = np.zeros(w * h * im.channels, np.float32); im.pixels.foreach_get(a); a = a.reshape(h, w, im.channels)[::-1]; k = os.path.basename(f)[:-4].lstrip('_'); R[k] = (a[..., 0] if k == 'depth' else a[..., :3]).astype(np.float16 if k != 'depth' else np.float32); bpy.data.images.remove(im); os.remove(f)
    np.savez_compressed(f'{OUT}/{name}.npz', names=json.dumps({g: [k, scale.get(g, 1.)] for g, k in made.items()}), **R); import resource; print(name, 'done', round(time.time() - t0), 's', resource.getrusage(resource.RUSAGE_SELF).ru_maxrss // 1024, 'MB', flush=True)
def sign(S, x, g, col, k, lens):
    p, y = x['pos'], math.radians(x['yaw']); n = (-math.sin(y), -math.cos(y)); t = (n[1], -n[0]); c = (p[0] + n[0] * .03, p[1], p[2] + n[1] * .03); o = S.quad('sign', [(c[0] + t[0] * a, c[1] + b, c[2] + t[1] * a) for a, b in ((-.17, -.085), (.17, -.085), (.17, .085), (-.17, .085))], S.glow('sign', col, lens * k), 'lamps'); o.lightgroup = g; o.visible_shadow = o.visible_diffuse = False
def rays(v, w, h):
    """camera rays in layout space for a small picture"""
    e, l = np.array(v['eye'], float), np.array(v['look'], float); f = l - e; f /= np.linalg.norm(f); r = np.cross(f, (0, 1, 0)); r /= np.linalg.norm(r); u = np.cross(r, f); s = 18 / v.get('lens', 20); X, Y = np.meshgrid(((np.arange(w) + .5) / w - .5) * 2 * s, (.5 - (np.arange(h) + .5) / h) * 2 * s * h / w); d = f + X[..., None] * r + Y[..., None] * u; return e, d
def shaft(v, l, depth, W):
    """light in the air: single scattering of one cone along every camera ray, stopped by walls and slabs"""
    from PIL import Image
    H, Wd = depth.shape; h, w = 45, 80; z = np.asarray(Image.fromarray(depth.astype(np.float32)).resize((w, h), Image.BILINEAR)); e, d = rays(v, w, h); N = 28; out = np.zeros((h, w)); q = np.array(l['pos'], float); a = np.array(l['dir'], float); ln = np.linalg.norm(d, axis=-1); far = np.minimum(z, 40); co, ci = math.cos(math.radians(l['angle'] / 2)), math.cos(math.radians(l['inner'] / 2)); rng = np.random.default_rng(3).random((h, w)); st = far / N
    for i in range(N):
        t = (i + rng) * st; p = e + d * t[..., None]; dv = p - q; d2 = (dv ** 2).sum(-1); c = (dv @ a) / np.sqrt(np.maximum(d2, 1e-6)); k = np.clip((c - co) / max(ci - co, 1e-4), 0, 1) ** 2 * np.clip(1 - (d2 / l['range'] ** 2) ** 2, 0, 1) ** 2 / np.maximum(d2, .5); ii = np.argwhere(k * l['i'] > .004)
        for y, x in ii:
            if W.clear(q, p[y, x]): out[y, x] += k[y, x] * st[y, x] * ln[y, x]
    im = Image.fromarray((out * l['i']).astype(np.float32)).resize((Wd, H), Image.BICUBIC); return np.maximum(np.asarray(im), 0)
def develop(name, what=None, tag='', scale=None):
    J = rig.load(); v = V[name]; Z = np.load(f'{OUT}/{name}.npz', allow_pickle=False); N = json.loads(str(Z['names'])); alb = Z['albedo'].astype(np.float32); nor = Z['normal'].astype(np.float32); dep = np.minimum(Z['depth'], 200.); W = None; res = {}
    room = v.get('room') or next(iter(v['zones'] + v.get('stand', [])))
    for x in what or v['develop']:
        b, st = split(x); st = st or J['beats'][b]['state']; s = J['states'][st]; G = layers(J, v, b, st, x); im = np.zeros_like(alb)
        for g, lv in G.items():
            if g not in N: print('  not shot:', g) if not g.startswith(('pool', 'main', 'lens')) else None; continue
            if g in ('torch', 'phone_torch'): n = J['lamps'][g]['near']; lv *= min(1, max(n['floor'], float(np.percentile(dep[dep.shape[0] * 2 // 5:dep.shape[0] * 4 // 5, dep.shape[1] * 2 // 5:dep.shape[1] * 3 // 5], 25)) / n['full']))
            k, sc = N[g]; q = Z[k].astype(np.float32) * (lv / sc)
            if g.startswith('main:') and lv < 1: q = q * lin(s['tint'])
            if g == 'roofglass': q = Z[k].astype(np.float32) * lin(s['sky']['glass']['hex']) * s['sky']['glass']['level']
            im += q
        a = s['ambient']; up = nor[..., 2:3] * .5 + .5; im += alb * (lin(a['sky']) * up + lin(a['ground']) * (1 - up)) * a['level'] * a['kinds'].get(J['zones'].get(room, {}).get('kind'), 1); tr = J['zones'][room]['trim'] if room in J['zones'] else 0
        im = post.fog(im, dep, s['fog']['hex'], s['fog']['density'] * (s['fog']['service'] if J['zones'].get(room, {}).get('kind') in ('service', 'store') else 1))
        for g, lv in G.items():
            if g in J['lamps'] and J['lamps'][g].get('shaft') and g in N:
                if W is None: W = field.Walls(json.load(open(SCR + '/layout_next.json')))
                l = {**rig.light(J, g, lv), **v.get('move', {}).get(g, {})}; im += shaft(v, l, dep, W)[..., None] * l['col'] * l['shaft']
        y = post.grade(im, s['post'], tr + (J['beats'][b]['ev'] if b else 0)); f = f"{SCR}/light/{name}_{x.replace(':', '_').replace('/', '_')}{tag}.png"; post.save(y, f); m = post.measure(y); res[x] = (f, m); print(f'{name:10s} {x:22s}', m, flush=True)
    return res
if __name__ == '__main__':
    a = sys.argv[1:]
    if a[0] == 'shoot':
        for n in a[1].split(','): shoot(n, *[int(x) for x in a[2:5]])
    else: [develop(n, a[2:] or None) for n in a[1].split(',')]
