#ifndef KYM_WATER_SURFACE_LOOP_INCLUDED
#define KYM_WATER_SURFACE_LOOP_INCLUDED

void WaterSurfaceLoop_float(float3 BaseColor, float3 WorldPosition, float3 WorldNormal,
    float CurrentTime, float3 Velocity, float Strength, float TileSize, float Enabled,
    float FramesPerSecond, UnityTexture2D Pattern, out float3 Color)
{
    Color = BaseColor;
    if (Strength <= 0.0)
        return;

    float speed = length(Velocity.xy);
    bool flowing = Enabled > 0.5 && speed > 0.001;
    bool side = abs(WorldNormal.y) < 0.5;
    // 가만히 있는 물의 옆면에는 수면 무늬를 붙이지 않는다.
    if (side && !flowing)
        return;

    float2 uv = WorldPosition.xz;
    if (side)
    {
        // 흐르는 물의 수직 면에는 아래쪽이 텍스처의 진행 방향이 된다.
        float2 horizontal = float2(-WorldNormal.z, WorldNormal.x);
        uv = float2(-WorldPosition.y - speed * CurrentTime, dot(WorldPosition.xz, horizontal));
    }
    else if (flowing)
    {
        float2 direction = Velocity.xy / speed;
        uv = float2(dot(WorldPosition.xz, direction) - speed * CurrentTime,
            dot(WorldPosition.xz, float2(-direction.y, direction.x)));
    }

    uv /= max(TileSize, 0.01);
    // 한 화면 픽셀에 여러 텍스처 픽셀이 들어가는 거리에서 떨림을 줄인다.
    float2 pixelFootprint = fwidth(uv) * 16.0;
    float visibility = 1.0 - smoothstep(0.8, 1.9, max(pixelFootprint.x, pixelFootprint.y));
    float frame = fmod(floor(CurrentTime * max(FramesPerSecond, 0.0)), 4.0);
    float2 tilePixel = floor(frac(uv) * 16.0) + 0.5;
    float2 atlasUV = (tilePixel + float2(frame * 16.0, flowing ? 16.0 : 0.0))
        / float2(64.0, 32.0);
    float shade = SAMPLE_TEXTURE2D(Pattern.tex, Pattern.samplerstate, atlasUV).r - 0.5;
    float3 contrast = BaseColor * 2.6 + float3(0.035, 0.05, 0.09);
    Color = max(0.0, BaseColor + contrast * shade * saturate(Strength) * visibility);
}

#endif
