using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.Boss.BT
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Advance Boss Phase", story: "Advance [Enemy] boss phase", category: "Action/Boss", id: "a49a4f5617ea4468a4096643b11f665a3")]
    public partial class AdvanceBossPhaseAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        protected override Status OnStart() => Enemy?.Value != null
            && Enemy.Value.GetModule<BossPhaseModule>() is BossPhaseModule phases && phases.TryAdvancePhase()
                ? Status.Success : Status.Failure;
    }
}
