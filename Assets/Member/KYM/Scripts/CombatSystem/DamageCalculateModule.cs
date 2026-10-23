using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem
{
    public class DamageCalculateModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [Header("데미지 계산 스탯")]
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

            Debug.Assert(_attackDamage != null, "공격력 스탯을 ActorStatModule에 등록해야 합니다.");
        }

        /*public DamageData CreateDamage(WeaponAttackSelection attack, AttackStepData step, Vector3 direction)
        {
            
        }*/
    }
}