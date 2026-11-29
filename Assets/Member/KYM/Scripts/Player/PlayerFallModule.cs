using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Player.FSM;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerFallModule : MonoBehaviour, IModule, IAfterInitModule
    {
        [SerializeField, Min(0.01f)] private float fallStartDistance = 0.5f;
        [SerializeField, Min(0f)] private float minimumAirTime = 0.1f;
        [SerializeField, Min(0f)] private float safeFallHeight = 3f;
        [SerializeField, Min(0f)] private float damagePerMeter = 10f;

        private PlayerController _player;
        private PlayerMover _mover;
        private PlayerControlModule _control;
        private bool _airborne;
        private float _peakHeight;
        private float _airTime;

        public float LastFallDistance { get; private set; }
        public bool IsApplyingLandingDamage { get; private set; }

        public void Initialize(ModuleOwner owner)
        {
            _player = (PlayerController)owner;
            _mover = owner.GetModule<PlayerMover>();
            _control = owner.GetModule<PlayerControlModule>();
        }

        public void AfterInit()
        {
            _mover.OnTeleported += ResetTracking;
            ResetTracking();
        }

        private void LateUpdate()
        {
            if (_player.IsDead || _control.IsLocked || !_mover.enabled
                || _player.IsClimbing || _player.IsKnockedDown || _player.IsGettingUp
                || _mover.UseVerticalRootMotion)
            {
                ResetTracking();
                return;
            }

            float height = _player.transform.position.y;
            if (_mover.IsGround)
            {
                float distance = Mathf.Max(0f, _peakHeight - height);
                bool landed = _airborne && (_player.IsFalling || distance >= fallStartDistance);
                ResetTracking();
                if (landed)
                {
                    LastFallDistance = distance;
                    _player.ChangeState(PlayerState.LAND, 0.1f);
                }
                return;
            }

            _airborne = true;
            _airTime += Time.deltaTime;
            _peakHeight = Mathf.Max(_peakHeight, height);
            if (!_player.IsFalling && _airTime >= minimumAirTime && _peakHeight - height >= fallStartDistance)
                _player.ChangeState(PlayerState.FALL, 0.1f);
        }

        public float CalculateFallDamage(float distance) => Mathf.Max(0f, distance - safeFallHeight) * damagePerMeter;

        public void ApplyLandingDamage()
        {
            float damage = CalculateFallDamage(LastFallDistance);
            if (damage <= 0f) return;

            IsApplyingLandingDamage = true;
            try
            {
                ((IDamageable)_player).ApplyDamage(new DamageDataContext(
                    damage, _player.transform.position, Vector3.up, null, false));
            }
            finally
            {
                IsApplyingLandingDamage = false;
            }
        }

        private void ResetTracking()
        {
            _airborne = false;
            _airTime = 0f;
            _peakHeight = _player.transform.position.y;
        }

        private void OnDestroy()
        {
            if (_mover != null) _mover.OnTeleported -= ResetTracking;
        }
    }
}
