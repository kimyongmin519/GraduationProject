using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public abstract class AgentClimbModule : MonoBehaviour, IModule
    {
        private static readonly List<AgentClimbModule> Climbers = new();

        [SerializeField] private AnimParamSO climbUpParam;
        [SerializeField] private AnimParamSO climbDownParam;
        [SerializeField] private AnimParamSO climbSpeedParam;

        private bool _climbUp; //사다리 타기 방향
        private float _climbMotion;

        private Transform _ownerTransform;
        private Agent _owner;
        private Collider[] _bodyColliders;
        private readonly List<(AgentClimbModule Other, Collider First, Collider Second)> _ignoredCollisions = new();
        public Ladder CurrentLadder { get; private set; }

        public bool EnterFromTop { get; private set; } //위에서 내려가기 시작했는지
        public Transform EnterPoint => EnterFromTop
            ? CurrentLadder.TopEnterPoint : CurrentLadder.BottomEnterPoint;

        private IRenderer _renderer;

        public virtual void Initialize(ModuleOwner owner)
        {
            _ownerTransform = owner.transform;
            _owner = (Agent)owner;
            _bodyColliders = owner.GetComponents<Collider>();
            _renderer = owner.GetModule<IRenderer>();
        }

        protected void SetLadder(Ladder ladder, bool enterFromTop)
        {
            CurrentLadder = ladder;
            EnterFromTop = enterFromTop;
            _owner.AddStatus(AgentStatus.Climbing);
        }

        public void IgnoreClimberCollisions()
        {
            if (Climbers.Contains(this)) return;

            foreach (AgentClimbModule other in Climbers)
            {
                if (other.CurrentLadder != CurrentLadder) continue;

                foreach (Collider first in _bodyColliders)
                foreach (Collider second in other._bodyColliders)
                {
                    if (!first.enabled || !second.enabled || first.isTrigger || second.isTrigger
                        || Physics.GetIgnoreCollision(first, second))
                        continue;

                    Physics.IgnoreCollision(first, second);
                    _ignoredCollisions.Add((other, first, second));
                }
            }

            Climbers.Add(this);
            _owner.OnDeath.AddListener(RestoreClimberCollisions);
        }

        private void RestoreClimberCollisions()
        {
            if (!Climbers.Remove(this)) return;

            _owner.OnDeath.RemoveListener(RestoreClimberCollisions);
            foreach (AgentClimbModule other in Climbers)
                other.RestoreCollisionsWith(this);

            foreach (var pair in _ignoredCollisions)
                RestoreCollision(pair.First, pair.Second);

            _ignoredCollisions.Clear();
        }

        private void RestoreCollisionsWith(AgentClimbModule other)
        {
            for (int i = _ignoredCollisions.Count - 1; i >= 0; i--)
            {
                var pair = _ignoredCollisions[i];
                if (pair.Other != other) continue;

                RestoreCollision(pair.First, pair.Second);
                _ignoredCollisions.RemoveAt(i);
            }
        }

        private static void RestoreCollision(Collider first, Collider second)
        {
            if (first != null && second != null && first.gameObject.activeInHierarchy && second.gameObject.activeInHierarchy)
                Physics.IgnoreCollision(first, second, false);
        }

        protected virtual void OnDisable() => ClearLadder();

        public void PlayClimbAnimation(bool climbUp, float transitionTime = 0.2f)
        {
            _climbUp = climbUp;

            AnimParamSO targetParam = climbUp ? climbUpParam : climbDownParam;
            _renderer.PlayClip(targetParam.ParamHash,
                crossFadeDuration: transitionTime, normalizedTime: 0f);
        }

        protected void SetClimbMotion(float motion)
        {
            _climbMotion = motion;

            if (!Mathf.Approximately(_climbMotion,0f))
            {
                bool climbUp = _climbMotion > 0f;

                if (climbUp != _climbUp)
                    PlayClimbAnimation(climbUp);
            }

            _renderer.Animator.SetFloat(climbSpeedParam.ParamHash, Mathf.Abs(_climbMotion));
        }

        public void ClearLadder()
        {
            RestoreClimberCollisions();
            if (_owner != null)
                _owner.RemoveStatus(AgentStatus.Climbing);

            _climbMotion = 0f;
            CurrentLadder = null;
        }

        public Vector3 CalculateRootMotionDelta(Vector3 deltaPosition)
        {
            if (Mathf.Approximately(_climbMotion, 0f))
                return Vector3.zero;

            Vector3 axis = CurrentLadder.ClimbDirection;
            float distance = Vector3.Dot(_ownerTransform.position - CurrentLadder.BottomPoint.position, axis);
            float movement = Vector3.Dot(deltaPosition, axis);
            float remainingUp = Mathf.Max(0f, CurrentLadder.ClimbLength - distance);
            float remainingDown = Mathf.Max(0f, distance);

            return axis * Mathf.Clamp(movement, -remainingDown, remainingUp);
        }

        public bool TryGetExitPoint(out Transform exitPoint)
        {
            exitPoint = null;
            if (_climbMotion == 0f) return false;

            bool movingUp = _climbMotion > 0f;
            Transform destination = movingUp ? CurrentLadder.TopPoint : CurrentLadder.BottomPoint;
            float distance = Vector3.Distance(_ownerTransform.position, destination.position);
            float exitDistance = movingUp ? CurrentLadder.TopExitDistance : CurrentLadder.BottomExitDistance;
            if (distance > exitDistance) return false;

            exitPoint = movingUp ? CurrentLadder.TopExitPoint : CurrentLadder.BottomExitPoint;

            return exitPoint != null;
        }
    }
}
