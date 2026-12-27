Shader "OneWatching/Lens"
{
    // The front element of a camera lens. Almost invisible, until something bright stands in front of it.
    Properties
    {
        _Coating("Coating", Color) = (0.42,0.16,0.62,1)
        _Coating2("Coating at the edge", Color) = (0.10,0.45,0.30,1)
        _RecColor("REC ring seen in the glass", Color) = (1,0.05,0.03,1)
        _Rec("REC", Range(0,2)) = 0
        _Fog("Breath on the glass", Range(0,1)) = 0
        _BaseColor("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex LensVertex
            #pragma fragment LensFragment
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "../OwZones.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Coating, _Coating2, _RecColor, _BaseColor; half _Rec, _Fog;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; float2 uv : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Varyings LensVertex(Attributes i)
            {
                Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS); o.normalWS = TransformObjectToWorldNormal(i.normalOS); o.uv = i.uv; return o;
            }
            half4 LensFragment(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS; inputData.positionCS = i.positionCS; inputData.normalWS = normalize(i.normalWS); inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS); inputData.shadowMask = half4(1, 1, 1, 1); inputData.preExposureMultiplier = GetPreExposureMultiplier();
                half3 n = inputData.normalWS, v = inputData.viewDirectionWS; half nv = saturate(dot(n, v)), f = 0.03 + 0.97 * Pow4(1 - nv) * (1 - nv); half3 film = lerp(_Coating2.rgb, _Coating.rgb, nv);
                uint zone = OwZoneIndex(-1); float3 r = reflect(-v, n); half3 c = OwAmbient(zone, r) * (f + 0.10 * film);
                // A soft window high on the glass: the shape that makes an eye look at you.
                half win = smoothstep(0.55, 0.75, r.y) * smoothstep(0.35, 0.10, abs(dot(r, normalize(cross(v, float3(0, 1, 0)) + 1e-4)) + 0.35)); c += win * OwAmbient(zone, half3(0, 1, 0)) * (0.35 + film * 0.5);
                half haze = _Fog * (0.65 + 0.35 * OwNoise(i.uv * 60)), a = saturate(f * 0.5 + haze * 0.8); c += haze * OwAmbient(zone, n) * 0.6;
            #if defined(_ADDITIONAL_LIGHTS)
                AmbientOcclusionFactor ao; ao.indirectAmbientOcclusion = 1; ao.directAmbientOcclusion = 1; uint count = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++) { Light light = GetAdditionalLight(lightIndex, inputData, inputData.shadowMask, ao, true, false); half s = pow(saturate(dot(r, light.direction)), 900); c += light.color * light.distanceAttenuation * light.shadowAttenuation * s * 30 * (f + film * 0.25); }
                #endif
                LIGHT_LOOP_BEGIN(count)
                    Light light = GetAdditionalLight(lightIndex, inputData, inputData.shadowMask, ao, true, false); half rl = saturate(dot(r, light.direction)); half3 e = light.color * light.distanceAttenuation * light.shadowAttenuation;
                    // The front glint, and the coloured ghost of the glass behind it.
                    c += e * (pow(rl, 900) * 26 * (f + 0.04) + pow(saturate(dot(reflect(-v, normalize(lerp(n, v, 0.35))), light.direction)), 160) * 1.6 * film); c += e * haze * saturate(dot(n, light.direction)) * 0.4;
                LIGHT_LOOP_END
            #endif
                // The ring is behind the glass, so the edge of the dome carries it.
                c += _RecColor.rgb * _Rec * (0.10 + 0.9 * pow(1 - nv, 3)) * 0.8; c *= _BaseColor.rgb;
                c = BlendDistanceFog(c, i.positionCS); return half4(ClampExposed(inputData.preExposureMultiplier * c), a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
