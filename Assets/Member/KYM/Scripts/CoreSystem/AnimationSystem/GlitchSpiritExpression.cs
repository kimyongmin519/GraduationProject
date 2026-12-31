using DG.Tweening;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.AnimationSystem
{
    [DisallowMultipleComponent]
    public sealed class GlitchSpiritExpression : MonoBehaviour
    {
        [Header("표정")]
        [SerializeField] private Transform normalFace;
        [SerializeField] private Transform niceFace;

        [Header("전환 연출")]
        [SerializeField, Min(0.05f)] private float duration = 0.54f;
        [SerializeField, Range(0f, 0.4f)] private float bodySquash = 0.24f;
        [SerializeField] private bool useUnscaledTime = true;

        // 두 얼굴의 원점은 발밑에 있어 눈높이를 중심으로 눌러 준다.
        private const float EyeHeight = 0.3125f;
        private Vector3 _baseScale;
        private Vector3 _normalPosition;
        private Vector3 _nicePosition;
        private Transform _visibleFace;
        private Transform _requestedFace;
        private Sequence _transition;

        private void Awake()
        {
            _normalPosition = normalFace.localPosition;
            _nicePosition = niceFace.localPosition;
            _visibleFace = niceFace.gameObject.activeSelf ? niceFace : normalFace;
        }

        [ContextMenu("기본 표정으로 전환")]
        public void ShowNormalFace() => RequestFace(normalFace);

        [ContextMenu("웃는 표정으로 전환")]
        public void ShowNiceFace() => RequestFace(niceFace);

        private void RequestFace(Transform face)
        {
            if (!Application.isPlaying)
                return;

            _requestedFace = face;
            if (_transition != null || _visibleFace == face)
                return;

            _baseScale = transform.localScale;
            _transition = DOTween.Sequence().SetUpdate(UpdateType.Late, useUnscaledTime);
            // 꾹 눌린 상태를 잠깐 유지한 뒤 빠르게 펴고 반동을 점차 줄인다.
            _transition.Append(Bounce(0f, 1f, 0.18f, Ease.InQuad));
            _transition.AppendInterval(duration * 0.04f);
            _transition.AppendCallback(SwapFace);
            _transition.AppendInterval(duration * 0.04f);
            _transition.Append(Bounce(1f, -0.85f, 0.15f, Ease.OutQuad));
            _transition.Append(Bounce(-0.85f, 0.42f, 0.19f));
            _transition.Append(Bounce(0.42f, -0.2f, 0.16f));
            _transition.Append(Bounce(-0.2f, 0.08f, 0.13f));
            _transition.Append(Bounce(0.08f, 0f, 0.11f));
            _transition.OnComplete(FinishTransition);
        }

        private Tween Bounce(float from, float to, float fraction, Ease ease = Ease.InOutSine)
        {
            return DOVirtual.Float(from, to, duration * fraction, ApplyPose).SetEase(ease);
        }

        private void ApplyPose(float amount)
        {
            float squash = amount * bodySquash;
            float width = 1f / Mathf.Sqrt(1f - squash);
            transform.localScale = Vector3.Scale(_baseScale, new Vector3(width, 1f - squash, width));

            // 첫 찡긋 이후에는 눈이 다시 감기지 않도록 작은 반동을 줄인다.
            float height = 1f - (amount > 0f ? 0.94f * amount * amount : 0.3f * amount);
            Vector3 origin = _visibleFace == normalFace ? _normalPosition : _nicePosition;
            _visibleFace.localScale = new Vector3(1f, height, 1f);
            _visibleFace.localPosition = origin + Vector3.up * ((EyeHeight - origin.y) * (1f - height));
        }

        private void SwapFace()
        {
            if (_visibleFace == _requestedFace)
                return;

            _visibleFace.gameObject.SetActive(false);
            ApplyPose(0f);
            _visibleFace = _requestedFace;
            ApplyPose(1f);
            _visibleFace.gameObject.SetActive(true);
        }

        private void FinishTransition()
        {
            _transition = null;
            // 눈을 뜨는 도중 들어온 마지막 요청만 이어서 처리한다.
            RequestFace(_requestedFace);
        }

        private void OnDisable()
        {
            if (_transition == null)
                return;

            _transition.Kill();
            _transition = null;
            ApplyPose(0f);
        }
    }
}
