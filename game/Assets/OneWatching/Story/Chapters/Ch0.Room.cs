using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // A man's room in which a boy has been kept. Nothing in here is explained. What he touches now stands on a showroom floor later tonight, with a price tag on it.
    public sealed partial class Ch0
    {
        static void Room(StoryContext c)
        {
            c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Chair, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.Open, Music = MusicState.None, Live = false, Flashlight = false }); c.Allow(false, false, false, false, false, false); Bedroom.Enter(c);
            c.LoopAt("amb_pc_fan", Bedroom.Lens, 0.35f, 6f); c.LoopAt("amb_kitchen_far", Bedroom.Hall, 0.5f, 14f); Furnish(c); DeskLamp(c.Get("bedroom_lamp", true));
        }
        /// <summary>She stands before the door: the line under it is darker as long as she does.</summary>
        static void Shade(StoryContext c, bool there) => Bedroom.DoorLight(there ? 0.5f : 1f);
        static void DeskLamp(bool on) { if (G.World?.Lamp("bedroom_lamp") is { } l) l.On = on; PlanLamps.Set("desk_lamp", on ? 1f : 0f); }

        static readonly Vector3 set = new(200f, 0f, 0f);
        /// <summary>Things of the room that its model does not carry yet, from what the mall has. Each gives way to the real one as soon as there is a prop of that name (bedroom_boxes, bedroom_backpack, bedroom_plush, bedroom_cards, bedroom_shoebox, bedroom_closet).</summary>
        static void Furnish(StoryContext c)
        {
            void Put(string prop, string id, float x, float y, float z, float yaw) { var g = c.Spawn(prop, set + new Vector3(x, y, z), yaw, id, keep: true); if (g && !g.activeSelf) g.SetActive(true); }
            if (G.World?.Prop("bedroom_boxes") == null)
                for (int i = 0; i < 9; i++) { int col = i / 3, up = i % 3; if (col < 2) Put("box_carton", "bedroom_box_" + i, -0.2f + col * 0.53f + up * 0.015f, up * 0.342f, 3.5f, 180f + (i * 37 % 7 - 3)); else Put("box_carton", "bedroom_box_" + i, 1.85f, up * 0.342f, 3.44f - up * 0.02f, -90f + (i * 53 % 7 - 3)); }
            Put("backpack", "bedroom_backpack", -1.5f, 0.485f, 2.36f, 160f); Put("plush_bear", "bedroom_plush", -1.28f, 0.53f, 3.12f, 168f);
            // whoever has been through the night has brought something back
            int dolls = G.Game?.Meta("dolls", 0) ?? 0; for (int n = 1; n <= 12; n++) if ((dolls >> (n - 1) & 1) != 0 && G.World?.Prop("bedroom_doll_" + n) is { } at && at) { var g = c.Spawn("peeky_doll", at.transform.position, -90f, "shelf_doll_" + n, keep: true); if (g) g.transform.localScale = Vector3.one * 0.62f; }
        }

        /// <summary>What can be read or touched in the room besides the work. Reading needs no key: he rests on it for a moment.</summary>
        sealed class Around
        {
            readonly StoryContext c; public bool Touched { get; private set; } public float Last; bool hanger;
            public Around(StoryContext c) { this.c = c; Last = c.Now; }
            /// <summary>A point of the room in metres before the webcam. For what lies outside the picture: the edge over which his hand goes for it.</summary>
            public static Vector3 Seen(float x, float y, float z) => set + new Vector3(x, y, z);
            static Vector3 At(string prop, Vector3 or) { var g = G.World?.Prop(prop); return g ? g.transform.position : or; }
            void Did() { Touched = true; Last = c.Now; }
            StorySpot Rest(string id, Vector3 at, float dwell, Action then)
            {
                float over = 0f, last = -1f; bool done = false; void Go() { if (done) return; done = true; Did(); then(); }
                var s = new StorySpot(id, () => at, () => { if (!done) { over = c.Now - last < 0.3f ? over + c.Dt : 0f; last = c.Now; if (over > 0.3f) Last = c.Now; if (over > dwell) Go(); } return null; }) { Once = false, Used = _ => Go() }; c.OnLeave(s.Dispose); return s; // the desk asks for the words of the thing it has picked out, every frame, and for no other
            }
            StorySpot Print(string id, Vector3 at, params string[] lines) => Rest(id, at, 0.7f, () => { string s = StoryContext.T(lines[0]); for (int i = 1; i < lines.Length; i++) s += "\n" + StoryContext.T(lines[i]); G.UI?.Toast(s, 4f); });
            public List<StorySpot> Things(bool photo = true)
            {
                var l = new List<StorySpot> { c.Spot("bedroom_lamp", Seen(-0.45f, 1.16f, 0.66f), "ui_world_light_button", _ => { bool on = !c.Get("bedroom_lamp", true); c.Set("bedroom_lamp", on); Did(); c.Sfx("switch_click", Seen(-0.62f, 1.1f, 0.86f), 0.7f); G.Player?.PlayAnim("desk_reach"); DeskLamp(on); }, once: false) };
                if (photo) l.Add(Print("bedroom_photo", Seen(-0.24f, 0.94f, 0.6f), "c0_02_note_02")); l.Add(Print("bedroom_postit", Seen(0.24f, 1.06f, 0.6f), "c0_02_note_01")); l.Add(Print("bedroom_boxes", At("bedroom_boxes", Seen(1.72f, 0.72f, 3.4f)), "c0_02_note_04"));
                if (G.World?.Prop("bedroom_shoebox") is { } box && box) l.Add(Print("bedroom_shoebox", box.transform.position, "c0_02_note_03"));
                // behind the slats one hanger moves, once. Whoever does not look long enough has a closet
                if (G.World?.Prop("bedroom_closet") is { } closet && closet) l.Add(Rest("bedroom_closet", closet.transform.TransformPoint(new Vector3(0f, 1.35f, -0.38f)), 4f, () => { if (hanger) return; hanger = true; c.Sfx("hangers_ring", closet.transform.position + Vector3.up * 1.7f, 0.22f); c.Beside(Hanger); }));
                return l;
            }
            async Awaitable Hanger(StoryContext b)
            {
                var g = G.World?.Prop("bedroom_hanger"); if (!g) return; var t = g.transform; var rest = t.localRotation; b.OnLeave(() => { if (t) t.localRotation = rest; });
                for (float s = 0f; s < 2.6f && t; s += b.Dt) { t.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(s * 6.1f) * 5f * Mathf.Exp(-s * 1.3f)) * rest; await b.Frame(); } if (t) t.localRotation = rest;
            }
        }

        /// <summary>The door of his room. It opens by a hand's width and no further: that is all he ever opens it.</summary>
        sealed class Leaf
        {
            const float Hand = 8f; readonly Transform t; readonly Quaternion shut; float at;
            public Leaf(StoryContext c) { var g = G.World?.Prop("bedroom_door"); if (!g) return; t = g.transform; shut = t.localRotation; c.OnLeave(() => { if (t) t.localRotation = shut; }); }
            public async Awaitable To(StoryContext c, bool open, float seconds = 0.7f)
            {
                float from = at, to = open ? 1f : 0f; c.Sfx(open ? "door_creak_slow" : "door_close_wood", Bedroom.Door + Vector3.up, open ? 0.35f : 0.4f);
                for (float s = 0f; s < seconds; s += c.Dt) { Set(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, s / seconds))); await c.Frame(); } Set(to);
            }
            public void Set(float k) { at = k; if (t) t.localRotation = shut * Quaternion.Euler(0f, Hand * k, 0f); Bedroom.DoorLight(k > 0.01f ? Mathf.Lerp(0.5f, 1.5f, k) : 0.5f); }
        }
    }
}
