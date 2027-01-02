"""The two menu columns that show Danny (column 8, from behind and from the front).
python menu_danny.py workdir [w h samples]   renders only his strip of the shop window with the exported Danny, then cuts it into game/Assets/Art/UI"""
import sys, os, math
P = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../ui/menu_window.py')); sys.path.insert(0, os.path.dirname(P))
import bpy, danny_rig as R
from mathutils import Vector, Matrix
load0, aim0 = R.load, R.aim
def load(keys):
    rig, new = load0(keys); d = os.path.join(R.ART, 'Chars/Humans/Danny')
    for m in bpy.data.materials:
        if m.name.startswith('Dhair'):
            for n in m.node_tree.nodes:
                if n.type == 'TEX_IMAGE': n.image = bpy.data.images.load(f"{d}/T_Danny_Hair_{'N' if n.image.name.split('.')[0].endswith('_N') else 'BC'}.png"); n.image.colorspace_settings.name = 'Non-Color' if '_N' in n.image.name else 'sRGB'
            b = m.node_tree.nodes['Principled BSDF']; b.inputs['Roughness'].default_value = .55; b.inputs['Specular IOR Level'].default_value = .25
    return rig, new
def aim(rig, bone, to):
    aim0(rig, bone, to)
    if bone.endswith('LowerArm'): R.spin(rig, bone, 'Z', -8 if bone[0] == 'L' else 8)
    if bone.endswith('Hand'):
        q = 1 if bone[0] == 'L' else -1; palm = Vector((-q, .25, 0))
        for f, a in (('Index', 14), ('Middle', 20), ('Ring', 25), ('Little', 29), ('Thumb', 6)):
            for j in ('Proximal', 'Intermediate', 'Distal'):
                n = bone[:-4] + f + j
                if n in rig.pose.bones:
                    w = rig.matrix_world @ rig.pose.bones[n].matrix; d = (w.to_3x3() @ Vector((0, 1, 0))).normalized(); R._move(rig, n, lambda w, ax=d.cross(palm).normalized(), a=a: Matrix.Rotation(math.radians(a), 4, ax))
R.load, R.aim = load, aim
s = open(P).read(); a = "s.render.engine = 'CYCLES';"; assert s.count(a) == 1
s = s.replace(a, a + " s.render.use_border = True; s.render.use_crop_to_border = False; s.render.border_min_x, s.render.border_max_x, s.render.border_min_y, s.render.border_max_y = .5 + (684.4 - 135) / (1080 * W / H), .5 + (684.4 + 135) / (1080 * W / H), 0, 1;")
out = sys.argv[1]; W, H, N = (sys.argv[2:5] + ['3360', '1440', '40'][len(sys.argv[2:5]):]); sys.argv = [P, out, W, H, N, 'danny_back,danny_front']; exec(compile(s, P, 'exec'), {'__name__': '__main__', '__file__': P})
import numpy as np
sm = lambda t: (lambda c: c * c * (3 - 2 * c))(np.clip(t, 0, 1))
for n in ('back', 'front'):
    im = bpy.data.images.load(f'{out}/danny_{n}.png'); im.colorspace_settings.name = 'Non-Color'; w, h = im.size; a = np.array(im.pixels[:], 'f').reshape(h, w, 4); k = h / 1080; x0 = round(w / 2 + (684.4 - 120) * k); cw = round(240 * k); x = np.arange(cw) / k; y = np.arange(h)[::-1] / k
    o = a[:, x0:x0 + cw].copy(); o[..., 3] = sm(x / 56)[None] * sm((240 - x) / 56)[None] * sm((y - 20) / 60)[:, None]
    q = bpy.data.images.new('col', cw, h, alpha=True); q.colorspace_settings.name = 'Non-Color'; q.alpha_mode = 'STRAIGHT'; q.pixels = o.ravel(); q.filepath_raw = os.path.join(R.ART, f'UI/menu_col_8_danny_{n}.png'); q.file_format = 'PNG'; q.save(); print('COLUMN', n, cw, h)
