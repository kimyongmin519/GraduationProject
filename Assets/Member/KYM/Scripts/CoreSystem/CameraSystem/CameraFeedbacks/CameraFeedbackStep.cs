using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class CameraFeedbackMenuAttribute : Attribute
    {
        public string Path { get; }
        public CameraFeedbackMenuAttribute(string path) => Path = path;
    }

    [Serializable]
    public abstract class CameraFeedbackStep
    {
        [Tooltip("프리셋 재생 시작부터 이 효과가 시작되기까지의 실제 시간.")]
        [Min(0f)] public float startTime;

        [Tooltip("효과의 실제 지속 시간.")]
        [Min(0.01f)] public float duration = 0.2f;
    }

    [Serializable]
    [CameraFeedbackMenu("카메라/흔들림")]
    public class CameraShakeStep : CameraFeedbackStep
    {
        [Min(0f)] public float strength = 0.2f;
        [Min(0f)] public float frequency = 20f;

        [Tooltip("카메라 기준 축별 흔들림 비중.")]
        public Vector3 axisWeight = new(1f, 1f, 0f);

        public AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    }

    [Serializable]
    [CameraFeedbackMenu("시간/슬로우·프리즈")]
    public class TimeScaleStep : CameraFeedbackStep
    {
        [Tooltip("가로축은 효과 진행률, 세로축은 기본 게임 속도에 곱할 시간 배율.")]
        public AnimationCurve scaleCurve = AnimationCurve.Linear(0f, 0.25f, 1f, 1f);
    }

    [Serializable]
    [CameraFeedbackMenu("화면/부분 왜곡")]
    public class ScreenDistortionStep : CameraFeedbackStep
    {
        [Range(0f, 0.1f)] public float strength = 0.01f;

        [Tooltip("화면 높이를 기준으로 한 왜곡 영역 반경.")]
        [Range(0.01f, 1f)] public float radius = 0.25f;

        [Min(0f)] public float frequency = 20f;

        [Tooltip("켜면 요청의 월드 위치 대신 아래 화면 좌표를 중심으로 사용합니다.")]
        public bool useScreenPosition;
        [Tooltip("화면 왼쪽 아래가 (0, 0), 오른쪽 위가 (1, 1)입니다.")]
        public Vector2 screenPosition = new(0.5f, 0.5f);

        public AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    }

    [Serializable]
    [CameraFeedbackMenu("화면/포스트 프로세싱")]
    public class PostProcessStep : CameraFeedbackStep
    {
        public VolumeProfile profile;
        [Range(0f, 1f)] public float weight = 1f;
        public AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    }

    [Serializable]
    [CameraFeedbackMenu("카메라/확대")]
    public class CameraZoomStep : CameraFeedbackStep
    {
        [Tooltip("1은 원래 화면, 1.2는 1.2배 확대입니다.")]
        [Min(1f)] public float zoomMultiplier = 1.2f;
        public AnimationCurve intensityCurve = new(
            new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(1f, 0f));
    }
}
