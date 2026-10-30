using System;
using System.Collections.Generic;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Enemies.Boss;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "SelectSkill", story: "[Enemy] select skill from [CombatProfile] for [TargetGameObject] into [ResultSkillIndex]", category: "Action/Combat", id: "b10d3a8f624a470c94b6b9e263d59701")]
    public partial class SelectSkillAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<EnemyCombatProfileSO> CombatProfile;
        [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;
        [SerializeReference] public BlackboardVariable<int> ResultSkillIndex;

        private readonly List<CombatSkillEntry> _candidates = new();

        protected override Status OnStart()
        {
            _candidates.Clear();
            if (ResultSkillIndex == null) return Status.Failure;
            ResultSkillIndex.Value = -1;

            AbstractEnemy enemy = Enemy?.Value;
            GameObject target = TargetGameObject?.Value;
            EnemyCombatProfileSO profile = CombatProfile?.Value;
            BossPhaseModule phases = enemy != null ? enemy.GetModule<BossPhaseModule>() : null;
            if (phases != null)
            {
                if (!phases.CanStartSkill) return Status.Failure;
                profile = phases.CurrentCombatProfile;
            }
            if (enemy == null || enemy.IsDead || target == null || profile == null || profile.skills == null)
                return Status.Failure;

            ISkillModule skillModule = enemy.SkillModule;
            if (skillModule == null || skillModule.IsUsingSkill) return Status.Failure;

            Vector3 offset = target.transform.position - enemy.transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            float healthRatio = enemy.Health.CurrentHealth / enemy.Health.MaxHealth;
            double totalWeight = 0d;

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

                if (!skillModule.CanUseSkill(entry.skillIndex, target)) continue;

                _candidates.Add(entry);
                totalWeight += entry.weight;
            }

            if (_candidates.Count == 0) return Status.Failure;

            double remainingWeight = Random.value * totalWeight;
            foreach (CombatSkillEntry entry in _candidates)
            {
                remainingWeight -= entry.weight;
                if (remainingWeight < 0d)
                {
                    ResultSkillIndex.Value = entry.skillIndex;
                    return Status.Success;
                }
            }

            // Random.value가 1인 경우에도 마지막 후보를 선택한다.
            ResultSkillIndex.Value = _candidates[_candidates.Count - 1].skillIndex;
            return Status.Success;
        }
    }
}
