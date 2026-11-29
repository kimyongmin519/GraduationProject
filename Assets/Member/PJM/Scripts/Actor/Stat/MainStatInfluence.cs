using System;
using System.Collections.Generic;
using Member.PJM.Scripts.Actor.Stat.SO;

namespace Member.PJM.Scripts.Actor.Stat
{
    [Serializable]
    public struct MainStatInfluence
    {
        public ActorMainStatSO mainStat;
        public List<SoftCap> softCaps;

        [NonSerialized] public StatInfluenceInstance AppliedInfluence;
    }

}
