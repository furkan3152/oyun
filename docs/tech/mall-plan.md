# The larger mall: plan, data, checks

Owner of this file: mall architect. Source: `tools/world/layout_next.py`. Proof: `tools/world/check_layout.py` (the building) and `tools/world/walk_night.py` (the night on it, and this file against it). Story side: `14-night-map.md` (geography) and `02-beat-sheet.md` section 0.9 (anchor names).

**State.** The plan is complete as data and passes its own check. It is **not** the plan the game loads. `tools/world/layout.py` and `game/Assets/StreamingAssets/layout.json` are untouched. The new file must not be copied over the old one before the code changes marked **blocks** in section 6 are in: today 77 rooms make `LightRig` throw (64 is its limit).

**What the check proves and what it does not.** It proves geometry: floor, doors, reach, distances, and that three programmed players get through the night in time. Nobody has walked this mall in the game, nothing is baked, and no fear was measured. The safety rules are common North American practice written down from memory, not a permit calculation.

## 1. Commands

```bash
cd /home/user/oyun
nice -n 10 python3 -B tools/world/layout_next.py                       # writes the JSON (about 5 s)
nice -n 10 python3 -B tools/world/check_layout.py                      # full check, ends with "N things checked, 0 wrong"
nice -n 10 python3 -B tools/world/check_layout.py --quick              # without the slow distance tables
nice -n 10 python3 -B tools/world/check_layout.py --draw --plans DIR   # only draws plan_<S>.png and safety_<S>.png
nice -n 10 python3 -B tools/world/walk_night.py                        # three players walk the night; ends with "N promises, 0 broken"
nice -n 10 python3 -B tools/world/walk_night.py --docs                 # the same, and compares 02, 14 and this file with the plan
nice -n 10 python3 -B tools/world/walk_night.py --write                # puts the facts of the plan into the tables of the three files, then compares
```

The plan is written to `game/Assets/StreamingAssets/layout.json`; `tools/world/layout_next.json` is the same file for the tools. Plans and the cache of measured ways go to the work folder `/tmp/ow-work/malllogic/`, which can be cleared: the commands above make them again.

Change the plan in `layout_next.py` only, then build, `check_layout.py`, `walk_night.py --write`. The build is deterministic. Tables between `<!-- plan:NAME -->` and `<!-- /plan -->` belong to the tool, everything else to people.

`walk_night.py` reads walking, running and crouching speed, lungs, the boss's pace and reach, how long he peeks and the pace of the mannequins out of the game's code, so a change there shows up here. Its assumptions about people (how long they look round, how fast their hands are, how a lost one strays) stand at the top of the file under `ENTER` and `MANNER`.

Axes as before: x east, y up, **z south**, metres. yaw 0 looks north, 90 west, 180 south, -90 east. Storeys: B -5, G 0, F +5 as before; new **C** +10 (above the ceilings, 2.4 m high) and **R** +13 (roof).

## 2. Numbers

<!-- plan:numbers -->
|  | today | larger mall |
|---|---|---|
| Rooms | 35 | 77 (70 can be entered, 7 closed units) |
| Indoor floor | 8,301 m2 | 14,251 m2 |
| Doors | 40 | 91 |
| Hiding places to enter | 14 | 81 (45 good, 36 poor), 12 kinds |
| Cover to crouch behind | not listed | 49 |
| Anchors | 134 | 280 (49 of them cover) |
| Props | 1,582 | 2,131 |
| Prop types without a model |  | 95 |
| Cameras on the console | 14 | 25 |
<!-- /plan -->

Safety equipment: 153 exit signs, 27 call points, 28 hose reels, 78 extinguishers, 16 evacuation plans, 325 detectors, 66 speakers, 26 drains.

<!-- plan:districts -->
| District | Rooms to enter | m2 | Hiding places to enter | Cover |
|---|---|---|---|---|
| 1 Ground street | 9 | 1993 | 3 | 4 |
| 2 Ground shops | 4 | 786 | 12 | 7 |
| 3 Back of house | 5 | 465 | 1 | 0 |
| 4 Upper street | 15 | 3035 | 14 | 6 |
| 5 Bellamy's Home | 4 | 1060 | 17 | 6 |
| 6 Service level | 16 | 2950 | 15 | 9 |
| 7 Studio 1996 | 1 | 286 | 3 | 5 |
| 8 Chapel | 1 | 196 | 0 | 0 |
| 9 East Wing | 8 | 1338 | 10 | 11 |
| 10 Level P | 3 | 1852 | 6 | 1 |
| 11 Above and roof | 4 | 3916 | 0 | 0 |
<!-- /plan -->

Areas here are gross (corner to corner, holes and cubicles included); district 11 counts the whole space above the ceilings, of which only the walkways can be walked.

## 3. Rooms

"Night": *open*; *gap* = grille left 1.1 m up; *way* = shut at closing time, opens through a task or from behind; *shut* = never.

<!-- plan:rooms -->
| Id | Storey | Rect x0, z0, x1, z1 | Name | Unit | Hours | Circuit | Night |
|---|---|---|---|---|---|---|---|
| `concourse_g` | G | -31, -12, 31, 12 | Ground street |  | every day 10 to 9 | main | open |
| `bellamys` | G | -31, -24, -9, -12 | Bellamy's, ladies and coats | G1 | every day 10 to 9 | shop_bellamys | gap |
| `fitting` | G | -31, -24, -24, -18 | Bellamy's fitting rooms | G1 | every day 10 to 9 | shop_bellamys | open |
| `toy_kingdom` | G | -9, -24, 11, -12 | Toy Kingdom | G2 | every day 10 to 9 | shop_toy_kingdom | way |
| `volthouse` | G | 11, -24, 31, -12 | VoltHouse | G3 | every day 10 to 9 | shop_volthouse | way |
| `coffee` | G | -31, 12, -17, 20 | Bean There coffee | G4 | every day 9 to 9 | shop_coffee | open |
| `closed_shop_a` | G | -17, 12, -7, 20 | To let (was Shoe Barn) | G5 |  | main | shut |
| `entrance` | G | -7, 12, 7, 24 | Main entrance |  | every day 10 to 9 | main | open |
| `restrooms` | G | 7, 12, 17, 20 | Toilets, lobby | WC | every day 10 to 9 | night | open |
| `wc_g_men` new | G | 7, 14.2, 11, 20 | Men | WC | every day 10 to 9 | night | open |
| `wc_g_access` new | G | 11, 14.2, 13.2, 17 | Accessible, baby change | WC | every day 10 to 9 | night | open |
| `wc_g_women` new | G | 13.2, 14.2, 17, 20 | Women | WC | every day 10 to 9 | night | open |
| `janitor_g` new | G | 15.2, 12, 17, 14.2 | Cleaner's closet |  |  | main | open |
| `closed_shop_b` | G | 17, 12, 31, 20 | To let (was Carpet Corner) | G6 |  | main | shut |
| `stairs_g` | G | -36, -8, -31, 10 | West stairs, ground |  |  | night | open |
| `svc_g_n` new | G | -19, -27, 31, -24 | Rear corridor, ground |  |  | main | open |
| `toys_stock` new | G | -1, -33, 9, -27 | Toy Kingdom, stock | G2s |  | shop_toy_kingdom | open |
| `staff_room` new | G | 9, -33, 19, -27 | Staff room |  |  | main | open |
| `meter_room` new | G | 25, -33, 31, -27 | Electrical meters |  |  | main | shut |
| `home_stairs` new | G | -24, -36, -19, -24 | Bellamy's own stairs | G1 | every day 10 to 9 | shop_bellamys | open |
| `concourse_f` | F | -31, -12, 31, 12 | Upper gallery |  | every day 10 to 9 | main | open |
| `cinema_foyer` | F | -31, -16, -9, -12 | Starlite Cinema, foyer | F1 | every day 12 to 12 | shop_cinema | open |
| `cinema` | F | -31, -24, -9, -16 | Starlite Cinema, hall | F1 | every day 12 to 12 | shop_cinema | open |
| `playhouse` | F | -9, -24, 11, -12 | Peeky's Playhouse | F2 | every day 10 to 7 | shop_playhouse | gap |
| `arcade` | F | 11, -24, 31, -12 | Galaxy Arcade | F3 | every day 11 to 9 | shop_arcade | way |
| `food_court` | F | -31, 12, -3, 24 | Food court | F4 to F7 | every day 11 to 9 | main | open |
| `security` | F | -3, 12, 7, 20 | Security |  |  | main | open |
| `exit_corridor` | F | 7, 12, 28, 15 | Exit corridor |  |  | night | open |
| `exit_lobby` | F | 28, 12, 34, 20 | Emergency exit |  |  | night | open |
| `stairs_f` | F | -36, -8, -31, 10 | West stairs, upper floor |  |  | night | open |
| `svc_f_n` new | F | -26, -27, 31, -24 | Rear corridor, upper floor |  |  | main | open |
| `wc_f` new | F | 7, 15, 15, 24 | Toilets, upper floor, lobby | WC | every day 10 to 9 | night | open |
| `wc_f_men` new | F | 7, 17.2, 11, 24 | Men | WC | every day 10 to 9 | night | open |
| `wc_f_women` new | F | 11, 17.2, 15, 24 | Women | WC | every day 10 to 9 | night | open |
| `wc_f_access` new | F | 7, 15, 9.4, 17.2 | Accessible, baby change | WC | every day 10 to 9 | night | open |
| `mgmt` new | F | 15, 15, 22, 24 | Centre management |  | Mon to Fri 9 to 5 | main | shut |
| `first_aid` new | F | 22, 15, 28, 24 | First aid, lost property |  | every day 10 to 9 | night | open |
| `home_floor` new | F | -31, -52, -5, -27 | Bellamy's Home, rooms 1 to 10, 13, 14, 18, 19 | F8 | every day 10 to 9 | shop_home | open |
| `home_beds` new | F | -5, -52, 9, -36 | Bellamy's Home, rooms 11, 12, 15, 16, 17, 20 | F8 | every day 10 to 9 | shop_home | open |
| `home_stock` new | F | -5, -36, 9, -27 | Bellamy's Home, stock | F8s |  | main | open |
| `stairs_b` | B | -36, -8, -31, 10 | West stairs, below |  |  | night | open |
| `svc_west` | B | -31, -2, -11, 2 | Service corridor, west |  |  | main | open |
| `svc_n` | B | -11, -11, 11, -7 | Service corridor, north |  |  | main | open |
| `svc_s` | B | -11, 7, 11, 11 | Service corridor, south |  |  | main | open |
| `svc_w` | B | -11, -7, -7, 7 | Service corridor |  |  | main | open |
| `svc_e` | B | 7, -7, 11, 7 | Service corridor, east |  |  | main | open |
| `svc_lift` | B | 11, -2, 17, 2 | Lift lobby, below |  |  | night | open |
| `chapel` | B | -7, -7, 7, 7 | Chapel |  |  | story | open |
| `mannequin_storage` | B | -31, -24, -11, -2 | Bellamy's mannequin store | B1 |  | main | open |
| `archive` | B | -31, 2, -11, 24 | Archive |  |  | main | open |
| `studio_1996` | B | -11, -24, 11, -11 | Display studio (1996) | B2 |  | story | open |
| `generator` | B | 11, -24, 31, -2 | Generator hall |  |  | main | open |
| `boiler` | B | 11, 2, 31, 24 | Boiler room |  |  | main | open |
| `loading` | B | -11, 11, 11, 24 | Loading bay |  | deliveries 6 to 10 | main | open |
| `svc_b_n` new | B | -31, -27, 11, -24 | Backstage corridor |  |  | main | open |
| `workshop` new | B | -23, -35, -5, -27 | Display workshop and laundry | B3 |  | main | open |
| `costume_store` new | B | -1, -37, 11, -27 | Costume store | B4 |  | main | open |
| `trailer` new | B | 1.05, 24, 3.55, 37 | Trailer at dock 1 |  |  | none | open |
| `svc_b_e` new | B | 20, -2, 31, 2 | Passage to Level P |  |  | main | open |
| `park_lobby` new | B | 31, -4, 37, 4 | Level P, lift lobby |  | closed since 2019 | vending | open |
| `car_park` new | B | 37, -20, 81, 20 | Level P, parking |  | closed since 2019 | main | open |
| `ew_street` new | G | 31, -4, 75, 4 | East Wing |  | closed since 2019 | main | open |
| `ew_salon` new | G | 31, -16, 43, -4 | Shear Delight, hair | E1 | closed since 2019 | shop_ew_salon | open |
| `ew_portrait` new | G | 43, -16, 53, -4 | Say Cheese portraits | E2 | closed since 2019 | shop_ew_portrait | open |
| `ew_pets` new | G | 53, -16, 65, -4 | Paws and Claws | E3 | closed since 2019 | shop_ew_pets | open |
| `ew_travel` new | G | 65, -16, 75, -4 | One Way Travel | E4 | closed since 2019 | shop_ew_travel | open |
| `ew_vacant` new | G | 31, 4, 39, 14 | To let | E8 |  | main | shut |
| `ew_keys` new | G | 39, 4, 47, 14 | Key Bar | E7 |  | main | shut |
| `ew_court` new | G | 47, 4, 61, 14 | Fountain court |  | closed since 2019 | main | open |
| `ew_bank` new | G | 61, 4, 75, 14 | Halden Savings | E5 |  | main | shut |
| `ew_end` new | G | 75, -16, 81, 12 | East end, stairs to Level P |  | closed since 2019 | main | open |
| `ew_rear` new | G | 31, -19, 81, -16 | Rear corridor, East Wing |  |  | main | open |
| `ew_link` new | G | 31, -27, 34, -19 | Rear corridor, link |  |  | main | open |
| `cat_ring` new | C | -14, -10, 14, 15 | Walkway round the glass roof |  |  | night | open |
| `cat_home` new | C | -31, -52, 9, -10 | Walkway over the shops |  |  | night | open |
| `plant` new | C | 14, -8, 29, 8 | Lift motor room |  |  | night | open |
| `roof` new | R | -14, -12, 34, 15 | Roof |  |  | none | open |
<!-- /plan -->

Where the smaller of two overlapping rooms wins, as today (`RoomAt`): the toilets of the ground floor lie inside `restrooms`, which is their lobby now; `home_beds` and `home_floor` are one open floor.

Areas inside rooms (`areas`): the twenty rooms of Bellamy's Home with their numbers, aisles and landing, the laundry end of the workshop, the attendant's booth and others.

## 4. New ids

**Rooms:** `wc_g_men`, `wc_g_access`, `wc_g_women`, `janitor_g`, `svc_g_n`, `toys_stock`, `staff_room`, `meter_room`, `home_stairs`, `svc_f_n`, `wc_f`, `wc_f_men`, `wc_f_women`, `wc_f_access`, `mgmt`, `first_aid`, `home_floor`, `home_beds`, `home_stock`, `svc_b_n`, `workshop`, `costume_store`, `trailer`, `svc_b_e`, `park_lobby`, `car_park`, `ew_street`, `ew_salon`, `ew_portrait`, `ew_pets`, `ew_travel`, `ew_vacant`, `ew_keys`, `ew_court`, `ew_bank`, `ew_end`, `ew_rear`, `ew_link`, `cat_ring`, `cat_home`, `plant`, `roof`.

**Doors:** `d_wc_m`, `d_wc_w`, `d_wc_acc`, `d_wc_a`, `d_bell_rear`, `d_toys_rear`, `d_volt_rear`, `d_toysstock`, `d_staff`, `d_home_arch`, `d_home_rear`, `d_link_a`, `d_link_b`, `d_ew_site`, `d_ew_salon`, `d_ew_portrait`, `d_ew_pets`, `d_ew_travel`, `d_ew_salon_r`, `d_ew_portrait_r`, `d_ew_pets_r`, `d_ew_travel_r`, `d_ew_end`, `d_ew_rear_end`, `d_cin_rear`, `d_play_rear`, `d_arc_rear`, `d_home_f`, `d_homestock_f`, `d_home_stock2`, `d_closet_14`, `d_wc_f`, `d_wc_f_m`, `d_wc_f_w`, `d_wc_f_acc`, `d_firstaid`, `d_stor_n`, `d_stage`, `d_work`, `d_work2`, `d_cost`, `d_cost2`, `d_dock`, `d_lift_b_e`, `d_park_lob`, `d_boil_lob`, `d_park`, `d_stair_ew`, `d_lift_m`, `o_plant`, `o_cathome`.

**Windows:** `w_salon_l`, `w_salon_r`, `w_port_l`, `w_port_r`, `w_pets_l`, `w_pets_r`, `w_trav_l`, `w_trav_r`, `w_lob_n`, `w_lob_s`, `w_booth_n`, `w_booth_e`. **Blocks:** `lift_c`, `wc_duct_g`, `hoist_f`, `hoist_b`. **Plinths:** `pose_home`, `pose_doors`.

**Hiding places** (storey x, z; family; good or poor):

<!-- plan:hides -->
`hide_stall_w` G 16.43, 19.05 stall good · `hide_rack_1` G -15.3, -16.9 rack poor · `hide_rack_2` G -21.6, -16.6 rack poor · `hide_rack_3` G -12.6, -16.4 rack poor · `hide_train_table` G 2.7, -17 under poor · `hide_toy_tent` G 8.9, -19.6 box good · `hide_volt_carton` G 14.6, -21.2 box good · `hide_staff_locker` G 17.6, -32.5 locker good · `hide_bell_cupboard` G -9.6, -18.2 locker good · `hide_volt_table` G 25.9, -21.2 under poor · `hide_row_rear` F -16.63, -18.4 row poor · `hide_row_side` F -22.03, -21.8 row poor · `hide_party_table` F 8.1, -14.6 under poor · `hide_slide` F -3.4, -21.75 box good · `hide_sim` F 25.6, -19.6 booth good · `hide_row_mid` F -19.33, -20 row poor · `hide_row_back` F -13.7, -21.6 row good · `hide_row_front` F -23.38, -19.2 row poor · `hide_air_hockey` F 24.9, -16 under poor · `hide_wc_f` F 13.9, 22.4 stall good · `hide_home_stock` F 7.4, -30.5 box good · `hide_loft` F 0.75, -45.2 under good · `hide_bed_2` F -16.9, -45.2 under poor · `hide_wardrobe_3` F -5.5, -45.3 locker good · `hide_shower` F -6.3, -51.4 curtain good · `hide_dining` F -28.2, -36 under poor · `hide_kids_tent` F -4.2, -45.2 box good · `hide_garden` F -29.8, -51 box good · `hide_bed_14` F -15.1, -37.6 under poor · `hide_closet_14` F -18.45, -35 locker good · `hide_guest` F -2.2, -50.8 under poor · `hide_coats_19` F -16.5, -27.6 rack poor · `hide_bunk` F -21.1, -50.6 under poor · `hide_home_hamper` F -5.5, -31.2 box good · `hide_store_rail` B -14.2, -9.4 rail poor · `hide_store_crate` B -28.9, -7.4 box good · `hide_store_cage` B -13.3, -16.7 box good · `hide_store_back` B -26, -21.1 box poor · `hide_store_wrap` B -17.4, -5.2 sheet poor · `hide_hamper` B -20.5, -33.5 box good · `hide_gen_grate` B 22.5, -6 under good · `hide_gen_duct` B 30.1, -16.2 box poor · `hide_gen_cabinet` B 17, -23.45 locker good · `hide_costume` B 7.5, -34.6 rail good · `hide_risers` B -6.6, -12.4 under good · `hide_audience` B 2.3, -14.07 row poor · `hide_sheet_1` G 42, 1.8 sheet poor · `hide_sheet_2` G 51.6, -2 sheet poor · `hide_sheet_3` G 60, 1.8 sheet good · `hide_sheet_4` G 67, -1.7 sheet poor · `hide_salon_dryer` G 34, -8 sheet poor · `hide_salon_back` G 41.9, -14.7 curtain good · `hide_backdrop` G 50.6, -14.7 curtain good · `hide_kennel` G 64.25, -14.6 box good · `hide_table_8` G 49.7, 10.2 under poor · `hide_sheet_5` G 76, 9.2 sheet poor · `hide_boot` B 61.75, 7.75 deaf good · `hide_under_car` B 59.9, 9.45 under poor · `hide_booth_p` B 40.4, 15.5 booth good · `hide_tarp` B 57.1, -3.2 sheet good · `hide_rack_4` G -24.6, -15.8 rack poor · `hide_wardrobe_2` F -19.2, -42.9 locker good · `hide_desk_9` F -20.35, -44.7 under poor · `hide_tea_table` F -3.5, -42.9 under poor · `hide_p_locker` B 37.5, -9 locker good · `hide_p_cage` B 80.2, 9 box good · `hide_dock_cage` B 7.6, 21.5 box good
<!-- /plan -->

**Cover:**

<!-- plan:cover -->
`hide_info` G 6, 9.3 · `hide_coffee_sofa` G -17.75, 16.6 · `hide_wc_dryer` G 10.45, 16 · `hide_cart_g` G 9.9, 3 · `hide_bell_till` G -10.9, -19.2 · `hide_volt_counter` G 30, -15.2 · `hide_volt_island` G 19.2, -17.9 · `hide_toys_counter` G -8, -15.1 · `hide_nursery` F 5.5, -46.02 · `hide_pets_pen` G 62.2, -5.9 · `hide_ball_bin` F -6.4, -14.9 · `hide_race_pods` F 12.4, -17.43 · `hide_cart_f` F -15.5, -11.2 · `hide_prize` F 13.7, -22.8 · `hide_ball_wall` F 1.85, -18.6 · `hide_home_seats` F 5.1, -48.6 · `hide_isle` F -28.1, -44.9 · `hide_sofa` F -28.4, -29.2 · `hide_parlour` F -7.1, -38.3 · `hide_store_aisle` B -19.6, -11.6 · `hide_store_boxes` B -23.4, -13 · `hide_archive_shelf` B -15.1, 12.4 · `hide_gen_tank` B 14.2, -18 · `hide_gen_drums` B 13.55, -8.6 · `hide_gen_battery` B 28.1, -9.9 · `hide_gen_block` B 21, -15.3 · `hide_control` B 9.6, -14.4 · `hide_studio_flat` B 5, -22.15 · `hide_salon_basin` G 36.6, -13.4 · `hide_portrait_desk` G 44.4, -6.4 · `hide_pets_till` G 54.8, -7.4 · `hide_travel` G 70, -10.4 · `hide_ew_planter` G 35, 2.4 · `hide_fountain` G 54.6, 11.35 · `hide_claw` F 11.9, -14.1 · `hide_volt_tables` G 17, -16.3 · `hide_gondola` G 4.6, -18.4 · `hide_gondola_2` G 4.4, -13.7 · `hide_flatpack` F 2.45, -36.7 · `hide_store_crates` B -26, -3.4 · `hide_store_open` B -15.3, -19.7 · `hide_tv_camera` B -2.7, -14.5 · `hide_vanity` B -6.8, -23.35 · `hide_studio_crate` B 8.7, -23.35 · `hide_ew_shelf` G 51.95, -13 · `hide_pets_gondola` G 58, -12.2 · `hide_travel_2` G 71.45, -9.5 · `hide_ew_planter_2` G 71.5, 2.4 · `hide_pallets` B 71.9, -16.75
<!-- /plan -->

**Anchors** (storey x, z, yaw):

<!-- plan:anchors -->
`shutter_panel` G -3, 22.9, 180 · `shutter_shaft` G -3.8, 22.9, 180 · `info_hook` G 7, 9.7, 0 · `wc_lobby` G 11, 13.1, 180 · `wc_men_basin` G 8.2, 15.1, 90 · `wc_w_basin` G 15.7, 15.2, -90 · `wc_w_stall` G 15.54, 17.8, 180 · `janitor_sink` G 16, 13.1, -90 · `wc_access` G 12.1, 15.4, 180 · `svc_g_mid` G 6, -25.3, -90 · `svc_g_west` G -17.5, -25.3, -90 · `svc_g_east` G 29.5, -25.4, 90 · `toys_stock_center` G 4, -29.4, 0 · `staff_center` G 13.8, -30.8, 0 · `staff_rota` G 17.7, -28.2, -90 · `home_stairs_foot` G -21.5, -25.2, 0 · `panel_cinema` F -9.8, -20.4, -90 · `svc_f_mid` F 6, -25.4, 90 · `svc_f_west` F -24.5, -25.4, -90 · `svc_f_east` F 29.5, -25.4, 90 · `wc_f_lobby` F 13, 16.1, 90 · `first_aid_bed` F 24.6, 21, 90 · `lost_property` F 25, 22.7, 180 · `section_switches` F -0.6, 18.8, 180 · `console_fuse` F 2.4, 18.8, 180 · `bench_charge` F 16.6, -10.6, 0 · `gallery_rail` F 11, -7, 135 · `exit_glass` F 32.9, 17, -90 · `cinema_rear` F -14, -23.2, 0 · `camp_sofa` G -19.6, 15.7, -90 · `camp_pit` F 3.4, -16, 0 · `camp_row` F -26.6, -20, 90 · `home_stairs_top` F -21.5, -36.6, 180 · `home_entry` F -13, -28.4, 0 · `home_cross` F -13, -40, 0 · `home_aisle_w` F -29.6, -40, -90 · `home_aisle_e` F 7.6, -40, 90 · `home_dining` F -27.5, -38.2, 180 · `home_14` F -16.5, -36, 90 · `home_landing` F -20.4, -35, 90 · `home_room_20` F -1.5, -37.6, 90 · `home_stock_center` F 2, -31.5, 0 · `tv_cart_studio` B 9.2, -14.7, -90 · `tv_cart_archive` B -28, 20.4, 90 · `starter_wedge` B 21, -12.4, 0 · `backstage_w` B -25, -25.5, -90 · `backstage_e` B 6, -25.5, 90 · `workshop_center` B -13, -31, 0 · `laundry` B -21, -31.6, 0 · `costume_center` B 5.4, -31.2, 0 · `costume_back` B 7, -35.9, 180 · `dock_door` B 2.3, 22.7, 180 · `dock_hoist` B 3.7, 22.9, 180 · `dock_can` B 4.1, 22.5, 180 · `trailer_crate_8` B 2.1, 34.6, 180 · `trailer_mid` B 1.9, 29.5, 180 · `lift_b_e_door` B 21.4, 0, 90 · `park_lobby_center` B 34, 0, -90 · `park_vending` B 32.6, -2.3, 0 · `park_pay` B 34.6, -2.4, 0 · `park_door` B 38.6, 0, -90 · `park_wagon` B 61.5, 10.4, 32 · `park_boot` B 63.1, 6.9, 122 · `park_ramp` B 46, 18.6, 180 · `park_booth` B 40.4, 15.6, -90 · `park_stairs` B 78.2, -11.75, 90 · `park_mid` B 57, 9.6, 90 · `ew_site` G 32.4, 0, -90 · `ew_mid` G 54, 0, 90 · `ew_east` G 73.4, 0, 90 · `salon_book` G 38.6, -7.7, 180 · `salon_lamp` G 37, -10, 0 · `ew_mirror` G 41.7, -9, -90 · `ew_portraits` G 45.6, -10.4, 90 · `portrait_marks` G 49.4, -11.6, 0 · `portrait_camera` G 49.4, -8.4, 0 · `pets_tank` G 54.4, -10.2, 90 · `pets_center` G 59.6, -10, 0 · `travel_center` G 70, -11.6, 0 · `ew_table` G 51.2, 8.8, 90 · `court_fountain` G 54.6, 5.6, 180 · `ew_stairs_top` G 78.2, -1.6, 0 · `ew_old_entrance` G 80, 6, -90 · `ew_rear_mid` G 56, -17.3, 90 · `lift_m_door` C 15.8, 0, -90 · `plant_ladder` C 24, 4.2, 180 · `cat_chair_fountain` C 6.4, 6.7, 0 · `cat_chair_camp` C 10.9, -6.7, 90 · `cat_chair_wc` C 12, 11, -90 · `cat_chair_bell` C -14, -35.8, 180 · `cat_crossing` C 0, -40, 0 · `cat_ladder_home` C -7, -29.6, 180 · `cat_ladder_exit` C 12, 12.8, 180 · `roof_hatch` R 24, 6, 180 · `roof_seat` R 10.6, 4.4, 180 · `roof_signal` R 14, 8, 180 · `roof_edge` R 14, 14, 180
<!-- /plan -->

**Prop types without a model** (size in `new_types`): `street_clock`, `shutter_stand`, `charge_post`, `train_table`, `tv_carton`, `sim_cabinet`, `stock_cage`, `figure_wrapped`, `vac_island`, `floor_grate`, `duct_mouth`, `battery_rack`, `wc_pan`, `cubicle_panel`, `cubicle_front`, `urinal`, `basin_row`, `basin_small`, `mirror_long`, `hand_dryer`, `towel_dispenser`, `baby_change`, `grab_rail`, `mop_sink`, `drinking_fountain`, `cleaning_cart`, `cleaning_plan`, `cage_trolley`, `rolled_carpet`, `pallet_rack`, `mattress_stack`, `box_furniture`, `staff_table`, `fridge_home`, `bed_double`, `bunk_bed`, `loft_bed`, `wardrobe_slat`, `kitchen_island`, `dining_table`, `sofa_corner`, `armchair`, `tv_bench`, `bookcase`, `bathtub`, `shower`, `basin_home`, `washer`, `freezer_chest`, `cot`, `play_tent`, `garden_shed`, `garden_table`, `closet_home`, `set_sign`, `tape_outline`, `mirror_wall_home`, `industrial_washer`, `laundry_hamper`, `sewing_table`, `garment_rail_long`, `steam_press`, `chain_hoist`, `bench_sheeted`, `tall_sheeted`, `table_long`, `fountain_rim`, `fountain_bowl`, `salon_chair`, `dryer_chair`, `backwash`, `salon_station`, `photo_backdrop`, `portrait_camera`, `portrait_frames`, `fish_tank`, `kennel_row`, `pet_pen`, `brochure_rack`, `hoarding_poster`, `wagon`, `cones_tarp`, `pay_machine`, `barrier_post`, `wheel_stop`, `bollard`, `folding_chair`, `air_handler`, `lift_machine`, `control_cabinet`, `ladder_fixed`, `ladder_fold`, `hatch_house`, `vent_cowl`, `roof_condenser`.

Two ids of 14 are other names for old ones (`alias`): `wc_g_lobby` is `restrooms`, `d_wc_g` is `d_restrooms`. `o_home` and `o_court` of 14 are not doors but pairs in `open`: no wall between the two rooms.

## 5. What moved

### Against the game of today
**Every old id of rooms, doors, windows, blocks, ramps, anchors, hiding places and plinths exists and has not moved.** Only these props changed (`moved` in the JSON, with old and new position):

| Prop | Now | Why |
|---|---|---|
| `bellamys_shelf_clothes_1` | gone | made room |
| `bellamys_shelf_clothes_3` | gone | made room |
| `toy_kingdom_poster_toy_kingdom_1` | x 3.74, z -23.86 | placed |
| `toy_kingdom_papers_scatter_1` | x -0.46, z -13.72 | litter, kept out of a new doorway |
| `toy_kingdom_windup_duck_2` | x 1.76, z -20.58 | litter, kept out of a new doorway |
| `volthouse_shelf_tech_2` | gone | made room |
| `coffee_sofa_1` | x -18.72, z 16.60 | placed |
| `coffee_ottoman_1` | x -20.25, z 16.50 | placed |
| `doll_03` | x 8.35, z 19.60 | placed |
| `restrooms_shelf_cleaning_1` | gone | rebuilt room |
| `restrooms_mop_bucket_1` | gone | rebuilt room |
| `restrooms_wet_floor_sign_1` | x 13.60, z 13.50 | placed |
| `restrooms_ceiling_sprinkler_leak_1` | gone | rebuilt room |
| `restrooms_trash_bin_1` | x 7.42, z 13.80 | placed |
| `restrooms_trash_bag_1` | gone | rebuilt room |
| `restrooms_coffee_cup_1` | gone | rebuilt room |
| `restrooms_postit_1` | gone | rebuilt room |
| `restrooms_shopping_bag_1` | gone | rebuilt room |
| `restrooms_poster_missing_sam_1` | x 7.16, z 12.70 | placed |
| `restrooms_extinguisher_1` | gone | rebuilt room |
| `restrooms_trash_bag_2` | gone | rebuilt room |
| `restrooms_poster_cctv_notice_1` | gone | rebuilt room |
| `restrooms_papers_scatter_1` | gone | rebuilt room |
| `restrooms_cup_soda_1` | gone | rebuilt room |
| `restrooms_papers_scatter_2` | gone | rebuilt room |
| `cinema_papers_scatter_1` | x -24.77, z -23.15 | litter, kept out of a new doorway |
| `cinema_cup_soda_2` | x -23.62, z -17.40 | litter, kept out of a new doorway |
| `cinema_popcorn_spill_6` | x -12.60, z -21.63 | litter, kept out of a new doorway |
| `cinema_papers_scatter_2` | x -26.90, z -23.12 | litter, kept out of a new doorway |
| `cinema_cup_soda_3` | x -12.42, z -18.83 | litter, kept out of a new doorway |
| `loading_extinguisher_1` | x -4.20, z 23.78 | placed |

A sofa and its ottoman moved a metre so that one can crouch behind the sofa; doll 3 left the wall that now has the door to the stage; four shelves made room for doors. Litter that would have lain in a new doorway was laid out again by the same rule as before.

### Against 14 and 02
Nothing. Both files carry the numbers of this plan since the night was walked: 14 in sections 2, 5, 7, 02 in section 0.9 and in the line *Hides* and *Where* of every beat. `walk_night.py --docs` compares them. What the walk changed in the plan itself:

| Change | Why |
|---|---|
| 22 hiding places more: `hide_rack_4`, `hide_wardrobe_2`, `hide_desk_9`, `hide_tea_table`, `hide_p_locker`, `hide_p_cage`, `hide_dock_cage` with an inside; `hide_claw`, `hide_volt_tables`, `hide_gondola`, `hide_gondola_2`, `hide_flatpack`, `hide_store_crates`, `hide_store_open`, `hide_tv_camera`, `hide_vanity`, `hide_studio_crate`, `hide_ew_shelf`, `hide_pets_gondola`, `hide_travel_2`, `hide_ew_planter_2`, `hide_pallets` to crouch behind | two places within 8 m were there on 52 to 82 % of the hunted floors, now on 76 to 98 % |
| `d_arc_rear` from x 19.4 to 27.6 | the corner with panel B was a trap: whoever was seen there had no way out |
| `cam_25` in the mannequin store; `cam_22` on Level P has a picture although it is entered as dead | c4.05 shows both rooms on a monitor, and no camera looked at them |
| `deaths`, `no_kill`, `blood`, item `gauze` | 13, section 7, makes `17-blood-and-death.md` binding: every scene and every trace needs a place |
| `street_clock` in `concourse_g` | 13 and 14 name a clock as a landmark; the building had none |
| `shutter_panel` is where c4.01 is played | it stood at the breaker box |
| hiding pairs of c1.11, c2.06, c3.10, c3.21, c4.07 | a good place within 14 m, or the place the next beat needs |
| c5.21: every grille a hand above the floor (`lowered`), not shut | nothing closes behind the player; 02 and 14 say so |
| `steps[]` got the way itself: `route`, `side`, `new`, `choice`, `changes`, `glimpses`, `lowered`, and events with a place in `on_the_way` | a program can walk it, and the engine can read it |

Grilles of Bellamy's and the playhouse are left **1.1 m** up ("a metre" in the text): Danny crouched is 1.0 m high and would scrape. One car stands on Level P, in the lane, nose to the walled ramp, so its headlights fall on the grey block.

## 6. What has to change in code

The Newtonsoft reader ignores fields it does not know, so the old game reads the new file without an error up to the first item below. **blocks** = the larger mall cannot start without it.

1. **blocks. More than 64 zones.** 77 rooms, plus street and bedroom. `LightRig.MaxZones`, `OW_MAX_ZONES` in `Art/Shaders/OwZones.hlsl`, and every `ulong` room mask: `RoomPortals`, `Culling`, `LightField`, `WorldBuilder` (`Show`), `WorldDoor.Cull`, `Atmosphere`, `Characters/Runtime/Env`, `WorldLogicTests`. Go to 128 zones and a two-word mask, or load the districts in groups as 14 section 13 suggests.
2. **blocks. Two more storeys.** `Layout.Parse` puts every hole that is not F or G at -5; `Solids.FloorY` knows B, G, F; `Solids.Ceiling` goes B, G, F and treats F as roof. All three need C (10) and R (13), best from `storeys` in the JSON. F has no slab above it where `cat_ring` and `cat_home` lie, only the suspended ceiling.
3. **blocks. Walkways.** In C only `walkways` (and the whole of `plant`) can be walked. The rest is ceiling tiles: no collider to stand on, railings along the grating.
4. **Lift.** `Solids.LiftShaft` takes the one nearest lift door. On B the shaft now has two (`d_lift_b`, `d_lift_b_e`), and there is a stop M in C (`lifts.lift.stops`, blank button).
5. **Ladders and links.** `links` lists every way between storeys with seconds, for NavMesh links and for the bot. `ladder_exit` and `ladder_home` are folded until pulled from above.
6. **Night state of doors.** `doors[id].night`: `gap` in metres (0 shut, 1.1 crouch under), `why`, `until` (beat that opens it). `steps[].closed` says which doors are shut in which beat; `steps[].opens` what the beat opens; `steps[].lowered` which grilles hang a hand above the floor (from c5.21 on): he can lift them, they are no barrier. It replaces hard-coded locking.
7. **Hiding.** `HideSpot` and `HideDoor` know today's kinds. New kinds: box, deaf, rack, rail, row, sheet, under. Cover has no entry: crouch behind it. Each needs a prompt (`ui_player_hide_<kind>`), an entry animation and `eye` (metres) instead of the table by kind. `ClosetClock.Qualifies` should ask `family` (booth, curtain, box, stall, locker, deaf).
8. **Styles.** New `style` values: attic, carpark, concourse_old, costume, firstaid, home, home_stairs, lobby, office, pets, plant, portrait, roof, salon, staff, stock, trailer, travel, workshop. Without a case `LightPresets.KindOf` calls them all Service. Also steps (`Attention`), reverb and ambience (`AudioDirector.Space`), footsteps (`Env`).
9. **Cameras.** `CameraTable` holds 14 fixed ones; read `cameras` (25, each with the console section WEST, EAST, UPPER or BELOW and `state`).
10. **Lamps for movement and buttons.** `switches`: button 40 s, motion 20 s in the toilets, 12 s per bay on Level P, one timer. One component for all.
11. **`restroom_mirror`.** `Screens.cs` takes size and place from the zone `restrooms`. The mirror now hangs in `wc_g_women`; the anchor did not move. `WorldLogicTests` looks for fixtures of zone `restrooms` and needs the new counts.
12. **`alias` and `groups`.** Look an id up in `alias` first; a script that says `restrooms` may mean the group.
13. **Exit signs.** `safety.exit_signs`: `arrow` ahead, left or right seen by the reader, `door` if it hangs over one; `day: true` goes dark when the shop shuts. All others burn on their battery.
14. **Prop types without a model** show as a plain cardboard box of the right size (`WorldBuilder.Prop`). Hollow ones, where the player goes in, need their colliders from `parts` instead of one full box. `items` gives the place of everything the player takes.
15. **Clock.** `street_clock` runs on the mains: it stops at 23:41 (c1.12), starts with the engine (c3.07, 01:47) and is 2 h 06 min slow from then on.
16. **The dial.** `Crank` winds the whole way in 10, 13 or 16 strokes plus 2 per level. 02 and 14 tell of 140 turns, 42 in c5.01 and 98 in c5.07. Either one stroke counts as about ten turns on the dial, or the minutes of both beats grow. To be decided by whoever builds c5.01.
17. **Death and blood.** `deaths`: take the scene of the room he is caught in, 1 if no scene names it, 8 in c5.02. `blood`: a decal at `pos`, from its beat on; Danny's own marks appear where the right hand touches and go when he has been there. Setting Full or Reduced. The rest: `17-blood-and-death.md`, section 5.
18. **Tools.** `tools/blender/env/lib/arch.py` has its own list `OPEN` (and `bake.py` imports it); read `open` from the JSON. `docs/tech/architecture.md` line 10 names the source file.

## 7. What has to change in art

Finished rooms keep walls, columns and fixed furniture. Per room:

- **Build again:** `restrooms` (the old hall becomes lobby, men, women, accessible, cleaner; cubicles, basins, mirrors, service duct). List `rebuild`.
- **Cut a door and bake again:** `bellamys`, `toy_kingdom`, `volthouse`, `cinema`, `playhouse`, `arcade`, `exit_corridor`, `mannequin_storage`, `studio_1996`, `loading`, `boiler`, `generator`, `concourse_g`, `svc_lift`. In `loading` the two painted dock doors stay sealed except the right one (`d_dock`, x 2.3).
- **Shorten fixed furniture** (`env_cuts`): pigeonholes of the mannequin store x -28 to -26; low shelf of VoltHouse north of z -21.2.
- **Hoarding.** The wall x 31 between z -4 and 4 is painted boards over the old opening, not masonry (`fronts.front_hoarding`).
- **Railings** round the stair wells of `stair_home` (upper floor) and `stair_ew` (ground), and on every walkway.
- **Generator:** floor grate and trench at 22.5, -6; duct mouth on the east wall.
- **New rooms:** 42, listed as *new* in section 3. Order that gives the most: Bellamy's Home, East Wing, Level P, toilets, rear corridors, above.
- **New prop types:** 95, names in section 4, sizes in `new_types`. First the ones people hide in, work with or steer by: `street_clock`, `wagon`, `closet_home`, `stock_cage`, `train_table`, `cones_tarp`, `shutter_stand`, `chain_hoist`, `folding_chair`, `table_long`, `tall_sheeted`, `cubicle_front`, `cubicle_panel`.
- **Prices of views.** Home is seen from above through its open ceiling (`holes` of kind open_ceiling); the walkway sees 20 rooms at once.

## 8. Schema of the new keys

Everything below is new and ignored by today's reader. Positions are `[x, y, z]` in metres, z south.

| Key | Shape | Meaning |
|---|---|---|
| `version` | 2 | today 1 |
| `address` | object | name, street, year built and floor names of the mall for signs (invented) |
| `rooms[].name, unit, district, circuit, hours, night, why` | | sign name, unit number, district 1 to 11, circuit id, opening hours, open / gap / way / shut, reason |
| `doors[].night` | `{gap, why, until}` | state at closing time |
| `doors[].closer, fire, secret, sign, site_door, chain_hoist` | flags | `closer` falls shut by itself; `fire` fire door; `secret` what kind of hidden door it is; `sign` men, women, accessible, cleaner; `chain_hoist` opened by chain |
| `hide[].family, quality, wave, eye, zone` | | behaviour, good or poor, first (1) or later building wave, eye height, smallest room around it |
| `cover` | ids | anchors one can crouch behind |
| `open` | pairs | rooms without a wall between them |
| `alias`, `groups` | id to id, id to ids | second names; toilets, home, east_wing, level_p, backstage |
| `districts` | number to name | |
| `areas` | `{room, rect, name, floor}` | named parts of a room |
| `walkways` | `{rect}` | grating in storey C |
| `links` | `{kind, a, b, seconds}` | stairs, escalators, lift rides, ladders |
| `lifts` | `{shaft, stops[]}` | stop with label, storey, doors |
| `ladders`, `roof_ladder` | | folded or not, how it opens |
| `fronts` | `{storey, pos, yaw, w, h, look, room}` | closed shop fronts and the hoarding |
| `sealed_exits` | same, plus `why` | the seven doors behind steel sheets, HSS 1/7 to 7/7 |
| `exterior` | `{storey, rect, note}` | what lies outside: forecourt, yard, tunnel, ramp, site |
| `bays` | `{rect, wide}` | 40 parking bays |
| `circuits` | `{fed_by, back, note}` | what feeds it, beat in which it returns |
| `lights` | `{room, circuit, layer, baked, fittings}` | fixture groups; layer `main` or `emer`, as today |
| `new_types` | `{size, wall, solid}` | size of a prop type without a model, wall-hung or not, solid or not |
| `props[].new, moved_from, parts` | | made for this plan; old x, z, yaw; collider boxes of a hollow thing as `[x, y, z, w, h, d]` round its own origin |
| `rebuild`, `env_cuts` | rooms; room to rects | art to build again; fixed furniture to cut |
| `fixed_parts` | `{room, rect, h}` | solids that exist only in the art (pillars, shelves), for the check |
| `shut_at_night`, `not_escape` | door ids | shut at 21:30; never shown on an exit sign |
| `camps` | `{storey, anchor, pos, note}` | three places to sleep |
| `items` | `{storey, pos, type, beat, where}` | things to take, with their first beat |
| `steps` | see below | the night, beat by beat |
| `cameras` | `{pos, look, console, state, room}` | |
| `speakers`, `drains`, `switches` | lists | |
| `moved` | `{id, kind, old, new, why}` | difference to the layout the game has today |
| `deaths` | `{name, rooms, where, beats, at}` | the eight death scenes of 17: where he has to be caught (no rooms = everywhere else), which beats can bring it, anchor it is played at (none = on the spot) |
| `no_kill` | beat ids | somebody is there, and the visit cannot end the run |
| `blood` | `{storey, pos, room, what, whose, age, tape}` | by beat: the traces of 17, section 3; `tape` the eight marks on the floor |
| `safety` | `exit_signs, call_points, hose_reels, extinguishers, evac_plans, detectors, sprinklers` | positions on the wall with yaw; sprinklers as a grid per room |
| `landmarks` | `{storey, pos, what}` | what one steers by: glass roof, `street_clock`, the STARLITE sign |

`steps[]`: `id, title, clock, minute, minutes, storey, pos, room, tension, kind`; `hide` (near place, good place); `items, opens`; `closed` (doors), `lowered` (grilles a hand above the floor, he can lift them), `folded` (ladders); `hunt` (rooms), `chase` (way points and links); `route` (stops in order: `at, storey, pos, room, seconds, what`, `open` where the doors of the beat open, `cut` where he does not walk there), `side` (places beside the way), `new` (what he learns or can do from here on), `choice`, `changes` (room to what is different), `glimpses` (room to what one sees or hears of it from elsewhere), `on_the_way` (`what, storey, pos`). Minutes add up to 175, the main way of 14; the seconds of `route` are estimates, not measurements.

## 9. What the check says

Last run: **16,350 things checked, 0 wrong.** Five faults planted on purpose (a shut door, a crate in front of a door, a hiding place outside, a turned exit sign, a steep stair) were all found. `walk_night.py --docs` was tried the same way: 23 differences planted in copies of 02, 14 and this file and in the plan, all found.

- **Reach.** For each of the 62 steps a body of 0.4 m radius reaches every anchor, item and hiding place of the beat, and nothing that is meant to be shut. Three old anchors are reached only sideways (less than 0.8 m wide): `cinema_seat`, `food_kitchen`, `security_monitors`.
- **Nobody gets stuck.** 1,552 states of the night (which doors are open, what is carried), none without a way to the end.
- **Free floor before a hiding place:** 1.6 m asked. Less in front of `hide_stall_w` 0.8, `hide_stall` 1.3, `hide_staff_locker` 1.3, `hide_salon_back` 1.5, `hide_booth_p` 1.5.
- **Stairs** 29 to 32 degrees, 28 steps of 179 mm, 1.40 m (escalators) to 3.80 m wide.
- **Rooms with a hunt.** Share of the floor from which a place is that near, and how it ends when he is heard at the door or stands 8 m away and runs (`walk_night.py`; 14, 7.4):

<!-- plan:hunts -->
| Beat | Where | Ways out | Places | One within 8 m | Two within 8 m | Good one within 14 m | Heard coming, lost player safe | Seen at 8 m, safe: careful / reckless / lost |
|---|---|---|---|---|---|---|---|---|
| c2.05 | Bellamy's | 4 | 8 | 100% | 96% | 82% | 100% | 93% / 78% / 72% |
| c2.07 | arcade, playhouse | 5 | 10 | 100% | 80% | 96% | 90% | 96% / 57% / 56% |
| c3.02 | mannequin store | 3 | 9 | 100% | 92% | 91% | 99% | 99% / 62% / 65% |
| c3.07 | generator hall | 2 | 8 | 100% | 79% | 99% | 99% | 92% / 59% / 52% |
| c3.09 | studio 1996 | 4 | 8 | 100% | 98% | 80% | 93% | 100% / 77% / 71% |
| c4.02 | VoltHouse | 3 | 5 | 100% | 89% | 80% | 93% | 98% / 73% / 73% |
| c4.03 | Toy Kingdom | 4 | 6 | 100% | 89% | 100% | 92% | 98% / 63% / 65% |
| c4.06 | cinema | 4 | 6 | 100% | 76% | 100% | 94% | 94% / 72% / 66% |
| c4.21 | Bellamy's Home | 4 | 22 | 100% | 83% | 92% | 100% | 98% / 44% / 43% |
| c4.23 | East Wing | 6 | 20 | 98% | 74% | 72% | 100% | 98% / 72% / 69% |
| c4.24 | Level P | 2 | 7 and 19 pillars | 98% | 78% | 81% | 100% | 96% / 69% / 61% |
<!-- /plan -->

  14 m are three seconds at a run. The last chase is left out on purpose: 14 wants no rescue there.
- **Chases** are at least 1.4 m wide all the way: c2.07 33 m, c2.10 39 m, c4.06 33 m, c4.24 51 m, c5.02 178 m. A player who runs with 7 m of lead is caught on none of them, on the hardest level he comes as near as 4.4 m.
- **Long walks** and what happens on them: 14, section 5.1.
- **Way out by day** at most 63 m (generator corner), elsewhere 60 m or less, with all exits open. At night only the front doors and the fire stair are left: up to 177 m, from Level P.

## 10. Open points

1. **The night is illegal, and should be.** With seven exits sheeted up no fire marshal would let anybody in. The steel sheets HSS 1/7 to 7/7 are the story's answer. A player who knows buildings will ask; Walt's or Gary's papers may say it aloud.
2. **Invented:** address (1 Merryfield Way), year 1992, unit numbers, opening hours, Shoe Barn, Carpet Corner, Halden Savings, Key Bar. Any of them can change in `META`. 1992 has to agree with the story team.
3. **Level P and the East Wing** have the barest floors: a good place within 14 m of 80% and 72% of it. On Level P the pillars and the forgetful lamps have to carry the rest.
4. **Bellamy's Home, East Wing, arcade.** Every point of Home has a place within 8 m, and still a player who is seen there at 8 m without a plan is caught more often than not (safe 44% reckless, 43% lost; East Wing 57% and 54%; arcade 57% and 56%). Test these three first with real people; the remedy is in 14, section 7.4.
5. **From above** one sees Home, the gallery and the atrium. The camp and the toilets on the ground floor lie under an upper floor and cannot be seen from the walkways. His chairs for them stand as near as the building allows. Either the text says "over" and not "looking at", or he has peepholes, or a small monitor.
6. **Budget.** 2,097 props and 77 rooms against 1,582 and 35. Nobody has measured frame time or bake time.
7. **Two players:** the check walks one body. Doors and corridors are wide enough for two, the hiding places are not.
