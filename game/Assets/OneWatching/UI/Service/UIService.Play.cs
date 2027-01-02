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
            subtitles.Say(speaker, text, seconds, Mathf.RoundToInt(90 / Val(Cfg.SubtitleSize, 1f)));
        }
        /// <summary>The voice stopped. The words stay until they have been read; ResetPlay (death, menu) takes them away at once.</summary>
        public void ClearSubtitles() => subtitles.Release();
        public void Caption(string lineId, Vector3? pos, float seconds = 2f) { FirstTime.Now?.Hears(lineId, pos); if (!On(Cfg.Captions) || string.IsNullOrEmpty(lineId)) return; captions.Add(lineId, (T.Has(lineId) ? T.S(lineId) : lineId).Replace(", {direction}", ""), pos, seconds); } // where it comes from is the arrow beside it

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
        /// <summary>What real people write. It has a lane of its own at the edge, is never on Danny's phone, and is gone with the scene.</summary>
        public void StreamChat(string name, string text, Color? color = null) { if (string.IsNullOrWhiteSpace(text)) crowd.Forget(); else crowd.Add(name, text, color, false); } readonly ChatWindow crowd = new() { MaxRows = 4 };
        public void SetLiveHud(bool on) { live = on; if (!on) chat.ClearScreen(); }
        public void SetRecFrame(bool on) { rec = on; }
        VisualElement lids; float shut;
        /// <summary>He holds his eyes shut: a hand's breadth of dark red, never quite black, or nobody would dare to.</summary>
        void Eyelids(bool on, float dt) { shut = Mathf.MoveTowards(shut, on ? 1f : 0f, dt / .18f); if (shut <= 0f && lids == null) return; if (lids == null || lids.parent != layHud) { lids = El.Div("fill").Fill(new Color(.025f, .008f, .008f)); lids.pickingMode = PickingMode.Ignore; layHud.Insert(0, lids); } lids.Show(shut > 0f); lids.Op(shut * .985f); }
        public void SetViewers(int n) { n = Mathf.Max(0, n); if (n == viewers) return; int was = viewers; viewers = n; counter?.Set(n); if (n == 1 && was > 1 && live && Playing) G.Audio?.Sfx("ui_viewer_one", null, .8f); }
        public void Hud(bool visible) => hudOn = visible; public void Letterbox(bool on) => hud.Letterbox(on);
        string promptRaw;
        static readonly Func<GameAction, string> keyName = GameInput.Label; public void Prompt(string text, float hold01 = 0f) { promptRaw = text; hud.Prompt(text, hold01, keyName); }
        public void Toast(string text, float seconds = 3f) { hud.Toast(text, seconds); Says(text, seconds); }
        void OnVote(VoteInfo v) => Vote(v.Open ? T.S("tw_vote_open", v.Prompt) : null, v.Options, v.Counts, v.SecondsLeft); public void Vote(string prompt, string[] options, int[] counts, float secondsLeft) => hud.Vote(prompt, options, counts, secondsLeft);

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

        // a real picture of every clip he films tonight
        /// <summary>The 16:9 middle of the picture inside the window, 0..1. Bars and the ends of a very wide picture stay out of his clips.</summary>
        public static Rect ClipPart(Rect picture, int width, int height)
        {
            float wide = picture.width * width, high = picture.height * height; if (wide < 1f || high < 1f) return picture; float w = picture.width * Mathf.Min(1f, high * 16f / 9f / wide), h = picture.height * Mathf.Min(1f, wide * 9f / 16f / high); return new Rect(picture.center.x - w / 2f, picture.center.y - h / 2f, w, h);
        }
        void OnClip(string id) => StartCoroutine(Snap(false)); System.Collections.IEnumerator Snap(bool lights)
        {
            yield return new WaitForEndOfFrame(); var big = RenderTexture.GetTemporary(Screen.width, Screen.height, 0); ScreenCapture.CaptureScreenshotIntoRenderTexture(big); var rt = new RenderTexture(480, 270, 0) { name = "Clip" }; bool flip = SystemInfo.graphicsUVStartsAtTop; var part = ClipPart(ScreenShape.Now, Screen.width, Screen.height); Graphics.Blit(big, rt, new Vector2(part.width, flip ? -part.height : part.height), new Vector2(part.x, flip ? 1f - part.y : part.y)); RenderTexture.ReleaseTemporary(big);
            if (lights) { Free(ref phoneState.Lights); phoneState.Lights = rt; yield break; } phoneState.Clips.Insert(0, (rt, viewers)); if (phoneState.Clips.Count > 12) { var o = phoneState.Clips[12]; phoneState.Clips.RemoveAt(12); if (o.picture is RenderTexture r) { r.Release(); Destroy(r); } }
        }

        // ---- minigames draw into a frame made of tape and paper, the title above, one line of help below
        public VisualElement OpenMinigame(string title, string hint) { layMini.Clear(); layMini.Show(true); var area = El.Div("mini-area"); area.pickingMode = PickingMode.Position; layMini.Add(El.Div("fill mini-dim")); layMini.Add(El.Div("mini", El.Txt(title ?? "", "sign mini-title"), area, MiniHint(hint))); return area; } Label MiniHint(string hint) { float s = Mathf.Clamp(Val(Cfg.UiScale, 1f), .9f, 1.7f); var l = El.Txt(hint ?? "", "mini-hint").Font(Mathf.RoundToInt(26 * s)); l.style.maxWidth = Mathf.Min(1700f, 1100 * s); return l; }
        public void CloseMinigame() { layMini.Clear(); layMini.Show(false); }

        // ---- pages the story opens
        ChannelFlow channel; EvidenceFlow evidence;
        public async Awaitable<string> Page(string id, PageArgs args, CancellationToken ct)
        {
            args ??= new PageArgs(); if (id is "write" or "call" or "voicemail") return await OnPhone(id, args, ct); Page p; Func<bool> done;
            if (id == "channel") { channel = new ChannelFlow(e => { if (e.StartsWith("refresh", StringComparison.Ordinal)) Click("ui_click"); else if (e == "comment") Click("ui_chat"); args.Event?.Invoke(e); }, args.MayComment, args.Refreshed); p = new ChannelPage(channel, NgPlus.PageViews(G.Game?.NightsBefore ?? 0)); done = () => false; }
            else if (id == "credits") { p = Credits(args.Thread ?? Array.Empty<string>(), args.Frame); done = () => false; if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) { var c = p; p.schedule.Execute(() => { if (c.IsOpen) c.Close(); }).StartingIn(1200); } }
            else if (id == "speedcard") { if (G.Modes?.Card is not { } night) return null; CloseMinigame(); ClosePhone(); p = new SpeedCardPage(night, SaveCard); done = () => false; }
            else if (id == "views") { p = new ViewsPage(NgPlus.PageViews((G.Game?.FinishedRuns ?? 0) + (G.Game is { Mode: not GameMode.Story } ? 1 : 0)) /* only the story counts its nights; whoever has just watched another one is one more all the same */); done = () => false; }
            else if (id == "evidence") { var f = evidence = new EvidenceFlow(args.Seconds, args.RulerAt); p = new EvidencePage(args, f); done = () => f.Done; } else { Debug.LogWarning($"UI: no page '{id}'"); return null; }
            Push(p); try { while (p.IsOpen && !done()) await Awaitable.NextFrameAsync(ct); } finally { if (this != null) { Pop(p); channel = null; evidence = null; } } return p is SpeedCardPage card ? card.Answer : "done";
        }

        // ---- the false ending
        FakeEnding fake; ScreenNudge nudge; float fakeLeft; RenderTexture creditsRt; CreditsRoll creditsRoll; UIDocument creditsDoc; PanelSettings creditsPanel; bool creditsWanted;
        public bool FakeNoticed => nudge != null && nudge.Noticed;
        public void Fake(string kind, float seconds)
        {
            if (kind == "typing" || kind.StartsWith("typing:", StringComparison.Ordinal)) { typing = drafting = seconds; draft = kind.Length > 7 && T.Has(kind.Substring(7)) ? G.Lines.Get(kind.Substring(7)) : null; return; } if (kind != "ending") { Debug.LogWarning($"UI: Fake('{kind}') does not exist"); return; } EndFake(); if (seconds <= 0) return; var pic = ScreenTexture("credits"); creditsRoll = null; BuildCredits(); layHud.Add(fake = new FakeEnding(pic)); nudge = new ScreenNudge(); fakeLeft = Mathf.Min(seconds, 90f);
        }
        /// <summary>"user_4471829 is typing..." under the chat, or at the foot of her messages.</summary>
        float typing; Label typingRow; /** what she has begun and takes back, letter by letter */ Line draft; float drafting; int letters = -1;
        void TickTyping(float dt)
        {
            if (typing <= 0 && typingRow?.parent == null) return; typing -= dt; var at = typing <= 0 || !Playing ? null : phoneUp ? phone.At == PhonePage.Messages ? phone.PlaceFor(null) : null : live && hudOn ? hud.Q(null, "chat") : null; if (at == null) { typingRow?.RemoveFromHierarchy(); return; }
            typingRow ??= El.Txt("", "chat-text").Op(.6f); int n = draft == null ? 0 : Letters(1f - typing / drafting, draft.Text.Length); if (n != letters || typingRow.parent == null) { letters = n; typingRow.Set(n == 0 ? T.S("ui_chat_typing") : draft.User + ": " + draft.Text.Substring(0, n)); }
            if (typingRow.parent != at) at.Add(typingRow); else if (at[at.childCount - 1] is not (Label or HoldPrompt)) typingRow.BringToFront();
        }
        /// <summary>Written in the first third, looked at, and taken back in the last.</summary>
        public static int Letters(float share, int all) => share < .12f || share >= .98f ? 0 : share < .42f ? Mathf.CeilToInt(all * (share - .12f) / .3f) : share < .66f ? all : Mathf.Max(0, Mathf.CeilToInt(all * (1f - (share - .66f) / .3f)));
        void EndFake() { if (fake == null) return; fake.RemoveFromHierarchy(); fake = null; }
        public Texture ScreenTexture(string id)
        {
            if (id != "credits") return null; if (creditsRt == null) { creditsRt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32) { name = "Credits on TV" }; creditsRt.Create(); (creditsDoc, creditsPanel) = Panel("Credits TV", -5, creditsRt); BuildCredits(); } creditsWanted = true; return creditsRt;
        }
        void BuildCredits() { var r = creditsDoc != null ? creditsDoc.rootVisualElement : null; if (r == null) return; if (creditsRoll != null && creditsRoll.parent == r) return; r.Clear(); r.Cls("ow tv"); r.Add(creditsRoll = new CreditsRoll(FakeCredits(), 58, "tv-roll") { Loop = true }); }
        /// <summary>The credits of a show that thanks you for staying.</summary>
        List<string> FakeCredits()
        {
            var r = new List<string>(); for (int i = 2; i <= 10; i++) { string id = $"c4_08_ui_{i:00}"; if (!T.Has(id)) continue; string s = T.S(id); if (s.Contains("{endings_seen}")) { if (G.Game == null || G.Game.FinishedRuns == 0) continue; var names = new List<string>(); foreach (var e in Ended) if (EndingBook.Current.Of(e)?.Title is { } title) names.Add(T.S(title)); if (names.Count == 0) continue; s = s.Replace("{endings_seen}", string.Join("\n", names)); } r.Add(s); }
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
            string looked = info.LookedSeconds > 0 ? T.S("death_look", Num.Looked(info.LookedSeconds)) : null; bool over = false; Click("ui_thumbnail"); captions.Clear(); DeathPage p = null; p = Push(new DeathPage(rt, title, looked, bot ? FirstTime.Now?.DeathPage() ?? .4f : 11f, info.Views), () => over = true); p.Save = () => p.Saved(SaveThumb() ? T.S("ui_death_saved") : T.S("ui_death_notsaved"));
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
            var old = RenderTexture.active; RenderTexture.active = thumbRt; var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); t.Apply(); RenderTexture.active = old; bool ok = SavePicture(t, "thumbnail"); Destroy(t); if (ok) Click("phone_photo"); return ok;
        }
        void FreeTextures() { if (thumbRt) { thumbRt.Release(); Destroy(thumbRt); } if (creditsRt) { creditsRt.Release(); Destroy(creditsRt); } if (thumbPanel) Destroy(thumbPanel); if (creditsPanel) Destroy(creditsPanel); FreeClips(); }
        /// <summary>What he has filmed belongs to one night.</summary>
        void FreeClips() { foreach (var (p, _) in phoneState.Clips) { var t = p; Free(ref t); } phoneState.Clips.Clear(); Free(ref phoneState.Lights); }
        static void Free(ref Texture t) { if (t is RenderTexture r && r) { r.Release(); Destroy(r); } t = null; }

        // ---- game events
        void OnRun()
        {
            CloseAll(); ResetPlay(); usedTitles.Clear(); deaths = 0; chat.Forget(); crowd.Forget(); own.Clear(); tasks = null; FreeClips(); ResetPhone(); LoadPhone(); book = null; counter.Big(false, false); hudOn = true; layPages.Op(1);
        }
        void ResetPlay() { hud.ResetPlay(); subtitles.Clear(); captions.Clear(); targets.Clear(); own.Clear(); fromList = false; order = null; phoneState.Tasks = null; typing = 0; EndFake(); CloseMinigame(); EndCall(); EndWriting(); AnswerPrompt(null); ClosePhone(); }
        void OnBeat(string id) { beat = id; beatTime = 0; PhoneBeat(id); if (!Beats.Short(id).StartsWith("c4.08", StringComparison.Ordinal)) EndFake(); if (Top is CreditsPage or ViewsPage) CloseAll(); }
        void OnDied(string cause) { ResetPlay(); if (choice != null) Pop(choice); }
        void OnCheckpoint(string id) { SavePhone(); }

        float volumeNoise; Vector2 look;
        void TickPlay(float dt, float udt)
        {
            bool play = Playing, frozen = dt <= 0; beatTime += dt; subtitles.Tick(dt); captions.Tick(dt); Reader.Time = Mathf.Clamp(Val(Cfg.SubtitleTime, 1f), 1f, 2f); Reader.Behind = play && On(Cfg.Subtitles, true) ? subtitles.Behind : 0f; chat.Tick(dt); crowd.Tick(dt); hud.Letters(dt); if (doneAt > 0 && (doneAt -= dt) <= 0) { if (own.RemoveAll(t => t.done) > 0 && !fromList) Show(new List<(string, string, bool)>(own)); }
            bool show = play && hudOn && !(Top is CreditsPage or ViewsPage or DeathPage) && fake == null; hud.Show(play); hud.Parts(show); hud.RecOn(show && rec); if (show && rec) { int m = Minute; float bright = G.Game?.Get("rec_stare", false) == true ? 1 : 0; hud.Rec.Tick(dt, G.Game.RunTime, m, PhoneClock.CameraBattery(m), G.Audio?.VoiceLevel ?? 0, bright, Calm); hud.TickNoise(Time.time, .05f * Val(Cfg.Grain, 1f), Calm || frozen); }
            hud.ChatAt(rec, hud.BarsOn); hud.Crowd(crowd, show); if (show && live && !phoneUp) hud.Chat(chat); hud.Tick(dt, show && live && !phoneUp); hud.Subtitles(subtitles, On(Cfg.SubtitleSpeakers, true), On(Cfg.Subtitles, true) ? Val(Cfg.SubtitleSize, 1f) : 0, Val(Cfg.SubtitleBack, .6f));
            var cam = G.Player?.Cam; var size = new Vector2(root.layout.width, root.layout.height); if (float.IsNaN(size.x) || size.x < 1) size = new Vector2(1920, 1080); if (cam != null) hud.Captions(captions, cam.transform.position, cam.transform.forward, Val(Cfg.SubtitleSize, 1f), Val(Cfg.SubtitleBack, .6f), size); else hud.Captions(captions, Vector3.zero, Vector3.forward, Val(Cfg.SubtitleSize, 1f), Val(Cfg.SubtitleBack, .6f), size);
            if (choice != null && choice.IsOpen) { choice.Stand(Val(Cfg.UiScale, 1f), hud.SubsTop, size.y); hud.Options = choice.Place; } else hud.Options = default;
            Marker(show, cam, size); hud.CenterDot(show && On(Cfg.CenterDot, true) && G.Player != null && G.Player.View == ViewMode.First && !phoneUp && Top == null && !hud.TitleBusy && fadeA < .9f);
            bool mini = G.Minigames != null && G.Minigames.Active; if (mini) hud.Prompt(null, 0, keyName); TickSkip(show, udt); TickRun(show);
            int eyes = play && menu == null ? G.Coop?.WatchingMe ?? -1 : -1; counter.You(eyes, eyes >= 0 && G.Coop.FilmedByFriend); Eyelids(play && G.Coop is { EyesShut: true }, udt);
            counter.Show(menu != null || (play && (live || rec || eyes >= 0) && hudOn && !(Top is DeathPage or CreditsPage or ViewsPage)));
            DrawPhone(udt);
            TickPhone(dt); TickTyping(dt); if (fake != null) { nudge.Tick(GameInput.MousePixels + GameInput.LookStick * udt * 900f, dt); fake.Move(nudge.Offset); if ((fakeLeft -= dt) <= 0) EndFake(); } if (creditsRoll != null && creditsWanted) creditsRoll.Tick(dt);
        }
        // The drawn phone. It moves while it is open, rings, or looks out of the pocket with a message, and until it is back down. While his hand holds the thing itself out (he films, it is his light) a message waits: there is one phone, not two.
        VisualElement drawn; string banner; float looksOut, drawnA = 1f;
        void DrawPhone(float udt)
        {
            if (phone == null) return; if (phoneState.Model.Version != phoneVersion) { phoneVersion = phoneState.Model.Version; SavePhone(); } bool calls = ring != null; if (phoneState.Banner != banner) { banner = phoneState.Banner; looksOut = banner == null ? 0f : 3.2f; } if (phoneUp) looksOut = 0f;
            bool wanted = OnePhone.Wanted(phoneUp, calls, looksOut), held = OnePhone.Held && !phoneUp && !calls; float a = Mathf.MoveTowards(drawnA, held ? 0f : 1f, udt * 7f); if (a != drawnA) phone.Op(drawnA = a);
            if (!wanted && (phone.Gone || held && a <= 0f)) { if (OnePhone.Drawn) { OnePhone.Away(); phone.Show(false); } if (looksOut <= 0f) phoneState.Banner = banner = null; return; } if (!OnePhone.Drawn) phone.Show(true); if (!held) looksOut -= udt;
            Refresh(); look = Vector2.Lerp(look, GameInput.MousePixels, 1 - Mathf.Exp(-udt * 9)); float walk = G.Player != null && phoneUp ? Mathf.Clamp01(GameInput.Move.magnitude) : 0; phone.Carry(udt, look, walk, Time.unscaledTime, Calm); phone.Tick(udt);
            if (drawn == null || drawn.parent != phone) drawn = phone.Q(null, "phone"); var at = drawn.style.translate.value; OnePhone.Draw(new Vector2(at.x.value, at.y.value), drawn.style.rotate.value.angle.value, calls);
        }
        bool wasCut; float cutFor;
        /// <summary>The first two times he loses the controls he is told how to run it forward; later only when he presses something.</summary>
        void TickSkip(bool show, float udt)
        {
            bool cut = show && G.Story != null && G.Story.InCutscene && !(G.Net != null && G.Net.Active) && G.Game.Mode != GameMode.Speedrun && !G.Game.Paused, wake = false;
            if (cut) { cutFor += udt; if (!wasCut && cutFor > 2.5f) { wasCut = true; int n = G.Game.Meta("skip_hints", 0); if (n < 2) { G.Game.SetMeta("skip_hints", n + 1); wake = true; } } wake |= GameInput.Down(GameAction.Interact) || GameInput.Down(GameAction.Skip) || GameInput.Down(GameAction.Breathe) || GameInput.Down(GameAction.Crouch) || GameInput.Down(GameAction.HoldBreath) || GameInput.Hands.Came; } else { wasCut = false; cutFor = 0; }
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
            hud.Run(on, on ? m.SpeedrunTime : 0, On(Cfg.SpeedrunSplits) ? book : null, id => T.Or("ui_split_" + Beats.Short(id).Replace('.', '_'), Beats.Short(id)));
        }
    }
}
