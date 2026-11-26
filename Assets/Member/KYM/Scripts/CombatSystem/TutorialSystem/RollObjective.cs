using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat.Skills;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class RollObjective : TutorialObjective
    {
        private readonly PlayerSkillModule _skillModule;

        public RollObjective(RollObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _skillModule = context.Player.GetModule<PlayerSkillModule>();
        }

        protected override void OnBegin()
        {
            _skillModule.OnSkillStarted += HandleSkillStarted;
        }

        protected override void OnEnd()
        {
            _skillModule.OnSkillStarted -= HandleSkillStarted;
        }

        private void HandleSkillStarted(ISkill skill)
        {
            if (skill is PlayerRollingSkill)
                AddProgress();
        }
    }
}
