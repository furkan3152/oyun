using System; using System.Collections.Generic; using System.IO; using System.Linq; using Newtonsoft.Json.Linq; using NUnit.Framework;
namespace OneWatching.Tests
{
    /// <summary>The rules of a night exist twice: in tools/story/simulate.py, with which they were balanced, and here. Nights written by tools/story/export_nights.py have to come out the same. The test has 300 of them written; with OW_NIGHTS=file it takes those of the file (2,000 and more for a change of the rules).</summary>
    public class CompareNightsTests
    {
        [Test] public void TheSameNightEndsTheSameWay()
        {
            string file = Environment.GetEnvironmentVariable("OW_NIGHTS"); bool own = string.IsNullOrEmpty(file); if (own) { file = Path.Combine(UnityEngine.Application.temporaryCachePath, "nights.json"); Repo.Python("tools/story/export_nights.py", "--n", "300", "--out", file); } var nights = JArray.Parse(File.ReadAllText(file)); if (own) File.Delete(file); string data = UnityEngine.Application.streamingAssetsPath + "/";
            var book = EndingBook.Parse(File.ReadAllText(data + "endings.json")); var mb = MindBook.Parse(File.ReadAllText(data + "mind.json")); int later = 0; foreach (var s in mb.Slots) foreach (var v in s.Versions) { if (v.Later) later++; v.Later = false; }
            int slots = 0, badSlots = 0, badEnd = 0, badText = 0, badLean = 0, badCount = 0, badOn = 0, notes = 0; var bent = 0; var ends = new Dictionary<string, int>(); int n = 0;
            foreach (JObject night in nights)
            {
                n++; var c = new NightCounters(book); var m = new Mind(mb); int e = 0; string text = ""; var v = (JObject)night["v"];
                foreach (JArray x in night["events"]) switch ((string)x[0])
                {
                    case "n": m.Note(Enum.Parse<Habit>((string)x[1]), (bool)x[2], "c0.00." + e++, (float)x[3]); notes++; break;
                    case "b": m.Border((int)x[1]); for (int h = 0; h < 7; h++) if (Math.Abs(m.Lean((Habit)h) - (double)x[2][h]) > 1e-6) badLean++; break;
                    case "r": m.ReadAtBeat(); for (int h = 0; h < 7; h++) if (m.On((Habit)h) != (int)x[1][h]) badOn++; break;
                    case "p": { slots++; var got = m.Pick((string)x[1], (double)x[2]); if (got != (string)x[3]) { if (badSlots++ < 400) Console.WriteLine($"night {n} slot {x[1]}: {got} instead of {x[3]}  {m}"); } if (got != "neutral") bent++; if (n % 7 == 0) { var w = new Mind(mb); w = SaveJson.Parse<Mind>(SaveJson.Text(m)); /* through a save and back */ typeof(Mind).GetField("book", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(w, mb); m = w; } break; }
                }
                object V(string name) => name switch { "night_text" => text, "doll_in_bag" or "plinth_seconds" or "plinth_input" or "hand_taken" => v[name].ToObject<object>(), _ => c.Value(name) };
                foreach (JArray x in night["done"]) if ((string)x[0] == "writes") text = book.NightText((string)x[1], V); else { c.Once((string)x[0], (string)x[1]); c.Once((string)x[0], (string)x[1]); }
                foreach (var k in book.Counts.Keys) if (c.Count(k) != (int)v[k]) badCount++;
                if (text != (string)night["text"]) badText++; string end = null; foreach (var w in new[] { "c5.05_eight_plinths", "c5.06_his_hand", "c5.07_the_door" }) if ((end = book.Resolve(w, V)?.Id) != null) break; if (end != (string)night["ending"]) badEnd++; ends[end] = ends.GetValueOrDefault(end) + 1;
            }
            Console.WriteLine($"{n} nights, {notes} entries, {slots} slots ({bent} bent, {later} versions marked later): wrong slots {badSlots}, endings {badEnd}, texts {badText}, counters {badCount}, leans {badLean}, on {badOn}. " + string.Join(", ", ends.Select(k => k.Key + " " + k.Value)));
            Assert.AreEqual(0, badSlots + badEnd + badText + badCount + badLean + badOn);
        }
    }
}
