using LitMotion;
using UnityEngine;
using Member.PJM.Scripts.UI.Hud;

namespace Member.PJM.Scripts.UI.Inventory
{
    // Scene-specific layout binding; neither UI window needs to know the other.
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.UI", null, null)]
    public sealed class InventoryHudTransition : MonoBehaviour
    {
        [SerializeField, InspectorName("Main UI")] private RectTransform mainCoin;
        [SerializeField, InspectorName("Inventory Position")] private RectTransform inventoryCoinPosition;
        [SerializeField] private bool controlMainVisibility = true;
        [SerializeField, Min(0f)] private float moveDuration = 0.35f;
        [SerializeField] private Ease moveEase = Ease.OutCubic;
        [SerializeField, Min(0f)] private float inventoryStatBarWidth = 200f;

        private Vector3 _anchoredPosition;
        private Canvas _mainCanvas;
        private int _originalSortingLayer, _originalSortingOrder;
        private bool _inventoryOpen, _hasSavedLayout, _mainWasVisible, _placeholderWasActive;
        private MotionHandle _moveMotion;
        private UIManager _manager;
        private StatBarUI[] _statBars;

        private void OnEnable()
        {
            _statBars = mainCoin != null ? mainCoin.GetComponentsInChildren<StatBarUI>(true) : null;
            _manager = UIManager.Instance;
            _manager.WindowStateChanged += HandleWindowStateChanged;
        }

        private void OnDisable()
        {
            if (_manager != null) _manager.WindowStateChanged -= HandleWindowStateChanged;
            _moveMotion.TryCancel();
            RestoreImmediately();
            _manager = null;
        }

        private void HandleWindowStateChanged(CanvasType type, bool isOpen)
        {
            if (type != CanvasType.Popup) return;
            if (isOpen) MoveToInventory();
            else ReturnToMain();
        }

        private void MoveToInventory()
        {
            if (_inventoryOpen || mainCoin == null || mainCoin.parent == null || inventoryCoinPosition == null || inventoryCoinPosition.parent == null)
                return;

            _moveMotion.TryCancel();
            if (!_hasSavedLayout) SaveOriginalLayout();
            _inventoryOpen = true;
            SetStatValueTextVisible(false);
            SetStatBarWidth(true, moveDuration);
            Vector3 start = mainCoin.anchoredPosition3D;
            Vector3 destination = PositionInOriginalParent(inventoryCoinPosition.position);
            if (controlMainVisibility && _mainCanvas != null)
            {
                Canvas targetCanvas = inventoryCoinPosition.GetComponentInParent<Canvas>();
                if (targetCanvas != null)
                {
                    targetCanvas = targetCanvas.rootCanvas;
                    _mainCanvas.sortingLayerID = targetCanvas.sortingLayerID;
                    _mainCanvas.sortingOrder = targetCanvas.sortingOrder + 1;
                }
            }
            inventoryCoinPosition.gameObject.SetActive(false);
            if (controlMainVisibility && _manager.TryGetVisibility(CanvasType.Main, out bool visible) && !visible)
                _manager.Show(CanvasType.Main);
            Move(start, destination, PlaceAtInventory);
        }

        private void ReturnToMain()
        {
            if (!_inventoryOpen) return;
            _inventoryOpen = false;
            _moveMotion.TryCancel();
            SetStatValueTextVisible(false);
            SetStatBarWidth(false, moveDuration);
            if (mainCoin == null)
            {
                RestoreImmediately();
                return;
            }

            Move(mainCoin.anchoredPosition3D, _anchoredPosition, RestoreImmediately);
        }

        private void Move(Vector3 start, Vector3 destination, System.Action onComplete)
        {
            if (moveDuration <= 0f)
            {
                mainCoin.anchoredPosition3D = destination;
                onComplete();
                return;
            }

            _moveMotion = LMotion.Create(start, destination, moveDuration)
                .WithEase(moveEase)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(onComplete)
                .Bind(mainCoin, static (position, rect) => rect.anchoredPosition3D = position);
        }

        private void SaveOriginalLayout()
        {
            _hasSavedLayout = true;
            _anchoredPosition = mainCoin.anchoredPosition3D;
            _placeholderWasActive = inventoryCoinPosition.gameObject.activeSelf;
            if (controlMainVisibility)
            {
                _mainWasVisible = _manager != null && _manager.TryGetVisibility(CanvasType.Main, out bool visible) && visible;
                Canvas canvas = mainCoin.GetComponentInParent<Canvas>();
                _mainCanvas = canvas != null ? canvas.rootCanvas : null;
                if (_mainCanvas != null)
                {
                    _originalSortingLayer = _mainCanvas.sortingLayerID;
                    _originalSortingOrder = _mainCanvas.sortingOrder;
                }
            }
        }

        private Vector3 PositionInOriginalParent(Vector3 worldPosition)
        {
            Transform parent = mainCoin.parent;
            return mainCoin.anchoredPosition3D + parent.InverseTransformPoint(worldPosition)
                - parent.InverseTransformPoint(mainCoin.position);
        }

        private void PlaceAtInventory()
        {
            if (!_inventoryOpen || mainCoin == null || inventoryCoinPosition == null || inventoryCoinPosition.parent == null)
                return;
            mainCoin.anchoredPosition3D = PositionInOriginalParent(inventoryCoinPosition.position);
            SetStatValueTextVisible(true);
        }

        private void RestoreImmediately()
        {
            if (!_hasSavedLayout) return;
            _inventoryOpen = false;
            _hasSavedLayout = false;
            SetStatValueTextVisible(false);
            SetStatBarWidth(false, 0f);
            if (mainCoin != null) mainCoin.anchoredPosition3D = _anchoredPosition;
            if (_mainCanvas != null)
            {
                _mainCanvas.sortingLayerID = _originalSortingLayer;
                _mainCanvas.sortingOrder = _originalSortingOrder;
                _mainCanvas = null;
            }
            if (inventoryCoinPosition != null)
                inventoryCoinPosition.gameObject.SetActive(_placeholderWasActive);
            if (controlMainVisibility && !_mainWasVisible && _manager != null) _manager.Hide(CanvasType.Main);
        }

        private void SetStatBarWidth(bool useInventoryWidth, float duration)
        {
            if (_statBars == null) return;
            foreach (StatBarUI bar in _statBars)
                if (bar != null) bar.SetWidthOverride(useInventoryWidth, inventoryStatBarWidth, duration, moveEase);
        }

        private void SetStatValueTextVisible(bool visible)
        {
            if (_statBars == null) return;
            foreach (StatBarUI bar in _statBars)
                if (bar != null) bar.SetValueTextVisible(visible);
        }
    }
}
