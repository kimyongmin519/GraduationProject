using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 정보판의 버튼. 둘이 함께 나오면 판을 베어 나눠 쓰고, 혼자면 판을 통째로 쓴다.
    public class InfoButton : MonoBehaviour
    {
        private static readonly Color Off = new Color32(38, 34, 45, 255);

        [field: SerializeField] public Button Button { get; private set; }
        [SerializeField] private CutPlate plate;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color normalColor;
        [SerializeField, Tooltip("판을 나눠 쓸 때 글자의 가로 자리")] private float pairedX;
        [SerializeField, Range(0f, 1f), Tooltip("누를 수 없을 때 글자의 투명도")] private float offAlpha = 0.25f;

        public void Show(bool isOn, bool isPaired, bool canPress)
        {
            gameObject.SetActive(isOn);
            Button.interactable = canPress;
            plate.IsCut = isPaired;
            plate.color = canPress ? normalColor : Off;
            label.alpha = canPress ? 1f : offAlpha;
            label.rectTransform.anchoredPosition = new Vector2(isPaired ? pairedX : 0f, label.rectTransform.anchoredPosition.y);
        }
    }
}
