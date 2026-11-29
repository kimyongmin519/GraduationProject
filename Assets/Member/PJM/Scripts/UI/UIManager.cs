using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.PJM.Scripts.UI
{
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        private readonly Dictionary<CanvasType, IUIVisibilityTarget> _targets = new();
        private readonly Dictionary<CanvasType, IUIWindow> _windows = new();
        private bool _isPrimary;
        public event System.Action<CanvasType, bool> WindowStateChanged;

        public static bool HasInstance => _instance != null;
        public static UIManager Instance
        {
            get
            {
                if (_instance != null) return _instance;
                _instance = FindFirstObjectByType<UIManager>();
                if (_instance == null)
                    _instance = new GameObject("[UIManager]").AddComponent<UIManager>();
                return _instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap() => _ = Instance;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            _isPrimary = true;
            DontDestroyOnLoad(gameObject);
            RefreshTargets();
        }

        private void OnEnable()
        {
            if (!_isPrimary) return;
            CanvasFadeEvents.Requested += HandleRequest;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            if (!_isPrimary) return;
            CanvasFadeEvents.Requested -= HandleRequest;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public void Register(IUIVisibilityTarget target)
        {
            if (target == null) return;
            if (_targets.TryGetValue(target.Type, out var existing) && existing != target && IsAlive(existing))
            {
                Debug.LogWarning($"UI type {target.Type} is already registered; keeping the existing target.", this);
                return;
            }
            _targets[target.Type] = target;
        }

        public void Unregister(IUIVisibilityTarget target)
        {
            if (target != null && _targets.TryGetValue(target.Type, out var existing) && existing == target)
                _targets.Remove(target.Type);
        }

        public void RegisterWindow(IUIWindow window)
        {
            if (window == null) return;
            if (_windows.TryGetValue(window.Type, out var existing) && existing != window && IsAlive(existing))
            {
                Debug.LogWarning($"UI window {window.Type} is already registered; keeping the existing window.", this);
                return;
            }
            _windows[window.Type] = window;
        }

        public void UnregisterWindow(IUIWindow window)
        {
            if (window != null && _windows.TryGetValue(window.Type, out var existing) && existing == window)
                _windows.Remove(window.Type);
        }

        public void NotifyWindowStateChanged(IUIWindow window)
        {
            if (window != null && _windows.TryGetValue(window.Type, out var registered) && registered == window)
                WindowStateChanged?.Invoke(window.Type, window.IsOpen);
        }

        public bool TryOpenWindow(CanvasType type, bool closeOtherWindows = false)
        {
            // Copy before callbacks: closing a window may disable and unregister it.
            var windows = new List<IUIWindow>(_windows.Values);
            foreach (var window in windows)
            {
                if (!IsAlive(window) || window.Type == type || !window.IsOpen) continue;
                if (!closeOtherWindows) return false;
                window.CloseWindow();
                if (IsAlive(window) && window.IsOpen) return false;
            }
            return true;
        }

        public void Show(CanvasType type, bool immediate = false) => SetVisible(type, true, immediate);
        public void Hide(CanvasType type, bool immediate = false) => SetVisible(type, false, immediate);

        public void Toggle(CanvasType type, bool immediate = false)
        {
            if (TryGetTarget(type, out var target)) target.SetVisible(!target.IsVisible, immediate);
        }

        public bool TryGetVisibility(CanvasType type, out bool visible)
        {
            if (TryGetTarget(type, out var target))
            {
                visible = target.IsVisible;
                return true;
            }
            visible = false;
            return false;
        }

        public void ShowExclusive(CanvasType type, bool immediate = false)
        {
            if (!TryGetTarget(type, out _)) return;
            foreach (var pair in _targets)
                if (IsAlive(pair.Value)) pair.Value.SetVisible(pair.Key == type, immediate);
        }

        public void RefreshTargets()
        {
            _targets.Clear();
            foreach (var target in FindObjectsByType<CanvasFadeTarget>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (target.isActiveAndEnabled) Register(target);
        }

        private void SetVisible(CanvasType type, bool visible, bool immediate)
        {
            if (TryGetTarget(type, out var target)) target.SetVisible(visible, immediate);
        }

        private bool TryGetTarget(CanvasType type, out IUIVisibilityTarget target)
        {
            if (_targets.TryGetValue(type, out target) && IsAlive(target)) return true;
            RefreshTargets();
            if (_targets.TryGetValue(type, out target) && IsAlive(target)) return true;
            Debug.LogWarning($"등록된 {type} UI가 없습니다.", this);
            return false;
        }

        private static bool IsAlive(IUIVisibilityTarget target) =>
            target != null && (!(target is Object unityObject) || unityObject != null);

        private static bool IsAlive(IUIWindow window) =>
            window != null && (!(window is Object unityObject) || unityObject != null);

        private void HandleRequest(CanvasFadeRequest request)
        {
            switch (request.Action)
            {
                case CanvasFadeAction.Show: Show(request.Type, request.Immediate); break;
                case CanvasFadeAction.Hide: Hide(request.Type, request.Immediate); break;
                case CanvasFadeAction.Toggle: Toggle(request.Type, request.Immediate); break;
                case CanvasFadeAction.ShowExclusive: ShowExclusive(request.Type, request.Immediate); break;
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode) => RefreshTargets();
    }
}
