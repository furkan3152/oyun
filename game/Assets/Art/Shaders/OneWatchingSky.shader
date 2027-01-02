Shader "OneWatching/Sky"
{
    // What stands behind everything else out of doors. Gives no light, has no distance, and is seen from the forecourt, from the roof, through the front doors and through the glass roof:
    // a gap in any other wall stays black, because a look from inside has to pass one of the two openings.
    Properties { _Mast("Mast: degrees right of straight out, height in degrees", Vector) = (5, 3.4, 0, 0) }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+490" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            Name "ForwardSky" Tags { "LightMode" = "UniversalForward" }
            Cull Off ZWrite Off ZTest LEqual
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _EXPOSURE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "OwZones.hlsl"
            #include "OwSky.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Mast;
            CBUFFER_END
            // openings of the building, in the places of the game: south is minus z
            static const float DOOR_Z = -24.0, DOOR_X = 6.7, DOOR_TOP = 3.1, GLASS_Y = 10.5, GLASS_X = 9.05, GLASS_Z = 5.05, ROOF_Y = 13.0;
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 way : TEXCOORD0; };
            Varyings Vert(Attributes i)
            {
                // it goes where the eye goes, and it lies on the far plane however near that is
                Varyings o; o.way = i.positionOS.xyz; o.positionCS = TransformWorldToHClip(GetCameraPositionWS() + i.positionOS.xyz);
                #if UNITY_REVERSED_Z
                o.positionCS.z = o.positionCS.w * 1e-6;
                #else
                o.positionCS.z = o.positionCS.w * 0.999999;
                #endif
                return o;
            }
            bool Seen(float3 eye, float3 d)
            {
                if (eye.z < DOOR_Z || eye.y > ROOF_Y) return true;
                if (d.z < -1e-4) { float3 p = eye + d * ((DOOR_Z - eye.z) / d.z); if (abs(p.x) < DOOR_X && p.y > -0.1 && p.y < DOOR_TOP) return true; }
                if (d.y > 1e-4 && eye.y < GLASS_Y) { float3 p = eye + d * ((GLASS_Y - eye.y) / d.y); if (abs(p.x) < GLASS_X && abs(p.z) < GLASS_Z) return true; }
                return false;
            }
            // Roofs and bare trees, a long way off: how high they stand in this direction, as the tangent of an angle.
            float Outline(float a)
            {
                float h = 0.010 + 0.016 * OwNoise(float2(a * 3.1 + 40, 3.7)) + 0.006 * OwNoise(float2(a * 17 + 90, 9.1)), wood = smoothstep(0.42, 0.62, OwNoise(float2(a * 2.3 + 11, 21.3)));
                h += wood * (0.008 * OwNoise(float2(a * 61 + 300, 5.5)) + 0.010 * OwNoise(float2(a * 230 + 900, 1.5)));
                float cell = a * 21, q = frac(cell), r = OwHash(float2(floor(cell), 7)), roof = 0.013 + 0.010 * OwHash(float2(floor(cell), 19)) + 0.007 * saturate(1 - abs(q - 0.5) * 2.6);
                return max(h, r > 0.68 && abs(q - 0.5) < 0.40 ? roof : 0);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.way); if (!Seen(GetCameraPositionWS(), d)) return half4(0, 0, 0, 1);
                half3 c = OwSkyPlain(d); float time = _OwParams.y, up = max(d.y, 0);
                // thin cloud, drawn long by the wind. What is below lights it from below
                float2 q = d.xz / (up + 0.16); float f = 0, w = 0.5; q = float2(q.x * 0.55 + q.y * 0.20, q.y * 1.25) + float2(time * 0.004, 7); float2 bend = float2(OwNoise(q * 0.7 + 31), OwNoise(q * 0.7 + 77)) * 1.1;
                [unroll] for (int k = 0; k < 4; k++) { f += w * OwNoise(q + bend); q = q * 2.07 + 13.1; w *= 0.5; }
                float cover = smoothstep(0.40, 0.72, f) * _OwSkyTop.w; c = lerp(c, c * 1.35 + _OwSkyEdge.rgb * (0.55 * exp(-up * 1.6)), cover);
                float a = atan2(-d.x, -d.z), e = d.y * rsqrt(max(1 - d.y * d.y, 1e-4)), px = max(fwidth(e), 2e-4); // right of straight out is plus
                // the mast: one thin line, two thinner ones that hold it, and the lamp that says to nobody that it is there
                float am = radians(_Mast.x), top = tan(radians(_Mast.y)), x = a - am, thin = 0.0007; float body = saturate((thin + px * 0.5 - abs(x)) / px) * step(e, top) * saturate(thin * 2 / px + 0.35);
                float rope = abs(abs(x) - (top - e) * 0.42); body = max(body, saturate(1 - rope / px) * 0.28 * step(e, top)); c *= 1 - body * 0.9;
                float breath = 0.5 + 0.5 * sin(time * 1.75), lamp = _OwSkyTown.w * (0.06 + 0.94 * breath * breath * breath), far = length(float2(x, e - top)), dot_ = max(0.0011, px * 0.9);
                c += half3(1.0, 0.055, 0.02) * (lamp * (exp(-far * far / (dot_ * dot_)) + 0.035 * exp(-far / 0.006)));
                // ground and everything on it is black against all this
                float line_ = Outline(a), land = saturate((line_ - e) / px + 0.5); c = lerp(c, _OwSkyEdge.rgb * _OwSkyRise.w, land);
                return half4(ClampExposed(GetPreExposureMultiplier() * c), 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
