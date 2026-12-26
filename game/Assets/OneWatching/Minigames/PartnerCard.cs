using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
namespace OneWatching.Minigames
{
    /// <summary>What the other player reads out loud: a service card held low in front of the camera. Rows of what the person at the panel cannot see.</summary>
    public sealed class PartnerCard
    {
        MgKit kit; MinigameKind kind; int level; Text body; string clue; float up, silent; Transform paper; bool closing;
        public void Open(MinigameKind k, int lv, string c)
        {
            Close(); kind = k; level = lv; kit = new MgKit("Partner card"); paper = kit.Part("card", null, Vector3.zero, kit.M.Box(Vector3.zero, new Vector3(.17f, .13f, .0012f), .0003f), kit.Cream); float z = -.0012f; kit.Label(paper, new Vector3(0, .05f, z), MinigameHub.Text("mg_card_title"), .013f, .16f, "Anton-Regular"); kit.Label(paper, new Vector3(0, -.053f, z), MinigameHub.Text("mg_card_" + k.ToString().ToLowerInvariant()), .0088f, .155f, "CourierPrime-Regular");
            if (k == MinigameKind.Wires) for (int i = 0; i < c.Length; i++) { float x = (i - (c.Length - 1) * .5f) * .026f; kit.Label(paper, new Vector3(x, .024f, z), (i + 1).ToString(), .014f, .03f); kit.Part("symbol", paper, new Vector3(x, -.005f, z), kit.M.Symbol(Vector3.zero, .0095f, c[i] - '0'), kit.Ink, false); }
            else body = kit.Label(paper, new Vector3(0, .002f, z), "", .0165f, .16f, "CourierPrime-Regular"); up = 0; Live(c);
        }
        public void Live(string c) { silent = 0; if (kit == null || c == clue) return; clue = c; if (body) body.text = Format(kind, level, c); }
        public void Close() { clue = null; body = null; paper = null; kit?.Destroy(); kit = null; }
        public void Tick(float dt) { if (kit == null) return; up = Mathf.MoveTowards(up, 1, dt * 2.5f); if (G.Net == null || !G.Net.Active || !G.Net.PartnerConnected) { silent += dt; if (silent > 2) Close(); } }
        public void Late()
        {
            if (kit == null) return; var c = G.Player?.Cam; if (!c) c = Camera.main; if (!c) return; float e = Mathf.SmoothStep(0, 1, up), t = Time.time; kit.Root.SetPositionAndRotation(c.transform.TransformPoint(new Vector3(-.13f + Mathf.Sin(t * .9f) * .003f, -.24f + e * .13f + Mathf.Cos(t * 1.2f) * .003f, .36f)), c.transform.rotation * Quaternion.Euler(14, -9, 3));
        }

        /// <summary>Turns the short wire format of MgLogic.Clue into rows a person can read out.</summary>
        public static string Format(MinigameKind k, int level, string c)
        {
            var s = new StringBuilder(); var p = c.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            switch (k)
            {
                case MinigameKind.Fuses: for (int i = 0; i < p.Length; i++) s.Append(i == 0 ? "" : i == 3 ? "\n" : "  ").Append((char)('A' + i)).Append(':').Append(p[i]); return s.ToString();
                case MinigameKind.Breakers: int across = p.Length > 3 ? 2 : 1; for (int i = 0; i < p.Length; i++) { bool keep = p[i].EndsWith("!"); if (i > 0) s.Append(i % across == 0 ? "\n" : "   "); s.Append((keep ? p[i].Substring(0, p[i].Length - 1) + "A*" : p[i] + "A").PadRight(4)); } return s.ToString();
                case MinigameKind.Valve: return p.Length == 3 ? $"{p[0]}\n{p[1]} - {p[2]}" : c; case MinigameKind.Signal: case MinigameKind.Crank: return c + "%"; case MinigameKind.Keypad: return string.Join(" ", c.ToCharArray());
                case MinigameKind.Projector: for (int i = 0; i < c.Length; i++) s.Append(i == 0 ? "" : i % 4 == 0 ? "\n" : " ").Append(i + 1).Append(c[i] == '1' ? "\u2191" : "\u2193"); return s.ToString();
                default: return c;
            }
        }
    }
}
