Shader "JJW/Static Discharge"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _CoreColor ("Mint Core", Color) = (0.47, 0.74, 0.70, 1)
        _GlowColor ("Teal Edge", Color) = (0.13, 0.49, 0.49, 1)
        _LightStrength ("Light Strength", Range(0,1)) = 0.42
        _PulseStrength ("Pulse Strength", Range(0,1)) = 0.8
        [PerRendererData] _PulseStart ("Pulse Start", Float) = 0
        [PerRendererData] _LineRatio ("Line Width Ratio", Range(0,1)) = 0
        [PerRendererData] _CoreRatio ("Core Width Ratio", Range(0,1)) = 0.4
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _GlowColor;
                float _LightStrength;
                float _PulseStrength;
                float _PulseStart;
                float _LineRatio;
                float _CoreRatio;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.uv = uv;
                return output;
            }

            // 불투명한 픽셀은 원색을 유지하고 빈 곳에만 빛을 더한다.
            half4 ApplyLight(half4 color, half intensity)
            {
                half3 light = _GlowColor.rgb * (_LightStrength * intensity);
                return half4(lerp(light, color.rgb, color.a), color.a);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float age = _Time.y - _PulseStart;
                // 같은 머티리얼을 사용하는 적중 스프라이트에는 선 폭이 없다.
                if (_LineRatio <= 0.0)
                {
                    half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                    float2 p = input.uv * 2.0 - 1.0;
                    float falloff = 1.0 - smoothstep(0.0, 1.0, dot(p, p));
                    float fade = 1.0 - smoothstep(0.035, 0.20, age);
                    return ApplyLight(sprite, falloff * fade);
                }

                float side = abs(input.uv.y * 2.0 - 1.0);
                float edge = side / _LineRatio;
                float feather = clamp(fwidth(input.uv.y) / _LineRatio, 0.001, 0.24);
                // Stretch UV를 따라 민트색 심이 한 번 넓어졌다가 원래 폭으로 돌아온다.
                float position = age / 0.115;
                float pulse = 1.0 - smoothstep(0.05, 0.23, abs(input.uv.x - position));
                float ratio = lerp(_CoreRatio, 0.9, pulse * _PulseStrength);
                float rim = smoothstep(ratio - feather, ratio + feather, edge);
                half4 bolt = lerp(_CoreColor, _GlowColor, rim);
                bolt.a *= 1.0 - smoothstep(1.0 - feather, 1.0 + feather, edge);
                float glow = 1.0 - smoothstep(_LineRatio, 1.0, side);
                return ApplyLight(bolt, glow * glow * (0.45 + 0.55 * pulse * _PulseStrength));
            }
            ENDHLSL
        }
    }
}
