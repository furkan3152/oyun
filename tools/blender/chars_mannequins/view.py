"""review renders: poses an unexported figure on the stage. python view.py is not meant to be called; build.py and preview.py use it"""
import numpy as np
from mq import *
import skel, poses


def pose_objects(obs, B, pose, at=(0, 0, 0), yaw=0.):
    """bakes a pose into copies of the objects (numpy skinning), returns the new objects"""
    A, T = poses.Poser(B).solve(poses.ALL[pose] if isinstance(pose, str) else pose)
    D, H = skel.fk(B, A, T)
    R = rot('z', yaw)
    out = []
    for ob in obs:
        o = duplicate(ob, ob.name + '_p')
        me = o.data
        n = len(me.vertices)
        W = {g.name: np.zeros(n) for g in ob.vertex_groups}
        nm = {g.index: g.name for g in ob.vertex_groups}
        for v in me.vertices:
            for g in v.groups:
                W[nm[g.group]][v.index] = g.weight
        P = verts(me)
        Q = skel.skin(P, W, B, D, H) @ R.T + np.asarray(at, float)
        # custom normals follow by the same blend
        cn = np.zeros(len(me.loops) * 3, np.float32)
        me.corner_normals.foreach_get('vector', cn)
        cn = cn.reshape(-1, 3).astype(float)
        lv = np.zeros(len(me.loops), int)
        me.loops.foreach_get('vertex_index', lv)
        N = np.zeros_like(cn)
        for b, w in W.items():
            if b in D:
                N += w[lv, None] * (cn @ D[b].T)
        N = N @ R.T
        N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9
        set_verts(me, Q)
        me.normals_split_custom_set(N.tolist())
        out.append(o)
    return out
