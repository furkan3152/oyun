#!/usr/bin/env python3
"""Walks the whole night on the plan of layout_next.py, before anybody has to build it.

  python3 walk_night.py [layout.json] [--quick] [--docs] [--fresh] [--beats c2.05,c4.21]

Three players take the way written in `steps[].route` (places in order, seconds of hands or scene, what for):
  careful   walks, looks round every new or changed room, crouches in half of a hunted room, prefers the good hiding place, steps back from noise
  reckless  runs until the lungs are empty, looks at nothing, takes what is nearest, dies now and then
  lost      goes the tempting side way first, then room after room to the nearest one not seen yet, until he sees the place or the goal repeats itself (4 minutes, 02 section 0.7)
Ways are floods over the free floor (check_layout.Geo): furniture, walls, glass, the doors that are shut in that beat, stairs, lift, ladders.
Speeds, stamina, sight and the boss's pace are read out of the game's own code, so the two cannot drift apart.
Reports: minutes per beat; longest stretch in which nothing new happens; distance to hiding places; hunts; dead ends; rooms nobody enters; how often a place is
seen and in how many states; repeated activities; and every promise of docs/tasarim/13-progression.md with a yes or a no.
--docs   also compares 02-beat-sheet.md, 14-night-map.md and mall-plan.md with the plan: ids, places, order, minutes, goals, distances, counts.
Ends with exit code 1 when a promise is broken or two files disagree. Writes nothing but a cache of measured ways in the temp folder. One thread."""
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
STEP_LEN, FIGURE = code('Characters/Logic/MannequinBrain.cs', 'StepLength'), code('Characters/Logic/MannequinBrain.cs', 'Speed')
WINDED = .88                                                            # PlayerController.Move: top speed with empty lungs
LEVEL = dict(viewer=(.90, .72, 6.), creator=(1., .76, 5.), lost=(1.08, .82, 4.2))      # ChaseTuning.ByDifficulty, .Speed (near), Savour.Max
WITNESS, SEEN_FAR = 1.1, 9.                                             # PeekyBrain.Chase: climbing in within 1.1 s of being seen, nearer than 9 m, is no hiding

# what a hiding place costs to get into, seconds (02, 0.17 and 14, 7.2: under and ball pit are slow, a rack is quickest)
ENTER = dict(rack=.5, rail=.9, curtain=1., stall=1.4, under=2., box=1.4, locker=1.2, booth=1.1, row=1.2, ballpit=2., sheet=1.2, deaf=1.8, cover=.3)
# assumptions about people, not measured on anybody: seconds of looking round in a room that is new or changed = a + floor / b, at most c; hands slower or faster; share of a hunted way that is crept
MANNER = dict(careful=dict(look=(8, 12, 45), hands=1.2, creep=.5, wait=1.), reckless=dict(look=(1.5, 200, 5), hands=.85, creep=0, wait=.35), lost=dict(look=(6, 20, 30), hands=1.1, creep=.2, wait=.8))
LIMIT = 25.                                                             # 13, 6: no walk without event, view or thought longer than this
REPEAT = 240.                                                           # 02, 0.7: after four minutes the goal says one more concrete noun
HAND_AGAIN = dict(careful=0, reckless=1, lost=0)                        # deaths in a beat that can kill (reckless: one each second such beat)
LAND = {'the glass roof': [('G', 0, 0), ('G', 6, 3), ('G', -6, 3), ('G', 6, -3), ('G', -6, -3), ('F', 0, 0), ('F', 7, 4), ('F', -7, 4), ('F', 7, -4), ('F', -7, -4)]}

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
    def way(w, a_, b_, closed, folded, r=.3):
        """from one place to another: metres on foot, [(link, seconds)], the line itself every half metre"""
        P, Q = ((p['storey'], round(p['pos'][0], 2), round(p['pos'][2], 2)) for p in (a_, b_)); k = (P, Q, tuple(sorted(closed)), tuple(sorted(folded)), r)
        if k in w.memo: return w.memo[k]
        a = w.space(closed, r); s, t = (w.g.snap(a, q[0], q[1], q[2], 1.3) for q in (P, Q)); res = None
        if s is not None and t is not None:
            E = w.ends(a, closed, folded); D = dial(a, NX, s, E, t)
            if D[t] < 1 << 30:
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
class Local:
    """one storey of a hunt on cells of 0.2 m"""
    def __init__(o, w, s):
        rr = [w.d['rooms'][b] for b in s['hunt']]; o.st = rr[0]['storey']; x0, z0, x1, z1 = min(r['rect'][0] for r in rr) - 9, min(r['rect'][1] for r in rr) - 9, max(r['rect'][2] for r in rr) + 9, max(r['rect'][3] for r in rr) + 9
        o.i0, o.k0 = max(0, int((x0 - X0) / CELL)) // 2 * 2, max(0, int((z0 - Z0) / CELL)) // 2 * 2; o.nx, o.nz = (min(NX, int((x1 - X0) / CELL)) - o.i0) // 2, (min(NZ, int((z1 - Z0) / CELL)) - o.k0) // 2
        a = w.space(s['closed'], .3)[w.g.i[o.st] * N:(w.g.i[o.st] + 1) * N].reshape(NZ, NX)[o.k0:o.k0 + 2 * o.nz, o.i0:o.i0 + 2 * o.nx]; o.fine = a; o.a = a.reshape(o.nz, 2, o.nx, 2).any((1, 3)); o.a[[0, -1]] = False; o.a[:, [0, -1]] = False; o.f = o.a.ravel(); o.eye = w.sight(o.st, s['closed'])
    def cell(o, x, z): return int((z - Z0) / CELL - o.k0) // 2 * o.nx + int((x - X0) / CELL - o.i0) // 2
    def at(o, c): k, i = divmod(int(c), o.nx); return X0 + (o.i0 + 2 * i + 1) * CELL, Z0 + (o.k0 + 2 * k + 1) * CELL
    def snap(o, x, z, far=1.4):
        n = int(far / .2); k, i = int((z - Z0) / CELL - o.k0) // 2, int((x - X0) / CELL - o.i0) // 2; best = None
        for dk in range(-n, n + 1):
            for di in range(-n, n + 1):
                if 0 < k + dk < o.nz and 0 < i + di < o.nx and o.a[k + dk, i + di] and (best is None or dk * dk + di * di < best[0]): best = (dk * dk + di * di, (k + dk) * o.nx + i + di)
        return best and best[1]
    def clear(o, p, q):
        """may a body go straight from p to q"""
        n = max(2, int(math.hypot(q[0] - p[0], q[1] - p[1]) / .12)); u = np.linspace(0, 1, n); i = ((p[0] + (q[0] - p[0]) * u - X0) / CELL).astype(int) - o.i0; k = ((p[1] + (q[1] - p[1]) * u - Z0) / CELL).astype(int) - o.k0
        ok = (i >= 0) & (k >= 0) & (i < o.fine.shape[1]) & (k < o.fine.shape[0]); return bool(ok.all() and o.fine[k, i].all())
def hunt(w, s, level='creator', far=8.):
    """he sees the player `far` metres of way off, everywhere in the hunted rooms: who gets into a hiding place unseen, who gets out, who is caught"""
    o = Local(w, s); d = w.d; block = set(s['hunt']); goals = []
    for n, h in w.hides.items():
        if h['storey'] == o.st and (h['zone'] in block or h['room'] in block):
            c = o.snap(h['pos'][0], h['pos'][2])
            if c is not None: goals.append((n, 'good' if h['quality'] == 'good' else 'poor', c, ENTER[h['family']]))
    if 'car_park' in block: goals += [(f'pillar {i}', 'poor', o.snap(c['pos'][0], c['pos'][2] + .8), .3) for i, c in enumerate(d['columns']) if c['storey'] == 'B' and c['pos'][0] > 40]
    for n, a, b in C.graph(w.g):
        if n in d['doors'] and (a in block) != (b in block) and n not in s['closed'] and not d['doors'][n].get('exterior') and b != 'LIFT':
            x = d['doors'][n]; out = b if a in block else a
            if out is None or d['rooms'].get(out, {}).get('night') == 'shut': continue
            r = d['rooms'][out]['rect']; v = (0, .7) if x['axis'] == 'x' else (.7, 0); q = (x['pos'][0] + v[0], x['pos'][2] + v[1]); q = q if r[0] <= q[0] <= r[2] and r[1] <= q[1] <= r[3] else (x['pos'][0] - v[0], x['pos'][2] - v[1]); c = o.snap(*q, .8)
            if c is not None: goals.append((n, 'way out', c, 0.))
    for n, l in w.g.links(s['closed']).items():
        for e in (l['a'], l['b']):
            if e['storey'] == o.st and l['kind'] in ('stairs', 'escalator') and w.room(o.st, e['pos'][0], e['pos'][2]) in block: c = o.snap(e['pos'][0], e['pos'][2]); goals.append((n, 'way out', c, 0.)) if c is not None else None
    F = [dial(o.f, o.nx, g[2]) for g in goals]; pts = []
    for b in block:
        r = d['rooms'][b]['rect']; pts += [c for x in np.arange(r[0] + 1.2, r[2], 2.6) for z in np.arange(r[1] + 1.2, r[3], 2.6) for c in [o.cell(x, z)] if o.f[c] and w.room(o.st, x, z) == b]
    if len(pts) > 70: pts = pts[::max(1, len(pts) // 70)]
    res = {}; stuck = collections.Counter(); dead = []
    for who in ('careful', 'reckless', 'lost'):
        tally = collections.Counter(); used = collections.Counter(); times = []
        for S in pts:
            DS = dial(o.f, o.nx, S); ring = np.flatnonzero((np.abs(DS - far * 50) < 10) & o.f)
            if not len(ring): continue
            for H in ring[[0, len(ring) // 3, 2 * len(ring) // 3]]:
                r = chase(w, o, goals, F, S, H, DS, who, level); tally[r[0]] += 1; used[r[1]] += 1; times.append(r[2])
                if r[0] == 'caught' and who == 'careful': x, z = o.at(S); dead.append((x, z))
        res[who] = (tally, used, np.mean(times) if times else 0)
    return goals, res, dead
def chase(w, o, goals, F, S, H, DS, who, level):
    pos = o.at(S); trail = [o.at(c) for c in back(DS, o.nx, o.f, H)][::-1]; boss = trail[0]; k = 0; DH = dial_cached(o, H); tried = set(); t = 0.; v = 0.; unseen = 0.; lungs = 1.; winded = False; rest = 9.; cell = S; dt = .1
    def pick(cell, bc):
        near = sorted((F[i][cell] / 50, i) for i in range(len(goals)) if i not in tried and F[i][cell] < 1 << 30); free = [(m, i) for m, i in near if F[i][bc] / 50 > m + .8]      # he does not run through him
        if who == 'careful':
            for want in ('good', 'poor', 'way out'):
                c = [(m, i) for m, i in free if goals[i][1] == want and m < (14 if want == 'good' else 10)]
                if c: return c[0][1]
        if who == 'lost':
            c = [(m, i) for m, i in free if w.sees(o.eye, *o.at(cell), *o.at(goals[i][2]))]
            if c: return c[0][1]
        return free[0][1] if free else near[-1][1] if near else None
    g_ = pick(S, H); react = .5; path = []; enter = -1.
    if g_ is None: return 'caught', None, 0.
    path = [o.at(c) for c in back(F[g_], o.nx, o.f, cell)][::-1]; j = 0
    while t < 45:
        t += dt
        # the player
        if react > 0: react -= dt; speed = 0.
        elif enter >= 0: speed = 0.; enter += dt
        else:
            run = not winded and lungs > 0
            if run: rest = 0; lungs -= dt / (RUN_S * 1.0); winded = lungs <= 0; speed = RUN
            else: speed = WALK * WINDED; rest += dt; lungs = min(1, lungs + (dt / REST_S if rest > REST_WAIT else 0)); winded = winded and lungs < WIND
            left = speed * dt
            while left > 0 and j < len(path) - 1:
                q = path[j + 1]; h = math.hypot(q[0] - pos[0], q[1] - pos[1])
                if h <= left: left -= h; pos = q; j += 1
                else: pos = (pos[0] + (q[0] - pos[0]) / h * left, pos[1] + (q[1] - pos[1]) / h * left); left = 0
            if math.hypot(trail[-1][0] - pos[0], trail[-1][1] - pos[1]) > .15: trail.append(pos)
        # he follows the line, and cuts every corner he can see round
        for _ in range(12):
            n = min(len(trail) - 1, k + 6)
            if n > k and o.clear(boss, trail[n]): k = n
            else: break
        gap = math.hypot(trail[k][0] - boss[0], trail[k][1] - boss[1]) + sum(math.hypot(trail[i + 1][0] - trail[i][0], trail[i + 1][1] - trail[i][1]) for i in range(k, len(trail) - 1))
        seen = w.sees(o.eye, *boss, *pos) and math.hypot(boss[0] - pos[0], boss[1] - pos[1]) < 30; unseen = 0 if seen else unseen + dt; top = boss_speed(level, gap); v = min(top, v + ACCEL * dt); left = v * dt
        while left > 0 and k < len(trail):
            q = trail[k]; h = math.hypot(q[0] - boss[0], q[1] - boss[1])
            if h <= left:
                left -= h; boss = q
                if k == len(trail) - 1: break
                a, b = (q[0] - boss[0], q[1] - boss[1]), (trail[k + 1][0] - q[0], trail[k + 1][1] - q[1]); k += 1
            else: boss = (boss[0] + (q[0] - boss[0]) / h * left, boss[1] + (q[1] - boss[1]) / h * left); left = 0
        if gap < REACH and seen and enter < goals[g_][3] and t > .6: return 'caught', goals[g_][0], t
        if enter < 0 and j >= len(path) - 1 and react <= 0:
            kind = goals[g_][1]
            if kind == 'way out': return 'got out', goals[g_][0], t
            if unseen >= WITNESS - goals[g_][3] or gap > SEEN_FAR: enter = 0.
            else:      # he is watching: on to the next
                tried.add(g_); c = o.snap(*pos, 1.); bc = o.snap(*boss, 1.); g2 = pick(c, bc) if c is not None and bc is not None else None
                if g2 is None: enter = 0.
                else: g_ = g2; path = [pos] + [o.at(q) for q in back(F[g_], o.nx, o.f, c)][::-1]; j = 0
        if enter >= goals[g_][3] and goals[g_][1] != 'way out': return ('hidden' if unseen >= WITNESS or gap > SEEN_FAR else 'pulled out'), goals[g_][0], t
    return 'still running', goals[g_][0], t
def dial_cached(o, c): return None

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
