Shader "KJY/UI/Stat Frame Light 2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Frame", 2D) = "white" {}
        [Normal] _NormalMap ("Frame Normal", 2D) = "bump" {}
        _Ambient ("Unlit Brightness", Range(0, 1)) = 0.25
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_NormalMap);
        SAMPLER(sampler_NormalMap);
        float4 _ClipRect;
        float _UIMaskSoftnessX;
        float _UIMaskSoftnessY;
        half _Ambient;

        struct Attributes
        {
            float3 positionOS : POSITION;
            float2 uv : TEXCOORD0;
            half4 color : COLOR;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float4 screenPos : TEXCOORD1;
            half3 normalWS : TEXCOORD2;
            half4 tangentWS : TEXCOORD3;
            half4 color : COLOR;
            #ifdef UNITY_UI_CLIP_RECT
            float4 mask : TEXCOORD4;
            #endif
        };

        Varyings FrameVertex(Attributes input)
        {
            Varyings o;
            o.positionCS = TransformObjectToHClip(input.positionOS);
            o.screenPos = ComputeScreenPos(o.positionCS);
            o.uv = input.uv;
            o.color = input.color;
            o.normalWS = TransformObjectToWorldNormal(input.normalOS);
            o.tangentWS = half4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w * GetOddNegativeScale());
            #ifdef UNITY_UI_CLIP_RECT
            float4 rect = clamp(_ClipRect, -2e10, 2e10);
            float2 pixelSize = o.positionCS.w / abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
            o.mask.xy = input.positionOS.xy * 2 - rect.xy - rect.zw;
            o.mask.zw = 0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + pixelSize);
            #endif
            return o;
        }

        half4 FrameColor(Varyings input)
        {
            half4 color = input.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
            #ifdef UNITY_UI_CLIP_RECT
            half2 mask = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
            color.a *= mask.x * mask.y;
            #endif
            #ifdef UNITY_UI_ALPHACLIP
            clip(color.a - 0.001);
            #endif
            return color;
        }
        ENDHLSL

        Pass
        {
            Name "Frame Light"
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex FrameVertex
            #pragma fragment FrameLight
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            half4 FrameLight(Varyings input) : SV_Target
            {
                half4 color = FrameColor(input);
                SurfaceData2D surface;
                InputData2D lighting;
                InitializeSurfaceData(color.rgb, color.a, half4(1, 1, 1, 1), surface);
                InitializeInputData(input.uv, input.screenPos.xy / input.screenPos.w, lighting);
                half4 lit = CombinedShapeLightShared(surface, lighting);
                #if USE_SHAPE_LIGHT_TYPE_0 || USE_SHAPE_LIGHT_TYPE_1 || USE_SHAPE_LIGHT_TYPE_2 || USE_SHAPE_LIGHT_TYPE_3
                color.rgb = lerp(lit.rgb, color.rgb, _Ambient);
                #else
                color.rgb *= _Ambient;
                #endif
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Frame Normals"
            Tags { "LightMode"="NormalsRendering" }
            HLSLPROGRAM
            #pragma vertex FrameVertex
            #pragma fragment FrameNormals
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            half4 FrameNormals(Varyings input) : SV_Target
            {
                half3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, input.uv));
                half3 bitangent = cross(input.normalWS, input.tangentWS.xyz) * input.tangentWS.w;
                half3 normalWS = normalize(mul(normalTS, half3x3(input.tangentWS.xyz, bitangent, input.normalWS)));
                return half4(normalWS * 0.5 + 0.5, FrameColor(input).a);
            }
            ENDHLSL
        }
    }
}
