using System;
using Member.CHJ.Scripts.UI.Effects;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Alert
{
    // 알림마다 글자, 색, 판, 연출을 고른다.
    public class AlertView : UIView
    {
        [Serializable]
        private class Look
        {
            public AlertType type;
            [Tooltip("비워 두면 부른 쪽이 보낸 글자를 쓴다")] public string text;
            public Color color = Color.white;
            public Color lineColor = Color.white;
            public SplitPlate plate;
            [Tooltip("나타나서 사라질 때까지의 연출. 끝나면 닫힌다")] public UISequence sequence;
        }

        [SerializeField] private Look[] looks;

        public void Play(AlertType type, string text, Action onEnd)
        {
            Look look = Array.Find(looks, l => l.type == type);
            foreach (Look other in looks)
            {
                other.sequence.Restore(); // 나오던 알림을 멈춘다
                other.plate.gameObject.SetActive(other.plate == look.plate);
            }
            look.plate.Set(string.IsNullOrEmpty(look.text) ? text : look.text, look.color, look.lineColor);
            look.sequence.Play(onEnd);
        }
    }
}
