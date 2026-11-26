using GGMLib.EventSystem;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Enemies;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class CombatEvents
    {
        public static readonly AgentHitEvent Hit = new();
        public static readonly EnemyDefeatedEvent EnemyDefeated = new();
    }

    public sealed class AgentHitEvent : GameEvent
    {
        public Agent Target { get; private set; }
        public EnemyDataSO EnemyData { get; private set; }
        public DamageDataContext Damage { get; private set; }

        public AgentHitEvent InitData(Agent target, EnemyDataSO enemyData, DamageDataContext damage)
        {
            Target = target;
            EnemyData = enemyData;
            Damage = damage;
            return this;
        }
    }

    public sealed class EnemyDefeatedEvent : GameEvent
    {
        public AbstractEnemy Enemy { get; private set; }
        public EnemyDataSO EnemyData { get; private set; }
        public DamageDataContext Damage { get; private set; }

        public EnemyDefeatedEvent InitData(AbstractEnemy enemy, EnemyDataSO enemyData, DamageDataContext damage)
        {
            Enemy = enemy;
            EnemyData = enemyData;
            Damage = damage;
            return this;
        }
    }
}
