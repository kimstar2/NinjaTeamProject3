Shader "JJW/Skill Guide"
{
    Properties
    {
        _Storm ("Storm", Color) = (1, 0.67, 0.22, 1)
        _Nova ("Nova", Color) = (1, 0.4, 0.16, 1)
        _Aim ("Aim", Color) = (0.17, 0.96, 0.77, 1)
        _Lock ("Lock", Color) = (0.8, 0.49, 1, 1)
        [PerRendererData] _Guide ("Shape, Progress, Opacity, Radius", Vector) = (0,0,1,1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "DisableBatching"="True" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Storm, _Nova, _Aim, _Lock;
                float4 _Guide;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 p : TEXCOORD0;
            };

            Varyings Vert(float3 pos : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(pos);
                output.p = pos.xy * 2.0;
                return output;
            }

            // 가는 어두운 외곽선을 덧대 반전 배경 위에서도 경계가 남는다.
            half4 Neon(half3 color, float stroke, float shadow, float glow)
            {
                float alpha = saturate(max(stroke, shadow * 0.74) + glow * 0.32);
                return half4(color * (stroke + glow) + 0.009 * shadow, alpha) * _Guide.z;
            }

            half4 Range(float2 uv, float t, bool nova)
            {
                float radius = _Guide.w;
                float2 p = uv * (radius + 0.35);
                float dist = length(p);
                float d = radius - dist;
                float aa = clamp(fwidth(dist), 0.02, 0.09);
                float sweep = nova ? (1.0 - t) : t;
                float wave = abs(dist - sweep * radius);
                float pulse = (1.0 - smoothstep(0.0, 0.20, wave)) * (1.0 - t) * 0.23;
                if (d > 0.65 || d < -0.34)
                    return half4((nova ? _Nova.rgb : _Storm.rgb) * pulse, pulse);

                float angle = atan2(p.y, p.x) * 0.15915494;
                float compass = abs(frac(angle * 4.0 + 0.5) - 0.5);
                float dash = abs(frac(angle * 32.0 + 0.5) - 0.5);
                float phase = frac(angle * 4.0 + (nova ? 0.0 : _Time.y * 0.42));
                float bright = nova ? step(phase, t) : smoothstep(0.60, 1.0, phase);
                float weight = nova ? 0.38 + bright * 0.53 : 0.38 + 0.46 * bright + 0.12 * (1.0 - t);
                float gap = 1.0 - smoothstep(0.38, 0.415, dash);
                float boundary = abs(d) - 0.028;
                // 네 방향의 쐐기는 실제 반경 안쪽을 가리킨다.
                float tick = max(abs(d - 0.12) - 0.19, compass * radius * 1.57 + d * 0.38 - 0.16);
                float ring = 1.0 - smoothstep(-aa, aa, boundary);
                float mark = 1.0 - smoothstep(-aa, aa, tick);
                float edge = 1.0 - smoothstep(0.012, 0.06 + aa, min(boundary, tick));
                float stroke = max(ring * lerp(0.14, weight, gap), mark * 0.94);
                float glow = exp2(-48.0 * d * d) * weight * 0.30 + pulse;
                half3 color = nova ? _Nova.rgb : _Storm.rgb;
                color = lerp(color, half3(1, 0.88, 0.44), mark * 0.62);
                return Neon(color, stroke, edge, glow);
            }

            half4 Lane(float2 p, float t)
            {
                float x = p.x * 2.9;
                float y = abs(p.y) * 0.38;
                float aa = clamp(fwidth(x), 0.02, 0.085);
                float pulse = smoothstep(0.18, 1.0, frac(x * 0.52 - t * 1.7));
                float dash = max(y - 0.021, abs(frac(x * 1.65) - 0.5) - 0.27);
                float arrow = max(abs(x - 1.28 - t * 0.85 + y) - 0.065, y - 0.24);
                float stroke = (1.0 - smoothstep(-aa, aa, dash)) * (0.35 + 0.5 * pulse);
                stroke = max(stroke, 1.0 - smoothstep(-aa, aa, arrow));
                float shadow = 1.0 - smoothstep(0.012, aa + 0.05, min(arrow, dash));
                float fade = (1.0 - smoothstep(0.78, 1.0, abs(p.x))) * (0.58 + 0.42 * t);
                return Neon(_Aim.rgb, stroke, shadow, exp2(-80.0 * y * y) * 0.16) * fade;
            }

            half4 Lock(float2 p)
            {
                float2 q = abs(p);
                float aa = clamp(fwidth(p.x), 0.025, 0.13);
                float corners = max(abs(max(q.x, q.y) - 0.80) - 0.055, 0.44 - min(q.x, q.y));
                float stroke = 1.0 - smoothstep(-aa, aa, corners);
                float shadow = 1.0 - smoothstep(0.01, 0.12, corners);
                return Neon(_Lock.rgb, stroke, shadow, 0.17 * exp2(-56.0 * corners * corners));
            }

            #include "ResonanceWave.hlsl"

            half4 Frag(Varyings input) : SV_Target
            {
                if (_Guide.x < 1.5) return Range(input.p, _Guide.y, _Guide.x > 0.5);
                if (_Guide.x < 2.5) return Lane(input.p, _Guide.y);
                if (_Guide.x < 3.5) return Lock(input.p);
                return SoundWave(input.p);
            }
            ENDHLSL
        }
    }
}
