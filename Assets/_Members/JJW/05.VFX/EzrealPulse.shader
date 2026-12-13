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
        _LightColor ("Light Color", Color) = (0.14, 0.92, 0.94, 1)
        _LightStrength ("Light Strength", Range(0, 1)) = 0.38
        _LightRadius ("Light Radius (pixels)", Range(2, 18)) = 7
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
            "CanUseSpriteAtlas" = "False"
            "DisableBatching" = "True"
        }
        Blend One OneMinusSrcAlpha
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
                float chargePhase : TEXCOORD2;
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                half4 _ShadowColor;
                half4 _BodyColor;
                half4 _CoreColor;
                half4 _PulseColor;
                half4 _LightColor;
                float _LightStrength;
                float _LightRadius;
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
                output.spritePosition = spritePosition * _PixelsPerUnit;

                // 96픽셀 시트의 현재 칸을 읽어 애니메이터 속도가 변해도 빛이 동작을 따라간다.
                output.chargePhase = 0.0;
                if (_Pattern > 0.5)
                {
                    float2 cells = round(_MainTex_TexelSize.zw / 96.0);
                    float2 center = input.uv - output.spritePosition * _MainTex_TexelSize.xy;
                    float2 cell = floor(float2(center.x, 1.0 - center.y) * cells);
                    float count = cells.x * cells.y;
                    output.chargePhase = count > 1.0 ? (cell.y * cells.x + cell.x) / (count - 1.0) : -1.0;
                }
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half ChargeLight(float2 p, float2 uv, float phase)
            {
                // 중심으로 모이는 파편 가장자리에만 부드러운 빛을 더한다.
                float2 d = _MainTex_TexelSize.xy * 1.65;
                half edges = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv + float2(d.x, 0), 0).a
                           + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv - float2(d.x, 0), 0).a
                           + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv + float2(0, d.y), 0).a
                           + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv - float2(0, d.y), 0).a;
                d *= 0.71;
                edges += SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv + d, 0).a
                       + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv - d, 0).a
                       + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv + float2(d.x, -d.y), 0).a
                       + SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv + float2(-d.x, d.y), 0).a;

                float gather = smoothstep(0.05, 0.8, phase);
                float release = 1.0 - smoothstep(0.82, 1.0, phase);
                float radius = _LightRadius * (0.7 + 0.55 * gather);
                float core = exp2(-dot(p, p) / (radius * radius));
                float flare = exp2(-p.y * p.y * 0.24 - p.x * p.x * 0.002);
                return release * (edges * 0.185 + core * (0.36 + 0.64 * gather) + flare * gather * gather);
            }

            half BladeLight(float2 p)
            {
                // 현재 초승달의 앞날과 양 끝을 따라가는 빛. 이동 경로에는 남기지 않는다.
                float2 q = p + float2(10.0, 0.0);
                float outer = (length(q) - 27.0) / _LightRadius;
                float inner = (length(q * float2(1.9, 1.0)) - 25.0) / _LightRadius;
                float arc = exp2(-outer * outer) + 0.36 * exp2(-inner * inner * 0.55);
                float taper = smoothstep(-7.0, 16.0, q.x);
                float pulse = 0.9 + 0.1 * cos(_Time.y * _Speed * 6.283 - abs(q.y) * 0.16);
                return arc * taper * pulse;
            }

            half4 PulseFragment(Varyings input) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half luma = Luminance(sprite.rgb);
                half core = smoothstep(0.54h, 0.94h, luma);
                half3 color = lerp(_ShadowColor.rgb, _BodyColor.rgb, smoothstep(0.035h, 0.52h, luma));
                color = lerp(color, _CoreColor.rgb, core);

                // Anchor each highlight to the art's pixel grid, independently of its atlas rectangle.
                float2 pixel = floor(input.spritePosition) + 0.5;
                float blade = pixel.x + abs(pixel.y) * 0.45;
                float inward = -(abs(pixel.x) + abs(pixel.y) * 1.25);
                float phase = frac(lerp(blade, inward, _Pattern) / _Spacing - _Time.y * _Speed);
                half highlight = 1.0h - smoothstep(0.032h, 0.115h, abs(phase - 0.55));
                half shadowLine = 1.0h - smoothstep(0.025h, 0.10h, abs(phase - 0.40));

                color *= 1.0h - 0.28h * shadowLine;
                color = lerp(color, _PulseColor.rgb, highlight * 0.82h);
                color += _Emission * (0.35h * core * _CoreColor.rgb + 0.65h * highlight * _PulseColor.rgb);
                // 발광은 원본 도트 바깥에만 합성한다. 대기용 투명 스프라이트와 시트 경계는 제외한다.
                half light = 0.0h;
                float2 p = input.spritePosition;
                float edge = max(abs(p.x), abs(p.y));
                UNITY_BRANCH if (sprite.a < 1.0h && edge < 45.0 && input.chargePhase >= 0.0)
                {
                    UNITY_BRANCH if (_Pattern > 0.5)
                        light = ChargeLight(p, input.uv, input.chargePhase);
                    else
                        light = BladeLight(p);
                    light *= _LightStrength * (1.0 - smoothstep(40.0, 45.0, edge));
                }

                half3 rgb = lerp(_LightColor.rgb * light, color, sprite.a);
                // 겹쳐 날아가는 세 장의 칼날은 외곽광을 살리고 몸체의 가림만 줄인다.
                half opacity = _Pattern > 0.5 ? 0.84h : 0.77h;
                return half4(rgb * input.color.rgb, sprite.a) * (input.color.a * opacity);
            }
            ENDHLSL
        }
    }
}
