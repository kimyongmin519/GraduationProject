using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public enum CastType {Ray, Sphere, Box}
    public abstract class AbstractDamageCaster : MonoBehaviour
    {
        [SerializeField] protected LayerMask whatIsEnemy;
        
        public ModuleOwner CasterOwner { get; private set; }
        public Vector3 LastHitPosition { get; protected set; }
        public Vector3 LastHitNormal { get; protected set; }
        public bool LastHitCritical { get; protected set; }

        public virtual void InitCaster(ModuleOwner owner)
        {
            CasterOwner = owner;
        }

        public abstract bool CastDamage(Vector3 position, Vector3 direction, DamageDataContext damageDataContext);
    }
}