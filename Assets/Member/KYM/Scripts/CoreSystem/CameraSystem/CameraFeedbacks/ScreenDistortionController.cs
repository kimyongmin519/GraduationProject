using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    [DisallowMultipleComponent]
    public class ScreenDistortionController : MonoBehaviour
    {
        private const int MaxEffects = 4;
        private static readonly int CountHash = Shader.PropertyToID("_FeedbackDistortionCount");
        private static readonly int AreasHash = Shader.PropertyToID("_FeedbackDistortionAreas");
        private static readonly int WavesHash = Shader.PropertyToID("_FeedbackDistortionWaves");
        private static readonly int AspectHash = Shader.PropertyToID("_FeedbackDistortionAspect");
        private static readonly Dictionary<Camera, ScreenDistortionController> Controllers = new();

        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private Camera outputCamera;

        private readonly Dictionary<(Guid playbackId, int stepIndex),
            (ScreenDistortionStep step, Vector3 position, float intensity, double startedAt)> _activeSteps = new();
        private readonly Vector4[] _areas = new Vector4[MaxEffects];
        private readonly Vector4[] _waves = new Vector4[MaxEffects];

        private void Awake()
        {
            if (outputCamera == null) outputCamera = Camera.main;
        }

        private void OnEnable()
        {
            cameraChannel.AddListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.AddListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
            if (outputCamera != null) Controllers[outputCamera] = this;
        }

        private void OnDisable()
        {
            cameraChannel.RemoveListener<CameraFeedbackStepStartedEvent>(HandleStepStarted);
            cameraChannel.RemoveListener<CameraFeedbackStepStoppedEvent>(HandleStepStopped);
            _activeSteps.Clear();
            if (outputCamera != null && Controllers.TryGetValue(outputCamera, out var controller) && controller == this)
                Controllers.Remove(outputCamera);
        }

        private void HandleStepStarted(CameraFeedbackStepStartedEvent evt)
        {
            if (evt.Step is not ScreenDistortionStep step) return;
            _activeSteps[(evt.Request.PlaybackId, evt.StepIndex)] =
                (step, evt.Request.Position, evt.Request.Intensity, evt.StartedAt);
        }

        private void HandleStepStopped(CameraFeedbackStepStoppedEvent evt) =>
            _activeSteps.Remove((evt.PlaybackId, evt.StepIndex));

        internal static bool HasActiveEffects(Camera camera) =>
            Controllers.TryGetValue(camera, out var controller) && controller._activeSteps.Count > 0;

        internal static bool TryWriteProperties(Camera camera, MaterialPropertyBlock properties)
        {
            if (!Controllers.TryGetValue(camera, out var controller)) return false;
            return controller.WriteProperties(properties);
        }

        private bool WriteProperties(MaterialPropertyBlock properties)
        {
            double currentTime = Time.unscaledTimeAsDouble;
            int count = 0;
            foreach (var active in _activeSteps.Values)
            {
                float elapsed = (float)(currentTime - active.startedAt);
                float progress = elapsed / active.step.duration;
                if (progress < 0f || progress >= 1f) continue;

                float strength = Mathf.Max(0f, active.step.strength * active.intensity
                    * active.step.intensityCurve.Evaluate(progress));
                if (strength <= 0f) continue;

                Vector2 center;
                if (active.step.useScreenPosition)
                    center = active.step.screenPosition;
                else
                {
                    Vector3 viewport = outputCamera.WorldToViewportPoint(active.position);
                    if (viewport.z <= 0f) continue;
                    center = new Vector2(viewport.x, viewport.y);
                }

                int index = count;
                if (count < MaxEffects)
                    count++;
                else
                {
                    index = 0;
                    for (int i = 1; i < MaxEffects; i++)
                        if (_areas[i].w < _areas[index].w) index = i;
                    if (strength <= _areas[index].w) continue;
                }

                _areas[index] = new Vector4(center.x, center.y, Mathf.Max(0.01f, active.step.radius), strength);
                _waves[index] = new Vector4(elapsed * active.step.frequency * Mathf.PI * 2f, 0f, 0f, 0f);
            }

            if (count == 0) return false;
            properties.SetInt(CountHash, count);
            properties.SetFloat(AspectHash, outputCamera.aspect);
            properties.SetVectorArray(AreasHash, _areas);
            properties.SetVectorArray(WavesHash, _waves);
            return true;
        }
    }
}
