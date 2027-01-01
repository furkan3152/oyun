"""The three faces Danny keeps for his thumbnails, as they lie in his phone: python thumbs.py outdir [spp] [w] [dir of the exports] [names]
python thumbs.py portrait ../props/w3_portrait.png [spp]: his picture on the MISSING sheet (w3_tex.py)
Loud paper, two coloured lamps, too much key light: the one place where he is lit like everybody else on that site. Wide, with room for the words he has not thought of yet."""
import sys, os, math, bpy, review as rv, view
from mathutils import Vector
from PIL import Image
from paths import *
def aim(arm, bone, to): b = arm.pose.bones[bone]; bpy.context.view_layer.update(); d = ((arm.matrix_world @ b.matrix).to_3x3() @ Vector((0, 1, 0))).normalized(); rv.turn(arm, bone, d.rotation_difference(Vector(to).normalized()).to_matrix())
def lamp(p, to, size, watt, col): view.light('AREA', p, to, watt, size, col)
def face(base, keys, turn, tilt, arms, paper, rim, off, curl=()):
    view.reset(); view.world((.5, .55, .6), .25); arm, objs = rv.load('Danny', base); rv.key(objs, **keys); [setattr(o, 'hide_render', True) for o in objs if 'Backpack' in o.name]      # at home he has no bag on, and its straps stand up when he lifts his arms
    for b, to in arms: aim(arm, b, to)
    for s in curl:
        for f in ('Middle', 'Ring', 'Little'):
            for j in ('Proximal', 'Intermediate', 'Distal'):
                if s + f + j in arm.pose.bones: b = arm.pose.bones[s + f + j]; W = arm.matrix_world @ b.matrix; d = (W.to_3x3() @ Vector((0, 1, 0))).normalized(); rv.turn(arm, s + f + j, rv.Matrix.Rotation(math.radians(72), 3, d.cross(Vector((0, 0, -1))).normalized()))
    for b, k in (('Neck', .4), ('Head', .6)): rv.turn(arm, b, rv.rot('Z', turn * k))
    rv.turn(arm, 'Head', rv.rot('Y', tilt)); rv.turn(arm, 'Head', rv.rot('X', 4)); h = rv.headpos(arm); c = h + Vector((0, 0, .06))
    bpy.ops.mesh.primitive_plane_add(size=9, location=(0, 1.5, 1.6), rotation=(math.pi / 2, 0, 0)); m = bpy.data.materials.new('paper'); m.use_nodes = True; q = m.node_tree.nodes['Principled BSDF']; q.inputs['Base Color'].default_value = (*paper, 1); q.inputs['Roughness'].default_value = .9; bpy.context.object.data.materials.append(m)
    lamp((-.35, -1.7, c.z + .55), c, .5, 38, (1, .93, .86)); lamp((1.0, -1.3, c.z - .3), c, .8, 6, (.86, .93, 1)); lamp((-1.2, .8, c.z + .3), c, .5, 60, rim); lamp((1.2, .8, c.z + .2), c, .5, 40, (1, .84, .62)); lamp((off * .6, .4, c.z - .7), (off * .8, 1.5, c.z + .1), .8, 34, (1, 1, 1)); view.camera((off, c.y - 1.75, c.z + .02), (off, c.y, c.z - .085), 48, fstop=8)
SHOCK = [('LeftUpperArm', (.35, -.30, -.9)), ('LeftLowerArm', (-.26, -.42, .85)), ('LeftHand', (-.12, .05, .98)), ('RightUpperArm', (-.35, -.30, -.9)), ('RightLowerArm', (.26, -.42, .85)), ('RightHand', (.12, .05, .98))]
P = dict(shocked_left=lambda b: face(b, dict(mouth_o=.60, mouth_open=.55, brow_up=1, fear=.45, look_l=.75), 24, -4, SHOCK, (.78, .47, .02), (.12, .30, 1), .24),
    shocked_right=lambda b: face(b, dict(mouth_o=.60, mouth_open=.55, brow_up=1, fear=.45, look_r=.75), -24, 4, SHOCK, (.02, .33, .38), (1, .16, .09), -.24),
    pointing=lambda b: face(b, dict(smile=.85, mouth_open=.25, brow_up=.8, look_l=.8), 18, -3, [('LeftUpperArm', (.72, -.45, -.28)), ('LeftLowerArm', (.86, -.40, .30)), ('LeftHand', (.95, -.20, .18)), ('RightUpperArm', (-.32, -.05, -.95)), ('RightLowerArm', (-.10, -.55, -.6))], (.42, .022, .025), (.12, .55, 1), .34, ('Left',)))
def portrait(out, spp=48):
    """the grey picture on the sheet of the last night: cut out of somebody else's photo, flash from the front, he does not know yet that it will be used for this"""
    view.reset(); view.world((.5, .5, .5), .25); arm, objs = rv.load('Danny', OUT); rv.key(objs, smile=.22, brow_up=.15); [setattr(o, 'hide_render', True) for o in objs if 'Backpack' in o.name]; rv.turn(arm, 'Head', rv.rot('Y', 3)); rv.turn(arm, 'Head', rv.rot('Z', 7)); c = rv.headpos(arm) + Vector((0, 0, .03))
    bpy.ops.mesh.primitive_plane_add(size=9, location=(0, .9, 1.6), rotation=(math.pi / 2, 0, 0)); m = bpy.data.materials.new('wall'); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.42, .42, .42, 1); bpy.context.object.data.materials.append(m)
    lamp((.16, -1.6, c.z + .22), c, .09, 66, (1, 1, 1)); view.camera((0, c.y - 1.7, c.z), (0, c.y, c.z - .01), 118, fstop=8); view.render(out + '.tmp.png', 600, 640, spp); Image.open(out + '.tmp.png').convert('L').save(out, optimize=True); os.remove(out + '.tmp.png'); print('PORTRAIT', out)
if __name__ == '__main__' and len(sys.argv) > 2 and sys.argv[1] == 'portrait': portrait(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 48); sys.exit()
if __name__ == '__main__':
    a = sys.argv[1:]; spp, w = int(a[1]) if len(a) > 1 else 48, int(a[2]) if len(a) > 2 else 1280; base = a[3] if len(a) > 3 else OUT
    for n in (a[4].split(',') if len(a) > 4 else P): P[n](base); t = f'{a[0]}/ui_gallery_{n}'; view.render(t + '.png', w, w * 9 // 16, spp); Image.open(t + '.png').convert('RGB').save(t + '.jpg', quality=88); os.remove(t + '.png'); print('THUMB', t, flush=True)
