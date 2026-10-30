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
        [Tooltip("구역 밖에서도 마우스 방향 바라보기와 8방향 전투 이동을 사용합니다. 무기 교체는 보스존 안에서만 잠깁니다.")]
        [SerializeField] private bool defaultCombatMode;

        private readonly HashSet<BossZone> _zones = new HashSet<BossZone>();
        private PlayerWeaponHolder _weaponHolder;

        public bool IsInBossZone => _zones.Count > 0;
        public bool IsInCombat => defaultCombatMode || IsInBossZone;

        public void Initialize(ModuleOwner owner)
        {
            _weaponHolder = owner.GetModule<PlayerWeaponHolder>();
        }

        public void EnterZone(BossZone zone)
        {
            if (zone == null) return;
            _zones.Add(zone);
            _weaponHolder?.SetCombatLocked(true);
        }

        public void ExitZone(BossZone zone)
        {
            _zones.Remove(zone);
            _weaponHolder?.SetCombatLocked(IsInBossZone);
        }

        private void OnDisable()
        {
            _zones.Clear();
            _weaponHolder?.SetCombatLocked(false);
        }
    }
}
