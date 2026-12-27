using UnityEngine;
namespace OneWatching.World
{
    /// <summary>What the mall looks like in each preset. One dominant hue at a time, most of the picture dark; warm only where people were.</summary>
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
        static readonly Color Daylight = C(1, .965f, .905f), ShopNight = C(1, .83f, .62f), Moon = C(.30f, .42f, .72f), Tungsten = C(1, .85f, .64f), Sick = C(.97f, 1, .86f), Sunrise = C(1, .78f, .56f);

        public static ZoneLook Look(LightPreset p, Kind k)
        {
            var z = new ZoneLook { Tint = Daylight }; bool outside = k == Kind.Public; if (k == Kind.Set) return SetLook(p); if (k == Kind.Street) return Street(p); if (k == Kind.Roof) return UnderTheSky(p);
            switch (p)
            {
                case LightPreset.Open:
                    z.Main = k switch { Kind.Hall => .3f, Kind.Chapel => .55f, Kind.Studio => 0, Kind.Service => .8f, Kind.Wing => .5f, Kind.Attic => 0, _ => 1 }; z.Emer = outside ? .5f : .3f; Ambient(ref z, Daylight, .34f * Mathf.Max(z.Main, .08f)); break;
                case LightPreset.ClosedNight:
                    // The corridor belongs to the moon, the windows still sell.
                    z.Main = k switch { Kind.Shop => .5f, Kind.Play => .34f, Kind.Service => .22f, Kind.Exit => .22f, Kind.Public => .035f, _ => 0 }; z.Tint = k == Kind.Shop || k == Kind.Play ? ShopNight : C(.72f, .84f, 1);
                    z.Emer = outside ? 1f : .8f; Ambient(ref z, outside ? Moon : Color.Lerp(Moon, ShopNight, z.Main), outside ? .05f : .03f + z.Main * .14f); break;
                case LightPreset.Blackout:
                    z.Main = 0; z.Emer = k switch { Kind.Public => .75f, Kind.Wing => .6f, Kind.Chapel => 1, Kind.Service => .32f, Kind.Studio => .2f, _ => .5f }; Ambient(ref z, Moon, outside || k == Kind.Chapel ? .022f : .009f); break;
                case LightPreset.Generator:
                    z.Main = k switch { Kind.Chapel => 0, Kind.Hall => .16f, Kind.Shop => .4f, Kind.Studio => .3f, Kind.Wing or Kind.Attic => .3f, _ => .46f }; z.Tint = Sick; z.Emer = .85f; Ambient(ref z, Sick, .035f + z.Main * .12f); break;
                case LightPreset.Flashback1996:
                    z.Main = k == Kind.Studio ? 1.15f : k == Kind.Public || k == Kind.Shop ? .9f : .12f; z.Tint = Tungsten; z.Emer = 0; Ambient(ref z, Tungsten, .24f * z.Main); break;
                case LightPreset.FakeMorning:
                    // Too warm and too even. Nothing in it casts the shadow it should.
                    z.Main = outside ? .7f : .45f; z.Tint = Sunrise; z.Emer = outside ? .25f : .1f; Ambient(ref z, Sunrise, .3f * z.Main); break;
            }
            return z;
        }
        // Danny's room does not know what the mall is doing. Monitor blue, one warm lamp, and the false morning.
        static ZoneLook SetLook(LightPreset p) { var z = new ZoneLook { Main = 1, Emer = 1, Tint = Color.white }; if (p == LightPreset.FakeMorning) Ambient(ref z, Sunrise, .42f); else Ambient(ref z, C(.62f, .68f, .95f), .035f); return z; }
        static ZoneLook UnderTheSky(LightPreset p) { var z = new ZoneLook { Tint = Color.white }; if (p is LightPreset.Open or LightPreset.FakeMorning) Ambient(ref z, p == LightPreset.Open ? Daylight : Sunrise, .8f); else Ambient(ref z, Moon, .08f); return z; }
        /// <summary>A room whose lamps wait for a button, a clock or a movement: at night they are out until somebody comes. By day they are simply on.</summary>
        public static ZoneLook Waiting(LightPreset p, ZoneLook z) { if (p is LightPreset.ClosedNight or LightPreset.Blackout or LightPreset.Generator) z.Main = 0; return z; }
        /// <summary>What such a lamp gives when it lights: the same as by day.</summary>
        public static float Lit(Kind k) => Mathf.Max(.45f, Look(LightPreset.Open, k).Main);
        static ZoneLook Street(LightPreset p) { bool day = p == LightPreset.Open || p == LightPreset.FakeMorning; var z = new ZoneLook { Main = day ? .2f : .8f, Emer = day ? .3f : 1, Tint = C(1, .8f, .55f) }; if (day) Ambient(ref z, p == LightPreset.Open ? C(1, .72f, .5f) : Sunrise, .8f); else Ambient(ref z, Moon, .05f); return z; }
        static void Ambient(ref ZoneLook z, Color c, float a) { z.Sky = c * a; z.Ground = Color.Lerp(c, C(.55f, .5f, .46f), .4f) * (a * .55f); z.Sky.a = z.Ground.a = 1; }

        public static Air AirOf(LightPreset p) => p switch
        {
            LightPreset.Open => new Air { Fog = C(.62f, .61f, .58f), Density = .0035f, Sun = 1 },
            LightPreset.ClosedNight => new Air { Fog = C(.018f, .03f, .06f), Density = .012f, Moon = 1 },
            LightPreset.Blackout => new Air { Fog = C(.006f, .009f, .018f), Density = .024f, Moon = 1 },
            LightPreset.Generator => new Air { Fog = C(.04f, .044f, .036f), Density = .012f, Moon = .6f },
            LightPreset.Flashback1996 => new Air { Fog = C(.2f, .145f, .09f), Density = .012f },
            _ => new Air { Fog = C(.55f, .37f, .22f), Density = .012f, Sun = 1.3f },
        };

        /// <summary>Seconds a zone waits before it changes, so a big change walks through the mall instead of blinking. The farthest zones go first when it gets darker, the nearest first when power returns.</summary>
        public static float Delay(float distance, float maxDistance, float seconds, bool darker) { float k = maxDistance <= 0 ? 0 : Mathf.Clamp01(distance / maxDistance); return (darker ? 1 - k : k) * seconds * .8f; }
        /// <summary>Does this change deserve a walk through the mall?</summary>
        public static bool Staged(LightPreset from, LightPreset to, float fade) => fade >= 1.5f && from != to && to != LightPreset.Flashback1996 && from != LightPreset.Flashback1996 && to != LightPreset.FakeMorning;
    }
}
