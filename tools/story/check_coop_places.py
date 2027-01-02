#!/usr/bin/env python3
"""Places of the first stretch of the night for two against the plan of the mall. usage: python3 tools/story/check_coop_places.py
Reads every P(x, y, z) and every anchor, hiding place and lamp named in Story/Coop/CoopNight1*.cs; exits with 1 when one of them is not where a body can stand."""
import json, math, os, re, sys
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); L = json.load(open(os.environ.get('OW_LAYOUT') or R + '/game/Assets/StreamingAssets/layout.json')); D = R + '/game/Assets/OneWatching/Story/Coop/'
src = {f: open(D + f, encoding='utf-8').read() for f in sorted(os.listdir(D)) if re.match(r'CoopNight1.*\.cs$', f)}; bad = []; seen = 0
def room(x, y, z):
    for k, r in L['rooms'].items():
        a = r['rect']
        if a[0] <= x <= a[2] and a[1] <= z <= a[3] and r['y'] - .1 <= y <= r['y'] + r['h']: return k
    for k, r in L['exterior'].items():
        a = r['rect']
        if r['storey'] == 'G' and a[0] <= x <= a[2] and a[1] <= z <= a[3] and -.1 <= y < 4: return k
def over(x, z, p, m):  # how deep a circle of m stands in a thing
    a = math.radians(p['yaw']); dx, dz = x - p['pos'][0], z - p['pos'][2]; u, v = dx * math.cos(a) - dz * math.sin(a), dx * math.sin(a) + dz * math.cos(a)
    return max(abs(u) - p['size'][0] / 2, abs(v) - p['size'][2] / 2) < m
# name -> (room it has to be in, does somebody stand there)
WANT = {'CarAt': ('forecourt', 0), 'BehindCar': ('forecourt', 1), 'Leaning': ('home_beds', 0), 'OnStage': ('playhouse', 2), 'Mat': ('playhouse', 1), 'WatchFrom': ('playhouse', 1), 'Opening': ('concourse_g', 1), 'WasherFrom': ('home_floor', 1), 'WasherTo': ('home_floor', 1), 'Sheet': ('home_floor', 0), 'Winch': ('roof', 0), 'Chair': ('roof', 0), 'Bar': ('roof', 0)}
pts = {}
for f, t in src.items():
    for n, a in re.findall(r'(\w+) = P\(([^)]*)\)', t): pts[n] = tuple(float(x.strip().rstrip('f')) for x in a.split(','))
def at(name, p, want, stands):
    global seen; seen += 1; x, y, z = p; r = room(x, y, z)
    if want and r != want: bad.append(f'{name} {p} is in {r}, not in {want}')
    if stands:
        for q in L['props']:
            if q.get('solid') and abs(q['pos'][1] - y) < 1.2 and q['pos'][1] + q['size'][1] > y + .25 and q['size'][1] > .12 and over(x, z, q, .24) and not (stands == 2 and q['type'] == 'stage_play'): bad.append(f'{name} {p} stands in {q["id"]}')
for n, p in pts.items(): at(n, p, *WANT.get(n, (None, 0)))
ASIDE = {int(n): tuple(float(x.strip().rstrip('f')) for x in a.split(',')) for t in src.values() for n, a in re.findall(r'case (\d+): return P\(([^)]*)\)', t)}
if set(WANT) - set(pts): bad.append('not found in the code: ' + ' '.join(set(WANT) - set(pts)))
# the way on the stage and the way of the washer are free
for n, a, b, k in (('the way to the mat', 'OnStage', 'Mat', 1), ('the way of the washer', 'WasherFrom', 'WasherTo', 1)):
    for i in range(1, 11): at(f'{n} {i}/10', tuple(pts[a][j] + (pts[b][j] - pts[a][j]) * i / 10 if j != 1 else 5.0 for j in range(3)), None, 2 if n.endswith('mat') else 1)
every = {**L['anchors'], **L['hide'], **L.get('pose', {})}; items = {**L.get('items', {})}
for f, t in src.items():
    for a in set(re.findall(r'(?<![A-Za-z])(?:At|Pos|Up)\("([a-z0-9_]+)"', t)) | set(re.findall(r'At = "([a-z0-9_]+)"', t)) | set(re.findall(r'"((?:hide|camp)_[a-z0-9_]+)"', t)):
        seen += 1
        if a not in every: bad.append(f'{f}: no place {a}')
# where he hunts there are two hiding places near; cover counts as well
WHERE = {**{p["id"]: p["pos"] for p in L["props"]}, **{p["extra"]["cover"]: p["pos"] for p in L["props"] if (p.get("extra") or {}).get("cover")}}
def named(d): return d.items() if isinstance(d, dict) else [(v, {"pos": WHERE[v]}) for v in d or [] if v in WHERE]
def near(p, r): return [k for g in ('hide', 'cover', 'anchors') for k, v in named(L.get(g) if g != 'anchors' else {k: v for k, v in L['anchors'].items() if k.startswith('hide_')}) if abs(v['pos'][1] - p[1]) < 2 and math.dist((v['pos'][0], v['pos'][2]), (p[0], p[2])) < r]
for n, p in (('Opening', pts['Opening']), ("Bellamy's", tuple(L['anchors']['bellamys_center']['pos']))):
    seen += 1; k = near(p, 15)
    if len(k) < 2: bad.append(f'{n}: only {k} within 15 m')
    else: print(n, 'hides within 15 m:', ' '.join(k))
for i in range(1, 21):
    seen += 1; a = L['areas'].get(f'home_{i}')
    if not a: bad.append(f'no area home_{i}'); continue
    r = a['rect']; m = ASIDE.get(i, ((r[0] + r[2]) / 2, 5.0, (r[1] + r[3]) / 2)); s = [q['id'] for q in L['props'] if q.get('solid') and abs(q['pos'][1] - 5) < .5 and over(m[0], m[2], q, .2)]
    if not (r[0] < m[0] < r[2] and r[1] < m[2] < r[3]): bad.append(f'home_{i}: {m} is not in this room')
    if s: bad.append(f'home_{i}: he would stand in ' + ' '.join(s))
print(f'{seen} places, {len(bad)} wrong'); print('\n'.join(bad)); sys.exit(bool(bad))
