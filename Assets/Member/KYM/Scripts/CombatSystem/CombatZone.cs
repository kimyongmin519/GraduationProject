using System.Collections.Generic;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class CombatZone : MonoBehaviour
    {
        private readonly Dictionary<Collider, PlayerCombatModule> _occupants = new Dictionary<Collider, PlayerCombatModule>();
        private readonly List<Collider> _invalidColliders = new List<Collider>();
        private BoxCollider _bounds;

        private void Awake()
        {
            _bounds = GetComponent<BoxCollider>();
            ConfigureTrigger();
        }

        private void Reset() => ConfigureTrigger();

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
            if (!isActiveAndEnabled) return;
            if (!_occupants.TryGetValue(other, out PlayerCombatModule combat))
            {
                PlayerController player = other.GetComponentInParent<PlayerController>();
                if (player == null) return;
                combat = player.GetModule<PlayerCombatModule>();
                if (combat == null) return;
                _occupants.Add(other, combat);
            }
            // 비활성화 후 구역 내부에서 다시 활성화된 플레이어도 복구한다.
            if (combat != null) combat.EnterZone(this);
        }

        private void OnTriggerExit(Collider other) => Unregister(other);

        private void Unregister(Collider other)
        {
            if (!_occupants.TryGetValue(other, out PlayerCombatModule combat)) return;
            _occupants.Remove(other);
            if (combat != null && !_occupants.ContainsValue(combat))
                combat.ExitZone(this);
        }

        private void FixedUpdate()
        {
            _invalidColliders.Clear();
            foreach (var entry in _occupants)
            {
                if (_bounds == null || !_bounds.enabled || entry.Key == null
                    || !entry.Key.enabled || !entry.Key.gameObject.activeInHierarchy || entry.Value == null)
                    _invalidColliders.Add(entry.Key);
            }
            foreach (Collider other in _invalidColliders) Unregister(other);
        }

        private void OnDisable()
        {
            foreach (PlayerCombatModule combat in _occupants.Values)
                if (combat != null) combat.ExitZone(this);
            _occupants.Clear();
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
