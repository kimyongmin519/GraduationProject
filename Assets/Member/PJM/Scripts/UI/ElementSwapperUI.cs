using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI
{
    public enum SelectableElement { Botano, Hydro, Pyro, Electro, Cryo, Geo, Anemo }

    public sealed class ElementSwapperUI : MonoBehaviour
    {
        [Serializable]
        private struct ElementButton
        {
            public SelectableElement Element;
            public Button Button;
        }

        [SerializeField] private GameObject panel;
        [SerializeField] private ElementButton[] elements;
        [SerializeField] private Key toggleKey = Key.G;

        private CanvasFadeTarget _canvas;
        private GameObject _inventoryPanel;
        private bool _openedCanvas;

        private void Awake()
        {
            _canvas = GetComponent<CanvasFadeTarget>();
            _inventoryPanel = transform.Find("MainContainer/Inventory")?.gameObject;
            foreach (ElementButton entry in elements)
            {
                if (entry.Button == null) continue;
                SelectableElement element = entry.Element;
                entry.Button.onClick.AddListener(() => Select(element));
            }
            if (panel != null) panel.SetActive(false);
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
            if (panel == null || panel.activeSelf || (_inventoryPanel != null && _inventoryPanel.activeSelf)) return;
            _openedCanvas = _canvas != null && !_canvas.IsVisible;
            if (_openedCanvas) _canvas.SetVisible(true);
            panel.SetActive(true);
        }

        public void Close()
        {
            if (panel == null || !panel.activeSelf) return;
            panel.SetActive(false);
            if (_openedCanvas && _canvas != null && (_inventoryPanel == null || !_inventoryPanel.activeSelf))
                _canvas.SetVisible(false);
            _openedCanvas = false;
        }

        private void OnDisable() => Close();

        private void Select(SelectableElement element)
        {
            Debug.Log($"[ElementSwapper] 선택한 원소: {element}", this);
            Close();
        }
    }
}
