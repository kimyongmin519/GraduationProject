using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 위치를 바꾼다.
    [Serializable, DisplayName("이동")]
    public class MoveEffect : AbstractValueEffect<RectTransform, Vector2>
    {
        [SerializeField, Tooltip("원래 위치에서 떨어진 거리")] private Vector2 from;
        [SerializeField, Tooltip("원래 위치에서 떨어진 거리")] private Vector2 to;

        protected override Vector2 Value
        {
            get => target.anchoredPosition;
            set => target.anchoredPosition = value;
        }

        protected override Vector2 GetFrom(Vector2 origin) => origin + from;
        protected override Vector2 GetTo(Vector2 origin) => origin + to;
        protected override Vector2 Lerp(Vector2 a, Vector2 b, float t) => Vector2.LerpUnclamped(a, b, t);

        public override string GetProblem()
        {
            string problem = base.GetProblem();
            if (problem != null) return problem;
            return IsPlacedByLayout() ? "레이아웃 그룹의 자식은 움직일 수 없습니다." : null;
        }

        private bool IsPlacedByLayout()
        {
            Transform parent = target.parent;
            if (parent == null || !parent.TryGetComponent(out LayoutGroup group) || !group.enabled) return false;
            return !target.TryGetComponent(out ILayoutIgnorer ignorer) || !ignorer.ignoreLayout;
        }
    }
}
