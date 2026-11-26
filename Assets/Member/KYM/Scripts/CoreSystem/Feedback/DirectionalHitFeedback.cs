using GGMLib.CoreLibrary;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class DirectionalHitFeedback : AbstractFeedback, IModule, IAfterInitModule
    {
        [Header("피격 애니메이션")]
        [SerializeField] private AnimParamSO addtiveHitParam;
        [SerializeField] private AnimParamSO hitXParam;
        [SerializeField] private AnimParamSO hitYParam;

        [Header("피격 레이어 설정")]
        [SerializeField] private string layerName = "Additive Layer";
        [SerializeField, Range(0f, 1f)] private float weight = 0.5f;
        [SerializeField, Min(0f)] private float crossFadeDuration = 0.05f;

        private ModuleOwner _owner;
        private ActionDataModule _actionData;
        private IRenderer _renderer;
        private Animator _animator;
        private int _layerIndex = -1;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _actionData = owner.GetModule<ActionDataModule>();
            _renderer = owner.GetModule<IRenderer>();
        }

        public void AfterInit()
        {
            _animator = _renderer.Animator;
            _layerIndex = _animator.GetLayerIndex(layerName);
            Debug.Assert(_layerIndex > 0, "방향별 피격은 별도의 Additive 레이어가 필요합니다.", this);
            StopFeedback();
        }

        public override void CreateFeedback()
        {
            if (_layerIndex <= 0) return;

            Vector3 direction = _actionData.Attacker != null
                ? _actionData.Attacker.transform.position - _owner.transform.position
                : _actionData.HitPoint - _owner.transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                direction = _owner.transform.forward;

            Vector3 localDirection = _owner.transform.InverseTransformDirection(direction.normalized);
            _animator.SetFloat(hitXParam.ParamHash, localDirection.x);
            _animator.SetFloat(hitYParam.ParamHash, localDirection.z);
            _animator.SetLayerWeight(_layerIndex, weight);
            _animator.CrossFadeInFixedTime(addtiveHitParam.ParamHash,
                crossFadeDuration, _layerIndex, 0f);
        }

        public override void StopFeedback()
        {
            if (_animator != null && _layerIndex > 0)
                _animator.SetLayerWeight(_layerIndex, 0f);
        }

        private void OnDisable() => StopFeedback();
    }
}
