using GGMLib.CoreLibrary;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class HitImpactAnimFeedback : AbstractFeedback
    {
        [SerializeField] private Animator animator;
        [FormerlySerializedAs("hitParam")]
        [SerializeField] private AnimParamSO addtiveHitParam;

        [Header("피격 레이어 설정")]
        [SerializeField] private string layerName = "Additive Layer";
        [SerializeField, Range(0f, 1f)] private float weight = 0.5f;
        [SerializeField, Min(0f)] private float crossFadeDuration = 0.05f;

        private int _layerIndex;

        private  void Awake()
        {
            _layerIndex = animator.GetLayerIndex(layerName);
            
            Debug.Assert(_layerIndex > 0, $"피격 반응은 별도의 Additive 레이어가 필요합니다. {gameObject.name}");

            StopFeedback();
        }

        public override void CreateFeedback()
        {
            animator.SetLayerWeight(_layerIndex, weight);

            // 기본 동작은 유지하고 피격 레이어만 처음부터 재생한다.
            animator.CrossFadeInFixedTime(addtiveHitParam.ParamHash, crossFadeDuration,
                _layerIndex, 0f);
        }

        public override void StopFeedback()
        {
            animator.SetLayerWeight(_layerIndex, 0f);
        }
    }
}
