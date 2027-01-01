using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI
{
    // 인벤토리/세팅 같은 큰 UI 덩어리를 담당하는 클래스. Model과 View를 연결해줌. MVP의 Presenter 역할.
    [RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
    public abstract class AbstractUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private UIType type;
        [SerializeField] private bool openOnStart;
        [SerializeField, Tooltip("타임라인 연출이 나오는 동안 숨김")] private bool hideInTimeline;
        [Tooltip("열려 있는 동안 받을 수 있는 키 입력")]
        [SerializeField] private PlayerInputMask allowedInputs = PlayerInputMask.All;

        private Canvas _canvas;
        private GraphicRaycaster _raycaster;
        private bool _isRegistered;
        public UIType Type => type;
        public bool HideInTimeline => hideInTimeline;
        public PlayerInputMask AllowedInputs => allowedInputs;
        public bool IsOpen { get; private set; }

        protected abstract UIView BaseView { get; }

        protected virtual void Awake()
        {
            if (uiChannel != null) uiChannel.RaiseEvent(UIEvents.Register.InitData(this));
        }

        protected virtual void Start()
        {
            if (!_isRegistered) Debug.LogError($"{type} [AbstractUI] uiChannel에 이벤트 채널이 들어가있는지 확인하세요.", this);
            else if (openOnStart) uiChannel.RaiseEvent(UIEvents.Open.InitData(type));
        }

        protected virtual void OnDestroy()
        {
            if (IsOpen)
            {
                IsOpen = false;
                OnClose(); // 열린 채 사라져도 구독이 풀리게 함
            }
            if (_isRegistered) uiChannel.RaiseEvent(UIEvents.Unregister.InitData(this));
        }

        // 여기부터 Hide까지는 UIManager만 부른다. 스스로 닫을 때는 RequestClose()를 쓴다.
        public void Initialize()
        {
            _isRegistered = true;
            _canvas = GetComponent<Canvas>();
            _raycaster = GetComponent<GraphicRaycaster>();
            BaseView.Initialize();
            OnInitialize();
        }

        public void SetOrder(int order) => _canvas.sortingOrder = order;

        public void Show()
        {
            IsOpen = true;
            _raycaster.enabled = true;
            BaseView.Show();
            OnOpen();
        }

        public void Hide()
        {
            IsOpen = false;
            BlockClick();
            OnClose();
            BaseView.Hide();
        }

        // 입력이 안들어가게 함. 
        private void BlockClick()
        {
            _raycaster.enabled = false;
            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == null) return;
            if (events.currentSelectedGameObject.transform.IsChildOf(transform)) events.SetSelectedGameObject(null);
        }

        protected void RequestClose() => RequestClose(type);
        protected void RequestClose(UIType target) => uiChannel.RaiseEvent(UIEvents.Close.InitData(target));
        protected void RequestOpen(UIType target) => uiChannel.RaiseEvent(UIEvents.Open.InitData(target));

        protected virtual void OnInitialize() { }
        protected virtual void OnOpen() { }
        // 닫는 연출이 시작될 때 불림
        protected virtual void OnClose() { }
    }

    // 자기 View를 정해서 쓰는 부모. 예) Inventory : AbstractUI<InventoryView>
    public abstract class AbstractUI<TView> : AbstractUI where TView : UIView
    {
        [SerializeField] private TView view;

        protected TView View => view;
        protected sealed override UIView BaseView => view;
    }
}
