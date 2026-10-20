using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Set Random Animator Index", story: "[Enemy] set [Parameter] to random integer between [Min] and [Max]", category: "Action/Animation", id: "54eabf8fd09f4ec68ac95b0a61e736a4")]
    public partial class SetRandomAnimatorIndexAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Parameter;
        [SerializeReference] public BlackboardVariable<int> Min = new(0);
        [SerializeReference] public BlackboardVariable<int> Max = new(1);

        protected override Status OnStart()
        {
            if (Enemy.Value == null || Parameter.Value == null) return Status.Failure;
            int min = Mathf.Min(Min.Value, Max.Value);
            int max = Mathf.Max(Min.Value, Max.Value);
            int index = Random.Range(min, max + 1);
            Enemy.Value.Renderer.Animator.SetFloat(Parameter.Value.ParamHash, index);
            return Status.Success;
        }
    }
}
