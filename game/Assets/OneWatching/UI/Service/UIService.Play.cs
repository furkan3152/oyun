// What is on screen while playing: subtitles, tasks, chat, phone, choices, notes, death.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        readonly SubtitleFlow subtitles = new(); readonly CaptionFlow captions = new(); readonly ChatWindow chat = new(); bool live, rec, hudOn = true; string beat; float beatTime; int viewers = 1;
        bool Playing => G.Game != null && !G.Game.InMenu;

        // ---- speech and sound
        public void Subtitle(string speaker, string text, float seconds)
        {
            if (string.IsNullOrWhiteSpace(text)) return; if (string.IsNullOrEmpty(speaker)) { if (On(Cfg.Captions)) captions.Add(text, text, null, seconds); return; }
            subtitles.Say(speaker, text, seconds, Mathf.RoundToInt(96 / Val(Cfg.SubtitleSize, 1f)));
        }
        public void ClearSubtitles() => subtitles.Clear();
        public void Caption(string lineId, Vector3? pos, float seconds = 2f) { if (!On(Cfg.Captions) || string.IsNullOrEmpty(lineId)) return; captions.Add(lineId, T.Has(lineId) ? T.S(lineId) : lineId, pos, seconds); }

        // ---- objectives. TaskList is the truth when the story sends one; Objective alone still makes a list
        IReadOnlyList<(string id, string text, bool done)> tasks; bool fromList; readonly List<(string id, string text, bool done)> own = new(); readonly Dictionary<string, Vector3> targets = new(); string order;
        public void Objective(string id, string text, Vector3? target)
        {
            if (string.IsNullOrEmpty(id)) return; if (target.HasValue) targets[id] = target.Value; else targets.Remove(id); if (string.IsNullOrEmpty(text)) return;
            if (HudView.IsOrder(text)) { if (order != text) hud.Order(text); order = text; return; } if (!GameRules.ShowsTasks(Diff)) return;
            int i = own.FindIndex(t => t.id == id); if (i >= 0) own[i] = (id, text, false); else { own.RemoveAll(t => t.done); own.Add((id, text, false)); Click("ui_objective"); } if (!fromList) Show(new List<(string, string, bool)>(own));
        }
        public void ObjectiveDone(string id) { targets.Remove(id ?? ""); order = null; int i = own.FindIndex(t => t.id == id); if (i < 0) return; own[i] = (own[i].id, own[i].text, true); Click("ui_objective_done"); if (!fromList) Show(new List<(string, string, bool)>(own)); doneAt = 4f; }
        public void TaskList(IReadOnlyList<(string id, string text, bool done)> list) { fromList = list != null && list.Count > 0; Show(!GameRules.ShowsTasks(Diff) ? null : fromList ? list : list == null ? null : own.ToArray()); if (list == null || list.Count == 0) { own.Clear(); Show(null); } }
        void Show(IReadOnlyList<(string id, string text, bool done)> t) { tasks = t; hud.Tasks(t); phoneState.Tasks = t == null ? null : new List<(string, string, bool)>(t); }
        float doneAt; static Difficulty Diff => G.Game != null ? G.Game.Difficulty : Difficulty.Creator;

        // ---- stream
        public void Chat(string user, string text, Color? color = null) { if (string.IsNullOrWhiteSpace(text)) return; chat.Add(user, text, color, viewers <= 3); if (viewers <= 3 && Playing) G.Audio?.Sfx("ui_chat", null, .4f); }
        public void SetLiveHud(bool on) { live = on; if (!on) chat.ClearScreen(); }
        public void SetRecFrame(bool on) { rec = on; }
        public void SetViewers(int n) { n = Mathf.Max(0, n); if (n == viewers) return; int was = viewers; viewers = n; counter?.Set(n); if (n == 1 && was > 1 && live && Playing) G.Audio?.Sfx("ui_viewer_one", null, .8f); }
        public void Hud(bool visible) => hudOn = visible; public void Letterbox(bool on) => hud.Letterbox(on);
        string promptRaw;
        static readonly Func<GameAction, string> keyName = GameInput.Label; public void Prompt(string text, float hold01 = 0f) { promptRaw = text; hud.Prompt(text, hold01, keyName); }
        public void Toast(string text, float seconds = 3f) => hud.Toast(text, seconds);
        void OnVote(VoteInfo v) => Vote(v.Open ? v.Prompt : null, v.Options, v.Counts, v.SecondsLeft); public void Vote(string prompt, string[] options, int[] counts, float secondsLeft) => hud.Vote(prompt, options, counts, secondsLeft);

        public async Awaitable Title(string small, string big, float seconds, CancellationToken ct)
        {
            hud.Title(small, big, Mathf.Max(.6f, seconds), Calm); while (hud.TitleBusy) { if (ct.IsCancellationRequested) { hud.EndTitle(); return; } await Awaitable.NextFrameAsync(); if (this == null) return; }
        }

        // ---- choices: on the phone when its messages are open, else over the picture
        ChoiceView choice; int phoneChoice = -2;
        public async Awaitable<int> Choose(string[] options, float timeout, CancellationToken ct)
        {
            if (options == null || options.Length == 0) return -1; if (choice != null) Pop(choice);
            if (phoneUp && phone.At is PhonePage.Messages or PhonePage.Analytics && phoneUp)
            {
                phoneChoice = -2; phone.Drafts(options, i => phoneChoice = i); try { float left = timeout; while (phoneChoice == -2 && phoneUp) { await Awaitable.NextFrameAsync(ct); if (timeout > 0 && (left -= Time.deltaTime) <= 0) phoneChoice = -1; } } finally { if (this != null) phone.DraftsDone(); } return phoneChoice == -2 ? options.Length - 1 : phoneChoice; // putting the phone away is the last option
            }
            var c = choice = Push(new ChoiceView(options, timeout)); try { while (!c.Done && c.IsOpen) { await Awaitable.NextFrameAsync(ct); c.TickGame(Time.deltaTime); } } finally { if (this != null) { Pop(c); if (choice == c) choice = null; } } return c.Result;
        }
        public void BotChoose(int index)
        {
            if (choice != null) choice.Pick(index); else if (phoneChoice == -2 && phoneUp && phone.At == PhonePage.Messages) phone.Digit(index + 1); else if (Top is NotesView n) n.Submit(); else if (Top is ChannelPage) { botPage++; if (channel != null) { if (channel.Landed) channel.Open(); else channel.Refresh(); } } else if (Top is EvidencePage && evidence != null && !evidence.Playing) evidence.Toggle();
        }
        int botPage;

        // ---- phone
        PhoneView phone; readonly PhoneState phoneState = new(); bool phoneUp; public bool PhoneOpen => phoneUp; string phoneSaved; int phoneVersion;
        public void OpenPhone(PhonePage page) { if (!phoneUp) { phoneUp = true; Refresh(); if (Cracked != phoneState.Cracked) { phoneState.Cracked = Cracked; phone.RemoveFromHierarchy(); phone = new PhoneView(phoneState) { Sound = Click }; layPhone.Add(phone); Style(Cfg.UiScale); } phone.Show(true); phone.Go(PhonePage.Home, true); phone.Raise(true); Click("phone_unlock"); Click("ui_open"); } if (page != PhonePage.Home) phone.Go(page); }
        public void ClosePhone() { if (!phoneUp) return; phoneUp = false; StopVoicemail(); phone.Raise(false); Click("phone_lock"); }
        bool Cracked => Beats.Chapter(beat) >= 3 || (G.World?.Hazards != null && G.World.Hazards.GlassBroken);
        int Minute => PhoneClock.Minute(beat, beatTime);
        void Notify(string sound) { SavePhone(); if (phoneUp) return; Refresh(); phone.Show(true); phone.Go(PhonePage.Home, true); phone.Peek(3.2f); Click(sound); }
        public void AddVoicemail(string id) { if (phoneState.Model.AddVoicemail(id, Minute)) Notify("phone_notify"); }
        public void AddMessage(string from, string lineId) { string who = string.Equals(from, T.Or("who_mom", "Mom"), StringComparison.OrdinalIgnoreCase) || string.Equals(from, "mom", StringComparison.OrdinalIgnoreCase) ? "mom" : from; bool mine = PhoneModel.IsMine(from) || string.Equals(from, T.Or("who_danny", "Danny"), StringComparison.OrdinalIgnoreCase); if (phoneState.Model.AddMessage(mine ? "danny" : who, lineId, T.Has(lineId) ? T.S(lineId) : lineId, Minute)) { if (mine) { SavePhone(); Click("phone_message_out"); } else Notify("phone_message_in"); } }
        public void AddNote(string id) { if (phoneState.Model.AddNote(id)) SavePhone(); }
        public void UnlockAlbum(string id) { if (phoneState.Model.Unlock((id ?? "").Replace("album_", ""))) SavePhone(); }
        public void ShowNote(string noteId) { AddNote(noteId); if (Top is NotesView) return; Click("ui_note"); Push(new NotesView(noteId)); }
        void SavePhone() { if (G.Game == null || G.Game.InMenu) return; var s = phoneState.Model.ToJson(); if (s == phoneSaved) return; phoneSaved = s; G.Game.Set("phone_seen", s); G.Game.Keep("phone_seen"); }
        void LoadPhone() { phoneSaved = G.Game?.Get("phone_seen", ""); phoneState.Model = PhoneModel.FromJson(phoneSaved); }
        void Refresh()
        {
            var s = phoneState; s.Minute = Minute; s.Live = live; s.Viewers = viewers; int ch = Beats.Chapter(beat); int runs = G.Game?.FinishedRuns ?? 0; s.Views = NgPlus.PageViews(runs); s.Unique = NgPlus.UniqueViewers(runs); s.Full = Later("c4.10"); s.Online = s.Minute < 451 || Later("c4.04"); s.Wifi = !(beat != null && beat.StartsWith("c4.10", StringComparison.Ordinal));
            s.Chat = chat; s.VoicemailLines ??= Lines; s.PlayVoicemail ??= PlayVoicemail; s.StopVoicemail ??= StopVoicemail; s.OpenNote ??= ShowNote; s.OpenAlbum ??= Album; s.Video ??= Video;
        }
        bool Later(string at) => beat != null && beat.Length > 4 && beat[0] == 'c' && char.IsDigit(beat[1]) && string.CompareOrdinal(Beats.Short(beat), at) >= 0;
        static void Album(string id) { Ev.Interacted?.Invoke(id == "normal_open" ? "album_normal_open" : "album_" + id); }

        readonly Dictionary<string, (List<string> ids, List<string> text)> pools = new();
        /// <summary>Lines of a voicemail in order: mom_vm2 -> mom_vm2_mom_01, _02 ...</summary>
        (List<string> ids, List<string> text) Pool(string id) { if (pools.TryGetValue(id, out var p)) return p; p = (new(), new()); for (int i = 1; i < 20; i++) { string l = $"{id}_mom_{i:00}"; if (!T.Has(l)) break; p.ids.Add(l); p.text.Add(T.S(l)); } pools[id] = p; return p; }
        IReadOnlyList<string> Lines(string id) => Pool(id).text;
        int playId;
        async void PlayVoicemail(string id)
        {
            int me = ++playId; var p = Pool(id); try
            {
                for (int i = 0; i < p.ids.Count; i++) { phone.VoicemailLine(id, i); float len = G.Audio?.Say(p.ids[i]) ?? 1.5f + p.text[i].Length * .06f; for (float t = 0; t < len + .35f; t += Time.deltaTime) { await Awaitable.NextFrameAsync(); if (this == null || me != playId) return; } }
                phoneState.Model.Heard(id); SavePhone(); phone.VoicemailLine(id, -1); Ev.Interacted?.Invoke("voicemail_" + id);
            }
            catch (OperationCanceledException) { }
        }
        void StopVoicemail() { if (phone.PlayingVoicemail == null) return; playId++; G.Audio?.StopVoice(); phone.VoicemailLine(phone.PlayingVoicemail, -1); }
        static readonly string[][] videos = { new[] { "c4_92_crowd_01", "c4_92_danny_01", "c4_92_crowd_02" }, new[] { "c4_92_danny_02", "c4_92_crowd_03" }, new[] { "c4_92_danny_03", "c4_92_crowd_04" }, new[] { "c4_92_danny_04" } };
        /// <summary>Home videos in the locked album. The picture stands still; the voices are the film.</summary>
        async void Video(int n)
        {
            int me = ++playId; if (n < 1 || n > videos.Length) { G.Audio?.StopVoice(); ClearSubtitles(); return; } Ev.Interacted?.Invoke("video_normal_" + n);
            try { foreach (var id in videos[n - 1]) { if (!T.Has(id)) continue; float len = G.Audio?.Say(id) ?? 0; if (len <= 0) { var l = G.Lines.Get(id); len = 1.4f + l.Text.Length * .06f; Subtitle(T.Or("who_" + l.Who, ""), l.Text, len); } for (float t = 0; t < len + .3f; t += Time.deltaTime) { await Awaitable.NextFrameAsync(); if (this == null || me != playId) return; } } Click("phone_record_off"); }
            catch (OperationCanceledException) { }
        }
        // a real picture of every clip he films tonight
        void OnClip(string id) => StartCoroutine(Snap()); System.Collections.IEnumerator Snap()
        {
            yield return new WaitForEndOfFrame(); var big = RenderTexture.GetTemporary(Screen.width, Screen.height, 0); ScreenCapture.CaptureScreenshotIntoRenderTexture(big); var rt = new RenderTexture(480, 270, 0) { name = "Clip" }; bool flip = SystemInfo.graphicsUVStartsAtTop; Graphics.Blit(big, rt, flip ? new Vector2(1, -1) : Vector2.one, flip ? new Vector2(0, 1) : Vector2.zero); RenderTexture.ReleaseTemporary(big);
            phoneState.Clips.Insert(0, (rt, viewers)); if (phoneState.Clips.Count > 12) { var o = phoneState.Clips[12]; phoneState.Clips.RemoveAt(12); if (o.picture is RenderTexture r) { r.Release(); Destroy(r); } }
        }

        // ---- minigames draw into a frame made of tape and paper, the title above, one line of help below
        public VisualElement OpenMinigame(string title, string hint) { layMini.Clear(); layMini.Show(true); var area = El.Div("mini-area"); area.pickingMode = PickingMode.Position; layMini.Add(El.Div("fill mini-dim")); layMini.Add(El.Div("mini", El.Txt(title ?? "", "sign mini-title"), area, El.Txt(hint ?? "", "mini-hint"))); return area; }
        public void CloseMinigame() { layMini.Clear(); layMini.Show(false); }

        // ---- pages the story opens
        ChannelFlow channel; EvidenceFlow evidence;
        public async Awaitable<string> Page(string id, PageArgs args, CancellationToken ct)
        {
            args ??= new PageArgs(); Page p; Func<bool> done;
            if (id == "channel") { channel = new ChannelFlow(e => { if (e.StartsWith("refresh", StringComparison.Ordinal)) Click("ui_click"); else if (e == "comment") Click("ui_chat"); args.Event?.Invoke(e); }, args.MayComment); p = new ChannelPage(channel, NgPlus.PageViews(G.Game?.FinishedRuns ?? 0)); done = () => false; }
            else if (id == "evidence") { var f = evidence = new EvidenceFlow(args.Seconds, args.RulerAt); p = new EvidencePage(args, f); done = () => f.Done; } else { Debug.LogWarning($"UI: no page '{id}'"); return null; }
            Push(p); try { while (p.IsOpen && !done()) await Awaitable.NextFrameAsync(ct); } finally { if (this != null) { Pop(p); channel = null; evidence = null; } } return "done";
        }

        // ---- the false ending
        FakeEnding fake; ScreenNudge nudge; float fakeLeft; RenderTexture creditsRt; CreditsRoll creditsRoll; UIDocument creditsDoc; PanelSettings creditsPanel; bool creditsWanted;
        public bool FakeNoticed => nudge != null && nudge.Noticed;
        public void Fake(string kind, float seconds)
        {
            if (kind != "ending") { Debug.LogWarning($"UI: Fake('{kind}') does not exist"); return; } EndFake(); if (seconds <= 0) return; var pic = ScreenTexture("credits"); creditsRoll = null; BuildCredits(); layHud.Add(fake = new FakeEnding(pic)); nudge = new ScreenNudge(); fakeLeft = Mathf.Min(seconds, 90f);
        }
        void EndFake() { if (fake == null) return; fake.RemoveFromHierarchy(); fake = null; }
        public Texture ScreenTexture(string id)
        {
            if (id != "credits") return null; if (creditsRt == null) { creditsRt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32) { name = "Credits on TV" }; creditsRt.Create(); (creditsDoc, creditsPanel) = Panel("Credits TV", -5, creditsRt); BuildCredits(); } creditsWanted = true; return creditsRt;
        }
        void BuildCredits() { var r = creditsDoc != null ? creditsDoc.rootVisualElement : null; if (r == null) return; if (creditsRoll != null && creditsRoll.parent == r) return; r.Clear(); r.Cls("ow tv"); r.Add(creditsRoll = new CreditsRoll(FakeCredits(), 58, "tv-roll") { Loop = true }); }
        /// <summary>The credits of a show that thanks you for staying.</summary>
        List<string> FakeCredits()
        {
            var r = new List<string>(); for (int i = 2; i <= 10; i++) { string id = $"c4_08_ui_{i:00}"; if (!T.Has(id)) continue; string s = T.S(id); if (s.Contains("{endings_seen}")) { if (G.Game == null || G.Game.FinishedRuns == 0) continue; var names = new List<string>(); for (int e = 1; e <= 8; e++) if (G.Game.EndingSeen(Endings.All[e - 1])) names.Add(T.S("ui_ending_" + e)); if (names.Count == 0) continue; s = s.Replace("{endings_seen}", string.Join("\n", names)); } r.Add(s); }
            for (int i = 0; i < chat.History.Count && i < 9; i += 3) { var b = "" + T.S("ui_credits_watched"); for (int k = i; k < Mathf.Min(i + 3, chat.History.Count); k++) if (!string.IsNullOrEmpty(chat.History[k].User)) b += "\n" + chat.History[k].User; r.Add(b); } return r;
        }

        // ---- death
        RenderTexture thumbRt; UIDocument thumbDoc; PanelSettings thumbPanel; readonly HashSet<int> usedTitles = new(); int deaths;
        public async Awaitable ShowDeath(DeathInfo info, CancellationToken ct)
        {
            deaths++; bool bot = G.Game?.Cmd != null && G.Game.Cmd.Autoplay; int ch = Beats.Chapter(beat); int seed = Environment.TickCount ^ deaths * 7919;
            var c = new DeathTitles.Case { Cause = info.Cause, Room = info.Room, Looked = info.LookedSeconds, Battery = G.Player != null ? G.Player.Battery / 100f : 1f, Total = deaths, Here = info.DeathsHere, Chapter = ch, Speedrun = G.Game != null && G.Game.Mode == GameMode.Speedrun };
            int n = DeathTitles.Pick(c, usedTitles, seed); usedTitles.Add(n); string title = T.S($"death_title_{n:00}"); Vector2 subject = Killer(info.Cause); Texture2D photo = Cheap(info.Frame);
            var rt = Thumb(ThumbLayout.Make(title, subject, seed), photo, G.Modes?.StreamerActive == true ? G.Modes.DeathCredit : null); await Awaitable.NextFrameAsync(); if (this == null) return; await Awaitable.NextFrameAsync(); if (this == null) return;
            string looked = info.LookedSeconds > 0 ? T.S("death_look", Num.Looked(info.LookedSeconds)) : null; bool over = false; Click("ui_thumbnail"); DeathPage p = null; p = Push(new DeathPage(rt, title, looked, bot ? .4f : 11f), () => over = true); p.Save = () => p.Saved(SaveThumb() ? T.S("ui_death_saved") : T.S("ui_death_notsaved"));
            try { while (!over) await Awaitable.NextFrameAsync(ct); } finally { if (this != null) { if (p.IsOpen) p.Close(); if (thumbDoc != null) { thumbDoc.rootVisualElement?.Clear(); thumbDoc.gameObject.SetActive(false); } if (photo != null) Destroy(photo); } }
        }
        RenderTexture Thumb(ThumbLayout l, Texture photo, string credit)
        {
            if (thumbRt == null) { thumbRt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32) { name = "Thumbnail" }; thumbRt.Create(); (thumbDoc, thumbPanel) = Panel("Thumbnail", -6, thumbRt); } thumbDoc.gameObject.SetActive(true); var r = thumbDoc.rootVisualElement; r.Clear(); r.Cls("ow"); r.Add(new ThumbView(l, photo, credit)); return thumbRt;
        }
        static Texture2D Cheap(Texture2D f) { if (f == null || !f.isReadable) return null; try { var p = f.GetPixels32(); CheapFilter.Apply(p, f.width, f.height); var t = new Texture2D(f.width, f.height, TextureFormat.RGBA32, false) { name = "Thumbnail photo", wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(p); t.Apply(false, true); return t; } catch (UnityException x) { Debug.LogWarning("UI: death frame cannot be read: " + x.Message); return null; } }
        /// <summary>Where the killer is in the frame that was shot at the moment of death.</summary>
        Vector2 Killer(string cause)
        {
            var cam = G.Player?.Cam; Vector3? at = null; if (cam == null || G.Enemies == null) return new Vector2(.5f, .45f); var pk = G.Enemies.Peeky;
            if (DeathLog.IsPeeky(cause) && pk?.Transform != null) at = pk.Transform.position + Vector3.up * 2.4f; else { float best = 36f; var l = G.Enemies.Mannequins; if (l != null) foreach (var m in l) { if (m?.Transform == null || !m.Visible) continue; var q = m.Transform.position + Vector3.up * 1.6f; if (cam.WorldToViewportPoint(q).z < .1f) continue; float d = (q - cam.transform.position).sqrMagnitude; if (d < best) { best = d; at = q; } } }
            return at.HasValue ? Project.Point(cam.WorldToViewportPoint(at.Value)) : new Vector2(.5f, .45f);
        }
        bool SaveThumb()
        {
            try
            {
                string dir = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures); if (string.IsNullOrEmpty(dir)) dir = Application.persistentDataPath; dir = Path.Combine(dir, "1 WATCHING"); Directory.CreateDirectory(dir);
                var old = RenderTexture.active; RenderTexture.active = thumbRt; var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); t.Apply(); RenderTexture.active = old; string f = Path.Combine(dir, $"thumbnail_{DateTime.Now:yyyyMMdd_HHmmss}.png"); File.WriteAllBytes(f, t.EncodeToPNG()); Destroy(t); Click("phone_photo"); return true;
            }
            catch (Exception x) { Debug.LogWarning("UI: could not save the thumbnail: " + x.Message); return false; }
        }
        void FreeTextures() { if (thumbRt) { thumbRt.Release(); Destroy(thumbRt); } if (creditsRt) { creditsRt.Release(); Destroy(creditsRt); } if (thumbPanel) Destroy(thumbPanel); if (creditsPanel) Destroy(creditsPanel); foreach (var (p, _) in phoneState.Clips) if (p is RenderTexture r) { r.Release(); Destroy(r); } phoneState.Clips.Clear(); }

        // ---- game events
        void OnRun()
        {
            CloseAll(); ResetPlay(); usedTitles.Clear(); deaths = 0; chat.Forget(); own.Clear(); tasks = null; LoadPhone(); book = null; counter.Big(false, false); hudOn = true; layPages.Op(1);
        }
        void ResetPlay() { hud.ResetPlay(); subtitles.Clear(); captions.Clear(); targets.Clear(); own.Clear(); fromList = false; order = null; phoneState.Tasks = null; EndFake(); CloseMinigame(); if (phoneUp) ClosePhone(); }
        void OnBeat(string id) { beat = id; beatTime = 0; if (!Beats.Short(id).StartsWith("c4.08", StringComparison.Ordinal)) EndFake(); if (Top is EndingPage) CloseAll(); }
        void OnDied(string cause) { ResetPlay(); if (choice != null) Pop(choice); }
        void OnCheckpoint(string id) { SavePhone(); }

        float volumeNoise; Vector2 look;
        void TickPlay(float dt, float udt)
        {
            bool play = Playing, frozen = dt <= 0; beatTime += dt; subtitles.Tick(dt); captions.Tick(dt); chat.Tick(dt); hud.Letters(dt); if (doneAt > 0 && (doneAt -= dt) <= 0) { if (own.RemoveAll(t => t.done) > 0 && !fromList) Show(new List<(string, string, bool)>(own)); }
            bool show = play && hudOn && !(Top is EndingPage or DeathPage) && fake == null; hud.Show(play); hud.Parts(show); hud.RecOn(show && rec); if (show && rec) { int m = Minute; float bright = G.Game?.Get("rec_stare", false) == true ? 1 : 0; hud.Rec.Tick(dt, G.Game.RunTime, m, PhoneClock.CameraBattery(m), G.Audio?.VoiceLevel ?? 0, bright, Calm); hud.TickNoise(Time.time, .05f * Val(Cfg.Grain, 1f), Calm || frozen); }
            hud.ChatAt(rec, hud.BarsOn); if (show && live && !phoneUp) hud.Chat(chat); hud.Tick(dt, show && live && !phoneUp); hud.Subtitles(subtitles, On(Cfg.SubtitleSpeakers, true), On(Cfg.Subtitles, true) ? Val(Cfg.SubtitleSize, 1f) : 0, Val(Cfg.SubtitleBack, .6f));
            var cam = G.Player?.Cam; var size = new Vector2(root.layout.width, root.layout.height); if (float.IsNaN(size.x) || size.x < 1) size = new Vector2(1920, 1080); if (cam != null) hud.Captions(captions, cam.transform.position, cam.transform.forward, Val(Cfg.SubtitleSize, 1f), Val(Cfg.SubtitleBack, .6f), size); else hud.Captions(captions, Vector3.zero, Vector3.forward, Val(Cfg.SubtitleSize, 1f), Val(Cfg.SubtitleBack, .6f), size);
            Marker(show, cam, size); hud.CenterDot(show && On(Cfg.CenterDot, true) && G.Player != null && G.Player.View == ViewMode.First && !phoneUp && Top == null && !hud.TitleBusy && fadeA < .9f);
            bool mini = G.Minigames != null && G.Minigames.Active; if (mini) hud.Prompt(null, 0, keyName); TickSkip(show, udt); TickRun(show);
            counter.Show(menu != null || (play && (live || rec) && hudOn && !(Top is DeathPage)) || Top is EndingPage);
            if (phone != null && (phoneUp || !phone.Gone)) { Refresh(); look = Vector2.Lerp(look, GameInput.MousePixels, 1 - Mathf.Exp(-udt * 9)); float walk = G.Player != null && phoneUp ? Mathf.Clamp01(GameInput.Move.magnitude) : 0; phone.Carry(udt, look, walk, Time.unscaledTime, Calm); phone.Tick(udt); if (phone.Gone) phone.Show(false); if (phoneState.Model.Version != phoneVersion) { phoneVersion = phoneState.Model.Version; SavePhone(); } }
            if (fake != null) { nudge.Tick(GameInput.MousePixels + GameInput.LookStick * udt * 900f, dt); fake.Move(nudge.Offset); if ((fakeLeft -= dt) <= 0) EndFake(); } if (creditsRoll != null && creditsWanted) creditsRoll.Tick(dt);
        }
        bool wasCut; float cutFor;
        /// <summary>The first two times he loses the controls he is told how to run it forward; later only when he presses something.</summary>
        void TickSkip(bool show, float udt)
        {
            bool cut = show && G.Story != null && G.Story.InCutscene && !(G.Net != null && G.Net.Active) && G.Game.Mode != GameMode.Speedrun && !G.Game.Paused, wake = false;
            if (cut) { cutFor += udt; if (!wasCut && cutFor > 2.5f) { wasCut = true; int n = G.Game.Meta("skip_hints", 0); if (n < 2) { G.Game.SetMeta("skip_hints", n + 1); wake = true; } } wake |= GameInput.Down(GameAction.Interact) || GameInput.Down(GameAction.Skip) || GameInput.Down(GameAction.Breathe) || GameInput.Down(GameAction.Crouch) || GameInput.Down(GameAction.HoldBreath); } else { wasCut = false; cutFor = 0; }
            hud.Skip(cut, wake, cut && G.Game.FastForward > 1.01f, udt, keyName);
        }
        void Marker(bool show, Camera cam, Vector2 size)
        {
            if (!show || cam == null || targets.Count == 0 || !GameRules.ShowsMarker(Diff) || phoneUp) { hud.Marker(false, default, 0, false); return; } Vector3 at = default; float best = float.MaxValue; foreach (var t in targets.Values) { float d = (t - cam.transform.position).sqrMagnitude; if (d < best) { best = d; at = t; } }
            var p = Project.Marker(cam.WorldToViewportPoint(at + Vector3.up * .2f), size, 110, out bool edge); hud.Marker(true, p, Mathf.Sqrt(best), edge);
        }

        // ---- speedrun
        SplitBook book; int splits = -1;
        void TickRun(bool show)
        {
            var m = G.Modes; bool on = show && m != null && m.SpeedrunActive && On(Cfg.SpeedrunTimer, true); if (on && (book == null || splits != m.Splits.Count)) { splits = m.Splits.Count; book = SplitBook.From(m.Splits); }
            hud.Run(on, on ? m.SpeedrunTime : 0, book, id => T.Or("ui_split_" + Beats.Short(id).Replace('.', '_'), Beats.Short(id)));
        }
    }
}
