using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class SignalObjective : TutorialObjective
    {
        private readonly SignalObjectiveDataSO _data;
        private readonly GameEventChannelSO _channel;

        public SignalObjective(SignalObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _data = data;
            _channel = context.TutorialChannel;
        }

        protected override void OnBegin()
        {
            _channel.AddListener<TutorialSignalEvent>(HandleSignal);
        }

        protected override void OnEnd()
        {
            _channel.RemoveListener<TutorialSignalEvent>(HandleSignal);
        }

        private void HandleSignal(TutorialSignalEvent evt)
        {
            if (evt.Signal != _data.TargetSignal) return;

            AddProgress();
        }
    }
}