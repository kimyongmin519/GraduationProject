#ifndef VOLUMETRIC_FOG_LIMITS_INCLUDED
#define VOLUMETRIC_FOG_LIMITS_INCLUDED

float _MaxFogBrightness;

float4 LimitVolumetricFog(float4 fog)
{
    // 비정상 값이 블러와 Bloom을 통해 주변 픽셀로 퍼지지 않도록 한다.
    float3 color = float3(
        fog.r >= 0.0 ? min(fog.r, 65504.0) : 0.0,
        fog.g >= 0.0 ? min(fog.g, 65504.0) : 0.0,
        fog.b >= 0.0 ? min(fog.b, 65504.0) : 0.0);
    float peak = max(color.r, max(color.g, color.b));
    color *= min(1.0, max(_MaxFogBrightness, 0.0) / max(peak, 0.00001));
    float transmittance = fog.a >= 0.0 ? min(fog.a, 1.0) : 1.0;
    return float4(color, transmittance);
}

#endif
