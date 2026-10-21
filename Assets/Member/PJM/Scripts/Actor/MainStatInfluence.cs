using System;
using System.Collections.Generic;

namespace Member.PJM.Scripts.Actor
{
    [Serializable]
    public struct MainStatInfluence
    {
        public ActorMainStatSO mainStat;
        public List<SoftCap> softCaps;
    }

    [Serializable]
    public struct SoftCap
    {
        public int step;
        public float ratio;
    }
}