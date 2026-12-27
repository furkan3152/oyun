"""The key picture of the shop page and of the window title: the street of the menu, somebody who stands before the window, and somebody who looks at you.
/opt/bl/bin/python key_set.py OUT PEEKY.blend [--w 2560] [--spp 64] [--square] [--name key]      PEEKY.blend: peeky_still.py ... idle_peek 120 --fur ... --head
One lamp: over the place in the window that is still free. It draws the one who stands before it as a dark shape and throws his shadow at us; and the shadow is not his."""
import sys, os, math, argparse
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
a = argparse.ArgumentParser(); a.add_argument('out'); a.add_argument('peeky'); a.add_argument('--w', type=int, default=2560); a.add_argument('--spp', type=int, default=64); a.add_argument('--square', action='store_true'); a.add_argument('--name', default='key'); a.add_argument('--crop'); a.add_argument('--thr', type=int, default=2); Q = a.parse_args(); os.makedirs(Q.out, exist_ok=True)
import menu_set as M
M.A_ = argparse.Namespace(out=Q.out); M.board = lambda *k: None                   # the board would stand in the picture
CAM, YAW, HF = (1.6, 1.42, 6.6), 20., 62.                                              # eye (layout), degrees to the right, picture angle of the wide one
MAN = (4.0, 0., 1.4)
def main():
    import bpy, numpy as np; from mathutils import Vector, Matrix
    bpy, S, blend = M.build(); M.people(bpy, S, 'a'); M.wax(bpy, .40)
    import danny_rig as R
    def group(objs, at, yaw, scale=1.):
        e = bpy.data.objects.new('group', None); S.collection.objects.link(e)
        for o in objs:
            if o.parent is None: o.parent = e
        e.location = (at[0], -at[2], at[1]); e.rotation_euler = (0, 0, math.radians(yaw)); e.scale = (scale,) * 3; return e
    rig, man = R.load({}); R.stand(rig); R.spin(rig, 'Head', 'Z', 6); group(man, MAN, 172)
    for o in man: o.visible_shadow = o.type != 'MESH'
    def peeky(tag):
        with bpy.data.libraries.load(Q.peeky, link=False) as (src, dst): dst.objects = [n for n in src.objects if tag or 'fur_preview' not in n]
        r = [o for o in dst.objects if o is not None]; [S.collection.objects.link(o) for o in r]
        for o in r:
            if o.name.startswith('Peeky_Inner'): o.hide_render = True
        return r
    near = peeky(True); eye = Vector((-.035, -.39, 2.0)); d, side, tilt, sc = 1.28, -.31, 0., 1.   # his face: this far away, this far left (share of the distance)
    yaw = math.radians(YAW); fwd, rt = Vector((math.sin(yaw), math.cos(yaw), 0)), Vector((math.cos(yaw), -math.sin(yaw), 0)); face = Vector((CAM[0], -CAM[2], CAM[1])) + fwd * d + rt * (side * d) + Vector((0, 0, .06)); turn = math.degrees(math.atan2(fwd.x, fwd.y)) * -1 + 14
    e = group(near, (0, 0, 0), turn); e.location = face - Matrix.Rotation(math.radians(turn), 3, 'Z') @ eye; print('PEEKY', [round(v, 2) for v in e.location], turn)
    for o in near: o.lightgroup = 'eye'                                             # what burns in his head has a sheet of its own
    # what he looks round: an edge that is only dark
    bpy.ops.mesh.primitive_cube_add(size=1); p = bpy.context.object; p.name = 'edge'; p.scale = (.7, .5, 3.4); m = bpy.data.materials.get('mat_wood_smoked') or bpy.data.materials[0]; p.data.materials.append(m); ex = Matrix.Rotation(math.radians(turn), 3, 'Z') @ (Vector((-.50 - .35, -.40, 0)) - eye) + face; p.location = (ex.x, ex.y, 1.7); p.rotation_euler = (0, 0, math.radians(turn))
    # the shadow of somebody else
    far = peeky(False)
    for o in far:
        if o.type == 'MESH': o.visible_camera = o.visible_glossy = o.visible_diffuse = o.visible_transmission = False
    group(far, (MAN[0] + .02, 0, MAN[2] + .1), 172, .86)
    def lamp(kind, loc, to, power, col, name, size=.03, angle=40, blend_=.5, size_y=None):
        l = bpy.data.lights.new(name, kind); l.energy = power; l.color = blend.lin(col)
        if kind == 'SPOT': l.spot_size = math.radians(angle); l.spot_blend = blend_; l.shadow_soft_size = size
        else: l.shape = 'RECTANGLE'; l.size = size; l.size_y = size_y or size
        o = bpy.data.objects.new(name, l); S.collection.objects.link(o); A, B_ = [Vector((v[0], -v[2], v[1])) for v in (loc, to)]; o.location = A; o.rotation_euler = (B_ - A).to_track_quat('-Z', 'Y').to_euler(); o.lightgroup = name; return o
    for o in list(bpy.data.objects):
        if o.type == 'LIGHT' and o.lightgroup in ('l1', 'l2', 'l3', 'l4', 'l5', 'l6', 'l7', 'board'): bpy.data.objects.remove(o)
    lamp('SPOT', (5.05, 2.95, -.34), (MAN[0] - .5, .2, MAN[2] + 1.6), 900, '#ffc274', 'throw', .03, 70, .6)       # the same lamp, the part of its light that comes out through the glass
    f3 = (face.x, face.z, -face.y); lamp('AREA', (f3[0] + 1.15, f3[1] + .75, f3[2] + .55), f3, 5., '#ffd9a0', 'face', .16)   # what of it comes back from the other side of the street
    lamp('AREA', (f3[0] + .75, f3[1] + .65, f3[2] - 1.1), f3, 16, '#ffc274', 'rim', .30)
    c = bpy.data.cameras.new('cam'); o = bpy.data.objects.new('cam', c); S.collection.objects.link(o); S.camera = o; o.location = (CAM[0], -CAM[2], CAM[1]); o.rotation_euler = (math.radians(90.5), 0, -yaw); c.sensor_width = 36; c.sensor_fit = 'HORIZONTAL'; c.lens = 18 / math.tan(math.radians(HF / 2)); c.dof.use_dof = True; c.dof.focus_distance = d - .12; c.dof.aperture_fstop = 11.; c.clip_start = .05
    w, h = Q.w, Q.w * 9 // 16
    if Q.square: w = h = Q.w; c.lens *= 1.25; c.shift_x = -.03; c.shift_y = -.02
    M.cycles(bpy, S, Q.spp, Q.thr); S.render.resolution_x, S.render.resolution_y = w, h; S.render.resolution_percentage = 100; S.cycles.max_bounces = 6; S.cycles.transparent_max_bounces = 12
    if Q.crop: x0, x1, y0, y1 = map(float, Q.crop.split(',')); q = S.render; q.use_border = q.use_crop_to_border = True; q.border_min_x, q.border_max_x, q.border_min_y, q.border_max_y = x0, x1, 1 - y1, 1 - y0
    f = f'{Q.out}/{Q.name}'; n = M.layers(bpy, S, f); S.render.image_settings.file_format = 'OPEN_EXR'; S.render.filepath = f + '_all.exr'; bpy.ops.render.render(write_still=False); print('LAYERS', f, n)
main()
