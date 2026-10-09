using System;
using Member.KYM.Scripts.Agents;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "WaitForAnimation", story: "[Enemy] wait for animation end", category: "Action/Animation", id: "3a106d205c1b4c640958c3db0573d007")]
    public partial class WaitForAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

        private AgentTrigger _trigger;
        private bool _isAnimationEnd;
        private IRenderer _agentRenderer;

        protected override Status OnStart()
        {
            if(Enemy.Value == null || Enemy.Value.Trigger == null || Enemy.Value.AgentRenderer == null)
                return Status.Failure;

            _isAnimationEnd = false;
            _trigger = Enemy.Value.Trigger;
            _trigger.OnAnimationEnd += HandleAnimationEnd;
            _agentRenderer = Enemy.Value.AgentRenderer;
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            return _isAnimationEnd ? Status.Success : Status.Running;
        }

        protected override void OnEnd()
        {
            if(_trigger != null)
                _trigger.OnAnimationEnd -= HandleAnimationEnd;
        }

        private void HandleAnimationEnd()
        {
            if (_agentRenderer.Animator.IsInTransition(0)) return;
            _isAnimationEnd = true;
        }
    }
}

