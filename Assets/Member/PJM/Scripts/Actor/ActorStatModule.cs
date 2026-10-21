using System.Collections.Generic;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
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
                stat.ResetRuntimeState();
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

            foreach (MainStatInfluence influence in subStat.influences)
            {
                subStat.RemoveModifier(influence.mainStat);
                subStat.AddModifier(influence.mainStat, CalculateInfluenceValue(influence));
            }
        }

        private static float CalculateInfluenceValue(MainStatInfluence influence)
        {
            if (influence.mainStat == null || influence.softCaps == null || influence.softCaps.Count == 0)
                return 0f;

            int growthValue = Mathf.Max(0, influence.mainStat.Value - 1);
            int previousStep = 0;
            float result = 0f;

            foreach (SoftCap softCap in influence.softCaps)
            {
                int tierSize = Mathf.Max(softCap.step - previousStep, 0);
                int tierValue = Mathf.Clamp(growthValue - previousStep, 0, tierSize);
                result += tierValue * softCap.ratio;
                previousStep = Mathf.Max(previousStep, softCap.step);
            }

            if (growthValue > previousStep)
                result += (growthValue - previousStep) * influence.softCaps[^1].ratio;

            return result;
        }

        private void OnDestroy()
        {
            foreach (ActorMainStatSO stat in _mainStats.Values)
            {
                stat.OnValueChanged -= HandleMainStatValueChanged;
                Destroy(stat);
            }

            foreach (ActorSubStatSO stat in _subStats.Values)
                Destroy(stat);
        }
    }
}
