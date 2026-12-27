namespace OneWatching
{
    /// <summary>What one night remembers, beyond single flags. Written into the run flags, so saves, checkpoints and death treat it like everything else: counters and habits survive a death, what he learned about hiding and the panels go back to the checkpoint.</summary>
    public sealed class NightRun
    {
        public NightCounters Night = new(); public Mind Mind = new(); public HideMemory Hides = new(); public NightPanels Panels = new();
        const string NightKey = "night_book", MindKey = "mind_book", HidesKey = "hides_book", PanelsKey = "panels_book";
        public void Write(FlagBag f) { f.Set(NightKey, SaveJson.Text(Night)); f.Set(MindKey, SaveJson.Text(Mind)); f.Set(HidesKey, SaveJson.Text(Hides)); f.Set(PanelsKey, SaveJson.Text(Panels)); }
        /// <summary>Opens the four books again: ask G.Run every time, never hold one. A run without them starts empty.</summary>
        public void Read(FlagBag f) { Night = Of(f, NightKey, new NightCounters()); var was = Mind; Mind = Of(f, MindKey, new Mind()); Mind.SameSettings(was); Hides = Of(f, HidesKey, new HideMemory()); Panels = Of(f, PanelsKey, new NightPanels()); if (G.Layout != null) Panels.UseOrder(G.Layout); }
        static T Of<T>(FlagBag f, string key, T empty) where T : class { string s = f.Get<string>(key); return string.IsNullOrEmpty(s) ? empty : SaveJson.Safe<T>(s) ?? empty; }
    }
}
