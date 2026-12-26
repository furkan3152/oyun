# 1 WATCHING: Beat Sheet

This is the implementation plan, beat by beat. The night follows `14-night-map.md` (building, routes, clock, hiding places, items). Closing and access follow `08-mall-logic.md` and `13-progression.md` section 1b. Look: `05-art-direction.md`. Sound and craft: `03-signature-bible.md`. Contract: `docs/tech/architecture.md`.

**Who has the last word.** Beat contents: this file. Geography, distances, hide ids: 14. Endings and what is counted for them: `09-endings.md`; it replaces section 7 below. Versions of a moment that depend on the player's habits: `10-player-mind.md`; this file is always the neutral version. People: `11-cast.md`.

Ids of places are real ids from `tools/world/layout.py` or, marked **(14)**, from sections 2.2, 2.3 and 7.3 of `14-night-map.md`. Ids marked **(new)** are listed in 0.9. Light presets, music states and minigame kinds are the enums in `Core/Contracts.cs`. Quoted lines are final-intent English and carry an id in `StreamingAssets/lines`, `lines-next` or the list in 9.10.

Minutes are **design estimates** for a calm first run on Creator. Nobody has playtested any of this yet.

**The spine in four sentences.** Somebody in this building is looking after you. Every kindness is one step nearer to a plinth with your name on it. The way out is a hundred and forty turns of a hand crank, known from minute 34 on, and each time you come close he undoes it, gently. Nothing else in the building ever says no.

---

## 0. Global rules

### 0.1 How to read a beat

| Field | Means |
|---|---|
| **Where / Do / Objective / Done** | places, verbs, words on the screen, completion condition |
| **Enemy / Light / Sound** | who is there and whether he can end the run; preset and circuits; music state and the sounds that matter |
| **Mind** | what the player believes and wants at this moment. If a change to a beat breaks this line, the change is wrong |
| **Beat by beat** | what happens, with its reason in the building |
| **Side route** | the other way to do it. It is always open and never better or worse, only different |
| **Three players** | how the careful, the reckless and the streaming player live through it |
| **Caught / Blood** | which death scene of 17 a catch brings; what blood is seen here, whose it is, how old |
| **Hides** | the two places that matter here, kind and quality. All 130 places: 14, section 7.3 |
| **Item / step** | what comes into the hand or is used, and which rung of which task ladder this is (14, section 9) |
| **Expect → Counter** | what an experienced player predicts, and what we do instead |
| **Idle / NG+ / Difficulty / Film spot** | as before. "Default" points to 0.7, 0.8 or 0.10 |
| **CP / Min / Cut / Hunted / Tension** | checkpoint (save id = beat id); first-play minutes; minutes without control; minutes in which something that can end the run is after you; peak tension 0 to 10 |

### 0.2 The two gaze rules

Measured in fixed degrees from view center, never by screen edge, so ultrawide and high FOV give no advantage.

| | Mannequins | Peeky |
|---|---|---|
| Looking does | Freezes them | Feeds him |
| Zone | ±40° with line of sight | ±12° cone, after the dwell time in 0.8 |
| Not looking | They come, in pose snaps | He loses interest: one audible step *back* every 2 s |
| Audio tell | One porcelain scrape per step, always the same sound | Room audio ducks, lens motor whirs, REC dot brightens |
| From Ch. 3 | Also need **light** on them. Unlit = unseen | A flashlight beam centered on him counts as looking |
| On screens, mirrors | No effect | Still feeds him (Ch. 4 on) |

- **Both at once:** keep both in view, center neither. Full version used three times only: c2.08, c4.06, c5.05.
- **Ignored for 20 s**, Peeky performs instead of leaving: taps glass, fakes a text buzz, claps once, then says "Hey! It's Danny, and... I'm here!" in Danny's voice, half a beat late. Performing never kills. He is placed near things you must read; a glance under the dwell time is safe.
- **Visibility budget:** under 4 min of full-body Peeky before Ch. 5, and about 6 min of absence after each full appearance. Shoes, a hand, a shadow, a back far below do not count as full body. Absences carry evidence only: a tap turned off, a tool put back, a bed made.

| Appearance | Beat | How much of him | What changes |
|---|---|---|---|
| 1 | c1.02 | all, in daylight | Harmless |
| 2 | c2.06 | all, under a lamp | Distance |
| 3 | c2.22 | two shoes, the hem of the trousers | He does something kind |
| 4 | c2.08 | behind glass, with a mannequin | They do what he shows them |
| 5 | c3.06 | two feet and a shadow | Above you |
| 6 | c3.09 | an outline, one hand | Touching you |
| 7 | c4.02 | on the TVs | He sees by screens |
| 8 | c4.05 | one hand, on camera 2 | He undoes your work, in front of you |
| 9 | c4.21 | shoes, hands, a shadow over open walls | He looks for you without anger |
| 10 | c4.07 | behind you | Help looks at both of you |
| 11 | c4.23 | through a sheet | He is at home, and does not know you see him |
| 12 | c4.25 | small, far below | You look down on him |
| 13 | c5.01 on | all | Speed, and what is inside |
| 14 | c5.05 | all, close in front of plinth 7 | Stillness |

### 0.3 Pose and breath

- Hold [Pose] on a plinth, then hold [Hold breath]. Exhale only while the jingle covers it; otherwise you fog the glass and add one tell.
- Dead zone filters sensor jitter and stick drift (0.8). Three tells: his head tilts, the lens leans in, caught.
- Cap 20 s; on plinth 8 in c5.05 the pose has no cap (09, section 3.4). Four scripted uses, four different betrayals: c0.01, c3.09, c4.07, c5.05.
- After c3.09 any empty plinth can be used as the fourteenth kind of hiding place: perfect every time, and one step nearer to what he wants. Two uses are free. From the third on somebody has dusted the plinth before you step up.
- [Breathe] (hold and release on rhythm) lowers panic. Always available outside a chase.

### 0.4 Numbers the player never sees

| Variable | Range | Notes |
|---|---|---|
| `panic` | 0 to 100, transient | Shake, vignette, breath noise. Lowered by [Breathe], light, quiet rooms |
| `sanity` | 0 to 100, starts 100 | Lasting. **No bar on screen.** It colors the night and nothing else. **It never decides an ending** |
| `night_answers`, `clips_night`, `night_refusals`, `night_returns`, `doll_in_bag`, `plinth_seconds`, `hand_taken`, `night_text` | see 09, section 2 | They decide the ending. Every opportunity is named in its beat below |
| `kind_used` | per hiding kind | counted only with a hunter near; drives 0.17 |
| `live_count` | shown on HUD | See 0.5 |
| `views` | shown | Score and flavor only. **Never** used for an ending gate |

Sanity ledger (all sources):

| Event | Change |
|---|---|
| Story: c2.06 / c3.10 / c4.08 | −5 / −10 / −10 |
| Night clip | −3 each for the first two, −5 each after |
| Killed by Peeky / mannequin, Ch. 2 to 4 | −2 (max −10 total) / −1 (max −5 total) |
| Peeky stared at for 3 s and survived | −1 (max −8 total) |
| Caught in Ch. 5 | −3 (max −6 total) |
| Voicemail heard to the end (5 of them) | +4 each |
| Full breathing set | +1 (max +5 per chapter, Ch. 2 to 5) |
| c4.10, when the text is sent: `come` / `fine` / `stage` | +10 / −5 / −5 |

What low sanity looks like: Danny's jokes get shorter, he checks the count before he checks behind him, chat usernames start talking like 1996, and he asks himself in half sentences whether this is happening or whether it is the video. Never a sudden scare, never a false instruction, never a changed route.

### 0.5 The stream, and the title number

- Danny streams live. The camera also saves to a memory card. He says both once, in c1.01.
- When the camera dies, the stream falls back to his phone on mall Wi-Fi: **900 → 1**. What the phone can and cannot do, and since when: the table in 0.14.
- From c1.02 to c1.08 the count drifts between 3 and 7.
- It stays at **1** for about two and a half hours. Filming with the phone brings the crowd back for the length of the clip (1 → thousands → 1). That is the temptation.
- After c4.10 the count can fall to **0**, in the quiet of c5.04, if she is on her way. Nobody explains it.
- The crowd in chat is the 1996 studio audience. Usernames match the sheet in note 7: `rkowalski_`, `deb.from.shoes`, `tina_m`, `bigwalt`, `marcy.g`, `coach_phil`. As sanity falls: `give it up for him!!`, `is this part of the show`, `honey get the camcorder`. Never pointed out.
- `user_4471829` is Mom. Every line must read as a stalker first and as a mother on replay. Never place one within 60 s of Mom's voice. Eight of her messages carry `[E] Answer` for 20 s (09, section 6.1). **Late is not too late:** a prompt that went by comes back once, by itself, at the next quiet moment, also after a death; the same for a voicemail that was broken off (09, section 2.1).

### 0.6 Death

- **Eight scenes, one for each kind of place.** Whoever is caught lives through one of the eight death scenes of `17-blood-and-death.md`: the first time in a run in full (5 to 9 s, first person, skippable after 2 s), later in 1.5 s. The place decides which one. **A mannequin only holds:** it takes him by the shoulders and turns him to the front. Then *he* comes, unhurried, and does the work. He does not attack, he repairs, and that is the cruelty of it. The camera shows the needle, the hand, the first drop; the worst instant is heard, seen in a reflection, or is the cut itself.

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

- Then a shutter click, and the real death frame becomes a clickbait thumbnail: red arrow, circle, title, `3 views`. Skippable at once. `Save image` button. Peeky deaths add one line: **"You looked for 4.2 seconds."** (true value).
- **His right hand** is open from c2.02 on, bandaged from c2.22 on, and dirtier every hour. Where blood is seen, whose it is and how old: line **Blood** in the beats, all in one table in 14, section 7.6. Nobody speaks about it.
- **Setting `Blood`:** Full (default) or Reduced. Reduced keeps every scene, sound and meaning, cuts earlier and leaves the stains dark. The notice at the start names blood, needles and being held.
- Respawn within 60 s of the failure point. After two deaths in one room, `user_4471829` types: `dont look at it`. After two Peeky deaths, the closet voicemail returns as an unread transcript.
- After three deaths at one checkpoint, ease enemies by 15%, silently. Not on Lost.
- Tapes, notes, dolls, voicemails, clips, answers, refusals and returns survive death.
- **Chapter 5 is different (09, section 3.6).** The scene plays as everywhere; what changes is how he comes to afterwards. First catch: a hand pulls up his hood and brushes dust from his shoulder; the checkpoint loads. Second: it sets his feet side by side; from now on there is a round sticker `8` on the toe of his shoe. The last one the difficulty allows has no thumbnail and no checkpoint: he wakes on plinth 8 in c5.05. Being caught never decides an ending.

Titles (pick by cause and room; new rooms use 10, 15, 17, 20 or 22 unless one fits better, for example 12 in Bellamy's Home and 17 in the toilets and on Level P):
1. HE WAS RIGHT BEHIND ME (NOT CLICKBAIT)
2. I Tried Hiding In A Ball Pit. Bad Idea.
3. DO NOT Make Eye Contact At 3AM
4. Mannequin Challenge GONE WRONG
5. I Turned Around For ONE Second
6. Asking A Mascot To Leave Me Alone
7. This Store Has The WORST Customer Service
8. 24 Hours In A Dead Mall (I Lasted 9)
9. I Fixed The Power And Regretted It
10. Ranking Every Place I've Died
11. He Just Wants A Hug (He Does Not)
12. Why I'm Never Buying Pants Again
13. POV: You Looked
14. Free Popcorn (Not Worth It)
15. I Held My Breath And It Didn't Help
16. The Basement Tour Nobody Asked For
17. Are These Things On A Timer??
18. The Toys Snitched On Me
19. I Got Beat By A Vacuum
20. Rating My Own Screams
21. My Phone Died. Then I Did.
22. This Is Why Malls Closed
23. Trying To Speedrun Leaving
24. Watch To The End (I Didn't)

### 0.7 Default idle and stray behavior

- Idling never kills outside a chase or Pose. 60 s: ambience thins out. 3 min: `user_4471829: did it freeze`. No enemy spawns on an idle player.
- **Straying is allowed, always.** Every indoor way is open from c2.01 to the end; nothing closes behind or in front of the player and nobody tells him to turn round. Danny says once "I'm stalling. I know I'm stalling." What an early visitor finds in each place is written in 14, section 3: always something small and true, never a wall, never him.
- **He puts things back.** A tool dropped more than 25 m away hangs on its hook again after 90 s out of sight, or stands one step nearer to where it is needed. The diesel can waits at the generator door, handle toward the player. Nothing that is needed can be lost.
- The flashlight never goes fully dead. At 0% the phone keeps a dim 5% reserve that does not freeze mannequins beyond 3 m.
- 4 min without progress: the objective text repeats with one more concrete noun.
- Mannequins path around barricades. The third time you slam a door on Peeky, he opens it. Slowly.
- Mannequins do not search. They stand where they last saw you, and that is where they are when you come out.

### 0.8 Difficulty

| | Viewer | Creator | Lost |
|---|---|---|---|
| Help | Task list + marker | Task list | Nothing |
| Peeky dwell | 1.0 s | 0.6 s | 0.4 s |
| Active mannequins | 2 | 4 | 6 |
| Pose dead zone (mouse / stick) | 10 px / 0.25 | 3 px / 0.15 | 3 px / 0.15, two tells instead of three |
| Battery drain | 50% | 100% | 130% |
| Checkpoints | All | All | Every second one |
| Catches in Ch. 5 before he wakes on plinth 8 | 5 | 3 | 2 |
| Repairs he undoes | the four of the story | the four of the story | the four, and one switch more per chapter |
| A vacuum under your feet | a stumble | a fall, 1.2 s, and noise | the same; while something hunts you within 4 m it counts as caught |

**The four undoings of the story** (same for everybody, always seen or announced, never a repair minigame twice): the battery sinks (c2.10), a hand switches A off (c4.05), the motor lies dismantled (c4.08), and every early try at the shutter winds itself back (c2.21 on). **The extra ones on Lost** are single switches, set back in five seconds, and he is heard doing it: Ch. 2, circuit A is dark again when he leaves the cinema (c2.10; the switch lies on his way to the stairs); Ch. 3, the pressure valve stands a quarter lower after his first try at the starter (c3.07); Ch. 4, one of the two lit sections of c4.05 goes dark halfway. They never touch the only light on a route.

Always available: hold/toggle for every hold, rhythm assist, reduced flicker, reduced sensitive content, `Blood` Full or Reduced (0.6), subtitles with speaker names and sound captions. Captions must carry the scrape and Peeky's steps, or deaf players cannot play. The sensor lamps (c2.22, c4.24) are readable without sound; the shoes and the walking lights have captions with a direction.

### 0.9 New ids and contract changes

- **Rooms, doors, hiding places:** 14, sections 2.2, 2.3 and 7.3, are complete enough to type in. This file adds no room. `tools/world/walk_night.py --docs` compares all of it with the plan: ids, places, order, minutes, goals, distances.
- **Anchors (new)**, all inside rooms of 14, storey x, z, yaw:

| Anchor | Place | For |
|---|---|---|
| `camp_sofa` G -19.6, 15.7, -90 · `camp_pit` F 3.4, -16, 0 · `camp_row` F -26.6, -20, 90 | where he sleeps | c1.09, c2.21, c5.21 |
| `shutter_panel` G -3, 22.9, 180 · `shutter_shaft` G -3.8, 22.9, 180 | UP, DOWN, dial; the shaft for the hand crank. West of the doors, so that the back is to the hall and the head to the steel. `panel_entrance` stays the breaker box it is | c2.21, c4.01, c5.01, c5.07 |
| `info_hook` G 7, 9.7, 0 | winding handle, torch cradle, walkie, map | c2.04 on |
| `exit_glass` F 32.9, 17, -90 | the note behind the wired glass | c2.02 |
| `wc_w_basin` G 15.7, 15.2, -90 · `wc_w_stall` G 15.54, 17.8, 180 | tap, cubicle | c2.22 |
| `gallery_rail` F 11, -7, 135 · `bench_charge` F 16.6, -10.6, 0 | the view; charging bench | c2.23 |
| `tv_cart_studio` B 9.2, -14.7, -90 · `tv_cart_archive` B -28, 20.4, 90 | the two televisions | c3.03, c3.04 |
| `dock_hoist` B 3.7, 22.9, 180 · `dock_can` B 4.1, 22.5, 180 · `trailer_crate_8` B 2.1, 34.6, 180 | chain, diesel, foam | c3.21 |
| `starter_wedge` B 21, -12.4, 0 | mannequin hand on the starter | c3.07 |
| `console_fuse` F 2.4, 18.8, 180 · `section_switches` F -0.6, 18.8, 180 | their DOWN button; WEST, EAST, UPPER, BELOW | c4.05 |
| `cinema_rear` F -14, -23.2, 0 | the held-open rear door | c4.06 |
| `home_entry` F -13, -28.4, 0 · `home_14` F -16.5, -36, 90 · `home_dining` F -27.5, -38.2, 180 · `home_landing` F -20.4, -35, 90 | Bellamy's Home | c4.21 |
| `ew_table` G 51.2, 8.8, 90 · `ew_mirror` G 41.7, -9, -90 · `ew_portraits` G 45.6, -10.4, 90 | his house | c4.23 |
| `park_wagon` B 61.5, 10.4, 32 · `park_ramp` B 46, 18.6, 180 · `park_vending` B 32.6, -2.3, 0 | Level P | c4.24 |
| `cat_chair_camp`, `cat_chair_bell`, `cat_chair_wc`, `cat_chair_fountain` on `cat_ring` and `cat_home` | his four chairs | c4.25 |
| `roof_edge` R 14, 14, 180 · `roof_seat` R 10.6, 4.4, 180 | supper, one bar | c4.09, c4.10 |

- The other new anchors named under **Where** (`trailer_mid`, `play_tunnel`, `salon_book`, `roof_signal` and so on) are in the plan with their numbers: `docs/tech/mall-plan.md`, section 4.
- **Plinths (14):** `pose_doors` (the empty eighth beside the front doors, from c5.21 on) and `pose_home`.
- **Services, new:** "he puts things back" (0.7); one handler per panel for the whole night; the shutter dial (0 to 140, 40 turns of slack, `140 = 100%`); movement lamps (toilets, corridor buttons, Level P); lamps he switches off in an order (Home); memory of hiding kinds, the occupied twin, places marked OCCUPIED (0.17); `MoveTheShop(source, target)` for 0.12.
- **Sets:** only `bedroom` is needed. *Viral*, *The Red Light*, the supper and the false morning all reuse it from the webcam angle. The kitchen is light and sound under a door, the police are voices over an evidence player.
- **Gaze:** 0.2 replaces the frustum test for mannequins and the "on screen" test for Peeky.
- **`CameraHolder` reflections:** second playthrough only, not first-run Ch. 1.
- **`UI.Fake`:** only `"ending"` is used, once. Never fake a crash, a dead save, a disconnect or an OS prompt.
- **Stopping a recording:** [Film] must also stop the camera in third-person and webcam views.
- **`FogGlass`:** breath belongs to Danny only. Peeky's smile is drawn into dust or into Danny's own fog, with `breath 0` on his side.
- **Actors:** guard and two officers are shopper rigs with a cap and a flashlight, always backlit. No faces.

### 0.10 Default second playthrough (NG+)

- c0.02 shows **12 views, 2 unique**, then one more per finished run. Danny: "Twelve. Huh. Somebody new."
- Danny recalls what *you* did, one line per chapter at most: "Weird question. Did we already do the burger?" / "Not the closet. I don't know why. Just not the closet." The closet line is played in c4.21, in front of the closet of room 14.
- A tall yellow shape stands at the camera's position in some reflections. In one mirror, `restroom_mirror`, there is no shape at all. Both theories stay alive.
- A second set of footsteps trails Danny by half a step in Ch. 1.
- Listened-to voicemails are skippable. Wire layouts, the odd mannequin and the occupied hiding place reshuffle.

### 0.11 Jumpscare budget: five, total

c2.05 (it's beside you) · c3.02 (the 61st) · c3.09 (hand on your chin) · c4.02 (every TV shows him) · c5.01 (at the crank). Each needs 40 s of quiet or laughter before it. Anything else that makes players scream must earn it. The eleven beats that came with 14 add none.

### 0.12 He is the one who moves the shop

The boss of this game is a shop-window mannequin inside the mall's old mascot suit. He arranges people. He does not need to run, and for most of the night he does not.

**His sign** is always the same, so that the player can learn cause and effect: *the lens motor whirs, and it is not turned to you. Then one scrape, somewhere else.* Whir at you: he sees you. Whir away from you: he has just moved something.

| What he moves | How the player learns it | Where it matters |
|---|---|---|
| Mannequins in windows | c2.08: behind the glass he raises his left arm like a window dresser and looks past the player. When the player looks back at the figure on the walkway, its left arm is up | c2.10: whir from window to window, one figure less in each. c4.03: four go into the toy shop as Danny comes out |
| The sixty from the basement | c3.02: they stand in the store | c4.05: on camera the store is empty. c4.06: sixty backs of heads in the cinema, two floors up |
| Toys | c2.04: the one doll that belongs to nobody | c4.03: a floor full of wind-ups that was bare at midnight |
| Screens and vacuums | c4.02: the whir comes out of a TV speaker, twelve screens wake, and three robot vacuums leave their chargers | c4.02 again: they cross the path so that he falls. c5.02: they cross the lap |
| Lamps | c2.22: he switches the toilet lamp on by walking under it | c4.21: he puts out the house, room by room. c4.24: his lamps come toward yours |
| Repairs | c2.21: the dial runs back to 0 | c4.01, c4.05, c4.08: each time the player is closest to getting out |
| Danny | c3.09: a finger under the chin | c5.05: `8 / DANNY` |

**Nearer the exit, busier hands.** The four undoings of 0.8 sit where hope is highest: three circuits on (minute 67), the button works (106), their button is gone (117), the shutter rises (132). In c5.01, when he does *not* undo it, that is the scare.

**What he is, in clues.** Nobody ever says it. A player who misses all of them has missed nothing he needs.

| Beat | Clue |
|---|---|
| c1.02 | the hug: a hollow knock when Danny's knuckles meet the chest; hands of cool lacquer; the walk already half a beat late |
| c2.05 | a pale hand on a hanger that still swings |
| c2.22 | dark worn shoes, empty folds of fur above them, no weight in the step |
| c2.08 | Danny's breath fogs the pane. The face pressed to the other side of it leaves no mark |
| c3.21 | eight crates of window figures; seven are full, and he packs himself last |
| c3.09 | up close, the seam at the wrist |
| c4.04, c4.05 | a flake of old nail varnish on DOWN; the hand on camera 2 has a chip in the same nail |
| c4.23 | through the sheet: he threads a needle and mends the smile. Where the fur has torn at the waist there is a seam, not skin |
| c4.25 | his four chairs; the paper cups of popcorn are full. He buys it and does not eat |
| c5.01 | the head seam tears on the steel shutter. For less than a second, in a strip of blue light, a painted mannequin face with Sam's likeness, the eyes lowered. He covers it with his palm |
| c5.04 | fallen yellow fur on the chapel floor, with candle wax on it. He has sat here too |
| c5.05 | the tear is closed with a safety pin |

### 0.13 Closing time, and why each place can be entered

The day ends the way malls close (08, section 2), and the player hears it in this order: last-hour music and announcements, tills cashed up, chairs on tables, some grilles half down (c1.07); shop by shop lights off, grille, key; Gary's round, his whistle, the toilets checked, the escalators stopped with the key switch; main circuit off row by row, night circuit on, ventilation down to a murmur; the front shutter, twenty-five seconds on DOWN; one car leaving (c1.08).

| Place | How it stands at night, and the visible reason | Why he goes in |
|---|---|---|
| Front doors | steel shutter down inside the glass; UP is dead; dial at 0; HAND WINDING 140 TURNS | the bus home (c2.21), and four more times |
| Emergency exit | the only no: chained outside for the handover, note readable through the wired glass | c2.02 |
| Information desk | open, as always; things hang on hooks | the list and the light (c2.04) |
| Toy Kingdom | grille wound down by hand, its motor died in spring; rear door ajar | a small voice (c2.04) |
| Bellamy's | grille left a metre up: Gary's habit of thirty-two years | A is light (c2.05) |
| Toilets | never closed; the lamp runs on circuit A and on movement | a small room with a door (c2.22) |
| Playhouse | grille stuck a metre above the floor, taped note DON'T FORCE IT | the way to the arcade (c2.07) |
| Galaxy Arcade | grille down, dark; it rolls up with its own circuit | nine percent battery (c2.07) |
| Cinema | foyer open: the last screening ended after the shops; the cleaning cart is still in the doorway | C, the last one (c2.09) |
| Food court | seats open, chairs up, every counter shuttered | the way round |
| Service stairs, basement | staff areas: open, unlit, no signs for shoppers | the engine coughs (c2.10) |
| Store, studio, archive, dock | work rooms nobody ever bothered to shut | the engine, a socket, diesel, applause (Ch. 3) |
| VoltHouse | its grille finishes the movement it began at closing time once the engine runs; a vacuum under the edge keeps sending it up again | who is up there? (c4.02) |
| Security | door ajar, he left in a hurry on the last day | somebody holds DOWN (c4.04) |
| Bellamy's Home | open showroom above the shop, one entry from the rear corridor | the short way is full (c4.21) |
| East Wing | plain site door in a hoarding, SEE YOU IN SPRING 2020! By day a contractor walks through it with boards | he lives here (c4.23) |
| Level P | parking under the wing; ramp walled up in 2019 | he has a car, so there is a road (c4.24) |
| Above, roof | the lift's blank, most worn button | it is where he goes (c4.25) |
| Vacant units, management, meters | papered glass, no handle, no prompt, no line | never |

**No screen, sign or line says "locked".** `ui_world_locked` is not used in the world.

### 0.14 The phone, and what works since when

| Since | Bars | Calls and texts | Stream, chat, voicemail | Light and battery | Why |
|---|---|---|---|---|---|
| Day, c1.01 to c1.11 | three | everything works; Mom calls in c1.07 | the camera streams through it | full | the in-building repeater hangs on `main` |
| c1.12 to c2.07 | No service | `Not delivered`, `Call failed`. 911 connects once, over whatever network answers (c2.02). Voicemails come in as sound files | `Merryfield_Guest` on its own small battery: enough for one viewer | the phone is his lamp; about 9% in c2.07 | the repeater died with `main` |
| c2.07 to c4.09 | No service | as before | strong: the Wi-Fi box hangs on circuit B | charging bench at the arcade: 40%. Down in the basement it sinks to 6% (c3.01 to c3.03); the television cart charges it | circuit B, later the engine |
| c4.10, on the roof | **one bar** | voicemail 5 comes in, and one text goes out | still live | clock 3:12, and it stays 3:12 | open sky |
| from the roof to the end | No service, but the icon has changed: **Wi-Fi calling** | calls can come in: she rings in c5.05. Calling her ends in her greeting | the count may fall to 0 | cracked in c5.03, still lit | with that one bar the phone finished a setup it had been asking for since 2023. Nobody explains it |

In the 1996 rooms and on tapes the phone does not exist. In the chapel, during tape 6 and on the roof with voicemail 5 it cannot film.

### 0.15 "Why doesn't he just...?" Each answered once

| Question | Where | How the world answers |
|---|---|---|
| leave by the fire exit? | c2.02 | a chain on the outside, the contractor's note behind the glass |
| pull the fire alarm? | c2.02 | the red pull station wears a plastic bag: OUT OF SERVICE, same contractor. The system is in handover |
| call somebody? | c2.02 | he does. "Sir, the alarm company shows that building as empty." |
| go out the front? | c2.21 | steel, a dead button, and a hundred and forty turns that turn themselves back |
| break the front glass? | c2.21, c5.07 | it is behind the steel until the last minute, and laminated |
| switch on the lights? | c2.04, c2.05 | that is the first thing he does |
| ask the guard? | c1.08, c4.04 | Gary went home; one hears his car. The phone on his desk still takes calls and passes them on to his kitchen (09, *The Red Light*), but it makes none: outgoing service ended yesterday, says the bill beside it |
| go out through the dock? | c3.21 | a trailer stands in the door, tight, in a tunnel |
| wait for morning? | c3.21 | COLLECTION 15 JUNE 0900. COMPLETE SET ONLY |
| stay hidden until then? | c2.95, c4.21 | he can. After the third time somebody else sits in his place |
| hold UP longer than they hold DOWN? | c4.01 | he tries. The gap never passes twenty centimeters |
| shout to the police? | c4.07 | he can. It is the worst moment to move |
| take the car? | c4.24 | the ramp has been a wall since 2019 |
| climb down from the roof? | c4.09 | twelve meters; the ladder went in 2019, four bolts are left |
| stay on the roof? | c4.10 | she is coming, or he said he was fine, or it needs an ending. One of three, and all of them are downstairs |

### 0.16 Fear belongs to its place

Every place has its own ordinary object. Three steps, always in this order: harmless by daylight, slightly different, then **different while the player is watching**. Never more than one wrong thing per room.

| Place | Harmless | Slightly different | While you watch |
|---|---|---|---|
| Danny's room, **the closet** | c0.02: it never quite shuts, a jacket hangs inside | c4.08: in the false home it is shut | c4.21: the same closet in room 14. The hanger inside turns once and hangs still |
| Bellamy's, **coats and curtains** | c1.21: a boy hides in them | c2.05: a hanger still swings, a hand lies on it; feet under a curtain | c4.07: Danny is one of the figures, and the reflection of the window looks the same with him in it |
| Toy Kingdom, **the doll** | c1.05: a full shop, her shelf by the till | c2.04: every shelf bare, and she faces the door | c4.03: the shelves are bare again and the floor is full. The toy nearest to him winds itself down, looks up, claps once |
| VoltHouse, **screens and vacuums** | c1.09: a vacuum bumps his shoe, he bows to it | c4.02: all chargers empty, all screens warm | c4.02: he raises an arm. The Danny on the screen does it half a second late. On the last screen he does it first |
| Playhouse and arcade, **balls and tunnels** | c1.09: he jumps in | c2.07: the balls settle after he has stopped moving | c2.08: behind the glass, somebody stands where he crawled seven minutes ago |
| Cinema, **the seats** | c1.03 to c1.06: the last screening lets out | c2.09: one seat is down | c4.06: in the dark between two reels, sixty heads turn. Then they look at the film again |
| Food court, coffee, **the set table** | c1.03: a tray, a card for Linda | c2.21: his bed turned down, the bottle within reach | c4.23: a table for eight. The chair at his plate is drawn back a hand's width further than before he sat behind the sheet |
| Toilets, **the lamp** | c1.08: it forgets Gary, who waves at it | c2.22: it goes out when he keeps still | c2.22: it comes on again, for somebody else |
| Corridors, basement, **crates and timers** | c1.03 to c1.06: a rack rolls through a swinging door | c3.01: the bulb, and a figure nearer each time | c3.21: the foam in the open crate has straps for a backpack. He is wearing the backpack |
| Studio, **the window** | c0.01: a crowd that loves him | c3.03: seven plinths, one clean footprint | c5.05: the light on plinth 8 warms up while he reads his name on it |
| Chapel, **the angel with covered eyes** | c1.06: seen through the glass floor, very small | c3.05: a second candle, with an *N* in the wax | c5.04: her hands are lowered and her eyes are carved shut. The flame beside him leans aside and stands up again, as if somebody had sat down. Nothing else, no sound. It is not a threat, and it is the one thing tonight he does not make a joke about |
| Bellamy's Home, **made beds** | c1.21: "That's my desk." | c4.05: calm and lit on the monitor | c4.21: lamps go out behind him in the order in which children are put to bed |
| East Wing, **dust sheets** | c1.03 to c1.06: a hoarding, a man with boards | c4.23: the floor is swept, the plants are watered | c4.23: one sheet at the table breathes in when he breathes in. It is the draft of the door. It is nearly certainly the draft |
| Level P, **your own lamp** | c1.01: DON'T LOSE YOUR TICKET! | c4.05: on a monitor, one car, washed | c4.24: a bay lights up at the far end. Then the next one |
| Above, **the chair** | c1.01: dust falls from a tile in take two | c2.04, c4.04: steps overhead | c4.25: his chair over your bed. The popcorn in the cup is still settling |

Two corrections to habit: toys and figures never move while they are looked at, so "while you watch" is a light, a hanger, a reflection, a cup, a head in a dark frame. And there is **no mirror scare** anywhere in the first run; mirrors show what mirrors show.

### 0.17 Hiding

All rules, kinds and places: 14, section 7. What a beat must respect:
1. Inside there is always something to do: watch, breathe, choose the moment. Never only wait.
2. Where something hunts there is a near, poor place and a better one further away. Entering makes a noise. Climbing in while he sees you is not hiding.
3. The end is told by his feet, never by a timer: three steps away, a door, quiet, the fourth note.
4. Nothing kills in the first second. He listens, leans in, and only then opens. Whoever hides gets to know him: what one sees him do is always a kindness.
5. **He learns kinds, not places.** First use with a hunter near: he looks elsewhere. Second: he touches it from outside, three hummed notes. Third: he looks into this kind first, slowly, with time to leave. Each use of another kind takes one step back.
6. **In c4.21 the favourite kind is occupied**, visible from four meters, by somebody in Danny's own posture. It does nothing. It was there first.
7. Places marked OCCUPIED (c2.95) stay outside all of this.
8. From c5.02 on hiding means staying: he sits down outside and waits.

| Stage | What hiding is |
|---|---|
| c1.21 | a game, explained by a child: "I saw your shoes." "The hangers were talking." "You breathe really loud." |
| c1.08 | a small lie to a kind man |
| c2.22 | a cubicle that works |
| c3.07 | something one does between two tasks |
| c4.21 | taken |
| c4.25 | a chair stood above every one of them |
| c5.02 | a decision |

### 0.18 What he does for you

The kindnesses in order. Each is small, exact and could have an ordinary reason. Danny finds the reason himself until c4.05.

c1.02 holds the hug a beat longer · c1.10 a fallen cone stands again · c2.21 the bed turned down, bottle label to the front · c2.21 on: he winds the shutter back, because it was closed · c2.22 turns off the tap, folds a towel, lays out a plaster · c2.08 shows the figure how to stand · c2.10 leaves the hand lamp burning in the hoist · c3.03 rolls the television to where Danny will pass · c3.21 has cut foam so that nothing will press · c3.09 lifts his chin · c4.05 pats the panel after switching it off · c4.06 stacks the carpet rolls by size, so that the door can open · c4.21 tucks in his sleeve · c4.07 steadies him by the shoulder · c4.08 carries him away from the door, puts the handle back, ties the wires with yellow thread · c4.22 lays the eighth plate · c4.23 copies his name into the book · c5.21 packs his bag and winds the mouse · c5.02 straightens the curtain and sits down to wait · c5.07 has left the dial at 42.

### 0.19 Rhythm

- **About eighty to twenty.** Of 138 minutes between the first dark (c2.01) and the last door, 30.5 have something after the player that can end the run: 22 percent. The rest is watching, working, listening and being looked after. The minute table is in 9.7.
- **Five chases, five rules, each ends at a place and not in a cut.** The way out is visible before it starts, leads through known rooms, and offers one left or right at least. Rooms with a single door never hold a hunt that can end a run.

| Beat | Kind | What decides it | Ends at |
|---|---|---|---|
| c2.07 | noise: they come to the loudest cabinet | which light you leave on | the gallery rail |
| c2.10 | slow: they walk only behind your back | not running | the stairs down |
| c4.06 | a full house: heads turn in the dark frames | moving in the bright pictures only | the rear door |
| c4.24 | light: lamps show where everybody is | standing still long enough | a lift with a second door |
| c5.02 | the whole lap, everything learned, once | hands and feet that know the way | the glass |

- **Real rests** (tension 3 or lower, nothing can happen, the fourth note may sound): c2.03, c2.23, c3.03, c3.05, c3.11, c4.04, c4.22, c4.09, c5.04. The cinema of c2.09 looks like one, and nobody tells the player that it is.
- After every hunt at least 90 seconds pass before anything else is wrong. After c4.24 it is nine and a half minutes.
- Longest stretch without a rest: 18.5 minutes in Chapter 2, 17.5 in Chapter 4.
- Never the same kind of activity twice in a row. After minute 75 no new button is taught; what is new are places and meanings.

---

## 1. Chapter 0: "11 Views"

*Chapters 0 and 1 are coded (`Story/Chapters/Ch0.cs`, `Ch1.*.cs`). Ids, completion conditions and order below describe the code. What changes here is place, look and reason. Everything that would need new logic is collected in 9.9 and is not assumed anywhere in this chapter.*

### c0.01_cold_open
- **Where:** `studio_pedestal`, looking out of `studio_window`. First person. No title, no date
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 50 s pass. Cannot fail
- **Enemy:** none. **Light:** Flashback1996, noon-bright stage light, dropping to one spot at 0:35. **Sound:** Flashback jingle, big happy applause
- **Mind:** "What is this?" No belief yet, only the wish to be good at it
- **Place and look:** a shop window built for people, seen from inside: warm lamps in the face, behind them rows of faces half in the dark. A real local TV evening in 1996, a little too much make-up in the air. Two hands on our shoulders; one nail is chipped
- **Beat by beat:** A warm voice, Ricky's: "Don't move, sweetheart. You're doing great." Flinch and the crowd goes "Awww!" Hold still and they cheer. At 0:35 the lights go out in rows, from the back toward us, and the applause thins to one pair of hands. A white porcelain hand flattens on the glass. A red dot reflects in it. HUD: `1 watching`. Something breathes in. Hard cut
- **Side route:** look away from the crowd. It is counted (`night_refusals`) and never mentioned
- **Three players:** the careful one holds still · the reckless one tests it at once · the streaming one looks for the camera
- **Hides:** none. **Item / step:** standing still 1
- **Expect:** "Where's the menu?" **Counter:** they're already playing, and already obeying
- **Idle:** idling is the correct play. The crowd loves you for it
- **NG+:** your name tag reads 8, not 7. **Difficulty:** none
- **CP:** no | **Min:** 1.0 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 5

### c0.02_refresh
- **Where:** set `bedroom`, webcam view of Danny at his desk, lit by the monitor
- **Do:** click Refresh, read comments, scroll
- **Objective:** none on screen
- **Done:** three refreshes and one comment opened
- **Enemy:** none. **Light:** bedroom practicals, warm line under the door. **Sound:** PC fan, dishes far off
- **Mind:** at home, and a little sorry for him
- **Place and look:** late afternoon in a room that has not changed since he was fifteen: desk lamp with a click, a closet with slats that never quite shuts, a jacket inside it, a shelf with space on it. Everything touchable here comes back in c4.21, on a showroom floor, with a price tag
- **Beat by beat:** Mom knocks *first*: "Pot roast's almost done. It's the fourteenth, honey." Danny, not turning: "Five minutes!" Then the refreshes: 11. 11. 11. After 60 s clear of her voice, the comment lands: `user_4471829: watched it 4 times. you looked tired at 6:12`. Danny: "Okay. That guy's gonna kill me someday." The analytics page is cut off right below **Views: 11**. He never scrolls down. On the monitor: a Post-it, "EAT. —Mom". On the desk: a photo dated 06/14
- **Side route:** click the lamp; look at the closet long enough and one hanger moves, once
- **Three players:** reads everything · refreshes like mad · reads the comments aloud
- **Hides:** the closet is shown, not offered. **Item / step:** watching 1; the phone
- **Expect:** "Ha, stalker." **Counter:** they file the account under *threat* themselves
- **Idle:** Danny refreshes by himself, sadder each time
- **NG+:** 12 views, 2 unique. Collected dolls sit on the shelf. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 1

### c0.03_go_live
- **Where:** set `bedroom`
- **Do:** open phone, browse two albums, pick up three things, choose a stream title
- **Objective:** "Pack your bag"
- **Done:** camera, power bank and auto-follow rig are in the bag and `Go Live` is set
- **Enemy:** none. **Light:** as before. **Sound:** rival video, "24 HOURS IN A SUPERSTORE", 2.1M views, tinny
- **Mind:** "Let's go already."
- **Place and look:** a blue backpack on the bed; three things to go in. The jacket stays on its hook, because it is June
- **Beat by beat:** Albums: "Thumbnails", "Food (rejected)", and **Normal**, behind four digits. The rig goes in **still in its shrink-wrap**; nobody mentions it. Three title options, all bad. Danny: "It's not a cry for help. It's *content*." Mom, through the door: "Danny? It's getting cold." His sleeve is tugged down over his wrist. That is all we ever show
- **Side route:** the album with four digits, his own secret and no door
- **Three players:** tries the album · clicks Go Live · reads all stream titles aloud
- **Hides:** none. **Item / step:** camera, power bank with her sticky note, the rig. The only inventory rule of the game: hands and one small bag
- **Expect:** they try the album code. **Counter:** a wrong code gives "Nope." The date on the photo opens it already for anyone sharp; most find it in Ch. 4
- **Idle:** Mom's light under the door goes off after 90 s, then on again
- **NG+:** title choices include one they've earned from an ending. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 2

**Chapter 0 total: 5.5 min**

---

## 2. Chapter 1: "Recording"

Third person with a REC frame. The camera sits about 2.7 m up, looking slightly down, half a beat late. Players will complain about it. They'll understand it in the epilogue.

**What the day is for.** Every rule of the night is taught here by somebody friendly, and every frightening object is seen once being harmless (0.16). The mall is on its last day after thirty-four years: warm, busy, a little tacky, half the shelves on sale. Realistic light: skylight, cove light in the concourse, ceiling troffers in the shops, each shop its own color.

### c1.01_intro_takes
- **Where:** `spawn_main` to `atrium_center`. Beside the way: `main_doors`
- **Do:** go, film start/stop, choose
- **Objective:** "Film the intro"
- **Done:** three takes shot and [Film] pressed on "Okay, cut."
- **Enemy:** none. **Light:** Open, 17:40, low sun through the entrance. **Sound:** MallDay, crowd, fountain
- **Mind:** fun
- **Place and look:** the fountain hall under the glass roof. In every take, behind him and unremarked: the green exit sign upstairs, the hoarding of the East Wing with SEE YOU IN SPRING 2020!, and a small boy who wants to be in the picture. At the entrance a ticket machine for the car park, DON'T LOSE YOUR TICKET! He came by bus
- **Beat by beat:** Take 1, a kid photobombs. Take 2, Danny forgets the word "mall." Take 3 lands: "Hey! It's Danny, and... I'm here!" He explains once: "We're live, and it's all going on the card too, so even if nobody shows up, I still have to watch it." Then "Okay, cut." The player presses [Film]. Black screen, audio only, four seconds: "...God, this is so stupid." Picture returns and he's smiling
- **Side route:** a slow walk round the fountain first: information desk, photo booth, the mascot's statue
- **Three players:** one good take · jokes · "One for safety."
- **Hides:** none. **Item / step:** watching 1; [Film] stops the picture
- **Expect:** they laugh. **Counter:** the four seconds of black are the real character introduction, and they teach that [Film] *stops* the picture
- **Idle:** Danny stage-whispers, "That's... that's your cue." If they never press, he cuts it himself
- **NG+:** take 2, he forgets a different word, then looks at us: "You'd remember, right?" **Difficulty:** none
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.8 | **Hunted:** 0 | **Tension:** 1

### c1.02_mascot_selfie
- **Where:** `peeky_statue`, `peeky_selfie`. Beside the way: `bench_w`
- **Do:** frame the mascot, choose a pose
- **Objective:** "Get a selfie with Peeky"
- **Done:** photo taken
- **Enemy:** Peeky, tame. Smile seam closed, REC light off. **Light:** Open. **Sound:** MallDay; soft worn shoes, a creak of foam
- **Mind:** "Aw."
- **Place and look:** beside his own statue stands a real walk-around costume, thirty years old, dull ochre, matted where children hugged it. By daylight one thinks: a guy in an old suit, and he is good at it. He stands half under the gallery, the late skylight on one side of him only, so that grease and flattened pile stay visible (05, section 8). The hands are cool and smooth, like the hands in the shop windows, and nobody says so
- **Beat by beat:** Keep him centered and he waddles closer. Look away and he sulks off. Danny: "Dude, he only comes over if you look at him. He's literally a cat." Pick one of three poses. He hugs Danny and holds on one beat too long. A mom pulls her kid along; the kid waves at a spot *behind* the camera
- **Side route:** the boy's cap lies on the floor (09, `night_returns`; see 9.9)
- **Three players:** waves back · hugs · films
- **Hides:** none. **Item / step:** the second gaze rule, taught for free
- **Expect:** "Aw." **Counter:** Peeky's whole rule in daylight. Ch. 4 pays it off: `MASCOT: position eliminated 1997`
- **Idle:** he sits by the statue and waits, visibly sad
- **NG+:** the hug is one beat longer. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 2

> **c1.03 to c1.06:** any **two** are required, in any order. Each secretly trains a later system. Objective header: "Get two more bits". The mall closes 14 minutes after c1.01 regardless; if short, Danny says, "Cool, so the video is just me standing here. Love that for me." Round them, once each: a clothes rack that rolls by itself through a swinging door behind the shops (somebody is pushing it), a contractor carrying boards through the plain door in the East Wing hoarding, the last screening letting out of the cinema.

### c1.03_giant_burger
- **Where:** `food_counter`, `food_table`
- **Do:** hold and release on rhythm (trains Breathe)
- **Objective:** "Eat the Merryfield Monster"
- **Done:** 12 good bites, or 3 fails
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, food court chatter, crowd chant
- **Mind:** freedom with a time limit
- **Place and look:** the last counter still serving; on the way up the crowd comes the other way, bags on both arms, and around him the chairs already go up on the empty tables. A farewell card for Linda goes round and he signs it
- **Beat by beat:** Halfway through, mouth full: "I wish I'd never done this." Tables around him start clapping. Either result counts
- **Side route:** sign the card and read the other names. **Three players:** chews slowly · bets on himself · plays to the tables
- **Hides:** none. **Item / step:** breathing in rhythm
- **Expect:** goofy break. **Counter:** that exact line comes back in three endings
- **Idle:** the timer runs out and he fails, proudly
- **NG+:** "Weird question. Did we already do the burger?" **Difficulty:** default rhythm window
- **CP:** no | **Min:** 2.25 (pick) | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

### c1.04_mannequin_contest
- **Where:** `bellamys_door`, `bellamys_window_r`, `pedestal_8`
- **Do:** hold still for 15 s (trains Pose)
- **Objective:** "Out-stare a mannequin"
- **Done:** 15 s without input, two attempts allowed
- **Enemy:** none, a plain prop. **Light:** Open. **Sound:** MallDay, narrowing to one speaker
- **Mind:** wants to win against furniture
- **Place and look:** Bellamy's window, seven figures from the nineties with painted eyes, real clothes, EVERYTHING MUST GO. What disturbs is posture: people who have just stopped talking
- **Beat by beat:** Danny commentates with his lips shut. At 12 s chat says `he blinked`. Danny: "I didn't blink." Chat: `not you`. Foot tags read 1 to 7. The last plinth, 8, is empty. "Guess somebody called in sick."
- **Side route:** read the seven tags. **Three players:** wins the first time · laughs and loses · lets the chat judge
- **Hides:** none. **Item / step:** standing still 1, for fun
- **Expect:** eyes glued to the mannequin. **Counter:** it never moves. Not today
- **Idle:** idling wins. "Undefeated."
- **NG+:** it's posed the way you last died. **Difficulty:** default dead zone
- **CP:** no | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.05_free_play
- **Where:** `arcade_door`, `arcade_cabinet`, `panel_arcade`
- **Do:** Breakers minigame, easy (trains c2.07)
- **Objective:** "Get the cabinet running"
- **Done:** power routed to one cabinet, one round played
- **Enemy:** none. **Light:** Open. **Sound:** arcade wash
- **Mind:** "I can do that."
- **Place and look:** an arcade on its last day with one manager for forty machines. The board can't carry everything at once, says a sign, and it has said so since 1994
- **Beat by beat:** The arcade can't run everything at once. Kill two cabinets to wake the third. A high-score table: every slot reads `SAM`
- **Side route:** the claw, doll D02. **Three players:** does the sum · flips and hopes · plays the loudest game
- **Hides:** none. **Item / step:** circuits 1: a reset at panel B
- **Expect:** easy win. **Counter:** they now know this panel, and SAM's name
- **Idle:** an attract screen says `NOBODY'S PLAYING`
- **NG+:** the top score is now `YOU`. **Difficulty:** default
- **CP:** no | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.06_glass_floor
- **Where:** `atrium_glass`, looking down at `chapel_center`
- **Do:** crouch, line up a shot
- **Objective:** "Film the glass floor"
- **Done:** framed for 4 s
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, muffled near the glass
- **Mind:** "Huh. That's actually nice."
- **Place and look:** a glass floor under the fountain hall, steel beams under it, and five meters below a small chapel with one candle and an angel that covers its eyes
- **Beat by beat:** A brass plaque: the mall was built over a small chapel and kept it. Danny lies face down on the glass. "People throw coins on it. Like, *at* a church." One candle is lit below
- **Side route:** a coin of his own. **Three players:** reads the plaque · stamps on the glass · films a kid's hand next to his
- **Hides:** none. **Item / step:** a landmark, seen from the wrong side
- **Expect:** pretty, slightly eerie. **Counter:** plants the landmark for c3.05 and c5.03
- **Idle:** a kid lies down next to Danny and also stares
- **NG+:** the candle is already out. **Difficulty:** none
- **CP:** no | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.07_dinners_ready
- **Where:** wherever the last bit ends, then free. `main_doors` is live. Beside the way: `wc_lobby`
- **Do:** answer the phone, then choose with your feet
- **Objective:** "Find a place to hide before closing." The exit is never mentioned
- **Done:** player enters `hide_photo_booth`, or leaves (as coded: *Dinner*)
- **Enemy:** none. **Light:** Open, sunset through the entrance. **Sound:** Mom, one soft piano line, then MallClosing
- **Mind:** a warm sting
- **Place and look:** 20:25. The last families leave, tills are cashed up, chairs go onto tables, a grille here and there is already half down. The front doors simply work. Outside, on the handle, hangs an open chain with a paper tag from the contractor who takes the building over tomorrow: HANDOVER. CHAIN AFTER LAST PERSON OUT
- **Beat by beat:** "Hey. It's ready." "Mom, I'm kind of working." "Where are you?" "Merryfield." "...Huh. I never liked that place." "Don't come down here, okay? Promise me. It's embarrassing." "I promise. I'll wait for you." At the doors, first push: "I mean... I could just go home. Nobody'd even know." A **second** deliberate push goes home
- **Side route:** read the tag on the chain. **Three players:** stays on the line · hangs up on her after the first sentence · turns the call into a bit
- **Hides:** none yet; the booth is where this beat leads. **Item / step:** calling for help 1. Staying on the line to the end counts (`night_answers`)
- **Expect:** "Wait, can I actually leave?" **Counter:** yes
- **Idle:** the crowd thins to nobody around you
- **NG+:** the doors are propped open. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 3

### c1.08_closing_time
- **Where:** `hide_photo_booth` at `photo_booth_inside`. Beside the way: `coffee_counter`
- **Do:** hide, hold breath
- **Objective:** "Stay hidden until the guard leaves"
- **Done:** guard gone (90 s cap)
- **Enemy:** Gary, a flashlight and a whistle. If he sees you he sighs, "Kid. Come on," and it resets 20 s. **Light:** Open → ClosedNight, zone by zone, then night circuit. **Sound:** MallClosing, slowing down; grilles, keys, chairs, ventilation dropping
- **Mind:** afraid of being caught. A pleasant fear
- **Place and look:** from the booth one hears a mall being closed properly: shop by shop, light, grille, key. He stops the escalators with the key switch. Far off, in the toilets, he waves an arm at a forgetful lamp: "I'm still in here!" At Toy Kingdom he winds the grille down by hand, because its motor died in spring: "Front one's a hundred and forty. Did it once, in '09. Couldn't lift my coffee for a week." The handle goes back on its hook at the information desk. Bellamy's grille stays a meter up, thirty-two years' habit. Last the front shutter, inside the glass: a thumb on DOWN for twenty-five seconds. A car starts, tail lights cross the ceiling
- **Beat by beat:** PA: "Attention, shoppers. Merryfield Mall is now closed. Not for the night. Just... closed. Thank you for thirty-four years." Lights go out in rows, the way they did in c0.01. The guard stops at the booth, straightens the curtain and leaves. The booth flashes. A strip drops: four photos of Danny. In the last one he isn't looking at the lens
- **Side route:** step out to him (`night_refusals`). **Three players:** holds the breath as he passes · peeks round the curtain · whispers to chat, and the phone lights the cloth: "Kid. Come on."
- **Hides:** `hide_coffee_sofa` (cover, poor, 16 m) · `hide_photo_booth` (booth, good, 1 m). **Item / step:** hiding 2; front shutter 1; light that notices you 1
- **Expect:** fear of getting caught. **Counter:** the guard is kind. The booth isn't
- **Idle:** he passes twice and leaves
- **NG+:** the fourth photo is empty. **Difficulty:** guard path length
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.5 | **Hunted:** 0 | **Tension:** 4

### c1.09_mall_is_yours
- **Where:** free order; in ours `info_desk` (PA mic), `atrium_glass` (sock slide), `camp_sofa` **(new)**, `cinema_popcorn`, `play_ballpit`. Beside the way: `arcade_door`, `home_14`
- **Do:** interact, throw, pick up, jump
- **Objective:** "Do whatever you want"
- **Done:** any 3 of 4 toys used
- **Enemy:** none. **Light:** ClosedNight: one fitting in six, exit signs, vending machines, a few shop windows on timers. Deep blue and beautiful. **Sound:** NightFun
- **Mind:** joy, then ownership
- **Place and look:** a closed mall with order in it: carts nested, wet-floor sign by the damp patch, the cleaning cart still in the cinema doorway, which is why the popcorn is warm. Escalators stand still. The playhouse grille has hung a meter off the floor for years, DON'T FORCE IT
- **Beat by beat:** The best five minutes of Danny's year. Count climbs 3 → 40 → 300. One deniable wrong detail: the `peeky_statue` faces the other way. `user_4471829: are you by yourself`
- **Side route:** look into every dark shop. **Three players:** picks the quiet corner · the ball pit · the cinema, for the thumbnail
- **Hides:** `hide_ballpit` (ball pit, good, 6 m) · `hide_slide` (box, good, 8 m), as toys. **Item / step:** the only place in the game the player has declared safe
- **Expect:** joy, then suspicion of the joy. **Counter:** nothing punishes it. We want them to miss this later
- **Idle:** Danny eats popcorn and looks genuinely happy
- **NG+:** the PA mic answers. **Difficulty:** none
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

### c1.10_scooter_run
- **Where:** `scooter_start`, `corridor_f_w`, `food_center`, `gallery_s`, `gallery_e`
- **Do:** ride, steer, knock over cones
- **Objective:** "Beat your best lap"
- **Done:** two laps
- **Enemy:** none. **Light:** ClosedNight. **Sound:** NightFun with a beat drop
- **Mind:** fast, loud, happy
- **Place and look:** the upper street from end to end: gallery, food court with chairs up, the glass roof overhead, the whole hall below. Cones from the maintenance bay
- **Beat by beat:** The loop is the upper half of the c5.02 chase in reverse. On lap 2 one cone has been put back upright (slot 1). Count passes 900. Danny can't stop smiling at the number
- **Side route:** a cone race in the food court. **Three players:** a clean lap · through the cones · talks all the way
- **Hides:** none. **Item / step:** the known way 1
- **Expect:** fun, one more lap. **Counter:** muscle memory for the finale
- **Idle:** the scooter's demo voice says "Low battery. Just like you!"
- **NG+:** a ghost scooter runs your last-run time. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.11_whos_filming
- **Where:** `gallery_s` down to `bellamys_window_l`. Beside the way: `bellamys_window_r`
- **Do:** go, film, press [Film] to cut
- **Objective:** "One more shot, then sleep"
- **Done:** the cut fails
- **Enemy:** none. **Light:** ClosedNight, window spots on their timer, nothing else. **Sound:** NightFun, detuning
- **Mind:** "One more, then bed."
- **Place and look:** Bellamy's window by its own light, seven figures. No. 7 has a hand half raised, at shoulder height, palm out
- **Beat by beat:** A mannequin's head is turned toward the glass. Danny makes a joke at it. Chat: `whos behind you` / `wait who's filming` / `tripod??` / `tripods dont walk lol`. Danny: "It's an auto-follow rig. Forty bucks. Do not buy it." Three seconds later the shot pans to follow him. No music, no comment. He says, "Okay, cut." The player presses [Film]. The REC light **stays on**. "...Huh."
- **Side route:** wave back at No. 7. **Three players:** says good night properly · hurries · asks for one more take
- **Hides:** `hide_rack_2` (rack, poor, 10 m) · `hide_photo_booth` (booth, good, 19 m); not needed. **Item / step:** watching 2
- **Expect:** "Who IS filming?" **Counter:** he gives an answer good enough to drop it. The answer is a lie they can check: the rig went in the bag in shrink-wrap
- **Idle:** the camera drifts closer to Danny on its own
- **NG+:** second footsteps and the reflection start here. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 4

### c1.12_eighty_four_percent
- **Where:** `atrium_center`
- **Do:** go, look
- **Objective:** none
- **Done:** camera dies
- **Enemy:** none. **Light:** ClosedNight → Blackout: the night circuit goes, exit signs stay on their batteries, very low. **Sound:** jingle down to one note, then nothing
- **Mind:** "Cut. I said cut."
- **Place and look:** from the entrance toward the fountain, section by section, the way it was closed at nine. One after another the vending machines stop humming. That is how one learns that they were humming
- **Beat by beat:** `user_4471829: i can see a door behind you`. Every shop light goes out in order, toward him. Battery icon: 84%. The picture dies anyway. Black. Breathing. "Hello?" We open our eyes in first person, and the camera is lying on the floor, facing us
- **Side route:** none. **Three players:** stands · runs · tells the viewers to relax
- **Hides:** none in time. **Item / step:** circuits 2: need them
- **Expect:** a jumpscare in the dark. **Counter:** none comes. We just moved into his head
- **Idle:** the lights take you anyway
- **NG+:** the camera isn't on the floor. **Difficulty:** none
- **CP:** no | **Min:** 1.5 | **Cut:** 0.8 | **Hunted:** 0 | **Tension:** 7

**Chapter 1 total: 24.5 min** with two bits, 26.5 with `c1.21` (9.9), about 31 with all four

---

## 3. Chapter 2: "Good Luck"

First person from here to the final door. New idea: they move when you don't look. *He* moves when you do.

**The chapter in one breath.** He wants to go home, finds every ordinary way of going home closed for an ordinary reason, and gives himself a list: *light. phone. front door. home.* Three circuits, three rooms, three ways of being afraid: a back turned, a noise too loud, a quiet too long. Each circuit gives something back to him personally: A is light, B is the phone, C is music, so that he need not hear his own shoes. The places open because he wants something in them.

### c2.01_first_person
- **Where:** `atrium_center`. Beside the way: `info_desk`
- **Do:** pick up phone, flashlight on, look around, breathe
- **Objective:** "Find your phone"
- **Done:** flashlight on, one breathing set finished
- **Enemy:** none. **Light:** Blackout, moonlight through the skylight, exit signs on batteries. **Sound:** no music. Room tone, his breath, a cooling lamp ticking
- **Mind:** the floor is gone. 900 has become 1. He wants somebody to say that it is still a video
- **Beat by beat:** 23:42. Stream reconnects on the phone over `Merryfield_Guest`; bars: No service. Count: 900... **1**. Danny: "Hey, one person. ...Hey." `user_4471829: why did you stop talking`, with `[E] Answer` under it. The dead camera can be picked up; its lens is fogged from the *outside*. It goes into the bag. In c4.09 its pouch is unzipped and empty, and Danny does not mention it; it is next seen in c5.07
- **Side route:** every direction. For forty seconds nothing is asked and nothing happens anywhere
- **Three players:** turns in circles with the lamp · runs at once, and the hall is simply big · talks to the one viewer
- **Hides:** `hide_info` (cover, poor, 8 m) · `hide_cart_g` (cover, poor, 11 m). Nobody comes
- **Item / step:** phone as lamp; circuits 2, need them: a single vending machine still hums. An answer (`night_answers`)
- **Expect:** panic at the empty chat. **Counter:** teach Breathe while nothing is wrong
- **Idle:** default. **NG+:** the one viewer is typing... then stops. **Difficulty:** default
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 6

### c2.21_get_your_bag
- **Where:** the place he slept in by his own choice: `camp_sofa` (default until 9.9 is coded), `camp_pit` or `camp_row` **(new)**. Then `shutter_panel` **(new)** at the front doors. Beside the way: `main_doors`, `info_hook`
- **Do:** take the backpack, press UP, read the plate
- **Objective:** "Get your bag. Go home."
- **Done:** backpack taken and UP pressed once, in either order
- **Enemy:** none. **Light:** Blackout, one vending machine at the end of the street. **Sound:** none, on purpose. His shoes
- **Mind:** "Okay. Joke's over. Bag, bus, home." Relief at having a plan
- **Beat by beat:** The sleeping bag lies where he left it, only folded back at one corner, the way hotels do it. The water bottle stands within reach, label to the front. "...Did I do that?" He decides that he did. The front doors: steel from top to bottom behind the glass vestibule. UP gives a dead click. A dial stands at 0. HAND WINDING 140 TURNS. HANDLE AT INFO DESK. Danny: "A hundred and forty. That's not a door, that's a workout."
- **Side route:** doors first, bed afterwards. Or straight to the information desk for the handle: he may wind here and now. The dial moves. At 40 the handle comes back round in his hands, slowly, as if somebody stronger stood at the same shaft, and the dial runs to 0, click by click, like something being put away. Nobody is there. It costs nothing. Danny: "...Okay. It slips. It's old." That is not a wall. It is the first time somebody closes a door for him
- **Three players:** walks round the bed first and looks for footprints · grabs the bag and runs · films the corner of the blanket, and has nobody to argue with about it
- **Hides:** `hide_coffee_sofa` (cover, poor, 5 m) · `hide_photo_booth` (booth, good, 16 m). Offered, not needed
- **Item / step:** the backpack: camera, power bank, rig in shrink-wrap, crackers. Front shutter 2: need it
- **Why:** "go out the front?" and "break the glass?" are answered here: steel, a dead motor, and laminated panes behind the steel (0.15)
- **Expect:** the bag is gone, or bloody. **Counter:** the bed is made. The first kindness of the night can be explained, and the player explains it
- **Idle:** the vending machine clicks off, then on. **NG+:** the pillow is on the other side. "...I don't sleep on that side." **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 5

### c2.02_exit_wont_open
- **Where:** `esc_top`, `exit_corridor_start`, `exit_door`, `exit_glass` **(new)**. Beside the way: `wc_f_lobby`, `first_aid_bed`
- **Do:** run, push the bar, call 911, read a note
- **Objective:** "Get to the emergency exit"
- **Done:** bar pushed and the note read through the wired glass
- **Enemy:** none. **Light:** Blackout, green exit signs. **Sound:** Unease; somewhere upstairs, once, a scrape (slot 2, the first sound in the dark)
- **Mind:** hope with a push bar. He sprints. Behind the hope: *somebody will have thought of this*
- **Beat by beat:** Past Toy Kingdom a small voice behind the grille: "Hello! Good luck!" He runs on. Up the stopped escalator, along the corridor, against the bar. The door gives five centimeters and meets a chain. He reaches through the gap for the lock, the door falls back, and a link of the chain opens the palm of his right hand. Nothing heroic. He makes a fist and goes on. He throws a chair at the glass: "Tempered. Cool. Cool cool cool." Behind it hangs a sheet: FIRE STAIR CLOSED FOR HANDOVER. USE MAIN ENTRANCE. *Halvorsen Site Services.* Danny: "It's chained. From the outside. ...Who chains the *outside*?" Beside the door the red pull station wears a plastic bag, OUT OF SERVICE, same company. Calling 911: "Sir, the alarm company shows that building as empty. We'll send a car when one frees up." Mom's number: "Hi, you've reached— Danny, is it recording? Danny?" *Call failed.* If the player never calls, chat does: `user_4471829: i called them`. Danny: "Called who? Numbers guy, called *who*?" Then he writes himself a list, and it is the only task list of the game: *light. phone. front door. home.* The dash of each line is a small drawn box
- **Side route:** the first-aid room and the staff toilets on the same corridor: a cot, a kit, a poster about drinking enough
- **Three players:** reads the note and calls · throws the chair twice · asks the one viewer to call somebody, and somebody does
- **Hides:** `hide_locker_sec` (locker, poor, 39 m) · `hide_wc_f` (stall, good, 35 m). Far, and nothing hunts
- **Blood:** The chain on the outside opens his palm. From here on the hand leaves marks: on the handle, on the glass of the phone, on a switch. (Danny, right hand; fresh)
- **Item / step:** the list. Calling for help 2: it works, and helps nothing
- **Why:** fire exit, fire alarm, phone: three questions, three answers (0.15). **The only no of the whole building**, and it gives its reason
- **Expect:** "Why not call the cops?" **Counter:** you did
- **Idle:** the exit sign buzzes, then dims. **NG+:** dispatch: "Sir, did you call last night?" **Difficulty:** Lost shows no list, he only says it. Slot 2
- **CP:** no | **Min:** 2.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 6

### c2.03_the_closet_voicemail
- **Where:** `exit_corridor_mid`, walking back or sitting against the wall. One long, empty, safe hallway. Beside the way: `wc_f_lobby`
- **Do:** walk or sit, listen
- **Objective:** "Info desk. Light first."
- **Done:** voicemail 2 ends. Nothing closes and nothing waits for it: whoever walks on hears the rest in the gallery
- **Enemy:** none can spawn. **Light:** green exit glow. **Sound:** voicemails 1 and 2 only
- **Mind:** "Something is standing at the end of this corridor." He looks at the end of the corridor for two minutes, and learns what it is like to be spoken to kindly meanwhile
- **Beat by beat:** Phone buzzes twice: messages that hung in the network since evening come in over the Wi-Fi as sound files. Voicemail 1 is funny. Voicemail 2 is the rule: "don't look at it, honey. It gets bored if you don't look." Danny: "I was *five*, Mom." Behind him the fire door closes, softly, as fire doors do. It opens again at a touch
- **Side route:** keep walking; her voice goes on. **Three players:** sits down and listens · runs with her voice in his ear · replays "honey"
- **Hides:** `hide_locker_sec` (locker, poor, 23 m) · `hide_wc_f` (stall, good, 19 m). Not needed
- **Item / step:** calling for help 3: the phone brings somebody closer without bringing anybody here
- **Expect:** jumpscare at the end of the hall. **Counter:** none. They hear the rule instead
- **Idle:** it just plays. **NG+:** skippable, and she sounds more tired. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 3

### c2.04_good_luck_doll
- **Where:** `info_desk`, `info_hook` **(new)**, `toys_door`, `toys_echo_shelf`; or through the rear corridor and `toys_stock` **(14)**. Beside the way: `svc_g_mid`, `toys_stock_center`
- **Do:** pick up the map, take the winding handle, crank the shutter, pick up the doll
- **Objective:** "Somebody's in Toy Kingdom"
- **Done:** map taken and the doll squeezed. Taking her along is a separate choice (`doll_in_bag`)
- **Enemy:** none. One mannequin stands with its face to the wall and never moves. **Light:** Blackout with one toy-store spotlight on an almost empty shelf. **Sound:** Unease → silence
- **Mind:** "That was a kid. Is it *that* kid?" Fear changes sides: for two minutes he is the adult
- **Beat by beat:** On the way down, still on the gallery, two steps overhead, then none. Above him is only the ceiling. The information desk, still in order: a handle on its hook, Gary's spare torch in its cradle, a walkie-talkie with its light on, Walt's map, a bell PLEASE RING FOR SERVICE. The note on the map: *in that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. Front one slips by hand these days, use the motor.* "Bellamy's. Arcade. Movie theater. Thank you, Walt." Then the grille of Toy Kingdom, wound by hand, in peace, turn by turn. Every shelf is bare except one doll, Little Echo, facing the door. It is not the boy. The relief is real. "Hello! Good luck!" "...Thanks." A third message is recorded on it, too garbled to make out. On the walkie-talkie, whenever he passes: bubbles, a radio playing low, a chair that creaks. Nobody answers. When he goes, one more word squeezes into the list: *engine*
- **Side route:** round the back: rear corridor, stock room, no winding at all. She faces the street; when she speaks the player stands behind her
- **Three players:** winds a turn, listens, winds a turn · winds it all and shouts "Kid?" · films the one lit shelf, and the crowd is back for half a minute
- **Hides:** `hide_train_table` (under, poor, 3 m) · `hide_toy_tent` (box, good, 7 m). Room to learn them, no hunter
- **Item / step:** the kit: handle, torch, walkie-talkie, map. The doll. Front shutter 3: in peace. **What winds up winds down as well**: let go of the handle early and the grille sinks
- **Why:** "why does nobody just switch on the lights?" He does. That is the plan
- **Expect:** the doll will attack. **Counter:** she's the only one in the building who's on your side. Left behind, she says it once more, quietly, to his back
- **Idle:** "Hello! Good luck!" again, quieter. **NG+:** "Hello again!" **Difficulty:** default. **Film spot:** N01
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 4

### c2.05_bellamys_three_wires
- **Where:** `bellamys_door`, `panel_bellamys` behind the returns rail, `bellamys_center` on the way out. Beside the way: `fitting_2`, `home_stairs_foot`, `svc_g_west`
- **Do:** duck under the grille, push coats aside, Wires minigame with three 2 s holds
- **Objective:** "Get some light"
- **Done:** all three wires held, then player has left the store by any of its three ways
- **Enemy:** one mannequin, **cannot kill here**. **Light:** Blackout; then circuit A: a third of the ground floor west, the toilets, the torch cradle. **Sound:** none but the panel hum
- **Mind:** he wants light and hates that he has to turn his back for it
- **Beat by beat:** Gary's grille hangs a good meter up, as for thirty-two years. Between the racks a hanger still swings, and a pale hand lies on it. It stands ten meters off, between you and the street. Hold 1: nothing. Hold 2: one porcelain scrape; you turn, nothing's changed. Hold 3: silence. You turn. It's beside you, copying Danny's exact crouch. "...Nope. No. You were *over there*." Then you have to back out of the store watching it, into the light you have just made
- **Side route:** the fitting rooms: three curtains, one pair of feet. A mannequin's. Out through the stock room into the dark rear corridor, or down the store stairs: the fear you know or the one you do not
- **Three players:** pushes the coats aside for a view first · starts at once · films it, the first crowd since midnight
- **Hides:** `hide_rack_2` (rack, poor, 11 m) · `hide_fitting_1` (curtain, good, 2 m). The first places that count for 0.17
- **Item / step:** the torch gets a cradle with current: from now on it is full whenever he comes back to it. Circuits 3: in peace, almost. Standing still 2: somebody does it to *him*
- **Expect:** "It'll move the second I look away." **Counter:** it doesn't, until they've started feeling silly
- **Idle:** it never moves while you idle. It's polite. **NG+:** it copies you on hold 1. **Difficulty:** hold length 1.5 / 2 / 2.5 s. Slot 3. **Film spot:** N02
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c2.06_under_the_lamp
- **Where:** `corridor_g_w` toward `corridor_g_e`. Peeky at `corridor_g_e`, under the last lamp. Beside the way: `svc_g_mid`
- **Do:** look, look away, walk
- **Objective:** "Go up to the arcade"
- **Done:** player reaches `esc_bottom`, or leaves the street by the toilets or a rear corridor
- **Enemy:** Peeky, **cannot kill**. **Light:** Blackout, circuit A behind you, one lamp ahead. **Sound:** the jingle, detuned, coming from ahead of you
- **Mind:** proud of the new rule: *I look, it stops.* The pride is what we use
- **Beat by beat:** 00:15. Stare: the lamp blinks off and on, and he's at half the distance. Look away: one bored shuffle *back*. Stare to the end and he stops at arm's length, the lens focuses with a whir, the lamp dies, and he's gone. Danny: "...Did he get closer? He got closer." Later, to nobody: "How long can a guy hold his breath in that thing?" `user_4471829: dont look at it`
- **Side route:** the rear corridor: push button, forty seconds of light, nobody there. Longer, and one has to trust a button
- **Three players:** eyes on the floor, walks past · stares him nearer, then runs · zooms in, and zooming is looking
- **Hides:** `hide_cart_g` (cover, poor, 3 m) · `hide_info` (cover, poor, 11 m). He walks past slowly, without looking in
- **Item / step:** the second gaze rule: looking can be the wrong thing
- **Expect:** "Keep your eyes on him." **Counter:** the reflex they just learned brings him. Viewers will work it out before the player does
- **Idle:** he performs once, then leaves. **NG+:** he's already at the escalator, waving. **Difficulty:** dwell time. Slot 4. **Film spot:** N03
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 8

### c2.22_the_light_comes_on
- **Where:** `wc_g_lobby`, `wc_g_women` **(14)**: `wc_w_basin`, `wc_w_stall` **(new)**. Beside the way: `janitor_sink`
- **Do:** open the tap, close a door, keep still
- **Objective:** "Get off the street for a minute"
- **Done:** the lobby door has closed behind him, or the player has walked out. Whoever ran past the toilets gets the beat on his first visit, up to c2.10; the gauze then lies on the charging bench of c2.23
- **Enemy:** Peeky, two shoes and a trouser hem, **cannot kill**: one door, so no hunt (0.19). **Light:** one movement lamp on circuit A, on for 20 s after the last movement in the room. **Sound:** no music; a relay that clicks, water, paper
- **Mind:** frightened people run toward light and small rooms. "Door. Small room. Breathe." He is right to
- **Beat by beat:**
  1. The lamp clicks on for him. White tiles, one tap, cold water over the open palm, his own face. For a whole minute nothing. The mirror is a mirror
  2. In the lobby, one scrape. Cubicle, bolt, feet up on the seat. The tap is still running
  3. Twenty seconds later the lamp clicks off, because nobody is moving. That is the good news. "Nobody's moving. Good. That's a good thing." In the dark one learns the rule again, from the other side
  4. **Click. The lamp comes on.** Danny has not moved
  5. Two worn dark shoes pass the gap under the door. Empty folds of ochre fur above them, no weight in the step. They stop at the basin. The tap is turned off, slowly, all the way. A paper towel is pulled, folded once, folded twice, laid down
  6. The shoes turn. They stand in front of the cubicle and do nothing. After twenty seconds the lamp clicks off again: he can keep still as well. **Whoever moves first switches on the light.** If it is Danny, the shoes are one tile nearer
  7. Keep still for eight seconds, or breathe quietly for longer. The lamp comes on for steps that are leaving. The door eases shut on its closer. On the basin lies a towel, folded, corner toward the cubicle. Beside his bag, opened for him, a plaster and a roll of gauze from the first aid box
- **Side route:** the janitor's closet, one foot in a bucket. From there one sees the lamp go on and off under the door, and has to guess the rest
- **Three players:** closes the dripping tap himself, and hears a towel being folded instead · draws the bolt while the shoes stand there: the lamp drops out, the air moves, and when it comes on the room is empty and the door is easing shut · raises the phone over the partition: that is looking, and the shoes turn round
- **Hides:** `hide_wc_dryer` (cover, poor, 12 m) · `hide_stall_w` (stall, good, 1 m)
- **Blood:** Beside his bag a plaster and a roll of gauze, opened for him. Tap, latch and basin are clean where his hand had been. (Danny; wiped)
- **Item / step:** hiding 3: it works, and costs breath and time. Standing still 3. Light that notices you 2
- **Expect:** a face in the mirror; a face over the partition; the door torn open. **Counter:** none of the three, on any run. He came to turn off the tap
- **Idle:** idling is correct. **NG+:** the towel is already folded when he comes in. **Difficulty:** Viewer lights the floor by the exit sign; Lost: 12 s of stillness. Reduced sensitive content: unchanged. Caption for each click and step, with direction
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c2.07_arcade_noise
- **Where:** `play_door`, `play_tunnel`, `play_ballpit`, `arcade_center`, `panel_arcade`. Beside the way: `play_stage`, `svc_f_east`
- **Do:** crawl, Breakers minigame with an amp limit, throw things as noise
- **Objective:** "Get your phone back"
- **Done:** 40 A or less on the board, main breaker thrown
- **Enemy:** mannequins, first ones that kill. **Light:** Blackout; every live cabinet gives light. **Sound:** eight cabinets screaming at once
- **Mind:** nine percent. "If this dies, I'm nobody." It is the first time tonight he says something true about himself, and he says it to a battery
- **Beat by beat:** The arcade's grille is down and the switch for it is inside. The playhouse next door hangs open a meter, as it has for years, DON'T FORCE IT. On hands and knees through tunnels made for eight-year-olds, over the ball pit, through the staff door. The balls settle, and then settle again after he has stopped moving. Then power comes back as chaos. The cabinets light the room but bury the scrape you need to hear. Kill them one by one: safer to hear, harder to see. In the panel door hangs a card with six spare fuses. `is it always that loud`, with `[E] Answer`. When the main goes in, the grille rolls up by itself: the short way out is new
- **Side route:** the rear corridor and the arcade's back door: longer, silent. On the playhouse stage stands the television of tape 4 (c2.91)
- **Three players:** kills cabinets from the far end inwards and keeps the light at the exit · main breaker first, then through the noise · leaves the brightest one on for the picture
- **Hides:** `hide_air_hockey` (under, poor, 9 m) · `hide_sim` (booth, good, 5 m). The noise covers everything, both ways
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** six fuses; the arcade gives the phone its Wi-Fi back at full strength, and the bench outside charges it. Circuits 4: under pressure. An answer
- **Expect:** "Turn everything off." **Counter:** the last cabinet off is the darkest moment of the chapter. Players choose which one stays
- **Idle:** cabinets time out by themselves, one every 40 s. **NG+:** a cabinet shows your last run's death. **Difficulty:** active mannequins 2 / 4 / 6. Slot 5. **Film spot:** N04
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 2.5 | **Tension:** 8

### c2.23_look_what_i_did
- **Where:** `gallery_rail`, `bench_charge` **(new)**. Beside the way: `food_center`
- **Do:** lean, look down, plug in the phone
- **Objective:** none
- **Done:** 40 s at the rail or the bench, or simply walked on
- **Enemy:** none can spawn for 90 s. **Light:** Blackout with circuits A and B: two lit pieces of a dark mall. **Sound:** one soft note of the jingle, the hum of a drinks machine that is back
- **Mind:** proud, and he deserves to be
- **Beat by beat:** He counts his lights aloud, to nobody. Phone 9 → 40%. "Look at that. I did that." The one viewer: `i liked the part with the lights`. Leaning over the rail he sees a traffic cone from the afternoon, upright, square to the tiles. "I'm gonna post this and nobody's gonna believe I fixed stuff. ...Nobody's gonna watch it. Same thing."
- **Side route:** right round the gallery. **Three players:** sits down · looks for movement below, and there is none · asks the viewer whether that was good
- **Hides:** `hide_ball_wall` (cover, poor, 25 m) · `hide_race_pods` (cover, poor, 24 m). Not needed
- **Item / step:** the known way 3: the whole mall from above, in peace. Losing a light only hurts if one has seen it
- **Expect:** the lights go out now. **Counter:** they do not.
- **Idle:** he hums the jingle and stops when he notices. **NG+:** there is a second phone on the bench, charging. It is his model. **Difficulty:** none
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 2

### c2.08_corner_of_your_eye
- **Where:** `play_door` front, between the arcade and `cinema_box`. Peeky stands *inside* the playhouse, behind `w_play_l`. Beside the way: `svc_f_mid`, `food_center`
- **Do:** walk past, keep both in view
- **Objective:** "Get to the cinema"
- **Done:** player enters `cinema_foyer`
- **Enemy:** both rules. One mannequin on the walkway. Peeky can't cross the glass. **Light:** playhouse night-light. **Sound:** room ducks when he's centered
- **Mind:** "Don't look. Don't look. Is it *there*?"
- **Beat by beat:** He stands where the player crawled seven minutes ago. Look at the mannequin and Peeky's behind it. Danny, once: "Corner of your eye. Corner of your eye." Then the thing the whole night rests on, shown once and plainly: his lens turns away from the player, toward the figure on the walkway. A whir. Behind the glass he raises his left arm, slowly, like somebody showing somebody else. One scrape. When the player looks back, the figure has its left arm up. **He was not threatening. He was dressing the window.** Afterwards he draws a smile into the smear of children's fingerprints on the pane. Danny's breath makes a small fog on the glass. On the other side there is a face against it, and no fog
- **Side route:** the rear corridor, or through the food court and round: the same foyer from the other end, and the glass is only a yellow shape far off
- **Three players:** counts tiles · runs, and the glass knocks · films past him, and the figure stands better in every picture
- **Hides:** `hide_ball_wall` (cover, poor, 9 m) · `hide_slide` (box, good, 13 m). The slide is on his side of the glass
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** both gaze rules together. The boss's sign (0.12)
- **Expect:** "That's impossible." **Counter:** it's a skill, and they get it in under a minute
- **Idle:** he taps the glass. That's all. **NG+:** the smile is already drawn, from the outside. **Difficulty:** dwell time
- **CP:** no | **Min:** 2.0 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 7

### c2.09_nothing_happens
- **Where:** `panel_cinema`, `cinema_seat` row, up to `cinema_projector`. Beside the way: `cinema_screen`
- **Do:** Projector minigame: thread the film, start the reel, throw the breaker
- **Objective:** "Fix the cinema breaker"
- **Done:** reel runs 90 s and the breaker holds
- **Enemy:** **none. Truly none.** **Light:** Blackout, projector beam. **Sound:** projector ticking, then silence
- **Mind:** "Now. It has to be now." For four and a half minutes
- **Beat by beat:** The foyer is open, the cleaning cart still in the doorway, the popcorn lukewarm. The seats are empty when you go in. They're empty the whole time. A 1996 ad plays: "Smile! You're at Merryfield!" Nothing happens. `was that a movie? it looked nice`, with `[E] Answer`. On the way out, every seat is folded up but one
- **Side route:** under the seats: popcorn, a lost shoe. The rear door, with carpet rolls leaning against it; it opens inward a hand's width, onto dark. Whoever camped in the front row finds his sleeping bag there, folded, and nobody mentions it
- **Three players:** sits near the exit · walks up and down · films the ad
- **Hides:** `hide_row_mid` (row, poor, 12 m) · `hide_row_back` (row, good, 3 m). Everybody chooses one. Nobody comes
- **Item / step:** circuits 4 again, in complete quiet. An answer
- **Expect:** certainty that it's coming. **Counter:** it isn't. They'll call this the worst room in the game
- **Idle:** the film loops. **NG+:** two seats are down. **Difficulty:** none. Programmers: please resist adding anything
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c2.10_music_is_on
- **Where:** `gallery_w`, `stairs_f_door`, `stairs_g_door`, `stairs_b_door`; whoever takes the escalators comes along `corridor_g_w`. Beside the way: `food_counter`
- **Do:** walk, take the stairs
- **Objective:** "Get down to the generator"
- **Done:** player reaches `stairs_b_door`, or arrives below by the store stairs or the hoist shaft
- **Enemy:** mannequins stand lit in every window, all posing. They only move behind you. **Light:** ClosedNight on the building battery for 3 min, then Blackout, section by section from the east. **Sound:** MallDay, half speed, everywhere; under the floor an engine that coughs, tries, nearly catches and gives up
- **Mind:** "Yes! Three!" Then: "Why is the music on?"
- **Beat by beat:** Lights, windows, a sign that turns: three minutes of a mall that wants to open. Nothing with a motor moves; the escalators stand, the shutter gives its dead click, exactly as Walt wrote. Then from window to window, always in the next one, the lens whirs away from you and something scrapes: he is walking the street behind the glass, setting them out. One figure less in each. The battery dial sinks. "No, no, not on the stairs. Not on the stairs." The lights go out toward him, the last one over the service stairs, which have stood open all night. Now there is a reason to take them
- **Side route:** the store stairs inside Bellamy's, or the dead goods hoist behind the food court, stuck between floors with a hand lamp inside, still on. Somebody hung it there so that nobody would fall
- **Three players:** walks backwards · sprints, and arrives with company · dances for one viewer, and the windows are lit for him
- **Hides:** `hide_rack_2` (rack, poor, 16 m) · `hide_photo_booth` (booth, good, 14 m). They do not search, they only follow
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** circuits 5: the rule breaks, what he repaired sinks by itself (first undoing, 0.8). The known way 4: do not run. The list: *engine*
- **Expect:** relief. **Counter:** success is what woke the building up
- **Idle:** window lights go out one by one. **NG+:** one window pose is Danny's. **Difficulty:** how many leave their windows. On Lost circuit A is dark again when he comes out of the cinema: one switch in Bellamy's, five seconds, on his way to the stairs, and the music starts with it. Slot 6
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.1 | **Hunted:** 2.0 | **Tension:** 8

**Chapter 2 total: 38.0 min.** Optional: c2.90, c2.91, c2.95 (9.1)

---

## 4. Chapter 3: "The Living Window"

New idea: **your light is your gaze.** An unlit mannequin is an unseen mannequin.

**The chapter in one breath.** The service level is where the mall keeps what it does not show: figures, paper, an old stage, an engine. He goes down for the engine and is led through the rooms by small ordinary needs: a socket, fuel, a sound of people. Each need brings him one tape nearer to a girl who stood in a window. The deepest fear of the chapter is not the dark. It is that everybody saw it.

### c3.01_light_is_looking
- **Where:** `svc_west_mid` to `storage_door`. Beside the way: `archive_lockers`
- **Do:** flashlight on/off, walk
- **Objective:** "Find the generator room"
- **Done:** player reaches `storage_door`
- **Enemy:** one mannequin, slow. **Light:** Blackout, one bulb on a 6 s cycle: a stair-light timer from 1987 that somebody has wedged. **Sound:** Unease, dripping, scrape
- **Mind:** trespassing. "Light ahead. Step by step."
- **Beat by beat:** The bulb goes off: scrape. You were looking right at it. Bulb on: it's closer. Put the flashlight on it and it holds. Voicemail 3 arrives at the bottom of the stairs: she has set his father's place, as she does on the fourteenth. "...I know what day it is."
- **Side route:** a service locker at the foot of the stairs, room for one. Or sit on the steps until she has finished: nothing comes while she speaks
- **Three players:** walks only in the light · runs through one dark · films the bulb, and the phone's lamp is off while he does
- **Hides:** `hide_store_wrap` (sheet, poor, 7 m) · `hide_archive` (locker, good, 12 m). The good one lies behind the bulb
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Item / step:** light 3: light is gaze. An answer: voicemail 3 to its end
- **Expect:** "I'm staring at it, that's not fair." **Counter:** three slow cycles before it can reach you, so they learn it alive
- **Idle:** the bulb stays on. **NG+:** the bulb cycle is random. **Difficulty:** cycles before contact 4 / 3 / 2. Slot 7
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 6

### c3.02_sixty_one
- **Where:** `storage_center`, `storage_bench`, `storage_back`. Beside the way: `workshop_center`, `costume_center`
- **Do:** pull lamp cords, read foot tags, chalk a tick, walk
- **Objective:** "Get through storage"
- **Done:** player reaches the studio or the backstage corridor. Finding the odd one is not required; whoever finds it gets the scare here, whoever does not gets it in the studio
- **Enemy:** mannequins, only in unlit rows. **Light:** Blackout; four rows with pull-cord lamps, only two lamps at a time. **Sound:** Dread, near-silent; each cord one click
- **Mind:** "It's just storage. It's a *lot* of storage." Players start counting by themselves. That is the whole trap: a clever kind of fear feels like control
- **Beat by beat:** The engine is behind the far wall, past the studio. In between stand four rows of what was left over from thirty-four years of windows, wrapped, tagged, dry. On the bench Walt's stock list: 60, 60, 61, 60, *I'm going home*, and a piece of chalk on a string. You count 61. The odd one's tag has today's date and one word: `HOLD`. When you tick it, the lamp behind you goes out. All sixty are facing you now. Danny: "Hey, everybody." No door opens for it. Knowledge is the reward: whoever has ticked them knows where not to turn his back
- **Side route:** the north door: backstage corridor, workshop, costume store, stage door. Longer, and full of empty clothes
- **Three players:** counts and ticks · runs straight across, and a minute later the odd one sits in the audience of the studio, second row · films a row and gets a wrong count from the chat
- **Hides:** `hide_store_aisle` (cover, poor, 2 m) · `hide_store_cage` (box, good, 8 m). Rows with company
- **Caught:** scene 4 of `17-blood-and-death.md`, *the arm*
- **Blood:** On Walt's bench a figure waiting to be mended, chipped at the temple. What has run out and dried on her cheek is not varnish. (one of the seven; old, brown)
- **Item / step:** chalk. Counting 2 and 3 (the first was the seven in the window)
- **Expect:** "Which one moved?" **Counter:** it's a real puzzle with a real answer, so they stop guarding their backs
- **Idle:** the lamps never go out on an idle player. **NG+:** there are 62. **Difficulty:** Viewer highlights the wrong row once; Lost reshuffles once. Slot 8. **Film spot:** N05
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 1.0 | **Tension:** 7

### c3.03_tape_opening_day
- **Where:** `studio_door`, `studio_center`, `tv_cart_studio` **(new)** by `studio_control`; flashback in `studio_audience`. Beside the way: `studio_dressing`
- **Do:** Fuses minigame for the TV cart, play T1, `[E] Clap`
- **Objective:** "Charge your phone"
- **Done:** T1 finished
- **Enemy:** none. **Light:** Blackout → Flashback1996. **Sound:** Flashback, big crowd
- **Mind:** tired. The phone has been his lamp since the stairs: six percent. And a television is company
- **Beat by beat:** A real little TV stage from the nineties, under dust: seven plinths, sashes, one clean footprint on the seventh. By the control desk stands a television on a cart with a socket and a blown fuse; he has six of them on a card. The tape is already in. The studio blooms into 1996. Ricky Valentine: "Eight contestants! Twenty-four hours! Last one standing goes on TV!" Clap and the crowd claps with you; clapping charges your phone. Nell, 19, daffodil pin, winks at her brother in the yellow suit: "What if I gotta stop?" "Then you raise your hand, sweetheart! But you won't!" "Looks like Number Eight got cold feet, folks!"
- **Side route:** walk past it. The cart waits one door further on (9.1). The wardrobe with seven costumes and an eighth hanger
- **Three players:** sits down and watches · claps like mad · reacts for the viewer, and the viewer does not write anything
- **Hides:** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m). Not needed
- **Item / step:** first fuse used; phone 6 → 30%. Watching 3: you clap. A refusal counts if the applause sign passes without him
- **Expect:** a safe, fun cutscene. **Counter:** it is. We want them to like clapping
- **Idle:** a man nudges you: "C'mon, clap!" **NG+:** Ricky says "Welcome back, folks!" **Difficulty:** none
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 2

### c3.21_the_dock
- **Where:** `generator_door` (the gauge), then `loading`: `loading_center`, `dock_hoist`, `trailer_mid` **(14)** behind the big door with `trailer_crate_8` **(new)**, `dock_can`. Beside the way: `boiler_center`, `loading_crates`
- **Do:** read a gauge, haul a chain, lift the can
- **Objective:** "Get diesel from the dock"
- **Done:** the can is in his hands and he has left the bay. The big door is never asked for
- **Enemy:** one mannequin behind the pallets, slow; it stops when the chain stops. **Light:** Blackout; under the big door a strip of night-blue. **Sound:** Unease; cool air, rain far off, the chain. Behind the archive door somebody is clapping. Not now
- **Mind:** docks have doors. "Trucks come *in* from somewhere." The biggest hope of the night so far, and nobody has suggested it to him
- **Beat by beat:** The engine's gauge reads E. Walt's plate: DIESEL'S ON THE DOCK. In the bay the can stands beside a chain hoist and a cage with bales of cardboard, where one would put it so that nobody has to look for it. Every player will pull the chain. Forty centimeters, a meter, back to the room, arms over the head. Behind the door is no yard. It is the inside of a trailer, docked tight, as trailers are, in the tunnel under the forecourt. Eight tall crates, straps, a consignment note: BELLAMY'S FIXTURES, WINDOW GROUP, 8 PCS. **COMPLETE SET ONLY.** COLLECTION 15 JUNE 0900. Seven lids are screwed down. The eighth is open and lined with new foam. Somebody has cut a shape into it: a person with a backpack. The straps have their own little grooves, so that nothing will press. Danny: "Somebody's really careful with that." He looks for the word, and it is not a joke. "...That's my bag"
- **Side route:** the boiler room and the passage to the other side of the lift; in the straw of an open box a mannequin hand
- **Three players:** listens at the slats, then lifts · hauls it up in one go, and something behind the pallets uses the noise · measures himself against the foam for the count: `perfect fit!!`
- **Hides:** `hide_loading` (box, poor, 12 m) · `hide_dock_cage` (box, good, 5 m). Plus the open crate: a perfect place that nobody will ever use
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood:** Behind the drums, under new white paint, brown hands at the height of people who sit. Eight marks of tape on the floor in front. (those who waited there in 1996; old, painted over)
- **Item / step:** the diesel can (both hands). The mannequin hand (one hand; it will hold a starter). Front shutter 4: hauling with your back to a dark room. Counting 4: seven and one
- **Why:** "go out through the dock?" and "wait for morning?" The second is answered by a date, and nobody says it aloud (0.15)
- **Expect:** something comes out of the trailer. **Counter:** an ordinary fact does. Tomorrow at nine everybody who lives here is collected
- **Idle:** the straps tick in the draft. **NG+:** the shape holds a phone now. **Difficulty:** Lost: the can has a loose lid; run and it spills
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0 | **Hunted:** 1.0 | **Tension:** 7

### c3.04_tape_hour_nine
- **Where:** `archive_door`, `tv_cart_archive` **(new)**, `archive_office`; flashback in `studio_audience`. Beside the way: `archive_lockers`
- **Do:** Signal minigame for tracking, then clap, tap shoulders, ask for help
- **Objective:** "Who's clapping?"
- **Done:** T2 finished, or the archive passed by; then the cart waits further on
- **Enemy:** one mannequin among the shelves before the tape; none during. **Light:** Blackout → Flashback1996, hotter. **Sound:** Flashback, crowd a bit too loud
- **Mind:** people. Clapping. Somebody is *there*. After the dock he would walk toward anything that sounds like people
- **Beat by beat:** Between shelves of paper a television plays to nobody; the tracking is off, so one hears the crowd before one sees it. Nine hours in, a few minutes past four. Nell is swaying. A young night guard with a flashlight: "You all right, miss?" Her lips do not move: "I'm fine." "Okay. ...'Night, everybody." Then daylight, full house. Every prompt works and nobody acts. "Excuse me, is she—" "Shh, honey. She's *working*." Her doll says something we can't hear; the crowd roars. One face in the front row turns and looks straight at you, still clapping. In the office behind lie the sign-in and audience sheets (notes 6, 7)
- **Side route:** leave it. The clapping goes on until the engine runs
- **Three players:** reads the lists first · presses every prompt · claps for the charge, and in the chat the crowd is back for a moment
- **Hides:** `hide_archive_shelf` (cover, poor, 11 m) · `hide_archive` (locker, good, 16 m). Before the tape only
- **Item / step:** second fuse. Watching 4: every button works, nobody acts. A refusal counts for any prompt that is not Clap
- **Expect:** "I can save her." **Counter:** they'll press every prompt. That's the point, and we never say so
- **Idle:** the crowd fills your spot. **NG+:** two faces turn. **Difficulty:** tracking tolerance
- **CP:** no | **Min:** 3.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 5

### c3.05_chapel
- **Where:** `chapel_door`, `chapel_center`. Beside the way: `chapel_candles`
- **Do:** choose `Sit a minute` / `Keep moving`; relight a candle
- **Objective:** none
- **Done:** choice made
- **Enemy:** none, ever. **Light:** candles, moonlight through the glass ceiling, the only warm light below ground. **Sound:** Chapel, almost nothing
- **Mind:** rest. "Please let this be nothing."
- **Beat by beat:** Without being told he has put the can down at the door. Five rows, an angel who covers her eyes. Sit: ten quiet seconds. "I don't really know how this works. ...Hi." Either way, when you turn to leave, a second candle is burning, a small *N* scratched into the wax. No comment, ever. A draft from the ring bends it and puts it out; whoever lights it again hears one soft fourth note (`night_returns`). [Film] here: he raises the phone, then lowers it. "...No."
- **Side route:** the names under the donations box. **Three players:** whispers · keeps moving · lowers the phone
- **Hides:** none, and none needed
- **Item / step:** the can waits, and so does the engine. A return
- **Expect:** a trap. **Counter:** it's the only room that isn't one. He does not mock it. Whoever built it meant it, and somebody still uses it
- **Idle:** he sits down by himself. Panic falls. **NG+:** the *N* candle is already lit, and there's an unlit one beside it. **Difficulty:** none
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

### c3.06_someone_on_the_glass
- **Where:** `chapel_center` to `svc_e`, below `chapel_glass_above`, to `generator_door`. Beside the way: `boiler_door`
- **Do:** carry, walk in somebody else's rhythm, set down
- **Objective:** "Get to the generator"
- **Done:** player reaches `generator_door`
- **Enemy:** Peeky, on the glass over your head. He cannot reach you. **Light:** moonlight, his shadow. **Sound:** World muted, slow footsteps overhead, diesel moving in a can
- **Mind:** he wants to look up. He has just learned what looking does
- **Beat by beat:** Two large worn shoes on the glass, where Danny lay on his stomach this afternoon. Both hands are full: no torch, no phone, no run. The can knocks against his knee, and the feet stop when it does. He crouches and presses the smile to the glass. A hairline crack runs out from under his palm
- **Side route:** the ring corridor, dark, both ways. Or set the can down and look with free hands: he crouches too
- **Three players:** walks when the steps walk · hurries and spills; the trail glistens later in the lamp · cannot film, and for once that is a relief
- **Hides:** `hide_gen_drums` (cover, poor, 12 m) · `hide_gen_grate` (under, good, 16 m). Both beyond the door
- **Item / step:** light 4: he cannot hold the thing that protects him. The glass floor from the other side
- **Expect:** they look up. Of course they look up. **Counter:** a glance is free. A stare walks him along with you to the generator
- **Idle:** he lies down on the glass, the way Danny did. **NG+:** he waves first. **Difficulty:** dwell time. Slot 9. **Film spot:** N06, for whoever sets the can down
- **CP:** no | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c3.07_generator
- **Where:** `generator_fuel`, `generator_valve`, `generator_main`, `starter_wedge` **(new)**. Beside the way: `generator_panel`
- **Do:** pour, Valve minigame, hold the starter 6 s
- **Objective:** "Start the generator: fuel, pressure, starter"
- **Done:** engine catches
- **Enemy:** mannequins, drawn by noise. **Light:** Blackout. **Sound:** each step louder than the last
- **Mind:** he knows exactly what will happen and does it anyway. The first real courage of his life, and nobody is filming
- **Beat by beat:** Let go of the starter and only that step resets. Your back is to the room for six seconds at a time. Danny counts out loud and loses count. The panel shows A, B and C as three small lamps; if one is missing it says which. `your hands are shaking`, with `[E] Answer`
- **Side route:** wedge the starter with the mannequin hand, thumb down, and turn round. Players will be proud of that, and they should be
- **Three players:** clears the lanes first · holds and prays · props up the phone to film his own back, and sees what comes
- **Hides:** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m). The loud side, the good side
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood:** The starter pulls the gauze loose: a red print on the lever. (Danny; fresh)
- **Item / step:** fuel in; the mannequin hand, first use. Circuits 5: the work needs his back turned. Hiding 4: between two tasks. An answer
- **Expect:** "They'll come when I hold it." **Counter:** they do. Learn to do it in halves
- **Idle:** fuel stays, pressure bleeds slowly. **NG+:** the starter needs two tries. **Difficulty:** starter hold 4 / 6 / 8 s. On Lost, after the first try, the valve stands a quarter lower than he left it, and a whir goes away along the pipes
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 3.0 | **Tension:** 8

### c3.08_lights_on
- **Where:** `generator_main`, `d_studio_gen`, `studio_center`. Beside the way: `generator_door`
- **Do:** look, walk
- **Objective:** "Go back up"
- **Done:** player enters `studio_1996`
- **Enemy:** none moves in the light. **Light:** Generator: work lamps, half the fittings, warm and uneven. **Sound:** two bars of MallDay, triumphant, then it stops
- **Mind:** triumph
- **Beat by beat:** Light. Danny cheers. Then you see where they all got to. Twelve of them, a meter away, mid-reach, hands at shoulder height, palms out. "...Okay. So you guys were *here*." One lies on his face: No. 3, a menswear figure in a doorman's coat
- **Side route:** stand him up (`night_returns`). **Three players:** walks round each · runs for the door · a selfie
- **Hides:** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m). Nobody moves in the light
- **Item / step:** the engine: cameras, lift, shutter motor, escalators. A return
- **Expect:** "It's over." **Counter:** light only shows how close it was
- **Idle:** they stay put. Danny doesn't. **NG+:** one is holding the fuel can. **Difficulty:** none. Slot 10. **Film spot:** N07
- **CP:** no | **Min:** 1.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 6

### c3.09_nells_window
- **Where:** `studio_window`, `studio_plinth_7` (`pose_studio`). Beside the way: `studio_dressing`
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 20 s survived
- **Enemy:** Peeky, inspecting. **Light:** stage lights behind him, so he's mostly outline. **Sound:** jingle as breath cover, applause from nowhere
- **Mind:** shame, breath held. He is good at this, and that is the worst part
- **Beat by beat:** The studio is lit now. Steps in the ring, soft, unhurried: he is coming in to count his plinths. The seventh is empty. The only place that isn't the floor is plinth 7. He leans in. A porcelain hand gently tilts your chin off-center, and you must **not** recenter the camera for 10 s. For a moment the cuff of the glove rides up: under it a seam, and no skin. He steps back, claps once and leaves
- **Side route:** the wardrobe or the rail first: allowed. From inside one sees him count, stop at the empty plinth, and wait. He has all night
- **Three players:** steps up in time · hides, then has to come out · holds the pose they learned by day in the window
- **Hides:** `hide_studio_flat` (cover, poor, 10 m) · `hide_studio` (rail, good, 11 m). Possible, and it only makes him wait
- **Caught:** scene 5 of `17-blood-and-death.md`, *the stand*
- **Item / step:** standing still 4: under pressure. From now on empty plinths are hiding places (0.3)
- **Expect:** "Don't touch the mouse." **Counter:** he moves it for you, and the reflex to fix it kills
- **Idle:** idling fogs the glass. Breath still matters. **NG+:** he fixes your hair instead. **Difficulty:** 0.8. The same for every player, no habit version
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.2 | **Hunted:** 2.5 | **Tension:** 9

### c3.10_tape_the_line
- **Where:** `studio_control` VCR; flashback in `studio_audience`. Beside the way: `costume_center`
- **Do:** play T6, `[E] Clap` is still there, then `[E] Wave`
- **Objective:** "Play the last tape"
- **Done:** T6 finished
- **Enemy:** none. **Light:** Flashback1996, one spot. **Sound:** T2's roar again, now with clean audio
- **Mind:** "Stop that tape."
- **Beat by beat:** Same moment, clean sound. The doll, in Nell's voice: **"Sammy? I don't feel good."** The crowd roars with laughter, because it came out of a doll. A girl at the back, coat on, half a contest sticker still on her sleeve: "Hey. I think she's sick." "Shh, hon." She leaves. Nell raises her hand, to the shoulder, palm out. Ricky: "Look at that, she's waving! Wave back, folks!" The prompt changes from Clap to Wave. The girl, already far off: "She's not—" Peeky keeps dancing, lens fogged. Nell's daffodil drops. Applause. We don't see her fall. Danny, back in the dark, says nothing at all for thirty seconds. After it his list is shorter: *front door. home.*
- **Side route:** on the studio floor lies a dry daffodil. He can take it to her window and lay it down (`night_returns`)
- **Three players:** presses nothing · waves · puts the phone down
- **Hides:** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m). Not needed
- **Item / step:** third fuse. Watching 4 again: the same pictures, understood. A refusal: 12 s without pressing
- **Expect:** they've been trained to clap. **Counter:** the prompt stays up. We never comment on whether they pressed it. The raised hands of c1.11, c2.05 and c3.08 have changed their meaning, and nobody says that either
- **Idle:** same scene. **NG+:** Danny: "Don't clap." **Difficulty:** none. Not filmable
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 6

### c3.11_going_up
- **Where:** `lift_b_door` to `lift_g_door`. Beside the way: `stairs_b_door`
- **Do:** press a button, ride
- **Objective:** "Get to the exit"
- **Done:** the doors open on the ground floor, or he has taken the stairs
- **Enemy:** none. **Light:** Generator. **Sound:** elevator version of the jingle
- **Mind:** "Button. Door. Home."
- **Beat by beat:** Forty seconds of elevator music with a man who has nothing funny to say. On the panel P, G, 1 and a blank button, the most worn of all. The doors open once on an empty, lit floor, wait, and close. The floor display counts one extra passenger: `LOAD: 2`. `you are very quiet`, with `[E] Answer`
- **Side route:** the stairs. The blank button: up above the ceiling, early (c4.25's first look; the seat of the chair is warm)
- **Three players:** stands with his back to the wall · jumps to see the number move · asks who weighs that much
- **Hides:** `hide_gen_drums` (cover, poor, 10 m) · `hide_gen_grate` (under, good, 12 m), before the doors close
- **Item / step:** the known way: the lift joins it. An answer
- **Expect:** "Someone gets on." **Counter:** nobody does
- **Idle:** default. **NG+:** `LOAD: 3`. **Difficulty:** none
- **CP:** no | **Min:** 1.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 3

**Chapter 3 total: 35.5 min**

---

## 5. Chapter 4: "Don't Look"

New idea: **screens and reflections count.** The first half asks "Who is up there?", the second "How does he get in and out?" Both questions are the player's own.

**The chapter in one breath.** The button works, and somebody lets the shutter down again. He goes up to complain. From then on everything familiar turns: his own shop, his own room with a price tag, his own picture, help that looks straight at him. In the middle it goes quiet, because he stops running from the one who lives here and walks into his house instead. After that the fear has a face, and it is worse, because one can feel sorry for it.

### c4.01_night_lock
*The id stays for the saves. There is no lock in it any more.*
- **Where:** `shutter_panel` **(new)** at the front doors, then `info_desk`. Beside the way: `shutter_shaft`
- **Do:** hold UP, look up, read a note
- **Objective:** "Hold UP"
- **Done:** the shutter has gone down again twice, and the note or the lamp DOWN: SECURITY has been read
- **Enemy:** none in reach. **Light:** Generator. **Sound:** motor, slats, silence; the speakers click, somebody hums three notes
- **Mind:** "I did it. I actually did it." The most confident moment of the night
- **Beat by beat:** The button works. The motor hums, slats clatter, a line of night shows under the steel. It stops, and goes down again. He holds UP. It rises. It goes down. A small lamp on the panel: DOWN: SECURITY. Somebody up there has a thumb on the other button. No anger, just DOWN. "Come on. Come on. ...No, up. *Up.*" On the information desk Gary's note: *Dale, if you want the cameras, they run on the demo wall at VoltHouse. Stay out of my chair.* "Cameras. Demo wall. ...Gary, I love you." Voicemail 4: she has called the police, and the man was very nice. `is there a chair near you . you could sit for a minute`
- **Side route:** the handle: now the motor's brake holds against him
- **Three players:** watches the lit window upstairs · tries to dive; the gap never passes twenty centimeters · shouts a joke up there, and gets the hum
- **Hides:** `hide_info` (cover, poor, 18 m) · `hide_photo_booth` (booth, good, 35 m). Nobody comes down yet
- **Item / step:** front shutter 5: the rule breaks. Calling for help 4. An answer: voicemail 4 to its end
- **Why:** "hold UP longer than they hold DOWN?" He tries. The other one does not get tired
- **Expect:** a code, a key, a puzzle. **Counter:** the way out is not locked. It is being closed by hand, the way Gary did it
- **Idle:** default. **NG+:** it goes down before he has let go. **Difficulty:** Viewer marks VoltHouse
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c4.02_tv_wall
- **Where:** `esc_bottom` in passing, then `volt_door`, `volt_center`, `volt_tvwall`. Beside the way: `svc_g_east`, `corridor_g_w`
- **Do:** duck under a moving grille, kill TV sections with remotes, step over vacuums, find one picture
- **Objective:** "See who's up there"
- **Done:** the picture SECURITY · MONITOR 1 seen for 1 s
- **Enemy:** Peeky **on the TVs only**; one real figure among the display dummies; robot vacuums. **Light:** Generator plus TV glow. **Sound:** twelve channels of nothing
- **Mind:** he wants to see who that is. A little angry, which is new
- **Beat by beat:** Four figures stand on the stopped escalator, facing down, like commuters. The shop's grille finishes the movement it began at closing time, and a robot vacuum under the edge keeps sending it up again. Inside, one screen shows VoltHouse. Danny, from behind, slightly too high, **right now**. The camera's dead. Turn around: nobody. He raises an arm, and on that screen the arm goes up half a second late. Staring at Peeky on a TV still feeds him, so you choose which screens to turn off. Then the whir comes out of a TV speaker, turned away from you. Three vacuums leave their chargers, one after another, and cross the aisle exactly where he wants to put his foot. Under a sole they are a fall: 1.2 s on the floor, a noise the whole street hears. When he finds SECURITY · MONITOR 1, an empty chair still turning, every TV shows him at once. Then they're off. On the last one to go dark the arm went up first
- **Side route:** up the escalator between the commuters with the corner of the eye, or the west stairs; the shop's rear door
- **Three players:** switches screens off one by one · walks straight through and trips · holds the phone to the wall: endless Dannys
- **Hides:** `hide_volt_island` (cover, poor, 5 m) · `hide_volt_carton` (box, good, 7 m). The demo camera sees one of them
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** remotes. Watching 5: the film shows you. The boss's sign on a screen, and his second and third tool: screens and things on wheels
- **Expect:** "Who's filming that?" **Counter:** no one answers. The question just got worse
- **Idle:** the feed of Danny zooms in, slowly. **NG+:** the feed is one second ahead of you. **Difficulty:** screens change every 10 / 8 / 5 s; vacuums per 0.8. Slot 11. **Film spot:** N08
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.1 | **Hunted:** 1.5 | **Tension:** 7

### c4.03_toy_alarm
- **Where:** `toys_back`, `toys_center`, `toys_door`, then `esc_bottom`. Beside the way: `svc_g_mid`
- **Do:** crouch, send the wind-up mouse ahead, cross
- **Objective:** "Go through Toy Kingdom"
- **Done:** player reaches `esc_bottom`, or the gallery by any other way
- **Enemy:** mannequins that hunt by sound; motion-alarm toys on the floor. **Light:** Generator; aisle lights on timers. **Sound:** toy laughter, clapping monkeys
- **Mind:** "The back way. Quietly."
- **Beat by beat:** At midnight these shelves were bare. They still are. The floor is covered: forty small things that clap when something moves, set out in rows, faces to the stock door. From the street a whir, then the last one is wound up. The one nearest to him runs down, looks up, claps once. Step on one toy and forty of them start clapping. That applause is a happy sound, and it's bringing them. When he comes out, the escalator is empty. All four stand in the toy shop's window behind him, looking out. They went in for him as he came out
- **Side route:** the rear corridor, past it all; the light there has to be bought every forty seconds
- **Three players:** walks the mouse's line · runs once, loudly · bows
- **Hides:** `hide_train_table` (under, poor, 3 m) · `hide_castle` (box, good, 8 m). In the castle lies tape 5
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** the wind-up mouse, first use: it goes where he does not want to go. The boss's tool: toys
- **Expect:** "Just run." **Counter:** running works once, loudly
- **Idle:** the batteries run down. **NG+:** the doll warns you a second before each one. **Difficulty:** toy density. Slot 12
- **CP:** no | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 7

### c4.04_security_office
- **Where:** `security_desk`, `security_monitors`, `security_locker`. Beside the way: `food_counter`
- **Do:** walk in, read, scrub recordings
- **Objective:** "Talk to whoever is in there"
- **Done:** two recordings watched
- **Enemy:** none, and one door, so nothing hunts here. **Light:** Generator, monitor blue. **Sound:** tape hiss; up the dead hoist shaft, far down, a jingle, much too slow
- **Mind:** ready to shout at somebody
- **Beat by beat:** The door stands ajar. "Hello? Sir? ...The chair's warm." It turns a last few degrees and stops. Overhead, steps, unhurried, going away. On the DOWN button lies a flake of old nail varnish. The desk is thirty-two years of one man: a kettle, a yogurt, reading glasses, a logbook, *Fish fed. Not by me.* Under the telephone a card: AFTER HOURS THIS RINGS AT GARY'S. It can be rung, but it cannot ring anybody: on the last bill beside it, outgoing calls end on 13 June, and only the night forwarding runs on until the end of the month. The roster on the wall: `MASCOT: position eliminated 1997`. So who hugged him this afternoon? Tonight's recordings: no Danny. An empty hallway, and a flashlight floating through it at chest height. Then a sane explanation is born, and it is a relief: "There's a guy. There's a guy *living* here." Shelf labeled LOST & FOUND holds any tapes T1 to T6 you missed
- **Side route:** Gary's yogurt. The hoist shaft, down to the costume store and tape 7 (c4.90)
- **Three players:** stands so as to see the door · sits down in the warm chair · films the wall of screens
- **Hides:** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m). Not needed
- **Item / step:** a real rest with the light on. Who is where, on nine screens
- **Expect:** a clue that explains things. **Counter:** two clues that un-explain them, and one explanation that will do for forty minutes
- **Idle:** the monitors settle on the hallway outside the door. **NG+:** the flashlight waves. **Difficulty:** none. **Film spot:** N09
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 3

### c4.05_four_feeds
- **Where:** `console_fuse`, `section_switches` **(new)**, then `security_monitors`. Beside the way: `security_locker`
- **Do:** pull a fuse, watch four feeds on two monitors, choose two of four sections, learn a way by heart
- **Objective:** "Take away their DOWN button"
- **Done:** console fuse out, two sections chosen, and the hand seen
- **Enemy:** mannequins on camera freeze when watched; two monitors, four feeds. **Light:** Generator; then two sections of four. **Sound:** relay clicks, one wind-down
- **Mind:** control, at last. Screens!
- **Beat by beat:** He pulls the fuse of the console. Now nobody can press DOWN; UP hangs on circuit A, so A has to stay on. Then the way back: four switches, WEST, EAST, UPPER, BELOW, and the console carries two. SECTIONS: STARTING 40%. **What is on he can see, and it can see him:** lamps against the figures, camera lights for the one who also looks through screens. Four feeds: Bellamy's Home, calm and lit. The East Wing, grey since 2019, only its clock runs. Level P, in Gary's list just as dead, and yet there is a picture: one lamp, one car, washed. And the mannequin store, empty. All sixty are gone. "Forty percent. Come on. Nobody move. I'm asking nicely." You're winning. On camera 2 the lens whirs, not at you. A white hand reaches in at `panel_bellamys` and calmly flips the breaker. "Whose hand is that?" "No. No, don't touch that. Don't touch that!" It pats the panel. "...He patted it."
- **Side route:** leave everything dark and go by ear
- **Three players:** learns Bellamy's Home from above, lamp by lamp · switches two on and goes · waves at monitor 1, and the wave comes back half a second early
- **Hides:** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m). Not needed
- **Blood:** On the monitor: before the white hand pats the panel, it wipes Danny's print off the switch. (Danny; wiped while he watches)
- **Item / step:** a fuse used against its purpose: taking it out is the use. Circuits 6: undone, by a hand (second undoing). The nail has a chip. Whoever wedged the starter with the mannequin hand knows that hand
- **Expect:** rage if it were random. **Counter:** they watched it happen, so they're scared, not cheated. It is the first thing he does tonight that is against Danny, and it looks like tidying up
- **Idle:** the feeds show the clearest route on their own. **NG+:** the hand checks a watch. **Difficulty:** one / two / three blockers on the route. On Lost one of the two chosen sections goes dark while he is in c4.06; its switch hangs at the arcade
- **CP:** no | **Min:** 3.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 6

### c4.06_walk_it_from_memory
- **Where:** `security` door, `gallery_w`, `cinema_foyer` with `cinema_popcorn`, `cinema`, `cinema_rear` **(new)**. Beside the way: `svc_f_east`, `svc_f_mid`
- **Do:** palm on the wall, count steps, walk in the bright pictures, stand in the dark ones
- **Objective:** "Get back to Bellamy's"
- **Done:** player has left the hall by the rear door, or gone round by the rear corridor
- **Enemy:** sixty who only turn their heads, unless he moves in the dark. Peeky is on this floor, unseen: curtain rings, once. **Light:** Blackout on the gallery; in the cinema only the film. **Sound:** World muted; the projector; a melody in an empty foyer
- **Mind:** "Left at the rail, then the wall. You just saw it."
- **Beat by beat:** UPPER takes a while to start; the gallery is black. Danny: "Wall. Movies. Beds. Stairs. You know this. You just saw it." `it is so dark now .. keep a hand on the wall`, with `[E] Answer`. The short way down is full of them. The cinema is running. It was not running before, and it is **full**: sixty backs of heads, in the seats where nothing happened. On the screen an empty mall, filmed from behind somebody in a red hoodie who walks down the side aisle. Between two reels the picture goes dark, and in the dark all heads turn. Then they look at the film again. The one marked HOLD stands at the rear door and holds it open. The carpet rolls are stacked beside it, by size
- **Side route:** the rear corridor from the arcade: light on a button, a mannequin that stands wherever the light went out
- **Three players:** goes with the film · runs, and row by row they stand up · films the screen, and sees himself film it
- **Hides:** `hide_row_mid` (row, poor, 9 m) · `hide_row_back` (row, good, 1 m). With neighbors
- **Caught:** scene 7 of `17-blood-and-death.md`, *the front row*
- **Item / step:** light 5: the dark parts of a film. The known way 5: from memory. An answer. Third chase of five, and the only one in which nobody runs
- **Expect:** "I know this route." **Counter:** they do, and it feels great, until the last corner
- **Idle:** the film gets shorter of light by itself. **NG+:** one seat is free, and folded down. **Difficulty:** length of the dark pictures. Slot 13, its HIDE+ version plays in c4.21
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0 | **Hunted:** 2.5 | **Tension:** 7

### c4.21_good_night
- **Where:** `home_floor` and `home_beds` **(14)**: `home_entry`, `home_dining`, `home_14`, `home_landing` **(new)**, down to `bellamys`. Beside the way: `home_stock_center`, `home_room_20`
- **Do:** walk through made-up rooms, switch lamps, hide
- **Objective:** "Get back to Bellamy's"
- **Done:** player is on the store stairs, or in the store by any other way
- **Enemy:** Peeky as shoes, hands, a shadow on walls without ceilings; figures wherever it is dark. **Light:** twenty rooms, each with one warm lamp, open to the black above. **Sound:** carpet swallows steps, the kitchen floor gives him away; a lamp switch; three notes
- **Mind:** "I know this. I saw it all from above." On the monitor it looked warm
- **Beat by beat:** He is putting the house to bed. He goes from room to room as a parent would, children first, straightens a pillow and clicks the lamp off. Every lamp he switches off makes a dark room, and what sits in the dark can move. Six at the dining table. In room 14 stands Danny's own desk, ninety-nine dollars, the lamp with the same click, a closet with slats that never quite shuts. One sits at the desk with Danny's sleeping bag round its shoulders. The player may switch a lamp on again: that stops the figures, and it means that somebody is still up, so he comes to see. Under a bed: the mattress dips. He tucks in the empty bed above you, then his hand comes down, finds your sleeve and puts it back under
- **Side route:** the closet of room 14. Its back is a real staff door; the decorators needed a wall there and built a closet front over it. Ten steps down to the landing, out of sight, and Mom's voice about exactly this. Danny says "Not the closet." The player may overrule him; inside, one hanger turns once and hangs still. Or the long way through the stock room
- **Three players:** follows two lamps behind him · turns every lamp on and leads him in circles · films the one at the desk; when the phone sinks the chair is turned
- **Hides:** `hide_bed_14` (under, poor, 2 m) · `hide_closet_14` (locker, good, 2 m); and twelve more. **The kind they used most tonight is occupied**, visible from four meters: a figure in Danny's own posture. It does nothing. It was there first
- **Caught:** scene 6 of `17-blood-and-death.md`, *the ankles*
- **Item / step:** hiding 5. The longest search of the night and the gentlest: nobody runs, nobody is angry
- **Expect:** the closet kills. **Counter:** the closet is the way out. He was five when he stopped looking into it
- **Idle:** he finishes the house and goes. **NG+:** room 14 has a second bed. **Difficulty:** lamps per minute; Lost: he turns back once. Slot 13 HIDE+
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0 | **Hunted:** 3.5 | **Tension:** 8

### c4.07_help_arrives
- **Where:** `panel_bellamys`, then `bellamys_window_r` (`pose_bell_r`). Beside the way: `bellamys_counter`
- **Do:** throw one switch, pose, hold breath
- **Objective:** "Restore circuit A," then `DON'T MOVE.`
- **Done:** officers leave (20 s)
- **Enemy:** Peeky, directly behind you, a hand on your shoulder. **Light:** Generator with circuit A, window spots, sweeping flashlights. **Sound:** Stalked → radio chatter
- **Mind:** hope. So much of it
- **Beat by beat:** The hand only used the switch; one push and A is back, and with it the window spots. Outside, a motor; the shutter goes up from outside, with a key. Voices! Two flashlights. And Danny stands in the window between the figures, where the wires are, when a hand settles on his shoulder. A flashlight crosses your face. "Huh. Creepy window." "Lady's called six times. Says her son's in here." "It's probably part of the show." "Come on, it's dead in here. Put the shutter down, would ya?" "And put the chain back. It's not our mall." Steel comes down. Then one hears the chain, link by link. You can call out or move at any time. He is faster, and very careful; reload
- **Side route:** call out (`night_refusals`). It is allowed, it is heard as a noise in an old building, and it is the worst moment to move
- **Three players:** holds still · shouts · holds the phone up, and an officer waves at the light: "They got little cameras in 'em."
- **Hides:** `hide_rack_1` (rack, poor, 3 m) · `hide_bell_cupboard` (locker, good, 7 m). The second is the counter's tall cupboard beside the panel. They would not find him there either
- **Caught:** scene 2 of `17-blood-and-death.md`, *the tape measure*
- **Item / step:** standing still 5: help looks at a mannequin. Calling for help 5. Circuits 7. The dial is back at 0
- **Expect:** chat screams YELL. **Counter:** the rescue looks right at you and sees a mannequin. Four hours ago he won a contest for this
- **Idle:** idling is the correct play, and it's awful. **NG+:** one officer looks a second longer. **Difficulty:** 0.8
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.4 | **Hunted:** 1.0 | **Tension:** 9

### c4.08_credits
- **Where:** `shutter_panel`, set `bedroom`, then `volt_tvwall`
- **Do:** hold UP, run, then anything at all
- **Objective:** "RUN"
- **Done:** player notices the screen moves, and walks backward out of it
- **Enemy:** none. **Light:** FakeMorning → Blackout with one TV on. **Sound:** EndingWarm → Credits → a TV speaker
- **Mind:** "GG."
- **Beat by beat:** Exactly the plan: DOWN is dead, A is on, UP holds. The shutter rises. Sunrise. We're in **third person** again, slightly too high. Cut: his room, morning. Mom, through the door: "I'll wait for you." Danny, to the webcam: "So yeah. That's twenty-four hours. Go hug your mom or whatever." Mom again, *identical* take: "I'll wait for you." Credits roll. Any mouse movement nudges **the whole credits screen**. Back up: it's playing on a TV in VoltHouse. You never left. On the one lit screen, live, the panel at the front doors: cover off, the motor's wires drawn out, coiled and tied with yellow thread. The winding handle is out of his bag and back on its hook at the information desk, where it belongs. `where did you go . it went white`, with `[E] Answer`
- **Side route:** in the false home the closet door is shut. It never shuts
- **Three players:** notices the closet · puts the gamepad down · starts an outro
- **Hides:** `hide_volt_island` (cover, poor, 2 m) · `hide_volt_carton` (box, good, 9 m). Not needed
- **Item / step:** front shutter 6: undone (third and fourth undoing: the motor, and the handle taken out of his hands). From now on there is only the crank. An answer
- **Expect:** streamers say "GG" and reach for the outro. **Counter:** their own hand on the mouse gives it away
- **Idle:** credits loop, and the names start to be chat usernames. **NG+:** the credits list your endings. **Difficulty:** none. The only fake-out in the game; 90 s at most and Esc always works
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.9 | **Hunted:** 0 | **Tension:** 4

### c4.22_eight_plates
- **Where:** `volt_center`, the floor in front of the dead wall
- **Do:** lie there, listen
- **Objective:** none; then, on the phone, in his own words: *how does he get out?*
- **Done:** the chair at the other end has been drawn back, or he has left the shop
- **Enemy:** none. **Light:** Blackout, one standby lamp. **Sound:** the walkie-talkie: bubbles, porcelain, a chair. Nothing else in the building
- **Mind:** empty. "Was that all?"
- **Beat by beat:** He stays on the floor for a while. "What was the plan? Nobody was ever gonna... there's one guy. I'm doing this for *one guy*." The walkie-talkie lies beside him, still on. In the other room somebody lays a table. Plates are set down, one after another. The player counts, because by now they count everything. Eight. A chair is pulled out. Somebody waits. Danny crosses out his list. *light. phone. front door. home.* are all done or useless. He writes one line under it
- **Side route:** say "Hello?" into it. The chair stops
- **Three players:** turns it down · answers · does not film; there is nothing to show
- **Hides:** `hide_volt_island` (cover, poor, 3 m) · `hide_volt_carton` (box, good, 7 m). Not needed
- **Item / step:** walkie-talkie, second use, and its rule: bubbles alone, he is out; humming, he is at home. Counting 5
- **Expect:** the voice on the radio speaks to him. **Counter:** it lays a place for him
- **Idle:** idling is the scene. **NG+:** nine plates. One is put back. **Difficulty:** none
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 2

### c4.23_he_lives_here
- **Where:** the site door `ew_site`, then `ew_street` and `ew_court` with `ew_table` **(new)**, `ew_portrait` with `ew_portraits` **(new)**, `ew_salon` **(14)** with `ew_mirror` **(new)**, `salon_book`, `salon_lamp`. Beside the way: `pets_center`, `travel_center`
- **Do:** look at somebody's home, take a key, become furniture
- **Objective:** "Find out how he gets in and out"
- **Done:** car key taken and the wing left by the east stairs. Whoever leaves without the key gets it from the hook at the stairs, tag to the front
- **Enemy:** he comes home. Under a sheet he passes; whoever stands in the open is taken. **Light:** Generator behind paper, one salon lamp, night through the wing's own skylight. **Sound:** bubbles, a needle through thick cloth, three notes
- **Mind:** "If he gets in and out, so can I." Fear has turned into curiosity and something like pity
- **Beat by beat:** Through the plain site door everybody has walked past all day. Sheets over benches, but the floor is swept and the plants are watered. One old fish, fed today. By the dry fountain a table for eight; seven are seated already; at the eighth plate a packet of peanut butter crackers. In the portrait studio the family photographs: the same seven, same order, same smile, a print for every year, 1996 to 2025. The next frame hangs empty. In the salon a lamp, a mending basket, an appointment book: seven names every Friday, and an eighth line, `De`, copied like that every week since 1996. Tonight it is crossed out. Beside it: `Danny`. Then the site door. Sheet over the head. Seen only through cloth: he sits down in the salon chair, threads a needle, and mends the smile, with a small dry sound. The fur has come open at the waist. Under it runs a seam, all the way round, the kind that lets a figure be taken apart for transport. He sews over it. He tries the smile. He goes. After a while, far off, the lift bell. When the player stands up, the chair at the eighth plate is a hand's width further out
- **Side route:** travel agency (all posters say *one way*), kennel, the key bar's window. The fourth photo of the strip is stuck to his mirror
- **Three players:** turns the walkie-talkie off first, it squeals near its twin · looks at everything and is caught standing, two steps from a sheet; he has time · films the portraits; under a sheet the phone would glow
- **Hides:** `hide_salon_dryer` (sheet, poor, 3 m) · `hide_salon_back` (curtain, good, 7 m). Or any dust sheet: become furniture
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood:** In the mending basket an old collar of the costume. The inside is dark and stiff. (whoever wore it first; old, brown)
- **Item / step:** repair kit; car key, tag SAYER. Standing still 6: the seven at the table do it better. Counting 6: in the hairdresser's second mirror one sees the back of Danny's hoodie. There is a chalk tick on it
- **Expect:** the monster's lair: bones, dark, a trap. **Counter:** it is the best-kept room in the building
- **Idle:** the bubbles. **NG+:** the empty frame has a hook now, and a light. **Difficulty:** how long he stays
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0 | **Hunted:** 1.0 | **Tension:** 7

### c4.24_level_p
- **Where:** the east stairs `park_stairs`, `car_park` and `park_lobby` **(14)**: `park_wagon`, `park_ramp`, `park_vending` **(new)**, the lift's second door `lift_b_e_door`. Beside the way: `park_booth`, `boiler_center`
- **Do:** stand still, walk, use a key
- **Objective:** "He has a car. Find it."
- **Done:** ramp seen, and the lift reached
- **Enemy:** Peeky; he comes to sit in his car, as every night. **Light:** one movement lamp per bay, on Generator: it comes on over whoever moves and forgets whoever stands. **Sound:** relays, his own shoes, springs, a belt
- **Mind:** "He's got a car. Cars need a road."
- **Beat by beat:** Down the east stairs. A black hall; one lamp comes on above him, and goes out behind him. One wagon, washed, waxed, on flat tires, on the dashboard a ticket: 14 JUN 1996. It faces the ramp, and the ramp is a wall of grey block, painted over years ago. The pay machine still runs: LOST TICKET. AMOUNT DUE $87,656.00. Eight dollars a day. He has a car, and he never left. Then at the far end a bay lights up. Then the next. Under the wagon, or behind a pillar: the springs give, the driver's belt clicks. The other belt is fastened too, over a blouse and shorts, folded, and a pair of sandals. He sits. Then he notices what the player touched, and lamps begin to walk in circles
- **Side route:** the attendant's booth: a stool, a radio, a view of all lamps at once. With the key: headlights, the boot
- **Three players:** stands still until his own lamp forgets him, then sends the mouse to light other bays · runs, and the lamps draw a straight line to him · turns the headlights on for the picture: a shape between every pair of pillars
- **Hides:** `hide_under_car` (under, poor, 2 m) · `hide_boot` (deaf, good, 4 m). And every pillar: **stillness hides, light shows**
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** light 6: your own lamp gives you away, the lesson of the toilets on the size of a field. Mouse, second use. In the lobby a vending machine: B4, crackers, his bus money
- **Why:** "take the car?" The ramp was walled up in 2019 (0.15)
- **Expect:** a car chase, or the car starts. **Counter:** it has not started for ten years, and he waxes it. The lift takes fourteen seconds to come. It comes from above the top floor; that is where it waits when nobody calls it
- **Idle:** his lamp goes out, and he is safe. **NG+:** the ticket is made out to today. **Difficulty:** lamp time 8 / 6 / 4 s
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0 | **Hunted:** 2.0 | **Tension:** 8

### c4.25_above
- **Where:** lift with the blank button, `cat_ring`, `cat_home` **(14)**, his four chairs: `cat_chair_fountain`, `cat_chair_wc`, `cat_chair_camp`, `cat_chair_bell` **(new)**. Beside the way: `cat_ladder_home`, `cat_ladder_exit`
- **Do:** press the blank button, walk, look down
- **Objective:** "See where he goes"
- **Done:** player reaches the roof hatch
- **Enemy:** none in reach. Nothing comes up while he is seen below. **Light:** light rising through every fitting. **Sound:** wind in a duct, his own steps on the steel, the ones he has heard all night from below
- **Mind:** "Fine. Where do *you* go?"
- **Beat by beat:** Steel walkways over the ceilings. All night there were steps up there, and dust. Here is why: along the way stand folding chairs. One over Bellamy's, one over the toilets, one over the player's own camp, one over the fountain where the first take was filmed. Beside each a paper cup of popcorn, full to the rim. He sat here and watched the whole show. Danny sits down on the last one, to see. The view is wonderful. That is the bad part. "...He's got a better angle than me."
- **Side route:** along the walkway over Home: twenty rooms like a doll's house, every bed made, and in each room one chair turned to the way the player took. Two folded ladders; each lets itself down with a pull
- **Three players:** looks in pieces · leans over the glass roof · films from above, the largest crowd of the night
- **Hides:** none, and that is what this place is about: every hiding place they trusted had a chair above it. Ways out at any moment: the lift, two ladders, the hatch
- **Item / step:** watching 6 and hiding 6 meet. All four rows of the night (light, phone, hiding, counting) can be seen from one chair
- **Expect:** he is behind you. **Counter:** he walks far below, small, setting a cone straight. Look too long and he stops, and lifts his head
- **Idle:** he mops round the fountain. **NG+:** there is a second chair beside the last one. **Difficulty:** none
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 4

### c4.09_crackers
- **Where:** `roof_edge`, `roof_seat` **(new)** on the roof **(14)**
- **Do:** sit, eat, empty the backpack
- **Objective:** "Eat something"
- **Done:** crackers eaten and all bag items looked at
- **Enemy:** **none can spawn until c5.21.** **Light:** night sky, a glow from the glass roof. **Sound:** no music. Wind, a road far away, one bird that is too early
- **Mind:** empty. Good
- **Beat by beat:** The hatch. Sky, gravel. Nothing of his is up here; the dust on the ladder was untouched. Danny on the ground with peanut butter crackers. No jokes. He empties the backpack: power bank, CHARGED THIS FOR YOU. The photo strip: "What was I looking at?" Gauze, and he puts that back without a look. The camera's pouch, unzipped, empty; he says nothing. The auto-follow rig. It's still in the shrink-wrap. He turns it over twice and puts it back. The phone clock says 3:12. It's said 3:12 for a while. Then the home video starts, for everybody: "Okay, now close your eyes. No looking till I say—" "The camera too!", a father's palm over a lens, "It's closed, bud. I got you. Keep going." `what are you having for dinner`, with `[E] Answer`. And later, for whoever just sits: `you can sit down . nobody minds`
- **Side route:** one round along the edge: the parking lot, the road, twelve meters down on every side. The outside ladder went in 2019; four bolts are left
- **Three players:** sits · wants to climb down, looks, and does not · does not film
- **Hides:** none needed; the hatch lies in sight, shut
- **Item / step:** the longest real rest of the night. The objects say what he does not. An answer. The album takes 0614 now, if they've put it together (c4.92)
- **Expect:** they don't trust the quiet. **Counter:** four real minutes of it. They need to be soft for what's next
- **Idle:** he eats slower. Somewhere in there, once: "If I'd posted that... it'd be the good one. I'm not posting that." **NG+:** the shrink-wrap has been opened. **Difficulty:** none
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c4.10_unique_viewers
- **Where:** `roof_seat`, then `roof_signal`, where the bar appears
- **Do:** Signal minigame with the phone, listen, scroll, send
- **Objective:** "Get a signal"
- **Done:** voicemail 5 ends and the text is sent
- **Enemy:** none. **Light:** the phone screen, turning warm orange when she speaks; behind it a sky that is not quite black any more. **Sound:** Mom, very low
- **Mind:** one bar. "Fine. How many were there?"
- **Beat by beat:** Voicemail 5 starts with no voice at all: a room, a laptop, and coming out of the laptop, Danny's footsteps and a line he said a minute ago. Five seconds of that. Then she speaks. The phone opens the full analytics page. The player scrolls. **Views: 11. Unique viewers: 1.** One bar means one text, and **it writes itself**, whatever keys are pressed, from what he did all night (09, section 2.2). A quiet night: `can you co`, taken back letter by letter, "...She hates driving at night.", then `im fine go to bed`. A night in which he answered her: `can you come get me`. A night in which he filmed: the same, and then a second line, `main doors. leave your headlights on`. The player only presses Send. His list is one word long: *Mom.*
- **Side route:** scroll up instead of down: the whole thread with her, back to spring
- **Three players:** reads the whole thread · scrolls straight down · wants to read it out and cannot
- **Hides:** none needed; one could go back down the hatch, and he doesn't yet
- **Item / step:** calling for help 6: it was she, the whole time. The phone finishes setting up something it has asked about since 2023: the bar goes, and a small Wi-Fi handset stays (0.14)
- **Why:** "stay on the roof?" *Come:* she will be at the front doors, and she must not come in. *Fine:* then he had better be. *The headlights:* then there has to be a door, and a good one. The fear changes owner, and that is where the resolve comes from. He sits until the sky turns grey
- **Expect:** they'd filed the account under *threat*. **Counter:** their own suspicion turns into guilt. Nobody explains it
- **Idle:** the message replays from the laptop part. **NG+:** **Unique viewers: 2.** **Difficulty:** none. Not filmable
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 5

**Chapter 4 total: 48.5 min.** Optional: c4.90, c4.91, c4.92 (9.1)

---

## 6. Chapter 5: "Hour 24"

Every rule at once. Catches count across the whole chapter, and none of them is an ending: 0.6, and 09 section 3.6.

**The chapter in one breath.** The mall is in perfect order again and one plinth is empty. He goes down because he has somebody to go down for. Everything learned in four hours is needed once, in three minutes. After that he is asked three times, more and more quietly, to stay.

### c5.21_last_round
- **Where:** roof to entrance by any way; `camp_sofa` / `camp_pit` / `camp_row`, `info_hook`. Beside the way: `pose_doors`, `gallery_rail`
- **Do:** walk, take the handle
- **Objective:** "Get to the front doors"
- **Done:** handle in his hands, entrance reached
- **Enemy:** none can spawn. **Light:** Generator with every shop light off, exit signs, the first grey in the glass roof. **Sound:** ventilation, one tap that does not drip
- **Mind:** tired and clear. He knows the way without a map, and since the roof he knows whom he is walking for
- **Beat by beat:** 04:40. Nobody. The mall has been closed properly: grilles down as in the evening, each a hand above the floor so that he can lift it; chairs up; cones straight; every figure back in its window in yesterday's pose. At his camp the bag stands packed, zipped, and beside it the wind-up mouse, wound. The handle hangs on its hook. Next to the front doors, new, an empty plinth. "...It's nice in here. When it's done."
- **Side route:** every place they loved. All are tidy
- **Three players:** listens to the walkie-talkie: somebody has switched it off · goes straight through · says goodbye to the rooms; the count does not move
- **Hides:** `hide_info` (cover, poor, 8 m) · `hide_photo_booth` (booth, good, 24 m). Everywhere, and no reason to
- **Item / step:** handle, mouse. The known way 6: the same rooms, corrected
- **Expect:** an ambush in every window. **Counter:** perfect order. It is worse than the dark
- **Idle:** the mouse runs a small circle and stops. **NG+:** the bag is packed for two. **Difficulty:** none
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c5.01_the_crank
- **Where:** `main_doors`, `shutter_shaft` **(new)**
- **Do:** Crank minigame
- **Objective:** "Crank the shutter open"
- **Done:** dial at 42 (30%), chase starts
- **Enemy:** Peeky, permanent chase. **Light:** Generator → Blackout, cold emergency strips, a strip of blue morning under the steel. **Sound:** crank ratchet, silence → Chase
- **Mind:** he wants it done
- **Beat by beat:** Danny: "If I go out there, I'm not coming back in. ...So." The crank is loud. The first forty turns are slack. At 40 he stops and waits for the handle to come back, as it always has. **This time nothing turns back.** "...Don't turn around." 41. 42: a hand's width of blue at the floor. In the glass of the ticket window something mostly yellow. He lunges over Danny, long and soft and fast, and the big head strikes the steel with a hollow knock. The seam opens from the ear to the neck. For less than a second, in the blue strip: no man in there. A painted face, a mannequin's, with Sam's cheekbones and lowered eyes, looking down at him. Then a palm covers it. He needs three seconds to put himself in order. That is the head start
- **Side route:** wind down the nearest grille first, as a barrier; it costs him two seconds more
- **Three players:** counts the turns · winds like mad · counts aloud with the one viewer, who is typing and does not finish
- **Hides:** `hide_info` (cover, poor, 17 m) · `hide_photo_booth` (booth, good, 36 m). See c5.02
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood:** The handle turns in a wet hand, and this time nobody wipes it. The seam tears, and nothing runs out: he is the only one here who cannot bleed. (Danny; fresh)
- **Item / step:** front shutter 7: the last time, first part. What he is (0.12)
- **Expect:** "Finish cranking!" **Counter:** they can't. They've seen the goal; now it's taken away
- **Idle:** he's in no hurry until you touch the crank. **NG+:** he's holding the other side of the crank. **Difficulty:** none. The same for every player. Reduced sensitive content: the face stays in shadow, the knock and the palm remain
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.1 | **Hunted:** 0.5 | **Tension:** 8

### c5.02_the_loop
- **Where:** `main_doors`, `esc_bottom`, `esc_top`, `gallery_e`, `gallery_s`, `food_center`, `stairs_f_door`, `stairs_g_door`, `atrium_glass`
- **Do:** run, wind down a grille, topple cones and trays, slide, hide once
- **Objective:** "RUN"
- **Done:** player steps onto the glass floor
- **Enemy:** Peeky, chasing, one hand at his head. Looking back speeds him up. Mannequins line the route, frozen, pointing the way. **Light:** Blackout, strips, strobe-free. **Sound:** Chase, with your own ragged breath
- **Mind:** no thoughts. The legs know the way; they drove it laughing
- **Beat by beat:** Up the stopped escalator, then the scooter loop backward: east gallery, south gallery, between the tables of the food court, and down the west stairs back into the street. Everything learned is used once, and each has its place on the lap: cones, still down if they knocked them over in c1.10; the coin tin down the west stairs; the mouse to the left while he runs to the right; a grille wound down one turn; the lamp of the upper toilets, which goes on behind him and shows how far; the corner of the eye for the playhouse across the opening. Doors stand open. In the windows figures turn their arms. Two vacuums cross. He uses the "I'm here!" voice from *ahead* of you. Danny: "Quit doing my bit!"
- **Side route:** the rear corridors, both storeys: shorter, dark, light on a button
- **Three players:** never looks back · looks once · holds the phone backwards over the shoulder: that is looking
- **Hides:** `hide_locker_sec` (locker, poor, 9 m) · `hide_photo_booth` (booth, good, 65 m). The booth lies on the lap. **Hiding here means staying.** He straightens the curtain, like Gary. He sits down outside. He does not look in. He would wait for years
- **Caught:** scene 8 of `17-blood-and-death.md`, *the shears*
- **Item / step:** the known way 7; hiding 7: a decision. Coin tin, mouse, third use
- **Expect:** they look back. **Counter:** they've known better for two hours
- **Idle:** caught. **NG+:** the route is mirrored for one stretch. **Difficulty:** his speed 90 / 100 / 108%. Slot 14. Catches as in 0.6
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.0 | **Hunted:** 3.0 | **Tension:** 10

### c5.03_the_glass
- **Where:** `atrium_glass` to `chapel_center`
- **Do:** crawl the last two meters, fall
- **Objective:** none
- **Done:** landed
- **Enemy:** Peeky steps onto the glass with you. **Light:** first blue in the glass roof. **Sound:** one crack, held breath, then everything
- **Mind:** "No, no, no."
- **Beat by beat:** The crack from c3.06 spreads with every step. It holds a mannequin. It does not hold two people. Danny: "Don't step on that. Man, please, you're too heavy." He stops, one foot in the air, as if he had understood. Then he puts it down, because Danny has moved. "No no no no no—"
- **Side route:** none; the only place in the night with one way, and it goes down
- **Three players:** all the same, for once
- **Hides:** none. **Item / step:** the fall ends the chase; lift and stairs stay usable
- **Expect:** "I'm dead." **Counter:** we drop them somewhere safe
- **Idle:** the glass goes anyway. **NG+:** the glass holds for one extra step. **Difficulty:** none
- **CP:** no | **Min:** 1.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 9

### c5.04_quiet
- **Where:** `chapel_center`, `chapel_candles`, `d_chapel_n`
- **Do:** get up, breathe, carry the *N* candle, follow a draft
- **Objective:** "Find another way out"
- **Done:** `d_chapel_n` used. Glass and a fallen bench lie in front of it; he steps over them
- **Enemy:** none. **Light:** candles, glass dust in the first blue. **Sound:** Chapel, ears ringing
- **Mind:** emptied. And then, slowly, somebody else comes to mind
- **Beat by beat:** Three minutes after the loudest part of the game, the quietest. Phone cracked but alive. If she is on her way, the count is now **0**. Danny: "...Hey. You still there?" No reply. It feels like being left. The angel's hands are lowered; her eyes are carved shut. Fallen yellow fur has candle wax on it, old wax and new. When he sits, the flame beside him leans aside and stands up again, as if somebody had sat down. Then it leans the other way: air comes from the north door. "...Hi again." He takes the candle: "I'm just borrowing this. I'll bring it back."
- **Side route:** sit down. **Three players:** sits · goes at once · says "Hi again."
- **Hides:** none needed
- **Item / step:** a flame shows the way. No objective text names the door
- **Expect:** "Did she stop watching?" **Counter:** yes. Think about why
- **Idle:** he sits in the same spot as c3.05. **NG+:** the second candle is lit. **Difficulty:** none
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 2

### c5.05_eight_plinths
- **Where:** `studio_door`, `studio_plinth_1` to `studio_plinth_8`, `studio_window`. Beside the way: `studio_dressing`
- **Do:** walk between them, corner-of-eye, pose on plinth 8, hold breath, step down
- **Objective:** "Get across the studio"
- **Done:** inspection over, then `d_studio_gen` reached; or the window of 09, section 3.4 A
- **Enemy:** mannequins 1 to 6 on their plinths; Peeky so close in front of 7 that it looks like his own. **Light:** stage lights that follow you. **Sound:** applause, warm and huge, from empty seats
- **Mind:** calm and frightened. He is so tired, and there is a place with his name on it
- **Beat by beat:** The tear in the head is closed with a safety pin. Plinth 8 has a tag: `8 / DANNY`. "...They spelled it right." It's the only place that isn't the floor. The inspection, one last time. Mid-pose the phone lights up in your hand, over the Wi-Fi: **Mom — [E] Answer**. Let it ring and he leans toward the light, and you live. Then: *Mom (1). No message.* Decline or answer and you've moved; survivable only while he's looking at the phone: "Danny? Are you there? ...I can hear you breathing." Then the red light goes out, he turns away, the door stands open with light behind it. **Everything says go.** Whoever stays is let stay: thirty seconds, in five small steps, all of them in 09
- **Side route:** two learned things work. The fuse of the stage lights comes out by hand: dark for him, and for them. And the doll can speak from the far side of the room. The daffodil can still be laid down
- **Three players:** crosses between two waves of applause · dashes, and stands on the plinth anyway · knows how to pose by now
- **Hides:** `hide_studio_flat` (cover, poor, 6 m) · `hide_risers` (under, good, 13 m). He knows them all. The plinth is the hiding place
- **Caught:** scene 5 of `17-blood-and-death.md`, *the stand*
- **Item / step:** standing still 7; counting 7; watching 7: a full house; circuits 7: choosing the dark. A fuse, pulled out for the second time
- **Expect:** ANSWER IT. NO, DON'T. **Counter:** the right move is the one that feels worst
- **Idle:** correct until the breath runs out. Idle after the inspection never counts as staying: he gets down by himself. **NG+:** the tag is blank, and there's a pen next to it. **Difficulty:** 0.8. **Film spot:** N10, before you step up
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.2 | **Hunted:** 2.0 | **Tension:** 9

### c5.06_his_hand
- **Where:** `studio_window`, in front of `studio_plinth_7`
- **Do:** choose without looking: `[E] Take his hand`, or keep walking
- **Objective:** none, ever
- **Done:** passed or taken
- **Enemy:** Peeky, still, his back to her, one hand held out behind him. **Light:** single spot. **Sound:** applause fades to one pair of hands, then stops
- **Mind:** "He's not looking at me."
- **Beat by beat:** On plinth 7 the figure of Nell, painted smile, left hand half raised. In front of her, for the first time, he does not look at us. He has been standing between her and the audience for thirty years. The way to the lift is free. What it takes for the prompt to exist, and what follows: 09, sections 2.3 and 3.5. Center him and it vanishes; look down and it is back. Without it his hand is still out, and there's nothing to press
- **Side route:** walk past, eyes on the floor, eight steps. **Three players:** goes · hesitates · for once does not film
- **Hides:** none needed
- **Item / step:** the last return
- **Expect:** a trap. **Counter:** it's the truest thing in the game
- **Idle:** he waits. He's good at waiting. **NG+:** none; same every time. **Difficulty:** none
- **CP:** no | **Min:** 0.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c5.07_the_door
- **Where:** `lift_b_door`, `lift_g_door`, `main_doors`, `shutter_shaft` **(new)**
- **Do:** ride up, crank from 30% to 100% without turning around, push
- **Objective:** "Open the door"
- **Done:** ending resolves (09, section 3.0)
- **Enemy:** Peeky walks up behind you. He never arrives if you don't look. **Light:** blue dawn over an empty lot; a lamp outside. **Sound:** steps, half a beat late; the jingle on a music box
- **Mind:** ninety-eight turns with the back to the room. The first task of the night, one last time, knowing the price
- **Beat by beat:** The handle is still on the shaft. The dial still says 42. He has left it as it was. (The lift said `LOAD: 1`; from its door on there are steps behind him, half a beat late.) Between 60 and 100: "It gets bored if you don't look. It gets bored if you don't look." The shutter is up. Behind the glass a morning. He pushes. Three centimeters, and a chain on the outside. The dead camera is standing by the door, on nothing, at 2.7 m, REC on. View goes back to **third person**. We're the camera. Danny stops, turns around and looks at us. "...You still got me?" Everything after that belongs to 09
- **Side route:** tie the handle with yellow thread from the repair kit when an arm gets tired. What mended his smile holds the door
- **Three players:** never looks · looks at 60 percent, once · turns to the camera at the end, like everybody
- **Hides:** no reason to
- **Blood:** A red hand on the inside of the glass, with morning behind it. (Danny; fresh)
- **Item / step:** front shutter 7, second part. Light 7: a lamp outside. Calling for help 7
- **Why:** "break the glass?" Laminated. The same contractor, the same chain as upstairs: the second no of the night, planted at nine in the evening and heard at twenty to three (0.15)
- **Expect:** relief, then "wait, he's looking at *me*." **Counter:** he is
- **Idle:** 20 s: "...You still there?" [Film] works here and stops nothing for longer than four seconds. **NG+:** he says it before turning around. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 6

**Chapter 5 total: 16.0 min**

---

## 7. Endings

**Superseded.** `09-endings.md` decides the five endings, their conditions and their scenes (`00-decisions.md`). What follows is the older list of eight; it stays for its sentences and is not to be built.

Every ending bends "I'm here!" one way. Each finished ending fills one plinth on the menu. No names, no percentages.

### 7.1 Which ending plays

Checked in this order. First match wins.

| Order | Ending | Exact condition |
|---|---|---|
| Any time | 1 Dinner | Second push on `main_doors` during c1.01–c1.07 |
| Any time, Ch. 2–4 | 2 Closet | 4:00 in one hide spot **with a door or curtain**, no threat for the whole time, and some input in the last 60 s. Disabled in c1.08 |
| 1 | 3 Number 8 | Third catch in Ch. 5 (0.8), **or** `sanity` = 0 on reaching c5.07 |
| 2 | 7 Take His Hand | `tapes` = 7 and hand taken in c5.06 without centering him |
| 3 | 8 The Viewer | [Film] pressed in c5.07, or 120 s with no input there, game focused, not paused, controller connected |
| 4 | 5 Viral | `clips_night` ≥ 7 |
| 5 | 6 Morning | `sanity` ≥ 60 **and** `reply_mom` = `can you come get me` |
| 6 | 4 The Red Light | Everything else |

**Fairness check** (ledger simulated in story order, all voicemails heard, Mom asked to come): two clips plus the *maximum* death, stare and catch losses still ends at 62, so one or two clips never lock out *Morning*. An average run ends at 64 with five clips and 59 with six, before breathing bonuses. Zero is only reachable by filming at least nine clips while ignoring Mom completely.

After any ending: `Continue` returns to the checkpoint before the branch. After *Number 8* that is c5.01 with catches reset.

### end.1_dinner
- **Where:** `main_doors`, then set `bedroom` from the laptop webcam
- **Do:** go home. One interaction: sit, or eat first
- **Objective:** none
- **Done:** laptop closed
- **Enemy:** none. **Light:** warm line under the door, then the door opens. **Sound:** Mom, EndingWarm, forks
- **Beat by beat:** Danny drops his bag. In the hall a laptop shuts a little too fast. "Mom? I'm here." "Oh! Good. Sit, sit, it's hot." He notices our light on his desk, walks over and closes the laptop **on us**. Black. We hear dinner: laughter, a story about his dad. We can't go in. Credits. `Continue` stays lit. Press it: a fork goes down. "Actually, I gotta run back real quick. I forgot something." Mom: "It'll get cold." → c1.07
- **Expect:** "That's it?" **Counter:** it's complete, and they're the reason he leaves
- **Idle:** plays out. **NG+:** she's set three plates. **Difficulty:** none. Short variant before the call: "You're early!"
- **CP:** no | **Min:** 2.5 | **Cut:** 1.5

### end.2_closet
- **Where:** any qualifying hide spot
- **Do:** stay
- **Objective:** none
- **Done:** 4:00
- **Enemy:** one very polite mannequin. **Light:** a crack of light. **Sound:** muffled everything
- **Beat by beat:** 1:30: "Okay. New plan. I live here now." 2:30: a warm pretzel slides under the door. 4:00: a mannequin opens the door, sees you and closes it again, gently. Danny: "...Occupied." Credits play from inside the closet. Muffled: "Still here."
- **Expect:** a Stanley joke. **Counter:** ours has a pretzel
- **Idle:** needs one input a minute. Truly absent players are left alone
- **NG+:** two pretzels. **Difficulty:** none
- **CP:** no | **Min:** 4.0 | **Cut:** 0.5

### end.3_number_eight
- **Where:** `pose_doors` **(14)**, plinth 8 behind the glass of the front doors, first person
- **Do:** hold still
- **Objective:** `DON'T MOVE.`
- **Done:** 45 s
- **Enemy:** you, sort of. **Light:** Blackout, one new flashlight. **Sound:** a stranger's upbeat intro
- **Beat by beat:** Some night, later. A new creator walks up filming. Plinth 8 has a mannequin in a red hoodie, and we're in it. They pick up a doll and squeeze it. Danny's voice: "I'm here!" Squeeze: "I wish I'd never done this." They laugh. "That's so creepy. I love it." If you move, the flashlight whips around. They back away, watching you. They look away. Your view snaps one step closer
- **Expect:** "I lost." **Counter:** now they know what the mannequins wanted
- **Idle:** correct play. **NG+:** the creator says a line you've heard Danny say. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.4

### end.4_red_light
- **Where:** set `bedroom`, webcam
- **Do:** watch, or press [Film]
- **Objective:** none
- **Done:** [Film], or 60 s
- **Enemy:** none. **Light:** night. Tape over every LED in the room. **Sound:** house noises
- **Beat by beat:** He's home and safe. He narrates brushing his teeth, to nobody. "Mom? Could you turn off the red light, please?" "Honey, there isn't one." He looks at us. Whispers, to check: "...I'm here?" Pressing [Film] kills the picture. In the dark: "...Thanks." If nobody presses it, he sits there with us until the fade
- **Expect:** they watch. **Counter:** the only kind act available is to stop
- **Idle:** he waits with you. **NG+:** he asks us directly. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.8

### end.5_viral
- **Where:** set `bedroom`, webcam, better lights
- **Do:** press [Film] for each take
- **Objective:** `REC`
- **Done:** three takes
- **Enemy:** none. **Light:** ring light, very flattering. **Sound:** applause, just under the fan noise
- **Beat by beat:** 40M views. Strangers lip-sync "I'm here!" in a side window. A knock: "Danny? I saved you a plate." He brightens. "Can you do that again? But like you didn't know I was up." She does it. The player rolls. Again. Take three: a long pause behind the door. "...Is it on right now?" The plate is set down in the hall. Top comment on the upload: `nice video`
- **Expect:** a victory lap. **Counter:** they press the button all three times
- **Idle:** he says, "Rolling?" and waits. **NG+:** 41M. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.8

### end.6_morning
- **Where:** `main_doors`
- **Do:** last pull on the crank, step out
- **Objective:** none
- **Done:** he's through the door
- **Enemy:** none. **Light:** headlights, real sunrise. **Sound:** fists on glass, then EndingWarm
- **Beat by beat:** HUD: `0 watching`. A small shape in the headlights, pounding on the glass. She wasn't watching because she was driving. The view sinks to the floor, as if someone set the camera down. We see sneakers, and slippers. "I'm here. I'm here." For once it isn't him saying it. The car leaves. The camera stays
- **Expect:** a last scare. **Counter:** there isn't one
- **Idle:** she keeps pounding until you turn the crank. **NG+:** she glances at the camera. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 1.2

### end.7_take_his_hand
- **Where:** `studio_window`, then `main_doors`
- **Do:** hold the prompt, lead him, don't look
- **Objective:** none
- **Done:** he sits down beside plinth 7
- **Enemy:** Peeky, led. **Light:** stage lights go out one at a time. **Sound:** jingle, music box, then a real song's last chord
- **Beat by beat:** Porcelain fingers close. He's gentle. You lead him by feel to plinth 7. Danny squeezes the doll: "Sammy?" The lens fogs. Danny, eyes on the floor: "She was talking to you, man. It was never part of the show." He sits. The red dot goes out. The doors upstairs open on their own. Outside, quietly, to no camera: "Okay. I'm here." If you asked Mom to come, she's there
- **Expect:** the hug that kills. **Counter:** the only time not looking is kindness
- **Idle:** he holds your hand as long as you like. **NG+:** no change. **Difficulty:** centering him once breaks it; he lets go and c5.07 plays
- **CP:** no | **Min:** 3.0 | **Cut:** 1.2

### end.8_viewer
- **Where:** `main_doors`, from the camera
- **Do:** press [Film], or do nothing for two minutes
- **Objective:** none
- **Done:** picture ends
- **Enemy:** none. **Light:** dawn → black. **Sound:** audio only
- **Beat by beat:** The picture dies. The sound goes on: his steps, a door, birds, a car, Mom. "Is it off?" "Yeah. It's off." They drive away. He got out, and you don't get to see it. The title on the menu now reads **0 WATCHING**
- **Expect:** "Did it crash?" **Counter:** the audio is full and alive, and the menu answers within 40 s
- **Idle:** see c5.07. **NG+:** the title stays at 0 until a new run starts. **Difficulty:** none
- **CP:** no | **Min:** 1.5 | **Cut:** 0.7

### ep.01_no_footage
- **Where:** black screen with an evidence player. Runs after endings 3–7
- **Do:** scrub the footage left and right, play, pause
- **Objective:** "Item 1: memory card"
- **Done:** last clip watched
- **Enemy:** none. **Light:** UI only. **Sound:** two officers, bored, then not
- **Beat by beat:** Mall recordings: erased. The card survived. Replays use Danny and camera paths recorded from the player's own c1.01 and c1.11. "Kid says he was alone." "Mm-hm." "Then how tall is whoever's holding this?" Pause. A ruler of store shelves in the frame. "...Nine feet?" The footage keeps playing after Danny walks out of the shot. Cut. Menu
- **Expect:** they've been saying "who's filming" for two hours. **Counter:** we answer *how tall*, not *who*
- **Idle:** the player auto-advances. **NG+:** a second file: `Item 2`, the length of your run. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.5

---
## 8. Co-op campaign: "Collab"

**Superseded.** `16-two-player-and-modes.md` decides two players, and the ids are the ones used there (`00-decisions.md`, 1). What follows is the older plan and is not to be built.

Danny (312 subs) and Zoe, *ZoeAfterDark* (4,100 subs). Neither one forgets it. First person throughout. Same mall, same closing time, same rules of 0.12 to 0.18, about 57 minutes, separate save. Host is authoritative.

**What is different from playing alone.** A friend beside you; other cutscenes; and more to do: nine jobs that exist only here and that one person cannot do. Bait and cart, two descriptions of one room, two hands on one panel, eyes and feet, starter and valves, UP and A, two poses, two prompts on one tape, a door that one has to hold for the other.

**Co-op rules**
- Mannequins freeze if **either** player sees them. Peeky goes to whoever centered him **last**.
- A caught player is posed on the nearest plinth; the partner has 30 s to pull them down. Both caught reloads the checkpoint.
- **Hiding:** a place holds one, the booth two. He learns the kinds of both together. The one outside hears what the one inside cannot.
- **Straying:** both may go anywhere at any time. No door waits for two people; if a job needs two, the first one there finds out by trying.
- **Phones** as in 0.14, one each: No service, one viewer each on the mall's Wi-Fi. Calls between them fail; they talk over two **walkie-talkies** from the information desk. Sometimes there are three on the channel: bubbles, a chair.
- **He plays them against each other gently.** What he does for one, he takes from the other: one jacket is brushed, the other one's torch is hung back on its hook.
- Pings (look / don't look / wait / here) cover players without voice chat.
- **Disconnect:** Zoe or Danny becomes a mannequin on the next plinth. Solo fallback applies until they rejoin at the next checkpoint.
- Difficulty: 0.8 for both. Story fields not listed use the defaults in 0.7 and 0.10. Scares both can see are always the neutral version (10); phone, chat and messages bend for each alone.

**Their list**, on both phones, in two handwritings: *light. engine. front door. home.* Zoe adds: *title.*

### Act 1: "Collab"

### co1.01_who_goes_first
- **Where:** `spawn_main` | **Do:** each records an intro; sync a clap on three | **Objective:** "Film the intro. Together."
- **Done:** clap within 150 ms, or five tries | **Enemy:** none | **Light:** ClosedNight | **Sound:** NightFun
- **Mind:** Danny is happy that somebody came. Zoe is happy that there will be two thumbnails
- **Place:** a mall closed ten minutes ago: carts nested, chairs up, the front shutter already down behind them. Gary's car leaves. They wave at the tail lights
- **Side route:** each may film a take alone in another corner; the other hears it over the hall
- **Three players:** counts in properly · claps too early · talks over the other one's intro
- **Hides:** `hide_photo_booth` (booth, good) · `hide_info` (cover, poor), as jokes | **Item / step:** two cameras, one stick. Whose hand is in whose picture
- **Expect → counter:** they argue about names on the title. So do the characters. Zoe: "It's alphabetical." "It is not alphabetical." | **Idle:** the other one starts without them
- **Solo fallback:** partner's intro plays as a recording | **CP:** yes | **Min:** 3.0 | **Cut:** 0.4

### co1.02_challenge_night
- **Where:** `bellamys_window_r`, `scooter_start`, `play_ballpit` | **Do:** versus: hold still, race, find the ball | **Objective:** "Best of three"
- **Done:** three rounds | **Enemy:** none | **Light:** ClosedNight | **Sound:** NightFun
- **Mind:** rivalry, warm so far
- **Place:** each round on another floor side: under Bellamy's half-open grille, once round the upper street, through the tunnels of the playhouse. Between the rounds they walk, and both learn the way
- **Side route:** a fourth round for whoever proposes one: hide and seek, ninety seconds. The seeker counts aloud in the dark
- **Three players:** practices first · cheats · commentates
- **Hides:** `hide_rack_1` (rack, poor) · `hide_slide` (box, good) | **Item / step:** standing still 1, known way 1, hiding 1, all three as a game. The seventh figure in the window has won against both
- **Expect → counter:** rivalry makes the finale's choice personal. The scoreboard stays on the HUD all night | **Idle:** you lose by default
- **Solo fallback:** race your ghost | **CP:** no | **Min:** 5.5 | **Cut:** 0.1

### co1.03_one_booth
- **Where:** `hide_photo_booth` | **Do:** hide together, take turns breathing | **Objective:** "Share the booth"
- **Done:** 60 s | **Enemy:** the guard, who has come back for his lunch box, then something that isn't him | **Light:** ClosedNight → Blackout | **Sound:** two heartbeats
- **Mind:** giggling, then very close together, then one of them stops giggling first
- **Beat by beat:** Flashlight, whistle. "'Night, everybody." A car. Then steps again, softer. The curtain is pulled straight for the second time. The lights go off in rows toward them, the way he closed the building. The strip drops
- **Side route:** one hides here, one behind the sofa across the street, and they see each other through the slit
- **Three players:** breathes on the beat · peeks · whispers into the phone, and the cloth glows
- **Hides:** `hide_photo_booth` (booth, good, holds two) · `hide_coffee_sofa` (cover, poor) | **Item / step:** hiding 2; the photo strip, one half each
- **Expect → counter:** giggling. Then the photo strip drops: three people in the booth | **Idle:** your partner has to cover your breath
- **Solo fallback:** c1.08 timing | **CP:** yes | **Min:** 3.0 | **Cut:** 0.3

**Act 1: 11.5 min**

### Act 2: "Split Screen"

### co2.01_bait_and_switch
- **Where:** `toys_stock` **(14)**, `corridor_g_e`, `gallery_n`, `gallery_s`, `atrium_center`, `esc_bottom`, `info_desk` | **Do:** trade Peeky across the atrium by looking; the free player pushes a fuse cart | **Objective:** "Move the cart. Keep him busy."
- **Done:** cart at `info_desk`, Fuses minigame done | **Enemy:** Peeky, chases the last to center him | **Light:** Blackout | **Sound:** Stalked, louder for the bait
- **Mind:** they have tried the front doors (steel, a dead button, 140 turns) and the fire exit (a chain on the outside, the note behind the glass). Now they have a plan, and the plan is each other
- **Place:** the fuses stand on a maintenance cart in the stock room of the toy shop, because Walt left it where he stopped working. The street is the short way, the rear corridor the quiet one, and its light has to be bought every forty seconds
- **Side route:** carry six fuses by hand, in three trips, without the cart
- **Three players:** goes round by the corridor · shouts "Look at him!" too late · films him, and that is looking
- **Hides:** `hide_cart_g` (cover, poor) · `hide_toy_tent` (box, good) | **Item / step:** fuses, two walkie-talkies, the winding handle. Circuits 2. The second gaze rule
- **Expect → counter:** "Look at him! OK stop! STOP!" It's a tennis match, and it breaks when both look | **Idle:** he picks the idle one, slowly
- **Solo fallback:** he follows a wind-up toy | **CP:** yes | **Min:** 6.5 | **Cut:** 0.1

### co2.02_two_versions
- **Where:** `storage_center`, one player at each end; one came by the stairs, one through the backstage corridor | **Do:** describe mannequins to each other, tag one | **Objective:** "One of them isn't the same for both of you"
- **Done:** correct tag, two mistakes allowed | **Enemy:** wrong tags wake one | **Light:** Blackout, two lamps | **Sound:** Dread
- **Mind:** "You're messing with me." For a moment each believes it of the other
- **Place:** wrapped rows, foot tags, Walt's list, one piece of chalk, so one of them has to come and get it
- **Side route:** not tagging it at all and walking on. It comes along, two rooms behind whoever described it wrongly
- **Three players:** goes row by row · tags on a feeling · asks both chats, and the chats disagree as well
- **Hides:** `hide_store_aisle` (cover, poor) · `hide_store_cage` (box, good) | **Item / step:** chalk; counting 2; light is gaze
- **Expect → counter:** "Mine's wearing a hat." "Mine doesn't have a *head*." Each client shows one different figure; only talking solves it | **Idle:** lamps hold
- **Solo fallback:** c3.02 rules | **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### co2.03_watch_my_back
- **Where:** `panel_bellamys` | **Do:** one repairs, one watches, swap when the panel sparks | **Objective:** "Fix it. Take turns."
- **Done:** four wires, two each | **Enemy:** four mannequins | **Light:** Blackout, then circuit A | **Sound:** scrapes only the *watcher* hears
- **Mind:** trust, measured in seconds
- **Place:** behind the returns rail: the watcher has the coats at his back. One hanger swings
- **Side route:** the watcher may stand in the window and look in from outside: a better view, and a pane between them
- **Three players:** reports every scrape · says "all good" · turns the lamp round to film
- **Hides:** `hide_fitting_1` (curtain, good) · `hide_rack_2` (rack, poor) | **Item / step:** circuit A. Afterwards the toilet lamp goes on by itself across the street, and off, and on. Nobody has to go and look. The boss's sign (0.12): a whir, not at them, and the four have their left arms up
- **Expect → counter:** trust, then a swap at the worst moment | **Idle:** the panel cools and gives you time
- **Solo fallback:** c2.05 rules | **CP:** no | **Min:** 5.0 | **Cut:** 0.0

**Act 2: 16.5 min**

### Act 3: "Somebody's Watching"

### co3.01_control_room
- **Where:** one at `security_monitors`, one from `stairs_b_door` to `generator_door` | **Do:** guide by CCTV; the walker's flashlight is dead | **Objective:** "Be their eyes"
- **Done:** walker at the generator | **Enemy:** mannequins freeze on camera; centering your *partner's* Peeky on a monitor feeds him too | **Light:** Blackout | **Sound:** radio static
- **Mind:** the guide feels powerful, the walker feels small. After four minutes it is the other way round
- **Place:** the security door stands ajar, the chair is warm. With A in, the building battery carries cameras and sockets for a while; the engine it cannot turn. The guide has four switches, WEST, EAST, UPPER, BELOW, and may have two on: what is lit he can see, and it can see his friend
- **Side route:** the walker chooses: the ring past the chapel, or straight through storage. In the chapel the camera shows nothing at all, only a candle, and the walker says that it is nice in there
- **Three players:** counts steps aloud · says "left" and means his own · narrates the friend's fear for the stream
- **Hides:** guide: `hide_locker_sec` (locker, poor). Walker: `hide_archive` (locker, good) · `hide_store_wrap` (sheet, poor) | **Item / step:** walkie-talkies; a third voice hums three notes. Watching 5
- **Expect → counter:** the guide feels safe. Then camera 6 shows the security office, from behind them | **Idle:** the walker hears doors
- **Solo fallback:** c4.05 route memory | **CP:** yes | **Min:** 7.0 | **Cut:** 0.1

### co3.02_two_hands
- **Where:** `generator_main`, `boiler_valve_a`, `boiler_valve_b` | **Do:** fetch diesel from the dock, then hold the starter while the other balances pressure in the next room | **Objective:** "On three"
- **Done:** engine catches | **Enemy:** noise-hunting mannequins | **Light:** Blackout → Generator | **Sound:** each hears only their own room
- **Mind:** nobody can see whether the other one is still there. One hears it from the needle
- **Place:** behind the dock door the trailer, eight crates. Two are open. The foam in one has a backpack, the foam in the other a camera on a stick
- **Side route:** wedge the starter with the mannequin hand, and there are two of you for the lanes
- **Three players:** agrees on a signal · starts on two · leaves the walkie-talkie open for the sound
- **Hides:** `hide_gen_grate` (under, good) · `hide_boiler` (locker, poor) | **Item / step:** diesel, carried by two; the engine: lift, shutter motor. "Wait for morning?" COLLECTION 15 JUNE 0900. COMPLETE SET ONLY
- **Expect → counter:** "On three, or *after* three?" | **Idle:** pressure bleeds slowly
- **Solo fallback:** c3.07 | **CP:** no | **Min:** 4.0 | **Cut:** 0.0

### co3.03_double_pose
- **Where:** `main_doors`, `panel_bellamys`, then `pose_bell_l`, `pose_bell_r` | **Do:** one holds UP at the doors while the other throws A back in; then both pose, in sight of each other | **Objective:** `DON'T MOVE. EITHER OF YOU.`
- **Done:** 20 s | **Enemy:** Peeky walks between the windows | **Light:** window lights | **Sound:** jingle
- **Mind:** so close to getting out. And then: *please don't you move*
- **Place:** the shutter rises a hand's width and sinks when A goes off; a white hand has just been at the panel. One runs to Bellamy's, one keeps the button. When A comes back, so do the window spots, and he is on his round. The only places that are not the street are two empty stands
- **Side route:** whoever is at the doors may stay there with his face to the steel: alone, and he passes him first
- **Three players:** steps up early · dives under the rack and leaves the other one alone in the light · holds the phone up like a prop
- **Hides:** `hide_rack_1` (rack, poor) · `hide_photo_booth` (booth, good). He waits until both stands are filled | **Item / step:** front shutter 5; standing still 4. An undoing in front of both
- **Expect → counter:** if one twitches, he takes the **other** | **Idle:** correct
- **Solo fallback:** c3.09 | **CP:** yes | **Min:** 4.0 | **Cut:** 0.2

### co3.04_clap_for_her
- **Where:** `studio_audience` | **Do:** play a tape, clap or ask for help | **Objective:** "Play the tape"
- **Done:** tape ends | **Enemy:** none | **Light:** Flashback1996 | **Sound:** Flashback
- **Mind:** two people see the same thing and are sure that the other one could have done something
- **Side route:** one watches, one walks along the row and looks at faces. One of them looks back
- **Three players:** presses nothing · presses what is there · films the other one watching
- **Hides:** `hide_risers` (under, good) · `hide_control` (cover, poor), not needed | **Item / step:** watching 4: every button works, nobody acts
- **Expect → counter:** one player gets only `[E] Clap`, the other only `[E] Ask for help`. They think they have the same prompt until they talk | **Idle:** the crowd fills in
- **Solo fallback:** T6 | **CP:** no | **Min:** 2.5 | **Cut:** 0.3

**Act 3: 17.5 min**

### Act 4: "Collab Over"

### co4.01_tandem
- **Where:** `scooter_start` loop, ending on `atrium_glass` | **Do:** one steers, one throws things and looks back so the driver doesn't have to | **Objective:** "DRIVE"
- **Done:** both on the glass | **Enemy:** Peeky, faster while looked at | **Light:** Blackout, strips | **Sound:** Chase
- **Mind:** for three minutes they are one person
- **Beat by beat:** The crank, together, to 42. The knock of the head on steel, the seam, the face, the palm (c5.01), and whoever stood further away saw it better. Then the lap, backward. Coin tin, cones, a grille let go; vacuums from the left; at every landing a left or right that one has to call out
- **Side route:** split up at the food court, one through the rear corridor. He follows whoever is looked at last
- **Three players:** calls the corners · leans · holds the phone back over the shoulder, and he is faster
- **Hides:** `hide_photo_booth` (booth, good) · `hide_locker_sec` (locker, poor). Hiding means that the other one drives alone | **Item / step:** the known way 7; the mouse, the tin
- **Expect → counter:** "Is he close?" "Don't ask me that!" | **Idle:** caught
- **Solo fallback:** c5.02 | **CP:** yes | **Min:** 3.5 | **Cut:** 0.3

### co4.02_what_she_got
- **Where:** `chapel_center` | **Do:** sit, breathe, read one private message each | **Objective:** none
- **Done:** both read | **Enemy:** none | **Light:** two candles | **Sound:** Chapel
- **Mind:** close, and then a small cold space between them
- **Beat by beat:** No service, but the messages come over the Wi-Fi, from an unknown number, at the same second. Two flames. When one player stands up, one of them leans after him
- **Side route:** read it out. It is allowed, and nobody ever does
- **Three players:** asks · says "Spam" · films the candles, not the other one
- **Hides:** none, and none needed. Nothing ever happens in this room | **Item / step:** a candle each, for the way
- **Expect → counter:** each phone gets a different offer. Danny's: `there's only room for one of you on the thumbnail`. Zoe's: `he already asked if he could leave without you`. Neither is true. Nothing tells them to share it | **Idle:** candles burn down slowly
- **Solo fallback:** c5.04 | **CP:** no | **Min:** 2.5 | **Cut:** 0.1

### co4.03_wait_or_run
- **Where:** `main_doors` | **Do:** crank from 42 to 140 in turns, push together, then choose in secret: `Wait` / `Run` | **Objective:** "Open the door"
- **Done:** both locked in, 20 s | **Enemy:** Peeky, walking | **Light:** dawn | **Sound:** ratchet, one breath each
- **Mind:** what did yours say?
- **Place:** ninety-eight turns, swapped every twenty: one winds with his back to the hall, one stands beside him and must not turn round. Then glass, and a chain on the outside handles. With two pushing, the old handle bends. There is a gap for one person, **as long as the other one leans on the door**
- **Side route:** tie the handle with yellow thread and wind together
- **Three players:** keeps leaning · is through before the other one has understood · turns the phone round so that both are in the picture
- **Hides:** no reason to | **Item / step:** front shutter 7, for two
- **Expect → counter:** voice chat goes very quiet, or very loud | **Idle:** no choice counts as `Wait`
- **Wait / Wait:** both lean, nobody goes. They slide down with their backs to the glass and laugh. A truck, a whistle on a zipper, a flashlight that comes back and rests on two pairs of sneakers; a bolt cutter. Both leave. The card is blank. They laugh about it in the parking lot. (The footage in co4.04 is then the server copy of the live stream; the file name on screen says so.)
- **Run / Wait:** the runner goes viral. The waiter gets plinth 8
- **Run / Run:** both let go of the door at once, and it falls shut in front of both. The door opens back into the mall, once. They choose again, this time knowing. A second Run / Run gives both *The Red Light*
- **Solo fallback:** the choice is `Wait for Zoe` / `Go` | **CP:** yes | **Min:** 3.5 | **Cut:** 0.4

### co4.04_there_is_no_we
- **Where:** evidence player | **Do:** scrub footage; each client sees a **different** file | **Objective:** "Item 1: memory card"
- **Done:** clip ends | **Enemy:** none | **Light:** UI | **Sound:** one officer
- **Mind:** "But you were there."
- **Side route:** scrub back to the clap of co1.01 | **Three players:** lets it run · looks for the other one frame by frame · screenshots
- **Hides:** none | **Item / step:** counting, one last time: one
- **Expect → counter:** "You keep saying 'we.' There's one person on this footage." Danny's player sees only Danny; Zoe's sees only Zoe. Then they compare | **Idle:** auto-advances
- **Solo fallback:** same | **CP:** no | **Min:** 2.0 | **Cut:** 0.8

**Act 4: 11.5 min**

**Two optional jobs for two (proposals, no line written yet).** **co2.90_two_lamps**, Level P, 3 min: each one's lamp shows him where the other one is, so one has to stand still for the other to walk. **co3.90_table_for_nine**, East Wing, 3 min: one reads the appointment book, one stands at the window; on the last line both their names are written, and one is crossed out. They will not agree on whose.

**Co-op total: 57.0 min.** Canon stays intact: maybe there was never a second person

---

## 9. Lists

### 9.1 The seven tapes

| # | Label | Found | You play | Required |
|---|---|---|---|---|
| T1 | OPENING DAY | c3.03, television cart in the studio | A face in the crowd. Clap | Yes |
| T2 | HOUR 9: HIGHLIGHTS | c3.04, television cart between the archive shelves | The crowd. Clap, tap, ask | Yes |
| T3 | SIGN-UPS | `c2.90`, `info_desk` | Contestant 8. Sign the sheet, wait in line, leave | No |
| T4 | MASCOT TRYOUT | `c2.91`, `play_stage` | Sam. Put on the head, make Nell laugh | No |
| T5 | LITTLE ECHO: STORE DEMO | `c4.91`, `toys_castle` | Nell. Record the doll's lines | No |
| T6 | HOUR 19: RAW | c3.10, `studio_control` | The crowd again, with clean sound | Yes |
| T7 | PEEKY CAM | `c4.90`, `costume_store` **(14)**, the eighth hanger | Sam, inside the suit. Dance | No |

**"Required" never means a barrier.** A tape that was passed by stands on its cart one room further on, at a socket he needs or beside a way he takes, already playing: T1 in the studio, then beside the generator door; T2 in the archive, then in the ring, then by the lift. T6 lies on the control desk through which the way back up leads. Any missed T1 to T6 turns up in the security office (c4.04). Watched tapes can be replayed at any VCR. The number of tapes decides nothing (09).

**Optional beats** (not counted in the core total)

- **c2.90_tape_number_eight** (2.0 min, `info_desk` TV, during c2.04). First person in 1996. You sign on line 8; your hand writes `De—` before someone bumps the table. Ricky: "And you'll be our lucky eight!" The only thing left to do is walk out the front doors. A car horn, a woman's voice: "Hon? Dinner!"
- **c2.91_tape_mascot_tryout** (2.0 min, `play_stage`, on the way through the playhouse in c2.07, or later). `[Hold breath]` to stay in character, `[E] Dance`. Nell laughs until she can't breathe. "I can't see a thing in here." "You don't have to see me. I can see you."
- **c4.90_tape_inside** (4.0 min). From c4.04 on a jingle comes up the dead hoist shaft behind the food court, much too slow. Down there, in the costume store, hang six old suits; on the eighth hanger a camera is running. Before that it can be found, and has no power. Fogged lens, breath, muffled cheers. `[Space] Dance`. Good dancing gets louder cheers. Sam: "Listen to that, Nell. They love you." Stop for ten seconds and the cheers drop enough to hear the doll. Most people dance the whole way through. Going back down for it is a return (09). Peeky is up in the house meanwhile; one hears him on the walkie-talkie
- **c4.91_tape_little_echo** (1.5 min, `toys_castle`, during c4.03). Nell records "Hello! Good luck!" in one take. The clerk says there's room for one more. "I'll save it."
- **c4.92_normal_album** (2.0 min, phone, any time with code **0614**). Home videos, Danny at seven, doing a magic show. Dad is only a voice behind the camera: "I got you, bud. Keep going." The last clip ends mid-trick; the end of it plays for everybody in c4.09. This is what "You still got me?" in c5.07 means

Two more belong to 09 and are only placed here: `c1.07b_supper` (whoever pushes the front doors twice in c1.07 really goes home) and `c2.95_occupied` (once, between c2.05 and c4.06: 75 seconds in one place with a door or a curtain while nothing hunts him; a pretzel, then the politest door in the building).

### 9.2 Voicemails

1. **c2.03:** "Hi, it's Mom. It's your mother. I'm not mad, I just— I made the pot roast, so. I almost did a contest at that mall once, did I ever tell you that? Your grandma made pot roast. ...Anyway. It's in the oven."
2. **c2.03:** "Me again. I was thinking about your old closet. You used to be so scared of that closet. And I'd say, don't look at it, honey. It gets bored if you don't look. ...I don't know why I thought of that. Wear your jacket."
3. **c3.01:** "It's late, so you're probably busy. I set his place, too. I know. I just do it on the fourteenth. You don't have to say anything about it."
4. **c4.01:** "Okay, I called the police. The man was very nice. He said it sounds like it's part of the show. I said it's my *son's* show, and he said, well, there you go. ...You told me not to come. So I'm not coming. I'm just up."
5. **c4.10:** *(five seconds of her laptop: his footsteps, his voice)* "...I don't really know what I'm looking at. It's mostly dark. I keep it on, though. In case you say something."

She never says the username. Voicemail 2 comes back as ten steps in the dark (c4.21), 5 answers a question he asked in c2.01.

### 9.3 Notes

| # | Where | Text |
|---|---|---|
| 1 | `info_hook` | **BREAKERS.** A: Bellamy's. B: Arcade. C: Cinema booth. In that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. Front one slips by hand these days. Use the motor. *—Walt, Maint.* (On the back a pencil drawing of eight plinths) |
| 2 | `toys_counter` | **LITTLE ECHO!** She says whatever you whisper! Holds 3 messages. *Not a monitoring device.* |
| 3 | `cinema_projector` | If the reel runs out, just let it. Nobody's ever in here past nine. |
| 4 | `storage_bench` | **STOCK COUNT:** 60. Recount: 60. Recount: 61. Recount: 60. I'm going home. |
| 5 | `studio_audience` | **THE LIVING WINDOW: OFFICIAL RULES.** 1. Don't move. 2. Smile. 3. If you need to stop, raise your hand. *(Rule 3 is crossed out. Next to it: "looks bad on camera.")* |
| 6 | `archive_office` | **CONTESTANTS.** Seven names, seven numbers. Line 8: `De` and a torn edge. *The handwriting matches the Post-it in c0.02* |
| 7 | `archive_center` | **STUDIO AUDIENCE, ROW A.** R. Kowalski. Deb (from Shoes!). Tina M. Big Walt. Marcy G. Coach Phil |
| 8 | `studio_dressing` | Performer says the lenses fog up after twenty minutes and he can't see out. Told him it's a smile, not a window. |
| 9 | `security_desk` | **STAFF 1997.** ...MASCOT: position eliminated... |
| 10 | `archive_lockers` | We regret the event of the 14th. Audience response made it difficult for staff to determine when the performance had ended. *—Merryfield Guest Relations* |

**Signs that carry the logic of the building:** contractor's note (`exit_glass`), bag over the fire alarm, HAND WINDING 140 TURNS (`shutter_panel`), LIGHTS ARE ON A SENSOR (`wc_w_basin`), DON'T FORCE IT (`play_door`), DIESEL'S ON THE DOCK (`generator_door`), the consignment note (`trailer_crate_8`), Gary's note to Dale (`info_desk`), his logbook and the phone bill (`security_desk`), the appointment book (`ew_mirror`), the parking ticket and the pay machine (`park_wagon`, `park_vending`). Texts: 9.10.

### 9.4 Hidden Peeky dolls

Twelve small plush. Picking one up plays one note of the jingle; twelve complete it. They line up on Danny's shelf in c0.02. With all twelve, there's a thirteenth on the shelf that nobody picked up.

| # | Anchor | From | # | Anchor | From |
|---|---|---|---|---|---|
| D01 | `coffee_counter` | c1.01 | D07 | `boiler_valve_c` | c3.21 |
| D02 | `arcade_claw` (win it) | c1.05 | D08 | `chapel_angel` | c3.05 |
| D03 | `restroom_stall` | c2.22 | D09 | `generator_panel` | c3.08 |
| D04 | `fitting_2` | c2.05 | D10 | `volt_vacuums` (riding one) | c4.02 |
| D05 | `cinema_screen` | c2.09 | D11 | `food_kitchen` | c4.04 |
| D06 | `storage_back` | c3.02 | D12 | `studio_dressing` | c5.05 |

### 9.5 Night film spots

Always filmable while in view. The game only *offers* `REC` when battery is under 25%. A clip takes 5 s. Reward: a chat flood, +18% battery, the crowd for a moment. Filming Peeky means centering him.

| # | Beat | Subject | Peak live count | Views |
|---|---|---|---|---|
| N01 | c2.04 | One doll, bare shelves | 1.1K | 40K |
| N02 | c2.05 | The mannequin copying your crouch | 2.4K | 60K |
| N03 | c2.06 | Peeky under the lamp | 5K | 120K |
| N04 | c2.07 | Eight cabinets awake | 6K | 130K |
| N05 | c3.02 | The sixty-first | 9K | 160K |
| N06 | c3.06 | Feet on the glass | 14K | 210K |
| N07 | c3.08 | Twelve of them, mid-reach | 18K | 240K |
| N08 | c4.02 | Yourself, on TV | 26K | 310K |
| N09 | c4.04 | The floating flashlight | 33K | 360K |
| N10 | c5.05 | The plinth with your name on it | 61K | 520K |

After a big one, Danny says: "...Okay. That was a good one." Then, quieter: "That was a good one, right?" The chapel, T6, the roof and voicemail 5 can't be filmed. The new beats have no counted spot: one may film there, the crowd comes, and it counts for nothing.

### 9.6 Checkpoints

Save id = beat id. Autosave is silent. Every `Setup` must rebuild the full state from that beat alone, **and must accept work that was done early** (one handler per panel, dial, can, fuses, key). *Lost* uses every second one within a chapter, starting with the first.

| Chapter | Checkpoints |
|---|---|
| 0 | `c0.02_refresh` |
| 1 | `c1.01_intro_takes`, `c1.07_dinners_ready`, `c1.08_closing_time`, `c1.09_mall_is_yours` |
| 2 | `c2.01_first_person`, `c2.21_get_your_bag`, `c2.04_good_luck_doll`, `c2.05_bellamys_three_wires`, `c2.06_under_the_lamp`, `c2.22_the_light_comes_on`, `c2.07_arcade_noise`, `c2.23_look_what_i_did`, `c2.09_nothing_happens`, `c2.10_music_is_on` |
| 3 | `c3.01_light_is_looking`, `c3.02_sixty_one`, `c3.03_tape_opening_day`, `c3.21_the_dock`, `c3.05_chapel`, `c3.07_generator`, `c3.09_nells_window`, `c3.10_tape_the_line` |
| 4 | `c4.01_night_lock`, `c4.02_tv_wall`, `c4.04_security_office`, `c4.06_walk_it_from_memory`, `c4.21_good_night`, `c4.07_help_arrives`, `c4.08_credits`, `c4.22_eight_plates`, `c4.23_he_lives_here`, `c4.24_level_p`, `c4.25_above`, `c4.09_crackers`, `c4.10_unique_viewers` |
| 5 | `c5.21_last_round`, `c5.01_the_crank`, `c5.02_the_loop`, `c5.04_quiet`, `c5.05_eight_plinths`, `c5.07_the_door` |
| Co-op | `co1.01_who_goes_first`, `co1.03_one_booth`, `co2.01_bait_and_switch`, `co2.02_two_versions`, `co3.01_control_room`, `co3.03_double_pose`, `co4.01_tandem`, `co4.03_wait_or_run` |

### 9.7 Time budget and tension

| Part | Play min | Of which no control | Something can end the run |
|---|---|---|---|
| Chapter 0 | 5.5 | 0.6 | 0.0 |
| Chapter 1 (two bits, with `c1.21`) | 26.5 | 3.7 | 0.0 |
| Chapter 2 | 38.0 | 0.9 | 5.0 |
| Chapter 3 | 35.5 | 1.7 | 8.0 |
| Chapter 4 | 48.5 | 2.0 | 12.0 |
| Chapter 5 | 16.0 | 1.3 | 5.5 |
| Ending and epilogue | 5.0 | 1.3 | 0.0 |
| **Core first run** | **175.0** | **11.5** | **30.5** |

`c1.21` (2 min) is counted, although it still has to be written (9.9). All optional content adds about 20 minutes, co-op is separate with 57. A careful player may need 200, somebody who knows the way 100. If playtests come in short, do **not** add fetch steps or undo repairs. Lengthen c2.09, c3.02 or c4.09, in that order. If they come in long, cut c4.03 first, then the search in c3.04, then c3.11. Never cut c2.22, c3.21, c4.21, c4.23 or c4.25.

**Minute by minute.** One digit per minute, 0 to 9, `X` is 10. The line under it marks with `!` the minutes in which something that can end the run is near.

```
  0  5112221122 2221111334 4411111144 7766556663 4444777778 8866888882
                                                                  !!!
 60  7776666888 6667777722 2777755511 7788888699 9666366677 7777333666
       !     !!   !   !!      !!         !!!! !! !          !! !
120  7778888899 9944427777 7888844111 1555688XXX 9229999966 33333
      !!! !!!!   !         ! !!!            !!!!      !!!
```

```
10 |                                                                                                        ###
 9 |                                                                 ###                 ###                #### ###
 8 |                                 ## ####    ###              #######              ######      ###      ##### ###
 7 |                    ##       ###### ######  ### ####  ###   ########    ####    ########  #######      ##### ###
 6 |                    ### ##   #######################  ###   ################  ##########  #######     ###### #####
 5 |#                   ######   #######################  ##### ################  ##########  #######   ######## #####
 4 |#           ###   ######## #########################  ##### ################  ####################  ######## #####
 3 |#          ####   ##################################  ##### ######################################  ######## ########
 2 |# ## ####  ####   ######################################### ######################################  #################
 1 |#####################################################################################################################
   +0--1-----------------2------------------------3-----------------------4-------------------------------5----------e---

one column = 1.5 minutes; a digit marks where a chapter begins, e the ending
```

**Beat by beat**

| Minute | Clock | Beat | Length | Tension | Hunted |
|---|---|---|---|---|---|
| 0 | 14 Jun 1996 | `c0.01_cold_open` | 1 | 5 |  |
| 1 | 16:10 | `c0.02_refresh` | 2 | 1 |  |
| 3 | 16:25 | `c0.03_go_live` | 2.5 | 2 |  |
| 5.5 | 17:40 | `c1.01_intro_takes` | 2.5 | 1 |  |
| 8 | 18:00 | `c1.02_mascot_selfie` | 2.5 | 2 |  |
| 10.5 | 18:30 | c1.21_ready_or_not (9.9) | 2 | 2 |  |
| 12.5 | 19:00 | c1.03 to c1.06, two of four | 4.5 | 1 |  |
| 17 | 20:25 | `c1.07_dinners_ready` | 2 | 3 |  |
| 19 | 20:50 | `c1.08_closing_time` | 3 | 4 |  |
| 22 | 21:45 | `c1.09_mall_is_yours` | 4 | 1 |  |
| 26 | 22:40 | `c1.10_scooter_run` | 2 | 1 |  |
| 28 | 23:20 | `c1.11_whos_filming` | 2.5 | 4 |  |
| 30.5 | 23:41 | `c1.12_eighty_four_percent` | 1.5 | 7 |  |
| 32 | 23:42 | `c2.01_first_person` | 2 | 6 |  |
| 34 | 23:45 | `c2.21_get_your_bag` | 2 | 5 |  |
| 36 | 23:50 | `c2.02_exit_wont_open` | 2.5 | 6 |  |
| 38.5 | 23:55 | `c2.03_the_closet_voicemail` | 2 | 3 |  |
| 40.5 | 00:00 | `c2.04_good_luck_doll` | 4 | 4 |  |
| 44.5 | 00:07 | `c2.05_bellamys_three_wires` | 5 | 7 |  |
| 49.5 | 00:15 | `c2.06_under_the_lamp` | 2.5 | 8 |  |
| 52 | 00:19 | `c2.22_the_light_comes_on` | 2.5 | 6 |  |
| 54.5 | 00:24 | `c2.07_arcade_noise` | 4.5 | 8 | 2.5 |
| 59 | 00:29 | `c2.23_look_what_i_did` | 1.5 | 2 |  |
| 60.5 | 00:31 | `c2.08_corner_of_your_eye` | 2 | 7 | 0.5 |
| 62.5 | 00:35 | `c2.09_nothing_happens` | 4.5 | 6 |  |
| 67 | 00:44 | `c2.10_music_is_on` | 3 | 8 | 2 |
| 70 | 00:50 | `c3.01_light_is_looking` | 3 | 6 | 0.5 |
| 73 | 00:56 | `c3.02_sixty_one` | 4.5 | 7 | 1 |
| 77.5 | 01:04 | `c3.03_tape_opening_day` | 3.5 | 2 |  |
| 81 | 01:12 | `c3.21_the_dock` | 3.5 | 7 | 1 |
| 84.5 | 01:20 | `c3.04_tape_hour_nine` | 3.5 | 5 |  |
| 88 | 01:28 | `c3.05_chapel` | 2.5 | 1 |  |
| 90.5 | 01:33 | `c3.06_someone_on_the_glass` | 1.5 | 7 |  |
| 92 | 01:38 | `c3.07_generator` | 4.5 | 8 | 3 |
| 96.5 | 01:47 | `c3.08_lights_on` | 1.5 | 6 |  |
| 98 | 01:50 | `c3.09_nells_window` | 3 | 9 | 2.5 |
| 101 | 01:56 | `c3.10_tape_the_line` | 3 | 6 |  |
| 104 | 02:02 | `c3.11_going_up` | 1.5 | 3 |  |
| 105.5 | 02:04 | `c4.01_night_lock` | 2.5 | 6 |  |
| 108 | 02:08 | `c4.02_tv_wall` | 4 | 7 | 1.5 |
| 112 | 02:14 | `c4.03_toy_alarm` | 1.5 | 7 | 0.5 |
| 113.5 | 02:18 | `c4.04_security_office` | 3.5 | 3 |  |
| 117 | 02:24 | `c4.05_four_feeds` | 3 | 6 |  |
| 120 | 02:29 | `c4.06_walk_it_from_memory` | 3.5 | 7 | 2.5 |
| 123.5 | 02:33 | `c4.21_good_night` | 5 | 8 | 3.5 |
| 128.5 | 02:40 | `c4.07_help_arrives` | 3.5 | 9 | 1 |
| 132 | 02:50 | `c4.08_credits` | 2.5 | 4 |  |
| 134.5 | 02:53 | `c4.22_eight_plates` | 1.5 | 2 |  |
| 136 | 02:55 | `c4.23_he_lives_here` | 5 | 7 | 1 |
| 141 | 03:02 | `c4.24_level_p` | 3.5 | 8 | 2 |
| 144.5 | 03:07 | `c4.25_above` | 2.5 | 4 |  |
| 147 | 03:12 | `c4.09_crackers` | 4 | 1 |  |
| 151 | 03:12 | `c4.10_unique_viewers` | 3 | 5 |  |
| 154 | 04:40 | `c5.21_last_round` | 1.5 | 6 |  |
| 155.5 | 04:43 | `c5.01_the_crank` | 1.5 | 8 | 0.5 |
| 157 | 04:45 | `c5.02_the_loop` | 3 | 10 | 3 |
| 160 | 04:48 | `c5.03_the_glass` | 1 | 9 |  |
| 161 | 04:50 | `c5.04_quiet` | 2.5 | 2 |  |
| 163.5 | 04:56 | `c5.05_eight_plinths` | 4 | 9 | 2 |
| 167.5 | 05:01 | `c5.06_his_hand` | 0.5 | 7 |  |
| 168 | 05:04 | `c5.07_the_door` | 2 | 6 |  |
| 170 |  | ending and epilogue (09) | 5 | 3 |  |

**How to read it.** From c2.01 to c5.07 the night has 138 minutes; in 30.5 of them something can end the run, that is 22 percent. The other 78 percent are psychological: nothing can happen, or something is there and may not touch him. Tension 7 and more without any danger: c1.12, c2.05, c2.06, c3.06, c5.03 and c5.06. Real rests stand in 0.19. The longest stretch without one is 18.5 minutes (c2.04 to c2.07), the second 17.5 (c4.05 to c4.08). From c4.25 to c4.10 nothing can happen for nine and a half minutes.

### 9.8 Other modes

- **Speedrun:** cuts every `Cut` minute, c0.02, c0.03, c4.09 and the epilogue. Timer on screen, alone, no cutscenes. Voicemails play while you move. Tapes T1, T2 and T6 become their 10 s skip version. Splits at every checkpoint. **The order of work is free:** all ways are open from c2.01 on, so the fuse can be pulled before anybody presses DOWN and the diesel can wait at the engine before the circuits are in. What cannot be skipped is Danny's own order at the end: roof, crank, lap, plinth, door.
- **Streamer Mode:** real chat replaces the fake crowd, and `user_4471829` stays. While Peeky is on screen, messages containing "look" or his name feed him, scaled per viewer so a 10-viewer channel works. Death screen: "Killed by 214 people watching." Name and slur filter, delay setting, off switch. Votes can never interrupt c3.05, c3.10, c4.22, c4.09 or c4.10.

### 9.9 Wanted logic changes in Chapters 0 and 1

These chapters are coded, so this file does not change their ids, conditions or order. In order of value for the night:

| # | Where | What | Why the night needs it |
|---|---|---|---|
| 1 | new scene **c1.21_ready_or_not**, 2 min, tension 2, called at the end of c1.02, then calls `PickNext` | The boy of take one wants to play hide-and-seek in Bellamy's. Danny hides anywhere; the boy finds him and says how: "I saw your shoes." "The hangers were talking." "You breathe really loud." They swap. His mother comes in and cannot find him. The player says "He's in the coats" or says nothing. Upstairs, optional, room 14: "That's my desk." `hide_rack_1` (rack, poor, 1 m), `hide_fitting_1` (curtain, good, 16 m) | teaches feet, noise and breath from a child; pays off in c2.22, c4.21 and c5.02; a mother who looks for somebody whose place the player knows |
| 2 | c1.09, c1.11 | after the toys one choice, `[E] Sleep here`: sofa (default), ball pit, front row. The sleeping bag stays there with the backpack. c1.11 gets two spare lines beside "Bed is a ball pit" | c2.21, c4.25 and c5.21 return to a place he chose himself. Until then the sofa is assumed |
| 3 | c1.08 | Gary's voice from afar: the toilet lamp, the Toy Kingdom grille, "a hundred and forty". He hangs the handle on its hook and leaves Bellamy's grille a meter up. The flashlight rests on the sneakers for one second | the whole ladder of the front shutter; the shoes in *The Red Light* |
| 4 | c1.07 | second push leads to `c1.07b_supper` instead of the jump to `end.1_dinner`; chain and tag on the outer handle; Mom's "Do you want me to come get you, after?" | 09 |
| 5 | c0.03 | the retake at the door, Zoe's voice message, the closet shut with a foot (09). No jacket in the bag. One free place in the bag, three things want it: cards, a plush, the photo | 09; on the roof he takes out the one thing he chose |
| 6 | c0.03 | **the third album, "Posted"**: a sunset, a car that is not his, always as a pair with the original: a stock picture whose watermark was removed | the owner's note asks for it, and nothing in the game shows it today (`07-owner-notes-check.md`, rows 35 and 36) |
| 7 | c1.02 | the boy's cap (09); the hug: hollow knock at the chest, hands of lacquer | 0.12, first clue |
| 8 | c1.01 | hum in the floor between two takes, "Did the floor just burp?"; dust from a tile in take two; ticket machine at the entrance | the engine (c2.10), the chairs (c4.25), $87,656.00 (c4.24) |
| 9 | c1.03 to c1.06 | in the background: a rack through the swinging door behind the shops, the contractor with boards at the site door, the lift with a worn button without a number | East Wing, back of house and Above are seen by day |
| 10 | c1.10 | lap over gallery, food court and corridor as coded; cones that fall stay down for c5.02 | already prepared, only the flag has to be read |
| 11 | c1.11 | No. 7 with half-raised hand, "She's waving. ...Hi." | 09 |
| 12 | c1.12 | exit signs and one vending machine survive the cut; vending machines stop humming one after another | circuits in 0.13; `night` and `exit_battery` as in 08 |

### 9.10 Lines: what changes

Existing ids and everything recorded stay valid; nothing here edits a file in `StreamingAssets/lines`. New lines wait in the format of 04; they are to be merged by whoever owns the line files. There are 198 new entries, 98 of them spoken; the rest are signs, captions, objectives and chat.

**Replaced** (old id retires when the new one is merged)

| Old | New | Text |
|---|---|---|
| `c2_02_sign_door`, `c2_02_ui_keypad` | `c2_02_note_01` | FIRE STAIR CLOSED FOR HANDOVER. / USE MAIN ENTRANCE. / Halvorsen Site Services |
| `c2_02_danny_04` | `c2_02_danny_08` | It's chained. From the outside. ...Who chains the outside? |
| `c2_03_obj` | `c2_03_ui_01` | Info desk. Light first. |
| `c2_03_obj_hint` | `c2_03_ui_01_hint` | Info desk. Ground floor, by the fountain. |
| `c2_04_obj` | `c2_04_ui_01` | Somebody's in Toy Kingdom |
| `c2_04_obj_hint` | `c2_04_ui_01_hint` | The winding handle hangs at the info desk. |
| `note_01` | `c2_04_note_01` | BREAKERS / A: Bellamy's / B: Arcade / C: Cinema booth / In that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. / Front one slips by hand these days. Use the motor. / —Walt, Maint. |
| `c2_05_obj` | `c2_05_ui_01` | Get some light |
| `c2_05_obj_hint` | `c2_05_ui_01_hint` | Panel A is behind the returns rail at the back of Bellamy's. |
| `c2_06_danny_04` | `c2_06_danny_06` | How long can a guy hold his breath in that thing? |
| `c2_07_obj` | `c2_07_ui_01` | Get your phone back |
| `c2_10_obj_hint` | `c2_10_ui_01_hint` | The generator is under Bellamy's. Take the service stairs. |
| `c3_02_obj` | `c3_02_ui_01` | Get through storage |
| `c3_02_obj_hint` | `c3_02_ui_01_hint` | The far door leads to the studio. The generator is behind it. |
| `c3_03_obj` | `c3_03_ui_01` | Charge your phone |
| `c3_03_obj_hint` | `c3_03_ui_01_hint` | There is a TV cart in the studio with a socket. It needs a fuse. |
| `c3_04_obj` | `c3_04_ui_01` | Who's clapping? |
| `c3_04_obj_hint` | `c3_04_ui_01_hint` | Follow the clapping. Fix the tracking. |
| `c3_07_obj_hint` | `c3_07_ui_01_hint` | Start the generator. Pour the diesel, then the valve, then hold the starter. |
| `c3_11_obj_hint` | `c3_11_ui_01_hint` | Get to the exit. Take the service elevator up. The button is by the front doors. |
| `c4_01_ui_01` | `c4_01_ui_04` | Hold UP |
| `c4_01_ui_01_hint` | `c4_01_ui_04_hint` | Somebody in security is holding DOWN. |
| `c3_11_ui_keypad`, `c4_01_ui_02` | `c4_01_ui_05` | DOWN: SECURITY |
| `c4_01_danny_01` | `c4_01_danny_09` | Come on. Come on. ...No, up. Up. |
| `c4_01_danny_02` | `c4_01_danny_10` | Somebody's up there. |
| `c4_01_note_01` | `c4_01_note_02` | Dale, / if you want the cameras, they run on the demo wall at VoltHouse. Stay out of my chair. / Gary |
| `c4_01_danny_06` | `c4_01_danny_12` | Cameras. Demo wall. ...Gary, I love you. |
| `c4_02_ui_01` | `c4_02_ui_03` | See who's up there |
| `c4_02_ui_01_hint` | `c4_02_ui_03_hint` | The cameras run on the TV wall at VoltHouse. |
| `c4_02_ui_02` | `c4_02_ui_04` | SECURITY · MONITOR 1 |
| `c4_02_danny_08` | `c4_02_danny_10` | There's nobody in the chair. ...Why's the chair moving? |
| `c4_04_ui_01` | `c4_04_ui_05` | Talk to whoever is in there |
| `c4_04_ui_01_hint` | `c4_04_ui_05_hint` | The door's open. |
| `c4_04_danny_01` | `c4_04_danny_09` | Hello? Sir? ...The chair's warm. |
| `c4_05_ui_01`, `c4_05_ui_01_hint` | `c4_05_ui_04` | Take away their DOWN button |
| `c4_05_ui_02` | `c4_05_ui_05` | Hold [{Interact}]: Pull the console fuse |
| `c4_05_ui_03` | `c4_05_ui_07` | SECTIONS: STARTING {percent}% |
| `c4_06_ui_01_hint` | `c4_06_ui_02_hint` | Along the gallery, through the movie theater, down through Bellamy's Home. |
| `c4_06_danny_01` | `c4_06_danny_04` | Wall. Movies. Beds. Stairs. You know this. You just saw it. |
| `c4_09_ui_01_hint` | `c4_09_ui_09_hint` | You've got crackers. |
| `c5_04_ui_01_hint` | `c5_04_ui_02_hint` | Find another way out. The flame leans. |
| `bark_stray_01` | `bark_stray_03` | I know it's not this way. I'm just looking. |

**Retired without replacement:** `c2_05_ui_key`, `c2_10_ui_stairs`, `c4_01_ui_03`, `c4_01_danny_04`, `c4_01_danny_05`, `c4_09_ui_05`, `c4_09_danny_03`; `ui_world_locked` stays in the file and is not used in the world.

**Moved to another beat, same words:** `c3_11_danny_01` ("Security office. ...Sure.") to c4.01; `c4_01_danny_03` ("...No. That's a different lock.") to c4.92; `c4_09_note_01` and `c4_09_ui_02` (the vending machine) to c4.24.

**Captions that decide something** (scrape, whir at him, whir away from him, lamps, steps with direction) are never optional.

### 9.11 What has to be built for this file

**Code.** Besides 0.9: early work accepted everywhere; the fall under a vacuum; seated figures that turn only their heads and only in dark frames; a hand that switches, on camera; occupied twin in room 14's neighborhood; voicemails as sound files over Wi-Fi; the icon for Wi-Fi calling; list on the phone as his own handwriting; the falling live count; two clients with different prompts, figures and files (as before).

**Sets and models:** all of 14, section 2; plinth beside the doors; shutter panel with dial; dead hoist with hand lamp; trailer with eight crates and cut foam; console with four section switches; the seven at the table; portraits 1996 to 2025; wagon; four folding chairs with paper cups; the head with an opening seam and the painted face under it; seam at the waist; yellow thread. Child figures, wherever a stock room or a window has them, are always fully dressed (05, section 8).

**Sounds:** hollow knock (hand on chest, head on steel); lens motor aimed and not aimed; relay and starter of a movement lamp; a tap closed by hand; paper folded; hand crank with slack, ratchet, run-back; slats up and down with one night gap; diesel in a can; reel dark frames; needle through thick cloth; bubbles, plates, chair on the walkie-talkie; three hummed notes; foil of a cracker pack; wind on a flat roof; seam tearing.

### 9.12 Open points

1. Nothing in this file has been played. Tension and the share of danger are design numbers. The minutes were walked by a program with three kinds of player (14, 5.1): about 200 for a careful or lost one, about 130 for a reckless one, 175 on average, which is also the plan.
2. 08 says that the steel shutter of the front doors is outside; 09, 13 and 14 need it inside, then glass, then the chain. This file follows them.
3. 14 gives c5.05 forty-five seconds on the plinth, 09 now says thirty. 09 decides.
4. The angel in the chapel lowers her hands once, in c5.04. If that is too much for the owner, she keeps them where they are and only the flame leans. Nothing depends on it.
5. The trailer and the date (c3.21) give him a reason and an hour. If the owner wants him without a reason, keep the foam and take away the consignment note.
6. The waist seam in c4.23 and the face in c5.01 say that there is no man inside. *Take His Hand* leaves it open "whether anyone is in the suit". Both can stand: a mannequin has Sam's face, and nobody says since when.
7. The eleven new beats need their rooms before they can be coded. Until then the order without them still works: every new beat begins and ends in places that old beats connect.
