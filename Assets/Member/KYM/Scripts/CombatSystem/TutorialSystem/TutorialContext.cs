using GGMLib.EventSystem;
using Member.KYM.Scripts.Player;
using Member.KDH._03.Scripts.Item;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class TutorialContext
    {
        private readonly Bonfire[] _bonfires;
        private readonly ItemPickup[] _pickups;
        private readonly ReachZoneTrigger[] _reachZones;
        public PlayerController Player { get; }
        public GameEventChannelSO TutorialChannel { get; }

        public TutorialContext(PlayerController player, GameEventChannelSO tutorialChannel)
        {
            Player = player;
            TutorialChannel = tutorialChannel;
            _bonfires = Object.FindObjectsByType<Bonfire>(FindObjectsInactive.Include);
            _pickups = Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include);
            _reachZones = Object.FindObjectsByType<ReachZoneTrigger>(FindObjectsInactive.Include);
        }

        public Bonfire GetBonfire(int checkpointId) => System.Array.Find(_bonfires,
            bonfire => bonfire.gameObject.scene == Player.gameObject.scene && bonfire.CheckpointId == checkpointId);

        public ItemPickup GetPickup(SaveIdDataSO saveId) => System.Array.Find(_pickups,
            pickup => pickup.gameObject.scene == Player.gameObject.scene && pickup.SaveId == saveId);

        public ReachZoneTrigger GetReachZone(AssetNameSO location) => System.Array.Find(_reachZones,
            zone => zone.gameObject.scene == Player.gameObject.scene && zone.LocationName == location);
    }
}
