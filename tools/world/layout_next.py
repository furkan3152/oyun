#!/usr/bin/env python3
"""Merryfield Mall, the whole building (docs/tasarim/14-night-map.md as data). Replaces layout.py when art and code are ready.
Same axes: x east, y up, z south (metres). Storeys: B y=-5, G y=0, F y=5, C y=10 (walkways above the ceilings), R y=13 (roof).

  python3 layout_next.py [--out file] [--districts 1,2,3]     default output: scratch malllogic/layout_next.json
  python3 check_layout.py [file]                              proves the plan (flood fill, exits, hiding, widths)

What is old keeps its id, its rectangle and its place. What is new is described in docs/tech/mall-plan.md (schema, moved
places, changes in code and art). Fields that layout.py does not know are ignored by today's readers."""
import json, math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..')
OUT = '/tmp/claude-0/s/282951432626/scratchpad/malllogic/layout_next.json'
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
 'd_arc_rear': ('F', 19.4, -24, 'x', 1.2, 2.1, 'metal', {'closer': True}),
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
 'd_park_lob': ('B', 31, 0, 'z', 1.2, 2.1, 'metal', {'fire': 60}),
 'd_boil_lob': ('B', 31, 3, 'z', 1.0, 2.1, 'metal', {'fire': 60}),
 'd_park':     ('B', 37, 0, 'z', 1.8, 2.1, 'glass', {}),
 'd_stair_ew': ('B', 76.6, -11.75, 'z', 1.0, 2.1, 'metal', {'fire': 60}),
 'd_lift_m':   ('C', 17, 0, 'z', 1.6, 2.1, 'lift', {}),
 'o_plant':    ('C', 14, 0, 'z', 1.2, 2.1, 'open', {}),
 'o_cathome':  ('C', 0, -10, 'x', 1.4, 2.1, 'open', {}),
}
# after closing: how far a leaf or grille stands, and why. gap in metres (shutters), until = the beat that changes it
NIGHT = {
 'd_main': (0, 'steel shutter inside the glass, 140 turns', None), 'd_bellamys': (1.0, "Gary's habit", None), 'd_toys': (0, 'motor dead since spring', 'c2.04'), 'd_volt': (0, 'timer', 'c4.02'),
 'd_playhouse': (1.0, "stuck, DON'T FORCE IT", None), 'd_arcade': (0, 'no power', 'c2.07'), 'd_loading': (2.8, 'left up', None), 'd_dock': (0, 'chain hoist', 'c3.21'), 'd_exit': (.05, 'chained outside', None),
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
 ('G', 'x', 15.45, 9.6, 11, 2.2, .1, 'screen', []),                                                       # behind it the dead corner with the hand dryer
 ('B', 'z', 76.6, -12.6, -2.2, 4.2, .24, 'stair shaft', []), ('B', 'z', 79.8, -12.6, -2.2, 4.2, .24, 'stair shaft', []), ('B', 'x', -2.2, 76.6, 79.8, 4.2, .24, 'stair shaft', []), ('B', 'x', -12.6, 76.6, 79.8, 4.2, .24, 'stair shaft', []),
 ('B', 'z', 39.0, 14.3, 16.9, 2.6, .12, 'booth', [(16.1, .95)]), ('B', 'z', 41.7, 14.3, 16.9, 2.6, .12, 'booth', []), ('B', 'x', 14.3, 39.0, 41.7, 2.6, .12, 'booth', []), ('B', 'x', 16.9, 39.0, 41.7, 2.6, .12, 'booth', []),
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
 'esc_up':   (1, -5.6, 10, -4.2, 'x', 0.0, 5.0, 'escalator'),
 'esc_down': (1, -4.0, 10, -2.6, 'x', 0.0, 5.0, 'escalator'),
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
 'esc_up': ('escalator', ('G', .3, -4.9), ('F', 10.6, -4.9), 7, None), 'esc_down': ('escalator', ('G', .3, -3.3), ('F', 10.6, -3.3), 7, None),
 'stairs_home': ('stairs', ('G', -21.5, -25.5), ('F', -21.5, -34.8), 8, None), 'stairs_ew': ('stairs', ('G', 78.2, -1.8), ('B', 78.2, -11.6), 8, None),
 'ladder_exit': ('ladder', ('C', 12, 13.5), ('F', 12, 13.5), 12, 'c4.25'), 'ladder_home': ('ladder', ('C', -7, -29), ('F', -7, -29), 12, 'c4.25'), 'ladder_roof': ('ladder', ('C', 24, 5), ('R', 24, 5), 10, None),
 'lift_gf': ('lift', ('G', 16.4, 0), ('F', 16.4, 0), 14, 'c3.08'), 'lift_gb': ('lift', ('G', 16.4, 0), ('B', 16.4, 0), 14, 'c3.08'), 'lift_fm': ('lift', ('F', 16.4, 0), ('C', 16.4, 0), 14, 'c3.08'), 'lift_be': ('lift', ('B', 16.4, 0), ('B', 20.6, 0), 4, 'c3.08'),
}
LIFTS = {'lift': dict(shaft=[17, -2, 20, 2], stops=[dict(label='P', storey='B', doors=['d_lift_b', 'd_lift_b_e']), dict(label='G', storey='G', doors=['d_lift_g']), dict(label='1', storey='F', doors=['d_lift_f']), dict(label='', storey='C', doors=['d_lift_m'], note='blank button, the most worn')])}
# storey C: only the gratings carry a person. (x0,z0,x1,z1)
WALK = [(-11.4, -7.4, 11.4, -6.0), (-11.4, 6.0, 12.7, 7.4), (-11.4, -7.4, -10.0, 7.4), (10.0, -7.4, 11.4, 7.4), (11.3, 6.0, 12.7, 14.6), (11.3, -.7, 14.2, .7), (14, -8, 29, 8),
        (-.7, -40.7, .7, -7), (-28.7, -40.7, 6.7, -39.3), (-7.7, -40.7, -6.3, -28.3), (-14.7, -40.7, -13.3, -34.3)]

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
 'shutter_dial': ('G', 6.4, 21.8, -90), 'wc_lobby': ('G', 11, 13.1, 180), 'wc_men_basin': ('G', 8.2, 15.1, 90), 'wc_women_basin': ('G', 15.7, 15.2, -90), 'janitor_sink': ('G', 16, 13.1, -90), 'wc_access': ('G', 12.1, 15.4, 180),
 'svc_g_mid': ('G', 6, -25.3, -90), 'svc_g_west': ('G', -17.5, -25.3, -90), 'svc_g_east': ('G', 29.5, -25.4, 90), 'toys_stock_center': ('G', 4, -29.4, 0), 'staff_center': ('G', 13.8, -30.8, 0), 'staff_rota': ('G', 17.7, -28.2, -90), 'home_stairs_foot': ('G', -21.5, -25.2, 0),
 # new: upper
 'panel_cinema': ('F', -9.8, -20.4, -90), 'svc_f_mid': ('F', 6, -25.4, 90), 'svc_f_west': ('F', -24.5, -25.4, -90), 'svc_f_east': ('F', 29.5, -25.4, 90), 'wc_f_lobby': ('F', 13, 16.1, 90), 'first_aid_bed': ('F', 24.6, 21, 90), 'lost_property': ('F', 25, 22.7, 180), 'security_fuse': ('F', -.6, 18.8, 180), 'charging_bench': ('F', 28.6, -9.8, 0),
 'home_stairs_top': ('F', -21.5, -36.6, 180), 'home_entrance': ('F', -13, -28.4, 0), 'home_cross': ('F', -13, -40, 0), 'home_aisle_w': ('F', -29.6, -40, -90), 'home_aisle_e': ('F', 7.6, -40, 90), 'home_dining': ('F', -27.5, -38.2, 180), 'home_desk_14': ('F', -17.3, -37.6, 0), 'home_room_20': ('F', -1.5, -37.6, 90), 'home_stock_center': ('F', 2, -31.5, 0),
 # new: below
 'backstage_w': ('B', -25, -25.5, -90), 'backstage_e': ('B', 6, -25.5, 90), 'workshop_center': ('B', -13, -31, 0), 'laundry': ('B', -21, -31.6, 0), 'costume_center': ('B', 5.4, -31.2, 0), 'costume_back': ('B', 7, -35.9, 180), 'dock_door': ('B', 2.3, 22.7, 180), 'dock_crate_8': ('B', 2.1, 34.6, 180), 'trailer_mid': ('B', 1.9, 29.5, 180),
 'lift_b_e_door': ('B', 21.4, 0, 90), 'park_lobby_center': ('B', 34, 0, -90), 'park_vending': ('B', 32.6, -2.3, 0), 'park_pay': ('B', 34.6, -2.4, 0), 'park_door': ('B', 38.6, 0, -90), 'park_car': ('B', 62, 10.6, 0), 'park_boot': ('B', 65.2, 8.6, 90), 'park_ramp': ('B', 46, 18.6, 180), 'park_booth': ('B', 40.4, 15.6, -90), 'park_stairs': ('B', 78.2, -11.75, 90), 'park_mid': ('B', 57, 9.6, 90),
 # new: East Wing
 'ew_site': ('G', 32.4, 0, -90), 'ew_mid': ('G', 54, 0, 90), 'ew_east': ('G', 73.4, 0, 90), 'salon_book': ('G', 38.6, -7.7, 180), 'salon_lamp': ('G', 37, -10, 0), 'salon_mirror': ('G', 41.7, -9, -90), 'portrait_wall': ('G', 45.6, -10.4, 90), 'portrait_marks': ('G', 49.4, -11.6, 0), 'portrait_camera': ('G', 49.4, -8.4, 0), 'pets_tank': ('G', 54.4, -10.2, 90), 'pets_center': ('G', 59.6, -10, 0), 'travel_center': ('G', 70, -11.6, 0),
 'court_table': ('G', 51.2, 8.8, 90), 'court_fountain': ('G', 54.6, 5.6, 180), 'ew_stairs_top': ('G', 78.2, -1.6, 0), 'ew_old_entrance': ('G', 80, 6, -90), 'ew_rear_mid': ('G', 56, -17.3, 90),
 # new: above
 'lift_m_door': ('C', 15.8, 0, -90), 'plant_ladder': ('C', 24, 4.2, 180), 'cat_chair_fountain': ('C', 6.4, 6.7, 0), 'cat_chair_camp': ('C', 10.7, -5.8, 135), 'cat_chair_toilets': ('C', 12, 10.6, 180), 'cat_chair_home': ('C', -14, -36.2, 90), 'cat_crossing': ('C', 0, -40, 0), 'cat_ladder_home': ('C', -7, -29.6, 180), 'cat_ladder_exit': ('C', 12, 12.8, 180),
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
 'hide_stall_w': ('G', 16.43, 18.95, 0, 'stall', 'stall', 'g', 1, 1.55),
 'hide_rack_1': ('G', -15.3, -16.9, 180, 'rack', 'rack', 'p', 1, 1.3), 'hide_rack_2': ('G', -21.6, -16.6, 180, 'rack', 'rack', 'p', 1, 1.3), 'hide_rack_3': ('G', -12.6, -16.4, 90, 'rack', 'rack', 'p', 1, 1.2),
 'hide_train_table': ('G', 2.7, -17.0, 180, 'under', 'under', 'p', 1, .35), 'hide_toy_tent': ('G', 7.4, -20.3, 180, 'box', 'box', 'g', 1, .8), 'hide_volt_carton': ('G', 14.6, -21.2, 180, 'box', 'box', 'g', 1, .8),
 'hide_staff_locker': ('G', 17.6, -32.5, 180, 'locker', 'locker', 'g', 2, 1.5),
 # upper
 'hide_slide': ('F', -3.4, -21.75, -90, 'box', 'box', 'g', 1, .5), 'hide_sim': ('F', 25.6, -19.6, 90, 'booth', 'booth', 'g', 1, 1.15), 'hide_row_mid': ('F', -19.33, -20, 90, 'row', 'row', 'p', 1, .5), 'hide_row_back': ('F', -13.7, -21.6, 90, 'row', 'row', 'g', 1, .6), 'hide_row_front': ('F', -23.38, -19.2, 90, 'row', 'row', 'p', 2, .5),
 'hide_air_hockey': ('F', 24.9, -16, 90, 'under', 'under', 'p', 1, .35), 'hide_wc_f': ('F', 13.9, 22.4, 90, 'stall', 'stall', 'g', 2, 1.55), 'hide_home_stock': ('F', 7.4, -30.5, 90, 'box', 'box', 'g', 2, .7),
 # Bellamy's Home
 'hide_loft': ('F', .75, -45.2, -90, 'under', 'under', 'g', 2, 2.0), 'hide_bed_2': ('F', -17.3, -45.2, 180, 'under', 'under', 'p', 1, .25), 'hide_wardrobe_3': ('F', -5.5, -45.3, 90, 'locker', 'locker', 'g', 1, 1.5), 'hide_shower': ('F', -6.3, -51.4, 180, 'curtain', 'curtain', 'g', 2, 1.5),
 'hide_dining': ('F', -27.5, -36, 0, 'under', 'under', 'p', 1, .35), 'hide_kids_tent': ('F', -4.2, -45.2, -90, 'box', 'box', 'g', 2, .8), 'hide_garden': ('F', -29.8, -51.0, 180, 'box', 'box', 'g', 2, 1.4), 'hide_bed_14': ('F', -15.1, -37.6, 90, 'under', 'under', 'p', 1, .25), 'hide_closet_14': ('F', -18.45, -35, -90, 'locker', 'locker', 'g', 1, 1.5),
 'hide_guest': ('F', -2.2, -50.8, 180, 'under', 'under', 'p', 2, .3), 'hide_coats_19': ('F', -16.5, -27.6, 0, 'rack', 'rack', 'p', 1, 1.4),
 # below
 'hide_store_rail': ('B', -14.2, -9.4, 90, 'rail', 'rail', 'p', 1, 1.5), 'hide_store_crate': ('B', -28.9, -7.4, 180, 'box', 'box', 'g', 1, .82), 'hide_store_cage': ('B', -14.0, -16.7, 90, 'box', 'box', 'g', 1, 1.2), 'hide_store_back': ('B', -26.0, -21.4, -90, 'box', 'box', 'p', 1, .9), 'hide_store_wrap': ('B', -17.4, -5.2, 90, 'sheet', 'sheet', 'p', 1, 1.5),
 'hide_hamper': ('B', -20.5, -33.5, 180, 'box', 'box', 'g', 2, .7), 'hide_gen_grate': ('B', 22.5, -6, 0, 'under', 'under', 'g', 1, -.5), 'hide_gen_duct': ('B', 30.1, -16.2, 90, 'box', 'box', 'p', 2, .9), 'hide_gen_cabinet': ('B', 17.0, -22.9, 180, 'locker', 'locker', 'g', 2, 1.5),
 'hide_costume': ('B', 7.5, -34.6, 180, 'rail', 'rail', 'g', 2, 1.5), 'hide_risers': ('B', -6.6, -12.4, -90, 'under', 'under', 'g', 1, .4), 'hide_audience': ('B', 2.3, -14.07, 90, 'row', 'row', 'p', 1, .5),
 # East Wing
 'hide_sheet_1': ('G', 42, 1.8, 0, 'sheet', 'sheet', 'p', 1, 1.1), 'hide_sheet_2': ('G', 51.6, -2.0, 180, 'sheet', 'sheet', 'p', 1, 1.4), 'hide_sheet_3': ('G', 60, 1.8, 0, 'sheet', 'sheet', 'g', 1, 1.1), 'hide_sheet_4': ('G', 67, -1.7, 180, 'sheet', 'sheet', 'p', 2, 1.4),
 'hide_salon_dryer': ('G', 34, -8, 90, 'sheet', 'sheet', 'p', 1, 1.1), 'hide_salon_back': ('G', 41.9, -14.7, 180, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_backdrop': ('G', 50.6, -14.7, 180, 'curtain', 'curtain', 'g', 1, 1.5), 'hide_kennel': ('G', 63.7, -14.6, 90, 'box', 'box', 'g', 2, .7),
 # Level P
 'hide_boot': ('B', 63.7, 8.6, -90, 'deaf', 'deaf', 'g', 1, .6), 'hide_under_car': ('B', 60.9, 8.6, 180, 'under', 'under', 'p', 1, .2), 'hide_booth_p': ('B', 40.4, 15.3, -90, 'booth', 'booth', 'g', 2, 1.1), 'hide_tarp': ('B', 57, -10, 180, 'sheet', 'sheet', 'g', 1, .8),
}
# cover: nothing to enter and no prompt, only a place behind something. id: (storey, x, z, yaw, wave)
COVER = {
 'hide_info': ('G', 6, 9.4, 0, 1), 'hide_coffee_sofa': ('G', -17.75, 16.6, 90, 2), 'hide_wc_dryer': ('G', 10.1, 16.05, 0, 2), 'hide_cart_g': ('G', 9.9, 3, 90, 1), 'hide_bell_till': ('G', -10.9, -19.2, 90, 1), 'hide_volt_counter': ('G', 30.0, -15.2, 90, 1), 'hide_volt_island': ('G', 19.2, -17.9, 180, 1),
 'hide_race_pods': ('F', 12.4, -17.43, -90, 1), 'hide_cart_f': ('F', -16.5, -11.3, 90, 2), 'hide_prize': ('F', 13.7, -22.8, 180, 2), 'hide_ball_wall': ('F', .6, -17.0, 180, 1),
 'hide_home_seats': ('F', 5.1, -48.6, 0, 2), 'hide_isle': ('F', -28.1, -44.9, 180, 2), 'hide_sofa': ('F', -28.4, -29.2, 0, 2), 'hide_parlour': ('F', -7.1, -38.3, 180, 2),
 'hide_store_aisle': ('B', -19.6, -11.6, 0, 1), 'hide_store_boxes': ('B', -23.4, -13.0, 180, 2), 'hide_archive_shelf': ('B', -15.1, 12.4, 90, 1), 'hide_gen_tank': ('B', 14.2, -18.0, 180, 1), 'hide_gen_drums': ('B', 13.55, -8.6, 0, 1), 'hide_gen_battery': ('B', 28.1, -9.9, 180, 1), 'hide_gen_block': ('B', 21, -15.3, 180, 1),
 'hide_control': ('B', 9.6, -14.4, -90, 1), 'hide_studio_flat': ('B', 7.6, -22.5, 180, 1),
 'hide_salon_basin': ('G', 36.6, -13.4, 180, 1), 'hide_portrait_desk': ('G', 44.4, -6.4, -90, 2), 'hide_pets_till': ('G', 54.8, -7.4, -90, 2), 'hide_travel': ('G', 70, -10.4, 180, 2), 'hide_ew_planter': ('G', 35, 2.4, 0, 2), 'hide_fountain': ('G', 54.6, 9.6, 0, 2),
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
 'wagon': (1.85, 1.5, 4.7, 0, 1), 'car_tarp': (1.85, 1.4, 4.4, 0, 1), 'pay_machine': (.8, 1.75, .6, 0, 1), 'barrier_post': (.35, 1.1, .35, 0, 1), 'wheel_stop': (1.8, .1, .15, 0, 0), 'bollard': (.2, 1.0, .2, 0, 1),
 # above
 'folding_chair': (.45, .85, .5, 0, 1), 'air_handler': (3.2, 2.0, 1.6, 0, 1), 'lift_machine': (1.4, 1.3, 1.1, 0, 1), 'control_cabinet': (1.0, 2.0, .5, 0, 1), 'ladder_fixed': (.5, 3.0, .15, 1, 0), 'ladder_fold': (.55, .3, 1.2, 1, 0), 'hatch_house': (1.4, 1.0, 1.4, 0, 1), 'vent_cowl': (.8, 1.1, .8, 0, 1), 'roof_condenser': (2.6, 1.6, 1.2, 0, 1),
}
# parts of a new type that stop a person, where it is not the full box: [cx, cy, cz, w, h, d]
NEW_COLLIDERS = {'cubicle_front': [[-.41, 1.0, 0, .18, 2.0, .04], [.41, 1.0, 0, .18, 2.0, .04]], 'shower': [[-.455, 1.05, 0, .04, 2.1, .95], [.455, 1.05, 0, .04, 2.1, .95], [0, .06, 0, .95, .12, .95]], 'play_tent': [[0, .7, -.6, 1.3, 1.4, .1], [-.6, .7, 0, .1, 1.4, 1.3], [.6, .7, 0, .1, 1.4, 1.3]],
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
 'restrooms': [('drinking_fountain', 7.36, 13.1, -90, {}), ('cleaning_plan', 10.4, 14.05, 0, HI(1.4)), ('trash_bin', 7.42, 13.8, -90, {}), ('wet_floor_sign', 13.6, 13.5, 160, {})],
 'wc_g_men': [('basin_row', 7.41, 15.1, -90, {}), ('mirror_long', 7.14, 15.1, -90, HI(1.05)), ('towel_dispenser', 7.2, 14.37, -90, HI(1.25)), ('hand_dryer', 10.78, 15.9, 90, HI(1.15)), ('trash_bin', 10.55, 14.75, 90, {})]
    + stalls(None, 7.12, 8.82, (15.98, 17.0, 18.02, 19.86), -1) + rep('urinal', (10.7,), (16.9, 17.7, 18.5), 90, h=.5),
 'wc_g_access': [('wc_pan', 11.75, 16.5, 0, {}), ('grab_rail', 11.17, 16.4, -90, HI(.75)), ('grab_rail', 12.35, 16.93, 0, HI(.75)), ('basin_small', 12.83, 15.9, 90, {}), ('mirror_long', 13.06, 15.9, 90, HI(1.0)), ('baby_change', 13.01, 14.95, 90, HI(.9)), ('towel_dispenser', 11.19, 15.0, -90, HI(1.2))],
 'wc_g_women': [('basin_row', 16.59, 15.15, 90, {}), ('basin_row', 16.59, 16.65, 90, {}), ('mirror_long', 16.86, 15.15, 90, HI(1.05)), ('mirror_long', 16.86, 16.65, 90, HI(1.05)), ('hand_dryer', 13.42, 15.6, -90, HI(1.15)), ('towel_dispenser', 13.39, 16.4, -90, HI(1.25)), ('trash_bin', 13.62, 17.2, -90, {})]
    + [('cubicle_panel', x, 19.03, 90, dict(w=1.7)) for x in (14.21, 15.1, 15.99)] + [('cubicle_front', x, 18.18, 0, dict(w=.89)) for x in (13.77, 14.655, 15.545, 16.435)] + [('wc_pan', x, 19.5, 0, {}) for x in (13.77, 14.655, 15.545, 16.435)],
 'janitor_g': [('mop_sink', 16.56, 13.6, 90, {}), ('shelf_cleaning', 16.2, 12.37, 180, {}), ('mop_bucket', 15.72, 13.72, 20, {})],
 'svc_g_n': [('cage_trolley', -16.0, -26.5, 180, {}), ('cage_trolley', -15.1, -26.5, 180, {}), ('pallet_boxes', -8.4, -26.4, 180, {}), ('rack_rail', -5.6, -26.5, 180, {}), ('trash_bin', 11.0, -26.55, 180, {}), ('hand_truck', 11.8, -26.5, 180, {}), ('cage_trolley', 20.4, -26.5, 180, {}), ('pallet_boxes', 22.0, -26.4, 180, {}), ('box_carton', 22.9, -26.6, 170, {})],
 'toys_stock': rep('shelf_metal', (-.1, 1.5, 6.5, 8.1), (-32.6,), 180) + [('shelf_metal', -.62, -30.0, -90, {}), ('shelf_metal', -.62, -28.4, -90, {}), ('shelf_metal', 8.62, -30.8, 90, {}), ('pallet_boxes', 6.9, -28.3, 90, {}), ('ball_bin', 1.2, -29.9, 20, {}), ('hand_truck', 8.5, -29.4, 90, {}), ('box_carton', 3.0, -31.8, 30, {}), ('box_carton', 3.02, -27.6, 0, dict(door='d_toysstock'))],
 'staff_room': [('lockers_row', 17.6, -32.6, 180, dict(hide='hide_staff_locker')), ('lockers_row', 15.9, -32.6, 180, {}), ('kitchen_counter', 9.5, -31.4, -90, {}), ('fridge_home', 9.5, -29.9, -90, {}), ('staff_table', 11.9, -30.6, 90, {}), ('sofa', 12.4, -32.42, 180, {}), ('corkboard', 18.86, -28.2, 90, HI(1.2)), ('clock_wall', 9.16, -28.4, -90, HI(2.1)), ('desk_office', 17.0, -30.9, 0, {}), ('office_chair', 17.0, -30.1, 180, {})]
    + [('cafe_chair', x, z, q, {}) for x, z, q in ((11.2, -31.0, -90), (11.2, -30.1, -90), (12.6, -31.0, 90), (12.6, -30.1, 90))],
 'home_stairs': [('set_sign', -23.6, -24.6, 180, {})],
 'svc_f_n': [('rolled_carpet', -16.4, -26.6, 0, {}), ('rolled_carpet', -16.4, -26.24, 0, {}), ('popcorn_machine', -22.6, -26.45, 180, {}), ('cage_trolley', -20.6, -26.5, 180, {}), ('foam_blocks', -5.4, -26.3, 180, {}), ('trash_bin', 1.2, -26.55, 180, {}), ('arcade_1', 13.2, -26.4, 180, {}), ('arcade_2', 14.2, -26.4, 180, {}), ('pallet_boxes', 22.4, -26.4, 180, {}), ('cage_trolley', 26.2, -26.5, 180, {})],
 'wc_f': [('drinking_fountain', 14.6, 15.36, 180, {}), ('cleaning_plan', 11.2, 17.05, 0, HI(1.4)), ('trash_bin', 14.55, 16.8, 90, {})],
 'wc_f_men': [('basin_row', 7.41, 18.2, -90, {}), ('mirror_long', 7.14, 18.2, -90, HI(1.05)), ('hand_dryer', 7.22, 19.3, -90, HI(1.15)), ('trash_bin', 7.45, 17.62, -90, {})] + rep('urinal', (10.7,), (19.4, 20.2, 21.0), 90, h=.5) + stalls(None, 7.12, 8.82, (19.9, 20.9, 21.9, 23.86), -1),
 'wc_f_women': [('basin_row', 11.41, 19.6, -90, {}), ('basin_row', 11.41, 21.1, -90, {}), ('mirror_long', 11.14, 19.6, -90, HI(1.05)), ('mirror_long', 11.14, 21.1, -90, HI(1.05)), ('hand_dryer', 11.22, 22.4, -90, HI(1.15)), ('trash_bin', 11.45, 23.4, -90, {})] + stalls(None, 13.18, 14.88, (18.9, 19.9, 20.9, 21.9, 22.9), 1),
 'wc_f_access': [('wc_pan', 7.75, 16.7, 0, {}), ('grab_rail', 7.17, 16.6, -90, HI(.75)), ('basin_small', 7.4, 15.55, -90, {}), ('mirror_long', 7.14, 15.75, -90, HI(1.0)), ('baby_change', 8.5, 15.19, 180, HI(.9))],
 'first_aid': [('hospital_bed', 23.2, 21.3, -90, {}), ('hospital_bed', 23.2, 18.6, -90, {}), ('iv_stand', 22.5, 20.2, -90, {}), ('desk_office', 26.9, 19.4, 90, {}), ('office_chair', 26.1, 19.4, -90, {}), ('shelf_lostfound', 25.0, 23.62, 0, {}), ('filing_cabinet', 27.4, 21.6, 90, {}), ('corkboard', 27.86, 19.4, 90, HI(1.3)), ('basin_small', 24.6, 15.36, 180, {}), ('poster_safety', 22.15, 16.6, -90, HI(1.2)), ('cafe_chair', 23.0, 15.6, 180, {})],
 'home_floor': [
    ('bed_double', -17.2, -50.8, 180, {}), ('nightstand', -18.35, -51.6, 180, {}), ('nightstand', -16.05, -51.6, 180, {}), ('lamp_table', -18.35, -51.6, 180, HI(.52, lamp=1)), ('dresser', -17.2, -46.84, 0, {}), ('mirror_stand', -15.0, -51.4, 160, {}),
    ('bed_double', -17.3, -45.33, 180, dict(hide='hide_bed_2')), ('nightstand', -18.45, -46.15, 180, {}), ('lamp_table', -18.45, -46.15, 180, HI(.52, lamp=2)), ('wardrobe', -19.2, -42.9, -90, {}), ('bench', -17.3, -43.7, 0, {}),
    ('wardrobe_slat', -5.41, -45.3, 90, dict(hide='hide_wardrobe_3')), ('wardrobe_slat', -5.41, -43.2, 90, {}), ('mirror_stand', -11.3, -46.0, -135, {}), ('ottoman', -9.6, -43.9, 0, {}), ('shoe_shelf', -10.0, -46.26, 180, {}), ('dresser', -11.7, -41.95, -90, {}), ('lamp_table', -11.7, -41.95, -90, HI(.93, lamp=3)),
    ('bathtub', -9.2, -51.5, 180, {}), ('shower', -6.3, -51.4, 180, dict(hide='hide_shower')), ('wc_pan', -11.2, -51.5, 180, {}), ('basin_home', -10.6, -46.82, 0, {}), ('basin_home', -9.8, -46.82, 0, {}), ('mirror_wall_home', -10.2, -46.58, 0, HI(1.1, lamp=4)),
    ('kitchen_island', -28.1, -44.0, 0, dict(cover='hide_isle')), ('kitchen_counter', -30.58, -44.6, -90, {}), ('kitchen_counter', -30.58, -42.7, -90, {}), ('stove', -30.55, -46.05, -90, {}), ('fridge_home', -26.4, -46.05, 180, {}), ('stool', -28.6, -43.2, 0, {}), ('stool', -27.6, -43.2, 0, {}), ('lamp_table', -28.1, -44.0, 0, HI(1.9, lamp=5)),
    ('bunk_bed', -23.9, -50.9, 180, {}), ('bunk_bed', -21.1, -50.9, 180, {}), ('nightstand', -22.5, -51.65, 180, {}), ('lamp_table', -22.5, -51.65, 180, HI(.52, lamp=6)), ('rug_play', -22.5, -48.2, 0, {}), ('dresser', -20.6, -46.84, 0, {}),
    ('sofa_corner', -28.4, -30.15, 0, dict(cover='hide_sofa')), ('armchair', -30.3, -31.2, -90, {}), ('tv_bench', -29.7, -32.7, 180, {}), ('crt_tv', -29.7, -32.7, 180, HI(.45)), ('bookcase', -25.0, -27.32, 0, {}), ('bookcase', -26.0, -27.32, 0, {}), ('lamp_table', -30.5, -29.9, 0, HI(.0, lamp=7)),
    ('dining_table', -27.5, -36.0, 0, dict(hide='hide_dining')), ('lamp_table', -27.5, -36.0, 0, HI(1.7, lamp=8)), ('dresser', -30.6, -36.0, -90, {}), ('bookcase', -24.32, -36.6, 90, {}),
    ('desk_home', -20.23, -44.7, 90, {}), ('office_chair', -20.95, -44.7, -90, {}), ('bookcase', -24.4, -46.24, 180, {}), ('bookcase', -20.6, -46.24, 180, {}), ('lamp_table', -20.2, -45.2, 90, HI(.76, lamp=9)), ('armchair', -24.6, -41.9, -60, {}),
    ('armchair', -7.1, -37.45, 180, dict(cover='hide_parlour')), ('sofa', -9.8, -33.62, 0, {}), ('dresser', -5.38, -35.6, 90, {}), ('crt_tv', -5.4, -35.6, 90, HI(.93)), ('rug_persian', -8.4, -35.4, 90, {}), ('nightstand', -8.35, -33.45, 0, {}), ('lamp_table', -8.35, -33.45, 0, HI(.52, lamp=10)), ('bookcase', -11.76, -34.6, -90, {}),
    ('garden_shed', -29.8, -51.0, 180, dict(hide='hide_garden')), ('garden_table', -27.2, -47.9, 0, {}), ('cafe_chair', -28.1, -47.9, -90, {}), ('cafe_chair', -26.3, -47.9, 90, {}), ('planter_snake', -26.0, -51.5, 180, {}), ('planter_box', -27.4, -51.45, 180, {}), ('lamp_table', -27.2, -47.9, 0, HI(.74, lamp=13)),
    ('desk_home', -17.3, -38.52, 180, {}), ('gaming_chair', -17.3, -37.75, 0, {}), ('bed_single', -14.72, -37.75, 180, dict(hide='hide_bed_14')), ('nightstand', -15.6, -38.62, 180, {}), ('lamp_table', -17.75, -38.55, 180, HI(.76, lamp=14)), ('closet_home', -18.42, -35.0, -90, dict(hide='hide_closet_14')), ('bookcase', -16.6, -33.28, 0, {}), ('poster_band', -18.9, -37.4, -90, HI(1.2)),
    ('washer', -11.56, -32.4, -90, {}), ('washer', -11.56, -31.72, -90, {}), ('freezer_chest', -10.9, -27.5, 0, {}), ('shelf_metal', -9.2, -27.4, 0, {}), ('laundry_hamper', -5.45, -31.2, 90, {}), ('lamp_table', -11.6, -32.4, -90, HI(.86, lamp=18)), ('ladder_fold', -7.0, -29.0, 0, HI(4.1)),
    ('rack_rail', -16.5, -27.58, 0, dict(hide='hide_coats_19')), ('bench', -18.55, -30.6, -90, {}), ('mirror_stand', -18.5, -28.4, -90, {}), ('shoe_shelf', -14.32, -32.3, 90, {}), ('dresser', -16.6, -32.62, 180, {}), ('lamp_table', -16.6, -32.62, 180, HI(.93, lamp=19)),
    ('set_sign', -14.35, -27.5, -30, {}), ('set_sign', -24.4, -39.4, 0, {}), ('set_sign', -11.7, -39.35, 0, {}), ('banner_last_day', -21.5, -39.2, 0, HI(2.4)), ('counter_shop', -21.6, -38.0, 0, {}), ('register', -21.6, -38.0, 0, HI(.98))]
    + [('cafe_chair', x, z, q, dict(seat='dining')) for x in (-28.3, -27.5, -26.7) for z, q in ((-36.85, 180), (-35.15, 0))],
 'home_beds': [
    ('play_tent', -4.2, -45.35, -90, dict(hide='hide_kids_tent')), ('bed_single', -.72, -45.3, 180, {}), ('party_table', -3.5, -42.9, 0, {}), ('chair_kid', -3.5, -43.5, 180, {}), ('rug_play', -2.4, -44.4, 0, {}), ('dresser', -1.35 + .9, -42.7, 90, {}), ('lamp_table', -.4, -42.7, 90, HI(.93, lamp=11)),
    ('loft_bed', .72, -45.3, 180, dict(hide='hide_loft')), ('desk_home', .5, -42.6, -90, {}), ('chair_kid', 1.15, -42.6, 90, {}), ('armchair', 4.4, -45.6, 135, {}), ('bookcase', 4.72, -43.4, 90, {}), ('lamp_table', .45, -42.2, -90, HI(.76, lamp=12)),
    ('bed_double', -2.2, -50.8, 180, dict(hide='hide_guest')), ('nightstand', -3.35, -51.6, 180, {}), ('lamp_table', -3.35, -51.6, 180, HI(.52, lamp=15)), ('dresser', -4.0, -46.84, 0, {}),
    ('cot', 8.35, -45.4, 90, {}), ('armchair', 5.65, -45.7, -135, {}), ('dresser', 8.62, -43.2, 90, {}), ('lamp_table', 8.62, -43.2, 90, HI(.93, lamp=16)), ('plush_bear', 6.2, -42.0, 20, {}),
    ('cinema_seats', 5.1, -49.45, 0, dict(cover='hide_home_seats')), ('cinema_seats', 5.1, -48.0 + .55, 0, {}), ('tv_bench', 5.1, -51.6, 180, {}), ('living_window', 5.1, -51.78, 180, HI(.5)), ('speaker_tower', 3.6, -51.6, 180, {}), ('speaker_tower', 6.6, -51.6, 180, {}), ('popcorn_machine', 8.5, -47.2, 90, {}), ('lamp_table', 8.6, -51.6, 180, HI(.0, lamp=17)),
    ('tape_outline', -1.4, -37.5, 0, dict(lamp=20)), ('set_sign', .9, -38.5, 0, {}), ('set_sign', 8.5, -39.4, 60, {})],
 'home_stock': rep('pallet_rack', (-3.2, -.4), (-35.3,), 180) + [('pallet_rack', -4.3, -32.2, -90, {}), ('pallet_rack', -4.3, -29.3, -90, {}), ('mattress_stack', 2.9, -35.0, 180, {}), ('pallet_rack', -.6, -31.4, 90, {}), ('box_furniture', 7.6, -30.5, 90, dict(hide='hide_home_stock')), ('box_furniture', 8.3, -29.3, 80, {}), ('box_furniture', 7.9, -31.9, 95, {}), ('hand_truck', 8.4, -34.6, 90, {}), ('pallet_boxes', 2.6, -27.75, 0, {})],
 'svc_b_n': [('rack_rail', -28.6, -26.5, 180, {}), ('mannequin_crate', -30.4, -25.6, -90, {}), ('cage_trolley', -16.2, -26.5, 180, {}), ('laundry_hamper', -15.0, -26.45, 180, {}), ('rack_rail', -5.4, -26.5, 180, {}), ('dress_form', -4.0, -26.5, 180, {}), ('road_case', 5.6, -26.5, 180, {}), ('studio_light', 7.2, -26.4, 180, {})],
 'workshop': [('industrial_washer', -22.35, -30.2, -90, {}), ('industrial_washer', -22.35, -31.3, -90, {}), ('industrial_washer', -22.35, -32.4, -90, {}), ('laundry_hamper', -20.5, -33.5, 180, dict(hide='hide_hamper')), ('laundry_hamper', -21.6, -33.75, 170, {}), ('steam_press', -18.6, -34.4, 180, {}), ('sewing_table', -15.6, -34.5, 180, {}), ('stool', -15.6, -33.85, 0, {}),
    ('workbench', -12.4, -34.45, 180, {}), ('workbench', -9.8, -34.45, 180, {}), ('staff_table', -9.6, -30.7, 90, {}), ('mannequin_torso', -9.6, -30.7, 0, HI(.75)), ('shelf_mannequin', -5.45, -33.0, 90, {}), ('shelf_mannequin', -5.45, -31.0, 90, {}), ('shelf_metal', -5.42, -28.7, 90, {}), ('dress_form', -13.0, -28.2, 30, {}), ('dress_form', -15.8, -30.9, -20, {}), ('rack_rail', -15.4, -28.0, 0, {}), ('clothes_heap', -19.4, -29.0, 0, {})],
 'costume_store': [('garment_rail_long', 7.5, -34.6, 180, dict(hide='hide_costume')), ('garment_rail_long', 3.4, -34.6, 180, {}), ('garment_rail_long', 7.5, -32.7, 180, {}), ('garment_rail_long', 3.4, -32.7, 180, {}), ('garment_rail_long', 7.5, -29.4, 180, {}), ('shelf_metal', -.62, -35.4, -90, {}), ('shelf_metal', -.62, -33.8, -90, {}), ('shelf_metal', -.62, -31.0, -90, {}), ('wardrobe', 10.45, -30.6, 90, {}), ('sewing_table', 1.5, -36.5, 180, {}), ('mirror_stand', 10.4, -36.3, 135, {}), ('costume_peeky', .2, -29.0, -60, {})],
 'trailer': [('mannequin_crate', 1.56, z, -90, {}) for z in (25.4, 26.6, 27.8, 29.0, 30.2, 31.4, 32.6)] + [('crate_open', 2.2, 36.2, 0, dict(crate=8))],
 'svc_b_e': [('pallet_boxes', 23.6, -1.4, 180, {}), ('barrel', 25.0, -1.55, 180, {}), ('barrel', 25.65, -1.5, 180, {}), ('shelf_metal', 27.6, -1.6, 180, {})],
 'park_lobby': [('vending_machine', 32.6, -3.42, 180, {}), ('pay_machine', 34.6, -3.55, 180, {}), ('bench', 34.4, 3.5, 0, {}), ('mall_map', 32.6, 3.6, 0, {}), ('trash_bin', 36.4, -3.5, 180, {}), ('payphone', 36.0, 3.76, 0, HI(.72))],
 'car_park': [('wagon', 62.05, 8.6, 90, dict(hide='hide_boot', hides=['hide_boot', 'hide_under_car'])), ('car_tarp', 57.0, -10.0, 90, dict(hide='hide_tarp')), ('pay_machine', 41.4, 13.75, 0, {}), ('barrier_post', 42.35, 15.6, 0, {}), ('barrier_post', 45.5, 15.6, 0, {}), ('stool', 39.5, 15.3, 0, {}), ('road_case', 40.0, 14.8, 0, {}), ('trash_bin', 37.5, -2.2, -90, {}), ('trash_bin', 76.2, -13.4, 90, {}), ('traffic_cone', 47.2, 18.2, 0, {}), ('traffic_cone', 48.6, 17.4, 0, {}), ('wire_spool', 72.5, 17.0, 20, {}), ('pallet_wrapped', 71.2, -17.6, 0, {}), ('pallet_wrapped', 72.6, -17.5, 8, {})]
    + [('bollard', 38.2, z, 0, {}) for z in (-1.7, 1.7)],
 'ew_street': [('bench_sheeted', 42.0, 1.8, 0, dict(hide='hide_sheet_1')), ('tall_sheeted', 51.6, -2.0, 180, dict(hide='hide_sheet_2')), ('bench_sheeted', 60.0, 1.8, 0, dict(hide='hide_sheet_3')), ('tall_sheeted', 67.0, -1.9, 180, dict(hide='hide_sheet_4')), ('planter_box', 35.0, 1.5, 0, dict(cover='hide_ew_planter')), ('planter_palm', 46.5, -1.6, 0, {}), ('planter_palm', 64.2, 1.6, 0, {}), ('planter_box', 71.5, 1.6, 0, {}), ('gumball_machine', 38.0, 3.6, 0, {}), ('mall_map', 33.2, -3.5, 180, {}), ('hoarding_poster', 31.13, 2.4, -90, HI(1.0))],
 'ew_court': [('fountain_rim', 54.6 + 2.2 * math.sin(math.radians(a)), 10.3 - 2.2 * math.cos(math.radians(a)), a + 180 if a % 90 else (180 if a == 0 else a + 180), dict(rot=-a)) for a in (45, 90, 135, 180, 225, 270, 315)]
    + [('fountain_bowl', 54.6, 11.0, 0, dict(cover='hide_fountain')), ('table_long', 49.7, 9.2, 90, {}), ('planter_fern', 47.8, 13.2, 0, {}), ('planter_palm', 59.4, 12.4, 0, {}), ('planter_box', 58.9, 5.9, 0, {}), ('candle_stand', 49.7, 12.6, 0, {})]
    + [('food_chair', x, z, q, dict(seat='table')) for x, q in ((48.85, -90), (50.55, 90)) for z in (8.1, 8.85, 9.6, 10.35)],
 'ew_salon': [('counter_shop', 39.2, -6.6, 0, {}), ('register', 39.8, -6.6, 0, HI(.98)), ('dryer_chair', 34.0, -6.85, 90, {}), ('dryer_chair', 34.0, -8.0, 90, dict(hide='hide_salon_dryer')), ('dryer_chair', 34.0, -9.15, 90, {}), ('salon_station', 42.7, -6.6, 90, {}), ('salon_station', 42.7, -10.0, 90, {}), ('salon_station', 42.7, -12.0, 90, {}), ('salon_chair', 41.7, -10.0, -90, {}), ('salon_chair', 41.7, -12.0, -90, {}), ('salon_chair', 41.7, -6.6, -90, {}),
    ('backwash', 36.0, -12.5, 0, dict(cover='hide_salon_basin')), ('backwash', 37.1, -12.5, 0, {}), ('sewing_table', 37.0, -10.75, 0, {}), ('stool', 36.2, -10.0, 0, {}), ('lamp_table', 37.3, -10.8, 0, HI(.75)), ('bed_single', 32.0, -14.7, 180, {}), ('dresser', 33.2, -15.6, 180, {}), ('wig_stand', 33.2, -15.6, 180, HI(.93)), ('sofa', 33.0, -4.7, 0, {}), ('shelf_metal', 42.55, -15.3, 90, {}), ('kitchen_counter', 31.5, -12.2, -90, {})],
 'ew_portrait': [('counter_shop', 45.3, -6.4, -90, dict(cover='hide_portrait_desk')), ('portrait_frames', 43.15, -10.6, -90, HI(.9)), ('photo_backdrop', 49.4, -13.9, 180, dict(hide='hide_backdrop')), ('portrait_camera', 49.4, -9.2, 0, {}), ('studio_light', 47.0, -10.9, -150, {}), ('studio_light', 51.9, -10.9, 150, {}), ('stool', 46.7, -12.9, 0, {}), ('sofa', 51.9, -5.0, 0, {}), ('shelf_metal', 52.6, -13.0, 90, {}), ('mirror_stand', 52.4, -8.0, 90, {})],
 'ew_pets': [('fish_tank', 53.45, -10.2, -90, {}), ('counter_shop', 55.75, -7.4, -90, dict(cover='hide_pets_till')), ('kennel_row', 64.3, -14.6, 90, dict(hide='hide_kennel')), ('kennel_row', 64.3, -13.4, 90, {}), ('kennel_row', 64.3, -12.2, 90, {}), ('gondola_toys', 57.2, -12.2, 90, {}), ('gondola_toys', 57.2, -14.0, 90, {}), ('pet_pen', 62.2, -7.6, 0, {}), ('pet_pen', 62.2, -9.6, 0, {}), ('shelf_metal', 53.5, -13.6, -90, {}), ('shelf_metal', 53.5, -15.2, -90, {})],
 'ew_travel': [('desk_office', 67.4, -9.4, 0, {}), ('desk_office', 70.0, -9.4, 0, dict(cover='hide_travel')), ('desk_office', 72.6, -9.4, 0, {}), ('office_chair', 67.4, -10.2, 180, {}), ('office_chair', 72.6, -10.2, 180, {}), ('cafe_chair', 67.4, -8.5, 0, {}), ('cafe_chair', 70.0, -8.5, 0, {}), ('cafe_chair', 72.6, -8.5, 0, {}), ('brochure_rack', 65.35, -7.0, -90, {}), ('brochure_rack', 65.35, -9.0, -90, {}), ('brochure_rack', 74.65, -8.0, 90, {}), ('filing_cabinet', 66.0, -15.4, 180, {}), ('filing_cabinet', 66.6, -15.4, 180, {}), ('sofa', 74.4, -12.6, 90, {})],
 'ew_end': [('planter_palm', 79.6, 9.6, 0, {}), ('bench_sheeted', 76.0, 9.2, -90, {}), ('trash_bin', 80.5, 1.6, 90, {}), ('escalator_sign', 80.4, -1.6, 0, {}), ('mall_map', 80.55, 3.2, 90, {})],
 'ew_rear': [('pallet_boxes', 36.0, -18.4, 180, {}), ('cage_trolley', 42.0, -18.5, 180, {}), ('trash_bin', 50.6, -18.55, 180, {}), ('shelf_metal', 63.4, -18.6, 180, {}), ('boxes_stack', 66.0, -18.6, 180, {})],
 'ew_link': [('pallet_wrapped', 33.4, -24.0, 90, {}), ('hand_truck', 33.6, -22.6, 90, {})],
 'cat_ring': [('folding_chair', 6.4, 7.0, 0, dict(watch='fountain')), ('folding_chair', 11.0, -6.2, 135, dict(watch='camp')), ('folding_chair', 12.3, 11.0, 180, dict(watch='toilets')), ('popcorn_bucket', 6.85, 7.1, 0, {}), ('popcorn_bucket', 11.1, -5.6, 0, {}), ('popcorn_bucket', 12.35, 11.5, 0, {})],
 'cat_home': [('folding_chair', -14.2, -35.6, 90, dict(watch='home')), ('popcorn_bucket', -14.4, -36.2, 0, {})],
 'plant': [('lift_machine', 22.2, -3.4, 0, {}), ('control_cabinet', 20.6, -7.6, 180, {}), ('control_cabinet', 21.7, -7.6, 180, {}), ('air_handler', 26.8, -4.6, 90, {}), ('air_handler', 26.8, 4.8, 90, {}), ('ladder_fixed', 24.0, 5.1, 0, {}), ('air_handler', 17.0, 5.6, 0, {}), ('toolbox', 21.2, 3.4, 20, {}), ('mop_bucket', 15.0, -7.2, 0, {})],
 'roof': [('hatch_house', 24.0, 4.6, 180, {}), ('roof_condenser', 28.0, -6.0, 0, {}), ('roof_condenser', 28.0, -2.4, 0, {}), ('vent_cowl', 18.0, -9.0, 0, {}), ('vent_cowl', 12.6, -9.0, 0, {}), ('vent_cowl', -11.0, 8.0, 0, {}), ('vent_cowl', -11.0, -8.0, 0, {}), ('vent_cowl', 21.0, 11.5, 0, {})],
}
# things of today's rooms that stood where a door opens now, or on the wrong side of a hiding place: id: (x, z, yaw) or None (taken away). Filled by hand after check_layout.py names them
PROP_MOVES = {}
# doors one can see but not open: leaf without a handle, papered or boarded. The wall behind is whole. id: (storey, x, z, yaw it faces, w, h, look, room, note)
FRONTS = {
 'front_meter': ('G', 28, -27, 180, 1.0, 2.1, 'steel leaf, no handle, DANGER 400 V', 'meter_room', 'utility company opens it from its own side'),
 'front_mgmt': ('F', 18, 15, 0, 1.0, 2.1, 'wooden leaf, brown paper inside, four screw holes where the plate was', 'mgmt', 'Centre Management moved out in March'),
 'front_keys': ('G', 43, 4, 0, 3.0, 2.6, 'rusted roller shutter, window beside it full of keys', 'ew_keys', 'look only'),
 'front_bank': ('G', 68, 4, 0, 2.4, 3.0, 'stone front, brass letters gone, night safe welded', 'ew_bank', 'look only'),
 'front_vacant_e': ('G', 34.5, 4, 0, 6.0, 3.2, 'boards, SPACE TO LET', 'ew_vacant', 'look only'),
 'front_shop_a': ('G', -12, 12, 0, 6.0, 3.2, 'papered glass, ghost of old letters', 'closed_shop_a', 'as today'), 'front_shop_b': ('G', 24, 12, 0, 6.0, 3.2, 'papered glass, ghost of old letters', 'closed_shop_b', 'as today'),
 'front_hoist_f': ('F', -9, 22.75, 180, 1.2, 1.4, 'goods hoist, hatch half up, hand lamp burning far below', 'food_court', 'sound and light only: tape 7 is heard through it'),
 'front_hoist_b': ('B', -9, 22.75, 180, 1.2, 1.4, 'goods hoist, hatch shut', 'loading', 'dead since 2008'),
}
# ways out that belong to the closed parts, sheeted in steel by Halvorsen Site Services. No prompt, no sign above them any more
SEALED = {
 'east_entrance': ('G', 81, 6, 90, 5.0, 3.0, 'steel sheets, stencil HSS 1/3', 'closed with the East Wing, 2019'), 'yard_door': ('G', 34, -22.8, 90, 1.0, 2.1, 'steel sheet, stencil HSS 2/3', 'yard is a building site'),
 'park_ramp': ('B', 45.5, 20, 0, 6.0, 3.0, 'grey block wall, painted over, HEADROOM 2.1 still above it', 'ramp walled up, 2019'), 'roof_ladder': ('R', 34, 12, -90, .6, 1.1, 'gap in the parapet, four bolts', 'outside ladder taken down 2019'),
}
