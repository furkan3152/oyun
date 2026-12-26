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

Output, plans and the cache of measured ways at the moment: `/tmp/claude-0/s/282951432626/scratchpad/malllogic/layout_next.json` and `.../malllogic/plans/`. A scratch folder can be cleared; both are made again by the commands above.

Change the plan in `layout_next.py` only, then build, `check_layout.py`, `walk_night.py --write`. The build is deterministic. Tables between `<!-- plan:NAME -->` and `<!-- /plan -->` belong to the tool, everything else to people.

`walk_night.py` reads walking, running and crouching speed, lungs, the boss's pace and reach, how long he peeks and the pace of the mannequins out of the game's code, so a change there shows up here. Its assumptions about people (how long they look round, how fast their hands are, how a lost one strays) stand at the top of the file under `ENTER` and `MANNER`.

Axes as before: x east, y up, **z south**, metres. yaw 0 looks north, 90 west, 180 south, -90 east. Storeys: B -5, G 0, F +5 as before; new **C** +10 (above the ceilings, 2.4 m high) and **R** +13 (roof).

## 2. Numbers

<!-- plan:numbers -->
x
<!-- /plan -->

Safety equipment: 153 exit signs, 27 call points, 28 hose reels, 78 extinguishers, 16 evacuation plans, 325 detectors, 66 speakers, 26 drains.

<!-- plan:districts -->
x
<!-- /plan -->

Areas here are gross (corner to corner, holes and cubicles included); district 11 counts the whole space above the ceilings, of which only the walkways can be walked.

## 3. Rooms

"Night": *open*; *gap* = grille left 1.1 m up; *way* = shut at closing time, opens through a task or from behind; *shut* = never.

<!-- plan:rooms -->
x
<!-- /plan -->

Where the smaller of two overlapping rooms wins, as today (`RoomAt`): the toilets of the ground floor lie inside `restrooms`, which is their lobby now; `home_beds` and `home_floor` are one open floor.

Areas inside rooms (`areas`): the twenty rooms of Bellamy's Home with their numbers, aisles and landing, the laundry end of the workshop, the attendant's booth and others.

## 4. New ids

**Rooms:** `wc_g_men`, `wc_g_access`, `wc_g_women`, `janitor_g`, `svc_g_n`, `toys_stock`, `staff_room`, `meter_room`, `home_stairs`, `svc_f_n`, `wc_f`, `wc_f_men`, `wc_f_women`, `wc_f_access`, `mgmt`, `first_aid`, `home_floor`, `home_beds`, `home_stock`, `svc_b_n`, `workshop`, `costume_store`, `trailer`, `svc_b_e`, `park_lobby`, `car_park`, `ew_street`, `ew_salon`, `ew_portrait`, `ew_pets`, `ew_travel`, `ew_vacant`, `ew_keys`, `ew_court`, `ew_bank`, `ew_end`, `ew_rear`, `ew_link`, `cat_ring`, `cat_home`, `plant`, `roof`.

**Doors:** `d_wc_m`, `d_wc_w`, `d_wc_acc`, `d_wc_a`, `d_bell_rear`, `d_toys_rear`, `d_volt_rear`, `d_toysstock`, `d_staff`, `d_home_arch`, `d_home_rear`, `d_link_a`, `d_link_b`, `d_ew_site`, `d_ew_salon`, `d_ew_portrait`, `d_ew_pets`, `d_ew_travel`, `d_ew_salon_r`, `d_ew_portrait_r`, `d_ew_pets_r`, `d_ew_travel_r`, `d_ew_end`, `d_ew_rear_end`, `d_cin_rear`, `d_play_rear`, `d_arc_rear`, `d_home_f`, `d_homestock_f`, `d_home_stock2`, `d_closet_14`, `d_wc_f`, `d_wc_f_m`, `d_wc_f_w`, `d_wc_f_acc`, `d_firstaid`, `d_stor_n`, `d_stage`, `d_work`, `d_work2`, `d_cost`, `d_cost2`, `d_dock`, `d_lift_b_e`, `d_park_lob`, `d_boil_lob`, `d_park`, `d_stair_ew`, `d_lift_m`, `o_plant`, `o_cathome`.

**Windows:** `w_salon_l`, `w_salon_r`, `w_port_l`, `w_port_r`, `w_pets_l`, `w_pets_r`, `w_trav_l`, `w_trav_r`, `w_lob_n`, `w_lob_s`, `w_booth_n`, `w_booth_e`. **Blocks:** `lift_c`, `wc_duct_g`, `hoist_f`, `hoist_b`. **Plinths:** `pose_home`, `pose_doors`.

**Hiding places** (storey x, z; family; good or poor):

<!-- plan:hides -->
x
<!-- /plan -->

**Cover:**

<!-- plan:cover -->
x
<!-- /plan -->

**Anchors** (storey x, z, yaw):

<!-- plan:anchors -->
x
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
x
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
