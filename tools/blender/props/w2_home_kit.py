"""Shared kit of the second wave for Bellamy's Home, the East Wing and Level P: cloth that really fell (Blender cloth, baked once), upholstery with crown, seams and dents,
made pillows, panelled / louvred doors as parts with hinges, handles, price tags on a string. Materials carry the prefix mat_w2h_ / emi_w2h (unique across props and env)."""
import os, json
import lib
from lib import *
from lib import _decimate
from mathutils import noise
from mats import MATS, M, T
UV2 = json.load(open(os.path.join(HERE, 'w2_home_uv.json'))); PRN.update(UV2['prints']); PRN.update(UV2['things']); EMI.update(UV2['emi'])
STEEL, PL, GL, MT = 'mat_pal_metal', 'mat_pal_plastic', 'mat_pal_gloss', 'mat_pal_matte'
def F(tex, col, tile, two=False, s=1.0, ns=1.0): return T('w2_' + tex, col, smooth=s, tile=tile, ns=ns, two=two)
MATS.update({
 **{f'mat_w2h_cord_{n}': F('cord', c, 1.3, s=.7, ns=1.3) for n, c in dict(rust='835A45', olive='75754E', teal='3E6466', sand='B49E7A').items()},
 'mat_w2h_tweed': F('tweed', 'E8E2D6', 2.2), 'mat_w2h_throw': F('tweed', 'D9C3A8', 1.6, True),
 **{f'mat_w2h_linen_{n}': F('linen', c, 2.0, True) for n, c in dict(white='E9E5DA', oat='CDBFA3', sage='93A088', blue='7C92A6', wine='74303C', rose='C79A92', mustard='A68850', navy='39455E', grey='8E8D88', black='38363A').items()},
 'mat_w2h_gingham': F('gingham', 'E6DDCB', 1.7, True), 'mat_w2h_floral': dict(T('w2_linen', 'FFFFFF', smooth=1.0, tile=1.9, ns=.6, two=True), baseMap='T_w2_floral_A.jpg'),
 **{f'mat_w2h_quilt_{n}': F('quilt', c, 1.7, True, 1.2) for n, c in dict(cream='E6DCC6', blue='8296AB', sage='9BA58E', pink='D3AAA2').items()},
 **{f'mat_w2h_velour_{n}': F('velour', c, 2.0, s=1.2) for n, c in dict(grey='6E6A64', wine='6B2A34', green='46594A', brown='6D523C').items()},
 'mat_w2h_sheet': F('sheet', 'E9E4D8', 1.0, True, ns=.55), 'mat_w2h_tarp': F('tarp', 'FFFFFF', 1.0, True), 'mat_w2h_blocks': F('blocks', 'D6D7D2', .3125), 'mat_w2h_mosaic': F('mosaic', 'FFFFFF', 1.0),
 'mat_w2h_backdrop': M(tex='T_w2_backdrop_A.jpg', smooth=.08, normal='T_w2_linen_N.jpg', ns=.35, two=True, detail=0), 'mat_w2h_muslin': M('8A7350', smooth=.08, normal='T_w2_linen_N.jpg', tile=1.0, two=True, detail=0),
 'mat_w2h_prints': M(tex='T_w2_prints.png', smooth=.30, detail=.4), 'mat_w2h_prints_gloss': M(tex='T_w2_prints.png', smooth=.78, detail=.35), 'mat_w2h_paper': M(tex='T_w2_prints.png', smooth=.10, two=True, detail=0), 'mat_w2h_portraits': M(tex='T_w2_portraits.jpg', smooth=.72, detail=.3),
 'mat_w2h_things': M(tex='T_w2_things.png', smooth=.22, detail=.4), 'mat_w2h_things_gloss': M(tex='T_w2_things.png', smooth=.72, detail=.35), 'emi_w2h_dial': M(tex='T_w2_emi.png', smooth=.5, emi=[.85, .80, .68], detail=.2),
 'emi_w2h': M(tex='T_w2_emi.png', smooth=.8, emi=[1.5, 1.5, 1.5], detail=.2),
 'mat_w2h_exhaust': M('57514B', .55, .34, None, 'T_rust_N.jpg', .8, .7, detail=.9), 'mat_w2h_foam': M('D9D6CC', smooth=.14, normal='T_cardboard_N.jpg', ns=.3, tile=2.0, detail=.6), 'mat_w2h_mirror': M('D6DAD8', 1.0, .965, detail=.22), 'mat_w2h_deadscreen': M('161B1A', smooth=.93, detail=.25), 'mat_w2h_enamel': M('ECE7DC', smooth=.80, detail=.55), 'mat_w2h_white': M('E4E0D6', smooth=.62, detail=.6), 'mat_w2h_offwhite': M('D8CFBC', smooth=.55, detail=.7),
 'mat_w2h_oak': T('wood_light', 'B4BDB8', smooth=.55, tile=1.0), 'mat_w2h_pine': T('wood_light', 'DDF2FA', smooth=.5, tile=1.0), 'mat_w2h_walnut': T('wood_dark', 'E6F0F0', smooth=.6, tile=1.0), 'mat_w2h_beech': T('wood_raw', 'F6EFE2', smooth=.5, tile=1.0),
 'mat_w2h_carton': M(tex='T_w2_board_A.jpg', smooth=.12, normal='T_cardboard_N.jpg', ms='T_cardboard_MS.png', tile=1.2, detail=0), 'mat_w2h_crust': M('9A7A54', smooth=.42, normal='T_w2_linen_N.jpg', ns=.5, tile=3.0, detail=.9),
 'mat_w2h_lacq_cream': M('DCD2BB', 0, .5, None, 'T_wood_light_N.jpg', .5, 1.0, detail=.5), 'mat_w2h_lacq_sage': M('8E9C86', 0, .45, None, 'T_wood_light_N.jpg', .7, 1.0, detail=.6), 'mat_w2h_lacq_blue': M('6F8596', 0, .45, None, 'T_wood_light_N.jpg', .7, 1.0, detail=.6), 'mat_w2h_lacq_wine': M('5E2430', 0, .5, None, 'T_wood_light_N.jpg', .6, 1.0, detail=.6), 'mat_w2h_lacq_green': M('566A55', 0, .4, None, 'T_wood_light_N.jpg', .9, 1.0, detail=.7),
})
# smoothness in the game = map alpha x value; the first-wave preview blends instead, so my own maps are previewed with the game's formula
_mat0 = lib.material
def _mat(name):
    if name in bpy.data.materials or not name.startswith('mat_w2h_') or not MATS[name]['metallicSmoothnessMap'] or not MATS[name]['metallicSmoothnessMap'].startswith('T_w2'): return _mat0(name)
    m = _mat0(name); nt = m.node_tree; b = nt.nodes['Principled BSDF']; ma = b.inputs['Roughness'].links[0].from_node; ma.inputs[1].default_value = -MATS[name]['smoothness']; ma.inputs[2].default_value = 1; return m
lib.material = _mat
class Kit(Prop):
    """boards get a loop of points a finger's breadth inside their edges: corners that end behind a frame no longer darken the whole board"""
    def box(s, x, y, z, w, d, h, mat, col=None, r=.008, seg=2, taper=None, **k):
        dim = (w, d, h)
        if taper or sorted(dim)[1] < .16: return Prop.box(s, x, y, z, w, d, h, mat, col, r=r, seg=seg, taper=taper, **k)
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); r = min(r, .49 * min(dim))
        for v in bm.verts: v.co = Vector((v.co.x * w, v.co.y * d, (v.co.z + .5) * h))
        for i in range(3):
            if dim[i] < .16: continue
            m = max(r * 1.6, min(.035, .2 * dim[i])); n = [0, 0, 0]; n[i] = 1; c = h / 2 if i == 2 else 0
            for q in (c - dim[i] / 2 + m, c + dim[i] / 2 - m): bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=[q * t for t in n], plane_no=n)
        if r > .0004: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > .35], offset=r, segments=seg, profile=.5, affect='EDGES', clamp_overlap=True)
        with s.at(x, y, z): s.bm(bm, mat, col, **k)
def prop(name, **o):
    def d(fn):
        def g(p): p.__class__ = Kit if p.__class__ is Prop else p.__class__; return fn(p)
        g.__doc__ = fn.__doc__; REG[name] = (g, o); return fn
    return d
# ------------------------------------------------------------------ boards, cushions
def bx(p, x, y, z, w, d, h, mat, col=None, r=.003, **k): p.box(x, y, z, w, d, h, mat, col, r=r, seg=1, **k)
def nz(v, s, seed=0): return noise.noise(Vector(v) * s + Vector((seed * 7.3, seed * 3.1, seed * 1.7)))
def puff(p, x, y, z, w, d, h, mat, col=None, r=.05, crown=.03, n=4, bulge=.008, wr=.003, pipe=None, seed=0, dent=None, both=False, arc=2, fn=None, **k):
    """upholstered block: rounded, crowned top, slightly uneven, optional piping (radius) round the upper and lower seam. dent=(dx,dy,depth,radius)"""
    a = (w / 2, d / 2, h / 2); r = min(r, *[q * .96 for q in a]); L = []
    for q in a:
        i = q - r; e = [i + r * math.tan(j / arc * pi / 4) for j in range(1, arc + 1)]; m = max(1, round(n * i / max(a))) if i > .012 else 1; L.append([-t for t in e[::-1]] + [i * (2 * j / m - 1) for j in range(m + 1)] + e)
    bm = bmesh.new(); V_ = {}
    def vert(c):
        kx = tuple(round(t, 5) for t in c)
        if kx not in V_: V_[kx] = bm.verts.new(c)
        return V_[kx]
    for ax in range(3):
        b, c = (ax + 1) % 3, (ax + 2) % 3
        for s in (-1, 1):
            for i in range(len(L[b]) - 1):
                for j in range(len(L[c]) - 1):
                    q = []
                    for u, v in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)): t = [0, 0, 0]; t[ax] = s * a[ax]; t[b] = L[b][u]; t[c] = L[c][v]; q.append(vert(t))
                    try: bm.faces.new(q if s > 0 else q[::-1])
                    except ValueError: pass
    for v in bm.verts:
        q = Vector([max(-(a[i] - r), min(a[i] - r, v.co[i])) for i in range(3)]); e = v.co - q; mx = max(abs(t) for t in e)
        if mx > 1e-9: v.co = q + e * (mx / e.length)
        u = [max(0, 1 - (v.co[i] / a[i]) ** 2) for i in range(3)]; t = v.co.z / a[2]; kz = (u[0] * u[1]) ** .55
        if t > 0: v.co.z += crown * kz * t
        elif both: v.co.z += crown * kz * t
        v.co.x += bulge * math.copysign(1, v.co.x) * (abs(v.co.x) / a[0]) ** 3 * (u[1] * u[2]) ** .6; v.co.y += bulge * math.copysign(1, v.co.y) * (abs(v.co.y) / a[1]) ** 3 * (u[0] * u[2]) ** .6
        if dent and t > 0: g = math.exp(-(((v.co.x - dent[0]) ** 2 + (v.co.y - dent[1]) ** 2) / dent[3] ** 2)); v.co.z -= dent[2] * g
        if wr: v.co += v.co.normalized() * wr * nz(v.co, 7, seed + 1) * 1.6
        if fn: v.co = Vector(fn(*v.co))
    with p.at(x, y, z + a[2]):
        if pipe:
            ex, ey = a[0] - r, a[1] - r; ring = []
            for cx, cy, a0 in ((ex, ey, 0), (-ex, ey, 90), (-ex, -ey, 180), (ex, -ey, 270)):
                for j in range(4): t = rad(a0 + 30 * j); ring.append((cx + r * .93 * cos(t), cy + r * .93 * sin(t)))
            for s in (1, -1):
                pts = []
                for px, py in ring:
                    for_mid = (px, py, s * (a[2] - r * .38)); pts.append(fn(*for_mid) if fn else for_mid)
                p.tube(pts, pipe, mat, col, 4, closed=True, **k)
        p.bm(bm, mat, col, **k)
def pillow2(p, x, y, z, w, d, h, mat, col=None, n=8, dent=0, seed=0, rx=0, rz=0, region=None, rmat='mat_w2h_prints_gloss', **k):
    """filled pillow: pulled-in corners, thin seam, a dent where a head was. lies flat at z, rx tips it"""
    vs, fs = [], []; m = n + 1
    def pt(i, j, s):
        u, v = 2 * i / n - 1, 2 * j / n - 1; u = math.copysign(1 - (1 - abs(u)) ** 1.35, u) if u else 0; v = math.copysign(1 - (1 - abs(v)) ** 1.35, v) if v else 0; t = ((1 - u ** 4) * (1 - v ** 4)) ** .5; pin = 1 - .10 * (abs(u) ** 3) * (1 - abs(v)) - .02; pinv = 1 - .10 * (abs(v) ** 3) * (1 - abs(u)) - .02
        q = Vector((u * w / 2 * pinv, v * d / 2 * pin, 0)); a = math.atan2(v, u); rw = 1 + .07 * sin(a * 9 + seed) * (max(abs(u), abs(v)) ** 2) + .16 * nz((u * 1.3, v * 1.3, s), 1.5, seed); q.z = h * (.5 + s * .5 * t * rw * (1.0 if s > 0 else .8))
        if s > 0 and dent: q.z -= dent * math.exp(-((u * 1.9) ** 2 + (v * 1.8 + .1) ** 2)) * t
        return q
    for s in (1, -1):
        b = len(vs); vs += [pt(i, j, s) for j in range(m) for i in range(m)]
        for j in range(n):
            for i in range(n): f = [b + j * m + i, b + j * m + i + 1, b + (j + 1) * m + i + 1, b + (j + 1) * m + i]; fs.append(f if s > 0 else f[::-1])
    bm = bmesh.new(); V_ = [bm.verts.new(v) for v in vs]; [bm.faces.new([V_[i] for i in f]) for f in fs]; bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0008)
    with p.at(x, y, z, rx=rx, rz=rz):
        p.bm(bm, mat, col, **k)
        if region:   # print on the upper half, following it exactly
            p.grid(lambda u, v: Vector(pt(1 + u * (n - 2), 1 + v * (n - 2), 1)) + Vector((0, 0, .0022)), n - 2, n - 2, rmat, region=region)
# ------------------------------------------------------------------ cloth
def drape(p, x, y, z, w, d, mat, nu=36, nv=36, tris=1800, frames=55, rz=0, uv='m', cut=None, pin=None, stiff=12, bend=.6, mass=.35, thick=.006, hem=.012, col_extra=None, only=None, skip=(), ground=True, flip=False, region=None, start=None, fric=12, selfcol=False, sm=2, ret=False, colr=None, keep=None, grow=0):
    """drops a cloth of w x d (metres) from height z over everything modelled so far and adds what comes to rest. uv 'm' = metres x tiling, '1' = whole texture once. pin = fn(u,v)->0..1 weight,
    start = fn(u,v)->xyz replaces the flat sheet, col_extra = fn(tmp prop) adds invisible bodies (knees, chair, a person), hem = visible thickness of the edge"""
    sc = bpy.context.scene; tmp = Prop('tmp'); tmp.M = Matrix(); (col_extra(tmp) if col_extra else None); vs, fs = [], []
    for nme, q in list(p.parts.items()) + list(tmp.parts.items()):
        if (only and nme not in only and q not in tmp.parts.values()) or nme in skip: continue
        b = len(vs); vs += q['v']; fs += [[b + i for i in f] for f in q['f']]
    if ground: b = len(vs); g = 4; vs += [Vector((-g, -g, .0)), Vector((g, -g, .0)), Vector((g, g, .0)), Vector((-g, g, .0))]; fs.append([b, b + 1, b + 2, b + 3])
    bmc = bmesh.new(); V_ = [bmc.verts.new(v) for v in vs]
    for f in fs:
        try: bmc.faces.new([V_[i] for i in f])
        except ValueError: pass
    bmesh.ops.triangulate(bmc, faces=bmc.faces); me = bpy.data.meshes.new('col'); bmc.to_mesh(me); bmc.free(); co = bpy.data.objects.new('col', me); sc.collection.objects.link(co); co.modifiers.new('c', 'COLLISION'); co.collision.thickness_outer = thick; co.collision.cloth_friction = fric; co.collision.damping = .3
    G = p.M @ Matrix.Translation((x, y, z)) @ rot(0, 0, rz); bm = bmesh.new(); ul = None; vv = []; uvs = []; t = MATS[mat]['tiling'] if not mat.startswith('mat_pal') else 1; r4 = p._reg(region, mat) if region else None
    for j in range(nv + 1):
        for i in range(nu + 1):
            u, v = i / nu, j / nv; q = Vector(start(u, v)) if start else Vector(((u - .5) * w, (v - .5) * d, .004 * nz((u, v, 0), 9))); vv.append(bm.verts.new(G @ q))
            uvs.append((r4[0] + (r4[2] - r4[0]) * u, r4[1] + (r4[3] - r4[1]) * v) if r4 else (u, v) if uv == '1' else (u * w * t, v * d * t))
    ul = bm.loops.layers.uv.new('u')
    for j in range(nv):
        for i in range(nu):
            if cut and cut((i + .5) / nu, (j + .5) / nv): continue
            ix = [j * (nu + 1) + i, j * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i]; f = bm.faces.new([vv[k] for k in ix])
            for l, k in zip(f.loops, ix): l[ul].uv = uvs[k]
    dead = [v for v in bm.verts if not v.link_faces]; keepv = {v: i for i, v in enumerate(vv)}; [bm.verts.remove(v) for v in dead]; bm.verts.index_update()
    me2 = bpy.data.meshes.new('cl'); pins = [(v.index, pin(keepv[v] % (nu + 1) / nu, keepv[v] // (nu + 1) / nv)) for v in bm.verts] if pin else []; bm.to_mesh(me2); bm.free(); ob = bpy.data.objects.new('cl', me2); sc.collection.objects.link(ob)
    m = ob.modifiers.new('cloth', 'CLOTH'); s = m.settings; s.quality = 7; s.mass = mass; s.tension_stiffness = s.compression_stiffness = stiff; s.shear_stiffness = stiff * .5; s.bending_stiffness = bend; s.tension_damping = s.compression_damping = 8; s.shear_damping = 6; s.bending_damping = .6; s.air_damping = 1.6; s.shrink_min = -grow
    if pin: vg = ob.vertex_groups.new(name='pin'); [vg.add([i], w_, 'REPLACE') for i, w_ in pins if w_ > 0]; s.vertex_group_mass = 'pin'
    m.collision_settings.collision_quality = 3; m.collision_settings.distance_min = thick; m.collision_settings.use_self_collision = selfcol; m.collision_settings.self_distance_min = thick; m.point_cache.frame_start = 1; m.point_cache.frame_end = frames; sc.frame_start = 1; sc.frame_end = frames
    for f in range(1, frames + 1): sc.frame_set(f)
    out = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(ob); bpy.data.objects.remove(co); bm = bmesh.new(); bm.from_mesh(out); bpy.data.meshes.remove(out)
    for _ in range(sm): bmesh.ops.smooth_vert(bm, verts=bm.verts, factor=.35, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    bm = _decimate(bm, tris); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    if keep: keep(bm)
    bm.normal_update(); ul = bm.loops.layers.uv.verify(); nup = sum((f.normal.z * f.calc_area() for f in bm.faces))
    if (nup < 0) != flip: bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.normal_update()
    if hem:   # the turned-in edge: a narrow band following the border inwards
        lay = {}; E = [e for e in bm.edges if e.is_boundary]; nr = {v: v.normal.copy() for e in E for v in e.verts}; uu = {v: v.link_loops[0][ul].uv.copy() for v in nr}
        for v, n in nr.items(): lay[v] = bm.verts.new(v.co - n * hem)
        for e in E:
            l = e.link_loops[0]; a_, b_ = l.vert, l.link_loop_next.vert; f = bm.faces.new([b_, a_, lay[a_], lay[b_]])
            for lo, q in zip(f.loops, (b_, a_, a_, b_)): lo[ul].uv = uu[q]
    if ret: return bm
    Mi = p.M.inverted(); bm.verts.index_update(); uvv = [None] * len(bm.verts)
    for v in bm.verts: uvv[v.index] = tuple(v.link_loops[0][ul].uv) if v.link_loops else (0, 0)
    p.add([Mi @ v.co for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces], mat, colr, uv=uvv); bm.free()
def ghost_person(q, x, y, sit=True, face=-1, s=1.0):
    """invisible body under a sheet for the simulation"""
    with q.at(x, y, 0, sc=s):
        q.ball(0, 0, 1.13 if sit else 1.55, .14, MT, 'grey'); q.ball(0, 0, .75 if sit else 1.2, .22, MT, 'grey', sc=(1, .8, 1.4))
# ------------------------------------------------------------------ hardware
def knob(p, x, y, z, r=.015, mat=STEEL, col='brass', out=.026): p.lathe(x, y, z, [(0, out), (r * .7, out - .001), (r, out - r * .45), (r * .82, out - r * .95), (r * .42, out - r * 1.2), (r * .42, .003), (r * .8, .002), (r * .8, 0)][::-1], mat, col, 10, axis='y')
def pull(p, x, y, z, L, vert=False, r=.005, out=.028, mat=STEEL, col='steel'):
    a = L / 2; q = [(-a, 0), (-a, -out), (a, -out), (a, 0)]; e = .010; q = [(-a, 0), (-a, -out + e), (-a + e, -out), (a - e, -out), (a, -out + e), (a, 0)]; p.tube([(x, y + d, z + t) if vert else (x + t, y + d, z) for t, d in q], r, mat, col, 6)
def cup(p, x, y, z, w=.075, mat=STEEL, col='brass'): p.grid(lambda u, v: (x + w / 2 * (2 * u - 1), y - .022 * sin(pi * (.08 + .84 * u)) ** .5 * sin(pi / 2 * (1 - v)) ** .8 - .001, z + .028 * v), 8, 4, mat, col)
def tag(p, n, x, y, z, rz=0, face='-y', drop=.055, s=1.0, tip=6, r=None):
    """price tag hanging from a loop of string at (x,y,z); rz turns it"""
    r = r or random.Random(f'{n}{x:.2f}{z:.2f}'); a = r.uniform(-tip, tip); w, h = .066 * s, .108 * s
    with p.at(x, y, z, rz={'-y': 0, 'y': 180, 'x': 90, '-x': -90}[face] + rz, ry=a):
        for q in (-1, 1): p.bar((q * .004, .004, .006), (0, -.004, -drop - .012 * s), .0011, MT, 'ivory', 3, caps=False)
        with p.at(0, -.005, -drop, rx=3): bx(p, 0, 0, -h, w, .0014, h, MT, 'cream', r=0); p.quad(0, -.0013, -h / 2, w, h, f'w2_tag_{n}', 'mat_w2h_prints')
def card(p, reg, x, y, z, w, face='-y', mat='mat_w2h_prints', back='cream', t=.002, **k):
    h = w / PRN[reg][4]; p.quad(x, y, z, w, h, reg, mat, face, **k); return h
# ------------------------------------------------------------------ doors
def leaf(p, name, x, y, z, w, h, mat, hinge=-1, t=.022, style='shaker', fr=.055, hw='knob', hx=None, hz=None, n=None, col=None, panel=None, hcol='brass', back=True):
    """hinged leaf as its own part; closed at rotation 0, front face at y. hinge -1 = left edge as seen from the front, 1 = right edge. y = front plane"""
    from contextlib import nullcontext
    with (p.part(name, pivot=(x + hinge * w / 2, y + t / 2, z)) if name else nullcontext()), p.at(x, y + t / 2, z):
        g = .0015; W, H = w - 2 * g, h - 2 * g
        if style == 'slab': bx(p, 0, 0, g, W, t, H, mat, col, r=.0025)
        else:
            [bx(p, s * (W / 2 - fr / 2), 0, g, fr, t, H, mat, col, r=.002, grain=2) for s in (-1, 1)]; rails = [g, H - fr] + ([H * .46] if style in ('slat2', 'shaker2') else []); [bx(p, 0, 0, q, W - 2 * fr, t, fr, mat, col, r=.002, grain=0) for q in rails]
            if style.startswith('slat'):
                spans = [(g + fr, H - fr)] if style == 'slat' else [(g + fr, H * .46), (H * .46 + fr, H - fr)]; N = n or 26; tot = sum(b - a for a, b in spans)
                for a, b in spans:
                    k = max(2, round(N * (b - a) / tot)); st = (b - a) / k
                    for i in range(k):
                        with p.at(0, 0, a + (i + .5) * st, rx=-38): bx(p, 0, 0, -.003, W - 2 * fr + .004, st * .92, .006, mat, col, r=0, grain=0)
            else:
                spans = [(g + fr, H - fr)] if style != 'shaker2' else [(g + fr, H * .46), (H * .46 + fr, H - fr)]
                for a, b in spans: bx(p, 0, .002, a - .004, W - 2 * fr + .008, t * .42, b - a + .008, panel or mat, col if not panel else None, r=0, grain=2)
        kx = (hx if hx is not None else -hinge * (W / 2 - fr / 2)); kz = hz if hz is not None else h * .5
        if hw == 'knob': knob(p, kx, -t / 2, kz, col=hcol)
        elif hw == 'bar': pull(p, kx, -t / 2, kz, .13, True, col=hcol)
        elif hw == 'cup': cup(p, kx, -t / 2, kz, col=hcol)
def drawer(p, x, y, z, w, h, mat, t=.02, hw='knob', col=None, hcol='brass', nh=1, fr=0):
    bx(p, x, y + t / 2, z, w, t, h, mat, col, r=.0035, grain=0)
    for i in range(nh):
        q = x + ((i + .5) / nh - .5) * w * (1.0 if nh > 1 else 0); (knob(p, q, y, z + h / 2, col=hcol) if hw == 'knob' else cup(p, q, y, z + h / 2 - .01, col=hcol) if hw == 'cup' else pull(p, q, y, z + h / 2, .11, col=hcol))
def turned(p, x, y, z, h, r, mat, col=None, seg=12, k=0):
    """turned furniture leg"""
    P = [(0, 0), (.45, 0), (.55, .03), (.42, .06), (.55, .16), (.72, .40), (.86, .62), (.62, .68), (.95, .72), (.95, .76), (.62, .79), (1, .84), (1, 1), (0, 1)] if not k else [(0, 0), (.5, 0), (.62, .05), (.9, .9), (1, 1), (0, 1)]
    p.lathe(x, y, z, [(a * r, b * h) for a, b in P], mat, col, seg, grain=2)
BOOKC = ['burgundy', 'navy', 'tan', 'cream', 'charcoal', 'rust', 'stone', 'brown', 'bone', 'bone', 'olive', 'darkred', 'gunmetal', 'soil', 'cream']
def books(p, x0, x1, y, z, r, d=.19, h=(.18, .27), lean=True, cols=BOOKC):
    """row of books from x0 to x1, spines at y (front)"""
    x = x0; last = False
    while x < x1 - .02:
        t = r.uniform(.016, .046); hh = r.uniform(*h); dd = r.uniform(.8, 1) * d; c = r.choice(cols); a = 0
        if x + t > x1: break
        if lean and not last and r.random() < .06: a = r.uniform(6, 13); t += hh * sin(rad(a)) * .5
        with p.at(x + (t if not a else .012), y + dd / 2 + r.uniform(0, .014), z, ry=-a if a else 0):
            q = t if not a else .026; bx(p, -q / 2 if not a else q / 2, 0, 0, q, dd, hh, MT, c, r=.0018 if r.random() < .3 else 0)
            if r.random() < .55: [bx(p, -q / 2 if not a else q / 2, -dd / 2 - .0006, hh * k_, q * .98, .001, hh * .035, MT, r.choice(('gold', 'cream', 'bone')), r=0) for k_ in ((.16, .80) if r.random() < .5 else (.70,))]
        x += t + .001; last = bool(a)
def carcass(p, W, D, H, mat, t=.02, z=0, back=True, bmat=None, top=True, bottom=True, x=0, y=0, col=None):
    [bx(p, x + s * (W / 2 - t / 2), y, z, t, D, H, mat, col, grain=2) for s in (-1, 1)]
    if top: bx(p, x, y, z + H - t, W - 2 * t, D, t, mat, col, grain=0)
    if bottom: bx(p, x, y, z, W - 2 * t, D, t, mat, col, grain=0)
    if back: bx(p, x, y + D / 2 - .004, z + t, W - 2 * t, .006, H - 2 * t, bmat or mat, col, r=0, grain=2)
def hanger(p, x, y, z, rz=0, w=.40, mat='mat_w2h_beech', col=None):
    with p.at(x, y, z, rz=rz):
        p.tube(cr([(0, 0, -.052), (0, 0, -.026), (.016, 0, -.012), (.013, 0, .004), (-.003, 0, .009), (-.014, 0, -.002)], 3), .0019, STEEL, 'steel', 5)
        for s in (-1, 1): p.tube([(0, 0, -.055), (s * w * .2, 0, -.068), (s * w * .42, 0, -.105), (s * w * .5, 0, -.135)], [.010, .011, .010, .006], mat, col, 6, sx=.62)
        p.bar((-w * .43, 0, -.122), (w * .43, 0, -.122), .0045, mat, col, 6)

def ring(a, b, n=32, e=2.0):
    """superellipse outline (counter-clockwise from above)"""
    return [(a * math.copysign(abs(cos(t)) ** (2 / e), cos(t)), b * math.copysign(abs(sin(t)) ** (2 / e), sin(t))) for t in (2 * pi * i / n for i in range(n))]
def loft(p, prof, mat, col=None, n=32, e=2.0, cx=0, cy=0, z=0, caps=(True, True), smooth=True, off=None, **k):
    """rings (half width, half depth, height[, exponent[, dx, dy]]) joined bottom to top; the outside faces out when height grows"""
    vs, fs = [], []
    for q in prof:
        a, b, h = q[:3]; ee = q[3] if len(q) > 3 else e; dx, dy = q[4:6] if len(q) > 5 else (0, 0); vs += [(cx + dx + u, cy + dy + v, z + h) for u, v in ring(a, b, n, ee)]
    for j in range(len(prof) - 1):
        for i in range(n): i2 = (i + 1) % n; fs.append([j * n + i, j * n + i2, (j + 1) * n + i2, (j + 1) * n + i])
    m = len(prof) - 1
    if caps[0]: c = len(vs); vs.append((cx + (prof[0][4] if len(prof[0]) > 5 else 0), cy + (prof[0][5] if len(prof[0]) > 5 else 0), z + prof[0][2])); fs += [[c, (i + 1) % n, i] for i in range(n)]
    if caps[1]: c = len(vs); vs.append((cx + (prof[-1][4] if len(prof[-1]) > 5 else 0), cy + (prof[-1][5] if len(prof[-1]) > 5 else 0), z + prof[-1][2])); fs += [[c, m * n + i, m * n + (i + 1) % n] for i in range(n)]
    p.add(vs, fs, mat, col, smooth=smooth, **k)
def basin_top(p, W, D, H, x, y, z, a, b, depth, mat, col=None, nx=22, ny=16, e=2.6, dy=0, lip=.006, r=.012):
    """slab with a bowl sunk into it, one continuous skin"""
    bx(p, x, y, z, W, D, H, mat, col, r=.004) if 0 else None
    def h(u, v):
        q = (abs(u / a) ** e + abs((v - dy) / b) ** e) ** (1 / e); t = min(1, max(0, (1.0 - q) / .42)); s = t * t * (3 - 2 * t); return -depth * s + lip * math.exp(-((q - 1.03) / .05) ** 2)
    def ax(w, c, r_, n):
        """grid lines, denser across the bowl"""
        L = sorted({-w / 2, w / 2, *[c + r_ * 1.06 * (2 * i / (n - 2) - 1) for i in range(n - 1)]}); return [t for t in L if -w / 2 - 1e-6 <= t <= w / 2 + 1e-6]
    X, Y = ax(W, 0, a, nx), ax(D, dy, b, ny); m = len(X); vs = [(x + u, y + v, z + H + h(u, v)) for v in Y for u in X]; fs = [[j * m + i, j * m + i + 1, (j + 1) * m + i + 1, (j + 1) * m + i] for j in range(len(Y) - 1) for i in range(m - 1)]; p.add(vs, fs, mat, col)
    for s in (-1, 1): p.quad(x + s * W / 2, y, z + H / 2, D, H, None, mat, 'x' if s > 0 else '-x') if not mat.startswith('mat_pal') else None; p.quad(x, y + s * D / 2, z + H / 2, W, H, None, mat, 'y' if s > 0 else '-y')
    [p.quad(x, y + s * (D / 2 - .02), z, W, .04, None, mat, '-z') for s in (-1, 1)]   # only the rim from below: a full underside would cut through the bowl
def tap(p, x, y, z, h=.15, reach=.12, col='steel', r=.010, face=-1):
    p.lathe(x, y, z, [(0, 0), (.026, 0), (.027, .006), (.019, .012), (.017, .045), (0, .046)], STEEL, col, 14); p.tube(cr([(x, y, z + .03), (x, y, z + h * .75), (x, y + face * reach * .25, z + h), (x, y + face * reach * .8, z + h * .92), (x, y + face * reach, z + h * .70)], 5), r, STEEL, col, 8)
    with p.at(x, y - face * .004, z + .045, rx=-14 * face): p.box(0, face * .025, 0, .016, .075, .008, STEEL, col, r=.003, seg=1)
# ------------------------------------------------------------------ cut panels, parts that stand turned
from mathutils.geometry import tessellate_polygon
def soft(pts, r, n=3):
    """outline with every corner rounded by r (a number or one per corner)"""
    out = []; m = len(pts); R = r if isinstance(r, (list, tuple)) else [r] * m
    for i in range(m):
        a, b, c = (Vector(pts[k % m]) for k in (i - 1, i, i + 1)); q = min(R[i], (a - b).length * .48, (c - b).length * .48)
        if q < 1e-5: out.append(tuple(b)); continue
        s, e = b + (a - b).normalized() * q, b + (c - b).normalized() * q; out += [tuple(s * (1 - t) ** 2 + b * 2 * t * (1 - t) + e * t * t) for t in (j / n for j in range(n + 1))]
    return out
def slot(cx, cy, w, h, n=5):
    """rounded opening"""
    r = h / 2 if h < w else w / 2; return [(cx + sx * (w / 2 - r) + r * cos(rad(a)), cy + sy * (h / 2 - r) + r * sin(rad(a))) for sx, sy, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)) for a in (a0 + 90 * i / n for i in range(n + 1))]
def panel(p, pts, holes, t, out, inn, edge=None, region=None, box=None, icol=None, ecol=None, ocol=None):
    """board in the x-z plane, front (print `region`, stretched over `box` x0,z0,x1,z1) at y = 0 facing -y, back at y = t, with openings"""
    loops = [pts] + list(holes); tri = tessellate_polygon([[Vector((x, z, 0)) for x, z in l] for l in loops]); P = [q for l in loops for q in l]; x0, z0, x1, z1 = box or (min(q[0] for q in pts), min(q[1] for q in pts), max(q[0] for q in pts), max(q[1] for q in pts))
    def turn(f, s): a, b, c = (Vector(P[i]) for i in f); return tuple(f) if ((b - a).cross(c - a) > 0) == (s > 0) else tuple(f)[::-1]
    uv = None
    if region: u0, v0, u1, v1 = p._reg(region, out); uv = [(u0 + (u1 - u0) * min(1, max(0, (x - x0) / (x1 - x0))), v0 + (v1 - v0) * min(1, max(0, (z - z0) / (z1 - z0)))) for x, z in P]
    p.add([(x, 0, z) for x, z in P], [turn(f, 1) for f in tri], out, ocol, uv=uv); p.add([(x, t, z) for x, z in P], [turn(f, -1) for f in tri], inn, icol)
    for l in loops:
        area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(l, l[1:] + l[:1])); L = l if (area > 0) == (l is pts) else l[::-1]; n = len(L)
        for i in range(n): a, b = L[i], L[(i + 1) % n]; p.add([(a[0], 0, a[1]), (a[0], t, a[1]), (b[0], t, b[1]), (b[0], 0, b[1])], [(0, 1, 2, 3)], edge or inn, ecol if edge else icol)
class Turned(Kit):
    """prop with parts that stand turned about the vertical: p.__class__ = Turned; p.turn = {part: degrees}. Their own front is their local front, so they can be spun about it in the game. p.body = size to report when a thin part (a rod) reaches far out"""
    @property
    def objs(s): return s.__dict__.get('_o')
    @objs.setter
    def objs(s, L):
        for o in L:
            a = rad(s.turn.get(o.name, 0))
            if a: o.data.transform(Matrix.Rotation(-a, 4, 'Z')); o.rotation_euler = (0, 0, a)
        bpy.context.view_layer.update(); s.__dict__['_o'] = L
        if getattr(s, 'body', None): s.size = Vector(s.body)
