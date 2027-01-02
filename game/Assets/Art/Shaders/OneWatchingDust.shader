Shader "OneWatching/Dust"
{
    // Motes around the camera. All motion happens here: the mesh is static and wraps through a box that follows the eye.
    // They are only visible where there is light: in the flashlight beam or under working fixtures.
    Properties
    {
        _Box("Box size (m)", Float) = 7
        _Size("Mote size (m)", Float) = 0.0035
        _Strength("Strength", Range(0,4)) = 1
        _ZoneId("Zone index", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+30" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardDust"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _EXPOSURE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "OwZones.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Box, _Size, _Strength, _ZoneId;
            CBUFFER_END
            struct Attributes { float4 seed : POSITION; float2 corner : TEXCOORD0; };  // seed 0..1, w unused
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half3 color : TEXCOORD1; };
            Varyings Vert(Attributes i)
            {
                Varyings o = (Varyings)0; float t = _OwParams.y; float3 cam = GetCameraPositionWS(), s = i.seed.xyz;
                float3 drift = float3(sin(t * 0.21 + s.y * 40), -0.35 + 0.3 * sin(t * 0.13 + s.x * 31), cos(t * 0.17 + s.z * 37)) * 0.12 + float3(t * 0.012, -t * 0.02, 0);
                float3 p = cam + (frac(s + (drift - cam) / _Box) - 0.5) * _Box; float3 v = p - cam; float dist = length(v);
                float3 l = p - _OwFlashPos.xyz; float ld = max(length(l), 0.05);
                float beam = _OwFlashPos.w * smoothstep(_OwFlashDir.w - 0.03, lerp(_OwFlashDir.w, 1, 0.5), dot(l / ld, _OwFlashDir.xyz)) * min(3.0 / (0.6 + ld * ld * 0.35), 0.9); // never so bright that it glows: a mote close to the lamp was a white ball over the work
                float edge = smoothstep(0.45, 1.3, dist) * saturate(1 - dist / (_Box * 0.5));
                float twinkle = 0.55 + 0.45 * sin(t * (0.6 + s.x) + s.z * 60) * (1 - _OwParams.w);
                half3 room = OwAmbient(OwZoneIndex(_ZoneId), float3(0, 1, 0)) * 0.6;
                o.color = (beam * half3(1, 0.96, 0.88) + room) * (_Strength * edge * twinkle * 0.35) * GetPreExposureMultiplier();
                float size = _Size * (0.5 + 1.1 * frac(s.x * 91.7)); size = max(size, dist * 0.0011);
                float3 right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz;
                p += (right * i.corner.x + up * i.corner.y) * size;
                o.positionCS = dot(o.color, 1) < 0.0005 ? float4(2, 2, 2, 1) : TransformWorldToHClip(p); o.uv = i.corner;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { half a = saturate(1 - dot(i.uv, i.uv)); return half4(i.color * a * a, 0); }
            ENDHLSL
        }
    }
    FallBack Off
}
