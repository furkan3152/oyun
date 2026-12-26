"""Pictures in Danny's phone: his own thumbnail faces, and food nobody wanted to see. usage: python gallery.py outdir samples [names]"""
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix, noise
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import danny_rig
OUT, SPP = sys.argv[1], int(sys.argv[2]); ONLY = sys.argv[3].split(',') if len(sys.argv) > 3 else None; ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art')
def lin(h): return tuple(((int(h[i:i + 2], 16) / 255 + .055) / 1.055) ** 2.4 if int(h[i:i + 2], 16) > 10 else int(h[i:i + 2], 16) / 255 / 12.92 for i in (0, 2, 4)) + (1,)
def mat(n, col, rough=.6, sss=0, coat=0, noise_to=None, scale=8, bump=0, bscale=60, emit=0):
    m = bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; b = t.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = lin(col); b.inputs['Roughness'].default_value = rough; b.inputs['Subsurface Weight'].default_value = sss; b.inputs['Subsurface Scale'].default_value = .01; b.inputs['Coat Weight'].default_value = coat; b.inputs['Coat Roughness'].default_value = .08
    if noise_to: a = t.nodes.new('ShaderNodeTexNoise'); a.inputs['Scale'].default_value = scale; a.inputs['Detail'].default_value = 6; r = t.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].position = .38; r.color_ramp.elements[1].position = .64; r.color_ramp.elements[0].color = lin(col); r.color_ramp.elements[1].color = lin(noise_to); t.links.new(a.outputs['Fac'], r.inputs['Fac']); t.links.new(r.outputs['Color'], b.inputs['Base Color'])
    if bump: a = t.nodes.new('ShaderNodeTexNoise'); a.inputs['Scale'].default_value = bscale; k = t.nodes.new('ShaderNodeBump'); k.inputs['Strength'].default_value = bump; k.inputs['Distance'].default_value = .002; t.links.new(a.outputs['Fac'], k.inputs['Height']); t.links.new(k.outputs['Normal'], b.inputs['Normal'])
    if emit: b.inputs['Emission Color'].default_value = lin(col); b.inputs['Emission Strength'].default_value = emit
    return m
def obj(n, me, m): o = bpy.data.objects.new(n, me); bpy.context.scene.collection.objects.link(o); o.data.materials.append(m); [setattr(p, 'use_smooth', True) for p in o.data.polygons]; return o
def bm(n, f, m): b = bmesh.new(); f(b); me = bpy.data.meshes.new(n); b.to_mesh(me); b.free(); return obj(n, me, m)
def lathe(n, pts, m, seg=96):
    v = [(r * math.cos(a), r * math.sin(a), z) for r, z in pts for a in [i / seg * 2 * math.pi for i in range(seg)]]; f = [(i * seg + j, i * seg + (j + 1) % seg, (i + 1) * seg + (j + 1) % seg, (i + 1) * seg + j) for i in range(len(pts) - 1) for j in range(seg)]; me = bpy.data.meshes.new(n); me.from_pydata(v, [], f); return obj(n, me, m)
def tube(n, pts, r, m): c = bpy.data.curves.new(n, 'CURVE'); c.dimensions = '3D'; c.bevel_depth = r; c.bevel_resolution = 4; s = c.splines.new('NURBS'); s.points.add(len(pts) - 1); s.use_endpoint_u = True; [setattr(s.points[i], 'co', (*p, 1)) for i, p in enumerate(pts)]; o = bpy.data.objects.new(n, c); bpy.context.scene.collection.objects.link(o); c.materials.append(m); return o
def area(n, loc, to, size, e, col='ffffff'): L = bpy.data.lights.new(n, 'AREA'); L.size = size; L.energy = e; L.color = lin(col)[:3]; o = bpy.data.objects.new(n, L); bpy.context.scene.collection.objects.link(o); o.location = loc; o.rotation_euler = (Vector(to) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); return o
def cam(loc, to, lens, dof=None, roll=0):
    c = bpy.data.cameras.new('cam'); c.lens = lens; o = bpy.data.objects.new('cam', c); bpy.context.scene.collection.objects.link(o); o.location = loc; o.rotation_euler = ((Vector(to) - Vector(loc)).to_track_quat('-Z', 'Y').to_matrix() @ Matrix.Rotation(math.radians(roll), 3, 'Z')).to_euler(); bpy.context.scene.camera = o
    if dof: c.dof.use_dof = True; c.dof.focus_distance = (Vector(to) - Vector(loc)).length; c.dof.aperture_fstop = dof
def world(col, e): w = bpy.data.worlds.new('w'); w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = lin(col); w.node_tree.nodes['Background'].inputs[1].default_value = e; bpy.context.scene.world = w

def danny(keys, turn, tilt, aims, back, rim, crop=(0, -1.15, 1.6, 0, 0, 1.55)):
    rig, _ = danny_rig.load(keys); P = rig.pose.bones
    for b, to in aims: danny_rig.aim(rig, b, to)
    danny_rig.spin(rig, 'Neck', 'Z', turn * .4); danny_rig.spin(rig, 'Head', 'Z', turn * .6); danny_rig.spin(rig, 'Head', 'Y', tilt); hx = rig.matrix_world @ P['Head'].head
    print('head', tuple(round(x, 2) for x in hx)); bm('wall', lambda b: bmesh.ops.create_grid(b, x_segments=1, y_segments=1, size=4), mat('paper', back, .9)); w = bpy.data.objects['wall']; w.rotation_euler = (math.pi / 2, 0, 0); w.location = (0, 1.3, 1.5)
    x, y, z, tx, ty, tz = crop; cam((x, y, z), (tx, ty, tz), 40); area('key', (0, -1.5, 1.95), hx, .45, 34, 'fff1e0'); area('fill', (.9, -1.2, 1.2), hx, .8, 8, 'dfe9ff'); area('rimL', (-1.1, .8, 2.0), hx, .5, 60, rim); area('rimR', (1.1, .8, 1.9), hx, .5, 46, 'ffd9a0'); area('bk', (0, .5, .7), (0, 1.3, 1.7), .8, 30, 'ffffff'); world('30343c', .35)

def table():
    m = mat('table', '6b4426', .38, coat=.4, noise_to='4a2c17', scale=3, bump=.3, bscale=30); t = m.node_tree; n = next(x for x in t.nodes if x.type == 'TEX_NOISE'); c = t.nodes.new('ShaderNodeTexCoord'); p = t.nodes.new('ShaderNodeMapping'); p.inputs['Scale'].default_value = (.6, 9, 1); t.links.new(c.outputs['Object'], p.inputs['Vector']); t.links.new(p.outputs['Vector'], n.inputs['Vector']); bm('tableM', lambda b: bmesh.ops.create_grid(b, x_segments=1, y_segments=1, size=1.4), m)
def soup():
    table(); w = mat('china', 'e9e4d6', .18, coat=.6); lathe('bowl', [(0, .006), (.045, .006), (.05, 0), (.055, .006), (.075, .02), (.098, .05), (.106, .074), (.108, .077), (.104, .077), (.095, .052), (.07, .024), (0, .02)], w); lathe('band', [(.1062, .066), (.1078, .072), (.1082, .0725), (.1068, .0655)], mat('blue', '2c4a86', .2, coat=.6))
    s = mat('soup', 'b5531a', .12, sss=.2, coat=.8, noise_to='c9721f', scale=22); g = bm('surface', lambda b: bmesh.ops.create_circle(b, cap_ends=True, segments=96, radius=.1005), s); g.location.z = .061
    import random; r = random.Random(4); nm = mat('noodle', 'e2bf72', .35, sss=.3, coat=.3); cm = mat('carrot', 'dd6a14', .35, sss=.3, coat=.4); pm = mat('pea', '6d8a2c', .35, sss=.2, coat=.3); fat = mat('fat', 'e0963a', .04, coat=1)
    for i in range(26):
        a, d = r.random() * 6.28, r.random() ** .6 * .082; x, y = d * math.cos(a), d * math.sin(a); q = r.random() * 6.28; pts = [(x + math.cos(q + k * r.uniform(.3, .8)) * .011 * k, y + math.sin(q + k * r.uniform(.3, .8)) * .011 * k, .061 + r.uniform(-.0015, .003)) for k in range(5)]; pts = [p for p in pts if math.hypot(p[0], p[1]) < .093]
        if len(pts) > 3: tube(f'n{i}', pts, .0024, nm)
    for i in range(9): a, d = r.random() * 6.28, r.random() ** .5 * .085; o = lathe(f'c{i}', [(0, .006), (.011, .006), (.0125, .003), (.011, 0), (0, 0)], cm, 24); o.location = (d * math.cos(a), d * math.sin(a), .058); o.rotation_euler = (r.uniform(-.35, .35), r.uniform(-.35, .35), 0)
    for i in range(12): a, d = r.random() * 6.28, r.random() ** .5 * .086; o = bm(f'p{i}', lambda b: bmesh.ops.create_icosphere(b, subdivisions=3, radius=.0046), pm); o.location = (d * math.cos(a), d * math.sin(a), .061)
    for i in range(16): a, d = r.random() * 6.28, r.random() ** .5 * .09; o = lathe(f'f{i}', [(0, .0007), (.004, .0005), (.0055, 0)], fat, 24); o.location = (d * math.cos(a), d * math.sin(a), .0612); o.scale = (k := r.uniform(.4, 1.3), k, 1)
    st = mat('steel', 'b9b9b9', .22); st.node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value = 1; tube('spoon', [(.05, .02, .055), (.09, .05, .083), (.13, .08, .102), (.19, .125, .118)], .0032, st)
def lasagna():
    table(); g = mat('dish', '8c3b26', .15, coat=.8)
    def tray(b):
        bmesh.ops.create_cube(b, size=1); [setattr(v, 'co', Vector((v.co.x * .34, v.co.y * .23, (v.co.z + .5) * .055)) * (1 if v.co.z > 0 else 1)) for v in b.verts]; top = max(b.faces, key=lambda f: f.calc_center_median().z); i = bmesh.ops.inset_region(b, faces=[top], thickness=.011); bmesh.ops.translate(b, verts=top.verts, vec=(0, 0, -.045)); bmesh.ops.bevel(b, geom=b.edges[:], offset=.004, segments=3, affect='EDGES')
    bm('trayM', tray, g); ch = mat('cheese', 'd99a3a', .32, sss=.25, coat=.5, noise_to='7c2c10', scale=34, bump=.6, bscale=120); n = 170
    def z(x, y): e = noise.fractal(Vector((x * 26, y * 26, 3)), 1, 2, 5); cut = x > .052 and y < -.018; return .012 + .001 * e if cut else .046 + .0055 * e + .004 * noise.noise(Vector((x * 70, y * 70, 1)))
    v = [((i / n - .5) * .317, (j / n - .5) * .207, z((i / n - .5) * .317, (j / n - .5) * .207)) for j in range(n + 1) for i in range(n + 1)]; f = [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(n) for i in range(n)]; me = bpy.data.meshes.new('ch'); me.from_pydata(v, [], f); obj('chM', me, ch)
    for k in range(4):  # what it looks like where a piece is missing
        for ax in (0, 1): m = mat(f'layer{k}{ax}', ['e8cf95', '8e2413', 'e8cf95', 'a63a1a'][k], .4, sss=.2, coat=.4); o = bm(f'l{k}{ax}', lambda b: bmesh.ops.create_cube(b, size=1), m); o.scale = (.004, .083, .0085) if ax == 0 else (.104, .004, .0085); o.location = (.0515, -.0605, .016 + k * .0085) if ax == 0 else (.1045, -.0175, .016 + k * .0085)
    st = mat('steel', 'b9b9b9', .25); st.node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value = 1; tube('serve', [(.10, -.06, .02), (.17, -.12, .06), (.26, -.2, .075)], .005, st)
def flash(c, to): area('flash', (c[0] + .012, c[1], c[2] + .03), to, .014, 1.5, 'f3f6ff'); area('kitchen', (.5, .6, 1.3), (0, 0, 0), .5, 9, 'ffc27a'); world('2a2018', .25)

def shocked(q): danny({'mouth_o': .75, 'mouth_open': .6, 'brow_up': 1, 'fear': .35, 'look_r' if q > 0 else 'look_l': .75}, 26 * q, 5 * q, [('LeftUpperArm', (.35, -.25, -.9)), ('LeftLowerArm', (-.32, -.42, .85)), ('LeftHand', (-.25, .1, .95)), ('RightUpperArm', (-.35, -.25, -.9)), ('RightLowerArm', (.32, -.42, .85)), ('RightHand', (.25, .1, .95))], '1f9aa8' if q > 0 else 'e8b51c', 'ff4a3a' if q > 0 else '3a7bff')
def pointing(): danny({'mouth_open': .55, 'smile': .7, 'mouth_wide': .5, 'brow_up': .9, 'look_l': .9}, -16, -4, [('LeftUpperArm', (.8, -.45, .1)), ('LeftLowerArm', (.95, -.25, .32)), ('LeftHand', (.95, -.15, .3)), ('RightUpperArm', (-.45, -.1, -.9)), ('RightLowerArm', (.1, -.6, .5)), ] + [(f'Left{f}{j}', (-.9, -.2, -.3)) for f in ('Middle', 'Ring') for j in ('Intermediate', 'Distal')], 'b3202a', '49d0ff', (.16, -1.3, 1.6, .16, 0, 1.55))
def shot_soup(): soup(); c, t = (.03, -.33, .27), (0, .0, .05); cam(c, t, 38, 5.6, 7); flash(c, t)
def shot_above(): soup(); c, t = (-.012, -.03, .42), (.004, .008, .05); cam(c, t, 40, 8, -4); flash(c, t)
def shot_lasagna(): lasagna(); c, t = (.1, -.42, .4), (.015, 0, .02); cam(c, t, 38, 5.6, -5); flash(c, t)
SHOTS = {'shocked_left': lambda: shocked(-1), 'shocked_right': lambda: shocked(1), 'pointing': pointing, 'soup': shot_soup, 'soup_above': shot_above, 'lasagna': shot_lasagna}
for n, f in SHOTS.items():
    if ONLY and n not in ONLY: continue
    bpy.ops.wm.read_factory_settings(use_empty=True); f(); s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.samples = SPP; s.cycles.use_denoising = True; s.cycles.max_bounces = 5; s.render.resolution_x, s.render.resolution_y = 840, 560; s.render.threads_mode = 'FIXED'; s.render.threads = 2; s.view_settings.view_transform = 'Standard' if 'sho' in n or n == 'pointing' else 'AgX'; s.view_settings.exposure = 0 if 'sho' in n or n == 'pointing' else .6
    s.render.image_settings.file_format = 'JPEG'; s.render.image_settings.quality = 91; s.render.filepath = os.path.join(OUT, f'ui_gallery_{n}.jpg'); bpy.ops.render.render(write_still=True); print('done', n, flush=True)
