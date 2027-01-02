Shader "OneWatching/Porcelain"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _BumpScale("Normal strength", Range(0,2)) = 1
        [NoScaleOffset] _MaskMap("Mask (R metallic, G occlusion, B dirt, A smoothness)", 2D) = "white" {}
        _Metallic("Metallic", Range(0,1)) = 1
        _Smoothness("Smoothness", Range(0,1)) = 0.62
        _OcclusionStrength("Occlusion", Range(0,1)) = 1
        [Enum(None,0,Green,1,Red,2)] _VertexAO("Vertex occlusion channel", Float) = 0
        _SheenColor("Fibre sheen", Color) = (0,0,0,1)
        _WrapColor("Light bleeding round the edge", Color) = (0.16,0.11,0.08,1)
        [HDR] _EmissionColor("Emission", Color) = (0,0,0,1)
        _RimOnly("Outline only", Range(0,1)) = 0
        [HideInInspector] _Cutoff("", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
        [Header(Glaze)]
        _Coat("Clear coat", Range(0,1)) = 0.8
        _CoatSmoothness("Clear coat smoothness", Range(0,1)) = 0.9
        _Dirt("Handling marks", Range(0,1)) = 0.6
        [Header(Cracks)]
        _CrackAmount("Amount", Range(0,1)) = 0.12
        _CrackScale("Cells across the uv square", Float) = 9
        _CrackDepth("Depth", Range(0,3)) = 1
        _CrackAt("Origin (object space), radius", Vector) = (0,0,0,0)
        [HideInInspector] _FurNew("", Float) = 0
        [HideInInspector] _FurBend("", Vector) = (0,0,0,0)
        [HideInInspector] _FurLength("", Float) = 0
        [HideInInspector] _FurDensity("", Float) = 1
        [HideInInspector] _ShellIndex("", Float) = 0
        [HideInInspector] _ShellCount("", Float) = 1
        [HideInInspector] _Matting("", Float) = 0
        [HideInInspector] _Wetness("", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "Queue" = "Geometry" }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull] ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex OwVertex
            #pragma fragment OwForward
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_fragment _ _OW_LEAN
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define OW_PORCELAIN
            #define OW_PASS_FORWARD
            #include "OwChar.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            Cull [_Cull] ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex OwShadowVertex
            #pragma fragment OwShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            #define OW_PORCELAIN
            #define OW_PASS_SHADOW
            #include "OwChar.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Cull [_Cull] ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex OwVertex
            #pragma fragment OwDepthFragment
            #pragma multi_compile_instancing
            #define OW_PORCELAIN
            #define OW_PASS_DEPTH
            #include "OwChar.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            Cull [_Cull] ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex OwVertex
            #pragma fragment OwDepthNormalsFragment
            #pragma multi_compile_fragment _ _WRITE_SMOOTHNESS
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #define OW_PORCELAIN
            #define OW_PASS_DEPTH
            #include "OwChar.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
