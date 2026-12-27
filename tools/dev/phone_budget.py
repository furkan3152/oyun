#!/usr/bin/env python3
"""What the picture of the weakest phone costs in every place of the larger mall where the story or a hiding place puts him, worked out from the files, against the limits in Core/Tiers.cs.
usage: tools/dev/phone_budget.py [--pc] [--all] [--models]      --pc: the strongest computer instead, to compare with a measured frame. --all: every place, not only the worst twenty. --models: only the list of the models
Counted: rooms, doors that stand open, props with their triangles and materials, how World/Merged joins them (room, material, 13 metre part, size), what of it is left out or made coarser far away, the pictures of the materials in view, the lamps of each beat.
Not counted: doors, ropes, glass, crowd and all that moves by itself, haze and glow, the interface. Against two measured frames of the strongest computer (c1.02 and c3.05, see MEASURED; --pc prints both) it finds about two thirds of the draws and three quarters of the triangles in the street, and less than half of both in the small chapel: a real frame holds more than what stands here.
The last two columns: the same place with the lighter models, lighter rooms and joined pictures of the lists at the end."""
import collections, functools, glob, importlib.util, json, math, os, re, sys
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); ART = ROOT + '/game/Assets/Art/'; PC = '--pc' in sys.argv
src = open(ROOT + '/tools/dev/phone_memory.py').read(); mem = {'__name__': 'mem', '__file__': ROOT + '/tools/dev/phone_memory.py'}; exec(compile(src.rsplit('\nmain()', 1)[0], 'phone_memory', 'exec'), mem); picture = mem['picture']
def limits():  # the numbers of the level "phone low", read from the game
    s = open(ROOT + '/game/Assets/OneWatching/Core/Tiers.cs').read(); row = re.search(r'Tier = Tier\.PhoneLow,.*', s).group(0); l = re.search(r'Most = new FrameLimits \{([^}]*)\}', row).group(1); f = {k: float(v) for k, v in re.findall(r'(\w+) = ([\d.]+)f?', l)}; f['Sight'] = float(re.search(r'Sight = ([\d.]+)f', row).group(1)); return f
LIMIT = limits(); SIGHT = 1.0 if PC else LIMIT['Sight']; ASPECT = 16 / 9 if PC else 2460 / 1080; FOV = 47.0  # up and down
STEPS = [0, .006, .012, .026, .05]; LEFT = [1, .86, .79, .75, .76]  # triangles left on each level of the joined meshes: measured for the whole mall, 3579 / 3069 / 2827 / 2678 / 2729 thousand
SHADOW = .71; FIGURE_TRIS, FIGURE_DRAWS = 60000, 30  # shadow meshes against the full ones, measured 3489 -> 2491 thousand; one figure beside him and his own arms
MEASURED = {'street_day': ((-21.5, 1.62, -8.3), (-5, -2.2), 725, 1011), 'chapel': ((1.3, -3.38, 6.1), (-.7, -6), 235, 424)}
L = json.load(open(ROOT + '/tools/world/layout_next.json')); M = json.load(open(ART + 'Env/manifest.json')); C = json.load(open(ART + 'Props/catalog.json'))['types']; LIGHT = json.load(open(ROOT + '/game/Assets/StreamingAssets/lighting.json')); rooms = L['rooms']
M11 = 1 / math.tan(math.radians(FOV / 2)); HALF = math.degrees(math.atan(math.tan(math.radians(FOV / 2)) * ASPECT))

def room_at(p):
    best = None
    for r, d in rooms.items():
        x0, z0, x1, z1 = d['rect']
        if x0 - .3 <= p[0] <= x1 + .3 and z0 - .3 <= p[2] <= z1 + .3 and d['y'] - .4 <= p[1] < d['y'] + d['h'] + .3 and (best is None or (x1 - x0) * (z1 - z0) < best[0]): best = ((x1 - x0) * (z1 - z0), r)
    return best and best[1]

# ---- what is joined to what: one part of the picture for each room, material, piece of the room and size
class Part: __slots__ = ('room', 'mat', 'tris', 'small', 'box', 'who', 'cast')
parts = collections.defaultdict(list); heavy = collections.defaultdict(collections.Counter)
def shell(r):
    if r not in M['zones']: x0, z0, x1, z1 = rooms[r]['rect']; return int((x1 - x0) * (z1 - z0) * 12), ['mat_wall_cream', 'mat_ceiling', 'mat_floor', 'mat_trim', 'mat_pal_metal']
    z = M['zones'][r]; f = ART + z['fbx']; return z['tris'], sorted({m.decode() for m in re.findall(rb'(mat_\w+)\x00\x01Material', open(f, 'rb').read())}) if os.path.exists(f) else ['mat_wall_cream']
groups = {}
def put(r, mat, tris, small, box, who):
    d = rooms[r]; x0, z0, x1, z1 = d['rect']; nx, nz = max(1, round((x1 - x0) / 13)), max(1, round((z1 - z0) / 13)); cx, cz = (box[0] + box[3]) / 2, (box[2] + box[5]) / 2; cell = -1 if nx * nz == 1 or box[3] - box[0] > 18.2 or box[5] - box[2] > 18.2 else min(nz - 1, max(0, int((cz - z0) / (z1 - z0) * nz))) * nx + min(nx - 1, max(0, int((cx - x0) / (x1 - x0) * nx)))
    k = (r, mat, cell, 0 if small <= 0 else 1 if small <= .35 else 2 if small <= .7 else 3); g = groups.get(k)
    if g is None: g = groups[k] = Part(); g.room, g.mat, g.tris, g.small, g.box, g.who = r, mat, 0, 0, list(box), collections.Counter(); parts[r].append(g)
    g.tris += tris; g.small = max(g.small, small); g.who[who] += tris; g.box = [min(a, b) for a, b in zip(g.box[:3], box[:3])] + [max(a, b) for a, b in zip(g.box[3:], box[3:])]
for r, d in rooms.items():
    n, mats = shell(r); x0, z0, x1, z1 = d['rect']
    for m in mats: put(r, m, n / len(mats), 0, (x0, d['y'], z0, x1, d['y'] + d['h'], z1), 'the room itself')
for p in L['props']:
    r = room_at(p['pos']); c = C.get(p['type'])
    if not r or not c: continue
    a = math.radians(p.get('yaw', 0)); w, h, t = p['size']; dx, dz = abs(math.cos(a)) * w / 2 + abs(math.sin(a)) * t / 2, abs(math.sin(a)) * w / 2 + abs(math.cos(a)) * t / 2; x, y, z = p['pos']; big = max(w, h, t); mats = c.get('materials') or ['mat_pal_plastic']
    for m in mats: put(r, m, c['tris'] / len(mats), big if big <= 1.2 else 0, (x - dx, y, z - dz, x + dx, y + h, z + dz), p['type'])

# ---- what one sees through what
ways = collections.defaultdict(list)
def way(a, b, seg, door=None):
    if a and b and a != b: ways[a].append((b, seg, door)); ways[b].append((a, seg, door))
for k, d in L['doors'].items():
    x, y, z = d['pos']; w = d['w'] / 2; o = .6; a, b = ((x, y + .5, z - o), (x, y + .5, z + o)) if d['axis'] == 'x' else ((x - o, y + .5, z), (x + o, y + .5, z)); way(room_at(a), room_at(b), (x - w, z, x + w, z) if d['axis'] == 'x' else (x, z - w, x, z + w), None if d['kind'] in ('open', 'glass') else k)
for k, d in L['windows'].items():
    x0, z0, x1, z1 = d['rect']; y = d['y0'] + (0 if d['storey'] == 'G' else 5 if d['storey'] == 'F' else -5) + .2; y = y if d['y0'] < 3 and d['storey'] != 'F' else d['y0'] + .2; mx, mz = (x0 + x1) / 2, (z0 + z1) / 2; flat = abs(z1 - z0) < .01; a, b = ((mx, y, mz - .6), (mx, y, mz + .6)) if flat else ((mx - .6, y, mz), (mx + .6, y, mz)); way(room_at(a), room_at(b), (x0, z0, x1, z1))
for a, b in L['open']:
    p, q = rooms[a]['rect'], rooms[b]['rect']; x0, z0, x1, z1 = max(p[0], q[0]), max(p[1], q[1]), min(p[2], q[2]), min(p[3], q[3]); way(a, b, (min(x0, x1), min(z0, z1), max(x0, x1), max(z0, z1)))
for r in [r for r in rooms if r.startswith('concourse_g')]:
    if 'concourse_f' in rooms: way(r, 'concourse_f', tuple(next((h['rect'] for h in L['holes'] if h['kind'] == 'atrium'))))

def turn(a): return (a + 180) % 360 - 180
def span(eye, yaw, x0, z0, x1, z1):  # from where to where it lies in the picture, in degrees from its middle
    if x0 - .4 <= eye[0] <= x1 + .4 and z0 - .4 <= eye[2] <= z1 + .4: return -180, 180
    at = [turn(math.degrees(math.atan2(x - eye[0], z - eye[2])) - yaw) for x, z in ((x0, z0), (x1, z0), (x0, z1), (x1, z1))]
    if max(at) - min(at) > 180: at = [a % 360 for a in at]; lo, hi = min(at), max(at); return (lo, hi) if lo < 180 else (lo - 360, hi - 360)
    return min(at), max(at)
def seen(eye, start, yaw, shut):
    got = {}; todo = [(start, -HALF, HALF, 0)]
    while todo:
        r, lo, hi, n = todo.pop(); old = got.get(r)
        if old and old[0] <= lo and old[1] >= hi: continue
        got[r] = (min(lo, old[0]), max(hi, old[1])) if old else (lo, hi)
        if n > 3: continue
        for b, s, door in ways[r]:
            if door and door in shut: continue
            a, z = span(eye, yaw, *s); a, z = max(a, lo), min(z, hi)
            if a < z: todo.append((b, a, z, n + 1))
    return got
@functools.lru_cache(None)
def look(mat): f = M['materials'].get(mat, {}).get('files', {}); return tuple(sorted(set(ART + v for v in f.values() if os.path.exists(ART + v))))
@functools.lru_cache(None)
def heavy_picture(p): return picture(p, 0 if PC else 1) / 1048576

SIZE = {}
for p in L['props']: SIZE.setdefault(p['type'], p['size'])
def want(t): w, h, d = SIZE[t]; lines = LIMIT['Pixels'] ** .5 * .663 * M11 / 2 / 3; return min(3000, max(300, 2 * max(w, d) * h * lines * lines / 12))  # one triangle for 12 points, three metres away
ROOM = 25000  # a large room should have no more
@functools.lru_cache(None)
def lighter(w, r): have = M['zones'][r]['tris'] if w == 'the room itself' and r in M['zones'] else C[w]['tris'] if w in C else 1; return min(1, (ROOM if w == 'the room itself' else want(w) if w in C else 1) / have)
def frame(eye, yaw, start, shut):
    n = FIGURE_DRAWS; tris = FIGURE_TRIS; full = collections.Counter(); pics = set(); mats = set(); dark = 0; light = FIGURE_TRIS / 2; joined = set(); rooms_in = seen(eye, start, yaw, shut); caster = set(); far = M11 / .06 * SIGHT; fine = M11 * 260 * SIGHT
    for r, (lo, hi) in rooms_in.items():
        if r in M['zones']:
            for k in ('lm_main', 'lm_emer'):
                if os.path.exists(ART + M['zones'][r].get(k, '-')): pics.add(ART + M['zones'][r][k])
        for g in parts[r]:
            b = g.box; near = [min(max(e, b[i]), b[i + 3]) for i, e in enumerate(eye)]; away = math.dist(near, eye)
            if r == start and away < (36 if PC else 12): dark += g.tris * SHADOW * .5; caster.add((r, g.box[0] // 10, g.small > 0))  # the one lamp: half of what is round him
            if g.small > 0 and away > g.small * 1.5 * far: continue
            a, z = span(eye, yaw, b[0], b[2], b[3], b[5])
            if z < lo or a > hi: continue
            if away < (36 if PC else 12): dark += g.tris * SHADOW  # the torch
            level = 0
            while level + 1 < 5 and away > STEPS[level + 1] * fine: level += 1
            n += 1; t = g.tris * LEFT[level]; tris += t; mats.add(g.mat); pics.update(look(g.mat))
            light += sum(k * LEFT[level] * lighter(w, r) for w, k in g.who.items()); joined.add((r, g.box[0] // 13, g.small > 0, g.mat.split('_')[1]))
            for w, k in g.who.items(): full[(w, r) if w == 'the room itself' else (w, '')] += k * LEFT[level]
    return dict(draws=n, tris=tris, tex=sum(heavy_picture(p) for p in pics), rooms=rooms_in, who=full, shadow=dark + FIGURE_TRIS, casters=len(caster) + 10, mats=len(mats), light=light, joined=len(joined) + FIGURE_DRAWS)

def places():
    for s in L['steps']:
        if s.get('pos') and s.get('room') in rooms:
            yield s['id'], s['room'], s['pos'], set(s['closed'])
            for r in s.get('route', []):
                if r.get('room') in rooms and r.get('pos'): yield s['id'] + ' ' + r['at'], r['room'], r['pos'], set(s['closed'])
    night = set(L['steps'][-1]['closed'])
    for r, d in rooms.items(): x0, z0, x1, z1 = d['rect']; f = .15; yield 'room ' + r, r, (x0 + (x1 - x0) * f, d['y'], z0 + (z1 - z0) * f), {k for k, v in L['doors'].items() if v['kind'] in ('metal', 'wood', 'lift', 'exit')}
def worst(eye, r, shut): return max((frame(eye, y, r, shut) | {'yaw': y} for y in range(0, 360, 30)), key=lambda f: max(f['draws'] / LIMIT['Draws'], f['tris'] / LIMIT['Triangles']))

def models():
    n = collections.Counter(p['type'] for p in L['props']); print('\nmodels that need a lighter version for this level (too many triangles for their size on 576 lines: more than one for every 12 points three metres away)\nmodel                     triangles  should have  times  together')
    rows = []
    for t, k in n.items():
        if t not in C: continue
        aim = want(t)
        if C[t]['tris'] > aim * 1.3: rows.append((k * (C[t]['tris'] - aim), t, C[t]['tris'], int(aim), k))
    for _, t, have, aim, k in sorted(rows, reverse=True)[:None if '--all' in sys.argv else 45]: print(f'{t:26}{have:8}{aim:12}{k:8}{have * k / 1000:8.0f}k')
    print(f'{len(rows)} models; with them the props of the whole mall go from {sum(C[t]["tris"] * k for t, k in n.items() if t in C) / 1000:.0f}k to {sum(C[t]["tris"] * k for t, k in n.items() if t in C) / 1000 - sum(r[0] for r in rows) / 1000:.0f}k triangles')
    print('\nrooms that need a lighter version: ' + ', '.join(f'{r} {z["tris"] / 1000:.0f}k' for r, z in sorted(M['zones'].items(), key=lambda x: -x[1]['tris']) if z['tris'] > ROOM))

def main():
    if '--models' in sys.argv: return models()
    print('limits: ' + ', '.join(f'{k} {v:g}' for k, v in LIMIT.items())); out = []
    beats = LIGHT['beats']
    for name, r, p, shut in places():
        if r not in rooms: continue
        eye = (p[0], p[1] + 1.62, p[2]); f = worst(eye, r, shut); b = beats.get(name.split()[0], {}); f.update(name=name, room=r, lamps=len(b.get('lamps', {})), shadows=len(b.get('shadow', []))); f['over'] = max(f['draws'] / LIMIT['Draws'], f['tris'] / LIMIT['Triangles'], f['shadow'] / LIMIT['ShadowTriangles'], f['tex'] / LIMIT['TextureMB']); out.append(f)
    out.sort(key=lambda f: -f['over']); once = {}
    for f in out: once.setdefault((f['room'], f['draws'], int(f['tris']), int(f['shadow'])), f)  # the same spot in several beats stands here once
    out = list(once.values()); bad = [f for f in out if f['over'] > 1]; print(f'{len(out)} places, {len(bad)} over a limit\n\nplace                                room              times  draws   tris  shadow  tex MB  lamps  after: draws  tris   heaviest')
    for f in out if '--all' in sys.argv else out[:20]:
        top = ', '.join(f'{(w + " " + r).strip()} {k / 1000:.0f}k' for (w, r), k in f['who'].most_common(4)); print(f'{f["name"][:36]:36} {f["room"]:17}{f["over"]:6.1f}{f["draws"]:7}{f["tris"] / 1000:6.0f}k{f["shadow"] / 1000:7.0f}k{f["tex"]:8.0f}{f["lamps"]:7}{f["joined"]:13}{f["light"] / 1000:5.0f}k   {top}')
    for k, u in (('draws', 'Draws'), ('tris', 'Triangles'), ('shadow', 'ShadowTriangles'), ('tex', 'TextureMB'), ('lamps', 'Lamps')): print(f'over the limit of {u}: {sum(f[k] > LIMIT[u] for f in out)} places')
    print(f'with the lighter things: over the limit of Draws {sum(f["joined"] > LIMIT["Draws"] for f in out)}, of Triangles {sum(f["light"] > LIMIT["Triangles"] for f in out)} places')
    if PC:
        print('\nagainst the measured frames'); 
        for k, (eye, to, draws, tris) in MEASURED.items(): r = room_at((eye[0], eye[1] - 1.6, eye[2])); f = frame(eye, math.degrees(math.atan2(to[0] - eye[0], to[1] - eye[2])), r, {d for d, v in L['doors'].items() if v['kind'] in ('metal', 'wood', 'lift', 'exit')}); print(f'{k}: worked out {f["draws"]} draws, {f["tris"] / 1000:.0f}k triangles in {sorted(f["rooms"])}; measured {draws} and {tris}k')
    else: models()
main()
