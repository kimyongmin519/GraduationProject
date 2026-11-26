using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.Enemies;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentCombatEventModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO combatChannel;

        private Agent _agent;
        private AbstractEnemy _enemy;

        public void Initialize(ModuleOwner owner)
        {
            _agent = owner as Agent;
            _enemy = owner as AbstractEnemy;
            Debug.Assert(_agent != null, "전투 이벤트 모듈은 Agent 전용입니다.", this);
        }

        public void AfterInit()
        {
            _agent.OnDamageReceived += HandleDamageReceived;
        }

        private void HandleDamageReceived(DamageDataContext damage)
        {
            EnemyDataSO enemyData = _enemy != null ? _enemy.EnemyData : null;
            bool defeated = _enemy != null && _agent.IsDead;

            // 무적과 사망 대상은 Agent가 이미 걸렀으며, 치명타도 명중으로 전달한다.
            combatChannel.RaiseEvent(CombatEvents.Hit.InitData(_agent, enemyData, damage));
            if (defeated)
                combatChannel.RaiseEvent(CombatEvents.EnemyDefeated.InitData(_enemy, enemyData, damage));
        }

        private void OnDestroy()
        {
            if (_agent != null)
                _agent.OnDamageReceived -= HandleDamageReceived;
        }
    }
}
