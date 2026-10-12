using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class OverlapDamageCaster : AbstractDamageCaster
    {
        [SerializeField] private float radius;
        [SerializeField, Min(0f)] private float castingRange = 1f;
        [SerializeField] private Vector3 boxSize;
        [SerializeField] private CastType castType;
        
        [SerializeField] private bool isDebug;
        
        [Header("오버랩 캐스터 전용")]
        [SerializeField] protected int maxHitCount;
        private Collider[] _hitResults;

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

        public override bool CastDamage(Vector3 position, Vector3 direction, DamageData damageData)
        {
            bool isHit = false;

            switch (castType)
            {
                case CastType.Sphere:
                {
                    Physics.OverlapSphereNonAlloc(position, radius, _hitResults, whatIsEnemy);
                    break;
                }
                case CastType.Box:
                {
                    Physics.OverlapBoxNonAlloc(position, boxSize * 0.5f, _hitResults);
                    break;
                }
            };
            
            if (_hitResults.Length > 0)
                isHit = true;

            for (int i = 0; i < maxHitCount; i++)
            {
                if (isHit && _hitResults[i] != null && _hitResults[i].TryGetComponent(out IDamageable damageable))
                {
                    Collider hit = _hitResults[i];
                    LastHitCritical = damageData.IsCritical;
                    LastHitPosition = Vector3.zero;
                    LastHitNormal = Vector3.zero;
                    damageData.Attacker = CasterOwner;
                    damageData.HitPoint = Vector3.zero;
                    damageData.HitNormal = Vector3.zero;
                    
                    damageable.ApplyDamage(damageData);
                    
                    Debug.Log($"{hit.name}한테 <color=red>{damageData.DamageAmount}</color> 데미지 입힘!!");
                }
            }
            
            return isHit;
        }

        private void OnDrawGizmos()
        {
            if (!isDebug) return;

            Matrix4x4 matrix = Gizmos.matrix;
            // 실제 오버랩 판정처럼 월드 좌표에서 회전과 스케일 없이 그린다.
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = Color.red;
            if (castType == CastType.Sphere)
                Gizmos.DrawWireSphere(transform.position, radius);
            else if (castType == CastType.Box)
                Gizmos.DrawWireCube(transform.position, boxSize);
            Gizmos.matrix = matrix;
        }
    }
}
