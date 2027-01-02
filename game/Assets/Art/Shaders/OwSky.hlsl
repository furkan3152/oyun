#ifndef OW_SKY_INCLUDED
#define OW_SKY_INCLUDED
// The sky over the forecourt and the roof. Written by World/Heaven.cs; the numbers come from the state of the night (lighting.json, "sky"/"dome").
// Used twice: by the dome itself and by wet ground that mirrors it. Needs OwZones.hlsl.
float4 _OwSkyTop;   // rgb over his head, w how much of it is covered by thin cloud
float4 _OwSkyEdge;  // rgb over the roofs, w how fast it gets dark upwards
float4 _OwSkyTown;  // rgb the light of a town that is somewhere else, w how bright the lamp on the mast is
float4 _OwSkyRise;  // rgb where the morning comes from
float4 _OwSkyAt;    // x zone of the forecourt, y zone of the roof, z 1 = there is a sky

static const float2 OW_TOWN = float2(-0.2079, -0.9781); // 12 degrees to the right of straight out
static const float2 OW_EAST = float2(0.9063, -0.4226);

half3 OwSkyPlain(float3 d)
{
    float up = saturate(d.y); float2 head = d.xz * rsqrt(max(dot(d.xz, d.xz), 1e-6));
    float town = saturate(dot(head, OW_TOWN) * 0.5 + 0.5), rise = saturate(dot(head, OW_EAST) * 0.5 + 0.5);
    town *= town; town *= town; town *= town; town *= town; // a hump of light forty degrees wide
    half3 c = lerp(_OwSkyTop.rgb, _OwSkyEdge.rgb, exp(-up * _OwSkyEdge.w));
    return c + _OwSkyTown.rgb * (town * exp(-up * 11)) + _OwSkyRise.rgb * (rise * rise * exp(-up * 3.2));
}
// What wet ground gives back of it. Roofs and trees stand in the lowest part, so a flat look finds them and not the glow.
half3 OwSkyMirror(float3 r) { return OwSkyPlain(r) * smoothstep(-0.02, 0.07, r.y); }
bool OwUnderSky(uint zone) { return _OwSkyAt.z > 0.5 && (abs((float)zone - _OwSkyAt.x) < 0.5 || abs((float)zone - _OwSkyAt.y) < 0.5); }
#endif
