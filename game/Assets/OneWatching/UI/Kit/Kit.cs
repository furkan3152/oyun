// Small helpers so that views read like a layout. Look and spacing live in ow_ui.uss; only values that change at run time are set here.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>Text by line id, with key names filled in.</summary>
    public static class T
    {
        static readonly HashSet<string> missing = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => missing.Clear();
        public static bool Has(string id) => G.Lines != null && !string.IsNullOrEmpty(id) && G.Lines.Has(id);
        public static string S(string id) { if (Has(id)) return G.Lines.Get(id).Text; if (missing.Add(id ?? "")) Debug.LogWarning($"UI: line '{id}' is missing"); return id ?? ""; }
        public static string S(string id, params object[] a) => Num.Fill(S(id), a);
        /// <summary>The line, or the fallback when it does not exist (no warning).</summary>
        public static string Or(string id, string fallback) => Has(id) ? G.Lines.Get(id).Text : fallback;
    }

    public static class Pal
    {
        public static readonly Color Ink = C(0x0d0c0a), Cream = C(0xefe6d2), Mustard = C(0xe3a81c), Red = C(0xe5261f), Orange = C(0xf0914a), Cold = C(0x9fb3c6), Dim = new(0.937f, 0.902f, 0.824f, 0.55f);
        public static Color C(int rgb, float a = 1f) => new((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, a);
        // chat name colours: chalky, and none of the five that mean something in this game
        static readonly Color[] names = { C(0x8fb7d9), C(0xb79ad1), C(0xd99ab4), C(0x86c2bd), C(0xc7b49a), C(0xa9b0c9), C(0xcf9f8d), C(0xb5c4d6) };
        /// <summary>The numbers account never picked a colour.</summary>
        public static Color Name(string user) { if (string.IsNullOrEmpty(user) || user.StartsWith("user_", StringComparison.Ordinal)) return C(0xd8d4cb); int h = 17; foreach (char c in user) h = h * 31 + c; return names[(h & 0x7fffffff) % names.Length]; }
        /// <summary>How light a colour is, 0..1, as the rule for readable text counts it.</summary>
        public static float Light(Color c) { static float L(float v) => v <= .04045f ? v / 12.92f : Mathf.Pow((v + .055f) / 1.055f, 2.4f); return .2126f * L(c.r) + .7152f * L(c.g) + .0722f * L(c.b); }
        /// <summary>The same colour, as pale as it has to be to stand on a Shade. A viewer may have chosen black.</summary>
        public static Color Legible(Color c) { for (int i = 0; i < 20 && Light(c) < .62f; i++) c = Color.Lerp(c, Color.white, .1f); return c; }
        /// <summary>Black under subtitles. The project mixes in linear light, where half black hides hardly anything; so half here is half to the eye.</summary>
        public static Color Under(float back) => new(0f, 0f, 0f, 1f - Mathf.Pow(1f - Mathf.Clamp01(back) * .92f, 2.2f));
        /// <summary>Speaker colours follow the colour rule: orange is only Mom, pale yellow only those the show looks at. With voices nobody understands, name and colour say who speaks.</summary>
        public static Color Speaker(string s)
        {
            if (s == null) return Cream; bool Is(params string[] n) { foreach (var x in n) if (s.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0) return true; return false; }
            return Is("mom") ? Orange : Is("danny") ? C(0xffffff) : Is("zoe") ? C(0xc9b3e6) : Is("nell", "ricky") ? C(0xeadb9a) : Is("sam") ? C(0xd9b98c) : Is("gary", "guard") ? C(0xb9cbb0) : Is("officer") ? C(0xa9bccb) : Is("kid", "boy") ? C(0xe8b9b0) : Cold;
        }
    }

    public static class El
    {
        public static VisualElement Div(string cls = null, params VisualElement[] kids) => new VisualElement { pickingMode = PickingMode.Ignore }.Cls(cls).With(kids);
        public static Label Txt(string text, string cls = null) { var l = new Label(text) { pickingMode = PickingMode.Ignore }; l.Cls(cls); return l; }
        public static E Cls<E>(this E e, string cls) where E : VisualElement { if (cls != null) foreach (var c in cls.Split(' ')) if (c.Length > 0) e.AddToClassList(c); return e; }
        public static E With<E>(this E e, params VisualElement[] kids) where E : VisualElement { foreach (var k in kids) if (k != null) e.Add(k); return e; }
        public static E In<E>(this E e, VisualElement parent) where E : VisualElement { parent.Add(e); return e; }
        public static void Is(this VisualElement e, string cls, bool on) => e.EnableInClassList(cls, on);
        public static E Show<E>(this E e, bool on) where E : VisualElement { e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; return e; }
        public static E Op<E>(this E e, float a) where E : VisualElement { e.style.opacity = a; return e; }
        public static E At<E>(this E e, float x, float y) where E : VisualElement { e.style.left = x; e.style.top = y; return e; }
        public static E Size<E>(this E e, float w, float h) where E : VisualElement { e.style.width = w; e.style.height = h; return e; }
        public static E Move<E>(this E e, float x, float y) where E : VisualElement { e.style.translate = new Translate(x, y); return e; }
        public static E Turn<E>(this E e, float deg) where E : VisualElement { e.style.rotate = new Rotate(Angle.Degrees(deg)); return e; }
        public static E Zoom<E>(this E e, float s) where E : VisualElement { e.style.scale = new Scale(new Vector2(s, s)); return e; }
        public static E Font<E>(this E e, float px) where E : VisualElement { e.style.fontSize = px; return e; }
        public static E Ink<E>(this E e, Color c) where E : VisualElement { e.style.color = c; return e; }
        public static E Fill<E>(this E e, Color c) where E : VisualElement { e.style.backgroundColor = c; return e; }
        public static E PctW<E>(this E e, float p) where E : VisualElement { e.style.width = new Length(p, LengthUnit.Percent); return e; }
        public static E PctH<E>(this E e, float p) where E : VisualElement { e.style.height = new Length(p, LengthUnit.Percent); return e; }
        /// <summary>Catalog picture as background. Without the asset the element keeps its plain colour from the style sheet.</summary>
        public static E Pic<E>(this E e, string id) where E : VisualElement { var t = AssetCatalog.Get<Texture2D>(id); if (t != null) e.style.backgroundImage = new StyleBackground(t); return e; }
        public static E Pic<E>(this E e, Texture t) where E : VisualElement
        {
            if (t is RenderTexture rt) e.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(rt)); else if (t is Texture2D t2) e.style.backgroundImage = new StyleBackground(t2); else e.style.backgroundImage = StyleKeyword.None;
            return e;
        }
        public static void Set(this Label l, string text) { if (l.text != text) l.text = text; }
        /// <summary>Plain text for a rich-text label: a chat message cannot bring its own tags.</summary>
        public static string Safe(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("<", "<\u200b");
        public static string Hex(Color c) => $"#{(int)(c.r * 255 + .5f):x2}{(int)(c.g * 255 + .5f):x2}{(int)(c.b * 255 + .5f):x2}";
    }

    /// <summary>Something that can have the focus: mustard means "you are looking at this".</summary>
    public class Item
    {
        public VisualElement El; public Action Submit, Focused; /** left and right on a value; returns true when it used the input */ public Func<int, bool> Adjust; public string Hint, Group; public bool Enabled = true, Muted; public Func<Rect> Area;
        public Rect Rect => Area != null ? Area() : El.worldBound; public bool Visible => Enabled && El.resolvedStyle.display != DisplayStyle.None;
    }

    /// <summary>A screen that takes input. One Page at a time has it; the service keeps the stack.</summary>
    public abstract class Page : VisualElement
    {
        public readonly List<Item> Items = new(); public int Index { get; private set; } = -1; public Item Current => Index >= 0 && Index < Items.Count ? Items[Index] : null;
        public Action Closed; /** freezes the player's controls while it is open */ public virtual bool Modal => true; public virtual bool Wraps => true; /** show the mouse pointer */ public virtual bool Pointer => true;
        /// <summary>Sound names; the audio module maps them.</summary>
        public Action<string> Sound; bool byPointer; /** the finger that is on the glass has moved a list or a value: letting go chooses nothing */ public static bool Dragged; /** the game is already on its way: nothing on this page can be chosen any more */ public static bool Leaving; public void Tap(Item it) { Focus(Items.IndexOf(it)); if (it.Submit != null) Fire(it); }
        protected Page(string cls) { this.Cls("page"); this.Cls(cls); pickingMode = PickingMode.Position; }

        public Item Add(Item it)
        {
            Items.Add(it); it.El.pickingMode = PickingMode.Position; it.El.AddToClassList("item");
            it.El.RegisterCallback<PointerEnterEvent>(_ => { if (it.Enabled) { byPointer = true; Focus(Items.IndexOf(it)); byPointer = false; } });
            it.El.RegisterCallback<PointerUpEvent>(e => { if (e.button != 0 || !it.Enabled || Dragged) return; Focus(Items.IndexOf(it)); if (it.Submit != null) { e.StopPropagation(); Fire(it); } });
            return it;
        }
        public Item Button(VisualElement el, Action submit, string hint = null) => Add(new Item { El = el, Submit = submit, Hint = hint });
        public void ClearItems() { Items.Clear(); Index = -1; }
        public void Focus(int i, bool quiet = false)
        {
            if (i == Index || i < 0 || i >= Items.Count) return; Current?.El.RemoveFromClassList("focus"); Index = i; var it = Items[i]; it.El.AddToClassList("focus");
            if (!quiet) Sound?.Invoke("ui_move"); it.Focused?.Invoke(); FocusChanged(it, byPointer);
        }
        protected virtual void FocusChanged(Item it, bool pointer) { }
        void Fire(Item it) { if (Leaving) return; if (!it.Muted) Sound?.Invoke("ui_ok"); it.Submit?.Invoke(); }

        readonly List<Rect> rects = new(); readonly List<int> map = new();
        public virtual void Nav(Vector2Int dir)
        {
            if (Items.Count == 0) return;
            if (Current == null || !Current.Visible) { FocusFirst(); return; }
            if (dir.x != 0 && Current.Adjust != null && Current.Adjust(dir.x)) { Sound?.Invoke("ui_adjust"); return; }
            rects.Clear(); map.Clear(); int at = 0; for (int i = 0; i < Items.Count; i++) if (Items[i].Visible) { if (i == Index) at = map.Count; map.Add(i); rects.Add(Items[i].Rect); }
            int n = NavMap.Next(rects, at, dir, Wraps); if (n >= 0 && n < map.Count) Focus(map[n]);
        }
        public void FocusFirst() { for (int i = 0; i < Items.Count; i++) if (Items[i].Visible) { Focus(i, true); return; } }
        public virtual void Submit() { var c = Current; if (c != null && c.Visible) Fire(c); }
        /// <summary>Esc / B. Returns false when this page does not close that way.</summary>
        public virtual bool Cancel() { Sound?.Invoke("ui_back"); Close(); return true; }
        public virtual void Typed(char c) { } public virtual void Digit(int n) { }
        /// <summary>dt is real time: menus work while the game is paused.</summary>
        public virtual void Tick(float dt) { }
        public virtual void Shown() { if (Index < 0) FocusFirst(); }
        public bool IsOpen => parent != null;
        public void Close() { if (parent == null) return; RemoveFromHierarchy(); var c = Closed; Closed = null; c?.Invoke(); }
    }

    /// <summary>Scrolling area without scroll bars to grab: wheel, focus and stick move it.</summary>
    public sealed class Scroller : VisualElement
    {
        public readonly VisualElement Body; float target, now; readonly VisualElement thumb; public Action<float> Scrolled;
        public Scroller(string cls = null)
        {
            this.Cls("scroller"); this.Cls(cls); pickingMode = PickingMode.Position; hierarchyAdd(Body = El.Div("scroll-body")); hierarchyAdd(thumb = El.Div("scroll-thumb"));
            RegisterCallback<WheelEvent>(e => { By(e.delta.y * 26f); e.StopPropagation(); });
        }
        void hierarchyAdd(VisualElement e) => Add(e);
        public float Max => Mathf.Max(0, Body.layout.height - contentRect.height); public float Position => now; public bool AtEnd => target >= Max - 4f; /** drawn units for one of its own: the phone is drawn larger than it is laid out */ public float Size => Body.layout.height > 1f && Body.worldBound.height > 1f ? Body.worldBound.height / Body.layout.height : 1f;
        public void By(float d) => target = Mathf.Clamp(target + d, 0, Max);
        public void ToEnd() => target = Max; public void Reset() { target = now = 0; Body.Move(0, 0); }
        /// <summary>Keeps an element of Body in view with some room around it.</summary>
        public void Reveal(VisualElement e, float margin = 60f)
        {
            float h = contentRect.height; if (h <= 0 || e == null) return; var b = Body.worldBound; var r = e.worldBound; float k = Body.layout.height > 0 && b.height > 0 ? Body.layout.height / b.height : 1f, y = (r.yMin - b.yMin) * k, eh = r.height * k;
            if (y - margin < target) target = Mathf.Clamp(y - margin, 0, Max); else if (y + eh + margin > target + h) target = Mathf.Clamp(y + eh + margin - h, 0, Max);
        }
        public void Tick(float dt)
        {
            float max = Max; target = Mathf.Clamp(target, 0, max); float old = now; now = Mathf.Abs(target - now) < 0.5f ? target : Mathf.Lerp(now, target, 1f - Mathf.Exp(-dt * 16f)); if (now != old) { Body.Move(0, -now); Scrolled?.Invoke(now); }
            thumb.Show(max > 2f); if (max > 2f) { float h = contentRect.height, th = Mathf.Max(40f, h * h / (h + max)); thumb.style.height = th; thumb.Move(0, (h - th) * now / max); }
        }
    }
}
