Shader "KYM/Tutorial/DestinationMarker"
{
    Properties
    {
        _Color("표시 색상", Color) = (1,1,1,1)
        _Opacity("투명도", Range(0, 1)) = 1
        [HDR] _EmissionColor("이미션 색상", Color) = (1,1,1,1)
        _EmissionIntensity("이미션 세기", Range(0,8)) = 0
        _PixelCount("픽셀 격자 수", Range(16,64)) = 32
        [Enum(Pin,0,Ring,1)] _Mode("표시 형태", Float) = 0
        _RingWidth("원 두께", Range(0.01,0.15)) = 0.035
        _BobHeight("핀 상하 이동 폭", Float) = 0.06
        _Speed("맥동 속도", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _EmissionColor;
                float _Opacity;
                float _Mode, _RingWidth, _BobHeight, _Speed, _PixelCount, _EmissionIntensity;
            CBUFFER_END
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                if (_Mode < 0.5)
                {
                    // 카메라 축으로 면을 구성해 핀을 정면으로 표시한다.
                    float3 center = TransformObjectToWorld(float3(0,0,0));
                    float2 scale = float2(length(GetObjectToWorldMatrix()._m00_m10_m20),
                        length(GetObjectToWorldMatrix()._m01_m11_m21));
                    float3 right = UNITY_MATRIX_I_V._m00_m10_m20;
                    float3 up = UNITY_MATRIX_I_V._m01_m11_m21;
                    positionWS = center + right * input.positionOS.x * scale.x
                        + up * input.positionOS.y * scale.y;
                    positionWS.y += sin(_Time.y * _Speed) * max(_BobHeight,0);
                }
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = input.uv;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float pixels = max(round(_PixelCount),16);
                float2 p = (floor(input.uv * pixels) + 0.5) / pixels - 0.5;
                float mask;
                half3 color = _Color.rgb;
                float opacity = _Color.a;
                if (_Mode < 0.5)
                {
                    float2 head = p - float2(0,0.16);
                    float distanceSquared = dot(head,head);
                    float disc = step(distanceSquared,0.29 * 0.29);
                    float tipDistance = max(abs(p.x) - (p.y + 0.46) * (0.278 / 0.54),
                        max(p.y - 0.08, -0.46 - p.y));
                    mask = max(disc,step(tipDistance,0));
                    mask *= step(0.125 * 0.125,distanceSquared);
                }
                else
                {
                    float radiusSquared = dot(p,p);
                    float pulse = 0.5 + 0.5 * sin(_Time.y * _Speed);
                    float innerRadius = max(0.39 - _RingWidth,0);
                    float outerRadius = 0.39 + _RingWidth;
                    mask = step(innerRadius * innerRadius,radiusSquared)
                        * step(radiusSquared,outerRadius * outerRadius);
                    opacity *= lerp(0.65,1.0,pulse);
                }
                clip(mask - 0.001);
                color += _EmissionColor.rgb * max(_EmissionIntensity,0);
                return half4(color,mask * opacity * _Opacity);
            }
            ENDHLSL
        }
    }
}
