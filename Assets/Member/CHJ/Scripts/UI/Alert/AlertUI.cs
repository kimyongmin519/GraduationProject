namespace Member.CHJ.Scripts.UI.Alert
{
    // 부르면 잠깐 나왔다가 스스로 닫힌다. 나오는 중에 또 부르면 새 알림으로 바뀐다.
    public class AlertUI : AbstractUI<AlertView>
    {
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

        private void HandleRequest(AlertType type, string text)
        {
            RequestOpen(Type);
            View.Play(type, text, RequestClose);
        }
    }
}
