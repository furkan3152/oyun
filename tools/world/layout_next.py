#!/usr/bin/env python3
"""Merryfield Mall, the whole building (docs/tasarim/14-night-map.md as data). Replaces layout.py when art and code are ready.
Same axes: x east, y up, z south (metres). Storeys: B y=-5, G y=0, F y=5, C y=10 (walkways above the ceilings), R y=13 (roof).

  python3 layout_next.py [--out file] [--districts 1,2,3]     default output: the layout.json of the game
  python3 check_layout.py [file]                              proves the plan (flood fill, exits, hiding, widths)

What is old keeps its id, its rectangle and its place. What is new is described in docs/tech/mall-plan.md (schema, moved
places, changes in code and art). Fields that layout.py does not know are ignored by today's readers."""
import json, math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..')
OUT = os.path.join(HERE, '..', '..', 'game', 'Assets', 'StreamingAssets', 'layout.json')
CATALOG = os.path.join(ROOT, 'game', 'Assets', 'Art', 'Props', 'catalog.json')
Y = {'B': -5.0, 'G': 0.0, 'F': 5.0, 'C': 10.0, 'R': 13.0}
H = {'B': 4.2, 'G': 4.4, 'F': 4.4, 'C': 2.4, 'R': 2.4}
WALL_T = 0.24
SET_H = 2.4          # walls of the furniture sets in Bellamy's Home, open above

# ==================================================================== ROOMS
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
 'restrooms':    ('G', 7, 12, 17, 20, 'restroom', {}),                              # its own floor is the lobby (wc_g_lobby)
 'wc_g_men':     ('G', 7, 14.2, 11, 20, 'restroom', {'inside': 'restrooms'}),
 'wc_g_access':  ('G', 11, 14.2, 13.2, 17, 'restroom', {'inside': 'restrooms'}),
 'wc_g_women':   ('G', 13.2, 14.2, 17, 20, 'restroom', {'inside': 'restrooms'}),
 'janitor_g':    ('G', 15.2, 12, 17, 14.2, 'service', {'inside': 'restrooms'}),
 'closed_shop_b':('G', 17, 12, 31, 20, 'closed', {}),
 'stairs_g':     ('G', -36, -8, -31, 10, 'stairs', {}),
 # ground, back of house
 'svc_g_n':      ('G', -19, -27, 31, -24, 'service', {}),
 'toys_stock':   ('G', -1, -33, 9, -27, 'stock', {}),
 'staff_room':   ('G', 9, -33, 19, -27, 'staff', {}),
 'meter_room':   ('G', 25, -33, 31, -27, 'service', {}),
 'home_stairs':  ('G', -24, -36, -19, -24, 'home_stairs', {}),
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
 'svc_f_n':      ('F', -26, -27, 31, -24, 'service', {}),
 'wc_f':         ('F', 7, 15, 15, 24, 'restroom', {}),                              # its own floor is the lobby
 'wc_f_men':     ('F', 7, 17.2, 11, 24, 'restroom', {'inside': 'wc_f'}),
 'wc_f_women':   ('F', 11, 17.2, 15, 24, 'restroom', {'inside': 'wc_f'}),
 'wc_f_access':  ('F', 7, 15, 9.4, 17.2, 'restroom', {'inside': 'wc_f'}),
 'mgmt':         ('F', 15, 15, 22, 24, 'office', {}),
 'first_aid':    ('F', 22, 15, 28, 24, 'firstaid', {}),
 # Bellamy's Home
 'home_floor':   ('F', -31, -52, -5, -27, 'home', {}),
 'home_beds':    ('F', -5, -52, 9, -36, 'home', {}),
 'home_stock':   ('F', -5, -36, 9, -27, 'stock', {}),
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
 'svc_b_n':      ('B', -31, -27, 11, -24, 'service', {}),
 'workshop':     ('B', -23, -35, -5, -27, 'workshop', {}),
 'costume_store':('B', -1, -37, 11, -27, 'costume', {}),
 'trailer':      ('B', 1.05, 24, 3.55, 37, 'trailer', {'height': 2.8}),
 # level P
 'svc_b_e':      ('B', 20, -2, 31, 2, 'service', {}),
 'park_lobby':   ('B', 31, -4, 37, 4, 'lobby', {'height': 3.0}),
 'car_park':     ('B', 37, -20, 81, 20, 'carpark', {}),
 # East Wing
 'ew_street':    ('G', 31, -4, 75, 4, 'concourse_old', {}),
 'ew_salon':     ('G', 31, -16, 43, -4, 'salon', {}),
 'ew_portrait':  ('G', 43, -16, 53, -4, 'portrait', {}),
 'ew_pets':      ('G', 53, -16, 65, -4, 'pets', {}),
 'ew_travel':    ('G', 65, -16, 75, -4, 'travel', {}),
 'ew_vacant':    ('G', 31, 4, 39, 14, 'closed', {}),
 'ew_keys':      ('G', 39, 4, 47, 14, 'closed', {}),
 'ew_court':     ('G', 47, 4, 61, 14, 'concourse_old', {}),
 'ew_bank':      ('G', 61, 4, 75, 14, 'closed', {}),
 'ew_end':       ('G', 75, -16, 81, 12, 'concourse_old', {}),
 'ew_rear':      ('G', 31, -19, 81, -16, 'service', {}),
 'ew_link':      ('G', 31, -27, 34, -19, 'service', {}),
 # above the ceilings, roof
 'cat_ring':     ('C', -14, -10, 14, 15, 'attic', {}),
 'cat_home':     ('C', -31, -52, 9, -10, 'attic', {}),
 'plant':        ('C', 14, -8, 29, 8, 'plant', {}),
 'roof':         ('R', -14, -12, 34, 15, 'roof', {'outdoor': True}),
}
# what a mall manager calls it, and how the night finds it: id: (name, unit, district, circuit, hours, night, why)
#   night: open = walk in; gap = under or past something; way = open by another way first; shut = part of the background, never entered
DAY = 'every day 10 to 9'
META = {
 'concourse_g':  ('Ground street', None, 1, 'main', DAY, 'open', 'public space'),
 'bellamys':     ("Bellamy's, ladies and coats", 'G1', 2, 'shop_bellamys', DAY, 'gap', 'Gary leaves the grille a metre up, thirty-two years\' habit'),
 'fitting':      ("Bellamy's fitting rooms", 'G1', 2, 'shop_bellamys', DAY, 'open', 'inside the shop'),
 'toy_kingdom':  ('Toy Kingdom', 'G2', 2, 'shop_toy_kingdom', DAY, 'way', 'grille down, its motor died in spring: winding handle, or the back door'),
 'volthouse':    ('VoltHouse', 'G3', 2, 'shop_volthouse', DAY, 'way', 'grille down until the engine runs: the back door stays a staff door without a lock'),
 'coffee':       ('Bean There coffee', 'G4', 1, 'shop_coffee', 'every day 9 to 9', 'open', 'no front to close: a rope, chairs on tables'),
 'closed_shop_a':('To let (was Shoe Barn)', 'G5', 1, 'main', None, 'shut', 'empty since 2019, papered glass'),
 'entrance':     ('Main entrance', None, 1, 'main', DAY, 'open', 'inside the doors; steel shutter down'),
 'restrooms':    ('Toilets, lobby', 'WC', 1, 'night', DAY, 'open', 'never closed off: a doorway without a door'),
 'wc_g_men':     ('Men', 'WC', 1, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'wc_g_access':  ('Accessible, baby change', 'WC', 1, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'wc_g_women':   ('Women', 'WC', 1, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'janitor_g':    ("Cleaner's closet", None, 1, 'main', None, 'open', 'left ajar, last night of work'),
 'closed_shop_b':('To let (was Carpet Corner)', 'G6', 1, 'main', None, 'shut', 'empty since 2021, papered glass'),
 'stairs_g':     ('West stairs, ground', None, 1, 'night', None, 'open', 'escape stairs'),
 'svc_g_n':      ('Rear corridor, ground', None, 3, 'main', None, 'open', 'staff only, no lock: light on a push button, 40 s'),
 'toys_stock':   ('Toy Kingdom, stock', 'G2s', 3, 'shop_toy_kingdom', None, 'open', 'door wedged with a carton'),
 'staff_room':   ('Staff room', None, 3, 'main', None, 'open', 'last day: nobody locked it'),
 'meter_room':   ('Electrical meters', None, 3, 'main', None, 'shut', 'steel door without a handle'),
 'home_stairs':  ("Bellamy's own stairs", 'G1', 5, 'shop_bellamys', DAY, 'open', 'an arch in the back wall of the shop'),
 'concourse_f':  ('Upper gallery', None, 4, 'main', DAY, 'open', 'public space'),
 'cinema_foyer': ('Starlite Cinema, foyer', 'F1', 4, 'shop_cinema', 'every day 12 to 12', 'open', 'last screening ended after the shops; the cleaning cart stands in the doorway'),
 'cinema':       ('Starlite Cinema, hall', 'F1', 4, 'shop_cinema', 'every day 12 to 12', 'open', 'doors on closers, never locked'),
 'playhouse':    ("Peeky's Playhouse", 'F2', 4, 'shop_playhouse', 'every day 10 to 7', 'gap', "grille stuck a metre above the floor, note DON'T FORCE IT"),
 'arcade':       ('Galaxy Arcade', 'F3', 4, 'shop_arcade', 'every day 11 to 9', 'way', 'grille down; its breaker is inside. Staff door from the playhouse, rear door'),
 'food_court':   ('Food court', 'F4 to F7', 4, 'main', 'every day 11 to 9', 'open', 'public space; each counter has its own shutter down'),
 'security':     ('Security', None, 4, 'main', None, 'open', 'door ajar, he left in a hurry'),
 'exit_corridor':('Exit corridor', None, 4, 'night', None, 'open', 'escape route'),
 'exit_lobby':   ('Emergency exit', None, 4, 'night', None, 'open', 'escape route; the door itself says no'),
 'stairs_f':     ('West stairs, upper floor', None, 4, 'night', None, 'open', 'escape stairs'),
 'svc_f_n':      ('Rear corridor, upper floor', None, 3, 'main', None, 'open', 'staff only, no lock: light on a push button, 40 s'),
 'wc_f':         ('Toilets, upper floor, lobby', 'WC', 4, 'night', DAY, 'open', 'never closed off'),
 'wc_f_men':     ('Men', 'WC', 4, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'wc_f_women':   ('Women', 'WC', 4, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'wc_f_access':  ('Accessible, baby change', 'WC', 4, 'night', DAY, 'open', 'lamp on a movement sensor'),
 'mgmt':         ('Centre management', None, 4, 'main', 'Mon to Fri 9 to 5', 'shut', 'name plate unscrewed, papered glass, no handle'),
 'first_aid':    ('First aid, lost property', None, 4, 'night', DAY, 'open', 'never locked, by rule'),
 'home_floor':   ("Bellamy's Home, rooms 1 to 10, 13, 14, 18, 19", 'F8', 5, 'shop_home', DAY, 'open', 'reached inside the shop'),
 'home_beds':    ("Bellamy's Home, rooms 11, 12, 15, 16, 17, 20", 'F8', 5, 'shop_home', DAY, 'open', 'one floor with the rest'),
 'home_stock':   ("Bellamy's Home, stock", 'F8s', 5, 'main', None, 'open', 'swing door for trolleys'),
 'stairs_b':     ('West stairs, below', None, 6, 'night', None, 'open', 'escape stairs'),
 'svc_west':     ('Service corridor, west', None, 6, 'main', None, 'open', 'one bulb on a six-second timer'),
 'svc_n':        ('Service corridor, north', None, 6, 'main', None, 'open', 'staff only'),
 'svc_s':        ('Service corridor, south', None, 6, 'main', None, 'open', 'staff only'),
 'svc_w':        ('Service corridor', None, 6, 'main', None, 'open', 'staff only'),
 'svc_e':        ('Service corridor, east', None, 6, 'main', None, 'open', 'staff only'),
 'svc_lift':     ('Lift lobby, below', None, 6, 'night', None, 'open', 'staff only'),
 'chapel':       ('Chapel', None, 8, 'story', None, 'open', 'older than the mall'),
 'mannequin_storage': ("Bellamy's mannequin store", 'B1', 6, 'main', None, 'open', 'staff only'),
 'archive':      ('Archive', None, 6, 'main', None, 'open', 'staff only'),
 'studio_1996':  ('Display studio (1996)', 'B2', 7, 'story', None, 'open', 'its doors were never locked'),
 'generator':    ('Generator hall', None, 6, 'main', None, 'open', 'staff only'),
 'boiler':       ('Boiler room', None, 6, 'main', None, 'open', 'staff only'),
 'loading':      ('Loading bay', None, 6, 'main', 'deliveries 6 to 10', 'open', 'goods shutter left up'),
 'svc_b_n':      ('Backstage corridor', None, 6, 'main', None, 'open', 'staff only'),
 'workshop':     ('Display workshop and laundry', 'B3', 6, 'main', None, 'open', 'staff only'),
 'costume_store':('Costume store', 'B4', 6, 'main', None, 'open', 'staff only'),
 'trailer':      ('Trailer at dock 1', None, 6, 'none', None, 'open', 'its rear doors stand open against the dock seal'),
 'svc_b_e':      ('Passage to Level P', None, 10, 'main', None, 'open', 'staff only'),
 'park_lobby':   ('Level P, lift lobby', None, 10, 'vending', 'closed since 2019', 'open', 'glass doors on closers'),
 'car_park':     ('Level P, parking', None, 10, 'main', 'closed since 2019', 'open', 'ramp walled up; one lamp per bay group, on movement'),
 'ew_street':    ('East Wing', None, 9, 'main', 'closed since 2019', 'open', 'plain site door in a plasterboard wall; contractors go in and out by day'),
 'ew_salon':     ('Shear Delight, hair', 'E1', 9, 'shop_ew_salon', 'closed since 2019', 'open', 'somebody lives here'),
 'ew_portrait':  ('Say Cheese portraits', 'E2', 9, 'shop_ew_portrait', 'closed since 2019', 'open', 'door off its latch'),
 'ew_pets':      ('Paws and Claws', 'E3', 9, 'shop_ew_pets', 'closed since 2019', 'open', 'the tank still bubbles'),
 'ew_travel':    ('One Way Travel', 'E4', 9, 'shop_ew_travel', 'closed since 2019', 'open', 'door off its latch'),
 'ew_vacant':    ('To let', 'E8', 9, 'main', None, 'shut', 'never let; boarded front'),
 'ew_keys':      ('Key Bar', 'E7', 9, 'main', None, 'shut', 'shutter rusted in its rails; keys hang behind it'),
 'ew_court':     ('Fountain court', None, 9, 'main', 'closed since 2019', 'open', 'part of the street'),
 'ew_bank':      ('Halden Savings', 'E5', 9, 'main', None, 'shut', 'stone front, night safe welded'),
 'ew_end':       ('East end, stairs to Level P', None, 9, 'main', 'closed since 2019', 'open', 'old east entrance, sheeted in steel'),
 'ew_rear':      ('Rear corridor, East Wing', None, 9, 'main', None, 'open', 'staff only'),
 'ew_link':      ('Rear corridor, link', None, 3, 'main', None, 'open', 'staff only'),
 'cat_ring':     ('Walkway round the glass roof', None, 11, 'night', None, 'open', 'lift stop M'),
 'cat_home':     ('Walkway over the shops', None, 11, 'night', None, 'open', 'lift stop M'),
 'plant':        ('Lift motor room', None, 11, 'night', None, 'open', 'lift stop M, the button without a number'),
 'roof':         ('Roof', None, 11, 'none', None, 'open', 'hatch over the motor room'),
}
SHUT = [n for n, m in META.items() if m[5] == 'shut']
DISTRICTS = {1: 'Ground street', 2: 'Ground shops', 3: 'Back of house', 4: 'Upper street', 5: "Bellamy's Home", 6: 'Service level', 7: 'Studio 1996', 8: 'Chapel', 9: 'East Wing', 10: 'Level P', 11: 'Above and roof'}
# names of the night map for places that keep an older id
ALIAS = {'wc_g_lobby': 'restrooms', 'd_wc_g': 'd_restrooms'}
# one name for several rooms: power and light calls mean all of them
GROUPS = {'restrooms': ['restrooms', 'wc_g_men', 'wc_g_women', 'wc_g_access', 'janitor_g'], 'wc_f': ['wc_f', 'wc_f_men', 'wc_f_women', 'wc_f_access'], 'home': ['home_floor', 'home_beds'],
          'east_wing': ['ew_street', 'ew_court', 'ew_end', 'ew_salon', 'ew_portrait', 'ew_pets', 'ew_travel'], 'level_p': ['park_lobby', 'car_park'], 'backstage': ['svc_b_n', 'workshop', 'costume_store']}
# shared borders that are fully open (no wall)
OPEN = [('svc_n','svc_w'),('svc_n','svc_e'),('svc_s','svc_w'),('svc_s','svc_e'),('svc_west','svc_w'),('svc_e','svc_lift'),('home_floor','home_beds'),('ew_street','ew_court')]

# ==================================================================== DOORS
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
 # ---- new. A leaf for one person is 1.0 wide in the opening (0.9 clear), goods doors are double, 1.6
 'd_wc_m':     ('G', 9, 14.2, 'x', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'men'}),
 'd_wc_w':     ('G', 14.2, 14.2, 'x', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'women'}),
 'd_wc_acc':   ('G', 12.1, 14.2, 'x', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'accessible'}),
 'd_wc_a':     ('G', 15.2, 13.1, 'z', 1.0, 2.1, 'metal', {'sign': 'cleaner'}),
 'd_bell_rear':('G', -12.6, -24, 'x', 1.0, 2.1, 'metal', {'closer': True}),
 'd_toys_rear':('G', 2.4, -24, 'x', 1.6, 2.1, 'metal', {'closer': True}),
 'd_volt_rear':('G', 27.7, -24, 'x', 1.2, 2.1, 'metal', {'closer': True}),
 'd_toysstock':('G', 4, -27, 'x', 1.6, 2.1, 'metal', {}),
 'd_staff':    ('G', 14, -27, 'x', 1.0, 2.1, 'wood', {'closer': True}),
 'd_home_arch':('G', -21.6, -24, 'x', 2.4, 2.9, 'open', {}),
 'd_home_rear':('G', -19, -25.3, 'z', 1.0, 2.1, 'metal', {'closer': True}),
 'd_link_a':   ('G', 31, -25.5, 'z', 1.6, 2.1, 'metal', {'fire': 60}),
 'd_link_b':   ('G', 32.5, -19, 'x', 1.6, 2.1, 'metal', {'fire': 60}),
 'd_ew_site':  ('G', 31, 0, 'z', 1.0, 2.1, 'wood', {'site_door': True}),
 'd_ew_salon':    ('G', 37, -4, 'x', 1.6, 2.1, 'glass', {}),
 'd_ew_portrait': ('G', 48, -4, 'x', 1.6, 2.1, 'glass', {}),
 'd_ew_pets':     ('G', 59, -4, 'x', 1.6, 2.1, 'glass', {}),
 'd_ew_travel':   ('G', 70, -4, 'x', 1.6, 2.1, 'glass', {}),
 'd_ew_salon_r':  ('G', 39, -16, 'x', 1.0, 2.1, 'metal', {}),
 'd_ew_portrait_r':('G', 45.2, -16, 'x', 1.0, 2.1, 'metal', {}),
 'd_ew_pets_r':   ('G', 60, -16, 'x', 1.0, 2.1, 'metal', {}),
 'd_ew_travel_r': ('G', 72, -16, 'x', 1.0, 2.1, 'metal', {}),
 'd_ew_end':      ('G', 75, 0, 'z', 2.4, 2.4, 'open', {}),
 'd_ew_rear_end': ('G', 76.1, -16, 'x', 1.0, 2.1, 'metal', {}),
 'd_cin_rear': ('F', -14, -24, 'x', 1.6, 2.1, 'metal', {'closer': True}),
 'd_play_rear':('F', -2.0, -24, 'x', 1.2, 2.1, 'metal', {'closer': True}),
 'd_arc_rear': ('F', 27.6, -24, 'x', 1.2, 2.1, 'metal', {'closer': True}),
 'd_home_f':   ('F', -13, -27, 'x', 1.6, 2.1, 'metal', {'closer': True}),
 'd_homestock_f':('F', 5, -27, 'x', 1.6, 2.1, 'metal', {'closer': True}),
 'd_home_stock2':('F', 6.5, -36, 'x', 1.6, 2.1, 'wood', {'closer': True}),
 'd_closet_14':('F', -19, -35, 'z', 1.0, 2.1, 'wood', {'secret': 'closet of room 14'}),
 'd_wc_f':     ('F', 10, 15, 'x', 1.0, 2.1, 'open', {}),
 'd_wc_f_m':   ('F', 10.2, 17.2, 'x', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'men'}),
 'd_wc_f_w':   ('F', 12.0, 17.2, 'x', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'women'}),
 'd_wc_f_acc': ('F', 9.4, 16.2, 'z', 1.0, 2.1, 'wood', {'closer': True, 'sign': 'accessible'}),
 'd_firstaid': ('F', 27.2, 15, 'x', 1.0, 2.1, 'wood', {'sign': 'first aid'}),
 'd_stor_n':   ('B', -27, -24, 'x', 1.6, 2.1, 'metal', {}),
 'd_stage':    ('B', -9.35, -24, 'x', 1.2, 2.1, 'metal', {}),
 'd_work':     ('B', -10, -27, 'x', 1.6, 2.1, 'metal', {}),
 'd_work2':    ('B', -20, -27, 'x', 1.6, 2.1, 'metal', {}),
 'd_cost':     ('B', 2, -27, 'x', 1.6, 2.1, 'metal', {}),
 'd_cost2':    ('B', 9.5, -27, 'x', 1.0, 2.1, 'metal', {}),
 'd_dock':     ('B', 2.3, 24, 'x', 2.3, 2.6, 'shutter', {'chain_hoist': True}),
 'd_lift_b_e': ('B', 20, 0, 'z', 1.6, 2.4, 'lift', {}),
 'd_park_lob': ('B', 31, 0, 'z', 1.6, 2.1, 'metal', {'fire': 60}),
 'd_boil_lob': ('B', 31, 3, 'z', 1.0, 2.1, 'metal', {'fire': 60}),
 'd_park':     ('B', 37, 0, 'z', 1.8, 2.1, 'glass', {}),
 'd_stair_ew': ('B', 76.6, -11.75, 'z', 1.0, 2.1, 'metal', {'fire': 60}),
 'd_lift_m':   ('C', 17, 0, 'z', 1.6, 2.1, 'lift', {}),
 'o_plant':    ('C', 14, 0, 'z', 1.2, 2.1, 'open', {}),
 'o_cathome':  ('C', 0, -10, 'x', 1.4, 2.1, 'open', {}),
}
# after closing: how far a leaf or grille stands, and why. gap in metres (shutters), until = the beat that changes it
NIGHT = {
 'd_main': (0, 'steel shutter inside the glass, 140 turns', None), 'd_bellamys': (1.1, "Gary's habit", None), 'd_toys': (0, 'motor dead since spring', 'c2.04'), 'd_volt': (0, 'timer', 'c4.02'),
 'd_playhouse': (1.1, "stuck, DON'T FORCE IT", None), 'd_arcade': (0, 'no power', 'c2.07'), 'd_loading': (2.8, 'left up', None), 'd_dock': (0, 'chain hoist', 'c3.21'), 'd_exit': (.05, 'chained outside', None),
 'd_lift_g': (0, 'no power', 'c3.08'), 'd_lift_f': (0, 'no power', 'c3.08'), 'd_lift_b': (0, 'no power', 'c3.08'), 'd_lift_b_e': (0, 'no power', 'c3.08'), 'd_lift_m': (0, 'no power', 'c3.08'),
 'd_cin_rear': (0, 'carpet rolls lean against it', 'c4.05'), 'd_security': (.3, 'ajar', None), 'd_wc_a': (.4, 'ajar', None), 'd_ew_site': (0, 'plain door on a latch', None),
}
# ==================================================================== WALLS INSIDE ROOMS
# (storey, axis, c, a, b, height, thickness, what, gaps[(centre, width)])   doors and windows that lie on the line cut it too
def home():
    o = []; S = lambda ax, c, a, b, *g: o.append(('F', ax, c, a, b, SET_H, .12, 'set', list(g)))
    S('x', -46.5, -31, -14, (-28.1, 1.2), (-22.5, 1.2), (-14.9, 1.1)); S('x', -46.5, -12, 9, (-8.5, 1.2), (-2.5, 1.2), (3, 1.4), (7, 1.2))
    S('x', -41, -31, -14, (-28.1, 3.4), (-22.5, 2.4), (-16.9, 2.0)); S('x', -41, -12, 9, (-8.5, 2.0), (-2.5, 2.4), (2.5, 2.4), (7, 2.0))
    S('x', -39, -31, -24, (-27.5, 4.0)); S('x', -39, -19, -14); S('x', -39, -12, -5, (-8.5, 1.4))
    S('x', -33, -31, -24, (-27.5, 1.6)); S('x', -33, -19, -14); S('x', -33, -12, -5, (-6.5, 1.3))
    S('z', -25.3, -52, -41, (-49.3, 1.2), (-43.2, 1.2)); S('z', -19.7, -52, -41, (-49.3, 1.2)); S('z', -14, -52, -41, (-49.3, 1.2)); S('z', -12, -52, -41, (-49.3, 1.2), (-43.5, 1.2))
    S('z', -14, -39, -27, (-34.6, 1.3), (-30, 2.4)); S('z', -12, -39, -27, (-36.6, 1.4), (-30, 1.6)); S('z', -24, -39, -27); S('z', -19, -39, -27)
    S('z', -5, -52, -41, (-49.3, 1.2)); S('z', -5, -39, -36); S('z', 0, -52, -41, (-49.3, 1.2)); S('z', 5, -46.5, -41)
    return o
INNER = home() + [
 ('G', 'x', 15.45, 10.0, 11, 2.2, .1, 'screen', []),                                                       # behind it the dead corner with the hand dryer
 ('B', 'z', 76.6, -12.6, -2.2, 4.2, .24, 'stair shaft', []), ('B', 'z', 79.8, -12.6, -2.2, 4.2, .24, 'stair shaft', []), ('B', 'x', -2.2, 76.6, 79.8, 4.2, .24, 'stair shaft', []), ('B', 'x', -12.6, 76.6, 79.8, 4.2, .24, 'stair shaft', []),
 ('B', 'z', 39.0, 14.3, 16.9, 2.6, .12, 'booth', [(16.1, 1.1)]), ('B', 'z', 41.7, 14.3, 16.9, 2.6, .12, 'booth', []), ('B', 'x', 14.3, 39.0, 41.7, 2.6, .12, 'booth', []), ('B', 'x', 16.9, 39.0, 41.7, 2.6, .12, 'booth', []),
 ('G', 'z', 40.2, -16, -13.4, 2.4, .12, 'nook', []), ('G', 'x', -13.4, 40.2, 43, 2.4, .12, 'nook', [(41.3, 1.0)]),
]
# shop-window glazing strips in walls (glass, see-through): (storey,x0,z0,x1,z1,sill,top)
WINDOWS = {
 'w_bell_l': ('G', -30, -12, -23, -12, 0.35, 3.2), 'w_bell_r': ('G', -17, -12, -10, -12, 0.35, 3.2),
 'w_toy_l':  ('G', -8, -12, -2, -12, 0.35, 3.2),   'w_toy_r':  ('G', 4, -12, 10, -12, 0.35, 3.2),
 'w_volt_l': ('G', 12, -12, 18, -12, 0.35, 3.2),   'w_volt_r': ('G', 24, -12, 30, -12, 0.35, 3.2),
 'w_play_l': ('F', -8, -12, -2, -12, 0.6, 3.0),    'w_play_r': ('F', 4, -12, 10, -12, 0.6, 3.0),
 'w_arc_l':  ('F', 12, -12, 18, -12, 0.6, 3.0),    'w_arc_r':  ('F', 24, -12, 30, -12, 0.6, 3.0),
 'w_sec':    ('F', 3.2, 12, 6.2, 12, 1.1, 2.2),
 'w_ent_l':  ('G', -6.6, 24, -2.6, 24, 0.2, 3.0),  'w_ent_r':  ('G', 2.6, 24, 6.6, 24, 0.2, 3.0),
 # East Wing fronts, whitewashed or half papered
 'w_salon_l': ('G', 32, -4, 35.6, -4, 0.35, 2.9), 'w_salon_r': ('G', 38.4, -4, 42.2, -4, 0.35, 2.9), 'w_port_l': ('G', 43.8, -4, 46.6, -4, 0.35, 2.9), 'w_port_r': ('G', 49.4, -4, 52.2, -4, 0.35, 2.9),
 'w_pets_l': ('G', 53.8, -4, 57.6, -4, 0.35, 2.9), 'w_pets_r': ('G', 60.4, -4, 64.2, -4, 0.35, 2.9), 'w_trav_l': ('G', 65.8, -4, 68.6, -4, 0.35, 2.9), 'w_trav_r': ('G', 71.4, -4, 74.2, -4, 0.35, 2.9),
 # Level P: lobby glass beside the doors, attendant's booth
 'w_lob_n':  ('B', 37, -3.4, 37, -1.2, 0.3, 2.6),  'w_lob_s':  ('B', 37, 1.2, 37, 3.4, 0.3, 2.6),
 'w_booth_n': ('B', 39.3, 14.3, 41.4, 14.3, 1.0, 2.1), 'w_booth_e': ('B', 41.7, 14.6, 41.7, 16.6, 1.0, 2.1),
}
# solid blocks full height (islands, shafts): (storey,x0,z0,x1,z1,style)
BLOCKS = {
 'island_w_g': ('G', -25, -2.5, -19, 2.5, 'kiosk'),
 'lift_g': ('G', 17, -2, 20, 2, 'lift'), 'lift_f': ('F', 17, -2, 20, 2, 'lift'), 'lift_b': ('B', 17, -2, 20, 2, 'lift'), 'lift_c': ('C', 17, -2, 20, 2, 'lift'),
 'island_e_g': ('G', 20, -2.5, 25, 2.5, 'kiosk'),
 'wc_duct_g': ('G', 11.12, 17.12, 13.08, 19.88, 'duct'),                       # pipes between men and women
 'hoist_f': ('F', -9.9, 22.75, -8.1, 24, 'hoist'), 'hoist_b': ('B', -9.9, 22.75, -8.1, 24, 'hoist'),       # goods hoist, stuck between the floors since 2008
}
# holes in storey floors (storey whose floor is cut)
HOLES = [
 ('F', -10, -6, 10, 6, 'atrium'),
 ('G', -4, -3, 4, 3, 'glass_floor'),            # glass panel over the chapel
 ('G', -36, -2, -33.5, 7, 'stairs'),
 ('F', -36, -8, -31, 7, 'stairs'),
 ('F', -23.4, -34.2, -19.6, -27.2, 'stairs'),   # Bellamy's own stairs
 ('G', 77, -10.9, 79.4, -2.6, 'stairs'),        # east stairs
 ('C', -9, -5, 9, 5, 'skylight'), ('R', -9, -5, 9, 5, 'skylight'),
 ('C', -31, -52, 9, -36, 'open_ceiling'), ('C', -31, -36, -5, -27, 'open_ceiling'),   # no ceiling over the furniture sets, the walkway crosses it
]
# ramps: id: (x0,z0,x1,z1, axis, y_at_min, y_at_max, style) axis = direction of slope
RAMPS = {
 'esc_up':   (1, -5.84, 10, -4.64, 'x', 0.0, 5.0, 'escalator'),       # close together at the north edge of the void: both stand clear of the glass floor (z -3)
 'esc_down': (1, -4.46, 10, -3.26, 'x', 0.0, 5.0, 'escalator'),
 'stair_bg': (-36, -2, -33.5, 7, 'z', 0.0, -5.0, 'stairs'),
 'stair_gf': (-33.5, -2, -31.12, 7, 'z', 0.0, 5.0, 'stairs'),
 'stair_home': (-23.4, -34.2, -19.6, -26.2, 'z', 5.0, 0.0, 'stairs'),
 'stair_ew': (77, -10.9, 79.4, -2.4, 'z', -5.0, 0.0, 'stairs'),
}
PILLARS = [('B', x, z) for x in (45, 53, 61, 69, 77) for z in (-15, -6, 6, 15) if (x, z) != (77, -6)]
COLUMNS = [(s, x, z) for s in ('G', 'F') for x in (-14, 14) for z in (-9, 9)] + [(s, x, z) for s in ('G',) for x in (-10.6, 10.6) for z in (-6.6, 6.6)]
# ways between storeys: id: (kind, (storey,x,z), (storey,x,z), seconds, from beat)
LINKS = {
 'stairs_gf': ('stairs', ('G', -32.3, -2.6), ('F', -32.3, 7.6), 8, None), 'stairs_bg': ('stairs', ('G', -34.7, -2.6), ('B', -34.7, 7.6), 8, None),
 'esc_up': ('escalator', ('G', .3, -5.24), ('F', 10.6, -5.24), 7, None), 'esc_down': ('escalator', ('G', .3, -3.86), ('F', 10.6, -3.86), 7, None),
 'stairs_home': ('stairs', ('G', -21.5, -25.5), ('F', -21.5, -34.8), 8, None), 'stairs_ew': ('stairs', ('G', 78.2, -1.8), ('B', 78.2, -11.6), 8, None),
 'ladder_exit': ('ladder', ('C', 12, 13.5), ('F', 12, 13.5), 12, 'c4.25'), 'ladder_home': ('ladder', ('C', -7, -29), ('F', -7, -29), 12, 'c4.25'), 'ladder_roof': ('ladder', ('C', 24, 5), ('R', 24, 5), 10, None),
 'lift_gf': ('lift', ('G', 16.4, 0), ('F', 16.4, 0), 14, 'c3.08'), 'lift_gb': ('lift', ('G', 16.4, 0), ('B', 16.4, 0), 14, 'c3.08'), 'lift_fm': ('lift', ('F', 16.4, 0), ('C', 16.4, 0), 14, 'c3.08'), 'lift_be': ('lift', ('B', 16.4, 0), ('B', 20.6, 0), 4, 'c3.08'), 'lift_bf': ('lift', ('B', 16.4, 0), ('F', 16.4, 0), 18, 'c3.08'), 'lift_gm': ('lift', ('G', 16.4, 0), ('C', 16.4, 0), 18, 'c3.08'), 'lift_bm': ('lift', ('B', 16.4, 0), ('C', 16.4, 0), 22, 'c3.08'), 'lift_em': ('lift', ('B', 20.6, 0), ('C', 16.4, 0), 22, 'c3.08'),
}
LIFTS = {'lift': dict(shaft=[17, -2, 20, 2], stops=[dict(label='P', storey='B', doors=['d_lift_b', 'd_lift_b_e']), dict(label='G', storey='G', doors=['d_lift_g']), dict(label='1', storey='F', doors=['d_lift_f']), dict(label='', storey='C', doors=['d_lift_m'], note='blank button, the most worn')])}
# storey C: only the gratings carry a person. (x0,z0,x1,z1)
WALK = [(-11.4, -7.4, 11.4, -6.0), (-11.4, 6.0, 12.7, 7.4), (-11.4, -7.4, -10.0, 7.4), (10.0, -7.4, 11.4, 7.4), (11.3, 6.0, 12.7, 14.6), (11.3, -.7, 14.2, .7), (14, -8, 29, 8),
        (-.7, -40.7, .7, -7), (-28.7, -40.7, 6.7, -39.3), (-7.7, -40.7, -6.3, -28.3), (-14.7, -40.7, -13.3, -34.3),
        (5.5, 7.3, 7.3, 8.5), (11.3, -7.4, 12.6, -5.9), (12.6, 10.1, 13.7, 11.9)]      # the last three carry his chairs

# ==================================================================== ANCHORS
# id: (storey, x, z, yaw_deg)  yaw 0 looks toward -z (north), 90 looks toward -x (west), 180 south, -90 east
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
 # ---- new: ground
 'shutter_panel': ('G', -3.0, 22.9, 180), 'shutter_shaft': ('G', -3.8, 22.9, 180), 'info_hook': ('G', 7.0, 9.7, 0), 'wc_lobby': ('G', 11, 13.1, 180), 'wc_men_basin': ('G', 8.2, 15.1, 90), 'wc_w_basin': ('G', 15.7, 15.2, -90), 'wc_w_stall': ('G', 15.54, 17.8, 180), 'janitor_sink': ('G', 16, 13.1, -90), 'wc_access': ('G', 12.1, 15.4, 180),
 'svc_g_mid': ('G', 6, -25.3, -90), 'svc_g_west': ('G', -17.5, -25.3, -90), 'svc_g_east': ('G', 29.5, -25.4, 90), 'toys_stock_center': ('G', 4, -29.4, 0), 'staff_center': ('G', 13.8, -30.8, 0), 'staff_rota': ('G', 17.7, -28.2, -90), 'home_stairs_foot': ('G', -21.5, -25.2, 0),
 # new: upper
 'panel_cinema': ('F', -9.8, -20.4, -90), 'svc_f_mid': ('F', 6, -25.4, 90), 'svc_f_west': ('F', -24.5, -25.4, -90), 'svc_f_east': ('F', 29.5, -25.4, 90), 'wc_f_lobby': ('F', 13, 16.1, 90), 'first_aid_bed': ('F', 24.6, 21, 90), 'lost_property': ('F', 25, 22.7, 180), 'section_switches': ('F', -.6, 18.8, 180), 'console_fuse': ('F', 2.4, 18.8, 180), 'bench_charge': ('F', 16.6, -10.6, 0), 'gallery_rail': ('F', 11, -7, 135), 'exit_glass': ('F', 32.9, 17, -90), 'cinema_rear': ('F', -14, -23.2, 0),
 'camp_sofa': ('G', -19.6, 15.7, -90), 'camp_pit': ('F', 3.4, -16.0, 0), 'camp_row': ('F', -26.6, -20, 90),
 'home_stairs_top': ('F', -21.5, -36.6, 180), 'home_entry': ('F', -13, -28.4, 0), 'home_cross': ('F', -13, -40, 0), 'home_aisle_w': ('F', -29.6, -40, -90), 'home_aisle_e': ('F', 7.6, -40, 90), 'home_dining': ('F', -27.5, -38.2, 180), 'home_14': ('F', -16.5, -36, 90), 'home_landing': ('F', -20.4, -35, 90), 'home_room_20': ('F', -1.5, -37.6, 90), 'home_stock_center': ('F', 2, -31.5, 0),
 # new: below
 'tv_cart_studio': ('B', 9.2, -14.7, -90), 'tv_cart_archive': ('B', -28, 20.4, 90), 'starter_wedge': ('B', 21, -12.4, 0),
 'backstage_w': ('B', -25, -25.5, -90), 'backstage_e': ('B', 6, -25.5, 90), 'workshop_center': ('B', -13, -31, 0), 'laundry': ('B', -21, -31.6, 0), 'costume_center': ('B', 5.4, -31.2, 0), 'costume_back': ('B', 7, -35.9, 180), 'dock_door': ('B', 2.3, 22.7, 180), 'dock_hoist': ('B', 3.7, 22.9, 180), 'dock_can': ('B', 4.1, 22.5, 180), 'trailer_crate_8': ('B', 2.1, 34.6, 180), 'trailer_mid': ('B', 1.9, 29.5, 180),
 'lift_b_e_door': ('B', 21.4, 0, 90), 'park_lobby_center': ('B', 34, 0, -90), 'park_vending': ('B', 32.6, -2.3, 0), 'park_pay': ('B', 34.6, -2.4, 0), 'park_door': ('B', 38.6, 0, -90), 'park_wagon': ('B', 61.5, 10.4, 32), 'park_boot': ('B', 63.1, 6.9, 122), 'park_ramp': ('B', 46, 18.6, 180), 'park_booth': ('B', 40.4, 15.6, -90), 'park_stairs': ('B', 78.2, -11.75, 90), 'park_mid': ('B', 57, 9.6, 90),
 # new: East Wing
 'ew_site': ('G', 32.4, 0, -90), 'ew_mid': ('G', 54, 0, 90), 'ew_east': ('G', 73.4, 0, 90), 'salon_book': ('G', 38.6, -7.7, 180), 'salon_lamp': ('G', 37, -10, 0), 'ew_mirror': ('G', 41.7, -9, -90), 'ew_portraits': ('G', 45.6, -10.4, 90), 'portrait_marks': ('G', 49.4, -11.6, 0), 'portrait_camera': ('G', 49.4, -8.4, 0), 'pets_tank': ('G', 54.4, -10.2, 90), 'pets_center': ('G', 59.6, -10, 0), 'travel_center': ('G', 70, -11.6, 0),
 'ew_table': ('G', 51.2, 8.8, 90), 'court_fountain': ('G', 54.6, 5.6, 180), 'ew_stairs_top': ('G', 78.2, -1.6, 0), 'ew_old_entrance': ('G', 80, 6, -90), 'ew_rear_mid': ('G', 56, -17.3, 90),
 # new: above
 'lift_m_door': ('C', 15.8, 0, -90), 'plant_ladder': ('C', 24, 4.2, 180), 'cat_chair_fountain': ('C', 6.4, 6.7, 0), 'cat_chair_camp': ('C', 10.9, -6.7, 90), 'cat_chair_wc': ('C', 12, 11, -90), 'cat_chair_bell': ('C', -14, -35.8, 180), 'cat_crossing': ('C', 0, -40, 0), 'cat_ladder_home': ('C', -7, -29.6, 180), 'cat_ladder_exit': ('C', 12, 12.8, 180),
 'roof_hatch': ('R', 24, 6, 180), 'roof_seat': ('R', 10.6, 4.4, 180), 'roof_signal': ('R', 14, 8, 180), 'roof_edge': ('R', 14, 14, 180),
}
# ==================================================================== HIDING PLACES
# id: (storey, x, z, yaw, kind, family, quality g/p, wave, eye height)
#   kind = what today's code knows, or the family for places that are new; family = the twelve behaviours of 14, 7.2
HIDE = {
 # today's fourteen
 'hide_photo_booth': ('G', -22, 1.6, 180, 'booth', 'booth', 'g', 1, 1.25), 'hide_fitting_1': ('G', -29.8, -23, 180, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_fitting_3': ('G', -25.4, -23, 180, 'curtain', 'curtain', 'p', 1, 1.5),
 'hide_castle': ('G', -5, -22, 180, 'castle', 'box', 'g', 1, .95), 'hide_stall': ('G', 8.4, 18.6, 90, 'stall', 'stall', 'g', 1, 1.55), 'hide_locker_sec': ('F', -2.5, 14, -90, 'locker', 'locker', 'p', 1, 1.5), 'hide_ballpit': ('F', 5.5, -20.5, 180, 'ballpit', 'ballpit', 'g', 1, .62),
 'hide_cinema': ('F', -29.5, -17, -90, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_kitchen': ('F', -29.8, 22.8, -90, 'fridge', 'deaf', 'g', 1, 1.25), 'hide_archive': ('B', -11.6, 6, 90, 'locker', 'locker', 'g', 1, 1.5), 'hide_studio': ('B', -10.4, -22.5, -90, 'wardrobe', 'rail', 'g', 1, 1.5),
 'hide_generator': ('B', 29.8, -4, 90, 'locker', 'locker', 'g', 1, 1.5), 'hide_boiler': ('B', 30, 10, 90, 'locker', 'locker', 'p', 1, 1.5), 'hide_loading': ('B', -10.2, 21, -90, 'crate', 'box', 'p', 1, .82),
 # ground
 'hide_stall_w': ('G', 16.43, 19.05, 0, 'stall', 'stall', 'g', 1, 1.55),
 'hide_rack_1': ('G', -15.3, -16.9, 180, 'rack', 'rack', 'p', 1, 1.3), 'hide_rack_2': ('G', -21.6, -16.6, 180, 'rack', 'rack', 'p', 1, 1.3), 'hide_rack_3': ('G', -12.6, -16.4, 90, 'rack', 'rack', 'p', 1, 1.2),
 'hide_train_table': ('G', 2.7, -17.0, 180, 'under', 'under', 'p', 1, .35), 'hide_toy_tent': ('G', 8.9, -19.6, 180, 'box', 'box', 'g', 1, .8), 'hide_volt_carton': ('G', 14.6, -21.2, 180, 'box', 'box', 'g', 1, .8),
 'hide_staff_locker': ('G', 17.6, -32.5, 180, 'locker', 'locker', 'g', 2, 1.5),
 'hide_bell_cupboard': ('G', -9.6, -18.2, 90, 'locker', 'locker', 'g', 1, 1.5), 'hide_volt_table': ('G', 25.9, -21.2, 90, 'under', 'under', 'p', 2, .35),
 # upper
 'hide_row_rear': ('F', -16.63, -18.4, 90, 'row', 'row', 'p', 1, .5), 'hide_row_side': ('F', -22.03, -21.8, 90, 'row', 'row', 'p', 2, .5),
 'hide_party_table': ('F', 8.1, -14.6, 180, 'under', 'under', 'p', 1, .35),
 'hide_slide': ('F', -3.4, -21.75, -90, 'box', 'box', 'g', 1, .5), 'hide_sim': ('F', 25.6, -19.6, 90, 'booth', 'booth', 'g', 1, 1.15), 'hide_row_mid': ('F', -19.33, -20, 90, 'row', 'row', 'p', 1, .5), 'hide_row_back': ('F', -13.7, -21.6, 90, 'row', 'row', 'g', 1, .6), 'hide_row_front': ('F', -23.38, -19.2, 90, 'row', 'row', 'p', 2, .5),
 'hide_air_hockey': ('F', 24.9, -16, 90, 'under', 'under', 'p', 1, .35), 'hide_wc_f': ('F', 13.9, 22.4, 90, 'stall', 'stall', 'g', 2, 1.55), 'hide_home_stock': ('F', 7.4, -30.5, 90, 'box', 'box', 'g', 2, .7),
 # Bellamy's Home
 'hide_loft': ('F', .75, -45.2, -90, 'under', 'under', 'g', 2, 2.0), 'hide_bed_2': ('F', -16.9, -45.2, 180, 'under', 'under', 'p', 1, .25), 'hide_wardrobe_3': ('F', -5.5, -45.3, 90, 'locker', 'locker', 'g', 1, 1.5), 'hide_shower': ('F', -6.3, -51.4, 180, 'curtain', 'curtain', 'g', 2, 1.5),
 'hide_dining': ('F', -28.2, -36, 0, 'under', 'under', 'p', 1, .35), 'hide_kids_tent': ('F', -4.2, -45.2, -90, 'box', 'box', 'g', 2, .8), 'hide_garden': ('F', -29.8, -51.0, 180, 'box', 'box', 'g', 2, 1.4), 'hide_bed_14': ('F', -15.1, -37.6, 90, 'under', 'under', 'p', 1, .25), 'hide_closet_14': ('F', -18.45, -35, -90, 'locker', 'locker', 'g', 1, 1.5),
 'hide_guest': ('F', -2.2, -50.8, 180, 'under', 'under', 'p', 2, .3), 'hide_coats_19': ('F', -16.5, -27.6, 0, 'rack', 'rack', 'p', 1, 1.4),
 'hide_bunk': ('F', -21.1, -50.6, 180, 'under', 'under', 'p', 2, .3), 'hide_home_hamper': ('F', -5.5, -31.2, 90, 'box', 'box', 'g', 2, .7),
 # below
 'hide_store_rail': ('B', -14.2, -9.4, 90, 'rail', 'rail', 'p', 1, 1.5), 'hide_store_crate': ('B', -28.9, -7.4, 180, 'box', 'box', 'g', 1, .82), 'hide_store_cage': ('B', -13.3, -16.7, 90, 'box', 'box', 'g', 1, 1.2), 'hide_store_back': ('B', -26.0, -21.1, -90, 'box', 'box', 'p', 1, .9), 'hide_store_wrap': ('B', -17.4, -5.2, 90, 'sheet', 'sheet', 'p', 1, 1.5),
 'hide_hamper': ('B', -20.5, -33.5, 180, 'box', 'box', 'g', 2, .7), 'hide_gen_grate': ('B', 22.5, -6, 0, 'under', 'under', 'g', 1, -.5), 'hide_gen_duct': ('B', 30.1, -16.2, 90, 'box', 'box', 'p', 2, .9), 'hide_gen_cabinet': ('B', 17.0, -23.45, 180, 'locker', 'locker', 'g', 2, 1.5),
 'hide_costume': ('B', 7.5, -34.6, 180, 'rail', 'rail', 'g', 2, 1.5), 'hide_risers': ('B', -6.6, -12.4, -90, 'under', 'under', 'g', 1, .4), 'hide_audience': ('B', 2.3, -14.07, 90, 'row', 'row', 'p', 1, .5),
 # East Wing
 'hide_sheet_1': ('G', 42, 1.8, 0, 'sheet', 'sheet', 'p', 1, 1.1), 'hide_sheet_2': ('G', 51.6, -2.0, 180, 'sheet', 'sheet', 'p', 1, 1.4), 'hide_sheet_3': ('G', 60, 1.8, 0, 'sheet', 'sheet', 'g', 1, 1.1), 'hide_sheet_4': ('G', 67, -1.7, 180, 'sheet', 'sheet', 'p', 2, 1.4),
 'hide_salon_dryer': ('G', 34, -8, 90, 'sheet', 'sheet', 'p', 1, 1.1), 'hide_salon_back': ('G', 41.9, -14.7, 180, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_backdrop': ('G', 50.6, -14.7, 180, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_kennel': ('G', 64.25, -14.6, 90, 'box', 'box', 'g', 2, .7),
 'hide_table_8': ('G', 49.7, 10.2, 0, 'under', 'under', 'p', 2, .35), 'hide_sheet_5': ('G', 76.0, 9.2, -90, 'sheet', 'sheet', 'p', 2, 1.1),
 # Level P
 'hide_boot': ('B', 61.75, 7.75, -58, 'deaf', 'deaf', 'g', 1, .6), 'hide_under_car': ('B', 59.9, 9.45, 180, 'under', 'under', 'p', 1, .2), 'hide_booth_p': ('B', 40.4, 15.5, -90, 'booth', 'booth', 'g', 2, 1.1), 'hide_tarp': ('B', 57.1, -3.2, -90, 'sheet', 'sheet', 'g', 1, .8),
 # added after the walk of the night (walk_night.py): a second choice within 8 m where a hunt had only one
 'hide_rack_4': ('G', -24.6, -15.8, 90, 'rack', 'rack', 'p', 2, 1.3), 'hide_wardrobe_2': ('F', -19.2, -42.9, -90, 'locker', 'locker', 'g', 2, 1.5), 'hide_desk_9': ('F', -20.35, -44.7, 90, 'under', 'under', 'p', 2, .35), 'hide_tea_table': ('F', -3.5, -42.9, 0, 'under', 'under', 'p', 2, .3),
 'hide_p_locker': ('B', 37.5, -9, -90, 'locker', 'locker', 'g', 2, 1.5), 'hide_p_cage': ('B', 80.2, 9, 90, 'box', 'box', 'g', 2, 1.2), 'hide_dock_cage': ('B', 7.6, 21.5, 90, 'box', 'box', 'g', 2, 1.2),
}
# cover: nothing to enter and no prompt, only a place behind something. id: (storey, x, z, yaw, wave)
COVER = {
 'hide_info': ('G', 6, 9.3, 0, 1), 'hide_coffee_sofa': ('G', -17.75, 16.6, 90, 2), 'hide_wc_dryer': ('G', 10.45, 16.0, 0, 2), 'hide_cart_g': ('G', 9.9, 3, 90, 1), 'hide_bell_till': ('G', -10.9, -19.2, 90, 1), 'hide_volt_counter': ('G', 30.0, -15.2, 90, 1), 'hide_volt_island': ('G', 19.2, -17.9, 180, 1),
 'hide_toys_counter': ('G', -8.0, -15.1, -90, 2), 'hide_nursery': ('F', 5.5, -46.02, 180, 2), 'hide_pets_pen': ('G', 62.2, -5.9, 0, 2),
 'hide_ball_bin': ('F', -6.4, -14.9, 180, 2),
 'hide_race_pods': ('F', 12.4, -17.43, -90, 1), 'hide_cart_f': ('F', -15.5, -11.2, 90, 2), 'hide_prize': ('F', 13.7, -22.8, 180, 2), 'hide_ball_wall': ('F', 1.85, -18.6, -90, 1),
 'hide_home_seats': ('F', 5.1, -48.6, 0, 2), 'hide_isle': ('F', -28.1, -44.9, 180, 2), 'hide_sofa': ('F', -28.4, -29.2, 0, 2), 'hide_parlour': ('F', -7.1, -38.3, 180, 2),
 'hide_store_aisle': ('B', -19.6, -11.6, 0, 1), 'hide_store_boxes': ('B', -23.4, -13.0, 180, 2), 'hide_archive_shelf': ('B', -15.1, 12.4, 90, 1), 'hide_gen_tank': ('B', 14.2, -18.0, 180, 1), 'hide_gen_drums': ('B', 13.55, -8.6, 0, 1), 'hide_gen_battery': ('B', 28.1, -9.9, 180, 1), 'hide_gen_block': ('B', 21, -15.3, 180, 1),
 'hide_control': ('B', 9.6, -14.4, -90, 1), 'hide_studio_flat': ('B', 5.0, -22.15, 180, 1),
 'hide_salon_basin': ('G', 36.6, -13.4, 180, 1), 'hide_portrait_desk': ('G', 44.4, -6.4, -90, 2), 'hide_pets_till': ('G', 54.8, -7.4, -90, 2), 'hide_travel': ('G', 70, -10.4, 180, 2), 'hide_ew_planter': ('G', 35, 2.4, 0, 2), 'hide_fountain': ('G', 54.6, 11.35, 0, 2),
 # second choices, as above
 'hide_claw': ('F', 11.9, -14.1, 180, 2), 'hide_volt_tables': ('G', 17.0, -16.3, 90, 2), 'hide_gondola': ('G', 4.6, -18.4, 180, 2), 'hide_gondola_2': ('G', 4.4, -13.7, 180, 2),
 'hide_flatpack': ('F', 2.45, -36.7, 90, 2), 'hide_store_crates': ('B', -26.0, -3.4, 180, 2), 'hide_store_open': ('B', -15.3, -19.7, 180, 2), 'hide_tv_camera': ('B', -2.7, -14.5, 0, 2), 'hide_vanity': ('B', -6.8, -23.35, 180, 2), 'hide_studio_crate': ('B', 8.7, -23.35, 90, 2),
 'hide_ew_shelf': ('G', 51.95, -13.0, -90, 2), 'hide_pets_gondola': ('G', 58.0, -12.2, 90, 2), 'hide_travel_2': ('G', 71.45, -9.5, 90, 2), 'hide_ew_planter_2': ('G', 71.5, 2.4, 0, 2), 'hide_pallets': ('B', 71.9, -16.75, 180, 2),
}
# window display plinths where the player can POSE (id: storey,x,z,yaw)
POSE = {
 'pose_bell_l': ('G', -27.5, -13.2, 180), 'pose_bell_r': ('G', -14.5, -13.2, 180), 'pose_toys': ('G', 7, -13.2, 180), 'pose_volt': ('G', 27, -13.2, 180),
 'pose_storage': ('B', -24, -10, 180), 'pose_studio': ('B', 0, -22.8, 180), 'pose_play': ('F', -5, -13.2, 180), 'pose_cinema': ('F', -11.5, -15.2, 180),
 'pose_home': ('F', 2, -37.5, 0), 'pose_doors': ('G', 3.2, 22, 0),
}
# twenty furnished rooms and other places that are not rooms of their own: id: (room, x0, z0, x1, z1, name, floor)
AREAS = {
 'home_1': ('home_floor', -19.7, -52, -14, -46.5, 'master bedroom', 'carpet'), 'home_2': ('home_floor', -19.7, -46.5, -14, -41, 'double bedroom', 'carpet'), 'home_3': ('home_floor', -12, -46.5, -5, -41, 'dressing room', 'carpet'), 'home_4': ('home_floor', -12, -52, -5, -46.5, 'bathroom', 'hard'),
 'home_5': ('home_floor', -31, -46.5, -25.3, -41, 'kitchen with island', 'hard'), 'home_6': ('home_floor', -25.3, -52, -19.7, -46.5, 'bunk room', 'carpet'), 'home_7': ('home_floor', -31, -33, -24, -27, 'corner sofa', 'carpet'), 'home_8': ('home_floor', -31, -39, -24, -33, 'dining room', 'carpet'),
 'home_9': ('home_floor', -25.3, -46.5, -19.7, -41, 'study', 'carpet'), 'home_10': ('home_floor', -12, -39, -5, -33, "Grandma's parlour", 'carpet'), 'home_11': ('home_beds', -5, -46.5, 0, -41, "children's room", 'carpet'), 'home_12': ('home_beds', 0, -46.5, 5, -41, 'room with a loft bed', 'carpet'),
 'home_13': ('home_floor', -31, -52, -25.3, -46.5, 'garden set with shed', 'turf'), 'home_14': ('home_floor', -19, -39, -14, -33, "teenager's room", 'carpet'), 'home_15': ('home_beds', -5, -52, 0, -46.5, 'guest room', 'carpet'), 'home_16': ('home_beds', 5, -46.5, 9, -41, 'nursery', 'carpet'),
 'home_17': ('home_beds', 0, -52, 9, -46.5, 'home cinema', 'carpet'), 'home_18': ('home_floor', -12, -33, -5, -27, 'utility room', 'hard'), 'home_19': ('home_floor', -19, -33, -14, -27, 'hall with coats', 'carpet'), 'home_20': ('home_beds', -5, -39, 9, -36, 'empty floor, tape outline: YOUR ROOM HERE!', 'carpet'),
 'home_aisle': ('home_floor', -31, -41, 9, -39, 'main aisle', 'carpet'), 'home_cross_aisle': ('home_floor', -14, -52, -12, -27, 'cross aisle', 'carpet'), 'home_landing': ('home_floor', -24, -39, -19, -34.2, 'head of the stairs', 'carpet'),
 'food_1': ('food_court', -25.9, 21.85, -20.1, 24, 'Noodle Hut (F4)', 'hard'), 'food_2': ('food_court', -19.9, 21.85, -14.1, 24, 'Monster Burger (F5)', 'hard'), 'food_3': ('food_court', -13.9, 21.85, -8.1, 24, 'Pizza Moon (F6)', 'hard'), 'food_4': ('food_court', -7.9, 21.85, -3.3, 24, 'Cone Zone (F7)', 'hard'), 'food_kitchen_w': ('food_court', -30.9, 21.85, -26.1, 24, 'shared cold room', 'hard'),
 'laundry': ('workshop', -23, -35, -17.6, -27, 'laundry corner', 'hard'), 'salon_nook': ('ew_salon', 40.2, -16, 43, -13.4, 'colour-mixing nook', 'hard'), 'stair_ew_b': ('car_park', 76.6, -12.6, 79.8, -2.2, 'east stairs', 'hard'), 'booth_p': ('car_park', 39, 14.3, 41.7, 16.9, "attendant's booth", 'hard'),
}
# ==================================================================== FURNITURE OF THE NEW ROOMS
# types that nobody has modelled yet: name: (w, h, d, wall, solid). Until the model exists the game shows a grey box of this size
NEW_TYPES = {
 'street_clock': (.95, 1.0, .95, 0, 0),       # four faces, hung from the roof frame over the west end of the opening; runs on the mains, so it stands at 23:41 until 01:47 and is 2 h 06 min slow from then on
 'shutter_stand': (1.3, 1.55, .32, 0, 1), 'charge_post': (.24, 1.15, .24, 0, 1),
 # hiding places for finished rooms
 'train_table': (1.8, .62, 1.15, 0, 1), 'tv_carton': (1.5, 1.25, .85, 0, 1), 'sim_cabinet': (1.05, 1.95, 1.75, 0, 1), 'stock_cage': (1.3, 1.95, 1.1, 0, 1), 'figure_wrapped': (.7, 1.95, .6, 0, 1), 'vac_island': (2.0, .95, 1.1, 0, 1),
 'floor_grate': (1.3, .03, .9, 0, 0), 'duct_mouth': (1.1, 1.15, 1.2, 0, 1), 'battery_rack': (1.6, 1.3, .6, 0, 1),
 # toilets, cleaning
 'wc_pan': (.38, .8, .7, 0, 1), 'cubicle_panel': (1.7, 2.0, .04, 0, 1), 'cubicle_front': (1.0, 2.0, .04, 0, 1), 'urinal': (.4, .75, .36, 1, 1), 'basin_row': (1.4, .9, .55, 0, 1), 'basin_small': (.5, .88, .42, 0, 1), 'mirror_long': (1.4, .95, .03, 1, 0),
 'hand_dryer': (.3, .36, .2, 1, 0), 'towel_dispenser': (.32, .4, .14, 1, 0), 'baby_change': (.9, .55, .14, 1, 0), 'grab_rail': (.75, .1, .09, 1, 0), 'mop_sink': (.6, .55, .5, 0, 1), 'drinking_fountain': (.45, .95, .4, 0, 1), 'cleaning_cart': (1.15, 1.05, .55, 0, 1), 'cleaning_plan': (.3, .42, .02, 1, 0),
 # back of house
 'cage_trolley': (.8, 1.75, .7, 0, 1), 'rolled_carpet': (3.0, .34, .34, 0, 1), 'pallet_rack': (2.7, 3.0, 1.0, 0, 1), 'mattress_stack': (2.0, 1.3, 1.5, 0, 1), 'box_furniture': (1.1, 1.25, .95, 0, 1), 'staff_table': (1.8, .75, .9, 0, 1), 'fridge_home': (.7, 1.8, .7, 0, 1),
 # Bellamy's Home
 'bed_double': (1.7, .95, 2.1, 0, 1), 'bunk_bed': (1.05, 1.75, 2.05, 0, 1), 'loft_bed': (1.1, 2.0, 2.05, 0, 1), 'wardrobe_slat': (2.0, 2.15, .65, 0, 1), 'kitchen_island': (2.0, .92, .9, 0, 1), 'dining_table': (2.4, .75, 1.05, 0, 1), 'sofa_corner': (2.6, .85, .95, 0, 1), 'armchair': (.85, .95, .85, 0, 1),
 'tv_bench': (1.6, .45, .42, 0, 1), 'bookcase': (.9, 1.95, .32, 0, 1), 'bathtub': (1.7, .58, .75, 0, 1), 'shower': (.95, 2.1, .95, 0, 1), 'basin_home': (.8, .86, .5, 0, 1), 'washer': (.6, .86, .62, 0, 1), 'freezer_chest': (1.4, .9, .7, 0, 1), 'cot': (.75, 1.0, 1.35, 0, 1), 'play_tent': (1.3, 1.45, 1.3, 0, 1),
 'garden_shed': (1.8, 2.15, 1.4, 0, 1), 'garden_table': (1.2, .74, .8, 0, 1), 'closet_home': (1.1, 2.2, .95, 0, 1), 'set_sign': (.4, 1.3, .3, 0, 0), 'tape_outline': (3.2, .005, 2.2, 0, 0), 'mirror_wall_home': (.8, 1.6, .04, 1, 0),
 # below
 'industrial_washer': (.9, 1.45, .95, 0, 1), 'laundry_hamper': (.95, .95, .65, 0, 1), 'sewing_table': (1.2, .75, .6, 0, 1), 'garment_rail_long': (2.4, 1.95, .6, 0, 1), 'steam_press': (1.2, 1.2, .7, 0, 1), 'chain_hoist': (.25, 1.9, .2, 1, 0),
 # East Wing
 'bench_sheeted': (1.9, .95, .8, 0, 1), 'tall_sheeted': (1.0, 1.95, 1.0, 0, 1), 'table_long': (3.2, .75, 1.0, 0, 1), 'fountain_rim': (1.55, .5, .35, 0, 1), 'fountain_bowl': (.9, 1.5, .9, 0, 1), 'salon_chair': (.65, 1.05, .8, 0, 1), 'dryer_chair': (.75, 1.45, .85, 0, 1), 'backwash': (.65, 1.0, 1.25, 0, 1), 'salon_station': (1.0, 1.9, .35, 1, 1),
 'photo_backdrop': (3.0, 2.6, .25, 0, 1), 'portrait_camera': (.6, 1.5, .6, 0, 1), 'portrait_frames': (4.2, 1.6, .05, 1, 0), 'fish_tank': (1.8, 1.5, .6, 0, 1), 'kennel_row': (1.1, 1.6, 1.0, 0, 1), 'pet_pen': (1.6, .6, 1.2, 0, 1), 'brochure_rack': (1.2, 1.8, .35, 0, 1), 'hoarding_poster': (2.4, 1.6, .02, 1, 0),
 # Level P
 'wagon': (1.85, 1.5, 4.7, 0, 1), 'cones_tarp': (1.7, 1.25, 2.6, 0, 1), 'pay_machine': (.8, 1.75, .6, 0, 1), 'barrier_post': (.35, 1.1, .35, 0, 1), 'wheel_stop': (1.8, .1, .15, 0, 0), 'bollard': (.2, 1.0, .2, 0, 1),
 # above
 'folding_chair': (.45, .85, .5, 0, 1), 'air_handler': (3.2, 2.0, 1.6, 0, 1), 'lift_machine': (1.4, 1.3, 1.1, 0, 1), 'control_cabinet': (1.0, 2.05, .66, 0, 1), 'ladder_fixed': (.5, 3.0, .15, 1, 0), 'ladder_fold': (.55, .3, 1.2, 1, 0), 'hatch_house': (1.4, 1.0, 1.4, 0, 1), 'vent_cowl': (.8, 1.1, .8, 0, 1), 'roof_condenser': (2.6, 1.6, 1.2, 0, 1),
}
# parts of a new type that stop a person, where it is not the full box: [cx, cy, cz, w, h, d]
NEW_COLLIDERS = {'fountain_rim': [[0, .23, 0, 1.66, .46, .35]],       # seven arcs of one ring: a straight box as long as the arc would reach into the next one
 'cubicle_front': [[-.41, 1.0, 0, .18, 2.0, .04], [.41, 1.0, 0, .18, 2.0, .04]], 'shower': [[-.455, 1.05, 0, .04, 2.1, .95], [.455, 1.05, 0, .04, 2.1, .95], [0, .06, 0, .95, .12, .95]], 'play_tent': [[0, .7, -.6, 1.3, 1.4, .1], [-.6, .7, 0, .1, 1.4, 1.3], [.6, .7, 0, .1, 1.4, 1.3]],
                 'closet_home': [[-.53, 1.1, 0, .04, 2.2, .95], [.53, 1.1, 0, .04, 2.2, .95]], 'loft_bed': [[-.5, 1, -.97, .1, 2, .1], [.5, 1, -.97, .1, 2, .1], [-.5, 1, .97, .1, 2, .1], [.5, 1, .97, .1, 2, .1], [0, 1.65, 0, 1.1, .3, 2.05]], 'garden_shed': [[0, 1.07, -.67, 1.8, 2.15, .06], [-.87, 1.07, 0, .06, 2.15, 1.4], [.87, 1.07, 0, .06, 2.15, 1.4], [-.62, 1.07, .67, .5, 2.15, .06], [.62, 1.07, .67, .5, 2.15, .06]],
                 'ladder_fixed': [[0, 1.5, 0, .5, 3.0, .15]]}
# room: [(type, x, z, yaw, options)]   h = height above the floor, hide = the hiding place it is
HI = lambda h, **k: dict(h=h, **k)
def rep(t, xs, zs, yaw, **k): return [(t, x, z, yaw, dict(k)) for x in xs for z in zs]
def stalls(xs, x0, x1, zs, back):
    """cubicles along the west (back=-1) or east (back=1) wall: dividers at zs, fronts between them, pans at the wall"""
    o = []; w = x1 - x0; cx = (x0 + x1) / 2; fx = x1 if back < 0 else x0
    for z in zs: o.append(('cubicle_panel', cx, z, 0, dict(w=w)))
    for a, b in zip(zs, zs[1:]): o.append(('cubicle_front', fx, (a + b) / 2, 90, dict(w=b - a))); o.append(('wc_pan', (x0 + .38) if back < 0 else (x1 - .38), (a + b) / 2, -90 if back < 0 else 90, {}))
    return o
FURN = {
 'loading': [('stock_cage', 7.75, 21.5, 90, dict(hide='hide_dock_cage'))],       # bales of cardboard, for the paper man
 'bellamys': [('wardrobe', -9.56, -18.2, 90, dict(hide='hide_bell_cupboard'))],
 'toy_kingdom': [('train_table', 2.7, -17.0, 180, dict(hide='hide_train_table')), ('toy_train', 2.7, -17.0, 90, HI(.62)), ('play_tent', 8.9, -19.6, 180, dict(hide='hide_toy_tent'))],
 'volthouse': [('tv_carton', 14.6, -21.2, 180, dict(hide='hide_volt_carton')), ('vac_island', 19.2, -16.9, 0, dict(cover='hide_volt_island'))],
 'concourse_g': [('cleaning_cart', 9.15, 3.0, 90, dict(cover='hide_cart_g')), ('street_clock', -6.5, 0, 0, dict(h=4.3, id='street_clock', hangs=True))], 'entrance': [('shutter_stand', -3.4, 23.62, 0, {})], 'concourse_f': [('bench', 16.4, -11.45, 180, {}), ('charge_post', 17.6, -11.6, 0, {}), ('cleaning_cart', -16.3, -11.2, 90, dict(cover='hide_cart_f'))]
    # a gallery that is being given up: kiosks under dust sheets, the chairs of the food court on top of each other, what leaves on Monday, a clock nobody winds any more
    + [('bench_sheeted', -25.5, -4.6, 90, {}), ('tall_sheeted', -25.6, -2.75, 90, {}), ('stanchion_rope', -24.2, -3.9, 90, {}), ('bench_sheeted', 25.6, -5.4, 0, {}), ('tall_sheeted', 27.5, -5.5, 180, {}), ('chair_sheeted', 23.7, -5.5, -20, {}), ('sign_sale_a', 25.4, -4.3, 8, {})]
    + [('food_chair', x, 11.35 + .012 * k, q, HI(.075 * k)) for x, q, n in ((-3.3, 180, 5), (-3.95, 176, 4), (-4.6, 184, 6)) for k in range(n)]
    + [('pallet_boxes', 9.9, -11.3, 180, {}), ('hand_truck', 8.75, -11.4, 180, {}), ('boxes_stack', 11.5, -11.5, 180, {}), ('rolled_carpet', -10.6, -11.55, 0, {}), ('rolled_carpet', -10.4, -11.15, 2, {}), ('ladder', -24.8, 5.2, 70, {}), ('box_carton', -24.1, 5.0, 25, {})]
    + [('clock_wall', 5.2, 11.86, 0, dict(h=2.55, id='concourse_f_clock_stopped')), ('poster_closing', -7.6, -11.86, 180, HI(1.2)), ('poster_closing', 13.4, -11.86, 180, HI(1.2)), ('poster_closing', 30.85, 5.4, 90, HI(1.2)), ('poster_closing', -30.85, .6, -90, HI(1.2))],
 'arcade': [('sim_cabinet', 25.65, -19.6, 90, dict(hide='hide_sim')), ('counter_shop', 13.9, -21.95, 180, dict(cover='hide_prize'))],
 'mannequin_storage': [('garment_rail_long', -14.2, -9.4, 90, dict(hide='hide_store_rail')), ('crate_open', -28.9, -7.4, 180, dict(hide='hide_store_crate')), ('stock_cage', -13.3, -16.7, 90, dict(hide='hide_store_cage')), ('figure_wrapped', -20.3, -11.6, 0, dict(cover='hide_store_aisle')), ('figure_wrapped', -18.9, -11.6, 12, dict(cover='hide_store_aisle')),
                       ('figure_wrapped', -17.55, -5.6, 90, dict(hide='hide_store_wrap')), ('figure_wrapped', -17.6, -4.8, 70, dict(hide='hide_store_wrap'))],
 'generator': [('floor_grate', 22.5, -6.0, 0, dict(hide='hide_gen_grate')), ('duct_mouth', 30.25, -16.2, 90, dict(hide='hide_gen_duct')), ('control_cabinet', 17.0, -23.55, 180, dict(hide='hide_gen_cabinet')), ('boiler_tank', 14.2, -17.0, 0, dict(cover='hide_gen_tank')), ('barrel', 12.9, -9.35, 0, dict(cover='hide_gen_drums')), ('barrel', 13.62, -9.42, 40, dict(cover='hide_gen_drums')), ('barrel', 14.34, -9.33, 80, dict(cover='hide_gen_drums')), ('battery_rack', 28.1, -9.05, 0, dict(cover='hide_gen_battery'))],
 'studio_1996': [('chairs_audience_row', 2.3, -14.72, 0, dict(hide='hide_audience')), ('chairs_audience_row', 2.3, -13.42, 0, dict(hide='hide_audience'))],
 'restrooms': [('drinking_fountain', 7.36, 13.1, -90, {}), ('cleaning_plan', 10.4, 14.05, 0, HI(1.4)), ('trash_bin', 7.42, 13.8, -90, {}), ('wet_floor_sign', 13.6, 13.5, 160, {}), ('poster_missing_sam', 7.16, 12.7, -90, HI(1.2)), ('poster_safety', 14.6, 12.15, 180, HI(1.3))],
 'wc_g_men': [('basin_row', 7.41, 15.1, -90, {}), ('mirror_long', 7.14, 15.1, -90, HI(1.05)), ('towel_dispenser', 7.2, 14.37, -90, HI(1.25)), ('hand_dryer', 10.78, 15.9, 90, HI(1.15)), ('trash_bin', 10.55, 14.75, 90, {})]
    + stalls(None, 7.12, 8.82, (15.98, 17.0, 18.02, 19.86), -1) + rep('urinal', (10.7,), (16.9, 17.7, 18.5), 90, h=.5) + [('peeky_doll', 8.35, 19.6, -60, dict(id='doll_03', alias='peekydoll_3')), ('coffee_cup', 7.4, 15.6, 0, HI(.9))],
 'wc_g_access': [('wc_pan', 11.75, 16.5, 0, {}), ('grab_rail', 11.17, 16.4, -90, HI(.75)), ('grab_rail', 12.35, 16.93, 0, HI(.75)), ('basin_small', 12.83, 15.9, 90, {}), ('mirror_long', 13.06, 15.9, 90, HI(1.0)), ('baby_change', 13.01, 14.95, 90, HI(.9)), ('towel_dispenser', 11.19, 15.0, -90, HI(1.2))],
 'wc_g_women': [('basin_row', 16.59, 15.05, 90, {}), ('basin_row', 16.59, 16.45, 90, {}), ('mirror_long', 16.86, 15.05, 90, HI(1.05)), ('mirror_long', 16.86, 16.45, 90, HI(1.05)), ('hand_dryer', 13.42, 15.6, -90, HI(1.15)), ('towel_dispenser', 13.39, 16.4, -90, HI(1.25)), ('trash_bin', 13.62, 17.2, -90, {})]
    + [('cubicle_panel', x, 19.07, 90, dict(w=1.42)) for x in (14.21, 15.1, 15.99)] + [('cubicle_front', x, 18.36, 0, dict(w=.89)) for x in (13.77, 14.655, 15.545, 16.435)] + [('wc_pan', x, 19.5, 0, {}) for x in (13.77, 14.655, 15.545, 16.435)],
 'janitor_g': [('mop_sink', 16.56, 13.6, 90, {}), ('shelf_cleaning', 16.2, 12.37, 180, {}), ('mop_bucket', 15.76, 13.85, 90, {})],
 'svc_g_n': [('cage_trolley', -16.0, -26.5, 180, {}), ('cage_trolley', -15.1, -26.5, 180, {}), ('pallet_boxes', -10.6, -26.4, 180, {}), ('rack_rail', -5.6, -26.5, 180, {}), ('trash_bin', 11.0, -26.55, 180, {}), ('hand_truck', 11.8, -26.5, 180, {}), ('cage_trolley', 20.4, -26.5, 180, {}), ('pallet_boxes', 22.0, -26.4, 180, {}), ('box_carton', 22.9, -26.6, 170, {})],
 'toys_stock': rep('shelf_metal', (-.1, 1.5, 6.5, 8.1), (-32.6,), 180) + [('shelf_metal', -.62, -30.0, -90, {}), ('shelf_metal', -.62, -28.4, -90, {}), ('shelf_metal', 8.62, -30.8, 90, {}), ('pallet_boxes', 6.9, -28.3, 90, {}), ('ball_bin', 1.2, -29.9, 20, {}), ('hand_truck', 8.5, -29.4, 90, {}), ('box_carton', 3.0, -31.8, 30, {}), ('box_carton', 3.02, -27.6, 0, dict(door='d_toysstock'))],
 'staff_room': [('lockers_row', 17.6, -32.6, 180, dict(hide='hide_staff_locker')), ('lockers_row', 15.9, -32.6, 180, {}), ('kitchen_counter', 9.5, -31.4, -90, {}), ('fridge_home', 9.5, -29.9, -90, {}), ('staff_table', 11.9, -30.6, 90, {}), ('sofa', 12.4, -32.42, 180, {}), ('corkboard', 18.86, -28.2, 90, HI(1.2)), ('clock_wall', 9.16, -28.4, -90, HI(2.1)), ('desk_office', 18.45, -30.3, 90, {}), ('office_chair', 17.7, -30.3, -90, {})]
    + [('cafe_chair', x, z, q, {}) for x, z, q in ((11.2, -31.0, -90), (11.2, -30.1, -90), (12.6, -31.0, 90), (12.6, -30.1, 90))],
 'home_stairs': [('set_sign', -23.6, -24.6, 180, {})],
 'svc_f_n': [('rolled_carpet', -16.4, -26.6, 0, {}), ('rolled_carpet', -16.4, -26.24, 0, {}), ('popcorn_machine', -22.6, -26.45, 180, {}), ('cage_trolley', -20.6, -26.5, 180, {}), ('foam_blocks', -5.4, -26.3, 180, {}), ('trash_bin', 1.2, -26.55, 180, {}), ('arcade_1', 13.2, -26.4, 180, {}), ('arcade_2', 14.2, -26.4, 180, {}), ('pallet_boxes', 22.4, -26.4, 180, {}), ('cage_trolley', 26.2, -26.5, 180, {})],
 'wc_f': [('drinking_fountain', 14.6, 15.36, 180, {}), ('cleaning_plan', 11.2, 17.05, 0, HI(1.4)), ('trash_bin', 14.55, 16.8, 90, {})],
 'wc_f_men': [('basin_row', 7.41, 18.2, -90, {}), ('mirror_long', 7.14, 18.2, -90, HI(1.05)), ('hand_dryer', 7.22, 19.3, -90, HI(1.15)), ('trash_bin', 9.15, 17.62, 180, {})] + rep('urinal', (10.7,), (19.4, 20.2, 21.0), 90, h=.5) + stalls(None, 7.12, 8.82, (19.9, 20.9, 21.9, 23.86), -1),
 'wc_f_women': [('basin_row', 11.41, 19.6, -90, {}), ('basin_row', 11.41, 21.1, -90, {}), ('mirror_long', 11.14, 19.6, -90, HI(1.05)), ('mirror_long', 11.14, 21.1, -90, HI(1.05)), ('hand_dryer', 11.22, 22.4, -90, HI(1.15)), ('trash_bin', 11.45, 23.4, -90, {})] + stalls(None, 13.18, 14.88, (18.9, 19.9, 20.9, 21.9, 22.9), 1),
 'wc_f_access': [('wc_pan', 7.75, 16.7, 0, {}), ('grab_rail', 7.17, 16.6, -90, HI(.75)), ('basin_small', 7.4, 15.55, -90, {}), ('mirror_long', 7.14, 15.75, -90, HI(1.0)), ('baby_change', 8.5, 15.19, 180, HI(.9))],
 'first_aid': [('hospital_bed', 23.2, 21.3, -90, {}), ('hospital_bed', 23.2, 18.6, -90, {}), ('iv_stand', 22.5, 20.2, -90, {}), ('desk_office', 26.9, 19.4, 90, {}), ('office_chair', 26.1, 19.4, -90, {}), ('shelf_lostfound', 25.0, 23.62, 0, {}), ('filing_cabinet', 27.4, 21.6, 90, {}), ('corkboard', 27.86, 19.4, 90, HI(1.3)), ('basin_small', 24.6, 15.36, 180, {}), ('poster_safety', 22.15, 16.6, -90, HI(1.2)), ('cafe_chair', 23.0, 15.6, 180, {})],
 'home_floor': [
    ('bed_double', -17.2, -50.8, 180, {}), ('nightstand', -18.35, -51.6, 180, {}), ('nightstand', -16.05, -51.6, 180, {}), ('lamp_table', -18.35, -51.6, 180, HI(.52, lamp=1)), ('dresser', -17.2, -46.84, 0, {}), ('mirror_stand', -15.0, -51.4, 160, {}),
    ('bed_double', -17.3, -45.33, 180, dict(hide='hide_bed_2')), ('nightstand', -18.45, -46.15, 180, {}), ('lamp_table', -18.45, -46.15, 180, HI(.52, lamp=2)), ('wardrobe', -19.2, -42.9, -90, {}), ('bench', -17.3, -43.7, 0, {}),
    ('wardrobe_slat', -5.41, -45.3, 90, dict(hide='hide_wardrobe_3')), ('wardrobe_slat', -5.41, -43.2, 90, {}), ('mirror_stand', -11.3, -46.0, -135, {}), ('ottoman', -9.6, -43.9, 0, {}), ('shoe_shelf', -10.0, -46.26, 180, {}), ('dresser', -11.6, -41.95, -90, {}), ('lamp_table', -11.6, -41.95, -90, HI(.93, lamp=3)),
    ('bathtub', -9.2, -51.5, 180, {}), ('shower', -6.3, -51.4, 180, dict(hide='hide_shower')), ('wc_pan', -11.2, -51.5, 180, {}), ('basin_home', -10.6, -46.82, 0, {}), ('basin_home', -9.8, -46.82, 0, {}), ('mirror_wall_home', -10.2, -46.58, 0, HI(1.1, lamp=4)),
    ('kitchen_island', -28.1, -44.0, 0, dict(cover='hide_isle')), ('kitchen_counter', -30.58, -44.6, -90, {}), ('kitchen_counter', -30.58, -42.7, -90, {}), ('stove', -30.55, -46.05, -90, {}), ('fridge_home', -26.4, -46.05, 180, {}), ('stool', -28.6, -43.2, 0, {}), ('stool', -27.6, -43.2, 0, {}), ('lamp_table', -28.1, -44.0, 0, HI(1.9, lamp=5, look='lamp_pendant')),
    ('bunk_bed', -23.9, -50.9, 180, {}), ('bunk_bed', -21.1, -50.9, 180, {}), ('nightstand', -22.5, -51.65, 180, {}), ('lamp_table', -22.5, -51.65, 180, HI(.52, lamp=6)), ('rug_play', -22.5, -48.2, 0, {}), ('dresser', -20.6, -46.84, 0, {}),
    ('sofa_corner', -28.4, -30.15, 0, dict(cover='hide_sofa')), ('armchair', -30.3, -31.2, -90, {}), ('tv_bench', -29.7, -32.7, 180, {}), ('crt_tv', -29.7, -32.7, 180, HI(.45)), ('bookcase', -25.0, -27.32, 0, {}), ('bookcase', -26.0, -27.32, 0, {}), ('lamp_table', -30.5, -29.9, 0, HI(.0, lamp=7)),
    ('dining_table', -27.5, -36.0, 0, dict(hide='hide_dining')), ('lamp_table', -27.5, -36.0, 0, HI(1.7, lamp=8, look='lamp_pendant')), ('dresser', -30.6, -36.0, -90, {}), ('bookcase', -24.32, -36.6, 90, {}),
    ('desk_home', -20.23, -44.7, 90, {}), ('office_chair', -20.95, -44.7, -90, {}), ('bookcase', -24.4, -46.24, 180, {}), ('bookcase', -20.6, -46.24, 180, {}), ('lamp_table', -20.2, -45.2, 90, HI(.76, lamp=9)), ('armchair', -24.6, -41.9, -60, {}),
    ('armchair', -7.1, -37.45, 180, dict(cover='hide_parlour')), ('sofa', -9.8, -33.62, 0, {}), ('dresser', -5.38, -35.6, 90, {}), ('crt_tv', -5.4, -35.6, 90, HI(.93)), ('rug_persian', -8.4, -35.4, 90, {}), ('nightstand', -8.35, -33.45, 0, {}), ('lamp_table', -8.35, -33.45, 0, HI(.52, lamp=10)), ('bookcase', -11.76, -34.6, -90, {}),
    ('garden_shed', -29.8, -51.0, 180, dict(hide='hide_garden')), ('garden_table', -27.2, -47.9, 0, {}), ('cafe_chair', -28.1, -47.9, -90, {}), ('cafe_chair', -26.3, -47.9, 90, {}), ('planter_snake', -26.0, -51.5, 180, {}), ('planter_box', -27.4, -51.45, 180, {}), ('lamp_table', -27.2, -47.9, 0, HI(.74, lamp=13)),
    ('desk_home', -17.3, -38.52, 180, {}), ('gaming_chair', -17.3, -37.75, 0, {}), ('bed_single', -14.72, -37.75, 180, dict(hide='hide_bed_14')), ('nightstand', -15.6, -38.62, 180, {}), ('lamp_table', -17.75, -38.55, 180, HI(.76, lamp=14)), ('closet_home', -18.42, -35.0, -90, dict(hide='hide_closet_14')), ('bookcase', -16.6, -33.28, 0, {}), ('poster_band', -18.9, -37.4, -90, HI(1.2)),
    ('washer', -11.56, -32.4, -90, {}), ('washer', -11.56, -31.72, -90, {}), ('freezer_chest', -10.9, -27.5, 0, {}), ('shelf_metal', -9.2, -27.4, 0, {}), ('laundry_hamper', -5.48, -31.2, 90, dict(hide='hide_home_hamper')), ('lamp_table', -11.6, -32.4, -90, HI(.86, lamp=18)), ('ladder_fold', -7.0, -29.0, 0, HI(4.1)),
    ('rack_rail', -16.5, -27.58, 0, dict(hide='hide_coats_19')), ('bench', -18.55, -30.6, -90, {}), ('mirror_stand', -18.5, -28.4, -90, {}), ('shoe_shelf', -14.32, -32.3, 90, {}), ('dresser', -16.6, -32.62, 180, {}), ('lamp_table', -16.6, -32.62, 180, HI(.93, lamp=19)),
    ('set_sign', -14.35, -27.5, -30, {}), ('set_sign', -24.4, -39.4, 0, {}), ('set_sign', -11.7, -39.35, 0, {}), ('banner_last_day', -21.5, -39.2, 0, HI(2.4)), ('counter_shop', -21.6, -38.0, 0, {}), ('register', -21.6, -38.0, 0, HI(.98))]
    + [('cafe_chair', x, z, q, dict(seat='dining')) for x in (-28.3, -27.5, -26.7) for z, q in ((-36.85, 180), (-35.15, 0))],
 'home_beds': [
    ('play_tent', -4.2, -45.35, -90, dict(hide='hide_kids_tent')), ('bed_single', -.72, -45.3, 180, {}), ('party_table', -3.5, -42.9, 0, {}), ('chair_kid', -3.5, -43.5, 180, {}), ('rug_play', -2.4, -44.4, 0, {}), ('dresser', -1.35 + .9, -42.7, 90, {}), ('lamp_table', -.4, -42.7, 90, HI(.93, lamp=11)),
    ('loft_bed', .72, -45.3, 180, dict(hide='hide_loft')), ('desk_home', .5, -42.6, -90, {}), ('chair_kid', 1.15, -42.6, 90, {}), ('armchair', 4.15, -45.5, 135, {}), ('bookcase', 4.72, -43.4, 90, {}), ('lamp_table', .45, -42.2, -90, HI(.76, lamp=12)),
    ('bed_double', -2.2, -50.8, 180, dict(hide='hide_guest')), ('nightstand', -3.35, -51.6, 180, {}), ('lamp_table', -3.35, -51.6, 180, HI(.52, lamp=15)), ('dresser', -4.0, -46.84, 0, {}),
    ('cot', 8.18, -45.4, 90, {}), ('armchair', 6.05, -45.05, -135, {}), ('dresser', 8.62, -43.2, 90, {}), ('lamp_table', 8.62, -43.2, 90, HI(.93, lamp=16)), ('plush_bear', 6.2, -42.0, 20, {}),
    ('cinema_seats', 5.1, -49.45, 0, dict(cover='hide_home_seats')), ('cinema_seats', 5.1, -48.0 + .55, 0, {}), ('tv_bench', 5.1, -51.6, 180, {}), ('living_window', 5.1, -51.78, 180, HI(.5)), ('speaker_tower', 3.6, -51.6, 180, {}), ('speaker_tower', 6.6, -51.6, 180, {}), ('popcorn_machine', 8.5, -47.2, 90, {}), ('lamp_table', 8.6, -51.6, 180, HI(.0, lamp=17)),
    ('tape_outline', -1.4, -37.5, 0, dict(lamp=20)), ('box_furniture', 3.4, -36.65, 0, dict(cover='hide_flatpack')), ('set_sign', .9, -38.5, 0, {}), ('set_sign', 8.5, -39.4, 60, {})],
 'home_stock': rep('pallet_rack', (-3.2, -.4), (-35.3,), 180) + [('pallet_rack', -4.3, -32.2, -90, {}), ('pallet_rack', -4.3, -29.3, -90, {}), ('mattress_stack', 2.9, -35.0, 180, {}), ('pallet_rack', -.6, -31.4, 90, {}), ('box_furniture', 7.6, -30.5, 90, dict(hide='hide_home_stock')), ('box_furniture', 8.3, -29.3, 80, {}), ('box_furniture', 7.9, -31.9, 95, {}), ('hand_truck', 8.4, -34.6, 90, {}), ('pallet_boxes', 2.6, -27.75, 0, {})],
 'svc_b_n': [('rack_rail', -28.6, -26.5, 180, {}), ('mannequin_crate', -30.4, -25.6, -90, {}), ('cage_trolley', -16.2, -26.5, 180, {}), ('laundry_hamper', -15.0, -26.45, 180, {}), ('rack_rail', -5.4, -26.5, 180, {}), ('dress_form', -4.0, -26.5, 180, {}), ('road_case', 5.6, -26.5, 180, {}), ('studio_light', 7.2, -26.4, 180, {})],
 'workshop': [('industrial_washer', -22.35, -30.2, -90, {}), ('industrial_washer', -22.35, -31.3, -90, {}), ('industrial_washer', -22.35, -32.4, -90, {}), ('laundry_hamper', -20.5, -33.5, 180, dict(hide='hide_hamper')), ('laundry_hamper', -21.6, -33.75, 170, {}), ('steam_press', -18.6, -34.4, 180, {}), ('sewing_table', -15.6, -34.5, 180, {}), ('stool', -15.6, -33.85, 0, {}),
    ('workbench', -12.4, -34.45, 180, {}), ('workbench', -9.8, -34.45, 180, {}), ('staff_table', -9.6, -30.7, 90, {}), ('mannequin_torso', -9.6, -30.7, 0, HI(.75)), ('shelf_mannequin', -5.45, -33.0, 90, {}), ('shelf_mannequin', -5.45, -31.0, 90, {}), ('shelf_metal', -5.42, -28.7, 90, {}), ('dress_form', -13.0, -28.2, 30, {}), ('dress_form', -15.8, -30.9, -20, {}), ('rack_rail', -15.4, -28.0, 0, {}), ('clothes_heap', -19.4, -29.0, 0, {})],
 'costume_store': [('garment_rail_long', 7.5, -34.6, 180, dict(hide='hide_costume')), ('garment_rail_long', 3.4, -34.6, 180, {}), ('garment_rail_long', 7.5, -32.7, 180, {}), ('garment_rail_long', 3.4, -32.7, 180, {}), ('garment_rail_long', 7.5, -29.4, 180, {}), ('shelf_metal', -.62, -35.4, -90, {}), ('shelf_metal', -.62, -33.8, -90, {}), ('shelf_metal', -.62, -31.0, -90, {}), ('wardrobe', 10.45, -30.6, 90, {}), ('sewing_table', 1.5, -36.5, 180, {}), ('mirror_stand', 10.4, -36.3, 135, {}), ('costume_peeky', .2, -29.0, -60, {})],
 'trailer': [('mannequin_crate', 1.56, z, -90, {}) for z in (25.75, 26.9, 28.05, 29.2, 30.35, 31.5, 32.65)] + [('crate_open', 2.2, 36.2, 0, dict(crate=8))],
 'svc_b_e': [('pallet_boxes', 23.6, -1.4, 180, {}), ('barrel', 25.0, -1.55, 180, {}), ('barrel', 25.65, -1.5, 180, {}), ('shelf_metal', 27.6, -1.6, 180, {})],
 'park_lobby': [('vending_machine', 32.6, -3.42, 180, {}), ('pay_machine', 34.6, -3.55, 180, {}), ('bench', 34.4, 3.5, 0, {}), ('mall_map', 32.6, 3.6, 0, {}), ('trash_bin', 36.4, -3.5, 180, {}), ('payphone', 36.0, 3.67, 0, HI(.72))],
 'car_park': [('wagon', 60.4, 8.6, 122, dict(hide='hide_boot', hides=['hide_boot', 'hide_under_car'])), ('cones_tarp', 56.7, -3.2, 0, dict(hide='hide_tarp')), ('pay_machine', 41.4, 13.75, 0, {}), ('barrier_post', 42.35, 15.6, 0, {}), ('barrier_post', 45.5, 15.6, 0, {}), ('stool', 40.4, 15.15, 0, {}), ('sewing_table', 40.9, 14.75, 180, {}), ('trash_bin', 37.5, -2.2, -90, {}), ('trash_bin', 76.2, -13.4, 90, {}), ('traffic_cone', 47.2, 18.2, 0, {}), ('traffic_cone', 48.6, 17.4, 0, {}), ('wire_spool', 72.5, 17.0, 20, {}), ('pallet_wrapped', 71.2, -17.6, 0, {}), ('pallet_wrapped', 72.6, -17.5, 8, {}), ('lockers_row', 37.4, -9, -90, dict(hide='hide_p_locker')), ('stock_cage', 80.35, 9, 90, dict(hide='hide_p_cage'))]
    + [('bollard', 38.2, z, 0, {}) for z in (-1.7, 1.7)],
 'ew_street': [('bench_sheeted', 42.0, 1.8, 0, dict(hide='hide_sheet_1')), ('tall_sheeted', 51.6, -2.0, 180, dict(hide='hide_sheet_2')), ('bench_sheeted', 60.0, 1.8, 0, dict(hide='hide_sheet_3')), ('tall_sheeted', 67.0, -1.9, 180, dict(hide='hide_sheet_4')), ('planter_box', 35.0, 1.5, 0, dict(cover='hide_ew_planter')), ('planter_palm', 46.5, -1.6, 0, {}), ('planter_palm', 64.2, 1.6, 0, {}), ('planter_box', 71.5, 1.6, 0, {}), ('gumball_machine', 38.0, 3.6, 0, {}), ('mall_map', 33.2, -3.5, 180, {}), ('hoarding_poster', 31.13, 2.4, -90, HI(1.0))],
 'ew_court': [('fountain_rim', 54.6 + 2.2 * math.sin(math.radians(a)), 10.3 - 2.2 * math.cos(math.radians(a)), a + 180 if a % 90 else (180 if a == 0 else a + 180), dict(rot=-a)) for a in (45, 90, 135, 180, 225, 270, 315)]
    + [('fountain_bowl', 54.6, 10.3, 0, dict(cover='hide_fountain')), ('table_long', 49.7, 9.2, 90, dict(hide='hide_table_8')), ('planter_fern', 47.8, 13.2, 0, {}), ('planter_palm', 59.4, 12.4, 0, {}), ('planter_box', 58.9, 5.9, 0, {}), ('candle_stand', 49.7, 12.6, 0, {})]
    + [('food_chair', x, z, q, dict(seat='table')) for x, q in ((48.85, -90), (50.55, 90)) for z in (8.1, 8.85, 9.6, 10.35)],
 'ew_salon': [('counter_shop', 39.2, -6.6, 0, {}), ('register', 39.8, -6.6, 0, HI(.98)), ('dryer_chair', 34.0, -6.85, 90, {}), ('dryer_chair', 34.0, -8.0, 90, dict(hide='hide_salon_dryer')), ('dryer_chair', 34.0, -9.15, 90, {}), ('salon_station', 42.7, -6.6, 90, {}), ('salon_station', 42.7, -10.0, 90, {}), ('salon_station', 42.7, -12.0, 90, {}), ('salon_chair', 41.7, -10.0, -90, {}), ('salon_chair', 41.7, -12.0, -90, {}), ('salon_chair', 41.7, -6.6, -90, {}),
    ('backwash', 36.0, -12.5, 0, dict(cover='hide_salon_basin')), ('backwash', 37.1, -12.5, 0, {}), ('sewing_table', 37.0, -10.75, 0, {}), ('stool', 36.2, -10.0, 0, {}), ('lamp_table', 37.3, -10.8, 0, HI(.75)), ('bed_single', 32.0, -14.7, 180, {}), ('dresser', 33.2, -15.6, 180, {}), ('wig_stand', 33.2, -15.6, 180, HI(.93)), ('sofa', 33.0, -4.7, 0, {}), ('shelf_metal', 42.55, -15.08, 90, {}), ('kitchen_counter', 31.5, -12.2, -90, {})],
 'ew_portrait': [('counter_shop', 45.3, -6.4, -90, dict(cover='hide_portrait_desk')), ('portrait_frames', 43.15, -10.6, -90, HI(.9)), ('photo_backdrop', 49.4, -13.9, 180, dict(hide='hide_backdrop')), ('portrait_camera', 49.4, -9.2, 0, {}), ('studio_light', 47.0, -10.9, -150, {}), ('studio_light', 51.9, -10.9, 150, {}), ('stool', 46.7, -12.9, 0, {}), ('sofa', 51.9, -5.0, 0, {}), ('shelf_metal', 52.6, -13.0, 90, {}), ('mirror_stand', 52.4, -8.0, 90, {})],
 'ew_pets': [('fish_tank', 53.45, -10.2, -90, {}), ('counter_shop', 55.75, -7.4, -90, dict(cover='hide_pets_till')), ('kennel_row', 64.3, -14.6, 90, dict(hide='hide_kennel')), ('kennel_row', 64.3, -13.4, 90, {}), ('kennel_row', 64.3, -12.2, 90, {}), ('gondola_toys', 57.2, -12.2, 90, {}), ('gondola_toys', 57.2, -14.0, 90, {}), ('pet_pen', 62.2, -7.0, 0, dict(cover='hide_pets_pen')), ('pet_pen', 62.2, -9.6, 0, {}), ('shelf_metal', 53.5, -13.6, -90, {}), ('shelf_metal', 53.5, -15.1, -90, {})],
 'ew_travel': [('desk_office', 67.4, -9.4, 0, {}), ('desk_office', 70.0, -9.4, 0, dict(cover='hide_travel')), ('desk_office', 72.6, -9.4, 0, {}), ('office_chair', 67.4, -10.2, 180, {}), ('office_chair', 72.6, -10.2, 180, {}), ('cafe_chair', 67.4, -8.5, 0, {}), ('cafe_chair', 70.0, -8.5, 0, {}), ('cafe_chair', 72.6, -8.5, 0, {}), ('brochure_rack', 65.35, -7.0, -90, {}), ('brochure_rack', 65.35, -9.0, -90, {}), ('brochure_rack', 74.65, -8.0, 90, {}), ('filing_cabinet', 66.0, -15.4, 180, {}), ('filing_cabinet', 66.6, -15.4, 180, {}), ('sofa', 74.4, -12.6, 90, {})],
 'ew_end': [('planter_palm', 79.6, 9.6, 0, {}), ('bench_sheeted', 76.0, 9.2, -90, dict(hide='hide_sheet_5')), ('trash_bin', 80.5, 1.6, 90, {}), ('escalator_sign', 80.4, -1.6, 0, {}), ('mall_map', 80.55, .2, 90, {})],
 'ew_rear': [('pallet_boxes', 36.0, -18.4, 180, {}), ('cage_trolley', 42.0, -18.5, 180, {}), ('trash_bin', 50.6, -18.55, 180, {}), ('shelf_metal', 63.4, -18.6, 180, {}), ('boxes_stack', 66.0, -18.6, 180, {})],
 'ew_link': [('pallet_wrapped', 33.4, -24.0, 90, {}), ('hand_truck', 33.6, -22.6, 90, {})],
 'cat_ring': [('folding_chair', 6.4, 8.05, 0, dict(watch='fountain')), ('folding_chair', 12.15, -6.65, 90, dict(watch='camp')), ('folding_chair', 13.3, 11.0, -90, dict(watch='toilets')), ('popcorn_bucket', 6.85, 8.1, 0, {}), ('popcorn_bucket', 12.2, -6.2, 0, {}), ('popcorn_bucket', 13.35, 11.5, 0, {})],
 'cat_home': [('folding_chair', -14.0, -34.75, 0, dict(watch='home')), ('popcorn_bucket', -14.4, -34.7, 0, {})],
 'plant': [('lift_machine', 22.2, -3.4, 0, {}), ('control_cabinet', 20.6, -7.6, 180, {}), ('control_cabinet', 21.7, -7.6, 180, {}), ('air_handler', 26.8, -4.6, 90, {}), ('air_handler', 26.8, 4.8, 90, {}), ('ladder_fixed', 24.0, 5.1, 0, {}), ('air_handler', 17.0, 5.6, 0, {}), ('toolbox', 21.2, 3.4, 20, {}), ('mop_bucket', 15.0, -7.2, 0, {})],
 'roof': [('hatch_house', 24.0, 4.6, 180, {}), ('roof_condenser', 28.0, -6.0, 0, {}), ('roof_condenser', 28.0, -2.4, 0, {}), ('vent_cowl', 18.0, -9.0, 0, {}), ('vent_cowl', 12.6, -9.0, 0, {}), ('vent_cowl', -11.0, 8.0, 0, {}), ('vent_cowl', -11.0, -8.0, 0, {}), ('vent_cowl', 21.0, 11.5, 0, {})],
}
# things of today's rooms that stood where a door opens now, or on the wrong side of a hiding place: id: (x, z, yaw) or None (taken away). Filled by hand after check_layout.py names them
PROP_MOVES = {
 'concourse_g_escalator_sign_1': (-.45, -5.74, 90), 'concourse_g_escalator_sign_2': (-.45, -3.4, 90), 'concourse_f_escalator_sign_2': (10.45, -2.86, -90),      # beside the post of the escalator, off the glass floor
 'loading_extinguisher_1': (-4.2, 23.779, 0),                       # its old place is now the edge of the sealed side door
 'bellamys_shelf_clothes_1': None,                                  # makes room for the alteration cupboard (hide_bell_cupboard)
 'coffee_sofa_1': (-18.72, 16.6, 90), 'coffee_ottoman_1': (-20.25, 16.5, 0),      # room to crouch between the sofa and the wall (hide_coffee_sofa)
 'bellamys_shelf_clothes_3': None,                                  # stood in the first niche of the back wall, which is now the arch to the store's own stairs
 'volthouse_shelf_tech_2': None, 'toy_kingdom_poster_toy_kingdom_1': (3.74, -23.86, 180),
}
# furniture built into finished rooms that has to give way (art change): zone: [(x0, z0, x1, z1)] cut out of it
ENV_CUTS = {'mannequin_storage': [(-28.0, -24.0, -26.0, -22.9)], 'volthouse': [(11.1, -22.1, 11.6, -21.2)]}
# doors one can see but not open: leaf without a handle, papered or boarded. The wall behind is whole. id: (storey, x, z, yaw it faces, w, h, look, room, note)
FRONTS = {
 'front_hoarding': ('G', 31, 0, -90, 8.0, 3.6, 'painted boards from post to post over the old 8 m opening of the East Wing, SEE YOU IN SPRING 2020!, plain site door in the middle', 'ew_street', 'the wall x 31, z -4..4 is this hoarding, not masonry; the back is raw plywood and studs'),
 'front_meter': ('G', 28, -27, 180, 1.0, 2.1, 'steel leaf, no handle, DANGER 400 V', 'meter_room', 'utility company opens it from its own side'),
 'front_mgmt': ('F', 19.3, 15, 180, 1.0, 2.1, 'wooden leaf, brown paper inside, four screw holes where the plate was', 'mgmt', 'Centre Management moved out in March'),
 'front_keys': ('G', 43, 4, 0, 3.0, 2.6, 'rusted roller shutter, window beside it full of keys', 'ew_keys', 'look only'),
 'front_bank': ('G', 68, 4, 0, 2.4, 3.0, 'stone front, brass letters gone, night safe welded', 'ew_bank', 'look only'),
 'front_vacant_e': ('G', 34.5, 4, 0, 6.0, 3.2, 'boards, SPACE TO LET', 'ew_vacant', 'look only'),
 'front_shop_a': ('G', -12, 12, 0, 6.0, 3.2, 'papered glass, ghost of old letters', 'closed_shop_a', 'as today'), 'front_shop_b': ('G', 24, 12, 0, 6.0, 3.2, 'papered glass, ghost of old letters', 'closed_shop_b', 'as today'),
 'front_hoist_f': ('F', -9, 22.75, 180, 1.2, 1.4, 'goods hoist, hatch half up, hand lamp burning far below', 'food_court', 'sound and light only: tape 7 is heard through it'),
 'front_hoist_b': ('B', -9, 22.75, 180, 1.2, 1.4, 'goods hoist, hatch shut', 'loading', 'dead since 2008'),
}
# ways out that belong to the closed parts, sheeted in steel by Halvorsen Site Services. No prompt, no sign above them any more
SEALED = {   # id: (storey, x, z, yaw it faces, w, h, look, when)
 'west_stair_exit': ('G', -36, -5, -90, 1.8, 2.1, 'steel sheet, stencil HSS 1/7', 'the evening of the last day'), 'home_fire_stair': ('F', -31, -40, -90, 1.6, 2.1, 'steel sheet behind a curtain of the set, HSS 2/7', 'the evening of the last day'), 'rear_fire_stair': ('F', 31, -25.5, 90, 1.6, 2.1, 'steel sheet, HSS 3/7', 'the evening of the last day'),
 'yard_door': ('G', 34, -22.8, 90, 1.6, 2.1, 'steel sheet, HSS 4/7', 'the evening of the last day'), 'dock_side_door': ('B', -5.4, 24, 0, 1.6, 2.1, 'steel sheet, HSS 5/7', 'the evening of the last day'), 'east_entrance': ('G', 81, 6, 90, 5.0, 3.0, 'steel sheets, HSS 6/7', '2019, with the East Wing'),
 'park_ramp': ('B', 45.5, 20, 0, 6.0, 3.0, 'grey block wall, painted over, sign HEADROOM 2.1 still above it, HSS 7/7 on the wicket', '2019, with Level P'),
}
# ==================================================================== POWER, LIGHT, SAFETY, HOUSE TECHNOLOGY
# circuits: fed_by = what must work after closing; from = the beat that brings it back in the night. `night` and `exit_battery` never fail before c5.01
CIRCUITS = {
 'main': dict(fed_by='panel C (public space upstairs), engine (rest)', back='c3.08', note='off by timer at 21:30'), 'night': dict(fed_by='night circuit, own breaker', back=None, note='one fitting in six; street, toilets, stairs, lift lobby'),
 'exit_battery': dict(fed_by='battery in every sign and emergency lamp', back=None, note='green, always on'), 'generator': dict(fed_by='engine, B', back='c3.07', note='lift, a third of the lamps, VoltHouse grille'), 'story': dict(fed_by='fuse of the scene', back=None, note='candles, bulb, studio, applause sign'),
 'vending': dict(fed_by='own supply', back=None, note='machines hum all night'),
 'shop_bellamys': dict(fed_by='panel_bellamys (A)', back='c2.05'), 'shop_toy_kingdom': dict(fed_by='panel_bellamys (A)', back='c2.05'), 'shop_volthouse': dict(fed_by='engine', back='c3.08'), 'shop_coffee': dict(fed_by='panel_bellamys (A)', back='c2.05'),
 'shop_arcade': dict(fed_by='panel_arcade (B)', back='c2.07'), 'shop_playhouse': dict(fed_by='panel_arcade (B)', back='c2.07'), 'shop_cinema': dict(fed_by='panel_cinema (C)', back='c2.09'), 'shop_home': dict(fed_by='panel_bellamys (A), switched by hand room by room', back='c2.05'),
 'shop_ew_salon': dict(fed_by='an extension cord from the site supply', back=None, note='the only tidy light in the wing'), 'shop_ew_portrait': dict(fed_by='site supply', back=None), 'shop_ew_pets': dict(fed_by='site supply: pump and tank lamp', back=None), 'shop_ew_travel': dict(fed_by='dead', back=None),
}
# fittings of new rooms by style: (fitting, spacing, colour temperature, switched by)
FIT = {'service': ('batten', 5.5, 4000, 'button 40 s'), 'stock': ('batten', 4.5, 4000, 'switch'), 'staff': ('panel', 3.6, 4000, 'switch'), 'restroom': ('downlight', 2.4, 4000, 'motion 20 s'), 'firstaid': ('panel', 3.2, 4000, 'switch'), 'home': ('track', 6.0, 3000, 'timer'), 'home_stairs': ('downlight', 3.0, 3000, 'timer'),
       'workshop': ('batten', 4.5, 4000, 'switch'), 'costume': ('batten', 4.5, 3000, 'switch'), 'trailer': ('strip', 4.0, 5000, 'switch'), 'lobby': ('panel', 3.0, 4000, 'motion 20 s'), 'carpark': ('bay', 0, 4000, 'motion 12 s'), 'concourse_old': ('pendant', 6.0, 3000, 'site switch'), 'salon': ('downlight', 3.6, 3000, 'switch'),
       'portrait': ('track', 4.0, 3000, 'switch'), 'pets': ('batten', 4.0, 5000, 'switch'), 'travel': ('panel', 4.0, 4000, 'switch'), 'attic': ('cage lamp', 9.0, 3000, 'switch'), 'plant': ('batten', 5.0, 4000, 'switch')}
# parking bays: rows (z0, z1, first x, number, width); the two widest are for disabled drivers, beside the lift lobby
BAY_ROWS = [(-20, -15, 45, 12, 2.5), (-6.2, -1.3, 45, 9, 2.6), (1.3, 6.2, 45, 9, 2.6), (15, 20, 53, 8, 2.5)]
BAY_WIDE = [(-20, -15, 37.6, 2, 3.6)]
# fixtures of the house. A point is given in front of a wall; build() moves it onto the wall and turns it round
CALL_POINTS = [('F', 11.0, -11.2), ('G', -6.5, 20.6), ('G', -30.4, -3.4), ('G', 30.4, 1.6), ('G', 30.3, -24.6), ('G', -19.5, -26.4), ('F', 33.4, 14.6), ('F', 27.4, 12.6), ('F', -30.4, 10.2), ('F', 30.4, -26.4), ('F', -12.6, -27.6), ('F', 8.6, -39.6), ('B', -30.4, 1.4), ('B', 30.4, 1.4), ('B', 35.7, -3.5), ('B', 77.4, -12.1), ('B', 5.0, 23.4), ('B', -11.6, -24.6), ('G', 80.4, -13.0), ('G', 31.6, 1.6), ('G', 32.0, -19.6), ('C', 13.4, -.95), ('B', 10.6, -10.4), ('B', 30.4, 20.0), ('B', 49.6, 19.5), ('G', 74.4, 3.4), ('B', -30.4, 6.6)]
HOSE_REELS = [('G', -30.4, 6.0), ('G', 16.0, 11.4), ('G', 30.4, -8.0), ('G', -8.0, -26.4), ('G', 24.0, -26.4), ('F', -30.4, -8.0), ('F', 13.0, 11.4), ('F', 30.4, 9.0), ('F', -9.0, -26.4), ('F', 17.6, -26.4), ('F', -30.4, -38.4), ('F', 8.4, -36.4), ('B', -12.0, 1.4), ('B', 11.6, -1.4), ('B', -26.0, -26.4), ('B', 9.0, 11.6), ('B', 37.6, -4.6), ('B', 80.4, 0.0), ('G', 46.0, 3.4), ('G', 74.4, -3.4), ('G', 54.0, -18.4), ('B', 11.6, 12.0), ('B', -30.4, 12.0), ('B', -30.4, -12.0), ('B', 4.4, -24.5), ('F', -30.4, 14.4), ('F', 31.0, 12.5), ('G', -16.2, 11.4)]
EXTINGUISHERS = [('G', 11.0, -11.2), ('G', 8.4, 12.5), ('G', -13.6, -26.4), ('G', 9.6, -26.4), ('G', 29.6, -26.4), ('G', 13.2, -27.6), ('G', 8.4, -27.6), ('G', -23.4, -25.2), ('F', -24.0, -26.4), ('F', 4.0, -26.4), ('F', 28.4, -26.4), ('F', -12.6, -28.9), ('F', -30.4, -41.6), ('F', -5.6, -38.4), ('F', 8.4, -40.4), ('F', 3.2, -27.6), ('F', 26.0, 15.6), ('F', 10.8, 15.5), ('B', -18.0, -26.4), ('B', 3.6, -26.4), ('B', -6.0, -28.0), ('B', -.4, -28.0), ('B', 4.4, 23.4), ('B', 29.6, 1.4), ('B', 31.5, -1.5), ('B', 37.6, 5.0), ('B', 37.6, -13.0), ('B', 80.4, -8.0), ('B', 80.4, 12.0), ('B', 56.0, 19.4), ('B', 60.0, -19.4),
                 ('G', 31.6, -3.2), ('G', 52.6, -6.6), ('G', 61.6, 3.4), ('G', 80.4, 3.0), ('G', 48.0, -18.4), ('G', 70.0, -18.4), ('G', 31.6, -21.0), ('G', 31.6, -6.4), ('G', 64.4, -5.6), ('G', 65.6, -5.4), ('G', 43.6, -4.8), ('C', 13.4, .95), ('C', 15.0, -7.4), ('C', .95, -10.4), ('G', -30.4, 14.0)]
EVAC_PLANS = [('G', -5.4, 12.5), ('G', -30.4, -2.6), ('G', 10.4, 11.4), ('G', 30.4, -3.6), ('G', 14.9, -26.4), ('F', -30.4, 5.5), ('F', 7.6, 12.6), ('F', 8.0, 11.4), ('F', 30.4, -2.0), ('F', -10.6, -26.4), ('F', -12.4, -28.4), ('B', -30.4, -1.4), ('B', 10.6, -8.6), ('B', 36.4, 3.0), ('B', -12.4, -24.6), ('G', 31.6, -1.6)]
SIGN_POINTS = {'G': [(-28, 0), (-26, -9), (-12.5, -9.6), (12.5, -9.6), (26, -9), (-26, 9), (-10, 9.6), (10, 9.6), (26, 9), (28, 0), (0, 9.5), (0, 17), (-14, -25.5), (0, -25.5), (12, -25.5), (24, -25.5), (40, 0), (52, 0), (64, 0), (44, -17.5), (56, -17.5), (68, -17.5), (32.5, -22.5), (78.5, 6)],
               'F': [(-26, -9), (-12, -9), (12, -9), (26, -9), (-26, 9), (-12, 9), (28, 0), (-28, 0), (-17, 18), (-20, -25.5), (-6, -25.5), (8, -25.5), (22, -25.5), (15, 13.5), (22, 13.5), (-20, -40), (-13, -40), (-13, -32), (-4, -40), (6, -40), (-13, -47)],
               'B': [(-26, 0), (-16, 0), (-9, -4), (-9, 4), (9, -4), (9, 2.5), (0, -9), (0, 9), (14, 0), (-24, -25.5), (-14, -25.5), (-2, -25.5), (6, -25.5), (29.5, 0), (34, 0), (-21, -13), (-21, 13), (21, -10), (21, 13), (0, 17), (41, 0), (52, 0), (64, 0), (41, 11), (57, 11), (73, 11), (41, -11), (57, -12.6), (73, -11), (74, 0)], 'C': [(0, -20), (0, -34), (-14, -40), (10.7, 3)]}
EXITS = ['d_main', 'd_exit']
NOT_ESCAPE = ['d_lift_g', 'd_lift_f', 'd_lift_b', 'd_lift_b_e', 'd_lift_m', 'd_dock', 'd_closet_14', 'd_chapel_n', 'd_boil_lob', 'd_toys', 'd_volt', 'd_arcade', 'd_cin_rear', 'd_bell_toys', 'd_toys_volt', 'd_play_arcade', 'd_cinema_play']      # no arrow may count on these: shut at night, or a staff door between two shops
DAY_SIGN = ['d_toys', 'd_volt', 'd_arcade']      # a shop front has its sign all the same; the grille below it is down at night
# cameras: id: (storey, x, height, z, aims at (anchor or x,y,z), console switch, state). 1 to 14 are today's; the numbers in CameraTable.cs stay valid
CAMERAS = {
 'cam_1': ('G', 6.3, 3.5, 23.2, 'main_doors', 'WEST', 'live'), 'cam_2': ('G', -24.7, 3.4, -18.8, 'panel_bellamys', 'WEST', 'live'), 'cam_3': ('G', -12.4, 3.9, 10.9, 'atrium_center', 'WEST', 'live'), 'cam_4': ('F', -2.6, 2.6, 12.6, 'security_desk', 'UPPER', 'live'), 'cam_5': ('G', 12, 3.6, -13, 'volt_tvwall', 'EAST', 'live'), 'cam_6': ('F', 6.5, 2.6, 12.7, 'security_monitors', 'UPPER', 'live'), 'cam_7': ('G', 9.6, 3.6, -13, 'toys_center', 'EAST', 'live'),
 'cam_8': ('F', 12.6, 3.8, -11, 'gallery_n', 'UPPER', 'live'), 'cam_9': ('F', 12, 3.6, -13, 'arcade_center', 'UPPER', 'live'), 'cam_10': ('F', -4, 3.4, 13, 'food_center', 'UPPER', 'live'), 'cam_11': ('F', 27.4, 2.9, 14.4, 'exit_corridor_mid', 'UPPER', 'live'), 'cam_12': ('B', -11.8, 3.4, -1.5, 'svc_west_mid', 'BELOW', 'live'), 'cam_13': ('B', 11.7, 3.6, -3.2, 'generator_main', 'BELOW', 'live'), 'cam_14': ('B', 7.5, 3.5, -6.4, 'svc_e', 'BELOW', 'live'),
 'cam_15': ('G', -18.6, 2.9, -24.4, 'svc_g_mid', 'WEST', 'live'), 'cam_16': ('F', 30.6, 2.9, -24.4, 'svc_f_mid', 'UPPER', 'live'), 'cam_17': ('F', -12.3, 3.6, -27.5, 'home_cross', 'UPPER', 'live'), 'cam_18': ('F', 8.5, 3.6, -40.6, 'home_aisle_w', 'UPPER', 'live'), 'cam_19': ('B', -10.5, 3.6, 11.6, 'dock_door', 'BELOW', 'live'), 'cam_20': ('B', -10.4, 3.2, -24.5, 'backstage_w', 'BELOW', 'turned to the wall, politely'),
 'cam_21': ('G', 74.5, 3.6, 3.5, 'ew_site', 'EAST', 'dead since 2019: grey picture, clock still runs'), 'cam_22': ('B', 37.5, 3.4, -4.6, 'park_mid', 'BELOW', 'entered as dead in 2019; there is a picture all the same, somebody has mended it'), 'cam_23': ('B', 80.5, 3.4, 14.0, 'park_mid', 'BELOW', 'dead since 2019'), 'cam_24': ('G', 30.6, 3.6, 10.6, 'corridor_g_e', 'EAST', 'live'), 'cam_25': ('B', -11.6, 3.4, -5.6, 'storage_center', 'BELOW', 'live'),
}
SPEAKER_GRID = {'concourse_g': 11, 'concourse_f': 11, 'entrance': 7, 'food_court': 9, 'bellamys': 11, 'toy_kingdom': 11, 'volthouse': 11, 'cinema_foyer': 11, 'playhouse': 11, 'restrooms': 9, 'wc_f': 9, 'coffee': 8, 'home_floor': 12, 'home_beds': 11, 'exit_corridor': 11, 'svc_g_n': 16, 'svc_f_n': 16, 'svc_west': 18, 'ew_street': 14, 'car_park': 18, 'staff_room': 9, 'loading': 14}
DRAINS = [('G', 9.6, 16.4, 'floor'), ('G', 12.3, 16.0, 'floor'), ('G', 15.0, 17.6, 'floor'), ('G', 16.0, 13.4, 'mop sink'), ('F', 9.6, 20.2, 'floor'), ('F', 12.4, 20.6, 'floor'), ('F', 8.4, 16.2, 'floor'), ('F', -28.0, 23.2, 'kitchen channel'), ('F', -17.0, 23.3, 'kitchen channel'), ('F', -8.8, -48.8, 'show only, not connected'),
          ('B', 0, 22.9, 'dock channel, 9 m'), ('B', 21, 13, 'boiler pit'), ('B', 21, -13, 'oil separator'), ('B', -21.4, -31.2, 'washers'), ('B', 41, 0, 'channel'), ('B', 57, 10.6, 'channel'), ('B', 57, -10.6, 'channel'), ('B', 73, 10.6, 'channel'), ('B', 73, -10.6, 'channel'), ('G', 54.6, 11.9, 'fountain'), ('G', 36.6, -13.2, 'backwash'), ('G', 63.0, -13.4, 'kennel'), ('R', -12, 13, 'roof outlet'), ('R', 32, 13, 'roof outlet'), ('R', 32, -10, 'roof outlet'), ('R', -12, -10, 'roof outlet')]
# lamps that notice somebody, and buttons that pay for a while of light
SWITCHES = [dict(id='btn_svc_g', kind='button', seconds=40, room='svc_g_n', at=[('G', -18.4, -24.6), ('G', -4.6, -24.6), ('G', 14.8, -26.4), ('G', 30.4, -24.4)]), dict(id='btn_svc_f', kind='button', seconds=40, room='svc_f_n', at=[('F', -25.4, -24.6), ('F', -12.8, -24.6), ('F', 6.2, -26.4), ('F', 30.4, -25.6)]), dict(id='btn_ew_rear', kind='button', seconds=40, room='ew_rear', at=[('G', 33.7, -16.6), ('G', 58.8, -16.6), ('G', 77.0, -16.6)]),
            dict(id='btn_svc_b_n', kind='button', seconds=40, room='svc_b_n', at=[('B', -28.4, -24.6), ('B', -12.0, -26.4), ('B', 10.4, -26.4)]), dict(id='timer_svc_west', kind='timer', seconds=6, room='svc_west', at=[('B', -29.4, 1.4)]), dict(id='sensor_wc_g', kind='motion', seconds=20, room='restrooms', at=[]), dict(id='sensor_wc_f', kind='motion', seconds=20, room='wc_f', at=[]), dict(id='sensor_park', kind='motion', seconds=12, room='car_park', at=[], per='bay group')]
# ==================================================================== THINGS THE NIGHT NEEDS
# id: (storey, x, z, height, type, beat, where; prop = id of the thing that already stands there)
ITEMS = {
 'backpack': ('G', -20.1, 17.6, 0, 'backpack', 'c2.21', 'at the camp (sofa of the coffee corner; other camps: see `camps`)'), 'winding_handle': ('G', 4.95, 9.05, 1.1, 'winding_handle', 'c2.04', 'hook at the back of the information desk'), 'gary_torch': ('G', 6.95, 9.05, .8, 'flashlight', 'c2.04', 'charging cradle, circuit A'), 'walkie': ('G', 6.45, 9.05, .8, 'walkie', 'c2.04', 'on, in its cradle'), 'walt_map': ('G', 5.6, 9.05, .8, 'walt_map', 'c2.04', 'under the glass of the desk'),
 'little_echo': ('G', 6.85, -15, 1.0, 'echo_doll', 'c2.04', 'the one doll on bare shelves'), 'windup_mouse': ('G', -6.95, -15.7, .96, 'windup_mouse', 'c4.03', 'counter of Toy Kingdom'), 'fuse_card': ('F', 30.62, -21.9, 1.5, 'fuse_card', 'c2.07', 'inside the panel door'), 'coin_tin': ('F', 30.6, -14.0, 1.5, 'coin_tin', 'c2.07', 'on the change machine'), 'chalk': ('B', -12.4, -6.9, .9, 'chalk', 'c3.02', 'on a string at the store bench'), 'stock_list': ('B', -12.4, -6.1, .9, 'note_4', 'c3.02', 'bench'),
 'fuel_can': ('B', 4.1, 23.3, 0, 'fuel_can', 'c3.21', 'beside the chain hoist'), 'mannequin_hand': ('B', -8.3, 20.1, .2, 'porcelain_hand', 'c3.21', 'in the straw'), 'consignment_note': ('B', 1.95, 24.9, 1.5, 'clipboard', 'c3.21', 'on the first crate'), 'repair_kit': ('G', 36.75, -10.75, .75, 'repair_kit', 'c4.23', 'mending basket'), 'car_key': ('G', 37.45, -10.6, .75, 'car_key', 'c4.23', 'under the lamp, tag SAYER'), 'appointment_book': ('G', 38.7, -6.6, .98, 'appointment_book', 'c4.23', 'reception'), 'crackers': ('G', 50.05, 10.35, .75, 'crackers', 'c4.23', 'the eighth plate'),
 'fuse_down': ('F', 2.5, 19.3, .6, 'fuse', 'c4.05', 'under the console: their DOWN button'), 'gauze': ('G', 16.1, 15.35, .85, 'gauze', 'c2.22', 'beside his bag, from the first aid box'),
}
CAMPS = {'sofa': ('camp_sofa', -18.7, 16.6, 'the default'), 'ballpit': ('camp_pit', 3.4, -16.4, 'edge of the pit'), 'cinema': ('camp_row', -26.8, -20.0, 'front row')}      # anchor beside it, middle of the sleeping place
# doors shut at the start of the night; each beat says what it changes. Shutters with a gap are open for somebody who crouches
SHUT_AT_NIGHT = ['d_main', 'd_exit', 'd_toys', 'd_volt', 'd_arcade', 'd_dock', 'd_cin_rear', 'd_chapel_n', 'd_lift_g', 'd_lift_f', 'd_lift_b', 'd_lift_b_e', 'd_lift_m']
SHUT_BY_DAY = ['d_exit', 'd_dock', 'd_chapel_n', 'd_lift_b_e', 'd_lift_m', 'd_ew_site', 'd_link_a', 'd_link_b',
 # staff doors: while there is staff nobody gets through one, and none of them invites him to try (no handle, no prompt). The last one out leaves them on the latch: SHUT_AT_NIGHT takes the place of this list at closing time
 'd_bell_rear', 'd_toys_rear', 'd_volt_rear', 'd_bell_toys', 'd_toys_volt', 'd_home_rear', 'd_wc_a', 'd_stairs_b', 'd_security', 'd_play_arcade', 'd_cinema_play', 'd_cin_rear', 'd_play_rear', 'd_arc_rear', 'd_home_f', 'd_homestock_f', 'd_home_stock2']
# beats: (id, title, clock, minutes, place (storey, x, z) or None, tension, kind, [near hide, good hide], [items], {open, close, hunt: rooms, chase: way points})
STEPS = [
 ('c0.01', 'cold_open', '14 Jun 1996', 1.0, None, 5, 'still', [], [], {}), ('c0.02', 'refresh', '16:10', 2.0, None, 1, 'look', [], [], {}), ('c0.03', 'go_live', '16:25', 2.5, None, 2, 'hands', [], [], {}),
 ('c1.01', 'intro_takes', '17:40', 2.5, ('G', 0, 4.5), 1, 'talk', [], [], {}), ('c1.02', 'mascot_selfie', '18:00', 2.5, ('G', -5.5, 0), 2, 'look', [], [], {}), ('c1.21', 'ready_or_not', '18:30', 2.0, ('G', -16.9, -16), 2, 'hide', ['hide_rack_1', 'hide_fitting_1'], [], {}),
 ('c1.03-06', 'two bits of four', '19:00', 4.5, ('F', -17, 17), 1, 'play', [], [], {}), ('c1.07', 'dinners_ready', '20:25', 2.0, ('G', 0, 22.6), 3, 'talk', [], [], {}), ('c1.08', 'closing_time', '20:50', 3.0, ('G', -22, 2.9), 4, 'hide', ['hide_coffee_sofa', 'hide_photo_booth'], [], {}),
 ('c1.09', 'mall_is_yours', '21:45', 3.5, ('F', 3, -16.6), 1, 'play', ['hide_ballpit', 'hide_slide'], [], dict(close=SHUT_AT_NIGHT)), ('c1.10', 'scooter_run', '22:40', 1.5, ('F', -3, -8.8), 1, 'fast', [], [], {}), ('c1.11', 'whos_filming', '23:20', 2.5, ('G', -26.5, -11), 4, 'look', ['hide_rack_2', 'hide_photo_booth'], [], {}), ('c1.12', 'eighty_four_percent', '23:41', 1.5, ('G', 0, 4.5), 7, 'still', [], [], {}),
 ('c2.01', 'first_person', '23:42', 2.0, ('G', 0, 4.5), 6, 'breathe', ['hide_info', 'hide_cart_g'], [], {}), ('c2.21', 'get_your_bag', '23:45', 1.5, ('G', -20.5, 16.4), 5, 'walk', ['hide_coffee_sofa', 'hide_photo_booth'], ['backpack'], {}), ('c2.02', 'exit_wont_open', '23:50', 2.5, ('F', 32.8, 17), 6, 'fast', ['hide_locker_sec', 'hide_wc_f'], [], {}), ('c2.03', 'the_closet_voicemail', '23:55', 2.0, ('F', 18, 13.2), 3, 'listen', ['hide_locker_sec', 'hide_wc_f'], [], {}),
 ('c2.04', 'good_luck_doll', '00:00', 3.5, ('G', 5.6, -15), 4, 'search', ['hide_train_table', 'hide_toy_tent'], ['winding_handle', 'gary_torch', 'walkie', 'walt_map', 'little_echo'], dict(open=['d_toys'])),
 ('c2.05', 'bellamys_three_wires', '00:07', 4.5, ('G', -30.2, -21), 7, 'hands', ['hide_rack_2', 'hide_fitting_1'], [], dict(hunt=['bellamys', 'fitting'])), ('c2.06', 'under_the_lamp', '00:15', 2.5, ('G', 9, 0), 8, 'look', ['hide_cart_g', 'hide_info'], [], {}), ('c2.22', 'the_light_comes_on', '00:19', 2.5, ('G', 15.4, 17.3), 6, 'hide', ['hide_wc_dryer', 'hide_stall_w'], ['gauze'], {}),
 ('c2.07', 'arcade_noise', '00:24', 4.0, ('F', 30.0, -22.5), 8, 'hands', ['hide_air_hockey', 'hide_sim'], ['fuse_card', 'coin_tin'], dict(open=['d_arcade'], hunt=['arcade', 'playhouse'], chase=[('F', 29.8, -21.4), ('F', 21, -17), ('F', 21, -10.5), ('F', 13, 0)])), ('c2.23', 'look_what_i_did', '00:29', 1.0, ('F', 13, 0), 2, 'talk', ['hide_ball_wall', 'hide_race_pods'], [], {}),
 ('c2.08', 'corner_of_your_eye', '00:31', 1.5, ('F', 1, -10.5), 7, 'walk', ['hide_ball_wall', 'hide_slide'], [], {}), ('c2.09', 'nothing_happens', '00:35', 4.0, ('F', -10.6, -20.4), 6, 'still', ['hide_row_mid', 'hide_row_back'], [], {}),
 ('c2.10', 'music_is_on', '00:44', 2.5, ('G', -29.8, -5), 8, 'walk', ['hide_rack_2', 'hide_photo_booth'], [], dict(chase=[('F', -13.8, -20), ('F', -14, -14), ('F', -20, -10), ('F', -28, 0), ('F', -29.8, 8.5), ('F', -32.3, 8.4)])), ('c3.01', 'light_is_looking', '00:50', 2.5, ('B', -20, 0), 6, 'look', ['hide_store_wrap', 'hide_archive'], [], {}),
 ('c3.02', 'sixty_one', '00:56', 4.5, ('B', -21, -13), 7, 'think', ['hide_store_aisle', 'hide_store_cage'], ['chalk', 'stock_list'], dict(hunt=['mannequin_storage'])), ('c3.03', 'tape_opening_day', '01:04', 3.5, ('B', 9.2, -12.6), 2, 'play', ['hide_control', 'hide_risers'], [], {}),
 ('c3.21', 'the_dock', '01:12', 3.5, ('B', 1.8, 22.4), 7, 'hands', ['hide_loading', 'hide_dock_cage'], ['fuel_can', 'mannequin_hand', 'consignment_note'], dict(open=['d_dock'])), ('c3.04', 'tape_hour_nine', '01:20', 2.5, ('B', -14, 20.4), 5, 'look', ['hide_archive_shelf', 'hide_archive'], [], {}), ('c3.05', 'chapel', '01:28', 2.5, ('B', 0, 1), 1, 'still', [], [], {}),
 ('c3.06', 'someone_on_the_glass', '01:33', 1.0, ('B', 9, 0), 7, 'walk', ['hide_gen_drums', 'hide_gen_grate'], [], {}), ('c3.07', 'generator', '01:38', 3.5, ('B', 21, -12.6), 8, 'hands', ['hide_gen_block', 'hide_gen_grate'], [], dict(hunt=['generator'])), ('c3.08', 'lights_on', '01:47', 1.5, ('B', 21, -12.6), 6, 'look', ['hide_gen_block', 'hide_gen_grate'], [], dict(open=['d_lift_g', 'd_lift_f', 'd_lift_b', 'd_lift_b_e', 'd_lift_m'])),
 ('c3.09', 'nells_window', '01:50', 3.0, ('B', 0, -20.6), 9, 'still', ['hide_studio_flat', 'hide_studio'], [], dict(hunt=['studio_1996'])), ('c3.10', 'tape_the_line', '01:56', 2.5, ('B', 9.2, -12.6), 6, 'listen', ['hide_control', 'hide_risers'], [], {}), ('c3.11', 'going_up', '02:02', .5, ('B', 15.8, 0), 3, 'still', ['hide_gen_drums', 'hide_gen_grate'], [], {}),
 ('c4.01', 'night_lock', '02:04', 2.0, ('G', -3.0, 22.9), 6, 'hands', ['hide_info', 'hide_photo_booth'], [], {}), ('c4.02', 'tv_wall', '02:08', 3.0, ('G', 21, -21.6), 7, 'think', ['hide_volt_island', 'hide_volt_carton'], [], dict(open=['d_volt'], hunt=['volthouse'])), ('c4.03', 'toy_alarm', '02:14', 1.0, ('G', 1, -18), 7, 'walk', ['hide_train_table', 'hide_castle'], ['windup_mouse'], dict(hunt=['toy_kingdom'])),
 ('c4.04', 'security_office', '02:18', 2.5, ('F', 1, 17), 3, 'talk', ['hide_locker_sec', 'hide_wc_f'], [], {}), ('c4.05', 'four_feeds', '02:24', 2.0, ('F', 1, 17), 6, 'think', ['hide_locker_sec', 'hide_wc_f'], ['fuse_down'], dict(open=['d_cin_rear'])),
 ('c4.06', 'walk_it_from_memory', '02:29', 2.5, ('F', -13.4, -22.6), 7, 'walk', ['hide_row_mid', 'hide_row_back'], [], dict(hunt=['cinema'], chase=[('F', -14, 0), ('F', -17, -10), ('F', -14, -14), ('F', -13.6, -20), ('F', -14, -23), ('F', -14, -25.4), ('F', -13, -28.4)])),
 ('c4.21', 'good_night', '02:33', 4.5, ('F', -16.8, -36), 8, 'hide', ['hide_bed_14', 'hide_closet_14'], [], dict(hunt=['home_floor', 'home_beds'])), ('c4.07', 'help_arrives', '02:40', 3.5, ('G', -14.5, -14.6), 9, 'still', ['hide_rack_1', 'hide_bell_cupboard'], [], {}), ('c4.08', 'credits', '02:50', 2.0, ('G', 21, -17), 4, 'fast', ['hide_volt_island', 'hide_volt_carton'], [], {}), ('c4.22', 'eight_plates', '02:53', 1.5, ('G', 21, -20), 2, 'listen', ['hide_volt_island', 'hide_volt_carton'], [], {}),
 ('c4.23', 'he_lives_here', '02:55', 4.5, ('G', 37, -9.8), 7, 'hide', ['hide_salon_dryer', 'hide_salon_back'], ['repair_kit', 'car_key', 'appointment_book', 'crackers'], dict(hunt=['ew_street', 'ew_court', 'ew_salon', 'ew_portrait', 'ew_pets', 'ew_travel'])),
 ('c4.24', 'level_p', '03:02', 3.0, ('B', 62, 10.6), 8, 'walk', ['hide_under_car', 'hide_boot'], [], dict(hunt=['car_park'], chase=[('B', 62, 10.6), ('B', 41, 10.6), ('B', 40.6, 0), ('B', 34, 0), ('B', 21.4, 0)])), ('c4.25', 'above', '03:07', 2.5, ('C', 0, -10), 4, 'look', [], [], dict(open=['ladder_exit', 'ladder_home'])),
 ('c4.09', 'crackers', '03:12', 3.5, ('R', 10.6, 6), 1, 'breathe', [], [], {}), ('c4.10', 'unique_viewers', '03:12', 4.0, ('R', 14, 8), 5, 'listen', [], [], {}), ('c5.21', 'last_round', '04:40', 1.5, ('G', 0, 4.5), 6, 'walk', ['hide_info', 'hide_photo_booth'], ['winding_handle'], dict(lower=['d_toys', 'd_volt', 'd_arcade'])), ('c5.01', 'the_crank', '04:43', 1.5, ('G', 0, 22.6), 8, 'hands', ['hide_info', 'hide_photo_booth'], [], {}),
 ('c5.02', 'the_loop', '04:45', 3.0, ('F', 0, 8.5), 10, 'fast', ['hide_locker_sec', 'hide_photo_booth'], [], dict(hunt=['concourse_g', 'concourse_f'], chase=[('G', 0, 22.6), ('G', 0, 14), ('G', -.6, 6), ('G', -.6, -5.2), 'esc_up', ('F', 12.6, -5.2), ('F', 13, 0), ('F', 12.6, 8.4), ('F', 0, 8.5), ('F', -8.3, 12.6), ('F', -8.3, 16.6), ('F', -17, 16.7), ('F', -25, 16.6), ('F', -25, 12.6), ('F', -29.8, 8.5), ('F', -32.3, 8.4), 'stairs_gf', ('G', -32.3, -5), ('G', -29.6, -5), ('G', -20, -9.4), ('G', -12, -1), ('G', -6, 4.4), ('G', 0, 3.4)])),
 ('c5.03', 'the_glass', '04:48', 1.0, ('G', 0, 3.4), 9, 'fall', [], [], {}), ('c5.04', 'quiet', '04:50', 2.0, ('B', 0, 1), 2, 'breathe', [], [], dict(open=['d_chapel_n'])), ('c5.05', 'eight_plinths', '04:56', 3.5, ('B', 3.6, -20.4), 9, 'still', ['hide_studio_flat', 'hide_risers'], [], {}), ('c5.06', 'his_hand', '05:01', .5, ('B', 0, -20), 7, 'choose', [], [], {}), ('c5.07', 'the_door', '05:04', 2.0, ('G', 0, 22.6), 6, 'hands', [], ['winding_handle'], dict(open=['d_main'])),
 ('ending', '(09) and epilogue', 'dawn', 5.0, None, 3, 'look', [], [], {}),
]
# ==================================================================== THE WAY THROUGH EACH BEAT
# beat: (main way, side ways, what is new, what the player decides). A stop is (place, seconds of hands or scene, what for[, 'open']): 'open' marks the stop that opens what the beat opens;
# 'cut' means he wakes there and has not walked. Places are anchors, hiding places or things of this file. Order and places are those of 02 ("Where") and 14 (section 6); tools/world/walk_night.py walks them.
ROUTE = {
 'c1.01': ([('spawn_main', 10, 'first look'), ('atrium_center', 100, 'three takes')], ['main_doors'], 'filming', 'which take is posted'),
 'c1.02': ([('peeky_selfie', 95, 'the hug, the photo')], ['bench_w'], '', 'wave, hug or fist bump'),
 'c1.21': ([('bellamys_center', 15, 'the boy explains'), ('hide_rack_1', 35, 'hide, be found'), ('bellamys_counter', 40, 'look for him')], ['home_14', 'home_stairs_foot'], 'hiding: shoes, hangers, breath', 'tell his mother where he is, or say nothing'),
 'c1.03-06': ([('food_counter', 75, 'eat to a rhythm'), ('food_table', 25, 'the count'), ('arcade_door', 5, 'noise'), ('arcade_cabinet', 85, 'reset a breaker, one round')], ['cinema_popcorn', 'pedestal_8', 'atrium_glass'], 'breath to a rhythm; a breaker', 'which two of four'),
 'c1.07': ([('main_doors', 70, 'Mom calls; the doors simply work')], ['wc_lobby'], '', 'go home, or look for a place to hide'),
 'c1.08': ([('photo_booth_inside', 150, 'Gary closes the mall')], ['coffee_counter'], 'hiding from somebody', 'stay, or step out to him'),
 'c1.09': ([('info_desk', 10, 'the microphone'), ('atrium_glass', 20, 'sock slide'), ('camp_sofa', 20, 'where to sleep'), ('cinema_popcorn', 20, 'warm popcorn'), ('play_ballpit', 40, 'the ball pit')], ['arcade_door', 'home_14'], 'the whole building', 'where to sleep'),
 'c1.10': ([('scooter_start', 75, 'two laps: gallery, food court, gallery')], ['food_center'], 'the lap', ''),
 'c1.11': ([('bellamys_window_l', 95, 'one more shot; the picture moves')], ['bellamys_window_r'], '', ''),
 'c1.12': ([('atrium_center', 60, 'the lights go out towards him')], [], '', ''),
 'c2.01': ([('atrium_center', 90, 'phone, lamp, breath')], ['info_desk'], 'torch, first person, breathing', ''),
 'c2.21': ([('camp_sofa', 20, 'the bed is turned down; the bag'), ('shutter_panel', 30, 'steel, UP is dead, 140 turns')], ['main_doors', 'info_hook'], '', 'doors or bag first; wind now or not'),
 'c2.02': ([('esc_top', 0, 'the stopped escalator'), ('exit_corridor_start', 5, 'the green sign'), ('exit_door', 70, 'the bar, the chain, the note')], ['wc_f_lobby', 'first_aid_bed'], 'the way to the only other door', ''),
 'c2.03': ([('exit_corridor_mid', 85, 'voicemail 1 and 2')], ['wc_f_lobby'], "don't look at it: it gets bored", 'sit and listen, or walk on'),
 'c2.04': ([('info_hook', 45, 'handle, torch, walkie-talkie, map'), ('toys_door', 45, 'wind the grille up', 'open'), ('toys_echo_shelf', 40, 'the doll')], ['svc_g_mid', 'toys_stock_center'], 'winding handle, torch, walkie-talkie, map', 'take the doll along or not'),
 'c2.05': ([('bellamys_door', 10, 'duck under the grille'), ('panel_bellamys', 110, 'three wires, three holds'), ('bellamys_center', 20, 'past what copies him')], ['fitting_2', 'home_stairs_foot', 'svc_g_west'], 'wires; mannequins freeze when seen', 'which of three ways out'),
 'c2.06': ([('corridor_g_e', 70, 'look, look away, walk past')], ['svc_g_mid'], 'looking can be wrong', 'how near he may come'),
 'c2.22': ([('wc_w_basin', 45, 'water, his face'), ('wc_w_stall', 70, 'the lamp goes out, and comes on')], ['janitor_sink'], 'lamps that notice movement', 'sit still, or walk out'),
 'c2.07': ([('play_door', 5, 'on hands and knees'), ('play_tunnel', 10, 'tunnels'), ('play_ballpit', 10, 'over the balls'), ('arcade_center', 20, 'eight cabinets scream'), ('panel_arcade', 90, 'main breaker', 'open')], ['play_stage', 'svc_f_east'], 'noise; six fuses, coins', 'which light stays on'),
 'c2.23': ([('gallery_rail', 25, 'two lit pieces of a dark mall'), ('bench_charge', 10, 'the phone charges')], ['food_center'], 'the map in his head', ''),
 'c2.08': ([('play_door', 30, 'two rules at once'), ('cinema_box', 5, 'inside')], ['svc_f_mid', 'food_center'], 'both gaze rules together', ''),
 'c2.09': ([('panel_cinema', 35, 'thread the film, start the reel'), ('cinema_seat', 145, 'nothing happens')], ['cinema_screen'], '', 'where to sit'),
 'c2.10': ([('gallery_w', 25, 'everything comes on, and goes'), ('stairs_f_door', 5, 'behind his back'), ('stairs_b_door', 20, 'down')], ['food_counter'], 'do not run', 'which way down'),
 'c3.01': ([('svc_west_mid', 70, 'the bulb on six seconds'), ('storage_door', 5, 'the store')], ['archive_lockers'], 'standing still needs light', ''),
 'c3.02': ([('storage_center', 100, 'two cords, four rows'), ('storage_bench', 35, 'stock list, chalk'), ('storage_back', 30, 'the odd one')], ['workshop_center', 'costume_center'], 'counting, chalk', 'count them, or run straight across'),
 'c3.03': ([('studio_center', 15, 'seven plinths'), ('tv_cart_studio', 135, 'a fuse, tape 1')], ['studio_dressing'], '', ''),
 'c3.21': ([('generator_door', 10, 'the gauge reads E'), ('loading_center', 10, 'the bay'), ('dock_hoist', 45, 'a chain, and what stands behind the door', 'open'), ('trailer_mid', 30, 'eight crates'), ('dock_can', 5, 'the can')], ['boiler_center', 'loading_crates'], 'hauling; mannequin hand', 'open the big door, or not'),
 'c3.04': ([('tv_cart_archive', 120, 'tracking, tape 2')], ['archive_lockers', 'archive_office'], '', ''),
 'c3.05': ([('chapel_center', 100, 'sit a minute')], ['chapel_candles'], 'a room where nothing happens', 'sit, or keep moving'),
 'c3.06': ([('generator_door', 40, 'in step with somebody overhead; hands full')], ['boiler_door'], 'both hands full', 'the short way under the glass, or the dark ring'),
 'c3.07': ([('generator_fuel', 35, 'pour'), ('generator_valve', 35, 'pressure'), ('starter_wedge', 45, 'starter, six seconds')], ['generator_panel'], '', 'hold the starter, or wedge it and turn round'),
 'c3.08': ([('generator_main', 55, 'how close they were', 'open')], ['generator_door'], '', 'stand No. 3 up again'),
 'c3.09': ([('studio_plinth_7', 130, 'plinth 7: he corrects the chin')], ['studio_dressing'], '', 'plinth or wardrobe'),
 'c3.10': ([('studio_control', 140, 'tape 6, thirty seconds of nothing')], ['costume_center'], '', 'wave, or press nothing'),
 'c3.11': ([('lift_b_door', 5, 'a blank button'), ('lift_g_door', 20, 'LOAD: 2')], ['stairs_b_door'], 'the lift', 'which button'),
 'c4.01': ([('shutter_panel', 70, 'up, and down again'), ('info_desk', 10, "Gary's note")], ['shutter_shaft'], '', ''),
 'c4.02': ([('esc_bottom', 5, 'four on the stairs'), ('volt_door', 5, 'under a moving grille', 'open'), ('volt_center', 20, 'vacuums, screens'), ('volt_tvwall', 75, 'SECURITY, MONITOR 1')], ['svc_g_east', 'corridor_g_w'], 'screens count as looking', ''),
 'c4.03': ([('toys_center', 30, 'a floor that claps'), ('toys_door', 3, 'the window behind him')], ['svc_g_mid'], 'the mouse', 'mouse, or run once'),
 'c4.04': ([('security_desk', 85, 'a warm chair, recordings'), ('security_locker', 10, 'the staff list')], ['food_counter'], '', ''),
 'c4.05': ([('console_fuse', 15, 'their DOWN button'), ('section_switches', 30, 'two of four'), ('security_monitors', 50, 'a white hand; a way by heart', 'open')], ['security_locker'], 'lamps against cameras', 'which two sections stay lit'),
 'c4.06': ([('gallery_w', 15, 'palm on the wall'), ('cinema_popcorn', 5, 'the hall is full'), ('cinema_rear', 80, 'on the beat of the film')], ['svc_f_east', 'svc_f_mid'], '', 'through sixty, or by the rear corridor'),
 'c4.21': ([('home_entry', 10, 'twenty lit rooms'), ('home_dining', 35, 'six at a table'), ('home_14', 80, 'somebody in his place'), ('home_landing', 15, 'the stairs')], ['home_stock_center', 'home_room_20'], 'he turns lamps off', 'the closet, or the long way'),
 'c4.07': ([('panel_bellamys', 15, 'circuit A'), ('bellamys_window_r', 110, 'help looks at a figure')], ['bellamys_counter'], '', 'call out, or hold still'),
 'c4.08': ([('shutter_panel', 70, 'UP holds; home; it is not home'), ('volt_tvwall', 15, 'the panel, taken apart', 'cut')], [], '', ''),
 'c4.22': ([('volt_center', 80, 'eight plates')], [], 'the walkie-talkie tells where he is', 'answer, or listen'),
 'c4.23': ([('ew_site', 5, 'a plain door'), ('ew_table', 30, 'a table for eight'), ('ew_portraits', 25, 'the same seven, every year'), ('ew_mirror', 25, 'his mirror'), ('salon_book', 20, 'the eighth line'), ('salon_lamp', 70, 'he comes home')], ['pets_center', 'travel_center'], 'his key, his thread', 'which sheet; what to take'),
 'c4.24': ([('park_stairs', 5, 'your own lamp'), ('park_wagon', 45, 'a washed car on flat tyres'), ('park_ramp', 10, 'the ramp is a wall'), ('park_vending', 15, 'crackers'), ('lift_b_e_door', 14, 'the lift comes from above')], ['park_booth', 'boiler_center'], 'your own lamp gives you away', 'headlights, mouse, or the dark'),
 'c4.25': ([('cat_chair_fountain', 25, 'a chair over the first take', 'open'), ('cat_chair_wc', 10, 'over the toilets'), ('cat_chair_camp', 15, 'over his own bed'), ('cat_chair_bell', 25, 'over the houses')], ['cat_ladder_home', 'cat_ladder_exit'], 'above', 'how long to look'),
 'c4.09': ([('roof_edge', 20, 'twelve metres on every side'), ('roof_seat', 125, 'crackers, the bag, a film')], [], 'the sky', ''),
 'c4.10': ([('roof_signal', 210, 'one bar; the text')], [], '', 'the text'),
 'c5.21': ([('camp_sofa', 15, 'the bag, packed'), ('info_hook', 10, 'the handle')], ['pose_doors', 'gallery_rail'], '', ''),
 'c5.01': ([('shutter_shaft', 75, 'forty-two turns')], ['main_doors'], '', ''),
 'c5.02': ([], [], 'everything, once', 'left or right at each landing; hide and stay'),
 'c5.03': ([('atrium_glass', 45, 'the glass')], [], '', ''),
 'c5.04': ([('chapel_center', 70, 'ears ringing', 'cut'), ('chapel_candles', 15, 'the flame leans', 'open')], [], '', ''),
 'c5.05': ([('studio_door', 10, 'applause'), ('studio_plinth_8', 145, 'the inspection')], ['studio_dressing'], '', 'cross, or step up; pull the fuse'),
 'c5.06': ([('studio_plinth_7', 20, 'a hand held out')], [], '', 'take it, or walk on'),
 'c5.07': ([('shutter_shaft', 75, 'ninety-eight turns', 'open')], [], '', 'look round, or not'),
}
# what is different about a room from this beat on (14, 2.1 "Three faces", 3.1, 3.2 and section 6): beat: {room: what}
CHANGES = {
 'c1.09': {'concourse_g': 'empty, half the lamps off', 'concourse_f': 'empty, half the lamps off', 'bellamys': "Gary's grille a metre up", 'toy_kingdom': 'grille down', 'volthouse': 'grille down', 'coffee': 'chairs up, his sleeping bag', 'cinema_foyer': 'cleaning cart in the doorway', 'food_court': 'chairs up', 'entrance': 'steel behind the glass', 'home_floor': 'lamps out', 'playhouse': 'his alone', 'arcade': 'grille down'},
 'c1.10': {'food_court': 'a cone he knocked over stands again'}, 'c1.11': {'bellamys': 'the seven look into the lens'}, 'c1.12': {'concourse_g': 'the lamps go out section by section'},
 'c2.21': {'coffee': 'the bed is turned down', 'entrance': 'UP is dead, a dial at 0'}, 'c2.02': {'exit_lobby': 'a chain on the outside'},
 'c2.05': {'bellamys': 'something copies him, and light', 'restrooms': 'the lamp works', 'wc_g_women': 'the lamp works', 'wc_g_men': 'the lamp works', 'concourse_g': 'a third of it lit'}, 'c2.06': {'concourse_g': 'somebody under a lamp'}, 'c2.22': {'wc_g_women': 'a folded towel'},
 'c2.07': {'arcade': 'eight cabinets, grille up'}, 'c2.23': {'concourse_g': 'the cone stands upright'}, 'c2.08': {'playhouse': 'he stands behind the glass', 'concourse_f': 'a figure on the walkway'}, 'c2.09': {'cinema': 'the reel runs'}, 'c2.10': {'concourse_f': 'all lights, then none', 'concourse_g': 'all lights, then none', 'food_court': 'a hand lamp in the dead hoist'},
 'c3.08': {'generator': 'light, twelve of them', 'studio_1996': 'lit, plinth 7 empty', 'mannequin_storage': 'small, lit, ordinary', 'svc_w': 'lit', 'svc_e': 'lit', 'svc_west': 'lit'},
 'c4.01': {'entrance': 'the shutter moves; somebody holds DOWN', 'concourse_g': 'four on the stopped stairs'}, 'c4.02': {'volthouse': 'every screen shows him'}, 'c4.03': {'toy_kingdom': 'a floor that claps; four in the window'}, 'c4.04': {'security': 'the chair is warm'},
 'c4.05': {'mannequin_storage': 'empty', 'concourse_f': 'black, but for two sections'}, 'c4.06': {'cinema': 'full'}, 'c4.21': {'home_floor': 'every bed is being made for the night', 'home_beds': 'the lamps go out, children first'}, 'c4.07': {'bellamys': 'he stands in the window; help looks at him'}, 'c4.08': {'volthouse': 'dead screens but one', 'entrance': 'the motor in pieces'},
 'c4.24': {'car_park': 'a bay lights up at the far end, then the next one'}, 'c4.25': {'home_floor': 'from above: every chair turned to the way he took'}, 'c5.21': {'cat_ring': 'the chair by the ladder is folded and leans on the rail', 'concourse_g': 'closed properly: cones straight', 'coffee': 'the bag is packed, the mouse wound', 'entrance': 'an empty plinth', 'concourse_f': 'closed properly', 'ew_street': 'a dust sheet over the site door, ironed'},
 'c5.02': {'concourse_g': 'the lights go out behind him', 'concourse_f': 'the lights go out behind him', 'svc_g_n': 'the light goes out behind him', 'svc_f_n': 'the light goes out behind him'}, 'c5.04': {'chapel': 'broken glass, still safe'}, 'c5.05': {'studio_1996': 'the audience has come'}, 'c5.07': {'entrance': 'the dial still says 42'},
}
# zones of finished art whose built-in furniture is no longer valid
REBUILD = ['restrooms']
LADDERS = {'ladder_exit': dict(folded=True, opens='from above, one pull', where='ceiling hatch over the exit corridor'), 'ladder_home': dict(folded=True, opens='from above, one pull', where='over the utility room (18) of Bellamy\'s Home'), 'ladder_roof': dict(folded=False, opens='hatch', where='lift motor room to roof')}
EXTERIOR = {  # nothing here can be entered; it explains what is seen through glass and why the building stands
 'forecourt': ('G', -12, 24, 12, 60, 'plaza, bus stop, lamp; level with the ground floor'), 'fire_stair': ('F', 34, 14.5, 40, 19.5, 'steel stair in wired glass, chained'), 'under_home': ('G', -31, -52, 9, -27, 'furniture collection yard on pillars, below Bellamy\'s Home'),
 'dock_tunnel': ('B', -8, 24, 8, 60, 'delivery tunnel under the forecourt, ramp to the road at its far end'), 'ramp_old': ('B', 42.5, 20, 48.5, 44, 'car ramp, filled and walled up'), 'site': ('G', 34, -40, 81, -19, 'building site behind the East Wing, fenced'),
}


# what one sees, hears or is told of a place without being in it: beat: {room: what}
GLIMPSES = {
 'c0.01': {'studio_1996': 'seven people holding still, in 1996'},
 'c1.01': {'generator': 'a hum in the floor between two takes', 'cat_ring': 'dust falls from a ceiling tile in take two', 'car_park': "a ticket machine at the entrance: DON'T LOSE YOUR TICKET!", 'ew_street': 'the hoarding: SEE YOU IN SPRING 2020!'},
 'c1.03-06': {'chapel': 'one candle under the glass floor', 'ew_street': 'a man carries boards through the plain door', 'svc_g_n': 'a rack rolls through a swinging door, laughter behind it'},
 'c2.04': {'cat_ring': 'two steps overhead'}, 'c2.10': {'generator': 'the hum below coughs and stops'}, 'c4.04': {'cat_ring': 'steps overhead again, unhurried, going away'},
 'c4.05': {'car_park': 'on a monitor that is entered as dead: one car, washed', 'home_floor': 'on a monitor: calm and lit', 'mannequin_storage': 'on a monitor: empty', 'ew_street': 'on a monitor: grey since 2019, only its clock runs'},
}
# what tells the player where he is, from the street and both galleries (13, 1 and 14, 2.1); y in metres above the ground floor
LANDMARKS = {'glass_roof': ('C', 0, 10.4, 0, 'the glass roof'), 'street_clock': ('G', -6.5, 4.8, 0, 'the clock'), 'starlite': ('F', -20, 8.8, -11.3, 'the STARLITE sign')}
# what happens on the way to a beat: beat: [(storey, x, z, what)], in walking order. No walk without event, view or thought is longer than 25 seconds (13, 6); tools/world/walk_night.py measures it
EVENTS = {
 'c1.03-06': [('G', -21, -12.3, 'the crowd comes the other way, bags on both arms'), ('F', -8, 13.5, 'chairs go up on the empty tables'), ('F', -21.5, -34.8, 'the rack that rolls through a swinging door')],
 'c1.07': [('F', 12, -5, 'the last families leave'), ('G', 0, 8, 'grilles start to rattle')],
 'c1.09': [('F', -29, 6, 'he whispers his plan, then notices he need not whisper')],
 'c1.11': [('F', 6, -7, 'cones, one of them upright again')],
 'c2.02': [('F', 10.6, -4.9, 'the stopped escalator')],
 'c2.04': [('F', 11, 3, 'two steps overhead, then none')],
 'c2.07': [('G', 5, 4, 'the lamp in the street is still on; nobody is under it')],
 'c4.24': [('G', 78, -4, 'seven coats on hooks, and an eighth hook')],
 'c4.25': [('B', 22, 0, 'crackers from the machine; the lift counts down from M'), ('C', 0, -20, 'the glass roof from the other side')],
 'c4.09': [('C', 0, -22, 'dust falls through the light'), ('C', 15, 1, 'the ladder; the dust on its rungs is untouched')],
 'c5.21': [('C', 18, 1, 'grey light in the glass roof'), ('G', 4, 8, 'the first tidy room')],
 'c5.07': [('G', 16, 0, 'in the lift: LOAD: 1'), ('G', 8, 8, 'steps, half a beat late')],
}

# 17-blood-and-death.md on this plan. DEATHS: scene: (name, rooms in which he has to be caught ([] = everywhere else), the same in words, beats that can bring it, where it is played (None = on the spot))
SERVICE = ['stairs_b', 'svc_west', 'svc_n', 'svc_s', 'svc_w', 'svc_e', 'svc_lift', 'archive', 'generator', 'boiler', 'loading', 'svc_b_n', 'workshop', 'costume_store', 'trailer', 'svc_b_e']
DEATHS = {
 1: ('the hug', [], 'in the open: streets, shops, playhouse and arcade, East Wing, Level P, at the front shutter', ['c2.07', 'c2.08', 'c2.10', 'c4.02', 'c4.03', 'c4.23', 'c4.24', 'c5.01'], None),
 2: ('the tape measure', ['bellamys', 'fitting', 'home_stairs'], "Bellamy's and its fitting rooms", ['c4.07'], 'fitting_1'),
 3: ('the smile', SERVICE, 'the service level; the picture cuts to his workshop', ['c3.01', 'c3.21', 'c3.07'], 'workshop_center'),
 4: ('the arm', ['mannequin_storage'], 'the mannequin store', ['c3.02'], None),
 5: ('the stand', ['studio_1996'], 'the studio', ['c3.09', 'c5.05'], 'studio_plinth_8'),
 6: ('the ankles', ['home_floor', 'home_beds', 'home_stock'], "Bellamy's Home", ['c4.21'], 'hide_bed_14'),
 7: ('the front row', ['cinema', 'cinema_foyer'], 'the cinema', ['c4.06'], 'cinema_seat'),
 8: ('the shears', [], 'the last run, wherever it ends', ['c5.02'], None),
}
NO_KILL = ['c2.05', 'c2.06', 'c2.22']      # somebody is there, and this visit cannot end the run
# beat: (storey, x, height, z, what is seen, whose, age). Nothing before c2.02, at least eight minutes from one to the next (17, 3); tools/world/walk_night.py checks minute, gap and view
BLOOD = {
 'c2.02': ('F', 32.95, 1.1, 17.0, 'the chain on the outside opens his palm. From here on the hand leaves marks: on the handle, on the glass of the phone, on a switch', 'Danny, right hand', 'fresh'),
 'c2.22': ('G', 16.1, .85, 15.2, 'beside his bag a plaster and a roll of gauze, opened for him. Tap, latch and basin are clean where his hand had been', 'Danny', 'wiped'),
 'c3.02': ('B', -12.4, .95, -6.5, "on Walt's bench a figure waiting to be mended, chipped at the temple. What has run out and dried on her cheek is not varnish", 'one of the seven', 'old, brown'),
 'c3.21': ('B', 11.05, .75, -8.3, 'behind the drums, under new white paint, brown hands at the height of people who sit. Eight marks of tape on the floor in front', 'those who waited there in 1996', 'old, painted over'),
 'c3.07': ('B', 21.0, 1.1, -12.4, 'the starter pulls the gauze loose: a red print on the lever', 'Danny', 'fresh'),
 'c4.05': ('G', -30.7, 1.4, -21.0, "on the monitor: before the white hand pats the panel, it wipes Danny's print off the switch", 'Danny', 'wiped while he watches'),
 'c4.23': ('G', 36.75, .75, -10.75, 'in the mending basket an old collar of the costume. The inside is dark and stiff', 'whoever wore it first', 'old, brown'),
 'c5.01': ('G', -3.8, 1.1, 23.3, 'the handle turns in a wet hand, and this time nobody wipes it. The seam tears, and nothing runs out: he is the only one here who cannot bleed', 'Danny', 'fresh'),
 'c5.07': ('G', 0, 1.2, 23.9, 'a red hand on the inside of the glass, with morning behind it', 'Danny', 'fresh'),
}
TAPE = [(11.75, round(-10.1 + i * .52, 2)) for i in range(8)]      # the eight marks in front of the painted wall


# ==================================================================== BUILD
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
def openings(s, ax, c, lo=-1e9, hi=1e9):
    o = []
    for d, (st, x, z, dax, w, h, kind, q) in DOORS.items():
        if st == s and dax == ax and abs((z if ax == 'x' else x) - c) < 1e-6:
            p = x if ax == 'x' else z
            if lo <= p <= hi: o.append((p - w/2, p + w/2, 0.0, h, d))
    for d, (st, x0, z0, x1, z1, sill, top) in WINDOWS.items():
        if st != s: continue
        if ax == 'x' and z0 == z1 and abs(z0 - c) < 1e-6 and lo <= x0 <= hi: o.append((x0, x1, sill, top, d))
        if ax == 'z' and x0 == x1 and abs(x0 - c) < 1e-6 and lo <= z0 <= hi: o.append((z0, z1, sill, top, d))
    return o
def make_walls():
    walls = []
    for s in Y:
        lines = {}
        for n, (st, x0, z0, x1, z1, style, o) in ROOMS.items():
            if st != s: continue
            for ax, c, a, b in (('x', z0, x0, x1), ('x', z1, x0, x1), ('z', x0, z0, z1), ('z', x1, z0, z1)): lines.setdefault((ax, c), []).append((a, b))
        opens = {}
        for a, b in OPEN:
            ra, rb = ROOMS[a], ROOMS[b]
            if ra[0] != s: continue
            for ax in ('x', 'z'):
                i, j = (2, 4) if ax == 'x' else (1, 3); u, v = (1, 3) if ax == 'x' else (2, 4)
                for c in {ra[i], ra[j]} & {rb[i], rb[j]}:
                    lo, hi = max(ra[u], rb[u]), min(ra[v], rb[v])
                    if hi > lo: opens.setdefault((ax, c), []).append((lo, hi))
        top = 1.1 if s == 'R' else H[s]      # the roof has a parapet, not a wall
        for (ax, c), iv in sorted(lines.items()):
            iv = sorted(iv); m = [list(iv[0])]
            for a, b in iv[1:]:
                if a <= m[-1][1]: m[-1][1] = max(m[-1][1], b)
                else: m.append([a, b])
            for a, b in m:
                lint = openings(s, ax, c, a, b)
                for p, q in cut((a, b), list(opens.get((ax, c), [])) + [(l[0], l[1]) for l in lint]): walls.append(dict(storey=s, axis=ax, c=c, a=p, b=q, y0=Y[s], y1=Y[s] + top))
                for a_, b_, y0, y1, d in lint:
                    if y0 > 0: walls.append(dict(storey=s, axis=ax, c=c, a=a_, b=b_, y0=Y[s], y1=Y[s] + y0, of=d))
                    if y1 < top: walls.append(dict(storey=s, axis=ax, c=c, a=a_, b=b_, y0=Y[s] + y1, y1=Y[s] + top, of=d))
    for s, ax, c, a, b, h, t, what, gaps in INNER:
        lint = openings(s, ax, c, a, b)
        for p, q in cut((a, b), [(g - w/2, g + w/2) for g, w in gaps] + [(l[0], l[1]) for l in lint]): walls.append(dict(storey=s, axis=ax, c=c, a=p, b=q, y0=Y[s], y1=Y[s] + h, t=t, what=what))
        for a_, b_, y0, y1, d in lint:
            if y0 > 0: walls.append(dict(storey=s, axis=ax, c=c, a=a_, b=b_, y0=Y[s], y1=Y[s] + y0, t=t, of=d))
            if y1 < h: walls.append(dict(storey=s, axis=ax, c=c, a=a_, b=b_, y0=Y[s] + y1, y1=Y[s] + h, t=t, of=d))
    return walls
def pt(v, **k): return dict(storey=v[0], pos=[v[1], Y[v[0]], v[2]], yaw=v[3], **k)
def make_props(data):
    """old rooms as props.py dresses them, then what had to move, then the new rooms"""
    sys.path.insert(0, HERE); import props as P
    m = P.Mall(data); m.cat = {**m.cat, **{t: dict(size=[w, h, d], wall=bool(wall), colliders=NEW_COLLIDERS.get(t), new=True) for t, (w, h, d, wall, solid) in NEW_TYPES.items()}}
    m.env = {k: v for k, v in m.env.items() if k in data['rooms'] and k not in REBUILD}
    for n in data['rooms']:
        if n in P.ROOMS and n not in REBUILD: m.enter(n); P.ROOMS[n](m)
    gone = []
    for i, to in PROP_MOVES.items():
        p = m.ids[i]
        up = [q for q in m.out if q is not p and q.st == p.st and p['pos'][1] + .1 < q['pos'][1] < p['pos'][1] + p['size'][1] + .3 and abs(q['pos'][0] - p['pos'][0]) < p['size'][0] / 2 + .05 and abs(q['pos'][2] - p['pos'][2]) < p['size'][2] / 2 + .1 and not m.cat[p['type']]['wall']]
        if to is None: gone += [i] + [q['id'] for q in up]; m.out = [q for q in m.out if q is not p and q not in up]
        else: p['moved_from'] = [p['pos'][0], p['pos'][2], p['yaw']]; p['pos'] = [to[0], to[3] + Y[p.st] if len(to) > 3 else p['pos'][1], to[1]]; p['yaw'] = to[2]
    for room, things in FURN.items():
        m.enter(room)
        for t, x, z, yaw, o in things:
            o = dict(o); h = o.pop('h', 0.); w = o.pop('w', None); pid = o.pop('id', None); rot = o.pop('rot', None); look = o.pop('look', None); wall = m.cat[t]['wall']; solid = None if not m.cat[t].get('new') else bool(NEW_TYPES[t][4])
            if t in ('lamp_table',): solid = False
            p = m.put(t, x, z, yaw if rot is None else rot, h, id=pid, solid=solid, extra=o)
            p['new'] = True
            if look: p['type'] = look; p['size'] = list(m.cat[look]['size'])      # another model under the same name: the ids of all the others stay
            if w: p['size'] = [w, *p['size'][1:]]
            if m.cat[t].get('new'):
                k = p['size'][0] / m.cat[t]['size'][0]; c = NEW_COLLIDERS.get(t)
                if c: p['parts'] = [[round(b[0] * k, 3), b[1], b[2], round(b[3] * k, 3), b[4], b[5]] for b in c]
    if m.missing: raise SystemExit(f'types missing from the catalogue: {sorted(m.missing)}')
    lost = [i for i in P.STABLE if i not in m.ids or i in gone]
    if lost: raise SystemExit(f'stable prop ids missing: {lost}')
    return [dict(p) for p in m.out], [dict(room=r, rect=[a, b, c, d], h=h) for r, a, b, c, d, h in P.PARTS], gone
def on_wall(walls, st, x, z):
    """the wall face nearest to a point in front of it: position and direction it faces"""
    best = None
    for w in walls:
        if w['storey'] != st or w['y0'] > Y[st] + .1 or w['y1'] < Y[st] + 1.05 or 'of' in w: continue
        u, v = (x, z) if w['axis'] == 'x' else (z, x)
        if not w['a'] + .1 <= u <= w['b'] - .1: continue
        d = abs(v - w['c'])
        if best is None or d < best[0]: best = (d, w, v > w['c'])
    if best is None or best[0] > 1.2: print(f'no wall near {st} {x} {z}', best and round(best[0], 2)); best = best or (0, dict(axis='x', c=z), True)
    d, w, plus = best; c = w['c'] + (WALL_T / 2 if plus else -WALL_T / 2)
    return ([x, z], [x, c], 180 if plus else 0)[1:] if w['axis'] == 'x' else ([c, z], -90 if plus else 90)
def fixtures(n):
    """lamps of a new room, evenly spread"""
    s, x0, z0, x1, z1, style, o = ROOMS[n]; name, sp, k, by = FIT[style]; kids = [r for r in ROOMS.values() if r[6].get('inside') == n]
    if style == 'carpark': return [[round(x0 + 4 + i * 8, 2), z] for i in range(6) for z in (-17.5, -10.6, 0., 10.6, 17.5)]
    if style == 'attic': return [[round((a + c) / 2, 2), round((b + d) / 2, 2)] for a, b, c, d in WALK if (a >= x0 - 1 and c <= x1 + 1 and b >= z0 - 1 and d <= z1 + 3.1) and not (a >= 14)]
    w, d = x1 - x0, z1 - z0; nx, nz = max(1, round(w / sp)), max(1, round(d / sp)); q = [[round(x0 + w * (i + .5) / nx, 2), round(z0 + d * (j + .5) / nz, 2)] for j in range(nz) for i in range(nx)]
    solid = [BLOCKS[b][1:5] for b in BLOCKS if BLOCKS[b][0] == s] + [k_[1:5] for k_ in kids]
    return [p for p in q if not any(b[0] <= p[0] <= b[2] and b[1] <= p[1] <= b[3] for b in solid)] or [[(x0 + x1) / 2, z0 + 1]]
def make_lights(data):
    out = {}; old = set(old_layout().ROOMS) - set(REBUILD)
    for n in ROOMS:
        c = META[n][3]; s = ROOMS[n][0]
        if n in old: out['main_' + n] = dict(room=n, circuit=c, layer='main', baked=True, fittings=[]); out['emer_' + n] = dict(room=n, circuit='night', layer='emer', baked=True, fittings=[]); continue
        if n in SHUT or ROOMS[n][5] in ('roof',): continue
        name, sp, k, by = FIT[ROOMS[n][5]]; y = Y[s] + (ROOMS[n][6].get('height', H[s]) - (.15 if name not in ('pendant', 'cage lamp') else .9)); f = fixtures(n); night = f[::6] if len(f) > 3 else f[:1]
        out['main_' + n] = dict(room=n, circuit=c, layer='main', baked=True, fitting=name, kelvin=k, switched_by=by, fittings=[[p[0], round(y, 2), p[1]] for p in f if p not in night or c == 'night'])
        if c != 'night': out['night_' + n] = dict(room=n, circuit='night', layer='emer', baked=True, fitting=name, kelvin=k, switched_by='always' if 'motion' not in by else by, fittings=[[p[0], round(y, 2), p[1]] for p in night])
    for p in data['props']:      # one lamp in every furnished room: he puts them out one after the other (c4.21)
        if 'lamp' in p['extra']: out[f"lamp_home_{p['extra']['lamp']}"] = dict(room=p['room_'], area=f"home_{p['extra']['lamp']}", circuit='shop_home', layer='main', baked=False, fitting='set lamp', kelvin=2700, switched_by='hand', fittings=[[p['pos'][0], round(p['pos'][1] + (.05 if p['type'] == 'lamp_pendant' else .35), 2), p['pos'][2]]])
    return out
_old = None
def old_layout():
    global _old
    if _old is None:
        import importlib.util; sp = importlib.util.spec_from_file_location('layout_old', os.path.join(HERE, 'layout.py')); _old = importlib.util.module_from_spec(sp); sp.loader.exec_module(_old)
    return _old
def make_safety(data):
    """exit signs with arrows taken from the way out, and what hangs on walls"""
    import numpy as np, check_layout as C
    g = C.Geo(data); a = g.space(.35, NOT_ESCAPE); off = [n for n, l in LINKS.items() if l[0] not in ('stairs', 'ladder')]; links = g.links((), off); st = []
    for e in EXITS: d = DOORS[e]; st.append(g.snap(a, d[0], d[1] + (-.8 if d[3] == 'z' else 0), d[2] + (-.8 if d[3] == 'x' else 0), 1.))
    D = g.flood(a, st, links, dist=True); far = 1 << 29
    def val(s, x, z): c = g.snap(a, s, x, z, .8); return far if c is None else int(D[c])
    signs = []; N8 = [(math.sin(math.radians(q)), -math.cos(math.radians(q)), q) for q in range(0, 360, 45)]
    def add(kind, s, x, z, yaw, to, h, of=None):
        rel = (math.degrees(math.atan2(to[0], -to[1])) - (180 - yaw) + 540) % 360 - 180      # yaw 0 looks north; the reader looks the other way
        arrow = 'ahead' if abs(rel) <= 30 else 'back' if abs(rel) >= 150 else 'right' if rel > 0 else 'left'
        signs.append(dict(id=f'exit_{s}_{len(signs) + 1:03d}', kind=kind, storey=s, pos=[round(x, 2), round(Y[s] + h, 2), round(z, 2)], yaw=yaw, arrow=arrow, to=[round(to[0], 2), round(to[1], 2)], circuit='exit_battery', metres=round(val(s, x + to[0], z + to[1]) / 100, 1), **({'door': of} if of else {})))
    for n, (s, x, z, ax, w, h, kind, o) in DOORS.items():
        if (n in NOT_ESCAPE and n not in DAY_SIGN) or o.get('hidden') or (o.get('exterior') and n not in EXITS): continue
        A, B = ((x, z - .75), (x, z + .75)) if ax == 'x' else ((x - .75, z), (x + .75, z)); ra, rb = (data_room(s, *A), data_room(s, *B)); va, vb = val(s, *A), val(s, *B)
        if n in EXITS: inn, out = (A, B) if ra else (B, A)
        elif n in DAY_SIGN: inn, out = A, B
        elif min(va, vb) >= far or abs(va - vb) < 60: continue
        else: inn, out = (A, B) if va > vb else (B, A)
        r = data_room(s, *inn); size = 0 if r is None else (ROOMS[r][3] - ROOMS[r][1]) * (ROOMS[r][4] - ROOMS[r][2])
        if n not in EXITS and (size < 9 or r in SHUT): continue
        to = ((out[0] - inn[0]) / 1.5, (out[1] - inn[1]) / 1.5); yaw = 180 if to[1] < 0 else 0 if to[1] > 0 else (90 if to[0] > 0 else -90)      # hangs on the wall over the door and faces into the room
        add('door', s, x - to[0] * .14, z - to[1] * .14, yaw, to, min(h + .25, 3.6), n)
        if n in DAY_SIGN: signs[-1]['day'] = True
    for s, ps in SIGN_POINTS.items():
        for x, z in ps:
            v0 = val(s, x, z)
            if v0 >= far: print('sign point not on a way out', s, x, z); continue
            c = g.snap(a, s, x, z, .8); base = c // C.N
            for _ in range(50):      # five metres along the way, then look back at where that is
                n8 = [c + dz * C.NX + dx for dz in (-1, 0, 1) for dx in (-1, 0, 1)]; b = min((k for k in n8 if k // C.N == base), key=lambda k: D[k])
                if D[b] >= D[c]: break
                c = b
            _, ex, ez = g.where(c); good = [k for k in N8 if val(s, x + k[0] * 2.2, z + k[1] * 2.2) < v0 + 20] or N8
            q = max(good, key=lambda k: (k[0] * (ex - x) + k[1] * (ez - z)) / max(math.hypot(k[0], k[1]), .1) - (.25 if k[2] % 90 else 0))
            r = ROOMS[data_room(s, x, z)]; along = 'x' if (r[3] - r[1]) >= (r[4] - r[2]) else 'z'
            yaw = (90 if q[0] >= 0 else -90) if along == 'x' else (0 if q[1] >= 0 else 180)
            add('hanging', s, x, z, yaw, (q[0], q[1]), 2.45 if s != 'C' else 2.1)
    W = data['walls']; out = dict(exit_signs=signs)
    def hang(lst, pre, h, **k):
        o = []
        for i, (s, x, z) in enumerate(lst): p, yaw = on_wall(W, s, x, z); o.append(dict(id=f'{pre}_{i + 1:02d}', storey=s, pos=[round(p[0], 3), round(Y[s] + h, 2), round(p[1], 3)], yaw=yaw, **k))
        return o
    out['call_points'] = hang(CALL_POINTS, 'call', 1.2); out['hose_reels'] = hang(HOSE_REELS, 'hose', 1.0, reach=30); out['evac_plans'] = hang(EVAC_PLANS, 'plan', 1.5)
    out['extinguishers'] = [dict(id=p['id'], storey=p['room_st'], pos=p['pos'], yaw=p['yaw'], prop=True) for p in data['props'] if p['type'] == 'extinguisher'] + hang(EXTINGUISHERS, 'ext', 1.0)
    out['detectors'] = []; out['sprinklers'] = {}
    for n, r in ROOMS.items():
        if n in SHUT or r[0] == 'R' or any(q[6].get('inside') == n for q in ROOMS.values()): continue
        w, d = r[3] - r[1], r[4] - r[2]; nx, nz = max(1, math.ceil(w / 9)), max(1, math.ceil(d / 9)); out['detectors'] += [[r[0], round(r[1] + w * (i + .5) / nx, 2), round(r[2] + d * (j + .5) / nz, 2)] for i in range(nx) for j in range(nz)]
        out['sprinklers'][n] = dict(columns=max(1, math.ceil(w / 3.6)), rows=max(1, math.ceil(d / 3.6)))
    return out, g, D
def data_room(s, x, z):
    c = [((r[3] - r[1]) * (r[4] - r[2]), n) for n, r in ROOMS.items() if r[0] == s and r[1] <= x <= r[3] and r[2] <= z <= r[4]]; return min(c)[1] if c else None
def place(n):
    q = A.get(n) or HIDE.get(n) or COVER.get(n); return dict(at=n, storey=q[0], pos=[q[1], Y[q[0]], q[2]], room=data_room(q[0], q[1], q[2]))
def make_steps():
    shut = list(SHUT_BY_DAY); ladders = ['ladder_exit', 'ladder_home']; low = []; out = []; t = 0.      # low: grilles that hang a hand above the floor; he can lift them, so they are not in `closed`
    for i, title, clock, mins, pos, tension, kind, hides, items, o in STEPS:
        before = list(shut); lad = list(ladders)
        for n in o.get('close', []): shut += [n] if n not in shut else []
        if o.get('close') == SHUT_AT_NIGHT: shut = list(SHUT_AT_NIGHT)
        low += o.get('lower', []); ladders = [n for n in ladders if n not in o.get('open', [])]; shut = [n for n in shut if n not in o.get('open', [])]
        out.append(dict(id=i, title=title, clock=clock, minute=round(t, 1), minutes=mins, storey=pos[0] if pos else None, pos=[pos[1], Y[pos[0]], pos[2]] if pos else None, room=data_room(*pos) if pos else None, tension=tension, kind=kind, hide=hides, items=items, closed=sorted(shut), folded=list(ladders), lowered=list(low), opens=[n for n in o.get('open', [])],
                        hunt=o.get('hunt', []), **({'on_the_way': [dict(what=e[3], storey=e[0], pos=[e[1], Y[e[0]], e[2]]) for e in EVENTS[i]]} if i in EVENTS else {}),
                        route=[dict(place(r[0]), seconds=r[1], what=r[2], **({r[3]: True} if len(r) > 3 else {})) for r in ROUTE[i][0]] if i in ROUTE else [], side=ROUTE[i][1] if i in ROUTE else [], changes=CHANGES.get(i, {}), glimpses=GLIMPSES.get(i, {}), new=ROUTE[i][2] if i in ROUTE else '', choice=ROUTE[i][3] if i in ROUTE else '', chase=[w if isinstance(w, str) else dict(storey=w[0], pos=[w[1], Y[w[0]], w[2]]) for w in o.get('chase', [])])); t += mins
    return out
def build(out=OUT):
    walls = make_walls(); opt = lambda o: {k: v for k, v in o.items() if k != 'height'}
    data = dict(
        version=2, address=dict(name='Merryfield Mall', street='1 Merryfield Way', built=1992, floors='P, G, 1'), wall_thickness=WALL_T, storeys={k: dict(y=Y[k], h=H[k]) for k in Y},
        rooms={n: dict(storey=r[0], rect=list(r[1:5]), style=r[5], y=Y[r[0]], h=r[6].get('height', H[r[0]]), name=META[n][0], unit=META[n][1], district=META[n][2], circuit=META[n][3], hours=META[n][4], night=META[n][5], why=META[n][6], **opt(r[6])) for n, r in ROOMS.items()},
        walls=walls, doors={n: dict(storey=d[0], pos=[d[1], Y[d[0]], d[2]], axis=d[3], w=d[4], h=d[5], kind=d[6], **d[7], **({'night': dict(gap=NIGHT[n][0], why=NIGHT[n][1], until=NIGHT[n][2])} if n in NIGHT else {})) for n, d in DOORS.items()},
        windows={n: dict(storey=w[0], rect=list(w[1:5]), y0=Y[w[0]] + w[5], y1=Y[w[0]] + w[6]) for n, w in WINDOWS.items()}, blocks={n: dict(storey=b[0], rect=list(b[1:5]), style=b[5], y=Y[b[0]], h=H[b[0]]) for n, b in BLOCKS.items()},
        holes=[dict(storey=h[0], rect=list(h[1:5]), kind=h[5]) for h in HOLES], ramps={n: dict(rect=list(r[:4]), axis=r[4], y0=r[5], y1=r[6], style=r[7]) for n, r in RAMPS.items()},
        columns=[dict(storey=c[0], pos=[c[1], Y[c[0]], c[2]], r=.45) for c in COLUMNS] + [dict(storey=c[0], pos=[c[1], Y[c[0]], c[2]], r=.3) for c in PILLARS] + [dict(storey='G', pos=[x, 0., 4.2], r=.3) for x in (51.6, 57.6)],
        anchors={**{n: pt(a) for n, a in A.items()}, **{n: pt(c, cover=True, wave=c[4]) for n, c in COVER.items()}}, hide={n: pt(h, kind=h[4], family=h[5], quality='good' if h[6] == 'g' else 'poor', wave=h[7], eye=h[8]) for n, h in HIDE.items()}, pose={n: pt(p) for n, p in POSE.items()}, props=[],
        landmarks={n: dict(storey=v[0], pos=list(v[1:4]), what=v[4]) for n, v in LANDMARKS.items()}, open=[list(o) for o in OPEN], alias=ALIAS, groups=GROUPS, districts=DISTRICTS, areas={n: dict(room=a[0], rect=list(a[1:5]), name=a[5], floor=a[6]) for n, a in AREAS.items()}, cover=list(COVER), walkways=[dict(rect=list(w)) for w in WALK],
        links={n: dict(kind=l[0], a=dict(storey=l[1][0], pos=[l[1][1], Y[l[1][0]], l[1][2]]), b=dict(storey=l[2][0], pos=[l[2][1], Y[l[2][0]], l[2][2]]), seconds=l[3], **({'from': l[4]} if l[4] else {}), **({'doors': dict(lift_gf=['d_lift_g', 'd_lift_f'], lift_gb=['d_lift_g', 'd_lift_b'], lift_fm=['d_lift_f', 'd_lift_m'], lift_be=['d_lift_b', 'd_lift_b_e'], lift_bf=['d_lift_b', 'd_lift_f'], lift_gm=['d_lift_g', 'd_lift_m'], lift_bm=['d_lift_b', 'd_lift_m'], lift_em=['d_lift_b_e', 'd_lift_m'])[n]} if l[0] == 'lift' else {})) for n, l in LINKS.items()},
        lifts=LIFTS, ladders=LADDERS, fronts={n: dict(storey=f[0], pos=[f[1], Y[f[0]], f[2]], yaw=f[3], w=f[4], h=f[5], look=f[6], room=f[7], note=f[8]) for n, f in FRONTS.items()}, sealed_exits={n: dict(storey=f[0], pos=[f[1], Y[f[0]], f[2]], yaw=f[3], w=f[4], h=f[5], look=f[6], why=f[7]) for n, f in SEALED.items()}, roof_ladder=dict(storey='R', pos=[34, 13., 12], note='outside ladder taken down in 2019, four bolts left'),
        exterior={n: dict(storey=e[0], rect=list(e[1:5]), note=e[5]) for n, e in EXTERIOR.items()}, bays=[dict(rect=[round(x + i * w, 2), a, round(x + (i + 1) * w, 2), b], wide=(a, b, x, k, w) in BAY_WIDE) for a, b, x, k, w in BAY_ROWS + BAY_WIDE for i in range(k)],
        circuits=CIRCUITS, new_types={t: dict(size=list(v[:3]), wall=bool(v[3]), solid=bool(v[4])) for t, v in NEW_TYPES.items()}, rebuild=REBUILD, env_cuts={k: [list(q) for q in v] for k, v in ENV_CUTS.items()}, not_escape=NOT_ESCAPE, shut_at_night=SHUT_AT_NIGHT, camps={n: dict(storey=A[c[0]][0], anchor=c[0], pos=[c[1], Y[A[c[0]][0]], c[2]], note=c[3]) for n, c in CAMPS.items()})
    data['props'], data['fixed_parts'], gone = make_props(data)
    for p in data['props']: s = min((k for k in Y if p['pos'][1] >= Y[k] - .6), key=lambda k: p['pos'][1] - Y[k]); p['room_st'] = s; p['room_'] = data_room(s, p['pos'][0], p['pos'][2])
    for n, a in {**data['anchors'], **data['hide'], **data['pose']}.items():
        x, _, z = a['pos']; a['room'] = next((r for r in list(ROOMS)[::-1] if ROOMS[r][0] == a['storey'] and ROOMS[r][1] <= x <= ROOMS[r][3] and ROOMS[r][2] <= z <= ROOMS[r][4] and not ROOMS[r][6].get('inside')), None); a['zone'] = data_room(a['storey'], x, z)
        assert a['room'], f'anchor {n} is outside every room'
    data['items'] = {n: dict(storey=i[0], pos=[i[1], round(Y[i[0]] + i[3], 3), i[2]], type=i[4], beat=i[5], where=i[6]) for n, i in ITEMS.items()}; data['steps'] = make_steps(); data['lights'] = make_lights(data)
    data['deaths'] = {str(n): dict(name=v[0], rooms=v[1], where=v[2], beats=v[3], at=v[4], **({'anywhere': True} if n == 8 else {})) for n, v in DEATHS.items()}; data['no_kill'] = NO_KILL
    data['blood'] = {i: dict(storey=v[0], pos=[v[1], round(Y[v[0]] + v[2], 2), v[3]], room=data_room(v[0], v[1], v[3]), what=v[4], whose=v[5], age=v[6], **({'tape': [[x, z] for x, z in TAPE]} if i == 'c3.21' else {})) for i, v in BLOOD.items()}
    look = lambda t: [data['anchors'][t]['pos'][0], data['anchors'][t]['pos'][1] + 1.2, data['anchors'][t]['pos'][2]] if t in data['anchors'] else [9.0, -4.2, 0.]
    data['cameras'] = {n: dict(storey=c[0], pos=[c[1], round(Y[c[0]] + c[2], 2), c[3]], look=look(c[4]), console=c[5], state=c[6], room=data_room(c[0], c[1], c[3])) for n, c in CAMERAS.items()}
    data['speakers'] = []
    for n, sp in SPEAKER_GRID.items():
        r = ROOMS[n]; w, d = r[3] - r[1], r[4] - r[2]; nx, nz = max(1, round(w / sp)), max(1, round(d / sp))
        for i in range(nx):
            for j in range(nz):
                x, z = round(r[1] + w * (i + .5) / nx, 2), round(r[2] + d * (j + .5) / nz, 2)
                if not any(h[0] == r[0] and h[1] <= x <= h[3] and h[2] <= z <= h[4] for h in HOLES if h[5] == 'atrium') and not any(b[0] == r[0] and b[1] <= x <= b[3] and b[2] <= z <= b[4] for b in BLOCKS.values()): data['speakers'].append(dict(id=f'spk_{len(data["speakers"]) + 1:02d}', room=n, storey=r[0], pos=[x, round(Y[r[0]] + r[6].get('height', H[r[0]]) - .1, 2), z], line='voice' if r[5] in ('service', 'staff', 'loading', 'carpark') else 'music and voice', circuit='exit_battery (voice), panel C (music)'))
    data['drains'] = [dict(storey=d[0], pos=[d[1], Y[d[0]], d[2]], kind=d[3]) for d in DRAINS]
    data['switches'] = [dict(s, at=[dict(storey=q[0], pos=[round(on_wall(walls, *q)[0][0], 3), round(Y[q[0]] + 1.2, 2), round(on_wall(walls, *q)[0][1], 3)], yaw=on_wall(walls, *q)[1]) for q in s['at']]) for s in SWITCHES]
    o = old_layout(); moved = []
    for kind, new, old in (('anchor', A, o.A), ('hide', HIDE, o.HIDE), ('pose', POSE, o.POSE), ('door', DOORS, o.DOORS), ('room', ROOMS, o.ROOMS)):
        for n, v in old.items():
            w = new.get(n)
            if w is None or tuple(w[:4 if kind != 'room' else 5]) != tuple(v[:4 if kind != 'room' else 5]): moved.append(dict(id=n, kind=kind, old=list(v[:5]), new=list(w[:5]) if w else None))
    live = os.path.join(HERE, 'layout_v1.json')      # the plan before this one, read only
    if os.path.exists(live):
        was = {p['id']: p for p in json.load(open(live)).get('props', [])}; now = {p['id']: p for p in data['props']}
        if json.load(open(live)).get('version') == data['version']: was = {}
        for i, p in was.items():
            q = now.get(i)
            if q is None: moved.append(dict(id=i, kind='prop', old=p['pos'], new=None, why='rebuilt room' if i.startswith('restrooms_') else 'made room'))
            elif max(abs(u - v) for u, v in zip(p['pos'], q['pos'])) > .02 or abs((p['yaw'] - q['yaw'] + 180) % 360 - 180) > .5: moved.append(dict(id=i, kind='prop', old=p['pos'] + [p['yaw']], new=q['pos'] + [q['yaw']], why='placed' if i in PROP_MOVES or i.startswith(('restrooms_', 'doll_')) else 'litter, kept out of a new doorway'))
    data['moved'] = moved
    data['safety'], g, D = make_safety(data)
    for p in data['props']: del p['room_st'], p['room_']
    os.makedirs(os.path.dirname(os.path.abspath(out)), exist_ok=True); json.dump(data, open(out, 'w'), indent=1)
    print('rooms', len(data['rooms']), 'walls', len(walls), 'doors', len(DOORS), 'anchors', len(A), 'hides', len(HIDE), '+ cover', len(COVER), 'props', len(data['props']), 'signs', len(data['safety']['exit_signs']), '->', out); return data
if __name__ == '__main__':
    a = sys.argv[1:]
    build(a[a.index('--out') + 1] if '--out' in a else OUT)
