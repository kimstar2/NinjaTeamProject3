Shader "JJW/Sandevistan Backdrop"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _InverseBrightness ("Inverted Background Brightness", Range(0, 1)) = 1
        _EffectAmount ("Effect Amount", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        // 원본과 반전된 배경을 섞고, 이후에 그려지는 캐릭터와 UI는 그대로 둔다.
        Blend OneMinusDstColor OneMinusSrcAlpha
        ColorMask RGB
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex BackdropVertex
            #pragma fragment BackdropFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _InverseBrightness;
                float _EffectAmount;
            CBUFFER_END

            Varyings BackdropVertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings output = CommonUnlitVertex(input);
                output.color.a = input.color.a * unity_SpriteColor.a * saturate(_EffectAmount);
                return output;
            }

            half4 BackdropFragment(Varyings input) : SV_Target
            {
                half amount = input.color.a * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a;
                half brightness = amount * _InverseBrightness;
                return half4(brightness.xxx, amount);
            }
            ENDHLSL
        }
    }
}
