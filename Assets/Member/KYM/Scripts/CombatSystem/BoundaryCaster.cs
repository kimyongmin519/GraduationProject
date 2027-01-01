using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public abstract class BoundaryCaster : MonoBehaviour
    {
        [SerializeField] protected LayerMask whatIsTarget;
        
        public ModuleOwner CasterOwner { get; private set; }
        
        public virtual void InitCaster(ModuleOwner owner)
        {
            CasterOwner = owner;
        }
        
        
    }
}