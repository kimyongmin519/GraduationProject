using System;
using Member.KYM.Scripts.Enemies.Navigation;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Back to perfer distance", story: "[Enemy] retrat from [TargetGameObject]", category: "Action/Combat", id: "072ef79f4e34a996f2c78bce7494086f")]
    public partial class BackToPerferDistanceAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        private Transform _targetTrm;
        private Transform _selfTrm;
        private float _preferDistance;

        protected override Status OnStart()
        {
            if (TargetGameObject.Value == null || Enemy.Value is not IHasRangeData rangeEnemy)
                return Status.Failure;

            _selfTrm = Enemy.Value.transform;
            _targetTrm = TargetGameObject.Value.transform;
            _preferDistance = rangeEnemy.RangeData.PreferDistance;

            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            Vector3 distance = _targetTrm.position - _selfTrm.position;
            _selfTrm.forward = distance.normalized;

            if (distance.magnitude > _preferDistance)
                return Status.Success;

            return Status.Running;
        }
    }
}

