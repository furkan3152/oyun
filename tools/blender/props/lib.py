"""Prop modelling kit for Blender (bpy). Z up, metres, prop front = -Y (arrives in Unity as +Z).
A Prop collects primitives into named parts; finish() makes weighted normals, UV0 (palette / tiling metres / print atlas), UV1 (metres, for detail maps) and vertex-colour AO."""
import bpy, bmesh, json, math, os, random, sys
import numpy as np
from mathutils import Vector, Matrix, Euler
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from mats import MATS, pal_uv
ROOT = os.path.join(HERE, '..', '..', '..'); ART = os.path.join(ROOT, 'game/Assets/Art/Props'); TEX = os.path.join(ART, 'Textures')
UVS = json.load(open(os.path.join(HERE, 'prints_uv.json'))); PRN, EMI = UVS['prints'], UVS['emi']
pi, sin, cos, rad = math.pi, math.sin, math.cos, math.radians
REG = {}   # type -> (builder, options)
def prop(name, **o):
    def d(fn): REG[name] = (fn, o); return fn
    return d
def V(*a): return Vector(a)
def rot(rx=0, ry=0, rz=0): return Euler((rad(rx), rad(ry), rad(rz))).to_matrix().to_4x4()
def cr(pts, n=6, closed=False):
    """Catmull-Rom through points"""
    P = [Vector(p) for p in pts]; out = []; m = len(P)
    for i in range(m if closed else m - 1):
        a, b, c, d = (P[(i + k) % m] if closed else P[min(m - 1, max(0, i + k))] for k in (-1, 0, 1, 2))
        for k in range(n): t = k / n; out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    if not closed: out.append(P[-1])
    return out
class Prop:
    def __init__(s, name): s.name = name; s.parts = {}; s.cur = name; s.M = Matrix(); s.stack = []; s.colliders = None; s.extra = {}; s.pivots = {}; s.remap = {}; s.rnd = random.Random(name)
    # ---- transform stack / parts
    def at(s, x=0, y=0, z=0, rx=0, ry=0, rz=0, sc=1): return _Ctx(s, Matrix.Translation((x, y, z)) @ rot(rx, ry, rz) @ (Matrix.Scale(sc, 4) if not isinstance(sc, tuple) else Matrix.Diagonal((*sc, 1))))
    def part(s, name, pivot=None):
        """separate mesh object; pivot (local coords) becomes its origin, e.g. a hinge"""
        return _Part(s, name, pivot)
    # ---- raw add. mode: 'pal' (col), 'tile', 'uv' explicit
    def add(s, vs, fs, mat, col=None, uv=None, grain=None, smooth=True, t0=None):
        if mat in s.remap:
            mat, col = s.remap[mat]
            if mat.startswith('mat_pal'): uv = None
        P = s.parts.setdefault(s.cur, dict(v=[], f=[], m=[], uv=[], s=[])); b = len(P['v']); M = s.M; vs = [Vector(v) for v in vs]; w = [M @ v for v in vs]; flip = M.determinant() < 0
        P['v'] += w; spec = MATS.get(mat) or _poster_mat(mat); tile = spec['tiling']; pal = mat.startswith('mat_pal')
        if pal:
            zs = [v.z for v in w]; z0, z1 = min(zs), max(zs); col = col or 'white'
        elif uv is None and vs:
            ex = [max(v[i] for v in vs) - min(v[i] for v in vs) for i in range(3)]; ga = grain if grain is not None else max(range(3), key=lambda i: ex[i]); off = (s.rnd.random(), s.rnd.random())
        for f in fs:
            if pal: fuv = [pal_uv(col, (w[i].z - z0) / (z1 - z0) if z1 - z0 > .004 else .6) for i in f]
            elif uv is not None: fuv = [uv[i] for i in f]
            else:
                n = _nrm([vs[i] for i in f]); a = max(range(3), key=lambda i: abs(n[i])); ax = [i for i in range(3) if i != a]
                if ga in ax: ax = [ga, [i for i in ax if i != ga][0]]
                fuv = [(vs[i][ax[0]] * tile + off[0], vs[i][ax[1]] * tile + off[1]) for i in f]
            g = [b + i for i in f]
            if flip: g = g[::-1]; fuv = fuv[::-1]
            P['f'].append(g); P['m'].append(mat); P['uv'].append(fuv); P['s'].append(smooth)
    def bm(s, bm, mat, col=None, **k):
        bm.verts.index_update(); s.add([v.co.copy() for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces], mat, col, **k); bm.free()
    # ---- primitives (x,y = centre, z = bottom)
    def box(s, x, y, z, w, d, h, mat, col=None, r=.008, seg=2, taper=None, **k):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
        for v in bm.verts:
            v.co = Vector((v.co.x * w, v.co.y * d, (v.co.z + .5) * h))
            if taper and v.co.z > h / 2: v.co.x *= taper[0]; v.co.y *= taper[1]
        r = min(r, .49 * min(w, d, h))
        if r > .0004: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=r, segments=seg, profile=.5, affect='EDGES', clamp_overlap=True)
        with s.at(x, y, z): s.bm(bm, mat, col, **k)
    def lathe(s, x, y, z, prof, mat, col=None, seg=24, a0=0, a1=360, axis='z', sq=1, fn=None, **k):
        """prof [(radius, height)...] bottom to top; r=0 closes. sq squashes y. fn(angle, i)->radius factor"""
        full = abs(a1 - a0) >= 359.9; n = seg if full else seg + 1; vs, fs, ix = [], [], []
        for i, (r, h) in enumerate(prof):
            if r < 1e-6: ix.append([len(vs)]); vs.append((0, 0, h)); continue
            row = []
            for j in range(n): a = rad(a0 + (a1 - a0) * j / seg); q = r * (fn(a, i) if fn else 1); row.append(len(vs)); vs.append((q * cos(a), q * sin(a) * sq, h))
            ix.append(row)
        for a, b in zip(ix, ix[1:]):
            for j in range(seg):
                j2 = (j + 1) % n if full else j + 1
                if len(a) == 1 and len(b) == 1: continue
                if len(a) == 1: fs.append([a[0], b[j2], b[j]])
                elif len(b) == 1: fs.append([a[j], a[j2], b[0]])
                else: fs.append([a[j], a[j2], b[j2], b[j]])
        R = {'z': Matrix(), 'x': rot(0, 90, 0), 'y': rot(90, 0, 0), '-y': rot(-90, 0, 0)}[axis]
        old = s.M; s.M = s.M @ Matrix.Translation((x, y, z)) @ R; s.add(vs, fs, mat, col, **k); s.M = old
    def cyl(s, x, y, z, r, h, mat, col=None, r2=None, bev=.004, seg=20, axis='z', caps=True, **k):
        r2 = r if r2 is None else r2; b = min(bev, h * .45, r * .6 if r else bev, (r2 or r) * .6)
        p = [(r - b, 0), (r - b * .3, b * .3), (r, b), (r2, h - b), (r2 - b * .3, h - b * .3), (r2 - b, h)] if b > .0004 else [(r, 0), (r2, h)]
        s.lathe(x, y, z, ([(0, 0)] if caps else []) + p + ([(0, h)] if caps else []), mat, col, seg, axis=axis, **k)
    def ball(s, x, y, z, r, mat, col=None, sc=(1, 1, 1), seg=16, rings=10, z0=-1, z1=1, **k):
        """centre at x,y,z; z0..z1 cut (−1..1)"""
        a0, a1 = math.asin(z0), math.asin(z1); p = [(r * cos(a), r * sin(a)) for a in (a0 + (a1 - a0) * i / rings for i in range(rings + 1))]
        p = [(0 if q < 1e-5 else q, h) for q, h in p]
        if p[0][0] > 0: p.insert(0, (0, p[0][1]))
        if p[-1][0] > 0: p.append((0, p[-1][1]))
        old = s.M; s.M = s.M @ Matrix.Translation((x, y, z)) @ Matrix.Diagonal((*sc, 1)); s.lathe(0, 0, 0, p, mat, col, seg, **k); s.M = old
    def torus(s, x, y, z, R, r, mat, col=None, seg=28, sub=10, axis='z', a0=0, a1=360, **k):
        full = abs(a1 - a0) > 359; pts = [(R * cos(rad(a0 + (a1 - a0) * i / seg)), R * sin(rad(a0 + (a1 - a0) * i / seg)), 0) for i in range(seg if full else seg + 1)]
        old = s.M; s.M = s.M @ Matrix.Translation((x, y, z)) @ {'z': Matrix(), 'x': rot(0, 90, 0), 'y': rot(90, 0, 0)}[axis]; s.tube(pts, r, mat, col, sub, closed=full, **k); s.M = old
    def tube(s, pts, r, mat, col=None, seg=8, closed=False, caps=True, sx=1, up=None, **k):
        """sweep a circle (r may be a list) along points; sx squashes the section"""
        P = [Vector(p) for p in pts]; n = len(P); rs = r if isinstance(r, (list, tuple)) else [r] * n; vs, fs = [], []; T0 = None; N = None
        for i in range(n):
            t = (P[(i + 1) % n] - P[i - 1]) if closed else (P[min(n - 1, i + 1)] - P[max(0, i - 1)]); t.normalize()
            if N is None: a = Vector(up) if up else (Vector((0, 0, 1)) if abs(t.z) < .9 else Vector((1, 0, 0))); N = (a - t * a.dot(t)).normalized()
            else: N = (T0.rotation_difference(t) @ N); N = (N - t * N.dot(t)).normalized()
            T0 = t; B = t.cross(N)
            for j in range(seg): a = 2 * pi * j / seg; vs.append(P[i] + (N * cos(a) + B * sin(a) * sx) * rs[i])
        for i in range(n if closed else n - 1):
            for j in range(seg): a, b = i * seg + j, i * seg + (j + 1) % seg; c, d = ((i + 1) % n) * seg + (j + 1) % seg, ((i + 1) % n) * seg + j; fs.append([a, b, c, d])
        if caps and not closed: fs += [list(range(seg))[::-1], [(n - 1) * seg + j for j in range(seg)]]
        s.add(vs, fs, mat, col, **k)
    def bar(s, a, b, r, mat, col=None, seg=10, **k): s.tube([a, b], r, mat, col, seg, **k)
    def prism(s, x, y, z, pts, depth, mat, col=None, r=.006, seg=2, axis='y', **k):
        """2D polygon (u,v) extruded: axis 'y': u=x v=z depth along y (centred); axis 'x': u=y v=z depth along x; axis 'z': u=x v=y depth up from z"""
        bm = bmesh.new(); f = bm.faces.new([bm.verts.new((u, 0, v)) for u, v in pts]); f.normal_update()
        if f.normal.y > 0: f.normal_flip()
        e = bmesh.ops.extrude_face_region(bm, geom=[f]); bmesh.ops.translate(bm, vec=(0, depth, 0), verts=[v for v in e['geom'] if isinstance(v, bmesh.types.BMVert)]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.translate(bm, vec=(0, -depth / 2, 0), verts=bm.verts)
        if r > 0: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > .35], offset=r, segments=seg, profile=.5, affect='EDGES', clamp_overlap=True)
        big = [f for f in bm.faces if len(f.verts) > 4]
        if big: bmesh.ops.triangulate(bm, faces=big)
        R = {'y': Matrix(), 'x': rot(0, 0, 90), 'z': Matrix.Translation((0, 0, depth / 2)) @ rot(-90, 0, 0)}[axis]
        old = s.M; s.M = s.M @ Matrix.Translation((x, y, z)) @ R; s.bm(bm, mat, col, **k); s.M = old
    def quad(s, x, y, z, w, h, region, mat='mat_prints', face='-y', flipu=False, sub=None, crop=None, **k):
        """printed rectangle centred at x,y,z facing `face` ('-y','y','x','-x','z','-z'); region name in the atlas of the material"""
        t = {'-y': rot(), 'y': rot(0, 0, 180), 'x': rot(0, 0, 90), '-x': rot(0, 0, -90), 'z': rot(-90, 0, 0), '-z': rot(90, 0, 0)}[face]; u0, v0, u1, v1 = s._reg(region, mat)
        if crop: a, b, c, d = crop; u0, v0, u1, v1 = u0 + (u1 - u0) * a, v0 + (v1 - v0) * b, u0 + (u1 - u0) * c, v0 + (v1 - v0) * d
        if flipu: u0, u1 = u1, u0
        nx, ny = sub or (1, 1); vs, uv = [], []
        for j in range(ny + 1):
            for i in range(nx + 1): vs.append((w * (i / nx - .5), 0, h * (j / ny - .5))); uv.append((u0 + (u1 - u0) * i / nx, v0 + (v1 - v0) * j / ny))
        fs = [[j * (nx + 1) + i, j * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i + 1, (j + 1) * (nx + 1) + i] for j in range(ny) for i in range(nx)]
        old = s.M; s.M = s.M @ Matrix.Translation((x, y, z)) @ t; s.add(vs, fs, mat, uv=uv, **k); s.M = old
    def poster(s, w, h, mat):
        """wall poster on its own texture, bottom edge at z=0, back at y=0"""
        n = 8; vs, uv = [], []
        for j in range(n + 1):
            for i in range(n + 1): u, v = i / n, j / n; c = max(0, u + (1 - v) - 1.72) ** 1.4 * .22 + max(0, (1 - u) + v - 1.80) ** 1.4 * .16; vs.append(((u - .5) * w, -.0025 - c, v * h)); uv.append((u, v))
        s.add(vs, [[j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i] for j in range(n) for i in range(n)], mat, uv=uv)
        for x, z in ((-1, .985), (1, .015)): None
    def _reg(s, region, mat):
        if region is None: return (0, 0, 1, 1)
        return (EMI if mat.startswith('emi') else PRN)[region][:4]
    def grid(s, fn, nu, nv, mat, col=None, region=None, metres=None, closed_u=False, flip=False, **k):
        """surface fn(u,v)->xyz, u,v in 0..1. UV: palette / print region / tiling scaled to metres=(mu,mv)"""
        nx = nu if closed_u else nu + 1; vs = [fn(i / nu, j / nv) for j in range(nv + 1) for i in range(nx)]; uv = None
        if region is not None: u0, v0, u1, v1 = s._reg(region, mat); uv = [(u0 + (u1 - u0) * i / nu, v0 + (v1 - v0) * j / nv) for j in range(nv + 1) for i in range(nx)]
        elif metres and not mat.startswith('mat_pal'): t = MATS[mat]['tiling']; uv = [(i / nu * metres[0] * t, j / nv * metres[1] * t) for j in range(nv + 1) for i in range(nx)]
        fs = [[j * nx + i, j * nx + (i + 1) % nx, (j + 1) * nx + (i + 1) % nx, (j + 1) * nx + i] for j in range(nv) for i in range(nu)]
        s.add(vs, [f[::-1] for f in fs] if flip else fs, mat, col, uv=uv, **k)
    def meta(s, balls, mat, col=None, res=.03, tris=1500, smooth_it=2, colfn=None, thr=.6, disp=0, **k):
        """organic blend of ellipsoids [(x,y,z,r[,sx,sy,sz[,rx,ry,rz]])] via metaballs -> remesh to quads-ish -> decimate"""
        mb = bpy.data.metaballs.new('m'); mb.resolution = res; mb.render_resolution = res; mb.threshold = thr; o = bpy.data.objects.new('m', mb); bpy.context.scene.collection.objects.link(o)
        for b in balls:
            e = mb.elements.new(type='ELLIPSOID'); e.co = b[:3]; e.radius = b[3] * 1.55; sx = b[4:7] if len(b) > 4 else (1, 1, 1); e.size_x, e.size_y, e.size_z = sx
            if len(b) > 7: e.rotation = Euler([rad(q) for q in b[7:10]]).to_quaternion()
        bpy.context.view_layer.update(); me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); bpy.data.metaballs.remove(mb)
        bm = bmesh.new(); bm.from_mesh(me); bpy.data.meshes.remove(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=res * .15)
        for _ in range(smooth_it): bmesh.ops.smooth_vert(bm, verts=bm.verts, factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
        bm = _decimate(bm, tris)
        if disp:
            r = s.rnd; bm.normal_update()
            for v in bm.verts: v.co += v.normal * r.uniform(-disp, disp)
        s.bm(bm, mat, col, **k)
    # ---- compound shortcuts
    def legs4(s, w, d, h, r, mat, col=None, splay=0, z=0, x=0, y=0):
        for sx in (-1, 1):
            for sy in (-1, 1): s.bar((x + sx * (w / 2 + splay), y + sy * (d / 2 + splay), z), (x + sx * w / 2, y + sy * d / 2, z + h), r, mat, col)
    def screws(s, pts, r=.006, face='-y', col='steel'):
        for x, y, z in pts: s.cyl(x, y, z, r, .004, 'mat_pal_metal', col, seg=8, bev=.001, axis={'-y': 'y', 'y': '-y', 'z': 'z', 'x': 'x'}[face])
    def col(s, *b): s.colliders = (s.colliders or []) + [list(b)]   # blender-local box cx,cy,z0,w,d,h
class _Ctx:
    def __init__(s, p, m): s.p, s.m = p, m
    def __enter__(s): s.p.stack.append(s.p.M); s.p.M = s.p.M @ s.m; return s.p
    def __exit__(s, *a): s.p.M = s.p.stack.pop()
class _Part:
    def __init__(s, p, n, piv): s.p, s.n, s.piv = p, n, piv
    def __enter__(s): s.old = s.p.cur; s.p.cur = s.n; s.p.pivots.setdefault(s.n, s.p.M @ Vector(s.piv) if s.piv else None); return s.p
    def __exit__(s, *a): s.p.cur = s.old
def _nrm(p):
    n = Vector((0, 0, 0))
    for i in range(len(p)): a, b = p[i], p[(i + 1) % len(p)]; n += Vector(((a.y - b.y) * (a.z + b.z), (a.z - b.z) * (a.x + b.x), (a.x - b.x) * (a.y + b.y)))
    return n
def _decimate(bm, tris):
    n = sum(len(f.verts) - 2 for f in bm.faces)
    if n <= tris: return bm
    me = bpy.data.meshes.new('d'); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new('d', me); bpy.context.scene.collection.objects.link(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = tris / n
    bpy.context.view_layer.update(); me2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); bpy.data.meshes.remove(me); bm = bmesh.new(); bm.from_mesh(me2); bpy.data.meshes.remove(me2); return bm

# ------------------------------------------------------------------ materials (preview = same parameters as materials.json)
_img = {}
def img(n, data=False):
    if n not in _img: _img[n] = bpy.data.images.load(os.path.join(TEX, n)); _img[n].colorspace_settings.name = 'Non-Color' if data else 'sRGB'
    return _img[n]
def s2l(h): return tuple((c / 255 / 12.92 if c / 255 <= .04045 else ((c / 255 + .055) / 1.055) ** 2.4) for c in (int(h[i:i+2], 16) for i in (0, 2, 4)))
def material(name):
    if name in bpy.data.materials: return bpy.data.materials[name]
    d = MATS[name] if name in MATS else _poster_mat(name); m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N, L = nt.nodes, nt.links; b = N['Principled BSDF']
    def node(t, **k): n = N.new(t); [setattr(n, a, v) for a, v in k.items()]; return n
    uv0 = node('ShaderNodeUVMap', uv_map='UV0'); uv1 = node('ShaderNodeUVMap', uv_map='UV1'); vc = node('ShaderNodeVertexColor', layer_name='AO')
    c = node('ShaderNodeRGB'); c.outputs[0].default_value = (*s2l(d['baseColor']), 1); col = c.outputs[0]; emi_src = None
    def mul(a, b_, f=1): x = node('ShaderNodeMix', data_type='RGBA', blend_type='MULTIPLY'); x.inputs[0].default_value = f; L.new(a, x.inputs[6]); L.new(b_, x.inputs[7]); return x.outputs[2]
    if d['baseMap']: t = node('ShaderNodeTexImage', image=img(d['baseMap'])); L.new(uv0.outputs[0], t.inputs[0]); col = mul(col, t.outputs[0]); emi_src = t.outputs[0]
    L.new(mul(col, vc.outputs[0]), b.inputs['Base Color'])
    b.inputs['Metallic'].default_value = d['metallic']; ro = 1 - d['smoothness']; b.inputs['Roughness'].default_value = ro
    if d['metallicSmoothnessMap']:
        t = node('ShaderNodeTexImage', image=img(d['metallicSmoothnessMap'], True)); L.new(uv0.outputs[0], t.inputs[0]); x = node('ShaderNodeMath', operation='MULTIPLY_ADD'); L.new(t.outputs['Alpha'], x.inputs[0]); x.inputs[1].default_value = -.6; x.inputs[2].default_value = min(1, ro + .6 * .45); L.new(x.outputs[0], b.inputs['Roughness'])
    elif d['detail']:
        t = node('ShaderNodeTexImage', image=img('T_props_detail.png', True)); L.new(uv1.outputs[0], t.inputs[0]); q = node('ShaderNodeSeparateColor'); L.new(t.outputs[0], q.inputs[0]); x = node('ShaderNodeMath', operation='MULTIPLY_ADD', use_clamp=True); L.new(q.outputs[0], x.inputs[0]); x.inputs[1].default_value = -.5 * d['detail']; x.inputs[2].default_value = ro + .25 * d['detail']; L.new(x.outputs[0], b.inputs['Roughness'])
    if d['normalMap']: t = node('ShaderNodeTexImage', image=img(d['normalMap'], True)); L.new(uv0.outputs[0], t.inputs[0]); n = node('ShaderNodeNormalMap', uv_map='UV0'); n.inputs[0].default_value = d['normalScale']; L.new(t.outputs[0], n.inputs[1]); L.new(n.outputs[0], b.inputs['Normal'])
    if d['emission']:
        k = max(d['emission']); b.inputs['Emission Strength'].default_value = k; b.inputs['Emission Color'].default_value = (*[e / k for e in d['emission']], 1)
        if emi_src: L.new(emi_src, b.inputs['Emission Color'])
    if d['alpha'] < 1: b.inputs['Alpha'].default_value = d['alpha']; m.blend_method = 'BLEND' if hasattr(m, 'blend_method') else None
    return m
def _poster_mat(n): from mats import M; return M(tex=f'T_poster_{n[11:]}.jpg', smooth=.35, detail=.3)

# ------------------------------------------------------------------ finish: mesh objects with normals + AO
def _weld(p, pre):
    "one skin: strips of one paint that touch share their points, or every strip gets its own light and its own dirt, and the panel shows as blocks"
    for q in p.parts.values():
        seen, to = {}, list(range(len(q['v'])))
        for f, m in zip(q['f'], q['m']):
            if m.startswith(pre):
                for i in f: v = q['v'][i]; to[i] = seen.setdefault((m, round(v.x, 4), round(v.y, 4), round(v.z, 4)), i)
        q['f'] = [[to[i] for i in f] if len({to[i] for i in f}) == len(f) else f for f in q['f']]
def finish(p, sharp=48, ao=True, rays=40, coll=None, recenter=True, ao_dist=None, ground=True, weld=None):
    if weld: _weld(p, weld)
    allv = [v for q in p.parts.values() for v in q['v']]; lo = Vector([min(v[i] for v in allv) for i in range(3)]); hi = Vector([max(v[i] for v in allv) for i in range(3)])
    off = Vector((-(lo.x + hi.x) / 2, -(lo.y + hi.y) / 2, -lo.z)) if recenter else Vector((0, 0, 0)); p.size = hi - lo; p.off = off; objs = []
    # occluder: every opaque face of the prop + ground plane
    ov, of = [], []
    for q in p.parts.values():
        b = len(ov); ov += [v + off for v in q['v']]; of += [[b + i for i in f] for f, m in zip(q['f'], q['m']) if MATS.get(m, {}).get('alpha', 1) >= 1 and m != 'emi_white']
    if ground and lo.z + off.z > -.02: b = len(ov); g = 20; ov += [Vector((-g, -g, -.001)), Vector((g, -g, -.001)), Vector((g, g, -.001)), Vector((-g, g, -.001))]; of.append([b, b + 1, b + 2, b + 3])
    bvh = BVHTree.FromPolygons(ov, of); D = ao_dist or max(.08, min(.7, .35 * max(p.size))); dirs = _hemi(rays)
    for name, q in p.parts.items():
        piv = p.pivots.get(name); o0 = (piv + off) if piv is not None else Vector((0, 0, 0)); me = bpy.data.meshes.new(name if name != p.name else p.name)
        me.from_pydata([tuple(v + off - o0) for v in q['v']], [], q['f']); mats = list(dict.fromkeys(q['m'])); [me.materials.append(material(m)) for m in mats]; ix = {m: i for i, m in enumerate(mats)}
        me.polygons.foreach_set('material_index', [ix[m] for m in q['m']]); uv = me.uv_layers.new(name='UV0'); uv.data.foreach_set('uv', [c for f in q['uv'] for t in f for c in t])
        me.polygons.foreach_set('use_smooth', [True] * len(q['f'])); u1 = me.uv_layers.new(name='UV1'); arr = []
        for f in me.polygons:
            n = f.normal; a = max(range(3), key=lambda i: abs(n[i])); ax = [i for i in range(3) if i != a]
            for vi in f.vertices: c = me.vertices[vi].co + o0; arr += [c[ax[0]], c[ax[1]]]
        if name.startswith('screen'):   # UV1 = 0..1 over the screen, for render textures / video
            q0 = np.array([c for f in q['uv'] for t in f for c in t], np.float32).reshape(-1, 2); arr = ((q0 - q0.min(0)) / np.maximum(q0.max(0) - q0.min(0), 1e-6)).ravel()
        u1.data.foreach_set('uv', arr); me.uv_layers.active_index = 0; me.uv_layers[0].active_render = True; me.set_sharp_from_angle(angle=rad(sharp))
        o = bpy.data.objects.new(name, me); (coll or bpy.context.scene.collection).objects.link(o); m = o.modifiers.new('wn', 'WEIGHTED_NORMAL'); m.keep_sharp = True; m.weight = 60; m.mode = 'FACE_AREA'
        bpy.context.view_layer.update(); me2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()), preserve_all_data_layers=True, depsgraph=bpy.context.evaluated_depsgraph_get()); o.modifiers.clear(); o.data = me2; bpy.data.meshes.remove(me); me2.name = name; o.location = o0
        ca = me2.color_attributes.new('AO', 'BYTE_COLOR', 'POINT'); nv = len(me2.vertices); vals = np.ones((nv, 4), np.float32)
        if ao:
            sm = [Vector((0, 0, 0)) for _ in range(nv)]
            for f in me2.polygons:
                for vi in f.vertices: sm[vi] += f.normal * min(1, f.area * 400 + .05)
            for i in range(nv):
                n = sm[i].normalized() if sm[i].length > 1e-9 else Vector((0, 0, 1)); po = me2.vertices[i].co + o0 + n * .0025; Q = Vector((0, 0, 1)).rotation_difference(n); occ = 0
                for d in dirs:
                    h = bvh.ray_cast(po, Q @ d, D)
                    if h[0] is not None: occ += 1 - (h[3] / D) ** .8 * .75
                vals[i, :3] = max(.18, (1 - occ / len(dirs)) ** 1.25)
            nbr = vals[:, 0].copy(); cnt = np.ones(nv, np.float32); e = np.array([x.vertices[:] for x in me2.edges]).reshape(-1, 2); np.add.at(nbr, e[:, 0], vals[e[:, 1], 0] * .35); np.add.at(nbr, e[:, 1], vals[e[:, 0], 0] * .35); np.add.at(cnt, e[:, 0], .35); np.add.at(cnt, e[:, 1], .35); vals[:, :3] = (nbr / cnt)[:, None]
        ca.data.foreach_set('color', vals.ravel()); me2.color_attributes.active_color = ca; objs.append(o)
    p.tris = sum(len(f.vertices) - 2 for o in objs for f in o.data.polygons); p.objs = objs; return objs
def _hemi(n):
    out = []
    for i in range(n): u = (i + .5) / n; a = i * 2.399963; r = math.sqrt(u); out.append(Vector((r * cos(a), r * sin(a), math.sqrt(max(0, 1 - u)))))   # cosine weighted
    return out
