Shader "KYM/Spirit Interference"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        _Noise ("Surface static", Range(0, 1)) = .1
        _Haze ("Haze", Range(0, .3)) = .11
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float _Noise;
            float _Haze;
        CBUFFER_END

        struct Varyings
        {
            float4 position : SV_POSITION;
            float3 normal : TEXCOORD0;
            float2 uv : TEXCOORD1;
            float3 world : TEXCOORD2;
        };

        float Hash(float2 p)
        {
            float3 q = frac(p.xyx * float3(.1031,.1030,.0973));
            q += dot(q, q.yzx + 33.33);
            return frac((q.x + q.y) * q.z);
        }

        Varyings Vert(float4 vertex : POSITION, float3 normal : NORMAL, float2 uv : TEXCOORD0)
        {
            Varyings o;
            o.world = TransformObjectToWorld(vertex.xyz);
            o.position = TransformWorldToHClip(o.world);
            o.normal = TransformObjectToWorldNormal(normal);
            o.uv = uv;
            return o;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Surface
            half4 Surface(Varyings i) : SV_Target
            {
                float tick = floor(_Time.y * 15);
                float row = floor(i.world.y * 66);
                float signal = Hash(float2(row,tick));
                float burst = step(.88,signal) * _Noise;
                float grain = Hash(floor(i.position.xy / 2) + tick);
                float2 uv = i.uv + float2((signal-.94)*burst,0);
                float3 color = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb;
                float light = saturate(dot(normalize(i.normal),normalize(float3(-.48,.85,-.58))));
                color *= .54 + .72 * light;
                color += float3(.01,.32,.59) * (burst + _Noise * (.10*grain + .09*signal));
                return half4(color,1 - _Haze * (.5 + grain*.3) - burst*.19);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
