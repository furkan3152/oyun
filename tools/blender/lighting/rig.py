"""Reads lighting.json the way the engine should: which lamps burn in a beat or state, with their colours. Used by check.py and render.py."""
import json, math, os
from field import lin
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')); FILE = ROOT + '/game/Assets/StreamingAssets/lighting.json'
def load(p=FILE): return json.load(open(p))
def light(J, i, level=1.):
    """a story lamp as {pos, dir, i, range, angle, inner, col}"""
    l = J['lamps'][i]; q = dict(id=i, room=l['room'], fit=l['fit'], pos=l['pos'], i=l['intensity'] * level, range=l['range'], col=lin(l['hex']), hex=l['hex'], shadow=l.get('shadow', False), shaft=l.get('shaft', 0))
    if l.get('angle'): d = [a - b for a, b in zip(l['aim'], l['pos'])]; n = math.hypot(*d) or 1; q.update(dir=[v / n for v in d], angle=l['angle'], inner=l['inner'])
    return q
def of(J, state, z, b=None):
    "factors and gangs of a zone; a beat may take a ceiling over"
    r = J['resolved'][state][z]; o = (J['beats'][b].get('zones') or {}).get(z) if b else None; return {**r, 'branches': [], **o} if o else r
def pools(J, state, rooms, eye=None, cap=None, b=None):
    """ceiling lamps that burn as realtime pools: gangs of the zone, or a branch of the street. Nearest first, never more than pool_max"""
    out = []; s = J['states'][state]
    for z in rooms:
        if z not in J['zones']: continue
        q, r = J['zones'][z], of(J, state, z, b)
        if r['main'] >= 1: continue
        f = J['fittings'][q['fit']]
        for k, l in enumerate(q['lamps']):
            if l['g'] in r['gangs'] or l.get('b') in r.get('branches', []): out.append(dict(id=f'{z}#{k}', room=z, fit=q['fit'], pos=l['p'], i=f['intensity'], range=f['range'], col=lin(f['hex']), hex=f['hex'], shadow=False, shaft=0, gang=l['g'], **(dict(dir=[0, -1, 0], angle=f['angle'], inner=f['inner']) if f['form'] == 'spot' else {})))
    if eye: out.sort(key=lambda l: math.dist(l['pos'], eye))
    n = s['pool_max'] if cap is None else cap; return out[:n]
def heads(J, state, rooms, eye=None):
    v = J['states'][state]['battery']['heads']; f = J['fittings']['twin_head']
    if not v: return []
    H = [dict(id=i, room=h['room'], fit='twin_head', pos=h['pos'], dir=h['dir'], i=f['intensity'] * v, range=f['range'], angle=f['angle'], inner=f['inner'], col=lin(f['hex']), hex=f['hex'], shadow=False, shaft=0) for i, h in J['heads'].items() if h['room'] in rooms]
    if eye: H.sort(key=lambda l: math.dist(l['pos'], eye))
    return H[:8]
def beat(J, b, state=None, eye=None):
    """every realtime lamp of a beat"""
    e = J['beats'][b]; st = state or e['state']; L = [light(J, i, v) for i, v in e['lamps'].items()]
    for l in L: l['shadow'] = l['id'] in e['shadow']
    return L + pools(J, st, e['see'], eye, None, b) + heads(J, st, e['see'], eye)
