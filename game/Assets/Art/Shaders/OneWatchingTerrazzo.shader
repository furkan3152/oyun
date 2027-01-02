Shader "OneWatching/Terrazzo"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _BumpScale("Normal strength", Range(0,2)) = 1
        [NoScaleOffset] _MaskMap("Mask (G occlusion, B height, A smoothness)", 2D) = "white" {}
        _Metallic("Metallic", Range(0,1)) = 0
        _Smoothness("Smoothness", Range(0,1)) = 0.85
        _OcclusionStrength("Occlusion", Range(0,1)) = 1
        _VertexAO("Vertex colour occlusion", Range(0,1)) = 0
        _Detail("Detail strength", Range(0,2)) = 0
        [NoScaleOffset] _DetailMap("Detail on uv1 (R smoothness, G dirt, B scratches)", 2D) = "black" {}
        _Macro("Large scale wear", Range(0,1)) = 0.18
        [NoScaleOffset] _EmissionMap("Emission", 2D) = "white" {}
        [HDR] _EmissionColor("Emission colour", Color) = (0,0,0,1)
        [Enum(Main,0,Emergency,1,Always,2)] _EmissionLayer("Emission follows", Float) = 0
        [Toggle(_ALPHATEST_ON)] _AlphaClip("Alpha clip", Float) = 0
        _Cutoff("Cutoff", Range(0,1)) = 0.5
        [Header(Baked light layers)]
        [Toggle(_OW_LIGHTMAPS)] _HasLightmaps("Has lightmaps", Float) = 0
        [NoScaleOffset] _LmMain("Main layer", 2D) = "black" {}
        [NoScaleOffset] _LmEmer("Emergency layer", 2D) = "black" {}
        _LmST("Lightmap scale and offset", Vector) = (1,1,0,0)
        _LmDecode("Main scale, emergency scale, exponent, RGBM", Vector) = (1,1,1,0)
        _ZoneId("Zone index (-1 per renderer)", Float) = -1
        _PanelGrid("Ceiling panels: spacing, half size", Vector) = (4,4,0.6,0.6)
        _PanelOrigin("Ceiling panels: origin x, z, height, gain", Vector) = (0,0,4.4,1.4)
        _PanelHole("Ceiling hole", Vector) = (0,0,0,0)
        _ZoneRect("Zone rectangle", Vector) = (-1000,-1000,1000,1000)
        _Through("Light through it (paper, cloth)", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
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
            #pragma vertex ForwardVertex
            #pragma fragment ForwardFragment
            #pragma multi_compile_local_fragment _ _OW_LIGHTMAPS
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_fragment _ _OW_LEAN
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define OW_PASS_FORWARD
            #define OW_TERRAZZO
            #include "OwLit.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            Cull [_Cull] ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            #define OW_PASS_SHADOW
            #include "OwLit.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Cull [_Cull] ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #pragma multi_compile_instancing
            #define OW_PASS_DEPTH
            #include "OwLit.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            Cull [_Cull] ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex DepthVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_local_fragment _ _ALPHATEST_ON
            #pragma multi_compile_fragment _ _WRITE_SMOOTHNESS
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #define OW_PASS_DEPTH
            #include "OwLit.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "Meta"
            Tags { "LightMode" = "Meta" }
            Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex UniversalVertexMeta
            #pragma fragment OwMetaFragment
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature EDITOR_VISUALIZATION
            #define OW_PASS_META
            #include "OwLit.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
