using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    // 루트 모션과 일반 이동 처리가 끝난 뒤 실제 위치 변화를 측정한다.
    [DefaultExecutionOrder(10000)]
    [DisallowMultipleComponent]
    public class PlayerStatusDebugUI : MonoBehaviour
    {
        [Tooltip("측정할 플레이어 루트. 비워두면 부모의 PlayerController를 사용한다.")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 screenOffset = new Vector2(20f, 20f);
        [SerializeField, Min(12)] private int fontSize = 24;

        private Transform _sampledTarget;
        private HealthModule _health;
        private StaminaModule _stamina;
        private Vector3 _previousPosition;
        private GUIStyle _labelStyle;
        private string _displayText = "플레이어 상태: 대기 중";
        private bool _hasSample;

        public float HorizontalSpeed { get; private set; }
        public float TotalSpeed { get; private set; }

        private void OnEnable()
        {
            if (target == null)
            {
                PlayerController player = GetComponentInParent<PlayerController>();
                if (player != null)
                    target = player.transform;
            }

            _hasSample = false;
            HorizontalSpeed = 0f;
            TotalSpeed = 0f;
            _displayText = "플레이어 상태: 측정 대기 중";
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                _hasSample = false;
                HorizontalSpeed = 0f;
                TotalSpeed = 0f;
                _displayText = "플레이어 상태: Target에 플레이어 루트를 지정하세요.";
                return;
            }

            Vector3 currentPosition = target.position;
            if (!_hasSample || _sampledTarget != target)
            {
                _sampledTarget = target;
                PlayerController player = target.GetComponent<PlayerController>();
                _health = player.Health;
                _stamina = player.GetModule<StaminaModule>();
                _previousPosition = currentPosition;
                _hasSample = true;
                HorizontalSpeed = 0f;
                TotalSpeed = 0f;
            }
            else
            {
                Vector3 displacement = currentPosition - _previousPosition;
                float deltaTime = Time.deltaTime;
                TotalSpeed = deltaTime > 0f ? displacement.magnitude / deltaTime : 0f;
                displacement.y = 0f;
                HorizontalSpeed = deltaTime > 0f ? displacement.magnitude / deltaTime : 0f;
                _previousPosition = currentPosition;
            }

            string staminaText = _stamina != null
                ? $"스태미나: {_stamina.CurrentStamina:0.##} / {_stamina.MaxStamina:0.##}"
                : "스태미나: 모듈 없음";
            _displayText = $"체력: {_health.CurrentHealth:0.##} / {_health.MaxHealth:0.##}\n"
                + $"{staminaText}\n"
                + $"수평 속도: {HorizontalSpeed:F3} units/s\n전체 속도: {TotalSpeed:F3} units/s";
        }

        private void OnGUI()
        {
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label);
                _labelStyle.normal.textColor = Color.white;
            }

            _labelStyle.fontSize = fontSize;
            GUI.Label(new Rect(screenOffset.x, screenOffset.y, 600f, fontSize * 5f),
                _displayText, _labelStyle);
        }
    }
}
