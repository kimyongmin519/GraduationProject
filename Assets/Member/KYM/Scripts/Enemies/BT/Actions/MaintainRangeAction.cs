using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Maintain Range", story: "[Enemy] maintain distance from [TargetGameObject]",
        category: "Action/Navigation", id: "331ad37d04c4455e8a5a98a5e91fa21d")]
    public partial class MaintainRangeAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        private CommonRangeEnemy _enemy;
        private int _currentClip;
        private Vector3 _destination;

        protected override Status OnStart()
        {
            _enemy = Enemy.Value as CommonRangeEnemy;
            _currentClip = 0;
            return OnUpdate();
        }

        protected override Status OnUpdate()
        {
            if (_enemy == null || _enemy.IsDead || TargetGameObject.Value == null)
                return Status.Failure;

            var agent = _enemy.NavMovement.NavAgent;
            if (!agent.isOnNavMesh || agent.isOnOffMeshLink) return Status.Running;

            Transform target = TargetGameObject.Value.transform;
            Vector3 offset = target.position - _enemy.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            RangeEnemyDataSO range = _enemy.RangeData;

            // 스킬이 준비되면 상위 Abort가 이 행동을 중단하고 프로필에서 다시 선택한다.
            if (distance > range.MaxRange ||
                (distance > range.MinRange && _enemy.Sensor.HasObstacle(offset.normalized, distance)))
            {
                if ((!agent.hasPath && !agent.pathPending) || (_destination - target.position).sqrMagnitude > 0.25f)
                {
                    _destination = target.position;
                    _enemy.NavMovement.SetDestination(_destination);
                }
                Play(distance > range.SprintDistance ? _enemy.Run.ParamHash : _enemy.Walk.ParamHash);
                return Status.Running;
            }

            if (agent.hasPath || agent.pathPending) agent.ResetPath();
            if (distance > 0.001f)
                _enemy.transform.forward = offset / distance;

            Play(_enemy.Idle.ParamHash);
            return Status.Running;
        }

        private void Play(int hash)
        {
            if (_currentClip == hash) return;
            _currentClip = hash;
            _enemy.Renderer.PlayClip(hash, 0.12f, 0f);
        }

        protected override void OnEnd()
        {
            if (_enemy == null) return;
            var agent = _enemy.NavMovement.NavAgent;
            if (agent.isOnNavMesh && !agent.isOnOffMeshLink) agent.ResetPath();
            if (!_enemy.IsDead && !_enemy.IsStaggered)
                Play(_enemy.Idle.ParamHash);
        }
    }
}
