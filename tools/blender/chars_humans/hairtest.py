"""python hairtest.py Name out.png : head, neck and hair only, with the skin atlas of the last export (quick look at a haircut).
With a fourth argument like "smile=1,brow_up=.3|fear=1|blink=1" the three heads show those expressions from the front instead."""
import sys, numpy as np, view, mh, person as ps, cast, hair as hr, bpy, review, forge as fg, os
class Stop(Exception): pass
if __name__ == '__main__':
    n = sys.argv[1]; R = next((int(a[6:]) for a in sys.argv if a.startswith('--res=')), 1024); Z = next((float(a[7:]) for a in sys.argv if a.startswith('--zoom=')), 1.); out = mh.WORK + '/out/' + n.capitalize(); ps.wear = ps.repack = lambda *a, **k: None; make = ps.make
    def mk(*a): P = make(*a); P.trees = [fg.bvh(P.v, P.bt)] * 3; return P
    ps.make = mk
    for k in ('backpack', 'headphones', 'cords', 'daffodil'): setattr(cast.pr, k, lambda *a, **q: None)
    cast.sleeveless = cast.shoes = cast.badge = cast.steth = cast.glasses = cast.sash = cast.collar = cast.square = cast.extras = lambda *a, **q: None; view.reset(); P = getattr(cast, n)(R) if '--dbg' not in sys.argv else None; P.hide[:] = P.v[:, 2] < .40; ps.skin_pieces(P, R, None if "--paint" in sys.argv else out); os.makedirs(mh.WORK + '/ht', exist_ok=True); P.pieces = [p for p in P.pieces if p.mat in ('skin', 'hair')]
    for m in ('skin', 'hair'): ps.ex.save_atlas(P.atl[m], mh.WORK + '/ht/' + m)
    view.world((.5, .55, .65), .12); h = mh.joint(P.v, 'head'); print('hair tris', sum(len(fg.tris(p.f)[0]) for p in P.pieces if p.obj == 'Hair'))
    ex_ = [dict((k, float(v)) for k, v in (b.split('=') for b in a.split(',') if b)) for a in sys.argv[-1].split('|')] if '|' in sys.argv[-1] else None
    for i, yaw in enumerate((-32, 40, 150) if not ex_ and '--front' not in sys.argv else (0, 90, 180) if not ex_ else [(14, 8, -10, -16)[k % 4] for k in range(len(ex_))]):
        obs = []
        for p in P.pieces:
            t, q, c = fg.tris(p.f); o = view.mesh('p', p.v + (sum((p.shapes[k] * w for k, w in ex_[i].items() if k in p.shapes), 0 * p.v) if ex_ else 0), t, uv=p.uv[q[:, None], c].reshape(-1, 2), mats=[], nrm=p.n if not ex_ or p.mat == 'hair' else None); m = bpy.data.materials.get('ht_' + p.mat) or bpy.data.materials.new('ht_' + p.mat); o.data.materials.append(m); obs.append(o)
            if not m.get('ok'): review.nodes(m, mh.WORK + '/ht', dict(BC=p.mat + '_BC.png', N=p.mat + '_N.png', MOS=p.mat + '_MOS.png', cutout=p.mat == 'hair'), .16 if p.mat == 'skin' else 0); m['ok'] = 1
        M = view.Matrix.Translation(((i - 1) * .34, 0, 0) if not ex_ else ((i % 4 - 1.5) * .25, 0, .13 - .27 * (i // 4))) @ view.Matrix.Rotation(np.radians(yaw), 4, 'Z') @ view.Matrix.Translation((0, -h[1], -h[2]))
        for o in obs: o.matrix_world = M
    view.light('AREA', (-1.0, -1.4, .9), (0, 0, .05), 24, .6, (1, .92, .82)); view.light('AREA', (1.2, .7, .7), (0, 0, .05), 14, .6, (.75, .86, 1)); view.camera((0, -2.2, .10), (0, 0, .045 if not ex_ else .06), 80 if not ex_ else 76); view.light('AREA', (0, -2.4, .1), (0, 0, .05), 9, 1.2) if ex_ else None; c = bpy.context.scene.cycles; c.max_bounces = 3; c.transparent_max_bounces = 10; view.render(sys.argv[2], int(860 * Z), int((400 if not ex_ else 480) * Z), 10)
