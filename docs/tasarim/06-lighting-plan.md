# 06 Lighting plan

Binding for whoever places, bakes, switches or grades light. Law: `05-art-direction.md` 1c and `08-mall-logic.md` 4. Places and times: `14-night-map.md`, `02-beat-sheet.md`.
The numbers live in `game/Assets/StreamingAssets/lighting.json` (77 rooms, 53 fittings, 22 states, 164 story lamps, 455 ceiling lamps, 75 battery heads, 72 beats, 12 sequences). **This file is generated** by `tools/blender/lighting/doc.py` from that file and `plan.txt`. Change `design.py` (fittings, districts, states) or `beats.py` (lamps, beats, sequences), then run `make.py`, `check.py`, `doc.py`.

## 1. What light does to the player

The night takes light away in one order and gives it back in another. The player should feel each step in the stomach before he can name it.

| Stage | Light is | He learns | What he does because of it |
|---|---|---|---|
| Day (1.01 to 1.07) | everywhere, warm, from three heights | where things are; that the booth and the inside of a coat rack are dark | walks in the open, looks up |
| Closing (1.08) | leaving, shop by shop, in the order a guard would do it | the building has switches and somebody's hand on them | sits still in the darkest place and is glad of it |
| Closed night (1.09 to 1.11) | five pools on a street, moon between them | the dark between two pools is short | runs from pool to pool for fun |
| Cut (1.12 to 2.04) | in his hand | his own lamp blinds him to everything outside its cone, and shows where he is | keeps to walls, switches off to see |
| Breakers (2.05 to 2.09) | something he earns, a district at a time | a lit place has edges; whoever stands in it is seen | plans: light the way, then leave the light |
| Under the ground (3.x) | one lamp per room, always beyond the danger | the way out leads past what the lamp shows | crosses, counts, waits for the bulb |
| Engine (3.08 to 4.x) | a third of everything, tired warm lamps, breathing | light is no longer on his side: cameras and Peeky use it too | chooses which half goes black, unplugs, unscrews |
| Home (4.21) | one warm lamp per room, going out behind him | warmth is the bait | hides where the lamp does not reach, listens for the click |
| Level P (4.24) | his own movement | standing still is darkness, and darkness is safe | moves in steps, reads the lamps he did not cause |
| Lap and dawn (5.01 to 5.07) | cold cones ahead, black behind, then grey from outside | the way out is the one that gets lighter | runs towards the grey |

**The light that notices you.** One motif, seven times, always with the same grammar: a lamp does something, a breath passes, and then he knows who it was for. Gary's torch passes the booth, stops, goes on (1.08). The toilet lamp is on a sensor, goes off while he sits still, comes back, and it was not he who moved (2.22). A bulb on a wedged timer: whoever stands under it stands nearer each time it comes on (3.01). Both hands are full and the only light is the moon in the glass floor, with somebody standing in it (3.06). A film gives light and takes it away, and he crosses the hall in the dark parts (4.06). On Level P his own lamp walks with him, and then a second one walks (4.24). At the end a lamp outside, on an empty lot, that goes out by itself when the shutter is up (5.07). Never use the motif for a false alarm.

## 2. Eight rules

1. **Point at it.** Every lamp in the file names its source: a prop, a fitting of the plan, a door, a window, a hole in the building, or a hand. `check.py` refuses a lamp that is further from its source than the thing is large.
2. **Pool, gap, pool.** Every hunting ground has one place lit that he wants to reach and one dark step before it. At night the floor of a street is about two thirds dark, a fifth pool.
3. **Light from behind or from the side.** No lamp stands on the side of the player when a figure is to be read. The torch is the one exception and it is the player's own decision: it shows the face and costs the hiding place.
4. **One hue and one accent.** Darkness has no colour: what no lamp reaches is close to black with a trace of cold, in every state and in every district, and nothing is washed in green or navy. Colour comes from lamps: tungsten and halogen are warm, tubes are dead white, moon and first light are pale grey. Red exists only while something records. Yellow belongs to Peeky, his spotlights and his window. Green is a way out and nothing else, and it tints two metres round its sign.
5. **Warm means home, and after closing it is a lie.** Only candles, table lamps, the salon and Mom's voice are warmer than 3000 K. Follow warmth and you reach him.
6. **Going out is worse than being out.** Lamps go with a sound first (relay, hand, timer) and in a direction. The direction is information: it says where he should not go.
7. **Never murky.** Default brightness: the way on is readable in every frame. Black (below 2 percent grey) stays under a third of the picture; the exceptions are named in chapter 11. No constant flicker. No two hard changes of the whole picture within 0.36 s.
8. **Exposure is not a tool to hide weak lighting.** Between two states of the same room exposure moves by less than a stop. Darkness comes from switches.

## 3. How the layers work

- **main**: the baked daytime of a room, all its fittings. Factor 1 only when all mains are on. At night it returns at 1 to 6 percent: the light the few burning pools throw back from floor and ceiling. It never makes a night room bright by itself.
- **emer**: the baked battery layer: green signs, the floor line on the way out, the candles of the chapel. The wall heads (twin lamps) are **not** in it any more; they burn only in the lap of chapter 5 and are realtime. Factor = `battery.sign`.
- **pools**: at night every burning ceiling lamp is a realtime lamp without shadow, chosen from the file by **gang**. Gang 0 is the night circuit, one lamp in six. Gangs 0 and 1 are the engine or a breaker at a third. All gangs are the mains, and then the bake does the work.
- **branches** name a few street lamps that belong to a breaker although the rest of the street does not.
- **story lamps**: chapter 9. They have shadows where the beat says so.
- **ambient**: the trilight term. It is the eye getting used to the dark, not a light, and it has no colour. Rooms below ground or behind a shop front get less (`ambient.kinds`).

| Circuit | Fed by | Returns | Branches |
|---|---|---|---|
| `main` | panel C (public space upstairs), engine (rest) | c3.08 | `street_a` comes with breaker A: halogen of the western street; `gallery_b` comes with breaker B: two pools by the arcade; `gallery_c` comes with breaker C: two pools before STARLITE; `coves` dead after closing until morning; `downlights` gangs 1 to 5 |
| `night` | night circuit, own breaker | - | `toilets_g` comes back with A; `toilets_f` comes back with B |
| `exit_battery` | battery in every sign and emergency lamp | - | - |
| `generator` | engine, B | c3.07 | - |
| `story` | fuse of the scene | - | - |
| `vending` | own supply | - | `upper` second machine by the rail, comes back with B |
| `shop_bellamys` | panel_bellamys (A) | c2.05 | - |
| `shop_toy_kingdom` | panel_bellamys (A) | c2.05 | - |
| `shop_volthouse` | engine | c3.08 | - |
| `shop_coffee` | panel_bellamys (A) | c2.05 | - |
| `shop_arcade` | panel_arcade (B) | c2.07 | - |
| `shop_playhouse` | panel_arcade (B) | c2.07 | - |
| `shop_cinema` | panel_cinema (C) | c2.09 | - |
| `shop_home` | panel_bellamys (A), switched by hand room by room | c2.05 | - |
| `shop_ew_salon` | an extension cord from the site supply | - | - |
| `shop_ew_portrait` | site supply | - | - |
| `shop_ew_pets` | site supply: pump and tank lamp | - | - |
| `shop_ew_travel` | dead | - | - |
| `window_timer` | timers in the shop windows, own battery clock, night circuit | c2.05 for Bellamy's | - |

**What a zone shows** (`resolve_rule` in the file, `resolve()` in `make.py`, `rig.of()` for reading): the level of its circuit gives gangs and main factor. The `ceiling` word of the zone overrides it: `circuit` as above, `hours` only with the mains, `dead` the site switch is off, `motion` only the bay that moves, `story`, `hand`, `none`, `shut` nothing unless a beat says so. A beat can take a ceiling over (`beats[].zones`).

## 4. States

| State | Name | When | Circuits | Battery | Sky | Reading |
|---|---|---|---|---|---|---|
| `day` | Open | c1.01 to c1.07 | main, night, vending; shops full: all eight | signs 1, heads 0 | moon 0, glass 2 #ffe6cc, sun 1 | Warm and busy. Coves carry the room, halogen gives the sparkle, the sun gives one hard edge |
| `day_sunset` | Last hour | c1.07 | main, night, vending; shops full: all eight | signs 1, heads 0 | moon 0, glass 0.45 #ffb98a, sun 1.15 | The sun has come down to the doors and reaches the glass floor; the lamps have not changed, so they look tired |
| `closed_night` | Closed night | c1.08 to c1.11 | night, vending, window_timer | signs 1, heads 0 | moon 1, glass 0.35 #a7b0be, sun 0 | One fitting in six. Pools with fifteen metres of nothing between them, each of them twice: once on the floor, once in it |
| `cut` | Power cut | c1.12 to c2.04 | vending | signs 0.55, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | Moon through the roof, green signs, one machine on its own supply. The lamp heads on the walls stay dark: their batteries have been flat since spring |
| `circuit_a` | Circuit A | c2.05 to c2.06, c2.22 | vending, night/toilets_g, main/street_a; shops at 0.33: bellamys, toy_kingdom, coffee, home | signs 0.5, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | A third of the western ground floor, the toilets, the torch cradle. Everything else is as black as before, and looks blacker |
| `circuit_ab` | Circuits A and B | c2.07 to c2.08 | vending, night/toilets_g, night/toilets_f, main/street_a, main/gallery_b, vending/upper; shops at 0.33: bellamys, toy_kingdom, coffee, home, arcade, playhouse | signs 0.45, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | Two lit pieces of a dark mall, one warm and one in colours |
| `circuit_abc` | Circuits A, B and C | c2.09 | vending, night/toilets_g, night/toilets_f, main/street_a, main/gallery_b, main/gallery_c, vending/upper; shops at 0.33: bellamys, toy_kingdom, coffee, home, arcade, playhouse, cinema | signs 0.4, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | The STARLITE letters are back, one tube of them |
| `music` | Three minutes on the battery | c2.10, first part | night, vending, night/toilets_g, night/toilets_f, window_timer, vending/upper; shops at 0.33: bellamys, toy_kingdom, coffee, home, arcade, playhouse, cinema | signs 0.4, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | A mall that wants to open. Lamps a little too yellow, sinking two percent every ten seconds |
| `below` | Under the ground, no engine | c3.01 to c3.07 | vending | signs 0.35, heads 0 | moon 0.8, glass 0.25 #a7b0be, sun 0 | No window. The sign over the next door, one lamp of the story, and what he carries |
| `generator` | Generator | c3.08 to c4.04, c4.21, c4.23 to c4.25 | main 0.33, night, generator, vending, vending/upper; shops at 0.33: all eight; shops full: ew_salon, ew_portrait, ew_pets | signs 0.6, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | A third of the fittings, a little yellow on the low voltage, breathing with the engine: three slow percent, never a flicker |
| `sections` | Two sections of four | c4.05, c4.06 | main 0.33, night, generator, vending, vending/upper; shops at 0.33: all eight | signs 0.6, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | WEST, EAST, UPPER, BELOW: a section that is off falls back to the moon and its signs. The player chooses which half goes black |
| `generator_a` | Generator with circuit A | c4.07 | main 0.33, night, generator, vending, window_timer; shops at 0.4: bellamys; shops at 0.33: toy_kingdom, volthouse, coffee, arcade, playhouse, cinema, home | signs 0.6, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | The window is the brightest thing in the building, and he stands in it |
| `false_morning` | The false morning | c4.08 | main, night, vending; shops full: all eight | signs 0.4, heads 0 | moon 0, glass 1.2 #ffcf9f, sun 1.2 | Too warm and too even: the only scene of the game with light from nowhere. That is how one can tell |
| `cut_late` | After the credits | c4.08 end, c4.22 | vending | signs 0.3, heads 0 | moon 0.6, glass 0.22 #a7b0be, sun 0 | One screen, then one standby lamp and his torch |
| `last_round` | The last round | c5.21 | main 0.33, night, generator, vending | signs 0.8, heads 0 | moon 0.35, glass 0.55 #a3acb9, sun 0 | Every shop is dark. The street is lit for nobody. In the glass roof the black has turned to slate |
| `chase` | The lap | c5.01, c5.02 | vending | signs 0.8, heads 1 | moon 0.2, glass 0.65 #a3afc0, sun 0 | The wall lamps have had three hours of engine: cold white cones along the escape way. Behind him they die, one after the other |
| `dawn` | First blue | c5.03 to c5.07 | vending | signs 0.5, heads 0.5 | moon 0, glass 2.2 #b9c6d8, sun 0 | A grey morning without a lamp. The green signs look like left-over night |
| `studio_1996` | 14 June 1996 | c0.01, the tapes, c5.05, c5.06 | story | signs 0, heads 0 | moon 0, glass 0 #000000, sun 0 | Full stage. Faces lit, seats dark, black behind |
| `studio_spot` | One spot | c3.09, c3.10, c5.06 | story 0.02 | signs 0.35, heads 0 | moon 0, glass 0 #000000, sun 0 | What is left when the rows have gone out |
| `bedroom` | His room | c0.02, c0.03, c4.08, the endings | story | signs 0, heads 0 | moon 0.25, glass 0.2 #a7b0be, sun 0 | Desk lamp warm, monitor cold, one warm line under the door |
| `roof_night` | Roof before dawn | c4.09, c4.10 |  | signs 0, heads 0 | moon 0.5, glass 2 #596069, sun 0 | Sky. Behind the parapet it is not quite black any more; the glass roof glows from below |
| `midnight` | Midnight at the doors | end.3 | vending | signs 0.55, heads 0 | moon 0.8, glass 0.28 #a7b0be, sun 0 | The cut, a week later, with clearer air: from inside one looks out over the lot as far as the four windows |

**The sky** (`sky.dome` and `sky.later` of a state, `World/Heaven.cs`, `OneWatching/Sky`). A half sphere that gives no light: top, edge, glow of the town, side of the morning, cloud, lamp of the mast. It is drawn behind everything and only where the eye is out of doors or looks through the front doors or the glass roof; through any other gap it is black. What stands still under it (wet paving, puddles) mirrors the same colours. `later` is where it goes while a scene runs: a scene says so with the lamp name `sky`, 0 to 1. Only `roof_night` and `dawn` have one: the roof goes from the glow of a town to the first grey, *Morning* from grey to the first yellow. The state without a dome takes one that fits its preset.

### Exact values for the picture

Tone mapping is AgX in all states, graded in high range (48 cube): the low range table turns dark rooms into coloured patches. What is almost black loses its colour in the picture, as it does for the eye, bloom threshold 1.1 and scatter 0.62, vignette smoothness 0.4 and colour #030304, grain Medium1 with response 0.8, no chromatic aberration outside a camera view. "Preset now" is the `LightPreset` the engine has today; a state is a finer step of it.

| State | Preset now | Post exposure | Contrast | Saturation | Temp / tint | Filter | Split: shadows, highlights, balance | Bloom | Vignette | Grain | Fog (exp2) | Ambient sky, ground, level |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `day` | Open | 0.5 | 18 | 4 | -18 / 2 | #ffffff | #7a8085 #85807a 0 | 0.1 | 0.16 | 0.08 | #9d968a 0.0035 | #6b6256 #3e372f x1 |
| `day_sunset` | Open | 0.35 | 18 | 4 | 0 / 2 | #ffffff | #74808c #8a8074 0 | 0.14 | 0.18 | 0.08 | #8a6f5c 0.0045 | #5e5044 #3a2f28 x0.9 |
| `closed_night` | ClosedNight | 1.45 | 16 | 0 | -1 / 0 | #ffffff | #7c7f85 #86807a -10 | 0.16 | 0.22 | 0.14 | #050506 0.01 | #0d0e10 #070707 x2.2 |
| `cut` | Blackout | 1.6 | 16 | -8 | -1 / 0 | #ffffff | #7c7f84 #83807d -10 | 0.12 | 0.26 | 0.2 | #030304 0.016 | #0b0c0e #060606 x5 |
| `circuit_a` | Blackout | 1.4 | 16 | -5 | -1 / 0 | #ffffff | #7c7f84 #86807a -10 | 0.14 | 0.25 | 0.18 | #030304 0.014 | #0b0c0e #060606 x4.6 |
| `circuit_ab` | Blackout | 1.5 | 16 | -4 | -1 / 0 | #ffffff | #7c7f84 #86807a -10 | 0.15 | 0.25 | 0.18 | #030304 0.013 | #0b0c0e #060606 x7.5 |
| `circuit_abc` | Blackout | 1.5 | 16 | -4 | -1 / 0 | #ffffff | #7c7f84 #86807a -10 | 0.15 | 0.25 | 0.18 | #030304 0.012 | #0b0c0e #060606 x5 |
| `music` | ClosedNight | 1.35 | 16 | 2 | 0 / 0 | #ffffff | #7c7f85 #89817a -8 | 0.2 | 0.22 | 0.16 | #060606 0.011 | #0e0f11 #070707 x2 |
| `below` | Blackout | 1.65 | 14 | -8 | -1 / 0 | #ffffff | #7e8082 #84807c -10 | 0.13 | 0.27 | 0.22 | #030303 0.02 | #0a0b0c #060606 x6.5 |
| `generator` | Generator | 1.3 | 16 | -8 | 0 / 0 | #ffffff | #7e7f80 #86817b -8 | 0.14 | 0.24 | 0.18 | #070706 0.01 | #0e0d0c #070706 x2.4 |
| `sections` | Generator | 1.4 | 16 | -8 | 0 / 0 | #ffffff | #7d7f82 #85817c -8 | 0.14 | 0.25 | 0.18 | #070707 0.012 | #0d0d0d #070707 x2 |
| `generator_a` | Generator | 1.25 | 16 | -6 | 0 / 0 | #ffffff | #7d7f82 #87817b -8 | 0.18 | 0.24 | 0.16 | #080808 0.01 | #0e0d0c #070706 x2 |
| `false_morning` | FakeMorning | 0.3 | -8 | 8 | 18 / 0 | #fffaf2 | #8a8078 #908270 0 | 0.3 | 0.08 | 0.04 | #8c6a4a 0.01 | #8a6a4c #6a5340 x2 |
| `cut_late` | Blackout | 1.65 | 14 | -12 | -1 / 0 | #ffffff | #7d7f82 #82807e -10 | 0.1 | 0.27 | 0.2 | #030303 0.015 | #0a0b0c #060606 x3.5 |
| `last_round` | Generator | 1.35 | 14 | -8 | -1 / 0 | #ffffff | #7d7f83 #84817d -8 | 0.12 | 0.22 | 0.14 | #090909 0.009 | #101113 #080808 x2 |
| `chase` | Blackout | 1.35 | 16 | -10 | -1 / 0 | #ffffff | #7c7f84 #82817f -10 | 0.14 | 0.24 | 0.16 | #070708 0.012 | #0e0f11 #070707 x2.6 |
| `dawn` | Blackout | 0.7 | 12 | -4 | -1 / 0 | #ffffff | #7c8086 #838281 -5 | 0.14 | 0.18 | 0.1 | #1a1e22 0.008 | #1c2024 #101215 x2 |
| `studio_1996` | Flashback1996 | 0.8 | 14 | 4 | 4 / 2 | #fffaf2 | #887e78 #8c826e 0 | 0.26 | 0.28 | 0.3 | #2c1d10 0.012 | #3a2716 #1c120b x2 |
| `studio_spot` | Flashback1996 | 0.95 | 14 | -2 | 6 / 2 | #ffffff | #7e7f84 #8a8272 -6 | 0.2 | 0.3 | 0.24 | #120c08 0.015 | #14100d #0a0706 x2 |
| `bedroom` | Open | 0.5 | 14 | 2 | 0 / 0 | #ffffff | #7c7f84 #8a8172 -5 | 0.14 | 0.22 | 0.1 | #060506 0.002 | #100f10 #0c0b0d x2 |
| `roof_night` | Generator | 1.2 | 12 | -6 | -1 / 0 | #ffffff | #7c7f85 #828282 -8 | 0.12 | 0.2 | 0.12 | #0b0d0f 0.006 | #15171b #0a0b0c x1 |
| `midnight` | Blackout | 1.6 | 16 | -8 | -1 / 0 | #ffffff | #7c7f84 #83807d -10 | 0.12 | 0.26 | 0.2 | #050506 0.006 | #0b0c0e #060606 x5 |

Fog in service rooms is multiplied by 1.4. Walking into a room of another kind adds an exposure step, sliding over 1.2 s: home -0.10, service +0.05, store +0.15, hall +0.20, chapel +0.10, wing +0.10, park +0.10, attic +0.20. A beat may add `ev`. Night is exposed about one stop brighter than first planned, and contrast is 14 to 16: the exposure lifts what is lit, the contrast keeps the rest dark. With less exposure the brightest spot stays a dull grey and a small screen shows only mud. Contrast without the exposure crushes the lower third to nothing.

## 5. Budget

| Item | Value |
|---|---|
| path | Forward+ |
| realtime visible | 24 |
| realtime shadow | 4 |
| realtime low | 10 |
| shadow low | 1 |
| layers | 2 |
| shadow atlas | 2048 |
| shadow atlas low | 1024 |
| additional shadow px | {"key": 1024, "other": 512} |
| flash gap | 0.36 |
| probes | adaptive probe volume, 1 m on the street, 2 m in stores; two sets, main and emer, mixed with the factors of the zone |

The fullest beat has 20 lamps in c1.09, counted with ceiling pools and battery heads. Order when lamps must be dropped: pools beyond 20 m, heads beyond 16 m, vending and shop accents out of view. The key lamp of the beat and the torch are never dropped. On Low: 10 realtime lamps, one shadow (the key, or the torch when it is on), pools beyond 9 m only as glowing lenses.

Shadow resolution: key 1024, others 512. Moon and sky lamps update their shadow map only when a door or a character in the cone moves.

## 6. Districts

**1. Ground street** · key #ffd29f, shadow #121315, contrast 0.75
- Day: honey: coves, halogen pools, one shaft of real evening sun through the front doors. Night: black without a colour. Five warm halogen pools stand far apart on the waxed terrazzo, a pale square of moon lies under the glass roof. Dead: the glass floor is the only pale thing. One drinks machine at the far end.
- Accent: the drinks machine. Rule: five pools, never six. Between two pools there is always one dark step.

**2. Ground shops** · key #ffd9ab, shadow #121214, contrast 0.8
- Day: each shop its own white: fashion warm, toys buttery with colour, screens cold. Night: shop dark, window lit: figures are shapes against the street. Dead: what stands in front of the window is black, what stands inside is guessed.
- Accent: one window or one shelf. Rule: light comes from behind or beside a figure, never from the player's side.

**3. Back of house, upper floors** · key #f0fbe4, shadow #121212, contrast 0.6
- Day: flat tube light, dead white; nothing here was made to be looked at. Night: one tube in six, a button at each end that buys 40 seconds. Dead: the button clicks and nothing happens.
- Accent: the green sign at the far door. Rule: the lit button is always visible from the door. Pools touch, corners do not.

**4. Upper street** · key #ffd29f, shadow #131416, contrast 0.75
- Day: brighter and whiter than below: closer to the glass roof. Night: moon on the rail, warm sign of the cinema, colour from the arcade windows. Dead: the rail is a pale line round a black hole.
- Accent: STARLITE, the arcade glass. Rule: from the rail the player reads the state of the whole mall like a map.

**5. Bellamy's Home** · key #ffc584, shadow #120f10, contrast 0.85
- Day: catalogue light: soft rails over twenty small rooms. Night: twenty warm lamps under a black ceiling. Home, as a product. Dead: the ceiling comes down.
- Accent: the cold light of one television without a programme. Rule: one lamp per room, below eye level, on the far side of the bed. Walls end at 2.6 m, so his shadow crosses into the next room.

**6. Service level** · key #ffcf97, shadow #0d0e10, contrast 0.9
- Day: enamel domes, warm and dirty, tubes in the corridors. Night: the same, one in six. Dead: no moon, no window, no sign further than ten metres. Light is something the player makes.
- Accent: the one lamp that still works. Rule: rooms are lit by one lamp each, and the lamp hangs beyond the danger.

**7. Studio 1996** · key #ffcc92, shadow #1c0f0a, contrast 0.95
- Day: never seen by day. Night: dust and a green sign. Dead: stage lamps can only come from the story.
- Accent: one hard spot. Rule: light comes from above and in front, as on television. Whoever stands in it cannot see the seats.

**8. Chapel** · key #ff9a3c, shadow #101012, contrast 0.7
- Day: a hint of day through the glass floor. Night: moon from above, flames below. Dead: unchanged. It never had a circuit.
- Accent: the candle of number N. Rule: the only warm light under the ground, and the only place without a dark corner that hides something.

**9. East Wing** · key #ffcd94, shadow #141518, contrast 0.8
- Day: dust sheets under a grey skylight; seen through a gap in the site door. Night: the wing's own skylight gives a colder, older grey; paper on the windows glows from inside. Dead: one lamp in the salon, tidy as a dressing table.
- Accent: the fish tank. Rule: papered windows are lanterns: the light is behind them and somebody crosses it.

**10. Level P** · key #eef7ea, shadow #0c0c0c, contrast 0.95
- Day: shut since 2003. Night: black. A lamp comes on over whoever moves and forgets whoever stands. Dead: no light until something moves.
- Accent: the lit booth window, the drinks machine in the lobby. Rule: one bay lit at a time; a second one means somebody else.

**11. Above and roof** · key #ffd29f, shadow #101113, contrast 0.8
- Day: not visited. Night: light rises through every gap in the ceiling: his view of the whole mall. Dead: only what comes up from below.
- Accent: the open sky. Rule: all light comes from below until the hatch; after the hatch all of it comes from the sky.

**0. Sets** · key #ffc584, shadow #121112, contrast 0.8
- Day: Danny's room, a flat at night. Night: one desk lamp, one monitor, one warm line under the door. Dead: -.
- Accent: the line under the door. Rule: the warm side is always the side of the door.
## 7. Fittings

Intensity is `Light.intensity` in URP: a white matt surface facing the lamp shows intensity / distance squared. Colour is seen by a camera balanced at 4300 K. "Lens" is the emission of the glowing part. `use` baked means only the lightmap has it; both means baked by day and a pool at night.

| Fitting | What | Where | Colour | Form | Intensity | Range m | Angle / inner | Lens | Strike | Use | Shadow |
|---|---|---|---|---|---|---|---|---|---|---|---|
| `cove` | cold-cathode line hidden on a ledge, lights the ceiling | concourse, entrance, Bellamy's ceiling ring, foyer, food court | 2850 K | line | 2 | 6 | - | 2.2 | slow | baked | no |
| `downlight` | halogen can in the soffit, 150 mm | concourse, entrance, toilets, food court, fitting rooms | 3000 K | spot | 80 | 7 | 64 / 44 | 13 | tungsten | both | yes |
| `letter_wash` | strip behind the shop fascia | over every shop front | 3000 K | line | 0.36 | 4 | 95 / 60 | 0 | tube | baked | no |
| `troffer` | recessed 60 x 60 with opal | shops, offices, staff rooms | 3700 K | spot | 7 | 8 | 150 / 80 | 4.5 | tube | both | no |
| `panel` | 60 x 60 LED panel, the 2009 refit | offices, first aid, lobby of Level P | 4000 K | spot | 6.5 | 8 | 150 / 80 | 4.5 | tube | both | no |
| `batten` | vapour-tight tube in a grey tray | rear corridors, stores, plant | 4000 K | spot | 6 | 8 | 160 / 90 | 6 | tube | both | no |
| `bulkhead` | oval wall lamp behind a wire guard | stairs | 4000 K | point | 2.6 | 7 | - | 5 | tube | both | no |
| `toy_light` | a toy on its last batteries | one shelf of the toy shop | #ffe3c0 | point | 1.1 | 6 | - | 8 | slow | realtime | no |
| `panel_lamp` | the lamp over a switch panel, a caged bulb | panels | 2700 K | spot | 15 | 6 | 118 / 70 | 10 | tungsten | realtime | yes |
| `dome` | enamelled dome on a pipe | stores, engine, boilers, dock | 2850 K | spot | 34 | 9 | 96 / 60 | 12 | tungsten | both | yes |
| `bay` | twin tube on a tray, one relay per bay group | Level P | 4000 K | spot | 12 | 10 | 138 / 70 | 6 | relay | both | yes |
| `track` | small spot on a rail | fashion, toys, coffee, Home | 3000 K | spot | 34 | 7 | 42 / 26 | 12 | led | both | yes |
| `window_spot` | spot on the inside rail of a shop window, on its own timer; stands behind the figures and throws their shapes on the glass | shop windows | 3200 K | spot | 28 | 8 | 56 / 26 | 12 | led | both | yes |
| `globe` | opal globe | chandelier in Bellamy's, playhouse | 2750 K | point | 2.2 | 6 | - | 4 | tungsten | both | no |
| `pendant` | old smoked-glass pendant | East Wing | 2700 K | point | 3.6 | 7.5 | - | 4 | tungsten | both | no |
| `mirror_light` | strip over the mirror | toilets, fitting rooms, salon | 4000 K | spot | 2.4 | 4.5 | 130 / 80 | 3.5 | tube | both | no |
| `cage_lamp` | bulb in a cage on a cable | over the ceilings | 2700 K | point | 2.2 | 6.5 | - | 9 | hand | both | no |
| `set_lamp` | table lamp of a show room | Bellamy's Home, salon, bedroom | 2700 K | point | 1.5 | 5.5 | - | 3.2 | hand | realtime | yes |
| `pull_cord` | dome with a pull cord | mannequin store | 2700 K | spot | 15 | 9 | 104 / 50 | 12 | hand | realtime | yes |
| `bare_bulb` | one bulb on a wedged stair timer | service corridor west | 2700 K | point | 5.5 | 9 | - | 14 | tungsten | realtime | yes |
| `work_lamp` | halogen flood on a stand | engine room, site in the East Wing | 3200 K | spot | 26 | 13 | 110 / 55 | 16 | tungsten | realtime | yes |
| `stage` | fresnel on the pipe | studio | 2900 K | spot | 34 | 14 | 46 / 24 | 16 | tungsten | both | yes |
| `follow_spot` | follow spot | studio | 3300 K | spot | 60 | 16 | 17 / 14 | 20 | tungsten | realtime | yes |
| `candle` | one flame | chapel, court table | 1900 K | point | 0.42 | 4.8 | - | 10 | hand | realtime | no |
| `candle_group` | a rack or cluster of flames, one lamp for all of them | chapel | 1950 K | point | 1.5 | 7 | - | 10 | hand | realtime | yes |
| `exit_sign` | green running man on a battery | every way out | #35ff86 | point | 0.13 | 3.2 | - | 1.5 | none | baked | no |
| `exit_strip` | escape line at the foot of the wall, on the same battery | concourse, rear corridors | 5400 K | line | 0 | 0 | - | 0.02 | none | glow | no |
| `twin_head` | battery lamp with two heads; flat all evening, charged again by the engine | walls of public rooms | 5600 K | spot | 5.5 | 9 | 96 / 46 | 8 | led | realtime | no |
| `vending` | the lit front of a drinks machine | street, gallery, Level P lobby | 5600 K | spot | 6 | 6.5 | 150 / 70 | 2.2 | tube | realtime | no |
| `cabinet` | an arcade screen and its marquee | arcade | #7fd8ff | spot | 8.5 | 6.5 | 140 / 70 | 2.6 | relay | realtime | no |
| `crt` | a tube television | VoltHouse, carts, stores | 8000 K | spot | 1.8 | 5.5 | 140 / 60 | 2.2 | crt | realtime | no |
| `tv_wall` | twelve screens at once | VoltHouse | 7500 K | spot | 9 | 11 | 150 / 80 | 1.7 | crt | realtime | yes |
| `monitor` | security monitors, a desk monitor | security, bedroom | 7000 K | spot | 1.7 | 5 | 140 / 70 | 1.8 | crt | realtime | no |
| `projector` | film beam | cinema | 5600 K | spot | 90 | 24 | 17 / 15 | 18 | relay | realtime | yes |
| `screen_bounce` | the lit screen giving light back to the seats | cinema | 5600 K | spot | 5 | 17 | 160 / 90 | 0.9 | none | realtime | no |
| `lightbox` | poster, letters, tubes of a sign | STARLITE, NOW SHOWING | #ffd9a4 | point | 1.1 | 5 | - | 2.4 | tube | both | no |
| `night_light` | a plug-in night-light | playhouse | 3000 K | point | 0.8 | 5 | - | 2 | none | realtime | no |
| `tank` | aquarium tube | pet shop | #a8e6ff | spot | 2 | 5 | 150 / 80 | 1.6 | tube | realtime | no |
| `standby` | a standby lamp. Amber, never red: red is recording | VoltHouse | #ffb43c | point | 0.03 | 1.2 | - | 2.5 | none | glow | no |
| `rec_led` | the only red in the game | cameras that record | #ff2314 | point | 0.05 | 1.4 | - | 5 | none | glow | no |
| `phone_torch` | the flash of his phone | hand of the player | 6000 K | spot | 6 | 9 | 74 / 30 | 0 | led | realtime | yes |
| `torch` | Walt's rubber torch | hand of the player | 4600 K | spot | 17 | 16 | 52 / 18 | 0 | hand | realtime | yes |
| `phone_screen` | his phone, face up | hand of the player | 7000 K | point | 0.22 | 1.7 | - | 1.2 | none | realtime | no |
| `flashlight` | long guard or police torch | Gary, two officers | 3600 K | spot | 95 | 28 | 24 / 11 | 18 | hand | realtime | yes |
| `hand_lamp` | a hand lamp somebody carries | hoist, Level P | 3000 K | point | 1.6 | 6 | - | 8 | hand | realtime | no |
| `headlight` | a pair of car lamps | Level P, the lot | 3300 K | spot | 70 | 26 | 52 / 24 | 20 | tungsten | realtime | yes |
| `door_gap` | the lit gap of a door | bedroom, main doors | 2700 K | spot | 1.8 | 4 | 160 / 90 | 4 | none | realtime | no |
| `ring_light` | ring light on a stand | VoltHouse, one ending | 5000 K | spot | 10 | 5 | 120 / 70 | 9 | led | realtime | no |
| `salon_lamp` | the only tidy lamp of the wing | salon table | 2800 K | point | 3.2 | 7 | - | 6 | hand | realtime | yes |
| `street_lamp` | a lamp on the empty lot | outside the main doors | 2500 K | spot | 60 | 18 | 120 / 60 | 10 | none | realtime | no |
| `moon` | the moon through the glass roof | atrium, glass floor, chapel | #d6dbe3 | spot | 400 | 34 | 62 / 44 | 0 | none | both | yes |
| `sky_glass` | open sky through glass: dawn, or a grey first hint | atrium, dock gap, main doors | #b9c6d8 | spot | 60 | 30 | 120 / 70 | 0 | none | realtime | yes |
| `sun` | low evening sun through the glass front | entrance | 2500 K | spot | 30000 | 60 | 34 / 28 | 0 | none | both | yes |

How a lamp starts and dies:

- `tube`: two short glows and it stays: 0.00 off, 0.12 at 40%, 0.50 at 20%, 0.90 full. Never more than two before it stays
- `tungsten`: up in 0.18 s, down in 0.45 s and redder while it dies
- `led`: 0.08 s, no colour shift
- `relay`: 0.05 s after an audible relay
- `crt`: a line, then the picture: 0.7 s
- `hand`: one click, 0.05 s
- `slow`: rises for 1.6 s
- `none`: always on

## 8. Hiding places

A hiding place must be read by its light in one second, before the prompt appears. Lamps never explain a place, they make its opening visible.

| Quality | Places | What the light says |
|---|---|---|
| good | 45 | dark mouth beside a lit floor: seen at once, and nothing of the inside |
| poor | 36 | in the light or cut out against it |
| cover | 49 | only a thing to stand behind: lit from the side he comes from, his shadow sticks out on the other |

- **Good**: the opening is the darkest shape next to a lit floor. The inside shows nothing. From inside he sees out into light, so the hunter is a silhouette and he is not.
- **Poor**: the lamp is on the same side as he comes from, or the shape in front of it is cut out. Under a bed the lamp reaches a third of the way in. A sheet against a skylight shows the body.
- When he hides, exposure rises by 0.35 in 1.5 s (his eyes adapt) and vignette goes to 0.32. The face in the sway prompt gets the light of the slit, nothing else.
- His torch off is part of hiding. If he forgets it, the slit glows from inside: visible from both sides, and Peeky turns to it.
- `check.py` compares the light on the body with the light on the floor before the place, for every hunt with two or more places. No good place may be brighter inside than the poor one beside it.

## 9. Beats

Order in each block: what is cut out against light, where the eye goes, where he walks, how the hiding places look, what changes.

### Prologue

**c0.01** · state `studio_1996` · key `st_front_l` · 7 lamps, shadows from `st_front_l`, `st_top`
- Silhouette: the seats: rows of heads against a slightly lighter back wall, faces not readable. Eye: own two hands, bright, then the red dot in the glass.
- Walk: nowhere: standing still is the task. Hiding: none.
- Changes: 0:00 full stage. 0:35 the rows go out from the back of the seats towards the window, one every 0.7 s: st_house, applause, side lamps, st_top; st_window stays alone. 0:48 a red dot in the glass, then a hard cut to black.
- Also burning: `st_front_r`, `st_top`, `st_side_l`, `st_side_r`, `st_house`, `applause`.

**c0.02** · state `bedroom` · key `desk_lamp` · 3 lamps, shadows from `desk_lamp`
- Silhouette: Danny between lamp and monitor: warm cheek, cold cheek. Eye: the monitor, then the warm line under the door.
- Walk: nowhere, a desk. Hiding: the closet slats are lit from outside, the inside is black.
- Changes: the desk lamp clicks when touched. The line under the door dims while Mom stands before it.
- Also burning: `desk_monitor`, `door_line`.

**c0.03** · state `bedroom` · key `desk_lamp` · 3 lamps, shadows from `desk_lamp`
- Silhouette: the backpack on the bed against the monitor light. Eye: three things to pack, each one touches lamp light.
- Walk: desk to bed, 2 m. Hiding: none.
- Changes: after 90 s the line under the door goes out, 4 s later it is back: she looked in on dinner.
- Also burning: `desk_monitor`, `door_line`.


### Chapter 1

**c1.01** · state `day` · key `sun_doors` · 3 lamps, shadows from `sun_doors`
- Silhouette: Peeky's statue against the bright front doors. Eye: from the sun on the floor along its edge to the glass floor.
- Walk: with the sun in his back, towards the atrium. Hiding: none.
- Changes: nothing. The one still picture of the day.
- Also burning: `moon_roof`, `vend_g`.

**c1.02** · state `day` · key `moon_roof` · 3 lamps, shadows from `moon_roof`
- Silhouette: the mascot stands under the gallery edge: skylight on one side only, the other side of the head stays brown. Eye: the one lit eye.
- Walk: three steps into the hug. Hiding: none.
- Changes: when he turns for the photo the lit side changes with him, half a beat late.
- Also burning: `vend_g`, `sun_doors`.

**c1.21** · state `day` · key `win_bell_r` · 3 lamps, shadows from `win_bell_r`
- Silhouette: coats on the round racks; between them the shoes of a child. Eye: the ring of globes, then the rack beneath it.
- Walk: around two racks. Hiding: taught here: inside the rack it is dark and one sees out into light. Curtain 1 lies away from the mirror lamp.
- Changes: the boy inside a rack pulls the coats shut and his face goes dark.
- Also burning: `win_bell_l`, `fit_ring`.

**c1.03-06** · state `day` · key `moon_roof` · 7 lamps, shadows from `moon_roof`
- Silhouette: the crowd against the tray counter; a contestant mannequin with the window in its back. Eye: the burger under the brightest pendant; later the drop of light in the glass floor.
- Walk: food court, arcade, playhouse, down to the glass. Hiding: none.
- Changes: c1.06: he leans over the glass, his own shadow covers the pane, and under it burns one candle.
- Also burning: `cab_a`, `cab_c`, `cab_f`, `play_night`, `vend_f`, `sun_doors`.

**c1.07** · state `day_sunset` · key `sun_doors` · 2 lamps, shadows from `sun_doors`
- Silhouette: Danny with the phone, black against an orange door. Eye: the doors, which simply work.
- Walk: to the glass and back in. Hiding: none yet; the photo booth curtain takes the last sun.
- Changes: the sun leaves the floor during the call: level 1 to 0.15 in 70 s, from the glass floor back to the sill.
- Also burning: `vend_g`.

**c1.07b** · state `bedroom` · key `desk_lamp` · 3 lamps, shadows from `desk_lamp`
- Silhouette: Danny in the door of his own room. Eye: the warm line, behind which somebody lays the table.
- Walk: door to desk, 2 m. Hiding: none.
- Changes: nothing: this is how it would have been.
- Also burning: `desk_monitor`, `door_line`.

**c1.08** · state `day_sunset` · key `gary_torch` · 5 lamps, shadows from `gary_torch`, `moon_roof`
- Silhouette: Gary behind his own light: a cap, a belt of keys. Eye: the bright slit between curtain and frame.
- Walk: nowhere: he sits in the booth. Hiding: the booth reads safe because its inside is the darkest thing in the street. Behind the coffee sofa the torch passes right over him.
- Changes: sequence closing: shops, coves, halogen, in that order and by district. The torch lays the shadow of the curtain rings on his face, stops, goes on.
- Also burning: `vend_g`, `win_bell_l`, `win_bell_r`, `moon_roof`.

**c1.09** · state `closed_night` · key `moon_roof` · 20 lamps, shadows from `moon_roof`, `win_bell_r`
- Silhouette: Danny small on the glass floor in a tall column of moonlight. Eye: up, into the glass roof.
- Walk: from pool to pool, up the stopped stairs. Hiding: ball pit and slide are toys: open, soft, lit by a night-light.
- Changes: none. It is allowed to be beautiful.
- Also burning: `vend_g`, `vend_f`, `win_bell_l`, `win_bell_r`, `win_toys`, `play_night`, `starlite`, `booth_sign`.

**c1.10** · state `closed_night` · key `moon_roof` · 17 lamps, shadows from `moon_roof`
- Silhouette: the scooter against each pool. Eye: the next pool along the gallery.
- Walk: the lap: east, south, food court, back. Pools about 9 m apart, a beat of dark between. Hiding: none.
- Changes: the pools flash over him at running speed; never faster than two in a second.
- Also burning: `vend_f`, `starlite`, `win_play`, `cab_a`.

**c1.11** · state `closed_night` · key `win_bell_l` · 12 lamps, shadows from `win_bell_l`, `win_bell_r`
- Silhouette: seven figures, lit from behind, edges bright, faces nearly black. Eye: the figure whose edge is a little too bright: it stands closer to the glass.
- Walk: along the windows towards the camera. Hiding: the rack stands in window light and shows him; the booth across the street does not.
- Changes: the timer clicks at 23:30 and window l is off. When it is on again, two seconds later, they look into the lens.
- Also burning: `win_bell_r`, `win_toys`, `moon_roof`, `vend_g`.

**c1.12** · state `closed_night` · key `moon_roof` · 16 lamps, shadows from `moon_roof`
- Silhouette: the galleries, black, stepping closer. Eye: the last pool: his own.
- Walk: he does not. Hiding: none in time.
- Changes: sequence blackout: from the far ends towards him, 4 m a step, 0.7 s apart, each with its relay. The last lamp is above him. Then moon.
- Also burning: `vend_g`, `win_bell_l`, `win_bell_r`, `starlite`.


### Chapter 2

**c2.01** · state `cut` · key `moon_roof` · 4 lamps, shadows from `moon_roof`, `phone_torch`
- Silhouette: the statue on its plinth, the only tall thing with moon on it. Eye: his own hands; then the green sign over the front doors.
- Walk: first steps to the edge of the moon. Hiding: info desk and cart are black blocks; they are shown, nobody comes.
- Changes: at 0:20 the phone lamp comes on. Everything outside its cone gets darker, and one notices.
- Also burning: `vend_g`, `phone_screen`, `phone_torch`.

**c2.21** · state `cut` · key `vend_g` · 3 lamps, shadows from `phone_torch`, `moon_roof`
- Silhouette: chair legs on tables, combed by the light of the machine. Eye: the machine at the far end of the street: 28 m, the only colour.
- Walk: towards it, then left into the coffee corner. Hiding: behind the sofa one is seen from the street, from the booth one sees the street.
- Changes: the machine changes its tone when its compressor starts. Nothing else moves.
- Also burning: `moon_roof`, `phone_torch`.

**c2.02** · state `cut` · key `exit_glow` · 3 lamps, shadows from `phone_torch`
- Silhouette: the push bar across a green field. Eye: the running man above the door.
- Walk: 20 m of corridor, sign to sign. Hiding: none near, and nobody hunts: the corridor is honest.
- Changes: when the bar does not give, the green stays exactly as it was. That is the cruelty of it.
- Also burning: `exit_glow_c`, `phone_torch`.

**c2.03** · state `cut` · key `exit_glow_c` · 3 lamps, shadows from none
- Silhouette: his own knees. Eye: the phone screen on the floor.
- Walk: nowhere. Hiding: not needed.
- Changes: torch off to save the battery: the screen is all there is, and it times out once.
- Also burning: `exit_glow`, `phone_screen`.

**c2.04** · state `cut` · key `toy_shelf` · 5 lamps, shadows from `toy_shelf`, `torch`
- Silhouette: one figure with its face to the wall, rim lit by the same spot. Eye: the shelf: one doll, 14 empty places, a hard small pool.
- Walk: from the grille through the dark aisle to the shelf, 9 m. Hiding: train table: the spot reaches under it. The toy tent stands in the dark half.
- Changes: when he takes the doll the shelf is empty, and the light stays on the place where it was.
- Also burning: `toy_glow`, `moon_roof`, `vend_g`, `torch`.

**c2.05** · state `circuit_a` · key `win_bell_r` · 14 lamps, shadows from `win_bell_r`, `torch`
- Silhouette: a pale hand on a hanger; then a crouching figure against the shop window. Eye: before: panel lamp behind the rail. After: the way out, brighter than the way in.
- Walk: back out of the shop, watching it, into the light he has just made. Hiding: curtain 1: dark mouth, bright floor before it. The rack stands in the light of the ring.
- Changes: three switches, three groups: fitting rooms, racks, windows. 0.6 s apart. The figure is between the second and the third.
- Also burning: `fit_ring`, `torch`, `moon_roof`. Taken over: `fitting` ceiling 0.02, no pools.

**c2.06** · state `circuit_a` · key `last_lamp` · 8 lamps, shadows from `last_lamp`, `moon_roof`, `torch`
- Silhouette: Peeky from above: lit head and shoulders, no face, legs lost. Eye: the last lamp of the street.
- Walk: 30 m towards it, past it, not looking. Hiding: cart and desk are between him and the lamp: he would be a cut-out.
- Changes: stared at: lamp off 0.4 s, and he stands at half the distance. At arm's length it dies for good.
- Also burning: `moon_roof`, `vend_g`, `torch`.

**c2.22** · state `circuit_a` · key `wc_in` · 7 lamps, shadows from `wc_in`
- Silhouette: two shoes and trouser legs in the gap under the door. Eye: the strip of floor between door and tiles.
- Walk: basin, then the last stall. Hiding: the stall is a box of shadow with a lit floor: he sees feet, feet do not see him.
- Changes: nothing moves for 20 s and it goes dark. The lamp comes back, and it was not he who moved.
- Also burning: `wc_stalls`, `wc_lobby`. Taken over: `wc_g_women` ceiling 0.22, no pools; `restrooms` ceiling 0.15, no pools.

**c2.07** · state `circuit_ab` · key `cab_a` · 13 lamps, shadows from `cab_a`, `cab_e`, `torch`
- Silhouette: figures between him and the screens: always black, always in front of colour. Eye: the panel in the far corner, behind the cabinet that is loudest.
- Walk: tunnel, ball pit, staff door, across the hall to panel B. Hiding: the simulator seat faces away from every screen. Under the air hockey the screens shine through.
- Changes: each cabinet he unplugs takes one colour away: safer to hear, harder to see. The eighth leaves him with his torch.
- Also burning: `cab_b`, `cab_c`, `cab_d`, `cab_e`, `cab_f`, `cab_g`, `cab_h`, `arc_panel`, `torch`, `play_night`. Taken over: `arcade` ceiling 0.02, no pools; `playhouse` ceiling 0, no pools.

**c2.23** · state `circuit_ab` · key `vend_f` · 13 lamps, shadows from `moon_roof`, `win_bell_r`
- Silhouette: the rail, and his own hands on it. Eye: down left: a warm piece of street. Right: coloured glass. Between them nothing.
- Walk: along the rail, 12 m. Hiding: not needed.
- Changes: ninety seconds in which nothing goes out.
- Also burning: `vend_g`, `moon_roof`, `starlite`, `win_bell_r`, `cab_a`, `play_night`. Taken over: `arcade` ceiling 0.02, no pools; `playhouse` ceiling 0, no pools.

**c2.08** · state `circuit_ab` · key `play_night` · 7 lamps, shadows from `play_night`, `torch`
- Silhouette: Peeky behind the pane with the night-light in his back; the figure on the walkway against the vending machine. Eye: the figure, because he must; Peeky only as a shape at the edge.
- Walk: past the glass with the head turned away. Hiding: the ball wall is low and stands in the night-light; the slide is on his side of the glass.
- Changes: his breath on the pane catches the night-light. The other side stays clear.
- Also burning: `play_far`, `vend_f`, `moon_roof`, `torch`. Taken over: `playhouse` ceiling 0, no pools.

**c2.09** · state `circuit_abc` · key `beam` · 5 lamps, shadows from `beam`
- Silhouette: rows of empty backs against a white screen. Eye: the beam, with dust in it.
- Walk: down the aisle, back to the booth. Hiding: the last row lies under the beam in the dark. The middle row has the screen in its face.
- Changes: film dark, film bright: 8 s waves, 0.35 to 1, never faster. Nothing happens.
- Also burning: `screen`, `booth`, `torch`. Taken over: `cinema` ceiling 0, no pools; `cinema_foyer` ceiling 0.05 with gang 0.

**c2.10** · state `music` · key `win_bell_l` · 19 lamps, shadows from `win_bell_l`, `moon_roof`, `win_bell_r`
- Silhouette: figures in every window, all posing. Eye: everything at once, then the east end, which is suddenly further away.
- Walk: west, to the stairs. Hiding: the booth again; the rack is lit from two sides.
- Changes: sequence sink: 2% every 10 s for 150 s, then section by section from the east, 5 s apart. At the end a hand lamp moves in the dead hoist, and stops.
- Also burning: `win_bell_r`, `win_toys`, `moon_roof`, `vend_g`, `vend_f`, `starlite`, `play_night`, `hoist_hand`.

**c2.95** · state `circuit_abc` · key `vend_g` · 14 lamps, shadows from none
- Silhouette: whoever stands outside the gap, black against the street. Eye: the lit line of the gap.
- Walk: nowhere: he sits. Hiding: the inside is the darkest thing far and near.
- Changes: the line of light is covered once, from the left, and is free again.
- Also burning: `vend_f`, `moon_roof`, `win_bell_r`.


### Chapter 3

**c3.01** · state `below` · key `bulb` · 3 lamps, shadows from `bulb`, `torch`
- Silhouette: one figure in front of the bulb. Eye: the bulb, 14 m ahead.
- Walk: corridor of 14 m towards the bulb, torch held on whoever stands there; the careful walk three seconds and wait three. Hiding: the sheet hangs on the lit side of the store door; the locker lies behind the bulb, where its shade is.
- Changes: a stair timer of six seconds: 3 on, 3 off, dying red. In the dark a scrape; with each light it stands nearer. The torch on it holds it where it is.
- Also burning: `storage_door_sign`, `torch`.

**c3.02** · state `below` · key `cord_2` · 3 lamps, shadows from `cord_2`, `cord_3`, `torch`
- Silhouette: sixty wrapped figures, rim lit row by row, faces towards him. Eye: the next cord, a white bead on a string that catches light.
- Walk: four rows, 4 to 8 m each, cord to cord. Hiding: the aisle end has light from two sides; the cage stands behind the third lamp in its own dark.
- Changes: two lamps at a time: pulling the third puts out the first. The relay is behind him.
- Also burning: `cord_3`, `torch`.

**c3.03** · state `below` · key `cart_studio` · 2 lamps, shadows from `torch`, `cart_studio`
- Silhouette: seven plinths; dust on six. Eye: the tube on the cart.
- Walk: plinths, then the cart. Hiding: risers are black under the seats, the desk is lit by the tape.
- Changes: the tape takes the room: 1.2 s, tube light grows into studio_1996, and back at the end.
- Also burning: `torch`.

**c3.21** · state `below` · key `gap_dock` · 2 lamps, shadows from `torch`
- Silhouette: pallets, and one that is not a pallet, against the strip of night air. Eye: the pale strip on the floor.
- Walk: from the hall to the big door, 12 m. Hiding: the cage stands beside the light and is empty of it; the crates in the corner are seen from the door.
- Changes: each pull of the chain widens the strip by a hand, up to one metre. It is grey air from outside, no lamp.
- Also burning: `torch`.

**c3.04** · state `below` · key `cart_archive` · 4 lamps, shadows from `cart_archive`, `torch`
- Silhouette: shelves as black bars, the last one has shoulders. Eye: the television that is not off.
- Walk: between the shelves, 15 m. Hiding: the locker lies beyond the tube light, the shelf end is cut out against it.
- Changes: before the tape the picture rolls: 20 s of grey. Then studio_1996, hotter: level 1.15.
- Also burning: `archive_desk`, `archive_table`, `torch`.

**c3.05** · state `below` · key `candles_l` · 7 lamps, shadows from `candles_l`, `moon_chapel`
- Silhouette: cross and angel against candle light. Eye: one candle that is lower than the others: number eight.
- Walk: down the aisle, sit. Hiding: none: every corner can be seen, and that is why it feels safe.
- Changes: the flames lean once towards the north door. The moon on the floor moves 20 cm while he sits.
- Also burning: `candles_altar`, `candles_r`, `candles_wall`, `candle_n`, `angel_candle`, `moon_chapel`.

**c3.06** · state `below` · key `moon_chapel` · 5 lamps, shadows from `moon_chapel`
- Silhouette: above the glass: two soles, two metres of shadow. Eye: the shadow walking across the chapel floor.
- Walk: along the corridor, in step with him. Hiding: both hiding places lie behind the generator door, whose sign is lit.
- Changes: both hands are full: no torch, no phone. The moon through the glass is his only lamp, and somebody stands in it. If he sets the can down his hands are free and the torch may burn.
- Also burning: `gen_door`, `candles_l`, `candles_altar`, `lift_lamp` 0.3.

**c3.07** · state `below` · key `gen_panel` · 5 lamps, shadows from `torch`
- Silhouette: nothing: the engine is a black house. Eye: three small lamps on the panel: A, B, C.
- Walk: fuel, valve, starter: 16 m, all by torch. Hiding: under the grate the torch of another would not fall; the engine block has a lit gauge at its corner.
- Changes: when he holds the starter the torch lies on the floor and lights the wrong wall: six seconds with his back to the room.
- Also burning: `gen_gauge`, `gen_sign`, `gen_sign_2`, `torch`.

**c3.08** · state `generator` · key `gen_work_1` · 5 lamps, shadows from `gen_work_1`, `gen_work_3`
- Silhouette: twelve figures, lit from above, arms out, the nearest an arm's length away. Eye: the hand next to his face.
- Walk: none for four seconds, then between them. Hiding: the block and the grate: nobody moves in the light.
- Changes: sequence engine: cough, dark, cough, dark, then the lamps come up in 2.4 s and hold.
- Also burning: `gen_work_2`, `gen_work_3`, `gen_work_4`, `gen_panel`. Taken over: `generator` ceiling 0.1, no pools.

**c3.09** · state `studio_spot` · key `st_back` · 4 lamps, shadows from `st_back`
- Silhouette: Peeky, all outline: two metres seventy of black with a burning edge. Eye: the hand that comes into the light to correct a chin.
- Walk: onto plinth 7, and there he stands. Hiding: the flat has light behind it and shows him; the rail is in the dressing corner without lamp.
- Changes: he passes before the lamp: his shadow goes over the player from the feet up, 1.5 s.
- Also burning: `st_back_r`, `st_plinth_8`, `applause`.

**c3.10** · state `studio_spot` · key `cart_studio` · 3 lamps, shadows from `st_window`, `torch`
- Silhouette: an empty pedestal in one spot. Eye: the spot on nothing.
- Walk: control desk, 3 m. Hiding: not needed.
- Changes: thirty seconds of nothing. The spot narrows by a third and one only notices at the end.
- Also burning: `st_window`, `torch`.

**c3.11** · state `generator` · key `lift_lamp` · 3 lamps, shadows from `lift_lamp`, `torch`
- Silhouette: none. Eye: the lit lift, doors open, too clean.
- Walk: 4 m. Hiding: drums and grate behind him.
- Changes: the doors close and the corridor is seen getting narrow.
- Also burning: `torch`. Taken over: `svc_lift` ceiling 0.03, no pools.


### Chapter 4

**c4.01** · state `generator` · key `gap_doors` · 16 lamps, shadows from `moon_roof`, `torch`
- Silhouette: the shutter slats; four figures on the stopped stairs. Eye: up there, behind the gallery, a lit office window.
- Walk: panel to info desk, 22 m. Hiding: desk and booth lie in the gaps between two pools.
- Changes: the shutter rises 30 cm: a hand of pale night on the floor, and goes again.
- Also burning: `vend_g`, `moon_roof` 0.8, `torch`.

**c4.02** · state `generator` · key `tvs` · 15 lamps, shadows from `tvs`, `torch`
- Silhouette: display dummies against twelve screens; one of them breathes. Eye: the screens, because he is in them.
- Walk: down the middle aisle, 10 m. Hiding: behind the island his edge shows on camera; the carton has its back to the wall of screens.
- Changes: the twelve pictures change together every 6 s, crossfaded, and the whole room changes tone.
- Also burning: `tv_side_l`, `tv_side_r`, `standby`, `torch`. Taken over: `volthouse` ceiling 0, no pools.

**c4.03** · state `generator` · key `aisle_2` · 14 lamps, shadows from `aisle_2`, `win_toys`, `torch`
- Silhouette: castle towers; a figure in the gap of an aisle. Eye: the lit aisle, which is not the way.
- Walk: the dark aisles, by torch, quiet. Hiding: the castle is the darkest shape of the shop. The train table stands under an aisle lamp.
- Changes: aisle lamps on timers: 1, 2, 3 for 8 s each, with 1 s overlap. Toys on the floor glint just before one steps on them.
- Also burning: `win_toys`, `torch`, `moon_roof`. Taken over: `toy_kingdom` ceiling 0.02, no pools.

**c4.04** · state `generator` · key `feeds` · 4 lamps, shadows from `feeds`, `torch`
- Silhouette: the back of a chair. Eye: four pictures.
- Walk: to the desk, 5 m. Hiding: the locker is lit by the tubes, the toilet across the corridor is not.
- Changes: at the end of the tape the pictures go white for a moment and shows the wall of photographs.
- Also burning: `sec_panel`, `torch`, `taped_beam`. Taken over: `security` ceiling 0.03, no pools.

**c4.05** · state `sections` · key `feeds` · 2 lamps, shadows from `feeds`
- Silhouette: his own head in the glass of the monitors. Eye: the feed in which a white hand comes into the picture.
- Walk: nowhere: four switches. Hiding: not needed.
- Changes: each switch is a sound far away and a picture that goes black. Two of four stay.
- Also burning: `sec_desk`. Taken over: `security` ceiling 0, no pools.

**c4.06** · state `sections` · key `beam` · 14 lamps, shadows from `beam`
- Silhouette: sixty heads against the film. Eye: the lit door on the other side of the screen.
- Walk: along the wall, from memory, only in the dark parts. Hiding: last row, behind their backs: the beam passes over it. The middle row has a neighbour on both sides.
- Changes: film as in c2.09, slower: bright 6 s, dark 5 s. In the dark parts nobody sees him, in the bright parts nobody moves.
- Also burning: `screen`, `moon_roof`. Taken over: `cinema` ceiling 0, no pools; `cinema_foyer` ceiling 0.03 with gang 0.

**c4.21** · state `generator` · key `lamp_home_14` · 14 lamps, shadows from `lamp_home_14`, `lamp_home_8`, `torch`
- Silhouette: his shadow, long, on a wall that ends above in black: hands first, then the head. Eye: the next lit room, and which one went out.
- Walk: entry, dining room, room 14, landing: about 40 m, room to room. Hiding: the closet has slats: thin light on his sleeve, black behind him. Under the bed the lamp reaches one third in.
- Changes: sequence bedtime: every 14 s one lamp clicks off, children first, towards the player. A lamp he lights again is on the list again. The light the ceilings give back (0.05) sinks with the share of lamps still burning.
- Also burning: `lamp_home_2`, `lamp_home_7`, `lamp_home_8`, `lamp_home_9`, `lamp_home_10`, `lamp_home_13`, `lamp_home_18`, `lamp_home_19`, `lamp_home_11`, `lamp_home_12`, `lamp_home_3`, `home_tv`, `torch`. Taken over: `home_floor` ceiling 0.05, no pools; `home_beds` ceiling 0.05, no pools.

**c4.07** · state `generator_a` · key `win_bell_r` · 15 lamps, shadows from `win_bell_r`, `cop_1`, `win_bell_l`
- Silhouette: he and six others, evenly lit, and behind his shoulder a bigger shape. Eye: the two beams that come closer and do not stop.
- Walk: into the window, and there he stands. Hiding: behind the coats he is a shape; the cupboard beside the panel has no gap.
- Changes: the beam goes over his face for two seconds. It goes on. The street gets darker behind them, pool by pool.
- Also burning: `win_bell_l`, `cop_1`, `cop_2`, `vend_g`. Taken over: `bellamys` ceiling 0.05 with gang 0.

**c4.08** · state `false_morning` · key `gap_doors_2` · 1 lamps, shadows from none
- Silhouette: nothing has an edge. Eye: the open door.
- Walk: out, home, to the table. Hiding: none.
- Changes: cut_late falls in at the end of the credits: the picture shrinks into one screen of the wall (tv_one), and that is the lamp of the room.
- Also burning: nothing.

**c4.22** · state `cut_late` · key `tv_one` · 3 lamps, shadows from `torch`
- Silhouette: the display dummies, one fewer. Eye: one amber dot, then what his torch finds.
- Walk: to the service door in the back, 9 m. Hiding: not needed.
- Changes: the screen cools for 40 s and is grey, then nothing.
- Also burning: `standby`, `torch`.

**c4.23** · state `generator` · key `salon` · 9 lamps, shadows from `salon_throw`, `wing_sky`, `torch`
- Silhouette: his shape on the paper of the salon window, growing. Eye: the one tidy lamp.
- Walk: site door, table for eight, salon: 30 m between sheets. Hiding: a sheet in the skylight glows and shows a body; one in the dark is furniture. The curtain at the back has the lamp in front of it.
- Changes: he comes home: the salon paper goes dark from left to right as he passes the lamp.
- Also burning: `salon_throw` 0.6, `salon_bulbs` 0.8, `wing_sky`, `site_lamp`, `tank`, `court_candle`, `portrait_key`, `torch`.

**c4.24** · state `generator` · key `bay_player` · 7 lamps, shadows from `bay_player`, `bay_other_2`
- Silhouette: pillars; behind the third a lamp goes on over somebody. Eye: the wagon, washed, the only thing that reflects.
- Walk: stairs, wagon, ramp, lobby: 45 m, bay by bay. Hiding: behind a pillar, still, until his own lamp forgets him. Under the car the light comes in from one side.
- Changes: sequence bays: relay, on in 0.05 s, off 12 s after the last movement in that bay. His lamp walks, theirs walks, they meet.
- Also burning: `bay_other`, `bay_other_2`, `booth_p`, `wagon_dome`, `vend_p`, `lobby_panel`. Taken over: `car_park` ceiling 0.07, no pools; `park_lobby` ceiling 0.1, no pools.

**c4.25** · state `generator` · key `rise_ring` · 6 lamps, shadows from `rise_ring`, `torch`
- Silhouette: a folding chair over a hole of light. Eye: the next hole in the floor.
- Walk: the steel walkway, 35 m, from hole to hole. Hiding: none, and that is the point: he sees every place he trusted from above.
- Changes: below somebody crosses the light, and for a moment the chair has a moving shadow on the roof.
- Also burning: `rise_street`, `rise_wc`, `rise_home`, `rise_home_2`, `torch`.

**c4.09** · state `roof_night` · key `sky_edge` · 2 lamps, shadows from `sky_edge`
- Silhouette: condensers, a parapet, the hatch house. Eye: the sky, all of it.
- Walk: from the hatch to the glass roof, 14 m. Hiding: none needed.
- Changes: nothing goes on or off up here.
- Also burning: `roof_glass`.

**c4.10** · state `roof_night` · key `phone_mom` · 3 lamps, shadows from `sky_edge`
- Silhouette: Danny against the sky. Eye: the phone, cold white; warm while she speaks.
- Walk: nowhere. Hiding: none needed.
- Changes: the colour of the screen changes with her voice, 1.5 s. When she hangs up it is cold again, and the sky is lighter than before.
- Also burning: `sky_edge`, `roof_glass`.

**c4.90** · state `studio_1996` · key `st_front_l` · 7 lamps, shadows from `st_front_l`, `st_top`
- Silhouette: rows of heads that love him, seen through two holes. Eye: seven, on the plinth beside him.
- Walk: nowhere: he dances. Hiding: none.
- Changes: the longer he stands still the thinner the picture gets. The lamps do not change: it is he who does.
- Also burning: `st_front_r`, `st_top`, `st_side_l`, `st_side_r`, `st_house`, `applause`.

**c4.91** · state `studio_1996` · key `aisle_2` · 4 lamps, shadows from `toy_shelf`
- Silhouette: a tall lady against a full shelf. Eye: the doll on the counter.
- Walk: nowhere: a queue. Hiding: none.
- Changes: nothing. It is noon, and everything is new.
- Also burning: `aisle_1`, `aisle_3`, `toy_shelf`.


### Chapter 5

**c5.21** · state `last_round` · key `moon_roof` · 15 lamps, shadows from `moon_roof`, `torch`
- Silhouette: straight cones, straight chairs, all shops black. Eye: the glass roof, slate now.
- Walk: sofa, desk, doors: 45 m. Hiding: everywhere, and no reason to.
- Changes: the glass roof goes from 0.55 to 0.75 while he walks. Nothing else changes, which is new.
- Also burning: `vend_g`, `torch`.

**c5.01** · state `chase` · key `gap_doors` · 11 lamps, shadows from `dawn_roof`
- Silhouette: the fur, mostly yellow, in the glass of the ticket window. Eye: the strip of morning on the floor, one hand wide.
- Walk: nowhere, 42 turns; then away from it. Hiding: desk and booth, see c5.02.
- Changes: turn 42: gap_doors from 0.1 to 1 over ten turns. In the strike the lamps of the street go out at once and the wall heads come on, cold.
- Also burning: `dawn_roof`, `vend_g`.

**c5.02** · state `chase` · key `dawn_roof` · 13 lamps, shadows from `dawn_roof`
- Silhouette: figures along the way with raised arms, cut out against the next lamp. Eye: the next cold cone, always one ahead.
- Walk: stopped stairs, east, south, food court, west stairs, street: 120 m, a cone every 8 to 11 m. Hiding: the booth is the one black mouth of the lap. The locker stands in front of a cone.
- Changes: sequence lap: every head goes out 1.2 s after he has passed it. The way ahead is always lit, the way back never.
- Also burning: `vend_f`, `vend_g`, `starlite`, `wc_up`.

**c5.03** · state `dawn` · key `dawn_roof` · 9 lamps, shadows from `dawn_roof`
- Silhouette: the two of them on the glass against the light from below. Eye: the first crack: a white line.
- Walk: to the middle, 3 m. Hiding: none.
- Changes: sky 1.0. The candles are seen through the glass under his feet.
- Also burning: nothing.

**c5.04** · state `dawn` · key `dawn_chapel` · 12 lamps, shadows from `dawn_chapel`, `candles_l`
- Silhouette: the frame of the broken floor. Eye: glass dust falling through the grey of the morning.
- Walk: to the cross, 6 m, then the north door. Hiding: none needed.
- Changes: the flames lean towards the north door, which is open now.
- Also burning: `candles_l`, `candles_altar`, `candle_n`, `candles_wall`.

**c5.05** · state `studio_1996` · key `st_one` · 6 lamps, shadows from `st_one`, `st_plinth_8`
- Silhouette: seats: full this time. Six figures, a gap, a gap. Eye: plinth 8, where a small warm lamp comes up.
- Walk: between the plinths, 8 m, and the lamp comes with him. Hiding: he knows them all. In the light on the plinth one is safest.
- Changes: the follow spot keeps 0.4 s behind him. When he stands on 7 it stops, and 8 warms from 0 to 1 in 6 s.
- Also burning: `st_plinth_8`, `st_front_l`, `st_front_r`, `st_house`, `applause`.

**c5.06** · state `studio_spot` · key `st_one` · 1 lamps, shadows from `st_one`
- Silhouette: Peeky's back, and one hand held out behind him, in the light. Eye: the hand.
- Walk: one step, or none. Hiding: none needed.
- Changes: if she takes it the spot opens by half. Then the lamps go out as in ending 7.
- Also burning: nothing.

**c5.07** · state `dawn` · key `gap_doors_2` · 12 lamps, shadows from `gap_doors_2`, `dawn_roof`
- Silhouette: the slats going up; later Danny against the morning. Eye: the light that gets taller.
- Walk: nowhere: 98 turns. He must not look round. Hiding: no reason to.
- Changes: gap_doors_2 rises with the turns, 0 to 1. Outside one lamp on the lot is still on. It goes out by itself when the shutter is up.
- Also burning: `gap_doors`, `dawn_roof`, `lot_lamp`.


### Endings

**end.3** · state `midnight` · key `lot_lamp` · 2 lamps, shadows from `lot_lamp`
- Silhouette: a hood against the one lamp of the lot; her face is dark until her phone lights it. Eye: the sheet on the glass, then the phone that comes up.
- Walk: nowhere: he stands. Hiding: none needed.
- Changes: Saturday, shortly before midnight. car_far_l and car_far_r at a quarter all the time, to full in 0.7 s when his hand is up, then they start to move. zoe_phone lights his hand, once.
- Also burning: `moon_roof`.

**end.4** · state `dawn` · key `gap_doors_2` · 13 lamps, shadows from `gap_doors_2`, `dawn_roof`
- Silhouette: sneakers against the first blue; then three men in one doorway. Eye: the flashlight that goes along the glass, stops, comes back and rests on his shoes.
- Walk: out, over the chain. Hiding: none needed.
- Changes: car_l and car_r up to a half in 5 s while the truck comes, out with its engine. The hand lamps of Gary and the officers do the rest.
- Also burning: `gap_doors`, `dawn_roof`, `lot_lamp` 0.15, `doors_rim`.


### Chapter p

**ep.01** · state `day` · key `moon_roof` · 2 lamps, shadows from none
- Silhouette: one small figure in a big bright hall. Eye: the place where he will have stood.
- Walk: none: a recording. Hiding: none.
- Changes: nothing moves but what was recorded.
- Also burning: `vend_g`.


### Endings

**end.4_home** · state `bedroom` · key `desk_lamp` · 3 lamps, shadows from `desk_lamp`
- Silhouette: his shoulders between slats. Eye: the clock on the monitor; the warm line under the door with two shadows in it.
- Walk: none: we stand in his closet. Hiding: we are the thing in it.
- Changes: the stripes get narrow, and the last one goes over the clock.
- Also burning: `desk_monitor`, `door_line`.

**end.5** · state `dawn` · key `gap_doors_2` · 13 lamps, shadows from `gap_doors_2`, `dawn_roof`
- Silhouette: a small coat over a nightgown in front of two high beams. Eye: his face, lit from below by the phone.
- Walk: half a step to the left, so that the light falls on her. Hiding: none needed.
- Changes: car_l and car_r from 0 to full in 2 s and they stay: well placed, as ordered. danny_phone burns in all three takes.
- Also burning: `gap_doors`, `dawn_roof`, `lot_lamp` 0.15, `doors_rim`.

**end.6** · state `dawn` · key `gap_doors_2` · 12 lamps, shadows from `gap_doors_2`
- Silhouette: somebody running in front of two headlights, until she is at the glass: there her own beams come back from the hall and give her a face. Eye: the sun on the glass.
- Walk: out. Hiding: none.
- Changes: car_l and car_r from 0 to full in 2 s, and they stay; doors_back with them. dawn turns from grey to the first real yellow of the night: colour of gap_doors_2 to #ffd9a8 in 20 s.
- Also burning: `lot_lamp` 0.15, `dawn_roof`, `doors_rim`.

**end.7** · state `studio_spot` · key `st_window` · 3 lamps, shadows from `st_window`
- Silhouette: two, hand in hand, from behind. Eye: the lamp that is still on.
- Walk: off the stage. Hiding: none.
- Changes: the lamps go out one at a time: st_back, st_plinth_8, st_window, 2 s apart, with the chord.
- Also burning: `st_plinth_8`, `st_back`.

## 10. Sequences

**closing** (c1.08, 150 s) Closing time. Flash rule: no step nearer than 0.6 s to the next.
- 0 · shop_arcade · 0 · arcade cabinets die with their attract tune
- 12 · shop_cinema · 0 · STARLITE keeps one tube on the night circuit
- 24 · shop_volthouse · 0 · the wall of screens last: a line, a dot
- 38 · shop_toy_kingdom · 0 · Gary winds the grille by hand, the shop goes dark behind him
- 58 · shop_bellamys · 0 · ring of globes, racks, then the windows switch to their timers
- 74 · shop_coffee · 0 · one lamp over the counter stays until he has locked the till
- 92 · main/coves · 0 · the coves sink for 1.6 s per section, east to west: the ceiling is gone
- 112 · main/downlights · 0 · halogen by gangs 5, 4, 3, 2, 1; gang 0 stays
- 134 · sun · 0 · only now one sees that the glass roof is blue
- 150 · state · closed_night

**blackout** (c1.12, 9 s) The lamps go out towards him. Flash rule: one step every 0.7 s.
- 0 · rows · far to near, 4 m a step, both floors together · a relay with every step
- 6.3 · last pool · 0 · above him, 1.4 s later than expected
- 7.7 · windows · 0 · all three timers at once
- 9 · state · cut · the moon takes 3 s to become enough

**breaker_a** (c2.05, 2.4 s) A. Flash rule: three groups, 0.6 s apart.
- 0 · fitting · 0.33 · behind him
- 0.6 · bellamys · 0.33 · over the racks
- 1.2 · win_bell_r · 1 · the figure is black against it
- 1.8 · main/street_a · 1 · four halogen pools outside
- 2.4 · night/toilets_g · 1 · heard, not seen

**breaker_b** (c2.07, 4 s) B. Flash rule: cabinets start 0.5 s apart.
- 0 · cabinets · 1 · eight, one after the other, each in its colour
- 2 · shop_arcade · 0.33
- 3 · main/gallery_b · 1 · two pools by the rail, seen through the glass
- 4 · vending/upper · 1 · a hum outside

**breaker_c** (c2.09, 3 s) C. Flash rule: none.
- 0 · beam · 1
- 1.5 · main/gallery_c · 1 · STARLITE, one tube of three
- 3 · shop_cinema · 0.33 · foyer

**sink** (c2.10, 185 s) The battery. Flash rule: sections 5 s apart.
- 0 · state · music · everything in 1.5 s
- 30 · level · -2% every 10 s · the lamps get yellower: 3000 K to 2300 K
- 150 · section EAST · 0
- 155 · section SOUTH · 0
- 160 · section NORTH · 0
- 165 · section WEST · 0 · the pool he stands in
- 172 · hoist_hand · 1 · a hand lamp, one storey up, in a shaft that does not work
- 180 · hoist_hand · 0
- 185 · state · below

**engine** (c3.08, 9 s) The engine. Flash rule: two short rises, 2.2 s apart.
- 0 · main · 0.12 · cough
- 0.5 · main · 0
- 2.2 · main · 0.18 · cough
- 2.8 · main · 0
- 4.6 · back of house · 0.33 · up in 2.4 s: the room, and who is in it
- 7 · ground floor · 0.33 · heard as relays above
- 8 · upper floor · 0.33
- 9 · state · generator

**sections** (c4.05, 1.5 s) Four switches. Flash rule: none.
- 0 · WEST | EAST | UPPER | BELOW · any two · a section that is off uses state cut_late for its rooms, with the moon of generator

**bedtime** (c4.21, 170 s) He puts the house to bed. Flash rule: one click every 14 s at most.
- 0 · order · lamp_home_12 lamp_home_6 lamp_home_16 lamp_home_11 lamp_home_20 lamp_home_15 lamp_home_17 lamp_home_2 lamp_home_9 lamp_home_13 lamp_home_18 lamp_home_19 lamp_home_10 lamp_home_7 lamp_home_8 lamp_home_14 · nursery and bunks first
- rule · rule · he skips the room the player is in until the end; there he stands in the door for 3 s before the click

**bays** (c4.24, 0 s) Your own lamp. Flash rule: a bay cannot change more than once in 0.8 s.
- 0 · on · 0.05 s after a relay, when something moves faster than 0.3 m/s in the bay
- 12 · off · 12 s after the last movement, 0.45 s fade
- rule · rule · at most three bay groups lit at once: the oldest goes first

**lap** (c5.02, 60 s) Out behind him. Flash rule: 1.2 s after he has passed, so never two in one second at running speed (8 m apart at 5.2 m/s).
- 0 · twin_head · 1 · all heads of the way ahead
- 1.2 · twin_head · 0 · the one he has just passed, with a soft clack

**first_light** (c4.09 to c5.07, 0 s) The sky, by the clock of the story. Flash rule: none.
- 03:12 · sky · 0.1 · roof
- 04:40 · sky · 0.22 · last round
- 04:43 · sky · 0.32 · the crank
- 04:48 · sky · 0.6 · the glass
- 04:56 · sky · 0.75 · studio, not seen
- 05:04 · sky · 1.0 · the door
- 05:20 · sun · 0.4 · ending 6 only
## 11. Proof

Twelve views, taken in the game itself with `Editor/LookShots.cs` and looked at one by one. The question for each was: would a player stop here and not want to go on, and does he still see where to go? Black is what falls below 6 of 255; by night it stays under half of the picture, by day there is none.

| View | Beat | Key light | Black | Middle grey (0-255) | Brightest hundredth |
|---|---|---|---|---|---|
| Entrance, by day | c1.01 | `sun_doors` | 0 % | 103 | 213 |
| Ground street, by day | c1.02 | `moon_roof` | 1 % | 111 | 215 |
| Ground street, after closing | c1.09 | `moon_roof` | 9 % | 36 | 163 |
| Ground street, power cut and torch | c2.01 | `moon_roof` | 20 % | 22 | 161 |
| Toy Kingdom, at night | c2.04 | `toy_shelf` | 19 % | 21 | 166 |
| Bellamy's coats, at night | c2.05 | `win_bell_r` | 24 % | 25 | 189 |
| Upper gallery, moon through the glass roof | c2.23 | `vend_f` | 31 % | 23 | 113 |
| Arcade | c2.07 | `cab_a` | 39 % | 9 | 202 |
| Service corridor | c3.01 | `bulb` | 30 % | 16 | 152 |
| Mannequin store | c3.02 | `cord_2` | 24 % | 17 | 143 |
| Chapel | c3.05 | `candles_l` | 33 % | 18 | 173 |
| Generator hall | c3.08 | `gen_work_1` | 42 % | 11 | 175 |

## 12. For the environment team

- Bake targets are the last column of the zone table (mean of the finished map on a white surface). Main is close to today's `gain.json`. **Emer changes**: about a third of today's value, without the twin heads, signs and floor line only, because the pools do the work at night and a strong battery layer makes every room evenly green.
- The lens of every ceiling lamp needs its gang in vertex colour red (gang / 5, coves 6 / 5 clamped to blue 1) so that dead lamps look dead. This is the difference between a mall at night and a mall with a filter over the lens.
- Fittings of new rooms follow `zones[].lamps`: position and gang are in the file. The lamp model hangs where the pool burns.
- Papered windows of the east wing: `mat_kraft` lets .45 of a lamp behind it through, with the shadows of what stands between (`through` in the material, `_Through` in `OwLit.hlsl`). It is the canvas of c4.23.
- The glass roof needs a night sky behind it that can go from black to slate (sequence `first_light`).

## 13. How the engine does it

1. `LightPlan` (World/Logic/LightPresets.cs) reads `lighting.json` once. `LightDirector` (World/Lights.cs) turns it into lamps: every ceiling lamp of the plan, every story lamp, the heads on the walls. The preset of the game chooses the state, the running beat refines it (`engine_preset`), and a beat that takes a room over (`beats[].zones`) switches its ceiling off until somebody works the switch.
2. Budget: 24 lamps at once, 4 of them with a shadow; at the low setting 10 and 1. Lamps are scored by strength, distance and whether the camera sees their light; the beat's own `shadow` list goes first. The torch in the hand takes one of the four. Lamps slide in and out over a third of a second.
3. The finished maps are never the light of the night. Below full mains `main` returns at a few percent, made steeper so that the shape of the room stays, and without its colour. By day the maps give the room and the halogen lamps burn on top as real pools (`maps`: strength, steepness, pools).
4. A beam that meets a floor lights the room a second time (`_OwBack`, 14 spots). That is why one lamp makes a room and not a disc. Lamps without a shadow end at the walls of their own room.
5. Under everything lies a trace of light (`ambient`, sky and ground, near black, neutral). It is stronger in lamp-less states: the eye gets used to the dark. It follows the shape of the room and never makes a picture by itself.
6. Lenses glow only on lamps that burn (`_OwLit`, 48). The waxed floor mirrors them twice: as long streaks from the lamps and as the picture of the room (screen reflections, half size, off at the low setting).
7. Beams are cones with their own shadow map and the pattern of the lens; the haze is `shaft` of the lamp times `fog.haze`. The moon has the pattern of thirty-year-old glass: every pane lets another part through.
8. Lenses: halogen, rail spot, dome, stage, torch, roof, sun. They are drawn by code (`Cookies`), there are no pictures to load.
9. A green sign tints two metres and nothing else.
10. `Editor/LookShots.cs` takes the pictures by which all of this was judged. Every change of a number goes through it.

## 14. Rooms and their ceilings

Lamps are counted per gang. `Bake` is the target for main and emer.

| Zone | District | Kind | Circuit | Section | Ceiling | Fitting | Lamps (gang 0/1/2/3/4/5) | Bake main / emer |
|---|---|---|---|---|---|---|---|---|
| `concourse_g` | 1 | public | main | EAST | circuit | downlight | 21 (5/5/3/3/2/3) | 0.55 / 0.02 |
| `bellamys` | 2 | shop | shop_bellamys | WEST | circuit | track | 24 (4/4/4/4/4/4) | 0.48 / 0.01 |
| `fitting` | 2 | shop | shop_bellamys | WEST | circuit | downlight | 6 (1/1/1/1/1/1) | 0.48 / 0.01 |
| `toy_kingdom` | 2 | shop | shop_toy_kingdom | EAST | circuit | track | 12 (2/2/2/2/2/2) | 0.48 / 0.01 |
| `volthouse` | 2 | shop | shop_volthouse | EAST | circuit | troffer | 18 (3/3/3/3/3/3) | 0.48 / 0.01 |
| `coffee` | 1 | public | shop_coffee | WEST | circuit | downlight | 9 (2/1/2/2/1/1) | 0.55 / 0.02 |
| `closed_shop_a` | 1 | shop | main | WEST | shut | batten | 0 | 0.48 / 0.01 |
| `entrance` | 1 | public | main | EAST | circuit | downlight | 6 (1/1/1/1/1/1) | 0.55 / 0.02 |
| `restrooms` | 1 | service | night | EAST | circuit | downlight | 3 (0/1/1/1/0/0) | 0.28 / 0.01 |
| `wc_g_men` | 1 | service | night | EAST | circuit | downlight | 4 (0/1/1/1/1/0) | 0.28 / 0.01 |
| `wc_g_access` | 1 | service | night | EAST | circuit | downlight | 1 (0/1/0/0/0/0) | 0.28 / 0.01 |
| `wc_g_women` | 1 | service | night | EAST | circuit | downlight | 4 (0/1/1/1/1/0) | 0.28 / 0.01 |
| `janitor_g` | 1 | service | main | EAST | circuit | batten | 1 (1/0/0/0/0/0) | 0.28 / 0.01 |
| `closed_shop_b` | 1 | shop | main | EAST | shut | batten | 0 | 0.48 / 0.01 |
| `stairs_g` | 1 | service | night | WEST | circuit | bulkhead | 3 (1/0/1/1/0/0) | 0.28 / 0.01 |
| `svc_g_n` | 3 | service | main | EAST | circuit | batten | 7 (1/2/3/1/0/0) | 0.28 / 0.01 |
| `toys_stock` | 3 | service | shop_toy_kingdom | EAST | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `staff_room` | 3 | service | main | EAST | circuit | panel | 6 (1/1/1/1/1/1) | 0.28 / 0.01 |
| `meter_room` | 3 | service | main | EAST | shut | batten | 0 | 0.28 / 0.01 |
| `home_stairs` | 5 | home | shop_bellamys | UPPER | landing | globe | 4 (2/0/0/0/0/2) | 0.4 / 0.006 |
| `concourse_f` | 4 | public | main | UPPER | circuit | downlight | 24 (5/5/4/4/3/3) | 0.55 / 0.02 |
| `cinema_foyer` | 4 | public | shop_cinema | UPPER | circuit | downlight | 7 (1/1/2/1/1/1) | 0.55 / 0.02 |
| `cinema` | 4 | hall | shop_cinema | UPPER | circuit | track | 6 (1/1/1/1/1/1) | 0.26 / 0.01 |
| `playhouse` | 4 | play | shop_playhouse | UPPER | circuit | globe | 6 (1/1/1/1/1/1) | 0.42 / 0.01 |
| `arcade` | 4 | play | shop_arcade | UPPER | circuit | track | 7 (1/1/2/1/1/1) | 0.42 / 0.01 |
| `food_court` | 4 | public | main | UPPER | circuit | downlight | 15 (3/2/3/3/2/2) | 0.55 / 0.02 |
| `security` | 4 | service | main | UPPER | circuit | troffer | 3 (1/0/1/1/0/0) | 0.28 / 0.01 |
| `exit_corridor` | 4 | service | night | UPPER | circuit | batten | 4 (1/1/1/1/0/0) | 0.28 / 0.01 |
| `exit_lobby` | 4 | service | night | UPPER | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `stairs_f` | 4 | service | night | UPPER | circuit | bulkhead | 3 (1/0/1/1/0/0) | 0.28 / 0.01 |
| `svc_f_n` | 3 | service | main | EAST | circuit | batten | 8 (1/2/2/1/1/1) | 0.28 / 0.01 |
| `wc_f` | 4 | service | night | UPPER | circuit | downlight | 2 (0/1/1/0/0/0) | 0.28 / 0.01 |
| `wc_f_men` | 4 | service | night | UPPER | circuit | downlight | 6 (0/2/1/1/1/1) | 0.28 / 0.01 |
| `wc_f_women` | 4 | service | night | UPPER | circuit | downlight | 6 (0/2/1/1/1/1) | 0.28 / 0.01 |
| `wc_f_access` | 4 | service | night | UPPER | circuit | downlight | 1 (0/1/0/0/0/0) | 0.28 / 0.01 |
| `mgmt` | 4 | service | main | UPPER | shut | panel | 0 | 0.28 / 0.01 |
| `first_aid` | 4 | service | night | UPPER | circuit | panel | 6 (0/2/1/1/1/1) | 0.28 / 0.01 |
| `home_floor` | 5 | home | shop_home | UPPER | hours | track | 16 (3/2/3/2/2/4) | 0.4 / 0.006 |
| `home_beds` | 5 | home | shop_home | UPPER | hours | track | 6 (1/1/1/1/1/1) | 0.4 / 0.006 |
| `home_stock` | 5 | service | main | UPPER | circuit | batten | 5 (1/0/1/1/1/1) | 0.28 / 0.01 |
| `stairs_b` | 6 | service | night | BELOW | circuit | bulkhead | 3 (1/0/1/1/0/0) | 0.28 / 0.01 |
| `svc_west` | 6 | service | main | BELOW | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `svc_n` | 6 | service | main | BELOW | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `svc_s` | 6 | service | main | BELOW | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `svc_w` | 6 | service | main | BELOW | circuit | batten | 1 (1/0/0/0/0/0) | 0.28 / 0.01 |
| `svc_e` | 6 | service | main | BELOW | circuit | batten | 1 (1/0/0/0/0/0) | 0.28 / 0.01 |
| `svc_lift` | 6 | service | night | BELOW | circuit | batten | 1 (1/0/0/0/0/0) | 0.28 / 0.01 |
| `chapel` | 8 | chapel | story | BELOW | none | candle | 0 | 0 / 0.05 |
| `mannequin_storage` | 6 | store | main | BELOW | circuit | dome | 5 (1/1/1/1/1/0) | 0.26 / 0.007 |
| `archive` | 6 | store | main | BELOW | circuit | dome | 7 (1/1/2/1/1/1) | 0.26 / 0.007 |
| `studio_1996` | 7 | studio | story | BELOW | story | stage | 9 (0/0/0/0/0/9) | 0.6 / 0.01 |
| `generator` | 6 | store | main | BELOW | circuit | dome | 7 (1/1/2/1/1/1) | 0.26 / 0.007 |
| `boiler` | 6 | store | main | BELOW | circuit | dome | 6 (1/1/1/1/1/1) | 0.26 / 0.007 |
| `loading` | 6 | store | main | BELOW | circuit | dome | 5 (1/1/1/1/1/0) | 0.26 / 0.007 |
| `svc_b_n` | 6 | service | main | BELOW | circuit | batten | 7 (1/1/2/1/1/1) | 0.28 / 0.01 |
| `workshop` | 6 | store | main | BELOW | circuit | batten | 8 (2/1/1/1/1/2) | 0.26 / 0.007 |
| `costume_store` | 6 | store | main | BELOW | circuit | dome | 8 (1/1/2/1/1/2) | 0.26 / 0.007 |
| `trailer` | 6 | store | none | BELOW | circuit | batten | 3 (1/0/1/0/0/1) | 0.26 / 0.007 |
| `svc_b_e` | 10 | service | main | BELOW | circuit | batten | 2 (1/0/1/0/0/0) | 0.28 / 0.01 |
| `park_lobby` | 10 | service | vending | BELOW | circuit | panel | 6 (1/1/1/1/1/1) | 0.28 / 0.01 |
| `car_park` | 10 | park | main | BELOW | motion | bay | 31 (5/4/6/4/4/8) | 0.24 / 0.006 |
| `ew_street` | 9 | wing | main | EAST | dead | pendant | 7 (1/2/1/1/1/1) | 0.3 / 0.016 |
| `ew_salon` | 9 | wing | shop_ew_salon | EAST | dead | downlight | 9 (2/1/2/1/1/2) | 0.3 / 0.016 |
| `ew_portrait` | 9 | wing | shop_ew_portrait | EAST | dead | track | 6 (1/1/1/1/1/1) | 0.3 / 0.016 |
| `ew_pets` | 9 | wing | shop_ew_pets | EAST | dead | batten | 8 (1/1/2/1/1/2) | 0.3 / 0.016 |
| `ew_travel` | 9 | wing | shop_ew_travel | EAST | dead | panel | 6 (1/1/1/1/1/1) | 0.3 / 0.016 |
| `ew_vacant` | 9 | shop | main | EAST | shut | batten | 0 | 0.48 / 0.01 |
| `ew_keys` | 9 | shop | main | EAST | shut | batten | 0 | 0.48 / 0.01 |
| `ew_court` | 9 | wing | main | EAST | dead | pendant | 4 (1/0/1/1/0/1) | 0.3 / 0.016 |
| `ew_bank` | 9 | shop | main | EAST | shut | batten | 0 | 0.48 / 0.01 |
| `ew_end` | 9 | wing | main | EAST | dead | pendant | 5 (1/1/1/1/0/1) | 0.3 / 0.016 |
| `ew_rear` | 9 | service | main | EAST | dead | batten | 6 (1/1/2/1/1/0) | 0.28 / 0.01 |
| `ew_link` | 3 | service | main | EAST | dead | batten | 1 (1/0/0/0/0/0) | 0.28 / 0.01 |
| `cat_ring` | 11 | attic | night | UPPER | hand | cage_lamp | 9 (0/2/2/2/2/1) | 0.16 / 0.006 |
| `cat_home` | 11 | attic | night | UPPER | hand | cage_lamp | 4 (0/1/1/1/1/0) | 0.16 / 0.006 |
| `plant` | 11 | service | night | UPPER | circuit | batten | 10 (0/2/3/2/2/1) | 0.28 / 0.01 |
| `roof` | 11 | roof | none | UPPER | none | moon | 0 | 0 / 0.05 |

## 15. Story lamps

Table lamps of Bellamy's Home (`lamp_home_1` to `lamp_home_20`, 2700 K, 1.5, range 5.5, shadow) stand where the layout puts them and are left out here.

| Lamp | Room | Fitting | Source | Position | Aim | Colour | Int. | Range | Cone | Shadow |
|---|---|---|---|---|---|---|---|---|---|---|
| `moon_roof` | concourse_f | moon | hole:skylight | -1.6 16.5 0.8 | 0 0 0 | #d6dbe3 | 400 | 34 | 62/44 | yes |
| `moon_chapel` | chapel | moon | hole:glass_floor | -0.6 4.9 0.4 | 0 -5 0.4 | #d6dbe3 | 36 | 15 | 64/50 | yes |
| `dawn_roof` | concourse_f | sky_glass | hole:skylight | 0 15.5 0 | 0 0 0.5 | #b9c6d8 | 95 | 30 | 84/60 | yes |
| `dawn_chapel` | chapel | sky_glass | hole:glass_floor | 0 4.9 0 | 0 -5 0.5 | #b9c6d8 | 62 | 15 | 56/34 | yes |
| `sun_doors` | entrance | sun | door:d_main | 17 8.6 52 | -2.5 0 7.5 | #ffbb72 | 30000 | 60 | 34/28 | yes |
| `gap_doors` | entrance | sky_glass | door:d_main | 0 0.16 24.6 | 0 0 19 | #b3bfd0 | 5 | 8 | 150/90 | no |
| `gap_doors_2` | entrance | sky_glass | door:d_main | 0 1.9 25.2 | 0 0.3 14 | #c3ccd9 | 34 | 18 | 100/60 | yes |
| `doors_back` | entrance | sky_glass | door:d_main | 1.9 2.3 18.6 | -0.5 1.4 24.5 | #d3d3cf | 12 | 11 | 46/18 | no |
| `doors_rim` | entrance | sky_glass | door:d_main | -2.3 2.7 25.9 | 0.1 1.5 23.2 | #b9c4d2 | 9 | 7 | 70/40 | no |
| `lot_lamp` | entrance | street_lamp | door:d_main | 4.2 5.2 31 | 0 0 21 | #ffbb72 | 60 | 18 | 120/60 | no |
| `gap_dock` | loading | sky_glass | door:d_dock | 2.3 -4.86 24.4 | 2.3 -5 19.5 | #a3adbb | 2.6 | 7 | 150/90 | no |
| `win_bell_l` | bellamys | window_spot | fx:bellamys | -27.38 3.68 -14.07 | -26.6 0.9 -12.6 | #ffdbaf | 28 | 8 | 56/26 | yes |
| `win_bell_r` | bellamys | window_spot | fx:bellamys | -14.38 3.68 -14.07 | -14.5 0.9 -12.6 | #ffdbaf | 28 | 8 | 56/26 | yes |
| `win_toys` | toy_kingdom | window_spot | fx:toy_kingdom | -5 3.78 -13.87 | -5 0.8 -12.4 | #ffdbaf | 13 | 8 | 56/26 | yes |
| `win_play` | playhouse | night_light | window:w_play_l | -5 6.3 -13.2 | - | #ffd29f | 1.3 | 5 | all round | no |
| `booth_sign` | concourse_g | lightbox | prop:photo_booth | -22.4 2.3 2.75 | - | #ffd9a4 | 1.6 | 6.5 | all round | no |
| `vend_g` | concourse_g | vending | prop:vending_1 | 7.9 1.25 10.9 | 7.9 0.3 6.6 | #c5ddff | 6 | 6.5 | 150/70 | no |
| `vend_f` | concourse_f | vending | prop:vending_2 | 29.9 6.25 1.2 | 25.8 5.3 1.2 | #c5ddff | 6 | 6.5 | 150/70 | no |
| `vend_p` | park_lobby | vending | prop:park_lobby_vending_machine_1 | 32.6 -3.75 -2.9 | 33.2 -4.7 1 | #c5ddff | 6 | 6.5 | 150/70 | no |
| `starlite` | concourse_f | lightbox | prop:nowshowing | -13.4 7.5 -11.8 | - | #ffcf9a | 1.1 | 5 | all round | no |
| `phone_torch` | * | phone_torch | actor:player | 0 1.4 0 | 0 1 -4 | #bad7ff | 6 | 9 | 74/30 | yes |
| `torch` | * | torch | actor:player | 0 1.4 0 | 0 0.9 -6 | #edf5ff | 17 | 16 | 52/18 | yes |
| `phone_screen` | * | phone_screen | actor:player | 0 1.2 -0.3 | - | #a6caff | 0.22 | 1.7 | all round | no |
| `gary_torch` | concourse_g | flashlight | actor:gary | -15.6 1.35 6.2 | -21.8 1.15 2.6 | #ffe9ce | 95 | 28 | 24/11 | yes |
| `cop_1` | concourse_g | flashlight | actor:officer_1 | -11.5 1.45 -5 | -14.4 1.5 -13.2 | #ffe9ce | 95 | 28 | 24/11 | yes |
| `cop_2` | concourse_g | flashlight | actor:officer_2 | -9.2 1.5 -2.6 | -21 1.2 -11.8 | #ffe9ce | 95 | 28 | 24/11 | no |
| `hoist_hand` | food_court | hand_lamp | anchor:food_kitchen | -29.6 6.1 23.2 | - | #ffd29f | 1.6 | 6 | all round | no |
| `taped_beam` | * | flashlight | carry:taped_flashlight | -30.2 1.2 -15.4 | -30.4 0.8 -20.4 | #ffe9ce | 55 | 20 | 24/11 | yes |
| `candle_hand` | * | candle | actor:player | 0 1.25 -0.35 | - | #ff952f | 0.9 | 5.5 | all round | no |
| `danny_phone` | * | phone_screen | actor:player | 0 1.25 -0.35 | - | #a6caff | 0.5 | 2.4 | all round | no |
| `rail_gap` | bellamys | hand_lamp | prop:bellamys_rack_rail_4 | -24.6 0.45 -16.7 | - | #ffd29f | 1.8 | 6 | all round | no |
| `zoe_phone` | entrance | phone_screen | door:d_main | -3.1 1.4 24.55 | - | #a6caff | 0.5 | 2.6 | all round | no |
| `car_l` | entrance | headlight | door:d_main | 0.63 0.61 31.63 | -1.6 0.8 16 | #ffdeb7 | 70 | 26 | 52/24 | yes |
| `car_r` | entrance | headlight | door:d_main | 1.62 0.61 31.48 | -0.6 0.8 16 | #ffdeb7 | 70 | 26 | 52/24 | no |
| `car_far_l` | entrance | headlight | door:d_main | -13.5 0.61 76 | -2.9 1.1 22 | #ffdeb7 | 1300 | 90 | 30/12 | yes |
| `car_far_r` | entrance | headlight | door:d_main | -12.5 0.61 76 | -1.9 1.1 22 | #ffdeb7 | 1300 | 90 | 30/12 | no |
| `desk_lamp` | bedroom | set_lamp | set:bedroom | -0.62 1.12 -0.86 | - | #ffc584 | 1.5 | 3.6 | all round | yes |
| `desk_monitor` | bedroom | monitor | set:bedroom | 0 1.15 -0.72 | 0 1.12 0.3 | #a6caff | 0.3 | 3.2 | 140/70 | no |
| `door_line` | bedroom | door_gap | set:bedroom | 1.75 0.03 -2.9 | 0.6 0 -2.4 | #ffc584 | 0.9 | 3.2 | 160/90 | no |
| `door_open` | bedroom | door_gap | set:bedroom | 1.75 1.6 -3 | 0 0.9 -1.4 | #ffc584 | 6 | 6 | 80/50 | no |
| `slat_line` | bedroom | door_gap | set:bedroom | 0 1.3 -0.4 | 0 1.2 0.3 | #dfe6ff | 0.35 | 1.6 | 160/90 | no |
| `ring_flat` | bedroom | ring_light | set:bedroom | 0 1.5 -0.9 | 0 1.3 0.2 | #dbeaff | 2.4 | 3.5 | 120/70 | no |
| `toy_glow` | toy_kingdom | toy_light | prop:toy_kingdom_shelf_toys_b_4 | 9.4 0.75 -17.2 | - | #ffe3c0 | 1.1 | 6 | all round | no |
| `arc_panel` | arcade | panel_lamp | prop:panel_arcade | 30.1 7.6 -22.4 | 30.6 5.4 -22.7 | #ffc584 | 15 | 6 | 118/70 | yes |
| `toy_shelf` | toy_kingdom | track | fx:toy_kingdom | 5 3.78 -13.87 | 6.5 1.2 -14.7 | #ffd29f | 42 | 7 | 38/14 | yes |
| `fit_ring` | fitting | mirror_light | fx:fitting | -27.4 3 -19.4 | -29.2 0.8 -21.6 | #ffd29f | 7 | 4.5 | 130/80 | no |
| `last_lamp` | concourse_g | downlight | fx:concourse_g | 22.7 4.37 -4.6 | 22.7 0 -4.6 | #ffd29f | 15 | 7 | 64/30 | yes |
| `wc_in` | wc_g_women | downlight | fx:wc_g_women | 16.05 2.9 15.65 | 16.05 0.9 15.65 | #fff6eb | 3.4 | 7 | 64/44 | yes |
| `wc_stalls` | wc_g_women | downlight | fx:wc_g_women | 14.15 2.9 15.65 | 14.15 0.9 15.65 | #fff6eb | 1.5 | 7 | 64/44 | no |
| `wc_lobby` | restrooms | downlight | fx:restrooms | 10.75 2.9 13.33 | 10.75 0.9 13.33 | #fff6eb | 3.2 | 7 | 64/44 | no |
| `tvs` | volthouse | tv_wall | prop:tv_wall | 21 1.9 -23.3 | 21 0.9 -16 | #9ec5ff | 9 | 11 | 150/80 | yes |
| `tv_side_l` | volthouse | crt | prop:volthouse_crt_tv_1 | 11.9 1.35 -17.5 | 15 1 -17.2 | #98c1ff | 1.8 | 5.5 | 140/60 | no |
| `tv_side_r` | volthouse | crt | prop:volthouse_crt_tv_3 | 30.2 1.35 -17 | 27 1 -17 | #98c1ff | 1.8 | 5.5 | 140/60 | no |
| `tv_one` | volthouse | crt | prop:tv_wall | 21 1.35 -23.3 | 21 0.8 -18 | #98c1ff | 2.6 | 7 | 140/60 | no |
| `standby` | volthouse | standby | prop:tv_wall | 23.4 1 -23.4 | - | #ffb43c | 0.03 | 1.2 | all round | no |
| `ring_volt` | volthouse | ring_light | prop:volthouse_ring_light_1 | 24.6 1.6 -13.4 | 26 0.4 -17 | #dbeaff | 3 | 5 | 120/70 | no |
| `aisle_1` | toy_kingdom | troffer | fx:toy_kingdom | -5.5 3.9 -20.6 | -5.5 1.9 -20.6 | #ffedd6 | 6 | 8 | 150/80 | no |
| `aisle_2` | toy_kingdom | troffer | fx:toy_kingdom | 1 3.9 -18.2 | 1 1.9 -18.2 | #ffedd6 | 6 | 8 | 150/80 | no |
| `aisle_3` | toy_kingdom | troffer | fx:toy_kingdom | 6.4 3.9 -20.8 | 6.4 1.9 -20.8 | #ffedd6 | 6 | 8 | 150/80 | no |
| `glass_red` | studio_1996 | rec_led | anchor:studio_window | 0 -3.05 -21.9 | - | #ff2314 | 0.05 | 1.4 | all round | no |
| `booth_flash` | concourse_g | ring_light | prop:photo_booth | -22 1.5 1.3 | -22 0.3 4.6 | #ffffff | 60 | 8 | 120/70 | no |
| `stairs_locker` | svc_west | cage_lamp | anchor:stairs_b_door | -30 -3.12 -1.42 | - | #ffc584 | 0.8 | 2.8 | all round | no |
| `workshop_lamp` | workshop | panel_lamp | prop:workshop_staff_table_1 | -11.3 -2.7 -31.4 | -13 -5 -31 | #ffc584 | 11 | 6 | 118/70 | yes |
| `cab_a` | arcade | cabinet | prop:arcade_cabinet | 28.4 6.35 -20.4 | 25.4 5.2 -21.9 | #6fd6ff | 8.5 | 6.5 | 140/70 | no |
| `cab_b` | arcade | cabinet | prop:arcade_arcade_1_3 | 28.4 6.35 -18.4 | 25.3 5.2 -16.2 | #ff7fc4 | 8.5 | 6.5 | 140/70 | no |
| `cab_c` | arcade | cabinet | prop:arcade_arcade_2_3 | 22.2 6.35 -22.8 | 21.4 5.2 -20.4 | #ffd9a0 | 8.5 | 6.5 | 140/70 | no |
| `cab_d` | arcade | cabinet | prop:arcade_arcade_1_6 | 25.2 6.35 -22.8 | 25.2 5.2 -20.6 | #8b7dff | 8.5 | 6.5 | 140/70 | no |
| `cab_e` | arcade | cabinet | prop:arcade_arcade_1_8 | 22.4 6.35 -18.7 | 21.6 5.2 -15.6 | #63e8b4 | 8.5 | 6.5 | 140/70 | no |
| `cab_f` | arcade | cabinet | prop:arcade_arcade_3_1 | 13.2 6.2 -18.8 | 16.8 5.2 -17.8 | #ff96dc | 8.5 | 6.5 | 140/70 | no |
| `cab_g` | arcade | cabinet | prop:arcade_arcade_2_7 | 22.4 6.35 -20.9 | 22.4 5.2 -21.9 | #6fd6ff | 8.5 | 6.5 | 140/70 | no |
| `cab_h` | arcade | cabinet | anchor:arcade_claw | 13 6.5 -15.2 | 16.4 5.2 -15.4 | #ffe2b0 | 8.5 | 6.5 | 140/70 | no |
| `play_night` | playhouse | night_light | window:w_play_l | -2.6 5.5 -13.3 | - | #ffd29f | 2.4 | 8 | all round | no |
| `play_far` | playhouse | night_light | prop:slide | -6.3 5.6 -21.4 | - | #ffd29f | 2.4 | 9 | all round | no |
| `beam` | cinema | projector | prop:projector | -11.6 7.4 -20 | -30.6 7.3 -20 | #c5ddff | 90 | 24 | 17/15 | yes |
| `screen` | cinema | screen_bounce | anchor:cinema_screen | -30.3 7.3 -20 | -14 5.2 -20 | #c5ddff | 5 | 17 | 160/90 | no |
| `booth` | cinema | mirror_light | prop:projector | -9.9 7.1 -19.1 | -9.9 5 -20.4 | #ffc584 | 1.6 | 4.5 | 130/80 | no |
| `feeds` | security | monitor | prop:monitors | 1 6.75 19.3 | 1 6 15.5 | #a6caff | 3 | 7 | 140/70 | no |
| `sec_panel` | security | troffer | fx:security | 4 7.9 14.8 | 4 5.9 14.8 | #ffedd6 | 4.5 | 8 | 150/80 | no |
| `sec_desk` | security | troffer | fx:security | 1.2 7.9 17.8 | 1.2 5.9 17.8 | #ffedd6 | 3.2 | 5 | 150/80 | no |
| `wc_up` | wc_f | downlight | fx:wc_f | 11 7.9 16.12 | 11 5.9 16.12 | #fff6eb | 10 | 9 | 64/44 | no |
| `exit_glow` | exit_lobby | exit_sign | door:d_exit | 33.4 7.7 17 | - | #35ff86 | 1.5 | 7.5 | all round | no |
| `exit_glow_c` | exit_corridor | exit_sign | door:d_exit_lobby | 27.5 7.7 13.5 | - | #35ff86 | 1.1 | 6.5 | all round | no |
| `bulb` | svc_west | bare_bulb | fx:svc_west | -16 -2.3 0 | - | #ffc584 | 5.5 | 9 | all round | yes |
| `storage_door_sign` | svc_west | exit_sign | door:d_stairs_b | -30.4 -2.3 0 | - | #8fd8ae | 0.07 | 3.5 | all round | no |
| `cord_1` | mannequin_storage | pull_cord | fx:mannequin_storage | -20 -2.1 -4.8 | -20 -4.1 -4.8 | #ffc584 | 15 | 9 | 104/50 | yes |
| `cord_2` | mannequin_storage | pull_cord | fx:mannequin_storage | -20 -2.1 -11.6 | -20 -4.1 -11.6 | #ffc584 | 15 | 9 | 104/50 | yes |
| `cord_3` | mannequin_storage | pull_cord | fx:mannequin_storage | -14 -2.1 -11.6 | -14 -4.1 -11.6 | #ffc584 | 15 | 9 | 104/50 | yes |
| `cord_4` | mannequin_storage | pull_cord | fx:mannequin_storage | -20 -2.1 -19.6 | -20 -4.1 -19.6 | #ffc584 | 15 | 9 | 104/50 | yes |
| `cart_studio` | studio_1996 | crt | prop:studio_tv | 9.95 -3.9 -14.8 | 7.4 -4.4 -14.2 | #98c1ff | 2.2 | 5.5 | 140/60 | no |
| `cart_archive` | archive | crt | prop:archive_tv | -28.3 -3.9 21 | -25.4 -4.4 19.6 | #98c1ff | 4 | 8 | 140/60 | no |
| `archive_desk` | archive | set_lamp | fx:archive | -14 -2.7 21 | -14 -4.3 21 | #ffc584 | 15 | 9 | 100/50 | no |
| `archive_table` | archive | set_lamp | prop:archive_lamp_table_1 | -20.45 -3.95 13.93 | - | #ffc584 | 0.9 | 5.5 | all round | yes |
| `candles_l` | chapel | candle_group | prop:candle_rack | -2.7 -4.17 -5.48 | - | #ff9936 | 1.5 | 7 | all round | yes |
| `candles_altar` | chapel | candle_group | prop:altar | -0.72 -3.36 -3.92 | - | #ff9936 | 0.9 | 7 | all round | yes |
| `candles_r` | chapel | candle_group | prop:candle_4 | 3.1 -4.27 -6.5 | - | #ff9936 | 0.9 | 7 | all round | no |
| `candles_wall` | chapel | candle_group | prop:chapel_candles_cluster_1 | -4 -4.26 -6.5 | - | #ff9936 | 0.8 | 7 | all round | no |
| `candle_n` | chapel | candle | prop:candle_n | -2.38 -4.13 -5.5 | - | #ff952f | 0.42 | 4.8 | all round | no |
| `angel_candle` | chapel | candle | prop:chapel_candle_tall_4 | 6.55 -4.35 -5.52 | - | #ff952f | 0.6 | 4.8 | all round | no |
| `gen_panel` | generator | monitor | prop:breaker | 30.2 -3.7 -13 | 27.6 -4.4 -13 | #ffd9a0 | 0.9 | 5 | 140/70 | no |
| `gen_gauge` | generator | standby | prop:generator | 21 -3.9 -12.6 | - | #ffb43c | 0.8 | 4 | all round | no |
| `gen_sign` | generator | exit_sign | door:d_generator | 14 -2.4 -2.4 | - | #35ff86 | 2 | 9 | all round | no |
| `gen_sign_2` | generator | exit_sign | door:d_studio_gen | 11.4 -2.3 -18 | - | #35ff86 | 2 | 9 | all round | no |
| `gen_work_1` | generator | dome | fx:generator | 21 -2.1 -9 | 21.2 -4.1 -12.6 | #ffcc92 | 27 | 9 | 90/60 | yes |
| `gen_work_2` | generator | dome | fx:generator | 14 -2.1 -21 | 20.4 -4.7 -15 | #ffcc92 | 60 | 14 | 96/60 | yes |
| `gen_work_3` | generator | dome | fx:generator | 28 -2.1 -14 | 28 -4.1 -14 | #ffcc92 | 26 | 9 | 96/60 | no |
| `gen_work_4` | generator | dome | fx:generator | 14 -2.1 -5 | 14 -4.1 -5 | #ffcc92 | 16 | 9 | 96/60 | no |
| `st_front_l` | studio_1996 | stage | fx:studio_1996 | -3.1 -1.62 -19.7 | 0 -3.6 -22.8 | #ffce96 | 34 | 14 | 46/24 | yes |
| `st_front_r` | studio_1996 | stage | fx:studio_1996 | 3.1 -1.62 -19.7 | 0 -3.6 -22.8 | #ffce96 | 34 | 14 | 46/24 | no |
| `st_top` | studio_1996 | stage | fx:studio_1996 | 0 -1.67 -17.5 | 0 -4 -21.6 | #ffce96 | 26 | 14 | 46/24 | yes |
| `st_side_l` | studio_1996 | stage | fx:studio_1996 | -6.12 -1.68 -17.46 | -3.4 -4.4 -20 | #ffce96 | 22 | 14 | 46/24 | no |
| `st_side_r` | studio_1996 | stage | fx:studio_1996 | 6.12 -1.68 -17.46 | 3.6 -4.4 -20 | #ffce96 | 22 | 14 | 46/24 | no |
| `st_house` | studio_1996 | dome | fx:studio_1996 | 5 -1.68 -15.1 | 5 -5 -14.4 | #ffca8d | 5 | 9 | 96/60 | no |
| `st_back` | studio_1996 | stage | prop:studio_light_1 | -6.9 -2.9 -21.3 | 1.6 -3.4 -19.6 | #ffce96 | 30 | 14 | 60/30 | yes |
| `st_back_r` | studio_1996 | stage | prop:studio_light_2 | 7 -2.9 -21.4 | 1.4 -3.2 -19.4 | #ffce96 | 16 | 14 | 60/30 | no |
| `st_one` | studio_1996 | follow_spot | anchor:studio_control | 8.6 -1.6 -13.2 | 4.8 -4.2 -18.2 | #ffdeb7 | 60 | 16 | 17/14 | yes |
| `st_window` | studio_1996 | follow_spot | fx:studio_1996 | 0 -1.67 -17.5 | 0 -4 -22.7 | #ffdeb7 | 46 | 16 | 26/20 | yes |
| `st_plinth_8` | studio_1996 | track | fx:studio_1996 | 6.12 -1.68 -17.46 | 4.8 -4.8 -20.4 | #ffc07b | 9 | 7 | 30/16 | yes |
| `applause` | studio_1996 | lightbox | prop:applause_sign | 3 -2.8 -12.6 | - | #fff0cf | 1.4 | 5 | all round | no |
| `home_tv` | home_floor | crt | prop:home_floor_crt_tv_1 | -29.7 5.95 -32.3 | -29 5.4 -29.6 | #98c1ff | 1.2 | 5.5 | 140/60 | no |
| `wing_sky` | ew_street | moon | anchor:ew_mid | 53 13 -1 | 53.4 0 0 | #b4bbc6 | 70 | 22 | 86/60 | yes |
| `salon` | ew_salon | salon_lamp | prop:ew_salon_lamp_table_1 | 37.3 1.17 -10.8 | - | #ffca8d | 3.2 | 7 | all round | yes |
| `salon_throw` | ew_salon | salon_lamp | prop:ew_salon_lamp_table_1 | 37.3 1.17 -10.8 | 38.9 1.7 -4 | #ffca8d | 30 | 11 | 72/46 | yes |
| `salon_bulbs` | ew_salon | mirror_light | prop:ew_salon_salon_station_2 | 42.3 1.8 -10 | 39.5 0.6 -10 | #ffca8d | 1.3 | 4.5 | 130/80 | no |
| `site_lamp` | ew_street | work_lamp | anchor:ew_site | 33.2 2.2 2.9 | 39.8 0 2.7 | #ffdbaf | 9 | 13 | 84/40 | yes |
| `tank` | ew_pets | tank | prop:ew_pets_fish_tank_1 | 53.9 1.25 -10.2 | 57 0.3 -9.6 | #a8e6ff | 2 | 5 | 150/80 | no |
| `court_candle` | ew_court | candle_group | prop:ew_court_candle_stand_1 | 49.7 1.15 12.4 | - | #ff9936 | 1.1 | 7 | all round | yes |
| `portrait_key` | ew_portrait | stage | prop:ew_portrait_studio_light_1 | 47 2.1 -11.2 | 49.4 0.8 -12.6 | #ffce96 | 6 | 8 | 46/24 | yes |
| `bay_player` | car_park | bay | fx:car_park | 57 -0.95 10.6 | 57 -2.95 10.6 | #eef7ea | 12 | 10 | 138/70 | yes |
| `bay_other` | car_park | bay | fx:car_park | 73 -0.95 -10.6 | 73 -2.95 -10.6 | #eef7ea | 12 | 10 | 138/70 | no |
| `bay_other_2` | car_park | bay | fx:car_park | 65 -0.95 0 | 65 -2.95 0 | #eef7ea | 12 | 10 | 138/70 | yes |
| `booth_p` | car_park | set_lamp | window:w_booth_e | 40.9 -3.6 15.5 | - | #ffc584 | 2.4 | 7 | all round | yes |
| `wagon_dome` | car_park | hand_lamp | prop:car_park_wagon_1 | 60.4 -3.75 8.8 | - | #ffd29f | 0.6 | 2.6 | all round | no |
| `wagon_head` | car_park | headlight | prop:car_park_wagon_1 | 58.5 -4.35 10.2 | 46 -4.6 17 | #ffdeb7 | 70 | 26 | 52/24 | yes |
| `lobby_panel` | park_lobby | panel | light:night_park_lobby | 32.35 -2.15 2.4 | 32.35 -4.15 2.4 | #fff6eb | 4 | 8 | 150/80 | no |
| `rise_street` | cat_ring | downlight | hole:skylight | 0 8.4 -8.6 | 0 11.6 -9.6 | #ffd29f | 5 | 6 | 120/70 | no |
| `rise_ring` | cat_ring | downlight | anchor:cat_chair_fountain | 6.4 9.95 6.9 | 6.6 12 6.4 | #ffd29f | 2.6 | 5 | 80/30 | yes |
| `rise_wc` | cat_ring | downlight | anchor:cat_chair_wc | 12 9.95 11.2 | 12 12 10.8 | #ffd29f | 2.2 | 5 | 80/30 | no |
| `rise_home` | cat_home | set_lamp | anchor:cat_chair_bell | -14.5 9.6 -37.6 | - | #ffc584 | 2.2 | 6 | all round | yes |
| `rise_home_2` | cat_home | set_lamp | anchor:cat_crossing | -1.4 9.6 -40.6 | - | #ffc584 | 1.8 | 6 | all round | no |
| `roof_glass` | roof | sky_glass | hole:skylight | 0 12.9 0 | 0 15.5 0 | #e9e2c2 | 3.2 | 11 | 170/120 | no |
| `sky_edge` | roof | sky_glass | anchor:roof_edge | 60 22 40 | 10 13 5 | #8c95a2 | 1400 | 110 | 60/50 | yes |
| `phone_mom` | roof | phone_screen | actor:player | 10.6 14.05 4.1 | - | #ffb66a | 0.45 | 2.2 | all round | no |
| `lift_lamp` | svc_lift | panel | door:d_lift_b | 18.2 -2.6 0 | 16.2 -5 0 | #ffe9ce | 9 | 8 | 150/80 | no |
| `gen_door` | svc_lift | exit_sign | door:d_generator | 14 -2.35 -1.75 | - | #35ff86 | 2.4 | 9 | all round | no |

## 16. Laws the checker enforces

- red: only rec_led, and only while something records
- yellow: only on Peeky, on the spotlights and on windows
- warm after closing: only lamps with fit candle, candle_group, set_lamp, salon_lamp, globe or a story lamp; Mom and home
- flicker: nothing flickers for effect. Every change has a relay, a hand, a timer or an engine
- flashes: no two hard changes of a whole picture nearer than 0.36 s
- motive: every lamp names what one can point at
