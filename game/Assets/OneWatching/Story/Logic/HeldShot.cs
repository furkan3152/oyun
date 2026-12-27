using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The camera of chapter 1 when the story holds it: 2.7 m up, in front of Danny, a little down, with room for one more person beside him. It never stands in a wall: it comes nearer, and where that is too near it goes round him.</summary>
    public static class HeldShot
    {
        public const float Radius = .2f, Near = 2.2f; static readonly float[] turns = { 0f, 30f, -30f, 60f, -60f, 95f, -95f, 130f, -130f, 180f };
        /// <param name="yaw">the way he faces</param>
        public static Vector3 Wish(Vector3 danny, float yaw, float distance) => danny + Quaternion.Euler(0f, yaw, 0f) * new Vector3(.45f, 2.7f, distance);
        /// <param name="clear">how far a ball of this Radius gets from a point in a direction, up to a distance</param>
        public static (Vector3 eye, Vector3 look) Place(Vector3 danny, float yaw, float distance, Func<Vector3, Vector3, float, float> clear)
        {
            Vector3 head = danny + Vector3.up * 1.5f, eye = head; float best = -1f, turned = yaw; foreach (float t in turns)
            {
                var to = Wish(danny, yaw + t, distance) - head; float whole = to.magnitude, free = clear(head, to / whole, whole); if (free <= best + .05f) continue; best = free; turned = yaw + t; eye = head + to * (free / whole); if (free >= Mathf.Min(Near, whole)) break;
            }
            return (eye, danny + Quaternion.Euler(0f, turned, 0f) * new Vector3(.42f, 1.32f, 0f));
        }
    }
}
