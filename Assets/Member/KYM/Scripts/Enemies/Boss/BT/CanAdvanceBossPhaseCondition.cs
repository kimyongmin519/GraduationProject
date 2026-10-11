using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss.BT
{
    [Serializable, GeneratePropertyBag]
    [Condition(name: "Can Advance Boss Phase", story: "[Enemy] can advance boss phase", category: "Conditions/Boss", id: "3b8b6787394b458db27bf7d95f22c364")]
    public partial class CanAdvanceBossPhaseCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        public override bool IsTrue() => Enemy?.Value != null
            && Enemy.Value.GetModule<BossPhaseModule>() is BossPhaseModule phases && phases.CanAdvancePhase;
    }
}
