Shader "KYM/Glitch Spirit Aura"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="TransparentCutout" }
        ZWrite On
        Cull Back
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Input
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varying
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float light : TEXCOORD1;
            };



            Varying vert(Input v)
            {
                Varying o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                o.light = saturate(dot(UnityObjectToWorldNormal(v.normal), normalize(float3(-.4,.8,-.6))));
                return o;
            }

            float4 frag(Varying i) : SV_Target
            {
                // 입자는 크기가 줄면서 사라지고, 겹치는 면은 불투명하게 유지한다.
                clip(i.color.a-.15);
                float2 edge = min(i.uv,1-i.uv);
                float rim = 1-step(.045,min(edge.x,edge.y));
                float3 rgb = i.color.rgb * (.32+.86*i.light);
                return float4(lerp(rgb,float3(.20,.82,1),rim*.42), 1);
            }
            ENDHLSL
        }
    }
}

