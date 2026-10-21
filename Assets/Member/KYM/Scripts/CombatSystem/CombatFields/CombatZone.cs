using System;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class CombatZone : MonoBehaviour
    {
        private PlayerCombatModule _playerCombat; //감지된 플레이어의 전투 태세를 바꾸기 위함
        private Collider _playerCollider;
        private BoxCollider _bounds;

        public event Action<PlayerController> OnPlayerEnter;
        public event Action OnPlayerExit;

        private void Awake()
        {
            _bounds = GetComponent<BoxCollider>();
            ConfigureTrigger();
        }

        /// <summary>
        /// 리지드바디와 콜라이더의 존재만 보장하기 때문에 값 자동 세팅
        /// </summary>
        private void ConfigureTrigger()
        {
            GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void OnTriggerEnter(Collider other) => Register(other);
        private void OnTriggerStay(Collider other) => Register(other);

        private void Register(Collider other)
        {
            if (!isActiveAndEnabled) return; //구역이 바활성화되면 좆깜

            if (_playerCollider == null)
            {
                PlayerController player = other.GetComponentInParent<PlayerController>();
                if (player == null) return;
                PlayerCombatModule combat = player.GetModule<PlayerCombatModule>(); //걍 가져와도 상관은 없는데 모듈 오너로부터 컴포넌트를 참조하는 방식을 따르기 위함
                if (combat == null) return;
                _playerCombat = combat;
                _playerCollider = other;
                
                OnPlayerEnter?.Invoke(player);
            }
            // 비활성화 후 구역 내부에서 다시 활성화된 플레이어도 복구한다.
            if (other == _playerCollider) _playerCombat.EnterZone(this);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other == _playerCollider) Unregister();
        }

        private void Unregister()
        {
            if (_playerCombat != null)
            {
                _playerCombat.ExitZone(this);
                OnPlayerExit?.Invoke();
            }
            _playerCombat = null;
            _playerCollider = null;
            
            //컴뱃과 콜라이더를 재활용할 수도 있겠지만 사망했을 시에는 문제가 되기에 구독해제에서 비워준다.
        }

        private void FixedUpdate()
        {
            if (!_bounds.enabled || _playerCollider == null
                || !_playerCollider.enabled || !_playerCollider.gameObject.activeInHierarchy
                || _playerCombat == null)
                Unregister();
        }

        private void OnDisable()
        {
            Unregister();
        }

        private void OnDrawGizmos()
        {
            BoxCollider bounds = GetComponent<BoxCollider>();
            if (bounds == null) return;
            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.25f, 0.1f, 0.7f);
            Gizmos.DrawWireCube(bounds.center, bounds.size);
            Gizmos.matrix = previous;
        }
    }
}
