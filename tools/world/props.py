#!/usr/bin/env python3
"""Set dressing of Merryfield Mall. layout.py calls build(data) and stores the list in layout.json.

Axes as in layout.py: x east, y up, z south; yaw 0 looks north (-z), 90 west, 180 south, -90 east.
A prop with yaw q shows its front to q: against the north wall it gets 180, against the west wall -90.
Sizes and colliders come from game/Assets/Art/Props/catalog.json, furniture that is part of the room models from
game/Assets/Art/Env/manifest.json (snapshot next to the prop generators, used when the manifest is missing).

Every entry: {id, type, pos:[x,y,z], yaw, size:[w,h,d], dynamic, solid, extra}.
build() ends with proofs: no solid prop in a wall, a door or another prop; every anchor of a storey reachable from every
other one (0.1 m grid, body radius 0.3); in every room the doors and marks joined by paths at least 1.36 m wide.
`python3 props.py --map <dir>` draws a plan of each storey (needs Pillow)."""
import json, math, os, random, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..')
CATALOG = os.path.join(ROOT, 'game', 'Assets', 'Art', 'Props', 'catalog.json')
ENV = os.path.join(ROOT, 'game', 'Assets', 'Art', 'Env', 'manifest.json'); SNAP = os.path.join(ROOT, 'tools', 'blender', 'props', 'env_cols.json')
WALL = .12; GAP = .02
# what things stand on: usable top of a piece of furniture
TOP = dict(counter_shop=.98, counter_toys=.96, table_tech=.90, counter_coffee=.97, cafe_table=.735, info_desk=1.05, counter_concession=.99, food_table=.74, station_burger=.91, station_noodle=.88, station_pizza=.92, station_cone=.92,
           security_desk=.76, desk_office=.755, desk_home=.755, workbench=.90, storage_bench=.85, vanity=.78, altar=.99, pew=.47, bench=.45, party_table=.54, stage_play=.285, plinth_pose=.19, crate=.81, crate_small=.51, barrel=.87, wire_spool=.44, ottoman=.42,
           napkin_station=.95, change_machine=1.5, road_case=.69, filing_cabinet=1.33, av_cart=1.01, control_desk=.77, prep_table=.90, lectern=1.06, chair_audience=.48, sofa=.44, kitchen_counter=.90, pallet_boxes=1.16, lockers_row=1.92, nightstand=.52, pallet=.14,
           toolbox=.295, kiosk_cart=.9, crate_open=.8, hockey_table=.8, trash_bin=1.085, box_carton=.34, food_chair=.45, cafe_chair=.45, stool=.74, office_chair=.5, shoe_shelf=1.02, dresser=.93, rug_play=.013, mannequin_crate=2.12, atm=1.55, shelf_cleaning=1.875, boxes_stack=.72,
           **{f'pedestal_{i}': .35 for i in range(1, 9)})
# these never stop a person even though they are big
SOFT = {'rug_play', 'rug_persian', 'balls_loose', 'ballpit', 'ballpit_small', 'clothes_heap', 'papers_scatter', 'flyers_scatter', 'coins_scatter', 'popcorn_spill', 'ceiling_sprinkler_leak', 'cable_coil', 'curtain_folded', 'folded_stack', 'balloons', 'banner_last_day', 'mannequin_arm', 'mannequin_leg',
        'mannequin_parts', 'magazines_fan', 'blocks_pile', 'power_strip', 'coffee_cup_spilled', 'rubble_small', 'pipe_loose', 'toy_train', 'shopping_bag', 'hymn_books', 'wire_spool_small', 'mannequin_head', 'tray', 'tray_meal', 'tray_mess', 'tray_stack', 'curtain_stage'}
LOOSE = {'traffic_cone', 'wet_floor_sign', 'beach_ball', 'ball_single', 'shopping_bag', 'windup_robot', 'windup_duck', 'cup_soda', 'popcorn_bucket', 'coffee_cup', 'shoe_single', 'box_carton', 'party_hat', 'film_reel', 'mannequin_head'}


class Prop(dict):
    def at(s, lx, lz):
        a = math.radians(s['yaw']); return s['pos'][0] + lx * math.cos(a) - lz * math.sin(a), s['pos'][2] - lx * math.sin(a) - lz * math.cos(a)


class Mall:
    def __init__(m, data):
        m.d = data; c = json.load(open(CATALOG))['types']; m.cat = c; m.out = []; m.ids = {}; m.n = {}; m.room = None; m.missing = set(); m.rng = random.Random(7)
        m.pts = {**data['anchors'], **data['hide'], **data['pose']}
        try:
            z = json.load(open(ENV))['zones']; m.env = {k: v.get('cols', []) for k, v in z.items() if k != 'bedroom'}
            if '--snap' in sys.argv: json.dump(m.env, open(SNAP, 'w'))
        except (OSError, ValueError, KeyError): m.env = json.load(open(SNAP))
    # ------------------------------------------------------------ placing
    def enter(m, room): m.room = room; r = m.d['rooms'][room]; m.x0, m.z0, m.x1, m.z1 = r['rect']; m.y = r['y']; m.st = r['storey']; m.rng = random.Random('merryfield ' + room)
    def a(m, name): p = m.pts[name]; return p['pos'][0], p['pos'][2]
    def put(m, t, x, z, yaw=0, h=0., id=None, dyn=None, solid=None, group=None, extra=None):
        """h: height of the underside above the floor of the room"""
        if t not in m.cat: m.missing.add(t); return None
        w, hh, d = m.cat[t]['size']; k = (m.room, t); m.n[k] = m.n.get(k, 0) + 1; i = id or f'{m.room}_{t}_{m.n[k]}'
        assert i not in m.ids, f'prop id {i} used twice'
        on = h > .02 and not m.cat[t]['wall']; small = max(w, d) < .4 and hh < .75
        if solid is None: solid = not (t in SOFT or small or on or (m.cat[t]['wall'] and h > 1.5))
        if dyn is None: dyn = t in LOOSE and h < .02
        p = Prop(id=i, type=t, pos=[round(x, 4), round(m.y + h, 4), round(z, 4)], yaw=round((yaw + 180) % 360 - 180, 2), size=[w, hh, d], dynamic=dyn, solid=bool(solid or dyn), extra=extra or {}); p.room = m.room; p.st = m.st; p.group = group; m.ids[i] = p; m.out.append(p); return p
    def on(m, p, t, lx=0., lz=0., yaw=0., h=None, **k):
        """stand something on prop p; lx to its right, lz to its front"""
        if p is None: return None
        x, z = p.at(lx, lz); base = p['pos'][1] - m.y; return m.put(t, x, z, p['yaw'] + yaw, base + (TOP[p['type']] if h is None else h), solid=k.pop('solid', False), **k)
    def back(m, side, v, t, h=0., off=0., yaw=0., inset=0., **k):
        """back against a wall of the room; v runs along the wall; yaw: a little turn"""
        if t not in m.cat: m.missing.add(t); return None
        w, _, d = m.cat[t]['size']; q = math.radians(yaw); g = WALL + inset + (d * abs(math.cos(q)) + (w * abs(math.sin(q)) if not m.cat[t]['wall'] else 0)) / 2 + (.006 if m.cat[t]['wall'] else GAP) + off
        if side == 'n': return m.put(t, v, m.z0 + g, 180 + yaw, h, **k)
        if side == 's': return m.put(t, v, m.z1 - g, yaw, h, **k)
        if side == 'w': return m.put(t, m.x0 + g, v, -90 + yaw, h, **k)
        return m.put(t, m.x1 - g, v, 90 + yaw, h, **k)
    def table(m, x, z, table, chair, seats, dist, rot=0., stuff=()):
        g = f'set{len(m.out)}'; p = m.put(table, x, z, rot, group=g)
        for a in seats:
            t = math.radians(a + rot); j = m.rng.uniform(-9, 9); c, s = math.cos(t), math.sin(t); m.put(chair, x + c * dist, z + s * dist, math.degrees(math.atan2(c, s)) + j, group=g)
        for it in stuff: m.on(p, *it)
        return p
    def scatter(m, types, n, rect=None, keep=.25):
        """small loose litter on free floor"""
        r = rect or (m.x0 + .5, m.z0 + .5, m.x1 - .5, m.z1 - .5)
        for i in range(n):
            t = types[i % len(types)]; w, _, d = m.cat[t]['size'] if t in m.cat else (0, 0, 0); e = math.hypot(w, d) / 2
            for _ in range(60):
                x, z = m.rng.uniform(r[0], r[2]), m.rng.uniform(r[1], r[3])
                if m.free(x, z, min(e, .55)) and not any(q['storey'] == m.st and math.hypot(q['pos'][0] - x, q['pos'][2] - z) < keep + e for q in m.pts.values()): m.put(t, x, z, m.rng.uniform(-180, 180), 0.); break
    def free(m, x, z, e):
        return not any(o[4] < .5 and o[5] > 0 and near(o, x, z) < e for o in m.solids(m.st, near_=(x, z)))
    # ------------------------------------------------------------ geometry
    def boxes(m, p):
        """solid parts of a prop: (cx, cz, half w, half d, y0, y1, yaw) in the layout, heights over the storey floor"""
        base = p['pos'][1] - m.d['storeys'][p.st]['y']; c = m.cat[p['type']]['colliders'] or [[0, p['size'][1] / 2, 0, *p['size']]]
        return [(*p.at(b[0], b[2]), b[3] / 2, b[5] / 2, base + b[1] - b[4] / 2, base + b[1] + b[4] / 2, p['yaw']) for b in c]
    def fixed(m, st):
        """walls, glass, islands, columns, openings in the floor, stairs, furniture of the room models"""
        if st in m.__dict__.setdefault('_fx', {}): return m._fx[st]
        d = m.d; Y = d['storeys'][st]['y']; o = []; t = d['wall_thickness'] / 2; F = lambda x0, z0, x1, z1, y0, y1: o.append(((x0 + x1) / 2, (z0 + z1) / 2, (x1 - x0) / 2, (z1 - z0) / 2, y0, y1, 0))
        for w in d['walls']:
            if w['storey'] == st: F(*((w['a'], w['c'] - t, w['b'], w['c'] + t) if w['axis'] == 'x' else (w['c'] - t, w['a'], w['c'] + t, w['b'])), w['y0'] - Y, w['y1'] - Y)
        for w in d['windows'].values():
            if w['storey'] == st: a, b, c, e = w['rect']; F(a - (t if a == c else 0), b - (t if b == e else 0), c + (t if a == c else 0), e + (t if b == e else 0), w['y0'] - Y, w['y1'] - Y)
        env_blocks = m.env.get('concourse_' + st.lower())
        for n, b in d['blocks'].items():
            if b['storey'] == st and not (env_blocks and n.startswith(('island_w', 'lift'))): F(*b['rect'], 0, 4)
        if not env_blocks:
            for c in d['columns']:
                if c['storey'] == st: F(c['pos'][0] - .45, c['pos'][2] - .45, c['pos'][0] + .45, c['pos'][2] + .45, 0, 4)
        for h in d['holes']:
            if h['storey'] == st and h['kind'] != 'glass_floor': F(*h['rect'], 0, 2)
        for r in d['ramps'].values():
            if min(r['y0'], r['y1']) <= Y + .1 and max(r['y0'], r['y1']) > Y + .1: F(*r['rect'], 0, 2)
        for n, x in d['doors'].items():
            if x['storey'] == st and (x.get('hidden') or x.get('exterior')): h = x['w'] / 2; p = x['pos']; F(*((p[0] - h, p[2] - t, p[0] + h, p[2] + t) if x['axis'] == 'x' else (p[0] - t, p[2] - h, p[0] + t, p[2] + h)), 0, x['h'])
        for z, cs in m.env.items():
            if z in d['rooms'] and d['rooms'][z]['storey'] == st:
                for c in cs: a, b = c['min'], c['max']; o.append(((a[0] + b[0]) / 2, (a[2] + b[2]) / 2, (b[0] - a[0]) / 2, (b[2] - a[2]) / 2, a[1] - Y, b[1] - Y, 'cyl' if c['kind'] == 'cyl' else 0))
        for r, x0, z0, x1, z1, y1 in PARTS:
            if r in d['rooms'] and d['rooms'][r]['storey'] == st: F(x0, z0, x1, z1, 0, y1)
        m._fx[st] = o; return o
    def solids(m, st, near_=None, loose=False):
        o = list(m.fixed(st)) + [b for p in m.out if p.st == st and p['solid'] and (loose or not p['dynamic']) for b in m.boxes(p)]
        return [b for b in o if near(b, *near_) < 1.5] if near_ else o


def near(b, x, z):
    """distance from a point to the footprint of a box"""
    if b[6] == 'cyl': return max(0, math.hypot(x - b[0], z - b[1]) - b[2])
    a = math.radians(b[6]); dx, dz = x - b[0], z - b[1]; u = dx * math.cos(a) - dz * math.sin(a); v = -dx * math.sin(a) - dz * math.cos(a); return math.hypot(max(0, abs(u) - b[2]), max(0, abs(v) - b[3]))
def corners(b):
    if b[6] == 'cyl': return [(b[0] + b[2] * math.cos(i * math.pi / 8), b[1] + b[2] * math.sin(i * math.pi / 8)) for i in range(16)]
    a = math.radians(b[6]); c, s = math.cos(a), math.sin(a); return [(b[0] + u * b[2] * c - v * b[3] * s, b[1] - u * b[2] * s - v * b[3] * c) for u, v in ((1, 1), (-1, 1), (-1, -1), (1, -1))]
def overlap(p, q, tol):
    """depth of overlap of two footprints (separating axes), 0 when apart"""
    P, Q = corners(p), corners(q); best = 9
    for R in (P, Q):
        for i in range(len(R)):
            (x0, z0), (x1, z1) = R[i], R[(i + 1) % len(R)]; nx, nz = z1 - z0, x0 - x1; l = math.hypot(nx, nz) or 1; nx /= l; nz /= l; a = [x * nx + z * nz for x, z in P]; b = [x * nx + z * nz for x, z in Q]; best = min(best, min(max(a), max(b)) - max(min(a), min(b)))
            if best <= tol: return 0
    return best


# parts of the room models that have no collider in the env manifest but are really there: (room, x0, z0, x1, z1, height)
PARTS = [('bellamys', -23.06, -14.16, -22.74, -13.84, 4.4), ('bellamys', -17.26, -14.16, -16.94, -13.84, 4.4), ('fitting', -28.74, -23.9, -28.66, -22.1, 2.3), ('fitting', -26.54, -23.9, -26.46, -22.1, 2.3),
         ('chapel', -6.88, -2.56, -6.46, -1.84, 2.9), ('chapel', -6.88, 1.84, -6.46, 2.56, 2.9), ('chapel', 6.46, -2.56, 6.88, -1.84, 2.9), ('chapel', 6.46, 1.84, 6.88, 2.56, 2.9),
         ('volthouse', 15.4, -23.9, 26.6, -23.4, 3.7), ('volthouse', 11.12, -22.0, 11.52, -13.2, .94), ('volthouse', 30.48, -21.6, 30.88, -12.8, .94),
         ('boiler', 11.3, 20.85, 11.6, 21.15, 3), ('boiler', 30.45, 5.85, 30.75, 6.15, 3), ('boiler', 26.85, 23.35, 27.15, 23.65, 3), ('generator', 11.9, -8.1, 12.4, -7.9, 3)]


# ==================================================================== GROUND FLOOR
def concourse_g(m):
    p, b, on = m.put, m.back, m.on
    x, z = m.a('peeky_statue'); p('peeky_statue', x, z, -90, id='peeky_statue')
    for sz in (-1, 1): p('stanchion_rope', x - .2, z + sz * 1.75, 0)
    x, z = m.a('photo_booth_inside'); p('photo_booth', x, z + .03, 180, id='photo_booth', extra=dict(hide='hide_photo_booth')); p('photo_strip', -21.1, 2.78, 30, 0.006); p('gumball_machine', -20.55, 2.74, 180); p('stool', -23.4, 2.78, 0); p('shoe_single', -21.05, 3.05, 205)
    x, z = m.a('info_desk'); d = p('info_desk', x, z - .2, 0, id='info_desk_counter')
    on(d, 'vhs_tape_3', .42, .36, 12, id='tape_3'); on(d, 'note_1', .02, .36, -6, id='note_1'); on(d, 'magazines_fan', -.48, .40, 4); on(d, 'coffee_cup', .98, .02, 0); on(d, 'keys_ring', .78, .3, 70); on(d, 'flowers_vase', -1.08, .06, 0); on(d, 'clipboard', -1.0, -.22, 80); on(d, 'peeky_doll', 1.12, -.2, -18)
    p('balloons', 7.75, 7.75); p('office_chair', 7.2, 10.1, 150); p('box_open', 4.6, 10.6, 20, extra=dict(note='lost property, last day')); p('trash_bin', 4.75, 11.35, 0)
    # benches look at the fountain and at the glass floor
    x, z = m.a('bench_w'); w = p('bench', x, z, 90); on(w, 'newspaper', .5, .02, 14); on(w, 'coffee_cup', -.62, -.05)
    x, z = m.a('bench_e'); e = p('bench', x, z, -90); on(e, 'shopping_bag', -.55, -.02, 8)
    for x, z, q in ((-12.4, 6.6, 180), (-12.4, -6.6, 0), (12.6, 7.45, 180), (12.6, -7.45, 0), (-16, 4.6, 0), (-16, -4.6, 180)): t = p('bench', x, z, q); m.rng.random() < .5 and on(t, m.rng.choice(['magazine_1', 'magazine_2', 'coffee_cup']), m.rng.uniform(-.6, .6), 0, m.rng.uniform(-40, 40))
    for x, z in ((-14.35, 6.7), (-14.35, -6.7), (14.9, 6.0), (14.9, -6.0), (-26.6, 9.6), (25.8, -8.9), (3.9, -10.9)): p('trash_bin', x, z, m.rng.uniform(-8, 8))
    # what pays the rent in the south corridor
    b('s', 7.9, 'vending_machine', id='vending_1'); b('s', 9.0, 'soda_machine', id='soda_1'); b('s', 10.05, 'gumball_machine'); b('s', 14.2, 'atm', id='atm_1'); b('s', 15.3, 'payphone', .72); b('s', 15.95, 'poster_missing_sam', 1.15); b('s', 13.35, 'poster_cctv_notice', 1.15)
    b('s', 5.6, 'poster_closing', 1.15, id='poster_closing_1'); b('s', -5.4, 'poster_danny', 1.15); p('scooter_stand', -6.55, 11.45, 0); s = p('scooter', -5.35, 10.9, 8, id='scooter_g_1'); p('traffic_cone', -4.55, 11.3)
    p('mall_map', -5.6, 9.4, 180, id='mall_map_1'); p('mall_map', 9.4, -9.0, 180, id='mall_map_2'); p('mall_map', -29.6, -2.2, -90, id='mall_map_3')
    p('kiosk_cart', -25.4, -6.3, 180, id='kiosk_cart_1'); p('kiosk_cart', 23.4, 6.4, 0, id='kiosk_cart_2'); p('stool', -25.0, -5.2); p('stool', 22.9, 5.3); p('trash_bag', 24.9, 5.85, 40)
    p('peeky_ride', 5.6, -10.85, 180, id='peeky_ride_1'); p('peeky_standee', -2.6, -11.2, 172, id='peeky_standee_1'); p('sign_sale_a', -23.6, -11.0, 180); p('sign_sale_c', -16.3, -11.0, 188); p('sign_sale_b', 17.6, -11.0, 175); p('sign_sale_a', 24.4, -11.0, 184)
    p('escalator_sign', .55, -5.95, 90); p('escalator_sign', .55, -2.2, 90); p('planter_palm', -29.3, 4.9, 20); p('planter_palm', 29.2, -5.0, 200); p('planter_box', 28.6, 4.8, 90); p('planter_snake', 6.55, 11.55); p('planter_box', 28.6, 7.6, 90)
    p('wet_floor_sign', -17.6, 2.5, 200); p('ceiling_sprinkler_leak', -18.1, 3.0); p('bench', 27.4, -8.7, 0); p('bench', 19.6, 8.0, 180); p('bench', -21.5, 9.0, 0); p('sign_sale_b', -28.5, 11.0, 160); p('stanchion_rope', -9.1, -10.7, 0)
    for x, z, r in ((-1.9, .7, 20), (2.1, -1.1, 130), (.5, 1.9, 250)): p('coins_scatter', x, z, r)
    # the hanging banner of the last day, seen from the doors and from both corridors
    p('banner_last_day', -14.0, -10.75, 180, 2.35, id='banner_1'); p('banner_last_day', 14.0, 10.75, 0, 2.35, id='banner_2')
    b('w', -7.0, 'extinguisher', 1.0); b('e', 6.6, 'extinguisher', 1.0); b('w', 1.6, 'poster_bean_there', 1.2); b('w', 3.0, 'poster_safety', 1.25)
    m.scatter(['flyers_scatter', 'papers_scatter', 'flyers_scatter', 'cup_soda', 'coffee_cup_spilled'], 14)

def bellamys(m):
    p, b, on = m.put, m.back, m.on
    # window: the pedestals carry numbers, two of them are only plinths to stand on
    x, z = m.a('pose_bell_l'); p('plinth_pose', x, z, 180, id='plinth_bell_l'); x, z = m.a('pedestal_8'); p('pedestal_8', x, -13.25, 180, id='pedestal_8', extra=dict(number=8, empty=True))
    for i, x in enumerate((-29.6, -25.0, -23.75, -16.2, -12.1, -10.6)): p(f'pedestal_{i + 1}', x, -12.85, 180, id=f'pedestal_{i + 1}', extra=dict(number=i + 1))
    p('sign_sale_a', -28.55, -12.75, 180, group='w'); p('dress_form', -30.45, -13.5, 205); p('shopping_bag', -26.0, -12.8, 160); p('shopping_bag', -25.75, -13.05, 190, solid=False); p('sign_sale_b', -13.2, -12.75, 180); p('balloons', -9.75, -13.6, 0)
    # the till: Linda's side is the east side
    x, z = m.a('bellamys_counter'); c = p('counter_shop', x - .72, z, 90, id='bellamys_till'); on(c, 'register', .55, -.04, 0, id='register_bellamys'); on(c, 'postit', .12, .1, 12); on(c, 'mug', -.28, -.2, 40); on(c, 'folded_stack', -.8, .02, 6); on(c, 'daffodil_pin', -.42, .14, 30, id='daffodil_pin'); on(c, 'photo_mom', -.12, -.24, 160)
    b('e', -18.2, 'shelf_clothes'); b('e', -16.2, 'shelf_clothes'); b('e', -14.6, 'mirror_stand'); p('office_chair', -10.0, -20.7, 70); p('box_carton', -9.6, -19.6, 10, dyn=False)
    # niches of the back wall
    for i, x in enumerate((-21.6, -18.0, -14.4)): b('n', x, 'shelf_clothes', inset=.1)
    b('n', -10.8, 'dress_form', inset=.25)
    p('rack_round', -20.9, -20.2, 10); p('rack_round', -15.3, -16.9, 40); p('rack_round', -21.6, -16.6, 70); p('table_clothes', -17.7, -19.9, 0); p('table_clothes', -14.9, -20.2, 90); p('dress_form', -16.35, -19.7, 160); p('dress_form', -19.0, -15.25, 170)
    p('rack_rail', -12.6, -15.6, 0); p('rack_rail', -12.6, -17.2, 180); p('ottoman', -19.0, -21.9); p('mirror_stand', -16.2, -22.6, 172); p('clothes_heap', -17.9, -21.6, 30); p('sign_sale_c', -23.3, -17.6, 120)
    # shoes and coats in the west bay
    b('w', -15.9, 'rack_rail'); [p('shoe_shelf', x, -17.68, 180) for x in (-29.9, -28.5, -27.1)]; p('ottoman', -28.6, -15.7); p('ottoman', -26.9, -15.3); p('mirror_stand', -25.4, -17.55, 180); p('shoe_single', -28.1, -16.35, 70); p('rack_rail', -24.6, -15.8, 90); p('shoe_single', -27.75, -15.9, 200)
    p('shopping_bag', -29.35, -15.45, 60); b('e', -22.95, 'extinguisher', 1.0); b('n', -23.3, 'poster_bellamys', 1.2); m.scatter(['papers_scatter', 'shoe_single', 'flyers_scatter', 'clothes_heap', 'folded_stack'], 7, (-23, -23, -10, -14.6))

def fitting(m):
    p, b = m.put, m.back; b('w', m.a('panel_bellamys')[1], 'panel_electric', .95, id='panel_bellamys')
    x, z = m.a('fitting_2'); p('peeky_doll', x - .78, -23.6, 160, .5, id='doll_04', extra=dict(alias='peekydoll_4')); p('shoe_single', -27.4, -22.45, 185); p('shopping_bag', -26.9, -23.6, 200)
    p('folded_stack', -30.6, -23.6, 180, .5); p('clothes_heap', -25.0, -23.45, 90); b('s', -29.4, 'rack_rail'); b('s', -27.5, 'ottoman'); b('s', -26.0, 'dress_form', yaw=180, extra=dict(note='it faces the wall')); b('s', -25.1, 'poster_bellamys', 1.2); b('w', -19.2, 'mirror_stand'); p('clothes_heap', -28.6, -20.4, 200); p('shoe_single', -28.0, -19.9, 100)

def toy_kingdom(m):
    p, b, on = m.put, m.back, m.on
    # the bare shelf with the one doll that listens
    x, z = m.a('toys_echo_shelf'); s = p('shelf_toys_echo', x + .85, z, 90, id='echo_shelf', group='e'); on(s, 'echo_doll', -.42, .02, 0, 1.62, id='echo_doll'); p('shelf_toys_b', x + 1.31, z, -90, group='e')
    p('shelf_toys_a', x + .85, z - 1.68, 90, group='e'); p('shelf_toys_a', x + 1.31, z - 1.68, -90, group='e')
    x, z = m.a('toys_counter'); c = p('counter_toys', x - .75, z, -90, id='toys_till'); on(c, 'note_2', .1, .12, 8, id='note_2'); on(c, 'register', -.75, -.02, 180); on(c, 'windup_duck', .55, .15, -30); on(c, 'crackers', .8, -.1, 20); on(c, 'toybox_4', -.25, -.15, 175)
    x, z = m.a('toys_castle'); k = p('castle', x, -22.44, 180, id='castle', extra=dict(hide='hide_castle')); p('vhs_tape_5', x + .82, -22.0, 25, .025, id='tape_5'); p('plush_pile', x - .72, -23.1, 160, .02, solid=False); p('beach_ball', x + 1.95, -21.0)
    for z in (-14.2, -15.95, -17.7, -19.45): b('w', z, 'shelf_toys_a' if z in (-15.95, -19.45) else 'shelf_toys_b')
    for z in (-13.95, -15.65, -17.35, -19.05): b('e', z, 'shelf_toys_b' if z in (-15.65,) else 'shelf_toys_a')
    for x in (4.9, 6.6, 8.3): b('n', x, 'shelf_toys_a' if x != 6.6 else 'shelf_toys_b')
    p('gondola_toys', -2.0, -20.9, 0); p('gondola_toys', 4.5, -21.1, 0); p('gondola_toys', -3.6, -15.0, 25); p('gondola_toys', 4.3, -14.6, -12); p('gondola_toys', 4.6, -19.25, 0)
    p('ball_bin', -2.7, -18.9); p('ball_bin', 6.9, -18.8); p('rocking_horse', -3.9, -19.3, 140); p('rocking_horse', 8.6, -21.6, 60); p('blocks_pile', 2.0, -21.6, 40); p('windup_robot', 1.3, -20.75, 8, id='windup_robot_1'); p('toy_train', -.4, -22.6, 80); p('beach_ball', 2.6, -22.7)
    # windows, seen from the concourse
    for t, x, z, q in (('plush_pile', -7.6, -13.05, 170), ('peeky_plush_big', -3.5, -12.95, 176), ('toybox_1', -6.3, -12.75, 185), ('toybox_2', -5.95, -12.75, 178), ('toybox_5', -5.6, -12.72, 184), ('toybox_3', -5.2, -12.7, 176), ('rocking_horse', -4.5, -13.3, 215), ('toy_train', -6.9, -13.35, 95), ('blocks_pile', -2.6, -13.2, 200),
                       ('toybox_6', 4.5, -12.75, 180), ('toybox_3', 4.85, -12.75, 174), ('toybox_1', 5.25, -12.72, 186), ('plush_bear', 5.75, -12.85, 170), ('plush_elephant', 6.15, -12.75, 190), ('plush_bunny', 8.05, -12.8, 180), ('toybox_2', 8.5, -12.75, 176), ('toybox_5', 8.85, -12.75, 183), ('beach_ball', 9.3, -13.0, 0), ('balloons', 10.1, -13.1, 0)): p(t, x, z, q, dyn=False)
    x, z = m.a('pose_toys'); p('plinth_pose', x, z, 180, id='plinth_toys'); b('n', -2.55, 'poster_little_echo', 1.15); b('n', 3.4, 'poster_toy_kingdom', 1.2); b('w', -20.75, 'poster_safety', 1.4); p('ladder', 9.9, -21.0, 90); b('e', -20.4, 'poster_toy_kingdom', 1.2); p('box_open', 7.0, -22.2, 15); p('box_carton', 3.4, -22.95, 30)
    m.scatter(['ball_single', 'papers_scatter', 'windup_duck', 'ball_single', 'flyers_scatter', 'ball_single', 'ball_single'], 9)

def volthouse(m):
    p, b, on = m.put, m.back, m.on; b('n', 21, 'tv_wall', .575, inset=.012, id='tv_wall'); r = m.rng
    x, z = m.a('volt_vacuums')
    for i, dz in enumerate((-.75, 0, .75)): p('vacuum_dock', 12.35, z + dz, -90, group='v'); p('vacuum', 12.68 if i != 1 else 13.3, z + dz, -90 + (0 if i != 1 else 14), id=f'vacuum_{i + 1}', dyn=False, solid=False)
    v = m.ids['vacuum_2']; p('peeky_doll', *v.at(0, -.02), v['yaw'], .108, id='doll_10', extra=dict(alias='peekydoll_10', rides='vacuum_2'))
    x, z = m.a('volt_counter'); c = p('counter_shop', x + .7, z, 90, id='volt_till'); on(c, 'register', -.6, -.02, 0); on(c, 'laptop', .2, -.05, 8); on(c, 'postit', .62, .12, 20); on(c, 'mug', .85, -.15, 0); on(c, 'remote', -.05, .2, 60)
    b('e', m.a('panel_volt')[1], 'panel_electric', 1.02, id='panel_volt')
    # the long shelves under AUDIO and VIDEO
    aud = ['speaker_tower', 'speaker_tower', 'laptop_store', 'speaker_tower', 'crt_tv', 'speaker_tower', 'remote', 'speaker_tower', 'crt_tv', 'vcr']; vid = ['tv_flat', 'camcorder', 'tv_flat', 'vcr', 'crt_tv', 'tv_flat', 'camcorder', 'webcam', 'crt_tv', 'tv_flat']
    for i in range(9): t = aud[i]; p(t, 11.15 + max(.2, m.cat[t]['size'][2] / 2), -21.4 + i * .98, -90 + r.uniform(-5, 5), .941, solid=False)
    for i in range(9):
        z = -21.05 + i * 1.0
        if abs(z + 21) > .7: t = vid[i]; p(t, 30.85 - max(.2, m.cat[t]['size'][2] / 2), z, 90 + r.uniform(-5, 5), .941, solid=False)
    for x, z, q in ((16.2, -16.3, 90), (16.2, -19.2, 90), (25.9, -18.7, 90), (25.9, -21.2, 90)):
        t = p('table_tech', x, z, q)
        for k, it in enumerate(r.sample(['webcam', 'remote', 'smartphone', 'power_bank', 'camcorder', 'battery_pack'], 3)): on(t, it, -.6 + k * .6, .28, r.uniform(-25, 25), .905)
    b('n', 13.4, 'shelf_tech'); b('n', 28.0, 'shelf_tech'); b('n', 29.75, 'shelf_tech')
    p('tv_box', 28.0, -19.5, 90); p('tv_box', 28.22, -19.5, 90); p('hand_truck', 28.2, -18.35, 100); p('box_open', 23.8, -14.1, 20); p('box_carton', 19.6, -13.6, 14)
    # windows
    for t, x, z, q in (('crt_tv', 12.5, -12.85, 180), ('tv_box', 13.7, -12.75, 180), ('speaker_tower', 14.7, -12.8, 176), ('speaker_tower', 15.1, -12.8, 184), ('tv_flat', 16.2, -12.8, 180), ('crt_tv', 17.4, -12.85, 186), ('ring_light', 24.6, -13.2, 30), ('tripod', 25.5, -13.3, 0), ('tv_box', 28.6, -12.75, 180), ('crt_tv', 29.6, -12.85, 176)): p(t, x, z, q)
    p('camcorder', 25.5, -13.3, 0, 1.24); x, z = m.a('pose_volt'); p('plinth_pose', x, z, 180, id='plinth_volt')
    p('stool', 16.2, -17.75); p('sign_sale_b', 18.2, -14.2, 200); p('cable_coil', 27.4, -22.6, 40); p('power_strip', 15.4, -22.9, 90); p('trash_bin', 28.6, -13.4, 90); b('w', -12.75, 'poster_volthouse', 1.3); b('e', -23.0, 'extinguisher', 1.0)
    m.scatter(['papers_scatter', 'battery', 'flyers_scatter', 'postit', 'battery_pack'], 7)

def coffee(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('coffee_counter')
    c = p('counter_coffee', x, z + .68, 0, id='coffee_bar'); on(c, 'cups_stack', .25, -.22, 0); on(c, 'tray', .75, .1, 6); on(c, 'crackers', .72, .1, 30, .985); on(c, 'mug', 1.05, .2, 60)
    d = p('counter_shop', x + 3.02, z + .68, 0); on(d, 'register', -.45, 0, 0, id='register_coffee'); on(d, 'flowers_vase', .7, 0); on(d, 'magazines_fan', .15, .08, 8)
    for i, xx in enumerate((-29.75, -27.85)): b('s', xx, 'kitchen_counter')
    b('s', -26.0, 'prep_table'); b('s', -24.35, 'shelf_metal'); p('trash_bin', -23.3, 19.55, 0); p('box_carton', -23.3, 18.95, 20, dyn=False)
    for i in range(11): t = m.rng.choice(['mug', 'mug', 'mug', 'coffee_cup', 'cups_stack']); p(t, -28.0 + i * .74, 19.72, m.rng.uniform(-60, 60), 1.792 if i % 3 else 2.192)
    p('peeky_doll', -20.15, 19.7, 10, 1.792, id='doll_01', extra=dict(alias='peekydoll_1'))
    x, z = m.a('coffee_table'); T = m.table
    T(x, z - .78, 'cafe_table', 'cafe_chair', (0, 180), .6, 0, (('coffee_cup', .1, -.1), ('magazine_1', -.14, .08, 20))); T(-29.3, 14.2, 'cafe_table', 'cafe_chair', (90, 270), .6, 35, (('mug', .1, .05), ('tray', -.05, -.1, 10))); T(-26.0, 14.9, 'cafe_table', 'cafe_chair', (20, 200), .6, 0, (('coffee_cup', 0, .1),)); T(-18.3, 13.5, 'cafe_table', 'cafe_chair', (80, 180), .6, 0, (('coffee_cup_spilled', 0, 0, 40),)); T(-22.3, 17.0, 'cafe_table', 'cafe_chair', (10, 130, 250), .6, 0, (('newspaper', 0, .03, 12),))
    s = b('e', 16.6, 'sofa'); on(s, 'magazine_3', .4, .1, 30); p('ottoman', -18.75, 16.7); b('e', 18.6, 'planter_snake'); p('planter_fern', -30.2, 12.85, 0); b('e', 14.7, 'poster_bean_there', 1.25); b('w', 15.6, 'menu_board_coffee', 1.35); b('w', 13.4, 'poster_band', 1.25)
    p('planter_snake', -20.3, 12.75); m.scatter(['papers_scatter', 'coffee_cup', 'flyers_scatter'], 3, (-30, 13, -18, 17))

def entrance(m):
    p, b, on = m.put, m.back, m.on; z = m.a('panel_entrance')[1]; b('e', z, 'panel_electric', .95, id='panel_entrance'); b('e', z - 1.0, 'crank_box', .95, id='crank_box'); b('e', z + 1.15, 'extinguisher', 1.0)
    w = b('w', 17.6, 'bench'); on(w, 'flowers_vase', .55, 0, 0, id='flowers_1'); on(w, 'newspaper', -.5, 0, -10); b('w', 19.0, 'trash_bin'); b('w', 20.4, 'atm', id='atm_2')
    for v in (13.6, 15.4): b('w', v, 'poster_frame', 1.05); b('w', v, 'poster_closing' if v < 14 else 'poster_living_window', 1.09, off=.03)
    b('e', 13.4, 'poster_frame', 1.05); b('e', 13.4, 'poster_history', 1.09, off=.03); b('e', 15.3, 'gumball_machine')
    p('mall_map', -5.7, 12.75, 180, id='mall_map_4'); p('peeky_standee', 5.6, 12.8, 190, id='peeky_standee_2'); p('sign_sale_a', 4.0, 15.5, 200); p('sign_sale_c', -4.2, 15.4, 165); p('banner_last_day', 0, 14.6, 180, 2.4, id='banner_3')
    p('stanchion_rope', -4.6, 21.0, 80); p('stanchion_rope', 4.6, 21.0, 100); p('planter_snake', -6.4, 21.8); p('planter_snake', 6.4, 21.2); p('wet_floor_sign', 2.9, 19.4, 30); p('balloons', -6.3, 14.5); b('w', 16.4, 'payphone', .72); m.scatter(['flyers_scatter', 'papers_scatter', 'cup_soda', 'flyers_scatter'], 6)

def restrooms(m):
    p, b, on = m.put, m.back, m.on; p('peeky_doll', 7.42, 19.55, -60, 0, id='doll_03', extra=dict(alias='peekydoll_3')); b('s', 12.6, 'shelf_cleaning'); b('s', 14.3, 'mop_bucket', yaw=20); p('wet_floor_sign', 13.0, 17.2, 160); p('ceiling_sprinkler_leak', 13.3, 16.6); b('e', 13.1, 'trash_bin'); b('s', 11.2, 'trash_bag', yaw=30)
    p('coffee_cup', 16.5, 17.9, 0, .87); p('postit', 16.62, 14.6, 90, .87); p('shopping_bag', 9.9, 19.5, 30); b('n', 14.6, 'poster_safety', 1.3); b('n', 9.9, 'poster_missing_sam', 1.2); b('n', 16.0, 'extinguisher', 1.0); b('s', 15.6, 'trash_bag', yaw=200); b('n', 13.6, 'poster_cctv_notice', 1.2); m.scatter(['papers_scatter', 'cup_soda'], 3)

def stairs(m):
    p, b = m.put, m.back
    if m.st == 'G': b('e', -7.0, 'extinguisher', 1.0); b('w', -6.2, 'poster_safety', 1.3); p('ladder', -35.2, -7.2, 100); p('boxes_stack', -33.9, -7.5, 180); p('box_carton', -32.4, -7.4, 15, dyn=False); p('trash_bag', -34.9, -4.0, 30); p('coffee_cup', -31.7, -6.4); m.scatter(['papers_scatter', 'flyers_scatter'], 2, (-35, -6.6, -32, -2.6))
    elif m.st == 'F': b('e', 7.35, 'extinguisher', 1.0); b('s', -34.6, 'boxes_stack'); b('s', -33.0, 'mop_bucket', yaw=90); b('w', 8.0, 'trash_bin'); b('s', -32.0, 'poster_safety', 1.3); p('papers_scatter', -33.6, 8.2, 40)
    else:
        b('e', -3.2, 'extinguisher', 1.0); b('w', -5.6, 'crate'); b('w', -7.0, 'crate_small'); b('n', -33.6, 'pallet_wrapped'); b('n', -32.1, 'boxes_stack'); b('w', -3.6, 'barrel'); b('e', 3.4, 'hand_truck'); b('s', -32.4, 'shelf_metal'); b('s', -34.4, 'trash_bag'); b('s', -35.1, 'trash_bag', yaw=70); p('pipe_loose', -34.4, -3.2, 80); b('e', -5.0, 'poster_safety', 1.3); b('e', 6.2, 'filing_cabinet'); m.scatter(['papers_scatter', 'shoe_single', 'coffee_cup_spilled'], 4)

def closed_shop(m):
    """let since 2019: what the last tenant did not carry out"""
    p, b = m.put, m.back; c = (m.x0 + m.x1) / 2; b('s', m.x0 + 1.2, 'shelf_metal'); b('s', m.x0 + 3.0, 'boxes_stack'); b('w', m.z0 + 3.4, 'counter_shop'); b('e', m.z0 + 3.2, 'rack_rail'); b('e', m.z0 + 5.6, 'crate'); p('ladder', c + .8, m.z0 + 3.6, 30); p('mannequin_parts', c - 1.2, m.z0 + 5.2, 20); p('box_open', c + 1.4, m.z0 + 5.6, 10); p('sign_sale_c', c - .4, m.z0 + 2.0, 188); p('trash_bag', c + 2.2, m.z0 + 1.6, 40); p('mirror_stand', c - 2.2, m.z1 - 1.0, 20); p('wire_spool_small', c + .3, m.z0 + 4.6, 0); m.scatter(['papers_scatter', 'flyers_scatter'], 5)


# ==================================================================== FIRST FLOOR
def concourse_f(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('scooter_start'); p('scooter', x, z, 90, id='scooter_1', dyn=False, extra=dict(start='scooter_start')); p('scooter_stand', x + .2, -7.3, 180); p('scooter', -.9, -7.3, 172, id='scooter_f_2')
    # the scooter lap round the gallery; they stay where they are knocked
    for i, (x, z) in enumerate(((-6.8, -10.0), (-9.6, -7.6), (-16.8, -8.2), (-20.6, -9.9), (-24.4, -8.0), (-27.0, -3.6), (-28.9, 2.4), (-26.4, 6.4), (-19.0, 8.4), (-8.8, 9.5), (-3.4, 7.7), (3.9, 9.4), (10.9, 8.3), (17.0, 9.4), (24.2, 8.1), (27.6, 3.2), (26.2, -5.4), (17.6, -8.4), (8.8, -9.7), (4.2, -7.6))): c = p('traffic_cone', x, z, m.rng.uniform(-90, 90), id=f'cone_{i + 1}')
    c = m.ids['cone_7']; p('party_hat', c['pos'][0], c['pos'][2], 0, .46, solid=False, dyn=False, extra=dict(note='somebody gave one cone a hat'))
    p('planter_box', -20, 0, 0); p('planter_box', -22.2, 0, 0); p('planter_box', 24.9, 0, 90)
    for x, z, q in ((-20.0, -.95, 0), (-22.2, .95, 180), (22.4, -1.35, 0), (22.4, 1.35, 180), (6.5, -6.75, 0), (-5.6, -6.75, 0), (6.3, 6.75, 180), (-6.4, 6.75, 180), (-18.2, 3.6, 90)): t = p('bench', x, z, q); m.rng.random() < .6 and on(t, m.rng.choice(['magazine_2', 'coffee_cup', 'newspaper', 'cup_soda']), m.rng.uniform(-.6, .6), 0, m.rng.uniform(-40, 40))
    s = b('s', -1.4, 'bench'); on(s, 'crackers', .3, .02, 30); on(s, 'cup_soda', .55, 0)
    for x, z in ((-23.9, .1), (20.9, -1.9), (8.1, 6.9), (-7.9, -6.9), (-29.9, 5.2), (28.9, 5.8), (5.4, 11.3)): p('trash_bin', x, z, m.rng.uniform(-8, 8))
    p('kiosk_cart', -16.4, -4.2, 90, id='kiosk_cart_3'); p('kiosk_cart', 26.6, -7.7, 35, id='kiosk_cart_4'); p('stool', -15.3, -4.6); p('peeky_ride', -16.4, 5.2, -60, id='peeky_ride_3'); p('peeky_standee', 13.0, -10.9, 180, id='peeky_standee_3')
    b('e', 1.2, 'vending_machine', id='vending_2'); b('e', 2.3, 'soda_machine', id='soda_2'); b('e', 3.2, 'gumball_machine'); b('e', -3.0, 'payphone', .72); b('e', 8.2, 'extinguisher', 1.0); b('w', 6.4, 'extinguisher', 1.0); b('w', 3.8, 'poster_film_love_late', 1.2); b('w', -4.0, 'poster_film_captain_toast', 1.2); b('w', -2.6, 'poster_arcade_night', 1.2)
    p('mall_map', 12.9, 11.3, 0, id='mall_map_5'); p('mall_map', -11.6, -10.6, 180, id='mall_map_6'); b('s', 7.6, 'poster_monster_burger', 1.2); b('s', 11.2, 'poster_missing_sam', 1.2); b('s', 15.4, 'poster_history', 1.2)
    p('sign_sale_b', -5.0, -11.1, 180); p('sign_sale_c', 25.6, -11.1, 176); p('escalator_sign', 10.45, -6.0, -90); p('escalator_sign', 10.45, -2.3, -90); p('balloons', 4.6, -11.2)
    p('highchair', -29.8, 11.1, -100); p('highchair', -29.2, 11.3, -80); p('wet_floor_sign', 16.6, 6.2, 10); p('mop_bucket', 17.4, 6.7, 200); p('planter_fern', 20.6, 11.3, 0); p('planter_fern', 24.0, 11.3, 0); b('s', 26.4, 'bench'); b('s', 17.8, 'bench')
    m.scatter(['flyers_scatter', 'cup_soda', 'papers_scatter', 'popcorn_bucket', 'flyers_scatter', 'popcorn_spill'], 13)

def cinema_foyer(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('cinema_popcorn'); c = p('counter_concession', x - .98, z, -90, id='concession'); on(c, 'popcorn_bucket', -.9, .1); on(c, 'popcorn_bucket', -.68, -.05); on(c, 'popcorn_bucket', -.8, -.25); on(c, 'register_food', .1, -.1, 0); on(c, 'cups_stack', .9, -.15, 10); on(c, 'cup_soda', .55, .15); on(c, 'tray', 1.25, .05, 4)
    b('w', -13.1, 'popcorn_machine', id='popcorn_machine'); b('w', -14.4, 'soda_machine'); p('popcorn_spill', -27.3, -12.85, 60); p('popcorn_bucket', -26.9, -13.4, 30)
    x, z = m.a('cinema_box'); t = p('ticket_booth', x + 1.42, z, 90, id='ticket_booth'); p('stanchion_rope', -12.75, -12.85, 0); b('s', -13.3, 'lightbox_nowshowing', 2.3, id='nowshowing'); x, z = m.a('pose_cinema'); p('plinth_pose', x, z, 180, id='plinth_cinema')
    b('n', -20.4, 'bench'); b('n', -24.4, 'peeky_standee', yaw=6, id='cinema_standee'); b('n', -16.3, 'trash_bin'); b('n', -25.55, 'trash_bin'); b('s', -25.0, 'mop_bucket', yaw=70); b('s', -24.0, 'wet_floor_sign', yaw=160); [b('s', x, 'poster_' + q, 1.15) for x, q in ((-26.4, 'film_quiet_floor'), (-25.6, 'film_love_late'), (-15.2, 'film_captain_toast'))]; b('s', -16.1, 'planter_snake'); b('n', -12.5, 'extinguisher', 1.0)
    m.scatter(['popcorn_spill', 'cup_soda', 'papers_scatter', 'popcorn_bucket'], 5, (-26, -15.2, -13, -12.8))

def cinema(m):
    p, b, on = m.put, m.back, m.on; r = m.rng
    for i in range(9):
        x = -25.4 + i * 1.35
        for j, z in enumerate((-21.245, -18.755)): p('cinema_seats', x, z, 90, group='seats', id=f'cinema_row_{i + 1}{"ab"[j]}')
        for _ in range(2):
            if r.random() < .6: p(r.choice(['popcorn_bucket', 'cup_soda', 'popcorn_spill', 'tray']), x + .62, r.uniform(-22.2, -17.8), r.uniform(-90, 90), dyn=False)
    p('cinema_seat_down', -27.35, -20.0, -90, id='cinema_seat_wrong', extra=dict(note='the only seat that faces the audience'))
    x, z = m.a('cinema_projector'); p('projector', x - .98, z, 90, id='projector'); c = p('road_case', -9.65, -18.9, 90); on(c, 'note_3', .2, .1, 10, id='note_3'); on(c, 'film_reels_stack', -.2, 0, 20); p('film_reel', -10.6, -18.55, 30, dyn=False); c = p('crate_small', -9.6, -17.7, 80); on(c, 'mug', 0, 0); b('e', -16.8, 'trash_bag'); p('stool', -10.5, -21.25)
    p('peeky_doll', -30.55, -23.62, -60, id='doll_05', extra=dict(alias='peekydoll_5')); b('n', -10.0, 'extinguisher', 1.0); b('w', -16.55, 'speaker_tower', yaw=-10); b('s', -23.5, 'mop_bucket', yaw=100); b('s', -22.6, 'trash_bag'); b('n', -28.8, 'stanchion'); b('s', -28.5, 'stanchion'); m.scatter(['popcorn_spill', 'papers_scatter', 'cup_soda'], 6, (-29, -23.4, -10, -16.6))

def playhouse(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('play_stage'); s = p('stage_play', .5, -22.93, 180, id='play_stage_deck'); on(s, 'vhs_tape_4', .9, .1, 200, id='tape_4'); on(s, 'mic_stand', -.35, -.1, 0); on(s, 'plush_bear', 1.3, -.3, 10); on(s, 'plush_bunny', 1.0, -.45, -8); on(s, 'windup_robot', -1.25, -.2, 20); on(s, 'crackers', .55, .3, 40)
    p('ballpit', 6.0, -19.8, 0, id='ballpit', solid=False, extra=dict(hide='hide_ballpit', surface=.42)); p('beach_ball', 8.4, -21.6, 0, .44, solid=False); x, z = m.a('play_slide'); p('slide', x + .1, z - 1.75, -90, id='slide')
    p('foam_blocks', -1.6, -17.0, 30); p('blocks_pile', -3.2, -16.6, 60); p('rug_play', -3.6, -18.2, 8); p('plush_elephant', -3.5, -18.4, 150); p('toy_train', -4.2, -17.7, 40); p('blocks_pile', -2.9, -18.8, 10)
    b('w', -18.0, 'bench', inset=.05); on(m.ids['playhouse_bench_1'], 'magazine_3', .4, 0, 20); on(m.ids['playhouse_bench_1'], 'coffee_cup', -.5, 0)
    for i, x in enumerate((5.0, 8.1)): t = m.table(x, -14.6, 'party_table', 'chair_kid', (), .6); [p('chair_kid', x + dx, -14.6 + s * .62, (180 if s < 0 else 0) + m.rng.uniform(-12, 12), group=t.group) for dx in (-.5, 0, .5) for s in (-1, 1) if (dx, s, i) != (0, 1, 1)]; [on(t, 'party_hat', dx, .2 * s, 0) for dx, s in ((-.5, 1), (.45, -1))]; on(t, 'cup_soda', .1, .12)
    p('balloons', 6.55, -14.3); p('balloons', 9.6, -13.2); b('n', 10.3, 'chair_kid', yaw=180, extra=dict(note='turned to the wall')); p('shoe_shelf', 8.3, -16.42, 180); p('shoe_single', 7.35, -16.2, 160); p('shoe_single', 7.5, -16.12, 175); x, z = m.a('pose_play'); p('plinth_pose', x, z, 180, id='plinth_play')
    b('e', m.a('panel_playhouse')[1], 'panel_electric', .95, id='panel_playhouse', inset=.08); b('e', -15.4, 'gumball_machine', inset=.08); b('e', -13.0, 'extinguisher', 1.05, inset=.08); p('peeky_standee', 4.4, -12.75, 180, id='peeky_standee_4'); p('peeky_plush_big', 6.6, -12.75, 184); p('plush_pile', -7.6, -12.95, 170); p('peeky_plush_big', -3.1, -12.8, 178); p('rocking_horse', -8.0, -14.7, -60)
    b('n', -3.6, 'poster_playhouse', 1.3); b('n', -5.0, 'poster_birthday', 1.3); b('n', -6.3, 'poster_peeky_smile', 1.3); b('w', -19.9, 'shelf_toys_b', inset=.05); b('n', -8.3, 'trash_bin', inset=.05); p('ball_bin', -6.4, -14.1); p('balls_loose', 5.2, -16.0, 20); p('balls_loose', 1.0, -19.0, 100); m.scatter(['ball_single'] * 5 + ['papers_scatter', 'plush_bunny', 'party_hat'], 14)

def arcade(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('arcade_claw'); c = p('claw_machine', x - 1.09, z, -90, id='claw_machine'); p('peeky_doll', *c.at(.12, .1), -80, 1.0, id='doll_02', extra=dict(alias='peekydoll_2', won=True)); b('w', -16.6, 'claw_machine', id='claw_machine_2'); x, z = m.a('arcade_dance'); p('dance_machine', x, z - 1.22, 180, id='dance_machine')
    x, z = m.a('arcade_cabinet'); p('arcade_1', x + 1.0, z, 90, id='arcade_cabinet', group='row')
    for i, (dz, t) in enumerate(((-1.7, 'arcade_2'), (-.85, 'arcade_1'), (.85, 'arcade_2'), (1.7, 'arcade_1'))): p(t, x + 1.0, z + dz, 90, group='row')
    for i, x in enumerate((21.6, 22.5, 23.4, 24.3, 25.2, 26.1)): b('n', x, 'arcade_2' if i % 2 else 'arcade_1', group='n')
    for z in (-18.2, -19.4): b('w', z, 'arcade_3', group='race')
    for i, x in enumerate((21.6, 22.5, 23.4)): p('arcade_1' if i % 2 else 'arcade_2', x, -19.35, 180, group='isl'); p('arcade_2' if i % 2 else 'arcade_1', x, -20.25, 0, group='isl')
    p('hockey_table', 24.9, -16.0, 90, id='hockey_table'); p('ball_single', 24.7, -14.6); b('e', -14.0, 'change_machine', id='change_machine'); b('e', -15.2, 'soda_machine'); b('e', -16.1, 'gumball_machine'); b('e', m.a('panel_arcade')[1], 'panel_electric', 1.12, id='panel_arcade')
    for x, z, q in ((27.75, -20.95, 0), (27.6, -18.5, 0), (21.5, -18.3, 0), (22.6, -22.2, 0), (25.3, -22.3, 0), (23.3, -21.5, 0), (13.9, -13.3, 0), (15.2, -13.4, 0)): p('stool', x, z, m.rng.uniform(-90, 90))
    for x in (16.4, 28.6): b('s', x, 'bench', inset=.05)
    b('s', 13.2, 'cafe_table'); b('s', 14.5, 'cafe_table'); p('cup_soda', 13.2, -12.5, 0, .74); p('tray_mess', 14.5, -12.55, 20, .74); p('trash_bin', 25.2, -12.6, 0); p('trash_bin', 18.0, -12.7, 0); b('w', -13.2, 'poster_arcade_night', 1.35); b('w', -23.5, 'extinguisher', 1.12); b('n', 12.6, 'poster_band', 1.35); b('n', 14.0, 'shelf_toys_a', extra=dict(note='prize shelf')); p('wet_floor_sign', 19.6, -14.0, 20); p('stanchion_rope', 15.9, -18.6, 0)
    m.scatter(['coins_scatter', 'cup_soda', 'papers_scatter', 'popcorn_spill', 'cup_soda', 'popcorn_bucket'], 10)

def food_court(m):
    p, b, on = m.put, m.back, m.on; r = m.rng; x, z = m.a('food_table'); C = 1.041
    # Danny's table: his side stays free
    t = m.table(x, z - .8, 'food_table', 'food_chair', (0, 180, 270), .64); on(t, 'tray', -.18, -.1, 10); on(t, 'cup_soda', .28, -.12)
    n = 0
    for tz in (14.55, 18.75):
        for tx in (-26.7, -23.3, -19.9, -13.4, -6.7) if tz < 16 else (-26.7, -23.3, -19.9, -13.4, -10.0, -6.7):
            n += 1; seats = [(0, 90, 180, 270), (45, 225), (0, 120, 240), (0, 180), (90, 270)][n % 5]; st = [(('tray_mess', .08, .05, 20),), (('tray_meal', -.1, 0, -15), ('cup_soda', .28, .1)), (), (('fries_small', .1, .12, 30), ('burger_small', -.1, 0)), (('tray_mess', 0, -.1, 70), ('newspaper', .1, .2, 20))][n * 3 % 5]
            m.table(tx, tz + r.uniform(-.12, .12), 'food_table', 'food_chair', seats, r.uniform(.62, .72), r.uniform(-20, 20), st)
    p('highchair', -24.45, 17.7, 30, extra=dict(note='the tray is set'))
    # units at the back of the stalls and what stands on the counters (fixed counters: top +1.04, z 21.85..22.42)
    for xc, u in ((-23, 'station_noodle'), (-17.6, 'station_burger'), (-11.2, 'station_pizza'), (-5.4, 'station_cone')): b('s', xc, u)
    for xc, t, z, q in ((-20.75, 'statue_noodle', 22.13, 0), (-24.6, 'register_food', 22.1, 0), (-23.4, 'tray_stack', 22.12, 4), (-22.4, 'cups_stack', 22.15, 0), (-18.9, 'register_food', 22.1, 0), (-18.0, 'tray_stack', 22.14, -5), (-15.4, 'cups_stack', 22.12, 0), (-14.75, 'tray_meal', 22.12, 8), (-12.9, 'register_food', 22.1, 0), (-11.6, 'pizza_pie', 22.13, 0), (-10.8, 'pizza_pie', 22.13, 40), (-10.1, 'pizza_box', 22.12, 10), (-8.75, 'statue_pizza', 22.14, 0), (-6.9, 'register_food', 22.1, 0), (-5.6, 'pretzel', 22.1, 30), (-5.1, 'cups_stack', 22.13, 0), (-3.75, 'statue_cone', 22.13, 0)): p(t, xc, z, q, C, solid=False)
    for i in range(3): p('pizza_box', -10.1, 22.12, 10 + i * 9, C + .043 * (i + 1), solid=False)
    p('giant_burger', -14.05, 21.15, 0, id='giant_burger'); p('napkin_station', -20.0, 21.35, 0); p('trash_bin', -20.9, 21.3, 0); p('trash_bin', -8.3, 21.3, 0); p('trash_bin', -30.4, 15.0, -90); p('trash_bin', -3.6, 15.4, 90)
    # kitchen
    x, z = m.a('hide_kitchen'); p('fridge_kitchen', x - .17, z + .22, -90, id='fridge_kitchen', extra=dict(hide='hide_kitchen')); b('s', -27.0, 'prep_table'); p('peeky_doll', -28.55, 23.63, 20, 1.94, id='doll_11', extra=dict(alias='peekydoll_11')); [p(t, x, 23.62, q, 1.94) for t, x, q in (('cups_stack', -28.0, 0), ('tray_stack', -27.4, 5), ('mug', -26.8, 0))]; p('tray_stack', -28.2, 22.02, 0, 1.15); p('cups_stack', -26.6, 22.02, 90, 1.15)
    b('w', m.a('panel_food')[1], 'panel_electric', .95, id='panel_food'); b('w', 20.4, 'hall_of_shame', 1.2, id='hall_of_shame'); b('w', 21.4, 'extinguisher', 1.0); b('e', 18.0, 'poster_monster_burger', 1.2); b('e', 20.9, 'extinguisher', 1.0); b('e', 14.2, 'poster_closing', 1.2); b('e', 17.2, 'highchair'); b('e', 16.5, 'highchair', yaw=8)
    p('wet_floor_sign', -24.9, 20.6, 170); p('peeky_standee', -28.9, 12.75, 178, id='peeky_standee_5'); p('stanchion_rope', -17.6, 20.65, 0); p('sign_sale_c', -5.0, 12.9, 200)
    m.scatter(['cup_soda', 'fries_small', 'papers_scatter', 'popcorn_spill', 'cup_soda', 'crackers', 'tray'], 12, (-29.5, 13, -5, 21))

def security(m):
    p, b, on = m.put, m.back, m.on; b('s', 1, 'monitors', .9, inset=.02, id='monitors', extra=dict(screens='monitor_1..8')); x, z = m.a('security_desk'); d = p('security_desk', x - .1, z + .755, 0, id='guard_desk'); on(d, 'note_9', -.55, .18, 8, id='note_9'); on(d, 'mug', .98, .0, 0, id='mug_guard'); on(d, 'crackers', .85, .25, 30); on(d, 'keycard_a', -.9, .15, 20); on(d, 'photo_mom', 1.05, -.25, 10); on(d, 'clipboard', -.95, -.15, 12)
    p('office_chair', x - 1.6, z - .55, 215); b('s', 4.25, 'lever_release', 1.0, id='release_lever'); x, z = m.a('hide_locker_sec'); p('locker', x + .15, z, -90, id='locker_security', extra=dict(hide='hide_locker_sec')); b('w', 15.5, 'lockers_row'); b('w', 18.7, 'filing_cabinet'); b('w', 19.35, 'filing_cabinet'); c = b('n', 5.0, 'desk_office'); on(c, 'form_police', .1, .1, 10); on(c, 'mug', -.45, .2); on(c, 'form_police', -.15, .15, -20)
    p('office_chair', 4.9, 13.5, 20); b('e', 14.1, 'filing_cabinet'); b('e', 18.8, 'shelf_metal'); b('e', 15.85, 'cork_photo_wall', 1.35, off=.032, id='cork_photo_wall'); b('e', 17.55, 'fan_floor'); p('trash_bin', 6.45, 13.0, 90); b('n', .4, 'poster_duty_roster', 1.25, id='duty_roster'); b('n', -1.0, 'clock_wall', 2.0, id='clock_security'); b('n', -2.0, 'poster_cctv_notice', 1.15); b('s', 5.6, 'extinguisher', 1.0); p('box_carton', -2.4, 17.35, 80, dyn=False); p('trash_bag', 6.3, 16.85, 40)
    m.scatter(['papers_scatter', 'coffee_cup_spilled', 'postit', 'form_police'], 5)

def exit_corridor(m):
    p, b = m.put, m.back; [b('s', x, t, yaw=q) for x, t, q in ((11.9, 'trash_bag', 20), (12.55, 'trash_bag', 100), (13.55, 'boxes_stack', 0), (14.8, 'mop_bucket', 90), (16.2, 'shelf_cleaning', 0), (18.0, 'shelf_metal', 0), (20.2, 'hand_truck', 0), (21.4, 'crate_small', 6), (23.2, 'pallet_boxes', 0), (25.2, 'mannequin_crate', 0), (26.4, 'barrel', 0))]; p('wet_floor_sign', 15.6, 14.1, 30); b('n', 14.3, 'extinguisher', 1.0); b('n', 12.0, 'poster_safety', 1.3); b('n', 19.5, 'clock_wall', 2.1); b('n', 21.6, 'poster_duty_roster', 1.25); b('n', 24.6, 'corkboard', 1.2);
    p('traffic_cone', 22.2, 14.4); p('pipe_loose', 19.3, 12.5, 0); p('flyers_scatter', 24.5, 13.2, 30); m.scatter(['papers_scatter', 'cup_soda', 'shoe_single'], 5, (9.8, 12.6, 27.2, 14.0))

def exit_lobby(m):
    p, b = m.put, m.back; x, z = m.a('exit_keypad'); b('e', z, 'keypad', 1.15, id='keypad'); d = m.d['doors'].get('d_exit'); b('e', d['pos'][2] if d else 17, 'exit_bar', .98, id='exit_bar', solid=False, extra=dict(on='d_exit')); b('s', 29.6, 'pallet_wrapped'); b('s', 31.0, 'trash_bag', yaw=20); b('s', 31.8, 'trash_bag', yaw=140); b('s', 32.6, 'trash_bin'); b('w', 17.4, 'boxes_stack'); b('w', 16.2, 'filing_cabinet'); b('n', 30.2, 'bench'); b('n', 32.4, 'planter_snake', extra=dict(note='dead since spring')); b('e', 18.9, 'extinguisher', 1.0); b('e', 14.3, 'poster_safety', 1.3); b('n', 31.7, 'clock_wall', 2.2)
    p('scooter', 30.6, 17.1, 60, id='scooter_dead'); p('form_police', 33.5, 16.05, 100, .006); p('keys_ring', 33.1, 18.5, 40, .006); m.scatter(['papers_scatter', 'flyers_scatter', 'cup_soda'], 4)


# ==================================================================== BASEMENT
def svc_west(m):
    p, b, on = m.put, m.back, m.on; b('n', -28.4, 'shelf_metal'); b('n', -26.6, 'pallet_boxes'); b('n', -24.8, 'boxes_stack'); b('n', -15.6, 'mannequin_crate'); b('n', -14.4, 'mannequin_crate', yaw=5); b('n', -13.2, 'crate'); b('s', -27.4, 'trash_bag', yaw=30); b('s', -26.7, 'trash_bag', yaw=120); b('s', -25.6, 'barrel'); b('s', -24.0, 'hand_truck'); b('s', -16.6, 'workbench'); b('s', -14.6, 'lockers_row'); b('s', -13.0, 'mop_bucket', yaw=90)
    b('s', -22.4, 'extinguisher', 1.0); b('n', -22.6, 'poster_safety', 1.3); b('s', -18.4, 'clock_wall', 2.1); p('pipe_loose', -23.0, .9, 10); on(m.ids['svc_west_crate_1'], 'mannequin_head', .1, 0, 200); m.scatter(['papers_scatter', 'coffee_cup_spilled', 'flyers_scatter'], 4)
def svc_n(m):
    p, b, on = m.put, m.back, m.on; b('n', -8.6, 'road_case'); b('n', -7.4, 'road_case', yaw=4); b('n', -5.4, 'backdrop_roll'); b('n', -3.0, 'director_chair', yaw=10); b('n', 2.6, 'chairs_audience_row'); b('n', 5.4, 'studio_light', yaw=20); b('n', 6.7, 'crate'); b('n', 8.0, 'rack_rail'); b('s', -5.6, 'mannequin_crate'); b('s', -4.2, 'boxes_stack'); b('s', 4.6, 'pallet_wrapped'); b('s', 6.2, 'trash_bag', yaw=50)
    p('cable_coil', -4.4, -9.8, 20); b('n', -1.9, 'poster_living_window', 1.3); b('s', 2.6, 'extinguisher', 1.0); b('s', -2.2, 'clock_wall', 2.1); p('rubble_small', 1.4, -7.75, 30); p('tag_foot', -.9, -9.7, 40, .004); m.scatter(['papers_scatter', 'shoe_single', 'flyers_scatter'], 4, (-10, -10, 10, -8.4))
def svc_s(m):
    p, b, on = m.put, m.back, m.on; b('s', -8.0, 'pallet_wrapped'); b('s', -6.3, 'barrel'); b('s', -5.6, 'barrel'); b('s', -4.2, 'crate'); b('s', 4.4, 'shelf_metal'); b('s', 6.2, 'pallet_boxes'); b('s', 8.2, 'trash_bag'); b('n', -4.2, 'pew', id='pew_outside'); b('n', 3.4, 'crate_small'); on(m.ids['svc_s_crate_small_1'], 'hymn_books', 0, .02, 10); on(m.ids['svc_s_crate_small_1'], 'candle_tall', -.2, -.12); b('n', 5.2, 'boxes_stack'); b('n', -2.0, 'flowers_vase', off=.1); b('n', -6.0, 'extinguisher', 1.0); b('n', 6.6, 'poster_safety', 1.3); p('forklift_jack', 9.0, 8.4, 150)
    b('s', 2.6, 'clock_wall', 2.1); p('traffic_cone', -2.2, 10.2); m.scatter(['papers_scatter', 'cup_soda', 'coins_scatter'], 4)
def svc_w(m):
    p, b = m.put, m.back; p('ladder', -7.72, -5.0, 0); b('e', -3.4, 'wire_spool'); b('e', -1.6, 'crate_small'); b('e', 3.6, 'boxes_stack'); b('e', 5.0, 'boxes_stack'); b('w', -5.6, 'filing_cabinet'); b('w', -4.9, 'filing_cabinet'); b('w', 4.4, 'pallet_boxes'); b('w', 5.8, 'trash_bag'); b('e', 1.8, 'poster_safety', 1.3); b('w', -3.6, 'poster_duty_roster', 1.3); b('w', 3.0, 'extinguisher', 1.0); p('wire_spool_small', -8.0, -2.4, 0); m.scatter(['papers_scatter', 'battery', 'coffee_cup_spilled'], 3)
def svc_e(m):
    p, b, on = m.put, m.back, m.on; b('e', -4.6, 'workbench', id='workbench_svc'); b('w', 4.2, 'barrel'); b('w', 4.9, 'barrel'); b('w', -4.4, 'shelf_metal'); b('e', 4.0, 'crate'); b('e', 5.3, 'crate_small'); b('w', 1.6, 'hand_truck'); b('w', -2.6, 'trash_bag', yaw=20); p('pipe_loose', 9.8, 5.9, 80); b('w', 0, 'corkboard', 1.25); b('w', -1.2, 'extinguisher', 1.0); on(m.ids['svc_e_crate_1'], 'toolbox', 0, 0, 12); p('fur_tuft', 9.1, 1.6, 40, .004); m.scatter(['papers_scatter', 'cup_soda'], 3)
def svc_lift(m):
    p, b = m.put, m.back; b('n', 16.2, 'crate'); b('n', 12.0, 'boxes_stack'); b('s', 16.2, 'trash_bag', yaw=15); b('s', 15.6, 'trash_bag', yaw=80); b('s', 12.0, 'filing_cabinet'); b('s', 12.45, 'poster_safety', 1.4); p('traffic_cone', 16.5, .95); m.scatter(['papers_scatter'], 2)

def chapel(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('chapel_cross'); b('n', x, 'cross', 2.24, id='cross')
    a = p('altar', x, z + 1.3, 180, id='altar', solid=True); on(a, 'candle_tall', -.72, -.1); on(a, 'candle_tall', .72, -.1); on(a, 'flowers_vase', .42, -.2); on(a, 'hymn_book', -.2, .1, 14)
    x, z = m.a('chapel_candles'); s = p('candle_stand', x, z - .72, 180, id='candle_rack'); on(s, 'candle', .3, .17, 0, .62, id='candle_1', extra=dict(lit=True)); on(s, 'candle_n', -.02, .15, 0, .66, id='candle_n', extra=dict(lit=False, ngplus='lit')); on(s, 'candle', -.32, .17, 0, .62, id='candle_2')
    p('candle', -3.3, -6.55, 20, .502, id='candle_3'); p('candle', 3.1, -6.6, 40, .502, id='candle_4'); p('candle', 3.75, -6.5, 0, .502, id='candle_5'); p('candles_cluster', -4.0, -6.6, 30, .502)
    x, z = m.a('chapel_angel'); g = p('angel', 6.24, z - .42, 90, id='angel', extra=dict(swap='angel_open')); p('peeky_doll', 6.74, -4.35, 100, .975, id='doll_08', extra=dict(alias='peekydoll_8')); p('flowers_vase', 5.55, -4.25, 0)
    for i, z in enumerate((-1.6, -.2, 1.2, 2.6)):
        for s in (-1, 1):
            if (i, s) == (2, 1): continue
            q = p('pew', s * 2.35, z, m.rng.uniform(-3, 3)); m.rng.random() < .7 and on(q, m.rng.choice(['hymn_book', 'hymn_books', 'hymn_book']), m.rng.uniform(-.6, .6), 0, m.rng.uniform(-30, 30))
    p('pew_broken', 4.6, 5.0, 25); p('lectern', 1.75, -4.75, 180, id='lectern'); on(m.ids['lectern'], 'hymn_book', 0, 0, 0); p('beam_fallen', -4.9, 5.2, 60); p('rubble_b', 6.0, .3, 100); p('rubble_small', -5.8, -3.4, 30); p('rubble_small', 5.6, 2.9, 200); p('rubble_small', -5.9, 3.2, 90); p('coins_scatter', .6, .1, 0); p('coins_scatter', -.5, 1.7, 60); p('coins_scatter', 3.9, -.6, 20); p('candle_tall', -1.35, -4.9, 0); p('candle_tall', 6.55, -5.6, 0, dyn=False)
    p('ladder', -5.9, .4, -90, extra=dict(note='left by the men who fitted the glass')); m.scatter(['rubble_small', 'hymn_book', 'hymn_book', 'fur_tuft'], 5, (-6, -4, 6, 6))

def mannequin_storage(m):
    p, b, on = m.put, m.back, m.on; r = m.rng; x, z = m.a('storage_bench'); s = p('storage_bench', x + .82, z, 90, id='storage_bench'); on(s, 'note_4', .1, .2, 10, id='note_4'); on(s, 'porcelain_hand', -.35, .15, 30); on(s, 'tag_hold', .55, .2, 40); on(s, 'mannequin_head', -.78, -.05, 24); on(s, 'tag_foot', .7, .1, -20)
    b('e', -7.9, 'shelf_mannequin'); b('e', -9.75, 'shelf_mannequin'); b('e', -11.6, 'shelf_mannequin'); b('e', -13.45, 'shelf_mannequin'); b('e', -20.6, 'mannequin_crate'); b('e', -21.75, 'mannequin_crate', yaw=-4); b('e', -3.4, 'shelf_metal')
    for z in (-19.6, -13.6):
        for x in (-28.0, -26.15): p('shelf_mannequin', x, z, 0, group=f's{z}'); p('shelf_mannequin', x, z - .62, 180, group=f's{z}')
    for x, z, g in ((-15.6, -13.4, 'e'), (-15.6, -17.3, 'ne'), (-24.3, -13.6, 's-13.6'), (-27.2, -9.3, 'sw')): p('shelf_mannequin', x, z, 0, group=g); p('shelf_mannequin', x, z - .62, 180, group=g)
    # what never got a shelf: crated bodies between the rows
    p('mannequin_crate', -17.35, -13.7, 90); p('mannequin_crate', -17.4, -17.3, 84); p('crate', -17.5, -18.5, -8); p('mannequin_crate', -25.0, -17.1, 12); p('mannequin_crate', -26.2, -16.8, -6); p('crate', -27.5, -16.9, 4); on(m.ids['mannequin_storage_crate_2'], 'mannequin_head', .1, 0, 160)
    p('pallet_boxes', -16.0, -8.6, 5); p('crate_small', -17.2, -8.4, 30); p('crate_open', -21.6, -8.2, -70); p('mannequin_parts', -21.9, -9.6, 20); p('barrel', -22.8, -16.9, 0); p('ladder', -18.6, -20.9, 80); p('pallet_wrapped', -20.9, -21.9, 3); p('mannequin_crate', -22.6, -21.9, 176)
    p('shelf_mannequin', -26.6, -5.2, 0, group='s'); p('shelf_mannequin', -26.6, -5.82, 180, group='s'); b('s', -28.6, 'pallet_wrapped'); b('s', -26.0, 'crate'); b('s', -24.6, 'crate_small'); b('s', -16.8, 'crate'); b('s', -15.7, 'boxes_stack'); b('s', -23.2, 'hand_truck')
    p('crate_open', -15.1, -20.6, 15); p('mannequin_parts', -15.0, -19.05, 60); p('mannequin_crate', -17.4, -21.8, 170); p('crate', -24.0, -21.6, 20); p('crate_small', -24.6, -19.1, 40); on(m.ids['mannequin_storage_crate_4'], 'mannequin_torso', 0, .02, 30); p('mannequin_parts', -25.4, -11.6, 100); p('pallet', -17.6, -10.6, 8); on(m.ids['mannequin_storage_pallet_1'], 'mannequin_torso', -.3, 0, 20); on(m.ids['mannequin_storage_pallet_1'], 'mannequin_leg', .2, .1, 80)
    x, z = m.a('pose_storage'); p('plinth_pose', x, z, 180, id='plinth_storage')
    # the pigeonholes hold what has not been put together yet; number 41 is empty and swept
    for i in range(18):
        if r.random() < .55: p(r.choice(['mannequin_torso', 'mannequin_leg', 'mannequin_head', 'mannequin_arm', 'box_carton']), -30.5, -22.37 + i * 1.05, r.uniform(-120, -60), .105, solid=False)
    for i in range(18):
        if r.random() < .5 and i != 4: p(r.choice(['mannequin_torso', 'mannequin_leg', 'mannequin_head', 'box_carton']), -29.37 + i * 1.028, -23.5, r.uniform(150, 210), .105, solid=False)
    x, z = m.a('storage_back'); p('peeky_doll', -30.48, -22.72, -70, .105, id='doll_06', extra=dict(alias='peekydoll_6')); b('s', -18.2, 'extinguisher', 1.0); b('e', -16.0, 'poster_safety', 1.4); b('e', -15.1, 'clock_wall', 2.1)
    m.scatter(['tag_foot', 'papers_scatter', 'mannequin_arm', 'tag_hold', 'papers_scatter', 'shoe_single'], 12)

def archive(m):
    p, b, on = m.put, m.back, m.on; k = 0
    for z in (5.35, 7.4, 11.4, 13.45):
        for x in (-28.29, -25.88): k += 1; p('archive_shelf', x, z, 0 if k % 2 else 180, id=f'archive_shelf_{k}', group=f'a{z}')
    for z in (11.3, 13.5):
        for x in (-16.35, -13.94): k += 1; p('archive_shelf', x, z, 0 if k % 2 else 180, id=f'archive_shelf_{k}', group=f'a{z}')
    x, z = m.a('hide_archive'); p('locker', x - .15, z, 90, id='locker_archive', extra=dict(hide='hide_archive')); b('e', z - 1.27, 'lockers_row'); b('e', z + 1.27, 'lockers_row'); s = p('bench', x - 3.2, z + 1.75, 0); on(s, 'note_10', .1, .05, 8, id='note_10'); on(s, 'shoe_single', -.5, .05, 60)
    # the table in the middle: 1991 to 1997
    x, z = m.a('archive_center'); t = p('desk_home', x, z + 1.05, 180, id='archive_table'); on(t, 'note_7', .1, .1, 6, id='note_7'); on(t, 'lamp_table', -.55, -.12); on(t, 'photo_strip', .4, .18, 30); on(t, 'magazine_2', .5, -.12, 14); on(t, 'form_police', -.2, -.05, -20); on(t, 'vhs_misc_2', .15, -.2, 80)
    # the player for the tapes
    x, z = m.a('archive_vcr'); c = p('av_cart', x - .86, z, -90, id='archive_tv', extra=dict(deck='vcr', role='vcr')); on(c, 'vhs_misc_1', .28, .2, 90); p('chair_audience', -26.6, 22.4, 125); p('crate_small', -28.8, 22.3, 10); on(m.ids['archive_crate_small_1'], 'vhs_misc_3', .1, 0, 20); on(m.ids['archive_crate_small_1'], 'vhs_misc_4', -.12, .06, 100); on(m.ids['archive_crate_small_1'], 'vhs_misc_1', -.1, .05, 80, .54); p('fuse_box_empty', -28.3, 19.7, 30, .006)
    b('s', -24.9, 'shelf_lostfound', id='lostfound'); b('s', -22.6, 'shelf_lostfound', id='lostfound_2'); p('box_open', -23.4, 22.6, 20); p('plush_bunny', -22.2, 22.75, 200); p('backpack', -25.5, 22.95, 190, solid=False)
    x, z = m.a('archive_office'); d = p('desk_office', x + .76, z, 90, id='archive_desk'); on(d, 'vhs_tape_2', -.45, .2, 20, id='tape_2'); on(d, 'note_6', .05, .2, 5, id='note_6'); on(d, 'mug', .3, .0); on(d, 'photo_mom', .62, .1, 14, id='photo_nell'); p('office_chair', x - .3, z + 1.25, 60); b('e', 23.1, 'filing_cabinet'); b('e', 22.45, 'filing_cabinet'); b('s', -16.4, 'filing_cabinet'); b('s', -15.85, 'filing_cabinet'); b('s', -15.3, 'filing_cabinet'); b('s', -13.6, 'corkboard', 1.25); b('s', -12.2, 'clock_wall', 2.0, id='clock_archive'); b('e', 19.6, 'planter_snake', extra=dict(note='dead'))
    b('e', 9.6, 'extinguisher', 1.0); b('e', 16.2, 'shelf_metal'); b('w', 18.2, 'boxes_stack'); b('w', 16.6, 'boxes_stack'); b('n', -22.6, 'boxes_stack'); b('n', -17.0, 'hand_truck'); b('n', -15.4, 'crate'); p('ladder', -22.6, 9.4, 80); p('box_open', -13.0, 9.4, 0); b('w', 23.0, 'corkboard', 1.25); b('s', -19.6, 'poster_contestants', 1.35, id='poster_contestants'); b('s', -20.9, 'poster_history', 1.2)
    m.scatter(['papers_scatter', 'form_police', 'magazine_1', 'papers_scatter', 'calendar_page', 'newspaper'], 14)

def studio_1996(m):
    p, b, on = m.put, m.back, m.on
    x, z = m.a('studio_pedestal'); p('pedestal_7', x, z, 180, id='pedestal_7', extra=dict(number=7))
    for i in range(1, 9):
        a = m.pts[f'studio_plinth_{i}']; q = p('plinth_pose', a['pos'][0], a['pos'][2], a['yaw'], id=f'studio_plinth_prop_{i}', extra=dict(number=i, empty=i == 8))
        if i < 8: on(q, 'name_plaque', 0, .56, 0, 0, id=f'plaque_{i}')
    x, z = m.a('studio_control'); c = p('control_desk', x + .92, z, 90, id='control_desk'); on(c, 'vhs_tape_6', -.75, .28, 12, id='tape_6'); on(c, 'mug', 1.05, .28, 0); on(c, 'clipboard', .7, .3, 10); on(c, 'crackers', -1.0, .3, 40); v = p('av_cart', x + .93, z - 1.8, 90, id='studio_tv', extra=dict(deck='vcr', role='vcr')); on(v, 'vhs_tape_1', -.28, .21, 86, id='tape_1'); p('office_chair', x + .1, z + 1.15, -60)
    p('tv_camera_1996', -2.7, -15.6, -14, id='tv_camera_1'); p('tv_camera_1996', 2.6, -16.4, 12, id='tv_camera_2'); d = p('director_chair', .85, -15.35, -6); on(d, 'note_5', 0, .05, 5, .46, id='note_5'); p('clapperboard', .62, -15.0, 170); p('mic_stand', -1.3, -20.4, 0); p('boom_mic', -6.9, -18.6, -60, id='boom_mic'); p('applause_sign_stand', 3.0, -12.3, -8, id='applause_sign'); p('cable_coil', -3.4, -17.2, 30); p('cable_coil', 1.7, -17.6, 100)
    p('studio_light', -7.3, -20.4, -130, id='studio_light_1'); p('studio_light', 7.4, -20.3, 130, id='studio_light_2'); p('studio_light', 7.3, -16.4, 100, id='studio_light_3')
    # dressing corner behind the set
    x, z = m.a('hide_studio'); p('wardrobe', x + .08, z, -90, id='wardrobe_studio', extra=dict(hide='hide_studio')); u = b('n', -7.9, 'vanity', id='vanity_1'); on(u, 'note_8', .1, .1, 8, id='note_8'); on(u, 'wig_stand', -.5, -.02, 12); on(u, 'peeky_doll', .56, -.07, -25, id='doll_12', extra=dict(alias='peekydoll_12')); b('n', -5.7, 'costume_peeky', yaw=10, id='costume_peeky'); b('w', -20.4, 'rack_rail'); p('stool', -7.7, -22.9, 0); p('shoe_single', -8.9, -23.2, 30); p('coffee_cup', -7.7, -23.55, 0, .785)
    # flats and cases on the other side
    b('n', 9.6, 'crate'); b('n', 7.2, 'backdrop_roll'); b('e', -21.3, 'road_case'); b('e', -20.3, 'road_case'); p('ladder', 5.7, -22.9, 180); b('e', -16.0, 'crate_small'); on(m.ids['studio_1996_road_case_1'], 'toolbox', 0, 0, 8); b('w', -16.0, 'road_case'); b('w', -19.35, 'poster_duty_roster', 1.3); b('e', -19.35, 'extinguisher', 1.0); b('s', 9.3, 'poster_living_window', 1.3); b('s', 2.1, 'extinguisher', 1.0)
    m.scatter(['papers_scatter', 'flyers_scatter', 'coffee_cup', 'vhs_misc_2', 'postit'], 8, (-8, -20.4, 8, -15.4))

def generator(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('generator_main'); p('generator', x, z - 1.05, 180, id='generator'); b('e', m.a('generator_panel')[1], 'breaker', .02, id='breaker', solid=True); b('n', m.a('generator_valve')[0], 'valve', .87, id='valve_generator')
    x, z = m.a('generator_fuel'); [p('fuel_can', 12.2 + dx, z + dz, q, dyn=False, id=f'fuel_can_{i + 1}') for i, (dx, dz, q) in enumerate(((0, .1, 80), (.05, -.5, 100), (-.55, .3, 85), (-.5, -.45, 70)))]; b('w', -22.4, 'barrel'); b('w', -23.2, 'barrel'); b('n', 13.0, 'barrel'); b('n', 14.6, 'shelf_metal'); b('w', -19.8, 'poster_safety', 1.4)
    x, z = m.a('hide_generator'); p('locker', x - .15, z, 90, id='locker_generator', extra=dict(hide='hide_generator')); b('e', z, 'shelf_metal'); b('e', z - 2.0, 'lockers_row'); b('n', 25.0, 'workbench', id='workbench_generator'); b('n', 27.2, 'crate'); b('n', 28.6, 'crate_small'); b('e', -22.2, 'pallet_wrapped'); b('e', -20.2, 'wire_spool'); b('e', -18.6, 'boxes_stack'); b('e', -10.9, 'crate_small'); b('e', -10.2, 'crate_small', yaw=5); p('peeky_doll', 30.62, -11.55, 100, id='doll_09', extra=dict(alias='peekydoll_9'))
    p('toolbox', 18.7, -12.6, 30, dyn=False); p('wire_spool', 17.2, -20.4, 20); p('pallet_boxes', 24.6, -19.4, 90); p('pallet_boxes', 20.0, -4.6, 0); p('barrel', 17.0, -5.9); p('barrel', 17.4, -5.3); p('barrel', 26.9, -19.1); b('s', 18.6, 'boxes_stack'); b('s', 22.6, 'crate'); b('s', 24.4, 'shelf_metal'); b('s', 27.6, 'hand_truck'); b('s', 16.4, 'extinguisher', 1.0); b('w', -5.4, 'shelf_metal'); b('w', -11.0, 'boiler_tank'); b('w', -13.2, 'pipes_wall', .5); p('ladder', 26.4, -9.4, 70); p('pipe_loose', 24.0, -9.0, 100); p('ceiling_sprinkler_leak', 22.6, -12.2); p('fan_floor', 19.0, -17.6, 200); p('trash_bag', 28.2, -7.0, 0); p('fuse', 29.8, -12.2, 40, .004); b('w', -15.6, 'crate')
    p('traffic_cone', 18.0, -9.9); p('traffic_cone', 24.1, -16.2); m.scatter(['papers_scatter', 'battery', 'coffee_cup_spilled', 'fuse', 'wire_spool_small'], 8)

def boiler(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('boiler_valve_a'); p('valve', 30.27, z, 90, .87, id='valve_boiler_a'); x, z = m.a('boiler_valve_b'); p('valve', 11.79, z, -90, .87, id='valve_boiler_b'); x, z = m.a('boiler_valve_c'); p('valve', x, 23.16, 0, .87, id='valve_boiler_c'); p('peeky_doll', x + .33, 23.72, 170, id='doll_07', extra=dict(alias='peekydoll_7'))
    x, z = m.a('hide_boiler'); p('locker', x - .15, z, 90, id='locker_boiler', extra=dict(hide='hide_boiler')); b('e', z, 'shelf_metal'); b('e', z + 1.9, 'lockers_row'); b('e', z - 1.7, 'filing_cabinet')
    b('w', 6.2, 'boiler_tank'); b('w', 7.6, 'boiler_tank'); b('w', 9.6, 'pipes_wall', .9); b('w', 12.0, 'barrel'); b('w', 15.6, 'shelf_metal'); b('n', 17.4, 'workbench', id='workbench_boiler'); b('n', 19.8, 'crate'); b('s', 15.0, 'pallet_boxes'); b('s', 17.0, 'pallet_wrapped'); b('s', 18.8, 'barrel'); b('s', 19.5, 'barrel'); b('s', 24.9, 'boxes_stack'); b('s', 29.4, 'trash_bag'); b('s', 30.2, 'trash_bag', yaw=70); b('e', 20.0, 'crate'); b('e', 18.4, 'wire_spool'); b('n', 27.6, 'boxes_stack')
    # somebody slept where it is warm
    p('bed_single', 24.6, 3.4, 90, id='night_bed'); p('nightstand', 23.1, 2.45, 180); on(m.ids['boiler_nightstand_1'], 'lamp_table', 0, 0); p('shoe_single', 24.3, 4.25, 10); p('shoe_single', 24.45, 4.28, 20); p('photo_mom', 23.0, 2.62, 160, .535)
    p('ceiling_sprinkler_leak', 27.4, 11.6); p('mop_bucket', 27.9, 12.3, 60); p('ladder', 18.6, 11.4, 20); p('toolbox', 19.5, 11.6, 60, dyn=False); p('pipe_loose', 22.6, 16.2, 10); p('pipe_loose', 23.3, 16.9, 25); p('hand_truck', 16.4, 15.8, 40); p('wet_floor_sign', 26.8, 13.1, 200); b('w', 13.4, 'extinguisher', 1.0); b('n', 15.6, 'poster_safety', 1.3); b('s', 22.6, 'clock_wall', 2.1); m.scatter(['papers_scatter', 'coffee_cup_spilled', 'battery', 'newspaper'], 7)

def loading(m):
    p, b, on = m.put, m.back, m.on; x, z = m.a('hide_loading'); p('crate_hide', x + .01, z, -90, id='crate_hide', extra=dict(hide='hide_loading')); x, z = m.a('loading_crates'); c = p('crate', x - .75, z - 1.15, 8); on(c, 'vhs_tape_7', .1, .12, 20, id='tape_7'); on(c, 'tag_hold', -.25, .1, 60); p('crate', x - .9, z + 1.35, -6); p('crate_small', x - 1.0, z + 1.35, 12, .815, solid=False); p('crate_open', x + .9, z + 2.1, 190)
    p('pallet_boxes', -4.7, 14.0, 6); p('pallet_wrapped', -4.3, 18.2, 95); p('pallet_wrapped', 4.6, 13.7, 0); p('pallet_boxes', 6.6, 19.2, 88); p('pallet_wrapped', 5.0, 17.8, 4); p('forklift_jack', 3.3, 16.0, 150, id='forklift_jack'); p('pallet', -2.6, 21.9, 20); p('pallet', -2.58, 21.88, 26, .145, solid=False); b('n', -5.2, 'shelf_metal'); b('n', -7.2, 'shelf_metal'); b('n', 3.8, 'boxes_stack'); b('n', 7.0, 'shelf_metal'); b('n', 8.9, 'mannequin_crate'); b('n', 10.0, 'mannequin_crate', yaw=4); b('w', 12.7, 'barrel'); b('w', 13.4, 'barrel'); b('w', 15.0, 'pallet_wrapped')
    b('e', 13.4, 'trash_bag'); b('e', 14.4, 'trash_bag', yaw=60); b('e', 15.6, 'wire_spool'); b('e', 20.6, 'workbench', id='workbench_loading'); b('e', 22.6, 'crate'); b('s', 8.4, 'pallet_boxes'); b('s', 6.4, 'hand_truck'); b('s', -6.0, 'mop_bucket'); b('s', -4.9, 'extinguisher', 1.0); b('n', 2.6, 'extinguisher', 1.0); b('n', -2.8, 'poster_safety', 1.3); b('n', -3.7, 'poster_duty_roster', 1.25); b('n', 5.5, 'clock_wall', 2.1); p('traffic_cone', -4.1, 20.6); p('traffic_cone', 4.1, 20.7); p('traffic_cone', 1.9, 21.0); p('mannequin_parts', 2.6, 22.6, 20); p('box_open', -6.9, 17.6, 30)
    m.scatter(['papers_scatter', 'flyers_scatter', 'coffee_cup_spilled', 'box_carton', 'tag_foot'], 9)


ROOMS = dict(concourse_g=concourse_g, bellamys=bellamys, fitting=fitting, toy_kingdom=toy_kingdom, volthouse=volthouse, coffee=coffee, closed_shop_a=closed_shop, entrance=entrance, restrooms=restrooms, closed_shop_b=closed_shop, stairs_g=stairs, concourse_f=concourse_f, cinema_foyer=cinema_foyer, cinema=cinema, playhouse=playhouse, arcade=arcade,
             food_court=food_court, security=security, exit_corridor=exit_corridor, exit_lobby=exit_lobby, stairs_f=stairs, stairs_b=stairs, svc_west=svc_west, svc_n=svc_n, svc_s=svc_s, svc_w=svc_w, svc_e=svc_e, svc_lift=svc_lift, chapel=chapel, mannequin_storage=mannequin_storage, archive=archive, studio_1996=studio_1996, generator=generator, boiler=boiler, loading=loading)
# ids other code asks for by name
STABLE = ['peeky_statue', 'tv_wall', 'scooter_1', 'photo_booth', 'claw_machine', 'popcorn_machine', 'echo_doll', 'castle', 'generator', 'breaker', 'monitors', 'cross', 'angel', 'giant_burger', 'dance_machine', 'ballpit', 'projector', 'archive_tv', 'studio_tv', 'arcade_cabinet', 'keypad', 'crank_box', 'release_lever'] + [f'candle_{i}' for i in range(1, 6)] + [f'pedestal_{i}' for i in range(1, 9)] + [f'tape_{i}' for i in range(1, 8)] + [f'note_{i}' for i in range(1, 11)] + [f'doll_{i:02d}' for i in range(1, 13)]
# marks that stand in or on a prop on purpose (he sits, hides, poses there): reachable within 1 m instead of 0.45 m
INSIDE = {'bench_w', 'bench_e', 'photo_booth_inside', 'cinema_seat', 'pedestal_8', 'studio_pedestal', 'scooter_start', 'security_locker', 'peeky_statue', 'play_stage', 'fitting_2', 'info_desk', 'generator_panel', 'security_monitors', 'play_ballpit', 'boiler_valve_c', 'toys_castle'}
# through the castle gate he goes on his knees
LOW = {'toys_castle'}
# the story puts people there: under the statue, and behind the glass of the 1996 window (closed on every side by the room model)
STAGED = {'peeky_statue', 'studio_window', 'studio_pedestal', 'pose_studio'}
STAFF = {'fitting', 'restrooms', 'closed_shop_a', 'closed_shop_b', 'stairs_g', 'stairs_f', 'stairs_b'}   # no wide path asked for
CELL = .1


class Grid:
    """floor of a storey as cells of 0.1 m; blocked where a body of radius r would touch something between 0.3 m and top"""
    def __init__(g, m, st, r, top=1.75):
        g.m = m; g.st = st; R = [q['rect'] for q in m.d['rooms'].values() if q['storey'] == st]; g.x0 = min(q[0] for q in R) - .5; g.z0 = min(q[1] for q in R) - .5; g.w = int((max(q[2] for q in R) + .5 - g.x0) / CELL) + 1; g.h = int((max(q[3] for q in R) + .5 - g.z0) / CELL) + 1; g.c = bytearray(b'\1' * (g.w * g.h))
        for q in R:
            for j in range(g.j(q[1]), g.j(q[3]) + 1): a = j * g.w; g.c[a + g.i(q[0]):a + g.i(q[2]) + 1] = bytes(g.i(q[2]) + 1 - g.i(q[0]))
        for b in m.solids(st):
            if b[4] >= top or b[5] <= .3: continue
            e = math.hypot(b[2], b[3]) + r if b[6] else 0; ex, ez = (e, e) if b[6] else (b[2] + r, b[3] + r)
            for j in range(max(0, g.j(b[1] - ez)), min(g.h, g.j(b[1] + ez) + 1)):
                z = g.z0 + j * CELL
                for i in range(max(0, g.i(b[0] - ex)), min(g.w, g.i(b[0] + ex) + 1)):
                    if not g.c[j * g.w + i] and near(b, g.x0 + i * CELL, z) < r - 1e-6: g.c[j * g.w + i] = 1
    def i(g, x): return round((x - g.x0) / CELL)
    def j(g, z): return round((z - g.z0) / CELL)
    def snap(g, x, z, reach, inside=None):
        best = None; n = int(reach / CELL) + 1; ci, cj = g.i(x), g.j(z)
        for j in range(max(0, cj - n), min(g.h, cj + n + 1)):
            for i in range(max(0, ci - n), min(g.w, ci + n + 1)):
                if not g.c[j * g.w + i] and (inside is None or g.within(i, j, inside)):
                    d = math.hypot(g.x0 + i * CELL - x, g.z0 + j * CELL - z)
                    if d <= reach and (best is None or d < best[0]): best = (d, j * g.w + i)
        return best and best[1]
    def within(g, i, j, r): return r[0] <= g.x0 + i * CELL <= r[2] and r[1] <= g.z0 + j * CELL <= r[3]
    def flood(g, start, rect=None):
        seen = {start}; q = [start]
        while q:
            k = q.pop()
            for n in (k - 1, k + 1, k - g.w, k + g.w):
                if n not in seen and not g.c[n] and (rect is None or g.within(n % g.w, n // g.w, rect)): seen.add(n); q.append(n)
        return seen


def check(m):
    bad = []; d = m.d
    for p in m.out:
        r = d['rooms'][p.room]['rect']
        if not (r[0] - .01 <= p['pos'][0] <= r[2] + .01 and r[1] - .01 <= p['pos'][2] <= r[3] + .01): bad.append(f"{p['id']} stands outside {p.room}")
    for st in d['storeys']:
        fx = m.fixed(st); S = [(p, m.boxes(p)) for p in m.out if p.st == st and p['solid']]
        doors = []
        for n, x in d['doors'].items():
            if x['storey'] == st and not x.get('hidden'): q = x['pos']; w = x['w'] / 2 + .05; doors.append((n, (q[0], q[2], w, .85, 0, 2, 0) if x['axis'] == 'x' else (q[0], q[2], .85, w, 0, 2, 0)))
        for i, (p, bs) in enumerate(S):
            wall = m.cat[p['type']]['wall']
            for b in bs:
                for f in fx:
                    if b[4] < f[5] - .02 and b[5] > f[4] + .02 and p['id'] != 'tv_wall' and (o := overlap(b, f, .03 if not wall else .1)): bad.append(f"{p['id']} is {o:.2f} m inside the building at {[round(v, 2) for v in f[:4]]}")
                for n, q in doors:
                    if p['id'] != 'exit_bar' and not p['dynamic'] and b[4] < 2 and near(q, b[0], b[1]) < 3 and (o := overlap(b, q, .02)): bad.append(f"{p['id']} is {o:.2f} m in the way of {n}")
            for p2, b2 in S[i + 1:]:
                if (p.group and p.group == p2.group and p.room == p2.room) or p['dynamic'] or p2['dynamic'] or math.hypot(p['pos'][0] - p2['pos'][0], p['pos'][2] - p2['pos'][2]) > 6: continue
                if any(a[4] < b[5] - .02 and a[5] > b[4] + .02 and overlap(a, b, .035) for a in bs for b in b2): bad.append(f"{p['id']} runs into {p2['id']}")
        A = {n: a for n, a in m.pts.items() if a['storey'] == st and n not in STAGED}; low = Grid(m, st, .3, 1.25); g = Grid(m, st, .3); seen = {}   # low: on his knees, for the ways into the hiding places
        for n, a in A.items():
            hide = n in d['hide'] or n in d['pose'] or n in INSIDE or n.startswith('studio_plinth'); G = low if n in d['hide'] or n in LOW else g; c = G.snap(a['pos'][0], a['pos'][2], 1.05 if hide else .45)
            if c is None: bad.append(f'no room to stand at {n}'); continue
            if not seen: first = next(iter(A)); seen = {id(G): G.flood(c), id(low): low.flood(c)}
            if c not in seen[id(G)]: bad.append(f'{n} cannot be reached from {next(iter(A))}')
        w = Grid(m, st, .68)
        for n, r in d['rooms'].items():
            if r['storey'] != st or n in STAFF: continue
            R = r['rect']; T = {}
            for k, x in d['doors'].items():
                if x['storey'] == st and not x.get('hidden') and not x.get('exterior') and x['w'] >= 1.4 and x['kind'] != 'lift':
                    q = x['pos']
                    for s in (-1, 1):
                        a = (q[0], q[2] + s * 1.0) if x['axis'] == 'x' else (q[0] + s * 1.0, q[2])
                        if R[0] < a[0] < R[2] and R[1] < a[1] < R[3]: T[k] = a
            for k, x in A.items():
                if x['pos'][0] > R[0] and x['pos'][0] < R[2] and R[1] < x['pos'][2] < R[3] and (k.endswith(('_center', '_door', '_mid')) or k.startswith(('corridor_', 'gallery_'))): T[k] = (x['pos'][0], x['pos'][2])
            seen = None
            for k, (x, z) in T.items():
                c = w.snap(x, z, 1.3, R)
                if c is None: bad.append(f'{n}: no 1.4 m of free floor near {k}'); continue
                if seen is None: seen = w.flood(c, R)
                elif c not in seen: bad.append(f'{n}: the way to {k} is narrower than 1.36 m')
    return bad


def build(data, strict=True):
    m = Mall(data)
    for n in data['rooms']:
        if n not in ROOMS: print('props: nobody has dressed', n); continue
        m.enter(n); ROOMS[n](m)
    if m.missing: raise AssertionError(f'types missing from the catalogue: {sorted(m.missing)}')
    lost = [i for i in STABLE if i not in m.ids]; bad = ([f'stable ids missing: {lost}'] if lost else []) + check(m); build.mall = m
    if bad and strict: raise AssertionError(f'{len(bad)} problems\n  ' + '\n  '.join(bad))
    build.bad = bad; return [dict(p) for p in m.out]


def plan(m, folder):
    from PIL import Image, ImageDraw
    k = 26
    for st in m.d['storeys']:
        g = Grid(m, st, .3); im = Image.new('RGB', (int(g.w * CELL * k), int(g.h * CELL * k)), '#f4f1ea'); D = ImageDraw.Draw(im); X = lambda x, z: ((x - g.x0) * k, (z - g.z0) * k)
        for b in m.fixed(st): D.polygon([X(*c) for c in corners(b)], fill='#8a8f98' if b[5] > .5 else '#c9ccd2')
        for p in sorted((p for p in m.out if p.st == st), key=lambda p: p['pos'][1]):
            a, b = p['size'][0] / 2, p['size'][2] / 2; D.polygon([X(*p.at(u * a, v * b)) for u, v in ((1, 1), (-1, 1), (-1, -1), (1, -1))], fill='#e08b4a' if p['solid'] and not p['dynamic'] else '#7fb7e8' if p['dynamic'] else '#efd9a0', outline='#4a3520'); D.line([X(*p.at(0, 0)), X(*p.at(0, b))], fill='#4a3520')
            if max(p['size'][0], p['size'][2]) > .5: D.text((X(*p.at(0, 0))[0] - 18, X(*p.at(0, 0))[1] - 5), p['type'][:12], fill='#101010')
        for n, a in m.pts.items():
            if a['storey'] == st: x, y = X(a['pos'][0], a['pos'][2]); D.ellipse((x - 4, y - 4, x + 4, y + 4), fill='#d01030'); q = math.radians(a['yaw']); D.line((x, y, x - 14 * math.sin(q), y - 14 * math.cos(q)), fill='#d01030', width=2); D.text((x + 5, y + 3), n, fill='#a00020')
        im.save(os.path.join(folder, f'plan_{st}.png'))


if __name__ == '__main__':
    d = json.load(open(os.path.join(ROOT, 'game', 'Assets', 'StreamingAssets', 'layout.json'))); L = build(d, strict=False); print(len(L), 'props;', len(build.bad), 'problems'); print('\n'.join(build.bad))
    if '--map' in sys.argv: plan(build.mall, sys.argv[sys.argv.index('--map') + 1])
