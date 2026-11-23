using Unity.Behavior;

namespace Member.KYM.Scripts.Enemies.BT
{
    [BlackboardEnum]
    public enum EnemyState
    {
        IDLE = 0,
        MOVE = 1,
        COMBAT = 2,
        STUN_HIT = 3,
        DEATH = 4,
        PHASE_TRANSITION = 5,
        KNOCKDOWN = 6,
        GET_UP = 7
    }
}
