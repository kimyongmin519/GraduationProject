using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // 말하는 사람에 맞춰 인물, 이름 색, 틀의 자리를 바꾼다.
    public class DialogueView : UIView
    {
        [Serializable]
        private struct Speaker
        {
            [Tooltip("대화 데이터에 적힌 이름")] public string name;
            public Color color;
            public Sprite portrait;
            [Tooltip("인물의 가운데가 오는 자리")] public float x;
        }

        [SerializeField] private Speaker[] speakers;
        [SerializeField, Tooltip("목록에 없는 사람의 이름 색")] private Color otherColor = new Color32(236, 230, 218, 255);

        [Header("자리")]
        [SerializeField, Tooltip("틀, 이름, 대사를 담은 네모")] private RectTransform box;
        [SerializeField, Tooltip("인물이 있을 때의 왼쪽과 오른쪽")] private Vector2 withPortrait = new(616f, 1624f);
        [SerializeField, Tooltip("인물이 없을 때의 왼쪽과 오른쪽")] private Vector2 alone = new(460f, 1500f);
        [SerializeField, Tooltip("인물이 있을 때 대사를 들여 쓰는 거리")] private float indent = 32f;

        [Header("요소")]
        [SerializeField] private Image portrait;
        [SerializeField] private DialogueFrame frame;
        [SerializeField] private TMP_Text speakerName;
        [SerializeField] private TMP_Text line;
        [SerializeField, Tooltip("F 키 그림")] private CanvasGroup key;
        [SerializeField, Tooltip("글자가 나오는 동안 F의 진하기")] private float waitingAlpha = 0.35f;
        [SerializeField] private GameObject choices;

        private string _speaker;

        private void Awake() => line.textPreprocessor = new WordWrap();

        public void ShowProgress(string speaker, bool isLineDone)
        {
            key.alpha = choices.activeSelf ? 0f : isLineDone ? 1f : waitingAlpha;
            if (speaker == _speaker) return;
            _speaker = speaker;
            ShowSpeaker(speaker.Trim());
        }

        private void ShowSpeaker(string speaker)
        {
            Speaker found = Array.Find(speakers, s => s.name == speaker);
            bool hasPortrait = found.portrait != null;
            portrait.enabled = hasPortrait;
            if (hasPortrait)
            {
                portrait.sprite = found.portrait;
                portrait.SetNativeSize();
                portrait.rectTransform.anchoredPosition = new Vector2(found.x, portrait.rectTransform.anchoredPosition.y);
            }

            Vector2 side = hasPortrait ? withPortrait : alone;
            box.offsetMin = new Vector2(side.x, box.offsetMin.y);
            box.offsetMax = new Vector2(side.y, box.offsetMax.y);
            line.rectTransform.offsetMin = new Vector2(hasPortrait ? indent : 0f, line.rectTransform.offsetMin.y);

            speakerName.color = found.name == null ? otherColor : found.color;
            frame.SetNameWidth(speaker.Length == 0 ? 0f : speakerName.GetPreferredValues(speaker).x);
        }
    }
}
