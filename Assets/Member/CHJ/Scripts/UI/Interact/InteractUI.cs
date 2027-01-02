using Member.KDH._03.Scripts.Interaction;
using Member.KDH._03.Scripts.NpcTalk;
using Member.KDH._03.Scripts.Shop;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Interact
{
    // 다가간 대상으로 할 수 있는 일을 보여준다. F를 누를 수 있을 때만 열린다.
    public class InteractUI : AbstractUI<InteractView>
    {
        [SerializeField] private PlayerInputSO playerInput;

        private IInteractable _target;
        private string _overrideText; // 쉬는 중의 "일어서기"처럼 대상의 글자 대신 보여줄 것

        private bool CanInteract => _target != null && playerInput.IsInputAllowed(PlayerInputMask.Interact)
            && !TalkManager.IsTalking && !ShopUI.IsOpen;

        protected override void Awake()
        {
            base.Awake();
            PlayerInteract.OnTargetChanged += SetTarget;
        }

        protected override void OnDestroy()
        {
            PlayerInteract.OnTargetChanged -= SetTarget;
            base.OnDestroy();
        }

        // 대화와 상점은 열렸다고 알려주지 않고, 글자는 대상이 그대로여도 바뀐다.
        private void LateUpdate()
        {
            bool canInteract = CanInteract;
            if (canInteract != IsOpen)
            {
                if (canInteract) RequestOpen(Type);
                else RequestClose();
            }
            if (IsOpen) View.SetText(_overrideText ?? _target.GetInteractText());
        }

        private void SetTarget(IInteractable target, string overrideText)
        {
            _target = target;
            _overrideText = overrideText;
        }
    }
}
