# 1 WATCHING: Beat Sheet

This is the implementation plan, beat by beat. The night follows `14-night-map.md` (building, routes, clock, hiding places, items). Closing and access follow `08-mall-logic.md` and `13-progression.md` section 1b. Look: `05-art-direction.md`. Sound and craft: `03-signature-bible.md`. Contract: `docs/tech/architecture.md`.

**Who has the last word.** Above all: `00-decisions.md`. Beat contents: this file. Geography, distances, hide ids: 14. Endings and what is counted for them: `09-endings.md`. Two players, speedrun, streamer mode: `16-two-player-and-modes.md`. Blood and death: `17-blood-and-death.md`. Versions of a moment that depend on the player's habits: `10-player-mind.md`; this file is always the neutral version. People: `11-cast.md`. Other files point to section numbers here, so numbers are kept: section 8 (two players, now 16) and 9.9 (now part of Chapters 0 and 1) no longer exist.

Ids of places are real ids of the plan (`docs/tech/mall-plan.md`; sections 2.2, 2.3 and 7.3 of 14). Light presets, music states and minigame kinds are the enums in `Core/Contracts.cs`. Quoted lines are final-intent English; every beat names its ids in the row **Lines**. An id marked `+` is written but not yet in `StreamingAssets/lines` (9.10).

Minutes are **design estimates** for a calm first run on Creator. The core night is **158 minutes**; what lies beside the way adds up to about 50 more for somebody who takes everything (table in 9.7). Nobody has playtested any of this yet.

**The spine in four sentences.** Somebody in this building is looking after you. Every kindness is one step nearer to a plinth with your name on it. The way out is a hundred and forty turns of a hand crank, known from minute 33 on, and each time you come close he undoes it, gently. Nothing else in the building ever says no.

---

## 0. Global rules

### 0.1 How to read a beat

| Field | Means |
|---|---|
| **Where / Do / Objective / Done** | places, verbs, words on the screen, completion condition |
| **Enemy / Light / Sound** | who is there and whether he can end the run; preset and circuits; music state and the sounds that matter |
| **Mind** | what the player believes and wants at this moment. If a change to a beat breaks this line, the change is wrong |
| **Beat by beat** | what happens, with its reason in the building |
| **Core / Beside the way** | what everybody lives through, and what lies next to it for whoever looks: optional, never needed for the way on, with the time it adds. What an ending counts is marked **(counts)**; it always lies within reach of the way, even where it is optional |
| **Side route** | another way to do the same thing. It is always open and never better or worse, only different |
| **Three players** | how the careful, the reckless and the streaming player live through it |
| **Caught / Blood** | which death scene of 17 a catch brings; what blood is seen here, whose it is, how old |
| **Hides** | the two places that matter here, kind and quality. All 130 places: 14, section 7.3 |
| **Item / step** | what comes into the hand or is used, and which rung of which task ladder this is (14, section 9) |
| **Expect → Counter** | what an experienced player predicts, and what we do instead |
| **Idle / NG+ / Difficulty / Film spot** | what happens when he does nothing or the wrong thing; the second playthrough; what the three difficulties change. "Default" points to 0.7, 0.8 or 0.10 |
| **Lines** | ids of everything that is said or can be read in this beat; `+` see 9.10 |
| **Leaves behind** | what is different in the building, in the bag or in the save afterwards. `Setup` of every later beat rebuilds it |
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
- **In two scenes a mistake is put right and not punished: c3.09 and c4.07.** On the third tell a hand puts him back in place, straightens his collar or his chin, and the scene goes on from there, without a cut, a thumbnail or a joke. It does that twice. The third time in the same scene he takes him along: the death scene of that place (0.6), then black and one breath instead of the thumbnail. A laugh would break the two scenes *Number 8* stands on.
- [Breathe] (hold and release on rhythm) lowers panic. Always available outside a chase.

### 0.4 Numbers the player never sees

| Variable | Range | Notes |
|---|---|---|
| `panic` | 0 to 100, transient | Shake, vignette, breath noise. Lowered by [Breathe], light, quiet rooms |
| `sanity` | 0 to 100, starts 100 | Lasting. **No bar on screen.** It colors the night and nothing else. **It never decides an ending** |
| `night_answers`, `clips_night`, `night_refusals`, `night_returns`, `doll_in_bag`, `plinth_seconds`, `plinth_input`, `hand_taken`, `night_text` | see 09, section 2 | They decide the ending. Every opportunity is named in its beat below |
| `gary_saw_him`, `camp`, `keepsake`, `yogurt` | flags | seen by Gary in c1.08; sofa, ball pit or front row (c1.09); cards, plush or photo in the bag (c0.03); eaten, looked at or neither (c4.04). They change words and places, never the way |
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
- It stays at **1** for about two hours. Filming with the phone brings the crowd back for the length of the clip (1 → thousands → 1). That is the temptation.
- After c4.10 the count can fall to **0**, in the quiet of c5.04, if she is on her way. Nobody explains it.
- The crowd in chat is the 1996 studio audience. Usernames match the sheet in note 7: `rkowalski_`, `deb.from.shoes`, `tina_m`, `bigwalt`, `marcy.g`, `coach_phil`. As sanity falls: `give it up for him!!`, `is this part of the show`, `honey get the camcorder`. Never pointed out.
- `user_4471829` is Mom. Every line must read as a stalker first and as a mother on replay. Never place one within 60 s of Mom's voice.
- **Eight of her messages can be answered** (09, section 6.1): `[E] Answer` stands under them for 20 s, `[E]` is held for .4 s, and only while nothing else is in focus. He says it out loud, 2 to 3 s, noise .35; she writes back once. **Late is not too late:** a prompt that went by comes back once, by itself, at the next quiet moment (nothing within 18 m), also after a death; the same for a voicemail that was broken off. If that goes by too, his thumb does it for him: one buzz, `im fine` under her question. It counts for nothing. After the second time she writes `i will just be here`, once. The last three he never answered wait on the roof (c4.10). In the beats this rule is not repeated.
- **Voicemails and the call can be stopped** with `Hold [E]: Stop`. Who stops one can hear it again later, from the start. Heard to the end it counts.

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

- **Without a thumbnail:** c3.09 and c4.07 (0.3), and the last catch of Chapter 5.
- Everywhere else: a shutter click, and the real death frame becomes a clickbait thumbnail, as wide as the screen: red arrow, circle, title, `3 views`. Skippable at once. `Save image` button. Peeky deaths add one line: **"You looked for 4.2 seconds."** (true value).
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
- **New anchors**, all inside rooms of 14, storey x, z, yaw:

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
- **New plinths:** `pose_doors` (the empty eighth beside the front doors, from c5.21 on) and `pose_home`.
- **Services, new:** "he puts things back" (0.7); one handler per panel for the whole night; the shutter dial (0 to 140, 40 turns of slack, `140 = 100%`); movement lamps (toilets, corridor buttons, Level P); lamps he switches off in an order (Home); a hand that puts him back (0.3); memory of hiding kinds, the occupied twin, places marked OCCUPIED (0.17); `MoveTheShop(source, target)` for 0.12.
- **Sets:** only `bedroom` is needed. The supper (c1.07b), the false homecoming (c4.08) and the closet of *The Red Light* reuse it. *Morning*, *Viral* and *Number 8* stand at `main_doors` (09). The kitchen is light and sound under a door, the police are voices over an evidence player.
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

**Nearer the exit, busier hands.** The four undoings of 0.8 sit where hope is highest: three circuits on (minute 62), the button works (96), their button is gone (104), the shutter rises (117). In c5.01, when he does *not* undo it, that is the scare.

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
| c4.10, on the roof | **one bar** | Zoe's message, voicemail 5 and the questions he never answered come in; one text tries to go out and stands at `Sending...` | still live | clock 3:12, and it stays 3:12 | open sky |
| from the roof to the end | No service, but the icon has changed: **Wi-Fi calling** | at 4:41 the text is through: `Delivered` (c5.21). Calls can come in: she rings in c5.05. None can go out: `Add an emergency address to make calls` | the count may fall to 0 | cracked in c5.03, still lit | with that one bar the phone finished a setup it had been asking for since 2023. Nobody explains it |

**How it is held: sideways, always,** the way anybody holds a phone he films with. On the screen of the game it is a wide display low in the picture, at most 46% of its height, with his hand at its edge and the room above and beside it. It never fills the picture and it is never tall. Everything on it is laid out wide: pictures on the left, words and numbers on the right; the chat is a column beside the live picture, not under it; messages, album, map, list and voicemails turn pages sideways. The same holds for whatever else is a picture in this game: his videos, their thumbnails, the pictures of a death, the television tapes, the officers' player. All are wide.

**The upper edge of the phone is a horizon.** What he reads lies below it, what moves in the room moves above it, and while he reads the player can see both. So nothing that matters comes from below or from behind the phone, and the first thing one sees of somebody who has come nearer is that the dark over the upper edge has got a shoulder. It goes down the moment he wants it down.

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
| stay on the roof? | c4.10 | he asked her to come, or he told her he is fine and has to be. Both are answered at the front doors, twelve meters down |

### 0.16 Fear belongs to its place

Every place has its own ordinary object. Three steps, always in this order: harmless by daylight, slightly different, then **different while the player is watching**. Never more than one wrong thing per room.

| Place | Harmless | Slightly different | While you watch |
|---|---|---|---|
| Danny's room, **the closet** | c0.02: it never quite shuts, a black suit hangs inside, in plastic, for other people's weddings. c0.03: he pushes it to with his foot | c4.08: in the false home it is shut | c4.21: the same closet in room 14. The hanger inside turns once and hangs still |
| Bellamy's, **coats and curtains** | c1.21: a boy hides in them | c2.05: a hanger still swings, a hand lies on it; feet under a curtain | c4.07: Danny is one of the figures, and the reflection of the window looks the same with him in it |
| Toy Kingdom, **the doll** | c1.05: a full shop, her shelf by the till | c2.04: every shelf bare, and she faces the door | c4.03: the shelves are bare again and the floor is full. The toy nearest to him winds itself down, looks up, claps once |
| VoltHouse, **screens and vacuums** | c1.09: a vacuum bumps his shoe, he bows to it | c4.02: all chargers empty, all screens warm | c4.02: he raises an arm. The Danny on the screen does it half a second late. On the last screen he does it first |
| Playhouse and arcade, **balls and tunnels** | c1.09: he jumps in | c2.07: the balls settle after he has stopped moving | c2.08: behind the glass, somebody stands where he crawled seven minutes ago |
| Cinema, **the seats** | c1.03 to c1.06: the last screening lets out | c2.09: one seat is down | c4.06: in the dark between two reels, sixty heads turn. Then they look at the film again |
| Food court, coffee, **the set table** | c1.03: a tray, a card for Linda | c2.21: his bed turned down, the bottle within reach | c4.23: a table for eight. The chair at his plate is drawn back a hand's width further than before he sat behind the sheet |
| Toilets, **the lamp** | c1.08: it forgets Gary, who waves at it | c2.22: it goes out when he keeps still | c2.22: it comes on again, for somebody else |
| Corridors, basement, **crates and timers** | c1.03 to c1.06: a rack rolls through a swinging door | c3.01: the bulb, and a figure nearer each time | c3.21: the foam in the open crate has straps for a backpack. He is wearing the backpack |
| Studio, **the window** | c0.01: a crowd that loves him | c3.03: seven plinths, one clean footprint | c5.05: the light on plinth 8 warms up while he reads his name on it |
| Chapel, **the angel with covered eyes** | c1.06: seen through the glass floor, very small | c3.05: a second candle, with an *N* in the wax | c5.04: while he looks up she lowers her hands, slowly, as one does for somebody who has stopped crying. Under them her eyes are carved shut. The flame beside him leans aside and stands up again, as if somebody had sat down. No sound. It is a comfort and no threat, and it is the one thing tonight he does not make a joke about |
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

c1.02 holds the hug a beat longer · c1.10 a fallen cone stands again · c2.21 the bed turned down, bottle label to the front · c2.21 on: he winds the shutter back, because it was closed · c2.22 turns off the tap, folds a towel, lays out a plaster · c2.08 shows the figure how to stand · c2.10 leaves the hand lamp burning in the hoist · c3.03 rolls the television to where Danny will pass · c3.21 has cut foam so that nothing will press · c3.09 lifts his chin · c4.05 pats the panel after switching it off · c4.06 stacks the carpet rolls by size, so that the door can open · c4.21 tucks in his sleeve · c4.07 steadies him by the shoulder · c4.08 carries him away from the door, puts the handle back, ties the wires with yellow thread · c4.22 lays the eighth plate · c4.23 copies his name into the book · c5.21 rolls up his sleeping bag, straps it and winds the mouse · c5.02 straightens the curtain and sits down to wait · c5.07 has left the dial at 42.

### 0.19 Rhythm

- **About eighty to twenty.** Of 122 minutes between the first dark (c2.01) and the last door, 27.5 have something after the player that can end the run: 23 percent. The rest is watching, working, listening and being looked after. The minute table is in 9.7.
- **Five chases, five rules, each ends at a place and not in a cut.** The way out is visible before it starts, leads through known rooms, and offers one left or right at least. Rooms with a single door never hold a hunt that can end a run.

| Beat | Kind | What decides it | Ends at |
|---|---|---|---|
| c2.07 | noise: they come to the loudest cabinet | which light you leave on | the gallery rail |
| c2.10 | slow: they walk only behind your back | not running | the stairs down |
| c4.06 | a full house: heads turn in the dark frames | moving in the bright pictures only | the rear door |
| c4.24 | light: lamps show where everybody is | standing still long enough | a lift with a second door |
| c5.02 | the whole lap, everything learned, once | hands and feet that know the way | the glass |

- **Real rests** (tension 3 or lower, nothing can happen, the fourth note may sound): c2.03, c2.23, c3.03, c3.05, c3.11, c4.04, c4.22, c4.09, c5.04. The cinema of c2.09 looks like one, and nobody tells the player that it is.
- After every hunt at least 90 seconds pass before anything else is wrong. After c4.24 it is ten minutes.
- Longest stretch without a rest: 17 minutes in Chapter 2, 14.5 in Chapter 4.
- Never the same kind of activity twice in a row. After minute 72 no new button is taught; what is new are places and meanings.

---

## 1. Chapter 0: "11 Views"

*Chapters 0 and 1 exist in the code (`Story/Chapters/Ch0.cs`, `Ch1.*.cs`), in an older version. Where code and beat differ, the beat is what is wanted.*

### c0.01_cold_open
- **Where:** `studio_pedestal`, looking out of `studio_window`. First person. No title, no date
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 50 s pass. Cannot fail
- **Enemy:** none. **Light:** Flashback1996, noon-bright stage light, dropping to one spot at 0:35. **Sound:** Flashback jingle, big happy applause
- **Mind:** "What is this?" No belief yet, only the wish to be good at it
- **Place and look:** a shop window built for people, seen from inside: warm lamps in the face, behind them rows of faces half in the dark. A real local TV evening in 1996, a little too much make-up in the air. Two hands lie on our shoulders, white and careful. The nail of one forefinger has a chip out of it. It is the first thing in the game that belongs to him, and nobody will say so
- **Beat by beat:** A warm voice, Ricky's: "Don't move, sweetheart. You're doing great." Flinch and the crowd goes "Awww!" Hold still and they cheer. The hands straighten us by a finger's breadth, twice. At 0:35 the lights go out in rows, from the back toward us, and the applause thins to one pair of hands. A white porcelain hand flattens on the glass. A red dot reflects in it. HUD: `1 watching`. Something breathes in. Hard cut
- **Side route:** look away: more than 40° from the crowd for two seconds. **It counts (`night_refusals`) only after the first "Awww!"**, when it is clear that it matters. Nothing answers it, and it is never mentioned
- **Three players:** the careful one holds still · the reckless one tests it at once · the streaming one looks for the camera
- **Hides:** none. **Item / step:** standing still 1
- **Expect:** "Where's the menu?" **Counter:** they're already playing, and already obeying
- **Idle:** idling is the correct play. The crowd loves you for it
- **NG+:** your name tag reads 8, not 7. **Difficulty:** none
- **Core:** all of it. **Beside the way:** nothing
- **Lines:** `c0_01_ricky_01-03` · `c0_01_crowd_01-03` · `c0_01_ui_01-06`
- **Leaves behind:** one refusal, if he looked away; nothing else. Hard cut to a room
- **CP:** no | **Min:** 1.0 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 5

### c0.02_refresh
- **Where:** set `bedroom`, webcam view of Danny at his desk, lit by the monitor
- **Do:** click Refresh, read comments, scroll
- **Objective:** none on screen
- **Done:** three refreshes and one comment opened
- **Enemy:** none. **Light:** bedroom practicals, warm line under the door. **Sound:** PC fan, dishes far off
- **Mind:** at home, and a little ashamed on his behalf
- **Place and look:** late afternoon in **a man's room in which a boy has been kept.** Danny is 29. He left this room at eighteen and came back in April, when his flat went. The boy's posters still hang, one corner loose: his mother did not dare to touch them, and he has not found the strength. Along the wall stand nine moving boxes, taped shut since April, in his own handwriting: `KITCHEN`, `CABLES`, `WEDDINGS`, `KITCHEN 2`. One of them carries the monitor's speakers, another a coffee cup; that is how long he has been about to unpack. On the shelf, beside a gap, three old cameras with the price stickers of a shop that has closed, and behind them a shoebox of small video tapes that is not his work: his mother's round hand on the lid, `DANNY, MARCH '97 –`, and nothing after the dash. A desk lamp with a click. A closet with slats that never quite shuts; in it a black suit in plastic and empty hangers. On the hook on the door the warm jacket. Everything touchable here comes back in c4.21, on a showroom floor, with a price tag. Only the boxes do not
- **Beat by beat:** Mom knocks *first*: "Pot roast's almost done. It's the fourteenth, honey." Danny, not turning: "Five minutes!" Then the refreshes: 11. 11. 11. After 60 s clear of her voice, the comment lands: `user_4471829: watched it 4 times. you looked tired at 6:12`. He leans back, and the picture shows what he looks like when nothing is on: two days of beard, hands that have carried things, a canvas work jacket he still wears at his own desk, headphones round the collar. "Okay. That guy's gonna kill me someday." The analytics page is cut off right below **Views: 11**. He never scrolls down. On the monitor: a Post-it, "EAT. —Mom". On the desk: a photo dated 06/14
- **Side route:** click the lamp; read the boxes; look at the closet long enough and behind the slats one hanger moves, once. The slats are readable from the chair: somebody could look out through them (*The Red Light*)
- **Three players:** reads everything · refreshes like mad · reads the comments aloud
- **Hides:** the closet is shown, not offered. **Item / step:** watching 1; the phone
- **Expect:** "Ha, stalker." **Counter:** they file the account under *threat* themselves
- **Idle:** Danny refreshes by himself, sadder each time
- **NG+:** 12 views, 2 unique. Collected dolls sit on the shelf. **Difficulty:** none
- **Core:** three refreshes, one comment. **Beside the way:** the other comments, the lamp, the boxes, the closet (+0:40)
- **Lines:** `c0_02_danny_01-11` · `c0_02_mom_01-02` · `c0_02_chat_01-03` · `c0_02_note_01-02` · `c0_02_note_03-04`+ · `c0_02_ui_01-07`
- **Leaves behind:** lamp and closet as he left them; c4.21 gives both back. One date that nobody mentions (9.3)
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 1

### c0.03_go_live
- **Where:** set `bedroom`
- **Do:** open the phone, pick up three things and a fourth, film himself, choose a stream title
- **Objective:** "Pack your bag"
- **Done:** camera, power bank and auto-follow rig are in the bag, the clip is deleted and `Go Live` is set
- **Enemy:** none. **Light:** as before. **Sound:** rival video, "24 HOURS IN A SUPERSTORE", 2.1M views, tinny; Zoe out of the phone speaker; a knock, plates
- **Mind:** "Let's go already." And, for about three seconds in the middle: "Oh. That was a bit mean."
- **Place and look:** a blue backpack on the bed; things to go in, the sleeping bag already strapped on top, rolled the way movers roll blankets. He goes as he is: the canvas work jacket, open, over the red hoodie. The warm jacket stays on its hook on the door, because it is June
- **Beat by beat:**
  1. The rival takes a nap in a superstore. "Two point one million people watched a man take a nap. I take naps."
  2. A voice message, ten seconds, plays while he packs. Zoe: "Merryfield's dead by Saturday. You and me, night owls. Do not go without me. I'll know." He types with one thumb: `saturday!!` Today is Sunday. He is going tonight, and he does not tell her
  3. Camera, power bank with a sticky note in Mom's handwriting, the rig **still in its shrink-wrap**; nobody mentions it. The cuff of his jacket is tugged down over his wrist. **One place is left in the bag, and three things want it:** the pack of cards from the shelf, a plush, the photo dated 06/14. What he takes comes out again on the roof (c4.09)
  4. **The retake.** Mom, through the door: "I left you a little plate out here. Just a taste." He is filming himself packing, the phone held sideways. He turns it round, opens the door a hand's width: "Oh, that's good. Can you do that again? But, like, you didn't know I was up." "...I did know you were up." "Right, no, just pretend." She knocks again, exactly as before. "Danny? I saved you a plate." "Perfect. One more. Little softer on the knock." A pause. "...Is it on right now?" "Yeah. It's on." "...Oh. Hi." He watches it. "...Nah. Not usable." `Delete clip`
  5. Three stream titles, all bad. "I'd click that. I would click that, right?" `Go Live`. On the way out he pushes the closet door shut with his foot. It does not quite shut. "Going out for a bit!" "Okay! Take the warm jacket." "...It's June."
- **Side route:** none; the three things in any order
- **Three players:** tries the album · clicks Go Live · reads all stream titles aloud
- **Hides:** none. **Item / step:** camera, power bank with her sticky note, the rig, one keepsake. The only inventory rule of the game: hands and one small bag
- **Expect:** a tutorial with a joke mom and a grown man who still lives with her. **Counter:** they laugh at the retake and have just learned what he does with people who love him. *Viral* plays the same forty seconds again
- **Idle:** Danny goes on by himself after 60 s: he packs what is left (the photo goes in), names the stream `mall`. Mom's light under the door goes off after 90 s, then on again. A wrong code at the album: "Nope."
- **NG+:** title choices include one they've earned from an ending; she answers before he asks: "Do you need it again?" **Difficulty:** none
- **Core:** three things and a keepsake into the bag, Zoe's message, the retake, the title. **Beside the way:** the phone albums (+1:00): "Thumbnails", "Food (rejected)"; **"Posted"**, where every picture stands beside its original: `on vacation!!`, a sunset, and `beach_sunset_SAMPLE.jpg (watermark removed)`; `new ride`, a car that is not his, and the stock photo it was cut from. "Everybody does that."; and **Normal**, behind four digits, his own secret and no door. The date on the desk photo opens it for anyone sharp; most find it in Ch. 4 (c4.92)
- **Lines:** `c0_03_danny_01-09` · `c0_03_danny_10-12`+ · `e5_danny_02-04` · `c0_03_mom_01-03` · `c0_03_mom_04-05`+ · `e5_mom_02-04` · `c0_03_zoe_01`+ · `c0_03_crowd_01` · `c0_03_note_01` · `c0_03_ui_01-19, 22-26, 28` · `c0_03_ui_29-33`+
- **Leaves behind:** the bag: camera, power bank, rig in shrink-wrap, `keepsake`, sleeping bag strapped on top. `saturday!!` sent. The warm jacket on its hook. The closet almost shut
- **CP:** no | **Min:** 2.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 2

**Chapter 0 total: 5.5 min**

---

## 2. Chapter 1: "Recording"

Third person with a REC frame, wide, the whole screen. The camera sits about 2.7 m up, looking slightly down, half a beat late, and leaves room for a second person beside Danny. Players will complain about it. They'll understand it in the epilogue. (Third person by day and first person from the moment the camera breaks is the owner's own order, 07, no. 7. From c2.01 on the game is first person.)

**Whom one sees.** A man of 29 at work, 1.80 m, short of sleep. In front of the lens he is a little louder than he is, and between two takes one sees him put it down like something heavy. He holds doors, says sorry to chairs, lifts with his knees. He is good at this kind of day and too old for this kind of video, and he knows it before anybody says so.

**What the day is for.** Every rule of the night is taught here by somebody friendly, and every frightening object is seen once being harmless (0.16). The mall is on its last day after thirty-four years: warm, busy, a little tacky, half the shelves on sale. Realistic light: skylight, cove light in the concourse, ceiling troffers in the shops, each shop its own color.

### c1.01_intro_takes
- **Where:** `spawn_main` to `atrium_center`. Beside the way: `main_doors`
- **Do:** go, film start/stop, choose
- **Objective:** "Film the intro"
- **Done:** three takes shot and [Film] pressed on "Okay, cut."
- **Enemy:** none. **Light:** Open, 17:40, low sun through the entrance. **Sound:** MallDay, crowd, fountain; once, for five seconds, a hum in the floor
- **Mind:** fun
- **Place and look:** the fountain hall under the glass roof. In every take, behind him and unremarked: the green exit sign upstairs, the hoarding of the East Wing with SEE YOU IN SPRING 2020!, and a small boy with a cap who wants to be in the picture. At the entrance a ticket machine for the car park, DON'T LOSE YOUR TICKET! He came by bus
- **Beat by beat:**
  1. Take one, the boy photobombs. "Are you famous?" "Not— no. Not yet." The boy looks him up and down. "How old are you?" "...Twenty-nine." "Okay." And he goes. It is the worst review Danny gets all day
  2. The floor hums, as if a truck stood under it, and stops: the weekly test of an engine in the basement. "Did the floor just burp?" Take two: he forgets the word "mall". While he looks for it a little dust sinks out of a ceiling tile into the light behind him
  3. "One for safety." Take three lands: "Hey! It's Danny, and... I'm here!" He explains once: "We're live, and it's all on the card. So if nobody shows up, I still have to watch it."
  4. "Okay, cut." The player presses [Film]. **Four seconds of real black, sound only:** "...God, this is so stupid." The picture comes back and he is smiling
- **Side route:** a slow walk round the fountain first: information desk, photo booth, the mascot's statue
- **Three players:** one good take · jokes · asks for a fourth
- **Hides:** none. **Item / step:** watching 1; [Film] stops the picture
- **Expect:** they laugh. **Counter:** the four seconds of black are the real character introduction, and they teach that [Film] *stops* the picture. *Morning* ends in the same black
- **Idle:** Danny stage-whispers, "That's... that's your cue." If they never press, he cuts it himself
- **NG+:** take 2, he forgets a different word, then looks at us: "You'd remember, right?" **Difficulty:** none
- **Core:** three takes and the cut. **Beside the way:** a walk round the fountain, the ticket machine, D01 at the coffee counter (+0:40)
- **Lines:** `c1_01_danny_01-16` · `c1_01_danny_17-19`+ · `c1_01_crowd_01-02` · `c1_01_crowd_03`+ · `c1_01_chat_01-09` · `c1_01_note_01` · `c1_01_note_02-03`+ · `c1_01_ui_01-07`
- **Leaves behind:** the takes on the card; the officers watch them at the end. A little dust on the tiles
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.8 | **Hunted:** 0 | **Tension:** 1

### c1.02_mascot_selfie
- **Where:** `peeky_statue`, `peeky_selfie`. Beside the way: `bench_w`
- **Do:** frame the mascot, choose a pose
- **Objective:** "Get a selfie with Peeky"
- **Done:** photo taken
- **Enemy:** Peeky, tame. Smile seam closed, REC light off. **Light:** Open. **Sound:** MallDay; soft worn shoes, a creak of foam, one hollow knock
- **Mind:** "Aw."
- **Place and look:** beside his own statue stands a real walk-around costume, thirty years old, dull ochre, matted where children hugged it. By daylight one thinks: a guy in an old suit, and he is good at it. He stands half under the gallery, the late skylight on one side of him only, so that grease and flattened pile stay visible (05, section 8). In front of him on the tiles a square of tape, `PLEASE WAIT HERE`; nobody queues. The hands are cool and smooth, like the hands in the shop windows, and nobody says so
- **Beat by beat:** Keep him centered and he waddles closer, every step half a beat late. Look away and he sulks off. Danny: "He only comes over if you look at him. So he's the opposite of a cat." The boy from take one sticks a gold star on the yellow chest: it is still there at five in the morning. Danny gives the patter of somebody who has filmed forty weddings, arm out, phone sideways: "Okay, get in here, big man." Pick one of three poses. He hugs Danny; Danny pats his back, as one ends a hug, and his knuckles meet something that sounds like a door. He holds on one beat too long. "...Okay, buddy. That's— yep. You can let go now." The boy's mother pulls him on; he waves at a spot *behind* the camera. "Who are you waving at? Come on, sweetie." His cap stays on the floor
- **The last picture:** the boy and his mother have gone, Danny walks out of the frame, and the camera stays where it is. The mascot goes on waving at the place where they all stood, to nobody. Then it stops, and its head turns to the lens. A second and a half, no note, no comment: the first thing in the game that looks back (before minute 5)
- **Side route:** **the cap (counts, `night_returns`).** `[E] Pick it up`, then 25 s to catch up with the two. "That's my hat." "I know. That's why I'm holding it." "You can have this. I have two." Missed them: he keeps it in his hand and the boy takes it back in `c1.21`. Picked up only after that, it goes into the box `LOST & FOUND` on the information desk, until closing. All three count the same
- **Three players:** waves back · hugs · films
- **Hides:** none. **Item / step:** the second gaze rule, taught for free
- **Expect:** "Aw." **Counter:** Peeky's whole rule in daylight, and three things that are only true later: the knock, the hands, the half beat. Ch. 4 pays it off, on the staff list of 1997: `MASCOT: position eliminated`
- **Idle:** he sits by the statue and waits, visibly sad. After the photo he stays on the ground floor until closing: he waddles past once more, and waves near the doors during Mom's call
- **NG+:** the hug is one beat longer; after *Take His Hand* he lets go at once and holds out his hand: "Huh. Short hug." **Difficulty:** none
- **Core:** the rule, the hug, the photo. **Beside the way:** the cap **(counts)** (+0:30)
- **Lines:** `c1_02_danny_01-06` · `c1_02_danny_07-08`+ · `c1_02_crowd_01` · `c1_02_crowd_02-03`+ · `c1_02_chat_01-09` · `c1_02_note_01` · `c1_02_note_02`+ · `c1_02_ui_01-06` · `c1_02_ui_07`+
- **Leaves behind:** gold star on his chest; tape square; the cap: given back, in his hand, or on the floor
- **CP:** no | **Min:** 2.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 2

### Ready or not (`c1.21_ready_or_not`)
- **Where:** `bellamys_center`, `hide_rack_1`, `bellamys_counter`. Beside the way: `home_14`, `home_stairs_foot`
- **Do:** hide, be found, search
- **Objective:** "Hide. He's counting to twenty."
- **Done:** the boy's mother has him back
- **Enemy:** none. **Light:** Open, shop light, warm from the coats. **Sound:** MallDay, muffled by cloth; a child counting
- **Mind:** "Cute kid." Then, for five minutes, nothing at all: he is playing, and he has forgotten that he is at work
- **Place and look:** Bellamy's on its last day, half the racks empty, everything with a red tag. The boy is eight, has a tooth missing and an opinion on everything. His mother stands in line at the till, six meters off, with a coat over her arm; she has seen who he is talking to, and she looks across every few seconds, as one does
- **Beat by beat:**
  1. The boy starts it. He plants himself in front of the man from the fountain: "You hide. I count. I'm really good at counting." Danny looks over to the till; the mother lifts a hand, go on then. The boy stands with his face to a pillar: "Eighteen, nineteen, nineteen and a half..."
  2. Danny hides anywhere in the shop. The boy finds him, always, and says how. What he says is what the player did: feet visible, "I saw your shoes." In a rack, "The hangers were talking." Breath not held, "You breathe really loud." None of it: "Okay, you're good. But I'm better." And then, looking at him properly for the first time: "You really hid. My dad does it from the couch." Danny, on his knees between the coats, dust on both sleeves: "I moved pianos for a living. I just lost to a guy with a missing tooth."
  3. Swap. The boy is in the coats and has left one shoe showing. Before Danny is there his mother turns round from the till, first cross, then no longer cross: "He was right here. He was right behind me." She does not see the shoe. The player does. **Then she sees Danny**: a grown man with a camera, alone between the racks, out of breath. It takes one second, and both of them know what is in it
  4. `[E] Tell her`: "He's in the coats." Low, both hands where she can see them. Or say nothing, and after ten seconds the boy climbs out by himself; they are ten very long seconds. She kneels down and holds him too tight. "Don't do that. Don't you ever do that." It is said into the boy's hair, and Danny takes a step back all the same. No comment. The boy, over her shoulder, waves
- **Side route:** up the store's own stairs to Bellamy's Home: families on beds, last-day prices, room 14 with a sign over the bed: TEEN ROOM, COMPLETE. "That's my desk. That is literally my desk. Ninety-nine dollars." A girl with a price gun: "Careful with that closet. It goes somewhere." Shut yourself in and you come out on the store stairs
- **Three players:** stands on the stool behind the curtain · crouches in the nearest rack · lets the chat give the boy away
- **Hides:** `hide_rack_1` (rack, poor, 1 m) · `hide_fitting_1` (curtain, good, 16 m), as a game. **Item / step:** hiding 1, counting 1
- **Expect:** a tutorial about hiding. **Counter:** it is one, and it ends with a mother who looks for somebody while the player knows where he is, and with a man who learns how he looks from outside. At midnight a small voice calls in the toy shop (c2.04), and whoever kept quiet here feels it
- **Idle:** whoever does not hide is found on the spot: "You have to *hide*." Then the swap. Whoever does not search: the mother comes all the same
- **NG+:** the boy looks past Danny, at us: "He's not playing." **Difficulty:** none
- **Core:** hide, be found, the mother. **Beside the way:** upstairs, room 14 and the closet that goes somewhere (+0:50)
- **Lines:** `c1_21_danny_01-03`+ · `c1_21_crowd_01-12`+ · `c1_21_note_01`+ · `c1_21_ui_01-02`+ · `c1_21_ui_01_hint`+
- **Leaves behind:** the cap is home, if he had it. Three rules of hiding, said by a child. Nothing is counted here
- **CP:** no | **Min:** 2.0 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 2

> **c1.03 to c1.06:** any **two** are core, in any order; the other two lie beside the way (about 2:15 each). Each secretly trains a later system. Objective header: "Get two more bits". The mall closes 14 minutes after c1.01 regardless; if short, Danny says, "Great. So the video is just me standing here. People love that." Round them, once each: a clothes rack that rolls by itself through a swinging door behind the shops (somebody is pushing it), a contractor carrying boards through the plain door in the East Wing hoarding, the last screening letting out of the cinema.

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
- **Expect:** goofy break. **Counter:** that exact line comes back once in every ending. Everybody hears it, whether he finishes or not
- **Idle:** the timer runs out and he fails, proudly
- **NG+:** "Weird question. Did we already do the burger?" **Difficulty:** default rhythm window
- **Core:** as one of two: twelve bites and the sentence. **Beside the way:** Linda's card (+0:20)
- **Lines:** `c1_03_danny_01-07` · `c1_bits_danny_01` · `c1_03_crowd_01-03` · `c1_03_chat_01-09` · `c1_03_note_01-03` · `c1_03_ui_01-02` · `c1_03_ui_01_hint` · `c1_bits_ui_01-02`
- **Leaves behind:** his name on the card. Good or lost, nobody asks
- **CP:** yes | **Min:** 2.25 (pick) | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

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
- **Core:** as one of two: fifteen seconds. **Beside the way:** the seven tags (+0:15)
- **Lines:** `c1_04_danny_01-08` · `c1_04_chat_01-09` · `c1_04_ui_01-02` · `c1_04_ui_01_hint`
- **Leaves behind:** plinth 8 empty, seen
- **CP:** yes | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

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
- **Core:** as one of two: the board and one round. **Beside the way:** the claw and doll D02, the second cabinet (+0:45)
- **Lines:** `c1_05_danny_01-05` · `c1_05_mom_01` · `c1_05_chat_01-08` · `c1_05_cab_attract` · `c1_05_cab_caught` · `c1_05_cab_hold` · `c1_05_cab_sam` · `c1_05_cab_table` · `c1_05_cab_won` · `c1_05_cab_you` · `c1_05_ui_01-02` · `c1_05_ui_01_hint`
- **Leaves behind:** the board as he left it is what c2.07 finds
- **CP:** yes | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.06_glass_floor
- **Where:** `atrium_glass`, looking down at `chapel_center`
- **Do:** crouch, line up a shot
- **Objective:** "Film the glass floor"
- **Done:** framed for 4 s
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, muffled near the glass
- **Mind:** "Huh. That's actually nice."
- **Place and look:** a glass floor under the fountain hall, steel beams under it, and five meters below a small chapel with one candle and an angel that covers its eyes
- **Beat by beat:** A brass plaque: the mall was built over a small chapel and kept it. Danny lies face down on the glass. "There's a church under the mall. You think they validate?" "People throw coins at it. At a church." One candle is lit below
- **Side route:** a coin of his own. **Three players:** reads the plaque · stamps on the glass · films a kid's hand next to his
- **Hides:** none. **Item / step:** a landmark, seen from the wrong side
- **Expect:** pretty, slightly eerie. **Counter:** plants the landmark for c3.05 and c5.03
- **Idle:** a kid lies down next to Danny and also stares
- **NG+:** the candle is already out. **Difficulty:** none
- **Core:** as one of two: four seconds of framing. **Beside the way:** the plaque, a coin (+0:20)
- **Lines:** `c1_06_danny_01-05` · `c1_06_crowd_01` · `c1_06_chat_01-08` · `c1_06_note_01-02` · `c1_06_ui_01-02` · `c1_06_ui_01_hint`
- **Leaves behind:** his coin on the glass; it lies there in c5.03
- **CP:** yes | **Min:** 2.25 (pick) | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.07_dinners_ready
- **Where:** wherever the last bit ends, then free. `main_doors` is live. Beside the way: `wc_lobby`
- **Do:** answer the phone, then choose with your feet
- **Objective:** "Find a place to hide before closing." The exit is never mentioned
- **Done:** player enters `hide_photo_booth`. (Leaving is `c1.07b_supper` and leads back here)
- **Enemy:** none. **Light:** Open, sunset through the entrance. **Sound:** Mom, one soft piano line, then MallClosing
- **Mind:** a warm sting
- **Place and look:** 20:25. The last families leave, tills are cashed up, chairs go onto tables, a grille here and there is already half down. Near the doors the mascot waves at the people going home. The front doors simply work. Outside, on the handle, hangs an open chain with a paper tag from the contractor who takes the building over tomorrow: HANDOVER. CHAIN AFTER LAST PERSON OUT
- **Beat by beat:**
  1. A banner slides over the picture. Zoe: `saturday question. do you own any light that is not a ring`. He swipes it away without reading it out
  2. The phone rings. `Mom`. "Hey. It's ready." "Mom, I'm kind of working." "Did you eat anything?" "...Define 'anything.'" "Where are you?" "Merryfield." "...Huh. I never liked that place." **"Do you want me to come get you, after? It's just, it'll be dark."** He turns to the wall with it. "I'm a grown man, Mom. I'm not getting picked up. Don't come down here, okay? Promise me." "I promise. I'll wait for you." He hangs up, and the face for the camera comes back a moment too late. "That was my manager." `Hold [E]: End call` stands there the whole time
  3. The PA: "Merryfield closes at nine. If you were gonna buy it, now's the time." The hall empties. The photo booth is lit
  4. The doors, for whoever tries them. Before the call: he stands in the evening sun for a second and turns round. After it, first push: "I mean... I could just go home. Nobody'd even know." A **second** deliberate push goes home (`c1.07b_supper`)
- **Side route:** read the tag on the chain: "'After last person out.' Cozy."
- **Three players:** stays on the line · hangs up on her after the first sentence · turns the call into a bit
- **Hides:** none yet; the booth is where this beat leads. **Item / step:** calling for help 1. **Counts (`night_answers`):** staying on the line to the end
- **Expect:** "Wait, can I actually leave?" **Counter:** yes. And everything the three endings at this door need has now been said or hung there: her offer, her promise, the chain. And a sentence about being picked up that he will be glad to take back at five in the morning (c5.05)
- **Idle:** if he lets it ring, it picks itself up in his pocket after 45 s: he would never not pick up. The crowd thins to nobody around you. After 70 s the hall is empty, and Gary's whistle starts far off
- **NG+:** the doors are propped open. **Difficulty:** none
- **Core:** banner, call, empty hall. **Beside the way:** the tag on the chain (+0:15); the stuffed rabbit on the fountain edge, `[E] Put it in the box` at LOST & FOUND, where c4.04 finds it sitting up (+0:25); supper (c1.07b)
- **Lines:** `c1_07_danny_01-07` · `c1_07_danny_08`+ · `c1_07_mom_01-06` · `c1_07_mom_07`+ · `c1_07_zoe_01`+ · `c1_07_pa_01` · `c1_07_chat_01-06` · `c1_07_note_01-02`+ · `c1_07_ui_01-05` · `c1_07_ui_06-07`+
- **Leaves behind:** `mom_called`; the promise; the chain open on the outer handle; the rabbit in the box or on the fountain
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 3

### Supper (`c1.07b_supper`)
- **Where:** `main_doors`, then set `bedroom`, the webcam's view; back at `main_doors`. Optional, only for whoever pushed twice
- **Do:** nothing, or walk to the bedroom door
- **Objective:** none
- **Done:** back in the mall at 8:52
- **Enemy:** none. **Light:** his room with the light on, a warm line under the open door; then the mall, half its shops dark. **Sound:** plates, a pot, her voice; no music
- **Mind:** "Wait. Is that it? Did I win?"
- **Place and look:** home is twelve minutes away. The picture is the webcam's. He gets as far as his desk and does not take off the bag
- **Beat by beat:** "Mom? I'm here." "Oh! Good. Sit, sit, it's hot." One hears her lay the table: a plate. "Your dad filmed your whole third birthday." A second plate. "Forty minutes of you eating a cupcake." "Who's gonna watch forty minutes of that?" "I watched it last week." A third plate. He stands there between his boxes. "Actually, I gotta run back real quick. I forgot something." "It'll get cold." "I'll be back before it's cold." The front door. **The picture stays on the empty room.** After a while one plate is taken up, and put down again. Cut: the mall, 8:52, Gary under a half-closed grille. "Forget something?" "...Yeah."
- **Side route:** none. **Three players:** listens · laughs, "that's the ending?" · reads the title of the rival video off his monitor
- **Hides:** none. **Item / step:** none
- **Expect:** a joke ending with credits. **Counter:** no credits. He has eaten nothing, so everything he says about being hungry later is true, and the player now knows what he left for it
- **Idle:** plays by itself; with no input at all he goes back at the same moment
- **NG+:** four plates. "Are we expecting somebody?" "You never know who's hungry." **Difficulty:** none
- **Core:** nothing: the whole scene lies beside the way. **Beside the way:** all of it (+0:50)
- **Lines:** `c1_07_danny_09-10`+ · `e1_danny_01-04, 06-07` · `e1_mom_01, 03-07` · `c1_07_crowd_01`+
- **Leaves behind:** the clock at 8:52, the doors as before, hunger. It counts for nothing
- **CP:** no; a reload inside it starts c1.07 again behind the call | **Length:** 0:50, beside the way | **Hunted:** 0 | **Tension:** 1

### c1.08_closing_time
- **Where:** `hide_photo_booth` at `photo_booth_inside`. Beside the way: `coffee_counter`
- **Do:** hide, hold breath
- **Objective:** "Stay hidden until the guard leaves"
- **Done:** guard gone (90 s cap)
- **Enemy:** Gary, a flashlight and a whistle. If he sees you he sighs, and it is worse than shouting: "Sir. Come on." "Sorry! Bathroom!", walks you to the doors and turns round for his keys; when the picture comes back, Danny is in the booth, and 20 s have gone back. Flag `gary_saw_him`. **Light:** Open → ClosedNight, zone by zone, then night circuit. **Sound:** MallClosing, slowing down; grilles, keys, chairs, ventilation dropping
- **Mind:** afraid of being caught, a man of 29 with his knees under his chin. A pleasant fear, and a little ridiculous
- **Place and look:** from the booth one hears a mall being closed properly: shop by shop, light, grille, key. He stops the escalators with the key switch. Far off, in the toilets, he waves an arm at a forgetful lamp: "I'm still in here!" At Toy Kingdom he winds the grille down by hand, because its motor died in spring: "Front one's a hundred and forty. Did it once, in '09." "Couldn't lift my coffee for a week." The handle goes back on its hook at the information desk. Bellamy's grille stays a meter up, thirty-two years' habit. Last the front shutter, inside the glass: a thumb on DOWN for a quarter of a minute. A car starts, tail lights cross the ceiling
- **Beat by beat:**
  1. PA: "Attention, shoppers. Merryfield Mall is now closed. Not for the night. Just... closed." "Thank you for thirty-four years." Lights go out in rows, the way they did in c0.01
  2. Gary goes round twice, not half a minute apart. On the first round the shoes stop beside the booth for two seconds, no lamp, no word (`[the shoes stop]`), and go on: whoever breathes out now is in time for the second. **It always ends at the booth:** whoever sits behind the coffee sofa is found on the first round. He walks over to the coffee corner only when nobody sits in the booth; its light goes out either way
  3. Second round. Steps, the whistle knocking on its zipper, a flashlight under the curtain. It rests on two sneakers for one second. Nothing happens. A hand pulls the curtain straight. "'Night, everybody."
  4. The doors, the car. The booth flashes. A strip drops: four photos of Danny. In the last one he isn't looking at the lens
- **Side route:** step out to him **(counts, `night_refusals`)**
- **Three players:** holds the breath as he passes · peeks round the curtain · whispers to chat, and the phone lights the cloth: "Sir. Come on."
- **Hides:** `hide_coffee_sofa` (cover, poor, 16 m) · `hide_photo_booth` (booth, good, 1 m). **Item / step:** hiding 2; front shutter 1; light that notices you 1
- **Expect:** fear of getting caught. **Counter:** he saw him. The player can know it: the light rested, the shoes were in it, the curtain was put right. Eight hours later the same man stands outside the glass. "I saw your shoes." The booth isn't kind
- **Idle:** he passes twice and leaves. Caught three times: he no longer looks into the booth
- **NG+:** the fourth photo is empty. **Difficulty:** guard path length
- **Core:** both rounds, the curtain, the strip. **Beside the way:** the menu over the coffee counter (+0:10)
- **Lines:** `c1_08_danny_01-05` · `c1_08_crowd_01-02` · `c1_08_crowd_03-05`+ · `c1_08_pa_01-02` · `c1_08_chat_01-09` · `c1_08_note_01` · `c1_08_ui_01-02` · `c1_08_ui_01_hint`
- **Leaves behind:** handle on its hook, toy shop grille down, Bellamy's a meter up, front shutter down, dial at 0; `gary_saw_him`; four photos
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.5 | **Hunted:** 0 | **Tension:** 4

### c1.09_mall_is_yours
- **Where:** free order; in ours `info_desk` (PA mic), `atrium_glass` (sock slide), `camp_sofa`, `cinema_popcorn`, `play_ballpit`. Beside the way: `arcade_door`, `home_14`
- **Do:** interact, throw, pick up, jump; then choose where to sleep
- **Objective:** "Do whatever you want"
- **Done:** any two of the four toys used, then `[E] Sleep here`
- **Enemy:** none. **Light:** ClosedNight: one fitting in six, exit signs, vending machines, a few shop windows on timers: pools with real dark between them, mirrored in the waxed floor. Beautiful. **Sound:** NightFun
- **Mind:** joy, then ownership
- **Place and look:** a closed mall with order in it: carts nested, wet-floor sign by the damp patch, the cleaning cart still in the cinema doorway, which is why the popcorn is warm. Escalators stand still. The playhouse grille has hung a meter off the floor for years, DON'T FORCE IT
- **Beat by beat:** The best five minutes of Danny's year. He takes his shoes off to slide. He stands at the edge of the ball pit with great dignity: "I have a bad back and no insurance. CANNONBALL!" Getting out again takes him longer than getting in. Count climbs 3 → 40 → 300. One deniable wrong detail: the `peeky_statue` faces the other way. `user_4471829: are you by yourself` "By myself? No. I've got, like, three hundred of you." Then **one choice, made with the feet**: where does he want to sleep? `[E] Sleep here` waits at three places: the sofa at the coffee corner (`camp_sofa`, default), the ball pit (`camp_pit`), the front row of the cinema (`camp_row`). He unrolls the sleeping bag, sets the water bottle beside it and leaves the backpack there. The night comes back to this place three times: c2.21, c4.25, c5.21
- **Side route:** look into every dark shop. **Three players:** picks the quiet corner · the ball pit · the cinema, for the thumbnail
- **Hides:** `hide_ballpit` (ball pit, good, 6 m) · `hide_slide` (box, good, 8 m), as toys. **Item / step:** the only place in the game the player has declared safe
- **Expect:** joy, then suspicion of the joy. **Counter:** nothing punishes it. We want them to miss this later
- **Idle:** Danny eats popcorn and looks genuinely happy. After 3 min without a choice he lies down on the sofa by himself
- **NG+:** the PA mic answers. **Difficulty:** none
- **Core:** two toys and the bed. **Beside the way:** the other two toys, every dark shop window (+1:30)
- **Lines:** `c1_09_danny_01-08` · `c1_09_pa_01` · `c1_09_chat_01-05, 07-18` · `c1_09_note_01`+ · `c1_09_ui_01-04` · `c1_09_ui_01_hint` · `c1_09_ui_05`+
- **Leaves behind:** `camp`: bed, bottle and backpack at the place he chose
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

### c1.10_scooter_run
- **Where:** `scooter_start`, `corridor_f_w`, `food_center`, `gallery_s`, `gallery_e`
- **Do:** ride, steer, knock over cones
- **Objective:** "Beat your best lap"
- **Done:** two laps
- **Enemy:** none. **Light:** ClosedNight. **Sound:** NightFun with a beat drop
- **Mind:** fast, loud, happy
- **Place and look:** the upper street from end to end: gallery, food court with chairs up, the glass roof overhead, the whole hall below. Cones from the maintenance bay
- **Beat by beat:** The loop is the upper half of the c5.02 chase in reverse. On lap 2 one cone has been put back upright (slot 1). **Cones that fall stay down for the rest of the night** and lie in the way in c5.02. Count passes 900. "Nine hundred. That's nine hundred people. On purpose." Danny can't stop smiling at the number
- **Side route:** a cone race in the food court. **Three players:** a clean lap · through the cones · talks all the way
- **Hides:** none. **Item / step:** the known way 1
- **Expect:** fun, one more lap. **Counter:** muscle memory for the finale
- **Idle:** the scooter's demo voice says "Low battery. Just like you!"
- **NG+:** a ghost scooter runs your last-run time. **Difficulty:** none
- **Core:** two laps. **Beside the way:** the cone race in the food court, a third lap (+0:45)
- **Lines:** `c1_10_danny_01-05` · `c1_10_pa_01` · `c1_10_chat_01-03, 05-13` · `c1_10_note_01` · `c1_10_ui_01-04` · `c1_10_ui_01_hint`
- **Leaves behind:** fallen cones stay down; one stands up again
- **CP:** no | **Min:** 1.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c1.11_whos_filming
- **Where:** `gallery_s` down to `bellamys_window_l`. Beside the way: `bellamys_window_r`
- **Do:** go, film, press [Film] to cut
- **Objective:** "One more shot, then sleep"
- **Done:** the cut fails
- **Enemy:** none. **Light:** ClosedNight, window spots on their timer, nothing else. **Sound:** NightFun, detuning
- **Mind:** "One more, then bed."
- **Place and look:** Bellamy's window by its own light, seven figures. No. 7 has a hand half raised, at shoulder height, palm out
- **Beat by beat:** He says where he is going to bed: "One more shot, then bed. Bed is a ball pit." (sofa: "Bed is a couch."; cinema: "Bed is the front row.") A mannequin's head is turned toward the glass. Danny makes a joke at it. No. 7 has a hand half raised: "She's waving. ...Hi." Chat: `whos behind you` / `wait who's filming` / `tripod??` / `tripods dont walk lol`. Danny: "It's an auto-follow rig. Forty bucks. Do not buy it." Three seconds later the shot pans to follow him. No music, no comment. He says, "Okay, cut." The player presses [Film]. The REC light **stays on**. "...Huh."
- **Side route:** wave back at No. 7. **Three players:** says good night properly · hurries · asks for one more take
- **Hides:** `hide_rack_2` (rack, poor, 10 m) · `hide_photo_booth` (booth, good, 19 m); not needed. **Item / step:** watching 2
- **Expect:** "Who IS filming?" **Counter:** he gives an answer good enough to drop it. The answer is a lie they can check: the rig is in the bag, in shrink-wrap. And a raised hand, palm out, that he took for a greeting
- **Idle:** the camera drifts closer to Danny on its own
- **NG+:** second footsteps and the reflection start here. **Difficulty:** none
- **Core:** the shot, the pan, the cut that fails. **Beside the way:** waving back at No. 7 (+0:10)
- **Lines:** `c1_11_danny_01-06` · `c1_11_danny_07-09`+ · `c1_11_chat_01-05, 07-11, 13-18` · `c1_11_ui_01-03`
- **Leaves behind:** the REC light, still on
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 4

### c1.12_eighty_four_percent
- **Where:** `atrium_center`
- **Do:** go, look
- **Objective:** none
- **Done:** camera dies
- **Enemy:** none. **Light:** ClosedNight → Blackout: the night circuit goes, exit signs stay on their batteries, very low. **Sound:** jingle down to one note, then nothing
- **Mind:** "Cut. I said cut."
- **Place and look:** from the entrance toward the fountain, section by section, the way it was closed at nine. One after another the vending machines stop humming. That is how one learns that they were humming. The green exit signs stay, on their batteries, and one single machine at the west end of the street, which hangs on another line
- **Beat by beat:** `user_4471829: i can see a door behind you`. Every shop light goes out in order, toward him. Battery icon: 84%. The picture dies anyway. Black. Breathing. "Hello?" We open our eyes in first person, and the camera is lying on the floor, facing us
- **Side route:** none. **Three players:** stands · runs · tells the viewers to relax
- **Hides:** none in time. **Item / step:** circuits 2: need them
- **Expect:** a jumpscare in the dark. **Counter:** none comes. We just moved into his head
- **Idle:** the lights take you anyway
- **NG+:** the camera isn't on the floor. **Difficulty:** none
- **Core:** all of it. **Beside the way:** nothing
- **Lines:** `c1_12_danny_01-03` · `c1_12_chat_01-07` · `c1_12_ui_01`
- **Leaves behind:** main and night circuit dead, exit signs on batteries, one vending machine alive; the camera on the floor by the fountain
- **CP:** no | **Min:** 1.5 | **Cut:** 0.8 | **Hunted:** 0 | **Tension:** 7

**Chapter 1 total: 25.5 min** with two of the four bits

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
- **Beat by beat:** 23:42. Stream reconnects on the phone over `Merryfield_Guest`; bars: No service. Count: 900... **1**. Danny: "Hey, one person. ...Hey." `user_4471829: why did you stop talking`, with `[E] Answer` under it. The dead camera lies where it fell; its lens is fogged from the *outside*. "Somebody breathed on this. ...I breathed on this. I'm gonna say I breathed on this." He hangs it round his neck, and in c2.21 it goes into the bag. (Left lying: it is not there the next time he comes past.) In c4.09 its pouch is unzipped and empty, and Danny does not mention it; it is next seen in c5.07
- **Side route:** every direction. For forty seconds nothing is asked and nothing happens anywhere
- **Three players:** turns in circles with the lamp · runs at once, and the hall is simply big · talks to the one viewer
- **Hides:** `hide_info` (cover, poor, 8 m) · `hide_cart_g` (cover, poor, 11 m). Nobody comes
- **Item / step:** phone as lamp; circuits 2, need them: a single vending machine still hums. An answer (`night_answers`)
- **Expect:** panic at the empty chat. **Counter:** teach Breathe while nothing is wrong
- **Idle:** the phone buzzes on the floor until he picks it up; after 60 s it slides itself off the edge of the fountain step with a clack. Otherwise default. **NG+:** the one viewer is typing... then stops. **Difficulty:** default
- **Core:** the phone, the light, one set of breath, her first question **(counts)**. **Beside the way:** nothing
- **Lines:** `c2_01_danny_01-07` · `c2_01_reply_01`+ · `c2_01_chat_01-02` · `c2_01_ngp_chat_01`+ · `c2_01_reply_chat_01`+ · `c2_01_ngp_typing` · `c2_01_obj` · `c2_01_obj_hint` · `c2_01_ui_back` · `c2_01_ui_camera` · `c2_01_ui_lost` · `c2_01_ui_noservice`
- **Leaves behind:** first person until the last door; the camera round his neck; count 1
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 6

### c2.21_get_your_bag
- **Where:** the place he slept in by his own choice: `camp_sofa` (default), `camp_pit` or `camp_row`. Then `shutter_panel` at the front doors. Beside the way: `main_doors`, `info_hook`
- **Do:** take the backpack, press UP, read the plate
- **Objective:** "Get your bag. Go home."
- **Done:** backpack taken and UP pressed once, in either order
- **Enemy:** none. **Light:** Blackout, one vending machine at the end of the street. **Sound:** none, on purpose. His shoes
- **Mind:** "Okay. Joke's over. Bag, bus, home." Relief at having a plan
- **Beat by beat:** The sleeping bag lies where he left it, only folded back at one corner, the way hotels do it. The water bottle stands within reach, label to the front. "...Did I do that?" He decides that he did. The front doors: steel from top to bottom behind the glass vestibule. UP gives a dead click. A dial stands at 0. HAND WINDING 140 TURNS. HANDLE AT INFO DESK. Danny: "A hundred and forty. That's not a door, that's a workout."
- **Side route:** doors first, bed afterwards. Or straight to the information desk for the handle: he may wind here and now. The dial moves. At 40 the handle comes back round in his hands, slowly, as if somebody stronger stood at the same shaft, and the dial runs to 0, click by click, like something being put away. Nobody is there. It costs nothing. Danny: "...Okay. It slips. It's old." That is not a wall. It is the first time somebody closes a door for him
- **Three players:** walks round the bed first and looks for footprints · grabs the bag and runs · films the corner of the blanket, and has nobody to argue with about it
- **Hides:** `hide_coffee_sofa` (cover, poor, 5 m) · `hide_photo_booth` (booth, good, 16 m). Offered, not needed
- **Item / step:** the backpack: dead camera, power bank, rig in shrink-wrap, the one thing he chose at home. Front shutter 2: need it
- **Why:** "go out the front?" and "break the glass?" are answered here: steel, a dead motor, and laminated panes behind the steel (0.15)
- **Expect:** the bag is gone, or bloody. **Counter:** the bed is made. The first kindness of the night can be explained, and the player explains it
- **Idle:** the vending machine clicks off, then on. **NG+:** the pillow is on the other side. "...I don't sleep on that side." **Difficulty:** none
- **Core:** the made bed, the bag, UP and the plate. **Beside the way:** winding now: forty turns that run back (+0:40)
- **Lines:** `c2_21_danny_01-06`+ · `c2_21_note_01`+ · `c2_21_cap_01`+ · `c2_21_ui_01-02`+ · `c2_21_ui_01_hint`+
- **Leaves behind:** the bag on his back; a dial he has seen at 0
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 5

### c2.02_exit_wont_open
- **Where:** `esc_top`, `exit_corridor_start`, `exit_door`, `exit_glass`. Beside the way: `wc_f_lobby`, `first_aid_bed`
- **Do:** run, push the bar, call 911, read a note
- **Objective:** "Get to the emergency exit"
- **Done:** bar pushed and the note read through the wired glass
- **Enemy:** none. **Light:** Blackout, green exit signs. **Sound:** Unease; somewhere upstairs, once, a scrape (slot 2, the first sound in the dark)
- **Mind:** hope with a push bar. He sprints. Behind the hope: *somebody will have thought of this*
- **Beat by beat:** Past Toy Kingdom a small voice behind the grille: "Hello! Good luck!" He runs on. Up the stopped escalator, along the corridor, against the bar. The door gives five centimeters and meets a chain. He reaches through the gap for the lock, the door falls back, and a link of the chain opens the palm of his right hand. Nothing heroic. He makes a fist and goes on. A chair thrown at the glass comes back: "Tempered glass. Good for them." Behind it hangs a sheet: FIRE STAIR CLOSED FOR HANDOVER. USE MAIN ENTRANCE. *Halvorsen Site Services.* Danny: "It's chained. From the outside. ...Who chains the *outside*?" Beside the door the red pull station wears a plastic bag, OUT OF SERVICE, same company. Calling 911: "Sir, the alarm company shows that building as empty. We'll send a car when one frees up." Mom's number: "Hi, you've reached— Danny, is it recording? Danny?" *Call failed.* Then Zoe, by text, because one does not call Zoe: `hey. funny story. are you near merryfield`. `Not delivered`. He looks at that one a second longer than at the others. If the player never calls, chat does: `user_4471829: i called them`. Danny: "Called who? Numbers guy, called *who*?" Then he writes himself a list, and it is the only task list of the game: *light. phone. front door. home.* The dash of each line is a small drawn box
- **Side route:** the first-aid room and the staff toilets on the same corridor: a cot, a kit, a poster about drinking enough
- **Three players:** reads the note and calls · throws the chair twice · asks the one viewer to call somebody, and somebody does
- **Hides:** `hide_locker_sec` (locker, poor, 39 m) · `hide_wc_f` (stall, good, 35 m). Far, and nothing hunts
- **Blood:** The chain on the outside opens his palm. From here on the hand leaves marks: on the handle, on the glass of the phone, on a switch. (Danny, right hand; fresh)
- **Item / step:** the list. Calling for help 2: it works, and helps nothing
- **Why:** fire exit, fire alarm, phone: three questions, three answers (0.15). **The only no of the whole building**, and it gives its reason
- **Expect:** "Why not call the cops?" **Counter:** you did
- **Idle:** the exit sign buzzes, then dims. Whoever does not touch the phone for 60 s: Danny calls by himself, 911 first. Straying leads back here once: the list needs the word *home* crossed out for a door that does not open. **NG+:** dispatch: "Sir, did you call last night?" **Difficulty:** Lost shows no list, he only says it. Slot 2
- **Core:** the bar, the chain, the palm, the note, 911 or Zoe or Mom, the list. **Beside the way:** first aid room, the second and third call (+0:40)
- **Lines:** `c2_02_danny_01-03, 05-07` · `c2_02_danny_08-09`+ · `mom_greet_mom_01` · `c2_02_dispatch_01-02` · `c2_02_ngp_dispatch` · `c2_02_chat_01` · `c2_02_note_01-02`+ · `c2_02_obj` · `c2_02_obj_hint` · `c2_02_ui_01`+ · `c2_02_ui_call_failed` · `c2_02_ui_dial_911` · `c2_02_ui_dial_mom` · `c2_02_ui_text_failed` · `c2_02_ui_text_zoe`+
- **Leaves behind:** the right hand open: marks from here on; the list on the phone; the no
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
- **Idle:** it just plays; whoever presses `Hold [E]: Stop` can hear it later from the start. **NG+:** skippable, and she sounds more tired. **Difficulty:** none
- **Core:** both voicemails, walking or sitting. **Beside the way:** nothing
- **Lines:** `c2_03_danny_01-02` · `mom_vm1_mom_01-04` · `mom_vm2_mom_01-03` · `c2_03_ngp_skip` · `c2_03_ui_01`+ · `c2_03_ui_01_hint`+ · `core_closet_transcript` · `mom_vm1_ui_01` · `mom_vm2_ui_01`
- **Leaves behind:** both can be heard again; the rule about not looking
- **CP:** no | **Min:** 2.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 3

### c2.04_good_luck_doll
- **Where:** `info_desk`, `info_hook`, `toys_door`, `toys_echo_shelf`; or through the rear corridor and `toys_stock`. Beside the way: `svc_g_mid`, `toys_stock_center`
- **Do:** pick up the map, take the winding handle, crank the shutter, pick up the doll
- **Objective:** "Somebody's in Toy Kingdom"
- **Done:** map taken and the doll squeezed. **Taking her along is a separate choice** (`doll_in_bag`)
- **Enemy:** none. One mannequin stands with its face to the wall and never moves. **Light:** Blackout with one toy-store spotlight on an almost empty shelf. **Sound:** Unease → silence
- **Mind:** "That was a kid. Is it *that* kid?" Fear changes sides: for two minutes somebody needs him, and he walks faster than he has all night
- **Beat by beat:** On the way down, still on the gallery, two steps overhead, then none. Above him is only the ceiling. The information desk, still in order: a handle on its hook, Gary's spare torch in its cradle, a walkie-talkie with its light on, Walt's map, a bell PLEASE RING FOR SERVICE. The note on the map: *in that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. Front one slips by hand these days, use the motor.* "Bellamy's. Arcade. Movie theater. Thank you, Walt." Then the grille of Toy Kingdom, wound by hand, in peace, turn by turn. Every shelf is bare except one doll, Little Echo, facing the door. It is not the boy. The relief is real. "Hello! Good luck!" "...Thanks." A third message is recorded on it, too garbled to make out. "Okay, that one needs batteries." Then, and only if the player asks for it: `[E] Take her`. "Fine. You can hold the flashlight." On the walkie-talkie, whenever he passes: bubbles, a radio playing low, a chair that creaks. Nobody answers. When he goes, one more word squeezes into the list: *engine*
- **Side route:** round the back: rear corridor, stock room, no winding at all. She faces the street; when she speaks the player stands behind her
- **Three players:** winds a turn, listens, winds a turn · winds it all and shouts "Kid?" · films the one lit shelf, and the crowd is back for half a minute
- **Hides:** `hide_train_table` (under, poor, 3 m) · `hide_toy_tent` (box, good, 7 m). Room to learn them, no hunter
- **Item / step:** the kit: handle, torch, walkie-talkie, map. The doll. Front shutter 3: in peace. **What winds up winds down as well**: let go of the handle early and the grille sinks
- **Why:** "why does nobody just switch on the lights?" He does. That is the plan
- **Expect:** the doll will attack. **Counter:** she's the only one in the building who's on your side. **Left behind she is not lost:** she says it once more, quietly, to his back, and in c4.03 she sits at the stock-room door, facing the way he went
- **Idle:** "Hello! Good luck!" again, quieter. Let go of the handle: the grille sinks a hand's width per second. Once read, the map may hang on its hook again: he knows what it says. Whoever never comes gets the map anyway: it slips from under the desk glass when he leans on it for the torch. **NG+:** "Hello again!" **Difficulty:** default. **Film spot:** N01
- **Core:** the kit, the grille, the doll squeezed. **Beside the way:** the bell PLEASE RING FOR SERVICE, which goes through the whole dark building, and nothing comes (+0:10); the stock room (+0:30); **taking her (counts)**: two seconds; tape 3 (c2.90)
- **Lines:** `c2_04_danny_01-05` · `c2_04_danny_06-08`+ · `c2_04_doll_01` · `c2_04_doll_02`+ · `c2_04_ngp_doll` · `c2_04_n01_01-10` · `c2_04_note_01-02`+ · `c2_04_note_bell`+ · `note_02` · `c2_04_cap_01-02`+ · `c2_04_cap_third` · `c2_04_ui_01-02`+ · `c2_04_ui_01_hint`+ · `c2_04_ui_bell`+ · `c2_04_ui_doll` · `c2_04_ui_map` · `c2_04_ui_take`+ · `note_01-02_title`
- **Leaves behind:** handle, torch, walkie-talkie, map; the toy shop open; `doll_in_bag` or a doll on a shelf; *engine* on the list
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 4

### c2.05_bellamys_three_wires
- **Where:** `bellamys_door`, `panel_bellamys` behind the returns rail, `bellamys_center` on the way out. Beside the way: `fitting_2`, `home_stairs_foot`, `svc_g_west`
- **Do:** duck under the grille, push coats aside, open the box, find a hand's width of wire, Wires minigame with three 2 s holds
- **Objective:** "Get some light"
- **Done:** all three wires held, then player has left the store by any of its three ways
- **Enemy:** one mannequin, **cannot kill here**. **Light:** Blackout; then circuit A: a third of the ground floor west, the toilets, the torch cradle. **Sound:** none but the panel hum
- **Mind:** he wants light and hates that he has to turn his back for it
- **Beat by beat:** Gary's grille hangs a good meter up, as for thirty-two years. Between the racks a hanger still swings, and a pale hand lies on it. It stands ten meters off, between you and the street. Hold 1: nothing. Hold 2: one porcelain scrape; you turn, nothing's changed. Hold 3: silence. You turn. It's beside you, copying Danny's exact crouch. "...Nope. No. You were *over there*." Then you have to back out of the store watching it, into the light you have just made
- **One wire is a hand too short** (built 2 January; `Ch2.ShortWire.cs`): behind the door of the box a piece has been cut out. "Somebody took a piece out. About this much." A shop for clothes has wire in three places. No marker says where; he may change his mind until the circuit is on.
  - *A wire hanger* off the returns rail, four steps away. It is steel. It holds, and it ticks as it warms (`[steel ticks as it warms]`). When the whole street is lit (c2.10) it carries as long as it takes him to reach the stairs: then it gives, and he has to come back to this box for one push. "The hanger. Of course it's the hanger."
  - *The cord of the dead till,* clean copper, at the other end of the dark shop and back. The drawer jumps out with its bell, and the figure by the rack has turned round to where he stands. In the drawer no money, only a slip: gloves put by, seven pair, paid in cash on the counter, *never once saw who. Barb.*
  - *The missing piece itself,* round the wrist of the one behind the middle curtain. Its hand is held on with it. He unwinds it, the hand falls. "Sorry. Sorry. I didn't know you were using it." And this one, not the other, stands beside him when the light comes on, with the arm that has no hand stretched out to him.
  - *The player believes:* another box, three times hold. *He does:* quick: the nearest hanger, and has forgotten it by c2.10; careful: walks for the good wire and gets the bell; curious: looks under the curtain and finds out what the piece was for. *Way out:* all three are always open, none kills.
  - *He tells a friend:* "its hand was tied on with the piece that was missing", or "my coat hanger blew the lights an hour later".
  - *In no other scene:* the repair is improvised, and what he used comes back on him
- **Side route:** the fitting rooms: three curtains, one pair of feet. A mannequin's. Out through the stock room into the dark rear corridor, or down the store stairs: the fear you know or the one you do not
- **Three players:** pushes the coats aside for a view first · starts at once · films it, the first crowd since midnight
- **Hides:** `hide_rack_2` (rack, poor, 11 m) · `hide_fitting_1` (curtain, good, 2 m). The first places that count for 0.17
- **Item / step:** the torch gets a cradle with current: from now on it is full whenever he comes back to it. Circuits 3: in peace, almost. Standing still 2: somebody does it to *him*
- **Expect:** "It'll move the second I look away." **Counter:** it doesn't, until they've started feeling silly
- **Idle:** it never moves while you idle. It's polite. A wire let go too early springs back, that one only. **NG+:** it copies you on hold 1, and the third wire is a coat hanger already, bent to fit. **Difficulty:** hold length 1.5 / 2 / 2.5 s. Slot 3. **Film spot:** N02
- **Core:** three wires, the way out. **Beside the way:** the fitting rooms, D04 (+0:25)
- **Lines:** `c2_05_danny_01-06` · `c2_05_danny_07`+ · `c2_05_chat_01` · `c2_05_n02_01-10` · `c2_05_cap_01`+ · `c2_05_ui_01`+ · `c2_05_ui_01_hint`+ · `c2_05_danny_08-11`+ · `c2_05_chat_02-03`+ · `c2_05_note_01`+ · `c2_05_cap_02`+ · `c2_05_ngp_note`+ · `c2_05_ui_02`+ · `c2_05_ui_02_hint`+ · `c2_05_ui_short`+ · `c2_05_ui_hanger`+ · `c2_05_ui_till`+ · `c2_05_ui_wrist`+ · `c2_05_ui_got_steel`+ · `c2_05_ui_got_cord`+ · `c2_05_ui_got_wrist`+
- **Leaves behind:** circuit A: light in the west, toilets, torch cradle; one figure that has learned to crouch; what the third wire is made of (`short_wire_from`); perhaps a hand on the floor of the fitting room
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c2.06_under_the_lamp
- **Where:** `corridor_g_w` toward `corridor_g_e`. Peeky at `corridor_g_e`, under the last lamp. Beside the way: `svc_g_mid`
- **Do:** look, lose interest, let him go back to his work, walk
- **Objective:** "Go up to the arcade"
- **Done:** player reaches `esc_bottom` and he has left it, or leaves the street by the toilets or a rear corridor
- **Enemy:** Peeky, **cannot kill**. **Light:** Blackout, circuit A behind you, one lamp ahead. **Sound:** the jingle, detuned, coming from ahead of you
- **Mind:** proud of the new rule: *I look, it stops.* The pride is what we use
- **Beat by beat:** 00:15. Stare: the lamp blinks off and on, and he's at half the distance. Look away: one bored shuffle *back*. Stare to the end and he stops at arm's length, the lens focuses with a whir, the lamp dies, and he's gone. Danny: "...Did he get closer? He got closer." Later, to nobody: "How long can a guy hold his breath in that thing?" `user_4471829: dont look at it`
- **He is in the way** (built 1 January, night): when the steps are near, or he has been stared at, lamp and torch blink, and he stands at the foot of the escalator, where Danny has to go.
  - *The player believes:* the rule of c2.05: looking holds it. *He does:* he looks. He comes. Stared at to the end it is the old ending of the scene, lens, burst lamp, gone: the way is free, and dark
  - *What frees the steps:* to find the floor more interesting for five seconds. He shuffles back, he gets bored, and he goes back to what he was about to do: seven metres off lies a traffic cone that Danny himself knocked over the rail. He bends down and puts it on its feet, square to the tiles. Behind his back the steps are free. In c2.23 one sees that cone from above, and now knows who
  - *Who stares or runs while he works:* he turns round and comes back, once. Never twice
  - *Who walks into him without looking:* a hand comes to rest on the shoulder. Nothing else
  - *Way round:* toilets and rear corridor, as before. *Hint:* after 24 s the one viewer: `dont look at it`
  - *New here:* the only time that not caring is the deed, and the only time one watches him work and has to go past his back
- **Side route:** the rear corridor: push button, forty seconds of light, nobody there. Longer, and one has to trust a button
- **Three players:** eyes on the floor, walks past · stares him nearer, then runs · zooms in, and zooming is looking
- **Hides:** `hide_cart_g` (cover, poor, 3 m) · `hide_info` (cover, poor, 11 m). He walks past slowly, without looking in
- **Item / step:** the second gaze rule: looking can be the wrong thing
- **Expect:** "Keep your eyes on him." **Counter:** the reflex they just learned brings him. Viewers will work it out before the player does
- **Idle:** he performs once, then leaves. Whoever walks past without looking: 15 m before the escalator the lamp blinks, the tune is suddenly close behind him, and one soft step. **NG+:** he's already at the escalator, waving. **Difficulty:** dwell time. Slot 4. **Film spot:** N03
- **Core:** the lamp and he under it. **Beside the way:** the rear corridor (+0:25)
- **Lines:** `c2_06_danny_01-03, 05` · `c2_06_danny_06`+ · `c2_06_chat_01` · `c2_06_n03_01-10` · `c2_06_obj` · `c2_06_obj_hint`
- **Leaves behind:** one burst lamp; a rule turned round
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 8

### c2.22_the_light_comes_on
- **Where:** `wc_g_lobby`, `wc_g_women`: `wc_w_basin`, `wc_w_stall`. Beside the way: `janitor_sink`
- **Do:** open the tap, close a door, keep still
- **Objective:** "Get off the street for a minute"
- **Done:** the lobby door has closed behind him, or the player has walked out. Whoever ran past the toilets gets the beat on his first visit, up to c2.10; the gauze then lies on the charging bench of c2.23
- **Enemy:** Peeky, two shoes and a trouser hem, **cannot kill**: one door, so no hunt (0.19). **Light:** one movement lamp on circuit A, on for 20 s after the last movement in the room. **Sound:** no music; a relay that clicks, water, paper
- **Mind:** frightened people run toward light and small rooms. "Door. Small room. Breathe." He is right to
- **Beat by beat:**
  1. The lamp clicks on for him. White tiles, one tap. He sets the bag down by the basin. Cold water over the open palm, his own face. For a whole minute nothing. The mirror is a mirror
  2. In the lobby, one scrape. Cubicle, bolt, feet up on the seat. The tap is still running
  3. Twenty seconds later the lamp clicks off, because nobody is moving. That is the good news. "Nobody's moving. Good. That's a good thing." In the dark one learns the rule again, from the other side
  4. **Click. The lamp comes on.** Danny has not moved
  5. Two worn dark shoes pass the gap under the door. Empty folds of ochre fur above them, no weight in the step. They stop at the basin. The tap is turned off, slowly, all the way. A paper towel is pulled, folded once, folded twice, laid down
  6. The shoes turn. They stand in front of the cubicle and do nothing. After twenty seconds the lamp clicks off again: he can keep still as well. **Whoever moves first switches on the light.** If it is Danny, the shoes are one tile nearer
  7. Keep still for eight seconds, or breathe quietly for longer. The lamp comes on for steps that are leaving. The door eases shut on its closer. "...I was gonna get that," he says to the tap. On the basin lies a towel, folded, corner toward the cubicle. Beside his bag, opened for him, a plaster and a roll of gauze from the first aid box. He puts them on without a word and forgets them
- **Side route:** the janitor's closet, one foot in a bucket. From there one sees the lamp go on and off under the door, and has to guess the rest
- **Three players:** closes the dripping tap himself, and hears a towel being folded instead · draws the bolt while the shoes stand there: the lamp drops out, the air moves, and when it comes on the room is empty and the door is easing shut · raises the phone over the partition: that is looking, and the shoes turn round
- **Hides:** `hide_wc_dryer` (cover, poor, 12 m) · `hide_stall_w` (stall, good, 1 m)
- **Blood:** Beside his bag a plaster and a roll of gauze, opened for him. Tap, latch and basin are clean where his hand had been. (Danny; wiped)
- **Item / step:** hiding 3: it works, and costs breath and time. Standing still 3. Light that notices you 2
- **Expect:** a face in the mirror; a face over the partition; the door torn open. **Counter:** none of the three, on any run. He came to turn off the tap
- **Idle:** idling is correct. Whoever moves too often: the shoes stand one tile nearer, and nearer, and then the lamp drops out and they are gone; the towel is folded all the same. **NG+:** the towel is already folded when he comes in. **Difficulty:** Viewer lights the floor by the exit sign; Lost: 12 s of stillness. Reduced sensitive content: unchanged. Caption for each click and step, with direction
- **Core:** water, dark, light, the shoes, the towel. **Beside the way:** the janitor's closet, D03 (+0:20)
- **Lines:** `c2_22_danny_01-05`+ · `c2_22_note_01`+ · `c2_22_cap_01-06`+ · `c2_22_ui_01`+ · `c2_22_ui_01_hint`+
- **Leaves behind:** the hand bandaged; tap closed, towel folded; every mark he left here is wiped
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c2.07_arcade_noise
- **Where:** `play_door`, `play_tunnel`, `play_ballpit`, `arcade_center`, `panel_arcade`. Beside the way: `play_stage`, `svc_f_east`
- **Do:** crawl, Breakers minigame with an amp limit, throw a handful of coins as noise
- **Objective:** "Get your phone back"
- **Done:** 40 A or less on the board, main breaker thrown
- **Enemy:** mannequins, first ones that kill. **Light:** Blackout; every live cabinet gives light. **Sound:** eight cabinets screaming at once
- **Mind:** nine percent. "If this dies, there's nobody here." He means the light. It is the first time tonight he says something true about himself, and he does not notice
- **Beat by beat:** The arcade's grille is down and the switch for it is inside. The playhouse next door hangs open a meter, as it has for years, DON'T FORCE IT. On hands and knees through tunnels made for eight-year-olds. He is 1.80 m: the backpack comes off and is pushed ahead, one shoulder goes in before the other, and he fills the pipe so completely that he cannot see past himself. "I was eight the last time I fit in this." Over the ball pit, through the staff door. The balls settle, and then settle again after he has stopped moving. Then power comes back as chaos. The cabinets light the room but bury the scrape you need to hear. Kill them one by one: safer to hear, harder to see. On the change machine stands a tin, *CLAIRE'S COLLEGE* on a strip of tape, eleven dollars in quarters. "Sorry, Claire. It's an emergency." A handful thrown into the far corner, and everything that listens goes there. In the panel door hangs a card with six spare fuses. `is it always that loud`, with `[E] Answer`. When the main goes in, the grille rolls up by itself: the short way out is new
- **Side route:** the rear corridor and the arcade's back door: longer, silent. On the playhouse stage stands the television of tape 4 (c2.91)
- **Three players:** kills cabinets from the far end inwards and keeps the light at the exit · main breaker first, then through the noise · leaves the brightest one on for the picture
- **Hides:** `hide_air_hockey` (under, poor, 9 m) · `hide_sim` (booth, good, 5 m). The noise covers everything, both ways
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** six fuses. **The coin tin:** first use here, noise in another place; second use in c4.24, the vending machine (or the flash of the photo booth, one quarter: three seconds in which the whole street is seen, and everything in it stands); third use in c5.02. The arcade gives the phone its Wi-Fi back at full strength, and the bench outside charges it. Circuits 4: under pressure. An answer
- **Expect:** "Turn everything off." **Counter:** the last cabinet off is the darkest moment of the chapter. Players choose which one stays
- **Idle:** cabinets time out by themselves, one every 40 s. After a death in here: the seat of the racing machine is lit from inside, somebody breathes in it and holds his breath, a single shoe lies before it, and the dark waits 15 s instead of 9. It goes on until he has sat in a hiding place once. Nobody is in there. What he had switched off stays off after a death (not on Lost). Whoever comes up behind him at the board says so first, porcelain at his ear, and then waits: 4 / 3 / 1.4 s in which one look over the shoulder saves him. The look goes to the one that is near, also at his elbow. **NG+:** a cabinet shows your last run's death. **Difficulty:** active mannequins 2 / 4 / 6. Slot 5. **Film spot:** N04
- **Core:** tunnels, eight cabinets, the board, her question **(counts)**. **Beside the way:** the rear corridor (+0:30); tape 4 (c2.91)
- **Lines:** `c2_07_danny_01-03` · `c2_07_danny_04-07`+ · `c2_07_reply_01`+ · `c2_07_chat_01` · `c2_07_n04_01-10` · `c2_07_reply_chat_01`+ · `c2_07_note_01`+ · `c2_07_cab_01-08` · `c2_07_obj_hint` · `c2_07_ui_01-02`+ · `c2_07_ui_load` · `c2_07_ui_main` · `c2_07_ui_over`
- **Leaves behind:** circuit B, arcade grille up, fuses and coin tin in the bag, one cabinet he left on, Wi-Fi strong
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.0 | **Hunted:** 2.5 | **Tension:** 8

### c2.23_look_what_i_did
- **Where:** `gallery_rail`, `bench_charge`. Beside the way: `food_center`
- **Do:** lean, look down, plug in the phone, take a picture
- **Objective:** none
- **Done:** 25 s at the rail or the bench, or simply walked on
- **Enemy:** none can spawn for 90 s. **Light:** Blackout with circuits A and B: two lit pieces of a dark mall. **Sound:** one soft note of the jingle, the hum of a drinks machine that is back
- **Mind:** proud, and he deserves to be
- **Beat by beat:** He counts his lights aloud, to nobody. "Nine, ten, eleven lights. I'm basically a power company." Phone 9 → 40%. "Look at that. I did that." The one viewer: `i liked the part with the lights`. He takes a picture over the rail: two lit pieces of a dark mall. It lands in the album **"Posted"**, and there it stands beside `on vacation!!` and its sunset, `beach_sunset_SAMPLE.jpg (watermark removed)`. It is the first picture in there with nothing next to it. He does not notice. "I'm gonna post this and nobody's gonna believe I fixed stuff." `No service`. "...Nobody's gonna watch it. Same thing." Leaning over the rail he sees a traffic cone from the evening, upright, square to the tiles
- **Side route:** right round the gallery. **Three players:** sits down · looks for movement below, and there is none · asks the viewer whether that was good
- **Hides:** `hide_ball_wall` (cover, poor, 25 m) · `hide_race_pods` (cover, poor, 24 m). Not needed
- **Item / step:** the known way 3: the whole mall from above, in peace. Losing a light only hurts if one has seen it
- **Expect:** the lights go out now. **Counter:** they do not
- **Idle:** he hums the jingle and stops when he notices. No picture taken: he looks at the two lights without the phone, and says the last two sentences all the same. **NG+:** there is a second phone on the bench, charging. It is his model. **Difficulty:** none
- **Core:** the rail, the bench, the picture. **Beside the way:** right round the gallery, a talk with the one viewer (+0:40)
- **Lines:** `c2_23_danny_01-04`+ · `c2_23_chat_01`+
- **Leaves behind:** phone at 40%; one picture in *Posted*
- **CP:** yes | **Min:** 1.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 2

### c2.08_corner_of_your_eye
- **Where:** `play_door` front, between the arcade and `cinema_box`. Peeky stands *inside* the playhouse, behind `w_play_l`. Beside the way: `svc_f_mid`, `food_center`
- **Do:** walk past, keep both in view; lead two figures out of a door
- **Objective:** "Get to the cinema"
- **Done:** player is in the hall of the cinema (`cinema`)
- **Enemy:** both rules. One mannequin on the walkway. Peeky can't cross the glass. **Light:** playhouse night-light. **Sound:** room ducks when he's centered
- **Mind:** "Don't look. Don't look. Is it *there*?"
- **Beat by beat:** He stands where the player crawled seven minutes ago. Look at the mannequin and Peeky's behind it. Danny, once: "Corner of your eye." Then the thing the whole night rests on, shown once and plainly: his lens turns away from the player, toward the figure on the walkway. A whir. Behind the glass he raises his left arm, slowly, like somebody showing somebody else. One scrape. When the player looks back, the figure has its left arm up. **He was not threatening. He was dressing the window.** Danny knows the gesture from work: "That's what I do with brides. 'Arm up. Little more. Perfect.'" Afterwards he draws a smile into the smear of children's fingerprints on the pane. Danny's breath makes a small fog on the glass. On the other side there is a face against it, and no fog
- **The ushers** (built 1 January, night): in front of the left door of the hall stand two figures, shoulder to shoulder, left arm up, if he has just taught it to the one on the walkway. They all do what he shows them.
  - *The player believes:* what one looks at stands still, and that is safety. *He does:* he walks up to them with his eyes on them, and they will stand there until morning. "Nope. You first."
  - *What opens the door:* to turn round and walk off. They follow, keep two metres, and the door is free; then round them, and now the eyes have to be on them. From too near they have nowhere to go: after two and a half seconds without a look one of them has stepped beside the frame, arm up, like somebody who holds a door for a guest
  - *Way round:* the second door of the same hall, 13 m further on. They never kill here, on no difficulty: a death would cost the whole arcade again. *Hint:* after 22 s at the door: "They stay where they are for as long as you look at them"
  - When it opens, knuckles on the glass, far behind: he has seen it and is pleased
  - *New here:* the gaze rule as a tool. Until now looking away was the danger; here it is how one moves furniture
- **Side route:** the rear corridor, or through the food court and round: the same foyer from the other end, and the glass is only a yellow shape far off
- **Three players:** counts tiles · runs, and the glass knocks · films past him, and the figure stands better in every picture
- **Hides:** `hide_ball_wall` (cover, poor, 9 m) · `hide_slide` (box, good, 13 m). The slide is on his side of the glass
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** both gaze rules together. The boss's sign (0.12)
- **Expect:** "That's impossible." **Counter:** it's a skill, and they get it in under a minute
- **Idle:** he taps the glass. That's all. Whoever walks straight on gets it while he passes, and the knuckles on the glass beside his ear. **NG+:** the smile is already drawn, from the outside. **Difficulty:** dwell time
- **Core:** past the glass, the raised arm. **Beside the way:** round by the food court (+0:30)
- **Lines:** `c2_08_danny_01-02` · `c2_08_danny_03`+ · `c2_08_chat_01` · `c2_08_obj` · `c2_08_obj_hint`
- **Leaves behind:** a smile in the fingerprints; a figure with its left arm up
- **CP:** no | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 7

### c2.09_nothing_happens
- **Where:** `panel_cinema`, `cinema_seat` row, up to `cinema_projector`. Beside the way: `cinema_screen`
- **Do:** Projector minigame: thread the film, start the reel, throw the breaker
- **Objective:** "Fix the cinema breaker"
- **Done:** reel runs 90 s and the breaker holds
- **Enemy:** **none. Truly none.** **Light:** Blackout, projector beam. **Sound:** projector ticking, then silence
- **Mind:** "Now. It has to be now." For four minutes
- **Beat by beat:** The foyer is open, the cleaning cart still in the doorway, the popcorn lukewarm. The seats are empty when you go in. They're empty the whole time. A 1996 ad plays: "Smile! You're at Merryfield!" Nothing happens. `was that a movie? it looked nice`, with `[E] Answer`. On the way out, every seat is folded up but one
- **Side route:** under the seats: popcorn, a lost shoe. The rear door, with carpet rolls leaning against it; it opens inward a hand's width, onto dark. Whoever camped in the front row finds his sleeping bag there, folded, and nobody mentions it
- **Three players:** sits near the exit · walks up and down · films the ad
- **Hides:** `hide_row_mid` (row, poor, 12 m) · `hide_row_back` (row, good, 3 m). Everybody chooses one. Nobody comes
- **Item / step:** circuits 4 again, in complete quiet. An answer
- **Expect:** certainty that it's coming. **Counter:** it isn't. They'll call this the worst room in the game
- **Idle:** the film loops. A film threaded wrong flaps out of the gate and has to go in again; that is the worst that can happen here. **NG+:** two seats are down. **Difficulty:** none. Programmers: please resist adding anything
- **Core:** thread, reel, breaker, nothing, her question **(counts)**. **Beside the way:** under the seats, his own folded sleeping bag, D05 (+0:30)
- **Lines:** `c2_09_danny_01-03` · `c2_09_reply_01`+ · `c2_09_pa_01-02` · `c2_09_chat_01` · `c2_09_reply_chat_01`+ · `note_03` · `c2_09_obj` · `c2_09_obj_hint` · `c2_09_ui_ad` · `c2_09_ui_reel` · `note_03_title`
- **Leaves behind:** circuit C; one seat down; popcorn eaten; the reel still in the gate, with a good deal of film after the advertisement
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c2.10_music_is_on
- **Where:** `gallery_w`, `stairs_f_door`, `stairs_g_door`, `stairs_b_door`; whoever takes the escalators comes along `corridor_g_w`. Beside the way: `food_counter`
- **Do:** walk, take the stairs
- **Objective:** "Get down to the generator"
- **Done:** player reaches `stairs_b_door`, or arrives below by the store stairs or the hoist shaft
- **Enemy:** mannequins stand lit in every window, all posing. They only move behind you. **Light:** ClosedNight on the building battery for 2 min, then Blackout, section by section from the east. **Sound:** MallDay, half speed, everywhere; under the floor an engine that coughs, tries, nearly catches and gives up
- **Mind:** "Yes! Three!" Then: "Why is the music on?"
- **Beat by beat:** Lights, windows, a sign that turns: two minutes of a mall that wants to open. Nothing with a motor moves; the escalators stand, the shutter gives its dead click, exactly as Walt wrote. Then from window to window, always in the next one, the lens whirs away from you and something scrapes: he is walking the street behind the glass, setting them out. One figure less in each. The battery dial sinks. "No, no, not on the stairs. Not on the stairs." The lights go out toward him, the last one over the service stairs, which have stood open all night. Now there is a reason to take them
- **He comes up the stairs one wants to go down** (built 1 January, night): as soon as Danny leaves the cinema there are padded steps in the stairwell, three, each nearer; the door opens, and he comes out, humming, on his way to the window beside the ticket booth. He has windows to do.
  - *The player believes:* two minutes of light, straight to the stairs. *He does:* he stops, and has five seconds to be somebody else
  - *Three ways out:* out of sight (cleaning cart, food court); standing still on the empty plinth beside the window, as one of them, and he goes past the face without a look; or round by the other side of the gallery
  - *Seen in the open,* in front of him and nearer than nine metres: he does not hunt. Black, fur, a hand under each arm, and Danny stands on the plinth, where he belongs. Chin up. The lens takes him. "I'm plastic. I'm plastic." Then he turns to the next window. Once, never twice. It is c2.08 from the inside
  - The figures leave their windows only after he has gone by. Whoever takes another way down never meets him
  - *New here:* one is in danger of nothing but being put right; and the safest place in the street is the one among them
- **The coat hanger gives** (built 2 January; only for whoever mended panel A with one in c2.05, not on Lost, where A is out from the start): on the stairs there is a crack below, and the dark comes at once. The engine wants all three switched in, so he has to go back to the box at the back of Bellamy's, through the dark street, with those behind him who have left their windows. The steel still ticks. "The hanger. Of course it's the hanger." One push, and the lamps of circuit A are the only light for the rest of the way
  - *The player believes:* bad luck. *Then he hears the ticking,* and knows who did that. *He tells a friend:* "my coat hanger blew the lights an hour later"
- **Side route:** the store stairs inside Bellamy's, or the dead goods hoist behind the food court, stuck between floors with a hand lamp inside, still on. Somebody hung it there so that nobody would fall
- **Three players:** walks backwards · sprints, and arrives with company · dances for one viewer, and the windows are lit for him
- **Hides:** `hide_rack_2` (rack, poor, 16 m) · `hide_photo_booth` (booth, good, 14 m). They do not search, they only follow
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** circuits 5: the rule breaks, what he repaired sinks by itself (first undoing, 0.8). The known way 4: do not run. The list: *engine*
- **Expect:** relief. **Counter:** success is what woke the building up
- **Idle:** window lights go out one by one; after the last one he stands in the dark and hears them stop where they are. Down is still open. **NG+:** one window pose is Danny's. **Difficulty:** how many leave their windows. On Lost circuit A is dark again when he comes out of the cinema: one switch in Bellamy's, five seconds, on his way to the stairs, and the music starts with it. Slot 6
- **Core:** two lit minutes, the dark, the stairs. **Beside the way:** the goods hoist and its hand lamp, the store stairs, the flash of the photo booth (+0:30)
- **Lines:** `c2_10_danny_01-03` · `c2_10_danny_04-05`+ · `c2_10_ngp_danny` · `c2_10_chat_01` · `c2_10_obj` · `c2_10_ui_01_hint`+ · `c2_10_ui_battery` · `c2_10_ui_power` · `c2_10_danny_06`+ · `c2_10_ui_02`+ · `c2_10_ui_02_hint`+
- **Leaves behind:** A, B and C switched in, battery empty; windows with gaps; the hand lamp still burning
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.1 | **Hunted:** 1.5 | **Tension:** 8

**Optional scenes of this chapter.** Beside the way, each at most once a night.

### Tape 3, sign-ups (`c2.90_tape_number_eight`)
- **Where:** `info_desk`, a small television under the counter; from c2.04 on. Then June 13, 1996, first person
- **Do:** sign, wait in line, or leave
- **Objective:** "See what's on the tape"
- **Done:** the sheet is signed and the front doors are pushed, or the tape is stopped
- **Enemy:** none. **Light:** evening sun of 1996, tape grain. **Sound:** a full mall, Ricky with a megaphone
- **Mind:** "I'm the contestant." And then: "Which one?"
- **Beat by beat:** You sign on line 8. Your hand writes `De—` before someone bumps the table. Nell, in line in front of you: "Are you nervous? Don't be. You literally just stand there." Ricky: "And you'll be our lucky eight!" Then you wait, and nothing is asked of you any more. The only thing left to do is walk out of the front doors. A car horn, a woman's voice: "Hon? Dinner!" The picture goes on without you: seven people and a gap
- **Hides:** none. **Expect:** a trap in the line. **Counter:** a girl went home for dinner. Whoever compares the handwriting with the Post-it in c0.02 knows who
- **Idle:** the line moves up, the tape ends by itself after two minutes, unsigned. **NG+:** skippable. **Difficulty:** none
- **Lines:** `t3_ricky_01-03` · `t3_crowd_01-02` · `t3_nell_01` · `t3_label` · `t3_obj` · `t3_osd_01` · `t3_prompt_sign` · `t3_prompt_wait` · `t3_written`
- **Leaves behind:** a sheet with `De—` on line 8; the same hand as on the Post-it of c0.02
- **CP:** no | **Length:** 2:00, beside the way | **Hunted:** 0 | **Tension:** 2

### Tape 4, mascot tryout (`c2.91_tape_mascot_tryout`)
- **Where:** `play_stage`, on the way through the playhouse in c2.07 or at any time later; its fuse is one of the six. Then May 4, 1996, inside the head
- **Do:** `[Hold breath]` to stay in character, `[E] Dance`
- **Objective:** "Make her laugh"
- **Done:** she laughs until she can't breathe
- **Enemy:** none. **Light:** two eye holes, a gym. **Sound:** his own breath, close; her laugh, far
- **Mind:** "So that's what it's like in there." Sam is 23, he needs the money, and he is happy
- **Beat by beat:** "It smells like soup in here." "Do the walk. Sammy, do the walk!" Every step is half a beat late, because he cannot see his feet. That is where it comes from. "I can't see a thing in here." "You don't have to see me. I can see you." A man with a clipboard: "Don't talk in the suit, pal. Peeky doesn't talk. Peeky smiles."
- **Hides:** none. **Expect:** something in the suit with him. **Counter:** only a sister
- **Idle:** she makes faces until he moves. **NG+:** skippable. **Difficulty:** none
- **Lines:** `t4_crowd_01-02` · `t4_nell_01-03` · `t4_sam_01-03` · `t4_label` · `t4_obj` · `t4_osd_01` · `t_prompt_dance`
- **Leaves behind:** why he is always half a beat late
- **CP:** no | **Length:** 2:00, beside the way | **Hunted:** 0 | **Tension:** 1

### Occupied (`c2.95_occupied`)
- **Where:** any hiding place with a door or a curtain, once a night: after c2.05 and before c3.07, or between c3.08 and c4.06 if he has stood No. 3 up. Never in c2.22, never while something hunts him
- **Do:** stay
- **Objective:** none
- **Done:** 75 s in one place, with some input every 30 s
- **Enemy:** No. 3, the hotel doorman; he cannot harm anybody here. **Light:** whatever comes through the gap. **Sound:** his whisper; one scrape, polite; cardboard on a hook
- **Mind:** "I'll just stay here."
- **Beat by beat:** 20 s: "Okay. New plan. I live here now." 32 s: "Rent's good. It's quiet. I could get a little lamp." 45 s: something slides in under the door. "...Is that a pretzel?" 52 s: "It's warm. Why is it warm? ...Oh, it's so good." 75 s: the door opens. A mannequin in a doorman's coat, No. 3 on his foot. He sees Danny. They look at each other. He closes the door again, gently. "...Occupied." Outside a hand-lettered card is hung on the handle: OCCUPIED. In c3.08 it is the same No. 3 who lies on his face in the doorway
- **Hides:** this one; safe for the rest of the night, outside everything in 0.17
- **Expect:** to be found. **Counter:** somebody respects it. The kindest thing a mannequin does all night, and the reason to go back for him
- **Idle:** no input for 30 s stops the count: he has fallen asleep at the desk, and nothing comes. Whoever leaves early finds the pretzel on the floor outside. **NG+:** once more; then Danny holds the door open a hand's width: "Okay, so we're doing two now." **Difficulty:** none
- **Lines:** `e2_danny_01-06` · `e2_crowd_01-02` · `e2_chat_01-04` · `c2_95_note_01`+
- **Leaves behind:** one place marked OCCUPIED, outside every memory of the search
- **CP:** no | **Length:** 1:15, beside the way | **Hunted:** 0 | **Tension:** 2

**Chapter 2 total: 34 min**, and what lies beside the way

---

## 4. Chapter 3: "The Living Window"

New idea: **your light is your gaze.** An unlit mannequin is an unseen mannequin.

**The chapter in one breath.** The service level is where the mall keeps what it does not show: figures, paper, an old stage, an engine. He goes down for the engine and is led through the rooms by small ordinary needs: a socket, fuel, a sound of people. Each need brings him one tape nearer to a girl who stood in a window. The deepest fear of the chapter is not the dark. It is that everybody saw it.

### c3.01_light_is_looking
- **Where:** `svc_west_mid` to `storage_door`. Beside the way: `archive_lockers`
- **Do:** flashlight on/off, walk
- **Objective:** "Find the generator room"
- **Done:** player reaches `storage_door`
- **Enemy:** one mannequin, slow. **Light:** Blackout, one bulb on a 6 s cycle: a stair-light timer from the first year that somebody has wedged. **Sound:** Unease, dripping, scrape
- **Mind:** trespassing. "Light ahead. Step by step."
- **Beat by beat:** **At the top of the stairs**, with the doll in his bag, she says it once: "Hello! Good luck!" "...Not now." Then down. The bulb goes off: scrape. You were looking right at it. Bulb on: it's closer. Put the flashlight on it and it holds. Voicemail 3 arrives **at the bottom**, on the last step: she has set his father's place, as she does on the fourteenth. "You don't have to say anything about it." "...I know what day it is." Between the doll and his mother lie at least twenty seconds: two kind voices, one after the other, never over each other
- **Side route:** a service locker at the foot of the stairs, room for one. Or sit on the steps until she has finished: nothing comes while she speaks
- **Three players:** walks only in the light · runs through one dark · films the bulb, and the phone's lamp is off while he does
- **Hides:** `hide_store_wrap` (sheet, poor, 6 m) · `hide_archive` (locker, good, 12 m). The good one lies behind the bulb
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Item / step:** light 3: light is gaze. An answer: voicemail 3 to its end
- **Expect:** "I'm staring at it, that's not fair." **Counter:** three slow cycles before it can reach you, so they learn it alive
- **Idle:** the bulb stays on. Whoever keeps his lamp off and stands: after three cycles it is an arm's length away and waits there. Whoever stays on the stairs stays alone. **NG+:** the bulb cycle is random. **Difficulty:** cycles before contact 4 / 3 / 2. Slot 7
- **Core:** the stairs, the bulb, voicemail 3 **(counts if he hears it out)**. **Beside the way:** the lockers, sitting on the steps (+0:30)
- **Lines:** `c3_01_danny_01-03` · `c3_01_danny_04`+ · `mom_vm3_mom_01-03` · `c3_01_doll_01`+ · `c3_01_obj` · `c3_01_obj_hint` · `c3_01_ui_vm` · `mom_vm3_ui_01`
- **Leaves behind:** one figure at arm's length in the light; a mother who has laid two places
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 6

### c3.02_sixty_one
- **Where:** `storage_center`, `storage_bench`, `storage_back`. Beside the way: `workshop_center`, `costume_center`
- **Do:** pull lamp cords, read foot tags, chalk a tick, walk
- **Objective:** "Get through storage"
- **Done:** player reaches the studio or the backstage corridor. Finding the odd one is not required; whoever finds it gets the scare here, whoever does not gets it in the studio
- **Enemy:** mannequins, only in unlit rows. **Light:** Blackout; four rows with pull-cord lamps, only two lamps at a time. **Sound:** Dread, near-silent; each cord one click
- **Mind:** "It's just storage. It's a *lot* of storage." Players start counting by themselves. That is the whole trap: a clever kind of fear feels like control
- **Beat by beat:** The engine is behind the far wall, past the studio. In between stand four rows of what was left over from thirty-four years of windows, wrapped, tagged, dry. On the bench Walt's stock list: 60, 60, 61, 60, *I'm going home*, and a piece of chalk on a string. You count 61. The odd one's tag has today's date and one word: `HOLD`. When you tick it, the lamp behind you goes out. All sixty are facing you now. Danny: "Hey, everybody." No door opens for it. Knowledge is the reward: whoever has ticked them knows where not to turn his back
- **In the way (straight across):** Two metres in, the lamp before him goes out and his own light sinks for a second. When it burns again there is no gap in the second row: five of them stand shoulder to shoulder under the lamp, two more under the next one. **Believes:** I have to get past them. **Does:** shines at them, and that is exactly what holds them. **Wit:** nobody moves under a lamp. Pull the cord over them, look away, and they have made room, with a scrape, behind his back; or the long way at the west wall, or the north door, both free at all times. A third lamp puts the oldest out, and that is a way too. Hint after 38 s. Once he is in, the row has no gap again behind him. The first one who walks in this room only comes and stands there; from the second on they take hold
- **The one who counts (second half of the room):** Sixty figures, and one who counts them and always forgets himself: that is why Walt's list says 61. He cannot see in the dark either, he listens. Four short strokes of chalk, one across, then silence. Before the studio door stands a rail of wrapped coats with a wheel that squeaks. **Believes:** I run to the door. **Does:** runs, and the chalk stops. **The rule, learned by cause and effect:** while it scratches one may walk and push; when it is still, one had better be too. Running is louder than chalk. Heard once: every head turns and he comes nearer. Heard twice (Viewer three times): one of them starts to walk. **Ways out, each with a price:** walk and push to its rhythm (quick, needs the ear) · stand until he has reached you: a tick behind your ear, `61`, and from then on you are stock and nobody looks for you (costs half a minute with him coming nearer) · find him: pull the cord over the sound or keep the torch on it, in light he is only a figure · tick off the right one, the tag says `HOLD`, and the chalk is put down for good · the north door and the workshop, no coats, longer. Hint after 36 s, earlier once he has been heard
- **Quick / careful / curious:** runs, is heard, learns it at the coats with his hands full · stands at the first silence and is counted · goes towards the sound with the torch and finds the one that is not on the list
- **What he tells a friend:** "It was counting them. And it stopped when I moved." **In no other scene:** a threat that is safe while one hears it. It is the mirror of the chapter's own rule: light is gaze, and here silence is
- **Side route:** the north door: backstage corridor, workshop, costume store, stage door. Longer, and full of empty clothes
- **Three players:** counts and ticks · runs straight across, and a minute later the odd one sits in the audience of the studio, second row · films a row and gets a wrong count from the chat
- **Hides:** `hide_store_aisle` (cover, poor, 2 m) · `hide_store_cage` (box, good, 8 m). Rows with company
- **Caught:** scene 4 of `17-blood-and-death.md`, *the arm*
- **Blood:** On Walt's bench a figure waiting to be mended, chipped at the temple. What has run out and dried on her cheek is not varnish. (one of the seven; old, brown)
- **Item / step:** chalk. Counting 2 and 3 (the first was the seven in the window)
- **Expect:** "Which one moved?" **Counter:** it's a real puzzle with a real answer, so they stop guarding their backs
- **Idle:** the lamps never go out on an idle player. A wrong tick rubs off; Walt's list has three of them. **NG+:** there are 62. **Difficulty:** Viewer highlights the wrong row once; Lost reshuffles once. Slot 8. **Film spot:** N05
- **Core:** through the four rows, past the one who counts, the coats from the door. **Beside the way:** counting to the end, the tag `HOLD`, workshop and costume store, D06 (+1:15)
- **Lines:** `c3_02_danny_01-04` · `c3_02_danny_05`+ · `c3_02_ngp_danny` · `c3_02_n05_01-10` · `note_04` · `c3_02_tag_01-06` · `c3_02_tag_hold` · `c3_02_ui_01`+ · `c3_02_ui_01_hint`+ · `c3_02_ui_lamps` · `c3_02_ui_list` · `c3_02_ui_tag` · `note_04_title` · `c3_02_danny_06-10` · `c3_02_ui_04` · `c3_02_ui_05_hint` · `c3_02_cap_02-06` · `c3_02_ui_03_hint` · `c3_02_ui_61` · `c3_02_ngp_62` · `c3_02_cap_01`
- **Leaves behind:** chalk ticks on feet, for anybody who needs his back free; the odd one follows
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 1 | **Tension:** 7

### c3.03_tape_opening_day
- **Where:** `studio_door`, `studio_center`, `tv_cart_studio` by `studio_control`; flashback in `studio_audience`. Beside the way: `studio_dressing`
- **Do:** Fuses minigame for the TV cart, play T1, `[E] Clap`
- **Objective:** "Charge your phone"
- **Done:** T1 finished
- **Enemy:** none. **Light:** Blackout → Flashback1996. **Sound:** Flashback, big crowd
- **Mind:** tired. The phone has been his lamp since the stairs: six percent. And a television is company
- **Beat by beat:** A real little TV stage from the nineties, under dust: seven plinths, sashes, one clean footprint on the seventh. By the control desk stands a television on a cart with a socket and a blown fuse; he has six of them on a card. The tape is already in. The studio blooms into 1996. Ricky Valentine: "Eight contestants! Twenty-four hours! Last one standing goes on TV!" Clap and the crowd claps with you; clapping charges your phone. Nell, 19, daffodil pin, winks at her brother in the yellow suit: "What if I gotta stop?" "Then you raise your hand, sweetheart! But you won't!" "Looks like Number Eight got cold feet, folks!"
- **Side route:** walk past it. The cart waits one door further on (9.1). The wardrobe with seven costumes and an eighth hanger, and the framed rules with one line struck out: *If you need to stop, raise your hand.* Beside it, in pencil: *looks bad on camera* (note 5). **Whoever has read it knows in c3.10 what he is looking at, before anybody else**
- **Three players:** sits down and watches · claps like mad · reacts for the viewer, and the viewer does not write anything
- **Hides:** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m). Not needed
- **Item / step:** first fuse used; phone 6 → 30%. Watching 3: you clap. A refusal counts if the applause sign passes without him
- **Expect:** a safe, fun cutscene. **Counter:** it is. We want them to like clapping
- **Idle:** a man nudges you: "C'mon, clap!" Fuse in the wrong way round: a click, nothing else. **No fuse yet:** the set is dark and not dead: it hums, louder when he is near, and its tube glows three times for a moment and lights whoever stands before it. Trying it makes it glow as well. After 26 s in the room there is cloth behind the set, a fuse goes in, and it plays. Nobody is there. **NG+:** Ricky says "Welcome back, folks!" **Difficulty:** none
- **Core:** fuse, socket, tape 1 with the raised hand **(the applause sign counts)**. **Beside the way:** the wardrobe and the struck-out rule (+0:30)
- **Lines:** `c3_03_danny_01-02` · `c3_03_danny_03`+ · `t1_ngp_ricky` · `t1_ricky_01-07` · `t1_ricky_08`+ · `t1_crowd_01` · `t1_doll_01` · `t1_nell_01` · `t1_nell_02`+ · `note_05` · `c3_03_ui_01`+ · `c3_03_ui_01_hint`+ · `c3_03_ui_charge` · `c3_03_ui_vcr` · `note_05_title` · `t1_label` · `t1_osd_01` · `t_prompt_clap`
- **Leaves behind:** phone at 30%; the ring corridor lit by the cart; `raise your hand` said aloud once
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 2

### c3.21_the_dock
- **Where:** `generator_door` (the gauge), then `loading`: `loading_center`, `dock_hoist`, `trailer_mid` behind the big door with `trailer_crate_8`, `dock_can`. Beside the way: `boiler_center`, `loading_crates`
- **Do:** read a gauge, haul a chain, lift the can
- **Objective:** "Get diesel from the dock"
- **Done:** the can is in his hands and he has left the bay. The big door is never asked for
- **Enemy:** one mannequin behind the pallets, slow; it stops when the chain stops. **Light:** Blackout; under the big door a thin strip of a paler dark. **Sound:** Unease; cool air, a shower passing far off, the chain. Behind the archive door somebody is clapping. Not now
- **Mind:** docks have doors. "Trucks come *in* from somewhere." The biggest hope of the night so far, and nobody has suggested it to him
- **Beat by beat:** The engine's gauge reads E. Walt's plate: DIESEL'S ON THE DOCK. In the bay the can stands beside a chain hoist and a cage with bales of cardboard, where one would put it so that nobody has to look for it. Every player will pull the chain. He has worked on docks like this one, and his body knows how: feet apart, hand over hand, weight and not arms. Forty centimeters, a meter, back to the room, arms over the head. Behind the door is no yard. It is the inside of a trailer, docked tight, as trailers are, in the tunnel under the forecourt. Eight tall crates, straps, a consignment note: BELLAMY'S FIXTURES, WINDOW GROUP, 8 PCS. **COMPLETE SET ONLY.** COLLECTION 15 JUNE 0900. Seven lids are screwed down. The eighth is open and lined with new foam. Somebody has cut a shape into it: a person with a backpack. The straps have their own little grooves, so that nothing will press. On its lid a label like the seven others, only newer: `COLLECTION 15 JUNE 0900`. He packed other people's furniture for two years, and he looks at it the way one looks at good work: double foam, the corners cut back, no strap where it could press. "That's good packing. Somebody's really careful with that." It is praise, and he means it. Then he reads the shape. "...That's my bag." (The same label, stamped over, is what one sees last in *Number 8*: `COLLECTION MOVED: SUN 21 JUNE 0900`)
- **In the way:** The place of the can on the dock is empty; nobody has unloaded it. It stands at the far end of the trailer, behind the big door: two pulls of the chain, then under it, bent. **Believes:** in and out. At the far end, with his back to the door, one link of the chain: two white feet under the door. **Wit:** they are only feet; with his eyes on them he ducks past. Whoever looks away once more finds the sill empty and the figure at the hoist, its hand on the chain he has hauled. The first time the figure beside the chain comes it does not take hold. Somebody who carried the can away himself finds it where he left it
- **Side route:** the boiler room and the passage to the other side of the lift; in the straw of an open box a mannequin hand. "Hey, a spare." It goes into the backpack
- **Three players:** listens at the slats, then lifts · hauls it up in one go, and something behind the pallets uses the noise · measures himself against the foam for the count: `perfect fit!!`
- **Hides:** `hide_loading` (box, poor, 12 m) · `hide_dock_cage` (box, good, 6 m). Plus the open crate: a perfect place that nobody will ever use
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood:** Behind the drums, under new white paint, brown hands at the height of people who sit. Eight marks of tape on the floor in front. (those who waited there in 1996; old, painted over)
- **Item / step:** the diesel can (both hands). The mannequin hand (in the backpack; it will hold a starter). Front shutter 4: hauling with your back to a dark room. Counting 4: seven and one
- **Why:** "go out through the dock?" and "wait for morning?" The second is answered by a date, and nobody says it aloud (0.15)
- **Expect:** something comes out of the trailer. **Counter:** an ordinary fact does. Tomorrow at nine everybody who lives here is collected
- **Idle:** the straps tick in the draft. Whoever lets go of the chain: the door comes down again, slowly, on its own brake. Never pulled at all: the can stands there, he takes it and goes, and the trailer remains something he has heard tick. **NG+:** the shape holds a phone now. **Difficulty:** Lost: the can has a loose lid; run and it spills
- **Core:** gauge, chain, trailer, can. **Beside the way:** boiler room, the mannequin hand, D07 (+0:40)
- **Lines:** `c3_21_danny_01-05`+ · `c3_21_chat_01`+ · `c3_21_note_01-02`+ · `c3_21_cap_01-02`+ · `c3_21_ui_01`+ · `c3_21_ui_01_hint`+ · `c3_21_danny_06` · `c3_21_ui_02_hint` · `c3_21_cap_03`
- **Leaves behind:** the can in both hands; the big door up or down; a date for tomorrow, 9 AM
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0 | **Hunted:** 1 | **Tension:** 7

### c3.04_tape_hour_nine
- **Where:** `archive_door`, `tv_cart_archive`; flashback in `studio_audience`. Beside the way: `archive_lockers`, `archive_office`
- **Do:** Signal minigame for tracking, then clap, tap shoulders, ask for help
- **Objective:** "Who's clapping?"
- **Done:** T2 finished, or the archive passed by; then the cart waits further on
- **Enemy:** one mannequin among the shelves before the tape; none during. **Light:** Blackout → Flashback1996, hotter. **Sound:** Flashback, crowd a bit too loud
- **Mind:** people. Clapping. Somebody is *there*. After the dock he would walk toward anything that sounds like people
- **Beat by beat:** Between shelves of paper a television plays to nobody; the tracking is off, so one hears the crowd before one sees it. 4:06 AM, nine hours in. The studio empty, one lamp. Nell is swaying. A young night guard with a flashlight, too big a uniform, a whistle round his neck: "You all right, miss?" Her lips do not move: "I'm fine." "Okay." He stands there a moment longer. "...'Night, everybody." Whoever sat in the photo booth last evening has heard that sentence. Then daylight, full house. Every prompt works and nobody acts. "Excuse me, is she—" "Shh, honey. She's *working*." Her doll says something we can't hear; the crowd roars. One face in the front row turns and looks straight at you, still clapping
- **Side route:** leave it. The clapping goes on until the engine runs. Whoever only crosses the chapel on the way to the sound is still looking for the people: the scene ends at the engine, or once he has stayed in the chapel for 12 s. In the office behind lie the sign-in and audience sheets (notes 6, 7), and the letter nobody posted (note 10)
- **Three players:** reads the lists first · presses every prompt · claps for the charge, and in the chat the crowd is back for a moment
- **Hides:** `hide_archive_shelf` (cover, poor, 11 m) · `hide_archive` (locker, good, 16 m). Before the tape only
- **Item / step:** second fuse. Watching 4: every button works, nobody acts. A refusal counts for any prompt that is not Clap
- **Expect:** "I can save her." **Counter:** they'll press every prompt. That's the point, and we never say so
- **Idle:** the crowd fills your spot. Tracking never found: after 60 s the picture settles by itself, as if somebody had hit the set. No fuse: as in c3.03. **NG+:** two faces turn. **Difficulty:** tracking tolerance
- **Core:** tape 2, both halves **(any button but Clap counts)**. **Beside the way:** the office: the lists with `8. De`, the unsent letter (+0:50)
- **Lines:** `c3_04_danny_01-02` · `t2_ricky_01-02` · `t2_crowd_01-05` · `t2_crowd_06-07`+ · `t2_nell_01`+ · `c3_04_chat_01` · `note_06-07, 10` · `c3_04_ui_01`+ · `c3_04_ui_01_hint`+ · `c3_04_ui_tracking` · `note_06-07, 10_title` · `t2_cap_doll` · `t2_cap_roar` · `t2_label` · `t2_osd_01-02` · `t_prompt_ask` · `t_prompt_tap`
- **Leaves behind:** Gary, thirty years ago, seen by whoever wants to see him
- **CP:** no | **Min:** 2.5 | **Cut:** 0.3 | **Hunted:** 0 | **Tension:** 5

### c3.05_chapel
- **Where:** `chapel_door`, `chapel_center`. Beside the way: `chapel_candles`
- **Do:** choose `Sit a minute` / `Keep moving`; relight a candle
- **Objective:** none
- **Done:** choice made
- **Enemy:** none, ever. **Light:** candles, moonlight through the glass ceiling, the only warm light below ground. **Sound:** Chapel, almost nothing
- **Mind:** rest. "Please let this be nothing."
- **Beat by beat:** Without being told he has put the can down at the door. Five rows, an angel who covers her eyes. Sit, and a book lies on the pew: *please write who you are thinking of*. He turns the pages himself, as slowly as he likes, and can close it at any time. Deb's knees, Walt's thermos, `Let me win. Sorry. —N.`; the day after, `I asked her. She said she was fine. —G., nights`. The last page is one hand only, one line a year: *14 June 1997. Still standing.* And under it, from tonight: *14 June. Company tonight. :)* "It's not dry." Nobody is there, and nobody comes. There is room for one more line: `Dad.`, `Nell.`, or he leaves it empty. Once the lift has run, whoever comes back finds an answer under it: *Mine too.* / *Thank you.* / *You can sit as long as you want.* Then, or without the book, ten quiet seconds. "I don't really know how this works. ...Hi." Either way, when you turn to leave, a second candle is burning, a small *N* scratched into the wax. No comment, ever. A draft from the ring bends it and puts it out. `[E] Light it again` **(counts, `night_returns`)**: and in the walls, where the jingle has only ever had three notes, one hears a soft fourth. It is the only time in the night that it is complete. [Film] here: he raises the phone, then lowers it. "...No."
- **Side route:** the names under the donations box. **Three players:** reads to the end and writes · keeps moving (the book can still be read all night) · lowers the phone. **What he tells a friend:** "He had written in it. Tonight." **In no other scene:** the one who hunts him is only a person who was here before him, and it is the kindest room of the night
- **Hides:** none, and none needed
- **Item / step:** the can waits, and so does the engine. A return
- **Expect:** a trap. **Counter:** it's the only room that isn't one. He does not mock it. Whoever built it meant it, and somebody still uses it
- **Idle:** he sits down by himself. Panic falls. The candle that has gone out stays out, all night, and can still be lit from c4.01 on by whoever comes back. **NG+:** the *N* candle is already lit, and there's an unlit one beside it. **Difficulty:** none
- **Core:** sit, or go; the book is as long as he wants it. **Beside the way:** the names under the box, D08, the candle **(counts)** (+0:20)
- **Lines:** `c3_05_danny_01-03` · `c3_05_note_01-06` · `c3_05_choice_book`, `_quiet`, `_turn`, `_close`, `_dad`, `_nell`, `_empty` · `c3_05_ui_02` · `c3_05_choice_go` · `c3_05_choice_sit` · `c3_05_ui_01`+
- **Leaves behind:** can at the door; the *N* candle burning or out; four notes, once
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 1

### c3.06_someone_on_the_glass
- **Where:** `chapel_center` to `svc_e`, below `chapel_glass_above`, to `generator_door`. Beside the way: `boiler_door`
- **Do:** carry, walk in somebody else's rhythm, set down
- **Objective:** "Get to the generator"
- **Done:** player reaches `generator_door`
- **Enemy:** Peeky, on the glass over your head. He cannot reach you. **Light:** moonlight, his shadow. **Sound:** World muted, slow footsteps overhead, diesel moving in a can
- **Mind:** he wants to look up. He has just learned what looking does
- **Beat by beat:** Two large worn shoes on the glass, where Danny lay on his stomach this afternoon. Both hands are full: no torch, no phone, no run. The can knocks against his knee, and the feet stop when it does. He crouches and presses the smile to the glass. A hairline crack runs out from under his palm
- **What he learns:** At the corner the steps are no longer over him. They go ahead, straight to the shaft, and the cabin up there takes a weight. It cannot come down: there is no power, and Danny is on his way to change that. In c3.08 it is the first thing that moves
- **Side route:** the ring corridor, dark, both ways. Or set the can down and look with free hands: he crouches too
- **Three players:** walks when the steps walk · hurries and spills; the trail glistens later in the lamp · cannot film, and for once that is a relief
- **Hides:** `hide_gen_drums` (cover, poor, 12 m) · `hide_gen_grate` (under, good, 16 m). Both beyond the door
- **Item / step:** light 4: he cannot hold the thing that protects him. The glass floor from the other side
- **Expect:** they look up. Of course they look up. **Counter:** a glance is free. A stare walks him along with you to the generator
- **Idle:** he lies down on the glass, the way Danny did. Spilled: a third is gone, the engine still starts, and the trail is there on the way back. Whoever crosses with his eyes on the door hears a foot on the glass exactly over his head, then a knuckle. **NG+:** he waves first. **Difficulty:** dwell time. Slot 9. **Film spot:** N06, for whoever sets the can down
- **Core:** the carry under the glass. **Beside the way:** the dark ring, or looking up with free hands (+0:25)
- **Lines:** `c3_06_danny_01-02` · `c3_06_danny_03`+ · `c3_06_n06_01-10` · `c3_06_obj` · `c3_06_obj_hint` · `c3_06_danny_04` · `c3_06_cap_01`
- **Leaves behind:** a crack in the glass over the angel; perhaps a trail of diesel
- **CP:** no | **Min:** 1.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c3.07_generator
- **Where:** `generator_fuel`, `generator_valve`, `generator_main`, `starter_wedge`. Beside the way: `generator_panel`
- **Do:** pour, pump the air out of the line, Valve minigame, hold the starter 6 s
- **Objective:** "Start the generator: fuel, air out, pressure, starter"
- **Done:** engine catches
- **Enemy:** mannequins, drawn by noise. **Light:** Blackout. **Sound:** each step louder than the last
- **Mind:** he knows exactly what will happen and does it anyway, the way one takes the heavy end because somebody has to. Nobody is filming, and it takes him a while to notice that
- **The line:** an engine that has run dry has air in its fuel line, and nobody starts it before that is out. Walt's plate says so. The little hand pump sits on the far side of the block, between the filler and the valve. Each stroke knocks; what is out stays out, so it can be done in halves. He looks into a glass as wide as a thumb and sees bubbles, then fewer. When it runs clear it is a small dark mirror: if the first figure stands behind him by then, "...That's not a bubble." **In no other scene:** the work itself shows him what is at his back
- **Beat by beat:** Let go of the starter and only that step resets. Your back is to the room for six seconds at a time. Danny counts out loud and loses count. The panel shows A, B and C as three small lamps; if one is missing it says which. `your hands are shaking`, with `[E] Answer`
- **Side route:** wedge the starter with the mannequin hand, thumb down, and turn round. Players will be proud of that, and they should be
- **Three players:** clears the lanes first · holds and prays · props up the phone to film his own back, and sees what comes
- **Hides:** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m). The loud side, the good side
- **Caught:** scene 3 of `17-blood-and-death.md`, *the smile*
- **Blood:** The starter pulls the gauze loose: a red print on the lever. (Danny; fresh)
- **Item / step:** fuel in; the mannequin hand, first use. Circuits 5: the work needs his back turned. Hiding 4: between two tasks. An answer
- **Expect:** "They'll come when I hold it." **Counter:** they do. Learn to do it in halves
- **Idle:** fuel stays, pressure bleeds slowly. Pressure above red: a hiss, back to zero, and everything in the room knows where he stands. **The first one only teaches:** until he has once been caught out, one figure at a time wakes, each with a scrape, and the first to reach him stops behind him, lays a hand on the pipe beside his and does nothing for 6 s. After that they kill. It is remembered over a death. **NG+:** the starter needs two tries. **Difficulty:** starter hold 4 / 6 / 8 s. On Lost, after the first try, the valve stands a quarter lower than he left it, and a whir goes away along the pipes
- **Core:** fuel, air, pressure, starter, her question **(counts)**. **Beside the way:** nothing
- **Lines:** `c3_07_danny_01-03` · `c3_07_danny_04-06`+ · `c3_07_cap_01-03` · `th_engine_bleed`, `th_engine_air` · `c3_07_reply_01`+ · `c3_07_chat_01` · `c3_07_reply_chat_01`+ · `c3_07_obj` · `c3_07_sign` · `c3_07_ui_01_hint`+
- **Leaves behind:** the engine. A red print on the starter; the hand on it, thumb down, if it was used; bandage loose
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0 | **Hunted:** 2.5 | **Tension:** 8

### c3.08_lights_on
- **Where:** `generator_main`, `d_studio_gen`, `studio_center`. Beside the way: `generator_door`
- **Do:** look, walk
- **Objective:** "Go back up"
- **Done:** player enters `studio_1996`
- **Enemy:** none moves in the light. **Light:** Generator: work lamps, half the fittings, warm and uneven. **Sound:** two bars of MallDay, triumphant, then it stops
- **Mind:** triumph
- **Beat by beat:** Light. "Ha! Listen to that! Are you hearing this?" He means his one viewer. Then you see who is. Twelve of them, a meter away, mid-reach, hands at shoulder height, palms out. "...Okay. So you guys were *here*." One lies on his face in the doorway, one arm under him: No. 3, a menswear figure in a doorman's coat, bottle-green. You have to step over him
- **In the way:** The work lamps take the current one after the other, the far one first. Each shows a place where one of them stood, and nobody stands there; the last one hangs over him. Then he wants to go and is held: a hand has hooked itself into the strap of his bag (not after having been obeyed or defied in the version `obey`). **Does:** pulls. **Wit:** it does not pull, he does; one step back towards it and he is free. Hint after 5 s of pulling, free by itself after 20 s. Out in the hall the lift starts to move and rings. In the door to the studio two of them stand side by side (not for somebody who got the version `obey-`). It is light and nobody can move, so he lifts them out of the way himself (hold, 1.1 s). Each time he lets go of one the engine coughs, and a breath later the light is gone for a moment. **Believes:** two and I am out. **What happens:** whoever looks at the next one has the first back in its place. **Wit:** keep the eyes on the one he has put away until the light has coughed; after the second he can simply go. Twice each, then they have had enough. The north door of the hall stands open all the time. Hint after 34 s at the door
- **Side route:** `[E] Stand him up` **(counts, `night_returns`)**: four seconds, both hands, in a room full of people who might move. "There you go, man." He straightens the cap for him, too. Still possible later, for as long as the engine runs. From then on No. 3 stands at some door in every place, back to the wall, and has never once been seen to move. **Three players:** walks round each · runs for the door · a selfie
- **Hides:** `hide_gen_block` (cover, poor, 5 m) · `hide_gen_grate` (under, good, 7 m). Nobody moves in the light
- **Item / step:** the engine: cameras, lift, shutter motor, escalators. A return
- **Expect:** "It's over." **Counter:** light only shows how close it was
- **Idle:** they stay put. Danny doesn't: after 20 s, "Excuse me. Sorry. Just gonna squeeze past" **NG+:** one is holding the fuel can. **Difficulty:** none. Slot 10. **Film spot:** N07
- **Core:** light, the twelve, the way out over No. 3. **Beside the way:** standing him up **(counts)**, D09 (+0:15)
- **Lines:** `c3_08_danny_01-03` · `c3_08_danny_04`+ · `c3_08_n07_01-10` · `c3_08_obj` · `c3_08_obj_hint` · `c3_08_ui_01`+ · `c3_08_danny_05` · `c3_08_cap_01-02` · `c3_08_ui_02_hint` · `c3_08_danny_06` · `c3_08_ui_03` · `c3_08_ui_03_hint`
- **Leaves behind:** cameras, lift, shutter motor and escalators have current; No. 3 on his face or on his feet
- **CP:** no | **Min:** 1.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 6

### c3.09_nells_window
- **Where:** `studio_window`, `studio_plinth_7` (`pose_studio`). Beside the way: `studio_dressing`
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 20 s survived
- **Enemy:** Peeky, inspecting. **Light:** stage lights behind him, so he's mostly outline. **Sound:** jingle as breath cover, applause from nowhere
- **Mind:** shame, breath held. He is good at this, and that is the worst part
- **Beat by beat:** The studio is lit now. Steps in the ring, soft, unhurried: he is coming in to count his plinths. The seventh is empty. The only place that isn't the floor is plinth 7. Danny counts what he counts, under his breath, and steps up. He leans in. A porcelain hand gently tilts your chin off-center, and you must **not** recenter the camera for 10 s. For a moment the cuff of the glove rides up: under it a seam, and no skin. He steps back, claps once and leaves. Long after the steps have gone Danny is still holding the pose: "He's gone. You can move now. ...Danny. Move."
- **Side route:** the wardrobe or the rail first: allowed. From inside one sees him count, stop at the empty plinth, and wait. He has all night
- **Three players:** steps up in time · hides, then has to come out · holds the pose they learned by day in the window
- **Hides:** `hide_studio_flat` (cover, poor, 10 m) · `hide_studio` (rail, good, 11 m). Possible, and it only makes him wait
- **Caught:** scene 5 of `17-blood-and-death.md`, *the stand*
- **Item / step:** standing still 4: under pressure. From now on empty plinths are hiding places (0.3)
- **Expect:** "Don't touch the mouse." **Counter:** he moves it for you, and the reflex to fix it kills
- **Idle:** idling fogs the glass. Breath still matters. **Who moves:** the first and the second time a white hand puts him back, by the shoulder, by the chin, not even annoyed, and the twenty seconds go on. The third time it does not let go. **NG+:** he fixes your hair instead. **Difficulty:** 0.8. The same for every player, no habit version
- **Core:** twenty seconds on plinth 7. **Beside the way:** hiding first, note 8 in the dressing room (+0:45)
- **Lines:** `c3_09_danny_01-02` · `note_08` · `c3_09_obj` · `note_08_title`
- **Leaves behind:** a clean pair of prints on plinth 7; he knows now what Danny can do
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.2 | **Hunted:** 2.5 | **Tension:** 9

### c3.10_tape_the_line
- **Where:** `studio_control` VCR; flashback in `studio_audience`. Beside the way: `costume_center`
- **Do:** play T6, `[E] Clap` is still there, then `[E] Wave`
- **Objective:** "Play the last tape"
- **Done:** T6 finished
- **Enemy:** none. **Light:** Flashback1996, one spot. **Sound:** T2's roar again, now with clean audio
- **Mind:** "Stop that tape."
- **Beat by beat:** Same moment, clean sound. The doll, in Nell's voice: **"Sammy? I don't feel good."** The crowd roars with laughter, because it came out of a doll. A girl at the back, coat on, half a contest sticker still on her sleeve: "Hey. I think she's sick." "Shh, hon." She leaves. Nell raises her hand, to the shoulder, palm out. Ricky: "Look at that, she's waving! Wave back, folks!" **The prompt changes from Clap to `[E] Wave`.** The girl, already far off: "She's not—" Peeky keeps dancing, lens fogged. Nell's daffodil drops. Applause. We don't see her fall. Danny, back in the dark, says nothing at all for thirty seconds. After it his list is shorter: *front door. home.*
- **Side route:** on the studio floor, at the foot of the seventh plinth, lies a dry daffodil. `[E] Pick it up`; `[E] Lay it down` at her window, `studio_window`, six steps away **(counts, `night_returns`)**. No line, no sound. It can still be laid down in c5.05
- **Three players:** presses nothing · waves · puts the phone down
- **Hides:** `hide_control` (cover, poor, 2 m) · `hide_risers` (under, good, 17 m). Not needed
- **Item / step:** third fuse. Watching 4 again: the same pictures, understood. A refusal: 12 s without pressing
- **Expect:** they've been trained to clap. **Counter:** the prompt stays up. We never comment on whether they pressed it. The raised hands of c1.11, c2.05 and c3.08 have changed their meaning, and nobody says that either
- **Idle:** the scene runs on without him, and that is the point. **Pressing nothing for the 12 s counts (`night_refusals`).** Whoever walks past the desk without touching it: the tape starts behind his back, and it is her voice. Without a fuse the desk hums and its tube tries three times; after half a minute the tape starts. Whoever ran upstairs from the one who counts still has it before him: the task stays until he comes down again. **NG+:** Danny: "Don't clap." **Difficulty:** none. Not filmable
- **Core:** tape 6 and the silence **(pressing nothing counts)**. **Beside the way:** the daffodil **(counts)**, the costume store (+0:20)
- **Lines:** `c3_10_ngp_danny` · `t6_ricky_01-02` · `t6_ricky_03`+ · `t6_crowd_01-02` · `t6_crowd_03`+ · `t6_doll_01` · `c3_10_obj` · `c3_10_obj_hint` · `c3_10_ui_01-02`+ · `t6_cap_applause` · `t6_cap_laugh` · `t6_label` · `t6_osd_01` · `t6_ui_01`+
- **Leaves behind:** what a raised hand means. `daffodil` in his pocket or on the floor. The list: *front door. home.*
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 6

### c3.11_going_up
- **Where:** `lift_b_door` to `lift_g_door`. Beside the way: `stairs_b_door`
- **Do:** press a button, ride
- **Objective:** "Get to the exit"
- **Done:** the doors open on the ground floor, or he has taken the stairs
- **Enemy:** none. **Light:** Generator. **Sound:** elevator version of the jingle
- **Mind:** "Button. Door. Home."
- **Beat by beat:** Forty seconds of elevator music with a man who has nothing funny to say. On the panel P, G, 1 and a blank button, the most worn of all. The floor display counts one extra passenger: `LOAD: 2`. `you are very quiet`, with `[E] Answer`. The doors open on an empty, lit floor, and they are the right ones
- **Side route:** the stairs. The blank button: "What's this one go to?" Up above the ceiling, early (c4.25's first look; the seat of the chair is warm)
- **Three players:** stands with his back to the wall · jumps to see the number move · asks who weighs that much
- **Hides:** `hide_gen_drums` (cover, poor, 10 m) · `hide_gen_grate` (under, good, 12 m), before the doors close
- **Item / step:** the known way: the lift joins it. An answer
- **Expect:** "Someone gets on." **Counter:** nobody does
- **Idle:** he presses G himself after 15 s. **NG+:** `LOAD: 3`. **Difficulty:** none
- **Core:** forty seconds, her question **(counts)**. **Beside the way:** the blank button (+1:30), the stairs
- **Lines:** `c3_11_danny_02`+ · `c3_11_reply_01`+ · `c3_11_chat_01` · `c3_11_reply_chat_01`+ · `c3_11_ngp_load` · `c3_11_obj` · `c3_11_ui_01_hint`+ · `c3_11_ui_load` · `c3_11_ui_plate`
- **Leaves behind:** the service level behind him; `LOAD: 2` and nobody there
- **CP:** yes | **Min:** 0.5 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 3

**Chapter 3 total: 31 min**

---

## 5. Chapter 4: "Don't Look"

New idea: **screens and reflections count.** The first half asks "Who is up there?", the second "How does he get in and out?" Both questions are the player's own.

**The chapter in one breath.** The button works, and somebody lets the shutter down again. He goes up to complain. From then on everything familiar turns: his own shop, his own room with a price tag, his own picture, help that looks straight at him. In the middle it goes quiet, because he stops running from the one who lives here and walks into his house instead. After that the fear has a face, and it is worse, because one can feel sorry for it.

### c4.01_night_lock
*The id stays for the saves. There is no lock in it any more.*
- **Where:** `shutter_panel` at the front doors, then `info_desk`. Beside the way: `shutter_shaft`
- **Do:** hold UP, look up, read a note
- **Objective:** "Raise the shutter: hold UP"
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
- **Idle:** default. After three tries he lets go by himself: "Somebody's up there." **NG+:** it goes down before he has let go. **Difficulty:** Viewer marks VoltHouse
- **Core:** UP, DOWN, UP, DOWN, the note, voicemail 4 **(counts if he hears it out)**. **Beside the way:** the handle against the brake, a dive (+0:20)
- **Lines:** `c3_11_danny_01` · `c4_01_danny_07` · `c4_01_danny_08-12`+ · `mom_vm4_mom_01-05` · `c4_01_chat_01` · `c4_01_note_02`+ · `c4_01_cap_01`+ · `c4_01_ui_04-05`+ · `c4_01_ui_04_hint`+ · `mom_vm4_ui_01`
- **Leaves behind:** the shutter down, the lamp DOWN: SECURITY; the question who
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c4.02_tv_wall
- **Where:** `esc_bottom` in passing, then `volt_door`, `volt_center`, `volt_tvwall`. Beside the way: `svc_g_east`, `corridor_g_w`
- **Do:** duck under a moving grille, switch off three sections of screens with remotes, step over vacuums, find one picture
- **Objective:** "See who's up there"
- **Done:** the picture SECURITY · MONITOR 1 seen for 1 s
- **Enemy:** Peeky **on the TVs only**; one real figure among the display dummies; robot vacuums. **Light:** Generator plus TV glow. **Sound:** twelve channels of nothing
- **Mind:** he wants to see who that is. A little angry, which is new. And he is on his own ground: he used to sell cameras in front of walls like this one
- **Beat by beat:** Four figures stand on the stopped escalator, facing down, like commuters. The shop's grille finishes the movement it began at closing time, and a robot vacuum under the edge keeps sending it up again. Inside, one screen shows VoltHouse. Danny, from behind, slightly too high, **right now**. The camera's dead. Turn around: nobody. He raises an arm, and on that screen the arm goes up half a second late. Staring at Peeky on a TV still feeds him, so you choose which screens to turn off. He finds the switches without looking: under the lower edge, on the left, where they are on every demo set, so that customers do not find them. Then the whir comes out of a TV speaker, turned away from you. Three vacuums leave their chargers, one after another, and cross the aisle exactly where he wants to put his foot. Under a sole they are a fall: 1.2 s on the floor, a noise the whole street hears. When he finds SECURITY · MONITOR 1, an empty chair still turning, every TV shows him at once. Then they're off. On the last one to go dark the arm went up first. "...I hadn't done that yet."
- **Side route:** up the escalator between the commuters with the corner of the eye, or the west stairs; the shop's rear door
- **Three players:** switches screens off one by one · walks straight through and trips · holds the phone to the wall: endless Dannys
- **Hides:** `hide_volt_island` (cover, poor, 5 m) · `hide_volt_carton` (box, good, 7 m). The demo camera sees one of them
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** remotes. Watching 5: the film shows you. The boss's sign on a screen, and his second and third tool: screens and things on wheels
- **Expect:** "Who's filming that?" **Counter:** no one answers. The question just got worse
- **Idle:** the feed of Danny zooms in, slowly. A fall over a vacuum costs 1.2 s and is heard; it never ends the run by itself. **NG+:** the feed is one second ahead of you. **Difficulty:** screens change every 10 / 8 / 5 s; vacuums per 0.8. Slot 11. **Film spot:** N08
- **Core:** the grille, three sections off, one picture. **Beside the way:** the west stairs, one vacuum to ride on, D10 (+0:35)
- **Lines:** `c4_02_danny_01-07, 09` · `c4_02_danny_10`+ · `c4_02_chat_01-10` · `c4_02_note_01` · `c4_02_ui_03-04`+ · `c4_02_ui_03_hint`+
- **Leaves behind:** screens dark except one; four figures no longer on the escalator
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.1 | **Hunted:** 1 | **Tension:** 7

### c4.03_toy_alarm
- **Where:** `toys_back`, `toys_center`, `toys_door`, then `esc_bottom`. Beside the way: `svc_g_mid`
- **Do:** crouch, send the wind-up mouse ahead, cross
- **Objective:** "Go through Toy Kingdom"
- **Done:** player reaches `esc_bottom`, or the gallery by any other way
- **Enemy:** mannequins that hunt by sound; motion-alarm toys on the floor. **Light:** Generator; aisle lights on timers. **Sound:** toy laughter, clapping monkeys
- **Mind:** "The back way. Quietly."
- **Beat by beat:**
  1. The stock-room door. Whoever left the doll behind at midnight meets her here: she sits against the frame, turned toward the way he went. By now he has seen the last tape and knows whose voice that is. `[E] Take her`. "...Okay. Come here."
  2. At midnight these shelves were bare. They still are. The floor is covered: forty small things that clap when something moves, set out in rows, faces to the stock door. On the counter beside him the one that is no trap, a wind-up mouse with its key in its back
  3. From the street a whir, and the last one is wound up. The nearest to him runs down, looks up, claps once. Step on one toy and forty of them start clapping. That applause is a happy sound, and it's bringing them. "...They liked it."
  4. The mouse runs where he does not want to go, and everything looks after it. He picks it up again on the far side
  5. When he comes out, the escalator is empty. All four stand in the toy shop's window behind him, looking out. They went in for him as he came out
- **Side route:** the rear corridor, past it all; the light there has to be bought every forty seconds. The doll sits by its door, too
- **Three players:** walks the mouse's line · runs once, loudly · bows
- **Hides:** `hide_train_table` (under, poor, 3 m) · `hide_castle` (box, good, 8 m). In the castle lies tape 5
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** the wind-up mouse, first use. The boss's tool: toys. **Second chance for the doll** (`doll_in_bag`)
- **Expect:** "Just run." **Counter:** running works once, loudly
- **Idle:** the batteries run down, one row after another, and he can walk. A step on a toy: seven seconds of applause, and whoever stands still for them is not looked for. **NG+:** the doll warns you a second before each one. **Difficulty:** toy density. Slot 12
- **Core:** forty toys, the mouse. **Beside the way:** **the doll (counts)**, two seconds; the rear corridor (+0:20); tape 5 (c4.91)
- **Lines:** `c4_03_danny_01-03` · `c4_03_danny_04`+ · `c4_03_chat_01` · `c4_03_ui_01` · `c4_03_ui_01_hint`
- **Leaves behind:** mouse in his pocket; the four stand in the toy shop's window; `doll_in_bag` now or never
- **CP:** no | **Min:** 1.0 | **Cut:** 0.0 | **Hunted:** 0.5 | **Tension:** 7

### c4.04_security_office
- **Where:** `security_desk`, `security_monitors`, `security_locker`. Beside the way: `food_counter`
- **Do:** walk in, read, scrub recordings
- **Objective:** "Talk to whoever is in there"
- **Done:** two recordings watched
- **Enemy:** none, and one door, so nothing hunts here. **Light:** Generator, monitor blue. **Sound:** tape hiss; up the dead hoist shaft, far down, a jingle, much too slow
- **Mind:** ready to shout at somebody
- **Beat by beat:** The door stands ajar. "Hello? Sir? ...The chair's warm." It turns a last few degrees and stops. Overhead, steps, unhurried, going away. On the DOWN button lies a flake of old nail varnish. The desk is thirty-two years of one man: a kettle, a yogurt with a note on it, reading glasses, a logbook, *Fish fed. Not by me.* The roster on the wall: `MASCOT: position eliminated 1997`. So who hugged him this afternoon? Tonight's recordings: no Danny. An empty hallway, and a flashlight floating through it at chest height. Then a sane explanation is born, and it is a relief: "There's a guy. There's a guy *living* here." On the shelf LOST & FOUND lie any tapes T1 to T6 you missed, and between an umbrella and one glove sits the stuffed rabbit from the fountain, if he put it into the box in the afternoon. Somebody has set it upright
- **Side route:** Under the telephone a card: AFTER HOURS THIS RINGS AT GARY'S. It can be rung, but it cannot ring anybody: on the last bill beside it, outgoing calls end on 13 June, and only the night forwarding runs on until the end of the month. The yogurt: `[E] Eat the yogurt`. "Sorry, Gary." Two bites; the note on it says it is his (`yogurt`; in *The Red Light* he asks). The hoist shaft behind the food court, down to the costume store and tape 7 (`c4.90`)
- **Three players:** stands so as to see the door · sits down in the warm chair · films the wall of screens
- **Hides:** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m). Not needed
- **Item / step:** a real rest with the light on. Who is where, on nine screens
- **Expect:** a clue that explains things. **Counter:** two clues that un-explain them, and one explanation that will do for forty minutes
- **Idle:** the monitors settle on the hallway outside the door. The recordings run by themselves after 40 s. **NG+:** the flashlight waves. **Difficulty:** none. **Film spot:** N09
- **Core:** the warm chair, the roster, two recordings. **Beside the way:** yogurt, telephone, bill, logbook, D11 (+1:00); tape 7 (c4.90)
- **Lines:** `c4_04_danny_02-07` · `c4_04_danny_08-10`+ · `c4_04_chat_01-10` · `c4_04_note_01-03`+ · `note_09` · `c4_04_ui_02-03` · `c4_04_ui_04-05`+ · `c4_04_ui_05_hint`+ · `note_09_title`
- **Leaves behind:** `yogurt`; an explanation that will do for forty minutes
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 3

### c4.05_four_feeds
- **Where:** `console_fuse`, `section_switches`, then `security_monitors`. Beside the way: `security_locker`
- **Do:** follow somebody from monitor to monitor without staring, pull a fuse, watch four feeds on two monitors, choose two of four sections, learn a way by heart
- **Objective:** "See where he goes", then "Take away their DOWN button"
- **Done:** console fuse out, two sections chosen, and the hand seen
- **Enemy:** mannequins on camera freeze when watched; two monitors, four feeds. **Light:** Generator; then two sections of four. **Sound:** relay clicks, one wind-down
- **Mind:** control, at last. Screens!
- **Beat by beat, first half (no fuse needed yet):** Eight monitors, and somewhere on them walks the one who closes the doors. The player believes he has him now: for once he is the one who watches. What he sees is not what he expected: that one makes a bed in a children's room, smooths it, and goes to the next. "There. ...He's making a bed." **He feels a lens that rests on him.** A glance costs nothing; after some seconds he slows down and turns his head to the camera; whoever looks away then keeps the picture, whoever goes on staring sees him come up and turn the camera to the wall, gently, and has lost that monitor (this is how camera 20 got its entry in Gary's list). He walks on into the long aisle, on the next monitor, towards the lens, and in at a door. Then the grey monitor, dead since 2019, comes on: a camera nobody has on a list hangs over a teenager's bed. He makes that bed too, tucks it in, opens the closet, goes in, shuts it behind him. Nobody comes out. "He went in the closet. ...He's still in the closet." A minute later a hand comes into the picture two floors below. Nobody explains it; in c4.21 he stands before that closet and can know that it goes down ("He went in there. And then he was downstairs.")
- **Three players, first half:** stares, loses the first camera, and learns to glance · finds him, looks away, finds him again, and knows the closet · pulls the fuse at once: the first half is over, and the closet stays a closet
- **In no other scene:** he is watched and is not dangerous; the player is the camera that does not move
- **Beat by beat, second half:** He pulls the fuse of the console. Now nobody can press DOWN; UP hangs on circuit A, so A has to stay on. Then the way back: four switches, WEST, EAST, UPPER, BELOW, and the console carries two. SECTIONS: STARTING 40%. **What is on he can see, and it can see him:** lamps against the figures, camera lights for the one who also looks through screens. Four feeds: Bellamy's Home, calm and lit. The East Wing, grey since 2019, only its clock runs. Level P, in Gary's list just as dead, and yet there is a picture: one lamp, one car, washed. And the mannequin store, empty. All sixty are gone. "Forty percent. Come on. Nobody move. I'm asking nicely." You're winning. On camera 2 the lens whirs, not at you. A white hand reaches in at `panel_bellamys` and calmly flips the breaker. "Whose hand is that?" "No. No, don't touch that. Don't touch that!" It pats the panel. "...He patted it."
- **Side route:** leave everything dark and go by ear
- **Three players:** learns Bellamy's Home from above, lamp by lamp · switches two on and goes · sits down in front of monitor 1 and waves: on it the chair is empty, and turns when he turns
- **Hides:** `hide_locker_sec` (locker, poor, 5 m) · `hide_wc_f` (stall, good, 27 m). Not needed
- **Blood:** On the monitor: before the white hand pats the panel, it wipes Danny's print off the switch. (Danny; wiped while he watches)
- **Item / step:** a fuse used against its purpose: taking it out is the use. Circuits 6: undone, by a hand (second undoing). The nail has a chip. Whoever wedged the starter with the mannequin hand knows that hand
- **Expect:** rage if it were random. **Counter:** they watched it happen, so they're scared, not cheated. It is the first thing he does tonight that is against Danny, and it looks like tidying up
- **Idle:** nobody looks: he goes on making beds, a lens clicks at the monitor he is on; a door further after six of them. The feeds show the clearest route on their own. No sections chosen: the console starts WEST and UPPER by itself, the two that Gary used to need. Fuse left in: nothing stops him, but in c4.08 it is needed, and he says so on the stairs: "No fuse, no DOWN. Go ahead, press it." **NG+:** he looks up into every camera before he goes to work; the hand checks a watch. **Difficulty:** how long he bears a look (4.2 / 3.4 / 2.6 s, then 2.6 / 2.1 / 1.7 s of warning); one / two / three blockers on the route. On Lost one of the two chosen sections goes dark while he is in c4.06; its switch hangs at the arcade
- **Core:** the fuse, two of four sections, the hand. **Beside the way:** looking at all four feeds in peace (+0:40)
- **Lines:** `c4_05_danny_01-04` · `c4_05_danny_05-11`+ · `c4_05_ui_04-08`+ · `c4_05_ui_08_hint`+ · `c4_05_cap_01`+
- **Leaves behind:** `saw_closet`, if he saw it; console fuse in his pocket: no DOWN any more; two sections lit; A off, by a hand with a chipped nail
- **CP:** no | **Min:** 2.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 6

### c4.06_walk_it_from_memory
- **Where:** `security` door, `gallery_w`, `cinema_foyer` with `cinema_popcorn`, `cinema`, `cinema_rear`. Beside the way: `svc_f_east`, `svc_f_mid`
- **Do:** palm on the wall, count steps, walk in the bright pictures, stand in the dark ones
- **Objective:** "Get back to Bellamy's"
- **Done:** player has left the hall by the rear door, or gone round by the rear corridor
- **Enemy:** sixty who only turn their heads, unless he moves in the dark. Peeky is on this floor, unseen: curtain rings, once. **Light:** Blackout on the gallery; in the cinema only the film. **Sound:** World muted; the projector; a melody in an empty foyer
- **Mind:** "Left at the rail, then the wall. You just saw it."
- **Beat by beat:** UPPER takes a while to start; the gallery is black. Danny: "Wall. Movies. Beds. Stairs. You know this. You just saw it." `it is so dark now .. keep a hand on the wall`, with `[E] Answer`. The short way down is full of them: both stopped escalators, the top of the west stairs, two before the lift; they stand as people stand who are on their way up, and there is no gap between them. Whoever goes up to them is reminded of the way he saw on the monitor. They are gone when he is down in the store. The cinema is running. It was not running before, and it is **full**: sixty backs of heads, in the seats where nothing happened. On the screen runs the reel he threaded himself (c2.09), long past its advertisement. What comes there nobody ever cut away: the studio audience of 1996, being shown when to clap. No sound; their hands come together and one hears the projector. Rows of faces look down from the screen at sixty heads that look up, and he walks between the two. Between two takes the picture goes dark, and in the dark all heads turn. Then they look at the film again. The one marked HOLD stands at the rear door and holds it open. **The light of the machine lies across the way to that door.** Whoever crosses it upright is on the picture, a man with a bag before sixty people, and a film with somebody standing in it is not shown: it stops. Sixty heads turn, in the light this time. The door falls shut, HOLD is behind it with his back against it, and in the last row a seat folds down. Three ways, none of them locked: sit down until the film has forgotten him (it goes on with him in it; in the next dark HOLD sits down beside him, and then nobody is at the door); put his shoulder to the door, and the rows rise behind him; or go out and come back on his knees, under the light. The carpet rolls are stacked beside it, by size
- **Side route:** the rear corridor from the arcade: light on a button, a mannequin that stands wherever the light went out
- **Three players:** goes with the film, and sits with it · runs, and row by row they stand up · films the screen: two audiences in one picture, and nobody on a stage
- **Hides:** `hide_row_mid` (row, poor, 9 m) · `hide_row_back` (row, good, 1 m). With neighbors
- **Caught:** scene 7 of `17-blood-and-death.md`, *the front row*
- **Item / step:** light 5: the dark parts of a film. The known way 5: from memory. An answer. Third chase of five, and the only one in which nobody runs
- **Expect:** "I know this route." **Counter:** they do, and it feels great, until the last corner
- **Idle:** he stands: nothing in here minds somebody who stands. The film grows darker by itself, reel by reel, and the pictures in which one can walk come less often. **NG+:** one seat is free, and folded down. **Difficulty:** length of the dark pictures. Slot 13, its HIDE+ version plays in c4.21
- **Core:** wall, foyer, full cinema, rear door, her question **(counts)**. **Beside the way:** the rear corridor (+0:20)
- **Lines:** `c4_06_danny_02-03` · `c4_06_danny_04-05`+ · `c4_06_reply_01`+ · `c4_06_chat_01` · `c4_06_reply_chat_01`+ · `c4_06_ui_01` · `c4_06_ui_02_hint`-`04`+ · `c4_06_cap_01-03`+
- **Leaves behind:** sixty heads that have looked at him; carpet rolls stacked by size
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 2 | **Tension:** 7

### c4.21_good_night
- **Where:** `home_floor` and `home_beds`: `home_entry`, `home_dining`, `home_14`, `home_landing`, down to `bellamys`. Beside the way: `home_stock_center`, `home_room_20`
- **Do:** walk through made-up rooms, switch lamps, make a bed that looks slept in, hide and watch
- **Objective:** "Get back to Bellamy's"; after he has been tucked in "Give him somebody to tuck in", then "Light the lamp, and be somewhere else"
- **Done:** player is on the store stairs, or in the store by any other way
- **Enemy:** Peeky as shoes, hands, a shadow on walls without ceilings; figures wherever it is dark. **Light:** twenty rooms, each with one warm lamp, open to the black above. **Sound:** carpet swallows steps, the kitchen floor gives him away; a lamp switch; three notes
- **Mind:** "I know this. I saw it all from above." On the monitor it looked warm
- **Beat by beat:** Bedtime begins with room 14, and that is where the way out lies. He has put the lamp out there and sits down on the top step, with his back to the wall and his face to the landing: a parent who waits until it is quiet. He catches nobody. Whoever walks up to him is brought back to bed, once, and tucked in, and when he can see again that one is already back at the stairs; the second time he is not that patient. (That holds wherever he first finds him up, on the stairs or on his round: nobody dies here without having been tucked in before.) Before he goes he shuts the closet, as one does for a child. He only gets up for one thing: a lamp. **He is not a guard, he is a parent: he sits until somebody lies in that bed.** "He just wants somebody in that bed." Any lamp makes him get up. If he finds the bed empty he pats the blanket, puts out the lamp and is back on his step before one has thought about it; twice, then he does his round all the same. What one needs for the bed sits at the desk and has it round its shoulders. "Sorry. That one's mine." It lets him have it, and as soon as he looks elsewhere it sits with its face to the bed. The bag under the blanket, the lamp, and then into the closet with the slats, or under that very bed, or anywhere else: he comes in, tucks in the sleeping bag, hums three notes for it, puts out the lamp and goes, and the stairs are free for good. "...Good night, me." Whoever does not want to wait for that lights the lamp and races him: out through the closet, past the empty step, before he is back. So the lamp of room 14 has to be lit, and then one has to be out of his way while he comes to put it out: he comes through the corridor, and the closet goes the other way. He has sat in the dark: for the first two breaths he sees the lamp and nothing beside it. **Then** he is putting the house to bed. He goes from room to room as a parent would, children first, straightens a pillow and clicks the lamp off. Every lamp he switches off makes a dark room, and what sits in the dark can move. Six at the dining table. In room 14 stands Danny's own desk, ninety-nine dollars, the lamp with the same click, a closet with slats that never quite shuts. TEEN ROOM, COMPLETE, says the sign. It is his room as it was before he came back to it: the bed made, the wall bare, and not one box. One sits at the desk with Danny's sleeping bag round its shoulders. The player may switch a lamp on again: that stops the figures, and it means that somebody is still up, so he comes to see. Under a bed: the mattress dips. He tucks in the empty bed above you, then his hand comes down, finds your sleeve and puts it back under
- **Side route:** the closet of room 14. Its back is a real staff door; the decorators needed a wall there and built a closet front over it. Ten steps down to the landing, out of sight, and Mom's voice about exactly this. Danny says "Not the closet." The player may overrule him; inside, one hanger turns once and hangs still. Or the long way through the stock room
- **Three players, at the stairs:** does as he is told by the bed: bag, blanket, lamp, slats, and watches himself being put to bed · lights the lamp and runs through the closet · lights a lamp at the other end of the house and walks round him
- **What he tells a friend:** "I hid in the closet and watched him tuck me in."
- **Three players, in the house:** follows two lamps behind him · turns every lamp on and leads him in circles · films the one at the desk; when the phone sinks the chair is turned
- **Hides:** `hide_bed_14` (under, poor, 2 m) · `hide_closet_14` (locker, good, 2 m); and twelve more. **The kind they used most tonight is occupied**, visible from four meters: a figure in Danny's own posture. It does nothing. It was there first
- **Caught:** scene 6 of `17-blood-and-death.md`, *the ankles*
- **Item / step:** hiding 5. The longest search of the night and the gentlest: nobody runs, nobody is angry
- **Expect:** the closet kills. **Counter:** the closet is the way out. He was five when he stopped looking into it
- **Idle:** he finishes the house and goes; the last lamp out is the one over the stairs. In a hiding place idling is correct. Whoever goes straight through: the lamp of the room he has just left goes out behind him, at most four times, and nobody is at the switch. **NG+:** room 14 has a second bed. **Difficulty:** lamps per minute; Lost: he turns back once. Slot 13 HIDE+
- **Core:** from the bedroom floor to the store stairs. **Beside the way:** the closet of room 14, the stock room (+0:40)
- **Lines:** `c4_21_danny_01-08`+ · `c4_21_cap_01-04`+ · `c4_21_ui_01_hint`+ · `c4_21_ui_02-06`+ · `c4_21_ui_04_hint`-`05_hint`+
- **Leaves behind:** a house put to bed; his sleeping bag has been worn
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 3 | **Tension:** 8

### c4.07_help_arrives
- **Where:** `panel_bellamys`, then `bellamys_window_r` (`pose_bell_r`). Beside the way: `bellamys_counter`
- **Do:** throw one switch, pose, hold breath
- **Objective:** "Restore circuit A," then `DON'T MOVE.`
- **Done:** officers leave (20 s)
- **Enemy:** Peeky, directly behind you, a hand on your shoulder. **Light:** Generator with circuit A, window spots, sweeping flashlights. **Sound:** Stalked → radio chatter
- **Mind:** hope. So much of it
- **Beat by beat:** 
  1. The hand only used the switch; one push and A is back, and with it the window spots. Outside, the loose chain is pushed along the handles, out of the way; then the shutter goes up, from outside, with the alarm company's key. Voices!
  2. And Danny stands in the window between the figures, where the wires are, when a hand settles on his shoulder. Two flashlights. One crosses your face
  3. "Huh. Creepy window." "Lady's called six times. Says her son's in here." "How old's her son?" "Twenty-nine. He's got a show." "...Then it's part of the show." "Come on, it's dead in here. Put the shutter down, would ya?" "And put the chain back. It's not our mall."
  4. Steel comes down. Then ten seconds in which nobody speaks: **one hears the chain, link by link**, and a padlock
- **Side route:** call out, or step down before they have left **(counts, `night_refusals`)**. "Help! I'm right—" It is allowed, it is heard as a noise in an old building, and the hand is faster, and very careful. A beam swings over, stays on four still figures for a moment, and moves on. Then scene 2
- **Three players:** holds still · shouts · holds the phone up, and an officer waves at the light: "They got little cameras in 'em."
- **Hides:** `hide_rack_1` (rack, poor, 3 m) · `hide_bell_cupboard` (locker, good, 7 m). The second is the counter's tall cupboard beside the panel. They would not find him there either
- **Caught:** scene 2 of `17-blood-and-death.md`, *the tape measure*
- **Item / step:** standing still 5: help looks at a mannequin. Calling for help 5. Circuits 7. The dial is back at 0
- **Expect:** chat screams YELL. **Counter:** the rescue looks right at you and sees a mannequin. The whole game has taught him one thing about people who look: hold still for them
- **Idle:** idling is the correct play, and it's awful. **Trembling, a nudge, no breath left:** the hand on his shoulder puts him right, once, twice, as one straightens a tie, and the officers go on talking. The third time is scene 2, then black and one breath, without a thumbnail (0.3). **NG+:** one officer looks a second longer. **Difficulty:** 0.8
- **Core:** one switch, one pose, the chain. **Beside the way:** **calling out (counts)**, which ends in a reload
- **Lines:** `c4_07_danny_01-03` · `c4_07_detective_01-08` · `c4_07_detective_09-12`+ · `c4_07_ui_01-02` · `c4_07_ui_01_hint`
- **Leaves behind:** A on; shutter down, dial 0; the chain is on, from outside; he has been looked at by the police
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.4 | **Hunted:** 1 | **Tension:** 9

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
- **Why:** "but the chain?" He heard it, as the player did. First the steel has to go up; he puts the thought off here, and in c5.07 it is waiting for him
- **Item / step:** front shutter 6: undone (third and fourth undoing: the motor, and the handle taken out of his hands). From now on there is only the crank. An answer
- **Expect:** streamers say "GG" and reach for the outro. **Counter:** their own hand on the mouse gives it away
- **Idle:** credits loop, and the names start to be chat usernames. After 90 s the picture tips by itself. **NG+:** the credits list your endings. **Difficulty:** none. The only fake-out in the game; 90 s at most and Esc always works
- **Core:** the shutter, the false morning, credits, her question **(counts)**. **Beside the way:** the closet door in the false home (+0:20)
- **Lines:** `c4_08_danny_01-03` · `c4_08_danny_04`+ · `c4_08_reply_01`+ · `c4_08_mom_01` · `c4_08_chat_01` · `c4_08_reply_chat_01`+ · `c4_08_ui_01-09, 11`
- **Leaves behind:** the motor is dead for good, coiled and tied with yellow thread; the handle back on its hook
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.9 | **Hunted:** 0 | **Tension:** 4

### c4.22_eight_plates
- **Where:** `volt_center`, the floor in front of the dead wall
- **Do:** lie there, listen
- **Objective:** none; then, on the phone, in his own words: *how does he get out?*
- **Done:** the chair at the other end has been drawn back, or he has left the shop
- **Enemy:** none. **Light:** Blackout, one standby lamp. **Sound:** the walkie-talkie: bubbles, porcelain, a chair. Nothing else in the building
- **Mind:** empty. "Was that all?"
- **Beat by beat:** He stays on the floor for a while. "What was the plan? I carried couches for a year to buy that camera. Nobody was ever gonna..." The camera has been dead for three hours. "Numbers guy's still up. Doesn't he have work tomorrow?" He worries about the one person who is sitting up over him, and does not know who it is. The walkie-talkie lies beside him, still on. In the other room somebody lays a table. Plates are set down, one after another. The player counts, because by now they count everything. Eight. A chair is pulled out. Somebody waits. Danny crosses out his list. *light. phone. front door. home.* are all done or useless. He writes one line under it
- **Side route:** say "Hello?" into it. The chair stops
- **Three players:** turns it down · answers · does not film; there is nothing to show
- **Hides:** `hide_volt_island` (cover, poor, 3 m) · `hide_volt_carton` (box, good, 7 m). Not needed
- **Item / step:** walkie-talkie, second use, and its rule: bubbles alone, he is out; humming, he is at home. Counting 5
- **Expect:** the voice on the radio speaks to him. **Counter:** it lays a place for him
- **Idle:** idling is the scene. Leave the shop at once and the plates are laid while he walks, on the thing in his bag; the eighth is set down as he reaches the site door. **NG+:** nine plates. One is put back. **Difficulty:** none
- **Core:** eight plates. **Beside the way:** "Hello?" (+0:10)
- **Lines:** `c4_22_danny_01-04`+ · `c4_22_cap_01-02`+ · `c4_22_ui_01`+
- **Leaves behind:** a list with one line on it: *how does he get out?*
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 2

### c4.23_he_lives_here
- **Where:** the site door `ew_site`, then `ew_street` and `ew_court` with `ew_table`, `ew_portrait` with `ew_portraits`, `ew_salon` with `ew_mirror`, `salon_book`, `salon_lamp`. Beside the way: `pets_center`, `travel_center`
- **Do:** look at somebody's home, take a key, become furniture
- **Objective:** "Find out how he gets in and out"
- **Done:** car key taken and the wing left by the east stairs. Whoever leaves without the key gets it from the hook at the stairs, tag to the front. Whoever gets into the garage through the boiler room has not been here yet: the east stairs are then his way in
- **Enemy:** he comes home. Under a sheet he passes; whoever stands in the open is taken. **Light:** Generator behind paper, one salon lamp, night through the wing's own skylight. **Sound:** bubbles, a needle through thick cloth, three notes
- **Mind:** "If he gets in and out, so can I." Fear has turned into curiosity and something like pity
- **Beat by beat:** Through the plain site door everybody has walked past all day. Sheets over benches, but the floor is swept and the plants are watered. One old fish, fed today. By the dry fountain a table for eight; seven are seated already; at the eighth plate a packet of peanut butter crackers. In the portrait studio the family photographs: the same seven, same order, same smile, a print for every year, 1996 to 2025. The next frame hangs empty. In the salon a lamp, a mending basket, an appointment book: seven names every Friday, and an eighth line, `De`, copied like that every week since 1996. Tonight it is crossed out. Beside it: `Danny`. Then the site door. Sheet over the head. Seen only through cloth: he sits down in the salon chair, threads a needle, and mends the smile, with a small dry sound. The fur has come open at the waist. Under it runs a seam, all the way round, the kind that lets a figure be taken apart for transport. He sews over it. He tries the smile. He goes. After a while, far off, the lift bell. When the player stands up, the chair at the eighth plate is a hand's width further out
- **Side route:** travel agency (all posters say *one way*), kennel, the key bar's window. The fourth photo of the strip is stuck to his mirror
- **Three players:** turns the walkie-talkie off first, it squeals near its twin · looks at everything and is caught standing, two steps from a sheet; he has time · films the portraits; under a sheet the phone would glow
- **Hides:** `hide_salon_dryer` (sheet, poor, 6 m) · `hide_salon_back` (curtain, good, 7 m). Or any dust sheet: become furniture
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood:** In the mending basket an old collar of the costume. The inside is dark and stiff. (whoever wore it first; old, brown)
- **Item / step:** repair kit; car key, tag SAYER. Standing still 6: the seven at the table do it better. Counting 6: in the hairdresser's second mirror one sees the back of Danny's jacket. There is a chalk tick on it
- **Expect:** the monster's lair: bones, dark, a trap. **Counter:** it is the best-kept room in the building
- **Idle:** the bubbles. Whoever does not go under a sheet: he hangs up his keys, turns round, and for as long as it takes to understand it they look at each other; two steps to the nearest sheet are enough. Whoever does not leave: he comes a second time and only mops. **NG+:** the empty frame has a hook now, and a light. **Difficulty:** how long he stays
- **Core:** court, table, portraits, salon, the sheet, the key. **Beside the way:** travel agency, kennel, key bar (+0:50)
- **Lines:** `c4_23_danny_01-04`+ · `c4_23_note_01`+ · `c4_23_ui_01-02`+ · `c4_23_ui_01_hint`+
- **Leaves behind:** repair kit, car key, crackers in the bag; a tick of chalk on his back; the chair at the eighth plate further out
- **CP:** yes. The evening is kept in five parts: a death or a stop goes on in the part he was in | **Min:** 4.5 | **Cut:** 0.0 | **Hunted:** 1 | **Tension:** 7

### c4.24_level_p
- **Where:** the east stairs `park_stairs`, `car_park` and `park_lobby`: `park_wagon`, `park_ramp`, `park_vending`, the lift's second door `lift_b_e_door`. Beside the way: `park_booth`, `boiler_center`
- **Do:** stand still, walk, use a key
- **Objective:** "He has a car. Find it."
- **Done:** ramp seen, and the lift reached
- **Enemy:** Peeky; he comes to sit in his car, as every night. **Light:** one movement lamp per bay, on Generator: it comes on over whoever moves and forgets whoever stands. **Sound:** relays, his own shoes, springs, a belt
- **Mind:** "He's got a car. Cars need a road."
- **Beat by beat:** Down the east stairs. A black hall; one lamp comes on above him, and goes out behind him. One wagon, washed, waxed, on flat tires, on the dashboard a ticket: 14 JUN 1996. It faces the ramp, and the ramp is a wall of grey block, painted over years ago. The pay machine still runs: LOST TICKET. AMOUNT DUE $87,656.00. Eight dollars a day. He has a car, and he never left. Then at the far end a bay lights up. Then the next. Under the wagon, or behind a pillar: the springs give, the driver's belt clicks. The other belt is fastened too, over a blouse and shorts, folded, and a pair of sandals. He sits. Then he notices what the player touched, and lamps begin to walk in circles
- **Side route:** the attendant's booth: a stool, a radio, a view of all lamps at once. With the key: headlights, the boot
- **Three players:** stands still until his own lamp forgets him, then sends the mouse to light other bays, and has to leave it down here · runs, and the lamps draw a straight line to him · turns the headlights on for the picture: a shape between every pair of pillars
- **Hides:** `hide_under_car` (under, poor, 2 m) · `hide_boot` (deaf, good, 4 m). And every pillar: **stillness hides, light shows**
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Item / step:** light 6: your own lamp gives you away, the lesson of the toilets on the size of a field. Mouse, second use. In the lobby a vending machine: B4, crackers, a dollar and a quarter: Claire's coins, second use, or his bus money. He takes them for later
- **Why:** "take the car?" The ramp was walled up in 2019 (0.15)
- **Expect:** a car chase, or the car starts. **Counter:** it has not started for ten years, and he waxes it. The lift takes fourteen seconds to come. It comes from above the top floor; that is where it waits when nobody calls it. **And the first time he is in it.** One hears him hum before the doors open; he stands with his face to the wrong door, turns round, and walks out to his car. There is light in the passage, so the way to let him by leads back into the hall: ten seconds to be there, to stand still, and to have one's own lamp forget one. Then the lamps come on over him, one after another, and he goes by. He does not set out while somebody is still on his way through the passage (13 / 10 / 7 s at most), and the doors do not shut on him. The lift is free again only when he is ten metres from the player: nobody is sent back to it across his way. (Who stays in the hall for a minute and a half sees him come by the far door, as before)
- **Idle:** his lamp goes out, and he is safe. Without the packet from the machine he still has the one from the eighth plate; it has been in his bag since he took the key. **NG+:** the ticket is made out to today. **Difficulty:** lamp time 8 / 6 / 4 s
- **Core:** wagon, ramp, ticket, lamps, lift. **Beside the way:** the booth, headlights, the boot (+0:45)
- **Lines:** `c4_24_danny_01-03`+ · `c4_09_note_01` · `c4_24_note_01`+ · `c4_09_ui_02` · `c4_24_cap_01-03`+ · `c4_24_ui_01-03`+ · `c4_24_ui_01_hint`+
- **Leaves behind:** the mouse stays down here; crackers; the road that is a wall
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.0 | **Hunted:** 2 | **Tension:** 8

### c4.25_above
- **Where:** lift with the blank button, `cat_ring`, `cat_home`, his four chairs: `cat_chair_fountain`, `cat_chair_wc`, `cat_chair_camp`, `cat_chair_bell`. Beside the way: `cat_ladder_home`, `cat_ladder_exit`
- **Do:** press the blank button, walk, look down
- **Objective:** "See where he goes"
- **Done:** player reaches the roof hatch
- **Enemy:** none in reach. Nothing comes up while he is seen below. **Light:** light rising through every fitting. **Sound:** wind in a duct, his own steps on the steel, the ones he has heard all night from below
- **Mind:** "Fine. Where do *you* go?"
- **Beat by beat:** Steel walkways over the ceilings. All night there were steps up there, and dust. Here is why: along the way stand folding chairs. One over Bellamy's, one over the toilets, one over the player's own camp, one over the fountain where the first take was filmed. Beside each a paper cup of popcorn, full to the rim. He sat here and watched the whole show. Under the one over his camp lies his sleeping bag again, straightened. "That's my bed." Danny sits down on the last one, to see. The view is wonderful. That is the bad part. "...He's got a better angle than me."
- **Side route:** along the walkway over Home: twenty rooms like a doll's house, every bed made, and in each room one chair turned to the way the player took. Two folded ladders; each lets itself down with a pull
- **Three players:** looks in pieces · leans over the glass roof · films from above, the largest crowd of the night
- **Hides:** none, and that is what this place is about: every hiding place they trusted had a chair above it. Ways out at any moment: the lift, two ladders, the hatch
- **Item / step:** watching 6 and hiding 6 meet. All four rows of the night (light, phone, hiding, counting) can be seen from one chair
- **Expect:** he is behind you. **Counter:** he walks far below, small, setting a cone straight. Look too long and he stops, and lifts his head
- **Idle:** he mops round the fountain. After 90 s he has finished, puts the bucket away, and the lift bell rings below; there is still time. **NG+:** there is a second chair beside the last one. **Difficulty:** none
- **Core:** four chairs, the view. **Beside the way:** the walkway over Home, a look down the glass roof (+0:50)
- **Lines:** `c4_25_danny_01-03`+ · `c4_25_ui_01`+ · `c4_25_ui_01_hint`+
- **Leaves behind:** every steps-overhead of the night has a place
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 4

### c4.09_crackers
- **Where:** `roof_edge`, `roof_seat` on the roof
- **Do:** sit, eat, empty the backpack
- **Objective:** "Eat something"
- **Done:** crackers eaten and all bag items looked at
- **Enemy:** **none can spawn until c5.21.** **Light:** night sky with thin cloud, lit from below by a town that is somewhere else; a mast with one slow red lamp; the glass roof; the telephone beside him, and not his lamp. **Sound:** no music. Wind, a road far away, one bird that is too early
- **Mind:** empty. Good
- **Beat by beat:** 
  1. The hatch. Sky, gravel still dark from the shower earlier tonight. Nothing of his is up here; the dust on the ladder was untouched. Over the low wall the town's light, trees, the mast, and the back of the big sign: MERRYFIELD from behind, and nobody has ever read it from here. Danny on the ground with peanut butter crackers, the packet in his hand, and between two things out of the bag his eyes go over the wall by themselves. "Dinner." No jokes. **Which packet it is, the player has settled without knowing:** the one from the machine, paid for with a dollar and a quarter; or, if he bought none, the one that was laid out for him at the eighth plate. It looks the same and tastes the same, and nobody says anything about it. `what are you having for dinner`, with `[E] Answer`
  2. He empties the backpack, one thing after another, `[E]` each: the power bank, CHARGED THIS FOR YOU. The photo strip: "What was I looking at?" Gauze, and he puts that back without a look. The camera's pouch, unzipped, empty; he says nothing. The auto-follow rig, still in the shrink-wrap. He turns it over twice and puts it back
  3. **The one thing he chose himself** (`keepsake`). The cards: "Is this your card?", to nobody, and it is a coaster. The plush: he sets it down beside him, facing the road. The photo, 06/14: he looks at the other side first. It stays out
  4. The phone clock says 3:12. It's said 3:12 for a while. Then the home video starts, for everybody: "Okay, now close your eyes. No looking till I say—" "The camera too!" A father's palm comes over the lens. "It's closed, bud. I got you. Keep going." It stays black for as long as the trick takes, and one hears a boy of seven be very busy. The man on the gravel knows every sound of it
  5. For whoever just sits: `you can sit down . nobody minds`
- **Side route:** one round along the edge: the parking lot, the road, twelve meters down on every side. The outside ladder went in 2019; four bolts are left. Below, one lamp on a wet, empty lot
- **Three players:** sits · wants to climb down, looks, and does not · does not film
- **Hides:** none needed; the hatch lies in sight, shut
- **Item / step:** the longest real rest of the night. The objects say what he does not. An answer. The album takes 0614 now, if they've put it together (c4.92)
- **Expect:** they don't trust the quiet. **Counter:** three and a half real minutes of it. They need to be soft for what's next
- **Idle:** he eats slower. Somewhere in there, once: "He's not in it. He's not in any of them." The man who held the camera. Then: "...I'm not posting that." With no key pressed at all the bag empties itself, and the video starts. Whoever climbs down the wrong ladder: the exit corridor goes dark, the hatch is the only light, with the wind in it, and somebody tries the handle of the locked door from outside, then knocks. The goal points up again. **NG+:** the shrink-wrap has been opened. **Difficulty:** none
- **Core:** eat, empty the bag, the end of the magic show, her question **(counts)**. **Beside the way:** one round along the edge (+0:45)
- **Lines:** `c4_09_danny_01-02, 04-05` · `c4_09_danny_06-08`+ · `c4_09_reply_01`+ · `c4_92_danny_04` · `c4_92_danny_05`+ · `c4_92_crowd_05`+ · `c4_09_chat_01-02` · `c4_09_chat_03`+ · `c4_09_reply_chat_01`+ · `c4_09_ui_01, 03-04, 06-08` · `c4_09_ui_09_hint`+
- **Leaves behind:** the keepsake out of the bag; a palm over a lens, seen once; the rig still in shrink-wrap
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.1 | **Hunted:** 0 | **Tension:** 1

### c4.10_unique_viewers
- **Where:** `roof_seat`, then `roof_signal`, where the bar appears
- **Do:** Signal minigame with the phone, listen, scroll, answer, write
- **Objective:** "Get a signal"
- **Done:** voicemail 5 has ended, the numbers have been seen and the text is under way
- **Enemy:** none. **Light:** the phone screen, turning warm orange when she speaks; behind it a sky that is not quite black any more, and after the hour (the picture goes dark and comes back) it is grey at the edge and the town has gone out of the clouds. **Sound:** Mom, very low
- **Mind:** one bar. "Fine. How many were there?"
- **Beat by beat:**
  1. He walks along the edge with the phone in the air, held up in his own hand and turned until the bar comes. "One bar. Nobody breathe." A banner first, Zoe: `saturday still on? bringing the good light`. He does not open it
  2. Voicemail 5 starts with no voice at all: a room, a laptop, and coming out of the laptop, Danny's footsteps and a line he said a while ago. Five seconds of that. Then she speaks. "...In case you say something."
  3. The page he has refreshed since April opens by itself, wide, the pictures on the left and the numbers on the right. The player scrolls. Tonight: **Views: 11. Unique viewers: 1.** The video before it. `Unique viewers: 1`. The one before that. Back to spring, a dozen thumbnails of the same grown man with his mouth open, pointing at something, and beside every one of them the same line
  4. Under the videos the thread with `Mom`. What has come in with this bar: **the last questions of tonight that he never answered**, three at most, word for word as `user_4471829` asked them. Rest on one for a second: `[E] Answer`. He says it aloud, over the edge, to a road: "I'm talking. ...Hi. I'm talking now." The stream is still running, and she hears it. Below it `typing...` for three seconds, and no message. Whoever has answered everything finds nothing there: she had no question left
  5. A cursor blinks. **The text writes itself**, whatever keys are pressed, from what he did all night (`night_text`, read with the first letter: 09, section 2.2). A quiet night: `can you co`, taken back letter by letter, "...She hates driving at night.", then `im fine go to bed`. A night in which he answered her: `can you come get me`. A night in which he filmed: the same, and then a second one, `main doors. leave your headlights on`. The player only presses `[E] Send`
  6. `Sending...` It stands there. The bar goes. In its place a small Wi-Fi handset, something the phone has asked about since 2023: `Wi-Fi calling is on. Add an emergency address to make calls.` His list is one word long: *Mom.* He sits until the sky turns grey
- **Side route:** scroll further up: the whole thread with her, back to spring, `Dinner's at 7. You don't have to come out. I can leave it by the door`. "...I ate, by the way."
- **Three players:** reads the whole thread · scrolls straight down · wants to read it out and cannot
- **Hides:** none needed; one could go back down the hatch, and he doesn't yet
- **Item / step:** calling for help 6: it was she, the whole time. **Late answers (count, `night_answers`)**
- **Why:** "stay on the roof?" *Come:* she will be at the front doors, and she must not come in. *Fine:* then he had better be. *The headlights:* then there has to be a door, and a good one. The fear changes owner, and that is where the resolve comes from. Why he does not ring her: calls can come in, none can go out
- **Expect:** they'd filed the account under *threat*. **Counter:** their own suspicion turns into guilt. Nobody explains it
- **Idle:** no signal looked for: after 60 s the bar comes to him where he sits. Nobody writes: after 20 s it writes itself. Nobody sends: his thumb does, after 20 more. **NG+:** **Unique viewers: 2.** **Difficulty:** none. Not filmable
- **Core:** one bar, her voice, the numbers, up to three late answers **(count)**, one text. **Beside the way:** the thread back to spring (+1:00)
- **Lines:** `c2_01_reply_02`+ · `c2_07_reply_02`+ · `c3_07_reply_02`+ · `c4_06_reply_02`+ · `c4_10_danny_01-04` · `c4_10_danny_05`+ · `c4_10_mom_01-04` · `mom_vm5_mom_01-03` · `c4_10_zoe_01`+ · `c4_10_ui_01-10` · `c4_10_ui_01_hint` · `c4_10_ui_14-19`+ · `mom_vm5_ui_01-02`
- **Leaves behind:** `night_text`; `Sending...`; the count now has a name; Wi-Fi calling on
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 5

**Optional scenes of this chapter.** Beside the way.

### Tape 7, Peeky cam (`c4.90_tape_inside`)
- **Where:** `costume_store`, the eighth hanger. A jingle comes up the dead hoist shaft behind the food court from c4.04 on, much too slow. Before that the camera can be found and has no power. Then June 14, 1996, inside the head
- **Do:** go back down for it, `[Space] Dance`, or not
- **Objective:** "Keep them happy"
- **Done:** the tape has run out, or he has stopped for ten seconds **(counts, `night_returns`)**
- **Enemy:** none in the tape. On the way down and back what is on that way; Peeky is up in the house, one hears him on the walkie-talkie. **Light:** six old suits, a running red light; then two fogged eye holes. **Sound:** breath, muffled cheers
- **Mind:** "They love her."
- **Beat by beat:** "Fogged up again. Okay. Okay. Big smile." Good dancing gets louder cheers. "Listen to that, Nell. They love you." "Five more hours, okay? Then pancakes. I'm buying." **Stop for ten seconds and the cheers drop enough to hear the doll:** "Sammy? I don't feel good." "...Nell?" Most people dance the whole way through, and then it is only a tape of a very good evening
- **Hides:** `hide_archive` and the rest of the service level. **Expect:** a scare inside the suit. **Counter:** the player drowned her out himself, dancing
- **Idle:** standing still is what the scene is about. Left too early: go in again. **NG+:** skippable. **Difficulty:** none
- **Lines:** `t7_ricky_01` · `t7_crowd_01` · `t7_doll_01` · `t7_sam_01-05` · `t7_cap_cheer` · `t7_cap_stop` · `t7_label` · `t7_obj` · `t7_osd_01` · `t7_prompt_dance`
- **Leaves behind:** he has heard it, or he has danced
- **CP:** no | **Length:** 4:00 with the way, beside the way | **Hunted:** 0 | **Tension:** 5

### Tape 5, store demo (`c4.91_tape_little_echo`)
- **Where:** `toys_castle`, in passing in c4.03, or any time later. Then June 12, 1996, the same shop
- **Do:** `[E] Whisper`
- **Objective:** "Record her lines"
- **Done:** two messages recorded, room for one more
- **Enemy:** none; the castle is a good hiding place, and the tape stops if something comes near. **Light:** a shop in the afternoon. **Sound:** her own voice, from a toy
- **Mind:** "Oh. That's *her*."
- **Beat by beat:** Nell records "Hello! Good luck!" in one take. "First try! That's two. You've got room for one more." "I'll save it." "For what?" "I don't know. In case."
- **Hides:** the castle itself. **Expect:** a clue. **Counter:** it is a girl who keeps something for later
- **Idle:** the clerk whispers it for her. **NG+:** skippable. **Difficulty:** none
- **Lines:** `t5_crowd_01-03` · `t5_nell_01-03` · `t5_label` · `t5_obj` · `t5_osd_01` · `t5_prompt_whisper`
- **Leaves behind:** why there is a third message
- **CP:** no | **Length:** 1:30, beside the way | **Hunted:** 0 | **Tension:** 1

### The album "Normal" (`c4.92_normal_album`)
- **Where:** the phone, any time, code `0614`: the photo in his room (06/14), or his mother's fourteenth
- **Do:** four digits, scroll
- **Objective:** none
- **Done:** the last clip has ended in the middle of a trick
- **Enemy:** none; the world goes on around him. **Light:** the phone. **Sound:** a living room, long ago
- **Mind:** he knows these by heart
- **Beat by beat:** A wrong code: "...No. That's a different lock." Four videos. Danny at seven, a magic show. Dad is only a voice behind the camera: "Okay, bud. We're rolling." "Is this your card?" "Buddy, that's a coaster." "I messed up." "I got you, bud. Keep going." The last clip ends mid-trick; the end of it plays for everybody in c4.09. This is what "You still got me?" in c5.07 means
- **Hides:** none. **Expect:** something he is ashamed of. **Counter:** the only films of him that nobody has seen
- **Idle:** they play on. **NG+:** a fifth video, 0:00 long. **Difficulty:** none
- **Lines:** `c4_01_danny_03` · `c4_92_danny_01-03` · `c4_92_crowd_01-04` · `c4_92_ui_01-02`
- **Leaves behind:** a palm that has not come yet (c4.09)
- **CP:** no | **Length:** 2:00, beside the way | **Hunted:** 0 | **Tension:** 1

**Chapter 4 total: 42 min**, and what lies beside the way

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
- **Beat by beat:** 04:40. Nobody. The mall has been closed properly: grilles down as in the evening, each a hand above the floor so that he can lift it; chairs up; cones straight; every figure back in its window in yesterday's pose. At his camp the sleeping bag lies rolled and strapped, the bottle beside it, and next to them the wind-up mouse he left on Level P, wound. "He did my straps." The handle hangs on its hook. Next to the front doors, new, an empty plinth. "...It's nice in here." He takes the handle, and the phone buzzes in his pocket, once: `Delivered 4:41 AM`. An hour and a half
- **Side route:** every place they loved. All are tidy
- **Three players:** listens to the walkie-talkie: somebody has switched it off · goes straight through · says goodbye to the rooms; the count does not move
- **Hides:** `hide_info` (cover, poor, 8 m) · `hide_photo_booth` (booth, good, 24 m). Everywhere, and no reason to
- **Item / step:** handle, mouse. The known way 6: the same rooms, corrected
- **Expect:** an ambush in every window. **Counter:** perfect order. It is worse than the dark
- **Idle:** the mouse runs a small circle and stops. After 60 s without a step a chair is pushed in somewhere, half a finger's breadth. **NG+:** two sleeping bags are rolled. **Difficulty:** none
- **Core:** down through a tidy mall, the handle, the buzz. **Beside the way:** every place he loved (+1:30)
- **Lines:** `c5_21_danny_01-02`+ · `c4_10_ui_12` · `c5_21_ui_01`+ · `c5_21_ui_01_hint`+
- **Leaves behind:** handle in his hand; mouse in his pocket; the empty eighth plinth by the doors; `Delivered`
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 6

### c5.01_the_crank
- **Where:** `main_doors`, `shutter_shaft`
- **Do:** Crank minigame
- **Objective:** "Crank the shutter open"
- **Done:** dial at 42 (30%), chase starts
- **Enemy:** Peeky, permanent chase. **Light:** Generator → Blackout, cold emergency strips, a strip of blue morning under the steel. **Sound:** crank ratchet, silence → Chase
- **Mind:** he wants it done
- **Beat by beat:** Danny: "If I go out there, I'm not coming back in. ...So." The crank is loud. The first forty turns are slack. At 40 he stops and waits for the handle to come back, as it always has. **This time nothing turns back.** "...Don't turn around." 41. 42: a hand's width of blue at the floor. In the glass of the ticket window something mostly yellow. He lunges over Danny, long and soft and fast, and the big head strikes the steel with a hollow knock. The seam opens from the ear to the neck. For less than a second, in the blue strip: no man in there. A painted face, a mannequin's, with Sam's cheekbones and lowered eyes, looking down at him. Then a palm covers it. He needs three seconds to put himself in order. That is the head start
- **Side route:** wind down the nearest grille first, as a barrier; it costs him two seconds more
- **Three players:** counts the turns · winds like mad · counts aloud with the one viewer. If he has asked her to come, `typing...` comes and goes under the count and never becomes a message: she has it in one hand and looks for her keys with the other
- **Hides:** `hide_info` (cover, poor, 17 m) · `hide_photo_booth` (booth, good, 36 m). See c5.02
- **Caught:** scene 1 of `17-blood-and-death.md`, *the hug*
- **Blood:** The handle turns in a wet hand, and this time nobody wipes it. The seam tears, and nothing runs out: he is the only one here who cannot bleed. (Danny; fresh)
- **Item / step:** front shutter 7: the last time, first part. What he is (0.12)
- **Expect:** "Finish cranking!" **Counter:** they can't. They've seen the goal; now it's taken away
- **Idle:** he's in no hurry until you touch the crank. **NG+:** he's holding the other side of the crank. **Difficulty:** none. The same for every player. Reduced sensitive content: the face stays in shadow, the knock and the palm remain
- **Core:** forty-two turns. **Beside the way:** a grille wound down first (+0:20)
- **Lines:** `c5_01_danny_01-02` · `c5_01_danny_03-04`+ · `c5_01_chat_01` · `c5_01_cap_01-02`+ · `c5_01_ui_01` · `c5_01_ui_01_hint`
- **Leaves behind:** the dial at 42 and the handle on the shaft: both are still there in c5.07; a torn seam
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.1 | **Hunted:** 0.5 | **Tension:** 8

### c5.02_the_loop
- **Where:** `main_doors`, `esc_bottom`, `esc_top`, `gallery_e`, `gallery_s`, `food_center`, `stairs_f_door`, `stairs_g_door`, `atrium_glass`
- **Do:** run, wind down a grille, topple cones and trays, slide, hide once
- **Objective:** "RUN"
- **Done:** player steps onto the glass floor
- **Enemy:** Peeky, chasing, one hand at his head. Looking back speeds him up. Mannequins line the route, frozen, pointing the way. **Light:** Blackout, strips, strobe-free. **Sound:** Chase, with your own ragged breath
- **Mind:** no thoughts. The legs know the way; they drove it laughing
- **Beat by beat:** Up the stopped escalator, then the scooter loop backward: east gallery, south gallery, between the tables of the food court, and down the west stairs back into the street. Everything learned is used once, and each has its place on the lap: cones, still down if they knocked them over in c1.10; the coin tin down the west stairs; the mouse to the left while he runs to the right; a grille wound down one turn; the lamp of the upper toilets, which goes on behind him and shows how far; the corner of the eye for the playhouse across the opening. **The turn:** at the corner of the south gallery there are suddenly no steps behind him. A clap, from in front. He comes along the gallery Danny has to take, arms open and in no hurry. Between them a door stands open under a green sign with grey morning behind it, five centimetres of it, and then the chain: no way out. **The breath:** the only thing nobody does in a chase, step aside into the dark of the first aid room and let him go by. He walks to the exit as well, lays a hand on it and looks at the light. Behind his back is the way out, and after it he runs again. (Or back through the gallery, or past him: then it is the old chase.) Doors stand open. In the windows figures turn their arms. Two vacuums cross. He uses the "I'm here!" voice from *ahead* of you. Danny: "That's mine! Stop it! That's mine!"
- **Side route:** the rear corridors, both storeys: shorter, dark, light on a button
- **Three players:** never looks back · looks once · holds the phone backwards over the shoulder: that is looking
- **Hides:** `hide_locker_sec` (locker, poor, 9 m) · `hide_photo_booth` (booth, good, 66 m). The booth lies on the lap. **Hiding here means staying.** He straightens the curtain, like Gary. He sits down outside. He does not look in. He would wait for years
- **Caught:** scene 8 of `17-blood-and-death.md`, *the shears*
- **Item / step:** the known way 7; hiding 7: a decision. Coin tin, mouse, third use
- **Expect:** they look back. **Counter:** they've known better for two hours
- **Idle:** caught. Whoever takes a wrong turn: every way in this building leads back to the loop, and he comes from the other side. **NG+:** the route is mirrored for one stretch. **Difficulty:** his speed 90 / 100 / 108%. Slot 14. Catches as in 0.6
- **Core:** the lap. **Beside the way:** the rear corridors, the booth (+0:30)
- **Lines:** `c5_02_danny_01-03` · `c5_02_peeky_01` · `c5_02_ui_01` · `c5_02_ui_02-03`+
- **Leaves behind:** cones, coins, mouse used up; the mall dark behind him; hood, sticker, if he was caught
- **CP:** yes. Every pair of doors is a save: he goes on at the last one, with only the rest of the lap before him and nobody nearer than 9 m | **Min:** 3.0 | **Cut:** 0.0 | **Hunted:** 3 | **Tension:** 10

### c5.03_the_glass
- **Where:** `atrium_glass` to `chapel_center`
- **Do:** crawl the last two meters, fall
- **Objective:** none
- **Done:** landed
- **Enemy:** Peeky steps onto the glass with you. **Light:** first blue in the glass roof. **Sound:** one crack, held breath, then everything
- **Mind:** "No, no, no."
- **Beat by beat:** The crack from c3.06 spreads with every step. It holds a mannequin. It does not hold two people. Danny: "Don't. Please. Man, you're too heavy." He stops, one foot in the air, as if he had understood. Then he puts it down, because Danny has moved. "No no no no no—"
- **Side route:** none; the only place in the night with one way, and it goes down
- **Three players:** all the same, for once
- **Hides:** none. **Item / step:** the fall ends the chase; lift and stairs stay usable
- **Expect:** "I'm dead." **Counter:** we drop them somewhere safe
- **Idle:** the glass goes anyway. Whoever goes round the glass: he stands on it, waiting, and there is no light anywhere else. **NG+:** the glass holds for one extra step. **Difficulty:** none
- **Core:** two bodies on the glass. **Beside the way:** nothing
- **Lines:** `c5_03_danny_01-02`
- **Leaves behind:** a hole in the fountain hall; the phone cracked
- **CP:** no | **Min:** 1.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 9

### c5.04_quiet
- **Where:** `chapel_center`, `chapel_candles`, `d_chapel_n`
- **Do:** get up, breathe, carry the *N* candle, follow a draft
- **Objective:** "Find another way out"
- **Done:** `d_chapel_n` used. Glass and a fallen bench lie in front of it; he steps over them
- **Enemy:** none. **Light:** candles, glass dust in the first blue. **Sound:** Chapel, ears ringing
- **Mind:** emptied. And then, slowly, somebody else comes to mind
- **Beat by beat:** Three minutes after the loudest part of the game, the quietest. Phone cracked but alive. If he has asked her to come, the count is now **0**: she has put the phone on the passenger seat, and at ten to five her own front door falls shut. If he said he was fine, it stays at 1. Danny: "...Hey. You still there?" No reply. It feels like being left. While he looks up, the angel lowers her hands, slowly, as one does for somebody who has stopped crying. Her eyes under them are carved shut. It is all she does, and it is meant kindly. Fallen yellow fur has candle wax on it, old wax and new. When he reaches for the candle, or sits, the flame leans aside and stands up again, as if somebody had sat down beside it. Nobody can take it before. Then it leans the other way: air comes from the north door. "...Hi again." He takes the candle: "I'm just borrowing this. I'll bring it back."
- **Side route:** sit down. **Three players:** sits · goes at once · says "Hi again."
- **Hides:** none needed
- **Item / step:** a flame shows the way. No objective text names the door
- **Expect:** "Did she stop watching?" **Counter:** yes. Think about why
- **Idle:** he sits in the same spot as c3.05, and her hands stay down. After 60 s the draft bends the flame again. **NG+:** the second candle is lit. **Difficulty:** none
- **Core:** get up, the hands, the flame, the candle. **Beside the way:** sit again (+0:30)
- **Lines:** `c5_04_danny_01-05` · `c5_04_chat_01` · `c5_04_ui_01` · `c5_04_ui_02_hint`+
- **Leaves behind:** her hands lowered for good; the *N* candle in his hand; count 0 or 1
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.2 | **Hunted:** 0 | **Tension:** 2

### c5.05_eight_plinths
- **Where:** `studio_door`, `studio_plinth_1` to `studio_plinth_8`, `studio_window`. Beside the way: `studio_dressing`
- **Do:** walk between them, corner-of-eye, pose on plinth 8, hold breath, step down
- **Objective:** "Get across the studio"
- **Done:** inspection over, then `d_studio_gen` reached; or thirty seconds stayed (09, section 3.4)
- **Enemy:** mannequins 1 to 6 on their plinths; Peeky so close in front of 7 that it looks like his own. **Light:** stage lights that follow you. **Sound:** applause, warm and huge, from empty seats
- **Mind:** calm and frightened. He is so tired, and there is a place with his name on it
- **Beat by beat:**
  1. The candle goes down by the door. The tear in the big head is closed with a safety pin. Six on their plinths. The eighth has a tag: `8 / DANNY`. "...They spelled it right." It's the only place that isn't the floor
  2. **The inspection**, one last time. He leans in, the lens turns. Mid-pose the phone lights up in your hand, over the Wi-Fi: **Mom — [E] Answer**. Let it ring and he leans toward the light, and you live. Then: *Mom (1). No message.* "...Sorry, Mom." Decline or answer and you've moved; survivable only while he's looking at the phone: "Danny? Are you there? ...I can hear you breathing."
  3. **The red light goes out. He turns away. The door stands open with light behind it. Everything says go.** From here nothing has to be held: the pose stays by itself, the breath is free. Only a movement key or the stick, pushed on purpose, steps down
  4. **He has somebody:** after four seconds he gets down by himself, and nothing seems to be missing. He asked her to come: "I gotta go. My mom's picking me up." The first half with closed lips, the second aloud, a grown man, and no shame in it. At half past eight in the evening he told her that this would not happen. The doll and three returns: from the bag, small, "Hello! Good luck!", and he climbs down without a word. Four refusals or more: "Nope. I'm done."
  5. **Otherwise he is let stay, thirty seconds.** 8 s, lips closed: "...Can I—". 15 s, small, at the lower edge: `you can get down now danny`, and across it, bigger, `DON'T MOVE.` (In a night of clips she is driving; the phone rings instead, and rings out.) 24 s: one pair of hands clapping. 30 s: that stops too. The lights go out in rows, back to front. One scrape, very close: *Number 8*
- **Side route:** two learned things work. The fuse of the stage lights comes out by hand: dark for him, and for them. And the doll can speak from the far side of the room. The daffodil, if it is still in his pocket, can be laid down at `studio_window` on the way in **(counts, `night_returns`)**
- **Three players:** crosses between two waves of applause · dashes, and stands on the plinth anyway · knows how to pose by now
- **Hides:** `hide_studio_flat` (cover, poor, 6 m) · `hide_risers` (under, good, 13 m). He knows them all. The plinth is the hiding place
- **Caught:** scene 5 of `17-blood-and-death.md`, *the stand*
- **Item / step:** standing still 7; counting 7; watching 7: a full house; circuits 7: choosing the dark. A fuse, pulled out for the second time
- **Expect:** ANSWER IT. NO, DON'T. **Counter:** the right move is the one that feels worst. And after it: the danger is over, and whoever stands there now stands there because it is easier
- **Idle:** correct until the breath runs out. **Nobody ends here by accident:** the thirty seconds count in one go from the moment the light goes out, a reload starts them again, and they only count while eyes or breath are moved on purpose (`plinth_input`, 09). Whoever has left the room finds him standing beside the plinth. Whoever has refused nothing all night finds his legs slow: the first press does nothing for one second. **NG+:** the tag is blank, and there's a pen next to it. **Difficulty:** 0.8. **Film spot:** N10, before you step up; it no longer changes the text
- **Core:** crossing, inspection, her call, getting down. **Beside the way:** **staying: thirty seconds that end the night**; the daffodil **(counts)**, D12 (+0:15)
- **Lines:** `c5_05_danny_01-02` · `c5_05_danny_03-05`+ · `c5_05_mom_01` · `c5_05_doll_01`+ · `c5_05_chat_01-10` · `c5_05_ui_01-05` · `c5_05_ui_01_hint`
- **Leaves behind:** the candle by the studio door; `Mom (1)`; `plinth_seconds`
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.2 | **Hunted:** 1.5 | **Tension:** 9

### c5.06_his_hand
- **Where:** `studio_window`, in front of `studio_plinth_7`
- **Do:** choose without looking: `[E] Take his hand`, or keep walking
- **Objective:** none, ever
- **Done:** passed or taken
- **Enemy:** Peeky, still, his back to her, one hand held out behind him. **Light:** single spot. **Sound:** applause fades to one pair of hands, then stops
- **Mind:** "He's not looking at me."
- **Beat by beat:** On plinth 7 the figure of Nell, painted smile, left hand half raised. In front of her, for the first time, he does not look at us. He has been standing between her and the audience for thirty years and does not know what is behind him. The way to the lift is free. **`[E] Take his hand` is there for everybody.** Center him and it goes; look down and it is back. The fingers close round Danny's, careful of the bandage. *Without the doll, or with fewer than three returns:* they pull, toward the seats, toward the door, back. "I don't know where you want to go, man." After ten seconds the hand opens, finger by finger, and is held out behind him again. Nothing is lost, and nothing explains it. *With both:* from the bag, clearly, "Sammy? I don't feel good." The applause breaks off, and the hand knows which way it wants to go (09, section 3.5)
- **Side route:** walk past, eyes on the floor, eight steps. **Three players:** goes · hesitates · for once does not film
- **Hides:** none needed
- **Item / step:** the last return
- **Expect:** a trap. **Counter:** it's the truest thing in the game
- **Idle:** he waits. He's good at waiting. **NG+:** none; same every time. **Difficulty:** none
- **Core:** eight steps past him. **Beside the way:** his hand (+0:15)
- **Lines:** `c5_06_ui_01`
- **Leaves behind:** `hand_taken`
- **CP:** no | **Min:** 0.5 | **Cut:** 0.0 | **Hunted:** 0 | **Tension:** 7

### c5.07_the_door
- **Where:** `lift_b_door`, `lift_g_door`, `main_doors`, `shutter_shaft`
- **Do:** ride up, crank from 30% to 100% without turning around, push
- **Objective:** "Open the door"
- **Done:** ending resolves (09, section 3.0)
- **Enemy:** Peeky walks up behind you. He never arrives if you don't look. **Light:** blue dawn over an empty, wet lot: worn lines, puddles with the sky in them, trees, four windows of people who are asleep; a lamp outside. **Sound:** steps, half a beat late; the jingle on a music box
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
- **Core:** lift, ninety-eight turns, the chain, the look. **Beside the way:** yellow thread round the handle (+0:10)
- **Lines:** `c5_07_danny_01-03` · `c5_07_danny_05`+ · `c5_07_ui_01` · `c5_07_ui_01_hint` · `c5_07_ui_03`+
- **Leaves behind:** the shutter up, the chain on the outside, a red hand on the glass; the window of 09 is read
- **CP:** yes (the first; a turned handle is kept) | **Min:** 2.0 | **Cut:** 0.4 | **Hunted:** 0 | **Tension:** 6

**Chapter 5 total: 15 min**, then the ending, about 5

---

## 7. Endings

Five endings, their conditions, scenes and menu traces: `09-endings.md`, with `StreamingAssets/endings.json`. Only the officers stand here, because they use this file's footage.

### ep.01_no_footage
- **Where:** an evidence player on black: the picture as wide as the screen, one bar to scrub under it. Not the same place in every ending (09, section 3.7): *The Red Light* has it in the **middle**, between Gary and the closet, one minute, with no credits before it; *Viral*, *Number 8* and *Take His Hand* **after** the credits; *Morning* only as a **coda** of ten seconds, voices on black, no picture, no player
- **Do:** scrub the footage left and right, play, pause
- **Objective:** "Item 1: memory card"
- **Done:** last clip watched
- **Enemy:** none. **Light:** UI only. **Sound:** two officers, bored, then not
- **Beat by beat:** "Mall tapes are blank. All twelve. This is what we got." The card survived. Replays use Danny's and the camera's own paths from the player's c1.01 and c1.11, with everything he did in them: the third take, the dust, a small boy without his cap. "Says he was alone." "Mm-hm." "Then how tall is whoever's holding this?" Pause. A ruler of store shelves in the frame. "There's shelves. Count the shelves." "...Nine feet?" Here the ending's own exchange. "He's out of the shot." The footage keeps going. "...So why's it still moving?" Cut
- **The exchange, by ending:** *Red Light:* "Night guard says he saw sneakers. Under the curtain." "When?" "Nine." "...Nine last night?" *Viral:* "He's got forty million on this." "So who'd he hire?" *Number 8:* "His mom says he was alone." *Take His Hand:* "Found the card downstairs. All the dummies were sitting down.", the last clip is the studio, and the last line is "...Did it just sit down?" *Morning:* "Card stops at five-oh-eight." "Broken?" "No. That's a hand." "He's reaching up." "How tall is he?"
- **Expect:** they've been saying "who's filming" for two hours. **Counter:** we answer *how tall*, not *who*
- **Idle:** the player auto-advances. **NG+:** a second file: `Item 2`, the length of your run. **Difficulty:** none
- **Lines:** `ep_01_detective_01-11` · `ep_01_detective_12-17, 19-26`+ · `ep_01_ui_01-04`
- **CP:** yes, since 2 January: whoever quits behind the last picture goes on behind it (credits, then the officers, then the number of views), with the ending he has reached
- **Min:** 1.0 to 2.0, inside the five minutes of the ending | **Cut:** 0.5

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
| T7 | PEEKY CAM | `c4.90`, `costume_store`, the eighth hanger | Sam, inside the suit. Dance | No |

**"Required" never means a barrier.** A tape that was passed by stands on its cart one room further on, at a socket he needs or beside a way he takes, already playing: T1 in the studio, then beside the generator door; T2 in the archive, then in the ring, then by the lift. T6 lies on the control desk through which the way back up leads. Any missed T1 to T6 turns up in the security office (c4.04). Watched tapes can be replayed at any VCR. The number of tapes decides nothing (09).

**Scenes beside the way**, not counted in the core total; each has its card at the end of its chapter: **c1.07b_supper**, **c2.90_tape_number_eight**, **c2.91_tape_mascot_tryout**, **c2.95_occupied**, **c4.90_tape_inside**, **c4.91_tape_little_echo**, **c4.92_normal_album**.

### 9.2 Voicemails

1. **c2.03:** "Hi, it's Mom. It's your mother. I'm not mad, I just— I made the pot roast, so. I almost did a contest at that mall once, did I ever tell you that? Your grandma made pot roast. ...Anyway. It's in the oven."
2. **c2.03:** "Me again. I was thinking about your old closet. You used to be so scared of that closet. And I'd say, don't look at it, honey. It gets bored if you don't look. ...I don't know why I thought of that. Wear the warm jacket."
3. **c3.01:** "It's late, so you're probably busy. I set his place, too. I know. I just do it on the fourteenth. You don't have to say anything about it."
4. **c4.01:** "Okay, I called the police. The man was very nice. He said it sounds like it's part of the show. I said it's my *son's* show, and he said, well, there you go. ...You told me not to come. So I'm not coming. I'm just up."
5. **c4.10:** *(five seconds of her laptop: his footsteps, his voice)* "...I don't really know what I'm looking at. It's mostly dark. I keep it on, though. In case you say something."

She never says the username. Voicemail 2 comes back as ten steps in the dark (c4.21), 5 answers a question he asked in c2.01.

### 9.3 Notes

| # | Where | Text |
|---|---|---|
| 1 | `info_desk`, under the glass | **BREAKERS.** A: Bellamy's. B: Arcade. C: Cinema booth. In that order, she's picky. Battery does lights and sockets. Anything with a motor wants the big engine downstairs, and she wants all three switched in. Front one slips by hand these days. Use the motor. *—Walt, Maint.* (On the back a pencil drawing of eight plinths) |
| 2 | `toys_counter` | **LITTLE ECHO!** She says whatever you whisper! Holds 3 messages. *Not a monitoring device.* |
| 3 | `cinema_projector` | If the reel runs out, just let it. Nobody's ever in here past nine. |
| 4 | `storage_bench` | **STOCK COUNT:** 60. Recount: 60. Recount: 61. Recount: 60. I'm going home. |
| 5 | `studio_audience` | **THE LIVING WINDOW: OFFICIAL RULES.** 1. Don't move. 2. Smile. 3. If you need to stop, raise your hand. *(Rule 3 is crossed out. Next to it: "looks bad on camera.")* |
| 6 | `archive_office` | **CONTESTANTS.** Seven names, seven numbers. Line 8: `De` and a torn edge. *The handwriting matches the Post-it in c0.02* |
| 7 | `archive_center` | **STUDIO AUDIENCE, ROW A.** R. Kowalski. Deb (from Shoes!). Tina M. Big Walt. Marcy G. Coach Phil |
| 8 | `studio_dressing` | Performer says the lenses fog up after twenty minutes and he can't see out. Told him it's a smile, not a window. |
| 9 | `security_desk` | **STAFF 1997.** ...MASCOT: position eliminated... |
| 10 | `archive_lockers` | We regret the event of the 14th. Audience response made it difficult for staff to determine when the performance had ended. *—Merryfield Guest Relations* |

**Signs that carry the logic of the building:** contractor's note (`exit_glass`), bag over the fire alarm, HAND WINDING 140 TURNS (`shutter_panel`), LIGHTS ARE ON A SENSOR (`wc_w_basin`), DON'T FORCE IT (`play_door`), DIESEL'S ON THE DOCK (`generator_door`), the consignment note (`trailer_crate_8`), Gary's note to Dale (`info_desk`), his logbook and the phone bill (`security_desk`), the appointment book (`ew_mirror`), the parking ticket and the pay machine (`park_wagon`, `park_vending`). Texts: the note ids in the rows **Lines**.

**Two dates that nobody puts side by side** (00, point 15). `DANNY, MARCH '97 –`, his mother's hand, on a shoebox in his room (`c0_02_note_03`, minute 1 to 3; the same shoebox stands on the shelf behind him in *Supper* and in *The Red Light*). And `JUN 13 1996`, in the corner of tape 3, while a hand writes `De—` on line 8 and a woman outside calls for dinner (`c2.90`). Between them lie an hour and nine months. Nobody says a word about it: no line, no note, no comment in the chat, no page in the menu, no achievement. His age is said a few times and his year never. No third date may be added that does the sum for the player: no birthday, no year on the magic show, no "nine". Whoever finds it has found it alone. For the art team: the box is readable from his chair if one looks at the shelf, and it is never lit.

**How often his age is said:** by him to the boy (c1.01), by him in a hiding place (`bark_hide_01`), by an officer (c4.07), by him to his mother (*The Red Light*), on Zoe's sheet (*Number 8*). Not more. Nobody in the game calls him kid, boy or son, with one exception that belongs to Gary (09, section 3.1): in the evening he says "Sir. Come on.", and in the morning, with his hand held out, "Come on, son."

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
| 3 | `c3.01_light_is_looking`, `c3.02_sixty_one`, `c3.03_tape_opening_day`, `c3.21_the_dock`, `c3.05_chapel`, `c3.07_generator`, `c3.09_nells_window`, `c3.10_tape_the_line`, `c3.11_going_up` |
| 4 | `c4.01_night_lock`, `c4.02_tv_wall`, `c4.04_security_office`, `c4.06_walk_it_from_memory`, `c4.21_good_night`, `c4.07_help_arrives`, `c4.08_credits`, `c4.22_eight_plates`, `c4.23_he_lives_here`, `c4.24_level_p`, `c4.25_above`, `c4.09_crackers`, `c4.10_unique_viewers` |
| 5 | `c5.21_last_round`, `c5.01_the_crank`, `c5.02_the_loop`, `c5.04_quiet`, `c5.05_eight_plinths`, `c5.07_the_door` |

### 9.7 Time budget and tension

| Part | Core, min | Beside the way, min:s | What lies there | No control, min | Something can end the run, min |
|---|---|---|---|---|---|
| Chapter 0 | 5.5 | 1:40 | phone albums, lamp, closet | 0.6 | 0 |
| Chapter 1 | 25.5 | 12:15 | the two other bits, supper, room 14, toys | 4.6 | 0 |
| Chapter 2 | 34 | 11:05 | tapes 3 and 4, *Occupied*, rear corridors, fitting rooms | 0.9 | 4.5 |
| Chapter 3 | 31 | 7:20 | blank button, counting to the end, the archive office | 1.7 | 7.5 |
| Chapter 4 | 42 | 16:05 | tapes 5 and 7, the album, Gary's desk, back rooms of the East Wing | 2.0 | 10.5 |
| Chapter 5 | 15 | 3:30 | the tidy rooms, his hand | 1.3 | 5 |
| Ending and officers | 5 | 0:00 | | 1.3 | 0 |
| **Core first run** | **158** | **51:55** | | **12.4** | **27.5** |

Core is what everybody lives through who follows the goals. Beside the way is what one finds by looking; nobody takes all of it, somebody curious about half. Nothing an ending counts was taken out of the core way or lies further than a few steps from it, only `c4.90` has to be fetched. A walked first run (14, 5.1) comes to 186 minutes for a careful player, 117 for a reckless one, 191 for one who gets lost, 165 on average, against 158 planned.

**If playtests come in long,** cut in this order: the search in c3.02, one of the three sections in c4.02, the return into the salon in c4.23. **Short:** lengthen c2.09, c3.02 or c4.09, in that order; do not add fetch steps or undo repairs. **Never cut:** what an ending counts (09, 2.1), so also c4.03, where the doll waits a second time; the scares that need their preparation (c1.21, c2.22, c3.21, c4.21, c4.23, c4.25); the quiet after a peak (c2.23, c3.05, c4.04, c4.22, c4.09, c5.04); the ten seconds of chain in c4.07.

**Minute by minute.** One digit per minute, 0 to 9, `X` is 10. The line under it marks with `!` the minutes in which something that can end the run is near.

```
  0  5112221122 2221111334 4411111447 7665666334 4477777888 6688882776
                                                               !!!  !
 60  6688866777 7722277775 5511788886 9996666677 7733667778 8889999442
        !!  !    !      !        !!!  !!!        !!     !!  !!!!  !
120  7777788844 4111555568 8XXX922999 96633333
         ! !!              !!!!     ! !
```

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
| 10.5 | 18:30 | `c1.21_ready_or_not` | 2 | 2 |  |
| 12.5 | 19:00 | c1.03 to c1.06, two of four | 4.5 | 1 |  |
| 17 | 20:25 | `c1.07_dinners_ready` | 2 | 3 |  |
| 19 | 20:50 | `c1.08_closing_time` | 3 | 4 |  |
| 22 | 21:45 | `c1.09_mall_is_yours` | 3.5 | 1 |  |
| 25.5 | 22:40 | `c1.10_scooter_run` | 1.5 | 1 |  |
| 27 | 23:20 | `c1.11_whos_filming` | 2.5 | 4 |  |
| 29.5 | 23:41 | `c1.12_eighty_four_percent` | 1.5 | 7 |  |
| 31 | 23:42 | `c2.01_first_person` | 2 | 6 |  |
| 33 | 23:45 | `c2.21_get_your_bag` | 1.5 | 5 |  |
| 34.5 | 23:50 | `c2.02_exit_wont_open` | 2.5 | 6 |  |
| 37 | 23:55 | `c2.03_the_closet_voicemail` | 2 | 3 |  |
| 39 | 00:00 | `c2.04_good_luck_doll` | 3.5 | 4 |  |
| 42.5 | 00:07 | `c2.05_bellamys_three_wires` | 4.5 | 7 |  |
| 47 | 00:15 | `c2.06_under_the_lamp` | 2.5 | 8 |  |
| 49.5 | 00:19 | `c2.22_the_light_comes_on` | 2.5 | 6 |  |
| 52 | 00:24 | `c2.07_arcade_noise` | 4 | 8 | 2.5 |
| 56 | 00:29 | `c2.23_look_what_i_did` | 1 | 2 |  |
| 57 | 00:31 | `c2.08_corner_of_your_eye` | 1.5 | 7 | 0.5 |
| 58.5 | 00:35 | `c2.09_nothing_happens` | 4 | 6 |  |
| 62.5 | 00:44 | `c2.10_music_is_on` | 2.5 | 8 | 1.5 |
| 65 | 00:50 | `c3.01_light_is_looking` | 2.5 | 6 | 0.5 |
| 67.5 | 00:56 | `c3.02_sixty_one` | 4.5 | 7 | 1 |
| 72 | 01:04 | `c3.03_tape_opening_day` | 3.5 | 2 |  |
| 75.5 | 01:12 | `c3.21_the_dock` | 3.5 | 7 | 1 |
| 79 | 01:20 | `c3.04_tape_hour_nine` | 2.5 | 5 |  |
| 81.5 | 01:28 | `c3.05_chapel` | 2.5 | 1 |  |
| 84 | 01:33 | `c3.06_someone_on_the_glass` | 1 | 7 |  |
| 85 | 01:38 | `c3.07_generator` | 3.5 | 8 | 2.5 |
| 88.5 | 01:47 | `c3.08_lights_on` | 1.5 | 6 |  |
| 90 | 01:50 | `c3.09_nells_window` | 3 | 9 | 2.5 |
| 93 | 01:56 | `c3.10_tape_the_line` | 2.5 | 6 |  |
| 95.5 | 02:02 | `c3.11_going_up` | 0.5 | 3 |  |
| 96 | 02:04 | `c4.01_night_lock` | 2 | 6 |  |
| 98 | 02:08 | `c4.02_tv_wall` | 3 | 7 | 1 |
| 101 | 02:14 | `c4.03_toy_alarm` | 1 | 7 | 0.5 |
| 102 | 02:18 | `c4.04_security_office` | 2.5 | 3 |  |
| 104.5 | 02:24 | `c4.05_four_feeds` | 2 | 6 |  |
| 106.5 | 02:29 | `c4.06_walk_it_from_memory` | 2.5 | 7 | 2 |
| 109 | 02:33 | `c4.21_good_night` | 4.5 | 8 | 3 |
| 113.5 | 02:40 | `c4.07_help_arrives` | 3.5 | 9 | 1 |
| 117 | 02:50 | `c4.08_credits` | 2 | 4 |  |
| 119 | 02:53 | `c4.22_eight_plates` | 1.5 | 2 |  |
| 120.5 | 02:55 | `c4.23_he_lives_here` | 4.5 | 7 | 1 |
| 125 | 03:02 | `c4.24_level_p` | 3 | 8 | 2 |
| 128 | 03:07 | `c4.25_above` | 2.5 | 4 |  |
| 130.5 | 03:12 | `c4.09_crackers` | 3.5 | 1 |  |
| 134 | 03:12 | `c4.10_unique_viewers` | 4 | 5 |  |
| 138 | 04:40 | `c5.21_last_round` | 1.5 | 6 |  |
| 139.5 | 04:43 | `c5.01_the_crank` | 1.5 | 8 | 0.5 |
| 141 | 04:45 | `c5.02_the_loop` | 3 | 10 | 3 |
| 144 | 04:48 | `c5.03_the_glass` | 1 | 9 |  |
| 145 | 04:50 | `c5.04_quiet` | 2 | 2 |  |
| 147 | 04:56 | `c5.05_eight_plinths` | 3.5 | 9 | 1.5 |
| 150.5 | 05:01 | `c5.06_his_hand` | 0.5 | 7 |  |
| 151 | 05:04 | `c5.07_the_door` | 2 | 6 |  |
| 153 |  | ending and epilogue (09) | 5 | 3 |  |

**How to read it.** From c2.01 to c5.07 the night has 122 minutes; in 27.5 of them something can end the run, that is 23 percent. The others are psychological: nothing can happen, or something is there and may not touch him. Tension 7 and more without any danger: c1.12, c2.05, c2.06, c3.06, c5.03 and c5.06. Real rests stand in 0.19. The longest stretch without one is 17 minutes (c2.04 to c2.07), the second 14.5 (c4.05 to c4.08). From c4.25 to c4.10 nothing can happen for ten minutes.

### 9.8 Other modes

Two players, speedrun and streamer mode belong to `16-two-player-and-modes.md`. What this file has to give them:

- **Speedrun:** may leave out every `Cut` minute, c0.02, c0.03, the walk in c4.09 (not her question in it) and the officers. The tapes T1, T2 and T6 become their ten-second versions, voicemails play while he walks, and the open questions of c4.10 come in on the way. Splits at every checkpoint. **The order of work is free:** all ways are open from c2.01 on, so the fuse can be pulled before anybody presses DOWN, and the diesel can wait at the engine before the circuits are in. What cannot be skipped is Danny's own order at the end: roof, crank, lap, plinth, door.
- **Streamer mode:** real chat replaces the fake crowd, and `user_4471829` stays. While Peeky is on screen, messages with "look" or his name feed him, scaled per viewer, so that a channel with ten people works. Votes can never interrupt c3.05, c3.10, c4.22, c4.09 or c4.10.

### 9.10 Lines: what changes

Existing ids stay valid; this file edits nothing in `StreamingAssets/lines`. Danny's lines are recorded again with the voice of a man of 29 (00, point 15). All lines are in `StreamingAssets/lines`; a `+` in the rows **Lines** marks what was new in this version. Where a quote here and a line file differ, the line file is right. 27 lines keep their id and change their words (table below). Retired ids no longer appear in the beats.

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

**Same id, new words** (because he is 29; the full list with directions is with the owner of the line files)

| Id | Now |
|---|---|
| `c0_03_mom_03` | Okay! Take the warm jacket. |
| `c1_07_danny_04` | I'm a grown man, Mom. I'm not getting picked up. Don't come down here, okay? Promise me. |
| `c1_08_crowd_01` | Sir. Come on. |
| `c1_09_danny_03` | I have a bad back and no insurance. CANNONBALL! |
| `mom_vm2_mom_03` | ...I don't know why I thought of that. Wear the warm jacket. |
| `t4_crowd_01`, `t7_crowd_01` | "kid" becomes "pal" |
| `c4_07_detective_05` | How old's her son? |
| `ep_01_detective_02`, `_03`, `_25` | This his intro? / Says he was alone. / How tall is he? |
| `e1_mom_03` | You didn't take the warm one. |
| `e4_danny_01`, `e4_danny_16` | ...Nobody does two minutes. / Mom. I'm twenty-nine. |
| `bark_hide_01` | I'm twenty-nine years old. |
| coach_phil, six chat lines | "son", "kid" become "Danny" |

**Captions that decide something** (scrape, whir at him, whir away from him, lamps, steps with direction) are never optional.

### 9.11 What has to be built for this file

**Code.** Besides 0.9: early work accepted everywhere; the fall under a vacuum; seated figures that turn only their heads and only in dark frames; a hand that switches, on camera; occupied twin in room 14's neighborhood; voicemails as sound files over Wi-Fi; the icon for Wi-Fi calling; list on the phone as his own handwriting; the falling live count; a hand that puts him back in a pose (0.3); a retake at a door (c0.03); hide-and-seek with a child who names the mistake (c1.21).

**Sets and models:** all of 14, section 2; plinth beside the doors; shutter panel with dial; dead hoist with hand lamp; trailer with eight crates and cut foam; console with four section switches; the seven at the table; portraits 1996 to 2025; wagon; four folding chairs with paper cups; the head with an opening seam and the painted face under it; seam at the waist; yellow thread. Child figures, wherever a stock room or a window has them, are always fully dressed (05, section 8).

**Sounds:** hollow knock (hand on chest, head on steel); lens motor aimed and not aimed; relay and starter of a movement lamp; a tap closed by hand; paper folded; hand crank with slack, ratchet, run-back; slats up and down with one night gap; diesel in a can; reel dark frames; needle through thick cloth; bubbles, plates, chair on the walkie-talkie; three hummed notes; foil of a cracker pack; wind on a flat roof; seam tearing.
