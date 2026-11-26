using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(HealthModule), typeof(ActionDataModule), typeof(ActorStatModule))]
    public class Dummy : Agent
    {
        protected override void HandleHitEvent()
        {
            // 피해와 피드백은 Agent가 처리하고, 전투 상태로는 전환하지 않는다.
        }
    }
}
