using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class MoveInputObjective : TutorialObjective
    {
        private readonly PlayerInputSO _input;

        public MoveInputObjective(MoveInputObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _input = context.Player.PlayerInput;
        }

        protected override void OnBegin()
        {
            _input.OnMovementChange += HandleMovementChange;
            HandleMovementChange(_input.Movement);
        }

        protected override void OnEnd()
        {
            _input.OnMovementChange -= HandleMovementChange;
        }

        private void HandleMovementChange(Vector2 input)
        {
            if (input.sqrMagnitude <= 0f) return;

            AddProgress();
        }
    }
}