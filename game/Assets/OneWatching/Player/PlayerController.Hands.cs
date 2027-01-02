using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // what is in the hands and in the bag: picking up, carrying, using, putting down, hanging back, throwing
    public sealed partial class PlayerController
    {
        GameObject carried; bool carryTwoHands; ICarryable carryInfo; float throwHeld; readonly List<PropHome> homes = new();
        public GameObject Carried => carried; bool TwoHands => carried != null && carryTwoHands || held != null && heldKind.TwoHands;
        public void Carry(GameObject prop) { if (prop == null || prop == carried) return; if (held != null) Stow(); if (carried != null) Drop(); var info = prop.GetComponentInChildren<ICarryable>(); Take(prop, info, info != null ? info.TwoHands : Large(prop), "cloth_move"); }
        void Take(GameObject prop, ICarryable info, bool two, string sfx)
        {
            carried = prop; carryInfo = info; carryTwoHands = two; var h = Home(prop); if (h == null) homes.Add(h = new PropHome(prop)); h.Pick(two, held != null ? heldKind.Grip : Grip.One, held != null ? heldKind.Seat : Seat.Palm, arms, danny, view == ViewMode.First);
            carryInfo?.OnCarried(true); G.Audio?.Sfx(sfx, prop.transform.position, 0.7f); Ev.CarryChanged?.Invoke(prop); throwHeld = 0f;
        }
        static bool Large(GameObject prop) { var b = RoughBounds(prop); return Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) > 0.32f; }
        static Bounds RoughBounds(GameObject g) { var b = new Bounds(g.transform.position, Vector3.zero); bool any = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (any) b.Encapsulate(r.bounds); else { b = r.bounds; any = true; } } return b; }
        PropHome Home(GameObject p) { foreach (var h in homes) if (h.Prop == p) return h; return null; }
        /// <summary>The floor an arm's length in front of him, or nearer when something is in the way.</summary>
        Vector3 InFront() { Vector3 f = Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.forward, p = body.position + Vector3.up * 0.8f; float d = Physics.SphereCast(p, 0.15f, f, out var hit, 0.65f, Phys.Walls, QueryTriggerInteraction.Ignore) ? hit.distance : 0.65f; p += f * d; p.y = Phys.FloorY(p, 0.1f, 2.5f, body.position.y); return p; }
        public void Drop()
        {
            if (held != null) { PutDown(); return; } if (carried == null) { carried = null; return; } var h = Home(carried); Vector3 p = InFront();
            var was = carried; carried = null; carryInfo?.OnCarried(false); carryInfo = null; h?.Put(p, bodyYaw); G.Audio?.Sfx("toy_blocks", p, 0.35f); Noise(0.1f); Ev.CarryChanged?.Invoke(null); if (was == null) homes.Remove(h);
        }
        public void Throw()
        {
            if (held != null && heldKind.Pieces > 0 && TossOne()) return; if (carried == null) return; var h = Home(carried); if (h == null) { Drop(); return; } float noiseOnHit = held != null ? heldKind.Impact : carryInfo != null ? carryInfo.ImpactNoise : 0.55f; string id = held; ThrowFrom(out var from, out var dir); if (Physics.Raycast(from, dir, 0.4f, Phys.Walls)) { Drop(); return; }
            if (id != null) { h.Thing = id; h.HitSound = heldKind.HitSound; held = null; mineDirty = true; } carried = null; carryInfo?.OnCarried(false); carryInfo = null;
            h.Fly(from + dir * 0.3f, dir * 8.2f + new Vector3(vel.x, 0f, vel.z) * 0.6f, noiseOnHit); G.Audio?.Sfx("cloth_move", from, 0.6f); reachT = 0.25f; reachAt = from + dir * 1.2f; Ev.CarryChanged?.Invoke(null);
        }
        void ThrowFrom(out Vector3 from, out Vector3 dir) { dir = (cam.transform.forward + Vector3.up * 0.22f).normalized; from = stance == Stance.Hiding ? cam.transform.position + dir * 0.25f : body.position + Vector3.up * (eyeHeight - 0.15f) + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 0.18f; }
        void TickCarry(bool can, float dt)
        {
            if (carried == null && !ReferenceEquals(carried, null)) { carried = null; carryInfo = null; if (held != null) { held = null; mineDirty = true; } Ev.CarryChanged?.Invoke(null); }
            if (carried != null) Home(carried)?.Hold(view == ViewMode.First, arms, danny, dt); TickMine(dt); Glanced(can); bool any = carried != null || held != null || bag.Count > 0;
            if (!can || !any || stance == Stance.Climbing || stance == Stance.Posing && (carried == null || held != null)) { throwHeld = 0f; return; }
            if (GameInput.Held(GameAction.Throw)) { throwHeld += dt; return; } if (throwHeld <= 0f) return; bool tap = throwHeld <= 0.28f; throwHeld = 0f;
            // nobody throws out of a shut locker; from under a table one does
            if (stance == Stance.Hiding && held != null && !tap && (HideKinds.Closed(HideFamily) || !heldKind.Throwable)) return;
            if (held != null || carried == null) { if (tap) NextThing(); else if (held != null) { if (heldKind.Throwable) Throw(); else Drop(); } return; }
            if (!tap && (carryInfo == null ? !carryTwoHands : carryInfo.Throwable)) Throw(); else Drop();
        }
        /// <summary>A map, a card of fuses: he has looked at it, it goes into the bag, and the hand takes the lamp again.</summary>
        void Glanced(bool can)
        {
            if (!can || held == null || heldKind.Glance <= 0f || stance != Stance.Free || now - heldSince < heldKind.Glance) return; string light = lamp; Stow(); if (light != null && held == null && !(G.UI != null && G.UI.PhoneOpen)) Hold(light);
        }
        void TickHomes(float dt) { for (int i = homes.Count - 1; i >= 0; i--) { var h = homes[i]; if (h.Prop == null) { homes.RemoveAt(i); continue; } if (h.Prop != carried && h.Tick(this, dt)) { if (h.Thing != null) Landed(h); homes.RemoveAt(i); } } }
        /// <summary>After a death everything that lies about is where it came from.</summary>
        void ReturnHomes() { foreach (var h in homes) if (h.Prop != null && h.Prop != carried && h.Thing == null) h.Return(); homes.RemoveAll(h => h.Prop != carried || h.Prop == null); }

        // ---- the things of the night (IThings)
        string held; ThingKind heldKind = ThingKind.Of(null); readonly List<string> bag = new(); ThingKind rattles; string lamp; bool mineDirty = true; float mineT, heldSince; readonly TrailModel trail = new(); FuelPuddles puddles; readonly PowerBank power = new(); float powerAsk;
        public string Held => held; /** both hands are taken by a thing: no light, no phone */ bool HandsFull => held != null && heldKind.TwoHands; bool LampHeld => held != null && heldKind.Lamp; bool HasLamp => lamp != null; internal bool MayTake => OnFoot && !TwoHands && (carried == null || held != null);
        void BuildThings()
        {
            BuildUses();
            foreach (var i in G.Layout.Items.Values) { Offer(new ThingSpot(i, this)); Offer(new HookSpot(i, this)); }
        }
        static ThingKind KindOf(string id) => ThingKind.Of(G.Things?.Def(id)?.Type ?? (G.Layout != null && G.Layout.Items.TryGetValue(id, out var d) ? d.Type : null));
        /// <summary>Takes it from where it is into the hand. What was in the hand goes into the bag.</summary>
        internal void PickUp(string id)
        {
            var t = G.Things; if (t == null) return; var k = KindOf(id); var o = t.Object(id); Vector3 at = o ? o.transform.position : body.position + Vector3.up; reachT = .3f; reachAt = at; if (held != null) Stow(); t.Give(id); mineDirty = true; if (k.Worn) { G.Audio?.Sfx(k.TakeSound, at, .8f); return; } Hold(id);
        }
        public void Hold(string id)
        {
            if (id == held) return; if (id == null) { Stow(); return; } var t = G.Things; if (t == null || !t.Has(id)) { Debug.LogWarning($"Player: he does not have '{id}'"); return; }
            if (held != null) Stow(); if (carried != null) Drop(); var k = KindOf(id); if (k.Worn) return; held = id; heldKind = k; heldSince = now; if (hinting) { hinting = false; handHints++; } var o = t.Object(id);
            // the lamp is shown by the hands themselves, as every light he holds
            if (o != null && k.Lamp) { o.SetActive(false); G.Audio?.Sfx(k.TakeSound, body.position + Vector3.up, .6f); } else if (o != null) { o.SetActive(true); Take(o, null, k.TwoHands, k.TakeSound); }
            if (k.TwoHands) { torch.On = false; film.Stop(); if (G.UI != null && G.UI.PhoneOpen) G.UI.ClosePhone(); } Ev.ThingChanged?.Invoke(id, "held");
        }
        /// <summary>Empties the hand and says nothing. Returns the object, loose, where the hand was.</summary>
        GameObject LetGo()
        {
            var o = carried; if (o != null) { var h = Home(o); h?.Loosen(); homes.Remove(h); } carried = null; carryInfo = null; held = null; mineDirty = true; throwHeld = 0f; if (o != null) Ev.CarryChanged?.Invoke(null); return o;
        }
        void Stow() { if (held == null) return; if (!heldKind.Bag) { PutDown(); return; } string id = held; var o = LetGo(); if (o != null) o.SetActive(false); G.Audio?.Sfx("bag_in", body.position + Vector3.up, .4f); Ev.ThingChanged?.Invoke(id, "stowed"); }
        void PutDown() { string id = held; var k = heldKind; Vector3 p = InFront(); LetGo(); G.Things?.Place(id, p, bodyYaw); Show(id); G.Audio?.Sfx(k.DownSound, p, .7f); Noise(k.Down); Ev.ThingChanged?.Invoke(id, "dropped"); }
        internal void HangBack(string id) { var k = heldKind; LetGo(); G.Things?.Place(id); Show(id); reachT = .3f; G.Audio?.Sfx(k.DownSound, reachAt, .6f); }
        static void Show(string id) { var o = G.Things?.Object(id); if (o != null && !o.activeSelf) o.SetActive(true); }
        void Landed(PropHome h) { Vector3 p = h.Prop.transform.position; bool lost = h.Lost; h.Loosen(); if (lost) G.Things?.Place(h.Thing); else G.Things?.Place(h.Thing, p, h.Prop.transform.eulerAngles.y); mineDirty = true; if (!lost) Ev.ThingChanged?.Invoke(h.Thing, "dropped"); }
        void NextThing() { if (held != null && !heldKind.Bag) { PutDown(); return; } string n = Bag.Next(held, bag); if (n != null) Hold(n); else Stow(); }
        /// <summary>Both hands are taken, and he tries for the light or the phone all the same: the can knocks against his knee.</summary>
        void FullHands() { if (now < powerAsk) return; powerAsk = now + .8f; G.Audio?.Sfx(heldKind.HitSound, body.position + Vector3.up * .5f, .25f); fx.Rumble(.15f, .1f); }
        void OnThing(string id, string what) { mineDirty = true; if (id != held || what is not ("taken" or "back")) return; LetGo(); }
        /// <summary>What he has on him, asked now and then: the story gives and takes as well.</summary>
        void TickMine(float dt)
        {
            if ((mineT -= dt) > 0f && !mineDirty) return; mineT = 1f; mineDirty = false; bag.Clear(); rattles = null; lamp = null; var t = G.Things; if (t == null || G.Layout == null) return;
            foreach (var i in G.Layout.Items.Values) { if (!t.Has(i.Id)) continue; var k = ThingKind.Of(i.Type); if (k.Bag && !k.Worn) bag.Add(i.Id); if (k.Rattle > 0f) rattles = k; if (k.Lamp) lamp = i.Id; } if (held != null && !t.Has(held)) LetGo();
        }
        void UseHeld()
        {
            var pk = G.Enemies?.Peeky; if (pk != null && pk.HandHeld) { pk.HoldHand(false); return; } var use = held != null ? HandUses.Of(held, heldKind.Type) : null; if (use == null) return; string id = held; reachT = .3f; reachAt = cam.transform.position + cam.transform.forward * .5f; use.Do(); Ev.Interacted?.Invoke(id);
        }
        /// <summary>Small words under the picture while nothing else is there to use.</summary>
        string HandHint(float dt)
        {
            if (G.Enemies?.Peeky is { HandHeld: true }) return "ui_player_hand_let_go"; if (powerLeft > 0f && FlashlightAvailable && HasBank && PowerBank.Offers(true, BankUsed, battery.Level)) { powerLeft -= dt; return "ui_player_power_bank"; }
            if (held == null) return null; var use = HandUses.Of(held, heldKind.Type); if (use?.Prompt != null && (use.When != null || now - heldSince < 5f)) return use.Prompt; if (now - heldSince is < 1.2f or > 5f || HandsFull == false && handHints >= 2) return null; hinting = true; return HandsFull ? "ui_player_put_down" : heldKind.Throwable ? "ui_player_hand_throw" : "ui_player_hand_keep";
        }
        int handHints; bool hinting; float powerLeft = 8f; static bool HasBank => G.Game != null && G.Game.ItemCount("power_bank") > 0; static bool BankUsed => G.Game != null && G.Game.Get("power_bank_used", false);
        void TickPower(bool can, float dt)
        {
            if (!can || !FlashlightAvailable || HandsFull) { power.Tick(false, false, true, 1f, dt); return; } if (!GameInput.Held(GameAction.Flashlight)) { power.Tick(false, false, true, 1f, dt); return; }
            if (!power.Tick(true, HasBank, BankUsed, battery.Level, dt)) return; battery.Level = 1f; G.Game.Set("power_bank_used", true); G.Audio?.Sfx("phone_charge", null, .8f); fx.Rumble(.1f, .15f); if (!torch.On) Flashlight = true;
        }
        /// <summary>One coin out of the tin: the noise is somewhere else, and the tin stays in the hand. False when there is none left.</summary>
        bool TossOne()
        {
            int left = G.Game != null ? G.Game.Get("coins_left", heldKind.Pieces) : heldKind.Pieces; if (left <= 0) return false; G.Game?.Set("coins_left", left - 1); ThrowFrom(out var from, out var dir); var (at, seconds) = Toss.Fly(from, dir, (a, b) => Physics.Linecast(a, b, out var h, Phys.Solid, QueryTriggerInteraction.Ignore) ? h.point : null);
            coins.Add((at, now + seconds, heldKind.Impact, heldKind.HitSound)); G.Audio?.Sfx("cloth_move", from, .4f); reachT = .22f; reachAt = from + dir; return true;
        }
        /// <summary>He winds it up and lets it go. The world runs it; where it stops, it lies, and there he can take it again.</summary>
        void WindMouse() { if (held == null) return; string id = held; Drop(); var o = G.Things?.Object(id); if (o == null) return; G.World.Hazards?.WindToy(o.transform.position, o); ran = (id, now + 9f); }
        (string id, float at) ran;
        readonly List<(Vector3 at, float when, float loud, string sfx)> coins = new();
        void TickCoins() { TickUses(); if (ran.id != null && now >= ran.at) { var o = G.Things?.Object(ran.id); if (o != null && !G.Things.Has(ran.id)) { G.Things.Place(ran.id, o.transform.position, o.transform.eulerAngles.y); Show(ran.id); } ran = default; } for (int i = coins.Count - 1; i >= 0; i--) { var c = coins[i]; if (now < c.when) continue; coins.RemoveAt(i); G.Audio?.Sfx(c.sfx, c.at, .9f); if (G.Enemies != null) G.Enemies.MakeNoise(c.at, c.loud, "thrown"); else Ev.Noise?.Invoke(c.at, c.loud, "thrown"); } }
    }
}
