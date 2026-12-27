"""The public toilets of the larger plan: a lobby without a door, men, women, accessible, cleaner; the same again upstairs.
Glazed tile to door height, painted plaster above, a low grid ceiling, a service duct between the two sides.
Pans, basins, cubicles, mirrors and dryers are props of the plan and are not modelled here. Lamps stand where the plan has them (`lights`)."""
from lib.arch import *
Z = {}
def zone(f): Z[f.__name__] = f; return f
H = 3.0
def lamps(z, key, power=46, r=.13, **k):
    for x, _, zz in L['lights'].get(key, {}).get('fittings', []): z.down(x, zz, z.y + H, power, '#fff0da', r, 'mat_enamel_stone', 118, **k)
def shell(z, dado, line, floor='mat_tile_grime', edge='mat_glaze_black', drains=()):
    x0, z0, x1, z1 = z.i; S = [(z.reg.difference(z.reg.buffer(-.16, join_style=2)), edge)]
    for x, zz in drains: S += [(sbox(x - .15, zz - .15, x + .15, zz + .15), 'mat_wall_grime'), (circle(x, zz, .075, 20), 'mat_steel')]
    z.floor(floor, S); z.walls([(0, H, 'mat_wall_stone'), (0, 2.15, 'mat_tile_white'), (0, .3, dado), (1.5, 1.65, line)], casing='mat_steel'); z.flat(z.reg, '-y', z.y + H, 'mat_ceil_tile')
    P = [Point(p[0], p[2]).buffer(.35) for k in L['lights'].values() if k['room'] == z.rid for p in k['fittings']]; z.services(z.y + H, P, step=2.4, air=4.8, talk=99, smoke=5, air_a=.6)
def patch(z, sd, v, y, w, h, kind=0):
    """a place where the plumber went in: tiles off, old glue, or a sheet of ply on four screws"""
    with z.at(z.on(sd, v), T(0, y, 0)):
        if kind: z.extrude(rrect(-w / 2, 0, w / 2, h, .01), 0, .014, 'mat_osb', bevel=.002); [z.extrude(circle(a * (w / 2 - .05), h / 2 + b * (h / 2 - .05), .012, 8), .014, .019, 'mat_steel') for a in (-1, 1) for b in (-1, 1)]
        else:
            n, m = round(w / .2), round(h / .2); R_ = random.Random(int(v * 100) + ord(sd)); q = {(i, j) for i in range(n) for j in range(m)}; [q.discard((c * (n - 1) + R_.choice((0, 0, 1 - 2 * c)), d_ * (m - 1))) for c, d_ in R_.sample([(0, 0), (1, 0), (0, 1), (1, 1)], 2)]; g = unary_union([sbox(-w / 2 + i * .2, j * .2, -w / 2 + i * .2 + .2, j * .2 + .2) for i, j in sorted(q)]); z.flat(g, '+z', .002, 'mat_concrete'); [z.flat(sbox(-w / 2 + i * .2 + .02, j * .2 + .03, -w / 2 + i * .2 + .17, j * .2 + .16), '+z', .0035, 'mat_wall_grime') for i, j in sorted(q) if R_.random() < .45]
def hatch(z, sd, v, y=.35, w=.6, h=.9):
    with z.at(z.on(sd, v), T(0, y, 0)): z.extrude(rrect(-w / 2, 0, w / 2, h, .01), 0, .012, 'mat_enamel_stone', bevel=.003); z.extrude(sbox(-w / 2 + .03, .03, w / 2 - .03, h - .03).difference(sbox(-w / 2 + .036, .036, w / 2 - .036, h - .036)), .012, .0135, 'mat_plastic_black'); z.extrude(circle(w / 2 - .08, h / 2, .016, 10), .012, .022, 'mat_steel')
def screens(z, mat='mat_tile_white'):
    """free standing screen walls of the plan inside this room"""
    for q in L['walls']:
        if q.get('what') != 'screen' or q['storey'] != z.st: continue
        t = q['t'] / 2; b = sbox(q['a'], q['c'] - t, q['b'], q['c'] + t) if q['axis'] == 'x' else sbox(q['c'] - t, q['a'], q['c'] + t, q['b'])
        if not z.reg.buffer(.2).contains(b.centroid): continue
        x0, z0, x1, z1 = b.bounds; z.box(x0, q['y0'], z0, x1, q['y1'] - .02, z1, mat, b=.004, skip='-y'); z.box(x0 - .008, q['y1'] - .02, z0 - .008, x1 + .008, q['y1'], z1 + .008, 'mat_steel', b=.004)
def sign(z, sd, v, txt, y=2.3):
    with z.at(z.on(sd, v), T(0, y, 0)): t, w = font.outline(txt, .11, 'sansb'); b = max(.36, w / 2 + .09); z.extrude(rrect(-b, 0, b, .24, .03), 0, .018, 'mat_enamel_brown', bevel=.004); z.flat(affinity.translate(t, 0, .065), '+z', .0185, 'mat_plastic_cream')
def lobby(z, up=False):
    """ground: x 7..17 z 12..14.2, upstairs: x 7..15 z 15..17.2"""
    shell(z, 'mat_glaze_oxblood' if not up else 'mat_glaze_bottle', 'mat_glaze_oxblood' if not up else 'mat_glaze_bottle', 'mat_terrazzo_cream', 'mat_terrazzo_charcoal'); lamps(z, 'main_' + z.rid, 52)
    for d, t in ((('d_wc_m', 'MEN'), ('d_wc_w', 'WOMEN'), ('d_wc_acc', 'ACCESSIBLE')) if not up else (('d_wc_f_m', 'MEN'), ('d_wc_f_w', 'WOMEN'))): sign(z, 's', L['doors'][d]['pos'][0], t)
    if up: sign(z, 'w', L['doors']['d_wc_f_acc']['pos'][2], 'ACCESSIBLE'); patch(z, 'e', 16.3, .5, .8, .6)
    else: patch(z, 'n', 9.2, .3, 1.0, .6)
    m = {p['id']: p for p in L['props'] if p['type'] == 'mirror_long' and p['id'].startswith('wc_g_women')}
    if m and not up:      # the mirror the game renders for real, over the basins of the women's side
        c = [p['pos'] for p in m.values()]; s = next(iter(m.values()))['size']; z.extra['mirror'] = dict(rect_z=[round(min(q[2] for q in c) - s[0] / 2, 3), round(max(q[2] for q in c) + s[0] / 2, 3)], y=[c[0][1], round(c[0][1] + s[1], 3)], x=round(c[0][0] - s[2] / 2 - .002, 3), normal=[-1, 0, 0], room='wc_g_women')
@zone
def wc_g_men(z): shell(z, 'mat_glaze_bottle', 'mat_glaze_bottle', drains=((9.6, 16.4),)); screens(z); lamps(z, 'main_wc_g_men'); hatch(z, 'e', 19.3); patch(z, 'e', 18.1, .7, .8, .4); z.vent('s', 9.6, 2.3)
@zone
def wc_g_women(z): shell(z, 'mat_glaze_oxblood', 'mat_glaze_oxblood', drains=((14.6, 17.4),)); lamps(z, 'main_wc_g_women'); hatch(z, 'w', 17.9); patch(z, 'e', 17.6, .9, .6, .6, 1); z.vent('s', 15.1, 2.3)
@zone
def wc_g_access(z): shell(z, 'mat_glaze_slate', 'mat_glaze_slate', drains=((12.3, 15.6),)); lamps(z, 'main_wc_g_access', 56); hatch(z, 's', 12.7, 1.5, .5, .5)
@zone
def janitor_g(z):
    """the one lamp of the toilets that never goes out: a line of light under the cleaner's door"""
    x0, z0, x1, z1 = z.i; z.floor('mat_concrete_floor', [(Polygon([(16.12 + (.40 + .13 * math.sin(2 * a + .6) + .07 * math.sin(5 * a + 2)) * math.cos(a), 13.25 + (.36 + .11 * math.sin(3 * a + 1.3) + .06 * math.sin(7 * a)) * math.sin(a)) for a in np.linspace(0, 2 * math.pi, 40, endpoint=False)]), 'mat_concrete_wet')]); z.walls([(0, 4.4, 'mat_brick_paint'), (0, 1.2, 'mat_block_stone')], casing='mat_metalpaint_grey'); z.ceil('mat_ceil_concrete')
    for x, _, zz in L['lights']['night_janitor_g']['fittings']: z.tube_lamp(x, zz, 1.2, 4.3, 26, 'x', drop=1.3, color='#ffe9c4', layer='emer')
    z.pipe([(16.7, 0, 14.0), (16.7, 4.4, 14.0)], .055, 'mat_metalpaint_grey', 1.3); z.pipe([(16.5, .7, 14.02), (16.5, 4.4, 14.02)], .025, 'mat_steel', 1.3); z.pipe([(15.5, 3.3, 14.0), (16.9, 3.3, 14.0)], .04, 'mat_rust', 1.0)
@zone
def wc_f(z): lobby(z, True)
@zone
def wc_f_men(z): shell(z, 'mat_glaze_slate', 'mat_glaze_slate', drains=((9.6, 20.6),)); screens(z); lamps(z, 'main_wc_f_men', 40); patch(z, 'n', 8.4, .5, .8, .6); patch(z, 'e', 22.6, .7, .8, .6, 1); z.vent('s', 9.6, 2.3)
@zone
def wc_f_women(z): shell(z, 'mat_glaze_oxblood', 'mat_glaze_oxblood', drains=((12.4, 20.6),)); screens(z); lamps(z, 'main_wc_f_women', 40); hatch(z, 'n', 13.6); patch(z, 's', 12.2, .5, .6, .8); z.vent('s', 13.6, 2.3)
@zone
def wc_f_access(z): shell(z, 'mat_glaze_bottle', 'mat_glaze_bottle', drains=((8.6, 16.2),)); lamps(z, 'main_wc_f_access', 56)
