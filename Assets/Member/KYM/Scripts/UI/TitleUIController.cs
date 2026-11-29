using Member.KYM.Scripts.UI.Buttons;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    public class TitleUIController : MonoBehaviour
    {
        [SerializeField] private TitleTimelineController timelineController;
        [SerializeField] private TitleButton[] buttons = System.Array.Empty<TitleButton>();

        private AnimatedButton _hoveredButton;

        private void OnEnable()
        {
            foreach (TitleButton button in buttons)
                button.OnHoverChanged += HandleHoverChanged;
        }

        private void HandleHoverChanged(AnimatedButton button, bool hovered)
        {
            if (button is not TitleButton titleButton) return;
            if (!hovered)
            {
                if (_hoveredButton != button) return;
                _hoveredButton = null;
                timelineController.ShowIdle();
                return;
            }

            AnimatedButton previous = _hoveredButton;
            _hoveredButton = button;
            if (previous != null && previous != button) previous.ClearHover();

            switch (titleButton.ButtonType)
            {
                case TitleButtonType.Start:
                    timelineController.OnStartPointerEnter();
                    break;
                case TitleButtonType.Exit:
                    timelineController.OnExitPointerEnter();
                    break;
                default:
                    timelineController.ShowIdle();
                    break;
            }
        }

        private void OnDisable()
        {
            foreach (TitleButton button in buttons)
            {
                button.OnHoverChanged -= HandleHoverChanged;
                button.ClearHover();
            }
            _hoveredButton = null;
        }
    }
}
