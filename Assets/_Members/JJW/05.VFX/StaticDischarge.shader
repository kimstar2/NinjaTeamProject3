Shader "JJW/Static Discharge"
{
    Properties
    {
        _CoreColor ("Mint Core", Color) = (0.47, 0.74, 0.70, 1)
        _GlowColor ("Teal Edge", Color) = (0.13, 0.49, 0.49, 1)
        _PulseStrength ("Pulse Strength", Range(0,1)) = 0.8
        [PerRendererData] _PulseStart ("Pulse Start", Float) = 0
        [PerRendererData] _CoreRatio ("Core Width Ratio", Range(0,1)) = 0.4
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _GlowColor;
                float _PulseStrength;
                float _PulseStart;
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

            half4 Frag(Varyings input) : SV_Target
            {
                float edge = abs(input.uv.y * 2.0 - 1.0);
                float feather = clamp(fwidth(input.uv.y), 0.001, 0.24);
                // Stretch UV를 따라 민트색 심이 한 번 넓어졌다가 원래 폭으로 돌아온다.
                float position = (_Time.y - _PulseStart) / 0.115;
                float pulse = 1.0 - smoothstep(0.05, 0.23, abs(input.uv.x - position));
                float ratio = lerp(_CoreRatio, 0.9, pulse * _PulseStrength);
                float rim = smoothstep(ratio - feather, ratio + feather, edge);
                return lerp(_CoreColor, _GlowColor, rim);
            }
            ENDHLSL
        }
    }
}
