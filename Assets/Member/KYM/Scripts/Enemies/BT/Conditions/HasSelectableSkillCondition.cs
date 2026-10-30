using System;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Enemies.Boss;
using Unity.Behavior;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Conditions
{
    [Serializable, Unity.Properties.GeneratePropertyBag]
    [Condition(name: "HasSelectableSkill", story: "[Enemy] has selectable skill in [CombatProfile] for [TargetGameObject]", category: "Conditions", id: "ad7635081f394bc69f02ab87559f41ee")]
    public partial class HasSelectableSkillCondition : Condition
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<EnemyCombatProfileSO> CombatProfile;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

        public override bool IsTrue()
        {
            AbstractEnemy enemy = Enemy?.Value;
            GameObject target = TargetGameObject?.Value;
            EnemyCombatProfileSO profile = CombatProfile?.Value;
            BossPhaseModule phases = enemy != null ? enemy.GetModule<BossPhaseModule>() : null;
            if (phases != null)
            {
                if (!phases.CanStartSkill) return false;
                profile = phases.CurrentCombatProfile;
            }
            if (enemy == null || enemy.IsDead || target == null || profile == null || profile.skills == null)
                return false;

            ISkillModule skillModule = enemy.SkillModule;
            if (skillModule == null || skillModule.IsUsingSkill) return false;

            Vector3 offset = target.transform.position - enemy.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            float healthRatio = enemy.Health.CurrentHealth / enemy.Health.MaxHealth;

            foreach (CombatSkillEntry entry in profile.skills)
            {
                if (entry == null || entry.skillIndex < 0
                    || !(entry.weight > 0f) || float.IsInfinity(entry.weight)
                    || !(entry.minPreferredDistance >= 0f)
                    || !(entry.maxPreferredDistance >= entry.minPreferredDistance))
                    continue;

                if (distance < entry.minPreferredDistance || distance > entry.maxPreferredDistance)
                    continue;

                if (!entry.IsHealthInRange(healthRatio)) continue;

                if (skillModule.CanUseSkill(entry.skillIndex, target)) return true;
            }

            return false;
        }
    }
}
