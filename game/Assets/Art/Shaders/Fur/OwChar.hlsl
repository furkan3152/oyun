#ifndef OW_CHAR_INCLUDED
#define OW_CHAR_INCLUDED
// Everything alive (or pretending to be). One lighting model, four surfaces:
//   OW_FUR        shell fur: matted, dirty, lags behind the body
//   OW_PORCELAIN  mannequins, Peeky's hands: clear coat over a pale body, cracks that grow
//   OW_ACTOR      cloth, skin, felt, metal: people and the hard parts of Peeky
//   OW_CROWD      OW_ACTOR with skeletons read from a texture, drawn instanced
// Ambient follows the zone power of the building, so everyone goes dark with the room they stand in.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"
#include "../OwZones.hlsl"

CBUFFER_START(UnityPerMaterial)
float4 _BaseMap_ST;
half4 _BaseColor;
half4 _EmissionColor;
half4 _SheenColor;      // rgb light caught by loose fibres
half4 _WrapColor;       // rgb what bleeds through at the shadow edge (skin, thin porcelain)
float4 _FurBend;        // xyz world lag of the body, metres; w wind strength
float4 _CrackAt;        // xyz object space origin of the damage, w radius (0 = everywhere)
float _FurNew;          // 1: the length the fur had when it was new (vertex colour A) instead of what is left of it (R)
float _FurLength;       // metres at vertex colour 1
float _FurDensity;      // strands across the uv square
float _ShellIndex;      // 0 = skin
float _ShellCount;
half _Matting;
half _Dirt;
half _Wetness;
half _Smoothness;
half _Metallic;
half _BumpScale;
half _OcclusionStrength;
half _VertexAO;         // 1: vertex colour G is baked occlusion, 2: R is
half _Coat;             // clear coat strength
half _CoatSmoothness;
half _CrackAmount;
float _CrackScale;
half _CrackDepth;
half _RimOnly;          // figures that must stay outlines (guard, officers): 0..1. Below 0: an edge of the light of the room on top (Danny)
half _Cutoff;           // hair and lashes with alpha
CBUFFER_END

TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
TEXTURE2D(_MaskMap); SAMPLER(sampler_MaskMap);   // R metallic, G occlusion, B dirt, A smoothness

float OwHash31(float3 p) { p = frac(p * 0.1031); p += dot(p, p.zyx + 31.32); return frac((p.x + p.y) * p.z); }
float2 OwHash22(float2 p) { float3 q = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return frac((q.xx + q.yz) * q.zy); }

// ------------------------------------------------------------------ crowd skeletons
#if defined(OW_CROWD)
TEXTURE2D(_BoneTex);        // rgba16f, 3 texels per bone, one row per frame: rows of the skin matrix
float4 _BoneTexSize;        // 1/w, 1/h, w, h
float4 _HeadPivot;          // object space, w = height of the model
UNITY_INSTANCING_BUFFER_START(OwCrowd)
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdA)    // frame a, frame b, blend, zone
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdB)    // head yaw, head pitch, seed, second clip weight
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdC)    // frame a, frame b, blend of the clip that is fading out, rim only
UNITY_INSTANCING_BUFFER_END(OwCrowd)

float3x4 OwBone(int bone, int row)
{
    int x = bone * 3; return float3x4(LOAD_TEXTURE2D_LOD(_BoneTex, int2(x, row), 0), LOAD_TEXTURE2D_LOD(_BoneTex, int2(x + 1, row), 0), LOAD_TEXTURE2D_LOD(_BoneTex, int2(x + 2, row), 0));
}
float3x4 OwSkinAt(float4 idx, float4 w, float2 frames, float blend)
{
    float3x4 a = OwBone((int)idx.x, (int)frames.x) * w.x + OwBone((int)idx.y, (int)frames.x) * w.y + OwBone((int)idx.z, (int)frames.x) * w.z;
    float3x4 b = OwBone((int)idx.x, (int)frames.y) * w.x + OwBone((int)idx.y, (int)frames.y) * w.y + OwBone((int)idx.z, (int)frames.y) * w.z;
    return a + (b - a) * blend;
}
// idx.w = how much a vertex follows the head (0 body .. 1 head)
void OwCrowdSkin(float4 idx, float4 w, inout float3 p, inout float3 n, inout float3 t)
{
    float4 a = UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdA), b = UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdB), c = UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdC);
    float3x4 m = OwSkinAt(idx, w, a.xy, a.z); if (b.w > 0.003) { float3x4 o = OwSkinAt(idx, w, c.xy, c.z); m = m + (o - m) * b.w; }
    // Turning a head must not depend on the clip that plays: rotate around the live neck.
    float3 pivot = mul(m, float4(_HeadPivot.xyz, 1)); p = mul(m, float4(p, 1)); n = mul((float3x3)m, n); t = mul((float3x3)m, t);
    float sy, cy, sx, cx; sincos(b.x * idx.w, sy, cy); sincos(b.y * idx.w, sx, cx);
    #define OW_TURN(v) { float3 q = v; q = float3(q.x, q.y * cx - q.z * sx, q.y * sx + q.z * cx); v = float3(q.x * cy + q.z * sy, q.y, q.z * cy - q.x * sy); }
    float3 r = p - pivot; OW_TURN(r) p = pivot + r; OW_TURN(n) OW_TURN(t)
}
#endif

struct Attributes
{
    float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; half4 color : COLOR;
#if defined(OW_CROWD)
    float4 boneIndex : TEXCOORD2; float4 boneWeight : TEXCOORD3;
#endif
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct Varyings
{
    float4 positionCS : SV_POSITION;
    float4 uv : TEXCOORD0;              // xy base uv, z shell height 0..1, w live fur length
    float3 positionWS : TEXCOORD1; half3 normalWS : TEXCOORD2; half4 tangentWS : TEXCOORD3; half4 color : TEXCOORD4; float3 positionOS : TEXCOORD5;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

#if defined(OW_FUR)
float OwShell() { return _ShellIndex / max(_ShellCount - 1, 1); }
// Strands lean with the lag of the body, hang a little, and stir. Their length never changes, so nothing stretches at speed.
float3 OwFurOffset(float3 p, float3 n, half4 color, float h)
{
    float len = _FurLength * color.r; float t = _Time.y;
    float3 wind = float3(sin(t * 1.3 + p.x * 2.1 + p.y * 1.7), 0.25 * sin(t * 1.9 + p.z * 3.1), cos(t * 1.1 + p.z * 2.3 + p.y)) * _FurBend.w;
    float3 bend = _FurBend.xyz * 9 + wind + float3(0, -0.55 - 0.5 * _Wetness - 0.35 * color.b * _Matting, 0); bend -= n * min(0, dot(bend, n) + 0.55);
    return normalize(n + bend * h) * (len * h * lerp(1, 0.72, color.b * _Matting));
}
#endif

void OwPositions(inout Attributes i, out float3 positionWS, out float3 normalWS, out half4 tangentWS, float shell, inout float4 extra)
{
#if defined(OW_CROWD)
    OwCrowdSkin(i.boneIndex, i.boneWeight, i.positionOS.xyz, i.normalOS, i.tangentOS.xyz);
#endif
    positionWS = TransformObjectToWorld(i.positionOS.xyz); normalWS = TransformObjectToWorldNormal(i.normalOS); tangentWS = half4(TransformObjectToWorldDir(i.tangentOS.xyz), i.tangentOS.w * GetOddNegativeScale());
#if defined(OW_FUR)
    positionWS += OwFurOffset(positionWS, normalWS, i.color, shell); extra.z = shell; extra.w = _FurLength * i.color.r;
#endif
}

Varyings OwVertex(Attributes i)
{
    Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float shell = 0;
#if defined(OW_FUR)
    shell = OwShell();
#endif
#if defined(OW_FUR)
    i.color.r = lerp(i.color.r, i.color.a, _FurNew);
#endif
    o.positionOS = i.positionOS.xyz; o.color = i.color; float3 n;
    OwPositions(i, o.positionWS, n, o.tangentWS, shell, o.uv); o.normalWS = n; o.uv.xy = TRANSFORM_TEX(i.uv, _BaseMap); o.positionCS = TransformWorldToHClip(o.positionWS); return o;
}

// ------------------------------------------------------------------ strands
#if defined(OW_FUR)
// Returns how tall the fur is at this point (0..1). Two layers: guard hairs, and undercoat that fills the gaps between them.
float OwStrand(float2 uv, float mat, out float tone)
{
    // Matted fur pulls towards the middle of its clump, so the strands lean together and leave skin between clumps.
    float2 cu = uv * _FurDensity * 0.085, ci = floor(cu); float best = 9; float2 to = 0; float clump = 0;
    [unroll] for (int y = -1; y <= 1; y++) [unroll] for (int x = -1; x <= 1; x++)
    { float2 g = ci + float2(x, y), h = OwHash22(g), d = g + 0.15 + h * 0.7 - cu; float l = dot(d, d); if (l < best) { best = l; to = d; clump = h.x; } }
    float edge = saturate(sqrt(best) * 1.5), h01 = OwShell(); float2 p = uv * _FurDensity; p -= to / 0.085 * mat * 0.62 * h01 * h01;
    float2 id = floor(p), f = frac(p) - 0.5, r = OwHash22(id); f += (r - 0.5) * 0.55;
    float body = 1 - smoothstep(0.10, 0.62, length(f)), height = lerp(0.62, 1.0, r.y) * (0.35 + 0.65 * body);
    float2 p2 = uv * _FurDensity * 1.83 + 17.3; float2 r2 = OwHash22(floor(p2)); float under = (1 - smoothstep(0.1, 0.72, length(frac(p2) - 0.5))) * lerp(0.35, 0.62, r2.x);
    tone = lerp(r2.y, r.x, step(under, height)) * 0.7 + clump * 0.3; height = max(height, under);
    // Below a pixel the strands average out; without this the fur would sparkle in the distance.
    float px = max(length(ddx(uv)), length(ddy(uv))) * _FurDensity; float soft = smoothstep(0.45, 1.6, px); height = lerp(height, 0.60, soft); tone = lerp(tone, 0.5, soft);
    return height * lerp(1, 1 - 0.75 * edge * edge, mat);
}
#endif

void OwClipSurface(Varyings i)
{
#if defined(OW_FUR)
    if (_ShellIndex > 0.5) { clip(i.uv.w - 0.0015); float tone; float mat = saturate(i.color.b * _Matting); clip(OwStrand(i.uv.xy, mat, tone) - i.uv.z * 0.98); }
#elif defined(_ALPHATEST_ON)
    clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).a - _Cutoff);
#endif
}

// ------------------------------------------------------------------ cracks
// Voronoi edges with a wandering hand. Only near the seeds of damage until the amount is high.
float OwCrackReach(float2 uv, float3 pOS, float amount)
{
    float seed = OwNoise(uv * _CrackScale * 0.33 + 3.7); if (_CrackAt.w > 0) seed = lerp(seed, 1, saturate(1 - distance(pOS, _CrackAt.xyz) / _CrackAt.w));
    return smoothstep(1 - amount, 1 - amount + 0.22, seed + amount * 0.12);
}
float OwCrackField(float2 uv, float3 pOS, float amount, out float dust)
{
    float2 q = uv * _CrackScale; q += (float2(OwNoise(q * 1.7), OwNoise(q * 1.7 + 9.1)) - 0.5) * 0.7; float2 b = floor(q), f = q - b; float a1 = 8; float2 mr = 0, mg = 0; int x, y;
#if defined(_OW_LEAN)
    // Most of a body is whole. The weakest phone looks for cracks only where there may be one; the edges are smoothed from the cells, because nothing may be derived behind a branch.
    float2 cell = float2(length(ddx(q)), length(ddy(q))); float reach = OwCrackReach(uv, pOS, amount); dust = 0; UNITY_BRANCH if (reach <= 0) return 0;
#endif
    [unroll] for (y = -1; y <= 1; y++) [unroll] for (x = -1; x <= 1; x++) { float2 g = float2(x, y), r = g + OwHash22(b + g) - f; float d = dot(r, r); if (d < a1) { a1 = d; mr = r; mg = g; } }
    float e = 8; [unroll] for (y = -2; y <= 2; y++) [unroll] for (x = -2; x <= 2; x++) { float2 g = mg + float2(x, y), r = g + OwHash22(b + g) - f; if (dot(mr - r, mr - r) > 1e-5) e = min(e, dot(0.5 * (mr + r), normalize(r - mr))); }
#if defined(_OW_LEAN)
    #define OW_EDGE ((cell.x + cell.y) * 0.64) // what fwidth gives on the average of all directions
#else
    #define OW_EDGE fwidth(e)
    float reach = OwCrackReach(uv, pOS, amount);
#endif
    float width = lerp(0.010, 0.045, reach) * lerp(0.6, 1.5, OwNoise(uv * _CrackScale * 4)), aa = max(OW_EDGE, 1e-4);
    dust = reach * (1 - smoothstep(0, width * 7, e)) * 0.5; return reach * (1 - smoothstep(width - aa, width + aa, e));
}

half3 OwNormalMap(Varyings i, float2 uv)
{
    half3 n = normalize(i.normalWS), ts = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale), b = i.tangentWS.w * cross(n, i.tangentWS.xyz);
    return SafeNormalize(mul(ts, half3x3(i.tangentWS.xyz, b, n)));
}

// ------------------------------------------------------------------ forward
#if defined(OW_PASS_FORWARD)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

struct OwSurface { half3 albedo; half smoothness, metallic, occlusion, coat, thickness, rim; half3 normal; half3 coatNormal; half3 strandUp; };

// A lamp in the hand of whoever looks. It stands where the eye stands, so it fills every hollow, and at arm's length it is forty times as bright as across the hall: a face in it is a white hole.
// The eye does not see it like that, it closes. So from about four metres on a figure takes no more of it than it can show, and what turns away from him, sockets, cheeks, the side of a nose, falls off sooner. Walls keep the full glare.
#define OW_HAND_MOST 0.5
half OwHand(inout Light l, half3 v)
{
    half hand = smoothstep(0.80, 0.94, dot(l.direction, v)); half e = max(l.color.r, max(l.color.g, l.color.b)) * l.distanceAttenuation / OW_HAND_MOST;
    l.distanceAttenuation *= lerp(1, rsqrt(1 + min(e, 100) * min(e, 100)), hand); return hand;
}

half3 OwLit1(OwSurface s, BRDFData brdf, Light l, half3 v)
{
    half hand = OwHand(l, v);
    half atten = l.distanceAttenuation * l.shadowAttenuation; half nl = dot(s.normal, l.direction); half3 radiance = l.color * atten;
    // Wrapped light: red under skin, warm in thin porcelain, soft in fur.
    half3 w = _WrapColor.rgb * s.thickness; half3 diffuse = saturate((nl + w) / ((1 + w) * (1 + w))); diffuse *= lerp(1, (0.22 + 0.78 * saturate(nl)) * s.occlusion, hand);
    half3 c = brdf.diffuse * diffuse; half3 h = SafeNormalize(l.direction + v);
#if defined(OW_FUR)
    // Fibres shine across their length, and glow when the light is behind them. This is the outline you see before you see him.
    half th = dot(s.strandUp, h), aniso = pow(saturate(1 - th * th), 24) * 0.16 * saturate(nl * 0.6 + 0.4); half back = pow(saturate(dot(v, -l.direction)), 3) * pow(1 - saturate(dot(s.normal, v)), 2);
    c += (aniso * s.smoothness * 2.2 + back * 0.9) * _SheenColor.rgb * s.occlusion;
#else
    c += DirectBRDFSpecular(brdf, s.normal, l.direction, v) * brdf.specular * saturate(nl);
    half nv = saturate(dot(s.normal, v)); half fuzz = pow(1 - nv, 4); c += _SheenColor.rgb * fuzz * saturate(nl * 0.5 + 0.5) * (1 - s.metallic);
#endif
    if (s.coat > 0)
    {
        half rough = max(PerceptualSmoothnessToRoughness(_CoatSmoothness), 0.03), r2 = rough * rough; float nh = saturate(dot(s.coatNormal, h)), lh = saturate(dot(l.direction, h)); float d = nh * nh * (r2 - 1) + 1.00001;
        half f = 0.04 + 0.96 * Pow4(1 - lh) * (1 - lh); half spec = r2 / (d * d * max(0.1, lh * lh) * (rough * 4 + 2)); half cnl = saturate(dot(s.coatNormal, l.direction));
        return radiance * (c * (1 - f * s.coat) + min(spec, 90) * f * s.coat * cnl);
    }
    return radiance * c;
}

// The rows of ceiling panels, mirrored in glaze and glass. They go out with the same wave as the light itself.
half3 OwRows(uint zone, float3 p, float3 r, float blur)
{
    float y0 = floor((p.y + 0.02) / 5) * 5, up = max(r.y, 0.05), t = (y0 + 4.34 - p.y) / up; float2 hit = p.xz + r.xz * t; float2 cell = abs(frac(hit / 4 + 0.5) - 0.5) * 4; float b = 0.06 + blur * t * 0.6; float2 e = saturate((float2(0.62, 0.2) + b - cell) / (2 * b));
    OwPower pw = OwGetPower(zone, float3(hit.x, p.y, hit.y)); return e.x * e.y * (0.2 / (0.2 + b)) * saturate(1.3 - t * 0.06) * step(0.05, r.y) * pw.emiMain * pw.tint * 2.2;
}

half4 OwForward(Varyings i, bool front : SV_IsFrontFace) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy), mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv.xy);
#if defined(_ALPHATEST_ON)
    clip(tex.a - _Cutoff);
#endif
    uint zone = OwZoneIndex(-1); half rimOnly = _RimOnly, seed = 0;
#if defined(OW_CROWD)
    float4 ca = UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdA), cb = UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdB); zone = min((uint)max(ca.w, 0), OW_MAX_ZONES - 1); seed = cb.z; rimOnly = max(rimOnly, UNITY_ACCESS_INSTANCED_PROP(OwCrowd, _CrowdC).w);
#endif
    OwSurface s = (OwSurface)0; s.albedo = tex.rgb * _BaseColor.rgb; s.metallic = mask.r * _Metallic; s.smoothness = mask.a * _Smoothness; s.occlusion = lerp(1, mask.g, _OcclusionStrength); s.thickness = 1; s.strandUp = half3(0, 1, 0);
    s.occlusion *= _VertexAO > 1.5 ? i.color.r : _VertexAO > 0.5 ? i.color.g : 1; half3 nGeo = normalize(i.normalWS) * (front ? 1 : -1); s.normal = OwNormalMap(i, i.uv.xy) * (front ? 1 : -1); s.coatNormal = nGeo; float3 lightPos = i.positionWS;

#if defined(OW_FUR)
    float tone, h = i.uv.z, m = saturate(i.color.b * _Matting), height = OwStrand(i.uv.xy, m, tone); if (_ShellIndex > 0.5) { clip(i.uv.w - 0.0015); clip(height - h * 0.98); }
    half bare = 1 - smoothstep(0.02, 0.18, i.color.r); s.occlusion *= lerp(lerp(0.20, 1, h * h * 0.6 + h * 0.4), 1, bare);     // light does not reach the roots
    s.albedo *= lerp(0.80, 1.16, tone); half grime = saturate((mask.b * 0.8 + i.color.b * 0.4) * _Dirt * (0.55 + 0.45 * tone));
    s.albedo = lerp(s.albedo, s.albedo * half3(0.42, 0.36, 0.30) + half3(0.012, 0.010, 0.008), grime); s.albedo *= 1 - 0.35 * _Wetness * h;
    s.smoothness = lerp(s.smoothness, 0.55, _Wetness) * lerp(1, 0.45, grime); s.thickness = lerp(1, 0.4, bare); s.normal = SafeNormalize(lerp(s.normal, nGeo, 0.35));
    half3 along = SafeNormalize(half3(0, -1, 0) + nGeo * nGeo.y); s.strandUp = SafeNormalize(along + (tone - 0.5) * 0.7 * nGeo + _FurBend.xyz * 3); lightPos += nGeo * (i.uv.w * (1 - h) + 0.008);
#elif defined(OW_PORCELAIN)
    s.coat = _Coat; float dust = 0, crack = 0;
    UNITY_BRANCH if (_CrackAmount > 0.001)
    {
        crack = OwCrackField(i.uv.xy, i.positionOS, _CrackAmount, dust); float hgt = -crack; float3 px = ddx(i.positionWS), py = ddy(i.positionWS), r1 = cross(py, nGeo), r2 = cross(nGeo, px); float det = dot(px, r1);
        float3 g = sign(det) * (ddx_fine(hgt) * r1 + ddy_fine(hgt) * r2); half3 bent = SafeNormalize(abs(det) * nGeo - g * 0.0009 * _CrackDepth); s.normal = SafeNormalize(s.normal + (bent - nGeo)); s.coatNormal = SafeNormalize(s.coatNormal + (bent - nGeo) * 1.4);
        s.albedo = lerp(s.albedo, half3(0.045, 0.036, 0.030), crack * 0.92); s.albedo = lerp(s.albedo, s.albedo * half3(0.74, 0.68, 0.60), dust); s.coat *= 1 - crack; s.occlusion *= 1 - crack * 0.6; s.smoothness *= 1 - crack * 0.7;
    }
    // Handling: grey where people lifted it for thirty years, glaze worn off at the edges.
    half grime = saturate(mask.b * _Dirt); s.albedo = lerp(s.albedo, s.albedo * half3(0.60, 0.56, 0.50), grime * 0.8); s.coat *= 1 - grime * 0.55;
#elif defined(OW_CROWD)
    // One wardrobe, many people: shift the cloth a little per person.
    half3 grey = dot(s.albedo, half3(0.3, 0.59, 0.11)); half pick = frac(seed * 7.31); s.albedo = saturate(lerp(grey, s.albedo, lerp(0.65, 1.1, pick)) * lerp(half3(0.88, 0.94, 1.06), half3(1.08, 0.99, 0.90), frac(seed * 3.77)) * lerp(0.82, 1.1, frac(seed * 5.13)));
#endif
    s.coatNormal = SafeNormalize(lerp(s.coatNormal, s.normal, 0.25));

    InputData inputData = (InputData)0; inputData.positionWS = lightPos; inputData.positionCS = i.positionCS; inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS); inputData.normalWS = s.normal;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS); inputData.shadowMask = half4(1, 1, 1, 1); inputData.preExposureMultiplier = GetPreExposureMultiplier();
    SurfaceData sd = (SurfaceData)0; sd.albedo = s.albedo; sd.metallic = s.metallic; sd.smoothness = s.smoothness; sd.occlusion = s.occlusion; sd.alpha = 1; BRDFData brdf = InitializeBRDFData(sd, false, false);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(inputData, sd, false); half3 v = inputData.viewDirectionWS; half nv = saturate(dot(s.normal, v)), fres = Pow4(1 - nv);

    half3 trace = OwFill(s.normal) + OwBounce(i.positionWS, s.normal); // the same trace of light and the same light from the floor as the walls get
    half3 irradiance = OwAmbient(zone, s.normal) + trace; half3 r = reflect(-v, s.coat > 0 ? s.coatNormal : s.normal);
    half3 env = OwAmbient(zone, r) * 0.7 + trace * 0.5; half3 color = brdf.diffuse * irradiance * (1 + _WrapColor.rgb * s.thickness * 0.35);
#if defined(OW_FUR)
    color += _SheenColor.rgb * OwAmbient(zone, -v) * fres * 0.5 * s.occlusion;
#else
    color += env * (brdf.specular + brdf.grazingTerm * fres * (1 - s.metallic)) * lerp(0.35, 1, s.smoothness); color += _SheenColor.rgb * irradiance * fres * 0.4;
#endif
    if (s.coat > 0) { half cf = (0.04 + 0.96 * Pow4(1 - saturate(dot(s.coatNormal, v)))) * s.coat; color = color * (1 - cf) + (env + OwRows(zone, i.positionWS, r, 1 - _CoatSmoothness)) * cf; }
    color *= ao.indirectAmbientOcclusion * s.occlusion;

#if defined(_ADDITIONAL_LIGHTS)
    uint count = GetAdditionalLightsCount();
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++) { Light light = GetAdditionalLight(lightIndex, inputData, inputData.shadowMask, ao, true, false); color += OwLit1(s, brdf, light, v) * s.occlusion; }
    #endif
    LIGHT_LOOP_BEGIN(count)
        #if USE_CLUSTER_LIGHT_LOOP
        float range = _AdditionalLightsAttenuation[lightIndex].x;
        #else
        float range = _AdditionalLightsAttenuation[GetPerObjectLightIndex(lightIndex)].x;
        #endif
        float room = OwRoomOfLight(range, i.positionWS); if (room <= 0) continue;
        Light light = GetAdditionalLight(lightIndex, inputData, inputData.shadowMask, ao, true, false); light.distanceAttenuation *= room; color += OwLit1(s, brdf, light, v) * lerp(1, s.occlusion, 0.7);
    LIGHT_LOOP_END
#endif
    // Backlit figures: keep only what comes round the edge. No faces.
    color *= lerp(1, saturate(0.015 + fres * 1.6), saturate(rimOnly));
    // Below nought (Danny, seen from behind): so many times the light of the room comes round his edge, or he is a hole in the picture. In a black room it is nothing.
    color += irradiance * (s.albedo + 0.12) * (max(-rimOnly, 0) * (0.12 + 0.88 * fres) * s.occlusion);
    color += _EmissionColor.rgb * tex.rgb;
    color = BlendDistanceFog(color, i.positionCS); return half4(ClampExposed(inputData.preExposureMultiplier * color), 1);
}
#endif

// ------------------------------------------------------------------ shadow caster
#if defined(OW_PASS_SHADOW)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 _LightDirection; float3 _LightPosition;
struct ShadowVaryings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
ShadowVaryings OwShadowVertex(Attributes i)
{
    ShadowVaryings o = (ShadowVaryings)0; UNITY_SETUP_INSTANCE_ID(i); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); float3 p, n; half4 t; float4 extra = 0; float shell = 0;
#if defined(OW_FUR)
    shell = 0.55; i.color.r = lerp(i.color.r, i.color.a, _FurNew); // only the skin casts, swollen to the middle of the fur
#endif
    OwPositions(i, p, n, t, shell, extra);
#if _CASTING_PUNCTUAL_LIGHT_SHADOW
    float3 l = normalize(_LightPosition - p);
#else
    float3 l = _LightDirection;
#endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l))); return o;
}
half4 OwShadowFragment(ShadowVaryings i) : SV_Target
{
#if defined(_ALPHATEST_ON)
    clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff);
#endif
    return 0;
}
#endif

// ------------------------------------------------------------------ depth and depth + normals
#if defined(OW_PASS_DEPTH)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
half OwDepthFragment(Varyings i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); OwClipSurface(i); return i.positionCS.z; }
void OwDepthNormalsFragment(Varyings i, bool front : SV_IsFrontFace, out half4 outNormal : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); OwClipSurface(i);
    outNormal = half4(PackNormalWSToTexture(OwNormalMap(i, i.uv.xy) * (front ? 1 : -1)), 0);
#if defined(_WRITE_SMOOTHNESS)
    outNormal.a = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv.xy).a * _Smoothness;
#endif
#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}
#endif
#endif
