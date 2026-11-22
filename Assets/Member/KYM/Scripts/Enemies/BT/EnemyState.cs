using Unity.Behavior;

namespace Member.KYM.Scripts.Enemies.BT
{
    [BlackboardEnum]
    public enum EnemyState
    {
        IDLE, MOVE, COMBAT, STUN_HIT, DEATH, PHASE_TRANSITION
    }
}
