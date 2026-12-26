// Menus: main menu, pause, settings, modes, two players, endings and credits.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        MainMenu menu; readonly MenuNumber number = new(); bool pauseOpen, viralNow, focused = true; string wantedStart; CancellationTokenSource net;
        void OnApplicationFocus(bool f) => focused = f;
        void OnEnding(string id) { if (Endings.Index(id) == 5) viralNow = true; }

        public void ContentWarning(Action done) { Push(new WarningPage(k => On(k), (k, v) => G.Settings?.Set(k, v ? 1 : 0)), () => { G.Settings?.Save(); done?.Invoke(); }); if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) Pop(Top); }

        public void ShowMenu()
        {
            CloseAll(); ResetPlay(); live = rec = false; beat = null; bool cont = G.Game != null && G.Game.HasSave; menu = Push(new MainMenu(Seen, cont, cont ? SaveNote(GameMode.Story) : null, MenuAct)); menu.Calm = Calm; menu.RegisterCallback<UnityEngine.UIElements.DetachFromPanelEvent>(_ => { if (menu != null && !menu.IsOpen) menu = null; });
            if (viralNow) { viralNow = false; number.StartViral(); } counter.Big(true, false); chat.Forget(); _ = Fade(0, 1.1f, destroyCancellationToken); // at the first start nobody else lifts the black
        }
        static bool Seen(int n) => G.Game != null && n >= 1 && n <= 8 && G.Game.EndingSeen(Endings.All[n - 1]);
        /// <summary>"Chapter 2 · 0:48:10"</summary>
        static string SaveNote(GameMode m) { var s = (G.Game as GameState)?.SaveInfo(m); if (s == null) return null; int c = Beats.Chapter(s.Beat); return c >= 0 ? T.S("ui_save_note", c, Num.Timecode(s.RunTime)) : Num.Timecode(s.RunTime); }
        void MenuAct(string id)
        {
            var g = G.Game; if (g == null) return;
            switch (id)
            {
                case "continue": Leave(() => g.Continue()); break; case "new": NewGame(GameMode.Story); break; case "coop": Lobby(); break; case "modes": Modes(); break; case "settings": Settings(); break;
                case "wipe": Push(new AskPage(T.S("menu_wipe_confirm"), T.S("menu_wipe_yes"), T.S("menu_wipe_no"), () => { var m = menu; if (m == null) return; m.Wipe(() => { G.Game.WipeMeta(); }, line => { float len = G.Audio?.Say(line) ?? 0; if (len <= 0) Subtitle(T.S("who_danny"), T.S(line), 3.2f); }, () => { if (menu == m) ShowMenu(); }); }, T.S("ui_wipe_note"))); break;
                case "quit": Push(new AskPage(T.S("ui_quit_ask"), T.S("ui_quit_yes"), T.S("ui_quit_no"), Quit)); break;
            }
        }
        static void Quit()
        {
            G.Settings?.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        /// <summary>The title shrinks into its corner while the shop window goes dark; then the game starts.</summary>
        void Leave(Action start) { if (leaving) return; leaving = true; counter.Big(false, false); Click("ui_go"); start(); } bool leaving;
        void NewGame(GameMode mode) { bool has = G.Game != null && G.Game.HasSaveFor(mode); Push(new DifficultyPage(has && mode != GameMode.Speedrun, (Difficulty)Mathf.Clamp(G.Game?.Meta("last_difficulty", 1) ?? 1, 0, 2), d => { G.Game?.SetMeta("last_difficulty", (int)d); Leave(() => G.Game?.NewRun(mode, d)); })); }

        void Settings(string first = "access") { Push(new SettingsPage(k => Val(k, Cfg.TryGet(k, out var d) ? d.Value : 0), (k, v) => G.Settings?.Set(k, v), g => (G.Settings as SettingsService)?.ResetGroup(g), Sizes, first), () => G.Settings?.Save()); }
        static List<Vector2Int> sizes;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => sizes = null;
        static IReadOnlyList<Vector2Int> Sizes() { if (sizes != null) return sizes; sizes = new(); foreach (var r in Screen.resolutions) { var v = new Vector2Int(r.width, r.height); if (r.height >= 720 && !sizes.Contains(v)) sizes.Add(v); } sizes.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y)); return sizes; }

        // ---- modes
        void Modes() => Push(new ModesPage(id => { float b = G.Game?.Meta("best_speedrun", 0f) ?? 0; return id == "speedrun" && b > 0 ? Num.Run(b) : null; }, id =>
        {
            switch (id) { case "story": NewGame(GameMode.Story); break; case "speedrun": NewGame(GameMode.Speedrun); break; case "coop": Lobby(); break; case "streamer": Streamer(); break; case "credits": Push(new CreditsPage(Credits())); G.Audio?.Music(MusicState.Credits); Top.Closed += () => G.Audio?.Music(MusicState.Menu); break; }
        }));
        void Streamer()
        {
            string channel = G.Game?.Meta("stream_channel", "") ?? ""; StreamerPage p = null; p = Push(new StreamerPage(channel, G.Modes != null && G.Modes.StreamerActive, () => G.Modes == null ? T.S("ui_stream_missing") : G.Modes.StreamStatus, id =>
            {
                void Again() { Pop(p); Streamer(); }
                switch (id) { case "channel": Push(new EntryPage(T.S("ui_stream_channel"), T.S("ui_stream_channel_help"), TextEntry.NameKeys, 3, 25, false, channel, s => { G.Game?.SetMeta("stream_channel", s); Again(); })); break; case "on": G.Modes?.ConnectTwitch(channel); Again(); break; case "off": G.Modes?.Disconnect(); Again(); break; case "settings": Settings("stream"); break; }
            }));
        }

        // ---- two players
        CoopRole role = CoopRole.Danny; string netError; bool hosting;
        LobbyPage.Info LobbyInfo() { var c = G.Coop; var n = G.Net; return new LobbyPage.Info { Available = n != null, Code = n?.RoomCode, Hosting = hosting && n != null, Joining = c != null && c.Link == CoopLink.Joining, Partner = n != null && n.PartnerConnected, CanContinue = G.Game != null && G.Game.HasSaveFor(GameMode.Coop), Role = role, Found = c?.Found, Error = c?.LastError != null ? T.S(c.LastError) : netError }; }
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
                case "join": Push(new EntryPage(T.S("ui_coop_join"), T.S("ui_coop_join_help"), TextEntry.CodeKeys, 4, 12, true, "", Join)); break; case "address": Push(new EntryPage(T.S("ui_coop_address"), T.S("ui_coop_address_help"), TextEntry.AddressKeys, 7, 21, false, "", Join)); break;
                case "start": NewGame(GameMode.Coop); break; case "continue": Leave(() => G.Game?.Continue(GameMode.Coop)); break;
            }
        }
        async void Host() { G.Coop?.PreferRole(role); hosting = true; bool ok = false; try { ok = await G.Net.Host(net.Token); } catch (OperationCanceledException) { } catch (Exception x) { Debug.LogException(x); } if (this == null) return; if (!ok) { hosting = false; if (net != null && !net.IsCancellationRequested) netError = T.S("ui_coop_failed"); } }
        async void Join(string code) { bool ok = false; try { ok = await G.Net.Join(code, net.Token); } catch (OperationCanceledException) { } catch (Exception x) { Debug.LogException(x); } if (this == null) return; if (!ok && net != null && !net.IsCancellationRequested) netError = T.S("ui_coop_failed"); }

        // ---- pause
        public void ShowPause(bool on)
        {
            if (on == pauseOpen) return; if (!on) { pauseOpen = false; for (int i = stack.Count - 1; i >= 0; i--) if (i < stack.Count && stack[i] is PausePage or AskPage or SettingsPage) stack[i].Close(); return; }
            if (menu != null) return; pauseOpen = true; Click("cam_rec_off"); bool online = G.Net != null && G.Net.Active;
            Push(new PausePage(online, id =>
            {
                switch (id)
                {
                    case "resume": Pause(false); break; case "settings": Settings(); break;
                    case "checkpoint": Push(new AskPage(T.S("ui_pause_checkpoint_ask"), T.S("ui_pause_checkpoint"), T.S("ui_back"), () => { Pause(false); G.Game?.RestartFromCheckpoint(); })); break;
                    case "menu": Push(new AskPage(T.S("ui_pause_menu_ask"), T.S("ui_pause_menu"), T.S("ui_back"), () => { Pause(false); G.Game?.QuitToMenu(); })); break;
                }
            }), () => { if (pauseOpen) { pauseOpen = false; if (G.Game != null) G.Game.Paused = false; Click("cam_rec_on"); } });
        }
        void Pause(bool on) { if (G.Game == null) return; G.Game.Paused = on; ShowPause(on); if (!on) Click("cam_rec_on"); }

        // ---- endings
        public void ShowEnding(string endingId)
        {
            int n = Mathf.Max(1, Endings.Index(endingId)); CloseAll(); ResetPlay(); fadeA = 1; ++fadeId; fadeLen = 0; fadeColor = Color.black; ShowFade(); bool left = false; var p = Push(new EndingPage(n, Credits(), Calm), () => { if (left) return; left = true; if (G.Game != null && !G.Game.InMenu) G.Game.QuitToMenu(); }); if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) p.schedule.Execute(() => { if (p.IsOpen) p.Close(); }).StartingIn(1200);
        }
        static List<string> Credits() { var r = new List<string>(); for (int i = 1; i < 40; i++) { string id = $"ui_credits_{i:00}"; if (!T.Has(id)) break; r.Add(T.S(id)); } return r; }

        void TickMenu(float udt)
        {
            if (G.Game != null && !G.Game.InMenu) { leaving = false; return; } if (menu == null) return; if (leaving) { leaving = Top != null && G.Game != null && (G.Game.Busy || fadeA > 0 || fadeT < fadeLen || leaveT < 3f); leaveT += udt; } else leaveT = 0;
            bool stopped = G.Game != null && G.Game.Meta("zero_watching", false); number.Tick(udt, focused, stopped, G.Net != null && G.Net.PartnerConnected); if (!leaving) counter.Set(number.Value); viewers = -1;
        }
        float leaveT;
    }
}
