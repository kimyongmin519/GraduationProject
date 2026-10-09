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

            Gizmos.color = Color.red;
            if (castType == CastType.Sphere)
                Gizmos.DrawWireSphere(transform.position, radius);
            else if (castType == CastType.Box)
            {
                Matrix4x4 matrix = Gizmos.matrix; //기존의 기즈모의 변환 행렬 저장
                Gizmos.matrix = transform.localToWorldMatrix; //기즈모의 좌표계를 이 오브젝트의 로컬 좌표계 기준으로 바꾸기
                Gizmos.DrawWireCube(Vector3.zero, boxSize); //로컬 좌표계로 변환했으니 벡터 제로(오버랩 캐스터 오브젝트의 중심)
                Gizmos.matrix = matrix; //원래 좌표계로 돌아오기
            }
        }
    }
}