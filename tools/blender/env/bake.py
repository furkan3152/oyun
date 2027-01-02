"""Cycles lightmap bake.  python bake.py [--zones a,b] [--layers main,emer,day] [--samples N] [--size S] [--props 1] [--threads 2]
Output: game/Assets/Art/Lightmaps/<zone>_<layer>.exr  half float RGB, LINEAR, row 0 = top (v=1).
Value = radiance leaving a white (albedo 1) matt surface = irradiance/pi. In the shader: colour = albedo * lm.rgb * scale (scale = 1, stored in manifest)."""
import sys, os, json, time, argparse, math
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np, bpy
from lib import blend, mats, exr
from lib.arch import L, OPEN, OTHER
import preview as PV
CACHE = PV.CACHE; LM = CACHE + '/lightmaps' if OTHER else blend.ART + '/Lightmaps'; os.makedirs(LM, exist_ok=True)
G_ = [n for n, r in L['rooms'].items() if r['storey'] == 'G']; BUILT = lambda n: os.path.exists(f'{CACHE}/{n}.blend')
def neighbours(z):
    N = set()
    for o in list(L['doors'].values()) + list(L['windows'].values()):
        k = o.get('kind', 'window')
        if k in ('metal', 'wood', 'exit', 'lift'): continue          # closed leaves: no light through
        if k == 'window': a = o['rect']; x, zz = (a[0] + a[2]) / 2, (a[1] + a[3]) / 2; ax = 'x' if a[1] == a[3] else 'z'
        else: x, _, zz = o['pos']; ax = o['axis']
        s = []
        for d in (-.3, .3):
            p = (x, zz + d) if ax == 'x' else (x + d, zz); h = [n for n, r in L['rooms'].items() if r['storey'] == o['storey'] and r['rect'][0] < p[0] < r['rect'][2] and r['rect'][1] < p[1] < r['rect'][3]]; h.sort(key=lambda n: not L['rooms'][n].get('inside')); s.append(h[0] if h else 'exterior')
        if z in s: N |= set(s)
    for a, b in OPEN: N |= {a, b} if z in (a, b) else set()
    V = [('concourse_g', 'concourse_f'), ('stairs_g', 'stairs_f'), ('stairs_g', 'stairs_b'), ('home_floor', 'home_stairs')]
    for a, b in V: N |= {a, b} if z in (a, b) else set()
    if z == 'chapel': N |= {'concourse_g', 'concourse_f'}
    if z in ('bellamys', 'toy_kingdom', 'volthouse', 'coffee', 'entrance'): N.add('concourse_f')
    if z == 'concourse_f': N.add('entrance')
    N.discard(z); return sorted(n for n in N if BUILT(n))
SKY = {'concourse_g', 'concourse_f', 'chapel', 'entrance', 'exterior', 'bellamys', 'toy_kingdom', 'volthouse', 'coffee', 'bedroom'}
AVG = {}
def avg(d):
    s = d['set'] if not d.get('etex') else d['etex']
    if s not in AVG:
        p = f'{blend.TEX}/{s}_a.jpg'
        if os.path.exists(p):
            from PIL import Image
            im = np.asarray(Image.open(p).convert('RGB').resize((64, 64)), np.float32) / 255; AVG[s] = (np.where(im <= .04045, im / 12.92, ((im + .055) / 1.055) ** 2.4)).mean((0, 1))
        else: AVG[s] = np.full(3, .7)
    return AVG[s]
def matte(name, layer, target):
    """texture-free bake material: mean albedo; the baked surface itself reads as pure white"""
    base = name.split('.')[0]; k = f'BK_{base}_{int(target)}'
    if k in bpy.data.materials: return bpy.data.materials[k]
    d = mats.M.get(base) or dict(set='x', col='#808080', emi=None, metal=0); m = bpy.data.materials.new(k); m.use_nodes = True; nt = m.node_tree; N, K = nt.nodes, nt.links; N.clear(); o = N.new('ShaderNodeOutputMaterial'); df = N.new('ShaderNodeBsdfDiffuse'); c = np.array(blend.lin(d['col'])) * avg(d) * (.75 if d['metal'] > .5 else 1.); out = df.outputs[0]
    if target:
        lp = N.new('ShaderNodeLightPath'); mx = N.new('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.inputs[6].default_value = (*c, 1); mx.inputs[7].default_value = (1, 1, 1, 1); K.new(lp.outputs['Is Camera Ray'], mx.inputs[0]); K.new(mx.outputs[2], df.inputs[0]); im = N.new('ShaderNodeTexImage'); im.name = 'BAKE'; nt.nodes.active = im
    else: df.inputs[0].default_value = (*c, 1)
    if d['emi'] and d['layer'] == layer and d.get('light', True):
        e = N.new('ShaderNodeEmission'); col = np.array(blend.lin(d['emi'])) * (avg(d) if d.get('etex') else 1); e.inputs[0].default_value = (*col, 1); e.inputs[1].default_value = d['estr']; ad = N.new('ShaderNodeAddShader'); K.new(out, ad.inputs[0]); K.new(e.outputs[0], ad.inputs[1]); out = ad.outputs[0]; m.cycles.emission_sampling = 'FRONT'
    else: m.cycles.emission_sampling = 'NONE'
    K.new(out, o.inputs[0]); return m
def untwin(o, d=.0008):
    """a sheet with two faces in one plane shades itself: both sides would be baked black. For the bake each face moves off the other by less than a millimetre"""
    me = o.data; n = len(me.polygons)
    if not n or len(me.loops) != 3 * n: return 0
    co = np.zeros(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3); vi = np.zeros(3 * n, np.int32); me.loops.foreach_get('vertex_index', vi); v3 = vi.reshape(-1, 3)
    key = np.sort((np.round(co[v3].astype(float), 4) @ np.array([1., 173.3, 29929.7])).round(2), axis=1); _, inv, cnt = np.unique(key, axis=0, return_inverse=True, return_counts=True); f = np.nonzero(cnt[inv.ravel()] > 1)[0]
    if not len(f): return 0
    nr = np.zeros(3 * n, np.float32); me.polygons.foreach_get('normal', nr); nr = nr.reshape(-1, 3); cn = np.zeros(9 * n, np.float32); me.corner_normals.foreach_get('vector', cn); base = len(me.vertices); me.vertices.add(3 * len(f))
    allc = np.concatenate([co, (co[v3[f]] + nr[f][:, None] * d).reshape(-1, 3)]); me.vertices.foreach_set('co', allc.ravel()); v3[f] = base + np.arange(3 * len(f)).reshape(-1, 3); me.loops.foreach_set('vertex_index', v3.ravel()); me.update(calc_edges=True); me.normals_split_custom_set(cn.reshape(-1, 3)); return len(f)
def seal(loaded):
    """closed dark boxes in place of rooms that are not loaded, so no sky leaks through their doors"""
    v, f = [], []
    for n, r in L['rooms'].items():
        if n in loaded or r.get('inside') in loaded: continue
        kids = [L['rooms'][k]['rect'] for k in loaded if L['rooms'].get(k, {}).get('inside') == n]
        if kids:      # a room around a loaded one: its box would lie in our floor and ceiling, so only the doors between the two are shut
            for o in L['doors'].values():
                ax = o['axis'] == 'x'; px, py, pz = o['pos']; w = o['w'] / 2 + .15
                for q in kids:
                    e = next((k for k in ((q[1], q[3]) if ax else (q[0], q[2])) if abs((pz if ax else px) - k) < .05), None)
                    if e is None or abs(py - r['y']) > .1 or not ((q[0] if ax else q[1]) < (px if ax else pz) < (q[2] if ax else q[3])): continue
                    c = e + (.125 if e in (q[3], q[2]) and e == (q[3] if ax else q[2]) else -.125); b = len(v); v += [(px - w, -c, py), (px + w, -c, py), (px + w, -c, py + o['h'] + .15), (px - w, -c, py + o['h'] + .15)] if ax else [(c, -(pz - w), py), (c, -(pz + w), py), (c, -(pz + w), py + o['h'] + .15), (c, -(pz - w), py + o['h'] + .15)]; f.append((b, b + 1, b + 2, b + 3))
            continue
        x0, z0, x1, z1 = r['rect']; y0, y1 = r['y'], r['y'] + r['h']; b = len(v); v += [(x, -z, y) for y in (y0, y1) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))]
        f += [(b, b + 1, b + 2, b + 3), (b + 4, b + 5, b + 6, b + 7)]
        for i, (p, q, c, a0, a1) in enumerate((((x0, z0), (x1, z0), z0, x0, x1), ((x1, z0), (x1, z1), x1, z0, z1), ((x1, z1), (x0, z1), z1, x0, x1), ((x0, z1), (x0, z0), x0, z0, z1))):
            ax = 'x' if i % 2 == 0 else 'z'
            shared = any(n2 in loaded and r2['storey'] == r['storey'] and ((c in (r2['rect'][1], r2['rect'][3]) and min(a1, r2['rect'][2]) > max(a0, r2['rect'][0])) if ax == 'x' else (c in (r2['rect'][0], r2['rect'][2]) and min(a1, r2['rect'][3]) > max(a0, r2['rect'][1]))) for n2, r2 in L['rooms'].items())
            if not shared: j = (i + 1) % 4; f.append((b + i, b + j, b + 4 + j, b + 4 + i))
    if not v: return
    me = bpy.data.meshes.new('seal'); me.from_pydata(v, [], f); m = bpy.data.materials.new('seal'); m.use_nodes = True; next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (.12, .11, .1, 1); me.materials.append(m); o = bpy.data.objects.new('seal', me); bpy.context.scene.collection.objects.link(o)
def dilate(a, m, n=6):
    a, m = a.copy(), m.copy()
    for _ in range(n):
        acc = np.zeros_like(a); w = np.zeros(m.shape, np.float32)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1)):
            k = 1. if dx * dy == 0 else .6; mm = np.roll(m, (dy, dx), (0, 1)); acc += np.roll(a, (dy, dx), (0, 1)) * mm[..., None] * k; w += mm * k
        g = (~m) & (w > 0); a[g] = acc[g] / w[g][:, None]; m |= g
    return a, m
def denoise(a, nrm=None):
    """OIDN through the compositor. a HxWx3 float bottom-up"""
    h, w, _ = a.shape; S = bpy.data.scenes.new('DN')
    def im(n, x): i = bpy.data.images.new(n, w, h, alpha=False, float_buffer=True, is_data=True); i.pixels.foreach_set(np.dstack([x, np.ones((h, w), np.float32)]).astype(np.float32).ravel()); i.update(); i.pack(); return i
    t = bpy.data.node_groups.new('DN', 'CompositorNodeTree'); S.compositing_node_group = t; t.interface.new_socket('Image', in_out='OUTPUT', socket_type='NodeSocketColor'); go = t.nodes.new('NodeGroupOutput'); src = t.nodes.new('CompositorNodeImage'); src.image = im('dn_c', a); d = t.nodes.new('CompositorNodeDenoise')
    d.inputs['HDR'].default_value = True; t.links.new(src.outputs[0], d.inputs['Image'])
    if nrm is not None: q = t.nodes.new('CompositorNodeImage'); q.image = im('dn_n', nrm); t.links.new(q.outputs[0], d.inputs['Normal']); q2 = t.nodes.new('CompositorNodeImage'); q2.image = im('dn_a', np.abs(nrm) * .5 + .3); t.links.new(q2.outputs[0], d.inputs['Albedo'])
    t.links.new(d.outputs[0], go.inputs[0]); S.render.resolution_x, S.render.resolution_y = w, h; S.render.resolution_percentage = 100; S.render.use_compositing = True; S.render.engine = 'BLENDER_WORKBENCH'; S.view_settings.view_transform = 'Raw' if 'Raw' in [i.identifier for i in S.view_settings.bl_rna.properties['view_transform'].enum_items] else 'Standard'
    S.render.image_settings.file_format = 'OPEN_EXR'; S.render.image_settings.color_mode = 'RGB'; S.render.image_settings.color_depth = '32'; p = f'{CACHE}/dn_{os.getpid()}.exr'; S.render.filepath = p; cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); S.collection.objects.link(cam); S.camera = cam
    bpy.ops.render.render(write_still=True, scene=S.name); r = bpy.data.images.load(p); r.colorspace_settings.name = 'Non-Color'; o = np.zeros(w * h * 4, np.float32); r.pixels.foreach_get(o); os.remove(p); bpy.data.scenes.remove(S); return o.reshape(h, w, 4)[..., :3]
def bake(z, layers, a):
    t0 = time.time(); J = json.load(open(f'{CACHE}/{z}.json')); size = (a.size or J['size']) // a.div; nb = neighbours(z) if not a.alone else []
    cols = PV.load([z] + nb); S = bpy.context.scene; S.collection.children  # noqa
    objs = [o for o in cols[z].objects if o.type == 'MESH']; bpy.context.view_layer.update()
    tw = sum(untwin(o) for c_ in cols.values() for o in c_.objects if o.type == 'MESH' and o.data.users == 1)
    if tw: print('UNTWIN', z, tw, flush=True)
    for o in bpy.data.objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1: bpy.ops.object.join()
    tgt = bpy.context.view_layer.objects.active; tgt.data.uv_layers['Lightmap'].active = True; tgt.data.uv_layers['Lightmap'].active_render = True
    if z not in ('exterior', 'bedroom'): seal([z] + nb)
    if a.props:
        import props_bake; props_bake.place([z] + nb)
    orig = {o.name: [s.material.name.split('.')[0] for s in o.material_slots] for o in bpy.data.objects if o.type == 'MESH' and o.name != 'seal' and not o.name.startswith('prop_')}
    PV.cycles(a.samples, a.threads, bounces=a.bounces); c = S.cycles; c.use_denoising = False; c.use_adaptive_sampling = False; c.sample_clamp_indirect = 4; c.max_bounces = a.bounces; c.transparent_max_bounces = 2; c.blur_glossy = 1
    S.render.bake.use_pass_direct = S.render.bake.use_pass_indirect = True; S.render.bake.use_pass_color = False; S.render.bake.margin = 0; S.render.bake.use_clear = True; S.render.bake.target = 'IMAGE_TEXTURES'
    im = bpy.data.images.new('LM', size, size, alpha=True, float_buffer=True, is_data=True); buf = np.zeros(size * size * 4, np.float32)
    def run(kind, spp):
        c.samples = spp; bpy.ops.object.select_all(action='DESELECT'); tgt.select_set(True); bpy.context.view_layer.objects.active = tgt; im.generated_color = (0, 0, 0, 0); bpy.ops.object.bake(type=kind, use_clear=True, margin=0); im.pixels.foreach_get(buf); r = buf.reshape(size, size, 4); return r[..., :3].copy(), r[..., 3] > .5
    nrm = None
    for ly in layers:
        t1 = time.time(); PV.setlayer(ly)
        if z not in SKY or ly == 'emer' and z != 'exterior':        # the moon is a real lamp of the game: baked indoors it only paints everything navy
            S.world.node_tree.nodes['Background'].inputs[1].default_value = 0
            if bpy.data.objects.get('SUN'): bpy.data.objects.remove(bpy.data.objects['SUN'])
        for m in [m for m in bpy.data.materials if m.name.startswith('BK_')]: bpy.data.materials.remove(m)
        for o in bpy.data.objects:
            if o.name in orig:
                for i, s in enumerate(o.material_slots): s.material = matte(orig[o.name][i], ly, o == tgt)
        for s in tgt.material_slots: s.material.node_tree.nodes['BAKE'].image = im
        if nrm is None: n, mk = run('NORMAL', 1); nrm = n * 2 - 1
        raw, mask = run('DIFFUSE', a.samples * (2 if ly == 'emer' and a.samples < 48 else 1)); f, _ = dilate(raw, mask, 8); dn = denoise(np.minimum(f, 60), dilate(nrm, mask, 8)[0]) if not a.raw else f
        out, m2 = dilate(np.maximum(dn, 0), mask, 6); out[~m2] = np.median(out[mask], 0) if mask.any() else 0; out[~mask & m2] = dilate(np.where(mask[..., None], dn, 0), mask, 6)[0][~mask & m2]
        os.makedirs(CACHE + '/raw', exist_ok=True); np.save(f'{CACHE}/raw/{z}_{ly}.npy', out[::-1].astype(np.float16)); finish(z, ly); q = out[mask].mean(1); print(f'BAKED {z}_{ly} {size}px spp={c.samples} mean={q.mean():.3f} p50={np.median(q):.3f} p99={np.percentile(q, 99):.2f} max={q.max():.1f} {os.path.getsize(f"{LM}/{z}_{ly}.exr") / 1e6:.1f}MB {time.time() - t1:.0f}s cpu={time.process_time():.0f}', flush=True)
def grade(x, g):
    """gain.json entry: number, or {target | gain, sat, rgb, lift, pivot, knee, top}: exposure (target = mean of the texels clipped at 6x the median-bright level), saturation, white balance, shadow lift below pivot (l*(l/pivot)^-lift), soft shoulder from knee towards top"""
    if not isinstance(g, dict): return x * g
    lum = lambda q: q @ np.array([.2126, .7152, .0722], np.float32)
    if 'target' in g and 'gain' not in g: q = lum(x); g = {**g, 'gain': float(np.clip(g['target'] / max(float(np.minimum(q, 6 * q.mean()).mean()), 1e-5), .3, g.get('max', 12)))}
    x = x * g.get('gain', 1); y = lum(x)[..., None]; x = np.maximum(y + (x - y) * g.get('sat', 1), 0) * np.array(g.get('rgb', (1, 1, 1)), np.float32); l = np.maximum(x @ np.array([.2126, .7152, .0722], np.float32), 1e-6); m = l.copy(); pv, li, k, top = g.get('pivot', .5), g.get('lift', 0), g.get('knee', 2.), g.get('top', 5.)
    if li: m = np.where(m < pv, m * ((m + pv * .004) / pv) ** -li, m)
    m = np.where(m > k, k + (m - k) / (1 + (m - k) / (top - k)), m); return x * (m / l)[..., None]
PLAN = {}
def plan(z):
    """mean of the finished map as the lighting plan wants it"""
    if not PLAN: PLAN.update({k: v['bake']['main'] for k, v in json.load(open(blend.ART + '/../StreamingAssets/lighting.json'))['zones'].items()})
    return PLAN.get(z) or .3
def finish(z, ly):
    """raw bake * artistic grade (gain.json) -> EXR. python bake.py --finish re-applies gain.json without baking"""
    G = json.load(open(HERE + '/gain.json')); d = G.get('*', {}).get(ly, 1); e = G.get(z, {}).get(ly)
    if isinstance(d, dict): d = {**d, **(e if isinstance(e, dict) else {'gain': e} if e else {})}
    else: d = e if e is not None else d
    if ly == 'main' and isinstance(d, dict) and not {'target', 'gain'} & set(d): d['target'] = plan(z)
    x = np.load(f'{CACHE}/raw/{z}_{ly}.npy').astype(np.float32); f = f'{CACHE}/raw/{z}_{ly}.clean.npy'
    if not os.path.exists(f) or os.path.getmtime(f) < os.path.getmtime(f'{CACHE}/raw/{z}_{ly}.npy'): import smooth; x, n = smooth.clean(x, z, G.get(z, {}).get('wide', 7)); np.save(f, x.astype(np.float16)); print('CLEAN', z, ly, n, 'narrow islands', flush=True)
    else: x = np.load(f).astype(np.float32)
    exr.write(f'{LM}/{z}_{ly}.exr', grade(x, d).astype(np.float32))
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('--zones'); ap.add_argument('--layout'); ap.add_argument('--layers', default='main,emer'); ap.add_argument('--samples', type=int, default=24); ap.add_argument('--size', type=int, default=0); ap.add_argument('--div', type=int, default=1); ap.add_argument('--props', type=int, default=0); ap.add_argument('--threads', type=int, default=2); ap.add_argument('--bounces', type=int, default=4); ap.add_argument('--raw', action='store_true'); ap.add_argument('--alone', action='store_true'); ap.add_argument('--skip-existing', action='store_true'); ap.add_argument('--finish', action='store_true'); a = ap.parse_args()
    if a.finish: [finish(*f[:-4].rsplit('_', 1)) for f in sorted(os.listdir(CACHE + '/raw')) if f.count('.') == 1 and (not a.zones or f[:-4].rsplit('_', 1)[0] in a.zones.split(','))]; return
    zs = a.zones.split(',') if a.zones else sorted(f[:-6] for f in os.listdir(CACHE) if f.endswith('.blend'))
    for z in zs:
        ls = [l for l in a.layers.split(',') if l != 'day' or z in ('concourse_g', 'concourse_f', 'entrance', 'exterior')]
        if a.skip_existing: ls = [l for l in ls if not os.path.exists(f'{LM}/{z}_{l}.exr') or os.path.getmtime(f'{LM}/{z}_{l}.exr') < os.path.getmtime(f'{CACHE}/{z}.blend')]
        if ls: bake(z, ls, a)
if __name__ == '__main__': main()
