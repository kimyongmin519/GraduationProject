using System;
using LitMotion;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 아이콘과 글자를 보여주는 공용 칸. 무엇을 담는지는 모른다.
    public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image icon;
        [SerializeField, Tooltip("개수나 가격. 없으면 비워 둠")] private TMP_Text label;
        [SerializeField] private Button button;
        [SerializeField, Tooltip("없으면 비워 둠")] private GameObject highlight;
        [SerializeField, Tooltip("마우스를 올리면 커질 오브젝트")] private RectTransform target;
        [SerializeField, Tooltip("커지는 배율")] private float hoverPower = 1.08f;
        [SerializeField] private float hoverDuration = 0.1f;

        private MotionHandle _motion;

        public event Action Clicked;
        public event Action Hovered;

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        private void OnDisable()
        {
            _motion.TryCancel();
            target.localScale = Vector3.one;
        }

        public void Set(Sprite sprite, string text = "")
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            if (label != null) label.text = text;
        }

        public void SetHighlight(bool on)
        {
            if (highlight != null) highlight.SetActive(on);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ScaleTo(hoverPower);
            Hovered?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData) => ScaleTo(1f);

        private void ScaleTo(float scale)
        {
            _motion.TryCancel();
            _motion = LMotion.Create(target.localScale, Vector3.one * scale, hoverDuration)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(target, static (value, rect) => rect.localScale = value);
        }
    }
}
