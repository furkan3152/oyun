using UnityEngine;
using UnityEngine.UI;
namespace OneWatching.Minigames
{
    /// <summary>The hardware you see. It only reads the logic, so what the player sees and what the rules know cannot drift apart.</summary>
    public abstract class MgView
    {
        public MgKit K; public MgLogic L; public float Work = -.05f, Height = 1.42f; public Vector3 Aim; public Vector2 Half = new(.24f, .3f); /** hangs on a wall */ public bool Wall = true; /** needs no hand tool */ public bool Bare; /** held in the hands: moves with the camera */ public bool InHand; protected Transform tool; Vector2 toolPos; float press, spin, jolt;
        protected static string T(string id) => MinigameHub.Text(id);
        public abstract void Build(); public abstract void Show(float dt);
        /// <summary>Loop names that run while the hardware is open.</summary>
        public virtual string LoopName => null; public virtual void LoopMix(out float vol, out float pitch) { vol = .5f; pitch = 1; }

        public static MgView For(MgLogic l) => l switch { Wires => new WiresView(), Fuses => new FusesView(), Breakers => new BreakersView(), Valve => new ValveView(), Keypad => new KeypadView(), Signal s => s.Phone ? new PhoneView() : new SignalView(), Crank c => c.OnChain ? new ChainView() : new CrankView(), Projector => new ProjectorView(), Rhythm r => r.Breath ? new BreathView() : new BurgerView(), _ => null };
        public void Begin(MgLogic l) { L = l; K = new MgKit("Minigame " + l.Kind); Build(); if (!Bare) { tool = Tool(); toolPos = l.Ptr; } }

        /// <summary>Black-handled screwdriver, tip at the origin, handle towards the player's right hand.</summary>
        protected virtual Transform Tool()
        {
            var t = K.Pivot("tool", null, Vector3.zero); var r = K.Pivot("grip", t, Vector3.zero); r.localRotation = Quaternion.FromToRotation(Vector3.back, new Vector3(.34f, -.5f, -.8f));
            K.Part("blade", r, Vector3.zero, K.M.Box(new Vector3(0, 0, -.004f), new Vector3(.0075f, .0014f, .008f), .0004f).Lathe(Vector3.zero, 14, 0, 360, new(.0032f, -.105f), new(.0032f, -.01f), new(.0008f, -.002f)), K.Steel); K.Part("ferrule", r, Vector3.zero, K.M.Lathe(Vector3.zero, 18, 0, 360, new(.0085f, -.112f), new(.0062f, -.1f), new(.003f, -.098f)), K.Steel);
            var h = K.M.Lathe(Vector3.zero, 10, 0, 360, new(0, -.205f), new(.008f, -.204f), new(.0128f, -.196f), new(.0138f, -.17f), new(.0116f, -.135f), new(.0128f, -.118f), new(.0092f, -.11f)); K.Part("handle", r, Vector3.zero, h, K.Bakelite); return t;
        }
        protected float Spin { set => spin = value; }
        public void Jolt(float a) => jolt = Mathf.Max(jolt, a);
        public void Frame(float dt, bool held)
        {
            Show(dt); K.Tick(dt); if (!tool) return; bool show = !L.Away; if (tool.gameObject.activeSelf != show) tool.gameObject.SetActive(show); toolPos = Vector2.Lerp(toolPos, L.Ptr, 1 - Mathf.Exp(-dt * 34)); press = Mathf.MoveTowards(press, held ? 1 : 0, dt * 9); jolt = Mathf.MoveTowards(jolt, 0, dt * 3);
            float t = Time.time; var sway = new Vector3(Mathf.PerlinNoise(t * .7f, 0) - .5f, Mathf.PerlinNoise(0, t * .6f) - .5f, 0) * .003f + new Vector3(Mathf.Sin(t * 71), Mathf.Cos(t * 63), 0) * jolt * .008f; tool.localPosition = new Vector3(toolPos.x, toolPos.y, Work - Mathf.Lerp(.02f, .002f, press)) + sway * (1 - press * .7f); var g = tool.GetChild(0); var axis = new Vector3(.34f, -.5f, -.8f); g.localRotation = Quaternion.AngleAxis(-spin, axis) * Quaternion.FromToRotation(Vector3.back, axis);
        }
        protected static Vector3 At(Vector2 p, float z) => new(p.x, p.y, z);
    }

    sealed class WiresView : MgView
    {
        Wires w; Cable[] cable; Transform[] tag, ferrule, screw; Renderer[] lamp; float turn;
        public override void Build()
        {
            w = (Wires)L; Work = -.058f; Half = new(.25f, .29f); K.Cabinet(.5f, .58f, .1f); K.Plate(new Vector3(0, .238f, -.085f), .44f, .05f, T("mg_wires_title"), T("mg_wires_line"));
            K.Part("block", null, Vector3.zero, K.M.Box(new Vector3(.13f, -.015f, -.022f), new Vector3(.075f, .43f, .036f), .004f), K.Bakelite); K.Part("conduit", null, Vector3.zero, K.M.Box(new Vector3(-.225f, -.015f, -.045f), new Vector3(.03f, .44f, .055f), .006f), K.Dark); screw = new Transform[w.T]; lamp = new Renderer[w.T];
            for (int i = 0; i < w.T; i++)
            {
                var p = At(w.Term[i], -.043f); K.Part("saddle", null, p, K.M.Box(new Vector3(0, 0, .002f), new Vector3(.034f, .024f, .005f), .001f), K.Copper, false); screw[i] = K.Screw(null, p + Vector3.back * .006f); lamp[i] = K.Lamp(null, p + new Vector3(.028f, 0, .001f), .0042f);
                var plate = K.Part("tag plate", null, new Vector3(.203f, w.Term[i].y, -.03f), K.M.Box(Vector3.zero, new Vector3(.042f, .042f, .003f), .0008f), K.Cream, false); if (w.Split) K.Label(plate, new Vector3(0, 0, -.0024f), (i + 1).ToString(), .024f, .04f); else K.Part("symbol", plate, new Vector3(0, 0, -.0024f), K.M.Symbol(Vector3.zero, .0125f, w.TermTag[i]), K.Ink, false);
            }
            cable = new Cable[w.N]; tag = new Transform[w.N]; ferrule = new Transform[w.N];
            for (int i = 0; i < w.N; i++)
            {
                cable[i] = new Cable(26, 9, .0052f, 42); K.Own(cable[i].Mesh); K.Part("wire", null, Vector3.zero, cable[i].Mesh, K.Weave(w.Tag[i])); ferrule[i] = K.Part("bare end", null, Vector3.zero, K.M.Lathe(Vector3.zero, 10, 0, 360, new(0, -.007f), new(.0032f, -.006f), new(.0032f, .012f)), K.Copper, false);
                tag[i] = K.Pivot("tag", null, Vector3.zero); K.Part("paper", tag[i], new Vector3(0, -.024f, -.007f), K.M.Box(Vector3.zero, new Vector3(.033f, .033f, .0008f), .0002f), K.Cream); K.Part("symbol", tag[i], new Vector3(0, -.024f, -.0078f), K.M.Symbol(Vector3.zero, .0105f, w.Tag[i]), K.Ink, false); K.Part("string", tag[i], new Vector3(0, -.004f, -.006f), K.M.Box(Vector3.zero, new Vector3(.0012f, .013f, .0012f), .0002f), K.Ink, false);
            }
        }
        public override void Show(float dt)
        {
            for (int i = 0; i < w.N; i++)
            {
                bool held = w.Grab == i; float z = held ? Work - .008f : -.05f; var e = At(w.End[i], z); var s = new Vector3(-.21f, w.Rest[i].y, -.045f); float sag = held ? .012f : .03f; cable[i].Bezier(s, s + new Vector3(.055f, 0, -.012f), e + new Vector3(-.06f, -sag, -.004f), e); cable[i].Upload();
                var dir = e - cable[i].P[22]; ferrule[i].localPosition = e; if (dir.sqrMagnitude > 1e-8f) ferrule[i].localRotation = Quaternion.LookRotation(-dir); tag[i].localPosition = cable[i].P[17]; tag[i].localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 1.7f + i) * 2.5f + (held ? (w.Ptr.x - w.End[i].x) * 500 : 0));
            }
            for (int t = 0; t < w.T; t++) { float k = 0; bool ok = false; for (int i = 0; i < w.N; i++) if (w.Seat[i] == t) { k = w.Tight[i]; ok = w.Fixed[i]; } screw[t].localRotation = Quaternion.Euler(0, 0, -k * 1440); screw[t].localPosition = At(w.Term[t], -.049f + k * .005f); K.Light(lamp[t], ok || k > 0 && Mathf.Repeat(k * 6, 1) < .5f && !MinigameHub.LessFlicker); }
            turn += w.Turning >= 0 ? dt * 420 : 0; Spin = turn;
        }
        public override string LoopName => "mg_hum"; public override void LoopMix(out float v, out float p) { v = .16f + .12f * w.Progress; p = 1; }
    }

    sealed class FusesView : MgView
    {
        Fuses f; Transform[] body; Transform lever; Renderer[] lamp; float lev;
        static Vector2 Turn(float r, float z) => new(r, z);
        protected override Transform Tool()
        {
            var t = K.Pivot("tool", null, Vector3.zero); var r = K.Pivot("grip", t, Vector3.zero); var m = K.M; for (int s = -1; s <= 1; s += 2) { m.Box(new Vector3(s * .0165f, 0, -.022f), new Vector3(.004f, .02f, .055f), .001f); m.Box(new Vector3(s * .011f, 0, -.075f), new Vector3(.007f, .017f, .07f), .002f); } K.Part("puller", r, Vector3.zero, m.Box(new Vector3(0, 0, -.135f), new Vector3(.032f, .02f, .06f), .005f), K.Bakelite); return t;
        }
        public override void Build()
        {
            f = (Fuses)L; Work = -.06f; Half = new(.26f, .29f); K.Cabinet(.5f, .58f, .1f); K.Plate(new Vector3(0, .238f, -.085f), .44f, .05f, T("mg_fuses_title"), T("mg_fuses_line")); K.Part("slate", null, Vector3.zero, K.M.Box(new Vector3(f.HasMain ? -.035f : 0, .1f, -.014f), new Vector3(f.HasMain ? .37f : .42f, .15f, .02f), .004f), K.Bakelite);
            K.Part("tray", null, Vector3.zero, K.M.Box(new Vector3(0, -.2f, -.045f), new Vector3(.42f, .008f, .08f)).Box(new Vector3(0, -.187f, -.084f), new Vector3(.42f, .034f, .005f)), K.Dark); lamp = new Renderer[f.Need.Length];
            for (int i = 0; i < f.Need.Length; i++)
            {
                var p = At(f.SlotPos[i], -.03f); K.Part("clips", null, p, K.M.Box(new Vector3(0, .024f, 0), new Vector3(.026f, .008f, .022f), .0015f).Box(new Vector3(0, -.024f, 0), new Vector3(.026f, .008f, .022f), .0015f), K.Copper);
                var card = K.Part("rating card", null, new Vector3(p.x, -.002f, -.03f), K.M.Box(Vector3.zero, new Vector3(.054f, .044f, .002f), .0005f), K.Cream, false); if (f.Split) K.Label(card, new Vector3(0, 0, -.0016f), ((char)('A' + i)).ToString(), .026f, .05f); else { K.Label(card, new Vector3(0, .006f, -.0016f), f.Need[i] + "A", .022f, .054f); var b = K.M; Bands(b, f.Need[i], new Vector3(0, -.0145f, -.0016f), true); K.Part("bands", card, Vector3.zero, b, K.Ink, false); }
                lamp[i] = K.Lamp(null, new Vector3(p.x, .158f, -.026f), .0045f);
            }
            var glass = K.Own(K.M.Rod(Vector3.zero, .0105f, .034f, .002f, 22).Bake("tube")); var caps = K.Own(K.M.Rod(new Vector3(0, 0, -.022f), .0125f, .013f, .0025f, 22).Rod(new Vector3(0, 0, .022f), .0125f, .013f, .0025f, 22).Bake("caps")); body = new Transform[f.All.Count]; var up = Quaternion.Euler(90, 0, 0);
            for (int i = 0; i < body.Length; i++)
            {
                var u = f.All[i]; var t = body[i] = K.Pivot("fuse", null, Vector3.zero); var tube = K.Part("tube", t, Vector3.zero, glass, K.Ceramic); tube.localRotation = up; K.Part("caps", t, Vector3.zero, caps, K.Steel).localRotation = up;
                if (u.Blown) { K.Part("soot", t, new Vector3(0, .002f, -.0109f), K.M.Arc(Vector3.zero, 0, .008f, 0, 360, 9).Arc(new Vector3(.003f, -.006f, -.0001f), 0, .005f, 0, 360, 7).Arc(new Vector3(-.004f, .007f, 0), 0, .0045f, 0, 360, 7), K.Soot, false); }
                else { K.Label(t, new Vector3(0, .0045f, -.0113f), u.Rating.ToString(), .0135f, .03f); var b = K.M; Bands(b, u.Rating, new Vector3(0, -.0085f, -.0112f), false); K.Part("bands", t, Vector3.zero, b, K.Ink, false); }
            }
            if (!f.HasMain) return; K.Part("main base", null, Vector3.zero, K.M.Box(new Vector3(f.MainPos.x, f.MainPos.y, -.02f), new Vector3(.06f, .13f, .03f), .004f), K.Bakelite); lever = K.Pivot("lever", null, At(f.MainPos, -.036f) + Vector3.down * .045f); K.Part("blade", lever, Vector3.zero, K.M.Box(new Vector3(0, .035f, 0), new Vector3(.012f, .07f, .004f), .001f), K.Copper); K.Part("grip", lever, new Vector3(0, .082f, -.004f), K.M.Box(Vector3.zero, new Vector3(.04f, .024f, .02f), .007f), K.Rubber); K.Part("main plate", null, At(f.MainPos, -.03f) + Vector3.down * .085f, K.M.Box(Vector3.zero, new Vector3(.066f, .026f, .002f), .0005f), K.Cream, false); K.Label(null, At(f.MainPos, -.03f) + Vector3.down * .085f + Vector3.back * .0016f, T("mg_main"), .02f, .06f, "Anton-Regular"); lev = f.MainOn ? 0 : 1;
        }
        static void Bands(MeshMaker m, int rating, Vector3 c, bool card) { int n = System.Array.IndexOf(Fuses.Ratings, rating) + 1; for (int i = 0; i < n; i++) m.Quad(c + Vector3.right * (i - (n - 1) * .5f) * (card ? .0075f : .0032f), card ? .004f : .0018f, card ? .009f : .006f); }
        public override void Show(float dt)
        {
            for (int i = 0; i < body.Length; i++) { var u = f.All[i]; bool on = !u.Gone; if (body[i].gameObject.activeSelf != on) body[i].gameObject.SetActive(on); if (!on) continue; bool h = f.Grab == u; body[i].localPosition = At(u.Pos, h ? Work - .004f : u.Slot >= 0 ? -.045f : -.062f); body[i].localRotation = Quaternion.Euler(0, 0, u.Slot >= 0 && !h ? 0 : h ? Mathf.Clamp((L.Ptr.x - u.Pos.x) * -700, -20, 20) : i % 3 * 7 - 7); }
            for (int i = 0; i < lamp.Length; i++) K.Light(lamp[i], f.Good(i) && (!f.HasMain || f.MainOn)); if (lever) { lev = Mathf.MoveTowards(lev, f.MainOn ? 0 : 1, dt * 9); lever.localRotation = Quaternion.Euler(-lev * 62, 0, 0); }
        }
        public override string LoopName => "mg_hum"; public override void LoopMix(out float v, out float p) { v = f.HasMain && !f.MainOn ? .02f : .2f; p = 1; }
    }

    sealed class BreakersView : MgView
    {
        Breakers b; Transform[] rocker; float[] tilt; Renderer[] lamp; MgKit.Meter a, c; Transform main;
        public override void Build()
        {
            b = (Breakers)L; Work = -.066f; Half = new(.26f, .32f); K.Cabinet(.52f, .64f, .1f); K.Plate(new Vector3(0, .284f, -.085f), .46f, .046f, T("mg_breakers_title"), T(b.Legs ? "mg_breakers_line3" : b.Level == 1 ? "mg_breakers_line1" : "mg_breakers_line2"));
            K.Part("bus", null, Vector3.zero, K.M.Box(new Vector3(-.05f, -.02f, -.012f), new Vector3(.32f, .37f, .018f), .004f), K.Dark); rocker = new Transform[b.N]; tilt = new float[b.N]; lamp = new Renderer[b.N]; string pool = b.Level == 3 ? "mg_shop_" : "mg_cab_";
            for (int i = 0; i < b.N; i++)
            {
                var p = b.Pos[i]; K.Part("breaker", null, At(p, -.034f), K.M.Box(Vector3.zero, new Vector3(.128f, .066f, .03f), .004f).Box(new Vector3(-.036f, 0, -.017f), new Vector3(.03f, .04f, .006f), .0015f), K.Bakelite); rocker[i] = K.Pivot("rocker", null, At(p, -.052f) + Vector3.left * .036f); K.Part("toggle", rocker[i], Vector3.zero, K.M.Box(new Vector3(0, 0, -.007f), new Vector3(.018f, .014f, .022f), .004f), K.Ceramic);
                var card = K.Part("card", null, At(p, -.051f) + Vector3.right * .021f, K.M.Box(Vector3.zero, new Vector3(.076f, .058f, .002f), .0005f), K.Cream, false); K.Label(card, new Vector3(0, .0165f, -.0016f), b.Level == 2 ? Cabinet(i) : T(pool + ((i + L.Level * 3) % 8 + 1)), .0118f, .076f); if (!b.Split) K.Label(card, new Vector3(b.Keep[i] ? -.012f : 0, -.0095f, -.0016f), b.Amps[i] + "A", .03f, .07f, "Anton-Regular"); if (b.Keep[i] && !b.Split) K.Part("keep", card, new Vector3(.023f, -.0095f, -.0016f), K.M.Symbol(Vector3.zero, .009f, 6), K.Ink, false);
                lamp[i] = K.Lamp(null, At(p, -.05f) + new Vector3(-.0585f, 0, 0), .0035f); if (b.Legs) { K.Label(null, At(p, -.0505f) + new Vector3(-.036f, .0275f, 0), "A", .0115f, .02f, color: new Color(.6f, .6f, .57f)); K.Label(null, At(p, -.0505f) + new Vector3(-.036f, -.0275f, 0), "B", .0115f, .02f, color: new Color(.6f, .6f, .57f)); }
            }
            float full = b.Limit * 2; a = new MgKit.Meter(K, null, new Vector3(b.Legs ? -.1f : -.05f, .205f, -.03f), .045f, 8, b.Legs ? "A" : T("mg_amps"), full); a.Range(0, b.Limit / full); if (b.Legs) { c = new MgKit.Meter(K, null, new Vector3(.02f, .205f, -.03f), .045f, 8, "B", full); c.Range(0, b.Limit / full); }
            var mp = At(b.MainPos, 0); K.Part("main plate", null, Vector3.zero, K.M.Box(mp + Vector3.back * .02f, new Vector3(.1f, .22f, .032f), .005f), K.Bakelite); main = K.Pivot("main", null, mp + new Vector3(0, -.06f, -.04f)); K.Part("arm", main, Vector3.zero, K.M.Box(new Vector3(-.018f, .05f, 0), new Vector3(.007f, .1f, .012f), .002f).Box(new Vector3(.018f, .05f, 0), new Vector3(.007f, .1f, .012f), .002f), K.Steel); K.Part("grip", main, new Vector3(0, .105f, 0), K.M.Box(Vector3.zero, new Vector3(.07f, .024f, .024f), .009f), K.Rubber);
            K.Part("main card", null, mp + new Vector3(0, .125f, -.03f), K.M.Box(Vector3.zero, new Vector3(.09f, .028f, .002f), .0005f), K.Cream, false); K.Label(null, mp + new Vector3(0, .125f, -.032f), T("mg_main"), .022f, .09f, "Anton-Regular");
        }
        public override void Show(float dt)
        {
            for (int i = 0; i < b.N; i++) { float want = b.Legs ? b.Leg[i] == 1 ? -1 : b.Leg[i] == 2 ? 1 : 0 : b.Leg[i] == 0 ? 1 : -1; tilt[i] = Mathf.MoveTowards(tilt[i], want, dt * 16); rocker[i].localRotation = Quaternion.Euler(-tilt[i] * 24, 0, 0); rocker[i].localPosition = At(b.Pos[i], -.052f) + new Vector3(-.036f, -tilt[i] * .009f, 0); K.Light(lamp[i], b.Leg[i] != 0); }
            float full = b.Limit * 2; a.Set(b.NeedleA / full, dt, b.NeedleA > b.Limit ? Mathf.Sin(Time.time * 47) * 1.4f : 0); c?.Set(b.NeedleB / full, dt, b.NeedleB > b.Limit ? Mathf.Sin(Time.time * 43) * 1.4f : 0); main.localRotation = Quaternion.Euler(-58 + 58 * Mathf.SmoothStep(0, 1, b.MainOn ? 1 : b.Main), 0, 0);
        }
        /// <summary>The same name as on the machine itself: "GOPHER GRUDGE · 9 A" without the number, which stands under it.</summary>
        static string Cabinet(int i) { string s = T("c2_07_cab_" + (i + 1).ToString("00")); int d = s.IndexOf(" \u00b7", System.StringComparison.Ordinal); return d > 0 ? s.Substring(0, d) : s; }
        public override string LoopName => "mg_hum"; public override void LoopMix(out float v, out float p) { float o = Mathf.Clamp01(Mathf.Max(b.NeedleA, b.NeedleB) / b.Limit - .6f); v = .15f + o * .35f; p = 1 + o * .04f; }
    }

    sealed class ValveView : MgView
    {
        Valve v; Transform wheel; MgKit.Meter m; Renderer[] lamp; int stage = -1; float puff;
        public override void Build()
        {
            v = (Valve)L; Work = -.13f; Height = 1.12f; Aim = new Vector3(0, .085f, 0); Half = new(.2f, .31f); K.Part("pipe", null, new Vector3(0, .02f, -.03f), K.M.Rod(Vector3.zero, .048f, 1.1f, .004f, 28), K.Paint).localRotation = Quaternion.Euler(90, 0, 0); var fl = K.M; for (int s = -1; s <= 1; s += 2) fl.Rod(new Vector3(0, 0, s * .17f), .078f, .022f, .004f, 28); K.Part("flanges", null, new Vector3(0, .02f, -.03f), fl, K.Dark).localRotation = Quaternion.Euler(90, 0, 0);
            var bolts = K.M; for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; bolts.Rod(new Vector3(Mathf.Cos(a) * .064f, Mathf.Sin(a) * .064f, s * .17f), .0065f, .036f, .001f, 6); } K.Part("bolts", null, new Vector3(0, .02f, -.03f), bolts, K.Steel).localRotation = Quaternion.Euler(90, 0, 0); K.Part("bonnet", null, Vector3.zero, K.M.Lathe(Vector3.zero, 24, 0, 360, new(0, -.125f), new(.009f, -.125f), new(.009f, -.095f), new(.026f, -.09f), new(.03f, -.07f), new(.05f, -.05f)), K.Steel);
            wheel = K.Pivot("wheel", null, new Vector3(0, 0, -.12f)); K.Part("rim", wheel, Vector3.zero, K.M.Ring(Vector3.zero, .13f, .0095f, 48, 10), K.Paint); var sp = K.M; for (int i = 0; i < 5; i++) { float a = (90 + i * 72) * Mathf.Deg2Rad; var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); var n = new Vector3(-d.y, d.x, 0) * .0055f; for (int s = -1; s <= 1; s += 2) sp.Poly(d * .07f, d * .015f + n + Vector3.back * s * .004f, d * .128f + n * .8f + Vector3.back * s * .004f, d * .128f - n * .8f + Vector3.back * s * .004f, d * .015f - n + Vector3.back * s * .004f).Poly(d * .07f, d * .015f + s * n + Vector3.back * .004f, d * .128f + s * .8f * n + Vector3.back * .004f, d * .128f + s * .8f * n + Vector3.forward * .004f, d * .015f + s * n + Vector3.forward * .004f); }
            K.Part("spokes", wheel, Vector3.zero, sp, K.Paint); K.Part("hub", wheel, Vector3.zero, K.M.Rod(Vector3.zero, .021f, .022f, .004f, 6), K.Steel); K.Part("spinner", wheel, new Vector3(0, .13f, -.024f), K.M.Lathe(Vector3.zero, 18, 0, 360, new(0, -.026f), new(.01f, -.025f), new(.0135f, -.016f), new(.011f, .004f), new(.007f, .02f)), K.Bakelite); // one handle to follow with the eye
            K.Part("stem", null, new Vector3(0, .24f, -.05f), K.M.Box(Vector3.zero, new Vector3(.02f, .1f, .02f), .003f), K.Copper); m = new MgKit.Meter(K, null, new Vector3(0, .3f, -.1f), .082f, 10, T("mg_psi"), 100); K.Part("lamp strip", null, new Vector3(0, .19f, -.094f), K.M.Box(Vector3.zero, new Vector3(.12f, .022f, .02f), .004f), K.Dark); K.Plate(new Vector3(0, -.182f, -.1f), .4f, .052f, T("mg_valve_title"), T("mg_valve_line")); lamp = new Renderer[5]; for (int i = 0; i < 5; i++) lamp[i] = K.Lamp(null, new Vector3((i - 2) * .022f, .19f, -.1045f), .0055f);
            var arrow = K.M.Arc(Vector3.zero, .158f, .163f, 160, 60, 24).Arc(new Vector3(.0805f, .139f, -.0001f), 0, .011f, -30, 330, 3); K.Part("arrow", null, new Vector3(0, 0, -.11f), arrow, K.Cream, false);
        }
        public override void Show(float dt)
        {
            if (stage != v.Stage) { stage = v.Stage; if (!v.Split) m.Range(v.Centre - v.Width / 2, v.Centre + v.Width / 2); } wheel.localRotation = Quaternion.Euler(0, 0, -v.Angle * Mathf.Rad2Deg); bool blind = v.Split; m.Needle.gameObject.SetActive(!blind); if (!blind) m.Set(v.Pressure, dt, Mathf.Sin(Time.time * 37) * (v.Pressure > .8f ? 1.3f : .3f)); for (int i = 0; i < 5; i++) K.Light(lamp[i], v.Held01 * 5 > i + .5f || v.Done);
            if (tool) tool.localScale = v.Grabbed ? Vector3.zero : Vector3.one; puff -= dt; if (v.Relief > .8f) { if (puff <= 0) { puff = .035f; K.Steam(new Vector3(.05f, .19f, -.05f), new Vector3(.9f, .35f, -.35f), 2, MinigameHub.Ambient); } } else if (v.Pressure > .82f && puff <= 0) { puff = .16f; K.Steam(new Vector3(.05f, .19f, -.05f), new Vector3(.4f, .2f, -.1f), 1, MinigameHub.Ambient); }
        }
        public override string LoopName => "mg_hiss"; public override void LoopMix(out float vol, out float p) { vol = .06f + v.Pressure * v.Pressure * .5f; p = .75f + v.Pressure * .55f; }
    }

    sealed class KeypadView : MgView
    {
        Keypad k; Transform[] key; MgKit.Digits d; string last; const string Dashes = "------"; Renderer lampOk, lampNo;
        protected override Transform Tool() { var t = K.Pivot("tool", null, Vector3.zero); var r = K.Pivot("grip", t, Vector3.zero); K.Part("pencil", r, Vector3.zero, K.M.Lathe(Vector3.zero, 6, 0, 360, new(.0042f, -.15f), new(.0042f, -.018f)), K.Dark); K.Part("band", r, Vector3.zero, K.M.Rod(new Vector3(0, 0, -.015f), .0046f, .012f, .0006f, 14), K.Steel, false); K.Part("eraser", r, Vector3.zero, K.M.Rod(new Vector3(0, 0, -.005f), .0042f, .01f, .0014f, 14), K.Rubber); return t; }
        public override void Build()
        {
            k = (Keypad)L; Work = -.05f; Height = 1.36f; Half = new(.15f, .2f); K.Part("case", null, Vector3.zero, K.M.Box(new Vector3(0, -.02f, -.018f), new Vector3(.23f, .36f, .036f), .008f), K.Paint); K.Part("well", null, Vector3.zero, K.M.Box(new Vector3(0, .105f, -.037f), new Vector3(.17f, .06f, .004f), .001f), K.Bakelite, false); d = new MgKit.Digits(K, null, new Vector3(0, .105f, -.0395f), k.Right.Length, .036f); key = new Transform[12]; var grime = K.Lit(0xB9AE98, 0, .7f);
            for (int i = 0; i < 12; i++)
            {
                char c = Keypad.Layout[i]; bool worn = c <= '9' && k.Worn[c - '0']; key[i] = K.Part("key", null, At(Keypad.KeyPos(i), -.04f), K.M.Box(Vector3.zero, new Vector3(.05f, .046f, .016f), worn ? .0052f : .003f), c > '9' ? K.Dark : K.Ceramic);
                K.Label(key[i], new Vector3(0, 0, -.0086f), c == 'C' ? T("mg_key_clear") : c == 'E' ? T("mg_key_enter") : c.ToString(), c > '9' ? .014f : .027f, .05f, alpha: worn ? .42f : 1, color: c > '9' ? new Color(.62f, .62f, .58f) : null); if (worn) K.Part("grease", key[i], new Vector3(.002f, -.002f, -.0081f), K.M.Arc(Vector3.zero, 0, .0165f, 20, 380, 15).Arc(new Vector3(-.006f, .004f, -.0001f), 0, .012f, 0, 360, 11), grime, false); // years of the same thumb
            }
            lampNo = K.Lamp(null, new Vector3(-.09f, .15f, -.037f), .005f); lampOk = K.Lamp(null, new Vector3(.09f, .15f, -.037f), .005f); K.Label(null, new Vector3(0, .15f, -.0375f), T("mg_keypad_title"), .015f, .16f, "Anton-Regular", color: new Color(.68f, .67f, .62f)); if (k.NoteText == null) return;
            var note = K.Part("tape", null, new Vector3(.185f, .06f, -.004f), K.M.Box(Vector3.zero, new Vector3(.105f, .045f, .0012f), .0003f), K.Cream, false); note.localRotation = Quaternion.Euler(0, 0, -7); for (int i = 0; i < k.NoteText.Length; i++) { var at = new Vector3((i - (k.NoteText.Length - 1) * .5f) * .019f, i % 2 * .002f, -.0011f); if (i != k.Smudge) K.Label(note, at, k.NoteText[i].ToString(), .05f, .03f, "ReenieBeanie", alpha: .88f); else K.Part("smudge", note, at, K.M.Arc(Vector3.zero, 0, .0085f, 0, 360, 11).Arc(new Vector3(.005f, -.005f, -.0001f), 0, .006f, 0, 360, 9), K.Paint, false); }
        }
        public override void Show(float dt)
        {
            for (int i = 0; i < 12; i++) { float p = i == k.Pressed ? Mathf.Clamp01(1 - k.PressAge * 7) : 0; var q = key[i].localPosition; q.z = -.04f + p * .0075f; key[i].localPosition = q; }
string s = k.Lock > 0 ? k.Lock % .9f > .45f ? Dashes : "" : k.Message > 0 ? "Err" : k.Done ? k.Right : k.Entry; if (s != last) { last = s; d.Set(k.Lock > 0 || s == "Err" ? s : s.PadRight(k.Right.Length, '-')); } K.Light(lampOk, k.Done); K.Light(lampNo, k.Lock > 0 || k.Message > 0);
        }
        public override string LoopName => "mg_hum"; public override void LoopMix(out float v, out float p) { v = .05f; p = 2; }
    }

    sealed class SignalView : MgView
    {
        Signal s; Transform[] knob; readonly Color32[] px = new Color32[W * H]; const int W = 128, H = 96; Texture2D tex; float draw, roll; byte[] picture; uint rnd = 77; MgKit.Meter m;
        public override void Build()
        {
            s = (Signal)L; Work = -.2f; Height = 1.16f; Wall = false; Half = new(.25f, .24f); Aim = new Vector3(0, .01f, 0); K.Part("set", null, Vector3.zero, K.M.Box(new Vector3(0, 0, .02f), new Vector3(.5f, .44f, .36f), .014f), K.Bakelite); K.Part("bezel", null, new Vector3(0, .06f, -.166f), K.M.Box(new Vector3(0, .137f, 0), new Vector3(.4f, .022f, .02f), .006f).Box(new Vector3(0, -.137f, 0), new Vector3(.4f, .022f, .02f), .006f).Box(new Vector3(-.19f, 0, 0), new Vector3(.022f, .28f, .02f), .006f).Box(new Vector3(.19f, 0, 0), new Vector3(.022f, .28f, .02f), .006f), K.Dark); // a set from 1996 with its front towards you
            tex = K.Own(new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "tube" }); Picture(); Draw(0); var tube = K.M; const int gx = 8, gy = 6; for (int y = 0; y < gy; y++) for (int x = 0; x < gx; x++) tube.Patch((u, v) => new Vector3((u - .5f) * .37f, (v - .5f) * .262f, -((1 - Sq(u * 2 - 1)) + (1 - Sq(v * 2 - 1))) * .006f), x, y, gx, gy); K.Part("tube", null, new Vector3(0, .06f, -.1618f), tube, K.Glow(Color.white, tex), false); // the glass bulges
            knob = new Transform[s.Knobs]; for (int i = 0; i < s.Knobs; i++) { var p = At(s.KnobPos(i), -.162f); knob[i] = K.Pivot("knob", null, p); var kn = K.M.Lathe(Vector3.zero, 26, 0, 360, new(0, -.03f), new(.02f, -.03f), new(.0225f, -.027f), new(.0245f, 0)); for (int r = 0; r < 12; r++) { float a = r * Mathf.PI / 6; kn.Rod(new Vector3(Mathf.Cos(a) * .0225f, Mathf.Sin(a) * .0225f, -.013f), .0026f, .024f, .0008f, 6); } K.Part("cap", knob[i], Vector3.zero, kn, K.Dark); K.Part("mark", knob[i], new Vector3(0, .012f, -.0306f), K.M.Quad(Vector3.zero, .003f, .014f), K.Cream, false); var ticks = K.M; for (int q = 0; q <= 10; q++) { float a = Mathf.Lerp(230, -50, q / 10f); ticks.Quad(new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * .033f, .006f, .0014f, a); } K.Part("scale", null, p + Vector3.back * .0005f, ticks, K.Cream, false); K.Label(null, p + new Vector3(0, -.0415f, -.0005f), T(i == 0 ? "mg_knob_tracking" : i == 1 ? "mg_knob_hold" : "mg_knob_fine"), .0105f, .1f, color: new Color(.7f, .68f, .62f)); }
            K.Label(null, new Vector3(-.13f, -.1005f, -.1615f), T("mg_signal_title"), .014f, .2f, "Corben-Bold", TextAnchor.MiddleLeft, color: new Color(.7f, .68f, .62f)); K.Label(null, new Vector3(.108f, -.1005f, -.1615f), T("mg_signal_line"), .0105f, .24f, align: TextAnchor.MiddleRight, color: new Color(.7f, .68f, .62f)); K.Part("cart", null, Vector3.zero, K.M.Box(new Vector3(0, -.232f, .02f), new Vector3(.62f, .022f, .44f), .004f), K.Dark);
        }
        static float Sq(float x) => x * x;
        /// <summary>A stage, eight marks on the floor, seven contestants.</summary>
        void Picture()
        {
            picture = new byte[W * H]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W, v = y / (float)H, spot = Mathf.Exp(-(Sq((u - .5f) * 2.1f) + Sq((v - .5f) * 1.7f))), l = .16f + spot * .5f; if (v > .74f && (int)(u * 22 + Mathf.Sin(v * 9) * .3f) % 2 == 0) l *= .72f; if (v < .26f) l = .1f + spot * .34f;
                    for (int i = 0; i < 8; i++) { float cx = .115f + i * .11f, tall = .4f + (i * 37 % 5) * .016f, dx = (u - cx) * 1.33f; if (i == 6) { if (v > .17f && v < .19f && Mathf.Abs(dx) < .03f) l = .85f; continue; } bool head = Sq(dx) + Sq(v - .2f - tall) < .0011f, torso = v > .2f + tall * .45f && v < .165f + tall && Mathf.Abs(dx) < .044f - Mathf.Abs(v - .2f - tall * .75f) * .06f, legs = v > .2f && v <= .2f + tall * .45f && Mathf.Abs(Mathf.Abs(dx) - .017f) < .013f; if (head || torso || legs) l = i % 3 == 0 ? .07f : .045f; }
                    picture[y * W + x] = (byte)(Mathf.Clamp01(l) * 255);
                }
        }
        uint Next() { rnd ^= rnd << 13; rnd ^= rnd >> 17; rnd ^= rnd << 5; return rnd; }
        void Draw(float q)
        {
            float bad = 1 - q; int shift = (int)roll; int tear = (int)(Next() % H);
            for (int y = 0; y < H; y++)
            {
                int row = (y + shift) % H, slide = (int)(Mathf.Sin(y * .21f + roll) * bad * bad * 16) + (Mathf.Abs(y - tear) < 5 * bad ? (int)(bad * 22) : 0); float bar = row < 4 && bad > .12f ? .25f : 1, line = (y & 1) == 0 ? .88f : 1;
                for (int x = 0; x < W; x++) { int sx = x + slide; sx = sx < 0 ? sx + W : sx >= W ? sx - W : sx; float n = Next() % 256; float l = Mathf.Lerp(picture[row * W + sx], n, .06f + bad * .8f) * line * bar; px[y * W + x] = new Color32((byte)(l * .8f), (byte)(l * .92f), (byte)l, 255); }
            }
            tex.SetPixels32(px); tex.Apply(false);
        }
        public override void Show(float dt)
        {
            for (int i = 0; i < knob.Length; i++) knob[i].localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(140, -140, s.Value[i])); if (tool) tool.localScale = s.Active >= 0 ? Vector3.zero : Vector3.one; float q = s.Split ? .25f : s.Quality; float bad = 1 - q; if (!MinigameHub.LessFlicker) roll = Mathf.Repeat(roll + dt * bad * bad * 95, H); else if (bad < .1f) roll = 0; if (q > .7f) roll = Mathf.MoveTowards(roll, roll > H / 2 ? H : 0, dt * 60) % H; draw -= dt; if (draw > 0) return; draw = MinigameHub.LessFlicker ? .2f : .05f; Draw(q);
        }
        public override string LoopName => "mg_hiss"; public override void LoopMix(out float v, out float p) { v = .04f + (1 - s.Quality) * .32f; p = 1.25f; }
    }

    /// <summary>The phone at the end of your arm, held sideways. The place where the bar appears is somewhere in front of you.</summary>
    sealed class PhoneView : MgView
    {
        Signal s; Transform phone; Renderer[] bar; Text line; Vector2 pos; string shown;
        public override void Build()
        {
            s = (Signal)L; Bare = InHand = true; Wall = false; phone = K.Pivot("phone", null, Vector3.zero); K.Part("body", phone, Vector3.zero, K.M.Box(Vector3.zero, new Vector3(.152f, .074f, .0085f), .0032f), K.Dark); K.Part("glass", phone, new Vector3(0, 0, -.0046f), K.M.Quad(Vector3.zero, .146f, .068f), K.Glow(new Color(.012f, .014f, .019f)), false); bar = new Renderer[4]; for (int i = 0; i < 4; i++) { float h = .009f + i * .007f; bar[i] = K.Part("bar", phone, new Vector3((i - 1.5f) * .0155f, -.004f + h / 2, -.005f), K.M.Quad(Vector3.zero, .011f, h), K.SegOff, false).GetComponent<Renderer>(); }
            line = K.Label(phone, new Vector3(0, -.019f, -.0051f), "", .0105f, .130f, "Onest-Regular", color: new Color(.78f, .86f, .92f));
        }
        public override void Show(float dt)
        {
            pos = Vector2.Lerp(pos, s.Ptr, 1 - Mathf.Exp(-dt * 11)); float t = Time.time; phone.localPosition = new Vector3(pos.x * .62f, pos.y * .55f + .01f, .42f) + new Vector3(Mathf.Sin(t * 1.3f), Mathf.Cos(t * 1.7f), 0) * .003f; phone.localRotation = Quaternion.Euler(-pos.y * 40, pos.x * 45, -pos.x * 38); float q = s.Quality; for (int i = 0; i < 4; i++) bar[i].sharedMaterial = q > .12f + i * .2f && (i == 0 || s.Done || q > .5f || Mathf.Repeat(t * 1.5f + i * .2f, 1) > .3f) ? K.SegOn : K.SegOff;
            string want = T(s.Done || q > .72f ? "mg_phone_hold" : "mg_phone_none"); if (want != shown) line.text = shown = want;
        }
    }

    sealed class CrankView : MgView
    {
        Crank c; Transform arm, wheel, pawl, mark; Renderer push, wait; MgKit.Meter dial; Text count; int shown = -1; float ang;
        public override void Build()
        {
            c = (Crank)L; Bare = true; Work = -.2f; Height = 1.16f; Half = new(.22f, .26f); K.Part("gearbox", null, Vector3.zero, K.M.Box(new Vector3(0, 0, -.045f), new Vector3(.3f, .34f, .09f), .012f), K.Paint); K.Part("cover", null, Vector3.zero, K.M.Rod(new Vector3(0, 0, -.095f), .105f, .014f, .004f, 40), K.Dark); var b = K.M; for (int i = 0; i < 6; i++) { float a = (30 + i * 60) * Mathf.Deg2Rad; b.Rod(new Vector3(Mathf.Cos(a) * .09f, Mathf.Sin(a) * .09f, -.104f), .0065f, .006f, .0015f, 6); } K.Part("bolts", null, Vector3.zero, b, K.Steel);
            K.Part("push arc", null, new Vector3(0, 0, -.1035f), K.M.Arc(Vector3.zero, .064f, .078f, 90, 90 - 360 * Crank.Power, 40).Arc(Quaternion.Euler(0, 0, 90 - 360 * Crank.Power) * Vector3.right * .071f + Vector3.back * .0001f, 0, .017f, -360 * Crank.Power, 360 - 360 * Crank.Power, 3), K.Cream, false); // half of the circle is painted: push there, let go outside
            wheel = K.Pivot("ratchet", null, new Vector3(0, .02f, -.092f) + Vector3.right * .118f); var teeth = K.M.Rod(Vector3.zero, .022f, .012f, .001f, 24); for (int i = 0; i < 12; i++) teeth.Box(Quaternion.Euler(0, 0, i * 30) * new Vector3(.0235f, 0, 0), new Vector3(.007f, .007f, .011f), .001f); K.Part("teeth", wheel, Vector3.zero, teeth, K.Steel); pawl = K.Pivot("pawl", null, new Vector3(.118f, .075f, -.093f)); K.Part("finger", pawl, Vector3.zero, K.M.Box(new Vector3(0, -.013f, 0), new Vector3(.008f, .034f, .01f), .002f), K.Steel);
            arm = K.Pivot("arm", null, new Vector3(0, 0, -.112f)); K.Part("bar", arm, Vector3.zero, K.M.Box(new Vector3(0, .062f, 0), new Vector3(.026f, .15f, .012f), .003f).Rod(new Vector3(0, 0, -.004f), .02f, .02f, .004f, 6), K.Steel); K.Part("handle", arm, new Vector3(0, .125f, -.055f), K.M.Lathe(Vector3.zero, 20, 0, 360, new(0, -.05f), new(.013f, -.049f), new(.0165f, -.04f), new(.0175f, 0), new(.015f, .035f), new(.009f, .045f)), K.Rubber);
            if (c.Shaft != null) { dial = new MgKit.Meter(K, null, new Vector3(-.245f, .03f, -.05f), .075f, 14, null, ShutterDial.Full); var window = K.Part("counter", null, new Vector3(-.245f, -.085f, -.05f), K.M.Box(Vector3.zero, new Vector3(.062f, .032f, .012f), .002f), K.Cream); count = K.Label(window, new Vector3(0, 0, -.0066f), "", .022f, .06f, "Anton-Regular"); K.Plate(new Vector3(0, .205f, -.06f), .38f, .05f, T("mg_shutter_title"), T("mg_shutter_line")); }
            else { var scale = K.Part("scale", null, new Vector3(-.19f, 0, -.05f), K.M.Box(Vector3.zero, new Vector3(.034f, .34f, .004f), .001f), K.Cream); var tk = K.M; for (int i = 0; i <= 10; i++) tk.Quad(new Vector3(.009f, -.15f + i * .03f, -.0024f), i % 5 == 0 ? .014f : .008f, .0016f); K.Part("ticks", scale, Vector3.zero, tk, K.Ink, false); mark = K.Part("mark", scale, Vector3.zero, K.M.Box(new Vector3(-.004f, 0, -.006f), new Vector3(.03f, .007f, .006f), .0015f), K.Bakelite); K.Plate(new Vector3(0, .205f, -.06f), .38f, .05f, T(c.Live ? "mg_grille_title" : "mg_crank_title"), T("mg_crank_line")); }
            if (c.Split && mark) mark.gameObject.SetActive(false); push = K.Lamp(null, new Vector3(-.118f, .035f, -.092f), .009f); wait = K.Lamp(null, new Vector3(-.118f, -.035f, -.092f), .009f); K.Label(null, new Vector3(-.118f, .06f, -.0915f), T("mg_crank_push"), .012f, .08f, color: new Color(.75f, .74f, .7f)); K.Label(null, new Vector3(-.118f, -.06f, -.0915f), T("mg_crank_let"), .012f, .08f, color: new Color(.75f, .74f, .7f));
        }
        public override void Show(float dt)
        {
            float a = c.Phase * 360 - (c.Slip > 0 ? Mathf.Sin(c.Slip * 40) * c.Slip * 14 : 0); ang = Mathf.LerpAngle(ang, a, 1 - Mathf.Exp(-dt * 40)); arm.localRotation = Quaternion.Euler(0, 0, -ang) * Quaternion.Euler(c.Strain * -1.5f, 0, c.Heavy ? Mathf.Sin(Time.time * 50) * .5f * c.Strain : 0); wheel.localRotation = Quaternion.Euler(0, 0, c.Height * 3600); float tooth = Mathf.Repeat(c.Height * 120, 1); pawl.localRotation = Quaternion.Euler(0, 0, c.Slip > .3f ? 35 : tooth * 11);
            if (mark) mark.localPosition = new Vector3(0, -.15f + c.Height * .3f, 0); if (dial != null && !c.Split) { dial.Set(c.Height, dt, c.RunsBack ? Mathf.Sin(Time.time * 40) * .6f : 0); int n = Mathf.FloorToInt(c.Shaft.Dial.Turns + .01f); if (n != shown) count.text = (shown = n).ToString(); }
            K.Light(push, c.PushNow && c.Slip <= .35f && !c.RunsBack); K.Light(wait, !c.PushNow && !c.RunsBack);
        }
    }
    /// <summary>The hoist of the big door: an endless chain over a wheel. One strand comes down hand over hand, the other goes up. A link in six is painted, so one sees how far a pull goes.</summary>
    sealed class ChainView : MgView
    {
        Crank c; Transform pull, slack, wheel; float run, last; const float Pitch = .034f; const int Links = 44, Painted = 6;
        Transform Strand(float x)
        {
            var t = K.Pivot("strand", null, new Vector3(x, 0, -.09f)); var flat = K.M; var edge = K.M; var paint = K.M;
            for (int i = 0; i < Links; i++) { var at = new Vector3(0, .44f - i * Pitch, 0); var m = i % Painted == 0 ? paint : i % 2 == 0 ? flat : edge; for (int s = -1; s <= 1; s += 2) m.Box(at + (i % 2 == 0 ? Vector3.right : Vector3.forward) * s * .009f, new Vector3(.0055f, .042f, .0055f), .0022f); for (int s = -1; s <= 1; s += 2) m.Box(at + Vector3.up * s * .019f, i % 2 == 0 ? new Vector3(.02f, .0055f, .0055f) : new Vector3(.0055f, .0055f, .02f), .0022f); }
            K.Part("links", t, Vector3.zero, flat, K.Steel); K.Part("links across", t, Vector3.zero, edge, K.Steel); K.Part("painted links", t, Vector3.zero, paint, K.Cream); return t;
        }
        public override void Build()
        {
            c = (Crank)L; Bare = true; Work = -.12f; Height = 1.5f; Half = new(.2f, .34f); K.Part("housing", null, new Vector3(0, .54f, -.08f), K.M.Box(Vector3.zero, new Vector3(.24f, .26f, .15f), .012f), K.Paint); wheel = K.Pivot("wheel", null, new Vector3(0, .55f, -.164f)); var w = K.M.Ring(Vector3.zero, .062f, .007f, 36, 8); for (int i = 0; i < 6; i++) w.Box(Quaternion.Euler(0, 0, i * 60) * new Vector3(.032f, 0, 0), new Vector3(.012f, .012f, .012f), .002f); K.Part("rim", wheel, Vector3.zero, w, K.Steel);
            pull = Strand(-.062f); slack = Strand(.062f); K.Plate(new Vector3(0, .635f, -.157f), .22f, .05f, T("mg_chain_title"), T("mg_chain_line")); last = c.Phase;
        }
        public override void Show(float dt)
        {
            float d = c.Phase - last; if (d < -.5f) d += 1; last = c.Phase; if (c.PushNow || c.Slip > 0) run += d * .62f; // only the pull moves the chain, the hands go up alone
            float r = Mathf.Repeat(run, Pitch * Painted); pull.localPosition = new Vector3(-.062f, Pitch * Painted - r + Mathf.Sin(c.Slip * 40) * c.Slip * .01f, -.09f); slack.localPosition = new Vector3(.062f, r, -.09f); wheel.localRotation = Quaternion.Euler(0, 0, run / .062f * Mathf.Rad2Deg); float sway = Mathf.Sin(Time.time * 2.1f) * .6f + c.Strain * .8f; pull.localRotation = Quaternion.Euler(0, 0, sway); slack.localRotation = Quaternion.Euler(0, 0, -sway * .7f);
        }
    }

    sealed class ProjectorView : MgView
    {
        Projector p; Cable film; Transform[] roll; Transform gate, sw, reelA, reelB; Renderer[] hint; Renderer motor; Material beam; float spin; readonly Vector3[] way = new Vector3[40];
        protected override Transform Tool() { var t = K.Pivot("tool", null, Vector3.zero); var r = K.Pivot("grip", t, Vector3.zero); var m = K.M; for (int s = -1; s <= 1; s += 2) m.Poly(new Vector3(s * .02f, 0, -.05f), new Vector3(s * .0006f, .002f, 0), new Vector3(s * .009f, .0035f, -.11f), new Vector3(s * .009f, -.0035f, -.11f), new Vector3(s * .0006f, -.002f, 0)).Poly(new Vector3(0, 0, -.05f), new Vector3(s * .0014f, .002f, 0), new Vector3(s * .0105f, .0035f, -.11f), new Vector3(s * .0105f, -.0035f, -.11f), new Vector3(s * .0014f, -.002f, 0)); K.Part("tweezers", r, Vector3.zero, m.Box(new Vector3(0, 0, -.115f), new Vector3(.022f, .008f, .012f), .002f), K.Steel); return t; }
        public override void Build()
        {
            p = (Projector)L; Work = -.075f; Height = 1.2f; Wall = false; Half = new(.27f, .3f); K.Part("side", null, Vector3.zero, K.M.Box(new Vector3(0, 0, .05f), new Vector3(.54f, .56f, .13f), .012f), K.Paint); K.Part("lamp house", null, Vector3.zero, K.M.Box(new Vector3(.14f, .33f, .06f), new Vector3(.2f, .1f, .12f), .012f), K.Dark); K.Part("snout", null, new Vector3(.3f, .0f, .05f), K.M.Rod(Vector3.zero, .035f, .09f, .006f, 26), K.Steel).localRotation = Quaternion.Euler(0, 90, 0); beam = K.LampOff; motor = K.Part("lens glow", null, new Vector3(.346f, 0, .05f), K.M.Rod(Vector3.zero, .026f, .004f, .001f, 24), beam, false).GetComponent<Renderer>(); motor.transform.localRotation = Quaternion.Euler(0, 90, 0);
            K.Plate(new Vector3(0, .252f, -.018f), .46f, .046f, T("mg_projector_title"), T(p.Level >= 2 ? "mg_projector_line2" : "mg_projector_line1")); roll = new Transform[p.N]; hint = new Renderer[p.N]; var pathMesh = K.M; for (int i = 0; i + 1 < p.N; i++) { Vector2 a = p.Goal(i), b = p.Goal(i + 1); var d = b - a; if (!p.Split) for (int q = 1; q < 8; q++) if (q % 2 == 1) pathMesh.Quad(At(a + d * (q / 8f), -.0155f), d.magnitude / 11f, .0022f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); } K.Part("engraved path", null, Vector3.zero, pathMesh, K.Cream, false);
            for (int i = 0; i < p.N; i++)
            {
                bool reel = i == 0 || i == p.N - 1; float r = p.Radius[i]; roll[i] = K.Pivot(reel ? "reel" : "roller", null, At(p.Node[i], -.05f)); if (reel) { var m = K.M.Rod(Vector3.zero, r * .8f, .026f, .001f, 30); K.Part("film pack", roll[i], Vector3.zero, m, K.Rubber); var fl = K.M; for (int s = 0; s < 3; s++) fl.Arc(new Vector3(0, 0, -.0155f), r * .3f, r * 1.12f, s * 120, s * 120 + 78, 14); K.Part("flange", roll[i], Vector3.zero, fl.Rod(Vector3.zero, r * .28f, .036f, .002f, 18), K.Steel); if (i == 0) reelA = roll[i]; else reelB = roll[i]; }
                else { var m = K.M.Lathe(Vector3.zero, 24, 0, 360, new(0, -.02f), new(r * .8f, -.02f), new(r * 1.18f, -.017f), new(r * 1.18f, -.013f), new(r, -.011f), new(r, .011f), new(r * 1.18f, .013f), new(r * 1.18f, .02f)); for (int s = 0; s < 10; s++) m.Box(Quaternion.Euler(0, 0, s * 36) * new Vector3(r, 0, -.0095f), new Vector3(.003f, .002f, .002f), .0004f); K.Part("roller", roll[i], Vector3.zero, m, K.Steel); }
                if (i == 0) continue; hint[i] = K.Lamp(null, At(p.Node[i] + Vector2.up * (p.Over[i] ? 1 : -1) * (r + .03f), -.0165f), .0042f); if (p.Split) hint[i].enabled = false; K.Label(null, At(p.Node[i], -.0712f), i.ToString(), .016f, .03f); if (p.LoopHere[i]) K.Label(null, At(p.Node[i], -.0165f) + Vector3.right * (r + .031f), T("mg_projector_loop"), .0105f, .05f, color: new Color(.7f, .69f, .64f));
            }
            K.Part("shaft", null, Vector3.zero, Shafts(), K.Dark); gate = K.Pivot("gate", null, At(p.GatePos, -.03f)); K.Part("lever", gate, Vector3.zero, K.M.Box(new Vector3(0, .02f, -.004f), new Vector3(.012f, .06f, .01f), .002f), K.Steel); K.Part("ball", gate, new Vector3(0, .054f, -.008f), K.M.Lathe(Vector3.zero, 18, 0, 360, new(0, -.012f), new(.0085f, -.0085f), new(.012f, 0), new(.0085f, .0085f), new(0, .012f)), K.Bakelite); K.Label(null, At(p.GatePos, -.0165f) + Vector3.down * .034f, T("mg_projector_gate"), .012f, .08f, color: new Color(.72f, .71f, .66f));
            K.Part("switch plate", null, Vector3.zero, K.M.Box(At(p.MotorPos, -.02f), new Vector3(.04f, .055f, .008f), .002f), K.Bakelite); sw = K.Pivot("motor switch", null, At(p.MotorPos, -.026f)); K.Part("toggle", sw, Vector3.zero, K.M.Lathe(Vector3.zero, 14, 0, 360, new(0, -.03f), new(.006f, -.028f), new(.0045f, 0)), K.Steel); K.Label(null, At(p.MotorPos, -.0165f) + Vector3.down * .04f, T("mg_projector_motor"), .012f, .08f, color: new Color(.72f, .71f, .66f));
            film = new Cable(way.Length, 6, .0024f, 30); K.Own(film.Mesh); K.Part("film", null, Vector3.zero, film.Mesh, K.Lit(0x2A211E, 0, .85f)); K.Part("stand", null, Vector3.zero, K.M.Box(new Vector3(0, -.295f, .05f), new Vector3(.64f, .03f, .3f), .006f), K.Dark);
        }
        MeshMaker Shafts() { var m = K.M; for (int i = 0; i < p.N; i++) m.Rod(At(p.Node[i], -.025f), .006f, .05f, .001f, 10); return m; }
        public override void Show(float dt)
        {
            int n = p.Threaded, k = 0; float z = -.056f; int legs = Mathf.Max(1, p.AllThreaded ? n - 1 : n), per = way.Length / legs; // the strip runs straight between rollers and hugs each of them
            for (int l = 0; l < legs; l++) { Vector2 a = p.Wrap(l), b = l + 1 < n ? p.Wrap(l + 1) : p.Tip; int m = l == legs - 1 ? way.Length - k : per; float slack = l + 1 < n && p.LoopHere[l + 1] ? .026f : l + 1 < n ? 0 : .018f; for (int i = 0; i < m; i++) { float t = m > 1 ? i / (float)(l == legs - 1 ? m - 1 : m) : 0; way[k++] = At(Vector2.Lerp(a, b, t) + Vector2.down * Mathf.Sin(t * Mathf.PI) * (slack + (p.Running ? Mathf.Sin(Time.time * 60 + l) * .0012f : 0)), z); } }
            System.Array.Copy(way, film.P, way.Length); film.Upload(); if (p.Running) spin += dt * 420; else if (p.Grabbed) spin += dt * 40; var rot = Quaternion.Euler(0, 0, -spin); for (int i = 0; i < roll.Length; i++) if (i < n) roll[i].localRotation = i == 0 || i == p.N - 1 ? Quaternion.Euler(0, 0, -spin * .4f) : rot; for (int i = 1; i < hint.Length; i++) K.Light(hint[i], i == n);
            gate.localRotation = Quaternion.RotateTowards(gate.localRotation, Quaternion.Euler(0, 0, p.GateShut ? -78 : 0), dt * 700); sw.localRotation = Quaternion.Euler(p.Running ? 28 : -28, 0, 0); K.Light(motor, p.Running);
        }
        public override string LoopName => "mg_reel"; public override void LoopMix(out float v, out float pi) { v = p.Running ? .8f : 0; pi = 1; }
    }

    /// <summary>The food court's Hug Burger. Twelve bites, on the beat.</summary>
    sealed class BurgerView : MgView
    {
        const float R = .078f; const int Round = 84; Rhythm r; Transform burger; int eaten = -1; float near; Mesh bun, crumb, salad, patty, onion, heel, seeds; Vector2[] seedAt; readonly Vector2[] edge = new Vector2[Round]; readonly bool[] cut = new bool[Round];
        // distance from the axis, side towards the player, far side
        static readonly Vector3[] Bun = { new(0, -.066f, -.022f), new(R * .3f, -.0645f, -.022f), new(R * .55f, -.0605f, -.022f), new(R * .76f, -.053f, -.022f), new(R * .9f, -.044f, -.022f), new(R * .98f, -.034f, -.0225f), new(R, -.028f, -.0255f) }, Patty = { new(0, -.014f, .004f), new(R * .92f, -.014f, .004f), new(R * 1.01f, -.009f, .0005f), new(R * 1.03f, -.005f, -.003f) },
            Onion = { new(0, .0042f, .0088f), new(R * .9f, .0042f, .0088f) }, Heel = { new(0, .009f, .029f), new(R * .93f, .009f, .028f), new(R * .99f, .013f, .022f), new(R, .016f, .018f) }, Salad = { new(0, -.0205f, -.0165f), new(R, -.0205f, -.0165f), new(R * 1.12f, -.0135f, -.0105f) };
        public override void Build()
        {
            r = (Rhythm)L; Bare = InHand = true; Wall = false; burger = K.Pivot("burger", null, Vector3.zero); var crust = K.Lit(0x9A6E42, 0, .36f);
            Mesh Layer(string name, Material m, bool shadow = true) { var mesh = K.Own(new Mesh { name = name }); K.Part(name, burger, Vector3.zero, mesh, m, shadow); return mesh; }
            bun = Layer("bun", crust); heel = Layer("heel", crust); crumb = Layer("crumb", K.Lit(0xD9C6A0, 0, .08f)); salad = Layer("salad", K.Lit(0x5C7A45, 0, .35f)); patty = Layer("patty", K.Lit(0x3A2318, 0, .32f)); onion = Layer("onion", K.Lit(0xD8CBD4, 0, .5f), false); seeds = Layer("seeds", K.Lit(0xE7DCC2, 0, .3f), false);
            seedAt = new Vector2[34]; for (int i = 0; i < seedAt.Length; i++) { float a = i * 2.39996f, d = R * .84f * Mathf.Sqrt((i + .6f) / seedAt.Length); seedAt[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d; } // sunflower spacing, never a grid
            var paper = K.M; for (int i = 0; i < 9; i++) { float a = i * 40 * Mathf.Deg2Rad, b = (i + 1) * 40 * Mathf.Deg2Rad; Vector3 E(float x, int j) => new(Mathf.Cos(x) * (R * 1.42f + j % 2 * .016f), Mathf.Sin(x) * (R * 1.42f + j % 2 * .016f), .012f - j % 3 * .008f); paper.Poly(new Vector3(0, 0, .2f), new Vector3(0, 0, .031f), E(a, i), E(b, (i + 1) % 9)); } K.Part("wax paper", burger, Vector3.zero, paper, K.Cream); Cut(0);
        }
        /// <summary>Where the mouth has been: wide bites side by side, each edge made of single teeth.</summary>
        static float Front(float x, int bites, float torn)
        {
            float f = -.4f; for (int b = 0; b < bites; b++) { float mid = (b % 3 == 0 ? 0 : b % 3 == 1 ? -.036f : .036f) + (b % 2 - .5f) * .006f, depth = -R + .024f + (b / 3) * .037f, u = (x - mid) / .031f; if (Mathf.Abs(u) < 1) f = Mathf.Max(f, depth + .02f * Mathf.Sqrt(1 - u * u) - .02f); }
            return f + Mathf.Abs(Mathf.Sin(x * 285 + bites)) * -.0026f + torn * (1 + .4f * Mathf.Sin(x * 190 + torn * 900));
        }
        void Outline(float radius, int bites, float torn, float frill)
        {
            var c = Centre(bites); for (int i = 0; i < Round; i++)
            {
                float a = i * Mathf.PI * 2 / Round; var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float rim = radius + frill * (i % 3 - 1), b = Vector2.Dot(c, dir), far = -b + Mathf.Sqrt(Mathf.Max(0, b * b - c.sqrMagnitude + rim * rim)); cut[i] = false;
                for (int k = 1; k <= 48 && !cut[i]; k++) { var p = c + dir * (far * k / 48); if (p.y > Front(p.x, bites, torn)) continue; float lo = far * (k - 1) / 48, hi = far * k / 48; for (int h = 0; h < 7; h++) { float m = (lo + hi) * .5f; p = c + dir * m; if (p.y > Front(p.x, bites, torn)) lo = m; else hi = m; } far = lo; cut[i] = true; }
                edge[i] = c + dir * far;
            }
        }
        static Vector2 Centre(int bites) => new(0, Mathf.Min(R * .82f, bites == 0 ? 0 : R * .28f + bites / 3 * .017f));
        void Cut(int bites)
        {
            eaten = bites; if (bites >= r.Goal) { burger.gameObject.SetActive(false); return; } var c = Centre(bites); var inside = K.M;
            MeshMaker Slab(Vector3[] p, float torn, float frill, MeshMaker inner) { Outline(p[p.Length - 1].x, bites, torn, frill); return K.M.Bitten(c, edge, cut, p, inner); }
            Slab(Bun, 0, 0, inside).Bake(bun); Slab(Heel, .0015f, 0, inside).Bake(heel); inside.Bake(crumb); Slab(Salad, -.003f, .0035f, null).Bake(salad); Slab(Patty, -.0015f, .0006f, null).Bake(patty); Slab(Onion, .001f, 0, null).Bake(onion);
            var s = K.M; foreach (var p in seedAt) if (p.y > Front(p.x, bites, 0) + .004f) { float d = p.magnitude, z = 0; for (int i = 1; i < Bun.Length; i++) if (d <= Bun[i].x) { z = Mathf.Lerp(Bun[i - 1].y, Bun[i].y, (d - Bun[i - 1].x) / (Bun[i].x - Bun[i - 1].x)); break; } s.Seed(new Vector3(p.x, p.y, z - .0003f), new Vector2(p.x, p.y) + new Vector2(.01f, -.006f)); } s.Bake(seeds);
        }
        public override void Show(float dt)
        {
            if (eaten != Mathf.Min(r.Good, r.Goal)) { Cut(Mathf.Min(r.Good, r.Goal)); Jolt(.4f); }
            near = Mathf.Lerp(near, r.Holding ? 1 : r.Ideal * .35f, 1 - Mathf.Exp(-dt * 12)); float t = Time.time; burger.localPosition = new Vector3(Mathf.Sin(t * 1.1f) * .003f, -.135f + near * .06f, .42f - near * .15f); burger.localRotation = Quaternion.Euler(62 - near * 34, 0, 0); // the bitten side faces the mouth
        }
    }

    /// <summary>No hardware: only the player's own breath in cold air.</summary>
    sealed class BreathView : MgView
    {
        Rhythm r; float puff; public override void Build() { r = (Rhythm)L; Bare = InHand = true; Wall = false; }
        public override void Show(float dt) { puff -= dt; if (r.CountIn || r.Holding || r.Phase < Rhythm.Half || r.Phase > .9f || puff > 0) return; puff = .09f; K.Steam(new Vector3(0, -.12f, .22f), new Vector3(0, -.05f, .35f), 1, MinigameHub.Ambient * .6f); }
    }
}
