using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyClimbModule : AgentClimbModule
    {
        [SerializeField] private AnimParamSO resumeMoveParam;

        private AbstractEnemy _enemy;
        private NavMeshAgent _navAgent;
        private bool _previousUpdatePosition;
        private bool _previousUpdateRotation;

        public bool IsClimbing => CurrentLadder != null;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _enemy = (AbstractEnemy)owner;
            _navAgent = owner.GetComponent<NavMeshAgent>();
        }

        public bool UpdateClimb()
        {
            if (_enemy.IsDead) return false;
            if (IsClimbing)
            {
                if (TryGetExitPoint(out _))
                    CompleteClimb();

                return true;
            }

            if (!_navAgent.isOnNavMesh || !TryBeginClimb(_navAgent))
                return false;

            _previousUpdatePosition = _navAgent.updatePosition;
            _previousUpdateRotation = _navAgent.updateRotation;
            _navAgent.updatePosition = false;
            _navAgent.updateRotation = false;

            Vector3 facing = -CurrentLadder.transform.forward;
            _enemy.transform.SetPositionAndRotation(
                EnterPoint.position, Quaternion.LookRotation(facing, Vector3.up));

            return true;
        }

        public void ApplyClimbRootMotion(Vector3 deltaPosition)
        {
            _enemy.transform.position += CalculateRootMotionDelta(deltaPosition);
        }

        private void CompleteClimb()
        {
            _navAgent.CompleteOffMeshLink();
            _enemy.transform.position = _navAgent.nextPosition;
            _navAgent.updatePosition = _previousUpdatePosition;
            _navAgent.updateRotation = _previousUpdateRotation;
            ClearLadder();

            if (resumeMoveParam != null)
                _enemy.Renderer.PlayClip(resumeMoveParam.ParamHash,
                    crossFadeDuration: 0.15f, normalizedTime: 0f);
        }

        public bool TryBeginClimb(NavMeshAgent navAgent)
        {
            if (IsClimbing || !navAgent.isOnOffMeshLink)
                return false;

            OffMeshLinkData linkData = navAgent.currentOffMeshLinkData;
            if (linkData.owner is not NavMeshLink link)
                return false;

            Ladder ladder = link.GetComponentInParent<Ladder>();
            if (ladder == null)
                return false;

            bool climbUp = linkData.endPos.y > linkData.startPos.y;
            SetLadder(ladder, enterFromTop: !climbUp);

            PlayClimbAnimation(climbUp);
            SetClimbMotion(climbUp ? 1f : -1f);
            return true;
        }
    }
}
