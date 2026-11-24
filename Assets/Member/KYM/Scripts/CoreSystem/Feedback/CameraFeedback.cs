using GGMLib.CoreLibrary;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class CameraFeedback : AbstractFeedback
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private CameraFeedbackSO preset;
        [SerializeField, Min(0f)] private float intensity = 1f;
        [Tooltip("비워두면 이 피드백 오브젝트의 위치에서 요청합니다.")]
        [SerializeField] private Transform positionSource;

        public override void CreateFeedback()
        {
            Vector3 position = positionSource != null ? positionSource.position : transform.position;
            cameraChannel.RaiseEvent(CameraFeedbackEvents.Play.InitData(preset, position, intensity));
        }
    }
}
