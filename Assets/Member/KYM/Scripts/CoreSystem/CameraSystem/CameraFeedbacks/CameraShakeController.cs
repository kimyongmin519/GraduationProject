using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [DisallowMultipleComponent]
    public class CameraShakeController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField, CinemachineImpulseChannelProperty] private int impulseChannel = 1;
        [SerializeField] private Camera outputCamera;
        [Tooltip("기존 흔들림 강도를 그대로 적용할 오소그래픽 Size입니다.")]
        [SerializeField, Min(0.01f)] private float referenceOrthographicSize = 6f;

        private readonly Dictionary<
            (Guid playbackId, int stepIndex),
            (CameraShakeSignal signal, CinemachineImpulseManager.ImpulseEvent impulse)> _activeSteps = new();

        private void Awake()
        {
            if (outputCamera == null) outputCamera = Camera.main;
            CinemachineImpulseManager.Instance.IgnoreTimeScale = true;
        }

        private void OnEnable()
        {
            cameraChannel.AddListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.AddListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
        }

        private void OnDisable()
        {
            cameraChannel.RemoveListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.RemoveListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
            foreach (var playback in _activeSteps.Values)
                StopImpulse(playback.signal, playback.impulse);
            _activeSteps.Clear();
        }

        private void HandleStepStarted(CameraFeedbackStepStartedEvent evt)
        {
            if (evt.Step is not CameraShakeStep step) return;

            float elapsedTime = Mathf.Max(0f, (float)(Time.unscaledTimeAsDouble - evt.StartedAt));
            float remainingTime = step.duration - elapsedTime;
            if (remainingTime <= 0f) return;

            if (outputCamera == null) outputCamera = Camera.main;
            var signal = new CameraShakeSignal(step, evt.Request.Intensity, elapsedTime,
                outputCamera, referenceOrthographicSize);
            CinemachineImpulseManager manager = CinemachineImpulseManager.Instance;
            var impulse = manager.NewImpulseEvent();

            impulse.SignalSource = signal;
            impulse.Position = evt.Request.Position;
            impulse.Channel = impulseChannel;
            impulse.Envelope = new CinemachineImpulseManager.EnvelopeDefinition
            {
                SustainTime = remainingTime
            };
            // 화면 피드백은 발생 위치와 카메라 사이 거리로 약해지지 않게 한다.
            impulse.Radius = 9999999f;
            impulse.DissipationDistance = 0f;
            impulse.PropagationSpeed = 9999999f;
            impulse.CustomDissipation = 0f;
            impulse.DirectionMode = CinemachineImpulseManager.ImpulseEvent.DirectionModes.Fixed;

            manager.AddImpulseEvent(impulse);
            var key = (evt.Request.PlaybackId, evt.StepIndex);
            _activeSteps[key] = (signal, impulse);
        }

        private void HandleStepStopped(CameraFeedbackStepStoppedEvent evt)
        {
            var key = (evt.PlaybackId, evt.StepIndex);
            if (!_activeSteps.Remove(key, out var playback)) return;

            StopImpulse(playback.signal, playback.impulse);
        }

        private static void StopImpulse(CameraShakeSignal signal, CinemachineImpulseManager.ImpulseEvent impulse)
        {
            signal.Stop();
            // Cinemachine이 만료된 이벤트 객체를 재사용했는지 확인한다.
            if (!ReferenceEquals(impulse.SignalSource, signal)) return;

            float stopTime = Mathf.Max(CinemachineImpulseManager.Instance.CurrentTime, impulse.StartTime + 0.001f);
            impulse.Cancel(stopTime, true);
        }
    }
}
