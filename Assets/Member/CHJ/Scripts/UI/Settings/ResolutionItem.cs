using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 펼친 목록의 한 줄. 목록을 펼칠 때마다 새로 만들어진다.
    public class ResolutionItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly Color Bone = new Color32(236, 230, 218, 255);
        private static readonly Color Dim = new Color32(171, 164, 174, 255);
        private static readonly Color Bright = new Color32(59, 53, 67, 255);

        [SerializeField] private Toggle toggle;
        [SerializeField] private Image back;
        [SerializeField, Tooltip("지금 해상도 앞의 선")] private GameObject mark;
        [SerializeField] private TMP_Text label;

        private void Start()
        {
            mark.SetActive(toggle.isOn);
            SetPointed(false);
        }

        public void OnPointerEnter(PointerEventData eventData) => SetPointed(true);
        public void OnPointerExit(PointerEventData eventData) => SetPointed(false);

        private void SetPointed(bool isPointed)
        {
            back.color = isPointed ? Bright : Color.clear;
            label.color = isPointed || toggle.isOn ? Bone : Dim;
        }
    }
}
