using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem
{
    [DisallowMultipleComponent]
    public class FloatingObject : MonoBehaviour
    {
        [Header("상하 부유")]
        [SerializeField, Min(0f)] private float floatHeight = 0.2f;
        [Tooltip("초당 왕복 횟수")]
        [SerializeField, Min(0f)] private float floatFrequency = 0.5f;

        [Header("랜덤 회전")]
        [Tooltip("최소·최대 회전 속도 (초당 각도)")]
        [SerializeField] private Vector2 rotationSpeedRange = new(15f, 45f);

        private Vector3 _baseLocalPosition;
        private Vector3 _rotationAxis;
        private float _rotationSpeed;
        private float _elapsedTime;

        private void OnEnable()
        {
            _baseLocalPosition = transform.localPosition;
            _rotationAxis = Random.onUnitSphere;
            _rotationSpeed = Random.Range(rotationSpeedRange.x, rotationSpeedRange.y);
            _elapsedTime = 0f;
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            float offset = Mathf.Sin(_elapsedTime * floatFrequency * Mathf.PI * 2f) * floatHeight;
            transform.localPosition = _baseLocalPosition + Vector3.up * offset;
            transform.Rotate(_rotationAxis, _rotationSpeed * Time.deltaTime, Space.Self);
        }

        private void OnDisable()
        {
            transform.localPosition = _baseLocalPosition;
        }
    }
}
