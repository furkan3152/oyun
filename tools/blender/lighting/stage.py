"""Puts a piece of the mall on a Cycles stage: zone models and props from game/Assets/Art (read only), plain stand-ins for rooms that have no model yet.
Layout space: x east, y up, z south. Blender: (x, -z, y). Everything here takes layout coordinates."""
import os, sys, json, math
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..')); ENV = ROOT + '/tools/blender/env'; ART = ROOT + '/game/Assets/Art'
SCR = os.environ.get('OW_SCRATCH', '/tmp/ow-work/malllogic'); LAYOUT = os.environ.get('OW_LAYOUT', os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/StreamingAssets/layout.json')); TMP = SCR + '/light'; TEXC = TMP + '/tex'
sys.path.insert(0, ENV)
import bpy, numpy as np
from mathutils import Vector, Matrix
from lib import blend, mats
L = json.load(open(LAYOUT)); ROOMS = L['rooms']; P2 = lambda p: Vector((p[0], -p[2], p[1]))
os.makedirs(TEXC, exist_ok=True)

def small(path, size):
    """a smaller copy of a texture in the scratch folder: 960 px frames do not need 2k maps, and memory is shared"""
    q = f'{TEXC}/{size}_{os.path.basename(path)}'
    if not os.path.exists(q) or os.path.getmtime(q) < os.path.getmtime(path):
        from PIL import Image
        im = Image.open(path); im.thumbnail((size, size)); im.save(q)
    return q
_img = blend.img
def img(p, data=False): return _img(small(p, 512 if data else 1024), data)
blend.img = img

def reset():
    blend.reset(); s = bpy.context.scene; s.render.engine = 'CYCLES'; s.world = bpy.data.worlds.new('W'); s.world.use_nodes = True; return s
def bg(): return next(n for n in bpy.context.scene.world.node_tree.nodes if n.type == 'BACKGROUND')
def coll(name):
    c = bpy.data.collections.get(name)
    if not c: c = bpy.data.collections.new(name); bpy.context.scene.collection.children.link(c)
    return c
def glassy(m):
    """shadowless pane"""
    nt = m.node_tree; N, K = nt.nodes, nt.links; N.clear(); o = N.new('ShaderNodeOutputMaterial'); tr, gl, mx, fr, lp, m2 = (N.new('ShaderNode' + t) for t in ('BsdfTransparent', 'BsdfGlossy', 'MixShader', 'Fresnel', 'LightPath', 'MixShader')); tr.inputs[0].default_value = (.9, .95, .94, 1); gl.inputs['Roughness'].default_value = .03; fr.inputs[0].default_value = 1.4
    K.new(fr.outputs[0], mx.inputs[0]); K.new(tr.outputs[0], mx.inputs[1]); K.new(gl.outputs[0], mx.inputs[2]); K.new(lp.outputs['Is Camera Ray'], m2.inputs[0]); K.new(tr.outputs[0], m2.inputs[1]); K.new(mx.outputs[0], m2.inputs[2]); K.new(m2.outputs[0], o.inputs[0]); return m
def importer(path):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path, use_manual_orientation=True, axis_forward='-Z', axis_up='Y'); bpy.context.view_layer.update(); return [o for o in bpy.data.objects if o not in old]
TURN = Matrix.Rotation(math.pi, 4, 'Z')
def zone(z):
    """zone shell from game/Assets/Art/Env/<z>.fbx with the material table of tools/blender/env"""
    c = coll('Z_' + z); had, pics = set(bpy.data.materials), set(bpy.data.images); new = importer(f'{ART}/Env/{z}.fbx'); inv = {v: k for k, v in mats.ALIAS.items()}
    # the importer brings empty copies with the very names of the table: step aside, or blend.material() would hand them back
    for m in set(bpy.data.materials) - had: m.name = 'fbx.' + m.name
    for o in new:
        if o.type != 'MESH': continue
        me = o.data; W = TURN @ o.matrix_world
        for i, s in enumerate(o.material_slots):
            n = (s.material.name if s.material else 'x').removeprefix('fbx.').split('.')[0]; n = inv.get(n, n); me.materials[i] = blend.material(n) if n in mats.M else bpy.data.materials.get('grey') or bpy.data.materials.new('grey')
        p = o.parent; o.parent = None; o.matrix_world = W
        for q in list(o.users_collection): q.objects.unlink(o)
        c.objects.link(o)
    for o in new:
        if o.type != 'MESH': bpy.data.objects.remove(o)
    for m in list(bpy.data.materials):
        if m.name.startswith('fbx.') and not m.users: bpy.data.materials.remove(m)
    for i in set(bpy.data.images) - pics:
        if not i.users and TEXC not in i.filepath: bpy.data.images.remove(i)
    return c
def bounds(c):
    V = np.concatenate([np.array([o.matrix_world @ v.co for v in o.data.vertices]) for o in c.objects if o.type == 'MESH']); return V.min(0).round(2), V.max(0).round(2)
# ---- props
PD = json.load(open(ART + '/Props/materials.json'))['materials']; LIB = {}
def propmat(name):
    n = 'P_' + name
    if n in bpy.data.materials: return bpy.data.materials[n]
    d = PD.get(name, {}); m = bpy.data.materials.new(n); m.use_nodes = True; nt = m.node_tree; b = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); c = blend.lin('#' + d.get('baseColor', '808080').lstrip('#')[:6]); b.inputs['Base Color'].default_value = (*c, 1); b.inputs['Metallic'].default_value = d.get('metallic', 0); b.inputs['Roughness'].default_value = 1 - .85 * d.get('smoothness', .4); f = d.get('baseMap')
    if f and os.path.exists(f'{ART}/Props/Textures/{f}'):
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = img(f'{ART}/Props/Textures/{f}'); mx = nt.nodes.new('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1; mx.inputs[7].default_value = (*c, 1); nt.links.new(t.outputs[0], mx.inputs[6]); nt.links.new(mx.outputs[2], b.inputs['Base Color'])
    e = d.get('emission') or [0, 0, 0]
    if max(e) > 0:
        k = max(e); b.inputs['Emission Color'].default_value = (*[v / k for v in e], 1); b.inputs['Emission Strength'].default_value = 0; m['estr'] = k; m['layer'] = 'prop'
        if f and os.path.exists(f'{ART}/Props/Textures/{f}'): nt.links.new(t.outputs[0], b.inputs['Emission Color'])
    if d.get('alpha', 1) < .6: glassy(m)
    return m
def lib(t):
    if t not in LIB:
        f = f'{ART}/Props/Models/{t}.fbx'; r = []
        if os.path.exists(f):
            new = importer(f)
            for o in new:
                if o.type == 'MESH':
                    me = o.data.copy(); me.transform(TURN @ o.matrix_world)
                    for i, s in enumerate(o.material_slots): me.materials[i] = propmat((s.material.name if s.material else 'x').split('.')[0])
                    r.append(me)
            for o in new: bpy.data.objects.remove(o)
        elif t in L['new_types']: r.append(shape(t, L['new_types'][t]['size']))
        LIB[t] = r
    return LIB[t]
def shape(t, size):
    """stand-in for a prop nobody has modelled yet: a few boxes of the right size"""
    w, h, d = size; a, b = w / 2, d / 2; W_, C_, G_ = '#7a5a3c', '#cfc8b8', '#5c6068'; B = []; add = lambda x0, y0, z0, x1, y1, z1, m: B.append((x0, y0, z0, x1, y1, z1, m))
    if t == 'cubicle_front': add(-a, 0, -b, -a + .22, h, b, C_); add(-a + .23, .3, -b, a - .03, h - .02, b, '#8fb3ad')
    elif t == 'cubicle_panel': add(-a, .16, -b, a, h, b, C_)
    elif t == 'wagon':
        add(-a, .32, -b, a, .86, b, 'paint'); add(-a + .1, .86, -b + 1.45, a - .1, h - .07, b - .12, 'pane'); add(-a + .08, h - .07, -b + 1.6, a - .08, h, b - .16, 'paint'); add(-a + .06, .84, -b + .05, a - .06, .92, -b + 1.5, 'paint'); add(-a - .01, .5, -b + .3, a + .01, .74, b - .3, '#6b4a2c'); [add(x - .11, 0, z - .32, x + .11, .62, z + .32, '#101010') for x in (-a + .12, a - .12) for z in (-b + .85, b - .9)]; add(-a + .12, .55, -b - .02, -a + .5, .74, -b, 'chrome'); add(a - .5, .55, -b - .02, a - .12, .74, -b, 'chrome'); add(-a, .36, -b - .05, a, .48, -b, 'chrome')
    elif t == 'closet_home': add(-a, 0, b - .03, a, h, b, W_); add(-a, 0, -b, -a + .04, h, b, W_); add(a - .04, 0, -b, a, h, b, W_); add(-a, h - .05, -b, a, h, b, W_); [add(-a + .05, .1 + i * .1, -b, a - .05, .17 + i * .1, -b + .02, W_) for i in range(20)]
    elif t in ('salon_station', 'mirror_long'): add(-a, 0, -b, a, h, b, C_); add(-a + .05, h * .42 if t == 'salon_station' else .03, -b - .012, a - .05, h - .05, -b - .002, 'mirror')
    elif t in ('salon_chair', 'dryer_chair'): add(-a, .42, -b, a, .56, b, '#6d2f3a'); add(-a, .5, b - .14, a, 1.02, b, '#6d2f3a'); add(-.06, 0, -.06, .06, .45, .06, 'chrome'); t == 'dryer_chair' and add(-.2, 1.08, -.02, .2, h, .36, C_)
    elif t in ('tall_sheeted', 'bench_sheeted', 'cones_tarp'): add(-a, 0, -b, a, h * .55, b, '#b9b6ac'); add(-a * .72, h * .55, -b * .72, a * .72, h, b * .72, '#b9b6ac')
    elif t in ('dining_table', 'sewing_table', 'table_long'): add(-a, h - .05, -b, a, h, b, W_); [add(x - .03, 0, z - .03, x + .03, h - .05, z + .03, W_) for x in (-a + .08, a - .08) for z in (-b + .08, b - .08)]
    elif t in ('sofa_corner', 'armchair'): add(-a, .1, -b, a, .42, b, '#6f7f63'); add(-a, .42, b - .22, a, h, b, '#6f7f63'); add(-a, .42, -b, -a + .18, .62, b, '#6f7f63')
    elif t == 'bookcase': add(-a, 0, b - .02, a, h, b, W_); add(-a, 0, -b, -a + .03, h, b, W_); add(a - .03, 0, -b, a, h, b, W_); [add(-a, i * h / 5, -b, a, i * h / 5 + .03, b, W_) for i in range(6)]; [add(-a + .06 + j * .1, i * h / 5 + .03, -b + .05, -a + .14 + j * .1, i * h / 5 + .2 + (j * 7 % 3) * .03, b - .04, ('#7d3b3b', '#2f5a5a', '#b08d4a', '#d6cbb0')[(i + j) % 4]) for i in range(5) for j in range(int((w - .12) / .1))]
    elif t == 'basin_row': add(-a, h - .18, -b, a, h, b, C_); add(-a + .1, h - .02, -b + .1, a - .1, h + .005, b - .1, '#e9ebe8')
    elif t == 'wc_pan': add(-a, 0, -b, a, .4, b, '#e9ebe8'); add(-a, .4, b - .2, a, h, b, '#e9ebe8')
    elif t in ('vent_cowl', 'roof_condenser', 'hatch_house', 'pay_machine', 'stock_cage', 'washer', 'freezer_chest', 'bollard', 'barrier_post', 'hand_dryer', 'kennel_row'): add(-a, 0, -b, a, h, b, G_)
    else: add(-a, 0, -b, a, h, b, '#8a7a62')
    V_, F_, MT = [], [], []
    for x0, y0, z0, x1, y1, z1, m in B:
        n = len(V_); V_ += [(x, -z, y) for y in (y0, y1) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))]; F_ += [tuple(n + i for i in f) for f in ((0, 1, 2, 3), (7, 6, 5, 4), (1, 0, 4, 5), (2, 1, 5, 6), (3, 2, 6, 7), (0, 3, 7, 4))]; MT += [m] * 6
    me = bpy.data.meshes.new('shape_' + t); me.from_pydata(V_, [], F_); K = sorted(set(MT)); [me.materials.append(M_(k)) for k in K]; [p.__setattr__('material_index', K.index(m)) for p, m in zip(me.polygons, MT)]; me.update(); return me
GLOSS = dict(paint=('#3c4a35', .0, .14), pane=('#0a0d10', .0, .05), chrome=('#c9ccd0', 1., .16), mirror=('#e6eaee', 1., .03))
def at(o, pos, yaw=0, s=1): o.matrix_world = Matrix.Translation(P2(pos)) @ Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Scale(s, 4)
def prop(t, pos, yaw=0, s=1, name=None):
    c = coll('props'); r = []
    for me in lib(t): o = bpy.data.objects.new(name or 'p_' + t, me); at(o, pos, yaw, s); c.objects.link(o); r.append(o)
    return r
def inroom(x, y, z): return next((k for k, r in sorted(ROOMS.items(), key=lambda q: not q[1].get('inside')) if r['rect'][0] <= x <= r['rect'][2] and r['rect'][1] <= z <= r['rect'][3] and r['y'] - .2 <= y < r['y'] + r['h'] + .4), None)
def props(rooms, eye, far=30, skip=()):
    n = 0
    for p in L['props']:
        x, y, z = p['pos']; e = p.get('extra') or {}
        if math.dist((x, y, z), eye) > far or p['type'] in skip or set(e) & {'alias', 'start', 'rides', 'swap'} or p.get('era', 'now') == '1996': continue
        if (p.get('room') or inroom(x, y, z)) not in rooms: continue
        n += len(prop(p['type'], p['pos'], p.get('yaw', 0), p.get('scale', 1), 'p_' + p['id'])) > 0
    return n
# ---- people
SKIN = {}
def figure(kind, pos, yaw=0, s=1, pose=None, dark=None):
    """kind: path below Art/Chars without .fbx. The rest pose is enough for light studies"""
    f = f'{ART}/Chars/{kind}.fbx'; c = coll('people'); new = importer(f); d = os.path.dirname(f); J = json.load(open(f[:-4] + '.json')) if os.path.exists(f[:-4] + '.json') else {}; hid = set(J.get('hidden', []))
    M = Matrix.Translation(P2(pos)) @ Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Scale(s, 4) @ TURN; root = bpy.data.objects.new('fig_' + os.path.basename(kind), None); c.objects.link(root); md = J.get('materials', {})
    if isinstance(pose, str): pose = limbs(**globals()[pose])
    if pose: pose([o for o in new if o.type == 'ARMATURE'][0])
    bpy.context.view_layer.update()
    for o in new:
        if o.parent is None: o.matrix_world = M @ o.matrix_world
        for q in list(o.users_collection): q.objects.unlink(o)
        c.objects.link(o)
        if o.name.split('.')[0] in hid: o.hide_render = True
        if o.type != 'MESH': continue
        for i, sl in enumerate(o.material_slots):
            n = (sl.material.name if sl.material else 'x').split('.')[0]; k = 'C_' + n + (dark or '')
            if k not in bpy.data.materials:
                m = bpy.data.materials.new(k); m.use_nodes = True; b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); b.inputs['Roughness'].default_value = .75; e = md.get(n) if isinstance(md, dict) else None; t = None
                if isinstance(e, dict): t = next((e[q] for q in ('BC', 'albedo', 'baseMap', 'base') if isinstance(e.get(q), str)), None)
                if t and not os.path.exists(f'{d}/{t}'): t = next((q for q in (os.path.splitext(t)[0] + x for x in ('.png', '.jpg')) if os.path.exists(f'{d}/{q}')), None)
                if t:
                    im = m.node_tree.nodes.new('ShaderNodeTexImage'); im.image = img(f'{d}/{t}'); m.node_tree.links.new(im.outputs[0], b.inputs['Base Color'])
                    if 'hair' in n.lower() or 'wig' in n.lower(): m.node_tree.links.new(im.outputs[1], b.inputs['Alpha'])
                else: b.inputs['Base Color'].default_value = (.45, .42, .38, 1)
            o.data.materials[i] = bpy.data.materials[k]
    return new
def limbs(**aims):
    """pose for a human rig: limbs(RightUpperArm=(.2, -1, .1), ...) turns a bone towards (outwards, up, forward) of the body"""
    def go(a):
        B = a.pose.bones; at = lambda n: B[n].head.copy(); up = (at('Head') - at('Hips')).normalized(); right = (at('RightUpperArm') - at('LeftUpperArm')).normalized(); fw = at('LeftToes') - at('LeftFoot'); fw = (fw - up * fw.dot(up) - right * fw.dot(right)).normalized()
        for n, (o, u, f) in aims.items():
            bpy.context.view_layer.update(); b = B[n]; side = right if n.startswith('Right') else -right; want = (side * o + up * u + fw * f).normalized(); kid = {'UpperArm': 'LowerArm', 'LowerArm': 'Hand', 'UpperLeg': 'LowerLeg', 'LowerLeg': 'Foot'}; k = next((n.replace(p, q) for p, q in kid.items() if p in n), None); have = ((B[k].head if k else b.tail) - b.head).normalized()
            R = have.rotation_difference(want).to_matrix().to_4x4(); h = Matrix.Translation(b.head); b.matrix = h @ R @ h.inverted() @ b.matrix
        bpy.context.view_layer.update()
    return go
STAND = dict(LeftUpperArm=(.22, -1, .02), RightUpperArm=(.22, -1, .02), LeftLowerArm=(.10, -1, .22), RightLowerArm=(.10, -1, .22))
PHONE = dict(STAND, RightUpperArm=(.18, -1, .35), RightLowerArm=(-.45, .55, 1.))
CRANK = dict(LeftUpperArm=(.15, -.5, 1.), RightUpperArm=(.15, -.5, 1.), LeftLowerArm=(-.2, .1, 1.), RightLowerArm=(-.2, .1, 1.))
# ---- simple geometry
def box(name, a, b, mat, c='set'):
    """a, b: opposite corners in layout space; faces outwards"""
    (x0, x1), (y0, y1), (z0, z1) = [sorted(v) for v in zip(a, b)]; v = [(x, -z, y) for y in (y0, y1) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))]; f = [(0, 1, 2, 3), (7, 6, 5, 4), (1, 0, 4, 5), (2, 1, 5, 6), (3, 2, 6, 7), (0, 3, 7, 4)]
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); me.materials.append(mat if not isinstance(mat, str) else M_(mat)); uvs = me.uv_layers.new(name='UVMap'); t = mats.M.get(mat, {}).get('tile', 1.) if isinstance(mat, str) else 1.
    for p in me.polygons:
        ax = max(range(3), key=lambda i: abs(p.normal[i])); q = [(1, 2), (0, 2), (0, 1)][ax]
        for li in p.loop_indices: co = me.vertices[me.loops[li].vertex_index].co; uvs.data[li].uv = (co[q[0]] / t, co[q[1]] / t)
    o = bpy.data.objects.new(name, me); coll(c).objects.link(o); return o
def quad(name, pts, mat, c='set'):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(P2(p)) for p in pts], [], [tuple(range(len(pts)))]); me.materials.append(mat if not isinstance(mat, str) else M_(mat)); uv = me.uv_layers.new(name='UVMap')
    for i, l in enumerate(((0, 0), (1, 0), (1, 1), (0, 1))[:len(pts)]): uv.data[i].uv = l
    o = bpy.data.objects.new(name, me); coll(c).objects.link(o); return o
def M_(n):
    if n in GLOSS:
        if 'gl_' + n not in bpy.data.materials: c, me, ro = GLOSS[n]; m = bpy.data.materials.new('gl_' + n); m.use_nodes = True; b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = (*blend.lin(c), 1); b.inputs['Metallic'].default_value = me; b.inputs['Roughness'].default_value = ro
        return bpy.data.materials['gl_' + n]
    if n in mats.M: return blend.material(n)
    if n in PD: return propmat(n)
    if n.startswith('#'):
        k = 'col_' + n
        if k not in bpy.data.materials: m = bpy.data.materials.new(k); m.use_nodes = True; b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = (*blend.lin(n), 1); b.inputs['Roughness'].default_value = .6
        return bpy.data.materials[k]
    return bpy.data.materials[n]
def glow(name, col, strength):
    k = f'glow_{name}'
    if k in bpy.data.materials: return bpy.data.materials[k]
    m = bpy.data.materials.new(k); m.use_nodes = True; b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = (.02, .02, .02, 1); b.inputs['Emission Color'].default_value = (*col, 1); b.inputs['Emission Strength'].default_value = strength; m.cycles.emission_sampling = 'NONE'; return m
LOOK = dict(restroom=('mat_checker', 'mat_tile_white', 'mat_ceil_white'), service=('mat_concrete_floor', 'mat_wall_service', 'mat_ceil_concrete'), home=('mat_concrete_floor', 'mat_wall_navy', None), carpark=('mat_concrete_floor', 'mat_concrete', 'mat_ceil_concrete'), lobby=('mat_lino', 'mat_wall_cream', 'mat_ceil_white'), concourse_old=('mat_terrazzo_cream', 'mat_wall_mauve', 'mat_ceil_white'),
            salon=('mat_checker_bw', 'mat_wall_pink', 'mat_ceil_white'), portrait=('mat_carpet_taupe', 'mat_wall_plum', 'mat_ceil_white'), pets=('mat_lino', 'mat_wall_teal', 'mat_ceil_white'), travel=('mat_carpet_teal', 'mat_wall_sky', 'mat_ceil_white'), attic=('mat_osb', 'mat_concrete_dark', None), roof=('mat_asphalt', 'mat_concrete', None), stock=('mat_concrete_floor', 'mat_brick_paint', 'mat_ceil_concrete'))
WALLS = set()
def standin(rid, skip_ceiling=False, look=None):
    """floor, ceiling and the walls of the layout with their openings, 12 cm thick. For rooms without a model"""
    r = ROOMS[rid]; x0, z0, x1, z1 = r['rect']; y0, h = r['y'], r['h']; fl, wl, cl = look or LOOK.get(r['style'], LOOK['service']); c = 'S_' + rid; T = .06; sub = .012 if any(q.get('inside') == rid for q in ROOMS.values()) else 0
    box(rid + '_floor', (x0, y0 - .1 - sub, z0), (x1, y0 - sub, z1), fl, c)
    if cl and not skip_ceiling: box(rid + '_ceil', (x0, y0 + h + sub, z0), (x1, y0 + h + .1 + sub, z1), cl, c)
    for j, w in enumerate(L['walls']):
        if j in WALLS or w['storey'] != r['storey'] or w['y0'] > y0 + h or w['y1'] < y0: continue
        k, a, b = w['c'], w['a'], w['b']; lo, hi = (x0, x1) if w['axis'] == 'x' else (z0, z1); inside = (z0 - .01 <= k <= z1 + .01) if w['axis'] == 'x' else (x0 - .01 <= k <= x1 + .01)
        if not inside or min(b, hi) - max(a, lo) < .02: continue
        WALLS.add(j)
        if w['axis'] == 'x': box('wall', (a, w['y0'], k - T), (b, w['y1'], k + T), wl, c)
        else: box('wall', (k - T, w['y0'], a), (k + T, w['y1'], b), wl, c)
    return coll(c)
def camera(eye, look, lens=20):
    s = bpy.context.scene; cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(cam); s.camera = cam; e, t = P2(eye), P2(look); cam.location = e; cam.rotation_euler = (t - e).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = lens; cam.data.clip_start = .05; cam.data.clip_end = 300; return cam
def cycles(spp, w, h, threads=2, bounces=3):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; c = s.cycles; c.device = 'CPU'; c.samples = spp; c.use_denoising = True; c.denoiser = 'OPENIMAGEDENOISE'; c.denoising_input_passes = 'RGB_ALBEDO_NORMAL'; c.use_adaptive_sampling = True; c.adaptive_threshold = .04; c.max_bounces = c.diffuse_bounces = bounces; c.glossy_bounces = 2; c.transparent_max_bounces = 10; c.volume_bounces = 0; c.caustics_reflective = c.caustics_refractive = False; c.sample_clamp_indirect = 3; c.sample_clamp_direct = 0; c.use_light_tree = True; c.blur_glossy = 1
    r = s.render; r.resolution_x, r.resolution_y, r.resolution_percentage = w, h, 100; r.threads_mode = 'FIXED'; r.threads = threads; r.image_settings.file_format = 'OPEN_EXR'; r.image_settings.color_mode = 'RGB'; r.image_settings.color_depth = '16'; s.view_settings.view_transform = 'Raw' if any(i.identifier == 'Raw' for i in s.view_settings.bl_rna.properties['view_transform'].enum_items) else 'Standard'
def render(path):
    s = bpy.context.scene; s.render.filepath = path; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(path, check_existing=False); im.colorspace_settings.name = 'Non-Color'; w, h = im.size; a = np.zeros(w * h * im.channels, np.float32); im.pixels.foreach_get(a); a = a.reshape(h, w, im.channels)[::-1, :, :3].copy(); bpy.data.images.remove(im); return a

STAT = {}
def statue(kind, pose=None):
    """a figure frozen into plain meshes, for crowds"""
    k = kind + (pose.__name__ if pose else '')
    if k not in STAT:
        old = set(coll('people').objects); figure(kind, (0, 0, 0), 0, pose=pose); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); r = []; new = [o for o in coll('people').objects if o not in old]
        for o in new:
            if o.type == 'MESH' and not o.hide_render: e = o.evaluated_get(dg); me = bpy.data.meshes.new_from_object(e, depsgraph=dg); me.transform(o.matrix_world); r.append(me)
        for o in new: bpy.data.objects.remove(o)
        STAT[k] = r
    return STAT[k]
def crowd(kind, places, s=1, pose=None):
    for p in places:
        for me in statue(kind, pose): o = bpy.data.objects.new('crowd', me); at(o, p[:3], p[3] if len(p) > 3 else 0, s); coll('people').objects.link(o)
def paper(hexc='#d8cdb4', through=.42):
    """brown paper on a shop window: light comes through, shapes do too"""
    m = bpy.data.materials.new('paper'); m.use_nodes = True; nt = m.node_tree; N, K = nt.nodes, nt.links; N.clear(); o, d, t, x = (N.new('ShaderNode' + q) for q in ('OutputMaterial', 'BsdfDiffuse', 'BsdfTranslucent', 'MixShader')); c = (*blend.lin(hexc), 1); d.inputs[0].default_value = c; t.inputs[0].default_value = c; x.inputs[0].default_value = through; K.new(d.outputs[0], x.inputs[1]); K.new(t.outputs[0], x.inputs[2]); K.new(x.outputs[0], o.inputs[0]); return m
