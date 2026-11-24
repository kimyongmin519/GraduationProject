using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyCoinDropModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO systemChannel;
        [SerializeField] private Vector3 dropOffset = Vector3.up * 0.5f;

        private AbstractEnemy _enemy;

        public void Initialize(ModuleOwner owner)
        {
            _enemy = owner as AbstractEnemy;
        }

        public void AfterInit()
        {
            _enemy.OnDeath.AddListener(HandleDeath);
        }

        private void HandleDeath()
        {
            int amount = _enemy.EnemyData.CoinReward;
            if (amount <= 0) return;

            Vector3 position = _enemy.transform.position + dropOffset;
            systemChannel.RaiseEvent(CoinEvents.Drop.InitData(amount, position));
        }

        private void OnDestroy()
        {
            if (_enemy != null)
                _enemy.OnDeath.RemoveListener(HandleDeath);
        }
    }
}