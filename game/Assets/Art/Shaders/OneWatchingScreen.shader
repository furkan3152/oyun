Shader "OneWatching/Screen"
{
    // A picture tube, an LCD or a projection. Sub-pixels appear up close and resolve to the plain picture far away.
    Properties
    {
        [MainTexture] _MainTex("Picture", 2D) = "black" {}
        [HDR] _Gain("Gain", Color) = (1.6,1.6,1.7,1)
        [Enum(CRT,0,LCD,1,Projection,2,Mirror,3)] _Kind("Kind", Float) = 0
        _Lines("Lines", Float) = 240
        _On("On", Range(0,1)) = 1
        _Signal("Signal (0 = noise)", Range(0,1)) = 1
        _Curve("Tube curvature", Range(0,0.3)) = 0.08
        _Rec("Security camera look", Range(0,1)) = 0
        [Toggle] _Uv1("Picture on the second uv set", Float) = 0
        _ZoneId("Zone index (-1 per renderer)", Float) = -1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial)
    float4 _MainTex_ST;
    half4 _Gain;
    float _Kind, _Lines;
    half _On, _Signal, _Curve, _Rec;
    float _ZoneId, _Uv1;
    CBUFFER_END
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "ForwardScreen"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull] ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ScreenVertex
            #pragma fragment ScreenFragment
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "OwZones.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float2 uv1 : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; half3 normalWS : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Varyings ScreenVertex(Attributes i)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS); o.uv = _Uv1 > 0.5 ? i.uv1 : i.uv;
                return o;
            }
            half4 ScreenFragment(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv = i.uv; float time = _OwParams.y, calm = 1 - _OwParams.w;
                half3 v = GetWorldSpaceNormalizeViewDir(i.positionWS), n = normalize(i.normalWS);
                half fres = 0.04 + 0.96 * pow(1 - saturate(dot(n, v)), 5);
                half3 glassReflection = OwAmbient(OwZoneIndex(_ZoneId), reflect(-v, n)) * fres;
                half3 color;
                if (_Kind > 2.5)
                {
                    // Planar mirror: the reflected camera renders unmirrored, so the picture is read back flipped.
                    float2 s = GetNormalizedScreenSpaceUV(i.positionCS); s.x = 1 - s.x;
                    color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, s).rgb * half3(0.90, 0.94, 0.92) * _On;
                }
                else
                {
                    float2 c = uv - 0.5; bool crt = _Kind < 0.5;
                    if (crt) uv = 0.5 + c * (1 + dot(c, c) * _Curve * 2);
                    // Switching off: the picture collapses to a line, then to a dot.
                    float open = saturate(_On * 2 - 0.25), wide = saturate(_On * 4);
                    if (crt) uv = float2(0.5 + (uv.x - 0.5) / max(wide, 0.01), 0.5 + (uv.y - 0.5) / max(open, 0.004));
                    float inside = all(abs(uv - 0.5) < 0.5) ? 1 : 0;
                    float2 grid = float2(_Lines * 1.333, _Lines), px = uv * grid;
                    // Security feeds tear a little and drift; never a strobe.
                    float tear = _Rec * step(0.985, OwHash(float2(floor(uv.y * 24), floor(time * 6)))) * calm;
                    float2 suv = uv + float2(tear * 0.02, 0);
                    half3 pic = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, TRANSFORM_TEX(suv, _MainTex)).rgb;
                    half lum = dot(pic, half3(0.3, 0.59, 0.11)); pic = lerp(pic, lum * half3(0.86, 1.0, 0.92), _Rec * 0.8);
                    half noise = OwHash(floor(px) + floor(time * (calm > 0.5 ? 24 : 5)) * 17.3);
                    pic = lerp(lerp(0.12, noise * 0.55, 0.35 + 0.65 * calm), pic, _Signal) + (noise - 0.5) * _Rec * 0.07;
                    float2 fw = fwidth(px); float close = saturate(1.6 - max(fw.x, fw.y) * 2.2);
                    float scan = crt ? 0.72 + 0.28 * cos((px.y - 0.5) * TWO_PI) : 1;
                    float3 tri = crt ? saturate(1.35 - 2.6 * abs(frac(px.x + float3(0.333, 0, -0.333)) - 0.5)) : step(0.12, frac(px.x * 1)) * step(0.12, frac(px.y)) * saturate(2.2 - 6 * abs(frac(px.x) - float3(0.25, 0.5, 0.75)));
                    pic *= lerp(1, scan * tri * (crt ? 1.55 : 1.9), close * (_Kind < 1.5 ? 1 : 0));
                    pic *= 1 + 0.05 * _Rec * calm * sin((uv.y + time * 0.11) * TWO_PI);
                    half vignette = _Kind < 1.5 ? 1 - dot(c, c) * (crt ? 0.9 : 0.25) : saturate(1.15 - dot(c, c) * 1.1);
                    float punch = crt ? 1 + 6 * (1 - open) * step(0.02, _On) : _On;
                    color = pic * _Gain.rgb * vignette * inside * punch * step(0.02, _On) + (_Kind < 1.5 ? half3(0.004, 0.0045, 0.005) : 0);
                }
                color += _Kind < 1.5 ? glassReflection : 0;
                color = BlendDistanceFog(color, i.positionCS);
                return half4(ClampExposed(GetPreExposureMultiplier() * color), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Cull [_Cull] ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DV
            #pragma fragment DF
            #pragma multi_compile_instancing
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct V { float4 p : SV_POSITION; };
            V DV(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.p = TransformObjectToHClip(i.p.xyz); return o; }
            half DF(V i) : SV_Target { return i.p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            Cull [_Cull] ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DV
            #pragma fragment DF
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            struct A { float4 p : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct V { float4 p : SV_POSITION; half3 n : TEXCOORD0; };
            V DV(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.p = TransformObjectToHClip(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 DF(V i) : SV_Target { return half4(PackNormalWSToTexture(normalize(i.n)), 0); }
            ENDHLSL
        }
    }
    FallBack Off
}
