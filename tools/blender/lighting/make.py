"""design.py + beats.py + the layout -> game/Assets/StreamingAssets/lighting.json.   python3 make.py [layout.json] [out.json]"""
import json, math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, '..', '..', '..')); sys.path.insert(0, HERE)
import design as D, beats as B
from field import kelvin, hexof, lin
LAYOUT = os.environ.get('OW_LAYOUT', ROOT + '/game/Assets/StreamingAssets/layout.json'); OUT = ROOT + '/game/Assets/StreamingAssets/lighting.json'
OLD = json.load(open(HERE + '/old_rooms.json')); ENV = ROOT + '/game/Assets/Art/Env/manifest.json'
# ---- which lamp of the ceiling belongs to whom. Gang 0 is the night circuit (one in six), 0 and 1 the engine (a third), all of them the mains
STREET = {'concourse_g': [(-19, -11.2, 1, 'street_a'), (-28, 11.1, 0, 'street_a'), (2.5, 11.1, 1), (12, 11.1, 0), (22.7, -4.6, 0), (-13.4, -11.1, 0, 'street_a'), (-22.7, 4.6, 1, 'street_a'), (5, -11.2, 2), (25, -11.2, 1), (24, 11.1, 1), (-25, -11.2, 2), (-3, -11.2, 0), (17, -11.2, 3), (-24, 11.1, 3), (-20, 11.1, 4), (-2.5, 11.1, 4), (13.4, 11.1, 5), (13.4, -11.1, 5), (-22.7, -4.6, 2), (22.7, 4.6, 3), (-13.4, 11.1, 5)],
          'concourse_f': [(-20, -11.2, 0, 'gallery_c'), (5, -11.2, 0), (25, -11.2, 0, 'gallery_b'), (9, 11.1, 0), (-20.4, 4.4, 0), (17, -11.2, 1, 'gallery_b'), (-3, -11.2, 1), (-11.8, 3, 1), (20.8, 4.4, 1), (24, 11.1, 1), (-26, -11.2, 2), (-14.5, -11.2, 2, 'gallery_c'), (13.4, -11.1, 3), (2, 11.1, 3), (13, 11.1, 4), (18, 11.1, 5), (29, 11.1, 2), (-20.4, -4.4, 4), (20.8, -4.4, 5), (11.8, 3, 3), (-11.8, -3, 5), (11.8, -3, 2), (-13.4, 11.1, 4), (-13.4, -11.1, 3)]}
CEIL = dict(concourse_g=4.37, concourse_f=9.37)
FIT = dict(public='downlight', shop='track', play='globe', home='track', service='batten', store='dome', hall='track', chapel='candle', studio='stage', wing='pendant', park='bay', attic='cage_lamp', roof='moon')
# ceilings that do not follow their circuit once the mall is shut: the site switch of the wing is off, the lofts are lit from below, Home burns set lamps only, Level P wakes over whoever moves
CEILING = dict(wing='dead', attic='hand', home='hours', park='motion', roof='none', studio='story', chapel='none'); SHUT = {'closed_shop_a', 'closed_shop_b', 'meter_room', 'mgmt', 'ew_vacant', 'ew_keys', 'ew_bank'}
FIT_STYLE = dict(arcade='track', fitting='downlight', coffee='downlight', stairs='bulkhead', security='troffer', office='panel', staff='panel', firstaid='panel', restroom='downlight', lobby='panel', plant='batten', stock='batten', workshop='batten', trailer='batten', toys='track', electronics='troffer', salon='downlight', portrait='track', pets='batten', travel='panel', home_stairs='globe', closed='batten', service='batten')
SECTION = {'1': ('WEST', 'EAST'), '2': ('WEST', 'EAST'), '3': ('WEST', 'EAST'), '4': ('UPPER',) * 2, '5': ('UPPER',) * 2, '6': ('BELOW',) * 2, '7': ('BELOW',) * 2, '8': ('BELOW',) * 2, '9': ('EAST',) * 2, '10': ('BELOW',) * 2, '11': ('UPPER',) * 2}
def r2(v): return [round(float(x), 2) for x in v]
def model_fittings(z):
    """ceiling lamps of an old room model: spots and tubes that hang near the ceiling, merged when closer than a metre"""
    P = []
    for r in OLD.get(z, []):
        if r[1] != 'm' or (r[0] == 'A' and r[6] > -.5 and not z.startswith('stairs')): continue
        p = r[2:5]
        if r[8] < (4 if z == 'cinema' else 9) or any(math.dist(p, q) < 1.2 for q in P): continue
        P.append(p)
    return P
def gangs(P, night):
    """spread the gangs: neighbours never share one"""
    order = sorted(range(len(P)), key=lambda i: (round(P[i][0] + P[i][2] * .37, 1), P[i][2])); out = [None] * len(P); seq = [2, 0, 3, 1, 4, 5]
    for k, i in enumerate(order): out[i] = seq[k % 6]
    if night and 0 not in out and out: out[order[len(order) // 2]] = 0
    return out
# where the one lamp in six hangs that burns all night, for rooms in which even steps would look like a plan: x, z of the fitting, gang
NIGHT_LAMPS = {'svc_g_n': [(6, -25.5, 0), (22.67, -25.5, 1), (28.22, -25.5, 1)],        # one pool in the middle of forty-seven metres, the west end black; with the engine two more at the east end only
               'svc_f_n': [(-17.45, -25.5, 0), (-11.75, -25.5, 1), (28.15, -25.5, 1)], 'svc_b_n': [(-7.38, -25.5, 0), (3.12, -25.5, 1)],
               'home_stairs': [(-19.32, -28.5, 0), (-22.75, -25.5, 0)]}        # one globe half way up, one at the foot on the other side: he sees where the steps begin
# rooms of the first mall: two neighbours change their gang, because the second one has a lamp one can see and the first hangs out of sight behind a board
SWAP = {'bellamys': ((-18.0, -23.76), (-17.58, -22.68)), 'playhouse': ((1.0, -21.68), (-1.0, -20.6)), 'food_court': ((-5.6, 22.5), (-4.0, 21.6))}
def seat(z, P, G, env):
    """the plan spreads its lamps evenly, the room has its own ceiling: every lamp of a new room moves into the nearest real fitting. What stays without one is dark there: a dead tube, a bare hook, a beam. Rooms of the first mall were measured from their models and stay as they are"""
    F = env.get(z, {}).get('fixtures', []); F = [f['pos'] for f in F if f['layer'] != 'emer'] or [f['pos'] for f in F if f['layer'] == 'emer'][:len(P)]; Q = []
    for f in F:
        if all(math.dist(f, q) > .3 for q in Q): Q.append(f)
    if not Q or not P: return P, G
    out = [None] * len(Q); free = set(range(len(P)))
    for d, i, k in sorted((math.hypot(q[0] - p[0], q[2] - p[2]), i, k) for i, q in enumerate(Q) for k, p in enumerate(P)):
        if out[i] is None and k in free: out[i] = G[k]; free.discard(k)
    rest = iter([2, 5, 3, 4, 1] * len(Q)); out = [next(rest) if g is None else g for g in out]
    if z in NIGHT_LAMPS:
        want = NIGHT_LAMPS[z]; out = [next((g for x, y, g in want if math.hypot(q[0] - x, q[2] - y) < .5), g if g > 1 else 2 + i % 4) for i, (q, g) in enumerate(zip(Q, out))]; assert len(want) == sum(g < 2 for g in out), (z, 'a night lamp has no fitting')
    most = max(1, int(.28 * len(Q))) if len(Q) >= 6 else len(Q); zero = [i for i, g in enumerate(out) if g == 0]
    for i in zero[most:]: out[i] = 1
    if 0 in G and not zero: out[len(Q) // 2] = 0
    return [list(q) for q in Q], out
def build(L, env=None):
    env = json.load(open(ENV))['zones'] if env is None else env
    J = dict(version=1, about='Light of the whole night by circuit, state and beat. Written by tools/blender/lighting/make.py from design.py and beats.py; checked by check.py; explained in docs/tasarim/06-lighting-plan.md. Do not edit by hand.')
    J['units'] = dict(intensity='Light.intensity of a URP point or spot lamp', distance='metres, layout space: x east, y up, z south', angle='degrees, full cone', colour='sRGB hex; kelvin is what it was made from, seen by a camera balanced at 4300 K', bake='mean of the finished lightmap (albedo x lightmap = light)')
    J['budget'] = dict(path='Forward+', realtime_visible=24, realtime_shadow=4, realtime_low=10, shadow_low=1, layers=2, shadow_atlas=2048, shadow_atlas_low=1024, additional_shadow_px={'key': 1024, 'other': 512}, flash_gap=.36, probes='adaptive probe volume, 1 m on the street, 2 m in stores; two sets, main and emer, mixed with the factors of the zone')
    J['fittings'] = {}
    for k, f in D.F.items():
        h = f['hex'] or hexof(kelvin(f['k'])); q = dict(what=f['what'], where=f['where'], kelvin=f['k'] or None, hex=h, form=f['form'], intensity=f['i'], range=f['range'], angle=f['angle'], inner=f['inner'], lens=f['lens'], strike=f['strike'], use=f['use'], shadow=f['shadow'])
        J['fittings'][k] = {a: b for a, b in q.items() if b not in (None, '')}
    J['strike'] = D.STRIKE; J['districts'] = D.D
    # ---- zones
    Z = {}; LL = L['lights']
    for z, r in L['rooms'].items():
        kind = D.KIND[r['style']]; fit = FIT_STYLE.get(r['style'], FIT[kind]); P, G, br = [], [], {}
        if z in STREET:
            for t in STREET[z]: P.append([t[0], CEIL[z], t[1]]); G.append(t[2]); br.update({len(P) - 1: t[3]} if len(t) > 3 else {})
        else:
            m, n = (LL.get(p + z, {}) for p in ('main_', 'night_')); a, b = m.get('fittings') or [], n.get('fittings') or []
            if a or b:
                P = [list(p) for p in b + a]; G = [0] * len(b) + [v or 5 for v in gangs(a, False)]
                if not b and m.get('circuit') == 'night': G = gangs(a, True) if m.get('switched_by') in ('always', None) else [1 + i % 5 for i in range(len(a))]
                P, G = seat(z, P, G, env)
            else: P = [p for p in model_fittings(z) if r['rect'][0] <= p[0] <= r['rect'][2] and r['rect'][1] <= p[2] <= r['rect'][3] and p[1] > r['y'] + 1.5]; G = gangs(P, True)
        ceil = 'shut' if z in SHUT else 'dead' if z.startswith('ew_') else 'landing' if z == 'home_stairs' else CEILING.get(kind, 'circuit')
        if kind in ('chapel', 'roof'): P, G = [], []
        if z in SWAP: i, k = (next(i for i, p in enumerate(P) if math.hypot(p[0] - x, p[2] - y) < .3) for x, y in SWAP[z]); G[i], G[k] = G[k], G[i]
        if ceil == 'story': G = [5] * len(P)
        sec = SECTION[str(r['district'])][0 if (r['rect'][0] + r['rect'][2]) / 2 < 0 else 1]; sw = (LL.get('main_' + z) or LL.get('night_' + z) or {}).get('switched_by'); main, emer = D.BAKE[kind]
        c = r['circuit']; c = 'night' if c == 'night' else c; own = dict(kind=kind, district=r['district'], circuit=c, section=sec, switch=sw if sw not in (None, 'timer') else 'always', bake=dict(main=main, emer=emer), trim=D.TRIM[kind], fit=fit, ceiling=ceil)
        if z == 'concourse_g' or z == 'concourse_f': own['switch'] = 'always'
        own['lamps'] = [dict(p=r2(p), g=g, **({'b': br[i]} if i in br else {})) for i, (p, g) in enumerate(zip(P, G))]
        Z[z] = own
    J['zones'] = Z
    J['circuits'] = {k: dict(fed_by=v.get('fed_by'), back=v.get('back')) for k, v in L['circuits'].items()}
    J['circuits']['main']['branches'] = dict(street_a='comes with breaker A: halogen of the western street', gallery_b='comes with breaker B: two pools by the arcade', gallery_c='comes with breaker C: two pools before STARLITE', coves='dead after closing until morning', downlights='gangs 1 to 5')
    J['circuits']['night']['branches'] = dict(toilets_g='comes back with A', toilets_f='comes back with B')
    J['circuits']['vending']['branches'] = dict(upper='second machine by the rail, comes back with B')
    J['circuits']['window_timer'] = dict(fed_by='timers in the shop windows, own battery clock, night circuit', back='c2.05 for Bellamy\'s')
    J['gangs'] = dict(coves='bit 6: they glow only on full mains', rule='Every ceiling lamp has a gang 0 to 5. night = gang 0. engine or a breaker at a third = 0 and 1. Mains = all, and then the baked layer does the work. The lens of a lamp glows only while its gang is fed', mask='vertex colour red of the lens = gang / 5; shader global _GangMask, one bit per gang and zone')
    # ---- states
    S = {}
    for k, s in D.S.items():
        p = dict(s['post'], tonemapping='AgX', bloomThreshold=1.1, bloomScatter=.62, bloomTint='#ffffff', vignetteSmoothness=.4, grainType='Medium1', grainResponse=.8)
        S[k] = dict(title=s['title'], when=s['when'], engine_preset=s['preset'], note=s['note'], circuits=s['circuits'], battery=dict(sign=s['exit_sign'], heads=s['twin_head']), sky=dict(moon=s['moon'], glass=s['skylight'], sun=s['sun'], **{k: s[k] for k in ('dome', 'later') if s[k]}), fog=dict(mode='ExponentialSquared', hex=s['fog'][0], density=s['fog'][1], service=1.4), ambient=dict(sky=s['ambient']['sky'], equator=mix(s['ambient']['sky'], s['ambient']['ground']), ground=s['ambient']['ground'], level=s['ambient']['level'], kinds={q: round(v * (1 if q in D.OPEN_KINDS else D.ENCLOSED.get(k, 1)), 2) for q, v in D.AMB.items()}), post=p, pool_max=s['pool_max'], maps=D.maps(k), bounce=s['bounce'], tint=s['tint'], unsteady=s['unsteady'])
    J['states'] = S; J['resolved'] = {k: {z: resolve(S[k], q, z) for z, q in Z.items()} for k in S}
    J['resolve_rule'] = 'level = circuits[zone.circuit] (night zones: circuits.night, or its branch). level 1: main = 1, no pools. 0 < level < 1: gangs 0..ceil(6 x level)-1 burn as realtime pools and main = bounce + 0.1 x level for the light they give back. Only the night circuit: gang 0 burns, main = bounce. A branch of the street lights its own lamps only, main = 0.35 x bounce. emer = battery.sign. Zones with a switch count as dark until the switch says otherwise; their value here is what they show while it burns. zone.ceiling: circuit = as above; hours = only while the mains are on (Home burns its set lamps); landing = as hours, but the globe over the stairs hangs on the night circuit: the steps stand before it as a silhouette; dead = the site switch is off, 0.35 by day; A beat may take a ceiling over: beats[].zones. motion = only the bays the engine has lit for somebody; story, hand, none, shut = 0 unless a beat says so'
    # ---- lamps
    A = {}
    for i, l in B.A.items():
        f = D.F[l['fit']]; q = dict(room=l['room'], fit=l['fit'], source=l['src'], pos=r2(l['pos']))
        if l.get('aim'): q['aim'] = r2(l['aim'])
        elif f['form'] == 'spot': q['aim'] = r2([l['pos'][0], l['pos'][1] - 2, l['pos'][2]])
        k = l.get('k', f['k']); q.update(hex=l.get('hex') or f['hex'] or hexof(kelvin(k)), intensity=l.get('i', f['i']), range=l.get('range', f['range']), shadow=l.get('shadow', f['shadow']))
        if f['form'] == 'spot' or l.get('angle'): q.update(angle=l.get('angle', f['angle']), inner=l.get('inner', f['inner']))
        if l['src'].startswith(('actor:', 'carry:')): q['follow'] = l['src'][6:]
        if i in ('torch', 'phone_torch'): q['near'] = dict(full=4., floor=.3, ease=.25, rule='intensity x clamp(distance of what the beam hits / full, floor, 1): a hand lamp must not burn out the wall in front of him')
        if i in SHAFT: q['shaft'] = SHAFT[i]
        A[i] = q
    f = D.F['set_lamp']; hx = hexof(kelvin(2700)); hung = {f"lamp_home_{p['extra']['lamp']}" for p in L['props'] if p['type'] == 'lamp_pendant'}      # shade over a table: the light falls out of it at the bottom
    for i, v in L['lights'].items():
        if i.startswith('lamp_home_'): A[i] = dict(room=v['room'], area=v['area'], fit='set_lamp', source='light:' + i, pos=r2([v['fittings'][0][0], v['fittings'][0][1] - .1, v['fittings'][0][2]] if i in hung else off(v['fittings'][0], L['areas'].get(v['area'], {}).get('rect') or L['rooms'][v['room']]['rect'], L['rooms'][v['room']]['y'])), hex=hx, intensity=4.2, range=6.5, shadow=True)
    J['lamps'] = A
    J['heads'] = heads(L)
    J['beats'] = {e['id']: {a: b for a, b in e.items() if a != 'id'} for e in B.E}
    for e in J['beats'].values(): e['glow'] = sorted({A[i]['room'] for i in e['lamps'] if i in A} - set(e['see']) - {'*'})
    for b, o in B.OVER.items(): J['beats'][b]['zones'] = {z: dict(main=m, gangs=g) for z, (m, g) in o.items()}
    J['sequences'] = B.Q; J['hides'] = hides(L)
    J['laws'] = dict(red='only rec_led, and only while something records', yellow='only on Peeky, on the spotlights and on windows', warm_after_closing='only lamps with fit candle, candle_group, set_lamp, salon_lamp, globe or a story lamp; Mom and home', flicker='nothing flickers for effect. Every change has a relay, a hand, a timer or an engine', flashes='no two hard changes of a whole picture nearer than 0.36 s', motive='every lamp names what one can point at')
    return J
SHAFT = dict(moon_roof=.0009, moon_chapel=.0025, sun_doors=.00005, beam=.010, dawn_roof=.0040, dawn_chapel=.004, st_front_l=.004, st_window=.006, st_one=.006, st_back=.006, gary_torch=.003, last_lamp=.004)
def mix(a, b):
    A, C = lin(a), lin(b); return hexof((A + C) / 2)
def off(p, r, y):
    """a table lamp stands against a wall; its light starts half a metre into the room, above the shade, or it would burn a hole into the wallpaper"""
    d = [(r[0] + r[2]) / 2 - p[0], (r[1] + r[3]) / 2 - p[2]]; n = math.hypot(*d) or 1; k = min(.5, n) / n; return [p[0] + d[0] * k, max(p[1] + .22, y + 1.), p[2] + d[1] * k]
def branch_of(z): return {'restrooms': 'night/toilets_g', 'wc_g_men': 'night/toilets_g', 'wc_g_women': 'night/toilets_g', 'wc_g_access': 'night/toilets_g', 'wc_f': 'night/toilets_f', 'wc_f_men': 'night/toilets_f', 'wc_f_women': 'night/toilets_f', 'wc_f_access': 'night/toilets_f'}.get(z)
def resolve(s, z, name):
    """what the engine applies per zone: factors of the two baked layers and the gangs that burn as pools"""
    C = s['circuits']; c, night = z['circuit'], C.get('night', 0); lv = night if c == 'night' else C.get(c, 0)
    b = branch_of(name)
    if b: lv = max(lv, C.get(b, 0))
    g, br, main = [], [], 0.
    if c == 'night':
        if lv: g, main = ([0, 1, 2, 3, 4, 5], 1.) if C.get('main', 0) == 1 or z['switch'] != 'always' else ([0], s['bounce'])
    elif lv >= 1: g, main = [0, 1, 2, 3, 4, 5], 1.
    elif lv > 0: g, main = list(range(min(6, math.ceil(6 * lv - .01)))), s['bounce'] + .1 * lv
    elif night and any(l['g'] == 0 for l in z['lamps']) and (z['kind'] not in ('shop', 'play', 'hall') and name != 'cinema_foyer'): g, main = [0], s['bounce']
    ce = z['ceiling']
    if ce != 'circuit' and C.get('main', 0) < 1 or ce in ('shut', 'none', 'hand') or ce == 'motion' and not lv: g, main = [], 0.
    if ce == 'landing' and C.get('main', 0) < 1 and night: g, main = [0], s['bounce']
    if ce == 'dead' and C.get('main', 0) == 1: g, main = [0, 1, 2, 3, 4, 5], .35
    if ce == 'motion': g, main = [], 0.
    if main < 1 and ce == 'circuit':
        for k, v in C.items():
            if k.startswith('main/') and v and any(l.get('b') == k[5:] for l in z['lamps']): br.append(k[5:]); main = max(main, .35 * s['bounce'])
    if ce == 'story': main = C.get('story', 0); g = [5] if main == 1 else []
    lens = sorted(set(g)); r = dict(main=round(main, 3), emer=s['battery']['sign'], gangs=lens)
    if br: r['branches'] = br
    return r
def heads(L):
    """battery lamps on the walls: two cones each, where the room models already carry them"""
    out = {}
    for z, l in OLD.items():
        if z not in L['rooms']: continue
        P = {}
        for r in l:
            if r[0] == 'S' and r[1] == 'e' and r[14] >= 90: P.setdefault(tuple(round(v) for v in r[2:5]), []).append(r)
        for q in P.values():
            c = [sum(r[2 + i] for r in q) / len(q) for i in range(3)]; d = [sum(r[5 + i] for r in q) for i in range(3)]; n = math.hypot(*d) or 1; out[f'head_{z}_{sum(k.startswith("head_" + z + "_") for k in out) + 1}'] = dict(room=z, pos=r2(c), dir=r2([v / n for v in d]))
    return out
def hides(L):
    H = {}
    for i, h in L['hide'].items(): H[i] = dict(room=h['room'], quality=h['quality'], reads=READ[h['quality']])
    for i in L['cover']: H[i] = dict(room=L['anchors'][i].get('room'), quality='cover', reads=READ['cover'])
    return H
READ = dict(cover='only a thing to stand behind: lit from the side he comes from, his shadow sticks out on the other',good='dark mouth beside a lit floor: seen at once, and nothing of the inside', fair='half in the light: the outline shows when he stands on the lit side', poor='in the light or cut out against it')
if __name__ == '__main__':
    a = sys.argv[1:]; L = json.load(open(a[0] if a else LAYOUT)); J = build(L); o = a[1] if len(a) > 1 else OUT
    def enc(v, d=0):
        if isinstance(v, dict) and v and d < 3 and not all(not isinstance(x, (dict, list)) for x in v.values()): return '{\n' + ',\n'.join(' ' * (d + 1) + json.dumps(k) + ': ' + enc(x, d + 1) for k, x in v.items()) + '\n' + ' ' * d + '}'
        return json.dumps(v, ensure_ascii=False)
    t = enc(J) + '\n'; json.loads(t); open(o, 'w').write(t); print(o, len(t) // 1024, 'KB', len(J['lamps']), 'lamps', len(J['beats']), 'beats', sum(len(z['lamps']) for z in J['zones'].values()), 'ceiling lamps', len(J['heads']), 'heads')
