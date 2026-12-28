"""Two people on the bench of the photo booth: python duo_booth.py workdir embrace.blend [spp] [1,2,..]     (embrace.blend: chars_monsters/duo_embrace.py)
1 to 4 = the strip of the evening (16, co1.04): both, silly, and in the fourth something yellow at both rims. 5 to 8 = the strip he paid for (co2.08): the
same two, and an arm round each. Danny left, Zoe right, so that the cutter gives everybody the half with the other one on it. Writes photo_duo_<n>.jpg."""
import sys, os, math, numpy as np
import p2_booth as pb
W_, H_ = 560, 760
def shot(k, out, emb, spp):
    import bpy, view, review as rv, p2_moves as pm, p2_rigs, anim; from paths import OUT; from p2_strip import pose; from mathutils import Matrix
    view.reset('Standard'); s = bpy.context.scene; s.render.threads_mode = 'FIXED'; s.render.threads = 2; view.world((.03, .035, .05), .5); cloth = view.flat('cloth', (.42, .13, .11), .95); dark = view.flat('dark', (.012, .014, .018), 1)
    gap = .15 if k == 8 else 0; pb.curtain(-.95, .10 - gap * .5, .40, cloth); pb.curtain(.105 + gap * .5, 1.0, .40, cloth, .02 if gap else 0); bpy.ops.mesh.primitive_plane_add(size=4, location=(0, 1.9, 1.5), rotation=(math.pi / 2, 0, 0)); bpy.context.object.data.materials.append(dark)
    def low(who, **q): s0 = pm.stand(who); zz = anim.HEAD['Hips'][2]; return pm.mix(s0, **pm.W((0, .02, zz - .04), (2, q.pop('yaw', 0), 0)), **q)
    D = {1: dict(yaw=6, spine=(9, 2, 2), chest=(4, 0, 0), gaze=(-1, 2, -4), gazek=1.), 2: dict(yaw=8, spine=(10, -5, 6), gaze=(-4, 3, -14), gazek=1.), 3: dict(yaw=22, spine=(8, 8, -3), gaze=(2, 34, 2), gazek=1.), 4: dict(yaw=4, spine=(12, 0, 3), gaze=(2, 0, 4), gazek=1.),
         5: dict(yaw=2, spine=(5, 0, 0), gaze=(-2, 0, 0), gazek=1.), 6: dict(yaw=2, spine=(5, 1, 1), gaze=(-1, 12, 0), gazek=1.), 7: dict(yaw=2, spine=(6, 0, 1), gaze=(4, 0, 2), gazek=1.), 8: dict(yaw=3, spine=(5, 0, 1), gaze=(0, -16, 0), gazek=1.)}
    Z = {1: dict(yaw=-10, spine=(8, -3, -3), chest=(3, 0, 0), gaze=(-2, -4, 6), gazek=1.), 2: dict(yaw=-4, spine=(12, 0, -8), gaze=(-6, 0, 16), gazek=1.), 3: dict(yaw=-18, spine=(9, -8, 3), gaze=(2, -30, -3), gazek=1.), 4: dict(yaw=-6, spine=(11, -2, -4), gaze=(1, -2, -5), gazek=1.),
         5: dict(yaw=-2, spine=(5, 0, 0), gaze=(-2, 0, 0), gazek=1.), 6: dict(yaw=-2, spine=(6, 0, -1), gaze=(0, 0, -2), gazek=1.), 7: dict(yaw=-3, spine=(5, -2, -1), gaze=(-1, 14, 0), gazek=1.), 8: dict(yaw=-3, spine=(6, 0, 0), gaze=(3, 0, -1), gazek=1.)}
    FD = {1: dict(brow_up=.6, smile=.5, mouth_open=.15), 2: dict(smile=.95, mouth_open=.30, brow_up=.4), 3: dict(smile=.7, mouth_open=.42), 4: dict(smile=.55, blink=.9), 5: dict(fear=.55, brow_up=.5, mouth_open=.10), 6: dict(fear=.6, brow_up=.4, mouth_open=.05), 7: dict(fear=.35, blink=.95, sad=.4), 8: dict(fear=.6, brow_up=.5, mouth_open=.16)}
    FZ = {1: dict(smile=.55, brow_up=.2), 2: dict(smile=.9, mouth_open=.45, brow_up=.5), 3: dict(smile=.8, mouth_open=.35), 4: dict(smile=.8, mouth_open=.12, brow_up=.3), 5: dict(fear=.5, brow_up=.55), 6: dict(fear=.4, blink=.9, sad=.3), 7: dict(fear=.6, brow_up=.55, mouth_open=.12), 8: dict(fear=.5, brow_up=.3, sad=.4)}
    for who, x, y, tw, q, f in (('Danny', -.205, .03, 6, D[k], FD[k]), ('Zoe', .195, -.03, -7, Z[k], FZ[k])):
        arm, objs = rv.load(who, OUT); [setattr(o, 'hide_render', True) for o in objs if 'Backpack' in o.name]; arm.matrix_world = Matrix.Translation((x, y, .06 if who == 'Zoe' else 0)) @ Matrix.Rotation(math.radians(tw), 4, 'Z') @ arm.matrix_world; pose(arm, who, low(who, **dict(q))); rv.key(objs, **f)
    if k >= 4:
        tag = 'edge' if k == 4 else 'near'
        with bpy.data.libraries.load(emb) as (a, b): b.objects = [n for n in a.objects if n.startswith(tag)]
        for o in b.objects: s.collection.objects.link(o); o.matrix_world = Matrix.Translation((0, .62, -.02)) @ o.matrix_world
    view.light('AREA', (-.17, -1.12, 1.72), (-.06, 0, 1.54), 15, .20, (1, .97, .92), .10); view.light('AREA', (.30, -1.15, 1.30), (0, 0, 1.5), 2.2, .5, (.85, .92, 1))
    s.cycles.max_bounces = 4; s.cycles.use_denoising = True; view.camera((0, -1.30, 1.60), (0, 0, 1.50), 47); s.camera.data.sensor_fit = 'HORIZONTAL'; view.render(f'{out}/booth_{k}.png', W_, H_, spp, 0)
if __name__ == '__main__':
    out, emb = sys.argv[1:3]; spp = int(sys.argv[3]) if len(sys.argv) > 3 else 40; ks = [int(q) for q in sys.argv[4].split(',')] if len(sys.argv) > 4 else range(1, 9); from paths import REPO; dst = os.environ.get('BOOTH_OUT', REPO + '/game/Assets/Art/UI')
    for k in ks:
        shot(k, out, emb, spp); t = 90 + k; os.replace(f'{out}/booth_{k}.png', f'{out}/booth_{t}.png'); pb.develop(t, out, out); os.replace(f'{out}/photo_strip_{t}.jpg', f'{dst}/photo_duo_{k}.jpg')
