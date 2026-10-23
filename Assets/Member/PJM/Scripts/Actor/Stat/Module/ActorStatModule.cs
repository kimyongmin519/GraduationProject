using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.Module
{
    /// <summary>
    /// 액터별 런타임 스탯 복제본을 관리하는 공용 모듈입니다.
    /// 플레이어와 모든 적의 ModuleOwner 하위에 동일하게 사용할 수 있습니다.
    /// </summary>
    public class ActorStatModule : MonoBehaviour, IModule, IActorStatModule
    {
        [SerializeField] private List<ActorMainStatSO> mainStatDefinitions = new();
        [SerializeField] private List<ActorSubStatSO> subStatDefinitions = new();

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
            foreach (ActorSubStatSO stat in _subStats.Values)
            {
                if (stat.DefaultValueTarget == StatInfluenceValueTarget.MaxValue)
                    stat.InitializeValue(stat.MaxValue, StatInfluenceValueTarget.CurrentValue);
            }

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
            foreach (ActorMainStatSO definition in mainStatDefinitions)
            {
                if (definition == null || !_mainStats.TryAdd(definition, Instantiate(definition)))
                    Debug.LogError($"{name}: 메인 스탯 정의가 비어 있거나 중복되었습니다.", this);
            }

            foreach (ActorMainStatSO stat in _mainStats.Values)
            {
                stat.ResetRuntimeState();
            }
        }

        private void CreateSubStats()
        {
            foreach (ActorSubStatSO definition in subStatDefinitions)
            {
                if (definition == null || !_subStats.TryAdd(definition, Instantiate(definition)))
                    Debug.LogError($"{name}: 서브 스탯 정의가 비어 있거나 중복되었습니다.", this);
            }

            foreach (ActorSubStatSO stat in _subStats.Values)
                stat.ResetRuntimeState();
        }

        private void RebindSubStatInfluences()
        {
            foreach (ActorSubStatSO subStat in _subStats.Values)
            {
                if (subStat.influences == null)
                    continue;

                for (int i = 0; i < subStat.influences.Count; i++)
                {
                    MainStatInfluence influence = subStat.influences[i];
                    if (_mainStats.TryGetValue(influence.mainStat, out ActorMainStatSO mainStat))
                    {
                        influence.mainStat = mainStat;
                        subStat.influences[i] = influence;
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
            if (subStat.influences == null)
                return;

            for (int i = 0; i < subStat.influences.Count; i++)
            {
                MainStatInfluence influence = subStat.influences[i];
                if (influence.mainStat == null || influence.mainStat.Value <= 1)
                {
                    influence.runtimeInfluence?.Remove();
                    influence.runtimeInfluence = null;
                    subStat.influences[i] = influence;

                    continue;
                }

                if (influence.runtimeInfluence != null &&
                    influence.runtimeInfluence.ValueTarget != subStat.DefaultValueTarget)
                {
                    influence.runtimeInfluence.Remove();
                    influence.runtimeInfluence = null;
                }

                float amount = CalculateInfluenceValue(influence);
                if (influence.runtimeInfluence != null)
                    influence.runtimeInfluence.SetAmount(amount);
                else
                    influence.runtimeInfluence = subStat.AddInfluence(StatInfluenceType.Modifier, amount);

                subStat.influences[i] = influence;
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
                if (stat.influences != null)
                {
                    for (int i = 0; i < stat.influences.Count; i++)
                    {
                        MainStatInfluence influence = stat.influences[i];
                        influence.runtimeInfluence?.Remove();
                        influence.runtimeInfluence = null;
                        stat.influences[i] = influence;
                    }
                }

                Destroy(stat);
            }
        }
    }
}
