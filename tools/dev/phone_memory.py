#!/usr/bin/env python3
"""What the game needs in the memory of a phone, worked out from the files: the building room by room, the figures and pictures of each chapter.
usage: tools/dev/phone_memory.py [layout.json]      (default: the larger mall)
Counted from the files: sides of every picture, triangles of every room and prop, where each prop stands, size of every sound.
Taken from a run of the larger mall on a computer: 9799 thousand vertices and 469 MB for everything joined, before the levels of detail; the levels add 4 bytes for each corner of their triangles.
Assumed: BASE and SCREEN below. Only a real phone can say those."""
import collections, glob, json, os, re, struct, sys
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); ART = ROOT + '/game/Assets/Art/'; MB = 1048576.0
BASE = 420  # engine, scripts, their heap, sound engine, physics and the ways of the figures
TIERS = {'phone low': dict(limit=1, screen=130), 'phone high': dict(limit=0, screen=230)}  # screen: targets of the picture, shadows, mirrors, the interface in the size of the screen
CHAPTERS = {  # who has to be there, besides Danny, his arms, Peeky and the four mannequins that are always ready
    '1': ['Mom', 'Guard', 'Kid_a', 'Kid_b', 'Zoe', 'Ricky'] + ['Crowd_' + c for c in 'ABCDEF'], '2': ['Nell', 'Zoe', 'LittleEcho', 'Crowd_A', 'Crowd_B', 'Crowd_C', 'Crowd_D'], '3': ['Nell', 'Guard', 'Ricky', 'LittleEcho'] + ['Contestant_%d' % i for i in range(1, 9)],
    '4': ['Mom', 'Nell', 'Guard', 'Ricky', 'LittleEcho', 'Officer', 'Officer_b'], '5': ['Mom', 'Nell', 'Guard', 'Ricky', 'Detective', 'Doctor', 'LittleEcho'] + ['Contestant_%d' % i for i in range(1, 9)]}
ALWAYS = ['Danny', 'Danny_FP', 'Peeky', 'Mannequin_F_A', 'Mannequin_M_A', 'Mannequin_F_B', 'Mannequin_M_B', 'DamagedMannequin']

def side(p):
    with open(p, 'rb') as f: b = f.read(1 << 18)
    if b[:4] == b'\x89PNG': return struct.unpack('>II', b[16:24])
    if b[:2] == b'\xff\xd8':
        i = 2
        while i < len(b):
            m = b[i + 1]; l = struct.unpack('>H', b[i + 2:i + 4])[0]
            if 0xc0 <= m <= 0xcf and m not in (0xc4, 0xc8, 0xcc): return struct.unpack('>HH', b[i + 5:i + 9])[::-1]
            i += 2 + l
    k = b.find(b'dataWindow\0box2i\0'); x0, y0, x1, y1 = struct.unpack('<iiii', b[k + 21:k + 37]); return x1 - x0 + 1, y1 - y0 + 1

def kind(p):  # as Editor/ImportRules
    n = os.path.splitext(os.path.basename(p))[0]
    if '/Lightmaps/' in p: return 'map'
    if n.startswith('cookie_'): return 'cookie'
    if re.search(r'(_n|_N|_normal)$', n): return 'normal'
    return 'ui' if '/UI/' in p and not re.search(r'_(m|M|MS|MOS|mask|rough|ao|height|detail)$', n) else 'colour'

def block(p, k):  # points per side of an ASTC block: as Block in Editor/PhoneRules
    n = os.path.splitext(os.path.basename(p))[0]; l = n.lower(); relief = k == 'normal'; data = bool(re.search(r'(_m|_M|_MS|_MOS|_mask|_rough|_ao|_height|_detail)$', n))
    if k == 'ui': return 6 if n.startswith(('menu_lamp_', 'menu_sit_', 'menu_window', 'ending_')) else 5
    if re.search('poster|papers|portrait|prints|things|_emi|number|wallhands|blood|detail|palette|backdrop|glassroof|nightsky', l): return 6
    if '/Chars/' not in p: return 8
    crowd = '/Crowd_' in p or '/Kid_' in p; face = bool(re.search('_head|_hair|_teeth|_eye', l))
    if re.search('/(Danny|Danny_FP|Zoe_FP|Peeky|Echo)/', p) or face and not crowd and not data: return 5 if relief else 6
    return 8 if data else 6 if face or relief and not crowd else 8

def picture(p, limit):  # bytes on a phone: as Editor/PhoneRules. Light maps as on a phone that cannot read ASTC with a wide range (RGB9E5); the others need a quarter of it and less
    w, h = side(p); k = kind(p); long = max(w, h)
    most = {'ui': 2048, 'map': min(1024, max(256, 2 ** round(__import__('math').log2(long)) // 2)), 'cookie': 4096}.get(k, 2048 if long > 2048 else 1024)
    s = min(1.0, most / long) * (0.5 ** limit if k in ('colour', 'normal') else 1); bits = {'map': 32, 'cookie': 32}.get(k) or 128 / block(p, k) ** 2
    return w * s * h * s * bits / 8 * (1 if k == 'ui' else 4 / 3)

def main():
    L = json.load(open(sys.argv[1] if len(sys.argv) > 1 else ROOT + '/tools/world/layout_next.json')); M = json.load(open(ART + 'Env/manifest.json')); C = json.load(open(ART + 'Props/catalog.json'))['types']; rooms = L['rooms']; near = collections.defaultdict(set)
    # triangles of each room
    tris = collections.Counter({r: M['zones'][r]['tris'] for r in rooms if r in M['zones']}); plain = [r for r in rooms if r not in M['zones']]
    for r in plain: x0, z0, x1, z1 = rooms[r]['rect']; tris[r] += int((x1 - x0) * (z1 - z0) * 12)  # these rooms are made by Shell: little more than walls
    def room(p):
        best = None
        for r, d in rooms.items():
            x0, z0, x1, z1 = d['rect']
            if x0 - .3 <= p[0] <= x1 + .3 and z0 - .3 <= p[2] <= z1 + .3 and d['y'] - .4 <= p[1] < d['y'] + d['h'] + .3:
                a = (x1 - x0) * (z1 - z0)
                if best is None or a < best[0]: best = (a, r)
        return best and best[1]
    lost = 0
    for p in L['props']:
        t = C.get(p['type'], {}).get('tris', 12); r = room(p['pos'])
        if p.get('dynamic'): continue
        if r: tris[r] += t
        else: lost += t
    everything = sum(tris.values()) + lost; vert = 469 * MB / everything; level = 4 * 3 * 1.0  # three coarser levels are together about as many triangles as the full one
    size = {r: tris[r] * (vert + level) / MB for r in tris}
    # what is awake with him: the district and everything two doors away
    for d in L['doors'].values():
        x, y, z = d['pos']; both = set()
        for r, q in rooms.items():
            x0, z0, x1, z1 = q['rect']
            if x0 - .5 <= x <= x1 + .5 and z0 - .5 <= z <= z1 + .5 and abs(y - q['y']) < 2.5: both.add(r)
        for a in both: near[a] |= both
    for a, b in L['open']: near[a].add(b); near[b].add(a)
    def awake(r):
        s = {k for k in rooms if rooms[k].get('district') == rooms[r].get('district')}; e = {r}
        for _ in range(2): e |= {n for k in e for n in near[k]}
        return s | e
    around = {r: sum(size[k] for k in awake(r)) for r in rooms}
    print(f'{everything / 1000:.0f}k triangles that stand still, {sum(size.values()) + lost * (vert + level) / MB:.0f} MB if the whole mall is joined at once'); print('\nroom                 itself  with all that is awake around it (MB)')
    for r in sorted(rooms, key=lambda r: -around[r]): print(f'{r:20} {size[r]:6.1f}  {around[r]:6.0f}')
    # the models the building is put together from stay in the memory twice, for reading and for drawing
    models = (sum(z['tris'] for z in M['zones'].values()) + sum(c['tris'] for c in C.values())) * vert / 2 * 1.5 / MB; print(f'\nmodels of rooms and props, read once: {models:.0f} MB')
    files = [p for e in ('png', 'jpg', 'exr') for p in glob.glob(ART + '**/*.' + e, recursive=True)]
    def fig(who, limit):
        t = sum(picture(p, limit) for p in files if '/Chars/' in p and (f'/{who}/' in p or os.path.basename(p).lower().startswith(('t_' + who.lower() + '_', who.lower() + '_'))))
        return t / MB
    def folder(sub): return sum(os.path.getsize(p) for p in glob.glob(ROOT + '/game/Assets/Audio/' + sub + '/**/*.ogg', recursive=True)) / MB
    clips = sum(os.path.getsize(p) for p in glob.glob(ART + 'Chars/**/*nim*.fbx', recursive=True)) / MB * .35  # keys after reduction, about a third
    sound = {s: folder(s) for s in ('Music', 'SFX', 'Ambience', 'VO')}; print('sound on the disk, MB: ' + ', '.join(f'{k} {v:.0f}' for k, v in sound.items()))
    for name, t in TIERS.items():
        l = t['limit']; world = sum(picture(p, l) for p in files if '/Chars/' not in p and '/UI/' not in p) / MB; ui = sum(picture(p, l) for p in files if '/UI/' in p) / MB; everyone = sum(picture(p, l) for p in files if '/Chars/' in p) / MB
        print(f'\n{name}: pictures of the building {world:.0f}, interface {ui:.0f}, all figures {everyone:.0f} MB')
        print('chapter  figures  joined, worst room      sum MB   the same with everything loaded at the start')
        for c, who in CHAPTERS.items():
            at = {s['room'] for s in L['steps'] if s.get('room') in rooms and s['id'].startswith('c' + c)}; worst = max(at, key=lambda r: around[r]); f = sum(fig(w, l) for w in set(who + ALWAYS)) + 7 * len(set(who + ALWAYS))  # 7 MB of mesh, bones and faces each
            hear = sound['Music'] * .25 + sound['SFX'] * .5 * .6 + sound['Ambience'] * .3; total = BASE + t['screen'] + models + world + ui * .4 + clips + f + around[worst] + hear; full = BASE + t['screen'] + models + world + ui + clips + everyone + 7 * 40 + sum(size.values()) + sum(sound.values()) * .75
            print(f'{c:8} {f:6.0f}  {around[worst]:5.0f} {worst:16} {total:6.0f}   {full:6.0f}')
    pack = sum(picture(p, 0) for p in files) / MB; mesh = sum(os.path.getsize(p) for p in glob.glob(ART + '**/*.fbx', recursive=True)) / MB; print(f'\nin the package, before it is packed: pictures {pack:.0f}, models and movement {mesh:.0f} (as fbx), sound {sum(sound.values()) * .65:.0f} MB, engine and scripts about 70')
main()
