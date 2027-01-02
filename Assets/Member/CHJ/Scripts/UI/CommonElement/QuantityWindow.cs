using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 개수를 고르고 확인하는 공용 창
    public class QuantityWindow : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text amount;
        [SerializeField] private Slider slider;
        [SerializeField, Tooltip("전체 가운데 고른 만큼 찬다")] private CutBar bar;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;

        public event Action<int> Confirmed;

        private int Count => Mathf.RoundToInt(slider.value);

        private void Awake()
        {
            slider.wholeNumbers = true;
            slider.onValueChanged.AddListener(_ => ShowAmount());
            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Close);
        }

        public void Open(string titleText, int max)
        {
            gameObject.SetActive(true);
            title.text = titleText;
            slider.minValue = 0; // 막대가 전체에서 차지하는 만큼 차도록 0부터 센다
            slider.maxValue = max;
            slider.SetValueWithoutNotify(1);
            ShowAmount();
        }

        public void Close() => gameObject.SetActive(false);

        private void ShowAmount()
        {
            if (Count < 1) slider.SetValueWithoutNotify(1);
            amount.text = $"{Count}개";
            bar.Value = slider.normalizedValue;
        }

        private void Confirm()
        {
            int count = Count;
            Close();
            Confirmed?.Invoke(count);
        }
    }
}
