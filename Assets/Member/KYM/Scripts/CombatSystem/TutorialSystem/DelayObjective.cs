using LitMotion;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class DelayObjective : TutorialObjective
    {
        private readonly DelayObjectiveDataSO _data;
        private MotionHandle _waitMotion;

        public DelayObjective(DelayObjectiveDataSO data) : base(data)
        {
            _data = data;
        }

        protected override void OnBegin()
        {
            _waitMotion = LMotion.Create(0f, 1f, _data.Duration)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(() =>
                {
                    _waitMotion = default;
                    AddProgress(_data.TargetCount);
                })
                .RunWithoutBinding();
        }

        protected override void OnEnd()
        {
            _waitMotion.TryCancel();
        }
    }
}
