using UnityEngine;

namespace Member.PJM.Scripts.UI
{
    // Existing scene components and callers can keep using this adapter.
    [DisallowMultipleComponent]
    public sealed class CanvasFadeManager : MonoBehaviour
    {
        public static bool HasInstance => UIManager.HasInstance;
        public static UIManager Instance => UIManager.Instance;

        public void Register(CanvasFadeTarget target) => UIManager.Instance.Register(target);
        public void Unregister(CanvasFadeTarget target)
        {
            if (UIManager.HasInstance) UIManager.Instance.Unregister(target);
        }
        public void Show(CanvasType type, bool immediate = false) => UIManager.Instance.Show(type, immediate);
        public void Hide(CanvasType type, bool immediate = false) => UIManager.Instance.Hide(type, immediate);
        public void Toggle(CanvasType type, bool immediate = false) => UIManager.Instance.Toggle(type, immediate);
        public void ShowExclusive(CanvasType type, bool immediate = false) => UIManager.Instance.ShowExclusive(type, immediate);
        public void RefreshTargets() => UIManager.Instance.RefreshTargets();
    }
}
