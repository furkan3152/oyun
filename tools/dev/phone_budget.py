#!/usr/bin/env python3
"""What one picture costs in every place of the mall where the story or a hiding place puts him, against the limits in Core/Tiers.cs. It does with the real models what World/Merged.cs, RoomPortals.cs, Culling.cs and Lights.cs do, with the constants of those files.
usage: tools/dev/phone_budget.py [--high | --pc] [--all] [--memory]     without a word: phone low. --high: phone high. --pc: the computer. --all: every place, not only the worst twenty. --memory: only the memory of the joined meshes
For every place the worst of twelve directions. Doors stand open unless the story shuts them there. Steps with a torch are counted with the torch, all others with the first lamps of their scene; a place without a scene with the torch.
picture: rooms and props as they are joined, one figure and his arms (60,000). shadows: only the building; the figures have 60,000 of their own. On the two stronger levels of the computer the picture is sent twice (floor reflections need the depth of it first): "together" is twice the picture and the shadows.
Not counted: door leaves, bodies of lamps, ropes, glass, crowd, haze and glow, the interface. The joined meshes agree with the engine, the rest does not: the phone level in the engine draws 830 to 1000 times with 360,000 to 450,000 triangles on the concourse where this says 570 to 740 and 280,000 to 330,000. Shadows without a stand-in: 71 of 100 triangles are left, measured in the game."""
import collections, functools, json, math, os, re, sys
import ctypes, subprocess
import numpy as np
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); sys.path.insert(0, ROOT + '/tools/dev'); import meshes
ART = ROOT + '/game/Assets/Art/'; W = os.environ.get('OW_WORLD', ROOT + '/game/Assets/OneWatching/World') + '/'; SA = ROOT + '/game/Assets/StreamingAssets/'
PC = '--pc' in sys.argv; HIGH = '--high' in sys.argv; TIER = 'PcMiddle' if PC else 'PhoneHigh' if HIGH else 'PhoneLow'
read = lambda p: open(p).read(); MERGED = read(W + 'Merged.cs') + read(W + 'Merged.Rooms.cs'); TIERS = read(ROOT + '/game/Assets/OneWatching/Core/Tiers.cs'); LM = read(W + 'Logic/LightModels.cs')
def const(name, src=None, other=None):
    m = re.search(r'\b' + name + r' = ([-\d.]+)f?\b', src or MERGED)
    if m: return float(m.group(1))
    if other is None: raise SystemExit(f'{name} is not in the game any more')
    return other
ROW = re.search(r'Tier = Tier\.' + TIER + r',.*', TIERS).group(0); LOW = re.search(r'Tier = Tier\.PhoneLow,.*', TIERS).group(0); LIMIT = {k: float(v) for k, v in re.findall(r'(\w+) = ([\d.]+)f?', re.search(r'Most = new FrameLimits \{([^}]*)\}', LOW).group(1))}
row = lambda k, other: float((re.search(k + r' = ([\d.]+)f?', ROW) or [0, other])[1]); SIGHT = row('Sight', 1); SHADOWLAMPS = int(row('ShadowLamps', 4)); LAMPS = int(row('Lamps', 24)); FAR_SHADOW = row('ShadowDistance', 0) or 24
# ---- what can be tried: everything the counter takes from the game stands here
P = dict(Cell=const('Cell'), ShadowCell=const('ShadowCellFull' if PC else 'ShadowCellLean'), Few=const('FewFull' if PC else 'FewLean'), Most=const('LeanVertices'), SideCell=const('SideCell', other=0), Rects=int(const('MostHoles', read(W + 'Logic/RoomPortals.cs'), 1)), HandReach=const('HandReach', read(W + 'Lights.cs'), 1e9) if not PC else 1e9, Bands='Band Band' in MERGED, NearPc=const('NearPc', LM, 1e9), ShadeAll=const('ShadePc', LM, 0.), Hide='Hidden(' in MERGED, Fall='Falls(' in MERGED, Sight='SightMap' in MERGED, DarkStep=const('LeanShadowStep', other=0.) if not PC else 0., DarkDrop=const('LeanShadowDrop', other=0.), SkyReach='x.Sky || x.Follow' not in read(W + 'Lights.cs') and 'x.Sky ? mall.Rooms.All' not in read(W + 'Lights.cs'), First='map.Meets(' in MERGED, Levels='LevelSteps' in MERGED, Faces=True, Steps='', Ball=2, Block='BlockOf(' in MERGED, FewBlock=int(const('BlockFull' if PC else 'BlockLean', other=0)), Single='Single' in MERGED, Split=const('Cell') if 'void Cut(' in MERGED else 0., SplitShadow=const('ShadowCellFull' if PC else 'ShadowCellLean') if 'void Cut(' in MERGED else 0.)
for a in sys.argv[1:]:
    if '=' in a: k, v = a.split('=', 1); P[k] = v if k == 'Steps' else type(P[k])(eval(v))
numbers = lambda k, other: [float(v.strip(' f')) for v in m.group(1).split(',')] if (m := re.search(k + r' = \{([^}]*)\}', MERGED)) else other
LEVELS = list(zip(numbers('LevelStepsFull' if PC else 'LevelSteps', [.05, .1, .2]), numbers('LevelDropsFull' if PC else 'LevelDrops', [.2, .35, .6]))) if P['Levels'] else []; LEVELS = eval(P['Steps']) if P['Steps'] else LEVELS  # how far a corner may move and what is left out, of each level of a joined mesh
FACES = re.findall(r'"(\w+)"', (re.search(r'faces = \{([^}]*)\}', LM) or [0, ''])[1]); face = lambda path: P['Faces'] and any(f in os.path.basename(path) for f in FACES)
LEASTPHONE, LEASTPC, LINESPHONE, LINESPC, FARMOST = const('LeastPhone', LM), const('LeastPc', LM), const('LinesPhone', LM), const('LinesPc', LM), const('FarMost', other=30)
FOV = 2 * math.degrees(math.atan(math.tan(math.radians(37.5)) * 9 / 16)); ASPECT = 16 / 9 if PC else 2460 / 1080; M11 = 1 / math.tan(math.radians(FOV / 2)); FIGURE = (60000, 30); LEFT = .71
L = json.load(open(SA + 'layout.json')); M = json.load(open(ART + 'Env/manifest.json'))['zones']; C = json.load(open(ART + 'Props/catalog.json'))['types']; LIGHT = json.load(open(SA + 'lighting.json')); V3 = lambda p: np.array([p[0], p[1], -p[2]], float)
rect = lambda r: (r[0], -r[3], r[2], -r[1]); rooms = list(L['rooms']); INDEX = {r: i for i, r in enumerate(rooms)}; R = [dict(L['rooms'][r], id=r, xz=rect(L['rooms'][r]['rect'])) for r in rooms]; STREET = len(rooms); FLOOR = {k: s['y'] for k, s in L['storeys'].items()}
def inside(q, x, z): return q[0] <= x < q[2] and q[1] <= z < q[3]
def room_at(p):
    best = -1; area = 1e30
    for i, r in enumerate(R):
        a = (r['xz'][2] - r['xz'][0]) * (r['xz'][3] - r['xz'][1]) + (1e6 if p[1] > r['y'] + r['h'] else 0)
        if r['y'] - .6 < p[1] < r['y'] + r['h'] + .2 and inside(r['xz'], p[0], p[2]) and a < area: best, area = i, a
    return best

# ---- openings, as in RoomPortals.cs
PORTALS = []; UP = np.array([0, 1., 0])
def quad(a, b, q, door=None): PORTALS.append((a, b, np.array(q, float), door))
def wall(a, b, bottom, x, w, h, door=None): u = np.array([1., 0, 0] if x else [0, 0, 1.]) * w / 2; quad(a, b, [bottom - u, bottom + u, bottom + u + UP * h, bottom - u + UP * h], door)
for k, d in L['doors'].items():
    p = V3(d['pos']); n = np.array([0, 0, .6] if d['axis'] == 'x' else [.6, 0, 0]); a, b = room_at(p + UP + n), room_at(p + UP - n)
    if a >= 0 and b >= 0 and a != b: wall(a, b, p, d['axis'] == 'x', d['w'], d['h'], k)
T_ = L['wall_thickness']; WALLS = [((( w['a'] + w['b']) / 2, (w['y0'] + w['y1']) / 2, -w['c']), (w['b'] - w['a'] + w.get('t', T_), w['y1'] - w['y0'], w.get('t', T_))) if w['axis'] == 'x' else ((w['c'], (w['y0'] + w['y1']) / 2, -(w['a'] + w['b']) / 2), (w.get('t', T_), w['y1'] - w['y0'], w['b'] - w['a'] + w.get('t', T_))) for w in L['walls']]
GLASS = []
for k, w in L['windows'].items(): q = rect(w['rect']); GLASS.append((((q[0] + q[2]) / 2, (w['y0'] + w['y1']) / 2, (q[1] + q[3]) / 2), (max(q[2] - q[0], .04), w['y1'] - w['y0'], max(q[3] - q[1], .04))))
for c, s in GLASS:
    x = s[0] > s[2]; n = np.array([0, 0, .6] if x else [.6, 0, 0]); c = np.array(c); a, b = room_at(c + n), room_at(c - n)
    if a >= 0 and b >= 0 and a != b: wall(a, b, c - UP * s[1] / 2, x, s[0] if x else s[2], s[1])
def within(boxes, p, e): return any(all(abs(p[i] - c[i]) <= s[i] / 2 + e for i in range(3)) for c, s in boxes)
for i in range(len(R)):
    for k in range(i + 1, len(R)):
        if R[i]['storey'] != R[k]['storey'] or R[k].get('inside') == rooms[i] or R[i].get('inside') == rooms[k]: continue
        a, b = R[i]['xz'], R[k]['xz']; x = abs(a[2] - b[0]) < .05 or abs(a[0] - b[2]) < .05; z = abs(a[3] - b[1]) < .05 or abs(a[1] - b[3]) < .05
        if not x and not z: continue
        o = 0 if x else 1; at = a[2 + o] if abs(a[2 + o] - b[o]) < .05 else a[o]; lo, hi = max(a[1 - o], b[1 - o]), min(a[3 - o], b[3 - o]); y = R[i]['y']; got = []
        if hi - lo < 1: continue
        for t in np.arange(lo + .25, hi, .5):
            p = (at, y + 1.2, t) if x else (t, y + 1.2, at)
            if within(WALLS, p, .03) or within(GLASS, p, .1): continue
            if any(abs(q[1] - y) < 1 and abs(-q[2] - p[2]) < (.2 if d['axis'] == 'x' else d['w'] / 2 + .1) and abs(q[0] - p[0]) < (d['w'] / 2 + .1 if d['axis'] == 'x' else .2) for d in L['doors'].values() for q in [d['pos']]): continue
            got.append(t)
        if got and got[-1] - got[0] >= .9: m = (got[0] + got[-1]) / 2; wall(i, k, np.array([at, y, m] if x else [m, y, at]), not x, got[-1] - got[0] + .5, min(R[i]['h'], R[k]['h']))
def common(a, b): c = (max(a[0], b[0]), max(a[1], b[1]), min(a[2], b[2]), min(a[3], b[3])); return c if c[2] - c[0] > .05 and c[3] - c[1] > .05 else None
for h in L['holes']:
    y = FLOOR[h['storey']]; under = [k for k, v in FLOOR.items() if v < y - .1]; below = max(under, key=FLOOR.get) if under else None
    for u in range(len(R)):
        part = R[u]['storey'] == h['storey'] and common(R[u]['xz'], rect(h['rect']))
        for d in range(len(R)) if part else ():
            r = R[d]['storey'] == below and common(R[d]['xz'], part)
            if r: c = np.array([(r[0] + r[2]) / 2, y, (r[1] + r[3]) / 2]); room_at(c + UP * .5) == u and room_at(c - UP * 1.2) == d and quad(u, d, [(r[0], y, r[1]), (r[2], y, r[1]), (r[2], y, r[3]), (r[0], y, r[3])])
BY = [[i for i, p in enumerate(PORTALS) if r in p[:2]] for r in range(len(R))]
def view(eye, forward, fov=FOV, aspect=ASPECT, near=.04, far=120.):
    f = np.array(forward, float); f /= np.linalg.norm(f); up = np.array([0, 0, 1.]) if abs(f[1]) > .95 else UP; r = np.cross(up, f); r /= np.linalg.norm(r); u = np.cross(f, r); t = 1 / math.tan(math.radians(fov / 2)); m = np.zeros((4, 4)); m[0, :3] = r * t / aspect; m[1, :3] = u * t; m[2, :3] = f * (far + near) / (far - near); m[3, :3] = f; m[:, 3] = -(m[:, :3] @ np.array(eye)); m[2, 3] -= 2 * far * near / (far - near); return m
WHOLE = (-1, -1, 1, 1)
def visible(room, eye, vp, shut):
    """rooms and, for each, the rectangles of the picture it is seen through"""
    if room < 0: return {i: [WHOLE] for i in range(len(R))}
    got = {room: [WHOLE]}; left = [1500]; eye = np.array(eye)
    def walk(room, path, a, depth):
        if depth > 9: return
        for i in BY[room]:
            left[0] -= 1
            if left[0] <= 0: return
            p = PORTALS[i]; to = p[1] if p[0] == room else p[0]
            if to in path or p[3] in shut: continue
            q = p[2]; n = np.cross(q[1] - q[0], q[2] - q[0]); n /= np.linalg.norm(n); b = a
            if not (abs(n @ (eye - q[0])) < .6 and np.linalg.norm(eye - (q[0] + q[2]) / 2) < np.linalg.norm(q[2] - q[0]) / 2 + .8):
                c = [vp[:, :3] @ v + vp[:, 3] for v in q]; e = []
                for k in range(4):
                    s, t = c[k], c[(k + 1) & 3]
                    if s[3] >= .02: e.append(s)
                    if (s[3] >= .02) != (t[3] >= .02): e.append(s + (t - s) * (.02 - s[3]) / (t[3] - s[3]))
                if not e: continue
                x = [v[0] / v[3] for v in e]; y = [v[1] / v[3] for v in e]; b = (max(a[0], min(x) - .02), max(a[1], min(y) - .02), min(a[2], max(x) + .02), min(a[3], max(y) + .02))
                if b[2] <= b[0] or b[3] <= b[1]: continue
            l = got.setdefault(to, []); add(l, b); walk(to, path | {to}, b, depth + 1)
    walk(room, {room}, WHOLE, 0)
    return got if left[0] > 0 else {i: [WHOLE] for i in range(len(R))}
def add(l, b):  # as RoomPortals.Add: at most so many rectangles for a room, what lies in another one or would be one too many is joined to the one that grows least
    size = lambda q: (q[2] - q[0]) * (q[3] - q[1]); union = lambda p, q: (min(p[0], q[0]), min(p[1], q[1]), max(p[2], q[2]), max(p[3], q[3]))
    best = min(range(len(l)), key=lambda i: size(union(l[i], b)) - size(l[i]), default=-1)
    if best >= 0 and (len(l) >= P['Rects'] or size(union(l[best], b)) <= size(l[best]) + size(b)): l[best] = union(l[best], b)
    else: l.append(b)
def boxes_in(lo, hi, vp, part=WHOLE, wider=.0):
    """which boxes touch a part of the picture"""
    e = (hi - lo) / 2 + wider; c = (lo + hi) / 2; q = np.stack([(c + e * np.array(s)) @ vp[:, :3].T + vp[:, 3] for s in ((-1, -1, -1), (1, -1, -1), (-1, 1, -1), (1, 1, -1), (-1, -1, 1), (1, -1, 1), (-1, 1, 1), (1, 1, 1))], 1); w = q[..., 3:4]
    return ~((q[..., 0] < part[0] * q[..., 3]).all(1) | (q[..., 0] > part[2] * q[..., 3]).all(1) | (q[..., 1] < part[1] * q[..., 3]).all(1) | (q[..., 1] > part[3] * q[..., 3]).all(1) | (q[..., 2] > q[..., 3]).all(1) | (w[..., 0] < .04).all(1))

# ---- the models, joined as Merged.cs joins them
LIB = None; THIN = const('Thin', other=0.)
def less(q, step, small, thin=THIN):
    """which triangles stay when Coarse.Less has gone over them"""
    global LIB
    if LIB is None:
        so = meshes.CACHE + '/coarse.so'; c = ROOT + '/tools/dev/coarse.c'; os.makedirs(meshes.CACHE, exist_ok=True)
        if not os.path.exists(so) or os.path.getmtime(so) < os.path.getmtime(c): subprocess.run(['cc', '-O2', '-shared', '-fPIC', '-o', so, c, '-lm'], check=True)
        LIB = ctypes.CDLL(so); LIB.fewer.argtypes = [ctypes.c_void_p] * 5 + [ctypes.c_int] + [ctypes.c_double] * 5 + [ctypes.c_void_p] * 2; LIB.less.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.c_int, ctypes.c_double, ctypes.c_double, ctypes.c_double, ctypes.c_double, ctypes.c_void_p]
    q = np.ascontiguousarray(q, np.float32); n = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]); n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12); d = ((np.rint(n) + 1) @ [9, 3, 1]).astype(np.uint8); k = np.zeros(len(q), np.uint8); LIB.less(q.ctypes.data, d.ctypes.data, len(q), step, PLANE, small / step, thin * step, k.ctypes.data); return k.astype(bool)
PLANE = .004; FACE = const('FaceStep', other=.25); FACESHADOW = const('FaceShadow', other=1.); INK = (re.search(r'Ink = "(\w+)"', MERGED) or [0, ''])[1]
class Sub: __slots__ = ('mat', 'tris', 'verts', 'lo', 'hi', 'dark')
class N(tuple):
    """triangles of the full version and of each level"""
    def __add__(a, b): return N(x + y for x, y in zip(a, b)) if b != 0 else a
    __radd__ = __add__
    def __lt__(a, b): return a[0] < b
MOVE, PATCH, GLOW = const('Move', other=0.), const('Patch', other=4.), const('GlowStep', other=.25)
def steps(p, f, whole=False, glows=False):
    """which triangles of the piece stay in each lighter list, as Merged.Plan has them made: on phones by Fewer.Of, each from the one before, on computers by Coarse.Less"""
    if not (LIGHTER and MOVE): yield from (np.ones(int(f.sum()), bool) if glows else less(p.P[f], *((l[0] * FACE, l[0] * FACE) if whole else l)) for l in LEVELS); return
    less(p.P[:1], .1, .1); q, n, u, c, v = np.ascontiguousarray(p.P[f], np.float32), p.N[f], p.U[f], p.C[f], p.V[f]; at = np.arange(len(q)); whole_ = len(q)
    for step, drop in LEVELS:
        if whole: step = drop = step * FACE
        if glows: step *= GLOW
        if len(q):
            to = np.zeros(len(q) * 3, np.int32); k = np.zeros(len(q), np.uint8); q, n, u, c, v = (np.ascontiguousarray(x) for x in (q, n, u, c, v)); LIB.fewer(q.ctypes.data, n.ctypes.data, u.ctypes.data, c.ctypes.data, v.ctypes.data, len(q), step * MOVE, 0 if glows else max(step, drop), 0 if glows else step * THIN, step * PATCH, PLANE, to.ctypes.data, k.ctypes.data); k = k.astype(bool); to = to.reshape(-1, 3)[k]; at = at[k]; q, n, u, c, v = q.reshape(-1, 3)[to], n.reshape(-1, 3)[to], u.reshape(-1, 4)[to], c.reshape(-1, 3)[to], v.reshape(-1)[to]
        m = np.zeros(whole_, bool); m[at] = True; yield m
def levels(p, f, whole=False, glows=False): n = int(f.sum()); return N([n] + [int(k.sum()) for k in steps(p, f, whole, glows)] + [n] * (DEEP - len(LEVELS)))
DEEP = max(3, len(LEVELS)); flat = lambda t: N([t] * (DEEP + 1))
def thrown(q, whole=False): return int(less(q, *([P['DarkStep'] * FACESHADOW] * 2 if whole else (P['DarkStep'], P['DarkDrop'])), 0).sum()) if P['DarkStep'] else len(q) * LEFT
@functools.lru_cache(None)
def model(path):
    """pieces of a file: box of each, and per material how many triangles and vertices and where"""
    out = []
    for p in meshes.read(path):
        subs = []
        for m in np.unique(p.M): f = p.M == m; s = Sub(); s.mat = p.mats[m] if m < len(p.mats) else p.mats[0]; s.tris = levels(p, f, '/Props/' in path and face(path), s.mat.startswith('emi_')); s.dark = thrown(p.P[f], '/Props/' in path and face(path)); s.verts = len(np.unique(p.V[f])); q = p.P[f].reshape(-1, 3); s.lo, s.hi = q, None; subs.append(s)
        out.append((p.name, p.P.reshape(-1, 3), subs, p.count))
    return out
@functools.lru_cache(None)
def turned(path, yaw):
    a = math.radians(yaw); m = np.array([[math.cos(a), 0, math.sin(a)], [0, 1, 0], [-math.sin(a), 0, math.cos(a)]]); out = []
    for name, pts, subs, count in model(path):
        lo, hi = pts.min(0), pts.max(0); k = np.array([[x, y, z] for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]) @ m.T; out.append((name, k.min(0), k.max(0), [(s.mat, s.tris, s.verts, (s.lo @ m.T).min(0), (s.lo @ m.T).max(0), s.dark) for s in subs], count))
    return out
LIGHTER = not PC
def near_file(t, near): f = ART + f'Props/Models/{t}_near.fbx'; return f if near and 'near' in C.get(t, {}).get('light', {}) and os.path.exists(f) else ART + f'Props/Models/{t}.fbx'
def far_from(off, near=LIGHTER): return max(LEASTPHONE if near else LEASTPC, off * M11 * 540 / (LINESPHONE if near else LINESPC) * (max(SIGHT, .6) if near else 1))
def glass(mat): return 'glass' in mat and 'fiber' not in mat
def alone(t, p): return p.get('dynamic') or t in ('tv_carton', 'box_furniture', 'laundry_hamper', 'play_tent', 'bench_sheeted', 'tall_sheeted') or p['id'] == 'street_clock'
groups = collections.defaultdict(list); single = []; bands = {}; NAMES = {}
def cell_of(zone, lo, hi, cell):
    q = R[zone]['xz'] if zone < len(R) else (-40, -60, 40, -24); nx, nz = max(1, round((q[2] - q[0]) / cell)), max(1, round((q[3] - q[1]) / cell)); c = (lo + hi) / 2
    if nx * nz == 1 or hi[0] - lo[0] > cell * 1.4 or hi[2] - lo[2] > cell * 1.4: return -1
    return min(nz - 1, max(0, int((c[2] - q[1]) / (q[3] - q[1]) * nz))) * nx + min(nx - 1, max(0, int((c[0] - q[0]) / (q[2] - q[0]) * nx)))
def cut(zone, path, cell):
    """a room model cut into the parts of the picture by where each triangle lies, as Merged.Cut does it: (material, cell, triangles, vertices, low, high)"""
    q = R[zone]['xz'] if zone < len(R) else (-40, -60, 40, -24); nx, nz = max(1, round((q[2] - q[0]) / cell)), max(1, round((q[3] - q[1]) / cell)); out = []
    for p in meshes.read(path):
        c = p.P.mean(1); at = np.clip(((c[:, 2] - q[1]) / (q[3] - q[1]) * nz).astype(int), 0, nz - 1) * nx + np.clip(((c[:, 0] - q[0]) / (q[2] - q[0]) * nx).astype(int), 0, nx - 1); key = p.M.astype(np.int64) * 100000 + at; stay = [np.ones(len(c), bool) for _ in LEVELS]
        for m in np.unique(p.M):
            if (n := p.mats[m] if m < len(p.mats) else p.mats[0]) != INK: f = p.M == m; [y.__setitem__(f, k) for y, k in zip(stay, steps(p, f, False, n.startswith('emi_')))]
        dark = np.ones(len(c), bool)
        if P['DarkStep']:
            for m in np.unique(p.M): dark[p.M == m] = less(p.P[p.M == m], P['DarkStep'], P['DarkDrop'], 0)
        stay += [np.ones(len(c), bool)] * (DEEP - len(stay))
        for k in np.unique(key): f = key == k; v = p.P[f].reshape(-1, 3); out.append((p.mats[k // 100000] if k // 100000 < len(p.mats) else p.mats[0], int(k % 100000), N([int(f.sum())] + [int((f & y).sum()) for y in stay]), len(np.unique(p.V[f])), v.min(0), v.max(0), int((f & dark).sum()) if P['DarkStep'] else int(f.sum()) * LEFT))
    return out
def into(zone, name, pos, small, pieces, far=None, shade=None, closer=None, key=''):
    for i, (n, lo, hi, subs, count) in enumerate(pieces):
        lo, hi = lo + pos, hi + pos; one = lambda q: next((x for x in q if x[0] == n), q[0] if len(pieces) == 1 and len(q) == 1 else None) if q else None
        if count > 30000: single.extend((zone, m, t, a + pos, b + pos, small, name, key) for m, t, v, a, b, _ in subs); continue
        cell, dark = cell_of(zone, lo, hi, P['Cell']), cell_of(zone, lo, hi, P['ShadowCell']); s = small > 0; f, d, c = one(far), one(shade), one(closer); f = f if f and far_off(name) <= FARMOST else None; band = 0
        if f or c:
            band = (zone, cell, s, bool(f)); b = bands.setdefault(band, [lo, hi, 0]); b[0], b[1] = np.minimum(b[0], lo), np.maximum(b[1], hi); b[2] = max(b[2], far_off(name) if f else 0); 
        if f: groups[zone, 'mat_far', cell, 12 + s, band].append((name, flat(f[3][0][1][0]), f[3][0][2], f[3][0][3] + pos, f[3][0][4] + pos, key))
        if c:
            for m, t, v, a, b, _ in c[3]: groups[zone, m, cell, 16 + s, band].append((name, t, v, a + pos, b + pos, key))
        for m, t, v, a, b, h in subs:
            if glass(m): single.append((zone, m, t, a + pos, b + pos, small, name, key)); continue
            groups[zone, m, cell, (8 if f or c else 0) + s, band].append((name, t, v, a + pos, b + pos, key))
            if not d: groups[zone, 'dark', dark, 4 + s, 0].append((name, flat(h), v * .8, a + pos, b + pos, key))
        if d: groups[zone, 'dark', dark, 4 + s, 0].append((name, flat(d[3][0][1][0]), d[3][0][2], d[3][0][3] + pos, d[3][0][4] + pos, key))
        for g in (0,): NAMES[name] = small
@functools.lru_cache(None)
def far_off(t): return C[t]['light']['far']['err'] if t in C and 'far' in C[t].get('light', {}) else 1e9
def build():
    zero = np.zeros(3)
    for r in [*rooms, 'exterior']:
        z = M.get(r); f = z and ART + ('Env/' + z['low'] + '.fbx' if TIER == 'PhoneLow' and z.get('low') else z['fbx'])
        if not f or not os.path.exists(f) or r == 'bedroom': continue
        zone = INDEX.get(r, STREET); NAMES[r] = 0
        if not P['Split']: into(zone, r, zero, 0, turned(f, 0)); continue
        for m, cell, t, v, a, b, _ in cut(zone, f, P['Split']): (single.append((zone, m, t, a, b, 0, r, '')) if glass(m) else groups[zone, m, cell, 0, 0].append((r, t, v, a, b, f'{r}/{m}/{cell}')))
        for m, cell, t, v, a, b, h in cut(zone, f, P['SplitShadow']): glass(m) or groups[zone, 'dark', cell, 4, 0].append((r, flat(h), v * .8, a, b, f'{r}~{cell}'))
    for p in L['props']:
        t = p['type']; pos = V3(p['pos']); zone = room_at(pos + UP * .2)
        if zone < 0 or t not in C or rooms[zone] == 'bedroom': continue
        f = near_file(t, LIGHTER)
        if not os.path.exists(f): continue
        yaw = -p.get('yaw', 0); pieces = turned(f, yaw); lo = np.min([q[1] for q in pieces], 0); hi = np.max([q[2] for q in pieces], 0); big = float((hi - lo).max()); small = big if big <= 1.2 else 0
        if alone(t, p): single.extend((zone, m, n, a + pos, b + pos, small, t, '#' + p['id']) for q in pieces for m, n, v, a, b, _ in q[3]); continue
        e = C[t].get('light', {}) if P['Bands'] else {}; get = lambda k: turned(ART + f'Props/Models/{t}_{k}.fbx', yaw) if k in e and os.path.exists(ART + f'Props/Models/{t}_{k}.fbx') else None
        into(zone, t, pos, small, pieces, get('far') if LIGHTER or far_from(far_off(t)) <= FARMOST else None, get('shade') if LIGHTER or e.get('shade', {}).get('err', 1) <= P['ShadeAll'] else None, turned(near_file(t, True), yaw) if not LIGHTER and P['NearPc'] < 1e8 and 'near' in e else None, key='#' + p['id'])
build()
def join():
    out = {}; first = groups
    if P['Block']:  # crumbs go together with those of the three parts beside theirs first
        first = {}
        for (zone, m, cell, kind, band), l in groups.items():
            k = (zone, m, cell, kind, band)
            if kind < 4 and cell >= 0 and sum(x[1][0] for x in l) < (P['FewBlock'] or P['Few']): q = R[zone]['xz'] if zone < len(R) else (-40, -60, 40, -24); nx = max(1, round((q[2] - q[0]) / P['Cell'])); k = (zone, m, 1000 + cell // nx // 2 * 100 + cell % nx // 2, kind, band)
            first.setdefault(k, []).extend(l)
    for (zone, m, cell, kind, band), l in first.items():
        k = (zone, m, -2, kind, 0) if kind < 4 and sum(x[1][0] for x in l) < P['Few'] else (zone, m, cell, kind, band); out.setdefault(k, []).extend(l)
    for k in list(out):
        if k[3] == 1 and k[2] in (-1, -2) and sum(x[1][0] for x in out[k]) < 600:
            to = next((q for q in ((k[0], k[1], -2, 0, 0), (k[0], k[1], -1, 0, 0)) if q in out), None)
            if to: out[to].extend(out.pop(k))
    return out
class Chunks: pass
def chunks():
    rows = []; who = []; keys = []
    for (zone, m, cell, kind, band), l in join().items():
        i = 0
        while i < len(l):
            k = i; v = 0
            while k < len(l) and (k == i or v + l[k][2] <= P['Most']): v += l[k][2]; k += 1
            q = l[i:k]; small = max(NAMES[x[0]] for x in q) if kind % 4 else 0; t = sum(x[1] for x in q); rows.append((zone, kind, small, t[0], v, *np.min([x[3] for x in q], 0), *np.max([x[4] for x in q], 0), *(bands[band][0] if band else (0, 0, 0)), *(bands[band][1] if band else (0, 0, 0)), bands[band][2] if band else 0, *t[1:])); c = collections.Counter()
            keys.append({x[5] for x in q})
            for x in q: c[x[0]] += x[1][0]
            who.append((m, c, cell)); i = k
    for zone, m, t, a, b, small, name, key in single: t = t[0]; k_ = {key} if key and P['Single'] else None; keys.append(k_); glass(m) or keys.append(None); rows.append((zone, 20, small, t, 0, *a, *b, 0, 0, 0, 0, 0, 0, 0, *[t] * DEEP)); who.append((m, {name: t}, 0)); glass(m) or (rows.append((zone, 21, small, t * LEFT, 0, *a, *b, *[0] * (7 + DEEP))), who.append((m, {name: t}, 0)))
    c = Chunks(); a = np.array(rows, float); c.zone = a[:, 0].astype(int); c.kind = a[:, 1].astype(int); c.small, c.tris, c.verts, c.lo, c.hi, c.blo, c.bhi, c.off = a[:, 2], a[:, 3], a[:, 4], a[:, 5:8], a[:, 8:11], a[:, 11:14], a[:, 14:17], a[:, 17]; c.who = who; c.keys = keys; c.less = np.concatenate([a[:, 3:4], a[:, 18:18 + DEEP]], 1); c.shadow = ((c.kind >= 4) & (c.kind < 8)) | (c.kind == 21); return c
K = chunks(); LEVELFROM = [l[0] * M11 * 540 / (LINESPHONE if LIGHTER else LINESPC) * (max(SIGHT, .6) if LIGHTER else 1) for l in LEVELS] or [1e9]
MAP = None
def seen_from(room, eye):
    """which meshes the map of tools/dev/sight.py shows from where he stands; what it does not know is seen"""
    global MAP
    if MAP is None:
        import base64; MAP = json.load(open(os.environ.get('SIGHT', SA + 'sight.json'))); n = {k: i for i, k in enumerate(MAP['keys'])}; at = {'#' + p['id']: [round(float(v) * 10) for v in V3(p['pos'])] for p in L['props']}; bad = {k for k in n if k[0] == '#' and at.get(k) != MAP['at'].get(k[1:])}; MAP['need'] = [None if l is None or any(k not in n or k in bad for k in l) else np.array([n[k] for k in l]) for l in K.keys]; MAP['bits'] = {k: np.unpackbits(np.frombuffer(base64.b64decode(v), np.uint8), bitorder='little').astype(bool) for k, v in MAP['seen'].items()}; MAP['done'] = {}; MAP['index'] = n; MAP['bad'] = bad
    q = R[room]['xz']; nx, nz = max(1, round((q[2] - q[0]) / MAP['view'])), max(1, round((q[3] - q[1]) / MAP['view'])); k = f"{rooms[room]}/{min(nz - 1, max(0, int((eye[2] - q[1]) / (q[3] - q[1]) * nz))) * nx + min(nx - 1, max(0, int((eye[0] - q[0]) / (q[2] - q[0]) * nx)))}"
    if k not in MAP['done']: b = MAP['bits'].get(k); MAP['done'][k] = np.concatenate([[b is None or w is None or b[w].any() for w in MAP['need']], np.ones(len(K.tris) - len(MAP['need']), bool)]).astype(bool)
    return MAP['done'][k]
def away(lo, hi, p): return np.linalg.norm(np.maximum(np.maximum(lo - p, p - hi), 0), axis=1)

# ---- walls and floors that nobody sees through, as Blinds.cs collects them
def subtract(l, h):
    for r in list(l):
        x0, z0, x1, z1 = max(r[0], h[0]), max(r[1], h[1]), min(r[2], h[2]), min(r[3], h[3])
        if x1 - x0 < 1e-3 or z1 - z0 < 1e-3: continue
        l.remove(r); l.extend(q for q in ((r[0], r[1], r[2], z0), (r[0], z1, r[2], r[3]), (r[0], z0, x0, z1), (x1, z0, r[2], z1)) if q[2] - q[0] > 1e-3 and q[3] - q[1] > 1e-3)
def blinds():
    out = []; rows = collections.defaultdict(list)
    for w in L['walls']: rows[w['axis'], w['c'], w['y0'], w['y1'], w.get('t', T_)].append((w['a'], w['b']))
    for (axis, c, y0, y1, t), l in rows.items():
        l.sort(); a, b = l[0]
        for p, q in l[1:] + [(1e9, 1e9)]:
            if p <= b + t + .01: b = max(b, q); continue
            if (b - a + t) * (y1 - y0) >= 2: out.append((a - t / 2, y0, -c - t / 2, b + t / 2, y1, -c + t / 2) if axis == 'x' else (c - t / 2, y0, -b - t / 2, c + t / 2, y1, -a + t / 2))
            a, b = p, q
    for y in sorted({r['y'] for r in R}):
        for r in R:
            if r['y'] != y or r['storey'] == 'C' or r.get('outdoor') and y < 1: continue
            l = [r['xz']]; [subtract(l, rect(h['rect'])) for h in L['holes'] if h['storey'] == r['storey']]; [subtract(l, o['xz']) for o in R if o.get('inside') == r['id']]; out.extend((q[0], y - .3, q[1], q[2], y, q[3]) for q in l if (q[2] - q[0]) * (q[3] - q[1]) >= 4)
    for r in R:
        if r.get('outdoor') or r['storey'] == 'C': continue
        up = [k for k, v in FLOOR.items() if v > FLOOR[r['storey']] + .1]; up = min(up, key=FLOOR.get) if up else None; l = [r['xz']]; [subtract(l, rect(h['rect'])) for h in L['holes'] if h['storey'] == up]; [subtract(l, o['xz']) for o in R if o.get('inside') == r['id']]; y = r['y'] + r['h']; out.extend((q[0], y, q[1], q[2], y + .2, q[3]) for q in l if (q[2] - q[0]) * (q[3] - q[1]) >= 4)
    return np.array(out)
BLIND = blinds()
def hidden(eye, i):
    """a box is hidden when the ways from the eye to all its corners go through the same wall"""
    if HID.get('eye') == tuple(eye): return HID['is'][i]
    HID['eye'] = tuple(eye); everything = np.zeros(len(K.tris), bool); all_, i = i, np.flatnonzero((K.kind < 20) & ~K.shadow); lo, hi = K.lo[i], K.hi[i]; c = np.stack([np.stack([(lo, hi)[k >> a & 1][:, a] for a in range(3)], 1) for k in range(8)], 1); d = c - eye; d[np.abs(d) < 1e-6] = 1e-6; out = np.zeros(len(i), bool)
    for w in BLIND:
        j = np.flatnonzero(~out); a, b = (w[:3] + .02 - eye) / d[j], (w[3:] - .02 - eye) / d[j]; near = np.minimum(a, b).max(2); far = np.maximum(a, b).min(2); out[j] = ((near < far) & (far > 0) & (near < .999)).all(1)
    everything[i] = out; HID['is'] = everything; return everything[all_]
HID = {}

# ---- one picture
LAMP = LIGHT['lamps']; SPOT = {'torch': (54, 17), 'phone_torch': (74, 9)}
def lit(room, at, aim, angle, shut):
    if 0 < angle < 120: return set(visible(room, at, view(at, aim, angle + 2, 1, .05, 100), shut))
    s = set()
    for d in ((0, 1, 0), (0, -1, 0), (-1, 0, 0), (1, 0, 0), (0, 0, 1), (0, 0, -1)):
        if angle <= 0 or math.degrees(math.acos(max(-1, min(1, np.dot(d, aim) / np.linalg.norm(aim))))) < angle / 2 + 55: s |= set(visible(room, at, view(at, d, 91, 1, .05, 100), shut))
    return s
def first(name):
    """what this lamp lights first; whatever it does not know is drawn"""
    seen_from(0, np.zeros(3)); l = MAP.get('lamps', {}).get(name); size = [i for i, c in enumerate(MAP.get('shade', [])) if abs(c - P['ShadowCell']) < .01]
    if l is None or not size: return np.ones(len(K.tris), bool)
    import base64; bits = np.unpackbits(np.frombuffer(base64.b64decode(l['things']), np.uint8), bitorder='little').astype(bool); good = {k for k, i in MAP['index'].items() if k[0] == '#' and bits[i]} | {f'{r}~{c}' for r, q in l['cells'][size[0]].items() for c in q}; known = lambda k: '~' in k or k in MAP['index'] and k not in MAP['bad']
    return np.array([True if k is None else not all(map(known, k)) or bool(good & k) for k in K.keys] + [True] * (len(K.tris) - len(K.keys)))
@functools.lru_cache(None)
def lamp(name, shut):
    """rooms it reaches and what of the building stands in its light"""
    l = LAMP[name]; at = V3(l['pos']); aim = V3(l['aim']) if l.get('aim') else at - UP
    aim = aim - at if np.linalg.norm(aim - at) > .01 else -UP; angle = l.get('angle') or 0; room = INDEX.get(l['room'], -1); sky = l['fit'] in ('moon', 'sky_glass', 'sun'); n = l['range']; reach = None if sky and not P['SkyReach'] else lit(room, at, aim, angle, shut) | ({room_at(at + aim / np.linalg.norm(aim) * t) for t in np.arange(0, n, 1.)} if sky else set()); hit = K.shadow & (away(K.lo, K.hi, at) < n)
    if reach is not None: hit &= np.isin(K.zone, list(reach))
    if P['First']: hit &= first(name)
    faces = [view(at, aim, min(angle, 170), 1, .2, n)] if angle else [view(at, d, 90, 1, .2, n) for d in ((0, 1, 0), (0, -1, 0), (-1, 0, 0), (1, 0, 0), (0, 0, 1), (0, 0, -1))]; return sum((boxes_in(K.lo, K.hi, v) & hit).astype(int) for v in faces), at, n
def falls(at, eye, f):
    """what can throw a shadow on something he sees that is near enough to show one: all that lies between the lamp and the ball that holds this part of his view"""
    if P['Ball'] == 2:  # the ball around him, however he turns
        way = eye - at; far = np.linalg.norm(way)
        if far <= FAR_SHADOW: return np.ones(len(K.tris), bool)
        c = (K.lo + K.hi) / 2 - at; q = np.linalg.norm(K.hi - K.lo, axis=1) / 2; o = FAR_SHADOW / far; along = c @ way / far; side = np.sqrt(np.maximum(0, (c * c).sum(1) - along * along)); return (along > -q) & (along - q < far + FAR_SHADOW) & (side * math.sqrt(1 - o * o) - along * o <= q)
    r = FAR_SHADOW * .75; to = eye + np.array(f) * FAR_SHADOW * .5 - at; c = (K.lo + K.hi) / 2 - at; q = np.linalg.norm(K.hi - K.lo, axis=1) / 2; t = np.clip(c @ to / max(to @ to, 1e-6), 0, 1); return np.linalg.norm(c - t[:, None] * to, axis=1) < (r * t + q) * 1.1
def frame(eye, yaw, room, shut, lamps, pitch=0.):
    eye = np.array(eye, float); a = math.radians(yaw); f = (math.sin(a), -math.tan(math.radians(pitch)), math.cos(a)); vp = view(eye, f); seen = visible(room, eye, vp, shut)
    if INDEX['entrance'] in seen: seen[STREET] = [WHOLE]
    on = np.isin(K.zone, list(seen)); d = away(K.lo, K.hi, eye); on &= (K.small == 0) | (d <= K.small * M11 / .06 * SIGHT); inview = on & boxes_in(K.lo, K.hi, vp)
    for z, l in seen.items():
        if l != [WHOLE]: i = np.flatnonzero(inview & (K.zone == z) & (K.kind < 20)); ok = np.zeros(len(i), bool); [np.logical_or(ok, boxes_in(K.lo[i], K.hi[i], vp, q, .3), out=ok) for q in l]; inview[i[~ok]] = False
    b = away(K.blo, K.bhi, eye); turn = np.maximum(LEASTPHONE if LIGHTER else LEASTPC, K.off * M11 * 540 / (LINESPHONE if LIGHTER else LINESPC) * (max(SIGHT, .6) if LIGHTER else 1)); k = K.kind & ~1
    show = np.where(k == 8, np.where(K.off > 0, b < turn, True) & (b < P['NearPc'] if not LIGHTER else True), np.where(k == 12, b >= turn, np.where(k == 16, (b >= P['NearPc']) & ((K.off == 0) | (b < turn)), True)))
    pic = inview & show & ~K.shadow & (k < 24)
    if P['Sight'] and room >= 0: pic &= seen_from(room, eye)
    if P['Hide']: i = np.flatnonzero(pic & (K.kind < 20)); pic[i[hidden(eye, i)]] = False
    dark = np.zeros(len(K.tris), int)
    for name in lamps:
        if name in SPOT: n = SPOT[name]; at = eye - UP * .15; dark += (on & K.shadow & (d < min(n[1], P['HandReach'])) & boxes_in(K.lo, K.hi, view(at, f, n[0], 1, .18, n[1]))).astype(int)
        elif name in LAMP and LAMP[name]['room'] in INDEX: hit, at, n = lamp(name, shut); dark += hit * on * (falls(at, eye, f) if P['Fall'] else 1) if np.linalg.norm(at - eye) < 60 else 0
    level = np.searchsorted(LEVELFROM, d, 'right'); sent = K.less[np.arange(len(d)), level]; pic &= sent > 0
    who = collections.Counter()
    for i in np.flatnonzero(pic):
        for w, n in K.who[i][1].items(): who[w] += n * sent[i] / max(K.tris[i], 1)
    return dict(draws=int(pic.sum()) + FIGURE[1], tris=int(sent[pic].sum()) + FIGURE[0], shadow=int((K.tris * dark).sum()), casters=int(dark.sum()), who=who, rooms=sorted(rooms[z] if z < STREET else 'exterior' for z in seen), mats={K.who[i][0] for i in np.flatnonzero(pic)}, pic=pic, dark=dark)
def places():
    once = {}
    for s in L['steps']:
        if s.get('pos') and s.get('room') in INDEX:
            for name, r, p in [(s['id'], s['room'], s['pos'])] + [(s['id'] + ' ' + q['at'], q['room'], q['pos']) for q in s.get('route', []) if q.get('room') in INDEX and q.get('pos')]: once.setdefault((r, tuple(round(v, 1) for v in p), tuple(sorted(s['closed']))), (name, r, p, frozenset(s['closed'])))
    shut = frozenset(k for k, v in L['doors'].items() if v['kind'] in ('metal', 'wood', 'lift', 'exit'))
    for r in rooms:
        if r != 'bedroom': q = L['rooms'][r]; x0, z0, x1, z1 = q['rect']; once['room ' + r] = ('room ' + r, r, (x0 + (x1 - x0) * .15, q['y'], z0 + (z1 - z0) * .15), shut)
    return [p for p in once.values() if p[1] != 'bedroom']
def shadows(name):
    b = LIGHT['beats'].get(name.split()[0]) if not name.startswith('room ') else None; l = b.get('shadow', []) if b else ['torch']; hand = [x for x in l if x in SPOT]; rest = [x for x in l if x not in SPOT]; n = SHADOWLAMPS - (1 if hand else 0); n = max(0 if TIER == 'PhoneLow' else 1, n); return hand + rest[:n], len(b['lamps']) if b else 1
def total(f): return f['tris'] * 2 + f['shadow'] if PC else f['tris']
def over(f): return max(f['draws'] / LIMIT['Draws'], f['tris'] / LIMIT['Triangles'], f['shadow'] / LIMIT['ShadowTriangles'])
def memory():
    """megabytes of the joined meshes of each room"""
    joined = K.kind < 20; index = 2 if 'Narrow(' in MERGED else 4; bytes_ = K.verts * np.where(K.shadow, DARKBYTES, VERTBYTES) + (K.tris + (np.where(K.shadow | (K.kind >= 12), 0, K.less[:, 1:1 + len(LEVELS)].sum(1)) if LEVELS else 0)) * 3 * index
    return {rooms[r] if r < STREET else 'exterior': float(bytes_[(K.zone == r) & joined].sum()) / 1048576 for r in range(STREET + 1)}
def awake():
    """the rooms that are kept ready around each room, as in Districts.cs"""
    beside = collections.defaultdict(set)
    for a, b, _, _ in PORTALS: beside[a].add(b); beside[b].add(a)
    for l in L['ladders'].values() if isinstance(L['ladders'], dict) else L['ladders']:
        q = [INDEX[l[k]] for k in ('from', 'to', 'a', 'b', 'room', 'up', 'down') if isinstance(l.get(k), str) and l[k] in INDEX]
        for a in q: beside[a].update(x for x in q if x != a)
    out = {}
    for i in range(len(R)):
        near = {k for k in range(len(R)) if R[k].get('district') == R[i].get('district')}; edge = {i}
        for _ in range(2): edge = edge | {x for k in edge for x in beside[k]}
        out[rooms[i]] = {rooms[k] for k in near | edge} | {'exterior'}
    return out
PACKED = 'Reinterpret<' in MERGED; VERTBYTES, DARKBYTES = ((36 if PC else 32), 12) if PACKED else (48, 28)
def main():
    z = memory(); print(f'{TIER}: {int((K.kind < 20).sum())} joined meshes, {K.verts[~K.shadow].sum() / 1e6:.2f} + {K.verts[K.shadow].sum() / 1e6:.2f} million vertices, {K.tris[~K.shadow].sum() / 1e6:.2f} + {K.tris[K.shadow].sum() / 1e6:.2f} million triangles, {sum(z.values()):.0f} MB if every room is awake; {len(single)} things alone'); near = {r: sum(z[x] for x in q) for r, q in awake().items()}; print(f'awake around him at most {max(near.values()):.0f} MB ({max(near, key=near.get)}), in the middle {sorted(near.values())[len(near) // 2]:.0f} MB'); print('heaviest rooms, MB: ' + ', '.join(f'{r} {v:.1f}' for r, v in sorted(z.items(), key=lambda x: -x[1])[:12]))
    if '--memory' in sys.argv: return
    out = []
    for name, r, p, shut in places():
        eye = V3(p) + UP * 1.62; lamps, n = shadows(name); f = max((frame(eye, y, INDEX[r], shut, lamps) | {'yaw': y} for y in range(0, 360, 30)), key=lambda f: (total(f) if PC else over(f))); f.update(name=name, room=r, over=over(f), lampnames=lamps, eye=eye); out.append(f)
    out.sort(key=lambda f: -(total(f) if PC else f['over'])); n = len(out)
    if not PC: print(f'limits of phone low: {LIMIT["Draws"]:.0f} draws, {LIMIT["Triangles"]:.0f} triangles, {LIMIT["ShadowTriangles"]:.0f} of shadows\n{n} places, {sum(f["over"] <= 1 for f in out)} inside all limits ({100 * sum(f["over"] <= 1 for f in out) / n:.0f} %), the worst {out[0]["over"]:.2f} times over; 9 of 10 below {out[n // 10]["over"]:.2f}, half below {out[n // 2]["over"]:.2f}')
    else: t = [total(f) for f in out]; print(f'{n} places; together: worst {t[0] / 1000:.0f}k, middle {t[n // 2] / 1000:.0f}k, {sum(x < 2e6 for x in t)} under two million')
    print('\nplace                                room              times  draws  picture  shadows (meshes)  together  looks to  lamps with shadow; heaviest')
    for f in out if '--all' in sys.argv else out[:20]: print(f'{f["name"][:36]:36} {f["room"]:17}{f["over"]:6.2f}{f["draws"]:7}{f["tris"] / 1000:8.0f}k{f["shadow"] / 1000:8.0f}k{f["casters"]:6}{total(f) / 1000:12.0f}k{f["yaw"]:8}   {" ".join(f["lampnames"]) or "-"}; ' + ', '.join(f'{w} {k / 1000:.0f}k' for w, k in f['who'].most_common(4)))
    if not PC:
        for k, u in (('draws', 'Draws'), ('tris', 'Triangles'), ('shadow', 'ShadowTriangles')): print(f'over the limit of {u}: {sum(f[k] > LIMIT[u] for f in out)} places')
    else:
        for name, at, to, r in (('street_day', (-21.5, 1.62, -8.3), (-5, -2.2), 'concourse_g'),): f = frame(at, math.degrees(math.atan2(to[0] - at[0], to[1] - at[2])), room_at(at), frozenset(L['steps'][0]['closed']), ['sun_doors', 'moon_roof']); print(f'{name}: {f["draws"]} draws, picture {f["tris"] / 1000:.0f}k, shadows {f["shadow"] / 1000:.0f}k, together {total(f) / 1000:.0f}k; rooms {f["rooms"]}')
    return out
if __name__ == '__main__': main()
