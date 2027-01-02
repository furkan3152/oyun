using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The death of docs/tech/story-authoring.md: the shape of number 2, the tape measure. The game only plays deaths of its own story assembly.</summary>
    public sealed class ExampleDeath : DeathScene
    {
        public override string Id => "2"; public override float Seconds => 7f;

        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            var he = G.Enemies?.Peeky; if (he == null || G.Player == null) return;
            // where the plan wants it: the cut has carried him there. Without a place it happens where he stands
            Vector3 floor = d.At != null ? d.At.Pos : c.Me, eye = floor + Vector3.up * 1.55f, front = d.At != null ? d.At.Forward : Vector3.ProjectOnPlane(G.Player.LookDir, Vector3.up); front = front.sqrMagnitude < .01f ? Vector3.forward : front.normalized;
            he.Appear(floor + front * .75f, Quaternion.LookRotation(-front).eulerAngles.y); c.Shot(eye, eye + front + Vector3.up * .1f);

            if (d.Brief) { c.Sfx("peeky_squeeze", eye); await c.Wait(1.3f); return; } // he knows it by now

            he.Touch("chin", 2f); c.Sfx("cloth_move", eye); await c.Wait(2.2f);
            he.Touch("none"); he.SetPose("head_turn", .4f); c.Sfx("cloth_move", eye); await c.Wait(1.8f); // reads the number, shakes his head (the tape itself is a sound still to be made)
            if (!d.Reduced) { c.Sfx("peeky_squeeze", eye); await c.Wait(1.6f); }
        }
    }
}
