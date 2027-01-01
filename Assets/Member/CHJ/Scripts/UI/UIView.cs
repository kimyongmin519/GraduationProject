using System.Linq;
using Member.CHJ.Scripts.UI.Effects;
using UnityEngine;

namespace Member.CHJ.Scripts.UI
{
    // 주로 UI 패널에 붙혀서 사용할 스크립트. MVP의 View를 담당한다. Setting이나 Inventory는 이 클래스를 상속받아서 연출을 추가하면 된다.
    public class UIView : MonoBehaviour
    {
        [SerializeField, Tooltip("열고 닫을 패널")]
        private GameObject panel;
        [SerializeField, Tooltip("비워 두면 바로 열림")]
        private UISequence showSequence;
        [SerializeField, Tooltip("비워 두면 바로 닫힘")]
        private UISequence hideSequence;

        // 열고 닫을 때 말고 쓰는 연출. 자식이 Play()만 부르면 되게 준비해 둔다.
        private UISequence[] _others;

        // 닫는 연출이 끝나야 꺼진다.
        public bool IsVisible => panel.activeSelf;

        public void Initialize()
        {
            if (showSequence == null) showSequence = gameObject.AddComponent<UISequence>();
            if (hideSequence == null) hideSequence = gameObject.AddComponent<UISequence>();
            showSequence.Build();
            hideSequence.Build();
            _others = GetComponentsInChildren<UISequence>(true).Where(IsOther).ToArray();
            foreach (UISequence sequence in _others) sequence.Build();
            panel.SetActive(false);
        }

        public void Show()
        {
            bool isClosing = IsVisible;
            panel.SetActive(true);
            if (isClosing)
            {
                // 나중에 바꾼 글자부터 되돌려야 원래 글자가 나온다.
                hideSequence.RestoreInstant();
                showSequence.Continue(hideSequence);
                return;
            }

            showSequence.RememberOrigin();
            hideSequence.RememberOrigin();
            foreach (UISequence sequence in _others) sequence.RememberOrigin();
            showSequence.Play();
        }

        public virtual void Hide()
        {
            if (showSequence.IsPlaying) hideSequence.Continue(showSequence, TurnOff);
            else hideSequence.Play(TurnOff);
        }

        private void TurnOff()
        {
            panel.SetActive(false);
            hideSequence.Restore();
            foreach (UISequence sequence in _others) sequence.Restore();
            showSequence.Restore();
        }

        // 안에 든 다른 View의 연출은 그 View가 준비한다.
        private bool IsOther(UISequence sequence) => sequence != showSequence && sequence != hideSequence
            && sequence.GetComponentInParent<UIView>(true) == this;
    }
}
