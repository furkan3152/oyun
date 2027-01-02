Shader "OneWatching/Glass"
{
    // Clear glass: thin tint, grazing reflection of the room, highlights from real lights, dirt you only see in a beam.
    // Breath and smile are drawn in the glass plane (material properties _Breath, _Smile); cracks grow from _CrackOrigin.
    Properties
    {
        [MainColor] _BaseColor("Tint, alpha = body", Color) = (0.72,0.86,0.84,0.07)
        _Smoothness("Smoothness", Range(0,1)) = 0.95
        _Dirt("Dirt and fingerprints", Range(0,1)) = 0.35
        _ZoneId("Zone index (-1 per renderer)", Float) = -1
        _Breath("Breath: centre xyz (world), radius", Vector) = (0,0,0,0)
        _BreathAmount("Breath amount", Range(0,1)) = 0
        _Smile("Smile drawn in the breath", Range(0,1)) = 0
        _CrackOrigin("Crack origin (world), reach in metres", Vector) = (0,0,0,0)
        _CrackAmount("Crack amount", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardGlass"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex GlassVertex
            #pragma fragment GlassFragment
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "OwZones.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float4 _Breath, _CrackOrigin;
            half _Smoothness, _Dirt, _BreathAmount, _Smile, _CrackAmount;
            float _ZoneId;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };

            Varyings GlassVertex(Attributes i)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                return o;
            }

            // Two axes that lie in the pane, stable for walls and floors.
            void PaneAxes(float3 n, out float3 u, out float3 v)
            {
                float3 up = abs(n.y) > 0.7 ? float3(0, 0, 1) : float3(0, 1, 0);
                u = normalize(cross(up, n)); v = cross(n, u);
            }

            float Segment(float2 p, float2 a, float2 b) { float2 pa = p - a, ba = b - a; return length(pa - ba * saturate(dot(pa, ba) / max(dot(ba, ba), 1e-5))); }

            // Spokes that branch and wander, plus broken rings: how laminated glass gives way under a heavy step.
            float Cracks(float2 p, float amount, float reach)
            {
                float r = length(p), front = amount * reach;
                if (r > front + 0.05) return 0;
                float a = atan2(p.y, p.x), spokes = 11, line0 = 0;
                [unroll] for (int k = 0; k < 2; k++)
                {
                    float n = spokes * (k + 1), id = floor(a / TWO_PI * n + 0.5);
                    float wander = (OwNoise(float2(r * 3.1 + id * 17.0, id * 5.3)) - 0.5) * (0.55 + 0.5 * r);
                    float ca = id / n * TWO_PI + (OwHash(float2(id, k * 9.7)) - 0.5) * 0.35, d = abs(sin(a - ca)) * r + 0.0;
                    d = abs(d - abs(wander) * 0.16);
                    float len = front * (0.45 + 0.55 * OwHash(float2(id * 3.7, k + 2.0)));
                    float start = k == 0 ? 0 : front * 0.3;
                    float w = 0.0022 + 0.002 * (1 - r / max(len, 0.01));
                    line0 = max(line0, (1 - smoothstep(w, w + fwidth(r) + 0.0015, d)) * step(r, len) * step(start, r));
                }
                float ring = abs(frac(r * 2.3 + (OwNoise(p * 2.2) - 0.5) * 0.9) - 0.5), keep = step(0.55, OwNoise(p * 1.7 + 3.0));
                line0 = max(line0, (1 - smoothstep(0.004, 0.012 + fwidth(r) * 2.3, ring)) * keep * step(r, front * 0.6));
                return line0;
            }

            half4 GlassFragment(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half3 v = GetWorldSpaceNormalizeViewDir(i.positionWS), n0 = normalize(i.normalWS);
                half3 n = IS_FRONT_VFACE(face, n0, -n0);
                uint zone = OwZoneIndex(_ZoneId);
                float3 ax, ay; PaneAxes(n0, ax, ay); float2 q = float2(dot(i.positionWS, ax), dot(i.positionWS, ay));

                // Fingerprints, long tired streaks of the wiper, dust that settles in clouds. Only the thick places count: between them the glass is clean, or the faces behind it are lost.
                half smudge = OwSoft(q * 5.3) * OwSoft(q * 1.3 + 4), cloud = OwSoft(q * 0.7 + 2.7), streak = OwSoft(float2(q.x * 0.9 + q.y * 0.35, q.y * 11 - q.x * 2)) * OwSoft(q * float2(0.8, 2.1) + 9);
                half3 thick = max(0, half3(cloud - 0.45, streak - 0.18, smudge - 0.22));
                half dirt = _Dirt * (0.20 * thick.x * thick.x + 0.10 * thick.y * cloud + 0.55 * thick.z * thick.z);

                // Breath
                float2 b = q - float2(dot(_Breath.xyz, ax), dot(_Breath.xyz, ay)); float br = max(_Breath.w, 0.001);
                half breath = _BreathAmount * smoothstep(br, br * 0.35, length(b) + (OwNoise(q * 14) - 0.5) * br * 0.35);
                if (_Smile > 0)
                {
                    float2 s = b / br; float t = _Smile * 3; float dSmile = 1e3;
                    if (t > 0) dSmile = min(dSmile, Segment(s, float2(-0.22, 0.16), float2(-0.22, 0.16 - 0.14 * saturate(t))));
                    if (t > 1) dSmile = min(dSmile, Segment(s, float2(0.22, 0.17), float2(0.22, 0.17 - 0.14 * saturate(t - 1))));
                    if (t > 2) { float a = atan2(s.y + 0.02, s.x); float end = lerp(-PI, 0, saturate(t - 2)); if (a < end && a > -PI * 0.99) dSmile = min(dSmile, abs(length(s + float2(0, 0.02)) - 0.42 + 0.05 * abs(s.x))); }
                    breath *= smoothstep(0.035, 0.06, dSmile + (OwNoise(q * 40) - 0.5) * 0.015);
                }

                float2 cq = q - float2(dot(_CrackOrigin.xyz, ax), dot(_CrackOrigin.xyz, ay));
                half crack = _CrackAmount > 0 ? Cracks(cq, _CrackAmount, max(_CrackOrigin.w, 0.01)) : 0;

                half fres = 0.04 + 0.96 * pow(1 - saturate(dot(n, v)), 5);
                half3 r = reflect(-v, n), amb = OwAmbient(zone, r), body = OwAmbient(zone, n);
                half mist = saturate(breath * 0.85 + crack * 1.1), scatter = saturate(dirt + mist);
                half3 color = amb * fres * 0.8 + body * (dirt * 0.3 + mist * 0.55 + _BaseColor.a * _BaseColor.rgb);

            #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                half gloss = exp2(10 * _Smoothness + 1);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, inputData.positionWS, half4(1, 1, 1, 1), false);
                    #if USE_CLUSTER_LIGHT_LOOP
                    half room = OwRoomOfLight(_AdditionalLightsAttenuation[lightIndex].x, i.positionWS);
                    #else
                    half room = 1;
                    #endif
                    half3 c = min(l.color * l.distanceAttenuation * room, 4);
                    half3 h = SafeNormalize(l.direction + v); half toLamp = saturate(dot(-l.direction, v));
                    color += c * (min(pow(saturate(abs(dot(n, h))), gloss) * gloss * 0.02, 6) * (0.2 + fres) + mist * (0.18 + 0.5 * pow(toLamp, 6)) + dirt * (0.03 + 0.3 * pow(toLamp, 20)));   // breath takes every light, dust only the one behind it
                LIGHT_LOOP_END
            #endif
                half alpha = saturate(_BaseColor.a + fres * 0.5 + scatter * 0.75);
                color = BlendDistanceFogColor(color, i.positionCS, unity_FogColor.rgb * alpha);
                // A lamp that stands in the pane would be a number without end, and the glow carries it over a third of the picture.
                float3 seen = GetPreExposureMultiplier() * (float3)color; uint3 e = asuint(seen) & 0x7f800000u; seen = e.x == 0x7f800000u || e.y == 0x7f800000u || e.z == 0x7f800000u ? 0 : min(seen, 2);
                return half4(seen, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
