#ifndef OW_LIT_INCLUDED
#define OW_LIT_INCLUDED
// Shared body of OneWatching/World and OneWatching/Terrazzo.
// Colour = albedo * (main * k_main * tint + emergency * k_emer) + real-time lights + emission.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceData.hlsl"
#include "OwZones.hlsl"
#include "OwSky.hlsl"

CBUFFER_START(UnityPerMaterial)
float4 _BaseMap_ST;
float4 _LmST;           // lightmap uv scale and offset (one atlas per zone is 1,1,0,0)
float4 _LmDecode;       // x main scale, y emergency scale, z exponent, w 1 = RGBM (alpha is the multiplier)
half4 _BaseColor;
half4 _EmissionColor;
float4 _PanelGrid;      // terrazzo: xy spacing, zw half size of the ceiling panels
float4 _PanelOrigin;    // terrazzo: xy one panel centre, z ceiling height, w gain
float4 _PanelHole;      // terrazzo: min xz, max xz of the hole in the ceiling (atrium)
float4 _ZoneRect;       // terrazzo: min xz, max xz of the zone
half _Cutoff;
half _Smoothness;
half _Metallic;
half _BumpScale;
half _OcclusionStrength;
half _Macro;            // breaks up tiling with large soft stains
half _VertexAO;         // props: vertex colour is baked occlusion
half _Detail;           // props: strength of _DetailMap on uv1, metres (R smoothness, G dirt, B scratches)
half _Through;          // paper and cloth: share of a lamp behind it that comes out in front, with the shadows of what stands between
half _EmissionLayer;    // 0 follows main, 1 follows emergency, 2 always on
float _ZoneId;          // -1: use the per-renderer value
CBUFFER_END

TEXTURE2D(_BaseMap);     SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap);     SAMPLER(sampler_BumpMap);
TEXTURE2D(_MaskMap);     SAMPLER(sampler_MaskMap);     // G occlusion, B height, A smoothness
TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);

void OwClip(half alpha)
{
#if defined(_ALPHATEST_ON)
    clip(alpha - _Cutoff);
#endif
}

half3 OwNormalTS(float2 uv) { return UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale); }

half3 OwNormalWS(half3 nTS, half3 n, half4 t)
{
    half3 b = t.w * cross(n, t.xyz);
    return SafeNormalize(mul(nTS, half3x3(t.xyz, b, n)));
}

// ------------------------------------------------------------------ forward
#if defined(OW_PASS_FORWARD)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SampleScreenSpaceReflection.hlsl"

TEXTURE2D(_LmMain); SAMPLER(sampler_LmMain);
TEXTURE2D(_LmEmer); SAMPLER(sampler_LmEmer);
TEXTURE2D(_DetailMap); SAMPLER(sampler_DetailMap);

struct Attributes
{
    float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0; float2 uv1 : TEXCOORD1; half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct Varyings
{
    float4 positionCS : SV_POSITION;
    float4 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; half3 normalWS : TEXCOORD2; half4 tangentWS : TEXCOORD3; half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

Varyings ForwardVertex(Attributes i)
{
    Varyings o = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
    VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
    o.positionCS = p.positionCS; o.positionWS = p.positionWS;
    o.normalWS = n.normalWS; o.tangentWS = half4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale());
    o.uv = float4(TRANSFORM_TEX(i.uv, _BaseMap), i.uv1 * _LmST.xy + _LmST.zw); o.color = i.color;
    return o;
}

#define OW_WAX 0.12
// The torch is known by its range, 17.03 m (Player/Torch.cs, Reach): no lamp of the plan has it. NEAR in square metres: how early it stops getting brighter.
#define OW_TORCH 0.0034480
#define OW_TORCH_NEAR 15
// _OW_LEAN is on for the weakest phones only (SettingsService) and is left out of the computer versions (Editor/ShaderDiet). It drops what nobody misses on 576 lines and
// never light: the finer half of the wear, the detail map of small things, and in the floor all but the first lenses. Without the word every line is as it was.
#if defined(_OW_LEAN)
#define OW_WAX_LENSES 6
#else
#define OW_WAX_LENSES OW_MAX_LIT
#endif
half3 OwDecode(half4 c, float scale)
{
    float3 v = pow(max(c.rgb, 0), _LmDecode.z);
    return v * lerp(1.0, c.a, _LmDecode.w) * scale;
}

// The panels of the ceiling, seen in the polished floor. They go out with the same wave as the light itself.
half3 OwCeilingReflection(uint zone, float3 p, float3 r, half roughness)
{
#if defined(OW_TERRAZZO)
    float up = max(r.y, 0.02), t = (_PanelOrigin.z - p.y) / up;
    float2 hit = p.xz + r.xz * t;
    float2 grid = max(_PanelGrid.xy, 0.1), cell = abs(frac((hit - _PanelOrigin.xy) / grid + 0.5) - 0.5) * grid;
    float blur = 0.03 + roughness * t * 0.55;
    float2 edge = saturate((_PanelGrid.zw + blur - cell) / (2 * blur));
    float energy = (_PanelGrid.z * _PanelGrid.w) / ((_PanelGrid.z + blur * 0.5) * (_PanelGrid.w + blur * 0.5));
    float inside = all(hit > _ZoneRect.xy) && all(hit < _ZoneRect.zw) && !(all(hit > _PanelHole.xy) && all(hit < _PanelHole.zw)) ? 1 : 0;
    float k = edge.x * edge.x * edge.y * edge.y * energy * inside * saturate(1.4 - t * 0.045) * step(0.02, r.y);
    OwPower pw = OwGetPower(zone, float3(hit.x, p.y, hit.y));
    return k * pw.emiMain * pw.tint * _PanelOrigin.w;
#else
    return 0;
#endif
}

half4 ForwardFragment(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy);
    OwClip(tex.a * _BaseColor.a);
    half4 mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv.xy);
    uint zone = OwZoneIndex(_ZoneId);

    SurfaceData s = (SurfaceData)0;
    s.albedo = tex.rgb * _BaseColor.rgb; s.alpha = 1;
    s.metallic = _Metallic; s.smoothness = mask.a * _Smoothness;
#if defined(OW_TERRAZZO)
    s.smoothness = 1 - (1 - s.smoothness) * 0.62; // thirty years of wax
#endif
    s.occlusion = lerp(1, mask.g, _OcclusionStrength);
    half3 nGeo = normalize(i.normalWS) * IS_FRONT_VFACE(face, 1, -1); // cloth and paper are seen from both sides
    s.albedo *= lerp(half3(1, 1, 1), i.color.rgb, _VertexAO);
#if !defined(_OW_LIGHTMAPS) && !defined(_OW_LEAN)
    UNITY_BRANCH if (_Detail > 0)
    {
        half3 dt = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, i.uv.zw).rgb;
        s.smoothness = saturate(s.smoothness * (1 + (dt.r - 0.5) * _Detail) - dt.b * 0.25 * _Detail); s.albedo *= 1 - dt.g * 0.35 * _Detail;
    }
#endif

    // Large soft wear, projected on the dominant axis, so big tiled surfaces never look stamped.
    float3 an = abs(nGeo); float2 mp = an.y > 0.6 ? i.positionWS.xz : an.x > an.z ? i.positionWS.zy : i.positionWS.xy;
#if defined(_OW_LEAN)
    half wear = OwNoise(mp * 0.37) * 0.65 + 0.175; // the finer half at its mean
#else
    half wear = OwNoise(mp * 0.37) * 0.65 + OwNoise(mp * 1.9 + 7.3) * 0.35;
#endif
    s.albedo *= 1 + (wear - 0.5) * _Macro; s.smoothness = saturate(s.smoothness * (1 - (wear - 0.35) * _Macro * 1.2));

    InputData d = (InputData)0;
    d.positionWS = i.positionWS; d.positionCS = i.positionCS;
    d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
    d.normalWS = OwNormalWS(OwNormalTS(i.uv.xy), nGeo, i.tangentWS);
    d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
    d.shadowMask = half4(1, 1, 1, 1); d.preExposureMultiplier = GetPreExposureMultiplier();
#if defined(_DBUFFER)
    ApplyDecalToSurfaceData(i.positionCS, s, d, false);
#endif

    OwPower pw = OwGetPower(zone, i.positionWS);
    half3 irradiance;
#if defined(_OW_LIGHTMAPS)
    half3 lmMain = OwDecode(SAMPLE_TEXTURE2D(_LmMain, sampler_LmMain, i.uv.zw), _LmDecode.x);
    half3 lmEmer = OwDecode(SAMPLE_TEXTURE2D(_LmEmer, sampler_LmEmer, i.uv.zw), _LmDecode.y);
    // Steeper by lamplight: what is lit stays, what is not falls away.
    float lum = dot(lmMain, float3(0.2126, 0.7152, 0.0722)); lmMain *= pow(clamp(lum * 2.2, 0.02, 2.0), _OwNight.y - 1);
    // The emergency map holds green signs and candles. A sign tints two metres round itself; the candles also burn as lamps, the map gives them a second bounce.
    float green = max(0, lmEmer.g - max(lmEmer.r, lmEmer.b)); float3 sign = float3(0.10, 1.0, 0.42) * min(green * green * 1.6 / (green + 0.45), 0.30);
    float3 flame = max(lmEmer - float3(0.12, 1, 0.45) * green, 0); flame *= saturate((flame.r - flame.b * 1.35) * 4 / (flame.r + 0.01)) * 0.6;
    // What is left of it at night has no colour: only the lamps that burn have one.
    lmMain = lerp(lmMain * pw.tint, dot(lmMain, float3(0.2126, 0.7152, 0.0722)) * float3(0.93, 0.98, 1.06), 0.8 * saturate((0.35 - pw.main) * 4));
    irradiance = lmMain * pw.main + (sign * 0.55 + flame) * pw.emer;
    // The trace of light in the dark follows the shape of the room: more where lamps would reach, less in corners.
    irradiance += OwFill(d.normalWS) * (0.35 + 1.0 * saturate(lum * 1.1)) + OwBounce(i.positionWS, d.normalWS);
    // The maps hold flat irradiance; a cheap half-lambert towards the ceiling gives the normal map something to do.
    irradiance *= saturate(1 + (d.normalWS.y - nGeo.y) * 0.45 + dot(d.normalWS - nGeo, d.viewDirectionWS) * 0.25);
#else
    irradiance = OwAmbient(zone, d.normalWS) + OwFill(d.normalWS) + OwBounce(i.positionWS, d.normalWS);
#endif

    BRDFData brdf = InitializeBRDFData(s, false, false);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(d, s, false);
    half nv = saturate(dot(d.normalWS, d.viewDirectionWS)); half fresnel = Pow4(1 - nv);
    half3 r = reflect(-d.viewDirectionWS, d.normalWS);

    // Indoors there is no sky to reflect: the average of what lights this point stands in for the room.
    half3 env = irradiance * 0.55 + OwCeilingReflection(zone, i.positionWS, r, brdf.roughness);
    UNITY_BRANCH if (nGeo.y > 0.5 && OwUnderSky(zone)) env = OwSkyMirror(r); // wet asphalt and puddles have the sky in them
    half4 ssr = GetScreenSpaceReflection(d.normalizedScreenSpaceUV, i.positionWS, brdf.perceptualRoughness);
    env = lerp(env, ssr.rgb * GetInvPreExposureMultiplier(), ssr.a);
    URP_LIGHT_ACCUM3 color = EnvironmentBRDF(brdf, irradiance, env, fresnel) * ao.indirectAmbientOcclusion;

    // Real-time lights: flashlight, lamps, screens. The pool that lights moving things is skipped, the maps already hold it.
#if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = d; // name used by the light loop macros
    uint count = GetAdditionalLightsCount();
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
    {
        Light light = GetAdditionalLight(lightIndex, inputData, d.shadowMask, ao, true, false);
        color += LightingPhysicallyBased(brdf, light, d.normalWS, d.viewDirectionWS, true, false);
    }
    #endif
    LIGHT_LOOP_BEGIN(count)
        #if USE_CLUSTER_LIGHT_LOOP
        float range = _AdditionalLightsAttenuation[lightIndex].x;
        #else
        float range = _AdditionalLightsAttenuation[GetPerObjectLightIndex(lightIndex)].x;
        #endif
        #if defined(_OW_LIGHTMAPS)
        if (abs(range - _OwParams.z) < 1e-6) continue;
        #endif
        float room = OwRoomOfLight(range, i.positionWS); if (room <= 0) continue;
        Light light = GetAdditionalLight(lightIndex, inputData, d.shadowMask, ao, true, false);
        UNITY_BRANCH if (abs(range - OW_TORCH) < 4e-6)
        {
            // The torch in his hand. By the plain law a wall at arm's length is a hundred times as bright as the end of the hall, and the picture has one exposure: paint, print and wood were a white hole. The eye closes instead. Far off as before, near it stays bright and can be read.
            #if USE_CLUSTER_LIGHT_LOOP
            float3 lamp = _AdditionalLightsPosition[lightIndex].xyz;
            #else
            float3 lamp = _AdditionalLightsPosition[GetPerObjectLightIndex(lightIndex)].xyz;
            #endif
            lamp -= i.positionWS; float q = dot(lamp, lamp); light.distanceAttenuation *= q / (q + OW_TORCH_NEAR);
        }
        else light.distanceAttenuation = min(light.distanceAttenuation, range > 0.0036 ? 1.6 : 6) * room; // the housing of a lamp is not lit by its own bulb
        color += LightingPhysicallyBased(brdf, light, d.normalWS, d.viewDirectionWS, true, false);
        UNITY_BRANCH if (_Through > 0) color += brdf.diffuse * light.color * (light.distanceAttenuation * light.shadowAttenuation * _Through * saturate(-dot(nGeo, light.direction)));
    LIGHT_LOOP_END
#endif

    // Every burning lens stands in the waxed floor a second time, drawn long towards the eye.
    UNITY_BRANCH if (nGeo.y > 0.8 && s.smoothness > 0.35 && _OwLitCount > 0.5)
    {
        float a = max(brdf.roughness, 0.02), a2 = a * a; float3 wax = 0; int n = (int)min(_OwLitCount, OW_WAX_LENSES);
        [loop] for (int k = 0; k < n; k++)
        {
            float3 l = _OwLit[k].xyz - i.positionWS; float q = dot(l, l); l *= rsqrt(q); uint z = (uint)_OwLitColor[k].w; float2 y = _OwBoxY[z].xy; float near = OwInside(_OwBox[z], i.positionWS.xz, 3.0); if (i.positionWS.y < y.x - 0.4 || near <= 0) continue;
            float3 h = normalize(l + d.viewDirectionWS); float nh = saturate(dot(d.normalWS, h)), nl = saturate(dot(d.normalWS, l)), vh = saturate(dot(d.viewDirectionWS, h)); float g = nh * nh * (a2 - 1) + 1; float dd = a2 / (g * g + 1e-6);
            wax += _OwLitColor[k].rgb * (near * dd * nl * (0.04 + 0.96 * Pow4(1 - vh) * (1 - vh)) / ((nl + nv + 0.1) * (1 + q)));
        }
        color += min(wax * OW_WAX, 3) * (1 - ssr.a * 0.6) * ao.indirectAmbientOcclusion;
    }

#if defined(_OW_LEAN)
    UNITY_BRANCH if (dot(_EmissionColor.rgb, 1) > 0) // most things do not glow: then neither the picture nor the lamps are asked
#endif
    {
    half3 emi = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv.xy).rgb * _EmissionColor.rgb;
    float ek = _EmissionLayer < 0.5 ? pw.emiMain : _EmissionLayer < 1.5 ? pw.emiEmer : 1;
    // A tube that was just cut keeps a faint green-white glow for a moment.
    float glow = _EmissionLayer < 0.5 ? 0.035 * exp(-_OwZoneTint[zone].w * 1.6) * (1 - saturate(ek)) : 0;
    UNITY_BRANCH if (_EmissionLayer < 0.5 && ek < 0.9 && dot(emi, 1) > 0.01) ek = max(ek, OwLit(i.positionWS));
    if (_EmissionLayer > 0.5 && _EmissionLayer < 1.5 && dot(emi, 1) < 0.1) ek = OwLit(i.positionWS) * 400; // the glass of a lamp head on its battery
    color += emi * (ek * (_EmissionLayer < 0.5 ? pw.tint : 1) + glow);
    }

    color = BlendDistanceFog(color, i.positionCS);
    return half4(ClampExposed(d.preExposureMultiplier * color), 1);
}
#endif

// ------------------------------------------------------------------ shadow caster
#if defined(OW_PASS_SHADOW)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 _LightDirection; float3 _LightPosition;
struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
Varyings ShadowVertex(Attributes i)
{
    Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(i);
    float3 p = TransformObjectToWorld(i.positionOS.xyz), n = TransformObjectToWorldNormal(i.normalOS);
#if _CASTING_PUNCTUAL_LIGHT_SHADOW
    float3 l = normalize(_LightPosition - p);
#else
    float3 l = _LightDirection;
#endif
    o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
    o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
    return o;
}
half4 ShadowFragment(Varyings i) : SV_Target
{
#if defined(_ALPHATEST_ON)
    OwClip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a * _BaseColor.a);
#endif
    return 0;
}
#endif

// ------------------------------------------------------------------ depth and depth + normals
#if defined(OW_PASS_DEPTH)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half3 normalWS : TEXCOORD1; half4 tangentWS : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
Varyings DepthVertex(Attributes i)
{
    Varyings o = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.positionCS = TransformObjectToHClip(i.positionOS.xyz); o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
    VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
    o.normalWS = n.normalWS; o.tangentWS = half4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale());
    return o;
}
half DepthFragment(Varyings i) : SV_Target
{
#if defined(_ALPHATEST_ON)
    OwClip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a * _BaseColor.a);
#endif
    return i.positionCS.z;
}
void DepthNormalsFragment(Varyings i, out half4 outNormal : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
#if defined(_ALPHATEST_ON)
    OwClip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a * _BaseColor.a);
#endif
    half3 n = OwNormalWS(OwNormalTS(i.uv), normalize(i.normalWS), i.tangentWS);
    outNormal = half4(PackNormalWSToTexture(n), 0);
#if defined(_WRITE_SMOOTHNESS)
    outNormal.a = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv).a * _Smoothness;
#endif
#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}
#endif

// ------------------------------------------------------------------ meta (only used if somebody bakes in the Editor)
#if defined(OW_PASS_META)
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UniversalMetaPass.hlsl"
half4 OwMetaFragment(Varyings i) : SV_Target
{
    half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
    OwClip(tex.a * _BaseColor.a);
    MetaInput m = (MetaInput)0;
    m.Albedo = tex.rgb * _BaseColor.rgb;
    m.Emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
    return UniversalFragmentMeta(i, m);
}
#endif
#endif
