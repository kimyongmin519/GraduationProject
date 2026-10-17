using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Member.PJM.Scripts.Actor
{
    public class HealthModuleDemo : MonoBehaviour
    {
        [field: SerializeField] public ActorSubStatSO HealthSubStat { get; private set; }
        [field: SerializeField] public ActorSubStatSO[] RelatedStats { get; private set; }
        [SerializeField] private int modifierTargetRelatedIndex;
        [SerializeField] private RectTransform healthBarRT;
        [SerializeField] private Image healthBarFill;

        private int _index;

        private void Awake()
        {
            HealthSubStat.OnMaxChanged += UpdateUISize;
            HealthSubStat.OnValueChanged += UpdateUI;
            
            HealthSubStat.ClearMaxValueModifiers();
            foreach (var relatedStat in RelatedStats)
                relatedStat.ClearModifiers();    
            
            ChangeCurAndMaxValue();
        }

        private void OnDisable()
        {
            HealthSubStat.OnMaxChanged -= UpdateUISize;
            HealthSubStat.OnValueChanged -= UpdateUI;
        }

        private void Update()
        {
            if (Keyboard.current.vKey.wasPressedThisFrame)
            {
                RelatedStats[modifierTargetRelatedIndex].AddModifier(this, 1);

                ChangeCurAndMaxValue();
            }
        }

        private void ChangeCurAndMaxValue()
        {
            foreach(ActorSubStatSO relatedStat in RelatedStats)
            {
                HealthSubStat.AddMaxValueModifier(this, (relatedStat.Value - 1) * 10);
                HealthSubStat.SetToMax();
                Debug.Log($"{HealthSubStat.name}의 Max 값이 {HealthSubStat.MaxValue}로 변경되었습니다.");
            }
        }

        private void UpdateUISize()
        {
            healthBarRT.sizeDelta = new Vector2(100 + HealthSubStat.MaxValue, healthBarRT.sizeDelta.y);
        }

        private void UpdateUI(ActorSubStatSO subStat, float cur, float prev)
        {
            Debug.Log("뿡");
            healthBarFill.fillAmount = Mathf.Clamp01(HealthSubStat.Value / HealthSubStat.MaxValue);
        }
    }
}
