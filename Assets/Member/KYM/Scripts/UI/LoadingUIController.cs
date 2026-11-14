using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class LoadingUIController : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        private CanvasGroup _canvasGroup;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            SetVisible(false);
            uiChannel.AddListener<SetLoadingUIEvent>(HandleSetLoadingUI);
        }

        private void OnDisable()
        {
            uiChannel.RemoveListener<SetLoadingUIEvent>(HandleSetLoadingUI);
        }

        private void HandleSetLoadingUI(SetLoadingUIEvent evt) => SetVisible(evt.Visible);

        private void SetVisible(bool visible)
        {
            _canvasGroup.alpha = visible ? 1f : 0f;
            _canvasGroup.blocksRaycasts = visible;
        }
    }
}
