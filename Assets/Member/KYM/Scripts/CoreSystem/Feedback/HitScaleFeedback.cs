using DG.Tweening;
using GGMLib.CoreLibrary;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class HitScaleFeedback : AbstractFeedback
    {
        [Header("비주얼 높이 변화")]
        [SerializeField] private Transform target;
        [SerializeField] private float scaleMultiplier = 1.1f;
        [SerializeField] private float scaleDuration = 0.05f;
        [SerializeField] private float recoveryDuration = 0.15f;

        private Vector3 _originalScale;
        private Sequence _scaleSequence;

        private void Awake()
        {
            _originalScale = target.localScale;
        }

        public override void CreateFeedback()
        {
            StopFeedback();

            // 연속 피격 시에도 원래 높이를 기준으로 확대하기 위함.
            _scaleSequence = DOTween.Sequence();
            _scaleSequence.Append(target.DOScaleY(_originalScale.y * scaleMultiplier, scaleDuration).SetEase(Ease.OutQuad));
            _scaleSequence.Append(target.DOScaleY(_originalScale.y, recoveryDuration).SetEase(Ease.OutSine));
            _scaleSequence.SetUpdate(UpdateType.Late);
            _scaleSequence.OnComplete(() => _scaleSequence = null);
        }

        public override void StopFeedback()
        {
            _scaleSequence?.Kill();
            _scaleSequence = null;
            target.localScale = _originalScale;
        }

        private void OnDisable() => StopFeedback();
    }
}
