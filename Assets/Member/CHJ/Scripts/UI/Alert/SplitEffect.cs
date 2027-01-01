using System;
using System.ComponentModel;
using Member.CHJ.Scripts.UI.Effects;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Alert
{
    // 판과 글자를 위아래로 가른다.
    [Serializable, DisplayName("가르기")]
    public class SplitEffect : AbstractValueEffect<SplitPlate, float>
    {
        [SerializeField, Tooltip("0이면 온전하고 1이면 다 갈라진 모습")] private float from;
        [SerializeField, Tooltip("0이면 온전하고 1이면 다 갈라진 모습")] private float to = 1f;

        protected override float Value
        {
            get => target.Open;
            set => target.Open = value;
        }

        protected override float GetFrom(float origin) => from;
        protected override float GetTo(float origin) => to;
        protected override float Lerp(float a, float b, float t) => Mathf.LerpUnclamped(a, b, t);
    }
}
