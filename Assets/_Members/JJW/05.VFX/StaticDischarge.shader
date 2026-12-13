Shader "JJW/Static Discharge"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _CoreColor ("Mint Core", Color) = (0.58, 0.89, 0.85, 1)
        _GlowColor ("Teal Edge", Color) = (0.09, 0.64, 0.67, 1)
        _LightStrength ("Light Strength", Range(0,1)) = 0.55
        _PulseStrength ("Pulse Strength", Range(0,1)) = 0.84
        [PerRendererData] _PulseStart ("Pulse Start", Float) = 0
        [PerRendererData] _LineRatio ("Line Width Ratio", Range(0,1)) = 0
        [PerRendererData] _CoreRatio ("Core Width Ratio", Range(0,1)) = 0.4
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"
               "CanUseSpriteAtlas"="False" "DisableBatching"="True" }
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
                // 적중 스프라이트만 넓혀 도트 바깥에 빛이 퍼질 여백을 만든다.
                if (_LineRatio <= 0.0)
                {
                    positionOS.xy *= 1.45;
                    uv = (uv - 0.5) * 1.45 + 0.5;
                }
                output.positionCS = TransformObjectToHClip(positionOS);
                output.uv = uv;
                return output;
            }

            half4 Burst(float2 uv, float age)
            {
                float2 p = uv * 2.0 - 1.0;
                float r = length(p);
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv));
                sprite.a *= step(max(abs(p.x), abs(p.y)), 1.0);

                // 64픽셀 그리드에서 끊어진 전기 파동이 바깥으로 번진다.
                float2 q = abs((floor(p * 32.0) + 0.5) / 32.0);
                float major = max(q.x, q.y);
                float minor = min(q.x, q.y);
                float t = saturate(age / 0.21);
                float fade = 1.0 - smoothstep(0.18, 1.0, t);
                float front = 0.18 + 0.96 * (1.0 - (1.0 - t) * (1.0 - t));
                float zig = abs(frac(minor * 5.0) - 0.5) * 0.13;
                float arc = abs(major + minor * 0.42 + zig - front);
                float gaps = smoothstep(0.1, 0.32, abs(frac(minor * 2.6 + t) - 0.5));
                half sparks = (1.0 - smoothstep(0.01, 0.048, arc)) * gaps * fade;

                half flash = exp2(-6.0 * r * r) * (1.0 - smoothstep(0.02, 0.11, age));
                half halo = exp2(-2.9 * r * r) + 0.30 * exp2(-35.0 * (r - front) * (r - front));
                half3 light = _GlowColor.rgb * (halo * fade + 0.32h * flash)
                            + _CoreColor.rgb * (0.8h * sparks + 0.15h * flash);
                light *= _LightStrength * (1.0 - smoothstep(1.12, 1.44, r));
                half3 art = sprite.rgb + _CoreColor.rgb * (flash * 0.42h * _PulseStrength);
                // 적의 색과 가산광이 겹쳐 번개의 심까지 하얗게 뜨지 않게 한다.
                half opacity = saturate(_LightStrength * (halo * fade + 0.35h * flash));
                // 적 가운데의 실루엣과 체력바를 남기고 바깥쪽 전기 파동을 강조한다.
                half visibility = lerp(0.48h, 0.93h, smoothstep(0.24, 0.76, r));
                return half4(lerp(light, art, sprite.a), lerp(opacity, 1.0h, sprite.a)) * visibility;
            }

            half4 Bolt(float2 uv, float age)
            {
                float side = uv.y * 2.0 - 1.0;
                float edge = abs(side) / _LineRatio;
                float feather = clamp(fwidth(uv.y) / _LineRatio, 0.001, 0.27);
                float pulse = 1.0 - smoothstep(0.0, 0.23, abs(uv.x - age / 0.105));
                float fade = 1.0 - smoothstep(0.072, 0.14, age);
                float ratio = lerp(_CoreRatio, 0.83, pulse * _PulseStrength);
                float rim = smoothstep(ratio - feather, ratio + feather, edge);
                half3 bolt = lerp(_CoreColor.rgb, _GlowColor.rgb, rim);
                bolt *= 1.0 + 0.48 * pulse * _PulseStrength;
                half alpha = 1.0 - smoothstep(1.0 - feather, 1.0 + feather, edge);

                // 같은 LineRenderer 안에서 서로 반대쪽으로 갈라지는 가는 두 잔가지.
                float branch = frac(uv.x * 2.0);
                float direction = uv.x < 0.5 ? 1.0 : -1.0;
                float kink = abs(frac(branch * 3.0) - 0.5) * 0.44;
                float offset = (branch * 0.92 + kink) * direction;
                float fork = 1.0 - smoothstep(0.025, 0.105, abs(side - offset));
                fork *= smoothstep(0.05, 0.25, branch) * (1.0 - smoothstep(0.55, 0.88, branch));
                float halo = 1.0 - smoothstep(_LineRatio, 1.0, abs(side));
                half3 light = _GlowColor.rgb * (halo * halo * (0.55 + pulse * _PulseStrength));
                light += _CoreColor.rgb * (fork * (0.65 + 0.35 * pulse));
                return half4(lerp(light * _LightStrength, bolt, alpha) * fade, alpha * fade);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float age = max(0.0, _Time.y - _PulseStart);
                if (_LineRatio <= 0.0)
                    return Burst(input.uv, age);
                return Bolt(input.uv, age);
            }
            ENDHLSL
        }
    }
}
