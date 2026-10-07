using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public abstract class AbstractPlayerWeapon : MonoBehaviour
    {
        [field: SerializeField] public WeaponDataSO WeaponData { get; private set; }
    }
}