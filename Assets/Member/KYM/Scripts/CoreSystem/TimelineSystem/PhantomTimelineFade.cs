using UnityEngine;
using UnityEngine.Playables;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayableDirector))]
    public class PhantomTimelineFade : MonoBehaviour
    {
        [Header("반복마다 적용할 페이드 시간")]
        [SerializeField, Min(0f)] private float fadeInDuration = 0.3f;
        [SerializeField, Min(0f)] private float fadeOutDuration = 0.3f;

        private static readonly int CycleOpacityHash = Shader.PropertyToID("_CycleOpacity");
        private PlayableDirector _director;
        private Renderer[] _renderers;
        private MaterialPropertyBlock _propertyBlock;
        private float _opacity = -1f;

        private void OnEnable()
        {
            _director = GetComponent<PlayableDirector>();
            _renderers = GetComponentsInChildren<Renderer>(true);
            _propertyBlock = new MaterialPropertyBlock();
            _opacity = -1f;
            UpdateOpacity();
        }

        private void LateUpdate() => UpdateOpacity();

        private void UpdateOpacity()
        {
            if (!Application.isPlaying && !_director.playableGraph.IsValid())
            {
                if (!Mathf.Approximately(_opacity, 1f)) SetOpacity(1f);
                return;
            }

            if (_director.playableAsset == null) return;

            double duration = _director.duration;
            if (duration <= 0d || double.IsInfinity(duration) || double.IsNaN(duration)) return;

            float time = Mathf.Clamp((float)_director.time, 0f, (float)duration);
            float fadeIn = fadeInDuration > 0f ? Mathf.Clamp01(time / fadeInDuration) : 1f;
            float fadeOut = fadeOutDuration > 0f
                ? Mathf.Clamp01(((float)duration - time) / fadeOutDuration) : 1f;
            float opacity = Mathf.SmoothStep(0f, 1f, Mathf.Min(fadeIn, fadeOut));
            if (Mathf.Approximately(_opacity, opacity)) return;

            SetOpacity(opacity);
        }

        private void SetOpacity(float opacity)
        {
            _opacity = opacity;
            foreach (Renderer target in _renderers)
            {
                if (target == null) continue;
                target.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetFloat(CycleOpacityHash, opacity);
                target.SetPropertyBlock(_propertyBlock);
            }
        }

        private void OnDisable()
        {
            if (_propertyBlock != null) SetOpacity(1f);
        }
    }
}
