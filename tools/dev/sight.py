#!/usr/bin/env python3
"""What can be seen from where: writes StreamingAssets/sight.json, which World/Logic/SightMap.cs reads. usage: python3 tools/dev/sight.py [--lamps: only what the lamps light] [--rays N] [--only room] [--out file]     needs numpy and embreex (PYTHONPATH), about half an hour and 1.5 GB
Every room is a place to stand, large ones are cut into parts of VIEW metres. From many heights and spots of each part rays go out in all directions, and then at each thing none of them has met in the rooms that are seen from there. A thing or a part of a room model (material and part of the room, as World/Merged.cs cuts it) that no ray meets is not drawn from there.
On the safe side: only room models hide anything, never a prop, a door leaf or a pane, for all of those can move or break; a door is looked for wherever its leaf can turn to; a wall seen from behind hides nothing either; and what is seen from the next part of a room, or from the other side of a doorway, counts as seen from here.
For the lamps that stay where they are it also writes what they light first: only that is drawn into their shadows.
Do it again after the layout, a lamp, a room model or the size of a prop has changed. Until then the game draws every new or moved thing from everywhere; tests/EditMode/World/SightMapTests.cs says how much of the file is out of date."""
import base64, json, math, multiprocessing, os, sys, time
import numpy as np
argv = sys.argv; sys.argv = [argv[0]]; ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); sys.path.insert(0, ROOT + '/tools/dev')
import phone_budget as B, meshes
VIEW = 3.0; CELL = B.const('Cell'); WORKERS = 3; RAYS = int(argv[argv.index('--rays') + 1]) if '--rays' in argv else 600000; AIMED = 200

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
            middle = np.concatenate([p.P for p in meshes.read(f)]).reshape(-1, 3).mean(0); assert zone == B.STREET or B.inside((q[0] - 3, q[1] - 3, q[2] + 3, q[3] + 3), middle[0], middle[2]), f'{r}: its model lies somewhere else, {middle}'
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
    for name, d in B.L['doors'].items():  # a box round every place its leaf can turn to; it hides nothing
        pos = B.V3(d['pos']); w = d['w'] + .15; lo, hi = pos + [-w, 0, -w], pos + [w, d['h'] + .1, w]; k = key('#door:' + name); props['door:' + name] = [round(float(v) * 10) for v in pos]; c = np.array([[(lo, hi)[i >> a & 1][a] for a in range(3)] for i in range(8)])
        q = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]; t = c[np.array([[(a, b, e), (a, e, f)] for a, b, e, f in q]).reshape(-1, 3)]; T.append(t.astype(np.float32)); K.append(np.full(len(t), k, np.int32)); S.append(np.zeros(len(t), bool))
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
def spots(rng, r, zone, x0, z0, x1, z1, m):
    """where an eye can be in this part"""
    e = np.empty((m, 3), np.float32); e[:, 0] = rng.uniform(x0, x1, m); e[:, 2] = rng.uniform(z0, z1, m); h = rng.random(m); e[:, 1] = r['y'] + np.where(h < .5, rng.uniform(1.2, 1.85, m), np.where(h < .75, rng.uniform(.2, 1.2, m), rng.uniform(1.85, max(2, r['h'] - .1), m)))
    return e[np.array([B.room_at(p) == zone for p in e])]
def cast(s, T, K, S, o, d, seen):
    for _ in range(40):
        h = s.run(o, d, output=1); p = h['primID']; ok = p >= 0
        if not ok.any(): break
        o, d, p = o[ok], d[ok], p[ok]; g = np.cross(T[p, 1] - T[p, 0], T[p, 2] - T[p, 0]); front = (g * d).sum(1) < 0; prop = ~S[p]; seen[np.unique(K[p[front | prop]])] = True; go = ~(front & S[p]); o = o[go] + d[go] * (h['tfar'][ok][go][:, None] + .002); d = d[go]
        if not len(o): break
def targets(names, props, T, K):
    """for every thing its room (-2: a door, asked for from everywhere) and its triangles, to aim at"""
    global ZONE, ORDER, AREA, FIRST, LAST
    ZONE = np.array([-2 if n.startswith('#door:') else B.room_at(np.array(props[n[1:]]) / 10 + B.UP * .2) if n[0] == '#' else B.INDEX.get(n.split('/')[0], B.STREET) for n in names]); ORDER = np.argsort(K, kind='stable'); q = K[ORDER]; FIRST = np.searchsorted(q, np.arange(len(names))); LAST = np.searchsorted(q, np.arange(len(names)), 'right')
    t = T[ORDER].astype(np.float64); AREA = np.concatenate([[0], np.cumsum(np.maximum(np.linalg.norm(np.cross(t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]), axis=1) / 2, 1e-9))])
def look(i):
    """what one part sees"""
    s, T, K, S, V, count = HERE; zone, part, x0, z0, x1, z1 = V[i]; rng = np.random.default_rng(i); seen = np.zeros(count, bool); r = B.R[zone]; left = RAYS
    while left > 0:
        n = min(left, 300000); left -= n; e = spots(rng, r, zone, x0, z0, x1, z1, n // 250)
        if not len(e): continue
        o = np.repeat(e, 250, 0); d = rng.normal(size=o.shape).astype(np.float32); cast(s, T, K, S, o, d, seen)
    # what is small, far away or behind a narrow gap is hardly ever met by chance: at all that is still missing in the rooms one sees into it is aimed
    zones = np.unique(ZONE[seen]); todo = np.flatnonzero(~seen & (np.isin(ZONE, zones) | (ZONE == -2)) & (LAST > FIRST)); left = AIMED; e = spots(rng, r, zone, x0, z0, x1, z1, 3000)
    while left > 0 and len(todo) and len(e):
        n = 50; left -= n
        for some in np.array_split(todo, max(1, len(todo) * n // 300000)):
            k = np.repeat(some, n); u = AREA[FIRST[k]] + rng.random(len(k)) * (AREA[LAST[k]] - AREA[FIRST[k]]); t = ORDER[np.clip(np.searchsorted(AREA, u, 'right') - 1, FIRST[k], LAST[k] - 1)]; a, b = rng.random((2, len(k), 1)); f = a + b > 1; a = np.where(f, 1 - a, a); b = np.where(f, 1 - b, b)
            o = e[rng.integers(len(e), size=len(k))]; d = (T[t, 0] + (T[t, 1] - T[t, 0]) * a + (T[t, 2] - T[t, 0]) * b - o).astype(np.float32); d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-6); cast(s, T, K, S, o, d, seen)
        todo = todo[~seen[todo]]
    return i, np.packbits(seen)
SHADE = [B.const('ShadowCellFull'), B.const('ShadowCellLean')]; JITTER = .1; LAMPRAYS = 3000000
def shades(T, names, K):
    """for both sizes of shadow parts: which part of which room model a triangle belongs to, -1: none"""
    out = []; room = np.array([B.INDEX.get(n.split('/')[0], B.STREET) if n[0] != '#' else -1 for n in names])[K]; c = T.mean(1)
    for cell in SHADE:
        a = np.full(len(T), -1, np.int64)
        for zone in range(len(B.R) + 1):
            g = room == zone
            if g.any(): q, nx, nz = grid(zone, cell); a[g] = zone * 100000 + np.clip(((c[g, 2] - q[1]) / (q[3] - q[1]) * nz).astype(int), 0, nz - 1) * nx + np.clip(((c[g, 0] - q[0]) / (q[2] - q[0]) * nx).astype(int), 0, nx - 1)
        out.append(a)
    return out
def shine(name):
    """What a lamp that stays where it is lights first. Whatever lies behind that is dark already and need not be drawn into its shadows. A room model hides only beyond the distance at which the shadows begin, props and doors never do. Its back counts as lit: some of them are drawn from both sides."""
    s, T, K, S, V, count = HERE; l = B.LAMP[name]; at = B.V3(l['pos']); aim = B.V3(l['aim']) - at if l.get('aim') else -B.UP; aim = aim / max(np.linalg.norm(aim), 1e-6); angle = l.get('angle') or 0; rng = np.random.default_rng(7); things = np.zeros(count, bool); cells = [set(), set()]
    near = 1.5 if l['fit'] in ('moon', 'sky_glass') else .22
    if l['fit'] == 'sun':  # it begins at the door of its room: Lights.Door
        r = B.R[B.INDEX[l['room']]]; q = r['xz']; i = 1 / np.where(aim == 0, 1e-5, aim); p = at + aim * max(min((q[0] - at[0]) * i[0], (q[2] - at[0]) * i[0]), min((q[1] - at[2]) * i[2], (q[3] - at[2]) * i[2])); p[1] = r['y'] + r['h']; near = max(1.5, (p - at) @ aim - .3)
    side = np.cross(aim, [0, 1, 0] if abs(aim[1]) < .9 else [1, 0, 0]); side /= np.linalg.norm(side); up = np.cross(side, aim)
    for _ in range(LAMPRAYS // 300000):
        n = 300000; o = (at + rng.uniform(-JITTER, JITTER, (n, 3))).astype(np.float32)
        if angle: c = rng.uniform(math.cos(math.radians(min(angle / 2 + 2, 89.5))), 1, n)[:, None]; w = rng.uniform(0, 2 * math.pi, n)[:, None]; k = np.sqrt(1 - c * c); d = (aim * c + side * k * np.cos(w) + up * k * np.sin(w)).astype(np.float32)
        else: d = rng.normal(size=o.shape).astype(np.float32); d /= np.linalg.norm(d, axis=1, keepdims=True)
        gone = np.zeros(n, np.float32)
        for _ in range(60):
            h = s.run(o, d, output=1); p = h['primID']; ok = (p >= 0) & (gone + h['tfar'] < l['range'] + .3)
            if not ok.any(): break
            o, d, p, t, gone = o[ok], d[ok], p[ok], h['tfar'][ok], gone[ok]; gone = gone + t; g = np.cross(T[p, 1] - T[p, 0], T[p, 2] - T[p, 0]); front = (g * d).sum(1) < 0; prop = SHADES[0][p] < 0; deep = gone * (d @ aim if angle else np.abs(d).max(1))
            things[np.unique(K[p[prop]])] = True; [cells[i].update(np.unique(SHADES[i][p[~prop]]).tolist()) for i in (0, 1)]; go = ~(front & S[p] & (deep > near + .15)); o = o[go] + d[go] * (t[go][:, None] + .002); d = d[go]; gone = gone[go]
            if not len(o): break
    return name, dict(at=[round(float(v) * 10) for v in at], things=base64.b64encode(np.packbits(things, bitorder='little').tobytes()).decode(), cells=[{(B.rooms[z] if z < len(B.R) else 'exterior'): sorted(c % 100000 for c in q if c // 100000 == z) for z in sorted({c // 100000 for c in q})} for q in cells])
def main():
    from embreex import rtcore_scene as rt; from embreex.mesh_construction import TriangleMesh
    global HERE, SHADES; keys, props, T, K, S = scene(); s = rt.EmbreeScene(); TriangleMesh(s, T); names = list(keys); print(len(names), 'things and parts,', len(T), 'triangles', flush=True); V = views(); HERE = (s, T, K, S, V, len(names)); seen = np.zeros((len(V), len(names)), bool); start = time.time(); SHADES = shades(T, names, K); targets(names, props, T, K)
    with multiprocessing.get_context('fork').Pool(WORKERS) as pool: lamps = dict(pool.imap_unordered(shine, [n for n, l in B.LAMP.items() if l.get('shadow') and not l.get('follow') and l['room'] in B.INDEX and l['room'] != 'bedroom'])); print(len(lamps), 'lamps', f'{time.time() - start:.0f} s', flush=True)
    if '--lamps' in argv: j = json.load(open(OUT)); assert j['keys'] == names, 'the things have changed: run it without --lamps'; j['shade'] = SHADE; j['lamps'] = lamps; json.dump(j, open(OUT, 'w'), separators=(',', ':')); print('written', OUT); return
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
    json.dump({'about': 'made by tools/dev/sight.py: what can be seen from each part of a room', 'view': VIEW, 'cell': CELL, 'keys': names, 'at': props, 'shade': SHADE, 'lamps': lamps, 'seen': {f'{B.rooms[v[0]]}/{v[1]}': base64.b64encode(np.packbits(wide[i], bitorder='little').tobytes()).decode() for i, v in enumerate(V)}}, open(OUT, 'w'), separators=(',', ':')); print('written', OUT, os.path.getsize(OUT) // 1024, 'KB;', f'on average {wide.sum(1).mean():.0f} of {len(names)} seen')
OUT = argv[argv.index('--out') + 1] if '--out' in argv else B.SA + 'sight.json'
if __name__ == '__main__': main()
