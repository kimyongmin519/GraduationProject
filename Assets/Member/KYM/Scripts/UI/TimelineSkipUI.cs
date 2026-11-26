using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KYM.Scripts.UI
{
    public class TimelineSkipUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image progressImage;
        [SerializeField] private Sprite[] progressSprites;

        private TimelineManager _source;
        private int _displayedCount = -1;

        private void OnEnable()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            _displayedCount = -1;
            uiChannel.AddListener<TimelineSkipProgressEvent>(HandleProgress);
        }

        private void HandleProgress(TimelineSkipProgressEvent evt)
        {
            if (!evt.Visible)
            {
                if (_source != evt.Source) return;
                Hide();
                return;
            }

            _source = evt.Source;
            canvasGroup.alpha = 1f;
            int count = Mathf.FloorToInt(Mathf.Clamp01(evt.Progress) * (progressSprites.Length - 1));
            if (_displayedCount == count) return;

            _displayedCount = count;
            progressImage.sprite = progressSprites[count];
        }

        private void LateUpdate()
        {
            if (canvasGroup.alpha > 0f && (_source == null || !_source.enabled
                || !_source.gameObject.activeInHierarchy || !_source.IsPlaying))
                Hide();
        }

        private void Hide()
        {
            canvasGroup.alpha = 0f;
            _source = null;
            _displayedCount = -1;
        }

        private void OnDisable()
        {
            uiChannel.RemoveListener<TimelineSkipProgressEvent>(HandleProgress);
            Hide();
        }
    }
}
