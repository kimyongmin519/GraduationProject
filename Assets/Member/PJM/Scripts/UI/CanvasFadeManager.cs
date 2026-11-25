    using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.PJM.Scripts.UI
{
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class CanvasFadeManager : MonoBehaviour
    {
        private static CanvasFadeManager _instance;
        private readonly Dictionary<CanvasType, CanvasFadeTarget> _targets = new();

        public static bool HasInstance => _instance != null;

        public static CanvasFadeManager Instance
        {
            get
            {
                if (_instance != null)
                    return _instance;

                _instance = FindFirstObjectByType<CanvasFadeManager>();
                if (_instance != null)
                    return _instance;

                GameObject managerObject = new("[CanvasFadeManager]");
                _instance = managerObject.AddComponent<CanvasFadeManager>();
                return _instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            _ = Instance;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            RefreshTargets();
        }

        private void OnEnable()
        {
            CanvasFadeEvents.Requested += HandleRequest;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            CanvasFadeEvents.Requested -= HandleRequest;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        public void Register(CanvasFadeTarget target)
        {
            if (target == null)
                return;

            _targets[target.Type] = target;
        }

        public void Unregister(CanvasFadeTarget target)
        {
            if (target == null)
                return;

            if (_targets.TryGetValue(target.Type, out CanvasFadeTarget registered)
                && registered == target)
                _targets.Remove(target.Type);
        }

        public void Show(CanvasType type, bool immediate = false) =>
            SetVisible(type, true, immediate);

        public void Hide(CanvasType type, bool immediate = false) =>
            SetVisible(type, false, immediate);

        public void Toggle(CanvasType type, bool immediate = false)
        {
            if (TryGetTarget(type, out CanvasFadeTarget target))
                target.Toggle(immediate);
        }

        public void ShowExclusive(CanvasType type, bool immediate = false)
        {
            foreach (KeyValuePair<CanvasType, CanvasFadeTarget> pair in _targets)
                pair.Value.SetVisible(pair.Key == type, immediate);
        }

        public void RefreshTargets()
        {
            _targets.Clear();
            CanvasFadeTarget[] targets = FindObjectsByType<CanvasFadeTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (CanvasFadeTarget target in targets)
                Register(target);
        }

        private void SetVisible(CanvasType type, bool visible, bool immediate)
        {
            if (TryGetTarget(type, out CanvasFadeTarget target))
                target.SetVisible(visible, immediate);
        }

        private bool TryGetTarget(CanvasType type, out CanvasFadeTarget target)
        {
            if (_targets.TryGetValue(type, out target) && target != null)
                return true;

            RefreshTargets();
            if (_targets.TryGetValue(type, out target) && target != null)
                return true;

            Debug.LogWarning($"등록된 {type} CanvasFadeTarget이 없습니다.", this);
            return false;
        }

        private void HandleRequest(CanvasFadeRequest request)
        {
            switch (request.Action)
            {
                case CanvasFadeAction.Show:
                    Show(request.Type, request.Immediate);
                    break;
                case CanvasFadeAction.Hide:
                    Hide(request.Type, request.Immediate);
                    break;
                case CanvasFadeAction.Toggle:
                    Toggle(request.Type, request.Immediate);
                    break;
                case CanvasFadeAction.ShowExclusive:
                    ShowExclusive(request.Type, request.Immediate);
                    break;
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RefreshTargets();
        }
    }
}
