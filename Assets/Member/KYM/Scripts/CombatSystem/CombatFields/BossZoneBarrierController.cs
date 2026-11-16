using System.Collections.Generic;
using DG.Tweening;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BossZone))]
    [DisallowMultipleComponent]
    public class BossZoneBarrierController : MonoBehaviour
    {
        [Header("컴뱃존 진입 시 켤 배리어")]
        [SerializeField] private GameObject[] activateOnEnter;

        [Header("컴뱃존 진입 시 끌 배리어")]
        [SerializeField] private GameObject[] deactivateOnEnter;

        [Header("보스 클리어 시 끌 배리어")]
        [SerializeField] private GameObject[] deactivateOnClear = System.Array.Empty<GameObject>();

        [Header("투명도 페이드")]
        [SerializeField, Min(0f)] private float fadeDuration = 0.5f;

        public UnityEvent OnStartCombat;
        private static readonly int OpacityHash = Shader.PropertyToID("_Opacity");
        private readonly Dictionary<GameObject, BarrierState> _barriers = new();
        private BossZone _zone;
        private bool _hasEntered;

        private void Awake()
        {
            _zone = GetComponent<BossZone>();
            CacheBarriers(activateOnEnter);
            CacheBarriers(deactivateOnEnter);
            CacheBarriers(deactivateOnClear);
        }

        private void Start()
        {
            if (!_zone.IsCleared) return;

            foreach (GameObject barrier in deactivateOnClear)
            {
                if (barrier != null)
                    barrier.SetActive(false);
            }
        }

        private void CacheBarriers(GameObject[] barriers)
        {
            foreach (GameObject barrier in barriers)
            {
                if (barrier != null && !_barriers.ContainsKey(barrier))
                    _barriers.Add(barrier, new BarrierState(barrier));
            }
        }

        private void OnEnable()
        {
            _zone.OnPlayerEnter += HandlePlayerEnter;
            _zone.OnCombatCleared += EndCombat;
        }

        private void OnDisable()
        {
            _zone.OnPlayerEnter -= HandlePlayerEnter;
            _zone.OnCombatCleared -= EndCombat;
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            // 처음 입장할 때만 닫고, 전투 종료 후 재입장하면 닫지않음 (일단 임시)
            if (_hasEntered || _zone.IsCleared) return;
            _hasEntered = true;

            foreach (GameObject barrier in activateOnEnter)
            {
                if (barrier != null) _barriers[barrier].Fade(true, fadeDuration);
            }

            foreach (GameObject barrier in deactivateOnEnter)
            {
                if (barrier != null) _barriers[barrier].Fade(false, fadeDuration);
            }
            
            OnStartCombat?.Invoke();
        }

        // 외부에서 호출
        public void EndCombat()
        {
            foreach (var pair in _barriers)
            {
                bool hideOnClear = System.Array.IndexOf(deactivateOnClear, pair.Key) >= 0;
                pair.Value.Fade(pair.Value.InitialActive && !hideOnClear, fadeDuration);
            }
        }

        private void OnDestroy()
        {
            foreach (BarrierState barrier in _barriers.Values)
                barrier.KillTween();
        }

        private class BarrierState
        {
            private readonly GameObject _root;
            private readonly Renderer[] _renderers;
            private readonly MaterialPropertyBlock _propertyBlock = new();
            private Tween _fadeTween;
            private float _opacity;

            public bool InitialActive { get; }

            public BarrierState(GameObject root)
            {
                _root = root;
                _renderers = root.GetComponentsInChildren<Renderer>(true);
                InitialActive = root.activeSelf;
                _opacity = InitialActive ? 1f : 0f;
            }

            public void Fade(bool visible, float duration)
            {
                KillTween();

                // 비활성 배리어는 투명한 상태에서 켜야 첫 프레임에 번쩍이지 않는다.
                if (!_root.activeSelf)
                    SetOpacity(0f);

                if (visible)
                    _root.SetActive(true);

                _fadeTween = DOTween.To(() => _opacity, SetOpacity, visible ? 1f : 0f, duration)
                    .SetEase(Ease.InOutSine)
                    .OnComplete(() =>
                    {
                        _fadeTween = null;
                        if (!visible) _root.SetActive(false);
                    });
            }

            private void SetOpacity(float value)
            {
                _opacity = value;
                foreach (Renderer renderer in _renderers)
                {
                    renderer.GetPropertyBlock(_propertyBlock);
                    _propertyBlock.SetFloat(OpacityHash, value);
                    renderer.SetPropertyBlock(_propertyBlock);
                }
            }

            public void KillTween()
            {
                _fadeTween?.Kill();
                _fadeTween = null;
            }
        }
    }
}
