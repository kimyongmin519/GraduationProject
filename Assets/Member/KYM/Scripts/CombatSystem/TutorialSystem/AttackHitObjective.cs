using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class AttackHitObjective : TutorialObjective
    {
        private readonly AttackHitObjectiveDataSO _data;
        private readonly GameEventChannelSO _channel;
        private readonly PlayerController _player;

        public AttackHitObjective(AttackHitObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _data = data;
            _channel = context.TutorialChannel;
            _player = context.Player;
        }

        protected override void OnBegin()
        {
            _channel.AddListener<AgentHitEvent>(HandleHit);
        }

        protected override void OnEnd()
        {
            _channel.RemoveListener<AgentHitEvent>(HandleHit);
        }

        private void HandleHit(AgentHitEvent evt)
        {
            if (evt.Damage.Attacker != _player || evt.Target == _player) return;
            if (evt.Damage.AttackType != _data.AttackType) return;
            if (_data.TargetEnemy != null && evt.EnemyData != _data.TargetEnemy) return;

            AddProgress();
        }
    }
}
