using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class EnemyKillObjective : TutorialObjective
    {
        private readonly EnemyKillObjectiveDataSO _data;
        private readonly GameEventChannelSO _channel;
        private readonly PlayerController _player;

        public EnemyKillObjective(EnemyKillObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _data = data;
            _channel = context.TutorialChannel;
            _player = context.Player;
        }

        protected override void OnBegin()
        {
            _channel.AddListener<EnemyDefeatedEvent>(HandleEnemyDefeated);
        }

        protected override void OnEnd()
        {
            _channel.RemoveListener<EnemyDefeatedEvent>(HandleEnemyDefeated);
        }

        private void HandleEnemyDefeated(EnemyDefeatedEvent evt)
        {
            if (evt.Damage.Attacker != _player) return;
            if (_data.TargetEnemy != null && evt.EnemyData != _data.TargetEnemy) return;

            AddProgress();
        }
    }
}
