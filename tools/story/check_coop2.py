#!/usr/bin/env python3
"""Holds every place of the second stretch for two against the plan of the mall.

  python3 tools/story/check_coop2.py [layout.json]

Reads the table in Story/Coop/CoopNight2.Places.cs. For every point: does it lie in the room named behind it, is there free floor for a body, can one walk
there. For the two ways of the drum: is every metre wide enough (radius .45). Then the ways of the scenes, the two lanes, and hiding places near every hunt.
Ends with 1 when something is wrong."""
import heapq, json, math, os, re, sys
sys.dont_write_bytecode = True
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); sys.path.insert(0, os.path.join(ROOT, 'tools', 'world'))
import numpy as np, check_layout as C
from check_layout import CELL, NX, NZ, X0, Z0, Geo
D = json.load(open(sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, 'game/Assets/StreamingAssets/layout.json'))); G = Geo(D)
SRC = open(os.path.join(ROOT, 'game/Assets/OneWatching/Story/Coop/CoopNight2.Places.cs'), encoding='utf-8').read(); HOIST = open(os.path.join(ROOT, 'game/Assets/OneWatching/Story/Coop/CoopNight2.Hoist.cs'), encoding='utf-8').read()
CLEARED = re.findall(r'"(loading_crate[a-z_0-9]*)"', HOIST)          # crates the scene of the hoist puts out of the way
ST = {'B': 'B', 'G0': 'G', 'F': 'F'}; NUM = r'(-?\d*\.?\d+)f?'; PT = re.compile(r'\b(B|G0|F)\(' + NUM + r', ' + NUM + r'\)')
bad = []; said = []
def wrong(s): bad.append(s); print('WRONG  ' + s)
def ok(s): said.append(s); print('   ok  ' + s)
def cell(x, z): return int((z - Z0) / CELL), int((x - X0) / CELL)
def floor(st, r, without=()):
    k = (st, r, False, True); keep = G.props[st]
    if without: G.props[st] = [p for p in keep if p['id'] not in without]; G._r.pop(k, None)
    a = G.free(st, r, False).copy()
    if without: G.props[st] = keep; G._r.pop(k, None)
    for n in ('d_stage', 'd_chapel_n', 'd_main', 'd_volt', 'd_exit', 'd_cin_rear'):     # shut in the step of the building these scenes stand in
        if n in D['doors'] and D['doors'][n]['storey'] == st: m = np.zeros((NZ, NX), bool); G.stamp(m, G.door(n), r); a &= ~m
    return a
def room(st, x, z): return {n for n, r in D['rooms'].items() if r['storey'] == st and r['rect'][0] <= x <= r['rect'][2] and r['rect'][1] <= z <= r['rect'][3]}
def near_free(a, x, z, r=.3):
    i, k = cell(x, z); q = int(r / CELL); return a[i, k] or a[max(0, i - q):i + q + 1, max(0, k - q):k + q + 1].any()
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

P = {}
for name, st, x, z, r, kind in re.findall(r'static readonly Vector3 (\w+) = (B|G0|F)\(' + NUM + ', ' + NUM + r'\); // (\w+) (\w+)', SRC):
    st, x, z = ST[st], float(x), float(z); P[name] = (st, x, z)
    if r not in room(st, x, z): wrong(f'{name} ({st} {x}, {z}) is not in {r} but in {room(st, x, z)}'); continue
    if kind == 'thing': ok(f'{name} lies in {r}'); continue
    a = floor(st, .3, CLEARED if kind == 'cleared' else ())
    if not a[cell(x, z)]:
        c = [(math.hypot(dx, dz), round(x + dx, 1), round(z + dz, 1)) for dx in np.arange(-2, 2.05, .1) for dz in np.arange(-2, 2.05, .1) if a[cell(x + dx, z + dz)]]; wrong(f'{name} ({st} {x}, {z}): no free floor; nearest {sorted(c)[:3]}')
    else: ok(f'{name} free floor in {r}')
for name, body in re.findall(r'static readonly Vector3\[\] (\w+) = \{(.*?)\};', SRC):
    pts = [(ST[a], float(b), float(c)) for a, b, c in PT.findall(body)]; r = .45 if name.startswith('Way') else .3; a = floor(pts[0][0], r); total = 0.; marks = []
    if name == 'Round': pts.append(pts[0])
    for p, q in zip(pts, pts[1:]):
        n = max(2, int(math.dist(p[1:], q[1:]) / .05)); hits = [(round(p[1] + (q[1] - p[1]) * i / n, 2), round(p[2] + (q[2] - p[2]) * i / n, 2)) for i in range(n + 1) if not a[cell(p[1] + (q[1] - p[1]) * i / n, p[2] + (q[2] - p[2]) * i / n)]]
        if hits and name != 'Round': wrong(f'{name}: {p[1:]} to {q[1:]} is blocked at {hits[0]} .. {hits[-1]}')
        total += math.dist(p[1:], q[1:]); marks.append(round(total, 1))
    ok(f'{name}: {total:.1f} m, bends at {marks}')

def way(st, a, b, most, least=0, r=.3, without=()):
    m = walk(floor(st, r, without), P[a][1:], P[b][1:]); (ok if m is not None and least <= m <= most else wrong)(f'{a} to {b}: ' + ('no way' if m is None else f'{m:.1f} m (allowed {least} to {most})'))
way('F', 'AtStraps', 'EndUp', 45); way('F', 'AtStraps', 'MeetUp', 75, 40); way('G', 'AtPin', 'EndDown', 50); way('G', 'AtPin', 'MeetDown', 85, 40)
way('B', 'StoreDoor', 'LaneLeftIn', 20); way('B', 'StoreDoor', 'LaneRightIn', 14); way('B', 'LaneLeftIn', 'LaneLeft', 13, 8); way('B', 'LaneRightIn', 'LaneRight', 11, 6); way('B', 'LaneLeft', 'StoreOut', 8); way('B', 'LaneRight', 'StoreOut', 12); way('B', 'HeComes', 'LaneRightIn', 12)
way('B', 'StoreOut', 'TableA', 25); way('G', 'MeetDown', 'AtDesk', 60); way('G', 'AtDesk', 'AtVent', 20); way('B', 'UnderVent', 'Sit', 10); way('B', 'Sit', 'AtWheel', 26, without=CLEARED); way('B', 'AtWheel', 'AtSill', 4, without=CLEARED); way('F', 'AtBrake', 'AcrossUp', 40); way('G', 'AcrossDown', 'Booth', 20); way('B', 'HeGuards', 'Sit', 6)
gap = math.dist(P['HandLeft'][1:], P['HandRight'][1:]); (ok if 6 <= gap <= 8 else wrong)(f'the two figures stand {gap:.1f} m apart'); 
# from one lane end one must see the other hand: no solid thing over a metre between them
def sight(st, p, q, h=1.45):
    n = int(math.dist(p, q) / .05); out = []
    boxes = [b for b in G.shell(st)] + [b for x in G.props[st] if x['solid'] for b in G.parts(x)]
    for i in range(n + 1):
        x, z = p[0] + (q[0] - p[0]) * i / n, p[1] + (q[1] - p[1]) * i / n
        for b in boxes:
            if b[4] < h < b[5] and C.near(b, np.array([x]), np.array([z]))[0] <= 0: out.append(b[7])
    return sorted(set(out))
for a, b in (('LaneLeft', 'LaneRight'), ('LaneLeft', 'HandRight'), ('LaneRight', 'HandLeft')):
    s = sight('B', P[a][1:], P[b][1:]); (wrong if s else ok)(f'{a} sees {b}' + (f': no, {s}' if s else ''))
hides = {n: h for n, h in D['hide'].items()}; covers = set(D['cover'])
def spot(n): h = D['hide'].get(n) or D['anchors'].get(n); return (h.get('storey') or G.storey(h['pos'][1]), h['pos'][0], h['pos'][2]) if h else None
for where, names, far in (('LaneRight', ('hide_store_wrap', 'hide_store_cage', 'hide_store_aisle'), 17), ('AtWheel', ('hide_loading', 'hide_dock_cage'), 18), ('AtBrake', ('hide_kitchen', 'hide_wc_f'), 26), ('AtDesk', ('hide_info', 'hide_cart_g'), 15), ('AtPin', ('hide_staff_locker',), 15), ('AtStraps', ('hide_home_stock',), 15)):
    for n in names:
        s = spot(n)
        if not s: wrong(f'{n} does not exist'); continue
        d = math.dist(s[1:], P[where][1:]); (ok if s[0] == P[where][0] and d <= far else wrong)(f'{n} is {d:.1f} m from {where}')
# every anchor, door and thing the scenes name is on the plan, and every model exists
import glob
CODE = ''.join(open(f, encoding='utf-8').read() for f in sorted(glob.glob(os.path.join(ROOT, 'game/Assets/OneWatching/Story/Coop/CoopNight2*.cs')))); LINES = json.load(open(os.path.join(ROOT, 'game/Assets/StreamingAssets/lines/coop.json'), encoding='utf-8')); known = set().union(*(D[k] for k in ('anchors', 'doors', 'hide', 'cover', 'switches', 'items', 'rooms') if isinstance(D[k], dict))) | {x['id'] for v in G.props.values() for x in v}
known |= {x['id'] for x in D['switches']} if isinstance(D['switches'], list) else set()
for n in sorted({x for m in re.findall(r'(?:Pos|At|Up|Door|Prop)\("([a-z]\w+)"|"(d_\w+)"|"(btn_\w+)"|"(hide_\w+)"|"(loading_crate\w*)"', CODE) for x in m if x and not x.startswith('vision_') and x not in LINES}): (ok if n in known else wrong)(f'{n} is on the plan' if n in known else f'{n} is not on the plan')
for t in sorted(set(re.findall(r'(?:Thing\(\w|One\(\w+), "([a-z]\w+)"', CODE))): e = os.path.exists(os.path.join(ROOT, 'game/Assets/Art/Props/Models', t + '.fbx')); (ok if e else wrong)(f'model {t}' + ('' if e else ' is missing'))
print(f'\n{len(said)} hold, {len(bad)} wrong'); sys.exit(1 if bad else 0)
