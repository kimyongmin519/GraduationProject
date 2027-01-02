using UnityEngine;

namespace Member.CHJ.Scripts.UI.Alert
{
    // 부르면 잠깐 나왔다가 스스로 닫힌다. 나오는 중에 또 부르면 새 알림으로 바뀐다.
    public class AlertUI : AbstractUI<AlertView>
    {
        private (AlertType type, string text)? _waiting;

        protected override void Awake()
        {
            base.Awake();
            AlertEvents.Requested += HandleRequest;
        }

        protected override void OnDestroy()
        {
            AlertEvents.Requested -= HandleRequest;
            base.OnDestroy();
        }

        protected override void OnOpen() => AlertEvents.IsPlaying = true;
        protected override void OnClose() => AlertEvents.IsPlaying = false;

        private void Update()
        {
            if (_waiting is not { } alert || Time.timeScale <= 0f) return;
            _waiting = null;
            HandleRequest(alert.type, alert.text);
        }

        private void HandleRequest(AlertType type, string text)
        {
            // 멈춰 있을 때는 튜토리얼 창에 가려지므로 다시 움직일 때 보여준다
            if (Time.timeScale <= 0f)
            {
                _waiting = (type, text);
                return;
            }

            RequestOpen(Type);
            View.Play(type, text, RequestClose);
        }
    }
}
