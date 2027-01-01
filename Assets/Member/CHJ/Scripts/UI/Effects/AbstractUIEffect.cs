using System;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 모든 UI Effect들의 부모. MonoBehaviour가 아니라서 직렬화한 다음 리스트에 담아서 쓴다.
    [Serializable]
    public abstract class AbstractUIEffect
    {
        private float _startTime;
        private float _endTime;
        
        // 맨 앞 상태인지
        public bool IsFirst { get; set; }
        public virtual float Length => 0f;
        
        // 즉각적으로 바뀌는 것인지
        public virtual bool IsInstant => false;
        // 어떤 컴포넌트를 바꿀것인지
        public abstract Component Target { get; }
        // 같은 Effect인지 확인
        public bool IsSame(AbstractUIEffect other) => other.GetType() == GetType() && other.Target == Target;
        public AbstractUIEffect Clone() => (AbstractUIEffect)MemberwiseClone();

        // 재생할 수 없으면 이유를, 괜찮으면 null을 돌려준다.
        public virtual string GetProblem() => Target == null ? "대상이 비어 있습니다." : null;

        public void SetStartTime(float time)
        {
            _startTime = time;
            _endTime = time + Length;
        }

        // time초일 때의 모습을 보여준다.
        public void Evaluate(float time)
        {
            if (time >= _endTime) Apply(1f);
            else if (time >= _startTime) Apply((time - _startTime) / Length);
            else if (IsFirst) Apply(0f); // 차례가 오기 전에는 시작 모습
        }

        public virtual void RememberOrigin() { }
        public abstract void Restore();

        // fromCurrent면 시작값 대신 지금 모습에서 시작한다.
        public abstract void Begin(bool fromCurrent);
        protected abstract void Apply(float progress);

        // 지금 모습에서 원래 모습으로 서서히 돌아간다.
        public virtual void BeginReturn() { }
        public virtual void Return(float progress) { }
    }
}
