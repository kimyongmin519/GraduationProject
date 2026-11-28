using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [DisallowMultipleComponent]
    public class TimeScaleController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private GameEventChannelSO soundChannel;

        private readonly Dictionary<
            (Guid playbackId, int stepIndex),
            (TimeScaleStep step, double startedAt)> _activeSteps = new();

        private float _baseTimeScale;
        private float _baseFixedDeltaTime;

        private void Awake()
        {
            _baseTimeScale = Time.timeScale;
            _baseFixedDeltaTime = Time.fixedDeltaTime;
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
            _activeSteps.Clear();

            Time.timeScale = _baseTimeScale;
            Time.fixedDeltaTime = _baseFixedDeltaTime;
            PublishSoundScale(1f);
        }

        private void HandleStepStarted(CameraFeedbackStepStartedEvent evt)
        {
            if (evt.Step is not TimeScaleStep step) return;

            var key = (evt.Request.PlaybackId, evt.StepIndex);
            _activeSteps[key] = (step, evt.StartedAt);
            ApplyTimeScale();
        }

        private void HandleStepStopped(CameraFeedbackStepStoppedEvent evt)
        {
            var key = (evt.PlaybackId, evt.StepIndex);
            _activeSteps.Remove(key);
            ApplyTimeScale();
        }

        private void LateUpdate() => ApplyTimeScale();

        public void SetBaseTimeScale(float scale)
        {
            _baseTimeScale = Mathf.Max(0f, scale);
            ApplyTimeScale();
        }

        private void ApplyTimeScale()
        {
            double currentTime = Time.unscaledTimeAsDouble;
            float multiplier = 1f;

            foreach (var active in _activeSteps.Values)
            {
                TimeScaleStep step = active.step;
                float progress = Mathf.Clamp01(
                    (float)((currentTime - active.startedAt) / step.duration));
                float stepMultiplier = Mathf.Clamp01(step.scaleCurve.Evaluate(progress));
                multiplier = Mathf.Min(multiplier, stepMultiplier);
            }

            float scale = _baseTimeScale * multiplier;
            Time.timeScale = scale;
            // 프리즈 중에도 물리 시간 간격 자체는 0으로 만들지 않는다.
            Time.fixedDeltaTime = _baseFixedDeltaTime * (scale > 0f ? scale : 1f);
            PublishSoundScale(scale);
        }

        private void PublishSoundScale(float scale)
        {
            if (soundChannel != null)
                soundChannel.RaiseEvent(SoundEvent.SetSlow.InitData(scale));
        }
    }
}
