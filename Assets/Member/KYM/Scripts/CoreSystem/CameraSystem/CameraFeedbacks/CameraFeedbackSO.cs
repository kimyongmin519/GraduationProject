using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks
{
    public enum FeedbackReplayMode //피드백을 재생 중일 때 같은 피드백이 다시 들어오면 어떻게 처리할껀가 여부
    {
        AllowOverlap,
        IgnoreWhilePlaying,
        Restart
    }
    
    [CreateAssetMenu(fileName = "Camera feedback", menuName = "KymSO/Camera/Camera feedback", order = 0)]
    public class CameraFeedbackSO : ScriptableObject
    {
        public FeedbackReplayMode replayMode;

        [Tooltip("같은 프리셋의 재생 요청을 다시 받아들일 수 있는 최소 간격.")]
        [Min(0f)] public float cooldown;

        [SerializeReference] public CameraFeedbackStep[] steps = new CameraFeedbackStep[0];
    }
}
