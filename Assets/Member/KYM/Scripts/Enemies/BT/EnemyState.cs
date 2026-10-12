using Unity.Behavior;

namespace Member.KYM.Scripts.Enemies.BT
{
    [BlackboardEnum]
    public enum EnemyState
    {
        IDLE, MOVE, COMBAT, HIT, DEATH, PHASE_TRANSITION
    }
}
