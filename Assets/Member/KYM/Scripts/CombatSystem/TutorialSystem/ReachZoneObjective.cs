using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class ReachZoneObjective : TutorialObjective
    {
        private readonly ReachZoneObjectiveDataSO _data;
        private readonly GameEventChannelSO _channel;
        private readonly PlayerController _player;
        private readonly ReachZoneTrigger _zone;

        public ReachZoneObjective(ReachZoneObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _data = data;
            _channel = context.TutorialChannel;
            _player = context.Player;
            _zone = context.GetReachZone(data.TargetLocation);
        }

        protected override void OnBegin()
        {
            _channel.AddListener<LocationReachedEvent>(HandleLocationReached);
            _channel.RaiseEvent(TutorialGameEvents.PathGuide.InitData(_player, _data.TargetLocation, true));
            if (_zone != null && _zone.ContainsPlayer(_player)) AddProgress();
        }

        protected override void OnEnd()
        {
            _channel.RemoveListener<LocationReachedEvent>(HandleLocationReached);
            _channel.RaiseEvent(TutorialGameEvents.PathGuide.InitData(_player, _data.TargetLocation, false));
        }

        private void HandleLocationReached(LocationReachedEvent evt)
        {
            if (evt.Player != _player || evt.Location != _data.TargetLocation) return;
            AddProgress();
        }
    }
}
