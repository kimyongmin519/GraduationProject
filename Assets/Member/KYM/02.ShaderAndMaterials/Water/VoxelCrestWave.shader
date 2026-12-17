Shader "KYM/Water/VoxelCrestWave"
{
    Properties
    {
        _WaterColor("파도 몸체 색", Color) = (0.21, 0.39, 0.64, 0.85)
        _CrestColor("파도 꼭대기 색", Color) = (0.47, 0.64, 0.79, 1)
        _WaveHeight("수면 일렁임 높이", Float) = 0.3
        _WaveSpeed("수면 일렁임 속도", Float) = 0.75
        _WaveScale("수면 일렁임 공간 주파수", Float) = 0.8
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Back
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _WaterColor;
                half4 _CrestColor;
                float _WaveHeight;
                float _WaveSpeed;
                float _WaveScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
                // 기존 바닷물의 높이 공식을 사용해 파도 밑면이 수면을 따라가게 한다.
                float phase = _Time.y * _WaveSpeed;
                float localWave = sin((world.x + world.z * 0.73) * _WaveScale + phase);
                world.y += _WaveHeight * (0.35 * localWave + 0.65 * sin(phase * 0.57));
                output.positionCS = TransformWorldToHClip(world);
                half4 tint = lerp(_WaterColor, _CrestColor, input.uv.x);
                tint.rgb *= lerp(0.77, 1.0, input.uv.y);
                output.color = tint * input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return input.color;
            }
            ENDHLSL
        }
    }
}
