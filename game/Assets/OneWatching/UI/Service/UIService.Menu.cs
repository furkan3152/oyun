// Menus: main menu, pause, settings, modes, two players, endings and credits.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        MainMenu menu; readonly MenuNumber number = new(); bool pauseOpen, viralNow, focused = true; string wantedStart; CancellationTokenSource net;
        void OnApplicationFocus(bool f) { focused = f; if (!f) menu?.LookedAway(); }
        void OnEnding(string id) { if (id == Endings.Viral) viralNow = true; }

        public void Tell(string text) { if (G.Game?.Cmd is not { Autoplay: true } || Walks) Push(new TellPage(text)); else Debug.Log("UI: " + text); }
        public void Tell(string text, Action then) { Push(new TellPage(text), then); }
        public void ContentWarning(Action done) { Push(new WarningPage(k => k == Cfg.SubtitleTime ? Val(k, 1f) > 1.1f : On(k), (k, v) => G.Settings?.Set(k, k == Cfg.SubtitleTime ? v ? Reader.Longer : 1f : v ? 1 : 0)), () => { G.Settings?.Save(); done?.Invoke(); }); if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay && !Walks) Pop(Top); }

        public void ShowMenu()
        {
            CloseAll(); ResetPlay(); live = rec = false; beat = null; bool cont = G.Game != null && G.Game.HasSave; traces = new MenuTraces(Ended, Endings.Of(G.Game?.Meta("ending_last", 0) ?? 0)) { ByTwo = new MenuTraces(EndedByTwo, G.Game?.Meta("coop_ending_last", "")) }; if (!counted && traces.Has(MenuTraces.BlackTape)) G.Game.SetMeta("tape_starts", G.Game.Meta("tape_starts", 0) + 1); counted = true; int visits = G.Game?.Meta("menu_visits", 0) ?? 0; G.Game?.SetMeta("menu_visits", Mathf.Min(visits + 1, 999));
            menu = Push(new MainMenu(traces, G.Game?.Meta("tape_starts", 1) ?? 1, cont, cont ? SaveNote(GameMode.Story) : null, MenuAct, cont ? NightAlbum.Load(NightAlbum.Last((G.Game as GameState)?.SaveInfo(GameMode.Story))) : null, visits)); menu.Calm = Calm; menu.TextSize = Val(Cfg.UiScale, 1f); if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) menu.Wake(); menu.RegisterCallback<UnityEngine.UIElements.DetachFromPanelEvent>(_ => { if (menu != null && !menu.IsOpen) menu = null; });
            MenuMusic(1.5f); if (viralNow) { viralNow = false; number.StartViral(); } counter.Big(true, false); chat.Forget(); _ = Fade(0, 1.1f, destroyCancellationToken); // at the first start nobody else lifts the black
        }
        /// <summary>The theme of the game; after an ending with a morning in it, the same tune by daylight.</summary>
        static void MenuMusic(float fade) => G.Audio?.Music((G.Game?.Meta("ending_last", 0) ?? 0) is 6 or 7 ? MusicState.MenuMorning : MusicState.Menu, fade);
        MenuTraces traces = new(); bool counted; static IReadOnlyList<string> Ended => (G.Game as GameState)?.EndingsSeen ?? Array.Empty<string>(); static IReadOnlyList<string> EndedByTwo => G.Game?.Meta("coop_endings_seen", new List<string>()) ?? new List<string>();
        /// <summary>A run that has come to an ending has chapters to go back to.</summary>
        void Again() { var from = G.Game.ChapterStarts; if (from == null || from.Count == 0) { Leave(() => G.Game.Continue()); return; } Push(new AgainPage(from, id => Leave(() => G.Game.ContinueFrom(id)), n => NightAlbum.Load(NightAlbum.Last((G.Game as GameState)?.SaveInfo(GameMode.Story), n)))); }
        /// <summary>"Chapter 2 · 0:48:10"</summary>
        static string SaveNote(GameMode m) { var s = (G.Game as GameState)?.SaveInfo(m); if (s == null) return null; int c = Beats.Chapter(s.Beat); return c >= 0 ? T.S("ui_save_note", c, Num.Timecode(s.RunTime)) : Num.Timecode(s.RunTime); }
        void MenuAct(string id)
        {
            var g = G.Game; if (g == null) return;
            switch (id)
            {
                case "continue": Again(); break; case "new": NewGame(GameMode.Story); break; case "coop": Lobby(); break; case "modes": Modes(); break; case "settings": Settings(); break;
                case "wipe": Push(new AskPage(T.S("menu_wipe_confirm"), T.S("menu_wipe_yes"), T.S("menu_wipe_no"), () => { var m = menu; if (m == null) return; m.Wipe(() => { G.Game.WipeMeta(); }, line => { float len = G.Audio?.Say(line) ?? 0; if (len <= 0) Subtitle(T.S("who_danny"), T.S(line), 3.2f); }, () => { if (menu == m) ShowMenu(); }); }, T.S("ui_wipe_note"))); break;
                case "quit": Push(new AskPage(T.S("ui_quit_ask"), T.S("ui_quit_yes"), T.S("ui_quit_no"), Quit)); break;
            }
        }
        static void Quit()
        {
            if (mashing) { mashQuits++; return; }
            G.Settings?.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        /// <summary>The title shrinks into its corner while the shop window goes dark; then the game starts.</summary>
        void Leave(Action start) { if (leaving) return; leaving = ListPage.Leaving = true; counter.Big(false, false); Click("ui_go"); G.Audio?.Music(MusicState.None, 1.2f); start(); } bool leaving;
        void NewGame(GameMode mode) { bool has = G.Game != null && G.Game.HasSaveFor(mode); Push(new DifficultyPage(has, (Difficulty)Mathf.Clamp(G.Game?.Meta("last_difficulty", 1) ?? 1, 0, 2), d => { G.Game?.SetMeta("last_difficulty", (int)d); Leave(() => G.Game?.NewRun(mode, d)); }, mode == GameMode.Story && G.Game is { FinishedRuns: > 0 })); }

        void Settings(string first = "access") { Push(new SettingsPage(k => Val(k, Cfg.TryGet(k, out var d) ? d.Value : 0), (k, v) => G.Settings?.Set(k, v), g => (G.Settings as SettingsService)?.ResetGroup(g), Sizes, first), () => G.Settings?.Save()); }
        static List<Vector2Int> sizes;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => sizes = null;
        static IReadOnlyList<Vector2Int> Sizes() { if (sizes != null) return sizes; sizes = new(); foreach (var r in Screen.resolutions) { var v = new Vector2Int(r.width, r.height); if (r.height >= 720 && !sizes.Contains(v)) sizes.Add(v); } sizes.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y)); return sizes; }

        // ---- modes
        void Modes() => Push(new ModesPage(id => { float b = id == "speedrun" ? BestRun() : 0f; return id == "speedrun" && b > 0 ? Num.Run(b) : null; }, id =>
        {
            switch (id) { case "story": NewGame(GameMode.Story); break; case "speedrun": Speedrun(); break; case "coop": Lobby(); break; case "streamer": Streamer(); break; case "credits": Push(Credits(null)); G.Audio?.Music(MusicState.Credits); Top.Closed += () => { if (!leaving) MenuMusic(2f); }; break; }
        }));
        void Streamer()
        {
            static string Channel() => G.Game?.Meta("stream_channel", "") ?? ""; static bool Safe() => G.Settings == null || G.Settings.On(Cfg.StreamSafe, true); StreamerPage p = null;
            p = Push(new StreamerPage(Channel, () => G.Modes != null && G.Modes.StreamerActive, () => G.Modes == null ? T.S("ui_stream_missing") : G.Modes.StreamStatus, () => PictureFolder, k => Val(k, Cfg.TryGet(k, out var d) ? d.Value : 0), (k, v) => { G.Settings?.Set(k, v); G.Settings?.Save(); }, id =>
            {
                switch (id)
                {
                    case "channel": Push(new EntryPage(T.S("ui_stream_channel"), T.S("ui_stream_channel_help"), TextEntry.NameKeys, 3, 25, false, Safe() ? "" : Channel(), s => { G.Modes?.Disconnect(); G.Game?.SetMeta("stream_channel", s); p.Build(); }, Safe())); break;
                    case "on": G.Modes?.ConnectTwitch(Channel()); p.Build(); break; case "off": G.Modes?.Disconnect(); p.Build(); break; case "forget": if (G.Modes != null) G.Modes.ForgetChannel(); else G.Game?.SetMeta("stream_channel", ""); p.Build(); break; case "settings": Settings("stream"); Top.Closed += p.Build; break;
                }
            }));
        }

        // ---- two players
        CoopRole role = CoopRole.Danny; string netError; bool hosting;
        LobbyPage.Info LobbyInfo() { var c = G.Coop; var n = G.Net; return new LobbyPage.Info { Available = n != null, Code = n?.RoomCode, Hosting = hosting && n != null, Joining = c != null && c.Link == CoopLink.Joining, Partner = n != null && n.PartnerConnected, CanContinue = G.Game != null && G.Game.HasSaveFor(GameMode.Coop), Role = role, Line = c?.LineOfRoom is { } line ? T.S(line) : null, AsksRouter = c is { AskRouter: true }, Talking = G.Game?.Meta(CoopTalk.Key, false) ?? false, TwoNights = c?.FriendsNight != null, Found = c?.Found, Safe = G.Settings == null || G.Settings.On(Cfg.StreamSafe, true), Error = c?.LastError != null ? T.S(c.LastError) : netError }; }
        void Lobby()
        {
            if (Top is LobbyPage) return; net?.Cancel(); net = new CancellationTokenSource(); netError = null; hosting = G.Net != null && G.Net.Active && G.Net.IsHost; G.Coop?.StartSearch(); Push(new LobbyPage(LobbyInfo, LobbyAct), () => { G.Coop?.StopSearch(); if (!leaving) { net?.Cancel(); if (G.Net != null && G.Net.Active && (menu != null)) { G.Net.Leave(); hosting = false; } } });
        }
        void LobbyAct(string id)
        {
            netError = null; var n = G.Net; if (n == null) return;
            if (id.StartsWith("lan:", StringComparison.Ordinal)) { Join(id.Substring(4)); return; }
            switch (id)
            {
                case "host": Host(); break; case "leave": net?.Cancel(); net = new CancellationTokenSource(); n.Leave(); hosting = false; G.Coop?.StartSearch(); break; case "copy": GUIUtility.systemCopyBuffer = n.RoomCode; Toast(T.S("ui_coop_copied"), 2f); break;
                case "role": role = role == CoopRole.Danny ? CoopRole.Zoe : CoopRole.Danny; G.Coop?.PreferRole(role); break;
                case "join": Push(new EntryPage(T.S("ui_coop_join"), T.S("ui_coop_join_help"), TextEntry.CodeKeys, 4, 12, true, "", Join, G.Settings == null || G.Settings.On(Cfg.StreamSafe, true))); break; case "address": Push(new EntryPage(T.S("ui_coop_address"), T.S("ui_coop_address_help"), TextEntry.AddressKeys, 7, 21, false, "", Join, G.Settings == null || G.Settings.On(Cfg.StreamSafe, true))); break;
                case "start": NewGame(GameMode.Coop); break; case "continue": Leave(() => G.Game?.Continue(GameMode.Coop)); break; case "own": G.Coop?.TurnDown(); Leave(() => G.Game?.Continue(GameMode.Coop)); break;
                case "port": if (G.Coop is { } o) o.AskRouter = !o.AskRouter; break; case "voice": G.Game?.SetMeta(CoopTalk.Key, !G.Game.Meta(CoopTalk.Key, false)); break;
            }
        }
        async void Host() { G.Coop?.PreferRole(role); hosting = true; bool ok = false; try { ok = await G.Net.Host(net.Token); } catch (OperationCanceledException) { } catch (Exception x) { Debug.LogException(x); } if (this == null) return; if (!ok) { hosting = false; if (net != null && !net.IsCancellationRequested) netError = T.S("ui_coop_failed"); } }
        async void Join(string code) { bool ok = false; try { ok = await G.Net.Join(code, net.Token); } catch (OperationCanceledException) { } catch (Exception x) { Debug.LogException(x); } if (this == null) return; if (!ok && net != null && !net.IsCancellationRequested) netError = T.S("ui_coop_failed"); }

        // ---- pause
        public void ShowPause(bool on)
        {
            if (on == pauseOpen) return; if (!on) { pauseOpen = false; for (int i = stack.Count - 1; i >= 0; i--) if (i < stack.Count && stack[i] is PausePage or AskPage or SettingsPage) stack[i].Close(); return; }
            if (menu != null) return; pauseOpen = true; Click("cam_rec_off"); bool online = G.Net != null && G.Net.Active;
            Push(new PausePage(online, G.Modes is { SpeedrunActive: true }, id =>
            {
                switch (id)
                {
                    case "resume": Pause(false); break; case "settings": Settings(); break;
                    case "checkpoint": Push(new AskPage(T.S("ui_pause_checkpoint_ask"), T.S("ui_pause_checkpoint"), T.S("ui_back"), () => { Pause(false); G.Game?.RestartFromCheckpoint(); })); break;
                    case "again": { var p = G.Modes?.Plan ?? default; var d = G.Game?.Difficulty ?? Difficulty.Creator; Pause(false); G.Game?.NewRun(GameMode.Speedrun, d, p.Chapter > 0 ? Beats.ChapterStart(p.Chapter) : null); break; }
                    case "menu": Push(new AskPage(T.S("ui_pause_menu_ask"), T.S("ui_pause_menu"), T.S("ui_back"), () => { Pause(false); G.Game?.QuitToMenu(); })); break;
                }
            }), () => { if (pauseOpen) { pauseOpen = false; if (G.Game != null) G.Game.Paused = false; Click("cam_rec_on"); } });
        }
        void Pause(bool on) { if (G.Game == null) return; G.Game.Paused = on; ShowPause(on); if (!on) Click("cam_rec_on"); }

        // ---- endings
        /// <summary>Credits, one more view, the menu. The story does this by itself after an ending, with the two officers in between; this is for everybody else. An id that is no ending goes back to the last save: from dinner to the call.</summary>
        public async void ShowEnding(string endingId)
        {
            if (Endings.Index(endingId) == 0) { G.Game?.RestartFromCheckpoint(); return; } CloseAll(); ResetPlay(); fadeA = 1; ++fadeId; fadeLen = 0; fadeColor = Color.black; ShowFade(); var ct = destroyCancellationToken;
            try { await Page("credits", new PageArgs { Thread = new[] { endingId } }, ct); await Page("views", null, ct); } catch (OperationCanceledException) { return; } if (this != null && G.Game != null && !G.Game.InMenu) G.Game.QuitToMenu();
        }
        /// <summary>of: an ending, or the id of a "Filmed by" line with the name for its gap; null: the latest ending, without its name.</summary>
        CreditsPage Credits(IReadOnlyList<string> of, Texture behind = null)
        {
            string id = of != null && of.Count > 0 ? of[0] : null; var e = EndingBook.Current.Of(id ?? Endings.Of(G.Game?.Meta("ending_last", 0) ?? 0)); string filmed = e?.FilmedBy ?? id, title = id != null && e != null ? T.Or(e.Title, null) : null; var all = new List<string>(); for (int i = 1; i < 40; i++) if (T.Has($"ui_credits_{i:00}")) all.Add(T.S($"ui_credits_{i:00}"));
            return new CreditsPage(CreditText.Blocks(all, title, filmed != null && T.Has(filmed) ? T.S(filmed, of != null && of.Count > 1 ? of[1] : "") : null, out int stands), stands, id != null, behind);
        }
        static bool AnyKey { get { if (GameInput.Hands.Came) return true; var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current; return k != null && k.anyKey.wasPressedThisFrame || m != null && (Hit(m.leftButton) || Hit(m.rightButton)) || g != null && (Hit(g.buttonSouth) || Hit(g.buttonEast) || Hit(g.buttonNorth) || Hit(g.buttonWest) || Hit(g.startButton)); } }

        void TickMenu(float udt)
        {
            if (G.Game != null && !G.Game.InMenu) { leaving = false; return; } if (menu == null) return; if (leaving) { leaving = Top != null && G.Game != null && (G.Game.Busy || fadeA > 0 || fadeT < fadeLen || leaveT < 3f); leaveT += udt; } else leaveT = 0;
            if (!small && Tiers.Phone && Top == menu && !menu.Dark && fadeA < .01f) { small = true; if (Tiers.Unfit(true, true, SystemInfo.systemMemorySize) != null) Tell(T.S("ui_touch_memory")); } if (menu.Dark && AnyKey) menu.Wake(); bool under = Top != menu; if (under && !covered) menu.LookedAway(); covered = under; bool stopped = traces.Has(MenuTraces.DoorHandle); number.Tick(udt, focused, stopped, G.Net != null && G.Net.PartnerConnected); if (!leaving) counter.Set(number.Value); viewers = -1;
        }
        float leaveT; bool covered, /** this phone has been told that it is a small one */ small;
    }
}
