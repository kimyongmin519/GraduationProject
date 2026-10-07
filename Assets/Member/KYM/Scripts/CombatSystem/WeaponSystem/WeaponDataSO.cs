using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    [CreateAssetMenu(fileName = "Weapon data", menuName = "KymSO/Combat/Weapon data", order = 0)]
    public class WeaponDataSO : ScriptableObject
    {
        [field:SerializeField] public WeaponType WeaponType { get; private set; }
        [field: SerializeField] public string WeaponName { get; private set; }
    }
}