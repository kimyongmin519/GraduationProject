using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "RandomInteger", story: "Random integer between [Min] and [Max] into [Result]", category: "Action/Blackboard", id: "a12ad7604f734d4ea7ac58f40b5a28d6")]
    public partial class RandomIntegerAction : Action
    {
        [SerializeReference] public BlackboardVariable<int> Min;
        [SerializeReference] public BlackboardVariable<int> Max;
        [SerializeReference] public BlackboardVariable<int> Result;

        protected override Status OnStart()
        {
            if (Min == null || Max == null || Result == null) return Status.Failure;

            int min = Mathf.Min(Min.Value, Max.Value);
            int max = Mathf.Max(Min.Value, Max.Value);

            if (min == max)
                Result.Value = min;
            else if (max < int.MaxValue)
                Result.Value = Random.Range(min, max + 1);
            else if (min > int.MinValue)
                Result.Value = Random.Range(min - 1, max) + 1;
            else
            {
                // 전체 int 범위도 상한 + 1 오버플로 없이 처리한다.
                int value = Random.Range(int.MinValue, 0);
                Result.Value = Random.Range(0, 2) == 0 ? value : ~value;
            }

            return Status.Success;
        }
    }
}
