using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CombatSystem.CombatFields;
using Member.KYM.Scripts.Player.Combat;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerCombatModule : MonoBehaviour, IModule
    {
        private readonly HashSet<CombatZone> _zones = new HashSet<CombatZone>();
        private PlayerWeaponHolder _weaponHolder;

        public bool IsInCombat => isActiveAndEnabled && _zones.Count > 0;

        public void Initialize(ModuleOwner owner)
        {
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
        }

        public void EnterZone(CombatZone zone)
        {
            if (!isActiveAndEnabled || zone == null) return;
            _zones.Add(zone);
            _weaponHolder?.SetCombatLocked(true);
        }

        public void ExitZone(CombatZone zone)
        {
            _zones.Remove(zone);
            _weaponHolder?.SetCombatLocked(IsInCombat);
        }

        private void OnDisable()
        {
            _zones.Clear();
            _weaponHolder?.SetCombatLocked(false);
        }
    }
}
