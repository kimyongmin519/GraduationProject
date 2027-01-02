using System;
using Member.CHJ.Scripts.UI.CommonElement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 볼륨 하나. 입력은 Slider가 받고, 값은 벤 막대와 숫자로 보여준다.
    public class VolumeBar : MonoBehaviour
    {
        [SerializeField, Tooltip("0~100의 정수")] private Slider slider;
        [SerializeField] private CutBar bar;
        [SerializeField] private TMP_Text number;

        // 플레이어가 움직였을 때만 0~1로 알린다.
        public event Action<float> Changed;

        private void Awake() => slider.onValueChanged.AddListener(HandleChanged);

        // value는 0~1
        public void SetValue(float value)
        {
            slider.SetValueWithoutNotify(value * slider.maxValue);
            Refresh();
        }

        private void HandleChanged(float _)
        {
            Refresh();
            Changed?.Invoke(slider.normalizedValue);
        }

        private void Refresh()
        {
            bar.Value = slider.normalizedValue;
            number.text = slider.value.ToString("0");
        }
    }
}
