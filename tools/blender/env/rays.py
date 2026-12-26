"""lists visible back faces per view: python rays.py [views]"""
import sys, numpy as np, bpy, collections, preview as P
from mathutils import Vector
vs = sys.argv[1].split(',') if len(sys.argv) > 1 else list(P.V)
for vn in vs:
    v = P.V[vn]; P.load(v[0]); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); S = bpy.context.scene; C = collections.defaultdict(list); TW = {}
    c = np.array([(P.L['rooms'][v[0][0]]['rect'][0] + P.L['rooms'][v[0][0]]['rect'][2]) / 2, 0, 0]) if v[0][0] in P.L['rooms'] else None
    eyes = [Vector((v[1][0], -v[1][2], v[1][1])), Vector((v[2][0], -v[2][2], v[1][1]))]
    for e in eyes:
        n = 2500
        for i in range(n):
            y = 1 - 2 * (i + .5) / n; r = (1 - y * y) ** .5; a = i * 2.399963; d = Vector((r * np.cos(a), r * np.sin(a), y)); ok, p, nr, fi, o, m = S.ray_cast(dg, e, d)
            if ok and nr.dot(d) > 1e-3:
                ok2, p2, nr2, fi2, o2, _ = S.ray_cast(dg, p + d * -1e-4, d)
                me = o.data; mt = me.materials[me.polygons[fi].material_index].name
                if o.name not in TW:
                    co = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', co); lt = np.empty(len(me.loops), np.int32); me.loops.foreach_get('vertex_index', lt); q = np.sort(np.round(co.reshape(-1, 3)[lt].reshape(-1, 9)[:, [0, 3, 6]].sum(1) * 3e3 + co.reshape(-1, 3)[lt].reshape(-1, 9)[:, [1, 4, 7]].sum(1) * 7e5 + co.reshape(-1, 3)[lt].reshape(-1, 9)[:, [2, 5, 8]].sum(1) * 1.3e4, 0)); T_ = co.reshape(-1, 3)[lt].reshape(-1, 3, 3).mean(1); _, inv, cnt = np.unique(np.round(T_, 3), axis=0, return_inverse=True, return_counts=True); TW[o.name] = cnt[inv.ravel()] > 1
                tw = TW[o.name][fi]
                if not tw: C[(o.name.split('.')[0], mt)].append((round(p.x, 2), round(p.z, 2), round(-p.y, 2)))
    print('RAYS', vn, {k: (len(x), x[0], x[len(x) // 2]) for k, x in C.items()}, flush=True)
