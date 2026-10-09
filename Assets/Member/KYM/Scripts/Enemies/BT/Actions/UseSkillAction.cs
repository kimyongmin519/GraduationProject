using System;
using Member.KYM.Scripts.CombatSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "UseSkill", story: "[Enemy] use [SkillNumber] to [TargetGameObject]", category: "Action/Combat", id: "c252b858b9e78be3bcdfbfb03289576c")]
    public partial class UseSkillAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<int> SkillNumber;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        private ISkillModule _skillModule;
        private bool _isSkillEnd;

        protected override Status OnStart()
        {
            if (Enemy.Value == null || SkillNumber.Value < 0)
            {
                Debug.LogWarning("Enemy 또는 Number가 할당되지 않았습니다. 행동이 실패로 간주됩니다.");
                return Status.Failure;
            }

            _skillModule = Enemy.Value.SkillModule;

            _isSkillEnd = false;
            _skillModule.UseSkill(SkillNumber.Value, TargetGameObject.Value);
            _skillModule.OnCurrentSkillEnd += HandleSkillEnd;
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            return _isSkillEnd ? Status.Success : Status.Running;
        }

        protected override void OnEnd()
        {
            if (_skillModule != null)
            {
                _skillModule.OnCurrentSkillEnd -= HandleSkillEnd;
                _skillModule.StopSkillIfNotFinished(); //현재 스킬이 올바르게 종료되지 않고 여길 나가게 되면.
            }
        }

        private void HandleSkillEnd() => _isSkillEnd = true;
    }
}

