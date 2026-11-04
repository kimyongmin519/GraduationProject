using System;
using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.MapSystem.InteractObjs
{
    [RequireComponent(typeof(BoxCollider))]
    public class LadderEntry : MonoBehaviour, IInteractable
    {
        private Ladder _ladder;
        private PlayerInteract _playerInteract;
        private PlayerController _player;
        private PlayerClimbModule _climbModule;

        private void Awake()
        {
            _ladder = GetComponentInParent<Ladder>();
        }

        private void OnTriggerEnter(Collider other)
        {
            // 도현이가 PlayerInteract 수정하면 수정하기, 임시 코드
            if (!other.TryGetComponent(out PlayerInteract interact)) return;

            _playerInteract = interact;
            _player = interact.GetComponentInParent<PlayerController>();
            _climbModule = _player.GetModule<PlayerClimbModule>();

            //인터랙트 시스템에 현재 입구를 등록
            if (!_player.IsClimbing)
                _playerInteract.SetInteractable(this);
        }

        private void OnTriggerStay(Collider other)
        {
            if (_playerInteract == null || other.gameObject != _playerInteract.gameObject) return;

            if (_player.IsClimbing)
                _playerInteract.ClearInteractable(this);
            else if (_playerInteract.GetInteractableObject() == null)
                _playerInteract.SetInteractable(this);
        }

        public void Interact()
        {
            if (_player == null || _player.IsClimbing) return;

            _climbModule.BeginClimb(_ladder, IsCloserToTop());
            if (_player != null && _player.IsClimbing)
                _playerInteract.ClearInteractable(this);
        }

        public string GetInteractText()
        {
            return IsCloserToTop() ? "내려가기" : "올라가기";
        }

        private bool IsCloserToTop()
        {
            if (_playerInteract == null) return false;

            Vector3 position = _playerInteract.transform.position;
            return (position - _ladder.TopPoint.position).sqrMagnitude
                < (position - _ladder.BottomPoint.position).sqrMagnitude;
        }

        public Transform GetTransform() => transform;

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerInteract player)
                && player == _playerInteract)
                ClearTarget();
        }

        private void ClearTarget()
        {
            if (_playerInteract == null) return;

            _playerInteract.ClearInteractable(this);
            _playerInteract = null;
            _player = null;
            _climbModule = null;
        }

        private void OnDisable() => ClearTarget();
    }
}
