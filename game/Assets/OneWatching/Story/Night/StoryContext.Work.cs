using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The work of the night and the phone, as scenes write them (her questions, her voicemails and the text on the roof: Engine/StoryContext.Night.cs). The work itself is always there (NightWork); these wait for it, and return at once when it is done already.
    public sealed partial class StoryContext
    {
        // ---- things
        /// <summary>Waits until he has it: from the hook, from the floor, or already in the bag.</summary>
        public async Awaitable Fetch(string thing) { if (G.Things?.Def(thing) == null) { WarnOnce($"thing '{thing}' is not in layout.json"); return; } while (!G.Things.Has(thing) && G.Things.Where(thing) != ThingAt.Other) { var o = G.Things.Object(thing); using var g = Goal("interact", thing, o ? o.transform.position : G.Things.Def(thing).Pos, 1.5f); await Until(() => G.Things.Has(thing), 5f); } }
        /// <summary>For Setup: what he carries when the scene starts. A thing that is not named stays where it is.</summary>
        public void HasWith(string things) { foreach (var id in things.Split(' ', StringSplitOptions.RemoveEmptyEntries)) G.Things?.Give(id); }

        // ---- panels, fuses, engine
        /// <summary>Waits until a panel works: NightPanels.A, B, C. First time the repair, later one push.</summary>
        public Awaitable Panel(string id) => Job(id, () => G.Run == null || G.Run.Panels.On(id));
        /// <summary>For Assume: these panels work now, nobody saw how. Takes nothing away. What the plan brings back needs no call; this is for a panel a scene has switched off and on again.</summary>
        public void PanelsAre(params string[] on) { if (G.Run == null) return; foreach (var id in on) G.Run.Panels.Assume(id, true, S.Acting); }
        /// <summary>For Assume: the fuse of the console is out.</summary>
        public void ConsoleFuseIsOut() => G.Run?.Panels.Assume(NightPanels.ConsoleFuse, false, S.Acting, "player");
        /// <summary>A hand switches it off. Whoever sees it on a monitor sees the lamp go as well.</summary>
        public void SwitchOff(string panel, string who = "peeky") => G.Run?.Panels.Undo(panel, S.Acting, who);
        /// <summary>Waits until he has pulled the fuse of the console: nobody presses DOWN any more.</summary>
        public Awaitable PullConsoleFuse() => Job(NightPanels.ConsoleFuse, () => G.Run == null || !G.Run.Panels.On(NightPanels.ConsoleFuse));
        /// <summary>Any other fuse that somebody takes out with his hand, once (the stage lights of c5.05).</summary>
        public async Awaitable PullFuse(string panel, string anchor, string prompt = "th_fuse_pull", float hold = .8f) { if (G.Run != null && !G.Run.Panels.On(panel)) return; await Interact(panel, anchor, prompt, hold); SfxAt("fuse_out", anchor); G.Run?.Panels.Undo(panel, S.Acting, "player"); }
        /// <summary>Fuel, pressure, starter: waits until the engine runs. tell: "engine_fuel", "engine_bleed", "engine_valve", "engine_wedge", "engine_cranks", "engine_let_go", "engine_coughs", in the moment it happens.</summary>
        public async Awaitable StartEngine(Action<string> tell = null)
        {
            var w = NightWork.Now; if (w == null || G.Run == null || G.Run.Panels.On(NightPanels.Engine) || Asleep(NightPanels.Engine)) return; void On(string id) { if (id.StartsWith("engine_", StringComparison.Ordinal) && !(id == "engine_fuel" && w.Engine.Fuel < 1f || id == "engine_bleed" && w.Engine.Air > 0f || id == "engine_valve" && w.Engine.Pressure <= 0f)) tell?.Invoke(id); } /* a hand on it is not yet the work done */ if (tell != null) Ev.Interacted += On;
            try
            {
                while (!w.Engine.Running)
                {
                    if (w.Engine.Fuel < 1f) { if (G.Things != null && G.Things.Def(NightWork.Can) != null && G.Player?.Held != NightWork.Can) { if (!G.Things.Has(NightWork.Can)) await Fetch(NightWork.Can); else G.Player?.Hold(NightWork.Can); await Frame(); continue; } using var a = Goal("hold", "engine_fuel", Up("generator_fuel", 1.2f)); await Until(() => w.Engine.Fuel >= 1f || G.Player?.Held != NightWork.Can); }
                    else if (w.Engine.Air > 0f) { using var e = Goal("hold", "engine_bleed", w.Bleeds); await Until(() => w.Engine.Air <= 0f); }
                    else if (w.Engine.Pressure < EngineJob.Ready) { using var b = Goal("interact", "engine_valve", Up("generator_valve", 1.2f)); await Until(() => w.Engine.Pressure >= EngineJob.Ready); }
                    else { using var d = Goal("hold", "engine_starter", Up("generator_main", 1.2f)); await Until(() => w.Engine.Running || w.Engine.Wants != EngineJob.Lacks.Nothing); }
                    await Frame();
                }
            }
            finally { if (tell != null) Ev.Interacted -= On; }
        }

        // ---- shutters
        /// <summary>For Setup of every scene at the front doors. Before c5.01: Dial(0, true). c5.01: Dial(0, false, ShutterDial.FirstLight). c5.07: Dial(ShutterDial.FirstLight, false).</summary>
        public void Dial(float turns, bool slipsBack, float limit = ShutterDial.Full) => G.World?.Shutter(NightWork.FrontDoor)?.Set(turns, slipsBack, limit);
        /// <summary>Waits until the dial stands there. The handle has to be in his bag; every try before that is his own.</summary>
        public Awaitable WindShutter(float turns) { var sh = G.World?.Shutter(NightWork.FrontDoor); return Job(NightWork.GrilleSpot + NightWork.FrontDoor, () => sh == null || sh.Dial.Turns >= turns - .01f, "shutter_shaft"); }
        /// <summary>UP. Waits until the shutter has come down on him so many times (c4.01).</summary>
        public Awaitable HoldUp(int falls) { var w = NightWork.Now; return Job("shutter_up", () => w == null || w.Motor.Falls >= falls || ShutterMotor.Now(G.Run.Panels) != ShutterMotor.Can.HeldDown, NightPanels.Motor, "hold"); }
        /// <summary>UP, and this time it stays up: waits until the dial has passed so many turns (c4.08).</summary>
        public Awaitable MotorUp(float turns = ShutterDial.Full) { var sh = G.World?.Shutter(NightWork.FrontDoor); return Job("shutter_up", () => sh == null || sh.Dial.Turns >= turns, NightPanels.Motor, "hold"); }
        /// <summary>The motor lies in pieces, the steel is down, the dial is back at 0 and the handle hangs on its hook again (c4.08).</summary>
        public void StripMotor() { G.Run?.Panels.Undo(NightPanels.Motor, S.Acting, "peeky"); Dial(0f, true); G.Things?.Place(NightWork.Handle); }
        /// <summary>A shop grille with the handle, up or down. Or the chain of the dock: that goes in halves.</summary>
        public async Awaitable Wind(string door, bool up = true)
        {
            var d = G.World?.Door(door); if (d == null || G.Layout == null || !G.Layout.Doors.TryGetValue(G.Layout.Real(door), out var def)) { WarnOnce($"door '{door}' cannot be wound"); return; } bool There() => up ? def.ChainHoist ? HoistRule.Next(d.Openness * def.H, def.H) == null : d.Openness >= .85f : d.Openness < .06f;
            await Job(NightWork.GrilleSpot + def.Id, There, null, "interact", () => { foreach (var i in Interactables.All) if (i.Id == NightWork.GrilleSpot + def.Id) return i.Focus; return G.World.Door(door).Position + Vector3.up * 1.2f; }); // the handle goes in at the side, where the shaft is
        }

        // ---- the console upstairs
        /// <summary>Waits until two of the four sections are chosen. Lit(name) says whether one of them burns by now; UPPER takes a while.</summary>
        // each has its own switch, a hand's width from the next: with one place for all four the first was thrown on and off
        static Vector3 Switch(string n) { foreach (var i in Interactables.All) if (i.Id == NightWork.SectionId + n) return i.Focus; return Up("section_switches", 1.05f); }
        public async Awaitable ChooseSections() { ConsoleSections Now() => NightWork.Now?.Sections; int i = 0; OnLeave(() => NightWork.BotWants = null); while (Now() is { } s && s.All.Count >= ConsoleSections.Carries && s.Chosen.Count < ConsoleSections.Carries && i < 400) { string n = s.All[i++ % s.All.Count]; if (s.On(n)) { if (i % s.All.Count == 0) await Frame(); continue; } if (GameState.Args.Autoplay) NightWork.BotWants = n; using (Goal("interact", NightWork.SectionId + n, Switch(n))) await Until(() => Now() != s || s.Chosen.Count >= ConsoleSections.Carries || s.On(n), 20f); } NightWork.BotWants = null; }
        public bool Lit(string section) => NightWork.Now?.Sections?.Lit(section) ?? true; /** "SECTIONS: STARTING 40%" */ public string SectionDisplay => NightWork.Now?.Display;
        /// <summary>Lost, c4.06: one of his two goes dark; its switch hangs at the arcade. Returns its name, or null.</summary>
        public string SectionFails(string butNot = null) => NightWork.Now?.FaultSection(butNot);

        // ---- film and television
        /// <summary>The film between its reels, until disposed: figures turn their heads only while it is dark. dark(on, fade) sets the picture; with reduced flicker it is a slow fade.</summary>
        public IDisposable Reels(Action<bool, float> dark)
        {
            var clock = new ReelClock(Diff); void Off() { if (G.Enemies != null) G.Enemies.DarkFrame = false; } OnLeave(Off); var beside = BesideUntil(async c => { while (true) { await c.Frame(); if (!clock.Tick(c.Dt)) continue; float fade = On(Cfg.ReduceFlicker) ? .6f : .05f; dark?.Invoke(clock.Dark, fade); if (clock.Dark) { c.Sfx("projector_stop"); if (fade > .1f) await c.Wait(fade); } if (G.Enemies != null) G.Enemies.DarkFrame = clock.Dark; } });
            return new After { Do = () => { beside.Dispose(); Off(); if (clock.Dark) dark?.Invoke(false, .3f); } };
        }
        sealed class After : IDisposable { public Action Do; public void Dispose() { Do?.Invoke(); Do = null; } }
        /// <summary>A machine that is dead because of one fuse. It waits at the first place; whoever goes past finds it at the next one: the flag cart_id says at which, and the scene puts the thing there. Returns the place at which he has put a fuse in, or null when he never does and until says so.</summary>
        /// <param name="at">where the socket is; null: over the mark of the place</param>
        public async Awaitable<string> Cart(string id, string[] places, Func<bool> until = null, Func<Vector3> at = null, Action dead = null)
        {
            string key = "cart_" + id; var cart = new CartWaits(places.Length, Get(key, 0));
            using var s = new StorySpot("use_" + id, at ?? (() => Up(places[cart.At], .9f)), () => T(G.Game != null && G.Game.ItemCount("fuse") > 0 ? "th_cart_fuse" : "th_cart_dead")) { Once = false }.Add(); OnLeave(s.Dispose); int used = 0; string Place() => places[cart.At];
            while (until == null || !until())
            {
                await Frame(); if (s.Uses > used) { used = s.Uses; if (G.Game == null || G.Game.UseItem("fuse")) { cart.Used = true; Sfx("mg_fuse_in", s.Focus); return Place(); } Sfx("switch_click", s.Focus); dead?.Invoke(); }
                if (!cart.Tick((Me - Pos(Place())).magnitude, G.Player != null && (G.Player.Sees(Up(Place(), .9f), .1f) || G.Player.Sees(Up(places[Mathf.Min(cart.At + 1, places.Length - 1)], .9f), .1f)))) continue; Set(key, cart.At);
            }
            return null;
        }

        /// <summary>Nothing of the work is there in this step of this mall: nobody waits for it.</summary>
        static bool Asleep(string what) { if (NightWork.Now is { Working: true }) return false; WarnOnce($"no work of the night here, '{what}' is left out"); return true; }
        /// <summary>One piece of work: tells the bot, waits for the fact.</summary>
        async Awaitable Job(string spot, Func<bool> done, string anchor = null, string kind = "interact", Func<Vector3> at = null) { if (done() || Asleep(spot)) return; if (G.Layout == null || at == null && !G.Layout.Has(anchor ?? spot)) { WarnOnce($"no place for '{spot}'"); return; } while (!done()) { using var g = Goal(kind, spot, at != null ? at() : Up(anchor ?? spot, 1.2f), 1.6f); await Until(done, 6f); } }

        // ---- the phone
        /// <summary>His list, the only quest log: line ids in his hand. "-id" has a line through it, "+id" was squeezed in later. Without lines: an empty page.</summary>
        public void HandList(params string[] ids) { var l = new List<ListLine>(); foreach (var raw in ids) { bool struck = raw.StartsWith("-", StringComparison.Ordinal), late = raw.StartsWith("+", StringComparison.Ordinal); l.Add(new ListLine { Text = T(struck || late ? raw.Substring(1) : raw), Struck = struck, Squeezed = late }); } G.UI?.PhoneList(l); }
        public PhoneSignal Signal { get => G.UI?.Signal ?? PhoneSignal.Full; set { if (G.UI != null) G.UI.Signal = value; } }
        /// <summary>Somebody rings. "answered", "declined", "missed", or "nosignal" where nothing can ring (everywhere at night but after the roof). After "answered" the scene speaks; EndCall when it is over.</summary>
        public async Awaitable<string> Call(string who = "mom", float seconds = 25f) { if (G.UI == null) return "missed"; using var g = Goal("hold", "phone_call"); return await G.UI.Page("call", new PageArgs { Thread = new[] { who }, Seconds = seconds }, Token); }
        public void EndCall() => G.UI?.ClosePhone();
        /// <summary>A text that writes itself: any key brings the next letter, but the letters are his. steps is asked when the first letter comes, so the choice can wait until then. thread: line ids, "me:" in front of his own, "" where nobody answered. sent: after every message, 1, 2 ...</summary>
        public async Awaitable Write(Func<IReadOnlyList<WriteStep>> steps, IReadOnlyList<string> thread = null, float alone = 20f, Action<int> sent = null)
        {
            if (G.UI == null) return; var a = new PageArgs { Thread = thread, WriteAlone = alone }; a.Event = e => { if (e == "first") a.Write = steps(); else if (e.StartsWith("sent:", StringComparison.Ordinal)) sent?.Invoke(int.Parse(e.Substring(5))); }; using var g = Goal("write", "phone"); await G.UI.Page("write", a, Token);
        }
        public static WriteStep Types(string line, bool send = false, float pause = .8f) => new() { Text = T(line), Send = send, Pause = pause }; public static WriteStep Deletes(int letters, float pause = .8f) => new() { Delete = letters, Pause = pause };
        /// <summary>What hung in the network since the roof has gone out: the phone buzzes, and "Sending..." becomes "Delivered 4:41 AM" with Delivered(4, 41).</summary>
        public void Delivered(int hour, int minute) => Set("phone_delivered", (hour < 12 ? hour + 12 : hour) * 60 + minute - (hour >= 12 ? 720 : 0));
    }
}
