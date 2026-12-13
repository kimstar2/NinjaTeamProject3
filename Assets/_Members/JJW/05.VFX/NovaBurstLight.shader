Shader "JJW/Nova Burst Light"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _LightPhase ("Light Phase", Float) = 1
        _FlameColor ("Flame Glow", Color) = (1, 0.60, 0.16, 1)
        _SpillColor ("Ground Glow", Color) = (1, 0.36, 0.08, 1)
        _ChargeStrength ("Charge Light", Range(0, 1)) = 0.14
        _FlashStrength ("Impact Flash", Range(0, 1)) = 0.36
        _GlowStrength ("Flame Light", Range(0, 1)) = 0.38
        _SpillStrength ("Ground Light", Range(0, 1)) = 0.20
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"
            "DisableBatching"="True" "CanUseSpriteAtlas"="False"
        }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "NovaBurstLight2D"
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                half4 _FlameColor;
                half4 _SpillColor;
                float _LightPhase;
                half _ChargeStrength;
                half _FlashStrength;
                half _GlowStrength;
                half _SpillStrength;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                // 중앙 피벗의 Full Rect를 넓히고 UV도 함께 늘려 원본 도트 크기를 유지한다.
                const float extent = 1.5;
                positionOS.xy *= extent;
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.uv = (uv - 0.5) * extent + 0.5;
                return output;
            }

            half Heat(float2 uv)
            {
                half4 flame = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv, 0);
                return flame.a * dot(flame.rg, half2(0.35h, 0.65h));
            }

            half Glow(float2 uv)
            {
                // 빛만 이웃 픽셀에서 가져온다. 원본의 샘플링은 Point를 유지한다.
                float2 d = _MainTex_TexelSize.xy * 1.15;
                half sides = Heat(uv + float2(d.x, 0)) + Heat(uv - float2(d.x, 0))
                           + Heat(uv + float2(0, d.y)) + Heat(uv - float2(0, d.y));
                half corners = Heat(uv + d) + Heat(uv - d) + Heat(uv + float2(d.x, -d.y))
                             + Heat(uv + float2(-d.x, d.y));
                return sides * 0.16h + corners * 0.09h;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float r = length(p);
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                sprite.a *= step(max(abs(p.x), abs(p.y)), 1.0);
                // 내부의 연기와 불꽃은 바닥을 남기고 바깥쪽의 폭발 윤곽은 또렷하게 유지한다.
                half visibility = _LightPhase < 0.0 ? 0.84h :
                    lerp(0.54h, 0.88h, smoothstep(0.22, 0.82, r)) * (1.0 - 0.35 * saturate(_LightPhase));
                if (sprite.a >= 1.0) return half4(sprite.rgb * visibility, visibility);
                sprite.a *= visibility;
                half halo = 0.0h;
                UNITY_BRANCH if (r < 1.08)
                    halo = Glow(input.uv) * (1.0 - smoothstep(1.0, 1.08, r));
                half3 light;

                if (_LightPhase < 0.0)
                {
                    float charge = 1.0 + _LightPhase;
                    float focus = lerp(0.82, 0.25, charge);
                    float gather = 1.0 - smoothstep(0.0, focus, abs(r - focus * 0.44));
                    light = _ChargeStrength * (0.15 + 0.85 * charge * charge)
                          * (_SpillColor.rgb * gather + _FlameColor.rgb * halo * 2.0);
                }
                else
                {
                    float t = saturate(_LightPhase);
                    float flash = (1.0 - smoothstep(0.0, 0.40, t)) * exp2(-4.5 * r * r);
                    // 중앙은 밝기를 낮춰 시전자의 윤곽을 남긴다.
                    flash *= lerp(0.32, 1.0, smoothstep(0.05, 0.25, r));
                    float front = 0.24 + 0.76 * (1.0 - pow(1.0 - t, 4.0));
                    float wave = exp2(-8.0 * (r - front) * (r - front));
                    float fade = 1.0 - smoothstep(0.18, 1.0, t);
                    light = _FlameColor.rgb * (_FlashStrength * flash + _GlowStrength * halo * fade)
                          + _SpillColor.rgb * (_SpillStrength * wave * fade);
                }

                light *= 1.0 - smoothstep(1.12, 1.48, r);
                return half4(lerp(light, sprite.rgb, sprite.a), sprite.a);
            }
            ENDHLSL
        }
    }
}
