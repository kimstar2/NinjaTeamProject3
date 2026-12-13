#ifndef JJW_RESONANCE_WAVE_INCLUDED
#define JJW_RESONANCE_WAVE_INCLUDED

// _Guide.y = 진행률, .z = 불투명도, .w = 이번 프레임의 실제 판정 반경
half4 SoundWave(float2 uv)
{
    float radius = _Guide.w;
    float t = _Guide.y;
    float2 pos = uv * (radius + 0.65);
    float dist = length(pos);
    float d = radius - dist;
    float aa = clamp(fwidth(dist), 0.018, 0.08);
    float tail = 0.24 + 1.38 * t;
    if (d < -0.64 || d > tail + 0.62) return 0;

    float angle = atan2(pos.y, pos.x + 0.00001) * 0.15915494;
    float primary = abs(d) - 0.056;
    float echo = abs(d - tail) - 0.034;
    float arc = abs(frac(angle * 12.0 - 0.46 * t) - 0.5);
    float inner = max(echo, arc - 0.39);
    float crest = 1.0 - smoothstep(-aa, aa, primary);
    float ripple = 1.0 - smoothstep(-aa, aa, inner);

    // 원 둘레의 음량 막대는 정수 단위로 높이가 변한다.
    float cell = angle * 96.0;
    float n = floor(cell);
    float beat = 0.5 + 0.28 * sin(n * 0.785398 + 19.0 * t) + 0.22 * cos(n * 2.552544 - 9.0 * t);
    float height = (1.0 + floor(beat * 5.0)) * 0.126 * smoothstep(0.0, 0.36, t);
    float barX = (abs(frac(cell) - 0.5) - 0.245) * dist * 0.06545;
    float barY = max(0.19 - d, d - 0.19 - height);
    float bars = 1.0 - smoothstep(-aa, aa, max(barX, barY));
    bars *= smoothstep(1.0, 2.8, dist);
    float hits = max((abs(frac(angle * 24.0 + 0.5) - 0.5) - 0.076) * dist * 0.2618,
        abs(d + 0.30) - 0.075);
    float sparks = (1.0 - smoothstep(-aa, aa, hits)) * smoothstep(0.16, 0.46, t);
    float edge = min(primary, inner);
    float stroke = max(max(crest * 0.91, ripple * 0.70), max(bars * 0.70, sparks));
    float halo = exp2(-14.0 * d * d) * 0.32 + exp2(-11.0 * (d - tail) * (d - tail)) * 0.14;
    float outline = 1.0 - smoothstep(0.02, 0.10 + aa, edge);
    half3 color = lerp(half3(0.015, 0.90, 0.36), half3(0.25, 0.94, 0.025), saturate(beat + 0.3) * (1.0 - ripple));
    color = lerp(color, half3(0.58, 1.0, 0.35), crest * 0.82);
    return Neon(color, stroke, outline, halo);
}

#endif
