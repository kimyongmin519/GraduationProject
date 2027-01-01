using Member.CHJ.Scripts.UI.CommonElement;
using Member.PJM.Scripts.Actor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Hud
{
    public class HudView : UIView
    {
        [field: SerializeField] public StatBar Health { get; private set; }
        [field: SerializeField] public StatBar Mana { get; private set; }
        [field: SerializeField] public StatBar Stamina { get; private set; }
        [field: SerializeField] public MoneyLabel Money { get; private set; }

        [Header("원소")]
        [SerializeField] private Image elementIcon;
        [SerializeField] private TMP_Text elementName;
        [SerializeField, Tooltip("원소의 색이 들어가는 조각")] private Plate elementEdge;

        // 고른 원소가 없으면 null
        public void ShowElement(ElementDataSO element)
        {
            elementIcon.enabled = element != null;
            elementIcon.sprite = element != null ? element.icon : null;
            elementName.text = element != null ? element.displayName : "";
            elementEdge.color = element != null ? ElementStyle.GetColor(element.type) : Color.gray;
        }
    }
}
