using System;
using System.Collections.Generic;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat
{
    [Serializable]
    public struct MainStatInfluence
    {
        public ActorMainStatSO mainStat;
        public List<SoftCap> softCaps;

        [NonSerialized] public StatInfluenceInstance AppliedInfluence;
    }

    [Serializable]
    public struct SoftCap
    {
        [Tooltip("증가량 곡선의 메인 스탯 좌표입니다. step을 1 이상 오름차순으로 설정하세요.")]
        public int step;
        [Tooltip("해당 step에 도달할 때의 1포인트당 증가량입니다. step 사이는 부드럽게 보간하고 마지막 이후에는 이 값을 유지합니다.")]
        public float ratio;
    }
}
