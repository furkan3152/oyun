using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// -habit first: somebody who plays this night for the first time (-pace 0 quick and used to such games, 1 slow and careful; without it .5). He knows nothing but what the game has told him. Every second he stands still has a name, and "FIRST" in the log counts them for each scene.
    /// What he does and why: FirstTime. What he cannot do: be afraid, be bored, be stuck in his head, walk a wrong way in a chase.
    /// </summary>
    public sealed partial class AutoplayBot
    {
        FirstTime first; readonly SortedDictionary<string, float> spent = new(StringComparer.Ordinal); readonly Dictionary<string, int> noted = new();
        /** rooms he has been in, by day and in the night: dark it is another room */ readonly HashSet<string> been = new(); readonly HashSet<string> judged = new(), triedDoor = new(); readonly List<(Vector3 at, string why)> places = new(); readonly Queue<(string text, float till)> said = new();
        float stand, sweep, sweptAt, listenRest, mailRest, hunts, calm = 99f, lingers, searched, placeAge, errandMost = 12f, captionTill, pageFor = NoteTime; string standsFor, firstRoom, aimText = "", lastText = ""; Vector3? standsAt; bool unplanned, fresh, dark, wasAfter, pageSeen; float temptAt, speed0; string diedIn;
        /// <summary>Words that matter: everybody's but his own.</summary>
        static bool Matters(string id) => G.Lines != null && G.Lines.Has(id) && G.Lines.Get(id).Who is not ("danny" or "ui" or "chat" or "peeky_breath");

        void BecomesFirst()
        {
            if (habits is not { First: true }) { FirstTime.Now = null; return; } first = FirstTime.Now = new FirstTime(GameState.Args.Num("pace", .5f), (int)GameState.Args.Num("seed", 1)); speed0 = GameState.Args.Num("speed", 1f); Ev.ObjectiveChanged += OnAim; Debug.Log(FormattableString.Invariant($"FIRST TIME pace {first.Pace:0.00}"));
        }
        void NoLongerFirst() { if (first == null) return; Ev.ObjectiveChanged -= OnAim; FirstTime.Now = null; first = null; }
        void OnAim(string id, string text, Vector3? at) { if (text == aimText) return; aimText = text ?? ""; if (first == null) return; unplanned |= has; if (Runs(G.Player)) { Spend("starts", first.Of(FirstTime.React), null, 0f); return; } /* one word, and it says everything */ Spend("reads the task", first.Reading(Line.Words(text)) + first.Of(FirstTime.React), null, 0f); }
        void Spend(string why, float seconds, Vector3? at, float turns) { if (seconds <= 0f) return; stand = Mathf.Max(0f, stand) + seconds; standsFor = why; standsAt = at; sweep = turns; sweptAt = 0f; }
        void TellFirst(string id) { if (first == null || spent.Count == 0) return; Debug.Log("FIRST " + id + string.Concat(spent.Select(x => FormattableString.Invariant($" {x.Key.Replace(' ', '_')}={x.Value:0.0}")))); spent.Clear(); noted.Clear(); }
        void Count(string why, float dt) => spent[why] = (spent.TryGetValue(why, out float s) ? s : 0f) + dt; void Note(string what) { Count("n:" + what, 1f); }

        readonly HashSet<string> knows = new();
        void FirstGoal(BotGoal g) { if (first == null) return; if (beat != diedIn) first.Again = 0; choosing = -1f; if (g.Id != null) judged.Add(g.Id); /* what he works at for the story is no curiosity any more: he does not open a valve he has just opened */ unplanned = true; fresh = knows.Add($"{beat} {g.Kind} {g.Id} {G.World?.RoomAt(g.Target + Vector3.up * .3f)}"); /* the same place told again, or a friend who walks about: he need not think again */ places.Clear(); searched = 0f; stand = standsFor is "reads the task" or "his death" ? stand : 0f; }
        void FirstDeath() { if (first == null) return; if (goal.Kind == "pose") deathsPosing++; if (errand == "hide" && errandId != null) failedMe.Add(errandId); diedIn = beat; first.Again++; places.Clear(); stand = 0f; Spend("his death", first.Of(FirstTime.Thinks), null, 0f); }
        void FirstSpeech(string id, float seconds)
        {
            if (first == null || G.Lines == null || !G.Lines.Has(id)) return; lastText = G.Lines.Get(id).Text; said.Enqueue((lastText, t + 25f)); if (!Matters(id)) return; float needs = Mathf.Min(seconds, first.Reading(Line.Words(lastText)) + .4f); captionTill = Mathf.Max(captionTill, t + needs);
            if (stand <= 0f && !After(G.Player) && has && goal.Kind is "goto" or "interact" && first.Does(FirstTime.StopsForWords)) Spend("reads captions", needs, null, 0f);
        }
        /// <summary>Somebody is after him, and he can know it: near, or in a chase.</summary>
        bool After(IPlayer p)
        {
            if (p == null || !p.Transform || G.Enemies is not { } e) return false; if (Hunter(p) != null) return true; if (e.Peeky is not { Visible: true, Lethal: true } he || !he.Transform) return false; float far = (he.Transform.position - p.EyePos).magnitude; return he.State == PeekyState.Chase && far < 30f || he.State is PeekyState.Approach or PeekyState.Search && far < 10f;
        }
        bool Runs(IPlayer p) => After(p) || aimText.Contains("RUN", StringComparison.Ordinal);
        float FirstSpeed(IPlayer p) { if (Runs(p)) return 1f; if (t < captionTill) return first.At(FirstTime.Reads); return first.At(dark && !been.Contains(RoomKey(firstRoom)) ? FirstTime.Creeps : FirstTime.Walks); }
        string RoomKey(string room) => room == null ? null : (Beats.Chapter(beat) is 0 or 1 ? "day " : "night ") + room;

        /// <summary>A chase is only right near the speed of life: this machine is slow, and the frames would be too coarse for him. Asked at a repair as well.</summary>
        void Slows(float dt)
        {
            if (first == null) return; var p = G.Player; bool hunting = G.Enemies is { AnyoneHunting: true }, after = After(p);
            hunts = hunting || after ? 4f : hunts - dt; if (speed0 > 1f && G.Game is GameState clock) { float want = hunts > 0f ? Beats.Short(beat) == "c5.02" ? 1f : Mathf.Min(2f, speed0) : speed0; if (!Mathf.Approximately(clock.BaseTimeScale, want)) clock.BaseTimeScale = want; }
        }
        /// <summary>True: this frame belongs to what a beginner does, not to the story.</summary>
        bool BeginsAnew(IPlayer p, float dt)
        {
            if (first == null || !p.Transform) return false; while (said.Count > 0 && said.Peek().till < t) said.Dequeue(); bool after = After(p), hunting = G.Enemies is { AnyoneHunting: true };
            calm = after || hunting && p.HidingIn != null ? 0f : calm + dt; if (p.HidingIn == null) { lingers = first.Of(FirstTime.Lingers); wanted = 0f; }
            string room = G.World?.RoomAt(p.Transform.position); dark = (G.World?.LightAt(p.Transform.position + Vector3.up * 1.2f, false) ?? 1f) < .15f;
            if (p.Locked || p.CameraTaken || p.IsPosing || p.View == ViewMode.Webcam || p.HidingIn != null || G.Story is { InCutscene: true } || G.UI?.Answering != null && answers || has && goal.Kind is "lead" or "pose" or "write" or "answer") { if (stand > 0f && !GameInput.Suspended && standsFor is not ("his death" or "reads the task")) stand = 0f; if (p.Locked || p.CameraTaken || p.HidingIn != null) wasAfter = after; firstRoom = room; return false; }

            if (after && !wasAfter) { wasAfter = true; places.Clear(); stand = 0f; Spend("starts", first.Of(calm > 20f || noted.Count == 0 ? FirstTime.Startle : FirstTime.React), Threat(p), 0f); noted["hunt"] = 1; if (errand != null && errand != "hide") EndErrand(); if (errand == null && MayHide() && first.Does(FirstTime.Hides)) HideSomewhere(p); }
            else if (!after && calm > 3f) wasAfter = false;
            // a page before his eyes: that is the frame of the bot below, which asks PageTime how long
            if (GameInput.Suspended) return false;
            if (stand > 0f) { Stands(p, dt); return true; } if (after || Runs(p)) { unplanned = false; firstRoom = room; if (room != null) been.Add(RoomKey(room)); first.Forgets(); return false; } // he runs, and looks at nothing
            if (errand != null) { firstRoom = room; return false; }

            if (room != null && room != firstRoom) { firstRoom = room; if (been.Add(RoomKey(room)) && goal.Kind is not ("hold" or "hide" or "minigame" or "choose")) { Spend("looks round", first.Of(FirstTime.Across) * (dark ? 1.25f : 1f), null, 150f); return true; } }
            if ((listenRest -= dt) <= 0f && first.Noise(out string noise, out var from) && Beats.Chapter(beat) >= 2) { noted.TryGetValue(noise, out int n); noted[noise] = n + 1; if (from is { } f && (f - p.EyePos).magnitude < 30f && goal.Kind is not ("hold" or "hide" or "minigame" or "choose") && first.StillListens(n + Heard())) { listenRest = 12f; Spend("listens", first.Of(FirstTime.Listens), f, 0f); Note("noise"); return true; } }
            if ((mailRest -= dt) <= 0f && first.Mail > 0 && !hunting && has && goal.Kind is "goto" or "interact" or "wait" && G.UI is { PhoneOpen: false }) { mailRest = 6f; int words = first.TakeMail(); if (first.Does(FirstTime.ReadsMail)) { Spend("reads messages", first.Page(words), null, 0f); G.UI.OpenPhone(PhonePage.Messages); return true; } }

            if (unplanned && has) { unplanned = false; bool straight = Plans(p, room); fresh = false; if (!straight) return true; }
            if (places.Count > 0) { Searches(p, dt); return true; }
            if (has && goal.Kind is "goto" or "interact" or "wait" && !Runs(p) && !hunting && errand == null && Tempted(p, room)) return true; return false;
        }
        int Heard() { int n = 0; foreach (var v in noted.Values) n += v; return n / 3; }
        Vector3? Threat(IPlayer p) => Hunter(p) ?? (G.Enemies?.Peeky is { Visible: true } he && he.Transform ? he.Transform.position + Vector3.up * 2f : null);
        void Stands(IPlayer p, float dt)
        {
            stand -= dt; sweptAt += dt; Count(standsFor, dt); stall.Progress($"first {standsFor} {(int)t / 20}"); if (held != null) Release(); p.BotMove(Vector3.zero, false); var ahead = Vector3.ProjectOnPlane(p.LookDir, Vector3.up).normalized;
            if (standsAt is { } at) p.AimAt(at); else if (sweep > 0f) { float whole = sweptAt + Mathf.Max(0f, stand), k = whole > 0f ? sweptAt / whole : 1f; if (sweptAt <= dt * 1.5f) sweptFrom = ahead; p.AimAt(p.EyePos + Quaternion.Euler(0f, Mathf.Sin(k * Mathf.PI * 2f) * sweep * .5f, 0f) * sweptFrom * 5f + Vector3.down * .5f); }
            if (stand <= 0f && standsFor == "reads messages" && G.UI is { PhoneOpen: true }) G.UI.ClosePhone();
        }
        Vector3 sweptFrom;

        /// <summary>He has been told something new. Does he see it, does he know the way, or must he look for it? False: he stands first.</summary>
        bool Plans(IPlayer p, string room)
        {
            places.Clear(); searched = 0f; if (goal.Kind is "wait" or "skip" or "write" or "answer" or "phone" or "breathe" or "lead" or "choose" or "minigame") return true; if (Runs(p)) return true; if (!fresh) { Spend("sees it", first.Of(FirstTime.React), null, 0f); return false; }
            if (goal.Kind is "look" or "look_away" or "press" or "film") { Spend("understands", first.Of(FirstTime.Thinks) + first.Of(FirstTime.React), null, 0f); return false; }
            var at = goal.Target; if (at == default) foreach (var i in Interactables.All) if (i.Id == goal.Id) at = i.Focus; if (at == default) { Spend("understands", first.Of(FirstTime.Thinks), null, 0f); return false; }
            float far = Flat(at - p.Transform.position); if (goal.Kind == "goto" && far < 3f || goal.Kind is "hold" && far < 3f) { Spend("understands", first.Of(FirstTime.React), null, 0f); return false; }
            if (goal.Kind is "hide" or "pose" or "crouch") { Spend("looks for a place", first.Finds(3), null, 90f); return false; }
            string there = G.World?.RoomAt(at + Vector3.up * .3f); int among = Interactables.All.Count(i => i.Enabled && i.Range < 20f && i.Id != goal.Id && (i.Focus - at).magnitude < 9f);
            if (Seen(p, at)) { Note("seen"); Spend("finds it", first.Finds(among), null, 60f); return false; }
            Layout.Room hall = there != null && G.Layout != null && G.Layout.Rooms.TryGetValue(there, out var r) ? r : null; bool named = FirstTime.Names(aimText, hall) || said.Any(s => FirstTime.Names(s.text, hall)), put = G.Things?.Def(goal.Id ?? "") != null && G.Things.Where(goal.Id) != ThingAt.Hook /* he has laid it there himself */, known = been.Contains("day " + there) || been.Contains("night " + there), marked = G.Game?.Difficulty == Difficulty.Viewer;
            if (there == room || far < 12f) { Note("searched here"); Here(p, at, there ?? room, first.Count(FirstTime.PlacesHere)); Spend("thinks", first.Of(FirstTime.Thinks), null, 90f); return false; }
            if (named && known || put || marked) { Note("knows the way"); Spend("finds the way", first.Of(FirstTime.Way), null, 90f); return false; }
            bool signs = named && FirstTime.Signed(hall); Note(named ? "named" : known ? "not told where" : "blind"); Rooms(p, there, far, first.Count(signs ? FirstTime.RoomsSigned : FirstTime.RoomsBlind)); Spend("thinks", first.Of(FirstTime.Thinks) + first.Of(FirstTime.Way), null, 120f); return false;
        }
        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
        /// <summary>It stands in light and nothing is before it, or it is near enough for the torch.</summary>
        bool Seen(IPlayer p, Vector3 at)
        {
            if (G.World == null) return true; var up = goal.Kind == "interact" ? at : at + Vector3.up * 1.1f; float far = (up - p.EyePos).magnitude; if (far > 30f || Mathf.Abs(at.y - p.Transform.position.y) > 3f) return false; bool lit = G.World.LightAt(up, false) > .25f; return far < (lit ? 22f : 7f) && G.World.CanSee(p.EyePos, Vector3.Lerp(up, p.EyePos, .12f));
        }
        /// <summary>The likely places of the room, the nearest first: what has a prompt, and the corners, desks and shelves things lie on.</summary>
        void Here(IPlayer p, Vector3 at, string room, int most)
        {
            var may = new List<Vector3>(); foreach (var i in Interactables.All) if (i.Enabled && i.Range < 20f && i.Id != goal.Id && G.World?.RoomAt(i.Focus) == room) may.Add(i.Focus); if (G.Layout != null) foreach (var a in G.Layout.Anchors.Values) if (a.Room == room) may.Add(a.Pos + Vector3.up); Takes(p, at, may, most, 14f, "searches here");
        }
        /// <summary>Rooms he could mean, closets and cubicles left out: the nearest he has not seen tonight, on this storey, and not much further than the right one.</summary>
        void Rooms(IPlayer p, string right, float far, int most)
        {
            if (G.Layout == null) return; var may = new List<Vector3>(); float y = p.Transform.position.y; foreach (var r in G.Layout.Rooms.Values) if (r.Id != right && r.Id != firstRoom && !r.Outdoor && r.XZ.width * r.XZ.height > 25f && Mathf.Abs(r.Y - y) < 1.5f && !been.Contains(RoomKey(r.Id))) may.Add(r.Center); int open = Takes(p, goal.Target, may, most, Mathf.Clamp(far * 1.2f, 15f, 45f), "searches rooms");
            if (open >= most) return; may.Clear(); foreach (var a in G.Layout.Anchors.Values) if (a.Room != right && Mathf.Abs(a.Pos.y - y) < 1.5f && looked.All(x => Flat(x - a.Pos) > 9f)) may.Add(a.Pos); Takes(p, goal.Target, may, most, Mathf.Clamp(far * 1.2f, 15f, 45f), "searches the halls"); // the shops are shut: then along the fronts, where he has not looked
        }
        readonly List<Vector3> looked = new();
        int Takes(IPlayer p, Vector3 right, List<Vector3> may, int most, float reach, string why)
        {
            Debug.Log(FormattableString.Invariant($"LOOKS FOR {goal.Kind} {goal.Id} in {G.World?.RoomAt(right + Vector3.up * .3f)}, {Flat(right - p.Transform.position):0} m, from {firstRoom}, at most {most} places ({why}): \"{aimText}\""));
            var from = p.Transform.position; while (places.Count < most && may.Count > 0)
            {
                int best = 0; for (int i = 1; i < may.Count; i++) if ((may[i] - from).sqrMagnitude < (may[best] - from).sqrMagnitude) best = i; var at = may[best]; may.RemoveAt(best); if (Mathf.Abs(at.y - p.Transform.position.y) > 3f || Flat(at - from) > reach) continue; if (why == "searches here" && Flat(at - from) < 2f || Flat(at - right) < 1.5f) continue;
                part.Clear(); if (G.World == null || !G.World.TryPath(from, at, part) && !G.World.TryPath(from, at + Vector3.down, part) || part.Count == 0 || Length(part) > reach * 1.8f) continue; places.Add((at, why)); from = part[^1]; may.RemoveAll(x => Flat(x - at) < (why == "searches here" ? 2.5f : 9f));
            }
            placeAge = 0f; planAt = 0; path.Clear(); return places.Count;
        }
        static float Length(List<Vector3> way) { float d = 0f; for (int i = 1; i < way.Count; i++) d += (way[i] - way[i - 1]).magnitude; return d; }
        void Searches(IPlayer p, float dt)
        {
            var (at, why) = places[0]; Count(why, dt); searched += dt; placeAge += dt; stall.Progress($"first searches {places.Count} {(int)placeAge / 20}"); Duck(p); if (G.UI is { PhoneOpen: true }) G.UI.ClosePhone();
            if (Seen(p, goal.Target) && goal.Target != default && searched > 1f) { places.Clear(); Spend("finds it", first.Of(FirstTime.React), goal.Target, 0f); path.Clear(); planAt = 0; goalAge = 0f; Note("found on the way"); return; }
            var kept = goal; float age = goalAge; bool done; try { goal = new BotGoal { Kind = "goto", Target = at }; goalAge = placeAge; done = Walk(p, why == "searches here" ? 1.6f : 3.5f, false) || placeAge > 30f; } finally { goal = kept; goalAge = age; }
            if (!done && why == "searches rooms" && G.World?.RoomAt(p.Transform.position) is { } now && now == G.World.RoomAt(at)) done = true; // from the door one sees that it is not here
            if (!done) return; looked.Add(at); places.RemoveAt(0); placeAge = 0f; if (held != null) Release(); path.Clear(); planAt = 0; goalAge = 0f; Spend(why, first.Of(FirstTime.Checks), why == "searches here" ? at : null, 120f); Note("wrong places");
        }

        bool MayHide() => has && goal.Kind is "goto" or "interact" or "wait" && !Runs(G.Player) || has && goal.Kind is "goto" or "interact" && G.Enemies?.Peeky is { State: PeekyState.Approach or PeekyState.Search };
        void HideSomewhere(IPlayer p)
        {
            IInteractable near = null; var me = p.Transform.position; foreach (var i in Interactables.All) if (i.Enabled && i.Id != null && !failedMe.Contains(i.Id) /* he died in there, or on the way: not there again */ && G.Layout != null && G.Layout.Hide.ContainsKey(i.Id) && Mathf.Abs(i.Focus.y - me.y) < 2.4f && (i.Focus - me).magnitude < 12f && (near == null || (i.Focus - me).sqrMagnitude < (near.Focus - me).sqrMagnitude)) near = i; if (near == null) return; part.Clear(); if (G.World == null || !G.World.TryPath(me, near.Focus, part)) return;
            BeginErrand("hide", near.Id, near.Focus, first.Of(FirstTime.Lingers)); Note("hid by himself");
        }
        void BeginErrand(string what, string id, Vector3 at, float stay) { errand = what; errandId = id; errandTo = at; errandAge = 0f; stays = stay; wasIn = used = false; errandMost = 12f; Release(); path.Clear(); planAt = 0; Debug.Log(FormattableString.Invariant($"ERRAND {what} {id} in {beat} t={t:0.0} (first)")); }
        /// <summary>Hidden on his own account he counts from the moment nobody is heard any more, and never longer than a minute.</summary>
        void StaysHidden() { if (first != null && errand == "hide" && wasIn && calm < .1f && errandAge < 45f) stays = Mathf.Max(stays, lingers); }
        /// <summary>The story goes on, but he does not know that it is over: does he come out of his closet now?</summary>
        float wanted; // how long the story has wanted him out: a goal that is set anew every few seconds must not keep him in there for ever
        bool ComesOut() { if (first == null) return goalAge > .5f; wanted += Time.deltaTime; Count("sits on in hiding", Time.deltaTime); stall.Progress("first hides " + (int)t / 20); return wanted > 45f || Mathf.Min(wanted, calm) > lingers; }

        /// <summary>What he comes by: a thing that can be used, a door he has not tried. He decides once for each.</summary>
        bool Tempted(IPlayer p, string room)
        {
            var me = p.Transform.position; if (t < temptAt) return false; temptAt = t + .5f; foreach (var i in Interactables.All) { if (!i.Enabled || i.Id == null || i.Range > 20f || i is IDoor || i.Id.StartsWith("hook_", StringComparison.Ordinal) /* what he has just taken he does not hang back */ || i.Id.StartsWith("lift_", StringComparison.Ordinal) /* nor does he ride away from what he is about */ || i.Id == goal.Id || i.Id is "d_main" or "answer_phone" or "peeky_hand" or "tape_tap" or "tape_ask" || (i.Focus - me).magnitude > 6f || Mathf.Abs(i.Focus.y - me.y) > 2.4f || G.Layout != null && G.Layout.Hide.ContainsKey(i.Id) || !judged.Add(i.Id)) continue; if (!first.Does(FirstTime.Curious) || G.World == null || !G.World.CanSee(p.EyePos, Vector3.Lerp(i.Focus, p.EyePos, .2f))) continue; part.Clear(); if (!G.World.TryPath(me, i.Focus, part) && !G.World.TryPath(me, i.Focus + Vector3.down * 1.1f, part)) continue; BeginErrand("meddle", i.Id, i.Focus, 0f); Note("curious"); return true; }
            if (Beats.Chapter(beat) >= 1 && G.World?.Doors is { } doors) foreach (var d in doors) { if (!d.Locked || d.IsOpen || (d.Position - me).magnitude > 6f || Mathf.Abs(d.Position.y - me.y) > 1.5f || d.Id == "d_main" || d.Id == goal.Id || d is not IInteractable leaf || !leaf.Enabled || !triedDoor.Add(d.Id)) continue; if (!first.Does(FirstTime.TriesDoors)) continue; part.Clear(); if (!G.World.TryPath(me, leaf.Focus, part)) continue; BeginErrand("meddle", d.Id, leaf.Focus, 0f); errandMost = 7f; Note("locked door"); return true; }
            return false;
        }
        /// <summary>
        /// On the plinth. He keeps his hand off the mouse. The breath: he holds it once he has understood that he must, and lets go when he can no longer, which is heard. That the music box covers a breath he learns by dying of it once (the careful one may have read the hint);
        /// from then on he waits for the notes, and is late by one reaction.
        /// </summary>
        bool Breathes(IPlayer p)
        {
            if (p.PoseSeconds < .3f) { airs = false; coveredFor = 0f; knowsNotes |= deathsPosing > 0; lungs = first.Between(.04f, .2f); } if (p.PoseSeconds < first.At(FirstTime.Startle)) return false; coveredFor = p.BreathCovered ? coveredFor + Time.deltaTime : 0f;
            if (!airs) { if (p.LungAir < lungs || knowsNotes && coveredFor > first.At(FirstTime.React) && p.LungAir < .8f) airs = true; } else if (p.LungAir > .95f) { airs = false; lungs = first.Between(.04f, .2f); } return !airs;
        }
        readonly HashSet<string> failedMe = new();
        bool airs, knowsNotes; float coveredFor, lungs; int deathsPosing;
        /// <summary>How long the page stays open.</summary>
        float PageTime(float otherwise) { if (first == null) return otherwise; if (!pageSeen) { pageSeen = true; pageFor = first.Page(Mathf.Max(4, first.PageWords)); Count("reads pages", pageFor); } return pageFor; }
        /// <summary>He reads every sentence he may choose from, then he chooses.</summary>
        float ChooseTime() { if (first == null) return .4f; if (choosing < 0f) { var ids = (goal.Id ?? "").Split('|'); choosing = first.Chooses(ids.Sum(i => G.Lines != null && G.Lines.Has(i) ? Line.Words(G.Lines.Get(i).Text) : 2), ids.Length); Count("chooses", choosing); } return choosing; } float choosing = -1f;
        void PageGone() => pageSeen = false;
    }
}
