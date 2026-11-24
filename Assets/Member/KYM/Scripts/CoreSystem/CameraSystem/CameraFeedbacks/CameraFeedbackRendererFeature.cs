using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    public class CameraFeedbackRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] private Shader distortionShader;
        private Material _material;
        private DistortionPass _pass;

        public override void Create()
        {
            CoreUtils.Destroy(_material);
            if (distortionShader == null) return;
            _material = CoreUtils.CreateEngineMaterial(distortionShader);
            _pass = new DistortionPass(_material);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_material == null || renderingData.cameraData.cameraType != CameraType.Game
                || !ScreenDistortionController.HasActiveEffects(renderingData.cameraData.camera)) return;
            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing) => CoreUtils.Destroy(_material);

        private class DistortionPass : ScriptableRenderPass
        {
            private readonly Material _material;
            private readonly MaterialPropertyBlock _properties;

            public DistortionPass(Material material)
            {
                _material = material;
                _properties = new MaterialPropertyBlock();
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture = true;
                ConfigureInput(ScriptableRenderPassInput.Color);
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var camera = frameData.Get<UniversalCameraData>().camera;
                var resources = frameData.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer
                    || !ScreenDistortionController.TryWriteProperties(camera, _properties)) return;

                TextureHandle source = resources.activeColorTexture;
                var descriptor = renderGraph.GetTextureDesc(source);
                descriptor.name = "카메라 피드백 왜곡";
                descriptor.clearBuffer = false;
                TextureHandle destination = renderGraph.CreateTexture(descriptor);
                var parameters = new RenderGraphUtils.BlitMaterialParameters(
                    source, destination, _material, 0, _properties, 0, 0,
                    geometry: RenderGraphUtils.FullScreenGeometryType.ProceduralTriangle);
                renderGraph.AddBlitPass(parameters, passName: "카메라 부분 왜곡");
                resources.cameraColor = destination;
            }
        }
    }
}
