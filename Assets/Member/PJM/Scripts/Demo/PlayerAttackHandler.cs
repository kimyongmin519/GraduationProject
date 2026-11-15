using LitMotion;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using Member.PJM.Scripts.Feedback;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Member.PJM.Scripts.Demo
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WeaponSweepHitDetector))]
    public sealed class PlayerAttackHandler : MonoBehaviour
    {
        [SerializeField] private WeaponSweepHitDetector hitDetector;
        [SerializeField] private ActorSubStatSO targetStatDefinition;
        [SerializeField, Min(0f)] private float damageAmount = 10f;
        [SerializeField] private Volume cameraEffectPp;

        private MotionHandle _chromaticMotion;
        private MotionHandle _timeScaleMotion;

        private void Awake()
        {
            if (hitDetector == null)
                hitDetector = GetComponent<WeaponSweepHitDetector>();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable()
        {
            Unsubscribe();
            _chromaticMotion.TryCancel();
            _timeScaleMotion.TryCancel();
            if (Time.timeScale < 1f)
                Time.timeScale = 1f;
        }

        public void Configure(WeaponSweepHitDetector detector,
            ActorSubStatSO statDefinition, Volume postProcessVolume)
        {
            Unsubscribe();
            hitDetector = detector;
            targetStatDefinition = statDefinition;
            cameraEffectPp = postProcessVolume;
            if (isActiveAndEnabled)
                Subscribe();
        }

        private void HandleHit(Collider target, RaycastHit hit)
        {
            ActorStatModule statModule = target.GetComponentInParent<ActorStatModule>();
            if (statModule == null)
                statModule = target.GetComponentInChildren<ActorStatModule>();

            ActorSubStatSO targetStat = null;
            bool appliedDamage = statModule != null && targetStatDefinition != null &&
                statModule.TryGetSubStat(targetStatDefinition, out targetStat);
            if (appliedDamage)
                targetStat.ChangeCurrentValue(-damageAmount);

            target.GetComponentInParent<HitEmissionFeedback>()?.PlayHit(hit);
            target.GetComponentInParent<CinemachineCollisionImpulseSource>()?.GenerateImpulse();
            target.GetComponentInParent<DismemberTest>()?.DoDismember();

            if (appliedDamage)
                PlayCameraEffect();
        }

        private void PlayCameraEffect()
        {
            _chromaticMotion.TryCancel();
            _timeScaleMotion.TryCancel();

            if (cameraEffectPp != null && cameraEffectPp.profile != null &&
                cameraEffectPp.profile.TryGet(out ChromaticAberration chromaticAberration))
            {
                _chromaticMotion = LMotion.Create(1f, chromaticAberration.intensity.value, 0.2f)
                    .WithEase(Ease.OutQuad)
                    .Bind(value => chromaticAberration.intensity.value = value);
            }

            Time.timeScale = 0.1f;
            _timeScaleMotion = LMotion.Create(0.1f, 1f, 0.2f)
                .WithEase(Ease.OutQuad)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .Bind(value => Time.timeScale = value);
        }

        private void Subscribe()
        {
            if (hitDetector == null)
                return;
            hitDetector.HitDetected -= HandleHit;
            hitDetector.HitDetected += HandleHit;
        }

        private void Unsubscribe()
        {
            if (hitDetector != null)
                hitDetector.HitDetected -= HandleHit;
        }
    }
}
