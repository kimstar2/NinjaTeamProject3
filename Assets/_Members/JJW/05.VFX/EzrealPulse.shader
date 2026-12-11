Shader "JJW/Ezreal Pulse"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _ShadowColor ("Shadow", Color) = (0.12, 0.16, 0.35, 1)
        _BodyColor ("Energy", Color) = (0.08, 0.78, 0.77, 1)
        _CoreColor ("Hot Core", Color) = (0.86, 1, 0.94, 1)
        _PulseColor ("Moving Highlight", Color) = (0.40, 1, 0.69, 1)
        _Emission ("Emission", Range(0, 3)) = 1.25
        [Enum(Blade, 0, Charge, 1)] _Pattern ("Pulse Shape", Float) = 0
        _Speed ("Pulses Per Second", Range(0, 4)) = 1.2
        _Spacing ("Pulse Spacing (pixels)", Range(8, 64)) = 18
        _PixelsPerUnit ("Sprite Pixels Per Unit", Float) = 12
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
            "DisableBatching" = "True"
        }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "EzrealPulse2D"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex PulseVertex
            #pragma fragment PulseFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                float2 spritePosition : TEXCOORD1;
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ShadowColor;
                half4 _BodyColor;
                half4 _CoreColor;
                half4 _PulseColor;
                float _Emission;
                float _Pattern;
                float _Speed;
                float _Spacing;
                float _PixelsPerUnit;
            CBUFFER_END

            Varyings PulseVertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                float2 spritePosition = input.positionOS.xy;
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings output = CommonUnlitVertex(input);
                output.spritePosition = spritePosition;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 PulseFragment(Varyings input) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half luma = Luminance(sprite.rgb);
                half core = smoothstep(0.54h, 0.94h, luma);
                half3 color = lerp(_ShadowColor.rgb, _BodyColor.rgb, smoothstep(0.035h, 0.52h, luma));
                color = lerp(color, _CoreColor.rgb, core);

                // Anchor each highlight to the art's pixel grid, independently of its atlas rectangle.
                float2 pixel = floor(input.spritePosition * _PixelsPerUnit) + 0.5;
                float blade = pixel.x + abs(pixel.y) * 0.45;
                float inward = -(abs(pixel.x) + abs(pixel.y) * 1.25);
                float phase = frac(lerp(blade, inward, _Pattern) / _Spacing - _Time.y * _Speed);
                half highlight = 1.0h - smoothstep(0.032h, 0.115h, abs(phase - 0.55));
                half shadowLine = 1.0h - smoothstep(0.025h, 0.10h, abs(phase - 0.40));

                color *= 1.0h - 0.28h * shadowLine;
                color = lerp(color, _PulseColor.rgb, highlight * 0.82h);
                color += _Emission * (0.35h * core * _CoreColor.rgb + 0.65h * highlight * _PulseColor.rgb);
                return half4(color * input.color.rgb, sprite.a * input.color.a);
            }
            ENDHLSL
        }
    }
}
