using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// The arcade cabinet in c1.05: "HOLD STILL". Cross the stage while the big face looks away; freeze when it turns.
    /// One stick or one key. It is the second rule of the night, played for tokens. Draws itself into a 96x72 picture.
    /// </summary>
    public sealed class HoldStillGame
    {
        public const int W = 96, H = 72; public enum Phase { Attract, Play, Caught, Won, Table }
        public Phase State { get; private set; } = Phase.Attract; public float X { get; private set; } public int Score { get; private set; } public bool Watching { get; private set; } public float FaceTurn { get; private set; } public int Falls { get; private set; } public float Clock { get; private set; }
        readonly System.Random rng; float turnIn, warn, stateT; public readonly bool SecondTime; public const float Track = 80f, Goal = 78f;
        public HoldStillGame(int seed, bool secondTime) { rng = new System.Random(seed); SecondTime = secondTime; }
        public void Insert() { State = Phase.Play; X = 0; Score = 0; Falls = 0; Clock = 0; Watching = false; turnIn = 1.6f; stateT = 0; }
        /// <summary>True while turning: the last moment to stop.</summary>
        public bool Warning => !Watching && turnIn < 0.42f;
        public void Tick(float move, float dt)
        {
            stateT += dt; FaceTurn = Mathf.MoveTowards(FaceTurn, Watching ? 1f : Warning ? 0.4f : 0f, dt * 7f);
            if (State == Phase.Caught && stateT > 1.1f) { State = Phase.Play; stateT = 0; X = Mathf.Max(0, X - 22f); Watching = false; turnIn = 1.4f; return; }
            if (State == Phase.Won && stateT > 2.2f) { State = Phase.Table; stateT = 0; return; }
            if (State != Phase.Play) return;
            Clock += dt;
            if ((turnIn -= dt) <= 0f) { Watching = !Watching; turnIn = Watching ? 0.7f + (float)rng.NextDouble() * 0.9f : 1.1f + (float)rng.NextDouble() * 1.6f; stateT = 0; }
            move = Mathf.Clamp01(Mathf.Abs(move)); if (move < 0.2f) return;
            if (Watching && stateT > 0.16f) { State = Phase.Caught; Falls++; stateT = 0; return; }
            X = Mathf.Min(Track, X + 15f * move * dt); Score = Mathf.Max(Score, Mathf.RoundToInt(X * 125f / 10f) * 10);
            if (X >= Goal) { Score += Mathf.Max(0, 3000 - Mathf.RoundToInt(Clock * 40f) - Falls * 300); State = Phase.Won; stateT = 0; }
        }

        // ---- picture
        static readonly Color32 Ink = new(16, 14, 22, 255), Yellow = new(224, 168, 32, 255), Cream = new(238, 226, 190, 255), Red = new(214, 40, 36, 255), Blue = new(52, 78, 140, 255), Floor = new(92, 70, 58, 255), Hood = new(200, 52, 48, 255);
        public void Draw(Color32[] px, Func<string, string> text)
        {
            for (int i = 0; i < px.Length; i++) px[i] = Ink;
            if (State == Phase.Table) { DrawTable(px, text); return; }
            Box(px, 0, 0, W, 14, Floor); for (int x = 0; x < W; x += 8) Box(px, x, 13, 4, 1, Cream);
            // the face: an egg with a smile, two lenses that light up when it looks
            Disc(px, 48, 44, 21, Yellow); Box(px, 34, 24, 28, 10, Yellow); int look = Mathf.RoundToInt(Mathf.Lerp(15, 0, FaceTurn));
            if (FaceTurn > 0.05f) { Disc(px, 40 + look, 50, 4, Cream); Disc(px, 56 + look, 50, 4, Cream); var pupil = Watching ? Red : Ink; Disc(px, 40 + look, 50, 2, pupil); Disc(px, 56 + look, 50, 2, pupil); for (int x = -11; x <= 11; x++) Set(px, 48 + look / 2 + x, 34 + x * x / 26, Ink); }
            else for (int y = 30; y < 62; y += 5) Set(px, 48, y, Ink); // back seam
            Box(px, 90, 14, 1, 16, Cream); Box(px, 85, 25, 5, 5, Red);
            int px0 = 4 + Mathf.RoundToInt(X); bool step = State == Phase.Play && !Watching && Mathf.FloorToInt(X) % 2 == 0; bool down = State == Phase.Caught;
            if (down) { Box(px, px0 - 2, 14, 8, 3, Hood); Disc(px, px0 + 7, 15, 1, Cream); } else { Box(px, px0, 16, 4, 6, Hood); Disc(px, px0 + 2, 24, 2, Cream); Set(px, px0, 15, Blue); Set(px, px0 + 3, 15, Blue); if (step) Set(px, px0 + 4, 14, Blue); else Set(px, px0, 14, Blue); }
            if (State == Phase.Attract) { Print(px, text("c1_05_cab_attract"), 48, 4, Cream, true); return; }
            Print(px, Score.ToString("0000"), 3, 65, Cream, false);
            if (State == Phase.Caught) Print(px, text("c1_05_cab_caught"), 48, 4, Red, true); else if (State == Phase.Won) Print(px, text("c1_05_cab_won"), 48, 4, Yellow, true); else if (Warning || Watching) Print(px, text("c1_05_cab_hold"), 48, 4, Watching ? Red : Cream, true);
        }
        void DrawTable(Color32[] px, Func<string, string> text)
        {
            Print(px, text("c1_05_cab_table"), 48, 63, Yellow, true); string sam = text("c1_05_cab_sam"), you = text("c1_05_cab_you");
            for (int i = 0; i < 7; i++) { bool mine = SecondTime && i == 0; Print(px, (i + 1).ToString(), 14, 54 - i * 7, Cream, false); Print(px, mine ? you : sam, 28, 54 - i * 7, mine ? Red : Cream, false); Print(px, (99990 - i * 10).ToString(), 58, 54 - i * 7, Cream, false); }
            Print(px, "8", 14, 5, Cream, false); if ((int)(stateT * 2) % 2 == 0) Box(px, 28, 5, 4, 1, Cream); // the eighth line stays empty
        }
        static void Set(Color32[] p, int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < W && y < H) p[y * W + x] = c; }
        static void Box(Color32[] p, int x, int y, int w, int h, Color32 c) { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) Set(p, i, j, c); }
        static void Disc(Color32[] p, int cx, int cy, int r, Color32 c) { for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++) if (x * x + y * y <= r * r + r / 2) Set(p, cx + x, cy + y, c); }
        // 3x5 letters, five rows of three bits each
        const string Glyphs = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!?.'-";
        static readonly ushort[] Bits = { 0x2B7D, 0x6BAE, 0x3923, 0x6B6E, 0x79A7, 0x79A4, 0x396B, 0x5BED, 0x7497, 0x126A, 0x5BAD, 0x4927, 0x5F6D, 0x6B6D, 0x2B6A, 0x6BA4, 0x2B73, 0x6BAD, 0x388E, 0x7492, 0x5B6F, 0x5B6A, 0x5B7D, 0x5AAD, 0x5A92, 0x72A7, 0x7B6F, 0x2C97, 0x62A7, 0x628E, 0x5BC9, 0x798E, 0x39EF, 0x7292, 0x7BEF, 0x7BCE, 0x2482, 0x6282, 0x0002, 0x2400, 0x01C0 };
        public static int Width(string s) => string.IsNullOrEmpty(s) ? 0 : s.Length * 4 - 1;
        static void Print(Color32[] p, string s, int x, int y, Color32 c, bool centre)
        {
            if (string.IsNullOrEmpty(s)) return; s = s.ToUpperInvariant(); if (centre) x -= Width(s) / 2;
            foreach (char ch in s) { int g = Glyphs.IndexOf(ch); if (g >= 0) for (int r = 0; r < 5; r++) for (int k = 0; k < 3; k++) if ((Bits[g] >> (14 - r * 3 - k) & 1) != 0) Set(p, x + k, y + 4 - r, c); x += 4; }
        }
    }
}
