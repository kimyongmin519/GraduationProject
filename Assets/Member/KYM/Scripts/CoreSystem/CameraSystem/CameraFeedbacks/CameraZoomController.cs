using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [DisallowMultipleComponent]
    public class CameraZoomController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private Camera outputCamera;

        private readonly Dictionary<(Guid playbackId, int stepIndex),
            (CameraZoomStep step, double startedAt, float intensity)> _activeSteps = new();
        private CinemachineBrain _brain;

        private void Awake()
        {
            if (outputCamera == null) outputCamera = Camera.main;
        }

        private void OnEnable()
        {
            cameraChannel.AddListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.AddListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
            CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);
        }

        private void OnDisable()
        {
            cameraChannel.RemoveListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.RemoveListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
            CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);
            _activeSteps.Clear();
            if (_brain != null) ApplyLens(_brain, 1f);
        }

        private void HandleStepStarted(CameraFeedbackStepStartedEvent evt)
        {
            if (evt.Step is not CameraZoomStep step) return;
            _activeSteps[(evt.Request.PlaybackId, evt.StepIndex)] = (step, evt.StartedAt, evt.Request.Intensity);
        }

        private void HandleStepStopped(CameraFeedbackStepStoppedEvent evt) =>
            _activeSteps.Remove((evt.PlaybackId, evt.StepIndex));

        private float EvaluateZoom(double currentTime)
        {
            float zoom = 1f;
            foreach (var active in _activeSteps.Values)
            {
                float progress = (float)((currentTime - active.startedAt) / active.step.duration);
                if (progress < 0f || progress >= 1f) continue;
                float weight = Mathf.Max(0f, active.step.intensityCurve.Evaluate(progress) * active.intensity);
                zoom = Mathf.Max(zoom, 1f + (active.step.zoomMultiplier - 1f) * weight);
            }
            return zoom;
        }

        private void HandleCameraUpdated(CinemachineBrain brain)
        {
            if (outputCamera == null) outputCamera = Camera.main;
            if (brain.OutputCamera != outputCamera) return;
            _brain = brain;
            ApplyLens(brain, EvaluateZoom(Time.unscaledTimeAsDouble));
        }

        private void ApplyLens(CinemachineBrain brain, float zoom)
        {
            LensSettings lens = brain.State.Lens;
            // 매 프레임 Cinemachine 계산 결과를 기준으로 삼아 확대가 누적되지 않게 한다.
            outputCamera.orthographicSize = Mathf.Max(0.001f, lens.OrthographicSize / zoom);
            float halfFov = lens.FieldOfView * Mathf.Deg2Rad * 0.5f;
            outputCamera.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(Mathf.Tan(halfFov) / zoom) * Mathf.Rad2Deg, 1f, 179f);
        }
    }
}
