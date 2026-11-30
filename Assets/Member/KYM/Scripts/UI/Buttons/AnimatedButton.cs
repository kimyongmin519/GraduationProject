using System;
using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Member.KYM.Scripts.UI.Buttons
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class AnimatedButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [FormerlySerializedAs("textTransform")]
        [SerializeField] private RectTransform scaleTarget;
        [FormerlySerializedAs("flameOutline")]
        [SerializeField] private GameObject outlineObject;
        [SerializeField, Min(1f)] private float hoverScale = 1.08f;
        [SerializeField, Min(0f)] private float scaleDuration = 0.15f;
        [SerializeField] private Ease scaleEase = Ease.OutQuad;

        [Header("버튼 사운드")]
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO hoverSound;
        [SerializeField] private SoundClipSO clickSound;

        public UnityEvent onClick = new();
        public event Action<AnimatedButton, bool> OnHoverChanged;

        private Button _button;
        private Vector3 _baseScale;
        private MotionHandle _scaleMotion;
        private bool _hovered;

        protected virtual void Awake()
        {
            _button = GetComponent<Button>();
            _baseScale = scaleTarget != null ? scaleTarget.localScale : Vector3.one;
            if (outlineObject != null)
            {
                foreach (Graphic graphic in outlineObject.GetComponentsInChildren<Graphic>(true))
                    graphic.raycastTarget = false;
                outlineObject.SetActive(false);
            }
        }

        protected virtual void OnEnable() => _button.onClick.AddListener(HandleClick);
        private void HandleClick()
        {
            PlaySound(clickSound);
            onClick.Invoke();
        }

        private void PlaySound(SoundClipSO sound)
        {
            if (soundChannel != null && sound != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(Vector3.zero, sound));
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button.interactable) SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData) => SetHovered(false);
        public void ClearHover() => SetHovered(false);

        private void SetHovered(bool hovered)
        {
            if (_hovered == hovered) return;
            _hovered = hovered;
            if (hovered) PlaySound(hoverSound);
            _scaleMotion.TryCancel();
            if (outlineObject != null) outlineObject.SetActive(hovered);

            if (scaleTarget != null)
            {
                Vector3 target = _baseScale * (hovered ? hoverScale : 1f);
                if (scaleDuration <= 0f) scaleTarget.localScale = target;
                else
                    _scaleMotion = LMotion.Create(scaleTarget.localScale, target, scaleDuration)
                        .WithEase(scaleEase)
                        .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                        .BindToLocalScale(scaleTarget);
            }

            OnHoverChanged?.Invoke(this, hovered);
        }

        protected virtual void OnDisable()
        {
            _button.onClick.RemoveListener(HandleClick);
            _scaleMotion.TryCancel();
            if (scaleTarget != null) scaleTarget.localScale = _baseScale;
            if (outlineObject != null) outlineObject.SetActive(false);
            if (!_hovered) return;
            _hovered = false;
            OnHoverChanged?.Invoke(this, false);
        }
    }
}
