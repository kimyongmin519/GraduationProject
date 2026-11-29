using System;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    [DisallowMultipleComponent]
    public class PlayerHitFeedbackModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private CameraFeedbackSO addtiveHitFeedback;
        [SerializeField] private CameraFeedbackSO lightHitFeedback;
        [SerializeField] private CameraFeedbackSO middleHitFeedback;
        [SerializeField] private CameraFeedbackSO heavyHitFeedback;

        private PlayerController _player;
        private StunGaugeModule _stunGauge;
        private PlayerFallModule _fall;
        private Guid _playbackId;

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _stunGauge = owner.GetModule<StunGaugeModule>();
            _fall = owner.GetModule<PlayerFallModule>();
            Debug.Assert(_player != null && _stunGauge != null,
                "플레이어 피격 피드백에는 PlayerController와 StunGaugeModule이 필요합니다.", this);
        }

        public void AfterInit() => _stunGauge.OnHitReactionRequested += HandleHitReactionRequested;

        private void HandleHitReactionRequested(HitReactionType reaction, DamageDataContext damage)
        {
            if (_player.IsDead || (!_player.CanApplyHitReaction && _fall?.IsApplyingLandingDamage != true)) return;
            CameraFeedbackSO preset = reaction switch
            {
                HitReactionType.AddtiveHit => addtiveHitFeedback,
                HitReactionType.LightHit => lightHitFeedback,
                HitReactionType.MiddleHit => middleHitFeedback,
                HitReactionType.HeavyHit => heavyHitFeedback,
                _ => null
            };

            if (preset == null) return;
            StopFeedback();
            var request = CameraFeedbackEvents.Play.InitData(preset, _player.transform.position);
            _playbackId = request.PlaybackId;
            cameraChannel.RaiseEvent(request);
        }

        private void StopFeedback()
        {
            if (_playbackId == Guid.Empty) return;
            cameraChannel.RaiseEvent(CameraFeedbackEvents.Stop.InitData(_playbackId));
            _playbackId = Guid.Empty;
        }

        private void OnDestroy()
        {
            if (_stunGauge != null)
                _stunGauge.OnHitReactionRequested -= HandleHitReactionRequested;
            StopFeedback();
        }
    }
}
