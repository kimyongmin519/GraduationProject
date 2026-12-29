using System;
using LitMotion;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 시작값에서 끝값으로 서서히 바뀌는 이펙트의 부모.
    [Serializable]
    public abstract class AbstractValueEffect<TTarget, TValue> : AbstractUIEffect where TTarget : Component
    {
        [SerializeField] protected TTarget target;
        [SerializeField, Min(0f)] private float duration = 0.25f;
        [SerializeField] private Ease ease = Ease.OutCubic;

        private TValue _origin;
        private TValue _start;
        private TValue _end;

        public override float Length => duration;
        public override Component Target => target;
        protected abstract TValue Value { get; set; }

        // 인스펙터에 적은 값을 실제 값으로 바꾼다.
        protected abstract TValue GetFrom(TValue origin);
        protected abstract TValue GetTo(TValue origin);
        protected abstract TValue Lerp(TValue a, TValue b, float t);

        public override void RememberOrigin() => _origin = Value;
        public override void Restore() => Value = _origin;

        public override void Begin(bool fromCurrent)
        {
            _start = fromCurrent ? Value : GetFrom(_origin);
            _end = GetTo(_origin);
        }

        protected override void Apply(float progress) => Value = Lerp(_start, _end, EaseUtility.Evaluate(progress, ease));

        public override void BeginReturn()
        {
            _start = Value;
            _end = _origin;
        }

        public override void Return(float progress) => Value = Lerp(_start, _end, progress);
    }
}
