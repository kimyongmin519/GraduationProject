using System;
using System.ComponentModel;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 대상과 그 자식의 투명도를 바꾼다.
    [Serializable, DisplayName("페이드")]
    public class FadeEffect : AbstractValueEffect<CanvasGroup, float>
    {
        [SerializeField, Range(0f, 1f)] private float from;
        [SerializeField, Range(0f, 1f)] private float to = 1f;

        protected override float Value
        {
            get => target.alpha;
            set => target.alpha = value;
        }

        protected override float GetFrom(float origin) => from;
        protected override float GetTo(float origin) => to;
        protected override float Lerp(float a, float b, float t) => Mathf.LerpUnclamped(a, b, t);
    }
}
