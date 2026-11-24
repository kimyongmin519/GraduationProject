Shader "Hidden/KYM/CameraFeedback/ScreenDistortion"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "ScreenDistortion"
            ZWrite Off ZTest Always Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            int _FeedbackDistortionCount;
            float _FeedbackDistortionAspect;
            float4 _FeedbackDistortionAreas[4];
            float4 _FeedbackDistortionWaves[4];

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float2 aspect = float2(_FeedbackDistortionAspect, 1.0);
                float2 offset = 0;
                for (int i = 0; i < _FeedbackDistortionCount; i++)
                {
                    float4 area = _FeedbackDistortionAreas[i];
                    float2 center = area.xy;
                    float2 direction = (uv - center) * aspect;
                    float distance = length(direction);
                    float mask = saturate(1.0 - distance / area.z);
                    mask *= mask;
                    float phase = distance / area.z * 25.0 - _FeedbackDistortionWaves[i].x;
                    float2 radial = direction / max(distance, 0.0001);
                    float2 tangent = float2(-radial.y, radial.x);
                    offset += (radial * sin(phase) + tangent * cos(phase) * 0.35)
                        * area.w * mask / aspect;
                }
                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, saturate(uv + offset));
            }
            ENDHLSL
        }
    }
}
