# 1 WATCHING: The Night Map (binding)

The plan of the whole night in the bigger building: where, in which order, why, with what in the hand, and where to hide. Merged from two complete drafts. It replaces the geography and the order of `02-beat-sheet.md`; dialogue, tapes and scenes of 02 stay valid wherever this file does not name a change (section 12).

**Above this file:** the owner's words; `13-progression.md` (1b: areas open through purpose, never through a lock); `08-mall-logic.md`; `09-endings.md`; `10-player-mind.md`; `11-cast.md`. Where they fix something, it is taken over here and not discussed again.

**Words.** Verdicts against 02: *stays, changed, moved, NEW*. "Tension" runs from 0 to 10. Compass: x grows to the east, z to the **south**, as in `tools/world/layout.py`. Minutes, and everything said about what players do, are design assumptions. Nobody has played this yet.

**One source for facts.** Rooms, doors, coordinates, hiding places, distances and minutes come from `tools/world/layout_next.py`. `tools/world/check_layout.py` proves that the building works; `tools/world/walk_night.py` walks the night with a careful, a reckless and a lost player at the speeds of the game's code. Tables between `<!-- plan:... -->` marks are written by `walk_night.py --write`; `--docs` compares this file, `02-beat-sheet.md` and `docs/tech/mall-plan.md` with the plan.

---

## 0. The plan on one page

**Somebody is looking after you.** That is the fear of this night. Peeky does not behave like a hunter first. He behaves like the last person on duty in a closing mall, with one place left to fill. He folds back your sleeping bag. He closes the tap you left running. He puts back your tools. He puts the house to bed. He lays an eighth plate. Every kindness is one step nearer to a plinth with your name on it.

**One goal carries the night, and one honest number.** The front shutter is a hundred and forty turns of a hand crank away. The player may try from minute 33 on. It slips back, or somebody turns it back. So the wish is: the motor, one button. The motor wants the engine in the basement. The engine wants three circuits and diesel. Then the button works, and somebody upstairs holds DOWN. That chain needs no lock anywhere.

| Stage | What the player wants | What he does for them | What they learn about him |
|---|---|---|---|
| 1 Day, then ours | fun, numbers | hugs, holds on one beat too long | "He's literally a cat." |
| 2 Power gone | bag, light, phone | turns down the bed, turns off the tap, puts tools back | somebody was here |
| 3 Below | the engine | has cut foam in their shape, corrects their chin | he needs eight |
| 4 Watched | who holds DOWN? how does he get in and out? | puts the house to bed, lays their plate | he lives here, and he never left |
| 5 The last way | Mom is awake because of me | turns nothing back any more; holds out a hand | he is waiting for somebody too |

**Seven decisions**
1. **Nothing in the building says no except the way out.** It says it twice, for the same reason: a chain on the outside (upstairs in c2.02, downstairs in c5.07). Everything else is held by purpose, by not being known, by the state of the building, by fear, or by people. Section 3 gives the sentence in the player's own head for every area.
2. **He puts things back.** A tool left behind hangs on its hook again a little later, or stands one step nearer to where it is needed. It is the oddest habit in the building and also the reason why nobody can ever lose something they need. Section 4 proves it.
3. **The favourite kind of hiding place is taken by somebody else,** once, in Bellamy's Home, and it shows from four metres away.
4. **Light that switches on by itself** is this building's own fear. A joke in the toilets, then the lamps in the car park.
5. **His home is the turn of the night.** From c4.23 on the player is the intruder.
6. **Then you see it from above.** After the worst part they stand over every place they crossed, and find his chairs.
7. **Eleven new beats, eleven districts, one building.** 158 minutes, and about fifty more beside the way. Every new district has a job in the story that no old room could do, and a way to build it cheaply (section 14).

**What was taken from the drafts.** *The Psychologist* gave the spine, the 140 turns, the purposes, the toilet lamp, the dock, the house put to bed, the East Wing. *The Explorer* gave the hand that puts things back, the hand on the hangers, lights you have to buy, the lights that go out towards you, the full cinema, the closet that is a way, the six suits, the chair above the ceiling. Dropped from both: badge doors, a key code, bolts on routes, a goods lift, thread spools as lures, 121 hiding places, the counter in the guard's hand (it gives away what Gary says in *The Red Light*).

---

## 1. The player's mind, stage by stage

| | **0 to 1, day, then ours** | **2, power gone** | **3, below** | **4, watched** | **5, the last way** |
|---|---|---|---|---|---|
| Minutes | 0 to 31 | 31 to 65 | 65 to 96 | 96 to 138 | 138 to the end |
| They believe | "This is a prank video." | "Something is wrong with the power." Then: "with the mannequins" | "It's about the engine. In and out." | "Somebody is up there. There's a guy living here." | "I know this building. I know him." |
| They want | fun, numbers, a night to brag about | bag, light, phone, out | the one machine that solves everything | to see who it is; then how he gets out | that she does not come in here |
| Main fear | being caught, which is pleasant | turning their back | the dark itself | the familiar: rooms, screens, their own hiding place | time; and a hand held out |
| They trust | adults, light, the count | small rooms with a door | metal lockers, the lamp, the chapel | nothing for long; timing, ears, his radio | hands and feet that know the way |
| They go | everywhere at once | known shops, along the walls, back to light | slowly, one lamp to the next | round the long way, checking | in one line |
| They hide | once, as a game, near a kind guard | in the first thing they see | in the best thing they have seen | where it worked before; then it is taken | hiding now means staying |
| He is kind like this | holds the hug too long | folds the bed back, turns the tap off | cuts foam to fit you, lifts your chin | puts the house to bed, lays your plate | keeps a place free |
| What breaks the belief | nobody holds the camera (27) | the engine coughs under the floor (62) | the dock: eight crates, collection at nine (76) | "one unique viewer" (134) | the chain is outside (151) |

**Three ways of playing,** used in every beat card below. They are shorthand; the real reading is done by `10-player-mind.md`.
- **Careful** listens, waits, hides early, reads her messages. Danger: sits in a box for ten minutes. The night gives them ears, views and *Occupied*.
- **Reckless** runs, tries the dangerous thing, looks back. Danger: never notices the story. The night gives them long lit halls, second ways out, and things that happen because they were loud.
- **Streaming** films, performs, plays for the count. Danger: never puts the phone down. The night gives them the best pictures, and asks once whether that was the point.

**When they are proud, tired, guilty, and what the night does with it**

| Minute | State | Why just then | Answer |
|---|---|---|---|
| 22 | free | the adults have gone | lets it be true. No wrong note for four minutes |
| 39 | guilty | a small voice in the toy shop, and they had kept quiet about the boy | something good to do, at once |
| 56 | proud | two lit pieces of a dark mall, both theirs | a view and a bench. Loss needs something to lose |
| 58 | sure that now it comes | they know films | nothing comes |
| 72 | tired | about seventy minutes | a seat, a television, applause |
| 79 | guilty | every button worked and nobody acted | a chapel in which nobody asks |
| 85 | brave | they turn their back on purpose | the engine starts. It was worth it |
| 96 | triumphant | the button works | a thumb on the other button |
| 104 | clever | they pulled the fuse | a hand at another panel, in front of their eyes |
| 109 | certain | they learned the way by heart | somebody sits in their place |
| 120 | curious, ashamed | they are the intruder now | he mends his smile and does not know they see it |
| 128 | powerful | above everything at last | one chair for every place |
| 134 | ashamed, then loved | it was never what they thought | no comment |
| 138 | resolved | it is about her now | the mall is perfect |

**Boredom is a tool twice:** the cinema and the lift. Everywhere else, two quiet minutes hold a decision, a view or a voice. **After minute 72 no new button is taught;** what is new are places and meanings. **Likely places to stop for a first evening:** the gallery (56), the chapel (82), the roof (130). Each has a save, a lit picture and a goal that still makes sense a week later.

---

## 2. The building

<!-- plan:size -->
**70 rooms one can enter, 7 shut shop fronts, 14,251 m² of floor indoors: 1.72 times today's plan** (35 rooms, 8,301 m²), plus the roof.
<!-- /plan -->

Five storeys: B at y -5, G at 0, F at 5, C (walkways) above F, R (roof). From the west stairs to the end of the East Wing it is 117 m, from the back wall of Bellamy's Home to the front doors 76 m.

```
 ABOVE    walkways over Home ---- ring round the glass roof ---- lift motor room ---- roof
              : ladder down            : ladder down                  |
 UPPER    Bellamy's Home === rear corridor === cinema / playhouse / arcade === gallery === exit corridor (x)
              |  own stairs, and a closet      food court, security --------------|          |
 GROUND   Bellamy's ======== rear corridor === Toy Kingdom / VoltHouse === ground street === site door === EAST WING
              |                                 toilets, coffee, booth ----|      FRONT DOORS (x)      |
 BELOW    west stairs == mannequin store == STUDIO == generator hall == lift, second door == lobby == LEVEL P
                          backstage corridor     CHAPEL in the ring     boiler                          |
                          workshop, costumes     archive == loading bay == trailer        east stairs --+
 (x) = the two doors to the outside. Everything else is open.
```

**Seven loops** a player learns without being taught:
1. street, escalators, gallery, food court, west stairs, street (the last chase; the scooter drives its upper half the other way round)
2. Bellamy's, own stairs, Home, upper rear corridor, cinema, gallery, street
3. ground shops through their back doors
4. store, studio, generator hall, ring round the chapel
5. store, backstage corridor, stage door, studio
6. street, East Wing, east stairs, Level P, lift, street
7. lift, above the ceiling, ladder into Home or into the exit corridor

### 2.1 Eleven districts

<!-- plan:districts -->
| District | Storey | x | z | Rooms | m² | Hiding places (with an inside) | Ways in and out | Neighbours |
|---|---|---|---|---|---|---|---|---|
| **1 Ground street** | G | -36 .. 31 | -12 .. 24 | 9 | 1,993 | 7 (3) | 8 | 2, 3 through 2, 4 (escalators, west stairs, lift), 6 (west stairs, lift), 9 (site door) |
| **2 Ground shops** | G | -31 .. 31 | -24 .. -12 | 4 | 786 | 19 (12) | 7 | 1 (three grilles), 3 (three rear doors), 5 (store stairs) |
| **3 Back of house** | G/F | -26 .. 34 | -33 .. -19 | 5 | 465 | 1 (1) | 10 | 2, 4 (rear doors), 5, 9 (link) |
| **4 Upper street** | F | -36 .. 34 | -24 .. 24 | 15 | 3,035 | 20 (14) | 7 | 1, 3 (rear doors), 6 (lift), 11 (ladder, lift) |
| **5 Bellamy's Home** | G/F | -31 .. 9 | -52 .. -24 | 4 | 1,060 | 23 (17) | 5 | 2 (store stairs, closet), 3, 11 (ladder) |
| **6 Service level** | B | -36 .. 31 | -37 .. 37 | 16 | 2,950 | 24 (15) | 9 | 1, 4, 7, 8, 10 (lift with two doors, boiler passage) |
| **7 Studio 1996** | B | -11 .. 11 | -24 .. -11 | 1 | 286 | 8 (3) | 4 | 6 (four doors) |
| **8 Chapel** | B | -7 .. 7 | -7 .. 7 | 1 | 196 | 0 (0) | 2 | 6 (two doors) |
| **9 East Wing** | G | 31 .. 81 | -19 .. 14 | 8 | 1,338 | 21 (10) | 3 | 1 (site door), 3 (link), 10 (east stairs) |
| **10 Level P** | B | 20 .. 81 | -20 .. 20 | 3 | 1,852 | 7 (6) | 3 | 6 (lift, boiler passage), 9 (east stairs) |
| **11 Above and roof** | C/R | -31 .. 34 | -52 .. 15 | 4 | 3,916 | 0 (0) | 3 | 4 (ladder), 5 (ladder), all by lift |
<!-- /plan -->

m² are corner to corner, holes and cubicles included; closed units are left out. District 11 counts the whole space above the ceilings: to walk on there are 235 m² of grating, the motor room and the roof.

**Reason, fear, and what you can trust there.** A district is not a corridor with a skin: each has its own fear, takes one comfort away and leaves one honest witness.

| District | Why a real mall has it | Its fear | Taken from you | What you can trust |
|---|---|---|---|---|
| **1 Ground street** with coffee corner, photo booth, toilets | the public spine; toilets are law | being visible from everywhere | cover | the clock, the glass roof, a lamp that only lights for movement |
| **2 Ground shops**: Bellamy's, Toy Kingdom, VoltHouse | the last three tenants worth the rent | shapes that are meant to look like people | your back | hangers that go on swinging |
| **3 Back of house**: rear corridors, staff room, stock | goods and staff never use the shoppers' street | being behind the scenery; you hear the shops through the wall | time: the light is on a button, 40 s | the click of the timer |
| **4 Upper street**: food court, cinema, arcade, playhouse, security, exit corridor | upper floors hold what people come for on purpose | places made for crowds, without one | silence, then noise | seats: a raised one is empty |
| **5 Bellamy's Home** | department stores keep furniture away from the street, with own stairs | a home that is not one: twenty rooms, no ceilings, somebody saying good night | footsteps: carpet | hard floor in the kitchen, bedsprings, the lamps |
| **6 Service level** | everything that keeps the mall alive | trespass; the dark itself | light | a drain that echoes, a hum that stops |
| **7 Studio 1996** | the display department's old stage | a shop window made for people | doing nothing: you are asked to join in | applause, which is always a little late |
| **8 Chapel** | older than the mall; the town would not let them remove it | none. Being seen by nobody | jokes | everything. Nothing ever happens here |
| **9 East Wing**: salon, portraits, pets, travel, dry fountain | closed in 2019 when the anchor tenant left; hoarding with a plain site door | a closed place where somebody goes on living | the right to be there | what is clean is used |
| **10 Level P** | parking under the East Wing; when the wing closed, its ramp was walled up with one unclaimed car inside | nothing to hide among, and light that walks | the dark as a friend | the lamps: one per bay, they only light for movement |
| **11 Above and roof** | walkways to lamps, sprinklers and the glass roof; lift motor room; roof hatch | that somebody sat here and watched | distance: you are the one who watches now | the view |

**Three faces.** Every main place is visited three times; the third time is worse because they remember.

| District | By day | At night | Changed |
|---|---|---|---|
| 1 | crowd, fountain, the last day's announcements; Gary's round | moon through the roof, green signs, one lit window | c5.21: chairs up, cones straight, plinth 8 beside the front doors |
| 2 | last sale, a boy hiding in the coats | three wires with your back to them; the first grille | c4.07: you stand in the window and help looks at you |
| 3 | a rack rolls through a swinging door, laughter behind it | a light you have to buy | c5.02: the light goes out behind you, section by section |
| 4 | burger, high scores, last screening | a stuck grille, eight screaming cabinets, a cinema in which nothing happens | c4.06: the cinema is full |
| 5 | families lying on beds, last prices, *his own desk for ninety-nine dollars* | twenty rooms by phone light, empty | c4.21: every bed is being made for the night. c4.25, from above: every chair is turned to the way he took |
| 6 | only a hum in the floor | one bulb on a timer, sixty backs, a trailer with eight crates | after c3.08: small, lit, ordinary. c4.05: the store is empty. All sixty are gone |
| 7 | c0.01, seven people holding still | dust, plinths, a television | c5.05: the audience has come |
| 8 | seen through the glass floor, one candle | somewhere to sit | c5.04: broken glass on the floor, still safe |
| 9 | hoarding: SEE YOU IN SPRING 2020!, a contractor carrying boards | swept floor, a lamp that has just gone out | c4.23: he comes home |
| 10 | a ticket machine by the entrance: DON'T LOSE YOUR TICKET! | on a monitor in c4.05: one car, washed | c4.24: your own lamp gives you away |
| 11 | dust falls from a ceiling tile during a take | c2.04, c4.04: steps overhead | c4.25: his chairs |

**Landmarks.** From the street and both galleries: the glass roof, the clock, the STARLITE sign; at least one of them is in sight from every point there. The clock (`street_clock`) hangs over the west end of the opening between the floors, four faces, on the mains: it stops at 23:41 with everything else, starts again with the engine at 01:47 and is two hours and six minutes slow from then on. Nobody corrects it. He, who puts everything back, walks past it. From the East Wing: the bright rectangle of the site door. On Level P: the lit window of the attendant's booth. In Home: a hanging board with room numbers. Above: the glass roof, from the other side.

### 2.2 Rooms that are new or changed

All 33 rooms of today that can be entered keep their rectangle and id; `restrooms` becomes the lobby of five rooms, as `08-mall-logic.md` asks (`wc_g_lobby` is its second name). Metres, corner to corner.

<!-- plan:rooms -->
| Id | What | Storey | x | z | m² |
|---|---|---|---|---|---|
| `restrooms` | toilet corridor, drinking fountain | G | 7 .. 17 | 12 .. 20 | 80 |
| `wc_g_men` | men's, three cubicles | G | 7 .. 11 | 14.2 .. 20 | 23 |
| `wc_g_access` | accessible, baby change, own door in the lobby | G | 11 .. 13.2 | 14.2 .. 17 | 6 |
| `wc_g_women` | women's, four cubicles | G | 13.2 .. 17 | 14.2 .. 20 | 22 |
| `janitor_g` | janitor's closet | G | 15.2 .. 17 | 12 .. 14.2 | 4 |
| `svc_g_n` | rear corridor, ground | G | -19 .. 31 | -27 .. -24 | 150 |
| `toys_stock` | toy stock room | G | -1 .. 9 | -33 .. -27 | 60 |
| `staff_room` | staff room, lockers, rota | G | 9 .. 19 | -33 .. -27 | 60 |
| `home_stairs` | Bellamy's own stairs | G | -24 .. -19 | -36 .. -24 | 60 |
| `svc_f_n` | rear corridor, upper | F | -26 .. 31 | -27 .. -24 | 171 |
| `wc_f` | toilets, upper, lobby | F | 7 .. 15 | 15 .. 24 | 72 |
| `wc_f_men` | men's, upper floor | F | 7 .. 11 | 17.2 .. 24 | 27 |
| `wc_f_women` | women's, upper floor | F | 11 .. 15 | 17.2 .. 24 | 27 |
| `wc_f_access` | accessible, upper floor | F | 7 .. 9.4 | 15 .. 17.2 | 5 |
| `first_aid` | first aid, lost property | F | 22 .. 28 | 15 .. 24 | 54 |
| `home_floor` | Bellamy's Home, west (rooms 1 to 10, 13, 14, 18, 19) | F | -31 .. -5 | -52 .. -27 | 650 |
| `home_beds` | Bellamy's Home, east (rooms 11, 12, 15, 16, 17, 20) | F | -5 .. 9 | -52 .. -36 | 224 |
| `home_stock` | furniture stock | F | -5 .. 9 | -36 .. -27 | 126 |
| `svc_b_n` | backstage corridor | B | -31 .. 11 | -27 .. -24 | 126 |
| `workshop` | display workshop with laundry corner | B | -23 .. -5 | -35 .. -27 | 144 |
| `costume_store` | costume store | B | -1 .. 11 | -37 .. -27 | 120 |
| `trailer` | trailer at the dock | B | 1.05 .. 3.55 | 24 .. 37 | 32 |
| `svc_b_e` | passage to the lift, east side | B | 20 .. 31 | -2 .. 2 | 44 |
| `park_lobby` | lift lobby, vending machine | B | 31 .. 37 | -4 .. 4 | 48 |
| `car_park` | Level P, 40 bays, booth, walled ramp | B | 37 .. 81 | -20 .. 20 | 1760 |
| `ew_street` | East Wing street | G | 31 .. 75 | -4 .. 4 | 352 |
| `ew_salon` | hair salon | G | 31 .. 43 | -16 .. -4 | 144 |
| `ew_portrait` | portrait studio | G | 43 .. 53 | -16 .. -4 | 120 |
| `ew_pets` | pet shop | G | 53 .. 65 | -16 .. -4 | 144 |
| `ew_travel` | travel agency | G | 65 .. 75 | -16 .. -4 | 120 |
| `ew_court` | court with dry fountain | G | 47 .. 61 | 4 .. 14 | 140 |
| `ew_end` | east end, stairs down | G | 75 .. 81 | -16 .. 12 | 168 |
| `ew_rear` | rear corridor of the wing | G | 31 .. 81 | -19 .. -16 | 150 |
| `ew_link` | link from the rear corridor to the wing | G | 31 .. 34 | -27 .. -19 | 24 |
| `cat_ring` | walkway round the glass roof | C | -14 .. 14 | -10 .. 15 | 700 |
| `cat_home` | walkway over Bellamy's Home | C | -31 .. 9 | -52 .. -10 | 1680 |
| `plant` | lift motor room, stop M | C | 14 .. 29 | -8 .. 8 | 240 |
| `roof` | roof | R | -14 .. 34 | -12 .. 15 | 1296 |
<!-- /plan -->

Labelled and never enterable, quiet, papered, without prompt or handle: `closed_shop_a`, `closed_shop_b`, `ew_vacant`, `ew_keys`, `ew_bank`, `mgmt`, `meter_room`.

**Bellamy's Home, the twenty rooms.** Walls 2.4 m, open above, each a set for photographs. Main aisle 2 m wide at z -41 to -39 over the whole width; cross aisle x -14 to -12 from the entrance to the north wall. Aisles carpet, kitchen (5), bathroom (4) and utility (18) hard floor.

| No. | Room | x | z | No. | Room | x | z |
|---|---|---|---|---|---|---|---|
| 1 | master bedroom | -19.7 .. -14 | -52 .. -46.5 | 11 | children's room | -5 .. 0 | -46.5 .. -41 |
| 2 | double bedroom | -19.7 .. -14 | -46.5 .. -41 | 12 | room with a loft bed | 0 .. 5 | -46.5 .. -41 |
| 3 | dressing room | -12 .. -5 | -46.5 .. -41 | 13 | garden set with shed | -31 .. -25.3 | -52 .. -46.5 |
| 4 | bathroom | -12 .. -5 | -52 .. -46.5 | **14** | **teenager's room** | **-19 .. -14** | **-39 .. -33** |
| 5 | kitchen with island | -31 .. -25.3 | -46.5 .. -41 | 15 | guest room | -5 .. 0 | -52 .. -46.5 |
| 6 | bunk room | -25.3 .. -19.7 | -52 .. -46.5 | 16 | nursery | 5 .. 9 | -46.5 .. -41 |
| 7 | corner sofa | -31 .. -24 | -33 .. -27 | 17 | home cinema | 0 .. 9 | -52 .. -46.5 |
| 8 | dining room | -31 .. -24 | -39 .. -33 | 18 | utility room | -12 .. -5 | -33 .. -27 |
| 9 | study | -25.3 .. -19.7 | -46.5 .. -41 | 19 | hall with coats | -19 .. -14 | -33 .. -27 |
| 10 | Grandma's parlour | -12 .. -5 | -39 .. -33 | 20 | empty floor, tape outline, a stack of flat boxes: YOUR ROOM HERE! | -5 .. 9 | -39 .. -36 |

The store's own stairs fill x -24 .. -19, z -36 .. -27 (well in the upper floor, rising north, top step at z -35, open to the main aisle). **The closet of room 14** stands against that stairwell at x -19, z -35. Its back is a real staff door: the decorators needed a wall there and built a closet front over it. By day Danny shuts himself in and falls out on the landing. At night it is the short way down: about 15 m from the entrance instead of 25 m, and it does not pass the dining room.

### 2.3 New doors

<!-- plan:doors -->
- **Ground:** `d_wc_m` 9, 14.2 (restrooms / wc_g_men) · `d_wc_w` 14.2, 14.2 (restrooms / wc_g_women) · `d_wc_acc` 12.1, 14.2 (restrooms / wc_g_access) · `d_wc_a` 15.2, 13.1 (restrooms / janitor_g) · `d_bell_rear` -12.6, -24 (svc_g_n / bellamys) · `d_toys_rear` 2.4, -24 (svc_g_n / toy_kingdom) · `d_volt_rear` 27.7, -24 (svc_g_n / volthouse) · `d_toysstock` 4, -27 (toys_stock / svc_g_n) · `d_staff` 14, -27 (staff_room / svc_g_n) · `d_home_arch` -21.6, -24 (home_stairs / bellamys) · `d_home_rear` -19, -25.3 (home_stairs / svc_g_n) · `d_link_a` 31, -25.5 (svc_g_n / ew_link) · `d_link_b` 32.5, -19 (ew_link / ew_rear) · `d_ew_site` 31, 0 (concourse_g / ew_street) · `d_ew_salon` 37, -4 (ew_salon / ew_street) · `d_ew_portrait` 48, -4 (ew_portrait / ew_street) · `d_ew_pets` 59, -4 (ew_pets / ew_street) · `d_ew_travel` 70, -4 (ew_travel / ew_street) · `d_ew_salon_r` 39, -16 (ew_rear / ew_salon) · `d_ew_portrait_r` 45.2, -16 (ew_rear / ew_portrait) · `d_ew_pets_r` 60, -16 (ew_rear / ew_pets) · `d_ew_travel_r` 72, -16 (ew_rear / ew_travel) · `d_ew_end` 75, 0 (ew_street / ew_end) · `d_ew_rear_end` 76.1, -16 (ew_rear / ew_end).
- **Upper:** `d_cin_rear` -14, -24 (svc_f_n / cinema) · `d_play_rear` -2, -24 (svc_f_n / playhouse) · `d_arc_rear` 27.6, -24 (svc_f_n / arcade) · `d_home_f` -13, -27 (home_floor / svc_f_n) · `d_homestock_f` 5, -27 (home_stock / svc_f_n) · `d_home_stock2` 6.5, -36 (home_beds / home_stock) · `d_closet_14` -19, -35 (home_floor) · `d_wc_f` 10, 15 (exit_corridor / wc_f) · `d_wc_f_m` 10.2, 17.2 (wc_f / wc_f_men) · `d_wc_f_w` 12, 17.2 (wc_f / wc_f_women) · `d_wc_f_acc` 9.4, 16.2 (wc_f_access / wc_f) · `d_firstaid` 27.2, 15 (exit_corridor / first_aid).
- **Below:** `d_stor_n` -27, -24 (svc_b_n / mannequin_storage) · `d_stage` -9.35, -24 (svc_b_n / studio_1996) · `d_work` -10, -27 (workshop / svc_b_n) · `d_work2` -20, -27 (workshop / svc_b_n) · `d_cost` 2, -27 (costume_store / svc_b_n) · `d_cost2` 9.5, -27 (costume_store / svc_b_n) · `d_dock` 2.3, 24 (loading / trailer) · `d_lift_b_e` 20, 0 (svc_b_e / LIFT) · `d_park_lob` 31, 0 (svc_b_e / park_lobby) · `d_boil_lob` 31, 3 (boiler / park_lobby) · `d_park` 37, 0 (park_lobby / car_park) · `d_stair_ew` 76.6, -11.75 (car_park).
- **Above:** `d_lift_m` 17, 0 (plant / LIFT) · `o_plant` 14, 0 (cat_ring / plant) · `o_cathome` 0, -10 (cat_home / cat_ring).
<!-- /plan -->
- `o_...` are openings without a leaf; Home's two halves and the East Wing's court are open to each other without any. `d_restrooms` of today has the second name `d_wc_g`; `d_bellamys`, `d_toys`, `d_volt`, `d_arcade` stay grilles.

Vertical ways: west stairs B-G-F, escalators G-F and lift B-G-F as today; the lift gets a fourth stop M (motor room) and on B a second door to the east. New: Bellamy's stairs G-F with the closet landing; east stairs G-B at x 78, z -5 to -11; ladder from the ring into the exit corridor (12, 13.5); ladder into Home (-7, -29); ladder from the motor room to the roof hatch (24, 5).

**Shortcuts that open by use, from the far side:** both ladders (folded up like loft ladders until somebody comes from above); the lift's second door; the cinema's rear door, which had carpet rolls leaning against it until c4.05, stacked by size in c4.06.

---

## 3. Why they go, and why not yet

The test of 13, 1b: the reason in the player's own words, without "locked", "blocked" or "the game". Kind: 1 purpose, 2 not known, 3 state of the building, 4 fear, 5 people, 6 one-way movement.

| Area | In the player's head before | Kind | What pulls them | Who comes early finds |
|---|---|---|---|---|
| Front doors | "A hundred and forty turns, and it slips. There's a door with a push bar upstairs." Later: "The motor has a brake." | 1 | nothing else is left | they may wind; see 3.1 |
| Emergency exit | "Finally. A door." | the exception | it says no once: chained outside, note readable through the glass | the same |
| Back of house | "Staff stuff." | 1, 2 | the quiet way round when somebody stands in the street | rota, a cardigan, the light button. It joins all shops: a reward |
| Toilets | "I'm fine." | 1 | a small room with a door, after c2.06 | no light before circuit A; a tap that drips |
| Toy Kingdom | "Cute. Later." | 1 | a small voice behind the grille | through the back door: bare shelves, one doll facing the street. She speaks when they have turned round |
| Bellamy's | "A coat shop. In the dark. With *them*." | 4 | A is first on Walt's map, and A is light. The grille hangs a metre up, as always | mannequins that are only mannequins. One looks towards the till |
| Playhouse, arcade | "Not in the mood." | 1 | phone at nine per cent; the charging bench and the Wi-Fi box hang on B | crawl in. The balls settle after they stop moving. On panel B a small lamp: WAITING FOR A |
| Cinema | "Definitely not in the mood." | 1 | C, the last one for the engine | the reel is laced and still. One seat is down |
| Service level | "Down there? With this light?" | 4 | the engine under the floor coughs, three tries, nearly catches | stairs open, one bulb, sixty backs. The engine's panel shows which circuits are missing. They come back up knowing the way |
| Loading bay, trailer | "Paper and pallets." | 1 | the gauge reads E, Walt's note: DIESEL'S ON THE DOCK | the can may be taken. Whoever opens the big door sees the trailer now; c3.21 then only plays its end |
| Archive | "Paper." | 1 | somebody is clapping in there | shelves, a television that is off |
| Studio | "It's a stage." | 1 | a television cart with a socket | seven plinths, dust, one clean footprint |
| Costume store, workshop | "I hear nothing in there, and I'd like to keep it that way." | 2 | the jingle, much too slow, up the dead hoist shaft from c4.04 on | a rail with six old suits. The camera on the eighth hanger has no power yet |
| Security | "Nobody's in there, Gary went home." | 1 | somebody up there is holding DOWN | door ajar, a yogurt, a kettle that is still warm |
| VoltHouse | "Dead TVs." | 3 | its grille finishes a movement it began at closing time, and every screen shows Danny | through the back door: standby lights; a vacuum bumps into the counter |
| Bellamy's Home | "Furniture." | 1 | on the monitors it is calm and lit, and the direct way is full | twenty rooms by phone light. In No. 14 his own desk, ninety-nine dollars |
| East Wing | "Building site. Been closed for years." By day: a contractor carries boards through the site door | 5, then 2 | on the radio somebody in there is laying a table | swept floor, bubbles, a lamp that has just gone out, warm. Never him |
| Level P | "Parking. I came by bus." | 1 | he has a car, so there is a road | a black hall and one very clean car |
| Above | "There's a button with no name on it. Huh." | 3, 2 | the lift stands up there, above the top floor, and Danny did not send it | after c3.08: a walkway and a folding chair. The seat is warm |
| Roof | "The smokers' place." | 1 | air, and one bar | sky. A text written here early stays a draft until c4.10 |

Ordinary shut doors (vacant units, management, meters) have papered glass or no handle, no prompt and no line, and there is always something better beside them. `ui_world_locked` is removed from the game world.

### 3.1 The long job: 140 turns
- **The machine.** From the inside: steel shutter, then the laminated glass doors, then, outside, the handles. Beside it a panel with UP and DOWN and a gearbox with a dial from 0 to 140 and a plate: HAND WINDING 140 TURNS. HANDLE AT INFO DESK. The first 40 turns only take the slack out of the slats, as on a real roller shutter; at 42 (30%) a hand's width of night shows at the floor.
- **Told once, by a man talking to the windows.** In c1.08, from the booth, one hears Gary wind down the grille of Toy Kingdom, whose motor died in spring. "Front one's a hundred and forty. Did it once, in '09. Couldn't lift my coffee for a week." Then he hangs the handle back on its hook.
- **Always possible.** Before c5.01: at 40 the handle comes back round in his hands, slowly, as if somebody stronger stood at the same shaft. The dial runs to 0. Nobody is there. It costs nothing. Danny: "...Okay. It slips. It's old." On Walt's map: *Front one slips by hand these days. Use the motor.*
- **After c4.08** the same happens and he sees the fingers on the shaft: long, white, a chip out of one nail.
- **In c5.01 it does not turn back.** That is the scare.
- **Why the glass does not help:** laminated, and behind the steel until the very end. **Why not both hands and force?** Try it. He is polite, and he does not get tired.

### 3.2 The three doors that open because of what the player did
| Door | What opens it |
|---|---|
| arcade grille | its own motor, with circuit B, from the inside |
| VoltHouse grille | the engine: it finishes the movement it started at closing time, and a vacuum under the edge keeps sending it up again |
| lift, all four stops | the engine |

---

## 4. The graph, and the proof that nobody can get stuck

```mermaid
flowchart TD
  D0[c2.21 bag, front doors: slips back at 40] --> E1[c2.02 emergency exit: chained outside]
  E1 --> K[c2.04 info desk: handle, torch, walkie, map]
  K --> A[c2.05 circuit A: light, toilets, torch cradle]
  A --> B[c2.07 circuit B: Wi-Fi, charging bench, arcade]
  B --> C[c2.09 circuit C: music, cinema, windows]
  C --> G{c3.07 engine}
  S[stairs down: always open] --> TV[c3.03 tape 1, phone charged]
  TV --> F[c3.21 dock: diesel]
  F --> G
  F --> T2[c3.04 tape 2]
  G --> L[lift, a third of the lights, VoltHouse]
  L --> W[c3.09 the window] --> T6[c3.10 tape 6] --> U[c4.01 UP. Somebody holds DOWN]
  U --> V[c4.02 screens] --> O[c4.04 security, empty]
  O --> P[c4.05 console fuse out; a hand switches A off]
  P --> H[c4.06 cinema, c4.21 Home] --> A2[c4.07 circuit A again; officers]
  A2 --> X[c4.08 the button works. It does not]
  X --> R[c4.22 the other radio] --> EW[c4.23 East Wing] --> LP[c4.24 Level P] --> AB[c4.25 above] --> RF[c4.09, c4.10 roof, the text]
  RF --> CR[c5.01 42 turns, chase] --> GL[c5.03 glass] --> CH[c5.04 chapel] --> PL[c5.05, c5.06 studio] --> DO[c5.07 98 turns, the glass]
  K -. handle .-> CR
  K -. handle .-> DO
```

**The facts the graph rests on**
1. **Every indoor way is open from c2.01 to the end.** Nothing closes behind the player in this plan. Three things depend on power: the arcade grille (circuit B), the VoltHouse grille and the lift (engine). Both shops also have a back door, and the stairs do what the lift does, except for the way above the ceiling, which is only needed after the engine has run.
2. **The order A, B, C is the battery's.** Walt's map: *In that order, she's picky.* On panels B and C a small lamp says what they wait for. An early visitor has lost nothing and now knows the room.
3. **What is needed:** the winding handle and the diesel can. Everything else helps and is never asked for. Tapes 1 and 2 belong to the story but stop nobody: whoever walks past a television finds it one door further on, on its cart, waiting. He wants it to be seen. The car key, the doll, the mouse, the coins, the chalk, the repair kit, the mannequin hand and all optional tapes can be missed.
4. **He puts things back.** Out of sight, 90 s after the player has gone further than 25 m away, a dropped tool is on its hook again. **It is never further from where it is needed than it was before:** a diesel can left halfway stands at the generator door, handle towards the player. Fuses lie six to a card in the arcade panel.
5. **One-way movements and the way back:**

| Movement | Beat | Way back |
|---|---|---|
| camera dies | c1.12 | none needed |
| crawl into the playhouse | c2.07 | same gap, staff door, rear corridor |
| lift leaves | c3.11, c4.25 | the lift, both stairs |
| waking up in VoltHouse | c4.08 | everything is where it was; the handle is back on its hook |
| fall through the glass | c5.03 | lift or west stairs. The hole in the floor has a rail and a way round |

6. **Every beat's `Setup` rebuilds the state from its id alone** (rule of 02, 9.6), so a save can never be worse than the plan.

**Checked by a small program, not by eye.** `check_layout.py` repeats it on the plan with every run.
- Every room can be reached from every other, before and after the engine runs.
- Any single door, stair or ladder may fail, and every needed place is still reachable. Three exceptions: the 8 m opening of the entrance, the door of the security office and the ladder to the roof. The first has no door leaf; the other two must never be animated shut.
- All orders in which a player can do, skip, lose or anticipate things from c2.01 on: **1,552 states, 0 without a way to the end.** The same search without rule 4 finds 2,466 dead ends in 5,004 states. So "he puts things back" has to be in the code before any tool is.
- **The search found one trap for the code.** If panel A is repaired in Chapter 4 by the handler of Chapter 2, the officers never come. There must be one handler per panel, and c4.07 must start from the fact "A is on again after c4.05", not from its own prompt. The same goes for the console fuse: taken out before the engine runs, it is back in its holder by c4.01.

---

## 5. The night on one page

| Minute | Clock | Beat | Verdict | Length | Where | What it is | Tension |
|---|---|---|---|---|---|---|---|
|  |  | **Chapter 0. 11 Views, 5.5 min** |  |  |  |  |  |
| 0 | 14 Jun 1996 | `c0.01` cold open | stays | 1 | Studio | posing for a crowd | 5 |
| 1 | 16:10 | `c0.02` refresh | stays | 2 | his room | eleven views | 1 |
| 3 | 16:25 | `c0.03` go live | changed | 2.5 | his room | packing the bag | 2 |
|  |  | **Chapter 1. Recording, 25.5 min** |  |  |  |  |  |
| 6 | 17:40 | `c1.01` intro takes | stays | 2.5 | Atrium | the intro, three takes | 1 |
| 8 | 18:00 | `c1.02` mascot selfie | stays | 2.5 | Atrium | the hug | 2 |
| 10 | 18:30 | `c1.21` ready or not | **NEW** | 2 | Bellamy's | hide-and-seek in the coats | 2 |
| 12 | 19:00 | c1.03 to c1.06, two of four | stays | 4.5 | Upper street, shops | two daft challenges | 1 |
| 17 | 20:25 | `c1.07` dinners ready | stays | 2 | Entrance | Mom calls | 3 |
| 19 | 20:50 | `c1.08` closing time | stays | 3 | Photo booth | Gary closes the mall | 4 |
| 22 | 21:45 | `c1.09` mall is yours | changed | 3.5 | Everywhere | it is all ours; where to sleep | 1 |
| 26 | 22:40 | `c1.10` scooter run | stays | 1.5 | Upper street | scooter laps | 1 |
| 27 | 23:20 | `c1.11` whos filming | stays | 2.5 | Bellamy's window | who is filming? | 4 |
| 30 | 23:41 | `c1.12` eighty four percent | stays | 1.5 | Atrium | the lights come towards him | 7 |
|  |  | **Chapter 2. Good Luck, 34 min** |  |  |  |  |  |
| 31 | 23:42 | `c2.01` first person | stays | 2 | Atrium | 900 becomes 1 | 6 |
| 33 | 23:45 | `c2.21` get your bag | **NEW** | 1.5 | Camp, front doors | the bed is turned down | 5 |
| 34 | 23:50 | `c2.02` exit wont open | changed | 2.5 | Exit corridor | the first no | 6 |
| 37 | 23:55 | `c2.03` the closet voicemail | changed | 2 | Exit corridor | don't look at it, honey | 3 |
| 39 | 00:00 | `c2.04` good luck doll | changed | 3.5 | Info desk, Toy Kingdom | a small voice, the first grille | 4 |
| 42 | 00:07 | `c2.05` bellamys three wires | changed | 4.5 | Bellamy's | three wires, somebody copies you | 7 |
| 47 | 00:15 | `c2.06` under the lamp | stays | 2.5 | Ground street | he comes when you stare | 8 |
| 50 | 00:19 | `c2.22` the light comes on | **NEW** | 2.5 | Toilets | the lamp comes on | 6 |
| 52 | 00:24 | `c2.07` arcade noise | changed | 4 | Playhouse, arcade | eight machines scream | 8 |
| 56 | 00:29 | `c2.23` look what i did | **NEW** | 1 | Gallery | two lit pieces of mall | 2 |
| 57 | 00:31 | `c2.08` corner of your eye | stays | 1.5 | Upper street | two rules at once | 7 |
| 58 | 00:35 | `c2.09` nothing happens | stays | 4 | Cinema | nothing happens | 6 |
| 62 | 00:44 | `c2.10` music is on | changed | 2.5 | Whole mall, stairs | it all comes on, and goes | 8 |
|  |  | **Chapter 3. The Living Window, 31 min** |  |  |  |  |  |
| 65 | 00:50 | `c3.01` light is looking | stays | 2.5 | Service level | light is gaze | 6 |
| 68 | 00:56 | `c3.02` sixty one | changed | 4.5 | Mannequin store | one is not stock | 7 |
| 72 | 01:04 | `c3.03` tape opening day | changed | 3.5 | Studio 1996 | clap! | 2 |
| 76 | 01:12 | `c3.21` the dock | **NEW** | 3.5 | Loading bay | eight crates | 7 |
| 79 | 01:20 | `c3.04` tape hour nine | changed | 2.5 | Archive | every button works | 5 |
| 82 | 01:28 | `c3.05` chapel | stays | 2.5 | Chapel | sit a minute | 1 |
| 84 | 01:33 | `c3.06` someone on the glass | changed | 1 | Chapel, ring | both hands full | 7 |
| 85 | 01:38 | `c3.07` generator | changed | 3.5 | Generator | six seconds with the back turned | 8 |
| 88 | 01:47 | `c3.08` lights on | stays | 1.5 | Generator | how close they were | 6 |
| 90 | 01:50 | `c3.09` nells window | stays | 3 | Studio 1996 | he corrects your chin | 9 |
| 93 | 01:56 | `c3.10` tape the line | stays | 2.5 | Studio 1996 | what they laughed at | 6 |
| 96 | 02:02 | `c3.11` going up | changed | 0.5 | Lift | LOAD: 2 | 3 |
|  |  | **Chapter 4. Don't Look, 42 min** |  |  |  |  |  |
| 96 | 02:04 | `c4.01` night lock | changed | 2 | Entrance | somebody holds DOWN | 6 |
| 98 | 02:08 | `c4.02` tv wall | changed | 3 | VoltHouse | you, from behind, now | 7 |
| 101 | 02:14 | `c4.03` toy alarm | changed | 1 | Toy Kingdom | a floor that claps | 7 |
| 102 | 02:18 | `c4.04` security office | changed | 2.5 | Security | the chair is warm | 3 |
| 104 | 02:24 | `c4.05` four feeds | changed | 2 | Security | what you see can see you | 6 |
| 106 | 02:29 | `c4.06` walk it from memory | changed | 2.5 | Gallery, full cinema | by heart, through a full house | 7 |
| 109 | 02:33 | `c4.21` good night | **NEW** | 4.5 | Bellamy's Home | somebody is in your place | 8 |
| 114 | 02:40 | `c4.07` help arrives | stays | 3.5 | Bellamy's | help looks at you | 9 |
| 117 | 02:50 | `c4.08` credits | changed | 2 | Entrance, VoltHouse | it is over. It is not | 4 |
| 119 | 02:53 | `c4.22` eight plates | **NEW** | 1.5 | VoltHouse | somebody lays a table | 2 |
| 120 | 02:55 | `c4.23` he lives here | **NEW** | 4.5 | East Wing | we are in his house | 7 |
| 125 | 03:02 | `c4.24` level p | **NEW** | 3 | Level P | lights that walk | 8 |
| 128 | 03:07 | `c4.25` above | **NEW** | 2.5 | Above the ceiling | where he watched from | 4 |
| 130 | 03:12 | `c4.09` crackers | moved | 3.5 | Roof | sky, dinner | 1 |
| 134 | 03:12 | `c4.10` unique viewers | moved | 4 | Roof | one viewer | 5 |
|  |  | **Chapter 5. Hour 24, 15 min** |  |  |  |  |  |
| 138 | 04:40 | `c5.21` last round | **NEW** | 1.5 | Whole mall | the mall, closed properly | 6 |
| 140 | 04:43 | `c5.01` the crank | changed | 1.5 | Entrance | forty-two turns | 8 |
| 141 | 04:45 | `c5.02` the loop | changed | 3 | Whole mall | run | 10 |
| 144 | 04:48 | `c5.03` the glass | stays | 1 | Atrium | the glass | 9 |
| 145 | 04:50 | `c5.04` quiet | stays | 2 | Chapel | ears ringing | 2 |
| 147 | 04:56 | `c5.05` eight plinths | stays | 3.5 | Studio 1996 | tag 8 | 9 |
| 150 | 05:01 | `c5.06` his hand | stays | 0.5 | Studio 1996 | a hand held out | 7 |
| 151 | 05:04 | `c5.07` the door | changed | 2 | Entrance | ninety-eight turns, the second no | 6 |
|  |  | **Morning, 5 min** |  |  |  |  |  |
| 153 | dawn | ending, epilogue | 09 file | 5 | - | one of five | 3 |

**Sum:** Chapter 0 5.5, Chapter 1 25.5, Chapter 2 34, Chapter 3 31, Chapter 4 42, Chapter 5 15, Morning 5 = **158 minutes** (decision 12 of `00-decisions.md`: 150 to 160). Tapes, the album, *Occupied*, supper and side rooms come on top, about fifty for somebody who takes everything (02, 9.7).

```
10 |                                                                                              ##
 9 |                                                            ##             ###                ### ###
 8 |                               ## ####   ###            ### ##          ######     ###       #### ###
 7 |                   ##       ##### #####  ### ###  ###   ### ##   ###   #######  ######       #### ###
 6 |                   ### ##   ####################  ###   ############ #########  ######      ##### ####
 5 |#                  ######   ####################  ##### ############ #########  ######   ######## ####
 4 |#           ###   ####### ######################  ##### ############ ##################  ######## ####
 3 |#          ####   ##############################  ##### ###############################  ######## ########
 2 |# ## ####  ####   ##################################### ###############################  #################
 1 |##########################################################################################################
   +0--1----------------2----------------------3--------------------4---------------------------5---------e---
```

One column is about a minute and a half; a digit marks where a chapter begins, `e` the ending.

- **Real rests** (tension 3 or lower, nothing can happen, the fourth note may sound): c2.03, c2.23, c3.03, c3.05, c3.11, c4.04, c4.22, c4.09, c5.04. The cinema (c2.09) looks like one. Nothing happens there either, but nobody tells the player.
- **Longest stretch without a rest:** 17 minutes (c2.04 to c2.07), 14.5 in Chapter 4 (c4.05 to c4.08).
- **From c4.25 to c4.10 nothing can happen for ten minutes,** as `10-player-mind.md` asks.
- **Five big scares, unchanged:** c2.05, c3.02, c3.09, c4.02, c5.01. The new beats add none.
- **Something new:** ability or rule every 10 to 15 minutes (hiding 10, winding 39, circuits 42, second gaze rule 47, noise 52, light as gaze 65, counting 68, hauling 76, both hands full 84, screens count 98, lamps against cameras 104, somebody in your place 109, hearing where he is 120, your own lamp 125, above 128, the known way at speed 141); a new or changed district at least every 20.

### 5.1 Walked, not guessed

Minutes each kind of player needs when `walk_night.py` walks the plan: furniture, doors as they stand in that beat, stairs, lift, looking round in new and changed rooms, hiding, going astray, dying now and then. How long people look and how fast their hands are is an assumption; the ways and the speeds are not.

<!-- plan:minutes -->
| Chapter | Planned | Careful | Reckless | Lost | Longest stretch without event, seconds, careful / lost |
|---|---|---|---|---|---|
| 0 11 Views | 5.5 | 6 | 6 | 6 | 0 / 0 |
| 1 Recording | 25.5 | 31 | 19 | 31 | 19 / 23 |
| 2 Good Luck | 34 | 39 | 23 | 44 | 20 / 26 |
| 3 The Living Window | 31 | 34 | 23 | 37 | 14 / 14 |
| 4 Don't Look | 42 | 54 | 32 | 52 | 22 / 37 |
| 5 Hour 24 | 15 | 18 | 10 | 15 | 24 / 24 |
| **All, with the morning** | **158** | **186** | **117** | **190** |  |
<!-- /plan -->

**Long walks.** Every way of the careful player that takes 20 seconds or more, and what happens on it. Nothing is empty for longer than 25 seconds for somebody who knows where he goes; a lost player has up to 37 seconds in the big halls (Level P), and there the lamps are the event.

<!-- plan:walks -->
| Beat | From | To | Metres | Seconds | On the way |
|---|---|---|---|---|---|
| `c1.03-06` | `bellamys_counter` | `food_counter` | 51 | 28 | the crowd comes the other way, bags on both arms |
| `c1.07` | `arcade_cabinet` | `main_doors` | 51 | 27 | the last families leave; grilles start to rattle |
| `c1.09` | `camp_sofa` | `cinema_popcorn` | 59 | 31 | he whispers his plan, then notices he need not whisper |
| `c1.11` | `scooter_start` | `bellamys_window_l` | 47 | 25 | cones, one of them upright again |
| `c2.04` | `exit_corridor_mid` | `info_hook` | 43 | 24 | two steps overhead, then none |
| `c2.06` | `bellamys_center` | `corridor_g_e` | 56 | 22 | somebody under a lamp |
| `c2.07` | `wc_w_stall` | `play_door` | 42 | 31 | the lamp in the street is still on; nobody is under it |
| `c2.10` | `stairs_f_door` | `stairs_b_door` | 16 | 22 | all lights, then none; a hand lamp in the dead hoist |
| `c4.24` | `salon_lamp` | `park_stairs` | 49 | 36 | seven coats on hooks, and an eighth hook |
| `c4.25` | `lift_b_e_door` | `cat_chair_fountain` | 16 | 28 | crackers from the machine; the lift counts down from M |
| `c4.25` | `cat_chair_camp` | `cat_chair_bell` | 60 | 23 | the glass roof from the other side |
| `c4.09` | `cat_chair_bell` | `roof_edge` | 94 | 46 | dust falls through the light; the ladder; the dust on its rungs is untouched |
| `c5.21` | `roof_signal` | `camp_sofa` | 69 | 55 | grey light in the glass roof; the first tidy room |
| `c5.07` | `studio_plinth_7` | `shutter_shaft` | 60 | 37 | in the lift: LOAD: 1; steps, half a beat late |
<!-- /plan -->

The last lap (c5.02) is 178 metres in 54 seconds and has something every few metres. The fall in c5.03 is no walk.

---

## 6. The beats

Each card: **Mind** (what they believe and want), **Goal** (words on the screen or in his head), **Main way** and **Side way**, the three ways of playing, **Hide** (the two places that matter, distance on foot from the middle of the beat; full list in section 7), **Ways out**, **Threat**, **Step** on the ladders of section 9, **Answer** (what the night does with it). "As in 02" means: picture, sound and lines of the beat sheet stand.

### Chapter 0. "11 Views"

**`c0.01_cold_open`** · stays · minute 0, 1 min · 14 Jun 1996 · tension 5 · Studio
- **Mind.** "What is this?" No belief yet. **Goal.** `DON'T MOVE.`
- **Main way.** None. Hands on the shoulders, applause, noon light.
- **Side way.** Look away from the crowd. It is counted, never mentioned.
- **Careful:** holds still. **Reckless:** tests it at once. **Streaming:** looks for the camera.
- **Hide.** None. **Ways out.** The cut.
- **Threat.** None that can hurt. **Step.** Standing still 1.
- **Answer.** As in 02. The voice in the dark is Ricky's.

**`c0.02_refresh`** · stays · minute 1, 2 min · 16:10 · tension 1 · his room
- **Mind.** At home, and a little ashamed on his behalf: a man of 29 in the room he left at eighteen. **Goal.** In his head: "Refresh the page"
- **Main way.** Desk, page, his mother through the door.
- **Side way.** The desk lamp clicks. The closet door never quite shuts; a black suit hangs inside, in plastic. Nine moving boxes, taped since April; on the shelf a shoebox in his mother's hand (02, 9.3).
- **Careful:** reads everything. **Reckless:** refreshes like mad. **Streaming:** reads the comments aloud.
- **Hide.** None. The closet is shown, not offered. **Ways out.** The bag.
- **Threat.** None. **Step.** Watching 1.
- **Answer.** As in 02. Lamp and closet must be touchable: room 14 gives both back in c4.21, without the boxes.

**`c0.03_go_live`** · changed · minute 3, 2.5 min · 16:25 · tension 2 · his room
- **Mind.** "Let's go already." **Goal.** "Pack your bag"
- **Main way.** Camera, power bank, sleeping bag, the rig in its shrink-wrap go into the blue backpack. One place is left, three things want it: cards, a plush, the photo from the desk.
- **Side way.** The locked album. Zoe's voice message about Saturday.
- **Careful:** tries the album. **Reckless:** clicks Go Live. **Streaming:** reads all stream titles aloud.
- **Hide.** None. **Ways out.** The front door; he goes in his canvas work jacket, the warm one stays on its hook on the door.
- **Threat.** None. **Step.** The only inventory rule: hands and bag.
- **Answer.** The retake and Zoe's message are as `09-endings.md` asks. On the roof the bag is emptied again, and nothing in it is new.

### Chapter 1. "Recording"

Daytime is where the fear is paid for. Section 11 lists what must be planted.

**`c1.01_intro_takes`** · stays · minute 6, 2.5 min · 17:40 · tension 1 · Atrium
- **Mind.** Fun. **Goal.** as in 02
- **Main way.** Three takes at the fountain. In the picture behind him, unremarked: the green exit sign upstairs, the East Wing hoarding, a small boy who photobombs.
- **Side way.** The entrance: ticket machine for the car park, DON'T LOSE YOUR TICKET! Everybody who comes by bus walks past it.
- **Careful:** one good take. **Reckless:** jokes. **Streaming:** "One for safety."
- **Hide.** Not yet. **Ways out.** The whole street.
- **Threat.** None. **Step.** Watching 1.
- **Answer.** The floor hums for five seconds: Walt's weekly engine test. Danny: "Did the floor just burp?" A little dust falls from a ceiling tile into take two.

**`c1.02_mascot_selfie`** · stays · minute 8, 2.5 min · 18:00 · tension 2 · Atrium
- **Mind.** "Aw." **Goal.** as in 02
- **Main way.** The hug, held half a beat too long.
- **Side way.** The boy's cap on the floor, 25 s.
- **Careful:** waves back. **Reckless:** hugs. **Streaming:** films.
- **Hide.** Not yet.
- **Threat.** None. **Step.** Return 1 (`09`).
- **Answer.** As in 02.

**`c1.21_ready_or_not`** · **NEW** · minute 10, 2 min · 18:30 · tension 2 · Bellamy's
- **Mind.** "Cute kid." Then nothing at all: he plays and forgets that he is at work. **Goal.** "Hide. He's counting to twenty."
- **Main way.** The boy from the first take wants to play (with his cap, if the player gave it back; without it he does not mention it). His mother stands at the till, six metres off, and nods. Danny hides anywhere in Bellamy's. The boy finds him and says how: "I saw your shoes." "The hangers were talking." "You breathe really loud." And, with respect: "You really hid. My dad does it from the couch." Then they swap, and the player searches.
- **Side way.** Up the store's own stairs to Bellamy's Home: families on beds, last-day prices. In room 14 stands a desk. "That's my desk. That is literally my desk. Ninety-nine dollars." The closet beside it "goes somewhere", says a girl with a price gun: shut yourself in and you fall out on the stairs.
- **Careful:** stands on the stool behind the curtain. **Reckless:** crouches in the nearest rack. **Streaming:** lets the chat give the boy away.
- **Hide.** `hide_rack_1` (rack, poor, 1 m) · `hide_fitting_1` (curtain, good, 16 m); free choice, all of Bellamy's. **Ways out.** Street, store stairs, rear door.
- **Threat.** None. **Step.** Hiding 1, counting 1. A child teaches feet, noise and breath: three rules that matter later.
- **Answer.** While it is the boy's turn to hide his mother turns round from the till, first cross, then frightened; then she sees a grown man with a camera between the racks. The player can say "He's in the coats" or say nothing. Say nothing, and after ten seconds he climbs out by himself; she kneels and holds him too tight. No comment. *A mother looks for somebody who is hiding, and the player knows where he is.*

**`c1.03-06`** · stays · minute 12, 4.5 min · 19:00 · tension 1 · Upper street, shops
- **Mind.** Freedom with a time limit. **Goal.** one of the open bits
- **Main way.** Two of four, in any order, as coded: food court, haul, mannequin contest, arcade. In the street the crowd comes the other way, bags on both arms; in the food court the chairs already go up on the empty tables.
- **Side way.** Last screening, last prices, a rack that rolls through a swinging door behind the shops.
- **Careful:** reads signs. **Reckless:** does the loudest bit. **Streaming:** does all for the count.
- **Hide.** Not needed. **Ways out.** Everywhere.
- **Threat.** None. **Step.** Standing still 1 again (c1.04); circuits 1: the arcade manager resets a cabinet at panel B.
- **Answer.** As in 02. c1.04 and c1.05 teach most; the lit sign steers gently to them.

**`c1.07_dinners_ready`** · stays · minute 17, 2 min · 20:25 · tension 3 · Entrance
- **Mind.** A warm sting. **Goal.** "Find a place to hide before closing."
- **Main way.** The last families leave. Mom calls. The front doors simply work; the chain hangs open on the outer handle with its tag.
- **Side way.** *Supper* (`c1.07b`), for those who really go home.
- **Careful:** stays on the line. **Reckless:** "Mom, I'm live." **Streaming:** turns the call into a bit.
- **Hide.** Not needed. **Ways out.** The front doors, for the last time without a question.
- **Threat.** None. **Step.** Calling for help 1.
- **Answer.** Belongs to `09-endings.md`.

**`c1.08_closing_time`** · stays · minute 19, 3 min · 20:50 · tension 4 · Photo booth
- **Mind.** Afraid of being caught. A pleasant fear. **Goal.** "Stay hidden until the guard leaves"
- **Main way.** The photo booth, as coded. From there one hears a mall being closed: grilles, keys, chairs. Far off, in the toilets, an arm waves at a forgetful lamp: "I'm still in here!" At Toy Kingdom he winds by hand; its motor died in spring. "Front one's a hundred and forty. Did it once, in '09. Couldn't lift my coffee for a week." He hangs the handle back on its hook. He leaves Bellamy's grille a metre up, thirty-two years' habit.
- **Side way.** Step out to him. He walks you to the door; `09` answers it.
- **Careful:** holds the breath as he passes. **Reckless:** peeks round the curtain. **Streaming:** whispers to chat, and the phone lights the cloth: "Sir. Come on."
- **Hide.** `hide_coffee_sofa` (cover, poor, 16 m) · `hide_photo_booth` (booth, good, 1 m); the booth is safe if feet, light and breath are minded. **Ways out.** The front doors, until the shutter is down.
- **Threat.** Gary, kind. **Step.** Hiding 2: need it; front shutter 1 (he holds DOWN for twenty-five seconds); light that notices you 1.
- **Answer.** His flashlight rests on the sneakers. He pulls the curtain straight. "'Night, everybody." The four photos lie in the tray.

**`c1.09_mall_is_yours`** · changed · minute 22, 3.5 min · 21:45 · tension 1 · Everywhere
- **Mind.** Joy, then ownership. **Goal.** "Do whatever you want"
- **Main way.** Toys as in 02. Then: **where do you want to sleep?** The sofa at the coffee corner (default), the ball pit, the front row of the cinema. Danny unrolls the sleeping bag and leaves the backpack there.
- **Side way.** Every shop he can see into. Warm popcorn: the cleaning cart still stands in the doorway.
- **Careful:** picks the wall behind the sofa. **Reckless:** the ball pit. **Streaming:** the cinema, "for the thumbnail".
- **Hide.** `hide_ballpit` (ball pit, good, 6 m) · `hide_slide` (box, good, 8 m); as toys. **Ways out.** Everywhere.
- **Threat.** None. **Step.** The only place in the game the player has declared safe.
- **Answer.** Nothing punishes it. The night comes back to it three times: c2.21, c4.25, c5.21.

**`c1.10_scooter_run`** · stays · minute 26, 1.5 min · 22:40 · tension 1 · Upper street
- **Mind.** Fast, loud, happy. **Goal.** "Beat your best lap"
- **Main way.** Two laps on the upper floor: past the cinema, through the food court, south gallery, east gallery. It is the upper half of the last chase the other way round, driven laughing.
- **Side way.** A cone race in the food court.
- **Careful:** clean lap. **Reckless:** through the cones. **Streaming:** talks all the way.
- **Hide.** Not needed.
- **Threat.** None. **Step.** The known way 1.
- **Answer.** On lap two one cone stands upright again (slot 1).

**`c1.11_whos_filming`** · stays · minute 27, 2.5 min · 23:20 · tension 4 · Bellamy's window
- **Mind.** "One more, then bed." **Goal.** "One more shot, then sleep"
- **Main way.** Bellamy's window, seven figures. The picture moves. Nobody holds it.
- **Side way.** No. 7 has a hand half raised. "She's waving. ...Hi."
- **Careful:** says good night properly. **Reckless:** hurries. **Streaming:** asks for one more take.
- **Hide.** `hide_rack_2` (rack, poor, 10 m) · `hide_photo_booth` (booth, good, 19 m); the nearest is his own window display; not needed. **Ways out.** Street, west stairs.
- **Threat.** Him, unseen. **Step.** Watching 2, seriously.
- **Answer.** The rig is still in its shrink-wrap, in the bag at the camp. Needs a spare line for the sofa and the cinema: "Bed is a couch."

**`c1.12_eighty_four_percent`** · stays · minute 30, 1.5 min · 23:41 · tension 7 · Atrium
- **Mind.** "Cut. I said cut." **Goal.** none
- **Main way.** The lamps go out towards him, section by section, from the entrance to the fountain.
- **Careful:** stands. **Reckless:** runs. **Streaming:** tells the viewers to relax.
- **Hide.** None in time. **Ways out.** None; the camera dies, the player falls into his eyes.
- **Threat.** The dark. **Step.** Circuits 2: need them.
- **Answer.** As in 02.

### Chapter 2. "Good Luck"

Main fear: turning your back. Each circuit gives something back to him personally. A is light. B is the phone. C is music, so that he need not hear his own shoes.

**`c2.01_first_person`** · stays · minute 31, 2 min · 23:42 · tension 6 · Atrium
- **Mind.** The floor is gone. 900 has become 1. **Goal.** none for forty seconds, then "Find your phone"
- **Main way.** The fountain, moonlight, the phone's lamp.
- **Careful:** turns in circles. **Reckless:** runs at once. **Streaming:** talks to the one viewer.
- **Hide.** `hide_info` (cover, poor, 8 m) · `hide_cart_g` (cover, poor, 11 m); nobody comes. **Ways out.** Everywhere.
- **Threat.** None. It is only dark. **Step.** An answer (`09`); circuits 2: one section is left.
- **Answer.** `why did you stop talking`.

**`c2.21_get_your_bag`** · **NEW** · minute 33, 1.5 min · 23:45 · tension 5 · Camp, front doors
- **Mind.** "Okay. Joke's over. Bag, bus, home." **Goal.** "Get your bag. Go home."
- **Main way.** To the camp. The sleeping bag is folded back at one corner, the way hotels do it. The water bottle stands within reach, label to the front. He takes the backpack. "...Did I do that?" Then the front doors: steel from top to bottom, UP is dead, a dial at 0, HAND WINDING 140 TURNS. HANDLE AT INFO DESK.
- **Side way.** The other order: doors first. Or straight to the handle, and wind: section 3.1.
- **Careful:** walks round the bed first. **Reckless:** grabs it and runs. **Streaming:** films the corner; the chat argues whether he did it himself.
- **Hide.** `hide_coffee_sofa` (cover, poor, 5 m) · `hide_photo_booth` (booth, good, 16 m); offered, not needed. **Ways out.** Street, both stairs.
- **Threat.** None. No sound, no music. **Step.** Front shutter 2: need it.
- **Answer.** The first kindness. It can be explained. The player explains it.

**`c2.02_exit_wont_open`** · changed · minute 34, 2.5 min · 23:50 · tension 6 · Exit corridor
- **Mind.** Hope with a push bar. He sprints. **Goal.** "Get to the emergency exit"
- **Main way.** Past Toy Kingdom a small voice behind the grille: "Hello! Good luck!" He runs on. Up the stopped escalator, along the exit corridor, against the bar. The door gives five centimetres and meets a chain. He reaches through the gap for the lock, the door falls back, and a link of the chain opens the palm of his right hand. Through the wired glass: FIRE STAIR CLOSED FOR HANDOVER. USE MAIN ENTRANCE. *Halvorsen Site Services.*
- **Side way.** First-aid room and small toilets on the same corridor.
- **Careful:** reads the note, calls 911. **Reckless:** throws the chair at the glass. **Streaming:** asks the one viewer to call somebody.
- **Hide.** `hide_locker_sec` (locker, poor, 39 m) · `hide_wc_f` (stall, good, 35 m); far, and nothing hunts. **Ways out.** Back along the corridor.
- **Blood.** The chain on the outside opens his palm. From here on the hand leaves marks: on the handle, on the glass of the phone, on a switch. (Danny, right hand; fresh)
- **Threat.** The first sound in the dark (slot 2). **Step.** Calling for help 2.
- **Answer.** **The first no.** It gives its reason. Now the list appears on his phone, in his own words: *light. phone. front door. home.*

**`c2.03_the_closet_voicemail`** · changed · minute 37, 2 min · 23:55 · tension 3 · Exit corridor
- **Mind.** "Something stands at the end of this corridor." **Goal.** "Info desk. Light first."
- **Main way.** Voicemails 1 and 2, sitting against the door or walking. Both corridor doors stay open. Nothing may appear while she speaks.
- **Side way.** Keep walking; her voice goes on in the gallery.
- **Careful:** listens. **Reckless:** runs with her voice in his ear. **Streaming:** replays "honey".
- **Hide.** `hide_locker_sec` (locker, poor, 23 m) · `hide_wc_f` (stall, good, 19 m); not needed. **Ways out.** Corridor, small toilets.
- **Threat.** None. A real rest. **Step.** Calling for help 3.
- **Answer.** They get the rule instead of the scare: don't look at it, it gets bored. A fire door closes behind them, softly, as fire doors do. It opens again at a touch.

**`c2.04_good_luck_doll`** · changed · minute 39, 3.5 min · 00:00 · tension 4 · Info desk, Toy Kingdom
- **Mind.** "That was a kid. Is it *that* kid?" Somebody needs him. Whoever kept quiet in c1.21 feels it. **Goal.** "Somebody's in Toy Kingdom"
- **Main way.** Information desk: the winding handle on its hook, Gary's spare torch in its cradle, a walkie-talkie that is on, Walt's map. On the way there, still on the gallery, two steps overhead, then none. Then the grille, wound by hand, in peace. Bare shelves and one doll, facing the door.
- **Side way.** Round the back: rear corridor, stock room, no winding at all. She faces the street; when she speaks the player stands behind her.
- **Careful:** winds a turn, listens, winds a turn. **Reckless:** winds it all and shouts "Kid?" **Streaming:** films the one lit shelf.
- **Hide.** `hide_train_table` (under, poor, 3 m) · `hide_toy_tent` (box, good, 7 m); room to learn, no hunter. **Ways out.** Grille, stock door, rear door.
- **Threat.** One mannequin with its face to the wall; never moves. **Step.** Front shutter 3: in peace. **What winds up winds down as well.** Kit: handle, torch, walkie, map; the doll is a choice.
- **Answer.** It is not the boy. The relief is real. "Hello! Good luck!" "...Thanks." On the walkie: bubbles, a radio playing low, a chair. Walt's map says that anything with a motor wants the big engine downstairs, and one more word squeezes into the list: *engine*.

**`c2.05_bellamys_three_wires`** · changed · minute 42, 4.5 min · 00:07 · tension 7 · Bellamy's
- **Mind.** Wants light. Hates having to turn round. **Goal.** "Get some light"
- **Main way.** Under the grille Gary left hanging, past the racks, to the panel behind the returns rail at the back. Three wires, three holds. Then out, past something that has copied his crouch.
- **Side way.** The fitting rooms: three curtains, one pair of feet. A mannequin's.
- **Careful:** pushes the coats aside for a view first. **Reckless:** starts at once. **Streaming:** films it, his first crowd since midnight.
- **Hide.** `hide_rack_2` (rack, poor, 11 m) · `hide_fitting_1` (curtain, good, 2 m); the first places that count. **Ways out.** Street; dark rear door behind him; store stairs. The known fear or the unknown one.
- **Threat.** One mannequin, only while he works; during the first wire nothing moves at all. A pale hand lies on a hanger that still swings. Slot 3. **Step.** Circuits 3: in peace, almost. Standing still 2: now somebody does it to him.
- **Answer.** A brings a third of the ground floor west, the toilets and the torch cradle, for as long as the battery lasts.

**`c2.06_under_the_lamp`** · stays · minute 47, 2.5 min · 00:15 · tension 8 · Ground street
- **Mind.** Proud of the new rule: *I look, it stops.* **Goal.** "Go up to the arcade"
- **Main way.** Across the lit street. Ahead, under a lamp, somebody stands, yellow and patient. The rule that just saved them pulls him near.
- **Side way.** The rear corridor: push button, forty seconds of light, nobody there. Longer.
- **Careful:** eyes on the floor, walks past. **Reckless:** stares him nearer, then runs. **Streaming:** zooms in.
- **Hide.** `hide_cart_g` (cover, poor, 3 m) · `hide_info` (cover, poor, 11 m); he walks past, slowly, without looking in. **Ways out.** Street west, toilets, rear corridor through any shop.
- **Threat.** Peeky, first time by night. **Step.** The second gaze rule: looking can be wrong.
- **Answer.** As in 02 (slot 4).

**`c2.22_the_light_comes_on`** · **NEW** · minute 50, 2.5 min · 00:19 · tension 6 · Toilets
- **Mind.** Startled people run back to light. "Door. Small room. Breathe." **Goal.** "Get off the street for a minute"
- **Main way.** The lamp comes on for him. Water over the open palm, his face. A minute of nothing. Then a scrape in the lobby: cubicle, lock, feet up. After twenty seconds the lamp goes out, because nobody is moving. That is the good news. In the dark the player works it out. **Then the lamp comes on.**
- **Side way.** Janitor's closet, one foot in a bucket.
- **Careful:** closes the dripping tap himself, and hears a towel being folded instead. **Reckless:** walks out while the shoes stand there; he is let through. **Streaming:** raises the phone over the door: that is looking, and the shoes turn.
- **Hide.** `hide_wc_dryer` (cover, poor, 12 m) · `hide_stall_w` (stall, good, 1 m); cubicle with a lock and three rules. **Ways out.** One door. So this visit cannot kill.
- **Blood.** Beside his bag a plaster and a roll of gauze, opened for him. Tap, latch and basin are clean where his hand had been. (Danny; wiped)
- **Threat.** Two worn shoes under the door, trouser legs of old fur. They go to the basin, turn off the tap Danny left running, all the way, and leave. **Step.** Hiding 3: it works, and it costs breath and time. Standing still 3. Light that notices you 2.
- **Answer.** A folded paper towel on his basin, and beside his bag a plaster and gauze, opened for him. The lamp obeyed its rule; it is the same joke Gary made at nine.

**`c2.07_arcade_noise`** · changed · minute 52, 4 min · 00:24 · tension 8 · Playhouse, arcade
- **Mind.** Nine per cent. "If this dies, there's nobody here." **Goal.** "Get your phone back"
- **Main way.** The arcade's grille is down and its breaker is inside. The playhouse next door hangs open a metre, as it has for years. Crawl through tunnels made for eight-year-olds, staff door, panel. Eight cabinets scream; each one switched off is quiet and dark.
- **Side way.** Rear corridor and the arcade's back door: longer, silent. The stage with tape 4.
- **Careful:** kills cabinets from the far end inwards. **Reckless:** main breaker first, then through the noise. **Streaming:** leaves the brightest one on for the picture.
- **Hide.** `hide_air_hockey` (under, poor, 9 m) · `hide_sim` (booth, good, 5 m); noise covers everything, both ways. **Ways out.** Front grille (rolls up with the power), staff door, rear door.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** The first mannequins that can end a run. **Step.** Circuits 4: under pressure. A card with six fuses hangs in the panel door. An answer (`09`).
- **Answer.** The player decides which light stays, and so where they are blind.

**`c2.23_look_what_i_did`** · **NEW** · minute 56, 1 min · 00:29 · tension 2 · Gallery
- **Mind.** Proud. Deserves to be. **Goal.** none
- **Main way.** The gallery rail. Below, two lit pieces of a dark mall, and he made both. The charging bench by the arcade brings the phone to forty per cent; the Wi-Fi is strong.
- **Side way.** Lean over the rail. The cone he knocked over stands upright.
- **Careful:** sits down. **Reckless:** looks down. **Streaming:** asks the viewer whether that was good: `i liked the part with the lights`
- **Hide.** `hide_ball_wall` (cover, poor, 25 m) · `hide_race_pods` (cover, poor, 24 m); not needed. **Ways out.** Both ways round the gallery.
- **Threat.** None. A real rest. **Step.** The known way 3: seen from above, in peace. Losing a light hurts only if one has seen it.
- **Answer.** Danny counts his lights aloud, to nobody.

**`c2.08_corner_of_your_eye`** · stays · minute 57, 1.5 min · 00:31 · tension 7 · Upper street
- **Mind.** "Don't look. Don't look. Is it *there*?" **Goal.** "Get to the cinema"
- **Main way.** Along the gallery. He stands behind the glass of the playhouse the player crawled through seven minutes ago.
- **Side way.** Rear corridor again, or through the food court and round.
- **Careful:** counts tiles. **Reckless:** runs, and the glass knocks. **Streaming:** films past him.
- **Hide.** `hide_ball_wall` (cover, poor, 9 m) · `hide_slide` (box, good, 13 m); the first is on his side of the glass. **Ways out.** Gallery both ways, rear corridor.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** Peeky behind glass, a mannequin on the walkway: two rules at once. **Step.** Both gaze rules together.
- **Answer.** As in 02.

**`c2.09_nothing_happens`** · stays · minute 58, 4 min · 00:35 · tension 6 · Cinema
- **Mind.** "Now. It has to be now." **Goal.** "Fix the cinema breaker"
- **Main way.** Projection booth, panel C, the reel runs, four and a half minutes in a seat. Nothing happens.
- **Side way.** Under the seats: popcorn, a lost shoe. If he camped here, the sleeping bag lies in the front row, folded, and nobody mentions it.
- **Careful:** sits near the exit. **Reckless:** walks up and down. **Streaming:** films the ad.
- **Hide.** `hide_row_mid` (row, poor, 12 m) · `hide_row_back` (row, good, 3 m); everybody chooses one. Nobody comes. **Ways out.** Foyer; the rear door, with carpet rolls leaning on it.
- **Threat.** None. All of it is the player's own. **Step.** Circuits 4 again, in complete quiet; an answer (`09`).
- **Answer.** Untouched, including the instruction to programmers in 02.

**`c2.10_music_is_on`** · changed · minute 62, 2.5 min · 00:44 · tension 8 · Whole mall, stairs
- **Mind.** "Yes! Three!" Then: "Why is the music on?" **Goal.** "Get down to the generator"
- **Main way.** Lights, windows, music at half speed: three minutes of a mall that wants to open. The battery sinks. From the east, section by section, the lights go out towards him. Under the floor the engine coughs, tries, nearly catches, gives up. Walt's map says the battery only does lights. The stairs have been open all night; now there is a reason to take them.
- **Side way.** The dead goods hoist behind the food court, stuck between floors with a hand lamp inside, still on.
- **Careful:** walks backwards. **Reckless:** sprints, and arrives with company. **Streaming:** dances for one viewer.
- **Hide.** `hide_rack_2` (rack, poor, 16 m) · `hide_photo_booth` (booth, good, 14 m); they do not search, they only follow. **Ways out.** Down; every other way as well.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** The figures from the windows, walking only behind his back. Running is the mistake. Slot 6. **Step.** Circuits 5: the rule breaks, what he repaired sinks by itself. The known way 4: do not run.
- **Answer.** The map said so. The map was in his pocket.

**`c2.95_occupied`** · from 09 · optional, 1.3 min · tension 2 · anywhere
- **Mind.** "I'll just stay here." **Goal.** none
- **Main way.** Once per night, from c2.05 to c4.06: 75 seconds in one hiding place with a door or a curtain while nothing hunts him. A pretzel slides in. No. 3 opens. "...Occupied." He closes the door again, gently.
- **Careful:** sees it. **Reckless:** never sees it. **Streaming:** tells the chat about the rent.
- **Hide.** The one he is in; safe for the rest of the night, with a hand-lettered card.
- **Threat.** The politest door in the building. **Step.** Hiding: somebody respects it.
- **Answer.** Belongs to `09-endings.md`. A place marked OCCUPIED stays outside every memory of the search.

### Chapter 3. "The Living Window"

Main fear: the dark itself. From here on they must also be *lit* to stand still.

**`c3.01_light_is_looking`** · stays · minute 65, 2.5 min · 00:50 · tension 6 · Service level
- **Mind.** Trespassing. "Light ahead. Step by step." **Goal.** "Find the generator room"
- **Main way.** One bulb on a six-second timer, one figure that is nearer after every dark.
- **Side way.** A locker at the foot of the stairs. Voicemail 3, to its end, on the steps.
- **Careful:** walks only in the light. **Reckless:** runs one dark. **Streaming:** films the bulb.
- **Hide.** `hide_store_wrap` (sheet, poor, 6 m) · `hide_archive` (locker, good, 12 m); the second lies behind the bulb. **Ways out.** Back up; ring corridor both ways.
- **Caught.** scene 3 of `17-blood-and-death.md`, *the smile*
- **Threat.** One mannequin, slow. Slot 7. **Step.** Light 3: light is gaze; an answer (voicemail 3).
- **Answer.** As in 02. Voicemail 3 stays here because `09` counts it here.

**`c3.02_sixty_one`** · changed · minute 68, 4.5 min · 00:56 · tension 7 · Mannequin store
- **Mind.** "It's just storage. It's a *lot* of storage." Players start counting by themselves. **Goal.** "Get through storage"
- **Main way.** The engine is behind the far wall, past the studio. In between: four rows, pull-cord lamps, two at a time. On the bench Walt's stock list, 60, 60, 61, 60, *I'm going home*, and a piece of chalk on a string. Beyond the second row somebody counts by ear, and a rail of coats stands before the studio door: push while the chalk scratches, stand while it is still.
- **Side way.** North door: backstage corridor, workshop, costume store, stage door. Longer, dry, full of empty clothes.
- **Careful:** counts and ticks. **Reckless:** runs straight across; the odd one arrives in the studio a minute later and sits down in the audience. **Streaming:** films a row and gets a wrong count from the chat.
- **Hide.** `hide_store_aisle` (cover, poor, 2 m) · `hide_store_cage` (box, good, 8 m); rows with company. **Ways out.** Stairs corridor, studio door, north door. **The studio door was never shut**.
- **Caught.** scene 4 of `17-blood-and-death.md`, *the arm*
- **Blood.** On Walt's bench a figure waiting to be mended, chipped at the temple. What has run out and dried on her cheek is not varnish. (one of the seven; old, brown)
- **Threat.** Mannequins in unlit rows; slot 8. **Step.** Counting 2 and 3. Chalk: whoever ticks the stock knows where not to turn his back.
- **Answer.** The odd one wears today's date and one word: HOLD. When it is found the lamp behind goes out. Nothing opens as a reward. Knowledge is the reward.

**`c3.03_tape_opening_day`** · changed · minute 72, 3.5 min · 01:04 · tension 2 · Studio 1996
- **Mind.** Tired. The phone has been his lamp since the stairs: six per cent. And a television is company. **Goal.** "Charge your phone"
- **Main way.** A television cart in the studio, with a socket and a blown fuse. He has a card of them. Tape 1: clap, and the phone charges.
- **Side way.** Seven plinths, sashes, one clean footprint. The wardrobe. Walk past the cart, and later it stands one door further on (section 4).
- **Careful:** sits. **Reckless:** claps like mad. **Streaming:** reacts for the viewer.
- **Hide.** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m); not needed. **Ways out.** Four doors.
- **Threat.** None. A real rest. **Step.** Watching 3: you clap; fuse, first use.
- **Answer.** Real relief. They like Ricky. They like clapping. Remember it.

**`c3.21_the_dock`** · **NEW** · minute 76, 3.5 min · 01:12 · tension 7 · Loading bay
- **Mind.** The gauge reads E. Walt: *Diesel's on the dock.* And docks have doors. "Trucks come *in* from somewhere." **Goal.** "Get diesel from the dock"
- **Main way.** Behind the archive door somebody is clapping; not now. The bay: cool air under the big door, a thin strip of a paler dark, rain in the captions. The can stands beside a chain hoist. Nobody asks him to open the door. Every player will. Forty centimetres, a metre: and behind it no yard. The inside of a trailer, docked tight, as trailers are, in the tunnel under the forecourt. Eight tall crates, straps, a consignment note: BELLAMY'S FIXTURES, WINDOW GROUP, 8 PCS. **COMPLETE SET ONLY.** COLLECTION 15 JUNE 0900. Seven lids are screwed down. The eighth is open and lined with new foam. Somebody has cut a shape into it: a person with a backpack.
- **Side way.** Boiler room and the passage to the lift's other side; a mannequin hand in the straw.
- **Careful:** listens at the slats, then lifts. **Reckless:** hauls it up. **Streaming:** measures himself against the foam for the count.
- **Hide.** `hide_loading` (box, poor, 12 m) · `hide_dock_cage` (box, good, 6 m); the cage with the bales of cardboard stands by the hoist; plus the open crate: a perfect place nobody will use. **Ways out.** Ring corridor, archive, boiler.
- **Caught.** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood.** Behind the drums, under new white paint, brown hands at the height of people who sit. Eight marks of tape on the floor in front. (those who waited there in 1996; old, painted over)
- **Threat.** Something behind the pallets that stops when the chain stops. **Step.** Front shutter 4: hauling with your back to a dark room. Counting 4.
- **Answer.** The biggest hope of the night meets an ordinary fact. Tomorrow at nine everybody who lives here is collected. *Waiting for morning* is no way out, and nobody says it.

**`c3.04_tape_hour_nine`** · changed · minute 79, 2.5 min · 01:20 · tension 5 · Archive
- **Mind.** People. Clapping. Somebody is *there*. **Goal.** "Who's clapping?"
- **Main way.** A television among shelves plays to nobody. Tape 2: 4:06 AM, nine hours in, a young guard asks.
- **Side way.** Leave it; the clapping goes on until the engine runs. The office behind, with notes 6, 7 and 10.
- **Careful:** reads the lists. **Reckless:** presses every prompt. **Streaming:** claps for the charge, and the crowd comes back for a moment.
- **Hide.** `hide_archive_shelf` (cover, poor, 11 m) · `hide_archive` (locker, good, 16 m); before the tape only. **Ways out.** Two doors.
- **Threat.** One mannequin among the shelves, before the tape. **Step.** Watching 4: every button works, nobody acts.
- **Answer.** Guilt, without a word about it.

**`c3.05_chapel`** · stays · minute 82, 2.5 min · 01:28 · tension 1 · Chapel
- **Mind.** Rest. "Please let this be nothing." **Goal.** none
- **Main way.** Candles, five rows, the glass ceiling. Sit a minute with the book of intentions, or go on. Its last page is one hand, one line a year, and tonight's is not dry.
- **Side way.** The seventh candle: put it upright again.
- **Careful:** whispers. **Reckless:** keeps moving. **Streaming:** lowers the phone.
- **Hide.** None, and none needed. **Ways out.** Two doors.
- **Threat.** None, ever. A real rest. **Step.** A return (`09`).
- **Answer.** He has put the can down at the door without being told. It waits, and so does the engine.

**`c3.06_someone_on_the_glass`** · changed · minute 84, 1 min · 01:33 · tension 7 · Chapel, ring
- **Mind.** Wants to look up. Has just learned what looking does. **Goal.** "Get to the generator"
- **Main way.** Under the glass, two feet walk along over his head. Both hands are full: no torch, no phone, no run. The can knocks against his knee, and the feet stop when it does.
- **Side way.** The ring corridor, dark, both ways. Or put it down and look with free hands: he crouches too.
- **Careful:** walks when the steps walk. **Reckless:** hurries and spills; the trail glistens later. **Streaming:** cannot film. For once that is a relief.
- **Hide.** `hide_gen_drums` (cover, poor, 12 m) · `hide_gen_grate` (under, good, 16 m); both beyond the door. **Ways out.** Two chapel doors, ring both ways.
- **Threat.** Peeky, a storey above. Slot 9. **Step.** Light 4: he cannot hold the thing that protects him.
- **Answer.** As in 02, plus the weight.

**`c3.07_generator`** · changed · minute 85, 3.5 min · 01:38 · tension 8 · Generator
- **Mind.** Knows exactly what will happen and does it anyway. The first real courage. **Goal.** "Start the generator: fuel, air out, pressure, starter"
- **Main way.** Four steps, each louder: the line has run dry, so the air is pumped out first, by hand, with his eyes on a glass as wide as a thumb. Six seconds on the starter with the back turned.
- **Side way.** Wedge the starter with the mannequin hand, thumb down, and turn round. Players will be proud of that.
- **Careful:** clears the lanes first. **Reckless:** holds and prays. **Streaming:** props up the phone to film his own back, and sees what comes.
- **Hide.** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m); the loud side, the good side. **Ways out.** Ring corridor, studio door.
- **Caught.** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood.** The starter pulls the gauze loose: a red print on the lever. (Danny; fresh)
- **Threat.** Mannequins drawn by noise. **Step.** Circuits 5: the work needs his back turned; mannequin hand, first use; hiding 4: under pressure; an answer (`09`).
- **Answer.** The panel shows A, B, C as three small lamps. If one is missing it says which. Every noise in the room was his own.

**`c3.08_lights_on`** · stays · minute 88, 1.5 min · 01:47 · tension 6 · Generator
- **Mind.** Triumph. **Goal.** "Go back up"
- **Main way.** Light. Twelve of them, an arm's length away, mid-reach.
- **Side way.** No. 3 lies on his face. Stand him up.
- **Careful:** walks round each. **Reckless:** runs for the door. **Streaming:** a selfie.
- **Hide.** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m); nobody moves in the light. **Ways out.** Ring corridor, studio door.
- **Threat.** None that can move. **Step.** A return (`09`).
- **Answer.** "...Okay. So you guys were *here*." Slot 10.

**`c3.09_nells_window`** · stays · minute 90, 3 min · 01:50 · tension 9 · Studio 1996
- **Mind.** Shame, breath held. **Goal.** `DON'T MOVE.`
- **Main way.** The studio is lit now. He comes in to count his plinths. The seventh is empty.
- **Side way.** The wardrobe first: allowed. From inside one sees him count, stop at the empty plinth, and wait. He has all night.
- **Careful:** steps up in time. **Reckless:** hides, then has to come out. **Streaming:** holds the pose as they learned it by day.
- **Hide.** `hide_studio_flat` (cover, poor, 10 m) · `hide_studio` (rail, good, 11 m); possible, and it only makes him wait. **Ways out.** Four doors, all behind him.
- **Caught.** scene 5 of `17-blood-and-death.md`, *the stand*
- **Threat.** Peeky at arm's length. A finger under the chin. **Step.** Standing still 4: under pressure.
- **Answer.** As in 02. The same for everybody.

**`c3.10_tape_the_line`** · stays · minute 93, 2.5 min · 01:56 · tension 6 · Studio 1996
- **Mind.** "Stop that tape." **Goal.** "Play the last tape"
- **Main way.** Tape 6 with the real sound. The prompt changes from Clap to Wave.
- **Side way.** The dry daffodil on the floor. The costume store behind the stage door.
- **Careful:** presses nothing. **Reckless:** waves. **Streaming:** puts the phone down.
- **Hide.** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m); not needed. **Ways out.** Four doors.
- **Threat.** None. **Step.** A refusal and a return (`09`); watching 4 again: the same pictures, understood.
- **Answer.** As in 02. Thirty seconds of nothing. After it his list is shorter: *front door. home.*

**`c3.11_going_up`** · changed · minute 96, 0.5 min · 02:02 · tension 3 · Lift
- **Mind.** "Button. Door. Home." **Goal.** "Get to the exit"
- **Main way.** The lift, forty seconds of jingle, `LOAD: 2`. On the panel P, G, 1 and a blank button, the most worn of all.
- **Side way.** The stairs. The blank button: up above the ceiling, early (section 3).
- **Careful:** stands with the back to the wall. **Reckless:** jumps to see the number move. **Streaming:** asks who weighs that much.
- **Hide.** `hide_gen_drums` (cover, poor, 10 m) · `hide_gen_grate` (under, good, 12 m); before the doors close. **Ways out.** Lift, stairs.
- **Threat.** None. A real rest. **Step.** An answer (`09`).
- **Answer.** As in 02 without the keypad: the doors open on the ground floor.

### Chapter 4. "Don't Look"

Main fear: the familiar. The first half asks "Who is up there?", the second "How does he get in and out?" Both questions are the player's own.

**`c4.01_night_lock`** · changed · minute 96, 2 min · 02:04 · tension 6 · Entrance
- **Mind.** "I did it. I actually did it." The most confident moment of the night. **Goal.** "Raise the shutter: hold UP"
- **Main way.** The button works. The motor hums, slats clatter, a line of night shows under the steel. It stops, and goes down again. He holds UP. It rises. It goes down. A small lamp on the panel: DOWN: SECURITY. Somebody up there has a thumb on the other button. No anger, just DOWN. The speakers click, and somebody hums three notes. Voicemail 4.
- **Side way.** The handle: the motor's brake holds against him.
- **Careful:** watches the lit window upstairs. **Reckless:** tries to dive; the gap never passes twenty centimetres. **Streaming:** shouts a joke up there, and gets the hum.
- **Hide.** `hide_info` (cover, poor, 18 m) · `hide_photo_booth` (booth, good, 35 m); nobody comes down yet. **Ways out.** The whole street.
- **Threat.** None in reach. **Step.** Front shutter 5: the rule breaks. Calling for help 4. An answer (voicemail 4).
- **Answer.** The way out is not locked. It is being closed by hand, the way Gary did it.

**`c4.02_tv_wall`** · changed · minute 98, 3 min · 02:08 · tension 7 · VoltHouse
- **Mind.** Wants to see who that is. A little angry, which is new. **Goal.** "See who's up there"
- **Main way.** Four figures stand on the stopped escalator, facing down, like commuters. The lift has just gone up. Gary's note at the info desk: *Dale, if you want the cameras, they run on the demo wall at VoltHouse. Stay out of my chair.* The shop's grille finishes the movement it began at closing time, and a robot vacuum under the edge keeps sending it up again. Inside, every screen shows Danny from behind, slightly too high, now.
- **Side way.** The escalator, between the commuters, with the corner of the eye. Or the west stairs.
- **Careful:** switches screens off one by one. **Reckless:** walks through and trips a vacuum. **Streaming:** holds the phone to the wall: endless Dannys.
- **Hide.** `hide_volt_island` (cover, poor, 5 m) · `hide_volt_carton` (box, good, 7 m); the demo camera sees one of them. **Ways out.** Grille, rear door, stock door to the toys.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** Screens count as looking; one real figure among the display dummies. Slot 11. **Step.** Watching 5: the film shows you.
- **Answer.** No code to read. The picture is labelled SECURITY, MONITOR 1. That is all he needs to know.

**`c4.03_toy_alarm`** · changed · minute 101, 1 min · 02:14 · tension 7 · Toy Kingdom
- **Mind.** "The back way. Quietly." **Goal.** "Go through Toy Kingdom"
- **Main way.** Through the stock door into the toys. The shelves were empty. Now the floor is covered with things that clap when something moves.
- **Side way.** The rear corridor, past it all; the light has to be bought every forty seconds.
- **Careful:** sends the wind-up mouse ahead and walks its line. **Reckless:** runs once, loudly. **Streaming:** bows.
- **Hide.** `hide_train_table` (under, poor, 3 m) · `hide_castle` (box, good, 8 m); poor cover, good tent. **Ways out.** Front grille, stock door, rear door.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** Noise; whoever stands on the escalator hears it. Slot 12. **Step.** Mouse, first use: it waits on the counter. Whoever left the doll behind finds her at the stock-room door (02).
- **Answer.** When he comes out the escalator is empty. All four stand in the toy shop's window behind him, looking out. They went in for him as he came out.

**`c4.04_security_office`** · changed · minute 102, 2.5 min · 02:18 · tension 3 · Security
- **Mind.** Ready to shout at somebody. **Goal.** "Talk to whoever is in there"
- **Main way.** The door stands ajar. Nobody. The chair turns a last few degrees and stops; the seat is warm. Overhead steps, unhurried, going away: whoever sat here took a way the player does not know yet. On DOWN a flake of old nail varnish. The staff list: MASCOT, position eliminated 1997. Recordings of tonight: a flashlight floats through an empty corridor.
- **Side way.** Gary's yogurt. The card under the phone: AFTER HOURS THIS RINGS AT GARY'S. His logbook: *Fish fed. Not by me.* Lost and found: tapes. From the dead hoist shaft, far down, a jingle, much too slow (tape 7).
- **Careful:** stands so as to see the door. **Reckless:** sits down in the warm chair. **Streaming:** films the wall of screens.
- **Hide.** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m); not needed. **Ways out.** One door. So nothing hunts here.
- **Threat.** None. A rest with the light on. **Step.** A sane explanation is born: "There's a guy. There's a guy *living* here."
- **Answer.** As in 02 from "Mascot" on.

**`c4.05_four_feeds`** · changed · minute 104, 2 min · 02:24 · tension 6 · Security
- **Mind.** Control, at last. Screens! **Goal.** "Take away their DOWN button"
- **Main way.** He pulls the fuse of the console. Now nobody can press DOWN. UP hangs on circuit A, so A has to stay on. Then the way back: four switches, WEST, EAST, UPPER, BELOW; the console carries two. **What is on, he can see, and it can see him:** lamps against the figures, camera lights for the one who also looks through screens. Four feeds: Bellamy's Home, calm and lit; the East Wing, grey since 2019, only its clock runs; Level P, entered as dead as well, and yet there is a picture, one lamp, one car, washed; the mannequin store, empty. All sixty are gone. A white hand reaches into camera two, switches A off, and pats the panel.
- **Side way.** Leave everything dark and go by ear.
- **Careful:** learns Home by heart from above, lamp by lamp. **Reckless:** switches two on and goes. **Streaming:** sits down in front of monitor 1 and waves: the chair on it is empty, and turns when he turns.
- **Hide.** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m); not needed. **Ways out.** Gallery, both ways.
- **Blood.** On the monitor: before the white hand pats the panel, it wipes Danny's print off the switch. (Danny; wiped while he watches)
- **Threat.** What he decides now stands in his way in a minute. **Step.** Fuse, against its purpose: taking it out is the use. Circuits 6: undone, by a hand.
- **Answer.** The only sabotage of the night, and they watched it. The nail has a chip. If they wedged the starter with the mannequin hand, it is *that* hand.

**`c4.06_walk_it_from_memory`** · changed · minute 106, 2.5 min · 02:29 · tension 7 · Gallery, full cinema
- **Mind.** "Left at the rail, then the wall. You just saw it." **Goal.** "Get back to Bellamy's"
- **Main way.** UPPER takes a while to start; the gallery is black. Palm on the wall, counting steps. The short way down is full of them. The cinema is running. It was not running before, and it is **full**: sixty backs of heads. On the screen the reel he threaded himself in c2.09, long past its advertisement: the studio audience of 1996, clapping without a sound. Between two takes the picture goes dark, and in the dark all heads turn. Then they look at the film again. To the rear door, on the beat of the film.
- **Side way.** The rear corridor from the arcade: light on a button, a mannequin that stands wherever the light went out.
- **Careful:** walks in the bright pictures, stands in the dark ones. **Reckless:** runs, and row by row they stand up. **Streaming:** films the screen.
- **Hide.** `hide_row_mid` (row, poor, 9 m) · `hide_row_back` (row, good, 1 m); with neighbours. **Ways out.** Foyer, rear door (the carpet rolls stand neatly beside it now, stacked by size).
- **Caught.** scene 7 of `17-blood-and-death.md`, *the front row*
- **Threat.** Sixty who only turn their heads; the one marked HOLD stands at the rear door and holds it open. Peeky is on this floor, unseen. Slot 13. **Step.** Light 5: the dark parts of a film. The known way 5: from memory. An answer (`09`).
- **Answer.** `it is so dark now .. keep a hand on the wall`.

**`c4.21_good_night`** · **NEW** · minute 109, 4.5 min · 02:33 · tension 8 · Bellamy's Home
- **Mind.** "I know this. I saw it all from above." On the monitor it looked warm. **Goal.** "Get back to Bellamy's"
- **Main way.** Twenty lit rooms, open to the dark above. He is putting the house to bed. He goes from room to room as a parent would, children first, straightens a pillow and clicks the lamp off. Every lamp he switches off makes a dark room, and what sits in the dark can move. Six at the dining table. One at the desk in room 14, with Danny's sleeping bag round its shoulders. The player may switch a lamp on again: that stops the figures, and it means that somebody is still up, so he comes to see.
- **Side way.** The closet of room 14: ten steps, out of sight, and Mom's voice about exactly this. Danny says "Not the closet." The player may overrule him. Or the long way through the stock room.
- **Careful:** follows two lamps behind him. **Reckless:** turns every lamp on and leads him in circles. **Streaming:** films the one at the desk; when the phone sinks the chair is turned.
- **Hide.** `hide_bed_14` (under, poor, 2 m) · `hide_closet_14` (locker, good, 2 m); and twelve more; every room has something. **Ways out.** Store stairs, closet, rear corridor, stock room.
- **Caught.** scene 6 of `17-blood-and-death.md`, *the ankles*
- **Threat.** Peeky as shoes, hands, a shadow on walls without ceilings. Under a bed: the mattress dips. He tucks in the empty bed above you, then his hand comes down, finds your sleeve and puts it back under. **Step.** Hiding 5: the kind they used most is **occupied**, visible from four metres. Whoever goes nearer finds a figure in it, in Danny's posture. It does nothing. It was there first.
- **Answer.** Carpet swallows steps, the kitchen floor gives him away. They were told by a child, by a lamp and by a voicemail.

**`c4.07_help_arrives`** · stays · minute 114, 3.5 min · 02:40 · tension 9 · Bellamy's
- **Mind.** Hope. So much of it. **Goal.** "Restore circuit A", then `DON'T MOVE.`
- **Main way.** A comes on, and with it the window spots. Outside, a motor; the loose chain is pushed aside, the shutter goes up from outside, with the alarm company's key. Two flashlights. And Danny stands in the window between the figures, with a hand on his shoulder.
- **Side way.** Call out. `09` counts it.
- **Careful:** holds still. **Reckless:** shouts. **Streaming:** holds the phone up.
- **Hide.** `hide_rack_1` (rack, poor, 3 m) · `hide_bell_cupboard` (locker, good, 7 m); the counter's tall cupboard beside the panel; they would not find him there either. **Ways out.** Store stairs, rear door, street.
- **Caught.** scene 2 of `17-blood-and-death.md`, *the tape measure*
- **Threat.** Peeky behind him, holding very still as well. **Step.** Standing still 5: help looks at a mannequin. Calling for help 5. Circuits 7.
- **Answer.** "Come on, it's dead in here." "And put the chain back. It's not our mall." One hears the chain, link by link. The dial is back at 0.

**`c4.08_credits`** · changed · minute 117, 2 min · 02:50 · tension 4 · Entrance, VoltHouse
- **Mind.** "GG." **Goal.** "RUN"
- **Main way.** Exactly the plan: DOWN is dead, A is on, UP holds. The shutter rises, white light, home, Mom, credits. A cursor moves. He wakes on the floor of VoltHouse. On the one lit screen, live, the panel at the front doors: cover off, wires drawn out, coiled and tied with yellow thread.
- **Side way.** In the false home: the closet door is shut. It never shuts.
- **Careful:** notices the closet. **Reckless:** puts the gamepad down. **Streaming:** starts an outro.
- **Hide.** `hide_volt_island` (cover, poor, 2 m) · `hide_volt_carton` (box, good, 9 m); not needed.
- **Threat.** None that he can see. **Step.** Front shutter 6: undone. An answer (`09`).
- **Answer.** The motor is finished. The winding handle is out of his bag and back on its hook at the information desk, where it belongs. `where did you go . it went white`

**`c4.22_eight_plates`** · **NEW** · minute 119, 1.5 min · 02:53 · tension 2 · VoltHouse
- **Mind.** Empty. "Was that all?" **Goal.** none, then his own words on the phone: *how does he get out?*
- **Main way.** He stays on the floor for a while. The walkie-talkie lies beside him, still on. In the other room somebody lays a table. Plates are set down, one after another. The player counts, because by now they count everything. Eight. A chair is pulled out. Somebody waits.
- **Side way.** Say "Hello?" into it. The chair stops.
- **Careful:** turns it down. **Reckless:** answers. **Streaming:** does not film; there is nothing to show.
- **Hide.** `hide_volt_island` (cover, poor, 3 m) · `hide_volt_carton` (box, good, 7 m); not needed. **Ways out.** Four ways.
- **Threat.** None. A real rest. **Step.** Counting 5. Walkie, second use: bubbles alone, he is out; humming, he is at home.
- **Answer.** Fear turns into curiosity and something like pity. He *lives* here. And people who live somewhere have a door.

**`c4.23_he_lives_here`** · **NEW** · minute 120, 4.5 min · 02:55 · tension 7 · East Wing
- **Mind.** "If he gets in and out, so can I." **Goal.** "Find out how he gets in and out"
- **Main way.** Through the plain site door everybody has walked past all day. Sheets over benches, but the floor is swept and the plants are watered. One old fish, fed today. By the dry fountain a table for eight; seven are seated already; at the eighth plate a packet of peanut butter crackers. In the portrait studio the family photographs: the same seven, same order, same smile, a print for every year, 1996 to 2025. The next frame hangs empty. Eight marks on the floor. In the salon a lamp, a mending basket, an appointment book: seven names every Friday, and an eighth line, `De`, copied like that every week since 1996. Tonight it is crossed out. Beside it: `Danny`.
- **Side way.** Travel agency (all posters say *one way*), kennel, key bar window. The fourth photo of the strip is stuck to his mirror.
- **Careful:** turns the walkie off first; it squeals near its twin. **Reckless:** looks at everything and is caught standing, two steps from a sheet. **Streaming:** films the portraits; under a sheet the phone would glow.
- **Hide.** `hide_salon_dryer` (sheet, poor, 6 m) · `hide_salon_back` (curtain, good, 7 m); or any dust sheet: become furniture. **Ways out.** Street, rear corridor, east stairs.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood.** In the mending basket an old collar of the costume. The inside is dark and stiff. (whoever wore it first; old, brown)
- **Threat.** He comes home. Seen only through cloth: he sits down, threads a needle, and mends the smile, with a small dry sound. Three notes, hummed. He goes. After a while, far off, the lift bell. **Step.** Repair kit; car key, tag SAYER. Standing still 6: the seven at the table do it better. Counting 6: the hairdresser's second mirror shows the back of Danny's jacket. There is a chalk tick on it.
- **Answer.** He did not hunt. We were in his house.

**`c4.24_level_p`** · **NEW** · minute 125, 3 min · 03:02 · tension 8 · Level P
- **Mind.** "He's got a car. Cars need a road." **Goal.** "He has a car. Find it."
- **Main way.** Down the east stairs. A black hall; one lamp comes on above him, and goes out behind him. One wagon, washed, waxed, on flat tyres, on the dashboard a ticket: 14 JUN 1996. It faces the ramp, and the ramp is a wall of grey block, painted over years ago. The pay machine still runs: LOST TICKET. AMOUNT DUE $87,656.00. Eight dollars a day. He has a car, and he never left.
- **Side way.** The attendant's booth: a stool, a radio, a view of all lamps at once. With the key: headlights, the boot.
- **Careful:** stands still until his own lamp forgets him, then sends the mouse to light other bays. **Reckless:** runs, and the lamps draw a straight line to him. **Streaming:** turns the headlights on for the picture: a shape between every pair of pillars.
- **Hide.** `hide_under_car` (under, poor, 2 m) · `hide_boot` (deaf, good, 4 m); and every pillar: **stillness hides, light shows**. **Ways out.** East stairs, boiler passage, lift lobby: the lift has had a second door all night.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Threat.** At the far end a bay lights up. Then the next. He comes to sit in the car, as every night: springs, the driver's belt. The other belt is fastened too, over the things she came in: a blouse and shorts, folded, and a pair of sandals. Then he notices what the player touched, and lamps begin to walk in circles. **Step.** Light 6: your own lamp gives you away. Mouse, second use.
- **Answer.** In the lobby a vending machine, B4, crackers, his bus money. The lift takes fourteen seconds to come. It comes from above the top floor; that is where it waits when nobody calls it.

**`c4.25_above`** · **NEW** · minute 128, 2.5 min · 03:07 · tension 4 · Above the ceiling
- **Mind.** "Fine. Where do *you* go?" He presses the blank button. **Goal.** "See where he goes"
- **Main way.** Steel walkways over the ceilings, light rising through every fitting. All night there were steps up there, and dust. Here is why: along the way stand folding chairs. One over Bellamy's, one over the toilets, one over the player's own camp, one over the fountain where the first take was filmed. Beside each a paper cup of popcorn. He sat here and watched the whole show.
- **Side way.** Along the walkway over Home: twenty rooms like a doll's house, every bed made, and in each room one chair turned to the way the player took. Two folded ladders; each lets itself down with a pull.
- **Careful:** looks in pieces. **Reckless:** leans over the glass roof. **Streaming:** films from above, the largest crowd of the night.
- **Hide.** None. Nothing comes up while he is seen below. **Ways out.** Lift, two ladders, roof.
- **Threat.** None in reach. He walks far below, small, setting a cone straight. Look too long and he stops, and lifts his head. **Step.** Watching 6 and hiding 6: every place they trusted had a chair above it.
- **Answer.** The view is wonderful. That is the bad part.

**`c4.09_crackers`** · moved · minute 130, 3.5 min · 03:12 · tension 1 · Roof
- **Mind.** Empty. Good. **Goal.** "Eat something"
- **Main way.** The hatch. Sky, gravel, wind, a road far away. Nothing of his is up here; the dust on the ladder was untouched. He sits down with the crackers and empties the backpack: the camera's pouch, empty, the rig still in its shrink-wrap, the power bank, CHARGED THIS FOR YOU, and the one thing he chose himself. The home video starts, for everybody.
- **Side way.** One round along the edge: the parking lot, the road, twelve metres down on every side. The outside ladder went in 2019; four bolts are left.
- **Careful:** sits. **Reckless:** wants to climb down, looks, and does not. **Streaming:** does not film.
- **Hide.** None needed. **Ways out.** Hatch.
- **Threat.** None. The longest real rest of the night. **Step.** An answer (`09`).
- **Answer.** `what are you having for dinner` ... `you can sit down . nobody minds`. The phone says 3:12.

**`c4.10_unique_viewers`** · moved · minute 134, 4 min · 03:12 · tension 5 · Roof
- **Mind.** One bar. "Fine. How many were there?" **Goal.** "Get a signal"
- **Main way.** Moves the phone until the bar holds. Voicemail 5 begins with the sound of his own steps out of her laptop. Views 11. Unique viewers 1. One text; it writes itself, from what he did all night (`09`).
- **Careful:** reads the whole thread. **Reckless:** scrolls straight down. **Streaming:** wants to read it out and cannot.
- **Hide.** None needed. **Ways out.** Hatch.
- **Threat.** None. Shame, then warmth. **Step.** Calling for help 6.
- **Answer.** **Why go back in?** *Come:* she will be at the front doors, and she must not come in. *Fine:* then he had better be. *The stage:* then there has to be a door. The fear changes owner, and that is where the resolve comes from. He sits until the sky turns grey.

### Chapter 5. "Hour 24"

Main fear: time. He asks you to stay.

**`c5.21_last_round`** · **NEW** · minute 138, 1.5 min · 04:40 · tension 6 · Whole mall
- **Mind.** Tired and clear. Knows the way without a map. **Goal.** "Get to the front doors"
- **Main way.** Through everything, down. Nobody. The mall has been closed properly: grilles down to a hand above the floor, so that one can lift them, chairs up, cones straight, every figure back in its window in yesterday's pose. At the camp the sleeping bag lies rolled and strapped, and beside it the wind-up mouse he left on Level P, wound. The handle hangs on its hook. Next to the front doors, new, an empty plinth.
- **Side way.** Every place they loved. All are tidy.
- **Careful:** listens to the walkie: somebody has switched it off. **Reckless:** goes straight through. **Streaming:** says goodbye to the rooms; the count does not move.
- **Hide.** `hide_info` (cover, poor, 8 m) · `hide_photo_booth` (booth, good, 24 m); everywhere, and no reason to. **Ways out.** Everywhere.
- **Threat.** Perfect order. **Step.** The known way 6: the same rooms, corrected.
- **Answer.** It is worse than the dark.

**`c5.01_the_crank`** · changed · minute 140, 1.5 min · 04:43 · tension 8 · Entrance
- **Mind.** Wants it done. **Goal.** "Crank the shutter open"
- **Main way.** Handle, dial, ratchet. The first forty turns are slack, and this time nothing turns back. At 42 a hand's width of blue under the steel. In the glass of the ticket window something mostly yellow.
- **Side way.** Wind down the nearest grille first, as a barrier.
- **Careful:** counts the turns. **Reckless:** winds like mad. **Streaming:** counts aloud with the one viewer, who is typing and does not finish.
- **Hide.** `hide_info` (cover, poor, 17 m) · `hide_photo_booth` (booth, good, 36 m); see c5.02. **Ways out.** The whole known loop.
- **Caught.** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood.** The handle turns in a wet hand, and this time nobody wipes it. The seam tears, and nothing runs out: he is the only one here who cannot bleed. (Danny; fresh)
- **Threat.** Peeky, right behind him. One of the five. **Step.** Front shutter 7: the last time, first part.
- **Answer.** As in 02 from the first touch on.

**`c5.02_the_loop`** · changed · minute 141, 3 min · 04:45 · tension 10 · Whole mall
- **Mind.** No thoughts. The legs know the way; they drove it laughing. **Goal.** "RUN"
- **Main way.** Up the stopped escalator, then the scooter lap the other way round, on foot, down the west stairs and along the street to the glass, with all lights going out behind him. Everything learned is used once: cones; the coin tin down the west stairs; the mouse to the left while he runs to the right; a grille wound down a turn; the lamp of the upper toilets, which shows how far behind he is; the corner of the eye for the playhouse across the opening.
- **Side way.** The rear corridors, both storeys: shorter, dark, light on a button.
- **Careful:** never looks back. **Reckless:** looks once. **Streaming:** holds the phone backwards over the shoulder: that is looking.
- **Hide.** `hide_locker_sec` (locker, poor, 9 m) · `hide_photo_booth` (booth, good, 66 m); the booth lies on the lap. **Hiding here means staying.** He straightens the curtain, like Gary. He sits down outside. He does not look in. He would wait for years. **Ways out.** Left or right at every landing; the glass.
- **Caught.** scene 8 of `17-blood-and-death.md`, *the shears*
- **Threat.** Peeky, full body, at last. Slot 14; catches as in `09`. **Step.** The known way 7; hiding 7.
- **Answer.** They have known better for two hours.

**`c5.03_the_glass`** · stays · minute 144, 1 min · 04:48 · tension 9 · Atrium
- **Mind.** "No, no, no." **Goal.** none
- **Main way.** The glass floor of the fountain hall. It holds a mannequin. It does not hold two people.
- **Careful, reckless, streaming:** all the same.
- **Hide.** None. **Ways out.** Down.
- **Threat.** The fall ends the chase. **Step.** One-way movement; lift and stairs stay.
- **Answer.** As in 02.

**`c5.04_quiet`** · stays · minute 145, 2 min · 04:50 · tension 2 · Chapel
- **Mind.** Ears ringing. Emptied. **Goal.** "Find another way out"
- **Main way.** The chapel, glass on the floor, one candle. Its flame leans to the side: air comes from somewhere. North, the studio.
- **Side way.** Sit down. The number says 0, or 1, and now they know who that is.
- **Careful:** sits. **Reckless:** goes at once. **Streaming:** says "Hi again."
- **Hide.** None needed. **Ways out.** Two doors.
- **Threat.** None. A real rest.
- **Answer.** As in 02. Still the only room in which nothing ever happens.

**`c5.05_eight_plinths`** · stays · minute 147, 3.5 min · 04:56 · tension 9 · Studio 1996
- **Mind.** Calm and frightened. **Goal.** "Get across the studio"
- **Main way.** Six on their plinths, applause from empty seats, tag 8 / DANNY. Across the room, or up on the plinth.
- **Side way.** Two learned things work: the fuse of the stage lights comes out by hand (dark for him, and for them), and the doll can speak from the far side.
- **Careful:** crosses between applause. **Reckless:** dashes, and stands on the plinth anyway. **Streaming:** knows how to pose by now.
- **Hide.** `hide_studio_flat` (cover, poor, 6 m) · `hide_risers` (under, good, 13 m); he knows them all. The plinth is the hiding place. **Ways out.** Four doors; `d_studio_gen` stands open with light behind it.
- **Caught.** scene 5 of `17-blood-and-death.md`, *the stand*
- **Threat.** The inspection. **Step.** Standing still 7; counting 7; watching 7: a full house; circuits 7: choosing the dark.
- **Answer.** As in `09`: thirty seconds are a decision.

**`c5.06_his_hand`** · stays · minute 150, 0.5 min · 05:01 · tension 7 · Studio 1996
- **Mind.** "He's not looking at me." **Goal.** none
- **Main way.** He stands with his back to her, one hand held out behind him. The way to the lift is free.
- **Side way.** Take his hand.
- **Careful:** goes. **Reckless:** hesitates. **Streaming:** for once does not film.
- **Hide.** None needed. **Ways out.** All doors.
- **Threat.** None. **Step.** The last return.
- **Answer.** Belongs to `09-endings.md`.

**`c5.07_the_door`** · changed · minute 151, 2 min · 05:04 · tension 6 · Entrance
- **Mind.** Ninety-eight turns with the back to the room. The first task of the night, one last time, knowing the price. **Goal.** "Open the door"
- **Main way.** The handle is still on the shaft. The dial still says 42; he has left it as it was. Ninety-eight turns without turning round, then glass, then a chain on the outside.
- **Side way.** Tie the handle with yellow thread from the repair kit when an arm gets tired. What mended his smile holds the door.
- **Careful:** never looks. **Reckless:** looks at 60 percent, once. **Streaming:** turns to the camera at the end, like everybody.
- **Hide.** No reason to.
- **Blood.** A red hand on the inside of the glass, with morning behind it. (Danny; fresh)
- **Threat.** In the lift the display says `LOAD: 1`. From its door on steps, half a beat late, and nothing else: he knows who will be standing at the door. **Step.** Front shutter 7: the last time. Light 7: a lamp outside. Calling for help 7. **The second no**.
- **Answer.** Belongs to `09-endings.md`, 3.0. The same contractor, the same chain as upstairs.

**The endings** follow `09-endings.md`. With the epilogue they are counted as five minutes.

---

## 7. Hiding

<!-- plan:count -->
**130 places of 13 kinds, plus posing as the 14th.** 81 are real hiding places with an entry and an inside, 45 of them good and 36 near and poor; 49 are cover: a counter or a shelf one crouches behind, no prompt.
<!-- /plan -->

All fourteen places of today keep their id and position. On Level P every pillar works as cover as well; pillars have no id.

### 7.1 Rules for all of them
1. **Inside there is always something to do:** watch, breathe, decide when to leave. Never only wait.
2. **Two choices.** Where something hunts there is a near, poor place, and a good one a little further. Measured in 7.4.
3. **Entering makes a noise,** each kind its own. Climbing in while he sees you is not hiding (the code already does it this way).
4. **The end is told by his feet,** never by a timer: three steps away, a door, quiet, then the fourth note.
5. **Nothing kills in the first second.** He listens, leans in, and only then opens.
6. **He learns kinds, not places.** First use: he looks elsewhere. Second: he touches it from outside, something small is different, three hummed notes. Third: he looks into this kind first, slowly, and there is time to leave. Only hides with a hunter near count. Every use of another kind takes one step back.
7. **A place marked OCCUPIED is outside all of this** (`c2.95`).
8. **Every place has something to look at,** and what one sees him do is always a kindness. Whoever hides gets to know him.
9. **Mannequins do not search.** They stand where they last saw you. That is where they are when you come out.
10. **You may leave at any time,** and walking away calmly behind his back often works.

### 7.2 The kinds

| Kind | Rule | Risk | What one sees | Its twin in Bellamy's Home when it is the favourite (c4.21) |
|---|---|---|---|---|
| **rack** | walk in, no animation, the quickest | hangers ring on for two seconds; feet show from three metres | slits between coats | room 19: coats that breathe |
| **rail** | stand still among garment bags; the outline is the disguise | any turn of the head; bags swing | shadows through cloth | room 3: one suit too many |
| **curtain** | on a stool the feet are gone | feet; light behind you draws your outline | a gap, and the mirror behind you | room 4: a hand flat against the shower curtain |
| **stall** | lock, feet up; balance costs breath | the lock shows red; the sensor lamp | under the door | room 4: the bathroom door says OCCUPIED in his card's lettering |
| **under** | slow in, slow out, two seconds each | anything hanging out; a flashlight | shoes only | room 14: two pale palms on the floor under the bed |
| **box** | full cover, one hole, no running start | each shift crackles; it can be moved with you in it | one hole, one direction | room 13: the shed is held shut from inside |
| **locker** | best for holding the breath, but metal talks | breath fogs the slats; knocks if you turn | slats | room 3: the slatted doors, two fingers through them |
| **booth** | sit; the best view | coin light, seat speaker, reflection | almost everything | room 17: a cinema seat is folded down |
| **row** | crawl along, change place while hidden | popcorn under a hand; a seat flips up | ankles | room 17: a head behind the last seat |
| **ball pit** | sink; the slowest, the safest from eyes | the dent stays ten seconds, balls settle | nothing | room 11: a play tent full of balls. They settle |
| **sheet** | become furniture; one may shift one step at a time | cloth moves with each breath; dust | grey light, shadows | room 20: a sheet where no furniture is |
| **deaf** (cold room, car boot) | nobody finds you, and you hear nothing | nothing; you must decide when to open | nothing | room 18: a big freezer, lid ajar |
| **cover** | crouch, move round it; no hold, no prompt | your shadow; standing up | everything. That is the price | room 5: somebody crouches on the other side of the island |
| **pose** | step on an empty plinth and hold it like them | any movement | everything, him too, face to face | room 20, the tape outline |

**Pose** comes last on purpose: forced in c3.09, possible afterwards, always perfect, and always one step nearer to what he wants. Two uses are free. From the third on somebody has dusted the plinth. Each use counts as in `09`. The eight `pose_...` places of today stay; new are `pose_home` (F 2, -37.5) and `pose_doors` (G 3.2, 22), the plinth of c5.21.

**The occupied twin** appears only if one kind was used at least twice with a hunter near. The closet of room 14 is never the occupied one: it is a way.

### 7.3 All places

Storey B/G/F, metres. *Old* = id of today. Wave: which build round (section 14).

<!-- plan:places -->
| Id | Kind | District | Room | Storey x, z | Quality | What is particular here | Wave |
|---|---|---|---|---|---|---|---|
| `hide_photo_booth` | booth | 1 | `concourse_g` | G -22, 1.6 | good | the four photos of whoever sat here last; the slot under the curtain shows shoes | old, 1 |
| `hide_stall` | stall | 1 | `wc_g_men` | G 8.4, 18.6 | good | men's, last cubicle; "SAM + NELL WERE HERE 1995" scratched low on the door | old, 1 |
| `hide_stall_w` | stall | 1 | `wc_g_women` | G 16.43, 19.05 | good | women's, last cubicle; the lock sticks for half a second | 1 |
| `hide_info` | cover | 1 | `concourse_g` | G 6, 9.3 | poor | under the info desk: 34 years of chewing gum and one child's drawing taped at child height | 1 |
| `hide_coffee_sofa` | cover | 1 | `coffee` | G -17.75, 16.6 | poor | behind the sofa; dust, a straw, and Danny's own sleeping bag if he camped here | 2 |
| `hide_wc_dryer` | cover | 1 | `wc_g_men` | G 10.45, 16 | poor | the dead corner behind the hand dryer of the men's room | 2 |
| `hide_cart_g` | cover | 1 | `concourse_g` | G 9.9, 3 | poor | cleaning cart, ground: rolls with you, one wheel squeaks | 1 |
| `hide_fitting_1` | curtain | 2 | `fitting` | G -29.8, -23 | good | mirror behind you shows the gap in the curtain | old, 1 |
| `hide_fitting_3` | curtain | 2 | `fitting` | G -25.4, -23 | poor | no stool in this one | old, 1 |
| `hide_castle` | box | 2 | `toy_kingdom` | G -5, -22 | good | toy castle; one arrow slit | old, 1 |
| `hide_rack_1` | rack | 2 | `bellamys` | G -15.3, -16.9 | poor | round coat rack by the window; where the boy hid | 1 |
| `hide_rack_2` | rack | 2 | `bellamys` | G -21.6, -16.6 | poor | winter coats; dark, warm, smells of somebody's perfume (caption) | 1 |
| `hide_rack_3` | rack | 2 | `bellamys` | G -12.6, -16.4 | poor | sale rack, thin: gaps between the hangers | 1 |
| `hide_train_table` | under | 2 | `toy_kingdom` | G 2.7, -17 | poor | under the train table; the train starts if you bump a leg | 1 |
| `hide_toy_tent` | box | 2 | `toy_kingdom` | G 8.9, -19.6 | good | play tent; your torch makes you a shadow on the cloth | 1 |
| `hide_volt_carton` | box | 2 | `volthouse` | G 14.6, -21.2 | good | big-screen carton, handle holes at eye height | 1 |
| `hide_bell_cupboard` | locker | 2 | `bellamys` | G -9.6, -18.2 | good | tall cupboard for returned hangers beside the till; the hangers inside touch your ears | 1 |
| `hide_volt_table` | under | 2 | `volthouse` | G 25.9, -21.2 | poor | under the back demo table; cables hang down like hair | 2 |
| `hide_rack_4` | rack | 2 | `bellamys` | G -24.6, -15.8 | poor | rail of belts and scarves by the window; they swing at face height | 2 |
| `hide_bell_till` | cover | 2 | `bellamys` | G -10.9, -19.2 | poor | behind the till; the alarm button is under your knee | 1 |
| `hide_volt_counter` | cover | 2 | `volthouse` | G 30, -15.2 | poor | behind the till; the demo camera can still see you | 1 |
| `hide_volt_island` | cover | 2 | `volthouse` | G 19.2, -17.9 | poor | low island of boxed vacuums in the middle of the shop | 1 |
| `hide_toys_counter` | cover | 2 | `toy_kingdom` | G -8, -15.1 | poor | behind the counter; the wrapping paper moves in the draught | 2 |
| `hide_volt_tables` | cover | 2 | `volthouse` | G 17, -16.3 | poor | between two demo tables; every phone on them has a tether | 2 |
| `hide_gondola` | cover | 2 | `toy_kingdom` | G 4.6, -18.4 | poor | low shelf in the middle of the shop | 2 |
| `hide_gondola_2` | cover | 2 | `toy_kingdom` | G 4.4, -13.7 | poor | low shelf by the door; from the street one sees your head | 2 |
| `hide_staff_locker` | locker | 3 | `staff_room` | G 17.6, -32.5 | good | locker 14: "DEB" on tape, a cardigan | 2 |
| `hide_locker_sec` | locker | 4 | `security` | F -2.5, 14 | poor | Gary's locker; a mirror tile, a photo of a boat | old, 1 |
| `hide_ballpit` | ball pit | 4 | `playhouse` | F 5.5, -20.5 | good | you sink; the dent stays visible for ten seconds | old, 1 |
| `hide_cinema` | curtain | 4 | `cinema` | F -29.5, -17 | good | side curtain; the screen light shows your outline if the reel runs | old, 1 |
| `hide_kitchen` | deaf | 4 | `food_court` | F -29.8, 22.8 | good | dead walk-in fridge; safe, and you hear nothing at all | old, 1 |
| `hide_row_rear` | row | 4 | `cinema` | F -16.63, -18.4 | poor | third row from the back; a coat hangs over the seat in front | 1 |
| `hide_row_side` | row | 4 | `cinema` | F -22.03, -21.8 | poor | side block by the wall; an aisle light at your cheek | 2 |
| `hide_party_table` | under | 4 | `playhouse` | F 8.1, -14.6 | poor | birthday table with paper cloth, WHO IS EIGHT TODAY? | 1 |
| `hide_slide` | box | 4 | `playhouse` | F -3.4, -21.75 | good | inside the bottom of the slide | 1 |
| `hide_sim` | booth | 4 | `arcade` | F 25.6, -19.6 | good | sit-in racing cabinet with a curtain; the seat speaker hums | 1 |
| `hide_row_mid` | row | 4 | `cinema` | F -19.33, -20 | poor | floor between rows; popcorn cracks under a hand | 1 |
| `hide_row_back` | row | 4 | `cinema` | F -13.7, -21.6 | good | last row; you see every seat back | 1 |
| `hide_row_front` | row | 4 | `cinema` | F -23.38, -19.2 | poor | front row, under the screen: the best seat and the worst place | 2 |
| `hide_air_hockey` | under | 4 | `arcade` | F 24.9, -16 | poor | under the air hockey table; the fan blows on your neck | 1 |
| `hide_wc_f` | stall | 4 | `wc_f_women` | F 13.9, 22.4 | good | upper toilets, end cubicle | 2 |
| `hide_ball_bin` | cover | 4 | `playhouse` | F -6.4, -14.9 | poor | behind the bin for lost balls | 2 |
| `hide_race_pods` | cover | 4 | `arcade` | F 12.4, -17.43 | poor | between two driving games | 1 |
| `hide_cart_f` | cover | 4 | `concourse_f` | F -15.5, -11.2 | poor | cleaning cart, upper: stands in the cinema doorway | 2 |
| `hide_prize` | cover | 4 | `arcade` | F 13.7, -22.8 | poor | behind the prize counter; eyes of forty plush toys | 2 |
| `hide_ball_wall` | cover | 4 | `playhouse` | F 1.85, -18.6 | poor | behind the padded wall | 1 |
| `hide_claw` | cover | 4 | `arcade` | F 11.9, -14.1 | poor | between the claw machine and the breaker panel; the toys look at you through the glass | 2 |
| `hide_home_stock` | box | 5 | `home_stock` | F 7.4, -30.5 | good | stock room: flat furniture boxes with a gap between them | 2 |
| `hide_loft` | under | 5 | `home_beds` | F 0.75, -45.2 | good | room 12, loft bed: you lie above eye level, not below | 2 |
| `hide_bed_2` | under | 5 | `home_floor` | F -16.9, -45.2 | poor | room 2, double bed: valance to the floor, one gap | 1 |
| `hide_wardrobe_3` | locker | 5 | `home_floor` | F -5.5, -45.3 | good | room 3, slatted doors | 1 |
| `hide_shower` | curtain | 5 | `home_floor` | F -6.3, -51.4 | good | room 4, bathroom: plastic, clear up to the knee | 2 |
| `hide_dining` | under | 5 | `home_floor` | F -28.2, -36 | poor | room 8, a cloth down to the seats and six pairs of shoes | 1 |
| `hide_kids_tent` | box | 5 | `home_beds` | F -4.2, -45.2 | good | room 11, tent bed | 2 |
| `hide_garden` | box | 5 | `home_floor` | F -29.8, -51 | good | room 13, the wooden shed of the garden set | 2 |
| `hide_bed_14` | under | 5 | `home_floor` | F -15.1, -37.6 | poor | room 14: his own bed, down to the sock | 1 |
| `hide_closet_14` | locker | 5 | `home_floor` | F -18.45, -35 | good | room 14: the closet. Its back wall is a door | 1 |
| `hide_guest` | under | 5 | `home_beds` | F -2.2, -50.8 | poor | room 15, high iron bed; only the dark hides you | 2 |
| `hide_coats_19` | rack | 5 | `home_floor` | F -16.5, -27.6 | poor | room 19, hall stand with sample coats | 1 |
| `hide_bunk` | under | 5 | `home_floor` | F -21.1, -50.6 | poor | room 6, lower bunk; the slats above you give a little, as if somebody lay there | 2 |
| `hide_home_hamper` | box | 5 | `home_floor` | F -5.5, -31.2 | good | room 18, laundry hamper on wheels; it smells of new cloth (caption) | 2 |
| `hide_wardrobe_2` | locker | 5 | `home_floor` | F -19.2, -42.9 | good | room 2, slatted doors opposite the bed; one shirt inside, with a price tag | 2 |
| `hide_desk_9` | under | 5 | `home_floor` | F -20.35, -44.7 | poor | room 9, knee hole of a study desk; a globe that turns when you bump it | 2 |
| `hide_tea_table` | under | 5 | `home_beds` | F -3.5, -42.9 | poor | room 11, children's table with a paper cloth, four small chairs | 2 |
| `hide_nursery` | cover | 5 | `home_beds` | F 5.5, -46.02 | poor | room 16, behind the feeding chair | 2 |
| `hide_home_seats` | cover | 5 | `home_beds` | F 5.1, -48.6 | poor | room 17, behind the home cinema seats | 2 |
| `hide_isle` | cover | 5 | `home_floor` | F -28.1, -44.9 | poor | room 5, kitchen island | 2 |
| `hide_sofa` | cover | 5 | `home_floor` | F -28.4, -29.2 | poor | room 7, behind the corner sofa, facing a dead TV that mirrors the aisle | 2 |
| `hide_parlour` | cover | 5 | `home_floor` | F -7.1, -38.3 | poor | room 10, behind a high-backed armchair | 2 |
| `hide_flatpack` | cover | 5 | `home_beds` | F 2.45, -36.7 | poor | room 20, behind a stack of flat boxes: SOME ASSEMBLY REQUIRED | 2 |
| `hide_archive` | locker | 6 | `archive` | B -11.6, 6 | good | staff locker, 1996 calendar inside the door | old, 1 |
| `hide_generator` | locker | 6 | `generator` | B 29.8, -4 | good | tool locker; the vibration hides your breath while the engine runs | old, 1 |
| `hide_boiler` | locker | 6 | `boiler` | B 30, 10 | poor | meter cupboard | old, 1 |
| `hide_loading` | box | 6 | `loading` | B -10.2, 21 | poor | pallet crate, one slat missing | old, 1 |
| `hide_store_rail` | rail | 6 | `mannequin_storage` | B -14.2, -9.4 | poor | a rail of shop uniforms at the end of row one | 1 |
| `hide_store_crate` | box | 6 | `mannequin_storage` | B -28.9, -7.4 | good | crate of arms and straw | 1 |
| `hide_store_cage` | box | 6 | `mannequin_storage` | B -13.3, -16.7 | good | stock cage with a blanket over it | 1 |
| `hide_store_back` | box | 6 | `mannequin_storage` | B -26, -21.1 | poor | an empty crate behind the shelf of heads | 1 |
| `hide_store_wrap` | sheet | 6 | `mannequin_storage` | B -17.4, -5.2 | poor | plastic sheet over a half-packed group of three | 1 |
| `hide_hamper` | box | 6 | `workshop` | B -20.5, -33.5 | good | canvas laundry hamper on wheels; it rolls if you jump in | 2 |
| `hide_gen_grate` | under | 6 | `generator` | B 22.5, -6 | good | cable trench under a floor grate: feet walk over you | 1 |
| `hide_gen_duct` | box | 6 | `generator` | B 30.1, -16.2 | poor | mouth of the air duct; the draught pulls at your sleeves | 2 |
| `hide_gen_cabinet` | locker | 6 | `generator` | B 17, -23.45 | good | old switch cabinet, emptied; one screw hole at eye height | 2 |
| `hide_costume` | rail | 6 | `costume_store` | B 7.5, -34.6 | good | costume store, back rail: six old suits. You make seven | 2 |
| `hide_dock_cage` | box | 6 | `loading` | B 7.6, 21.5 | good | stock cage with bales of cardboard, a few steps from the hoist | 2 |
| `hide_store_aisle` | cover | 6 | `mannequin_storage` | B -19.6, -11.6 | poor | between two wrapped figures; you make three | 1 |
| `hide_store_boxes` | cover | 6 | `mannequin_storage` | B -23.4, -13 | poor | stack of flat boxes | 2 |
| `hide_archive_shelf` | cover | 6 | `archive` | B -15.1, 12.4 | poor | rolling shelves; you can push them | 1 |
| `hide_gen_tank` | cover | 6 | `generator` | B 14.2, -18 | poor | behind the day tank; warm pipe on your back | 1 |
| `hide_gen_drums` | cover | 6 | `generator` | B 13.55, -8.6 | poor | behind three oil drums | 1 |
| `hide_gen_battery` | cover | 6 | `generator` | B 28.1, -9.9 | poor | behind the battery rack | 1 |
| `hide_gen_block` | cover | 6 | `generator` | B 21, -15.3 | poor | behind the engine block; the hot side, the loud side | 1 |
| `hide_store_crates` | cover | 6 | `mannequin_storage` | B -26, -3.4 | poor | behind a crate at the south wall | 2 |
| `hide_store_open` | cover | 6 | `mannequin_storage` | B -15.3, -19.7 | poor | behind the open crate, among loose arms | 2 |
| `hide_studio` | rail | 7 | `studio_1996` | B -10.4, -22.5 | good | contestants' wardrobe: seven garment bags, an empty eighth hanger | old, 1 |
| `hide_risers` | under | 7 | `studio_1996` | B -6.6, -12.4 | good | under the audience risers, 1996 ticket stubs | 1 |
| `hide_audience` | row | 7 | `studio_1996` | B 2.3, -14.07 | poor | floor between the folding chairs | 1 |
| `hide_control` | cover | 7 | `studio_1996` | B 9.6, -14.4 | poor | under the control desk among cables | 1 |
| `hide_studio_flat` | cover | 7 | `studio_1996` | B 5, -22.15 | poor | behind a painted flat: a sunny street, 1996 | 1 |
| `hide_tv_camera` | cover | 7 | `studio_1996` | B -2.7, -14.5 | poor | behind the studio camera from 1996; its red lamp is out | 2 |
| `hide_vanity` | cover | 7 | `studio_1996` | B -6.8, -23.35 | poor | behind the make-up table, beside an empty yellow suit | 2 |
| `hide_studio_crate` | cover | 7 | `studio_1996` | B 8.7, -23.35 | poor | behind the prop crate and a rolled backdrop | 2 |
| `hide_sheet_1` | sheet | 9 | `ew_street` | G 42, 1.8 | poor | under a dust sheet beside two benches | 1 |
| `hide_sheet_2` | sheet | 9 | `ew_street` | G 51.6, -2 | poor | under a sheet among seven other shapes | 1 |
| `hide_sheet_3` | sheet | 9 | `ew_street` | G 60, 1.8 | good | under a sheet on a real bench: you can sit | 1 |
| `hide_sheet_4` | sheet | 9 | `ew_street` | G 67, -1.7 | poor | sheet beside a gumball machine | 2 |
| `hide_salon_dryer` | sheet | 9 | `ew_salon` | G 34, -8 | poor | under the cape on the eighth dryer chair | 1 |
| `hide_salon_back` | curtain | 9 | `ew_salon` | G 41.9, -14.7 | good | colour-mixing nook, bead curtain: it ticks | 1 |
| `hide_backdrop` | curtain | 9 | `ew_portrait` | G 50.6, -14.7 | good | behind the rolled "autumn" backdrop in the portrait studio | 1 |
| `hide_kennel` | box | 9 | `ew_pets` | G 64.25, -14.6 | good | the big kennel; the door has to be held shut by hand | 2 |
| `hide_table_8` | under | 9 | `ew_court` | G 49.7, 10.2 | poor | under the table laid for eight; no cloth, only chair legs | 2 |
| `hide_sheet_5` | sheet | 9 | `ew_end` | G 76, 9.2 | poor | sheet over a bench at the east end | 2 |
| `hide_pets_pen` | cover | 9 | `ew_pets` | G 62.2, -5.9 | poor | behind the puppy pen; straw, and a bowl with fresh water | 2 |
| `hide_salon_basin` | cover | 9 | `ew_salon` | G 36.6, -13.4 | poor | behind the wash basins | 1 |
| `hide_portrait_desk` | cover | 9 | `ew_portrait` | G 44.4, -6.4 | poor | behind the order desk | 2 |
| `hide_pets_till` | cover | 9 | `ew_pets` | G 54.8, -7.4 | poor | behind the pet shop till, beside the bubbling tank | 2 |
| `hide_travel` | cover | 9 | `ew_travel` | G 70, -10.4 | poor | behind the desk with the brochures: SOMEWHERE ELSE, FROM $299 | 2 |
| `hide_ew_planter` | cover | 9 | `ew_street` | G 35, 2.4 | poor | behind a planter. The plants are watered | 2 |
| `hide_fountain` | cover | 9 | `ew_court` | G 54.6, 11.35 | poor | lying in the dry fountain, among coins | 2 |
| `hide_ew_shelf` | cover | 9 | `ew_portrait` | G 51.95, -13 | poor | behind the shelf of picture frames | 2 |
| `hide_pets_gondola` | cover | 9 | `ew_pets` | G 58, -12.2 | poor | low shelf in the middle of the pet shop | 2 |
| `hide_travel_2` | cover | 9 | `ew_travel` | G 71.45, -9.5 | poor | behind the second desk; its chair is turned to the wall | 2 |
| `hide_ew_planter_2` | cover | 9 | `ew_street` | G 71.5, 2.4 | poor | behind the last planter; the earth is damp | 2 |
| `hide_boot` | deaf | 10 | `car_park` | B 61.75, 7.75 | good | boot of the wagon: folded blanket, a costume bag. Total dark | 1 |
| `hide_under_car` | under | 10 | `car_park` | B 59.9, 9.45 | poor | under the wagon: you see bay lights walk | 1 |
| `hide_booth_p` | booth | 10 | `car_park` | B 40.4, 15.5 | good | attendant's booth; radio, ticket rolls, a stool | 2 |
| `hide_tarp` | sheet | 10 | `car_park` | B 57.1, -3.2 | good | under a tarpaulin with parking cones | 1 |
| `hide_p_locker` | locker | 10 | `car_park` | B 37.5, -9 | good | attendant's steel locker by the lobby door; a high-visibility vest, a calendar from 2019 | 2 |
| `hide_p_cage` | box | 10 | `car_park` | B 80.2, 9 | good | stock cage at the east wall with a blanket over it; you see the bays light up one after the other | 2 |
| `hide_pallets` | cover | 10 | `car_park` | B 71.9, -16.75 | poor | behind two wrapped pallets at the north wall | 2 |
<!-- /plan -->

### 7.4 Measured

Every point of a hunted floor (2 m grid), distance on foot round the furniture through the doors that are open in that beat. The last two columns come from `walk_night.py`: he enters by a door and is heard, or he stands eight metres away, sees you and runs at 4.9 m/s. *Safe* means: in a hiding place or out of the room before he has you, with the rule that climbing in within his sight is not hiding.

<!-- plan:measured -->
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

On Level P every pillar counts as cover. The toilets (c2.22) are left out: that visit cannot kill.

**Honest reading.** Whoever hears him has an answer; that is the promise the fear rests on. It holds in every room for the careful and for the reckless player, and nine times out of ten or better for one who does not know the room (worst: the arcade, 90%). Two choices within 8 m, the wish of `13-progression.md`, are there on three quarters of every hunted floor and on four fifths in most rooms; the rest is bare floor in the cinema, the East Wing and Level P. Being seen from eight metres in the open is the bad case, and it is meant to be: whoever runs without thinking or does not know the room is caught in a quarter of the cases at best (Bellamy's) and in more than half at worst, most often in Bellamy's Home, on the wide floor of the East Wing and in the arcade. Play those three first with real people. If they die there more than twice, give the player the first metre: let him start running when he steps round the corner, not when he sees.

### 7.5 Caught: which scene where

`17-blood-and-death.md` tells the eight death scenes; this plan gives each its place. The room in which he is caught decides, not who catches him: a mannequin only holds him by the shoulders until the other one comes. 18 beats can end the run. c2.05, c2.06 and c2.22 cannot: there he learns.

<!-- plan:deaths -->
| Scene | Caught where | Beats | Played at |
|---|---|---|---|
| 1 the hug | in the open: streets, shops, playhouse and arcade, East Wing, Level P, at the front shutter | c2.07, c2.08, c2.10, c4.02, c4.03, c4.23, c4.24, c5.01 | on the spot |
| 2 the tape measure | Bellamy's and its fitting rooms | c4.07 | `fitting_1` |
| 3 the smile | the service level; the picture cuts to his workshop | c3.01, c3.21, c3.07 | `workshop_center` |
| 4 the arm | the mannequin store | c3.02 | on the spot |
| 5 the stand | the studio | c3.09, c5.05 | `studio_plinth_8` |
| 6 the ankles | Bellamy's Home | c4.21 | `hide_bed_14` |
| 7 the front row | the cinema | c4.06 | `cinema_seat` |
| 8 the shears | the last run, wherever it ends | c5.02 | on the spot |
<!-- /plan -->

Scene 5 ends on the stand that is free, the one with the round 8, also for somebody who was found on plinth 7. Scene 2 can come earlier than c4.07 for whoever goes back to hide in the fitting rooms.

### 7.6 Blood: where, whose, how old

Nothing before c2.02, and at least eight minutes from one to the next (`17`, section 3). Every place lies on the way of its beat, or on a live camera.

<!-- plan:blood -->
| Minute | Beat | Room | Storey x, z | What is seen | Whose | Age |
|---|---|---|---|---|---|---|
| 34 | c2.02 | `exit_lobby` | F 32.95, 17 | the chain on the outside opens his palm. From here on the hand leaves marks: on the handle, on the glass of the phone, on a switch | Danny, right hand | fresh |
| 50 | c2.22 | `wc_g_women` | G 16.1, 15.2 | beside his bag a plaster and a roll of gauze, opened for him. Tap, latch and basin are clean where his hand had been | Danny | wiped |
| 68 | c3.02 | `mannequin_storage` | B -12.4, -6.5 | on Walt's bench a figure waiting to be mended, chipped at the temple. What has run out and dried on her cheek is not varnish | one of the seven | old, brown |
| 76 | c3.21 | `generator` | B 11.05, -8.3 | behind the drums, under new white paint, brown hands at the height of people who sit. Eight marks of tape on the floor in front | those who waited there in 1996 | old, painted over |
| 85 | c3.07 | `generator` | B 21, -12.4 | the starter pulls the gauze loose: a red print on the lever | Danny | fresh |
| 104 | c4.05 | `fitting` | G -30.7, -21 | on the monitor: before the white hand pats the panel, it wipes Danny's print off the switch | Danny | wiped while he watches |
| 120 | c4.23 | `ew_salon` | G 36.75, -10.75 | in the mending basket an old collar of the costume. The inside is dark and stiff | whoever wore it first | old, brown |
| 140 | c5.01 | `entrance` | G -3.8, 23.3 | the handle turns in a wet hand, and this time nobody wipes it. The seam tears, and nothing runs out: he is the only one here who cannot bleed | Danny | fresh |
| 151 | c5.07 | `entrance` | G 0, 23.9 | a red hand on the inside of the glass, with morning behind it | Danny | fresh |
<!-- /plan -->

- **The hand:** open from c2.02, bandaged from c2.22, red through the gauze from c3.07, dirty and wet from c5.01. What it touches carries a mark until he has passed. First the marks are simply gone (c2.22). Then one sees who wipes them (c4.05). In the end nobody does (c5.01).
- **The first aid room** (`first_aid`): whoever looks in right after c2.02 finds the box shut and full. From c2.22 on it stands open, one plaster and one roll of gauze are missing, and the rest has been put straight. Whoever never goes to the toilets finds the gauze on the charging bench of c2.23.
- **The painted wall** is the west wall of the generator hall, on the way from the back door of the studio to `d_generator`. Whoever crouches behind the drums (`hide_gen_drums`) has it beside him, two and a half metres away, and his eyes are as high as the hands.

---

## 8. Things in the hand

Fifteen tools, hands and one small backpack, no crafting, no icons. Each has a day life, two uses, and one use against its purpose. **No thing is a key to a door the player stands at.** Everything he puts down comes back (section 4).

| Thing | Found | First use | Second use | Turned round | History |
|---|---|---|---|---|---|
| **Phone** | c0.02 | light, camera, the number | voicemail, map, list, the only clock that is right | from Ch. 4 on every picture of him is a look at him; its light shows through cloth | the album with four digits |
| **Winding handle** | info desk, c2.04 | the toy shop's grille | the front shutter, c5.01 and c5.07 | winds grilles **down** as well: a barrier (c5.02) | Gary in '09: "Couldn't lift my coffee for a week" |
| **Gary's spare torch** | same desk, in its cradle | wide, warm light | freezes figures from Ch. 3 on | the cradle hangs on circuit A; a beam points back at you | "NOT A TOY. (GARY.)" |
| **Walkie-talkie** | same desk, on | bubbles, a radio, now and then a chair | tells where he is: bubbles alone, he is out; humming, he is at home | squeals near its twin | the pair belonged to Walt and the mascot |
| **Walt's map** | same desk | order A, B, C; what a battery can and cannot | *Front one slips by hand these days* | on the back a drawing of eight plinths | "I'm going home." |
| **Little Echo** (a choice) | Toy Kingdom, c2.04 | says "Hello!" when he is near | plays your whisper elsewhere | she also repeats where you were | her battery box is empty. Nobody says so |
| **Card of six fuses** | arcade panel, c2.07 | the television cart, c3.03 | the stage lights go out with one, c5.05 | c4.05: *taking one out* is the use | Walt bought them by the card after 1996 |
| **Wind-up mouse** | Toy Kingdom, any time | draws a line across the clapping floor, c4.03 | lights other bays on Level P, c4.24 | stands wound beside your sleeping bag, c5.21 | last delivery the shop ever got |
| **Tin of coins** | arcade, on the change machine, c2.07 | thrown: noise somewhere else | the flash of the photo booth; the vending machine | rattles in the bag when you run | "CLAIRE'S COLLEGE" on tape. Eleven dollars |
| **Chalk** | store room bench | tick what is stock | mark a door you came through | c4.23: the tick on your own back | Walt's counting hand is on every crate |
| **Mannequin hand** | straw of the loading bay | wedges the starter, c3.07 | holds a grille button | it is the hand on camera two in c4.05 | ring finger mended once, neatly |
| **Fuel can** | loading bay | feeds the engine | leaves a trail that glistens later | takes both hands: no light, no phone | "BORROWED 2/11, W." |
| **Repair kit of the mascot** | salon, c4.23 | a thread across a doorway tells you when it breaks | ties the handle, c5.07 | what mended his smile holds your door | seven shades of yellow, one used up every four years |
| **Car key, tag SAYER** | salon, c4.23 | headlights, boot | the car radio as a noise | the light shows you as well | Sam and Nell came together. 14 JUN 1996 |
| **What is in the backpack** | c0.03 | power bank: one full charge, once, whenever you like | the rig in its shrink-wrap, c4.09 | the sticky note is from her | CHARGED THIS FOR YOU |

**Keepsakes**, no tools: the boy's cap, the candle, the dry daffodil. They belong to `09-endings.md`; this plan only gives them their place.

**Gauze and plaster** (c2.22) are no tool either. He puts them on and forgets them. They say how late it is.

**When something new comes into the hand:** Ch. 2 phone, handle, torch, walkie, map, doll, fuses, coins. Ch. 3 chalk, hand, can. Ch. 4 kit, key. In Ch. 5 nothing.

**Who misses a thing** loses a choice, never a way: no mouse, one walks slowly over the clapping floor; no hand, one holds the starter; no key, the car stays shut and a pillar does as well; no coins, he has his bus money.

---

## 9. Tasks as ladders

Nine ladders with seven rungs: **see it by day, need it, do it in peace, do it under pressure, a rule breaks, see it undone, do it one last time.**

| | 1 see | 2 need | 3 in peace | 4 pressure | 5 rule breaks | 6 undone | 7 last time |
|---|---|---|---|---|---|---|---|
| **Front shutter** hope | c1.08 Gary holds DOWN, talks of 140 turns | c2.21 steel, a dial at 0 | c2.04 the toy shop's grille | c3.21 the chain hoist | c4.01 somebody holds DOWN | c4.08 motor dismantled, handle on its hook | c5.01, c5.07 |
| **Circuits** pride | c1.03-06 a reset at panel B | c1.12, c2.01 one section left | c2.05 the first wire | c2.07 eight cabinets | c2.10 the battery sinks; c3.07 back turned | c4.05 a hand switches one off | c4.07 back on; c5.05 choose the dark |
| **Hiding** trust | c1.21 a child explains it | c1.08 Gary comes | c2.22 a cubicle | c3.07 the hall | c4.21 occupied | c4.25 a chair above every place | c5.02 hiding is staying |
| **Standing still** shame | c0.01, c1.04 a pose for fun | c2.05 somebody does it to you | c2.22 the lamp goes out | c3.09 plinth 7 | c4.07 help looks at you | c4.23 seven at a table do it better | c5.05 plinth 8 |
| **Light that notices you** being seen | c1.08 "I'm still in here!" | c2.22 it lights for him | c3.01 the bulb | c3.06 both hands full | c4.06 the dark parts of a film | c4.24 your own lamp | c5.07 a lamp outside |
| **Watching** guilt | c0.02 eleven views | c1.11 who is filming? | c3.03 clap | c3.04, c3.10 every button works | c4.02 you, from behind | c4.25 his chairs | c5.05 a full house |
| **Calling for help** loneliness | c1.07 Mom calls | c2.02 911 | c2.03 voicemail | c4.01 a hum on the speakers | c4.07 help sees a figure | c4.10 one unique viewer | c5.07 whoever comes |
| **Counting** belonging | c1.21 "to twenty" | c3.02 60, 60, 61, 60 | c3.02 chalk | c3.21 eight crates | c4.22 eight plates | c4.23 a tick on your own back | c5.05 tag 8 |
| **The known way** home | c1.10 laps on a scooter | c2.02 the sprint | c2.23 from the rail | c2.10 do not run | c4.06 in the dark, by heart | c5.21 all corrected | c5.02 |

**One use, one meaning:** no rung repeats the one before in the same place with the same thing. **Never the same kind of activity twice in a row:** true for the whole table in section 5.

**The list on his phone** is the only quest log. After c2.02: *light. phone. front door. home.* With Walt's map: *engine*, squeezed in before the door. After c3.10: *front door. home.* After c4.08 empty; then *how does he get out?* After c4.10 one word: *Mom.*

---

## 10. Where they run

| Startled in | They run to | The first time it is | Later it is |
|---|---|---|---|
| Bellamy's | the street, towards the clock | open, moonlit, safe | c2.06: the lamp is there, and he under it |
| the ground street | the toilets | lit, small, safe | c2.22: the lamp has a second customer. c5.02: it shows how far behind he is |
| the arcade | the gallery rail | the best view in the mall | c5.02: the loop |
| the store | the bulb by the stairs | it stays on for whoever stands still | c3.11: seen in full light, how small this room is |
| the generator hall | the chapel | the one room nothing enters | c5.04: broken glass, still safe |
| VoltHouse | the front doors | closed, but theirs | c5.01 |
| the cinema | the rear corridor | light on a button | c5.02: it goes out behind you |
| Bellamy's Home | the store stairs, down | a shop they know | c4.07: the window, and a hand |
| the East Wing | the bright rectangle of the site door | always open | c5.21: a dust sheet hangs over it, ironed |
| Level P | the lit booth | a good view, one way out | their own lamp over it tells everybody |

**Five chases, five rules, each ends at a place and not in a cut**

| Beat | Kind | What decides it | Ends |
|---|---|---|---|
| c2.07 | noise | which light you leave on | the gallery |
| c2.10 | slow: they walk only behind your back | not running | the stairs down |
| c4.06 | a house full of heads | moving in the bright pictures only | the rear door |
| c4.24 | light: lamps show where everybody is | standing still long enough | a lift with a second door |
| c5.02 | the whole lap | everything learned, once | the glass |

The way out is visible before a chase starts, leads through known rooms and offers one left or right at least. Rooms with a single door (men's toilets, security, food court) never hold a hunt that can end a run.

---

## 11. What the day must plant

| By day | Pays off |
|---|---|
| "Front one's a hundred and forty." | every try at the front shutter |
| "I saw your shoes." "The hangers were talking." "You breathe really loud." | all hiding; Gary's line in `09` |
| the toilet lamp forgets Gary | c2.22, c4.24, c5.07 |
| the hum in the floor, "Did the floor just burp?" | c2.10, the engine |
| dust from a ceiling tile in take two | c4.25 |
| his own desk in room 14, $99; the closet that "goes somewhere" | c4.21 |
| hoarding SEE YOU IN SPRING 2020!, a contractor with boards at the plain site door | c4.23 |
| a chain and its tag, *Halvorsen Site Services*, on the outer handles | c2.02, c4.07, c5.07 |
| DON'T LOSE YOUR TICKET! | $87,656 in c4.24 |
| the most worn button of the lift has no number | c4.25 |
| four photos in the tray | the fourth in his mirror, c4.23 |
| one place to sleep | c2.21, c4.25, c5.21 |
| the green exit sign, in every take | the first no |

---

## 12. What changes against the beat sheet (02)

**24 stay, 24 change, 2 move, 11 are new.** (c1.03 to c1.06 count as one.) No beat id of 02 disappears.
- **Stay:** `c0.01`, `c0.02`, `c1.01`, `c1.02`, `c1.03-06`, `c1.07`, `c1.08`, `c1.10`, `c1.11`, `c1.12`, `c2.01`, `c2.06`, `c2.08`, `c2.09`, `c3.01`, `c3.05`, `c3.08`, `c3.09`, `c3.10`, `c4.07`, `c5.03`, `c5.04`, `c5.05`, `c5.06`
- **New:** `c1.21`, `c2.21`, `c2.22`, `c2.23`, `c3.21`, `c4.21`, `c4.22`, `c4.23`, `c4.24`, `c4.25`, `c5.21`
- **Moved** to the roof: `c4.09`, `c4.10`

| Changed beat | What is different |
|---|---|
| `c0.03` | retake and Zoe as in 09; the warm jacket stays at home |
| `c1.09` | a choice of where to sleep |
| `c2.02` | chain outside instead of a keypad; the doll calls on the way; the list appears |
| `c2.03` | no closing doors, no keypad |
| `c2.04` | goal is a voice, not three breakers; desk kit; two ways into the shop |
| `c2.05` | no panel key; three ways out; a hand on the hangers |
| `c2.07` | entry by crawling; the grille opens with the circuit |
| `c2.10` | stairs were never locked; the engine calls; lights go out towards him |
| `c3.02` | goal is to get through; counting is the player's idea and opens nothing |
| `c3.03` | the reason is the phone battery |
| `c3.04` | the reason is the clapping; it comes after the dock |
| `c3.06` | both hands full |
| `c3.07` | fuel from the dock; engine panel names missing circuits; mannequin hand |
| `c3.11` | no lock notice; blank button; ground floor; forty seconds |
| `c4.01` | a thumb on DOWN instead of a night lock |
| `c4.02` | no code; the question is who |
| `c4.03` | shorter, through the stock door; mouse |
| `c4.04` | open door, warm chair |
| `c4.05` | their button is taken away; storage is empty |
| `c4.06` | gallery and full cinema; leads into Home |
| `c4.08` | handle back on its hook, motor dismantled |
| `c5.01` | 42 of 140 turns; slack |
| `c5.02` | learned things used once; rear corridors; hiding is staying |
| `c5.07` | 98 turns; thread; glass and chain as in 09 |

Optional scenes and tapes:

| Id | Now |
|---|---|
| `c1.07b_supper`, `c2.95_occupied` | as in `09-endings.md` |
| `c2.90` tape 3, `c2.91` tape 4 | tape 3 at the information desk in c2.04; tape 4 on the playhouse stage, on the way in c2.07 |
| `c4.90` tape 7 | costume store. The camera on the eighth hanger can be found early and has no power. From c4.04 on it plays: a jingle, much too slow, up the dead hoist shaft. Going back down for it is the return `09` counts; ten seconds without dancing. About four minutes, not in the sum |
| `c4.91` tape 5 | toy castle |
| `c4.92` album / home video | the album stays with its four digits, his own secret and no door. The video itself plays for everybody on the roof |

### 12.1 The breaches named in 13, one by one

| Breach | Now |
|---|---|
| 0.7: doors gently close off the wrong wing | gone. Nothing closes. Whoever strays finds what section 3 lists |
| note 1, three breakers "or the basement stairs stay locked" | stairs are open from minute 31 on. Light, phone, music are wanted for themselves; the engine wants all three switched in and says so on its own panel |
| c2.02: keypad NO POWER, Walt's sign | gone. A chain on the outside, with a reason. First no |
| c2.05: panel key | gone. The panel is behind the returns rail |
| c3.02: the studio door opens after the counting | the door was open all along. Counting pays with knowledge |
| c3.11, c4.01: NIGHT LOCK ACTIVE | gone. Somebody holds DOWN |
| c4.01 to c4.04: code under the desk, camera 4, keypad | gone. The door of security stands ajar. The pull is the screen that shows him from behind |
| c4.05, c4.06: release lever, 80% | he takes *their* button away. Light and cameras are a choice with a price |
| c4.90: key in Gary's locker | gone. A sound leads there |
| album 0614 | stays |

### 12.2 Lines that change
Ids as in `StreamingAssets/lines`. There are no recordings of story lines in `game/Assets/Audio` yet, so changes cost little now.

| Line | Now | Proposal |
|---|---|---|
| `c2_02_ui_keypad`, `c2_02_sign_door`, `c2_02_danny_04` | keypad without power | retire. New: the contractor's note (card c2.02); Danny: "It's chained. From the outside. ...Who chains the *outside*?" |
| `c2_03_obj`, `_hint` | find the breaker map | "Info desk. Light first." |
| `c2_04_obj`, `_hint` | restore three breakers; crank up the shutter | "Somebody's in Toy Kingdom" / "The winding handle hangs at the info desk." |
| `note_01` | "All three or the basement stairs stay locked." | "In that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. Front one slips by hand these days, use the motor. Walt, Maint." |
| `c2_05_obj`, `_hint`, `c2_05_ui_key` | panel key at the counter | "Get some light" / "Panel A is behind the returns rail at the back of Bellamy's." / retire |
| `c2_07_obj` | fix the arcade breaker | "Get your phone back" (hint stays) |
| `c2_10_obj_hint`, `c2_10_ui_stairs` | service stairs are unlocked now | "The generator is under Bellamy's. Take the service stairs." / retire |
| `c3_02_obj`, `_hint` | find the one that isn't on the list | "Get through storage" / "The far door leads to the studio. The generator is behind it." |
| `c3_03_obj`, `c3_04_obj`, `_hint` | the tapes | "Charge your phone" / "Who's clapping?" / "Follow the clapping. Fix the tracking." |
| `c3_11_obj_hint` | up to the food court floor | "Take the service elevator up. The button is by the front doors." |
| `c3_11_ui_keypad`, `c4_01_ui_02` | NIGHT LOCK ACTIVE... | lamp on the panel: "DOWN: SECURITY" |
| `c3_11_danny_01` | "Security office. ...Sure." | move to c4.01, it fits better there |
| `c4_01_ui_01`, `_hint`, `_ui_03` | get the code, ENTER CODE | "Raise the shutter: hold UP" / "Somebody in security is holding DOWN." / retire |
| `c4_01_note_01` | code under the desk, camera 4 | "Dale, if you want the cameras, they run on the demo wall at VoltHouse. Stay out of my chair. Gary" |
| `c4_01_danny_01`, `_02`, `_04`, `_05` | night lock, code | retire. New: "Come on. Come on. ...No, up. *Up.*" / "Somebody's up there." `_03` moves to the album |
| `c4_01_danny_06` | "Camera four. Demo wall. ...Gary, I love you." | "Cameras. Demo wall. ...Gary, I love you." |
| `c4_02_ui_01`, `_hint`, `_ui_02`, `c4_02_danny_08` | camera 4, four numbers | "See who's up there" / "The cameras run on the TV wall at VoltHouse." / "SECURITY · MONITOR 1" / retire |
| `c4_04_ui_01`, `_hint`, `c4_04_danny_01` | get in with the numbers | "Talk to whoever is in there" / "The door's open." / "Hello? Sir? ...The chair's warm." |
| `c4_05_ui_01` to `_03` | release the night lock | "Take away their DOWN button" / "Hold: pull the console fuse" / "SECTIONS: STARTING 40%". `c4_05_danny_01` to `_04` **stay** |
| `c4_06_ui_01_hint`, `c4_06_danny_01` | stairs, hall, left at the scarf | "Along the gallery, through the movie theater, down through Bellamy's Home." / "Wall. Movies. Beds. Stairs. You know this. You just saw it." |
| `c4_09_ui_01_hint`, `_ui_05`, `_danny_03` | machine by the coffee counter; the jacket he did not pack | "You've got crackers." / retire both; the jacket hangs at home (`09`) |
| `ui_world_locked` | "Locked" | not used in the world |

`c2_04_danny_01` ("Bellamy's. Arcade. Movie theater. Thank you, Walt."), all lines of tapes, voicemails, officers and Mom **stay**.

**New lines, by estimate:** about 40 for Danny, 10 for Gary, 10 for the boy and his mother, 12 signs and notes. None for Peeky; new for him is humming three notes. They are not written yet, except where a card quotes them.

---

## 13. How it fits the other plans, and who needs what

**`17-blood-and-death.md`.** Sections 7.5 and 7.6 give every death scene and every trace of blood its place; the lines *Caught* and *Blood* stand in the beats here and in 02. What has to be built for it: 17, section 5.

**`08-mall-logic.md`.** Its list of toilets, back of house, first aid and labelled offices is built in. Two points to settle there: the shutter is **inside**, then laminated glass, then the chain (09 fixes this; 08 still says outside); and VoltHouse has a grille motor of its own. New answers for its list "Why doesn't he just...":
- *...wait for morning?* Nine o'clock is when everything here is collected (c3.21).
- *...drive out?* The ramp was walled up in 2019 (c4.24).
- *...climb down from the roof?* Twelve metres, no ladder (c4.09).
- *...go out through the dock?* A trailer stands in the door (c3.21).
- *...break the front glass?* Laminated, behind steel, until the last minute.

**`09-endings.md`.** All its counted moments stay on their beats: answers c1.07, c2.01, c2.07, c2.09, c3.01, c3.07, c3.11, c4.01, c4.06, c4.08, c4.09; refusals c0.01, c1.08, c3.03, c3.04, c3.10, c4.07, poses; returns c1.02, c3.05, c3.08, c3.10, c4.90; doll c2.04. Only the *place* of c4.09 is new: the roof instead of the coffee corner. The plinth in c5.07 now already stands there in c5.21.

**`10-player-mind.md`.** All fourteen slots keep their beat. Two notes: slot 13, version HIDE+ ("it is taken, warm, somebody breathes") should play in c4.21, where the taken place is visible from afar, and give c4.06 only the curtain rings; and the "nine minutes without a scare" now begin one beat earlier, above the ceiling. Apart from that, the new beats are the same for everybody.

**`11-cast.md`.** Its table "how many people" needs two rows: c4.06 with sixty seated figures (static, only heads turn, in dark frames), c4.21 with seven in the furniture. Never more than two that move within eight metres.

**For the building (`tools/world/layout_next.py`).** It is typed in: rooms, doors, stairs, hiding places in metres. Whoever changes it keeps: the two exits of every room with a hunt; the sight lines named under *Landmarks*; free floor of 1.6 m in front of every hiding place; no wall or shelf in front of the rear doors.

**For the code**
- One handler per panel (section 4). `Setup` of every beat must accept work done early.
- *He puts things back*: one small service, needed before any tool.
- Shutter: a dial with 40 turns of slack; `140 turns = 100%`, so c5.01 ends at 42 turns (30%) and c5.07 runs from there.
- Memory of kinds, occupied places, places marked OCCUPIED.
- Two components used often: a lamp that lights for movement (toilets, corridor buttons, Level P, porch) and lamps he switches off in an order (Home).
- Light: every new district needs the same two baked layers, *main* and *emer*. The districts hardly see each other, so they can be loaded in groups: main block, Home, East Wing with Level P, above.
- Chapter 1 as coded: `c1.02` hands over to `c1.21`, which then calls `PickNext`. Everything else keeps id and logic. c1.09 gets the choice of camp with the sofa as default; c1.11 one more line.

---

## 14. What it costs, in which order, what can go

| | District | Why it is worth it | How it stays cheap |
|---|---|---|---|
| cheap | **back of house** | removes every dead end behind the shops | one corridor kit, two storeys |
| cheap | **toilets** | first good hiding scene; asked for by 08 | small, tiled, one kit |
| cheap | **Level P** | the scariest light of the night | one bay, repeated 40 times; one car; one wall |
| cheap | **workshop, costume store, trailer** | his work, seen; the dock's truth | shelves, crates and suits that exist already |
| medium | **East Wing** | the turn of the night | two full rooms (salon, portraits); pets and travel light; the rest under sheets |
| medium | **above** | explains every step overhead | grating, railing, chairs. Seen from above, rooms use their far versions |
| medium | **the full cinema** | sixty heads, one idea | seated poses of figures that exist; heads turn only in dark frames |
| dear | **Bellamy's Home** | the best hunt of the game and the place where the favourite is taken | one wall kit, about sixty furniture models; only rooms 5, 8, 10, 14, 19 and 20 dressed to the last detail, the others at the quality of a catalogue photo, which is what they are |

**Build order**
1. Rooms and doors as grey boxes, all eleven districts, and walk the night once with a clock. Nothing else before that.
2. *He puts things back*, one handler per panel, the shutter dial.
3. Back of house, toilets, and Chapter 2 complete: it teaches everything else.
4. Chapter 3 with dock and trailer.
5. Bellamy's Home with c4.21, then the cinema with c4.06.
6. East Wing (salon, portraits, table), Level P, above, roof.
7. Hiding places of wave 2, side rooms, the versions of `10`.

**Hiding costs less than it looks:** 81 places with an inside use twelve behaviours. Eight exist in the code today, partly under other names (booth, curtain, stall, locker, ball pit; *castle* and *crate* are boxes, *fridge* is deaf, *wardrobe* is a rail). New are rack, under, row and sheet, and cover, which needs no entry at all. 68 of the 130 belong to wave 1, 62 can wait.

**The night was 175 minutes and is 158 now.** What went: the second half of c3.04's search, c3.11 down to forty seconds, one minute each from the screens (c4.02), the recordings (c4.04), the feeds (c4.05) and the full cinema (c4.06), half a minute or a minute from fifteen more; travel agency, pets and the booth on Level P lie beside the way. Minutes per beat: 02, 9.7, with the order for further cuts. **c4.03 is short, but it stays:** the doll waits there a second time. **If the team runs short,** the order is: travel agency, pets, first aid, staff room, half of Home (the rooms east of x -5; four places to hide in and three to crouch behind are lost, and no beat). **Never cut** c1.21, c2.22, c3.21, c4.21, c4.23, c4.25: without them the ladders have missing rungs.

---

## 15. What was checked, and what was not

**Checked by script.** `tools/world/check_layout.py` (building) and `tools/world/walk_night.py` (night and documents) are in the repository; run both after every change of the plan.
- No two rooms overlap (the fitting rooms lie inside Bellamy's, as today); every room can be reached; every hiding place lies inside its room with room to get in; all fourteen old ids are there.
- Removing one door, stair or ladder at a time strands nobody, with the three exceptions named in section 4.
- 1,552 states of the night, no dead end.
- Three players walk all of it: careful, reckless, lost. Minutes in 5.1, hunts in 7.4. Every district is met by day, at night and once more changed; every main place is visited three times or more; never the same kind of activity twice in a row; no walk without an event for more than 25 seconds for the careful player (24 at most; the lost one has up to 37, on Level P); something new to do or to know at least every fourteen minutes.
- Blood and death as `17` asks: none by day, first at minute 34, eight minutes apart, every trace in view of the way, one scene for each beat that can end the run.
- This file, `02-beat-sheet.md` and `docs/tech/mall-plan.md` name the same places, order, minutes, goals and distances.

**Not checked.** Nobody has played or seen any of this; the three players are a program. Not tested are: light, frame rate, the search through twenty rooms without ceilings, sixty seated figures at once, and whether players understand the slack in the shutter. How long people look, listen and dawdle is assumed. A careful first run comes to about 185 minutes, a reckless one to about 115.

**Open questions**
1. **The trailer** (c3.21) is the largest addition to the story: he needs eight, by nine o'clock. If the owner wants him without a reason, keep the empty foam and take away the consignment note.
2. **Age of the mall.** 34 years means it opened in 1992; `05-art-direction.md` speaks of a real mall of the 1980s. (Tape 1, *Opening Day*, is the first day of the contest and no contradiction.) Suggestion: keep 34 years, call the building late eighties in style.
3. **The home of Sam and Nell.** The folded clothes on the passenger seat and the tag SAYER make their story clearer than 02 does. The story team should read c4.23 and c4.24.
4. **Two players.** This plan is the night of one. The two-player night needs its own pass; the building and the hiding places can serve both.
