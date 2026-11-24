using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.Player;

namespace Member.KYM.Scripts.CoreSystem.Events.TutorialEvents
{
    public sealed class LocationReachedEvent : GameEvent
    {
        public PlayerController Player { get; private set; }
        public AssetNameSO Location { get; private set; }

        public LocationReachedEvent InitData(PlayerController player, AssetNameSO location)
        {
            Player = player;
            Location = location;
            return this;
        }
    }
}
