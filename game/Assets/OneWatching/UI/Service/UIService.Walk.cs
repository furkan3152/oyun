// The automatic player in the menus: -autoplay -walk first,settings,pages,story,practice,run,continue,again,wipe,mash
// Without -walk he begins in the mall and never sees a page. With it nothing starts by itself: every way into the game is opened the way a hand opens it, by the line that stands there, and the page has to answer.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        static bool Walks => GameState.Args.Autoplay && GameState.Args.Has("walk"); readonly List<string> wrong = new(); AutoplayBot walker; string walkAt = "";
        sealed class NoWay : Exception { public NoWay(string why) : base(why) { } }
        void Wrong(string what) { wrong.Add(walkAt + ": " + what); Debug.LogWarning($"WALK wrong, {walkAt}: {what}"); }
        void Must(bool ok, string what) { if (!ok) Wrong(what); }

        async void Walk()
        {
            walker = FindAnyObjectByType<AutoplayBot>(); var all = (GameState.Args.Str("walk") ?? "first,settings,pages,story").Split(',');
            try
            {
                foreach (var part in all)
                {
                    walkAt = part; Debug.Log("WALK " + part); if (part is not ("first" or "hurt")) await Menu();
                    switch (part)
                    {
                        case "first": await WalkFirst(); break; case "settings": await Press("ui_menu_settings"); await WalkSettings(true); break; case "pages": await WalkPages(); break; case "story": await WalkStory(); break; case "practice": await WalkClock((int)GameState.Args.Num("chapter", 2)); break; case "run": await WalkClock(0); break;
                        case "continue": { string at = (G.Game as GameState)?.SaveInfo(GameMode.Story)?.Beat; await Press("ui_menu_continue"); await InTheMall(); Must(Beats.Short(at) == Beats.Short(G.Story.CurrentBeat), $"the save stands at {at}, the night goes on at {G.Story.CurrentBeat}"); await BackToTheMenu(); break; }
                        case "hurt": { var told = await On<TellPage>(); Must(Reads(told, T.S("core_save_recovered")) || Reads(told, T.S("core_save_lost")) && G.Game is { HasSave: false }, "he is told something that is not so"); await Press("ui_tell_ok"); await Menu(); break; } // started with a damaged save
                        case "again": await WalkAgain(); break; case "wipe": await WalkWipe(); break; case "mash": await WalkMash(); break; default: Wrong("nobody knows this way"); break;
                    }
                }
            }
            catch (OperationCanceledException) { return; }
            catch (NoWay x) { Wrong(x.Message); }
            catch (Exception x) { Wrong(x.GetType().Name + " " + x.Message); Debug.LogException(x); }
            if (walker) walker.Done(wrong.Count == 0 ? 0 : 2, wrong.Count == 0 ? "walked " + string.Join(", ", all) : string.Join(" | ", wrong));
        }

        // ---- a hand, and eyes
        async Awaitable Frames(int n) { for (int i = 0; i < n; i++) await Awaitable.NextFrameAsync(destroyCancellationToken); }
        async Awaitable Until(Func<bool> what, string name, float seconds = 40f) { for (float t = 0f; !what(); t += Time.unscaledDeltaTime) { if (t > seconds) throw new NoWay($"waits in vain for {name}; on the screen: {(Top == null ? "nothing" : Top.GetType().Name)}"); if (G.Game is { InMenu: true } or { Paused: true }) walker.Alive("walk"); await Awaitable.NextFrameAsync(destroyCancellationToken); } }
        async Awaitable<P> On<P>(float seconds = 40f) where P : Page { await Until(() => Top is P, typeof(P).Name, seconds); await Frames(3); return (P)Top; }
        async Awaitable Menu() { await Until(() => Top is MainMenu { Asleep: false, Wiping: false } && G.Game is { InMenu: true, Busy: false } && !leaving, "the menu", 90f); await Until(() => fadeA < .01f, "the light in the menu"); await Frames(3); }
        static bool Reads(VisualElement e, string text) => e is Label l && l.text == text || e.Children().Any(c => Reads(c, text));
        static Item Line(Page p, string id) { string text = T.S(id); return p.Items.FirstOrDefault(i => i.Enabled && Reads(i.El, text)); }
        /// <summary>Chooses the line with these words on the page that is open.</summary>
        async Awaitable Press(string id) { var p = Top; var it = p == null ? null : Line(p, id); if (it == null) throw new NoWay($"no line \"{T.S(id)}\" on {(p == null ? "the empty screen" : p.GetType().Name)}"); walker.Alive("walk " + id); p.Focus(p.Items.IndexOf(it)); await Frames(2); p.Submit(); await Frames(4); }
        async Awaitable Back<P>() where P : Page { for (int i = 0; i < 4 && Top is not P; i++) { Top?.Cancel(); await Frames(4); } if (Top is not P) throw new NoWay("no way back to " + typeof(P).Name); }
        async Awaitable Enter(string text) { var e = await On<EntryPage>(); foreach (char c in text) e.Typed(c); await Press("ui_entry_ok"); }
        async Awaitable InTheMall() { await Until(() => G.Game is { InMenu: false, Busy: false } && G.Story?.CurrentBeat != null, "the mall", 120f); await Until(() => fadeA < .5f || G.Game.HoldBlack || G.Story.InCutscene, "the light in the mall", 60f); }
        async Awaitable Pauses() { await Until(() => CanPause, "a moment to pause in", 60f); Pause(true); await On<PausePage>(); Must(G.Game.Paused && Time.timeScale == 0f, "the world goes on behind the pause"); }
        async Awaitable BackToTheMenu() { await Pauses(); await Press("ui_pause_menu"); await On<AskPage>(); await Press("ui_pause_menu"); await Menu(); }

        // ---- the pages
        async Awaitable WalkFirst()
        {
            await Until(() => Top is WarningPage || GameState.Second && Top is TellPage, "the first page", 20f); if (Top is TellPage) { Debug.Log("WALK open already, says OK"); await Press("ui_tell_ok"); await Frames(600); return; }
            var w = await On<WarningPage>(); Must(w.Index == w.Items.Count - 1, "the way on has not got the light"); for (int i = 0; i < w.Items.Count - 1; i++) { var was = AllSettings(); w.Focus(i); w.Submit(); Must(Changed(was).Any(), $"line {i + 1} of the first page changes nothing"); w.Submit(); Must(!Changed(was).Any(), $"line {i + 1} of the first page does not go back"); }
            Must(!w.Cancel(), "the first page can be thrown away unread"); await Press("ui_warn_go"); await Menu(); Must(On(Cfg.WarningSeen), "it will ask again next time");
        }
        static Dictionary<string, float> AllSettings() => Cfg.All.ToDictionary(d => d.Key, d => G.Settings.Get(d.Key, d.Value)); static IEnumerable<string> Changed(Dictionary<string, float> was) => was.Where(k => !Mathf.Approximately(k.Value, G.Settings.Get(k.Key, k.Value))).Select(k => k.Key);
        /// <summary>Every line of every tab moves something and lets itself be moved back; the last line brings back what the game came with; what is chosen is on the disk.</summary>
        async Awaitable WalkSettings(bool whole)
        {
            var s = await On<SettingsPage>(); int rows = 0; var tabs = SettingsPage.Tabs.Where(SettingsPage.Useful).ToArray(); foreach (var tab in tabs)
            {
                Must(s.Group == tab, $"the tab {tab} does not open"); await Frames(2); if (tab == "keys") { var first = s.Items.First(i => i.Group != "tab"); s.Focus(s.Items.IndexOf(first)); s.Submit(); Must(s.Busy, "no key can be changed"); s.Cancel(); Must(!s.Busy, "it goes on waiting for a key"); }
                else for (int i = 0; i < s.Items.Count; i++)
                {
                    var it = s.Items[i]; if (it.Adjust == null) continue; rows++; var was = AllSettings(); string name = string.Join(" ", it.El.Query<Label>().ToList().Select(l => l.text)); s.Focus(i); it.Adjust(1); if (!Changed(was).Any()) it.Adjust(-1); bool size = name.StartsWith(T.S("ui_set_res_w"), StringComparison.Ordinal) && Sizes().Count == 0;
                    Must(size || Changed(was).Any(), $"\"{name}\" changes nothing"); foreach (var k in Changed(was).ToList()) G.Settings.Set(k, was[k]);
                }
                if (tab != "keys" && whole) { var d = Cfg.All.First(x => x.Group == tab && x.Key is not (Cfg.GfxPreset or Cfg.ResWidth or Cfg.ResHeight or Cfg.Brightness)); float came = d.Value; G.Settings.Set(d.Key, came == d.Min ? d.Max : d.Min); await Press("ui_set_reset"); Must(Mathf.Approximately(G.Settings.Get(d.Key, -1f), came), $"\"{d.Key}\" does not come back"); }
                s.Turn(1); await Frames(2);
            }
            Debug.Log($"WALK {rows} settings on {tabs.Length} tabs"); G.Settings.Set(Cfg.Brightness, 1.25f); while (Top == s) { s.Cancel(); await Frames(3); } string file = Path.Combine(GameState.DataRoot, "settings.json"); Must(File.Exists(file) && File.ReadAllText(file).Contains("1.25"), "what he chooses is not on the disk"); G.Settings.Set(Cfg.Brightness, 1f);
        }
        async Awaitable WalkPages()
        {
            await Press("ui_menu_modes"); await On<ModesPage>();
            await Press("ui_mode_streamer"); var s = await On<StreamerPage>(); await Press("ui_stream_channel"); await Enter("somebody_else"); await On<StreamerPage>(); Must(G.Game.Meta("stream_channel", "") == "somebody_else", "the channel is not kept"); Must(!s.Items.Any(i => Reads(i.El, "somebody_else")), "the channel stands there for everybody to read"); await Press("ui_coop_show"); Must(s.Items.Any(i => Reads(i.El, "somebody_else")), "the channel cannot be looked at");
            for (int i = 0; i < s.Items.Count; i++) if (s.Items[i].Adjust is { } turn) { var was = AllSettings(); turn(1); if (!Changed(was).Any()) s.Items[i].Adjust(-1); Must(Changed(was).Any(), $"line {i + 1} of the page for streamers changes nothing"); foreach (var k in Changed(was).ToList()) G.Settings.Set(k, was[k]); } s.Build(); await Frames(2); Must(Line(s, "ui_stream_on") != null, "nobody can let them in"); await Press("ui_stream_forget"); Must(G.Game.Meta("stream_channel", "") == "", "the channel is not forgotten"); await Back<ModesPage>();
            await Press("ui_mode_speedrun"); var v = await On<SpeedPage>(); foreach (var line in new[] { "sr_goal", "sr_night", "sr_level", "sr_part" }) { var was = (v.Plan.Goal, v.Plan.Any, v.Plan.Chapter, v.Level); Line(v, line).Adjust(1); Must(was != (v.Plan.Goal, v.Plan.Any, v.Plan.Chapter, v.Level), line + " changes nothing"); Line(v, line).Adjust(-1); Must(was == (v.Plan.Goal, v.Plan.Any, v.Plan.Chapter, v.Level), line + " does not go back"); } await Press("sr_seed"); await Enter("1996"); await On<SpeedPage>(); Must(v.Plan.Seed == 1996, "the typed night is not taken"); Line(v, "sr_night").Adjust(1); Must(v.Plan.Seed == 0, "the typed night does not go away"); await Press("sr_rules"); await On<SpeedRulesPage>(); await Back<SpeedPage>(); await Back<ModesPage>();
            await Press("ui_mode_coop"); await On<LobbyPage>(); var me = role; await Press("ui_coop_role"); Must(role != me, "he cannot be the other one"); await Press("ui_coop_role"); await Press("ui_coop_join"); await On<EntryPage>(); await Back<LobbyPage>(); await Back<ModesPage>();
            await Press("ui_mode_credits"); var c = await On<CreditsPage>(); await Frames(20); Must(c.Query<Label>().ToList().Count > 30, "the credits are empty"); await Back<ModesPage>(); await Back<MainMenu>(); await Press("ui_menu_quit"); await On<AskPage>(); await Press("ui_quit_no"); await On<MainMenu>();
        }

        // ---- the ways to play
        static string LevelLine => "diff_" + (GameState.Args.Str("difficulty") ?? "Creator").ToLowerInvariant();
        async Awaitable WalkStory()
        {
            int nights = G.Game.FinishedRuns; await Press("ui_menu_new"); var p = await On<DifficultyPage>(); Must(Reads(p, T.S("ui_diff_again")) == nights > 0, "whether it is another night"); await Press(LevelLine); await InTheMall(); Must(G.Game.Mode == GameMode.Story && "diff_" + G.Game.Difficulty.ToString().ToLowerInvariant() == LevelLine, $"it has become {G.Game.Mode} {G.Game.Difficulty}"); Must(G.Game.NightsBefore == nights, "it takes this night for number " + G.Game.NightsBefore);
            await Pauses(); await Press("ui_menu_settings"); await WalkSettings(false); await On<PausePage>(); await Press("ui_pause_resume"); await Until(() => Top is not PausePage, "the end of the pause"); Must(!G.Game.Paused && Time.timeScale > 0f, "the world stands still after the pause");
            string beat = G.Game.LastCheckpoint; await Pauses(); await Press("ui_pause_checkpoint"); await On<AskPage>(); await Press("ui_pause_checkpoint"); await InTheMall(); Must(Beats.Short(G.Story.CurrentBeat) == Beats.Short(beat), $"back to {beat} is {G.Story.CurrentBeat}"); await BackToTheMenu(); if (Line(Top, "ui_menu_continue") == null) throw new NoWay("nothing to go on with"); await Press("ui_menu_continue"); await InTheMall(); await BackToTheMenu();
        }
        /// <summary>Against the clock, from the menu to the menu. The night itself is played by the other half of the automatic player.</summary>
        async Awaitable WalkClock(int chapter)
        {
            int nights = G.Game.FinishedRuns; var story = (G.Game as GameState)?.SaveInfo(GameMode.Story)?.Beat; await Press("ui_menu_modes"); await On<ModesPage>(); await Press("ui_mode_speedrun"); var p = await On<SpeedPage>(); for (int i = 0; i < 6 && p.Plan.Chapter != chapter; i++) Line(p, "sr_part").Adjust(1); for (int i = 0; i < 3 && "diff_" + p.Level.ToString().ToLowerInvariant() != LevelLine; i++) Line(p, "sr_level").Adjust(1); await Press("sr_go"); await InTheMall();
            Must(G.Game.Mode == GameMode.Speedrun && G.Modes.SpeedrunActive, "no clock runs"); Must(G.Game.NightsBefore == 0, "against the clock it is everybody's first night"); var card = await On<SpeedCardPage>(7200f); var c = G.Modes.Card; Debug.Log(FormattableString.Invariant($"WALK card {c.Goal} {c.Difficulty} ending={c.Ending ?? "-"} time={c.Time:0.0} real={c.Real:0.0} deaths={c.Deaths} chapters={string.Join(" ", c.Rows.Select(r => $"{r.Chapter}:{r.Seconds:0}{r.Rank}"))} tables={string.Join("+", c.Tables)}"));
            Must(c.Time > 1f && c.Rows.Count > 0 && c.Chapter == chapter, "the card is empty"); Must(G.Game.Paused, "the night goes on behind the card"); await Awaitable.WaitForSecondsAsync(0f, destroyCancellationToken); await Until(() => card.Awake, "the card to listen"); await Press(c.Ending == null ? "sr_card_on" : "sr_card_watch"); await Until(() => G.Game.InMenu, "the menu after the ending", 900f); await Menu();
            Must(G.Game.FinishedRuns == nights, "a run against the clock counts as a night of the story"); Must(c.Ending == null || G.Game.EndingSeen(c.Ending), "the ending leaves nothing behind"); Must((G.Game as GameState)?.SaveInfo(GameMode.Story)?.Beat == story, "the saved night has been touched");
        }
        /// <summary>After an ending: a chapter of the same night, then a new night that knows about the first.</summary>
        async Awaitable WalkAgain()
        {
            int nights = G.Game.FinishedRuns; Must(nights > 0, "no night has ended here"); Must(MenuTraceCount > 0, "the ending has left nothing in the menu"); await Press("ui_menu_continue"); var a = await On<AgainPage>(); Must(a.Items.Count > 0, "no chapter to go back to"); a.Focus(Mathf.Min(1, a.Items.Count - 1)); a.Submit(); await InTheMall(); Must(G.Game.NightsBefore == nights - 1, $"a chapter of this night is played as night {G.Game.NightsBefore + 1}"); await BackToTheMenu();
            await Press("ui_menu_new"); var p = await On<DifficultyPage>(); Must(Reads(p, T.S("ui_diff_again")), "nobody tells him that it is another night"); await Press(LevelLine); await InTheMall(); Must(G.Game.NewGamePlus && G.Game.NightsBefore == nights, "the new night knows nothing of the last one"); await BackToTheMenu();
        }
        int MenuTraceCount => traces.Count;
        async Awaitable WalkWipe()
        {
            bool save = G.Game.HasSave; var was = AllSettings(); await Press("menu_wipe"); await On<AskPage>(); await Press("menu_wipe_yes"); await Until(() => menu is { Wiping: true }, "the lamps to go out"); await Menu(); Must(G.Game.FinishedRuns == 0 && Ended.Count == 0 && traces.Count == 0, "it still remembers"); Must(G.Game.HasSave == save, "the saved night is gone with it"); Must(!Changed(was).Any(), "the settings are gone with it");
        }
    }
}
