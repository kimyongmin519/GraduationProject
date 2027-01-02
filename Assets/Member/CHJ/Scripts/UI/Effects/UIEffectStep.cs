using System;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // 연출의 한 칸. 어떤 이펙트를 언제 시작할지 정한다.
    [Serializable]
    public class UIEffectStep
    {
        [SerializeReference] public AbstractUIEffect effect;
        [Tooltip("앞 이펙트와 동시에 시작함")]
        public bool withPrevious;
        [Min(0f)] public float delay;

        // 재생할 수 없으면 이유를, 괜찮으면 null을 돌려준다.
        public string GetProblem() => effect == null ? "이펙트를 고르지 않았습니다." : effect.GetProblem();
    }
}
