using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Member.KYM.Scripts.CoreSystem.PostProcessSystem;
using UnityEngine;
using UnityEngine.Rendering;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    [DisallowMultipleComponent]
    public class PostProcessManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO eventChannel;
        private readonly Dictionary<VolumeProfile, PostProcessEffect> _effects = new();

        private void Awake()
        {
            foreach (PostProcessEffect effect in GetComponentsInChildren<PostProcessEffect>(true))
            {
                effect.Initialize();
                _effects.Add(effect.Profile, effect);
            }
        }

        private void OnEnable()
        {
            eventChannel.AddListener<PlayPostProcessEvent>(HandlePlay);
            eventChannel.AddListener<StopPostProcessEvent>(HandleStop);
            eventChannel.AddListener<CameraFeedbackStepStartedEvent>(HandleCameraStepStarted);
            eventChannel.AddListener<CameraFeedbackStepStoppedEvent>(HandleCameraStepStopped);
        }

        private void OnDisable()
        {
            eventChannel.RemoveListener<PlayPostProcessEvent>(HandlePlay);
            eventChannel.RemoveListener<StopPostProcessEvent>(HandleStop);
            eventChannel.RemoveListener<CameraFeedbackStepStartedEvent>(HandleCameraStepStarted);
            eventChannel.RemoveListener<CameraFeedbackStepStoppedEvent>(HandleCameraStepStopped);
            foreach (PostProcessEffect effect in _effects.Values)
                effect.Stop();
        }

        private void HandlePlay(PlayPostProcessEvent evt)
        {
            if (evt.Profile != null && _effects.TryGetValue(evt.Profile, out PostProcessEffect effect))
                effect.Play(evt);
        }

        private void HandleStop(StopPostProcessEvent evt)
        {
            foreach (PostProcessEffect effect in _effects.Values)
                effect.Stop(evt.PlaybackId, evt.StepIndex);
        }

        private void HandleCameraStepStarted(CameraFeedbackStepStartedEvent evt)
        {
            if (evt.Step is not PostProcessStep step) return;
            eventChannel.RaiseEvent(PostProcessEvents.Play.InitData(step.profile, step.duration,
                step.weight * evt.Request.Intensity, step.intensityCurve,
                evt.Request.PlaybackId, evt.StepIndex, evt.StartedAt));
        }

        private void HandleCameraStepStopped(CameraFeedbackStepStoppedEvent evt) =>
            eventChannel.RaiseEvent(PostProcessEvents.Stop.InitData(evt.PlaybackId, evt.StepIndex));
    }
}
