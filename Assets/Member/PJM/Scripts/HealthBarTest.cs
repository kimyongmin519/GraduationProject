using Member.PJM.Scripts.Actor;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts
{
    public class HealthBarTest : MonoBehaviour
    {
        [SerializeField] private ActorSubStatSO healthStat;
        [SerializeField] private ActorStatModule statModule;
        [SerializeField] private Image fill;

        private ActorSubStatSO _health;
        
        private void Start()
        {
            _health = statModule.GetSubStat(healthStat);
            _health.OnValueChanged += UpdateUI;
            _health.OnMaxValueChanged += RefreshUISize;
        }

        private void OnDisable()
        {
            _health.OnValueChanged -= UpdateUI;
            _health.OnMaxValueChanged -= RefreshUISize;
        }
        
        private void UpdateUI(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            fill.fillAmount = _health.CurrentValue / _health.MaxValue;
        }
        
        private void RefreshUISize(ActorSubStatSO subStat, float currentValue, float prevValue)
        {
            RectTransform rectTransform = GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100 + _health.MaxValue / 2, rectTransform.sizeDelta.y);
        }
    }
}
