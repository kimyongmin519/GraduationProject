using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    public abstract class AbstractUI : MonoBehaviour
    {
        protected CanvasGroup CanvasGroup;
        
        protected virtual void HideImmediately()
        {
            SetCanvasGroupVisible(CanvasGroup, false);
        }

        protected static void SetCanvasGroupVisible(CanvasGroup group, bool visible)
        {
            if (group == null) return;

            group.alpha = visible ? 1f : 0f;
            SetCanvasGroupInteraction(group, visible);
        }

        protected static void SetCanvasGroupInteraction(CanvasGroup group, bool enabled)
        {
            if (group == null) return;

            group.interactable = enabled;
            group.blocksRaycasts = enabled;
        }

        protected static void SetTargetActive(GameObject target, bool toggle)
        {
            if (target == null || target.activeSelf == toggle)
                return;
            
            target.SetActive(toggle);
        }
    }
}
