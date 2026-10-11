using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss
{
    // Bind this float parameter as the speed multiplier of attack states in the Animator.
    public class EnemyAttackSpeedModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private StatSO attackSpeedStat;
        [SerializeField] private AnimParamSO attackSpeedParam;
        private StatSO _stat;
        private Animator _animator;
        private ModuleOwner _owner;
        private bool _subscribed;

        public void Initialize(ModuleOwner owner) => _owner = owner;

        public void AfterInit()
        {
            IStatModule stats = _owner.GetModule<IStatModule>();
            _animator = _owner.GetModule<IRenderer>()?.Animator;
            if (attackSpeedStat == null || attackSpeedParam == null || stats == null
                || !stats.TryGetStat(attackSpeedStat.AssetIndex, out _stat) || _animator == null)
            {
                Debug.LogError("EnemyAttackSpeedModule requires an attack speed stat, parameter and renderer.", this);
                return;
            }
            bool found = false;
            foreach (AnimatorControllerParameter parameter in _animator.parameters)
                if (parameter.nameHash == attackSpeedParam.ParamHash && parameter.type == AnimatorControllerParameterType.Float)
                    found = true;
            if (!found)
            {
                Debug.LogError("Attack speed parameter must be a Float in the Animator controller.", this);
                _stat = null;
                return;
            }
            if (isActiveAndEnabled) Subscribe();
        }

        private void Subscribe()
        {
            if (_stat == null || _subscribed) return;
            _stat.OnValueChanged += HandleChange;
            _subscribed = true;
            HandleChange(_stat, _stat.Value, _stat.Value);
        }

        private void HandleChange(StatSO stat, float current, float previous)
        {
            if (_animator != null) _animator.SetFloat(attackSpeedParam.ParamHash, Mathf.Max(0.01f, current));
        }
        private void OnEnable() => Subscribe();
        private void OnDisable()
        {
            if (_stat != null && _subscribed) _stat.OnValueChanged -= HandleChange;
            _subscribed = false;
        }
    }
}
