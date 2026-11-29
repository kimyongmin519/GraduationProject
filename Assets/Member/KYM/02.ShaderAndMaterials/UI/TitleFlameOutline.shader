Shader "KYM/UI/TitleFlameOutline"
{
    Properties
    {
        [PerRendererData] _MainTex("글자 실루엣 마스크", 2D) = "black" {}
        _Color("전체 색상", Color) = (1,1,1,1)
        [HDR] _HotColor("글자 주변 밝은 색", Color) = (1,0.8,0.25,1)
        [HDR] _FlameColor("불꽃 색", Color) = (1,0.27,0.025,1)
        [HDR] _TipColor("불꽃 끝 색", Color) = (0.85,0.055,0.005,1)
        _FlameHeight("불꽃 높이 (UI 픽셀)", Range(0,40)) = 14
        _Thickness("윤곽 두께 (UI 픽셀)", Range(0,8)) = 2
        _PixelSize("픽셀 크기 (UI 픽셀)", Range(1,8)) = 2
        _Speed("일렁임 속도", Range(0,8)) = 2
        _Brightness("밝기", Range(0,8)) = 1.4
        [HideInInspector] _StencilComp("스텐실 비교", Float) = 8
        [HideInInspector] _Stencil("스텐실 번호", Float) = 0
        [HideInInspector] _StencilOp("스텐실 처리", Float) = 0
        [HideInInspector] _StencilWriteMask("스텐실 쓰기 마스크", Float) = 255
        [HideInInspector] _StencilReadMask("스텐실 읽기 마스크", Float) = 255
        [HideInInspector] _ColorMask("색상 쓰기 마스크", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip("알파 잘라내기", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            Name "PixelFlameOutline"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Color, _HotColor, _FlameColor, _TipColor;
            float _FlameHeight, _Thickness, _PixelSize, _Speed, _Brightness;
            float4 _ClipRect;
            float _UIMaskSoftnessX, _UIMaskSoftnessY;
            struct Attributes
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 mask : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                output.color = input.color * _Color;
                float2 pixelSize = output.vertex.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                output.mask = float4(input.vertex.xy * 2 - rect.xy - rect.zw,
                    0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                return output;
            }
            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1,311.7))) * 43758.5453);
            }
            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1,0)), f.x),
                    lerp(Hash(cell + float2(0,1)), Hash(cell + 1), f.x), f.y);
            }
            float Silhouette(float2 pixel)
            {
                return step(0.4, tex2D(_MainTex, pixel * _MainTex_TexelSize.xy).a);
            }
            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 pixel = (floor(input.uv * _MainTex_TexelSize.zw / _PixelSize) + 0.5) * _PixelSize;
                float inside = Silhouette(pixel);
                float width = _Thickness;
                float outline = 0;
                outline = max(outline, Silhouette(pixel + float2(width,0)));
                outline = max(outline, Silhouette(pixel - float2(width,0)));
                outline = max(outline, Silhouette(pixel + float2(0,width)));
                outline = max(outline, Silhouette(pixel - float2(0,width)));
                outline = max(outline, Silhouette(pixel + float2(width,width) * 0.707));
                outline = max(outline, Silhouette(pixel - float2(width,width) * 0.707));
                outline = max(outline, Silhouette(pixel + float2(width,-width) * 0.707));
                outline = max(outline, Silhouette(pixel + float2(-width,width) * 0.707));

                // 글자 마스크를 위로 연장해 불꽃을 만들고, 글자 내부는 비워 둔다.
                float time = floor(_Time.y * 12) / 12 * _Speed;
                float noise = Noise(float2(pixel.x * 0.16, pixel.y * 0.05 - time));
                float height = _FlameHeight * (0.2 + noise * 0.8);
                float flame = 0;
                float tip = 0;
                [unroll]
                for (int i = 1; i <= 6; i++)
                {
                    float fraction = i / 6.0;
                    float sway = (noise - 0.5) * _FlameHeight * 0.2 * fraction;
                    float support = Silhouette(pixel - float2(sway, height * fraction));
                    flame = max(flame, support);
                    tip = max(tip, support * fraction);
                }
                float alpha = max(outline, flame) * (1 - inside) * input.color.a;
                #ifdef UNITY_UI_CLIP_RECT
                    float2 mask = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
                    alpha *= mask.x * mask.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(alpha - 0.001);
                #endif
                float3 flameColor = lerp(_FlameColor.rgb, _TipColor.rgb, tip * tip);
                flameColor = lerp(flameColor, _HotColor.rgb, outline * 0.85);
                return float4(flameColor * input.color.rgb * _Brightness * alpha, alpha);
            }
            ENDCG
        }
    }
}
