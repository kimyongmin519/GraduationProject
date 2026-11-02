using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    [DefaultExecutionOrder(100)]
    public class TutorialIntroController : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private TimelineManager timeline;
        [SerializeField] private TimelineAsset introTimeline;
        [SerializeField] private bool startToPlay = false;
        [Tooltip("스킵하면 이동할 Timeline 시간(초). 해당 시점부터 남은 연출을 재생합니다.")]
        [SerializeField, Min(0f)] private float skipTime;
        [SerializeField] private UnityEvent OnIntroCompleted;

        private bool _introActive = true;
        private PlayerControlModule _controlModule;


        private void OnEnable()
        {
            timeline.OnCompleted += CompleteIntro;
            timeline.OnCancelled += CancelIntro;
            player.OnDeath.AddListener(CancelIntro);
        }

        private void Start()
        {
            if (player.IsDead) return;
            _introActive = true;
            _controlModule = player.GetModule<PlayerControlModule>();
            _controlModule.LockControl();

            player.ChangeState(PlayerState.IDLE, 0f);

            timeline.Play(introTimeline);
            timeline.Pause();

            if (startToPlay)
                PlayIntro();
        }


        private void Update()
        {
            // 임시 스킵 입력은 게임 조작 잠금과 별도로 받는다.
            if (_introActive && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                SkipIntro();
        }

        public void PlayIntro()
        {
            if (!_introActive || !timeline.IsPaused) return;
            timeline.Resume();
        }

        public void SkipIntro()
        {
            if (!_introActive) return;
            timeline.SkipTo(skipTime);
        }

        private void CompleteIntro()
        {
            if (!_introActive) return;
            _introActive = false;
            CleanUp();
            OnIntroCompleted?.Invoke();
        }

        // 사망과 비활성화는 연출만 정리하고 완료 이벤트는 보내지 않는다.
        public void CancelIntro()
        {
            if (!_introActive) return;
            _introActive = false;
            CleanUp();
        }

        private void CleanUp()
        {
            timeline.Cancel();
            if (!player.IsDead) player.ChangeState(PlayerState.IDLE, 0.1f);
            _controlModule.UnlockControl();
        }

        private void OnDisable()
        {
            CancelIntro();
            timeline.OnCompleted -= CompleteIntro;
            timeline.OnCancelled -= CancelIntro;
            player.OnDeath.RemoveListener(CancelIntro);
        }
    }
}
