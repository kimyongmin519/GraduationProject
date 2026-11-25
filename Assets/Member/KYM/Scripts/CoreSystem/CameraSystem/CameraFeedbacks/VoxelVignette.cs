using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [Serializable, VolumeComponentMenu("KYM/복셀 비네트")]
    [SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
    public sealed class VoxelVignette : VolumeComponent, IPostProcessComponent
    {
        [Tooltip("화면 가장자리에 입힐 색상입니다.")]
        public ColorParameter color = new(new Color(0.4f, 0.015f, 0.025f), false, false, true);
        [Tooltip("비네트의 최대 불투명도입니다.")]
        public ClampedFloatParameter intensity = new(0f, 0f, 1f);
        [Tooltip("1080 높이 화면 기준 픽셀 블록 크기입니다. 커질수록 테두리가 각져 보입니다.")]
        public ClampedIntParameter blockSize = new(12, 1, 64);
        [Tooltip("가장자리 색 농도의 단계 수입니다. 적을수록 층이 뚜렷합니다.")]
        public ClampedIntParameter colorSteps = new(6, 2, 32);
        [Tooltip("중앙에서 효과가 시작되는 거리입니다. 1이면 화면 변 부근입니다.")]
        public ClampedFloatParameter innerRadius = new(0.55f, 0f, 1f);
        [Tooltip("중앙에서 가장자리로 번지는 폭입니다.")]
        public ClampedFloatParameter softness = new(0.65f, 0.01f, 1f);

        public bool IsActive() => intensity.value > 0f;
    }
}
