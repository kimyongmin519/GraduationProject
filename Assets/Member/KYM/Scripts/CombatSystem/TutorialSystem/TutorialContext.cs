using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class TutorialContext
    {
        public PlayerController Player { get; }
        public GameEventChannelSO TutorialChannel { get; }

        public TutorialContext(PlayerController player, GameEventChannelSO tutorialChannel)
        {
            Player = player;
            TutorialChannel = tutorialChannel;
        }
    }
}
