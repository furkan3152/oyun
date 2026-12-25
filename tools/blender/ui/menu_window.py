"""Main menu art: a closed shop window at night with eight plinths. usage: python menu_window.py OUT [W H SAMPLES] [pass,...]
Passes: empty_off empty_on full_off full_on danny_back danny_front phone. Cut into columns by menu_cut.py."""
import bpy, bmesh, math, os, random, sys
from mathutils import Vector, noise
OUT = sys.argv[1]; W, H, SPP = (int(sys.argv[i]) if len(sys.argv) > i else d for i, d in ((2, 1680), (3, 720), (4, 32)))
PASSES = sys.argv[5].split(',') if len(sys.argv) > 5 else ['empty_off', 'empty_on', 'full_off', 'full_on', 'danny_back', 'danny_front', 'phone']
FONTS = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/UI/Fonts/')
random.seed(1996)
PX = 1080 / 4.86                    # reference pixels per metre on the plinth plane
XS = [-3.10, -2.28, -1.36, -0.50, 0.42, 1.27, 2.20, 3.08]          # nobody measured this
HS = [.62, .86, .70, .98, .74, .60, .90, .66]
YS = [.05, -.12, .10, -.02, .14, -.10, .02, .12]
DAY = {}


def lin(h): return tuple(((int(h[i:i + 2], 16) / 255) + .055) ** 2.4 / 1.055 ** 2.4 if int(h[i:i + 2], 16) > 10 else int(h[i:i + 2], 16) / 255 / 12.92 for i in (0, 2, 4))


def mat(name, col, rough=.6, metal=0, emis=0, bump=0, bscale=60, sheen=0, coat=0, var=0, vscale=6, sss=0):
    m = bpy.data.materials.get(name)
    if m: return m
    m = bpy.data.materials.new(name); m.use_nodes = True; n = m.node_tree.nodes; l = m.node_tree.links; b = n['Principled BSDF']; c = (*lin(col), 1)
    b.inputs['Base Color'].default_value = c; b.inputs['Roughness'].default_value = rough; b.inputs['Metallic'].default_value = metal
    b.inputs['Sheen Weight'].default_value = sheen; b.inputs['Coat Weight'].default_value = coat; b.inputs['Subsurface Weight'].default_value = sss; b.inputs['Subsurface Radius'].default_value = (.05, .03, .02)
    if emis: b.inputs['Emission Color'].default_value = c; b.inputs['Emission Strength'].default_value = emis
    tc = n.new('ShaderNodeTexCoord')
    if bump:
        t = n.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value = bscale; t.inputs['Detail'].default_value = 6; l.new(tc.outputs['Object'], t.inputs['Vector'])
        u = n.new('ShaderNodeBump'); u.inputs['Strength'].default_value = bump; u.inputs['Distance'].default_value = .01; l.new(t.outputs['Fac'], u.inputs['Height']); l.new(u.outputs['Normal'], b.inputs['Normal'])
    if var:
        t = n.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value = vscale; t.inputs['Detail'].default_value = 8; l.new(tc.outputs['Object'], t.inputs['Vector'])
        r = n.new('ShaderNodeMapRange'); r.inputs[1].default_value = .3; r.inputs[2].default_value = .7; r.inputs[3].default_value = 1 - var; r.inputs[4].default_value = 1; l.new(t.outputs['Fac'], r.inputs[0])
        h = n.new('ShaderNodeHueSaturation'); h.inputs['Color'].default_value = c; l.new(r.outputs[0], h.inputs['Value']); l.new(h.outputs[0], b.inputs['Base Color'])
    return m


def obj(name, me, m, loc=(0, 0, 0), rot=(0, 0, 0), smooth=True, col=None):
    o = bpy.data.objects.new(name, me); (col or bpy.context.scene.collection).objects.link(o); o.location = loc; o.rotation_euler = rot
    if m: me.materials.append(m)
    if smooth and hasattr(me, 'polygons'):
        for p in me.polygons: p.use_smooth = True
    return o


def bm_obj(name, f, m, **k):
    b = bmesh.new(); f(b); me = bpy.data.meshes.new(name); b.to_mesh(me); b.free(); return obj(name, me, m, **k)


def lathe(name, prof, m, seg=72, **k):
    def f(b):
        rows = [[b.verts.new((r * math.cos(2 * math.pi * i / seg), r * math.sin(2 * math.pi * i / seg), z)) for i in range(seg)] if r > 1e-5 else [b.verts.new((0, 0, z))] for r, z in prof]
        for a, c in zip(rows, rows[1:]):
            for i in range(seg):
                j = (i + 1) % seg; q = [a[i % len(a)], a[j % len(a)], c[j % len(c)], c[i % len(c)]]; q = list(dict.fromkeys(q))
                if len(q) > 2: b.faces.new(q)
        bmesh.ops.recalc_face_normals(b, faces=b.faces)
    return bm_obj(name, f, m, **k)


def box(name, size, m, bevel=.01, seg=3, **k):
    def f(b): bmesh.ops.create_cube(b, size=1); [setattr(v, 'co', Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))) for v in b.verts]
    o = bm_obj(name, f, m, **k)
    if bevel: d = o.modifiers.new('b', 'BEVEL'); d.width = bevel; d.segments = seg; d.harden_normals = False
    return o


def curve(name, pts, r, m, closed=False, **k):
    c = bpy.data.curves.new(name, 'CURVE'); c.dimensions = '3D'; c.bevel_depth = r; c.bevel_resolution = 8; c.use_fill_caps = True; s = c.splines.new('NURBS'); s.points.add(len(pts) - 1)
    for p, q in zip(s.points, pts): p.co = (*q[:3], 1); p.radius = q[3] if len(q) > 3 else 1
    s.use_cyclic_u = closed; s.order_u = 4; s.use_endpoint_u = not closed; s.resolution_u = 12
    return obj(name, c, m, smooth=False, **k)


def text(name, body, size, m, font='Corben-Bold.ttf', extrude=0, **k):
    c = bpy.data.curves.new(name, 'FONT'); c.body = body; c.size = size; c.font = bpy.data.fonts.load(os.path.abspath(FONTS + font), check_existing=True); c.align_x = 'CENTER'; c.extrude = extrude
    return obj(name, c, m, smooth=False, **k)


def disp(o, amount, scale, sub=2):
    s = o.modifiers.new('s', 'SUBSURF'); s.levels = s.render_levels = sub
    t = bpy.data.textures.new(o.name + 't', 'CLOUDS'); t.noise_scale = scale; t.noise_depth = 3; d = o.modifiers.new('d', 'DISPLACE'); d.texture = t; d.strength = amount; d.mid_level = .5
    return o


def spot(name, loc, target, power, size, color, blend=.8, radius=.03, col=None):
    l = bpy.data.lights.new(name, 'SPOT'); l.energy = power; l.spot_size = math.radians(size); l.spot_blend = blend; l.color = color; l.shadow_soft_size = radius
    o = bpy.data.objects.new(name, l); bpy.context.scene.collection.objects.link(o); o.location = loc; o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); return o


def area(name, loc, target, power, size, color):
    l = bpy.data.lights.new(name, 'AREA'); l.energy = power; l.size = size; l.color = color; o = bpy.data.objects.new(name, l); bpy.context.scene.collection.objects.link(o); o.location = loc
    o.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat('-Z', 'Y').to_euler(); o.visible_camera = False; return o


def group(objs, name, loc, rot=0, scale=1):
    e = bpy.data.objects.new(name, None); bpy.context.scene.collection.objects.link(e)
    for o in objs: o.parent = e
    e.location = loc; e.rotation_euler = (0, 0, rot); e.scale = (scale,) * 3; return e


# ---- the eight things, each about 0.6 m wide, standing on z = 0, facing -y
def dinner():
    cer = mat('ceramic', 'efe9da', .18, coat=.6); st = mat('steel', 'c8c6c0', .22, 1); r = []
    r.append(lathe('plate', [(0, .012), (.17, .012), (.2, .02), (.29, .048), (.298, .054), (.29, .058), (.2, .032), (.17, .024), (0, .024)], cer))
    r.append(lathe('rim', [(.262, .0525), (.27, .0555), (.278, .0565)], mat('rimblue', '3d5a80', .3)))
    beef = mat('beef', '5b2f1c', .45, bump=.9, bscale=38, var=.6, vscale=22, coat=.35)
    for i, (x, y, a) in enumerate(((-.07, .02, .2), (-.035, .035, .35), (.0, .05, .5))): r.append(disp(box(f'roast{i}', (.2, .035, .12), beef, .015, loc=(x, y, .085 + i * .004), rot=(math.radians(-32), 0, a - .5)), .02, .05))
    car = mat('carrot', 'd9641c', .4, bump=.3, bscale=50, coat=.3); pot = mat('potato', 'd9b46a', .5, bump=.5, bscale=30, var=.25, vscale=14, coat=.2)
    for i in range(6): a = random.random() * 3; x, y = .09 + random.random() * .06, -.09 + i * .028; r.append(curve(f'c{i}', [(x - .035 * math.cos(a), y - .035 * math.sin(a), .045 + .006 * (i % 3), .6), (x, y, .05 + .006 * (i % 3), 1.1), (x + .035 * math.cos(a), y + .035 * math.sin(a), .045 + .006 * (i % 3), .9)], .015, car))
    for i in range(4): r.append(disp(bm_obj(f'p{i}', lambda b: bmesh.ops.create_icosphere(b, subdivisions=3, radius=.042), pot, loc=(-.1 + .055 * i, -.1 - .012 * (i % 2), .055), rot=(i, i * 2, 0)), .018, .05, 1))
    gravy = bm_obj('gravy', lambda b: bmesh.ops.create_circle(b, cap_ends=True, segments=48, radius=.14), mat('gravy', '2e1509', .12, coat=.8), loc=(-.02, .01, .031)); r.append(gravy)
    # fork, left, tines up, resting on a folded napkin
    r.append(disp(box('napkin', (.13, .34, .014), mat('napkin', 'b9452f', .9, bump=.4, bscale=160), .005, loc=(-.39, .0, .008), rot=(0, 0, .08)), .006, .1))
    def fork(b):
        def strip(ps, z=0):
            vs = [[b.verts.new((x, y, zz)) for x, y in ((-w, p), (w, p))] for p, w, zz in ps]
            for a, c in zip(vs, vs[1:]): b.faces.new((a[0], a[1], c[1], c[0]))
        strip([(-.16, .011, .004), (-.1, .010, .010), (0, .006, .014), (.05, .009, .01), (.085, .022, .006), (.1, .023, .007)])
        for i in range(4): x = -.0195 + i * .013; b2 = [(.1, x), (.17, x)]; vs = [[b.verts.new((x + s * .0032, p, .007 + (p - .1) * .16)) for s in (-1, 1)] for p, _ in b2]; b.faces.new((vs[0][0], vs[0][1], vs[1][1], vs[1][0]))
    f = bm_obj('fork', fork, st, loc=(-.39, 0, .02), rot=(0, 0, .08)); s = f.modifiers.new('s', 'SOLIDIFY'); s.thickness = .004; d = f.modifiers.new('b', 'BEVEL'); d.width = .0015; r.append(f)
    g = group(r, 'dinner', (0, 0, 0)); g.rotation_euler = (math.radians(24), 0, 0); return [g], (.05, -.03, .10), 1.0      # tilted on a plate stand, the way shops show crockery


def pretzel():
    dough = mat('dough', '8a4a17', .28, bump=.35, bscale=26, var=.55, vscale=9, coat=.5); r = []; pts = []
    n = 64
    for i in range(n + 1):
        t = -1 + 2 * i / n; a = t * math.pi * 1.32
        x = .235 * math.sin(a) * (1 - .10 * abs(t)); z = .20 - .20 * math.cos(a) * 1.0
        if abs(t) > .72: k = (abs(t) - .72) / .28; x = x * (1 - k) + math.copysign(.12, -t) * k * -1; z = z * (1 - k) + (.035) * k
        y = .035 * math.sin(t * math.pi * 2.0) * (1 if abs(t) > .45 else .3); rad = 1.0 if abs(t) < .5 else 1.0 - .42 * (abs(t) - .5) / .5
        pts.append((x, y, z, rad))
    p = curve('pretzel', pts, .048, dough); r.append(p); salt = mat('salt', 'f6f3ea', .3, sss=.4)
    for i in range(90):
        a = pts[random.randrange(8, n - 8)]; th = random.uniform(-.9, .9); s = random.uniform(.007, .013)
        r.append(box(f'salt{i}', (s, s * .8, s), salt, .001, 1, loc=(a[0] + math.sin(th) * .046 * a[3], a[1] - math.cos(th) * .047 * a[3], a[2] + random.uniform(-.02, .03)), rot=(random.random() * 3, random.random() * 3, 0)))
    paper = mat('waxpaper', 'e8dcc0', .7, bump=.2, bscale=20); r.append(disp(box('paper', (.5, .3, .003), paper, .001, loc=(0, 0, .004), rot=(0, 0, .3)), .02, .12, 4))
    g = group(r, 'pretzel', (0, 0, .055)); g.rotation_euler = (math.radians(-14), 0, math.radians(-10)); return [g], (0, 0, .012), 1.15


def hoodie():
    red = mat('fleece', '8e1b1f', .95, bump=.5, bscale=260, sheen=.7, var=.2, vscale=5); r = []
    def slab(n, w, d, h, z, a, x=0, y=0): r.append(disp(box(n, (w, d, h), red, h * .48, 5, loc=(x, y, z), rot=(0, 0, a)), .03, .16, 3))
    slab('f0', .56, .42, .075, .045, .02); slab('f1', .545, .41, .07, .112, -.015); slab('f2', .53, .40, .07, .178, .025)
    hood = bm_obj('hood', lambda b: bmesh.ops.create_uvsphere(b, u_segments=40, v_segments=24, radius=.17), red, loc=(0, .06, .235)); hood.scale = (1.18, .85, .42); disp(hood, .06, .14, 2); r.append(hood)
    inn = bm_obj('inner', lambda b: bmesh.ops.create_uvsphere(b, u_segments=32, v_segments=16, radius=.115), mat('inside', '3d0c0f', 1, sheen=.3), loc=(0, -.035, .262)); inn.scale = (1.15, .8, .33); r.append(inn)
    cord = mat('cord', 'e9e4d6', .9, bump=.6, bscale=400)
    for s in (-1, 1): r.append(curve(f'cord{s}', [(s * .085, -.10, .285), (s * .09, -.17, .27), (s * (.075 + .02 * s), -.212, .215), (s * .10, -.222, .13 - .03 * s), (s * .092, -.222, .07 - .02 * s)], .0075, cord))
    tag = box('tag', (.11, .004, .15), mat('tagcard', 'ece2c6', .85, bump=.2, bscale=90), .002, loc=(.235, -.232, .1), rot=(math.radians(-6), math.radians(8), 0)); r.append(tag)
    r.append(text('tagn', '8', .115, mat('ink', '1b1712', .8), loc=(.235, -.2375, .062), rot=(math.radians(84), 0, 0))); r.append(curve('string', [(.235, -.23, .168), (.225, -.225, .21), (.2, -.2, .235)], .002, cord))
    return r, (0, 0, 0), 1.0


def webcam():
    bl = mat('blackplastic', '17181a', .38, bump=.12, bscale=300); gl = mat('glassy', '05060a', .03, coat=1); tape = mat('tape', '242425', .72, bump=.5, bscale=120, var=.3, vscale=30); r = []
    r.append(box('body', (.44, .13, .15), bl, .062, 8, loc=(0, 0, .30)))
    b = lathe('barrel', [(0, 0), (.072, 0), (.078, .006), (.078, .02), (.064, .03), (.058, .022), (0, .02)], bl, loc=(0, -.062, .30), rot=(math.pi / 2, 0, 0)); r.append(b)
    r.append(lathe('lens', [(0, .012), (.03, .009), (.05, 0)], gl, loc=(0, -.086, .30), rot=(math.pi / 2, 0, 0))); r.append(lathe('iris', [(.022, 0), (.03, .002), (.036, 0)], mat('irisring', '39404a', .25, .8), loc=(0, -.097, .30), rot=(math.pi / 2, 0, 0)))
    # tape over the LED: three strips, one is newer; it still leaks
    for i, (x, z, a, w) in enumerate(((.155, .305, .12, .12), (.150, .292, -.35, .105), (.162, .312, 1.35, .10))): r.append(disp(box(f't{i}', (w, .003, .045), tape, .0008, 1, loc=(x, -.0665 - i * .0025, z), rot=(0, a, 0)), .004, .05, 2))
    r.append(box('leak', (.006, .003, .017), mat('led', 'ff1a10', .4, emis=60), .001, loc=(.095, -.0665, .313), rot=(0, .15, 0)))
    r.append(box('clip', (.13, .16, .022), bl, .01, loc=(0, .02, .19), rot=(math.radians(8), 0, 0))); r.append(box('leg', (.12, .02, .2), bl, .009, loc=(0, .09, .1), rot=(math.radians(-10), 0, 0))); r.append(box('foot', (.2, .17, .018), bl, .008, loc=(0, .02, .012)))
    r.append(curve('cable', [(.1, .06, .29), (.2, .12, .22), (.26, .06, .05), (.25, -.05, .010), (.12, -.15, .010), (-.05, -.14, .010), (-.2, -.2, .010), (-.29, -.3, -.02), (-.3, -.34, -.2)], .009, bl)); return r, (0, .02, 0), 1.12


def ringlight():
    wh = mat('ringplastic', 'dcdad4', .4); r = []
    def tor(b):
        n, k = 96, 16
        v = [[b.verts.new((math.cos(2 * math.pi * i / n) * (.235 + .038 * math.cos(2 * math.pi * j / k)), .026 * math.sin(2 * math.pi * j / k), math.sin(2 * math.pi * i / n) * (.235 + .038 * math.cos(2 * math.pi * j / k)))) for j in range(k)] for i in range(n)]
        for i in range(n):
            for j in range(k): b.faces.new((v[i][j], v[(i + 1) % n][j], v[(i + 1) % n][(j + 1) % k], v[i][(j + 1) % k]))
    r.append(bm_obj('shell', tor, wh, loc=(0, .012, .44))); r.append(bm_obj('diff', tor, mat('ringon', 'fff1dc', .5, emis=0), loc=(0, -.01, .44)))
    r[-1].scale = (.97, .9, .97); DAY['ring'] = bpy.data.materials['ringon']
    r.append(curve('stem', [(0, .03, .2), (0, .035, .12), (0, .035, .04), (0, .03, .015)], .012, mat('stemblack', '1a1a1c', .4)))
    for a in range(3): t = a * 2.094 + .5; r.append(curve(f'leg{a}', [(0, .03, .075), (.09 * math.cos(t), .03 + .09 * math.sin(t), .04), (.19 * math.cos(t), .03 + .19 * math.sin(t), .010)], .0085, bpy.data.materials['stemblack']))
    ph = box('ph', (.13, .012, .235), mat('phoneblk', '0a0b0d', .12, coat=1), .018, 5, loc=(0, -.012, .44)); r.append(ph); r.append(box('hold', (.15, .02, .03), bpy.data.materials['stemblack'], .006, loc=(0, 0, .325)))
    r.append(curve('arm', [(0, .02, .2), (0, .012, .26), (0, .005, .325)], .008, bpy.data.materials['stemblack'])); return r, (0, .02, 0), 1.0


def slippers():
    terry = mat('terry', 'c9806a', 1, bump=1.0, bscale=170, sheen=.8, var=.2, vscale=10); sole = mat('sole', 'd8cbb2', .9, bump=.3, bscale=90); r = []
    for s, x, a, y in ((-1, -.135, .10, 0), (1, .14, -.28, -.05)):
        def foot(b, up=False):
            n = 40; ring = []
            for i in range(n):
                t = 2 * math.pi * i / n; px = math.cos(t); py = math.sin(t); w = .088 + .016 * -py + (.012 * s * px if py < 0 else 0); ring.append((px * w, py * .22, 0))
            vs = [b.verts.new(p) for p in ring]; b.faces.new(vs); e = bmesh.ops.extrude_face_region(b, geom=b.faces[:]); [setattr(v, 'co', v.co + Vector((0, 0, .032))) for v in e['geom'] if isinstance(v, bmesh.types.BMVert)]
        so = bm_obj(f'sole{s}', foot, sole); d = so.modifiers.new('b', 'BEVEL'); d.width = .012; d.segments = 4
        def upper(b):
            n, k = 28, 18
            v = []
            for i in range(k):
                u = i / (k - 1); y0 = -.225 + .235 * u; w = .1 * (1 - (1 - min(1, u * 1.7 + .02)) ** 2.4) ** .5 + .008; h = .035 + .085 * math.sin(min(1, u * .95 + .1) * math.pi * .5)
                v.append([b.verts.new((math.cos(math.pi * j / (n - 1)) * w, y0 + .012 * math.sin(math.pi * j / (n - 1)) * (u > .9), .02 + math.sin(math.pi * j / (n - 1)) ** .8 * h)) for j in range(n)])
            for i in range(k - 1):
                for j in range(n - 1): b.faces.new((v[i][j], v[i][j + 1], v[i + 1][j + 1], v[i + 1][j]))
            bmesh.ops.recalc_face_normals(b, faces=b.faces)
        up = bm_obj(f'up{s}', upper, terry); m = up.modifiers.new('t', 'SOLIDIFY'); m.thickness = .018; disp(up, .012, .02, 2)
        bow = [curve(f'bow{s}{q}', [(0, -.115, .115), (q * .03, -.12, .14), (q * .055, -.115, .125), (q * .03, -.11, .108), (0, -.115, .115)], .006, mat('ribbon', 'f0d9c4', .5, sheen=.4)) for q in (-1, 1)]
        r.append(group([so, up] + bow, f'sl{s}', (x, y, 0), a))
    return r, (0, .02, 0), 1.25


def daffodil():
    r = []; g = mat('stem', '4e7a34', .45, bump=.2, bscale=60, sss=.2); pet = mat('petal', 'f2c21c', .5, bump=.25, bscale=45, sss=.45, var=.12, vscale=12); cor = mat('corona', 'e08a12', .5, bump=.4, bscale=60, sss=.4)
    glass = bpy.data.materials.new('glass'); glass.use_nodes = True; b = glass.node_tree.nodes['Principled BSDF']; b.inputs['Transmission Weight'].default_value = 1; b.inputs['Roughness'].default_value = .02; b.inputs['IOR'].default_value = 1.45; b.inputs['Base Color'].default_value = (.93, .97, .95, 1)
    r.append(lathe('jar', [(0, .008), (.05, .008), (.062, .016), (.066, .04), (.066, .15), (.052, .172), (.05, .2), (.054, .204), (.056, .2), (.058, .17), (.072, .15), (.072, .03), (.064, 0), (0, 0)], glass)); water = bpy.data.materials.new('water'); water.use_nodes = True
    w = water.node_tree.nodes['Principled BSDF']; w.inputs['Transmission Weight'].default_value = 1; w.inputs['Roughness'].default_value = 0; w.inputs['IOR'].default_value = 1.33; r.append(lathe('water', [(0, .010), (.05, .010), (.0645, .04), (.0645, .115), (0, .115)], water))
    top = Vector((-.035, -.07, .47)); r.append(curve('st', [(.02, .02, .015), (.012, .012, .15), (-.012, .0, .33), (-.03, -.015, .455), (-.036, -.045, .478), (-.035, -.068, .47)], .0085, g))
    fl = []
    for i in range(6):
        def petal(b, i=i):
            n, k = 12, 7; L = .135 + .012 * (i % 2); v = []
            for a in range(n + 1):
                u = a / n; wd = .056 * math.sin(math.pi * min(1, u * .86 + .10)) ** .8 * (1 if u < .97 else .4); bend = -.018 * math.sin(u * 3) + .03 * u * u * (1 if i % 2 else -.4)
                v.append([b.verts.new(((c / (k - 1) - .5) * 2 * wd, .016 * math.cos((c / (k - 1) - .5) * math.pi) * -u + bend + .004 * math.sin(9 * u + i), .012 + u * L)) for c in range(k)])
            for a in range(n):
                for c in range(k - 1): b.faces.new((v[a][c], v[a][c + 1], v[a + 1][c + 1], v[a + 1][c]))
        o = bm_obj(f'pet{i}', petal, pet, rot=(0, math.radians(60 * i + (4 if i % 2 else -3)), 0)); s = o.modifiers.new('s', 'SOLIDIFY'); s.thickness = .0025; u = o.modifiers.new('u', 'SUBSURF'); u.render_levels = 2; fl.append(o)
    def crown(b):
        n = 72; pr = [(.018, 0), (.03, -.012), (.036, -.035), (.040, -.058), (.052, -.074)]; rows = []
        for j, (rr, y) in enumerate(pr): rows.append([b.verts.new(((rr + (.005 * math.sin(i * 2 * math.pi / n * 13) if j > 2 else 0) * (j - 2) * .6) * math.cos(2 * math.pi * i / n), y + (.004 * math.cos(i * 2 * math.pi / n * 13) if j == 4 else 0), rr * math.sin(2 * math.pi * i / n))) for i in range(n)])
        for a, c in zip(rows, rows[1:]):
            for i in range(n): b.faces.new((a[i], a[(i + 1) % n], c[(i + 1) % n], c[i]))
    c = bm_obj('crown', crown, cor); s = c.modifiers.new('s', 'SOLIDIFY'); s.thickness = .003; fl.append(c)
    fl.append(bm_obj('pistil', lambda b: bmesh.ops.create_icosphere(b, subdivisions=2, radius=.009), cor, loc=(0, -.03, 0)))
    f = group(fl, 'flower', top); f.rotation_euler = (math.radians(12), math.radians(8), math.radians(9)); r.append(f)
    leaf = bm_obj('leaf', lambda b: [b.faces.new([b.verts.new(p) for p in ((-.012, 0, .05 + i * .035), (.012, 0, .05 + i * .035), (.012 - .0012 * i, 0, .085 + i * .035), (-.012 + .0012 * i, 0, .085 + i * .035))]) for i in range(9)] and bmesh.ops.remove_doubles(b, verts=b.verts, dist=.002), g, loc=(.03, .02, -.02), rot=(math.radians(-6), math.radians(14), .5)); leaf.modifiers.new('s', 'SOLIDIFY').thickness = .003; r.append(leaf)
    return r, (0, 0, 0), 1.22


def camcorder():
    sil = mat('camsilver', '6f7378', .33, .75, bump=.08, bscale=400); bl = mat('camblack', '141517', .42, bump=.15, bscale=300); gl = mat('glassy', '05060a', .03, coat=1); r = []
    r.append(box('cb', (.21, .42, .24), sil, .05, 6, loc=(0, .06, .2))); r.append(box('grip', (.05, .34, .2), bl, .024, 5, loc=(-.12, .07, .19)))
    r.append(lathe('hood', [(.0, 0), (.098, 0), (.106, .008), (.106, .09), (.098, .1), (.088, .096), (.074, .05), (0, .045)], bl, loc=(0, -.14, .205), rot=(math.pi / 2, 0, 0)))
    r.append(lathe('lens', [(0, .026), (.035, .02), (.072, 0)], gl, loc=(0, -.186, .205), rot=(math.pi / 2, 0, 0)))
    r.append(lathe('ir', [(.03, 0), (.044, .003), (.05, 0)], mat('irisring', '39404a', .25, .8), loc=(0, -.205, .205), rot=(math.pi / 2, 0, 0)))
    fl = box('flip', (.24, .016, .17), sil, .012, 4, loc=(.225, -.05, .21), rot=(0, 0, math.radians(-14))); r.append(fl); r.append(box('scr', (.2, .004, .13), mat('screenoff', '06070a', .08, coat=1), .004, loc=(.223, -.0592, .21), rot=(0, 0, math.radians(-14))))
    r.append(box('mic', (.07, .1, .035), bl, .014, loc=(0, -.05, .33))); r.append(lathe('ledoff', [(0, .003), (.007, .002), (.009, 0)], mat('leddead', '2a0a08', .3, coat=1), loc=(.074, -.152, .285), rot=(math.pi / 2, 0, 0)))
    r.append(curve('strap', [(-.145, .22, .27), (-.21, .15, .3), (-.24, .0, .22), (-.2, -.06, .11), (-.146, -.05, .13)], .012, mat('strapm', '202123', .95, bump=.5, bscale=200)))
    r.append(curve('cord8', [(.05, .26, .15), (.12, .3, .06), (.2, .2, .012), (.27, .05, .012), (.3, -.12, .012), (.32, -.25, -.06), (.32, -.27, -.3)], .008, bl)); return r, (-.05, .05, -.02), .98


THINGS = [dinner, pretzel, hoodie, webcam, ringlight, slippers, daffodil, camcorder]


def danny(front):
    """Someone in a red hoodie, lit from behind only."""
    red = mat('fleeceD', '7d1519', .95, bump=.4, bscale=160, sheen=1, var=.2, vscale=4); jean = mat('jean', '20293a', .9, bump=.5, bscale=300); shoe = mat('shoe', '3a3835', .7); s = -1 if front else 1; r = []
    def meta(name, els, m, res=.022):
        mb = bpy.data.metaballs.new(name); mb.resolution = res; mb.render_resolution = res; mb.threshold = .35; o = bpy.data.objects.new(name, mb); bpy.context.scene.collection.objects.link(o)
        for (x, y, z), rad, st in els: e = mb.elements.new(type='ELLIPSOID'); e.co = (x, y, z); e.radius = rad; e.size_x, e.size_y, e.size_z = st; e.stiffness = 2
        bpy.context.view_layer.update(); d = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(d)); bpy.data.objects.remove(o); return obj(name + 'M', me, m)
    T = [((0, 0, 1.02), .34, (.62, .42, .5)), ((0, 0, 1.22), .36, (.72, .42, .5)), ((0, 0, 1.38), .30, (.8, .42, .32)), ((0, 0, .9), .30, (.66, .46, .3))]
    for q in (-1, 1):
        for i in range(8): t = i / 7; T.append(((q * (.2 + .075 * t ** .7), -.02 * s * t * t, 1.40 - .56 * t), .15, (.52, .5, .7)))
    T += [((0, .02 * s, 1.62), .29, (.52, .6, .62)), ((0, .06 * s, 1.52), .24, (.62, .6, .5)), ((0, .10 * s, 1.46), .20, (.8, .5, .35))]
    body = meta('torso', T, red); disp(body, .035, .12, 1); r.append(body)
    if front: v = bm_obj('void', lambda b: bmesh.ops.create_uvsphere(b, u_segments=40, v_segments=24, radius=.092), mat('void', '020203', 1), loc=(0, -.105, 1.615)); v.scale = (1, .6, 1.24); r.append(v)
    else: r.append(disp(box('pack', (.3, .14, .4), mat('packm', '23272b', .9, bump=.4, bscale=200), .06, 6, loc=(0, -.17, 1.17)), .02, .1, 1))
    for q in (-1, 1):
        L = [((q * (.095 + .02 * t), 0, .86 - .8 * t), .15, (.52, .55, .7)) for t in [i / 8 for i in range(9)]]; r.append(disp(meta(f'leg{q}', L, jean), .025, .09, 1))
        r.append(disp(box(f'shoe{q}', (.095, .27, .085), shoe, .04, 5, loc=(q * .118, -.05 if front else .05, .045), rot=(0, 0, q * (.12 if front else -.12))), .008, .1, 1))
        r.append(bm_obj(f'hand{q}', lambda b: bmesh.ops.create_icosphere(b, subdivisions=3, radius=.042), mat('skin', 'b98a72', .6, sss=.3), loc=(q * .283, -.03 * s, .79))); r[-1].scale = (.7, .9, 1.35)
    return r


def studio():
    sc = bpy.context.scene; cur = []
    def pleats(b):
        nx, nz = 900, 8; vs = [[None] * (nx + 1) for _ in range(nz + 1)]
        for k in range(nz + 1):
            z = 3.4 * k / nz
            for i in range(nx + 1): x = -5.6 + 11.2 * i / nx; f = x * 11 + 1.3 * noise.noise((x * .9, z * .25, 3)); vs[k][i] = b.verts.new((x, 1.25 + .055 * math.sin(f * 1.0) * (1.1 - .25 * k / nz) + .02 * math.sin(f * 2.7 + 1) + .04 * noise.noise((x * 2, z, 0)), z))
        for k in range(nz):
            for i in range(nx): b.faces.new((vs[k][i], vs[k][i + 1], vs[k + 1][i + 1], vs[k + 1][i]))
    bm_obj('curtain', pleats, mat('velvet', '2f4a52', .9, bump=.35, bscale=220, sheen=.6, var=.25, vscale=2))
    box('floor', (11.2, 2.6, .1), mat('carpet', '4a4f4d', 1, bump=.8, bscale=300, sheen=.3, var=.3, vscale=3), .0, loc=(0, .25, -.05), smooth=False)
    wood = mat('sillwood', '1c1613', .35, bump=.15, bscale=12, coat=.25, var=.4, vscale=3); box('sill', (11.6, .22, .09), wood, .02, loc=(0, -1.0, -.045)); box('riser', (11.6, .08, 2.4), mat('riser', '100f10', .5, bump=.1, bscale=20), .0, loc=(0, -.95, -1.28), smooth=False)
    box('head', (11.6, .5, .7), mat('header', '121011', .6), .02, loc=(0, -.9, 3.38)); brass = mat('brass', '8d6b33', .35, 1, bump=.1, bscale=40)
    for x in (-4.45, 4.5): box(f'mullion{x}', (.09, .12, 3.4), brass, .012, loc=(x, -1.0, 1.4))
    gold = mat('goldleaf', '9a7836', .4, .85, bump=.25, bscale=24, var=.5, vscale=16); text('sign', "Smile! You're at Merryfield!", .185, gold, loc=(3.0, -1.02, 2.62), rot=(math.pi / 2, 0, 0))
    # tape marks where a sale banner hung, one corner still there
    box('scrap', (.16, .002, .11), mat('scrap', 'd8cfb4', .9), .0, loc=(-3.9, -1.02, 2.52), rot=(0, .5, 0), smooth=False); box('scrapt', (.09, .002, .035), mat('tapeyel', 'b9a878', .5), .0, loc=(-3.95, -1.022, 2.57), rot=(0, -.6, 0), smooth=False)
    for i, (x, h, y) in enumerate(zip(XS, HS, YS)):
        p = lathe(f'plinth{i}', [(0, 0), (.36, 0), (.36, .05), (.335, .06), (.33, .075), (.33, h - .05), (.345, h - .035), (.35, h - .012), (.342, h), (0, h)], mat('plinthpaint', 'cfc8b8', .55, bump=.12, bscale=30, var=.18, vscale=5), loc=(x, y, 0), rot=(0, 0, i))
        plate = box(f'np{i}', (.13, .012, .085), brass, .003, loc=(x, y - .334, h - .16)); text(f'nn{i}', str(i + 1), .062, mat('ink', '1b1712', .8), loc=(x, y - .3425, h - .182), rot=(math.pi / 2, 0, 0))
    # a cone somebody put back, a stepladder shadow: life outside the row
    cone = mat('cone', 'b8481c', .6); lathe('coneb', [(0, .5), (.03, .5), (.035, .48), (.13, .03), (.0, .03)], cone, seg=40, loc=(-3.95, .7, 0)); box('conef', (.34, .34, .03), cone, .02, loc=(-3.95, .7, .015), rot=(0, 0, .4))


def lights(on, only=None):
    moon = area('moon', (-6, -6, 6), (0, 0, .8), 330, 3.0, (.45, .62, 1)); area('fill', (2, -9, 1.2), (0, 0, .8), 60, 5, (.5, .65, 1)); r = [moon]
    if on:
        for i, (x, h, y) in enumerate(zip(XS, HS, YS)):
            if only is not None and i != only: continue
            spot(f'sp{i}', (x + .22 * (-1) ** i, y - 2.3, 3.35), (x, y, h + .02), 1050, 15.5, (1, .76, .44), .7, .04)


def camera():
    c = bpy.data.cameras.new('cam'); o = bpy.data.objects.new('cam', c); bpy.context.scene.collection.objects.link(o); d = 13.0
    o.location = (0, -d, 1.62); o.rotation_euler = (math.pi / 2, 0, 0); c.sensor_fit = 'VERTICAL'; c.sensor_height = 24; c.lens = 24 * d / 4.86; o.location.z = .72; bpy.context.scene.camera = o; return o


def setup(transparent=False):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'CPU'; s.cycles.samples = SPP; s.cycles.use_denoising = True; s.cycles.max_bounces = 6; s.cycles.transparent_max_bounces = 8; s.cycles.sample_clamp_indirect = 3
    s.render.resolution_x, s.render.resolution_y = W, H; s.render.film_transparent = transparent; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'; s.render.threads_mode = 'FIXED'; s.render.threads = 3
    w = bpy.data.worlds.new('w'); s.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.02, .03, .05, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .25


def phone():
    """Phone body, front, orthographic: 0.0765 x 0.160 m in a scuffed clear case. The screen is cut out later."""
    global W, H; W, H = 1000, 2000; k = 10
    rub = mat('case', 'c9c0a4', .35, bump=.1, bscale=30, coat=.3, var=.15, vscale=3); alu = mat('alu', '3b3f46', .3, .9, bump=.05, bscale=200); g = mat('front', '030304', .04, coat=1)
    box('case', (.80, .10, 1.645), rub, .049, 10, loc=(0, .01, 0)); box('body', (.762, .10, 1.602), alu, .045, 8, loc=(0, -.004, 0)); box('glass', (.748, .102, 1.588), g, .044, 8, loc=(0, -.0065, 0))
    box('ear', (.13, .004, .008), mat('mesh', '15161a', .8), .002, loc=(0, -.058, .772)); lathe('punch', [(0, .001), (.012, .001), (.014, 0)], mat('lens2', '10131c', .1, coat=1), loc=(0, -.058, .735), rot=(math.pi / 2, 0, 0))
    box('pw', (.012, .04, .13), alu, .006, loc=(.402, 0, .22)); box('vu', (.012, .04, .11), alu, .006, loc=(-.402, 0, .34)); box('vd', (.012, .04, .11), alu, .006, loc=(-.402, 0, .2))
    st = mat('stk', 'c8323a', .5); 
    c = bpy.data.cameras.new('cam'); o = bpy.data.objects.new('cam', c); bpy.context.scene.collection.objects.link(o); o.location = (0, -5, 0); o.rotation_euler = (math.pi / 2, 0, 0); c.type = 'ORTHO'; c.ortho_scale = 1.72; bpy.context.scene.camera = o
    area('k', (-1.6, -3, 2.4), (0, 0, 0), 60, 1.2, (1, .93, .85)); area('r', (2.4, -1.2, -.6), (0, 0, 0), 26, .8, (.55, .7, 1))


SIZE = W, H
for ps in PASSES:
    W, H = SIZE
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if ps == 'phone': phone(); setup(True)
    else:
        studio(); camera(); setup()
        dan = ps.startswith('danny'); lights(ps.endswith('_on') or dan, 7 if dan else None)
        if ps.startswith('full'):
            for i, f in enumerate(THINGS): o, off, k = f(); top = [q for q in o if q.parent is None]; group(top, f'item{i}', (XS[i] + off[0], YS[i] + off[1], HS[i] + off[2]), 0, k)
            if ps.endswith('on') : bpy.data.materials['ringon'].node_tree.nodes['Principled BSDF'].inputs['Emission Color'].default_value = (1, .86, .68, 1); bpy.data.materials['ringon'].node_tree.nodes['Principled BSDF'].inputs['Emission Strength'].default_value = 5
        if dan:
            o = danny(ps == 'danny_front'); group(o, 'dan', (XS[7], YS[7], HS[7]), 0, .98); bpy.data.objects['sp7'].location = (XS[7] - .2, 1.0, 3.0); L = bpy.data.objects['sp7']; L.rotation_euler = (Vector((XS[7], YS[7], HS[7] + .9)) - L.location).to_track_quat('-Z', 'Y').to_euler(); L.data.spot_size = math.radians(40); L.data.energy = 520
    s = bpy.context.scene
    if ps.startswith('danny'):  # only column 8 is used
        c = .5 + (XS[7] * PX) / (W * 1080 / H); s.render.use_border = True; s.render.use_crop_to_border = False; s.render.border_min_x = c - .075; s.render.border_max_x = c + .075; s.render.border_min_y = 0; s.render.border_max_y = 1
    s.render.filepath = os.path.join(OUT, ps + '.png'); bpy.ops.render.render(write_still=True); print('done', ps, flush=True)
