using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using Member.KYM.Scripts.Enemies.BT;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyClimbModule : AgentClimbModule
    {
        [SerializeField] private AnimParamSO climbExitUpParam;

        private AbstractEnemy _enemy;
        private NavMeshAgent _navAgent;
        private bool _previousUpdatePosition;
        private bool _previousUpdateRotation;
        private bool _isExitingAtTop;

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
                if (_isExitingAtTop)
                {
                    Animator animator = _enemy.Renderer.Animator;
                    AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                    if (!animator.IsInTransition(0) && state.shortNameHash == climbExitUpParam.ParamHash
                        && (state.normalizedTime >= 1f || animator.GetCurrentAnimatorClipInfoCount(0) == 0))
                        CompleteClimb();
                }
                else if (TryGetExitPoint(out _))
                {
                    if (!EnterFromTop && climbExitUpParam != null
                        && _enemy.Renderer.Animator.HasState(0, climbExitUpParam.ParamHash))
                    {
                        _isExitingAtTop = true;
                        SetClimbMotion(0f);
                        _enemy.Renderer.PlayClip(climbExitUpParam.ParamHash,
                            crossFadeDuration: 0.15f, normalizedTime: 0f);
                    }
                    else
                        CompleteClimb();
                }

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
            IgnoreClimberCollisions();

            return true;
        }

        public void ApplyClimbRootMotion(Vector3 deltaPosition)
        {
            if (_enemy.IsDead) return;

            _enemy.transform.position += _isExitingAtTop
                ? deltaPosition : CalculateRootMotionDelta(deltaPosition);
        }

        private void CompleteClimb()
        {
            _isExitingAtTop = false;
            _navAgent.CompleteOffMeshLink();
            _enemy.transform.position = _navAgent.nextPosition;

            _navAgent.updatePosition = _previousUpdatePosition;
            _navAgent.updateRotation = _previousUpdateRotation;
            ClearLadder();

            if (_enemy.GetVariable<bool>(BtVar.ReevaluateCombat, out var request))
                request.Value = true;
        }

        public bool TryBeginClimb(NavMeshAgent navAgent)
        {
            if (IsClimbing || _enemy.SkillModule.IsUsingSkill || !navAgent.isOnOffMeshLink)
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
