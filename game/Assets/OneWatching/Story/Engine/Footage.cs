using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Where Danny and the camera were, five times a second, small enough for a save file. The epilogue looks at it again from the other side.</summary>
    public sealed class Footage
    {
        public struct Shot { public Vector3 Danny, Camera; public float DannyYaw, CameraYaw, CameraPitch; }
        public const float Step = 0.2f; const int Size = 18; readonly List<byte> data = new(); float t; public int Count => data.Count / Size; public float Seconds => Mathf.Max(0, Count - 1) * Step;
        public void Tick(in Shot s, float dt, int limit = 900) { if ((t -= dt) > 0f || Count >= limit) return; t += Step; if (t < 0f) t = Step; Add(s); }
        // centimetres and hundredths of a degree
        public void Add(in Shot s) { V(s.Danny); V(s.Camera); W(Ang(s.DannyYaw)); W(Ang(s.CameraYaw)); W(Ang(s.CameraPitch)); }
        void V(Vector3 v) { W(v.x * 100f); W(v.y * 100f); W(v.z * 100f); } static float Ang(float a) => Mathf.DeltaAngle(0f, a) * 100f; void W(float f) { short v = (short)Mathf.Clamp(Mathf.RoundToInt(f), -32767, 32767); data.Add((byte)v); data.Add((byte)(v >> 8)); }
        float R(int i) => (short)(data[i] | data[i + 1] << 8) / 100f; Vector3 V(int i) => new(R(i), R(i + 2), R(i + 4));
        public Shot this[int i] { get { int o = Mathf.Clamp(i, 0, Count - 1) * Size; return new Shot { Danny = V(o), Camera = V(o + 6), DannyYaw = R(o + 12), CameraYaw = R(o + 14), CameraPitch = R(o + 16) }; } }
        /// <summary>The picture at a time, between two samples.</summary>
        public Shot At(float seconds)
        {
            float f = Mathf.Clamp(seconds / Step, 0f, Mathf.Max(0, Count - 1)); int i = (int)f; float k = f - i; Shot a = this[i], b = this[i + 1];
            return new Shot { Danny = Vector3.Lerp(a.Danny, b.Danny, k), Camera = Vector3.Lerp(a.Camera, b.Camera, k), DannyYaw = Mathf.LerpAngle(a.DannyYaw, b.DannyYaw, k), CameraYaw = Mathf.LerpAngle(a.CameraYaw, b.CameraYaw, k), CameraPitch = Mathf.LerpAngle(a.CameraPitch, b.CameraPitch, k) };
        }
        public string Pack() => Convert.ToBase64String(data.ToArray());
        public static Footage Unpack(string s) { var f = new Footage(); if (!string.IsNullOrEmpty(s)) try { var b = Convert.FromBase64String(s); if (b.Length % Size == 0) f.data.AddRange(b); } catch (FormatException) { } return f; }
    }
    public sealed partial class StoryContext
    {
        /// <summary>Records this scene for the epilogue under the flag "footage.(name)".</summary>
        public void Record(string name)
        {
            var f = new Footage(); OnLeave(() => { if (f.Count > 10) Keep("footage." + name, f.Pack()); });
            Beside(async c => { while (true) { var p = G.Player; if (p != null && p.Cam && p.Transform) { var ct = p.Cam.transform; var e = ct.eulerAngles; f.Tick(new Footage.Shot { Danny = p.Transform.position, Camera = ct.position, DannyYaw = p.Transform.eulerAngles.y, CameraYaw = e.y, CameraPitch = e.x }, c.Dt); } await c.Frame(); } });
        }
    }
}
