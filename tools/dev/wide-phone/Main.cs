using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using Newtonsoft.Json; using UnityEngine; using UnityEngine.UIElements; using OneWatching; using OneWatching.UI;
class Log : ILogHandler { public void LogFormat(LogType t, UnityEngine.Object c, string f, params object[] a) => Console.WriteLine("LOG " + string.Format(f, a)); public void LogException(Exception e, UnityEngine.Object c) => Console.WriteLine(e); }
static class M
{
    static string Key(GameAction a) => a == GameAction.Interact ? "E" : a.ToString();
    static PhoneState State(string ch)
    {
        var s = new PhoneState { Minute = 604, Live = true, Viewers = 3, Views = 11, Unique = 1, Signal = PhoneSignal.Wifi }; var m = s.Model;

        if (T.Has("c1_07_mom_01")) { } m.AddVoicemail("mom_vm1", 455, s.Signal); m.AddVoicemail("mom_vm2", 512, s.Signal); m.AddVoicemail("mom_vm3", 598, s.Signal); m.HeardTo("mom_vm1", 1);
        foreach (var n in new[] { "note_01", "note_03", "note_05", "note_08", "note_10" }) m.AddNote(n);
        m.AddMessage("Zoe", "z1", "you still in there?? its almost 8", 470, PhoneSignal.Full); m.AddMessage("danny", "d1", "one more take. dont wait up", 471, s.Signal); m.AddMessage("mom", "m2", "Did you get the last bus?", 505, PhoneSignal.Wifi);
        void C(string u, string t, Color? c = null) => s.Chat.Add(u, t, c, false); C("pixelmoth", "is this the mall off route 9"); C("grubb_", "my cousin worked there. it closed for a reason"); C("user_4471829", "did you eat"); C("pixelmoth", "why does he keep looking left"); C("tapehead96", "behind you. no the other behind you"); C("grubb_", "ok that mannequin was NOT facing us before"); C("user_4471829", "you should sit down for a minute"); C("pixelmoth", "chat he is not ok"); C("tapehead96", "3 of us watching. there were 4");
        s.VoicemailLines = id => { var l = new List<string>(); for (int i = 1; i < 20; i++) { string k = $"{id}_mom_{i:00}"; if (!T.Has(k)) break; l.Add(T.S(k)); } return l; };
        return s;
    }
    static void Main(string[] a)
    {
        string dir = a[0], bg = a[1]; int W = int.Parse(a[2]), H = int.Parse(a[3]); float ui = float.Parse(a[4], System.Globalization.CultureInfo.InvariantCulture); string only = a.Length > 5 ? a[5] : null; Debug.unityLogger.logHandler = new Log(); G.Lines = LineDb.Load("/home/user/oyun/game/Assets/StreamingAssets/lines");
        string css = File.ReadAllText(Path.Combine(dir, "ui.css"));
        var pages = new Dictionary<string, Func<PhoneState, PhoneView, string>>
        {
            ["home"] = (s, v) => { s.Model.MissCall("mom", 590); v.Go(PhonePage.Home, true); return "up"; },
            ["messages"] = (s, v) => { v.Go(PhonePage.Messages); return "up"; },
            ["thread"] = (s, v) => { v.Go(PhonePage.Messages); v.Submit(); return "up"; },
            ["answer"] = (s, v) => { s.Signal = PhoneSignal.OneBar; s.Minute = 192; s.Full = true; foreach (var q in new[] { "did you eat today", "what do you do when it gets quiet" }) { s.Model.AddMessage("mom", q, q, 192); s.Answers.Ask(q + "x", 0, q); } v.Go(PhonePage.Messages); v.Focus(v.Items.FindIndex(i => i.Hint == "mom")); v.Submit(); v.Focus(v.Items.FindIndex(i => i.Hint == "what do you do when it gets quiet")); if (v.Resting != null) { var p = new HoldPrompt(); v.PlaceFor(v.Resting).Add(p); p.Set(T.S("ui_answer"), .4f, false, Key, true); } return "up"; },
            ["drafts"] = (s, v) => { v.Drafts(new[] { "still filming. home by 10", "bus broke down. staying at a friends", "can you come get me", "..." }, _ => { }); return "up"; },
            ["typing"] = (s, v) => { s.Signal = PhoneSignal.OneBar; s.Minute = 192; s.Full = true; var w = new SelfWriting(() => new[] { new WriteStep { Text = "can you come get me", Pause = 9 } }, 1); for (int i = 0; i < 17; i++) w.Key(); v.Write(w, new[] { "c4_10_mom_01", "me:c4_10_danny_02", "c4_10_mom_02", "me:c4_10_danny_03", "c4_10_mom_03" }); return "up"; },
            ["voicemail"] = (s, v) => { v.Go(PhonePage.Voicemail); v.ShowVoicemail("mom_vm3"); v.VoicemailLine("mom_vm3", 1); var p = new HoldPrompt(); v.PlaceFor(null).Add(p); p.Set(T.S("ui_vm_stop"), 0, false, Key, true); return "up"; },
            ["voicemail_list"] = (s, v) => { v.Go(PhonePage.Voicemail); return "up"; },
            ["gallery"] = (s, v) => { s.Clips.Add((AssetCatalog.Fake<Texture2D>("file://" + bg), 214)); s.Model.Unlock("x"); v.Go(PhonePage.Gallery); v.Focus(1); return "up"; },
            ["album"] = (s, v) => { v.Go(PhonePage.Gallery); v.Submit(); return "up"; },
            ["posted"] = (s, v) => { v.Go(PhonePage.Gallery); v.Focus(1); v.Submit(); v.Focus(1); return "up"; },
            ["normal"] = (s, v) => { s.Model.Unlock("normal"); v.Go(PhonePage.Gallery); v.Focus(3); v.Submit(); v.Focus(1); return "up"; },
            ["code"] = (s, v) => { v.Go(PhonePage.Gallery); v.Focus(3); v.Submit(); v.Digit(0); v.Digit(6); v.Focus(1); return "up"; },
            ["live"] = (s, v) => { s.Stream = AssetCatalog.Fake<Texture2D>("file://" + bg); v.Go(PhonePage.Live); return "up"; },
            ["tasks"] = (s, v) => { s.List = new List<ListLine> { new("Batteries", true), new("Tape"), new("Find a way out", true), new("Not the front", false, true), new("Turn the lights on"), new("Call somebody") }; v.Go(PhonePage.Tasks); return "up"; },
            ["notes"] = (s, v) => { v.Go(PhonePage.Notes); v.Focus(2); return "up"; },
            ["analytics"] = (s, v) => { s.Full = true; s.Signal = PhoneSignal.OneBar; s.Minute = 192; v.Go(PhonePage.Analytics); return "up"; },
            ["analytics_end"] = (s, v) => { s.Full = true; s.Signal = PhoneSignal.OneBar; s.Minute = 192; v.Go(PhonePage.Analytics); return "scroll"; },
            ["analytics_saved"] = (s, v) => { v.Go(PhonePage.Analytics); return "up"; },
            ["call"] = (s, v) => { var c = new Incoming("mom", 20); v.ShowCall(c, "ui_phone_wificall"); var p = new HoldPrompt(); v.CallFoot.Add(p); p.Set(T.S("ui_answer"), .35f, false, Key, true); return "ring"; },
            ["peek"] = (s, v) => { s.Banner = "Mom: Did you get the last bus?"; v.Go(PhonePage.Home, true); return "peek"; },
        };
        foreach (var (name, run) in pages)
        {
            if (only != null && !only.Split(',').Contains(name)) continue; VisualElement.Next = 0; VisualElement.Lost = 0; VisualElement.Boxes = new(); string lay = Path.Combine(dir, name + ".json"); bool second = File.Exists(lay); if (second) foreach (var b in JsonConvert.DeserializeObject<Dictionary<int, float[]>>(File.ReadAllText(lay))) VisualElement.Boxes[b.Key] = b.Value;
            var s = State(name); s.Cracked = name.StartsWith("answer") ; var root = new VisualElement(); root.Cls("ow fill"); float width = ScreenShape.WidthInReference(W, H); var v = new PhoneView(s); root.Add(v); v.Text(ui); typeof(PhoneView).GetMethod("Place", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(v, new object[] { width });
            string how = run(s, v); if (how == "up" || how == "scroll") v.Raise(true); else if (how == "peek") v.Peek(99); for (int i = 0; i < 240; i++) v.Carry(1 / 60f, Vector2.zero, 0, 0, true); if (how == "scroll" && second) v.Nav(new Vector2Int(0, 1)); for (int i = 0; i < 90; i++) { if (how == "scroll" && i % 10 == 0 && second) v.Nav(new Vector2Int(0, 1)); v.Tick(1 / 60f); }
            var over = new VisualElement(); over.Cls("fill"); root.Add(over); float right = PhoneFrame.Right(width) + 34; if (how == "up" || how == "scroll") { var sb = El.Div("subs", El.Div("sub", El.Txt("<color=#f0914a>Mom</color>  You don't have to come out. I can leave it by the door.", "sub-text"))).In(over); sb.style.left = right; sb.style.right = 44; }
            over.Add(El.Div("counter", El.Txt("3", "sign counter-n"), El.Txt("watching", "sign counter-w"))); over.Add(El.Div("tasks", El.Div(null, HudView.TaskRow("Find a way out", false))));
            if (second && VisualElement.Lost > 0) Console.WriteLine($"{name}: {VisualElement.Lost} boxes missing");
            var h = new StringBuilder(); root.Html(h); float k = 1080f / (H - 2 * ScreenShape.Bar(W, H)); File.WriteAllText(Path.Combine(dir, name + ".html"), $"<!doctype html><meta charset=utf8><style>{css}\nhtml,body{{margin:0;background:#000;overflow:hidden}}#pic{{position:absolute;left:0;top:{ScreenShape.Bar(W, H)}px;width:{W}px;height:{H - 2 * ScreenShape.Bar(W, H)}px;overflow:hidden;background:url('file://{bg}') center/cover}}#ref{{position:absolute;left:0;top:0;width:{width.ToString(System.Globalization.CultureInfo.InvariantCulture)}px;height:1080px;transform-origin:0 0;transform:scale({(1 / k).ToString(System.Globalization.CultureInfo.InvariantCulture)})}}</style><div id=pic><div id=ref>{h}</div></div>");
            if (second) { float hi = PhoneFrame.Top(); Console.Write(name + " "); }
        }
        Console.WriteLine();
    }
}
