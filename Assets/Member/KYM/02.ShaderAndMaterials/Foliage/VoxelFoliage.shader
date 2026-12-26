Shader "KYM/Environment/VoxelFoliage"
{
    Properties
    {
        [MainTexture] _BaseMap("기본 텍스처", 2D) = "white" {}
        [MainColor] _BaseColor("기본 색상", Color) = (1,1,1,1)
        _Cutoff("투명도 잘라내기", Range(0,1)) = 0.5
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("면 표시 (0 양면)", Float) = 0
        _Smoothness("매끄러움", Range(0,1)) = 0.1
        _RootHeight("고정 시작 높이 (로컬 Y)", Float) = 0
        _HeightRange("흔들림 전환 높이 (로컬)", Float) = 1
        _BottomColor("밑부분 색상", Color) = (0.8,0.88,0.8,1)
        _TopColor("윗부분 색상", Color) = (1,1,1,1)
        _WindDirection("바람 방향 (월드 XZ)", Vector) = (1,0,0.3,0)
        _WindStrength("바람 세기 (월드 거리)", Range(0,1)) = 0.1
        _WindSpeed("바람 속도", Range(0,5)) = 1
        _WindScale("바람 공간 주파수", Range(0,2)) = 0.25
        _FlutterStrength("잔떨림 세기 (월드 거리)", Range(0,0.2)) = 0.015
        _FlutterSpeed("잔떨림 속도", Range(0,15)) = 5
        _BackLight("역광 밝기", Range(0,1)) = 0.2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" "DisableBatching"="True" "UniversalMaterialType"="ComplexLit" }
        Cull [_Cull]
        Blend One Zero
        ZWrite On
        ZTest LEqual
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor, _BottomColor, _TopColor;
            float4 _WindDirection;
            float _RootHeight, _HeightRange, _WindStrength, _WindSpeed, _WindScale;
            float _FlutterStrength, _FlutterSpeed;
            half _Cutoff, _Smoothness, _BackLight;
        CBUFFER_END
        float3 _LightDirection;
        float3 _LightPosition;
        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            half height : TEXCOORD3;
            half fog : TEXCOORD4;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };
        float HeightWeight(float y)
        {
            return saturate((y - _RootHeight) / max(_HeightRange, 0.0001));
        }
        float3 WindPositionAtTime(float3 positionOS, float4x4 objectToWorld, float animationTime)
        {
            float3 world = mul(objectToWorld, float4(positionOS, 1)).xyz;
            float height = HeightWeight(positionOS.y);
            float weight = height * height;
            float2 direction = _WindDirection.xz;
            float lengthSquared = dot(direction, direction);
            direction *= rsqrt(max(lengthSquared, 0.0001));
            float3 pivot = mul(objectToWorld, float4(0,0,0,1)).xyz;
            float phase = dot(pivot.xz, float2(0.73,1.17)) * _WindScale;
            float time = animationTime * _WindSpeed;
            float sway = sin(time + phase) * 0.7 + sin(time * 0.47 + phase * 1.31) * 0.3;
            float flutter = sin(animationTime * _FlutterSpeed + dot(world, float3(1.7,0.9,2.3))) * _FlutterStrength;
            float2 offset = direction * sway * _WindStrength + float2(-direction.y,direction.x) * flutter;
            world.xz += offset * weight;
            return world;
        }
        float3 WindPosition(float3 positionOS)
        {
            return WindPositionAtTime(positionOS, GetObjectToWorldMatrix(), _Time.y);
        }
        Varyings FoliageVertex(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input,output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            output.positionWS = WindPosition(input.positionOS.xyz);
            // 같은 변형을 인접한 접선에도 적용해 조명과 그림자의 법선을 맞춘다.
            float3 normal = normalize(input.normalOS);
            float3 axis = abs(normal.y) < 0.9 ? float3(0,1,0) : float3(1,0,0);
            float3 tangent = normalize(cross(axis,normal));
            float3 bitangent = cross(normal,tangent);
            float3 dt = WindPosition(input.positionOS.xyz + tangent * 0.002) - output.positionWS;
            float3 db = WindPosition(input.positionOS.xyz + bitangent * 0.002) - output.positionWS;
            float3 computed = cross(dt,db) * GetOddNegativeScale();
            output.normalWS = normalize(computed);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            output.uv = TRANSFORM_TEX(input.uv,_BaseMap);
            output.height = HeightWeight(input.positionOS.y);
            output.fog = ComputeFogFactor(output.positionCS.z);
            return output;
        }
        half4 Surface(Varyings input)
        {
            half4 sample = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,input.uv) * _BaseColor;
            clip(sample.a - _Cutoff);
            sample.rgb *= lerp(_BottomColor.rgb,_TopColor.rgb,input.height);
            return sample;
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex FoliageVertex
            #pragma fragment ForwardFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            half4 ForwardFragment(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = Surface(input);
                half3 normal = normalize(input.normalWS) * IS_FRONT_VFACE(face,1.0,-1.0);
                InputData data = (InputData)0;
                data.positionWS = input.positionWS;
                data.normalWS = normal;
                data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                data.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    // 프래그먼트의 SV_POSITION은 클립 좌표가 아닌 화면 픽셀 좌표다.
                    data.shadowCoord = float4(GetNormalizedScreenSpaceUV(input.positionCS), 0, 1);
                #endif
                data.bakedGI = SampleSH(normal);
                data.vertexLighting = VertexLighting(input.positionWS,normal);
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                data.shadowMask = half4(1,1,1,1);
                SurfaceData surface = (SurfaceData)0;
                surface.albedo = color.rgb;
                surface.alpha = 1;
                surface.normalTS = half3(0,0,1);
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                Light sun = GetMainLight(data.shadowCoord);
                surface.emission = color.rgb * sun.color * saturate(dot(-normal,sun.direction))
                    * _BackLight * sun.distanceAttenuation * sun.shadowAttenuation;
                half4 result = UniversalFragmentPBR(data,surface);
                result.rgb = MixFog(result.rgb,input.fog);
                return result;
            }
            ENDHLSL
        }
        Pass
        {
            Name "GBuffer"
            Tags { "LightMode"="UniversalGBuffer" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma exclude_renderers gles3 glcore
            #pragma vertex FoliageVertex
            #pragma fragment GBufferFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_fragment _ _RENDER_PASS_ENABLED
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/GBufferOutput.hlsl"
            // 직접 조명은 ForwardLit에서 처리하고, 간접광·안개에는 변형된 표면을 제공한다.
            GBufferFragOutput GBufferFragment(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = Surface(input);
                InputData data = (InputData)0;
                data.positionWS = input.positionWS;
                data.positionCS = input.positionCS;
                data.normalWS = normalize(input.normalWS) * IS_FRONT_VFACE(face,1.0,-1.0);
                data.shadowMask = half4(1,1,1,1);
                BRDFData brdf;
                half alpha = 1;
                InitializeBRDFData(color.rgb, 0, half3(0,0,0), _Smoothness, alpha, brdf);
                return PackGBuffersBRDFData(brdf, data, _Smoothness, half3(0,0,0), 1);
            }
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/GBufferOutputFormat.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "MotionVectors"
            Tags { "LightMode"="MotionVectors" }
            ColorMask RG
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex MotionVertex
            #pragma fragment MotionFragment
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MotionVectorsCommon.hlsl"
            struct MotionVaryings
            {
                float4 positionCS : SV_POSITION;
                float4 currentCS : TEXCOORD0;
                float4 previousCS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            MotionVaryings MotionVertex(Attributes input)
            {
                MotionVaryings output = (MotionVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 currentWS = WindPosition(input.positionOS.xyz);
                float3 previousWS = WindPositionAtTime(input.positionOS.xyz, UNITY_PREV_MATRIX_M, _LastTimeParameters.x);
                output.positionCS = TransformWorldToHClip(currentWS);
                output.currentCS = mul(_NonJitteredViewProjMatrix, float4(currentWS, 1));
                output.previousCS = mul(_PrevViewProjMatrix, float4(previousWS, 1));
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }
            float4 MotionFragment(MotionVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half alpha = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a * _BaseColor.a;
                clip(alpha - _Cutoff);
                return float4(CalcNdcMotionVectorFromCsPositions(input.currentCS, input.previousCS), 0, 0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            Varyings ShadowVertex(Attributes input)
            {
                Varyings output = FoliageVertex(input);
                float3 lightDirection = _LightDirection;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    lightDirection = normalize(_LightPosition - output.positionWS);
                #endif
                output.positionCS = TransformWorldToHClip(ApplyShadowBias(output.positionWS,output.normalWS,lightDirection));
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z,UNITY_NEAR_CLIP_VALUE * output.positionCS.w);
                #else
                    output.positionCS.z = max(output.positionCS.z,UNITY_NEAR_CLIP_VALUE * output.positionCS.w);
                #endif
                return output;
            }
            half4 DepthFragment(Varyings input) : SV_Target { Surface(input); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex FoliageVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            half4 DepthFragment(Varyings input) : SV_Target { Surface(input); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex FoliageVertex
            #pragma fragment NormalFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            half4 NormalFragment(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                Surface(input);
                half3 normal = normalize(input.normalWS) * IS_FRONT_VFACE(face,1.0,-1.0);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 oct = PackNormalOctQuadEncode(normal);
                    return half4(PackFloat2To888(saturate(oct * 0.5 + 0.5)),0);
                #else
                    return half4(normal,0);
                #endif
            }
            ENDHLSL
        }
    }
}

