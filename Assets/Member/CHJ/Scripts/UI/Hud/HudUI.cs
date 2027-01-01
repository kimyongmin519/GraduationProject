using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Money;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Hud
{
    // 플레이어 상태와 돈을 화면에 넘겨준다.
    public class HudUI : AbstractUI<HudView>
    {
        [SerializeField, Tooltip("플레이어 상태를 요청할 채널")] private GameEventChannelSO playerChannel;

        private IHudModel _model;

        protected override void OnOpen()
        {
            playerChannel.RaiseEvent(HudEvents.Request.InitData());
            _model = HudEvents.Request.Model;
            if (_model != null)
            {
                _model.Changed += Refresh;
                Refresh();
            }
            else Debug.LogWarning("플레이어 상태 요청에 답한 곳이 없습니다.", this);

            MoneyManager.OnMoneyChanged += View.Money.Set;
            MoneyManager money = FindAnyObjectByType<MoneyManager>();
            View.Money.Set(money != null ? money.money : 0);
        }

        protected override void OnClose()
        {
            if (_model != null) _model.Changed -= Refresh;
            _model = null;
            MoneyManager.OnMoneyChanged -= View.Money.Set;
        }

        private void Refresh()
        {
            View.Health.Set(_model.Health.Current, _model.Health.Max);
            View.Mana.Set(_model.Mana.Current, _model.Mana.Max);
            View.Stamina.Set(_model.Stamina.Current, _model.Stamina.Max);
            View.ShowElement(_model.Element);
        }
    }
}
