Shader "KYM/Spirit Echo"
{
    Properties
    {
        _Phase ("Orbit phase", Float) = 0
        _Tint ("Echo color", Color) = (0,.65,1,.25)
        _Radius ("Orbit radius", Range(0,.25)) = .108
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-5" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Phase;
                float _Radius;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float height : TEXCOORD1;
            };

            float Noise(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031,.1030,.0973));
                q += dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }

            Varyings Vert(float3 vertex : POSITION, float3 normal : NORMAL)
            {
                Varyings o;
                float t = _Time.y;
                float angle = t * 2.7 + _Phase;
                float jump = Noise(float2(floor(t*13),_Phase));
                float radius = _Radius * (.92 + .45 * step(.79,jump));
                float3 world = TransformObjectToWorld(vertex);
                world += radius * float3(cos(angle),.49*sin(angle*2+t),sin(angle));
                o.position = TransformWorldToHClip(world);
                o.normal = TransformObjectToWorldNormal(normal);
                o.height = world.y;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float row = floor(i.height*46);
                float signal = Noise(float2(row+_Phase,floor(_Time.y*12)));
                float light = saturate(dot(normalize(i.normal),normalize(float3(-.45,.82,-.53))));
                float3 color = _Tint.rgb * (.46 + light);
                float opacity = _Tint.a * (.68 + .27*sin(_Time.y*5+_Phase) + .85*step(.84,signal));
                return half4(color,opacity);
            }
            ENDHLSL
        }
    }
}
