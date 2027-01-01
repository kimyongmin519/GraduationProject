using GGMLib.EventSystem;
using Member.PJM.Scripts.Actor;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    public class ElementSwapperUI : AbstractUI<ElementSwapperView>, IWindowUI
    {
        [SerializeField, Tooltip("지금 원소를 요청할 채널")] private GameEventChannelSO playerChannel;

        private IElementModel _model;

        protected override void OnInitialize()
        {
            foreach (ElementSlot slot in View.Slots)
            {
                slot.Clicked += Select;
                slot.Pointed += Point;
            }
        }

        protected override void OnOpen()
        {
            playerChannel.RaiseEvent(ElementEvents.Request.InitData());
            _model = ElementEvents.Request.Model;
            if (_model == null)
            {
                Debug.LogWarning("원소 요청에 답한 곳이 없습니다.", this);
                RequestClose();
                return;
            }
            View.ShowCurrent(_model.Current);
            View.ShowInfo(_model.Current);
        }

        protected override void OnClose() => _model = null;

        // 아무 칸도 가리키지 않으면 지금 원소를 설명한다.
        private void Point(ElementDataSO element)
        {
            if (IsOpen) View.ShowInfo(element != null ? element : _model.Current);
        }

        private void Select(ElementDataSO element)
        {
            _model.Select(element);
            View.ShowCurrent(element);
            RequestClose();
        }
    }
}
