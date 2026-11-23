using UnityEngine;

using System;
using System.Collections.Generic;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem
{
    public class OcclusionFadeTarget : MonoBehaviour
    {
        [Header("아무것도 넣지않으면 Awake에서 자기 포함 하위 자식을 모두 감지해서 넣는다.")]
        [SerializeField] private Renderer[] targetRenderers = Array.Empty<Renderer>();
        [Tooltip("비워두면 가림 페이드 프로퍼티가 있는 모든 머티리얼을 처리합니다.")]
        [SerializeField] private Material[] fadeMaterials = Array.Empty<Material>();
        [SerializeField, Range(0f, 1f)] private float occludedOpacity = 0.15f;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.2f;

        private static readonly int FadeHash =
            Shader.PropertyToID("_OcclusionFade");

        private MaterialPropertyBlock _pb;
        private readonly List<(Renderer Renderer, int MaterialIndex)> _materialSlots = new();
        private float _currentFade = 1f;
        private float _targetFade = 1f;

        private void Awake()
        {
            if (targetRenderers.Length <= 0)
                targetRenderers = GetComponentsInChildren<Renderer>(true);
            
            _pb = new MaterialPropertyBlock();
            foreach (Renderer renderer in targetRenderers)
            {
                if (renderer == null) continue;
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    Material material = materials[i];
                    if (material == null || !material.HasProperty(FadeHash)) continue;
                    if (fadeMaterials.Length > 0 && Array.IndexOf(fadeMaterials, material) < 0) continue;
                    _materialSlots.Add((renderer, i));
                }
            }
            SetFade(1);
        }

        public void SetOccluded(bool occluded)
        {
            _targetFade = occluded ? occludedOpacity : 1f;
        }

        private void Update()
        {
            if (Mathf.Approximately(_currentFade, _targetFade)) return;

            _currentFade = Mathf.MoveTowards(
                _currentFade, _targetFade, Time.deltaTime / Mathf.Max(0.01f, fadeDuration));
            SetFade(_currentFade);
        }

        private void OnDisable()
        {
            _currentFade = _targetFade = 1f;
            if (_pb != null) SetFade(1f);
        }

        private void SetFade(float value)
        {
            value = Mathf.Clamp01(value);

            foreach (var slot in _materialSlots)
            {
                if (slot.Renderer == null) continue;
                slot.Renderer.GetPropertyBlock(_pb, slot.MaterialIndex);
                if (_pb.isEmpty) slot.Renderer.GetPropertyBlock(_pb);
                _pb.SetFloat(FadeHash, value);
                slot.Renderer.SetPropertyBlock(_pb, slot.MaterialIndex);
            }
        }
    }
}
