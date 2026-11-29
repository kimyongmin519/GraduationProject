using System;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.Module
{
    [Serializable]
    public struct MainStat
    {
        public ActorMainStatSO mainStat;
        [Range(1, 100)] public int defaultValue;
    }

    [Serializable]
    public struct SubStat
    {
        public ActorSubStatSO subStat;
        [Min(0)] public float defaultValue;
    }
}
