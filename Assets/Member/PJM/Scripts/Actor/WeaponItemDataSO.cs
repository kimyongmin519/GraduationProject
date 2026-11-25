using Member.KYM.Scripts.CombatSystem.ItemSystem;
using UnityEngine;

namespace Member.PJM.Scripts.Actor
{
    [CreateAssetMenu(fileName = "WeaponItem", menuName = "PJM/Weapon Item")]
    public class WeaponItemDataSO : AbstractItemDataSO
    {
        [field: SerializeField, Min(0f)] public float AttackPower { get; private set; } = 10f;

        public override string GetDescription() => $"공격력: {AttackPower}";
    }
}
