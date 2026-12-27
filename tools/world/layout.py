#!/usr/bin/env python3
"""Merryfield Mall: single source of truth. The first, smaller plan; writes layout_v1.json beside it.
Axes: x east, y up, z south (metres). Storeys: B y=-5, G y=0, F y=5."""
import json, os
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'layout_v1.json')      # the small plan of the first build; the game loads the one of layout_next.py
Y = {'B': -5.0, 'G': 0.0, 'F': 5.0}
H = {'B': 4.2, 'G': 4.4, 'F': 4.4}
WALL_T = 0.24

# name: (storey, x0, z0, x1, z1, style, opts)
ROOMS = {
 # ground
 'concourse_g':  ('G', -31, -12, 31, 12, 'concourse', {}),
 'bellamys':     ('G', -31, -24, -9, -12, 'fashion', {}),
 'fitting':      ('G', -31, -24, -24, -18, 'fitting', {'inside': 'bellamys'}),
 'toy_kingdom':  ('G', -9, -24, 11, -12, 'toys', {}),
 'volthouse':    ('G', 11, -24, 31, -12, 'electronics', {}),
 'coffee':       ('G', -31, 12, -17, 20, 'coffee', {}),
 'closed_shop_a':('G', -17, 12, -7, 20, 'closed', {}),
 'entrance':     ('G', -7, 12, 7, 24, 'entrance', {}),
 'restrooms':    ('G', 7, 12, 17, 20, 'restroom', {}),
 'closed_shop_b':('G', 17, 12, 31, 20, 'closed', {}),
 'stairs_g':     ('G', -36, -8, -31, 10, 'stairs', {}),
 # first
 'concourse_f':  ('F', -31, -12, 31, 12, 'concourse', {}),
 'cinema_foyer': ('F', -31, -16, -9, -12, 'cinema', {}),
 'cinema':       ('F', -31, -24, -9, -16, 'cinema_hall', {}),
 'playhouse':    ('F', -9, -24, 11, -12, 'playhouse', {}),
 'arcade':       ('F', 11, -24, 31, -12, 'arcade', {}),
 'food_court':   ('F', -31, 12, -3, 24, 'food', {}),
 'security':     ('F', -3, 12, 7, 20, 'security', {}),
 'exit_corridor':('F', 7, 12, 28, 15, 'service', {}),
 'exit_lobby':   ('F', 28, 12, 34, 20, 'service', {}),
 'stairs_f':     ('F', -36, -8, -31, 10, 'stairs', {}),
 # basement
 'stairs_b':     ('B', -36, -8, -31, 10, 'stairs', {}),
 'svc_west':     ('B', -31, -2, -11, 2, 'service', {}),
 'svc_n':        ('B', -11, -11, 11, -7, 'service', {}),
 'svc_s':        ('B', -11, 7, 11, 11, 'service', {}),
 'svc_w':        ('B', -11, -7, -7, 7, 'service', {}),
 'svc_e':        ('B', 7, -7, 11, 7, 'service', {}),
 'svc_lift':     ('B', 11, -2, 17, 2, 'service', {}),
 'chapel':       ('B', -7, -7, 7, 7, 'chapel', {'height': 4.9}),
 'mannequin_storage': ('B', -31, -24, -11, -2, 'storage', {}),
 'archive':      ('B', -31, 2, -11, 24, 'archive', {}),
 'studio_1996':  ('B', -11, -24, 11, -11, 'studio', {}),
 'generator':    ('B', 11, -24, 31, -2, 'generator', {}),
 'boiler':       ('B', 11, 2, 31, 24, 'boiler', {}),
 'loading':      ('B', -11, 11, 11, 24, 'loading', {}),
}
# shared borders that are fully open (no wall)
OPEN = [('svc_n','svc_w'),('svc_n','svc_e'),('svc_s','svc_w'),('svc_s','svc_e'),('svc_west','svc_w'),('svc_e','svc_lift')]

# id: (storey, x, z, axis, width, height, kind, opts)  axis: 'x' = wall runs along x (door faces z), 'z' = wall runs along z
# kinds: shutter (rolls up), glass (double glass), wood, metal, open (no leaf), exit, vent, curtain
DOORS = {
 'd_bellamys': ('G', -20, -12, 'x', 5.0, 3.2, 'shutter', {}),
 'd_fitting':  ('G', -24, -21, 'z', 1.6, 2.4, 'open', {}),
 'd_toys':     ('G', 1, -12, 'x', 5.0, 3.2, 'shutter', {}),
 'd_volt':     ('G', 21, -12, 'x', 5.0, 3.2, 'shutter', {}),
 'd_bell_toys':('G', -9, -22, 'z', 1.2, 2.4, 'metal', {}),     # staff door
 'd_toys_volt':('G', 11, -22, 'z', 1.2, 2.4, 'metal', {}),     # staff door
 'd_coffee':   ('G', -24, 12, 'x', 6.0, 3.2, 'open', {}),
 'd_entrance': ('G', 0, 12, 'x', 8.0, 3.4, 'open', {}),
 'd_main':     ('G', 0, 24, 'x', 5.0, 3.0, 'glass', {'exterior': True, 'shutter': True}),
 'd_restrooms':('G', 12, 12, 'x', 1.6, 2.4, 'open', {}),
 'd_stairs_g': ('G', -31, -5, 'z', 1.6, 2.4, 'metal', {}),
 'd_stairs_f': ('F', -31, 8.5, 'z', 1.6, 2.4, 'metal', {}),
 'd_stairs_b': ('B', -31, 0, 'z', 1.6, 2.4, 'metal', {}),
 'd_cinema':   ('F', -20, -12, 'x', 6.0, 3.2, 'open', {}),
 'd_cinema_hall':('F', -14, -16, 'x', 1.8, 2.4, 'wood', {}),
 'd_cinema_hall2':('F', -27, -16, 'x', 1.8, 2.4, 'wood', {}),
 'd_playhouse':('F', 1, -12, 'x', 5.0, 3.2, 'shutter', {}),
 'd_arcade':   ('F', 21, -12, 'x', 5.0, 3.2, 'shutter', {}),
 'd_play_arcade':('F', 11, -22, 'z', 1.2, 2.4, 'metal', {}),
 'd_cinema_play':('F', -9, -22, 'z', 1.2, 2.4, 'metal', {}),
 'd_food':     ('F', -17, 12, 'x', 22.0, 3.6, 'open', {}),
 'd_security': ('F', 2, 12, 'x', 1.2, 2.4, 'metal', {}),
 'd_exit_corr':('F', 9, 12, 'x', 1.8, 2.4, 'metal', {}),
 'd_exit_lobby':('F', 28, 13.5, 'z', 1.8, 2.4, 'metal', {}),
 'd_exit':     ('F', 34, 17, 'z', 2.0, 2.4, 'exit', {'exterior': True}),
 'd_storage':  ('B', -20, -2, 'x', 2.4, 2.8, 'metal', {}),
 'd_storage_studio':('B', -11, -18, 'z', 1.8, 2.4, 'metal', {}),
 'd_archive':  ('B', -20, 2, 'x', 1.6, 2.4, 'metal', {}),
 'd_archive_load':('B', -11, 18, 'z', 1.8, 2.4, 'metal', {}),
 'd_studio':   ('B', 0, -11, 'x', 2.4, 2.8, 'wood', {}),
 'd_generator':('B', 14, -2, 'x', 1.8, 2.4, 'metal', {}),
 'd_studio_gen':('B', 11, -18, 'z', 1.8, 2.4, 'metal', {}),
 'd_boiler':   ('B', 14, 2, 'x', 1.8, 2.4, 'metal', {}),
 'd_boiler_load':('B', 11, 18, 'z', 1.8, 2.4, 'metal', {}),
 'd_loading':  ('B', 0, 11, 'x', 3.0, 2.8, 'shutter', {}),
 'd_chapel':   ('B', 0, 7, 'x', 1.8, 2.8, 'wood', {}),
 'd_chapel_n': ('B', 0, -7, 'x', 1.2, 2.2, 'open', {'hidden': True}),  # rubble-blocked until chapter 5
 'd_lift_g':   ('G', 17, 0, 'z', 1.6, 2.4, 'lift', {}),
 'd_lift_f':   ('F', 17, 0, 'z', 1.6, 2.4, 'lift', {}),
 'd_lift_b':   ('B', 17, 0, 'z', 1.6, 2.4, 'lift', {}),
}
# shop-window glazing strips in walls (glass, see-through): (storey,x0,z0,x1,z1,sill,top)
WINDOWS = {
 'w_bell_l': ('G', -30, -12, -23, -12, 0.35, 3.2), 'w_bell_r': ('G', -17, -12, -10, -12, 0.35, 3.2),
 'w_toy_l':  ('G', -8, -12, -2, -12, 0.35, 3.2),   'w_toy_r':  ('G', 4, -12, 10, -12, 0.35, 3.2),
 'w_volt_l': ('G', 12, -12, 18, -12, 0.35, 3.2),   'w_volt_r': ('G', 24, -12, 30, -12, 0.35, 3.2),
 'w_play_l': ('F', -8, -12, -2, -12, 0.6, 3.0),    'w_play_r': ('F', 4, -12, 10, -12, 0.6, 3.0),
 'w_arc_l':  ('F', 12, -12, 18, -12, 0.6, 3.0),    'w_arc_r':  ('F', 24, -12, 30, -12, 0.6, 3.0),
 'w_sec':    ('F', 3.2, 12, 6.2, 12, 1.1, 2.2),
 'w_ent_l':  ('G', -6.6, 24, -2.6, 24, 0.2, 3.0),  'w_ent_r':  ('G', 2.6, 24, 6.6, 24, 0.2, 3.0),
}
# solid blocks full height (islands, shafts): (storey,x0,z0,x1,z1,style)
BLOCKS = {
 'island_w_g': ('G', -25, -2.5, -19, 2.5, 'kiosk'),
 'lift_g': ('G', 17, -2, 20, 2, 'lift'), 'lift_f': ('F', 17, -2, 20, 2, 'lift'), 'lift_b': ('B', 17, -2, 20, 2, 'lift'),
 'island_e_g': ('G', 20, -2.5, 25, 2.5, 'kiosk'),
}
# holes in storey floors (storey whose floor is cut)
HOLES = [
 ('F', -10, -6, 10, 6, 'atrium'),
 ('G', -4, -3, 4, 3, 'glass_floor'),            # glass panel over the chapel
 ('G', -36, -2, -33.5, 7, 'stairs'),
 ('F', -36, -8, -31, 7, 'stairs'),
]
# ramps: id: (x0,z0,x1,z1, axis, y_at_min, y_at_max, style) axis = direction of slope
RAMPS = {
 'esc_up':   (1, -5.6, 10, -4.2, 'x', 0.0, 5.0, 'escalator'),
 'esc_down': (1, -4.0, 10, -2.6, 'x', 0.0, 5.0, 'escalator'),
 'stair_bg': (-36, -2, -33.5, 7, 'z', 0.0, -5.0, 'stairs'),
 'stair_gf': (-33.5, -2, -31.12, 7, 'z', 0.0, 5.0, 'stairs'),
}
COLUMNS = [(s, x, z) for s in ('G', 'F') for x in (-14, 14) for z in (-9, 9)] + [(s, x, z) for s in ('G',) for x in (-10.6, 10.6) for z in (-6.6, 6.6)]

# anchors: id: (storey, x, z, yaw_deg)  yaw 0 looks toward -z (north), 90 looks toward -x (west), 180 south, -90 east
A = {
 # ground
 'spawn_main': ('G', 0, 21, 0), 'main_doors': ('G', 0, 23, 180), 'atrium_center': ('G', 0, 4.5, 0), 'atrium_glass': ('G', 0, 3.4, 0),
 'peeky_statue': ('G', -7.5, 0, -90), 'peeky_selfie': ('G', -5.5, 0, 90), 'info_desk': ('G', 6, 8.5, 0), 'photo_booth': ('G', -22, 2.9, 0), 'photo_booth_inside': ('G', -22, 1.6, 180),
 'bench_w': ('G', -13, 0, 90), 'bench_e': ('G', 13, 0, -90), 'corridor_g_w': ('G', -28, 0, -90), 'corridor_g_e': ('G', 28, 0, 90), 'corridor_g_nw': ('G', -16, -9, -90), 'corridor_g_ne': ('G', 16, -9, 90), 'corridor_g_sw': ('G', -16, 9, -90), 'corridor_g_se': ('G', 16, 9, 90),
 'esc_bottom': ('G', -0.5, -4.2, -90), 'esc_top': ('F', 11.5, -4.2, -90),
 'bellamys_door': ('G', -20, -10.5, 0), 'bellamys_center': ('G', -18, -17, 0), 'bellamys_window_l': ('G', -26.5, -13.4, 180), 'bellamys_window_r': ('G', -13.5, -13.4, 180), 'bellamys_counter': ('G', -11.5, -20, 90), 'panel_bellamys': ('G', -30.5, -21, 90), 'fitting_1': ('G', -29.8, -23, 180), 'fitting_2': ('G', -27.6, -23, 180), 'fitting_3': ('G', -25.4, -23, 180), 'pedestal_8': ('G', -14.5, -13.4, 180),
 'toys_door': ('G', 1, -10.5, 0), 'toys_center': ('G', 1, -18, 0), 'toys_echo_shelf': ('G', 6, -15, -90), 'toys_counter': ('G', -6.5, -15, 90), 'toys_back': ('G', 1, -23, 180), 'toys_castle': ('G', -5, -21, 0),
 'volt_door': ('G', 21, -10.5, 0), 'volt_center': ('G', 21, -17, 0), 'volt_tvwall': ('G', 21, -22.4, 0), 'volt_vacuums': ('G', 14, -15, 90), 'volt_counter': ('G', 28.5, -15, -90), 'panel_volt': ('G', 30.5, -21, -90),
 'coffee_counter': ('G', -28, 17.5, 180), 'coffee_table': ('G', -21, 15, 0), 'restroom_mirror': ('G', 15.8, 16, -90), 'restroom_stall': ('G', 8.4, 18.6, 90), 'panel_entrance': ('G', 6.5, 18, -90),
 'stairs_g_door': ('G', -29.8, -5, 90), 'lift_g_door': ('G', 15.8, 0, -90),
 # first
 'gallery_n': ('F', 0, -8.5, 0), 'gallery_s': ('F', 0, 8.5, 180), 'gallery_w': ('F', -14, 0, 90), 'gallery_e': ('F', 13, 0, -90), 'corridor_f_w': ('F', -28, 0, -90), 'corridor_f_e': ('F', 28, 0, 90),
 'cinema_popcorn': ('F', -28, -14, 90), 'cinema_box': ('F', -11.5, -14, -90), 'cinema_seat': ('F', -20, -19, 90), 'cinema_screen': ('F', -30, -20, 90), 'cinema_projector': ('F', -10, -20, 90),
 'play_door': ('F', 1, -10.5, 0), 'play_ballpit': ('F', 5.5, -19.5, 0), 'play_slide': ('F', -5, -20, 0), 'play_stage': ('F', 1, -22.6, 0), 'play_tunnel': ('F', -6, -15, 0), 'panel_playhouse': ('F', 10.5, -14, -90),
 'arcade_door': ('F', 21, -10.5, 0), 'arcade_center': ('F', 21, -17, 0), 'arcade_claw': ('F', 13, -15, 90), 'arcade_cabinet': ('F', 28, -20, -90), 'arcade_dance': ('F', 17, -21, 0), 'panel_arcade': ('F', 30.5, -22.5, -90),
 'food_center': ('F', -17, 17, 180), 'food_counter': ('F', -17, 21.5, 180), 'food_table': ('F', -10, 15.5, 0), 'food_kitchen': ('F', -28, 22.8, 90), 'panel_food': ('F', -30.5, 19, 90),
 'security_desk': ('F', 1, 17.5, 180), 'security_monitors': ('F', 1, 18.8, 180), 'security_locker': ('F', -2.3, 14, 90), 'exit_corridor_start': ('F', 9, 13.5, -90), 'exit_corridor_mid': ('F', 18, 13.5, -90), 'exit_door': ('F', 32.8, 17, -90), 'exit_keypad': ('F', 33.6, 15.4, -90), 'stairs_f_door': ('F', -29.8, 8.5, 90), 'lift_f_door': ('F', 15.8, 0, -90),
 # basement
 'stairs_b_door': ('B', -29.8, 0, -90), 'svc_west_mid': ('B', -20, 0, -90), 'svc_n_mid': ('B', 0, -9, 0), 'svc_s_mid': ('B', 0, 9, 180), 'lift_b_door': ('B', 15.8, 0, -90),
 'storage_door': ('B', -20, -3.5, 0), 'storage_center': ('B', -21, -13, 0), 'storage_back': ('B', -29, -22, 90), 'storage_bench': ('B', -13, -6, -90),
 'archive_door': ('B', -20, 3.5, 180), 'archive_center': ('B', -21, 13, 180), 'archive_vcr': ('B', -28, 21, 90), 'archive_lockers': ('B', -13, 6, -90), 'archive_office': ('B', -14, 21, -90),
 # two rows of four facing the middle of the studio (chapter 5), and the start of the scooter lap (chapter 1)
 'studio_plinth_1': ('B', -4.8, -20.4, -90), 'studio_plinth_2': ('B', -4.8, -18.2, -90), 'studio_plinth_3': ('B', -4.8, -16, -90), 'studio_plinth_4': ('B', -4.8, -13.8, -90),
 'studio_plinth_5': ('B', 4.8, -13.8, 90), 'studio_plinth_6': ('B', 4.8, -16, 90), 'studio_plinth_7': ('B', 4.8, -18.2, 90), 'studio_plinth_8': ('B', 4.8, -20.4, 90),
 'scooter_start': ('F', -3, -8.8, 90),
 'studio_door': ('B', 0, -12.5, 0), 'studio_center': ('B', 0, -17, 0), 'studio_window': ('B', 0, -22, 180), 'studio_pedestal': ('B', 0, -22.8, 180), 'studio_audience': ('B', 0, -14.5, 0), 'studio_control': ('B', 9.5, -13, -90), 'studio_dressing': ('B', -9.5, -22.5, 90),
 'generator_door': ('B', 14, -3.5, 0), 'generator_main': ('B', 21, -13, 0), 'generator_panel': ('B', 30.3, -13, -90), 'generator_fuel': ('B', 13, -21, 90), 'generator_valve': ('B', 21, -22.8, 0),
 'boiler_door': ('B', 14, 3.5, 180), 'boiler_center': ('B', 21, 13, 180), 'boiler_valve_a': ('B', 30, 6, -90), 'boiler_valve_b': ('B', 13, 21, 90), 'boiler_valve_c': ('B', 27, 22.5, 180),
 'loading_door': ('B', 0, 12.5, 180), 'loading_center': ('B', 0, 18, 180), 'loading_crates': ('B', -8, 21, 90),
 'chapel_door': ('B', 0, 5.6, 0), 'chapel_center': ('B', 0, 1, 0), 'chapel_cross': ('B', 0, -5.2, 0), 'chapel_candles': ('B', -2.4, -5, 0), 'chapel_angel': ('B', 5.4, -3, -90), 'chapel_glass_above': ('G', 0, 0, 0),
}
# hiding places: id: (anchorlike, kind)
HIDE = {
 'hide_photo_booth': ('G', -22, 1.6, 180, 'booth'), 'hide_fitting_1': ('G', -29.8, -23, 180, 'curtain'), 'hide_fitting_3': ('G', -25.4, -23, 180, 'curtain'),
 'hide_castle': ('G', -5, -22, 180, 'castle'), 'hide_stall': ('G', 8.4, 18.6, 90, 'stall'), 'hide_locker_sec': ('F', -2.5, 14, -90, 'locker'), 'hide_ballpit': ('F', 5.5, -20.5, 180, 'ballpit'),
 'hide_cinema': ('F', -29.5, -17, -90, 'curtain'), 'hide_kitchen': ('F', -29.8, 22.8, -90, 'fridge'), 'hide_archive': ('B', -11.6, 6, 90, 'locker'), 'hide_studio': ('B', -10.4, -22.5, -90, 'wardrobe'),
 'hide_generator': ('B', 29.8, -4, 90, 'locker'), 'hide_boiler': ('B', 30, 10, 90, 'locker'), 'hide_loading': ('B', -10.2, 21, -90, 'crate'),
}
# window display plinths where the player can POSE (id: storey,x,z,yaw)
POSE = {
 'pose_bell_l': ('G', -27.5, -13.2, 180), 'pose_bell_r': ('G', -14.5, -13.2, 180), 'pose_toys': ('G', 7, -13.2, 180), 'pose_volt': ('G', 27, -13.2, 180),
 'pose_storage': ('B', -24, -10, 180), 'pose_studio': ('B', 0, -22.8, 180), 'pose_play': ('F', -5, -13.2, 180), 'pose_cinema': ('F', -11.5, -15.2, 180),
}

def cut(iv, holes):
    out = [iv]
    for a, b in holes:
        nxt = []
        for x0, x1 in out:
            if b <= x0 or a >= x1: nxt.append((x0, x1)); continue
            if a > x0: nxt.append((x0, a))
            if b < x1: nxt.append((b, x1))
        out = nxt
    return [(round(a, 3), round(b, 3)) for a, b in out if b - a > 0.01]

def build():
    walls = []
    for s in Y:
        lines = {}
        for n, (st, x0, z0, x1, z1, style, o) in ROOMS.items():
            if st != s: continue
            for ax, c, a, b in (('x', z0, x0, x1), ('x', z1, x0, x1), ('z', x0, z0, z1), ('z', x1, z0, z1)):
                lines.setdefault((ax, c), []).append((a, b))
        opens = {}
        for a, b in OPEN:
            ra, rb = ROOMS[a], ROOMS[b]
            if ra[0] != s: continue
            for ax in ('x', 'z'):
                if ax == 'x':
                    for c in {ra[2], ra[4]} & {rb[2], rb[4]}:
                        lo, hi = max(ra[1], rb[1]), min(ra[3], rb[3])
                        if hi > lo: opens.setdefault((ax, c), []).append((lo, hi))
                else:
                    for c in {ra[1], ra[3]} & {rb[1], rb[3]}:
                        lo, hi = max(ra[2], rb[2]), min(ra[4], rb[4])
                        if hi > lo: opens.setdefault((ax, c), []).append((lo, hi))
        for (ax, c), iv in sorted(lines.items()):
            iv = sorted(iv); m = [list(iv[0])]
            for a, b in iv[1:]:
                if a <= m[-1][1]: m[-1][1] = max(m[-1][1], b)
                else: m.append([a, b])
            ops = list(opens.get((ax, c), []))
            lint = []   # partial-height openings: (a,b,bottom,top)
            for d, (st, x, z, dax, w, h, kind, o) in DOORS.items():
                if st == s and dax == ax and abs((z if ax == 'x' else x) - c) < 1e-6:
                    p = x if ax == 'x' else z; lint.append((p - w/2, p + w/2, 0.0, h, d))
            for d, (st, x0, z0, x1, z1, sill, top) in WINDOWS.items():
                if st != s: continue
                if ax == 'x' and z0 == z1 == c: lint.append((x0, x1, sill, top, d))
                if ax == 'z' and x0 == x1 == c: lint.append((z0, z1, sill, top, d))
            for a, b in m:
                for p, q in cut((a, b), ops + [(l[0], l[1]) for l in lint]):
                    walls.append(dict(storey=s, axis=ax, c=c, a=p, b=q, y0=Y[s], y1=Y[s] + H[s]))
            for a, b, y0, y1, d in lint:
                if y0 > 0: walls.append(dict(storey=s, axis=ax, c=c, a=a, b=b, y0=Y[s], y1=Y[s] + y0, of=d))
                if y1 < H[s]: walls.append(dict(storey=s, axis=ax, c=c, a=a, b=b, y0=Y[s] + y1, y1=Y[s] + H[s], of=d))
    def pt(v): return dict(storey=v[0], pos=[v[1], Y[v[0]], v[2]], yaw=v[3])
    data = dict(
        version=1, wall_thickness=WALL_T, storeys={k: dict(y=Y[k], h=H[k]) for k in Y},
        rooms={n: dict(storey=r[0], rect=[r[1], r[2], r[3], r[4]], style=r[5], y=Y[r[0]], h=r[6].get('height', H[r[0]]), **{k: v for k, v in r[6].items() if k != 'height'}) for n, r in ROOMS.items()},
        walls=walls,
        doors={n: dict(storey=d[0], pos=[d[1], Y[d[0]], d[2]], axis=d[3], w=d[4], h=d[5], kind=d[6], **d[7]) for n, d in DOORS.items()},
        windows={n: dict(storey=w[0], rect=[w[1], w[2], w[3], w[4]], y0=Y[w[0]] + w[5], y1=Y[w[0]] + w[6]) for n, w in WINDOWS.items()},
        blocks={n: dict(storey=b[0], rect=[b[1], b[2], b[3], b[4]], style=b[5], y=Y[b[0]], h=H[b[0]]) for n, b in BLOCKS.items()},
        holes=[dict(storey=h[0], rect=list(h[1:5]), kind=h[5]) for h in HOLES],
        ramps={n: dict(rect=list(r[:4]), axis=r[4], y0=r[5], y1=r[6], style=r[7]) for n, r in RAMPS.items()},
        columns=[dict(storey=c[0], pos=[c[1], Y[c[0]], c[2]], r=0.45) for c in COLUMNS],
        anchors={n: pt(a) for n, a in A.items()},
        hide={n: dict(pt(h), kind=h[4]) for n, h in HIDE.items()},
        pose={n: pt(p) for n, p in POSE.items()},
        props=[],
    )
    try:
        import importlib.util
        p = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'props.py')
        if os.path.exists(p):
            sp = importlib.util.spec_from_file_location('props', p); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
            data['props'] = m.build(data)
    except Exception as e:
        raise SystemExit(f'props.py failed: {e!r}')
    for n, a in {**data['anchors'], **data['hide'], **data['pose']}.items():
        x, _, z = a['pos']
        a['room'] = next((r for r in list(data['rooms'])[::-1] if data['rooms'][r]['storey'] == a['storey'] and data['rooms'][r]['rect'][0] <= x <= data['rooms'][r]['rect'][2] and data['rooms'][r]['rect'][1] <= z <= data['rooms'][r]['rect'][3] and not data['rooms'][r].get('inside')), None)
        assert a['room'], f'anchor {n} is outside every room'
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    json.dump(data, open(OUT, 'w'), indent=1)
    print('rooms', len(data['rooms']), 'walls', len(walls), 'anchors', len(A), 'props', len(data['props']))
if __name__ == '__main__': build()
