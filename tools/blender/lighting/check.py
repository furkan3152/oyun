"""lighting.json against the layout, the beat sheet and the laws of light.   python3 check.py [lighting.json] | --selftest | --field (print the light on the floors)"""
import copy, json, math, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import rig, make, field
from field import lin, hue
LAY = json.load(open(make.LAYOUT)); W = field.Walls(LAY); ROOMS = LAY['rooms']; PROPS = {p['id']: p for p in LAY['props']}
NIGHT = lambda s: not s['circuits'].get('main', 0) == 1 and s['title'] not in ('14 June 1996', 'His room')
WARM_OK = {'candle', 'candle_group', 'set_lamp', 'salon_lamp', 'globe', 'night_light', 'bare_bulb', 'pull_cord', 'stage', 'follow_spot', 'door_gap', 'street_lamp', 'phone_screen', 'hand_lamp', 'cage_lamp', 'dome', 'pendant', 'standby'}
COVER = dict(box=.10, locker=.12, curtain=.10, booth=.08, stall=.30, sheet=.55, rack=.50, row=.65, under=.40, deaf=.35, rail=.40, ballpit=.30, cover=.7)
def inside(p, r, m=0.): return r['rect'][0] - m <= p[0] <= r['rect'][2] + m and r['rect'][1] - m <= p[2] <= r['rect'][3] + m
def source(l):
    """the place of the thing one can point at, or None. (point, allowed distance)"""
    k, _, n = l['source'].partition(':')
    if k == 'prop': p = PROPS.get(n); return p and (p['pos'], 3.2)
    if k == 'door': d = LAY['doors'].get(n); return d and (d['pos'], 60 if l['fit'] in ('sun', 'headlight') else 12)
    if k == 'window':
        w = LAY['windows'].get(n); return w and ([(w['rect'][0] + w['rect'][2]) / 2, (w['y0'] + w['y1']) / 2 + {'B': -5, 'G': 0, 'F': 5}.get(w['storey'], 0) * (w['y0'] < 5 and w['storey'] == 'F' or w['storey'] == 'B' and w['y0'] > 0), (w['rect'][1] + w['rect'][3]) / 2], 5)
    if k == 'anchor': a = LAY['anchors'].get(n); return a and (a['pos'], 60 if n == 'roof_edge' else 14 if n == 'ew_mid' else 6.5)
    if k == 'hide': a = LAY['hide'].get(n); return a and (a['pos'], 4)
    if k == 'light': a = LAY['lights'].get(n); return a and (a['fittings'][0], 6)
    if k == 'hole': return ([0, {'skylight': 13, 'glass_floor': 0}[n], 0], 11) if n in ('skylight', 'glass_floor') else None
    return None
def gap(a, R): return min(max(a[0] - r[2], r[0] - a[2], 0) + max(a[1] - r[3], r[1] - a[3], 0) for r in R)
def hide_light(J, b, h, lamps):
    """(light on the body, light on the floor before it), covers counted"""
    q = HIDE[h]; x, y, z = q['pos']; a = math.radians(q['yaw']); f = (x - math.sin(a) * 1.3, y + .02, z - math.cos(a) * 1.3); L = [l for l in lamps if l['id'] not in ('torch', 'phone_torch', 'phone_screen')]
    fl = field.total(L, f, W); bo = field.total(L, (x, y + min(q.get('eye', 1.2), 1.5) * .7, z), W, None) * COVER.get(q['family'], .5); return bo, fl
def check(J):
    E, n = [], [0]
    def t(ok, *m): n[0] += 1; ok or E.append(' '.join(str(x) for x in m))
    F, Z, S, A = J['fittings'], J['zones'], J['states'], J['lamps']
    # rooms and ceiling lamps
    t(set(Z) == set(ROOMS), 'zones differ from the layout:', set(Z) ^ set(ROOMS))
    for z, q in Z.items():
        r = ROOMS.get(z)
        if not r: continue
        t(q['circuit'] == r['circuit'], z, 'circuit', q['circuit'], 'layout says', r['circuit']); t(q['fit'] in F, z, 'unknown fitting'); t(str(r['district']) in J['districts'], z, 'district'); t(0 <= q['bake']['main'] <= .7 and q['bake']['emer'] <= .06, z, 'bake target'); t(bool(q['lamps']) or q['ceiling'] in ('shut', 'none'), z, 'has no lamp and does not say why')
        for l in q['lamps']: t(inside(l['p'], r, .35) and r['y'] + (1.2 if r['style'] == 'attic' else 1.4) < l['p'][1] <= r['y'] + r['h'] + .35, z, 'lamp outside its room', l['p']); t(l['g'] in range(6), z, 'gang'); t('b' not in l or 'main/' + l['b'] in {c for s in S.values() for c in s['circuits']}, z, 'branch nobody feeds', l.get('b'))
        if q['ceiling'] == 'circuit' and q['switch'] == 'always' and len(q['lamps']) >= 6: g = sum(l['g'] == 0 for l in q['lamps']) / len(q['lamps']); t(.08 <= g <= .28, z, f'night share {g:.2f}, one in six wanted')
    # states
    C = set(J['circuits'])
    for k, s in S.items():
        for c, v in s['circuits'].items(): t(c in C or c.split('/')[0] in C and c.split('/')[1] in J['circuits'][c.split('/')[0]].get('branches', {}), k, 'unknown circuit', c); t(0 <= v <= 1, k, c, 'level')
        p = s['post']; t(-.5 <= p['postExposure'] <= 1.8, k, 'exposure'); t(p['bloomIntensity'] <= .3, k, 'bloom'); t(p['vignette'] <= .32, k, 'vignette'); t(p['grain'] <= .32, k, 'grain'); t(abs(p['contrast']) <= 20 and abs(p['saturation']) <= 20, k, 'contrast or saturation'); t(p['tonemapping'] == 'AgX', k, 'tonemapping'); t(s['fog']['density'] <= .025, k, 'fog'); t(s['engine_preset'] in ('Open', 'ClosedNight', 'Blackout', 'Generator', 'Flashback1996', 'FakeMorning'), k, 'preset')
        a = lin(s['ambient']['sky']) @ [.2126, .7152, .0722]; t(a <= (.0165 if NIGHT(s) else .3) + (.03 if 'dawn' in k or k == 'roof_night' else 0), k, f'ambient {a:.3f} is a hidden fill'); t(s['unsteady'] <= .04, k, 'unsteady')
        for z, q in Z.items(): t(J['resolved'][k].get(z) == make.resolve(s, q, z), k, z, 'resolved table does not follow the rule')
        if NIGHT(s): t(all(J['resolved'][k][z]['main'] <= .2 for z, q in Z.items() if q['kind'] in ('public', 'shop', 'home', 'wing')), k, 'public rooms evenly lit at night')
    # lamps
    for i, l in A.items():
        t(l['fit'] in F, i, 'unknown fitting', l['fit']); t(l['room'] in ROOMS or l['room'] in ('*', 'bedroom'), i, 'room', l['room'])
        if l['source'].startswith('actor:'): t(l['source'][6:] in ('player', 'gary', 'officer_1', 'officer_2'), i, 'actor'); t(l.get('follow'), i, 'does not follow')
        elif l['source'].startswith('carry:'): t(l.get('follow') == l['source'][6:] and l['room'] == '*', i, 'is not where the thing is')
        elif l['source'].startswith('fx:'):
            z = l['source'][3:]; t(z in Z and z == l['room'], i, 'fixture room', z)
            if z in Z:
                P = [q['p'] for q in Z[z]['lamps']] + [r[2:5] for r in make.OLD.get(z, []) if r[1] == 'm']; t(any(math.hypot(p[0] - l['pos'][0], p[2] - l['pos'][2]) < 2.6 for p in P), i, 'no fitting of the plan near', l['pos'])
        elif l['source'].startswith('set:'): t(l['room'] == 'bedroom', i, 'set')
        else: s = source(l); t(s is not None, i, 'source does not exist', l['source']); s and t(math.dist(s[0], l['pos']) <= s[1], i, f'{math.dist(s[0], l["pos"]):.1f} m from its source', l['source'])
        if l['room'] in ROOMS and l['fit'] not in ('moon', 'sky_glass', 'sun', 'street_lamp', 'headlight') and not l['source'].startswith('actor:'): r = ROOMS[l['room']]; t(inside(l['pos'], r, 1.5 if l['source'].startswith('door:') else .7) and r['y'] - (1.7 if r['storey'] == 'C' else .2) <= l['pos'][1] <= r['y'] + r['h'] + .4, i, 'outside its room', l['pos'])
        t(0 < l['intensity'] <= (30000 if i.startswith('sun') else 1500) and 0 < l['range'] <= 120, i, 'intensity or range'); t(l.get('angle', 90) >= l.get('inner', 0), i, 'cone')
        h, s = hue(l['hex']); red = (h < 12 or h > 345) and s > .6; t(not red or l['fit'] == 'rec_led', i, 'is red'); t(not (46 < h < 68 and s > .55), i, 'is yellow')
    # beats
    steps = {s['id'] for s in LAY['steps']}; have = set()
    for b in J['beats']: have |= {f'{b[:2]}.{i:02d}' for i in range(int(b[3:5]), int(b[6:]) + 1)} if '-' in b else {b}
    t(steps - {x for x in steps if x.startswith('end')} <= have | {'ending'} | {b for b in J['beats']}, 'beats without light:', sorted(steps - have - {'ending'} - set(J['beats']))); t({'end.3', 'end.4', 'end.5', 'end.6', 'end.7'} <= set(J['beats']), 'five endings')
    for b, e in J['beats'].items():
        t(e['state'] in S, b, 'state'); s = S[e['state']]; t(all(z in ROOMS or z == 'bedroom' for z in e['see']), b, 'rooms'); t(e['key'] in e['lamps'], b, 'key lamp is off', e['key'])
        for i in e['lamps']: t(i in A, b, 'unknown lamp', i); i in A and t(A[i]['room'] in e['see'] + e['glow'] or A[i]['room'] == '*', b, i, 'burns in a room nobody sees', A[i]['room'])
        for z, o in (e.get('zones') or {}).items(): t(z in e['see'] + e['glow'] and 0 <= o['main'] <= 1 and set(o['gangs']) <= set(range(6)), b, z, 'takes over a ceiling nobody sees')
        for z in e['glow']: t(z == 'bedroom' or gap(ROOMS[z]['rect'], [ROOMS[v]['rect'] for v in e['see'] if v in ROOMS]) < 1.5, b, z, 'glows from a room that does not touch')
        for f in ('silhouette', 'eye', 'walk', 'hide', 'change'): t(len(e[f]) > 2, b, f, 'empty')
        if not all(i in A for i in e['lamps']): continue
        L = rig.beat(J, b); t(len(L) <= J['budget']['realtime_visible'], b, len(L), 'realtime lamps'); t(len(e['shadow']) <= 4 and set(e['shadow']) <= set(e['lamps']), b, 'shadow casters', e['shadow'])
        if NIGHT(s) and not b.startswith('end') and s['title'] not in ('First blue', 'One spot'):
            for i in e['lamps']:
                h, sa = hue(A[i]['hex'])
                if 14 < h < 45 and sa > .80: t(A[i]['fit'] in WARM_OK, b, i, 'warm like home, after closing')
    # way forward: from every point of the route one lamp or lit floor must be in sight
    for st in LAY['steps']:
        e = J['beats'].get(st['id'])
        if not e or not st['route']: continue
        L = [l for l in rig.beat(J, st['id']) if l['id'] not in ('torch', 'phone_torch', 'phone_screen')]; signs = [x['pos'] for x in LAY_SIGNS]
        for p in st['route']:
            a = p.get('pos')
            if not a or p.get('room') not in e['see'] or rig.of(J, e['state'], p['room'], st['id'])['main'] >= .3: continue
            q = [a[0], a[1] + 1.6, a[2]]; ok = any(math.dist(q, l['pos']) < 34 and W.clear(q, l['pos']) for l in L) or field.total(L, (a[0], a[1] + .02, a[2]), W) > .01 or any(math.dist(q, x) < 22 and W.clear(q, x) for x in signs); t(ok, st['id'], p['at'], 'no light in sight from here')
    # hiding places
    for st in LAY['steps']:
        e = J['beats'].get(st['id'])
        if not e or not st['hunt'] or len(st['hide']) < 2 or not NIGHT(S[e['state']]): continue
        L = rig.beat(J, st['id']); Q = {h: hide_light(J, st['id'], h, L) for h in st['hide']}
        for h, (bo, fl) in Q.items():
            good = HIDE[h]['quality'] == 'good'; t(not good or bo <= max(.05, .5 * fl), st['id'], h, f'is called good, but the light finds the body: {bo:.3f}, floor before it {fl:.3f}')
        go, po = [v for h, v in Q.items() if HIDE[h]['quality'] == 'good'], [v for h, v in Q.items() if HIDE[h]['quality'] == 'poor']
        if go and po and max(v[0] for v in go) > .02: t(min(v[0] for v in go) <= max(v[0] for v in po) + .002, st['id'], 'the good place is brighter inside than the poor one', Q)
    # sequences
    for k, q in J['sequences'].items():
        T = [x[0] for x in q['steps'] if isinstance(x[0], (int, float))]; t(all(b - a >= J['budget']['flash_gap'] or b == a for a, b in zip(T, T[1:])), k, 'steps closer than the flash gap'); t(k == 'first_light' or T == sorted(T), k, 'out of order'); t(re.match(r'(c\d|end)', q['beat']), k, 'beat')
    t(J['budget']['flash_gap'] >= .36, 'flash gap'); return E, n[0]
LAY_SIGNS = LAY['safety']['exit_signs']
HIDE = {**{k: dict(LAY['anchors'][k], family='cover', quality='poor') for k in LAY['cover']}, **LAY['hide']}
def selftest():
    J0 = rig.load(); base = set(check(J0)[0]); bad = 0
    def m(f): J = copy.deepcopy(J0); f(J); return J
    def r(**k): return k
    T = [('red lamp', 'is red', lambda J: J['lamps']['last_lamp'].update(hex='#ff2010')), ('yellow lamp', 'is yellow', lambda J: J['lamps']['vend_g'].update(hex='#ffe81c')), ('home warmth in the street', 'after closing', lambda J: J['lamps']['last_lamp'].update(hex='#ff8a25')), ('lamp without a source', 'source does not exist', lambda J: J['lamps']['vend_g'].update(source='prop:nothing')), ('lamp far from its source', 'm from its source', lambda J: J['lamps']['vend_g'].update(pos=[-20, 1.2, 0])), ('lamp in another room', 'outside its room', lambda J: J['lamps']['cart_archive'].update(pos=[-8, -3.9, 21])),
         ('five shadows', 'shadow casters', lambda J: J['beats']['c2.07'].update(shadow=['cab_a', 'cab_b', 'cab_c', 'cab_d', 'cab_e'])), ('thirty lamps', 'realtime lamps', lambda J: J['states']['generator'].update(pool_max=60)), ('missing beat', 'beats without light', lambda J: J['beats'].pop('c3.02')), ('missing room', 'zones differ', lambda J: J['zones'].pop('archive')), ('wrong circuit', 'layout says', lambda J: J['zones']['arcade'].update(circuit='main')), ('unknown circuit', 'unknown circuit', lambda J: J['states']['cut']['circuits'].update(magic=1)), ('hidden fill', 'hidden fill', lambda J: J['states']['cut']['ambient'].update(sky='#404a60')),
         ('evenly lit night', 'evenly lit', lambda J: J['resolved']['closed_night']['concourse_g'].update(main=.6)), ('strobe', 'flash gap', lambda J: J['sequences']['blackout']['steps'].insert(1, [.1, 'rows', 0, ''])), ('key lamp off', 'key lamp is off', lambda J: J['beats']['c2.06']['lamps'].pop('last_lamp')), ('too much bloom', 'bloom', lambda J: J['states']['day']['post'].update(bloomIntensity=.8)), ('lamp above the ceiling', 'lamp outside its room', lambda J: J['zones']['arcade']['lamps'][0].update(p=[20, 12, -18])), ('one gang for all', 'one in six', lambda J: [l.update(g=0) for l in J['zones']['concourse_g']['lamps']]),
         ('light inside a good hide', 'the light finds the body', lambda J: J['lamps']['gen_work_1'].update(pos=HOT, aim=[HOT[0], HOT[1] - 1, HOT[2]], intensity=90, range=20) or J['beats']['c3.07']['lamps'].update(gen_work_1=1)), ('way without light', 'no light in sight', lambda J: (J['lamps']['cart_archive'].update(range=.2, pos=[-28.8, -4.9, 23.8]), J['lamps']['archive_desk'].update(range=.2, pos=[-11.2, -4.9, 23.8]), J['lamps']['archive_table'].update(range=.2, pos=[-11.3, -4.9, 23.8]), LAY_SIGNS.clear())), ('ceiling taken over from elsewhere', 'nobody sees', lambda J: J['beats']['c4.02'].update(zones={'arcade': dict(main=0, gangs=[])})), ('text gone', 'empty', lambda J: J['beats']['c3.05'].update(eye=''))]
    h = LAY['hide']['hide_gen_grate']['pos']; HOT = [h[0] + .1, h[1] + 1.1, h[2] + .1]; signs = list(LAY_SIGNS)
    for k, want, f in T:
        d = [x for x in check(m(f))[0] if x not in base]; LAY_SIGNS[:] = signs; hit = next((x for x in d if want in x), None); print(f'{"found " if hit else "MISSED"} {k}: {(hit or str(d[:1]))[:120]}'); bad += not hit
    print(f'{len(T) - bad} of {len(T)} planted faults found')
    return bad
def floors(J):
    """light on the floor of every beat's first room: is there a pool, is there a gap?"""
    import numpy as np
    for b, e in J['beats'].items():
        z = e['see'][0]
        if z not in ROOMS: continue
        r = ROOMS[z]; L = [l for l in rig.beat(J, b) if l['id'] not in ('torch', 'phone_torch')]; x = np.arange(r['rect'][0] + .7, r['rect'][2], max(1., (r['rect'][2] - r['rect'][0]) / 26)); y = np.arange(r['rect'][1] + .7, r['rect'][3], 1.2); v = np.array([[field.total(L, (a, r['y'] + .02, c), W) for a in x] for c in y]) + rig.of(J, e['state'], z, b)['main'] * J['zones'][z]['bake']['main']; print(f"{b:8s} {z:18s} lamps {len(L):2d}  dark {np.mean(v < .02):.2f}  pool {np.mean(v > .15):.2f}  p50 {np.median(v):.3f} p95 {np.percentile(v, 95):.2f} max {v.max():.2f}")
if __name__ == '__main__':
    a = sys.argv[1:]
    if '--selftest' in a: sys.exit(selftest())
    J = rig.load(next((x for x in a if x.endswith('.json')), rig.FILE))
    if '--field' in a: floors(J); sys.exit()
    E, n = check(J); print('\n'.join(E)); print(f'{n} checks, {len(E)} wrong'); sys.exit(bool(E))
