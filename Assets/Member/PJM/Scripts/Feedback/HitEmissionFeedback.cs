using System;
using UnityEngine;

namespace Member.PJM.Scripts.Feedback
{
    /// <summary>
    /// HitEmission Shader Graph에 피격 위치를 전달해 메시 표면의 작은 영역만 emission으로 강조합니다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HitEmissionFeedback : MonoBehaviour
    {
        // Shader Graph가 표시 이름에서 자동 생성하는 Reference 이름과 일치해야 합니다.
        private static readonly int HitPositionId = Shader.PropertyToID("_Hit_Position");
        private static readonly int HitNormalId = Shader.PropertyToID("_Hit_Normal");
        private static readonly int HitRadiusId = Shader.PropertyToID("_Hit_Radius");
        private static readonly int HitColorId = Shader.PropertyToID("_Hit_Emission_Color");
        private static readonly int HitStrengthId = Shader.PropertyToID("_Hit_Emission_Strength");

        [Header("Targets")]
        [Tooltip("비워 두면 이 오브젝트와 모든 자식 Renderer를 사용합니다.")]
        [SerializeField] private Renderer[] targetRenderers;

        [Header("Hit Emission")]
        [SerializeField, Min(0.001f)] private float radius = 0.35f;
        [SerializeField, Min(0.01f)] private float duration = 0.15f;
        [ColorUsage(true, true)]
        [SerializeField] private Color emissionColor = Color.red * 3f;

        private Renderer[] _compatibleRenderers = Array.Empty<Renderer>();
        private MaterialPropertyBlock _propertyBlock;
        private Vector3 _hitPosition;
        private Vector3 _hitNormal;
        private float _remainingDuration;

        private void Awake()
        {
            CacheCompatibleRenderers();
        }

        private void OnEnable()
        {
            CacheCompatibleRenderers();
            Apply(0f);
        }

        private void OnDisable()
        {
            Apply(0f);
        }

        private void OnValidate()
        {
            radius = Mathf.Max(0.001f, radius);
            duration = Mathf.Max(0.01f, duration);
        }

        private void Update()
        {
            if (_remainingDuration <= 0f)
                return;

            _remainingDuration = Mathf.Max(0f, _remainingDuration - Time.unscaledDeltaTime);
            Apply(_remainingDuration / duration);
        }

        public void PlayHit(RaycastHit hit)
        {
            PlayHit(hit.point, hit.normal);
        }

        public void PlayHit(Vector3 worldPosition, Vector3 worldNormal)
        {
            if (_compatibleRenderers.Length == 0)
                CacheCompatibleRenderers();
            if (_compatibleRenderers.Length == 0)
                return;

            _hitPosition = worldPosition;
            _hitNormal = worldNormal.sqrMagnitude > 0.000001f ? worldNormal.normalized : Vector3.up;
            _remainingDuration = duration;
            Apply(1f);
        }

        [ContextMenu("Refresh Compatible Renderers")]
        public void CacheCompatibleRenderers()
        {
            Renderer[] candidates = targetRenderers is { Length: > 0 }
                ? targetRenderers
                : GetComponentsInChildren<Renderer>(true);

            var compatible = new System.Collections.Generic.List<Renderer>(candidates.Length);
            foreach (Renderer renderer in candidates)
            {
                if (renderer == null || !UsesHitEmissionShader(renderer))
                    continue;
                compatible.Add(renderer);
            }
            _compatibleRenderers = compatible.ToArray();
        }

        private static bool UsesHitEmissionShader(Renderer renderer)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null && material.HasProperty(HitStrengthId))
                    return true;
            }
            return false;
        }

        private void Apply(float strength)
        {
            if (_compatibleRenderers == null || _compatibleRenderers.Length == 0)
                return;

            _propertyBlock ??= new MaterialPropertyBlock();
            foreach (Renderer renderer in _compatibleRenderers)
            {
                if (renderer == null)
                    continue;

                Material[] materials = renderer.sharedMaterials;
                for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
                {
                    Material material = materials[materialIndex];
                    if (material == null || !material.HasProperty(HitStrengthId))
                        continue;

                    renderer.GetPropertyBlock(_propertyBlock, materialIndex);
                    _propertyBlock.SetVector(HitPositionId, _hitPosition);
                    _propertyBlock.SetVector(HitNormalId, _hitNormal);
                    _propertyBlock.SetFloat(HitRadiusId, radius);
                    _propertyBlock.SetColor(HitColorId, emissionColor);
                    _propertyBlock.SetFloat(HitStrengthId, strength);
                    renderer.SetPropertyBlock(_propertyBlock, materialIndex);
                    _propertyBlock.Clear();
                }
            }
        }
    }
}
