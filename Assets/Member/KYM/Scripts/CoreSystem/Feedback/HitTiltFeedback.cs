using UnityEngine;

using DG.Tweening;
using GGMLib.CoreLibrary;
using Member.KYM.Scripts.Agents;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class HitTiltFeedback : AbstractFeedback
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float tiltAngle = 10f;
        [SerializeField, Min(0f)] private float tiltDuration = 0.05f;
        [SerializeField, Min(0f)] private float recoveryDuration = 0.15f;

        private Quaternion _originalRotation;
        private Agent _agent;
        private Sequence _tiltSequence;

        private void Awake()
        {
            _agent = target.GetComponentInParent<Agent>();
            _originalRotation = target.localRotation;
        }

        public override void CreateFeedback()
        {
            StopFeedback();
            Vector3 tiltDir = -_agent.ActionData.HitNormal;
            tiltDir.y = 0f;
            if (tiltDir.sqrMagnitude < 0.0001f) return;
            tiltDir.Normalize();

            Vector3 rotationAxis = Vector3.Cross(Vector3.up, tiltDir);
            Vector3 localAxis = target.parent.InverseTransformDirection(rotationAxis);
            Quaternion tiltRotation = Quaternion.AngleAxis(tiltAngle, localAxis) * _originalRotation;

            // 비주얼의 로컬 회전만 변경하며 연속 피격 시 각도를 누적하지 않기위함.
            _tiltSequence = DOTween.Sequence();
            _tiltSequence.Append(target.DOLocalRotateQuaternion(tiltRotation, tiltDuration).SetEase(Ease.OutQuad));
            _tiltSequence.Append(target.DOLocalRotateQuaternion(_originalRotation, recoveryDuration).SetEase(Ease.OutSine));
            _tiltSequence.SetUpdate(UpdateType.Late);
            _tiltSequence.OnComplete(() => _tiltSequence = null);
        }

        public override void StopFeedback()
        {
            _tiltSequence?.Kill();
            _tiltSequence = null;
            target.localRotation = _originalRotation;
        }

        private void OnDisable() => StopFeedback();
    }
}
