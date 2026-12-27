// scratch only: just enough of the interface toolkit to write a page out as HTML
using System; using System.Collections; using System.Collections.Generic; using System.Globalization; using System.Linq; using System.Reflection; using System.Text; using UnityEngine;
namespace UnityEngine.UIElements
{
    public enum PickingMode { Position, Ignore } public enum DisplayStyle { Flex, None } public enum Visibility { Visible, Hidden } public enum Overflow { Visible, Hidden } public enum Position { Relative, Absolute } public enum Align { Auto, FlexStart, Center, FlexEnd, Stretch } public enum Justify { FlexStart, Center, FlexEnd, SpaceBetween } public enum WhiteSpace { Normal, NoWrap } public enum LengthUnit { Pixel, Percent } public enum StyleKeyword { Undefined, Null, Auto, None, Initial } public enum LineCap { Butt, Round } public enum LineJoin { Miter, Bevel, Round } public enum FlexDirection { Column, Row }
    public struct Length { public float value; public LengthUnit unit; public Length(float v, LengthUnit u = LengthUnit.Pixel) { value = v; unit = u; } public static implicit operator Length(float f) => new(f); public static Length Percent(float v) => new(v, LengthUnit.Percent); public override string ToString() => value.ToString("0.###", CultureInfo.InvariantCulture) + (unit == LengthUnit.Percent ? "%" : "px"); }
    public struct Angle { public float value; public static Angle Degrees(float v) => new() { value = v }; public static implicit operator Angle(float f) => new() { value = f }; }
    public struct Translate { public Length x, y; public Translate(Length x, Length y) { this.x = x; this.y = y; } } public struct Rotate { public Angle angle; public Rotate(Angle a) { angle = a; } } public struct Scale { public Vector2 value; public Scale(Vector2 v) { value = v; } }
    public struct FontDefinition { public Font font; public static FontDefinition FromFont(Font f) => new() { font = f }; }
    public struct Background { public Texture t; public static Background FromRenderTexture(RenderTexture r) => new() { t = r }; }
    public struct StyleBackground { public Texture t; public StyleKeyword k; public StyleBackground(Texture2D x) { t = x; k = 0; } public StyleBackground(Background b) { t = b.t; k = 0; } public static implicit operator StyleBackground(StyleKeyword k) => new() { k = k }; }
    public struct S<T> { public T v; public bool set; public static implicit operator S<T>(T v) => new() { v = v, set = true }; public static implicit operator S<T>(StyleKeyword k) => new(); }
    public class Style
    {
        public readonly SortedDictionary<string, string> css = new(); static string F(float f) => f.ToString("0.###", CultureInfo.InvariantCulture);
        void L(string n, S<Length> v) { if (v.set) css[n] = v.v.ToString(); else css.Remove(n); }
        public LenP left { set => L("left", value.s); } public LenP right { set => L("right", value.s); } public LenP top { set => L("top", value.s); } public LenP bottom { set => L("bottom", value.s); } public LenP width { set => L("width", value.s); } public LenP height { set => L("height", value.s); } public LenP minHeight { set => L("min-height", value.s); } public LenP fontSize { set => L("font-size", value.s); }
        public LenP marginLeft { get => default; set => L("margin-left", value.s); } public LenP marginRight { get => default; set => L("margin-right", value.s); } public LenP marginTop { get => default; set => L("margin-top", value.s); } public LenP marginBottom { get => default; set => L("margin-bottom", value.s); } public LenP paddingLeft { set => L("padding-left", value.s); } public LenP paddingRight { set => L("padding-right", value.s); } public LenP paddingTop { set => L("padding-top", value.s); } public LenP paddingBottom { set => L("padding-bottom", value.s); }
        public float opacity { set => css["opacity"] = F(value); } public DisplayStyle display { get => css.TryGetValue("display", out var d) && d == "none" ? DisplayStyle.None : DisplayStyle.Flex; set { if (value == DisplayStyle.None) css["display"] = "none"; else css.Remove("display"); } } public Visibility visibility { set => css["visibility"] = value == Visibility.Hidden ? "hidden" : "visible"; } public Overflow overflow { set => css["overflow"] = value == Overflow.Hidden ? "hidden" : "visible"; } public Position position { set => css["position"] = value == Position.Absolute ? "absolute" : "relative"; }
        public Align alignSelf { set => css["align-self"] = value switch { Align.Center => "center", Align.FlexStart => "flex-start", Align.FlexEnd => "flex-end", _ => "stretch" }; } public WhiteSpace whiteSpace { set => css["white-space"] = value == WhiteSpace.NoWrap ? "nowrap" : "normal"; }
        static string C(Color c) => $"rgba({(int)(c.r * 255)},{(int)(c.g * 255)},{(int)(c.b * 255)},{F(c.a)})"; public Color color { set => css["color"] = C(value); } public Color backgroundColor { set => css["background-color"] = C(value); }
        public Translate translate { set => css["translate"] = value.x + " " + value.y; } public Rotate rotate { set => css["rotate"] = F(value.angle.value) + "deg"; } public Scale scale { set => css["scale"] = F(value.value.x) + " " + F(value.value.y); }
        public StyleBackground backgroundImage { set { if (value.t is object) css["background-image"] = "url('" + OneWatching.AssetCatalog.File(value.t) + "')"; else if (value.k == StyleKeyword.None) css["background-image"] = "none"; else css.Remove("background-image"); } } public FontDefinition unityFontDefinition { set => css["font-family"] = "'" + OneWatching.AssetCatalog.File(value.font) + "'"; }
    }
    public struct LenP { public S<Length> s; public static implicit operator LenP(float f) => new() { s = new Length(f) }; public static implicit operator LenP(Length l) => new() { s = l }; public static implicit operator LenP(StyleKeyword k) => default; }
    public class Resolved { public VisualElement e; public DisplayStyle display => e.style.display; }
    public class EventBase { public void StopPropagation() { } } public class PointerUpEvent : EventBase { public int button; } public class PointerEnterEvent : EventBase { } public class WheelEvent : EventBase { public Vector3 delta; } public class GeometryChangedEvent : EventBase { public Rect newRect; }
    public class Painter2D
    {
        public readonly StringBuilder svg = new(); public Color fillColor, strokeColor; public float lineWidth = 1; public LineCap lineCap; public LineJoin lineJoin; readonly StringBuilder d = new(); static string F(float f) => f.ToString("0.##", CultureInfo.InvariantCulture); static string C(Color c) => $"rgb({(int)(c.r * 255)},{(int)(c.g * 255)},{(int)(c.b * 255)})";
        public void BeginPath() => d.Clear(); public void MoveTo(Vector2 v) => d.Append($"M{F(v.x)} {F(v.y)}"); public void LineTo(Vector2 v) => d.Append($"L{F(v.x)} {F(v.y)}"); public void ClosePath() => d.Append('Z'); public void BezierCurveTo(Vector2 a, Vector2 b, Vector2 c) => d.Append($"C{F(a.x)} {F(a.y)} {F(b.x)} {F(b.y)} {F(c.x)} {F(c.y)}");
        public void Arc(Vector2 o, float r, Angle a, Angle b) { for (int i = 0; i <= 48; i++) { float t = Mathf.Lerp(a.value, b.value, i / 48f) * Mathf.Deg2Rad; var v = o + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * r; if (d.Length == 0) MoveTo(v); else LineTo(v); } }
        public void Fill() => svg.Append($"<path d=\"{d}\" fill=\"{C(fillColor)}\" fill-opacity=\"{F(fillColor.a)}\"/>"); public void Stroke() => svg.Append($"<path d=\"{d}\" fill=\"none\" stroke=\"{C(strokeColor)}\" stroke-opacity=\"{F(strokeColor.a)}\" stroke-width=\"{F(lineWidth)}\" stroke-linecap=\"{(lineCap == LineCap.Round ? "round" : "butt")}\"/>");
    }
    public class MeshGenerationContext { public Painter2D painter2D = new(); public MeshWriteData Allocate(int v, int i) => new(); }
    // meshes (the soft shade under the HUD) are not drawn here
    public class MeshWriteData { public void SetNextVertex(Vertex v) { } public void SetNextIndex(ushort i) { } }
    public struct Vertex { public static readonly float nearZ = 0f; public Vector3 position; public Color32 tint; public Vector2 uv; }
    public class VisualElement
    {
        public static int Next; public static Dictionary<int, float[]> Boxes = new(); public readonly int Id = Next++; public readonly List<VisualElement> kids = new(); public readonly List<string> cls = new(); public VisualElement parent; public Style style = new(); public Resolved resolvedStyle; public PickingMode pickingMode; public Action<MeshGenerationContext> generateVisualContent; public static int Lost;
        public VisualElement() { resolvedStyle = new Resolved { e = this }; }
        float[] B { get { if (Boxes.TryGetValue(Id, out var b)) return b; if (Boxes.Count > 0) Lost++; return new float[6]; } }
        public Rect layout => new(B[4], B[5], B[2], B[3]); public Rect contentRect => new(0, 0, B[2], B[3]); public Rect worldBound => new(B[0], B[1], B[2], B[3]);
        public int childCount => kids.Count; public VisualElement this[int i] => kids[i]; public void Add(VisualElement e) { e.RemoveFromHierarchy(); kids.Add(e); e.parent = this; } public void Insert(int i, VisualElement e) { e.RemoveFromHierarchy(); kids.Insert(i, e); e.parent = this; } public void Clear() { foreach (var k in kids) k.parent = null; kids.Clear(); } public void RemoveFromHierarchy() { parent?.kids.Remove(this); parent = null; } public void RemoveAt(int i) => kids[i].RemoveFromHierarchy(); public void BringToFront() { var p = parent; if (p != null) p.Add(this); }
        public bool Contains(VisualElement e) { for (; e != null; e = e.parent) if (e == this) return true; return false; }
        public void AddToClassList(string c) { if (!cls.Contains(c)) cls.Add(c); } public void RemoveFromClassList(string c) => cls.Remove(c); public void EnableInClassList(string c, bool on) { if (on) AddToClassList(c); else RemoveFromClassList(c); } public bool ClassListContains(string c) => cls.Contains(c);
        public void RegisterCallback<T>(Action<T> a) { }
        public void Html(StringBuilder s)
        {
            string c = string.Join(" ", cls) + (this is Label ? " unity-label" : ""); s.Append($"<div data-i=\"{Id}\" class=\"{c}\" style=\"{string.Join(";", style.css.Select(k => k.Key + ":" + k.Value))}\">");
            if (generateVisualContent != null) { var m = new MeshGenerationContext(); generateVisualContent(m); s.Append($"<svg style=\"position:absolute;left:0;top:0;overflow:visible\" width=\"{contentRect.width}\" height=\"{contentRect.height}\">{m.painter2D.svg}</svg>"); }
            if (this is Label l) s.Append(Rich(l.text)); foreach (var k in kids) k.Html(s); s.Append("</div>");
        }
        static string Rich(string t) { t = (t ?? "").Replace("&", "&amp;").Replace("<\u200b", "&lt;"); t = System.Text.RegularExpressions.Regex.Replace(t, "<color=(#[0-9a-fA-F]+)>", "<span style=\"color:$1\">").Replace("</color>", "</span>"); t = t.Replace("<alpha=#00>|", "<span style=\"opacity:0\">|</span>"); return t.Replace("\n", "<br>"); }
    }
    public class Label : VisualElement { public string text; public Label(string t = "") { text = t; } }
}
namespace OneWatching
{
    using Object = UnityEngine.Object;
    public static class AssetCatalog
    {
        static readonly Dictionary<string, Object> map = new(); static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Object, string> files = new(); const string A = "/home/user/oyun/game/Assets/Art/UI/";
        public static T Fake<T>(string file) where T : Object { var o = (T)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(T)); typeof(Object).GetField("m_CachedPtr", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(o, (IntPtr)1); files.Add(o, file); return o; }
        public static string File(Object o) => o is object && files.TryGetValue(o, out var f) ? f : "none";
        public static T Get<T>(string id) where T : Object
        {
            if (id == null) return null; if (map.TryGetValue(id, out var o)) return o as T; string f = typeof(T) == typeof(Font) ? id : new[] { A + id + ".png", A + id + ".jpg" }.FirstOrDefault(System.IO.File.Exists); if (f == null) return null; var n = Fake<T>(typeof(T) == typeof(Font) ? f : "file://" + f); map[id] = n; return n;
        }
    }
}
