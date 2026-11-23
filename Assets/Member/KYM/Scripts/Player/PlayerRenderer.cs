using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerRenderer : AgentRenderer, IAfterInitModule
    {
        [field: SerializeField] public bool UseRootMotion { get; set; } = true;
        [field: SerializeField] public bool UpdateRotationByAnimator { get; set; }

        [SerializeField] private AnimParamSO idleParam;
        [SerializeField] private AnimParamSO combatModeParam;
        [SerializeField] private AnimParamSO combatMoveXParam;
        [SerializeField] private AnimParamSO combatMoveZParam;
        [Tooltip("전투 이동 방향 파라미터의 감쇠 시간(초). 0이면 즉시 반영합니다.")]
        [SerializeField, Min(0f)] private float combatDirectionSmoothTime = 0.1f;

        [Header("피격 방향 파라미터")]
        [SerializeField] private AnimParamSO hitXParam;
        [SerializeField] private AnimParamSO hitYParam;
        [SerializeField] private AnimParamSO hitVariantParam;

        [Header("피격 애니메이션")]
        [SerializeField] private AnimParamSO lightHitParam;
        [SerializeField] private AnimParamSO middleHitParam;
        [SerializeField] private AnimParamSO heavyHitParam;

        private PlayerMover _mover;
        private PlayerWeaponHolder _weaponHolder;
        private int _weaponLayerIndex;
        private int _currentClipHash;

        public int WeaponLayerIndex => _weaponLayerIndex;

        private void Update()
        {
            if (Animator == null || _mover == null) return;
            _mover.UpdateMovementFacing();
            bool combatMovement = _mover.IsCombatLocomotion;
            Vector3 direction = combatMovement ? _mover.LocalMovementDirection : Vector3.forward;
            Animator.SetFloat(combatModeParam.ParamHash, combatMovement ? 1f : 0f);
            Animator.SetFloat(combatMoveXParam.ParamHash, direction.x,
                combatDirectionSmoothTime, Time.deltaTime);
            Animator.SetFloat(combatMoveZParam.ParamHash, direction.z,
                combatDirectionSmoothTime, Time.deltaTime);
        }

        public void SetHitDirection(Vector3 worldDirection)
        {
            worldDirection.y = 0f;
            Vector3 localDirection = _owner.transform.InverseTransformDirection(worldDirection.normalized);
            Animator.SetFloat(hitXParam.ParamHash, Mathf.Sign(localDirection.x));
            Animator.SetFloat(hitYParam.ParamHash, Mathf.Sign(localDirection.z));
        }

        public void RandomizeHitVariant()
        {
            Animator.SetFloat(hitVariantParam.ParamHash, Random.Range(0, 2));
        }

        public int GetHitClipHash(HitReactionType reaction)
        {
            AnimParamSO animation = reaction switch
            {
                HitReactionType.MiddleHit => middleHitParam,
                HitReactionType.HeavyHit => heavyHitParam,
                _ => lightHitParam
            };

            return animation.ParamHash;
        }

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            Debug.Assert(idleParam != null && combatModeParam != null
                && combatMoveXParam != null && combatMoveZParam != null,
                "PlayerRenderer의 애니메이션 파라미터 SO를 모두 연결해야 합니다.");
            _mover = owner.GetModule<PlayerMover>();
            Debug.Assert(_mover != null, "PlayerRenderer는 PlayerMover가 필요합니다.");
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
            Debug.Assert(_weaponHolder != null, "PlayerRenderer는 PlayerWeaponHolder가 필요합니다.");
            Animator.applyRootMotion = true;
        }
        
        public void AfterInit()
        {
            _weaponHolder.OnWeaponChanged += HandleWeaponChange;
            HandleWeaponChange(_weaponHolder.CurrentWeaponData != null
                ? _weaponHolder.CurrentWeaponData.WeaponType : WeaponType.Hand);
        }

        private void OnDestroy()
        {
            if (_weaponHolder != null)
                _weaponHolder.OnWeaponChanged -= HandleWeaponChange;
        }

        private void HandleWeaponChange(WeaponType type)
        {
            int nextLayer = (int)type;
            if (nextLayer < 0 || nextLayer >= Animator.layerCount)
            {
                Debug.LogError($"무기 {type}에 대응하는 Animator 레이어가 없습니다.", this);
                return;
            }

            if (nextLayer != _weaponLayerIndex)
            {
                AnimatorStateInfo state = Animator.IsInTransition(_weaponLayerIndex)
                    ? Animator.GetNextAnimatorStateInfo(_weaponLayerIndex)
                    : Animator.GetCurrentAnimatorStateInfo(_weaponLayerIndex);
                int clipHash = _currentClipHash != 0 ? _currentClipHash : idleParam.ParamHash;
                Animator.Play(clipHash, nextLayer, state.normalizedTime);
                // 비활성 무기에서 이전 공격의 이벤트가 계속 발생하지 않게 한다.
                Animator.Play(idleParam.ParamHash, _weaponLayerIndex, 0f);
                _weaponLayerIndex = nextLayer;
            }
            RefreshWeaponAnimWeight();
        }

        private void RefreshWeaponAnimWeight()
        {
            // 0번은 비무장 기본 레이어이고, 장착한 무기 레이어만 덮어쓴다.
            for (int i = 1; i < Animator.layerCount; i++)
            {
                Animator.SetLayerWeight(i, i == _weaponLayerIndex ? 1f : 0f);
            }
        }

        public override void PlayClip(int clipHash, float crossFadeDuration, float normalizedTime, int layerIndex = 0)
        {
            _currentClipHash = clipHash;
            base.PlayClip(clipHash, crossFadeDuration: crossFadeDuration, normalizedTime: normalizedTime, layerIndex: _weaponLayerIndex);
        }

        public bool HasWeaponAnimation(AnimParamSO animation) =>
            animation != null && Animator.HasState(_weaponLayerIndex, animation.ParamHash);

        /// <summary>현재 장착한 무기 레이어에서 애니메이션을 재생한다.</summary>
        public void PlayWeaponClip(int clipHash, float normalizedTime, float crossFadeDuration)
        {
            PlayClip(clipHash, crossFadeDuration: crossFadeDuration, normalizedTime: normalizedTime);
        }

        protected override void ApplyRootMotion()
        {
            if (!isActiveAndEnabled || !UseRootMotion || _mover == null) return;

            _mover.ApplyRootMotion(Animator.deltaPosition, Animator.deltaRotation);
        }
    }
}
