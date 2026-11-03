using System;
using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.Player;
using Unity.Collections;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.MapSystem.InteractObjs
{
    [RequireComponent(typeof(BoxCollider))]
    public class LadderEntry : MonoBehaviour, IInteractable
    {
        [Header("디버깅 전용")]
        [ReadOnly][SerializeField] private bool enterFromTop;

        private Ladder _ladder;
        private PlayerInteract _playerInteract;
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
            _climbModule = interact.GetComponentInParent<PlayerController>().GetModule<PlayerClimbModule>();

            //인터랙트 시스템에 현재 입구를 등록
            _playerInteract.SetInteractable(this);
        }

        public void Interact()
        {
            _climbModule.BeginClimb(_ladder, enterFromTop);
        }

        public string GetInteractText()
        {
            return enterFromTop ? "내려가기" : "올라가기";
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
            _climbModule = null;
        }

        private void OnDisable() => ClearTarget();
    }
}