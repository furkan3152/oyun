"""The key picture of the shop page and of the window title: the street of the menu, somebody who stands before the window, and somebody who looks at you.
/opt/bl/bin/python key_set.py OUT PEEKY.blend SHADOW.blend [--w 2560] [--spp 64] [--square] [--name key]      PEEKY.blend: peeky_still.py OUT idle_peek 120 --fur 700000 --head --smile .85; SHADOW.blend: the same tool, idle_sway 150
One lamp: over the place in the window that is still free. It draws the one who stands before it as a dark shape and throws his shadow at us; and the shadow is not his.
The lamps come out on sheets of their own (menu_set.layers), key_grade.py makes the picture. At 2560 it needs more than 4 GB in one go: --crop in four strips, key_join.py puts the sheets together."""
import sys, os, math, argparse
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
a = argparse.ArgumentParser(); a.add_argument('out'); a.add_argument('peeky'); a.add_argument('shadow'); a.add_argument('--w', type=int, default=2560); a.add_argument('--spp', type=int, default=64); a.add_argument('--square', action='store_true'); a.add_argument('--name', default='key'); a.add_argument('--crop'); a.add_argument('--thr', type=int, default=2); Q = a.parse_args(); os.makedirs(Q.out, exist_ok=True)
import menu_set as M
M.A_ = argparse.Namespace(out=Q.out); M.board = lambda *k: None; M.SIGN = ''          # the board would stand in the picture, and the shop has another name tonight
# the camera looks straight at the wall, as the menu does; x, y, z (layout), then what it sees of the wall in metres: left, right, top, bottom
VIEW = (2.55, 2.00, 10.6, 2.40, 4.18) if not Q.square else (3.1, 2.00, 10.6, 3.90, 4.42)      # x, eye, z, middle of the picture at the wall, upper edge at the wall
WIDE = 9.7 if not Q.square else 5.6                                                             # metres of the wall from left to right
MAN = (4.87, 0., .82)                                                                            # seen from here he is the one on eight
FACE = dict(d=1.72, u=-.345, v=-.015, turn=16) if not Q.square else dict(d=2.0, u=-.285, v=-.105, turn=13)   # his face: distance, and where in the picture (share of the width / height from the middle)
TITLE = (3.36, 3.69, .64) if not Q.square else (3.66, 3.69, .60)                               # middle of the letters, height of their middle, size
def main():
    import bpy, numpy as np; from mathutils import Vector, Matrix
    bpy, S, blend = M.build(); M.people(bpy, S, 'a'); M.wax(bpy, .26)
    import danny_rig as R
    def group(objs, at, yaw, scale=1.):
        e = bpy.data.objects.new('group', None); S.collection.objects.link(e)
        for o in objs:
            if o.parent is None: o.parent = e
        e.location = (at[0], -at[2], at[1]); e.rotation_euler = (0, 0, math.radians(yaw)); e.scale = (scale,) * 3; return e
    rig, man = R.load({}); R.stand(rig); R.spin(rig, 'Head', 'Z', 4); group(man, MAN, 176)
    for o in man: o.visible_shadow = o.type != 'MESH'
    def peeky(path):
        with bpy.data.libraries.load(path, link=False) as (src, dst): dst.objects = list(src.objects)
        r = [o for o in dst.objects if o is not None]; [S.collection.objects.link(o) for o in r]
        for o in r: o.hide_render = o.name.startswith('Peeky_Inner')
        return r
    cx, cy, cz, mid, top = VIEW; h_ = WIDE * (1 if Q.square else 9 / 16); K = WIDE / cz                   # share of the picture -> slope
    near = peeky(Q.peeky); eye = Vector((-.035, -.39, 2.0)); d = FACE['d']; vy = (top - h_ / 2 - cy) / cz
    face = Vector((cx + ((mid - cx) / cz + FACE['u'] * K) * d, -(cz - d), cy + (vy + FACE['v'] * h_ / cz) * d)); turn = FACE['turn']; e = group(near, (0, 0, 0), turn); e.location = face - Matrix.Rotation(math.radians(turn), 3, 'Z') @ eye
    for o in near: o.lightgroup = 'eye'                                             # what burns in his head has a sheet of its own
    # the shadow of somebody else
    far = peeky(Q.shadow)
    for o in far: o.visible_camera = o.visible_glossy = o.visible_diffuse = o.visible_transmission = False; o.hide_render = o.hide_render or o.name.startswith('Peeky_Eyes')
    group(far, (MAN[0], 0, MAN[2] + .03), 143, .92)
    def lamp(kind, loc, to, power, col, name, size=.03, angle=40, blend_=.5, size_y=None, only=None):
        l = bpy.data.lights.new(name, kind); l.energy = power; l.color = blend.lin(col)
        if kind == 'SPOT': l.spot_size = math.radians(angle); l.spot_blend = blend_; l.shadow_soft_size = size
        else: l.shape = 'RECTANGLE'; l.size = size; l.size_y = size_y or size
        o = bpy.data.objects.new(name, l); S.collection.objects.link(o); A, B_ = [Vector((v[0], -v[2], v[1])) for v in (loc, to)]; o.location = A; o.rotation_euler = (B_ - A).to_track_quat('-Z', 'Y').to_euler(); o.lightgroup = name
        if only: c = bpy.data.collections.new(name + '_only'); [c.objects.link(q) for q in only]; o.light_linking.receiver_collection = c
        return o
    for o in list(bpy.data.objects):
        if o.type == 'LIGHT' and o.lightgroup in ('l1', 'l2', 'l3', 'l4', 'l5', 'l6', 'l7', 'board', 'far'): bpy.data.objects.remove(o)
    everything = [o for o in bpy.data.objects if o.type in ('MESH', 'CURVES') and o not in near]
    lamp('SPOT', (5.50, 2.85, -.13), (MAN[0] - 1.1, .1, MAN[2] + 1.7), 950, '#ffc274', 'throw', .02, 66, .35, only=everything)         # the same lamp, the part of its light that comes out through the glass
    # him: the light of the window comes from behind him and only finds his edge, the seam and the hairs that stand up. His face is not lit, it is guessed: the lens, the line of the mouth, and then one is not sure
    f = (face.x, face.z, -face.y); lamp('AREA', (f[0] + .80, f[1] + .34, f[2] - .92), f, 16, '#ffc98a', 'rim', .16, size_y=.5, only=near); lamp('AREA', (f[0] + 1.05, f[1] - .50, f[2] + .25), f, 1.2, '#cfc4ae', 'face', .3, only=near)
    # the letters of the shop
    c = bpy.data.curves.new('title', 'FONT'); c.body = '1 WATCHING'; c.font = bpy.data.fonts.load(M.ROOT + '/game/Assets/Art/UI/Fonts/Corben-Bold.ttf'); c.size = TITLE[2] / .70; c.extrude = .035; c.bevel_depth = .006; c.bevel_resolution = 2; c.align_x = 'CENTER'; c.align_y = 'CENTER'; c.space_character = 1.03
    t = bpy.data.objects.new('title', c); S.collection.objects.link(t); t.location = (TITLE[0], -.36, TITLE[1]); t.rotation_euler = (math.pi / 2, 0, 0); m = bpy.data.materials.new('sign'); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (.80, .74, .60, 1); b.inputs['Roughness'].default_value = .38; c.materials.append(m)
    lamp('AREA', (TITLE[0], TITLE[1] - 1.5, 2.6), (TITLE[0], TITLE[1], .3), 60, '#ffe2b4', 'title', 3.6, size_y=.3, only=[t])
    c = bpy.data.cameras.new('cam'); o = bpy.data.objects.new('cam', c); S.collection.objects.link(o); S.camera = o; o.location = (cx, -cz, cy); o.rotation_euler = (math.pi / 2, 0, 0); c.sensor_width = 36; c.sensor_fit = 'HORIZONTAL'; c.lens = 36 * cz / WIDE; c.shift_x = (mid - cx) / WIDE; c.shift_y = (top - h_ / 2 - cy) / WIDE; c.dof.use_dof = True; c.dof.focus_distance = 3.0; c.dof.aperture_fstop = 16.; c.clip_start = .05
    w, h = Q.w, Q.w if Q.square else Q.w * 9 // 16; M.cycles(bpy, S, Q.spp, Q.thr); S.render.resolution_x, S.render.resolution_y = w, h; S.render.resolution_percentage = 100; S.cycles.max_bounces = 6; S.cycles.transparent_max_bounces = 12
    if Q.crop: x0, x1, y0, y1 = map(float, Q.crop.split(',')); q = S.render; q.use_border = q.use_crop_to_border = True; q.border_min_x, q.border_max_x, q.border_min_y, q.border_max_y = x0, x1, 1 - y1, 1 - y0
    f = f'{Q.out}/{Q.name}'; n = M.layers(bpy, S, f); S.render.image_settings.file_format = 'OPEN_EXR'; S.render.filepath = f + '_all.exr'; bpy.ops.render.render(write_still=False); print('LAYERS', f, n)
main()
