Shader "OneWatching/Shaft"
{
    // Light you can see in the air: skylight, projector, spot. An additive volume that thins out at the rim, near surfaces and near the camera.
    // A lamp with real shadows throws them into its own beam as well: whoever walks through it cuts it.
    Properties
    {
        [HDR] _Color("Colour", Color) = (0.55,0.68,1,1)
        _Strength("Strength", Range(0,2)) = 0.25
        [Enum(Main,0,Emergency,1,Always,2)] _Layer("Follows", Float) = 1
        _Rim("Rim softness", Range(0.5,6)) = 2.2
        _SoftDepth("Fade near surfaces (m)", Float) = 0.8
        _DustScale("Dust scale", Float) = 1.1
        [Toggle] _Round("Cone of a lamp", Float) = 0
        _Steps("Steps through the air", Float) = 14
        _LightPos("Place of the lamp, w 1 = look for its shadow", Vector) = (0,0,0,0)
        _ZoneId("Zone index (-1 per renderer)", Float) = -1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+20" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardShaft"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Front
            ZTest Always
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "OwZones.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float _Strength, _Layer, _Rim, _SoftDepth, _DustScale, _ZoneId, _Round, _Steps; float4 _LightPos;
            CBUFFER_END
            // The mesh is a unit frustum: y 0 at the source, 1 at the end; uv1 = (top half size, bottom half size) in metres.
            struct Attributes { float4 positionOS : POSITION; float2 size : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; float3 cameraOS : TEXCOORD1; float3 positionWS : TEXCOORD2; float2 size : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Varyings Vert(Attributes i)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS);
                o.positionOS = i.positionOS.xyz; o.cameraOS = TransformWorldToObject(GetCameraPositionWS()); o.size = i.size;
                return o;
            }
            // What one ray gathers. jitter: where in its step this pixel begins.
            float3 March(Varyings i, float jitter)
            {
                float2 suv = GetNormalizedScreenSpaceUV(i.positionCS);
                float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
                // March the ray in object space with a few jittered steps; the volume is a box that widens towards the end.
                float3 ro = i.cameraOS, end = i.positionOS, d = end - ro; float eye = i.positionCS.w;
                float tMax = saturate((scene) / max(eye, 0.01));
                float3 inv = 1 / (abs(d) < 1e-5 ? 1e-5 : d); float wide = max(i.size.x, i.size.y);
                float3 a = (float3(-wide, 0, -wide) - ro) * inv, b = (float3(wide, 1, wide) - ro) * inv, lo = min(a, b), hi = max(a, b);
                float t0 = max(max(lo.x, lo.y), max(lo.z, 0)), t1 = min(min(hi.x, hi.y), min(hi.z, tMax));
                if (t1 <= t0) return 0;
                bool round = _Round > 0.5; float3 cam = GetCameraPositionWS(), dWS = i.positionWS - cam; float full = length(dWS);
                if (round)
                {
                    // the part of the ray inside the cone, so that no step is wasted beside it
                    float c = (i.size.y - i.size.x), h = i.size.x; float3 o = ro; float qa = dot(d.xz, d.xz) - c * c * d.y * d.y, qb = dot(o.xz, d.xz) - c * d.y * (h + c * o.y), qc = dot(o.xz, o.xz) - (h + c * o.y) * (h + c * o.y), disc = qb * qb - qa * qc;
                    if (disc <= 0 && qa > 0) return 0;
                    if (disc > 0 && abs(qa) > 1e-6) { float s = sqrt(disc), x0 = (-qb - s) / qa, x1 = (-qb + s) / qa; if (qa > 0) { t0 = max(t0, x0); t1 = min(t1, x1); } else { float n = min(x0, x1), f = max(x0, x1); if (qc > 0) { /* outside: one of the two sheets */ if (n > 0 && ro.y + d.y * n > -0.001) { t0 = max(t0, n); } else t0 = max(t0, f); } else { if (n > 0) t1 = min(t1, n); else if (f > 0) t1 = min(t1, f); } } }
                    if (t1 <= t0) return 0;
                }
                int light = -1;
                #if defined(_ADDITIONAL_LIGHTS)
                if (_LightPos.w > 0.5)
                {
                    [loop] for (int n = 0; n < 40; n++)
                    {
                        float3 lp = _AdditionalLightsPosition[n].xyz;
                        float3 e = lp - _LightPos.xyz; if (dot(e, e) < 1e-4) { light = n; break; }
                    }
                }
                #endif
                int STEPS = (int)clamp(_Steps, 6, 32); float dt = (t1 - t0) / STEPS, len = full * dt; float3 sum = 0;
                [loop] for (int k = 0; k < STEPS; k++)
                {
                    float t = t0 + (k + jitter) * dt; float3 p = ro + d * t, w = cam + dWS * t; float hs = max(lerp(i.size.x, i.size.y, p.y), 0.01); float rim;
                    if (round) { float r2 = dot(p.xz, p.xz) / (hs * hs); rim = smoothstep(1.0, 0.72, r2) * (0.45 + 0.55 * exp(-r2 * 3)); } else { float2 e = saturate(1 - abs(p.xz) / hs); rim = pow(e.x * e.y, 1 / _Rim) * saturate(p.y * 12); }
                    float2 wind = _OwParams.y * float2(0.05, 0.03); float dust = 0.35 + 0.65 * OwNoise(w.xz * _DustScale + w.y * 0.9 + wind) + 0.35 * (OwNoise(w.zy * _DustScale * 3.1 - wind * 1.7) - 0.5);
                    float3 s = rim * dust; if (round) { float y = p.y * 9; s *= 1 / (0.35 + y * y * 0.10) * saturate(1 - p.y * p.y * p.y); } else s *= lerp(1, 0.35, p.y);
                    #if defined(_ADDITIONAL_LIGHTS)
                    if (light >= 0)
                    {
                        #if defined(_ADDITIONAL_LIGHT_SHADOWS)
                        s *= SampleAdditionalLightRealtimeShadow(light, w, normalize(_LightPos.xyz - w));
                        #endif
                        #if defined(_LIGHT_COOKIES)
                        s *= SampleAdditionalLightCookie(light, w);
                        #endif
                    }
                    #endif
                    sum += s * saturate(full * t * 0.8) * saturate((tMax - t) * eye / max(_SoftDepth, 0.01));
                }
                uint zone = OwZoneIndex(_ZoneId); OwPower pw = OwGetPower(zone, i.positionWS);
                float power = _Layer < 0.5 ? pw.emiMain : _Layer < 1.5 ? pw.emiEmer : 1;
                float3 c = _Color.rgb * _Strength * power * (round ? sum * len * 0.22 : 1 - exp(-sum * len * 0.22));
                return c;
            }
            // Four neighbours begin a quarter of a step apart and share what they find: the beam is as smooth as with four times the steps, and no weave lies over the picture.
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 px = floor(i.positionCS.xy), cell = floor(px * 0.5), q = px - cell * 2; float turn = OwHash(cell + (floor(_OwParams.y * 24) % 64) * float2(5.3, 9.1));
                float3 c = March(i, (abs(q.x - q.y) < 0.5 ? q.x : 2 + q.y) * 0.25 + turn * 0.25);
                c += (0.5 - q.x) * ddx_fine(c); c += (0.5 - q.y) * ddy_fine(c);
                c += (OwHash(px * 1.31 + turn * 7) - 0.5) / 400.0;
                return half4(max(c, 0) * GetPreExposureMultiplier(), 0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
