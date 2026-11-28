using Member.KYM.Scripts.Player.Interaction;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class BonfireLitObjective : TutorialObjective
    {
        private readonly Bonfire _bonfire;

        public BonfireLitObjective(BonfireLitObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _bonfire = context.GetBonfire(data.CheckpointId);
        }

        protected override void OnBegin()
        {
            _bonfire.OnBonfireLit.AddListener(HandleLit);
            if (_bonfire.IsLit) HandleLit();
        }

        protected override void OnEnd() => _bonfire.OnBonfireLit.RemoveListener(HandleLit);

        private void HandleLit() => AddProgress(ObjectiveData.TargetCount - CurrentCount);
    }
}
