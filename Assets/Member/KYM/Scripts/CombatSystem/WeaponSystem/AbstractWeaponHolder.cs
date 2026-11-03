using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    public abstract class AbstractWeaponHolder : MonoBehaviour, IModule
    {
        protected ModuleOwner _owner;
        
        
        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
        }
    }
}