using System;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using Member.PJM.Scripts.Actor;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Hud
{
    // 플레이어에 붙인다. HUD에 보여줄 스탯과 원소를 모은다.
    public class PlayerStatusModule : MonoBehaviour, IModule, IAfterInitModule, IHudModel
    {
        [SerializeField, Tooltip("HudUI와 같은 채널")] private GameEventChannelSO playerChannel;
        [SerializeField] private ActorSubStatSO healthStat;
        [SerializeField] private ActorSubStatSO manaStat;
        [SerializeField] private ActorSubStatSO staminaStat;

        private IActorStatModule _stats;
        private ElementModule _element;
        private ActorSubStatSO _health;
        private ActorSubStatSO _mana;
        private ActorSubStatSO _stamina;

        public event Action Changed;

        public (float Current, float Max) Health => (_health.CurrentValue, _health.MaxValue);
        public (float Current, float Max) Mana => (_mana.CurrentValue, _mana.MaxValue);
        public (float Current, float Max) Stamina => (_stamina.CurrentValue, _stamina.MaxValue);
        public ElementDataSO Element => _element != null ? _element.selectedElement : null;

        public void Initialize(ModuleOwner owner)
        {
            _stats = owner.GetModule<IActorStatModule>();
            _element = owner.GetModule<ElementModule>();
        }

        // 스탯은 다른 모듈까지 준비된 뒤에 받을 수 있다.
        public void AfterInit()
        {
            _health = Watch(healthStat);
            _mana = Watch(manaStat);
            _stamina = Watch(staminaStat);
            if (_element != null) _element.ElementChanged += HandleElementChanged;
            playerChannel.AddListener<HudRequestEvent>(HandleRequest);
        }

        private void OnDestroy()
        {
            Unwatch(_health);
            Unwatch(_mana);
            Unwatch(_stamina);
            if (_element != null) _element.ElementChanged -= HandleElementChanged;
            playerChannel.RemoveListener<HudRequestEvent>(HandleRequest);
        }

        private ActorSubStatSO Watch(ActorSubStatSO definition)
        {
            ActorSubStatSO stat = _stats.GetSubStat(definition);
            stat.OnValueChanged += HandleStatChanged;
            stat.OnMaxValueChanged += HandleStatChanged;
            return stat;
        }

        private void Unwatch(ActorSubStatSO stat)
        {
            if (stat == null) return;
            stat.OnValueChanged -= HandleStatChanged;
            stat.OnMaxValueChanged -= HandleStatChanged;
        }

        private void HandleRequest(HudRequestEvent evt) => evt.Provide(this);
        private void HandleElementChanged(ElementDataSO element) => Changed?.Invoke();
        private void HandleStatChanged(ActorSubStatSO stat, float value, float before) => Changed?.Invoke();
    }
}
