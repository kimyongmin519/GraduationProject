using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class DamageCalculateModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [Header("스탯 관련")]
        [SerializeField] private ActorSubStatSO attackDamageDefinition;

        private ModuleOwner _owner;
        private IActorStatModule _statModule;
        private ActorSubStatSO _attackDamage;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _statModule = owner.GetModule<IActorStatModule>();

            Debug.Assert(_statModule != null, "데미지 계산에는 ActorStatModule이 필요합니다.");
        }

        public void AfterInit()
        {
            _attackDamage = _statModule.GetSubStat(attackDamageDefinition);
        }

        public DamageData CreateDamage(WeaponAttackSelection attack, AttackStepData step, Vector3 direction)
        {
            DamageData damage = CreateDamage(attack.BaseDamage, step.damageMultiplier, direction);
            damage.KnockbackForce = step.knockbackForce;
            damage.KnockbackDuration = Mathf.Max(0f, step.knockbackDuration);
            return damage;
        }

        public DamageData  CreateDamage(SkillDataSO skill, Vector3 direction)
        {
            return CreateDamage(skill.baseDamage, skill.damageMultiplier, direction);
        }

        //나중에 수정해야함 <- 태윤이 콜렉션으로
        private DamageData CreateDamage(float baseDamage, float multiplier, Vector3 direction)
        {
            direction.y = 0f;
            return new DamageData
            {
                DamageAmount = Mathf.Max(0f, _attackDamage.CurrentValue + baseDamage) * Mathf.Max(0f, multiplier),
                Attacker = _owner,
                KnockbackDirection = direction.normalized
            };
        }
    }
}
