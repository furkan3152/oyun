# 1 WATCHING: Beat Sheet

This is the implementation plan. Vision: `01-oyun-tasarimi.md`. Look, sound and craft rules: `03-signature-bible.md`. Technical contract: `docs/tech/architecture.md`. If this file and the vision disagree on a beat, this file wins.

Rooms, anchors, hide spots, plinths and doors are real ids from `tools/world/layout.py`. Light presets, music states and minigame kinds are the enums in `Core/Contracts.cs`. Ids marked **(new)** must be added first (§0.9). Quoted lines are final-intent English; they still need string ids.

Minutes are **design estimates** for a first run on Creator, including reading, getting briefly lost and a normal number of retries. No one has playtested them yet.

---

## 0. Global rules

### 0.1 How to read a beat

`Do` is the player's verbs. `Done` is the completion condition. `Idle` covers idling and straying. `CP` = save checkpoint (the save id is the beat id). `Min` = first-play minutes. `Cut` = minutes inside `Min` with no player control. "Default" points to 0.7, 0.8 or 0.10.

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
- **Visibility budget:** under 4 min of full-body Peeky before Ch. 5, and about 6 min of absence after each encounter. Each appearance changes one thing. Absences carry evidence only (warm costume smell, a cup you dropped set upright).

| Appearance | Beat | What changes |
|---|---|---|
| 1 | c1.02 | Daylight. Harmless |
| 2 | c2.06 | Distance |
| 3 | c2.08 | Behind glass, with a mannequin |
| 4 | c3.06 | Above you |
| 5 | c3.09 | Touching you |
| 6 | c4.02 | On the TVs |
| 7 | c4.06 | In your path, with mannequins |
| 8 | c4.07 | Behind you while help looks at you |
| 9 | c5.01 on | Speed |
| 10 | c5.05 | Stillness |

### 0.3 Pose and breath

- Hold [Pose] on a plinth, then hold [Hold breath]. Exhale only while the jingle covers it; otherwise you fog the glass and add one tell.
- Dead zone filters sensor jitter and stick drift (0.8). Three tells: his head tilts, the lens leans in, caught.
- Cap 20 s. Four uses, four different betrayals: c0.01, c3.09, c4.07, c5.05.
- [Breathe] (hold and release on rhythm) lowers panic. Always available outside a chase.

### 0.4 Numbers the player never sees

| Variable | Range | Notes |
|---|---|---|
| `panic` | 0–100, transient | Shake, vignette, breath noise. Lowered by [Breathe], light, quiet rooms |
| `sanity` | 0–100, starts 100 | Lasting. **No bar on screen.** Drives hallucinations and endings |
| `clips_night` | 0–10 | Completed phone film spots, Ch. 2–5. Drives *Viral* |
| `live_count` | shown on HUD | See 0.5 |
| `views` | shown | Score and flavor only. **Never** used for an ending gate |

Sanity ledger (all sources):

| Event | Change |
|---|---|
| Story: c2.06 / c3.10 / c4.08 | −5 / −10 / −10 |
| Night clip | −3 each for the first two, −5 each after |
| Killed by Peeky / mannequin, Ch. 2–4 | −2 (max −10 total) / −1 (max −5 total) |
| Peeky stared at for 3 s and survived | −1 (max −8 total) |
| Caught in Ch. 5 | −3 (max −6 total) |
| Voicemail heard to the end (5 of them) | +4 each |
| Full breathing set | +1 (max +5 per chapter, Ch. 2–5) |
| Reply in c4.10: `can you come get me` / `im fine go to bed` / none | +10 / −5 / −8 |

Low sanity costs show up sideways: Danny's jokes get shorter, he checks the count before he checks behind him, chat usernames start talking like 1996.

### 0.5 The stream, and the title number

- Danny streams live. The camera also saves to a memory card. He says both once, in c1.01.
- When the camera dies, the stream falls back to his phone on mall Wi-Fi: **900 → 1**. No cell service, so calls and texts fail. Voicemails arrive over Wi-Fi. 911 still connects. Unlocking the night lock in the security office (c4.04) also wakes the mall's router: from then on Wi-Fi calling works, which is why Mom's call rings in c5.05 and texts arrive in co4.02. Nobody explains it; the phone's status icon changes.
- From c1.02 to c1.08 the count drifts between 3 and 7.
- It stays at **1** for about two hours. Filming with the phone brings the crowd back for the length of the clip (1 → thousands → 1). That is the temptation.
- After c4.10 the count can drop to **0**. Nobody explains it.
- The crowd in chat is the 1996 studio audience. Usernames match the sheet in note 7: `rkowalski_`, `deb.from.shoes`, `tina_m`, `bigwalt`, `marcy.g`, `coach_phil`. As sanity falls: `give it up for him!!`, `is this part of the show`, `honey get the camcorder`. Never pointed out.
- `user_4471829` is Mom. Every line must read as a stalker first and as a mother on replay. Never place one within 60 s of Mom's voice.

### 0.6 Death

- Shutter click, then the real death frame becomes a clickbait thumbnail: red arrow, circle, title, `3 views`. Skippable at once. `Save image` button. Peeky deaths add one line: **"You looked for 4.2 seconds."** (true value).
- Peeky's full kill animation plays once per run. Second death is 1.5 s. From the third on, cut to black. No gore: he hugs you.
- Respawn within 60 s of the failure point. After two deaths in one room, `user_4471829` types: `dont look at it`. After two Peeky deaths, the closet voicemail returns as an unread transcript.
- After three deaths at one checkpoint, ease enemies by 15%, silently. Not on Lost.
- Tapes, notes, dolls, voicemails, clips and replies survive death.

Titles (pick by cause and room):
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
- Straying: Danny comments once, then doors gently close off the wrong wing. A loose key item returns to its origin if dropped or out of bounds.
- The flashlight never goes fully dead. At 0% the phone keeps a dim 5% reserve that does not freeze mannequins beyond 3 m.
- 4 min without progress: the objective text repeats with one more concrete noun.
- Mannequins path around barricades. The third time you slam a door on Peeky, he opens it. Slowly.

### 0.8 Difficulty

| | Viewer | Creator | Lost |
|---|---|---|---|
| Help | Task list + marker | Task list | Nothing |
| Peeky dwell | 1.0 s | 0.6 s | 0.4 s |
| Active mannequins | 2 | 4 | 6 |
| Pose dead zone (mouse / stick) | 10 px / 0.25 | 3 px / 0.15 | 3 px / 0.15, two tells instead of three |
| Battery drain | 50% | 100% | 130% |
| Checkpoints | All | All | Every second one |
| Ch. 5 catches before *Number 8* | 5 | 3 | 2 |
| Repairs re-break | Never | Never | Once per chapter at most |

Always available: hold/toggle for every hold, rhythm assist, reduced flicker, reduced sensitive content, subtitles with speaker names and sound captions. Captions must carry the scrape and Peeky's steps, or deaf players cannot play.

### 0.9 New ids and contract changes

- **Anchors (new):** `studio_plinth_1`…`studio_plinth_8` (two rows of four facing `studio_center`), `scooter_start` (near `gallery_n`).
- **Sets:** only `bedroom` is needed. Dinner, Viral, The Red Light and the false morning all reuse it from the webcam angle. Do not build `kitchen`, `hospital`, `police` or `viral_house`: the kitchen is light and sound under a door, the police are voices over an evidence player.
- **Gaze:** 0.2 replaces the frustum test for mannequins and the "on screen" test for Peeky.
- **Story flags:** `panic`, `clips_night`, `live_count`, `reply_mom`, `tapes`, `dolls`, `catches`, `notes`.
- **`CameraHolder` reflections:** second playthrough only, not first-run Ch. 1.
- **`UI.Fake`:** only `"ending"` is used, once. Never fake a crash, a dead save, a disconnect or an OS prompt.
- **Stopping a recording:** [Film] must also stop the camera in third-person and webcam views.
- **Actors:** guard and two officers are shopper rigs with a cap and a flashlight, always backlit. No faces.

### 0.10 Default second playthrough (NG+)

- c0.02 shows **12 views, 2 unique**, then one more per finished run. Danny: "Twelve. Huh. Somebody new."
- Danny recalls what *you* did, one line per chapter at most: "Weird question. Did we already do the burger?" / "Not the closet. I don't know why. Just not the closet."
- A tall yellow shape stands at the camera's position in some reflections. In one mirror, `restroom_mirror`, there is no shape at all. Both theories stay alive.
- A second set of footsteps trails Danny by half a step in Ch. 1.
- Listened-to voicemails are skippable. Wire layouts, codes and the 61st mannequin reshuffle.

### 0.11 Jumpscare budget: five, total

c2.05 (it's beside you) · c3.02 (the 61st) · c3.09 (hand on your chin) · c4.02 (every TV shows him) · c5.01 (at the crank). Each needs 40 s of quiet or laughter before it. Anything else that makes players scream must earn it.

---

## 1. Chapter 0: "11 Views"

### c0.01_cold_open
- **Where:** `studio_pedestal`, looking out of `studio_window`. First person. No title, no date
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 50 s pass. Cannot fail
- **Enemy:** none. **Light:** Flashback1996, bright, dropping to one spot at 0:35. **Sound:** Flashback jingle, big happy applause
- **Beat by beat:** A warm voice: "Don't move, sweetheart. You're doing great." Flinch and the crowd goes "Awww!" Hold still and they cheer. At 0:35 the lights go out in rows and the applause thins to one pair of hands. A white porcelain hand flattens on the glass. A red dot reflects in it. HUD: `1 watching`. Something breathes in. Hard cut
- **Expect:** "Where's the menu?" **Counter:** they're already playing, and already obeying
- **Idle:** idling is the correct play. The crowd loves you for it
- **NG+:** your name tag reads 8, not 7. **Difficulty:** none
- **CP:** no | **Min:** 1.0 | **Cut:** 0.1

### c0.02_refresh
- **Where:** set `bedroom`, webcam view of Danny at his desk, lit by the monitor
- **Do:** click Refresh, read comments, scroll
- **Objective:** none on screen
- **Done:** three refreshes and one comment opened
- **Enemy:** none. **Light:** bedroom practicals, warm line under the door. **Sound:** PC fan, dishes far off
- **Beat by beat:** Mom knocks *first*: "Pot roast's almost done. It's the fourteenth, honey." Danny, not turning: "Five minutes!" Then the refreshes: 11. 11. 11. After 60 s clear of her voice, the comment lands: `user_4471829: watched it 4 times. you looked tired at 6:12`. Danny: "Okay. That guy's gonna kill me someday." The analytics page is cut off right below **Views: 11**. He never scrolls down. On the monitor: a Post-it, "EAT. —Mom". On the desk: a photo dated 06/14
- **Expect:** "Ha, stalker." **Counter:** they file the account under *threat* themselves
- **Idle:** Danny refreshes by himself, sadder each time
- **NG+:** 12 views, 2 unique. Collected dolls sit on the shelf. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3

### c0.03_go_live
- **Where:** set `bedroom`
- **Do:** open phone, browse two albums, pick up three things, choose a stream title
- **Objective:** "Pack your bag"
- **Done:** camera, power bank and auto-follow rig are in the bag and `Go Live` is set
- **Enemy:** none. **Light:** as before. **Sound:** rival video, "24 HOURS IN A SUPERSTORE", 2.1M views, tinny
- **Beat by beat:** Albums: "Thumbnails", "Food (rejected)", and **Normal**, locked, four digits. The rig goes in **still in its shrink-wrap**; nobody mentions it. Three title options, all bad. Danny: "It's not a cry for help. It's *content*." Mom, through the door: "Danny? It's getting cold." His sleeve is tugged down over his wrist. That is all we ever show
- **Expect:** they try the album lock. **Counter:** a wrong code gives "Nope." The date on the photo opens it already for anyone sharp; most find it in Ch. 4
- **Idle:** Mom's light under the door goes off after 90 s, then on again
- **NG+:** title choices include one they've earned from an ending. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.2

**Chapter 0 total: 5.0 min**

---

## 2. Chapter 1: "Recording"

Third person with a REC frame. The camera sits about 2.7 m up, looking slightly down, half a beat late. Players will complain about it. They'll understand it in the epilogue.

### c1.01_intro_takes
- **Where:** `spawn_main` to `atrium_center`
- **Do:** go, film start/stop, choose
- **Objective:** "Film the intro"
- **Done:** three takes shot and [Film] pressed on "Okay, cut."
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, crowd, fountain
- **Beat by beat:** Take 1, a kid photobombs. Take 2, Danny forgets the word "mall." Take 3 lands: "Hey! It's Danny, and... I'm here!" He explains once: "We're live, and it's all going on the card too, so even if nobody shows up, I still have to watch it." Then "Okay, cut." The player presses [Film]. Black screen, audio only, four seconds: "...God, this is so stupid." Picture returns and he's smiling
- **Expect:** they laugh. **Counter:** the four seconds of black are the real character introduction, and they teach that [Film] *stops* the picture
- **Idle:** Danny stage-whispers, "That's... that's your cue." If they never press, he cuts it himself
- **NG+:** take 2, he forgets a different word, then looks at us: "You'd remember, right?" **Difficulty:** none
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.8

### c1.02_mascot_selfie
- **Where:** `peeky_statue`, `peeky_selfie`
- **Do:** frame the mascot, choose a pose
- **Objective:** "Get a selfie with Peeky"
- **Done:** photo taken
- **Enemy:** Peeky, tame. Jaw closed, REC light off. **Light:** Open. **Sound:** MallDay; his walk squeaks
- **Beat by beat:** Keep him centered and he waddles closer. Look away and he sulks off. Danny: "Dude, he only comes over if you look at him. He's literally a cat." Pick one of three poses. He hugs Danny and holds on one beat too long. A mom pulls her kid along; the kid waves at a spot *behind* the camera
- **Expect:** "Aw." **Counter:** Peeky's whole rule, taught for free in daylight. Ch. 4 pays it off: `MASCOT: position eliminated 1997`
- **Idle:** he sits by the statue and waits, visibly sad
- **NG+:** the hug is one beat longer. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.3

> **c1.03–c1.06:** any **two** are required, in any order. Each secretly trains a later system. Objective header: "Get two more bits". The mall closes 14 minutes after c1.01 regardless; if short, Danny says, "Cool, so the video is just me standing here. Love that for me."

### c1.03_giant_burger
- **Where:** `food_counter`, `food_table`
- **Do:** hold and release on rhythm (trains Breathe)
- **Objective:** "Eat the Merryfield Monster"
- **Done:** 12 good bites, or 3 fails
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, food court chatter, crowd chant
- **Beat by beat:** Halfway through, mouth full: "I wish I'd never done this." Tables around him start clapping. Either result counts
- **Expect:** goofy break. **Counter:** that exact line comes back in *Number 8*
- **Idle:** the timer runs out and he fails, proudly
- **NG+:** "Weird question. Did we already do the burger?" **Difficulty:** default rhythm window
- **CP:** no | **Min:** 2.5 (pick) | **Cut:** 0.2

### c1.04_mannequin_contest
- **Where:** `bellamys_door`, `bellamys_window_r`, `pedestal_8`
- **Do:** hold still for 15 s (trains Pose)
- **Objective:** "Out-stare a mannequin"
- **Done:** 15 s without input, two attempts allowed
- **Enemy:** none, a plain prop. **Light:** Open. **Sound:** MallDay, narrowing to one speaker
- **Beat by beat:** Danny commentates with his lips shut. At 12 s chat says `he blinked`. Danny: "I didn't blink." Chat: `not you`. Foot tags read 1 to 7. The last plinth, 8, is empty. "Guess somebody called in sick."
- **Expect:** eyes glued to the mannequin. **Counter:** it never moves. Not today
- **Idle:** idling wins. "Undefeated."
- **NG+:** it's posed the way you last died. **Difficulty:** default dead zone
- **CP:** no | **Min:** 2.0 (pick) | **Cut:** 0.1

### c1.05_free_play
- **Where:** `arcade_door`, `arcade_cabinet`, `panel_arcade`
- **Do:** Breakers minigame, easy (trains c2.07)
- **Objective:** "Get the cabinet running"
- **Done:** power routed to one cabinet, one round played
- **Enemy:** none. **Light:** Open. **Sound:** arcade wash
- **Beat by beat:** The arcade can't run everything at once. Kill two cabinets to wake the third. A high-score table: every slot reads `SAM`
- **Expect:** easy win. **Counter:** they now know this panel, and SAM's name
- **Idle:** an attract screen says `NOBODY'S PLAYING`
- **NG+:** the top score is now `YOU`. **Difficulty:** default
- **CP:** no | **Min:** 2.5 (pick) | **Cut:** 0.1

### c1.06_glass_floor
- **Where:** `atrium_glass`, looking down at `chapel_center`
- **Do:** crouch, line up a shot
- **Objective:** "Film the glass floor"
- **Done:** framed for 4 s
- **Enemy:** none. **Light:** Open. **Sound:** MallDay, muffled near the glass
- **Beat by beat:** A brass plaque: the mall was built over a small chapel and kept it. Danny lies face down on the glass. "People throw coins on it. Like, *at* a church." One candle is lit below
- **Expect:** pretty, slightly eerie. **Counter:** plants the landmark for c3.05 and c5.03
- **Idle:** a kid lies down next to Danny and also stares
- **NG+:** the candle is already out. **Difficulty:** none
- **CP:** no | **Min:** 2.0 (pick) | **Cut:** 0.1

### c1.07_dinners_ready
- **Where:** wherever the last bit ends, then free. `main_doors` is live
- **Do:** answer the phone, then choose with your feet
- **Objective:** "Find a place to hide before closing." The exit is never mentioned
- **Done:** player enters `hide_photo_booth`, or leaves (*Dinner*)
- **Enemy:** none. **Light:** Open, sunset through the entrance. **Sound:** Mom, one soft piano line, then MallClosing
- **Beat by beat:** "Hey. It's ready." "Mom, I'm kind of working." "Where are you?" "Merryfield." "...Huh. I never liked that place." "Don't come down here, okay? Promise me. It's embarrassing." "I promise. I'll wait for you." At the doors, first push: "I mean... I could just go home. Nobody'd even know." A **second** deliberate push triggers `end.1_dinner`. Leaving before the call plays the short variant
- **Expect:** "Wait, can I actually leave?" **Counter:** yes
- **Idle:** the crowd thins to nobody around you
- **NG+:** the doors are propped open. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.4

### c1.08_closing_time
- **Where:** `hide_photo_booth` at `photo_booth_inside`
- **Do:** hide, hold breath
- **Objective:** "Stay hidden until the guard leaves"
- **Done:** guard gone (90 s cap)
- **Enemy:** guard, a flashlight and a whistle. If he sees you he sighs, "Kid. Come on," and it resets 20 s. **Light:** Open → ClosedNight, zone by zone. **Sound:** MallClosing, slowing down
- **Beat by beat:** PA: "Attention, shoppers. Merryfield Mall is now closed. Not for the night. Just... closed. Thank you for thirty-four years." Lights go out in rows, the way they did in c0.01. The guard stops at the booth, straightens the curtain and leaves. The booth flashes. A strip drops: four photos of Danny. In the last one he isn't looking at the lens
- **Expect:** fear of getting caught. **Counter:** the guard is kind. The booth isn't
- **Idle:** *Closet* ending is disabled here
- **NG+:** the fourth photo is empty. **Difficulty:** guard path length
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.5

### c1.09_mall_is_yours
- **Where:** `cinema_popcorn`, `play_ballpit`, `info_desk` (PA mic), `atrium_glass` (sock slide)
- **Do:** interact, throw, pick up, jump
- **Objective:** "Do whatever you want"
- **Done:** any 3 of 4 toys used
- **Enemy:** none. **Light:** ClosedNight, deep blue with shop windows glowing, beautiful. **Sound:** NightFun
- **Beat by beat:** The best five minutes of Danny's year. Count climbs 3 → 40 → 300. Two deniable wrong details: the popcorn is already warm; the `peeky_statue` faces the other way. `user_4471829: are you by yourself`
- **Expect:** joy, then suspicion of the joy. **Counter:** nothing punishes it. We want them to miss this later
- **Idle:** Danny eats popcorn and looks genuinely happy
- **NG+:** the PA mic answers. **Difficulty:** none
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.2

### c1.10_scooter_run
- **Where:** `scooter_start`, `corridor_f_w`, `food_center`, `gallery_s`, `gallery_e`
- **Do:** ride, steer, knock over cones
- **Objective:** "Beat your best lap"
- **Done:** two laps
- **Enemy:** none. **Light:** ClosedNight. **Sound:** NightFun with a beat drop
- **Beat by beat:** The loop is the c5.02 chase route in reverse. On lap 2 one cone has been put back upright. Count passes 900. Danny can't stop smiling at the number
- **Expect:** fun, one more lap. **Counter:** muscle memory for the finale
- **Idle:** the scooter's demo voice says "Low battery. Just like you!"
- **NG+:** a ghost scooter runs your last-run time. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.1

### c1.11_whos_filming
- **Where:** `gallery_s` down to `bellamys_window_l`
- **Do:** go, film, press [Film] to cut
- **Objective:** "One more shot, then sleep"
- **Done:** the cut fails
- **Enemy:** none. **Light:** ClosedNight, window lights only. **Sound:** NightFun, detuning
- **Beat by beat:** A mannequin's head is turned toward the glass. Danny makes a joke at it. Chat: `whos behind you` / `wait who's filming` / `tripod??` / `tripods dont walk lol`. Danny: "It's an auto-follow rig. Forty bucks. Do not buy it." Three seconds later the shot pans to follow him. No music, no comment. He says, "Okay, cut." The player presses [Film]. The REC light **stays on**. "...Huh."
- **Expect:** "Who IS filming?" **Counter:** he gives an answer good enough to drop it. The answer is a lie they can check: the rig went in the bag in shrink-wrap
- **Idle:** the camera drifts closer to Danny on its own
- **NG+:** second footsteps and the reflection start here. **Difficulty:** none
- **CP:** no | **Min:** 2.5 | **Cut:** 0.4

### c1.12_eighty_four_percent
- **Where:** `atrium_center`
- **Do:** go, look
- **Objective:** none
- **Done:** camera dies
- **Enemy:** none. **Light:** ClosedNight → Blackout. **Sound:** jingle down to one note, then nothing
- **Beat by beat:** `user_4471829: i can see a door behind you`. Every shop light goes out in order, toward him. Battery icon: 84%. The picture dies anyway. Black. Breathing. "Hello?" We open our eyes in first person, and the camera is lying on the floor, facing us
- **Expect:** a jumpscare in the dark. **Counter:** none comes. We just moved into his head
- **Idle:** the lights take you anyway
- **NG+:** the camera isn't on the floor. **Difficulty:** none
- **CP:** no | **Min:** 1.5 | **Cut:** 0.8

**Chapter 1 total: 25.5 min** with two bits, about 28 with a third, 30 with all four

---

## 3. Chapter 2: "Good Luck"

First person from here to the final door. New idea: they move when you don't look. *He* moves when you do.

### c2.01_first_person
- **Where:** `atrium_center`
- **Do:** pick up phone, flashlight on, look around, breathe
- **Objective:** "Find your phone"
- **Done:** flashlight on, one breathing set finished
- **Enemy:** none. **Light:** Blackout, moonlight through the skylight. **Sound:** no music. Room tone, his breath
- **Beat by beat:** Stream reconnects on the phone. Count: 900... **1**. Danny: "Hey, one person. ...Hey." `user_4471829: why did you stop talking`. The dead camera can be picked up; its lens is fogged from the *outside*. It goes into the bag. In c4.09 its pouch is unzipped and empty, and Danny does not mention it; it is next seen in c5.07
- **Expect:** panic at the empty chat. **Counter:** teach Breathe while nothing is wrong
- **Idle:** default
- **NG+:** the one viewer is typing... then stops. **Difficulty:** default
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.3

### c2.02_exit_wont_open
- **Where:** `esc_top`, `exit_corridor_start`, `exit_door`, `exit_keypad`
- **Do:** run, push the door, call 911, read a note
- **Objective:** "Get to the emergency exit"
- **Done:** door tried and keypad read: `NO POWER`
- **Enemy:** none. **Light:** Blackout, green exit signs. **Sound:** Unease
- **Beat by beat:** He slams the bar. Nothing. He throws a chair at the glass: "Tempered. Cool. Cool cool cool." Calling 911: "Sir, the alarm company shows that building as empty. We'll send a car when one frees up." Mom's number goes to voicemail: "Hi, you've reached— Danny, is it recording? Danny?" *Call failed.* If the player never calls, chat does: `user_4471829: i called them`. Danny: "Called who? Numbers guy, called *who*?"
- **Expect:** "Why not call the cops?" **Counter:** you did
- **Idle:** the exit sign buzzes, then dims
- **NG+:** dispatch: "Sir, did you call last night?" **Difficulty:** none
- **CP:** no | **Min:** 3.0 | **Cut:** 0.3

### c2.03_the_closet_voicemail
- **Where:** `exit_corridor_mid`, walking back. One long, empty, safe hallway
- **Do:** walk, listen
- **Objective:** "Find the breaker map at the info desk"
- **Done:** voicemail 2 ends. The far door opens as it does. Unskippable on a first run
- **Enemy:** none can spawn. **Light:** green exit glow. **Sound:** voicemails 1 and 2 only
- **Beat by beat:** Phone buzzes twice. Voicemail 1 is funny. Voicemail 2 is the rule (see §11). Danny: "I was *five*, Mom." The door behind him closes, gently
- **Expect:** jumpscare at the end of the hall. **Counter:** none. They hear the rule instead
- **Idle:** it just plays
- **NG+:** skippable, and she sounds more tired. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.0

### c2.04_good_luck_doll
- **Where:** `info_desk`, `toys_door`, `toys_echo_shelf`
- **Do:** pick up the map, crank the shutter, pick up the doll
- **Objective:** "Restore three breakers: Bellamy's, the arcade, the cinema"
- **Done:** map taken and the doll squeezed
- **Enemy:** none. **Light:** Blackout with one toy-store spotlight on an empty shelf. **Sound:** Unease → silence
- **Beat by beat:** Every shelf is bare except one doll, Little Echo, facing the door. "Hello! Good luck!" Danny: "...Thanks." A third message is recorded on it, too garbled to make out
- **Expect:** the doll will attack. **Counter:** she's the only one in the building who's on your side
- **Idle:** "Hello! Good luck!" again, quieter
- **NG+:** "Hello again!" **Difficulty:** default. **Film spot:** N01
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.1

### c2.05_bellamys_three_wires
- **Where:** `bellamys_door`, `bellamys_counter`, `panel_bellamys`
- **Do:** pick up the panel key, Wires minigame with three 2 s holds
- **Objective:** "Fix the Bellamy's breaker"
- **Done:** all three wires held, then player reaches `bellamys_door`
- **Enemy:** one mannequin, **cannot kill here**. **Light:** Blackout. **Sound:** none but the panel hum
- **Beat by beat:** It stands between you and the only exit, 10 m off. Hold 1: nothing. Hold 2: one porcelain scrape; you turn, nothing's changed. Hold 3: silence. You turn. It's beside you, copying Danny's exact crouch. "...Nope. No. You were *over there*." Then you have to back out of the store watching it
- **Expect:** "It'll move the second I look away." **Counter:** it doesn't, until they've started feeling silly
- **Idle:** it never moves while you idle. It's polite
- **NG+:** it copies you on hold 1. **Difficulty:** hold length 1.5 / 2 / 2.5 s. **Film spot:** N02
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### c2.06_under_the_lamp
- **Where:** `corridor_g_w` toward `corridor_g_e`. Peeky at `corridor_g_e`, under the last lamp
- **Do:** look, look away, walk
- **Objective:** "Go up to the arcade"
- **Done:** player reaches `esc_bottom`
- **Enemy:** Peeky, **cannot kill**. **Light:** Blackout, one lamp. **Sound:** the jingle, detuned, coming from ahead of you
- **Beat by beat:** Stare: the lamp blinks off and on, and he's at half the distance. Look away: one bored shuffle *back*. Stare to the end and he stops at arm's length, the lens focuses with a whir, the lamp dies, and he's gone. Danny: "...Did he get closer? He got closer." `user_4471829: dont look at it`
- **Expect:** "Keep your eyes on him." **Counter:** the reflex they just learned brings him. Viewers will work it out before the player does
- **Idle:** he performs once, then leaves
- **NG+:** he's already at the escalator, waving. **Difficulty:** dwell time. **Film spot:** N03
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.1

### c2.07_arcade_noise
- **Where:** `arcade_door`, `arcade_center`, `panel_arcade`
- **Do:** Breakers minigame with an amp limit, throw things as noise
- **Objective:** "Fix the arcade breaker"
- **Done:** 40 A or less on the board, main breaker thrown
- **Enemy:** mannequins, first ones that kill. **Light:** Blackout; every live cabinet gives light. **Sound:** eight cabinets screaming at once
- **Beat by beat:** Power comes back as chaos. The cabinets light the room but bury the scrape you need to hear. Kill them one by one: safer to hear, harder to see
- **Expect:** "Turn everything off." **Counter:** the last cabinet off is the darkest moment of the chapter. Players choose which one stays
- **Idle:** cabinets time out by themselves, one every 40 s
- **NG+:** a cabinet shows your last run's death. **Difficulty:** active mannequins 2 / 4 / 6. **Film spot:** N04
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### c2.08_corner_of_your_eye
- **Where:** `play_door` front, between the arcade and `cinema_box`. Peeky stands *inside* the playhouse, behind `w_play_l`
- **Do:** walk past, keep both in view
- **Objective:** "Get to the cinema"
- **Done:** player enters `cinema_foyer`
- **Enemy:** both rules. One mannequin in the hall. Peeky can't cross the glass. **Light:** playhouse night-light. **Sound:** room ducks when he's centered
- **Beat by beat:** Look at the mannequin and Peeky's behind it. Danny, once: "Corner of your eye. Corner of your eye." Peeky fogs the glass and draws a smile in it
- **Expect:** "That's impossible." **Counter:** it's a skill, and they get it in under a minute
- **Idle:** he taps the glass. That's all
- **NG+:** the smile is already drawn, from the outside. **Difficulty:** dwell time
- **CP:** no | **Min:** 2.5 | **Cut:** 0.0

### c2.09_nothing_happens
- **Where:** `cinema_seat` row, up to `cinema_projector`
- **Do:** Projector minigame: thread the film, start the reel, throw the breaker
- **Objective:** "Fix the cinema breaker"
- **Done:** reel runs 90 s and the breaker holds
- **Enemy:** **none. Truly none.** **Light:** Blackout, projector beam. **Sound:** projector ticking, then silence
- **Beat by beat:** The seats are empty when you go in. They're empty the whole time. A 1996 ad plays: "Smile! You're at Merryfield!" Nothing happens. On the way out, every seat is folded up but one
- **Expect:** certainty that it's coming. **Counter:** it isn't. They'll call this the worst room in the game
- **Idle:** the film loops
- **NG+:** two seats are down. **Difficulty:** none. Programmers: please resist adding anything
- **CP:** yes | **Min:** 4.5 | **Cut:** 0.0

### c2.10_music_is_on
- **Where:** `gallery_w`, `corridor_g_w`, `stairs_g_door`, `stairs_b_door`
- **Do:** walk, take the stairs
- **Objective:** "Get down to the generator"
- **Done:** player reaches `stairs_b_door`
- **Enemy:** mannequins stand lit in every window, all posing. They only move behind you. **Light:** ClosedNight on backup battery for 3 min, then Blackout. **Sound:** MallDay, half speed, everywhere
- **Beat by beat:** "Yes! Yes— okay, why is the music on." The escalators start, windows light up, and the service stairs unlock. Then the backup battery dies while you're on the stairs
- **Expect:** relief. **Counter:** success is what woke the building up
- **Idle:** window lights go out one by one
- **NG+:** one window pose is Danny's. **Difficulty:** how many leave their windows
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.1

**Chapter 2 total: 32.5 min.** Optional: c2.90, c2.91 (§9)

---

## 4. Chapter 3: "The Living Window"

New idea: **your light is your gaze.** An unlit mannequin is an unseen mannequin.

### c3.01_light_is_looking
- **Where:** `svc_west_mid` to `storage_door`
- **Do:** flashlight on/off, walk
- **Objective:** "Find the generator room"
- **Done:** player reaches `storage_door`
- **Enemy:** one mannequin, slow. **Light:** Blackout, one bulb on a 6 s cycle. **Sound:** Unease, dripping, scrape
- **Beat by beat:** The bulb goes off: scrape. You were looking right at it. Bulb on: it's closer. Put the flashlight on it and it holds. Voicemail 3 arrives (§11)
- **Expect:** "I'm staring at it, that's not fair." **Counter:** three slow cycles before it can reach you, so they learn it alive
- **Idle:** the bulb stays on
- **NG+:** the bulb cycle is random. **Difficulty:** cycles before contact 4 / 3 / 2
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.0

### c3.02_sixty_one
- **Where:** `storage_center`, `storage_bench`, `storage_back`
- **Do:** pick up the clipboard, read foot tags, light up rows
- **Objective:** "Find the one that isn't on the list"
- **Done:** the extra mannequin is tagged. The door to the studio opens
- **Enemy:** mannequins, only in unlit rows. **Light:** Blackout; four rows with pull-cord lamps, only two lamps at a time. **Sound:** Dread, near-silent
- **Beat by beat:** The list says 60. You count 61. Its tag has today's date and one word: `HOLD`. When you tag it, the lamp behind you goes out. All sixty are facing you now
- **Expect:** "Which one moved?" **Counter:** it's a real puzzle with a real answer, so they stop guarding their backs
- **Idle:** the lamps never go out on an idle player
- **NG+:** there are 62. **Difficulty:** Viewer highlights the wrong row once; Lost reshuffles once. **Film spot:** N05
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### c3.03_tape_opening_day
- **Where:** `studio_door`, `studio_audience`, VCR cart by `studio_control`
- **Do:** Fuses minigame for the TV cart, play T1, `[E] Clap`
- **Objective:** "See what's on the tape"
- **Done:** T1 finished
- **Enemy:** none. **Light:** Blackout → Flashback1996. **Sound:** Flashback, big crowd
- **Beat by beat:** The studio blooms into 1996. Ricky Valentine: "Eight contestants! Twenty-four hours! Last one standing goes on TV!" Clap and the crowd claps with you; clapping charges your phone. Nell, 19, daffodil pin, winks at her brother in the yellow suit. "Looks like Number Eight got cold feet, folks!"
- **Expect:** a safe, fun cutscene. **Counter:** it is. We want them to like clapping
- **Idle:** a man nudges you: "C'mon, clap!"
- **NG+:** Ricky says "Welcome back, folks!" **Difficulty:** none
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.3

### c3.04_tape_hour_nine
- **Where:** `archive_door`, `archive_vcr`, `archive_office`; flashback in `studio_audience`
- **Do:** find T2, Signal minigame for tracking, then clap, tap shoulders, ask for help
- **Objective:** "Find out what happened to them"
- **Done:** T2 finished
- **Enemy:** one mannequin in the archive before the tape; none during. **Light:** Blackout → Flashback1996, hotter. **Sound:** Flashback, crowd a bit too loud
- **Beat by beat:** Nell is swaying. Every prompt works and nobody acts. "Excuse me, is she—" "Shh, honey. She's *working*." Her doll says something we can't hear; the crowd roars. One face in the front row turns and looks straight at you, still clapping. The archive holds the sign-in and audience sheets (notes 6, 7)
- **Expect:** "I can save her." **Counter:** they'll press every prompt. That's the point, and we never say so
- **Idle:** the crowd fills your spot
- **NG+:** two faces turn. **Difficulty:** tracking tolerance
- **CP:** no | **Min:** 4.5 | **Cut:** 0.3

### c3.05_chapel
- **Where:** `chapel_door`, `chapel_center`, `chapel_candles`
- **Do:** choose `Sit a minute` / `Keep moving`
- **Objective:** none
- **Done:** choice made
- **Enemy:** none can enter while a candle is lit. **Light:** one candle, moonlight through the glass ceiling. **Sound:** Chapel, almost nothing
- **Beat by beat:** Sit: ten quiet seconds. "I don't really know how this works. ...Hi." Either way, when you turn to leave, a second candle is burning, a small *N* scratched into the wax. No comment, ever. [Film] here: he raises the phone, then lowers it. "...No."
- **Expect:** a trap. **Counter:** it's the only room that isn't one
- **Idle:** he sits down by himself. Panic falls
- **NG+:** the *N* candle is already lit, and there's an unlit one beside it. **Difficulty:** none
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.2

### c3.06_someone_on_the_glass
- **Where:** `chapel_center` to `svc_e`, below `chapel_glass_above`
- **Do:** crouch, flashlight off, cross
- **Objective:** "Get to the generator"
- **Done:** player reaches `generator_door`
- **Enemy:** Peeky, on the glass over your head. **Light:** moonlight, his shadow. **Sound:** World muted, slow footsteps overhead
- **Beat by beat:** Two huge feet on the glass. A flashlight beam up there is a stare. He crouches and presses the smile to the glass. Hairline crack
- **Expect:** they look up. Of course they look up. **Counter:** a glance is free. A stare walks him along with you to the generator
- **Idle:** he lies down on the glass, the way Danny did
- **NG+:** he waves first. **Difficulty:** dwell time. **Film spot:** N06
- **CP:** no | **Min:** 2.0 | **Cut:** 0.0

### c3.07_generator
- **Where:** `generator_fuel`, `generator_valve`, `generator_main`
- **Do:** carry a fuel can, Valve minigame, hold the starter 6 s
- **Objective:** "Start the generator: fuel, pressure, starter"
- **Done:** engine catches
- **Enemy:** mannequins, drawn by noise. **Light:** Blackout. **Sound:** each step louder than the last
- **Beat by beat:** Let go of the starter and only that step resets. Your back is to the room for six seconds at a time. Danny counts out loud and loses count
- **Expect:** "They'll come when I hold it." **Counter:** they do. Learn to do it in halves
- **Idle:** fuel stays, pressure bleeds slowly
- **NG+:** the starter needs two tries. **Difficulty:** starter hold 4 / 6 / 8 s
- **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### c3.08_lights_on
- **Where:** `generator_main`, `d_studio_gen`, `studio_center`
- **Do:** look, walk
- **Objective:** "Go back up"
- **Done:** player enters `studio_1996`
- **Enemy:** none moves in the light. **Light:** Generator. **Sound:** two bars of MallDay, triumphant, then it stops
- **Beat by beat:** Light. Danny cheers. Then you see where they all got to. Twelve of them, a meter away, mid-reach. "...Okay. So you guys were *here*."
- **Expect:** "It's over." **Counter:** light only shows how close it was
- **Idle:** they stay put. Danny doesn't
- **NG+:** one is holding the fuel can. **Difficulty:** none. **Film spot:** N07
- **CP:** no | **Min:** 1.5 | **Cut:** 0.1

### c3.09_nells_window
- **Where:** `studio_window`, `pose_studio`
- **Do:** pose, hold breath
- **Objective:** `DON'T MOVE.`
- **Done:** 20 s survived
- **Enemy:** Peeky, inspecting. **Light:** stage lights behind him, so he's mostly outline. **Sound:** jingle as breath cover, applause from nowhere
- **Beat by beat:** The door you came from slams. He's coming down the hall, and the only place that isn't the floor is plinth 7. He leans in. A porcelain hand gently tilts your chin off-center, and you must **not** recenter the camera for 10 s. He steps back, claps once and leaves
- **Expect:** "Don't touch the mouse." **Counter:** he moves it for you, and the reflex to fix it kills
- **Idle:** idling fogs the glass. Breath still matters
- **NG+:** he fixes your hair instead. **Difficulty:** 0.8
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.2

### c3.10_tape_the_line
- **Where:** `studio_control` VCR; flashback in `studio_audience`
- **Do:** play T6, `[E] Clap` is still there
- **Objective:** "Play the last tape"
- **Done:** T6 finished
- **Enemy:** none. **Light:** Flashback1996, one spot. **Sound:** T2's roar again, now with clean audio
- **Beat by beat:** Same moment, clean sound. The doll, in Nell's voice: **"Sammy? I don't feel good."** The crowd roars with laughter, because it came out of a doll. A girl at the back, coat on, half a contest sticker still on her sleeve: "Hey. I think she's sick." "Shh, hon." She leaves. Peeky keeps dancing, lens fogged. Nell's daffodil drops. Applause. We don't see her fall. Danny, back in the dark, says nothing at all
- **Expect:** they've been trained to clap. **Counter:** the prompt stays up. We never comment on whether they pressed it
- **Idle:** same scene
- **NG+:** Danny: "Don't clap." **Difficulty:** none. Not filmable
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.4

### c3.11_going_up
- **Where:** `lift_b_door`, `lift_f_door`, `exit_door`
- **Do:** ride the elevator, read the keypad
- **Objective:** "Get to the exit"
- **Done:** keypad read: `NIGHT LOCK ACTIVE. RELEASE FROM SECURITY OFFICE.`
- **Enemy:** none. **Light:** Generator. **Sound:** elevator version of the jingle
- **Beat by beat:** Forty seconds of elevator music with a man who has nothing funny to say. The door opens one floor early on an empty hall, waits, and closes
- **Expect:** "Someone gets on." **Counter:** nobody does. The floor display counts one extra passenger: `LOAD: 2`
- **Idle:** default
- **NG+:** `LOAD: 3`. **Difficulty:** none
- **CP:** no | **Min:** 2.0 | **Cut:** 0.2

**Chapter 3 total: 35.5 min**

---

## 5. Chapter 4: "Don't Look"

New idea: **screens and reflections count.** Goal for the whole chapter: release the night lock.

### c4.01_night_lock
- **Where:** `exit_door`, `security` door, then `esc_top`
- **Do:** try the code lock, read a note, listen
- **Objective:** "Get the security code"
- **Done:** note read: *Code's taped under the desk. Camera 4 can see it.*
- **Enemy:** none. **Light:** Generator. **Sound:** Unease
- **Beat by beat:** The lock wants four digits. Through `w_sec` you can see the desk but not the sticker. The note says the feeds also run on VoltHouse's demo wall. Voicemail 4 plays (§11)
- **Expect:** they try 1996 and 0614. **Counter:** both get a line. 0614: "...No. That's a different lock." That's also the album hint
- **Idle:** default
- **NG+:** new code, same trick. **Difficulty:** Viewer marks VoltHouse
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.0

### c4.02_tv_wall
- **Where:** `volt_door`, `volt_center`, `volt_tvwall`, `volt_counter`
- **Do:** kill TV sections with remotes, dodge vacuums, read the code off camera 4
- **Objective:** "Find camera 4 on the TV wall"
- **Done:** code seen for 1 s, then `d_toys_volt` opens
- **Enemy:** Peeky **on the TVs only**; robot vacuums trip you. **Light:** Generator plus TV glow. **Sound:** twelve channels of nothing
- **Beat by beat:** One screen shows VoltHouse. Danny, from behind, slightly too high, **right now**. The camera's dead. Turn around: nobody. Feeds rotate every 8 s, and staring at him on a TV still feeds him, so you choose which screens to turn off. When you get the code, every TV shows him at once. Then they're off
- **Expect:** "Who's filming that?" **Counter:** no one answers. The question just got worse
- **Idle:** the feed of Danny zooms in, slowly
- **NG+:** the feed is one second ahead of you. **Difficulty:** feed rotation 10 / 8 / 5 s. **Film spot:** N08
- **CP:** yes | **Min:** 5.5 | **Cut:** 0.1

### c4.03_toy_alarm
- **Where:** `toys_back`, `toys_center`, `toys_door`, then `esc_bottom`
- **Do:** crouch, throw wind-up toys as decoys, cross
- **Objective:** "Go through Toy Kingdom"
- **Done:** player reaches `esc_bottom`
- **Enemy:** mannequins that hunt by sound; motion-alarm toys on the floor. **Light:** Generator; aisle lights on timers. **Sound:** toy laughter, clapping monkeys
- **Beat by beat:** The bare shelves are full now. Step on one toy and forty of them start clapping. That applause is a happy sound, and it's bringing them
- **Expect:** "Just run." **Counter:** running works once, loudly
- **Idle:** the batteries run down
- **NG+:** the doll warns you a second before each one. **Difficulty:** toy density
- **CP:** no | **Min:** 3.0 | **Cut:** 0.0

### c4.04_security_office
- **Where:** `security_desk`, `security_monitors`, `security_locker`
- **Do:** Keypad minigame, read, scrub recordings
- **Objective:** "Get into the security office"
- **Done:** two recordings watched
- **Enemy:** none inside. **Light:** Generator, monitor blue. **Sound:** tape hiss
- **Beat by beat:** The roster on the wall: `MASCOT: position eliminated 1997`. So who hugged him this afternoon? Tonight's recordings: no Danny. An empty hallway, and a flashlight floating through it at chest height. Shelf labeled LOST & FOUND holds any tapes T1–T6 you missed
- **Expect:** a clue that explains things. **Counter:** two clues that un-explain them
- **Idle:** the monitors settle on the hallway outside the door
- **NG+:** the flashlight waves. **Difficulty:** none. **Film spot:** N09
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.1

### c4.05_four_feeds
- **Where:** `security_monitors`, release lever at `security_desk`
- **Do:** watch four feeds on two monitors, memorize a route, hold the lever
- **Objective:** "Release the night lock"
- **Done:** lever held to 80%, then the lights die
- **Enemy:** mannequins on camera freeze when watched; two monitors, four feeds. **Light:** Generator → Blackout. **Sound:** relay clicks, then a wind-down
- **Beat by beat:** You're winning. On camera 2, a white hand reaches in at `panel_bellamys` and calmly flips the breaker. It pats the panel. Dark. `RELEASE HELD AT 80%. RESTORE CIRCUIT A.` This is the **only** undone repair in the game, and it happens in front of you
- **Expect:** rage if it were random. **Counter:** they watched it happen, so they're scared, not cheated
- **Idle:** the feeds show the clearest route on their own
- **NG+:** the hand checks a watch. **Difficulty:** one / two / three blockers on the route
- **CP:** no | **Min:** 3.5 | **Cut:** 0.2

### c4.06_walk_it_from_memory
- **Where:** `security` door, `stairs_f_door`, `stairs_g_door`, `corridor_g_w`, `bellamys_door`
- **Do:** walk, corner-of-eye, throw noise
- **Objective:** "Get back to Bellamy's"
- **Done:** player enters `bellamys`
- **Enemy:** both rules. Peeky stands at `corridor_g_w` among four mannequins. **Light:** Blackout, exit signs. **Sound:** World muted near him
- **Beat by beat:** You already saw where they all were. They're almost where you remember. Peeky holds a pose like one of them, badly
- **Expect:** "I know this route." **Counter:** they do, and it feels great, until the last corner
- **Idle:** default; Peeky performs
- **NG+:** the feeds lied about one position. **Difficulty:** active count
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.0

### c4.07_help_arrives
- **Where:** `panel_bellamys`, then `pose_bell_r`
- **Do:** Wires minigame, pose, hold breath
- **Objective:** "Restore circuit A," then `DON'T MOVE.`
- **Done:** officers leave (20 s)
- **Enemy:** Peeky, directly behind you, a hand on your shoulder. **Light:** Generator, sweeping flashlights. **Sound:** Stalked → radio chatter
- **Beat by beat:** Lights up. Voices! Two officers have come in through the main doors. You're in the window when his hand settles on you. A flashlight crosses your face. "Huh. Creepy window." "Lady's called six times. It's probably part of the show." "Come on, it's dead in here. Put the shutter down, would ya?" You can call out or move at any time. Moving means he takes you; reload
- **Expect:** chat screams YELL. **Counter:** the rescue looks right at you and sees a mannequin
- **Idle:** idling is the correct play, and it's awful
- **NG+:** one officer looks a second longer. **Difficulty:** 0.8
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.4

### c4.08_credits
- **Where:** `main_doors`, set `bedroom`, then `volt_tvwall`
- **Do:** run, hold the door, then anything at all
- **Objective:** "RUN"
- **Done:** player notices the screen moves, and walks backward out of it
- **Enemy:** none. **Light:** FakeMorning → Blackout with one TV on. **Sound:** EndingWarm → Credits → a TV speaker
- **Beat by beat:** He pounds on the shutter. It rises. Sunrise. We're in **third person** again, slightly too high. Cut: his room, morning. Mom, through the door: "I'll wait for you." Danny, to the webcam: "So yeah. That's twenty-four hours. Go hug your mom or whatever." Mom again, *identical* take: "I'll wait for you." Credits roll. Any mouse movement nudges **the whole credits screen**. Back up: it's playing on a TV in VoltHouse. You never left
- **Expect:** streamers say "GG" and reach for the outro. **Counter:** their own hand on the mouse gives it away
- **Idle:** credits loop, and the names start to be chat usernames
- **NG+:** the credits list your endings. **Difficulty:** none. The only fake-out in the game; 90 s at most and Esc always works
- **CP:** yes | **Min:** 2.5 | **Cut:** 0.9

### c4.09_crackers
- **Where:** `coffee_counter`, `coffee_table`
- **Do:** buy crackers, sit, empty the backpack
- **Objective:** "Eat something"
- **Done:** crackers eaten and all five bag items looked at
- **Enemy:** **none can spawn until c5.01.** **Light:** Generator, vending-machine white. **Sound:** no music. A vending machine hum
- **Beat by beat:** Danny on the floor with peanut butter crackers. No jokes. One bag item is the auto-follow rig. It's still in the shrink-wrap. He turns it over twice and puts it back. The phone clock says 3:12. It's said 3:12 for a while. The album takes 0614 now, if they've put it together (c4.92)
- **Expect:** they don't trust the quiet. **Counter:** three real minutes of it. They need to be soft for what's next
- **Idle:** he eats slower
- **NG+:** the shrink-wrap has been opened. **Difficulty:** none
- **CP:** no | **Min:** 3.0 | **Cut:** 0.1

### c4.10_unique_viewers
- **Where:** `coffee_table`
- **Do:** Signal minigame with the phone, listen, scroll, choose one text
- **Objective:** "Get a signal"
- **Done:** voicemail 5 ends and the text is sent, or the phone is put away
- **Enemy:** none. **Light:** the phone screen, turning warm orange when she speaks. **Sound:** Mom, very low
- **Beat by beat:** One bar. Voicemail 5 starts with no voice at all: a room, a laptop, and coming out of the laptop, Danny's footsteps and a line he said a minute ago. Five seconds of that. Then she speaks (§11). The phone opens the full analytics page. The player scrolls. **Views: 11. Unique viewers: 1.** One bar means one text:
  - `im fine go to bed`: the count stays 1
  - `can you come get me`: the count stays 1, for now
  - put the phone away: a draft is saved
- **Expect:** they'd filed the account under *threat*. **Counter:** their own suspicion turns into guilt. Nobody explains it
- **Idle:** the message replays from the laptop part
- **NG+:** **Unique viewers: 2.** **Difficulty:** none. Not filmable
- **CP:** yes | **Min:** 3.5 | **Cut:** 0.2

**Chapter 4 total: 34.5 min.** Optional: c4.90, c4.91, c4.92 (§9)

---

## 6. Chapter 5: "Hour 24"

Every rule at once. Catches persist across the whole chapter: the first two reload the checkpoint, the third is *Number 8* (0.8 for other difficulties).

### c5.01_the_crank
- **Where:** `coffee_table` to `main_doors`, `panel_entrance`
- **Do:** walk, Crank minigame
- **Objective:** "Crank the shutter open"
- **Done:** crank reaches 30%, chase starts
- **Enemy:** Peeky, permanent chase. **Light:** Generator → Blackout, cold emergency strips, yellow spots that find you. **Sound:** crank ratchet, silence → Chase
- **Beat by beat:** Danny: "If I go out there, I'm not coming back in. ...So." Moonlight under the shutter. The crank is loud. At 30% the reflection in the door glass is mostly yellow
- **Expect:** "Finish cranking!" **Counter:** they can't. They've seen the goal; now it's taken away
- **Idle:** he's in no hurry until you touch the crank
- **NG+:** he's holding the other side of the crank. **Difficulty:** none
- **CP:** yes | **Min:** 1.5 | **Cut:** 0.1

### c5.02_the_loop
- **Where:** `esc_bottom`, `gallery_e`, `gallery_s`, `food_center`, `corridor_f_w`, `gallery_n`, `play_ballpit`, `esc_top`, `atrium_glass`
- **Do:** run, slam doors, topple cones and trays, slide, hide once
- **Objective:** "RUN"
- **Done:** player steps onto the glass floor
- **Enemy:** Peeky, chasing. Looking back speeds him up. Mannequins line the route, frozen, pointing the way. **Light:** Blackout, strips, strobe-free. **Sound:** Chase, with your own ragged breath
- **Beat by beat:** The scooter loop, backward. If they knocked over cones in c1.10, the cones are still down and slow him. He uses the "I'm here!" voice from *ahead* of you
- **Expect:** they look back. **Counter:** they've known better for two hours
- **Idle:** caught
- **NG+:** the route is mirrored for one stretch. **Difficulty:** his speed 90 / 100 / 108%
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.0

### c5.03_the_glass
- **Where:** `atrium_glass` to `chapel_center`
- **Do:** crawl the last two meters, fall
- **Objective:** none
- **Done:** landed
- **Enemy:** Peeky steps onto the glass with you. **Light:** moonlight. **Sound:** one crack, held breath, then everything
- **Beat by beat:** The crack from c3.06 spreads with every step. He's too heavy. Danny: "No no no no no—"
- **Expect:** "I'm dead." **Counter:** we drop them somewhere safe
- **Idle:** the glass goes anyway
- **NG+:** the glass holds for one extra step. **Difficulty:** none
- **CP:** no | **Min:** 1.0 | **Cut:** 0.4

### c5.04_quiet
- **Where:** `chapel_center`, `chapel_candles`, `d_chapel_n`
- **Do:** get up, breathe, clear rubble, carry the *N* candle
- **Objective:** "Find another way out"
- **Done:** `d_chapel_n` cleared
- **Enemy:** none. **Light:** candles, glass dust in moonlight. **Sound:** Chapel, ears ringing
- **Beat by beat:** Three minutes after the loudest part of the game, the quietest. Phone cracked but alive. If you texted `can you come get me`, the count is now **0**. Danny: "...Hey. You still there?" No reply. It feels like being left. Fallen yellow fur has candle wax on it
- **Expect:** "Did she stop watching?" **Counter:** yes. Think about why
- **Idle:** he sits in the same spot as c3.05
- **NG+:** the second candle is lit. **Difficulty:** none
- **CP:** yes | **Min:** 3.0 | **Cut:** 0.2

### c5.05_eight_plinths
- **Where:** `studio_door`, `studio_plinth_1`…`studio_plinth_8`, `studio_window`
- **Do:** walk between them, corner-of-eye, pose on plinth 8, hold breath
- **Objective:** "Get across the studio"
- **Done:** posed 20 s, then reached `d_studio_gen`
- **Enemy:** mannequins 1–6 on their plinths, Peeky standing on 7. **Light:** stage lights that follow you. **Sound:** applause, warm and huge
- **Beat by beat:** Plinth 8 has a tag: `DANNY`. It's the only place that isn't the floor. Mid-pose the phone lights up in your hand: **Mom — [E] Answer**. Let it ring and he leans toward the light, and you live. Then: *Mom (1). No message.* Decline or answer and you've moved; survivable only while he's looking at the phone
- **Expect:** ANSWER IT. NO, DON'T. **Counter:** the right move is the one that feels worst
- **Idle:** correct until the breath runs out
- **NG+:** the tag is blank, and there's a pen next to it. **Difficulty:** 0.8. **Film spot:** N10, before you step up
- **CP:** yes | **Min:** 4.0 | **Cut:** 0.2

### c5.06_his_hand
- **Where:** `studio_window`, beside plinth 7
- **Do:** choose without looking: `[E] Take his hand`, or keep walking
- **Objective:** none, ever
- **Done:** passed or taken
- **Enemy:** Peeky, still, one hand out. **Light:** single spot. **Sound:** applause fades to one pair of hands, then stops
- **Beat by beat:** The prompt exists only with all **7 tapes** and only while he's *outside* the ±12° cone. Center him and it vanishes. Without the tapes his hand is still out, and there's nothing to press
- **Expect:** a trap. **Counter:** it's the truest thing in the game
- **Idle:** he waits. He's good at waiting
- **NG+:** none; same every time. **Difficulty:** none
- **CP:** no | **Min:** 0.5 | **Cut:** 0.0

### c5.07_the_door
- **Where:** `lift_b_door`, `lift_g_door`, `main_doors`
- **Do:** ride up, crank from 30% to 100% without turning around, then decide
- **Objective:** "Open the door"
- **Done:** ending resolves (§7)
- **Enemy:** Peeky walks up behind you. He never arrives if you don't look. **Light:** blue dawn, plus headlights if she's coming. **Sound:** the jingle on a music box
- **Beat by beat:** The dead camera is standing by the door, on nothing, at 2.7 m, REC on. View goes back to **third person**. We're the camera. Danny stops, turns around and looks at us. "...You still got me?" The door is open. [E] sends him out. [Film] still works. No prompt says so
- **Expect:** relief, then "wait, he's looking at *me*." **Counter:** he is
- **Idle:** 20 s: "...You still there?" 60 s: "You can go. It's okay." 120 s: he leaves by himself, *The Viewer*. Any input resets it
- **NG+:** he says it before turning around. **Difficulty:** none
- **CP:** yes | **Min:** 2.0 | **Cut:** 0.4

**Chapter 5 total: 15.0 min**

---

## 7. Endings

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
- **Where:** `pedestal_8` in Bellamy's window, first person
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

Danny (312 subs) and Zoe, *ZoeAfterDark* (4,100 subs). Neither one forgets it. First person throughout. Same mall, same rules, about 50 minutes, separate save. Host is authoritative.

**Co-op rules**
- Mannequins freeze if **either** player sees them. Peeky goes to whoever centered him **last**.
- A caught player is posed on the nearest plinth; the partner has 30 s to pull them down. Both caught reloads the checkpoint.
- Pings (look / don't look / wait / here) cover players without voice chat.
- **Disconnect:** Zoe or Danny becomes a mannequin on the next plinth. Solo fallback applies until they rejoin at the next checkpoint.
- Difficulty: 0.8 for both. Story fields not listed use the defaults in 0.7 and 0.10.

### Act 1: "Collab"

### co1.01_who_goes_first
- **Where:** `spawn_main` | **Do:** each records an intro; sync a clap on three | **Objective:** "Film the intro. Together."
- **Done:** clap within 150 ms, or five tries | **Enemy:** none | **Light:** ClosedNight | **Sound:** NightFun
- **Expect → counter:** they argue about names on the title. So do the characters. Zoe: "It's alphabetical." "It is not alphabetical." | **Idle:** the other one starts without them
- **Solo fallback:** partner's intro plays as a recording | **CP:** yes | **Min:** 3.0 | **Cut:** 0.4

### co1.02_challenge_night
- **Where:** `bellamys_window_r`, `scooter_start`, `play_ballpit` | **Do:** versus: hold still, race, find the ball | **Objective:** "Best of three"
- **Done:** three rounds | **Enemy:** none | **Light:** ClosedNight | **Sound:** NightFun
- **Expect → counter:** rivalry makes the finale's choice personal. The scoreboard stays on the HUD all night | **Idle:** you lose by default
- **Solo fallback:** race your ghost | **CP:** no | **Min:** 5.0 | **Cut:** 0.1

### co1.03_one_booth
- **Where:** `hide_photo_booth` | **Do:** hide together, take turns breathing | **Objective:** "Share the booth"
- **Done:** 60 s | **Enemy:** guard, then something that isn't him | **Light:** ClosedNight → Blackout | **Sound:** two heartbeats
- **Expect → counter:** giggling. Then the photo strip drops: three people in the booth | **Idle:** your partner has to cover your breath
- **Solo fallback:** c1.08 timing | **CP:** yes | **Min:** 2.5 | **Cut:** 0.3

**Act 1: 10.5 min**

### Act 2: "Split Screen"

### co2.01_bait_and_switch
- **Where:** `gallery_n`, `gallery_s`, `atrium_center`, `esc_bottom` | **Do:** trade Peeky across the atrium by looking; the free player pushes a fuse cart | **Objective:** "Move the cart. Keep him busy."
- **Done:** cart at `info_desk`, Fuses minigame done | **Enemy:** Peeky, chases the last to center him | **Light:** Blackout | **Sound:** Stalked, louder for the bait
- **Expect → counter:** "Look at him! OK stop! STOP!" It's a tennis match, and it breaks when both look | **Idle:** he picks the idle one, slowly
- **Solo fallback:** he follows a wind-up toy | **CP:** yes | **Min:** 5.5 | **Cut:** 0.1

### co2.02_two_versions
- **Where:** `storage_center`, one player at each end | **Do:** describe mannequins to each other, tag one | **Objective:** "One of them isn't the same for both of you"
- **Done:** correct tag, two mistakes allowed | **Enemy:** wrong tags wake one | **Light:** Blackout, two lamps | **Sound:** Dread
- **Expect → counter:** "Mine's wearing a hat." "Mine doesn't have a *head*." Each client shows one different figure; only talking solves it | **Idle:** lamps hold
- **Solo fallback:** c3.02 rules | **CP:** yes | **Min:** 5.0 | **Cut:** 0.0

### co2.03_watch_my_back
- **Where:** `panel_bellamys` | **Do:** one repairs, one watches, swap when the panel sparks | **Objective:** "Fix it. Take turns."
- **Done:** four wires, two each | **Enemy:** four mannequins | **Light:** Blackout | **Sound:** scrapes only the *watcher* hears
- **Expect → counter:** trust, then a swap at the worst moment | **Idle:** the panel cools and gives you time
- **Solo fallback:** c2.05 rules | **CP:** no | **Min:** 4.0 | **Cut:** 0.0

**Act 2: 14.5 min**

### Act 3: "Somebody's Watching"

### co3.01_control_room
- **Where:** one at `security_monitors`, one from `lift_b_door` to `generator_door` | **Do:** guide by CCTV; the walker's flashlight is dead | **Objective:** "Be their eyes"
- **Done:** walker at the generator | **Enemy:** mannequins freeze on camera; centering your *partner's* Peeky on a monitor feeds him too | **Light:** Blackout | **Sound:** radio static
- **Expect → counter:** the guide feels safe. Then camera 6 shows the security office, from behind them | **Idle:** the walker hears doors
- **Solo fallback:** c4.05 route memory | **CP:** yes | **Min:** 6.0 | **Cut:** 0.1

### co3.02_two_hands
- **Where:** `generator_main`, `boiler_valve_a`, `boiler_valve_b` | **Do:** hold the starter while the other balances pressure in the next room | **Objective:** "On three"
- **Done:** engine catches | **Enemy:** noise-hunting mannequins | **Light:** Blackout → Generator | **Sound:** each hears only their own room
- **Expect → counter:** "On three, or *after* three?" | **Idle:** pressure bleeds slowly
- **Solo fallback:** c3.07 | **CP:** no | **Min:** 3.5 | **Cut:** 0.0

### co3.03_double_pose
- **Where:** `pose_bell_l`, `pose_bell_r` | **Do:** both pose, in sight of each other | **Objective:** `DON'T MOVE. EITHER OF YOU.`
- **Done:** 20 s | **Enemy:** Peeky walks between the windows | **Light:** window lights | **Sound:** jingle
- **Expect → counter:** if one twitches, he takes the **other** | **Idle:** correct
- **Solo fallback:** c3.09 | **CP:** yes | **Min:** 3.0 | **Cut:** 0.2

### co3.04_clap_for_her
- **Where:** `studio_audience` | **Do:** play a tape, clap or ask for help | **Objective:** "Play the tape"
- **Done:** tape ends | **Enemy:** none | **Light:** Flashback1996 | **Sound:** Flashback
- **Expect → counter:** one player gets only `[E] Clap`, the other only `[E] Ask for help`. They think they have the same prompt until they talk | **Idle:** the crowd fills in
- **Solo fallback:** T6 | **CP:** no | **Min:** 2.5 | **Cut:** 0.3

**Act 3: 15.0 min**

### Act 4: "Collab Over"

### co4.01_tandem
- **Where:** `scooter_start` loop, ending on `atrium_glass` | **Do:** one steers, one throws things and looks back so the driver doesn't have to | **Objective:** "DRIVE"
- **Done:** both on the glass | **Enemy:** Peeky, faster while looked at | **Light:** Blackout, strips | **Sound:** Chase
- **Expect → counter:** "Is he close?" "Don't ask me that!" | **Idle:** caught
- **Solo fallback:** c5.02 | **CP:** yes | **Min:** 3.5 | **Cut:** 0.3

### co4.02_what_she_got
- **Where:** `chapel_center` | **Do:** sit, breathe, read one private message each | **Objective:** none
- **Done:** both read | **Enemy:** none | **Light:** two candles | **Sound:** Chapel
- **Expect → counter:** each phone gets a different offer. Danny's: `there's only room for one of you on the thumbnail`. Zoe's: `he already asked if he could leave without you`. Neither is true. Nothing tells them to share it | **Idle:** candles burn down slowly
- **Solo fallback:** c5.04 | **CP:** no | **Min:** 2.5 | **Cut:** 0.1

### co4.03_wait_or_run
- **Where:** `main_doors` | **Do:** both crank, then choose in secret: `Wait` / `Run` | **Objective:** "Open the door"
- **Done:** both locked in, 20 s | **Enemy:** Peeky, walking | **Light:** dawn | **Sound:** ratchet, one breath each
- **Expect → counter:** voice chat goes very quiet, or very loud | **Idle:** no choice counts as `Wait`
- **Wait / Wait:** both leave. The card is blank. They laugh about it in the parking lot. (The footage in co4.04 is then the server copy of the live stream; the file name on screen says so.)
- **Run / Wait:** the runner goes viral. The waiter gets plinth 8
- **Run / Run:** the door opens back into the mall, once. They choose again, this time knowing. A second Run / Run gives both *The Red Light*
- **Solo fallback:** the choice is `Wait for Zoe` / `Go` | **CP:** yes | **Min:** 2.5 | **Cut:** 0.4

### co4.04_there_is_no_we
- **Where:** evidence player | **Do:** scrub footage; each client sees a **different** file | **Objective:** "Item 1: memory card"
- **Done:** clip ends | **Enemy:** none | **Light:** UI | **Sound:** one officer
- **Expect → counter:** "You keep saying 'we.' There's one person on this footage." Danny's player sees only Danny; Zoe's sees only Zoe. Then they compare | **Idle:** auto-advances
- **Solo fallback:** same | **CP:** no | **Min:** 2.0 | **Cut:** 0.8

**Act 4: 10.5 min**

**Co-op total: 50.5 min.** Canon stays intact: maybe there was never a second person

---

## 9. Lists

### 9.1 The seven tapes

| # | Label | Found | You play | Required |
|---|---|---|---|---|
| T1 | OPENING DAY | c3.03, `studio_control` | A face in the crowd. Clap | Yes |
| T2 | HOUR 9: HIGHLIGHTS | c3.04, `archive_office` | The crowd. Clap, tap, ask | Yes |
| T3 | SIGN-UPS | `c2.90`, `info_desk` | Contestant 8. Sign the sheet, wait in line, leave | No |
| T4 | MASCOT TRYOUT | `c2.91`, `play_stage` | Sam. Put on the head, make Nell laugh | No |
| T5 | LITTLE ECHO: STORE DEMO | `c4.91`, `toys_castle` | Nell. Record the doll's lines | No |
| T6 | HOUR 19: RAW | c3.10, `studio_control` | The crowd again, with clean sound | Yes |
| T7 | PEEKY CAM | `c4.90`, `loading_crates` | Sam, inside the suit. Dance | No |

Any missed T1–T6 turns up in the security office (c4.04). T7 always takes a detour past Peeky. Watched tapes can be replayed at any VCR.

**Optional beats** (not counted in the core total)

- **c2.90_tape_number_eight** (2.0 min, `info_desk` TV, during c2.04). First person in 1996. You sign on line 8; your hand writes `De—` before someone bumps the table. Ricky: "And you'll be our lucky eight!" The only thing left to do is walk out the front doors. A car horn, a woman's voice: "Hon? Dinner!"
- **c2.91_tape_mascot_tryout** (2.0 min, `play_stage`, through `d_cinema_play` after c2.09). `[Hold breath]` to stay in character, `[E] Dance`. Nell laughs until she can't breathe. "I can't see a thing in here." "You don't have to see me. I can see you."
- **c4.90_tape_inside** (4.0 min, key from `security_locker`, elevator down, `boiler_center`, `loading_crates`; open between c4.04 and c4.05; Peeky waits in the boiler room). Fogged lens, breath, muffled cheers. `[Space] Dance`. Good dancing gets louder cheers. Sam: "Listen to that, Nell. They love you." Stop for ten seconds and the cheers drop enough to hear the doll. Most people dance the whole way through
- **c4.91_tape_little_echo** (1.5 min, `toys_castle`, during c4.03). Nell records "Hello! Good luck!" in one take. The clerk says there's room for one more. "I'll save it."
- **c4.92_normal_album** (2.0 min, phone, any time with code **0614**). Home videos, Danny at seven, doing a magic show. Dad is only a voice behind the camera: "I got you, bud. Keep going." The last clip ends mid-trick. This is what "You still got me?" in c5.07 means

### 9.2 Voicemails

1. **c2.03:** "Hi, it's Mom. It's your mother. I'm not mad, I just— I made the pot roast, so. I almost did a contest at that mall once, did I ever tell you that? Your grandma made pot roast. ...Anyway. It's in the oven."
2. **c2.03:** "Me again. I was thinking about your old closet. You used to be so scared of that closet. And I'd say, don't look at it, honey. It gets bored if you don't look. ...I don't know why I thought of that. Wear your jacket."
3. **c3.01:** "It's late, so you're probably busy. I set his place, too. I know. I just do it on the fourteenth. You don't have to say anything about it."
4. **c4.01:** "Okay, I called the police. The man was very nice. He said it sounds like it's part of the show. I said it's my *son's* show, and he said, well, there you go. ...You told me not to come. So I'm not coming. I'm just up."
5. **c4.10:** *(five seconds of her laptop: his footsteps, his voice)* "...I don't really know what I'm looking at. It's mostly dark. I keep it on, though. In case you say something."

She never says the username.

### 9.3 Notes

| # | Where | Text |
|---|---|---|
| 1 | `info_desk` | **BREAKERS.** A: Bellamy's. B: Arcade. C: Cinema booth. All three or the basement stairs stay locked. Don't ask me why. *—Walt, Maint.* |
| 2 | `toys_counter` | **LITTLE ECHO!** She says whatever you whisper! Holds 3 messages. *Not a monitoring device.* |
| 3 | `cinema_projector` | If the reel runs out, just let it. Nobody's ever in here past nine. |
| 4 | `storage_bench` | **STOCK COUNT:** 60. Recount: 60. Recount: 61. Recount: 60. I'm going home. |
| 5 | `studio_audience` | **THE LIVING WINDOW: OFFICIAL RULES.** 1. Don't move. 2. Smile. 3. If you need to stop, raise your hand. *(Rule 3 is crossed out. Next to it: "looks bad on camera.")* |
| 6 | `archive_office` | **CONTESTANTS.** Seven names, seven numbers. Line 8: `De` and a torn edge. *The handwriting matches the Post-it in c0.02* |
| 7 | `archive_center` | **STUDIO AUDIENCE, ROW A.** R. Kowalski. Deb (from Shoes!). Tina M. Big Walt. Marcy G. Coach Phil |
| 8 | `studio_dressing` | Performer says the lenses fog up after twenty minutes and he can't see out. Told him it's a smile, not a window. |
| 9 | `security_desk` | **STAFF 1997.** ...MASCOT: position eliminated... |
| 10 | `archive_lockers` | We regret the event of the 14th. Audience response made it difficult for staff to determine when the performance had ended. *—Merryfield Guest Relations* |

### 9.4 Hidden Peeky dolls

Twelve small plush. Picking one up plays one note of the jingle; twelve complete it. They line up on Danny's shelf in c0.02. With all twelve, there's a thirteenth on the shelf that nobody picked up.

| # | Anchor | From | # | Anchor | From |
|---|---|---|---|---|---|
| D01 | `coffee_counter` | c1.01 | D07 | `boiler_valve_c` | c3.04 |
| D02 | `arcade_claw` (win it) | c1.05 | D08 | `chapel_angel` | c3.05 |
| D03 | `restroom_stall` | c2.04 | D09 | `generator_panel` | c3.08 |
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

After a big one, Danny says: "...Okay. That was a good one." Then, quieter: "That was a good one, right?" The chapel, T6 and voicemail 5 can't be filmed.

### 9.6 Checkpoints

Save id = beat id. Autosave is silent. Every `Setup` must rebuild the full state from that beat alone. *Lost* uses every second one within a chapter, starting with the first.

| Chapter | Checkpoints |
|---|---|
| 0 | `c0.02_refresh` |
| 1 | `c1.01_intro_takes`, `c1.07_dinners_ready`, `c1.08_closing_time`, `c1.09_mall_is_yours` |
| 2 | `c2.01_first_person`, `c2.04_good_luck_doll`, `c2.05_bellamys_three_wires`, `c2.06_under_the_lamp`, `c2.07_arcade_noise`, `c2.09_nothing_happens`, `c2.10_music_is_on` |
| 3 | `c3.01_light_is_looking`, `c3.02_sixty_one`, `c3.03_tape_opening_day`, `c3.05_chapel`, `c3.07_generator`, `c3.09_nells_window`, `c3.10_tape_the_line` |
| 4 | `c4.01_night_lock`, `c4.02_tv_wall`, `c4.04_security_office`, `c4.06_walk_it_from_memory`, `c4.07_help_arrives`, `c4.08_credits`, `c4.10_unique_viewers` |
| 5 | `c5.01_the_crank`, `c5.02_the_loop`, `c5.04_quiet`, `c5.05_eight_plinths`, `c5.07_the_door` |
| Co-op | `co1.01_who_goes_first`, `co1.03_one_booth`, `co2.01_bait_and_switch`, `co2.02_two_versions`, `co3.01_control_room`, `co3.03_double_pose`, `co4.01_tandem`, `co4.03_wait_or_run` |

### 9.7 Time budget

| Part | Play min | Of which no control |
|---|---|---|
| Chapter 0 | 5.0 | 0.6 |
| Chapter 1 (two bits) | 25.5 | 3.8 |
| Chapter 2 | 32.5 | 0.9 |
| Chapter 3 | 35.5 | 1.7 |
| Chapter 4 | 34.5 | 2.0 |
| Chapter 5 | 15.0 | 1.3 |
| One ending (typical) | 2.5 | 0.8 |
| Epilogue | 2.0 | 0.5 |
| **Core first run** | **152.5** | **11.6** |
| All optional content (two more bits, five optional beats) | +16.0 | +1.0 |
| Co-op, separate | 50.5 | 3.1 |

A first-run player who does one extra bit and two optional beats lands near 159 minutes. If playtests come in short, do **not** add fetch steps or re-break repairs. Lengthen c2.09, c3.02 or c4.09, in that order. If they come in long, cut c4.03 first, then c3.11.

### 9.8 Other modes

- **Speedrun:** cuts every `Cut` minute, c0.02, c0.03, c4.09 and the epilogue. Voicemails play while you move. Tapes T1, T2 and T6 become their 10 s skip version. Splits at every checkpoint.
- **Streamer Mode:** real chat replaces the fake crowd, and `user_4471829` stays. While Peeky is on screen, messages containing "look" or his name feed him, scaled per viewer so a 10-viewer channel works. Death screen: "Killed by 214 people watching." Name and slur filter, delay setting, off switch. Votes can never interrupt c3.05, c3.10, c4.09 or c4.10.
