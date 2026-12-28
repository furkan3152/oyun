#!/usr/bin/env python3
"""Holds every place of the third stretch for two against the plan of the mall.

  python3 tools/story/check_coop3.py [layout.json]

Reads the table in Story/Coop/CoopNight3.Places.cs, which stands in the plan's own numbers (z to the south; the helpers there turn it round for the engine).
For every point: is it in the room named behind it, is there free floor. The way of the drum with a radius of .45, his ways, the walks of the scenes, the
walkway, hiding places near the dark way, the seats of the caught, and the boards over the edge of the roof. Ends with 1 when something is wrong."""
import glob, heapq, json, math, os, re, sys
sys.dont_write_bytecode = True
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); sys.path.insert(0, os.path.join(ROOT, 'tools', 'world'))
import numpy as np
from check_layout import CELL, NX, NZ, X0, Z0, Geo
D = json.load(open(sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, 'game/Assets/StreamingAssets/layout.json'))); G = Geo(D); A = os.path.join(ROOT, 'game/Assets/OneWatching/Story/Coop/')
read = lambda n: open(os.path.join(A, n), encoding='utf-8').read(); SRC = read('CoopNight3.Places.cs'); DECK = read('CoopNight3.Deck.cs')
ST = {'G0': 'G', 'F': 'F', 'C_': 'C', 'R': 'R'}; NUM = r'(-?\d*\.?\d+)f?'; KIND = r'(G0|F|C_|R)\(' + NUM + ', ' + NUM + r'\)'
bad = []; said = []
def wrong(s): bad.append(s); print('WRONG  ' + s)
def ok(s): said.append(s); print('   ok  ' + s)
def judge(t, s): (ok if t else wrong)(s)
judge(all(re.search(r'static Vector3 ' + h + r'\(float x, float z\) => new\(x, \d+f, -z\)', SRC) for h in ST), 'the helpers turn the plan round (the engine counts z to the north)')
cell = lambda x, z: (int((z - Z0) / CELL), int((x - X0) / CELL))
def floor(st, r, shut=('d_main', 'd_chapel_n', 'd_volt')):
    a = G.free(st, r, False).copy()
    for n in shut:
        if n in D['doors'] and D['doors'][n]['storey'] == st: m = np.zeros((NZ, NX), bool); G.stamp(m, G.door(n), r); a &= ~m
    return a
def rooms(st, x, z): return {n for n, r in D['rooms'].items() if r['storey'] == st and r['rect'][0] <= x <= r['rect'][2] and r['rect'][1] <= z <= r['rect'][3]}
def walk(a, s, t):
    s, t = cell(*s), cell(*t); d = {s: 0.}; h = [(0., s)]; aim = lambda u: math.hypot(u[0] - t[0], u[1] - t[1]); done = set()
    if not a[s] or not a[t]: return None
    while h:
        _, u = heapq.heappop(h)
        if u == t: return d[u] * CELL
        if u in done: continue
        done.add(u)
        for dz, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1)):
            v = (u[0] + dz, u[1] + dx)
            if 0 <= v[0] < NZ and 0 <= v[1] < NX and a[v] and d[u] + math.hypot(dz, dx) < d.get(v, 1e9) - 1e-9: d[v] = d[u] + math.hypot(dz, dx); heapq.heappush(h, (d[v] + aim(v), v))
    return None
FAR = {'forecourt': (-14, 24, 14, 62)}
def lies(name, st, x, z, r):
    if r in D['rooms']: hit = r in rooms(st, x, z)
    elif r in FAR: a = FAR[r]; hit = st == 'G' and a[0] <= x <= a[2] and a[1] <= z <= a[3]
    else: hit = r == 'roof' and st == 'R'
    if not hit: wrong(f'{name} ({st} {x}, {z}) is not in {r} but in {rooms(st, x, z)}')
    return hit
num = lambda n: float(re.search(r'\b' + n + r' = ' + NUM, DECK)[1]); W, E, N, S = (num('Deck' + k) for k in 'WENS')
P = {}
for name, st, x, z, r, kind in re.findall(r'static readonly Vector3 (\w+) = ' + KIND + r'; // (\w+) (\w+)', SRC):
    st, x, z = ST[st], float(x), float(z); P[name] = (st, x, z)
    if kind != 'deck' and not lies(name, st, x, z, r): continue
    if kind == 'deck': judge(W + .3 <= x <= E - .3 and N + .3 <= z <= S - .3, f'{name} stands on the boards, inside the rail'); continue
    if kind == 'thing' or r in FAR: ok(f'{name} lies in {r}'); continue
    a = floor(st, .3)
    if a[cell(x, z)]: ok(f'{name} free floor in {r}')
    else: c = [(round(math.hypot(dx, dz), 2), round(x + dx, 1), round(z + dz, 1)) for dx in np.arange(-2, 2.05, .1) for dz in np.arange(-2, 2.05, .1) if a[cell(x + dx, z + dz)]]; wrong(f'{name} ({st} {x}, {z}): no free floor; nearest {sorted(c)[:3]}')
WAYS = {}
for name, body in re.findall(r'static readonly Vector3\[\] (\w+) = \{(.*?)\};', SRC):
    pts = [(ST[a], float(b), float(c)) for a, b, c in re.findall(KIND, body)]; WAYS[name] = pts; r = .45 if name == 'WayDrum' else .22 if pts[0][0] == 'C' else .3
    if name == 'Faces' or name == 'HisRound':
        a = floor(pts[0][0], r)
        for p in pts: judge(a[cell(*p[1:])], f'{name} {p[1:]} free floor')
        for p, q in zip(pts, pts[1:] + pts[:1]) if name == 'HisRound' else (): m = walk(a, p[1:], q[1:]); judge(m is not None and m < 45, f'{name} {p[1:]} to {q[1:]}: ' + ('no way' if m is None else f'{m:.1f} m'))
        continue
    a = floor(pts[0][0], r); total = 0.
    for p, q in zip(pts, pts[1:]):
        total += math.dist(p[1:], q[1:]); n = max(2, int(math.dist(p[1:], q[1:]) / .05)); on = [(p[1] + (q[1] - p[1]) * i / n, p[2] + (q[2] - p[2]) * i / n) for i in range(n + 1)]
        hits = [] if p[0] == 'R' and max(p[2], q[2]) > 14.9 else [(round(x, 2), round(z, 2)) for x, z in on if not a[cell(x, z)]]
        if hits: wrong(f'{name}: {p[1:]} to {q[1:]} is blocked at {hits[0]} .. {hits[-1]}')
    ok(f'{name}: {total:.1f} m')
def far(st, a, b, most, r=.3):
    p, q = (P[k][1:] if isinstance(k, str) else k for k in (a, b)); m = walk(floor(st, r), p, q); judge(m is not None and m <= most, f'{a} to {b}: ' + ('no way' if m is None else f'{m:.1f} m (allowed {most})'))
judge(math.dist(WAYS['WayDrum'][-1][1:], P['RopeFoot'][1:]) < .1, 'the drum ends under the rope'); judge(math.dist(WAYS['WayCat'][-1][1:], P['Hoist'][1:]) < .1, 'the walkway ends at the hoist'); judge(all(p[2] < 22 for p in WAYS['HandStreet'][:-1]) and WAYS['HandStreet'][-1][2] > 20, 'he leads as far as the doors, past z 20')
far('F', 'HeStarts', 'RopeFoot', 12); far('G', (11.55, 4.05), 'CrankHook', 14); far('G', 'CrankHook', 'Shaft', 22); far('G', 'HeFront', 'Shaft', 8); far('G', 'Shaft', 'LiesIn', 6); far('G', 'HeStandsIn', 'LiesIn', 5); far('G', 'Shaft', 'InWindow', 10); far('G', 'HeHoldsOut', 'Shaft', 4)
def spot(n): h = D['hide'].get(n) or D['anchors'].get(n); return (h.get('storey') or G.storey(h['pos'][1]), h['pos'][0], h['pos'][2]) if h else None
every = [(n, spot(n)) for n in list(D['hide']) + [n for n in D['anchors'] if n.startswith('hide_')]]
for where in ('RopeFoot', 'CrankHook', 'Monkeys', 'Sheet1', 'Sheet2', 'Shaft'):
    p = P[where]; near = sorted((math.dist(s[1:], p[1:]), n) for n, s in every if s and s[0] == p[0])[:2]; judge(len(near) == 2 and near[1][0] <= 15.5, f'{where}: hide in ' + ', '.join(f'{n} {d:.0f} m' for d, n in near))
# the boards over the edge: how steep the way over the wall is, and that nobody can walk through the front of it
y0, y1 = 13., 14.15; steep = math.degrees(math.atan2(y1 - y0, 2.15)); judge(steep < 40, f'over the wall of the roof: {steep:.0f} degrees, 1.7 m wide'); judge(P['ChairUp'][2] < S and P['ChairDown'][2] > S and P['ChairDown'][1] == P['ChairUp'][1], 'the chair hangs down in front of the boards'); judge(P['ChairDown'][2] > 24.2, 'it lands outside of the glass')
judge(abs(P['JackAt'][1]) < .95 and abs(P['LiesIn'][1]) + .5 < .95 + .3, 'jack and arms are between the open leaves (1.9 m)')
CODE = ''.join(open(f, encoding='utf-8').read() for f in sorted(glob.glob(A + 'CoopNight3*.cs'))); known = set().union(*(D[k] for k in ('anchors', 'doors', 'hide', 'cover', 'items', 'rooms') if isinstance(D[k], dict))) | {x['id'] for v in G.props.values() for x in v} | {x if isinstance(x, str) else x.get('id') for x in D['cover']}
for n in sorted({x for m in re.findall(r'(?<![A-Za-z])(?:Pos|At|Up|Door|Prop)\("([a-z]\w+)"|"(d_\w+)"|"(hide_\w+)"|\bAt = "(\w+)"|Begin\(c, "(\w+)"', CODE) for x in m if x}): judge(n in known or n == 'hide_bed', f'{n} is on the plan')
for z in sorted({x for m in re.findall(r'c\.Power\("(\w+)"|foreach \(var z in new\[\] \{ ([^}]*)\}', CODE) for x in ([m[0]] if m[0] else re.findall(r'"(\w+)"', m[1]))}): judge(z in D['rooms'] or z in D.get('areas', {}), f'room {z}')
print(f'\n{len(said)} hold, {len(bad)} wrong'); sys.exit(1 if bad else 0)
