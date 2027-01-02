# Writing a chapter

For whoever writes or changes a scene, an ending or a death. All chapters, the five endings and the eight deaths are written (state: `integration-notes.md`). Everything named here exists; a test compares this page with the code (`Tests/EditMode/Story/ChapterTests.cs`). What a scene must do is in `docs/tasarim`; when two documents differ: `00-decisions.md`, then `17`, `14`, `16`, then the older ones.

## 1. Your files

| You write | File | Class |
|---|---|---|
| a chapter | `game/Assets/OneWatching/Story/Chapters/Ch<n>.cs`, more parts as `Ch<n>.<What>.cs` | `sealed partial class Ch<n> : Chapter`, `Id = "ch<n>"`, `Order = n` |
| the endings of a chapter 5 window | `Story/Chapters/Endings.<Name>.cs` | one `Chapter` per file, `Order` 10 and up, beats `end.3_number_eight` ... |
| the two officers | `Story/Chapters/Epilogue.cs` | `Order` 20, beat `ep.*` as `StoryRunner.Epilogue` names it |
| the night for two | `Story/Coop/CoopNight1.cs`, `2`, `3` | `Order` 101, 102, 103; beats `co1.`, `co2.`, `co3.`, each a `PairBeat` (section 5b) |
| a death | `Story/Deaths/Death<n>.cs` | `sealed class Death<n> : DeathScene` |

- Nothing has to be registered. Chapters and deaths are found by their class.
- One author per file. If two share a chapter, one holds the list `Beats()`, the other fills static methods in a part file.
- Lines: only the line file of your chapter (`StreamingAssets/lines/ch2.json` ...). Never the same id in two files: the game would not start. Ids are never renamed.
- Everything else is read only: a missing place, door, hiding place or lamp is asked for in the mall plan, not invented in a scene. A sound or a prop that does not exist yet is called by its name all the same; the game warns once and goes on.
- Style: English, comments say why. No class from another area: only `StoryContext c` and what hangs on `G`.

## 2. How the night runs

`Beat` in this order: checkpoint is saved → the building goes into its step (doors, grilles, ladders, lamps of `layout.json`, "steps") → `Already` → `Setup` → `Run` → `End`.

- **`Setup` builds everything the scene starts from.** After a death and after Continue nothing before it has run (`c.Loading`). Start with `c.Stage(new Stage { ... })`.
- **`Run` plays it.** It may be stopped at any `await`: death, quit, jump. Never catch `OperationCanceledException`. Undo what you changed with `c.OnLeave(...)` or `using`.
- **`End` always runs** when the scene is left on purpose (also skipped by a speedrun): flags later scenes need.
- **`Assume`** says which flags a scene leaves behind for somebody who starts the game after it. Panels need nothing there, the plan knows them.
- **`Checkpoint = true`** exactly for the ids in `Beats.Checkpoints`. In "Lost" only every second one is kept.
- Main line: the next beat of the list. `c.Next = "c4.09"` or `c.Jump("c4.09")` goes elsewhere. Beats `x.9y`, `end.*`, `ep.*` and ids with a letter (`c1.07b`) are only reached by name.
- The order of the list is the order of the plan (`c2.21` comes before `c2.02`), not of the numbers.
- **What survives a death:** counters, habits, what he has read and seen. Everything else goes back to the checkpoint. `c.Set` is taken back, `c.Keep` stays. Things, panels, engine, dial, sections and hiding places go back by themselves.
- A scene that throws is started once more, then left behind. The bot stops with an error; the player should never see it.

**Never**
- `Doors =` in a night beat. The doors of every beat stand in `layout.json`.
- `Time.timeScale`, `WaitForSeconds`, own `Update`. Time is `c.Wait`, `c.Dt`, `c.Now`.
- a panel, fuse, engine, shutter or thing with a prompt of your own. It is there already; ask for the fact.
- a sentence or a sound at a door that is not part of the scene. A locked door has no prompt.
- `HidingIn != null` as "nobody sees him": ask `G.Player.VisibleFrom(eye)`.
- a lamp, a colour or fog of your own. The light of every beat stands in `lighting.json` (below, "Light").
- a second trick of the same kind. `02-beat-sheet.md` has one table for hands on glass, faces, phones, lamps, hiding places: look there first.
- two scenes that wait for the same voice. `c.TrySay` only speaks into silence, `c.Say` waits its turn.
- a kept part of `G.Run` (`var p = G.Run.Panels`): after a load it is another one.

## 3. One complete scene

It is compiled with the tests as `Tests/EditMode/Story/ExampleChapter.cs`. In your own file the namespace is `OneWatching`. Whoever writes chapter 2 may take it over.

```csharp
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The example of docs/tech/story-authoring.md. It is compiled with the tests so that the guide cannot go out of date; the game only plays chapters of its own story assembly.</summary>
    public sealed class ExampleChapter : Chapter
    {
        public override string Id => "example"; public override int Order => 99;
        const string Shop = "bellamys", Copy = "bell_copy", Seen = "seen_bell_copy";

        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat
            {
                Id = "c2.05_bellamys_three_wires", Checkpoint = true,
                Already = c => G.Run != null && G.Run.Panels.Done(NightPanels.A), // he has repaired it before anybody asked him to
                Setup = LightSetup, Run = Light,
                Assume = c => c.Keep(Seen, true) // whoever starts the game behind this scene has met it
            };
        }

        /// <summary>The state the scene begins in. It has to be complete: after a death and after Continue nothing else has run (c.Loading).</summary>
        static void LightSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "bellamys_door", Light = LightPreset.Blackout, Music = MusicState.Unease, Viewers = 212 });
            c.Allow();
        }

        static async Awaitable Light(StoryContext c)
        {
            c.Objective("c2_05_ui_01", NightPanels.A, "c2_05_ui_01_hint");
            c.SideRoom("svc_g_n"); // the dark rear corridor: nobody sends him there
            c.Beside(async b => { await b.Until(() => b.Room == Shop); b.TrySay("c2_05_danny_07"); await b.Wait(3f); b.TrySay("c2_05_danny_01"); });

            if (!c.Early) using (c.BesideUntil(WhileHeWorks)) await c.Panel(NightPanels.A);
            c.Done();

            // the light is on. He turns round
            var it = Arrange(c); if (it != null) await Meet(c, it);
            await Leave(c);
        }

        /// <summary>During the first wire nothing moves at all. Then a hanger swings.</summary>
        static async Awaitable WhileHeWorks(StoryContext c)
        {
            int wires = 0; void Step(MinigameKind kind, int i, int of) { if (kind == MinigameKind.Wires) wires = i; }
            Ev.MinigameStep += Step;
            try
            {
                await c.Until(() => wires >= 1); await c.Say("c2_05_danny_02"); Vector3 rack = StoryContext.Up("bellamys_center", 1.5f); c.Sfx("cloth_move", rack); c.Caption("c2_05_cap_01", rack); await c.Wait(1.2f); await c.Say("c2_05_danny_03");
                await c.Until(() => wires >= 2); await c.Say("c2_05_danny_04");
            }
            finally { Ev.MinigameStep -= Step; }
        }

        /// <summary>One moment, five versions. The answer is the same for the whole night, also after a death.</summary>
        static IMannequin Arrange(StoryContext c)
        {
            if (G.Enemies == null || G.Player == null || !G.Player.Transform) return null;
            string how = c.Version("3"); if (how == "hide+" && G.Enemies.FillHide("hide_rack_2") is { } inside) { c.OnLeave(() => G.Enemies?.Despawn(inside.Id)); return inside; }
            var door = StoryContext.At("bellamys_door"); Vector3 beside = c.Me + Vector3.ClampMagnitude(StoryContext.Pos("bellamys_center") - c.Me, 1.6f), at = how == "hide-" ? door.Pos : beside; Vector3 d = c.Me - at;
            var it = G.Enemies.SpawnMannequin(Copy, at, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, how switch { "look+" => "look", "hide-" => "run", "show+" => "film", _ => "crouch" }); c.OnLeave(() => G.Enemies?.Despawn(Copy)); return it;
        }

        static async Awaitable Meet(StoryContext c, IMannequin it)
        {
            it.State = MannequinState.Prop; Vector3 Face() => it.Transform ? it.Transform.position + Vector3.up * 1.2f : c.Me;
            c.Clip("N02", Face); // worth filming: time, money and night_clips are counted by themselves
            await c.LookAt(Face(), .3f, 25f, 12f); await c.Say("c2_05_danny_05"); c.Keep(Seen, true); c.Chat("c2_05_chat_01"); await c.Say("c2_05_danny_06");
            if (it.Id == Copy) it.State = MannequinState.Hunting; // it comes when nobody looks. That it cannot kill him in this beat is in layout.json ("no_kill")
        }

        /// <summary>Three ways out, and all of them count. The bot takes the first one.</summary>
        static async Awaitable Leave(StoryContext c)
        {
            using (c.Goal("goto", "bellamys_door", StoryContext.Pos("bellamys_door"), 1.5f)) await c.Until(() => c.Room != "" && c.Room != Shop && c.Room != "fitting" && G.Player?.HidingIn == null);
        }
    }
}
```

What it shows: a goal with a hint, a side room that tells something about him, work that may be done already, something that happens during the work, one moment in five versions, a film spot, a figure that leaves with the scene, three ways out.

**A long scene keeps how far he came.** `c.Reached(key, value)` keeps a value over a death and writes it into the save at once, without a new checkpoint. `Setup` and `Run` read it with `c.Get(key, 0)` when `c.Loading` is set and go on from there (`Ch5.Loop`, `Ch4b.House`, `Ch5.Door`).

## 4. The words of `c`

**Waiting.** `c.Wait(2f)`, `c.Wait(5f, 9f)` (thrown from the seed of the night), `c.Until(() => ..., timeout)` (false = time ran out), `c.Sustain`, `c.Idle(5f)`, `c.LookAt(point)`, `c.LookAway(...)`, `c.EnterRoom("studio_1996")`, `c.Go("anchor")`. Side by side: `c.Together(...)` waits for all, `c.Race(...)` for the first, `c.Beside(...)` runs until the scene is left, `c.BesideUntil(...)` until disposed, `c.Timeline(...)`. Inside a part use the context it gets, never the outer `c`.

**Every wait for the player needs a goal,** or the bot stands still for 180 seconds and the build fails. The calls of this chapter bring one along. For your own `Until`: `using (c.Goal("goto", "anchor", point, 1.5f))`. Kinds: `goto`, `interact`, `hold`, `look`, `look_away`, `hide`, `breathe`, `press`, `choose`, `minigame`, `wait`.

**Talking.** `c.Say(id)`, `c.Talk(...)`, `c.TrySay(id)` (only into silence), `c.Interrupt(id)`, `c.Bark(pool)`, `c.Caption(id, at)`. Stream: `c.Viewers(n, seconds)`, `c.Chat(id)`, `c.ChatAt(...)`, `c.ChatLater(id, s)`, `c.Feed(pools)`. Goal of the scene: `c.Objective(id, at, hint)`, `c.Done()`; his list: `c.HandList("task_a", "-task_b", "+task_c")` ("-" struck, "+" squeezed in later).

**Using.** `c.Spot(id, anchor, prompt, used, hold)` and `c.Use(spot)`, `c.Interact(id, anchor, prompt)`, `c.Pick(item, prop, anchor, prompt)`, `c.Verb(...)`, `c.Choose(options)`, `c.Fix(kind, anchor)` for a repair that is not one of the night's panels. `NeedsHands = true` on a spot: no prompt while he carries something with both hands. Never write "you cannot": what does not work has no prompt.

**Picture and sound.** `c.Stage`, `c.Light(preset)`, `c.Power(zones, value)`, `c.Flicker(zone, s)`, `c.Sfx(name, at)`, `c.LoopAt(...)`, `c.Music(state)`, `c.Mute(amount)`, `c.Fade`, `c.Shot(from, to)`, `c.EndShot()`, `c.Glance(at)`, `c.Cutscene(body, end)`. Night is first person: `ViewMode.First` is the default of `Stage`. A part without control is short, can be skipped, and leaves the same state (`end`). `c.Freeze(reason, play: true)` when he still plays while the story holds his body.

**Light.** `lighting.json` says for every beat which lamps burn, how strong, in what colour, and how the air is. It is made by `tools/blender/lighting/make.py` and checked by `check.py`; never edit it by hand. When a beat starts, its light starts with it. A scene may only move what is there:

```csharp
if (G.World.Lamp("portrait_key") is { } l) l.Intensity = .4f; // share of what the plan gives it, 0 to 1. null: no such lamp in this beat
G.World.FacingGlass("a", "b");               // two mirrors that show each other: one sees his own back. null, null lets go
G.World.LightAs("c4.08");                    // the light of another beat, for a scene that has two halves
PlanLamps.Set("sc_1 sc_2", 0f);              // several by name
PlanLamps.Sink(c, "studio_key", 1f, .2f, 6f); // slowly, beside the scene
```

What `Setup` changes is gone with the next beat: every beat finds its lamps as the plan has them. So change them in `Setup` (it also runs after a load), never in `Assume`. A lamp with `follow` goes with something: `carry:<prop>` or `actor:player`. A lamp that somebody has switched off at the wall stays off. `Cfg.BloodReduced` is the setting for blood; `Blood` reads it by itself.

**Things** (`items` in `layout.json`). Each hangs on its hook, lies somewhere, or is with him. What he leaves lying is back on its hook after 90 seconds, or at the place where it is needed.

```csharp
await c.Fetch("winding_handle");            // from the hook, the floor, or he has it already
c.HasWith("winding_handle fuel_can");       // Setup or Assume of a scene that starts with them
G.Things?.Need("fuel_can", "generator_door"); // it is put back here if the hook is further away
G.Things?.Hook("winding_handle", "info_hook"); // another hook from now on
G.Things?.Take("windup_mouse");             // used up
```

What has a use of its own (map, chalk, walkie, doll, toy) works without you. `G.Player.Held` is what he has in his hand; `G.Player.Hold(null)` puts it away.

**Panels, engine, shutter, console.** All of them always work, also hours too early. A beat waits for the fact, and `await` returns at once when it is true.

```csharp
await c.Panel(NightPanels.B);               // first time the repair, later one push
c.SwitchOff(NightPanels.A, "peeky");        // a hand undoes it
bool again = G.Run != null && G.Run.Panels.OnAgain(NightPanels.A, "c4.05"); // on again after that beat
await c.PullConsoleFuse();                  // from now on nobody presses DOWN
await c.PullFuse(NightPanels.StageLights, "studio_control");
await c.StartEngine(what => { if (what == "engine_wedge") c.TrySay("c3_07_danny_04"); });
c.Dial(0f, true);                           // Setup at the front doors before c5.01: it slips back
c.Dial(0f, false, ShutterDial.FirstLight);  // Setup of c5.01
c.Dial(ShutterDial.FirstLight, false);      // Setup of c5.07
await c.WindShutter(ShutterDial.FirstLight); // turns on the dial, one time round is one turn
await c.HoldUp(2);                          // UP, and it has come down on him twice
await c.MotorUp();                          // UP, and it stays
c.StripMotor();                             // motor in pieces, dial at 0, handle on its hook
await c.Wind("d_toys");                     // a shop grille with the handle; false = down
await c.ChooseSections();                   // two of the four on the console
if (c.Lit("WEST")) c.Chat("c4_04_chat_01"); // that camera sees something
```

Work done before its scene: `Already = c => G.Run.Panels.Done(NightPanels.A)`, then `if (!c.Early)` around the work. The scene is played all the same.

In a mall without the plan of the night (`steps` missing in `layout.json`) all of this returns at once with one warning.

**Hiding.** Where and how is his business. `c.HideIn(id)` waits for one place, `G.Player.HidingIn`, `HideFamily`, `HideSeconds`, `Cover` tell the rest. `HidePlaces.Mark(id)` hangs the card OCCUPIED outside: nobody looks in, it does not count. `HidePlaces.Occupy(id, who)`: taken. `G.Enemies.FillHide(id)` puts a figure in. `HideTwins.At(G.Run.Hides, G.Layout)` is the twin of his favourite place (`c4.21`). `G.World.HideThing(id)` is the object of a place that he can shift.

**The two of them.** `G.Enemies.Peeky`: `Appear(pos, yaw, state)`, `Vanish()`, `State`, `Lethal`, `Care(deed, at, seconds)`, `Occupy(place)`, `HandOut`, `LeadTo(p)`, `ReverseGaze(subject)`. Ask `G.Enemies.MayAppear(at)` before he turns up unasked. Figures: `G.Enemies.SpawnMannequin(id, pos, yaw, pose)`, then `State = Prop / Stalker / Hunting`; take them away in `c.OnLeave` unless they stay. A full house: `SeatFigures`, `SeatedWatch`, `c.Reels(...)` for the dark frames. New deeds of `Care`: "sew" (sits and mends what he wears; `Ev.PeekyDid` says "dressed" when he gets up) and "mop". Something moved behind his back: `MoveTheShop(source, target)` (false while one of the places is seen: try again later).
- Appear only where he does not look and not within 8 s after a checkpoint. A hunter needs a way: he does not climb ladders, but he lifts a grille he can get his hand under.
- Beats in "no_kill" of `layout.json` (c2.05, c2.06, c2.22) cannot kill, whatever you set.
- Every hunt ends: by distance, by hiding, by a door, by time. If your scene waits for the end of one, wait with a timeout and call `G.Enemies.CalmAll()`.

**What counts.** Only what `counts` in `endings.json` lists counts, once per chance.

```csharp
c.Refuse();                                 // he meant not to obey. Never for a slip or a catch
c.Return("c3.08");                          // he went back for somebody
c.LetIn();                                  // only the call of c1.07
c.TakeHerAlong();                           // the doll; later c.SheIsWithHim
c.Extras("toys", spotA, spotB);             // things nobody asked him to touch
c.SideRoom("wc_g_women");                   // a room beside the way
c.Probe("album");                           // the same, said by the scene
if (c.Count(NightCounters.Answers) >= 3) c.TrySay("c4_10_danny_05");
switch (c.Version("8")) { case "look+": break; default: break; } // slot of mind.json; "neutral" must be a full scene
```

`c.Clip(id, where, half, range, from)`: with `from` he has to stand there and not only look there (the chapel door of N06). Film spots (`c.Clip`), her questions and voicemails with `counts: true`, hiding, poses and looks note themselves.

**His phone.** `c.Question("c2_07_chat_01")` can be answered; what follows runs by itself, also in the next scene. Its lines: `c2_07_reply_01` (his), `c2_07_reply_chat_01` (hers). `c.FromHer(id)` is never lost, `c.Aside(id)` is dropped when the story is near. Before any line of her voice: `await c.MomMaySpeak()`. `await c.Voicemail(3, counts: true)`. `c.Answering`: do not end the scene now (always false against the clock). `c.Signal`, `c.Call(...)`, `c.EndCall()`, `c.Write(...)`, `c.Delivered(4, 41)`, `c.Typing(3f)`, or `c.Typing(3f, id)` when she writes a line and takes it back. `G.Player.LowerLight(2f)` while his thumb writes.

**What goes through the whole night** and is built by one call in every `Setup`, so that a load finds it:

| call | what | where |
|---|---|---|
| `Ch1.Stars(c)` | the two gold stars of the afternoon, wherever he put them | every night beat |
| `Reels.Offer(c)` | the tapes he may watch later, and the machine for them | c4.01 to c5.21 |
| `Ch3.Keeps` | what he has moved below: candle, angel, ticks of chalk | chapters 3 and 5 |
| `ClosetClock.Open(...)` | when Number Three goes his round. The clock only runs while he is on his feet; a tape stops it (`StoryState.Reel`) | asked by the runner |
| `Glimpses` | something that watches in secret, `18-glimpses.md` | runs beside the scenes. A scene that needs him says `Appear` and has him |

**The last hour.** `await c.NightText(...)` in c4.10 returns "stage", "come" or "fine"; `await c.LateWhileWalking()` for speedruns; `await c.Plinth(cue)` in c5.05 returns "stays", "down", "gone", or "come", "doll", "no" when it is not offered; `c.TakeHand()` in c5.06. The ending is chosen by the runner when c5.05, c5.06 and c5.07 are over: never jump to one yourself.

**Against the clock and with an audience.** `c.Speedrun` is true while a speedrun is on, and false again when he watches the ending after the card. A beat is never jumped over: enter it, shorten it, end it, and leave the same flags; where little is left, put the short form into a method of its own (`Ch1.Brief.cs`) and branch in the first line. A part he only has to stand through runs four times as fast by itself; `await c.Stand(2f)` is a wait that must not. Dice only from the seed: `c.Roll("topic", min, max)`, never `Random` in a chapter. The seed may move a moment or a sound, never a place he has to walk to. `await c.ByHand()` belongs behind the last deed that decides the ending (turn 140, second 30, the hand held): the clock stops there and the card comes. `c.Vote("tw_q_x", new[] { "tw_o_a", "tw_o_b" }, (b, n) => ...)` asks the chat of a streamer for 20 seconds; nothing may depend on it, it does nothing without a stream, and only in the beats of `VoteTally.Allowed`.

**An ending** is a beat with the id of `scene` in `endings.json`. When it is over, the run counts, the credits run, the officers come (or not), then the menu. `c.CreditsOver(picture)` instead of black; `await c.Officers()` only in *The Red Light*. No `QuitToMenu` in a scene.

**Two players.** The night for two has its own kind of beat: section 5b. In any scene: the host decides about enemies, things and doors, the other machine is told by itself; `spot.Only = CoopRole.Zoe` shows a prompt to one of them, `Side.Pick(a, b)`, `Side.Line(id)`; when the partner has a thing, `c.Fetch` returns: ask `G.Things.Where(id) == ThingAt.Other`.

## 5. A death

`layout.json`, "deaths", says which of the eight belongs to which room. Yours is played when its class exists; until then the hug or the grab of the enemies is shown.

```csharp
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The death of docs/tech/story-authoring.md: the shape of number 2, the tape measure. The game only plays deaths of its own story assembly.</summary>
    public sealed class ExampleDeath : DeathScene
    {
        public override string Id => "2"; public override float Seconds => 7f;

        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            var he = G.Enemies?.Peeky; if (he == null || G.Player == null) return;
            // where the plan wants it: the cut has carried him there. Without a place it happens where he stands
            Vector3 floor = d.At != null ? d.At.Pos : c.Me, eye = floor + Vector3.up * 1.55f, front = d.At != null ? d.At.Forward : Vector3.ProjectOnPlane(G.Player.LookDir, Vector3.up); front = front.sqrMagnitude < .01f ? Vector3.forward : front.normalized;
            he.Appear(floor + front * .75f, Quaternion.LookRotation(-front).eulerAngles.y); c.Shot(eye, eye + front + Vector3.up * .1f);

            if (d.Brief) { c.Sfx("peeky_squeeze", eye); await c.Wait(1.3f); return; } // he knows it by now

            he.Touch("chin", 2f); c.Sfx("cloth_move", eye); await c.Wait(2.2f);
            he.Touch("none"); he.SetPose("head_turn", .4f); c.Sfx("cloth_move", eye); await c.Wait(1.8f); // reads the number, shakes his head (the tape itself is a sound still to be made)
            if (!d.Reduced) { c.Sfx("peeky_squeeze", eye); await c.Wait(1.6f); }
        }
    }
}
```

He is dead, the scene has stopped, everybody else stands still (`G.Enemies.Still`), the camera is yours. Full once per run, then a second and a half (`d.Brief`). It is cut at `Seconds`; [Skip] works after two. The last picture stands until it is black, so do not clean up. The page after it shows a small picture, except in c3.09, in c4.07 and after the last run (`DeathPlan.Plain`). A mannequin only holds him until the other one comes. Change nothing of the night. `d.Reduced`: same scene, cut earlier, dark stains.

## 5b. A scene for two

Rules and reasons: `16-two-player-and-modes.md`, 1.2 and 1.7. One author per file: stretch 1, 2 and 3 can be written at the same time, nothing is shared but what is on this page. The code is `Story/Engine/PairBeat.cs`; the state, the work and carrying are in `Core/Duo/`, without engine objects, so that tests can play them.

```csharp
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The scene for two of docs/tech/story-authoring.md, compiled with the tests like the other examples: the hoist in its plainest form. The game only plays chapters of its own story assembly.</summary>
    public sealed class ExamplePair : Chapter
    {
        public override string Id => "example_pair"; public override int Order => 199;
        const string Wound = "hoist_back"; // a number of the night: it is saved, sent and compared by itself

        public override IEnumerable<Beat> Beats()
        {
            yield return new PairBeat
            {
                Id = "co2.06_how_heavy", Checkpoint = true, Building = "c3.08", Setup = Hoist,
                Steps = new[]
                {
                    // 0: one of them upstairs, one at the wheel. No work yet, so somebody has to say when it is over
                    new PairStep { Goal = "co2_06_ui_01", Over = c => c.Near("dock_hoist", 2.5f) || c.Near("food_center", 6f) },
                    // 1: the work. Either may take either place; whoever is alone gets the other half done for him
                    new PairStep
                    {
                        Goal = "co2_06_ui_01", Job = night => new PairJob("hoist", 3, 11f, refusals: night.Refusals), FirstAt = "dock_hoist", SecondAt = "food_center", SecondDoes = "co2_06_ui_02",
                        Danny = c => Heavier(c, "co2_06_danny_02"), Zoe = c => Heavier(c, "co2_06_zoe_02"),
                        Cue = (c, cue) => { if ((cue & JobCue.Step) != 0) c.Sfx("mg_ratchet", StoryContext.Up("dock_hoist", 1.2f)); },
                        Done = (c, night) => night.Put("drum", new ThingPlace(StoryContext.Pos("food_center")))
                    }
                }
            };
        }

        /// <summary>Both machines, at any step, from nothing: after Continue, after a line that broke, after a friend who comes back in the middle.</summary>
        static void Hoist(StoryContext c, int step)
        {
            c.Stage(new Stage { Light = LightPreset.Blackout, Music = MusicState.Unease }); c.Allow();
            if (step == 0 && c.Decides) c.Two.Set(Wound, 0); // written where it is decided, and nowhere else
        }

        /// <summary>What one of them says. It runs on his machine only and ends with the step.</summary>
        static async Awaitable Heavier(StoryContext c, string line)
        {
            if (CoopTalk.On || !c.Near("dock_hoist", 2.5f)) return; // they are on a call: this is theirs to say
            await c.Until(() => c.Two.Job is { Step: >= 2 }); await c.Say(line);
        }
    }
}
```

- **Both machines play the same code.** One of them decides (`c.Decides`): the host, or whoever is alone. The steps are moved on for you and are saved on both machines at once. Never ask `IsHost`.
- **`c.Two` is everything that lasts:** `Set`, `Num`, `Is` (small whole numbers, 40 of them), `Put`, `Thing`, `Forget` (10 things), `Rest` (the anchor where they last slept or sat: whoever is finished wakes there), `Marked`, `Cut`, `Sits`. Written only where `c.Decides`, or in `Done`. `c.Set` and fields of the class stay on one machine and are not there after a way back.
- **`Setup(c, step)` builds the place from `c.Two` and the step, and from nothing else.** `step` goes from 0 to `Steps.Length`. A step that changes the room says so twice: in `Enter`, for those who are there, and in `Setup`, for those who come later. `Enter` is called again after every way back.
- **A step** is over when its `Job` is finished, or, without one, when `Over` says so. `Over` is asked only where it is decided; it may look at both (`G.Coop.PartnerInfo`), and must be possible for one alone (`G.Coop.Solo`).
- **A `Job`** is `new PairJob(id, steps, seconds for a step, kind, thing, refusals: night.Refusals)`. The id is different for every job of the night. Two places (`FirstAt`, `SecondAt`, or points); [Interact] held is work. `Halves = true`: the first place is Danny's and the second Zoe's. The figure that steps in when a friend is gone or will not help, the key thing that goes back (`Thing`), and that nobody can lock the other out, are done for you. `Way` makes it carrying: `kind` is `JobKind.Carry`, `Way` returns the direction to the goal from here. `Near` says that he is close: fear is not refusal.
- **`Cue`** is for pictures and sounds, on both machines, the guest a moment later: `Step`, `Done`, `Undone`, `Helper`, `HelperGone`, `ThingBack`. Change no state in it.
- **`Danny` and `Zoe`** run on the machine of that one, beside the work, and end with the step. Nothing may wait for them. Barks ask `CoopTalk.On` first: two who are on a call do the talking themselves.
- **Heavy things.** `PairCarry` gives the way of the thing for a frame (`Tick`, where it is decided), what the arms do to the own body (`Pull`, handed to `G.Player.Pull`) and where this machine draws it (`Draw`). A friend's wish to walk is `G.Coop.PartnerInfo.Wish`, the own one `G.Coop.MyWish`.
- **He** follows the four eyes by himself as soon as both play and he is in `Lurk`, `Approach`, `Caring`, `Chase` or `Search`. In `Display` he is a part of the room. `G.Coop.PeekyPhase` and `G.Coop.PeekyFaces` say what he does. Nobody is killed: `G.Player.Die` makes somebody ready, the friend's hand frees him.
- **The number** in the corner counts eyes from the moment you write `c.Two.Set("number", 1)`: when the lights go out.
- **Never:** a picture, sound or text that is true on one machine and false on the other. The game does not lie to two people about each other.
- **Both on one machine,** each with an automatic player: `-duo host` and `-duo join`, see `integration-notes.md`.

## 6. Both malls

As long as `StreamingAssets/layout.json` has 35 rooms and no "steps", the mall of the game is the small one without a plan of the night; the large one (`tools/world/layout_next.json`, 77 rooms, steps, things, circuits, deaths) replaces it. Chapters 2 to 5 are written for the large one: start with `-layout <file>`, or `OW_LAYOUT=<file>` for the play tests. `StoryContext.Pos("...")` warns once and gives the origin when a place is missing. Ids that moved have an alias in the file. Ask with `G.Layout.Has(id)` only where a scene must also run in the small one (chapters 0 and 1).

## 7. Before you hand it over

```bash
export TYPECHECK_OUT=/tmp/ow-typecheck
tools/dev/typecheck.sh Core World Player Characters Minigames UI Audio Story Net Modes Editor Tests   # the first time; every line ends in "ok"
tools/dev/typecheck.sh Story Tests               # after that
python3 tools/story/check_lines.py               # must end in "0 wrong"
OW_LAYOUT=tools/world/layout_next.json python3 tools/story/check_refs.py   # places, props, sounds, lines nobody uses. Without OW_LAYOUT it takes the layout.json of the game
python3 tools/story/simulate.py --check           # every state of the counters has exactly one ending
```

Tests that watch you: every line id you use exists, every beat is in the order of the plan, checkpoints are those of the list, no night beat sets doors, endings have their scene id. In a build:

```bash
<game> -autoplay -speed 4 -mute -wipe -checkpoint c2.05 -until c2.06 -logFile out.log   # 0 = got there, 2 = stuck, 3 = exception
<game> -checkpoint c5.05 -night night_refusals=2,night_text=fine                        # a prepared night; names from endings.json
<game> -checkpoint c3.02 -habits HIDE=.6,LOOK=-.4                                       # a version; -habits alone: all neutral
```

Play by hand: die in the middle and come back; quit and continue; do the work before the scene; walk away from it; hide during it; leave a tool in the wrong room; hold [Skip]; a gamepad only; reduced flicker and captions on.

**A panel that lacks something.** `NightWork.Now.Lacks[NightPanels.A] = () => text or null`, set in the Setup: as long as it gives a text, that text stands at the open box and no repair begins. Whoever presses all the same is told by `Ev.Interacted(panel + NightWork.Short)`. Forgotten after a death and with the run. Example: `Ch2.ShortWire.cs`.
**A figure that gives him time.** `IMannequin.Patience`: seconds it stands at his back, unseen, before it takes hold (.7, never less). Give a sound when it arrives, or nobody knows that there was time. Example: `AtHisBack` in `Ch2.Arcade.cs`. The look over the shoulder from any box finds whoever hunts him within 1.8 m, also beside him (`OverTheShoulder`).
