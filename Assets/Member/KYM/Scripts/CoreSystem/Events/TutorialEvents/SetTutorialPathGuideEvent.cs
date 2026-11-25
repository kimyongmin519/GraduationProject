using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CoreSystem.Events.TutorialEvents
{
    public sealed class SetTutorialPathGuideEvent : GameEvent
    {
        public PlayerController Player { get; private set; }
        public AssetNameSO Location { get; private set; }
        public bool Visible { get; private set; }

        public SetTutorialPathGuideEvent InitData(
            PlayerController player, AssetNameSO location, bool visible)
        {
            Player = player;
            Location = location;
            Visible = visible;
            return this;
        }
    }
}
