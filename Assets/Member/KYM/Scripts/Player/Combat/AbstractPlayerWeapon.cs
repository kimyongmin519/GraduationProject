using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;
using Member.KYM.Scripts.CombatSystem;

namespace Member.KYM.Scripts.Player.Combat
{
    public abstract class AbstractPlayerWeapon : MonoBehaviour
    {
        public WeaponDataSO WeaponData { get; private set; } //웹폰을 바꿀 때 이니셜라이즈로 넣어줄거임
        public OverlapDamageCaster DamageCaster { get; private set; }

        public void Initialize(WeaponDataSO data)
        {
            WeaponData = data;
            DamageCaster = GetComponentInChildren<OverlapDamageCaster>();
        }
    }
}
