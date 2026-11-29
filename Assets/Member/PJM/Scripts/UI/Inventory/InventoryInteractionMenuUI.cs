using System.Collections;
using UnityEngine;

namespace Member.PJM.Scripts.UI.Inventory
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventoryInteractionMenuUI : AbstractUI
    {
        [SerializeField] private CanvasGroup menu;
        [SerializeField, Min(0f)] private float fadeDuration = 0.18f;
        [SerializeField, Min(0f)] private float exitDelay = 0.2f;

        private Coroutine _fade;
        private Coroutine _pendingHide;
        private bool _available;
        private bool _suspended;
        private bool _overHint;
        private bool _overMenu;

        private void Awake()
        {
            if (menu == null) { Debug.LogError("인벤토리 상호작용 메뉴가 연결되지 않았습니다.", this); enabled = false; return; }
            SetCanvasGroupVisible(menu, false);
        }

        private void OnDisable()
        {
            StopTransitions();
            _available = _suspended = _overHint = _overMenu = false;
            SetCanvasGroupVisible(menu, false);
        }

        public void SetAvailable(bool available)
        {
            _available = available;
            if (!available) { _overHint = _overMenu = false; SetVisible(false, true); }
            else UpdateVisibility();
        }

        public void SetSuspended(bool suspended)
        {
            _suspended = suspended;
            if (suspended) { _overMenu = false; SetVisible(false, true); }
            else UpdateVisibility();
        }

        public void SetPointerOver(bool menuTarget, bool over)
        {
            if (menuTarget) _overMenu = over;
            else _overHint = over;
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            if (!_available || _suspended) return;
            if (_overHint || _overMenu) SetVisible(true);
            else if (_pendingHide == null && isActiveAndEnabled) _pendingHide = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSecondsRealtime(exitDelay);
            _pendingHide = null;
            SetVisible(false);
        }

        private void SetVisible(bool visible, bool immediate = false)
        {
            StopTransitions();
            if (menu == null) return;
            SetCanvasGroupInteraction(menu, visible);
            if (immediate || fadeDuration <= 0f || !isActiveAndEnabled)
                menu.alpha = visible ? 1f : 0f;
            else
                _fade = StartCoroutine(Fade(visible ? 1f : 0f));
        }

        private IEnumerator Fade(float target)
        {
            float start = menu.alpha;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                menu.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }
            menu.alpha = target;
            _fade = null;
        }

        private void StopTransitions()
        {
            if (_pendingHide != null) StopCoroutine(_pendingHide);
            if (_fade != null) StopCoroutine(_fade);
            _pendingHide = _fade = null;
        }
    }
}
