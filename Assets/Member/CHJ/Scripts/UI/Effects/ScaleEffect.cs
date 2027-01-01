using System;
using System.ComponentModel;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 크기를 바꾼다.
    [Serializable, DisplayName("크기")]
    public class ScaleEffect : AbstractValueEffect<RectTransform, Vector2>
    {
        [SerializeField, Tooltip("원래 크기에 곱하는 배율")] private Vector2 from = Vector2.one;
        [SerializeField, Tooltip("원래 크기에 곱하는 배율")] private Vector2 to = Vector2.one;

        protected override Vector2 Value
        {
            get => target.localScale;
            set => target.localScale = new Vector3(value.x, value.y, target.localScale.z);
        }

        protected override Vector2 GetFrom(Vector2 origin) => Vector2.Scale(origin, from);
        protected override Vector2 GetTo(Vector2 origin) => Vector2.Scale(origin, to);
        protected override Vector2 Lerp(Vector2 a, Vector2 b, float t) => Vector2.LerpUnclamped(a, b, t);
    }
}
