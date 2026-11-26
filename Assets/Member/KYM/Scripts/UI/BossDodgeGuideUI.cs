using GGMLib.EventSystem;
using LitMotion;
using Member.KYM.Scripts.CoreSystem.Events;
using TMPro;
using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    public class BossDodgeGuideUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageText;
        [SerializeField, Min(0f)] private float fadeDuration = 0.15f;

        private MotionHandle _fadeMotion;

        private void OnEnable()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            uiChannel.AddListener<SetBossDodgeGuideUIEvent>(HandleSetUI);
        }

        private void HandleSetUI(SetBossDodgeGuideUIEvent evt)
        {
            _fadeMotion.TryCancel();
            if (evt.Visible) messageText.text = evt.Message;
            float alpha = evt.Visible ? 1f : 0f;
            if (fadeDuration <= 0f)
            {
                canvasGroup.alpha = alpha;
                return;
            }

            _fadeMotion = LMotion.Create(canvasGroup.alpha, alpha, fadeDuration)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(canvasGroup, (value, group) => group.alpha = value);
        }

        private void OnDisable()
        {
            uiChannel.RemoveListener<SetBossDodgeGuideUIEvent>(HandleSetUI);
            _fadeMotion.TryCancel();
            canvasGroup.alpha = 0f;
        }
    }
}
