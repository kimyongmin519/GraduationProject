using Member.CHJ.Scripts.UI.CommonElement;
using TMPro;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    // 누를 키와 조작 방법을 한 줄에 늘어놓는다. 큰 창과 안내판이 함께 쓴다.
    public class TutorialKeyRow : MonoBehaviour
    {
        [SerializeField] private KeyCap[] keys;
        [SerializeField, Tooltip("첫 키 뒤의 +")] private GameObject plus;
        [SerializeField] private TMP_Text action;

        public void Show(TutorialLesson lesson)
        {
            action.text = lesson.Action;
            plus.SetActive(lesson.IsCombo);
            for (int i = 0; i < keys.Length; i++)
            {
                bool isUsed = i < lesson.Keys.Length;
                keys[i].gameObject.SetActive(isUsed);
                if (isUsed) keys[i].SetLabel(lesson.Keys[i].Label);
            }
        }

        public void SetPressed(int index, bool isPressed) => keys[index].SetPressed(isPressed);
    }
}
