using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "WaitForAnimation", story: "[Enemy] wait for [Clip] animation end at [Layer]", category: "Action/Animation", id: "3a106d205c1b4c640958c3db0573d007")]
    public partial class WaitForAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Clip = new();
        [SerializeReference] public BlackboardVariable<int> Layer = new(0);

        private AgentTrigger _trigger;
        protected bool _isAnimationEnd;
        private IRenderer _agentRenderer;
        private int _clipHash;
        private int _layer;

        protected override Status OnStart()
        {
            if (Enemy.Value == null || Enemy.Value.Trigger == null
                || Enemy.Value.Renderer == null || Clip.Value == null)
                return Status.Failure;

            _isAnimationEnd = false;
            _clipHash = Clip.Value.ParamHash;
            _layer = Layer.Value;
            _agentRenderer = Enemy.Value.Renderer;
            _trigger = Enemy.Value.Trigger;
            _trigger.OnAnimationEndDetailed += HandleAnimationEnd;
            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            return _isAnimationEnd ? Status.Success : Status.Running;
        }

        protected override void OnEnd()
        {
            if(_trigger != null)
                _trigger.OnAnimationEndDetailed -= HandleAnimationEnd;
        }

        private void HandleAnimationEnd(AnimationEvent animationEvent)
        {
            if (animationEvent == null) return;

            Animator animator = _agentRenderer.Animator;
            if (animator.IsInTransition(_layer)) return;

            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(_layer);

            if (currentState.shortNameHash != _clipHash) return;

            if (animationEvent.animatorStateInfo.fullPathHash != currentState.fullPathHash)
                return;

            _isAnimationEnd = true;
        }
    }
}

