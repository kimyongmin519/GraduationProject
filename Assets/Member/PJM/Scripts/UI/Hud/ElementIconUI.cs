using GGMLib.EventSystem;
using Member.PJM.Scripts.UI.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.UI.Hud
{
    public sealed class ElementIconUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO elementChannel;
        [SerializeField] private Image icon;

        private void OnEnable()
        {
            if (elementChannel == null || icon == null)
            {
                Debug.LogError("원소 아이콘 또는 이벤트 채널이 연결되지 않았습니다.", this);
                return;
            }
            elementChannel.AddListener<ElementStateChanged>(Refresh);
            elementChannel.RaiseEvent(new ElementStateRequested());
        }

        private void OnDisable()
        {
            if (elementChannel != null) elementChannel.RemoveListener<ElementStateChanged>(Refresh);
        }

        private void Refresh(ElementStateChanged state)
        {
            icon.sprite = state.Element != null ? state.Element.icon : null;
            icon.enabled = icon.sprite != null;
        }
    }
}
