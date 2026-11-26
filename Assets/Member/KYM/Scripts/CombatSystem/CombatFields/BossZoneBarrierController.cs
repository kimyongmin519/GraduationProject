using System.Collections.Generic;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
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
        private readonly Dictionary<GameObject, (ITransparencyFade Fade, bool InitialActive)> _barriers = new();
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
                if (barrier == null || _barriers.ContainsKey(barrier)) continue;

                ITransparencyFade fade = barrier.GetComponent<ITransparencyFade>();
                if (fade == null) fade = barrier.AddComponent<CombatBarrier>();
                _barriers.Add(barrier, (fade, barrier.activeSelf));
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
                if (barrier != null) FadeBarrier(barrier, true);
            }

            foreach (GameObject barrier in deactivateOnEnter)
            {
                if (barrier != null) FadeBarrier(barrier, false);
            }
            
            OnStartCombat?.Invoke();
        }

        // 외부에서 호출
        public void EndCombat()
        {
            foreach (var pair in _barriers)
            {
                bool hideOnClear = System.Array.IndexOf(deactivateOnClear, pair.Key) >= 0;
                FadeBarrier(pair.Key, pair.Value.InitialActive && !hideOnClear);
            }
        }

        private void FadeBarrier(GameObject barrier, bool visible)
        {
            ITransparencyFade fade = _barriers[barrier].Fade;
            if (!barrier.activeSelf)
                fade.SetOpacityImmediate(0f);
            if (visible)
                barrier.SetActive(true);

            fade.FadeTo(visible ? 1f : 0f, fadeDuration, () =>
            {
                if (!visible) barrier.SetActive(false);
            });
        }
    }
}
