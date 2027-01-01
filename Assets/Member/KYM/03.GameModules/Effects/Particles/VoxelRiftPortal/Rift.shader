Shader "KYM/Effects/VoxelRift/Interior"
{
    Properties
    {
        _Opacity("열림 진행도", Range(0, 1)) = 1
        [HDR] _Blue("푸른 단면", Color) = (0.10, 0.43, 1, 1)
        [HDR] _Violet("보라 단면", Color) = (0.44, 0.13, 1, 1)
        _Width("균열 폭", Range(0.15, 0.62)) = 0.42
        _Split("배경 밀림", Range(0, 1)) = 0.72
        _Glow("테두리 밝기", Range(0, 2)) = 0.8
        _Speed("흐름 속도", Range(0, 3)) = 0.65
        _Code("이진수 밝기", Range(0, 2)) = 0.85
        _Glitch("신호 잡음", Range(0, 1)) = 0.55
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Blue, _Violet;
                float _Opacity, _Width, _Split, _Glow, _Speed, _Code, _Glitch;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 plane : TEXCOORD0;
                float2 shift : TEXCOORD1;
                float facing : TEXCOORD2;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.plane = positionOS.xy * 2.8;
                float3 eye = TransformWorldToObjectDir(GetWorldSpaceViewDir(TransformObjectToWorld(float3(0,0,0))));
                o.shift = eye.xy * 0.23;
                o.facing = eye.z > 0 ? -1 : 1;
                return o;
            }

            float Noise(float2 seed)
            {
                float3 p = frac(seed.xyx * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float Jagged(float y, float seed)
            {
                float k = floor(y);
                return lerp(Noise(float2(k, seed)), Noise(float2(k + 1, seed)), frac(y)) - 0.5;
            }

            float Spine(float y)
            {
                return y * 0.14 + 0.21 * Jagged(y * 4, 5) + 0.05 * Jagged(y * 14, 6);
            }

            float HalfWidth(float y, float side, float t)
            {
                float shape = saturate(1 - abs(y) * (0.46 + 0.54 * abs(y)));
                float cut = Jagged(y * 5, side * 19) * 0.18 + Jagged(y * 24, side * 7) * 0.048;
                return _Width * shape + (cut + 0.008 * sin(t * 2 + y * 6)) * saturate(shape * 5);
            }

            // 옆으로 갈라지는 금은 끝에 가까워질수록 가늘어진다.
            float Branch(float2 p, float side, float origin, float slope, float reach, float open, float t)
            {
                float start = Spine(origin) + side * open * HalfWidth(origin, side, t);
                float u = (p.x - start) * side / reach;
                float bend = u - 1.36 * max(u - 0.33, 0) + 1.7 * max(u - 0.56, 0);
                float branchY = origin + slope * bend + 0.024 * Jagged(u * 8, origin * 47);
                float taper = saturate(open - u);
                return max(abs(p.y - branchY) - 0.006 * taper, max(-u - 0.035, u - open) * reach);
            }

            // 5×7 글꼴을 거리로 계산해 비스듬한 시점에서도 얇은 획을 유지한다.
            float Digit(float2 uv, float bit, float aa)
            {
                float2 p = (frac(uv) - 0.5) * float2(7, 10);
                float2 a = abs(p);
                float ring = max(max(a.x - 2, a.y - 3), (a.x + a.y - 4) * 0.707);
                float stem = max(a.x, a.y - 3);
                float foot = max(a.x - 1.5, abs(p.y + 3));
                float cap = max(abs(p.y - p.x - 3) * 0.707, abs(p.x + 0.75) - 0.75);
                float dist = lerp(abs(ring), min(stem, min(foot, cap)), bit);
                return 1 - smoothstep(0.53 - aa, 0.53 + aa, dist);
            }

            float Binary(float2 p, float t, float pixel)
            {
                // 가까운 층에는 010101001이 반복되고, 먼 층은 열마다 다른 속도로 흐른다.
                float2 uv = p * float2(20, 14) + float2(4.5, 0.5);
                uv.y += t * 0.86;
                float row = floor(uv.y);
                uv.x += 0.8 * sin(row * 14 + t * 0.65);
                float n = floor(uv.x);
                float bit = (n == 1 || n == 3 || n == 5 || n == 8) ? 1 : 0;
                float groupY = abs(frac((uv.y - 0.5) / 7 + 0.5) - 0.5) * 7;
                float mask = (1 - smoothstep(0.36, 0.94, groupY)) * (1 - smoothstep(4.5, 5.7, abs(uv.x - 4.5)));
                float sequence = Digit(uv, bit, pixel * 73) * step(0, n) * step(n, 8) * step(groupY, 0.5);
                float2 farUV = p * float2(33, 23);
                float column = Noise(float2(floor(farUV.x), 33));
                farUV.y += t * (1.8 + column * 3.2);
                float2 cell = floor(farUV);
                float trail = frac(cell.y / 14 + column * 9);
                float value = Noise(cell + floor(t * 3 + column));
                float rain = Digit(farUV, step(0.5, value), pixel * 115);
                rain *= pow(1 - trail, 3) * step(0.27, column);
                rain *= 1 - smoothstep(0.004, 0.009, pixel);
                return (sequence * 0.62 + rain * 0.49 * (1 - mask)) * (1 - smoothstep(0.006, 0.014, pixel));
            }

            // 잡음과 수평 밀림은 틈 안쪽에만 적용하고, 열리는 순간에 더 강하게 만든다.
            float3 Beyond(float2 p, float t, float pixel, float facing, float surge)
            {
                float tick = floor(t * 19);
                float burst = saturate(surge + step(0.73, Noise(float2(floor(t * 4), 11))));
                float band = Noise(float2(floor(p.y * 19), tick));
                float scan = Noise(float2(floor(p.y * 170), tick));
                float tear = _Glitch * (0.09 + burst) * smoothstep(0.76, 0.99, band);
                p.x += tear * (0.12 + 0.07 * scan) * sign(scan - 0.3);
                float horizon = exp2(-abs(p.y) * 7);
                float3 tint = lerp(_Blue.rgb, _Violet.rgb, saturate(0.5 + p.x));
                float3 sky = float3(0.003, 0.004, 0.018) + tint * (0.018 + horizon * 0.12);
                float2 cell = p * 38;
                float id = Noise(floor(cell));
                float2 local = abs(frac(cell) - 0.5);
                float mote = step(max(local.x, local.y), 0.14) * step(0.968, id);
                sky += tint * mote * (0.23 + 0.13 * sin(t * 2 + id * 500));

                float column = floor(p.x * 35);
                float h = Noise(float2(column, 3));
                float tower = step(p.y, 0.28 * h * h) * step(0, p.y);
                sky *= 1 - tower * (0.22 + h * 0.43);
                sky += tint * exp2(-abs(p.y) * 170) * 0.42;
                if (p.y < -0.015)
                {
                    float z = -0.43 / p.y;
                    float2 grid = abs(frac(float2(p.x * 6, 1.2) * z + float2(0.5, t * 0.17)) - 0.5);
                    float lineWidth = clamp(pixel * 4 * z, 0.022, 0.2);
                    float wire = 1 - smoothstep(0, lineWidth, min(grid.x, grid.y));
                    sky += tint * wire * (0.004 / lineWidth) * smoothstep(0.03, 0.24, -p.y);
                }
                float code = Binary(float2(p.x * facing, p.y), t, pixel);
                float snow = Noise(floor(p * float2(115, 210)) + tick);
                sky += (tint + float3(0.12, 0.21, 0.19)) * code * _Code;
                sky *= 1 - tear * 0.62;
                sky += tint * tear * (0.42 * snow + 0.32 * step(0.82, scan));
                return sky;
            }

            // 배경의 원래 위치를 다시 투영하고 카메라 앞을 가로지르는 물체는 복제하지 않는다.
            float4 ShiftScene(float2 plane, float2 offset, float weight)
            {
                float4 projected = TransformObjectToHClip(float3((plane + offset) / 2.8, 0));
                float4 screen = ComputeScreenPos(projected);
                float2 uv = screen.xy / max(screen.w, 0.0001);
                float2 border = saturate(min(uv, 1 - uv) * 40);
                weight *= border.x * border.y;
                if (_CameraDepthTexture_TexelSize.z > 16 && unity_OrthoParams.w == 0)
                {
                    // 축소된 장면 색상의 보간 범위에 전경이 섞이면 원래 화면을 유지한다.
                    float2 pad = _CameraOpaqueTexture_TexelSize.xy * 0.9;
                    float depth = min(LinearEyeDepth(SampleSceneDepth(uv + pad), _ZBufferParams),
                                      LinearEyeDepth(SampleSceneDepth(uv - pad), _ZBufferParams));
                    pad.x = -pad.x;
                    depth = min(depth, min(LinearEyeDepth(SampleSceneDepth(uv + pad), _ZBufferParams),
                                           LinearEyeDepth(SampleSceneDepth(uv - pad), _ZBufferParams)));
                    weight *= smoothstep(-0.03, 0.04, depth - projected.w);
                }
                return float4(SampleSceneColor(uv) * weight, weight);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float t = _Time.y * _Speed;
                float2 p = i.plane;
                float pixel = max(0.001, max(length(ddx(p)), length(ddy(p))));
                // 점화, 균열 전파, 순간적인 팽창, 반동 순으로 진행한다.
                float growth = smoothstep(0.025, 0.38, _Opacity);
                float charge = smoothstep(0, 0.08, _Opacity) * (1 - smoothstep(0.32, 0.51, _Opacity));
                float surge = smoothstep(0.36, 0.49, _Opacity) * (1 - smoothstep(0.57, 0.82, _Opacity));
                float open = 0.045 * growth + 1.065 * smoothstep(0.38, 0.66, _Opacity)
                           - 0.14 * smoothstep(0.66, 0.84, _Opacity) + 0.03 * smoothstep(0.84, 1, _Opacity);
                float y = p.y;
                float tip = growth - abs(y);
                clip(min(_Opacity - 0.001, tip + 0.024));

                // 먼저 세로로 금이 번지고, 그다음 양쪽의 복셀 단면이 벌어진다.
                float x = p.x - Spine(y);
                float side = sign(x);
                float row = floor(y * 32);
                float chip = Noise(float2(row, side * 7));
                float width = open * HalfWidth(y, side, t) * saturate(tip * 12);
                float d = max(abs(x) - width, -tip);
                clip(0.57 - d);

                float2 block = floor(float2(p.x * 19, y * 16));
                float tile = Noise(block);
                float split = open * _Split * saturate(tip * 5);
                float3 tint = lerp(_Blue.rgb, _Violet.rgb, 0.5 + 0.44 * sin(y * 3 + side * 1.6 + t * 0.37));
                float4 col = 0;
                if (d < 0)
                {
                    float2 q = p + i.shift + float2(0, 0.09);
                    col = float4(Beyond(q, t, pixel, i.facing, surge), 1);
                    float bevel = 0.014 + 0.032 * chip + 0.019 * tile;
                    col.rgb = lerp(col.rgb, tint * (0.025 + 0.19 * tile), step(-bevel, d));
                    col.rgb += tint * 0.14 * exp2(14 * d);
                }
                else if (split > 0 && _CameraOpaqueTexture_TexelSize.z > 16)
                {
                    // 균열에 가까운 배경만 조각 단위로 어긋나게 한다.
                    float shard = step(0.76, tile) * saturate(1 - d * 3);
                    float pull = 1 - smoothstep(0.06, 0.49, d);
                    float2 delta = float2(-side * (width * 0.72 + 0.1 * shard), side * 0.072 + 0.12 * shard);
                    col = ShiftScene(p, delta * split * pull, pull * saturate(6 * split));
                    col.rgb *= lerp(float3(1,1,1), 0.55 + 0.36 * tint, shard);
                }

                float edge = 1 - smoothstep(0.001, 0.005 + pixel, abs(d));
                float halo = exp2(-abs(d) * 46);
                float light = edge * 1.08 + halo * (0.24 + chip * 0.21);
                light += (charge + surge) * halo * 0.6;
                light += charge * exp2(-abs(x) * 18 - abs(tip) * 24) * 1.3;
                if (d > 0 && open > 0.06)
                {
                    float branch = min(Branch(p, side, side > 0 ? 0.38 : 0.62, 0.31 - side * 0.08, 0.35 + side * 0.07, open, t),
                                       Branch(p, side, side > 0 ? -0.46 : -0.22, -0.22 - side * 0.07, 0.31 - side * 0.08, open, t));
                    float fork = 1 - smoothstep(-0.003, 0.002 + pixel, branch);
                    float fade = saturate(1 - d / (0.45 * open));
                    light += (fork * 0.86 + 0.13 * exp2(-abs(branch) * 72)) * fade;
                }
                col.rgb += _Glow * light * (tint + 0.27 * edge) * saturate(tip * 30 + 0.6);
                return half4(col);
            }
            ENDHLSL
        }
    }
}
