Shader "KYM/Spirit Blue Fire"
{
    Properties
    {
        _Width ("Flame width", Range(.01,.14)) = .076
        _Intensity ("Intensity", Range(0,2)) = .92
        [HideInInspector] _Center ("Mesh center", Vector) = (0,0,0,0)
        [HideInInspector] _Extent ("Mesh extent", Vector) = (1,1,1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-2" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Center;
                float4 _Extent;
                float _Width;
                float _Intensity;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 offsetOS : TEXCOORD0;
                float3 rayOS : TEXCOORD1;
                float2 noiseUV : TEXCOORD2;
            };

            Varyings Vert(float3 vertex : POSITION)
            {
                Varyings o;
                o.offsetOS = (vertex-_Center.xyz) * (1+2.65*_Width/_Extent.xyz);
                float3 world = TransformObjectToWorld(o.offsetOS+_Center.xyz);
                o.position = TransformWorldToHClip(world);
                // 원근 카메라에서는 픽셀마다 시선 방향이 달라지므로 정규화 전에 보간한다.
                o.rayOS = TransformWorldToObjectDir(GetWorldSpaceViewDir(world),false);
                // 화면 방향은 유지하고 부모의 배율은 제거해 격자와 불꽃 폭을 같은 모델 단위로 맞춘다.
                float3 viewRight = normalize(UNITY_MATRIX_MV[0].xyz);
                float3 viewUp = normalize(UNITY_MATRIX_MV[1].xyz);
                o.noiseUV = float2(dot(viewRight,o.offsetOS),dot(viewUp,o.offsetOS));
                return o;
            }

            // 시선과 모서리를 포함하는 평면에서 원본 복셀까지의 부호 있는 거리
            float EdgeDistance(float2 offset, float2 ray, float2 extent)
            {
                float2 n = float2(-ray.y,ray.x);
                float lengthSq = dot(n,n);
                if (lengthSq < 1e-10)
                    return -1;
                return (abs(dot(offset,n))-dot(extent,abs(n))) * rsqrt(lengthSq);
            }
            float Hash(float2 p)
            {
                float3 q = frac(p.xyx*float3(.1031,.103,.0973));
                q += dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = smoothstep(0,1,frac(p));
                return lerp(lerp(Hash(cell),Hash(cell+float2(1,0)),f.x),
                            lerp(Hash(cell+float2(0,1)),Hash(cell+1),f.x),f.y);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 r = normalize(i.rayOS);
                float3 q = i.offsetOS;
                float dx = EdgeDistance(q.yz,r.yz,_Extent.yz);
                float dy = EdgeDistance(q.xz,r.xz,_Extent.xz);
                float dz = EdgeDistance(q.xy,r.xy,_Extent.xy);
                float d = max(dx,max(dy,dz));
                // 화면을 향한 격자의 중심에서 바깥 불꽃의 경계를 판정한다.
                float2 p = i.noiseUV;
                float2 grid = (floor(p*40)+.5)/40;
                float2 pixel = float2(ddx(p.x),ddy(p.y));
                float2 gradient = float2(ddx(d),ddy(d))*pixel/max(pixel*pixel,1e-10);
                float cellDistance = max(0,d+dot(grid-p,gradient))/_Width;
                // 경계를 반 픽셀 겹쳐 먼 거리에서도 틈이 생기지 않게 한다.
                clip(d + .5*fwidth(d));
                // 조각난 불꽃이 수평으로 밀릴 때도 안쪽 발광선은 몸에 붙어 있다.
                float tick = floor(_Time.y*13);
                float row = floor(grid.y*40);
                float signal = Hash(float2(row,tick));
                float tear = step(.87,signal);
                float shift = tear * (.42+.56*Hash(float2(tick,row)));
                grid.x += shift*_Width*sign(grid.x);
                float2 uv = grid*float2(17,6);
                uv.y -= _Time.y*3.3;
                uv.x += .32*sin(uv.y*1.7+_Time.y*2);
                float flicker = .72*Noise(uv)+.28*Noise(uv*2.45);
                float upper = smoothstep(-.22,.28,grid.y);
                float width = .28+(.86+1.45*upper)*flicker*flicker;
                float distance = max(0,d)/_Width;
                float t = max(0,cellDistance-shift*.67)/width;
                // 잔광 대신 밝기가 다른 세 층으로 불꽃의 윤곽을 유지한다.
                float core = 1-step(.16,distance);
                clip(max(core-.5,.86-t));
                float3 color = lerp(float3(.015,.12,.86),float3(.02,.55,1),1-step(.49,t));
                color = lerp(color,float3(.29,.27,1),tear*.67);
                color = lerp(color,float3(.42,.96,1),core);
                float alpha = saturate(_Intensity);
                return half4(color*_Intensity,alpha);
            }
            ENDHLSL
        }
    }
}


