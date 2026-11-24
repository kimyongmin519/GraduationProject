using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public class PlayCameraFeedbackEvent : GameEvent
    {
        public Guid PlaybackId { get; private set; }
        public CameraFeedbackSO Preset { get; private set; }
        public Vector3 Position { get; private set; }
        public float Intensity { get; private set; }

        public PlayCameraFeedbackEvent InitData(CameraFeedbackSO preset, Vector3 position, float intensity = 1f)
        {
            PlaybackId = Guid.NewGuid();
            Preset = preset;
            Position = position;
            Intensity = Mathf.Max(0f, intensity);
            return this;
        }
    }

    public readonly struct CameraFeedbackRequestData
    {
        public Guid PlaybackId { get; }
        public CameraFeedbackSO Preset { get; }
        public Vector3 Position { get; }
        public float Intensity { get; }

        public CameraFeedbackRequestData(PlayCameraFeedbackEvent request)
        {
            PlaybackId = request.PlaybackId;
            Preset = request.Preset;
            Position = request.Position;
            Intensity = request.Intensity;
        }
    }
}
