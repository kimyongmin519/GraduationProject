using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public enum HitReactionType
    {
        AddtiveHit = 0,
        LightHit = 1,
        MiddleHit = 2,
        HeavyHit = 3
    }

    [Serializable]
    public class StunStageData
    {
        [Min(0f)] public float threshold;
        public HitReactionType reactionType;
    }
    
    [CreateAssetMenu(fileName = "StunGaugeData", menuName = "KymSO/Combat/Stun gauge data", order = 0)]
    public class StunGaugeDataSO : ScriptableObject
    {
        [Min(0f)] public float maxGauge = 100f;
        [Min(0f)] public float decreasePerSecond = 10f;
        [Tooltip("LightHit 이상 경직이 발생하면 스턴 게이지를 0으로 초기화합니다.")]
        public bool resetGaugeOnStun;

        public StunStageData[] stages;
    }
}
