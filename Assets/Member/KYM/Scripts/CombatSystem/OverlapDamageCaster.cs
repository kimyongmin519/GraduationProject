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
            int hitCount = 0;

            switch (castType)
            {
                case CastType.Sphere:
                {
                    hitCount = Physics.OverlapSphereNonAlloc(position, radius, _hitResults, whatIsEnemy);
                    break;
                }
                case CastType.Box:
                {
                    hitCount = Physics.OverlapBoxNonAlloc(position, boxSize * 0.5f, _hitResults
                        , CasterOwner.transform.rotation, whatIsEnemy);
                    break;
                }
            };
            
            // 이번 판정에서 검출한 결과만 처리한다.
            for (int i = 0; i < hitCount; i++)
            {
                if (_hitResults[i].TryGetComponent(out IDamageable damageable))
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
                // 편집 모드에서는 InitCaster 전이므로 부모에서 오너를 찾는다.
                ModuleOwner owner = CasterOwner != null ? CasterOwner : GetComponentInParent<ModuleOwner>();
                Quaternion rotation = owner != null ? owner.transform.rotation : transform.rotation;
                Gizmos.matrix = Matrix4x4.TRS(transform.position, rotation, Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, boxSize);
            }
            Gizmos.matrix = matrix;
        }
    }
}
