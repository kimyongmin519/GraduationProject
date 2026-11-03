using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.Boss.BT
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Play Boss Phase Animation", story: "[Enemy] play phase [AnimationType] with default [DefaultClip]", category: "Action/Boss", id: "0db5ce4093594e95b021847f620ae35d")]
    public partial class PlayBossPhaseAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<BossPhaseAnimationType> AnimationType = new(BossPhaseAnimationType.Idle);
        [SerializeReference] public BlackboardVariable<AnimParamSO> DefaultClip;
        [SerializeReference] public BlackboardVariable<int> Layer = new(0);
        [SerializeReference] public BlackboardVariable<float> Position = new(0f);
        [SerializeReference] public BlackboardVariable<float> CrossDuration = new(0.2f);

        protected override Status OnStart()
        {
            AbstractEnemy enemy = Enemy?.Value;
            if (enemy == null || enemy.IsDead || enemy.Renderer == null || AnimationType == null)
                return Status.Failure;

            BossPhaseModule phases = enemy.GetModule<BossPhaseModule>();
            // 전환 애니메이션이 끝나기 전에 IDLE이나 추격 애니메이션으로 덮어쓰지 않는다.
            if (phases != null && phases.IsTransitioning) return Status.Failure;

            AnimParamSO clip = ResolveClip(phases?.CurrentPhase, AnimationType.Value, DefaultClip?.Value);
            if (clip == null) return Status.Failure;
            enemy.Renderer.PlayClip(clip.ParamHash, crossFadeDuration: CrossDuration?.Value ?? 0.2f, normalizedTime: Position?.Value ?? 0f, layerIndex: Layer?.Value ?? 0);
            return Status.Success;
        }

        internal static AnimParamSO ResolveClip(BossPhaseDataSO phase, BossPhaseAnimationType type, AnimParamSO defaultClip)
        {
            // 공유 SO나 Blackboard를 수정하지 않고 해당 보스의 현재 페이즈 설정만 읽는다.
            switch (type)
            {
                case BossPhaseAnimationType.Idle:
                    return phase != null && phase.IdleAnimation != null ? phase.IdleAnimation : defaultClip;
                case BossPhaseAnimationType.Chase:
                    return phase != null && phase.ChaseAnimation != null ? phase.ChaseAnimation : defaultClip;
                default:
                    return null;
            }
        }
    }
}
