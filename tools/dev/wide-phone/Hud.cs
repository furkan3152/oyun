using UnityEngine;using UnityEngine.UIElements;namespace OneWatching.UI{public static class HudView{
        public static string Line(ChatWindow.Row m) => string.IsNullOrEmpty(m.User) ? El.Safe(m.Text) : $"<color={El.Hex(m.Color ?? Pal.Name(m.User))}><b>{El.Safe(m.User)}</b></color>  {El.Safe(m.Text)}";
        public static VisualElement TaskRow(string text, bool done) => El.Div(done ? "task done" : "task", El.Div("task-box", done ? El.Div("task-tick") : null), El.Txt(done ? "<s>" + El.Safe(text) + "</s>" : El.Safe(text), "task-text"));
}}
