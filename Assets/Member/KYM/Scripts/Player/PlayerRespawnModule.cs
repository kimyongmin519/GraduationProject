using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerRespawnModule : MonoBehaviour, IModule
    {
        public Pose LastRespawnPose { get;private set; }
        private ModuleOwner _owner;
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            Transform playerRoot = owner.transform;
            LastRespawnPose = new Pose(playerRoot.position, playerRoot.rotation);
        }

        public void SetCheckPoint(Transform spawnPoint)
        {
            LastRespawnPose =  new Pose(spawnPoint.position, spawnPoint.rotation);
        }
    }
}