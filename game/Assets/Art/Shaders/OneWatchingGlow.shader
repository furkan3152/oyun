Shader "OneWatching/Glow"
{
    // The glare of a burning lens in dusty air. Hidden as soon as the lens is.
    Properties { [HDR] _Color("Colour", Color) = (1,0.8,0.5,1) _Shape("x size in metres, y cosine of the angle it is seen under", Vector) = (0.5,-2,0,0) _Aim("Direction of the lamp", Vector) = (0,-1,0,0) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+30" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "ForwardGlow" Tags { "LightMode" = "UniversalForward" }
            Blend One One ZWrite Off Cull Off ZTest Always
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _EXPOSURE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; float4 _Shape, _Aim;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float power : TEXCOORD1; };
            Varyings Vert(Attributes i)
            {
                Varyings o; float3 c = TransformObjectToWorld(i.positionOS.xyz), /* the lens: all four corners stand on it, and one mesh may have many */ eye = GetCameraPositionWS(), to = eye - c; float dist = length(to); to /= max(dist, 0.01);
                float3 at = c + to * min(0.10, dist * 0.3); float4 mid = TransformWorldToHClip(at); float free = 0;
                // how much of the lens is seen: nine looks into the depth picture
                [unroll] for (int k = 0; k < 9; k++)
                {
                    float a = k * 2.4, r = k == 0 ? 0 : 0.05; float3 q = at + (UNITY_MATRIX_V[0].xyz * cos(a) + UNITY_MATRIX_V[1].xyz * sin(a)) * r; float4 h = TransformWorldToHClip(q); float2 uv = (float2(h.x, h.y * _ProjectionParams.x) / max(h.w, 0.001)) * 0.5 + 0.5;
                    uv = clamp(uv, 0.001, 0.999); float raw = LOAD_TEXTURE2D_X_LOD(_CameraDepthTexture, uint2(uv * _ScaledScreenParams.xy), 0).r; free += LinearEyeDepth(raw, _ZBufferParams) > h.w - 0.12;
                }
                float seen = _Shape.y < -1.5 ? 1 : smoothstep(_Shape.y, lerp(_Shape.y, 1, 0.35), dot(normalize(_Aim.xyz), to));
                o.power = free / 9 * seen * saturate((dist - 0.4) * 1.2) * exp(-dist * 0.02); o.uv = i.uv; float size = _Shape.x * (1 + dist * 0.035);
                float3 p = at + (UNITY_MATRIX_V[0].xyz * i.uv.x + UNITY_MATRIX_V[1].xyz * i.uv.y) * size; o.positionCS = o.power > 0.002 ? TransformWorldToHClip(p) : float4(0, 0, -10, 1); return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv); float g = saturate(1 - d); g = g * g * g * g * 0.022 + exp(-d * 10) * 0.075 + exp(-d * 34) * 0.4; float3 c = _Color.rgb * g * i.power; c += (InterleavedGradientNoise(i.positionCS.xy, 3) - 0.5) / 255.0; return half4(max(c, 0) * saturate((1 - d) * 6) * GetPreExposureMultiplier(), 0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
