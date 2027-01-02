using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The scene for two of docs/tech/story-authoring.md, compiled with the tests like the other examples: the hoist in its plainest form. The game only plays chapters of its own story assembly.</summary>
    public sealed class ExamplePair : Chapter
    {
        public override string Id => "example_pair"; public override int Order => 199;
        const string Wound = "hoist_back"; // a number of the night: it is saved, sent and compared by itself

        public override IEnumerable<Beat> Beats()
        {
            yield return new PairBeat
            {
                Id = "co2.06_how_heavy", Checkpoint = true, Building = "c3.08", Setup = Hoist,
                Steps = new[]
                {
                    // 0: one of them upstairs, one at the wheel. No work yet, so somebody has to say when it is over
                    new PairStep { Goal = "co2_06_ui_01", Over = c => c.Near("dock_hoist", 2.5f) || c.Near("food_center", 6f) },
                    // 1: the work. Either may take either place; whoever is alone gets the other half done for him
                    new PairStep
                    {
                        Goal = "co2_06_ui_01", Job = night => new PairJob("hoist", 3, 11f, refusals: night.Refusals), FirstAt = "dock_hoist", SecondAt = "food_center", SecondDoes = "co2_06_ui_02",
                        Danny = c => Heavier(c, "co2_06_danny_02"), Zoe = c => Heavier(c, "co2_06_zoe_02"),
                        Cue = (c, cue) => { if ((cue & JobCue.Step) != 0) c.Sfx("mg_ratchet", StoryContext.Up("dock_hoist", 1.2f)); },
                        Done = (c, night) => night.Put("drum", new ThingPlace(StoryContext.Pos("food_center")))
                    }
                }
            };
        }

        /// <summary>Both machines, at any step, from nothing: after Continue, after a line that broke, after a friend who comes back in the middle.</summary>
        static void Hoist(StoryContext c, int step)
        {
            c.Stage(new Stage { Light = LightPreset.Blackout, Music = MusicState.Unease }); c.Allow();
            if (step == 0 && c.Decides) c.Two.Set(Wound, 0); // written where it is decided, and nowhere else
        }

        /// <summary>What one of them says. It runs on his machine only and ends with the step.</summary>
        static async Awaitable Heavier(StoryContext c, string line)
        {
            if (CoopTalk.On || !c.Near("dock_hoist", 2.5f)) return; // they are on a call: this is theirs to say
            await c.Until(() => c.Two.Job is { Step: >= 2 }); await c.Say(line);
        }
    }
}
