Shader "JJW/Icathian Light"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _LightColor ("Violet Glow", Color) = (0.57, 0.22, 1, 1)
        _HotColor ("Hot Edge", Color) = (0.84, 0.57, 1, 1)
        _LightStrength ("Launch & Flight Light", Range(0, 1)) = 0.54
        _ImpactStrength ("Impact Light", Range(0, 1)) = 0.61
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
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                float2 local : TEXCOORD1;
                float phase : TEXCOORD2;
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                half4 _LightColor;
                half4 _HotColor;
                float _LightStrength;
                float _ImpactStrength;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                // 원본은 중앙 피벗의 64px 정사각형. 여백을 늘려도 픽셀 크기는 유지한다.
                float2 local = input.positionOS.xy;
                float2 cellSize = 64.0 * _MainTex_TexelSize.xy;
                float2 center = input.uv - local * cellSize;
                input.positionOS.xy *= 1.72;
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings output = CommonUnlitVertex(input);
                output.local = local * 1.72 * 2.0;
                output.uv = center + output.local * 0.5 * cellSize;
                output.color = input.color * unity_SpriteColor;
                // 폭발은 가로 6칸 시트의 현재 프레임에 맞춰 감쇠시킨다.
                float cells = round(_MainTex_TexelSize.z / 64.0);
                output.phase = cells > 1.0 ? floor(center.x * cells) / (cells - 1.0) : -1.0;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.local;
                float edge = max(abs(p.x), abs(p.y));
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                sprite.a *= step(edge, 1.0);
                float r2 = dot(p, p);
                half strength;
                half halo;
                half hot;
                if (input.phase < 0.0)
                {
                    strength = _LightStrength;
                    halo = exp2(-1.9 * p.x * p.x - 3.8 * p.y * p.y);
                    // 발사 섬광과 미사일의 실제 외곽에만 근접광을 더한다.
                    float2 d = 1.6 * _MainTex_TexelSize.xy;
                    hot = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, input.uv + float2(d.x, 0), 0).a
                        + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, input.uv - float2(d.x, 0), 0).a
                        + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, input.uv + float2(0, d.y), 0).a
                        + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, input.uv - float2(0, d.y), 0).a;
                    hot *= 0.24 * (1.0 - smoothstep(0.94, 1.04, edge));
                }
                else
                {
                    float t = input.phase;
                    strength = _ImpactStrength * (1.0 - smoothstep(0.1, 1.0, t));
                    float wave = length(p) - (0.22 + 0.86 * t);
                    halo = exp2(-2.6 * r2) + 0.42 * exp2(-18.0 * wave * wave);
                    hot = exp2(-1.8 * p.x * p.x - 62.0 * p.y * p.y) * (1.0 - t);
                }

                // 30발이 겹쳐도 흰색으로 포화되지 않도록 외곽광도 알파로 감쇠시킨다.
                half amount = strength * (1.0 - smoothstep(1.25, 1.7, edge));
                half opacity = saturate(amount * (halo + hot));
                half3 glow = lerp(_LightColor.rgb, _HotColor.rgb, hot) * opacity;
                half3 rgb = lerp(glow, sprite.rgb, sprite.a);
                half alpha = lerp(opacity, 1.0h, sprite.a);
                // 연속으로 맞아도 표적의 중심을 덮지 않도록 폭발의 외곽만 선명하게 유지한다.
                half opacityScale = input.phase < 0.0 ? 1.0h : lerp(0.22h, 0.79h, smoothstep(0.0, 0.42, r2));
                return half4(rgb * input.color.rgb, alpha) * (input.color.a * opacityScale);
            }
            ENDHLSL
        }
    }
}
