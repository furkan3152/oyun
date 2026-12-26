"""Reads the CC0 Universal Animation Library 1 and 2 (Quaternius, opengameart.org) straight from their .glb files and gives world rotations per joint."""
import json, struct, glob, numpy as np, functools
from scipy.spatial.transform import Rotation as Q, Slerp
from paths import PACK
FILES = {1: PACK + '/universal_animation_librarystandard/*/Godot/*.glb', 2: PACK + '/universal_animation_library_2standard/*/Unreal-Godot/UAL2_Standard.glb'}
Y = np.array([[1, 0, 0], [0, 0, -1], [0, 1, 0]], float)      # glTF (y up, faces +z) -> Blender (z up, faces -y)
class Lib:
    def __init__(s, k):
        b = open(glob.glob(FILES[k])[0], 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; s.j = json.loads(b[20:20 + n]); s.bin = b[20 + n + 8:]; j = s.j; s.nodes = j['nodes']; s.par = {c: i for i, q in enumerate(s.nodes) for c in q.get('children', [])}; s.joints = j['skins'][0]['joints']; s.name = {i: s.nodes[i].get('name', str(i)) for i in range(len(s.nodes))}; s.anims = {a['name']: a for a in j['animations']}
    @functools.lru_cache(None)
    def acc(s, i):
        a = s.j['accessors'][i]; v = s.j['bufferViews'][a['bufferView']]; c = dict(SCALAR=1, VEC3=3, VEC4=4, MAT4=16)[a['type']]; t = {5126: '<f4', 5123: '<u2', 5121: 'u1', 5122: '<i2'}[a['componentType']]; o = v.get('byteOffset', 0) + a.get('byteOffset', 0); r = np.frombuffer(s.bin, t, a['count'] * c, o).reshape(a['count'], c).astype(float); return r / {'<i2': 32767., 'u1': 255.}.get(t, 1) if a.get('normalized') else r
    def local(s, i): q = s.nodes[i]; return np.array(q.get('translation', (0, 0, 0)), float), np.array(q.get('rotation', (0, 0, 0, 1)), float), np.array(q.get('scale', (1, 1, 1)), float)
    def clip(s, name, fps=30, T=None):
        "-> times, {joint name: (n,3,3) world rotation}, {joint name: (n,3) world position}, Blender axes"
        tr = {}
        L = 0
        if name:
            a = s.anims[name]
            for c in a['channels']: sm = a['samplers'][c['sampler']]; t, v = s.acc(sm['input'])[:, 0], s.acc(sm['output']); tr[(c['target']['node'], c['target']['path'])] = (t, v if sm.get('interpolation') != 'CUBICSPLINE' else v[1::3]); L = max(L, t[-1])
        n = int(round(L * fps)) + 1; ts = np.linspace(0, L, n) if L else np.zeros(1); W, X = {}, {}
        def world(i):
            if i in W: return W[i], X[i]
            t0, r0, s0 = s.local(i); r = Q.from_quat(np.tile(r0, (len(ts), 1))); p = np.tile(t0, (len(ts), 1))
            if (i, 'rotation') in tr:
                t, v = tr[(i, 'rotation')]; r = Slerp(t, Q.from_quat(v))(np.clip(ts, t[0], t[-1])) if len(t) > 1 else Q.from_quat(np.tile(v[0], (len(ts), 1)))
            if (i, 'translation') in tr: t, v = tr[(i, 'translation')]; p = np.stack([np.interp(ts, t, v[:, k]) for k in range(3)], 1)
            R = r.as_matrix()
            if i in s.par: Rp, Xp = world(s.par[i]); sc = s.gs.setdefault(s.par[i], 1.) if hasattr(s, 'gs') else 1.; X[i] = Xp + np.einsum('nij,nj->ni', Rp, p * s.scale(s.par[i])); W[i] = Rp @ R
            else: X[i], W[i] = p, R
            return W[i], X[i]
        for i in s.joints: world(i)
        return ts, {s.name[i]: Y @ W[i] @ Y.T for i in s.joints}, {s.name[i]: X[i] @ Y.T for i in s.joints}
    @functools.lru_cache(None)
    def scale(s, i): k = s.local(i)[2].mean(); return k * (s.scale(s.par[i]) if i in s.par else 1.)
if __name__ == '__main__':
    for k in (1, 2):
        l = Lib(k); t, R, X = l.clip(None); print(k, {n: X[n][0].round(3).tolist() for n in X if not any(q in n for q in ('index', 'ring', 'pinky', 'leaf', '.R', '_r'))})
        t, R, X = l.clip('A_TPose'); print('tpose', {n: X[n][-1].round(3).tolist() for n in X if any(q in n.lower() for q in ('upper', 'fore', 'lowerarm', 'hand')) and not any(q in n for q in ('.R', '_r'))})
