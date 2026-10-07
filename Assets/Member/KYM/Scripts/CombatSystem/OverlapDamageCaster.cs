using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class OverlapDamageCaster : AbstractDamageCaster
    {
        [SerializeField] private float radius;
        [SerializeField] private Vector3 boxSize;
        [SerializeField] private CastType castType;

        public void SetRadius(float r) => radius = r;
        public void SetBoxSize(Vector2 size) => boxSize = size;

        [SerializeField] protected int maxHitCount;
        private Collider[] _hitResults;

        [SerializeField] private bool isDebug;

        public override void InitCaster(ModuleOwner owner)
        {
            base.InitCaster(owner);
        }

        public override bool CastDamage(Vector3 position, Vector3 direction, SkillDataSO skillData)
        {
            RaycastHit hit = default;

            bool isHit = castType switch
            {
                CastType.Sphere => Physics.SphereCast(position, radius, direction,
                    out hit, whatIsEnemy),
                CastType.Box => Physics.BoxCast(position, boxSize * 0.5f, direction,
                    out hit, transform.rotation, whatIsEnemy),
                _ => false
            };

            if (isHit && hit.collider != null && hit.collider.TryGetComponent(out IDamageable damageable))
            {
                Debug.Log($"<color=red>Hit. </color> : {hit.collider.name}");
                float damageAmount = 5f;
                bool isCritical = false;
                
                LastHitCritical = isCritical;
                LastHitPosition = hit.point;
                LastHitNormal = hit.normal;
                
                damageable.ApplyDamage(new DamageData
                {
                    DamageAmount = damageAmount * skillData.damageMultiplier,
                    Attacker = CasterOwner,
                    HitPoint = hit.point,
                    HitNormal = hit.normal,
                    IsCritical = isCritical,
                });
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