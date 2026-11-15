using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;
using System;

namespace Member.KYM.Scripts.Player
{
    public class PlayerRespawnModule : MonoBehaviour, IModule
    {
        [field:SerializeField] public Pose LastRespawnPose { get;private set; }
        public static int? LastCheckpointId { get; private set; }
        public static string LastCheckpointScenePath { get; private set; }
        private static Pose _checkpointPose;

        public event Action OnDeathAnimationEnded;

        private ModuleOwner _owner;
        private Pose _initialSpawnPose;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCheckpoint()
        {
            LastCheckpointId = null;
            LastCheckpointScenePath = null;
        }

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            Transform playerRoot = owner.transform;
            _initialSpawnPose = new Pose(playerRoot.position, playerRoot.rotation);
            LastRespawnPose = _initialSpawnPose;
        }

        public void SetCheckpoint(int checkpointId, Transform spawnPoint)
        {
            LastCheckpointId = checkpointId;
            LastCheckpointScenePath = spawnPoint.gameObject.scene.path;
            _checkpointPose = new Pose(spawnPoint.position, spawnPoint.rotation);
            LastRespawnPose = _checkpointPose;
        }

        public void NotifyDeathAnimationEnded()
        {
            OnDeathAnimationEnded?.Invoke();
        }

        public void MoveToRespawnPoint()
        {
            Pose respawnPose = _initialSpawnPose;
            var playerScene = _owner.gameObject.scene;

            if (LastCheckpointId is int checkpointId && LastCheckpointScenePath == playerScene.path)
            {
                respawnPose = _checkpointPose;
                var bonfires = FindObjectsByType<BonfireInteraction>(FindObjectsSortMode.None);
                foreach (BonfireInteraction bonfire in bonfires)
                {
                    if (bonfire.gameObject.scene != playerScene || bonfire.CheckpointId != checkpointId
                        || bonfire.RespawnPoint == null)
                        continue;

                    Transform point = bonfire.RespawnPoint;
                    respawnPose = new Pose(point.position, point.rotation);
                    break;
                }
            }

            LastRespawnPose = respawnPose;
            _owner.GetModule<PlayerMover>().Teleport(respawnPose.position, respawnPose.rotation);
        }
    }
}
