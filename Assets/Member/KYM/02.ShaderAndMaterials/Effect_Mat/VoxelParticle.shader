Shader "KYM/Effects/VoxelParticle"
{
    Properties
    {
        [MainColor] _BaseColor("기본 색상", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("기본 텍스처", 2D) = "white" {}
        [Toggle(_EMISSION)] _Emission("발광 사용", Float) = 0
        [HDR] _EmissionColor("발광 색상", Color) = (0,0,0,1)
        _EmissionMap("발광 텍스처", 2D) = "white" {}
        [HideInInspector] _SrcBlend("Src", Float) = 1
        [HideInInspector] _DstBlend("Dst", Float) = 0
        [HideInInspector] _SrcBlendAlpha("SrcAlpha", Float) = 1
        [HideInInspector] _DstBlendAlpha("DstAlpha", Float) = 0
        [HideInInspector] _ZWrite("ZWrite", Float) = 1
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _AlphaToMask("AlphaToMask", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vertParticleUnlit
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _SURFACE_TYPE_TRANSPARENT
            #pragma multi_compile_instancing
            #pragma instancing_options procedural:ParticleInstancingSetup
            #pragma multi_compile_fragment _ _EXPOSURE
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/Particles/ParticlesUnlitInput.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/Particles/ParticlesUnlitForwardPass.hlsl"

            half4 Frag(VaryingsParticle input) : SV_Target
            {
                half4 color = fragParticleUnlit(input);
                // 윗면을 밝히고 화면 왼쪽에서 오는 보조광으로 양 옆면을 구분한다.
                half3 n = input.normalWS.xyz;
                half3 face = TransformWorldToViewDir(n);
                half shade = 0.7h + 0.29h * n.y + 0.16h * face.y - 0.3h * face.x;
                // 밝은 불꽃도 그늘진 면에서는 색이 포화되지 않도록 발광을 줄인다.
                half peak = max(1.0h, Max3(color.r, color.g, color.b));
                color.rgb *= shade * lerp(rcp(peak), 1.0h, smoothstep(0.55h, 1.08h, shade));
                return color;
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Particles/Unlit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Particles/Unlit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Particles/Unlit/DEPTHNORMALSONLY"
    }
}
