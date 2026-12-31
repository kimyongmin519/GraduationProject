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
            slider.minValue = 1;
            slider.maxValue = max;
            slider.SetValueWithoutNotify(1);
            ShowAmount();
        }

        public void Close() => gameObject.SetActive(false);

        private void ShowAmount() => amount.text = $"{Count}개";

        private void Confirm()
        {
            int count = Count;
            Close();
            Confirmed?.Invoke(count);
        }
    }
}
