#ifndef OW_ZONES_INCLUDED
#define OW_ZONES_INCLUDED
// Live state of the baked light layers. One slot per zone, written by LightService only when something changes.
// Globals (not material data), so the SRP batcher stays valid and a flicker costs one array upload.
#define OW_MAX_ZONES 128 // the same number as RoomMask.Size
float4 _OwZone[OW_MAX_ZONES];       // x main factor, y emergency factor, z emissive main factor, w emissive emergency factor
float4 _OwZoneTint[OW_MAX_ZONES];   // rgb tint of the main layer, w seconds since the last switch-off (glow of the phosphor)
float4 _OwZoneWave[OW_MAX_ZONES];   // xy centre, z front distance (rows, measured along x or z), w factor beyond the front (row by row shut-off)
float4 _OwZoneSky[OW_MAX_ZONES];    // ambient from above for things without a lightmap (already multiplied by the factors)
float4 _OwZoneGround[OW_MAX_ZONES]; // ambient from below
float4 _OwFlashPos;                 // xyz, w = intensity 0..1
float4 _OwFlashDir;                 // xyz, w = cos(half angle)
float4 _OwParams;                   // x wave softness in metres, y unscaled time, z pool light marker (1/range^2), w 1 = reduced flicker

float4 _OwFillSky, _OwFillGround;   // the last trace of light in a dark room: from above, from below
float4 _OwNight;                    // x lamp heads on their batteries 0..1, y how steep the finished maps are shown (1 = as made)
#define OW_MAX_LIT 48
float4 _OwLit[OW_MAX_LIT];          // lamps of the plan that burn: xyz, w how far round it glass glows
float4 _OwLitColor[OW_MAX_LIT];     // rgb how bright the lens is, w room + how far it is up
float _OwLitCount;
#define OW_MAX_BACK 14
float4 _OwBack[OW_MAX_BACK];        // where a beam meets the floor: xyz, w radius of the spot
float4 _OwBackColor[OW_MAX_BACK];   // rgb what comes back from it, w 1 = a spot on a floor, 2 = the same of the moon, 0 = a small lamp in all directions
float4 _OwBackBox[OW_MAX_BACK];     // the room it stays in
float _OwBackCount;
float4 _OwBox[OW_MAX_ZONES];        // rooms from above: xmin, zmin, xmax, zmax
float4 _OwBoxY[OW_MAX_ZONES];       // floor, ceiling

struct OwPower { float main; float emer; float emiMain; float emiEmer; float3 tint; };

uint OwZoneIndex(float materialZone)
{
    // A material that belongs to one zone carries its index. Shared materials (props) use the per-renderer value.
    return min(materialZone >= 0 ? (uint)(materialZone + 0.5) : unity_RendererUserValue, OW_MAX_ZONES - 1);
}

OwPower OwGetPower(uint zone, float3 positionWS)
{
    float4 k = _OwZone[zone], w = _OwZoneWave[zone];
    float2 q = abs(positionWS.xz - w.xy); float ahead = smoothstep(-_OwParams.x, _OwParams.x, w.z - max(q.x, q.y));
    OwPower p;
    p.main = lerp(w.w, k.x, ahead); p.emer = k.y;
    p.emiMain = lerp(w.w, k.z, ahead); p.emiEmer = k.w;
    p.tint = _OwZoneTint[zone].rgb;
    return p;
}

half3 OwAmbient(uint zone, float3 normalWS) { return lerp(_OwZoneGround[zone].rgb, _OwZoneSky[zone].rgb, normalWS.y * 0.5 + 0.5); }

half3 OwFill(float3 normalWS) { return lerp(_OwFillGround.rgb, _OwFillSky.rgb, normalWS.y * 0.5 + 0.5); }
// A lens glows when its own lamp burns, not when the room has power.
float OwLit(float3 p)
{
    float k = 0; int n = (int)min(_OwLitCount, OW_MAX_LIT);
    [loop] for (int i = 0; i < n; i++) { float3 d = p - _OwLit[i].xyz; float r = _OwLit[i].w; k = max(k, frac(_OwLitColor[i].w) * saturate((r * r - dot(d, d)) / (r * r * 0.25))); }
    return k;
}

// 1 inside a room, 0 half a metre outside of it
float OwInside(float4 box, float2 p, float soft) { float2 o = max(box.xy - p, p - box.zw); return saturate(1 - max(o.x, o.y) / soft); }
// A lamp without a shadow carries its room in the last digits of its range.
float OwRoomOfLight(float oneOverRangeSqr, float3 p)
{
    float r = rsqrt(max(oneOverRangeSqr, 1e-7)) * 10; float code = (r - floor(r)) * 250 - 28.25; uint z = (uint)max(code + 0.5, 0); if (z < 1 || z > OW_MAX_ZONES || r > 281 || abs(code - z) > 0.12) return 1; z -= 1;
    float2 y = _OwBoxY[z].xy; return OwInside(_OwBox[z], p.xz, 0.6) * saturate((p.y - y.x) * 4 + 1.6) * saturate((y.y - p.y) * 4 + 1.6);
}
// Every pool lights its room a second time from the floor: ceilings and columns stand out of the black without a lamp of their own.
half3 OwBounce(float3 p, float3 n)
{
    float3 e = 0; int c = (int)min(_OwBackCount, OW_MAX_BACK);
    [loop] for (int i = 0; i < c; i++)
    {
        float kind = _OwBackColor[i].w, room = OwInside(_OwBackBox[i], p.xz, kind > 1.5 ? 11 : 1.2); if (room <= 0 || kind > 0.5 && p.y < _OwBack[i].y - 0.7) continue; // the moon also comes in through the fronts of the shops
        room *= room; float3 d = _OwBack[i].xyz - p; float r2 = _OwBack[i].w * _OwBack[i].w, q = dot(d, d), inv = rsqrt(q + 0.01); d *= inv;
        float up = lerp(1, saturate(-d.y * 0.9 + 0.1), min(kind, 1)); e += _OwBackColor[i].rgb * (room * up * saturate(dot(n, d) * 0.8 + 0.2) * r2 / (q + r2));
    }
    return e;
}

float OwHash(float2 p) { float3 q = frac(float3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
float OwNoise(float2 p)
{
    float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
    return lerp(lerp(OwHash(i), OwHash(i + float2(1, 0)), f.x), lerp(OwHash(i + float2(0, 1)), OwHash(i + float2(1, 1)), f.x), f.y);
}
// The same without a grid in it: four turned layers, each finer and weaker. For everything one can stand close to.
float OwSoft(float2 p)
{
    float v = 0, a = 0.5; float2x2 turn = float2x2(1.6, 1.2, -1.2, 1.6);
    [unroll] for (int k = 0; k < 4; k++) { v += a * OwNoise(p); p = mul(turn, p) + 17.3; a *= 0.5; }
    return saturate((v / 0.9375 - 0.5) * 1.5 + 0.5);
}
#endif
