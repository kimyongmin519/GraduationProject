using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using System;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyCoinDropModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO systemChannel;
        [SerializeField] private Transform dropPoint;
        [SerializeField] private Vector3 dropOffset = Vector3.up * 0.5f;
        [SerializeField, Min(0f)] private float dropDelay = 1f;

        private AbstractEnemy _enemy;

        public void Initialize(ModuleOwner owner)
        {
            _enemy = owner as AbstractEnemy;
        }

        public void AfterInit()
        {
            _enemy.OnDeath.AddListener(HandleDeath);
        }

        private async void HandleDeath()
        {
            int amount = _enemy.EnemyData.CoinReward;
            if (amount <= 0) return;

            try
            {
                await Awaitable.WaitForSecondsAsync(dropDelay, destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            Vector3 position = dropPoint.position + dropOffset;
            systemChannel.RaiseEvent(CoinEvents.Drop.InitData(amount, position));
        }

        private void OnDestroy()
        {
            if (_enemy != null)
                _enemy.OnDeath.RemoveListener(HandleDeath);
        }
    }
}
