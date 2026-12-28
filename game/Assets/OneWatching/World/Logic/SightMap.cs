using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>What can be seen from where, worked out before the game is built (tools/dev/sight.py writes StreamingAssets/sight.json): for each part of a room the things and the parts of room models that a look from there can ever meet.
    /// An opening is only a rectangle in the picture; this knows that the walkway above the ceiling cannot be seen through the glass roof although it lies right behind its edge. It never says no when it does not know: a new thing, one that was moved in the layout, an eye outside every room.</summary>
    public sealed class SightMap
    {
        class File { public float[] shade; public Dictionary<string, Lamp> lamps; public float view, cell; public string[] keys; public Dictionary<string, int[]> at; public Dictionary<string, string> seen; }
        readonly Dictionary<string, int> index = new(StringComparer.Ordinal); readonly Dictionary<string, int[]> at; readonly Dictionary<string, byte[]> seen = new(StringComparer.Ordinal); readonly float view;
        /// <summary>edge of the parts the room models were cut into; the game has to cut them the same way</summary>
        public float Cell { get; } /** edge of the parts of a room it was looked from */ public float View => view; public int Keys => index.Count; public int Views => seen.Count;
        /// <summary>What a lamp that stays where it is lights first: whatever lies behind that is dark already and need not be drawn into its shadows.</summary>
        public sealed class Lamp
        {
            public int[] at; public string things; /** for each size of shadow parts, room and numbers of the parts */ public Dictionary<string, int[]>[] cells; byte[] bits;
            /// <param name="keys">numbers of the things; null: one of them is not known, so it is always drawn</param> <param name="cell">the part of the room model that is with them, -1: none</param>
            public bool Meets(int[] keys, string room, int cell, int size)
            {
                if (keys == null || size < 0 || cells == null || size >= cells.Length) return true; bits ??= Convert.FromBase64String(things ?? ""); foreach (int k in keys) if (Has(bits, k)) return true; return cell >= 0 && cells[size].TryGetValue(room, out var c) && Array.BinarySearch(c, cell) >= 0;
            }
        }
        readonly Dictionary<string, Lamp> lamps; readonly float[] shade;
        /// <summary>Null: this lamp is not known, or it stands somewhere else now.</summary>
        public Lamp Of(string id, Vector3 pos) { if (id == null || lamps == null || !lamps.TryGetValue(id, out var l) || l.at is not { Length: 3 }) return null; for (int k = 0; k < 3; k++) if (Mathf.Abs(pos[k] * 10 - l.at[k]) > 1.01f) return null; return l; }
        /// <summary>Number of a size of shadow parts, -1 when the map was made for others.</summary>
        public int Size(float cell) { for (int i = 0; i < (shade?.Length ?? 0); i++) if (Mathf.Approximately(shade[i], cell)) return i; return -1; }
        SightMap(File f) { lamps = f.lamps; shade = f.shade; view = f.view; Cell = f.cell; at = f.at; for (int i = 0; i < f.keys.Length; i++) index[f.keys[i]] = i; foreach (var (k, v) in f.seen) seen[k] = Convert.FromBase64String(v); }
        /// <returns>null when there is no such file, or none that can be read: then everything is seen</returns>
        public static SightMap Parse(string json) { if (string.IsNullOrEmpty(json)) return null; try { var f = JsonConvert.DeserializeObject<File>(json); return f?.keys == null || f.seen == null || f.at == null || !(f.view > 0) ? null : new SightMap(f); } catch (Exception e) when (e is JsonException or FormatException) { Debug.LogWarning("World: sight.json could not be read: " + e.Message); return null; } }
        /// <summary>The number of a thing that stands where it stood when the map was made; -1: unknown, always seen.</summary>
        public int Thing(string id, Vector3 pos) { if (id == null || !index.TryGetValue("#" + id, out int i) || !at.TryGetValue(id, out var p) || p.Length < 3) return -1; for (int k = 0; k < 3; k++) if (Mathf.Abs(pos[k] * 10 - p[k]) > 1.01f) return -1; return i; }
        /// <summary>The number of a part of a room model: everything of one material in one cell of the room.</summary>
        public int Shell(string room, string look, int cell) => index.TryGetValue(room + "/" + look + "/" + cell, out int i) ? i : -1;
        /// <summary>The place an eye is in; -1: none that is known.</summary>
        public int Part(Layout.Room r, Vector3 eye) { if (r == null) return -1; Grid(r.XZ, view, out int nx, out int nz); return CellAt(r.XZ, nx, nz, eye.x, eye.z); }
        /// <summary>One bit for each number; null: everything is seen from there.</summary>
        public byte[] From(Layout.Room r, int part) => r != null && part >= 0 && seen.TryGetValue(r.Id + "/" + part, out var b) ? b : null;
        public static bool Has(byte[] bits, int i) => bits == null || i < 0 || i >> 3 >= bits.Length || (bits[i >> 3] >> (i & 7) & 1) != 0;
        public static void Grid(Rect r, float cell, out int nx, out int nz) { nx = Mathf.Max(1, Mathf.RoundToInt(r.width / cell)); nz = Mathf.Max(1, Mathf.RoundToInt(r.height / cell)); }
        public static int CellAt(Rect r, int nx, int nz, float x, float z) => Mathf.Clamp((int)((z - r.yMin) / r.height * nz), 0, nz - 1) * nx + Mathf.Clamp((int)((x - r.xMin) / r.width * nx), 0, nx - 1);
        /// <summary>Can this box throw a shadow into a ball? Never no when it can.</summary>
        public static bool Falls(Bounds box, Vector3 lamp, Vector3 ball, float radius)
        {
            var way = ball - lamp; float far = way.magnitude; if (far <= radius) return true; var c = box.center - lamp; float r = box.extents.magnitude, open = radius / far, along = Vector3.Dot(c, way) / far, side = Mathf.Sqrt(Mathf.Max(0, c.sqrMagnitude - along * along)), k = Mathf.Sqrt(1 - open * open);
            return along > -r && along - r < far + radius && side * k - along * open <= r; // the cone that touches the ball from the lamp
        }
    }
}
