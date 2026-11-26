using LitMotion;
using LitMotion.Extensions;
using Member.KYM.Scripts.CombatSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KYM.Scripts.UI
{
    public class BossHealthBarUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text damageText;
        [SerializeField] private Image fill;
        [SerializeField] private Image lag;
        [SerializeField, Min(0.01f)] private float lagDuration = 0.35f;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.3f;
        [SerializeField, Min(0.01f)] private float damageDisplayDuration = 1.5f;

        private HealthModule _health;
        private MotionHandle _lagMotion;
        private MotionHandle _fadeMotion;
        private MotionHandle _damageHideMotion;
        private float _previousHealth;
        private float _previousMaxHealth;
        private float _accumulatedDamage;
        private float _lastDamageTime = float.NegativeInfinity;

        private void Awake() => Unbind();

        public void Bind(HealthModule health, string bossName)
        {
            Unbind();
            _health = health;
            nameText.text = bossName;
            _previousHealth = health.CurrentHealth;
            _previousMaxHealth = health.MaxHealth;
            fill.fillAmount = lag.fillAmount = GetRatio(health.CurrentHealth, health.MaxHealth);
            _health.OnHealthChanged += HandleHealthChanged;
            canvasGroup.alpha = 1f;
        }

        public void Hide(HealthModule health)
        {
            if (_health == health) Unbind();
        }

        public void PlayDefeat(HealthModule health)
        {
            if (_health != health) return;
            _health.OnHealthChanged -= HandleHealthChanged;
            fill.fillAmount = 0f;
            _lagMotion.TryCancel();
            _lagMotion = LMotion.Create(lag.fillAmount, 0f, lagDuration)
                .WithEase(Ease.OutCubic)
                .WithOnComplete(FadeOut)
                .BindToFillAmount(lag);
        }

        private void HandleHealthChanged(float current, float max)
        {
            float damage = _previousHealth - current;
            if (damage > 0f && Mathf.Approximately(max, _previousMaxHealth))
                ShowDamage(damage);
            _previousHealth = current;
            _previousMaxHealth = max;

            float ratio = GetRatio(current, max);
            fill.fillAmount = ratio;
            _lagMotion.TryCancel();
            _lagMotion = LMotion.Create(lag.fillAmount, ratio, lagDuration)
                .WithEase(Ease.OutCubic)
                .BindToFillAmount(lag);
        }

        private void ShowDamage(float damage)
        {
            if (damageText == null) return;

            _damageHideMotion.TryCancel();
            if (Time.unscaledTime - _lastDamageTime >= damageDisplayDuration)
                _accumulatedDamage = 0f;

            _accumulatedDamage += damage;
            _lastDamageTime = Time.unscaledTime;
            damageText.text = _accumulatedDamage.ToString("0");
            _damageHideMotion = LMotion.Create(0f, 1f, damageDisplayDuration)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(() =>
                {
                    _damageHideMotion = default;
                    ClearDamage();
                })
                .RunWithoutBinding();
        }

        private void ClearDamage()
        {
            _damageHideMotion.TryCancel();
            _accumulatedDamage = 0f;
            _lastDamageTime = float.NegativeInfinity;
            if (damageText != null) damageText.text = string.Empty;
        }

        private void FadeOut()
        {
            _fadeMotion = LMotion.Create(canvasGroup.alpha, 0f, fadeDuration)
                .WithOnComplete(() =>
                {
                    _health = null;
                    ClearDamage();
                })
                .Bind(canvasGroup, (alpha, group) => group.alpha = alpha);
        }

        private void Unbind()
        {
            if (_health != null) _health.OnHealthChanged -= HandleHealthChanged;
            _health = null;
            _lagMotion.TryCancel();
            _fadeMotion.TryCancel();
            ClearDamage();
            canvasGroup.alpha = 0f;
        }

        private static float GetRatio(float current, float max) =>
            max > 0f ? Mathf.Clamp01(current / max) : 0f;

        private void OnDisable() => Unbind();
    }
}
