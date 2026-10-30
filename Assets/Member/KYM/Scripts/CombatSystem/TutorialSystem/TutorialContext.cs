using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class TutorialContext
    {
        public PlayerController Player { get; }
        public GameEventChannelSO GameplayChannel { get; }

        public TutorialContext(PlayerController player, GameEventChannelSO gameplayChannel)
        {
            Player = player;
            GameplayChannel = gameplayChannel;
        }
    }
}