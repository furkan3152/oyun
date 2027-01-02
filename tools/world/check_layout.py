#!/usr/bin/env python3
"""Proves the plan of layout_next.py: python3 check_layout.py [layout.json] [--plans folder] [--quick]

Works on the finished JSON alone: walls, doors, blocks, holes, stairs, furniture (props with the colliders of the catalogue),
furniture baked into finished rooms (game/Assets/Art/Env/manifest.json, except zones listed under `rebuild`).
A body of 0.4 m radius is flooded over a 0.1 m grid through all storeys at once; stairs, lift and ladders are links.
Ends with exit code 1 when a rule is broken. Reads files, writes nothing except the plans asked for with --plans."""
import collections, heapq, json, math, os, sys
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..')
DEF = os.path.join(ROOT, 'game', 'Assets', 'StreamingAssets', 'layout.json')
CAT = os.path.join(ROOT, 'game', 'Assets', 'Art', 'Props', 'catalog.json'); ENV = os.path.join(ROOT, 'game', 'Assets', 'Art', 'Env', 'manifest.json')
CELL = .1; X0, Z0, X1, Z1 = -38., -54., 83., 39.; NX, NZ = round((X1 - X0) / CELL), round((Z1 - Z0) / CELL); N = NX * NZ
WALK, STEP, HEAD, CROUCH = 2.6, .3, 1.7, 1.0
BODY = .4; CHASE = .7

def near(b, x, z):
    """distance from points to the footprint of a box (cx, cz, half w, half d, y0, y1, yaw or 'cyl', name)"""
    if b[6] == 'cyl': return np.maximum(0, np.hypot(x - b[0], z - b[1]) - b[2])
    a = math.radians(b[6]); dx, dz = x - b[0], z - b[1]; u = dx * math.cos(a) - dz * math.sin(a); v = -dx * math.sin(a) - dz * math.cos(a)
    return np.hypot(np.maximum(0, np.abs(u) - b[2]), np.maximum(0, np.abs(v) - b[3]))
def corners(b):
    if b[6] == 'cyl': return [(b[0] + b[2] * math.cos(i * math.pi / 8), b[1] + b[2] * math.sin(i * math.pi / 8)) for i in range(16)]
    a = math.radians(b[6]); c, s = math.cos(a), math.sin(a); return [(b[0] + u * b[2] * c - v * b[3] * s, b[1] - u * b[2] * s - v * b[3] * c) for u, v in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
def depth(p, q):
    """how deep two footprints overlap, 0 when apart"""
    P, Q = corners(p), corners(q); best = 9.
    for R in (P, Q):
        for i in range(len(R)):
            ax, az = R[i][1] - R[i - 1][1], R[i - 1][0] - R[i][0]; l = math.hypot(ax, az) or 1; ax /= l; az /= l
            a = [x * ax + z * az for x, z in P]; b = [x * ax + z * az for x, z in Q]; best = min(best, max(a) - min(b), max(b) - min(a))
            if best <= 0: return 0
    return best
def at(p, lx, lz): a = math.radians(p['yaw']); return p['pos'][0] + lx * math.cos(a) - lz * math.sin(a), p['pos'][2] - lx * math.sin(a) - lz * math.cos(a)

class Geo:
    def __init__(g, d):
        g.d = d; g.st = list(d['storeys']); g.i = {s: k for k, s in enumerate(g.st)}; g.cat = json.load(open(CAT))['types']; z = json.load(open(ENV))['zones']
        g.env = {k: v.get('cols', []) for k, v in z.items() if k in d['rooms'] and k not in d.get('rebuild', [])}; g._fix = {}; g._r = {}
        g.props = collections.defaultdict(list)
        for p in d['props']: g.props[g.storey(p['pos'][1])].append(p)
        xs = X0 + (np.arange(NX) + .5) * CELL; zs = Z0 + (np.arange(NZ) + .5) * CELL; g.xs, g.zs = xs, zs
        g.floor = {s: np.zeros((NZ, NX), bool) for s in g.st}
        for n, r in d['rooms'].items():
            if r['storey'] != 'C' or 'walkways' not in d: g._fill(g.floor[r['storey']], r['rect'], True)
        for w in d.get('walkways', []): g._fill(g.floor['C'], w['rect'], True)
        for h in d['holes']:
            if h['kind'] not in ('glass_floor', 'open_ceiling'): g._fill(g.floor[h['storey']], h['rect'], False)
    def storey(g, y): return min((s for s in g.st if y >= g.d['storeys'][s]['y'] - .6), key=lambda s: y - g.d['storeys'][s]['y'])
    def _fill(g, m, r, v): m[int(round((r[1] - Z0) / CELL)):int(round((r[3] - Z0) / CELL)), int(round((r[0] - X0) / CELL)):int(round((r[2] - X0) / CELL))] = v
    def parts(g, p):
        """solid parts of a prop over the floor of its storey"""
        base = p['pos'][1] - g.d['storeys'][g.storey(p['pos'][1])]['y']; w, h, l = p['size']
        c = p.get('parts') or (g.cat.get(p['type']) or {}).get('colliders') or [[0, h / 2, 0, w, h, l]]
        return [(*at(p, b[0], b[2]), b[3] / 2, b[5] / 2, base + b[1] - b[4] / 2, base + b[1] + b[4] / 2, p['yaw'], p['id']) for b in c]
    def shell(g, st):
        """walls, glass, blocks, columns, stairs, furniture baked into rooms"""
        if st in g._fix: return g._fix[st]
        d = g.d; Y = d['storeys'][st]['y']; t = d['wall_thickness'] / 2; o = []; F = lambda x0, z0, x1, z1, y0, y1, n: o.append(((x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2, (z1 - z0) / 2, y0, y1, 0, n))
        for w in d['walls']:
            if w['storey'] == st: F(*((w['a'], w['c'] - t, w['b'], w['c'] + t) if w['axis'] == 'x' else (w['c'] - t, w['a'], w['c'] + t, w['b'])), w['y0'] - Y, w['y1'] - Y, 'wall ' + str(w.get('of', '')))
        for n, w in d['windows'].items():
            if w['storey'] == st: a, b, c, e = w['rect']; F(a - (t if a == c else 0), b - (t if b == e else 0), c + (t if a == c else 0), e + (t if b == e else 0), w['y0'] - Y, w['y1'] - Y, n)
        env = g.env.get('concourse_' + st.lower())
        for n, b in d['blocks'].items():
            if b['storey'] == st and not (env and n.startswith(('island_w', 'lift'))): F(*b['rect'], 0, 4, n)
        for c in d['columns']:
            if c['storey'] == st and not (env and abs(c['pos'][0]) < 15 and abs(c['pos'][2]) < 10): q = c['r']; F(c['pos'][0] - q, c['pos'][2] - q, c['pos'][0] + q, c['pos'][2] + q, 0, 4, 'column')
        for n, r in d['ramps'].items():
            if min(r['y0'], r['y1']) <= Y + .1 and max(r['y0'], r['y1']) > Y + .1: F(*r['rect'], 0, 2, n)
        for z, cs in g.env.items():
            if d['rooms'][z]['storey'] == st:
                for c in cs: a, b = c['min'], c['max']; o.append(((a[0] + b[0]) / 2, (a[2] + b[2]) / 2, (b[0] - a[0]) / 2, (b[2] - a[2]) / 2, a[1] - Y, b[1] - Y, 'cyl' if c['kind'] == 'cyl' else 0, 'built into ' + z))
        for p in d.get('fixed_parts', []):
            if d['rooms'][p['room']]['storey'] == st: F(*p['rect'], 0, p['h'], 'built into ' + p['room'])
        for r, cuts in d.get('env_cuts', {}).items():      # finished furniture that art will shorten
            if d['rooms'][r]['storey'] != st: continue
            for x0, z0, x1, z1 in cuts:
                n_ = []
                for b in o:
                    if b[7] != 'built into ' + r or b[6] == 'cyl' or b[0] - b[2] >= x1 or b[0] + b[2] <= x0 or b[1] - b[3] >= z1 or b[1] + b[3] <= z0: n_.append(b); continue
                    if b[2] > b[3]: parts = [(b[0] - b[2], x0, b[1] - b[3], b[1] + b[3]), (x1, b[0] + b[2], b[1] - b[3], b[1] + b[3])]
                    else: parts = [(b[0] - b[2], b[0] + b[2], b[1] - b[3], z0), (b[0] - b[2], b[0] + b[2], z1, b[1] + b[3])]
                    n_ += [((u + v) / 2, (w + y) / 2, (v - u) / 2, (y - w) / 2, *b[4:]) for u, v, w, y in parts if v - u > .05 and y - w > .05]
                o[:] = n_
        g._fix[st] = o; return o
    def door(g, n):
        x = g.d['doors'][n]; t = g.d['wall_thickness'] / 2; h = x['w'] / 2; p = x['pos']; r = (h, t) if x['axis'] == 'x' else (t, h); return (p[0], p[2], r[0], r[1], 0, x['h'], 0, n)
    def stamp(g, m, b, r, v=True):
        e = math.hypot(b[2], b[3] if b[6] != 'cyl' else 0) + r + CELL; i0, i1 = max(0, int((b[0] - e - X0) / CELL)), min(NX, int((b[0] + e - X0) / CELL) + 1); k0, k1 = max(0, int((b[1] - e - Z0) / CELL)), min(NZ, int((b[1] + e - Z0) / CELL) + 1)
        if i1 <= i0 or k1 <= k0: return
        x, z = np.meshgrid(g.xs[i0:i1], g.zs[k0:k1]); m[k0:k1, i0:i1] |= near(b, x, z) < r
    def free(g, st, r, crouch=False, props=True):
        """cells where the middle of a body of radius r may stand, all doors open"""
        k = (st, r, crouch, props)
        if k in g._r: return g._r[k]
        bad = np.zeros((NZ, NX), bool); top = .95 if crouch else HEAD
        for b in g.shell(st) + ([q for p in g.props[st] if p['solid'] and not p['dynamic'] and 'door' not in p.get('extra', {}) for q in g.parts(p)] if props else []):
            if b[4] < top and b[5] > STEP: g.stamp(bad, b, r)
        f = g.floor[st]; e = int(round(r / CELL)) if st in ('C',) else 0
        out = f & ~bad
        if st == 'C':      # hold the body on the grating: the middle keeps a hand's width from its edge
            e = max(1, int(round(min(r, .3) / CELL))); g_ = out.copy()
            for q in range(1, e + 1): g_ &= np.roll(f, q, 0) & np.roll(f, -q, 0) & np.roll(f, q, 1) & np.roll(f, -q, 1)
            out = g_
        g._r[k] = out; return out
    def space(g, r=BODY, closed=(), crouch=True, props=True, only=None):
        """one flat array over all storeys: True where the body fits. closed: doors that are solid"""
        a = np.concatenate([g.free(s, r, crouch, props).ravel() for s in g.st])
        for n in set(closed) | {n for n, x in g.d['doors'].items() if x.get('exterior')}:
            if n in g.d['doors']: s = g.d['doors'][n]['storey']; m = np.zeros((NZ, NX), bool); g.stamp(m, g.door(n), r); a[g.i[s] * N:(g.i[s] + 1) * N] &= ~m.ravel()
        return a
    def cell(g, st, x, z): return g.i[st] * N + int((z - Z0) / CELL) * NX + int((x - X0) / CELL)
    def where(g, c): s, r = divmod(int(c), N); k, i = divmod(r, NX); return g.st[s], X0 + (i + .5) * CELL, Z0 + (k + .5) * CELL
    def snap(g, a, st, x, z, far=.6):
        """nearest free cell to a point"""
        c = g.cell(st, x, z)
        if a[c]: return c
        n = int(far / CELL); k, i = divmod(c - g.i[st] * N, NX); ks, is_ = np.mgrid[max(0, k - n):min(NZ, k + n + 1), max(0, i - n):min(NX, i + n + 1)]; q = g.i[st] * N + ks * NX + is_; ok = a[q]
        if not ok.any(): return None
        dd = np.hypot(ks - k, is_ - i); dd[~ok] = 1e9; j = np.unravel_index(dd.argmin(), dd.shape); return int(q[j]) if dd[j] <= n + .5 else None
    def links(g, closed=(), off=()):
        out = collections.defaultdict(list)
        for n, l in g.d['links'].items():
            if n in off or any(q in closed for q in l.get('doors', ())): continue
            out[n] = l
        return out
    def flood(g, a, start, links, stop=None, dist=False, down=()):
        """cells reached from start cells; with dist: way in tenths of a cell unit (10 straight, 14 diagonal)"""
        ends = {}
        for n, l in links.items():
            p, q = (g.snap(a, e['storey'], e['pos'][0], e['pos'][2], 1.3) for e in (l['a'], l['b']))
            if p is None or q is None: continue
            c = l['seconds'] * WALK / CELL * 10
            if n not in down: ends.setdefault(q, []).append((p, c))
            ends.setdefault(p, []).append((q, c))
        keys = np.array(sorted(ends), int) if ends else np.zeros(0, int); start = np.atleast_1d(np.array([s for s in np.atleast_1d(start) if s is not None], int))
        if not dist:
            seen = np.zeros(len(a), bool); lab = np.zeros(len(a), np.int32); f = start[a[start]]; seen[f] = True; off = np.array([1, -1, NX, -NX])
            while len(f):
                hit = keys[np.isin(keys, f)] if len(keys) else keys; n = (f[:, None] + off).ravel(); n = n[(n >= 0) & (n < len(a))]; n = n[a[n] & ~seen[n]]; lab[n] = np.arange(len(n)); n = n[lab[n] == np.arange(len(n))]; seen[n] = True
                ex = [q for h in hit for q, _ in ends[h] if not seen[q]]
                if ex: ex = np.unique(ex); seen[ex] = True; n = np.concatenate([n, ex])
                f = n
            return seen
        D = np.full(len(a), 1 << 30, np.int64); D[start] = 0; B = {0: [start]}; off = ((np.array([1, -1, NX, -NX]), 10), (np.array([NX + 1, NX - 1, -NX + 1, -NX - 1]), 14)); done = np.zeros(len(a), bool); heap = [0]; import heapq
        stop = None if stop is None else set(np.atleast_1d(stop).tolist())
        while heap:
            d = heapq.heappop(heap); f = np.unique(np.concatenate(B.pop(d))); f = f[(D[f] == d) & ~done[f]]
            if not len(f): continue
            done[f] = True
            if stop is not None and any(done[s] for s in stop): break
            def push(n, v):
                if v not in B: B[v] = []; heapq.heappush(heap, v)
                B[v].append(n)
            for o, c in off:
                n = (f[:, None] + o).ravel(); n = n[(n >= 0) & (n < len(a))]; n = n[a[n]]; n = n[D[n] > d + c]
                if len(n): D[n] = d + c; push(n, d + c)
            for h in (keys[np.isin(keys, f)] if len(keys) else ()):
                for q, c in ends[int(h)]:
                    v = d + int(c)
                    if D[q] > v: D[q] = v; push(np.array([q]), v)
        return D
    def seconds(g, d): return d / 10 * CELL / WALK
    def room(g, st, x, z, small=True, pad=0.):
        c = [(((r['rect'][2] - r['rect'][0]) * (r['rect'][3] - r['rect'][1])), n) for n, r in g.d['rooms'].items() if r['storey'] == st and r['rect'][0] - pad <= x <= r['rect'][2] + pad and r['rect'][1] - pad <= z <= r['rect'][3] + pad]
        return min(c)[1] if c else None

ENTER_FREE = {'stall': .8, 'curtain': 1.2, 'locker': 1.2, 'booth': 1.2, 'deaf': 1.2}      # kinds with a leaf or a curtain: free floor in front of them
INSIDE = {'bench_w', 'bench_e', 'photo_booth_inside', 'cinema_seat', 'pedestal_8', 'studio_pedestal', 'scooter_start', 'security_locker', 'peeky_statue', 'play_stage', 'fitting_2', 'info_desk', 'generator_panel', 'security_monitors', 'play_ballpit', 'boiler_valve_c', 'toys_castle', 'section_switches', 'console_fuse', 'home_14', 'restroom_stall', 'food_kitchen'}
STAGED = {'peeky_statue', 'studio_window', 'studio_pedestal', 'pose_studio'}      # the story puts people there
SIZES = {'wood': ((.9, 2.4), (2.1, 2.8)), 'metal': ((.9, 2.4), (2.1, 2.8)), 'glass': ((1.6, 5.0), (2.1, 3.0)), 'shutter': ((2.2, 5.0), (2.6, 3.2)), 'lift': ((1.0, 1.6), (2.1, 2.4)), 'exit': ((1.6, 2.0), (2.1, 2.4)), 'open': ((1.0, 22.0), (2.1, 3.6))}
def near_field(a, nx, c, far):
    """way over free cells from c, tenths of a cell, no farther than `far`: small windows, for hiding places"""
    D = np.full(len(a), 1 << 30, np.int32); D[c] = 0; B = {0: [np.array([c])]}; heap = [0]; done = np.zeros(len(a), bool); off = ((np.array([1, -1, nx, -nx]), 10), (np.array([nx + 1, nx - 1, -nx + 1, -nx - 1]), 14))
    while heap:
        v = heapq.heappop(heap)
        if v > far: break
        f = np.unique(np.concatenate(B.pop(v))); f = f[(D[f] == v) & ~done[f]]; done[f] = True
        for o, w in off:
            n = (f[:, None] + o).ravel(); n = n[(n >= 0) & (n < len(a))]; n = n[a[n]]; n = n[D[n] > v + w]
            if len(n):
                D[n] = v + w
                if v + w not in B: B[v + w] = []; heapq.heappush(heap, v + w)
                B[v + w].append(n)
    return D
def in_hunt(g, s):
    """hiding places, cover and (Level P) pillars inside the rooms of a hunt: [(id, place)]"""
    d = g.d; rooms = d['rooms']; block = set(s['hunt']); every = {**d['hide'], **{n: dict(d['anchors'][n], quality='poor', family='cover') for n in d['cover']}}
    pl = [(n, p) for n, p in every.items() if p.get('zone') in block or any(p['storey'] == rooms[b]['storey'] and rooms[b]['rect'][0] <= p['pos'][0] <= rooms[b]['rect'][2] and rooms[b]['rect'][1] <= p['pos'][2] <= rooms[b]['rect'][3] for b in block)]
    return pl, [(f'pillar {i}', dict(storey=c['storey'], pos=[c['pos'][0], 0, c['pos'][2] + .75], quality='poor', family='cover')) for i, c in enumerate(d['columns']) if c['storey'] == 'B' and c['pos'][0] > 37 and 'car_park' in block]
def shares(g, s, a, f):
    """share of a hunted floor (points every 2 m) with one place within 8 m, two within 8 m, a good one within 14 m, two within 14 m of way; and the points without any. a: free floor of a body 0.3 m, f: floor one can reach"""
    d = g.d; rooms = d['rooms']; pl = sum(in_hunt(g, s), []); pts = []
    for b in s['hunt']:
        r = rooms[b]; pts += [g.cell(r['storey'], x, z) for x in np.arange(r['rect'][0] + 1, r['rect'][2], 2.) for z in np.arange(r['rect'][1] + 1, r['rect'][3], 2.) if f[g.cell(r['storey'], x, z)] and g.room(r['storey'], x, z) == b]
    pts = np.array(sorted(set(pts))); one = np.zeros(len(pts), int); two = one.copy(); good = np.zeros(len(pts), bool); lim = 10 / CELL; R_ = int(15 / CELL)
    for n, p in pl:
        c = g.snap(f, p['storey'], p['pos'][0], p['pos'][2], 1.25)      # from the floor he can walk on: a carton is hollow, and nobody walks to it from its own inside
        if c is None: continue
        o = g.i[p['storey']] * N; k, i = divmod(c - o, NX); k0, k1, i0, i1 = max(0, k - R_), min(NZ, k + R_), max(0, i - R_), min(NX, i + R_); w = a[o:o + N].reshape(NZ, NX)[k0:k1, i0:i1].copy(); w[[0, -1]] = False; w[:, [0, -1]] = False
        D = near_field(w.ravel(), i1 - i0, (k - k0) * (i1 - i0) + i - i0, 14 * lim + 1); q = pts - o; pk, pi = np.divmod(q, NX); ok = (q >= 0) & (q < N) & (pk >= k0) & (pk < k1) & (pi >= i0) & (pi < i1); v = np.full(len(pts), 1 << 30); v[ok] = D[(pk[ok] - k0) * (i1 - i0) + pi[ok] - i0]
        one += v <= 8 * lim; two += v <= 14 * lim; good |= (v <= 14 * lim) & (p.get('quality') == 'good')
    return ((one >= 1).mean(), (one >= 2).mean(), good.mean(), (two >= 2).mean()), [g.where(c) for c in pts[one == 0]], [g.where(c) for c in pts[one < 2]], len(pl)

class Report:
    def __init__(r): r.bad = []; r.n = 0
    def head(r, t): print(f'\n== {t}')
    def ok(r, cond, msg):
        r.n += 1
        if not cond: r.bad.append(msg); print('  WRONG', msg)
        return cond

def graph(g):
    """rooms and what joins them: [(id, a, b)]"""
    d = g.d; e = []
    for n, x in d['doors'].items():
        p = x['pos']; q = .5; a, b = ((p[0], p[2] - q), (p[0], p[2] + q)) if x['axis'] == 'x' else ((p[0] - q, p[2]), (p[0] + q, p[2])); a, b = g.room(x['storey'], *a), g.room(x['storey'], *b)
        if x['kind'] == 'lift': a, b = [r if r and not (r == 'plant') else r for r in (a, b)]; e.append((n, a if a else b, 'LIFT') if x['storey'] != 'B' else (n, a if n == 'd_lift_b' else b, 'LIFT')); continue
        e.append((n, a, b))
    e += [(f'open {a}/{b}', a, b) for a, b in d['open']]
    e += [(n, g.room(l['a']['storey'], l['a']['pos'][0], l['a']['pos'][2]), g.room(l['b']['storey'], l['b']['pos'][0], l['b']['pos'][2])) for n, l in d['links'].items() if l['kind'] != 'lift']
    return e
def reach(e, start, ban=()):
    adj = collections.defaultdict(list)
    for n, a, b in e:
        if a and b and n not in ban: adj[a].append(b); adj[b].append(a)
    seen = {start}; st = [start]
    while st:
        for b in adj[st.pop()]:
            if b not in seen: seen.add(b); st.append(b)
    return seen

# ---- the night as a machine: any order the building allows, plus losing things on purpose (from the proof of 14-night-map.md)
F0 = dict(floor='main', H='hook', D='dock', A=0, B=0, C=0, tv=0, fuel=0, gen=0, up=0, fusePulled=0, A2=0, dream=0, text=0, c30=0, fell=0, pl=0, done=0, cf='in', mouse='shop', doll=0, torch='desk')
def acts(s):
    go = lambda **k: {**s, **k}
    if s['floor'] == 'main':
        if s['H'] == 'hook': yield go(H='bag')
        if s['H'] == 'bag': yield go(H='hook')                    # he puts it back
        if s['mouse'] == 'shop': yield go(mouse='bag')
        if s['mouse'] == 'bag': yield go(mouse='shop')
        if s['torch'] == 'desk': yield go(torch='bag')
        if s['torch'] == 'bag': yield go(torch='desk')
        if s['cf'] == 'in' and not s['gen']: yield go(cf='out')
        if s['cf'] == 'out': yield go(cf='in')
        if not s['doll']: yield go(doll=1)
        if not s['A'] and not s['fusePulled']: yield go(A=1)
        if s['A'] and not s['B']: yield go(B=1)
        if s['B'] and not s['C']: yield go(C=1)
        if s['A'] and not s['tv']: yield go(tv=1)
        if s['D'] in ('dock', 'door') and not s['fuel']: yield go(D='bag')
        if s['D'] == 'bag': yield go(D='door'); yield go(D='empty', fuel=1)
        if s['A'] and s['B'] and s['C'] and s['fuel'] and not s['gen']: yield go(gen=1)
        if s['gen'] and not s['up'] and s['cf'] == 'in': yield go(up=1)
        if s['up'] and not s['fusePulled']: yield go(fusePulled=1, A=0, A2=0)
        if s['fusePulled'] and not s['A']: yield go(A=1, A2=1)
        if s['A2'] and not s['dream']: yield go(dream=1, H='hook')
        if s['gen']: yield go(floor='top')
        if s['text'] and s['H'] == 'bag' and not s['c30']: yield go(c30=1)
        if s['c30'] and not s['fell']: yield go(fell=1)
        if s['fell'] and not s['pl']: yield go(pl=1)
        if s['pl'] and s['H'] == 'bag': yield go(done=1)
    else:
        yield go(floor='main')
        if s['dream'] and not s['text']: yield go(text=1)
def night():
    K = list(F0); st = tuple(F0.values()); seen = {st}; q = collections.deque([st]); back = collections.defaultdict(list); goal = []
    while q:
        t = q.popleft(); s = dict(zip(K, t))
        if s['done']: goal.append(t); continue
        for u in acts(s):
            w = tuple(u[k] for k in K); back[w].append(t)
            if w not in seen: seen.add(w); q.append(w)
    ok = set(goal); todo = list(goal)
    while todo:
        for p in back[todo.pop()]:
            if p not in ok: ok.add(p); todo.append(p)
    return len(seen), len(seen - ok)

def check(d, quick=False):
    g = Geo(d); R = Report(); rooms, doors = d['rooms'], d['doors']; ar = lambda r: (r['rect'][2] - r['rect'][0]) * (r['rect'][3] - r['rect'][1]); shut = [n for n, r in rooms.items() if r['night'] == 'shut']
    out = [n for n, r in rooms.items() if r.get('outdoor')]; everyplace = {**d['hide'], **{n: d['anchors'][n] for n in d['cover']}}

    R.head('size'); indoor = sum(ar(r) for n, r in rooms.items() if not r.get('inside') and n not in out and r['storey'] != 'C'); atrium = sum((h['rect'][2] - h['rect'][0]) * (h['rect'][3] - h['rect'][1]) for h in d['holes'] if h['kind'] in ('atrium', 'stairs')); plant = ar(rooms['plant'])
    print(f"  {len(rooms)} rooms, {len(rooms) - len(shut)} can be entered, {len(shut)} shut; indoor floor {indoor + plant - atrium:.0f} m2 without holes ({indoor + plant:.0f} with), walkways {g.floor['C'].sum() * CELL * CELL - plant:.0f} m2 of grating; {len(doors)} doors; {len(d['hide'])} hiding places + {len(d['cover'])} cover")

    R.head('rooms and doors')
    L = [(n, r) for n, r in rooms.items() if not r.get('inside')]
    for i, (n, a) in enumerate(L):
        for m, b in L[i + 1:]:
            if a['storey'] == b['storey']:
                w = min(a['rect'][2], b['rect'][2]) - max(a['rect'][0], b['rect'][0]); h = min(a['rect'][3], b['rect'][3]) - max(a['rect'][1], b['rect'][1]); R.ok(w <= .01 or h <= .01, f'{n} and {m} overlap')
    for n, r in rooms.items():
        if r.get('inside'): p = rooms[r['inside']]['rect']; q = r['rect']; R.ok(q[0] >= p[0] and q[1] >= p[1] and q[2] <= p[2] and q[3] <= p[3], f'{n} sticks out of {r["inside"]}')
    e = graph(g)
    for n, a, b in e:
        if n in doors:
            x = doors[n]; q = SIZES[x['kind']]; R.ok(q[0][0] <= x['w'] <= q[0][1] and q[1][0] <= x['h'] <= q[1][1], f"{n}: {x['w']} x {x['h']} is no size for {x['kind']}")
            if not x.get('exterior') and x['kind'] != 'lift': R.ok(a and b and (a != b or any('what' in w and w['storey'] == x['storey'] and w['axis'] == x['axis'] and abs(w['c'] - x['pos'][2 if x['axis'] == 'x' else 0]) < .01 for w in d['walls'])), f'{n} opens into nothing ({a}, {b})')
            if b != 'LIFT': R.ok(not ({a, b} & set(shut)), f'{n} leads into a shut room')
            h = x['w'] / 2; p = x['pos']; cl = [w for w in d['walls'] if w['storey'] == x['storey'] and w['axis'] == x['axis'] and abs(w['c'] - (p[2] if x['axis'] == 'x' else p[0])) < .01]; u = p[0] if x['axis'] == 'x' else p[2]
            R.ok(any(abs(w['b'] - (u - h)) < .02 and 'of' not in w for w in cl) and any(abs(w['a'] - (u + h)) < .02 and 'of' not in w for w in cl) or x['w'] > 7 or x['kind'] == 'lift', f'{n} does not stand between two pieces of wall')
    for n, x in doors.items():      # nothing in the way of a door, both sides
        if x.get('hidden') or x['kind'] == 'lift' and x['storey'] == 'C': continue
        p = x['pos']; w = x['w'] / 2 - .06; t = .12
        for side in (-1, 1):
            q = (p[0], p[2] + side * (t + .47)) if x['axis'] == 'x' else (p[0] + side * (t + .47), p[2])
            if not g.room(x['storey'], *q): continue
            zone = (*q, w if x['axis'] == 'x' else .45, .45 if x['axis'] == 'x' else w, 0, x['h'], 0, n)
            for b in g.shell(x['storey']) + [c for pr in g.props[x['storey']] if pr['solid'] and not pr['dynamic'] for c in g.parts(pr)]:
                if b[4] < 1.9 and b[5] > .12 and abs(b[0] - q[0]) < 14 and depth(zone, b) > .03 and not (b[7] in d['ramps']): R.ok(False, f'{b[7]} stands in front of {n} ({x["storey"]} {p[0]}, {p[2]}), {depth(zone, b):.2f} m')
    for n, r in d['ramps'].items():
        run = r['rect'][2] - r['rect'][0] if r['axis'] == 'x' else r['rect'][3] - r['rect'][1]; w = r['rect'][3] - r['rect'][1] if r['axis'] == 'x' else r['rect'][2] - r['rect'][0]; s = math.degrees(math.atan2(5, run)); k = 28; R.ok(s <= 33 and w >= 1.2, f'{n}: slope {s:.0f} degrees, {w:.2f} m wide'); print(f"  {n}: {s:.0f} degrees, {w:.2f} m wide, {k} steps of {5000 / k:.0f} mm")

    R.head('furniture')
    for st in g.st:
        S = [(p, b) for p in g.props[st] if p['solid'] and not p['dynamic'] and 'door' not in p['extra'] for b in g.parts(p)]; W = [b for b in g.shell(st)]
        new = [(p, b) for p, b in S if p.get('new') or 'moved_from' in p]
        for p, b in new:
            for w in W:
                if w[4] < b[5] - .05 and w[5] > b[4] + .05 and abs(w[0] - b[0]) < w[2] + 4 and abs(w[1] - b[1]) < w[3] + 4 and depth(b, w) > .05: R.ok(False, f'{p["id"]} is {depth(b, w):.2f} m inside {w[7]} at {st} {b[0]:.1f}, {b[1]:.1f}')
            for q, c in S:
                if q['id'] != p['id'] and (p['id'] < q['id'] or not q.get('new')) and c[4] < b[5] - .05 and c[5] > b[4] + .05 and abs(c[0] - b[0]) < 5 and abs(c[1] - b[1]) < 5 and depth(b, c) > .06: R.ok(False, f'{p["id"]} and {q["id"]} overlap {depth(b, c):.2f} m at {st} {b[0]:.1f}, {b[1]:.1f}')

    for p in d['props']:      # what hangs on a wall must not hang on glass or in a doorway
        if not d['new_types'].get(p['type'], {}).get('wall'): continue
        x, y, z = p['pos']; st = next(k for k in sorted(d['storeys'], key=lambda k: -d['storeys'][k]['y']) if d['storeys'][k]['y'] <= y + .05); y -= d['storeys'][st]['y']
        for n, w in d['windows'].items():
            if d['windows'][n].get('storey', st) != st: continue
            q = w['rect']; c0, c1 = max(q[0], min(x, q[2])), max(q[1], min(z, q[3])); R.ok(math.hypot(c0 - x, c1 - z) > .28 or y > w['y1'] - d['storeys'][st]['y'] or y + p['size'][1] < w['y0'] - d['storeys'][st]['y'] or abs(w['y0'] - d['storeys'][st]['y']) > 4, f"{p['id']} hangs on window {n}")
    R.head('step by step: what can be reached, what cannot'); cache = {}; phases = []
    def world(closed, folded, r=BODY):
        k = (tuple(sorted(closed)), tuple(folded), r)
        if k not in cache:
            a = g.space(r, closed); L_ = g.links(closed, ()); s = g.snap(a, 'G', 0, 4.5, 1.); cache[k] = (a, g.flood(a, s, L_, down=folded), L_)
        return cache[k]
    def seen(a, f, st, x, z, far):
        c = g.cell(st, x, z)
        if f[c]: return 0.
        n = int(far / CELL); k, i = divmod(c - g.i[st] * N, NX); ks, is_ = np.mgrid[max(0, k - n):min(NZ, k + n + 1), max(0, i - n):min(NX, i + n + 1)]; q = f[g.i[st] * N + ks * NX + is_]; dd = np.hypot(ks - k, is_ - i) * CELL; dd[~q] = 9; return dd.min()
    for s in d['steps']:
        if not s['pos']: continue
        a, f, L_ = world(s['closed'], s['folded']); top = s['minute'] >= next(q['minute'] for q in d['steps'] if q['id'] == 'c3.08')
        R.ok(seen(a, f, s['storey'], s['pos'][0], s['pos'][2], .8) < 9, f"{s['id']} {s['title']}: its place {s['storey']} {s['pos'][0]}, {s['pos'][2]} cannot be reached")
        f3 = world(s['closed'], s['folded'], .3)[1] if s['hide'] else None
        for h in s['hide']: p = everyplace[h]; R.ok(seen(a, f3 if p.get('family') == 'row' else f, p['storey'], p['pos'][0], p['pos'][2], 1.25) < 9, f"{s['id']}: {h} cannot be reached")
        for i in s['items']: p = d['items'][i]; R.ok(seen(a, f, p['storey'], p['pos'][0], p['pos'][2], 1.1) < 9, f"{s['id']}: {i} cannot be reached")
        k = (tuple(s['closed']), tuple(s['folded']))
        if k in phases: continue
        phases.append(k); share = {}
        for n, r in rooms.items():
            if any(q.get('inside') == n for q in rooms.values()) and n != 'bellamys': pass
            x0, z0, x1, z1 = r['rect']; m = np.zeros((NZ, NX), bool); g._fill(m, (x0 + .4, z0 + .4, x1 - .4, z1 - .4), True)
            for q in rooms.values():
                if q.get('inside') == n: g._fill(m, q['rect'], False)
            o = g.i[r['storey']] * N; got = int(f[o:o + N].reshape(NZ, NX)[m].sum()); share[n] = got
            if n in shut: R.ok(got == 0, f"{s['id']}: {n} is shut and can be reached")
            elif r['storey'] in 'CR' and not top and s['minute'] > 22: R.ok(got == 0, f"{s['id']}: {n} is reached before the lift runs")
            elif not (r['storey'] in 'CR') and not (n == 'trailer' and 'd_dock' in s['closed']) and s['minute'] >= 22: R.ok(got > 0, f"{s['id']}: {n} cannot be reached")
        print(f"  from {s['id']:8s} {len(s['closed']):2d} doors shut, {sum(v > 0 for v in share.values())} rooms open, {f.sum() * CELL * CELL:.0f} m2 to stand on; not open: {', '.join(n for n, v in share.items() if not v and n not in shut)}")
    last = d['steps'][-1]; a, f, L_ = world(d['steps'][-3]['closed'], []); full = f
    slim = world(d['steps'][-3]['closed'], [], .3)[1]; tight = []
    for n, p in {**d['anchors'], **d['pose']}.items():
        if n in STAGED: continue
        lim = 1.25 if n in INSIDE or n in d['pose'] or p.get('cover') else .5
        if seen(a, f, p['storey'], p['pos'][0], p['pos'][2], lim) < 9: R.n += 1
        elif R.ok(seen(a, slim, p['storey'], p['pos'][0], p['pos'][2], lim) < 9, f"anchor {n} ({p['storey']} {p['pos'][0]}, {p['pos'][2]}) cannot be stood on"): tight.append(n)
    print('  reached only sideways (less than 0.8 m wide):', ', '.join(tight) or 'none')

    R.head('hiding places'); short = []
    for n, p in d['hide'].items():
        q = min(seen(slim, slim, p['storey'], p['pos'][0], p['pos'][2], .5), 9) if p['family'] == 'row' else seen(a, f, p['storey'], p['pos'][0], p['pos'][2], 1.25); R.ok(q < 9, f"{n} ({p['storey']} {p['pos'][0]}, {p['pos'][2]}) cannot be entered")
        if p['family'] in ENTER_FREE:      # free floor where the leaf opens
            best = max(sum(bool(a[g.cell(p['storey'], p['pos'][0] + math.sin(y) * k * .1, p['pos'][2] + math.cos(y) * k * .1)]) for k in range(4, 25)) * .1 + .4 for y in (math.radians(p['yaw'] + o) for o in (0, 90, 180, 270))); short += [f'{n} {best:.1f}'] if best < 1.6 else []; R.ok(best >= ENTER_FREE[p['family']], f"{n}: only {best:.1f} m free in front")
    print('  less than 1.6 m free in front:', ', '.join(short) or 'none')
    for n, p in d['hide'].items():      # a hiding place is a thing, not a point
        st = p['storey']; x, z = p['pos'][0], p['pos'][2]; own = [pr for pr in g.props[st] if pr['extra'].get('hide') == n]
        m_ = 0 if own and min(math.hypot(q['pos'][0] - x, q['pos'][2] - z) for q in own) < 1.3 else min((float(near(b, x, z)) for b in g.shell(st) + [c for pr in g.props[st] if pr['solid'] and pr['size'][1] > .4 for c in g.parts(pr)] if 'wall' not in b[7]), default=9); R.ok(m_ < .75 or p['family'] in ('curtain', 'ballpit'), f'{n}: nothing to hide in within {m_:.1f} m')
    for n, p in d['anchors'].items():
        if not p.get('cover'): continue
        st = p['storey']; x, z = p['pos'][0], p['pos'][2]; q = [float(near(b, x, z)) for b in g.shell(st) if b[4] <= .1 and b[5] >= .5] + [float(near(c, x, z)) for pr in g.props[st] if pr['solid'] and pr['size'][1] >= .5 for c in g.parts(pr)]; m_ = min(q)
        R.ok(.24 < m_ < 1., f'cover {n}: ' + ('stands inside something' if m_ <= .24 else f'nothing to crouch behind within {m_:.1f} m'))
    kinds = collections.Counter(p['family'] for p in d['hide'].values()); print('  by family:', dict(kinds), '+ cover', len(d['cover']))

    R.head('rooms with a hunt: ways out; hiding places in walking distance of every point of the floor (8 m = 1.7 s at a run, 14 m = 3 s)')
    e2 = [q for q in e if q[0] not in ('d_chapel_n',)]
    for s in d['steps']:
        if not s['hunt']: continue
        a, f, L_ = world(s['closed'], s['folded']); block = set(s['hunt']); ways = [n for n, p, q in e2 if ((p in block) != (q in block)) and n not in s['closed'] and not n.startswith('esc') and p and q]
        ways += [n for n, l in L_.items() if (g.room(l['a']['storey'], l['a']['pos'][0], l['a']['pos'][2]) in block) != (g.room(l['b']['storey'], l['b']['pos'][0], l['b']['pos'][2]) in block) and n not in ways and l['kind'] != 'ladder']
        pl = [(n, p) for n, p in everyplace.items() if p['zone'] in block or any(p['storey'] == rooms[b]['storey'] and rooms[b]['rect'][0] <= p['pos'][0] <= rooms[b]['rect'][2] and rooms[b]['rect'][1] <= p['pos'][2] <= rooms[b]['rect'][3] for b in block)]
        for b in block:
            w = [n for n, p, q in e2 if b in (p, q) and n not in s['closed']]; hid = [n for n, p in pl if rooms[b]['rect'][0] <= p['pos'][0] <= rooms[b]['rect'][2] and rooms[b]['rect'][1] <= p['pos'][2] <= rooms[b]['rect'][3] and p['storey'] == rooms[b]['storey']]
            R.ok(len(set(w)) >= 2 or (w and hid), f"{s['id']}: {b} has {len(w)} ways out and {len(hid)} places")
        if quick or s['id'] == 'c5.02': continue      # in the last chase hiding means staying (14, 7)
        a3, f3, _ = world(s['closed'], s['folded'], .3); (s1, s2, s3, s4), far, _, count = shares(g, s, a3, f)
        print(f"  {s['id']:8s} {'+'.join(sorted(block))[:44]:44s} {len(set(ways))} ways out, {count:2d} places; one within 8 m {s1:4.0%}, two {s2:4.0%}, good within 14 m {s3:4.0%}, two within 14 m {s4:4.0%}")
        R.ok(len(set(ways)) >= 2, f"{s['id']}: only {ways} lead out of the hunt"); R.ok(s1 >= .9, f"{s['id']}: one place within 8 m on {s1:.0%} of the floor"); R.ok(s4 >= .95, f"{s['id']}: two places within 14 m on {s4:.0%} of the floor"); print('           nothing within 8 m around', ', '.join(f'{x:.0f} {z:.0f}' for _, x, z in far[::max(1, len(far) // 6)])) if s1 < .97 else None; s['cover_share'] = [round(float(q), 2) for q in (s1, s2, s3, s4)]

    R.head(f'where one runs: {2 * CHASE:.1f} m wide all the way')
    for s in d['steps']:
        if not s['chase']: continue
        a, f, L_ = world(s['closed'], s['folded'], CHASE); total = 0; prev = None; jump = False
        for w in s['chase']:
            if isinstance(w, str): l = d['links'][w]; total += l['seconds'] * WALK; prev = None; continue
            c = g.snap(a, w['storey'], w['pos'][0], w['pos'][2], .7)
            if not R.ok(c is not None, f"{s['id']}: no room to run at {w['storey']} {w['pos'][0]}, {w['pos'][2]}"): prev = None; continue
            if prev is not None: D = g.flood(a, prev, {}, stop=c, dist=True); v = int(D[c]); R.ok(v < 1 << 29, f"{s['id']}: narrower than {2 * CHASE:.1f} m before {w['storey']} {w['pos'][0]}, {w['pos'][2]}"); total += v * CELL / 10 if v < 1 << 29 else 0
            prev = c
        print(f"  {s['id']:8s} {total:.0f} m, {total / 4.6:.0f} s at a run")
    a, f, L_ = world([], [], CHASE)
    for n, st, p, q in (('svc_g_n', 'G', (-17.8, -25.4), (29.8, -25.4)), ('svc_f_n', 'F', (-24.8, -25.4), (29.8, -25.4)), ('ew_rear', 'G', (32.4, -17.4), (79.8, -17.2)), ('svc_b_n', 'B', (-29.8, -25.4), (9.8, -25.4)), ('home main aisle', 'F', (-29.8, -40), (7.8, -40)), ('ew_street', 'G', (32, 0), (74, 0))):
        c0, c1 = g.snap(a, st, *p, .8), g.snap(a, st, *q, .8); R.ok(c0 is not None and c1 is not None and g.flood(a, c0, {})[c1], f'{n} is narrower than 1.4 m somewhere')

    R.head('from beat to beat (times and events: walk_night.py)'); prev = None; ways_ = 0
    for s in d['steps']:
        if not s['pos']: continue
        if prev and s['minute'] >= 22 and not quick:
            a, f, L_ = world(s['closed'], s['folded']); c0, c1 = (g.snap(a, q['storey'], q['pos'][0], q['pos'][2], .8) for q in (prev, s)); ways_ += 1
            if c0 is not None and c1 is not None: R.ok(g.flood(a, c0, L_, down=s['folded'])[c1], f"{prev['id']} to {s['id']}: no way")
        prev = s
    print(f'  {ways_} ways, all open')

    R.head('nobody can be stuck'); door_ids = [n for n, _, _ in e2 if not n.startswith('open')]; allr = {n for n in rooms if n not in shut}; base = reach(e, 'concourse_g'); R.ok(not allr - base, f'never reached: {allr - base}')
    need = dict(panel_A='bellamys', panel_B='arcade', panel_C='cinema', engine='generator', can='loading', cart='studio_1996', tape='archive', console='security', desk='concourse_g', doors='entrance', roof='roof', chapel='chapel', cameras='volthouse')
    for n in door_ids:
        miss = [k for k, v in need.items() if v not in reach(e, 'concourse_g', {n})]
        if miss: print(f'  without {n}: {", ".join(miss)}'); R.ok(n in ('d_entrance', 'd_security', 'ladder_roof'), f'{n} is the only way to {miss}')
    a_, b_ = night(); print(f'  {a_} states of the night, {b_} without a way to the end'); R.ok(b_ == 0, 'the night can be lost')

    R.head('safety'); S = d['safety']; a = g.space(.35, d.get('not_escape', ['d_lift_g', 'd_lift_f', 'd_lift_b', 'd_lift_b_e', 'd_lift_m', 'd_dock', 'd_closet_14', 'd_chapel_n'])); stairs_by_day = [('B', -30.4, 0), ('F', -30.4, 8.5), ('B', 76, -11.75)]; esc = {n: l for n, l in g.links().items() if l['kind'] in ('stairs', 'ladder')}
    D = g.flood(a, [g.snap(a, 'G', 0, 23.2, 1.), g.snap(a, 'F', 33.2, 17, 1.)], esc, dist=True); m = lambda st, x, z, far=.8: (lambda c: None if c is None else int(D[c]) / 100)(g.snap(a, st, x, z, far))
    for q in S['exit_signs']:
        x, z = q['pos'][0], q['pos'][2]; v0 = m(q['storey'], x, z, 1.3); v1 = m(q['storey'], x + q['to'][0] * 2.2, z + q['to'][1] * 2.2, .8); k = q.get('door')
        if k in ('d_main', 'd_exit') or q.get('day'): continue
        R.ok(v0 is not None and v1 is not None and v1 < v0 + .3, f"{q['id']} at {q['storey']} {x}, {z} points away from the exit ({v0}, {v1})")
    hung = [(q['id'], q['storey'], q['pos'][0], q['pos'][2], q['yaw']) for k in ('call_points', 'hose_reels', 'evac_plans', 'extinguishers') for q in S[k]]
    for i, (n, st, x, z, yaw) in enumerate(hung):
        for m2, st2, x2, z2, yaw2 in hung[:i]: R.ok(st != st2 or abs(yaw - yaw2) > 1 or math.hypot(x - x2, z - z2) > .3, f'{n} hangs on {m2}')
        for m2, f in {**d['fronts'], **d['sealed_exits']}.items():
            if f['storey'] == st and m2 != 'front_hoarding': w = f['w'] / 2 + .15; al = abs(f['yaw']) != 90; u, v = (x - f['pos'][0], z - f['pos'][2]) if al else (z - f['pos'][2], x - f['pos'][0]); R.ok(abs(u) > w or abs(v) > .4, f'{n} hangs on {m2} ({st} {x}, {z})')
        for m2, f in d['windows'].items():
            if f['storey'] == st: a_, b_, c_, e_ = f['rect']; R.ok(not (a_ - .3 < x < c_ + .3 and b_ - .3 < z < e_ + .3) or f['y0'] - d['storeys'][st]['y'] > 1.6, f'{n} hangs on glass {m2} ({st} {x}, {z})')
    fl = np.flatnonzero(full & (D < 1 << 29)); R.ok(len(S['exit_signs']) > 60, 'too few exit signs')
    day = g.flood(a, [g.snap(a, 'G', 0, 23.2, 1.), g.snap(a, 'F', 33.2, 17, 1.)] + [g.snap(a, x['storey'], x['pos'][0] - .6 * math.sin(math.radians(x['yaw'])) * (1 if abs(x['yaw']) == 90 else 0), x['pos'][2] - (.6 if x['yaw'] == 0 else 0), 1.) for x in d['sealed_exits'].values()] + [g.snap(a, *q, 1.) for q in stairs_by_day], esc, dist=True)
    pub = {1: 'Ground street', 2: 'Ground shops', 4: 'Upper street', 5: 'Home'}
    for st in 'GFB':
        for dis in sorted({r['district'] for r in rooms.values() if r['storey'] == st}):
            v = [(int(day[c]) / 100, int(D[c]) / 100, n, g.where(c)) for n, r in rooms.items() if r['storey'] == st and r['district'] == dis and n not in shut for c in [g.snap(a, st, x, z, .5) for x in np.arange(r['rect'][0] + 1, r['rect'][2], 2.) for z in np.arange(r['rect'][1] + 1, r['rect'][3], 2.)] if c is not None and D[c] < 1 << 29]
            if v: t1, t2 = max(q[0] for q in v), max(q[1] for q in v); print(f"  longest way to an exit or an enclosed stair, {d['districts'][str(dis)] if str(dis) in d['districts'] else d['districts'][dis]} ({st}): {t1:.0f} m by day, {t2:.0f} m at night when only front doors and fire stair are left"); lim = 76 if st == 'B' else 61; R.ok(t1 <= lim, f'district {dis} ({st}): {t1:.0f} m to an exit by day, limit {lim} m (US practice with sprinklers: 200 ft in a mall, 250 ft in stores, stock and plant); {max(v)[2:]}')
    for name, lim in (('extinguishers', 25), ('hose_reels', 30), ('call_points', 45)):
        c = [g.snap(a, q['storey'], q['pos'][0] - .5 * math.sin(math.radians(q['yaw'])) * (1 if q['yaw'] in (90, -90) else 0), q['pos'][2] + (-.5 if q['yaw'] == 0 else .5 if abs(q['yaw']) == 180 else 0), .8) for q in S[name]]; lost = [q['id'] for q, w in zip(S[name], c) if w is None]
        R.ok(not lost, f'{name} behind something: {lost}'); E = g.flood(a, [q for q in c if q is not None], esc, dist=True); mask = full.copy(); mask[g.i['C'] * N:] = False; far = np.flatnonzero(mask & (E > lim * 100)); far = [q for q in far if E[q] < 1 << 29]
        w = collections.Counter(g.room(*g.where(q)) for q in far[::50]); print(f'  {name}: {len(S[name])}, farther than {lim} m from one: {len(far) * CELL * CELL:.0f} m2 {dict(w)}'); R.ok(len(far) * CELL * CELL < 60, f'{name} do not cover {dict(w)}')
    for n, c in d['cameras'].items(): R.ok(c['room'], f'{n} hangs outside the building'); R.ok(not (c['room'] or '').startswith('wc'), f'{n} looks into a toilet')
    print(f"\n{R.n} things checked, {len(R.bad)} wrong"); return R
# ==================================================================== PLANS
TINT = {1: '#dbe7f3', 2: '#f7e3cf', 3: '#e6e3dc', 4: '#dcebdd', 5: '#f3dfe3', 6: '#dfe0ea', 7: '#efe2f2', 8: '#efe6c8', 9: '#d5ecec', 10: '#e3e5e6', 11: '#ece7f5'}
def draw(d, folder):
    """one furnished plan and one safety plan for every storey"""
    from PIL import Image, ImageDraw, ImageFont
    os.makedirs(folder, exist_ok=True); g = Geo(d); K = 44; F = '/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'; fonts = {}
    def font(px, bold=False): return fonts.setdefault((px, bold), ImageFont.truetype(F % ('-Bold' if bold else ''), px))
    names = {'B': 'Basement (-5.0 m)', 'G': 'Ground floor (0.0 m)', 'F': 'Upper floor (+5.0 m)', 'C': 'Above the ceiling (+10.0 m)', 'R': 'Roof (+13.0 m)'}
    for st in g.st:
        Y = d['storeys'][st]['y']; rs = {n: r for n, r in d['rooms'].items() if r['storey'] == st}; b = [min(r['rect'][0] for r in rs.values()) - 2, min(r['rect'][1] for r in rs.values()) - 5, max(r['rect'][2] for r in rs.values()) + 2, max(r['rect'][3] for r in rs.values()) + 7]
        ex = {n: [max(e['rect'][0], b[0] + 1), max(e['rect'][1], b[1] - 17 if n == 'under_home' else b[1] + 4), min(e['rect'][2], b[2] - 1), min(e['rect'][3], b[3] - 1)] for n, e in d.get('exterior', {}).items() if e['storey'] == st}; b[1] = min([b[1]] + [e[1] - 4 for e in ex.values()]); b[3] += 5
        P = lambda x, z: ((x - b[0]) * K, (z - b[1]) * K); shut = {n for n, r in rs.items() if r['night'] == 'shut'}
        for sheet in ('plan', 'safety') if st != 'R' else ('plan',):
            im = Image.new('RGB', (int((b[2] - b[0]) * K), int((b[3] - b[1]) * K)), 'white'); q = ImageDraw.Draw(im); busy = []
            R4 = lambda r: (*P(r[0], r[1]), *P(r[2], r[3]))
            def text(x, z, s, px=22, col='#222222', bold=False, halo='white', move=True, anchor='mm'):
                px_, pz_ = P(x, z); fnt = font(px, bold); best = None
                for dx, dz in ((0, 0), (0, 1), (0, -1), (0, 2), (0, -2), (1, 0), (-1, 0), (1, 1), (-1, -1), (1, -1), (-1, 1), (0, 3), (0, -3), (2, 0), (-2, 0), (2, 1), (-2, -1), (0, 4), (0, -4)) if move else ((0, 0),):
                    x0, y0, x1, y1 = q.multiline_textbbox((px_ + dx * px * 1.4, pz_ + dz * px * .9), s, font=fnt, anchor=anchor, align='center'); hit = sum(max(0, min(x1, e[2]) - max(x0, e[0])) * max(0, min(y1, e[3]) - max(y0, e[1])) for e in busy)
                    if best is None or hit < best[0] - 1: best = (hit, dx, dz, (x0, y0, x1, y1))
                    if hit == 0: break
                busy.append(best[3]); q.multiline_text((px_ + best[1] * px * 1.4, pz_ + best[2] * px * .9), s, font=fnt, fill=col, anchor=anchor, align='center', stroke_width=4 if halo else 0, stroke_fill=halo)
            def poly(x, z, w, l, yaw, **k): a = math.radians(yaw); c, s = math.cos(a), math.sin(a); q.polygon([P(x + u * c - v * s, z - u * s - v * c) for u, v in ((-w, -l), (w, -l), (w, l), (-w, l))], **k)
            for n, e in ex.items():
                q.rectangle(R4(e), fill='#f1f1ee'); x0, y0, x1, y1 = R4(e)
                for k in range(int(x0), int(x1), 40): [q.line((k, y, k + 22, y), fill='#8c8c80', width=3) for y in (y0, y1)]
                for k in range(int(y0), int(y1), 40): [q.line((x, k, x, k + 22), fill='#8c8c80', width=3) for x in (x0, x1)]
            for n, r in sorted(rs.items(), key=lambda kv: -(kv[1]['rect'][2] - kv[1]['rect'][0]) * (kv[1]['rect'][3] - kv[1]['rect'][1])):
                q.rectangle(R4(r['rect']), fill='#c9c9c9' if n in shut else TINT[r['district']] if not (st == 'C' and d.get('walkways') and n != 'plant') else '#f6f5f9')
                if n in shut:
                    x0, y0, x1, y1 = R4(r['rect'])
                    for k in range(int(x0 - (y1 - y0)), int(x1), 26): q.line((max(k, x0), y0 + max(0, x0 - k), min(k + (y1 - y0), x1), y0 + min(y1 - y0, x1 - k)), fill='#aaaaaa', width=2)
            if st == 'C':
                for w in d['walkways']: q.rectangle(R4(w['rect']), fill='#cfc6e6', outline='#8a7fb0', width=2)
            for h in d['holes']:
                if h['storey'] == st and h['kind'] != 'stairs': x0, y0, x1, y1 = R4(h['rect']); q.rectangle((x0, y0, x1, y1), fill='#f4fbff' if h['kind'] != 'open_ceiling' else None, outline='#5f8fb0', width=3); (h['kind'] == 'atrium') and [q.line(l, fill='#b9d3e2', width=2) for l in ((x0, y0, x1, y1), (x0, y1, x1, y0))]
            for n, r in d['ramps'].items():
                lo, hi = min(r['y0'], r['y1']), max(r['y0'], r['y1'])
                if not (abs(lo - Y) < .1 or abs(hi - Y) < .1): continue
                x0, z0, x1, z1 = r['rect']; ax = r['axis']; esc = r['style'] == 'escalator'; below = abs(hi - Y) < .1
                hole = next((h['rect'] for h in d['holes'] if h['storey'] == st and h['rect'][0] <= x0 + .1 and h['rect'][2] >= x1 - .2 and h['rect'][1] < z1 and h['rect'][3] > z0), None) if below else None
                if hole: x0, z0, x1, z1 = max(x0, hole[0]), max(z0, hole[1]), min(x1, hole[2]), min(z1, hole[3])
                k0, k1 = (x0, x1) if ax == 'x' else (z0, z1); q.rectangle((*P(x0, z0), *P(x1, z1)), fill='#ffffff', outline='#333333', width=3); m = int((k1 - k0) / .3)
                for i in range(1, m): c = k0 + (k1 - k0) * i / m; q.line((*P(c, z0), *P(c, z1)) if ax == 'x' else (*P(x0, c), *P(x1, c)), fill='#999999', width=2)
                going = ('down' not in n) if esc else not below; up = (r['y1'] > r['y0']) == going; a, e = ((k0 + .6, k1 - .6) if up else (k1 - .6, k0 + .6)); mid = (z0 + z1) / 2 if ax == 'x' else (x0 + x1) / 2; A_, E_ = (P(a, mid), P(e, mid)) if ax == 'x' else (P(mid, a), P(mid, e)); q.line((*A_, *E_), fill='#c02020', width=4); s_ = 1 if e > a else -1
                q.polygon([E_, (E_[0] - s_ * 22, E_[1] - 11), (E_[0] - s_ * 22, E_[1] + 11)] if ax == 'x' else [E_, (E_[0] - 11, E_[1] - s_ * 22), (E_[0] + 11, E_[1] - s_ * 22)], fill='#c02020'); text((x0 + x1) / 2, (z0 + z1) / 2, 'UP' if going else 'DOWN', 20, '#c02020', True)
            for n, a in d.get('areas', {}).items():
                if d['rooms'][a['room']]['storey'] == st: q.rectangle(R4(a['rect']), outline='#c59aa4', width=1)
            for n, bl in d['blocks'].items():
                if bl['storey'] == st: q.rectangle(R4(bl['rect']), fill='#8f8f8f', outline='#333333', width=2)
            for bay in d.get('bays', []) if st == 'B' else []: q.rectangle(R4(bay['rect']), outline='#3b6fb5' if bay['wide'] else '#ffffff', width=5)
            for p in g.props[st]:
                if p['size'][0] * p['size'][2] < .02: continue
                flat = p['pos'][1] - Y > 1.9; col = '#ffffff' if p['solid'] else None
                if sheet == 'plan' or p['solid']: poly(p['pos'][0], p['pos'][2], p['size'][0] / 2, p['size'][2] / 2, p['yaw'], fill=col if sheet == 'plan' else None, outline=('#b8b8b8' if flat else '#5b5b5b') if sheet == 'plan' else '#cfcfcf', width=2)
            for w in g.shell(st):
                if w[7].startswith('built'):
                    if w[6] == 'cyl': q.ellipse((*P(w[0] - w[2], w[1] - w[3]), *P(w[0] + w[2], w[1] + w[3])), fill='#d9d4cb', outline='#5b5b5b', width=2)
                    else: q.rectangle((*P(w[0] - w[2], w[1] - w[3]), *P(w[0] + w[2], w[1] + w[3])), fill='#d9d4cb', outline='#5b5b5b', width=2)
            for w in d['walls']:
                if w['storey'] != st or w['y0'] > Y + 1.5: continue
                h = w.get('t', d['wall_thickness']) / 2; low = w['y1'] < Y + 3; r = (w['a'], w['c'] - h, w['b'], w['c'] + h) if w['axis'] == 'x' else (w['c'] - h, w['a'], w['c'] + h, w['b']); q.rectangle(R4(r), fill='#8c5a66' if low and w.get('what') == 'set' else '#1b1b1b')
            for n, w in d['windows'].items():
                if w['storey'] == st: x0, z0, x1, z1 = w['rect']; h = .09; q.rectangle(R4((x0 - h * (x0 == x1), z0 - h * (z0 == z1), x1 + h * (x0 == x1), z1 + h * (z0 == z1))), fill='#7fc4e8')
            for c in d['columns']:
                if c['storey'] == st: q.ellipse((*P(c['pos'][0] - c['r'], c['pos'][2] - c['r']), *P(c['pos'][0] + c['r'], c['pos'][2] + c['r'])), fill='#1b1b1b')
            first = next(s['closed'] for s in d['steps'] if s['id'] == 'c2.01')
            for n, x in d['doors'].items():
                if x['storey'] != st: continue
                cx, cz = x['pos'][0], x['pos'][2]; w = x['w'] / 2; h = .12; al = x['axis'] == 'x'; ni = x.get('night'); col = '#d62323' if n in first else '#1f9d3a' if ni is None else '#d62323' if ni['gap'] < .06 else '#ee8a00' if ni['gap'] < 2 else '#1f9d3a'
                q.rectangle(R4((cx - w, cz - h, cx + w, cz + h) if al else (cx - h, cz - w, cx + h, cz + w)), fill='#ffffff')
                if x['kind'] in ('shutter', 'lift', 'glass') or (x['kind'] == 'open' and n not in first) or x['w'] > 2.6:
                    for o in ((-.05, .05) if x['kind'] != 'open' else ()): q.line((*P(cx - w, cz + o), *P(cx + w, cz + o)) if al else (*P(cx + o, cz - w), *P(cx + o, cz + w)), fill=col, width=4)
                else:
                    into = .12 if n not in d.get('swing', {}) else -.12
                    for lx, s_, L in ([(-w, 1, 2 * w)] if x['w'] < 1.3 else [(-w, 1, w), (w, -1, w)]):
                        if al: a0, b0 = P(cx + lx, cz), P(cx + lx, cz + L)
                        else: a0, b0 = P(cx, cz + lx), P(cx + L, cz + lx)
                        q.line((*a0, *b0), fill=col, width=4); bx = (a0[0] - L * K, a0[1] - L * K, a0[0] + L * K, a0[1] + L * K)
                        q.arc(bx, *((0, 90) if s_ > 0 else (90, 180)) if al else ((0, 90) if s_ > 0 else (270, 360)), fill=col, width=2)
                if sheet == 'plan' and x['w'] < 5.5: text(cx, cz, n[2:], 15, '#7a7a7a', move=False) if False else None
            for n, f in {**d.get('fronts', {}), **d.get('sealed_exits', {})}.items():
                if f['storey'] == st: cx, cz = f['pos'][0], f['pos'][2]; w = f['w'] / 2; al = abs(f['yaw']) != 90; q.rectangle(R4((cx - w, cz - .16, cx + w, cz + .16) if al else (cx - .16, cz - w, cx + .16, cz + w)), fill='#7b1fa2' if n in d['sealed_exits'] else '#777777')
            for n, l in d['links'].items():
                for e in ('a', 'b'):
                    if l['kind'] == 'ladder' and l[e]['storey'] == st: x, z = l[e]['pos'][0], l[e]['pos'][2]; q.rectangle((*P(x - .3, z - .3), *P(x + .3, z + .3)), fill='#ffe14d', outline='#333333', width=3); text(x, z, 'ladder', 16, '#6a5400', True)
            for n, e in ex.items(): text((e[0] + e[2]) / 2, (e[1] + e[3]) / 2, d['exterior'][n]['note'].replace(', ', ',\n'), 24, '#6d6d60')
            if sheet == 'plan':
                for n, r in rs.items():
                    if r['style'] == 'roof' and st != 'R': continue
                    if n in ('home_floor', 'home_beds'): text((r['rect'][0] + r['rect'][2]) / 2 - (3 if n == 'home_floor' else 0), -40, f"{r['name']}   {r['unit']}   {(r['rect'][2] - r['rect'][0]) * (r['rect'][3] - r['rect'][1]):.0f} m2", 22 if n == 'home_floor' else 17, bold=True, move=False); continue
                    x0, z0, x1, z1 = r['rect']; kids = [k['rect'] for m, k in rs.items() if m != n and k['rect'][0] >= x0 and k['rect'][1] >= z0 and k['rect'][2] <= x1 and k['rect'][3] <= z1]; A_ = (x1 - x0) * (z1 - z0) - sum((k[2] - k[0]) * (k[3] - k[1]) for k in kids); z1 = min([k[1] for k in kids if k[1] > z0] + [z1]) if kids and len(kids) > 2 else z1; wide = (x1 - x0) > 5 or (z1 - z0) < 3; nm = r['name'] if (x1 - x0) * 1.9 > len(r['name']) * .5 or not wide else r['name'].replace(' ', '\n', 1)
                    text((x0 + x1) / 2, (z0 + z1) / 2 if A_ > 40 else z0 + (z1 - z0) * .3, nm + (f"\n{r['unit']}" if r['unit'] else '') + (f'\n{A_:.0f} m2' if A_ > 15 else ''), 34 if A_ > 300 else 26 if A_ > 60 else 18, '#222222' if n not in shut else '#555555', True)
                for n, a in d.get('areas', {}).items():
                    if d['rooms'][a['room']]['storey'] == st and n[5:].isdigit(): text((a['rect'][0] + a['rect'][2]) / 2, a['rect'][1] + .75, n[5:] + ' ' + a['name'], 17, '#9a3c52', True)
                for n, p in list(d['hide'].items()) + [(n, d['anchors'][n]) for n in d['cover']]:
                    if p['storey'] != st: continue
                    x, y = P(p['pos'][0], p['pos'][2]); cov = n in d['cover']; col = '#ff9d00' if cov or p['quality'] == 'poor' else '#16a34a'; r = 13
                    q.ellipse((x - r, y - r, x + r, y + r), fill=None if cov else col, outline=col if cov else '#083d1b' if col == '#16a34a' else '#6b3f00', width=5 if cov else 3); text(p['pos'][0], p['pos'][2] + .55, n[5:], 16, '#a85b00' if cov or p['quality'] == 'poor' else '#0c7a34', True)
                seen_ = collections.Counter()
                for s in d['steps']:
                    if s.get('storey') != st or not s.get('pos'): continue
                    k = (round(s['pos'][0], 0), round(s['pos'][2], 0)); seen_[k] += 1; x, y = P(s['pos'][0], s['pos'][2]); r = 15; q.polygon([(x, y - r), (x + r, y), (x, y + r), (x - r, y)], fill='#1d4ed8', outline='#0b1f63'); text(s['pos'][0] + .8, s['pos'][2] - .35 - .4 * (seen_[k] - 1), s['id'][1:], 18, '#1d4ed8', True)
                for n, it in d['items'].items():
                    if it['storey'] == st: x, y = P(it['pos'][0], it['pos'][2]); q.rectangle((x - 9, y - 9, x + 9, y + 9), fill='#e11d74', outline='#5c0a2e'); text(it['pos'][0], it['pos'][2] - .4, n, 15, '#b01059')
            else:
                S = d['safety']
                for n, r in rs.items(): x0, z0, x1, z1 = r['rect']; text((x0 + x1) / 2, (z0 + z1) / 2, r['name'] if (x1 - x0) > 4 else r['name'].replace(' ', '\n'), 20 if (x1 - x0) * (z1 - z0) > 60 else 15, '#8a8a8a')
                for e in S['exit_signs']:
                    if e['storey'] != st: continue
                    x, y = P(e['pos'][0], e['pos'][2]); r = 14; q.rectangle((x - r, y - r, x + r, y + r), fill='#0a8f3c', outline='#04401a', width=2); tx, tz = e['to']; L = 40; ex, ey = x + tx * L, y + tz * L; q.line((x, y, ex, ey), fill='#0a8f3c', width=6); q.polygon([(ex + tx * 14, ey + tz * 14), (ex - tz * 11, ey + tx * 11), (ex + tz * 11, ey - tx * 11)], fill='#0a8f3c')
                for k, col, sh in (('call_points', '#d62323', 'sq'), ('hose_reels', '#d62323', 'ring'), ('extinguishers', '#d62323', 'tri'), ('evac_plans', '#1d4ed8', 'sq')):
                    for e in S[k]:
                        if e['storey'] != st: continue
                        x, y = P(e['pos'][0], e['pos'][2]); r = 12
                        if sh == 'sq': q.rectangle((x - r, y - r, x + r, y + r), fill=col, outline='#000000', width=2)
                        elif sh == 'ring': q.ellipse((x - 15, y - 15, x + 15, y + 15), fill='#ffffff', outline=col, width=7)
                        else: q.polygon([(x, y - 15), (x + 14, y + 11), (x - 14, y + 11)], fill=col, outline='#000000')
                for n, c in d['cameras'].items():
                    if c['storey'] != st: continue
                    x, y = P(c['pos'][0], c['pos'][2]); a = math.degrees(math.atan2(c['look'][2] - c['pos'][2], c['look'][0] - c['pos'][0])); q.pieslice((x - 60, y - 60, x + 60, y + 60), a - 35, a + 35, fill='#ffd76a', outline='#8a6200'); q.ellipse((x - 9, y - 9, x + 9, y + 9), fill='#8a6200'); text(c['pos'][0], c['pos'][2] + .5, n + ' ' + str(c.get('console', '')) + ' ' + str(c.get('state', '')), 16, '#6b4c00', True)
                for e in d['speakers']:
                    if e['storey'] == st: x, y = P(e['pos'][0], e['pos'][2]); q.ellipse((x - 7, y - 7, x + 7, y + 7), outline='#7b1fa2', width=3)
                for e in d['drains']:
                    if e['storey'] == st: x, y = P(e['pos'][0], e['pos'][2]); q.rectangle((x - 7, y - 7, x + 7, y + 7), outline='#0e7490', width=3); q.line((x - 7, y - 7, x + 7, y + 7), fill='#0e7490', width=2)
            # frame: title, north, scale, legend
            W, H = im.size; q.rectangle((0, 0, W - 1, H - 1), outline='#222222', width=4); q.text((40, 24), f"MERRYFIELD MALL  {names[st]}  {'rooms, furniture, night' if sheet == 'plan' else 'safety equipment'}", font=font(54, True), fill='#111111')
            q.polygon([(W - 90, 30), (W - 115, 110), (W - 90, 92), (W - 65, 110)], fill='#111111'); q.text((W - 90, 118), 'N', font=font(40, True), fill='#111111', anchor='mt')
            y = H - 90; [q.rectangle((40 + i * 5 * K, y, 40 + (i + 1) * 5 * K, y + 18), fill='#111111' if i % 2 == 0 else '#ffffff', outline='#111111', width=2) for i in range(4)]; [q.text((40 + i * 5 * K, y + 24), f'{i * 5} m', font=font(26), fill='#111111', anchor='mt') for i in range(5)]
            leg = [('good hiding place', '#16a34a', 'dot'), ('poor hiding place', '#ff9d00', 'dot'), ('cover, nothing to enter', '#ff9d00', 'ring'), ('beat (number of 14)', '#1d4ed8', 'dia'), ('item', '#e11d74', 'sq'), ('door open at night', '#1f9d3a', 'ln'), ('door part open', '#ee8a00', 'ln'), ('door shut at first', '#d62323', 'ln'), ('sealed for good', '#7b1fa2', 'sq'), ('closed unit', '#aaaaaa', 'sq')] if sheet == 'plan' else [('exit sign, way out', '#0a8f3c', 'sq'), ('call point', '#d62323', 'sq'), ('hose reel', '#d62323', 'ring'), ('extinguisher', '#d62323', 'tri'), ('evacuation plan', '#1d4ed8', 'sq'), ('camera', '#8a6200', 'dot'), ('speaker', '#7b1fa2', 'ring'), ('drain', '#0e7490', 'sq')]
            x = 40 + 20 * K + 90; wid = max(1, W - x - 40); col_ = max(1, int(wid // 420))
            for i, (n, c, k) in enumerate(leg):
                lx, ly = x + (i % col_) * 420, H - 170 + (i // col_) * 44 - (44 if (len(leg) - 1) // col_ > 2 else 0); r = 12
                if k == 'dot': q.ellipse((lx - r, ly - r, lx + r, ly + r), fill=c)
                elif k == 'ring': q.ellipse((lx - r, ly - r, lx + r, ly + r), outline=c, width=5)
                elif k == 'dia': q.polygon([(lx, ly - 15), (lx + 15, ly), (lx, ly + 15), (lx - 15, ly)], fill=c)
                elif k == 'tri': q.polygon([(lx, ly - 15), (lx + 14, ly + 11), (lx - 14, ly + 11)], fill=c)
                elif k == 'ln': q.line((lx - 18, ly, lx + 18, ly), fill=c, width=6)
                else: q.rectangle((lx - r, ly - r, lx + r, ly + r), fill=c)
                q.text((lx + 28, ly), n, font=font(28), fill='#111111', anchor='lm')
            im.resize((W // 2, H // 2), Image.LANCZOS).save(os.path.join(folder, f"{sheet}_{st}.png"), optimize=True); print('  drawn', os.path.join(folder, f'{sheet}_{st}.png'), W // 2, H // 2)
if __name__ == '__main__':
    av = [q for q in sys.argv[1:] if not q.startswith('--')]; folder = sys.argv[sys.argv.index('--plans') + 1] if '--plans' in sys.argv else None
    if folder in av: av.remove(folder)
    data = json.load(open(av[0] if av else DEF))
    if folder: draw(data, folder)
    if '--draw' in sys.argv: sys.exit(0)
    r = check(data, '--quick' in sys.argv)
    sys.exit(1 if r.bad else 0)
