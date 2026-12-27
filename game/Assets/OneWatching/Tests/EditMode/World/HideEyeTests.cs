using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using OneWatching.PlayerLogic;
using OneWatching.World;
namespace OneWatching.Tests
{
    /// <summary>Whoever hides sees with his own eyes, from inside, out through the gap that is drawn before them. For every hiding place of the building.</summary>
    public class HideEyeTests
    {
        internal static List<Solid> Furnished(Layout l) { var m = new WorldManifest(); m.ReadPropCatalog(System.IO.File.ReadAllText(Malls.Asset("Art/Props/catalog.json"))); var s = Solids.Build(l); m.AddProps(l, s); return s; }
        /// <summary>As HideSpot does it.</summary>
        static float Height(Layout.Anchor a) => a.Eye != 0f ? a.Eye : a.Kind switch { "ballpit" => .62f, "crate" => .82f, "castle" => .95f, "fridge" => 1.25f, "stall" => 1.55f, _ => 1.5f };
        static HideStyle Style(Layout.Anchor a) => HideStyle.Of(a.Family ?? HideKinds.Family(a.Kind));
        static Vector3 Eye(Layout.Anchor a, bool leans) { float h = Height(a); var e = a.Pos + Vector3.up * h; if (leans) { var v = HideShapes.Lean(Style(a).View, h); e += a.Rot * new Vector3(v.x, 0f, v.z) + Vector3.up * v.y; } return e; }
        /// <summary>How far one sees until something solid; a thing one is inside of has its opening where HideShapes paints it.</summary>
        /// <param name="gone">what is painted before him stands for this thing: he does not see the model</param>
        internal static float Sees(List<Solid> near, HashSet<string> own, string gone, Vector3 eye, Vector3 dir, float far)
        {
            float best = far; foreach (var s in near)
            {
                if (s.Kind is "window" or "glass" || s.Id != null && (s.Id == gone || own != null && own.Contains(s.Id) && Malls.In(s, eye))) continue; var inv = Quaternion.Inverse(s.Rot); Vector3 o = inv * (eye - s.Center), d = inv * dir, h = s.Size / 2f; float a = 0f, b = best; bool hit = true;
                for (int k = 0; k < 3 && hit; k++) { if (Mathf.Abs(d[k]) < 1e-6f) { hit = Mathf.Abs(o[k]) < h[k]; continue; } float t0 = (-h[k] - o[k]) / d[k], t1 = (h[k] - o[k]) / d[k]; if (t0 > t1) (t0, t1) = (t1, t0); a = Mathf.Max(a, t0); b = Mathf.Min(b, t1); hit = a <= b; } if (hit) best = Mathf.Min(best, a);
            }
            return best;
        }
        static string Gone(Layout l, Layout.Anchor a) => l.InsideOf(a) is { } p && HideShapes.Replaces(Style(a).View, p.Type, "") ? p.Id : null;
        static List<Solid> Near(List<Solid> all, Vector3 p, float r) => all.Where(s => (s.Center - p).magnitude < r + s.Size.magnitude / 2).ToList();
        /// <summary>Every look through what is open: direction from the middle of the opening, and how far it goes.</summary>
        static List<(float yaw, float pitch, float far)> Looks(List<Solid> near, Layout l, Layout.Anchor a, bool leans)
        {
            var own = l.FurnitureAt(a.Pos); var s = Style(a); string gone = Gone(l, a); float open = s.View == HideView.Cloth ? .97f : .5f; /* linen: one sees shadows through it */ var eye = Eye(a, leans); var found = new List<(float, float, float)>(); bool paints = HideShapes.Paints(s.View);
            for (float y = -Mathf.Min(s.Yaw + 30f, 180f); y <= Mathf.Min(s.Yaw + 30f, 179f); y += 2f) for (float p = -s.Up - 15f; p <= s.Down + 15f; p += 2f) if (!paints || HideShapes.Paint(s.View, leans && HideShapes.OwnPeek(s.View), y, p, 7).a < open) found.Add((y, p, Sees(near, own, gone, eye, a.Rot * Quaternion.Euler(p, y, 0f) * Vector3.forward, 8f)));
            return found;
        }

        [Test] public void TheEyeIsInsideThePlaceAndInNoWall()
        {
            var bad = new List<string>(); foreach (var (name, l) in Malls.All)
            {
                var all = Furnished(l); foreach (var a in l.Hide.Values) foreach (bool leans in new[] { false, true })
                {
                    var eye = Eye(a, leans); var own = l.FurnitureAt(a.Pos); string who = $"{name}: {a.Id} ({a.Family}{(leans ? ", leaning" : "")})"; foreach (var s in Near(all, eye, .1f)) if (Malls.In(s, eye) && !(s.Kind == "furniture" && (s.Id == Gone(l, a) || own.Contains(s.Id) && all.Count(x => x.Id == s.Id) == 1 || leans && s.Id.Contains("_chair_")))) bad.Add($"{who}: in {s.Kind} {s.Id}");
                    if (l.RoomAt(eye) == null) bad.Add(who + ": in no room");
                }
            }
            CollectionAssert.IsEmpty(bad);
        }
        [Test] public void HeSeesOutThroughTheGap()
        {
            var bad = new List<string>(); foreach (var (name, l) in Malls.All)
            {
                var all = Furnished(l); foreach (var a in l.Hide.Values)
                {
                    var near = Near(all, a.Pos, 9f); string text = null; bool ok = false; foreach (bool leans in new[] { false, true }) { var s = Looks(near, l, a, leans); int far = s.Count(x => x.far > 2f); ok |= far >= 6; text += $" {(leans ? "leaning" : "still")} {far}/{s.Count} looks, farthest {(s.Count == 0 ? 0f : s.Max(x => x.far)):0.0} m;"; }
                    if (System.Environment.GetEnvironmentVariable("OW_HIDE_TABLE") != null) System.Console.WriteLine($"{name} {a.Id} {a.Family} {Height(a)}{text}"); if (!ok) bad.Add($"{name}: {a.Id} ({a.Family}):{text}");
                }
            }
            CollectionAssert.IsEmpty(bad, "from there one sees nothing");
        }
        [Test] public void OnlyWhatIsPaintedGoesAway()
        {
            Assert.IsTrue(HideShapes.Replaces(HideView.Slats, "lockers_row", "door_3")); Assert.IsTrue(HideShapes.Replaces(HideView.Window, "photo_booth", "curtain")); Assert.IsFalse(HideShapes.Replaces(HideView.Window, "photo_booth", "photo_booth")); Assert.IsFalse(HideShapes.Replaces(HideView.Ankles, "cinema_seats", "seat_1")); Assert.IsFalse(HideShapes.Replaces(HideView.Floor, "table_tech", "table_tech"));
            foreach (var (name, l) in Malls.All) { Assert.AreEqual("photo_booth", l.InsideOf(l.Hide["hide_photo_booth"])?.Type, name); if (l.Hide.TryGetValue("hide_backdrop", out var b)) Assert.AreEqual("photo_backdrop", l.InsideOf(b)?.Type); if (l.Hide.TryGetValue("hide_toy_tent", out var t)) { var p = l.InsideOf(t); Assert.AreEqual("play_tent", p.Type); Assert.IsFalse(p.Parts.Exists(x => x.center.z > .3f && x.size.x > 1f), "the tent is open in front"); } }
        }
        /// <summary>c1.08: he comes to the booth twice. The places are those of Ch1.Closing.Gary.</summary>
        [Test] public void TheGuardPassesBeforeTheBoothInView()
        {
            foreach (var (name, l) in Malls.All)
            {
                var a = l.Hide["hide_photo_booth"]; var s = Style(a); Vector3 booth = l.Anchors["photo_booth"].Pos, eye = Eye(a, false), front = booth + l.Anchors["photo_booth_inside"].Forward * .15f + Vector3.right * .5f, pass = front + Vector3.right * 1.6f; var near = Near(Furnished(l), a.Pos, 9f); var own = l.FurnitureAt(a.Pos);
                float Seen(Vector3 foot)
                {
                    int n = 0, seen = 0; for (float h = .1f; h < 1.8f; h += .1f) for (float w = -.2f; w < .25f; w += .1f) { var to = foot + Vector3.up * h - eye; to += Vector3.Cross(Vector3.up, to.normalized) * w; var q = Quaternion.Inverse(a.Rot) * to; float yaw = Mathf.Atan2(q.x, q.z) * Mathf.Rad2Deg, pitch = -Mathf.Atan2(q.y, new Vector2(q.x, q.z).magnitude) * Mathf.Rad2Deg; n++; if (Mathf.Abs(yaw) < s.Yaw + 30f && HideShapes.Paint(s.View, false, yaw, pitch, 7).a < .5f && Sees(near, own, null, eye, to.normalized, to.magnitude) > to.magnitude - .05f) seen++; } return seen / (float)n;
                }
                // he comes out of the coffee shop to beside the booth, and later from there to before the curtain
                float at = Seen(front), way = 0f, longest = 0f; foreach (var (from, to) in new[] { (l.Doors["d_coffee"].Pos, pass), (pass, front) }) { float step = (to - from).magnitude * .01f; for (float t = 0f; t < 1f; t += .01f) { if (Seen(Vector3.Lerp(from, to, t)) > .5f) way += step; else way = 0f; longest = Mathf.Max(longest, way); } }
                System.Console.WriteLine($"c1.08 {name}: he stands before it {at:0%} in view, going past {longest:0.0} m of his way"); Assert.Greater(at, .5f, name + ": he stands before the curtain"); Assert.Greater(longest, 2f, name + ": he goes past");
            }
        }
    }
}
