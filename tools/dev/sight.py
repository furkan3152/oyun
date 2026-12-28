#!/usr/bin/env python3
"""What can be seen from where: writes StreamingAssets/sight.json, which World/Logic/SightMap.cs reads. usage: python3 tools/dev/sight.py [--rays N] [--only room] [--out file]     needs numpy and embreex (PYTHONPATH), about ten minutes and 1.5 GB
Every room is a place to stand, large ones are cut into parts of VIEW metres. From many heights and spots of each part rays go out in all directions. A thing or a part of a room model (material and part of the room, as World/Merged.cs cuts it) that no ray meets is not drawn from there.
On the safe side: only room models hide anything, never a prop, a door leaf or a pane, for all of those can move or break; a wall seen from behind hides nothing either; and what is seen from the next part of a room, or from the other side of a doorway, counts as seen from here.
Do it again after the layout, a room model or the size of a prop has changed. Until then the game draws every new or moved thing from everywhere; tests/EditMode/World/SightMapTests.cs says how much of the file is out of date."""
import base64, json, math, multiprocessing, os, sys, time
import numpy as np
argv = sys.argv; sys.argv = [argv[0]]; ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); sys.path.insert(0, ROOT + '/tools/dev')
import phone_budget as B, meshes
VIEW = 3.0; CELL = B.const('Cell'); WORKERS = 3; RAYS = int(argv[argv.index('--rays') + 1]) if '--rays' in argv else 600000

def grid(zone, cell): q = B.R[zone]['xz'] if zone < len(B.R) else (-40, -60, 40, -24); return q, max(1, round((q[2] - q[0]) / cell)), max(1, round((q[3] - q[1]) / cell))
def scene():
    """triangles, number of the key of each, whether it can hide something"""
    keys = {}; T = []; K = []; S = []; key = lambda k: keys.setdefault(k, len(keys))
    for r in [*B.rooms, 'exterior']:
        z = B.M.get(r); zone = B.INDEX.get(r, B.STREET)
        if not z or r == 'bedroom': continue
        for low in (False, True):
            f = B.ART + ('Env/' + z['low'] + '.fbx' if low and z.get('low') else z['fbx'])
            if low and not z.get('low') or not os.path.exists(f): continue
            q, nx, nz = grid(zone, CELL)
            for p in meshes.read(f):
                c = p.P.mean(1); at = np.clip(((c[:, 2] - q[1]) / (q[3] - q[1]) * nz).astype(int), 0, nz - 1) * nx + np.clip(((c[:, 0] - q[0]) / (q[2] - q[0]) * nx).astype(int), 0, nx - 1)
                for m in np.unique(p.M):
                    n = p.mats[m] if m < len(p.mats) else p.mats[0]
                    for a in np.unique(at[p.M == m]):
                        g = (p.M == m) & (at == a); k = key(f'{r}/{n}/{a}'); T.append(p.P[g]); K.append(np.full(g.sum(), k, np.int32)); S.append(np.full(g.sum(), not low and not B.glass(n) and SOLID(n)))  # the light version is only looked for: what hides is the full one
    props = {}
    for i, p in enumerate(B.L['props']):
        t = p['type']; pos = B.V3(p['pos']); zone = B.room_at(pos + B.UP * .2); f = B.near_file(t, True)
        if zone < 0 or t not in B.C or not os.path.exists(f) or B.rooms[zone] == 'bedroom': continue
        a = math.radians(-p.get('yaw', 0)); m = np.array([[math.cos(a), 0, math.sin(a)], [0, 1, 0], [-math.sin(a), 0, math.cos(a)]]); k = key('#' + p['id']); props[p['id']] = [round(float(v) * 10) for v in pos]
        for q in meshes.read(f): T.append((q.P @ m.T + pos).astype(np.float32)); K.append(np.full(len(q.P), k, np.int32)); S.append(np.zeros(len(q.P), bool))
    return keys, props, np.concatenate(T).astype(np.float32), np.concatenate(K), np.concatenate(S)
CUT = {n for n, m in json.load(open(B.ART + 'Env/manifest.json'))['materials'].items() if 'alpha' in m} | {n for n, m in json.load(open(B.ART + 'Props/materials.json')).get('materials', {}).items() if m.get('surface') in ('transparent', 'cutout')}
def SOLID(n): return n not in CUT and not any(w in n for w in ('grate', 'grating', 'mesh', 'leaf', 'leaves', 'net', 'fence', 'decal', 'curtain', 'glass', 'poster'))
def views():
    out = []
    for zone, r in enumerate(B.R):
        if r['id'] == 'bedroom': continue
        q, nx, nz = grid(zone, VIEW)
        for z in range(nz):
            for x in range(nx): out.append((zone, z * nx + x, q[0] + (q[2] - q[0]) * x / nx, q[1] + (q[3] - q[1]) * z / nz, q[0] + (q[2] - q[0]) * (x + 1) / nx, q[1] + (q[3] - q[1]) * (z + 1) / nz))
    return out
def look(i):
    """what one part sees"""
    s, T, K, S, V, count = HERE; zone, part, x0, z0, x1, z1 = V[i]; rng = np.random.default_rng(i); seen = np.zeros(count, bool); r = B.R[zone]; left = RAYS
    while left > 0:
        n = min(left, 300000); left -= n; m = n // 250; e = np.empty((m, 3), np.float32); e[:, 0] = rng.uniform(x0, x1, m); e[:, 2] = rng.uniform(z0, z1, m); h = rng.random(m); e[:, 1] = r['y'] + np.where(h < .5, rng.uniform(1.2, 1.85, m), np.where(h < .75, rng.uniform(.2, 1.2, m), rng.uniform(1.85, max(2, r['h'] - .1), m)))
        e = e[np.array([B.room_at(p) == zone for p in e])]
        if not len(e): continue
        o = np.repeat(e, 250, 0); d = rng.normal(size=o.shape).astype(np.float32); d /= np.linalg.norm(d, axis=1, keepdims=True)
        for _ in range(40):
            h = s.run(o, d, output=1); p = h['primID']; ok = p >= 0
            if not ok.any(): break
            o, d, p = o[ok], d[ok], p[ok]; g = np.cross(T[p, 1] - T[p, 0], T[p, 2] - T[p, 0]); front = (g * d).sum(1) < 0; prop = ~S[p]; seen[np.unique(K[p[front | prop]])] = True; go = ~(front & S[p]); o = o[go] + d[go] * (h['tfar'][ok][go][:, None] + .002); d = d[go]
            if not len(o): break
    return i, np.packbits(seen)
def main():
    from embreex import rtcore_scene as rt; from embreex.mesh_construction import TriangleMesh
    global HERE; keys, props, T, K, S = scene(); s = rt.EmbreeScene(); TriangleMesh(s, T); names = list(keys); print(len(names), 'things and parts,', len(T), 'triangles', flush=True); V = views(); HERE = (s, T, K, S, V, len(names)); seen = np.zeros((len(V), len(names)), bool); start = time.time()
    todo = [i for i, v in enumerate(V) if '--only' not in argv or B.rooms[v[0]] == argv[argv.index('--only') + 1]]
    with multiprocessing.get_context('fork').Pool(WORKERS) as pool:
        for n, (i, bits) in enumerate(pool.imap_unordered(look, todo, 4)):
            seen[i] = np.unpackbits(bits)[:len(names)].astype(bool)
            if n % 100 == 0: print(n, 'of', len(todo), B.rooms[V[i][0]], int(seen[i].sum()), f'{time.time() - start:.0f} s', flush=True)
    # what the next part sees
    wide = seen.copy(); mid = [((v[2] + v[4]) / 2, B.R[v[0]]['y'], (v[3] + v[5]) / 2) for v in V]
    for i, a in enumerate(V):
        for k, b in enumerate(V):
            if i != k and abs(B.R[a[0]]['y'] - B.R[b[0]]['y']) < 1 and a[2] - 1.2 < b[4] and b[2] - 1.2 < a[4] and a[3] - 1.2 < b[5] and b[3] - 1.2 < a[5] and (a[0] == b[0] or any({a[0], b[0]} == set(p[:2]) for p in B.PORTALS)): wide[i] |= seen[k]
    json.dump({'about': 'made by tools/dev/sight.py: what can be seen from each part of a room', 'view': VIEW, 'cell': CELL, 'keys': names, 'at': props, 'seen': {f'{B.rooms[v[0]]}/{v[1]}': base64.b64encode(np.packbits(wide[i], bitorder='little').tobytes()).decode() for i, v in enumerate(V)}}, open(OUT, 'w'), separators=(',', ':')); print('written', OUT, os.path.getsize(OUT) // 1024, 'KB;', f'on average {wide.sum(1).mean():.0f} of {len(names)} seen')
OUT = argv[argv.index('--out') + 1] if '--out' in argv else B.SA + 'sight.json'
if __name__ == '__main__': main()
