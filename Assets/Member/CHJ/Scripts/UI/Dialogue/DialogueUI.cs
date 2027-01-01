using Member.KDH._03.Scripts.NpcTalk;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // KDH의 TalkManager가 진행하는 대화의 모습. 글자와 선택지는 KDH의 TalkUI와 ChoiceUI가 넣는다.
    public class DialogueUI : AbstractUI<DialogueView>
    {
        [SerializeField] private TalkUI talk;
        [SerializeField] private ChoiceUI choice;
        [SerializeField] private ScreenFader fader;
        [SerializeField, Tooltip("TalkUI가 켜고 끄는 빈 오브젝트")] private ActiveSignal talking;

        protected override void OnInitialize() => talking.Changed += HandleTalking;

        // 씬마다 손으로 연결하지 않게 한다.
        protected override void Start()
        {
            base.Start();
            TalkManager manager = TalkManager.Instance;
            if (manager == null) return;
            manager.talkUI = talk;
            manager.choiceUI = choice;
            manager.fader = fader;
        }

        protected override void OnDestroy()
        {
            talking.Changed -= HandleTalking;
            base.OnDestroy();
        }

        protected override void OnOpen() => RequestClose(UIType.Main);

        protected override void OnClose()
        {
            if (gameObject.scene.isLoaded) RequestOpen(UIType.Main); // 씬이 사라지는 중에는 열지 않는다
        }

        private void LateUpdate()
        {
            if (IsOpen) View.ShowProgress(talk.speakerText.text, !talk.IsTyping);
        }

        // 꺼진 글자는 길이를 잴 수 없어서, TalkUI가 대사를 넣기 전에 바로 열어야 한다.
        private void HandleTalking(bool isTalking)
        {
            if (isTalking) RequestOpen(Type);
            else RequestClose();
        }
    }
}
