// Against the clock: what to run, what is allowed, and the card at the end. The same camcorder menu as everything else, and one sheet that can be saved.
using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    public static class SpeedText
    {
        /// <summary>"Out", or "Practice: Good Luck".</summary>
        public static string Goal(string goal) => goal != null && goal.Length == 8 && goal.StartsWith("chapter", StringComparison.Ordinal) ? T.S("sr_practice_of", T.S("sr_chapter_" + goal[7])) : T.S("sr_cat_" + goal);
        public static string Level(Difficulty d) => T.S("diff_" + d.ToString().ToLowerInvariant());
        /// <summary>The night that is the same for all has a name; every other one has a number that can be read out.</summary>
        public static string Night(bool any, int seed) => !any && seed <= 0 ? T.S("sr_night_fixed") : seed > 0 ? T.S("sr_card_seed", seed) : T.S("sr_night_any");
    }

    /// <summary>One start line, and under it everything that decides which table the run goes into.</summary>
    public sealed class SpeedPage : ListPage
    {
        public SpeedPlan Plan; public Difficulty Level; readonly Func<string, Difficulty, bool, float> best; readonly Action<string> act;
        /// <param name="act">"go", "seed", "rules"</param>
        public SpeedPage(SpeedPlan plan, Difficulty level, Func<string, Difficulty, bool, float> best, Action<string> act) : base(T.S("ui_mode_speedrun"), "speed") { Plan = plan; Level = level; if (Array.IndexOf(SpeedPlan.Goals, Plan.Goal) < 0) Plan.Goal = SpeedPlan.Goals[0]; this.best = best; this.act = act; Build(); }
        void Turns(string text, string value, string hint, Action<int> by) { Item it = null; it = Line(text, () => { by(1); Build(); }, hint, value); it.Adjust = d => { by(d); Build(); return true; }; }
        static int Round(int i, int n) => (i % n + n) % n;
        public void Build()
        {
            int keep = Mathf.Max(0, Index); ClearItems(); list.Body.Clear(); bool part = Plan.Chapter > 0;
            Line(T.S("sr_go"), () => act("go"), T.S(part || Plan.Seed > 0 ? "sr_go_practice" : "ui_mode_speedrun_help"));
            Turns(T.S("sr_goal"), part ? "" : SpeedText.Goal(Plan.Goal), T.S(part ? "sr_goal_part" : "sr_goal_" + Plan.Goal), d => { if (Plan.Chapter > 0) return; Plan.Goal = SpeedPlan.Goals[Round(Array.IndexOf(SpeedPlan.Goals, Plan.Goal) + d, SpeedPlan.Goals.Length)]; });
            Turns(T.S("sr_night"), SpeedText.Night(Plan.Any, Plan.Seed), T.S(Plan.Seed > 0 ? "sr_seed_help" : Plan.Any ? "sr_night_any_help" : "sr_night_fixed_help"), d => { if (Plan.Seed > 0) Plan.Seed = 0; else Plan.Any = !Plan.Any; });
            Turns(T.S("sr_level"), SpeedText.Level(Level), T.S("diff_" + Level.ToString().ToLowerInvariant() + "_desc"), d => Level = (Difficulty)Round((int)Level + d, 3));
            Turns(T.S("sr_part"), part ? T.S("sr_chapter_" + Plan.Chapter) : T.S("sr_part_none"), T.S("sr_part_help"), d => Plan.Chapter = Round(Plan.Chapter + d, 6));
            Line(T.S("sr_seed"), () => act("seed"), T.S("sr_seed_help")); Line(T.S("sr_rules"), () => act("rules"), T.S("sr_rules_help"));
            // the own times of this difficulty and this kind of night. A typed number is practice and has no table
            Note(T.S("sr_mine", SpeedText.Level(Level), SpeedText.Night(Plan.Any, 0)), "osd cam-sub"); var t = El.Div("speed-table").In(list.Body);
            if (part) Best(t, "chapter" + Plan.Chapter); else foreach (var g in SpeedPlan.Tables) Best(t, g); Focus(Mathf.Clamp(keep, 0, Items.Count - 1), true);
        }
        void Best(VisualElement t, string goal) { float s = best(goal, Level, Plan.Any); t.Add(El.Div("row speed-line", El.Txt(SpeedText.Goal(goal), "speed-name"), El.Txt(s > 0f ? Num.Run(s) : "-:--", "osd speed-time"))); }
    }

    /// <summary>What may be done in any order, what may not, and why no list of times stands on the internet.</summary>
    public sealed class SpeedRulesPage : ListPage
    {
        public SpeedRulesPage() : base(T.S("sr_rules"), "speed") { Part("sr_free"); Part("sr_fixed"); Note(T.S("sr_card_proof")); Line(T.S("ui_back"), () => Close()); }
        void Part(string id) { Note(T.S(id), "osd cam-sub"); for (int i = 1; i < 20 && T.Has(id + "_" + i); i++) Note(T.S(id + "_" + i), "cam-note speed-rule"); }
    }

    /// <summary>The night on one sheet. Everything on it is from the game: no name, no date, no place on this computer.</summary>
    public sealed class SpeedCardPage : ListPage
    {
        /** "watch" (also for whoever closes the card), "again", "menu" */ public string Answer { get; private set; } = "watch"; readonly Action<SpeedCardPage> save; float age; Item saved; const float Deaf = .8f; public bool Awake => age > Deaf;
        public SpeedCardPage(SpeedCard c, Action<SpeedCardPage> save) : base(SpeedText.Goal(c.Goal), "speedcard")
        {
            this.save = save; bool own = c.Counts && c.Best; var sheet = El.Div("speed-sheet"); column.Insert(1, sheet);
            sheet.Add(El.Div("row", El.Txt(Num.Run(c.Time), "osd speed-big"), c.HasDelta ? El.Txt(Num.Delta(c.Delta), c.Delta < 0f ? "osd speed-delta ahead" : "osd speed-delta") : null, own ? El.Txt(T.S("sr_card_best"), "osd speed-own") : null));
            sheet.Add(El.Txt(SpeedText.Level(c.Difficulty) + "   " + SpeedText.Night(c.Any || c.Typed, c.Seed) + "   " + T.S("sr_card_real", Num.Run(c.Real)), "speed-facts")); var e = c.Ending != null ? EndingBook.Current.Of(c.Ending) : null;
            sheet.Add(El.Txt((e?.Title != null && T.Has(e.Title) ? T.S("sr_card_ending", T.S(e.Title)) + "   " : "") + T.S("sr_card_deaths", c.Deaths) + "   " + T.S("sr_card_build", c.Build ?? ""), "speed-facts")); var rows = El.Div("speed-table").In(sheet);
            foreach (var r in c.Rows) rows.Add(El.Div("row speed-line", El.Txt(T.S("sr_chapter_" + r.Chapter), "speed-name"), El.Txt(r.Rank == '\0' ? "" : r.Rank.ToString(), "osd speed-rank"), El.Txt(r.HasDelta ? Num.Delta(r.Delta) : "", r.HasDelta && r.Delta < 0f ? "osd speed-delta ahead" : "osd speed-delta"), El.Txt(Num.Run(r.Seconds), r.Gold ? "osd speed-time gold" : "osd speed-time")));
            if (!c.Counts) Tell("sr_practice"); else { var also = c.Tables.FindAll(t => t != c.Goal); if (also.Count > 0) sheet.Add(El.Txt(T.S("sr_card_also", string.Join(", ", also.ConvertAll(SpeedText.Goal))), "speed-facts")); if (!c.Tables.Contains(c.Goal)) Tell("sr_card_other"); } void Tell(string id) => sheet.Add(El.Txt(T.S(id), "speed-facts warn"));
            Line(T.S(c.Ending != null ? "sr_card_watch" : "sr_card_on"), () => End("watch")); Line(T.S("sr_card_again"), () => End("again")); saved = Line(T.S("sr_card_save"), () => { if (saved.Enabled) this.save?.Invoke(this); }, T.S("sr_card_proof")); if (c.Ending != null) Line(T.S("ui_pause_menu"), () => End("menu"));
        }
        void End(string how) { Answer = how; Close(); }
        /// <summary>For one picture only the sheet is there, without the lines under it.</summary>
        public void Still(bool on) { list.visible = !on; this.Is("still", on); }
        public void Saved(bool ok) { saved.Enabled = !ok; saved.El.Is("disabled", ok); help.Set(T.S(ok ? "sr_card_saved" : "ui_death_notsaved")); }
        // the last thing he did was to turn a crank as fast as he could: the card does not take that for an answer
        public override void Submit() { if (age > Deaf) base.Submit(); } public override bool Cancel() => age <= Deaf || base.Cancel(); public override void Tick(float dt) { base.Tick(dt); age += dt; }
    }
}
