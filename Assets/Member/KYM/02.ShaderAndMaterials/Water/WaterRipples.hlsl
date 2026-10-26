#ifndef KYM_WATER_RIPPLES_INCLUDED
#define KYM_WATER_RIPPLES_INCLUDED

#define KYM_MAX_WATER_RIPPLES 16

// 렌더러별로 전달한다. xyz는 접촉 월드 좌표, w는 Time.time 기준 시작 시각이다.
float4 _RippleData[KYM_MAX_WATER_RIPPLES];

float KYM_WaterRippleMask(float2 positionXZ, float2 centerXZ, float age,
    float speed, float width, float lifetime)
{
    if (age < 0.0 || age >= lifetime)
        return 0.0;

    float radius = age * speed;
    float distanceToRing = abs(length(positionXZ - centerXZ) - radius);
    float ring = 1.0 - smoothstep(0.0, width, distanceToRing);
    float progress = saturate(age / lifetime);
    float fade = (1.0 - progress) * (1.0 - progress);
    float appear = smoothstep(0.0, 0.08, progress);
    return ring * fade * appear;
}

void WaterRipples_float(float3 WorldPosition, float CurrentTime, float Count,
    float Speed, float Width, float Lifetime, float Strength, float PixelSize,
    float Preview, float3 PreviewCenter, out float Mask)
{
    float lifetime = max(Lifetime, 0.0001);
    float width = max(Width, 0.0001);
    float speed = max(Speed, 0.0);
    float2 positionXZ = WorldPosition.xz;

    // 0이면 매끄러운 원, 양수이면 월드 격자 단위의 픽셀 물결이다.
    if (PixelSize > 0.0001)
        positionXZ = (floor(positionXZ / PixelSize) + 0.5) * PixelSize;

    int count = clamp((int)Count, 0, KYM_MAX_WATER_RIPPLES);
    float result = 0.0;

    [loop]
    for (int i = 0; i < count; i++)
    {
        float4 ripple = _RippleData[i];
        result += KYM_WaterRippleMask(positionXZ, ripple.xz,
            CurrentTime - ripple.w, speed, width, lifetime);
    }

    // 실제 접촉 데이터가 없을 때만 미리보기용 파동을 반복한다.
    if (Preview > 0.5 && count == 0)
    {
        float age = frac(CurrentTime / lifetime) * lifetime;
        result = KYM_WaterRippleMask(positionXZ, PreviewCenter.xz,
            age, speed, width, lifetime);
    }

    Mask = saturate(result * max(Strength, 0.0));
}

#endif
