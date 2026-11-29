using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI.Elements
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class ElementSwapperUI : AbstractUI, IUIWindow
    {
        [Serializable]
        private struct ElementButton
        {
            [FormerlySerializedAs("Element")] public SelectableElement element;
            [FormerlySerializedAs("Button")] public Button button;
        }
        [SerializeField] private GameObject panel;
        [SerializeField] private ElementButton[] elements;
        [SerializeField] private Key toggleKey = Key.G;

        private CanvasFadeTarget _canvas;
        private bool _openedCanvas;
        private readonly List<(Button button, UnityAction action)> _buttonListeners = new();
        public CanvasType Type => CanvasType.ElementSwapper;
        public bool IsOpen => panel != null && panel.activeSelf;
        public void CloseWindow() => Close();

        private void Awake()
        {
            _canvas = GetComponent<CanvasFadeTarget>();
            foreach (ElementButton entry in elements)
            {
                if (entry.button == null) continue;
                SelectableElement element = entry.element;
                UnityAction action = () => Select(element);
                entry.button.onClick.AddListener(action);
                _buttonListeners.Add((entry.button, action));
            }
            SetTargetActive(panel, false);
        }

        private void Update()
        {
            if (Keyboard.current == null || panel == null) return;
            if (panel.activeSelf && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                Close();
                return;
            }
            if (Keyboard.current[toggleKey].wasPressedThisFrame)
            {
                if (panel.activeSelf) Close();
                else Open();
            }
        }

        public void Open()
        {
            if (panel == null || panel.activeSelf || !UIManager.Instance.TryOpenWindow(Type)) return;
            _openedCanvas = _canvas != null && !_canvas.IsVisible;
            if (_openedCanvas) UIManager.Instance.Show(_canvas.Type);
            SetTargetActive(panel, true);
        }

        public void Close()
        {
            if (panel == null || !panel.activeSelf) return;
            SetTargetActive(panel, false);
            if (_openedCanvas && _canvas != null && UIManager.HasInstance)
                UIManager.Instance.Hide(_canvas.Type);
            _openedCanvas = false;
        }

        private void OnEnable() => UIManager.Instance.RegisterWindow(this);

        private void OnDisable()
        {
            Close();
            if (UIManager.HasInstance) UIManager.Instance.UnregisterWindow(this);
        }

        private void OnDestroy()
        {
            foreach (var (button, action) in _buttonListeners)
            {
                if (button != null) button.onClick.RemoveListener(action);
            }
            _buttonListeners.Clear();
        }

        private void Select(SelectableElement element)
        {
            Debug.Log($"[ElementSwapper] 선택한 원소: {element}", this);
            Close();
        }
    }
}
