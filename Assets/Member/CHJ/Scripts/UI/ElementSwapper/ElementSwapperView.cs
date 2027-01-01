using Member.CHJ.Scripts.UI.CommonElement;
using Member.PJM.Scripts.Actor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    public class ElementSwapperView : UIView
    {
        [field: SerializeField] public ElementSlot[] Slots { get; private set; }

        [Header("설명")]
        [SerializeField] private TMP_Text description;
        [SerializeField, Tooltip("원소의 색이 들어가는 왼쪽 줄")] private Graphic edge;

        public void ShowCurrent(ElementDataSO current)
        {
            foreach (ElementSlot slot in Slots) slot.SetCurrent(slot.Element == current);
        }

        // 고른 원소가 없으면 null
        public void ShowInfo(ElementDataSO element)
        {
            description.text = element != null ? Brighten(element.discription.Trim()) : "";
            edge.color = element != null ? ElementStyle.GetColor(element.type) : Color.gray;
        }

        // 첫 문장만 밝게 보여준다.
        private static string Brighten(string text)
        {
            int end = text.IndexOf(". ", System.StringComparison.Ordinal) + 1;
            return end > 0 ? $"<color=#ECE6DA>{text[..end]}</color>\n{text[(end + 1)..]}" : text;
        }
    }
}
