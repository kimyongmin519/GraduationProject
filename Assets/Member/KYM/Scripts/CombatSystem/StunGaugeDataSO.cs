using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public enum HitReactionType
    {
        Additive,
        Light,
        Heavy,
        Launch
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

        public StunStageData[] stages;
    }
}