using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public abstract class AbstractPlayerWeapon : MonoBehaviour
    {
        [SerializeField] private Transform gripPoint;
        public WeaponDataSO WeaponData { get; private set; } //웹폰을 바꿀 때 이니셜라이즈로 넣어줄거임

        public void Initialize(WeaponDataSO data)
        {
            WeaponData = data;
        }
    }
}
