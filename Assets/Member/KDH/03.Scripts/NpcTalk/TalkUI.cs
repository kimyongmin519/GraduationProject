using System.Collections;
using TMPro;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkUI : MonoBehaviour
    {
        public GameObject panel;
        public TMP_Text speakerText;
        public TMP_Text lineText;
        public float typingSpeed = 0.04f;

        public bool IsTyping { get; private set; }

        private Coroutine typing;

        private void Awake()
        {
            panel.SetActive(false);
        }

        public void Show()
        {
            panel.SetActive(true);
        }

        public void Hide()
        {
            panel.SetActive(false);
        }

        public void ShowLine(TalkLine line)
        {
            speakerText.text = line.speaker;
            lineText.text = line.text;
            typing = StartCoroutine(Typing());
        }

        public void Skip()
        {
            StopCoroutine(typing);
            lineText.maxVisibleCharacters = int.MaxValue;
            IsTyping = false;
        }

        private IEnumerator Typing()
        {
            IsTyping = true;
            lineText.maxVisibleCharacters = 0;

            lineText.ForceMeshUpdate();
            int count = lineText.textInfo.characterCount;

            for (int i = 1; i <= count; i++)
            {
                lineText.maxVisibleCharacters = i;
                yield return new WaitForSeconds(typingSpeed);
            }

            IsTyping = false;
        }
    }
}
