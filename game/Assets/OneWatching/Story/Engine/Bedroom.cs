using UnityEngine;
namespace OneWatching
{
    /// <summary>Danny's room: the one set, seen from one webcam. Points come from named objects of the set; the numbers are where they stand when an object is missing.</summary>
    public static class Bedroom
    {
        static readonly Vector3 origin = new(200f, 0f, 0f);
        static Transform Named(string id) { var g = G.World?.Prop(id); return g ? g.transform : null; }
        static Vector3 At(string id, float x, float y, float z) { var t = Named(id); return t ? t.position : origin + new Vector3(x, y, z); }
        /// <summary>The lens on top of the monitor, looking at whoever sits there.</summary>
        public static Vector3 Lens => At("bedroom_webcam", 0f, 1.18f, 0f); public static Quaternion LensRotation { get { var t = Named("bedroom_webcam"); return t ? t.rotation : Quaternion.LookRotation(new Vector3(0f, -0.06f, 1f)); } }
        public static Vector3 Chair => At("bedroom_chair", 0f, 0f, 0.95f); public static Vector3 Door => At("bedroom_door", 1.25f, 0f, 3.6f); public static Vector3 Hall => Door + Vector3.forward * 2.2f;
        public static Vector3 Camera => At("bedroom_camera", -0.62f, 0.78f, 0.55f); public static Vector3 PowerBank => At("bedroom_powerbank", 0.58f, 0.76f, 0.5f); public static Vector3 Rig => At("bedroom_rig", -0.95f, 0.5f, 1.9f); public static Vector3 Phone => At("bedroom_phone", 0.32f, 0.76f, 0.42f);
        const string Line = "bedroom_door_line";
        /// <summary>The warm line under the door. It is the kitchen, and Mom.</summary>
        public static void DoorLight(float k) { var l = G.World?.Lamp(Line) ?? G.World?.AddLamp(Line, Door + new Vector3(0f, 0.06f, -0.12f), Vector3.back, new Color(1f, 0.62f, 0.28f), 1f, 2.4f); if (l != null) { l.On = k > 0.01f; l.Intensity = k; } }

        /** as it stands when nobody has touched it, and after his foot */ public const float Ajar = 7f, Pushed = 2.5f;
        /// <summary>The door of the closet, open by so many degrees. It never quite shuts.</summary>
        public static void Closet(float open) { var t = Named("bedroom_closet"); if (t) t.localRotation = Quaternion.Euler(0f, open, 0f); }

        /// <summary>Danny at his desk. Used by every scene in this room.</summary>
        public static void Enter(StoryContext c, bool sit = true, bool camera = true)
        {
            Closet(Ajar); var p = G.Player; if (p == null) return; var eye = c.S.Point("webcam", Lens, LensRotation); p.Teleport(Chair, Quaternion.LookRotation(new Vector3(Lens.x - Chair.x, 0f, Lens.z - Chair.z)).eulerAngles.y); p.FlashlightAvailable = false; if (camera) p.SetWebcam(eye); if (sit) p.PlayAnim("sit_desk", 0f);
            c.S.Place("mom", c.S.Point("mom", Hall + Vector3.up * 1.5f, Quaternion.identity)); c.OnLeave(() => c.S.Place("mom", null)); DoorLight(1f); c.OnLeave(() => G.World?.RemoveLamp(Line));
        }
    }
}
