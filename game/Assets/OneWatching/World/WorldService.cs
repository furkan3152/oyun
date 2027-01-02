using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
namespace OneWatching.World
{
    /// <summary>G.World: the mall. Builds itself from layout.json and the art when the game starts and keeps running through scene loads.</summary>
    [ServiceProvider(-200), DefaultExecutionOrder(500), DisallowMultipleComponent]
    public sealed partial class WorldService : MonoBehaviour, IWorld
    {
        MallScene mall; LightRig rig; LightPool pool; Atmosphere air; Cctv cctv; Culler culler; HazardSystem hazards; Nav nav; BedroomSet bedroom; readonly Dictionary<string, Lamp> lamps = new(); readonly List<string> spawned = new(); readonly List<Lamp> lampList = new(); int serial; bool ready;
        LightPresets.Kind[] kinds; LightPresets.ZoneLook[] looks; float[] skyDelay, skyTime, skyDur; Color[] skyFrom, groundFrom, skyNow, groundNow; readonly Vector4[] sky = new Vector4[LightRig.MaxZones], ground = new Vector4[LightRig.MaxZones]; bool ambientMoves = true; LightPreset? after; Bounds bounds; float shadowCheck; GameObject lampRoot; /** rooms whose lamps wait for somebody; rooms without any current */ RoomMask waiting, dead;
        public Transform Root => mall?.Root; public LightPreset Preset { get; private set; } public Era Era { get; private set; } public IHazards Hazards => hazards; public string Set { get; private set; } public MallScene Mall => mall; /** other modules may wait for this; TryPath works before it */ public bool PathsReady => nav != null && nav.Ready;

        void Awake()
        {
            G.World = this; G.Layout ??= Layout.Load(); foreach (int other in new[] { 0, 1, 4, Lay.Player, Lay.Enemy, Lay.Interactable, Lay.Prop, Lay.Trigger, Lay.CameraHolder, Lay.FirstPerson, Lay.World, Lay.Sight }) Physics.IgnoreLayerCollision(Lay.Sight, other, true);
            mall = WorldBuilder.Build(G.Layout, transform); int n = mall.Rooms.Count + 2; rig = new LightRig(n); kinds = new LightPresets.Kind[n]; looks = new LightPresets.ZoneLook[n]; skyDelay = new float[n]; skyTime = new float[n]; skyDur = new float[n]; skyFrom = new Color[n]; groundFrom = new Color[n]; skyNow = new Color[n]; groundNow = new Color[n];
            for (int i = 0; i < n; i++) { kinds[i] = i == mall.BedZone ? LightPresets.Kind.Set : i == mall.StreetZone ? LightPresets.Kind.Street : LightPresets.KindOf(mall.Rooms[i].Id, mall.Rooms[i].Style); if (i >= mall.Rooms.Count) continue; if (i == 0) bounds = mall.Rooms[i].Bounds; else bounds.Encapsulate(mall.Rooms[i].Bounds); }
            rig.Changed += (z, l, v) => { if (z < mall.Rooms.Count) Ev.PowerChanged?.Invoke(mall.Rooms[z].Id, l, v); ambientMoves = true; }; rig.Row += OnRow; rig.WaveDone += OnWaveDone;
            lampRoot = new GameObject("Lights"); lampRoot.transform.SetParent(transform, false); pool = new LightPool(lampRoot.transform); air = new Atmosphere(transform, mall); culler = new Culler(mall); cctv = new Cctv(transform, mall, culler.Push, culler.Pop); ScreenKit.Standard(mall, cctv, mall.Static); hazards = new HazardSystem(mall, transform); bedroom = new BedroomSet(mall, transform); bedroom.Collect(lamps); Named(); BuildLamps(); RefreshLamps(); foreach (var r in mall.Layout.Rooms.Values) { int z = mall.Rooms.Index(r.Id); if (board.Covers(r.Id)) waiting |= RoomMask.Bit(z); if (mall.Layout.Circuits.Count > 0 && r.Circuit != null && (r.Circuit == "none" || mall.Layout.Circuits.TryGetValue(r.Circuit, out var c) && c.FedBy == "dead")) dead |= RoomMask.Bit(z); }
            foreach (var d in mall.Doors.Values) d.Report = OnDoor; nav = new Nav(mall); nav.Build(); hideThings = new HideThings(mall); dust = new PlinthDust(mall); BuildNight(); Merge(); Snap(LightPreset.Open); culler.Refresh();
            Ev.RunStarted += ResetState; Ev.PanelChanged += OnPanel; Ev.SwitchChanged += OnSection; SceneManager.sceneLoaded += OnScene; if (G.Settings != null) G.Settings.Changed += OnSetting; OnSetting(null); ready = true;
        }
        void OnDestroy()
        {
            Ev.RunStarted -= ResetState; Ev.PanelChanged -= OnPanel; Ev.SwitchChanged -= OnSection; SceneManager.sceneLoaded -= OnScene; if (G.Settings != null) G.Settings.Changed -= OnSetting; if (ReferenceEquals(G.World, this)) G.World = null; if (!ready) return; EndLamps(); EndNight(); nav.Dispose(); cctv.Dispose(); air.Dispose(); foreach (var l in lampList) l.Destroy(); foreach (var s in mall.Screens.Values) s.Dispose(); mall.Merged?.Dispose(); mall.Bank.Dispose();
        }
        void OnScene(Scene s, LoadSceneMode m) { air?.Claim(); }
        void OnSetting(string key) { var s = G.Settings; rig.Reduced = s != null && s.On(Cfg.ReduceFlicker); pool.Max = Mathf.RoundToInt(s?.Get(Cfg.DynamicLights, 4) ?? 4); shadowCheck = 0; }
        void OnDoor(WorldDoor d, string what) { Ev.DoorMoved?.Invoke(d.Id, what, d.Position); }

        // ------------------------------------------------------------------ frame
        void Update()
        {
            if (!ready) return; float dt = Time.deltaTime; rig.Tick(dt); foreach (var d in mall.Doors.Values) d.Tick(dt); hazards.Tick(dt); TickNight(dt); TickLamps(dt); for (int i = 0; i < lampList.Count; i++) { var l = lampList[i]; l.Away = l.Zone >= 0 && !mall.Awake.Has(l.Zone); l.Tick(dt); } foreach (var s in mall.Screens.Values) s.Tick(dt); Panes(dt); bedroom.Tick(lamps.TryGetValue("bedroom_door_line", out var line) ? line : null);
        }
        void LateUpdate()
        {
            if (!ready) return; float dt = Time.deltaTime; var cam = G.Player?.Cam; if (!cam || !cam.isActiveAndEnabled) cam = Camera.main; var eye = cam ? cam.transform.position : Vector3.zero; bool set = eye.x > 150; var focus = G.Player?.Transform && !set ? G.Player.Transform.position + Vector3.up * 1.4f : eye; int at = mall.Zone(focus); culler.Look(cam, dt, at); int zone = set ? mall.BedZone : mall.Rooms.Index(mall.Layout.RoomAt(eye)); if (zone < 0 && eye.z < -23.5f) zone = mall.StreetZone;
            Ambient(dt); Upload(); int z = Mathf.Max(0, zone); var look = new LightPresets.ZoneLook { Sky = (Color)sky[z], Ground = (Color)ground[z] }; air.Taken = pool.Burning; air.Tick(dt, zone, rig, look, zone >= 0 && kinds[zone] is LightPresets.Kind.Service or LightPresets.Kind.Exit, set);
            // The pool serves people, so it follows Danny, not a camera that hangs somewhere else.
            pool.Tick(dt, focus, mall.Field, rig, set ? RoomMask.None : mall.Rooms.Neighbours(at) & mall.Rooms.All); Shadows(eye, dt); cctv.Tick(cam, dt);
        }
        void Upload()
        {
            var p = G.Player; bool beam = p != null && p.Flashlight && p.Transform; Shader.SetGlobalVector(Sh.Params, new Vector4(LightRig.RowSoftness, Time.time % 3600f, 1f / (Sh.PoolRange * Sh.PoolRange), rig.Reduced ? 1 : 0));
            if (beam) { var d = p.LookDir; Shader.SetGlobalVector(Sh.FlashPos, new Vector4(p.EyePos.x, p.EyePos.y, p.EyePos.z, p.OnReserve ? .12f : 1)); Shader.SetGlobalVector(Sh.FlashDir, new Vector4(d.x, d.y, d.z, .914f)); } else Shader.SetGlobalVector(Sh.FlashPos, Vector4.zero);
            if (!rig.Dirty) return; Shader.SetGlobalVectorArray(Sh.Zone, rig.Power); Shader.SetGlobalVectorArray(Sh.Tint, rig.Tints); Shader.SetGlobalVectorArray(Sh.Wave, rig.Wave); rig.ClearDirty(); ambientMoves = true;
        }
        // Light from everywhere, for what has no lightmap. Follows the power of the zone, so a dead room is dead for people too.
        void Ambient(float dt)
        {
            bool moved = air.Heaven.Moved; if (!ambientMoves && !moved && dt > 0) return; bool still = true;
            for (int i = 0; i < looks.Length; i++)
            {
                if (skyDelay[i] > 0) { skyDelay[i] -= dt; still = false; } else if (skyTime[i] < skyDur[i]) { skyTime[i] += dt; still = false; } float k = skyDur[i] <= 0 ? skyDelay[i] > 0 ? 0 : 1 : Mathf.SmoothStep(0, 1, skyTime[i] / skyDur[i]); skyNow[i] = Color.Lerp(skyFrom[i], looks[i].Sky, k); groundNow[i] = Color.Lerp(groundFrom[i], looks[i].Ground, k);
                float want = looks[i].Main, have = i < mall.Rooms.Count ? rig.MainAt(i, mall.Rooms[i].Center) : rig.Get(i, LightLayer.Main), ratio = want > .02f ? Mathf.Clamp(have / want, .12f, 2) : 1, extra = Mathf.Max(0, have - Mathf.Max(want, .02f)) * (want > .02f ? 0 : .2f); if (skyDelay[i] > 0 || skyTime[i] < skyDur[i]) ratio = Mathf.Lerp(1, ratio, k); var tint = rig.Tint(i);
                sky[i] = skyNow[i] * ratio + tint * extra; ground[i] = groundNow[i] * ratio + tint * (extra * .5f); if (air.Heaven.Outdoors(i)) { /* out of doors the sky is the lamp */ sky[i] = Vector4.Max(sky[i], air.Heaven.Light); ground[i] = Vector4.Max(ground[i], air.Heaven.Back); }
            }
            Shader.SetGlobalVectorArray(Sh.Sky, sky); Shader.SetGlobalVectorArray(Sh.Ground, ground); ambientMoves = !still;
        }
        // At most two spots cast shadows, the ones closest to the eye.
        void Shadows(Vector3 eye, float dt)
        {
            if ((shadowCheck -= dt) > 0) return; shadowCheck = .3f; bool on = (G.Settings?.Get(Cfg.Shadows, 1) ?? 1) > .5f; Lamp a = null, b = null; float da = 400, db = 400;
            if (on) foreach (var l in lampList) { if (l.Angle <= 0 || l.Now < .01f || !l.Light) continue; float d = (l.Position - eye).sqrMagnitude; if (d < da) { b = a; db = da; a = l; da = d; } else if (d < db) { b = l; db = d; } }
            foreach (var l in lampList) if (l.Light) { var want = l == a || l == b ? LightShadows.Soft : LightShadows.None; if (l.Light.shadows != want) l.Light.shadows = want; }
        }

        // ------------------------------------------------------------------ light
        public void SetPreset(LightPreset preset, float fade = 1f)
        {
            CommitRows(); var from = Preset; Preset = preset; after = null; bool staged = LightPresets.Staged(from, preset, fade); var centre = G.Player?.Transform ? G.Player.Transform.position : Vector3.zero; float far = 1; if (staged) for (int i = 0; i < mall.Rooms.Count; i++) far = Mathf.Max(far, (mall.Rooms[i].Center - centre).magnitude);
            for (int i = 0; i < looks.Length; i++)
            {
                var look = LightPresets.Look(preset, kinds[i]); if (waiting.Has(i)) look = LightPresets.Waiting(preset, look); if (dead.Has(i)) look.Main = 0; bool darker = look.Main < rig.Target(i, LightLayer.Main); float delay = staged && i < mall.Rooms.Count ? LightPresets.Delay((mall.Rooms[i].Center - centre).magnitude, far, fade, darker) : 0, dur = staged ? Mathf.Min(.35f, fade) : fade;
                skyFrom[i] = skyNow[i]; groundFrom[i] = groundNow[i]; looks[i] = look; skyDelay[i] = delay; skyTime[i] = 0; skyDur[i] = Mathf.Max(0, staged ? .5f : fade); rig.Set(i, LightLayer.Main, look.Main, dur, look.Tint, delay); rig.Set(i, LightLayer.Emergency, look.Emer, staged ? fade * .5f : fade, null, darker ? delay * .5f : delay);
            }
            foreach (var r in handRooms) Hand(mall.Rooms.Index(r), r, fade); Signs(preset); ambientMoves = true; air.Go(preset, fade); bedroom.Light(preset); if (from != preset && fade > .3f) { if (preset == LightPreset.Generator) G.Audio?.Sfx("power_up"); else if (preset == LightPreset.Blackout) G.Audio?.Sfx("power_down"); } Ev.PresetChanged?.Invoke(preset);
        }
        void Snap(LightPreset p) { SetPreset(p, 0); rig.Tick(0); Ambient(0); Upload(); }
        void Each(string zone, System.Action<int> f) { if (zone == "*") { for (int i = 0; i < mall.Rooms.Count; i++) f(i); return; } if (zone == "bedroom") { f(mall.BedZone); return; } bool any = false; foreach (var r in mall.Layout.Group(zone)) { int z = mall.Rooms.Index(r); if (z >= 0) { any = true; f(z); } } if (!any) Sh.Once($"no zone '{zone}'"); }
        // What the story sets by hand counts more than what a button or a movement had lit there.
        public void SetPower(string zone, LightLayer layer, float value, float fade = 0f, Color? tint = null) => Each(zone, i => { if (layer == LightLayer.Main && i < mall.Rooms.Count) { string r = mall.Rooms[i].Id; board.Quiet(r); handRooms.Remove(r); rig.Lamp(i, 0, fade); } rig.Set(i, layer, value, fade, tint); });
        public float Hush { get => rig.Hush; set => rig.Hush = Mathf.Clamp01(value); }
        public float GetPower(string zone, LightLayer layer)
        {
            if (zone == "*") { float s = 0; for (int i = 0; i < mall.Rooms.Count; i++) s += rig.Get(i, layer); return s / mall.Rooms.Count; } int z = zone == "bedroom" ? mall.BedZone : Zone(zone); return z < 0 ? 0 : layer == LightLayer.Main && z < mall.Rooms.Count ? rig.MainAt(z, mall.Rooms[z].Center) : rig.Get(z, layer);
        }
        /// <summary>The room behind a name; of a group the first one.</summary>
        int Zone(string name) { int z = mall.Rooms.Index(name); if (z >= 0 || name == null) return z; foreach (var r in mall.Layout.Group(name)) if ((z = mall.Rooms.Index(r)) >= 0) return z; return -1; }
        public float PowerAt(Vector3 p) { int z = mall.Zone(p); return z < 0 ? 0 : z < mall.Rooms.Count ? rig.MainAt(z, p) : rig.Get(z, LightLayer.Main); }
        public void Flicker(string zone, float seconds, float strength = 1f, float endValue = -1f)
        {
            Each(zone, i => rig.Flicker(i, seconds, strength, endValue)); if (seconds <= 0 || G.Audio == null) return; int z = zone == "*" ? mall.Zone(G.Player?.EyePos ?? Vector3.zero) : Zone(zone); if (z < 0 || z >= mall.Rooms.Count) return; G.Audio.Sfx("lamp_flicker", LampNear(mall.Rooms[z].Id), .4f + .5f * strength);
        }
        public void ShutRows(Vector3 toward, float seconds, float value = 0f, LightPreset? then = null) { CommitRows(); after = then; rig.StartWave(toward, bounds, seconds, value); }
        void OnRow(float distance, float left)
        {
            // Each row falls where he can hear the direction: along the corridor he faces the length of.
            var c = new Vector3(rig.Centre.x, G.Player?.Transform ? G.Player.Transform.position.y : 0, rig.Centre.y); int side = Mathf.RoundToInt(distance / LightRig.RowStep) & 1; var p = c + new Vector3(side == 0 ? distance : -distance, 4, 0); p.x = Mathf.Clamp(p.x, bounds.min.x, bounds.max.x); if (distance < 32) G.Audio?.Sfx("light_row_off", p, Mathf.Lerp(1, .45f, distance / 32)); Ev.LightsRow?.Invoke(p, left); ambientMoves = true;
        }
        void OnWaveDone() { var then = after; CommitRows(); if (then is { } p) SetPreset(p, 1.4f); }
        // What the rows left behind becomes the normal state, without a jump in the picture.
        void CommitRows() { after = null; if (!rig.Rolling && rig.Front >= LightRig.FarFront) return; for (int i = 0; i < mall.Rooms.Count; i++) rig.Set(i, LightLayer.Main, rig.MainAt(i, mall.Rooms[i].Center)); rig.ClearWave(); rig.Tick(0); }

        public float LightAt(Vector3 p, bool includeFlashlight = true)
        {
            int zone = mall.Zone(p); if (zone == mall.BedZone) return .5f; float e = 0; if (zone >= 0) { e = mall.Field.Sum(zone, p, rig); var s = sky[zone]; e += (s.x + s.y + s.z) * (kinds[zone] == LightPresets.Kind.Public ? .85f : .33f); /* skylights */ } else e = .12f;
            for (int i = 0; i < lampList.Count; i++) { var l = lampList[i]; if (l.Twin || l.Now < .01f || (l.Position - p).sqrMagnitude > l.Range * l.Range) continue; float k = l.At(p); if (k > .02f && CanSee(l.Position, p)) e += k; }
            float a = LightField.Tone(e); if (!includeFlashlight) return a; float dark = 1 - a; if (G.Player != null) dark *= 1 - Mathf.Clamp01(G.Player.FlashlightAt(p)); var coop = G.Coop; if (coop != null) dark *= 1 - Mathf.Clamp01(coop.PartnerLight(p)); return 1 - dark;
        }

        // ------------------------------------------------------------------ lamps
        public ILamp AddLamp(string id, Vector3 pos, Vector3 dir, Color color, float intensity = 1f, float range = 6f, float angle = 0f) => Make(id, pos, dir, color, intensity, range, angle, false, true);
        Lamp Make(string id, Vector3 pos, Vector3 dir, Color color, float intensity, float range, float angle, bool body, bool on)
        {
            RemoveLamp(id); int zone = mall.Zone(pos); var l = LightKit.Make(id, pos, dir.sqrMagnitude < .001f ? Vector3.down : dir, color, intensity, range, angle, lampRoot.transform, mall, zone, body); l.BuiltIn = body; l.Silent(on); lamps[id] = l; RefreshLamps(); return l;
        }
        /// <summary>A lamp the story hung up or one that hangs here from the start, else the lamp of lighting.json with this name.</summary>
        public ILamp Lamp(string id) => id == null ? null : lamps.TryGetValue(id, out var l) ? l : air?.Ask(id); public void LightAs(string beat) => air?.As(beat);
        public void RemoveLamp(string id) { if (id == null || !lamps.TryGetValue(id, out var l)) return; if (l.Shaft || l.Bulb) mall.Shared.RemoveAll(x => x.r == l.Shaft || x.r == l.Bulb); l.Destroy(); lamps.Remove(id); RefreshLamps(); }
        void RefreshLamps() { lampList.Clear(); lampList.AddRange(lamps.Values); }
        // Lamps with a body that hang in the mall from the start, switched off.
        void Named()
        {
            var warm = new Color(1, .77f, .48f); for (int i = 0; i < 4; i++) Make("storage_row_" + (i + 1), new Vector3(-21, -2.1f, 5 + i * 5), Vector3.down, warm, 1, 7, 0, true, false); if (mall.Layout.Has("svc_west_mid")) Make("svc_west_bulb", mall.Layout.Get("svc_west_mid").Pos + Vector3.up * 3, Vector3.down, warm, .9f, 6.5f, 0, true, false);
            if (mall.Layout.Has("corridor_g_e")) Make("corridor_lamp", mall.Layout.Get("corridor_g_e").Pos + Vector3.up * 3.9f, Vector3.down, new Color(1, .84f, .6f), 1.1f, 6.5f, 70, true, false); if (mall.Layout.Has("toys_echo_shelf")) { var a = mall.Layout.Get("toys_echo_shelf"); Make("toy_spot", a.Pos + Vector3.up * 4 - a.Forward * .8f, Vector3.down * 3 + a.Forward * 1.6f, new Color(1, .86f, .42f), 1.2f, 6, 40, true, false); }
            if (mall.Layout.Has("cinema_projector") && mall.Layout.Has("cinema_screen")) { var a = mall.Layout.Get("cinema_projector"); var from = a.Pos + Vector3.up * 3.3f; var to = mall.Layout.Get("cinema_screen").Pos + Vector3.up * 2.3f; Make("projector_beam", from, to - from, new Color(.86f, .92f, 1), .9f, (to - from).magnitude * 1.25f, 17, true, false); }
        }

        // ------------------------------------------------------------------ places and things
        public string RoomAt(Vector3 p) => p.x > 150 ? bedroom != null && (p - BedroomSet.Origin).sqrMagnitude < 100 ? "bedroom" : null : mall?.Layout.RoomAt(p);
        public IDoor Door(string id) => id != null && mall.Doors.TryGetValue(mall.Layout.Real(id), out var d) ? d : null; public IEnumerable<IDoor> Doors => mall.Doors.Values;
        public GameObject Prop(string id) { if (id == null || !mall.Props.TryGetValue(id, out var g)) return null; if (g) { mall.Merged?.Ask(g); return g; } mall.Props.Remove(id); return null; }
        /** the picture tool compares both */ void Apart(bool on) { mall.Merged?.Apart(on); culler.Refresh(); } /** it does not wait until the rooms around him have been joined bit by bit */ void JoinNow() => mall.Merged?.JoinNow(); void Rejoin() { mall.Merged?.LookAll(true); culler.Refresh(); }
        // Last of all, when everybody has hung up what belongs to him. The plinths get dusty and the hands of the clock go round: they stay as they are.
        void Merge()
        {
            var alone = new HashSet<Renderer>(); foreach (var (id, g) in mall.Props) if (g && (id == "street_clock" || g.transform.childCount > 0 && dust.Has(g))) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) alone.Add(r); foreach (var l in lampList) alone.Add(l.Bulb); alone.Remove(null); var watch = System.Diagnostics.Stopwatch.StartNew(); mall.Merged = new Merged(mall, alone);
            Debug.Log($"World: {mall.Merged.Parts} things that never move are drawn as {mall.Merged.Meshes} meshes ({mall.Merged.Vertices / 1000}k vertices, {mall.Merged.Bytes >> 20} MB, triangles of the picture, of the shadows before and after {mall.Merged.Triangles}, {watch.ElapsedMilliseconds} ms); {mall.Merged.Alone} stay by themselves");
        }
        public GameObject SpawnProp(string type, Vector3 pos, float yaw, string id = null)
        {
            id ??= type + "_s" + ++serial; Despawn(id); var size = WorldBuilder.SizeOf(mall, type); bool known = size != Vector3.zero; var g = WorldBuilder.Prop(mall, new Layout.PropDef { Id = id, Type = type, Pos = pos, Yaw = yaw, Solid = known && size.y > .45f && Mathf.Max(size.x, size.z) > .3f }, true); spawned.Add(id);
            if (g.TryGetComponent<BoxCollider>(out var c)) { var o = g.AddComponent<UnityEngine.AI.NavMeshObstacle>(); o.shape = UnityEngine.AI.NavMeshObstacleShape.Box; o.center = c.center; o.size = c.size; o.carving = true; } return g;
        }
        public void Despawn(string id) { if (id == null || !spawned.Remove(id)) return; if (!mall.Props.Remove(id, out var g) || !g) return; foreach (var s in mall.Screens.Where(s => !s.Value.Renderer || s.Value.Renderer.transform.IsChildOf(g.transform)).Select(s => s.Key).ToList()) { cctv.RemoveMirror(mall.Screens[s]); mall.Screens[s].Dispose(); mall.Screens.Remove(s); } Destroy(g); }
        public bool CanSee(Vector3 from, Vector3 to) => !Physics.Linecast(from, to, Lay.SightMask, QueryTriggerInteraction.Ignore);
        public bool TryPath(Vector3 from, Vector3 to, List<Vector3> corners) => nav.TryPath(from, to, corners); public bool TryWalk(Vector3 from, Vector3 to, List<Vector3> corners) => nav.TryPath(from, to, corners, false);
        public void ShowSet(string setId) { if (setId != null && setId != "bedroom") { Sh.Once($"no set '{setId}'"); return; } if (Set == setId) return; Set = setId; bedroom.Show(setId == "bedroom"); Ev.SetShown?.Invoke(setId); }
        /// <summary>1996 or now: things that belong to only one of them ("era" in the prop list) come and go.</summary>
        public void SetEra(Era era) { Era = era; string now = era == Era.Y1996 ? "1996" : "now"; foreach (var list in new[] { mall.Layout.Props, mall.Manifest.Props }) foreach (var p in list) if (p.Id != null && p.Extra != null && p.Extra.TryGetValue("era", out var e) && e != null && mall.Props.TryGetValue(p.Id, out var g) && g) g.SetActive(string.Equals(e.ToString(), now, System.StringComparison.OrdinalIgnoreCase)); mall.Merged?.LookAll(false); }

        // ------------------------------------------------------------------ screens and cameras
        // An id is one screen or a group ("tv_wall", "monitors").
        int Screens(string id, System.Action<ScreenSurface> f) { if (id == null) return 0; if (mall.Screens.TryGetValue(id, out var one) && one.Renderer) { f(one); return 1; } int n = 0; foreach (var s in mall.Screens.Values) if (s.Group == id && s.Renderer) { f(s); n++; } return n; }
        public void SetScreen(string screenId, Texture tex) { if (Screens(screenId, s => { s.Fixed = tex; s.Show(tex, null); }) == 0) Sh.Once($"no screen '{screenId}'"); }
        public void AddCamera(string id, Vector3 pos, Vector3 lookAt, float fov = 70f) => cctv.Add(id, pos, lookAt, fov);
        public void TakePicture(Vector3 pos, Vector3 lookAt, float fov, System.Action<Texture> done) => cctv.Once(pos, lookAt, fov, done);
        public void ShowCamera(string screenId, string cameraId) { if (cameraId != null && !cctv.Has(cameraId)) { Sh.Once($"no camera '{cameraId}'"); return; } if (Screens(screenId, s => { if (cameraId == null) s.Show(s.Fixed, null); else s.Show(cctv.Texture(cameraId), cameraId); }) == 0) Sh.Once($"no screen '{screenId}'"); }
        /// <summary>The live picture of a camera for somebody else to show. It keeps running until ResetState.</summary>
        public void FacingGlass(string front, string behind)
        {
            ScreenSurface Of(string id) { var g = Prop(id); if (!g) return null; bool known = mall.Screens.ContainsKey(id); string type = null; foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.parent == g.transform && t.name.StartsWith("mirror_stand", System.StringComparison.Ordinal)) type = "mirror_stand"; var s = ScreenKit.Glass(mall, g, type); if (s != null && !known) cctv.AddMirror(s); return s; }
            var a = Of(front); var b = Of(behind); if (a == null || b == null) cctv.Facing(null, null); else cctv.Facing(a, b);
        }
        public Texture CameraFeed(string cameraId) { if (!cctv.Has(cameraId)) return null; cctv.Hold(cameraId); return cctv.Texture(cameraId); }
        public void FogGlass(Vector3 point, float radius, float breath, float smile = 0f)
        {
            GlassPane best = null; float d = 9; foreach (var p in mall.Panes) { float q = p.Bounds.SqrDistance(point); if (q < d && p.Renderer) { d = q; best = p; } } if (best == null) { if (breath > 0) Sh.Once("no glass near the breath"); return; }
            if (breath > 0) { var at = best.Bounds.ClosestPoint(point); best.Material.SetVector(Sh.Breath, new Vector4(at.x, at.y, at.z, Mathf.Max(.02f, radius))); } best.BreathTo = Mathf.Clamp01(breath); best.SmileTo = breath <= 0 ? 0 : Mathf.Clamp01(smile);
        }
        void Panes(float dt)
        {
            for (int i = 0; i < mall.Panes.Count; i++) { var p = mall.Panes[i]; if (p.Breath == p.BreathTo && p.Smile == p.SmileTo) continue; p.Breath = Mathf.MoveTowards(p.Breath, p.BreathTo, dt * (p.BreathTo > p.Breath ? 1.6f : .3f)); p.Smile = p.Breath <= 0 ? 0 : Mathf.MoveTowards(p.Smile, Mathf.Max(p.SmileTo, p.BreathTo <= 0 ? p.Smile : 0), dt * .55f); if (p.Breath <= 0 && p.BreathTo <= 0) p.SmileTo = p.Smile = 0; p.Material.SetFloat(Sh.BreathAmount, p.Breath); p.Material.SetFloat(Sh.Smile, p.Smile); }
        }

        // ------------------------------------------------------------------ reset
        public void ResetState()
        {
            ResetNight(); ResetLamps(); foreach (var id in spawned.ToArray()) Despawn(id); spawned.Clear(); hazards.Reset(); foreach (var d in mall.Doors.Values) d.Default(); for (int i = mall.Loose.Count - 1; i >= 0; i--) if (mall.Loose[i]) mall.Loose[i].Home(); foreach (var s in mall.Screens.Values) s.Reset(); cctv.Release(); cctv.Section(null, true);
            foreach (var l in new List<Lamp>(lamps.Values)) if (!l.BuiltIn) RemoveLamp(l.Id); else { l.Blink(0, 1); l.Silent(l.Id.StartsWith("bedroom_") || handOn.ContainsKey(l.Id)); }
            foreach (var p in mall.Panes) { p.Breath = p.BreathTo = p.Smile = p.SmileTo = 0; p.Material.SetFloat(Sh.BreathAmount, 0); p.Material.SetFloat(Sh.Smile, 0); } ShowSet(null); SetEra(Era.Now); after = null; rig.ClearWave(); Snap(LightPreset.Open); mall.Merged?.LookAll(true); culler.Refresh();
        }
    }
}
