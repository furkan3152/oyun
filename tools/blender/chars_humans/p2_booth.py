"""The four pictures of the photo booth, shown side by side after closing time: python p2_booth.py workdir [spp] [1,2,..]
1 the flash is faster than his face, 2 the face of a thumbnail, 3 nothing left to show, 4 he looks past the lens at the gap in the curtain. `photo_strip_4_empty` is the fourth without him."""
import sys, os, math, numpy as np
from p2_posted import blur
W_, H_ = 560, 760
def curtain(x0, x1, y, mat, lean=0.):
    "pleats of heavy cloth, hung from rings: tight above, loose below"
    import bpy; n, m = 260, 14; V = []; r = np.random.default_rng(5); ph = np.cumsum(r.uniform(.75, 1.25, n)) * .30
    for j in range(m):
        k = j / (m - 1)
        for i in range(n): u = i / (n - 1); V.append((x0 + (x1 - x0) * u + lean * (1 - k) + .006 * math.cos(ph[i]), y + (.020 + .010 * (1 - k)) * math.sin(ph[i]) + .008 * math.sin(ph[i] * .37 + 3 * k), 2.15 * k))
    f = [(j * n + i, j * n + i + 1, (j + 1) * n + i + 1, (j + 1) * n + i) for j in range(m - 1) for i in range(n - 1)]; me = bpy.data.meshes.new('curtain'); me.from_pydata(V, [], f); me.polygons.foreach_set('use_smooth', [True] * len(f)); me.materials.append(mat); o = bpy.data.objects.new('curtain', me); bpy.context.scene.collection.objects.link(o)
def shot(k, out, spp):
    import bpy, view, review as rv, p2_moves as pm, p2_rigs, anim; from mathutils import Vector; from paths import OUT; from p2_strip import pose
    view.reset('Standard'); s = bpy.context.scene; s.render.threads_mode = 'FIXED'; s.render.threads = 2; view.world((.03, .035, .05), .5); cloth = view.flat('cloth', (.42, .13, .11), .95); wall = view.flat('wall', (.60, .57, .50), .7); dark = view.flat('dark', (.012, .014, .018), 1)
    z = 1.46; gap = .17 if k >= 4 else 0
    curtain(-.75, .34 - gap * .45, .40, cloth); curtain(.345 + gap * .55, .80, .40, cloth, .02 if k >= 4 else 0)       # in the last one it stands open a hand wide
    bpy.ops.mesh.primitive_plane_add(size=4, location=(0, 1.5, 1.5), rotation=(math.pi / 2, 0, 0)); bpy.context.object.data.materials.append(dark)
    if k < 5:
        arm, objs = rv.load('Danny', OUT); p2_rigs.use('Danny'); [setattr(o, 'hide_render', True) for o in objs if 'Backpack' in o.name]; s0 = pm.stand(); zz = anim.HEAD['Hips'][2]
        low = lambda **q: pm.mix(s0, **pm.W((0, .02, zz - .04), (2, q.pop('yaw', 0), 0)), **q)
        if k == 1: pose(arm, 'Danny', low(yaw=-7, spine=(11, -2, 2), chest=(5, 0, 0), gaze=(-2, 1, -5), gazek=1., lsh=(9, 5), rsh=(9, 5))); rv.key(objs, brow_up=.75, mouth_open=.28, fear=.12)
        if k == 2: pose(arm, 'Danny', pm.MOVES['pose_finger_guns']['f'](.75, 5.2)); rv.key(objs, smile=.95, mouth_open=.10, brow_up=.55)
        if k == 3: pose(arm, 'Danny', low(yaw=3, spine=(14, 1, 0), chest=(8, 0, 0), gaze=(5, 0, 2), gazek=1.)); rv.key(objs, sad=.30, blink=.22)
        if k == 4: pose(arm, 'Danny', low(yaw=6, spine=(9, 6, 0), chest=(3, 5, 0), gaze=(1, 38, 1), gazek=1., eyes=(0, 16, 0), lsh=(6, 4), rsh=(6, 4))); rv.key(objs, brow_up=.30, mouth_open=.16, fear=.25)
        bpy.context.view_layer.update(); hd = rv.headpos(arm); z = hd.z if k == 1 else z; dx = hd.x; print('head', k, tuple(round(v, 3) for v in hd), flush=True)
    view.light('AREA', (-.17, -1.12, 1.72), (0, 0, 1.56), 17, .20, (1, .97, .92), .10); view.light('AREA', (.30, -1.15, 1.30), (0, 0, 1.5), 2.2, .5, (.85, .92, 1))
    s.cycles.max_bounces = 4; s.cycles.use_denoising = True; view.camera((0, -1.14, 1.60), (0, 0, 1.545), 50 if k == 2 else 58); s.camera.data.sensor_fit = 'HORIZONTAL'; view.render(f'{out}/booth_{k}.png', W_, H_, spp, 0)
def develop(k, out, dst):
    "wet paper out of a machine from 1992: hard flash, greenish shadows, blown skin, a white border, a run of developer"
    from PIL import Image; a = np.asarray(Image.open(f'{out}/booth_{k}.png').convert('RGB'), 'f') / 255; r = np.random.default_rng(40 + min(k, 4)); h, w = a.shape[:2]; y, x = np.mgrid[0:h, 0:w]; a = blur(a, .9); a = a + .16 * np.maximum(blur(a, 14) - .45, 0)
    L = (a @ np.array([.3, .59, .11], 'f'))[..., None]; a = L + (a - L) * .74; a = np.clip(a, 0, 1); a = a * a * (3 - 2 * a) * .45 + a * .55; a = .045 + a * .915; a = a * np.array([1.02, .99, .92], 'f') + (1 - a) * np.array([.004, .022, .020], 'f')
    v = 1 - .34 * np.clip(np.hypot((x - w * .5) / w, (y - h * .48) / h) * 1.45, 0, 1.2) ** 2.4; a = a * v[..., None]; g = blur(r.normal(0, 1, (h, w)), .8); a += (g * .030 / g.std() * .6)[..., None]
    streak = blur(np.repeat(r.normal(0, 1, (1, w)), h, 0), 2.2); a += (streak / streak.std() * .0055)[..., None]; e = np.minimum(np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y)) + 5 * blur(r.normal(0, 1, (h, w)), 7)
    b = np.clip((e - 17) / 1.6, 0, 1)[..., None]; paper = np.array([.885, .872, .815], 'f') + (blur(r.normal(0, 1, (h, w)), 3) * .035)[..., None]; a = paper * (1 - b) + a * b
    n = 'photo_strip_4_empty' if k == 5 else f'photo_strip_{k}'; Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype('u1')).save(f'{dst}/{n}.jpg', quality=90); print('PIC', n, flush=True)
if __name__ == '__main__':
    out = sys.argv[1]; spp = int(sys.argv[2]) if len(sys.argv) > 2 else 48; ks = [int(q) for q in sys.argv[3].split(',')] if len(sys.argv) > 3 else [1, 2, 3, 4, 5]; from paths import REPO
    for k in ks: shot(k, out, spp); develop(k, out, os.environ.get('BOOTH_OUT', REPO + '/game/Assets/Art/UI'))
