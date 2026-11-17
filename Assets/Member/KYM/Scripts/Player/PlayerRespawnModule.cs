using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;
using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;

namespace Member.KYM.Scripts.Player
{
    public class PlayerRespawnModule : MonoBehaviour, IModule, ISaveable
    {
        [field:SerializeField] public Pose LastRespawnPose { get;private set; }
        public static int? LastCheckpointId { get; private set; }
        public static string LastCheckpointScenePath { get; private set; }
        private static Pose _checkpointPose;
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [SerializeField] private GameEventChannelSO dataChannel;

        [Serializable]
        private struct CheckpointData
        {
            public int Id;
            public string ScenePath;
            public Vector3 Position;
            public Quaternion Rotation;
            public int[] LitIds;
        }

        public event Action OnDeathAnimationEnded;

        private ModuleOwner _owner;
        private Pose _initialSpawnPose;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetCheckpoint()
        {
            LastCheckpointId = null;
            LastCheckpointScenePath = null;
            _checkpointPose = default;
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
            dataChannel?.RaiseEvent(SaveEvents.SavePref);
        }

        public string GetSaveData() => JsonUtility.ToJson(new CheckpointData
        {
            Id = LastCheckpointId.GetValueOrDefault(),
            ScenePath = LastCheckpointScenePath,
            Position = _checkpointPose.position,
            Rotation = _checkpointPose.rotation,
            LitIds = BonfireInteraction.GetLitCheckpointIds()
        });

        public void RestoreData(string data)
        {
            var checkpoint = JsonUtility.FromJson<CheckpointData>(data);
            ResetCheckpoint();
            BonfireInteraction.RestoreLitCheckpoints(checkpoint.LitIds);
            if (string.IsNullOrEmpty(checkpoint.ScenePath)) return;

            LastCheckpointId = checkpoint.Id;
            LastCheckpointScenePath = checkpoint.ScenePath;
            _checkpointPose = new Pose(checkpoint.Position, checkpoint.Rotation);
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
                var bonfires = FindObjectsByType<BonfireInteraction>();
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
