using System.Collections;
using GGMLib.CoreLibrary;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.Feedback
{
    public class BlinkFeedback : AbstractFeedback
    {
        [SerializeField] private SkinnedMeshRenderer targetRenderer;
        [SerializeField] private float blinkDuration;
        [SerializeField] private float blinkIntensity;

        private MaterialPropertyBlock _mpb;
        private WaitForSeconds _waitDuration;
        private readonly int _blinkValueHash = Shader.PropertyToID("_BlinkValue");

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            _waitDuration = new WaitForSeconds(blinkDuration);
        }

        public override void CreateFeedback()
        {
            StopFeedback();
            StartCoroutine(BlinkCoroutine());
        }

        public override void StopFeedback()
        {
            StopAllCoroutines();
            SetBlinkIntensity(0);
        }

        private void OnDisable()
        {
            StopFeedback();
        }

        private IEnumerator BlinkCoroutine()
        {
            SetBlinkIntensity(blinkIntensity);
            yield return _waitDuration;
            SetBlinkIntensity(0);
        }
        
        private void SetBlinkIntensity(float value)
        {
            targetRenderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(_blinkValueHash, value);
            targetRenderer.SetPropertyBlock(_mpb);
        }
    }
}
