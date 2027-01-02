using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>What has power in each preset, room by room, and the little light that comes from nowhere. Darkness has no colour here: colour comes from lamps. How it looks in detail stands in lighting.json.</summary>
    public static class LightPresets
    {
        public struct ZoneLook { public float Main, Emer; public Color Tint, Sky, Ground; }
        public struct Air { public Color Fog; public float Density; public float Moon, Sun; }
        public enum Kind { Public, Shop, Play, Service, Chapel, Studio, Hall, Exit, Set, Street, /** the closed wing: a street without a sky */ Wing, /** over the ceilings */ Attic, /** under the sky */ Roof }

        public static Kind KindOf(string room, string style) => style switch
        {
            "concourse" or "entrance" or "food" or "coffee" => Kind.Public, "fashion" or "fitting" or "toys" or "electronics" or "closed" or "home" or "home_stairs" or "salon" or "portrait" or "pets" or "travel" => Kind.Shop, "concourse_old" => Kind.Wing, "attic" or "plant" => Kind.Attic, "roof" => Kind.Roof, "arcade" or "playhouse" => Kind.Play,
            "chapel" => Kind.Chapel, "studio" => Kind.Studio, "cinema_hall" => Kind.Hall, "bedroom" => Kind.Set, "exterior" => Kind.Street, _ => room == "exit_lobby" || room == "exit_corridor" ? Kind.Exit : Kind.Service,
        };
        static Color C(float r, float g, float b) => new(r, g, b);
        static readonly Color Daylight = C(1, .965f, .905f), ShopNight = C(1, .83f, .62f), Moon = C(.80f, .88f, 1), Tungsten = C(1, .85f, .64f), Weak = C(1, .88f, .70f), Sunrise = C(1, .78f, .56f);

        public static ZoneLook Look(LightPreset p, Kind k)
        {
            var z = new ZoneLook { Tint = Daylight }; bool outside = k == Kind.Public; if (k == Kind.Set) return SetLook(p); if (k == Kind.Street) return Street(p); if (k == Kind.Roof) return UnderTheSky(p);
            switch (p)
            {
                case LightPreset.Open:
                    z.Main = k switch { Kind.Hall => .3f, Kind.Chapel => .55f, Kind.Studio => 0, Kind.Service => .8f, Kind.Wing => .5f, Kind.Attic => 0, _ => 1 }; z.Emer = outside ? .5f : .3f; Ambient(ref z, Daylight, .34f * Mathf.Max(z.Main, .08f)); break;
                case LightPreset.ClosedNight:
                    // One lamp in six, two in a shop: pools with a long dark between them.
                    z.Main = k switch { Kind.Shop => .2f, Kind.Play => .1f, Kind.Service => .16f, Kind.Exit => .16f, Kind.Public => .05f, _ => 0 }; z.Tint = ShopNight;
                    z.Emer = outside ? 1f : .8f; Ambient(ref z, outside ? Moon : Color.Lerp(Moon, ShopNight, z.Main * 2), .008f + z.Main * .03f); break;
                case LightPreset.Blackout:
                    z.Main = 0; z.Emer = k switch { Kind.Public => .75f, Kind.Wing => .6f, Kind.Chapel => 1, Kind.Service => .32f, Kind.Studio => .2f, _ => .5f }; Ambient(ref z, Moon, outside || k == Kind.Chapel ? .009f : .005f); break;
                case LightPreset.Generator:
                    z.Main = k switch { Kind.Chapel => 0, Kind.Hall => .16f, Kind.Studio => .2f, _ => .36f }; z.Tint = Weak; z.Emer = .85f; Ambient(ref z, Weak, .008f + z.Main * .03f); break;
                case LightPreset.Flashback1996:
                    z.Main = k == Kind.Studio ? 1.15f : k == Kind.Public || k == Kind.Shop ? .9f : .12f; z.Tint = Tungsten; z.Emer = 0; Ambient(ref z, Tungsten, .24f * z.Main); break;
                case LightPreset.FakeMorning:
                    // Too warm and too even. Nothing in it casts the shadow it should.
                    z.Main = outside ? .7f : .45f; z.Tint = Sunrise; z.Emer = outside ? .25f : .1f; Ambient(ref z, Sunrise, .3f * z.Main); break;
            }
            return z;
        }
        // Danny's room does not know what the mall is doing. Monitor blue, one warm lamp, and the false morning.
        static ZoneLook SetLook(LightPreset p) { var z = new ZoneLook { Main = 1, Emer = 1, Tint = Color.white }; if (p == LightPreset.FakeMorning) Ambient(ref z, Sunrise, .42f); else Ambient(ref z, C(.74f, .80f, .95f), .02f); return z; }
        static ZoneLook UnderTheSky(LightPreset p) { var z = new ZoneLook { Tint = Color.white }; if (p is LightPreset.Open or LightPreset.FakeMorning) Ambient(ref z, p == LightPreset.Open ? Daylight : Sunrise, .8f); else Ambient(ref z, Moon, .03f); return z; }
        /// <summary>A room whose lamps wait for a button, a clock or a movement: at night they are out until somebody comes. By day they are simply on.</summary>
        public static ZoneLook Waiting(LightPreset p, ZoneLook z) { if (p is LightPreset.ClosedNight or LightPreset.Blackout or LightPreset.Generator) z.Main = 0; return z; }
        /// <summary>What such a lamp gives when it lights: the same as by day.</summary>
        public static float Lit(Kind k) => Mathf.Max(.45f, Look(LightPreset.Open, k).Main);
        static ZoneLook Street(LightPreset p) { bool day = p == LightPreset.Open || p == LightPreset.FakeMorning; /* the lamps under the canopy and the sign hang on the mains: when the mall is dark, its front is dark. The row of lamps in the lot has been dead for years; the one that burns stands in lighting.json */ var z = new ZoneLook { Main = day ? .2f : p == LightPreset.ClosedNight ? .25f : 0, Emer = day ? .3f : .05f, Tint = C(1, .8f, .55f) }; if (day) Ambient(ref z, p == LightPreset.Open ? C(1, .72f, .5f) : Sunrise, .8f); else Ambient(ref z, Moon, .02f); return z; }
        static void Ambient(ref ZoneLook z, Color c, float a) { z.Sky = c * a; z.Ground = Color.Lerp(c, C(.55f, .5f, .46f), .4f) * (a * .55f); z.Sky.a = z.Ground.a = 1; }

        public static Air AirOf(LightPreset p) => p switch
        {
            LightPreset.Open => new Air { Fog = C(.62f, .61f, .58f), Density = .0035f, Sun = 1 },
            LightPreset.ClosedNight => new Air { Fog = C(.022f, .024f, .028f), Density = .012f, Moon = 1 },
            LightPreset.Blackout => new Air { Fog = C(.009f, .010f, .012f), Density = .024f, Moon = 1 },
            LightPreset.Generator => new Air { Fog = C(.030f, .029f, .026f), Density = .012f, Moon = .6f },
            LightPreset.Flashback1996 => new Air { Fog = C(.2f, .145f, .09f), Density = .012f },
            _ => new Air { Fog = C(.55f, .37f, .22f), Density = .012f, Sun = 1.3f },
        };

        /// <summary>Seconds a zone waits before it changes, so a big change walks through the mall instead of blinking. The farthest zones go first when it gets darker, the nearest first when power returns.</summary>
        public static float Delay(float distance, float maxDistance, float seconds, bool darker) { float k = maxDistance <= 0 ? 0 : Mathf.Clamp01(distance / maxDistance); return (darker ? 1 - k : k) * seconds * .8f; }
        /// <summary>Does this change deserve a walk through the mall?</summary>
        public static bool Staged(LightPreset from, LightPreset to, float fade) => fade >= 1.5f && from != to && to != LightPreset.Flashback1996 && from != LightPreset.Flashback1996 && to != LightPreset.FakeMorning;
    }

    /// <summary>lighting.json: every lamp one can point at, what burns in which state of the night, and which lamp carries a beat. Places are layout.json places and are turned into scene places while reading. No scene access.</summary>
    public sealed class LightPlan
    {
        public sealed class Fit { public string Id, Form, Strike; public Color Color; public float Intensity, Range, Angle, Inner, Lens; public bool Shadow; }
        public sealed class Lamp { public string Id, Room, Source, Follow; public Fit Fit; public Vector3 Pos, Dir; public Color Color; public float Intensity, Range, Angle, Inner, Haze; public bool Shadow; }
        public struct Bay { public Vector3 Pos; public int Gang; public string Branch; }
        public sealed class Zone { public string Id, Kind, Ceiling; public Fit Fit; public List<Bay> Bays = new(); }
        public sealed class Show { public float Main; public int[] Gangs = Array.Empty<int>(); /** single lamps that hang on a breaker of their own */ public string[] Branches = Array.Empty<string>(); }
        public sealed class State
        {
            public string Id; public LightPreset Preset; public Dictionary<string, Show> Zones = new(); public Color Fog, Sky, Ground, Tint, Glass; public float Density, Service, Level, Moon, Sun, GlassLevel, Signs, Heads, Unsteady, Haze; public Dictionary<string, float> Kinds = new();
            public float Exposure, Contrast, Saturation, Temperature, TintShift, Bloom, Threshold, Scatter, Vignette, Grain, SplitBalance; public Color Filter, Shadows, Highlights; public string Tone;
            /// <summary>How the finished maps are shown: strength, how steep they are, and the light that is left of them at night.</summary>
            public float Maps = 1, Steep = 1, Pools;
            /// <summary>The sky of this state, and what it has become when the scene lets time pass. null: the sky of the preset.</summary>
            public Skies? Dome, Later;
        }
        public sealed class Beat { public string Id, State, Key; public Dictionary<string, float> Lamps = new(); public Dictionary<string, Show> Zones = new(); public string[] Shadows = Array.Empty<string>(); public float Ev; }

        public readonly Dictionary<string, Fit> Fits = new(); public readonly Dictionary<string, Lamp> Lamps = new(); public readonly Dictionary<string, Zone> Zones = new(); public readonly Dictionary<string, State> States = new(); public readonly Dictionary<string, Beat> Beats = new();
        public int Visible = 24, Shadowed = 4, VisibleLow = 10, ShadowedLow = 1;

        static LightPlan current; static bool looked;
        /// <summary>The file of the game; null when there is none or it is broken, then the presets alone decide.</summary>
        public readonly List<Lamp> Heads = new();
        public static LightPlan Current { get { if (looked) return current; looked = true; try { string t = Shipped.Text("lighting.json"); current = t != null ? Parse(t) : null; } catch (Exception x) { Debug.LogWarning("lighting.json: " + x.Message); current = null; } return current; } }
        public static void Forget() { current = null; looked = false; }

        static Vector3 V(JToken t) => t is JArray { Count: 3 } a ? new Vector3((float)a[0], (float)a[1], -(float)a[2]) : Vector3.zero;
        /** "#rrggbb" */ static Color Hex(JToken t, Color d) { string s = t != null ? (string)t : null; if (s == null || s.Length != 7 || s[0] != '#' || !int.TryParse(s.Substring(1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out int v)) return d; return new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f, 1f); }
        static float F(JToken t, float d = 0) => t == null || t.Type == JTokenType.Null ? d : (float)t;
        static Show ShowOf(JToken t) => new() { Main = F(t["main"]), Gangs = t["gangs"] is JArray g ? g.Select(x => (int)x).ToArray() : Array.Empty<int>(), Branches = t["branches"] is JArray h ? h.Select(x => (string)x).ToArray() : Array.Empty<string>() };
        public static LightPlan Parse(string json)
        {
            var o = JObject.Parse(json); var p = new LightPlan(); if (o["budget"] is JObject b) { p.Visible = (int)F(b["realtime_visible"], 24); p.Shadowed = (int)F(b["realtime_shadow"], 4); p.VisibleLow = (int)F(b["realtime_low"], 10); p.ShadowedLow = (int)F(b["shadow_low"], 1); }
            foreach (var (id, f) in (JObject)o["fittings"]) p.Fits[id] = new Fit { Id = id, Form = (string)f["form"], Strike = (string)f["strike"], Color = Hex(f["hex"], Color.white), Intensity = F(f["intensity"]), Range = F(f["range"], 6), Angle = F(f["angle"]), Inner = F(f["inner"]), Lens = F(f["lens"]), Shadow = f["shadow"]?.Type == JTokenType.Boolean && (bool)f["shadow"] };
            foreach (var (id, z) in (JObject)o["zones"]) { var n = new Zone { Id = id, Kind = (string)z["kind"], Ceiling = (string)z["ceiling"] }; if ((string)z["fit"] is { } fit) p.Fits.TryGetValue(fit, out n.Fit); if (z["lamps"] is JArray l) foreach (var i in l) n.Bays.Add(new Bay { Pos = V(i["p"]), Gang = (int)F(i["g"]), Branch = (string)i["b"] }); p.Zones[id] = n; }
            foreach (var (id, l) in (JObject)o["lamps"])
            {
                p.Fits.TryGetValue((string)l["fit"] ?? "", out var fit); var at = V(l["pos"]); var aim = l["aim"] is JArray ? V(l["aim"]) - at : Vector3.down; p.Lamps[id] = new Lamp { Id = id, Room = (string)l["room"], Source = (string)l["source"], Follow = (string)l["follow"], Fit = fit, Pos = at, Dir = aim.sqrMagnitude < 1e-4f ? Vector3.down : aim.normalized, Color = Hex(l["hex"], fit?.Color ?? Color.white), Intensity = F(l["intensity"], fit?.Intensity ?? 1), Range = F(l["range"], fit?.Range ?? 6), Angle = F(l["angle"]), Inner = F(l["inner"]), Haze = F(l["shaft"]), Shadow = l["shadow"]?.Type == JTokenType.Boolean && (bool)l["shadow"] };
            }
            // the lamp heads on the walls: they burn when a state charges their batteries
            if (o["heads"] is JObject heads && p.Fits.TryGetValue("twin_head", out var twin)) foreach (var (id, h) in heads) p.Heads.Add(new Lamp { Id = id, Room = (string)h["room"], Fit = twin, Pos = V(h["pos"]), Dir = V(h["dir"]).normalized, Color = twin.Color, Intensity = twin.Intensity, Range = twin.Range, Angle = twin.Angle, Inner = twin.Inner, Haze = .004f });
            foreach (var (id, s) in (JObject)o["states"])
            {
                var fog = s["fog"]; var amb = s["ambient"]; var post = s["post"]; var sky = s["sky"]; var maps = s["maps"]; var bat = s["battery"]; Enum.TryParse((string)s["engine_preset"], out LightPreset preset);
                var n = new State { Id = id, Preset = preset, Tint = Hex(s["tint"], Color.white), Unsteady = F(s["unsteady"]), Fog = Hex(fog?["hex"], Color.black), Density = F(fog?["density"], .01f), Service = F(fog?["service"], 1.4f), Haze = F(fog?["haze"], 1), Sky = Hex(amb?["sky"], Color.black), Ground = Hex(amb?["ground"], Color.black), Level = F(amb?["level"], 1), Moon = F(sky?["moon"]), Sun = F(sky?["sun"]), Glass = Hex(sky?["glass"]?["hex"], Color.black), GlassLevel = F(sky?["glass"]?["level"]), Signs = F(bat?["sign"]), Heads = F(bat?["heads"]),
                    Exposure = F(post["postExposure"]), Contrast = F(post["contrast"]), Saturation = F(post["saturation"]), Temperature = F(post["temperature"]), TintShift = F(post["tint"]), Bloom = F(post["bloomIntensity"]), Threshold = F(post["bloomThreshold"], 1.1f), Scatter = F(post["bloomScatter"], .62f), Vignette = F(post["vignette"]), Grain = F(post["grain"]), SplitBalance = F(post["splitBalance"]), Filter = Hex(post["colorFilter"], Color.white), Shadows = Hex(post["splitShadows"], Color.grey), Highlights = Hex(post["splitHighlights"], Color.grey), Tone = (string)post["tonemapping"], Maps = F(maps?["main"], 1), Steep = F(maps?["steep"], 1), Pools = F(maps?["pools"], 1) };
                n.Dome = Skies.Parse(sky?["dome"], Skies.Of(preset)); n.Later = Skies.Parse(sky?["later"], n.Dome ?? Skies.Of(preset)); if (amb?["kinds"] is JObject k) foreach (var (kind, v) in k) n.Kinds[kind] = F(v, 1); p.States[id] = n;
            }
            if (o["resolved"] is JObject res) foreach (var (id, zones) in res) if (p.States.TryGetValue(id, out var s)) foreach (var (z, v) in (JObject)zones) s.Zones[z] = ShowOf(v);
            foreach (var (id, e) in (JObject)o["beats"]) { var n = new Beat { Id = id, State = (string)e["state"], Key = (string)e["key"], Ev = F(e["ev"]) }; if (e["lamps"] is JObject l) foreach (var (lamp, v) in l) n.Lamps[lamp] = F(v, 1); if (e["zones"] is JObject z) foreach (var (zone, v) in z) n.Zones[zone] = ShowOf(v); if (e["shadow"] is JArray sh) n.Shadows = sh.Select(x => (string)x).ToArray(); p.Beats[id] = n; }
            return p;
        }
        /// <summary>The beat of the plan for a beat of the story: the same id, its short form ("c2.06_under_the_lamp" is "c2.06" there), or the span it lies in ("c1.03-06").</summary>
        public Beat BeatOf(string id)
        {
            if (string.IsNullOrEmpty(id)) return null; if (Beats.TryGetValue(id, out var b)) return b; int line = id.IndexOf('_'); if (line > 0) { id = id.Substring(0, line); if (Beats.TryGetValue(id, out b)) return b; } int dot = id.IndexOf('.'); if (dot < 0 || !int.TryParse(new string(id.Skip(dot + 1).TakeWhile(char.IsDigit).ToArray()), out int n)) return null; string chapter = id.Substring(0, dot + 1);
            foreach (var k in Beats.Values) { int dash = k.Id.IndexOf('-'); if (dash < 0 || !k.Id.StartsWith(chapter, StringComparison.Ordinal)) continue; if (int.TryParse(k.Id.Substring(dot + 1, dash - dot - 1), out int a) && int.TryParse(k.Id.Substring(dash + 1), out int z) && n >= a && n <= z) return k; } return null;
        }
        /// <summary>The state the building shows. The preset of the game counts more than the plan: a beat whose state belongs to another preset only lends its lamps.</summary>
        public State StateOf(LightPreset p, Beat b)
        {
            if (b != null && b.State != null && States.TryGetValue(b.State, out var s) && s.Preset == p) return s; string d = p switch { LightPreset.Open => "day", LightPreset.ClosedNight => "closed_night", LightPreset.Blackout => "cut", LightPreset.Generator => "generator", LightPreset.Flashback1996 => "studio_1996", _ => "false_morning" };
            return States.TryGetValue(d, out s) ? s : States.Values.FirstOrDefault(x => x.Preset == p);
        }
    }
}
