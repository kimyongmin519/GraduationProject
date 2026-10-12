using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.Boss.BT
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Boss Phase Transition", story: "Play [Enemy] boss phase transition", category: "Action/Boss", id: "fa56fe188f6a46e08e62a4ab0b1d2429")]
    public partial class BossPhaseTransitionAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        private BossPhaseModule _phases;
        private BossPhaseTransitionPlayback _playback;
        private int _transitionId;
        private int _targetPhase;

        protected override Status OnStart()
        {
            _transitionId = -1;
            _playback = null;
            _phases = Enemy?.Value?.GetModule<BossPhaseModule>();
            if (_phases == null || !_phases.isActiveAndEnabled || !_phases.IsTransitioning
                || Enemy.Value.IsDead || !Enemy.Value.isActiveAndEnabled) return Status.Failure;
            _transitionId = _phases.TransitionId;
            _targetPhase = _phases.CurrentPhaseIndex + 1;
            _playback = new BossPhaseTransitionPlayback(Enemy.Value, _phases);
            if (_playback.Start()) return Status.Running;
            _phases.FailTransition(_transitionId);
            return Status.Failure;
        }

        protected override Status OnUpdate()
        {
            if (Enemy.Value == null || Enemy.Value.IsDead || !Enemy.Value.isActiveAndEnabled
                || _phases == null || !_phases.isActiveAndEnabled) return Status.Failure;
            if (!_phases.IsTransitioning || _phases.TransitionId != _transitionId)
                return _phases.CurrentPhaseIndex == _targetPhase ? Status.Success : Status.Failure;
            if (!_playback.Finished) return Status.Running;
            _playback.Dispose();
            return _phases.CompleteTransition(_transitionId) ? Status.Success : Status.Failure;
        }

        protected override void OnEnd()
        {
            _playback?.Dispose();
            _playback = null;
            // 중단하거나 사망하면 다음 페이즈를 적용하지 않고 전환 잠금을 해제한다.
            if (_phases != null) _phases.CancelTransition(_transitionId);
            _phases = null;
        }
    }
}
