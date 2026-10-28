using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.Module
{
    [Serializable]
    public struct MainStat
    {
        public ActorMainStatSO mainStat;
        [Range(1, 100)] public int defaultValue;
    }
    
    [Serializable]
    public struct SubStat
    {
        public ActorSubStatSO subStat;
        [Min(0)] public float defaultValue;
    }
    
    /// <summary>
    /// 액터별 런타임 스탯 복제본을 관리하는 공용 모듈입니다.
    /// 플레이어와 모든 적의 ModuleOwner 하위에 동일하게 사용할 수 있습니다.
    /// </summary>
    public class ActorStatModule : MonoBehaviour, IModule, IActorStatModule
    {
        [SerializeField] private List<MainStat> mainStatDefinitions = new();
        [SerializeField] private List<SubStat> subStatDefinitions = new();

        private readonly Dictionary<ActorMainStatSO, ActorMainStatSO> _mainStats = new();
        private readonly Dictionary<ActorSubStatSO, ActorSubStatSO> _subStats = new();
        private bool _isInitialized;
        

        public bool IsInitialized => _isInitialized;

        private void Awake()
        {
            Initialize(GetComponentInParent<ModuleOwner>());
        }

        public void Initialize(ModuleOwner owner)
        {
            if (_isInitialized)
                return;

            CreateMainStats();
            CreateSubStats();
            RebindSubStatInfluences();
            RefreshAllSubStats();

            SubscribeMainStats();
            _isInitialized = true;
        }

        public ActorMainStatSO GetMainStat(ActorMainStatSO definition)
        {
            return _mainStats.GetValueOrDefault(definition);
        }

        public bool TryGetMainStat(ActorMainStatSO definition, out ActorMainStatSO stat)
        {
            return _mainStats.TryGetValue(definition, out stat);
        }

        public ActorSubStatSO GetSubStat(ActorSubStatSO definition)
        {
            return _subStats.GetValueOrDefault(definition);
        }

        public bool TryGetSubStat(ActorSubStatSO definition, out ActorSubStatSO stat)
        {
            return _subStats.TryGetValue(definition, out stat);
        }

        private void CreateMainStats()
        {
            foreach (MainStat definition in mainStatDefinitions)
            {
                if (definition.mainStat == null || _mainStats.ContainsKey(definition.mainStat))
                {
                    Debug.LogError($"{name}: 메인 스탯 정의가 비어 있거나 중복되었습니다.", this);
                    continue;
                }

                ActorMainStatSO runtimeStat = Instantiate(definition.mainStat);
                runtimeStat.ResetForSpawn(definition.defaultValue);
                _mainStats.Add(definition.mainStat, runtimeStat);
            }
        }

        private void CreateSubStats()
        {
            foreach (SubStat definition in subStatDefinitions)
            {
                if (definition.subStat == null || _subStats.ContainsKey(definition.subStat))
                {
                    Debug.LogError($"{name}: 서브 스탯 정의가 비어 있거나 중복되었습니다.", this);
                    continue;
                }

                ActorSubStatSO runtimeStat = Instantiate(definition.subStat);
                runtimeStat.ResetRuntimeState();
                runtimeStat.InitializeValue(definition.defaultValue, runtimeStat.DefaultValueTarget);
                _subStats.Add(definition.subStat, runtimeStat);
            }
        }

        private void RebindSubStatInfluences()
        {
            foreach (ActorSubStatSO subStat in _subStats.Values)
            {
                if (subStat.mainStatInfluences == null)
                    continue;

                for (int i = 0; i < subStat.mainStatInfluences.Count; i++)
                {
                    MainStatInfluence influence = subStat.mainStatInfluences[i];
                    if (_mainStats.TryGetValue(influence.mainStat, out ActorMainStatSO mainStat))
                    {
                        influence.mainStat = mainStat;
                        subStat.mainStatInfluences[i] = influence;
                    }
                }
            }
        }

        private void SubscribeMainStats()
        {
            foreach (ActorMainStatSO mainStat in _mainStats.Values)
                mainStat.OnValueChanged += HandleMainStatValueChanged;
        }

        private void RefreshAllSubStats()
        {
            foreach (ActorSubStatSO subStat in _subStats.Values)
                RefreshSubStat(subStat);
        }

        private void HandleMainStatValueChanged(ActorMainStatSO mainStat, int currentValue, int prevValue)
        {
            foreach (ActorSubStatSO subStat in _subStats.Values)
                RefreshSubStat(subStat);
        }

        private void RefreshSubStat(ActorSubStatSO subStat)
        {
            if (subStat.mainStatInfluences == null)
                return;

            for (int i = 0; i < subStat.mainStatInfluences.Count; i++)
            {
                MainStatInfluence influence = subStat.mainStatInfluences[i];
                if (influence.mainStat == null || influence.mainStat.Value <= 1)
                {
                    influence.AppliedInfluence?.Remove();
                    influence.AppliedInfluence = null;
                    subStat.mainStatInfluences[i] = influence;

                    continue;
                }

                if (influence.AppliedInfluence != null &&
                    influence.AppliedInfluence.ValueTarget != subStat.DefaultValueTarget)
                {
                    influence.AppliedInfluence.Remove();
                    influence.AppliedInfluence = null;
                }

                float amount = CalculateInfluenceValue(influence);
                if (influence.AppliedInfluence != null)
                    influence.AppliedInfluence.SetAmount(amount);
                else
                    influence.AppliedInfluence = subStat.AddInfluence(StatInfluenceType.Add, amount);

                subStat.mainStatInfluences[i] = influence;
            }
        }

        private static float CalculateInfluenceValue(MainStatInfluence influence)
        {
            if (influence.mainStat == null || influence.softCaps == null || influence.softCaps.Count == 0)
                return 0f;

            AnimationCurve curve = SoftCapUtility.CreateRatioCurve(influence.softCaps);
            return SoftCapUtility.CalculateGrowth(influence.mainStat.Value, curve);
        }

        private void OnDestroy()
        {
            foreach (ActorMainStatSO stat in _mainStats.Values)
            {
                stat.OnValueChanged -= HandleMainStatValueChanged;
                Destroy(stat);
            }

            foreach (ActorSubStatSO stat in _subStats.Values)
            {
                if (stat.mainStatInfluences != null)
                {
                    for (int i = 0; i < stat.mainStatInfluences.Count; i++)
                    {
                        MainStatInfluence influence = stat.mainStatInfluences[i];
                        influence.AppliedInfluence?.Remove();
                        influence.AppliedInfluence = null;
                        stat.mainStatInfluences[i] = influence;
                    }
                }

                Destroy(stat);
            }
        }
    }
}
