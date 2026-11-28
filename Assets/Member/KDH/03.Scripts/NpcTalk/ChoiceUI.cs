using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class ChoiceUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button[] buttons;

        private Action<int> onChoose;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i;
                buttons[i].onClick.AddListener(() => onChoose?.Invoke(index));
            }

            panel.SetActive(false);
        }

        public void Show(string[] choices, Action<int> choose)
        {
            onChoose = choose;
            panel.SetActive(true);

            for (int i = 0; i < buttons.Length; i++)
            {
                bool use = i < choices.Length;
                buttons[i].gameObject.SetActive(use);
                if (use)
                    buttons[i].GetComponentInChildren<TMP_Text>().text = choices[i];
            }
        }

        public void Hide()
        {
            onChoose = null;
            panel.SetActive(false);
        }
    }
}
