namespace Member.KYM.Scripts.CombatSystem.WeaponSystem
{
    public interface IWeaponAttackProvider
    {
        //현재 무기로 저 타입의 공격을 할 수 있다면 공격 정보를 넘겨라.
        bool TryGetAttack(WeaponAttackType type, out WeaponAttackSelection selection);
    }
}
