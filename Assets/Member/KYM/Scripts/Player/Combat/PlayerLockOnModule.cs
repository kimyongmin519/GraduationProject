using GGMLib.ModuleSystems;
using System;
using System.Collections.Generic;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Enemies;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Combat
{
    public class PlayerLockOnModule : MonoBehaviour, IModule
    {
        [SerializeField] private LayerMask targetLayers;

        private readonly HashSet<Agent> _checkedTargets = new();
        private readonly Dictionary<Collider, Agent> _targetCache = new();
        private PlayerController _player;
        private PlayerInputSO _input;
        private Camera _camera;
        private GameEventChannelSO _playerChannel;

        public Agent Target { get; private set; }
        public bool IsLockedOn => Target != null && !Target.IsDead;
        public event Action<Agent> OnTargetChanged;

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as PlayerController;
            _input = _player.PlayerInput;
            _camera = _input.MainCam;
            _playerChannel = owner.GetModule<PlayerData>().PlayerChannel;

            if (enabled) SubscribeInput();
        }

        private void OnEnable()
        {
            if (_input != null) SubscribeInput();
        }

        private void SubscribeInput()
        {
            _input.OnLockOnKeyPressed -= HandleLockOnKeyPressed;
            _input.OnLockOnKeyPressed += HandleLockOnKeyPressed;
        }

        private void OnDisable()
        {
            if (_input != null)
                _input.OnLockOnKeyPressed -= HandleLockOnKeyPressed;

            _checkedTargets.Clear();
            _targetCache.Clear();
            ClearTarget();
        }

        private void HandleLockOnKeyPressed()
        {
            if (_player.IsDead) return;

            if (IsLockedOn)
            {
                ClearTarget();
                Debug.Log("락온 해제", this);
                return;
            }

            AcquireTarget();

            if (IsLockedOn)
                Debug.Log($"락온 대상: {Target.name}", Target);
            else
                Debug.Log("선택 가능한 락온 대상이 없습니다.", this);
        }

        private void AcquireTarget()
        {
            Collider[] targets = FindTargetsInCamera();
            Agent closest = FindClosestTarget(targets);
            SetTarget(closest);
        }

        private void HandleTargetDeath()
        {
            if (_player.IsDead)
                ClearTarget();
            else
                AcquireTarget();
        }

        private void SetTarget(Agent target)
        {
            if (Target != null)
                Target.OnDeath.RemoveListener(HandleTargetDeath);

            Target = target;

            if (Target != null)
                Target.OnDeath.AddListener(HandleTargetDeath);

            OnTargetChanged?.Invoke(Target);
            _playerChannel.RaiseEvent(PlayerEvents.LockOnChanged.InitData(Target));
        }

        public void ClearTarget()
        {
            SetTarget(null);
        }

        private void Update()
        {
            if (ReferenceEquals(Target, null)) return;

            if (Target == null || !Target.gameObject.activeInHierarchy || _player.IsDead)
                ClearTarget();
        }

        private Agent FindClosestTarget(Collider[] colliders)
        {
            _checkedTargets.Clear();

            Agent closestEnemy = null;
            Agent closestDummy = null;
            float closestEnemyDistance = float.PositiveInfinity;
            float closestDummyDistance = float.PositiveInfinity;

            foreach (Collider targetCollider in colliders)
            {
                if (!_targetCache.TryGetValue(targetCollider, out Agent target))
                {
                    target = targetCollider.GetComponentInParent<Agent>();
                    _targetCache[targetCollider] = target;
                }

                if (target == null || target.IsDead) continue;
                if (!_checkedTargets.Add(target)) continue;

                float distance = (target.transform.position
                    - _player.transform.position).sqrMagnitude;
                if (target is Dummy)
                {
                    if (distance < closestDummyDistance)
                    {
                        closestDummy = target;
                        closestDummyDistance = distance;
                    }
                }
                else if (distance < closestEnemyDistance)
                {
                    closestEnemy = target;
                    closestEnemyDistance = distance;
                }
            }

            return closestEnemy != null ? closestEnemy : closestDummy;
        }

        private Collider[] FindTargetsInCamera()
        {
            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;

            float near = _camera.nearClipPlane;
            float far = _camera.farClipPlane;
            float halfDepth = (far - near) * 0.5f;

            Transform cameraTransform = _camera.transform;
            Vector3 center = cameraTransform.position
                + cameraTransform.forward * (near + halfDepth);
            Vector3 halfExtents = new Vector3(halfWidth, halfHeight, halfDepth);

            return Physics.OverlapBox(center, halfExtents, cameraTransform.rotation,
                targetLayers, QueryTriggerInteraction.Ignore);
        }
    }
}
