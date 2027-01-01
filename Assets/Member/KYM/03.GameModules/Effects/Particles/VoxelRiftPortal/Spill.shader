Shader "KYM/Effects/VoxelRift/Spill"
{
    Properties
    {
        _Opacity("열림 진행도", Range(0, 1)) = 1
        [HDR] _Glow("바닥 잔광", Color) = (0.22, 0.15, 1, 1)
        _Strength("밝기", Range(0, 1)) = 0.32
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend One One
            ZWrite Off
            Cull Off
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Glow;
                float _Strength, _Opacity;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 plane : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.plane = positionOS.xy * 2;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 cell = floor(i.plane * float2(16, 11));
                float h = frac(sin(dot(cell, float2(41.2, 53.1))) * 129.19);
                float fade = saturate(1 - length(i.plane));
                float glow = (0.67 + h * 0.33) * fade * fade * smoothstep(0.3, 1, _Opacity);
                return half4(_Glow.rgb * glow * _Strength, 0);
            }
            ENDHLSL
        }
    }
}
