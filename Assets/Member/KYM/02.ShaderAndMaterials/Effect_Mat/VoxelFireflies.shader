Shader "KYM/Effects/VoxelFireflies"
{
    Properties
    {
        [HDR] _GlowColor("발광 색상 (HDR)", Color) = (3,3,3,1)
        _CoreSize("중심 빛 크기", Range(0.1,0.8)) = 0.3
        _HaloStrength("사각 잔광 세기", Range(0,0.5)) = 0.12
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend SrcAlpha One
            ZWrite Off
            ZTest LEqual
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;
                half _CoreSize;
                half _HaloStrength;
            CBUFFER_END
            struct Attributes
            {
                float4 positionOS : POSITION;
                half3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color * _GlowColor;
                half3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color.rgb *= 0.55h + 0.25h * abs(normalWS.x) + 0.4h * normalWS.y;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                // 텍스처 없이 중심과 두 단계의 네모난 잔광을 그린다.
                float2 offset = abs(input.uv * 2 - 1);
                float distance = max(offset.x, offset.y);
                half core = 1 - step(_CoreSize, distance);
                half halo = lerp(_HaloStrength * 0.25, _HaloStrength, 1 - step(0.65, distance));
                half glow = lerp(halo, 1, core);
                return half4(input.color.rgb * glow, input.color.a);
            }
            ENDHLSL
        }
    }
}
