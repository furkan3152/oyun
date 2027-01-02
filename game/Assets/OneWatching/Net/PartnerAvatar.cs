using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Coop
{
    /// <summary>The other player as seen on this machine: body, light, steps, breath. Danny and Zoe use the same rig interface as every character.</summary>
    public sealed class PartnerAvatar
    {
        public const string CharacterId = "coop_partner"; const float LightRange = 15f, LightAngle = 52f;
        readonly GameObject root; readonly Light beam; readonly Transform hand; ICharacter body; bool wantBody, warned; string clip, pose; float walked, breathIn, bodyRetry; Vector3 lastPos; bool has;
        public Transform Transform => root.transform; public Transform Hand => hand; public AvatarFrame Frame; public Pose4 Shown; public bool Visible { get; private set; } = true;
        public Vector3 Eye => Shown.Pos + Vector3.up * Frame.EyeHeight; public Vector3 Look => Angles.Dir(Shown.Yaw, Shown.Pitch);

        public PartnerAvatar(string kind)
        {
            root = new GameObject("Partner_" + kind); Kind = kind; hand = new GameObject("Carry").transform; hand.SetParent(root.transform, false); hand.localPosition = new Vector3(0, 1.0f, 0.55f);
            var l = new GameObject("Flashlight"); l.transform.SetParent(root.transform, false); beam = l.AddComponent<Light>(); beam.type = LightType.Spot; beam.range = LightRange; beam.spotAngle = LightAngle; beam.innerSpotAngle = 18f; beam.intensity = 9f; beam.color = new Color(1f, 0.93f, 0.80f); beam.shadows = LightShadows.Soft; beam.renderingLayerMask = 1 | 1 << 7; /* the building throws its shadows on a layer of its own */ beam.enabled = false;
            wantBody = true;
        }
        public string Kind { get; }
        public void Destroy() { if (body != null) G.Enemies?.Despawn(CharacterId); body = null; if (root) Object.Destroy(root); }
        bool BodyAlive => body != null && (!(body is Object o) || o) && body.Transform; // whoever clears the stage takes the figure away without a word

        /// <param name="sharedHide">the local player hides in the same place, so keep the partner visible</param>
        public void Show(Pose4 p, float dt, bool sharedHide)
        {
            Shown = p; root.transform.SetPositionAndRotation(p.Pos, Quaternion.Euler(0, p.Yaw, 0));
            if (!has || p.Jumped) { lastPos = p.Pos; has = true; walked = 0; }
            Visible = Frame.Hide == AvatarFrame.None || sharedHide;
            Body(p); Light(p); Sound(p, dt); lastPos = p.Pos;
        }
        void Body(Pose4 p)
        {
            if (!BodyAlive)
            {
                body = null; if (!wantBody || G.Enemies == null) return; if (Time.unscaledTime < bodyRetry) return; bodyRetry = Time.unscaledTime + 2f; // a checkpoint reload clears all characters
                body = G.Enemies.Character(CharacterId) ?? G.Enemies.SpawnCharacter(Kind, CharacterId, p.Pos, p.Yaw); clip = pose = null;
                if (body == null) { if (!warned) { warned = true; Debug.LogWarning($"Co-op: no '{Kind}' character, the partner has no visible body."); } return; }
            }
            if (body.Visible != Visible) body.Visible = Visible; body.Transform.SetPositionAndRotation(p.Pos, root.transform.rotation);
            var f = Frame;
            if (f.Has(AvatarFlags.Caught) || f.Has(AvatarFlags.Pose)) { SetPose(f.Has(AvatarFlags.Caught) ? "window" : "wave"); return; }
            if (pose != null) { pose = null; clip = null; }
            bool moving = p.Speed > 0.35f, crouch = f.Has(AvatarFlags.Crouch);
            Play(moving ? crouch ? "crouch_walk" : p.Speed > 3.4f ? "run" : "walk" : crouch ? "crouch" : f.Has(AvatarFlags.Film) ? "film" : f.Has(AvatarFlags.Phone) ? "phone" : f.Has(AvatarFlags.Minigame) ? "repair" : f.Carry != AvatarFrame.NoProp ? "carry" : "idle");
        }
        void Play(string name) { if (clip == name) return; clip = name; body.Play(name, 0.22f); }
        void SetPose(string name) { if (pose == name) return; pose = name; clip = null; body.SetPose(name, 0.15f); }

        void Light(Pose4 p)
        {
            bool on = Visible && Frame.Has(AvatarFlags.Flashlight); if (beam.enabled != on) beam.enabled = on; if (!on) return;
            var dir = Look; beam.transform.SetPositionAndRotation(Eye + dir * 0.25f - Vector3.up * 0.25f, Quaternion.LookRotation(dir));
            beam.intensity = 9f * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(Frame.Battery / 20f));
        }
        /// <summary>0..1 of the beam on a point, without the wall test.</summary>
        public float BeamAt(Vector3 point)
        {
            if (!Frame.Has(AvatarFlags.Flashlight) || !Visible) return 0; var eye = Eye; float d = Vector3.Distance(eye, point); if (d > LightRange) return 0;
            float a = Angles.Between(eye, Look, point); return Mathf.Clamp01(1f - Mathf.InverseLerp(LightAngle * 0.35f, LightAngle * 0.5f, a)) * Mathf.Clamp01(1.2f - d / LightRange);
        }

        void Sound(Pose4 p, float dt)
        {
            if (G.Audio == null || !Visible) return; float own = G.Settings?.Get(Cfg.VolPartner, 1f) ?? 1f, move = new Vector2(p.Pos.x - lastPos.x, p.Pos.z - lastPos.z).magnitude;
            if (!p.Jumped && move < 2f) walked += move; bool crouch = Frame.Has(AvatarFlags.Crouch), run = p.Speed > 3.4f; float stride = run ? 1.25f : crouch ? 0.62f : 0.78f;
            if (walked >= stride) { walked = 0; G.Audio.Sfx("footstep_" + Surface(p.Pos), p.Pos, own * (crouch ? 0.18f : run ? 0.8f : 0.45f), Random.Range(0.95f, 1.05f)); }
            breathIn -= dt; if (breathIn > 0 || Frame.Has(AvatarFlags.Breath) || Frame.Panic < 45f) return; breathIn = Mathf.Lerp(3.4f, 1.5f, Frame.Panic / 100f);
            G.Audio.Sfx(Kind + "_breath", Eye, own * Mathf.Lerp(0.15f, 0.55f, Frame.Panic / 100f));
        }
        static string Surface(Vector3 p)
        {
            var id = G.Layout?.RoomAt(p); if (id == null || !G.Layout.Rooms.TryGetValue(id, out var r)) return "tile";
            string s = r.Style ?? ""; return s.Contains("carpet") || id == "cinema" || id == "chapel" || id == "bellamys" ? "carpet" : id == "playhouse" ? "foam" : r.Y < -1f ? "concrete" : "tile";
        }
    }

    /// <summary>The friend's hand: to be taken when it is held out, or when somebody has hold of him. How long it is held is counted where the night is decided.</summary>
    public sealed class HandPoint : IInteractable
    {
        readonly CoopService net; public HandPoint(CoopService n) => net = n;
        public string Id => "coop_rescue"; public string Prompt => net.Text("co_rescue_prompt"); public float HoldSeconds => TuckRules.HandSeconds; public bool Enabled => net.Partner && net.HandWanted; public Vector3 Focus => net.Partner ? net.Partner.position + Vector3.up * 1.1f : Vector3.zero; public float Range => TuckRules.HandReach; public void OnInteract() => net.Rescue();
    }
}
