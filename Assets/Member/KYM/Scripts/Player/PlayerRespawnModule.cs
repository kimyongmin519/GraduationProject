using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player.Interaction;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using Member.KYM.Scripts.CoreSystem.Managers;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;

namespace Member.KYM.Scripts.Player
{
    public class PlayerRespawnModule : MonoBehaviour, IModule, ISaveable
    {
        [SerializeField] private GameEventChannelSO playerChannel;
        [field:SerializeField] public Pose LastRespawnPose { get;private set; }
        public int? LastCheckpointId { get; private set; }
        public string LastCheckpointScenePath { get; private set; }
        private Pose _checkpointPose;
        private readonly HashSet<int> _litCheckpointIds = new();
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }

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
        private PlayerMover _mover;
        private PlayerInteractionModule _interaction;
        private Pose _initialSpawnPose;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _mover = owner.GetModule<PlayerMover>();
            _interaction = owner.GetModule<PlayerInteractionModule>();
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

        public string GetSaveData()
        {
            foreach (Bonfire bonfire in FindObjectsByType<Bonfire>(FindObjectsInactive.Include))
            {
                if (bonfire.IsLit)
                    _litCheckpointIds.Add(bonfire.CheckpointId);
            }

            var litIds = new int[_litCheckpointIds.Count];
            _litCheckpointIds.CopyTo(litIds);
            return JsonUtility.ToJson(new CheckpointData
            {
                Id = LastCheckpointId.GetValueOrDefault(),
                ScenePath = LastCheckpointScenePath,
                Position = _checkpointPose.position,
                Rotation = _checkpointPose.rotation,
                LitIds = litIds
            });
        }

        public void RestoreData(string data)
        {
            var checkpoint = JsonUtility.FromJson<CheckpointData>(data);
            _litCheckpointIds.Clear();
            if (checkpoint.LitIds != null)
                _litCheckpointIds.UnionWith(checkpoint.LitIds);

            foreach (Bonfire bonfire in FindObjectsByType<Bonfire>(FindObjectsInactive.Include))
            {
                if (_litCheckpointIds.Contains(bonfire.CheckpointId))
                    bonfire.RestoreLitState();
            }
            bool hasCheckpoint = !string.IsNullOrEmpty(checkpoint.ScenePath);
            LastCheckpointId = hasCheckpoint ? checkpoint.Id : null;
            LastCheckpointScenePath = hasCheckpoint ? checkpoint.ScenePath : null;
            _checkpointPose = hasCheckpoint ? new Pose(checkpoint.Position, checkpoint.Rotation) : default;
            LastRespawnPose = hasCheckpoint ? _checkpointPose : _initialSpawnPose;
        }

        public void NotifyDeathAnimationEnded()
        {
            OnDeathAnimationEnded?.Invoke();
        }

        public void MoveToRespawnPoint()
        {
            Pose respawnPose = _initialSpawnPose;
            Bonfire respawnBonfire = null;
            var playerScene = _owner.gameObject.scene;

            if (LastCheckpointId is {} checkpointId && LastCheckpointScenePath == playerScene.path) //LastCheckPointId에 값이 있다면 checkpointID에 넣어준다.
            {
                respawnPose = _checkpointPose;
                var bonfires = FindObjectsByType<Bonfire>();
                foreach (Bonfire bonfire in bonfires)
                {
                    if (bonfire.gameObject.scene != playerScene || bonfire.CheckpointId != checkpointId
                        || bonfire.RespawnPoint == null)
                        continue;

                    Transform point = bonfire.RespawnPoint;
                    respawnPose = new Pose(point.position, point.rotation);
                    respawnBonfire = bonfire;
                    break;
                }
            }

            LastRespawnPose = respawnPose;
            _mover.Teleport(respawnPose.position, respawnPose.rotation);
            if (respawnBonfire != null)
                StartCoroutine(StandUpAfterRespawn(respawnBonfire));
        }

        private IEnumerator StandUpAfterRespawn(Bonfire bonfire)
        {
            playerChannel.RaiseEvent(PlayerEvents.SetControlLock.InitData((PlayerController)_owner, true));
            // 씬의 Start와 로딩 화면 전환이 끝난 뒤 일어서기를 시작한다.
            yield return null;
            while (SceneLoadManager.Instance?.IsLoading == true)
                yield return null;

            playerChannel.RaiseEvent(PlayerEvents.SetControlLock.InitData((PlayerController)_owner, false));
            _interaction.BeginRespawnStand(bonfire);
        }
    }
}
