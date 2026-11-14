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
    public static class SparkDefaultHitReaction
    {
        public static void Apply(Collider other, RaycastHit hit,
            ActorSubStatSO targetStatDefinition, Volume cameraEffectPp)
        {
            bool appliedDamage = false;
            ActorStatModule statModule = other.GetComponentInChildren<ActorStatModule>();
            if (statModule != null && targetStatDefinition != null &&
                statModule.TryGetSubStat(targetStatDefinition, out ActorSubStatSO targetStat))
            {
                targetStat.ChangeCurrentValue(-10f);
                appliedDamage = true;

                if (other.TryGetComponent(out CinemachineCollisionImpulseSource impulseSource))
                    impulseSource.GenerateImpulse();

                if (other.TryGetComponent(out DismemberTest dismember))
                    dismember.DoDismember();
            }

            other.GetComponentInParent<HitEmissionFeedback>()?.PlayHit(hit);
            if (appliedDamage)
                PlayCameraEffect(cameraEffectPp);
        }

        private static void PlayCameraEffect(Volume cameraEffectPp)
        {
            if (cameraEffectPp != null && cameraEffectPp.profile != null &&
                cameraEffectPp.profile.TryGet(out ChromaticAberration chromaticAberration))
            {
                LMotion.Create(1f, chromaticAberration.intensity.value, 0.2f)
                    .WithEase(Ease.OutQuad)
                    .Bind(value => chromaticAberration.intensity.value = value);
            }

            LMotion.Create(0.1f, 1f, 0.2f)
                .WithEase(Ease.OutQuad)
                .Bind(value => Time.timeScale = value);
        }
    }
}
