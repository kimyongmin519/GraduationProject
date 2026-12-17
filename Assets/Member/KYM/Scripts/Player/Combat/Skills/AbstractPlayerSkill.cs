using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat.Skills
{
    public abstract class AbstractPlayerSkill : MonoBehaviour, ISkill
    {
        public event Action OnSkillEnd;
        [field: SerializeField] public SkillDataSO SkillData { get; private set; }

        protected PlayerController _player;
        protected PlayerSkillModule _skillModule;
        protected PlayerRenderer _renderer;
        protected IControlMovement _movement;
        private PlayerLockOnModule _lockOn;
        protected float _lastUseTime;
        
        public bool IsUsing { get; private set; }
        public float NormalizedCooldown => Mathf.Approximately(SkillData.cooldown, 0) 
            ? 1f : Mathf.Clamp01((Time.time - _lastUseTime) / SkillData.cooldown);
        
        public virtual void InitializeSkill(AbstractSkillModule skillModule)
        {
            _skillModule = skillModule as PlayerSkillModule;
            Debug.Assert(_skillModule != null, "플레이어 스킬은 반드시 플레이어 스킬 모듈의 자식이어야 함");
            
            _player = _skillModule.Player;
            _renderer = _player.GetModule<PlayerRenderer>();
            Debug.Assert(_renderer != null, "플레이어에 렌더러 모듈이 없습니다.");
            _movement = _player.GetModule<IControlMovement>();
            _lockOn = _player.GetModule<PlayerLockOnModule>();
            Debug.Assert(_movement != null, "플레이어의 이동모듈이 없습니다.");
            IsUsing = false;
            _lastUseTime = SkillData.startWithCooldownReady
                ? Time.time - Mathf.Max(0f, SkillData.cooldown)
                : Time.time;
        }

        public abstract bool CanUseSkill(GameObject target = null);

        protected void FaceAttackDirection()
        {
            if (_lockOn != null && _lockOn.IsLockedOn)
            {
                Vector3 direction = _lockOn.Target.transform.position - _player.transform.position;
                _movement.RotateTo(direction);
            }
            else if (_player.PlayerInput.TryGetMousePositionOnPlane(
                _player.transform.position, out Vector3 point))
            {
                _movement.RotateTo(point - _player.transform.position);
            }
        }

        public virtual void UseSkill(GameObject target = null)
        {
            IsUsing = true;
        }

        public virtual void StopSkill()
        {
            IsUsing = false;
            _lastUseTime = Time.time;
            OnSkillEnd?.Invoke();
        }
    }
}
