#!/usr/bin/env python3
"""Walks the whole night on the plan of layout_next.py, before anybody has to build it.

  python3 walk_night.py [layout.json] [--quick] [--docs] [--write] [--fresh] [--beats c2.05,c4.21]

Three players take the way written in `steps[].route` (places in order, seconds of hands or scene, what for):
  careful   walks, looks round every new or changed room, crouches in half of a hunted room, prefers the good hiding place, steps back from noise
  reckless  runs until the lungs are empty, looks at nothing, takes what is nearest, dies now and then
  lost      goes the tempting side way first, then room after room to the nearest one not seen yet, until he sees the place or the goal repeats itself (4 minutes, 02 section 0.7)
Ways are floods over the free floor (check_layout.Geo): furniture, walls, glass, the doors that are shut in that beat, stairs, lift, ladders.
Speeds, stamina, sight and the boss's pace are read out of the game's own code, so the two cannot drift apart.
Reports: minutes per beat; longest stretch in which nothing new happens; distance to hiding places; hunts; dead ends; rooms nobody enters; how often a place is
seen and in how many states; repeated activities; and every promise of docs/tasarim/13-progression.md with a yes or a no.
--docs   also compares 02-beat-sheet.md, 14-night-map.md and mall-plan.md with the plan: ids, places, order, minutes, goals, distances, counts.
--write  first puts the facts of the plan into the tables between <!-- plan:NAME --> and <!-- /plan --> and into the lines of hiding places; sentences written by people stay.
Ends with exit code 1 when a promise is broken or two files disagree. Without --write it writes nothing but a cache of measured ways in the temp folder. One thread."""
import collections, hashlib, heapq, json, math, os, pickle, re, sys, tempfile
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import check_layout as C
from check_layout import CELL, N, NX, NZ, X0, Z0, Geo
ROOT = os.path.normpath(C.ROOT); CODE = os.path.join(ROOT, 'game', 'Assets', 'OneWatching'); DOC = lambda n: os.path.join(ROOT, 'docs', n)

# ==================================================================== NUMBERS OUT OF THE CODE
def code(path, name):
    """a float constant of the game's code, by name"""
    m = re.search(r'\b' + name + r'\s*=\s*(-?[\d.]+)f?\b', open(os.path.join(CODE, path), encoding='utf-8').read())
    if not m: raise SystemExit(f'{name} is gone from {path}: walk_night.py has to be told its new name')
    return float(m[1])
PC, BODY_, PATH_, CONTR = 'Player/PlayerController.cs', 'Player/Logic/Body.cs', 'Characters/Logic/PathRunner.cs', 'Core/Contracts.cs'
WALK, RUN, CROUCH, RADIUS = code(PC, 'WalkSpeed'), code(PC, 'RunSpeed'), code(PC, 'CrouchSpeed'), code(PC, 'BodyRadius')
RUN_S, REST_S, REST_WAIT, WIND = code(BODY_, 'RunSeconds'), code(BODY_, 'RecoverSeconds'), code(BODY_, 'RecoverDelay'), code(BODY_, 'SecondWind')
BOSS, REACH, SAVOUR, SLOW = code(PATH_, 'BaseSpeed'), code(PATH_, 'CatchReach'), code(PATH_, 'Extra'), code(PATH_, 'Slow')
CORNER, ACCEL, BRAKE = code(PATH_, 'CornerSpeed'), code(PATH_, 'Accel'), code(PATH_, 'Brake')
LEAN, PEEK = code('Characters/Logic/Search.cs', 'LeanIn'), code('Characters/Logic/Search.cs', 'PeekSeconds')
FIGURE = code('Characters/Logic/MannequinBrain.cs', 'Speed')
WINDED = .88                                                            # PlayerController.Move: top speed with empty lungs
LEVEL = dict(viewer=(.90, .72, 6.), creator=(1., .76, 5.), lost=(1.08, .82, 4.2))      # ChaseTuning.ByDifficulty, .Speed (near), Savour.Max
VERSION = 4                                                             # of the hunt below; raise it to throw the cached hunts away
WITNESS, SEEN_FAR = 1.1, 9.                                             # PeekyBrain.Chase: climbing in within 1.1 s of being seen, nearer than 9 m, is no hiding

# what a hiding place costs to get into, seconds (02, 0.17 and 14, 7.2: under and ball pit are slow, a rack is quickest)
ENTER = dict(rack=.5, rail=.9, curtain=1., stall=1.4, under=2., box=1.4, locker=1.2, booth=1.1, row=1.2, ballpit=2., sheet=1.2, deaf=1.8, cover=.3)
# assumptions about people, not measured on anybody: seconds of looking round in a room that is new or changed = a + floor / b, at most c; hands slower or faster; share of a hunted way that is crept
MANNER = dict(careful=dict(look=(8, 12, 45), hands=1.2, creep=.5, wait=1.), reckless=dict(look=(1.5, 200, 5), hands=.85, creep=0, wait=.35), lost=dict(look=(6, 20, 30), hands=1.1, creep=.2, wait=.8))
LIMIT = 25.                                                             # 13, 6: no walk without event, view or thought longer than this
REPEAT = 240.                                                           # 02, 0.7: after four minutes the goal says one more concrete noun

def dial(a, nx, start, ends=None, stop=None):
    """way in tenths of a cell (10 straight, 14 across) over a flat array of free cells"""
    D = np.full(len(a), 1 << 30, np.int32); start = np.atleast_1d(start); D[start] = 0; B = {0: [start]}; heap = [0]; done = np.zeros(len(a), bool); ends = ends or {}; keys = np.array(sorted(ends), int); stop = set(np.atleast_1d(stop).tolist()) if stop is not None else None
    off = ((np.array([1, -1, nx, -nx]), 10), (np.array([nx + 1, nx - 1, -nx + 1, -nx - 1]), 14))
    while heap:
        d = heapq.heappop(heap); f = np.unique(np.concatenate(B.pop(d))); f = f[(D[f] == d) & ~done[f]]
        if not len(f): continue
        done[f] = True
        if stop is not None and stop <= set(f[np.isin(f, list(stop))].tolist()) | {s for s in stop if done[s]}: break
        for o, c in off:
            n = (f[:, None] + o).ravel(); n = n[(n >= 0) & (n < len(a))]; n = n[a[n]]; n = n[D[n] > d + c]
            if len(n):
                D[n] = d + c
                if d + c not in B: B[d + c] = []; heapq.heappush(heap, d + c)
                B[d + c].append(n)
        for h in (keys[np.isin(keys, f)] if len(keys) else ()):
            for q, c in ends[int(h)]:
                v = d + int(c)
                if D[q] > v:
                    D[q] = v
                    if v not in B: B[v] = []; heapq.heappush(heap, v)
                    B[v].append(np.array([q]))
    return D
def back(D, nx, a, goal, ends=None):
    """the way to goal, from its start: list of cells"""
    inv = collections.defaultdict(list)
    for p, l in (ends or {}).items():
        for q, c in l: inv[q].append((p, int(c)))
    c = int(goal); out = [c]
    while D[c] > 0:
        for o, w in ((1, 10), (-1, 10), (nx, 10), (-nx, 10), (nx + 1, 14), (nx - 1, 14), (-nx + 1, 14), (-nx - 1, 14)):
            q = c + o
            if 0 <= q < len(a) and a[q] and D[q] == D[c] - w: c = q; break
        else:
            for p, w in inv.get(c, ()):
                if D[p] == D[c] - w: c = p; break
            else: raise RuntimeError('lost the way back')
        out.append(c)
    return out[::-1]

def run_time(m, start=1.):
    """seconds for m metres by somebody who holds the run key: PlayerLogic.Stamina without panic"""
    t = 0.; v = start; winded = False; rest = 9.; dt = .05
    while m > 0:
        run = not winded and v > 0
        if run: rest = 0; v -= dt / (RUN_S * 1.15); m -= RUN * dt; winded = v <= 0
        else:
            rest += dt; m -= WALK * WINDED * dt
            if rest > REST_WAIT: v = min(1, v + dt / REST_S)
            if winded and v >= WIND: winded = False
        t += dt
    return t

class Night:
    def __init__(w, path, quick=False, fresh=False):
        w.d = d = json.load(open(path)); w.g = g = Geo(d); w.steps = d['steps']; w.by = {s['id']: s for s in w.steps}; w.quick = quick
        w.place = {n: p for k in ('anchors', 'hide', 'pose', 'items') for n, p in d[k].items()}; w.cover = {n: dict(d['anchors'][n], family='cover', quality='poor') for n in d['cover']}; w.hides = {**d['hide'], **w.cover}
        key = hashlib.sha1(json.dumps({k: d[k] for k in ('rooms', 'walls', 'doors', 'windows', 'blocks', 'holes', 'ramps', 'columns', 'props', 'links', 'walkways')}, sort_keys=True).encode() + open(C.__file__, 'rb').read()[:9000]).hexdigest()[:16]
        w.file = os.path.join(tempfile.gettempdir() if not os.path.isdir(os.path.dirname(C.DEF)) else os.path.dirname(C.DEF), f'ways_{key}.pickle'); w.memo = pickle.load(open(w.file, 'rb')) if os.path.exists(w.file) and not fresh else {}; w.dirty = 0; w._space = {}; w._sight = {}; w._rooms = {}
        w.area = {n: (r['rect'][2] - r['rect'][0]) * (r['rect'][3] - r['rect'][1]) for n, r in d['rooms'].items()}
    def save(w):
        if w.dirty: pickle.dump(w.memo, open(w.file + '.new', 'wb')); os.replace(w.file + '.new', w.file); w.dirty = 0
    # ---------------------------------------------------------------- ways
    def ends(w, a, closed, folded, coarse=1):
        out = {}
        for n, l in w.g.links(closed).items():
            p, q = (w.g.snap(a, e['storey'], e['pos'][0], e['pos'][2], 1.3) for e in (l['a'], l['b']))
            if p is None or q is None: continue
            c = l['seconds'] * C.WALK / CELL * 10
            if n not in folded: out.setdefault(q, []).append((p, c))
            out.setdefault(p, []).append((q, c))
        return out
    def space(w, closed, r=.3):
        k = (tuple(sorted(closed)), r)
        if k not in w._space:
            if len(w._space) > 5: w._space.pop(next(iter(w._space)))
            w._space[k] = w.g.space(r, closed)
        return w._space[k]
    def beside(w, D, a, Q, far=1.3):
        n = int(far / CELL); c = w.g.cell(*Q); best = None
        for k in range(-n, n + 1):
            for i in range(-n, n + 1):
                q = c + k * NX + i
                if a[q] and D[q] < 1 << 30 and k * k + i * i <= n * n and (best is None or k * k + i * i < best[0]): best = (k * k + i * i, q)
        return best and best[1]
    def way(w, a_, b_, closed, folded, r=.3):
        """from one place to another: metres on foot, [(link, seconds)], the line itself every half metre"""
        P, Q = ((p['storey'], round(p['pos'][0], 2), round(p['pos'][2], 2)) for p in (a_, b_)); k = (P, Q, tuple(sorted(closed)), tuple(sorted(folded)), r)
        if k in w.memo: return w.memo[k]
        a = w.space(closed, r); s, t = (w.g.snap(a, q[0], q[1], q[2], 1.3) for q in (P, Q)); res = None; E = w.ends(a, closed, folded)
        if s is not None and t is not None:
            D = dial(a, NX, s, E, t)
            if D[t] >= 1 << 30: t = w.beside(D, a, Q)        # a cubicle or a gap too narrow to turn in: the free cell in front of it
            if t is not None:
                cells = back(D, NX, a, t, E); pts = [w.g.where(c) for c in cells]; m = 0.; L = []; line = [(pts[0][0], round(pts[0][1], 1), round(pts[0][2], 1), 0.)]; sec = 0.; last = 0.
                for p, q in zip(pts, pts[1:]):
                    h = math.hypot(p[1] - q[1], p[2] - q[2])
                    if p[0] != q[0] or h > .2:
                        n, l = min(w.d['links'].items(), key=lambda e: min(sum(math.hypot(u['pos'][0] - v[1], u['pos'][2] - v[2]) + 99 * (u['storey'] != v[0]) for u, v in ((e[1][x], p), (e[1][y], q))) for x, y in (('a', 'b'), ('b', 'a')))); L.append((n, l['seconds'])); sec += l['seconds']; line.append((q[0], round(q[1], 1), round(q[2], 1), m / WALK + sec)); last = m
                    else:
                        m += h
                        if m - last >= .5: line.append((q[0], round(q[1], 1), round(q[2], 1), m / WALK + sec)); last = m
                res = (m, L, line)
        w.memo[k] = res; w.dirty += 1
        if w.dirty > 40: w.save()
        return res
    def secs(w, way, who, dark=True, hunted=False):
        m, L, _ = way; lift = sum(s for n, s in L if w.d['links'][n]['kind'] in ('lift', 'ladder')); stair = sum(s for n, s in L) - lift
        if who == 'reckless': return run_time(m) + stair * WALK / RUN * 1.15 + lift
        creep = MANNER[who]['creep'] if hunted else 0; return m * ((1 - creep) / WALK + creep / CROUCH) + stair + lift
    def room(w, st, x, z): k = (st, round(x, 1), round(z, 1)); w._rooms[k] = w._rooms[k] if k in w._rooms else w.g.room(*k); return w._rooms[k]
    # ---------------------------------------------------------------- sight
    def sight(w, st, closed=()):
        """what stops an eye 1.3 m over the floor: walls, tall furniture, shut leaves. Glass and roller grilles do not"""
        shut = tuple(sorted(n for n in closed if w.d['doors'].get(n, {}).get('storey') == st and w.d['doors'][n]['kind'] != 'shutter')); k = (st, shut)
        if k not in w._sight:
            m = np.zeros((NZ, NX), bool)
            for b in w.g.shell(st) + [q for p in w.g.props[st] if p['solid'] for q in w.g.parts(p)] + [w.g.door(n) for n in shut]:
                if b[4] < 1.3 < b[5] and b[7] not in w.d['windows'] and 'hoarding' not in b[7]: w.g.stamp(m, b, .06)
            w._sight[k] = m
        return w._sight[k]
    def sees(w, m, x0, z0, x1, z1):
        n = max(2, int(math.hypot(x1 - x0, z1 - z0) / .08)); u = np.linspace(0, 1, n)[1:-1]; i = ((x0 + (x1 - x0) * u - X0) / CELL).astype(int); k = ((z0 + (z1 - z0) * u - Z0) / CELL).astype(int); return not m[k, i].any()

# ==================================================================== THE THREE PLAYERS
def stop_at(w, r): return dict(storey=r['storey'], pos=r['pos'])
def walk(w):
    """every beat for every player: seconds by kind, rooms entered, the line walked"""
    out = {}; d = w.d; ways = lambda s: (s['closed'], s['folded'])
    for who in ('careful', 'reckless', 'lost'):
        here = None; seen = {}; T = {}; state = 0; deadly = 0; shut = w.steps[3]['closed']
        for s in w.steps:
            M = MANNER[who]; t = dict(walk=0., look=0., hands=0., hide=0., stray=0., again=0.); T[s['id']] = t; t['rooms'] = []; t['legs'] = []; t['asked'] = s['minutes'] * 60
            for r, what in s['changes'].items(): seen.pop(r, None)
            if s['id'] == 'c2.01': seen.clear()
            if not s['pos']: t['hands'] = s['minutes'] * 60; continue
            closed = [n for n in s['closed'] + s['opens'] if n in d['doors']]; folded = s['folded'] + [n for n in s['opens'] if n.startswith('ladder')]; before = shut
            hunted = bool(s['hunt'])
            def look(room):
                if room is None: return
                if room not in t['rooms']: t['rooms'].append(room)
                if room not in seen: a, b, c = M['look']; seen[room] = s['id']; t['look'] += min(c, a + w.area[room] / b)
            def go(to, name, first):
                nonlocal here
                if here is None: here = to; look(w.room(to['storey'], to['pos'][0], to['pos'][2])); return
                g_ = w.way(here, to, closed, folded)
                if g_ is None: raise SystemExit(f"{s['id']} ({who}): no way from {here['storey']} {here['pos'][0]}, {here['pos'][2]} to {name}")
                q = w.secs(g_, who, hunted=hunted); t['walk' if first >= 0 else 'stray'] += q; t['legs'].append((name, g_, here));
                for p in g_[2]: look(w.room(*p[:3]))
                here = to
            way_in = [r for r in s['route']] or [dict(storey=p['storey'], pos=p['pos'], at='the lap', seconds=0, what='') for p in s['chase'] if not isinstance(p, str)]
            if who == 'lost' and s['side'] and s['id'][:2] not in ('c5',) and not s['id'].startswith('c1.0') :      # the tempting side way first, then back
                q = w.place[s['side'][0]] if s['side'][0] in w.place else w.hides[s['side'][0]]; r0 = way_in[0]
                if here is not None and not r0.get('cut') and w.way(here, q, closed, folded): go(q, s['side'][0], -1); t['stray'] += 6; stray(w, s, t, way_in[0], closed, folded, look, lambda p, n: go(p, n, -1), lambda: here, seen)
            for r in way_in:
                if r.get('cut'): here = stop_at(w, r); look(w.room(r['storey'], r['pos'][0], r['pos'][2]))
                else: go(stop_at(w, r), r['at'], 0)
                t['hands'] += r['seconds'] * (M['hands'] if r['seconds'] < 60 else (M['hands'] + 1) / 2)
                if r.get('open'): closed = s['closed']; folded = s['folded']
            if hunted and s['id'] != 'c5.02':
                deadly += 1; n = {'careful': 'good', 'lost': 'near'}.get(who); hid = [h for h in s['hide']]
                if n and hid: h = w.hides[hid[-1] if n == 'good' else hid[0]]; g_ = w.way(here, h, s['closed'], s['folded']); t['hide'] += (2 * g_[0] / WALK if g_ else 0) + ENTER[h['family']] * 2 + 3 * (PEEK + 3.)
                if who == 'reckless' and deadly % 2: t['again'] += 12 + .4 * t['hands']      # 0.6: the scene, the load, the way back to the checkpoint and part of the work
            shut = s['closed']; t['sum'] = sum(t[k] for k in ('walk', 'look', 'hands', 'hide', 'stray', 'again'))
        for t in T.values(): t.setdefault('sum', t['hands'])
        out[who] = T
    w.save(); return out
def stray(w, s, t, goal, closed, folded, look, go, here, seen):
    """room after room, nearest unseen first, until the goal's room is entered or in view"""
    d = w.d; target = w.room(goal['storey'], goal['pos'][0], goal['pos'][2]); had = s['minute'] > 40; budget = REPEAT if not had else 60.; tried = set(t['rooms'])
    for _ in range(1 if had else 3):
        p = here(); r = w.room(p['storey'], p['pos'][0], p['pos'][2])
        if r == target or t['stray'] > budget: return
        if p['storey'] == goal['storey'] and math.hypot(p['pos'][0] - goal['pos'][0], p['pos'][2] - goal['pos'][2]) < 20 and w.sees(w.sight(p['storey'], closed), p['pos'][0], p['pos'][2], goal['pos'][0], goal['pos'][2]): return
        a = w.space(closed); c = w.g.snap(a, p['storey'], p['pos'][0], p['pos'][2], 1.3); best = None
        for n, q in d['rooms'].items():
            if n in tried or n in seen or q['night'] == 'shut' or q['storey'] != p['storey']: continue
            x, z = (q['rect'][0] + q['rect'][2]) / 2, (q['rect'][1] + q['rect'][3]) / 2; h = math.hypot(x - p['pos'][0], z - p['pos'][2])
            if h < 26 and (best is None or h < best[0]): best = (h, n, x, z)
        if not best: return
        _, n, x, z = best; tried.add(n); q = dict(storey=p['storey'], pos=[x, 0, z])
        if w.way(p, q, closed, folded) and w.way(p, q, closed, folded)[0] < 45: go(q, n)

def eventless(w, T):
    """longest walk at walking pace between two moments that are worth something: a stop, an event of the plan, a room that is new or changed since he was last in it, a landmark or a changed shop front coming into view"""
    out = {}; seen = set()
    for s in w.steps:
        for r in s['changes']: seen.discard(r)
        if s['id'] == 'c2.01': seen.clear()
        worst = (0., '', '', 0.); total = 0.
        for name, (m, L, line), frm in T[s['id']]['legs']:
            ev = [(e['storey'], e['pos'][0], e['pos'][2]) for e in s.get('on_the_way', ())]; mark = [0.]; whole = line[-1][3]; total += whole
            for st, x, z, sec in line:
                r = w.room(st, x, z)
                if r and r not in seen: seen.add(r); mark.append(sec)
            for e in ev:
                n = min(((math.hypot(p[1] - e[1], p[2] - e[2]), p[3]) for p in line if p[0] == e[0]), default=(99, 0))
                if n[0] < 9: mark.append(n[1])
            mark = sorted(set(mark)) + [whole]
            for a, b in zip(mark, mark[1:]):
                if b - a > worst[0]: worst = (b - a, name, f"{line[0][0]} {line[0][1]:.0f}, {line[0][2]:.0f}", whole)
        out[s['id']] = worst + (total,)
    return out

# ==================================================================== HUNTS
def boss_speed(level, gap, looked=False):
    k, near, _ = LEVEL[level]; band = near + (1 - near) * min(1, max(0, (gap - 1) / 4.5)) if gap < 5.5 else 1 + min(.2, max(0, (gap - 9) * .025)); return BOSS * k * band * (1.12 if looked else 1)
def roomy(a, least=100):
    """the floor without its pockets: a hollow carton is no floor one runs on (100 cells of 0.2 m are 4 m2)"""
    out = a.copy(); todo = a.copy(); nz, nx = a.shape
    for k0, i0 in np.argwhere(a):
        if not todo[k0, i0]: continue
        todo[k0, i0] = False; got = [(k0, i0)]
        for k, i in got:
            for q in ((k + 1, i), (k - 1, i), (k, i + 1), (k, i - 1)):
                if 0 <= q[0] < nz and 0 <= q[1] < nx and todo[q]: todo[q] = False; got.append(q)
        if len(got) < least:
            for q in got: out[q] = False
    return out
class Local:
    """one storey of a hunt: free floor on cells of 0.2 m, and what stops an eye"""
    def __init__(o, w, s):
        rr = [w.d['rooms'][b] for b in s['hunt']]; o.st = rr[0]['storey']; x0, z0, x1, z1 = min(r['rect'][0] for r in rr) - 9, min(r['rect'][1] for r in rr) - 9, max(r['rect'][2] for r in rr) + 9, max(r['rect'][3] for r in rr) + 9
        o.i0, o.k0 = max(0, int((x0 - X0) / CELL)) // 2 * 2, max(0, int((z0 - Z0) / CELL)) // 2 * 2; o.nx, o.nz = (min(NX, int((x1 - X0) / CELL)) - o.i0) // 2, (min(NZ, int((z1 - Z0) / CELL)) - o.k0) // 2
        a = w.space(s['closed'], .3)[w.g.i[o.st] * N:(w.g.i[o.st] + 1) * N].reshape(NZ, NX)[o.k0:o.k0 + 2 * o.nz, o.i0:o.i0 + 2 * o.nx]; o.fine = a; o.a = a.reshape(o.nz, 2, o.nx, 2).any((1, 3)); o.a[[0, -1]] = False; o.a[:, [0, -1]] = False; o.f = o.a.ravel(); o.walk = roomy(o.a); o.eye = w.sight(o.st, s['closed'])
    def cell(o, x, z): return int((z - Z0) / CELL - o.k0) // 2 * o.nx + int((x - X0) / CELL - o.i0) // 2
    def at(o, c): k, i = divmod(int(c), o.nx); return X0 + (o.i0 + 2 * i + 1) * CELL, Z0 + (o.k0 + 2 * k + 1) * CELL
    def snap(o, x, z, far=1.4):
        n = int(far / .2); k, i = int((z - Z0) / CELL - o.k0) // 2, int((x - X0) / CELL - o.i0) // 2; best = None
        for dk in range(-n, n + 1):
            for di in range(-n, n + 1):
                if 0 < k + dk < o.nz and 0 < i + di < o.nx and o.walk[k + dk, i + di] and (best is None or dk * dk + di * di < best[0]): best = (dk * dk + di * di, (k + dk) * o.nx + i + di)
        return best and best[1]
    def clear(o, p, q):
        """may a body go straight from p to q"""
        n = max(2, int(math.hypot(q[0] - p[0], q[1] - p[1]) / .15)); u = np.linspace(0, 1, n); i = ((p[0] + (q[0] - p[0]) * u - X0) / CELL).astype(int) - o.i0; k = ((p[1] + (q[1] - p[1]) * u - Z0) / CELL).astype(int) - o.k0
        ok = (i >= 0) & (k >= 0) & (i < o.fine.shape[1]) & (k < o.fine.shape[0]); return bool(ok.all() and o.fine[k, i].all())
    def path(o, F, c, step=2):
        """cells from c down to where F is 0, as points"""
        p = [o.at(q) for q in back(F, o.nx, o.f, c)][::-1]; return p[::step] + ([p[-1]] if (len(p) - 1) % step else [])

def answers(w, o, s):
    """what somebody hunted there can run to: hiding places, cover, pillars, doors, stairs: [(id, kind, cell, seconds to be in)]"""
    d = w.d; block = set(s['hunt']); out = []
    for n, h in sum(C.in_hunt(w.g, s), []):
        c = o.snap(h['pos'][0], h['pos'][2]) if h['storey'] == o.st else None
        if c is not None: out.append((n, 'good' if h['quality'] == 'good' else 'poor', c, ENTER[h['family']]))
    for n, a, b in C.graph(w.g):
        if n not in d['doors'] or (a in block) == (b in block) or n in s['closed'] or d['doors'][n].get('exterior') or b == 'LIFT': continue
        x = d['doors'][n]; far = b if a in block else a
        if far is None or d['rooms'].get(far, {}).get('night') == 'shut' or x['storey'] != o.st: continue
        r = d['rooms'][far]['rect']; v = (0, .7) if x['axis'] == 'x' else (.7, 0); q = (x['pos'][0] + v[0], x['pos'][2] + v[1]); q = q if r[0] <= q[0] <= r[2] and r[1] <= q[1] <= r[3] else (x['pos'][0] - v[0], x['pos'][2] - v[1]); c = o.snap(*q, .8)
        if c is not None: out.append((n, 'way out', c, 0.))
    for n, l in w.g.links(s['closed']).items():
        for e in (l['a'], l['b']):
            if e['storey'] == o.st and l['kind'] in ('stairs', 'escalator') and w.room(o.st, e['pos'][0], e['pos'][2]) in block:
                c = o.snap(e['pos'][0], e['pos'][2])
                if c is not None: out.append((n, 'way out', c, 0.))
    return out

def hunt(w, s, level='creator'):
    """from every few metres of the hunted floor, twice: `heard`, he comes in by a door, walking, and the player hears it two seconds before; `seen`, he is 8 m of way off, in sight, and runs.
    Every place and every way out near by is tried. careful knows the room and takes what works; lost takes the nearest thing he can see; reckless takes the nearest thing"""
    key = ('hunt', s['id'], level, tuple(s['closed']), hashlib.sha1(repr([(n, h['pos'], h['quality']) for n, h in w.hides.items()]).encode()).hexdigest()[:8], VERSION)
    if key in w.memo: return w.memo[key]
    o = Local(w, s); G_ = answers(w, o, s); F = [dial(o.f, o.nx, g[2]) for g in G_]; doors = [i for i, g in enumerate(G_) if g[1] == 'way out']; pts = []
    for b in s['hunt']:
        r = w.d['rooms'][b]['rect']; pts += [c for x in np.arange(r[0] + 1.2, r[2], 2.6) for z in np.arange(r[1] + 1.2, r[3], 2.6) for c in [o.cell(x, z)] if o.f[c] and w.room(o.st, x, z) == b]
    pts = [c for c in pts if min(F[i][c] for i in doors) < 1 << 30]; most = 24 if w.quick else 40
    if len(pts) > most: pts = [pts[int(k * len(pts) / most)] for k in range(most)]
    tally = {m: {who: collections.Counter() for who in MANNER} for m in ('heard', 'seen')}; used = collections.Counter(); holes = {'heard': [], 'seen': []}
    for S in pts:
        DS = dial(o.f, o.nx, S); near = sorted((F[i][S] / 50, i) for i in range(len(G_)) if F[i][S] < 1 << 30)
        come = sorted((DS[G_[i][2]], i) for i in doors if DS[G_[i][2]] < 1 << 30); ring = np.flatnonzero((np.abs(DS - 400) < 10) & o.f); ring = [q for q in ring if w.sees(o.eye, *o.at(q), *o.at(S))] or list(ring)
        starts = [('heard', G_[i][2], i) for _, i in ([q for q in come if q[0] > 200] or come[-1:])[:2]] + [('seen', q, None) for q in ([ring[0], ring[len(ring) // 2]] if ring else [])]
        for mode, H, by in starts:
            walk_ = o.path(DS, H); DB = dial(o.f, o.nx, H); cand = [(m, i) for m, i in near if i != by and m < 24 and DB[G_[i][2]] / 50 > m + (.5 if mode == 'seen' else -3)][:9]; good = {}
            def works(i, run): k = (i, run); good[k] = good[k] if k in good else chase(w, o, G_[i], o.path(F[i], S), walk_, mode, run, level); return good[k]
            first = cand[:1]; view = [q for q in cand if w.sees(o.eye, *o.at(S), *o.at(G_[q[1]][2]))][:1] or first; mine = None
            for m, i in sorted(cand, key=lambda q: (('good', 'poor', 'way out').index(G_[q[1]][1]) * 4 + q[0])):
                if works(i, mode == 'seen'): mine = i; break
            for who, pick in (('careful', mine), ('reckless', first[0][1] if first and works(first[0][1], True) else None), ('lost', view[0][1] if view and works(view[0][1], mode == 'seen') else None)):
                tally[mode][who]['no' if pick is None else 'out' if G_[pick][1] == 'way out' else 'in'] += 1
            if mine is None: holes[mode].append((o.st, *map(round, o.at(S))))
            else: used[G_[mine][0]] += 1
    w.memo[key] = (len(G_), len(pts), {m: {k: dict(v) for k, v in q.items()} for m, q in tally.items()}, used.most_common(), holes); w.dirty += 1; w.save(); return w.memo[key]
def chase(w, o, goal, path, his, mode, run, level):
    """one try: does the player get into `goal`, unseen for as long as the code asks, or out by it, before he is caught"""
    trail = his + path[:1]; boss = his[0]; pos = path[0]; k = j = 0; t = v = 0.; lungs = 1.; winded = False; rest = 9.; dt = .1; react = .5; enter = -1.; awake = mode == 'seen'; wait = 0. if awake else 2.; seen_for = 0.; unseen = 9. if not awake else 0.; end = len(trail)
    while t < 30:
        t += dt
        if react > 0: react -= dt
        elif enter >= 0: enter += dt
        else:
            if (run or awake) and not winded and lungs > 0: rest = 0; lungs -= dt / RUN_S; winded = lungs <= 0; left = RUN * dt
            else: left = WALK * (WINDED if winded else 1) * dt; rest += dt; lungs = min(1, lungs + (dt / REST_S if rest > REST_WAIT else 0)); winded = winded and lungs < WIND
            while left > 0 and j < len(path) - 1:
                q = path[j + 1]; h = math.hypot(q[0] - pos[0], q[1] - pos[1])
                if h <= left: left -= h; pos = q; j += 1
                else: pos = (pos[0] + (q[0] - pos[0]) / h * left, pos[1] + (q[1] - pos[1]) / h * left); left = 0
            if math.hypot(trail[-1][0] - pos[0], trail[-1][1] - pos[1]) > .3: trail.append(pos)
            if j >= len(path) - 1: enter = 0.
        far = math.hypot(boss[0] - pos[0], boss[1] - pos[1])
        if enter >= goal[3] and (goal[1] == 'way out' or not awake or unseen >= WITNESS or far > SEEN_FAR): return True
        if wait > 0: wait -= dt; continue
        seen = far < 30 and enter < max(.01, goal[3]) and w.sees(o.eye, *boss, *pos); unseen = 0. if seen else unseen + dt
        if not awake:
            seen_for = seen_for + dt if seen else 0.
            if seen_for > .45: awake = True
        last = len(trail) if awake else end
        while k < last - 1:
            for n in (min(last - 1, k + 8), min(last - 1, k + 3)):
                if n > k and o.clear(boss, trail[n]): k = n; break
            else: break
        gap = math.hypot(trail[k][0] - boss[0], trail[k][1] - boss[1]) + sum(math.hypot(trail[i + 1][0] - trail[i][0], trail[i + 1][1] - trail[i][1]) for i in range(k, len(trail) - 1)); v = min(boss_speed(level, gap) if awake else 1.9, v + ACCEL * dt); left = v * dt
        while left > 0:
            q = trail[k]; h = math.hypot(q[0] - boss[0], q[1] - boss[1])
            if h > left: boss = (boss[0] + (q[0] - boss[0]) / h * left, boss[1] + (q[1] - boss[1]) / h * left); break
            left -= h; boss = q
            if k >= last - 1: break
            k += 1
        if awake and seen and far < REACH: return False
        if enter >= goal[3] + 1.2: return unseen >= WITNESS
    return False

def lap(w, s, level, gap, slow=False):
    """the way of a chase with him behind: the smallest gap, the time, whether he gets hold of somebody who runs whenever he can"""
    pts = [p for p in s['chase']]; m = 0.; legs = []; prev = None; L = 0.
    for p in pts:
        if isinstance(p, str): legs.append(('link', w.d['links'][p]['seconds'] * WALK)); prev = None; continue
        if prev is not None: g_ = w.way(prev, p, s['closed'], s['folded'], .3); legs.append(('floor', g_[0] if g_ else 0))
        prev = p
    m = sum(l for _, l in legs); x = 0.; h = -gap; t = 0.; lungs = 1.; winded = False; rest = 9.; v = 0.; low = gap; dt = .05; sav = LEVEL[level][2]; left = sav
    while x < m:
        t += dt
        run = not winded and lungs > 0
        if run: rest = 0; lungs -= dt / (RUN_S * .95); winded = lungs <= 0; sp = RUN
        else: sp = WALK * WINDED; rest += dt; lungs = min(1, lungs + (dt / REST_S if rest > REST_WAIT else 0)); winded = winded and lungs < WIND
        x += sp * dt; g_ = x - h; top = boss_speed(level, g_); slow_ = sp < SLOW
        if not slow_: left = min(sav, left + dt * 1.8)
        if slow_ and left > 0 and g_ < 12: left -= dt; top = min(top, sp + SAVOUR * LEVEL[level][0] + max(0, g_ - 6) * .3)
        v = min(top, v + ACCEL * dt); h += v * dt * .93; low = min(low, x - h)      # 0.93: he brakes for corners and swings wide (PathRunner), measured on the lap
        if x - h < REACH: return m, t, low, x / m
    return m, t, low, 1.

# ==================================================================== WHAT CAN BE SEEN FROM WHERE
def landmarks(w):
    """share of the public street and galleries (points every 2 m) from which the glass roof, the clock or the lit sign is in view, by somebody standing"""
    d = w.d; g = w.g; high = {}; hole = [h['rect'] for h in d['holes'] if h['storey'] == 'F' and h['kind'] == 'atrium']; sky = [h['rect'] for h in d['holes'] if h['storey'] == 'C' and h['kind'] == 'skylight']; res = {}
    def wall(st, x, y, z):
        k = (st, int(y / .5))
        if k not in high:
            m = np.zeros((NZ, NX), bool)
            for b in g.shell(st):
                if b[4] < k[1] * .5 + .25 < b[5] and b[7] not in d['windows']: g.stamp(m, b, 0)
            high[k] = m
        return high[k][int((z - Z0) / CELL), int((x - X0) / CELL)]
    def free(p, q, up):
        n = int(math.dist(p, q) / .25)
        for i in range(1, n):
            x, y, z = (a + (b - a) * i / n for a, b in zip(p, q))
            if 4.4 < y < 5.05 and not any(r[0] < x < r[2] and r[1] < z < r[3] for r in hole): return False
            if y > 9.6: return any(r[0] - .5 < x < r[2] + .5 and r[1] - .5 < z < r[3] + .5 for r in sky)
            if y <= 4.4 and wall('G', x, y, z) or y >= 5.05 and wall('F', x, y - 5, z): return False
        return True
    for room, st in (('concourse_g', 'G'), ('concourse_f', 'F'), ('food_court', 'F')):
        r = d['rooms'][room]['rect']; a = w.space(()); y = d['storeys'][st]['y'] + 1.62; pts = [(x, y, z) for x in np.arange(r[0] + 1, r[2], 2.) for z in np.arange(r[1] + 1, r[3], 2.) if a[g.cell(st, x, z)] and w.room(st, x, z) == room]; got = collections.Counter()
        for p in pts:
            v = [n for n, l in d['landmarks'].items() if any(free(p, q, 0) for q in ([(x, 10., z) for x in (-8, -3, 3, 8) for z in (-4, 0, 4)] if n == 'glass_roof' else [tuple(l['pos'])]))]; got.update(v); got['any'] += bool(v)
        res[room] = (len(pts), {n: got[n] / len(pts) for n in [*d['landmarks'], 'any']})
    return res

# ==================================================================== THE REPORT
class Out:
    def __init__(o): o.rows = []; o.bad = []
    def head(o, t): print(f'\n== {t}')
    def say(o, ok, promise, found): o.rows.append((ok, promise, found)); o.bad += [] if ok else [promise]; print(f"  {'yes' if ok else 'NO '}  {promise}: {found}")
def nearest(w, s, closed=None):
    """metres of way from the task to the hiding places named for the beat"""
    closed = [n for n in s['closed'] if n in w.d['doors']]; me = dict(storey=s['storey'], pos=s['pos']); return [(h, w.hides[h]['quality'], round(g_[0] + sum(q for _, q in g_[1]) * WALK) if (g_ := w.way(me, w.hides[h], closed, s['folded'])) else None) for h in s['hide']]
# ==================================================================== THE THREE DOCUMENTS
MAP, BEATS, PLAN = 'tasarim/14-night-map.md', 'tasarim/02-beat-sheet.md', 'tech/mall-plan.md'
IDS = ('hide_ d_ o_ cat_ ew_ wc_ svc_ home_ camp_ dock_ park_ roof_ pose_ tv_cart info_ shutter_ exit_ studio_ archive_ storage_ generator_ chapel_ loading_ security_ cinema_ play_ arcade_ food_ toys_ volt_ bellamys_ gallery_ '
       'corridor_ stairs_ lift_ esc_ atrium_ boiler_ w_ trailer_ toy_ staff_ first_ costume_ workshop_ restroom_ coffee_ bench_ console_ section_ starter_ street_ ladder_ svc').split()
NOT_PLAN = {'o_home', 'o_court'}                                                        # names that look like places and are none (flags, lines, prompts)
num = lambda v: f'{round(v, 2) + 0:g}'
half = lambda v: f'{round(v)}'                                          # minute of a card: 10.5 is written 10, as in 14
kind = lambda f: 'ball pit' if f == 'ballpit' else f
spot = lambda h: f"{h['storey']} {num(h['pos'][0])}, {num(h['pos'][2])}"
area = lambda r: (r[2] - r[0]) * (r[3] - r[1])
def grid(head, rows): return ['| ' + ' | '.join(head) + ' |', '|' + '---|' * len(head)] + ['| ' + ' | '.join(str(c) for c in r) + ' |' for r in rows]
def block(text, name): return re.search(rf'(<!-- plan:{name} -->\n)(.*?)(\n<!-- /plan -->)', text, re.S)
def kept(text, name, col):
    """what people wrote into a table that is otherwise made from the plan: first cell -> that column"""
    m = block(text, name); rows = [[c.strip() for c in l.strip().strip('|').split(' | ')] for l in (m[2] if m else '').split('\n') if l.startswith('| ')]
    return {r[0]: r[col] for r in rows[1:] if len(r) > abs(col) - (col < 0)}
def near_line(w, s): return ' · '.join(f"`{h}` ({kind(w.hides[h]['family'])}, {q}, {m} m)" for h, q, m in nearest(w, s))
def cards(text, which):
    """beat id -> its card. In 14 a bold line and its list, in 02 a chapter with ###"""
    if which == MAP: return {m[1]: m[0] for m in re.finditer(r'^\*\*`(c\d\.[\d-]+)[^\n]*\n(?:- [^\n]*\n)+', text, re.M)}
    return {m[1]: m[0] for m in re.finditer(r'^### (c\d\.\d+)_\w+[^\n]*\n.*?(?=^### |^## |^---|\Z)', text, re.M | re.S)}

def tables(w, text, sh, H, T, E):
    """every table and sentence of the documents that is a fact of the plan: (file, name) -> lines. Columns written by people are kept"""
    d = w.d; R = d['rooms']; old = json.load(open(os.path.join(ROOT, 'tools', 'world', 'layout_v1.json'), encoding='utf-8')); out = {}; shut = [n for n, r in R.items() if r['night'] == 'shut']
    steps = [s for s in w.steps if s['pos']]; every = w.hides; cover = d['cover']; good = sum(h['quality'] == 'good' for h in d['hide'].values()); families = {h['family'] for h in d['hide'].values()}
    solid = sum(area(r['rect']) for r in R.values() if not r.get('inside') and not r.get('outdoor') and r['storey'] != 'C') + area(R['plant']['rect']) - sum(area(h['rect']) for h in d['holes'] if h['kind'] in ('atrium', 'stairs')); was = 8301
    dist = lambda r: str(R[r]['district']); per = {k: [r for r in R if dist(r) == k] for k in d['districts']}; lie = {k: [n for n, h in every.items() if dist(h['zone']) == k] for k in d['districts']}
    out[MAP, 'size'] = [f"**{len(R) - len(shut)} rooms one can enter, {len(shut)} shut shop fronts, {solid:,.0f} m² of floor indoors: {solid / was:.2f} times today's plan** ({len(old['rooms'])} rooms, {was:,} m²), plus the roof."]
    out[MAP, 'count'] = [f"**{len(every)} places of {len(families) + 1} kinds, plus posing as the {len(families) + 2}th.** {len(d['hide'])} are real hiding places with an entry and an inside, {good} of them good and {len(d['hide']) - good} near and poor; {len(cover)} are cover: a counter or a shelf one crouches behind, no prompt."]

    k3 = lambda c: kept(text[MAP], 'districts', c); ways, nb = k3(-2), k3(-1); rows = []
    for k, n in d['districts'].items():
        e = [r for r in per[k] if r not in shut]; q = [R[r]['rect'] for r in per[k]]; name = f'**{k} {n}**'; st = '/'.join(x for x in 'GFBCR' if any(R[r]['storey'] == x for r in per[k]))
        rows.append((name, st, f'{num(min(r[0] for r in q))} .. {num(max(r[2] for r in q))}', f'{num(min(r[1] for r in q))} .. {num(max(r[3] for r in q))}', len(e), f'{sum(area(R[r]["rect"]) for r in e):,.0f}', f"{len(lie[k])} ({sum(h in d['hide'] for h in lie[k])})", ways.get(name, '?'), nb.get(name, '?')))
    out[MAP, 'districts'] = grid(('District', 'Storey', 'x', 'z', 'Rooms', 'm²', 'Hiding places (with an inside)', 'Ways in and out', 'Neighbours'), rows)
    out[PLAN, 'districts'] = grid(('District', 'Rooms to enter', 'm2', 'Hiding places to enter', 'Cover'), [(r[0].strip('*'), r[4], r[5].replace(',', ''), r[6].split('(')[1][:-1], int(r[6].split(' ')[0]) - int(r[6].split('(')[1][:-1])) for r in rows])
    what = kept(text[MAP], 'rooms', 1); fresh = [r for r in R if (r not in old['rooms'] or r == 'restrooms') and r not in shut]
    out[MAP, 'rooms'] = grid(('Id', 'What', 'Storey', 'x', 'z', 'm²'), [(f'`{r}`', what.get(f'`{r}`', R[r]['name']), R[r]['storey'], f"{num(R[r]['rect'][0])} .. {num(R[r]['rect'][2])}", f"{num(R[r]['rect'][1])} .. {num(R[r]['rect'][3])}", f"{area(R[r]['rect']):.0f}") for r in fresh])
    out[PLAN, 'rooms'] = grid(('Id', 'Storey', 'Rect x0, z0, x1, z1', 'Name', 'Unit', 'Hours', 'Circuit', 'Night'), [(f'`{r}`' + ('' if r in old['rooms'] else ' new'), q['storey'], ', '.join(num(v) for v in q['rect']), q['name'], q['unit'] or '', q['hours'] or '', q['circuit'], q['night']) for r, q in R.items()])

    between = collections.defaultdict(list)
    for n, a, b in C.graph(w.g): between[n] += [r for r in (a, b) if r]
    newd = [n for n in d['doors'] if n not in old['doors']]; line = lambda n: f"`{n}` {num(d['doors'][n]['pos'][0])}, {num(d['doors'][n]['pos'][2])}" + (f" ({' / '.join(dict.fromkeys(between[n]))})" if between[n] else '')
    out[MAP, 'doors'] = [f"- **{t}:** " + ' · '.join(line(n) for n in newd if d['doors'][n]['storey'] == st) + '.' for t, st in (('Ground', 'G'), ('Upper', 'F'), ('Below', 'B'), ('Above', 'C'))]
    tell = kept(text[MAP], 'places', -2); wave = lambda n: ('old, ' if n in old['hide'] else '') + str(every[n].get('wave') or 1)
    out[MAP, 'places'] = grid(('Id', 'Kind', 'District', 'Room', 'Storey x, z', 'Quality', 'What is particular here', 'Wave'), [(f'`{n}`', kind(h['family']), dist(h['zone']), f"`{h['zone']}`", spot(h), h['quality'], tell.get(f'`{n}`', '?'), wave(n)) for k in d['districts'] for n, h in every.items() if n in lie[k]])
    out[PLAN, 'hides'] = [' · '.join(f"`{n}` {spot(h)} {kind(h['family'])} {h['quality']}" for n, h in d['hide'].items() if n not in old['hide'])]
    out[PLAN, 'cover'] = [' · '.join(f"`{n}` {spot(every[n])}" for n in cover)]
    out[PLAN, 'anchors'] = [' · '.join(f"`{n}` {spot(a)}, {num(a['yaw'])}" for n, a in d['anchors'].items() if n not in old['anchors'] and n not in cover)]
    out[PLAN, 'numbers'] = grid(('', 'today', 'larger mall'), [('Rooms', len(old['rooms']), f'{len(R)} ({len(R) - len(shut)} can be entered, {len(shut)} closed units)'), ('Indoor floor', f'{was:,} m2', f'{solid:,.0f} m2'), ('Doors', len(old['doors']), len(d['doors'])),
        ('Hiding places to enter', len(old['hide']), f"{len(d['hide'])} ({good} good, {len(d['hide']) - good} poor), {len(families)} kinds"), ('Cover to crouch behind', 'not listed', len(cover)), ('Anchors', len(old['anchors']), f"{len(d['anchors'])} ({len(cover)} of them cover)"),
        ('Props', f"{len(old['props']):,}", f"{len(d['props']):,}"), ('Prop types without a model', '', len(d['new_types'])), ('Cameras on the console', 14, len(d['cameras']))])

    short = {'c2.05': "Bellamy's", 'c2.07': 'arcade, playhouse', 'c3.02': 'mannequin store', 'c3.07': 'generator hall', 'c3.09': 'studio 1996', 'c4.02': 'VoltHouse', 'c4.03': 'Toy Kingdom', 'c4.06': 'cinema', 'c4.21': "Bellamy's Home", 'c4.23': 'East Wing', 'c4.24': 'Level P'}
    pc = lambda v: f'{v:.0%}'; ok = lambda i, m, who: pc(1 - H[i][2][m][who].get('no', 0) / max(1, sum(H[i][2][m][who].values()))); rows = []
    for i, q in sh.items():
        e = {n for n, a, b in C.graph(w.g) if ((a in w.by[i]['hunt']) != (b in w.by[i]['hunt'])) and n not in w.by[i]['closed'] and not n.startswith('esc') and a and b}; places, pillars = C.in_hunt(w.g, w.by[i])
        rows.append((i, short.get(i, ', '.join(w.by[i]['hunt'])), len(e), f'{len(places)}' + (f' and {len(pillars)} pillars' if pillars else ''), *(pc(v) for v in q[:3]), ok(i, 'heard', 'lost'), ' / '.join(ok(i, 'seen', who) for who in ('careful', 'reckless', 'lost'))))
    out[MAP, 'measured'] = out[PLAN, 'hunts'] = grid(('Beat', 'Where', 'Ways out', 'Places', 'One within 8 m', 'Two within 8 m', 'Good one within 14 m', 'Heard coming, lost player safe', 'Seen at 8 m, safe: careful / reckless / lost'), rows)
    rows = []
    for s in steps:
        for name, g_, frm in T['careful'][s['id']]['legs']:
            sec = w.secs(g_, 'careful', hunted=bool(s['hunt'])); m = g_[0]
            if sec >= 20 and frm: rows.append((f"`{s['id']}`", (last_place(w, s, frm)), f'`{name}`', f'{m:.0f}', f'{sec:.0f}', '; '.join(met(s, g_[2]) or dict.fromkeys(s['changes'].values())) or '?'))
    out[MAP, 'walks'] = grid(('Beat', 'From', 'To', 'Metres', 'Seconds', 'On the way'), rows)
    tot = lambda who, ids: sum(T[who][i]['sum'] for i in ids) / 60; names = ('11 Views', 'Recording', 'Good Luck', 'The Living Window', "Don't Look", 'Hour 24'); rows = []
    for c in range(6):
        ids = [s['id'] for s in w.steps if s['id'].startswith(f'c{c}.')]; quiet = {who: max((E[who][i][0] for i in ids if i in E[who]), default=0) for who in ('careful', 'lost')}
        rows.append((f'{c} {names[c]}', num(sum(w.by[i]['minutes'] for i in ids)), *(f'{tot(who, ids):.0f}' for who in ('careful', 'reckless', 'lost')), f"{quiet['careful']:.0f} / {quiet['lost']:.0f}"))
    ids = [s['id'] for s in w.steps]; rows.append(('**All, with the morning**', f"**{num(sum(s['minutes'] for s in w.steps))}**", *(f'**{tot(who, ids):.0f}**' for who in ('careful', 'reckless', 'lost')), '')); out[MAP, 'minutes'] = grid(('Chapter', 'Planned', 'Careful', 'Reckless', 'Lost', 'Longest stretch without event, seconds, careful / lost'), rows)
    out[MAP, 'deaths'] = out[BEATS, 'deaths'] = grid(('Scene', 'Caught where', 'Beats', 'Played at'), [(f"{n} {v['name']}", v['where'], ', '.join(v['beats']), f"`{v['at']}`" if v['at'] else 'on the spot') for n, v in d['deaths'].items()])
    out[MAP, 'blood'] = grid(('Minute', 'Beat', 'Room', 'Storey x, z', 'What is seen', 'Whose', 'Age'), [(half(w.by[i]['minute']), i, f"`{b['room']}`", spot(b), b['what'], b['whose'], b['age']) for i, b in d['blood'].items()])
    return out
def met(s, line):
    """events of a beat that lie on this way"""
    return [o['what'] for o in s.get('on_the_way', ()) if any(p[0] == o['storey'] and math.hypot(p[1] - o['pos'][0], p[2] - o['pos'][2]) < 5 for p in line)]
def facts(w, s):
    """what 17-blood-and-death.md does in this beat, as both cards say it: which scene follows a catch, what blood is seen"""
    n = next((k for k, v in w.d['deaths'].items() if s['id'] in v['beats']), None); b = w.d['blood'].get(s['id'])
    return ([('Caught', f"scene {n} of `17-blood-and-death.md`, *{w.d['deaths'][n]['name']}*")] if n else []) + ([('Blood', f"{b['what'][0].upper()}{b['what'][1:]}. ({b['whose']}; {b['age']})")] if b else [])
def fact_line(p, k, v): return f'- **{k}.** {v}' if p == MAP else f'- **{k}:** {v}'
def last_place(w, s, frm):
    """name of the place a walk began at"""
    if isinstance(frm, str): return f'`{frm}`'
    x, z = frm['pos'][0], frm['pos'][2]; best = min(((math.hypot(a['pos'][0] - x, a['pos'][2] - z), n) for n, a in w.d['anchors'].items() if a['storey'] == frm['storey']), default=(9, '')); return f'`{best[1]}`' if best[0] < 1 else f"`{w.room(frm['storey'], x, z)}`"

def coords(d, text, fix=None):
    """every `id` S x, z in a text against the plan. Gives the text with the right numbers and the list of wrong ones"""
    P = {**d['anchors'], **d['hide'], **d['pose']}; bad = []
    def one(m):
        a = P.get(m[1])
        if not a: return m[0]
        good = f"`{m[1]}` {m[2]}{spot(a)}" + (f", {num(a['yaw'])}" if m[6] else '')
        if m[0] != good: bad.append((m[0], good))
        return good
    return re.sub(r'`(\w+)` (\(?)([GFBCR]) (-?[\d.]+), (-?\d+(?:\.\d+)?)(, -?\d+(?:\.\d+)?)?', one, text), bad

def agree(w, O, sh, H, T, E, write=False):
    """02, 14 and the technical plan against layout_next.json, word for word. write: put the facts of the plan into the tables between <!-- plan:NAME --> and into the lines of hiding places first"""
    d = w.d; text = {p: open(DOC(p), encoding='utf-8').read() for p in (MAP, BEATS, PLAN)}; steps = [s for s in w.steps if s['id'][0] == 'c']; wrong = []; out = tables(w, text, sh, H, T, E); lead = {MAP: '- **Hide.** ', BEATS: '- **Hides:** '}
    run = r'`hide_\w+` \([^)]*\)(?: \*\*\(14\)\*\*)?(?: · `hide_\w+` \([^)]*\)(?: \*\*\(14\)\*\*)?)*'
    if write:
        for (p, name), lines in out.items():
            m = block(text[p], name)
            if not m: raise SystemExit(f'{p} has no <!-- plan:{name} --> ... <!-- /plan -->')
            text[p] = text[p][:m.start(2)] + '\n'.join(lines) + text[p][m.end(2):]
        for p in (MAP, BEATS):
            for i, c in cards(text[p], p).items():
                s = w.by.get(i)
                if s and s['hide']: text[p] = text[p].replace(c, re.sub(re.escape(lead[p]) + run, lambda m: lead[p] + near_line(w, s), c))
        for p in (MAP, BEATS):                                              # the lines Caught and Blood stand under the hiding places
            for i, c in cards(text[p], p).items():
                if i not in w.by: continue
                l = [x for x in c.split('\n') if not re.match(r'- \*\*(Caught|Blood)[.:]\*\*', x)]; at = next((k for k, x in enumerate(l) if x.startswith(lead[p].rstrip())), next((k for k, x in enumerate(l) if re.match(r'- \*\*(Threat|Item)', x)), 1) - 1)
                text[p] = text[p].replace(c, '\n'.join(l[:at + 1] + [fact_line(p, k, v) for k, v in facts(w, w.by[i])] + l[at + 1:]))
        for p in text: text[p] = coords(d, text[p])[0]; open(DOC(p), 'w', encoding='utf-8').write(text[p])
    say = lambda p, t: wrong.append(f'{os.path.basename(p)}: {t}')
    for (p, name), lines in out.items():
        m = block(text[p], name); have = m[2].split('\n') if m else []
        if have != lines: diff = [b for a, b in zip(have + [''] * len(lines), lines) if a != b]; say(p, f'table {name} is not the plan, {len(diff)} lines, first: {diff[0][:110] if diff else "too long"}')
        if any(re.search(r'\| \?( \||$)', l) for l in lines): say(p, f'table {name} has a cell nobody has written')
    order = [s['id'] for s in steps]; every = {**w.hides}
    # --- 14: page of the night, cards
    t = text[MAP]; page = t[t.index('## 5. '):t.index('## 6. ')]; rows = [[c.strip() for c in l.strip('|').split('|')] for l in page.split('\n') if re.match(r'\| \d+ \|', l) and 'ending' not in l]
    ids = [(re.search(r'c\d\.\d+', r[2]) or [''])[0].replace('c1.03', 'c1.03-06') for r in rows]
    if ids != order: say(MAP, f'order of the page: {[(a, b) for a, b in zip(ids, order) if a != b][:3]}')
    for r, i in zip(rows, ids):
        s = w.by.get(i)
        if s and (r[0], r[1], r[4], r[7]) != (half(s['minute']), s['clock'], num(s['minutes']), str(s['tension'])): say(MAP, f"page, {i}: {r[0]}, {r[1]}, {r[4]}, {r[7]} instead of {half(s['minute'])}, {s['clock']}, {num(s['minutes'])}, {s['tension']}")
    A, B = cards(t, MAP), cards(text[BEATS], BEATS); B['c1.03-06'] = ''.join(B.get(f'c1.0{k}', '') for k in '3456')
    drawn = [i for i in A if i in w.by]                                 # a card more (c2.95) belongs to the optional scenes
    if drawn != order: say(MAP, f'order of the cards: {[(a, b) for a, b in zip(drawn, order) if a != b][:3]}')
    chapters = [i for i in B if i in order and i != 'c1.03-06']; wanted = [i for i in order if i not in ('c1.03-06', 'c1.21')]
    if chapters != wanted: say(BEATS, f'order of the beats: {[(a, b) for a, b in zip(chapters, wanted) if a != b][:3]}')
    sheet = text[BEATS]; sheet = sheet[sheet.index('\n**Beat by beat**\n'):sheet.index('### 9.8')]; rows = [[c.strip() for c in l.strip('|').split('|')] for l in sheet.split('\n') if re.match(r'\| [\d.]+ \|', l) and re.search(r'\bc\d\.\d', l)]
    if len(rows) != len(order): say(BEATS, f'9.7 has {len(rows)} beats, the plan {len(order)}')
    for r, s in zip(rows, steps):
        if (r[0], r[1], r[3], r[4]) != (num(s['minute']), s['clock'], num(s['minutes']), str(s['tension'])) or s['id'][:5] not in r[2]: say(BEATS, f"9.7, {s['id']}: {' | '.join(r)}")
    quoted = lambda x: {q.strip(' ,.').replace('’', "'") for q in re.findall(r'"([^"]+)"|`([^`]+)`', x) for q in q if q}
    for s in steps:
        i = s['id']; a, b = A.get(i, ''), B.get(i, '')
        if not a or not b and i != 'c1.21': say(MAP if not a else BEATS, f'no card for {i}'); continue
        h = a.split('\n')[0]; want = f"minute {half(s['minute'])}, {num(s['minutes'])} min · {s['clock']} · tension {s['tension']} ·"
        if want not in h: say(MAP, f'{i}: head "{h[:120]}" instead of "{want}"')
        if i[:4] != 'c1.0' and s['title'] not in h: say(MAP, f"{i}: title {s['title']}")
        if i != 'c1.03-06' and b:
            m = re.search(r'\*\*Min:\*\* ([\d.]+).*?\*\*Tension:\*\* (\d+)', b)
            if not m or (float(m[1]), int(m[2])) != (s['minutes'], s['tension']): say(BEATS, f"{i}: {m and m[0]} instead of {s['minutes']}, {s['tension']}")
            m = re.search(r'\*\*Hunted:\*\* ([\d.]+)', b); can = any(i in v['beats'] for v in d['deaths'].values())
            if (float(m[1]) > 0 if m else False) != can: say(BEATS, f"{i}: hunted {m and m[1]}, but the plan has {'a' if can else 'no'} death scene for it")
            if ('cannot kill' in b) != (i in d['no_kill']): say(BEATS, f"{i}: 'cannot kill' {'is missing' if i in d['no_kill'] else 'and the plan says it can'}")
            g = re.search(r'\*\*Goal\.\*\*(.*)', a); o = re.search(r'\*\*Objective:\*\*(.*)', b); g, o = (x[1] if x else '' for x in (g, o))
            if 'in his head' not in g.lower() and 'as in 02' not in g and quoted(g) != quoted(o): say(MAP, f'{i}: goal {sorted(quoted(g))} against {sorted(quoted(o))} of 02')
        for p, c in ((MAP, a), (BEATS, b)):
            if not c or i == 'c1.03-06': continue
            l = re.search(re.escape(lead[p]) + r'(.*)', c); l = l[1] if l else ''
            if s['hide'] and not l.startswith(near_line(w, s)): say(p, f'{i}: hiding places "{l[:90]}" instead of "{near_line(w, s)}"')
            want, have = [fact_line(p, k, v) for k, v in facts(w, s)], [x for x in c.split('\n') if re.match(r'- \*\*(Caught|Blood)[.:]\*\*', x)]
            if want != have: say(p, f'{i}: caught and blood {have} instead of {want}')
            if not s['hide'] and l.startswith('`hide_'): say(p, f'{i}: names hiding places, the plan has none')
        if b and i != 'c1.03-06':                                       # the way: the same places in the same order; what lies beside it is named as well
            l = re.search(r'\*\*Where:\*\*(.*)', b); l = l[1] if l else ''; stops = [r['at'] for r in s['route']]; at = 0
            for q in stops:
                k = l.find(f'`{q}`', at)
                if k < 0: say(BEATS, f"{i}: Where has no `{q}` {'in this order' if f'`{q}`' in l else ''}"); break
                at = k
            if not stops and s['chase']:                                    # a lap: its places lie along the line he runs, in this order
                P = [p for p in s['chase'] if not isinstance(p, str)]; k = 0
                for q in re.findall(r'`(\w+)`', l.split('Beside the way')[0]):
                    near = [j for j in range(k, len(P)) if q in w.place and P[j]['storey'] == w.place[q]['storey'] and math.hypot(P[j]['pos'][0] - w.place[q]['pos'][0], P[j]['pos'][2] - w.place[q]['pos'][2]) < 5.5]
                    if not near: say(BEATS, f'{i}: `{q}` does not lie on the lap, or not in this order'); break
                    k = near[0]
            miss = [q for q in s['side'] if f'`{q}`' not in l]
            if miss: say(BEATS, f'{i}: Where does not name the side places {miss}')
    # --- ids, numbers
    old = json.load(open(os.path.join(ROOT, 'tools', 'world', 'layout_v1.json'), encoding='utf-8')); K = {x['id'] for k in ('props', 'switches', 'moved') for x in d[k]} | set(d)
    for k in ('rooms', 'doors', 'windows', 'blocks', 'ramps', 'anchors', 'hide', 'pose', 'alias', 'groups', 'areas', 'links', 'lifts', 'ladders', 'fronts', 'sealed_exits', 'circuits', 'items', 'cameras', 'new_types', 'camps', 'landmarks', 'blood'): K |= set(d[k])
    for p, t in text.items():
        for q in sorted({q for q in re.findall(r'`([a-z][a-z0-9]*_[a-z0-9_]+)`', t) if q not in K and q.startswith(tuple(IDS)) and not re.match(r'co?\d', q) and q not in NOT_PLAN}): say(p, f'`{q}` is not in the plan')
        for a, b in coords(d, t)[1]: say(p, f'{a} instead of {b}')
    O.head('02, 14 and mall-plan.md against the plan'); [print('  WRONG', x) for x in wrong]
    O.say(not wrong, 'the three documents say what the plan says: ids, places, order, minutes, goals, distances, counts', f'{len(wrong)} differences' if wrong else f'{len(out)} tables, {len(order)} beats, {len(every)} hiding places')

def main():
    args = [a for a in sys.argv[1:] if not a.startswith('--')]; quick, docs = '--quick' in sys.argv, bool({'--docs', '--write'} & set(sys.argv)); only = sys.argv[sys.argv.index('--beats') + 1].split(',') if '--beats' in sys.argv else None
    path = next((a for a in args if a.endswith('.json')), C.DEF); w = Night(path, quick, '--fresh' in sys.argv); d = w.d; O = Out(); steps = w.steps; name = lambda s: s['id']
    print(f'{path}\nfrom the code: walk {WALK}, run {RUN}, crouch {CROUCH} m/s; lungs {RUN_S:.0f} s of running, {REST_S:.0f} s to fill; he runs {BOSS} m/s, catches at {REACH} m; mannequins {FIGURE} m/s')
    T = walk(w); E = {who: eventless(w, T[who]) for who in T}

    O.head('beat by beat: minutes planned, and for the careful, the reckless and the lost player; metres walked (careful); longest stretch in which nothing new happens, seconds (careful, lost); hiding places from the task')
    print(f"  {'beat':9s}{'at':>5s} {'plan':>5s} {'care':>5s} {'reck':>5s} {'lost':>5s}  {'walk':>5s} {'quiet':>9s}  T  kind     near and good")
    for s in steps:
        i = s['id']; c, r, l = (T[k][i]['sum'] / 60 for k in ('careful', 'reckless', 'lost')); m = sum(g_[0] for _, g_, _ in T['careful'][i].get('legs', ())); h = ' · '.join(f'{n} {q} {v} m' for n, q, v in nearest(w, s)) if s['pos'] else ''
        if not only or i in only: print(f"  {i:9s}{s['minute']:5.1f} {s['minutes']:5.1f} {c:5.1f} {r:5.1f} {l:5.1f}  {m:4.0f}m {E['careful'].get(i, (0,))[0]:4.0f} {E['lost'].get(i, (0,))[0]:4.0f} {s['tension']:3d}  {s['kind']:8s} {h}")
    sums = {who: sum(t['sum'] for t in T[who].values()) / 60 for who in T}; plan = sum(s['minutes'] for s in steps); mean = sum(sums.values()) / 3
    print(f"  {'sum':14s} {plan:5.0f} {sums['careful']:5.0f} {sums['reckless']:5.0f} {sums['lost']:5.0f}")
    for c in '012345': q = [s['id'] for s in steps if s['id'][1] == c and s['id'][0] == 'c']; print(f"  chapter {c}      {sum(w.by[i]['minutes'] for i in q):5.1f} " + ' '.join(f"{sum(T[k][i]['sum'] for i in q) / 60:5.1f}" for k in T))
    if only: return
    O.head('hunts: he comes in by a door and is heard / he is 8 m away, in sight, and runs. Share that is in a hiding place or out of the room before he has them')
    H = {}
    for s in steps:
        if not s['hunt'] or s['id'] == 'c5.02': continue
        n, k, t, used, holes = H[s['id']] = hunt(w, s); f = lambda m, who: 1 - t[m][who].get('no', 0) / max(1, sum(t[m][who].values())); print(f"  {s['id']:6s} {n:3d} answers  heard: careful {f('heard', 'careful'):4.0%} reckless {f('heard', 'reckless'):4.0%} lost {f('heard', 'lost'):4.0%}   seen: careful {f('seen', 'careful'):4.0%} reckless {f('seen', 'reckless'):4.0%} lost {f('seen', 'lost'):4.0%}   most used: {', '.join(u for u, _ in used[:3])}" + (f"; no answer near {sorted(set(h[1:] for h in holes['seen']))[:3]}" if holes['seen'] else ''))
    for s in steps:
        if s['chase']:
            for lv in LEVEL: m, t, low, got = lap(w, s, lv, 7.); print(f"  {s['id']:6s} chase, 7 m ahead, {lv:8s} {m:4.0f} m in {t:3.0f} s, never nearer than {low:.1f} m" + ('' if got >= 1 else f', CAUGHT after {got:.0%}')); O.say(got >= 1, f"the chase of {s['id']} can be run without stopping ({lv})", f'{low:.1f} m to spare') if got < 1 else None

    O.head('dead ends at night (c2.10): rooms with one way in and out')
    s = w.by['c2.10']; e = [q for q in C.graph(w.g) if q[0] not in s['closed'] and not d['doors'].get(q[0], {}).get('exterior')]; ways = collections.defaultdict(set); inside = collections.Counter(w.room(h['storey'], h['pos'][0], h['pos'][2]) for h in w.hides.values()); hunted = {r for q in steps for r in q['hunt']}
    for n, a, b in e:
        for r in (a, b): ways[r].add(n)
    for n, l in w.g.links(s['closed']).items():
        for q in ('a', 'b'): ways[w.room(l[q]['storey'], l[q]['pos'][0], l[q]['pos'][2])].add(n)
    ends = [r for r, q in d['rooms'].items() if q['night'] != 'shut' and len(ways[r]) == 1 and q['storey'] in 'GFB']
    for r in ends: print(f"  {r:14s} {next(iter(ways[r])):14s} {inside[r]} hiding places" + (', hunted' if r in hunted else ''))
    O.say(not [r for r in ends if r in hunted and not inside[r]], 'a room with a hunt has two ways out, or one and a hiding place', f'{len(ends)} dead ends, {sum(r in hunted for r in ends)} of them hunted')

    O.head('who goes where: rooms entered, and in how many states'); saw = {who: collections.defaultdict(list) for who in T}
    for who in T:
        for s in steps:
            for r in T[who][s['id']].get('rooms', ()): saw[who][r].append(s['id'])
    never = [r for r, q in d['rooms'].items() if q['night'] != 'shut' and not any(saw[k][r] for k in T)]; print('  entered by none of the three:', ', '.join(never) or 'none'); print('  entered only by the lost one:', ', '.join(r for r in d['rooms'] if saw['lost'][r] and not saw['careful'][r] and not saw['reckless'][r]) or 'none')
    sides = {w.room(w.place[a]['storey'], w.place[a]['pos'][0], w.place[a]['pos'][2]) for s in steps for a in s['side']}; idle = [r for r in never if r not in sides]; O.say(not idle, 'every room is on the way or beside it', ', '.join(idle) or f'{len(never)} rooms are only side ways')
    chg = collections.defaultdict(list)
    for s in steps:
        for r in s['changes']: chg[r].append(s['id'])
    weak = []; at = {s['id']: s['minute'] for s in steps}; shut = at['c1.08']      # by day: until Gary closes
    far = collections.defaultdict(set)
    for s in steps:
        for r in s['glimpses']: far[str(d['rooms'][r]['district'])].add(s['id'])
    print(f"  {'district':24s} by day  at night  changed  seen or heard from elsewhere")
    for k, n in d['districts'].items():
        rr = [r for r, q in d['rooms'].items() if str(q['district']) == k]; day, night = ({i for who in T for r in rr for i in saw[who][r] if (at[i] < shut) == q} for q in (True, False)); c = {i for r in rr for i in chg[r] if at[i] >= shut}; early = {i for i in far[k] if at[i] < shut}; print(f"  {n:24s} {len(day):5d} {len(night):9d} {len(c):8d}  {' '.join(sorted(far[k]))}"); weak += [n] if not (day or early) or not night or not c else []
    O.say(not weak, 'each district is met by day (entered, or seen and heard from elsewhere), at night, and once more changed', ', '.join(weak) or 'all eleven')
    blind = [(s['id'], r) for s in steps for r, v in s['glimpses'].items() if 'monitor' in v and not any(c['room'] == r and (c['state'] == 'live' or 'mended' in c['state'] or 'grey' in v) for c in d['cameras'].values())]; O.say(not blind, 'what a monitor shows has a camera', ', '.join(f'{i} {r}' for i, r in blind) or 'all of them')
    main_ = [r for r in ('concourse_g', 'concourse_f', 'entrance', 'bellamys', 'toy_kingdom', 'volthouse', 'coffee', 'playhouse', 'arcade', 'cinema', 'home_floor', 'studio_1996', 'mannequin_storage', 'generator', 'chapel', 'security')]; few = []
    for r in main_: v = sorted({i for who in ('careful', 'lost') for i in saw[who][r]}); print(f"  {r:20s} {len(v):2d} visits, {len(chg[r])} changes: {' '.join(v)}"); few += [r] if len(v) < 3 else []
    O.say(not few, 'each main place is visited three times', 'fewer: ' + ', '.join(few) if few else f'all {len(main_)}')
    L = landmarks(w)
    for r, (n, q) in L.items(): print(f"  {r:12s} " + ', '.join(f"{d['landmarks'][k]['what'] if k in d['landmarks'] else 'one of them'} {v:.0%}" for k, v in q.items()))
    O.say(all(q['any'] >= .7 for r, (n, q) in L.items() if r != 'food_court'), 'from most public places the glass roof, the clock or the lit sign is in view', ', '.join(f"{r} {q['any']:.0%}" for r, (n, q) in L.items()))

    O.head('promises of 13-progression.md'); night = [s for s in steps if s['minute'] >= shut and s['pos']]
    O.say(150 <= plan <= 180 and 150 <= mean <= 180, 'the core run takes 150 to 180 minutes', f"planned {plan:.0f}; careful {sums['careful']:.0f}, reckless {sums['reckless']:.0f}, lost {sums['lost']:.0f}, mean {mean:.0f}")
    off = [(s['id'], s['minutes'], *(round(T[k][s['id']]['sum'] / 60, 1) for k in T)) for s in steps if s['pos'] and not min(T[k][s['id']]['sum'] for k in T) / 60 * .75 - .3 <= s['minutes'] <= max(T[k][s['id']]['sum'] for k in T) / 60 * 1.25 + .3]; O.say(not off, 'each beat lasts what the plan says, within a quarter of the three players', str(off) if off else 'all')
    q = max((E['careful'][i][0], i) for i in E['careful']); O.say(q[0] <= LIMIT, 'no walk without event, view or thought longer than 25 s', f'longest {q[0]:.0f} s in {q[1]}; lost player {max(v[0] for v in E["lost"].values()):.0f} s in {max((v[0], i) for i, v in E["lost"].items())[1]}')
    bad = [s['id'] for s in night if s['tension'] >= 5 and s['id'] not in ('c1.12', 'c4.10', 'c5.03', 'c5.05', 'c5.06', 'c5.07', 'c4.08', 'c4.25') and len(s['hide']) < 2]; O.say(not bad, 'every beat that can frighten names a near and a good place', ', '.join(bad) or 'all')
    kinds = {h['family'] for h in d['hide'].values()} | {'cover', 'pose'}; O.say(len(kinds) >= 8, 'at least eight kinds of hiding', f"{len(kinds)}: {', '.join(sorted(kinds))}"); O.say(len(w.hides) >= 40, '40 or more hiding places', f"{len(d['hide'])} with an inside, {len(d['cover'])} cover")
    sh = {}
    for s in steps:
        if s['hunt'] and s['id'] != 'c5.02': a = w.space(s['closed']); sh[s['id']] = C.shares(w.g, s, a, w.g.flood(a, w.g.snap(a, 'G', 0, 4.5, 1.), w.g.links(s['closed'], ()), down=s['folded']))[0]
    O.say(min(v[1] for v in sh.values()) >= .75 and min(v[3] for v in sh.values()) >= .9, 'two choices within about 8 m in a hunt', 'two within 8 m on ' + ', '.join(f'{i} {v[1]:.0%}' for i, v in sh.items()))
    g1 = min(1 - q[2]['heard']['careful'].get('no', 0) / max(1, sum(q[2]['heard']['careful'].values())) for q in H.values()); g2 = min(1 - q[2]['seen']['careful'].get('no', 0) / max(1, sum(q[2]['seen']['careful'].values())) for q in H.values()); O.say(g1 >= .95 and g2 >= .85, 'whoever knows the room has an answer', f'heard coming {g1:.0%}, already seen {g2:.0%} in the worst hunt')
    same = [(a['id'], b['id'], a['kind']) for a, b in zip(steps, steps[1:]) if a['kind'] == b['kind']]; O.say(not same, 'never the same kind of activity twice in a row', str(same or f"{len({s['kind'] for s in steps})} kinds"))
    print('       ' + ', '.join(f'{k} {v}' for k, v in collections.Counter(s['kind'] for s in steps).most_common())); hid = collections.Counter(w.hides[h]['family'] for s in steps for h in s['hide']); print('       kinds of hiding place next to a task: ' + ', '.join(f'{k} {v}' for k, v in hid.most_common()))
    def gaps(t): t = [t0 for t0 in t]; return max((b - a, a) for a, b in zip(t, t[1:])) if len(t) > 1 else (0, 0)
    new = [s['minute'] for s in steps if s['new']]; q = gaps(new + [steps[-1]['minute']]); O.say(q[0] <= 15.5, 'something new to do or to know every 12 to 15 minutes', f'{len(new)} times, longest gap {q[0]:.1f} min from minute {q[1]:.0f}')
    chd = []; seen_d = set()
    for s in steps:
        r = {str(d['rooms'][x]['district']) for x in T['careful'][s['id']].get('rooms', ()) if x in d['rooms']}
        if r - seen_d or s['changes'] and s['id'] > 'c1.08': chd.append(s['minute'])
        seen_d |= r
    q = gaps(chd + [steps[-1]['minute']]); O.say(q[0] <= 20.5, 'a new or changed district about every 20 minutes', f'longest gap {q[0]:.1f} min from minute {q[1]:.0f}')
    late = []; k = 0
    while k < len(steps):
        if steps[k]['tension'] >= 8 and (k + 1 == len(steps) or steps[k + 1]['tension'] < 8):
            z = next((x for x in steps[k + 1:] if x['tension'] <= 4), None); wait = (z['minute'] if z else steps[-1]['minute'] + 2) - (steps[k]['minute'] + steps[k]['minutes']); late.append((round(wait, 1), steps[k]['id'], z and z['id']))
        k += 1
    print('       after a peak (tension 8 and more), minutes until a rest: ' + ', '.join(f'{b} {a}' + (f' ({c})' if c else '') for a, b, c in late)); O.say(max(late)[0] <= 10, 'a breath after each peak', f'the longest wait is {max(late)[0]} min after {max(late)[1]}')
    ch = {c: [s['id'] for s in steps if s['id'][1:2] == c and s['id'][0] == 'c' and s['choice']] for c in '12345'}; O.say(all(ch.values()), 'at least one decision in each chapter', ', '.join(f'chapter {c}: {len(v)}' for c, v in ch.items()))
    used = [k for k in d['items'] if k not in ('stock_list', 'consignment_note', 'appointment_book', 'crackers', 'fuse_down', 'gauze')]; O.say(12 <= len(used) + 1 <= 16, 'twelve to sixteen tools in the hand', f"{len(used) + 1} with the phone, which he brings; {len(d['items']) - len(used)} more things are only read, eaten, pulled or put on")
    # 13, 7: 17-blood-and-death.md is binding
    B, D = d['blood'], d['deaths']; when = [(at[i], i) for i in B]; q = min((b[0] - a[0], b[1]) for a, b in zip(when, when[1:])); per_ = collections.Counter(i[1] for i in B)
    O.say(when == sorted(when) and 34 <= when[0][0] <= 38 and q[0] >= 8 and per_['3'] == max(per_.values()), 'blood: none by day, first at about minute 36, eight minutes apart, most in chapter 3', f"{len(B)} places, first at {when[0][0]:.0f}, closest {q[0]:.0f} min ({q[1]}); by chapter {', '.join(f'{c}: {v}' for c, v in sorted(per_.items()))}")
    lost = []
    for i, b in B.items():
        s = w.by[i]; line = [p for _, g_, _ in T['careful'][i].get('legs', ()) for p in g_[2]] + [(r['storey'], r['pos'][0], r['pos'][2]) for r in s['route']]; x, z = b['pos'][0], b['pos'][2]; sees = w.sight(b['storey'], s['closed'])
        if b['room'] not in {r['room'] for r in s['route']} and any('monitor' in r['at'] for r in s['route']): ok_ = any(c['room'] == b['room'] and c['state'] == 'live' for c in d['cameras'].values())
        else: ok_ = any(p[0] == b['storey'] and (math.hypot(p[1] - x, p[2] - z) < 1.2 or math.hypot(p[1] - x, p[2] - z) < 4 and w.sees(sees, p[1], p[2], x + (p[1] - x) * .15, z + (p[2] - z) * .15)) for p in line)
        if not ok_: lost.append(i)
    O.say(not lost, 'every trace of blood lies in view of the way of its beat, four metres at most, or on a live camera', ', '.join(lost) or 'all')
    named = {r: n for n, v in D.items() for r in v['rooms']}; can = [i for v in D.values() for i in v['beats']]; odd = [i for i in can if i != 'c5.02' and next(n for n, v in D.items() if i in v['beats']) != named.get(w.by[i]['room'], '1')]
    miss = [s['id'] for s in steps if (s['hunt'] or s['chase']) and s['id'] not in can + d['no_kill']]; O.say(len(D) == 8 and all(v['beats'] for v in D.values()) and len(can) == len(set(can)) and not odd and not miss and min(at[i] for i in can) > 32, 'eight death scenes, each at its place; every hunt has one', f'{len(can)} beats can bring one' if not odd + miss else f'wrong room {odd}, no scene {miss}')
    if docs: agree(w, O, sh, H, T, E, '--write' in sys.argv)
    print(f"\n{len(O.rows)} promises, {len(O.bad)} broken" + (': ' + '; '.join(O.bad) if O.bad else '')); sys.exit(1 if O.bad else 0)
if __name__ == '__main__': main()
