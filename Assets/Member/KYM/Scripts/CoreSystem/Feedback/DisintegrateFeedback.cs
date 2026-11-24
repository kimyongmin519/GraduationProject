using System.Collections;
using DG.Tweening;
using GGMLib.CoreLibrary;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class DisintegrateFeedback : AbstractFeedback
    {
        [field: SerializeField] public GameEventChannelSO CreateChannel { get; set; }
        [SerializeField] private SkinnedMeshRenderer targetRenderer;
        [SerializeField] private Transform visualTrm;
        [SerializeField, Min(0f)] private float startDelay = 1.5f;
        [SerializeField, Min(0f)] private float dissolveTime = 1.2f;
        [SerializeField] private Transform footBone;
        [SerializeField] private Transform headBone;
        [SerializeField] private PoolItemSO vfxItem;

        public UnityEvent OnDisintegrateEnd;

        private static readonly int DissolveHeight = Shader.PropertyToID("_DissolveHeight");
        private static readonly int DissolveUpDir = Shader.PropertyToID("_DissolveUpDir");
        private static readonly int DissolveBase = Shader.PropertyToID("_DissolveBase");
        private static readonly int ModelHeight = Shader.PropertyToID("_ModelHeight");
        private static readonly int IsDissolve = Shader.PropertyToID("_IsDissolve");

        private MaterialPropertyBlock _mpb;
        private Tween _dissolveTween;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
        }

        public override void CreateFeedback()
        {
            StopFeedback();
            StartCoroutine(EffectCoroutine());
        }

        public override void StopFeedback()
        {
            StopAllCoroutines();
            _dissolveTween?.Kill();
            _dissolveTween = null;
            targetRenderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(IsDissolve, 0f);
            _mpb.SetFloat(DissolveHeight, -1f);
            targetRenderer.SetPropertyBlock(_mpb);
        }

        private void OnDisable()
        {
            StopFeedback();
        }

        private IEnumerator EffectCoroutine()
        {
            yield return new WaitForSeconds(startDelay);

            Vector3 feet = footBone != null ? footBone.position : targetRenderer.bounds.min;
            Vector3 head = headBone != null ? headBone.position
                : feet + Vector3.up * targetRenderer.bounds.size.y;
            Vector3 axis = head - feet;
            Vector3 up = axis.sqrMagnitude > 0f ? axis.normalized : visualTrm.up;

            targetRenderer.GetPropertyBlock(_mpb);
            _mpb.SetVector(DissolveUpDir, up);
            _mpb.SetFloat(DissolveBase, Vector3.Dot(feet, up));
            // 가장 위쪽까지 소멸선이 지나가도록 여유 높이를 더한다.
            _mpb.SetFloat(ModelHeight, Vector3.Dot(axis, up) + 1f);
            _mpb.SetFloat(DissolveHeight, -1f);
            _mpb.SetFloat(IsDissolve, 1f);
            targetRenderer.SetPropertyBlock(_mpb);

            if (vfxItem != null)
            {
                CreateChannel.RaiseEvent(CreateEvents.ShowDisintegrate.InitData(
                    vfxItem, transform.position, transform.rotation, targetRenderer, visualTrm));
            }

            _dissolveTween = DOTween.To(() => -1f, value =>
            {
                // Blink 등 다른 피드백이 설정한 값은 보존한다.
                targetRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(DissolveHeight, value);
                targetRenderer.SetPropertyBlock(_mpb);
            }, 1f, dissolveTime).SetEase(Ease.OutCubic)
            .OnComplete(OnDisintegrateEnd.Invoke);
        }
    }
}
