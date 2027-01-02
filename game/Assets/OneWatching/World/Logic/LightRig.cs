using System;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Power of every zone and layer: fades, tint, flicker, and the rows that go out one after another. Fills the arrays the shaders read. No scene access.</summary>
    public sealed class LightRig
    {
        public const int MaxZones = RoomMask.Size; public const float FarFront = 1e5f, RowStep = 4f, RowSoftness = .3f;
        /// <summary>Never more than three flashes a second, whatever is asked for.</summary>
        public const float MinFlashGap = .36f;
        struct Fade
        {
            public float From, To, T, Dur, Delay; public float Value => Dur <= 0 ? To : Mathf.Lerp(From, To, Mathf.SmoothStep(0, 1, T / Dur));
            public bool Done => Delay <= 0 && (Dur <= 0 || T >= Dur);
            public void Set(float to, float dur, float delay) { float v = Delay > 0 ? From : Value; From = v; To = to; Dur = Mathf.Max(0, dur); T = 0; Delay = Mathf.Max(0, delay); }
            public float Now => Delay > 0 ? From : Value;
            public void Tick(float dt) { if (Delay > 0) { Delay -= dt; if (Delay > 0) return; dt = -Delay; Delay = 0; } if (T < Dur) T = Mathf.Min(Dur, T + dt); }
        }
        sealed class Zone
        {
            public Fade Main = new() { From = 1, To = 1 }, Emer, /** light somebody asked for with a button or by moving; it comes on top of what the room has */ Lamp, /** 0: the lamps of the room are switched off by hand, whatever its power is */ Gate = new() { From = 1, To = 1 }; public Color Tint = Color.white, TintFrom = Color.white, TintTo = Color.white; public float TintT = 1, TintDur;
            public float FlickT, FlickDur, FlickStrength, FlickEnd, NextDip, DipT = 9, DipLen, DipDepth, Glow = 1, SinceOff = 99; public uint Seed;
            public float Out = 1, OutEmer; public bool Touched;
        }
        readonly Zone[] zones; Vector2 centre; float front = FarFront, frontFrom, waveT, waveDur, behind; bool wave; int lastRow; Bounds area;
        public readonly Vector4[] Power = new Vector4[MaxZones], Tints = new Vector4[MaxZones], Wave = new Vector4[MaxZones];
        /// <summary>Set when the arrays changed since the last ClearDirty.</summary>
        public bool Dirty { get; private set; } = true; public bool Reduced; public int Count => zones.Length;
        /** what of the main layer the finished maps show; null: all of it. Only the picture asks this, never the rules. */ public Func<int, float, float> Shown; public void Touch() => Dirty = true; /** 0..1: the white lamp heads on the walls. In the night of the story their batteries are flat. */ public float Heads = 1;
        /** the whole building for the length of a scene: where it goes, where it is */ public float Hush = 1; float hushed = 1; public float Hushed => hushed;
        public bool Rolling => wave; public Vector2 Centre => centre; public float Front => front;
        /// <summary>zone, layer, value: only for settled or commanded changes, not for each flicker step.</summary>
        public event Action<int, LightLayer, float> Changed; /** One row went: distance from the centre, what is left. */ public event Action<float, float> Row; public event Action WaveDone;

        public LightRig(int count) { if (count > MaxZones) throw new ArgumentOutOfRangeException(nameof(count), "more zones than the shaders have room for"); zones = new Zone[count]; for (int i = 0; i < count; i++) zones[i] = new Zone { Seed = (uint)(i * 7919 + 13) }; Publish(); }

        public void Set(int zone, LightLayer layer, float value, float fade = 0, Color? tint = null, float delay = 0)
        {
            var z = zones[zone]; value = Mathf.Clamp(value, 0, 4);
            if (layer == LightLayer.Main) { z.Main.Set(value, fade, delay); z.FlickDur = 0; z.DipT = 9; if (tint.HasValue) { z.TintFrom = z.Tint; z.TintTo = tint.Value; z.TintDur = fade; z.TintT = 0; if (fade <= 0) z.Tint = tint.Value; } }
            else z.Emer.Set(value, fade, delay);
            z.Touched = Dirty = true; Changed?.Invoke(zone, layer, value);
        }
        /// <summary>The lamps of a room light for somebody (button, clock, movement). Never makes it darker than its power does.</summary>
        public void Lamp(int zone, float value, float fade = 0) { var z = zones[zone]; if (z.Lamp.To == value) return; z.Lamp.Set(value, fade, 0); z.Touched = Dirty = true; }
        /// <summary>The switch by the door: off stays off through every preset until somebody switches it on.</summary>
        public void Gate(int zone, bool on, float fade = 0) { var z = zones[zone]; float to = on ? 1 : 0; if (z.Gate.To == to) return; z.Gate.Set(to, fade, 0); z.Touched = Dirty = true; }
        public bool GateOpen(int zone) => zones[zone].Gate.To > 0;
        /// <summary>Do the lamps of a room burn, or are they about to? Asks for what is wanted, not for the picture of this moment.</summary>
        public bool Burns(int zone) { var z = zones[zone]; return z.Gate.To > 0 && Mathf.Max(z.Main.To, z.Lamp.To) > .1f; }
        /// <summary>Where the layer is going, without flicker.</summary>
        public float Target(int zone, LightLayer layer) => layer == LightLayer.Main ? zones[zone].Main.To : zones[zone].Emer.To;
        /// <summary>What is really shown now, flicker included, rows not included.</summary>
        public float Get(int zone, LightLayer layer) => layer == LightLayer.Main ? zones[zone].Out : zones[zone].OutEmer;
        public Color Tint(int zone) => zones[zone].Tint;
        /// <summary>Main power at a point: also knows whether its row is already out.</summary>
        public float MainAt(int zone, Vector3 p) => front >= FarFront ? zones[zone].Out : Mathf.Lerp(behind * zones[zone].Out, zones[zone].Out, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-RowSoftness, RowSoftness, front - Reach(p))));
        /// <summary>1 where a lamp may burn: its switch is on and its row has not gone out yet, whatever the power of the room is.</summary>
        public float Share(int zone, Vector3 p) => zones[zone].Gate.Now * (front >= FarFront ? 1 : Mathf.Lerp(behind, 1, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-RowSoftness, RowSoftness, front - Reach(p)))));
        public float Reach(Vector3 p) => Mathf.Max(Mathf.Abs(p.x - centre.x), Mathf.Abs(p.z - centre.y));

        /// <param name="end">main power afterwards; below 0 = what it was</param>
        public void Flicker(int zone, float seconds, float strength, float end = -1)
        {
            var z = zones[zone]; if (seconds <= 0) { if (end >= 0) Set(zone, LightLayer.Main, end); return; }
            z.FlickT = 0; z.FlickDur = seconds; z.FlickStrength = Mathf.Clamp01(strength); z.FlickEnd = end; z.NextDip = 0; z.DipT = 9; Dirty = true;
        }
        /// <summary>Rows go out from the farthest to the centre.</summary>
        public void StartWave(Vector3 to, Bounds mall, float seconds, float left)
        {
            centre = new Vector2(to.x, to.z); area = mall; wave = true; waveT = 0; waveDur = Mathf.Max(.01f, seconds); behind = Mathf.Clamp01(left);
            frontFrom = Mathf.Max(Reach(mall.min), Reach(mall.max)) + RowStep; front = frontFrom; lastRow = Mathf.CeilToInt(frontFrom / RowStep); Dirty = true;
        }
        /// <summary>Drops the rows. Call right after setting the powers that stay.</summary>
        public void ClearWave() { if (front < FarFront || wave) Dirty = true; wave = false; front = FarFront; }

        public void Tick(float dt)
        {
            if (hushed != Hush) { hushed = Mathf.MoveTowards(hushed, Hush, dt * 1.4f); foreach (var z in zones) z.Touched = true; }
            if (wave)
            {
                waveT += dt; float k = Mathf.Clamp01(waveT / waveDur);
                // Rows fall faster and faster, and the last one over his head waits.
                float eased = 1 - Mathf.Pow(1 - Mathf.Min(1, k / .9f), 1.35f); int row = k >= 1 ? 0 : Mathf.Max(1, Mathf.CeilToInt(Mathf.Lerp(frontFrom, RowStep * .5f, eased) / RowStep));
                while (lastRow > row) { lastRow--; front = lastRow * RowStep - (lastRow == 0 ? RowStep : 0); Dirty = true; Row?.Invoke(Mathf.Max(0, front), behind); }
                if (k >= 1) { wave = false; WaveDone?.Invoke(); }
            }
            for (int i = 0; i < zones.Length; i++)
            {
                var z = zones[i]; bool live = z.Touched || !z.Main.Done || !z.Emer.Done || !z.Lamp.Done || !z.Gate.Done || z.FlickDur > 0 || z.TintT < z.TintDur || z.SinceOff < 1.5f; if (!live) continue; z.Touched = false;
                z.Main.Tick(dt); z.Emer.Tick(dt); z.Lamp.Tick(dt); z.Gate.Tick(dt); if (z.TintT < z.TintDur) { z.TintT += dt; z.Tint = Color.Lerp(z.TintFrom, z.TintTo, z.TintDur <= 0 ? 1 : z.TintT / z.TintDur); }
                float m = Mathf.Max(z.Main.Now, z.Lamp.Now); if (z.FlickDur > 0) m = Flickered(z, m, dt); m *= z.Gate.Now;
                if (m < .02f && z.Out >= .02f) z.SinceOff = 0; else z.SinceOff += dt;
                z.Glow = Mathf.Max(m, z.Glow * Mathf.Exp(-dt * 7f)); if (z.Glow < .002f) z.Glow = 0; z.Out = m * hushed; z.OutEmer = z.Emer.Now * hushed; Dirty = true;
            }
            if (Dirty) Publish();
        }
        float Flickered(Zone z, float m, float dt)
        {
            z.FlickT += dt; float left = z.FlickDur - z.FlickT;
            if (left <= 0) { z.FlickDur = 0; z.Touched = true; if (z.FlickEnd >= 0) { int i = Array.IndexOf(zones, z); float e = z.FlickEnd; z.Main.Set(e, 0, 0); if (z.Lamp.To > e) z.Lamp.Set(0, 0, 0); Changed?.Invoke(i, LightLayer.Main, e); return e; } return m; }
            float k = z.FlickT / z.FlickDur, target = z.FlickEnd >= 0 ? Mathf.Lerp(m, z.FlickEnd, k * k) : m;
            if (Reduced) return target * (1 - .45f * z.FlickStrength * Mathf.Sin(Mathf.PI * k)); // one slow sag instead of flashes
            z.NextDip -= dt; z.DipT += dt;
            if (z.NextDip <= 0) { z.DipT = 0; z.DipLen = Mathf.Lerp(.05f, .2f, Rnd(z)); z.DipDepth = z.FlickStrength * Mathf.Lerp(.55f, 1f, Rnd(z)); z.NextDip = MinFlashGap + Rnd(z) * Rnd(z) * 1.4f * (1.2f - k); }
            float hum = 1 - .1f * z.FlickStrength * (.5f + .5f * Mathf.Sin(z.FlickT * 11f)); // the ballast struggles between dips
            float dip = z.DipT < z.DipLen ? 1 - z.DipDepth : 1 - z.DipDepth * .35f * Mathf.Exp(-(z.DipT - z.DipLen) * 14f);
            return target * hum * dip;
        }
        static float Rnd(Zone z) { z.Seed = z.Seed * 1664525u + 1013904223u; return (z.Seed >> 8) / 16777216f; }
        void Publish()
        {
            for (int i = 0; i < zones.Length; i++)
            {
                var z = zones[i]; float map = Shown?.Invoke(i, z.Out) ?? z.Out, back = Shown?.Invoke(i, behind * z.Out) ?? behind * z.Out; Power[i] = new Vector4(map, z.OutEmer, Mathf.Max(map, z.Glow * .22f), z.OutEmer); Tints[i] = new Vector4(z.Tint.r, z.Tint.g, z.Tint.b, z.SinceOff); Wave[i] = new Vector4(centre.x, centre.y, front, back);
            }
        }
        public void ClearDirty() { Dirty = false; }
    }
}
