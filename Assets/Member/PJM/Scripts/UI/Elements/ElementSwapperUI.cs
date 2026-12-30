using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.PJM.Scripts.Actor;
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
            [FormerlySerializedAs("Element")] public ElementType element;
            [FormerlySerializedAs("Button")] public Button button;
            public ElementDataSO data;
        }
        [SerializeField] private GameObject panel;
        [SerializeField] private ElementButton[] elements;
        [SerializeField] private Key toggleKey = Key.G;
        [SerializeField] private GameEventChannelSO elementChannel;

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
                ElementDataSO data = entry.data;
                UnityAction action = () => Select(data);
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

        private void Select(ElementDataSO element)
        {
            if (element == null || elementChannel == null)
            {
                Debug.LogWarning("원소 데이터 또는 이벤트 채널이 연결되지 않았습니다.", this);
                return;
            }
            elementChannel.RaiseEvent(new ElementSelectionRequested(element));
            Close();
        }
    }
}
