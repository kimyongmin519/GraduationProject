Shader "KYM/Tutorial/PathGuide"
{
    Properties
    {
        [HDR] _GuideColor("안내선 색상", Color) = (1.5, 1.0, 0.08, 1)
        _Opacity("투명도", Range(0, 1)) = 1
        _Tiling("기본 화살표 밀도", Range(0.1, 8)) = 1.5
        _ArrowGap("화살표 사이 추가 간격 (m)", Range(0, 5)) = 0
        _FlowSpeed("흐르는 속도", Range(-10, 10)) = 1.2
        _ArrowThickness("화살표 두께", Range(0.02, 0.4)) = 0.12
        _PixelSteps("픽셀 단계 수", Range(4, 64)) = 16
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Name "안내선"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GuideColor;
                float _Opacity;
                float _Tiling;
                float _ArrowGap;
                float _FlowSpeed;
                float _ArrowThickness;
                float _PixelSteps;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float steps = max(4.0, floor(_PixelSteps));
                float cycleLength = 1.0 / _Tiling + _ArrowGap;
                float cyclePosition = frac((input.uv.x - _Time.y * _FlowSpeed) / cycleLength) * cycleLength;
                float phase = cyclePosition * _Tiling;
                // 좌표를 단계화해 복셀에 어울리는 각진 윤곽을 만든다.
                float u = floor(phase * steps) / steps;
                float v = (min(floor(saturate(input.uv.y) * steps), steps - 1.0) + 0.5) / steps;
                float arrowX = 1.0 - abs(v - 0.5) * 2.0;
                float mask = 1.0 - step(_ArrowThickness, abs(u - arrowX));
                mask *= 1.0 - step(1.0, phase);
                half4 color = _GuideColor * input.color;
                color.a *= mask * _Opacity;
                return color;
            }
            ENDHLSL
        }
    }
}
