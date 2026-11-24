Shader "Hidden/KYM/CameraFeedback/VoxelVignette"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "VoxelVignette"
            ZWrite Off ZTest Always Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _VignetteColor;
            float4 _VignetteSettings;
            float4 _VignetteShape;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float2 screenSize = float2(_VignetteSettings.w, _VignetteShape.z);
                float blockSize = max(1.0, _VignetteSettings.y * screenSize.y / 1080.0);
                float2 gridUV = (floor(uv * screenSize / blockSize) + 0.5) * blockSize / screenSize;
                float2 p = abs(gridUV - 0.5) * 2.0;
                // 원보다 각진 사각형으로 중앙 시야를 남긴다.
                float distance = pow(pow(p.x, 4.0) + pow(p.y, 4.0), 0.25);
                float mask = smoothstep(_VignetteShape.x, _VignetteShape.x + _VignetteShape.y, distance);
                mask = floor(mask * _VignetteSettings.z + 0.5) / _VignetteSettings.z;
                source.rgb = lerp(source.rgb, _VignetteColor.rgb, saturate(mask * _VignetteSettings.x));
                return source;
            }
            ENDHLSL
        }
    }
}
