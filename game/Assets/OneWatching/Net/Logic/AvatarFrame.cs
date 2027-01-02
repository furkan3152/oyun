using System;
using UnityEngine;
namespace OneWatching.Coop
{
    [Flags] public enum AvatarFlags : uint { None = 0, Flashlight = 1, Crouch = 2, Run = 4, Film = 8, Phone = 16, Pose = 32, Breath = 64, Caught = 128, Dead = 256, Paused = 512, Minigame = 1024,
        /** held out, or in the friend's */ Hand = 2048, Squeeze = 4096, /** [Interact] is down at a piece of work */ Haul = 8192, Lying = 16384, EyesShut = 32768, /** he has him in the middle of his own picture. Frame.Time says when */ SeesHim = 65536, /** a minute without input */ Away = 131072, All = 262143 }

    /// <summary>One player, one moment. Sent 30 times a second by its owner; 49 bytes with the head of the message.</summary>
    public struct AvatarFrame
    {
        public const byte None = 255; public const ushort NoProp = ushort.MaxValue;
        public ushort Seq; public double Time; public Vector3 Pos; public float Yaw, Pitch, EyeHeight, Stillness, Noise, Battery, Sanity, Panic; public AvatarFlags Flags;
        /// <summary>Goes up on every teleport, so the other side cuts instead of sliding.</summary>
        public byte Jumps;
        public byte Hide; public ushort Carry; public ushort HordeSeen; /** which way he wants to walk: PairCarry.PackWish */ public ushort Wish;

        public bool Has(AvatarFlags f) => (Flags & f) != 0;
        public Vector3 Eye => Pos + Vector3.up * EyeHeight;
        public void Write(WireWriter w)
        {
            w.U16(Seq).F64(Time).V3(Pos).Angle(Yaw).Angle(Pitch).U8((byte)Mathf.Clamp(Mathf.RoundToInt(EyeHeight * 100f), 0, 255)).U32((uint)Flags)
             .Unit(Stillness).Unit(Noise).Unit(Battery / 100f).Unit(Sanity / 100f).Unit(Panic / 100f).U8(Jumps).U8(Hide).U16(Carry).U16(HordeSeen).U16(Wish);
        }
        public static AvatarFrame Read(ref WireReader r)
        {
            var f = new AvatarFrame { Seq = r.U16(), Time = r.F64(), Pos = r.V3(), Yaw = r.Angle(), Pitch = r.Angle(), EyeHeight = r.U8() / 100f, Flags = (AvatarFlags)r.U32() & AvatarFlags.All, Stillness = r.Unit(), Noise = r.Unit(), Battery = r.Unit() * 100f, Sanity = r.Unit() * 100f, Panic = r.Unit() * 100f, Jumps = r.U8(), Hide = r.U8(), Carry = r.U16(), HordeSeen = r.U16(), Wish = r.U16() };
            if (f.Pitch > 180f) f.Pitch -= 360f; return f;
        }
        /// <summary>a is newer than b, with wrap-around.</summary>
        public static bool Newer(ushort a, ushort b) => (short)(a - b) > 0;
    }
}
