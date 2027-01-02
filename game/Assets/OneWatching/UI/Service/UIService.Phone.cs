// The phone: what is on it, what stands where the bars are, who rings, and what his thumbs write.
using System;
using System.Collections.Generic;
using System.Threading;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        PhoneView phone; readonly PhoneState phoneState = new(); bool phoneUp; public bool PhoneOpen => phoneUp; string phoneSaved; int phoneVersion;
        public void OpenPhone(PhonePage page)
        {
            if (!phoneUp)
            {
                phoneUp = true; phoneState.Banner = null; Refresh(); if (Cracked != phoneState.Cracked) { phoneState.Cracked = Cracked; phone.RemoveFromHierarchy(); phone = new PhoneView(phoneState) { Sound = Click }; layPhone.Add(phone); Style(Cfg.UiScale); if (ring != null) phone.ShowCall(ring, ringKind); }
                phone.Show(true); phone.Go(PhonePage.Home, true); phone.Raise(true); Click("phone_unlock"); Click("ui_open");
            }
            if (page != PhonePage.Home) phone.Go(page);
        }
        /// <summary>Also ends the call he is in.</summary>
        public void ClosePhone() { if (ring != null && ring.Talking) EndCall(); if (!phoneUp || writing != null) return; phoneUp = false; if (byHand) StopVoicemail(); EndVideo(); phone.Calling(null); phone.Raise(false); Click("phone_lock"); }
        bool Cracked => PhoneLine.Cracked(beat) || (G.World?.Hazards != null && G.World.Hazards.GlassBroken);
        int Minute => PhoneClock.Minute(beat, beatTime);
        /// <summary>It looks out of the pocket for a moment, with one line on it.</summary>
        void Notify(string sound, string banner = null) { SavePhone(); if (phoneUp || ring != null) return; phoneState.Banner = banner; Refresh(); phone.Show(true); phone.Go(PhonePage.Home, true); phone.Peek(3.2f); Click(sound); }
        public void AddVoicemail(string id) { if (phoneState.Model.AddVoicemail(id, Minute, Signal)) Notify("phone_notify", T.S("ui_phone_voicemail")); else SavePhone(); }
        public void AddMessage(string from, string lineId)
        {
            string who = string.Equals(from, T.Or("who_mom", "Mom"), StringComparison.OrdinalIgnoreCase) || string.Equals(from, "mom", StringComparison.OrdinalIgnoreCase) ? "mom" : from; bool mine = PhoneModel.IsMine(from) || string.Equals(from, T.Or("who_danny", "Danny"), StringComparison.OrdinalIgnoreCase); string text = Side.Line(lineId); text = T.Has(text) ? T.S(text) : lineId;
            if (!phoneState.Model.AddMessage(mine ? "danny" : who, lineId, text, Minute, Signal)) return; if (mine) { SavePhone(); Click("phone_message_out"); } else { FirstTime.Now?.Writes(text); Notify("phone_message_in", PhoneView.Who(who) + ": " + text); }
        }
        public void AddNote(string id) { if (phoneState.Model.AddNote(id)) SavePhone(); }
        public void UnlockAlbum(string id) { if (id == "posted_lights") StartCoroutine(Snap(true)); if (phoneState.Model.Unlock((id ?? "").Replace("album_", ""))) SavePhone(); }
        public void ShowNote(string noteId) { AddNote(noteId); if (Top is NotesView) return; Click("ui_note"); FirstTime.Now?.Shows(T.S(NotesView.LineOf(noteId))); Push(new NotesView(noteId)); }
        void SavePhone() { if (G.Game == null || G.Game.InMenu) return; var s = phoneState.Model.ToJson(); if (s == phoneSaved) return; phoneSaved = s; G.Game.Set("phone_seen", s); G.Game.Keep("phone_seen"); }
        void LoadPhone() { phoneSaved = G.Game?.Get("phone_seen", ""); phoneState.Model = PhoneModel.FromJson(phoneSaved); }
        void ResetPhone() { otherLock = false; pools.Clear(); answers.Ask(null, 0, null); EndCall(); EndWriting(); StopVoicemail(); signal.Load(null); phoneState.List = null; listSaved = ""; phoneState.Banner = null; delivered = 0; }
        void Refresh()
        {
            var s = phoneState; s.Minute = Minute; s.Live = live; s.Viewers = viewers; int runs = G.Game?.NightsBefore ?? 0; s.Views = NgPlus.PageViews(runs); s.Unique = NgPlus.UniqueViewers(runs); s.Signal = Signal; s.Full = PhoneLine.Loads(Signal) || PhoneLine.At(beat) is { } e && PhoneLine.Loads(e); s.Plain = On(Cfg.PlainFont); phone.Calm = Calm; phone.Text(Val(Cfg.UiScale, 1f)); s.Stream = feed != null && feed.Picture != null ? feed.Picture : s.Live && s.Clips.Count > 0 ? s.Clips[0].picture : null;
            s.Chat = chat; s.Answers = answers; s.VoicemailLines ??= Lines; s.PlayVoicemail ??= id => PlayVoicemail(id, true); s.StopVoicemail ??= StopVoicemail; s.OpenNote ??= ShowNote; s.OpenAlbum ??= Album; s.Video ??= Video; s.CallOut ??= CallOut;
        }
        bool otherLock;
        void Album(string id)
        {
            // his thumb has typed four numbers by itself
            if (id == "normal_wrong") { if (!otherLock && Playing && Beats.Chapter(beat) >= 2 && G.Audio is { Speaking: false } && T.Has("c4_01_danny_03")) { otherLock = true; G.Audio.Say("c4_01_danny_03"); } return; }
            Ev.Interacted?.Invoke(id == "normal_open" ? "album_normal_open" : "album_" + id);
        }

        // ---- signal and list: both belong to the checkpoint, not to the phone. What was on it stays, what he knows goes back
        readonly SignalKeeper signal = new(); string listSaved = ""; int delivered;
        public PhoneSignal Signal { get => signal.Now; set { if (signal.Set(value)) SignalChanged(); KeepSignal(); } }
        void KeepSignal() { if (Playing) G.Game.Set("phone_signal", signal.Save()); }
        void SignalChanged()
        {
            if (signal.Now == PhoneSignal.None) return; foreach (var id in phoneState.Model.Waiting.ToArray()) AddVoicemail(id); if (signal.Now == PhoneSignal.Full && phoneState.Model.Deliver(Minute)) SavePhone();
        }
        void PhoneBeat(string id)
        {
            if (G.Game == null) return; string s = G.Game.Get("phone_signal", ""); if (s != signal.Save()) signal.Load(s); if (signal.Beat(id)) SignalChanged(); KeepSignal(); delivered = G.Game.Get("phone_delivered", 0);
            s = G.Game.Get("phone_list", ""); if (s != listSaved) { listSaved = s; phoneState.List = ReadList(s); }
        }
        static IReadOnlyList<ListLine> ReadList(string s) { try { return string.IsNullOrEmpty(s) ? null : JsonConvert.DeserializeObject<List<ListLine>>(s); } catch (JsonException) { return null; } }
        public void PhoneList(IReadOnlyList<ListLine> lines)
        {
            string s = lines == null ? "" : JsonConvert.SerializeObject(lines); if (s == listSaved) return; listSaved = s; phoneState.List = lines == null ? null : new List<ListLine>(lines); if (!Playing) return; G.Game.Set("phone_list", s); if (lines != null && lines.Count > 0) Click("ui_note");
        }

        // ---- voicemail. It plays from the speaker; with the phone in the pocket too, when the story starts it
        readonly Dictionary<string, (List<string> ids, List<string> text)> pools = new();
        /// <summary>Lines of a voicemail in order: mom_vm2 -> mom_vm2_mom_01, _02 ...</summary>
        (List<string> ids, List<string> text) Pool(string id) { if (pools.TryGetValue(id, out var p)) return p; p = (new(), new()); for (int i = 1; i < 20; i++) { string l = Side.Line($"{id}_mom_{i:00}"); if (!T.Has(l)) break; p.ids.Add(l); p.text.Add(T.S(l)); } pools[id] = p; return p; }
        IReadOnlyList<string> Lines(string id) => Pool(id).text;
        int playId; string playing; bool byHand; float playShare; readonly HoldKey stopKey = new(.6f), answerKey = new(), callKey = new();
        public float VoicemailHeard(string id) => phoneState.Model.Share(id);
        async void PlayVoicemail(string id, bool hand)
        {
            StopVoicemail(); int me = ++playId; var p = Pool(id); playing = id; byHand = hand; playShare = 0; stopKey.Drop(); try
            {
                for (int i = 0; i < p.ids.Count; i++) { phone.VoicemailLine(id, i); float len = G.Audio?.Say(p.ids[i]) ?? 1.5f + p.text[i].Length * .06f; for (float t = 0; t < len + .35f; t += Time.deltaTime) { playShare = PhoneLine.Share(p.text, i, t / len) * .999f; await Awaitable.NextFrameAsync(); if (this == null || me != playId) return; } }
                playing = null; phoneState.Model.Heard(id); G.Game?.SetMeta("vm_heard_" + id, true); SavePhone(); phone.VoicemailLine(id, -1); Ev.Interacted?.Invoke("voicemail_" + id); Ev.VoicemailStopped?.Invoke(id, 1f);
            }
            catch (OperationCanceledException) { }
        }
        /// <summary>Broken off. It can be heard again, from the start. Who has heard it to the end in an earlier run may stop it, and it counts.</summary>
        void StopVoicemail()
        {
            if (phone == null) return; if (playing == null) { if (phone.PlayingVoicemail != null) phone.VoicemailLine(phone.PlayingVoicemail, -1); return; } string id = playing; playing = null; playId++; G.Audio?.StopVoice(); float share = G.Game?.Meta("vm_heard_" + id, false) == true ? 1f : playShare; phoneState.Model.HeardTo(id, share); SavePhone(); phone.VoicemailLine(id, -1); Ev.VoicemailStopped?.Invoke(id, share);
        }
        static readonly string[][] videos = { new[] { "c4_92_crowd_01", "c4_92_danny_01", "c4_92_crowd_02" }, new[] { "c4_92_danny_02", "c4_92_crowd_03" }, new[] { "c4_92_danny_03", "c4_92_crowd_04" }, new[] { "c4_92_danny_04" } };
        /// <summary>Home videos in the locked album. The picture stands still; the voices are the film.</summary>
        async void Video(int n)
        {
            StopVoicemail(); int me = ++playId; if (n < 1 || n > videos.Length) { G.Audio?.StopVoice(); ClearSubtitles(); return; } Ev.Interacted?.Invoke("video_normal_" + n); watching = me;
            try { foreach (var id in videos[n - 1]) { if (!T.Has(id)) continue; float len = G.Audio?.Say(id) ?? 0; if (len <= 0) { var l = G.Lines.Get(id); len = l.ReadSeconds + .4f; Subtitle(T.Or("who_" + l.Who, ""), l.Text, len); } for (float t = 0; t < len + .3f; t += Time.deltaTime) { await Awaitable.NextFrameAsync(); if (this == null || me != playId) return; } } watching = 0; Click("phone_record_off"); }
            catch (OperationCanceledException) { }
        }
        /// <summary>The phone goes away in the middle of a video, or he goes to the menu: the voices go with it.</summary>
        void EndVideo() { bool on = watching != 0 && watching == playId; watching = 0; if (!on) return; playId++; G.Audio?.StopVoice(); ClearSubtitles(); } int watching;

        // ---- [E] Answer
        readonly Answers answers = new(); HoldPrompt askShown, stopShown, takeShown; public string Answering => answers.First;
        public void AnswerPrompt(string id, float seconds = 20f, string under = null) => answers.Ask(id, seconds, under);
        /// <summary>Nothing else wants this key right now: no thing in focus, no hiding place to leave, no pose to break.</summary>
        bool HandFree => (promptRaw == null || promptRaw.IndexOf("[" + keyName(GameAction.Interact) + "]", StringComparison.Ordinal) < 0) && G.Player != null && !G.Player.Dead && !G.Player.IsPosing && G.Player.HidingIn == null && Top == null && (G.Story == null || !G.Story.InCutscene) && (G.Minigames == null || !G.Minigames.Active);
        /// <summary>A click on the phone is a click on the phone.</summary>
        bool Clicks => phoneUp && Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool Hold(HoldKey k, bool free, float dt) { bool raw = writing != null; if (!k.Tick(free && !Clicks, raw ? GameInput.PressedRaw(GameAction.Interact) : GameInput.Down(GameAction.Interact), raw ? GameInput.HeldRaw(GameAction.Interact) : GameInput.Held(GameAction.Interact), dt)) return false; GameInput.ClearToggle(GameAction.Interact); return true; }
        HoldPrompt Prompter(ref HoldPrompt p, Action click) => p ??= new HoldPrompt { Clicked = click };
        static void Put(HoldPrompt p, VisualElement where) { if (p.parent != where) where.Add(p); else if (where.childCount > 0 && where[where.childCount - 1] != p) p.BringToFront(); }
        void Answer() { var id = answers.Take(); if (id == null) return; Click("ui_confirm"); askShown?.RemoveFromHierarchy(); Ev.Answered?.Invoke(id); }
        void TickPhone(float dt)
        {
            if (phone == null) return; hud.PhoneBox = phone.Case; Beside(); Feed(phoneUp && live && Playing && phone.At == PhonePage.Live); if (!Playing) { askShown?.RemoveFromHierarchy(); stopShown?.RemoveFromHierarchy(); return; } var chatBox = hud.Q(null, "chat"); bool inChat = hudOn && live && !phoneUp && chatBox != null;
            // a call goes before everything else
            if (ring != null)
            {
                ring.Tick(dt); if (ring.Rings) { var t = Prompter(ref takeShown, TakeCall); Put(t, phone.CallFoot); t.style.alignSelf = Align.Center; t.Set(T.S("ui_answer"), callKey.Share, false, keyName, true); if (Hold(callKey, Top == null && (G.Player == null || !G.Player.Dead) && (promptRaw == null || HandFree || G.Player.IsPosing), dt)) TakeCall(); else if (GameInput.Down(GameAction.Phone)) { ring.Decline(); Click("phone_lock"); } } else takeShown?.RemoveFromHierarchy();
                if (ring.Over) { var r = ring; if (r.Result is "missed" or "declined") phoneState.Model.MissCall(r.From, Minute); EndCall(); SavePhone(); }
            }
            string over = phoneUp ? phone.Resting : null; bool free = HandFree && ring == null, seen = over != null || inChat || phoneUp; answers.Tick(over, !free || !seen, dt); string now = answers.Now; chat.Keep(answers.Chat != null);
            if (now != null && seen && ring == null && playing == null) { var a = Prompter(ref askShown, Answer); Put(a, answers.Resting != null ? phone.PlaceFor(answers.Resting) : phoneUp ? phone.PlaceFor(null) : chatBox); a.Set(T.S("ui_answer"), answerKey.Share, !free, keyName, phoneUp); if (Hold(answerKey, free, dt)) Answer(); } else { askShown?.RemoveFromHierarchy(); answerKey.Drop(); }
            if (playing != null && ring == null && (phoneUp || chatBox != null && hudOn)) { var v = Prompter(ref stopShown, StopVoicemail); Put(v, phoneUp ? phone.PlaceFor(null) : chatBox); v.Set(T.S("ui_vm_stop"), stopKey.Share, !HandFree, keyName, phoneUp); if (Hold(stopKey, HandFree, dt)) StopVoicemail(); } else stopShown?.RemoveFromHierarchy();
            int d = G.Game.Get("phone_delivered", 0); if (d != delivered) { delivered = d; if (d > 0 && phoneState.Model.Deliver(d)) Notify("phone_buzz", T.S("ui_phone_deliveredat", PhoneView.Clock(d))); } if (callAt > 0 && (callAt -= dt) <= 0) { phone.Calling(T.S(PhoneLine.Refuses(Signal))); Click("phone_hangup"); }
        }

        PhoneFeed feed; void Feed(bool on) { if (on && feed == null) feed = PhoneFeed.Under(transform); if (feed != null) feed.Tick(on, G.Player?.Cam); }

        // ---- the phone takes the lower left. What is said and what can be done stands in the free room to the right of it
        bool beside; VisualElement subsBox, promptBox, runBox;
        void Beside()
        {
            float width = hud.layout.width; if (!phoneUp && !beside || !(width > 1)) return; subsBox ??= hud.Over.Q(null, "subs"); promptBox ??= hud.Q(null, "prompt"); runBox ??= hud.Q(null, "run"); beside = phoneUp;
            if (!beside) { foreach (var e in new[] { subsBox, promptBox }) { e.style.left = StyleKeyword.Null; e.style.right = StyleKeyword.Null; e.style.bottom = StyleKeyword.Null; } return; }
            float left = PhoneFrame.Right(width) + 34, right = 44, big = Val(Cfg.UiScale, 1f), side = (width - promptBox.parent.layout.width) / 2, pad = (width - left - right) * (1 - 1 / Mathf.Max(1, big)) / 2; // the prompt is enlarged about its middle
            subsBox.style.left = left; subsBox.style.right = right; promptBox.style.left = left - side + pad; promptBox.style.right = right - side + pad; if (runBox.resolvedStyle.display != DisplayStyle.None && runBox.layout.height > 1) subsBox.style.bottom = 128 + runBox.layout.height * big; else subsBox.style.bottom = StyleKeyword.Null;
        }

        // ---- calls
        Incoming ring; string ringKind; float callAt;
        void TakeCall() { if (ring == null || !ring.Rings) return; ring.Answer(); Click("phone_unlock"); }
        void EndCall() { if (ring == null) return; ring.HangUp(); ring = null; takeShown?.RemoveFromHierarchy(); phone.ShowCall(null, null); }
        void CallOut(string who) { if (callAt > 0) return; callAt = 1.6f; phone.Calling(T.S("ui_phone_calling")); Ev.Interacted?.Invoke("call_" + who); }

        // ---- pages of the phone the story waits for
        SelfWriting writing; void EndWriting() { if (writing == null) return; writing = null; phone.WriteDone(); }
        async Awaitable<string> OnPhone(string id, PageArgs args, CancellationToken ct)
        {
            string who = args.Thread != null && args.Thread.Count > 0 ? args.Thread[0] : "mom";
            if (id == "voicemail")
            {
                AddVoicemail(who); if (!phoneState.Model.Voicemails.Exists(v => v.Id == who)) return "nosignal"; PlayVoicemail(who, false); int me = playId; try { while (playing == who && me == playId) await Awaitable.NextFrameAsync(ct); } finally { if (this != null && playing == who && me == playId) StopVoicemail(); } return phoneState.Model.Share(who) >= 1f ? "heard" : "stopped";
            }
            if (id == "call")
            {
                if (!PhoneLine.Rings(Signal)) { Debug.LogWarning($"UI: '{who}' cannot ring, the phone has no line ({Signal})"); return "nosignal"; } EndCall(); StopVoicemail(); callKey.Drop(); var c = ring = new Incoming(who, args.Seconds); ringKind = Signal == PhoneSignal.WifiCalling ? "ui_phone_wificall" : "ui_phone_mobile"; Refresh(); phone.Show(true); if (!phoneUp) phone.Go(PhonePage.Home, true); phone.ShowCall(c, ringKind); Click("phone_buzz");
                try { while (c.Rings) await Awaitable.NextFrameAsync(ct); } finally { if (this != null && c.Rings && ring == c) EndCall(); } args.Event?.Invoke(c.Result); return c.Result;
            }
            OpenPhone(PhonePage.Messages); var w = writing = new SelfWriting(() => { args.Event?.Invoke("first"); return args.Write; }, G.Game?.Cmd != null && G.Game.Cmd.Autoplay ? FirstTime.Now?.Of(FirstTime.Thinks) ?? .5f : args.WriteAlone); int n = 0;
            w.Letter = on => Click("phone_type"); w.Typed = i => args.Event?.Invoke("typed:" + i); w.Send = t => { phoneState.Model.AddMessage("danny", "write:" + t, t, Minute, Signal); SavePhone(); Click("phone_message_out"); phone.WriteSent(); args.Event?.Invoke("sent:" + ++n); };
            phone.Write(w, args.Thread); GameInput.Suspend("phone_write"); try { while (!w.Done && writing == w) await Awaitable.NextFrameAsync(ct); } finally { GameInput.Resume("phone_write"); if (this != null && writing == w) EndWriting(); } return "sent";
        }
        /// <summary>While he writes every key is a letter, on whatever he holds; only the pause menu stays, and the answer key as long as one of her questions stands there.</summary>
        bool WriteInput(bool pause, float dt)
        {
            if (writing == null || Top != null) return false; if (pause && CanPause) { Pause(true); typed.Clear(); return true; }
            var k = Keyboard.current; var g = Gamepad.current; var m = Mouse.current; bool down = typed.Count > 0 || k != null && k.anyKey.wasPressedThisFrame || m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame), held = k != null && k.anyKey.isPressed || m != null && m.leftButton.isPressed;
            if (g != null) foreach (var b in new[] { g.buttonSouth, g.buttonEast, g.buttonWest, g.buttonNorth, g.leftShoulder, g.rightShoulder, g.leftTrigger, g.rightTrigger, g.dpad.up, g.dpad.down, g.dpad.left, g.dpad.right }) { down |= b.wasPressedThisFrame; held |= b.isPressed; }
            down |= GameInput.Hands.Came; held |= GameInput.Hands.Any; // both thumbs write
            if (answers.Now != null && (GameInput.HeldRaw(GameAction.Interact) || GameInput.PressedRaw(GameAction.Interact))) down = held = false;
            typed.Clear(); if (down) writing.Key(); if (Time.timeScale > 0f) writing?.Tick(held, dt); return true;
        }
    }
}
