using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Utill;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class OverlapDamageCaster : AbstractDamageCaster
    {
        public event Action<DamageDataContext> OnHit;

        [SerializeField] private float radius;
        [SerializeField, Min(0f)] private float castingRange = 1f;
        [SerializeField] private Vector3 boxSize;
        [SerializeField] private CastType castType;
        
        [SerializeField] private bool isDebug;
        
        [Header("오버랩 캐스터 전용")]
        [SerializeField, Min(1)] protected int maxHitCount = 16;
        private Collider[] _hitResults;
        private readonly HashSet<IDamageable> _hitTargets = new();
        private readonly HashSet<IDamageable> _instantHitTargets = new();
        private bool _isDamageWindowActive;
        private DamageDataContext _windowDamage;

        public void BeginDamageCast(DamageDataContext damage)
        {
            if (_isDamageWindowActive) return;
            _hitTargets.Clear();
            _windowDamage = damage;
            _isDamageWindowActive = true;
            CastOverlap(transform.position, transform.rotation, _windowDamage, true);
        }

        public void EndDamageCast()
        {
            _isDamageWindowActive = false;
            _hitTargets.Clear();
        }

        private void LateUpdate()
        {
            if (_isDamageWindowActive)
                CastOverlap(transform.position, transform.rotation, _windowDamage, true);
        }

        private void OnDisable() => EndDamageCast();

        public void SetRadius(float r) => radius = r;
        public void SetBoxSize(Vector2 size) => boxSize = size;

        private void Awake()
        {
            _hitResults = new Collider[maxHitCount];
        }


        public override void InitCaster(ModuleOwner owner)
        {
            base.InitCaster(owner);
        }

        public override bool CastDamage(Vector3 position, Vector3 direction, DamageDataContext damageDataContext)
        {
            _instantHitTargets.Clear();
            return CastOverlap(position, transform.rotation, damageDataContext, false);
        }

        private bool CastOverlap(Vector3 position, Quaternion rotation, DamageDataContext damageDataContext, bool isWindow)
        {
            HashSet<IDamageable> hitTargets = isWindow ? _hitTargets : _instantHitTargets;
            int hitCount = 0;

            switch (castType)
            {
                case CastType.Sphere:
                {
                    hitCount = Physics.OverlapSphereNonAlloc(position, radius, _hitResults, whatIsTarget);
                    break;
                }
                case CastType.Box:
                {
                    hitCount = Physics.OverlapBoxNonAlloc(position, boxSize * 0.5f, _hitResults
                        , rotation, whatIsTarget);
                    break;
                }
            };
            
            // 이번 판정에서 검출한 결과만 처리
            for (int i = 0; i < hitCount; i++)
            {
                // 피해 처리 중 공격이 취소되면 나머지 대상은 검사안함
                if (isWindow && !_isDamageWindowActive) break;
                IDamageable damageable = _hitResults[i].GetComponentInParent<IDamageable>();
                if (damageable != null && hitTargets.Add(damageable))
                {
                    Collider hitCollider = _hitResults[i];
                    Vector3 hitPoint = hitCollider.ClosestPoint(position);
                    // HitNormal은 피해 대상에서 공격자를 바라보는 수평 방향으로 사용한다.
                    Vector3 targetPosition = ((Component)damageable).transform.position;
                    Vector3 attackerPosition = CasterOwner.transform.position;
                    attackerPosition.y = targetPosition.y;
                    Vector3 hitNormal = ActionHelper.CalculateHitNormal(
                        attackerPosition, targetPosition, -CasterOwner.transform.forward);
                    LastHitCritical = damageDataContext.IsCritical;
                    LastHitPosition = hitPoint;
                    LastHitNormal = hitNormal;
                    damageDataContext.Attacker = CasterOwner;
                    damageDataContext.HitPoint = hitPoint;
                    damageDataContext.HitNormal = hitNormal;
                    
                    bool isHit = damageable.ApplyDamage(damageDataContext);
                    
                    if (isHit)
                        OnHit?.Invoke(damageDataContext);
                }
            }
            
            return hitCount > 0;
        }

        private void OnDrawGizmosSelected()
        {
            if (!isDebug) return;

            Matrix4x4 matrix = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = Color.red;
            if (castType == CastType.Sphere)
                Gizmos.DrawWireSphere(transform.position, radius);
            else if (castType == CastType.Box)
            {
                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, boxSize);
            }
            Gizmos.matrix = matrix;
        }
    }
}
