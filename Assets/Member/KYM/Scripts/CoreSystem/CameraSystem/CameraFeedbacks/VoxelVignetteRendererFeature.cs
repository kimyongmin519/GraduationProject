using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    public class VoxelVignetteRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] private Shader vignetteShader;
        private Material _material;
        private VignettePass _pass;

        public override void Create()
        {
            CoreUtils.Destroy(_material);
            if (vignetteShader == null) return;
            _material = CoreUtils.CreateEngineMaterial(vignetteShader);
            _pass = new VignettePass(_material);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_material == null || !renderingData.cameraData.postProcessEnabled) return;
            if (!VolumeManager.instance.stack.GetComponent<VoxelVignette>().IsActive()) return;
            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing) => CoreUtils.Destroy(_material);

        private class VignettePass : ScriptableRenderPass
        {
            private static readonly int ColorHash = Shader.PropertyToID("_VignetteColor");
            private static readonly int SettingsHash = Shader.PropertyToID("_VignetteSettings");
            private static readonly int ShapeHash = Shader.PropertyToID("_VignetteShape");
            private readonly Material _material;
            private readonly MaterialPropertyBlock _properties;

            public VignettePass(Material material)
            {
                _material = material;
                _properties = new MaterialPropertyBlock();
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
                requiresIntermediateTexture = true;
                ConfigureInput(ScriptableRenderPassInput.Color);
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var effect = VolumeManager.instance.stack.GetComponent<VoxelVignette>();
                var resources = frameData.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer || !effect.IsActive()) return;
                var cameraData = frameData.Get<UniversalCameraData>();
                _properties.SetColor(ColorHash, effect.color.value);
                _properties.SetVector(SettingsHash, new Vector4(effect.intensity.value,
                    effect.blockSize.value, effect.colorSteps.value, cameraData.cameraTargetDescriptor.width));
                _properties.SetVector(ShapeHash, new Vector4(effect.innerRadius.value,
                    effect.softness.value, cameraData.cameraTargetDescriptor.height, 0f));

                TextureHandle source = resources.activeColorTexture;
                var descriptor = renderGraph.GetTextureDesc(source);
                descriptor.name = "복셀 비네트";
                descriptor.clearBuffer = false;
                TextureHandle destination = renderGraph.CreateTexture(descriptor);
                var parameters = new RenderGraphUtils.BlitMaterialParameters(source, destination,
                    _material, 0, _properties, 0, 0,
                    geometry: RenderGraphUtils.FullScreenGeometryType.ProceduralTriangle);
                renderGraph.AddBlitPass(parameters, passName: "복셀 비네트");
                resources.cameraColor = destination;
            }
        }
    }
}
